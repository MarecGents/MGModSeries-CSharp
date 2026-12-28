using _MGMod.types.models.Paths;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Utils;
using System.Reflection;
using System.Text.RegularExpressions;
using SPTarkov.Common.Logger;
using SPTarkov.Server.Core.Helpers.Server;
using Color = Spectre.Console.Color;
using Path = System.IO.Path;

namespace _MGMod.types.utils;
[Injectable(TypePriority = OnLoadOrder.Preload + 1)]

public class MGUtils(
    ModHelper modHelper,
    JsonUtil jsonUtil,
    FileUtil fileUtil,
    RandomUtil randomUtil,
    SptLogger<MGUtils> logger
    )
{
    private string? modPath => modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());

    public virtual T? GetJsonDataFromFile<T>(PathType filePath, bool useModPath = true)
    {
        var fullPath = useModPath ? Path.Combine(modPath, filePath.Path) : filePath.Path;
        if (File.Exists(Path.Combine(fullPath, filePath.FileName)))
        {
            return modHelper.GetJsonDataFromFile<T>(fullPath, filePath.FileName);
        }
        return default;
    }

    /// <summary>读取 JSON 原始文本；用于配置升级时先合并默认模板，再交给 SPT JsonUtil 反序列化。</summary>
    public virtual string? GetJsonTextFromFile(PathType filePath, bool useModPath = true)
    {
        var fullPath = useModPath ? Path.Combine(modPath, filePath.Path) : filePath.Path;
        var path = Path.Combine(fullPath, filePath.FileName);
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }

    /// <summary>使用 SPT 5.0 JsonUtil 的序列化选项反序列化内存 JSON 文本。</summary>
    public virtual T? DeserializeJson<T>(string? json)
    {
        return string.IsNullOrWhiteSpace(json) ? default : jsonUtil.Deserialize<T>(json);
    }

    /// <summary>
    /// 将 source 中非 null 的属性值复制到 target，保留 target 原有的其他属性。
    /// </summary>
    public TemplateItemProperties AssignNonNullProps(TemplateItemProperties source, TemplateItemProperties target)
    {
        if (source == null || target == null) return null;

        foreach (var prop in typeof(TemplateItemProperties).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.CanRead && prop.CanWrite)
            {
                var value = prop.GetValue(source);
                if (value != null)
                {
                    prop.SetValue(target, value);
                }
            }
        }
        return target;
    }

    public string? Serialize<T>(T? obj)
    {
        return jsonUtil.Serialize<T>(obj, true);
    }

    public T? Deserialize<T>(string? json)
    {
        return jsonUtil.Deserialize<T>(json);
    }

    public bool? HasProp(object obj, string propertyName)
    {
        if (obj == null || string.IsNullOrWhiteSpace(propertyName))
        {
            return false;
        }

        // 获取对象类型
        var type = obj.GetType();

        // 查找属性（忽略大小写）
        var prop = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        if (prop == null)
        {
            return false; // 不存在此属性
        }

        var value = prop.GetValue(obj);

        return value != null;
    }

    public bool SetPropValue(object obj, string propertyName, object value)
    {
        if (obj == null || string.IsNullOrWhiteSpace(propertyName))
            return false;

        var type = obj.GetType();
        var prop = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        if (prop == null || !prop.CanWrite)
            return false;

        try
        {
            // 获取属性的目标类型（支持 Nullable 类型）
            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            // 如果值已经是目标类型，就不转换；否则尝试转换
            object convertedValue = value;

            if (value != null && !targetType.IsAssignableFrom(value.GetType()))
            {
                convertedValue = Convert.ChangeType(value, targetType);
            }

            prop.SetValue(obj, convertedValue);
            return true;
        }
        catch
        {
            return false; // 类型不兼容等问题
        }
    }

    public List<string> GetFiles(string relativePath, bool useModePath = true)
    {
        var fullPath = useModePath ? Path.Combine(modPath, relativePath) : relativePath;
        if (Directory.Exists(fullPath))
        {
            var files = fileUtil.GetFiles(fullPath);
            return files;
        }
        return new List<string>();
    }

    public bool DirectoryExists(string relativePath, bool useModePath = true)
    {
        if(useModePath) return fileUtil.DirectoryExists(Path.Combine(modPath, relativePath));
        
        return fileUtil.DirectoryExists(relativePath);
    }
   
    public string[] GetDirectories(string relativePath = "", bool useModePath = true)
    {
        var fullPath = useModePath? Path.Combine(modPath, relativePath):relativePath;
        if (Directory.Exists(fullPath))
        {
            var directories = fileUtil.GetDirectories(fullPath);
            return directories;
        }
        return Array.Empty<string>();
    }
    
    public bool FileExists(string relativeFilePath, bool useModePath = true)
    {
        if (useModePath) return fileUtil.FileExists(Path.Combine(modPath, relativeFilePath));
        return fileUtil.FileExists(relativeFilePath);
    }
    
    public bool DeleteFile(string relativeFilePath, bool useModePath = true)
    {
        if (useModePath) return fileUtil.DeleteFile(Path.Combine(modPath, relativeFilePath));
        return fileUtil.DeleteFile(relativeFilePath);
    }
    
    public void WriteFile(string relativeFilePath, string Data, bool useModePath = true)
    {
        if (useModePath)
        {
            fileUtil.WriteFile(Path.Combine(modPath, relativeFilePath), Data);
            return;
        }
        fileUtil.WriteFile(relativeFilePath, Data);
    }

    public string StripExtension(string filePath)
    
    {
        return fileUtil.StripExtension(filePath);
    }

    public string PathCombine(PathType pathType)
    {
        return Path.Combine(pathType.Path, pathType.FileName);
    }
    
    public MongoId Generate()
    {
        //return hashUtil.Generate();
        return new MongoId();
    }
    
    public bool IsMongoId(string id)
    {
        //return hashUtil.IsValidMongoId(id);
        return MongoId.IsValidMongoId(id);
    }

    /// <summary>
    /// 替换对象 JSON 中的指定 key，并反序列化为目标类型 T
    /// </summary>
    public T ReplaceKey<T>(T data, string? oldKey, MongoId newKey)
    {
        string dataToString = jsonUtil.Serialize(data, true);
        string replacedData = ReplaceAll(dataToString, oldKey.ToString(), newKey.ToString());
        return jsonUtil.Deserialize<T>(replacedData) ?? throw new Exception("Deserialization failed");
    }

    /// <summary>
    /// 替换字符串中所有出现的旧 key（支持正则安全转义）
    /// </summary>
    private string ReplaceAll(string data, string key, string newKey)
    {
        string escapedKey = EscapeRegex(key);
        return Regex.Replace(data, escapedKey, newKey);
    }

    /// <summary>
    /// 对字符串进行正则表达式安全转义
    /// </summary>
    private string EscapeRegex(string input)
    {
        return Regex.Escape(input);
    }

    public int GetInt(int min, int max = 2147483647)
    {
        return randomUtil.GetInt(min, max);
    }

    public void Logs(object data)
    {
        fileUtil.WriteFile(System.IO.Path.Combine(modPath, $"./Log/{new MongoId()}.log"),jsonUtil.Serialize(data, true));
    }

    public void Log(string server,string data, Color textColor)
    {
        logger.LogWithColor($"[MGMod][{server}]：" + data, textColor);
    }
    public void Log_GT(string server,string data, Color textColor)
    {
        logger.LogWithColor($"[MG通用商人框架][{server}]：" + data, textColor);
    }
    public void TestOutput<T>(T data)
    {
        string data2String = jsonUtil.Serialize(data, true);
        logger.LogWithColor(data2String,  Color.Gray, Color.White);
    }
}
