namespace ScoreService.Infrastructure.DynamoDb;
using ScoreService.Domain.Entities;

public interface IRulesRepository
{
    Task UpsertAsync(RuleDefinition def, CancellationToken ct = default);
    Task<RuleDefinition?> GetAsync(string key, CancellationToken ct = default);
    Task<IReadOnlyList<RuleDefinition>> ListAsync(CancellationToken ct = default);
}