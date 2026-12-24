using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S335: what an appearance file says of its colors, and an appearance held against it.</summary>
public class P2mFileTests
{
    private const string Text = "\"SurfaceFinishShaderType\" 0\r\n\"bumpTexture\" \"\"\r\n\"col1\" 0.776471 0.756863 0.737255\r\n" +
        "\"col2\" 0.647059 0.619608 0.588235\r\n\"num_cols\" 2\r\n\"reflectivity\" 0.3\r\n\"sw_shader\" polishedsteel\r\n";

    private static readonly P2mFile Two = P2mFile.Parse(Text);
    private static readonly P2mFile One = P2mFile.Parse(Text.Replace("\"num_cols\" 2", "\"num_cols\" 1"));

    [Fact]
    public void Numbers_are_read_with_a_decimal_point_and_words_left_out()
    {
        Assert.Equal([198, 193, 188], Two.Color1!);
        Assert.Equal([165, 158, 150], Two.Shown!);
        Assert.Equal([198, 193, 188], One.Shown!);
        Assert.Equal(0.3, Two["reflectivity"]);
        Assert.Null(Two["sw_shader"]);
        Assert.Null(Two["bumpTexture"]);
        Assert.Null(P2mFile.Load("no such file.p2m"));
    }

    [Fact]
    public void An_appearance_has_the_file_s_colors_or_only_the_first_or_one_set_over_it()
    {
        Assert.True(Two.HasColors([198, 193, 188], [165, 158, 150]));
        Assert.False(Two.HasColors([198, 193, 188], [198, 193, 188])); // a second material_set of the same material
        Assert.True(Two.HasFirstColor([198, 193, 188]));
        Assert.True(One.HasColors([198, 193, 188], [0, 0, 0]));
        Assert.False(Two.HasFirstColor([255, 0, 0]));
        Assert.True(P2mFile.Parse("\"roughness\" 1").HasColors([1, 2, 3], [4, 5, 6])); // no color in the file: nothing to hold it against
    }

    [Fact]
    public void Decimals_cut_off_read_black_and_a_black_set_over_it_is_told_by_the_reflectivity()
    {
        Assert.True(Two.ReadCut([0, 0, 0], 0));
        Assert.False(Two.ReadCut([0, 0, 0], 0.3));
        Assert.False(Two.ReadCut([198, 193, 188], 0));
        var white = P2mFile.Parse("\"col1\" 1 0.5 1\n\"reflectivity\" 0.0");
        Assert.True(white.ReadCut([255, 0, 255], 0));
        Assert.False(P2mFile.Parse("\"col1\" 1 1 1").ReadCut([255, 255, 255], 0)); // nothing to cut
        Assert.False(P2mFile.Parse("\"col1\" 0 0 0").ReadCut([0, 0, 0], 0));
    }
}
