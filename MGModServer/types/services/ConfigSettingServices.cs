using _MGMod.types.models.Custom;
using _MGMod.types.models.EFT.locales;
using _MGMod.types.models.EFT.locations;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.Paths;
using _MGMod.types.server;
using _MGMod.types.utils;
using SPTarkov.Common.Logger;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Utils.Json;
using Color = Spectre.Console.Color;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class ConfigSettingServices
{
    private ConfigSettingType? configJson;
    private MGUtils mGUtils;

    private BotsServer botsServer;
    private ConfigsServer configsServer;
    private GlobalsServer globalsServer;
    private HideoutServer hideoutServer;
    private LocalesServer localesServer;
    private LocationsServer locationsServer;
    private TemplatesServer templatesServer;
    private TradersServer tradersServer;

    private ConfigServices configServices;
    private CustomItemServices customItemServices;
    // private KeyClassfyServices keyClassfyServices;
    private SyncFleaMarketServices syncFleaMarketServices;
    private CustomTraderServices  customTraderServices;
    private CustomProfileServices  customProfileServices;
    private CustomAssortServices  customAssortServices;
    private TestServices testServices;
    public ConfigSettingServices(
        MGUtils _mGUtils,

        BotsServer _botsServer,
        ConfigsServer _configsServer,
        GlobalsServer _globalsServer,
        HideoutServer _hideoutServer,
        LocalesServer _localesServer,
        LocationsServer _locationsServer,
        TemplatesServer _templatesServer,
        TradersServer _tradersServer,
        
        ConfigServices _configServices,
        CustomTraderServices _customTraderServices,
        CustomItemServices _customItemServices,
        CustomProfileServices _customProfileServices,
        CustomAssortServices _customAssortServices,
        // KeyClassfyServices _keyClassfyServices,
        SyncFleaMarketServices _syncFleaMarketServices,
            
        TestServices _testServices
        )
    {
        mGUtils = _mGUtils;

        botsServer = _botsServer;
        configsServer = _configsServer;
        globalsServer = _globalsServer;
        hideoutServer = _hideoutServer;
        localesServer = _localesServer;
        locationsServer = _locationsServer;
        templatesServer = _templatesServer;
        tradersServer = _tradersServer;

        configServices = _configServices;
        customTraderServices = _customTraderServices;
        customItemServices = _customItemServices;
        customProfileServices = _customProfileServices;
        customAssortServices = _customAssortServices;
        // keyClassfyServices = _keyClassfyServices;
        syncFleaMarketServices = _syncFleaMarketServices;
        
        testServices = _testServices;
        
        configJson = LoadConfig();
    }

    private ConfigSettingType? LoadConfig()
    {
        JsonObject? defaultRoot = null;
        try
        {
            defaultRoot = TryParseJsonObject(mGUtils.GetJsonTextFromFile(Paths.DefaultConfigJson));
        }
        catch (Exception ex)
        {
            mGUtils.Log("常规设置", $"defaultConfig.json 解析失败：{ex.Message}", Color.Red);
        }

        // 主配置：以 defaultConfig 为模板补齐缺失节/新字段并迁移旧版搬迁字段，
        // 避免合法的旧版 JSON 因缺少某个新对象而在加载/应用开关时抛 NullReference。
        try
        {
            var configRoot = TryParseJsonObject(mGUtils.GetJsonTextFromFile(Paths.ConfigJson));
            if (configRoot != null)
            {
                MigrateLegacyConfig(configRoot);
                if (defaultRoot != null) MergeDefaults(configRoot, defaultRoot);
                var config = mGUtils.DeserializeJson<ConfigSettingType>(configRoot.ToJsonString());
                if (config != null) return config;
            }
        }
        catch (Exception ex)
        {
            mGUtils.Log("常规设置", $"config.json 解析失败：{ex.Message}", Color.Red);
        }

        // 回退默认配置（与编辑器同源 defaultConfig.json，保证服务端可自愈启动）
        try
        {
            var defaultConfig = defaultRoot != null
                ? mGUtils.DeserializeJson<ConfigSettingType>(defaultRoot.ToJsonString())
                : mGUtils.GetJsonDataFromFile<ConfigSettingType>(Paths.DefaultConfigJson);
            if (defaultConfig != null)
            {
                mGUtils.Log("常规设置", "config.json 缺失或损坏，已回退 defaultConfig.json。", Color.Red);
                return defaultConfig;
            }
        }
        catch (Exception ex)
        {
            mGUtils.Log("常规设置", $"defaultConfig.json 解析失败：{ex.Message}", Color.Red);
        }

        return null;
    }

    private static JsonObject? TryParseJsonObject(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            return JsonNode.Parse(json, documentOptions: new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            }) as JsonObject;
        }
        catch { return null; }
    }

    private static void MigrateLegacyConfig(JsonObject root)
    {
        if (root["Config"] is not JsonObject config) return;

        var locations = GetOrCreateJsonObject(root, "Locations");
        MoveJsonIfMissing(config, "USECRate", locations, "USECRate");
        MoveJsonIfMissing(config, "AISpawnNumber", locations, "AISpawnNumber");

        if (root["Bot"] is JsonObject bot &&
            bot["BotSystem"] is JsonObject botSystem &&
            botSystem["BotNameAdd"] is JsonNode botNameAdd)
        {
            var configBotSystem = GetOrCreateJsonObject(config, "BotSystem");
            if (configBotSystem["BotNameAdd"] == null)
                configBotSystem["BotNameAdd"] = botNameAdd.DeepClone();
        }
    }

    private static void MoveJsonIfMissing(JsonObject source, string sourceKey, JsonObject target, string targetKey)
    {
        if (target[targetKey] != null) return;
        if (source[sourceKey] is JsonNode value) target[targetKey] = value.DeepClone();
    }

    private static JsonObject GetOrCreateJsonObject(JsonObject parent, string key)
    {
        if (parent[key] is JsonObject existing) return existing;
        var created = new JsonObject();
        parent[key] = created;
        return created;
    }

    private static void MergeDefaults(JsonObject target, JsonObject defaults)
    {
        foreach (var (key, defaultValue) in defaults)
        {
            if (target[key] is not JsonNode targetValue || targetValue == null)
            {
                target[key] = defaultValue?.DeepClone();
                continue;
            }
            if (targetValue is JsonObject targetObject && defaultValue is JsonObject defaultObject)
                MergeDefaults(targetObject, defaultObject);
        }
    }

    public async Task ModSetting()
    {
        if (configJson == null)
        {
            mGUtils.Log("常规设置", "config.json 与 defaultConfig.json 均缺失/损坏，配置未加载。", Color.Red);
            return;
        }

        var CustomSetting = GetMGCustomSetting();
        // testServices.Initialize();
        if (CustomSetting != null)
        {
            if (CustomSetting.SyncFlea) await syncFleaMarketServices.Start();
            if (CustomSetting.CustomTrader) customTraderServices.Start();
            if (CustomSetting.CustomItem) customItemServices.Start();
            // if (CustomSetting.KeyClassfy) keyClassfyServices.Start();
            if (CustomSetting.CustomProfile) customProfileServices.Start();
            if (CustomSetting.CustomAssort) customAssortServices.Start();
        }
        if (configJson.Bot != null) MGmodBots(GetBotSetting());
        if (configJson.Config != null) MGmodConfigs(GetConfigSetting());
        if (configJson.Globals != null) MGmodGlobals(GetGlobalsSetting());
        if (configJson.Hideout != null) MGmodHideout(GetHideoutSetting());
        if (configJson.Locations != null) MGmodLocations(GetLocationsSetting());
        if (configJson.Templates != null) MGmodTemplates(GetTemplatesSetting());
        if (configJson.Traders != null) MGmodTraders(GetTradersSetting());
        mGUtils.Log("常规设置", "已开启。", Color.Yellow);
    }
    
    private void MGmodBots(MGModConfig_Bot BotSetting)
    {
        // 功能：AI血量 AIHealth
        if ( BotSetting.AIHealth != 1)
        {
            botsServer.SetBotsHealth(BotSetting.AIHealth);
        }
    }
    private void MGmodConfigs(MGModConfig_Config ConfigSetting)
    {
        // airdrop.json
        // 功能：空投种类 AirdropType
        if (ConfigSetting.AirdropType != "default")
        {
            var airdrop = configServices.GetAirdropConfig();
            var Type = ConfigSetting.AirdropType;
            var Weight = airdrop.AirdropTypeWeightings;
            foreach (var w in Weight.Keys)
            {
                Weight[w] = 0;
            }
            if(Type == "moreWeapon")
            {
                Weight[SptAirdropTypeEnum.weaponArmor] = 1000;
            } 
            else if (Type == "moreFoodMedical")
            {
                Weight[SptAirdropTypeEnum.foodMedical] = 1000;
            }
            else if (Type == "moreBarter")
            {
                Weight[SptAirdropTypeEnum.barter] = 1000;
            }
            else if (Type == "moreMixed")
            {
                Weight[SptAirdropTypeEnum.mixed] = 1000;
            }
        }

        // backup.json
        // bot.json
        // core.json
        // gifts.json
        // health.json
        // hideout.json
        // 仪式圈：奖励返回时间
        if (ConfigSetting.HideoutSystem.CultistCircleTime.enable)
        {
            var circleTime = ConfigSetting.HideoutSystem.CultistCircleTime.value;
            // -1 表示保留默认时间；仅对实际配置值生效，避免把默认值覆盖成 -1。
            if (circleTime != -1)
            {
                var hideout = configServices.GetHideoutConfig();
                foreach (var craftTimeThreshold in hideout.CultistCircle.CraftTimeThresholds)
                {
                    craftTimeThreshold.CraftTimeSeconds = circleTime;
                }

                foreach (var directReward in hideout.CultistCircle.DirectRewards)
                {
                    directReward.CraftTimeSeconds = circleTime;
                }
                hideout.CultistCircle.HideoutTaskRewardTimeSeconds = circleTime;
            }
        }
        //  仪式圈：奖励物品价值
        if (ConfigSetting.HideoutSystem.CultistCultistLevel.enable)
        {
            var hideout =  configServices.GetHideoutConfig();
            hideout.CultistCircle.RewardPriceMultiplierMinMax = ConfigSetting.HideoutSystem.CultistCultistLevel.value;
        }
        // 仪式圈：魔法时间概率
        if (ConfigSetting.HideoutSystem.BonusTimeChance.enable)
        {
            var hideout =  configServices.GetHideoutConfig();
            hideout.CultistCircle.BonusChanceMultiplier = ConfigSetting.HideoutSystem.BonusTimeChance.value;
        }
        // 仪式圈：魔法时间条件
        if (ConfigSetting.HideoutSystem.BonusTimeThreshold.enable)
        {
            var hideout =  configServices.GetHideoutConfig();
            hideout.CultistCircle.HideoutCraftSacrificeThresholdRub =  ConfigSetting.HideoutSystem.BonusTimeThreshold.value;
        }
        
        // http.json

        // inraid.json
        // let inraid = MGConfigs.getConfig(ConfigTypes.IN_RAID);
        // 功能：战局默认选项 RaidDefault
        if (ConfigSetting.RaidDefault.enable)
        {
            var inRaid = configServices.GetInRaidConfig();
            inRaid.RaidMenuSettings.AiAmount = ConfigSetting.RaidDefault.aiAmount;
            inRaid.RaidMenuSettings.AiDifficulty = ConfigSetting.RaidDefault.aiDifficulty;
            inRaid.RaidMenuSettings.BossEnabled = ConfigSetting.RaidDefault.bossEnabled;
            inRaid.RaidMenuSettings.ScavWars = ConfigSetting.RaidDefault.scavWars;
            inRaid.RaidMenuSettings.TaggedAndCursed = ConfigSetting.RaidDefault.taggedAndCursed;
            inRaid.RaidMenuSettings.EnablePve = ConfigSetting.RaidDefault.enablePve;
            inRaid.RaidMenuSettings.RandomWeather = ConfigSetting.RaidDefault.randomWeather;
            inRaid.RaidMenuSettings.RandomTime = ConfigSetting.RaidDefault.randomTime;
        }

        // insurance.json
        //功能：商人百分百回保 ReturnChance
        if(ConfigSetting.ReturnChance.enable)
        {
            var insurance = configServices.GetInsuranceConfig();
            var chance = ConfigSetting.ReturnChance.value;
            foreach(var key in insurance.ReturnChancePercent.Keys)
            {
                insurance.ReturnChancePercent[key] = chance;
            }
            insurance.RunIntervalSeconds = 0;
        }

        // inventory.json
        // 功能：购买物品带钩 BuyFoundInRaid
        /*
        if (ConfigSetting.BuyFoundInRaid)
        {
            Inventory.NewItemsMarkedFound = ConfigSetting.BuyFoundInRaid;
        }
        */

        // item.json
        // locale.json

        // location.json
        // 功能：容器物资倍率 Container
        if (ConfigSetting.LootMultiple.Container != 1)
        {
            var location =  configServices.GetLocationConfig();
            var multiplier = ConfigSetting.LootMultiple.Container;
            var staticsets = location.StaticLootMultiplier;
            foreach(var key in staticsets.Keys)
            {
                staticsets[key] *= multiplier;
            }
        }
        // 功能：地面物资倍率 Ground
        if (ConfigSetting.LootMultiple.Ground != 1)
        {
            var location =  configServices.GetLocationConfig();
            var multiplier = ConfigSetting.LootMultiple.Ground;
            var loosesets = location.LooseLootMultiplier;
            foreach(var key in loosesets.Keys)
            {
                loosesets[key] *= multiplier;
            }
        }
        //功能：容器随机生成 RandomContainer
        if (ConfigSetting.RandomContainer)
        {
            var location =  configServices.GetLocationConfig();
            location.ContainerRandomisationSettings.Enabled = false; // 默认为开启随机， 所以若为true，则表示关闭随机
            foreach (var map in location.ContainerRandomisationSettings.Maps.Keys)
            {
                location.ContainerRandomisationSettings.Maps[map] = false;
            }
        }

        // loot.json
        
        // lostondeath.json
        // 功能： 死亡不掉落 NoLostonDeath
        if (ConfigSetting.NoLostonDeath)
        {
            var lostOnDeath = configServices.GetLostOnDeathConfig();
            lostOnDeath.Equipment.Headwear = false;
            lostOnDeath.Equipment.Earpiece = false;
            lostOnDeath.Equipment.FaceCover = false;
            lostOnDeath.Equipment.ArmorVest = false;
            lostOnDeath.Equipment.Eyewear = false;
            lostOnDeath.Equipment.TacticalVest = false;
            lostOnDeath.Equipment.PocketItems = false;
            lostOnDeath.Equipment.Backpack = false;
            lostOnDeath.Equipment.Holster = false;
            lostOnDeath.Equipment.FirstPrimaryWeapon = false;
            lostOnDeath.Equipment.SecondPrimaryWeapon = false;
            lostOnDeath.QuestItems = false;
        }
        
        // match.json
        
        // playerscav.json
        // 功能： Scav装备优化 ScavEquipmentOptimize
        if (ConfigSetting.ScavEquipmentOptimize)
        {
            var playerScav =  configServices.GetPlayerScavConfig();
            foreach (var level in playerScav.KarmaLevel.Keys)
            {
                int addValue = 0;
                if (int.TryParse(level, out int x))
                {
                    addValue = x;
                }
                foreach (var equipment in playerScav.KarmaLevel[level].Modifiers.Equipment.Keys)
                {
                    playerScav.KarmaLevel[level].Modifiers.Equipment[equipment] += (addValue + 8) * 3;
                }
                foreach (var mod in playerScav.KarmaLevel[level].Modifiers.Mod.Keys)
                {
                    playerScav.KarmaLevel[level].Modifiers.Mod[mod] += (addValue + 8) * 3;
                }
            }
        }
        
        // pmc.json
        // 功能：AI名字池 BotNameAdd
        if (ConfigSetting.BotSystem.BotNameAdd)
        {
            var pmcJson = configServices.GetPmcConfig();
            List<string> botNameList = mGUtils.GetJsonDataFromFile<List<string>>(BotSystemPathsType.PmcNamePath);
            foreach (var botValue in pmcJson.PmcNames.Values)
            {
                botValue.FirstNames.AddRange(botNameList);
            }
        }
        // pmcchatresponse.json
        // quest.json

        // ragfair.json
        // 功能：跳蚤出售100% Sell100
        if (ConfigSetting.Sell100)
        {
            var ragfair = configServices.GetRagfairConfig();
            var RagfairSellChance = ragfair.Sell.Chance;
            RagfairSellChance.Base = 100;
            RagfairSellChance.SellMultiplier = 2;
            RagfairSellChance.MaxSellChancePercent = 100;
            RagfairSellChance.MinSellChancePercent = 100;
        }
        // 功能：跳蚤极速出售 SellFast
        if (ConfigSetting.SellFast)
        {
            var ragfair = configServices.GetRagfairConfig();
            ragfair.Sell.Time = new MinMax<double>
            {
                Max = 0.01,
                Min = 0
            };
        }
        // 功能：购买物品带钩 BuyFoundInRaid
        if (ConfigSetting.BuyFoundInRaid)
        {
            var ragfair = configServices.GetRagfairConfig();
            ragfair.Dynamic.PurchasesAreFoundInRaid = ConfigSetting.BuyFoundInRaid;
        }
        // 功能：跳蚤购买优化 SellOptimize
        if (ConfigSetting.SellOptimize)
        {
            var ragfair = configServices.GetRagfairConfig();
            var RagfairDynamic = ragfair.Dynamic;
            // 跳蚤不可堆叠物品出售数量
            RagfairDynamic.NonStackableCount = new MinMax<int>
            {
                Max = 5000,
                Min = 100
            };
            // 跳蚤可堆叠物品出售数量
            RagfairDynamic.StackablePercent = new MinMax<double>
            {
                Max = 50000,
                Min = 500
            };
            // // 跳蚤显示为单个物品的
            RagfairDynamic.ShowAsSingleStack = new HashSet<MongoId> { };
            // 护甲没有插板概率
            RagfairDynamic.Armor.RemoveRemovablePlateChance = 0;
        }
        // 功能：跳蚤物品全新 SellNew
        if (ConfigSetting.SellNew)
        {
            var ragfair = configServices.GetRagfairConfig();
            var RagfairDynamicCondition = ragfair.Dynamic.Condition;
            foreach (var key in RagfairDynamicCondition.Keys)
            {
                RagfairDynamicCondition[key].ConditionChance = 0;
            }
        }
        // 功能：禁用跳蚤黑名单 NoBlackList
        if (ConfigSetting.NoBlackList)
        {
            var ragfair = configServices.GetRagfairConfig();
            ragfair.Dynamic.Blacklist.EnableBsgList = false;
            ragfair.Dynamic.Blacklist.EnableQuestList = false;
            ragfair.Dynamic.Blacklist.DamagedAmmoPacks = false;
            ragfair.Dynamic.Blacklist.Custom.Clear();
            ragfair.Dynamic.Blacklist.EnableCustomItemCategoryList = false;
        }

        // repair.json
        // 功能：护甲附魔
        if (ConfigSetting.Buffs.BuffsArmor)
        {
            var repair = configServices.GetRepairConfig();
            var RepairKit = repair.RepairKit;
            var RarityWeight = new Dictionary<string, double>
            {
                { "Common", 0},
                { "Rare", 100}
            };
            RepairKit.Armor.RarityWeight = RarityWeight;
            RepairKit.Vest.RarityWeight = RarityWeight;
            RepairKit.Headwear.RarityWeight = RarityWeight;
            repair.ArmorKitSkillPointGainPerRepairPointMultiplier *= 100;
        }
        // 功能：武器附魔
        if (ConfigSetting.Buffs.BuffsWeapon)
        {
            var repair = configServices.GetRepairConfig();
            var RepairKit = repair.RepairKit;
            var RarityWeight = new Dictionary<string, double>
            {
                { "Common", 0},
                { "Rare", 100}
            };
            RepairKit.Weapon.RarityWeight = RarityWeight;
            //Repair.WeaponSkillRepairGain *= 100;
        }
        // 功能：附魔
        if (ConfigSetting.Buffs.BuffsWeapon || ConfigSetting.Buffs.BuffsArmor)
        {
            var repair = configServices.GetRepairConfig();
            repair.RepairKitIntellectGainMultiplier.Weapon = 100;
            repair.RepairKitIntellectGainMultiplier.Armor = 100;
            repair.WeaponTreatment.CritSuccessChance= 1;
            repair.WeaponTreatment.CritFailureChance= 0;
            repair.WeaponTreatment.PointGainMultiplier= 100;
        }

        // scavcase.json
        // seasonalevents.json

        // trader.json
        // 功能：商人供货时间 UpdateTime
        if (ConfigSetting.UpdateTime.enable)
        {
            var trader =  configServices.GetTraderConfig();
            var updateTime = ConfigSetting.UpdateTime.value;
            trader.UpdateTimeDefault = updateTime;
            configsServer.SetTradersUpdateTime(updateTime);
        }
        // 功能：购买物品带钩 BuyFoundInRaid
        if (ConfigSetting.BuyFoundInRaid)
        {
            var trader =  configServices.GetTraderConfig();
            trader.PurchasesAreFoundInRaid = ConfigSetting.BuyFoundInRaid;
        }

        // weather.json
        // 功能：天气修改
        if (ConfigSetting.WeatherSettings.mode != "default")
        {
            WeatherConfig weatherJson = configServices.GetWeatherConfig();
            configsServer.ApplyWeatherPresetWeights(weatherJson, ConfigSetting.WeatherSettings);
            foreach (string weather in weatherJson.Weather.PresetWeights.Keys)
            {
                configsServer.SetWeatherConfig(ConfigSetting.WeatherSettings, weather);
            }
        }
    }
    private void MGmodGlobals(MGModConfig_Globals GlobalsSetting)
    {
        var Globals = globalsServer.GetGlobals();
        // 功能：撤离时间无限制 EscapeNoTimeLimit
        if (GlobalsSetting.EscapeNoTimeLimit)
        {
            Globals.Configuration.Exp.MatchEnd.SurvivedExpRequirement = 0;
            Globals.Configuration.Exp.MatchEnd.SurvivedSecondsRequirement = 0;
        }
        // 功能：跳蚤开放等级 FleaMarketOpenLevel
        if (GlobalsSetting.FleaMarketOpenLevel)
        {
            Globals.Configuration.RagFair.MinUserLevel = 1;
            Globals.Configuration.RagFair.RagfairMinUserLevelByCategory  = false;
        }
        // 功能：去除战局携带限制 TakeLimit
        if (GlobalsSetting.TakeLimit)
        {
            Globals.Configuration.RestrictionsInRaid = [];
        }
        // 功能：Scav无冷却 ScavOptimize
        if(GlobalsSetting.ScavOptimize)
        {
            //SCAV冷却时间
            Globals.Configuration.SavagePlayCooldown = 0;
            //SCAV剩余冷却时间
            Globals.Configuration.SavagePlayCooldownNdaFree = 0;
            //减少SCAV冷却时间
            Globals.Configuration.SavagePlayCooldownDevelop = 0;
        }
        // 功能：极低税率 LowTaxRate
        if (GlobalsSetting.LowTaxRate)
        {
            Globals.Configuration.RagFair.CommunityTax = (float)0.01;
            Globals.Configuration.RagFair.CommunityItemTax = (float)0.01;
            Globals.Configuration.RagFair.CommunityRequirementTax = (float)0.01;
        }
        // 功能：跳蚤交易单倍率 SellNumber
        if (GlobalsSetting.SellNumber != 1)
        {
            foreach(var item in Globals.Configuration.RagFair.MaxActiveOfferCount)
            {
                item.Count *= GlobalsSetting.SellNumber;
                item.CountForSpecialEditions *= GlobalsSetting.SellNumber;
            }
        }
        // 功能：装卸速度 LoadSpeed
        if (GlobalsSetting.LoadSpeed.mode != "default")
        {
            // 压弹速度
            Globals.Configuration.BaseLoadTime = GlobalsSetting.LoadSpeed.BaseLoadTime;
            // 卸弹速度
            Globals.Configuration.BaseUnloadTime = GlobalsSetting.LoadSpeed.BaseUnloadTime;
        }
        // 功能：超人模式 SuperHero
        if (GlobalsSetting.SuperHero)
        {
            var Stamina = Globals.Configuration.Stamina;
            Stamina.BaseRestorationRate = 50;
            Stamina.Capacity = 2800;
            Stamina.HandsCapacity = 2000;
            Stamina.OxygenCapacity = 2000;
            Stamina.OxygenRestoration = 200;
            Globals.Configuration.BaseLoadTime = 0.01;
            Globals.Configuration.BaseUnloadTime = 0.01;
        }
        // 全局物资倍率 Global
        if (GlobalsSetting.LootMultiplier.Global != 1)
        {
            Globals.Configuration.GlobalLootChanceModifier = GlobalsSetting.LootMultiplier.Global;
            Globals.Configuration.GlobalLootChanceModifierPvE = GlobalsSetting.LootMultiplier.Global;
        }
        // 功能：护甲维修无损耗 ArmorRepairPerfect
        if (GlobalsSetting.ArmorRepairPerfect)
        {
            foreach(var key in Globals.Configuration.ArmorMaterials.Keys)
            {
                Globals.Configuration.ArmorMaterials[key].MinRepairDegradation = 0;
                Globals.Configuration.ArmorMaterials[key].MaxRepairDegradation = 0;
                Globals.Configuration.ArmorMaterials[key].MinRepairKitDegradation = 0;
                Globals.Configuration.ArmorMaterials[key].MaxRepairKitDegradation = 0;
            }
        }
        // 功能：附魔
        //100%护甲附魔
        if (GlobalsSetting.Buffs.BuffsArmor)
        {
            var skillsettings = Globals.Configuration.SkillsSettings;
            double chance = 100;

            skillsettings.HeavyVests.BuffSettings.CommonBuffChanceLevelBonus = chance / 100;
            skillsettings.HeavyVests.BuffSettings.CommonBuffMinChanceValue = chance / 100;
            skillsettings.HeavyVests.BuffSettings.RareBuffChanceCoff = chance / 100;
            skillsettings.HeavyVests.BuffSettings.CurrentDurabilityLossToRemoveBuff = 1;
            skillsettings.HeavyVests.BuffSettings.MaxDurabilityLossToRemoveBuff = 1;
            skillsettings.HeavyVests.BuffSettings.ReceivedDurabilityMaxPercent = chance;

            skillsettings.LightVests.BuffSettings.CommonBuffChanceLevelBonus = chance / 100;
            skillsettings.LightVests.BuffSettings.CommonBuffMinChanceValue = chance / 100;
            skillsettings.LightVests.BuffSettings.RareBuffChanceCoff = chance / 100;
            skillsettings.LightVests.BuffSettings.CurrentDurabilityLossToRemoveBuff = 1;
            skillsettings.LightVests.BuffSettings.MaxDurabilityLossToRemoveBuff = 1;
            skillsettings.LightVests.BuffSettings.ReceivedDurabilityMaxPercent = chance;

            skillsettings.Melee.BuffSettings.CommonBuffChanceLevelBonus = chance / 100;
            skillsettings.Melee.BuffSettings.CommonBuffMinChanceValue = chance / 100;
            skillsettings.Melee.BuffSettings.RareBuffChanceCoff = chance / 100;
            skillsettings.Melee.BuffSettings.CurrentDurabilityLossToRemoveBuff = 1;
            skillsettings.Melee.BuffSettings.MaxDurabilityLossToRemoveBuff = 1;
            skillsettings.Melee.BuffSettings.ReceivedDurabilityMaxPercent = chance;

            Globals.Configuration.RepairSettings.MinimumLevelToApplyBuff = 0;
        }
        //100%枪械附魔
        if (GlobalsSetting.Buffs.BuffsWeapon)
        {
            var skillsettings = Globals.Configuration.SkillsSettings;
            double chance = 100;

            skillsettings.WeaponTreatment.BuffSettings.CommonBuffMinChanceValue = chance / 100;
            skillsettings.WeaponTreatment.BuffSettings.CommonBuffChanceLevelBonus = chance / 100;
            skillsettings.WeaponTreatment.BuffSettings.CurrentDurabilityLossToRemoveBuff = 1;
            skillsettings.WeaponTreatment.BuffSettings.MaxDurabilityLossToRemoveBuff = 1;
            skillsettings.WeaponTreatment.BuffSettings.RareBuffChanceCoff = chance / 100;
            skillsettings.WeaponTreatment.BuffSettings.ReceivedDurabilityMaxPercent = chance;
            skillsettings.WeaponTreatment.SkillPointsPerRepair = 5000;
            
            Globals.Configuration.RepairSettings.MinimumLevelToApplyBuff = 0;
        }
        // 功能：练技能速度 ExpOptimize
        if (GlobalsSetting.ExpOptimize)
        {
            Globals.Configuration.SkillEnduranceWeightThreshold = 0.65;   // 耐力技能增长条件：0.1*最大负重时
            Globals.Configuration.SkillFatiguePerPoint = 1;    // 疲劳因子  >=1 则没有疲劳
            Globals.Configuration.SkillFatigueReset = 0;   // 疲劳结束冷却时间 (s)
            Globals.Configuration.SkillFreshEffectiveness = 1.5;   // 疲劳冷却后 技能升级加速300%
            Globals.Configuration.SkillMinEffectiveness = 0.1;   //最低获得技能点数
            Globals.Configuration.SkillPointsBeforeFatigue = 5; //技能疲劳前可以升多少级
            Globals.Configuration.SkillsSettings.SkillProgressRate = 2; //全局技能速率
            Globals.Configuration.SkillsSettings.WeaponSkillProgressRate = 5; //全局武器技能速率
            Globals.Configuration.SkillsSettings.WeaponSkillRecoilBonusPerLevel = 0.1; //每级的全局武器技能速率加成
        }
    }
    private void MGmodHideout(MGModConfig_Hideout HideoutSetting)
    {
        // 功能：藏身处升级时间 BuildTime
        if (HideoutSetting.BuildTime.enable)
        {
            hideoutServer.SetConstructionTime(HideoutSetting.BuildTime.value);
        }
        // 功能：藏身处生产时间 ProductTime
        if (HideoutSetting.ProductTime.enable)
        {
            hideoutServer.SetProductionTime(HideoutSetting.ProductTime.value);
        }
        // 功能：Scav宝箱
        if (HideoutSetting.ScavCaseTime.enable)
        {
            hideoutServer.SetScavecaseTime(HideoutSetting.ScavCaseTime.value);
        }
        // 功能：藏身处升级无限制 UpgradeNoLimit
        if (HideoutSetting.UpgradeNoLimit)
        {
            hideoutServer.SetUpgradeNoLimit();
        }
        // 功能：藏身处区域加成等级 BonusesLevel
        if (HideoutSetting.BonusesLevel.enable)
        {
            hideoutServer.SetBonusesLevel(HideoutSetting.BonusesLevel.value);
        }
        // 功能：藏身处区域无需供电 NoNeedsFuel
        if (HideoutSetting.NoNeedsFuel)
        {
            hideoutServer.SetNoNeedsFuel();
        }
        // 功能：健身房锻炼百分百成功 Sucess100
        if (HideoutSetting.Qte.Sucess100)
        {
            hideoutServer.SetQteSucess100();
        }
        // 功能：健身房锻炼无惩罚 NoPunish
        if (HideoutSetting.Qte.NoPunish)
        {
            hideoutServer.SetQteNoPunish();
        }
        // 功能：健身房锻炼奖励倍率 RewardMultiple
        if (HideoutSetting.Qte.RewardMultiple.enable)
        {
            hideoutServer.SetQteRewardMultiple(HideoutSetting.Qte.RewardMultiple.value);
        }
    }
    private void MGmodLocations(MGModConfig_Locations LocationsSetting)
    {
        var Locations_ = locationsServer.GetLocations();
        Dictionary<string,MapBotDifficulty> easyMapJson = mGUtils.GetJsonDataFromFile<Dictionary<string,MapBotDifficulty>>(BotSystemPathsType.EasyMapPath);
        Dictionary<string,MapBotDifficulty> hardMapJson = mGUtils.GetJsonDataFromFile<Dictionary<string,MapBotDifficulty>>(BotSystemPathsType.HardMapPath);
        Dictionary<string, List<string>> mapZoneFull =
            mGUtils.GetJsonDataFromFile<Dictionary<string, List<string>>>(Paths.MapZoneFullJson);
        PmcTacticalSquadType pmcTacticalSquad =
            mGUtils.GetJsonDataFromFile<PmcTacticalSquadType>(BotSystemPathsType.PmcTacticalSquadPath);
        string[] Exclude = [ "Develop", "Hideout", "PrivateArea", "Suburbs", "Terminal", "Town"];
        List<string> hardLevelMapList = [
            "Laboratory", 
            "LaboratoryDark", 
            "LaboratoryEvent", 
            "Labyrinth", 
            "SandboxHigh", 
            "TarkovStreets",
            "Icebreaker",
            "TerminalUi"
        ];
        List<string> smallMapList = [
            "Bigmap", 
            "Factory4Day", 
            "Factory4Night", 
            "FactoryEvent",
            "Laboratory", 
            "LaboratoryDark", 
            "LaboratoryEvent", 
            "Sandbox", 
            "SandboxHigh",
            "SandboxStart",
            "Icebreaker",
            "TerminalUi",
            "Labyrinth"
        ]; 
        List<string> bossNames = [
            "bossBully",
            "bossGluhar",
            "bossKilla",
            "bossKojaniy",
            "bossSanitar",
            "bossTagilla",
            "bossKnight",
            "bossZryachiy",
            "bossBoar",
            "bossBoarSniper",
            "bossKolontay",
            "bossPartisan",
            "followerBigPipe",
            "followerBirdEye",
            "bossTagillaAgro",
            "bossKillaAgro",
            "tagillaHelperAgro",
            "bossWedge",
            "bossBullyBlackDiv",
            "bossWedgeLab",
            "bossScourgeEventLab",
            "infectedTagilla"
        ];
        
        foreach (var mapName  in Locations_.Keys)
        {
            if (Exclude.Contains(mapName)) continue;
            var locationBase = Locations_[mapName].Base;
            // 功能：战局时长(分钟) RaidTime
            if (LocationsSetting.RaidTime.enable)
            {
                locationBase.EscapeTimeLimit = LocationsSetting.RaidTime.value;
                locationBase.EscapeTimeLimitCoop = (int)LocationsSetting.RaidTime.value;
                locationBase.EscapeTimeLimitPVE = (int)LocationsSetting.RaidTime.value;
            }
            // 功能：BOSS刷新率 BOSSSpwanChance
            if (LocationsSetting.BOSSSpwanChance.enable && locationBase.BossLocationSpawn.Count > 0)
            {
                foreach(var Bzone in locationBase.BossLocationSpawn)
                {
                    if (!bossNames.Contains(Bzone.BossName)) continue;
                    Bzone.BossChance = LocationsSetting.BOSSSpwanChance.value;
                }
            }
            // 功能：100%可拉闸  功能：100%可撤离
            if ((LocationsSetting.Pass100 || LocationsSetting.Escape100) && locationBase.Exits.Any())
            {
                foreach(var exit in locationBase.Exits)
                {
                    if (exit.PassageRequirement == RequirementState.WorldEvent && LocationsSetting.Pass100)
                    {
                        exit.Chance = 100;
                        exit.ChancePVE = 100;
                    }
                    else if (LocationsSetting.Escape100)
                    {
                        exit.Chance = 100;
                        exit.ChancePVE = 100;
                    }

                }
            }
            // 功能：AI刷新数量 AISpawnNumber
            if (LocationsSetting.AISpawnNumber != 0)
            {
                locationBase.BotMax = Math.Max(0,locationBase.BotMax + LocationsSetting.AISpawnNumber);
                locationBase.BotMaxPvE = Math.Max(0,locationBase.BotMaxPvE + LocationsSetting.AISpawnNumber);
            }
            // 功能：USEC比例 USECRate
            if (LocationsSetting.USECRate.enable)
            {
                foreach (var Bzone in locationBase.BossLocationSpawn)
                {
                    if (Bzone.BossName != "pmcBEAR" && Bzone.BossName != "pmcUSEC") continue;
                    string bossName = mGUtils.GetInt(0, 99) < LocationsSetting.USECRate.value ? "pmcUSEC" : "pmcBEAR";
                    Bzone.BossName = bossName;
                    Bzone.BossEscortType = bossName;
                }
            }
            // 功能：地图是否回保 MapInsurance
            if (LocationsSetting.MapInsurance.ContainsKey(mapName))
            {
                locationBase.Insurance = LocationsSetting.MapInsurance[mapName];
                locationBase.IsSecret = !LocationsSetting.MapInsurance[mapName];
            }
            // 功能：地图AI难度分布 MapBotDifficulty : easy, normal, hard, impossible
            if (LocationsSetting.BotSystem.MapBotDifficulty != "default")
            {
                  string difficulty = LocationsSetting.BotSystem.MapBotDifficulty;
                  foreach(var Bzone in locationBase.BossLocationSpawn)
                  {
                      Bzone.BossDifficulty = difficulty;
                      Bzone.BossEscortDifficulty = difficulty;
                  }
                  MapBotDifficulty mapBotDifficulty = easyMapJson[difficulty];
                  if (hardLevelMapList.Contains(mapName))
                  {
                      mapBotDifficulty = hardMapJson[difficulty];
                  }
                  locationBase.BotEasy = mapBotDifficulty.BotEasy;
                  locationBase.BotNormal = mapBotDifficulty.BotNormal;
                  locationBase.BotHard = mapBotDifficulty.BotHard;
                  locationBase.BotImpossible = mapBotDifficulty.BotImpossible;
            }
            // 功能：PMC战术小队 PmcTacticalSquad
            if (LocationsSetting.BotSystem.PmcTacticalSquad)
            {
                List<string> zoneList = new List<string>();
                foreach (var zones in mapZoneFull[mapName])
                {
                    if(zones.Contains("Snipe")) continue;
                    zoneList.Add(zones);
                }

                BossLocationSpawn usecSpawn = mGUtils.Deserialize<BossLocationSpawn>(mGUtils.Serialize(pmcTacticalSquad.USEC));
                BossLocationSpawn bearSpawn = mGUtils.Deserialize<BossLocationSpawn>(mGUtils.Serialize(pmcTacticalSquad.BEAR));
                string zoneString = string.Join(",", zoneList);
                usecSpawn.BossZone = zoneString;
                bearSpawn.BossZone = zoneString;
                locationBase.BossLocationSpawn.Add(usecSpawn);
                locationBase.BossLocationSpawn.Add(bearSpawn);
            }
            // 功能：地图刷新参数优化 MapRefershConfig
            if (LocationsSetting.BotSystem.MapRefershConfig)
            {
                bool flag = false;
                if (smallMapList.Contains(mapName)) flag = true;
                // locationBase.SavSummonSeconds;
                // locationBase.MatchingMinSeconds;
                // locationBase.UsersSpawnSecondsN;
                // locationBase.UsersSpawnSecondsN2;
                locationBase.MaxBotPerZone = flag?3:7;
                locationBase.MaxDistToFreePoint = flag?400:800;
                locationBase.MinDistToFreePoint = flag?30:60;
                locationBase.BotSpawnTimeOffMax = flag?30:40;
                locationBase.BotSpawnTimeOffMin = flag?20:30;
                locationBase.BotSpawnTimeOnMax = flag?10:50;
                locationBase.BotSpawnTimeOnMin = 0;
                // locationBase.BotMaxTimePlayer;
                // locationBase.BotMaxPlayer;
                locationBase.BotStart = 0;
                locationBase.BotStop = 60*(int)locationBase.EscapeTimeLimit;
            }
        }
    }
    private void MGmodTemplates(MGModConfig_Templates TemplatesSetting)
    {
        MGmodServers(TemplatesSetting);
        MGmodItems(TemplatesSetting);
        MGmodQuests(TemplatesSetting);
    }
    private void MGmodItems(MGModConfig_Templates TemplatesSetting)
    {
        string[] AmmoBlacklist =
        [
            "5656eb674bdc2d35148b457c",
            "5ede474b0c226a66f5402622",
            "5ede475b549eed7c6d5c18fb",
            "5ede4739e0350d05467f73e8",
            "5ede47405b097655935d7d16",
            "5ede475339ee016e8c534742",
            "5f0c892565703e5c461894e9",
            "62389aaba63f32501b1b444f",
            "62389ba9a63f32501b1b4451",
            "62389bc9423ed1685422dc57",
            "62389be94d5d474bf712e709",
            "635267f063651329f75a4ee8"
        ];
        var ContainerExpand = TemplatesSetting.ContainerExpand;
        string[] MedcParent =
        [
            "5448f39d4bdc2d0a728b4568", "5448f3a14bdc2d27728b4569", "5448f3a64bdc2d60728b456a",
            "5448f3ac4bdc2dce718b4569"
        ];
        string[] WeaponFilter = ["FirstPrimaryWeapon", "SecondPrimaryWeapon", "Holster"];
        HashSet<MongoId> ArmorVestList = new HashSet<MongoId> {
                "5448e54d4bdc2dcc718b4568", //护甲
                "6ae864717886424b15086333", //胸挂
                "6ae864769f8be12373086334", //胸挂甲
        };
        HashSet<MongoId> CartridgeList = new HashSet<MongoId>
        {
            "5448bc234bdc2d3c308b4569",
            "610720f290b75a49ff2e5e25",
            "627a137bf21bc425b06ab944"
        };
        var ItemDB = templatesServer.GetItems();
        
        foreach (var Item in ItemDB)
        {
            string ItemId = Item.Value.Id;
            string ItemParent = Item.Value.Parent;
            var ItemProps = Item.Value.Properties;
            if (ItemParent == "") continue;
            if (ItemProps == null) continue;
            // 物品全检视 Examined
            if (TemplatesSetting.Examined)
            {
                ItemProps.ExaminedByDefault = true;
            }

            // 武器栏可放全部武器 WeaponFilter
            if (ItemId == "55d7217a4bdc2d86028b456d" && TemplatesSetting.WeaponFilter)
            {
                foreach (var item in ItemProps.Slots)
                {
                    if (WeaponFilter.Contains(item.Name))
                    {
                        item.Properties.Filters.ElementAtOrDefault(0).Filter = ["5422acb9af1c889c16000029"];
                    }
                    else if (item.Name == "Scabbard")
                    {
                        item.Properties.Filters.ElementAtOrDefault(0).Filter =
                            ["5422acb9af1c889c16000029", "5447e1d04bdc2dff2f8b4567"];
                    }
                }
            }

            // 子弹
            if (ItemParent == "5485a8684bdc2da71d8b4567" || ItemParent == "677ae5df4be46b83620bf055")
            {
                // 功能：子弹堆叠 AmmoStack
                if (TemplatesSetting.AmmoStack != 1)
                {
                    // 功能：子弹堆叠 AmmoStack
                    ItemProps.StackMaxSize *= TemplatesSetting.AmmoStack;
                    ItemProps.Weight = 0;
                    int StackMaxRandom = ItemProps.StackMaxSize;
                    if (TemplatesSetting.AmmoStack > 5)
                    {
                        StackMaxRandom = 300;
                    }

                    if (TemplatesSetting.AmmoStack > 10)
                    {
                        StackMaxRandom = 600;
                    }

                    if (AmmoBlacklist.Contains(ItemId))
                    {
                        ItemProps.StackMinRandom = 1;
                        ItemProps.StackMaxRandom = 20;
                    }
                    else
                    {
                        ItemProps.StackMinRandom = 30;
                        ItemProps.StackMaxRandom = StackMaxRandom;
                    }
                }

                // 功能：子弹数据 AmmoInfo
                if (TemplatesSetting.AmmoInfo)
                {
                    string retStr_ammo = "<color=#00cccc><b>肉伤：" + ItemProps.Damage + "     甲伤：" +
                                         ItemProps.ArmorDamage + "     穿甲：" + ItemProps.PenetrationPower + "     穿透率：" +
                                         ItemProps.PenetrationChanceObstacle + "     跳弹率：" + ItemProps.RicochetChance +
                                         "     碎弹率：" + ItemProps.FragmentationChance + "</b></color>\r\n";
                    localesServer.PrependInfo(ItemId + " Description", retStr_ammo);
                }
            }

            // 容器扩容 ContainerExpand
            if (ContainerExpand.ContainsKey(ItemId))
            {
                // 容器扩容
                if (ContainerExpand[ItemId].enable)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.CellsH = ContainerExpand[ItemId].cellsH;
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.CellsV = ContainerExpand[ItemId].cellsV;
                }

                // 容器兼容
                if (ContainerExpand[ItemId].Filter)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.Filters =
                    [
                        new GridFilter
                        {
                            Filter = ["54009119af1c881c07000029"],
                            ExcludedFilter = []
                        }
                    ];
                }

                // 无负重
                if (ContainerExpand[ItemId].Weight)
                {
                    ItemProps.Weight = 0;
                }
            }

            // 保险箱 Safes
            if (ItemParent == "5448bf274bdc2dfc2f8b456a")
            {
                // 容量格子调整为：宽6高8
                if (TemplatesSetting.Safes.SizeExpand)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.CellsH = 6;
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.CellsV = 8;
                }

                // 去除安全箱物品存放限制
                if (TemplatesSetting.Safes.Filter)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.Filters =
                    [
                        new GridFilter
                        {
                            Filter = ["54009119af1c881c07000029"],
                            ExcludedFilter = []
                        },
                        new GridFilter
                        {
                            Filter = ["54009119af1c881c07000029"],
                            ExcludedFilter = []
                        }
                    ];
                }

                // 安全箱重量(可以实现负重)
                if (TemplatesSetting.Safes.NoWeight)
                {
                    ItemProps.Weight = -20;
                }
            }

            // 钱堆叠 MoneyStack
            if (ItemParent == "543be5dd4bdc2deb348b4569" && TemplatesSetting.MoneyStack != 1)
            {
                // 每个堆叠最大数量
                ItemProps.StackMaxSize *= TemplatesSetting.MoneyStack;
                ItemProps.Weight = 0;
                // 每个堆叠的最小和最大随机数量(影响战局内刷到的数量)
                if (ItemId == "5449016a4bdc2d6f028b456f")
                {
                    ItemProps.StackMinRandom = 1000;
                    ItemProps.StackMaxRandom = 10000;
                }

                if (ItemId == "569668774bdc2da2298b4568")
                {
                    ItemProps.StackMinRandom = 100;
                    ItemProps.StackMaxRandom = 500;
                }

                if (ItemId == "5696686a4bdc2da3298b456a")
                {
                    ItemProps.StackMinRandom = 100;
                    ItemProps.StackMaxRandom = 500;
                }
            }

            // 背包、盲盒 Backpack
            if (ItemParent == "5448e53e4bdc2d60728b4567")
            {
                // 去除物品限制
                if (TemplatesSetting.Backpack.Filter)
                {
                    ItemProps.Grids.ElementAtOrDefault(0).Properties.Filters =
                    [
                        new GridFilter
                        {
                            Filter = ["54009119af1c881c07000029"],
                            ExcludedFilter = []
                        }
                    ];
                }

                // 背包折叠
                if (TemplatesSetting.Backpack.SmallSize)
                {
                    ItemProps.Width = ItemProps.Width / 2;
                    ItemProps.Height = ItemProps.Height / 2;
                }

                if (TemplatesSetting.Backpack.NoBuff)
                {
                    // 速度惩罚
                    ItemProps.SpeedPenaltyPercent = 0;
                    // 转向惩罚
                    ItemProps.MousePenalty = 0;
                    // 武器人机工效惩罚
                    ItemProps.WeaponErgonomicPenalty = 0;
                }

                // 无负重
                if (TemplatesSetting.Backpack.NoWeight)
                {
                    ItemProps.Weight = 0;
                }
            }

            // 弹挂修改 护甲修改 Armor
            if (ArmorVestList.Contains(ItemParent))
            {
                if (TemplatesSetting.Armor.Filter)
                {
                    // 去除护甲穿戴冲突
                    ItemProps.BlocksArmorVest = false;
                }

                if (TemplatesSetting.Armor.NoBuff)
                {
                    // 速度惩罚
                    ItemProps.SpeedPenaltyPercent = 0;
                    // 转向惩罚
                    ItemProps.MousePenalty = 0;
                    // 武器人机工效惩罚
                    ItemProps.WeaponErgonomicPenalty = 0;
                }

                // 重量
                if (TemplatesSetting.Armor.NoWeight)
                {
                    ItemProps.Weight = 0;
                }
            }

            // 防护装备耐久
            if (ItemParent == "6ae86bbbcaa9da06590fca6d"
                || ItemParent == "65649eb40bf0ed77b8044453")
            {
                if (TemplatesSetting.EquipmentPlate.Durability != 1)
                {
                    ItemProps.Durability = ItemProps.Durability * TemplatesSetting.EquipmentPlate.Durability;
                    ItemProps.MaxDurability = ItemProps.MaxDurability * TemplatesSetting.EquipmentPlate.Durability;
                }

                if (TemplatesSetting.EquipmentPlate.NoBuff)
                {
                    // 速度惩罚
                    ItemProps.SpeedPenaltyPercent = 0;
                    // 转向惩罚
                    ItemProps.MousePenalty = 0;
                    // 武器人机工效惩罚
                    ItemProps.WeaponErgonomicPenalty = 0;
                }

                // 重量
                if (TemplatesSetting.EquipmentPlate.NoWeight)
                {
                    ItemProps.Weight = 0;
                }
            }

            // 头盔/面罩无视野遮蔽 FaceCover
            // 面罩组件可能挂在 Headwear（头盔）或 ArmoredEquipment/FaceCover（独立面罩）上，
            // 因此按组件本身判断，而不是只看某个父分类。
            if (TemplatesSetting.Helmet.FaceCover && ItemProps.FaceShieldComponent == true)
            {
                // ItemProps.FaceShieldComponent = false;
                ItemProps.FaceShieldMask = "NoMask";
            }

            // 头盔修改 Helmet
            if (ItemParent == "6ae86466726040b858086332")
            {
                if (TemplatesSetting.Helmet.Filter)
                {
                    // 去除耳机佩戴冲突
                    ItemProps.BlocksEarpiece = false;
                    // 去除眼睛佩戴冲突
                    ItemProps.BlocksEyewear = false;
                    // 去除面罩佩戴冲突
                    ItemProps.BlocksFaceCover = false;
                    // 去除所有冲突物品
                    ItemProps.ConflictingItems.Clear();
                }

                if (TemplatesSetting.Helmet.NoBuff)
                {
                    // 速度惩罚
                    ItemProps.SpeedPenaltyPercent = 0;
                    // 转向惩罚
                    ItemProps.MousePenalty = 0;
                    // 武器人机工效惩罚
                    ItemProps.WeaponErgonomicPenalty = 0;
                }

                if (TemplatesSetting.Helmet.NoWeight)
                {
                    // 重量
                    ItemProps.Weight = 0;
                }
            }

            // 钥匙和卡无限使用次数 KeysDurability
            if (ItemParent == "5c164d2286f774194c5e69fa"
                || ItemParent == "5c99f98d86f7745c314214b3")
            {
                if (TemplatesSetting.KeysDurability)
                {
                    ItemProps.MaximumNumberOfUsage = 0;
                }
            }

            // 医疗物品耐久调整 MedcDurability
            if (MedcParent.Contains(ItemParent)
                && TemplatesSetting.MedcDurability != 1)
            {
                if (ItemProps.MaxHpResource == 0)
                {
                    ItemProps.MaxHpResource = 1;
                }

                ItemProps.MaxHpResource *= TemplatesSetting.MedcDurability;
                ItemProps.HpResourceRate *= TemplatesSetting.MedcDurability;
            }

            // 武器无故障 WeaponNoLost
            if (templatesServer.FindItemParentsIdById(ItemId).Contains("5422acb9af1c889c16000029"))
            {
                if (ItemProps.BaseMalfunctionChance > 0 && TemplatesSetting.WeaponNoLost)
                {
                    ItemProps.BaseMalfunctionChance = 0;
                    //ItemProps.AllowFeed = false;
                    ItemProps.AllowJam = false;
                    ItemProps.AllowMisfire = true;
                    ItemProps.AllowOverheat = false;
                    ItemProps.AllowSlide = false;
                }

                // 武器维修无损耗 WeaponRepairPerfect
                if (TemplatesSetting.WeaponRepairPerfect)
                {
                    ItemProps.MaxRepairDegradation = 0; //商人
                    ItemProps.MaxRepairKitDegradation = 0; //维修包
                }
                /*
                // 武器不消耗耐久
                if (TemplatesSetting.DurabilityBurnModificator)
                {
                    ItemProps.DurabilityBurnModificator = 0;
                }
                */
            }

            //弹匣容量 MagazineCapacity
            if (CartridgeList.Contains(ItemParent) && ItemProps.Cartridges != null 
                              && TemplatesSetting.MagazineCapacity != 1)
            {
                foreach (var cartridge in ItemProps.Cartridges)
                {
                    cartridge.MaxCount *= TemplatesSetting.MagazineCapacity;
                }
            }

            // 优化 T7、夜视仪
            if (ItemParent == "5a2c3a9486f774688b05e574"
                && TemplatesSetting.T7ThermalImaging)
            {
                // var GPNVGJson = mGUtils.GetJsonDataFromFile<TemplateItem>(Paths.GPNVGJson);
                // ItemProps = mGUtils.AssignNonNullProps(GPNVGJson.Properties, ItemProps);
                ItemProps.Intensity = 2.0;
                ItemProps.Mask = "Anvis";
                ItemProps.MaskSize = 3;
                ItemProps.NoiseIntensity = 0;
                ItemProps.NoiseScale = 0;
                ItemProps.Color = new SPTarkov.Server.Core.Models.Eft.Common.Tables.Color()
                {
                    R = 0,
                    G = 200,
                    B = 200,
                    A = 255,
                };
                ItemProps.DiffuseIntensity = 0.1;
                ItemProps.HasHinge = true;
            }

            if (ItemParent == "5d21f59b6dbe99052b54ef83"
                && TemplatesSetting.T7ThermalImaging)
            {
                // var T7Json = mGUtils.GetJsonDataFromFile<TemplateItem>(Paths.T7Json);
                // ItemProps = mGUtils.AssignNonNullProps(T7Json.Properties, ItemProps);
                ItemProps.DepthFade = 0;
                ItemProps.RoughnessCoef = 0;
                ItemProps.SpecularCoef = 1.1;
                ItemProps.MainTexColorCoef = 0.25;
                ItemProps.MinimumTemperatureValue = 0.35;
                ItemProps.RampShift = 0;
                ItemProps.HeatMin = 0.55;
                ItemProps.ColdMax = 0.462;
                ItemProps.IsNoisy = false;
                ItemProps.NoiseIntensity = 0;
                ItemProps.IsFpsStuck = false;
                ItemProps.IsGlitch = false;
                ItemProps.IsMotionBlurred = false;
                ItemProps.Mask = "Thermal";
                ItemProps.MaskSize = 3;
                ItemProps.IsPixelated = false;
                ItemProps.PixelationBlockCount = 256;
            }
        }
    }
    private void MGmodQuests(MGModConfig_Templates TemplatesSetting)
    {
        // 功能：任务免费重置 ResetFree
        if (TemplatesSetting.ResetFree)
        {
            var RQT = templatesServer.GetTemplates().RepeatableQuests.Templates;
            if (RQT is not null)
            {
                foreach (var changeCost in RQT.Elimination?.ChangeCost ?? [])
                {
                    changeCost.Count = 0;
                }
                foreach (var changeCost in RQT.Completion?.ChangeCost ?? [])
                {
                    changeCost.Count = 0;
                }
                foreach (var changeCost in RQT.Exploration?.ChangeCost ?? [])
                {
                    changeCost.Count = 0;
                }
                foreach (var changeCost in RQT.Pickup?.ChangeCost ?? [])
                {
                    changeCost.Count = 0;
                }
            }

            var questConfig = configServices.GetQuestConfig();
            foreach (var repeatableQuest in questConfig.RepeatableQuests)
            {
                repeatableQuest.ChangeCostPercent = 0;
                repeatableQuest.StandingChangeCost = [0];
            }
        }

        var Quest = templatesServer.GetQuests();
        foreach (var quest in Quest)
        {
            var AForFinish = quest.Value.Conditions.AvailableForFinish;
            var AForStart = quest.Value.Conditions.AvailableForStart;
            var AForFail = quest.Value.Conditions.Fail;
            
            foreach (var Finish in AForFinish)
            {
                // 功能：任务要求数量 QuestValue (default[enable=false], 1[value=1], 0.5*[value=0.5], 2*[value=2])
                if (TemplatesSetting.QuestSystem.QuestValue.enable
                    && Finish is { Value: > 0, ConditionType: "FindItem" or "HandoverItem"
                        or "LeaveItemAtLocation" or "PlaceBeacon" or "SellItemToTrader"
                    })
                {
                    if (TemplatesSetting.QuestSystem.QuestValue.value is 1.0)
                    {
                        Finish.Value = 1;
                    }
                    else if (Finish.Value is > 0)
                    {
                        Finish.Value =
                            Math.Ceiling(Finish.Value.Value * TemplatesSetting.QuestSystem.QuestValue.value);
                    }
                }
                
                // 功能：上交物品无需带勾 QuestItemNoNeedFindInRaid (bool)
                if (TemplatesSetting.QuestSystem.QuestItemNoNeedFindInRaid)
                {
                    if (Finish.ConditionType is "FindItem" or "HandoverItem")
                    {
                        Finish.OnlyFoundInRaid = false;
                    }
                }

                if (Finish.ConditionType != "CounterCreator") continue;
                if (Finish.Counter?.Conditions is null || Finish.Counter.Conditions.All(s => s.ConditionType != "Kills")) 
                    continue;
                // 功能：击杀无视区域限制 QuestIgnoreKillZone (bool)
                if (TemplatesSetting.QuestSystem.QuestIgnoreKillZone)
                {
                    Finish.Counter?.Conditions.RemoveAll(s => s.ConditionType is "Location" or "InZone");
                }
                // 功能：击杀无视AI种类 QuestKillIgnoreAIType (bool)
                if (TemplatesSetting.QuestSystem.QuestKillIgnoreAIType)
                {
                    foreach (var kill in Finish.Counter?.Conditions.Where(s => s.ConditionType == "Kills"))
                    {
                        kill.Target = new ListOrT<string>(null, "Any");
                        kill.SavageRole = [];
                    }
                }
            }
            
            foreach (var Start in AForStart)
            {
                // 功能：任务间冷却时长 QuestCDTime (default, 0s, 30s ,5min, 10min, half)
                if (TemplatesSetting.QuestSystem.QuestCDTime.enable)
                {
                    if (Start.AvailableAfter is not > 0) continue;
                    
                    if (TemplatesSetting.QuestSystem.QuestCDTime.value is -2)
                    {
                        Start.AvailableAfter = (int)Math.Ceiling(Start.AvailableAfter.Value * 0.5);
                    }
                    else
                    {
                        Start.AvailableAfter = TemplatesSetting.QuestSystem.QuestCDTime.value;
                    }
                }
            }
            
        }

        // 功能：3X4任务标记 Quest3X4Marker
        if (TemplatesSetting.QuestSystem.Quest3X4Marker)
        {
            var quest3X4Ids = Quest3X4PrerequisiteCalculator.Calculate(
                templatesServer.GetTemplates());

            // 可选：动态结果为空时回退静态表，避免异常数据导致一个标记都没有
            if (quest3X4Ids.Count == 0)
            {
                var legacy = mGUtils.GetJsonDataFromFile<Dictionary<MongoId, string>>(
                    Paths.Quest3X4Json);

                if (legacy != null)
                {
                    quest3X4Ids.UnionWith(legacy.Keys);
                }
            }

            var globalLocale = localesServer.GetLocalesGlobal();

            foreach (var lang in globalLocale.Keys)
            {
                if (globalLocale.TryGetValue(lang, out var lazyLoad))
                {
                    lazyLoad.AddTransformer(localeData =>
                    {
                        foreach (var questId in quest3X4Ids)
                        {
                            if (!localeData.TryGetValue($"{questId} name", out var questName)
                                || string.IsNullOrEmpty(questName))
                            {
                                continue;
                            }

                            localeData[$"{questId} name"] =
                                $"{questName}<color=#ff0000><b>【Road of 3X4】</b></color>";
                        }

                        return localeData;
                    });
                }
            }
        }
    }
    private void MGmodServers(MGModConfig_Templates TemplatesSetting)
    {
        // 功能：PMC怒吼 PMCRoar
        if (!TemplatesSetting.PMCRoar) return;
        List<string> pmcroarFiles = mGUtils.GetFiles(BotSystemPathsType.PmcRoarPath);
        foreach (var pmcroarFile in pmcroarFiles)
        {
            string lang = mGUtils.StripExtension(pmcroarFile);
            string fileName = $"{lang}.json";

            Dictionary<string, string>? server = localesServer.GetLocaleDictionary(lang);
            if (server == null) continue;
            
            PMCRoarMessageType? pmcroar = mGUtils.GetJsonDataFromFile<PMCRoarMessageType>(new PathType
            {
                FileName = fileName,
                Path = BotSystemPathsType.PmcRoarPath
            });
            
            int ModKeyStart = 100000;
            if (pmcroar?.killer != null)
            {
                foreach (var type in pmcroar.killer.Keys)
                {
                    string responseKey = $"pmcresponse-killer_{type}_";
                    foreach (var old in server.Keys
                                 .Where(k => k.StartsWith(responseKey)
                                             && int.TryParse(k.Substring(responseKey.Length), out var n)
                                             && n >= ModKeyStart).ToList())
                        server.Remove(old);
                    var responses = pmcroar.killer[type];
                    var septs = responses.Count;
                    for (int it = 0; it < septs; it++)
                    {
                        server.TryAdd(responseKey + (ModKeyStart + it), responses[it]);
                    }
                }
            }

            if (pmcroar?.victim != null)
            {
                foreach (var type in pmcroar.victim.Keys)
                {
                    string responseKey = $"pmcresponse-victim_{type}_";
                    foreach (var old in server.Keys
                                 .Where(k => k.StartsWith(responseKey)
                                             && int.TryParse(k.Substring(responseKey.Length), out var n)
                                             && n >= ModKeyStart).ToList())
                        server.Remove(old);
                    var responses = pmcroar.victim[type];
                    var septs = responses.Count;
                    for (int it = 0; it < septs; it++)
                    {
                        server.TryAdd(responseKey + (ModKeyStart + it), responses[it]);
                    }
                }
            }

            if (pmcroar?.suffix != null)
            {
                string response_suffix_Key = $"pmcresponse-suffix_";
                foreach (var old in server.Keys
                             .Where(k => k.StartsWith(response_suffix_Key)
                                         && int.TryParse(k.Substring(response_suffix_Key.Length), out var n)
                                         && n >= ModKeyStart).ToList())
                    server.Remove(old);
                var responses_suffix = pmcroar.suffix;
                var septs_suffix = responses_suffix.Count;
                for (int it = 0; it < septs_suffix; it++)
                {
                    server.TryAdd(response_suffix_Key + (it + ModKeyStart), responses_suffix[it]);
                }
            }
            
        }
    }
    private void MGmodTraders(MGModConfig_Traders TradersSetting)
    {
        var Traders = tradersServer.GetTraders();
        foreach(var trader in Traders.Keys)
        {
            // if (trader == "ragfair") continue;
            var traderBase = Traders[trader].Base;
            if (traderBase.Insurance?.Availability == true && traderBase.LoyaltyLevels is { } loyaltyLevels) {
                // 功能：回保速度 InsuranceTime
                if (TradersSetting.InsuranceTime.enable)
                {
                    traderBase.Insurance.MinReturnHour = TradersSetting.InsuranceTime.value;
                    traderBase.Insurance.MaxReturnHour = TradersSetting.InsuranceTime.value * 2;
                }
                // 功能：投保费用 InsuranceCost
                if (TradersSetting.InsuranceCost.enable)
                {
                    foreach(var index in loyaltyLevels)
                    {
                        index.InsurancePriceCoefficient = TradersSetting.InsuranceCost.value * 100;
                    }
                }
            }
        }
    }
    
    public MGModConfig_Bot? GetBotSetting()
    { 
        if(configJson != null)
        {
            return configJson.Bot;
        }
        return null;
    }
    public MGModConfig_Config? GetConfigSetting()
    {
        if (configJson != null)
        {
            return configJson.Config;
        }
        return null;
    }
    public MGModConfig_Globals? GetGlobalsSetting()
    {
        if (configJson != null)
        {
            return configJson.Globals;
        }
        return null;

    }
    public MGModConfig_Hideout? GetHideoutSetting()
    {
        if (configJson != null)
        {
            return configJson.Hideout;
        }
        return null;
    }
    public MGModConfig_Locations? GetLocationsSetting()
    {
        if (configJson != null)
        {
            return configJson.Locations;
        }
        return null;
    }
    public MGModConfig_Templates? GetTemplatesSetting()
    {
        if (configJson != null)
        {
            return configJson.Templates;
        }
        return null;
    }
    public MGModConfig_Traders? GetTradersSetting()
    {
        if (configJson != null)
        {
            return configJson.Traders;
        }
        return null;
    }
    public MGModConfig_MGCustom? GetMGCustomSetting()
    {
        if (configJson != null)
        {
            return configJson.MGCustom;
        }
        return null;
    }
}
