namespace ScoreService.Application.Rules;
using ScoreService.Domain.Entities;
using ScoreService.Domain.Enums;
using ScoreService.Domain.Interfaces;

public class FloodRiskRegionRule : IRule
{
    private readonly IDataSourceRouter _router;
    public string Key => "clima.regiao.risco_inundacao";
    public string Name => "Risco de inundação por região";
    public RuleCategory Category => RuleCategory.Climatico;
    public int MaxDebitPoints => 20;

    public FloodRiskRegionRule(IDataSourceRouter router) => _router = router;

    public async Task<RuleResult> EvaluateAsync(RuleInput input, CancellationToken ct = default)
    {
        var args = new Dictionary<string, object>{{"region", input.Region ?? string.Empty}};
        if (input.Extras is not null)
            foreach (var kv in input.Extras) args[kv.Key] = kv.Value!;

        var raw = await _router.FetchAsync(Key, input.ClientId, args, ct);
        var risk = (raw as IDictionary<string, object>)?.GetValueOrDefault("floodRisk")?.ToString() ?? "baixo";
        var debit = risk switch { "alto" => 10, "medio" => 5, _ => 0 };
        return new RuleResult(Key, Name, Category, debit>0, Math.Min(debit, MaxDebitPoints), $"Risco {risk}", raw);
    }

    public IEnumerable<RuleScenario> DescribeScenarios() => new []{
        new RuleScenario("S1","Risco baixo","Região com risco baixo", new{ floodRisk="baixo" },"Não debitar",0),
        new RuleScenario("S2","Risco médio","Região com risco médio", new{ floodRisk="medio" },"Debitar 5",5),
        new RuleScenario("S3","Risco alto","Região com risco alto", new{ floodRisk="alto" },"Debitar 10",10)
    };
}