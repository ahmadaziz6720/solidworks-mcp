using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Documents;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S187 (c) to (e): what a save of several documents writes, in which order, and what doc_close says of the others.</summary>
public class SavePlanTests
{
    [Fact]
    public void Several_documents_are_asked_for_by_all_or_references_alone()
    {
        Assert.False(SavePlan.Many("as", "x.sldprt", true, "D1", all: false, references: false));
        Assert.True(SavePlan.Many("inPlace", null, false, null, all: true, references: false));
        Assert.True(SavePlan.Many("inPlace", null, false, "D1", all: false, references: true));
    }

    [Theory]
    [InlineData("inPlace", null, false, null, true, true)]
    [InlineData("as", null, false, null, true, false)]
    [InlineData("copy", "x.sldprt", false, null, false, true)]
    [InlineData("inPlace", "x.sldprt", false, null, false, true)]
    [InlineData("inPlace", null, true, null, true, false)]
    [InlineData("inPlace", null, false, "D1", true, false)]
    public void Arguments_that_do_not_go_together_are_refused(string mode, string? path, bool overwrite, string? doc, bool all, bool references) =>
        Assert.Equal(ErrorCodes.InvalidArgument,
            Assert.Throws<SwException>(() => SavePlan.Many(mode, path, overwrite, doc, all, references)).Code);

    [Theory]
    // access, read-only, has a file, only opened, named, why (null: saved)
    [InlineData("owned", false, true, false, false, null)]
    [InlineData("owned", true, true, false, false, "read-only")]   // a read-only file: access still reads owned
    [InlineData("readOnly", true, true, false, true, "read-only")]
    [InlineData("owned", false, false, false, false, "never saved")]
    [InlineData("owned", false, true, true, false, "never wrote")]
    [InlineData("owned", false, true, true, true, null)]
    [InlineData("adopted", false, true, false, false, "adopted")]
    [InlineData("adopted", false, true, false, true, null)]
    [InlineData("foreign", false, true, false, false, "foreign")]
    [InlineData("foreign", false, true, false, true, "foreign")]
    [InlineData("foreign", true, false, false, false, "foreign")]
    public void Only_the_server_s_own_and_an_adopted_one_named_are_saved(string access, bool readOnly, bool hasFile, bool onlyOpened, bool named, string? why)
    {
        string? got = SavePlan.Skip(access, readOnly, hasFile, onlyOpened, named);
        if (why is null) Assert.Null(got);
        else Assert.Contains(why, got, StringComparison.Ordinal);
    }

    [Fact]
    public void Parts_go_first_then_assemblies_from_the_innermost_then_drawings()
    {
        // 0 drawing of 1; 1 top assembly of 2, 3, 4; 2 subassembly of 3, 5; 3 subassembly of 4; 4 part derived from 5; 5 part.
        int[] rank = [2, 1, 1, 1, 0, 0];
        int[][] refs = [[1, 2, 3, 4, 5], [2, 3, 4, 5], [3, 5, 4], [4, 5], [5], []];
        Assert.Equal([5, 4, 3, 2, 1, 0], SavePlan.Order(rank, refs));
    }

    [Fact]
    public void References_in_a_ring_are_each_saved_once() // a part in context of its assembly, and two parts of each other
    {
        Assert.Equal([1, 0, 2], SavePlan.Order([0, 0, 1], [[1, 2], [0], [0, 1]]));
    }

    [Fact]
    public void The_skipped_are_grouped_by_reason_with_the_first_names()
    {
        var g = SavePlan.Group([.. Enumerable.Range(1, 37).Select(i => ($"v{i}", "foreign")), ("r", "opened read-only")])!;
        Assert.Equal([("foreign", 37, 5), ("opened read-only", 1, 1)], g.Select(x => (x.Why, x.Count, x.Documents.Count)));
        Assert.Null(SavePlan.Group([]));
    }

    [Theory]
    [InlineData(@"C:\Temp\swx1\VC~~\asm\Part1^asm.sldprt", true)]
    [InlineData(@"C:\work\a^b.sldprt", false)]
    public void A_virtual_part_is_told_by_its_folder_and_name(string path, bool isVirtual) => Assert.Equal(isVirtual, SavePlan.IsVirtual(path));

    [Theory]
    // unsaved at the start, unsaved at the close, file written
    [InlineData(false, false, false, SavePlan.Fate.Unchanged)]
    [InlineData(true, false, true, SavePlan.Fate.Saved)]
    [InlineData(true, true, true, SavePlan.Fate.NotSaved)]
    [InlineData(true, false, false, SavePlan.Fate.NotSaved)]
    public void A_document_s_fate_is_read_from_its_flag_and_file(bool start, bool close, bool written, SavePlan.Fate fate) =>
        Assert.Equal(fate, SavePlan.FateOf(start, close, written));

    [Fact]
    public void What_closed_along_is_counted_by_its_fate_with_the_first_names()
    {
        var many = Enumerable.Range(1, 7).Select(i => ($"p{i}", SavePlan.Fate.Unchanged));
        Assert.Equal("SOLIDWORKS also closed: 1 saved (s); 7 unchanged (p1, p2, p3, p4, p5 and 2 more); 1 with changes NOT saved (x).",
            SavePlan.AlsoClosed([.. many, ("x", SavePlan.Fate.NotSaved), ("s", SavePlan.Fate.Saved)]));
        Assert.Null(SavePlan.AlsoClosed([]));
    }
}
