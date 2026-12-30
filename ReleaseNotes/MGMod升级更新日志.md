# 发布链接
## MG-Mod v0.9.0.040100 & MGEditor v1.2.0.0
爱发电主页链接：https://ifdian.net/a/MarecGents
论坛主页链接：https://sns.oddba.cn/author/92586
Github链接：https://github.com/MarecGents/MG-Mod/releases/latest
百度网盘链接：https://pan.baidu.com/s/1TvFdAdtOHxt-KCz7IJvx0g?pwd=MGYY 提取码：MGYY
迅雷网盘链接：https://pan.xunlei.com/s/VOz1LEwR-5xWoEvURqhStRE3A1?pwd=7p6v 提取码：7p6v
夸克网盘链接：https://pan.quark.cn/s/565b1b8cea2d?pwd=Q1A8 提取码：Q1A8
123网盘链接：https://1827650002.share.123pan.cn/123pan/txrKjv-E6Gy3?pwd=MGYY# 提取码：MGYY

# MG-Mod v1.1.7.050001
## 新增
0. 【新增】[容器扩容]：容器扩容配置补齐至 36 项，新增 13 个 5.0 容器条目。✅
1. 【新增】[特色功能][独立预设]：新增默认预设AK-50、ASVAL-MOD4、AVT-40、AXMC、Howa Type 20、PKP、QBZ191、RPDN、SPEAR、TKPD、TRG-M10 共 11 个预设 Assort 文件，更新 MK47 预设；✅
2. 【新增】[战局系统][地图回保]：地图回保配置与服务端读取补齐 5.0 新地图键：`FactoryEvent`、`LaboratoryDark`、`LaboratoryEvent`、`Lighthouse2`、`SandboxStart`、`Icebreaker`、`TerminalUi`。✅
3. 【新增】[配置兼容]：`config.json` 增加自动升级逻辑，缺少 5.0 新配置节/新字段时以 `defaultConfig.json` 递归补齐，并迁移旧版字段位置。✅

