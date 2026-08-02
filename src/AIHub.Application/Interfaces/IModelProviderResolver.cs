using AIHub.Domain.Providers;

namespace AIHub.Application.Interfaces;

/// <summary>
/// Resolves an <see cref="IModelProvider"/> by name so the API layer
/// never depends on concrete provider implementations.
/// </summary>
public interface IModelProviderResolver
{
    IModelProvider Resolve(string providerName);
    IReadOnlyCollection<string> GetAvailableProviders();
}
