using System;
using System.Collections.Generic;
using BepInEx.Logging;
using EFT.CameraControl;
using RenderStackStructure.CrosshairFeatureStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace MGModClient.Services;

/// <summary>
/// 热成像后处理会吞掉分划。这里把当前白名单瞄具的准星重新画到瞄准镜相机的
/// AfterEverything 阶段：优先重绘 CrosshairFeatureRenderer；若没有启用的
/// feature，则用瞄具材质里的 _MarkTex 画一个全屏 reticle overlay。
/// 只在桥的接管状态有效时工作，退出时移除自己的 CommandBuffer。
/// </summary>
internal static class ThermalReticleOverlay
{
    private static readonly List<CrosshairFeatureRenderer> FeatureRenderers = new List<CrosshairFeatureRenderer>();
    private static readonly List<CrosshairOpticController> OpticControllers = new List<CrosshairOpticController>();
    private static readonly HashSet<string> Warned = new HashSet<string>(StringComparer.Ordinal);

    private static Camera _featureCamera;
    private static CommandBuffer _featureBuffer;
    private static Renderer _featureRenderer;
    private static Material _featureMaterial;

    private static Camera _fallbackCamera;
    private static CommandBuffer _fallbackBuffer;
    private static Material _fallbackMaterial;
    private static Texture _fallbackTexture;
    private static Mesh _quadMesh;
    private static int _fallbackFrame = -1;

    private static ManualLogSource Logger => ThermalScopeProbeService.Logger;

    private static void Log(string message) => Logger?.LogInfo("[ThermalScope] " + message);

    private static void WarnOnce(string key, string message)
    {
        if (Warned.Add(key)) Logger?.LogWarning("[ThermalScope] " + message);
    }

    public static void RegisterFeatureRenderer(CrosshairFeatureRenderer renderer)
    {
        if (renderer == null) return;
        for (int i = 0; i < FeatureRenderers.Count; i++)
        {
            if (ReferenceEquals(FeatureRenderers[i], renderer)) return;
        }
        FeatureRenderers.Add(renderer);
    }

    public static void RegisterOpticController(CrosshairOpticController controller)
    {
        if (controller == null) return;
        for (int i = 0; i < OpticControllers.Count; i++)
        {
            if (ReferenceEquals(OpticControllers[i], controller)) return;
        }
        OpticControllers.Add(controller);
    }

    /// <summary>由热成像控制器桥在接管期间调用；空闲时调用 Clear 即可。</summary>
    public static void Refresh()
    {
        try
        {
            if (!ThermalVisionControllerBridge.IsOverrideActive())
            {
                Clear();
                return;
            }

            if (TryShowFeatureReticle())
            {
                RemoveFallback();
                return;
            }

            RemoveFeature();
            ShowFallbackOverlay();
        }
        catch (Exception e)
        {
            WarnOnce("refresh:" + e.GetType().Name, $"准星重绘异常: {e.GetType().Name}: {e.Message}");
        }
    }

    /// <summary>移除所有本类附加的 CommandBuffer；不销毁已登记的 renderer 引用，便于换镜复用。</summary>
    public static void Clear()
    {
        RemoveFeature();
        RemoveFallback();
        _fallbackFrame = -1;
    }

    private static Camera OpticCamera()
    {
        try
        {
            if (!CameraManager.Exist) return null;
            var manager = CameraManager.Instance;
            if (manager == null) return null;
            var opticManager = manager.OpticCameraManager;
            if (opticManager == null) return null;
            return opticManager.Camera;
        }
        catch
        {
            return null;
        }
    }