## 修复
0. 【修复】[战局系统][AI刷新数量]：改为直接在当前 5.0 地图数据上为 `Base.BotMax` 和 `Base.BotMaxPvE` 增加配置值（结果不小于 0），不再依赖 5.0 已清空的 `bot.MaxBotCap` 字典。✅
1. 【修复】[战局系统][USEC比例]：改为遍历各地图 `BossLocationSpawn` 中 `pmcUSEC`/`pmcBEAR` 波次，按配置比例重新设置 `BossName` 与 `BossEscortType`，不再依赖 5.0 普通 PMC 不读取的 `pmcConfig.IsUsec`。✅
2. 【修复】[战局系统][AI名字池]：改为向 5.0 `configs/pmc.json` 的 `pmcNames`（USEC/BEAR）名字池追加自定义名字，修复旧版向 `bots/types` 的 `FirstNames` 追加后不生效的问题。
3. 【修复】[战局系统][AI血量]：`SetBotsHealth` 改为遍历每个 bot 类型的全部 `Health.BodyParts` 套组，修复 5.0 多套血量 bot 只缩放第一套、随机选中其他套组时倍率失效的问题。✅
4. 【修复】[战局系统][BOSS刷新率]：BOSS 白名单补齐 5.0 新角色（`bossWedge`、`bossBullyBlackDiv`、`bossWedgeLab`、`bossTagillaAgro`、`bossKillaAgro`、`tagillaHelperAgro`、`bossScourgeEventLab`、`infectedTagilla` 等），只修改 BOSS 波次，不误改普通 PMC/Scav。✅
5. 【修复】[战局系统][战局时长]：同时写入 `EscapeTimeLimit`、`EscapeTimeLimitCoop`、`EscapeTimeLimitPVE`，修复 5.0 中 PvE/Coop 时长不跟随配置的问题。✅
6. 【修复】[战局系统][100%可拉闸/100%可撤离]：同时写入出口的 `Chance` 与 `ChancePVE`；拉闸仍仅作用于 `PassageRequirement == WorldEvent` 的出口，撤离对所有出口生效，覆盖 PvE 模式。✅
7. 【修复】[战局系统][地图回保]：服务端按完整 5.0 地图键写入 `Base.Insurance`/`Base.IsSecret`；配合编辑器的联动开关，使 Laboratory、LaboratoryDark、LaboratoryEvent、Factory、Lighthouse 等新老地图可正确开启/关闭回保。✅
8. 【修复】[战局系统][全局天气与雨量]：按 SPT 5.0 的 `weatherPresetWeight` 机制把天气模式映射到 `SUNNY`/`CLOUDY`/`RAINY`，并遍历所有季节的预设权重写入目标天气；新增雨量范围 `rainIntensity` 写入；当雨量权重全为 0 时禁止选中 `RAINY` 预设，避免 5.0 权重为 0 时固定返回第一项而下雨。✅
9. 【修复】[战局系统][地图刷新参数与地图AI难度]：补充 5.0 新地图 `LaboratoryDark`、`LaboratoryEvent`、`Icebreaker`、`TerminalUi` 等至小图/高难度分类名单，减少新地图落入默认参数档位的问题。✅
10. 【修复】[经济系统][跳蚤交易单倍数]：`SellNumber` 现在同时乘算 `MaxActiveOfferCount[].Count` 与 5.0 新增的 `CountForSpecialEditions`，修复特殊版账号挂单上限漏乘的问题。✅
11. 【修复】[经济系统][禁用跳蚤黑名单]：开启时同时关闭 `EnableBsgList`、`EnableQuestList`、`DamagedAmmoPacks`、`EnableCustomItemCategoryList`，并清空 `Blacklist.Custom`，覆盖 5.0 的全部主要可售性拦截规则。✅
12. 【修复】[养成系统][弹挂护甲]：兼容 5.0 的 `Armor`、`ChestRig`、`PlateCarrier` 新中间节点，使“兼容护甲 / 去除负面BUFF / 无负重”覆盖全部弹挂护甲，不再只作用于旧的 49 件 Armor。✅
13. 【修复】[养成系统][插板内衬]：按 5.0 新的内衬/插板父节点处理，修复耐久倍率、去除负面BUFF、无负重对内置内衬和 5.0 插板物品漏生效的问题。✅
14. 【修复】[养成系统][头盔与面罩]：改用 5.0 `Helmet` 新中间节点，修复兼容头戴式装备、去除负面BUFF、无负重；面罩视野遮蔽改为按 `FaceShieldComponent` 属性判断，覆盖头盔与独立面罩。
15. 【修复】[养成系统][子弹堆叠]：弹药父级判定加入 5.0 新增的 `Rocket` 子类（`677ae5df4be46b83620bf055`），并保留爆炸物弹药黑名单的单独堆叠随机范围处理。✅
16. 【修复】[养成系统][弹匣容量]：弹匣父级判定覆盖 5.0 新增的转轮/弹簧驱动弹匣中间节点，弹容量倍率不再漏改相关弹匣。✅
17. 【修复】[养成系统][100%护甲/武器附魔]：同步设置 SPT 5.0 `SkillsSettings` 的护甲/武器 Buff 几率、耐久损耗与维修阈值；新增 Harmony 补丁修改 `RepairService.ShouldBuffItem` 的进度阈值，使修复后附魔触发条件与 5.0 匹配（依赖 `HarmonyX 2.16.1`）。✅
18. 【修复】[任务系统][任务免费重置]：在清零任务模板 `ChangeCost` 与 `ChangeCostPercent` 的基础上，新增清零 `StandingChangeCost`，避免周常/Scav 日常刷新仍扣商人声望。✅
19. 【修复】[任务系统][3X4任务标记]：新增 `Quest3X4PrerequisiteCalculator`，按 5.0 任务数据动态计算 Collector/3X4 任务链及前置任务；对起始条件要求商人等级/声望的任务，同时覆盖相关商人的全部非剧情、非隐藏任务（`IncludeAllTraderQuests = true`），在全部语言的任务名称后追加标记；动态结果为空时回退旧静态表。✅
20. 【修复】[任务系统][任务条件]：`QuestValue` 处理增加空值保护；任务冷却时长、击杀无视区域/无视 AI 种类、上交物品无需带勾、任务要求数量等逻辑适配 5.0 条件结构。✅
21. 【修复】[藏身处][升级无限制]：清理阶段 `Requirements`、`Improvements[].Requirements` 以及区域级别 `Requirements`，修复 5.0 新改善项仍要求等级/材料的问题。✅
22. 【修复】[藏身处][区域加成等级]：`SetBonusesLevel` 同时处理 `stage.Bonuses` 与 SPT 5.0 新增的 `stage.Improvements[].Bonuses`；数值型加成按倍率放大，解锁类/文本类/AdditionalSlots 保持原值；本轮进一步限制为只放大正向增益，避免 x5/x10 把负向减益一起放大。✅
23. 【修复】[藏身处][仪式圈返回时间]：覆盖 `CraftTimeThresholds`、全部 `DirectRewards` 与藏身处任务奖励时间 `HideoutTaskRewardTimeSeconds`；配置为 `-1` 时保留默认时间，不再硬编码 30 秒。✅
24. 【修复】[战局默认选项]：`RaidDefault` 补齐 `enablePve`、`randomWeather`、`randomTime` 三个开关向 `inRaid.raidMenuSettings` 的写入。✅
25. 【修复】[子弹数据]：AmmoInfo 的弹药判定覆盖 `Rocket` 子类；描述文本改为通过 `LocalesServer.PrependInfo` 在各语言原有描述前追加前缀，保留原文并为缺失 Key 的语言自动创建描述，不再把中文描述覆盖到所有语言。✅
26. 【修复】[实时跳蚤]：`LoadPrice` 改为遍历价格数据中的所有正价条目并写入服务端价格表（已有价格覆盖、缺失 ID 补充，`price <= 0` 跳过）。✅
27. 【修复】[配置加载]：`config.json` 解析改为先合并 `defaultConfig.json` 并执行旧字段迁移，再交给 SPT `JsonUtil` 反序列化；缺少嵌套配置节时不再因空引用中止加载。✅
28. 【修复】[物品字段对齐]：MGModServer 的 17 个 `traders/MarecGents/items/*.json` 逐个与 `origin` 指向的 SPT 5.0 原版物品比对 `_props` Key 集合，补齐 `IsNotDeletableFromQuestStashAfterQuestComplete`、`RagfairLevelToTrade`、`CategoryAnimationModId` 等缺失 Key，清理 `DropSoundType` 等原版不存在的 Key；最终 17 个文件缺失 0、多余 0。✅
29. 【修复】[自定义物品][特殊任务物品箱]：`origin` 修正为 `5c093e3486f77430cb02e593`（`item_container_dogtag`），顶层 `_proto` 同步修正为 `577e1c9d2459773cd707c525`，与新的 `origin` 一致；允许过滤列表更新为 14 种特殊物品，与模板内 14 种各 5 个的配置对应。✅
30. 【修复】[自定义物品][弹挂父级]：`MG-RigVelocitySystems-Enhance.json` 顶层 `_parent` 修正为 `6ae864717886424b15086333`（ChestRig），与 `origin` 一致，确保 5.0 弹挂护甲相关逻辑可正确识别。✅
31. 【修复】[战局系统][天气预设权重]：`SetWeatherPresetWeightsType1` 改用 `CultureInfo.InvariantCulture` 生成数值键，避免非点号小数点区域设置下权重键不匹配；新增 `presetWeights`、`values`、`weights` 空值及长度校验，重复数值键改为累加权重而非覆盖。✅
32. 【修复】[任务系统][任务数量条件]：`QuestValue` 仅对 `FindItem`、`HandoverItem`、`LeaveItemAtLocation`、`PlaceBeacon`、`SellItemToTrader` 且 `Value > 0` 的数量型条件生效，避免误改商人声望、技能、藏身处等级等非数量条件。✅
33. 【修复】[任务系统][任务免费重置]：四类可重复任务的 `ChangeCost` 清零由固定处理第一项改为遍历全部条目，兼容空列表及多项费用配置，并在重复任务模板或任务类型为空时跳过。✅
34. 【修复】[独立物品][加载校验]：`TemplatesServer.AddMGItemsToDB` 改为返回 `bool`，`cloneId` 不存在、`CreateItemResult.Success` 为 false、添加异常或 `newId` 未进入物品表时返回 `false` 并输出失败原因；`CustomItemServices` 据此跳过该物品的 Assort/Buff 后续注册，避免半加载。✅
35. 【修复】[自定义商人][模板保护]：`CustomTraderServices` 在商人 `base.json` 缺少 `Insurance` 或 `Repair` 节点时记录日志并跳过加载，避免空引用；`LoyaltyLevels` 为空时保留原模板等级，不再用 null/空数组覆盖；物品成功加入后才登记过滤映射。✅
36. 【修复】[自定义商人][Assort 保护]：`TradersServer.AddAssortsToTrader` 在方法入口检查 `assorts` 为空，写入前检查 Assort 列表为空或缺少 `hideout/hideout` 主物品并跳过，返回 `bool` 表示是否成功；`CustomAssortServices` 仅在成功时计数，`CustomItemServices` 对售卖配置添加失败记录警告，日志前缀修正为 `TradersServer`。✅
37. 【修复】[配置迁移][BotNameAdd]：修正 `MigrateLegacyConfig` 的迁移方向，改为从 `Bot.BotSystem.BotNameAdd` 复制到 `Config.BotSystem.BotNameAdd`，仅在新位置缺失时写入，避免旧版设置为 `true` 时被默认值覆盖丢失。✅
38. 【修复】[存档模板][MG Easy Start]：移除预置的实验室白卡及专用 SICC，修复完成“和 Therapist 交谈”后隐藏任务 `6909e9db9ce51fc8cd014c6e` 立即完成，进而通过隐藏门控直接解锁“前往 TerraGroup 秘密设施”的问题。✅
39. 【修复】[存档模板][MG Easy Start]：情报中心由预建 3 级改为 0 级，避免隐藏任务 `69d3a645472b60329903b737` 立即完成并通过 `69a961df27397b6c1e098689` 提前开启 Boreas 章节；同时保留“门票”章节建立/升级情报中心的剧情任务（如 `68e19fee596a40531902e73c`）。✅
40. 【修复】[存档模板][MG Easy Start]：移除预置的克鲁格洛夫钥匙卡、空白 RFID 钥匙卡、已激活克鲁格洛夫钥匙卡，避免“门票”章节“获得逃离塔科夫的门票”等任务被初始物品直接完成；玩家需按剧情获取/制作这些钥匙卡。✅
41. 【修复】[存档模板][MG Easy Start]：商人初始仅解锁 Therapist（医生）、Ragman（服装商）、Fence（黑商），其余商人恢复为按正常主线/任务解锁；独立商人保持各自 `unlockedDefault = true` 默认解锁。初始信任等级恢复为 1、消费额归 0、`jaegerUnlocked = false`，常规商人初始好感统一为 1.0，BTR 司机保持 0.2（避免剧情任务 `68e91563` 因 BTR 好感 ≥0.4 自动满足）。✅
42. 【修复】[存档模板][MG Easy Start]：同步更新模板描述；保留 14 个文件包与 9 个 SICC（含满迷宫入门卡 SICC），钥匙卡调整为 262 种模板 / 287 件实体。✅

