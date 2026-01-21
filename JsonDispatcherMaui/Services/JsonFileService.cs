using System.Text.Json;
using JsonDispatcherMaui.Models;

namespace JsonDispatcherMaui.Services;
using System.Text.Json.Serialization;
public sealed class JsonFileService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };
    public async Task<Root<T>> LoadAsync<T>(string filePath)
    {
        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<Root<T>>(json, Options) ?? new Root<T>();
    }

    public async Task SaveAsync<T>(string filePath, Root<T> root)
    {
        var json = JsonSerializer.Serialize(root, Options);
        await File.WriteAllTextAsync(filePath, json);
    }
}
