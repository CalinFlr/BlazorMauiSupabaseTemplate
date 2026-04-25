using System.Reflection;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Components;

namespace AppName.Architecture.Tests;

public class ViewModelConventionTests
{
    private static readonly Assembly UiAssembly = typeof(UI.Layouts.MainLayout).Assembly;

    [Fact]
    public void Pages_Should_Not_Inject_ISender_Directly()
    {
        var pageTypes = UiAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Page")
                && t.IsClass
                && t.IsSubclassOf(typeof(ComponentBase)));

        foreach (var page in pageTypes)
        {
            var injectedProperties = page
                .GetProperties(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetCustomAttribute<InjectAttribute>() is not null);

            injectedProperties.Should().NotContain(
                p => p.PropertyType == typeof(ISender),
                $"{page.Name} should inject a ViewModel, not ISender directly");
        }
    }

    [Fact]
    public void Shared_Components_Should_Not_Inject_Services()
    {
        var sharedComponents = UiAssembly.GetTypes()
            .Where(t => t.Namespace is not null
                && t.Namespace.Contains("Components.Shared")
                && t.IsSubclassOf(typeof(ComponentBase)));

        foreach (var component in sharedComponents)
        {
            var injected = component
                .GetProperties(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetCustomAttribute<InjectAttribute>() is not null
                    && p.PropertyType != typeof(NavigationManager)
                    && p.PropertyType.Namespace != "Microsoft.Extensions.Logging");

            injected.Should().BeEmpty(
                $"{component.Name} is a shared component and should use [Parameter], not [Inject]");
        }
    }
}
