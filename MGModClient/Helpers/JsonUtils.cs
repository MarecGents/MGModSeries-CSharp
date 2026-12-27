using System;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace MGModClient.Services;

/// <summary>
/// JSON 读写封装（.NET 10 System.Text.Json；不引用游戏自带 Newtonsoft）。
/// 原子写：写 .tmp 后 File.Replace，避免半写文件被服务端读到（落地方案 §3.3）。
/// </summary>
public static class JsonUtils
{
    private static readonly JsonSerializerOptions Settings = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static T Read<T>(string path) where T : class, new()
    {
        try
        {
            if (!File.Exists(path)) return null;
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Settings);
        }
        catch (Exception)
        {
            return null; // 解析失败返回 null，不崩溃（调用方决定回退）
        }
    }

    public static void WriteAtomic<T>(string path, T value)
    {
        var tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(value, Settings));
        if (File.Exists(path))
            File.Replace(tmp, path, null);
        else
            File.Move(tmp, path);
    }
}
