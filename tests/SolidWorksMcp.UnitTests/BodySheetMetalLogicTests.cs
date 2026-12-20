using System.Globalization;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Services;
using SolidWorksMcp.Core.Verify;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>body_move's rotation readings (Euler orders, sign, translation order) and rigid-motion algebra.</summary>
public class BodyMotionTests
{
    private static readonly Vec3[] Points = [new(0.01, 0.02, -0.03), new(-0.05, 0.004, 0.06), new(0.1, -0.2, 0.3), Vec3.Zero];

    private static void AssertSame(Rot3 a, Rot3 b, double tol = 1e-12) => Assert.True(a.MaxDiff(b) < tol, $"{a} != {b}");

    private static void AssertSame(Motion a, Motion b, double tol = 1e-12)
    {
        foreach (var p in Points) Assert.True(a.Apply(p).DistanceTo(b.Apply(p)) < tol, $"{a.Apply(p)} != {b.Apply(p)}");
    }

    [Fact]
    public void Axis_angle_follows_the_right_hand_rule()
    {
        var r = Rot3.AxisAngle(Vec3.UnitZ, Math.PI / 2);
        Assert.True(r.Apply(Vec3.UnitX).DistanceTo(Vec3.UnitY) < 1e-12);
        AssertSame(Rot3.RotZ(Math.PI / 2), r);
        AssertSame(Rot3.RotX(0.7), Rot3.AxisAngle(Vec3.UnitX, 0.7));
        AssertSame(Rot3.RotY(-1.1), Rot3.AxisAngle(new Vec3(0, 2, 0), -1.1)); // the axis is normalized
        AssertSame(Rot3.Identity, r * r.Transpose());
    }

    [Theory]
    [InlineData(0.3, -0.4, 1.2)]
    [InlineData(-2.5, 0.1, 3.0)]
    [InlineData(0, 0, Math.PI / 2)]
    [InlineData(0.2, Math.PI / 2, 0.5)]  // gimbal lock of the x-y-z order
    [InlineData(0.2, -Math.PI / 2, -0.5)]
    public void Euler_angles_round_trip_in_both_orders(double ax, double ay, double az)
    {
        foreach (var order in new[] { EulerOrder.Xyz, EulerOrder.Zyx })
        {
            var r = MoveMath.Euler(order, new Vec3(ax, ay, az));
            var back = MoveMath.Euler(order, MoveMath.Decompose(r, order));
            AssertSame(r, back, 1e-9);
        }
    }

    [Fact]
    public void An_arbitrary_axis_decomposes_into_angles_that_rebuild_it()
    {
        var r = Rot3.AxisAngle(new Vec3(1, 2, 3), 1.234);
        foreach (var order in new[] { EulerOrder.Xyz, EulerOrder.Zyx })
            AssertSame(r, MoveMath.Euler(order, MoveMath.Decompose(r, order)), 1e-9);
    }

    [Fact]
    public void A_principal_axis_rotation_needs_only_its_own_angle()
    {
        var want = new Motion(Rot3.AxisAngle(Vec3.UnitZ, Math.PI / 2), new Vec3(0.01, 0, 0), Vec3.Zero);
        var p = MoveMath.ParamsFor(want, MoveMath.Assumed);
        Assert.Equal(0, p.Angles.X, 12);
        Assert.Equal(0, p.Angles.Y, 12);
        Assert.Equal(Math.PI / 2, p.Angles.Z, 12);
        Assert.Equal(new Vec3(0.01, 0, 0), p.Point);
    }

    [Fact]
    public void Arguments_for_each_reading_reproduce_the_wanted_motion()
    {
        var want = new Motion(Rot3.AxisAngle(new Vec3(-1, 0.5, 2), 0.8), new Vec3(0.01, -0.02, 0.005), new Vec3(0.03, 0.0, -0.04));
        Assert.Equal(8, MoveMath.All.Count);
        Assert.Equal(MoveMath.Assumed, MoveMath.All[0]);
        foreach (var c in MoveMath.All)
            AssertSame(want, MoveMath.Applied(MoveMath.ParamsFor(want, c), c), 1e-9);
    }

    [Fact]
    public void Readings_differ_so_a_result_tells_which_one_SOLIDWORKS_used()
    {
        var want = new Motion(Rot3.AxisAngle(new Vec3(0, 0, 1), 0.5), Vec3.Zero, new Vec3(0.02, 0, 0));
        var p = MoveMath.ParamsFor(want, MoveMath.Assumed);
        var negated = MoveMath.Applied(p, MoveMath.Assumed with { Negated = true });
        var translateFirst = MoveMath.Applied(p, MoveMath.Assumed with { TranslateFirst = true });
        var probe = new Vec3(0.01, 0.01, 0);
        Assert.True(want.Apply(probe).DistanceTo(negated.Apply(probe)) > 1e-4);
        Assert.True(want.Apply(probe).DistanceTo(translateFirst.Apply(probe)) > 1e-4);
    }

