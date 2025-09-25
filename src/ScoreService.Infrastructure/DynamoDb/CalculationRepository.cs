namespace ScoreService.Infrastructure.DynamoDb;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using ScoreService.Domain.Entities;

public class CalculationRepository : ICalculationRepository
{
    private readonly DynamoDBContext _ctx;
    private const string TABLE = "ScoreCalculations";
    private const string GSI1 = "GSI1"; // PK: ClientId, SK: CreatedAt desc

    public CalculationRepository(DynamoContext dctx) => _ctx = dctx.Context;

    public Task SaveAsync(CalculationRecord record, CancellationToken ct = default)
        => _ctx.SaveAsync(record, new DynamoDBOperationConfig{ OverrideTableName = TABLE }, ct);

    public Task<CalculationRecord?> GetAsync(string calculationId, CancellationToken ct = default)
        => _ctx.LoadAsync<CalculationRecord>(calculationId, new DynamoDBOperationConfig{ OverrideTableName = TABLE }, ct);

    public async Task<IReadOnlyList<CalculationRecord>> ListByClientAsync(string clientId, int limit = 20, CancellationToken ct = default)
    {
        var query = _ctx.FromQueryAsync<CalculationRecord>(new QueryOperationConfig{
            IndexName = GSI1,
            KeyExpression = new Expression{
                ExpressionStatement = "ClientId = :cid",
                ExpressionAttributeValues = new Dictionary<string, DynamoDBEntry>{{":cid", clientId}}
            },
            BackwardSearch = true,
            Limit = limit
        }, new DynamoDBOperationConfig{ OverrideTableName = TABLE });
        return await query.GetRemainingAsync(ct);
    }
}