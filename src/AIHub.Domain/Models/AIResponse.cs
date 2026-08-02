namespace AIHub.Domain.Models;

public sealed class AIResponse
{
    public bool Success { get; init; }
    public string? Response { get; init; }
    public string? ErrorMessage { get; init; }

    public static AIResponse Ok(string response) => new()
    {
        Success = true,
        Response = response
    };

    public static AIResponse Fail(string errorMessage) => new()
    {
        Success = false,
        ErrorMessage = errorMessage
    };
}