## 变更

0. 【变更】[配置模型]：`USECRate`、`AISpawnNumber` 迁移到 `Locations` 节点，`BotNameAdd` 迁移到 `Config.BotSystem`；旧版 `config.json` 在加载时自动迁移，不覆盖已有新字段。✅
1. 【变更】[配置模型]：移除 5.0 中没有消费点的 `Globals.LootMultiplier.Value` 字段（贵重物品物资倍率）；保留 `Globals.LootMultiplier.Global` 全局物资倍率。✅
2. 【变更】[配置同步]：`res/config/config.json`、`res/config/defaultConfig.json` 与编辑器配置同步更新；容器扩容默认项扩展至 36 项，地图回保默认键补齐 5.0 新地图。✅
3. 【变更】[存档模板][MG Easy Start]：重构为“20 级中后期启程版”，并同步更新模板描述。✅
   - 等级与剧情：玩家等级 20；补齐 Bear/USEC 各 12 个 SPT 5 新字段（基线取自原版 `Unheard` 模板）；`Quests`、`Achievements`、`TaskConditionCounters`、`TradersInfo`、`ReadQuestData`、`UnlockedLocations` 清空，`setQuestsAvailableForStart`、`setQuestsAvailableForFinish` 均为 `false`，任务、成就与剧情推进从零开始。✅
   - 商人：`initialLoyaltyLevel` 全部为 1，`initialStanding` 为 `default = 1.0` 且 BTR 司机为 0.2，`initialSalesSum = 0`，`jaegerUnlocked = false`；`lockedByDefaultOverride` 仅包含 Therapist、Ragman、Fence，使初始仅医生、服装商与黑商解锁，其余商人按正常主线/任务奖励解锁；独立商人（MG 商人、FG 商人）保持各自 `unlockedDefault = true` 默认解锁。`setQuestsAvailableForStart`、`setQuestsAvailableForFinish` 均为 `false`；20 级时常规商人按等级与好感门槛重算信任等级（多数为 2 级、Fence 为 1 级）。✅
   - 藏身处：仓库 4 级；通风、安保、卫生间、发电机、供暖、集水器、医疗站、营养部、休息区、工作台、靶场、照明为 3 级；情报中心保持 0 级（不预建，随“门票”等主线任务升级）；图书馆、Scav 宝箱、健身区、仪式圈为 1 级；比特币矿场 2 级并预装 10 张显卡，发电机 3 级 6 个燃料槽均装入 100% 金属燃料桶（`Resource.Value = 100`、`UnitsConsumed = 0`）；其余区域保持 0 级。✅
   - 技能：50 个通用技能为 15 级（`Progress = 1500`），耐力、力量为 20 级（`Progress = 2000`）；Bear 侧保留 5 个 Bear 专属技能、USEC 侧使用 5 个 USEC 专属技能（`UsecArsystems`、`UsecDeepweaponmodding`、`UsecLongrangeoptics`、`UsecNegotiations`、`UsecTactics`），Bot 专用 2 项及各自阵营专属项均为 0 进度，没有精英技能。✅
   - 仓库与物资：✅
     - 外层仓库 10 个根容器：4 个 THICC 物品箱（2 个满配、2 个空）、2 个空 THICC 武器箱、2 个空 Scav 垃圾箱、1 个空防弹插板箱、1 个特殊物品箱。
     - THICC1：24 个满弹药箱（SPT 5 全部穿甲 40～49 的 24 种弹药，每箱 7×7 按最大堆叠放满，共约 67,865 发）、1 个满食品箱（32 应急用水、16 军用饼干、16 大号炖牛肉罐头）、1 个装满 64 个 MG-Propital 的医疗箱、13 个空弹匣箱，网格占用 192/196。
     - THICC2：4 个防弹衣维修套件（资源 1500）、4 个武器维修套件（资源 1200）、4 个钱箱（2,000 万卢布、50 万美元、50 万欧元、1 万 GP、5,000 TarCoin，按原版堆叠上限共 190 叠）、14 个地图/类别分组文件包与 7 个溢出 SICC、1 个空备用文件包、1 个空备用 SICC、装满 25 张迷宫入门卡的 SICC、1 个空狗牌包、2 个空注射器收纳盒，网格占用 123/196。
     - 地图钥匙/门卡共 262 种模板、287 件实体：261 种普通钥匙各 1 把，迷宫入门卡 26 张（地图文件包内 1 张 + 专用 SICC 25 张）；不预置实验室白卡，以及“门票”章节的克鲁格洛夫钥匙卡、空白 RFID 钥匙卡、已激活克鲁格洛夫钥匙卡。✅
     - 特殊物品箱装入 14 种许可物品各 5 个，共 70 件；因 THICC 原版过滤器不包含该自定义容器，该箱作为独立根容器放在外层仓库。
