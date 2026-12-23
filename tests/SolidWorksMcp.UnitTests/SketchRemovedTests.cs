using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S86 (a): the warning that sketch_delete took a segment that was not named (a polygon's construction circle); S184 (b): a relation or dimension.</summary>
public class SketchRemovedTests
{
    [Fact]
    public void A_segment_that_was_not_named_is_named_with_its_relations_and_dimensions()
    {
        string? w = SketchRemoved.Warning(
            ["Arc1 (construction circle, diameter 24 mm)"],
            ["equal: Arc1, Arc2", "coincident: Arc1 centre, origin"],
            ["D1@Sketch1 = 24 mm", "D2@Sketch1 = 5 mm"]);
        Assert.NotNull(w);
        Assert.StartsWith("sketch_delete also removed a segment not named in the call: Arc1 (construction circle, diameter 24 mm).", w);
        Assert.Contains("Relations that tied it went too: equal: Arc1, Arc2; coincident: Arc1 centre, origin.", w);
        Assert.Contains("The sketch lost dimension(s) in the call: D1@Sketch1 = 24 mm; D2@Sketch1 = 5 mm.", w);
        Assert.EndsWith("sketch_info shows what is left.", w);
    }

    [Fact]
    public void Points_left_on_no_segment_are_named_with_what_holds_them_and_the_call_that_removes_them() // S226
    {
        Assert.Null(SketchRemoved.Left([]));
        Assert.Null(SketchRemoved.Loose([]));
        Assert.Null(SketchRemoved.Dimensions([]));
        string one = SketchRemoved.Left([("[40, 0]", ["D1@Sketch1", "D2@Sketch1"])])!;
        Assert.StartsWith("sketch_delete left a sketch point on no segment: [40, 0] (held by D1@Sketch1; D2@Sketch1).", one);
        Assert.EndsWith("sketch_delete {at:[40, 0], type:\"sketch_point\"}.", one);
        string two = SketchRemoved.Left([("[40, 0]", []), ("[5, 5]", ["D1@Sketch1"])])!;
        Assert.StartsWith("sketch_delete left 2 sketch points on no segment: [40, 0] (nothing holds it); [5, 5] (held by D1@Sketch1).", two);
        Assert.EndsWith("(sketch_info lists them as freePoints).", two);
        Assert.Equal("left on no segment: sketch point [40, 0] (nothing holds it)", SketchRemoved.Loose([("[40, 0]", [])]));
        Assert.Equal("dimension(s) gone too: D1@Sketch1 = 4 mm; D2@Sketch1 = 5 mm", SketchRemoved.Dimensions(["D1@Sketch1 = 4 mm", "D2@Sketch1 = 5 mm"]));
    }

    [Fact]
    public void Nothing_unasked_is_no_warning_and_nothing_tied_is_left_out()
    {
        Assert.Null(SketchRemoved.Warning([], ["equal: Arc1, Arc2"], ["D1@Sketch1 = 24 mm"]));
        string w = SketchRemoved.Warning(["Arc1 (circle)", "Arc2 (circle)"], [], [])!;
        Assert.Contains("2 segments not named in the call", w, StringComparison.Ordinal);
        Assert.DoesNotContain("Relations", w, StringComparison.Ordinal);
        Assert.DoesNotContain("dimension(s)", w, StringComparison.Ordinal);
    }

    [Fact]
    public void A_long_list_is_cut_after_four()
    {
        string w = SketchRemoved.Warning(["Arc1 (circle)"], ["r1", "r2", "r3", "r4", "r5", "r6"], [])!;
        Assert.Contains("r4; and 2 more", w, StringComparison.Ordinal);
        Assert.DoesNotContain("r5;", w, StringComparison.Ordinal);
    }

    [Fact]
    public void A_relation_or_dimension_deleted_alone_warns_only_of_what_was_not_named()
    {
        // S184 (b): sketch_delete of a relation by its id or a dimension by its name.
        Assert.Null(SketchRemoved.Others([]));
        string w = SketchRemoved.Others(["relation R0a1b2c3d (offsetedge: Line1, face F2)", "dimension D1@Sketch2 = 0 mm"])!;
        Assert.Equal("sketch_delete also removed what was not named in the call: relation R0a1b2c3d (offsetedge: Line1, face F2); " +
                     "dimension D1@Sketch2 = 0 mm. What it sized or held may now be under-defined: sketch_info shows what is left.", w);
    }
}
