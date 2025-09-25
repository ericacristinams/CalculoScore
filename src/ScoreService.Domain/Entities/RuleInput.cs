namespace ScoreService.Domain.Entities;

public record RuleInput(
    string ClientId,
    string? Region = null,
    IDictionary<string, object>? Extras = null
);