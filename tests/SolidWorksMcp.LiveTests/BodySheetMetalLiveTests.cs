using System.Text.Json;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// Bodies (move/copy, delete/keep, combine, split), surfaces (extrude, revolve, planar, offset, knit, thicken) and sheet
/// metal (base flange, edge flange, flatten, flat DXF/DWG) against a live SOLIDWORKS, with analytic oracles (DESIGN §6.3).
/// Every tool has positive tests and negative ones (typed errors, nothing left behind). Tests of best-guess recipes say so
/// in a comment: they are the ones to look at first when they fail.
/// </summary>
public class BodySheetMetalLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double V = 1e-3;  // mm³: planar oracles
    private const double Vq = 2e-2; // mm³ / mm²: oracles with cylinders
    private const double CubeMm3 = 40 * 40 * 40;  // 64 000
    private const double SmallMm3 = 20 * 20 * 20; //  8 000
    private const double OverlapMm3 = 10 * 20 * 20; // the small cube at x = 20 is half inside the big one: 4 000

    private readonly string _dir = Path.Combine(Path.GetTempPath(), $"swmcp_sheet_{Guid.NewGuid():N}");

    private BodyService Bs => new(S);
    private SurfaceService Ss => new(S);
    private SheetMetalService Sm => new(S);
    private SketchService Sk => new(S);
    private FeatureService Fs => new(S);
    private InspectService Ins => new(S);
    private SketchEditService Ed => new(S);
    private FeatureManagementService Fm => new(S);

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        Directory.CreateDirectory(_dir);
    }

    public override async ValueTask DisposeAsync()
    {
        try { await base.DisposeAsync(); } // closes the test documents (and with them the saved part files)
        finally
        {
            try { if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true); } catch (IOException) { /* best effort */ }
        }
    }

    // ------------------------------------------------------------------ fixtures

    private static EntityRef At(double x, double y, double z) => new() { At = [x, y, z] };

    private static EntityRef Query(object where, int expect) => new() { Where = JsonSerializer.SerializeToElement(where), Expect = expect };

    /// <summary>A 40 mm cube (x, z in [-20, 20], y in [0, 40]); with <paramref name="smallX"/> also a separate 20 mm cube centred at (smallX, 10, 0).</summary>
    private async Task<string> CubesAsync(string name, double? smallX = null)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 40, HeightMm = 40 }]);
        var big = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 40 });
        Assert.Equal(CubeMm3, big.Verified.VolumeDeltaMm3, V);
        if (smallX is double x)
        {
            await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [x, 0, 0], WidthMm = 20, HeightMm = 20 }]);
            var small = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20, Merge = false });
            Assert.Equal(SmallMm3, small.Verified.VolumeDeltaMm3, V);
            Assert.Equal(2, small.Model.Bodies);
        }
        return doc;
    }

    /// <summary>A 100 (x) × 20 (y) × 60 (z) block on the top plane, centred on the origin in x and z.</summary>
    private async Task<string> BlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(120000, r.Verified.VolumeDeltaMm3, V);
        return doc;
    }

    /// <summary>A 50 (x) × 30 (z) rectangle centred on the origin, sketched on the top plane and left open.</summary>
    private async Task RectangleSketchAsync(string doc, double widthMm = 50, double heightMm = 30)
    {
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = widthMm, HeightMm = heightMm }]);
    }

    /// <summary>An open 50 x 30 x 20 tube surface (four walls, y in [0, 20]): area 2·(50 + 30)·20 = 3200 mm².</summary>
    private async Task<BodyResult> TubeAsync(string doc)
    {
        await RectangleSketchAsync(doc);
        var r = await Ss.ExtrudeAsync(new SurfaceExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(3200, NewArea(r), Vq);
        return r;
    }

    /// <summary>A 50 x 30 x 2 sheet-metal plate (y in [-2, 0], thickened against the top plane's normal).</summary>
    private async Task<string> SheetAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await RectangleSketchAsync(doc);
        await Sk.FinishAsync(doc);
        var r = await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
        Assert.Equal(3000, r.Verified.VolumeDeltaMm3, V);
        return doc;
    }

    private static double NewArea(BodyResult r) => r.NewFaces!.Sum(f => f.AreaMm2);

    private static void AssertBox(BoxMm? box, double[] min, double[] max, double tol = 0.01)
    {
        Assert.NotNull(box);
        for (int i = 0; i < 3; i++)
        {
            Assert.Equal(min[i], box.Min[i], tol);
            Assert.Equal(max[i], box.Max[i], tol);
        }
    }

    private static void AssertFailed(SwException ex) =>
        Assert.True(ex.Code is ErrorCodes.FeatureFailed or ErrorCodes.RebuildError or ErrorCodes.VerifyFailed,
            $"expected a feature failure, got {ex.ToAgentText()}");

    private async Task<int> FeatureCountAsync(string doc) => (await Ins.FeatureListAsync(doc, false, 500, 0)).Total;

    private async Task<double> VolumeAsync(string doc) => (await Ins.ModelInfoAsync(doc)).VolumeMm3 ?? 0;

    private async Task<string> SavedSheetAsync(string name)
    {
        string doc = await SheetAsync(name);
        var saved = await new DocumentService(S).SaveAsync(doc, "as", Path.Combine(_dir, $"{name}.sldprt"), overwrite: false);
        Assert.True(File.Exists(saved.SavedTo));
        return doc;
    }

    // ================================================================== body_move

    [Fact]
    public async Task Move_by_10_in_x_shifts_the_box_by_10()
    {
        // VERIFIED recipe (translation).
        string doc = await CubesAsync("move");
        var r = await Bs.MoveAsync(new BodyMoveRequest { Doc = doc, Bodies = [At(-20, 20, 0)], TranslateMm = [10, 0, 0] });
        AssertBox(r.Model.Box, [-10, 0, -20], [30, 40, 20]);
        Assert.Equal(CubeMm3, r.Model.VolumeMm3, V);
        Assert.Equal(1, r.Model.Bodies);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("box shifted by [10, 0, 0]"));
        Assert.Equal("body", Assert.Single(r.Resolved!).Type);
        Assert.Single(r.Bodies!);
    }

    [Fact]
    public async Task Move_with_two_copies_makes_bodies_at_one_and_two_steps()
    {
        string doc = await CubesAsync("move_copies");
        var r = await Bs.MoveAsync(new BodyMoveRequest { Doc = doc, Bodies = [At(-20, 20, 0)], TranslateMm = [50, 0, 0], Copies = 2 });
        Assert.Equal(3, r.Model.Bodies);
        Assert.Equal(3 * CubeMm3, r.Model.VolumeMm3, V);
        AssertBox(r.Model.Box, [-20, 0, -20], [120, 40, 20]); // copies at +50 and +100
        Assert.Equal(2, r.Verified.BodyCountDelta);
    }

    [Fact]
    public async Task Move_rotates_90_degrees_about_y_through_the_origin()
    {
        // Best guess: the angle order and sense of InsertMoveCopyBody2's rotation (a wrong reading is redone).
        string doc = await NewPartAsync("move_rotate");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [20, 0, 0], WidthMm = 20, HeightMm = 10 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 }); // x in [10, 30], y in [0, 10], z in [-5, 5]
        var r = await Bs.MoveAsync(new BodyMoveRequest
        {
            Doc = doc, Bodies = [At(30, 5, 0)], Rotate = new BodyRotation { Axis = [0, 1, 0], AngleDeg = 90 },
        });
        // Right-hand rule about +y: (x, y, z) -> (z, y, -x).
        AssertBox(r.Model.Box, [-5, 0, -30], [5, 10, -10]);
        Assert.Equal(2000, r.Model.VolumeMm3, V);
    }

    [Fact]
    public async Task Move_rejects_a_zero_motion_bad_copies_and_a_missing_body()
    {
        string doc = await CubesAsync("move_bad");
        int before = await FeatureCountAsync(doc);
        var zero = await Assert.ThrowsAsync<SwException>(() => Bs.MoveAsync(new BodyMoveRequest { Doc = doc, Bodies = [At(-20, 20, 0)], TranslateMm = [0, 0, 0] }));
        Assert.Equal(ErrorCodes.InvalidArgument, zero.Code);
        var copies = await Assert.ThrowsAsync<SwException>(() =>
            Bs.MoveAsync(new BodyMoveRequest { Doc = doc, Bodies = [At(-20, 20, 0)], TranslateMm = [10, 0, 0], Copies = -1 }));
        Assert.Equal(ErrorCodes.InvalidArgument, copies.Code);
        var missing = await Assert.ThrowsAsync<SwException>(() =>
            Bs.MoveAsync(new BodyMoveRequest { Doc = doc, Bodies = [At(500, 500, 500)], TranslateMm = [10, 0, 0] }));
        Assert.Equal(ErrorCodes.EntityNotFound, missing.Code);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(CubeMm3, await VolumeAsync(doc), V);
    }

    [Fact]
    public async Task Body_move_and_body_delete_name_their_features_readably()
    {
        // SOLIDWORKS names these features "-1", "-2".
        string doc = await CubesAsync("body_names");
        var move = new BodyMoveRequest { Doc = doc, Bodies = [At(-20, 20, 0)], TranslateMm = [50, 0, 0], Copies = 1 };
        var first = await Bs.MoveAsync(move);
        var second = await Bs.MoveAsync(move with { TranslateMm = [0, 60, 0] });
        var deleted = await Bs.DeleteAsync(doc, [At(70, 20, 0)], "delete", false);
        Assert.Equal(["Body-Move/Copy1", "Body-Move/Copy2", "Body-Delete1"], new[] { first.Feature.Name, second.Feature.Name, deleted.Feature.Name });
        // The bodies are read after the rename, and the name selects the feature.
        var listed = (await new MeasureService(S).BodyListAsync(doc)).Bodies;
        Assert.All(second.Bodies!, b => Assert.Contains(listed, l => l.Name == b.Name && l.Id == b.Id));
        var info = await new FeatureManagementService(S).DeleteAsync(doc, ["Body-Delete1"]);
        Assert.Contains(info.Removed, x => x.Name == "Body-Delete1");
    }

    // ================================================================== body_delete

    [Fact]
    public async Task Delete_removes_the_listed_body_and_reports_its_name()
    {
        // VERIFIED recipe (delete).
        string doc = await CubesAsync("delete", smallX: 60); // disjoint: the small cube spans x 50..70
        var r = await Bs.DeleteAsync(doc, [At(70, 10, 0)], "delete", false);
        Assert.Equal(1, r.Model.Bodies);
        Assert.Equal(CubeMm3, r.Model.VolumeMm3, V);
        Assert.Equal(-1, r.Verified.BodyCountDelta);
        Assert.Equal("Boss-Extrude2", Assert.Single(r.RemovedBodies!));
        AssertBox(r.Model.Box, [-20, 0, -20], [20, 40, 20]);
    }

    [Fact]
    public async Task Keep_only_keeps_the_listed_body()
    {
        string doc = await CubesAsync("keep", smallX: 60);
        var r = await Bs.DeleteAsync(doc, [At(70, 10, 0)], "keep_only", false);
        Assert.Equal(1, r.Model.Bodies);
        Assert.Equal(SmallMm3, r.Model.VolumeMm3, V);
        Assert.Equal("Boss-Extrude1", Assert.Single(r.RemovedBodies!));
    }

    [Fact]
    public async Task Delete_rejects_keeping_everything_and_an_unknown_mode()
    {
        string doc = await CubesAsync("delete_bad", smallX: 60);
        int before = await FeatureCountAsync(doc);
        var all = await Assert.ThrowsAsync<SwException>(() => Bs.DeleteAsync(doc, [At(-20, 20, 0), At(70, 10, 0)], "keep_only", false));
        Assert.Equal(ErrorCodes.InvalidArgument, all.Code);
        var mode = await Assert.ThrowsAsync<SwException>(() => Bs.DeleteAsync(doc, [At(70, 10, 0)], "erase", false));
        Assert.Equal(ErrorCodes.InvalidArgument, mode.Code);
        var none = await Assert.ThrowsAsync<SwException>(() => Bs.DeleteAsync(doc, [], "delete", false));
        Assert.Equal(ErrorCodes.InvalidArgument, none.Code);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(CubeMm3 + SmallMm3, await VolumeAsync(doc), V);
    }

    // ================================================================== body_combine

    [Fact]
    public async Task Combine_subtract_removes_the_overlap()
    {
        // VERIFIED recipe (main mark 1, tools mark 2).
        string doc = await CubesAsync("subtract", smallX: 20);
        var r = await Bs.CombineAsync(doc, At(-20, 20, 0), [At(30, 10, 0)], "subtract", false);
        Assert.Equal(CubeMm3 - OverlapMm3, r.Model.VolumeMm3, V); // 60 000
        Assert.Equal(1, r.Model.Bodies);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("removed 4000 mm³"));
        Assert.Equal("main on mark 1, tools on mark 2", r.Method);
        Assert.Equal("Boss-Extrude2", Assert.Single(r.RemovedBodies!));
    }

    [Fact]
    public async Task Combine_add_unites_overlapping_bodies()
    {
        // UNRESOLVED recipe: the variants are tried in order; 'method' tells which one worked.
        string doc = await CubesAsync("add", smallX: 20);
        var r = await Bs.CombineAsync(doc, At(-20, 20, 0), [At(30, 10, 0)], "add", false);
        Assert.Equal(CubeMm3 + SmallMm3 - OverlapMm3, r.Model.VolumeMm3, V); // 68 000
        Assert.Equal(1, r.Model.Bodies);
        Assert.NotNull(r.Method);
        AssertBox(r.Model.Box, [-20, 0, -20], [30, 40, 20]);
    }

    [Fact]
    public async Task Combine_common_keeps_the_intersection()
    {
        // UNRESOLVED recipe (as add).
        string doc = await CubesAsync("common", smallX: 20);
        var r = await Bs.CombineAsync(doc, At(-20, 20, 0), [At(30, 10, 0)], "common", false);
        Assert.Equal(OverlapMm3, r.Model.VolumeMm3, V);
        Assert.Equal(1, r.Model.Bodies);
        AssertBox(r.Model.Box, [10, 0, -10], [20, 20, 10]);
    }

    [Fact]
    public async Task Combine_rejects_bad_input_and_rolls_back_a_subtract_that_misses()
    {
        string doc = await CubesAsync("combine_bad", smallX: 60);
        int before = await FeatureCountAsync(doc);
        var same = await Assert.ThrowsAsync<SwException>(() => Bs.CombineAsync(doc, At(-20, 20, 0), [At(-20, 20, 0)], "subtract", false));
        Assert.Equal(ErrorCodes.InvalidArgument, same.Code);
        var op = await Assert.ThrowsAsync<SwException>(() => Bs.CombineAsync(doc, At(-20, 20, 0), [At(70, 10, 0)], "merge", false));
        Assert.Equal(ErrorCodes.InvalidArgument, op.Code);
        // The small cube is 30 mm away: nothing to subtract.
        var miss = await Assert.ThrowsAsync<SwException>(() => Bs.CombineAsync(doc, At(-20, 20, 0), [At(70, 10, 0)], "subtract", false));
        AssertFailed(miss);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Equal(CubeMm3 + SmallMm3, await VolumeAsync(doc), V);
    }

    // ================================================================== body_split

    [Fact]
    public async Task Split_by_the_right_plane_halves_the_centred_block()
    {
        // UNTESTED recipe (PreSplitBody2 / PostSplitBody2).
        string doc = await BlockAsync("split");
        var r = await Bs.SplitAsync(doc, null, new EntityRef { Name = "right" }, false);
        Assert.Equal(2, r.Model.Bodies);
        Assert.Equal(120000, r.Model.VolumeMm3, V);
        Assert.Equal(2, r.Bodies!.Count);
        Assert.All(r.Bodies, b => Assert.Equal(60000, b.VolumeMm3!.Value, V));
        Assert.NotNull(r.Method);
    }

    [Fact]
    public async Task Split_rejects_a_plane_that_misses_the_body_and_an_unknown_tool()
    {
        string doc = await BlockAsync("split_bad");
        int before = await FeatureCountAsync(doc);
        // The top plane (y = 0) only touches the block's bottom face.
        var miss = await Assert.ThrowsAsync<SwException>(() => Bs.SplitAsync(doc, null, new EntityRef { Name = "top" }, false));
        Assert.Equal(ErrorCodes.InvalidArgument, miss.Code);
        var unknown = await Assert.ThrowsAsync<SwException>(() => Bs.SplitAsync(doc, null, new EntityRef { Name = "NoSuchPlane" }, false));
        Assert.Equal(ErrorCodes.EntityNotFound, unknown.Code);
        Assert.Equal(before, await FeatureCountAsync(doc));
        Assert.Single((await Ins.ModelInfoAsync(doc)).Bodies!);
    }

    // ================================================================== surface_extrude

    [Fact]
    public async Task Surface_extrude_of_a_closed_rectangle_is_an_open_tube()
    {
        // VERIFIED recipe (on the open sketch).
        string doc = await NewPartAsync("surf_extrude");
        var r = await TubeAsync(doc);
        Assert.Equal("ExtruRefSurface", r.Feature.Type);
        Assert.Equal(4, r.NewFaceCount);
        Assert.Equal(1, r.Model.Bodies);
        Assert.Equal(0, r.Model.VolumeMm3, V);
        AssertBox(r.Model.Box, [-25, 0, -15], [25, 20, 15]);
        Assert.Equal("surface", Assert.Single(r.Bodies!).Type);
        Assert.NotNull(r.ConsumedSketch);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("spans 0..20"));
    }

    [Fact]
    public async Task Surface_extrude_reverse_and_both_sides_of_an_open_line()
    {
        string doc = await NewPartAsync("surf_extrude_dir");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "line", From = [-25, 0], To = [25, 0] }]);
        var rev = await Ss.ExtrudeAsync(new SurfaceExtrudeRequest { Doc = doc, DepthMm = 20, Direction = "reverse" });
        Assert.Equal(1000, NewArea(rev), V); // 50 x 20
        AssertBox(rev.Model.Box, [-25, -20, 0], [25, 0, 0]);
        Assert.Equal([0, -1, 0], rev.DirectionModel!);

        string doc2 = await NewPartAsync("surf_extrude_mid");
        await Sk.StartAsync(doc2, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc2, [new SketchEntity { Kind = "line", From = [-25, 0], To = [25, 0] }]);
        await Sk.FinishAsync(doc2); // the closed-sketch path (re-opened or selected)
        var mid = await Ss.ExtrudeAsync(new SurfaceExtrudeRequest { Doc = doc2, DepthMm = 20, BothSides = true });
        AssertBox(mid.Model.Box, [-25, -10, 0], [25, 10, 0]);
    }

    [Fact]
    public async Task Surface_extrude_rejects_a_zero_depth_an_in_plane_direction_and_no_sketch()
    {
        string doc = await NewPartAsync("surf_extrude_bad");
        var nothing = await Assert.ThrowsAsync<SwException>(() => Ss.ExtrudeAsync(new SurfaceExtrudeRequest { Doc = doc, DepthMm = 10 }));
        Assert.Equal(ErrorCodes.InvalidArgument, nothing.Code);
        await RectangleSketchAsync(doc);
        var zero = await Assert.ThrowsAsync<SwException>(() => Ss.ExtrudeAsync(new SurfaceExtrudeRequest { Doc = doc, DepthMm = 0 }));
        Assert.Equal(ErrorCodes.InvalidArgument, zero.Code);
        var inPlane = await Assert.ThrowsAsync<SwException>(() => Ss.ExtrudeAsync(new SurfaceExtrudeRequest { Doc = doc, DepthMm = 10, Direction = "+x" }));
        Assert.Equal(ErrorCodes.InvalidArgument, inPlane.Code);
        Assert.Null((await Ins.ModelInfoAsync(doc)).OpenSketch); // the sketch was finished, not left open
        Assert.Empty((await Ins.ModelInfoAsync(doc)).Bodies ?? []);
    }

    // ================================================================== surface_revolve

    [Fact]
    public async Task Surface_revolve_of_a_line_around_the_centerline_is_a_cylinder()
    {
        // UNTESTED recipe (InsertRevolvedRefSurface, then fallbacks).
        string doc = await NewPartAsync("surf_revolve");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc,
        [
            new SketchEntity { Kind = "line", From = [10, 0], To = [10, 40] },
            new SketchEntity { Kind = "centerline", From = [0, -10], To = [0, 50] },
        ]);
        var r = await Ss.RevolveAsync(new SurfaceRevolveRequest { Doc = doc });
        Assert.Equal(2 * Math.PI * 10 * 40, NewArea(r), Vq); // 2 513.27 mm²
        Assert.Contains(r.NewFaces!, f => f.Surface == "cylinder" && Math.Abs(f.RadiusMm!.Value - 10) < 1e-6);
        AssertBox(r.Model.Box, [-10, 0, -10], [10, 40, 10]);
        Assert.Equal(0, r.Model.VolumeMm3, V);
        Assert.NotNull(r.Method);
    }

    [Fact]
    public async Task Surface_revolve_by_90_degrees_is_a_quarter()
    {
        string doc = await NewPartAsync("surf_revolve_90");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc,
        [
            new SketchEntity { Kind = "line", From = [10, 0], To = [10, 40] },
            new SketchEntity { Kind = "centerline", From = [0, -10], To = [0, 50] },
        ]);
        var r = await Ss.RevolveAsync(new SurfaceRevolveRequest { Doc = doc, AngleDeg = 90 });
        Assert.Equal(2 * Math.PI * 10 * 40 / 4, NewArea(r), Vq);
    }

    [Fact]
    public async Task Surface_revolve_rejects_no_centerline_and_a_zero_angle()
    {
        string doc = await NewPartAsync("surf_revolve_bad");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "line", From = [10, 0], To = [10, 40] }]);
        var angle = await Assert.ThrowsAsync<SwException>(() => Ss.RevolveAsync(new SurfaceRevolveRequest { Doc = doc, AngleDeg = 0 }));
        Assert.Equal(ErrorCodes.InvalidArgument, angle.Code);
        var axis = await Assert.ThrowsAsync<SwException>(() => Ss.RevolveAsync(new SurfaceRevolveRequest { Doc = doc }));
        Assert.Equal(ErrorCodes.InvalidArgument, axis.Code);
        Assert.Contains("centerline", axis.Message);
        Assert.Empty((await Ins.ModelInfoAsync(doc)).Bodies ?? []);
    }

    // ================================================================== surface_planar

    [Fact]
    public async Task Planar_surface_fills_a_closed_rectangle()
    {
        // UNTESTED recipe (IModelDoc2.InsertPlanarRefSurface).
        string doc = await NewPartAsync("planar");
        await RectangleSketchAsync(doc);
        var r = await Ss.PlanarAsync(doc, null, null, false);
        Assert.Equal(1500, NewArea(r), V);
        var face = Assert.Single(r.NewFaces!);
        Assert.Equal("plane", face.Surface);
        Assert.Equal(1, Math.Abs(face.Normal![1]), 1e-9);
        AssertBox(r.Model.Box, [-25, 0, -15], [25, 0, 15]);
    }

    [Fact]
    public async Task Planar_surface_from_edges_caps_the_tube()
    {
        string doc = await NewPartAsync("planar_edges");
        await TubeAsync(doc);
        var r = await Ss.PlanarAsync(doc, null, [Query(new { extreme = "+y" }, 4)], false);
        Assert.Equal(1500, NewArea(r), V);
        Assert.Equal(2, r.Model.Bodies);
        Assert.Equal(20, Assert.Single(r.NewFaces!).PickMm[1], 1e-6);
        Assert.Equal(4, r.Resolved!.Count);
    }

    [Fact]
    public async Task Planar_surface_rejects_an_open_profile_and_both_inputs()
    {
        string doc = await NewPartAsync("planar_bad");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "line", From = [-25, 0], To = [25, 0] }]);
        var open = await Assert.ThrowsAsync<SwException>(() => Ss.PlanarAsync(doc, null, null, false));
        Assert.Equal(ErrorCodes.InvalidArgument, open.Code);
        var both = await Assert.ThrowsAsync<SwException>(() => Ss.PlanarAsync(doc, "Sketch1", [At(0, 0, 0)], false));
        Assert.Equal(ErrorCodes.InvalidArgument, both.Code);
        Assert.Empty((await Ins.ModelInfoAsync(doc)).Bodies ?? []);
    }

    // ================================================================== surface_offset

    [Fact]
    public async Task Offset_surface_copies_the_top_face_5mm_up_or_down()
    {
        // UNTESTED recipe (IModelDoc2.InsertOffsetSurface).
        string doc = await BlockAsync("offset");
        var up = await Ss.OffsetAsync(doc, [At(0, 20, 0)], 5, false, false);
        var face = Assert.Single(up.NewFaces!);
        Assert.Equal(6000, face.AreaMm2, V);
        Assert.Equal(25, face.PickMm[1], 1e-6);
        Assert.Equal(120000, up.Model.VolumeMm3, V);
        Assert.Equal(2, up.Model.Bodies);

        var down = await Ss.OffsetAsync(doc, [At(0, 20, 0)], 5, true, false);
        Assert.Equal(15, Assert.Single(down.NewFaces!).PickMm[1], 1e-6);
    }

    [Fact]
    public async Task Offset_surface_rejects_a_negative_distance_and_no_faces()
    {
        string doc = await BlockAsync("offset_bad");
        int before = await FeatureCountAsync(doc);
        var neg = await Assert.ThrowsAsync<SwException>(() => Ss.OffsetAsync(doc, [At(0, 20, 0)], -1, false, false));
        Assert.Equal(ErrorCodes.InvalidArgument, neg.Code);
        var none = await Assert.ThrowsAsync<SwException>(() => Ss.OffsetAsync(doc, [], 5, false, false));
        Assert.Equal(ErrorCodes.InvalidArgument, none.Code);
        Assert.Equal(before, await FeatureCountAsync(doc));
    }

    // ================================================================== surface_knit

    [Fact]
    public async Task Knit_of_the_tube_and_both_caps_forms_a_50x30x20_solid()
    {
        // UNTESTED recipe (IFeatureManager.InsertSewRefSurface).
        string doc = await NewPartAsync("knit_solid");
        await TubeAsync(doc);
        await Ss.PlanarAsync(doc, null, [Query(new { extreme = "+y" }, 4)], false);
        await Ss.PlanarAsync(doc, null, [Query(new { extreme = "-y" }, 4)], false);
        var r = await Ss.KnitAsync(doc, [At(25, 10, 0), At(0, 20, 0), At(0, 0, 0)], true, false);
        Assert.True(r.SolidFormed);
        Assert.Equal(30000, r.Model.VolumeMm3, V);
        Assert.Contains(r.Bodies!, b => b.Type == "solid" && Math.Abs(b.VolumeMm3!.Value - 30000) < V);
    }

    [Fact]
    public async Task Knit_of_the_tube_and_one_cap_is_one_open_surface()
    {
        string doc = await NewPartAsync("knit_open");
        await TubeAsync(doc);
        await Ss.PlanarAsync(doc, null, [Query(new { extreme = "+y" }, 4)], false);
        var r = await Ss.KnitAsync(doc, [At(25, 10, 0), At(0, 20, 0)], false, false);
        Assert.False(r.SolidFormed);
        Assert.Equal(1, r.Model.Bodies);
        var faces = await Ins.FaceListAsync(doc, new EntityFilter { Body = Assert.Single(r.Bodies!).Id }, 50, 0);
        Assert.Equal(5, faces.Total);
        Assert.Equal(4700, faces.Faces.Sum(f => f.AreaMm2), Vq); // 3200 + 1500
    }

    [Fact]
    public async Task Knit_rejects_one_surface_and_a_solid_body()
    {
        string doc = await NewPartAsync("knit_bad");
        await TubeAsync(doc);
        var one = await Assert.ThrowsAsync<SwException>(() => Ss.KnitAsync(doc, [At(25, 10, 0)], false, false));
        Assert.Equal(ErrorCodes.InvalidArgument, one.Code);
        string block = await BlockAsync("knit_bad_solid");
        var solid = await Assert.ThrowsAsync<SwException>(() => Ss.KnitAsync(block, [At(0, 20, 0), At(50, 10, 0)], false, false));
        Assert.Equal(ErrorCodes.InvalidArgument, solid.Code);
    }

    // ================================================================== surface_thicken

    [Fact]
    public async Task Thicken_a_50x30_planar_surface_by_2_gives_3000()
    {
        // VERIFIED recipe (SURFACEBODY on mark 1).
        string doc = await NewPartAsync("thicken");
        await RectangleSketchAsync(doc);
        await Ss.PlanarAsync(doc, null, null, false);
        var r = await Ss.ThickenAsync(doc, At(0, 0, 0), 2, "one", false);
        Assert.Equal(3000, r.Verified.VolumeDeltaMm3, V);
        Assert.Equal(2, r.Model.Box!.Size[1], 1e-6);
        Assert.Contains(r.Verified.Checks!, c => c.Contains("ΔV = 1500 mm² x 2 mm"));
        Assert.Contains(r.Bodies!, b => b.Type == "solid");
    }

    [Fact]
    public async Task Thicken_other_side_and_both_sides()
    {
        string doc = await NewPartAsync("thicken_sides");
        await RectangleSketchAsync(doc);
        await Ss.PlanarAsync(doc, null, null, false);
        var one = await Ss.ThickenAsync(doc, At(0, 0, 0), 2, "one", false);
        double side1 = one.Model.Box!.Min[1] + one.Model.Box.Max[1]; // +2 or -2: which side "one" is

        string doc2 = await NewPartAsync("thicken_other");
        await RectangleSketchAsync(doc2);
        await Ss.PlanarAsync(doc2, null, null, false);
        var other = await Ss.ThickenAsync(doc2, At(0, 0, 0), 2, "other", false);
        Assert.Equal(3000, other.Verified.VolumeDeltaMm3, V);
        Assert.Equal(-side1, other.Model.Box!.Min[1] + other.Model.Box.Max[1], 1e-6);

        string doc3 = await NewPartAsync("thicken_both");
        await RectangleSketchAsync(doc3);
        await Ss.PlanarAsync(doc3, null, null, false);
        var both = await Ss.ThickenAsync(doc3, At(0, 0, 0), 2, "both", false);
        Assert.Contains(Math.Round(both.Verified.VolumeDeltaMm3, 3), new[] { 3000.0, 6000.0 });
        Assert.True(both.Model.Box!.Min[1] < -1e-6 && both.Model.Box.Max[1] > 1e-6, "both sides straddle the sheet");
    }

    [Fact]
    public async Task Thicken_rejects_a_solid_a_zero_thickness_and_an_unknown_side()
    {
        string block = await BlockAsync("thicken_bad");
        var solid = await Assert.ThrowsAsync<SwException>(() => Ss.ThickenAsync(block, At(0, 20, 0), 2, "one", false));
        Assert.Equal(ErrorCodes.InvalidArgument, solid.Code);
        string doc = await NewPartAsync("thicken_bad2");
        await RectangleSketchAsync(doc);
        await Ss.PlanarAsync(doc, null, null, false);
        var zero = await Assert.ThrowsAsync<SwException>(() => Ss.ThickenAsync(doc, At(0, 0, 0), 0, "one", false));
        Assert.Equal(ErrorCodes.InvalidArgument, zero.Code);
        var side = await Assert.ThrowsAsync<SwException>(() => Ss.ThickenAsync(doc, At(0, 0, 0), 2, "up", false));
        Assert.Equal(ErrorCodes.InvalidArgument, side.Code);
        Assert.Equal(0, await VolumeAsync(doc), V);
    }

    // ================================================================== sheetmetal_base_flange

    [Fact]
    public async Task Base_flange_from_a_50x30_rectangle_2mm_is_3000()
    {
        // VERIFIED recipe (closed, selected sketch).
        string doc = await NewPartAsync("base_flange");
        await RectangleSketchAsync(doc);
        var r = await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
        Assert.Equal(3000, r.Verified.VolumeDeltaMm3, V);
        Assert.Equal("SMBaseFlange", r.Feature.Type);
        Assert.Contains(r.AlsoCreated!, f => f.Type == "SheetMetal");
        Assert.Contains(r.AlsoCreated!, f => f.Type == "FlatPattern");
        AssertBox(r.Model.Box, [-25, -2, -15], [25, 0, 15]); // thickened against the top plane's normal
        Assert.NotNull(r.Sheet);
        Assert.Equal(2, r.Sheet.ThicknessMm, 1e-6);
        Assert.Equal(1, r.Sheet.BendRadiusMm, 1e-6);
        Assert.Equal(0.5, r.Sheet.KFactor!.Value, 1e-6);
        Assert.NotNull(r.ConsumedSketch);
    }

    [Fact]
    public async Task Base_flange_reverse_thickens_along_the_sketch_normal()
    {
        string doc = await NewPartAsync("base_flange_rev");
        await RectangleSketchAsync(doc);
        var r = await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1, Reverse = true });
        Assert.Equal(3000, r.Verified.VolumeDeltaMm3, V);
        AssertBox(r.Model.Box, [-25, 0, -15], [25, 2, 15]);
    }

    [Fact]
    public async Task Base_flange_with_k_factor_0_4_reads_it_back()
    {
        // Best guess: a K-factor custom bend allowance when the part's default (0.5) differs.
        string doc = await NewPartAsync("base_flange_k");
        await RectangleSketchAsync(doc);
        var r = await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 1.5, BendRadiusMm = 2, KFactor = 0.4 });
        Assert.Equal(1500 * 1.5, r.Verified.VolumeDeltaMm3, V);
        Assert.Equal(0.4, r.Sheet!.KFactor!.Value, 1e-6);
        Assert.Equal("k_factor", r.Sheet.BendAllowance);
    }

    [Fact]
    public async Task Base_flange_rejects_an_open_profile_and_bad_parameters()
    {
        string doc = await NewPartAsync("base_flange_bad");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "line", From = [-25, 0], To = [25, 0] }]);
        var open = await Assert.ThrowsAsync<SwException>(() => Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 }));
        Assert.Equal(ErrorCodes.InvalidArgument, open.Code);
        var thick = await Assert.ThrowsAsync<SwException>(() => Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 0, BendRadiusMm = 1 }));
        Assert.Equal(ErrorCodes.InvalidArgument, thick.Code);
        var k = await Assert.ThrowsAsync<SwException>(() => Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1, KFactor = 1.5 }));
        Assert.Equal(ErrorCodes.InvalidArgument, k.Code);
        Assert.Empty((await Ins.ModelInfoAsync(doc)).Bodies ?? []);
    }

    // ================================================================== sheetmetal_edge_flange

    [Fact]
    public async Task Edge_flange_20mm_on_the_30mm_edge_adds_about_length_x_edge_x_thickness()
    {
        // UNRESOLVED recipe: profile sketches from InsertSketchForEdgeFlange first; 'method' tells which variant worked.
        string doc = await SheetAsync("edge_flange");
        var r = await Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }], LengthMm = 20 });
        Assert.InRange(r.Verified.VolumeDeltaMm3, 20 * 30 * 2 - 240, 20 * 30 * 2 + 240); // the bend region: ± (r + 1.5 t)·30·t
        Assert.True(r.Experimental);
        Assert.NotNull(r.Method);
        Assert.InRange(r.Model.Box!.Max[1], 14, 22); // the flange stands up from the top face (y = 0)
        Assert.Equal(1, r.Model.Bodies);
    }

    [Fact]
    public async Task Edge_flange_on_the_whole_100mm_edge_follows_the_base_made_140()
    {
        // S249: the profile's base ends are related to the edge's end vertices, so a wider base takes the flange with it
        // (it stayed 100 long before, reported ok).
        string doc = await NewPartAsync("edge_flange_follows");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var add = await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 40 }]);
        var width = await Ed.DimensionAddAsync(doc, [new EntityRef { Name = add.Entities[0].Sides!["bottom"] }], "linear", valueMm: 100);
        await Sk.FinishAsync(doc);
        var b = await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
        Assert.Equal(8000, b.Verified.VolumeDeltaMm3, V);
        var f = await Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [0, 0, 20] }], LengthMm = 20 });
        double flange = f.Verified.VolumeDeltaMm3;
        var set = await Fm.DimensionSetAsync(doc, [new DimensionValue { Name = width.Dimension.Name, Value = 140 }]);
        // The base grows by 40 x 40 x 2; the flange, spanning the whole edge, by 40 %.
        Assert.Equal(3200 + 0.4 * flange, set.VolumeDeltaMm3!.Value, 0.5);
        Assert.Contains(f.Verified.Checks ?? [], c => c.Contains("follows the edge"));
        await AssertTiedLengthsListedAsync(doc, f, 1);
    }

    /// <summary>
    /// S287: the length dimensions the tie check names exist, as dimension_list gives them in their sketch, and are the
    /// result's own (the check named a sketch other than the profile's, 'D1@Sketch8' against 'D1@Sketch9', reported ok).
    /// </summary>
    private async Task AssertTiedLengthsListedAsync(string doc, SheetMetalResult r, int edges)
    {
        const string Key = "its length: ";
        string check = Assert.Single(r.Verified.Checks ?? [], c => c.Contains("follows the edge") && c.Contains(Key));
        var names = check[(check.IndexOf(Key, StringComparison.Ordinal) + Key.Length)..].Split(", ");
        Assert.Equal(edges, names.Length);
        Assert.Equal(edges, names.Distinct().Count());
        foreach (var name in names)
        {
            string sketch = name[(name.IndexOf('@') + 1)..];
            var listed = await Fm.DimensionListAsync(doc, sketch: sketch);
            Assert.Contains(listed.Dimensions, x => x.Name == name);
            Assert.Contains(r.Dimensions ?? [], x => x.Name == name);
        }
    }

    [Fact]
    public async Task Edge_flanges_of_a_pan_s_second_pair_are_checked_on_their_own_faces()
    {
        // S247: the second pair stands inside the box the first pair made (y up to about 20), so the part's box does not
        // grow; it was refused, "the model grew 0 mm along the sheet normal", the flanges right.
        string doc = await SheetAsync("edge_flange_pan");
        var first = await Sm.EdgeFlangeAsync(new EdgeFlangeRequest
        {
            Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }, new EntityRef { Type = "edge", At = [-25, 0, 0] }], LengthMm = 20,
        });
        Assert.InRange(first.Model.Box!.Max[1], 14, 22);
        var second = await Sm.EdgeFlangeAsync(new EdgeFlangeRequest
        {
            Doc = doc, Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }, new EntityRef { Type = "edge", At = [0, 0, -15] }], LengthMm = 20,
        });
        Assert.InRange(second.Verified.VolumeDeltaMm3, 2 * 20 * 40 * 2 * 0.8, 2 * 20 * 50 * 2 * 1.2); // two walls on edges 40 to 50 long
        Assert.Contains(second.Verified.Checks!, c => c.StartsWith("the flange reaches", StringComparison.Ordinal));
        Assert.Equal(first.Model.Box.Max[1], second.Model.Box!.Max[1], 0.01); // the box did not grow
        Assert.Equal(1, second.Model.Bodies);
        Assert.DoesNotContain(second.Warnings ?? [], w => w.Contains("geometry fault", StringComparison.Ordinal)); // S198: one pair a call is clean
        await AssertTiedLengthsListedAsync(doc, first, 2); // S287: also after earlier flanges
        await AssertTiedLengthsListedAsync(doc, second, 2);
    }

    [Fact]
    public async Task Edge_flanges_on_four_edges_meeting_at_corners_warn_of_the_rebuild_state_and_the_body_faults()
    {
        // S198: four edges in one call carried rebuild warning 51 and left the body with geometry faults (IBody2.Check3)
        // that only model_check found; the call reported ok with the volume alone.
        string doc = await SheetAsync("edge_flange_corners");
        var r = await Sm.EdgeFlangeAsync(new EdgeFlangeRequest
        {
            Doc = doc, LengthMm = 20,
            Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }, new EntityRef { Type = "edge", At = [25, 0, 0] },
                new EntityRef { Type = "edge", At = [0, 0, -15] }, new EntityRef { Type = "edge", At = [-25, 0, 0] }],
        });
        var check = await new MeasureService(S).CheckAsync(doc, null);
        var warnings = r.Warnings ?? [];
        string state = $"error {r.Feature.Error}, warning {r.Feature.Warning}; {check.FaultCount} fault(s); warnings: {string.Join(" | ", warnings)}";
        Assert.True(check.FaultCount > 0, "the case no longer leaves faults: " + state); // the case this test is about
        Assert.True(warnings.Any(w => w.Contains($"{check.FaultCount} geometry fault", StringComparison.Ordinal)), state);
        if (r.Feature.Error is int e)
            Assert.True(warnings.Any(w => w.Contains($"rebuild warning {e}", StringComparison.Ordinal) ||
                                          w.Contains($"rebuild error {e}", StringComparison.Ordinal)), state);
        await AssertTiedLengthsListedAsync(doc, r, 4); // S287
    }

    [Fact]
    public async Task Hems_fold_the_30mm_edge_back_closed_open_teardrop_and_rolled()
    {
        var edge = new EntityRef { Type = "edge", At = [25, 0, 0] };
        string doc = await SheetAsync("hem_closed");
        var c = await Sm.HemAsync(new HemRequest { Doc = doc, Edges = [edge], LengthMm = 10 });
        Assert.InRange(c.Verified.VolumeDeltaMm3, 30 * 2 * 10 * 0.5, 30 * 2 * (10 + Math.PI + 4)); // edge x t x (length + bend)
        Assert.Contains(c.Verified.Checks!, x => x.Contains("hem type closed read back", StringComparison.Ordinal));
        Assert.Equal(1, c.Model.Bodies);

        string doc2 = await SheetAsync("hem_open");
        var o = await Sm.HemAsync(new HemRequest { Doc = doc2, Edges = [edge], Type = "open", LengthMm = 8, GapMm = 1.5 });
        Assert.Contains(o.Verified.Checks!, x => x.Contains("hem type open read back", StringComparison.Ordinal));
        Assert.True(o.Verified.VolumeDeltaMm3 > 0);

        string doc3 = await SheetAsync("hem_tear");
        var t = await Sm.HemAsync(new HemRequest { Doc = doc3, Edges = [edge], Type = "teardrop", RadiusMm = 1, Position = "outside" });
        Assert.Contains(t.Verified.Checks!, x => x.Contains("hem type teardrop read back", StringComparison.Ordinal));

        string doc4 = await SheetAsync("hem_rolled");
        var r = await Sm.HemAsync(new HemRequest { Doc = doc4, Edges = [edge], Type = "rolled", RadiusMm = 2 });
        Assert.Contains(r.Verified.Checks!, x => x.Contains("hem type rolled read back", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Sketched_bend_across_the_plate_lifts_the_moving_side()
    {
        // The line x = 10 across the 50 x 30 plate's top face: the larger side (x < 10, 35 mm) stays, the 15 mm side bends up.
        string doc = await SheetAsync("bend90");
        var r = await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [10, 0, -15], ToMm = [10, 0, 15] });
        Assert.Equal(3000, r.Model.VolumeMm3, 3000 * 0.05);
        Assert.InRange(r.Model.Box!.Max[0], 10, 14); // nothing reaches past the bend any more
        Assert.Contains(r.Verified.Checks!, c => c.StartsWith("the bent side reaches", StringComparison.Ordinal));
        Assert.Equal(1, r.Model.Bodies);

        // 45° with the other side fixed.
        string doc2 = await SheetAsync("bend45");
        var r2 = await Sm.BendAsync(new SketchedBendRequest { Doc = doc2, FromMm = [0, 0, -15], ToMm = [0, 0, 15], FixedAtMm = [15, 0, 0], AngleDeg = 45 });
        Assert.InRange(r2.Model.Box!.Min[0], -25, -15); // the x < 0 side folded in towards the line
        Assert.Contains(r2.Verified.Checks!, c => c.StartsWith("volume kept", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_second_bend_back_toward_the_first_leg_is_checked_on_the_bent_leg()
    {
        // S247: a 200 x 30 x 2 strip bent up at x = 50 (its 50 mm end), then at x = -50 the other way round (the x > -50 side
        // stays): the second leg is no taller than the first, so the part's box does not grow. It was refused, "the part
        // reaches 0 mm farther off the face, expected about 50", the bend right; so was a 105° fold leaning in.
        async Task<string> StripAsync(string name)
        {
            string doc = await NewPartAsync(name);
            await RectangleSketchAsync(doc, 200, 30);
            await Sk.FinishAsync(doc);
            await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
            var b1 = await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [50, 0, -15], ToMm = [50, 0, 15] });
            Assert.InRange(b1.Model.Box!.Max[1], 48, 53);
            return doc;
        }
        string doc = await StripAsync("bend_back");
        var r = await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [-50, 0, -15], ToMm = [-50, 0, 15], FixedAtMm = [0, 0, 0] });
        Assert.InRange(r.Model.Box!.Min[0], -53, -49); // nothing reaches past the second bend any more
        Assert.InRange(r.Model.Box.Max[1], 48, 53);
        Assert.Contains(r.Verified.Checks!, c => c.StartsWith("the bent side reaches 5", StringComparison.Ordinal));

        string lean = await StripAsync("bend_back_105");
        var l = await Sm.BendAsync(new SketchedBendRequest { Doc = lean, FromMm = [-50, 0, -15], ToMm = [-50, 0, 15], FixedAtMm = [0, 0, 0], AngleDeg = 105 });
        Assert.InRange(l.Model.Box!.Min[0], -53, -49);
        Assert.Contains(l.Verified.Checks!, c => c.StartsWith("the bent side reaches", StringComparison.Ordinal)); // about 50 x sin 105° = 48.3
    }

    /// <summary>S270: the bend sketch's line ends in model mm, read back from the sketch after the bend.</summary>
    private async Task<double[][]> BendLineEndsAsync(string doc, string sketch)
    {
        var info = await Ed.InfoAsync(doc, sketch);
        var line = Assert.Single(info.Segments);
        var f = info.Frame!;
        double[] Model(double[] p) => [.. Enumerable.Range(0, 3).Select(i => f.OriginMm[i] + p[0] * f.XAxis[i] + p[1] * f.YAxis[i])];
        return [Model(line.StartMm!), Model(line.EndMm!)];
    }

    private static void AssertEndAt(double[][] ends, double[] want)
    {
        double gap = ends.Min(e => Math.Sqrt(Enumerable.Range(0, 3).Sum(i => (e[i] - want[i]) * (e[i] - want[i]))));
        Assert.True(gap < 1e-3, $"no end of the bend line at [{string.Join(", ", want)}]: nearest {gap:0.######} mm off " +
                                $"(ends {string.Join(" ", ends.Select(e => "[" + string.Join(", ", e.Select(v => v.ToString("0.######"))) + "]"))})");
    }

    [Fact]
    public async Task A_bend_line_starting_near_the_origin_stays_where_it_was_asked()
    {
        // S270: a 50 x 30 x 2 plate whose edge z = 0 runs through the origin (x in [-25, 25], z in [-30, 0]), bent along
        // x = 0.26. The line's start was moved onto the origin with a coincident relation (its end onto the edge's midpoint),
        // the fold 0.26 mm off, reported ok.
        string doc = await NewPartAsync("bend_near_origin");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-25, 0, 0], [25, 0, -30]] }]);
        await Sk.FinishAsync(doc);
        await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
        var r = await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [0.26, 0, 0], ToMm = [0.26, 0, -30], FixedAtMm = [-12, 0, -15] });
        var ends = await BendLineEndsAsync(doc, r.ConsumedSketch!);
        AssertEndAt(ends, [0.26, 0, 0]);
        AssertEndAt(ends, [0.26, 0, -30]);
        Assert.Equal(0.26, r.Model.Box!.Max[0], 0.01); // the fixed side ends at the line (material inside)
        Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("bend line", StringComparison.Ordinal));
        Assert.Contains("the bend line's ends where asked", r.Verified.Checks!);
    }

    [Fact]
    public async Task A_bend_line_ending_near_a_vertex_stays_where_it_was_asked()
    {
        // S270: on a 500 x 300 x 2 plate, a slanted line from the edge z = -150 to the edge z = 150 ending 0.5 mm short of the
        // corner (250, 0, 150): its end was snapped onto the corner, the fold off. SOLIDWORKS' snap reach follows the view's
        // zoom, so the part is large (on the 50 x 30 plate 0.5 mm did not snap, 0.26 mm did).
        string doc = await NewPartAsync("bend_near_vertex");
        await RectangleSketchAsync(doc, 500, 300);
        await Sk.FinishAsync(doc);
        await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
        var r = await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [80, 0, -150], ToMm = [249.5, 0, 150], FixedAtMm = [-100, 0, 0] });
        var ends = await BendLineEndsAsync(doc, r.ConsumedSketch!);
        AssertEndAt(ends, [80, 0, -150]);
        AssertEndAt(ends, [249.5, 0, 150]);
        Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("bend line", StringComparison.Ordinal));
        Assert.Contains("the bend line's ends where asked", r.Verified.Checks!);
    }

    [Fact]
    public async Task Cut_list_of_a_bent_plate_gives_its_blank_thickness_and_bend_count()
    {
        // The 50 x 30 x 2 plate bent along x = 10: one sheet-metal item whose blank is still 50 x 30 (a sketched bend keeps the flat).
        string doc = await SheetAsync("cutlist_sheet");
        await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [10, 0, -15], ToMm = [10, 0, 15] });
        var r = await new CutListService(S).CutListAsync(doc, update: false);
        var item = Assert.Single(r.Items);
        Assert.Equal("sheet_metal", item.Type);
        Assert.Equal(1, item.Quantity);
        double Num(string key) => double.Parse(item.Properties[key].Split(' ')[0].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal(50, Num("Bounding Box Length"), 0.01);
        Assert.Equal(30, Num("Bounding Box Width"), 0.01);
        Assert.Equal(2, Num("Sheet Metal Thickness"), 0.001);
        Assert.Equal(1, Num("Bends"));
        Assert.Contains(r.Checks, c => c.StartsWith("every solid body of the part (1)", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_bend_line_too_near_the_sheets_edge_fails_with_a_hint_naming_the_edge_distance()
    {
        // S290: the 50 x 30 x 2 plate (bend radius 1), a line 0.26 mm from the edge x = 25, the strip beside the edge staying (fixedAtMm): the bend fails with "expected a
        // SM3dBend/SketchBend feature but got Sketch.. (ProfileFeature)"; the hint named no cause near the edge.
        string doc = await SheetAsync("bend_near_edge");
        int features = await FeatureCountAsync(doc);
        var ex = await Assert.ThrowsAsync<SwException>(() =>
            Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [24.74, 0, -15], ToMm = [24.74, 0, 15], FixedAtMm = [24.9, 0, 0] }));
        Assert.Equal(ErrorCodes.FeatureFailed, ex.Code);
        Assert.NotNull(ex.Hint);
        Assert.Contains("too near the sheet's edge", ex.Hint, StringComparison.Ordinal);
        Assert.Contains("0.26 mm", ex.Hint, StringComparison.Ordinal);
        Assert.Contains("bend radius 1 mm", ex.Hint, StringComparison.Ordinal);
        Assert.Equal(features, await FeatureCountAsync(doc));
    }

    [Fact]
    public async Task A_short_strip_bend_names_the_reach_it_expects_and_compares_it()
    {
        // S291: the 50 x 30 x 2 plate (bend radius 1), a line 0.26 mm from the edge x = 25, the larger side staying (the
        // strip beside the edge bends): ok, and the real reach (2 mm) is right, but the check line read "(≈ 0.26 mm x sin
        // 90°)": an expected figure about eight times under the one read, and the check passed. The line names the figure
        // it compares, from the side that moves, and the allowance it is compared within.
        string doc = await SheetAsync("bend_short_strip");
        var r = await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [24.74, 0, -15], ToMm = [24.74, 0, 15] });
        string line = Assert.Single(r.Verified.Checks!, c => c.StartsWith("the bent side reaches", StringComparison.Ordinal));
        Assert.DoesNotContain("(≈", line, StringComparison.Ordinal);
        string want = $"expected {0.26} mm x sin 90° = {0.26} mm, between {0} and {5.26} mm for the bend radius and thickness"; // the host's decimal sign
        Assert.True(line.Contains(want, StringComparison.Ordinal), $"the line reads: {line}");
    }

    [Fact]
    public async Task A_bend_s_check_line_measures_the_reach_above_the_face_and_names_its_window()
    {
        // S292: the 0.26 mm strip of the 50 x 30 x 2 plate rises about 1.12 mm, but the line gave the sheet's 2 mm below the
        // face as its reach, and "within 5 mm" read as +- 5 about the expected figure while the window is one-sided.
        static string Line(SheetMetalResult r) => Assert.Single(r.Verified.Checks!, c => c.StartsWith("the bent side reaches", StringComparison.Ordinal));
        static double Reach(string line) => double.Parse(line["the bent side reaches ".Length..line.IndexOf(" mm off", StringComparison.Ordinal)]); // the host's decimal sign
        string doc = await SheetAsync("bend_reach_short");
        var r = await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [24.74, 0, -15], ToMm = [24.74, 0, 15] });
        double top = r.Model.Box!.Max[1];
        Assert.InRange(top, 0.5, 1.5); // the moving side's highest point above the face (y = 0)
        string line = Line(r);
        Assert.True(Math.Abs(Reach(line) - top) < 1e-3 && line.Contains($"between {0} and {5.26} mm for the bend radius and thickness", StringComparison.Ordinal), $"the line reads: {line}");

        // 45° on a 10 mm strip.
        string doc2 = await SheetAsync("bend_reach_45");
        var r2 = await Sm.BendAsync(new SketchedBendRequest { Doc = doc2, FromMm = [15, 0, -15], ToMm = [15, 0, 15], AngleDeg = 45 });
        string line2 = Line(r2);
        Assert.True(Math.Abs(Reach(line2) - 7.13) < 0.01 && line2.Contains($"between {2.071068} and {15} mm", StringComparison.Ordinal), $"the line reads: {line2}");

        // Bent the other way, the reach is off the sheet's other face, its thickness not counted.
        string doc3 = await SheetAsync("bend_reach_flip");
        var r3 = await Sm.BendAsync(new SketchedBendRequest { Doc = doc3, FromMm = [24.74, 0, -15], ToMm = [24.74, 0, 15], Flip = true });
        double under = -2 - r3.Model.Box!.Min[1];
        Assert.InRange(under, 0.5, 1.5);
        string line3 = Line(r3);
        Assert.True(Math.Abs(Reach(line3) - under) < 1e-3, $"the line reads: {line3}");
    }

    [Fact]
    public async Task Sketched_bends_off_the_sheet_or_at_its_edge_are_refused()
    {
        string doc = await SheetAsync("bend_bad");
        int features = await FeatureCountAsync(doc);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [0, 0, -15], ToMm = [0, 0, -15] }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [0, 0, -15], ToMm = [0, 0, 15], AngleDeg = 180 }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [0, 0, -15], ToMm = [0, 0, 15], FixedAtMm = [0, 0, 5] }))).Code); // on the line
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [0, 0, -15], ToMm = [0, 0, 15], Position = "sideways" }))).Code);
        Assert.Equal(features, await FeatureCountAsync(doc));
    }

    // ================================================================== sheetmetal_miter_flange

    [Fact]
    public async Task Miter_flange_on_one_edge_adds_the_wall_and_the_bend_exactly()
    {
        // VERIFIED recipe: the profile line on the end face x = -25, the sketch on mark 0 and the edge on mark 1. Material
        // inside keeps the outer face at z = 15: per mm of edge the base loses 3 x 2, the r 1..3 quarter annulus (2π) and the
        // 9 x 2 wall come in.
        string doc = await SheetAsync("miter_one");
        var r = await Sm.MiterFlangeAsync(new MiterFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }], LengthMm = 10 });
        Assert.Equal("SMMiteredFlange", r.Feature.Type);
        Assert.Equal(50 * (12 + 2 * Math.PI), r.Verified.VolumeDeltaMm3, 0.01);
        AssertBox(r.Model.Box, [-25, -2, -15], [25, 10, 15]);
        Assert.Contains(r.Verified.Checks!, c => c.StartsWith("position and rip gap", StringComparison.Ordinal));
        Assert.Contains(r.Verified.Checks!, c => c.StartsWith("1 bend(s): Miterbend1", StringComparison.Ordinal));
        Assert.NotNull(r.ConsumedSketch);
        Assert.Equal(1, r.Model.Bodies);
        // K = 0.5: the flat blank is 27 + the bend's mid arc π/2 x 2 + 9 = 39.142 mm wide.
        var flat = await Sm.FlattenAsync(doc, true);
        Assert.Equal(50, flat.FlatSizeMm![0], 0.001);
        Assert.Equal(36 + Math.PI, flat.FlatSizeMm[1], 0.001);
    }

    [Fact]
    public async Task Miter_flange_around_a_corner_bottom_edges_angles_and_positions()
    {
        // Two top edges meeting at (25, 0, 15): one flange, mitered at the corner, two bends.
        string doc = await SheetAsync("miter_corner");
        var c = await Sm.MiterFlangeAsync(new MiterFlangeRequest
        {
            Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }, new EntityRef { Type = "edge", At = [0, 0, 15] }], LengthMm = 10,
        });
        Assert.Contains(c.Verified.Checks!, x => x.StartsWith("2 bend(s): Miterbend1, Miterbend2", StringComparison.Ordinal));
        Assert.InRange(c.Verified.VolumeDeltaMm3, 80 * (12 + 2 * Math.PI) - 2 * 3.1 * 24.3, 80 * (12 + 2 * Math.PI)); // less the miter at the corner
        AssertBox(c.Model.Box, [-25, -2, -15], [25, 10, 15]);

        // A bottom edge: the flange goes down.
        string down = await SheetAsync("miter_down");
        var d = await Sm.MiterFlangeAsync(new MiterFlangeRequest { Doc = down, Edges = [new EntityRef { Type = "edge", At = [0, -2, 15] }], LengthMm = 10 });
        Assert.Equal(50 * (12 + 2 * Math.PI), d.Verified.VolumeDeltaMm3, 0.01);
        AssertBox(d.Model.Box, [-25, -12, -15], [25, 0, 15]);

        // 45°: the wall leans out, away from the sheet.
        string lean = await SheetAsync("miter_45");
        var l = await Sm.MiterFlangeAsync(new MiterFlangeRequest { Doc = lean, Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }], LengthMm = 10, AngleDeg = 45 });
        AssertBox(l.Model.Box, [-25, -2, -15], [25, 8.485, 22.071]);

        // Material outside: the wall's inner face at z = 15 (the base trimmed by 1); bend outside: the bend starts there.
        string outside = await SheetAsync("miter_outside");
        var o = await Sm.MiterFlangeAsync(new MiterFlangeRequest { Doc = outside, Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }], LengthMm = 10, Position = "material_outside" });
        Assert.Equal(50 * (16 + 2 * Math.PI), o.Verified.VolumeDeltaMm3, 0.5);
        Assert.Equal(17, o.Model.Box!.Max[2], 0.01);
        string bendOut = await SheetAsync("miter_bend_outside");
        var b = await Sm.MiterFlangeAsync(new MiterFlangeRequest { Doc = bendOut, Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }], LengthMm = 10, Position = "bend_outside" });
        Assert.Equal(50 * (18 + 2 * Math.PI), b.Verified.VolumeDeltaMm3, 0.5);
        Assert.Equal(18, b.Model.Box!.Max[2], 0.01);
    }

    [Fact]
    public async Task Miter_flange_around_all_four_edges_makes_a_tray_with_an_exact_blank()
    {
        string doc = await SheetAsync("miter_tray");
        var r = await Sm.MiterFlangeAsync(new MiterFlangeRequest
        {
            Doc = doc, LengthMm = 10,
            Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }, new EntityRef { Type = "edge", At = [25, 0, 0] },
                new EntityRef { Type = "edge", At = [0, 0, -15] }, new EntityRef { Type = "edge", At = [-25, 0, 0] }],
        });
        Assert.Contains(r.Verified.Checks!, x => x.StartsWith("4 bend(s)", StringComparison.Ordinal));
        Assert.Contains(r.Verified.Checks!, x => x.Contains("4 corner(s)", StringComparison.Ordinal));
        AssertBox(r.Model.Box, [-25, -2, -15], [25, 10, 15]);
        // K = 0.5: the 44 x 24 base plus, on every side, the bend's mid arc (π) and the 9 mm wall.
        var flat = await Sm.FlattenAsync(doc, true);
        Assert.Equal(62 + 2 * Math.PI, flat.FlatSizeMm![0], 0.001);
        Assert.Equal(42 + 2 * Math.PI, flat.FlatSizeMm[1], 0.001);
    }

    [Fact]
    public async Task Miter_flange_lower_than_one_already_there_is_checked_on_its_own_faces()
    {
        // S247: a 10 mm wall opposite a 20 mm one stays inside the part's box; it was refused, "the model grew 0 mm".
        string doc = await SheetAsync("miter_second");
        var high = await Sm.MiterFlangeAsync(new MiterFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }], LengthMm = 20 });
        Assert.Equal(20, high.Model.Box!.Max[1], 0.01);
        var low = await Sm.MiterFlangeAsync(new MiterFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [0, 0, -15] }], LengthMm = 10 });
        Assert.Equal(50 * (12 + 2 * Math.PI), low.Verified.VolumeDeltaMm3, 0.01);
        Assert.Contains(low.Verified.Checks!, c => c.StartsWith("the flange reaches 10 mm", StringComparison.Ordinal));
        Assert.Equal(20, low.Model.Box!.Max[1], 0.01);
    }

    [Fact]
    public async Task Miter_flange_on_a_slanted_end_sketches_on_a_plane_normal_to_the_edge()
    {
        // A parallelogram sheet: neither end face of the top edge z = 15 (x -20..25) is normal to it.
        string doc = await NewPartAsync("miter_slanted");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Closed = true, Points = [[-25, 0, -15], [20, 0, -15], [25, 0, 15], [-20, 0, 15]] }]);
        await Sk.FinishAsync(doc);
        await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
        var r = await Sm.MiterFlangeAsync(new MiterFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [0, 0, 15] }], LengthMm = 10 });
        Assert.Contains(r.AlsoCreated!, f => f.Type == "RefPlane");
        Assert.InRange(r.Verified.VolumeDeltaMm3, 45 * (12 + 2 * Math.PI) * 0.8, 45 * (12 + 2 * Math.PI) * 1.1);
        Assert.Equal(10, r.Model.Box!.Max[1], 0.01);
    }

    [Fact]
    public async Task Miter_flanges_on_bad_edges_or_parameters_are_refused()
    {
        string doc = await SheetAsync("miter_bad");
        int features = await FeatureCountAsync(doc);
        var top = new EntityRef { Type = "edge", At = [0, 0, 15] };
        async Task Refused(MiterFlangeRequest q) => Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => Sm.MiterFlangeAsync(q))).Code);
        await Refused(new MiterFlangeRequest { Doc = doc, Edges = [top, new EntityRef { Type = "edge", At = [0, 0, -15] }], LengthMm = 10 }); // not a chain
        await Refused(new MiterFlangeRequest { Doc = doc, Edges = [top, new EntityRef { Type = "edge", At = [25, -2, 0] }], LengthMm = 10 }); // top and bottom
        await Refused(new MiterFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, -1, 15] }], LengthMm = 10 }); // across the thickness
        await Refused(new MiterFlangeRequest { Doc = doc, Edges = [top], LengthMm = 0 });
        await Refused(new MiterFlangeRequest { Doc = doc, Edges = [top], LengthMm = 10, AngleDeg = 180 });
        await Refused(new MiterFlangeRequest { Doc = doc, Edges = [top], LengthMm = 10, Position = "sideways" });
        await Refused(new MiterFlangeRequest { Doc = doc, Edges = [top], LengthMm = 10, GapMm = -1 });
        Assert.Equal(features, await FeatureCountAsync(doc));
        string plain = await BlockAsync("miter_plain");
        await Refused(new MiterFlangeRequest { Doc = plain, Edges = [new EntityRef { Type = "edge", At = [0, 20, 30] }], LengthMm = 10 });
    }

    [Fact]
    public async Task Hems_without_their_sizes_on_bad_edges_or_plain_parts_are_refused()
    {
        string doc = await SheetAsync("hem_bad");
        var edge = new EntityRef { Type = "edge", At = [25, 0, 0] };
        int features = await FeatureCountAsync(doc);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => Sm.HemAsync(new HemRequest { Doc = doc, Edges = [edge] }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => Sm.HemAsync(new HemRequest { Doc = doc, Edges = [edge], Type = "open", LengthMm = 5 }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => Sm.HemAsync(new HemRequest { Doc = doc, Edges = [edge], Type = "wavy", LengthMm = 5 }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => Sm.HemAsync(new HemRequest { Doc = doc, Edges = [edge], LengthMm = 5, RadiusMm = 1 }))).Code);
        // The edge across the thickness (along y at a corner) is not a sheet-face edge.
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Sm.HemAsync(new HemRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, -1, 15] }], LengthMm = 5 }))).Code);
        Assert.Equal(features, await FeatureCountAsync(doc));
        string plain = await BlockAsync("hem_plain");
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Sm.HemAsync(new HemRequest { Doc = plain, Edges = [new EntityRef { Type = "edge", At = [0, 20, 30] }], LengthMm = 5 }))).Code);
    }

    [Fact]
    public async Task Edge_flange_rejects_a_thickness_edge_a_plain_part_and_a_zero_length()
    {
        string doc = await SheetAsync("edge_flange_bad");
        int before = await FeatureCountAsync(doc);
        var across = await Assert.ThrowsAsync<SwException>(() =>
            Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, -1, 15] }], LengthMm = 20 }));
        Assert.Equal(ErrorCodes.InvalidArgument, across.Code);
        var zero = await Assert.ThrowsAsync<SwException>(() =>
            Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }], LengthMm = 0 }));
        Assert.Equal(ErrorCodes.InvalidArgument, zero.Code);
        Assert.Equal(before, await FeatureCountAsync(doc));
        string block = await BlockAsync("edge_flange_plain");
        var plain = await Assert.ThrowsAsync<SwException>(() =>
            Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = block, Edges = [new EntityRef { Type = "edge", At = [0, 20, 30] }], LengthMm = 20 }));
        Assert.Equal(ErrorCodes.InvalidArgument, plain.Code);
    }

    // ================================================================== model_review of the flat pattern

    [Fact]
    public async Task Review_says_whether_the_flat_pattern_builds_or_that_it_did_not_look()
    {
        // S179 (f): a cut that takes the bend's middle broke the flat pattern after model_review had passed: folded, SOLIDWORKS
        // builds no flat pattern and reads no error of it, so the review has to say it did not look.
        string doc = await SheetAsync("review_flat");
        await new PropertiesService(S).MaterialSetAsync(doc, "AISI 1020");
        await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [10, 0, -15], ToMm = [10, 0, 15] });
        string path = Path.Combine(Path.GetTempPath(), $"swmcp_flat_{Guid.NewGuid():N}.sldprt");
        var review = new ReviewService(S);
        async Task<ReviewIssue> FlatAsync(string severity)
        {
            var r = await review.ReviewAsync(doc);
            var i = Assert.Single(r.Issues, x => x.Kind == "flat_pattern");
            Assert.True(i.Severity == severity && i.Where.StartsWith("Flat-Pattern", StringComparison.Ordinal), $"{i.Severity} {i.Where}: {i.Message}");
            Assert.DoesNotContain(r.Issues, x => x.Where == i.Where && x != i);
            return i;
        }
        async Task<bool> DirtyAsync() => (await new DocumentService(S).ListAsync()).Documents.Single(d => d.Handle == doc).Dirty;
        try
        {
            await new DocumentService(S).SaveAsync(doc, "as", path, false);
            Assert.False(await DirtyAsync());
            double folded = await VolumeAsync(doc);
            Assert.Contains("not checked", (await FlatAsync("info")).Message);
            // A read: still folded, unchanged and not dirty.
            Assert.False(await DirtyAsync());
            Assert.Equal(folded, await VolumeAsync(doc), 1e-6);
            Assert.False((await Sm.FlattenAsync(doc, false)).Changed);

            await Sm.FlattenAsync(doc, true);
            var flat = await review.ReviewAsync(doc);
            Assert.Contains(flat.Checked, c => c.Contains("flat pattern") && c.Contains("builds"));
            Assert.DoesNotContain(flat.Issues, i => i.Kind == "flat_pattern");
            await Sm.FlattenAsync(doc, false);

            await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
            await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [9, -1], RadiusMm = 1.2 }]);
            await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = 10, Cut = true });
            Assert.Contains("not checked", (await FlatAsync("info")).Message);
            var ex = await Assert.ThrowsAsync<SwException>(() => Sm.FlattenAsync(doc, true));
            Assert.Equal(ErrorCodes.RebuildError, ex.Code);
            var bad = await FlatAsync("warning"); // the error the flattening left, until the next rebuild
            Assert.Contains("does not build", bad.Message);
        }
        finally
        {
            await new DocumentService(S).CloseAsync(doc, save: false, discard: true);
            File.Delete(path);
        }
    }

    // ================================================================== sheetmetal_flatten

    [Fact]
    public async Task Flatten_and_fold_switch_the_flat_pattern_and_report_the_blank()
    {
        // VERIFIED recipe (FlatPattern suppression).
        string doc = await SheetAsync("flatten");
        var flat = await Sm.FlattenAsync(doc, true);
        Assert.True(flat.Flat);
        Assert.False(flat.Previous);
        Assert.True(flat.Changed);
        Assert.Equal([50, 30], flat.FlatSizeMm!);
        Assert.Equal(2, flat.ThicknessMm!.Value, 1e-6);
        Assert.Equal(3000, flat.VolumeMm3, V);

        var folded = await Sm.FlattenAsync(doc, false);
        Assert.False(folded.Flat);
        Assert.True(folded.Changed);
        Assert.Null(folded.FlatSizeMm);
        var again = await Sm.FlattenAsync(doc, false);
        Assert.False(again.Changed); // idempotent
    }

    [Fact]
    public async Task Flatten_of_a_flanged_part_unfolds_the_flange()
    {
        // Needs the (experimental) edge flange: the flat blank is longer than the 50 mm plate.
        string doc = await SheetAsync("flatten_flange");
        await Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }], LengthMm = 20 });
        var flat = await Sm.FlattenAsync(doc, true);
        Assert.True(flat.Flat);
        Assert.InRange(flat.FlatSizeMm![0], 60, 72);
        Assert.Equal(30, flat.FlatSizeMm[1], 0.01);
        Assert.Equal(2, flat.ThicknessMm!.Value, 1e-6);
        var folded = await Sm.FlattenAsync(doc, false);
        Assert.True(folded.Box!.Max[1] > 10); // the flange stands up again
    }

    [Fact]
    public async Task Flatten_and_export_measure_a_tilted_flat_in_its_own_plane()
    {
        // S248: a 200 x 100 x 1.2 plate on a plane through the x axis, 30° up from the top plane. Its axis-aligned box is
        // 200 x 51.04 x 87.2, which read as a 200 x 87.2 blank, 51.04 thick.
        string doc = await NewPartAsync("flatten_tilted");
        double s = Math.Sin(Math.PI / 6), c = Math.Cos(Math.PI / 6);
        var plane = await new ReferenceService(S).PlaneAsync(new RefPlaneRequest
        {
            Doc = doc, Kind = "three_points", Points = [[0, 0, 0], [10, 0, 0], [0, 10 * s, 10 * c]], Name = "Tilted",
        });
        await Sk.StartAsync(doc, new EntityRef { Name = plane.Feature.Name }, false);
        double[] P(double a, double b) => [a, b * s, b * c];
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Closed = true, Points = [P(-100, -50), P(100, -50), P(100, 50), P(-100, 50)] }]);
        await Sk.FinishAsync(doc);
        var bf = await Sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 1.2, BendRadiusMm = 1 });
        Assert.Equal(24000, bf.Verified.VolumeDeltaMm3, 0.01);

        var flat = await Sm.FlattenAsync(doc, true);
        Assert.Equal(200, flat.FlatSizeMm![0], 0.001);
        Assert.Equal(100, flat.FlatSizeMm[1], 0.001);
        Assert.Equal(1.2, flat.ThicknessMm!.Value, 0.001);
        Assert.Contains(flat.Checks!, x => x.Contains("as thin as the sheet", StringComparison.Ordinal));

        await Sm.FlattenAsync(doc, false);
        await new DocumentService(S).SaveAsync(doc, "as", Path.Combine(_dir, "flatten_tilted.sldprt"), overwrite: false);
        var dxf = await Sm.ExportFlatAsync(doc, Path.Combine(_dir, "tilted_flat.dxf"), false, false);
        Assert.Equal(200, dxf.FlatSizeMm![0], 0.001);
        Assert.Equal(100, dxf.FlatSizeMm[1], 0.001);
        Assert.True(dxf.Details.Checks!.Any(x => x.Contains("= the flat blank", StringComparison.Ordinal)),
            $"DXF size {string.Join(" x ", dxf.Dxf?.Size ?? [])}, warnings: {string.Join(" | ", dxf.Warnings ?? [])}");
    }

    [Fact]
    public async Task Flatten_rejects_a_part_without_sheet_metal()
    {
        string block = await BlockAsync("flatten_plain");
        var ex = await Assert.ThrowsAsync<SwException>(() => Sm.FlattenAsync(block, true));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
    }

    /// <summary>S250: <paramref name="doc"/> saved, closed and opened again by the server read-only; its handle, file and the file's bytes.</summary>
    private async Task<(string Doc, string Path, byte[] File)> ReadOnlyAsync(string doc, string name)
    {
        var docs = new DocumentService(S);
        string path = (await docs.SaveAsync(doc, "as", Path.Combine(_dir, $"{name}.sldprt"), overwrite: false)).SavedTo!;
        await docs.CloseAsync(doc, save: false, discard: false);
        byte[] file = File.ReadAllBytes(path);
        var r = await new OpenService(S).OpenAsync(path, readOnly: true, null);
        Assert.Equal("readOnly", r.Document.Access);
        Track(r.Document.Handle);
        return (r.Document.Handle, path, file);
    }

    /// <summary>S250: closes without save or discard and without a word of lost changes; the file is the same byte for byte.</summary>
    private async Task ClosesQuietlyAsync((string Doc, string Path, byte[] File) ro)
    {
        var closed = await new DocumentService(S).CloseAsync(ro.Doc, save: false, discard: false);
        Assert.True(closed.DiscardedChanges is null && closed.Message!.StartsWith("Closed", StringComparison.Ordinal) &&
            !closed.Message.Contains("unsaved", StringComparison.Ordinal), $"{closed.DiscardedChanges} {closed.Message}");
        Assert.True(ro.File.AsSpan().SequenceEqual(File.ReadAllBytes(ro.Path)), "the file was written");
    }

    [Fact]
    public async Task Flatten_of_a_read_only_part_reports_the_flat_and_folds_it_back()
    {
        // S250: NOT_OWNED on a document this server opened read-only, so a check of the flat took an editable open or a copy.
        string doc = await SheetAsync("flatten_ro");
        await Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }], LengthMm = 20 });
        var want = await Sm.FlattenAsync(doc, true); // the oracle: the same part flattened while it may be edited, as ever
        Assert.True(want is { Flat: true, FoldedBack: null, BendLines: null, Message: null, Dirty: null });
        // Left flat, its bend lines are read by sketch_info.
        var tree = await Ins.FeatureListAsync(doc, true, 500, 0);
        string bends = tree.Features.SelectMany(f => f.Children ?? []).Single(c => c.StartsWith("Bend-Lines", StringComparison.Ordinal));
        double left = Assert.Single((await Ed.InfoAsync(doc, bends)).Segments).LengthMm!.Value;
        var folded = await Sm.FlattenAsync(doc, false);
        var ro = await ReadOnlyAsync(doc, "flatten_ro");

        var r = await Sm.FlattenAsync(ro.Doc, true);
        Assert.True(r is { Flat: false, Previous: false, Changed: false, FoldedBack: true }, $"flat {r.Flat}, foldedBack {r.FoldedBack}, changed {r.Changed}");
        Assert.Equal(want.FlatSizeMm!, r.FlatSizeMm!);
        Assert.Equal(want.ThicknessMm, r.ThicknessMm);
        AssertBox(r.FlatBox, want.Box!.Min, want.Box.Max);
        Assert.Equal(want.VolumeMm3, r.FlatVolumeMm3!.Value, V);
        var bend = Assert.Single(r.BendLines!);
        Assert.Equal(1, r.BendLineCount);
        Assert.Equal(left, bend.LengthMm, 0.001);
        Assert.Equal(30, bend.LengthMm, 0.001); // the flange's bend, across the 30 mm edge
        Assert.True(Math.Abs(bend.From[0] - bend.To[0]) < 1e-6 && bend.From[0] is > 20 and < 30, $"bend line x {bend.From[0]} to {bend.To[0]}");
        // The result says whose the box and volume are, and the part is folded for whoever measures it next.
        AssertBox(r.Box, folded.Box!.Min, folded.Box.Max);
        Assert.Equal(folded.VolumeMm3, r.VolumeMm3, V);
        Assert.Contains("folded back", r.Message);
        Assert.Contains("copy", r.Message);
        AssertBox((await Ins.ModelInfoAsync(ro.Doc)).Box, folded.Box.Min, folded.Box.Max);
        var listed = (await new DocumentService(S).ListAsync()).Documents.Single(d => d.Handle == ro.Doc);
        Assert.Equal(listed.Dirty, r.Dirty);
        Assert.True(!listed.Dirty || listed.DirtyOnlyFrom?.Contains("sheetmetal_flatten", StringComparison.Ordinal) == true, $"dirtyOnlyFrom {listed.DirtyOnlyFrom}");
        Assert.False((await Sm.FlattenAsync(ro.Doc, false)).Changed);

        // The flat's DXF needs no flattening, and no word of unsaved changes in it.
        var dxf = await Sm.ExportFlatAsync(ro.Doc, Path.Combine(_dir, "flatten_ro.dxf"), true, false);
        Assert.DoesNotContain(dxf.Warnings ?? [], w => w.Contains("unsaved changes", StringComparison.Ordinal));
        // Any other edit is refused, as before.
        var ex = await Assert.ThrowsAsync<SwException>(() => Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = ro.Doc, Edges = [new EntityRef { Type = "edge", At = [-25, 0, 0] }], LengthMm = 20 }));
        Assert.Equal(ErrorCodes.NotOwned, ex.Code);
        await ClosesQuietlyAsync(ro);
    }

    [Fact]
    public async Task Flatten_of_a_read_only_part_whose_flat_pattern_does_not_build_says_so_and_leaves_it_folded()
    {
        // S250: the cut of S179 (f) that takes the bend's middle.
        string doc = await SheetAsync("flatten_ro_bad");
        await Sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [10, 0, -15], ToMm = [10, 0, 15] });
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [9, -1], RadiusMm = 1.2 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = 10, Cut = true });
        double folded = await VolumeAsync(doc);
        var ro = await ReadOnlyAsync(doc, "flatten_ro_bad");
        var ex = await Assert.ThrowsAsync<SwException>(() => Sm.FlattenAsync(ro.Doc, true));
        Assert.True(ex.Code == ErrorCodes.RebuildError && ex.Message.Contains("Flat-Pattern", StringComparison.Ordinal), ex.ToAgentText());
        Assert.False((await Sm.FlattenAsync(ro.Doc, false)).Changed);
        Assert.Equal(folded, await VolumeAsync(ro.Doc), V);
        await ClosesQuietlyAsync(ro);
    }

    [Fact]
    public async Task Flatten_of_a_read_only_plate_with_no_bend_gives_no_bend_lines()
    {
        // S250: the blank's bounding box, the flat pattern's other sketch, is not taken for bend lines.
        var ro = await ReadOnlyAsync(await SheetAsync("flatten_ro_plate"), "flatten_ro_plate");
        var r = await Sm.FlattenAsync(ro.Doc, true);
        Assert.True(r is { FoldedBack: true, BendLineCount: 0, BendLines.Count: 0 }, $"foldedBack {r.FoldedBack}, {r.BendLineCount} bend line(s)");
        Assert.Equal([50, 30], r.FlatSizeMm!);
        await ClosesQuietlyAsync(ro);
    }

    [Fact]
    public async Task Flatten_of_a_read_only_part_saved_flat_leaves_it_flat()
    {
        // S250: only what the call unfolded is folded back; flat:false folds it for the session, its file as it was.
        string doc = await SheetAsync("flatten_ro_flat");
        await Sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }], LengthMm = 20 });
        await Sm.FlattenAsync(doc, true);
        var ro = await ReadOnlyAsync(doc, "flatten_ro_flat");
        var r = await Sm.FlattenAsync(ro.Doc, true);
        Assert.True(r is { Flat: true, Previous: true, Changed: false, FoldedBack: null }, $"flat {r.Flat}, foldedBack {r.FoldedBack}");
        Assert.NotNull(r.FlatSizeMm);
        var f = await Sm.FlattenAsync(ro.Doc, false);
        Assert.True(f is { Flat: false, Changed: true, FoldedBack: null }, $"flat {f.Flat}, changed {f.Changed}");
        Assert.True(f.Box!.Max[1] > 10);
        Assert.Contains("read-only", f.Message);
        await ClosesQuietlyAsync(ro);
    }

    // ================================================================== sheetmetal_export_flat

    [Fact]
    public async Task Export_flat_dxf_of_the_saved_plate_is_the_50x30_blank()
    {
        // VERIFIED recipe (ExportToDWG2, sheet-metal action, geometry + bend lines).
        string doc = await SavedSheetAsync("export_flat");
        var r = await Sm.ExportFlatAsync(doc, Path.Combine(_dir, "plate_flat.dxf"), true, false);
        var fi = new FileInfo(r.Path);
        Assert.True(fi.Exists);
        Assert.Equal(fi.Length, r.SizeBytes);
        Assert.Equal("dxf", r.Format);
        Assert.Equal("DXF", r.Details.Header);
        Assert.Contains(r.Details.Checks!, c => c.StartsWith("new file written by this call", StringComparison.Ordinal));
        Assert.Contains(r.Details.Checks!, c => c.Contains("= the flat blank"));
        var lines = File.ReadLines(r.Path).Select(l => l.Trim()).Where(l => l.Length > 0).Take(2).ToArray();
        Assert.Equal(["0", "SECTION"], lines);
        Assert.Equal([50, 30], r.Dxf!.Size!.OrderByDescending(x => x).Select(x => Math.Round(x, 3)).ToArray());
        Assert.Equal([50, 30], r.FlatSizeMm!);

        var again = await Sm.ExportFlatAsync(doc, Path.Combine(_dir, "plate_flat.dxf"), false, true);
        Assert.True(again.Replaced);
        Assert.Null(again.BackupPath); // this server wrote the old file
    }

    [Fact]
    public async Task Export_flat_dwg_has_a_dwg_header()
    {
        string doc = await SavedSheetAsync("export_flat_dwg");
        var r = await Sm.ExportFlatAsync(doc, Path.Combine(_dir, "plate_flat.dwg"), true, false);
        Assert.Equal("DWG", r.Details.Header);
        Assert.StartsWith("AC10", File.ReadAllText(r.Path)[..6]);
    }

    [Fact]
    public async Task Export_flat_refuses_an_unsaved_part_an_existing_file_and_other_formats()
    {
        string unsaved = await SheetAsync("export_flat_unsaved");
        var notSaved = await Assert.ThrowsAsync<SwException>(() => Sm.ExportFlatAsync(unsaved, Path.Combine(_dir, "unsaved.dxf"), true, false));
        Assert.Equal(ErrorCodes.Dirty, notSaved.Code);
        Assert.Contains("doc_save", notSaved.Hint);

        string doc = await SavedSheetAsync("export_flat_exists");
        string file = Path.Combine(_dir, "exists.dxf");
        File.WriteAllText(file, "not a dxf");
        var exists = await Assert.ThrowsAsync<SwException>(() => Sm.ExportFlatAsync(doc, file, true, false));
        Assert.Equal(ErrorCodes.IoError, exists.Code);
        Assert.Equal("not a dxf", File.ReadAllText(file)); // untouched
        var step = await Assert.ThrowsAsync<SwException>(() => Sm.ExportFlatAsync(doc, Path.Combine(_dir, "plate.step"), true, false));
        Assert.Equal(ErrorCodes.InvalidArgument, step.Code);

        string block = await BlockAsync("export_flat_plain");
        await new DocumentService(S).SaveAsync(block, "as", Path.Combine(_dir, "plain.sldprt"), overwrite: false);
        var plain = await Assert.ThrowsAsync<SwException>(() => Sm.ExportFlatAsync(block, Path.Combine(_dir, "plain.dxf"), true, false));
        Assert.Equal(ErrorCodes.InvalidArgument, plain.Code);
    }
}
