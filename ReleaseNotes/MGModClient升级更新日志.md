# 发布链接
见MGMod和MGGTMod

# MGModClient v0.3.1.050001
## 新增
0. 【新增】[游戏内配置菜单]：接入 SPT 5.0 自带的 F1 ConfigurationManager，新增 `MGModClient` 设置分组，显示且仅显示以下三项：
   - Language（菜单语言）；✅
   - Chinese Names Enable（是否允许中文命名预设，默认开启）；✅
   - ThermalScope Enable（MG 商人瞄准镜在热成像下可用，默认开启）。✅
1. 【新增】[菜单 i18n]：菜单名称与说明支持 EN / ZH / RU / KO / FR / JP 六种语言；`Locales.cs` 补齐对应菜单 Key，切换语言后即时刷新菜单文案与设置列表。✅
2. 【新增】[旧配置迁移]：新热成像总开关 `ThermalScope Enable` 默认继承旧 `ThermalScope Mode`：旧用户显式设置 `Mode = Off` 时保持关闭，其余旧配置默认开启。✅
## 修复
0. 【修复】[热成像]：`ThermalVisionControllerBridge.OnControllerUpdate` 的非 optic 分支补充同步主热成像状态；配置或白名单变化触发 Reset 后，下一帧会重新接管控件，无需手动关闭再打开热成像。✅
1. 【修复】[菜单]：`ConfigurationManagerBridge` 优先按 `com.bepis.bepinex.configurationmanager` GUID 查找 ConfigurationManager，保留类型名兜底；切换语言后调用 `BuildSettingList()` 刷新设置列表。✅
2. 【修复】[兼容性]：客户端 `Models/MGConfig.cs` 配置模型同步服务端字段位置调整（`AISpawnNumber`/`USECRate`/`BotNameAdd` 等），避免读取新版服务端配置时字段错位或为 null。✅
3. 【修复】[热成像][Reset 重接管]：`ThermalVisionControllerBridge.Reset` 改为仅释放 optic 强制开启与瞬态快照，保留主控制器模板、主热成像状态、已登记瞄具/分划/全息状态及分划纹理缓存；配置或白名单变化后，主热成像保持开启时已加载的瞄具可在后续帧重新应用模板并恢复接管。✅
## 变更
0. 【变更】[配置编辑]：客户端不再调用旧的 ConfigMirror / SyncService 配置镜像链；服务端 `res/config/config.json` 的读取、修改与保存统一由 MGModEditor 负责。✅
1. 【变更】[隐藏内部配置]：路径覆盖、额外目录、自动发现、字体 fallback 及热成像模式/服务端插件/白名单等排障项保留在 BepInEx 配置文件中，但通过 `ConfigurationManagerAttributes.Browsable = false` 从游戏内菜单隐藏；语言、中文命名、热成像总开关之外的配置不再暴露为可见开关。✅
## 优化
0. 【优化】[说明文档]：更新 `MGModClient/README.md` 的菜单项、配置职责与补丁名称说明。✅
## 移出
0. x

# MGModClient v0.3.0.050000
## 新增
0. x
## 修复
0. 【修复】[特色功能][热成像下瞄具可用]：修复 5.0 下使用独立瞄具开启热成像时镜内无画面、发黑或准星不显示的问题，涉及 Vudu、SwampFox、Ecan Specter HCO、Walther MRS 等瞄具。✅
1. 【修复】[特色功能][热成像下瞄具可用]：修复保持开镜状态关闭热成像后准星消失、必须松开开镜再重新开镜才恢复的问题。✅
2. 【修复】[特色功能][允许中文命名]：修复枪械预设、装备预设和昵称无法输入中文，以及非中文界面下中文显示缺字的问题。✅
3. 【修复】[弹挂布局]：修复 MG、FG 系列自定义弹挂布局在 5.0 下不生效的问题，并支持 MG LBT-1961A-01 弹挂布局。✅
4. 【修复】[客户端]：适配 5.0 客户端环境，修复配置编辑与 F12 设置列表刷新相关兼容问题。✅
## 变更
0. 【版本】版本号更新至 v0.3.0.050000，适配 SPT 5.0.0 / EFT 5.0.X。✅
1. 【适配】热成像下瞄具可用、中文命名、弹挂布局等客户端功能已完成 5.0 适配；旧版热成像配置选项继续兼容，选择“关闭”时仍完全关闭。✅
## 优化
0. 【优化】优化热成像接管与退出流程：切换瞄具、关闭热成像或切换武器时自动恢复相关状态，不再残留异常显示。✅
1. 【优化】优化客户端资源加载与异常处理，降低资源加载失败对游戏的影响。✅
## 移出
0. x

