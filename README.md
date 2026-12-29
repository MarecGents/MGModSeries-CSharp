# MGModSeries-CSharp

**MG Mod 系列 C# 整合仓库** — 四个 C# 项目的统一解决方案（MGModServer / MGGTMod / MGModEditor / MGModClient）

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![SPT Version](https://img.shields.io/badge/SPT-5.0.1-blue)](https://dev.sp-tarkov.com/)
[![License](https://img.shields.io/badge/License-CC%20BY--NC--ND%204.0-lightgrey)](LICENSE)

> **当前发布：SPT 5.0.1 服务端（SPTushonka 5.0.0 包，.NET 10.0）｜版本线 `v5.0.x`**
> MG-Mod v1.1.7.050001 ｜ MG-GT-Mod v0.5.6.050001 ｜ MGModClient v0.3.1.050001 ｜ MGModEditor v1.3.4.0

---

## 📖 简介

本仓库将原独立维护的 MG 系列 C# 项目整合为**同一解决方案下的四个同级项目**，用一个 `.slnx` 统一管理。原仓库（`MarecGents/MG-Mod-CSharp`、`MarecGents/MG-GT-Mod-CSharp`、`MarecGents/MGModEditor`）已暂停维护，代码迁移至此。

| 项目 | 目录 | 类型 | 说明 |
|---|---|---|---|
| **MGModServer** | `MGModServer/` | SPT 服务端 Mod（net10.0） | MG-Mod 服务端核心逻辑库，DI 深度集成 SPT |
| **MGGTMod** | `MGGTMod/` | SPT 服务端 Mod（net10.0） | 通用自定义商人框架（独立发布版） |
| **MGModEditor** | `MGModEditor/` | WPF 桌面 GUI（net10.0-windows） | MG-Mod 图形化配置编辑器（36 主题 / 5 语言） |
| **MGModClient** | `MGModClient/` | BepInEx 6 IL2CPP 客户端插件（net10.0） | 游戏内配置菜单 / 热成像白名单 / 中文名称 / 资源注入 / 服务端 mod 探测 |

---

## 🏗️ 仓库结构

```
MGModSeries-CSharp/
├── MGModServer/              ← SPT 服务端 Mod（MG-Mod 核心）
├── MGGTMod/                  ← SPT 服务端 Mod（通用商人框架）
├── MGModEditor/              ← WPF 图形化配置编辑器
├── MGModClient/              ← BepInEx 6 IL2CPP 客户端插件
├── Reference/                ← 本地开发参考/反编译资料（不入库，非构建依赖）
├── ReleaseNotes/             ← 四个项目的正式更新日志
├── docs/                     ← 各项目详细介绍与教程
├── scripts/                  ← 一键构建菜单脚本
├── tools/                    ← 开发与数据核对脚本
├── Directory.Build.props     ← 统一构建输出路径（一键构建的核心配置）
├── MGModSeries-CSharp.slnx   ← 统一解决方案（四项目）
├── .gitignore
└── LICENSE
```

---

## 🚀 一键构建

### 环境要求

- **.NET 10 SDK**
- Windows 桌面环境（构建 `MGModEditor` 的 WPF 项目需要）
- 首次还原需联网访问 NuGet 源（`MGModClient` 使用项目内 `NuGet.config`，包含 nuget.org 与 Tushonka 源）

打开 `MGModSeries-CSharp.slnx`，在 VS 2026 / JetBrains Rider 中点原版 **Build Solution** 按钮，或命令行执行：

```bash
dotnet build MGModSeries-CSharp.slnx        # Debug
dotnet build MGModSeries-CSharp.slnx -c Release   # Release
```

所有项目**自动构建到仓库根 `Build\` 目录**（`Directory.Build.props` 统一配置，VS/Rider/CLI 均遵守）：

| 项目 | 构建动作 | 输出位置 |
|---|---|---|
| MGModServer | build（自动） | `Build\SPT_Runtime\user\mods\MGMod\` |
| MGGTMod | build（自动） | `Build\SPT_Runtime\user\mods\MGGTMod\` |
| MGModEditor | build + **自动 publish 单文件**（AfterBuild 目标） | `Build\SPT_Runtime\user\mods\MGMod\MGModEditor.exe` |
| MGModClient | build + 自动复制（CopyBuildOutput 目标） | `Build\BepInEx\plugins\MGModClient\` |

> `Build\` 已加入 `.gitignore`，不推送至仓库。Debug/Release 均适用，产物为最新一次构建。

### 🖱️ 交互式构建菜单（推荐）

双击 `scripts\build-menu.cmd` 打开菜单窗口，用 **↑/↓ 选择 + Enter 确认**，即可一键编译或单独编译某项目（类似 npx 的交互式流程）：

| 菜单项 | 行为 |
|---|---|
| 一键编译全部 | 先清空 `Build\` 再构建四项目（slnx，Release） |
| 单独编译 MGModServer | 删除 `mods\MGMod\` 整目录后编译（会一并移除 MGModEditor.exe，如需请再编译 MGModEditor） |
| 单独编译 MGGTMod | 删除 `mods\MGGTMod\` 整目录后编译 |
| 单独编译 MGModEditor | 不删目录（与 MGModServer 共用输出，避免误删），构建后自动 publish 单文件 |
| 单独编译 MGModClient | 删除 `BepInEx\plugins\MGModClient\` 后编译 |

命令行等价用法（非交互）：

```bash
powershell -ExecutionPolicy Bypass -File scripts/build-menu.ps1 -Run all          # 一键
powershell -ExecutionPolicy Bypass -File scripts/build-menu.ps1 -Run mgmodserver  # 单独
powershell -ExecutionPolicy Bypass -File scripts/build-menu.ps1 -Run mggtmod
powershell -ExecutionPolicy Bypass -File scripts/build-menu.ps1 -Run mgeditor
powershell -ExecutionPolicy Bypass -File scripts/build-menu.ps1 -Run mgclient
```

---

## 🧩 项目详细介绍

### 1. MGModServer — SPT 服务端 Mod（核心）

**MG-Mod 服务端核心逻辑库**，基于 C#（.NET 10.0）编写，通过依赖注入（DI）架构深度集成 SPT 框架，实现对游戏服务器的全面配置与功能扩展，是 MG-Mod 功能体系的技术基石。

- **模块体系**：Server 层 8 个子系统（Bots / Configs / Globals / Hideout / Locales / Locations / Templates / Traders）+ Services 层 10 个服务模块（配置加载/应用、自定义商人/物品/档案/预设、数据库等）
- **ZDFW BotSystem**：AI 名字池、PMC 战术小队、地图难度、地图刷新、PMC 战吼（多语言翻译）
- **配置系统**：`config.json` / `defaultConfig.json` 自动合并升级与旧字段迁移；`MGCustom` 控制独立商人、独立物品、独立预设、独立存档模板等可选项
- **数据资源**：`db/` 游戏数据库覆盖（含默认预设 Assort）、`res/botsystem/` AI 配置、`res/quest/` 任务数据（含 3X4 任务标记）、`traders/` 自定义商人与独立物品、`res/profile/` 独立存档模板（含 `MG Easy Start`）
- **独立商人扩展**：散落物资注入（`location/looseLoot.json`）、物品插件白名单（`res/plugins/`）、投保与供货配置
- **依赖**：SPTushonka.Common / DI / Server.Core 5.0.0、HarmonyX 2.16.1；目标 SPT `~5.0.1`

📄 详细文档：[docs/MGModServer-README.md](docs/MGModServer-README.md)

### 2. MGGTMod — 通用自定义商人框架（服务端）

**MG General Trader Mod**，独立发布的 SPT 自定义商人框架（.NET 10.0）。提供完整商人框架，用户通过 JSON 配置即可创建自定义商人，无需编写代码。核心商人加载逻辑与 MGModServer 的独立商人功能一致，是剥离后的独立版本。

- **核心服务**：`CustomTraderServices`（商人加载）、`ConfigSettingServices`（配置启动）
- **可热加载**：`traders/` 目录下的商人配置（内置 FlanrecGents 示例 + MarecGents 任务系统参考）
- **Rig Layouts**：`bundles/` 含 FG 弹挂布局 bundle（供客户端注入）
- **散落物资**：商人目录 `location/looseLoot.json` 可向指定地图注入自定义刷新点（与 MGModServer 同源）
- **依赖**：SPTushonka.Common / DI / Server.Core 5.0.0；目标 SPT `~5.0.1`

📄 详细文档：[docs/MGGTMod-README.md](docs/MGGTMod-README.md) ｜ [商人制作教程](docs/MG通用商人制作教程.md)

### 3. MGModEditor — 图形化配置编辑器（桌面 GUI）

**MG-Mod 可视化配置编辑器**，C# WPF（.NET 10.0-windows）构建，让用户直观编辑 MG-Mod 全部配置文件，无需手动修改 JSON。**36 种主题配色**（18 色 × 亮/暗）、**5 种界面语言**（中/英/俄/法/日）。

- **技术栈**：WPF + WPF-UI 4.3.0、MVVM（CommunityToolkit.Mvvm 8.4.2）、DI（Microsoft.Extensions.Hosting 10.0.11）
- **结构**：App 入口（IHost DI）/ Controls 自定义控件 / Services（MGConfig、AppSetting、CustomTheme、Translation）/ Theme 36 主题 / ViewModels + Views
- **配置兼容**：以 `defaultConfig.json` 补齐旧配置缺失字段并迁移字段位置，支持 5.0 地图回保、36 项容器扩容与完整选项 i18n
- **发布**：单文件发布（PublishSingleFile, win-x64），构建按钮即自动产出单文件 exe

📄 详细文档：[docs/MGModEditor-README.md](docs/MGModEditor-README.md)

### 4. MGModClient — 客户端功能插件（BepInEx 6 IL2CPP）

**客户端功能插件**（BepInEx 6 IL2CPP，net10.0），面向 SPT 5.0 / Unity 6，承载必须在客户端侧生效的功能：游戏内配置菜单、热成像瞄具白名单补丁、中文名称支持、Rig Layout 资源注入、服务端 mod 探测。配置编辑由桌面版 **MGModEditor** 负责，客户端不再维护配置镜像/写回链路。

- **游戏内配置菜单**：按 **F1** 打开 SPT 5.0 自带 ConfigurationManager，`MGModClient` 分组仅显示 Language、Chinese Names Enable、ThermalScope Enable 三项，支持 EN / ZH / RU / KO / FR / JP 六种语言
- **Mod 识别**：`Framework/ModRegistry` 三层识别（已知目录 / 额外目录 / marker 打分），兼容 SPT 5.0.x 布局
- **热成像白名单**：读取各 mod `res/plugins/scope_allow_in_thermal.json` + 手动列表；配置或白名单重载后释放强制状态并重新接管
- **中文名称支持**：放开预设名/昵称的字符校验（BMP CJK），可选 UI 字体 fallback
- **资源注入**：`ClientResourceLoader` 将 `bundles/resources/**/*.bundle` 注入游戏 Resources（当前支持 Rig Layout）
- **依赖**：BepInEx.Unity.IL2CPP 6.0.0-be.94、EscapeFromTushonka.GameLibs 1.3.5.1-48982.8、SPTushonka.Modules 5.0.0

📄 详细文档：[docs/MGModClient-README.md](docs/MGModClient-README.md)

---

## 📦 部署

- **服务端 Mod**：将 `Build\SPT_Runtime\user\mods\MGMod\` 与 `Build\SPT_Runtime\user\mods\MGGTMod\` 放入 SPT 服务端 `user\mods\` 目录（`SPT_Runtime` 即服务端运行时布局）。
- **客户端插件**：将 `Build\BepInEx\plugins\MGModClient\MGModClient.dll` 放入游戏 `BepInEx\plugins\MGModClient\`。
- **编辑器**：直接运行 `Build\SPT_Runtime\user\mods\MGMod\MGModEditor.exe`（免安装绿色单文件）。

## 📝 更新日志

各项目发布说明见 `ReleaseNotes/`：

| 项目 | 当前版本 | 更新日志 |
|---|---|---|
| MG-Mod（MGModServer） | v1.1.7.050001 | [MGMod升级更新日志](ReleaseNotes/MGMod升级更新日志.md) |
| MG-GT-Mod（MGGTMod） | v0.5.6.050001 | [MGGTMod升级更新日志](ReleaseNotes/MGGTMod升级更新日志.md) |
| MGModClient | v0.3.1.050001 | [MGModClient升级更新日志](ReleaseNotes/MGModClient升级更新日志.md) |
| MGModEditor | v1.3.4.0 | [MGModEditor升级更新日志](ReleaseNotes/MGModEditor升级更新日志.md) |

## ⚠️ 注意事项

- **NuGet 依赖**：四个项目通过 NuGet 包引用 SPTushonka、BepInEx IL2CPP、GameLibs、WPF-UI 等依赖；首次构建需联网还原。`MGModClient` 的 `NuGet.config` 已配置 nuget.org 与 Tushonka 包源映射。
- **Reference 目录**：`Reference/` 仅作为本地开发参考与反编译资料目录，已在 `.gitignore` 中排除，**不是四个项目的构建依赖**；克隆后无需补齐即可构建主解决方案。
- **独立功能开关**：`MGCustom` 下 `CustomTrader`、`CustomItem`、`CustomAssort`、`CustomProfile` 等默认关闭；启用后才会加载对应独立商人、独立物品、默认预设或独立存档模板（例如 `MG Easy Start` 需启用 `CustomProfile`，`MG-Propital` 与特殊任务物品箱等需启用 `CustomTrader`）。
- `*.bundle` 使用 Git LFS 管理：克隆后需安装 [Git LFS](https://git-lfs.com/) 并执行 `git lfs pull`，否则 `bundles/` 下只会得到指针文件、资源缺失。
- 原仓库发布帖等历史资料仍保留在原仓库（`MarecGents/*`），本仓库为新的开发主线；本仓库更新日志见上方「📝 更新日志」。
- MGModServer 与 MGGTMod 均基于 SPTushonka 5.0.0 包构建，服务端元数据声明目标 SPT `~5.0.1`；客户端基于 `net10.0` + BepInEx.Unity.IL2CPP 6.0.0-be.94。

## 📜 许可

**CC BY-NC-ND 4.0**（署名-非商业性使用-禁止演绎，见 [LICENSE](LICENSE)）
