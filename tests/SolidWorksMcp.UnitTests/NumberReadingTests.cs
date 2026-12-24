using SolidWorksMcp.Core.Com;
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

    /// <summary>S338: a file written as text in the state is said to hold decimal commas; none where numbers read right.</summary>
    [Theory]
    [InlineData(true, "The file holds numbers with a decimal comma")]
    [InlineData(null, "The file may hold numbers with a decimal comma")]
    [InlineData(false, null)]
    public void A_file_written_in_the_state_is_said_to_hold_decimal_commas(bool? after, string? says)
    {
        string? w = NumberReadingText.CommaWarning(after);
        if (says is null) Assert.Null(w);
        else
        {
            Assert.StartsWith(says, w);
            Assert.Contains("restart SOLIDWORKS", w);
        }
    }

    /// <summary>S337: the warnings of a try that was undone go, those from before it stay, in their order.</summary>
    [Fact]
    public void Only_the_warnings_of_the_undone_try_are_dropped()
    {
        var op = new OperationContext("equation_set", null);
        foreach (var w in new[] { "a", "b", "of the try" }) op.AddWarning(w);
        op.KeepWarnings(2);
        op.AddWarning("c");
        Assert.Equal(["a", "b", "c"], op.Warnings);
    }

    /// <summary>S337: what a tool that met the state says once it is put back, and that it then says nothing where it was not or stays.</summary>
    [Theory]
    [InlineData(true, false, "Toolbox Library", "SOLIDWORKS read numbers")]
    [InlineData(null, false, "Toolbox Library", "SOLIDWORKS may have read numbers")]
    [InlineData(null, null, "Toolbox Library", "SOLIDWORKS may have read numbers")] // not readable, put back unread
    [InlineData(true, true, "Toolbox Library", null)] // it stays: the tool's own refusal
    [InlineData(true, true, null, null)] // no add-in could be loaded
    [InlineData(false, false, null, null)] // not the state: nothing was loaded
    public void A_tool_that_met_the_state_says_so_only_when_it_is_put_back(bool? before, bool? after, string? addin, string? says)
    {
        string? note = NumberReadingText.Met(before, after, addin);
        if (says is null) Assert.Null(note);
        else
        {
            Assert.StartsWith(says, note);
            Assert.Contains($"put back (the {addin} add-in", note);
        }
    }
}