4. 【变更】[自定义物品][特殊任务物品箱]：内部网格由 10×10 调整为 11×10，以容纳 14 种许可物品各 5 个（共 70 件）；其余属性保持不变。✅

## 优化
0. 【优化】[配置应用]：将分散在 `ConfigsServer`、`GlobalsServer`、`TemplatesServer` 等类中的大量 5.0 配置应用逻辑集中到 `ConfigSettingServices`，统一按配置最终值执行并减少重复处理。✅
1. 【优化】[数据兼容]：`MGUtils` 新增原始 JSON 文本读取与 `JsonUtil` 反序列化辅助方法，配合默认配置合并和旧字段迁移使用。✅
## 移出
0. x

# MG-Mod v1.1.6.050000
## 新增
0. 
## 修复
0. 【修复】[独立物品]：修复部分独立物品在 5.0 下无法正常显示或使用的问题，包括图标异常、购买卡住、无法堆叠、上架或投保等；涉及回血针、BUFF 针、M60/PKP/RPD 反物质弹药盒、武器箱、超级狗牌包、B25U/CQR/SE-5 握把、MG 野战手术包、扩容安全箱。✅
1. 【修复】[地图区域][PMC 战术小队]：补全 5.0 新增地图的区域信息，修复在部分新地图开启 PMC 战术小队时服务端无法启动的问题。✅
2. 【修复】[本地化]：修复独立存档描述、PMC 语音台词及部分自定义文本在 5.0 下不显示的问题。✅
3. 【修复】[T7 热成像/夜视仪]：修复 5.0 下 T7 热成像与夜视仪视觉效果异常、相关设置不生效的问题。✅
4. 【修复】[独立商人]：修复商人配置未填写保险或维修项目时，商人的保险、维修功能被意外关闭的问题。✅
## 变更
0. 【版本】版本号更新至 v1.1.6.050000，适配 SPT 5.0.0 / EFT 5.0.X。✅
1. 【资源】适配并重新制作 5.0 版本的Unity6独立物品、MG 瞄具、比特币与弹挂布局资源；新增 MG LBT-1961A-01 弹挂布局；移除 Vudu 瞄具中已失效的旧资源依赖。✅
2. 【配置】配置编辑器默认界面语言调整为简体中文。✅
## 优化
0. x
## 移出
0. 【移出】[特色功能][钥匙分类]：正式退役“钥匙分类”功能，并移除配置编辑器中的对应开关；游戏原版 5.0 图鉴已自带按地图分类的钥匙列表。✅

