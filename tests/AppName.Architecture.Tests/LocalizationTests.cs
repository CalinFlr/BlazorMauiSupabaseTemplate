using System.Text.RegularExpressions;
using System.Xml.Linq;
using FluentAssertions;

namespace AppName.Architecture.Tests;

public class LocalizationTests
{
    private static readonly string SrcPath = GetSrcPath();
    private static readonly string LocalizationPath = Path.Combine(SrcPath, "AppName.UI", "Localization");
    private static readonly string DefaultResxPath = Path.Combine(LocalizationPath, "AppStrings.resx");

    private static string GetSrcPath()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null && !Directory.Exists(Path.Combine(dir, "src")))
        {
            dir = Directory.GetParent(dir)?.FullName;
        }
        return Path.Combine(dir!, "src");
    }

    [Fact]
    public void Default_Resx_File_Should_Exist()
    {
        File.Exists(DefaultResxPath).Should().BeTrue(
            "AppStrings.resx (default/en) must exist in AppName.UI/Localization/");
    }

    [Fact]
    public void All_Culture_Resx_Files_Should_Exist()
    {
        var supportedCultures = new[] { "ro" };

        foreach (var culture in supportedCultures)
        {
            var path = Path.Combine(LocalizationPath, $"AppStrings.{culture}.resx");
            File.Exists(path).Should().BeTrue(
                $"AppStrings.{culture}.resx must exist in AppName.UI/Localization/");
        }
    }

    [Fact]
    public void All_Culture_Resx_Files_Should_Have_All_Keys_From_Default()
    {
        File.Exists(DefaultResxPath).Should().BeTrue("default resx must exist");

        var defaultKeys = GetResxKeys(DefaultResxPath);
        var cultureFiles = Directory.GetFiles(LocalizationPath, "AppStrings.*.resx");

        foreach (var cultureFile in cultureFiles)
        {
            var cultureName = Path.GetFileNameWithoutExtension(cultureFile).Replace("AppStrings.", "");
            var cultureKeys = GetResxKeys(cultureFile);

            var missingKeys = defaultKeys.Except(cultureKeys).ToList();
            missingKeys.Should().BeEmpty(
                $"AppStrings.{cultureName}.resx is missing keys that exist in AppStrings.resx (default): " +
                string.Join(", ", missingKeys));
        }
    }

    [Fact]
    public void All_Culture_Resx_Files_Should_Not_Have_Extra_Keys()
    {
        File.Exists(DefaultResxPath).Should().BeTrue("default resx must exist");

        var defaultKeys = GetResxKeys(DefaultResxPath);
        var cultureFiles = Directory.GetFiles(LocalizationPath, "AppStrings.*.resx");

        foreach (var cultureFile in cultureFiles)
        {
            var cultureName = Path.GetFileNameWithoutExtension(cultureFile).Replace("AppStrings.", "");
            var cultureKeys = GetResxKeys(cultureFile);

            var extraKeys = cultureKeys.Except(defaultKeys).ToList();
            extraKeys.Should().BeEmpty(
                $"AppStrings.{cultureName}.resx has keys not present in AppStrings.resx (default): " +
                string.Join(", ", extraKeys));
        }
    }

    [Fact]
    public void All_Resx_Keys_Should_Follow_Section_Key_Naming_Convention()
    {
        File.Exists(DefaultResxPath).Should().BeTrue("default resx must exist");

        var keys = GetResxKeys(DefaultResxPath);
        var invalidKeys = keys
            .Where(k => !Regex.IsMatch(k, @"^[A-Z][a-zA-Z0-9]+_[A-Z][a-zA-Z0-9]+$"))
            .ToList();

        invalidKeys.Should().BeEmpty(
            "all resource keys must follow the '{Section}_{Key}' convention with PascalCase segments " +
            "(e.g. Common_Retry, Auth_SignIn). Invalid keys: " + string.Join(", ", invalidKeys));
    }

    [Fact]
    public void All_Resx_Keys_Should_Have_Non_Empty_Values_In_All_Files()
    {
        var resxFiles = Directory.GetFiles(LocalizationPath, "AppStrings*.resx");

        foreach (var file in resxFiles)
        {
            var doc = XDocument.Load(file);
            var emptyValues = doc.Descendants("data")
                .Where(d => string.IsNullOrWhiteSpace(d.Element("value")?.Value))
                .Select(d => d.Attribute("name")?.Value ?? "unknown")
                .ToList();

            emptyValues.Should().BeEmpty(
                $"{Path.GetFileName(file)} has keys with empty values: " +
                string.Join(", ", emptyValues));
        }
    }

    private static HashSet<string> GetResxKeys(string path)
    {
        var doc = XDocument.Load(path);
        return doc.Descendants("data")
            .Select(d => d.Attribute("name")?.Value)
            .Where(n => n is not null)
            .Cast<string>()
            .ToHashSet();
    }
}
