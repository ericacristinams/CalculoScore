namespace ScoreService.Infrastructure.DataSources;
using ScoreService.Domain.Interfaces;

public class MeshAdapter : IDataSourceAdapter
{
    private readonly HttpClient _http;
    public MeshAdapter(HttpClient http) => _http = http;
    public string Key => "mesh";

    public async Task<object?> FetchAsync(string clientId, IDictionary<string, object>? args, CancellationToken ct = default)
    {
        var region = args?.GetValueOrDefault("region")?.ToString();
        var resp = await _http.GetAsync($"/mesh/regions/{region}/risk?clientId={clientId}", ct);
        if (!resp.IsSuccessStatusCode)
            return new Dictionary<string, object>{{"floodRisk","baixo"}};
        return await resp.Content.ReadFromJsonAsync<Dictionary<string, object>>(cancellationToken: ct);
    }
}