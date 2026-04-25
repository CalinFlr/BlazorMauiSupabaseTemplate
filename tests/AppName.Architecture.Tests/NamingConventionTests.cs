using System.Reflection;
using FluentAssertions;

namespace AppName.Architecture.Tests;

public class NamingConventionTests
{
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;

    [Fact]
    public void Handlers_Should_Have_Descriptive_Prefixed_Names()
    {
        var handlers = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Handler") && t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var handler in handlers)
        {
            handler.Name.Should().NotBe("Handler",
                "Handler must have a prefixed name like CreateOrderHandler");
            handler.Name.Length.Should().BeGreaterThan(10,
                $"{handler.Name} needs a more descriptive name");
        }
    }

    [Fact]
    public void Responses_Should_Be_Records()
    {
        var responses = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Response") && t.IsClass)
            .ToList();

        foreach (var response in responses)
        {
            response.GetMethod("<Clone>$").Should().NotBeNull(
                $"{response.Name} should be a record type");
        }
    }

    [Fact]
    public void Validators_Should_Match_Command_Names()
    {
        var validators = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Validator") && t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var validator in validators)
        {
            var expectedCommand = validator.Name.Replace("Validator", "Command");
            ApplicationAssembly.GetTypes()
                .Should().Contain(t => t.Name == expectedCommand,
                    $"Validator {validator.Name} should have a matching {expectedCommand}");
        }
    }
}
