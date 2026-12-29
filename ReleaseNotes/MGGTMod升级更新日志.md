# 发布链接
## MG-GT-Mod v0.4.0.040100 - v0.4.0.040101
爱发电主页链接：https://ifdian.net/a/MarecGents
论坛主页链接：https://sns.oddba.cn/author/92586
Github链接：https://github.com/MarecGents/MG-GT-Mod/releases/latest
百度网盘链接: https://pan.baidu.com/s/1smGqyFzbDV832-InjMc4tQ?pwd=MGYY 提取码：MGYY 
迅雷网盘链接：https://pan.xunlei.com/s/VOz1L_Ve67UJiRWNK0xRdmYeA1?pwd=ijjz 提取码：ijjz
夸克网盘链接：https://pan.quark.cn/s/47cd989d2a57?pwd=MzAt 提取码：MzAt
123 网盘链接：https://1827650002.share.123pan.cn/123pan/txrKjv-Q6Gy3?pwd=MGYY# 提取码：MGYY

# MG-GT-Mod v0.5.6.050001
## 新增
0. x
## 修复
0. 【修复】[物品字段对齐]：MGGTMod 的 14 个 `traders/FlanrecGents/items/*.json` 逐个与 `origin` 指向的 SPT 5.0 原版物品比对 `_props` Key 集合；补齐 `IsNotDeletableFromQuestStashAfterQuestComplete`、`RagfairLevelToTrade`、`BodyPartPriority`、`IsSecretExitRequirement`、`LeftHandItem`、`MetascoreGroup`、`RarityPvE` 等缺失 Key，清理 `DropSoundType` 等原版不存在的 Key；最终 14 个文件缺失 0、多余 0。✅
1. 【修复】[共享代码]：`HideoutServer` 同步 MGModServer 的 5.0 修复，包括藏身处升级无限制清理完整需求链、区域加成倍率覆盖阶段与改善项、QTE 奖励/惩罚逻辑适配等。✅
2. 【修复】[共享代码]：`BotsServer.SetBotsHealth` 改为遍历所有 `BodyParts` 套组；`ConfigsServer` 同步天气预设权重、雨量范围和全季节权重处理。✅
3. 【修复】[模型一致性]：`MGProfile` 的 3 个公共字段改为与 MGModServer 一致的属性；`ConfigSettingType`、`CustomProduction` 等共享模型同步 5.0 字段结构。✅
4. 【修复】[自定义物品][弹挂父级]：`FG-ANA-Tactical-Alpha-Rig.json` 顶层 `_parent` 修正为 `6ae864717886424b15086333`（ChestRig）；`FG-RigRBAV-Enhance.json` 顶层 `_parent` 修正为 `6ae864769f8be12373086334`（PlateCarrier），均与各自 `origin` 一致。✅
5. 【修复】[自定义商人]：`CustomTraderServices` 增加 `base.json` 的 `Insurance`/`Repair` 节点判空保护，缺失时记录日志并跳过加载；`LoyaltyLevels` 为空时保留原模板等级；独立商人物品成功加入后才登记过滤映射。✅
6. 【修复】[共享代码]：同步 MGModServer 的健壮性修复：`TradersServer.AddAssortsToTrader` 增加 `assorts`/空列表/缺少主物品检查并返回 `bool`，日志前缀修正；`TemplatesServer.AddCustomItem`/`AddMGItemsToDB` 返回创建结果/`bool` 并校验 `CreateItemResult.Success`、异常和 `newId`；`ConfigsServer.SetWeatherPresetWeightsType1` 改用 `InvariantCulture`、累加重复键并校验空值与长度。✅
## 变更
0. 【变更】[配置模型]：同步服务端 5.0 配置模型调整，包含 `AISpawnNumber`/`USECRate`/`BotNameAdd` 新位置、藏身处与任务相关配置类型、共享 `EnableValueAny<T>` 等；独立商人版本仍只启用商人相关链路，其余共享代码仅为与 MGModServer 保持一致。✅
## 优化
0. 【优化】[工具方法]：`MGUtils` 新增 `GetInt` 随机整数辅助方法，供共享服务层使用；清理未使用的 using 与构造函数依赖。✅
## 移出
0. x