    [Fact]
    public void Power_applies_the_motion_repeatedly()
    {
        var m = new Motion(Rot3.AxisAngle(Vec3.UnitY, 0.3), new Vec3(0.01, 0, 0.02), new Vec3(0, 0.005, 0));
        var p = new Vec3(0.04, 0.01, -0.02);
        Assert.True(m.Power(0).Apply(p).DistanceTo(p) < 1e-15);
        Assert.True(m.Power(3).Apply(p).DistanceTo(m.Apply(m.Apply(m.Apply(p)))) < 1e-12);
        var t = Motion.Translate(new Vec3(0.01, 0, 0));
        Assert.True(t.Power(4).Apply(Vec3.Zero).DistanceTo(new Vec3(0.04, 0, 0)) < 1e-15);
        Assert.False(t.Rotates());
        Assert.True(m.Rotates());
    }

    [Fact]
    public void Sampling_is_deterministic_and_bounded()
    {
        var pts = Enumerable.Range(0, 100).Select(i => new Vec3(i % 7, i, -i)).ToList();
        var a = MoveMath.Sample(pts, 10);
        var b = MoveMath.Sample(pts.AsEnumerable().Reverse().ToList(), 10);
        Assert.Equal(10, a.Count);
        Assert.Equal(a, b);
        Assert.Equal(3, MoveMath.Sample(pts.Take(3).ToList(), 10).Count);
        Assert.True(MoveMath.AllNear(a, pts, 1e-9));
        Assert.False(MoveMath.AllNear([new Vec3(0.5, 0.5, 0.5)], pts, 1e-3));
    }
}

/// <summary>The DXF summary sheetmetal_export_flat checks the exported flat pattern against.</summary>
public class DxfReaderTests
{
    private static string Dxf(params string[] entities) =>
        "  0\nSECTION\n  2\nHEADER\n  9\n$ACADVER\n  1\nAC1015\n  9\n$INSUNITS\n 70\n     4\n  0\nENDSEC\n" +
        "  0\nSECTION\n  2\nENTITIES\n" + string.Concat(entities) + "  0\nENDSEC\n  0\nEOF\n";

    private static string Line(double x1, double y1, double x2, double y2, string layer = "0", string? linetype = null) => string.Create(CultureInfo.InvariantCulture,
        $"  0\nLINE\n  8\n{layer}\n{(linetype is null ? "" : $"  6\n{linetype}\n")} 10\n{x1}\n 20\n{y1}\n 30\n0.0\n 11\n{x2}\n 21\n{y2}\n 31\n0.0\n");

    [Fact]
    public void A_rectangle_of_lines_gives_its_extents_units_and_counts()
    {
        var s = DxfReader.Parse(Dxf(Line(0, 0, 50, 0), Line(50, 0, 50, 30), Line(50, 30, 0, 30), Line(0, 30, 0, 0)));
        Assert.Equal("AC1015", s.Version);
        Assert.Equal(4, s.InsUnits);
        Assert.Equal(4, s.Entities["LINE"]);
        Assert.Equal(["0"], s.Layers);
        Assert.Equal([0, 0, 50, 30], s.Extents!);
        Assert.Equal([50, 30], s.Size!);
        Assert.Equal(0, s.BendLayerEntities);
        Assert.Null(s.AlignedSize); // along the axes: Size is the blank
    }

    [Fact]
    public void A_blank_written_turned_is_measured_along_its_longest_solid_line()
    {
        // S248: a 200 x 100 blank turned 30°, with a half-round tab of r 20 on its short side at u = 100 and a dashed
        // diagonal (223.6 long, longer than any edge) that must not set the direction.
        double c = Math.Cos(Math.PI / 6), s = Math.Sin(Math.PI / 6);
        (double X, double Y) R(double u, double v) => (u * c - v * s, u * s + v * c);
        string L((double X, double Y) a, (double X, double Y) b, string? lt = null) => Line(a.X, a.Y, b.X, b.Y, linetype: lt);
        var (ax, ay) = R(100, 0);
        string tab = string.Create(CultureInfo.InvariantCulture, $"  0\nARC\n  8\n0\n 10\n{ax}\n 20\n{ay}\n 40\n20\n 50\n-60\n 51\n120\n");
        var d = DxfReader.Parse(Dxf(L(R(-100, -50), R(100, -50)), L(R(100, -50), R(100, 50)), L(R(100, 50), R(-100, 50)), L(R(-100, 50), R(-100, -50)),
            L(R(-100, 50), R(100, -50), "HIDDEN"), tab));
        Assert.Equal(30, d.AlignedDeg!.Value, 6);
        Assert.Equal(220, d.AlignedSize![0], 6); // the tab's far point, at 30° in the file, counts
        Assert.Equal(100, d.AlignedSize[1], 6);
        Assert.True(d.Size![0] > 223, $"{d.Size[0]}"); // the file's own axes see it larger
    }

