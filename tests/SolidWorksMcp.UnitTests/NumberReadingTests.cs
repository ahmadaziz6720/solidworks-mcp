using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S336: when the number reading is put back after a STEP export, and what the result says of it.</summary>
public class NumberReadingTests
{
    [Theory]
    [InlineData(true, ",", true)]
    [InlineData(true, ".", true)] // read cut: put back, whatever the system says
    [InlineData(false, ",", false)]
    [InlineData(false, ".", false)]
    [InlineData(null, ",", true)] // not readable: put back where the system's separator could cut
    [InlineData(null, ".", false)]
    public void Put_back_where_it_reads_cut_or_may(bool? cut, string separator, bool cure) =>
        Assert.Equal(cure, NumberReadingText.NeedsCure(cut, separator));

    [Fact]
    public void Put_back_it_is_a_check_and_no_warning()
    {
        Assert.Contains("Toolbox Library add-in", NumberReadingText.Check(false, "Toolbox Library"));
        Assert.Null(NumberReadingText.Warning(false));
    }

    [Fact]
    public void Still_cut_it_is_a_warning_that_names_what_is_spoiled_and_the_restart()
    {
        Assert.Null(NumberReadingText.Check(true, "Toolbox Library"));
        string w = NumberReadingText.Warning(true)!;
        Assert.Contains("equations", w);
        Assert.Contains("1 kg/m³", w);
        Assert.Contains("restart SOLIDWORKS", w);
        Assert.Contains("could not be put back", w);
    }

    [Fact]
    public void Not_readable_it_is_a_hedged_warning()
    {
        Assert.Null(NumberReadingText.Check(null, "Toolbox Library"));
        Assert.Contains("may have left", NumberReadingText.Warning(null));
    }
}
