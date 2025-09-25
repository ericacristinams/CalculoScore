namespace ScoreService.Application.Rules;
using ScoreService.Domain.Entities;
using ScoreService.Domain.Enums;
using ScoreService.Domain.Interfaces;

public class EnvironmentalAutuacoesRule : IRule
{
    private readonly IDataSourceRouter _router;
    public string Key => "env.autuacoes.ibama";
    public string Name => "Autuações IBAMA";
    public RuleCategory Category => RuleCategory.Ambiental;
    public int MaxDebitPoints => 20;

    public EnvironmentalAutuacoesRule(IDataSourceRouter router) => _router = router;

    public async Task<RuleResult> EvaluateAsync(RuleInput input, CancellationToken ct = default)
    {
        var args = new Dictionary<string, object>{{"type","ibama"}};
        if (input.Extras is not null)
            foreach (var kv in input.Extras) args[kv.Key] = kv.Value!;

        var raw = await _router.FetchAsync(Key, input.ClientId, args, ct);
        var total = raw is IDictionary<string, object> map && map.TryGetValue("totalAutuacoes", out var v) ? Convert.ToInt32(v) : 0;
        var debit = total >= 5 ? 8 : total >= 1 ? 4 : 0;
        return new RuleResult(Key, Name, Category, debit>0, Math.Min(debit, MaxDebitPoints), $"{total} autuações IBAMA", raw);
    }

    public IEnumerable<RuleScenario> DescribeScenarios() => new []{
        new RuleScenario("S1","Sem autuações","Dado cliente sem autuações", new{ totalAutuacoes=0 },"Não debitar",0),
        new RuleScenario("S2","1 a 4 autuações","Dado cliente com 3 autuações", new{ totalAutuacoes=3 },"Debitar 4",4),
        new RuleScenario("S3","5+ autuações","Dado cliente com 5 autuações", new{ totalAutuacoes=5 },"Debitar 8",8)
    };
}