# MG-Mod v1.1.5.040106
## 新增
1. 【功能】[养成系统][仪式圈]-[奖励返回时间]：调整仪式圈奖励返回时间。✅
2. 【功能】[养成系统][仪式圈]-[奖励物品价值]：调整仪式圈奖励物品价值。分别为：默认，一般，较高，极高。默认最低，极高最高。✅
3. 【功能】[养成系统][仪式圈]-[魔法时间概率]：触发超短返回时间概率。✅
4. 【功能】[养成系统][仪式圈]-[魔法时间条件]：超短返回时间触发条件：献祭物品价值阈值。✅
5. 【功能】[HideoutServer][藏身处配方添加]：现可以允许使用自定义数据结构撰写自定义藏身处配方并添加。暂无调用，仅公有方法。✅
6. 【功能】[养成系统][任务系统]-[任务要求数量]：调整任务完成的数量条件。✅
7. 【功能】[养成系统][任务系统]-[上交物品无需带勾]：上交物品的任务无需物品带勾（战局内找到）。✅
8. 【功能】[养成系统][任务系统]-[击杀无视区域限制]：限制地图区域的击杀任务可以在任意地点击杀目标从而完成任务。✅
9. 【功能】[养成系统][任务系统]-[击杀无视AI种类]：要求击杀特定AI种类的任务可以击杀任意目标从而完成任务。✅
10. 【功能】[养成系统][任务系统]-[任务间冷却时长]：调整具有冷却时间的任务的冷却时长。✅
11. 【功能】[特色功能][独立商人]：新增商人独立物品插件配置，用于标注物品的需求特性，如“添加强制黑名单”，“ 瞄具物品允许热成像下使用”等。✅
12. 【功能】[特色功能][独立商人]-[麻瓜商人][自制物品]：【麻瓜硬币】（0.5 MG Coin），麻瓜商人处专属货币，用于兑换麻瓜出品的自家货物，并且可以用来兑换GP币，只不过有些小贵。✅
13. 【功能】[特色功能][独立商人]-[麻瓜商人][自制物品]：【MG Vudu-1_6x24 淬火】，淬火皮肤的Vudu镜子，支持在热成像下正常使用。✅
14. 【功能】[特色功能][独立商人]-[麻瓜商人][自制物品]：【MG ELCAN Specter HCO 全息瞄具 星尘翡翠巨蟒】，一半星辰巨蟒，另一半翡翠巨蟒皮肤的HCO全息瞄具，支持在热成像下正常使用。✅
15. 【功能】[特色功能][独立商人]-[麻瓜商人][自制物品]：【MG Walther MRS反射式瞄具 粉红DDPAT】，粉红DDPAT皮肤的MRS反射式瞄具，支持在热成像下正常使用。✅
16. 【功能】[特色功能][独立商人]-[散落物资]：支持通过商人目录 `location/looseLoot.json` 向指定地图注入自定义散落物资刷新点（按 `template.Id` 合并、深拷贝隔离，支持动态/强制刷新点）。✅
17. 【功能】[装备优化][头盔]-[面具视野无覆盖]：新增 `Templates.Helmet.FaceCover` 配置项；开启后移除头盔/面罩的 `FaceShieldComponent` 与 `FaceShieldMask`，消除面罩对第一人称视野的遮蔽。✅
## 修复
1. 【修复】[独立商人]：修复商人加载时 `scope_allow_in_thermal` 为 null 导致 `AddRange` 抛 `ArgumentNullException`、整个商人加载中断的问题。✅
2. 【修复】[独立商人]：修复独立物品无法投保——`templates/handbook.json` 缺少 4 个瞄具（`...0024`–`...0027`）条目，投保价值被计算为 0 而判定为无效物品。✅
3. 【修复】[独立商人]：修复限量库存商品售罄后不刷新——`traderData/assort.json` 改为 `UnlimitedCount: true` + `StackObjectsCount: 9999999`。✅
4. 【修复】[装备优化][头盔]-[面具视野无覆盖]：修正原逻辑只匹配 Headwear 父分类、导致独立面罩物品（Altyn、Maska-1SCh、Rys-T、独立防弹面罩等）不生效的问题；改为按 `FaceShieldComponent` 组件本身匹配，覆盖当前 SPT 数据中的全部 18 个面罩物品。✅
## 变更
1. 【版本】版本号更新至 v1.1.5.040106。✅
2. 【适配】SPTushonka 包引用升级至 4.1.6（SPT 4.1.6 适配，API 无变动）。✅
3. 【配置】`config.json` / `defaultConfig.json` 的 `Templates.Helmet` 新增 `FaceCover`，默认 `false`。✅
4. 【说明】开启 `FaceCover` 后除视觉遮罩外，也会移除面罩组件的防闪光、命中划痕等行为；面罩护甲仍由 `ArmorComponent` 正常结算。✅
## 优化
0. x
## 移出
0. x

