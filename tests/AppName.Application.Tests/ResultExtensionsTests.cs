using AppName.Application.Common;
using AppName.Domain.Common;
using FluentAssertions;

namespace AppName.Application.Tests;

public class ResultExtensionsTests
{
    [Fact]
    public void Apply_Should_Call_OnSuccess_When_Result_Is_Success()
    {
        var result = Result<int>.Success(42);
        int? captured = null;

        result.Apply(
            onSuccess: value => captured = value,
            onError: _ => throw new Exception("Should not be called"));

        captured.Should().Be(42);
    }

    [Fact]
    public void Apply_Should_Call_OnError_When_Result_Is_Failure()
    {
        var result = Result<int>.Failure("Bad input");
        string? capturedError = null;

        result.Apply(
            onSuccess: _ => throw new Exception("Should not be called"),
            onError: err => capturedError = err);

        capturedError.Should().Be("Bad input");
    }

    [Fact]
    public void Apply_Should_Not_Throw_When_OnError_Is_Null_And_Result_Fails()
    {
        var result = Result<int>.Failure("Error");

        var act = () => result.Apply(
            onSuccess: _ => throw new Exception("Should not be called"));

        act.Should().NotThrow();
    }

    [Fact]
    public void Apply_Should_Work_With_NotFound_Result()
    {
        var result = Result<string>.NotFound("Missing");
        string? capturedError = null;

        result.Apply(
            onSuccess: _ => { },
            onError: err => capturedError = err);

        capturedError.Should().Be("Missing");
    }
}
