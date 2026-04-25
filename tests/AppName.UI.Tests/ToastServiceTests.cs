using AppName.UI.Services;
using FluentAssertions;

namespace AppName.UI.Tests;

public class ToastServiceTests
{
    [Fact]
    public void Show_Should_Raise_OnShow_Event()
    {
        var service = new ToastService();
        string? capturedMessage = null;
        ToastType? capturedType = null;

        service.OnShow += (msg, type) =>
        {
            capturedMessage = msg;
            capturedType = type;
        };

        service.Show("Hello", ToastType.Info);

        capturedMessage.Should().Be("Hello");
        capturedType.Should().Be(ToastType.Info);
    }

    [Fact]
    public void Success_Should_Use_Success_Type()
    {
        var service = new ToastService();
        ToastType? capturedType = null;

        service.OnShow += (_, type) => capturedType = type;
        service.Success("Done");

        capturedType.Should().Be(ToastType.Success);
    }

    [Fact]
    public void Error_Should_Use_Error_Type()
    {
        var service = new ToastService();
        ToastType? capturedType = null;

        service.OnShow += (_, type) => capturedType = type;
        service.Error("Failed");

        capturedType.Should().Be(ToastType.Error);
    }

    [Fact]
    public void Warning_Should_Use_Warning_Type()
    {
        var service = new ToastService();
        ToastType? capturedType = null;

        service.OnShow += (_, type) => capturedType = type;
        service.Warning("Careful");

        capturedType.Should().Be(ToastType.Warning);
    }

    [Fact]
    public void Show_Should_Not_Throw_When_No_Subscribers()
    {
        var service = new ToastService();

        var act = () => service.Show("Hello");

        act.Should().NotThrow();
    }
}