# MG-Mod v1.1.4.040105
## 新增
0. x
## 修复
0. x
## 变更
1. 【版本】版本号更新至 v1.1.4.040105。✅
2. 【适配】SPTushonka 包引用升级至 4.1.5（SPT 4.1.5 适配，API 无变动）。✅
## 优化
0. x
## 移出
0. x

# MG-Mod v1.1.3.040103
## 新增
1. 【功能】[特色功能][独立商人]-[麻瓜商人]：新增 13 个 hideout 物品（item004–item00g），含对应兑换方案与忠诚度等级。✅
## 修复
1. 【功能】[独立商人]：修复 traderInfo.json 保险字段大小写（minreturnTime→minreturntime，SPT JsonUtil 大小写敏感），保险返还时间不再静默失效。✅
2. 【功能】[独立商人]：修复 traderInfo.json 缺失时空引用崩溃（提前 return）。✅
## 变更
1. 【版本】版本号更新至 v1.1.3.040103（适配 SPT 4.1.3 / SPTushonka）。✅
2. 【架构】包引用升级至 SPTushonka.* 4.1.3（4.1.x API 线无需代码级适配，四项目全量核查通过）。✅
## 优化
0. x
## 移出
0. x

# MG-Mod v1.1.2.040102

## 新增
1. 【功能】[独立物品]：新增 RPD 反物质弹药盒。✅
## 修复
0. x
## 变更
1. 【架构】[数据流]：新增底层数据服务 DatabaseServices/ConfigServices（聚合 SPT 表与配置访问），Server 层不再直接注入 SPT 类型——隔离 SPT 版本/框架升级影响，未来升级只改这两处门面即可。✅
2. 【版本】SptVersion 调整为 ~4.1.0（适配 SPT 4.1.x 全系列）。✅
## 优化
1. 【架构】[数据流]：清理 ConfigSettingServices/CustomProfileServices 未使用的日志注入。✅
## 移出
0. x

# MG-Mod v1.1.1.040102-Hotfix.1

## 新增
0. x
## 修复
1. 【功能】[特色功能][独立功能][独立商人]：修复商人处出售范围，现允许所有品类物品在麻瓜商人处出售。
## 变更
0. x
## 优化
0. x
## 移出
0. x

# MG-Mod v1.1.1.040102

## 新增
0. x
## 修复
1. 【功能】[常规设置]：修复 config.json 损坏（如上次保存中断留下半写文件）导致服务端二次启动报"文件错误"的问题——读取配置增加容错，缺失/损坏自动回退 defaultConfig.json 并输出醒目日志。✅
2. 【功能】[常规设置]：修复 config.json 合法但缺少顶层字段（如 MGCustom）时 ModSetting 空引用崩溃——各功能段逐一判空防护。✅
## 变更
1. 【版本】版本号更新至 v1.1.1.040102。✅
2. 【构建】MGMod.csproj 显式复制全部运行时目录（bundles/bundles.json/db/images/Logg/res/traders），修复单独构建服务端产物缺文件的问题。✅
## 优化
1. 【功能】[常规设置]：defaultConfig.json 单一来源（编辑器通过 Link 引用服务端文件），避免双份拷贝漂移。✅
## 移出
0. x

# MG-Mod v1.1.0.040102

## 新增
1. 【功能】[独立商人]-[麻瓜商人]-[物品]：新增 9 个芳纶内衬软甲（前/后/左/右/护颈/双肩/腹股沟/后腹股沟），复用 FG 软甲模板强化（armorClass 6），本次仅注册暂不出售，为后续装备开发打底。✅
2. 【功能】[独立商人]-[麻瓜商人]-[物品]：新增 MG 战术弹挂（MG_Velocity_Systems，multipurpose 模板，橙色背景），自定义 14 格布局 Grids（100 段 id），RigLayoutName 占位待客户端布局注入。✅
3. 【功能】[独立商人]-[麻瓜商人]-[任务]：新增任务《初次见面》（Elimination，地点实验室）：接取即赠送 MG 战术弹挂，需在实验室击杀掠夺者 10 名 + PMC 5 名。✅
4. 【功能】[客户端资源]-[目录重构]：服务端 mod 客户端注入资源统一收归 `bundles/resources/` 目录（对应 Unity Resources 系统，与 SPT bundle 链路隔离），按类型分子目录（rig 布局等）。✅
5. 【功能】[独立商人]-[麻瓜商人]-[任务]：TestQuest1 任务图片更新为 MGQuest0.jpg、《初次见面》使用 MGQuest1.jpg。✅
6. 【功能】[独立商人]-[麻瓜商人]-[物品]：新增 7 块插板出售（6级前后板 SAPI GAC/KITECO、6级侧板 Granit/SSAPI、5级前后板 SAPI、5级侧板 Korund/SSAPI），分级定价 1.5万~5万卢布、忠诚 2~4 级。✅
7. 【功能】[独立商人]-[麻瓜商人]-[物品]：MG 战术弹挂注册进图鉴 handbook（弹挂分类）——修复跳蚤市场无法上架。✅
8. 【功能】[独立商人]-[麻瓜商人]-[商人系统]：支持收购玩家物品（items_buy 配置：弹挂/护甲/针剂/内置插板/武器/弹药/医疗类）——护甲/弹挂甲等可出售给商人。✅
## 修复
1. 【功能】[客户端资源]-[RigLayout]：修复 MG 战术弹挂打开后窗口高度错误（底部空一行黑色）——布局根对象 sizeDelta(344×400) 与 LayoutElement MinHeight(457) 不一致导致窗口按 LayoutElement 457 渲染，重新跑 Configure Rig Layout 同步为 400 后重新打包 bundle。✅
2. 【功能】[独立商人]-[麻瓜商人]-[任务]：修复《初次见面》任务地点错误（误设为海关 bigmap）——更正为实验室（laboratory），并给两个击杀条件补充 Location(实验室) 子条件，确保掠夺者/PMC 击杀仅在实验室计数。✅
3. 【功能】[独立商人]-[麻瓜商人]-[任务]：修复《初次见面》击杀条件不计数（PMC 条件 Kills 子条件 value 误写为 5、部署版掠夺者条件误写为 10——客户端击杀判定为 `1>=value`，value>1 永远不命中）——修正为 1，击杀恢复正常计数。✅
## 变更
1. 【版本】版本号更新至 v1.1.0.040102（适配 SPT 4.1.2）。✅
2. 【功能】[独立商人]-[麻瓜商人]-[物品]：MG 战术弹挂上架商人（10万卢布），完成《初次见面》任务后解锁购买（questassort）。✅
## 优化
0. x
## 移出
0. x

