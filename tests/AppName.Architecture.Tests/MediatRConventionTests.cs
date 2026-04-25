using System.Reflection;
using FluentAssertions;

namespace AppName.Architecture.Tests;

public class MediatRConventionTests
{
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;

    [Fact]
    public void Commands_Should_Be_Records()
    {
        var commands = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Command") && t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var command in commands)
        {
            command.GetMethod("<Clone>$").Should().NotBeNull(
                $"{command.Name} should be a record type, not a class");
        }
    }

    [Fact]
    public void Queries_Should_Be_Records()
    {
        var queries = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Query") && t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var query in queries)
        {
            query.GetMethod("<Clone>$").Should().NotBeNull(
                $"{query.Name} should be a record type, not a class");
        }
    }

    [Fact]
    public void Each_Command_Should_Have_A_Handler()
    {
        var commands = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Command") && t.IsClass && !t.IsAbstract)
            .ToList();

        var handlers = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Handler") && t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var command in commands)
        {
            var expectedHandler = command.Name.Replace("Command", "Handler");
            handlers.Should().Contain(
                h => h.Name == expectedHandler,
                $"Command {command.Name} should have a matching {expectedHandler}");
        }
    }

    [Fact]
    public void Each_Query_Should_Have_A_Handler()
    {
        var queries = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Query") && t.IsClass && !t.IsAbstract)
            .ToList();

        var handlers = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Handler") && t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var query in queries)
        {
            var expectedHandler = query.Name.Replace("Query", "Handler");
            handlers.Should().Contain(
                h => h.Name == expectedHandler,
                $"Query {query.Name} should have a matching {expectedHandler}");
        }
    }

    [Fact]
    public void Handlers_Should_Have_Single_Public_Method()
    {
        var handlers = ApplicationAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Handler") && t.IsClass && !t.IsAbstract)
            .ToList();

        foreach (var handler in handlers)
        {
            var publicMethods = handler
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => !m.IsSpecialName)
                .ToList();

            publicMethods.Should().ContainSingle(
                $"Handler {handler.Name} should have exactly one public method (Handle)");
        }
    }
}
