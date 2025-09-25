namespace ScoreService.Domain.Entities;

public record CalculationRequest(
    string ClientId,
    IReadOnlyList<string>? IncludeRules = null,
    IDictionary<string, object>? Context = null
);