# MG-Mod v1.0.1.040102
## 新增
1. 【功能】[特色功能]-[独立功能]-[麻瓜商人]：添加预设出售：迷宫地图海岸线地下室入口钥匙。✅
2. 【功能】[特色功能]-[独立功能]-[麻瓜商人]：添加预设出售：火箭发射器。✅
3. 【功能】[养成系统]-[任务系统]-[3X4任务标记]：新增 3X4 任务标记功能（任务名附加 ✅3X4 标记，quest3X4.json 配置任务列表）。✅
4. 【功能】[战局系统]-[地图回保]：新增 Labyrinth（迷宫）地图回保设置。✅
## 修复
1. 【功能】[养成系统]-[任务系统]-[3X4任务标记]：修复任务名不存在时拼接 null 导致崩溃的问题（增加空值防护）。✅
## 变更
1. 【功能】[战局系统]-[资源设置]：各物资倍率新增 x0 选项（关闭刷新物资）。✅
## 优化
1. 【功能】[特色功能]-[独立功能]-[麻瓜商人]：优化麻瓜商人预设出售子弹价格/种类/分级。✅
## 移出
0. x

# MG-Mod v1.0.0.040102
## 新增
1. 【功能】【战局系统】[AI设置][PMC怒吼]：战局内杀掉的PMC人机会在你战局结束时私信你消息，添加了许多大废物时期写的各种嘲讽语句，内置25种语言语料。✅
2. 【功能】【战局系统】[AI设置][各地图AI难度分布]：调整后生成的ai会根据设置调整大脑种类。分为简单地图和困难地图两大类。同时受到AI大脑功能的影响，即便设置为简单，如果AI大脑设置为困难，实际难度会更高，此时的困难甚至会超级地狱。✅
3. 【功能】【战局系统】[AI设置][AI名字池]：将群友的id添加进PMC的USEC和BEAR阵营的名字池。✅
4. 【功能】【战局系统】[AI设置][PMC战术小队]：在各地图的随机位置以50%概率刷新三人PMC小队，BEAR和USEC阵营均有✅
5. 【功能】【战局系统】[AI设置][地图刷新参数优化]：优化了战局中scav刷新的最大最小距离，刷新时间间隔，和刷新持续时间等参数。✅
## 修复
1. 【功能】【战局系统】[AI设置][PMC怒吼]：修复本地化文件写入路径基准不一致导致语料无法正确写入SPT语言文件的问题，统一读写路径基准。✅
2. 【功能】【战局系统】[AI设置][PMC怒吼]：修复语料合并时killer/victim/suffix字段缺失导致的空引用崩溃，以及编号解析异常导致启动报错的问题。✅
3. 【功能】【特色功能】[独立存档]：移除写入前的冗余文件存在性判定，简化路径逻辑。✅
## 变更
1. 适配SPT-4.1.2服务端框架，包引用升级至4.1.2，版本升至v1.0.0.040102。✅
2. 【功能】【特色功能】[AI设置]新增BotSystem键位分组，AI名字池/PMC战术小队/地图AI难度分布/地图刷新参数等开关统一收纳管理。✅
3. 移除未使用的QuestFixJson路径常量。✅
## 优化
1. 序列化输出改为缩进格式，生成的JSON文件更易读，便于用户查看和反馈。✅
2. 【功能】【战局系统】[AI设置][PMC怒吼]：语料合并改为固定偏移幂等写入，避免多次启动后语料重复累积。✅
3. 【架构】【养成系统】[物品模板]：优化TemplatesServer判别逻辑（TryGetValue替代ContainsKey+索引），提升查询效率。✅
## 移出
0. x

# MG-Mod v0.9.0.040101
适配SPT-4.1.1版本。✅
## 新增
0. x
## 修复
0. x
## 变更
0. x
## 优化
0. x
## 移出
0. x

