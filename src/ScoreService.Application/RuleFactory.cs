namespace ScoreService.Application;
using ScoreService.Domain.Interfaces;

public class RuleFactory : IRuleFactory
{
    private readonly IServiceProvider _provider;
    private readonly Dictionary<string, Type> _registry = new();

    public RuleFactory(IServiceProvider provider, IEnumerable<IRule> rules)
    {
        _provider = provider;
        foreach (var r in rules) _registry[r.Key] = r.GetType();
    }

    public IEnumerable<string> RegisteredKeys => _registry.Keys;

    public IRule Resolve(string key)
    {
        if (!_registry.TryGetValue(key, out var type))
            throw new KeyNotFoundException($"Rule '{key}' não registrada.");
        return (IRule)_provider.GetRequiredService(type);
    }
}