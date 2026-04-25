using System.Reflection;
using AppName.Domain.Common;
using FluentAssertions;
using NetArchTest.Rules;

namespace AppName.Architecture.Tests;

public class LayerDependencyTests
{
    private static readonly Assembly DomainAssembly = typeof(Entity).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly UiAssembly = typeof(UI.Layouts.MainLayout).Assembly;

    [Fact]
    public void Domain_Should_Not_Reference_Any_Project()
    {
        Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "AppName.Application",
                "AppName.Infrastructure",
                "AppName.UI",
                "AppName.Maui",
                "AppName.Web")
            .GetResult()
            .IsSuccessful
            .Should().BeTrue();
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure_Or_UI()
    {
        Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "AppName.Infrastructure",
                "AppName.UI",
                "AppName.Maui",
                "AppName.Web")
            .GetResult()
            .IsSuccessful
            .Should().BeTrue();
    }

    [Fact]
    public void UI_Should_Not_Reference_Infrastructure()
    {
        Types.InAssembly(UiAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "AppName.Infrastructure",
                "AppName.Maui",
                "AppName.Web")
            .GetResult()
            .IsSuccessful
            .Should().BeTrue();
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_UI()
    {
        Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "AppName.UI",
                "AppName.Maui",
                "AppName.Web")
            .GetResult()
            .IsSuccessful
            .Should().BeTrue();
    }
}
