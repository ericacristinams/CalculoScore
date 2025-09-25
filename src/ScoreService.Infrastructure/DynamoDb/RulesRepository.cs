namespace ScoreService.Infrastructure.DynamoDb;
using Amazon.DynamoDBv2.DataModel;
using ScoreService.Domain.Entities;

public class RulesRepository : IRulesRepository
{
    private readonly DynamoDBContext _ctx;
    private const string TABLE = "ScoreRules";

    public RulesRepository(DynamoContext dctx) => _ctx = dctx.Context;

    public Task UpsertAsync(RuleDefinition def, CancellationToken ct = default)
        => _ctx.SaveAsync(def, new DynamoDBOperationConfig{ OverrideTableName = TABLE }, ct);

    public Task<RuleDefinition?> GetAsync(string key, CancellationToken ct = default)
        => _ctx.LoadAsync<RuleDefinition>(key, new DynamoDBOperationConfig{ OverrideTableName = TABLE }, ct);

    public async Task<IReadOnlyList<RuleDefinition>> ListAsync(CancellationToken ct = default)
    {
        var scan = _ctx.FromScanAsync<RuleDefinition>(new Amazon.DynamoDBv2.DocumentModel.ScanOperationConfig(), new DynamoDBOperationConfig{ OverrideTableName = TABLE });
        return await scan.GetRemainingAsync(ct);
    }
}