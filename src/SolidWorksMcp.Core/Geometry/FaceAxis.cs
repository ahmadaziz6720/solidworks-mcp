using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;

namespace SolidWorksMcp.Core.Geometry;

/// <summary>
/// S243: the axis of a cylindrical or conical face, SOLIDWORKS' temporary axis, as the entity {type:"axis", at} gives. The
/// face itself will not do: SOLIDWORKS takes no coincident or parallel mate of it with a plane, a limit distance runs to its
/// wall, and a cone takes no distance at all. Geometry in the face's own coordinates (m): the middle of the face's length on
/// the axis, the direction, half that length.
/// </summary>
internal sealed record FaceAxis(ISldWorks App, IFace2 Face, Vec3 Mid, Vec3 Dir, double Half, double Radius)
{
    private const double LineTol = 1e-7; // m and rad: the axis read back is this face's

    /// <summary>The axis of a face; null when the face is neither a cylinder nor a cone.</summary>
    public static FaceAxis? Of(ISldWorks app, IFace2 face)
    {
        if (Topology.Describe(face) is not { Surface: "cylinder" or "cone", AxisOrigin: Vec3 o, Axis: Vec3 u } g) return null;
        var b = ComArgs.Doubles((object?)face.GetBox());
        double lo = 0, hi = 0;
        if (b.Length >= 6)
        {
            var along = Enumerable.Range(0, 8).Select(i => (new Vec3(b[(i & 1) == 0 ? 0 : 3], b[(i & 2) == 0 ? 1 : 4], b[(i & 4) == 0 ? 2 : 5]) - o).Dot(u)).ToList();
            (lo, hi) = (along.Min(), along.Max());
        }
        return new FaceAxis(app, face, o + u * ((lo + hi) / 2), u, (hi - lo) / 2, g.Radius ?? 0);
    }

    /// <summary>Whether the two axes are one line (both in the same coordinates).</summary>
    public bool SameLine(FaceAxis other) => OnLine(other.Mid, other.Mid + other.Dir * Math.Max(other.Half, 1e-3));

    private bool OnLine(Vec3 p, Vec3 q) =>
        (p - Mid).Cross(Dir).Length <= LineTol && (q - Mid).Cross(Dir).Length <= LineTol && p.DistanceTo(q) > 1e-9;

    /// <summary>
    /// Shows the temporary axes of a document, and of its entities' components, until disposed, where one is a face's axis: SOLIDWORKS picks only those shown,
    /// and disconnects the object picked when they are hidden or the selection is cleared, though hiding them leaves the
    /// selection (VERIFIED on 2023 SP3). Neither setting touches a document's save flag or update stamp.
    /// </summary>
    public static IDisposable? Show(IModelDoc2 doc, params Resolved?[] entities)
    {
        var axes = entities.Where(e => e?.Obj is FaceAxis).ToList();
        return axes.Count == 0 ? null : new Shown([doc, .. axes.Select(e => e!.Component?.AsmModelDoc())]);
    }

    private sealed class Shown : IDisposable
    {
        private readonly List<(IModelDoc2 Doc, int Pref, bool Was)> _set = [];

        public Shown(params IModelDoc2?[] docs)
        {
            foreach (var d in docs.OfType<IModelDoc2>())
            {
                Set(d, (int)swUserPreferenceToggle_e.swViewDisplayHideAllTypes, false);
                Set(d, (int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, true);
            }
        }

        private void Set(IModelDoc2 d, int pref, bool value)
        {
            bool was = d.GetUserPreferenceToggle(pref);
            if (was == value) return;
            _set.Add((d, pref, was));
            d.SetUserPreferenceToggle(pref, value);
        }

        public void Dispose()
        {
            foreach (var (d, pref, was) in Enumerable.Reverse(_set))
            {
                try { d.SetUserPreferenceToggle(pref, was); }
                catch (COMException) { /* the document is gone */ }
            }
        }
    }

    /// <summary>
    /// Selects the axis in <paramref name="doc"/>, the temporary axes shown (<see cref="Show"/>); false when it is not got.
    /// A pick goes through the screen and takes any axis there, so what it took is read back. With a pin in its hole the two
    /// axes lie on each other and a pick in the assembly gives either (VERIFIED), so a component's is picked in its part's own
    /// document and mapped (IComponent2.GetCorresponding). A part loaded only as a component has no view to pick in: the
    /// assembly is tried first there, then the part is given a window for the pick, which leaves it unchanged (VERIFIED);
    /// hiding the other component would mark the assembly changed.
    /// </summary>
    public bool Select(IModelDoc2 doc, IComponent2? component, bool append, int mark)
    {
        if (component is null) return PickIn(doc, Xform.Identity, null, append, mark);
        var part = component.AsmModelDoc();
        bool viewed = part?.View() is not null;
        if (viewed && ThroughPart(doc, part!, component, append, mark)) return true;
        if (PickIn(doc, component.AsmXformData() is { Length: >= 13 } t ? new Xform(t) : Xform.Identity, component, append, mark)) return true;
        if (part is null || viewed || part.Visible) return false;
        var active = (object?)App.ActiveDoc as IModelDoc2;
        part.Visible = true;
        try { return ThroughPart(doc, part, component, append, mark); }
        finally
        {
            part.Visible = false;
            if (active is not null && !ReferenceEquals((object?)App.ActiveDoc, active) && active.GetTitle() is { Length: > 0 } title &&
                ((object?)App.ActiveDoc as IModelDoc2)?.GetTitle() != title)
            {
                int err = 0;
                App.ActivateDoc3(title, false, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref err);
            }
        }
    }

