namespace ScoreService.Domain.Entities;
using ScoreService.Domain.Enums;

public record RuleResult(
    string RuleKey,
    string RuleName,
    RuleCategory Category,
    bool Applied,
    int DebitPoints,
    string Evidence,
    object? RawData
);