namespace ScoreService.Domain.Interfaces;

public interface IRuleFactory
{
    IEnumerable<string> RegisteredKeys { get; }
    IRule Resolve(string key);
}