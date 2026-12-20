using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>drw_center_marks' warning for a call that added nothing on a view with face-on circles (S262).</summary>
public class CenterMarkRuleTests
{
    private static CenterMarkView View(string name, int added, SheetCircle[] circles, params (double X, double Y)[] marks) =>
        new(name, added, circles, marks);

    private static SheetCircle C(double x, double y, double r) => new(x, y, r);

    [Fact]
    public void A_call_that_added_nothing_on_a_view_with_unmarked_face_on_circles_warns_and_names_the_restart()
    {
        // The long session's state: a plain hole seen face-on, 0 added, no mark on it, no error.
        var w = CenterMarkRule.Judge([View("Drawing View1", 0, [C(100, 80, 5)])]);
        Assert.NotNull(w);
        Assert.Contains("'Drawing View1'", w);
        Assert.Contains("long session", w);
        Assert.Contains("restart SOLIDWORKS", w);
    }

    [Fact]
    public void A_view_whose_face_on_circles_are_all_marked_already_gives_no_warning()
    {
        // S239: the holes were marked before; the call left them as they were.
        Assert.Null(CenterMarkRule.Judge([View("Drawing View1", 0, [C(10, 10, 3), C(30, 10, 3), C(50, 10, 3)], (10, 10), (30, 10), (50, 10))]));
    }

    [Fact]
    public void Countersunk_holes_two_circles_on_one_centre_each_with_their_marks_give_no_warning()
    {
        // S262 failed on a 1:2 view of four plain and six countersunk through holes, every hole marked: the countersink's rim
        // and the bore seen through it are two circles on one centre, so 16 circles against 10 marks warned of a restart.
        var circles = new List<SheetCircle>();
        var marks = new List<(double, double)>();
        for (int i = 0; i < 4; i++) { circles.Add(C(20 + 15 * i, 20, 2.25)); marks.Add((20 + 15 * i, 20)); }
        for (int i = 0; i < 6; i++)
        {
            double x = 20 + 12 * i, y = 60;
            circles.Add(C(x, y, 2.0));
            circles.Add(C(x + 1e-7, y - 1e-7, 4.0)); // the rim: concentric, read with a rounding error
            marks.Add((x, y));
        }
        Assert.Equal(16, circles.Count);
        Assert.Null(CenterMarkRule.Judge([new CenterMarkView("Drawing View1", 0, circles, marks)]));
    }

    [Fact]
    public void A_through_hole_whose_far_circle_shows_and_a_counterbore_count_as_one_centre_each()
    {
        // The far circle of a through hole (same radius, same centre on the sheet) and a counterbore's two circles.
        Assert.Null(CenterMarkRule.Judge([View("Drawing View1", 0, [C(40, 40, 3), C(40, 40, 3), C(70, 40, 2.2), C(70, 40, 4)], (40, 40), (70, 40))]));
    }

    [Fact]
    public void A_mark_off_every_hole_does_not_cover_an_unmarked_one()
    {
        // As many marks as circles, but one mark stands where no hole is: the hole at (60, 20) carries none.
        var w = CenterMarkRule.Judge([View("Drawing View1", 0, [C(20, 20, 3), C(60, 20, 3)], (20, 20), (120, 90))]);
        Assert.NotNull(w);
        Assert.Contains("'Drawing View1' (2 hole centre(s) face-on, 1 with no mark)", w);
    }

    [Fact]
    public void A_mark_whose_position_could_not_be_read_is_not_taken_for_a_missing_one()
    {
        Assert.Null(CenterMarkRule.Judge([new CenterMarkView("Drawing View1", 0, [C(20, 20, 3), C(60, 20, 3)], [(20, 20)], UnreadMarks: 1)]));
        var w = CenterMarkRule.Judge([new CenterMarkView("Drawing View1", 0, [C(20, 20, 3), C(60, 20, 3), C(90, 20, 3)], [(20, 20)], UnreadMarks: 1)]);
        Assert.Contains("(3 hole centre(s) face-on, 1 with no mark)", w);
    }

    [Fact]
    public void A_view_that_got_marks_or_shows_no_face_on_circle_gives_no_warning()
    {
        Assert.Null(CenterMarkRule.Judge([View("Drawing View1", 2, [C(10, 10, 3), C(30, 10, 3)], (10, 10), (30, 10))]));
        Assert.Null(CenterMarkRule.Judge([View("Drawing View2", 0, [])]));
        Assert.Null(CenterMarkRule.Judge([]));
    }

    // ---- where a mark stands: the views of a 120 x 80 x 60 block (z from 0 to 60, box centre (0, 0, 30)), read live on 2023 SP3,
    // with a countersunk M4, a counterbored M4 and a Ø6 drilled through hole along each axis. Per view: the model-to-sheet
    // transform (ArrayData, m), the view's position (m), each hole's centre on its face (model mm) with its circles' radii
    // (model mm), and each mark's ICenterMark.GetPosition(0) (m) as SOLIDWORKS gave it.

    public static TheoryData<string> Views => ["front 1:1", "top 1:1", "right 1:1", "front 1:2", "top 1:2 moved", "right 1:2"];

