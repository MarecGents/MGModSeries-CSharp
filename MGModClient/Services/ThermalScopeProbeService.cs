using System;
using System.Collections.Generic;
using BepInEx.Logging;
using EFT;
using EFT.Animations;

namespace MGModClient.Services;

/// <summary>
/// 热成像瞄具白名单与本地玩家瞄具判定。
/// 真正的热成像接管由 <see cref="ThermalVisionControllerBridge"/> 在 5.0 的
/// ThermalVisionController 上完成；本类只负责“当前是否允许介入”的语义与日志。
/// 类名保留以兼容既有插件入口与白名单聚合器。
/// </summary>
public static class ThermalScopeProbeService
{
    /// <summary>BepInEx 日志源，由插件在 Awake 时注入。</summary>
    public static ManualLogSource Logger;

    /// <summary>
    /// 兼容旧配置：Off = 关闭；ForwardAlpha/Global/Material 等旧值映射到
    /// ThermalVisionController 接管路径（不再使用旧的 BeforeForwardAlpha/材质补丁）。
    /// </summary>
    public static string Mode = "ForwardAlpha";

    private static readonly HashSet<string> AllowedTemplateIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private static readonly HashSet<string> LoggedSights = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private static readonly char[] ListSeparators = { ',', ';', ' ', '\t', '\r', '\n' };

    private static ProceduralWeaponAnimation _lastPwa;
    private static bool _emptyAllowListWarned;

    internal static void Log(string message) => Logger?.LogInfo("[ThermalScope] " + message);
    internal static void Warn(string message) => Logger?.LogWarning("[ThermalScope] " + message);

    /// <summary>当前是否允许热成像瞄具功能介入（Off 关闭）。</summary>
    public static bool IsRuntimeEnabled => !string.Equals(Mode, "Off", StringComparison.OrdinalIgnoreCase);

    /// <summary>解析白名单字符串（逗号/分号/空白分隔，去掉首尾引号）。</summary>
    public static IEnumerable<string> ParseIdList(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) yield break;
        foreach (var part in raw.Split(ListSeparators, StringSplitOptions.RemoveEmptyEntries))
        {
            var id = part.Trim().Trim('"', '\'').Trim();
            if (id.Length > 0) yield return id;
        }
    }

    /// <summary>设置生效白名单集合（由 ThermalScopeAllowListProvider 聚合后推入）。</summary>
    public static void SetAllowListSet(IEnumerable<string> ids)
    {
        AllowedTemplateIds.Clear();
        if (ids != null)
        {
            foreach (var id in ids)
            {
                if (string.IsNullOrWhiteSpace(id)) continue;
                AllowedTemplateIds.Add(id.Trim());
            }
        }

        _emptyAllowListWarned = false;
        if (AllowedTemplateIds.Count == 0)
        {
            Warn("白名单为空 → 功能已关闭：任何瞄具都不会生效，原版行为完全保留");
        }
        else
        {
            Log($"生效白名单 {AllowedTemplateIds.Count} 条 → {string.Join(", ", AllowedTemplateIds)}");
            Log("只有装备这些瞄具时功能才生效；其余瞄具（含游戏原版全部瞄具）保持原版热成像行为");
        }
    }

    public static void SetAllowList(string raw) => SetAllowListSet(ParseIdList(raw));

    private static string GetSightTemplateId(ProceduralWeaponAnimation.SightNBone sight)
    {
        try
        {
            if (sight == null) return null;
            var component = sight.Mod;
            if (component == null) return null;
            var item = component.Item;
            if (item == null) return null;
            return item.StringTemplateId;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>本地玩家的 PWA；bot/其他角色的 PWA 会触发同样的补丁，不能当成“当前玩家”。</summary>
    private static ProceduralWeaponAnimation GetLocalPlayerPwa()
    {
        try
        {
            var me = GamePlayerOwner.MyPlayer;
            return me != null ? me.ProceduralWeaponAnimation : null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>供控制器桥查询：本地玩家当前激活的瞄具里是否有白名单项。</summary>
    internal static bool IsWhitelistedSightActive(out string reason)
    {
        reason = null;
        if (AllowedTemplateIds.Count == 0)
        {
            reason = "白名单为空";
            return false;
        }

        var pwa = GetLocalPlayerPwa();
        if (pwa == null) pwa = _lastPwa;
        if (pwa == null)
        {
            reason = "尚无武器实例（补丁未触发或武器已销毁）";
            return false;
        }

        try
        {
            if (!pwa.gameObject.activeInHierarchy)
            {
                reason = $"武器对象未激活（{pwa.gameObject.name}）";
                return false;
            }

            var sights = pwa.ScopeAimTransforms;
            if (sights == null || sights.Count == 0)
            {
                reason = "ScopeAimTransforms 为空（未装备瞄具）";
                return false;
            }

            for (int i = 0; i < sights.Count; i++)
            {
                var id = GetSightTemplateId(sights[i]);
                if (id != null && AllowedTemplateIds.Contains(id)) return true;
            }

            reason = "当前瞄具不在白名单";
        }
        catch (Exception e)
        {
            reason = $"判定异常 {e.GetType().Name}";
        }
        return false;
    }

    /// <summary>由 InitTransforms / FindAimTransforms 的 postfix 调用：更新本地 PWA 并输出命中诊断。</summary>
    public static void Apply(ProceduralWeaponAnimation pwa, string caller)
    {
        if (pwa == null) return;

        try
        {
            var localPwa = GetLocalPlayerPwa();
            // IL2CPP 对同一 native 对象可能给出不同托管包装；比较 native 指针。
            if (localPwa != null && localPwa.Pointer != pwa.Pointer) return;
            _lastPwa = pwa;

            if (!IsRuntimeEnabled)
            {
                return;
            }

            if (AllowedTemplateIds.Count == 0)
            {
                if (!_emptyAllowListWarned)
                {
                    _emptyAllowListWarned = true;
                    Warn($"{caller}: 白名单为空，功能不启用");
                }
                return;
            }

            var sights = pwa.ScopeAimTransforms;
            if (sights == null || sights.Count == 0)
            {
                var key = $"{caller}: ScopeAimTransforms 为空/未就绪，跳过";
                if (LoggedSights.Add(key)) Log(key);
                return;
            }

            bool anyAllowed = false;
            for (int i = 0; i < sights.Count; i++)
            {
                var sight = sights[i];
                if (sight == null) continue;

                var id = GetSightTemplateId(sight);
                if (id == null) continue;

                bool allowed = AllowedTemplateIds.Contains(id);
                if (allowed) anyAllowed = true;

                if (LoggedSights.Add(id))
                {
                    Log($"{caller}: 瞄具 TemplateId={id} → " +
                        (allowed ? "命中白名单（启用）" : "不在白名单（保持原版热成像行为）"));
                }
            }

            if (!anyAllowed)
            {
                var key = $"{caller}: 当前武器的瞄具均不在白名单，本武器不启用";
                if (LoggedSights.Add(key)) Log(key);
            }
        }
        catch (Exception e)
        {
            Warn($"{caller}: Apply 异常已吞掉：{e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>配置/白名单变更时清空缓存，并释放控制器桥的强制状态。</summary>
    public static void ResetState()
    {
        _lastPwa = null;
        LoggedSights.Clear();
        _emptyAllowListWarned = false;
        ThermalVisionControllerBridge.Reset();
    }
}
