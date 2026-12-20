namespace SolidWorksMcp.Core.Services;

// Interop-free half of drw_center_marks' check of a call that added nothing (linked into the offline unit tests).

/// <summary>What one view showed a drw_center_marks call: marks it added, holes it found marked already (S239), its marks now, its face-on circles.</summary>
public sealed record CenterMarkView(string View, int Added, int AlreadyMarked, int MarksNow, int FaceOnCircles);

/// <summary>
/// The warning for a call that added no mark on a view that shows circular edges face-on with no mark on them (S262). A long
/// SOLIDWORKS session can come to add none, with no error, until it is restarted (S92's and S109's family of states); it cannot
/// be made live without ~30 drawings, so the rule is judged here. A hole already marked is not "no mark there": a view whose
/// marks (those found already, or those on it now) cover every face-on circle gives no warning.
/// </summary>
internal static class CenterMarkRule
{
    /// <summary>The warning, or null when no view with face-on circles was left unmarked by a call that added nothing there.</summary>
    public static string? Judge(IReadOnlyList<CenterMarkView> views)
    {
        var bare = views.Where(v => v.Added == 0 && v.FaceOnCircles > 0 && Math.Max(v.AlreadyMarked, v.MarksNow) < v.FaceOnCircles).ToList();
        if (bare.Count == 0) return null;
        string list = string.Join(", ", bare.Select(v => $"'{v.View}' ({v.FaceOnCircles} face-on, {Math.Max(v.AlreadyMarked, v.MarksNow)} marked)"));
        return $"drw_center_marks added no mark on {list}, which show circular edges face-on that carry no mark. " +
               "If those are holes, SOLIDWORKS may be in the state of a long session that stops adding center marks " +
               "(no error): save the open documents, restart SOLIDWORKS and repeat the call.";
    }
}
