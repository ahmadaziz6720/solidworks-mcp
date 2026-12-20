namespace SolidWorksMcp.Core.Services;

// Interop-free half of drw_center_marks' check of a call that added nothing (linked into the offline unit tests).

/// <summary>A full circle a view draws seen face-on: its centre and radius on the sheet (mm).</summary>
public readonly record struct SheetCircle(double X, double Y, double R);

/// <summary>
/// What one view showed a drw_center_marks call: marks it added, its face-on circles, where the marks on it now stand (sheet mm),
/// and how many of them gave no position.
/// </summary>
public sealed record CenterMarkView(string View, int Added, IReadOnlyList<SheetCircle> FaceOnCircles, IReadOnlyList<(double X, double Y)> Marks, int UnreadMarks = 0);

/// <summary>
/// The warning for a call that added no mark on a view that shows circular edges face-on with no mark on them (S262). A long
/// SOLIDWORKS session can come to add none, with no error, until it is restarted (S92's and S109's family of states); it cannot
/// be made live without ~30 drawings, so the rule is judged here. Circles are counted per centre, not per edge: a countersunk or
/// counterbored hole draws two or three concentric circles, a through hole may draw its far one too, and each hole takes one
/// mark. A centre is marked when a mark stands on it, so a hole marked already (S239) is not "no mark there", and a mark off
/// every hole does not cover one that has none. A mark whose position could not be read is taken to stand on one of the
/// centres left, so that an unread mark never makes the warning.
/// </summary>
internal static class CenterMarkRule
{
    /// <summary>Two circles whose centres are closer than this on the sheet (mm) are one hole's.</summary>
    public const double CentreTolMm = 0.05;

    /// <summary>The warning, or null when no view with face-on circles was left unmarked by a call that added nothing there.</summary>
    public static string? Judge(IReadOnlyList<CenterMarkView> views)
    {
        var bare = views.Where(v => v.Added == 0)
            .Select(v => (v.View, Centres: Centres(v.FaceOnCircles), v.Marks, v.UnreadMarks))
            .Select(v => (v.View, Total: v.Centres.Count, Unmarked: v.Centres.Count(c => !v.Marks.Any(m => OnCentre(m, c))) - v.UnreadMarks))
            .Where(v => v.Unmarked > 0).ToList();
        if (bare.Count == 0) return null;
        string list = string.Join(", ", bare.Select(v => $"'{v.View}' ({v.Total} hole centre(s) face-on, {v.Unmarked} with no mark)"));
        return $"drw_center_marks added no mark on {list}, which show circular edges face-on that carry no mark. " +
               "If those are holes, SOLIDWORKS may be in the state of a long session that stops adding center marks " +
               "(no error): save the open documents, restart SOLIDWORKS and repeat the call.";
    }

    /// <summary>
    /// Where a mark stands on the sheet (mm), from its ICenterMark.GetPosition (m): a point in the view's own axes (x right, y up
    /// on the sheet, z out of it), measured from the view's centre (IView.Position, m) in model units, so the view's scale
    /// (element 12 of its model-to-sheet transform) applies. Not model coordinates: in a front view of a part centred on its
    /// origin the two agree, in a top or right view they do not (S262, read live on 2023 SP3).
    /// </summary>
    public static (double X, double Y) MarkOnSheet(double[] modelToSheet, double[] viewPosition, double[] markPosition)
    {
        double s = modelToSheet.Length >= 13 && modelToSheet[12] != 0 ? modelToSheet[12] : 1;
        return ((viewPosition[0] + s * markPosition[0]) * 1000, (viewPosition[1] + s * markPosition[1]) * 1000);
    }

    /// <summary>The circles grouped by centre (concentric ones as one), each with its smallest radius.</summary>
    internal static List<SheetCircle> Centres(IReadOnlyList<SheetCircle> circles)
    {
        var l = new List<SheetCircle>();
        foreach (var c in circles)
        {
            int i = l.FindIndex(g => Math.Abs(g.X - c.X) < CentreTolMm && Math.Abs(g.Y - c.Y) < CentreTolMm);
            if (i < 0) l.Add(c);
            else if (c.R < l[i].R) l[i] = l[i] with { R = c.R };
        }
        return l;
    }

    /// <summary>A mark stands on a centre when it lies within half the hole's smallest circle of it (at least the centre tolerance).</summary>
    private static bool OnCentre((double X, double Y) m, SheetCircle c) =>
        Math.Sqrt((m.X - c.X) * (m.X - c.X) + (m.Y - c.Y) * (m.Y - c.Y)) <= Math.Max(CentreTolMm, c.R / 2);
}
