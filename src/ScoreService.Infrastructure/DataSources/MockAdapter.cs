namespace ScoreService.Infrastructure.DataSources;
using ScoreService.Domain.Interfaces;

public class MockAdapter : IDataSourceAdapter
{
    public string Key => "mock";

    public Task<object?> FetchAsync(string clientId, IDictionary<string, object>? args, CancellationToken ct = default)
    {
        args ??= new Dictionary<string, object>();

        // Regra IBAMA (env.autuacoes.ibama): permitir especificar "mock:totalAutuacoes"
        if (args.TryGetValue("type", out var t) && t?.ToString() == "ibama")
        {
            int total = 0;
            if (args.TryGetValue("mock:totalAutuacoes", out var mv) && int.TryParse(mv?.ToString(), out var parsed))
                total = parsed;
            return Task.FromResult<object?>(new Dictionary<string, object> { { "totalAutuacoes", total } });
        }

        // Regra Flood (clima.regiao.risco_inundacao): permitir "mock:floodRisk"
        if (args.ContainsKey("region"))
        {
            string risk = "baixo";
            if (args.TryGetValue("mock:floodRisk", out var rv) && rv is not null)
                risk = rv.ToString()!;
            return Task.FromResult<object?>(new Dictionary<string, object> { { "floodRisk", risk } });
        }

        // Retorno genérico (pode ser extendido por outras regras)
        if (args.TryGetValue("mock:payload", out var payload))
            return Task.FromResult<object?>(payload);

        return Task.FromResult<object?>(new Dictionary<string, object>());
    }
}