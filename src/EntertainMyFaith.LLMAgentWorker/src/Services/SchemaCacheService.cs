namespace Worker.Services;

public class SchemaCacheService
{
    private readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(30) };
    private string? _cache {get; set;}
    public DateTime LastUpdated {get; private set;} = DateTime.MinValue;

    public async Task<string> GetSchemaAsync(string schemeUrl) 
        => _cache is not null && LastUpdated > DateTime.Now.AddHours(-1) ? _cache : await RefreshSchemeAsync(schemeUrl);

    public async Task<string> RefreshSchemeAsync(string schemaUrl)
    {
        _cache = await _httpClient.GetStringAsync(schemaUrl);
        LastUpdated = DateTime.Now;
        return _cache;
    }
}
