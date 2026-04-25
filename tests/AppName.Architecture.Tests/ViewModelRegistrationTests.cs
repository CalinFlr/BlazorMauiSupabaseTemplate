using System.Reflection;
using FluentAssertions;

namespace AppName.Architecture.Tests;

public class ViewModelRegistrationTests
{
    private static readonly Assembly UiAssembly = typeof(UI.Layouts.MainLayout).Assembly;

    private static readonly string SrcPath = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src"));

    [Fact]
    public void All_ViewModels_Should_Be_Registered_In_MauiProgram()
    {
        var mauiProgramPath = Path.Combine(SrcPath, "AppName.Maui", "MauiProgram.cs");
        if (!File.Exists(mauiProgramPath))
        {
            return;
        }

        var viewModels = GetViewModelNames();
        var mauiContent = File.ReadAllText(mauiProgramPath);

        foreach (var vm in viewModels)
        {
            mauiContent.Should().Contain(vm,
                $"ViewModel {vm} should be registered in MauiProgram.cs");
        }
    }

    [Fact]
    public void All_ViewModels_Should_Be_Registered_In_WebProgram()
    {
        var webProgramPath = Path.Combine(SrcPath, "AppName.Web", "Program.cs");
        if (!File.Exists(webProgramPath))
        {
            return;
        }

        var viewModels = GetViewModelNames();
        var webContent = File.ReadAllText(webProgramPath);

        foreach (var vm in viewModels)
        {
            webContent.Should().Contain(vm,
                $"ViewModel {vm} should be registered in Web Program.cs");
        }
    }

    [Fact]
    public void ViewModel_Registration_Should_Be_Identical_In_Both_Hosts()
    {
        var mauiProgramPath = Path.Combine(SrcPath, "AppName.Maui", "MauiProgram.cs");
        var webProgramPath = Path.Combine(SrcPath, "AppName.Web", "Program.cs");
        if (!File.Exists(mauiProgramPath) || !File.Exists(webProgramPath))
        {
            return;
        }

        var viewModels = GetViewModelNames();
        var mauiContent = File.ReadAllText(mauiProgramPath);
        var webContent = File.ReadAllText(webProgramPath);

        var inMauiOnly = viewModels.Where(vm => mauiContent.Contains(vm) && !webContent.Contains(vm)).ToList();
        var inWebOnly = viewModels.Where(vm => !mauiContent.Contains(vm) && webContent.Contains(vm)).ToList();

        inMauiOnly.Should().BeEmpty(
            $"ViewModels registered in MAUI but NOT in Web:\n{string.Join("\n", inMauiOnly)}");
        inWebOnly.Should().BeEmpty(
            $"ViewModels registered in Web but NOT in MAUI:\n{string.Join("\n", inWebOnly)}");
    }

    private static List<string> GetViewModelNames()
    {
        return UiAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("ViewModel") && t.IsClass && !t.IsAbstract)
            .Select(t => t.Name)
            .ToList();
    }
}
