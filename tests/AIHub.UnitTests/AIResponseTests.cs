using AIHub.Domain.Models;

namespace AIHub.UnitTests;

public class AIResponseTests
{
    [Fact]
    public void Ok_Should_Set_Success_And_Response()
    {
        var result = AIResponse.Ok("hello");

        Assert.True(result.Success);
        Assert.Equal("hello", result.Response);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void Fail_Should_Set_ErrorMessage()
    {
        var result = AIResponse.Fail("boom");

        Assert.False(result.Success);
        Assert.Equal("boom", result.ErrorMessage);
        Assert.Null(result.Response);
    }
}
