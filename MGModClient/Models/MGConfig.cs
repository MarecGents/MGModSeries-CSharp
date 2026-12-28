using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MGModClient.Models;

/// <summary>
/// MGMod 配置模型（8 域）——客户端版镜像。
/// 字段与服务端 ConfigSettingType.cs 完全对齐（以服务端为事实源，落地方案 §九-3）。
/// 补齐全部字段后，JsonUtils.Read/WriteAtomic 可无损往返 config.json，避免写回时清空配置。
/// 注意：以下字段名与 JSON key 一一对应（含服务端历史拼写），不得改名。
/// </summary>
public class MGConfig
{
    public MGModConfig_Bot Bot { get; set; }
    public MGModConfig_Config Config { get; set; }
    public MGModConfig_Globals Globals { get; set; }
    public MGModConfig_Hideout Hideout { get; set; }
    public MGModConfig_Locations Locations { get; set; }
    public MGModConfig_Templates Templates { get; set; }
    public MGModConfig_Traders Traders { get; set; }
    public MGModConfig_MGCustom MGCustom { get; set; }
    public string saveTime { get; set; } = "";

    /// <summary>从磁盘反序列化的模型复制到本实例（字段级赋值）。</summary>
    public void CopyFrom(MGConfig other)
    {
        if (other == null) return;
        Bot = other.Bot ?? new();
        Config = other.Config ?? new();
        Globals = other.Globals ?? new();
        Hideout = other.Hideout ?? new();
        Locations = other.Locations ?? new();
        Templates = other.Templates ?? new();
        Traders = other.Traders ?? new();
        MGCustom = other.MGCustom ?? new();
        saveTime = other.saveTime;
    }
}

// ---- 8 域（与服务端 ConfigSettingType 逐字段对齐）----

public class MGModConfig_Bot
{
    public int AIHealth { get; set; }

    public MGModConfig_Bot_BotSystem BotSystem { get; set; }
}

public class MGModConfig_Bot_BotSystem
{
    public MGModConfig_Bot_BotSystem_BotBrain BotBrain { get; set; }
    public string EquipmentQuality { get; set; }
}

public class MGModConfig_Bot_BotSystem_BotBrain
{
    public bool enable { get; set; }
    public string type { get; set; } // default 或 自定义
    public Dictionary<string, string> customBotBrain { get; set; }
}

public class MGModConfig_Config
{
    public string AirdropType { get; set; }
    public MGModConfig_Config_RaidDefault RaidDefault { get; set; }
    public EnableValueInt ReturnChance { get; set; } // string | double
    public bool BuyFoundInRaid { get; set; }
    public MGModConfig_Config_LootMultiple LootMultiple { get; set; }
    public bool RandomContainer { get; set; }
    public bool Sell100 { get; set; }
    public bool SellFast { get; set; }
    public bool SellOptimize { get; set; }
    public bool SellNew { get; set; }
    public bool NoBlackList { get; set; }
    public MGModConfig_Config_Buffs Buffs { get; set; }
    public EnableValueInt UpdateTime { get; set; } // string | int
    public MGModConfig_Config_WeatherSettings WeatherSettings { get; set; }
    public bool NoLostonDeath { get; set; }
    public bool ScavEquipmentOptimize { get; set; }
    public MGModConfig_Config_BotSystem BotSystem { get; set; }
    public Dictionary<string, bool> GiftsAdd { get; set; }
    public MGModConfig_Config_HideoutSystem HideoutSystem { get; set; }
}

public class MGModConfig_Config_RaidDefault
{
    public bool enable { get; set; }
    public string aiAmount { get; set; }
    public string aiDifficulty { get; set; }
    public bool bossEnabled { get; set; }
    public bool scavWars { get; set; }
    public bool taggedAndCursed { get; set; }
    public bool enablePve { get; set; }
    public bool randomWeather { get; set; }
    public bool randomTime { get; set; }
}

public class MGModConfig_Config_LootMultiple
{
    public int Container { get; set; }
    public int Ground { get; set; }
}

public class MGModConfig_Config_Buffs
{
    public bool BuffsWeapon { get; set; }
    public bool BuffsArmor { get; set; }
}

