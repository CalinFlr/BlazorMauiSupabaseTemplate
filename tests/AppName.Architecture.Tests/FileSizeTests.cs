using FluentAssertions;

namespace AppName.Architecture.Tests;

public class FileSizeTests
{
    private static readonly string SrcPath = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src"));

    [Fact]
    public void CSharp_Files_Should_Not_Exceed_200_Lines()
    {
        if (!Directory.Exists(SrcPath))
        {
            return;
        }

        var violations = new List<string>();

        foreach (var file in Directory.GetFiles(SrcPath, "*.cs", SearchOption.AllDirectories))
        {
            if (file.Contains("obj") || file.Contains("bin") || file.Contains(".g.cs"))
            {
                continue;
            }

            var lineCount = File.ReadAllLines(file).Length;
            if (lineCount > 200)
            {
                violations.Add($"{Path.GetRelativePath(SrcPath, file)}: {lineCount} lines");
            }
        }

        violations.Should().BeEmpty(
            $"Files exceeding 200 lines:\n{string.Join("\n", violations)}");
    }

    [Fact]
    public void Razor_Files_Should_Not_Exceed_150_Lines()
    {
        if (!Directory.Exists(SrcPath))
        {
            return;
        }

        var violations = new List<string>();

        foreach (var file in Directory.GetFiles(SrcPath, "*.razor", SearchOption.AllDirectories))
        {
            if (file.Contains("obj") || file.Contains("bin"))
            {
                continue;
            }

            var lineCount = File.ReadAllLines(file).Length;
            if (lineCount > 150)
            {
                violations.Add($"{Path.GetRelativePath(SrcPath, file)}: {lineCount} lines");
            }
        }

        violations.Should().BeEmpty(
            $"Razor files exceeding 150 lines:\n{string.Join("\n", violations)}");
    }
}
