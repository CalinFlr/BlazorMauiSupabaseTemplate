using System.Reflection;
using FluentAssertions;
using Microsoft.AspNetCore.Components;

namespace AppName.Architecture.Tests;

public class PageViewModelPairingTests
{
    private static readonly Assembly UiAssembly = typeof(UI.Layouts.MainLayout).Assembly;

    [Fact]
    public void Each_Page_Should_Have_A_ViewModel()
    {
        var pageTypes = UiAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Page")
                && t.IsClass
                && t.IsSubclassOf(typeof(ComponentBase)))
            .ToList();

        var viewModelTypes = UiAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("ViewModel") && t.IsClass && !t.IsAbstract)
            .Select(t => t.Name)
            .ToHashSet();

        foreach (var page in pageTypes)
        {
            // StoriesPage → StoriesViewModel
            var expectedVm = page.Name.Replace("Page", "ViewModel");
            viewModelTypes.Should().Contain(expectedVm,
                $"Page {page.Name} should have a matching {expectedVm}");
        }
    }

    [Fact]
    public void Each_Page_Should_Inject_Its_ViewModel()
    {
        var pageTypes = UiAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Page")
                && t.IsClass
                && t.IsSubclassOf(typeof(ComponentBase)))
            .ToList();

        foreach (var page in pageTypes)
        {
            var expectedVmName = page.Name.Replace("Page", "ViewModel");

            var injectedProperties = page
                .GetProperties(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetCustomAttribute<InjectAttribute>() is not null)
                .ToList();

            injectedProperties.Should().Contain(
                p => p.PropertyType.Name == expectedVmName,
                $"Page {page.Name} should [Inject] {expectedVmName}");
        }
    }

    [Fact]
    public void ViewModels_Should_Not_Be_Static()
    {
        var viewModels = UiAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("ViewModel") && t.IsClass)
            .ToList();

        foreach (var vm in viewModels)
        {
            vm.IsAbstract.Should().BeFalse($"{vm.Name} should not be abstract");
            vm.IsSealed.Should().BeFalse($"{vm.Name} should not be sealed");
        }
    }
}
