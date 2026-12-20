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
