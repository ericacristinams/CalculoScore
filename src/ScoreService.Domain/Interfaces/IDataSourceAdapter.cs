namespace ScoreService.Domain.Interfaces;

public interface IDataSourceAdapter
{
    string Key { get; }
    Task<object?> FetchAsync(string clientId, IDictionary<string, object>? args, CancellationToken ct = default);
}