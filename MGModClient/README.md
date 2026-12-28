# MGModClient

MGModClient 是 MGModSeries 的 SPT 5.0 / Unity 6 客户端插件（BepInEx 6 IL2CPP），负责：

- 遍历已识别 mod 的 `bundles/resources/**/*.bundle`，加载 RigLayout prefab 并注入 `ResourcesCache`（键：`UI/Rig Layouts/<prefab.name>`）；
- 合并服务端 `res/plugins/scope_allow_in_thermal.json` 与手动白名单，控制热成像下白名单瞄具的可见性；
- 通过 `ValidationInputField.Init` / `LocalizationManager.UpdateFonts` 的 `ModulePatch` 后置补丁支持中文预设名 / 昵称与 SimSun fallback。

## 游戏内配置菜单

按 **F1** 打开 SPT 5.0 自带的 ConfigurationManager，`MGModClient` 分组下只显示以下三项（均支持 EN / ZH / RU / KO / FR / JP 菜单语言）：

1. **Language**：切换菜单语言；
2. **允许中文命名预设**（默认开启）：允许在枪械、装备和弹匣预设名中输入中文；
3. **MG 商人瞄准镜在热成像下可用**（默认开启）：允许白名单内的 MG 商人瞄具在热成像下使用。

路径/排障类配置与热成像调试项仍保留在 BepInEx 配置文件中，但不再显示在游戏内菜单。服务端 `res/config/config.json` 的读取、修改与保存由桌面版 **MGModEditor** 负责；客户端不再维护旧配置镜像链。

## 5.0 适配说明

- 目标框架 `net10.0`；NuGet 包：`BepInEx.Unity.IL2CPP` `6.0.0-be.94`、`EscapeFromTushonka.GameLibs` `1.3.5.1-48982.8`、`SPTushonka.Modules` `5.0.0`。
- 所有游戏侧 API 使用 SPTushonka 的 IL2CPP interop 类型；JSON 改用 `System.Text.Json`，不再引用 Newtonsoft.Json。
- 补丁全部使用 `SPTushonka.Reflection.Patching.ModulePatch`（中文校验/字体补丁与热成像 `ThermalVisionController` 接管路径）。
- AssetBundle 加载改用 `GetAllAssetNames()` + `Il2CppAssets.LoadAsset<T>()`，并用 `KeepLoaded()` 保活。

## 构建

```powershell
dotnet build MGModClient/MGModClient.csproj -c Release
# 产物复制到 Build/BepInEx/plugins/MGModClient/MGModClient.dll
```

> 已通过编译（0 error / 0 warning）。运行期行为（中文正则重建、字体 fallback、热成像渲染时序、Rig 注入）仍需在 SPT 5.0 实机验证。
