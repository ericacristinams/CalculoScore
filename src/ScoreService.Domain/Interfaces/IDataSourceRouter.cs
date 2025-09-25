namespace ScoreService.Domain.Interfaces;

public interface IDataSourceRouter
{
    object? TryGetOverride(string ruleKey, IDictionary<string, object>? context);
    Task<object?> FetchAsync(string ruleKey, string clientId, IDictionary<string, object>? args, CancellationToken ct = default);
}