public class MGModConfig_Config_WeatherSettings
{
    public string mode { get; set; }
    public MGModConfig_Config_Weather clouds { get; set; }
    public MGModConfig_Config_Weather windSpeed { get; set; }
    public MinMax<double> rainIntensity { get; set; }
    public MGModConfig_Config_Weather rain { get; set; }
    public MGModConfig_Config_Weather fog { get; set; }
}

public class MGModConfig_Config_Weather
{
    public string type { get; set; }
    public List<double> values { get; set; }
    public List<double> weights { get; set; }
}

public class MGModConfig_Config_BotSystem
{
    public bool BotNameAdd { get; set; }
    public string PmcWavesOptimize { get; set; }
}

public class MGModConfig_Config_HideoutSystem
{
    public EnableValueAny<int> CultistCircleTime { get; set; }
    public EnableValueAny<MinMax<double>> CultistCultistLevel { get; set; }
    public EnableValueAny<double> BonusTimeChance { get; set; }
    public EnableValueAny<int> BonusTimeThreshold { get; set; }
}

public class MGModConfig_Globals
{
    public bool EscapeNoTimeLimit { get; set; }
    public bool FleaMarketOpenLevel { get; set; }
    public bool TakeLimit { get; set; }
    public bool ScavOptimize { get; set; }
    public bool LowTaxRate { get; set; }
    public int SellNumber { get; set; }
    public MGModConfig_Globals_LoadSpeed LoadSpeed { get; set; }
    public bool SuperHero { get; set; }
    public MGModConfig_Globals_LootMultiplier LootMultiplier { get; set; }
    public bool ArmorRepairPerfect { get; set; }
    public MGModConfig_Globals_Buffs Buffs { get; set; }
    public bool ExpOptimize { get; set; }
}

public class MGModConfig_Globals_LoadSpeed
{
    public string mode { get; set; }
    public double BaseLoadTime { get; set; }
    public double BaseUnloadTime { get; set; }
}

public class MGModConfig_Globals_LootMultiplier
{
    public int Global { get; set; }
}

public class MGModConfig_Globals_Buffs
{
    public bool BuffsWeapon { get; set; }
    public bool BuffsArmor { get; set; }
}

public class MGModConfig_Hideout
{
    public EnableValueDouble BuildTime { get; set; }
    public EnableValueDouble ProductTime { get; set; }
    public EnableValueDouble ScavCaseTime { get; set; }
    public bool UpgradeNoLimit { get; set; }
    public EnableValueInt BonusesLevel { get; set; }
    public bool NoNeedsFuel { get; set; }
    public MGModConfig_Hideout_Qte Qte { get; set; }
}

public class MGModConfig_Hideout_Qte
{
    public bool Sucess100 { get; set; }
    public bool NoPunish { get; set; }
    public EnableValueInt RewardMultiple { get; set; }
}

public class MGModConfig_Locations
{
    public EnableValueDouble RaidTime { get; set; } // string || int
    public EnableValueDouble BOSSSpwanChance { get; set; } // string || int
    public bool Pass100 { get; set; }
    public bool Escape100 { get; set; }
    public int AISpawnNumber { get; set; }
    public EnableValueInt USECRate { get; set; }
    public Dictionary<string, bool> MapInsurance { get; set; }
    public MGModConfig_Locations_BotSystem BotSystem { get; set; }
}

public class MGModConfig_Locations_BotSystem
{
    public string ScavWavesOptimize { get; set; }
    public bool MapRefershConfig { get; set; }
    public bool PmcTacticalSquad { get; set; }
    public string MapBotDifficulty { get; set; }
}

