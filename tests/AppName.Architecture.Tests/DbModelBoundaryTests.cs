using System.Reflection;
using AppName.Domain.Common;
using FluentAssertions;

namespace AppName.Architecture.Tests;

public class DbModelBoundaryTests
{
    private static readonly Assembly DomainAssembly = typeof(Entity).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;
    private static readonly Assembly UiAssembly = typeof(UI.Layouts.MainLayout).Assembly;

    [Fact]
    public void DbModels_Should_Not_Exist_In_Domain()
    {
        var violations = DomainAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("DbModel"))
            .Select(t => t.FullName)
            .ToList();

        violations.Should().BeEmpty(
            $"DbModel classes found in Domain (must be in Infrastructure only):\n{string.Join("\n", violations)}");
    }

    [Fact]
    public void DbModels_Should_Not_Exist_In_Application()
    {
        var violations = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("DbModel"))
            .Select(t => t.FullName)
            .ToList();

        violations.Should().BeEmpty(
            $"DbModel classes found in Application (must be in Infrastructure only):\n{string.Join("\n", violations)}");
    }

    [Fact]
    public void DbModels_Should_Not_Exist_In_UI()
    {
        var violations = UiAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("DbModel"))
            .Select(t => t.FullName)
            .ToList();

        violations.Should().BeEmpty(
            $"DbModel classes found in UI (must be in Infrastructure only):\n{string.Join("\n", violations)}");
    }
}
