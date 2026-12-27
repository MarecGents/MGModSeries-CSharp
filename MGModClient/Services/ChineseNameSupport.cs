using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using EFT;
using EFT.UI;
using HarmonyLib;
using Il2CppSystem.Text.RegularExpressions;
using SPTushonka.Reflection.Patching;
using TMPro;

namespace MGModClient.Services;

/// <summary>
/// 中文名称支持（预设名 / 玩家昵称）——SPT 5.0 / IL2CPP 版。
///
/// 背景：
///  - 枪械预设、装备预设、弹匣预设的改名窗口，以及昵称输入，都使用 <see cref="ValidationInputField"/>；
///  - 其实例上的 <c>_validationType</c> 为 <see cref="EValidationType.BuildName"/> / <see cref="EValidationType.NickName"/>，
///    白名单只含 Latin（a-zA-Z）等，不含 CJK；
///  - 输入不匹配时 <c>_replacer</c> 会把非法字符删掉 → 表现为“中文打不进去”。
///
/// 补丁：
///  P1：<see cref="ValidationInputField.Init"/> 后置，仅在含 Latin 位的文本类字段上重建
///      <c>_validator</c>/<c>_replacer</c>，追加 CJK 范围（5.0 的 GetRegexStringFrom 已内联进 Init，不能直接补）。
///  P2：<see cref="LocalizationManager.UpdateFonts(string)"/> 后置，在“当前语言非中文”时把 SimSun
///      挂到所有 UI 字体的 fallback 表（语言=简体中文时游戏自身已挂好，无需干预）。
///
/// 设计约束：只改内存态正则/字体 fallback，不修改任何文件与资源；异常绝不上抛。
/// </summary>
public static class ChineseNameSupport
{
    private const string CjkRange = "\\u4e00-\\u9fff";   // CJK 统一表意文字（BMP）

    private static ManualLogSource _logger;
    private static bool _installed;
    private static readonly HashSet<string> LoggedValidationTypes = new(StringComparer.Ordinal);

    /// <summary>是否放开字符校验（对应配置项 Chinese Names Enable）。</summary>
    public static bool RegexEnabled { get; set; } = true;

    /// <summary>是否强制挂中文字体 fallback（对应配置项 Chinese Names Force Font Fallback）。</summary>
    public static bool FontFallbackEnabled { get; set; } = true;

    private static void Log(string m)
    {
        if (_logger != null) _logger.LogInfo("[ChineseNames] " + m);
        else Console.WriteLine("[ChineseNames] " + m);
    }

    private static void Warn(string m)
    {
        if (_logger != null) _logger.LogWarning("[ChineseNames] " + m);
        else Console.WriteLine("[ChineseNames][WARN] " + m);
    }

    /// <summary>安装全部模块补丁。逐条独立，返回成功安装的数量。</summary>
    public static int Install(ManualLogSource logger)
    {
        _logger = logger;
        if (_installed)
        {
            Log("补丁已安装过，跳过重复安装");
            return 0;
        }

        _installed = true;
        int ok = 0;

        // P1：字符白名单（5.0 走 Init postfix；GetRegexStringFrom 已被内联，不能作目标）
        ok += TryEnable(new ValidationRegexInitPatch(), "P1.ValidationInputField.Init");

        // P2：字体 fallback
        ok += TryEnable(new LocalizationFontPatch(), "P2.LocalizationManager.UpdateFonts");

        Log($"补丁安装结果：{ok}/2 成功");
        return ok;
    }

    private static int TryEnable(ModulePatch patch, string tag)
    {
        try
        {
            patch.Enable();
            Log($"{tag}: 安装成功");
            return 1;
        }
        catch (Exception e)
        {
            Warn($"{tag}: 安装失败 {e.GetType().Name}: {e.Message}");
            return 0;
        }
    }

    // ---------- P1：ValidationInputField.Init postfix ----------

