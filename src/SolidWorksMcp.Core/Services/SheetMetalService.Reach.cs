using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

public sealed partial class SheetMetalService
{
    /// <summary>S247: the surfaces of the bodies' faces, read before a feature, for <see cref="MadeFaces"/>.</summary>
    private static List<SurfaceKey?> Surfaces(IEnumerable<IBody2> bodies) => bodies.SelectMany(b => b.Faces()).Select(Key).ToList();

    /// <summary>
    /// S247: the faces after a feature that lie on a surface no face lay on before (a flange's wall and end, a bent leg and
    /// its bend), with the feature's own faces (a sketched bend has none: its GetFaces is empty, VERIFIED live).
    /// </summary>
    private static List<IFace2> MadeFaces(List<SurfaceKey?> before, Snapshot after, IFeature? main)
    {
        var faces = after.BodyList.SelectMany(b => b.Faces()).ToList();
        var made = SurfaceKey.New(before, faces.Select(Key).ToList(), BodyKit.PosTol).Select(i => faces[i]).ToList();
        if (main is not null) made.AddRange(main.BdFaces());
        return made;
    }

    /// <summary>The surface a face lies on; null when it can't be read (then the face counts as new).</summary>
    private static SurfaceKey? Key(IFace2 f)
    {
        try
        {
            if (f.Surface() is not ISurface s) return null;
            switch (Topology.SurfaceKind(s))
            {
                case "plane":
                {
                    var p = ComArgs.Doubles((object?)s.PlaneParams); // normal, point
                    return p.Length >= 6 ? new SurfaceKey("plane", Vec3.From(p), Vec3.From(p, 3)) : null;
                }
                case "cylinder":
                {
                    var p = ComArgs.Doubles((object?)s.CylinderParams); // origin, axis, radius
                    return p.Length >= 7 ? new SurfaceKey("cylinder", Vec3.From(p, 3), Vec3.From(p), p[6]) : null;
                }
                case "cone":
                {
                    var p = ComArgs.Doubles((object?)s.ConeParams); // origin, axis, radius, half angle
                    return p.Length >= 8 ? new SurfaceKey("cone", Vec3.From(p, 3), Vec3.From(p), p[6], p[7]) : null;
                }
                case "torus":
                {
                    var p = ComArgs.Doubles((object?)s.TorusParams); // centre, axis, major, minor radius
                    return p.Length >= 8 ? new SurfaceKey("torus", Vec3.From(p, 3), Vec3.From(p), p[6], p[7]) : null;
                }
                case "sphere":
                {
                    var p = ComArgs.Doubles((object?)s.SphereParams); // centre, radius
                    return p.Length >= 4 ? new SurfaceKey("sphere", Vec3.UnitZ, Vec3.From(p), p[3]) : null;
                }
                default:
                    return null;
            }
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex) && ex is COMException or InvalidCastException)
        {
            return null;
        }
    }

    /// <summary>
    /// S247: how far the faces a flange made reach along each edge's sheet-face normal from that edge (the least of the
    /// edges'), and that normal; 0 when it made none.
    /// </summary>
    private static (double Reach, Vec3 Up) FlangeReach(List<IFace2> made, IReadOnlyList<EdgePlan> plans) =>
        plans.Select(p => (BodyKit.Span(made, p.S, p.Up).Max, p.Up)).MinBy(x => x.Max);
}