# MG-Mod v0.9.0.040100
大版本更新至v0.9.0，全面适配SPT 4.1.0版本全新服务端架构。
## 新增
1. 【日志系统】：添加日志文件夹Logg，为后续Mod加载提供日志保存目录，便于开发测试和用户问题反馈。
## 修复
1. 【功能】[战局系统][战局设置][BOSS刷新率]：修复boss刷新100%，避免刷和boss无关的高强度bot，比如寻血猎犬。✅
2. 【功能】[战局系统][战局设置][空头种类]：修复种类条件判定及权重设置。✅
## 变更
1. 【功能】[养成系统][装备优化-附魔]：由于服务端架构改变，某些字段消失，附魔功能部分逻辑进行变更。
## 优化
1. 【功能】[战局系统][战局设置][撤离时间无限制]：“撤离时间限制”和“撤离经验限制”同步修改。✅
2. 【功能】[养成系统][仓库优化][子弹堆叠调整]：当堆叠选择x2及以上时，设置子弹重量为0，避免超重。✅
3. 【功能】[特色功能][其他功能][实时跳蚤]：在添加大陆友好api同步链接基础上，添加price.json类匹配和异常数据筛除逻辑，避免数据同步报错和无法加载。✅
## 移出
0. x
## 已知BUG
1. 概率触发：跳蚤市场物品输入价格后无法点击出售按钮。最开始出现几次后，后续测试此现象消失，待反馈。❌


# MG-Mod v0.8.6.040013

## 新增
1. 【功能】[特色功能][独立功能][独立存档]：添加MG Easy Start存档可用。附带【任务】[枪匠1-25]枪械预设。✅
2. 【功能】[特色功能][独立功能][独立预设]：新增独立预设功能，支持在独立物品中写枪械预设，或在assorts文件夹写单独的预设文件。✅
3. 【功能】[特色功能][独立功能][独立商人]：新增出售物品<特殊任务物品箱>，用于存放标记器M2000，摄像头，干扰器，绊线钩。建议放置在特殊物品栏最右侧。✅

## 修复


## 变更


## 优化
1. 【功能】[特色功能][实时跳蚤]：调整云端跳蚤价格文件获取逻辑，针对Github连接不稳定现象提供了两条获取路径，提高获取成功率。✅

## 移出

# MG-Mod v0.8.5.040013

## 新增
1. 【MGEditor】34种主题配色✅


## 修复
1. 【功能】[特色功能][其他功能][实时跳蚤]：Github Token过期导致无法同步。✅


## 变更



## 优化



## 移出


# MG-Mod v0.8.4.040013

## 新增

1. 【功能】[战局系统]—[战局设置]：死亡不掉落 ✅
2. 【功能】[战局系统]—[战局设置]：Scav装备优化 ✅

## 修复



## 变更

1.【功能】[战局系统]—[战局设置]：[Scav战局优化]  更名为 [Scav无冷却] ✅

## 优化

1. 【功能】[养成系统]—[装备优化-附魔]—[护甲附魔]|[枪械附魔]：护甲、枪械允许附魔的技能等级由10调整为0。刚出生即可为武器附魔。✅
2. 【功能】[养成系统]—[基础属性]—[技能经验优化] ：修改各项参数使经验增长尽可能平衡。✅
3. 【功能】[养成系统]—[装备优化-武器]—[武器无故障]：优化武器无故障修改参数。✅

## 移出



## 下载链接

- 百度网盘 链接： https://pan.baidu.com/s/1YmnzM_NG2lppd_6NZvXl3A?pwd=MGYY 提取码: MGYY 
- 迅雷网盘 链接： https://pan.xunlei.com/s/VOj_Bo0LqBe_ZFYC0JCPl1D7A1# 提取码：t8c9
- 夸克网盘 链接： [https://pan.qu删掉汉字ark.cn/s/1a972f63b2bf?pwd=md3z](https://pan.xn--quark-im6hn46csop9rs.cn/s/1a972f63b2bf?pwd=md3z) 提取码：md3z 
- 123网盘 链接： https://www.123684.com/s/txrKjv-WsQq3 提取码:MGYY
- 蓝奏云盘 链接：[https://wwbbc.l删a掉n汉z字n.com/id0f93qzfa1g](https://wwbbc.l删a掉n汉z字n.com/id0f93qzfa1g) 提取码：7i89
- GitHhub 链接：https://github.com/MarecGents/MG-Mod/releases/latest

# MG-Mod v0.8.3.040013

## 新增

1. 【功能】[养成系统]-[藏身处]：藏身处升级无限制✅
2. 【功能】[养成系统]-[藏身处]：藏身处区域加成等级✅

   **功能描述**——区域等级的加成级别，比如：能量恢复速率、能量上限提升、仓库容量扩展、燃料消耗减免等。

   | 加成级别 | 数值，速率等 | 百分比加成（%） | 百分比减免（%） |
   | -------- | ------------ | --------------- | --------------- |
   | 默认加成 | ×1           | +0              | -0              |
   | 双倍加成 | ×2           | +10             | -10             |
   | 五倍加成 | ×5           | +20             | -20             |
   | 十倍加成 | ×10          | +50             | -50             |

3. 【功能】[养成系统]-[藏身处]：藏身处区域无需供电✅
4. 【功能】[养成系统]-[藏身处]：健身房锻炼百分百成功✅
5. 【功能】[养成系统]-[藏身处]：健身房锻炼无惩罚✅
6. 【功能】[养成系统]-[藏身处]：健身房锻炼奖励倍率✅

## 修复



## 变更



## 优化



## 移出









