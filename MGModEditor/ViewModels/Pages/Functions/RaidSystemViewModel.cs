using System.Windows.Documents;
using MGEditor.Models;
using MGEditor.Resources;
using MGEditor.Services;

namespace MGEditor.ViewModels.Pages.Functions;

public partial class RaidSystemViewModel: ViewModel
{
    private bool _isInitialized = false;

    [ObservableProperty]
    private MGConfig _configJson;

    [ObservableProperty]
    private MGConfigService _mGConfigService1;

    [ObservableProperty]
    private ConfigItems _configItemList;

    public RaidSystemViewModel(MGConfigService mGConfigService)
    {
        MGConfigService1 = mGConfigService;
    }

    public override void OnNavigatedTo()
    {
        if (!_isInitialized)
            InitializeViewModel();
    }

    private void InitializeViewModel()
    {

        ConfigJson = MGConfigService1.ConfigJson;

        ConfigItemList = MGConfigService1.ConfigItemsList;

        EnableValueInit();

        WeatherSettingInit();

        MapInsuranceSettingInit();

        _isInitialized = true;
    }



    private void EnableValueInit()
    {
        UsecRateValue = ConfigJson.Locations.USECRate.enable ? ConfigJson.Locations.USECRate.value : -1;
        RaidTimeValue = ConfigJson.Locations.RaidTime.enable ? ConfigJson.Locations.RaidTime.value : -1.0;
        BossSpwanChanceValue = ConfigJson.Locations.BOSSSpwanChance.enable ? ConfigJson.Locations.BOSSSpwanChance.value : -1.0;
    }

    [ObservableProperty]
    private int _usecRateValue;

    partial void OnUsecRateValueChanged(int value)
    {
        if (!_isInitialized) return;
        if (value < 0)
        {
            ConfigJson.Locations.USECRate.enable = false;
        }
        else
        {
            ConfigJson.Locations.USECRate.enable = true;
            ConfigJson.Locations.USECRate.value = value;
        }
    }

    [ObservableProperty]
    private double _raidTimeValue;
    partial void OnRaidTimeValueChanged(double value)
    {
        if (!_isInitialized) return;
        if (value < 0)
        {
            ConfigJson.Locations.RaidTime.enable = false;
        }
        else
        {
            ConfigJson.Locations.RaidTime.enable = true;
            ConfigJson.Locations.RaidTime.value = value;
        }
    }

    [ObservableProperty]
    private double _bossSpwanChanceValue;
    partial void OnBossSpwanChanceValueChanged(double value)
    {
        if (!_isInitialized) return;
        if (value < 0)
        {
            ConfigJson.Locations.BOSSSpwanChance.enable = false;
        }
        else
        {
            ConfigJson.Locations.BOSSSpwanChance.enable = true;
            ConfigJson.Locations.BOSSSpwanChance.value = value;
        }
    }

    [ObservableProperty]
    private bool _weatherSettingEnable;

    [ObservableProperty]
    private string _weatherMode;
    [ObservableProperty]
    private string _cloudsMode;
    [ObservableProperty]
    private string _windMode;
    [ObservableProperty]
    private string _rainMode;
    [ObservableProperty]
    private string _fogMode;

    private void WeatherSettingInit()
    {
        SetWeatherSettingEnable();
        WeatherMode = ConfigJson.Config.WeatherSettings.mode;
        CloudsMode = ConfigJson.Config.WeatherSettings.clouds.type;
        WindMode = ConfigJson.Config.WeatherSettings.windSpeed.type;
        RainMode = ConfigJson.Config.WeatherSettings.rain.type;
        FogMode = ConfigJson.Config.WeatherSettings.fog.type;
    }
    private void SetWeatherSettingEnable()
    {
        WeatherSettingEnable = ConfigJson.Config.WeatherSettings.mode == "Custom";
    }

