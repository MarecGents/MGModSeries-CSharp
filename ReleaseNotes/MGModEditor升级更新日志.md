# 发布链接
见MGMod

# MGModEditor v1.3.4.0
## 新增
0. 【新增】[容器扩容]：`ContainerExpandPage.xaml` 按配置顺序补齐为 36 个 `ContainerFrameGroup`，新增 13 个容器控件；`ContainerFrameGroup.xaml.cs` 补齐 13 个容器 ID 到界面名称常量的映射。✅
1. 【新增】[容器扩容 i18n]：`Translations.cs` 新增 13 组容器名称与描述常量，`en-US`、`fr-FR`、`jp-JP`、`ru-RU`、`zh-CN` 五套语言文件同步补齐；容器名称“防弹插板箱”“SICC 收纳包”同步更新。✅
2. 【新增】[地图回保]：Raid 页面新增 `Icebreaker`、`TerminalUi` 独立开关，并通过组合开关联动 `FactoryEvent`、`LaboratoryDark`、`LaboratoryEvent`、`Lighthouse2`、`SandboxStart`；五套语言文件同步新增地图名称与描述。✅
3. 【新增】[配置选项]：补充仪式圈 `25%` 概率与 `400K` 阈值的合法下拉选项，并为概率/阈值全部下拉项补齐五语言 i18n；默认概率、默认价值标签移除多语言括号说明。
## 修复
0. 【修复】[页面绑定]：`RaidSystemPage.xaml` 与 `RaidSystemViewModel` 同步修正 `AISpawnNumber`、`USECRate` 到 `Locations.*` 的绑定，以及 `BotNameAdd` 到 `Config.BotSystem` 的绑定，修复页面修改后服务端读不到配置的问题。✅
1. 【修复】[旧配置读取]：`MGConfigService.LoadConfig` 新增旧字段迁移（`Config.USECRate` → `Locations.USECRate`、`Config.AISpawnNumber` → `Locations.AISpawnNumber`、`Bot.BotSystem.BotNameAdd` → `Config.BotSystem.BotNameAdd`）。✅
2. 【修复】[旧配置读取]：以 `defaultConfig.json` 为模板递归补齐缺失对象与缺失字段（包括 5.0 地图回保键、容器扩容项、天气配置等），保留用户已有配置值，修复缺节时 Raid 页面空引用/字典缺键和保存写回 `USECRate: null` 的问题。✅
3. 【修复】[页面初始化]：发展、经济、Raid 页面的属性变更回调增加 `_isInitialized` 保护；打开页面时不再静默改写 Cultist 档位、LoadSpeed、天气权重、BonusesLevel、QTE 奖励倍率等配置。✅
4. 【修复】[天气设置]：移除 `WeatherSettingInit` 中直接覆盖 `clouds/windSpeed/rain/fog.weights` 与 `rainIntensity` 的初始化写回逻辑，初始化阶段只读取配置。✅
5. 【修复】[地图回保]：`MapInsuranceSettingInit` 改用 `GetMapInsurance` / `SetMapInsurance` 安全访问字典，修复旧配置缺地图 Key 时抛异常的问题；`Factory`、`Laboratory`、`Lighthouse`、`Sandbox` 组合开关改为任一子地图开启（OR）即选中，修复旧配置仅有主地图键时显示为关闭、点击反向开启的问题。✅
6. 【修复】[容器控件]：容器扩容的启用、宽度、高度、过滤、无负重等依赖属性回调增加空值、空字典、缺失 ID 与类型匹配保护，避免旧配置或缺项导致界面崩溃。✅
7. 【修复】[配置保存]：`JsonReader` 使用 `UnsafeRelaxedJsonEscaping` 保留中文原文，保存不再转成 `\uXXXX`；缩进保持四空格。✅
8. 【修复】[配置加载][损坏备份]：只要 `config.json` 文件存在，读取失败或解析失败回退默认模板时均尝试生成 `.corrupt-*` 备份，不再因读取结果为 null 而跳过备份。✅
## 变更
0. 【变更】[贵重物品物资倍率]：暂时注释 `RaidSystemPage.xaml` 的“贵重物品物资倍率”入口并从配置模型移除 `Globals.LootMultiplier.Value`，避免 5.0 中仍写入无效的 `GlobalItemPriceModifier` 造成误导；保留全局、容器、地面物资倍率。✅
1. 【变更】[配置模型]：`ConfigSettingType` 相关模型与服务端同步调整字段位置和类型，保持编辑器保存的 JSON 与服务端模型一致。✅
## 优化
0. x
## 移出
0. x