    /// <summary>由 ValidationRegexInitPatch 调用。异常已被 TryEnable 隔离一层，这里再兜底。</summary>
    internal static void OnInitPostfix(ValidationInputField field)
    {
        if (!RegexEnabled || field == null) return;

        try
        {
            var validationType = field._validationType;

            // 只影响“文本类”字段（含 Latin 位）；纯数字输入框保持原白名单。
            if ((validationType & EValidationType.Latin) == 0) return;

            // 幂等：Init 可能被多次调用；已追加过 CJK 就不再重建。
            string existingPattern = null;
            var existingValidator = field._validator;
            if (existingValidator != null) existingPattern = existingValidator.ToString();
            if (!string.IsNullOrEmpty(existingPattern) &&
                existingPattern.IndexOf(CjkRange, StringComparison.Ordinal) >= 0)
            {
                return;
            }

            string allowed = BuildAllowedPattern(validationType);

            // 兜底：从现成 validator pattern（^[...]+$）里取出字符类；若 5.0 的 _regexPairs 不适用。
            if (string.IsNullOrEmpty(allowed) && !string.IsNullOrEmpty(existingPattern))
            {
                int open = existingPattern.IndexOf('[');
                int close = existingPattern.LastIndexOf(']');
                if (open >= 0 && close > open)
                {
                    allowed = existingPattern.Substring(open + 1, close - open - 1);
                }
            }

            if (string.IsNullOrEmpty(allowed))
            {
                Warn($"P1: 无法得到 {validationType} 的原始白名单，保持原正则");
                return;
            }

            if (allowed.IndexOf(CjkRange, StringComparison.Ordinal) < 0)
            {
                allowed += CjkRange;
            }

            // 与游戏原逻辑一致：validator 校验整串，replacer 删除非法字符。
            // 5.0 的 Regex 是 Il2CppSystem.Text.RegularExpressions.Regex（不是 .NET 的 Regex）。
            field._validator = new Regex("^[" + allowed + "]+$");
            field._replacer = new Regex("[^" + allowed + "]");

            if (LoggedValidationTypes.Add(validationType.ToString()))
            {
                Log($"P1: 已为 {validationType} 追加 CJK 白名单");
            }

            // Init 内原本已按旧正则校验过文本；重建后重新校验一次。
            field.ValidateCurrentInput();
        }
        catch (Exception e)
        {
            Warn("P1: Init postfix 异常已吞掉: " + e.GetType().Name + ": " + e.Message);
        }
    }

    /// <summary>按 5.0 ValidationInputField._regexPairs 拼出当前 validationType 的字符类。</summary>
    private static string BuildAllowedPattern(EValidationType validationType)
    {
        var pairs = ValidationInputField._regexPairs;
        if (pairs == null || pairs.Length == 0) return null;

        var builder = new System.Text.StringBuilder();
        for (int i = 0; i < pairs.Length; i++)
        {
            var pair = pairs[i];
            if (pair == null || string.IsNullOrEmpty(pair.Regex)) continue;

            // 对应旧版 validationType.HasFlagNoBox(pair.Type)；_regexPairs 的 Type 为独立位。
            if ((validationType & pair.Type) == pair.Type)
            {
                builder.Append(pair.Regex);
            }
        }

        return builder.ToString();
    }

    // ---------- P2：LocalizationManager.UpdateFonts postfix ----------

    /// <summary>由 LocalizationFontPatch 调用。</summary>
    internal static void OnUpdateFontsPostfix(LocalizationManager instance, string localeType)
    {
        if (!FontFallbackEnabled) return;

        try
        {
            if (string.Equals(localeType, "ch", StringComparison.OrdinalIgnoreCase)) return;

            var lm = instance ?? LocalizationManager.Instance;
            if (lm == null) return;

            var languageFallbacks = lm._languageSpecificFallBacks;
            if (languageFallbacks == null ||
                !languageFallbacks.TryGetValue("ch", out var simsun) ||
                simsun == null)
            {
                return;
            }

            var fonts = lm._allFonts;
            if (fonts == null) return;

            int added = 0;
            foreach (var font in fonts)
            {
                if (font == null) continue;

                var list = font.fallbackFontAssetTable;
                if (list == null)
                {
                    // 5.0 属性类型是 Il2CppSystem.Collections.Generic.List<TMP_FontAsset>，不能赋 .NET List。
                    list = new Il2CppSystem.Collections.Generic.List<TMP_FontAsset>();
                    font.fallbackFontAssetTable = list;
                }

                if (!list.Contains(simsun))
                {
                    list.Add(simsun);
                    added++;
                }
            }

            if (added > 0)
            {
                Log($"P2: SimSun 已挂为 fallback → {added} 个字体（当前语言 {localeType}）");
            }
        }
        catch (Exception e)
        {
            Warn("P2: UpdateFonts postfix 异常已吞掉: " + e.GetType().Name + ": " + e.Message);
        }
    }
}

/// <summary>5.0：ValidationInputField.Init postfix（GetRegexStringFrom 已内联，不可补）。</summary>
internal sealed class ValidationRegexInitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ValidationInputField), nameof(ValidationInputField.Init), Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(ValidationInputField __instance)
        => ChineseNameSupport.OnInitPostfix(__instance);
}

/// <summary>5.0：LocalizationManager.UpdateFonts(string) postfix。</summary>
internal sealed class LocalizationFontPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(LocalizationManager), nameof(LocalizationManager.UpdateFonts),
            new[] { typeof(string) });

    [PatchPostfix]
    private static void Postfix(LocalizationManager __instance, string localeType)
        => ChineseNameSupport.OnUpdateFontsPostfix(__instance, localeType);
}
