using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// Reference geometry (ref_plane, ref_axis, ref_point, ref_coordsys) and measurement (body_list, model_measure,
/// model_mass, model_check) against a live SOLIDWORKS, with analytic oracles (DESIGN §6.3).
/// </summary>
public class ReferenceLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double L = 1e-6; // mm: positions and distances read back
    private const double U = 1e-6; // unit-vector components
    private const double V = 1e-3; // mm³ / mm² for planar oracles

    private ReferenceService Ref => new(S);
    private MeasureService Measure => new(S);

    // ------------------------------------------------------------------ fixtures

    /// <summary>A 100 (x) × 20 (y) × 60 (z) block on the top plane: x ∈ [-50, 50], y ∈ [0, 20], z ∈ [-30, 30].</summary>
    private async Task<string> BlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(120000, r.Verified.VolumeDeltaMm3, V);
        return doc;
    }

    /// <summary>The block with a Ø10 hole through it along y at x = z = 0.</summary>
    private async Task<string> BlockWithHoleAsync(string name)
    {
        string doc = await BlockAsync(name);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 10 }]);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        Assert.Equal(-Math.PI * 25 * 20, r.Verified.VolumeDeltaMm3, 1e-2);
        return doc;
    }

    /// <summary>The block plus a separate 20 × 10 × 20 box (4000 mm³) at x ∈ [190, 210], y ∈ [0, 10], z ∈ [-10, 10].</summary>
    private async Task<string> TwoBodiesAsync(string name)
    {
        string doc = await BlockAsync(name);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [200, 0], WidthMm = 20, HeightMm = 20 }]);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        Assert.Equal(4000, r.Verified.VolumeDeltaMm3, V);
        return doc;
    }

    private static EntityRef Face(double x, double y, double z) => new() { Type = "face", At = [x, y, z] };
    private static EntityRef Edge(double x, double y, double z) => new() { Type = "edge", At = [x, y, z] };
    private static EntityRef Vertex(double x, double y, double z) => new() { Type = "vertex", At = [x, y, z] };

    private static void Near(double[] expected, double[]? actual, double tol = L)
    {
        Assert.NotNull(actual);
        Assert.Equal(expected.Length, actual!.Length);
        for (int i = 0; i < expected.Length; i++) Assert.Equal(expected[i], actual[i], tol);
    }

    /// <summary>The unit vector is parallel or anti-parallel to <paramref name="expected"/> (normalized here).</summary>
    private static void Along(double[] expected, double[]? actual)
    {
        Assert.NotNull(actual);
        double len = Math.Sqrt(expected.Sum(v => v * v));
        double dot = expected.Zip(actual!, (a, b) => a / len * b).Sum();
        Assert.Equal(1, Math.Abs(dot), U);
    }

    /// <summary>Signed distance (mm) of a model point from the plane of a frame.</summary>
    private static double PlaneDistance(RefFrame f, double[] p) =>
        p.Select((v, i) => (v - f.OriginMm[i]) * f.Normal![i]).Sum();

    /// <summary>Distance (mm) of a model point from the line of an axis frame.</summary>
    private static double LineDistance(RefFrame f, double[] p)
    {
        var v = p.Select((x, i) => x - f.OriginMm[i]).ToArray();
        double along = v.Select((x, i) => x * f.Direction![i]).Sum();
        return Math.Sqrt(v.Select((x, i) => x - along * f.Direction![i]).Sum(x => x * x));
    }

    private async Task<int> FeatureCount(string doc) => (await new InspectService(S).FeatureListAsync(doc, false, 500, 0)).Total;

    private static async Task<SwException> Fails(string code, Func<Task> call)
    {
        var ex = await Assert.ThrowsAsync<SwException>(call);
        Assert.Equal(code, ex.Code);
        return ex;
    }

    // ------------------------------------------------------------------ ref_plane

    [Fact]
    public async Task Offset_plane_from_top_lies_at_y_25()
    {
        string doc = await NewPartAsync("plane_offset");
        var r = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "top" }, OffsetMm = 25 });
        Assert.Equal("RefPlane", r.Feature.Type);
        Near([0, 1, 0], r.Frame.Normal, U);
        Assert.Equal(25, r.Frame.OffsetMm!.Value, L);
        Assert.Equal(25, r.Frame.OriginMm[1], L);
        var tree = await new InspectService(S).FeatureListAsync(doc, false, 500, 0);
        Assert.Contains(tree.Features, f => f.Name == r.Feature.Name && f.Type == "RefPlane");
    }

    [Fact]
    public async Task Negative_offset_and_flip_both_put_the_plane_below_top()
    {
        string doc = await NewPartAsync("plane_below");
        var neg = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "top" }, OffsetMm = -10 });
        Assert.Equal(0, PlaneDistance(neg.Frame, [3, -10, 7]), L);
        Along([0, 1, 0], neg.Frame.Normal);
        var flip = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "top" }, OffsetMm = 10, Flip = true });
        Assert.Equal(0, PlaneDistance(flip.Frame, [3, -10, 7]), L);
    }

    [Fact]
    public async Task Offset_from_a_face_goes_outward_and_is_renamed()
    {
        string doc = await BlockAsync("plane_face");
        var r = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = Face(0, 20, 0), OffsetMm = 5, Name = "Datum25" });
        Assert.Equal("Datum25", r.Feature.Name);
        Along([0, 1, 0], r.Frame.Normal);
        Assert.Equal(0, PlaneDistance(r.Frame, [0, 25, 0]), L); // outward: above the top face (y = 20), not inside the block
        Assert.Equal(0, r.Verified.VolumeDeltaMm3, V);
    }

    [Fact]
    public async Task Angle_plane_turns_about_an_edge_of_the_base()
    {
        string doc = await BlockAsync("plane_angle");
        // Base: the top face (y = 20); axis: its front edge along x at y = 20, z = 30.
        var r = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "angle", Base = Face(0, 20, 0), Axis = Edge(0, 20, 30), AngleDeg = 30 });
        Assert.Equal(0, r.Frame.Normal![0], U);
        Assert.Equal(Math.Cos(Math.PI / 6), Math.Abs(r.Frame.Normal[1]), U);
        Assert.Equal(0, PlaneDistance(r.Frame, [-40, 20, 30]), L);
        Assert.Equal(0, PlaneDistance(r.Frame, [40, 20, 30]), L);
    }

    [Fact]
    public async Task Three_point_plane_passes_through_the_points_kept_in_a_3d_sketch()
    {
        string doc = await NewPartAsync("plane_3pt");
        double[][] pts = [[0, 0, 0], [10, 0, 0], [0, 10, 10]];
        var r = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "three_points", Points = pts });
        Along([0, -1, 1], r.Frame.Normal);
        foreach (var p in pts) Assert.Equal(0, PlaneDistance(r.Frame, p), L);
        Assert.Contains(r.AlsoCreated!, f => f.Type == "3DProfileFeature");
    }

    [Fact]
    public async Task Parallel_plane_through_a_point()
    {
        string doc = await NewPartAsync("plane_parallel");
        var r = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "parallel_point", Base = new EntityRef { Name = "front" }, Point = [5, 5, 12] });
        Along([0, 0, 1], r.Frame.Normal);
        Assert.Equal(12, Math.Abs(r.Frame.OffsetMm!.Value), L);
        Assert.Equal(0, PlaneDistance(r.Frame, [5, 5, 12]), L);
    }

    [Fact]
    public async Task Mid_plane_between_top_and_bottom_faces_is_at_y_10()
    {
        string doc = await BlockAsync("plane_mid");
        var r = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "mid_plane", Base = Face(0, 20, 0), Second = Face(0, 0, 0) });
        Along([0, 1, 0], r.Frame.Normal);
        Assert.Equal(0, PlaneDistance(r.Frame, [0, 10, 0]), L);
    }

    [Fact]
    public async Task Plane_normal_to_an_edge_through_a_point_on_it()
    {
        string doc = await BlockAsync("plane_normal");
        var r = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "normal_to_curve", Base = Edge(0, 20, 30), Point = [20, 20, 30] });
        Along([1, 0, 0], r.Frame.Normal);
        Assert.Equal(0, PlaneDistance(r.Frame, [20, 0, 0]), L);
        Assert.Contains(r.AlsoCreated!, f => f.Type == "3DProfileFeature");
    }

    [Fact]
    public async Task Plane_normal_to_an_edge_defaults_to_its_start_vertex()
    {
        string doc = await BlockAsync("plane_normal_start");
        var r = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "normal_to_curve", Base = Edge(0, 20, 30) });
        Along([1, 0, 0], r.Frame.Normal);
        Assert.Equal(50, Math.Abs(r.Frame.OffsetMm!.Value), L); // one end of the edge: x = ±50
        Assert.Null(r.AlsoCreated); // the vertex is referenced directly: no helper sketch
    }

    [Fact]
    public async Task Plane_on_a_planar_face_takes_offset_0_and_angle_0()
    {
        string doc = await BlockAsync("plane_on_face");
        var on = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = Face(0, 20, 0), OffsetMm = 0, Name = "TopFace" });
        Assert.Equal("TopFace", on.Feature.Name);
        Along([0, 1, 0], on.Frame.Normal);
        Assert.Equal(0, PlaneDistance(on.Frame, [10, 20, -5]), L);
        Assert.Contains(on.Verified.Checks!, c => c.Contains("coincident"));
        var onFlip = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = Face(0, 20, 0), OffsetMm = 0, Flip = true });
        Assert.Equal(0, PlaneDistance(onFlip.Frame, [10, 20, -5]), L);
        Assert.Equal(on.Frame.Normal![1], onFlip.Frame.Normal![1], U); // SOLIDWORKS's flip does not turn a plane on its base
        Assert.Contains(onFlip.Warnings!, w => w.Contains("'flip' is ignored"));
        // angle 0 about an edge of the base face: the face's own plane.
        var a0 = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "angle", Base = Face(0, 20, 0), Axis = Edge(0, 20, 30), AngleDeg = 0 });
        Along([0, 1, 0], a0.Frame.Normal);
        Assert.Equal(0, PlaneDistance(a0.Frame, [10, 20, -5]), L);
        // angle 0 about an edge parallel to the base (top plane, y = 0): the parallel plane through the edge.
        var p0 = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "angle", Base = new EntityRef { Name = "top" }, Axis = Edge(0, 20, 30), AngleDeg = 0 });
        Along([0, 1, 0], p0.Frame.Normal);
        Assert.Equal(0, PlaneDistance(p0.Frame, [10, 20, -5]), L);
    }

    [Fact]
    public async Task Angle_plane_turns_about_a_sketch_line()
    {
        string doc = await BlockAsync("plane_angle_sketch_line");
        // A line on the front plane (z = 0) at sketch y = 20: model (±40, 20, 0), in the top face's plane.
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "line", From = [-40, 20], To = [40, 20] }]);
        await sk.FinishAsync(doc);
        var r = await Ref.PlaneAsync(new RefPlaneRequest
        {
            Doc = doc, Kind = "angle", Base = Face(0, 20, 10), AngleDeg = 30,
            Axis = new EntityRef { Type = "sketch_segment", Name = "Line1", Sketch = "Sketch2" },
        });
        Assert.Equal(0, r.Frame.Normal![0], U);
        Assert.Equal(Math.Cos(Math.PI / 6), Math.Abs(r.Frame.Normal[1]), U);
        Assert.Equal(0, PlaneDistance(r.Frame, [-40, 20, 0]), L);
        Assert.Equal(0, PlaneDistance(r.Frame, [40, 20, 0]), L);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("Line1"));
    }

    [Fact]
    public async Task A_reference_with_its_sketch_and_no_type_is_in_that_sketch()
    {
        // S59 (c): {name, sketch} is a segment of that sketch and {at:[x,y], sketch} one of its points, with no 'type'.
        string doc = await BlockAsync("ref_in_sketch_untyped");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "line", From = [-40, 20], To = [40, 20] }]);
        await sk.FinishAsync(doc);
        var r = await Ref.PlaneAsync(new RefPlaneRequest
        {
            Doc = doc, Kind = "angle", Base = Face(0, 20, 10), AngleDeg = 30,
            Axis = new EntityRef { Name = "Line1", Sketch = "Sketch2" },
        });
        Assert.Equal(Math.Cos(Math.PI / 6), Math.Abs(r.Frame.Normal![1]), U);
        Assert.Equal(0, PlaneDistance(r.Frame, [-40, 20, 0]), L);
        Assert.Equal(0, PlaneDistance(r.Frame, [40, 20, 0]), L);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("sketch segment Line1"));

        var a = await Ref.AxisAsync(doc, "two_points",
            [new EntityRef { At = [-40, 20], Sketch = "Sketch2" }, new EntityRef { At = [40, 20], Sketch = "Sketch2" }], null, null);
        Along([1, 0, 0], a.Frame.Direction);
        Assert.Equal(0, LineDistance(a.Frame, [0, 20, 0]), L);

        int n = await FeatureCount(doc);
        var ex = await Fails(ErrorCodes.EntityNotFound, () => Ref.PlaneAsync(new RefPlaneRequest
        {
            Doc = doc, Kind = "angle", Base = Face(0, 20, 10), AngleDeg = 30,
            Axis = new EntityRef { Name = "Line9", Sketch = "Sketch2" },
        }));
        Assert.Contains("sketch segment named 'Line9' in Sketch2", ex.Message);
        Assert.Equal(n, await FeatureCount(doc));
    }

    [Fact]
    public async Task Edit_flips_a_plane_to_the_other_side_and_rebuilds_its_children()
    {
        string doc = await BlockAsync("plane_flip");
        var fs = new FeatureService(S);
        var sk = new SketchService(S);
        // Datum 5 mm above the top face (y = 25), a Ø10 boss of its own 5 up from it: y ∈ [25, 30].
        var p = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = Face(0, 20, 0), OffsetMm = 5, Name = "Datum" });
        Assert.Equal(0, PlaneDistance(p.Frame, [0, 25, 0]), L);
        await sk.StartAsync(doc, new EntityRef { Name = "Datum" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 10 }]);
        var boss = await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Merge = false });
        double cyl = Math.PI * 25 * 5;
        Assert.Equal(cyl, boss.Verified.VolumeDeltaMm3, 1e-2);

        // Flipped: y = 15, the boss y ∈ [15, 20] inside the block (the box's top at 20); flipped again: back at y = 25.
        var f = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Edit = "Datum", Flip = true });
        Assert.Equal("Datum", f.Feature.Name);
        Along([0, 1, 0], f.Frame.Normal);
        Assert.Equal(0, PlaneDistance(f.Frame, [7, 15, -3]), L);
        Assert.Equal(20, f.Model!.Box!.Max[1], L);
        Assert.Contains(f.Verified.Checks!, c => c.Contains("was 5 mm"));
        Assert.Contains(f.Verified.Checks!, c => c.Contains(boss.Feature.Name));
        var back = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Edit = "Datum", Flip = true });
        Assert.Equal(0, PlaneDistance(back.Frame, [7, 25, -3]), L);
        Assert.Equal(30, back.Model!.Box!.Max[1], L);

        // An angle plane turns the other way about its edge.
        var a = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "angle", Base = Face(-20, 20, 0), Axis = Edge(-20, 20, 30), AngleDeg = 30 });
        var af = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Edit = a.Feature.Name, Flip = true });
        Assert.Equal(-a.Frame.Normal![2] * Math.Sign(a.Frame.Normal[1]), af.Frame.Normal![2] * Math.Sign(af.Frame.Normal[1]), U);
        Assert.Equal(Math.Cos(Math.PI / 6), Math.Abs(af.Frame.Normal[1]), U);
        Assert.Equal(0, PlaneDistance(af.Frame, [-40, 20, 30]), L);
        Assert.Equal(0, PlaneDistance(af.Frame, [40, 20, 30]), L);

        // A flip that breaks a child is undone: Inner (y = 15) holds a Ø6 cut mid-plane 4, which flipped would be in the air.
        await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = Face(-20, 20, 0), OffsetMm = -5, Name = "Inner" });
        await sk.StartAsync(doc, new EntityRef { Name = "Inner" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [30, 0], DiameterMm = 6 }]);
        var cut = await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "mid_plane", DepthMm = 4 });
        Assert.Equal(-Math.PI * 9 * 4, cut.Verified.VolumeDeltaMm3, 1e-2);
        int count = await FeatureCount(doc);
        var ex = await Fails(ErrorCodes.RebuildError, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Edit = "Inner", Flip = true }));
        Assert.Contains(cut.Feature.Name, ex.Message);
        Assert.Contains("flipped back", ex.Message);
        Assert.Equal(count, await FeatureCount(doc));
        Assert.Equal(15, (await Measure.MeasureAsync(doc, new EntityRef { Name = "Inner" }, Face(-20, 0, 0))).DistanceMm!.Value, L);

        // Refused, nothing changed: no flip, other arguments, a standard plane, a feature that is no plane.
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Edit = "Datum" }));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Edit = "Datum", Flip = true, OffsetMm = 3 }));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Edit = "Top Plane", Flip = true }));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Edit = boss.Feature.Name, Flip = true }));
        Assert.Equal(count, await FeatureCount(doc));
    }

    [Fact]
    public async Task Plane_arguments_are_validated_before_anything_is_created()
    {
        string doc = await BlockWithHoleAsync("plane_invalid");
        int before = await FeatureCount(doc);
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "top" } }));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "sideways", Base = new EntityRef { Name = "top" }, OffsetMm = 5 }));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest
        {
            Doc = doc, Kind = "three_points", Points = [[0, 0, 0], [10, 0, 0], [20, 0, 0]],
        }));
        // The axis must lie in the base: a vertical edge (along y) of the block doesn't lie in the top face.
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest
        {
            Doc = doc, Kind = "angle", Base = Face(20, 20, 10), Axis = Edge(50, 10, 30), AngleDeg = 45,
        }));
        // The hole's wall is not planar.
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = Face(5, 10, 0), OffsetMm = 5 }));
        // A point off the curve.
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PlaneAsync(new RefPlaneRequest
        {
            Doc = doc, Kind = "normal_to_curve", Base = Edge(0, 20, 30), Point = [0, 25, 30],
        }));
        Assert.Equal(before, await FeatureCount(doc));
    }

    [Fact]
    public async Task Reference_geometry_refuses_while_a_sketch_is_open()
    {
        string doc = await NewPartAsync("plane_sketch_open");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Fails(ErrorCodes.SketchState, () => Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "top" }, OffsetMm = 5 }));
        await Fails(ErrorCodes.SketchState, () => Ref.PointAsync(doc, "xyz", [1, 2, 3], null, null));
        await sk.FinishAsync(doc);
    }

    // ------------------------------------------------------------------ ref_axis

    [Fact]
    public async Task Axis_from_front_and_right_planes_is_the_y_axis()
    {
        string doc = await NewPartAsync("axis_planes");
        var r = await Ref.AxisAsync(doc, "two_planes", [new EntityRef { Name = "front" }, new EntityRef { Name = "right" }], null, null);
        Assert.Equal("RefAxis", r.Feature.Type);
        Along([0, 1, 0], r.Frame.Direction);
        Assert.Equal(0, LineDistance(r.Frame, [0, 0, 0]), L);
    }

    [Fact]
    public async Task Axis_through_two_points()
    {
        string doc = await NewPartAsync("axis_points");
        var r = await Ref.AxisAsync(doc, "two_points", null, [[0, 0, 0], [10, 10, 0]], "Diagonal");
        Assert.Equal("Diagonal", r.Feature.Name);
        Along([1, 1, 0], r.Frame.Direction);
        Assert.Equal(0, LineDistance(r.Frame, [5, 5, 0]), L);
        Assert.Contains(r.AlsoCreated!, f => f.Type == "3DProfileFeature");
    }

    [Fact]
    public async Task Axis_of_a_hole_is_its_cylinder_axis()
    {
        string doc = await BlockWithHoleAsync("axis_cylinder");
        var r = await Ref.AxisAsync(doc, "cylinder", [Face(5, 10, 0)], null, null);
        Along([0, 1, 0], r.Frame.Direction);
        Assert.Equal(0, LineDistance(r.Frame, [0, 7, 0]), L);
    }

    [Fact]
    public async Task Axis_along_an_edge()
    {
        string doc = await BlockAsync("axis_edge");
        var r = await Ref.AxisAsync(doc, "edge", [Edge(0, 20, 30)], null, null);
        Along([1, 0, 0], r.Frame.Direction);
        Assert.Equal(0, LineDistance(r.Frame, [0, 20, 30]), L);
    }

    [Fact]
    public async Task Axis_arguments_are_validated()
    {
        string doc = await BlockWithHoleAsync("axis_invalid");
        int before = await FeatureCount(doc);
        // The top plane and the block's bottom face are parallel: no intersection line.
        await Fails(ErrorCodes.InvalidArgument, () => Ref.AxisAsync(doc, "two_planes", [new EntityRef { Name = "top" }, Face(20, 0, 10)], null, null));
        // A circular edge is not straight.
        await Fails(ErrorCodes.InvalidArgument, () => Ref.AxisAsync(doc, "edge", [Edge(5, 20, 0)], null, null));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.AxisAsync(doc, "two_points", null, [[1, 1, 1], [1, 1, 1]], null));
        Assert.Equal(before, await FeatureCount(doc));
    }

    // ------------------------------------------------------------------ ref_point

    [Fact]
    public async Task Point_at_coordinates()
    {
        string doc = await NewPartAsync("point_xyz");
        var r = await Ref.PointAsync(doc, "xyz", [10, 20, 30], null, null);
        Assert.Equal("RefPoint", r.Feature.Type);
        Near([10, 20, 30], r.Frame.OriginMm);
        Assert.Contains(r.AlsoCreated!, f => f.Type == "3DProfileFeature");
    }

    [Fact]
    public async Task Point_at_the_center_of_a_hole_edge()
    {
        string doc = await BlockWithHoleAsync("point_arc");
        var r = await Ref.PointAsync(doc, "arc_center", null, [Edge(5, 20, 0)], null);
        Near([0, 20, 0], r.Frame.OriginMm);
    }

    [Fact]
    public async Task Point_at_the_center_of_the_top_face()
    {
        string doc = await BlockAsync("point_face");
        var r = await Ref.PointAsync(doc, "face_center", null, [Face(10, 20, 10)], null);
        Near([0, 20, 0], r.Frame.OriginMm);
    }

    [Fact]
    public async Task Point_at_the_intersection_of_two_edges()
    {
        string doc = await BlockAsync("point_intersection");
        var r = await Ref.PointAsync(doc, "intersection", null, [Edge(0, 20, 30), Edge(50, 20, 0)], null);
        Near([50, 20, 30], r.Frame.OriginMm);
    }

    [Fact]
    public async Task Point_arguments_are_validated()
    {
        string doc = await BlockAsync("point_invalid");
        int before = await FeatureCount(doc);
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PointAsync(doc, "xyz", null, null, null));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PointAsync(doc, "arc_center", null, [Edge(0, 20, 30)], null));
        // The front and back top edges are parallel.
        await Fails(ErrorCodes.InvalidArgument, () => Ref.PointAsync(doc, "intersection", null, [Edge(0, 20, 30), Edge(0, 20, -30)], null));
        Assert.Equal(before, await FeatureCount(doc));
    }

    // ------------------------------------------------------------------ ref_coordsys

    [Fact]
    public async Task Coordinate_system_at_a_point_has_the_model_axes()
    {
        string doc = await NewPartAsync("csys_point");
        var r = await Ref.CoordSysAsync(doc, [10, 0, 0], null, null, null, "Shifted");
        Assert.Equal("Shifted", r.Feature.Name);
        Near([10, 0, 0], r.Frame.OriginMm);
        Near([1, 0, 0], r.Frame.XAxis, U);
        Near([0, 1, 0], r.Frame.YAxis, U);
        Near([0, 0, 1], r.Frame.ZAxis, U);
    }

    [Fact]
    public async Task Coordinate_system_on_a_corner_with_an_edge_as_x()
    {
        string doc = await BlockAsync("csys_corner");
        // Origin: the corner (50, 20, 30); x: the edge along z at x = 50, y = 20.
        var r = await Ref.CoordSysAsync(doc, null, Vertex(50, 20, 30), Edge(50, 20, 0), null, null);
        Near([50, 20, 30], r.Frame.OriginMm);
        Along([0, 0, 1], r.Frame.XAxis);
        Assert.Equal(2, r.Resolved!.Count);
    }

    [Fact]
    public async Task Coordinate_system_arguments_are_validated()
    {
        string doc = await BlockWithHoleAsync("csys_invalid");
        int before = await FeatureCount(doc);
        await Fails(ErrorCodes.InvalidArgument, () => Ref.CoordSysAsync(doc, null, null, null, null, null));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.CoordSysAsync(doc, [0, 0, 0], Vertex(50, 20, 30), null, null, null));
        await Fails(ErrorCodes.InvalidArgument, () => Ref.CoordSysAsync(doc, [0, 0, 0], null, Edge(5, 20, 0), null, null));
        // x and y must be perpendicular: two parallel edges.
        await Fails(ErrorCodes.InvalidArgument, () => Ref.CoordSysAsync(doc, [0, 0, 0], null, Edge(0, 20, 30), Edge(0, 20, -30), null));
        Assert.Equal(before, await FeatureCount(doc));
    }

    // ------------------------------------------------------------------ body_list

    [Fact]
    public async Task Body_list_reports_the_block()
    {
        string doc = await BlockAsync("bodies_block");
        var r = await Measure.BodyListAsync(doc);
        Assert.Equal(1, r.Total);
        Assert.Equal(1, r.Solids);
        var b = Assert.Single(r.Bodies);
        Assert.StartsWith("B", b.Id);
        Assert.Equal("solid", b.Type);
        Assert.Equal(120000, b.VolumeMm3!.Value, V);
        Assert.Equal(2 * (100 * 20 + 100 * 60 + 20 * 60), b.AreaMm2, V);
        Near([100, 20, 60], b.Box!.Size, 1e-2);
        Assert.Equal(6, b.Faces);
        Assert.Equal(12, b.Edges);
        Assert.Null(b.Hidden);
        // The id is stable across listings.
        Assert.Equal(b.Id, Assert.Single((await Measure.BodyListAsync(doc)).Bodies).Id);
    }

    [Fact]
    public async Task Body_list_of_a_two_body_part()
    {
        string doc = await TwoBodiesAsync("bodies_two");
        var r = await Measure.BodyListAsync(doc);
        Assert.Equal(2, r.Solids);
        Assert.Equal([4000, 120000], r.Bodies.Select(b => Math.Round(b.VolumeMm3!.Value, 3)).Order().ToArray());
    }

    [Fact]
    public async Task Body_list_of_a_closed_document_is_DOC_CLOSED()
    {
        await Fails(ErrorCodes.DocClosed, () => Measure.BodyListAsync("D99999"));
    }

    // ------------------------------------------------------------------ model_measure

    [Fact]
    public async Task Distance_between_top_and_bottom_faces_is_20()
    {
        string doc = await BlockAsync("measure_distance");
        var r = await Measure.MeasureAsync(doc, Face(0, 20, 0), Face(0, 0, 0));
        Assert.Equal(20, r.DistanceMm!.Value, L);
        if (r.NormalDistanceMm is double nd) Assert.Equal(20, nd, L);
        Assert.True(r.Parallel);
        Assert.Equal(2, r.Resolved.Count);
    }

    [Fact]
    public async Task Angle_between_adjacent_faces_is_90()
    {
        string doc = await BlockAsync("measure_angle");
        var r = await Measure.MeasureAsync(doc, Face(0, 20, 0), Face(0, 10, 30));
        Assert.Equal(90, r.AngleDeg!.Value, 1e-6);
        // SOLIDWORKS reports no distance for faces that touch (-1, "not applicable"; VERIFIED live).
        Assert.True(r.DistanceMm is null or 0, $"distance {r.DistanceMm}");
        Assert.True(r.Perpendicular);
    }

    [Fact]
    public async Task Two_parallel_holes_measure_parallel_from_their_axes()
    {
        // S145: two holes along y, Ø5.5 at x = -20 and Ø5.2 at x = 20. SOLIDWORKS' Measure reads IsParallel false for two
        // cylinders (no angle); the axes are parallel, 40 mm apart.
        string doc = await BlockAsync("measure_holes");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [
            new SketchEntity { Kind = "circle", Center = [-20, 0], DiameterMm = 5.5 },
            new SketchEntity { Kind = "circle", Center = [20, 0], DiameterMm = 5.2 },
        ]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        var r = await Measure.MeasureAsync(doc, Face(-17.25, 10, 0), Face(22.6, 10, 0));
        Assert.True(r.Parallel == true, $"parallel {r.Parallel}");
        Assert.False(r.Perpendicular);
        Assert.Equal(40, r.AxisDistanceMm!.Value, L);
        // Their top circles: the same axes.
        var circles = await Measure.MeasureAsync(doc, Edge(-17.25, 20, 0), Edge(22.6, 20, 0));
        Assert.True(circles.Parallel == true, $"parallel {circles.Parallel}");
        Assert.Equal(40, circles.AxisDistanceMm!.Value, L);
        // A hole and a side face: Measure gives no angle and reads false whatever the geometry, so neither field is given.
        var side = await Measure.MeasureAsync(doc, Face(-17.25, 10, 0), Face(0, 10, 30));
        Assert.Null(side.Parallel);
        Assert.Null(side.Perpendicular);
        Assert.Null(side.AxisDistanceMm);
    }

    [Fact]
    public async Task A_sketch_spline_crossing_a_hole_measures_0_at_the_crossing()
    {
        // S153 (a): a spline on the front plane (z = 0) from x = 0, inside the Ø10 hole, to x = 20 crosses the hole's wall
        // once, at x = 5. SOLIDWORKS' Measure reports nothing for the pair.
        string doc = await BlockWithHoleAsync("measure_crossing");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var add = await sk.AddAsync(doc, [new SketchEntity { Kind = "spline", Points = [[0, 6], [10, 10], [20, 8]] }]);
        await sk.FinishAsync(doc);
        var spline = new EntityRef { Type = "sketch_segment", Name = add.Entities[0].Segments[0], Sketch = add.Sketch };
        var r = await Measure.MeasureAsync(doc, spline, Face(5, 10, 0));
        Assert.Equal(0, r.DistanceMm!.Value, L);
        var p = Assert.Single(r.CrossingsMm!);
        Assert.Equal(5, p[0], L);
        Assert.InRange(p[1], 6, 10);
        Assert.Equal(0, p[2], L);
        // A Ø4 circle centred at (5, 15) crosses the wall x = 5 at y = 13 and 17; Measure gives nothing for it either.
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var circle = await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [5, 15], DiameterMm = 4 }]);
        await sk.FinishAsync(doc);
        var c = await Measure.MeasureAsync(doc,
            new EntityRef { Type = "sketch_segment", Name = circle.Entities[0].Segments[0], Sketch = circle.Sketch }, Face(5, 10, 0));
        Assert.Equal(0, c.DistanceMm!.Value, L);
        Assert.Equal(2, c.CrossingsMm!.Count);
        foreach (var y in new[] { 13.0, 17.0 })
            Assert.Contains(c.CrossingsMm, q => Math.Abs(q[0] - 5) < L && Math.Abs(q[1] - y) < L && Math.Abs(q[2]) < L);
        // A spline that misses the wall is measured by SOLIDWORKS itself (15 from x = 20 to the wall at x = 5).
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var miss = await sk.AddAsync(doc, [new SketchEntity { Kind = "spline", Points = [[20, 5], [30, 10], [40, 8]] }]);
        await sk.FinishAsync(doc);
        var m = await Measure.MeasureAsync(doc,
            new EntityRef { Type = "sketch_segment", Name = miss.Entities[0].Segments[0], Sketch = miss.Sketch }, Face(5, 10, 0));
        Assert.Equal(15, m.DistanceMm!.Value, L);
        Assert.Null(m.CrossingsMm);
    }

    [Fact]
    public async Task A_sketch_line_through_a_hole_measures_both_crossings()
    {
        // S173: a straight line through a hole meets its wall twice, and crossingsMm gives both points. The holes of S145:
        // Ø5.5 at x = -20 and Ø5.2 at x = 20, along y. A sketch line's curve is unbounded and an arc's is its whole circle:
        // an arc of radius 5 about (-20, 10) from -60° to 60° meets the wall at x = -17.25 only, its 240° complement at
        // x = -22.75 only (y = 10 ± 4.175823).
        string doc = await BlockAsync("measure_line_crossing");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [
            new SketchEntity { Kind = "circle", Center = [-20, 0], DiameterMm = 5.5 },
            new SketchEntity { Kind = "circle", Center = [20, 0], DiameterMm = 5.2 },
        ]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var add = await sk.AddAsync(doc, [
            new SketchEntity { Kind = "line", From = [-30, 10], To = [-10, 10] },
            new SketchEntity { Kind = "line", From = [10, 3], To = [30, 17] },
            new SketchEntity { Kind = "arc", Start = [-17.5, 5.669873], Mid = [-15, 10], End = [-17.5, 14.330127] },
            new SketchEntity { Kind = "arc", Start = [-17.5, 5.669873], Mid = [-25, 10], End = [-17.5, 14.330127] },
        ]);
        await sk.FinishAsync(doc);
        EntityRef Seg(int i) => new() { Type = "sketch_segment", Name = add.Entities[i].Segments[0], Sketch = add.Sketch };
        (EntityRef A, EntityRef B, double[][] Expected)[] cases =
        [
            (Seg(0), Face(-17.25, 10, 0), [[-22.75, 10, 0], [-17.25, 10, 0]]),
            (Seg(1), Face(17.4, 8.18, 0), [[17.4, 8.18, 0], [22.6, 11.82, 0]]),
            (Face(17.4, 8.18, 0), Seg(1), [[17.4, 8.18, 0], [22.6, 11.82, 0]]),
            (Seg(2), Face(-17.25, 10, 0), [[-17.25, 5.824177, 0], [-17.25, 14.175823, 0]]),
            (Seg(3), Face(-17.25, 10, 0), [[-22.75, 5.824177, 0], [-22.75, 14.175823, 0]]),
        ];
        foreach (var (a, b, expected) in cases)
        {
            var r = await Measure.MeasureAsync(doc, a, b);
            Assert.Equal(0, r.DistanceMm!.Value, L);
            string got = string.Join(" ", r.CrossingsMm!.Select(q => $"[{string.Join(", ", q.Select(v => v.ToString(System.Globalization.CultureInfo.InvariantCulture)))}]"));
            Assert.True(r.CrossingsMm!.Count == expected.Length, $"crossings {got}");
            foreach (var e in expected)
                Assert.True(r.CrossingsMm.Any(q => Math.Abs(q[0] - e[0]) < 0.01 && Math.Abs(q[1] - e[1]) < 0.01 && Math.Abs(q[2]) < L),
                    FormattableString.Invariant($"[{e[0]}, {e[1]}, {e[2]}] not in crossings {got}"));
        }
    }

    [Fact]
    public async Task An_arc_beside_a_hole_measures_the_least_distance_over_its_own_span()
    {
        // S266: a Ø5.5 hole along y at x = -20, arcs on the top plane centred 4 mm from its axis. An arc of radius 4 about
        // (-16, 0) from -60° to 60° on the far side is nearest at its ends, 8·cos 30° from the axis; an arc of radius 10
        // about (-24, 0) from -60° to 60° passes 6 from it. Both read 4, the center distance.
        string doc = await BlockAsync("measure_arc_span");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [-20, 0], DiameterMm = 5.5 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        double s = Math.Sqrt(3) / 2;
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var add = await sk.AddAsync(doc, [
            new SketchEntity { Kind = "arc", Start = [-14, -4 * s], Mid = [-12, 0], End = [-14, 4 * s] },
            new SketchEntity { Kind = "arc", Start = [-19, -10 * s], Mid = [-14, 0], End = [-19, 10 * s] },
        ]);
        await sk.FinishAsync(doc);
        EntityRef Seg(int i) => new() { Type = "sketch_segment", Name = add.Entities[i].Segments[0], Sketch = add.Sketch };
        var wall = Face(-17.25, 10, 0);
        var wrong = new List<string>();
        foreach (var (a, b, expected) in new[]
                 {
                     (Seg(0), wall, 8 * s - 2.75), (wall, Seg(0), 8 * s - 2.75), (Seg(1), wall, 3.25), (wall, Seg(1), 3.25),
                 })
        {
            var r = await Measure.MeasureAsync(doc, a, b);
            if (Math.Abs(r.DistanceMm!.Value - expected) > 1e-5) wrong.Add(FormattableString.Invariant($"{r.DistanceMm} for {expected:0.###}"));
            Assert.Equal(4, r.CenterDistanceMm!.Value, L);
        }
        Assert.True(wrong.Count == 0, $"distanceMm {string.Join(", ", wrong)}");
    }

    [Fact]
    public async Task Circles_partial_edges_and_a_body_beside_a_hole_measure_the_least_distance()
    {
        // S266, the same fault's other pairs, a Ø5.5 hole along y at x = -20: circles on the top plane; a half cylinder of
        // radius 5 about x = 70, its round side away from the hole, whose partial circular edge read 90 (its nearest points
        // are its ends, (70, ±5)); a Ø2 pin in the hole, 1 mm off its axis, whose faces read 3 from an arc centred 3 away.
        string doc = await BlockAsync("measure_arc_class");
        var sk = new SketchService(S);
        async Task ExtrudeAsync(bool cut, params SketchEntity[] entities)
        {
            await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await sk.AddAsync(doc, entities);
            await new FeatureService(S).ExtrudeAsync(cut
                ? new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" }
                : new ExtrudeRequest { Doc = doc, DepthMm = 20, Merge = false });
        }
        await ExtrudeAsync(true, new SketchEntity { Kind = "circle", Center = [-20, 0], DiameterMm = 5.5 });
        await ExtrudeAsync(false, new SketchEntity { Kind = "arc", Start = [70, -5], Mid = [75, 0], End = [70, 5] },
            new SketchEntity { Kind = "line", From = [70, 5], To = [70, -5] });
        await ExtrudeAsync(false, new SketchEntity { Kind = "circle", Center = [-19, 0], DiameterMm = 2 });
        double s = Math.Sqrt(3) / 2;
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var add = await sk.AddAsync(doc, [
            new SketchEntity { Kind = "arc", Start = [-14, -4 * s], Mid = [-12, 0], End = [-14, 4 * s] },
            new SketchEntity { Kind = "circle", Center = [-24, 0], DiameterMm = 20 },
            new SketchEntity { Kind = "circle", Center = [-20, 0], DiameterMm = 12 },
            new SketchEntity { Kind = "circle", Center = [-17, 0], DiameterMm = 5 },
        ]);
        await sk.FinishAsync(doc);
        EntityRef Seg(int i) => new() { Type = "sketch_segment", Name = add.Entities[i].Segments[0], Sketch = add.Sketch };
        var wall = Face(-22.75, 10, 0);
        double ends = Math.Sqrt(90 * 90 + 5 * 5) - 2.75;
        foreach (var (a, b, expected) in new[]
                 {
                     (Seg(1), wall, 3.25), (Seg(2), wall, 3.25),                                // full circles, one concentric
                     (Edge(75, 20, 0), wall, ends), (Edge(75, 20, 0), Edge(-22.75, 20, 0), ends), // a partial edge to the wall, to its edge
                     (Seg(0), Edge(-22.75, 0, 0), 8 * s - 2.75), (Seg(0), Seg(2), 8 * s - 6),   // an arc to a circular edge, to a circle
                     (Face(-18, 10, 0), wall, 0.75),                                            // the pin's wall in the hole
                 })
            foreach (var r in new[] { await Measure.MeasureAsync(doc, a, b), await Measure.MeasureAsync(doc, b, a) })
                Assert.Equal(expected, r.DistanceMm!.Value, 1e-5);
        // A circle of radius 2.5 about (-17, 0) crosses the wall twice; Measure gives the pair its center distance only.
        var x = await Measure.MeasureAsync(doc, Seg(3), wall);
        Assert.Equal(0, x.DistanceMm!.Value, L);
        Assert.Equal(3, x.CenterDistanceMm!.Value, L);
        Assert.Equal(2, x.CrossingsMm!.Count);
        foreach (var c in x.CrossingsMm) Assert.Equal(2.75, Math.Sqrt((c[0] + 20) * (c[0] + 20) + c[2] * c[2]), 1e-5);
        // The arc to the pin's body: from its ends, (-14, ±2√3), to the wall of radius 1 about (-19, 0).
        var pin = (await Measure.BodyListAsync(doc)).Bodies.Single(b => b.Faces == 3);
        Assert.Equal(Math.Sqrt(25 + 12) - 1, (await Measure.MeasureAsync(doc, Seg(0), new EntityRef { Type = "body", Id = pin.Id })).DistanceMm!.Value, 1e-5);
    }

    [Fact]
    public async Task A_point_measures_its_distance_to_a_body_by_the_nearest_face()
    {
        // S172: a point at (150, 5, 0) between the block (x up to 50) and the small box (x from 190): 40 from the box's x = 190
        // face, 100 from the block's x = 50 face. A body is taken by id, by name and by a point on one of its faces.
        string doc = await TwoBodiesAsync("measure_body");
        var pt = await Ref.PointAsync(doc, "xyz", [150, 5, 0], null, null);
        var point = new EntityRef { Type = "point", Name = pt.Feature.Name };
        var bodies = (await Measure.BodyListAsync(doc)).Bodies;
        var box = bodies.Single(x => x.VolumeMm3 is > 3999 and < 4001);
        var block = bodies.Single(x => x.VolumeMm3 is > 119999 and < 120001);
        var r = await Measure.MeasureAsync(doc, point, new EntityRef { Type = "body", Id = box.Id });
        Assert.Equal(40, r.DistanceMm!.Value, L);
        Assert.Equal(box.Id, r.Resolved[1].Id);
        var side = await Measure.MeasureAsync(doc, point, Face(190, 5, 0)); // the face the distance is to
        Assert.Equal(40, side.DistanceMm!.Value, L);
        Assert.Equal(side.Resolved[1].Id, r.NearestFace);
        var byName = await Measure.MeasureAsync(doc, new EntityRef { Type = "body", Name = block.Name }, point);
        Assert.Equal(100, byName.DistanceMm!.Value, L);
        var byPoint = await Measure.MeasureAsync(doc, point, new EntityRef { Type = "body", At = [200, 10, 0] });
        Assert.Equal(40, byPoint.DistanceMm!.Value, L);
        // A body alone and two bodies are refused with a word of what to use.
        await Fails(ErrorCodes.InvalidArgument, () => Measure.MeasureAsync(doc, new EntityRef { Type = "body", Id = box.Id }, null));
        await Fails(ErrorCodes.InvalidArgument, () => Measure.MeasureAsync(doc,
            new EntityRef { Type = "body", Id = box.Id }, new EntityRef { Type = "body", Id = block.Id }));
    }

    [Fact]
    public async Task A_plane_through_a_body_measures_0()
    {
        // S265: a 100 × 20 × 60 block centred on the origin. The right plane is perpendicular to four of its faces (Measure:
        // an angle, no distance) and parallel to the two ends, 50 away: those four were skipped and the result read 50.
        string doc = await NewPartAsync("measure_plane_body");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20, End = "mid_plane" });
        var body = new EntityRef { Type = "body", Name = (await Measure.BodyListAsync(doc)).Bodies.Single().Name };
        foreach (var plane in new[] { "right", "top", "front" })
        {
            var r = await Measure.MeasureAsync(doc, new EntityRef { Name = plane }, body);
            Assert.Equal(0, r.DistanceMm!.Value, L);
            Assert.NotNull(r.NearestFace);
            Assert.Equal(0, (await Measure.MeasureAsync(doc, body, new EntityRef { Name = plane })).DistanceMm!.Value, L);
        }
        // A plane on the end face touches the body; one 30 beyond it is 30 away, parallel, by Measure's own reading.
        var on = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "right" }, OffsetMm = 50 });
        Assert.Equal(0, (await Measure.MeasureAsync(doc, new EntityRef { Name = on.Feature.Name }, body)).DistanceMm!.Value, L);
        var clear = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "right" }, OffsetMm = 80 });
        var c = await Measure.MeasureAsync(doc, new EntityRef { Name = clear.Feature.Name }, body);
        Assert.Equal(30, c.DistanceMm!.Value, L);
        Assert.True(c.Parallel);
        Assert.Equal((await Measure.MeasureAsync(doc, Face(50, 0, 0), null)).Resolved[0].Id, c.NearestFace);
    }

    [Fact]
    public async Task A_plane_off_an_end_face_names_that_face_on_a_tie()
    {
        // S299: a plane parallel to an end face of a 100 × 20 × 60 block is as near that face as the side faces meeting it
        // at its edges; a side face was named, parallel: false, angleDeg 90 and no normalDistanceMm.
        string doc = await NewPartAsync("measure_plane_tie");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20, End = "mid_plane" });
        EntityRef Body(string name) => new() { Type = "body", Name = name };
        var body = Body((await Measure.BodyListAsync(doc)).Bodies.Single().Name);
        foreach (var (name, offset, flip, end) in new[]
                 {
                     ("right", 60.0, false, Face(50, 0, 0)), ("right", 60.0, true, Face(-50, 0, 0)),
                     ("top", 20.0, false, Face(0, 10, 0)), ("front", 40.0, false, Face(0, 0, 30)),
                 })
        {
            var plane = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = name }, OffsetMm = offset, Flip = flip });
            var p = new EntityRef { Name = plane.Feature.Name };
            var face = await Measure.MeasureAsync(doc, p, end);
            string id = face.Resolved[1].Id!;
            foreach (var r in new[] { await Measure.MeasureAsync(doc, p, body), await Measure.MeasureAsync(doc, body, p) })
            {
                string got = ResultJson.Serialize(r);
                Assert.Equal(10, r.DistanceMm!.Value, L);
                Assert.True(r.NearestFace == id && r.Parallel == true && r.NormalDistanceMm is double n && Math.Abs(n - 10) < L &&
                            r.AngleDeg == face.AngleDeg, $"{name} {flip}: expected {id}: {got}");
            }
        }
        // Only a tie: a boss on the end face reaches 5 nearer the plane than the face it stands on, and stays the one named.
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [50, 0], RadiusMm = 5 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20, End = "mid_plane" });
        var beyond = await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "right" }, OffsetMm = 60 });
        var one = (await Measure.BodyListAsync(doc)).Bodies.Single();
        var near = await Measure.MeasureAsync(doc, new EntityRef { Name = beyond.Feature.Name }, Body(one.Name));
        Assert.Equal(5, near.DistanceMm!.Value, L);
        Assert.True(near.Parallel != true && near.NormalDistanceMm is null, ResultJson.Serialize(near)); // the boss's, not a face 10 off
    }

    [Fact]
    public async Task A_slanted_plane_measures_the_least_distance_to_a_block_and_a_cylinder()
    {
        // S265: planes clear of the body and parallel to none of its faces. The plane x + y = 1000 is met far from both bodies
        // and from the points it is made by. The block's nearest point is its edge x = 50, y = 20: 930/√2. A Ø20 cylinder along
        // z about (0, 100), z 0 to 40, is nearest on its wall: 900/√2 - 10. The plane x + y = 100 cuts the cylinder.
        string doc = await BlockAsync("measure_slanted");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 100], DiameterMm = 20 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 40, Merge = false });
        var bodies = (await Measure.BodyListAsync(doc)).Bodies;
        var block = new EntityRef { Type = "body", Id = bodies.Single(x => x.Faces == 6).Id };
        var cyl = new EntityRef { Type = "body", Id = bodies.Single(x => x.Faces == 3).Id };
        await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "three_points", Points = [[1000, 0, 0], [1000, 0, 10], [990, 10, 0]], Name = "Far" });
        await Ref.PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "three_points", Points = [[100, 0, 0], [100, 0, 10], [90, 10, 0]], Name = "Cut" });
        async Task<MeasureResult> To(string plane, EntityRef body) => await Measure.MeasureAsync(doc, new EntityRef { Name = plane }, body);
        Assert.Equal(930 / Math.Sqrt(2), (await To("Far", block)).DistanceMm!.Value, 1e-4);
        var wall = await To("Far", cyl);
        Assert.Equal(900 / Math.Sqrt(2) - 10, wall.DistanceMm!.Value, 1e-4);
        Assert.Equal((await Measure.MeasureAsync(doc, Face(10, 100, 20), null)).Resolved[0].Id, wall.NearestFace);
        Assert.Equal(0, (await To("Cut", cyl)).DistanceMm!.Value, L);
        Assert.Equal(30 / Math.Sqrt(2), (await To("Cut", block)).DistanceMm!.Value, 1e-4);
    }

    [Fact]
    public async Task A_line_through_a_body_or_a_point_on_it_measures_0()
    {
        // S265, the same rule for the other entities: an axis along z and a sketch line through the block read the distance to
        // the faces they are parallel to (10 and 30), a point on the end face the 10 to the faces beside it.
        string doc = await BlockAsync("measure_line_body");
        var body = new EntityRef { Type = "body", Id = (await Measure.BodyListAsync(doc)).Bodies.Single().Id };
        var axis = await Ref.AxisAsync(doc, "two_points", null, [[0, 10, -50], [0, 10, 50]], null);
        var point = await Ref.PointAsync(doc, "xyz", [50, 10, 0], null, null);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var add = await sk.AddAsync(doc, [new SketchEntity { Kind = "line", From = [-10, -5], To = [10, 30] }]);
        await sk.FinishAsync(doc);
        foreach (var e in new[]
                 {
                     new EntityRef { Name = axis.Feature.Name }, new EntityRef { Name = point.Feature.Name },
                     new EntityRef { Type = "sketch_segment", Name = add.Entities[0].Segments[0], Sketch = add.Sketch },
                 })
            Assert.Equal(0, (await Measure.MeasureAsync(doc, e, body)).DistanceMm!.Value, L);
    }

    [Fact]
    public async Task A_body_name_that_is_also_a_feature_name_is_refused_with_the_body_form()
    {
        // S174: SOLIDWORKS names a body after the feature that made it, so {name:'<body>'} resolves to that feature. The refusal
        // names {type:'body', name} (which works) when a body of that name exists; a feature no body is named after gets no such word.
        string doc = await BlockAsync("measure_body_name");
        var pt = await Ref.PointAsync(doc, "xyz", [150, 5, 0], null, null);
        var point = new EntityRef { Type = "point", Name = pt.Feature.Name };
        string name = (await Measure.BodyListAsync(doc)).Bodies.Single().Name;
        var ex = await Fails(ErrorCodes.InvalidArgument, () => Measure.MeasureAsync(doc, point, new EntityRef { Name = name }));
        Assert.True(ex.ToAgentText().Contains($"resolved to feature '{name}'") && ex.ToAgentText().Contains($"{{type:'body', name:'{name}'}}"),
            $"the refusal does not name the body form: {ex.ToAgentText()}");
        var typed = await Measure.MeasureAsync(doc, point, new EntityRef { Type = "body", Name = name });
        Assert.Equal(100, typed.DistanceMm!.Value, L);
        var other = await Fails(ErrorCodes.InvalidArgument, () => Measure.MeasureAsync(doc, point, new EntityRef { Name = "Sketch1" }));
        Assert.DoesNotContain("type:'body'", other.ToAgentText());
    }

    [Fact]
    public async Task Edge_length_face_area_and_vertex_point()
    {
        string doc = await BlockAsync("measure_single");
        var edge = await Measure.MeasureAsync(doc, Edge(0, 20, 30), null);
        Assert.Equal(100, edge.LengthMm!.Value, L);
        Assert.Null(edge.DistanceMm);
        var face = await Measure.MeasureAsync(doc, Face(0, 20, 0), null);
        Assert.Equal(6000, face.AreaMm2!.Value, V);
        if (face.PerimeterMm is double per) Assert.Equal(320, per, L);
        var vertex = await Measure.MeasureAsync(doc, Vertex(50, 20, 30), null);
        Near([50, 20, 30], vertex.PointMm);
    }

    [Fact]
    public async Task Hole_edge_radius_and_distance_to_a_plane()
    {
        string doc = await BlockWithHoleAsync("measure_circle");
        var r = await Measure.MeasureAsync(doc, Edge(5, 20, 0), null);
        Assert.Equal(5, r.RadiusMm ?? r.DiameterMm!.Value / 2, L);
        Assert.NotNull(r.ArcOption);
        // The top circle of the hole lies 20 mm above the top plane.
        var d = await Measure.MeasureAsync(doc, Edge(5, 20, 0), new EntityRef { Name = "top" });
        Assert.Equal(20, d.NormalDistanceMm ?? d.DistanceMm!.Value, L);
    }

    [Fact]
    public async Task Measure_rejects_bad_references()
    {
        string doc = await BlockAsync("measure_invalid");
        await Fails(ErrorCodes.InvalidArgument, () => Measure.MeasureAsync(doc, new EntityRef { At = [0, 20, 0] }, null)); // 'at' needs a type here
        await Fails(ErrorCodes.InvalidArgument, () => Measure.MeasureAsync(doc, Face(0, 20, 0), Face(1, 20, 1)));          // the same face twice
        await Fails(ErrorCodes.InvalidArgument, () => Measure.MeasureAsync(doc, null, null));
        await Fails(ErrorCodes.EntityNotFound, () => Measure.MeasureAsync(doc, new EntityRef { Id = "E999999" }, null));
    }

    // ------------------------------------------------------------------ model_mass

    [Fact]
    public async Task Block_mass_properties_match_the_oracle()
    {
        string doc = await BlockAsync("mass_block");
        var r = await Measure.MassAsync(doc, null);
        Assert.Equal("document", r.Of);
        Assert.Equal(120000, r.VolumeMm3, V);
        Assert.Equal(18400, r.AreaMm2, V);
        Near([0, 10, 0], r.CenterOfMassMm);
        Assert.True(r.DensityKgM3 > 0);
        double m = r.DensityKgM3 * 120000e-9;
        Assert.Equal(m, r.MassKg, 1e-9);
        // Box about its center: I = m/12 (b² + c²) in kg·mm².
        double ixx = m / 12 * (20 * 20 + 60 * 60), iyy = m / 12 * (100 * 100 + 60 * 60), izz = m / 12 * (100 * 100 + 20 * 20);
        var expected = new[] { ixx, iyy, izz }.Order().ToArray();
        var principal = r.PrincipalMomentsKgMm2!.Order().ToArray();
        for (int i = 0; i < 3; i++) Assert.Equal(expected[i], principal[i], expected[i] * 1e-6);
        var t = r.MomentsAtCenterKgMm2!;
        Assert.Equal(ixx, t[0][0], ixx * 1e-6);
        Assert.Equal(iyy, t[1][1], iyy * 1e-6);
        Assert.Equal(izz, t[2][2], izz * 1e-6);
        Assert.Equal(0, t[0][1], ixx * 1e-6);
        Assert.Contains(r.Checks!, c => c.Contains("volume matches"));
        Assert.Equal(1, r.Bodies);
    }

    [Fact]
    public async Task Mass_of_one_body_in_a_two_body_part()
    {
        string doc = await TwoBodiesAsync("mass_body");
        var whole = await Measure.MassAsync(doc, null);
        Assert.Equal(124000, whole.VolumeMm3, V);
        Near([4000.0 * 200 / 124000, (120000.0 * 10 + 4000.0 * 5) / 124000, 0], whole.CenterOfMassMm, 1e-4);

        var bodies = await Measure.BodyListAsync(doc);
        var block = bodies.Bodies.Single(b => Math.Abs(b.VolumeMm3!.Value - 120000) < V);
        var one = await Measure.MassAsync(doc, new EntityRef { Id = block.Id });
        Assert.Equal(120000, one.VolumeMm3, V);
        Near([0, 10, 0], one.CenterOfMassMm);
        Assert.Contains(block.Id, one.Of);
        Assert.Contains(one.Checks!, c => c.StartsWith("restricted to"));

        var small = await Measure.MassAsync(doc, new EntityRef { At = [200, 10, 0] }); // the small box, by a point on its top face
        Assert.Equal(4000, small.VolumeMm3, V);
        Near([200, 5, 0], small.CenterOfMassMm);
    }

    [Fact]
    public async Task Mass_with_an_open_sketch_is_SKETCH_STATE()
    {
        string doc = await BlockAsync("mass_sketch");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Fails(ErrorCodes.SketchState, () => Measure.MassAsync(doc, null));
        await sk.FinishAsync(doc);
        Assert.Equal(120000, (await Measure.MassAsync(doc, null)).VolumeMm3, V);
    }

    [Fact]
    public async Task Mass_of_an_empty_part_or_unknown_body_fails()
    {
        string empty = await NewPartAsync("mass_empty");
        await Fails(ErrorCodes.EntityNotFound, () => Measure.MassAsync(empty, null));
        string doc = await BlockAsync("mass_unknown");
        await Fails(ErrorCodes.EntityNotFound, () => Measure.MassAsync(doc, new EntityRef { Name = "NoSuchBody" }));
    }

    // ------------------------------------------------------------------ model_check

    [Fact]
    public async Task Clean_block_has_no_faults()
    {
        string doc = await BlockWithHoleAsync("check_clean");
        var r = await Measure.CheckAsync(doc, null);
        Assert.True(r.Valid);
        Assert.Equal(0, r.FaultCount);
        var b = Assert.Single(r.Bodies);
        Assert.True(b.Valid);
        Assert.Empty(b.Faults);
    }

    [Fact]
    public async Task Check_of_one_body_in_a_two_body_part()
    {
        string doc = await TwoBodiesAsync("check_one");
        var all = await Measure.CheckAsync(doc, null);
        Assert.Equal(2, all.Bodies.Count);
        var one = await Measure.CheckAsync(doc, new EntityRef { Id = all.Bodies[0].Id });
        Assert.Equal(all.Bodies[0].Id, Assert.Single(one.Bodies).Id);
        Assert.True(one.Valid);
    }

    [Fact]
    public async Task Check_of_an_empty_part_or_unknown_body_fails()
    {
        string empty = await NewPartAsync("check_empty");
        await Fails(ErrorCodes.EntityNotFound, () => Measure.CheckAsync(empty, null));
        string doc = await BlockAsync("check_unknown");
        await Fails(ErrorCodes.EntityNotFound, () => Measure.CheckAsync(doc, new EntityRef { Name = "NoSuchBody" }));
    }

    [Fact]
    public async Task Cost_of_the_machined_block_adds_up_and_a_smaller_lot_costs_more_per_part()
    {
        string doc = await BlockWithHoleAsync("cost_block");
        var cost = new CostService(S);
        await Fails(ErrorCodes.InvalidArgument, () => cost.CostAsync(doc, null, null)); // no material yet
        await new PropertiesService(S).MaterialSetAsync(doc, "AISI 1020");
        var big = await cost.CostAsync(doc, 100, 100);
        Assert.Equal("machining", big.Method);
        Assert.True(big.MaterialCost > 0 && big.ManufacturingCost > 0, "positive costs");
        Assert.Equal(big.MaterialCost + big.ManufacturingCost, big.TotalToManufacture, 1e-3);
        Assert.Equal((100, 100), (big.LotSize, big.Quantity));
        Assert.Contains(big.Items, i => i.Name == "Setup");
        Assert.DoesNotContain(big.Items, i => i.Cost < 0);
        Assert.Equal(0.936, big.MassKg!.Value, 0.001); // 118 429 mm³ of steel
        // The setup is spread over fewer parts: each costs more, the material the same.
        var small = await cost.CostAsync(doc, 10, 100);
        Assert.Equal(big.MaterialCost, small.MaterialCost, 1e-6);
        Assert.True(small.TotalToManufacture > big.TotalToManufacture, $"{small.TotalToManufacture} vs {big.TotalToManufacture}");
    }

    [Fact]
    public async Task Review_reports_a_broken_shell_a_suppressed_cut_an_under_defined_sketch_and_a_missing_material()
    {
        string doc = await BlockWithHoleAsync("review");
        var review = new ReviewService(S);
        var clean = await review.ReviewAsync(doc);
        Assert.Equal("part", clean.Type);
        Assert.Equal(0, clean.ErrorCount);
        Assert.Contains(clean.Issues, i => i is { Kind: "no_material", Severity: "warning" });
        // The block's rectangle has no dimensions: it is under defined.
        Assert.Contains(clean.Issues, i => i is { Kind: "sketch_under_defined", Where: "Sketch1" });
        Assert.Contains(clean.Checked, c => c.StartsWith("1 solid and 0 surface bod(ies)", StringComparison.Ordinal));

        await new PropertiesService(S).MaterialSetAsync(doc, "AISI 1020");
        var fm = new FeatureManagementService(S);
        await fm.SuppressAsync(doc, ["Cut-Extrude1"], true);
        string shell = (await new PartFeatureService(S).ShellAsync(new ShellRequest { Doc = doc, RemoveFaces = [Face(30, 20, 10)], ThicknessMm = 2 })).Feature.Name;
        // A wall thicker than the 20 mm block: the shell fails on rebuild (a fillet would not: SOLIDWORKS lets it overflow).
        string wall = (await fm.DimensionListAsync(doc, shell)).Dimensions.Single(x => x.Unit == "mm").Name;
        Assert.Equal((0, 40.0), await TestHooks.SetDimensionRawAsync(S, doc, wall, 40));
        var broken = await review.ReviewAsync(doc);
        Assert.True(broken.ErrorCount >= 1, string.Join("; ", broken.Issues.Select(i => $"{i.Severity} {i.Kind} {i.Where}: {i.Message}")));
        Assert.Equal("error", broken.Issues[0].Severity); // errors first
        Assert.Contains(broken.Issues, i => i is { Kind: "rebuild_error", Severity: "error" } && i.Where == shell);
        Assert.Contains(broken.Issues, i => i is { Kind: "suppressed", Where: "Cut-Extrude1" });
        Assert.DoesNotContain(broken.Issues, i => i.Kind == "no_material");
    }

    [Fact]
    public async Task Compare_with_a_saved_copy_finds_nothing_then_the_deeper_block_and_the_new_fillet()
    {
        string doc = await BlockWithHoleAsync("compare");
        string copy = Path.Combine(Path.GetTempPath(), $"swmcp_cmp_{Guid.NewGuid():N}.sldprt");
        var cmp = new CompareService(S);
        try
        {
            await new DocumentService(S).SaveAsync(doc, "copy", copy, false);
            var same = await cmp.CompareAsync(doc, copy);
            Assert.True(same.Same, string.Join("; ", same.Differences));
            Assert.Equal(120000 - Math.PI * 25 * 20, same.Metrics.Single(m => m.Name == "volumeMm3").This, 1e-2);
            Assert.DoesNotContain(await TestHooks.OpenTitlesAsync(S),
                t => t.StartsWith(Path.GetFileNameWithoutExtension(copy), StringComparison.OrdinalIgnoreCase)); // closed again

            await new FeatureManagementService(S).DimensionSetAsync(doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 25 }]);
            string fillet = (await new FeatureService(S).FilletAsync(doc, [Edge(50, 10, 30)], null, 2, false, null, false)).Feature.Name;
            var diff = await cmp.CompareAsync(doc, copy);
            Assert.False(diff.Same);
            var depth = Assert.Single(diff.Dimensions!);
            Assert.Equal(("D1@Boss-Extrude1", 25.0, 20.0, "mm"), (depth.Name, depth.This, depth.Other, depth.Unit));
            Assert.Contains(diff.FeaturesOnlyHere!, f => f.StartsWith(fillet + " (", StringComparison.Ordinal));
            Assert.Null(diff.FeaturesOnlyThere);
            // 5 mm more block less 5 mm more hole, less the fillet's corner along the 25 mm edge: (4 − π)·25.
            Assert.Equal(100 * 60 * 5 - Math.PI * 25 * 5 - (4 - Math.PI) * 25, diff.Metrics.Single(m => m.Name == "volumeMm3").Delta, 1e-2);
            Assert.Equal(5, diff.Metrics.Single(m => m.Name == "sizeYMm").Delta, L);
            Assert.Equal(0, diff.Metrics.Single(m => m.Name == "sizeXMm").Delta, L);

            // An open document by its handle: the block without the hole.
            string plain = await BlockAsync("compare_plain");
            var open = await cmp.CompareAsync(doc, plain);
            Assert.Contains(open.FeaturesOnlyHere!, f => f.StartsWith("Cut-Extrude1 (", StringComparison.Ordinal));
            await Fails(ErrorCodes.InvalidArgument, () => cmp.CompareAsync(doc, doc));
            await Fails(ErrorCodes.EntityNotFound, () => cmp.CompareAsync(doc, Path.Combine(Path.GetTempPath(), "swmcp_no_such_part.sldprt")));
            await Fails(ErrorCodes.EntityNotFound, () => cmp.CompareAsync(doc, "NoSuchTitle"));
        }
        finally
        {
            try { File.Delete(copy); }
            catch (IOException) { /* best effort */ }
        }
    }

    [Fact]
    public async Task Section_of_the_block_and_of_it_with_a_hole_match_the_formulas_and_faces_off_one_plane_are_refused()
    {
        // The block's top face (y = 20), 100 along x by 60 along z: A = 6000 mm², I = b h³/12 about each centroidal axis.
        var sec = new SectionService(S);
        string doc = await BlockAsync("sec_block");
        var r = await sec.SectionAsync(doc, [Face(0, 20, 0)]);
        Assert.Equal(6000, r.AreaMm2, 1e-6);
        Assert.Equal([0, 20, 0], r.CentroidMm);
        Assert.Equal(60 * Math.Pow(100, 3) / 12, r.Principal[0].InertiaMm4, 0.01); // about z: 5 000 000 mm⁴
        Assert.Equal(1, Math.Abs(r.Principal[0].Direction[2]), 1e-9);
        Assert.Equal(100 * Math.Pow(60, 3) / 12, r.Principal[1].InertiaMm4, 0.01); // about x: 1 800 000 mm⁴
        Assert.Equal(60 * 100 * 100 / 6.0, r.Principal[0].ModulusMm3, 0.01); // b h²/6 = I/50
        Assert.Equal(r.Principal[0].InertiaMm4 + r.Principal[1].InertiaMm4, r.PolarMm4, 0.01);
        Assert.Equal(Math.Sqrt(5e6 / 6000), r.Principal[0].RadiusOfGyrationMm, 1e-6);
        // With the Ø10 hole through its centre: π·10⁴/64 less about both axes.
        string holed = await BlockWithHoleAsync("sec_hole");
        var h = await sec.SectionAsync(holed, [Face(30, 20, 0)]);
        Assert.Equal(6000 - Math.PI * 25, h.AreaMm2, 1e-3);
        Assert.Equal(5e6 - Math.PI * 1e4 / 64, h.Principal[0].InertiaMm4, 0.05);
        Assert.Equal(1.8e6 - Math.PI * 1e4 / 64, h.Principal[1].InertiaMm4, 0.05);
        // The top and the bottom are parallel but not one plane; a side face isn't parallel at all.
        await Fails(ErrorCodes.InvalidArgument, () => sec.SectionAsync(doc, [Face(0, 20, 0), Face(0, 0, 0)]));
        await Fails(ErrorCodes.InvalidArgument, () => sec.SectionAsync(doc, [Face(0, 20, 0), Face(50, 10, 0)]));
    }
}