    [Fact]
    public void Arcs_count_only_the_quadrants_they_pass()
    {
        Assert.Equal([0, 90], DxfReader.ArcExtremeAngles(0, 90));
        Assert.Contains(360.0, DxfReader.ArcExtremeAngles(350, 10)); // passes 0°
        string arc = "  0\nARC\n  8\n0\n 10\n0\n 20\n0\n 40\n10\n 50\n0\n 51\n90\n";
        var s = DxfReader.Parse(Dxf(arc));
        Assert.Equal(0, s.Extents![0], 9);
        Assert.Equal(0, s.Extents[1], 9);
        Assert.Equal(10, s.Extents[2], 9);
        Assert.Equal(10, s.Extents[3], 9);
        string wrap = "  0\nARC\n  8\n0\n 10\n0\n 20\n0\n 40\n10\n 50\n350\n 51\n10\n";
        Assert.Equal(10, DxfReader.Parse(Dxf(wrap)).Extents![2], 9);
    }

    [Fact]
    public void Circles_polylines_and_bend_layers()
    {
        string circle = "  0\nCIRCLE\n  8\nGEOM\n 10\n5\n 20\n5\n 40\n2\n";
        string poly = "  0\nLWPOLYLINE\n  8\nGEOM\n 90\n3\n 10\n-1\n 20\n0\n 10\n4\n 20\n7\n 10\n2\n 20\n-3\n";
        var s = DxfReader.Parse(Dxf(circle, poly, Line(0, 1, 9, 1, "BENDLINES")));
        Assert.Equal(1, s.Entities["CIRCLE"]);
        Assert.Equal(1, s.Entities["LWPOLYLINE"]);
        Assert.Equal(["GEOM", "BENDLINES"], s.Layers);
        Assert.Equal(1, s.BendLayerEntities);
        Assert.Equal([-1, -3, 9, 7], s.Extents!);
    }

    [Fact]
    public void Dashed_lines_count_as_the_bend_lines_of_an_export_without_a_layer_map()
    {
        // As SOLIDWORKS 2025 writes a bent 80 x 40 blank: the outline Continuous, the bend line HIDDEN, all on layer 0.
        var s = DxfReader.Parse(Dxf(Line(20, -18.36, -20, -18.36, linetype: "HIDDEN"), Line(20, -40, -20, -40, linetype: "Continuous"),
            Line(-20, -40, -20, 40, linetype: "BYLAYER"), Line(-20, 40, 20, 40, linetype: "ByBlock"), Line(20, 40, 20, -40)));
        Assert.Equal(1, s.DashedEntities);
        Assert.Equal(0, s.BendLayerEntities);
        Assert.Equal(["0"], s.Layers);
        Assert.Equal([40, 80], s.Size!);
        Assert.Equal(1, DxfReader.Parse(WithBlock("  0\nINSERT\n  8\n0\n  2\nFLAT\n 10\n0\n 20\n0\n", dashedLine: true)).DashedEntities);
    }

    [Fact]
    public void Text_that_is_not_a_DXF_has_no_geometry()
    {
        var s = DxfReader.Parse("hello\nworld\n");
        Assert.Empty(s.Entities);
        Assert.Null(s.Extents);
        Assert.Null(s.Size);
        Assert.Null(s.Version);
    }

    /// <summary>A DXF whose geometry is a block (base point <paramref name="baseX"/>, 0) inserted once; its bend line on a BEND layer, or dashed on layer 0.</summary>
    private static string WithBlock(string insert, double baseX = 0, bool dashedLine = false) =>
        "  0\nSECTION\n  2\nHEADER\n  9\n$ACADVER\n  1\nAC1015\n  0\nENDSEC\n" +
        "  0\nSECTION\n  2\nBLOCKS\n" +
        string.Create(CultureInfo.InvariantCulture, $"  0\nBLOCK\n  8\n0\n  2\nFLAT\n 70\n0\n 10\n{baseX}\n 20\n0.0\n 30\n0.0\n  3\nFLAT\n") +
        Line(0, 0, 50, 0) + Line(50, 0, 50, 30) + Line(50, 30, 0, 30) + Line(0, 30, 0, 0) +
        (dashedLine ? Line(0, 10, 50, 10, linetype: "PHANTOM") : Line(0, 10, 50, 10, "BEND_LINES")) +
        "  0\nENDBLK\n  8\n0\n  0\nENDSEC\n" +
        "  0\nSECTION\n  2\nENTITIES\n" + insert + "  0\nENDSEC\n  0\nEOF\n";

