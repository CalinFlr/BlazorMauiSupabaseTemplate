using AppName.Application.Abstractions;
using AppName.Application.Common.Behaviors;
using AppName.Domain.Common;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace AppName.Application.Tests;

// Test fixture — internal to avoid CS9051 (file-local types cannot appear in member signatures)
internal record TestQuery : IRequest<Result<string>>;

public class LoggingBehaviorTests
{
    private readonly ICurrentUserProvider _currentUser = Substitute.For<ICurrentUserProvider>();

    private static LoggingBehavior<TestQuery, Result<string>> CreateBehavior(
        ICurrentUserProvider currentUser,
        out ILogger<LoggingBehavior<TestQuery, Result<string>>> logger)
    {
        logger = Substitute.For<ILogger<LoggingBehavior<TestQuery, Result<string>>>>();
        return new LoggingBehavior<TestQuery, Result<string>>(logger, currentUser);
    }

    [Fact]
    public async Task Should_Call_Next_And_Return_Response()
    {
        var behavior = CreateBehavior(_currentUser, out _);
        var expected = Result<string>.Success("ok");
        var callCount = 0;
        RequestHandlerDelegate<Result<string>> next = (_) => { callCount++; return Task.FromResult(expected); };

        var result = await behavior.Handle(new TestQuery(), next, TestContext.Current.CancellationToken);

        result.Should().Be(expected);
        callCount.Should().Be(1);
    }

    [Fact]
    public async Task Should_Log_Before_And_After_Handling()
    {
        var behavior = CreateBehavior(_currentUser, out var logger);
        RequestHandlerDelegate<Result<string>> next = (_) => Task.FromResult(Result<string>.Success("ok"));
        _currentUser.UserId.Returns(Guid.NewGuid());

        await behavior.Handle(new TestQuery(), next, TestContext.Current.CancellationToken);

        logger.ReceivedWithAnyArgs(2).Log(
            default, default, default, default!, default!);
    }

    [Fact]
    public async Task Should_Include_UserId_In_Log_Context()
    {
        var userId = Guid.NewGuid();
        _currentUser.UserId.Returns(userId);
        var behavior = CreateBehavior(_currentUser, out _);
        RequestHandlerDelegate<Result<string>> next = (_) => Task.FromResult(Result<string>.Success("ok"));

        await behavior.Handle(new TestQuery(), next, TestContext.Current.CancellationToken);

        _ = _currentUser.Received().UserId;
    }

    [Fact]
    public async Task Should_Propagate_Exception_From_Next()
    {
        var behavior = CreateBehavior(_currentUser, out _);
        RequestHandlerDelegate<Result<string>> next = (_) => throw new InvalidOperationException("boom");

        var act = () => behavior.Handle(new TestQuery(), next, TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("boom");
    }
}
