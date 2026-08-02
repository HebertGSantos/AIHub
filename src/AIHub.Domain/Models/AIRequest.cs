namespace AIHub.Domain.Models;

public sealed class AIRequest
{
    public required string Model { get; init; }
    public required string Prompt { get; init; }
}
