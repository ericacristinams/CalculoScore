namespace ScoreService.Application;
using Microsoft.Extensions.Options;
using ScoreService.Domain.Interfaces;

public class DataSourceRouter : IDataSourceRouter
{
    private readonly IReadOnlyDictionary<string, IDataSourceAdapter> _adapters;
    private readonly IOptionsMonitor<RuleSourceMapOptions> _options;

    public DataSourceRouter(IEnumerable<IDataSourceAdapter> adapters, IOptionsMonitor<RuleSourceMapOptions> options)
    {
        _adapters = adapters.ToDictionary(a => a.Key, a => a, StringComparer.OrdinalIgnoreCase);
        _options = options;
    }

    public object? TryGetOverride(string ruleKey, IDictionary<string, object>? context)
    {
        var k = $"overrideSource:{ruleKey}";
        if (context != null && context.TryGetValue(k, out var v)) return v;
        return null;
    }

    public async Task<object?> FetchAsync(string ruleKey, string clientId, IDictionary<string, object>? args, CancellationToken ct = default)
    {
        var cfg = _options.CurrentValue;
        var sourceKey = TryGetOverride(ruleKey, args)?.ToString();
        if (string.IsNullOrWhiteSpace(sourceKey))
        {
            if (!cfg.RuleToAdapter.TryGetValue(ruleKey, out var configured))
                throw new InvalidOperationException($"Nenhum adapter configurado para a regra '{ruleKey}'.");
            sourceKey = configured;
        }
        if (!_adapters.TryGetValue(sourceKey!, out var adapter))
            throw new KeyNotFoundException($"Adapter '{sourceKey}' não registrado.");
        return await adapter.FetchAsync(clientId, args, ct);
    }
}

public class RuleSourceMapOptions
{
    public Dictionary<string, string> RuleToAdapter { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}