using SolidWorksMcp.Core.Geometry;

namespace SolidWorksMcp.Core.Services;

// Pure geometry for the sheet-metal tools' growth check (no SOLIDWORKS types; linked into the offline unit tests).

/// <summary>
/// The surface a face lies on, without its bounds (S247): a plane (<see cref="Dir"/> its normal, <see cref="Point"/> on
/// it), or a cylinder, cone or torus (<see cref="Dir"/> the axis, <see cref="Point"/> on it, <see cref="Radius"/> and
/// <see cref="Radius2"/>: the cone's half angle, the torus' minor radius), or a sphere (<see cref="Point"/> its centre).
/// A face on a surface no face of the part lay on before a feature is one the feature made or moved: a flange's wall, a
/// bent leg. The part's box missed those when they stayed inside it (a pan's second pair of flanges, a bend back toward
/// the first leg); the reach of these faces does not.
/// </summary>
internal readonly record struct SurfaceKey(string Kind, Vec3 Dir, Vec3 Point, double Radius = 0, double Radius2 = 0)
{
    /// <summary>Same surface within <paramref name="tol"/> (m) and 1e-6 rad. Any other kind is never the same, so its faces count as new.</summary>
    public bool Same(SurfaceKey o, double tol)
    {
        if (Kind != o.Kind) return false;
        switch (Kind)
        {
            case "plane":
                return Dir.IsParallelTo(o.Dir) && Math.Abs((o.Point - Point).Dot(Dir.Normalized())) <= tol;
            case "cylinder" or "cone" or "torus":
            {
                if (!Dir.IsParallelTo(o.Dir) || Math.Abs(Radius - o.Radius) > tol || Math.Abs(Radius2 - o.Radius2) > tol) return false;
                var ax = Dir.Normalized();
                var off = o.Point - Point;
                var across = off - ax * off.Dot(ax);
                if (across.Length > tol) return false; // not on one axis line
                // A cone's or torus' apex/centre sits at one place on its axis; a cylinder's point may be anywhere on it.
                return Kind == "cylinder" || Math.Abs(off.Dot(ax)) <= tol;
            }
            case "sphere":
                return Point.DistanceTo(o.Point) <= tol && Math.Abs(Radius - o.Radius) <= tol;
            default:
                return false;
        }
    }

    /// <summary>The indexes of <paramref name="after"/> whose surface matches none of <paramref name="before"/> (a null key: unknown, so new).</summary>
    public static List<int> New(IReadOnlyList<SurfaceKey?> before, IReadOnlyList<SurfaceKey?> after, double tol)
    {
        var known = before.Where(k => k is not null).Select(k => k!.Value).ToList();
        var list = new List<int>();
        for (int i = 0; i < after.Count; i++)
            if (after[i] is not SurfaceKey k || !known.Any(b => b.Same(k, tol))) list.Add(i);
        return list;
    }
}
