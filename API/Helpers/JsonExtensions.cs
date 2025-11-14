using System.Text.Json;

namespace API.Helpers;

public static class JsonExtensions
{
    public static T? DeserializeCaseInsensitive<T>(this string json) where T : class
    {
        if (string.IsNullOrWhiteSpace(json)) return null;

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<T>(json, options);
    }

    public static string Serialize<T>(this T obj, bool indented = false) where T : class
    {
        if (obj == null) return string.Empty;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = indented
        };

        return JsonSerializer.Serialize(obj, options);
    }
}