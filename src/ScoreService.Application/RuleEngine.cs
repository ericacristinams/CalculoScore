namespace ScoreService.Application;
using ScoreService.Domain.Entities;
using ScoreService.Domain.Interfaces;

public class RuleEngine
{
    private const int BASE_SCORE = 100;
    private readonly IRuleFactory _factory;
    public RuleEngine(IRuleFactory factory) => _factory = factory;

    public async Task<CalculationRecord> CalculateAsync(CalculationRequest req, CancellationToken ct = default)
    {
        var keys = (req.IncludeRules is { Count: > 0 }) ? req.IncludeRules : _factory.RegisteredKeys;
        var results = new List<RuleResult>();

        foreach (var key in keys!)
        {
            var rule = _factory.Resolve(key);
            var input = new RuleInput(req.ClientId, req.Context?.GetValueOrDefault("region")?.ToString(), req.Context);
            var res = await rule.EvaluateAsync(input, ct);
            results.Add(res);
        }

        var totalDebit = results.Where(r => r.Applied).Sum(r => r.DebitPoints);
        var final = Math.Max(0, BASE_SCORE - totalDebit);

        return new CalculationRecord(
            CalculationId: Guid.NewGuid().ToString("N"),
            ClientId: req.ClientId,
            CreatedAt: DateTimeOffset.UtcNow,
            BaseScore: BASE_SCORE,
            FinalScore: final,
            RuleResults: results,
            Context: req.Context
        );
    }
}