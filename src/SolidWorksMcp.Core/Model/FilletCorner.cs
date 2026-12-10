namespace SolidWorksMcp.Core.Model;

/// <summary>One corner of sketch_fillet's <c>corners</c>: the corner point [x,y] (sketch mm) and the radius there (mm).</summary>
public sealed class FilletCorner
{
    public required double[] At { get; set; }

    public required double RadiusMm { get; set; }
}