    partial void OnWeatherModeChanged(string value)
    {
        if (!_isInitialized) return;
        if (value == "Custom")
        {
            ConfigJson.Config.WeatherSettings.mode = value;
        }
        else
        {
            ConfigJson.Config.WeatherSettings.mode = value;
            switch (value)
            {
                case "default":
                    CloudsMode = "default";
                    WindMode = "default";
                    RainMode = "default";
                    FogMode = "default";
                    break;
                case "mode1":
                    CloudsMode = "mode1";
                    WindMode = "mode1";
                    RainMode = "mode1";
                    FogMode = "mode1";
                    break;
                case "mode2":
                    CloudsMode = "mode4";
                    WindMode = "mode2";
                    RainMode = "mode2";
                    FogMode = "mode2";
                    break;
                case "mode3":
                    CloudsMode = "mode4";
                    WindMode = "mode4";
                    RainMode = "mode5";
                    FogMode = "mode1";
                    break;
                case "mode4":
                    CloudsMode = "mode4";
                    WindMode = "mode1";
                    RainMode = "mode1";
                    FogMode = "mode3";
                    break;
                case "mode5":
                    CloudsMode = "mode4";
                    WindMode = "mode4";
                    RainMode = "mode5";
                    FogMode = "mode4";
                    break;
                default:
                    break;
            }
        }
        SetWeatherSettingEnable();
    }
    partial void OnCloudsModeChanged(string value)
    {
        if (!_isInitialized) return;
        ConfigJson.Config.WeatherSettings.clouds.type = value;
        ConfigJson.Config.WeatherSettings.clouds.weights = ConfigItemList.CloudModeWeight[value];
    }
    partial void OnWindModeChanged(string value)
    {
        if (!_isInitialized) return;
        ConfigJson.Config.WeatherSettings.windSpeed.type = value;
        ConfigJson.Config.WeatherSettings.windSpeed.weights = ConfigItemList.WindModeWeight[value];
    }
    partial void OnRainModeChanged(string value)
    {
        if (!_isInitialized) return;
        ConfigJson.Config.WeatherSettings.rain.type = value;
        ConfigJson.Config.WeatherSettings.rain.weights = ConfigItemList.RainModeWeight[value];
        SetRainIntensity(value);
    }
    private void SetRainIntensity(string value)
    {
        switch  (value)
        {
            case "mode1":
            {
                ConfigJson.Config.WeatherSettings.rainIntensity.min = 0;
                ConfigJson.Config.WeatherSettings.rainIntensity.max = 0;
                break;
            }
            case "mode2":
            {
                ConfigJson.Config.WeatherSettings.rainIntensity.min = 0.2;
                ConfigJson.Config.WeatherSettings.rainIntensity.max = 0.2;
                break;
            }
            case "mode3":
            {
                ConfigJson.Config.WeatherSettings.rainIntensity.min = 0.4;
                ConfigJson.Config.WeatherSettings.rainIntensity.max = 0.4;
                break;
            }
            case "mode4":
            {
                ConfigJson.Config.WeatherSettings.rainIntensity.min = 0.75;
                ConfigJson.Config.WeatherSettings.rainIntensity.max = 0.75;
                break;
            }
            case "mode5":
            {
                ConfigJson.Config.WeatherSettings.rainIntensity.min = 1;
                ConfigJson.Config.WeatherSettings.rainIntensity.max = 1;
                break;
            }
            case "default":
            {
                ConfigJson.Config.WeatherSettings.rainIntensity.min = 0;
                ConfigJson.Config.WeatherSettings.rainIntensity.max = 1;
                break;
            }
        }
    }
    partial void OnFogModeChanged(string value)
    {
        if (!_isInitialized) return;
        ConfigJson.Config.WeatherSettings.fog.type = value;
        ConfigJson.Config.WeatherSettings.fog.weights = ConfigItemList.FogModeWeight[value];
    }

