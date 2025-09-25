namespace ScoreService.Infrastructure.DataSources;
using ScoreService.Domain.Interfaces;

public class IbamaApiAdapter : IDataSourceAdapter
{
    private readonly HttpClient _http;
    public IbamaApiAdapter(HttpClient http) => _http = http;
    public string Key => "ibamaApi";

    public async Task<object?> FetchAsync(string clientId, IDictionary<string, object>? args, CancellationToken ct = default)
    {
        var resp = await _http.GetAsync($"/ibama/clients/{clientId}/autuacoes", ct);
        if (!resp.IsSuccessStatusCode)
            return new Dictionary<string, object>{{"totalAutuacoes",0}};
        return await resp.Content.ReadFromJsonAsync<Dictionary<string, object>>(cancellationToken: ct);
    }
}