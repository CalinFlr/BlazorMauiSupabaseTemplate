using System.Reflection;
using FluentAssertions;

namespace AppName.Architecture.Tests;

public class DataInterfaceConventionTests
{
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Infrastructure.DependencyInjection).Assembly;

    [Fact]
    public void Data_Interfaces_Should_Have_Max_Two_Methods()
    {
        var dataInterfaces = ApplicationAssembly.GetTypes()
            .Where(t => t.IsInterface && t.Name.EndsWith("Data"))
            .ToList();

        foreach (var iface in dataInterfaces)
        {
            var methods = iface.GetMethods();
            methods.Length.Should().BeLessThanOrEqualTo(2,
                $"{iface.Name} has {methods.Length} methods — data interfaces should have max 2 (it's a per-handler interface, not a repository)");
        }
    }

    [Fact]
    public void Data_Interfaces_Should_Have_Implementation_In_Infrastructure()
    {
        var dataInterfaces = ApplicationAssembly.GetTypes()
            .Where(t => t.IsInterface && t.Name.EndsWith("Data"))
            .ToList();

        var infraTypes = InfrastructureAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var iface in dataInterfaces)
        {
            infraTypes.Should().Contain(
                impl => iface.IsAssignableFrom(impl),
                $"{iface.Name} has no implementation in Infrastructure");
        }
    }

    [Fact]
    public void Data_Interfaces_Should_Follow_Naming_Convention()
    {
        // Pattern: I{Action}{Entity}Data — e.g., IGetUserStoriesData
        var dataInterfaces = ApplicationAssembly.GetTypes()
            .Where(t => t.IsInterface && t.Name.EndsWith("Data"))
            .ToList();

        foreach (var iface in dataInterfaces)
        {
            iface.Name.Should().StartWith("I",
                $"{iface.Name} should start with 'I'");
            iface.Name.Length.Should().BeGreaterThan(8,
                $"{iface.Name} should have a descriptive name like IGetUserStoriesData");
        }
    }
}
