using AppName.Domain.Common;
using FluentAssertions;

namespace AppName.Domain.Tests;

public class ResultTests
{
    [Fact]
    public void Success_Should_Have_IsSuccess_True()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeNull();
        result.ErrorType.Should().BeNull();
    }

    [Fact]
    public void Failure_Should_Have_IsFailure_True_And_Error_Message()
    {
        var result = Result.Failure("Something went wrong");

        result.IsFailure.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Something went wrong");
        result.ErrorType.Should().Be(ResultErrorType.Validation);
    }

    [Fact]
    public void NotFound_Should_Have_NotFound_ErrorType()
    {
        var result = Result.NotFound("Not found");

        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public void Conflict_Should_Have_Conflict_ErrorType()
    {
        var result = Result.Conflict("Already exists");

        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.Conflict);
    }

    [Fact]
    public void Forbidden_Should_Have_Forbidden_ErrorType()
    {
        var result = Result.Forbidden("Not allowed");

        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.Forbidden);
    }

    [Fact]
    public void Generic_Success_Should_Have_Value()
    {
        var result = Result<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
        result.Error.Should().BeNull();
    }

    [Fact]
    public void Generic_Failure_Should_Have_Null_Value()
    {
        var result = Result<int>.Failure("Error");

        result.IsFailure.Should().BeTrue();
        result.Value.Should().Be(default);
        result.Error.Should().Be("Error");
    }

    [Fact]
    public void Generic_NotFound_Should_Have_NotFound_ErrorType()
    {
        var result = Result<string>.NotFound("Missing");

        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
        result.Value.Should().BeNull();
    }

    [Fact]
    public void Generic_Conflict_Should_Have_Conflict_ErrorType()
    {
        var result = Result<string>.Conflict("Duplicate");

        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.Conflict);
    }
}
