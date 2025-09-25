namespace ScoreService.Infrastructure.DynamoDb;
using ScoreService.Domain.Entities;

public interface ICalculationRepository
{
    Task SaveAsync(CalculationRecord record, CancellationToken ct = default);
    Task<CalculationRecord?> GetAsync(string calculationId, CancellationToken ct = default);
    Task<IReadOnlyList<CalculationRecord>> ListByClientAsync(string clientId, int limit = 20, CancellationToken ct = default);
}