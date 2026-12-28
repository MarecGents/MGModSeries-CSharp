using System.Text.Encodings.Web;

namespace MGEditor.Helpers;

public class JsonReader
{
    private JsonSerializerOptions options { get; set; }
    public JsonReader()
    {
        options = new JsonSerializerOptions
        {
            WriteIndented = true, // 启用换行和缩进
            IndentSize = 4, // 保持配置文件原有的四空格缩进
            PropertyNameCaseInsensitive = true, // 兼容旧配置 PascalCase 键（如 MinMax 历史 Min/Max → 现读写 min/max）
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // 保存时保留中文原文，不转成 \uXXXX
        };
    }
    /// <summary>
    ///     Convert JSON into an object
    /// </summary>
    /// <typeparam name="T">The type of the object to deserialize to</typeparam>
    /// <param name="json">The JSON string to deserialize</param>
    /// <returns>Deserialized object or null</returns>
    public T? Deserialize<T>(string? json)
    {
        return string.IsNullOrEmpty(json) ? default : JsonSerializer.Deserialize<T>(json, options);
    }

    /// <summary>
    ///     Convert JSON into an object
    /// </summary>
    /// <param name="json">The JSON string to deserialize</param>
    /// <param name="type">The type of the object to deserialize to</param>
    /// <returns></returns>
    public object? Deserialize(string? json, Type type)
    {
        return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize(json, type, options);
    }

    /// <summary>
    ///     Convert JSON into an object from a file
    /// </summary>
    /// <param name="file">The JSON File to read</param>
    /// <returns>T</returns>
    public T? DeserializeFromFile<T>(string file)
    {
        if (!File.Exists(file))
        {
            return default;
        }

        using (FileStream fs = new(file, FileMode.Open, FileAccess.Read))
        {
            return JsonSerializer.Deserialize<T>(fs);
        }
    }

    /// <summary>
    ///     Convert JSON into an object from a file asynchronously
    /// </summary>
    /// <param name="file">The JSON File to read</param>
    /// <returns>T</returns>
    public async Task<T?> DeserializeFromFileAsync<T>(string file)
    {
        if (!File.Exists(file))
        {
            return default;
        }

        await using FileStream fs = new(file, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);

        return await JsonSerializer.DeserializeAsync<T>(fs);
    }

    /// <summary>
    ///     Convert JSON into an object from a file
    /// </summary>
    /// <param name="file">The JSON File to read</param>
    /// <param name="type">The type of the object to deserialize to</param>
    /// <returns>object</returns>
    public object? DeserializeFromFile(string file, Type type)
    {
        if (!File.Exists(file))
        {
            return default;
        }

        using (FileStream fs = new(file, FileMode.Open, FileAccess.Read))
        {
            return JsonSerializer.Deserialize(fs, type);
        }
    }

    /// <summary>
    ///     Convert JSON into an object from a file asynchronously
    /// </summary>
    /// <param name="file">The JSON File to read</param>
    /// <param name="type">The type of the object to deserialize to</param>
    /// <returns>object</returns>
    public async Task<object?> DeserializeFromFileAsync(string file, Type type)
    {
        if (!File.Exists(file))
        {
            return default;
        }

        await using FileStream fs = new(file, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);

        return await JsonSerializer.DeserializeAsync(fs, type);
    }

    /// <summary>
    ///     Convert JSON into an object from a FileStream
    /// </summary>
    /// <param name="fs">The file stream to deserialize</param>
    /// <param name="type">The type of the object to deserialize to</param>
    /// <returns></returns>
    public object? DeserializeFromFileStream(FileStream fs, Type type)
    {
        return JsonSerializer.Deserialize(fs, type);
    }

    /// <summary>
    ///     Convert JSON into an object from a FileStream asynchronously
    /// </summary>
    /// <param name="fs">The file stream to deserialize</param>
    /// <param name="type">The type of the object to deserialize to</param>
    /// <returns></returns>
    public async Task<object?> DeserializeFromFileStreamAsync(FileStream fs, Type type)
    {
        return await JsonSerializer.DeserializeAsync(fs, type);
    }

    /// <summary>
    ///     Convert JSON into an object from a MemoryStream asynchronously
    /// </summary>
    /// <param name="ms">The memory stream to deserialize</param>
    /// <returns>T</returns>
    public async Task<T?> DeserializeFromMemoryStreamAsync<T>(MemoryStream ms)
    {
        return await JsonSerializer.DeserializeAsync<T>(ms);
    }

    /// <summary>
    ///     Convert an object into JSON
    /// </summary>
    /// <typeparam name="T">Type of the object being serialised</typeparam>
    /// <param name="obj">Object to serialise</param>
    /// <param name="indented">Should JSON be indented</param>
    /// <returns>Serialised object as JSON, or null</returns>
    public string? Serialize<T>(T? obj, bool indented = false)
    {
        return obj == null ? null : JsonSerializer.Serialize(obj, options);
    }

    /// <summary>
    ///     Convert an object into JSON
    /// </summary>
    /// <param name="obj">Object to serialise</param>
    /// <param name="type">Type of object being serialized</param>
    /// <param name="indented">Should JSON be indented</param>
    /// <returns>Serialized text</returns>
    public string? Serialize(object? obj, Type type, bool indented = false)
    {
        return obj == null
            ? null
            : JsonSerializer.Serialize(obj, type, options);
    }
}
