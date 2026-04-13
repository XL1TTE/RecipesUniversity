using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Worker.Extensions;

public static class JsonExtensions
{
    private static readonly JsonSerializerOptions DefaultOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public static bool Match<T>(this string json, [MaybeNullWhen(false)] out T result, JsonSerializerOptions? options = null) where T: class
    {
        try
        {
            result = JsonSerializer.Deserialize<T>(json, options ?? DefaultOptions);
            return result != default;
        }
        catch (Exception)
        {
            result = default;
            return false;
        }
    }
}