# MGModClient v0.2.3.040106
## 新增
1. 【功能】[特色功能]-[热成像下瞄具可用]：允许指定瞄具在热成像下可用，暂时只支持独立商人物品，未开放游戏源物品权限。✅
2. 【功能】[特色功能]-[允许中文命名]：为武器预设，装备预设等添加中文名称。✅
3. 【功能】[客户端框架]：新增 `Framework/` 层（ModRegistry / ModInstallation / ModPluginFile / SptLayout），统一服务端 mod 识别、白名单读取与 Rig Layout 资源注入。✅
## 修复
1. 【修复】[特色功能]-[热成像下瞄具可用]：修复 bot 的 PWA 覆盖 `_lastPwa` 导致白名单瞄具在热成像下失效的问题（只对本地玩家 PWA 生效）。✅
## 变更
1. 【版本】版本号更新至 v0.2.3.040106。✅
2. 【变更】客户端不再维护"配置镜像 + 写回 config.json"链路，配置编辑统一由桌面版 MGModEditor 负责；客户端只保留热成像白名单、中文名称、资源注入等客户端侧功能。✅
## 优化
1. 优化客户端框架，使后续开发者自定义个人mod更易修改。✅
## 移出
0. x

# MGModClient v0.2.2.040105
## 新增
0. x
## 修复
0. x
## 变更
1. 【版本】版本号更新至 v0.2.2.040105。✅
## 优化
0. x
## 移出
0. x

# MGModClient v0.2.1.040102
## 新增
0. x
## 修复
1. 【功能】[配置编辑]：补齐 MGConfig 配置模型（对齐服务端 ConfigSettingType 全部字段），修复 F12 菜单触发写回时清空 config.json 的问题。✅
2. 【功能】[配置编辑]：JsonUtils.WriteAtomic 在目标文件不存在时改用 File.Move，修复首次写回失败。✅
3. 【功能】[配置编辑]：修复 config.json 损坏/缺失时写回默认空模型覆盖原文件的问题——读取失败时跳过写回。✅
## 变更
1. 【版本】版本号更新至 v0.2.1.040102。✅
## 优化
1. 【功能】[配置编辑]：读取到损坏 config.json 时输出警告日志（不再静默回退默认）。✅
## 移出
0. x


# MGModClient v0.2.0.040102
## 新增
1. 【功能】[客户端资源]-[通用加载器]：新增 ClientResourceLoader——检索 MGMod 与 MGGTMod 的 `bundles/resources/` 下全部 .bundle（含子文件夹递归），按资源类型分发加载。✅
2. 【功能】[客户端资源]-[弹挂布局]：RigLayoutInjector 改为类型处理器（TryInjectPrefab），支持 FG_Alpha/FG_RBAV 与 MG_Velocity_Systems 自定义弹挂布局注入。✅
3. 【功能】[客户端资源]-[目录约定]：客户端注入资源统一收归 `bundles/resources/`（对应 Unity Resources 系统，与 SPT bundle 链路隔离），按类型分子目录（rig 布局、Slots/语音预留）。✅
## 修复
0. x
## 变更
1. 【版本】版本号更新至 v0.2.0.040102。✅
## 优化
0. x
## 移出
0. x
