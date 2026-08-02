using AIHub.Domain.Models;

namespace AIHub.Domain.Providers;

/// <summary>
/// Contract for AI model providers (OpenAI, Gemini, Claude, Ollama, etc.).
/// Implementations live in Infrastructure and are resolved without changing controllers.
/// </summary>
public interface IModelProvider
{
    /// <summary>
    /// Unique provider name used for resolution (e.g. "OpenAI", "Gemini").
    /// </summary>
    string Name { get; }

    Task<AIResponse> GenerateAsync(AIRequest request, CancellationToken cancellationToken = default);
}
