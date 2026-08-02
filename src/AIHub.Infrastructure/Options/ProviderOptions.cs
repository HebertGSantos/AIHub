namespace AIHub.Infrastructure.Options;

public sealed class ProviderOptions
{
    public bool Enabled { get; set; }
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; }
}
