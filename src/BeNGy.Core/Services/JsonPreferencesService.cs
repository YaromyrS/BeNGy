using System.Text.Json;
using System.Text.Json.Nodes;
using BeNGy.Services.Interfaces;

namespace BeNGy.Services;

/// <summary>
/// Settings in one JSON file, for the front ends without a settings store of
/// their own (Linux, macOS). Each change is written straight away, through a
/// temporary file so a crash can't leave half a file behind.
/// </summary>
public sealed class JsonPreferencesService : IPreferencesService
{
    private readonly string _path;
    private readonly object _gate = new();
    private readonly JsonObject _values;

    public JsonPreferencesService(string path)
    {
        _path = path;
        _values = Load(path);
    }

    private static JsonObject Load(string path)
    {
        if (!File.Exists(path)) return new JsonObject();
        try
        {
            return JsonNode.Parse(File.ReadAllText(path)) as JsonObject ?? new JsonObject();
        }
        catch (JsonException)
        {
            // A damaged file: start from the defaults rather than refuse to start.
            // The next change overwrites it.
            return new JsonObject();
        }
    }

    public T Get<T>(string key, T defaultValue)
    {
        lock (_gate)
        {
            if (_values[key] is not { } node) return defaultValue;
            try
            {
                return node.Deserialize<T>() ?? defaultValue;
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
            {
                // Stored as another type (hand-edited file): the default applies.
                return defaultValue;
            }
        }
    }

    public void Set<T>(string key, T value)
    {
        lock (_gate)
        {
            _values[key] = JsonSerializer.SerializeToNode(value);
            Save();
        }
    }

    public void Remove(string key)
    {
        lock (_gate)
        {
            if (_values.Remove(key)) Save();
        }
    }

    public bool ContainsKey(string key)
    {
        lock (_gate) return _values.ContainsKey(key);
    }

    public void Clear()
    {
        lock (_gate)
        {
            _values.Clear();
            Save();
        }
    }

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
        var temp = _path + ".tmp";
        File.WriteAllText(temp, _values.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, _path, overwrite: true);
    }
}
