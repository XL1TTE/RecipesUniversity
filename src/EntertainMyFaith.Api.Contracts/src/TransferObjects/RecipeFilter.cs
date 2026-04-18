using System.Diagnostics.CodeAnalysis;

namespace Api.Contracts.TransferObjects;

internal record RecipeFilter(string? Name, QueryArray? Ingredients) : IParsable<RecipeFilter>
{
    public static RecipeFilter Parse(string s, IFormatProvider? provider)
    {
        if (!TryParse(s, provider, out var result))
            throw new FormatException("Invalid filter format. Expected format: 'name:value|ingredients:val1,val2'");
        
        return result;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out RecipeFilter result)
    {
        result = new RecipeFilter(null, null);
        if (string.IsNullOrWhiteSpace(s)) return true;

        string? name = null;
        QueryArray? ingredients = null;

        var parts = s.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var part in parts)
        {
            var kv = part.Split(':', 2);
            if (kv.Length < 2) continue;

            var key = kv[0].Trim().ToLowerInvariant();
            var value = kv[1].Trim();

            if (key == "name") name = value;
            else if (key == "ingredients") ingredients = QueryArray.Parse(value, provider);
        }

        result = new RecipeFilter(name, ingredients);
        return true;
    }
}
