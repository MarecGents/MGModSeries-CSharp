using System;
using System.Collections.Generic;
using EFT.CameraControl;
using EFT.InventoryLogic;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.CrosshairEffectStructure;
using RenderStackStructure.ScopeMaskRenderingStructure;
using UnityEngine;

namespace MGModClient.Services;

/// <summary>
/// 5.0 热成像 × 白名单瞄具的运行时桥。
/// 只在「本地玩家当前瞄具命中白名单 + 主热成像已打开」时，借主控制器的模板/设置
/// 驱动瞄准镜自己的 ThermalVisionController，并解锁镜片与准星的显示状态。
/// 所有状态都可以由 Reset 释放；异常只记录、不向游戏抛出。
/// </summary>
internal static class ThermalVisionControllerBridge
{
    private const string ThermalProperty = "_ThermalVisionOn";

    private static ThermalVisionController _mainController;
    private static ThermalVisionController _opticController;
    private static IThermalVisionComponentTemplate _mainTemplate;
    private static ThermalVisionController _templateAppliedTo;
    private static IThermalVisionComponentTemplate _templateApplied;
    private static bool _mainThermalOn;
    private static bool _opticForcedOn;
    private static bool _lastWanted;
    private static bool _hasLastWanted;
    private static string _lastIdleReason;

    private static CrosshairEffectController _forcedCrosshairController;
    private static bool _hasForcedCrosshair;

    private static readonly List<Material> ReticleMaterials = new List<Material>();
    private static readonly List<MaterialValue> ReticleOriginals = new List<MaterialValue>();
    private static readonly List<MaterialValue> LensOriginals = new List<MaterialValue>();
    private static readonly List<OpticSight> RegisteredSights = new List<OpticSight>();
    private static readonly List<CollimatorState> Collimators = new List<CollimatorState>();
    private static readonly HashSet<string> WarnedKeys = new HashSet<string>(StringComparer.Ordinal);
    private static Texture _cachedMarkTexture;
    private static float _cachedMarkLightness = -1f;
    private static bool _loggedMarkRestore;

    private sealed class MaterialValue
    {
        public Material Material;
        public float Original;
    }

    private sealed class CollimatorState
    {
        public CollimatorSight Sight;
        public Renderer Renderer;
        public Material Material;
        public bool HasSavedMaterial;
        public float SavedMaterial;
        public bool HasSavedBlock;
        public MaterialPropertyBlock SavedBlock;
    }

    private static void Log(string message) => ThermalScopeProbeService.Log(message);
    private static void Warn(string message) => ThermalScopeProbeService.Warn(message);

    private static void WarnOnce(string key, string message)
    {
        if (WarnedKeys.Add(key)) Warn(message);
    }

    private static bool RuntimeEnabled => ThermalScopeProbeService.IsRuntimeEnabled;

    internal static bool IsOverrideActive() => WantsOpticOverride(out _);
    internal static Texture CachedMarkTexture => _cachedMarkTexture;
    internal static float CachedMarkLightness => _cachedMarkLightness;

    private static bool WantsOpticOverride(out string reason)
    {
        reason = null;
        if (!RuntimeEnabled)
        {
            reason = "热成像瞄具功能已关闭";
            return false;
        }
        if (!_mainThermalOn)
        {
            reason = "主热成像未开启";
            return false;
        }
        if (!ThermalScopeProbeService.IsWhitelistedSightActive(out reason))
        {
            if (string.IsNullOrEmpty(reason)) reason = "当前瞄具不在白名单";
            return false;
        }
        return true;
    }

