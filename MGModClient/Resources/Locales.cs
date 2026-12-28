using System.Collections.Generic;

namespace MGModClient.Resources;

/// <summary>
/// MGModClient 游戏内菜单 i18n 字典。
/// 语言与 BepInEx 配置项 Language 的取值一致：EN / ZH / RU / KO / FR / JP。
/// 缺键时回退 EN，EN 也缺失时返回 {Missing:key}。
/// </summary>
internal static class Locales
{
    private const string FallbackLanguage = "EN";

    private static readonly Dictionary<string, Dictionary<string, string>> Translations = new()
    {
        ["EN"] = new()
        {
            ["Menu.Language.Name"] = "Language",
            ["Menu.Language.Description"] = "Choose the display language for the MGModClient settings menu.",
            ["Menu.ChineseNames.Name"] = "Allow Chinese preset names",
            ["Menu.ChineseNames.Description"] = "Allow Chinese characters in weapon, equipment, and magazine preset names. Disable to restore the vanilla character rules.",
            ["Menu.ThermalScopes.Name"] = "MG trader scopes usable under thermal",
            ["Menu.ThermalScopes.Description"] = "Allow whitelisted MG trader scopes to be used while thermal vision is active. Disable to restore vanilla behavior.",
        },
        ["ZH"] = new()
        {
            ["Menu.Language.Name"] = "语言",
            ["Menu.Language.Description"] = "选择 MGModClient 设置菜单的显示语言。",
            ["Menu.ChineseNames.Name"] = "允许中文命名预设",
            ["Menu.ChineseNames.Description"] = "允许在枪械、装备和弹匣预设名称中输入中文。关闭后恢复游戏原版字符规则。",
            ["Menu.ThermalScopes.Name"] = "MG 商人瞄准镜在热成像下可用",
            ["Menu.ThermalScopes.Description"] = "允许白名单中的 MG 商人瞄准镜在热成像模式下正常使用。关闭后恢复游戏原版行为。",
        },
        ["RU"] = new()
        {
            ["Menu.Language.Name"] = "Язык",
            ["Menu.Language.Description"] = "Выберите язык отображения меню настроек MGModClient.",
            ["Menu.ChineseNames.Name"] = "Разрешить китайские названия пресетов",
            ["Menu.ChineseNames.Description"] = "Разрешить китайские символы в названиях пресетов оружия, снаряжения и магазинов. При отключении возвращаются оригинальные правила.",
            ["Menu.ThermalScopes.Name"] = "Прицелы торговца MG доступны в тепловизоре",
            ["Menu.ThermalScopes.Description"] = "Разрешить использование прицелов торговца MG из белого списка при активном тепловидении. При отключении возвращается оригинальное поведение.",
        },
        ["KO"] = new()
        {
            ["Menu.Language.Name"] = "언어",
            ["Menu.Language.Description"] = "MGModClient 설정 메뉴의 표시 언어를 선택합니다.",
            ["Menu.ChineseNames.Name"] = "중국어 프리셋 이름 허용",
            ["Menu.ChineseNames.Description"] = "무기, 장비 및 탄창 프리셋 이름에 중국어 입력을 허용합니다. 끄면 게임 기본 문자 규칙으로 돌아갑니다.",
            ["Menu.ThermalScopes.Name"] = "MG 상인의 스코프를 열화상에서 사용",
            ["Menu.ThermalScopes.Description"] = "화이트리스트에 있는 MG 상인 스코프를 열화상 모드에서도 사용할 수 있습니다. 끄면 게임 기본 동작으로 돌아갑니다.",
        },
        ["FR"] = new()
        {
            ["Menu.Language.Name"] = "Langue",
            ["Menu.Language.Description"] = "Choisissez la langue d'affichage du menu de configuration MGModClient.",
            ["Menu.ChineseNames.Name"] = "Autoriser les noms de préréglages en chinois",
            ["Menu.ChineseNames.Description"] = "Autoriser les caractères chinois dans les noms des préréglages d'armes, d'équipement et de chargeurs. Désactivez pour rétablir les règles d'origine.",
            ["Menu.ThermalScopes.Name"] = "Lunettes de marchand MG utilisables en thermique",
            ["Menu.ThermalScopes.Description"] = "Autoriser les lunettes de marchand MG de la liste blanche à être utilisées en vision thermique. Désactivez pour rétablir le comportement d'origine.",
        },
        ["JP"] = new()
        {
            ["Menu.Language.Name"] = "言語",
            ["Menu.Language.Description"] = "MGModClient 設定メニューの表示言語を選択します。",
            ["Menu.ChineseNames.Name"] = "中国語のプリセット名を許可",
            ["Menu.ChineseNames.Description"] = "武器・装備・マガジンのプリセット名に中国語の入力を許可します。オフにするとゲーム本来の文字規則に戻ります。",
            ["Menu.ThermalScopes.Name"] = "MG 商人のスコープをサーマルビジョンで使用可能にする",
            ["Menu.ThermalScopes.Description"] = "ホワイトリストの MG 商人スコープをサーマルビジョン有効時にも使用できるようにします。オフにすると元の挙動に戻ります。",
        },
    };

    public static string Get(string key)
    {
        var lang = MGModClientPlugin.Language?.Value ?? FallbackLanguage;
        if (Translations.TryGetValue(lang, out var l) && l.TryGetValue(key, out var t))
            return t;
        if (Translations[FallbackLanguage].TryGetValue(key, out var fb))
            return fb;
        return $"{{Missing:{key}}}";
    }
}
