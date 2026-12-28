using System;
using System.Reflection;
using BepInEx.Unity.IL2CPP;

namespace MGModClient.Services;

/// <summary>
/// ConfigurationManager 桥：反射调用 BuildSettingList()（语言切换后刷新 F12 菜单）。
/// 不硬引用插件 dll（其可能缺省/升级），通过字符串名反射定位（落地方案 §5.3）。
/// </summary>
public static class ConfigurationManagerBridge
{
    public static void BuildSettingList()
    {
        try
        {
            var chainloader = IL2CPPChainloader.Instance;
            if (chainloader == null) return;

            object cm = null;
            if (chainloader.Plugins.TryGetValue("com.bepis.bepinex.configurationmanager", out var info))
                cm = info.Instance;

            if (cm == null)
            {
                foreach (var plugin in chainloader.Plugins.Values)
                {
                    var instance = plugin?.Instance;
                    if (instance != null &&
                        instance.GetType().FullName == "ConfigurationManager.ConfigurationManager")
                    {
                        cm = instance;
                        break;
                    }
                }
            }

            cm?.GetType()
                .GetMethod("BuildSettingList", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                    null, Type.EmptyTypes, null)
                ?.Invoke(cm, null);
        }
        catch (Exception)
        {
            // ConfigurationManager 是可选插件；桥接失败不应影响游戏主流程。
        }
    }
}
