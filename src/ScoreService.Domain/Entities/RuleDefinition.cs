namespace ScoreService.Domain.Entities;
using ScoreService.Domain.Enums;

public record RuleDefinition(
    string Key,
    string Name,
    RuleCategory Category,
    string Description,
    int MaxDebitPoints,
    bool Enabled,
    IReadOnlyList<RuleScenario> Scenarios
);