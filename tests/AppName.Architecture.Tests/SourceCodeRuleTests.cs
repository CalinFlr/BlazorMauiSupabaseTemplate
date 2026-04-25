using FluentAssertions;

namespace AppName.Architecture.Tests;

public class SourceCodeRuleTests
{
    private static readonly string SrcPath = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src"));

    private IEnumerable<string> GetCSharpFiles()
    {
        if (!Directory.Exists(SrcPath))
        {
            return [];
        }

        return Directory.GetFiles(SrcPath, "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains("obj") && !f.Contains("bin") && !f.Contains(".g.cs"));
    }

    [Fact]
    public void No_Region_Directives_In_Source()
    {
        var violations = new List<string>();

        foreach (var file in GetCSharpFiles())
        {
            var lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].TrimStart().StartsWith("#region") || lines[i].TrimStart().StartsWith("#endregion"))
                {
                    violations.Add($"{Path.GetRelativePath(SrcPath, file)}:{i + 1}");
                }
            }
        }

        violations.Should().BeEmpty(
            $"#region/#endregion found (forbidden by CONSTITUTION):\n{string.Join("\n", violations)}");
    }

    [Fact]
    public void No_Todo_Comments_In_Committed_Code()
    {
        var violations = new List<string>();

        foreach (var file in GetCSharpFiles())
        {
            var lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
                var trimmed = lines[i].TrimStart();
                if (trimmed.Contains("// TODO"))
                {
                    violations.Add($"{Path.GetRelativePath(SrcPath, file)}:{i + 1}: {trimmed.Trim()}");
                }
            }
        }

        violations.Should().BeEmpty(
            $"// TODO comments found (create issues instead):\n{string.Join("\n", violations)}");
    }

    [Fact]
    public void No_AutoMapper_References_In_Source()
    {
        var violations = new List<string>();

        foreach (var file in GetCSharpFiles())
        {
            var content = File.ReadAllText(file);
            if (content.Contains("AutoMapper") || content.Contains("CreateMap<") || content.Contains("IMapper"))
            {
                violations.Add(Path.GetRelativePath(SrcPath, file));
            }
        }

        // Also check csproj files
        var csprojFiles = Directory.Exists(SrcPath)
            ? Directory.GetFiles(SrcPath, "*.csproj", SearchOption.AllDirectories)
            : [];

        foreach (var file in csprojFiles)
        {
            var content = File.ReadAllText(file);
            if (content.Contains("AutoMapper"))
            {
                violations.Add(Path.GetRelativePath(SrcPath, file));
            }
        }

        violations.Should().BeEmpty(
            $"AutoMapper references found (forbidden — use static mappers):\n{string.Join("\n", violations)}");
    }

    [Fact]
    public void No_IMediator_In_UI_Project()
    {
        // UI should use ISender, not IMediator
        var uiPath = Path.Combine(SrcPath, "AppName.UI");
        if (!Directory.Exists(uiPath))
        {
            return;
        }

        var violations = new List<string>();

        foreach (var file in Directory.GetFiles(uiPath, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Contains("obj") || file.Contains("bin"))
            {
                continue;
            }

            var content = File.ReadAllText(file);
            if (content.Contains("IMediator") && !content.Contains("// IMediator"))
            {
                violations.Add(Path.GetRelativePath(SrcPath, file));
            }
        }

        violations.Should().BeEmpty(
            $"IMediator found in UI (use ISender instead):\n{string.Join("\n", violations)}");
    }

    [Fact]
    public void No_Bare_Catch_Blocks()
    {
        var violations = new List<string>();

        foreach (var file in GetCSharpFiles())
        {
            var lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
                var trimmed = lines[i].Trim();
                // Matches "catch {" or "catch{" but not "catch (Exception" or "catch (ValidationException"
                if (trimmed == "catch" || trimmed == "catch {" || trimmed == "catch{")
                {
                    violations.Add($"{Path.GetRelativePath(SrcPath, file)}:{i + 1}");
                }
            }
        }

        violations.Should().BeEmpty(
            $"Bare catch blocks found (must specify exception type):\n{string.Join("\n", violations)}");
    }
}
