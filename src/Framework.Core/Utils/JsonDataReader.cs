using System.Text.Json;

namespace Framework.Core.Utils;

public static class JsonDataReader
{
    private static readonly JsonSerializerOptions Opts = new() { PropertyNameCaseInsensitive = true };

    public static T Read<T>(string relativePath)
    {
        var full = Path.Combine(AppContext.BaseDirectory, relativePath);
        if (!File.Exists(full))
            throw new FileNotFoundException($"Test data not found: {full}");
        return JsonSerializer.Deserialize<T>(File.ReadAllText(full), Opts)
            ?? throw new InvalidOperationException($"Failed to deserialize {relativePath}");
    }
}