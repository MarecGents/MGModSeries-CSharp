using System;
using System.Reflection;
using BepInEx.Logging;
using EFT.Animations;
using EFT.CameraControl;
using HarmonyLib;
using RenderStackStructure.CrosshairFeatureStructure;
using RenderStackStructure.ImageEffects.CrosshairEffectStructure;
using RenderStackStructure.ScopeMaskRenderingStructure;
using SPTushonka.Reflection.Patching;

namespace MGModClient.Services;

/// <summary>
/// 热成像 × 白名单瞄具的补丁安装器（SPT 5.0 / IL2CPP）。
///
/// 5.0 的主热成像由 ThermalVisionController 驱动；旧 MonoBehaviour ThermalVision.OnPreCull
/// 不再作为主路径。这里改为：
///  A1：在 ThermalVisionController.Update / ApplySettings 与 CrosshairEffectController.SetThermalVisionOn
///      上接入 ThermalVisionControllerBridge，由桥按白名单接管 optic 的 ThermalVisionController；
///  A2：在 ScopeOverlayRenderer.Render / CrosshairEffect.Render / OpticSight 生命周期上
///      解锁镜片和分划材质、强制准星可见。
/// 每个补丁独立 try/catch，单个失败不影响其余；异常不向游戏抛出。
/// </summary>
public static class ThermalScopePatch
{
    private static ManualLogSource _logger;
    private static bool _installed;

    private static void Log(string m) => _logger?.LogInfo("[ThermalScope] " + m);
    private static void Warn(string m) => _logger?.LogWarning("[ThermalScope] " + m);

    /// <summary>安装全部 ModulePatch，逐条独立，返回成功数量。</summary>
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
        int total = 0;

        TryEnable(new ThermalInitTransformsPatch(), "P1.InitTransforms", ref ok, ref total);
        TryEnable(new ThermalFindAimTransformsPatch(), "P2.FindAimTransforms", ref ok, ref total);
        TryEnable(new ThermalControllerUpdatePatch(), "C1.ThermalVisionController.Update", ref ok, ref total);
        TryEnable(new ThermalControllerApplySettingsPatch(), "C2.ThermalVisionController.ApplySettings", ref ok, ref total);
        TryEnable(new ThermalCrosshairThermalStatePatch(), "C3.CrosshairEffectController.SetThermalVisionOn", ref ok, ref total);
        TryEnable(new ThermalScopeOverlayRenderPatch(), "V1.ScopeOverlayRenderer.Render", ref ok, ref total);
        TryEnable(new ThermalCrosshairRenderPatch(), "V2.CrosshairEffect.Render", ref ok, ref total);
        TryEnable(new ThermalOpticSightEnablePatch(), "V3.OpticSight.OnEnable", ref ok, ref total);
        TryEnable(new ThermalOpticSightAwakePatch(), "V4.OpticSight.Awake", ref ok, ref total);
        TryEnable(new ThermalCrosshairRenderOpticPatch(), "V5.CrosshairEffect.RenderOptic", ref ok, ref total);
        TryEnable(new ThermalCollimatorSightEnablePatch(), "H1.CollimatorSight.OnEnable", ref ok, ref total);
        TryEnable(new ThermalFeatureRendererRenderPatch(), "R1.CrosshairFeatureRenderer.Render", ref ok, ref total);
        TryEnable(new ThermalFeatureRendererTexturePatch(), "R2.CrosshairFeatureRenderer.CreateCrosshairTexture", ref ok, ref total);
        TryEnable(new ThermalOpticControllerSetPatch(), "R3.CrosshairOpticController.SetCrosshair", ref ok, ref total);

        if (ThermalScopeProbeService.IsRuntimeEnabled && !string.Equals(ThermalScopeProbeService.Mode, "ForwardAlpha", StringComparison.OrdinalIgnoreCase))
        {
            Log($"配置模式 '{ThermalScopeProbeService.Mode}' 已兼容映射到 ThermalVisionController 接管路径（旧 ForwardAlpha/Global/Material 常量不再有独立行为）");
        }
        Log($"补丁安装结果：{ok}/{total} 成功（新路径 ThermalVisionController，不再使用旧 ThermalVision.OnPreCull）");
        return ok;
    }

    private static void TryEnable(ModulePatch patch, string tag, ref int ok, ref int total)
    {
        total++;
        try
        {
            patch.Enable();
            Log($"{tag}: 安装成功");
            ok++;
        }
        catch (Exception e)
        {
            Warn($"{tag}: 安装失败 {e.GetType().Name}: {e.Message}");
        }
    }
}

// ---------- A1：武器侧只做本地 PWA / 白名单命中诊断 ----------

