using AppName.Application.Common.Behaviors;
using AppName.Application.Common.Exceptions;
using AppName.Domain.Common;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using NSubstitute;

namespace AppName.Application.Tests;

// Test fixtures
file record TestCommand(string Name) : IRequest<Result<string>>;

file class TestCommandValidator : AbstractValidator<TestCommand>
{
    public TestCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
        RuleFor(x => x.Name).MaximumLength(10).WithMessage("Name too long");
    }
}

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Should_Call_Next_When_No_Validators_Exist()
    {
        var behavior = new ValidationBehavior<TestCommand, Result<string>>(
            Enumerable.Empty<IValidator<TestCommand>>());

        var callCount = 0;
        var expectedResult = Result<string>.Success("ok");
        RequestHandlerDelegate<Result<string>> next = (_) => { callCount++; return Task.FromResult(expectedResult); };

        var result = await behavior.Handle(
            new TestCommand("test"), next, TestContext.Current.CancellationToken);

        result.Should().Be(expectedResult);
        callCount.Should().Be(1);
    }

    [Fact]
    public async Task Should_Call_Next_When_Validation_Passes()
    {
        var behavior = new ValidationBehavior<TestCommand, Result<string>>(
            new[] { new TestCommandValidator() });

        var callCount = 0;
        var expectedResult = Result<string>.Success("ok");
        RequestHandlerDelegate<Result<string>> next = (_) => { callCount++; return Task.FromResult(expectedResult); };

        var result = await behavior.Handle(
            new TestCommand("valid"), next, TestContext.Current.CancellationToken);

        result.Should().Be(expectedResult);
        callCount.Should().Be(1);
    }

    [Fact]
    public async Task Should_Throw_ValidationException_When_Validation_Fails()
    {
        var behavior = new ValidationBehavior<TestCommand, Result<string>>(
            new[] { new TestCommandValidator() });

        var callCount = 0;
        RequestHandlerDelegate<Result<string>> next = (_) => { callCount++; return Task.FromResult(Result<string>.Success("ok")); };

        var act = () => behavior.Handle(
            new TestCommand(""), next, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<AppName.Application.Common.Exceptions.ValidationException>()
            .Where(ex => ex.Errors.Values.SelectMany(v => v).Any(e => e == "Name is required"));

        callCount.Should().Be(0);
    }

    [Fact]
    public async Task Should_Throw_ValidationException_With_All_Failures()
    {
        var behavior = new ValidationBehavior<TestCommand, Result<string>>(
            new[] { new TestCommandValidator() });

        RequestHandlerDelegate<Result<string>> next = (_) => Task.FromResult(Result<string>.Success("ok"));

        // Empty name triggers "Name is required"
        var act = () => behavior.Handle(
            new TestCommand(""), next, TestContext.Current.CancellationToken);

        var exception = (await act.Should().ThrowAsync<AppName.Application.Common.Exceptions.ValidationException>()).Which;
        exception.Errors.Should().NotBeEmpty();
    }
}
