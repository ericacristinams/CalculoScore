namespace ScoreService.Domain.Interfaces;
using ScoreService.Domain.Entities;
using ScoreService.Domain.Enums;

public interface IRule
{
    string Key { get; }
    string Name { get; }
    RuleCategory Category { get; }
    int MaxDebitPoints { get; }
    Task<RuleResult> EvaluateAsync(RuleInput input, CancellationToken ct = default);
    IEnumerable<ScoreService.Domain.Entities.RuleScenario> DescribeScenarios();
}