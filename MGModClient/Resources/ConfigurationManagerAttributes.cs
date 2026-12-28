namespace MGModClient.Resources;

/// <summary>
/// BepInEx ConfigurationManager（F1）的可选 tag 类型。
/// ConfigurationManager 通过类型名 "ConfigurationManagerAttributes" 反射读取 public 字段，
/// 这里不直接引用 ConfigurationManager.dll，保持其缺失时仍可正常启动。
/// </summary>
internal sealed class ConfigurationManagerAttributes
{
    public string DispName;
    public string Description;
    public bool? Browsable;
    public int? Order;
}