# MG-GT-Mod v0.5.5.050000
## 新增
0. x
## 修复
0. 【修复】[独立商人]：修复商人配置未填写保险或维修项目时，商人的保险、维修功能被意外关闭的问题。✅
## 变更
0. 【版本】版本号更新至 v0.5.5.050000，适配 SPT 5.0.0 / EFT 5.0.X。✅
1. 【资源】适配并重新制作 5.0 版本的 FG_Alpha、FG_RBAV 弹挂布局资源。✅
## 优化
0. x
## 移出
0. x

# MG-GT-Mod v0.5.4.040106
## 新增
1. 【功能】[特色功能][独立商人]：新增商人独立物品插件配置，用于标注物品的需求特性，如“添加强制黑名单”，“ 瞄具物品允许热成像下使用”等。✅
2. 【功能】[特色功能][独立商人]-[散落物资]：支持通过商人目录 `location/looseLoot.json` 向指定地图注入自定义散落物资刷新点（与 MG-Mod 同源实现）。✅
## 修复
1. 【修复】[独立商人]：修复商人加载时 `scope_allow_in_thermal` 为 null 导致 `AddRange` 抛 `ArgumentNullException`、整个商人加载中断的问题。✅
## 变更
1. 【版本】版本号更新至 v0.5.4.040106。✅
2. 【适配】SPTushonka 包引用升级至 4.1.6（SPT 4.1.6 适配，API 无变动）。✅
## 优化
0. x
## 移出
0. x

# MG-GT-Mod v0.5.3.040105
## 新增
0. x
## 修复
0. x
## 变更
1. 【版本】版本号更新至 v0.5.3.040105。✅
2. 【适配】SPTushonka 包引用升级至 4.1.5（SPT 4.1.5 适配，API 无变动）。✅
## 优化
0. x
## 移出
0. x

# MG-GT-Mod v0.5.2.040103
## 新增
0. x
## 修复
1. 【功能】[FG商人]：修复 traderInfo.json 保险字段大小写与缺失时空引用崩溃。✅
## 变更
1. 【版本】版本号更新至 v0.5.2.040103（适配 SPT 4.1.3 / SPTushonka）。✅
2. 【架构】包引用升级至 SPTushonka.* 4.1.3（与 MGModServer 同步）。✅
3. 【架构】[数据流]：新增底层数据服务 DatabaseServices/ConfigServices（与 MGModServer 对齐），Server 层不再直接注入 SPT 类型——隔离 SPT 版本/框架升级影响。✅
4. 【版本】SptVersion 调整为 ~4.1.0（适配 SPT 4.1.x 全系列）。✅
## 优化
1. 【架构】[数据流]：清理 ConfigSettingServices 未使用的日志注入。✅
## 移出
0. x


# MG-GT-Mod v0.5.0.040102-Hotfix.2
## 新增
0. x
## 修复
1. [FG商人]：修复商人处出售范围，现允许所有品类物品在麻瓜商人处出售。
## 变更
0. x
## 优化
0. x
## 移出
0. x

# MG-GT-Mod v0.5.0.040102
FG商人新增任务系统、护甲/弹挂甲装备与自定义弹挂布局，全面适配SPT-4.1.2。✅
## 新增
1. FG商人任务系统（三任务串行任务链，完成后解锁对应物品购买权限）：
   - 《真材实料》：收集并上交5件ANA Alpha弹挂，奖励FG Alpha胸挂（爆改款）✅
   - 《硬壳》：收集并上交5件IOTV护甲，奖励FG护甲（芳纶内衬强化）✅
   - 《弹袋钢板》：收集并上交5件RBAV弹挂甲，奖励FG弹挂甲（弹袋重排+芳纶内衬）✅
2. FG商人新装备：
   - FG Alpha胸挂（ANA Tactical爆改款）✅
   - FG护甲（IOTV强化，9部位芳纶内衬满配）✅
   - FG弹挂甲（RBAV-AF强化，5部位芳纶内衬）✅
   - 9个芳纶内衬软甲（前/后/左/右/护颈/双肩/腹股沟/后腹股沟）✅