    [Fact]
    public void An_inserted_block_counts_with_its_insertion_point()
    {
        var s = DxfReader.Parse(WithBlock("  0\nINSERT\n  8\n0\n  2\nFLAT\n 10\n100\n 20\n5\n 30\n0\n"));
        Assert.Equal(1, s.Entities["INSERT"]);
        Assert.False(s.Entities.ContainsKey("LINE")); // the lines live in the block
        Assert.Equal(5, s.InsertedEntities);
        Assert.Equal(1, s.BendLayerEntities);
        Assert.Contains("BEND_LINES", s.Layers);
        Assert.Equal([100, 5, 150, 35], s.Extents!);
        Assert.Equal([50, 30], s.Size!);
    }

    [Fact]
    public void An_inserted_block_is_rotated_scaled_and_moved_by_its_base_point()
    {
        var rotated = DxfReader.Parse(WithBlock("  0\nINSERT\n  8\n0\n  2\nFLAT\n 10\n0\n 20\n0\n 50\n90\n"));
        Assert.Equal(30, rotated.Size![0], 9); // width and height swap
        Assert.Equal(50, rotated.Size[1], 9);
        var scaled = DxfReader.Parse(WithBlock("  0\nINSERT\n  8\n0\n  2\nFLAT\n 10\n0\n 20\n0\n 41\n2\n 42\n2\n"));
        Assert.Equal([100, 60], scaled.Size!);
        var based = DxfReader.Parse(WithBlock("  0\nINSERT\n  8\n0\n  2\nFLAT\n 10\n0\n 20\n0\n", baseX: 25));
        Assert.Equal([-25, 0, 25, 30], based.Extents!);
        var unknown = DxfReader.Parse(WithBlock("  0\nINSERT\n  8\n0\n  2\nOTHER\n 10\n0\n 20\n0\n"));
        Assert.Null(unknown.Extents);
        Assert.Equal(0, unknown.InsertedEntities);
    }
}

/// <summary>
/// The sheet-metal tools' growth check (S247): the faces on a surface none lay on before are the ones a flange or a bend
/// made or moved.
/// </summary>
public class SurfaceKeyTests
{
    private const double Tol = 2e-6;

    private static SurfaceKey Plane(Vec3 n, Vec3 p) => new("plane", n, p);

    [Fact]
    public void A_plane_is_the_same_whichever_point_and_sense_and_a_parallel_one_is_not()
    {
        var top = Plane(Vec3.UnitY, new Vec3(0, 0, 0));
        Assert.True(top.Same(Plane(-Vec3.UnitY, new Vec3(0.03, 0, -0.01)), Tol));
        Assert.False(top.Same(Plane(Vec3.UnitY, new Vec3(0, 0.02, 0)), Tol));   // a wall's end 20 mm up
        Assert.False(top.Same(Plane(Vec3.UnitX, new Vec3(0, 0, 0)), Tol));      // a wall through the same point
    }

    [Fact]
    public void A_cylinder_is_the_same_anywhere_on_its_axis_but_not_on_another_axis_or_radius()
    {
        var bend = new SurfaceKey("cylinder", Vec3.UnitZ, new Vec3(0.022, -0.001, 0), 0.001);
        Assert.True(bend.Same(new SurfaceKey("cylinder", -Vec3.UnitZ, new Vec3(0.022, -0.001, 0.015), 0.001), Tol));
        Assert.False(bend.Same(new SurfaceKey("cylinder", Vec3.UnitZ, new Vec3(-0.022, -0.001, 0), 0.001), Tol));
        Assert.False(bend.Same(new SurfaceKey("cylinder", Vec3.UnitZ, new Vec3(0.022, -0.001, 0), 0.003), Tol));
        Assert.False(bend.Same(Plane(Vec3.UnitZ, new Vec3(0.022, -0.001, 0)), Tol));
    }

