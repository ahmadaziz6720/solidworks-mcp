using SolidWorksMcp.Core.Geometry;

namespace SolidWorksMcp.Core.Services;

// Pure geometry for sheetmetal_flatten and sheetmetal_export_flat (no SOLIDWORKS types; linked into the offline unit tests).

/// <summary>
/// The flat blank's own frame (S248): N the normal of its largest planar face, U along that face's longest straight edge
/// (made normal to N), V = N x U. Measured along U and V the blank's size does not depend on how it lies in the model,
/// and along N its thickness is the sheet's; the model's axis-aligned box gave a tilted flat a false size and thickness.
/// </summary>
public readonly record struct FlatFrame(Vec3 U, Vec3 V, Vec3 N)
{
    /// <summary>
    /// The frame of a face with unit <paramref name="normal"/> and straight edges (unit direction, length). Without a
    /// straight edge (a round blank), U is the model axis that lies flattest in the face's plane.
    /// </summary>
    public static FlatFrame? Of(Vec3 normal, IEnumerable<(Vec3 Dir, double Length)> lines)
    {
        var n = normal.Normalized();
        if (n.Length < 0.5) return null;
        Vec3? u = null;
        double best = 0;
        foreach (var (dir, len) in lines)
        {
            var inPlane = dir - n * dir.Dot(n);
            if (inPlane.Length < 1e-6 || len <= best) continue;
            best = len;
            u = inPlane.Normalized();
        }
        u ??= new[] { Vec3.UnitX, Vec3.UnitY, Vec3.UnitZ }.OrderBy(a => Math.Abs(a.Dot(n))).Select(a => (a - n * a.Dot(n)).Normalized()).First();
        return new FlatFrame(u.Value, n.Cross(u.Value).Normalized(), n);
    }

    /// <summary>The three axes, U, V, N.</summary>
    public Vec3[] Axes => [U, V, N];

    /// <summary>
    /// The blank from its extents along U, V and N (m): its size [longer, shorter] and its thickness, in mm.
    /// </summary>
    public static (double[] SizeMm, double ThicknessMm) Blank(double alongU, double alongV, double alongN) =>
        ([Units.Mm(Math.Max(alongU, alongV)), Units.Mm(Math.Min(alongU, alongV))], Units.Mm(alongN));
}
