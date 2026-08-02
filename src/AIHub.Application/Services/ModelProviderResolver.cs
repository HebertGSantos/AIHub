using AIHub.Application.Interfaces;
using AIHub.Domain.Providers;

namespace AIHub.Application.Services;

public sealed class ModelProviderResolver : IModelProviderResolver
{
    private readonly IReadOnlyDictionary<string, IModelProvider> _providers;

    public ModelProviderResolver(IEnumerable<IModelProvider> providers)
    {
        _providers = providers.ToDictionary(
            provider => provider.Name,
            provider => provider,
            StringComparer.OrdinalIgnoreCase);
    }

    public IModelProvider Resolve(string providerName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(providerName);

        if (_providers.TryGetValue(providerName, out var provider))
        {
            return provider;
        }

        var available = _providers.Count == 0
            ? "none registered yet"
            : string.Join(", ", _providers.Keys);

        throw new InvalidOperationException(
            $"Provider '{providerName}' was not found. Available providers: {available}.");
    }

    public IReadOnlyCollection<string> GetAvailableProviders() =>
        _providers.Keys.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray();
}
