using System.Reflection;
using AppName.Domain.Common;
using FluentAssertions;

namespace AppName.Architecture.Tests;

public class EnumConventionTests
{
    private static readonly Assembly DomainAssembly = typeof(Entity).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;

    [Fact]
    public void Domain_Enums_Should_Have_Unique_Values()
    {
        AssertEnumsHaveUniqueValues(DomainAssembly, "Domain");
    }

    [Fact]
    public void Application_Enums_Should_Have_Unique_Values()
    {
        AssertEnumsHaveUniqueValues(ApplicationAssembly, "Application");
    }

    [Fact]
    public void Domain_Enums_Should_Start_From_Zero_Or_One()
    {
        var enums = DomainAssembly.GetTypes()
            .Where(t => t.IsEnum)
            .ToList();

        foreach (var enumType in enums)
        {
            var values = Enum.GetValues(enumType);
            if (values.Length == 0)
            {
                continue;
            }

            var minValue = values.Cast<object>().Min(v => Convert.ToInt32(v));
            minValue.Should().BeOneOf(new[] { 0, 1 },
                $"Enum {enumType.Name} should start from 0 or 1, not {minValue}");
        }
    }

    [Fact]
    public void Enum_Values_Should_Not_Have_Gaps_Larger_Than_One()
    {
        // Detects accidentally auto-incremented values or deleted members
        var enums = DomainAssembly.GetTypes()
            .Where(t => t.IsEnum)
            .ToList();

        var violations = new List<string>();

        foreach (var enumType in enums)
        {
            var values = Enum.GetValues(enumType)
                .Cast<object>()
                .Select(v => Convert.ToInt32(v))
                .OrderBy(v => v)
                .ToList();

            for (int i = 1; i < values.Count; i++)
            {
                var gap = values[i] - values[i - 1];
                if (gap > 1)
                {
                    violations.Add(
                        $"{enumType.Name}: gap of {gap} between values {values[i - 1]} and {values[i]} — " +
                        $"was a value deleted? If intentional, document in CONSTITUTION.");
                }
            }
        }

        violations.Should().BeEmpty(
            $"Enums with gaps (possible deleted values):\n{string.Join("\n", violations)}");
    }

    private static void AssertEnumsHaveUniqueValues(Assembly assembly, string layerName)
    {
        var enums = assembly.GetTypes()
            .Where(t => t.IsEnum)
            .ToList();

        var violations = new List<string>();

        foreach (var enumType in enums)
        {
            var values = Enum.GetValues(enumType);
            var intValues = new HashSet<int>();
            var duplicates = new List<int>();

            foreach (var value in values)
            {
                var intValue = Convert.ToInt32(value);
                if (!intValues.Add(intValue))
                {
                    duplicates.Add(intValue);
                }
            }

            if (duplicates.Count > 0)
            {
                violations.Add($"{enumType.Name} has duplicate values: {string.Join(", ", duplicates)}");
            }
        }

        violations.Should().BeEmpty(
            $"{layerName} enums with duplicate values (use explicit int values):\n{string.Join("\n", violations)}");
    }
}