3. 自定义RigLayout弹挂布局（bundle客户端注入）：FG_Alpha（10格5×7）、FG_RBAV（11格5×7）✅
4. 护甲/弹挂甲ItemPresets完整装配预设——任何渠道（商人/跳蚤）获取均为内置软甲满配✅
5. 新增3张任务图片（FGquest001/002/003.jpg）与任务/物品背景故事文案✅
6. 护甲/弹挂甲前后左右插板装配预设（ItemPresets 预设内置 SAPI6 前后板 + SSAPI6 侧板）与商人插板出售子项（购买护甲/弹挂甲即含板）✅
7. 《硬壳》《弹袋钢板》任务奖励的 FG 护甲/FG 弹挂甲内置前后左右插板（SAPI6 前后板 + SSAPI6 侧板）与 required 芳纶软甲满配（插板+软甲全套，与商人/预设同款）✅
8. FG 商人支持收购玩家物品（items_buy 配置：弹挂/护甲/针剂/内置插板/武器/弹药/医疗类）——护甲/弹挂甲等可出售给商人 ✅
## 修复
1. 修复任务解锁物品购买（questassort）导致的服务端启动崩溃（键值方向修正：assort物品id→任务id）✅
2. 修复护甲/弹挂甲在跳蚤市场AI挂单中无软甲、亮红不可用的问题（ItemPresets预设完整装配）✅
3. 修复客户端图鉴（HandBook）加载 NRE（NullReferenceException：Object reference not set）——ItemPresets 预设 `_parent` 字段修正为根物品 `_id`（原写成物品 tpl，导致 `ItemPresetSerializer.Deserialize` 返回 Item=null）✅
4. 修复护甲/弹挂甲插板槽空板警告（Unable to randomise armor items ... slot as it cannot be found）——清空插板槽 Plate 默认值（Filter 保留可自装）✅
5. 修复 RBAV 弹挂甲 ItemPresets 预设子项 `_id` 大量重复（前6项同为 ...201，会导致预设装配错乱）——按槽位唯一化（...201~...209）✅
6. 修复 RBAV 弹挂甲商人插板子项 `_tpl` 误用软甲（9cc23608...003 放不进插板槽）——改为 SAPI6 前后板（656faf0c...）/ SSAPI6 侧板（64afdb57...）✅
7. 护甲/弹挂甲 Slots `_parent` 由原版物品 id 修正为 FG 物品 id（9cc23608...012/013）✅
## 变更
1. 任务收集条件扩展为同系列多物品（ANA弹挂系/IOTV护甲系/RBAV弹挂甲系3选多），降低完成难度✅
2. 软甲不再单独出售（禁售，仅作为护甲/弹挂甲内置部分）✅
3. 护甲/弹挂甲允许在跳蚤市场出售（玩家挂单带软甲、AI挂单预设满配）✅
4. 三任务新增击杀完成条件（与上交物品并存）：
   - 《真材实料》：任意地点击杀 5 名 scav✅
   - 《硬壳》：灯塔击杀 10 名游荡者（Rogue/exUsec，地点约束灯塔）✅
   - 《弹袋钢板》：实验室击杀 10 名 PMC（地点约束实验室）✅
## 优化
1. FG商人物品补充背景故事描述（itemsdescription），与任务剧情呼应✅
2. 依赖升级：SPTarkov 包 4.1.1 → 4.1.2（与 MGModServer 对齐，全面适配 SPT 4.1.2）✅
3. 客户端资源目录重构：`bundles/rig/` → `bundles/resources/rig/`（对应 Unity Resources 系统，与 SPT bundle 链路隔离；客户端由 MGModClient 通用加载器按类型分发注入）✅
4. 三任务击杀完成条件文本注册进 mail.json（other 条件文本 + 任务描述补充击杀要求条目）✅
## 移出
0. x


# MG-GT-Mod v0.4.0.040101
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

# MG-GT-Mod v0.4.0.040100
大版本更新至v0.4.0，全面适配SPT-4.1.0版本全新服务端架构。✅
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
