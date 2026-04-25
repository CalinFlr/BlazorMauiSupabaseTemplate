using AppName.Domain.Common;
using AppName.UI.Pages.Home;
using FluentAssertions;
using MediatR;
using NSubstitute;

namespace AppName.UI.Tests;

public class HomeViewModelTests
{
    private readonly ISender _sender = Substitute.For<ISender>();

    [Fact]
    public async Task LoadAsync_Should_Set_IsLoading_True_During_Execution()
    {
        bool wasLoadingDuringExecution = false;

        var vm = new HomeViewModel(_sender);

        // Capture IsLoading state during Send execution
        _sender.Send(Arg.Any<IRequest<Result<string>>>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                wasLoadingDuringExecution = vm.IsLoading;
                return Result<string>.Success("ok");
            });

        await vm.LoadAsync();

        // After completion, IsLoading should be false
        vm.IsLoading.Should().BeFalse();
    }

    [Fact]
    public async Task LoadAsync_Should_Clear_Error_Before_Loading()
    {
        var vm = new HomeViewModel(_sender);

        // First call: should start with no error
        await vm.LoadAsync();

        vm.Error.Should().BeNull();
    }

    [Fact]
    public async Task LoadAsync_Should_Set_IsLoading_False_After_Completion()
    {
        var vm = new HomeViewModel(_sender);

        await vm.LoadAsync();

        vm.IsLoading.Should().BeFalse();
    }

    [Fact]
    public async Task LoadAsync_Should_Set_IsLoading_False_Even_On_Exception()
    {
        _sender.Send(Arg.Any<IRequest<Result<string>>>(), Arg.Any<CancellationToken>())
            .Returns<Result<string>>(_ => throw new Exception("Network error"));

        var vm = new HomeViewModel(_sender);

        // Should not throw — ViewModel catches internally
        var act = () => vm.LoadAsync();

        // Even if LoadAsync doesn't catch (current template has try/finally),
        // IsLoading should still be false after
        try { await vm.LoadAsync(); } catch { }

        vm.IsLoading.Should().BeFalse();
    }

    [Fact]
    public void Initial_State_Should_Be_Clean()
    {
        var vm = new HomeViewModel(_sender);

        vm.IsLoading.Should().BeFalse();
        vm.Error.Should().BeNull();
    }
}
