using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>
/// S303: which segments a converted loop gained, and a contour in words. The numbers are those read live: a 100 x 60 face
/// converted as construction lines (Line13 to Line16), its outline then notched (Line30, 32, 34 and 36 came in, regular).
/// </summary>
public class SketchLoopsTests
{
    private const int Line = 0, Arc = 1;

    private static LoopSegment Seg(int kind, int id, bool construction, (double, double) a, (double, double) b) =>
        new($"{(kind == Line ? "Line" : "Arc")}{id}", kind, id, construction, a, b);

    private static LoopSegment[] Notched(bool addedConstruction = false) =>
    [
        Seg(Line, 13, true, (-50, 30), (-50, -30)), Seg(Line, 14, true, (-50, -30), (50, -30)), Seg(Line, 15, true, (50, -30), (50, 30)),
        Seg(Line, 16, true, (50, 30), (10, 30)), Seg(Line, 30, addedConstruction, (10, 20), (-10, 20)), Seg(Line, 32, addedConstruction, (-10, 20), (-10, 30)),
        Seg(Line, 34, addedConstruction, (-10, 30), (-50, 30)), Seg(Line, 36, addedConstruction, (10, 30), (10, 20)),
    ];

    [Fact]
    public void Regular_segments_in_a_construction_loop_numbered_later_and_apart_were_gained()
    {
        Assert.Equal(["Line30", "Line32", "Line34", "Line36"], SketchLoops.Gained(Notched()));
        // An arc notch: an arc and the split side's second half.
        Assert.Equal(["Line28", "Arc6"], SketchLoops.Gained([.. Notched()[..4],
            Seg(Line, 28, false, (-8, 30), (-50, 30)), Seg(Arc, 6, false, (-8, 30), (10, 30))]));
    }

    [Fact]
    public void A_loop_of_one_sort_gained_nothing_that_shows()
    {
        Assert.Empty(SketchLoops.Gained(Notched(addedConstruction: true)));
        Assert.Empty(SketchLoops.Gained([.. Notched().Select(s => s with { Construction = false })]));
        Assert.Empty(SketchLoops.Gained([]));
    }

    [Fact]
    public void Sides_the_user_set_back_to_regular_are_not_gained()
    {
        var loop = Notched()[..4];
        for (int from = 0; from < 4; from++)
            for (int n = 1; n + from <= 4; n++)
                Assert.Empty(SketchLoops.Gained([.. loop.Select((s, i) => s with { Construction = i < from || i >= from + n })]));
        // A slot's two arcs, its lines construction: each sort is numbered on its own.
        Assert.Empty(SketchLoops.Gained([Seg(Arc, 8, false, (-30, 25), (-30, -25)), Seg(Line, 8, true, (-30, -25), (30, -25)),
            Seg(Arc, 9, false, (30, -25), (30, 25)), Seg(Line, 9, true, (30, 25), (-30, 25))]));
        // One regular segment alone may be either: not told.
        Assert.Empty(SketchLoops.Gained([.. loop, Seg(Arc, 6, false, (50, 30), (10, 30))]));
    }

    [Fact]
    public void Another_loop_that_does_not_meet_the_construction_one_is_not_part_of_it()
    {
        Assert.Empty(SketchLoops.Gained([.. Notched()[..4], Seg(Line, 30, false, (0, 0), (10, 0)), Seg(Arc, 6, false, (10, 0), (0, 0))]));
    }

    [Fact]
    public void The_ends_no_other_segment_meets_are_named_with_their_points()
    {
        // S314: a 40 x 30 rectangle without its bottom line, in meters.
        LoopSegment[] open = [Seg(Line, 2, false, (0.02, -0.015), (0.02, 0.015)), Seg(Line, 3, false, (0.02, 0.015), (-0.02, 0.015)),
            Seg(Line, 4, false, (-0.02, 0.015), (-0.02, -0.015))];
        Assert.Equal("; loose ends: Line2 at [20, -15], Line4 at [-20, -15]", SketchLoops.LooseEnds(open));
        Assert.Equal("", SketchLoops.LooseEnds([.. open, Seg(Line, 5, false, (-0.02, -0.015), (0.02, -0.015))]));
        // Drawn 0.02 mm short: the gap shows in the points.
        Assert.Equal("; loose ends: Line2 at [20, -15], Line5 at [19.98, -15]",
            SketchLoops.LooseEnds([.. open, Seg(Line, 5, false, (-0.02, -0.015), (0.01998, -0.015))]));
        // A circle, whose ends are one point, has none; more than six are cut short.
        Assert.Equal("", SketchLoops.LooseEnds([Seg(Arc, 1, false, (0.01, 0), (0.01, 0))]));
        Assert.EndsWith("Line3 at [31, 0], …", SketchLoops.LooseEnds([.. Enumerable.Range(1, 4).Select(i => Seg(Line, i, false, (i * 0.01, 0), (i * 0.01 + 0.001, 0)))]));
        Assert.Equal("", SketchLoops.LooseEnds([]));
    }

    [Theory]
    [InlineData(1, 0, null, "closes")]
    [InlineData(3, 0, null, "closes (3 loops)")]
    [InlineData(1, 0, "EntUnspecBad", "closes but crosses or touches itself (EntUnspecBad)")]
    [InlineData(2, 0, "CturXCtur", "has 2 closed loops, but one crosses or touches itself or another (CturXCtur)")]
    [InlineData(0, 1, null, "does not close: 1 open contour")]
    [InlineData(2, 2, "ManyOpen", "does not close: 2 open contours beside 2 closed (ManyOpen)")]
    [InlineData(0, 0, null, null)]
    public void A_contour_is_told_as_it_is(int closed, int open, string? problem, string? expected) =>
        Assert.Equal(expected, SketchLoops.Describe(closed, open, problem));
}
