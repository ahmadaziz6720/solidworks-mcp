using System.Globalization;

namespace SolidWorksMcp.Core.Geometry;

/// <summary>
/// S178: the frame of a component's points. Results give them in the assembly's coordinates and say so
/// (<see cref="Assembly"/>); with a component, 'at' and 'near' are read in that component's own.
/// </summary>
public static class PointFrame
{
    /// <summary>The label of a result whose points are the assembly's. A part has one frame, and none is named.</summary>
    public const string Assembly = "assembly";

    /// <summary>"in box-1's coordinates".</summary>
    public static string In(string component) => $"in {component}'s coordinates";

    /// <summary>
    /// For a point (m) that found nothing: the frame it was read in and, where the two frames differ, the point to give
    /// when it was an assembly point. <paramref name="toLocal"/> takes the assembly's points to the component's.
    /// </summary>
    public static string Missed(string argName, Vec3 point, string component, Xform toLocal)
    {
        string read = $"{argName} [{Text(point)}] was read {In(component)}, as every point given with a component is.";
        return toLocal.IsIdentity(1e-9) ? read
            : $"{read} If it is a point of the assembly (as listings give them), pass [{Text(toLocal.ApplyPoint(point))}], or leave out the component.";
    }

    private static string Text(Vec3 m) =>
        string.Join(", ", Units.Mm(m).Select(v => (Math.Round(v, 3) + 0.0).ToString("0.###", CultureInfo.InvariantCulture)));
}
