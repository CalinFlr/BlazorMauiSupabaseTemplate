using System.Reflection;
using FluentAssertions;

namespace AppName.Architecture.Tests;

public class ExtendedConventionTests
{
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Infrastructure.DependencyInjection).Assembly;

    [Fact]
    public void Data_Interfaces_Should_Require_CancellationToken_On_All_Methods()
    {
        var dataInterfaces = ApplicationAssembly.GetTypes()
            .Where(t => t.IsInterface && t.Name.StartsWith("I", StringComparison.Ordinal) && t.Name.EndsWith("Data", StringComparison.Ordinal))
            .ToList();

        var violations = new List<string>();

        foreach (var iface in dataInterfaces)
        {
            foreach (var method in iface.GetMethods())
            {
                var hasCancellationToken = method.GetParameters().Any(p => p.ParameterType == typeof(CancellationToken));
                if (!hasCancellationToken)
                {
                    violations.Add($"{iface.FullName}.{method.Name}");
                }
            }
        }

        violations.Should().BeEmpty("All data interface methods should accept CancellationToken for propagation.");
    }

    [Fact]
    public void Infrastructure_Mapper_Classes_Should_Be_Static()
    {
        var mapperTypes = InfrastructureAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsNested && (t.Name.EndsWith("Mapper", StringComparison.Ordinal) || t.Name.EndsWith("Mappers", StringComparison.Ordinal)))
            .Where(t => t.Namespace is not null && t.Namespace.Contains("Supabase.DataServices", StringComparison.Ordinal))
            .ToList();

        var violations = mapperTypes
            .Where(t => !(t.IsAbstract && t.IsSealed))
            .Select(t => t.FullName ?? t.Name)
            .ToList();

        violations.Should().BeEmpty("Mapper classes in Infrastructure should be declared static.");
    }
}