    private static bool TryShowFeatureReticle()
    {
        Camera camera = OpticCamera();
        if (camera == null) return false;

        Renderer reticleRenderer = null;
        for (int i = OpticControllers.Count - 1; i >= 0; i--)
        {
            var controller = OpticControllers[i];
            if (controller == null)
            {
                OpticControllers.RemoveAt(i);
                continue;
            }
            try
            {
                var renderer = controller.Renderer;
                if (renderer != null)
                {
                    reticleRenderer = renderer;
                    break;
                }
            }
            catch { }
        }
        if (reticleRenderer == null) return false;

        Material reticleMaterial = null;
        for (int i = FeatureRenderers.Count - 1; i >= 0; i--)
        {
            var featureRenderer = FeatureRenderers[i];
            if (featureRenderer == null)
            {
                FeatureRenderers.RemoveAt(i);
                continue;
            }
            try
            {
                var feature = featureRenderer._feature;
                if (feature == null || !feature.IsEnabled) continue;
                var featureMeshRenderer = feature.Renderer;
                if (featureMeshRenderer == null || featureMeshRenderer.sharedMesh == null) continue;
                var material = featureRenderer._material;
                if (material == null) continue;
                reticleMaterial = material;
                break;
            }
            catch { }
        }
        if (reticleMaterial == null) return false;

        if (ReferenceEquals(_featureCamera, camera) && ReferenceEquals(_featureRenderer, reticleRenderer) &&
            ReferenceEquals(_featureMaterial, reticleMaterial) && _featureBuffer != null)
        {
            return true;
        }

        RemoveFeature();
        try
        {
            var buffer = new CommandBuffer { name = "MGModClient.ThermalReticle.Feature" };
            buffer.SetRenderTarget(new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget));
            buffer.DrawRenderer(reticleRenderer, reticleMaterial, -1, -1);
            camera.AddCommandBuffer(CameraEvent.AfterEverything, buffer);
            _featureCamera = camera;
            _featureRenderer = reticleRenderer;
            _featureMaterial = reticleMaterial;
            _featureBuffer = buffer;
            Log("准星重绘: 已在 optic camera 的 AfterEverything 重绘 CrosshairFeatureRenderer");
            return true;
        }
        catch (Exception e)
        {
            WarnOnce("bind-feature:" + e.GetType().Name, $"绑定额外准星重绘失败: {e.GetType().Name}: {e.Message}");
            return false;
        }
    }

    private static void RemoveFeature()
    {
        try
        {
            if (_featureCamera != null && _featureBuffer != null)
            {
                _featureCamera.RemoveCommandBuffer(CameraEvent.AfterEverything, _featureBuffer);
            }
        }
        catch { }
        try { _featureBuffer?.Release(); } catch { }
        _featureBuffer = null;
        _featureCamera = null;
        _featureRenderer = null;
        _featureMaterial = null;
    }

    private static void ShowFallbackOverlay()
    {
        Camera camera = OpticCamera();
        if (camera == null)
        {
            RemoveFallback();
            return;
        }

        var sight = ThermalVisionControllerBridge.CurrentOpticSight();
        if (sight == null)
        {
            RemoveFallback();
            return;
        }

        Material sourceMaterial = sight.Material;
        if (sourceMaterial == null)
        {
            RemoveFallback();
            return;
        }

        Texture texture = null;
        try { texture = sourceMaterial.GetTexture("_MarkTex"); } catch { }
        if (texture == null) texture = ThermalVisionControllerBridge.CachedMarkTexture;
        if (texture == null)
        {
            RemoveFallback();
            return;
        }

        if (_fallbackFrame == Time.frameCount && ReferenceEquals(_fallbackCamera, camera) &&
            ReferenceEquals(_fallbackTexture, texture) && _fallbackBuffer != null)
        {
            return;
        }

        Material overlay = FallbackMaterial();
        if (overlay == null)
        {
            RemoveFallback();
            return;
        }

        try
        {
            overlay.SetTexture("_MainTex", texture);

            // 每个可见帧重建，保证 optic camera 的 near/投影变化时 quad 仍在近平面。
            if (_fallbackBuffer != null && _fallbackCamera != null)
            {
                try { _fallbackCamera.RemoveCommandBuffer(CameraEvent.AfterEverything, _fallbackBuffer); } catch { }
            }
            try { _fallbackBuffer?.Release(); } catch { }

            float nearZ = ComputeNearZ(camera);
            var buffer = new CommandBuffer { name = "MGModClient.ThermalReticle.Fallback" };
            buffer.SetRenderTarget(new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget));
            buffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
            buffer.DrawMesh(QuadMesh(), Matrix4x4.TRS(new Vector3(0f, 0f, nearZ), Quaternion.identity, Vector3.one),
                overlay, 0, -1);
            buffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
            camera.AddCommandBuffer(CameraEvent.AfterEverything, buffer);

            _fallbackCamera = camera;
            _fallbackBuffer = buffer;
            _fallbackTexture = texture;
            _fallbackFrame = Time.frameCount;
            WarnOnce("fallback-log", "准星重绘: CrosshairFeatureRenderer 未启用，已使用 _MarkTex 近平面 overlay");
        }
        catch (Exception e)
        {
            WarnOnce("bind-fallback:" + e.GetType().Name, $"绑定 _MarkTex 准星 overlay 失败: {e.GetType().Name}: {e.Message}");
            RemoveFallback();
        }
    }

    private static void RemoveFallback()
    {
        try
        {
            if (_fallbackCamera != null && _fallbackBuffer != null)
            {
                _fallbackCamera.RemoveCommandBuffer(CameraEvent.AfterEverything, _fallbackBuffer);
            }
        }
        catch { }
        try { _fallbackBuffer?.Release(); } catch { }
        _fallbackBuffer = null;
        _fallbackCamera = null;
        _fallbackTexture = null;
    }

    private static Material FallbackMaterial()
    {
        if (_fallbackMaterial != null) return _fallbackMaterial;

        try
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Transparent");
            if (shader == null) shader = Shader.Find("Unlit/Texture");
            if (shader == null) return null;

            var material = new Material(shader);
            if (material.HasProperty("_Color")) material.SetColor("_Color", Color.white);
            _fallbackMaterial = material;
            return material;
        }
        catch (Exception e)
        {
            WarnOnce("fallback-material:" + e.GetType().Name, $"创建准星 overlay 材质失败: {e.GetType().Name}: {e.Message}");
            return null;
        }
    }

    private static float ComputeNearZ(Camera camera)
    {
        try
        {
            float probe = camera.nearClipPlane * 1.5f;
            Vector4 clip = camera.projectionMatrix * new Vector4(0f, 0f, -probe, 1f);
            float ndc = clip.w != 0f ? clip.z / clip.w : 0f;
            return ndc > 0.5f ? Mathf.Min(ndc + 0.002f, 0.9995f) : Mathf.Max(ndc - 0.002f, 0.0005f);
        }
        catch
        {
            return 0.0005f;
        }
    }

    private static Mesh QuadMesh()
    {
        if (_quadMesh != null) return _quadMesh;
        try
        {
            var mesh = new Mesh { name = "MGModClient.ThermalReticle.Quad" };
            mesh.vertices = new[]
            {
                new Vector3(-1f, -1f, 0f),
                new Vector3(1f, -1f, 0f),
                new Vector3(1f, 1f, 0f),
                new Vector3(-1f, 1f, 0f),
            };
            mesh.uv = new[]
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(1f, 1f),
                new Vector2(0f, 1f),
            };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            _quadMesh = mesh;
            return mesh;
        }
        catch (Exception e)
        {
            WarnOnce("quad-mesh:" + e.GetType().Name, $"创建准星 overlay mesh 失败: {e.GetType().Name}: {e.Message}");
            return null;
        }
    }
}
