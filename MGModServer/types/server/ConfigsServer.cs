using _MGMod.types.models.Custom;
using _MGMod.types.models.Paths;
using _MGMod.types.services;
using _MGMod.types.utils;
using SPTarkov.Common.Logger;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using System.Globalization;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public class ConfigsServer(
    ConfigServices configServices
    )
{
    // insurance.json
    public void AddTraderReturnChance(MongoId Id, double Chance)
    {
        var insurance = configServices.GetInsuranceConfig();
        insurance.ReturnChancePercent.TryAdd(Id, Chance);
    }
    
    // quest.json
    public void AddRepeatableQuestTraderWhitelist(MongoId Id, string NickName)
    {
        TraderWhitelist traderWhitelist = new()
        {
            TraderId = Id,
            Name = NickName,
            QuestTypes = [
                "Completion",
                "Exploration",
                "Elimination"
            ],
            RewardBaseWhitelist = [
                "543be6564bdc2df4348b4568",
                "5485a8684bdc2da71d8b4567",
                "590c745b86f7743cc433c5f2",
                "57864c322459775490116fbf",
                "57864a66245977548f04a81f",
                "5448f39d4bdc2d0a728b4568",
                "5448f3ac4bdc2dce718b4569",
                "5448f3a64bdc2d60728b456a",
                "57864c8c245977548867e7f1",
                "5448e8d04bdc2ddf718b4569",
                "57864e4c24597754843f8723",
                "57864ee62459775490116fc1",
                "543be5664bdc2dd4348b4569",
                "5a341c4086f77401f2541505",
                "5448e8d64bdc2dce718b4568",
                "55818ad54bdc2ddc698b4569",
                "57864a3d24597754843f8721",
                "5a341c4686f77469e155819e",
                "55818b224bdc2dde698b456f",
                "5c99f98d86f7745c314214b3",
                "55818aeb4bdc2ddc698b456a",
                "55818acf4bdc2dde698b456b",
                "57864bb7245977548b3b66c2",
                "5c164d2286f774194c5e69fa",
                "5448e5284bdc2dcb718b4567",
                "55818af64bdc2d5b648b4570",
                "5448bc234bdc2d3c308b4569",
                "55818b164bdc2ddc698b456c",
                "55818a684bdc2ddd698b456d",
                "550aa4cd4bdc2dd8348b456c",
                "550aa4dd4bdc2dc9348b4569",
                "55818a594bdc2db9688b456a",
                "55818a104bdc2db9688b4569",
                "5448e5724bdc2ddf718b4568",
                "5448e54d4bdc2dcc718b4568",
                "57bef4c42459772e8d35a53b",
                "5448e53e4bdc2d60728b4567",
                "5795f317245977243854e041",
                "5d650c3e815116009f6201d2",
                "57864ada245977548638de91",
            ],
            RewardCanBeWeapon = true,
            WeaponRewardChancePercent = 30
        };
        var quest = configServices.GetQuestConfig();
        quest.RepeatableQuests[0].TraderWhitelist.Add(traderWhitelist);
        quest.RepeatableQuests[1].TraderWhitelist.Add(traderWhitelist);
    }
    
    // ragfair.json
    public void ApplyBaseFleaPrices()
    {
        var ragfair = configServices.GetRagfairConfig();
        ragfair.Dynamic.GenerateBaseFleaPrices.UseHandbookPrice = false;
        ragfair.Dynamic.GenerateBaseFleaPrices.PriceMultiplier = 1;
        ragfair.Dynamic.GenerateBaseFleaPrices.PreventPriceBeingBelowTraderBuyPrice = false;
    }
    public void AddTraderRagfair(MongoId Id, bool flag = true)
    {
        var ragfair = configServices.GetRagfairConfig();
        ragfair.Traders.TryAdd(Id, flag);
    }
    
    // trader.json
    public void SetTradersUpdateTime(int min, int? max=null, string? traderId=null, string? traderName=null)
    {
        var trader = configServices.GetTraderConfig();
        var seconds = new MinMax<int>
        {
            Max = max??min,
            Min = min
        };
        int flag = 0;
        foreach (var key in trader.UpdateTime)
        {
            if (string.IsNullOrEmpty(traderId) || key.TraderId == traderId)
            {
                key.Seconds = seconds;
                flag = 1;
            }
        }

        if (flag == 1) return;
        if (!MongoId.IsValidMongoId(traderId) || traderId == null) return;
        
        trader.UpdateTime.Add(new UpdateTime()
        {
            Name =  traderName,
            TraderId = traderId,
            Seconds = seconds,
        });
    }

    // weather.json
    public void SetWeatherConfig(MGModConfig_Config_WeatherSettings value, string type = "default")
    {
        var Weather =  configServices.GetWeatherConfig();
        if (!Weather.Weather.PresetWeights.Keys.Contains(type)) return;
        var weather = Weather.Weather.PresetWeights[type];
        SetWeatherPresetWeightsType1(weather.Clouds, value.clouds);
        if(weather.WindSpeed != null) SetWeatherPresetWeightsType1(weather.WindSpeed, value.windSpeed);
        if(weather.Rain != null) SetWeatherPresetWeightsType1(weather.Rain, value.rain);
        if(weather.Fog != null) SetWeatherPresetWeightsType1(weather.Fog, value.fog);
        if (weather.RainIntensity != null)
        {
            weather.RainIntensity =  value.rainIntensity;
        }
    }

    public void SetWeatherPresetWeightsType1(Dictionary<string, double> presetWeights, MGModConfig_Config_Weather weatherType)
    {
        if (presetWeights is null
            || weatherType?.values is null
            || weatherType?.weights is null
            || weatherType.values.Count == 0
            || weatherType.values.Count != weatherType.weights.Count)
        {
            return;
        }

        var nextWeights = new Dictionary<string, double>();

        for (int ind = 0; ind < weatherType.values.Count; ind++)
        {
            // 关键：固定使用 InvariantCulture，始终生成 "0.0013" 这种点号小数
            string key = weatherType.values[ind].ToString(CultureInfo.InvariantCulture);

            // 防止同一个数值重复出现时彼此覆盖
            nextWeights[key] = nextWeights.GetValueOrDefault(key) + weatherType.weights[ind];
        }

        presetWeights.Clear();
        foreach (var (key, weight) in nextWeights)
        {
            presetWeights[key] = weight;
        }
	}
    
    /// <summary>
    /// 当前配置是否有有效的雨强档位（RainMode 全零时为 false）
    /// </summary>
    private bool HasPositiveRainWeight(MGModConfig_Config_WeatherSettings setting)
    {
        var weights = setting.rain?.weights;
        return weights != null && weights.Exists(weight => weight > 0);
    }

    /// <summary>
    /// 将编辑器天气模式映射到 SPT 5.0 的基础天气预设
    /// </summary>
    private WeatherPreset? GetWeatherTargetPreset(MGModConfig_Config_WeatherSettings setting)
    {
        // Custom：有雨强档位则走 RAINY；否则走不需要雨的 CLOUDY
        if (setting.mode == "Custom")
        {
            return HasPositiveRainWeight(setting) ? WeatherPreset.RAINY : WeatherPreset.CLOUDY;
        }

        WeatherPreset? targetPreset = setting.mode switch
        {
            "mode1" => WeatherPreset.SUNNY,      // 晴空万里
            "mode4" => WeatherPreset.CLOUDY,     // 云雾缭绕：多云但不下雨
            "mode2" or "mode3" or "mode5" => WeatherPreset.RAINY, // 阴雨/暴雨/究极天气
            _ => null
        };

        // 防呆：RainMode 权重全 0 时不要选中 RAINY。
        // 5.0 的 WeightedRandom 在总权重为 0 时会返回第一个 key（通常是 Rain=1）。
        if (targetPreset == WeatherPreset.RAINY && !HasPositiveRainWeight(setting))
        {
            return WeatherPreset.CLOUDY;
        }

        return targetPreset;
    }

    /// <summary>
    /// 修改所有季节的 weatherPresetWeight，强制抽到目标基础预设。
    /// 目前 5.0 数据有 default / WINTER；这里遍历全部季节，以后新增季节也能覆盖。
    /// </summary>
    public void ApplyWeatherPresetWeights(
        WeatherConfig weatherConfig,
        MGModConfig_Config_WeatherSettings setting)
    {
        WeatherPreset? targetPreset = GetWeatherTargetPreset(setting);
        if (targetPreset == null)
        {
            return;
        }

        foreach (var seasonWeights in weatherConfig.Weather.WeatherPresetWeight.Values)
        {
            foreach (var preset in new List<WeatherPreset>(seasonWeights.Keys))
            {
                seasonWeights[preset] = 0;
            }

            seasonWeights[targetPreset.Value] = 1;
        }
    }
}