public class MGModConfig_Templates
{
    public bool Examined { get; set; }
    public bool WeaponFilter { get; set; }
    public int AmmoStack { get; set; }
    public bool AmmoInfo { get; set; }
    public Dictionary<string, MGModConfig_Templates_ContainerExpands> ContainerExpand { get; set; }
    public MGModConfig_Templates_Safes Safes { get; set; }
    public int MoneyStack { get; set; }
    public MGModConfig_Templates_Backpack Backpack { get; set; }
    public MGModConfig_Templates_ArmorHelmet Armor { get; set; }
    public MGModConfig_Templates_Helmet Helmet { get; set; }
    public MGModConfig_Templates_EquipmentPlate EquipmentPlate { get; set; }
    public bool KeysDurability { get; set; }
    public int MedcDurability { get; set; }
    public bool WeaponNoLost { get; set; }
    public bool WeaponRepairPerfect { get; set; }
    public int MagazineCapacity { get; set; }
    public bool T7ThermalImaging { get; set; }
    public bool ResetFree { get; set; }
    public MGModConfig_Templates_QuestSystem QuestSystem { get; set; }
    public bool PMCRoar { get; set; }
}

public class MGModConfig_Templates_ContainerExpands
{
    public bool enable { get; set; }
    public string Name { get; set; }
    public int cellsH { get; set; }
    public int cellsV { get; set; }
    public bool Weight { get; set; }
    public bool Filter { get; set; }
}

public class MGModConfig_Templates_Safes
{
    public bool SizeExpand { get; set; }
    public bool Filter { get; set; }
    public bool NoWeight { get; set; }
}

public class MGModConfig_Templates_Backpack
{
    public bool Filter { get; set; }
    public bool SmallSize { get; set; }
    public bool NoBuff { get; set; }
    public bool NoWeight { get; set; }
}

public class MGModConfig_Templates_ArmorHelmet
{
    public bool Filter { get; set; }

    // public int Durability { get; set; }
    public bool NoBuff { get; set; }
    public bool NoWeight { get; set; }
}

public class MGModConfig_Templates_Helmet : MGModConfig_Templates_ArmorHelmet
{
    public bool FaceCover { get; set; }
}

public class MGModConfig_Templates_EquipmentPlate
{
    public int Durability { get; set; }
    public bool NoBuff { get; set; }
    public bool NoWeight { get; set; }
}

public class MGModConfig_Templates_QuestSystem
{
    public bool Quest3X4Marker { get; set; }
    public EnableValueAny<double> QuestValue { get; set; }
    public EnableValueAny<int> QuestCDTime { get; set; }
    public bool QuestItemNoNeedFindInRaid { get; set; }
    public bool QuestIgnoreKillZone { get; set; }
    public bool QuestKillIgnoreAIType { get; set; }
}

public class MGModConfig_Traders
{
    public EnableValueInt InsuranceTime { get; set; } // string || int
    public EnableValueDouble InsuranceCost { get; set; } // string || double
}

public class MGModConfig_MGCustom
{
    public bool CustomTrader { get; set; }
    public bool CustomItem { get; set; }
    public bool CustomAssort { get; set; }
    public bool CustomProfile { get; set; }
    public bool CustomBoss { get; set; }
    public bool KeyClassfy { get; set; }
    public bool SyncFlea { get; set; }
    public MGModConfig_MGCustom_SeasonalActivity SeasonalActivity { get; set; }
}

public class MGModConfig_MGCustom_SeasonalActivity
{
    public bool enable { get; set; }
    public Dictionary<string, bool> AcitvitiesSwitch { get; set; }
    public Dictionary<string, bool> NewActivitiesSwitch { get; set; }
}

public class EnableValueInt
{
    public bool enable { get; set; }
    public int value { get; set; }
}

public class EnableValueDouble
{
    public bool enable { get; set; }
    public double value { get; set; }
}

public class EnableValueBool
{
    public bool enable { get; set; }
    public bool value { get; set; }
}

public class EnableValueAny<T>
{
    public bool enable { get; set; }
    public T value { get; set; }
}

/// <summary>MinMax 双值模型（与服务端/桌面版同构）。
/// 注意：JSON 键必须为小写 min/max —— 服务端 System.Text.Json 大小写敏感（SPT MinMax 的 JsonPropertyName 为小写），
/// 桌面版亦按小写读写；System.Text.Json 读取配置了 PropertyNameCaseInsensitive，此处 JsonPropertyName 保证写回为小写。</summary>
public class MinMax<T>
{
    [JsonPropertyName("min")]
    public T Min { get; set; }

    [JsonPropertyName("max")]
    public T Max { get; set; }
}
