using System.Text.RegularExpressions;
using System.Xml.Linq;
using Bureau.Common.About;
using Bureau.Common.Help;
using Bureau.Common.Messages;

namespace Bureau.Common.Tests;

// A missing or mis-suffixed resource key fails silently at runtime: the control just renders
// blank. These read the source files directly so the gap shows up as a test failure instead.
public partial class ResourceKeyTests
{
    private static readonly string LibraryDirectory = FindLibraryDirectory();

    private static readonly HashSet<string> ReswKeys = XDocument
        .Load(Path.Combine(LibraryDirectory, "Strings", "en-us", "Resources.resw"))
        .Root!.Elements("data")
        .Select(data => (string)data.Attribute("name")!)
        .ToHashSet();

    public static TheoryData<string> XamlFiles()
    {
        var files = new TheoryData<string>();
        foreach (string path in Directory.GetFiles(LibraryDirectory, "*.xaml", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(LibraryDirectory, path);
            if (!relative.StartsWith("bin" + Path.DirectorySeparatorChar) && !relative.StartsWith("obj" + Path.DirectorySeparatorChar))
            {
                files.Add(relative);
            }
        }

        return files;
    }

    [Theory]
    [MemberData(nameof(XamlFiles))]
    public void EveryXUid_HasAtLeastOnePropertySuffixedKey(string relativeXamlPath)
    {
        string xaml = File.ReadAllText(Path.Combine(LibraryDirectory, relativeXamlPath));

        foreach (Match match in XUidPattern().Matches(xaml))
        {
            string uid = match.Groups[1].Value;
            Assert.True(
                ReswKeys.Any(key => key.StartsWith(uid + ".", StringComparison.Ordinal)),
                $"x:Uid=\"{uid}\" in {relativeXamlPath} has no \"{uid}.<Property>\" key in Resources.resw");
        }
    }

    [Fact]
    public void EveryListedApp_HasItsNameBlurbAndIcon()
    {
        foreach (BureauApp app in BureauApps.Others(runningFamilyName: null))
        {
            Assert.Contains(app.NameKey, ReswKeys);
            Assert.Contains(app.BlurbKey, ReswKeys);
            Assert.True(File.Exists(Path.Combine(LibraryDirectory, "Assets", "AppIcons", app.IconFileName)),
                $"Missing icon {app.IconFileName}");
        }
    }

    // The name is all a screen reader has to tell the row types apart, so a new severity without
    // one would be announced as nothing.
    [Fact]
    public void EveryMessageSeverity_HasAName()
    {
        foreach (MessageSeverity severity in Enum.GetValues<MessageSeverity>())
        {
            Assert.Contains(MessageBar.SeverityNameKey(severity), ReswKeys);
        }
    }

    [Fact]
    public void AddButton_HasADefaultName()
    {
        Assert.Contains(AddButton.DefaultNameKey, ReswKeys);
    }

    [Fact]
    public void HelpButton_HasAName()
    {
        Assert.Contains(HelpButton.NameKey, ReswKeys);
    }

    // Read in code rather than through x:Uid, so the x:Uid check above doesn't cover them: a
    // missing one would give a blank window title or an unnamed shortcut row.
    [Fact]
    public void HelpWindow_HasItsTitleAndShortcutRowFormats()
    {
        Assert.Contains(HelpWindow.TitleFormatKey, ReswKeys);
        Assert.Contains(HelpWindow.ShortcutRowNameFormatKey, ReswKeys);
    }

    [GeneratedRegex("x:Uid=\"([^\"]+)\"")]
    private static partial Regex XUidPattern();

    private static string FindLibraryDirectory()
    {
        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            string candidate = Path.Combine(dir.FullName, "src", "Bureau.Common");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("src/Bureau.Common not found above the test output folder");
    }
}