    /// <summary>由 CrosshairEffectController.SetThermalVisionOn 的 postfix 调用。</summary>
    public static void OnCrosshairThermalSwitch(CrosshairEffectController controller, object[] args)
    {
        try
        {
            if (controller == null || args == null || args.Length < 2) return;

            bool isOn = args[1] is bool value && value;
            string cameraName = args[0]?.ToString() ?? string.Empty;
            bool isMainCamera = cameraName.StartsWith("MainCamera", StringComparison.OrdinalIgnoreCase);

            if (isMainCamera)
            {
                SetMainThermalState(isOn);
            }

            if (!isOn)
            {
                // 主相机已在上面处理；非主相机关闭时不动，由 Update 的统一状态机决定。
                return;
            }

            if (!RuntimeEnabled || (!isMainCamera && !_mainThermalOn)) return;
            if (!ThermalScopeProbeService.IsWhitelistedSightActive(out _)) return;

            OverrideCrosshair(controller);
            ApplyReticleLocks();
            PumpOpticMaterials();
            ApplyCollimatorOverrides();
            ThermalReticleOverlay.Refresh();
        }
        catch (Exception e)
        {
            WarnOnce("crosshair-switch:" + e.GetType().Name, $"SetThermalVisionOn 回调异常: {e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>由 ThermalVisionController.Update 的 postfix 调用。</summary>
    public static void OnControllerUpdate(ThermalVisionController controller)
    {
        try
        {
            if (controller == null) return;

            bool isOptic;
            try { isOptic = controller._isOptic; }
            catch (Exception e)
            {
                WarnOnce("is-optic:" + e.GetType().Name, $"读取 ThermalVisionController._isOptic 失败: {e.GetType().Name}: {e.Message}");
                return;
            }

            if (!isOptic)
            {
                _mainController = controller;
                // 以控制器的真实 On 为准同步状态：Reset()（配置/白名单变化）后即使热成像仍开着，
                // 下一帧主控制器 Update 也会重新武装，避免必须手动关闭再打开热成像才能恢复。
                SetMainThermalState(SafeOn(controller));
                return;
            }

            _opticController = controller;

            bool wanted = WantsOpticOverride(out string reason);
            if (!wanted)
            {
                EnterIdle(reason);
                return;
            }

            if (!_lastWanted || !_hasLastWanted)
            {
                Log("ThermalVisionController: 白名单瞄具命中，开始接管 optic 控制器（主热成像开）");
            }
            _lastWanted = true;
            _hasLastWanted = true;
            _lastIdleReason = null;

            ApplyTemplateIfNeeded(controller);
            BorrowSettings(controller);

            if (!SafeOn(controller))
            {
                try
                {
                    controller.SetImmediate(true);
                    _opticForcedOn = true;
                    Log("optic ThermalVisionController: 已强制开启（借用主热成像模板）");
                }
                catch (Exception e)
                {
                    WarnOnce("set-immediate:" + e.GetType().Name, $"optic SetImmediate(true) 失败，改用 StartSwitch: {e.GetType().Name}: {e.Message}");
                    try
                    {
                        controller.StartSwitch(true);
                        _opticForcedOn = true;
                        Log("optic ThermalVisionController: 已开始开启切换（StartSwitch）");
                    }
                    catch (Exception e2)
                    {
                        WarnOnce("force-on:" + e2.GetType().Name, $"强制开启 optic 热成像失败: {e2.GetType().Name}: {e2.Message}");
                    }
                }
            }
            else if (_opticForcedOn)
            {
                // 已处于我们强制的开启状态；保持即可。
            }

            ApplyReticleLocks();
            PumpOpticMaterials();
            ApplyCollimatorOverrides();
            ThermalReticleOverlay.Refresh();
            if (_forcedCrosshairController != null) OverrideCrosshair(_forcedCrosshairController);
        }
        catch (Exception e)
        {
            WarnOnce("controller-update:" + e.GetType().Name, $"Update 回调异常: {e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>由 ThermalVisionController.ApplySettings 的 postfix 调用。</summary>
    public static void OnSettingsApplied(ThermalVisionController controller, object[] args)
    {
        try
        {
            if (controller == null || args == null || args.Length == 0) return;
            if (!(args[0] is IThermalVisionComponentTemplate template)) return;

            bool isOptic;
            try { isOptic = controller._isOptic; }
            catch { return; }

            // 只记录主控制器的模板；optic 自己应用模板的调用不能覆盖主模板。
            if (isOptic) return;
            _mainController = controller;

            if (!ReferenceEquals(_mainTemplate, template))
            {
                _mainTemplate = template;
                Log("已捕获主热成像 IThermalVisionComponentTemplate（供白名单 optic 借用）");
            }
        }
        catch (Exception e)
        {
            WarnOnce("settings-applied:" + e.GetType().Name, $"ApplySettings 回调异常: {e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>由 ScopeOverlayRenderer.Render 的 postfix 调用：解锁镜片/分划材质。</summary>
    public static void OnScopeOverlayRendered(ScopeOverlayRenderer overlay)
    {
        try
        {
            if (overlay == null || !WantsOpticOverride(out _)) return;

            Material lensMaterial = overlay._lensMaterial;
            if (lensMaterial != null) LockLensMaterial(lensMaterial);

            MaterialPropertyBlock lensBlock = overlay._lensPropertyBlock;
            if (lensBlock != null)
            {
                try { lensBlock.SetFloat(ThermalProperty, 0f); }
                catch (Exception e) { WarnOnce("lens-block:" + e.GetType().Name, $"镜片属性块写入失败: {e.GetType().Name}: {e.Message}"); }
            }

            ThermalReticleOverlay.Refresh();
        }
        catch (Exception e)
        {
            WarnOnce("scope-overlay:" + e.GetType().Name, $"ScopeOverlayRenderer.Render 回调异常: {e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>由 CrosshairEffect.Render 及各 Draw*Crosshair 的 prefix 调用。</summary>
    public static void PrepareCrosshair(CrosshairEffect effect, string caller)
    {
        try
        {
            if (effect == null || !WantsOpticOverride(out _)) return;

            if (!effect.IsEnabled) effect.IsEnabled = true;

            MaterialPropertyBlock block = effect._propertyBlock;
            if (block == null) return;
            try
            {
                block.SetFloat(CrosshairShaderIds.NormalHideness, 0f);
                block.SetFloat(CrosshairShaderIds.MarkLightness, 1f);
            }
            catch (Exception e)
            {
                WarnOnce("crosshair-block:" + e.GetType().Name, $"{caller}: 准星属性块写入失败: {e.GetType().Name}: {e.Message}");
            }
            PumpOpticMaterials();
            ApplyCollimatorOverrides();
        }
        catch (Exception e)
        {
            WarnOnce("crosshair-render:" + e.GetType().Name, $"{caller}: 准星预处理异常: {e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>由 OpticSight.OnEnable / Awake 的 postfix 调用：登记并解锁分划材质。</summary>
    public static void OnOpticSightReady(OpticSight sight, string caller)
    {
        try
        {
            if (sight == null) return;

            try
            {
                var data = sight.GetComponentsInChildren<ScopeData>(true);
                for (int i = 0; i < data.Length; i++)
                {
                    var scope = data[i];
                    if (scope == null) continue;
                    var reticle = scope.Reticle;
                    if (reticle == null) continue;
                    Material material = reticle.Material;
                    if (material != null) RegisterReticleMaterial(material);
                }
            }
            catch (Exception e)
            {
                WarnOnce("sight-components:" + e.GetType().Name, $"{caller}: 读取 ScopeData 失败: {e.GetType().Name}: {e.Message}");
            }

            RegisterOpticSight(sight);
            PumpOpticMaterials();

            if (WantsOpticOverride(out _)) ApplyReticleLocks();
            ThermalReticleOverlay.Refresh();
        }
        catch (Exception e)
        {
            WarnOnce("sight-register:" + e.GetType().Name, $"{caller}: OpticSight 注册异常: {e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>由插件在配置/白名单变化时调用：释放所有强制状态并清空桥内引用。</summary>
    public static void Reset()
    {
        ReleaseOptic("配置/白名单已重置");
        ForgetCrosshairOverride();
        ForgetOriginalMaterials();
        ForgetCollimatorOverrides();
        ThermalReticleOverlay.Clear();
        ReticleMaterials.Clear();
        RegisteredSights.Clear();
        Collimators.Clear();
        _cachedMarkTexture = null;
        _cachedMarkLightness = -1f;
        _loggedMarkRestore = false;
        _mainController = null;
        _opticController = null;
        _mainTemplate = null;
        _templateAppliedTo = null;
        _templateApplied = null;
        _mainThermalOn = false;
        _opticForcedOn = false;
        _lastWanted = false;
        _hasLastWanted = false;
        _lastIdleReason = null;
        WarnedKeys.Clear();
    }

    private static void SetMainThermalState(bool isOn)
    {
        if (_mainThermalOn == isOn) return;
        _mainThermalOn = isOn;
        Log(isOn ? "主热成像状态: 开" : "主热成像状态: 关");
        // 强制状态的释放交给 ThermalVisionController.Update 的 postfix：
        // 与主热成像自己的开启/关闭走同一更新节拍，避免在准星状态回调里重入控制器。
    }

    private static void EnterIdle(string reason)
    {
        if (_opticForcedOn) ReleaseOptic(reason ?? "当前不满足接管条件");
        // 不要恢复进入接管前的快照：若热成像是在“未开镜”时开启的，快照里
        // 准星/分划是禁用或带热成像标记的状态；退出时恢复它会让仍在开镜中的
        // 准星消失，直到松镜再重开才由游戏重新初始化。这里只停止接管，
        // 保留可见状态（与参考实现一致），让游戏自己的关热成像流程接管。
        ForgetCrosshairOverride();
        ForgetOriginalMaterials();
        ForgetCollimatorOverrides();
        ThermalReticleOverlay.Clear();
        _templateAppliedTo = null;
        _templateApplied = null;

        bool wasWanted = _lastWanted;
        _lastWanted = false;
        _hasLastWanted = true;
        if (wasWanted || !string.Equals(_lastIdleReason, reason, StringComparison.Ordinal))
        {
            _lastIdleReason = reason;
            if (wasWanted) Log("停止接管 optic 控制器：" + (reason ?? "当前不满足接管条件"));
        }
    }

    private static void ApplyTemplateIfNeeded(ThermalVisionController optic)
    {
        if (_mainTemplate == null)
        {
            WarnOnce("no-template", "主热成像模板尚未捕获，等待 ThermalVisionController.ApplySettings");
            return;
        }
        if (ReferenceEquals(_templateAppliedTo, optic) && ReferenceEquals(_templateApplied, _mainTemplate)) return;

        try
        {
            optic.ApplySettings(_mainTemplate);
            _templateAppliedTo = optic;
            _templateApplied = _mainTemplate;
            Log("optic ThermalVisionController: 已应用主热成像模板");
        }
        catch (Exception e)
        {
            WarnOnce("apply-template:" + e.GetType().Name, $"应用主热成像模板失败: {e.GetType().Name}: {e.Message}");
        }
    }

    private static void BorrowSettings(ThermalVisionController optic)
    {
        try
        {
            if (optic._settings == null && _mainController != null && _mainController._settings != null)
            {
                optic._settings = _mainController._settings;
                Log("optic ThermalVisionController: 借用主热成像 _settings");
            }
        }
        catch (Exception e)
        {
            WarnOnce("borrow-settings:" + e.GetType().Name, $"借用 _settings 失败: {e.GetType().Name}: {e.Message}");
        }

        try
        {
            if (optic._textureMaskEffect == null && _mainController != null && _mainController._textureMaskEffect != null)
            {
                optic._textureMaskEffect = _mainController._textureMaskEffect;
                Log("optic ThermalVisionController: 借用主热成像 _textureMaskEffect");
            }
        }
        catch (Exception e)
        {
            WarnOnce("borrow-mask:" + e.GetType().Name, $"借用 _textureMaskEffect 失败: {e.GetType().Name}: {e.Message}");
        }
    }

    private static void ReleaseOptic(string reason)
    {
        if (!_opticForcedOn)
        {
            _templateAppliedTo = null;
            _templateApplied = null;
            return;
        }

        var optic = _opticController;
        try
        {
            if (optic != null && SafeOn(optic)) optic.SetImmediate(false);
        }
        catch (Exception e)
        {
            WarnOnce("release-optic:" + e.GetType().Name, $"关闭 optic 热成像失败: {e.GetType().Name}: {e.Message}");
        }

        _opticForcedOn = false;
        _templateAppliedTo = null;
        _templateApplied = null;
        Log("optic ThermalVisionController: 已撤回强制开启（" + (reason ?? "当前不满足接管条件") + "）");
    }

    private static bool SafeOn(ThermalVisionController controller)
    {
        try { return controller != null && controller.On; }
        catch { return false; }
    }

    private static void OverrideCrosshair(CrosshairEffectController controller)
    {
        if (controller == null) return;

        try
        {
            if (_hasForcedCrosshair && !ReferenceEquals(_forcedCrosshairController, controller))
            {
                ForgetCrosshairOverride();
            }

            if (!_hasForcedCrosshair)
            {
                _forcedCrosshairController = controller;
                _hasForcedCrosshair = true;
            }

            try
            {
                controller._isThermalVisionOn = false;
                controller.Apply();
            }
            catch (Exception e)
            {
                WarnOnce("crosshair-apply:" + e.GetType().Name, $"CrosshairEffectController.Apply 失败: {e.GetType().Name}: {e.Message}");
            }

            if (!controller.IsEnabled) controller.IsEnabled = true;

            var effect = controller._effect;
            if (effect != null && !effect.IsEnabled) effect.IsEnabled = true;
        }
        catch (Exception e)
        {
            WarnOnce("crosshair-override:" + e.GetType().Name, $"强制准星可见失败: {e.GetType().Name}: {e.Message}");
        }
    }

    private static void ForgetCrosshairOverride()
    {
        _forcedCrosshairController = null;
        _hasForcedCrosshair = false;
    }

    /// <summary>由 CrosshairEffect.Render / RenderOptic 的 postfix 调用：补回热成像下丢失的分划纹理。</summary>
    public static void OnCrosshairRendered(CrosshairEffect effect, string caller)
    {
        try
        {
            if (effect == null || !WantsOpticOverride(out _)) return;
            PumpOpticMaterials();
            ApplyCollimatorOverrides();
        }
        catch (Exception e)
        {
            WarnOnce("crosshair-post:" + e.GetType().Name, $"{caller}: 准星渲染后处理异常: {e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>由 CollimatorSight.OnEnable 的 postfix 调用：登记全息/红点的分划材质与渲染器。</summary>
    public static void OnCollimatorSightReady(CollimatorSight sight, string caller)
    {
        try
        {
            if (sight == null) return;
            RegisterCollimator(sight);
            if (WantsOpticOverride(out _)) ApplyCollimatorOverrides();
        }
        catch (Exception e)
        {
            WarnOnce("collimator-register:" + e.GetType().Name, $"{caller}: CollimatorSight 注册异常: {e.GetType().Name}: {e.Message}");
        }
    }

    private static void RegisterOpticSight(OpticSight sight)
    {
        for (int i = 0; i < RegisteredSights.Count; i++)
        {
            if (ReferenceEquals(RegisteredSights[i], sight)) return;
        }
        RegisteredSights.Add(sight);
    }

    private static void RegisterCollimator(CollimatorSight sight)
    {
        for (int i = 0; i < Collimators.Count; i++)
        {
            if (!ReferenceEquals(Collimators[i].Sight, sight)) continue;
            try
            {
                if (Collimators[i].Renderer == null) Collimators[i].Renderer = sight.Renderer;
                if (Collimators[i].Material == null) Collimators[i].Material = sight.Material;
            }
            catch { }
            return;
        }

        var state = new CollimatorState { Sight = sight };
        try { state.Renderer = sight.Renderer; } catch { }
        try { state.Material = sight.Material; } catch { }
        Collimators.Add(state);
    }

    /// <summary>
    /// 只处理当前白名单瞄具命中的状态：给 CollimatorSight 的材质/属性块清掉热成像标记，
    /// 保留全息/红点自己的分划显示；退出接管时恢复进入前的材质与属性块。
    /// </summary>
    private static void ApplyCollimatorOverrides()
    {
        if (Collimators.Count == 0) return;

        for (int i = Collimators.Count - 1; i >= 0; i--)
        {
            var state = Collimators[i];
            try
            {
                if (state.Sight == null)
                {
                    Collimators.RemoveAt(i);
                    continue;
                }

                if (state.Renderer == null)
                {
                    try { state.Renderer = state.Sight.Renderer; } catch { }
                }
                if (state.Material == null)
                {
                    try { state.Material = state.Sight.Material; } catch { }
                }

                if (state.Material != null)
                {
                    try
                    {
                        if (state.Material.HasProperty(ThermalProperty))
                        {
                            if (!state.HasSavedMaterial)
                            {
                                state.SavedMaterial = state.Material.GetFloat(ThermalProperty);
                                state.HasSavedMaterial = true;
                            }
                            state.Material.SetFloat(ThermalProperty, 0f);
                        }
                    }
                    catch (Exception e)
                    {
                        WarnOnce("collimator-material:" + e.GetType().Name, $"CollimatorSight 材质写入失败: {e.GetType().Name}: {e.Message}");
                    }
                }

                if (state.Renderer != null)
                {
                    try
                    {
                        if (!state.HasSavedBlock)
                        {
                            var originalBlock = new MaterialPropertyBlock();
                            state.Renderer.GetPropertyBlock(originalBlock);
                            state.SavedBlock = originalBlock;
                            state.HasSavedBlock = true;
                        }

                        var block = new MaterialPropertyBlock();
                        state.Renderer.GetPropertyBlock(block);
                        block.SetFloat(ThermalProperty, 0f);
                        state.Renderer.SetPropertyBlock(block);
                    }
                    catch (Exception e)
                    {
                        WarnOnce("collimator-block:" + e.GetType().Name, $"CollimatorSight 属性块写入失败: {e.GetType().Name}: {e.Message}");
                    }
                }
            }
            catch (Exception e)
            {
                WarnOnce("collimator-apply:" + e.GetType().Name, $"CollimatorSight 处理异常: {e.GetType().Name}: {e.Message}");
            }
        }
    }

    private static void ForgetCollimatorOverrides()
    {
        if (Collimators.Count == 0) return;
        for (int i = 0; i < Collimators.Count; i++)
        {
            var state = Collimators[i];
            // 与准星/镜片材质相同：不把热成像开启前的 _ThermalVisionOn 快照写回去。
            // 退出接管后保持清零状态（也是非热成像下的正常显示状态），避免仍在
            // 开镜时把分划切回热成像/隐藏状态。
            state.HasSavedMaterial = false;
            state.HasSavedBlock = false;
            state.SavedBlock = null;
        }
    }

    internal static OpticSight CurrentOpticSight()
    {
        try
        {
            if (!CameraManager.Exist) return null;
            var manager = CameraManager.Instance;
            if (manager == null) return null;
            var opticManager = manager.OpticCameraManager;
            if (opticManager == null) return null;
            return opticManager.CurrentOpticSight;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 从已启用相机画面的 OpticSight.Material 缓存 _MarkTex / _MarkLightness；
    /// 当前白名单瞄具的材质在热成像切换后若丢失 _MarkTex，则补回缓存的纹理。
    /// </summary>
    private static void PumpOpticMaterials()
    {
        try
        {
            for (int i = RegisteredSights.Count - 1; i >= 0; i--)
            {
                var sight = RegisteredSights[i];
                if (sight == null)
                {
                    RegisteredSights.RemoveAt(i);
                    continue;
                }

                try
                {
                    if (!sight._hasCameraFeed) continue;
                    var material = sight.Material;
                    if (material == null) continue;

                    var texture = material.GetTexture("_MarkTex");
                    if (texture != null) _cachedMarkTexture = texture;

                    float lightness = material.GetFloat("_MarkLightness");
                    if (lightness > 0f && lightness < 100f) _cachedMarkLightness = lightness;
                }
                catch { }
            }

            if (!WantsOpticOverride(out _) || _cachedMarkTexture == null) return;
            var current = CurrentOpticSight();
            if (current == null) return;
            var currentMaterial = current.Material;
            if (currentMaterial == null) return;
            if (!currentMaterial.HasProperty("_MarkTex")) return;
            if (currentMaterial.GetTexture("_MarkTex") != null) return;

            currentMaterial.SetTexture("_MarkTex", _cachedMarkTexture);
            if (_cachedMarkLightness > 0f) currentMaterial.SetFloat("_MarkLightness", _cachedMarkLightness);
            if (!_loggedMarkRestore)
            {
                _loggedMarkRestore = true;
                Log("已为当前瞄具补回 _MarkTex / _MarkLightness（热成像切换后分划材质丢失）");
            }
        }
        catch (Exception e)
        {
            WarnOnce("pump-material:" + e.GetType().Name, $"准星材质缓存/恢复异常: {e.GetType().Name}: {e.Message}");
        }
    }

    private static void LockLensMaterial(Material material)
    {
        try
        {
            if (material == null) return;
            bool hasProperty;
            try { hasProperty = material.HasProperty(ThermalProperty); }
            catch { hasProperty = false; }

            if (hasProperty)
            {
                LockThermalProperty(material, LensOriginals);
            }
            else
            {
                // 不依赖 HasProperty：与参考实现一致，镜片材质的热成像标记直接清零。
                material.SetFloat(ThermalProperty, 0f);
            }
        }
        catch (Exception e)
        {
            WarnOnce("lock-lens:" + e.GetType().Name, $"解锁镜片材质失败: {e.GetType().Name}: {e.Message}");
        }
    }

    private static void RegisterReticleMaterial(Material material)
    {
        if (material == null) return;
        for (int i = 0; i < ReticleMaterials.Count; i++)
        {
            if (ReferenceEquals(ReticleMaterials[i], material)) return;
        }
        ReticleMaterials.Add(material);
    }

    private static void ApplyReticleLocks()
    {
        if (ReticleMaterials.Count == 0) return;
        for (int i = 0; i < ReticleMaterials.Count; i++)
        {
            Material material = ReticleMaterials[i];
            if (material != null) LockThermalProperty(material, ReticleOriginals);
        }
    }

    private static void LockThermalProperty(Material material, List<MaterialValue> originals)
    {
        try
        {
            if (material == null) return;

            bool hasProperty;
            try { hasProperty = material.HasProperty(ThermalProperty); }
            catch { return; }
            if (!hasProperty) return;

            for (int i = 0; i < originals.Count; i++)
            {
                if (ReferenceEquals(originals[i].Material, material))
                {
                    material.SetFloat(ThermalProperty, 0f);
                    return;
                }
            }

            float original = material.GetFloat(ThermalProperty);
            originals.Add(new MaterialValue { Material = material, Original = original });
            material.SetFloat(ThermalProperty, 0f);
        }
        catch (Exception e)
        {
            WarnOnce("lock-material:" + e.GetType().Name, $"写入材质 {ThermalProperty}=0 失败: {e.GetType().Name}: {e.Message}");
        }
    }

    private static void ForgetOriginalMaterials()
    {
        // 不写回进入热成像前的值（可能是在开镜前捕获到的热成像标记=1），
        // 只丢弃快照；材质保持 _ThermalVisionOn=0，下一次接管时重新捕获。
        ReticleOriginals.Clear();
        LensOriginals.Clear();
    }
}
