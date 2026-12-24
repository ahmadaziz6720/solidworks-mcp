using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S344: what a release package says of its files, each line with its files and said once.</summary>
public class ReleaseNotesTests
{
    private static readonly (string, string)[] Written =
        [("a.step", "step"), ("b.step", "step"), ("c.step", "step"), ("a.stl", "stl"), ("b.stl", "stl"), ("a.igs", "iges")];

    [Fact]
    public void A_check_of_every_file_of_a_format_is_one_line_and_its_checks_are_joined()
    {
        var lines = ReleaseNotes.Checks(Written,
        [
            ("a.step", "new file (10 bytes)"), ("a.step", "= AP214"),
            ("b.step", "new file (20 bytes)"), ("b.step", "= AP214"),
            ("c.step", "new file (30.5 bytes)"), ("c.step", "= AP214"),
        ]);
        Assert.Equal(["each of 3 step: new file (… bytes); = AP214"], lines);
    }

    [Fact]
    public void Only_the_numbers_that_differ_are_left_out()
    {
        Assert.Equal(["each of 2 stl: … bytes = 84 + 50 x … triangles"],
            ReleaseNotes.Checks(Written, [("a.stl", "684 bytes = 84 + 50 x 12 triangles"), ("b.stl", "1284 bytes = 84 + 50 x 24 triangles")]));
        Assert.Equal(["a.stl: 684 bytes = 84 + 50 x 12 triangles"], ReleaseNotes.Checks(Written, [("a.stl", "684 bytes = 84 + 50 x 12 triangles")]));
    }

    [Fact]
    public void A_line_of_some_files_names_them()
    {
        Assert.Equal(["a.step, c.step: put back", "b.step: left"],
            ReleaseNotes.Checks(Written, [("a.step", "put back"), ("b.step", "left"), ("c.step", "put back")]));
        Assert.Equal(["each of 2 stl, a.igs: decimal comma"],
            ReleaseNotes.Warnings(Written, [("a.igs", "decimal comma"), ("a.stl", "decimal comma"), ("b.stl", "decimal comma")]));
    }

    [Fact]
    public void A_warning_keeps_its_numbers_and_one_of_a_file_not_written_names_it()
    {
        Assert.Equal(["a.stl: spans 80 x 40", "b.stl: spans 80 x 41", "d.pdf: the previous file is at 'x'"],
            ReleaseNotes.Warnings(Written, [("a.stl", "spans 80 x 40"), ("b.stl", "spans 80 x 41"), ("d.pdf", "the previous file is at 'x'")]));
        Assert.Empty(ReleaseNotes.Warnings(Written, []));
    }

    [Fact]
    public void A_long_list_of_files_is_cut()
    {
        var many = Enumerable.Range(0, 30).Select(i => ($"p{i}.step", "step")).ToList();
        string line = Assert.Single(ReleaseNotes.Checks(many, many.Skip(1).Select(m => (m.Item1, "same"))));
        Assert.StartsWith("p1.step, p2.step", line);
        Assert.Contains(" more: same", line);
    }
}
