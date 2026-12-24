using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S340: a library appearance found by its name, or by as much of its path as is given.</summary>
public class AppearanceLibraryTests
{
    private static readonly string[] All = ["color", "Glass/gloss/clear glass", "metal/steel/polished steel", "miscellaneous/Pattern/holes", "miscellaneous/special/holes"];

    [Theory]
    [InlineData("polished steel", "metal/steel/polished steel")]
    [InlineData(" Polished Steel.P2M ", "metal/steel/polished steel")]
    [InlineData("steel/polished steel", "metal/steel/polished steel")]
    [InlineData(@"\metal\steel\polished steel", "metal/steel/polished steel")]
    [InlineData("color", "color")]
    [InlineData("special/holes", "miscellaneous/special/holes")]
    [InlineData("holes", "miscellaneous/Pattern/holes|miscellaneous/special/holes")]
    [InlineData("steel", "")] // a part of a name is no name
    [InlineData("eel/polished steel", "")]
    [InlineData(".p2m", "")]
    [InlineData("/", "")]
    public void A_name_or_the_end_of_a_path_finds_it(string name, string want) =>
        Assert.Equal(want.Split('|', StringSplitOptions.RemoveEmptyEntries), AppearanceLibrary.Match(All, name));

    [Fact]
    public void The_library_is_every_p2m_below_its_folder()
    {
        string root = Directory.CreateTempSubdirectory("swmcp_p2m").FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "metal", "steel"));
            foreach (string f in new[] { "color.p2m", "readme.txt", Path.Combine("metal", "steel", "polished steel.p2m") }) File.WriteAllText(Path.Combine(root, f), "");
            Assert.Equal(["color", "metal/steel/polished steel"], AppearanceLibrary.All(root));
            Assert.Equal("polished steel", AppearanceLibrary.NameOf("metal/steel/polished steel"));
            Assert.Empty(AppearanceLibrary.All(Path.Combine(root, "none")));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void Names_past_the_limit_are_counted()
    {
        Assert.Equal(0, AppearanceLibrary.Cap(["a", "b"], 2).More);
        var (shown, more) = AppearanceLibrary.Cap(["a", "b", "c"], 2);
        Assert.Equal(["a", "b"], shown);
        Assert.Equal(1, more);
    }
}