internal sealed class ThermalInitTransformsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ProceduralWeaponAnimation),
            nameof(ProceduralWeaponAnimation.InitTransforms),
            new[] { typeof(TransformLinks), typeof(ContainerCollectionView) });

    [PatchPostfix]
    private static void Postfix(ProceduralWeaponAnimation __instance)
        => ThermalScopeProbeService.Apply(__instance, "InitTransforms");
}

internal sealed class ThermalFindAimTransformsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ProceduralWeaponAnimation),
            nameof(ProceduralWeaponAnimation.FindAimTransforms), Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(ProceduralWeaponAnimation __instance)
    {
        try { ThermalScopeAllowListProvider.ReloadIfFilesChanged(); }
        catch (Exception e)
        {
            ThermalScopeProbeService.Warn("白名单热重载失败: " + e.GetType().Name + ": " + e.Message);
        }
        ThermalScopeProbeService.Apply(__instance, "FindAimTransforms");
    }
}

// ---------- A1：5.0 ThermalVisionController 接管 ----------

internal sealed class ThermalControllerUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ThermalVisionController), "Update", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(ThermalVisionController __instance)
        => ThermalVisionControllerBridge.OnControllerUpdate(__instance);
}

internal sealed class ThermalControllerApplySettingsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ThermalVisionController), "ApplySettings");

    [PatchPostfix]
    private static void Postfix(ThermalVisionController __instance, object[] __args)
        => ThermalVisionControllerBridge.OnSettingsApplied(__instance, __args);
}

internal sealed class ThermalCrosshairThermalStatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(CrosshairEffectController), "SetThermalVisionOn");

    [PatchPostfix]
    private static void Postfix(CrosshairEffectController __instance, object[] __args)
        => ThermalVisionControllerBridge.OnCrosshairThermalSwitch(__instance, __args);
}

// ---------- A2：镜片 / 准星可见层 ----------

internal sealed class ThermalScopeOverlayRenderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(ScopeOverlayRenderer), "Render", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(ScopeOverlayRenderer __instance)
        => ThermalVisionControllerBridge.OnScopeOverlayRendered(__instance);
}

internal sealed class ThermalCrosshairRenderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(CrosshairEffect), "Render");

    [PatchPrefix]
    private static void Prefix(CrosshairEffect __instance)
        => ThermalVisionControllerBridge.PrepareCrosshair(__instance, "CrosshairEffect.Render");

    [PatchPostfix]
    private static void Postfix(CrosshairEffect __instance)
        => ThermalVisionControllerBridge.OnCrosshairRendered(__instance, "CrosshairEffect.Render");
}

internal sealed class ThermalCrosshairRenderOpticPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(CrosshairEffect), "RenderOptic");

    [PatchPrefix]
    private static void Prefix(CrosshairEffect __instance)
        => ThermalVisionControllerBridge.PrepareCrosshair(__instance, "CrosshairEffect.RenderOptic");

    [PatchPostfix]
    private static void Postfix(CrosshairEffect __instance)
        => ThermalVisionControllerBridge.OnCrosshairRendered(__instance, "CrosshairEffect.RenderOptic");
}

internal sealed class ThermalCollimatorSightEnablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(CollimatorSight), "OnEnable", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(CollimatorSight __instance)
        => ThermalVisionControllerBridge.OnCollimatorSightReady(__instance, "CollimatorSight.OnEnable");
}

internal sealed class ThermalFeatureRendererRenderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(CrosshairFeatureRenderer), "Render", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(CrosshairFeatureRenderer __instance)
        => ThermalReticleOverlay.RegisterFeatureRenderer(__instance);
}

internal sealed class ThermalFeatureRendererTexturePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(CrosshairFeatureRenderer), "CreateCrosshairTexture", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(CrosshairFeatureRenderer __instance)
        => ThermalReticleOverlay.RegisterFeatureRenderer(__instance);
}

internal sealed class ThermalOpticControllerSetPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(CrosshairOpticController), "SetCrosshair");

    [PatchPostfix]
    private static void Postfix(CrosshairOpticController __instance)
        => ThermalReticleOverlay.RegisterOpticController(__instance);
}

internal sealed class ThermalOpticSightEnablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(OpticSight), "OnEnable", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(OpticSight __instance)
        => ThermalVisionControllerBridge.OnOpticSightReady(__instance, "OpticSight.OnEnable");
}

internal sealed class ThermalOpticSightAwakePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(OpticSight), "Awake", Type.EmptyTypes);

    [PatchPostfix]
    private static void Postfix(OpticSight __instance)
        => ThermalVisionControllerBridge.OnOpticSightReady(__instance, "OpticSight.Awake");
}
