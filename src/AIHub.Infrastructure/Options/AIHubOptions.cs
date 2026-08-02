namespace AIHub.Infrastructure.Options;

public sealed class AIHubOptions
{
    public const string SectionName = "AIHub";

    public string DefaultProvider { get; set; } = "OpenAI";

    public Dictionary<string, ProviderOptions> Providers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
