using System.Text.Json;
using System.Text.Json.Nodes;
using MGEditor.Helpers;
using MGEditor.Models;
using MGEditor.Resources;

namespace MGEditor.Services;

public class MGConfigService
{
    public MGConfig ConfigJson { get; private set; }
    public ConfigItems ConfigItemsList { get; private set; }

    private FileUtils fileUtils;
    private JsonReader jsonReader;
    private string appPath;

    public MGConfigService()
    {
        fileUtils = new FileUtils();
        jsonReader = new JsonReader();
        appPath = AppContext.BaseDirectory;
    }
    public void LoadConfig()
    {
        var configPath = Path.Combine(appPath, "./res/config/config.json");
        var configContent = fileUtils.TryReadFile(configPath);
        var defaultPath = Path.Combine(appPath, "./res/config/defaultConfig.json");
        var defaultContent = fileUtils.TryReadFile(defaultPath);
        var defaultRoot = TryParseObject(defaultContent);

        // 先以 defaultConfig.json 为模板补齐缺失节/新字段（保留用户已写入的值），
        // 并迁移旧版移到其他章节的字段；这样旧版 config.json 不会因为新对象为 null
        // 导致页面崩溃，也不会在退出保存时写回 null 覆盖用户配置。
        var loadedRoot = TryParseObject(configContent);
        if (loadedRoot != null)
        {
            MigrateLegacyConfig(loadedRoot);
            if (defaultRoot != null) MergeDefaults(loadedRoot, defaultRoot);
            ConfigJson = TryDeserialize(loadedRoot.ToJsonString());
        }
        else
        {
            ConfigJson = null;
        }

        if (ConfigJson == null)
        {
            // config.json 缺失或损坏（如上次保存中断导致半写文件）→ 先备份损坏文件再回退 defaultConfig.json，
            // 避免后续保存静默覆盖用户文件（醒目提示由服务端启动日志承担，编辑器保持轻量）。
            if (configContent != null && fileUtils.FileExists(configPath))
            {
                var backupPath = configPath + ".corrupt-" + DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                try { fileUtils.CopyFile(configPath, backupPath, overwrite: true); }
                catch { /* 备份失败不阻断回退 */ }
                Console.WriteLine($"[MGConfigService] 警告：config.json 损坏，已备份到 {backupPath} 并回退 defaultConfig.json。configPath={configPath}");
            }
            else
            {
                Console.WriteLine($"[MGConfigService] 警告：config.json 缺失，已回退 defaultConfig.json。configPath={configPath}");
            }

            ConfigJson = defaultRoot != null ? TryDeserialize(defaultRoot.ToJsonString()) ?? new MGConfig() : new MGConfig();
        }

        ConfigItemsList = new ConfigItems();
    }

    private static JsonObject? TryParseObject(string? json)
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
        catch
        {
            return null;
        }
    }

    /// <summary>旧版字段迁移到当前模型所在的位置；仅当新位置为空时复制，不覆盖已有新值。</summary>
    private static void MigrateLegacyConfig(JsonObject root)
    {
        if (root["Config"] is not JsonObject config) return;

        var locations = GetOrCreateObject(root, "Locations");
        MoveIfMissing(config, "USECRate", locations, "USECRate");
        MoveIfMissing(config, "AISpawnNumber", locations, "AISpawnNumber");
        if (config["BotSystem"] is JsonObject configBotSystem &&
            configBotSystem["BotNameAdd"] is JsonNode botNameAdd)
        {
            var bot = GetOrCreateObject(root, "Bot");
            var botSystem = GetOrCreateObject(bot, "BotSystem");
            if (botSystem["BotNameAdd"] == null)
                botSystem["BotNameAdd"] = botNameAdd.DeepClone();
        }
    }

    private static void MoveIfMissing(JsonObject source, string sourceKey, JsonObject target, string targetKey)
    {
        if (target[targetKey] != null) return;
        if (source[sourceKey] is JsonNode value) target[targetKey] = value.DeepClone();
    }

    private static JsonObject GetOrCreateObject(JsonObject parent, string key)
    {
        if (parent[key] is JsonObject existing) return existing;
        var created = new JsonObject();
        parent[key] = created;
        return created;
    }

    /// <summary>递归用默认配置补齐缺失的 JSON 对象键；已有值（包括数组、字典中用户项）保持不变。</summary>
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
            {
                MergeDefaults(targetObject, defaultObject);
            }
        }
    }

    private MGConfig? TryDeserialize(string? json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        try { return jsonReader.Deserialize<MGConfig>(json); }
        catch { return null; }
    }

    public void SaveConfig()
    {
        string nowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        ConfigJson.saveTime = nowTime;
        var configPath = Path.Combine(appPath, "./res/config/config.json");
        var configContent = jsonReader.Serialize<MGConfig>(ConfigJson);
        if (configContent == null || !fileUtils.WriteFile(configPath, configContent))
        {
            Console.WriteLine($"[MGConfigService] 错误：config.json 保存失败。configPath={configPath}");
        }
    }
}
