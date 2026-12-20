using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>drw_center_marks' warning for a call that added nothing on a view with face-on circles (S262).</summary>
public class CenterMarkRuleTests
{
    [Fact]
    public void A_call_that_added_nothing_on_a_view_with_unmarked_face_on_circles_warns_and_names_the_restart()
    {
        // The long session's state: a plain hole seen face-on, 0 added, no mark on it, no error.
        var w = CenterMarkRule.Judge([new("Drawing View1", Added: 0, AlreadyMarked: 0, MarksNow: 0, FaceOnCircles: 1)]);
        Assert.NotNull(w);
        Assert.Contains("'Drawing View1'", w);
        Assert.Contains("long session", w);
        Assert.Contains("restart SOLIDWORKS", w);
    }

    [Fact]
    public void A_view_whose_face_on_circles_are_all_marked_already_gives_no_warning()
    {
        // S239: the holes were marked before; the call left them as they were.
        Assert.Null(CenterMarkRule.Judge([new("Drawing View1", 0, AlreadyMarked: 3, MarksNow: 3, FaceOnCircles: 3)]));
        // The marks counted on the view cover the circles even when none was matched as a second mark.
        Assert.Null(CenterMarkRule.Judge([new("Drawing View1", 0, 0, MarksNow: 2, FaceOnCircles: 2)]));
    }

    [Fact]
    public void A_view_that_got_marks_or_shows_no_face_on_circle_gives_no_warning()
    {
        Assert.Null(CenterMarkRule.Judge([new("Drawing View1", Added: 2, 0, 2, 2)]));
        Assert.Null(CenterMarkRule.Judge([new("Drawing View2", Added: 0, 0, 0, FaceOnCircles: 0)]));
        Assert.Null(CenterMarkRule.Judge([]));
    }

    [Fact]
    public void Only_the_views_left_bare_are_named_and_some_marked_holes_do_not_hide_an_unmarked_one()
    {
        var w = CenterMarkRule.Judge([
            new("Drawing View1", 4, 0, 4, 4),
            new("Drawing View2", 0, 0, 0, 2),
            new("Drawing View3", 0, AlreadyMarked: 1, MarksNow: 1, FaceOnCircles: 3),
        ]);
        Assert.NotNull(w);
        Assert.DoesNotContain("Drawing View1", w);
        Assert.Contains("'Drawing View2'", w);
        Assert.Contains("'Drawing View3'", w);
    }
}