# MGModEditor v1.3.3.2
## 新增
0. x
## 修复
0. x
## 变更
0. x
## 优化
0. x
## 移出
0. 【移出】[特色功能][钥匙分类]：配合 MG-Mod 5.0 适配，移除配置编辑器中的“钥匙分类”开关；原版 5.0 图鉴已自带按地图分类的钥匙列表。✅



# MGModEditor v1.3.3.1
## 新增
1. 致谢页添加“奶糖菜菜鸭”
## 修复
1. 修复主页和致谢各作者链接。
## 变更
0. x
## 优化
0. x
## 移出
0. x

# MGModEditor v1.3.3.0
## 新增
1. 【功能】[养成系统][仪式圈]：新增 HideoutSystem 配置页（奖励返回时间、奖励物品价值、魔法时间概率、魔法时间条件）。✅
2. 【功能】[养成系统][任务系统]：新增任务要求数量、任务冷却时长、上交物品无需带勾、击杀无视区域限制、击杀无视 AI 种类配置项。✅
3. 【功能】[通用]：新增 `EnableValueAny<T>` 配置类型（开关 + 任意值），用于仪式圈/任务系统等复合配置。✅
4. 【功能】[装备优化][头盔]-[面具视野无覆盖]：新增 FaceCover 开关，绑定 `Templates.Helmet.FaceCover`。✅
## 修复
1. 【修复】[配置模型]：清理 `MGModConfig_Templates_Helmet` 中与基类重复的 `Filter/NoBuff/NoWeight` 隐藏属性，统一继承 `MGModConfig_Templates_ArmorHelmet`。✅
## 变更
1. 【版本】版本号更新至 v1.3.3.0。✅
2. 【适配】配置模型与 MG-Mod v1.1.5.040106 同步（新增 HideoutSystem、任务系统字段及 `FaceCover`）。✅
3. 【优化】`ConfigItems` / `Translations` 与 5 个语言包同步补全；`ComboxFrame` 与页面注册同步调整。✅
4. 【i18n】新增 `Develop.Button.HelmetFaceCover`、`Develop.Desc.HelmetFaceCover`，5 个语言包同步补全；`Translations` 常量补全。✅
## 优化
0. x
## 移出
0. x

# MGModEditor v1.3.2.1
## 新增
0. x
## 修复
1. 【MGModEditor】[主题]：修复自定义主题（如 TeaDark）加载失效的问题——主题字典 pack URI 残留旧程序集名「MGEditor」，改为「MGModEditor」后 36 个自定义主题恢复正常加载与切换。✅
2. 【MGModEditor】[设置]：About 页应用名与版本串由「MGEditor」统一为「MGModEditor」。✅
## 变更
1. 【MGModEditor】版本号更新至 v1.3.2.1。✅
2. 【MGModEditor】依赖升级：Microsoft.Extensions.Hosting 10.0.11、CommunityToolkit.Mvvm 8.4.2。✅
## 优化
0. x
## 移出
0. x