    [Fact]
    public void New_lists_the_faces_on_new_surfaces_and_those_not_read()
    {
        // A pan's second pair of flanges: the plate's top and the first walls' ends were there; the new wall's inner face
        // (z = 13) and its end at the same height as the first walls' are not both new: only the inner face is.
        SurfaceKey?[] before = [Plane(Vec3.UnitY, Vec3.Zero), Plane(Vec3.UnitY, new Vec3(0, 0.02, 0)), Plane(Vec3.UnitZ, new Vec3(0, 0, 0.015))];
        SurfaceKey?[] after =
        [
            Plane(Vec3.UnitY, new Vec3(0.01, 0, 0)), Plane(Vec3.UnitZ, new Vec3(0, 0, 0.013)), Plane(Vec3.UnitY, new Vec3(0, 0.02, 0.014)),
            Plane(Vec3.UnitZ, new Vec3(0, 0.01, 0.015)), null,
        ];
        Assert.Equal([1, 4], SurfaceKey.New(before, after, Tol));
        Assert.Equal([0], SurfaceKey.New([null], [Plane(Vec3.UnitY, Vec3.Zero)], Tol)); // a surface not read before matches nothing
        Assert.Equal([0], SurfaceKey.New([], [new SurfaceKey("bspline", Vec3.Zero, Vec3.Zero)], Tol));
    }
}

/// <summary>The rollback's report (S247): only a feature still in the tree makes it incomplete, and it is named.</summary>
public class RollbackReportTests
{
    private static readonly HashSet<string> Sys = ["CutListFolder", "FtrFolder"];

    [Fact]
    public void A_folder_remade_under_a_new_id_is_not_a_feature_left_behind()
    {
        Assert.Equal("Rolled back: deleted Sketch7, Sketched Bend2.",
            RollbackReport.Line(["Sketch7", "Sketched Bend2"], [("Sheet<1>", "CutListFolder")], Sys));
        Assert.Equal("Nothing was left behind.", RollbackReport.Line([], [], Sys));
    }

    [Fact]
    public void A_feature_left_is_named()
    {
        Assert.Equal("Rollback incomplete: 'Edge-Flange1' (SMEdgeFlange) remains in the tree (feature_list shows it).",
            RollbackReport.Line(["Edge-Flange1"], [("Sheet<1>", "CutListFolder"), ("Edge-Flange1", "SMEdgeFlange")], Sys));
        Assert.StartsWith("Rollback incomplete: 'A' (X), 'B' (X) remain in", RollbackReport.Line([], [("A", "X"), ("B", "X")], Sys));
    }
}

/// <summary>sheetmetal_flatten's frame of the flat (S248): measured in its own plane, not along the model axes.</summary>
public class FlatFrameTests
{
    private static void Along(Vec3 want, Vec3 got) => Assert.True(Math.Abs(want.Normalized().Dot(got)) > 1 - 1e-12, $"{got} is not along {want}");

    [Fact]
    public void A_tilted_face_takes_its_longest_edge_as_u_and_its_normal_as_n()
    {
        double s = Math.Sin(Math.PI / 6), c = Math.Cos(Math.PI / 6);
        var n = new Vec3(0, c, -s);   // the plane through x, 30 deg up from the top plane
        var w = new Vec3(0, s, c);    // across the 100 mm side
        var f = FlatFrame.Of(n, [(w, 0.1), (Vec3.UnitX, 0.2), (-w, 0.1), (-Vec3.UnitX, 0.2)])!.Value;
        Along(Vec3.UnitX, f.U);
        Along(w, f.V);
        Along(n, f.N);
        Assert.Equal(0, f.U.Dot(f.V), 12);
        Assert.Equal(1, f.N.Dot(f.U.Cross(f.V)), 12); // right-handed
    }

    [Fact]
    public void An_edge_off_the_plane_is_made_normal_to_n_and_a_round_face_uses_the_flattest_axis()
    {
        var f = FlatFrame.Of(Vec3.UnitY, [(new Vec3(1, 1e-3, 0).Normalized(), 0.05)])!.Value;
        Assert.Equal(0, f.U.Dot(Vec3.UnitY), 12);
        Along(Vec3.UnitX, f.U);
        var round = FlatFrame.Of(new Vec3(0, 0.9, 0.1).Normalized(), [])!.Value;
        Along(new Vec3(1, 0, 0), round.U); // x lies in the plane
        Assert.Null(FlatFrame.Of(Vec3.Zero, []));
    }

    [Fact]
    public void The_blank_is_longer_side_first_in_mm()
    {
        var (size, t) = FlatFrame.Blank(0.1, 0.2, 0.0012);
        Assert.Equal([200, 100], size);
        Assert.Equal(1.2, t, 9);
    }
}