    private bool ThroughPart(IModelDoc2 doc, IModelDoc2 part, IComponent2 component, bool append, int mark)
    {
        var sel = part.Sel();
        bool suspended = sel.SuspendSelection();
        try
        {
            if (!PickIn(part, Xform.Identity, null, false, 0) || Picked(part) is not { } own ||
                (object?)component.GetCorresponding(own) is not IFeature mapped) return false;
            int before = append ? doc.Sel().GetSelectedObjectCount2(-1) : 0;
            if (mapped.Select2(append, mark) && IsThis(doc, component)) return true;
            DropAfter(doc, before);
            return false;
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return false; } // picked in the assembly instead
        finally
        {
            part.ClearSelection2(true);
            if (suspended) sel.ResumeSelectionList();
        }
    }

    /// <summary>The axis selected last in a document.</summary>
    public static IFeature? Picked(IModelDoc2 doc)
    {
        var sel = doc.Sel();
        int n = sel.GetSelectedObjectCount2(-1);
        return n > 0 ? (object?)sel.GetSelectedObject6(n, -1) as IFeature : null;
    }

    /// <summary>Picks in the view as it stands, then in one square to the axis and zoomed to it, put back afterwards.</summary>
    private bool PickIn(IModelDoc2 doc, Xform toDoc, IComponent2? component, bool append, int mark)
    {
        if (PickAlong(doc, toDoc, component, append, mark)) return true;
        if (doc.View() is not { } view) return false;
        var (orientation, translation, scale) = (view.Orientation3, view.Translation3, view.Scale2);
        try
        {
            var u = toDoc.ApplyVector(Dir);
            var c = toDoc.ApplyPoint(Mid);
            double r = 1.2 * Math.Max(Half, Radius) + 1e-4;
            var (named, _) = new[]
            {
                (swStandardViews_e.swFrontView, Math.Abs(u.Z)), (swStandardViews_e.swTopView, Math.Abs(u.Y)), (swStandardViews_e.swRightView, Math.Abs(u.X)),
            }.MinBy(v => v.Item2);
            doc.ShowNamedView2("", (int)named);
            doc.ViewZoomTo2(c.X - r, c.Y - r, c.Z - r, c.X + r, c.Y + r, c.Z + r);
            return PickAlong(doc, toDoc, component, append, mark);
        }
        finally
        {
            if (orientation is not null) view.Orientation3 = orientation;
            if (translation is not null) view.Translation3 = translation;
            view.Scale2 = scale;
        }
    }

    private bool PickAlong(IModelDoc2 doc, Xform toDoc, IComponent2? component, bool append, int mark)
    {
        int before = append ? doc.Sel().GetSelectedObjectCount2(-1) : 0;
        foreach (double at in new[] { 0, 0.6, -0.6 })
        {
            var p = toDoc.ApplyPoint(Mid + Dir * (at * Half));
            bool ok = doc.Extension.SelectByID2("", "AXIS", p.X, p.Y, p.Z, append, mark, null, 0);
            if (ok && doc.Sel().GetSelectedObjectCount2(-1) == before + 1 && IsThis(doc, component)) return true;
            DropAfter(doc, before);
        }
        return false;
    }

    private static void DropAfter(IModelDoc2 doc, int keep)
    {
        var sel = doc.Sel();
        for (int n = sel.GetSelectedObjectCount2(-1); n > keep; n--) sel.DeSelect2(n, -1);
    }

    /// <summary>Whether the axis selected last is this face's: on its line (read in the part's coordinates) and of its component.</summary>
    private bool IsThis(IModelDoc2 doc, IComponent2? component)
    {
        if (Picked(doc)?.Specific() is not IRefAxis axis || axis.RefAxisEnds() is not { Length: >= 6 } e) return false;
        if (!OnLine(Vec3.From(e), Vec3.From(e, 3))) return false;
        if (component is null) return true;
        var sel = doc.Sel();
        return (object?)sel.GetSelectedObjectsComponent4(sel.GetSelectedObjectCount2(-1), -1) is IComponent2 of &&
               string.Equals(of.Name2, component.Name2, StringComparison.OrdinalIgnoreCase);
    }
}
