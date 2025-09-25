namespace ScoreService.Domain.Entities;

public record RuleScenario(
    string ScenarioId,
    string Title,
    string Given,
    object Input,
    string ExpectedBehavior,
    int? ExpectedDebit
);