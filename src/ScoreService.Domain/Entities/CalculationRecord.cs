namespace ScoreService.Domain.Entities;
using Amazon.DynamoDBv2.DataModel;

[DynamoDBTable("ScoreCalculations")]
public record CalculationRecord(
    [property: DynamoDBHashKey] string CalculationId,
    [property: DynamoDBGlobalSecondaryIndexHashKey("GSI1")] string ClientId,
    DateTimeOffset CreatedAt,
    int BaseScore,
    int FinalScore,
    IReadOnlyList<RuleResult> RuleResults,
    IDictionary<string, object>? Context
);