# MGModEditor v1.3.2.0
## 新增
1. 【MGModEditor】全部功能页：新增"功能描述"提示——每个功能行左侧按钮旁新增圆形问号图标，悬停或点击显示功能说明（悬停 10 秒 ToolTip、点击 Popup 钉住，随语言切换实时刷新）。✅
2. 【MGModEditor】[战局系统]/[养成系统]/[经济系统]/[特色功能]：22 个分组标题新增说明图标。✅
3. 【MGModEditor】[容器扩容]：23 个容器标题新增容器说明（存放内容与扩容提示）。✅
4. 【MGModEditor】i18n：新增 159 个功能描述键 × 5 语言（功能行描述 114 + 分组标题说明 22 + 容器说明 23），术语按 SPT 官方语料对齐（地图名/T7/幸运Scav垃圾箱/安全箱/健身区等）。✅
## 修复
1. 【MGModEditor】[配置]：修复 config.json 损坏时编辑器直接崩溃的问题——反序列化增加容错，损坏/缺失先备份（config.json.corrupt-<时间戳>）再回退 defaultConfig.json。✅
2. 【MGModEditor】[配置]：修复 5 个功能页 ViewModel 构造函数误调 SaveConfig 导致每次进入页面都写盘（并刷新 saveTime）的问题。✅
## 变更
1. 【MGModEditor】版本号更新至 v1.3.2.0。✅
## 优化
1. 【MGModEditor】[配置]：config.json 原子写增加异常处理与 .tmp 残留清理，保存失败返回状态并记录日志。✅
2. 【MGModEditor】[配置]：defaultConfig.json 单一来源——构建时 Link 引用服务端文件，避免与服务端拷贝漂移。✅
3. 【MGModEditor】i18n：修正 20 处功能描述文案并同步 5 语言翻译（AI 数量/难度档位命名、独立功能说明、附魔/耐久/容器等描述）。✅
## 移出
0. x

# MGModEditor v1.3.1.1
## 新增
1. 【MGModEditor】[养成系统]-[任务系统]-[3X4任务标记]：新增 3X4任务标记 开关。✅
2. 【MGModEditor】i18n：新增 Develop.Button.Quest3X4Marker 键（5 语言包）。✅
3. 【MGModEditor】[战局系统]-[地图回保]：新增 Labyrinth（迷宫）回保开关。✅
4. 【MGModEditor】[战局系统]-[资源设置]：物资倍率新增 x0 选项（关闭刷新物资）。✅
5. 【MGModEditor】i18n：新增 Raid.Map.Labyrinth 键（5 语言包，按 SPT 服务端翻译）。✅
## 修复
0. x
## 变更
0. x
## 优化
0. x
## 移出
0. x

# MGModEditor v1.3.1.0
MGModEditor升级至v1.3.1.0。
## 新增
1. 【MGModEditor】[设置]-[关于]-[致谢]：新增致谢栏，展示 15 位作者（头像+主页链接+致谢）。✅
2. 【MGModEditor】[设置]-[关于]：致谢小作文段落缩进优化。✅
## 修复
1. 【MGModEditor】[Home]-[卡片跳转]：修复 Home 卡片跳转后大标题不随语言切换的问题。✅
2. 【MGModEditor】[设置]-[语言]：修复语言下拉框空白问题。✅
## 变更
1. 【MGModEditor】i18n 多语言扩展：新增俄语/法语/日语语言包（原 2 语言 → 5 语言）。✅
2. 【MGModEditor】[Home]-[卡片]：卡片布局改为固定宽度 + 动态高度（文本测量自动增高）。✅
3. 【MGModEditor】功能页按钮：按钮文本支持流式换行（长文本自动断行）。✅
4. 【MGModEditor】容器设置：容器标题加入 i18n 翻译（23 种容器 × 5 语言）。✅
5. 【MGModEditor】版本号更新至 v1.3.0.0。✅
## 优化
1. 【MGModEditor】Home hero 横幅：新增顶部横幅（MG 图标+渐变色+多语言文案）。✅
2. 【MGModEditor】[设置]-[关于]：版本栏/致谢栏同款样式统一。✅
## 移出
0. x