    [ObservableProperty]
    private bool _isBigmapEnable;
    [ObservableProperty]
    private bool _isFactoryEnable;
    [ObservableProperty]
    private bool _isInterchangeEnable;
    [ObservableProperty]
    private bool _isLaboratoryEnable;
    [ObservableProperty]
    private bool _isLighthouseEnable;
    [ObservableProperty]
    private bool _isRezervBaseEnable;
    [ObservableProperty]
    private bool _isSandboxEnable;
    [ObservableProperty]
    private bool _isShorelineEnable;
    [ObservableProperty]
    private bool _isTarkovStreetsEnable;
    [ObservableProperty]
    private bool _isWoodsEnable;
    [ObservableProperty]
    private bool _isLabyrinthEnable;
    [ObservableProperty]
    private bool _isIcebreakerEnable;
    [ObservableProperty]
    private bool _isTerminalUiEnable;

    private void MapInsuranceSettingInit()
    {

        IsBigmapEnable = GetMapInsurance("Bigmap");
        // 任一子地图已开启即视为该组合开启，兼容旧版仅有主地图键的配置。
        IsFactoryEnable = GetMapInsurance("Factory4Day") || GetMapInsurance("Factory4Night") || GetMapInsurance("FactoryEvent");
        IsInterchangeEnable = GetMapInsurance("Interchange");
        IsLaboratoryEnable = GetMapInsurance("Laboratory") || GetMapInsurance("LaboratoryDark") || GetMapInsurance("LaboratoryEvent");
        IsLighthouseEnable = GetMapInsurance("Lighthouse") || GetMapInsurance("Lighthouse2");
        IsRezervBaseEnable = GetMapInsurance("RezervBase");
        IsSandboxEnable = GetMapInsurance("Sandbox") || GetMapInsurance("SandboxHigh") || GetMapInsurance("SandboxStart");
        IsShorelineEnable = GetMapInsurance("Shoreline");
        IsTarkovStreetsEnable = GetMapInsurance("TarkovStreets");
        IsWoodsEnable = GetMapInsurance("Woods");
        IsLabyrinthEnable = GetMapInsurance("Labyrinth");
        IsIcebreakerEnable = GetMapInsurance("Icebreaker");
        IsTerminalUiEnable = GetMapInsurance("TerminalUi");
    }

    private bool GetMapInsurance(string key)
        => ConfigJson.Locations.MapInsurance != null &&
           ConfigJson.Locations.MapInsurance.TryGetValue(key, out var enabled) && enabled;

    private void SetMapInsurance(string key, bool value)
    {
        if (ConfigJson.Locations.MapInsurance != null)
            ConfigJson.Locations.MapInsurance[key] = value;
    }

    partial void OnIsBigmapEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Bigmap", value);
    }
    partial void OnIsFactoryEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Factory4Day", value);
        SetMapInsurance("Factory4Night", value);
        SetMapInsurance("FactoryEvent", value);
    }
    partial void OnIsInterchangeEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Interchange", value);
    }
    partial void OnIsLaboratoryEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Laboratory", value);
        SetMapInsurance("LaboratoryDark", value);
        SetMapInsurance("LaboratoryEvent", value);
    }

    partial void OnIsLighthouseEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Lighthouse", value);
        SetMapInsurance("Lighthouse2", value);
    }
    partial void OnIsRezervBaseEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("RezervBase", value);
    }
    partial void OnIsSandboxEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Sandbox", value);
        SetMapInsurance("SandboxHigh", value);
        SetMapInsurance("SandboxStart", value);
    }
    partial void OnIsShorelineEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Shoreline", value);
    }
    partial void OnIsTarkovStreetsEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("TarkovStreets", value);
    }
    partial void OnIsWoodsEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Woods", value);
    }
    partial void OnIsLabyrinthEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Labyrinth", value);
    }
    partial void OnIsIcebreakerEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("Icebreaker", value);
    }
    partial void OnIsTerminalUiEnableChanged(bool value)
    {
        if (!_isInitialized) return;
        SetMapInsurance("TerminalUi", value);
    }
    
}
