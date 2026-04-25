using FluentAssertions;

namespace AppName.Architecture.Tests;

public class EdgeFunctionSecurityTests
{
    private static readonly string FunctionsPath = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "supabase", "functions"));

    // Add new edge function directories here when created
    private static readonly string[] EdgeFunctionDirs =
    [
        "hello-world",
    ];

    // Functions that use the shared auth module (all standard functions)
    private static readonly string[] SharedAuthFunctions =
    [
        "hello-world",
    ];

    private static string ReadIndex(string functionName)
    {
        var path = Path.Combine(FunctionsPath, functionName, "index.ts");
        return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
    }

    [Fact]
    public void Each_EdgeFunction_Should_Have_Index_File()
    {
        var missing = EdgeFunctionDirs
            .Where(dir => !File.Exists(Path.Combine(FunctionsPath, dir, "index.ts")))
            .ToList();

        missing.Should().BeEmpty(
            $"Edge functions missing index.ts: {string.Join(", ", missing)}");
    }

    [Fact]
    public void Each_EdgeFunction_Should_Import_Shared_Cors()
    {
        var violations = EdgeFunctionDirs
            .Where(dir => !ReadIndex(dir).Contains("from \"../_shared/cors.ts\""))
            .ToList();

        violations.Should().BeEmpty(
            $"Edge functions missing cors import: {string.Join(", ", violations)}");
    }

    [Fact]
    public void Each_EdgeFunction_Should_Import_Shared_Auth()
    {
        var violations = SharedAuthFunctions
            .Where(dir => !ReadIndex(dir).Contains("from \"../_shared/auth.ts\""))
            .ToList();

        violations.Should().BeEmpty(
            $"Edge functions missing auth import: {string.Join(", ", violations)}");
    }

    [Fact]
    public void Each_EdgeFunction_Should_Have_Jsr_Import_Declaration()
    {
        var violations = EdgeFunctionDirs
            .Where(dir => !ReadIndex(dir).Contains("jsr:@supabase/functions-js/edge-runtime.d.ts"))
            .ToList();

        violations.Should().BeEmpty(
            $"Edge functions missing JSR import declaration: {string.Join(", ", violations)}");
    }

    [Fact]
    public void Each_EdgeFunction_Should_Handle_Cors_Preflight_Before_Auth()
    {
        var violations = new List<string>();

        foreach (var dir in SharedAuthFunctions)
        {
            var content = ReadIndex(dir);
            if (string.IsNullOrEmpty(content))
            {
                continue;
            }

            var preflightIndex = content.IndexOf("handlePreflight(", StringComparison.Ordinal);
            var verifyJwtIndex = content.IndexOf("await verifyJwt(", StringComparison.Ordinal);

            if (preflightIndex == -1 || verifyJwtIndex == -1 || preflightIndex >= verifyJwtIndex)
            {
                violations.Add(dir);
            }
        }

        violations.Should().BeEmpty(
            "CORS preflight (handlePreflight) must appear before auth (verifyJwt). " +
            $"Violations: {string.Join(", ", violations)}");
    }

    [Fact]
    public void Each_EdgeFunction_Should_Initialize_CorsHeaders_Before_Preflight()
    {
        var violations = new List<string>();

        foreach (var dir in EdgeFunctionDirs)
        {
            var content = ReadIndex(dir);
            if (string.IsNullOrEmpty(content))
            {
                continue;
            }

            var corsHeadersIndex = content.IndexOf("getCorsHeaders(req)", StringComparison.Ordinal);
            var preflightIndex = content.IndexOf("handlePreflight(", StringComparison.Ordinal);

            if (corsHeadersIndex == -1 || preflightIndex == -1 || corsHeadersIndex >= preflightIndex)
            {
                violations.Add(dir);
            }
        }

        violations.Should().BeEmpty(
            "getCorsHeaders(req) must be called before handlePreflight. " +
            $"Violations: {string.Join(", ", violations)}");
    }
}
