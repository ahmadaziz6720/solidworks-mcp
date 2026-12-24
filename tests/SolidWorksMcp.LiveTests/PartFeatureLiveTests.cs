using System.Text.RegularExpressions;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// Revolve, chamfer, shell, Hole Wizard holes, linear and circular patterns and mirror against a live SOLIDWORKS, with
/// analytic oracles (DESIGN §6.3). Every tool has positive tests and negative ones (typed errors, rollback).
/// </summary>
public class PartFeatureLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double V = 1e-3;  // mm³: planar oracles
    private const double Vq = 2e-2; // mm³: oracles with cylinders and cones
    private const double HoleMm3 = Math.PI * 9 * 20; // a Ø6 hole through the 20 mm block: 565.49 mm³

    private PartFeatureService Pf => new(S);
    private SketchService Sk => new(S);
    private FeatureService Fs => new(S);
    private InspectService Ins => new(S);

    // ------------------------------------------------------------------ fixtures

    /// <summary>A 100 (x) × 20 (y) × 60 (z) block on the top plane, centred on the origin in x and z (top face at y = 20).</summary>
    private async Task<string> BlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(120000, r.Verified.VolumeDeltaMm3, V);
        return doc;
    }

    /// <summary>A disc r 40, 10 thick (y from 0 to 10), centred on the y axis.</summary>
    private async Task<string> DiscAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 40 }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        Assert.Equal(Math.PI * 1600 * 10, r.Verified.VolumeDeltaMm3, Vq);
        return doc;
    }

    /// <summary>A vertical hole through the part at model (x, z), cut from the top plane (the bottom face).</summary>
    private async Task<FeatureResult> HoleCutAsync(string doc, double x, double z, double diameterMm = 6)
    {
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [x, 0, z], DiameterMm = diameterMm }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        Assert.Equal("removed", r.Verified.Material);
        return r;
    }

    /// <summary>A cylindrical boss r × h standing on the block's top face at model (x, z).</summary>
    private async Task<FeatureResult> BossAsync(string doc, double x, double z, double radiusMm = 5, double heightMm = 10)
    {
        await Sk.StartAsync(doc, new EntityRef { At = [x, 20, z] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [x, 20, z], RadiusMm = radiusMm }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = heightMm });
        Assert.Equal(Math.PI * radiusMm * radiusMm * heightMm, r.Verified.VolumeDeltaMm3, Vq);
        return r;
    }

    private static void AssertBox(BoxMm? box, double[] min, double[] max, double tol = 0.01)
    {
        Assert.NotNull(box);
        for (int i = 0; i < 3; i++)
        {
            Assert.Equal(min[i], box.Min[i], tol);
            Assert.Equal(max[i], box.Max[i], tol);
        }
    }

    private static void AssertFailedAndRolledBack(SwException ex) =>
        Assert.True(ex.Code is ErrorCodes.FeatureFailed or ErrorCodes.RebuildError or ErrorCodes.VerifyFailed,
            $"expected a feature failure, got {ex.ToAgentText()}");

    private async Task<int> FeatureCountAsync(string doc) => (await Ins.FeatureListAsync(doc, false, 500, 0)).Total;

    /// <summary>The x (axisIndex 0) or z (2) positions of the axes of the cylindrical faces of radius r, sorted.</summary>
    private async Task<double[]> HoleAxesAsync(string doc, int axisIndex, double radiusMm = 3)
    {
        var faces = await Ins.FaceListAsync(doc, new EntityFilter { Surface = "cylinder", RadiusMm = radiusMm }, 200, 0);
        return faces.Faces.Select(f => Math.Round(f.AxisOriginMm![axisIndex], 3)).OrderBy(v => v).ToArray();
    }

    private async Task AssertHoleAxesAsync(double[] expected, string doc, int axisIndex, double radiusMm = 3)
    {
        double[] got = await HoleAxesAsync(doc, axisIndex, radiusMm);
        Assert.Equal(expected, got);
    }

    /// <summary>Drill-tip cone (118°) volume for a hole of radius r.</summary>
    private static double TipMm3(double r) => Math.PI * r * r * (r / Math.Tan(59 * Math.PI / 180)) / 3;

    // ------------------------------------------------------------------ revolve

    [Fact]
    public async Task Revolve_tube_around_the_sketch_centerline_matches_the_oracle()
    {
        string doc = await NewPartAsync("revolve");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc,
        [
            new SketchEntity { Kind = "rectangle", Corners = [[10, 0], [20, 40]] },
            new SketchEntity { Kind = "centerline", From = [0, -10], To = [0, 50] },
        ]);
        var r = await Pf.RevolveAsync(new RevolveRequest { Doc = doc });
        Assert.Equal(Math.PI * (400 - 100) * 40, r.Verified.VolumeDeltaMm3, Vq); // 37 699.11 mm³
        Assert.Equal("added", r.Verified.Material);
        Assert.NotNull(r.ConsumedSketch);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("coaxial"));
        Assert.Contains(r.NewFaces!, f => f.Surface == "cylinder" && f.RadiusMm == 10);
        Assert.Contains(r.NewFaces!, f => f.Surface == "cylinder" && f.RadiusMm == 20);
        AssertBox(r.Model.Box, [-20, 0, -20], [20, 40, 20]);
    }

    [Fact]
    public async Task Revolve_partial_and_two_direction_angles_scale_the_volume()
    {
        string doc = await NewPartAsync("revolve_90");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc,
        [
            new SketchEntity { Kind = "rectangle", Corners = [[10, 0], [20, 40]] },
            new SketchEntity { Kind = "centerline", From = [0, -10], To = [0, 50] },
        ]);
        var r = await Pf.RevolveAsync(new RevolveRequest { Doc = doc, AngleDeg = 90 });
        Assert.Equal(Math.PI * 300 * 40 / 4, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("end caps 90° apart"));

        string doc2 = await NewPartAsync("revolve_2dir");
        await Sk.StartAsync(doc2, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc2,
        [
            new SketchEntity { Kind = "rectangle", Corners = [[10, 0], [20, 40]] },
            new SketchEntity { Kind = "centerline", From = [0, -10], To = [0, 50] },
        ]);
        var r2 = await Pf.RevolveAsync(new RevolveRequest { Doc = doc2, AngleDeg = 90, Angle2Deg = 90 });
        Assert.Equal(Math.PI * 300 * 40 / 2, r2.Verified.VolumeDeltaMm3, Vq);
    }

    [Fact]
    public async Task Revolve_around_a_named_centerline_when_the_sketch_has_two()
    {
        // Best-guess path (the axis is selected with mark 16): the second centerline at x = -30 must be used, not the first.
        string doc = await NewPartAsync("revolve_axis");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var add = await Sk.AddAsync(doc,
        [
            new SketchEntity { Kind = "rectangle", Corners = [[10, 0], [20, 40]] },
            new SketchEntity { Kind = "centerline", From = [0, -10], To = [0, 50] },
            new SketchEntity { Kind = "centerline", From = [-30, -10], To = [-30, 50] },
        ]);
        string axis = add.Entities[2].Segments[0];
        var r = await Pf.RevolveAsync(new RevolveRequest { Doc = doc, Axis = new EntityRef { Name = axis } });
        Assert.Equal(Math.PI * (50 * 50 - 40 * 40) * 40, r.Verified.VolumeDeltaMm3, Vq); // r 40..50 about x = -30
        AssertBox(r.Model.Box, [-80, 0, -50], [20, 40, 50]);
        Assert.Equal("sketch_segment", Assert.Single(r.Resolved!).Type);
    }

    [Fact]
    public async Task Revolve_cut_turns_a_groove_into_the_block()
    {
        string doc = await BlockAsync("revolve_cut");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false); // z = 0, through the middle of the block
        await Sk.AddAsync(doc,
        [
            new SketchEntity { Kind = "rectangle", Corners = [[5, 15], [10, 25]] },
            new SketchEntity { Kind = "centerline", From = [0, 0], To = [0, 30] },
        ]);
        var r = await Pf.RevolveAsync(new RevolveRequest { Doc = doc, Cut = true });
        // The ring r 5..10 between y = 15 and the top face at y = 20.
        Assert.Equal(-Math.PI * (100 - 25) * 5, r.Verified.VolumeDeltaMm3, Vq); // -1 178.10 mm³
        Assert.Equal("removed", r.Verified.Material);
    }

    [Fact]
    public async Task Revolve_without_a_centerline_or_angle_is_rejected()
    {
        string doc = await NewPartAsync("revolve_noaxis");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[10, 0], [20, 40]] }]);
        int before = await FeatureCountAsync(doc);
        var bad = await Assert.ThrowsAsync<SwException>(() => Pf.RevolveAsync(new RevolveRequest { Doc = doc, AngleDeg = 0 }));
        Assert.Equal(ErrorCodes.InvalidArgument, bad.Code);
        var ex = await Assert.ThrowsAsync<SwException>(() => Pf.RevolveAsync(new RevolveRequest { Doc = doc }));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.Contains("centerline", ex.Message);
        Assert.Equal(before, await FeatureCountAsync(doc)); // only the (now closed) sketch
    }

    [Fact]
    public async Task Revolve_of_a_profile_crossing_the_axis_is_rolled_back()
    {
        string doc = await NewPartAsync("revolve_cross");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc,
        [
            new SketchEntity { Kind = "rectangle", Corners = [[-10, 0], [20, 40]] },
            new SketchEntity { Kind = "centerline", From = [0, -10], To = [0, 50] },
        ]);
        int before = await FeatureCountAsync(doc);
        var ex = await Assert.ThrowsAsync<SwException>(() => Pf.RevolveAsync(new RevolveRequest { Doc = doc }));
        AssertFailedAndRolledBack(ex);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(0, (await Ins.ModelInfoAsync(doc)).VolumeMm3 ?? 0, V);
    }

    // ------------------------------------------------------------------ boxes

    [Fact]
    public async Task The_model_box_after_round_faces_is_the_body_s_extremes()
    {
        // S52 (a): the box in a result read the bodies' loose bounds over tori and spheres.
        string disc = await DiscAsync("box_torus");
        var r = await Fs.FilletAsync(disc, [new EntityRef { At = [40, 10, 0] }], null, 3, true, null, false);
        AssertBox(r.Model.Box!, [-40, 0, -40], [40, 10, 40]);
        Assert.Null(r.Model.Box!.Approximate);

        // A plate whose ends run in a quarter round R7 into a face 30° off its tangent, its top chain rounded R0.5: tori.
        string plate = await NewPartAsync("box_plate");
        await Sk.StartAsync(plate, new EntityRef { Name = "front" }, false);
        double t = 56.5 - 3 * Math.Tan(Math.PI / 6);
        await Sk.AddAsync(plate, [
            new SketchEntity { Kind = "line", From = [-t, -5], To = [t, -5] },
            new SketchEntity { Kind = "line", From = [t, -5], To = [56.5, -2] },
            new SketchEntity { Kind = "arc", Center = [49.5, -2], RadiusMm = 7, StartDeg = 0, EndDeg = 90 },
            new SketchEntity { Kind = "line", From = [49.5, 5], To = [-49.5, 5] },
            new SketchEntity { Kind = "arc", Center = [-49.5, -2], RadiusMm = 7, StartDeg = 90, EndDeg = 180 },
            new SketchEntity { Kind = "line", From = [-56.5, -2], To = [-t, -5] },
        ]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = plate, End = "mid_plane", DepthMm = 10 });
        var round = await Fs.FilletAsync(plate, [new EntityRef { At = [0, 5, 5] }], null, 0.5, true, null, false);
        AssertBox(round.Model.Box!, [-56.5, -5, -5], [56.5, 5, 5]);

        // An elliptic cylinder, 30 × 10 radii, 10 high: a spline-like face.
        string ell = await NewPartAsync("box_ellipse");
        await Sk.StartAsync(ell, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(ell, [new SketchEntity { Kind = "ellipse", Center = [0, 0], MajorRadiusMm = 30, MinorRadiusMm = 10 }]);
        var e = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = ell, DepthMm = 10 });
        AssertBox(e.Model.Box!, [-30, 0, -10], [30, 10, 10]);
        AssertBox((await Ins.ModelInfoAsync(ell)).Box!, [-30, 0, -10], [30, 10, 10]);
    }

    [Fact]
    public async Task Body_list_gives_the_same_box_as_the_model()
    {
        // S52: body_list's box was the body's loose bound, two tools giving two boxes for one body (the plate of the test
        // above: ends in a quarter round into a 30 degree face, its top chain rounded R0.5).
        string plate = await NewPartAsync("box_body_list");
        await Sk.StartAsync(plate, new EntityRef { Name = "front" }, false);
        double t = 56.5 - 3 * Math.Tan(Math.PI / 6);
        await Sk.AddAsync(plate, [
            new SketchEntity { Kind = "line", From = [-t, -5], To = [t, -5] },
            new SketchEntity { Kind = "line", From = [t, -5], To = [56.5, -2] },
            new SketchEntity { Kind = "arc", Center = [49.5, -2], RadiusMm = 7, StartDeg = 0, EndDeg = 90 },
            new SketchEntity { Kind = "line", From = [49.5, 5], To = [-49.5, 5] },
            new SketchEntity { Kind = "arc", Center = [-49.5, -2], RadiusMm = 7, StartDeg = 90, EndDeg = 180 },
            new SketchEntity { Kind = "line", From = [-56.5, -2], To = [-t, -5] },
        ]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = plate, End = "mid_plane", DepthMm = 10 });
        var round = await Fs.FilletAsync(plate, [new EntityRef { At = [0, 5, 5] }], null, 0.5, true, null, false);
        var row = Assert.Single((await new MeasureService(S).BodyListAsync(plate)).Bodies);
        AssertBox(row.Box!, round.Model.Box!.Min, round.Model.Box!.Max);
        AssertBox(row.Box!, [-56.5, -5, -5], [56.5, 5, 5]);
        Assert.Null(row.Box!.Approximate);
    }

    private static void AssertBox(BoxMm box, double[] min, double[] max)
    {
        for (int i = 0; i < 3; i++)
            Assert.True(Math.Abs(min[i] - box.Min[i]) <= 1e-4 && Math.Abs(max[i] - box.Max[i]) <= 1e-4,
                $"box [{string.Join(", ", box.Min)}] .. [{string.Join(", ", box.Max)}], expected [{string.Join(", ", min)}] .. [{string.Join(", ", max)}]");
    }

    // ------------------------------------------------------------------ chamfer

    [Fact]
    public async Task Chamfer_equal_3mm_on_a_convex_edge_removes_450()
    {
        string doc = await BlockAsync("chamfer_equal");
        var r = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [0, 20, 30] }], DistanceMm = 3, Name = "EdgeBreak",
        });
        Assert.Equal(-450, r.Verified.VolumeDeltaMm3, V); // ½ · 3 · 3 · 100
        Assert.Equal("Chamfer", r.Feature.Type);
        Assert.Equal("EdgeBreak", r.Feature.Name);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("legs measured on 1 edge"));
        Assert.Contains(r.NewFaces!, f => f.Surface == "plane" && Math.Abs(f.AreaMm2 - 100 * 3 * Math.Sqrt(2)) < 1e-3);
        // S44: on 2023 SP3 the equal-distance type made a chamfer with no faces on every edge tried, and each call warned
        // that it fell back to distance-distance. The same geometry, now without the failed attempt or the warning.
        Assert.Null(r.Warnings);

        // A concave circular edge, the base of a boss: an equal chamfer adds material there.
        string doc2 = await BlockAsync("chamfer_equal_concave");
        await BossAsync(doc2, 0, 0);
        var c = await Pf.ChamferAsync(new ChamferRequest { Doc = doc2, Edges = [new EntityRef { At = [5, 20, 0] }], DistanceMm = 1 });
        Assert.Equal("added", c.Verified.Material);
        Assert.Null(c.Warnings);
    }

    [Fact]
    public async Task An_equal_chamfer_names_its_two_legs_and_an_equation_on_one_warns_of_the_other()
    {
        // S64 (i): an equal chamfer's two dimensions are separate once one is driven; an equation on D1 alone left the other
        // leg at its old value, a 6 x 5 chamfer where 6 x 6 was meant, with no word of it.
        string doc = await BlockAsync("chamfer_equal_legs");
        var c = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [0, 20, 30] }], DistanceMm = 3, Name = "EdgeBreak",
        });
        var legs = c.Dimensions!.Where(x => x.Unit == "mm").Select(x => x.Name).ToList();
        Assert.Equal(2, legs.Count);
        Assert.Contains(c.Verified.Checks!, x => legs.All(x.Contains) && x.Contains("separate"));
        var c2 = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [0, 20, -30] }], DistanceMm = 3, Name = "EdgeBreak2",
        });
        var legs2 = c2.Dimensions!.Where(x => x.Unit == "mm").Select(x => x.Name).ToList();

        var p = new PropertiesService(S);
        // One leg alone: the other is named, with the value it keeps.
        var one = await p.EquationSetManyAsync(doc, [new EquationInput { Lhs = "W", Expression = "5mm" }, new EquationInput { Lhs = legs[0], Expression = "\"W\"" }]);
        Assert.Contains(one.Warnings ?? [], w => w.Contains(legs[1]) && w.Contains(legs[0]) && w.Contains("keeps"));
        // Both legs of the other chamfer in one call: nothing to warn of.
        var both = await p.EquationSetManyAsync(doc, [new EquationInput { Lhs = "V", Expression = "4mm" },
            new EquationInput { Lhs = legs2[0], Expression = "\"V\"" }, new EquationInput { Lhs = legs2[1], Expression = "\"V\"" }]);
        Assert.Null(both.Warnings);
        // The first chamfer 5 x 3 (750 mm³ off), the second 4 x 4 (800).
        Assert.Equal(120000 - 750 - 800, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, V);
    }

    [Fact]
    public async Task Chamfer_two_distances_and_distance_angle_match_their_triangles()
    {
        string doc = await BlockAsync("chamfer_dd");
        var dd = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [0, 20, 30] }], Type = "distance_distance", DistanceMm = 2, Distance2Mm = 4,
        });
        Assert.Equal(-400, dd.Verified.VolumeDeltaMm3, V); // ½ · 2 · 4 · 100

        string doc2 = await BlockAsync("chamfer_da");
        var da = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc2, Edges = [new EntityRef { At = [0, 20, -30] }], Type = "angle_distance", DistanceMm = 3, AngleDeg = 30,
        });
        // Leg 3 and the other leg 3·tan 30° (or 3·tan 60°, depending on which face the angle is measured from).
        Assert.Contains(Math.Round(-da.Verified.VolumeDeltaMm3, 1), new[] { 259.8, 779.4 });
        Assert.Contains(da.Verified.Checks!, c => c.Contains("legs measured"));
    }

    [Fact]
    public async Task Chamfer_says_per_edge_which_face_took_each_distance()
    {
        // S51 (a): two top edges, 1 and 2 mm; which face takes the 1 is SOLIDWORKS' choice per edge, so the result names it.
        string doc = await BlockAsync("chamfer_sides");
        var r = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [0, 20, 30] }, new EntityRef { At = [0, 20, -30] }],
            Type = "distance_distance", DistanceMm = 1, Distance2Mm = 2,
        });
        Assert.Equal(-200, r.Verified.VolumeDeltaMm3, V);
        var lines = r.Verified.Checks!.Where(c => c.Contains(": 1 mm along F")).ToList();
        Assert.Equal(2, lines.Count);
        Assert.All(lines, l => Assert.Matches(@"2 mm along F\d+ \(plane \[[-0-9., ]+\]\); the chamfer face meets the first at 63[.,]43\d+° and the second at 26[.,]56\d+°", l));

        // flipEdges swaps the faces on that edge only; the top face then took the 1 on one edge and the 2 on the other: warned.
        string doc2 = await BlockAsync("chamfer_flip_one");
        var back = new EntityRef { At = [0, 20, -30] };
        var f = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc2, Edges = [new EntityRef { At = [0, 20, 30] }, back], FlipEdges = [1],
            Type = "distance_distance", DistanceMm = 1, Distance2Mm = 2,
        });
        Assert.Equal(-200, f.Verified.VolumeDeltaMm3, V);
        var top = f.Verified.Checks!.Where(c => Regex.IsMatch(c, @": 1 mm along F\d+ \(plane \[0, 1, 0\]\)")).ToList();
        var side = f.Verified.Checks!.Where(c => Regex.IsMatch(c, @": 1 mm along F\d+ \(plane \[0, 0, -?1\]\)")).ToList();
        Assert.Single(top);
        Assert.Single(side);
        Assert.Contains(f.Warnings!, w => w.Contains("first distance"));
        var notOne = await Assert.ThrowsAsync<SwException>(() => Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc2, Edges = [new EntityRef { At = [0, 0, 30] }], FlipEdges = [1], DistanceMm = 1,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, notOne.Code);
    }

    [Fact]
    public async Task A_chamfer_leg_that_takes_a_face_whole_names_that_face_not_the_one_beyond()
    {
        // S64 (k): a groove 4 wide and 1 deep; an angle_distance chamfer 1 / 60° on its two top edges puts the 1 mm leg on
        // the 1 mm side face, which goes whole. The leg line named the groove's floor beyond it, so both legs of an edge
        // read plane [0, 1, 0], and the two edges read as having taken their sides the other way round (warned).
        string doc = await BlockAsync("chamfer_leg_face_whole");
        await Sk.StartAsync(doc, new EntityRef { At = [20, 20, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-2, 20, -30], [2, 20, 30]] }]);
        var groove = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 1 });
        Assert.Equal(-240, groove.Verified.VolumeDeltaMm3, V);

        var c = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [-2, 20, 0] }, new EntityRef { At = [2, 20, 0] }], FlipEdges = [0, 1],
            Type = "angle_distance", DistanceMm = 1, AngleDeg = 60,
        });
        Assert.Equal(-2 * 0.5 * 1 * Math.Sqrt(3) * 60, c.Verified.VolumeDeltaMm3, V);
        var lines = c.Verified.Checks!.Where(x => Regex.IsMatch(x, @"^edge E\d+: ")).ToList();
        Assert.Equal(2, lines.Count);
        string all = string.Join(" | ", c.Verified.Checks!);
        foreach (var l in lines)
        {
            var m = Regex.Match(l, @": 1 mm along (.*?plane \[[-0-9., ]+\].*?), 1[.,]732051 mm along (.*?plane \[[-0-9., ]+\])");
            Assert.True(m.Success, all);
            string side = Regex.Match(m.Groups[1].Value, @"plane \[[-0-9., ]+\]").Value, top = Regex.Match(m.Groups[2].Value, @"plane \[[-0-9., ]+\]").Value;
            Assert.True(side != top, $"both legs of an edge on one plane: {all}");
            Assert.Matches(@"plane \[-?1, 0, 0\]", side);
            Assert.Equal("plane [0, 1, 0]", top);
        }
        Assert.DoesNotContain(c.Warnings ?? [], w => w.Contains("first distance"));
    }

    [Fact]
    public async Task Chamfer_edit_changes_edges_flips_and_distances_and_splits_edges_with_their_own()
    {
        // S51 (d): a chamfer with a hole after it; edges added and flipped, distances changed, one edge given its own.
        string doc = await BlockAsync("chamfer_edit");
        var front = new EntityRef { At = [0, 20, 30] };
        var back = new EntityRef { At = [0, 20, -30] };
        await Pf.ChamferAsync(new ChamferRequest { Doc = doc, Edges = [front], Type = "distance_distance", DistanceMm = 1, Distance2Mm = 2, Name = "C1" });
        await HoleCutAsync(doc, 30, 0);

        var a = await Pf.ChamferEditAsync(new ChamferEditRequest { Doc = doc, Feature = "C1", Edges = [front, back], FlipEdges = [1] });
        Assert.Equal(-100, a.Verified.VolumeDeltaMm3, V);
        Assert.Contains(a.Verified.Checks!, c => c.Contains("legs measured on 2 edge(s)"));
        Assert.Single(a.Verified.Checks!, c => Regex.IsMatch(c, @": 1 mm along F\d+ \(plane \[0, 1, 0\]\)"));

        var b = await Pf.ChamferEditAsync(new ChamferEditRequest { Doc = doc, Feature = "C1", DistanceMm = 1.5, Distance2Mm = 2.5 });
        Assert.Equal(-2 * (1.875 - 1) * 100, b.Verified.VolumeDeltaMm3, V); // each edge ½·1.5·2.5 instead of ½·1·2

        // A distance the faces can't take fails, and C1 is put back.
        var bad = await Assert.ThrowsAsync<SwException>(() => Pf.ChamferEditAsync(new ChamferEditRequest { Doc = doc, Feature = "C1", DistanceMm = 30 }));
        Assert.Contains("put back", bad.Message);
        Assert.Equal(120000 - 2 * 187.5 - HoleMm3, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, Vq);

        // The back edge at 3/3 leaves C1 for a new chamfer, placed right after C1, before the hole.
        // Through the tool: feature_chamfer {edit, edges, distancesMm: [[first, second] per edge]}.
        var tool = new SolidWorksMcp.Server.Tools.PartFeatureTools(S);
        await Assert.ThrowsAsync<SwException>(() => tool.FeatureChamfer(null!, edges: [front], distanceMm: 1, distancesMm: [[1, 1]], doc: doc));
        var json = System.Text.Json.JsonDocument.Parse(await tool.FeatureChamfer(null!, edges: [front, back], edit: "C1",
            distancesMm: [[1.5, 2.5], [3, 3]], doc: doc)).RootElement;
        Assert.Equal(-(450 - 187.5), json.GetProperty("verified").GetProperty("volumeDeltaMm3").GetDouble(), V);
        var made = Assert.Single(json.GetProperty("alsoCreated").EnumerateArray().ToList());
        Assert.Equal("Chamfer", made.GetProperty("type").GetString());
        string madeName = made.GetProperty("name").GetString()!;
        var names = (await Ins.FeatureListAsync(doc, false, 500, 0)).Features.Select(x => x.Name).ToList();
        Assert.True(names.IndexOf("C1") < names.IndexOf(madeName) && names.IndexOf(madeName) < names.FindIndex(n => n.StartsWith("Cut-Extrude")),
            string.Join(", ", names));
        Assert.Equal(120000 - 187.5 - 450 - HoleMm3, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, Vq);
    }

    [Fact]
    public async Task Chamfer_flipEdges_flips_only_the_indexed_edge_of_two_meeting_at_a_corner()
    {
        // S51: two bottom edges meeting at the corner (50, 0, 30), one along x and one along z, 1/2 mm. Which face took the
        // 1 mm is read from the per-edge checks: the bottom ([0, -1, 0]) or the edge's own side face.
        var alongX = new EntityRef { At = [0, 0, 30] };
        var alongZ = new EntityRef { At = [50, 0, 0] };
        static (bool X, bool Z) OnSide(IReadOnlyList<string> checks)
        {
            bool x = checks.Any(c => Regex.IsMatch(c, @": 1 mm along F\d+ \(plane \[0, 0, 1\]\)"));
            bool z = checks.Any(c => Regex.IsMatch(c, @": 1 mm along F\d+ \(plane \[1, 0, 0\]\)"));
            Assert.Equal(2 - (x ? 1 : 0) - (z ? 1 : 0), checks.Count(c => Regex.IsMatch(c, @": 1 mm along F\d+ \(plane \[0, -1, 0\]\)")));
            return (x, z);
        }

        string doc = await BlockAsync("chamfer_flip_corner");
        var c = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [alongX, alongZ], Type = "distance_distance", DistanceMm = 1, Distance2Mm = 2, Name = "C1",
        });
        var plain = OnSide(c.Verified.Checks!);
        Assert.Equal(plain.X, plain.Z); // both on the bottom, or both on their side faces: one convention for the two

        // The edit flips edge 1 only: edge 0 keeps its side, edge 1 takes the other, and the bottom then holds the 1 on one
        // edge and the 2 on the other: warned.
        var e = await Pf.ChamferEditAsync(new ChamferEditRequest { Doc = doc, Feature = "C1", Edges = [alongX, alongZ], FlipEdges = [1] });
        var edited = OnSide(e.Verified.Checks!);
        Assert.True(edited == (plain.X, !plain.Z), $"plain {plain}, after flipEdges [1] {edited}: {string.Join(" | ", e.Verified.Checks!)}");
        Assert.Contains(e.Warnings!, w => w.Contains("first distance"));
        // SOLIDWORKS keeps one flip for edges that meet at a corner: one of the two goes to a chamfer of its own, said.
        Assert.Contains(e.Warnings!, w => w.Contains("one flip for chamfer edges that meet"));
        Assert.Equal("Chamfer", Assert.Single(e.AlsoCreated!).Type);

        // A new chamfer with flipEdges [1]: edge 0 as without a flip.
        string doc2 = await BlockAsync("chamfer_flip_corner_new");
        var n = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc2, Edges = [alongX, alongZ], FlipEdges = [1], Type = "distance_distance", DistanceMm = 1, Distance2Mm = 2,
        });
        Assert.True(OnSide(n.Verified.Checks!) == (plain.X, !plain.Z), string.Join(" | ", n.Verified.Checks!));

        // S75: newFaces lists the faces of both chamfers, each named by its own, in short too; for the edit as well.
        static void BothListed(FeatureResult r)
        {
            string also = Assert.Single(r.AlsoCreated!).Name;
            Assert.True(r.NewFaces?.Count == 2 && r.NewFaceCount == 2, $"newFaces {string.Join(", ", r.NewFaces?.Select(f => $"{f.Id} ({f.Feature})") ?? [])}, " +
                $"newFaceCount {r.NewFaceCount}, faceCountDelta {r.Verified.FaceCountDelta}, alsoCreated {also}");
            Assert.Equal(new[] { r.Feature.Name, also }, r.NewFaces!.Select(f => f.Feature));
            var brief = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(r)).RootElement.GetProperty("newFaces").EnumerateArray().ToList();
            Assert.False(brief[0].TryGetProperty("feature", out _));
            Assert.Equal(also, brief[1].GetProperty("feature").GetString());
        }
        BothListed(n);
        BothListed(e);
    }

    [Fact]
    public async Task Chamfer_measures_the_legs_on_circular_edges()
    {
        // S51 (b): a rod's two end edges, 1 and 2 mm; the legs are read from the cone, as on straight edges from the plane.
        string doc = await NewPartAsync("chamfer_rod");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 10 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 30 });
        var r = await Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [10, 0, 0] }, new EntityRef { At = [10, 30, 0] }],
            Type = "distance_distance", DistanceMm = 1, Distance2Mm = 2,
        });
        Assert.Contains(r.Verified.Checks!, c => c.Contains("legs measured on 2 edge(s)"));
        Assert.DoesNotContain(r.Verified.Checks!, c => c.Contains("not leg-checked"));
        // Per end: radial leg a, axial leg b removes ½·a·b·2π·(10 − a/3).
        double Ring(double a, double b) => 0.5 * a * b * 2 * Math.PI * (10 - a / 3);
        var ends = r.Verified.Checks!.Where(c => c.Contains(": 1 mm along F")).ToList();
        Assert.Equal(2, ends.Count);
        double want = -ends.Sum(c => Regex.IsMatch(c, @": 1 mm along F\d+ \(plane") ? Ring(1, 2) : Ring(2, 1));
        Assert.Equal(want, r.Verified.VolumeDeltaMm3, Vq);
        // One end with the 1 on its end face and the other with it on the cylinder is the swap a session met: warned.
        bool mixed = ends.Count(c => Regex.IsMatch(c, @": 1 mm along F\d+ \(plane")) == 1;
        Assert.Equal(mixed, r.Warnings?.Any(w => w.Contains("first distance")) == true);
    }

    [Fact]
    public async Task Chamfer_warns_of_a_sliver_left_by_a_distance_just_under_a_face_s_width()
    {
        // S51 (c): the front face is 20 high; 19.99995 leaves a strip 0.00005 × 100 = 0.005 mm².
        string doc = await BlockAsync("chamfer_sliver");
        var r = await Pf.ChamferAsync(new ChamferRequest { Doc = doc, Edges = [new EntityRef { At = [0, 20, 30] }], DistanceMm = 19.99995 });
        Assert.Contains(r.Warnings!, w => w.Contains("sliver") && w.Contains("mm²"));
    }

    [Fact]
    public async Task Chamfer_rejects_bad_input_and_rolls_back_an_oversized_chamfer()
    {
        string doc = await BlockAsync("chamfer_bad");
        var missing = await Assert.ThrowsAsync<SwException>(() => Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [0, 20, 30] }], Type = "distance_distance", DistanceMm = 2,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, missing.Code);
        var unknown = await Assert.ThrowsAsync<SwException>(() => Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [0, 20, 30] }], Type = "round", DistanceMm = 2,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, unknown.Code);

        int before = await FeatureCountAsync(doc);
        var big = await Assert.ThrowsAsync<SwException>(() => Pf.ChamferAsync(new ChamferRequest
        {
            Doc = doc, Edges = [new EntityRef { At = [0, 20, 30] }], DistanceMm = 30, // the front face is only 20 high
        }));
        AssertFailedAndRolledBack(big);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(120000, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, V);
    }

    // ------------------------------------------------------------------ shell

    [Fact]
    public async Task Shell_inward_2mm_removing_the_top_face_matches_the_oracle()
    {
        string doc = await BlockAsync("shell_in");
        var r = await Pf.ShellAsync(new ShellRequest { Doc = doc, RemoveFaces = [new EntityRef { At = [0, 20, 0] }], ThicknessMm = 2 });
        Assert.Equal(120000 - 96 * 56 * 18, r.Model.VolumeMm3, V); // 23 232 mm³
        Assert.Equal("Shell", r.Feature.Type);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("5/5 walls"));
        AssertBox(r.Model.Box, [-50, 0, -30], [50, 20, 30]);
        Assert.Equal("face", Assert.Single(r.Resolved!).Type);
    }

    [Fact]
    public async Task Shell_outward_puts_the_walls_outside()
    {
        string doc = await BlockAsync("shell_out");
        var r = await Pf.ShellAsync(new ShellRequest
        {
            Doc = doc, RemoveFaces = [new EntityRef { At = [0, 20, 0] }], ThicknessMm = 2, Outward = true,
        });
        Assert.Equal(104 * 22 * 64 - 120000, r.Model.VolumeMm3, V); // 26 432 mm³: the old block is the cavity
        AssertBox(r.Model.Box, [-52, -2, -32], [52, 20, 32]);
    }

    [Fact]
    public async Task Shell_rejects_a_zero_wall_and_rolls_back_one_thicker_than_the_part()
    {
        string doc = await BlockAsync("shell_bad");
        var zero = await Assert.ThrowsAsync<SwException>(() =>
            Pf.ShellAsync(new ShellRequest { Doc = doc, RemoveFaces = [new EntityRef { At = [0, 20, 0] }], ThicknessMm = 0 }));
        Assert.Equal(ErrorCodes.InvalidArgument, zero.Code);

        int before = await FeatureCountAsync(doc);
        var thick = await Assert.ThrowsAsync<SwException>(() =>
            Pf.ShellAsync(new ShellRequest { Doc = doc, RemoveFaces = [new EntityRef { At = [0, 20, 0] }], ThicknessMm = 25 }));
        AssertFailedAndRolledBack(thick);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(120000, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, V);
    }

    // ------------------------------------------------------------------ holes

    [Fact]
    public async Task Hole_drill_6x10_matches_the_cylinder_and_tip_oracle()
    {
        string doc = await BlockAsync("hole_drill");
        var r = await Pf.HoleAsync(new HoleRequest
        {
            Doc = doc, Points = [[20, 20, 10]], Type = "drill", DiameterMm = 6, End = "blind", DepthMm = 10,
        });
        Assert.Equal(-(Math.PI * 9 * 10 + TipMm3(3)), r.Verified.VolumeDeltaMm3, 0.05); // -299.73 mm³
        Assert.Equal("HoleWzd", r.Feature.Type);
        Assert.Contains("Ø", r.Feature.Name);
        var cyl = Assert.Single(r.NewFaces!, f => f.Surface == "cylinder");
        Assert.Equal(3, cyl.RadiusMm!.Value, 1e-6);
        double[] axisAt = cyl.AxisOriginMm!;
        Assert.Equal(20, axisAt[0], 1e-6);
        Assert.Equal(10, axisAt[2], 1e-6);
        Assert.Contains(r.NewFaces!, f => f.Surface == "cone");
        Assert.Contains(r.Verified.Checks!, c => c.Contains("10 mm deep"));
    }

    [Fact]
    public async Task Hole_names_each_placement_sketch_and_warns_while_it_is_under_defined()
    {
        // S38: the result named the hole's own sketch dimensions but not the sketch that places it, which SOLIDWORKS leaves
        // under defined; only model_review showed it (info, sketch_under_defined).
        string doc = await BlockAsync("hole_place");
        var r = await Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[-20, 20, 0], [20, 20, 0]], DiameterMm = 5, End = "through_all" });
        Assert.Equal(2, r.PlacementSketches!.Count);
        Assert.Equal([r.Feature.Name, Assert.Single(r.AlsoCreated!).Name], r.PlacementSketches.Select(p => p.Feature));
        Assert.All(r.PlacementSketches, p => Assert.Equal("under", p.Constrained));
        Assert.Equal(2, r.PlacementSketches.Select(p => p.Sketch).Distinct().Count());
        // Not the hole's profile sketch, which carries its diameter and depth.
        Assert.Contains(r.Dimensions!, x => x.Name.StartsWith("Hole Dia.@", StringComparison.Ordinal));
        Assert.DoesNotContain(r.Dimensions!, x => x.Name.EndsWith("@" + r.PlacementSketches[0].Sketch, StringComparison.Ordinal));

        // The oracle: model_review lists exactly these as under defined among the holes' sketches, not the hole profiles.
        var review = await new ReviewService(S).ReviewAsync(doc);
        var under = review.Issues.Where(i => i.Kind == "sketch_under_defined").Select(i => i.Where).ToHashSet();
        Assert.All(r.PlacementSketches, p => Assert.Contains(p.Sketch, under));
        // S48 (c): one warning names every placement sketch, and the way out once (it was one ~220-character sentence per hole).
        var placing = Assert.Single(r.Warnings!, w => w.Contains("placement sketch"));
        Assert.All(r.PlacementSketches, p => Assert.Contains($"'{p.Sketch}' of {p.Feature}", placing));
        Assert.Contains("are under defined", placing);
        Assert.Single(r.Warnings!, w => w.Contains("sketch_constrain"));
    }

    [Fact]
    public async Task Hole_through_all_at_two_points_makes_two_named_features()
    {
        string doc = await BlockAsync("hole_two");
        var r = await Pf.HoleAsync(new HoleRequest
        {
            Doc = doc, Points = [[-20, 20, 0], [20, 20, 0]], DiameterMm = 5, End = "through_all", Name = "Pin",
        });
        Assert.Equal(-2 * Math.PI * 6.25 * 20, r.Verified.VolumeDeltaMm3, Vq); // two Ø5 through 20: -785.40 mm³
        Assert.Equal("Pin1", r.Feature.Name);
        Assert.Equal("Pin2", Assert.Single(r.AlsoCreated!).Name);
        await AssertHoleAxesAsync([-20, 20], doc, 0, 2.5);
    }

    [Fact]
    public async Task Hole_on_an_explicit_face_projects_the_points_onto_it()
    {
        string doc = await BlockAsync("hole_face");
        var r = await Pf.HoleAsync(new HoleRequest
        {
            Doc = doc, Points = [[-30, 25, 0], [30, 25, 0]], Face = new EntityRef { At = [0, 20, 0] }, DiameterMm = 6, End = "through_all",
        });
        Assert.Equal(-2 * HoleMm3, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(r.Warnings!, w => w.Contains("mm off"));
        await AssertHoleAxesAsync([-30, 30], doc, 0);
    }

    [Fact]
    public async Task Hole_clearance_M5_normal_fit_is_within_the_clearance_range()
    {
        // Best-guess recipe (ANSI-metric screw clearances, fastener type 40): verify live.
        string doc = await BlockAsync("hole_clear");
        var r = await Pf.HoleAsync(new HoleRequest
        {
            Doc = doc, Points = [[0, 20, 0]], Type = "clearance", Size = "M5", Fit = "normal", End = "through_all",
        });
        var cyl = Assert.Single(r.NewFaces!, f => f.Surface == "cylinder");
        double rr = cyl.RadiusMm!.Value;
        Assert.InRange(rr, 2.65, 2.9); // Ø5.3 (close) .. Ø5.8 (loose); normal is Ø5.5
        Assert.Equal(-Math.PI * rr * rr * 20, r.Verified.VolumeDeltaMm3, Vq);
    }

    [Fact]
    public async Task Hole_counterbore_M5_has_a_wider_coaxial_bore_at_the_face()
    {
        // Best-guess recipe (counterbore Ø10 x 5.4 through Value1/Value2): verify live.
        string doc = await BlockAsync("hole_cbore");
        var r = await Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[0, 20, 0]], Type = "counterbore", Size = "M5", End = "through_all" });
        Assert.Contains(r.Verified.Checks!, c => c.Contains("c'bore"));
        var radii = r.NewFaces!.Where(f => f.Surface == "cylinder").Select(f => f.RadiusMm!.Value).OrderBy(v => v).ToList();
        Assert.True(radii.Count >= 2 && radii[^1] > radii[0], $"cylinders: {string.Join(", ", radii)}");
        Assert.Equal("removed", r.Verified.Material);
    }

    [Fact]
    public async Task Hole_countersink_M5_has_a_cone_at_the_face()
    {
        // Best-guess recipe (countersink Ø11.4 x 90° through Value1/Value2): verify live.
        string doc = await BlockAsync("hole_csink");
        var r = await Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[0, 20, 0]], Type = "countersink", Size = "M5", End = "through_all" });
        Assert.Contains(r.Verified.Checks!, c => c.Contains("c'sink"));
        Assert.Contains(r.NewFaces!, f => f.Surface == "cone");
        Assert.Equal("removed", r.Verified.Material);
    }

    [Fact]
    public async Task Hole_tapped_M6_is_made_as_its_tap_drill_without_the_experimental_flag()
    {
        Assert.SkipWhen(PartFeatureService.Experimental, "SWMCP_EXPERIMENTAL is set: the experimental tapped-hole path runs instead.");
        string doc = await BlockAsync("hole_tap");
        var r = await Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[0, 20, 0]], Type = "tapped", Size = "M6", DepthMm = 12 });
        var cyl = Assert.Single(r.NewFaces!, f => f.Surface == "cylinder");
        Assert.Equal(2.5, cyl.RadiusMm!.Value, 1e-6); // tap drill M6 x 1.0 = Ø5
        Assert.Equal(-(Math.PI * 6.25 * 12 + TipMm3(2.5)), r.Verified.VolumeDeltaMm3, 0.05);
        Assert.Contains(r.Warnings!, w => w.Contains("tap-drill"));
    }

    [Fact]
    public async Task Hole_rejects_missing_depth_points_off_the_model_curved_faces_and_overlaps()
    {
        string doc = await BlockAsync("hole_bad");
        await HoleCutAsync(doc, 0, 0, 10); // a Ø10 hole: its wall is a cylinder at r 5
        double vol = (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value;
        int before = await FeatureCountAsync(doc);

        var depth = await Assert.ThrowsAsync<SwException>(() =>
            Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[20, 20, 10]], DiameterMm = 6 }));
        Assert.Equal(ErrorCodes.InvalidArgument, depth.Code);
        var off = await Assert.ThrowsAsync<SwException>(() =>
            Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[20, 50, 10]], DiameterMm = 6, End = "through_all" }));
        Assert.Equal(ErrorCodes.EntityNotFound, off.Code);
        var curved = await Assert.ThrowsAsync<SwException>(() =>
            Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[5, 10, 0]], DiameterMm = 2, End = "through_all" }));
        Assert.Equal(ErrorCodes.InvalidArgument, curved.Code);
        var overlap = await Assert.ThrowsAsync<SwException>(() =>
            Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[20, 20, 10], [22, 20, 10]], DiameterMm = 6, End = "through_all" }));
        Assert.Equal(ErrorCodes.InvalidArgument, overlap.Code);

        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(vol, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, V);
    }

    [Fact]
    public async Task Hole_failing_at_the_second_point_removes_the_first_one_too()
    {
        string doc = await BlockAsync("hole_partial");
        int before = await FeatureCountAsync(doc);
        // The second point is 30 mm above the model: no face there.
        var ex = await Assert.ThrowsAsync<SwException>(() =>
            Pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[-20, 20, 0], [20, 50, 0]], DiameterMm = 6, End = "through_all" }));
        Assert.Equal(ErrorCodes.EntityNotFound, ex.Code);
        Assert.Contains("points[1]", ex.Message);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(120000, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, V);
    }

    // ------------------------------------------------------------------ results

    [Fact]
    public async Task A_feature_result_lists_its_new_faces_short_and_the_ids_still_resolve()
    {
        // S45: a boss on the block gives three faces; as a tool returns them they are id and surface only, and in full
        // with faceDetail. The short list is enough to go on: the cap's id takes the next sketch.
        string doc = await BlockAsync("faces_short");
        var boss = await BossAsync(doc, 0, 0);
        string brief = ResultJson.Serialize(boss);
        Assert.DoesNotContain("pickMm", brief);
        Assert.DoesNotContain("areaMm2", brief);
        var faces = System.Text.Json.JsonDocument.Parse(brief).RootElement.GetProperty("newFaces").EnumerateArray()
            .Select(f => (Id: f.GetProperty("id").GetString()!, Surface: f.GetProperty("surface").GetString()!, Fields: f.EnumerateObject().Count()))
            .ToList();
        Assert.Equal(boss.NewFaces!.Count, faces.Count);
        Assert.All(faces, f => Assert.Equal(2, f.Fields));
        Assert.Contains(faces, f => f.Surface == "cylinder");
        Assert.True(brief.Length < ResultJson.Serialize(boss, detail: true).Length - 200, "the short list saves little");
        Assert.Contains("pickMm", ResultJson.Serialize(boss, detail: true));

        // The boss's cap is its plane face at y = 30: found by its id alone.
        string cap = boss.NewFaces!.Single(f => f.Surface == "plane" && Math.Abs(f.PickMm[1] - 30) < 1e-6).Id;
        Assert.Contains(faces, f => f.Id == cap && f.Surface == "plane");
        await Sk.StartAsync(doc, new EntityRef { Id = cap }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 30, 0], RadiusMm = 2 }]);
        var pin = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 });
        Assert.Equal(Math.PI * 4 * 5, pin.Verified.VolumeDeltaMm3, Vq);
    }

    [Fact]
    public async Task A_blind_cut_that_leaves_the_body_passes_on_its_volume_and_a_kept_failure_takes_its_name()
    {
        // S40: a blind cut 30 deep from the top of the 20 mm block has no floor: it used to be refused ("no floor face at
        // 30 mm") and rolled back, though the cut was the one asked for.
        string doc = await BlockAsync("cut_breaks_out");
        await Sk.StartAsync(doc, new EntityRef { At = [-20, 20, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [-20, 20, 0], RadiusMm = 3 }]);
        var through = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 30, Name = "ThroughHole" });
        Assert.Equal(-Math.PI * 9 * 20, through.Verified.VolumeDeltaMm3, Vq);
        Assert.Equal("ThroughHole", through.Feature.Name);
        Assert.Contains(through.Verified.Checks!, c => c.Contains("broke out of the body"));
        // S48 (a): the line names the depth dimension as the result's dimensions do, by the name the call gave.
        Assert.Contains(through.Dimensions!, x => x.Name == "D1@ThroughHole");
        Assert.Contains(through.Verified.Checks!, c => c.Contains("(D1@ThroughHole reads 30 mm)"));

        // A cut that ends inside the body still shows its floor, and no such line.
        await Sk.StartAsync(doc, new EntityRef { At = [20, 20, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [20, 20, 0], RadiusMm = 3 }]);
        var pocket = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 5 });
        Assert.Equal(-Math.PI * 9 * 5, pocket.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(pocket.Verified.Checks!, c => c.Contains("floor at 5 mm"));
        Assert.DoesNotContain(pocket.Verified.Checks!, c => c.Contains("broke out"));

        // A failure kept with keepOnFailure takes the name the call gave: a boss that lies inside the block adds nothing.
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0, 20], RadiusMm = 3 }]);
        var kept = await Assert.ThrowsAsync<SwException>(() =>
            Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Name = "Inner", KeepOnFailure = true }));
        Assert.Contains("kept as 'Inner' (keepOnFailure)", kept.Message);
        Assert.Contains((await Ins.FeatureListAsync(doc, false, 500, 0)).Features, f => f.Name == "Inner");
    }

    [Fact]
    public async Task A_blind_cut_from_a_plane_inside_the_body_that_leaves_it_passes_on_its_volume()
    {
        // S64 (a): from a plane at y = 10 inside the 20 mm block, a cut 13 deep along +y leaves the top at y = 20. Its only
        // planar face is where it starts, on the plane: it used to be refused, "no floor face at 13 mm along [0, 1, 0]
        // (planar faces at 0 mm)", while the cut was the one asked for.
        string doc = await BlockAsync("cut_from_inside");
        var plane = await new ReferenceService(S).PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "top" }, OffsetMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { Name = plane.Feature.Name }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 10, 0], RadiusMm = 3 }]);
        var up = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 13, Direction = "normal" });
        Assert.Equal(-Math.PI * 9 * 10, up.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(up.Verified.Checks!, c => c.Contains("no floor at 13 mm") && c.Contains("broke out of the body"));

        // The sketch it consumed takes a second feature: the same circle cut the other way, out through the bottom.
        var down = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Sketch = up.ConsumedSketch, Cut = true, DepthMm = 13, Direction = "reverse" });
        Assert.Equal(-Math.PI * 9 * 10, down.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(down.Verified.Checks!, c => c.Contains("broke out of the body"));

        // From the same plane, a cut that ends inside the body still shows its floor, and no such line.
        await Sk.StartAsync(doc, new EntityRef { Name = plane.Feature.Name }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [20, 10, 0], RadiusMm = 3 }]);
        var pocket = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 5, Direction = "normal" });
        Assert.Equal(-Math.PI * 9 * 5, pocket.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(pocket.Verified.Checks!, c => c.Contains("floor at 5 mm"));
        Assert.DoesNotContain(pocket.Verified.Checks!, c => c.Contains("broke out"));
    }

    [Fact]
    public async Task A_blind_cut_whose_depth_equals_the_material_says_its_end_lies_on_the_far_face()
    {
        // S84 (c): a cut 20 deep through the 20 mm block, the depth equal to the material on purpose, used to say "no floor at
        // 20 mm: the cut broke out of the body before its end", a right result worded as a fault. Its walls end on the far
        // face: "through". A cut deeper than the material still says it broke out.
        string doc = await BlockAsync("cut_equals_wall");
        await Sk.StartAsync(doc, new EntityRef { At = [-20, 20, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [-20, 20, 0], RadiusMm = 3 }]);
        var exact = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 20, Name = "ExactHole" });
        Assert.Equal(-Math.PI * 9 * 20, exact.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(exact.Verified.Checks!, c => c.Contains("through: the end lies on the far face") && c.Contains("(D1@ExactHole reads 20 mm)"));
        Assert.DoesNotContain(exact.Verified.Checks!, c => c.Contains("no floor") || c.Contains("broke out"));

        await Sk.StartAsync(doc, new EntityRef { At = [20, 20, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [20, 20, 0], RadiusMm = 3 }]);
        var deeper = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 25 });
        Assert.Contains(deeper.Verified.Checks!, c => c.Contains("no floor at 25 mm") && c.Contains("broke out of the body"));
        Assert.DoesNotContain(deeper.Verified.Checks!, c => c.Contains("through:"));
    }

    // ------------------------------------------------------------------ linear pattern

    [Fact]
    public async Task Linear_pattern_of_a_hole_along_plus_x_matches_the_oracle()
    {
        string doc = await BlockAsync("lpat_x");
        var seed = await HoleCutAsync(doc, -40, -20);
        Assert.Equal(-HoleMm3, seed.Verified.VolumeDeltaMm3, Vq);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 4, SpacingMm = 20,
        });
        Assert.Equal(3 * seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq); // -1 696.46 mm³
        Assert.Equal("LPattern", r.Feature.Type);
        Assert.Equal([1, 0, 0], r.DirectionModel!);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("expected positions: 3/3"));
        await AssertHoleAxesAsync([-40, -20, 0, 20], doc, 0);
    }

    [Fact]
    public async Task Linear_pattern_toward_minus_x_runs_the_requested_way()
    {
        string doc = await BlockAsync("lpat_minus_x");
        var seed = await HoleCutAsync(doc, 40, -20);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "-x", Count = 3, SpacingMm = 30,
        });
        Assert.Equal(2 * seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Equal([-1, 0, 0], r.DirectionModel!);
        await AssertHoleAxesAsync([-20, 10, 40], doc, 0);
    }

    [Fact]
    public async Task Linear_pattern_in_two_directions_fills_the_grid()
    {
        string doc = await BlockAsync("lpat_grid");
        var seed = await HoleCutAsync(doc, -40, -20);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 3, SpacingMm = 20,
            Direction2 = "+z", Count2 = 2, Spacing2Mm = 30,
        });
        Assert.Equal(5 * seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("expected positions: 5/5"));
        await AssertHoleAxesAsync([-40, -40, -20, -20, 0, 0], doc, 0);
        await AssertHoleAxesAsync([-20, -20, -20, 10, 10, 10], doc, 2);
    }

    [Fact]
    public async Task Linear_pattern_dimensions_say_which_direction_each_belongs_to()
    {
        // S146: a 2 x 3 pattern's four dimensions (two counts, two spacings) came back as D4, D2, D3, D1 with nothing saying
        // which count or spacing is direction 1's. Each row now carries its role: count1, spacing1, count2, spacing2.
        string doc = await BlockAsync("lpat_roles");
        var seed = await HoleCutAsync(doc, -40, -20);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 2, SpacingMm = 30,
            Direction2 = "+z", Count2 = 3, Spacing2Mm = 20,
        });
        static void AssertRoles(IReadOnlyList<DimensionInfo> dims)
        {
            Assert.Equal(4, dims.Count);
            var expected = new Dictionary<string, double> { ["count1"] = 2, ["spacing1"] = 30, ["count2"] = 3, ["spacing2"] = 20 };
            foreach (var (role, value) in expected)
                Assert.Equal(value, Assert.Single(dims, x => x.Role == role).Value);
        }
        AssertRoles(r.Dimensions!);
        var listed = await new FeatureManagementService(S).DimensionListAsync(doc, r.Feature.Name);
        AssertRoles(listed.Dimensions);

        // Equal counts and equal spacings: the role comes from the dimension, not from its value.
        string doc2 = await BlockAsync("lpat_roles_equal");
        var seed2 = await HoleCutAsync(doc2, -40, -20);
        var q = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc2, Features = [seed2.Feature.Name], Direction = "+x", Count = 2, SpacingMm = 20,
            Direction2 = "+z", Count2 = 2, Spacing2Mm = 20,
        });
        Assert.Equal(["count1", "count2", "spacing1", "spacing2"], q.Dimensions!.Select(x => x.Role!).Order().ToArray());

        // One direction: no second count or spacing exists.
        string doc3 = await BlockAsync("lpat_roles_one");
        var seed3 = await HoleCutAsync(doc3, -40, -20);
        var one = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc3, Features = [seed3.Feature.Name], Direction = "+x", Count = 3, SpacingMm = 20,
        });
        Assert.Equal(["count1", "spacing1"], one.Dimensions!.Select(x => x.Role!).Order().ToArray());
    }

    [Fact]
    public async Task Linear_pattern_runs_direction_2_the_requested_way_when_its_own_way_leaves_the_part()
    {
        // S41: from z = 20 the second row belongs at z = -10. SOLIDWORKS' own sense puts it at z = 50, off the block, where
        // the cuts leave no faces: it used to come back ok with two rows' worth of holes missing and two warnings.
        string doc = await BlockAsync("lpat_grid_minus_z");
        var seed = await HoleCutAsync(doc, -40, 20);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 3, SpacingMm = 20,
            Direction2 = "-z", Count2 = 2, Spacing2Mm = 30,
        });
        Assert.Equal(5 * seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("expected positions: 5/5"));
        Assert.Null(r.Warnings);
        await AssertHoleAxesAsync([-40, -40, -20, -20, 0, 0], doc, 0);
        await AssertHoleAxesAsync([-10, -10, -10, 20, 20, 20], doc, 2);

        // The requested sense is the one that leaves the part: toward +z from z = 20. The other way is tried, fits, and is
        // not taken; the result is the pattern as asked, with its warning.
        string doc2 = await BlockAsync("lpat_grid_off");
        var seed2 = await HoleCutAsync(doc2, -40, 20);
        var off = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc2, Features = [seed2.Feature.Name], Direction = "+x", Count = 3, SpacingMm = 20,
            Direction2 = "+z", Count2 = 2, Spacing2Mm = 30,
        });
        Assert.Equal(2 * seed2.Verified.VolumeDeltaMm3, off.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(off.Warnings!, w => w.Contains("formed nothing")); // S347: named; the other row's faces are all found
        Assert.Contains(off.Verified.Checks!, c => c.Contains("it is the requested one that leaves instances out"));
        await AssertHoleAxesAsync([20, 20, 20], doc2, 2);
    }

    [Fact]
    public async Task Dimension_set_of_a_pattern_count_warns_of_instances_that_formed_nothing()
    {
        // S156: a 1 x 2 pattern of a hole near the block's +x end, direction 1 unused (count 1). Its direction-1 count
        // raised to 2 runs the new column along SOLIDWORKS' own sense of the Right plane's normal, +x: x = 60, off the
        // block, where it forms nothing. It came back ok, volumeDeltaMm3 0, no warning.
        string doc = await BlockAsync("lpat_count_off");
        var seed = await HoleCutAsync(doc, 40, -20);
        var pat = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 1, SpacingMm = 30,
            Direction2 = "+z", Count2 = 2, Spacing2Mm = 30,
        });
        Assert.Equal(seed.Verified.VolumeDeltaMm3, pat.Verified.VolumeDeltaMm3, Vq);
        var m = new FeatureManagementService(S);
        var dims = await m.DimensionListAsync(doc, pat.Feature.Name);
        string count1 = Assert.Single(dims.Dimensions, x => x.Unit == "count" && x.Value == 1).Name;
        string count2 = Assert.Single(dims.Dimensions, x => x.Unit == "count" && x.Value == 2).Name;
        // Which spacing is direction 2's the dimensions don't say (S146): both set to 20, direction 1's moving nothing yet.
        var spacings = dims.Dimensions.Where(x => x.Unit == "mm").Select(x => new DimensionValue { Name = x.Name, Value = 20 }).ToList();
        Assert.Equal(2, spacings.Count);

        // Direction 2 raised to 3 rows 20 apart: z = -20, 0, 20, all on the block. Every instance formed: no warning.
        var ok = await m.DimensionSetAsync(doc, [new DimensionValue { Name = count2, Value = 3 }, .. spacings]);
        Assert.Equal(seed.Verified.VolumeDeltaMm3, ok.VolumeDeltaMm3!.Value, Vq);
        Assert.Null(ok.Warnings);

        var r = await m.DimensionSetAsync(doc, [new DimensionValue { Name = count1, Value = 2 }]);
        Assert.Equal(0, r.VolumeDeltaMm3!.Value, Vq);
        Assert.Contains(r.Warnings ?? [], w => w.Contains("formed nothing") && w.Contains("(2, 1)") && w.Contains("(2, 3)")
                                                 && w.Contains("Direction 1 runs off the body") && w.Contains("other way"));
        Assert.Contains(r.Warnings ?? [], w => w.Contains("volume did not change"));
    }

    [Fact]
    public async Task Dimension_set_of_a_pattern_spacing_off_the_body_both_ways_names_the_spacing_not_the_flip()
    {
        // S166: a 2 x 3 pattern of a hole at x = 40, direction 1 "-x" 30 (the column at x = 10, proven). Spacing 1 set to
        // 100 puts the column at x = -60, off the block (x -50 to 50), and flipped at x = 140, off it too. The warning
        // blamed the direction and named its flip as the way out.
        string doc = await BlockAsync("lpat_spacing_off");
        var seed = await HoleCutAsync(doc, 40, -20);
        var pat = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "-x", Count = 2, SpacingMm = 30,
            Direction2 = "+z", Count2 = 3, Spacing2Mm = 20,
        });
        Assert.Equal(5 * seed.Verified.VolumeDeltaMm3, pat.Verified.VolumeDeltaMm3, Vq); // the seed aside
        var m = new FeatureManagementService(S);
        string spacing1 = Assert.Single(pat.Dimensions!, x => x.Role == "spacing1").Name;
        var r = await m.DimensionSetAsync(doc, [new DimensionValue { Name = spacing1, Value = 100 }]);
        Assert.Equal(-3 * seed.Verified.VolumeDeltaMm3, r.VolumeDeltaMm3!.Value, Vq); // the column's three holes gone
        string w = Assert.Single(r.Warnings ?? [], x => x.Contains("formed nothing"));
        Assert.Contains("(2, 1), (2, 2), (2, 3)", w);
        Assert.Contains($"'{spacing1}'", w);
        Assert.Contains("in either sense", w);
        Assert.DoesNotContain("flipped", w);
        Assert.DoesNotContain("feature_delete", w);
    }

    [Fact]
    public async Task Linear_pattern_runs_a_direction_of_count_1_the_requested_way_when_its_count_is_raised()
    {
        // S165: a hole near the block's +x end patterned 1 x 2 with direction 1 "-x" (count 1). The result read
        // directionModel [-1, 0, 0], while SOLIDWORKS kept its own sense, +x: count 1 raised to 2 put the new column at
        // x = 70, off the block, where it formed nothing.
        string doc = await BlockAsync("lpat_count1_minus_x");
        var seed = await HoleCutAsync(doc, 40, -20);
        var pat = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "-x", Count = 1, SpacingMm = 30,
            Direction2 = "+z", Count2 = 2, Spacing2Mm = 30,
        });
        Assert.Equal(seed.Verified.VolumeDeltaMm3, pat.Verified.VolumeDeltaMm3, Vq);
        Assert.Equal([-1, 0, 0], pat.DirectionModel!);
        Assert.Contains(pat.Verified.Checks!, c => c.Contains("direction 1 (count 1) set to run along [-1, 0, 0]"));
        Assert.DoesNotContain(pat.Verified.Checks!, c => c.Contains("direction flipped"));
        Assert.Null(pat.Warnings);
        var m = new FeatureManagementService(S);
        string count1 = Assert.Single(pat.Dimensions!, x => x.Role == "count1").Name;
        var r = await m.DimensionSetAsync(doc, [new DimensionValue { Name = count1, Value = 2 }]);
        Assert.Null(r.Warnings);
        Assert.Equal(2 * seed.Verified.VolumeDeltaMm3, r.VolumeDeltaMm3!.Value, Vq);
        await AssertHoleAxesAsync([10, 10, 40, 40], doc, 0);

        // Direction 2 of count 1, "-z" from z = 20: raised to 2, the row belongs at z = -10, not at z = 50, off the block.
        string doc2 = await BlockAsync("lpat_count1_minus_z");
        var seed2 = await HoleCutAsync(doc2, -40, 20);
        var pat2 = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc2, Features = [seed2.Feature.Name], Direction = "+x", Count = 3, SpacingMm = 20,
            Direction2 = "-z", Count2 = 1, Spacing2Mm = 30,
        });
        Assert.Equal(2 * seed2.Verified.VolumeDeltaMm3, pat2.Verified.VolumeDeltaMm3, Vq);
        string count2 = Assert.Single(pat2.Dimensions!, x => x.Role == "count2").Name;
        var r2 = await m.DimensionSetAsync(doc2, [new DimensionValue { Name = count2, Value = 2 }]);
        Assert.Null(r2.Warnings);
        Assert.Equal(3 * seed2.Verified.VolumeDeltaMm3, r2.VolumeDeltaMm3!.Value, Vq);
        await AssertHoleAxesAsync([-10, -10, -10, 20, 20, 20], doc2, 2);

        // Along an edge reference no rule gives SOLIDWORKS' sense: count 1 there is said to be unproven.
        string doc3 = await BlockAsync("lpat_count1_edge");
        var seed3 = await HoleCutAsync(doc3, 40, -20);
        var pat3 = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc3, Features = [seed3.Feature.Name], DirectionRef = new EntityRef { Type = "edge", At = [0, 20, 30] },
            Direction = "-x", Count = 1, SpacingMm = 30, Direction2 = "+z", Count2 = 2, Spacing2Mm = 30,
        });
        Assert.Contains(pat3.Warnings ?? [], w => w.Contains("Direction 1 has count 1") && w.Contains("a count of 2 or more"));
    }

    [Fact]
    public async Task Linear_pattern_along_a_slanted_edge_takes_the_side_the_axis_names()
    {
        // S41 (b): a 10 mm chamfer on the block's upright corner edge leaves a top edge from (40, 20, 30) to (50, 20, 20).
        // 'direction' with a reference says which way along it; "-x" was refused as not parallel, with a hint to pass "+".
        string doc = await BlockAsync("lpat_slanted");
        await Pf.ChamferAsync(new ChamferRequest { Doc = doc, Edges = [new EntityRef { At = [50, 10, 30] }], DistanceMm = 10 });
        var seed = await HoleCutAsync(doc, 0, 0);
        var slanted = new EntityRef { Type = "edge", At = [45, 20, 25] };
        double step = 20 / Math.Sqrt(2);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], DirectionRef = slanted, Direction = "-x", Count = 2, SpacingMm = 20,
        });
        Assert.Equal(seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Equal(-Math.Sqrt(0.5), r.DirectionModel![0], 1e-6);
        Assert.Equal(Math.Sqrt(0.5), r.DirectionModel![2], 1e-6);
        await AssertHoleAxesAsync([Math.Round(-step, 3), 0], doc, 0);
        await AssertHoleAxesAsync([0, Math.Round(step, 3)], doc, 2);

        // Square to the reference, an axis can't say which way.
        var square = await Assert.ThrowsAsync<SwException>(() => Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], DirectionRef = slanted, Direction = "+y", Count = 2, SpacingMm = 20,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, square.Code);
        Assert.DoesNotContain("\"+\"/\"-\"", square.Hint!);
    }

    [Fact]
    public async Task Linear_pattern_along_an_edge_reference()
    {
        string doc = await BlockAsync("lpat_edge");
        var seed = await HoleCutAsync(doc, -40, 0);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], DirectionRef = new EntityRef { Type = "edge", At = [0, 20, 30] }, Direction = "+x",
            Count = 3, SpacingMm = 25,
        });
        Assert.Equal(2 * seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Equal([1, 0, 0], r.DirectionModel!);
        await AssertHoleAxesAsync([-40, -15, 10], doc, 0);
        Assert.Equal("edge", Assert.Single(r.Resolved!).Type);
    }

    [Fact]
    public async Task Linear_pattern_of_a_boss_adds_its_volume_per_instance()
    {
        string doc = await BlockAsync("lpat_boss");
        var seed = await BossAsync(doc, -40, 0);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 3, SpacingMm = 25,
        });
        Assert.Equal(2 * Math.PI * 25 * 10, r.Verified.VolumeDeltaMm3, Vq); // 1 570.80 mm³
        Assert.Equal("added", r.Verified.Material);
        await AssertHoleAxesAsync([-40, -15, 10], doc, 0, 5);
    }

    [Fact]
    public async Task Linear_pattern_reports_the_rebuild_warning_of_the_pattern_it_keeps_by_its_new_name()
    {
        // S84 (b): a boss instance off the body gives the pattern warning 51 (swSketchErrorExtRefFail). From x = 40 toward
        // -x, SOLIDWORKS' own sense runs +x, off the block: that pattern has the warning and is taken back, the flipped one
        // lands whole. The warning of the one taken back was reported, under its default name.
        string doc = await BlockAsync("lpat_warn_gone");
        var seed = await BossAsync(doc, 40, 0);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "-x", Count = 3, SpacingMm = 30, Name = "Row",
        });
        Assert.Equal("Row", r.Feature.Name);
        Assert.Equal(2 * Math.PI * 25 * 10, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Null(r.Feature.Warning);
        Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("rebuild"));

        // A 10 x 10 x 3 block from x = 10 to 20, patterned toward -x: the instance at x = -80 to -70 lies off the block and
        // the pattern kept has warning 51 after a rebuild too (a cylinder's instance off the block gives none). It is real,
        // said once, by the name the pattern was given.
        string doc2 = await BlockAsync("lpat_warn_kept");
        await Sk.StartAsync(doc2, new EntityRef { At = [15, 20, 10] }, false);
        await Sk.AddAsync(doc2, [new SketchEntity { Kind = "rectangle", Corners = [[10, 20, 5], [20, 20, 15]] }]);
        var seed2 = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc2, DepthMm = 3 });
        Assert.Equal(300, seed2.Verified.VolumeDeltaMm3, V);
        var kept = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc2, Features = [seed2.Feature.Name], Direction = "-x", Count = 4, SpacingMm = 30, Name = "Row",
        });
        Assert.Equal("Row", kept.Feature.Name);
        Assert.Equal(600, kept.Verified.VolumeDeltaMm3, V); // two instances on the block
        Assert.True(kept.Feature.Warning);
        var rebuild = Assert.Single(kept.Warnings!, w => w.Contains("rebuild"));
        Assert.Equal("'Row' has rebuild warning 51 (swSketchErrorExtRefFail).", rebuild);
    }

    [Fact]
    public async Task Linear_pattern_volume_per_instance_leaves_out_an_instance_that_formed_nothing()
    {
        // S125: the 10 x 10 x 3 block from x = 10 to 20 patterned toward -x, 4 x 30: two instances land on the block (300
        // each), the last at x = -80 is off it and adds nothing. The check said "volume change per instance 200 mm³
        // (3 instance(s))", an average over the instance that formed nothing.
        string doc = await BlockAsync("lpat_per_instance");
        await Sk.StartAsync(doc, new EntityRef { At = [15, 20, 10] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[10, 20, 5], [20, 20, 15]] }]);
        var seed = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 3 });
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "-x", Count = 4, SpacingMm = 30,
        });
        Assert.Equal(600, r.Verified.VolumeDeltaMm3, V);
        string per = Assert.Single(r.Verified.Checks!, c => c.Contains("volume change per instance"));
        Assert.Contains("300 mm³", per);
        Assert.Contains("2 of 3", per);
        Assert.Contains("place 4 formed nothing", per);
    }

    [Fact]
    public async Task Linear_pattern_area_and_not_found_lines_leave_out_an_instance_that_formed_nothing()
    {
        // S167: the same block and pattern as S125's. Beside the volume line the area line read "x 3 seed copies" (the
        // instance that formed nothing counted) and the not-found line named no place.
        string doc = await BlockAsync("lpat_area_empty");
        await Sk.StartAsync(doc, new EntityRef { At = [15, 20, 10] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[10, 20, 5], [20, 20, 15]] }]);
        var seed = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 3 });
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "-x", Count = 4, SpacingMm = 30,
        });
        var warnings = r.Warnings ?? [];
        string all = string.Join(" | ", warnings);
        Assert.False(warnings.Any(w => w.Contains("x 3 seed copies")), "the area line counts the empty instance: " + all);
        var area = warnings.SingleOrDefault(w => w.Contains("seed copies"));
        if (area is not null) Assert.Contains("x 2 seed copies", area);
        // S347: the other places' faces are all found, so the warning is the place that formed nothing alone.
        Assert.Single(warnings, w => w.Contains("place 4 formed nothing"));
        Assert.DoesNotContain("not found", all);
    }

    [Fact]
    public async Task Linear_pattern_of_copies_that_overlap_calls_no_place_that_changed_material_empty()
    {
        // S326: a boss 10 x 10 x 5, three at 5 mm: places 2 and 3 add 250 mm³ each. Place 2's end faces lie inside the
        // seed and place 3, so it "formed nothing", and the 500 mm³ of the two read as one instance's.
        string doc = await BlockAsync("lpat_overlap");
        var seed = await RectAsync(doc, [0, 20, 0], 0, 10, -5, 5, 5);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest { Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 3, SpacingMm = 5 });
        Assert.Equal(500, r.Verified.VolumeDeltaMm3, V);
        string all = string.Join(" | ", [.. r.Verified.Checks!, .. r.Warnings ?? []]);
        Assert.False(all.Contains("formed nothing"), all);
        Assert.Contains("volume change per instance 250 mm³ (2 instance(s))", r.Verified.Checks!);
        Assert.Contains(r.Warnings ?? [], w => w.Contains("x 2 seed copies: instances overlap, merge or are clipped")); // S217's, right

        // A cut running off the block (x 30 to 40, five at 5 mm), two rows: places 2 and 3 of a row remove 250 each, the second
        // row's first 500. Place 4 (45 to 55) falls in what place 3 removed and past the edge, place 5 is off: nothing.
        string cut = await BlockAsync("lpat_overlap_cut");
        var pocket = await RectAsync(cut, [0, 20, 0], 30, 40, -5, 5, 5, cut: true);
        var c = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = cut, Features = [pocket.Feature.Name], Direction = "+x", Count = 5, SpacingMm = 5, Direction2 = "+z", Count2 = 2, Spacing2Mm = 20,
        });
        Assert.Equal(-1500, c.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance -300 mm³ (5 of 9 instance(s); places (4, 1), (4, 2), (5, 1), (5, 2) formed nothing and are left out)", c.Verified.Checks!);

        // A boss that fills the gap between two there already: its end faces are gone, the 500 mm³ are its own.
        string gap = await BlockAsync("lpat_gap");
        await RectAsync(gap, [0, 20, 0], 10, 20, -5, 5, 5);
        await RectAsync(gap, [0, 20, 0], 30, 40, -5, 5, 5);
        var plug = await RectAsync(gap, [0, 20, 0], -20, -10, -5, 5, 5);
        var g = await Pf.LinearPatternAsync(new LinearPatternRequest { Doc = gap, Features = [plug.Feature.Name], Direction = "+x", Count = 2, SpacingMm = 40 });
        Assert.Contains("volume change per instance 500 mm³ (1 instance(s))", g.Verified.Checks!);
        Assert.DoesNotContain(g.Warnings ?? [], w => w.Contains("formed nothing"));
    }

    private Task<FeatureResult> RowAsync(string doc, FeatureResult seed, string direction, int count, double spacing, int? rows = null) =>
        Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = direction, Count = count, SpacingMm = spacing,
            Direction2 = rows is null ? null : "+z", Count2 = rows, Spacing2Mm = rows is null ? null : 20,
        });

    [Fact]
    public async Task Linear_pattern_of_overlapping_cuts_that_run_off_the_edge_is_made_the_requested_way()
    {
        // S329: a cut x 30 to 40, 10 x 5, in a block that ends at x = 50, five at 5 mm: places 2 and 3 remove 250 mm³ each up to
        // the edge, place 4 (45 to 55) has nothing left to cut, place 5 is off. No copy leaves an end face, and the pattern was
        // refused: "only the opposite direction does".
        string doc = await BlockAsync("lpat_off_edge");
        var seed = await RectAsync(doc, [0, 20, 0], 30, 40, -5, 5, 5, cut: true);
        var r = await RowAsync(doc, seed, "+x", 5, 5);
        Assert.Equal(-500, r.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance -250 mm³ (2 of 4 instance(s); places 4, 5 formed nothing and are left out)", r.Verified.Checks!);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("5 x 5 mm along [1, 0, 0]"));

        // Toward -x, which SOLIDWORKS runs only flipped.
        string left = await BlockAsync("lpat_off_edge_minus");
        var seedLeft = await RectAsync(left, [0, 20, 0], -40, -30, -5, 5, 5, cut: true);
        var l = await RowAsync(left, seedLeft, "-x", 5, 5);
        Assert.Equal(-500, l.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance -250 mm³ (2 of 4 instance(s); places 4, 5 formed nothing and are left out)", l.Verified.Checks!);
    }

    [Fact]
    public async Task Linear_pattern_whose_copies_join_from_edge_to_edge_or_wall_to_wall_is_made_and_the_wrong_way_refused()
    {
        // S329: ten cuts 10 wide at 10 mm make one groove over the whole block: none leaves an end face, each removes 500 mm³.
        string doc = await BlockAsync("lpat_groove");
        var seed = await RectAsync(doc, [0, 20, 0], -50, -40, -5, 5, 5, cut: true);
        int before = await FeatureCountAsync(doc);
        var off = await Assert.ThrowsAsync<SwException>(() => RowAsync(doc, seed, "-x", 10, 10)); // every copy off the block
        AssertFailedAndRolledBack(off);
        Assert.Equal(before, await FeatureCountAsync(doc));
        var r = await RowAsync(doc, seed, "+x", 10, 10);
        Assert.Equal(-4500, r.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance -500 mm³ (9 instance(s))", r.Verified.Checks!);

        // Two cuts 40 apart, the second at the edge, four at 10 mm: toward +x they join up (1500 mm³), and that same material fits
        // copies of the second toward -x. Asked for -x, both run that way: 3000 mm³.
        string pair = await BlockAsync("lpat_pair");
        var first = await RectAsync(pair, [0, 20, 25], 0, 10, -5, 5, 5, cut: true);
        var second = await RectAsync(pair, [0, 20, 25], 40, 50, -5, 5, 5, cut: true);
        Task<FeatureResult> PairAsync(string direction, EntityRef? edge = null) => Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = pair, Features = [first.Feature.Name, second.Feature.Name], Direction = direction, DirectionRef = edge, Count = 4, SpacingMm = 10,
        });
        var minus = await PairAsync("-x");
        Assert.Equal(-3000, minus.Verified.VolumeDeltaMm3, V);
        await new FeatureManagementService(S).DeleteAsync(pair, [minus.Feature.Name]);
        var plus = await PairAsync("+x");
        Assert.Equal(-1500, plus.Verified.VolumeDeltaMm3, V);
        await new FeatureManagementService(S).DeleteAsync(pair, [plus.Feature.Name]);
        // Along an edge no flag says which way it ran: the other way is tried, and is proven the wrong one.
        Assert.Equal(-1500, (await PairAsync("+x", new EntityRef { Type = "edge", At = [0, 20, 30] })).Verified.VolumeDeltaMm3, V);

        // A boss run into a wall of its own section: the 10 mm between them are filled, 500 mm³ by places 2 and 3.
        string wall = await BlockAsync("lpat_wall");
        await RectAsync(wall, [0, 20, 0], 30, 40, -5, 5, 5);
        var boss = await RectAsync(wall, [0, 20, 0], 10, 20, -5, 5, 5);
        var b = await RowAsync(wall, boss, "+x", 5, 5);
        Assert.Equal(500, b.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance 250 mm³ (2 of 4 instance(s); places 4, 5 formed nothing and are left out)", b.Verified.Checks!);
    }

    [Fact]
    public async Task Linear_pattern_grid_whose_rows_run_off_the_edge_runs_the_requested_way()
    {
        // S329: two rows of the cut that runs off the edge. The second row's first cut leaves its end face, which proves +z; that
        // the rows run toward +x is told by what they removed.
        string doc = await BlockAsync("lpat_off_edge_grid");
        var seed = await RectAsync(doc, [0, 20, 0], 30, 40, -5, 5, 5, cut: true);
        var r = await RowAsync(doc, seed, "+x", 5, 5, rows: 2);
        Assert.Equal(-1500, r.Verified.VolumeDeltaMm3, V);
        Assert.DoesNotContain(r.Verified.Checks!, c => c.Contains("the other sense of the direction was tried"));
        Assert.Contains(r.Verified.Checks!, c => c.Contains("places (4, 1), (4, 2), (5, 1), (5, 2) formed nothing"));

        // Two grooves toward -x from the right edge. SOLIDWORKS' own sense puts every copy but the second row's first off the
        // block, and that one's side walls lie where each other copy of its row has its own: it passed for the sense asked,
        // reported ok with 500 mm³ removed of 9500.
        string two = await BlockAsync("lpat_two_grooves");
        var right = await RectAsync(two, [0, 20, 0], 40, 50, -5, 5, 5, cut: true);
        var g = await RowAsync(two, right, "-x", 10, 10, rows: 2);
        Assert.Equal(-9500, g.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance -500 mm³ (19 instance(s))", g.Verified.Checks!);
    }

    [Fact]
    public async Task Dimension_set_of_a_pattern_spacing_to_copies_that_overlap_does_not_call_them_empty()
    {
        // S326: three bosses 20 apart set to 5: places 2 and 3 "formed nothing", and direction 1 "runs off the body".
        string doc = await BlockAsync("lpat_spacing_overlap");
        var seed = await RectAsync(doc, [0, 20, 0], 0, 10, -5, 5, 5);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest { Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 3, SpacingMm = 20 });
        var set = await new FeatureManagementService(S).DimensionSetAsync(doc, [new DimensionValue { Name = r.Dimensions!.Single(x => x.Role == "spacing1").Name, Value = 5 }]);
        Assert.Equal(-500, set.VolumeDeltaMm3!.Value, V);
        Assert.True(set.Warnings is null, string.Join(" | ", set.Warnings ?? []));
    }

    [Fact]
    public async Task Circular_pattern_volume_per_instance_leaves_out_a_copy_that_formed_nothing()
    {
        // S326: a pocket at radius 40 of a 100 x 60 block, four round: the two at z = 40 and -40 are off it. The check read
        // "-166.667 mm³ (3 instance(s))".
        string doc = await BlockAsync("cpat_per_instance");
        await BossAsync(doc, 0, 0, 3);
        var seed = await RectAsync(doc, [30, 20, 0], 35, 45, -5, 5, 5, cut: true);
        var r = await Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = new EntityRef { Type = "face", At = [3, 25, 0] }, Count = 4,
        });
        Assert.Equal(-500, r.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance -500 mm³ (1 of 3 instance(s); 2 formed nothing and are left out)", r.Verified.Checks!);
        // S347: the faces counted are the formed copy's alone.
        Assert.Contains(r.Verified.Checks!, c => c.StartsWith("instance faces at the expected positions: 5/5 (", StringComparison.Ordinal) && c.EndsWith("; places that formed nothing left out)", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Linear_pattern_of_more_than_8_places_counts_no_place_it_did_not_look_at_as_formed()
    {
        // S331: a cut x 30 to 40, 10 x 5, ten at 30 mm in +x and two rows in +z: only the second row's first copy lands on the
        // block. Four places off it were not looked at and counted as formed: "-100 mm³ (5 of 19 instance(s) ...)".
        string doc = await BlockAsync("lpat_unseen_grid");
        var seed = await RectAsync(doc, [0, 20, 0], 30, 40, -15, -5, 5, cut: true);
        var r = await RowAsync(doc, seed, "+x", 10, 30, rows: 2);
        Assert.Equal(-500, r.Verified.VolumeDeltaMm3, V);
        Assert.Contains(r.Verified.Checks!, c => c.StartsWith("volume change per instance -500 mm³ (1 of 19 instance(s); places (2, 1), "));
        // S347: "33/75" for the one copy's five faces, the places off the block counted where they share a plane with it.
        Assert.Contains(r.Verified.Checks!, c => c.StartsWith("instance faces at the expected positions: 5/5 (", StringComparison.Ordinal) && c.EndsWith("; places that formed nothing left out)", StringComparison.Ordinal));

        // A row of ten holes where place 5, one never looked at, falls in a deeper pocket: every place looked at formed.
        string row = await BlockAsync("lpat_unseen_row");
        await RectAsync(row, [0, 20, 25], -6, 1, -6, 6, 10, cut: true);
        var hole = await RectAsync(row, [0, 20, 25], -45, -40, -5, 5, 5, cut: true);
        var h = await RowAsync(row, hole, "+x", 10, 9.5);
        Assert.Equal(-2050, h.Verified.VolumeDeltaMm3, V); // place 5 (-7 to -2) removes 50 mm³ beside the pocket
        // Its spacing set to 10 puts place 5 wholly in the pocket, which dimension_set's check did not look at either.
        var set = await new FeatureManagementService(S).DimensionSetAsync(row, [new DimensionValue { Name = h.Dimensions!.Single(x => x.Role == "spacing1").Name, Value = 10 }]);
        Assert.Contains(set.Warnings ?? [], w => w.Contains("instance(s) (5, 1) formed nothing"));
        await new FeatureManagementService(S).DeleteAsync(row, [h.Feature.Name]);
        var again = await RowAsync(row, hole, "+x", 10, 10);
        Assert.Equal(8 * -250, again.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance -250 mm³ (8 of 9 instance(s); place 5 formed nothing and is left out)", again.Verified.Checks!);
    }

    [Fact]
    public async Task Circular_pattern_of_more_than_8_copies_counts_no_copy_it_did_not_look_at_as_formed()
    {
        // S331: twelve pockets at radius 25, copies 5 and 9 (120° and 240°, neither looked at) in deeper pockets there already.
        string doc = await BlockAsync("cpat_unseen");
        await BossAsync(doc, 0, 0, 3);
        await RectAsync(doc, [40, 20, 0], -17, -8, 17, 26, 10, cut: true);
        await RectAsync(doc, [40, 20, 0], -17, -8, -26, -17, 10, cut: true);
        var seed = await RectAsync(doc, [40, 20, 0], 23, 27, -2, 2, 3, cut: true);
        var r = await Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = new EntityRef { Type = "face", At = [3, 25, 0] }, Count = 12,
        });
        Assert.Equal(9 * -48, r.Verified.VolumeDeltaMm3, V);
        Assert.Contains("volume change per instance -48 mm³ (9 of 11 instance(s); 2 formed nothing and are left out)", r.Verified.Checks!);
    }

    [Fact]
    public async Task Linear_pattern_rejects_bad_input_and_rolls_back_instances_off_the_part()
    {
        string doc = await BlockAsync("lpat_bad");
        var seed = await HoleCutAsync(doc, -40, -20);
        var none = await Assert.ThrowsAsync<SwException>(() => Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = ["NoSuchFeature"], Direction = "+x", Count = 3, SpacingMm = 20,
        }));
        Assert.Equal(ErrorCodes.EntityNotFound, none.Code);
        var one = await Assert.ThrowsAsync<SwException>(() => Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 1, SpacingMm = 20,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, one.Code);
        var diagonal = await Assert.ThrowsAsync<SwException>(() => Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "1,0,1", Count = 3, SpacingMm = 20,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, diagonal.Code);

        int before = await FeatureCountAsync(doc);
        double vol = (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value;
        var away = await Assert.ThrowsAsync<SwException>(() => Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+z", Count = 2, SpacingMm = 200, // lands outside the block
        }));
        AssertFailedAndRolledBack(away);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(vol, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, V);
    }

    // ------------------------------------------------------------------ circular pattern

    [Fact]
    public async Task Circular_pattern_of_a_hole_around_the_disc_face_matches_the_oracle()
    {
        string doc = await DiscAsync("cpat");
        var seed = await HoleCutAsync(doc, 30, 0);
        Assert.Equal(-Math.PI * 9 * 10, seed.Verified.VolumeDeltaMm3, Vq);
        var r = await Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = new EntityRef { Type = "face", At = [40, 5, 0] }, Count = 6,
        });
        Assert.Equal(5 * seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq); // -1 413.72 mm³
        Assert.Equal("CirPattern", r.Feature.Type);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("expected positions: 5/5"));
        // Six holes 60° apart on r 30: x = 30 cos(k·60°).
        await AssertHoleAxesAsync([-30, -15, -15, 15, 15, 30], doc, 0);
    }

    [Fact]
    public async Task Circular_pattern_over_90_degrees_around_a_circular_edge()
    {
        string doc = await DiscAsync("cpat_edge");
        var seed = await HoleCutAsync(doc, 30, 0);
        var r = await Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = new EntityRef { Type = "edge", At = [40, 10, 0] }, Count = 3,
            TotalAngleDeg = 90,
        });
        Assert.Equal(2 * seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("expected positions: 2/2"));
        // Instances at 45° and 90° from the seed (either sense): |x| = 30 cos 45° and 0.
        var xs = (await HoleAxesAsync(doc, 0)).Select(Math.Abs).OrderBy(v => v).ToArray();
        Assert.Equal([0, Math.Round(30 * Math.Cos(Math.PI / 4), 3), 30], xs);
    }

    /// <summary>The polar angles (degrees, about +z) of the Ø4 holes' axes in a plate on the front plane, sorted (a hole's
    /// cylinder may come in two faces).</summary>
    private async Task<double[]> HoleAnglesAboutZAsync(string doc)
    {
        var faces = await Ins.FaceListAsync(doc, new EntityFilter { Surface = "cylinder", RadiusMm = 2 }, 200, 0);
        return faces.Faces.Select(f => Math.Round(Math.Atan2(f.AxisOriginMm![1], f.AxisOriginMm[0]) * 180 / Math.PI, 3) + 0.0)
            .Distinct().OrderBy(v => v).ToArray();
    }

    [Fact]
    public async Task Circular_pattern_names_its_sense_about_the_axis_as_read_and_turns_the_other_way_with_reverse()
    {
        // A 100 x 100 x 10 plate on the front plane (z 0 to 10), a Ø10 hole at the origin, a Ø4 hole at 30° on r 30
        // (10° apart on r 30 is 5.2 mm between centres: the holes stay apart).
        string doc = await NewPartAsync("cpat_sense");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 100 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0, 0], DiameterMm = 10 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        double c30 = 30 * Math.Cos(Math.PI / 6);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [c30, 15, 0], DiameterMm = 4 }]);
        var seed = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        var axis = new EntityRef { Type = "face", At = [5, 0, 5] };
        var hole = (await Ins.FaceListAsync(doc, new EntityFilter { Surface = "cylinder", RadiusMm = 5 }, 10, 0)).Faces.Single();
        Assert.Equal([0, 0, -1], hole.Axis!.Select(v => Math.Round(v, 6) + 0.0).ToArray()); // the case: the axis reads -z

        // SOLIDWORKS' own sense: 20° and 10°, counter-clockwise about the axis as read, clockwise about +z.
        var r = await Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = axis, Count = 3, TotalAngleDeg = 10, EqualSpacing = false,
        });
        double[] plain = await HoleAnglesAboutZAsync(doc);
        Assert.Equal([10, 20, 30], plain);
        Assert.Equal(2 * seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq); // 2 x -125.66 mm³
        string check = Assert.Single(r.Verified.Checks!, c => c.Contains("expected positions"));
        Assert.Contains("about [0, 0, -1] (the axis as read), counter-clockwise: the instances at +10°, +20° from the seed", check);
        Assert.Contains("the axis as read points the other way from +z: about +z, clockwise, at -10°, -20°", check);

        // reverse: the other sense, the instances at 40° and 50°.
        var rev = await Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = axis, Count = 3, TotalAngleDeg = 10, EqualSpacing = false, Reverse = true,
        });
        double[] both = await HoleAnglesAboutZAsync(doc);
        Assert.Equal([10, 20, 30, 40, 50], both);
        Assert.Equal(2 * seed.Verified.VolumeDeltaMm3, rev.Verified.VolumeDeltaMm3, Vq);
        check = Assert.Single(rev.Verified.Checks!, c => c.Contains("expected positions"));
        Assert.Contains("about [0, 0, -1] (the axis as read), clockwise: the instances at -10°, -20° from the seed", check);
        Assert.Contains("about +z, counter-clockwise, at +10°, +20°", check);
        Assert.DoesNotContain(rev.Verified.Checks!, c => c.Contains("flipped"));
    }

    /// <summary>S223: a rib at 12 o'clock (a thin wall, its faces planes through the axis, so an infinite plane fits both
    /// senses) patterned 60° apart, with and without reverse: the check names the side of the first copy in model terms,
    /// and the two lines differ.</summary>
    [Fact]
    public async Task Circular_pattern_of_a_rib_names_the_side_of_its_first_copy()
    {
        async Task<string> RibPatternAsync(bool reverse)
        {
            string doc = await NewPartAsync("cpat_rib");
            await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 20 }]);
            await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
            // The rib: 2 thick (x), z from -35 to -15 (sketch y is -z on the top plane), 10 high, merged with the cylinder.
            await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 25], WidthMm = 2, HeightMm = 20 }]);
            var seed = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
            Assert.Equal(-35, seed.Model.Box!.Min[2], 3);

            var r = await Pf.CircularPatternAsync(new CircularPatternRequest
            {
                Doc = doc, Features = [seed.Feature.Name], Axis = new EntityRef { Type = "face", At = [20, 5, 0] }, Count = 3,
                TotalAngleDeg = 60, EqualSpacing = false, Reverse = reverse,
            });
            string check = Assert.Single(r.Verified.Checks!, c => c.Contains("expected positions"));

            // The oracle, from the model: the copies at 60° and 120° from -z are on the -x side or the +x side.
            var box = r.Model.Box!;
            bool minusX = box.Min[0] < -30 && box.Max[0] < 30, plusX = box.Max[0] > 30 && box.Min[0] > -30;
            Assert.True(minusX ^ plusX, $"box {string.Join(",", box.Min)} to {string.Join(",", box.Max)}");
            string side = minusX ? "first copy toward [-0.866, 0, -0.5] from the axis" : "first copy toward [0.866, 0, -0.5] from the axis";
            Assert.True(check.Contains(side), $"reverse {reverse}: wanted '{side}' in: {check}");
            // The sense is told too: a rib's infinite planes fit both senses.
            Assert.True(check.Contains("the instances at"), $"reverse {reverse}: no sense in: {check}");
            return check;
        }

        string plain = await RibPatternAsync(false);
        string reversed = await RibPatternAsync(true);
        Assert.NotEqual(plain, reversed);
    }

    [Fact]
    public async Task Circular_pattern_rejects_a_planar_axis_one_instance_and_overlapping_angles()
    {
        string doc = await DiscAsync("cpat_bad");
        var seed = await HoleCutAsync(doc, 30, 0);
        int before = await FeatureCountAsync(doc);
        var planar = await Assert.ThrowsAsync<SwException>(() => Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = new EntityRef { Type = "face", At = [0, 10, 0] }, Count = 4,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, planar.Code);
        var one = await Assert.ThrowsAsync<SwException>(() => Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = new EntityRef { Type = "face", At = [40, 5, 0] }, Count = 1,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, one.Code);
        var wrap = await Assert.ThrowsAsync<SwException>(() => Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Axis = new EntityRef { Type = "face", At = [40, 5, 0] }, Count = 10,
            TotalAngleDeg = 60, EqualSpacing = false,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, wrap.Code);
        Assert.Equal(before, await FeatureCountAsync(doc));
    }

    // ------------------------------------------------------------------ mirror

    [Fact]
    public async Task Mirror_of_a_hole_about_the_right_plane_is_symmetric()
    {
        string doc = await BlockAsync("mirror_hole");
        var seed = await HoleCutAsync(doc, -30, -10);
        Assert.True(Math.Abs((await Ins.ModelInfoAsync(doc)).CenterOfMassMm![0]) > 1e-3); // off-centre before the mirror
        var r = await Pf.MirrorAsync(new MirrorRequest { Doc = doc, Features = [seed.Feature.Name], Plane = new EntityRef { Name = "right" } });
        Assert.Equal(seed.Verified.VolumeDeltaMm3, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Equal("MirrorPattern", r.Feature.Type);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("reflected"));
        await AssertHoleAxesAsync([-30, 30], doc, 0);
        Assert.Equal(0, (await Ins.ModelInfoAsync(doc)).CenterOfMassMm![0], 1e-4);
    }

    [Fact]
    public async Task Mirror_of_a_boss_about_a_planar_face_extends_the_part()
    {
        string doc = await BlockAsync("mirror_face");
        // A 20 x 10 x 20 boss flush with the +x side face (x = 50).
        await Sk.StartAsync(doc, new EntityRef { At = [40, 20, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[30, 20, -10], [50, 20, 10]] }]);
        var boss = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        Assert.Equal(4000, boss.Verified.VolumeDeltaMm3, V);
        var r = await Pf.MirrorAsync(new MirrorRequest
        {
            Doc = doc, Features = [boss.Feature.Name], Plane = new EntityRef { Type = "face", At = [50, 10, 0] },
        });
        Assert.Equal(4000, r.Verified.VolumeDeltaMm3, V);
        AssertBox(r.Model.Box, [-50, 0, -30], [70, 30, 30]);
        Assert.Equal(1, r.Model.Bodies);
    }

    [Fact]
    public async Task Mirror_of_a_boss_with_a_face_merged_into_the_body_does_not_warn()
    {
        string doc = await BlockAsync("mirror_merged");
        // A rib along the −x edge of the top face, and a 20 x 10 x 20 boss against it: the boss's top merges with the
        // rib's into one face of the boss (600 + 400 mm²) and its −x face lies inside the rib, while its mirrored copy
        // stands free on the +x side.
        await Sk.StartAsync(doc, new EntityRef { At = [-45, 20, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-50, 20, -30], [-40, 20, 30]] }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { At = [-30, 20, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-40, 20, -10], [-20, 20, 10]] }]);
        var boss = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        Assert.Equal(4000, boss.Verified.VolumeDeltaMm3, V);

        var r = await Pf.MirrorAsync(new MirrorRequest { Doc = doc, Features = [boss.Feature.Name], Plane = new EntityRef { Name = "right" } });
        Assert.Equal(4000, r.Verified.VolumeDeltaMm3, V);
        Assert.Equal(1, r.Model.Bodies);
        Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("not found where expected"));
        // Seed faces 1600 mm², the copy's 1200: every seed face found reflected, so a check, not a warning.
        Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("overlap, merge or are clipped"));
        Assert.Contains(r.Verified.Checks!, c => c.Contains("x the seed's area") && (c.Contains("0.75") || c.Contains("0,75"))); // the test host keeps the machine's culture
        // S84 (a): the line says the faces merge differently, not that the copy "meets the body differently" like a clash.
        Assert.Contains(r.Verified.Checks!, c => c.Contains("faces merge differently from the seed's; the instance faces match"));
        Assert.DoesNotContain(r.Verified.Checks!, c => c.Contains("meets the body differently"));
    }

    [Fact]
    public async Task Mirror_of_two_unmerged_extrudes_as_bodies_adds_their_reflections()
    {
        string doc = await BlockAsync("mirror_bodies");
        // Two bodies of their own on the +x side, clear of the block (x ≤ 50): a 20 x 10 x 20 box and a cylinder r 5, 10 high.
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[60, 0, -10], [80, 0, 10]] }]);
        var box = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [70, 0, 25], RadiusMm = 5 }]);
        var pin = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        Assert.Equal(3, pin.Model.Bodies);
        double seeds = 4000 + Math.PI * 25 * 10;

        // As features, SOLIDWORKS makes nothing: the copies touch no body.
        var asFeatures = await Assert.ThrowsAsync<SwException>(() => Pf.MirrorAsync(new MirrorRequest
        {
            Doc = doc, Features = [box.Feature.Name, pin.Feature.Name], Plane = new EntityRef { Name = "right" },
        }));
        Assert.Contains("'bodies'", asFeatures.Hint);
        var bodies = (await new MeasureService(S).BodyListAsync(doc)).Bodies.Where(b => b.Box!.Min[0] > 55).Select(b => b.Id).ToArray();
        Assert.Equal(2, bodies.Length);

        var r = await Pf.MirrorAsync(new MirrorRequest { Doc = doc, Bodies = bodies, Plane = new EntityRef { Name = "right" } });
        Assert.Equal(seeds, r.Verified.VolumeDeltaMm3, Vq);
        Assert.Equal(5, r.Model.Bodies);
        AssertBox(r.Model.Box, [-80, 0, -30], [80, 20, 30]);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("2 bodies copied as bodies of their own"));
    }

    [Fact]
    public async Task Mirror_of_a_body_on_the_plane_with_merge_joins_it_to_its_copy()
    {
        string doc = await NewPartAsync("mirror_body_merge");
        // A 20 x 10 x 20 box with a face on the right plane (x 0..20), and a cylinder r 5 off it at x 40.
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[0, 0, -10], [20, 0, 10]] }]);
        var box = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [40, 0, 0], RadiusMm = 5 }]);
        var pin = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        int features = await FeatureCountAsync(doc);

        // With merge, SOLIDWORKS makes nothing when a copy (the cylinder's) touches no body: refused with the way out.
        var apart = await Assert.ThrowsAsync<SwException>(() => Pf.MirrorAsync(new MirrorRequest
        {
            Doc = doc, Bodies = [box.Feature.Name, pin.Feature.Name], Merge = true, Plane = new EntityRef { Name = "right" },
        }));
        AssertFailedAndRolledBack(apart);
        Assert.Contains("merge:false", apart.Hint);
        Assert.Equal(features, await FeatureCountAsync(doc));

        // The box alone joins its copy: one body x -20..20, the cylinder untouched.
        var r = await Pf.MirrorAsync(new MirrorRequest
        {
            Doc = doc, Bodies = [box.Feature.Name], Merge = true, Plane = new EntityRef { Name = "right" },
        });
        Assert.Equal("MirrorSolid", r.Feature.Type);
        Assert.Equal(4000, r.Verified.VolumeDeltaMm3, V);
        Assert.Equal(2, r.Model.Bodies);
        AssertBox(r.Model.Box, [-20, 0, -10], [45, 10, 10]);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("merged copies' faces at their reflections") && c.Contains("5/6"));
        Assert.Contains(r.Verified.Checks!, c => c.Contains("1 body mirrored and merged"));

        var bad = await Assert.ThrowsAsync<SwException>(() => Pf.MirrorAsync(new MirrorRequest
        {
            Doc = doc, Features = [box.Feature.Name], Merge = true, Plane = new EntityRef { Name = "right" },
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, bad.Code);
    }

    /// <summary>A rectangle x0..x1, z0..z1 on the horizontal face at (x, y, z), extruded as a boss or a cut.</summary>
    private async Task<FeatureResult> RectAsync(string doc, double[] at, double x0, double x1, double z0, double z1, double depth, bool cut = false)
    {
        await Sk.StartAsync(doc, new EntityRef { At = at }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[x0, at[1], z0], [x1, at[1], z1]] }]);
        return await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = depth, Cut = cut });
    }

    [Fact]
    public async Task Copies_that_coincide_with_geometry_already_there_are_not_called_overlapping()
    {
        // S217: a lane of a slot, a lip on one side of it, a nose on the end face flush with the top and a trim across the
        // lip, patterned to both sides, then both patterns mirrored about the lane: the slots and noses fall on those there.
        string doc = await NewPartAsync("copies_coincide");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 200 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        var slot = await RectAsync(doc, [0, 20, 0], -30, 30, -6, 6, 8, cut: true);
        var lip = await RectAsync(doc, [0, 20, 8], -30, 30, 6, 10, 6);
        await Sk.StartAsync(doc, new EntityRef { At = [50, 5, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[50, 12, -10], [50, 20, 10]] }]);
        var nose = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 8 });
        var trim = await RectAsync(doc, [0, 26, 8], 20, 35, 5, 11, 6, cut: true);
        var lane = new[] { slot, lip, nose, trim };
        double perLane = lane.Sum(r => r.Verified.VolumeDeltaMm3);
        Assert.Equal(-3280, perLane, V);

        var made = new List<string>();
        foreach (string dir in new[] { "+z", "-z" })
        {
            var r = await Pf.LinearPatternAsync(new LinearPatternRequest
            {
                Doc = doc, Features = [.. lane.Select(f => f.Feature.Name)], Direction = dir, Count = 3, SpacingMm = 30,
            });
            Assert.Equal(2 * perLane, r.Verified.VolumeDeltaMm3, V);
            Assert.True(r.Warnings is null, string.Join(" | ", r.Warnings ?? []));
            Assert.Contains(r.Verified.Checks!, c => c.Contains("x 2 seed copies") && c.Contains("coincide with geometry already there"));
            made.Add(r.Feature.Name);
        }

        var m = await Pf.MirrorAsync(new MirrorRequest { Doc = doc, Features = made, Plane = new EntityRef { Name = "front" } });
        Assert.Equal(5 * (1440 - 240), m.Verified.VolumeDeltaMm3, V); // a lip, trimmed, on the other side of each of the five slots
        Assert.True(m.Warnings is null, string.Join(" | ", m.Warnings ?? []));
        Assert.Contains(m.Verified.Checks!, c => c.Contains("x 1 seed copies") && c.Contains("coincide with geometry already there"));
        Assert.Contains(m.Verified.Checks!, c => c.Contains("instance faces at the expected positions: 54/54"));
    }

    [Fact]
    public async Task Copies_clipped_run_into_a_wall_overlapping_or_over_a_hole_still_warn()
    {
        // S217's other side: only a copy found whole is said to coincide.
        async Task Warns(string name, Func<string, Task<FeatureResult>> seed, int count, double spacing, double volume, Func<string, Task>? there = null)
        {
            string doc = await BlockAsync(name);
            if (there is not null) await there(doc);
            var s = await seed(doc);
            var r = await Pf.LinearPatternAsync(new LinearPatternRequest
            {
                Doc = doc, Features = [s.Feature.Name], Direction = "+x", Count = count, SpacingMm = spacing,
            });
            Assert.Equal(volume, r.Verified.VolumeDeltaMm3, V);
            Assert.True((r.Warnings ?? []).Any(w => w.Contains("overlap, merge or are clipped")), $"{name}: no warning; {string.Join(" | ", r.Verified.Checks ?? [])}");
            Assert.DoesNotContain(r.Verified.Checks ?? [], c => c.Contains("coincide"));
        }

        Task<FeatureResult> Boss(string doc) => RectAsync(doc, [0, 20, 0], -10, 0, -5, 5, 5);
        await Warns("coincide_clip", d => RectAsync(d, [0, 20, 0], 10, 20, -5, 5, 5, cut: true), 2, 35, -250);          // half off the edge
        await Warns("coincide_wall", Boss, 2, 35, 250, d => RectAsync(d, [0, 20, 0], 30, 40, -30, 30, 15));             // half in a wall
        await Warns("coincide_overlap", Boss, 3, 6, 600);                                                               // in each other
        await Warns("coincide_hole", d => RectAsync(d, [0, 20, 0], -20, 0, -10, 10, 5, cut: true), 2, 30, -(2000 - 20), // over a small hole
            d => RectAsync(d, [0, 20, 0], 13, 15, 3, 5, 20, cut: true));
    }

    [Fact]
    public async Task A_copy_on_a_boss_already_there_is_told_from_one_that_is_missing()
    {
        // S217: 10 x 10 x 5 bosses 20 apart, one of that size already at place 4: place 4 formed nothing, as it was there.
        string doc = await BlockAsync("coincide_there");
        await RectAsync(doc, [0, 20, 0], 20, 30, -5, 5, 5);
        var seed = await RectAsync(doc, [0, 20, 0], -40, -30, -5, 5, 5);
        var r = await Pf.LinearPatternAsync(new LinearPatternRequest
        {
            Doc = doc, Features = [seed.Feature.Name], Direction = "+x", Count = 4, SpacingMm = 20,
        });
        Assert.Equal(1000, r.Verified.VolumeDeltaMm3, V);
        Assert.True(r.Warnings is null, string.Join(" | ", r.Warnings ?? []));
        Assert.Contains(r.Verified.Checks!, c => c.Contains("coincide with geometry already there"));

        // Round the disc: a hole every 90 degrees, one drilled at 180 before; a fifth, bigger one there is no copy of the seed.
        string disc = await DiscAsync("coincide_round");
        await HoleCutAsync(disc, -30, 0);
        var hole = await HoleCutAsync(disc, 30, 0);
        Task<FeatureResult> Round() => Pf.CircularPatternAsync(new CircularPatternRequest
        {
            Doc = disc, Features = [hole.Feature.Name], Axis = new EntityRef { Type = "face", At = [0, 5, 40] }, Count = 4,
        });
        var round = await Round();
        Assert.Equal(2 * hole.Verified.VolumeDeltaMm3, round.Verified.VolumeDeltaMm3, Vq);
        Assert.True(round.Warnings is null, string.Join(" | ", round.Warnings ?? []));
        Assert.Contains(round.Verified.Checks!, c => c.Contains("coincide with geometry already there"));
        await new FeatureManagementService(S).DeleteAsync(disc, [round.Feature.Name]);
        await HoleCutAsync(disc, 0, 30, 8);
        // S347: the area line is over the copies that formed, so what tells the one swallowed by the bigger hole is this warning.
        var clipped = await Round();
        Assert.Contains(clipped.Warnings ?? [], w => w.StartsWith("2 formed nothing (", StringComparison.Ordinal));
        Assert.DoesNotContain(clipped.Verified.Checks!, c => c.Contains("coincide with geometry already there"));
    }
    [Fact]
    public async Task Boss_that_joins_bodies_names_them()
    {
        // S225: a floor, a flange lying on it as a body of its own, and a pin far off. A tube round the flange joins two.
        string doc = await NewPartAsync("boss_joins_bodies");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var floor = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { At = [-30, 10, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 10, 0], RadiusMm = 20 }]);
        var flange = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Merge = false });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [100, 0, 0], RadiusMm = 5 }]);
        var pin = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        Assert.Equal(3, pin.Model.Bodies);

        await Sk.StartAsync(doc, new EntityRef { At = [35, 10, 0] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 10, 0], RadiusMm = 24 },
            new SketchEntity { Kind = "circle", Center = [0, 10, 0], RadiusMm = 20 }]);
        var tube = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });

        Assert.Equal(-1, tube.Verified.BodyCountDelta);
        string joined = Assert.Single(tube.Warnings ?? [], w => w.Contains("joined"));
        Assert.Contains($"'{floor.Feature.Name}', '{flange.Feature.Name}'", joined);
        Assert.Contains($"now '{tube.Feature.Name}'", joined);
        Assert.DoesNotContain($"'{pin.Feature.Name}'", joined);

        // A boss merging into the one body it stands on says nothing.
        await Sk.StartAsync(doc, new EntityRef { At = [40, 10, 20] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [40, 10, 20], RadiusMm = 4 }]);
        var plain = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 });
        Assert.Equal(0, plain.Verified.BodyCountDelta);
        Assert.Null(plain.Warnings);
    }

    [Fact]
    public async Task Mirror_into_the_body_or_about_a_curved_face_is_rejected()
    {
        string doc = await BlockAsync("mirror_bad");
        var boss = await BossAsync(doc, -30, 0);
        var curved = await Assert.ThrowsAsync<SwException>(() => Pf.MirrorAsync(new MirrorRequest
        {
            Doc = doc, Features = [boss.Feature.Name], Plane = new EntityRef { Type = "face", At = [-25, 25, 0] },
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, curved.Code);
        var empty = await Assert.ThrowsAsync<SwException>(() => Pf.MirrorAsync(new MirrorRequest
        {
            Doc = doc, Features = [], Plane = new EntityRef { Name = "right" },
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, empty.Code);

        int before = await FeatureCountAsync(doc);
        double vol = (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value;
        // Mirrored about the top face, the boss lands inside the block: no new material.
        var inside = await Assert.ThrowsAsync<SwException>(() => Pf.MirrorAsync(new MirrorRequest
        {
            Doc = doc, Features = [boss.Feature.Name], Plane = new EntityRef { Type = "face", At = [0, 20, 20] },
        }));
        AssertFailedAndRolledBack(inside);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(vol, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, V);
    }

    [Fact]
    public async Task A_boss_that_meets_its_body_along_an_edge_only_fails_and_the_hint_names_that()
    {
        // S163 (S64 (q)): a mid-plane boss that joins a body by a face and meets another part of the same body along an
        // edge only (a line, no face shared) is non-manifold: SOLIDWORKS returns nothing, and the hint named only the
        // profile and the depth.
        string doc = await NewPartAsync("extrude_edge_contact");
        // A U-shaped body, 10 high: 50 x 20 with a 10 x 10 notch (volume 9 000 mm3), x 0..50, z 0..20, notch x 20..30, z 0..10.
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Closed = true, Points = [[0, 0], [20, 0], [20, -10], [30, -10], [30, 0], [50, 0], [50, -20], [0, -20]] }]);
        var body = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        Assert.Equal(9000, body.Verified.VolumeDeltaMm3, V);

        // A plate 20 x 20 on the front plane, 20 thick about it (z -10..10): its bottom face rests on the right arm (x 30..40)
        // and its edge at x 20, y 10 meets the left arm's top edge along z 0..10.
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Closed = true, Points = [[20, 10], [40, 10], [40, 30], [20, 30]] }]);
        var ex = await Assert.ThrowsAsync<SwException>(() => Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = 20 }));
        Assert.Equal(ErrorCodes.FeatureFailed, ex.Code);
        Assert.True(ex.Hint is not null && ex.Hint.Contains("along an edge", StringComparison.Ordinal),
            $"the hint names no edge-only contact: {ex.ToAgentText()}");
        Assert.Equal(9000, (await Ins.ModelInfoAsync(doc)).VolumeMm3!.Value, V);
    }
}
