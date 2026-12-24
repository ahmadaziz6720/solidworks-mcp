using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S303: the contour of a finished sketch read for model_review and beside a rebuild error, without changing anything:
/// whether it closes, crosses itself or is open, and the segments a converted loop gained (<see cref="SketchLoops"/>).
/// </summary>
internal sealed record SketchContourState(int Closed, int Open, string? Problem, IReadOnlyList<string> Gained)
{
    /// <summary>A sketch's regions, contours and relations take 50 to 300 ms each, this 1 to 2 ms (2023): false for a sound one.</summary>
    public static bool Broken(ISketch s) =>
        !s.Is3D() && Check(s, out _, out _) is not ((int)swSketchCheckFeatureStatus_e.swSketchCheckFeatureStatus_OK
            or (int)swSketchCheckFeatureStatus_e.swSketchCheckFeatureStatus_EmptySketch);

    /// <summary>
    /// The check for no feature in particular (UNSET): one open contour alone reads OK (a path, a thin wall, a cut on one
    /// side of a line), and a sketch whose feature uses selected contours reads those only (VERIFIED on 2023).
    /// </summary>
    private static int Check(ISketch s, out int open, out int closed)
    {
        open = closed = 0;
        return s.CheckFeatureUse((int)swSketchCheckFeatureProfileUsage_e.swSketchCheckFeature_UNSET, ref open, ref closed);
    }

    /// <summary>Null for a 3D sketch and one without contours.</summary>
    public static SketchContourState? Read(ISketch s)
    {
        if (s.Is3D()) return null;
        int status = Check(s, out int open, out int closed);
        if (status == (int)swSketchCheckFeatureStatus_e.swSketchCheckFeatureStatus_EmptySketch) return null;
        if (status == (int)swSketchCheckFeatureStatus_e.swSketchCheckFeatureStatus_OK) return new(closed, open, null, []);
        (closed, open) = Count(s);
        string problem = Enum.IsDefined(typeof(swSketchCheckFeatureStatus_e), status)
            ? ((swSketchCheckFeatureStatus_e)status).ToString().Replace("swSketchCheckFeatureStatus_", "") : $"status {status}";
        return new(closed, open, problem, SketchLoops.Gained(LoopSegments(s)));
    }

    /// <summary>The check counts nothing when it fails: the sketch's contours tell, each closed or not.</summary>
    public static (int Closed, int Open) Count(ISketch s)
    {
        var contours = ComArgs.Objects<ISketchContour>((object?)s.GetSketchContours());
        int closed = contours.Count(c => c.IsClosed());
        return (closed, contours.Count - closed);
    }

    private static List<LoopSegment> LoopSegments(ISketch s) =>
        WithEnds(s.Segments().Where(x => x.SkRelations().Any(r => r.GetRelationType() == (int)swConstraintType_e.swConstraintType_OFFSETEDGE)));

    /// <summary>S314: the segments that make the profile (no construction) and have two ends.</summary>
    public static List<LoopSegment> ProfileSegments(ISketch s) => WithEnds(s.Segments().Where(x => !x.ConstructionGeometry));

    private static List<LoopSegment> WithEnds(IEnumerable<ISketchSegment> segments)
    {
        var list = new List<LoopSegment>();
        foreach (var x in segments)
        {
            var ends = SketchRelations.Ends(x).Where(e => e.Which != "centre").Select(e => (e.P.X, e.P.Y)).ToList();
            var id = ComArgs.Ints((object?)x.GetID());
            if (ends.Count == 2 && id.Length == 2) list.Add(new(x.GetName(), x.GetType(), id[1], x.ConstructionGeometry, ends[0], ends[1]));
        }
        return list;
    }

    /// <summary>
    /// Whether the feature needs its sketch to close: an extrude or a revolve that is no thin wall and took the whole
    /// sketch, not contours selected in it. Read without AccessSelections, as the definition is elsewhere.
    /// </summary>
    public static bool NeedsClosed(IFeature f) => f.Definition() switch
    {
        IExtrudeFeatureData2 x => !x.IsThinFeature() && x.GetContoursCount() == 0,
        IRevolveFeatureData2 r => !r.IsThinFeature() && r.GetContoursCount() == 0,
        _ => false,
    };

    /// <summary>
    /// S179 (c): beside a rebuild error of a sketch, or of an extrude or revolve on one: "its sketch 'Sketch2' closes but
    /// crosses or touches itself (EntUnspecBad); no relation of it has lost its reference", so an outline folded over itself
    /// (error 51, swSketchErrorExtRefFail) is not read as a lost reference. Null when there is nothing to tell.
    /// </summary>
    public static string? OfFault(IFeature f)
    {
        try
        {
            bool sketch = f.GetTypeName2() == "ProfileFeature";
            var own = sketch ? f : Tree.Children(f).FirstOrDefault(c => c.GetTypeName2() == "ProfileFeature");
            if (own?.Specific() is not ISketch s || Read(s) is not { } state) return null;
            string? what = sketch || NeedsClosed(f) ? SketchLoops.Describe(state.Closed, state.Open, state.Problem) : null;
            string? gained = state.Gained.Count == 0 ? null : $"gained {SketchLoops.Count(state.Gained)} in a loop converted from the model";
            if (what is null && gained is null) return null;
            string lost = SketchRelations.Dangling(s).Count == 0 ? "no relation of it has lost its reference" : "a relation of it has lost its reference";
            return $"{(sketch ? "the sketch" : $"its sketch '{own.Name}'")} {string.Join(" and ", new[] { what, gained }.Where(x => x is not null))}; {lost}";
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; /* the error itself is told */ }
    }
}
