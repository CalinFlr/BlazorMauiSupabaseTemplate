using System.Reflection;
using AppName.Domain.Common;
using FluentAssertions;
using NetArchTest.Rules;

namespace AppName.Architecture.Tests;

public class SupabaseBoundaryTests
{
    private static readonly Assembly DomainAssembly = typeof(Entity).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;
    private static readonly Assembly UiAssembly = typeof(UI.Layouts.MainLayout).Assembly;

    [Fact]
    public void Domain_Should_Not_Reference_Supabase()
    {
        Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny("Supabase", "Postgrest")
            .GetResult()
            .IsSuccessful
            .Should().BeTrue();
    }

    [Fact]
    public void Application_Should_Not_Reference_Supabase()
    {
        Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny("Supabase", "Postgrest")
            .GetResult()
            .IsSuccessful
            .Should().BeTrue();
    }

    [Fact]
    public void UI_Should_Not_Reference_Supabase()
    {
        Types.InAssembly(UiAssembly)
            .ShouldNot()
            .HaveDependencyOnAny("Supabase", "Postgrest")
            .GetResult()
            .IsSuccessful
            .Should().BeTrue();
    }
}