    private static (double[] Xf, double[] Pos, (double[] At, double[] R)[] Holes, double[][] Marks) Case(string view) => view switch
    {
        "front 1:1" => ([1, 0, 0, 0, 1, 0, 0, 0, 1, 0.2525, 0.2157, -0.03, 1, 0, 0, 0], [0.2525, 0.2157],
            [([-45, 25, 60], [4.6, 2.25]), ([-25, 25, 60], [4, 2.25]), ([-5, 25, 60], [3])],
            [[-0.045, 0.025, 0.02765], [-0.025, 0.025, 0.03], [-0.005, 0.025, 0.03]]),
        "top 1:1" => ([1, 0, 0, 0, 0, 1, 0, -1, 0, 0.2525, 0.1607, 0, 1, 0, 0, 0], [0.2525, 0.1307],
            [([15, 40, 15], [4.6, 2.25]), ([35, 40, 15], [4, 2.25]), ([52, 40, 15], [3])],
            [[0.015, 0.015, 0.03765], [0.035, 0.015, 0.04], [0.052, 0.015, 0.04]]),
        "right 1:1" => ([0, 0, 1, 0, 1, 0, -1, 0, 0, 0.1775, 0.2157, 0, 1, 0, 0, 0], [0.1475, 0.2157],
            [([60, -25, 27], [4.6, 2.25]), ([60, -25, 40], [4, 2.25]), ([60, -25, 52], [3])],
            [[0.003, -0.025, 0.05765], [-0.010, -0.025, 0.06], [-0.022, -0.025, 0.06]]),
        "front 1:2" => ([1, 0, 0, 0, 1, 0, 0, 0, 1, 0.2375, 0.2007, -0.015, 0.5, 0, 0, 0], [0.2375, 0.2007],
            [([-45, 25, 60], [4.6, 2.25]), ([-25, 25, 60], [4, 2.25]), ([-5, 25, 60], [3])],
            [[-0.045, 0.025, 0.02765], [-0.025, 0.025, 0.03], [-0.005, 0.025, 0.03]]),
        "top 1:2 moved" => ([1, 0, 0, 0, 0, 1, 0, -1, 0, 0.33, 0.075, 0, 0.5, 0, 0, 0], [0.33, 0.06],
            [([15, 40, 15], [4.6, 2.25]), ([35, 40, 15], [4, 2.25]), ([52, 40, 15], [3])],
            [[0.015, 0.015, 0.03765], [0.035, 0.015, 0.04], [0.052, 0.015, 0.04]]),
        "right 1:2" => ([0, 0, 1, 0, 1, 0, -1, 0, 0, 0.1925, 0.2007, 0, 0.5, 0, 0, 0], [0.1775, 0.2007],
            [([60, -25, 27], [4.6, 2.25]), ([60, -25, 40], [4, 2.25]), ([60, -25, 52], [3])],
            [[0.003, -0.025, 0.05765], [-0.010, -0.025, 0.06], [-0.022, -0.025, 0.06]]),
        _ => throw new ArgumentException(view),
    };

    /// <summary>The view as drw_center_marks reads it: the holes' circles through the transform (as FaceOnCircles), the marks through MarkOnSheet.</summary>
    private static CenterMarkView Seen(string view, int dropMark = -1)
    {
        var (xf, pos, holes, marks) = Case(view);
        var t = new SolidWorksMcp.Core.Geometry.Xform(xf);
        double s = xf[12];
        var circles = holes.SelectMany(h => h.R.Select(r =>
        {
            var c = t.ApplyPoint(SolidWorksMcp.Core.Geometry.Vec3.From(h.At) * 0.001);
            return C(c.X * 1000, c.Y * 1000, r * s);
        })).ToList();
        var on = marks.Where((_, i) => i != dropMark).Select(m => CenterMarkRule.MarkOnSheet(xf, pos, m)).ToList();
        return new CenterMarkView("Drawing View2", 0, circles, on);
    }

    [Theory]
    [MemberData(nameof(Views))]
    public void Every_hole_marked_gives_no_warning_in_any_view_direction(string view)
    {
        // S262 failed on a top view (up -Z): GetPosition was taken for model coordinates and matched no centre, "6 with no mark".
        Assert.Null(CenterMarkRule.Judge([Seen(view)]));
    }

    [Theory]
    [MemberData(nameof(Views))]
    public void One_hole_left_without_its_mark_is_named_in_any_view_direction(string view)
    {
        var w = CenterMarkRule.Judge([Seen(view, dropMark: 1)]);
        Assert.NotNull(w);
        Assert.Contains("'Drawing View2' (3 hole centre(s) face-on, 1 with no mark)", w);
    }

    [Fact]
    public void A_marks_position_is_the_views_position_plus_its_view_axes_point_at_the_view_scale()
    {
        // Read live: GetPosition is in the view's axes (x right, y up), from the view's centre, in model units (not scaled).
        var (xf, pos, _, marks) = Case("top 1:2 moved");
        var (x, y) = CenterMarkRule.MarkOnSheet(xf, pos, marks[0]);
        Assert.Equal(337.5, x, 1e-6);
        Assert.Equal(67.5, y, 1e-6);
        (xf, pos, _, marks) = Case("right 1:1");
        (x, y) = CenterMarkRule.MarkOnSheet(xf, pos, marks[0]);
        Assert.Equal(150.5, x, 1e-6);
        Assert.Equal(190.7, y, 1e-6);
    }

    [Fact]
    public void Only_the_views_left_bare_are_named_and_some_marked_holes_do_not_hide_an_unmarked_one()
    {
        var w = CenterMarkRule.Judge([
            View("Drawing View1", 4, [C(10, 10, 3), C(30, 10, 3), C(10, 30, 3), C(30, 30, 3)], (10, 10), (30, 10), (10, 30), (30, 30)),
            View("Drawing View2", 0, [C(200, 10, 3), C(220, 10, 3)]),
            View("Drawing View3", 0, [C(300, 10, 3), C(320, 10, 3), C(340, 10, 3)], (300, 10)),
        ]);
        Assert.NotNull(w);
        Assert.DoesNotContain("Drawing View1", w);
        Assert.Contains("'Drawing View2'", w);
        Assert.Contains("'Drawing View3' (3 hole centre(s) face-on, 2 with no mark)", w);
    }
}
