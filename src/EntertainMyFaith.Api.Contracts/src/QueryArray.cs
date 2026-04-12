using System.Collections;

namespace Api.Contracts.TransferObjects;

internal class QueryArray : IParsable<QueryArray>, IEnumerable<string>
{
    private IReadOnlyList<string> Values { get; init; }
    public QueryArray(IEnumerable<string> values) => Values = [.. values];

    public static bool TryParse(string? s, IFormatProvider? _, out QueryArray result)
    {
        result = new QueryArray([]);
        if (string.IsNullOrWhiteSpace(s)) return true;
        result = new(s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        return true;
    }
    public static QueryArray Parse(string s, IFormatProvider? provider) =>
        TryParse(s, provider, out var r) ? r : throw new FormatException();

    IEnumerator IEnumerable.GetEnumerator() => Values.GetEnumerator();
    public IEnumerator<string> GetEnumerator() => Values.GetEnumerator();
}
