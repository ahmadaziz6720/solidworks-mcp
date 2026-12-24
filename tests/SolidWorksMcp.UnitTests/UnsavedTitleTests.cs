using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S343: an unsaved document whose title has a dot, in which SOLIDWORKS takes no equation.</summary>
public class UnsavedTitleTests
{
    [Theory]
    [InlineData("", "X.SLDPRT", true)]
    [InlineData("", "bracket v1.2", true)]
    [InlineData("", "Part1", false)]
    [InlineData(@"C:\parts\X.SLDPRT", "X.SLDPRT", false)] // saved: takes them
    public void Only_an_unsaved_document_with_a_dot_in_its_title_refuses(string path, string title, bool refuses) =>
        Assert.Equal(refuses, UnsavedTitle.RefusesEquations(path, title));

    [Theory]
    [InlineData("X.SLDPRT", "X")]
    [InlineData("x.sldasm", "x")]
    [InlineData("bracket v1.2.SLDPRT", "bracket v1_2")]
    [InlineData("v1.2", "v1_2")]
    [InlineData("a.step.SLDPRT", "a_step")]
    [InlineData(".SLDPRT", "Untitled")]
    public void The_new_title_keeps_the_name_and_has_no_dot(string title, string plain)
    {
        Assert.Equal(plain, UnsavedTitle.Plain(title));
        Assert.False(UnsavedTitle.RefusesEquations("", plain));
    }

    [Fact]
    public void Where_the_title_stays_the_save_is_named_and_no_restart()
    {
        var (why, hint) = UnsavedTitle.Refused("X.SLDPRT");
        Assert.Contains("'X.SLDPRT'", why);
        Assert.Contains("doc_save {mode:'as', path}", hint);
        Assert.DoesNotContain("restart SOLIDWORKS", hint);
        Assert.Contains("'X.SLDPRT' is titled 'X' now", UnsavedTitle.Note("X.SLDPRT", "X"));
    }
}
