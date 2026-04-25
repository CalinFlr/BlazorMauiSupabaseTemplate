using AppName.UI.Services;
using FluentAssertions;

namespace AppName.UI.Tests;

public class ThemeServiceTests
{
    [Fact]
    public void Initial_State_Should_Be_Light_Mode()
    {
        var service = new ThemeService();

        service.IsDarkMode.Should().BeFalse();
    }

    [Fact]
    public void ToggleTheme_Should_Switch_To_Dark()
    {
        var service = new ThemeService();

        service.ToggleTheme();

        service.IsDarkMode.Should().BeTrue();
    }

    [Fact]
    public void ToggleTheme_Twice_Should_Return_To_Light()
    {
        var service = new ThemeService();

        service.ToggleTheme();
        service.ToggleTheme();

        service.IsDarkMode.Should().BeFalse();
    }

    [Fact]
    public void SetDarkMode_Should_Set_Explicitly()
    {
        var service = new ThemeService();

        service.SetDarkMode(true);
        service.IsDarkMode.Should().BeTrue();

        service.SetDarkMode(false);
        service.IsDarkMode.Should().BeFalse();
    }

    [Fact]
    public void ToggleTheme_Should_Raise_OnChange()
    {
        var service = new ThemeService();
        bool eventRaised = false;

        service.OnChange += () => eventRaised = true;
        service.ToggleTheme();

        eventRaised.Should().BeTrue();
    }

    [Fact]
    public void SetDarkMode_Should_Raise_OnChange()
    {
        var service = new ThemeService();
        int eventCount = 0;

        service.OnChange += () => eventCount++;
        service.SetDarkMode(true);
        service.SetDarkMode(false);

        eventCount.Should().Be(2);
    }
}
