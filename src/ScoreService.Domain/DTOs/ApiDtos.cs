namespace ScoreService.Domain.DTOs;
using ScoreService.Domain.Entities;
using ScoreService.Domain.Enums;

public record UpsertRuleDto(
    string Key,
    string Name,
    RuleCategory Category,
    string Description,
    int MaxDebitPoints,
    bool Enabled,
    IReadOnlyList<RuleScenario> Scenarios
);

public record CalculateDto(
    string ClientId,
    IReadOnlyList<string>? IncludeRules,
    IDictionary<string, object>? Context
);