using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>Feature management, dimensions, rebuild, undo and units against a live SOLIDWORKS, with analytic oracles.</summary>
public class FeatureManagementLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double V = 1e-2; // mm³: planar oracles, and the quarter-circle of a fillet

    /// <summary>An r5 fillet on a convex 100 mm edge removes 100·(r² − πr²/4) = 536.5 mm³ (DESIGN §6.3).</summary>
    private static readonly double FilletDv = (25 - 25 * Math.PI / 4) * 100;

    private FeatureManagementService M => new(S);

    private sealed record Block(string Doc, string Extrude, string Sketch, string Depth);

    /// <summary>A 100 (x) × 20 (y) × 60 (z) block on the top plane: V = 120 000 mm³, one depth dimension of 20 mm.</summary>
    private async Task<Block> BlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        var st = await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(120000, r.Verified.VolumeDeltaMm3, 1e-3);
        var depth = r.Dimensions!.First(x => x.Unit == "mm" && Math.Abs(x.Value - 20) < 1e-6);
        return new Block(doc, r.Feature.Name, st.Sketch, depth.Name);
    }

    /// <summary>The r5 fillet on the block's convex top edge along x (y = 20, z = 30).</summary>
    private async Task<string> FilletAsync(string doc)
    {
        var r = await new FeatureService(S).FilletAsync(doc, [new EntityRef { At = [0, 20, 30] }], null, 5, true, null, false);
        Assert.Equal(-FilletDv, r.Verified.VolumeDeltaMm3, V);
        return r.Feature.Name;
    }

    private async Task<double> VolumeAsync(string doc) => (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3 ?? 0;

    // ------------------------------------------------------------------ feature_info

    [Fact]
    public async Task Feature_info_reads_the_extrude_and_fillet_definitions()
    {
        var b = await BlockAsync("fm_info");
        string fillet = await FilletAsync(b.Doc);

        var ex = await M.InfoAsync(b.Doc, b.Extrude);
        Assert.Contains(ex.Type, new[] { "Extrusion", "ICE", "Boss" });
        Assert.Null(ex.Error);
        Assert.Null(ex.Suppressed);
        Assert.Contains(b.Sketch, ex.Parents!);
        Assert.Contains(b.Sketch, ex.SubFeatures!);
        Assert.Contains(fillet, ex.Children!);
        Assert.Contains(ex.Dimensions!, x => x.Name == b.Depth && Math.Abs(x.Value - 20) < 1e-9 && x.Unit == "mm");
        var def = ex.Definition!;
        Assert.Equal("extrude", def.Kind);
        Assert.Equal("blind", def.EndCondition);
        Assert.Equal(20, def.DepthMm!.Value, 1e-6);
        Assert.Null(def.Cut);
        Assert.Null(def.DraftDeg);

        var fi = await M.InfoAsync(b.Doc, fillet);
        Assert.Equal("Fillet", fi.Type);
        Assert.Contains(b.Extrude, fi.Parents!);
        Assert.Equal("fillet", fi.Definition!.Kind);
        Assert.Equal(5, fi.Definition.RadiusMm!.Value, 1e-6);
        Assert.Equal(1, fi.Definition.EdgeCount); // read without AccessSelections (unverified that the count needs none)

        var top = await M.InfoAsync(b.Doc, "top"); // standard planes answer to front/top/right
        Assert.Equal("RefPlane", top.Type);
        Assert.Null(top.Definition);
    }

    [Fact]
    public async Task Feature_info_of_an_unknown_name_is_ENTITY_NOT_FOUND()
    {
        var b = await BlockAsync("fm_info_missing");
        var ex = await Assert.ThrowsAsync<SwException>(() => M.InfoAsync(b.Doc, "NoSuchFeature1"));
        Assert.Equal(ErrorCodes.EntityNotFound, ex.Code);
    }

    // ------------------------------------------------------------------ dimension_list

    [Fact]
    public async Task Dimension_list_returns_the_depth_in_mm_as_a_driving_dimension()
    {
        var b = await BlockAsync("fm_dimlist");
        var f = await M.DimensionListAsync(b.Doc, b.Extrude);
        var depth = Assert.Single(f.Dimensions, x => x.Name == b.Depth);
        Assert.Equal(20, depth.Value, 1e-9);
        Assert.Equal("mm", depth.Unit);
        Assert.Null(depth.Driven); // swDimensionDriving: checks the DrivenState reading that dimension_set relies on

        var all = await M.DimensionListAsync(b.Doc);
        Assert.Contains(all.Dimensions, x => x.Name == b.Depth);
        Assert.Equal(all.Dimensions.Count, all.Total);
        var sketch = await M.DimensionListAsync(b.Doc, sketch: b.Sketch);
        Assert.Equal(sketch.Dimensions.Count, sketch.Total);
    }

    [Fact]
    public async Task Dimension_list_gives_the_equation_of_a_dimension_it_drives_and_marks_only_a_reference_dimension_driven()
    {
        // S95: SOLIDWORKS reads a dimension an equation drives as driven, and the list said driven:true for it, the flag of a
        // reference dimension.
        var vs = Fx.VbaSession; // VBA makes the reference dimension: the API's DrivenState setter is the way a user does it
        string doc = await NewPartAsync("fm_dimlist_equation", vs);
        var sk = new SketchService(vs);
        var ed = new SketchEditService(vs);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var add = await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var sides = add.Entities[0].Sides!;
        string width = (await ed.DimensionAddAsync(doc, [new EntityRef { Name = sides["bottom"] }], "linear", valueMm: 100)).Dimension.Name;
        string height = (await ed.DimensionAddAsync(doc, [new EntityRef { Name = sides["left"] }], "vertical", valueMm: 60)).Dimension.Name;
        var vba = await new AutomationService(vs).VbaRunAsync(doc, $"Dim d As Object\nSet d = swDoc.Parameter(\"{height}\")\nEcho d.DrivenState\nd.DrivenState = 1\nEcho d.DrivenState", 20);
        Assert.Equal(["2", "1"], vba.Output); // driving (2), then driven (1)
        await sk.FinishAsync(doc);
        var p = new PropertiesService(vs);
        await p.EquationSetManyAsync(doc, [new EquationInput { Lhs = "W", Expression = "100mm" }, new EquationInput { Lhs = width, Expression = "\"W\"" }]);

        var list = (await new FeatureManagementService(vs).DimensionListAsync(doc)).Dimensions;
        var byEquation = Assert.Single(list, x => x.Name == width);
        Assert.Null(byEquation.Driven);
        Assert.Contains("\"W\"", byEquation.Equation);
        var reference = Assert.Single(list, x => x.Name == height);
        Assert.True(reference.Driven);
        Assert.Null(reference.Equation);
        Assert.Equal(60, reference.Value, 1e-9);
    }

    [Fact]
    public async Task Dimension_list_rejects_a_feature_passed_as_sketch_and_unknown_names()
    {
        var b = await BlockAsync("fm_dimlist_bad");
        var notSketch = await Assert.ThrowsAsync<SwException>(() => M.DimensionListAsync(b.Doc, sketch: b.Extrude));
        Assert.Equal(ErrorCodes.InvalidArgument, notSketch.Code);
        var missing = await Assert.ThrowsAsync<SwException>(() => M.DimensionListAsync(b.Doc, feature: "NoSuchFeature1"));
        Assert.Equal(ErrorCodes.EntityNotFound, missing.Code);
    }

    // ------------------------------------------------------------------ dimension_set

    [Fact]
    public async Task Dimension_set_changes_the_depth_and_the_volume()
    {
        var b = await BlockAsync("fm_dimset");
        var r = await M.DimensionSetAsync(b.Doc, [new DimensionValue { Name = b.Depth, Value = 30 }]);
        var c = Assert.Single(r.Changes);
        Assert.Equal(20, c.Previous, 1e-9);
        Assert.Equal(30, c.Value, 1e-9);
        Assert.Equal("mm", c.Unit);
        Assert.Equal("this", r.Configs);
        Assert.Equal(60000, r.VolumeDeltaMm3!.Value, 1e-3);
        Assert.Equal(180000, r.Model!.VolumeMm3, 1e-3);
        Assert.Equal([100, 30, 60], r.Model.Box!.Size);
        Assert.Equal(180000, await VolumeAsync(b.Doc), 1e-3);
    }

    [Fact]
    public async Task Dimension_set_refuses_bad_values_unknown_names_and_an_open_sketch()
    {
        var b = await BlockAsync("fm_dimset_bad");
        var missing = await Assert.ThrowsAsync<SwException>(() =>
            M.DimensionSetAsync(b.Doc, [new DimensionValue { Name = "D9@NoSuchFeature1", Value = 5 }]));
        Assert.Equal(ErrorCodes.EntityNotFound, missing.Code);
        var negative = await Assert.ThrowsAsync<SwException>(() => M.DimensionSetAsync(b.Doc, [new DimensionValue { Name = b.Depth, Value = -5 }]));
        Assert.Equal(ErrorCodes.InvalidArgument, negative.Code);

        // A dimension an equation drives: refused naming the equation and what it uses, with equation_set (S74).
        var p = new PropertiesService(S);
        await p.EquationSetManyAsync(b.Doc, [new EquationInput { Lhs = "DEPTH", Expression = "20mm" }, new EquationInput { Lhs = b.Depth, Expression = "\"DEPTH\"" }]);
        var byEquation = await Assert.ThrowsAsync<SwException>(() => M.DimensionSetAsync(b.Doc, [new DimensionValue { Name = b.Depth, Value = 30 }]));
        Assert.Equal(ErrorCodes.InvalidArgument, byEquation.Code);
        Assert.Contains("driven by the equation", byEquation.Message);
        Assert.Contains("\"DEPTH\"", byEquation.Message);
        Assert.Contains("equation_set: lhs 'DEPTH'", byEquation.Hint ?? "");
        await p.EquationDeleteManyAsync(b.Doc, [b.Depth, "DEPTH"]);

        var sk = new SketchService(S);
        await sk.StartAsync(b.Doc, new EntityRef { Name = "front" }, false);
        var open = await Assert.ThrowsAsync<SwException>(() => M.DimensionSetAsync(b.Doc, [new DimensionValue { Name = b.Depth, Value = 30 }]));
        Assert.Equal(ErrorCodes.SketchState, open.Code);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 5 }]);
        await sk.FinishAsync(b.Doc);
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3); // nothing changed
    }

    // ------------------------------------------------------------------ dimension_tolerance_set

    [Fact]
    public async Task Tolerances_read_back_and_fits_follow_the_ISO_tables()
    {
        var b = await BlockAsync("fm_tol");
        Task<DimensionToleranceResult> Set(ToleranceRequest q) => M.DimensionToleranceSetAsync(b.Doc, [q]);

        var bi = await Set(new ToleranceRequest { Name = b.Depth, Type = "bilateral", Upper = 0.1, Lower = -0.05 });
        var c = Assert.Single(bi.Changes);
        Assert.Equal("none", c.Previous.Type);
        Assert.Equal(("bilateral", 0.1, -0.05), (c.Tolerance.Type, c.Tolerance.Upper!.Value, c.Tolerance.Lower!.Value));
        Assert.Equal([19.95, 20.1], c.Limits!);
        var listed = Assert.Single((await M.DimensionListAsync(b.Doc, b.Extrude)).Dimensions, x => x.Name == b.Depth);
        Assert.Equal("bilateral", listed.Tolerance!.Type);

        var sym = Assert.Single((await Set(new ToleranceRequest { Name = b.Depth, Type = "symmetric", Upper = 0.2 })).Changes);
        Assert.Equal([19.8, 20.2], sym.Limits!);
        Assert.Equal("bilateral", sym.Previous.Type);
        var lim = Assert.Single((await Set(new ToleranceRequest { Name = b.Depth, Type = "limit", Upper = 0.3, Lower = 0.1 })).Changes);
        Assert.Equal([20.1, 20.3], lim.Limits!);
        Assert.Equal("basic", Assert.Single((await Set(new ToleranceRequest { Name = b.Depth, Type = "basic" })).Changes).Tolerance.Type);

        // ISO 286 for 18..30 mm: H7 = 0 / +0.021, g6 = -0.020 / -0.007 (SOLIDWORKS computes them from the class).
        var h7 = Assert.Single((await Set(new ToleranceRequest { Name = b.Depth, Type = "fit_with_tolerance", Hole = "H7" })).Changes);
        Assert.Equal("H7", h7.Tolerance.Hole);
        Assert.Equal(0.021, h7.Tolerance.Upper!.Value, 1e-9);
        Assert.Equal(0, h7.Tolerance.Lower!.Value, 1e-9);
        var g6 = Assert.Single((await Set(new ToleranceRequest { Name = b.Depth, Type = "fit_tolerance_only", Shaft = "g6" })).Changes);
        Assert.Equal(-0.007, g6.Tolerance.Upper!.Value, 1e-9);
        Assert.Equal(-0.020, g6.Tolerance.Lower!.Value, 1e-9);
        var fit = Assert.Single((await Set(new ToleranceRequest { Name = b.Depth, Type = "fit", Hole = "H7", Shaft = "g6" })).Changes);
        Assert.Equal(("H7", "g6"), (fit.Tolerance.Hole, fit.Tolerance.Shaft));

        // A rebuild keeps it; none clears it; the geometry never changes.
        await M.RebuildAsync(b.Doc, force: true);
        Assert.Equal("fit", Assert.Single((await M.DimensionListAsync(b.Doc, b.Extrude)).Dimensions, x => x.Name == b.Depth).Tolerance!.Type);
        Assert.Equal("none", Assert.Single((await Set(new ToleranceRequest { Name = b.Depth, Type = "none" })).Changes).Tolerance.Type);
        Assert.Null(Assert.Single((await M.DimensionListAsync(b.Doc, b.Extrude)).Dimensions, x => x.Name == b.Depth).Tolerance);
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3);
    }

    [Fact]
    public async Task Tolerances_refuse_unknown_dimensions_and_bad_entries_before_changing_anything()
    {
        var b = await BlockAsync("fm_tol_bad");
        var missing = await Assert.ThrowsAsync<SwException>(() =>
            M.DimensionToleranceSetAsync(b.Doc, [new ToleranceRequest { Name = b.Depth, Type = "basic" }, new ToleranceRequest { Name = "D9@NoSuchFeature1", Type = "basic" }]));
        Assert.Equal(ErrorCodes.EntityNotFound, missing.Code);
        var bad = await Assert.ThrowsAsync<SwException>(() =>
            M.DimensionToleranceSetAsync(b.Doc, [new ToleranceRequest { Name = b.Depth, Type = "bilateral", Upper = -0.1, Lower = 0.1 }]));
        Assert.Equal(ErrorCodes.InvalidArgument, bad.Code);
        Assert.Null(Assert.Single((await M.DimensionListAsync(b.Doc, b.Extrude)).Dimensions, x => x.Name == b.Depth).Tolerance);
    }

    [Fact]
    public async Task Dimension_set_restores_the_value_when_a_feature_breaks()
    {
        // Not with a fillet radius: SOLIDWORKS lets a fillet overflow its faces (r50 and even r1000 next to the 20 mm front
        // face rebuild without an error, VERIFIED live). A shell thicker than the part does fail.
        var b = await BlockAsync("fm_dimset_break");
        var shell = await new PartFeatureService(S).ShellAsync(new ShellRequest { Doc = b.Doc, RemoveFaces = [new EntityRef { At = [0, 20, 0] }], ThicknessMm = 2 });
        double v0 = await VolumeAsync(b.Doc);
        var t = (await M.DimensionListAsync(b.Doc, shell.Feature.Name)).Dimensions.Single(x => x.Unit == "mm");
        Assert.Equal(2, t.Value, 1e-9);
        var ex = await Assert.ThrowsAsync<SwException>(() => M.DimensionSetAsync(b.Doc, [new DimensionValue { Name = t.Name, Value = 40 }]));
        Assert.Contains(ex.Code, new[] { ErrorCodes.RebuildError, ErrorCodes.VerifyFailed, ErrorCodes.InvalidArgument });
        Assert.Equal(2, (await M.DimensionListAsync(b.Doc, shell.Feature.Name)).Dimensions.Single(x => x.Name == t.Name).Value, 1e-9);
        Assert.Equal(v0, await VolumeAsync(b.Doc), V);
        Assert.Empty((await M.RebuildAsync(b.Doc)).Errors);
    }

    [Fact]
    public async Task Sketch_finish_names_a_feature_the_redrawn_sketch_left_with_a_rebuild_warning()
    {
        // S93: the block's sketch redrawn so one of a fillet's two edges goes (its corner chamfered). The close rebuilds the
        // model and the fillet loses that edge; sketch_finish named nothing, only model_review showed it.
        var b = await BlockAsync("fm_redraw_warn");
        var fs = new FeatureService(S);
        var f = await fs.FilletAsync(b.Doc, [new EntityRef { At = [50, 10, 30] }, new EntityRef { At = [-50, 10, 30] }], null, 5, false, null, false);
        string fillet = f.Feature.Name;
        var sk = new SketchService(S);
        var ed = new SketchEditService(S);
        await ed.EditAsync(b.Doc, b.Sketch);
        await ed.ChamferAsync(b.Doc, null, [50, 0, 30], "equal", 10);
        var r = await sk.FinishAsync(b.Doc);
        var line = Assert.Single(r.Warnings ?? [], w => w.Contains("rebuild"));
        Assert.Equal($"'{fillet}' now has rebuild warning 13 (swFeatureErrorFilletNoEdge).", line);

        // A redraw that leaves every feature whole names nothing.
        await ed.EditAsync(b.Doc, b.Sketch);
        var clean = await sk.FinishAsync(b.Doc);
        Assert.DoesNotContain(clean.Warnings ?? [], w => w.Contains("rebuild"));
    }

    [Fact]
    public async Task Sketch_finish_names_each_dimension_once_and_counts_segments_as_sketch_edit_does()
    {
        // S123: the block's sketch reopened and one corner chamfered 10 (the sketch chamfer makes the one dimension).
        // sketch_finish listed it twice, and read 5 segments where sketch_edit's reopen read 7 (the rectangle's two
        // construction diagonals, counted by one tool and not the other).
        var b = await BlockAsync("fm_finish_count");
        var sk = new SketchService(S);
        var ed = new SketchEditService(S);
        await ed.EditAsync(b.Doc, b.Sketch);
        await ed.ChamferAsync(b.Doc, null, [50, 0, 30], "equal", 10);
        var r = await sk.FinishAsync(b.Doc);
        var listed = (await M.DimensionListAsync(b.Doc, b.Sketch)).Dimensions.Select(x => x.Name).ToList();
        var names = r.Dimensions!.Select(x => x.Name).ToList();
        Assert.Equal(names.Distinct(StringComparer.OrdinalIgnoreCase).Count(), names.Count);
        Assert.Equal(listed.Order(), names.Order());

        var again = await ed.EditAsync(b.Doc, b.Sketch);
        Assert.Equal(r.Segments, again.Segments);
        var second = await sk.FinishAsync(b.Doc);
        Assert.Equal(r.Segments, second.Segments);
        Assert.Equal(second.Dimensions!.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count(), second.Dimensions!.Count);
    }

    // ------------------------------------------------------------------ feature_delete

    [Fact]
    public async Task Feature_delete_of_a_fillet_restores_the_volume()
    {
        var b = await BlockAsync("fm_delete");
        string fillet = await FilletAsync(b.Doc);
        var r = await M.DeleteAsync(b.Doc, [fillet]);
        var row = Assert.Single(r.Removed);
        Assert.Equal(fillet, row.Name);
        Assert.Equal("requested", row.Why);
        Assert.Equal(FilletDv, r.VolumeDeltaMm3!.Value, V);
        Assert.Equal(120000, r.Model!.VolumeMm3, 1e-3);
        Assert.Null((await M.InfoAsync(b.Doc, b.Extrude)).Children);
    }

    [Fact]
    public async Task Feature_delete_refuses_a_parent_with_children_and_the_dry_run_matches_the_delete()
    {
        var b = await BlockAsync("fm_delete_parent");
        string fillet = await FilletAsync(b.Doc);
        var refused = await Assert.ThrowsAsync<SwException>(() => M.DeleteAsync(b.Doc, [b.Extrude]));
        Assert.Equal(ErrorCodes.InvalidArgument, refused.Code);
        Assert.Contains(fillet, refused.Message);

        var dry = await M.DeleteAsync(b.Doc, [b.Extrude], deleteChildren: true, deleteAbsorbed: true, dryRun: true);
        Assert.True(dry.DryRun);
        Assert.Equal(new[] { b.Extrude, fillet, b.Sketch }.Order(), dry.Removed.Select(x => x.Name).Order());
        Assert.Equal(120000 - FilletDv, await VolumeAsync(b.Doc), V); // the dry run changed nothing

        var r = await M.DeleteAsync(b.Doc, [b.Extrude], deleteChildren: true, deleteAbsorbed: true);
        Assert.Equal(dry.Removed.Select(x => (x.Name, x.Why)).Order(), r.Removed.Select(x => (x.Name, x.Why)).Order());
        Assert.Equal(0, r.Model!.Bodies);
        Assert.Equal(-(120000 - FilletDv), r.VolumeDeltaMm3!.Value, V);
    }

    [Fact]
    public async Task Feature_delete_with_children_lists_a_child_s_sketch_without_a_warning()
    {
        // A Hole Wizard hole in the block's top face: a child of the extrude, with sketches of its own that are not all
        // children of the extrude. Deleted with its parent, they go with the hole whatever deleteAbsorbed says: each is
        // listed with its why, and none is a warning (there was one per sketch, "which was not planned").
        var b = await BlockAsync("fm_delete_child_sketch");
        var hole = await new PartFeatureService(S).HoleAsync(new HoleRequest { Doc = b.Doc, Points = [[0, 20, 0]], Type = "drill", DiameterMm = 6, End = "blind", DepthMm = 5 });

        // S31: the dry run listed the hole's sketches under keptAbsorbed; the delete then removed them. They must agree.
        var dry = await M.DeleteAsync(b.Doc, [b.Extrude], deleteChildren: true, dryRun: true);
        var r = await M.DeleteAsync(b.Doc, [b.Extrude], deleteChildren: true);
        Assert.Equal(r.Removed.Select(x => (x.Name, x.Why)).Order(), dry.Removed.Select(x => (x.Name, x.Why)).Order());
        Assert.Equal(r.KeptAbsorbed, dry.KeptAbsorbed);
        Assert.Equal("requested", r.Removed.Single(x => x.Name == b.Extrude).Why);
        Assert.StartsWith("child of", r.Removed.Single(x => x.Name == hole.Feature.Name).Why);
        Assert.Contains(r.Removed, x => x.Why == $"absorbed by {hole.Feature.Name}");
        Assert.DoesNotContain(r.Removed, x => x.Why == "also removed");
        Assert.Null(r.Warnings);
        Assert.Equal(new[] { b.Sketch }, r.KeptAbsorbed!); // the requested feature's own sketch stays, as asked
    }

    [Fact]
    public async Task Feature_delete_of_a_plane_its_boss_and_the_boss_s_mirror_removes_all_three_or_nothing()
    {
        // S64 (d): a boss sketched on a plane of its own, mirrored about the right plane. Deleting the boss, its plane and
        // the mirror in one call failed VERIFY_FAILED, "'<boss>' still exist after the delete (removed: '<plane>',
        // '<mirror>')": a failure that had changed the model. And the dry run of the boss and the plane listed the mirror
        // under dependents without saying the real call would refuse.
        var b = await BlockAsync("fm_delete_plane_boss_mirror");
        var plane = await new ReferenceService(S).PlaneAsync(new RefPlaneRequest { Doc = b.Doc, Kind = "offset", Base = new EntityRef { Name = "front" }, OffsetMm = 30 });
        var sk = new SketchService(S);
        await sk.StartAsync(b.Doc, new EntityRef { Name = plane.Feature.Name }, false);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "rectangle", Corners = [[20, 0, 30], [40, 20, 30]] }]);
        var boss = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, DepthMm = 10 });
        Assert.Equal(4000, boss.Verified.VolumeDeltaMm3, V);
        var mirror = await new PartFeatureService(S).MirrorAsync(new MirrorRequest { Doc = b.Doc, Features = [boss.Feature.Name], Plane = new EntityRef { Name = "right" } });
        Assert.Equal(4000, mirror.Verified.VolumeDeltaMm3, V);

        async Task Unchanged()
        {
            var names = (await new InspectService(S).FeatureListAsync(b.Doc, false, 500, 0)).Features.Select(f => f.Name).ToList();
            Assert.Contains(plane.Feature.Name, names);
            Assert.Contains(boss.Feature.Name, names);
            Assert.Contains(mirror.Feature.Name, names);
            Assert.Equal(128000, await VolumeAsync(b.Doc), 1e-3);
        }

        // Without the mirror: the dry run says the call would refuse, and the call refuses before removing anything.
        string[] two = [boss.Feature.Name, plane.Feature.Name];
        var dry = await M.DeleteAsync(b.Doc, two, deleteAbsorbed: true, dryRun: true);
        Assert.Equal(new[] { mirror.Feature.Name }, dry.Dependents!);
        Assert.Contains(dry.Warnings ?? [], w => w.Contains("would refuse") && w.Contains("deleteChildren") && w.Contains(mirror.Feature.Name));
        var refused = await Assert.ThrowsAsync<SwException>(() => M.DeleteAsync(b.Doc, two, deleteAbsorbed: true));
        Assert.Equal(ErrorCodes.InvalidArgument, refused.Code);
        await Unchanged();

        // All three but the boss's sketch kept: it can't stay on a plane that goes, so a dependent, refused the same way.
        string[] three = [boss.Feature.Name, plane.Feature.Name, mirror.Feature.Name];
        var keep = await M.DeleteAsync(b.Doc, three, dryRun: true);
        Assert.Contains(keep.Warnings ?? [], w => w.Contains("would refuse") && w.Contains("deleteAbsorbed"));
        var kept = await Assert.ThrowsAsync<SwException>(() => M.DeleteAsync(b.Doc, three));
        Assert.Equal(ErrorCodes.InvalidArgument, kept.Code);
        await Unchanged();

        // All three with their sketch: no deleteChildren needed, every child is in the list; the dry run matches.
        var dry3 = await M.DeleteAsync(b.Doc, three, deleteAbsorbed: true, dryRun: true);
        Assert.Null(dry3.Dependents);
        Assert.Null(dry3.Warnings);
        var r = await M.DeleteAsync(b.Doc, three, deleteAbsorbed: true);
        Assert.Equal(dry3.Removed.Select(x => (x.Name, x.Why)).Order(), r.Removed.Select(x => (x.Name, x.Why)).Order());
        Assert.Equal(4, r.Removed.Count); // the three and the boss's sketch
        Assert.Null(r.Warnings);
        Assert.Equal(-8000, r.VolumeDeltaMm3!.Value, V);
        Assert.Equal(120000, r.Model!.VolumeMm3, 1e-3);
    }

    [Fact]
    public async Task Feature_delete_of_a_feature_with_its_child_in_the_same_list_removes_both()
    {
        // S64 (d): a parent and its child named together need no deleteChildren; both go, as the dry run says.
        var b = await BlockAsync("fm_delete_parent_and_child");
        string fillet = await FilletAsync(b.Doc);
        var dry = await M.DeleteAsync(b.Doc, [b.Extrude, fillet], dryRun: true);
        Assert.Null(dry.Warnings);
        var r = await M.DeleteAsync(b.Doc, [b.Extrude, fillet]);
        Assert.Equal(dry.Removed.Select(x => (x.Name, x.Why)).Order(), r.Removed.Select(x => (x.Name, x.Why)).Order());
        Assert.Equal(new[] { b.Extrude, fillet }.Order(), r.Removed.Select(x => x.Name).Order());
        Assert.Equal(new[] { b.Sketch }, r.KeptAbsorbed!);
        Assert.Equal(0, r.Model!.Bodies);
    }

    [Fact]
    public async Task Feature_delete_of_a_sketch_another_feature_uses_refuses_before_removing_anything()
    {
        // S64 (d): with deleteAbsorbed the extrude's sketch goes too, and a second extrude made from that sketch, a body of
        // its own (not the extrude's child), is the sketch's: a dependent, refused (and said by the dry run) before
        // anything is removed.
        var b = await BlockAsync("fm_delete_shared_sketch");
        var second = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, Sketch = b.Sketch, DepthMm = 5, Direction = "reverse", Merge = false });
        Assert.Equal(30000, second.Verified.VolumeDeltaMm3, V);
        var dry = await M.DeleteAsync(b.Doc, [b.Extrude], deleteAbsorbed: true, dryRun: true);
        Assert.Equal(new[] { second.Feature.Name }, dry.Dependents!);
        Assert.Contains(dry.Warnings ?? [], w => w.Contains("would refuse"));
        var ex = await Assert.ThrowsAsync<SwException>(() => M.DeleteAsync(b.Doc, [b.Extrude], deleteAbsorbed: true));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.Contains(second.Feature.Name, ex.Message);
        Assert.Equal(150000, await VolumeAsync(b.Doc), 1e-3);
        // Both extrudes and their sketch in one call: every child is in the list, so all three go.
        var both = await M.DeleteAsync(b.Doc, [b.Extrude, second.Feature.Name], deleteAbsorbed: true, dryRun: true);
        Assert.Null(both.Warnings);
        var r = await M.DeleteAsync(b.Doc, [b.Extrude, second.Feature.Name], deleteAbsorbed: true);
        Assert.Equal(both.Removed.Select(x => (x.Name, x.Why)).Order(), r.Removed.Select(x => (x.Name, x.Why)).Order());
        Assert.Contains(r.Removed, x => x.Name == b.Sketch); // and the sketch's copy the second extrude holds ("Sketch1<2>")
        Assert.Null(r.Warnings);
        Assert.Equal(0, r.Model!.Bodies);
    }

    [Fact]
    public async Task Feature_delete_keeps_the_absorbed_sketch_by_default()
    {
        var b = await BlockAsync("fm_delete_keep");
        var r = await M.DeleteAsync(b.Doc, [b.Extrude]);
        Assert.Equal(b.Extrude, Assert.Single(r.Removed).Name);
        Assert.Equal(new[] { b.Sketch }, r.KeptAbsorbed!);
        Assert.Equal("ProfileFeature", (await M.InfoAsync(b.Doc, b.Sketch)).Type);
        Assert.Equal(0, r.Model!.Bodies);
    }

    [Fact]
    public async Task Feature_delete_lists_the_equations_on_the_dimensions_that_go()
    {
        // S54 (a): the delete left the depth's equation behind, reported only as "'Equations' now has rebuild error 51",
        // and the dry run did not list it. Kept by default, listed and warned about.
        var b = await BlockAsync("fm_delete_equations");
        var p = new PropertiesService(S);
        await p.EquationSetAsync(b.Doc, b.Depth, "20mm");
        var dry = await M.DeleteAsync(b.Doc, [b.Extrude], dryRun: true);
        Assert.Contains(b.Depth, Assert.Single(dry.Equations!), StringComparison.OrdinalIgnoreCase);
        Assert.Null(dry.EquationsDeleted);
        Assert.Contains(dry.Warnings ?? [], w => w.Contains(b.Depth, StringComparison.OrdinalIgnoreCase) && w.Contains("deleteEquations"));
        var r = await M.DeleteAsync(b.Doc, [b.Extrude]);
        Assert.Equal(dry.Equations, r.Equations);
        Assert.Null(r.EquationsDeleted);
        Assert.Contains(r.Warnings ?? [], w => w.Contains(b.Depth, StringComparison.OrdinalIgnoreCase) && w.Contains("deleteEquations"));
        Assert.Single((await p.EquationListAsync(b.Doc)).Equations);
    }

    [Fact]
    public async Task Feature_delete_with_deleteEquations_removes_them_and_leaves_no_rebuild_error()
    {
        var b = await BlockAsync("fm_delete_equations_too");
        var p = new PropertiesService(S);
        await p.EquationSetAsync(b.Doc, b.Depth, "20mm");
        var dry = await M.DeleteAsync(b.Doc, [b.Extrude], dryRun: true, deleteEquations: true);
        Assert.True(dry.EquationsDeleted);
        Assert.Single((await p.EquationListAsync(b.Doc)).Equations); // the dry run changed nothing
        var r = await M.DeleteAsync(b.Doc, [b.Extrude], deleteEquations: true);
        Assert.True(r.EquationsDeleted);
        Assert.Contains(b.Depth, Assert.Single(r.Equations!), StringComparison.OrdinalIgnoreCase);
        Assert.Null(r.Warnings); // no "'Equations' now has rebuild error 51", nothing kept
        Assert.Empty((await p.EquationListAsync(b.Doc)).Equations);
    }

    /// <summary>A finished sketch with one rectangle, its width and height dimensioned and each driven by an equation.</summary>
    private async Task<string> DrivenRectangleAsync(string doc, EntityRef on, double width, double height)
    {
        var sk = new SketchService(S);
        var ed = new SketchEditService(S);
        var st = await sk.StartAsync(doc, on, false);
        var sides = (await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = width, HeightMm = height }])).Entities[0].Sides!;
        var w = await ed.DimensionAddAsync(doc, [new EntityRef { Name = sides["bottom"] }], "linear", valueMm: width);
        var h = await ed.DimensionAddAsync(doc, [new EntityRef { Name = sides["left"] }], "vertical", valueMm: height);
        await sk.FinishAsync(doc);
        await new PropertiesService(S).EquationSetManyAsync(doc,
            [new EquationInput { Lhs = w.Dimension.Name, Expression = $"{width}mm" }, new EquationInput { Lhs = h.Dimension.Name, Expression = $"{height}mm" }]);
        return st.Sketch;
    }

    private static IEnumerable<(string, string)> Rows(FeatureDeleteResult r) => r.Removed.Select(x => (x.Name, x.Why)).Order();

    [Fact]
    public async Task Feature_delete_of_a_boss_and_a_through_cut_in_it_takes_both_sketches_and_their_equations_as_the_dry_run_says()
    {
        // S215: the cut goes with its parent, the boss, and SOLIDWORKS left the cut's sketch, drawn on a plane that stays, with
        // the equations on it: "'Sketch2' (absorbed by Cut-Extrude1) was expected to go but is still in the model".
        string doc = await NewPartAsync("fm_delete_boss_and_cut");
        var fs = new FeatureService(S);
        string outer = await DrivenRectangleAsync(doc, new EntityRef { Name = "top" }, 100, 60);
        string boss = (await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 })).Feature.Name;
        string inner = await DrivenRectangleAsync(doc, new EntityRef { Name = "top" }, 10, 8);
        string cut = (await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all", Direction = "+y" })).Feature.Name;
        Assert.Equal(118400, await VolumeAsync(doc), V);

        var dry = await M.DeleteAsync(doc, [boss, cut], deleteAbsorbed: true, dryRun: true, deleteEquations: true);
        Assert.Equal(new[] { boss, cut, outer, inner }.Order(), dry.Removed.Select(x => x.Name).Order());
        Assert.Equal(4, dry.Equations!.Count);
        var r = await M.DeleteAsync(doc, [boss, cut], deleteAbsorbed: true, deleteEquations: true);
        Assert.Null(r.Warnings);
        Assert.Equal(Rows(dry), Rows(r));
        Assert.Equal(dry.Equations.Order(), r.Equations!.Order());
        Assert.True(r.EquationsDeleted);
        Assert.Null(r.KeptEquations);
        Assert.Empty((await new PropertiesService(S).EquationListAsync(doc)).Equations);
        await Assert.ThrowsAsync<SwException>(() => M.InfoAsync(doc, inner));
    }

    [Fact]
    public async Task Feature_delete_in_two_passes_is_one_undo_step()
    {
        // S215: the cut's sketch goes in a second pass; doc_undo of one step brings back both features and both sketches.
        var b = await BlockAsync("fm_delete_two_passes_undo");
        var sk = new SketchService(S);
        string inner = (await sk.StartAsync(b.Doc, new EntityRef { Name = "top" }, false)).Sketch;
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 10, HeightMm = 8 }]);
        string cut = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, Cut = true, End = "through_all", Direction = "+y" })).Feature.Name;
        var r = await M.DeleteAsync(b.Doc, [b.Extrude, cut], deleteAbsorbed: true);
        Assert.Null(r.Warnings);
        Assert.Equal(new[] { b.Extrude, b.Sketch, cut, inner }.Order(), r.Removed.Select(x => x.Name).Order());
        var u = await M.UndoAsync(b.Doc);
        Assert.Equal(new[] { b.Extrude, b.Sketch, cut, inner }.Order(), u.Restored!.Order());
        Assert.Equal(118400, u.Model!.VolumeMm3, V);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Undo_of_a_feature_delete_of_dimensions_that_equations_drive_brings_all_back(bool deleteEquations)
    {
        // S304: the write's start looks up the dimension of each equation, and those COM objects were released after the delete:
        // SOLIDWORKS freed the deleted dimensions its undo then brought back. Without the release before the delete doc_undo
        // ends SOLIDWORKS here.
        string doc = await NewPartAsync("fm_undo_delete_driven");
        var fs = new FeatureService(S);
        string outer = await DrivenRectangleAsync(doc, new EntityRef { Name = "top" }, 100, 60);
        string boss = (await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 })).Feature.Name;
        string inner = await DrivenRectangleAsync(doc, new EntityRef { Name = "top" }, 10, 8);
        string cut = (await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all", Direction = "+y" })).Feature.Name;
        var dims = (await M.DimensionListAsync(doc)).Dimensions.Select(x => (x.Name, x.Value)).Order().ToList();

        await M.DeleteAsync(doc, [boss, cut], deleteAbsorbed: true, deleteEquations: deleteEquations);
        var u = await M.UndoAsync(doc);
        Assert.Equal(new[] { boss, outer, cut, inner }.Order(), u.Restored!.Order());
        Assert.Equal(118400, u.Model!.VolumeMm3, V);
        Assert.Equal(dims, (await M.DimensionListAsync(doc)).Dimensions.Select(x => (x.Name, x.Value)).Order());
        // The equations are back and drive them.
        var p = new PropertiesService(S);
        Assert.Equal(4, (await p.EquationListAsync(doc)).Equations.Count);
        await p.EquationSetAsync(doc, $"D1@{outer}", "90mm");
        Assert.Equal(90 * 60 * 20 - 1600, await VolumeAsync(doc), V);
    }

    [Fact]
    public async Task Undo_of_a_feature_delete_after_feature_info_read_its_dimensions_brings_them_back()
    {
        // S304: no equation here. A short read leaves the dimensions' COM objects to the next call, which released them after
        // its delete: doc_undo, or the first read of a dimension after it, failed with RPC_E_SERVERFAULT.
        var b = await BlockAsync("fm_undo_delete_read");
        var sk = new SketchService(S);
        string inner = (await sk.StartAsync(b.Doc, new EntityRef { At = [0, 20, 0] }, false)).Sketch;
        var sides = (await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 10, HeightMm = 8 }])).Entities[0].Sides!;
        await new SketchEditService(S).DimensionAddAsync(b.Doc, [new EntityRef { Name = sides["bottom"] }], "linear", valueMm: 10);
        await new SketchEditService(S).DimensionAddAsync(b.Doc, [new EntityRef { Name = sides["left"] }], "vertical", valueMm: 8);
        string cut = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, Cut = true, End = "through_all" })).Feature.Name;
        foreach (string s in new[] { b.Extrude, b.Sketch, cut, inner }) await M.InfoAsync(b.Doc, s);

        await M.DeleteAsync(b.Doc, [b.Extrude, cut], deleteAbsorbed: true);
        var u = await M.UndoAsync(b.Doc);
        Assert.Equal(new[] { b.Extrude, b.Sketch, cut, inner }.Order(), u.Restored!.Order());
        Assert.Equal(118400, u.Model!.VolumeMm3, V);
        Assert.Equal([20, 10, 8], (await M.DimensionListAsync(b.Doc)).Dimensions.Select(x => x.Value).OrderDescending());
    }

    [Fact]
    public async Task Feature_delete_that_leaves_a_feature_asked_for_puts_back_what_went()
    {
        // S215: SOLIDWORKS deletes the cut and leaves the edge flange's bend, no feature of its own; the call failed with the cut
        // gone and its equations left. Nothing goes now, as for any other failed feature call.
        string doc = await NewPartAsync("fm_delete_put_back");
        var sm = new SheetMetalService(S);
        await DrivenRectangleAsync(doc, new EntityRef { Name = "top" }, 50, 30);
        await sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
        var flange = await sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }], LengthMm = 20 });
        string bend = (await M.InfoAsync(doc, flange.Feature.Name)).SubFeatures!.Single(n => n.StartsWith("EdgeBend", StringComparison.Ordinal));
        string sketch = await DrivenRectangleAsync(doc, new EntityRef { Name = "top" }, 10, 8);
        string cut = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all_both" })).Feature.Name;
        double volume = await VolumeAsync(doc);

        var ex = await Assert.ThrowsAsync<SwException>(() => M.DeleteAsync(doc, [cut, bend], deleteAbsorbed: true, deleteEquations: true));
        Assert.Equal(ErrorCodes.VerifyFailed, ex.Code);
        Assert.Contains($"'{bend}' still exists after the delete", ex.Message);
        Assert.Contains("nothing is deleted", ex.Message);
        Assert.Contains(sketch, (await M.InfoAsync(doc, cut)).SubFeatures!);
        Assert.Equal(volume, await VolumeAsync(doc), V);
        Assert.Equal(4, (await new PropertiesService(S).EquationListAsync(doc)).Equations.Count);
        Assert.Equal(8, (await M.DimensionListAsync(doc, sketch: sketch)).Dimensions.Single(x => x.Name.StartsWith("D2@", StringComparison.Ordinal)).Value, 1e-9);

        // Without the bend the cut goes.
        var r = await M.DeleteAsync(doc, [cut], deleteAbsorbed: true, deleteEquations: true);
        Assert.Equal(new[] { cut, sketch }.Order(), r.Removed.Select(x => x.Name).Order());
        Assert.Equal(160, r.VolumeDeltaMm3!.Value, V);
        Assert.Equal(2, (await new PropertiesService(S).EquationListAsync(doc)).Equations.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Feature_delete_of_a_sheet_metal_part_s_features_names_all_that_went(bool sheetNamed)
    {
        // S215: once a flange is added, IFeatureManager.GetFeatures gives another Sheet-Metal feature than the tree's, so the
        // one asked for counted as left, with no name: "'?' still exist after the delete", with everything gone. Not named in the
        // call, it went unsaid.
        string doc = await NewPartAsync("fm_delete_sheet");
        var sm = new SheetMetalService(S);
        string profile = await DrivenRectangleAsync(doc, new EntityRef { Name = "top" }, 50, 30);
        var b = await sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 1 });
        await sm.EdgeFlangeAsync(new EdgeFlangeRequest { Doc = doc, Edges = [new EntityRef { Type = "edge", At = [25, 0, 0] }], LengthMm = 20 });
        var list = (await new InspectService(S).FeatureListAsync(doc, false, 500, 0)).Features;
        string sheet = list.Single(f => f.Type == "SheetMetal").Name;
        string flat = list.Single(f => f.Type == "FlatPattern").Name;
        string[] names = sheetNamed ? [sheet, b.Feature.Name, flat] : [b.Feature.Name];

        var dry = await M.DeleteAsync(doc, names, deleteChildren: true, deleteAbsorbed: true, dryRun: true, deleteEquations: true);
        var r = await M.DeleteAsync(doc, names, deleteChildren: true, deleteAbsorbed: true, deleteEquations: true);
        Assert.Null(r.Warnings);
        Assert.Superset(new HashSet<string> { sheet, b.Feature.Name, flat, profile }, r.Removed.Select(x => x.Name).ToHashSet());
        Assert.Equal(Rows(dry), Rows(r).Where(x => x.Item2 != "also removed")); // the body's cut list item goes with it
        Assert.Equal(0, r.Model!.Bodies);
        Assert.Empty((await new PropertiesService(S).EquationListAsync(doc)).Equations);
    }

    [Fact]
    public async Task A_name_that_picks_up_a_deleted_feature_s_equations_warns()
    {
        // S54 (c): a new feature given a deleted one's name, or a feature renamed to it, takes over its equations unsaid.
        var b = await BlockAsync("fm_equation_pickup");
        var p = new PropertiesService(S);
        var fs = new FeatureService(S);
        await p.EquationSetAsync(b.Doc, b.Depth, "20mm");
        await M.DeleteAsync(b.Doc, [b.Extrude]);
        var named = await fs.ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, Sketch = b.Sketch, DepthMm = 10, Name = b.Extrude });
        Assert.Equal(b.Extrude, named.Feature.Name);
        Assert.Contains(named.Warnings ?? [], w => w.Contains(b.Depth, StringComparison.OrdinalIgnoreCase) && w.Contains("bind by name"));

        await M.DeleteAsync(b.Doc, [b.Extrude]);
        var other = await fs.ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, Sketch = b.Sketch, DepthMm = 10, Name = "Plate" });
        Assert.DoesNotContain(other.Warnings ?? [], w => w.Contains("bind by name")); // another name binds nothing
        var renamed = await M.RenameAsync(b.Doc, "Plate", b.Extrude);
        Assert.Contains(renamed.Warnings ?? [], w => w.Contains(b.Depth, StringComparison.OrdinalIgnoreCase) && w.Contains("bind by name"));
        Assert.Null((await M.RenameAsync(b.Doc, b.Extrude, "Plate")).Warnings); // renamed away: nothing new is bound
    }

    // ------------------------------------------------------------------ feature_suppress_set

    [Fact]
    public async Task Suppress_and_unsuppress_round_trip_with_previous_states()
    {
        var b = await BlockAsync("fm_suppress");
        string fillet = await FilletAsync(b.Doc);

        var s = await M.SuppressAsync(b.Doc, [fillet], true);
        var row = Assert.Single(s.Features);
        Assert.False(row.Previous);
        Assert.True(row.Suppressed);
        Assert.Equal("this", s.Configs);
        Assert.Equal(FilletDv, s.VolumeDeltaMm3!.Value, V);
        Assert.True((await M.InfoAsync(b.Doc, fillet)).Suppressed);

        var u = await M.SuppressAsync(b.Doc, [fillet], false);
        Assert.True(Assert.Single(u.Features).Previous);
        Assert.False(u.Features[0].Suppressed);
        Assert.Equal(-FilletDv, u.VolumeDeltaMm3!.Value, V);

        // A suppressed parent takes its dependent along; both come back in one call (parents first).
        var p = await M.SuppressAsync(b.Doc, [b.Extrude], true);
        Assert.Contains(fillet, p.AlsoChanged!);
        Assert.Equal(0, p.Model!.VolumeMm3, 1e-3);
        await M.SuppressAsync(b.Doc, [b.Extrude, fillet], false);
        Assert.Equal(120000 - FilletDv, await VolumeAsync(b.Doc), V);
    }

    [Fact]
    public async Task Suppress_refuses_system_features_and_unknown_configs()
    {
        var b = await BlockAsync("fm_suppress_bad");
        var origin = await Assert.ThrowsAsync<SwException>(() => M.SuppressAsync(b.Doc, ["Origin"], true));
        Assert.Equal(ErrorCodes.InvalidArgument, origin.Code);
        var cfg = await Assert.ThrowsAsync<SwException>(() => M.SuppressAsync(b.Doc, [b.Extrude], true, "Default"));
        Assert.Equal(ErrorCodes.InvalidArgument, cfg.Code);
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3);
    }

    // ------------------------------------------------------------------ feature_rename

    [Fact]
    public async Task Rename_reads_back_and_renames_the_dimensions()
    {
        var b = await BlockAsync("fm_rename");
        var r = await M.RenameAsync(b.Doc, b.Extrude, "Plate");
        Assert.Equal(b.Extrude, r.Previous);
        Assert.Equal("Plate", r.Name);
        var depth = Assert.Single(r.Dimensions!, x => x.Name.EndsWith("@Plate", StringComparison.Ordinal));
        Assert.Equal(20, depth.Value, 1e-9);
        var set = await M.DimensionSetAsync(b.Doc, [new DimensionValue { Name = depth.Name, Value = 25 }]);
        Assert.Equal(150000, set.Model!.VolumeMm3, 1e-3);
        Assert.Equal("Plate", (await M.InfoAsync(b.Doc, "plate")).Name); // names resolve ignoring case
    }

    [Fact]
    public async Task Rename_refuses_names_in_use_and_names_with_at()
    {
        var b = await BlockAsync("fm_rename_bad");
        var used = await Assert.ThrowsAsync<SwException>(() => M.RenameAsync(b.Doc, b.Extrude, b.Sketch));
        Assert.Equal(ErrorCodes.InvalidArgument, used.Code);
        var at = await Assert.ThrowsAsync<SwException>(() => M.RenameAsync(b.Doc, b.Extrude, "a@b"));
        Assert.Equal(ErrorCodes.InvalidArgument, at.Code);
        Assert.Equal(b.Extrude, (await M.InfoAsync(b.Doc, b.Extrude)).Name);
    }

    [Fact]
    public async Task Several_renames_go_in_one_call_and_two_names_swap()
    {
        // S149 (a): one rename a call; about 15 calls of a session went on names.
        var b = await BlockAsync("fm_rename_many");
        string fillet = await FilletAsync(b.Doc);
        var p = new PropertiesService(S);
        await p.EquationSetAsync(b.Doc, b.Depth, "20mm");
        var r = await M.RenameManyAsync(b.Doc, [Ren(b.Sketch, "Outline"), Ren(b.Extrude, "Plate"), Ren(fillet, "Round")]);
        Assert.Equal(new[] { (b.Sketch, "Outline"), (b.Extrude, "Plate"), (fillet, "Round") }, r.Renamed!.Select(x => (x.Previous, x.Name)));
        Assert.Contains(r.Renamed![1].Dimensions!, x => x.Name.EndsWith("@Plate", StringComparison.Ordinal));
        Assert.Null(r.Warnings);
        Assert.Contains("@Plate", Assert.Single((await p.EquationListAsync(b.Doc)).Equations).Lhs);

        // Each takes the other's name: the dimensions and the equation go with their feature, not with the name.
        var swap = await M.RenameManyAsync(b.Doc, [Ren("Plate", "Round"), Ren("Round", "plate")]);
        Assert.Equal(new[] { ("Plate", "Round"), ("Round", "plate") }, swap.Renamed!.Select(x => (x.Previous, x.Name)));
        Assert.Null(swap.Warnings);
        var equation = Assert.Single((await p.EquationListAsync(b.Doc)).Equations);
        Assert.Contains("@Round", equation.Lhs);
        Assert.Equal("Extrusion", (await M.InfoAsync(b.Doc, "Round")).Type); // the extrude, not the fillet
        Assert.Equal(120000 - FilletDv, await VolumeAsync(b.Doc), V);
    }

    [Fact]
    public async Task One_bad_entry_of_renames_refuses_them_all()
    {
        var b = await BlockAsync("fm_rename_many_bad");
        async Task Refused(string code, string[] named, params FeatureRenameInput[] renames)
        {
            var ex = await Assert.ThrowsAsync<SwException>(() => M.RenameManyAsync(b.Doc, renames));
            Assert.Equal(code, ex.Code);
            Assert.All(named, n => Assert.Contains(n, ex.Message));
            Assert.Equal(b.Sketch, (await M.InfoAsync(b.Doc, b.Sketch)).Name);
            Assert.Equal(b.Extrude, (await M.InfoAsync(b.Doc, b.Extrude)).Name);
        }
        var first = Ren(b.Sketch, "Outline");
        await Refused(ErrorCodes.EntityNotFound, ["Nope"], first, Ren("Nope", "X"));
        await Refused(ErrorCodes.InvalidArgument, ["Front Plane"], first, Ren(b.Extrude, "Front Plane"));
        await Refused(ErrorCodes.InvalidArgument, ["renames[1]", "@"], first, Ren(b.Extrude, "a@b"));
        await Refused(ErrorCodes.InvalidArgument, [b.Extrude], first, Ren(b.Extrude, "X"), Ren(b.Extrude.ToLowerInvariant(), "Y"));
        await Refused(ErrorCodes.InvalidArgument, ["same"], Ren(b.Sketch, "Same"), Ren(b.Extrude, "same"));
    }

    private static FeatureRenameInput Ren(string name, string to) => new() { Name = name, To = to };

    // ------------------------------------------------------------------ feature_reorder

    /// <summary>A block x 0..100, y 0..20, z -30..30, its body mirrored about the right plane and joined: x -100..100, 240 000 mm³.</summary>
    private async Task<(string Doc, string Block, string Mirror)> MirroredBlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[0, 0, -30], [100, 0, 30]] }]);
        var block = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        var mirror = await new PartFeatureService(S).MirrorAsync(new MirrorRequest
        {
            Doc = doc, Bodies = [block.Feature.Name], Merge = true, Plane = new EntityRef { Name = "right" },
        });
        Assert.Equal(240000, mirror.Model.VolumeMm3, 1e-3);
        return (doc, block.Feature.Name, mirror.Feature.Name);
    }

    /// <summary>A 10 x 10 pocket, 5 deep (500 mm³), sketched on the face at <paramref name="face"/> from one corner to the other.</summary>
    private static async Task<string> PocketAsync(SwSession s, string doc, double[] face, double[] from, double[] to)
    {
        var sk = new SketchService(s);
        await sk.StartAsync(doc, new EntityRef { At = face }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [from, to] }]);
        var cut = await new FeatureService(s).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Cut = true });
        Assert.Equal(-500, cut.Verified.VolumeDeltaMm3, V);
        return cut.Feature.Name;
    }

    /// <summary>The extrudes, cuts, fillets and mirrors in tree order.</summary>
    private static async Task<List<string>> HistoryAsync(SwSession s, string doc) =>
        (await new InspectService(s).FeatureListAsync(doc, false, 500, 0)).Features
        .Where(f => f.Type is "Extrusion" or "ICE" or "Boss" or "Cut" or "Fillet" or "MirrorSolid").Select(f => f.Name).ToList();

    [Fact]
    public async Task Reorder_of_a_cut_before_a_body_mirror_makes_the_mirror_take_it()
    {
        // S182: the cut came after the part's one mirror and had to go before it, so the mirror takes it.
        var (doc, block, mirror) = await MirroredBlockAsync("fm_reorder");
        string cut = await PocketAsync(S, doc, [50, 20, 0], [45, 20, -5], [55, 20, 5]);
        Assert.Equal(new[] { block, mirror, cut }, await HistoryAsync(S, doc));

        var r = await M.ReorderAsync(doc, cut, before: mirror);
        Assert.Equal(cut, r.Feature);
        Assert.Equal($"after {block}", r.Place);
        Assert.Equal(mirror, r.Next);
        Assert.Equal($"after {mirror}", r.Previous);
        Assert.Equal(-500, r.VolumeDeltaMm3!.Value, V); // the mirror's copy of the pocket
        Assert.Equal(239000, r.Model!.VolumeMm3, V);
        Assert.Null(r.FeatureErrors);
        Assert.Null(r.Warnings);
        Assert.Equal(new[] { block, cut, mirror }, await HistoryAsync(S, doc));

        // Already there, named from the other side: nothing changes.
        var same = await M.ReorderAsync(doc, cut, after: block);
        Assert.True(same.Unchanged);
        Assert.Equal(0, same.VolumeDeltaMm3!.Value, V);

        // A move leaves no undo step: doc_undo would take the cut away instead.
        var undo = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(doc));
        Assert.Equal(ErrorCodes.NotSupported, undo.Code);

        // One order for every configuration, but only the active one is read.
        await new PropertiesService(S).ConfigAddAsync(doc, "Second", activate: false);
        var back = await M.ReorderAsync(doc, cut, after: mirror);
        Assert.Null(back.Next);
        Assert.Contains("every configuration", Assert.Single(back.Warnings!));
        Assert.Equal(500, back.VolumeDeltaMm3!.Value, V);
        Assert.Equal(new[] { block, mirror, cut }, await HistoryAsync(S, doc));
    }

    [Fact]
    public async Task Reorder_that_a_parent_or_child_stands_in_the_way_of_is_refused_naming_it()
    {
        // S182: the cut's sketch lies on a face the mirror made (x = -100), so it can't go before the mirror.
        var (doc, block, mirror) = await MirroredBlockAsync("fm_reorder_refused");
        string cut = await PocketAsync(S, doc, [-100, 10, 0], [-100, 5, -5], [-100, 15, 5]);
        string sketch = (await M.InfoAsync(doc, cut)).SubFeatures![0];
        async Task Unchanged()
        {
            Assert.Equal(new[] { block, mirror, cut }, await HistoryAsync(S, doc));
            Assert.Equal(239500, await VolumeAsync(doc), V);
        }

        var ex = await Assert.ThrowsAsync<SwException>(() => M.ReorderAsync(doc, cut, before: mirror));
        Assert.Equal(ErrorCodes.FeatureFailed, ex.Code);
        Assert.Contains($"'{cut}' depends on '{mirror}' (through '{sketch}')", ex.Message);
        await Unchanged();

        var child = await Assert.ThrowsAsync<SwException>(() => M.ReorderAsync(doc, mirror, after: cut));
        Assert.Equal(ErrorCodes.FeatureFailed, child.Code);
        Assert.Contains($"'{cut}' depends on '{mirror}'", child.Message);
        await Unchanged();
    }

    [Fact]
    public async Task Reorder_that_breaks_a_feature_is_moved_back()
    {
        // S182: a notch along the fillet's edge, moved before the fillet, takes the edge away. SOLIDWORKS makes the move and
        // answers false.
        var b = await BlockAsync("fm_reorder_breaks");
        string fillet = await FilletAsync(b.Doc);
        var sk = new SketchService(S);
        await sk.StartAsync(b.Doc, new EntityRef { At = [50, 5, 0] }, false);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "rectangle", Corners = [[50, 10, 20], [50, 25, 35]] }]);
        var notch = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, End = "through_all", Cut = true });
        Assert.Equal(110000, notch.Model.VolumeMm3, V);

        var ex = await Assert.ThrowsAsync<SwException>(() => M.ReorderAsync(b.Doc, notch.Feature.Name, before: fillet));
        Assert.Equal(ErrorCodes.RebuildError, ex.Code);
        Assert.Contains($"{fillet}: ", ex.Message);
        Assert.Contains("moved back", ex.Message);
        Assert.Equal(new[] { b.Extrude, fillet, notch.Feature.Name }, await HistoryAsync(S, b.Doc));
        Assert.Null((await M.InfoAsync(b.Doc, fillet)).Error);
        Assert.Equal(110000, await VolumeAsync(b.Doc), V);
    }

    [Fact]
    public async Task Reorder_goes_into_the_target_s_folder_and_refuses_what_has_no_place_in_the_history()
    {
        var vs = Fx.VbaSession; // VBA makes the folder: no tool does
        var m = new FeatureManagementService(vs);
        string doc = await NewPartAsync("fm_reorder_folder", vs);
        var sk = new SketchService(vs);
        string sketch = (await sk.StartAsync(doc, new EntityRef { Name = "top" }, false)).Sketch;
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        string block = (await new FeatureService(vs).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 })).Feature.Name;
        string one = await PocketAsync(vs, doc, [0, 20, 20], [-40, 20, -5], [-30, 20, 5]);
        string two = await PocketAsync(vs, doc, [0, 20, 20], [-5, 20, -5], [5, 20, 5]);
        string three = await PocketAsync(vs, doc, [0, 20, 20], [30, 20, -5], [40, 20, 5]);
        await new AutomationService(vs).VbaRunAsync(doc,
            $"swDoc.Extension.SelectByID2 \"{two}\", \"BODYFEATURE\", 0, 0, 0, False, 0, Nothing, 0\nDim f As Object\n" +
            "Set f = swDoc.FeatureManager.InsertFeatureTreeFolder2(2)\nf.Name = \"Pockets\"", 20);

        var r = await m.ReorderAsync(doc, three, after: two);
        Assert.True(r.Unchanged); // the order is that already, with the folder's end between them
        r = await m.ReorderAsync(doc, one, after: two);
        Assert.Equal($"after {two}", r.Place);
        Assert.Equal(three, r.Next);
        Assert.Equal("Pockets", r.Folder);
        r = await m.ReorderAsync(doc, one, before: two);
        Assert.Equal("Pockets", r.Folder);
        Assert.Equal(new[] { block, one, two, three }, await HistoryAsync(vs, doc));
        r = await m.ReorderAsync(doc, two, after: three);
        Assert.Null(r.Folder);
        Assert.Null(r.Next);
        Assert.Equal(new[] { block, one, three, two }, await HistoryAsync(vs, doc));

        async Task Refused(string text, string feature, string? before = null, string? after = null)
        {
            var ex = await Assert.ThrowsAsync<SwException>(() => m.ReorderAsync(doc, feature, before, after));
            Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
            Assert.Contains(text, ex.Message + " " + ex.Hint);
        }
        await Refused("is a folder", "Pockets", after: three);
        await Refused("is a folder", three, before: "Pockets");
        await Refused($"part of '{block}'", sketch, after: three);
        await Refused($"part of '{block}'", three, after: sketch);
        await Refused("system feature", three, after: "Top Plane");
        await Refused("system feature", "Top Plane", after: three);
        await Refused("either 'before' or 'after'", three);
        await Refused("either 'before' or 'after'", three, one, two);
        await Refused("itself", three, before: three);
        Assert.Equal(new[] { block, one, three, two }, await HistoryAsync(vs, doc));

        // With the bar up, what a move does to the features below it can't be checked.
        await m.RollbackAsync(doc, one);
        var bar = await Assert.ThrowsAsync<SwException>(() => m.ReorderAsync(doc, three, before: one));
        Assert.Contains("feature_rollback {to:'end'}", bar.Hint);
        await m.RollbackAsync(doc, "end");
    }

    [Fact]
    public async Task Reorder_takes_parts_only()
    {
        string asm = (await new DocumentService(S).NewAsync("assembly", "mmgs", null, $"fm_reorder_asm_{Guid.NewGuid().ToString("N")[..6]}")).Document.Handle;
        Track(asm);
        var ex = await Assert.ThrowsAsync<SwException>(() => M.ReorderAsync(asm, "One", before: "Two"));
        Assert.Equal(ErrorCodes.WrongDocType, ex.Code);
    }

    // ------------------------------------------------------------------ feature_rollback

    [Fact]
    public async Task Rollback_to_the_extrude_hides_the_fillet_and_end_restores_it()
    {
        var b = await BlockAsync("fm_rollback");
        string fillet = await FilletAsync(b.Doc);

        var r = await M.RollbackAsync(b.Doc, b.Extrude);
        Assert.Equal($"after {b.Extrude}", r.Bar);
        Assert.Equal(new[] { fillet }, r.RolledBack!);
        Assert.Equal(FilletDv, r.VolumeDeltaMm3!.Value, V);
        Assert.Equal(120000, r.Model!.VolumeMm3, 1e-3);
        Assert.Contains(r.Warnings!, w => w.Contains("rollback bar"));
        Assert.True((await M.InfoAsync(b.Doc, fillet)).RolledBack);

        var named = await M.RollbackAsync(b.Doc, fillet, before: true); // the same position, named from below
        Assert.Equal(new[] { fillet }, named.RolledBack!);

        var end = await M.RollbackAsync(b.Doc, "end");
        Assert.Equal("end", end.Bar);
        Assert.Null(end.RolledBack);
        Assert.Null(end.FeatureErrors);
        Assert.Null(end.Warnings);
        Assert.Equal(120000 - FilletDv, end.Model!.VolumeMm3, V);
    }

    /// <summary>
    /// S67: the bar before a sketched feature goes before the sketch it absorbs too, which the history lists just
    /// before it; the check expected that sketch active. Renamed or not, the only feature or not.
    /// </summary>
    [Fact]
    public async Task Rollback_before_the_only_extrude_rolls_it_and_its_sketch_back()
    {
        var b = await BlockAsync("fm_rollback_only");
        var r = await M.RollbackAsync(b.Doc, b.Extrude, before: true);
        Assert.Equal($"before {b.Extrude}", r.Bar);
        Assert.Equal(new[] { b.Sketch, b.Extrude }, r.RolledBack!);
        Assert.Equal(-120000, r.VolumeDeltaMm3!.Value, 1e-3);
        Assert.True((await M.InfoAsync(b.Doc, b.Extrude)).RolledBack);
        var end = await M.RollbackAsync(b.Doc, "end");
        Assert.Null(end.RolledBack);
        Assert.Equal(120000, end.Model!.VolumeMm3, 1e-3);
    }

    [Fact]
    public async Task Rollback_before_the_only_extrude_renamed_rolls_it_back()
    {
        var b = await BlockAsync("fm_rollback_only_ren");
        await M.RenameAsync(b.Doc, b.Extrude, "Plate");
        var r = await M.RollbackAsync(b.Doc, "Plate", before: true);
        Assert.Equal("before Plate", r.Bar);
        Assert.Equal(new[] { b.Sketch, "Plate" }, r.RolledBack!);
        Assert.Equal(-120000, r.VolumeDeltaMm3!.Value, 1e-3);
        var end = await M.RollbackAsync(b.Doc, "end");
        Assert.Equal(120000, end.Model!.VolumeMm3, 1e-3);
    }

    [Fact]
    public async Task Rollback_before_a_second_extrude_keeps_the_first_and_its_sketch()
    {
        var b = await BlockAsync("fm_rollback_second");
        var sk = new SketchService(S);
        var st = await sk.StartAsync(b.Doc, new EntityRef { At = [0, 20, 0] }, false);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 10, HeightMm = 10 }]);
        var boss = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, DepthMm = 5 });
        Assert.Equal(500, boss.Verified.VolumeDeltaMm3, 1e-3);

        var r = await M.RollbackAsync(b.Doc, boss.Feature.Name, before: true);
        Assert.Equal(new[] { st.Sketch, boss.Feature.Name }, r.RolledBack!);
        Assert.Equal(-500, r.VolumeDeltaMm3!.Value, 1e-3);
        Assert.Null((await M.InfoAsync(b.Doc, b.Extrude)).RolledBack);
        await M.RollbackAsync(b.Doc, "end");
    }

    private static EntityRef BlockTop => new() { At = [40, 20, 20], Type = "face" };

    /// <summary>
    /// A cut 5 deep of two circles (r4) in the block's top, its sketch holding the face's outline as construction lines: a
    /// notch cut into the block before it gives that loop four regular segments more, and the cut fails with error 51 (S303 a).
    /// </summary>
    private async Task<string> CutOnTheTopsOutlineAsync(string doc)
    {
        var (sk, ed) = (new SketchService(S), new SketchEditService(S));
        await sk.StartAsync(doc, BlockTop, false);
        var c = await ed.ConvertAsync(doc, [BlockTop]);
        await ed.ConstructionSetAsync(doc, c.Created!.Select(x => new EntityRef { Name = x.Name }).ToArray(), true);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [-30, 0], RadiusMm = 4 }, new SketchEntity { Kind = "circle", Center = [30, 0], RadiusMm = 4 }]);
        var cut = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Cut = true });
        Assert.Equal(-2 * Math.PI * 16 * 5, cut.Verified.VolumeDeltaMm3, V);
        return cut.Feature.Name;
    }

    /// <summary>A 20 x 10 notch through the block's edge at z = -30, made at the rollback bar: -4000 mm³.</summary>
    private async Task<string> NotchAsync(string doc)
    {
        var sk = new SketchService(S);
        await sk.StartAsync(doc, BlockTop, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-10, 20], [10, 40]] }]);
        var notch = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "through_all", Cut = true });
        Assert.Equal(-4000, notch.Verified.VolumeDeltaMm3, V);
        return notch.Feature.Name;
    }

    /// <summary>
    /// S312: the bar moved forward over a cut that fails now returned ok with no warning, the volume without that cut. A cut
    /// that failed already before the bar moved is told as that, and one that is rolled back is not told.
    /// </summary>
    [Fact]
    public async Task Rollback_to_the_end_names_a_feature_that_fails_on_the_way_forward()
    {
        var b = await BlockAsync("fm_rollback_fails");
        string cut = await CutOnTheTopsOutlineAsync(b.Doc);
        var back = await M.RollbackAsync(b.Doc, b.Extrude);
        Assert.Contains("rollback bar", Assert.Single(back.Warnings!));
        Assert.Null(back.FeatureErrors);
        string notch = await NotchAsync(b.Doc);

        var end = await M.RollbackAsync(b.Doc, "end");
        Assert.Equal(116000, end.Model!.VolumeMm3, V); // without the cut
        Assert.Equal(0, end.VolumeDeltaMm3!.Value, V);
        Assert.Contains($"'{cut}' now has rebuild error 51", Assert.Single(end.Warnings ?? []));
        var e = Assert.Single(end.FeatureErrors!);
        Assert.Equal((cut, 51, (bool?)null), (e.Feature, e.Code, e.Warning));
        Assert.Contains("gained 4 segments", e.Contour);

        // Rolled back again, the cut keeps its error code but is in no figure of the result.
        var again = await M.RollbackAsync(b.Doc, b.Extrude);
        Assert.Contains("rollback bar", Assert.Single(again.Warnings!));
        Assert.Null(again.FeatureErrors);

        // It failed before the bar moved: told, not as new.
        var known = await M.RollbackAsync(b.Doc, "end");
        string w = Assert.Single(known.Warnings ?? []);
        Assert.Contains("before this move", w);
        Assert.Contains(cut, w);
        Assert.Equal(cut, Assert.Single(known.FeatureErrors!).Feature);

        // Its cause gone while it is rolled back: nothing to tell.
        await M.RollbackAsync(b.Doc, notch);
        await M.DeleteAsync(b.Doc, [notch]);
        var sound = await M.RollbackAsync(b.Doc, "end");
        Assert.Null(sound.Warnings);
        Assert.Null(sound.FeatureErrors);
        Assert.Equal(120000 - 2 * Math.PI * 16 * 5, sound.Model!.VolumeMm3, V);
    }

    [Fact]
    public async Task Rollback_to_a_later_feature_names_one_that_fails_on_the_way_there()
    {
        var b = await BlockAsync("fm_rollback_fails_mid");
        string cut = await CutOnTheTopsOutlineAsync(b.Doc);
        string fillet = await FilletAsync(b.Doc);
        await M.RollbackAsync(b.Doc, b.Extrude);
        await NotchAsync(b.Doc);

        var mid = await M.RollbackAsync(b.Doc, cut);
        Assert.Equal(new[] { fillet }, mid.RolledBack!);
        Assert.Contains(mid.Warnings!, w => w.Contains($"'{cut}' now has rebuild error 51"));
        Assert.DoesNotContain(mid.Warnings!, w => w.Contains("before this move"));
        Assert.Equal(cut, Assert.Single(mid.FeatureErrors!).Feature);

        // On to the end: the fillet builds, and the cut above the bar failed before this move.
        var end = await M.RollbackAsync(b.Doc, "end");
        Assert.Equal(-FilletDv, end.VolumeDeltaMm3!.Value, V);
        Assert.Contains("before this move", Assert.Single(end.Warnings ?? []));
        Assert.Equal(cut, Assert.Single(end.FeatureErrors!).Feature);
    }

    [Fact]
    public async Task Rollback_refuses_unknown_features_and_before_end()
    {
        var b = await BlockAsync("fm_rollback_bad");
        var missing = await Assert.ThrowsAsync<SwException>(() => M.RollbackAsync(b.Doc, "NoSuchFeature1"));
        Assert.Equal(ErrorCodes.EntityNotFound, missing.Code);
        var beforeEnd = await Assert.ThrowsAsync<SwException>(() => M.RollbackAsync(b.Doc, "end", before: true));
        Assert.Equal(ErrorCodes.InvalidArgument, beforeEnd.Code);
    }

    // ------------------------------------------------------------------ doc_rebuild

    [Fact]
    public async Task Rebuild_of_a_clean_part_reports_no_errors()
    {
        var b = await BlockAsync("fm_rebuild");
        var r = await M.RebuildAsync(b.Doc);
        Assert.True(r.Rebuilt);
        Assert.Empty(r.Errors);
        Assert.Null(r.FeatureWarnings);
        Assert.Null(r.Forced);
        Assert.Equal(120000, r.Model!.VolumeMm3, 1e-3);
        var forced = await M.RebuildAsync(b.Doc, force: true);
        Assert.True(forced.Forced);
        Assert.Empty(forced.Errors);
        Assert.Null(forced.FeatureWarnings);
        Assert.Equal(120000, forced.Model!.VolumeMm3, 1e-3);
    }

    [Fact]
    public async Task Rebuild_refuses_while_a_sketch_is_open()
    {
        var b = await BlockAsync("fm_rebuild_sketch");
        var sk = new SketchService(S);
        await sk.StartAsync(b.Doc, new EntityRef { Name = "front" }, false);
        var ex = await Assert.ThrowsAsync<SwException>(() => M.RebuildAsync(b.Doc));
        Assert.Equal(ErrorCodes.SketchState, ex.Code);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 5 }]);
        await sk.FinishAsync(b.Doc);
    }

    [Fact]
    public async Task The_servers_own_failed_kept_and_rolled_back_changes_do_not_read_as_the_users()
    {
        // S57: the call after a rolled-back failure, a kept one, a failure that made no feature, or a rollback warned
        // "'…' was modified outside this server since its last change (by the user?)", though nobody else had touched the
        // part. A change made outside the server still warns.
        const string Outside = "modified outside this server";
        var b = await BlockAsync("fm_outside");
        var other = await BlockAsync("fm_outside_other");
        var sk = new SketchService(S);
        var fs = new FeatureService(S);
        async Task<IReadOnlyList<string>> Next(string step)
        {
            var w = (await M.RebuildAsync(b.Doc)).Warnings ?? [];
            Assert.False(w.Any(x => x.Contains(Outside)), $"after {step}: {string.Join(" | ", w)}");
            return w;
        }

        // A boss inside the block adds nothing: VERIFY_FAILED, rolled back.
        await sk.StartAsync(b.Doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "circle", Center = [0, 0, 20], RadiusMm = 3 }]);
        var rolled = await Assert.ThrowsAsync<SwException>(() => fs.ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, DepthMm = 10 }));
        Assert.Equal(ErrorCodes.VerifyFailed, rolled.Code);
        await Next("a VERIFY_FAILED rollback");

        // The same boss kept with keepOnFailure.
        await sk.StartAsync(b.Doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "circle", Center = [10, 0, 20], RadiusMm = 3 }]);
        var kept = await Assert.ThrowsAsync<SwException>(() =>
            fs.ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, DepthMm = 10, Name = "Kept", KeepOnFailure = true }));
        Assert.Contains("keepOnFailure", kept.Message);
        await Next("a feature kept with keepOnFailure");

        // A cut from a plane 100 mm above the block, away from it, makes no feature.
        var plane = await new ReferenceService(S).PlaneAsync(new RefPlaneRequest { Doc = b.Doc, Kind = "offset", Base = new EntityRef { Name = "top" }, OffsetMm = 100 });
        await sk.StartAsync(b.Doc, new EntityRef { Name = plane.Feature.Name }, false);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "circle", Center = [0, 100, 0], RadiusMm = 3 }]);
        var none = await Assert.ThrowsAsync<SwException>(() =>
            fs.ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, Cut = true, DepthMm = 10, Direction = "normal" }));
        Assert.True(none.Code is ErrorCodes.FeatureFailed or ErrorCodes.VerifyFailed, none.ToAgentText());
        await Next($"a failure that made no feature ({none.Code})");

        // feature_rollback, then a call on another part, so the next call re-activates this one.
        await M.RollbackAsync(b.Doc, b.Extrude);
        await M.RollbackAsync(b.Doc, "end");
        await M.RebuildAsync(other.Doc);
        var w = await Next("feature_rollback and a re-activation");
        Assert.Contains(w, x => x.StartsWith("Re-activated", StringComparison.Ordinal));

        // A change the server did not make still warns.
        Assert.Equal(25, (await TestHooks.SetDimensionRawAsync(S, b.Doc, b.Depth, 25, asUser: true)).Mm, 1e-6);
        var after = (await M.RebuildAsync(b.Doc)).Warnings ?? [];
        Assert.Contains(after, x => x.Contains(Outside));
    }

    [Fact]
    public async Task A_write_after_the_servers_own_vba_run_and_reads_does_not_read_as_the_users_change()
    {
        // S81: the write after this server's own vba_run (a read call) warned "'…' was modified outside this server since its
        // last change (by the user?)": the update stamp went on record after a write only. A change outside the server,
        // read by the server before its next write, still warns.
        const string Outside = "modified outside this server";
        var vs = Fx.VbaSession;
        string doc = await NewPartAsync("fm_s81_vba", vs);
        var sk = new SketchService(vs);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var r = await new FeatureService(vs).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        string depth = r.Dimensions!.First(x => x.Unit == "mm" && Math.Abs(x.Value - 20) < 1e-6).Name;
        var fm = new FeatureManagementService(vs);
        var vba = new AutomationService(vs);
        var log = new List<string>();
        async Task<IReadOnlyList<string>> Logged(string at, IReadOnlyList<string>? w)
        {
            var (now, seen) = await TestHooks.UpdateStampAsync(vs, doc);
            log.Add($"{at}: {now} (seen {seen?.ToString() ?? "none"})");
            return w ?? [];
        }

        await Logged("extruded", null);
        var set = await vba.VbaRunAsync(doc, $"Dim d As Object\nSet d = swDoc.Parameter(\"{depth}\")\nd.SystemValue = MM(30)\nswDoc.EditRebuild3", 20);
        Assert.True(set.Completed, set.Error);
        await Logged("vba_run set 30", null);
        var w1 = await Logged("doc_rebuild", (await fm.RebuildAsync(doc)).Warnings);
        await vba.VbaRunAsync(doc, "Echo swDoc.GetUpdateStamp", 20);
        await new ViewService(vs).ScreenshotAsync(doc, "iso", true, "shaded_edges", true, true, 400, null, false);
        var w2 = await Logged("doc_rebuild after a read vba_run and view_screenshot", (await fm.RebuildAsync(doc)).Warnings);
        Assert.False(w1.Concat(w2).Any(x => x.Contains(Outside)), $"{string.Join(" | ", w1.Concat(w2))} || {string.Join("; ", log)}");

        // The user's change, then the server's reads: the next write still warns.
        Assert.Equal(25, (await TestHooks.SetDimensionRawAsync(vs, doc, depth, 25, asUser: true)).Mm, 1e-6);
        await vba.VbaRunAsync(doc, "Echo 1", 20);
        await new ViewService(vs).ScreenshotAsync(doc, "iso", true, "shaded_edges", true, true, 400, null, false);
        var after = (await fm.RebuildAsync(doc)).Warnings ?? [];
        Assert.Contains(after, x => x.Contains(Outside));
    }

    // ------------------------------------------------------------------ doc_undo

    [Fact]
    public async Task Undo_after_a_fillet_removes_it()
    {
        var b = await BlockAsync("fm_undo");
        string fillet = await FilletAsync(b.Doc);
        var r = await M.UndoAsync(b.Doc, 1);
        Assert.Equal(1, r.Steps);
        Assert.Equal(new[] { fillet }, r.Removed!);
        Assert.Equal(FilletDv, r.VolumeDeltaMm3!.Value, V);
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3);
        Assert.Null(r.OpenSketch);
    }

    [Fact]
    public async Task Undo_never_goes_beyond_the_servers_own_steps()
    {
        var b = await BlockAsync("fm_undo_limit"); // sketch_start, sketch_add, feature_extrude: at most 3 server steps
        var tooMany = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(b.Doc, 20));
        Assert.Equal(ErrorCodes.InvalidArgument, tooMany.Code);
        Assert.Contains("steps", tooMany.Hint!);
        var range = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(b.Doc, 0));
        Assert.Equal(ErrorCodes.InvalidArgument, range.Code);
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3);
    }

    [Fact]
    public async Task Undo_refuses_after_a_change_that_left_no_undo_step()
    {
        // S79 (b): equations, custom properties and a rename leave no SOLIDWORKS undo step, so EditUndo2 took back the boss
        // before them (volumeDeltaMm3 -500, reported ok) and left them in place.
        string doc = await NewPartAsync("fm_undo_nostep");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 10, HeightMm = 10 }]);
        var boss = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 });
        string depth = boss.Dimensions!.First(x => x.Unit == "mm").Name;
        var p = new PropertiesService(S);
        await p.EquationSetManyAsync(doc, [new EquationInput { Lhs = "T", Expression = "5mm" }, new EquationInput { Lhs = depth, Expression = "\"T\"" }]);

        var ex = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(doc, 1));
        Assert.Equal(ErrorCodes.NotSupported, ex.Code);
        Assert.Contains("equation_set", ex.Message);
        Assert.Contains("feature_extrude", ex.Message); // the step SOLIDWORKS would undo instead
        Assert.Equal(500, await VolumeAsync(doc), 1e-3);
        Assert.Contains((await p.EquationListAsync(doc)).Equations, e => e.Lhs == "T");

        await p.PropSetAsync(doc, "PartNo", "X1");
        await M.RenameAsync(doc, boss.Feature.Name, "Blok");
        ex = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(doc, 1));
        Assert.Contains("prop_set", ex.Message);
        Assert.Contains("feature_rename", ex.Message);
        Assert.Equal(500, await VolumeAsync(doc), 1e-3);

        // A change that is an undo step of its own is undone again, and the result names what came back.
        await M.SuppressAsync(doc, ["Blok"], true);
        var r = await M.UndoAsync(doc, 1);
        Assert.Equal(500, r.VolumeDeltaMm3!.Value, 1e-3);
        Assert.Equal(500, await VolumeAsync(doc), 1e-3);
    }

    [Fact]
    public async Task Undo_names_what_it_took_back_and_after_an_undo_the_server_step_next()
    {
        // S114 (c): an undone suppress returned only {"steps":1}, naming no feature. (a): after an undo, the refusal after a
        // rename said the step it would take back "isn't the server's", though it was the server's feature_extrude.
        var b = await BlockAsync("fm_undo_names");
        await M.SuppressAsync(b.Doc, [b.Extrude], true);
        var r = await M.UndoAsync(b.Doc, 1);
        Assert.Equal([b.Extrude], r.Unsuppressed ?? []);
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3);

        await M.DimensionSetAsync(b.Doc, [new DimensionValue { Name = b.Depth, Value = 25 }]);
        r = await M.UndoAsync(b.Doc, 1);
        Assert.Equal([b.Depth], r.Dimensions ?? []);
        Assert.Equal(-30000, r.VolumeDeltaMm3!.Value, 1e-3);

        await M.RenameAsync(b.Doc, b.Extrude, "Blok");
        var ex = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(b.Doc, 1));
        Assert.Equal(ErrorCodes.NotSupported, ex.Code);
        Assert.Contains("feature_rename", ex.Message);
        Assert.Contains("the server's feature_extrude", ex.Message);
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3);
    }

    [Fact]
    public async Task Undo_refuses_again_after_an_undo_past_the_step_that_followed_a_change_with_no_undo_step()
    {
        // S117: a boss, a rename, a suppress; the suppress undone, then the next undo took back the boss (removed, -392.699 mm³)
        // and left the rename, reported ok: the rename was again the server's last change not undone.
        var b = await BlockAsync("fm_undo_past");
        var sk = new SketchService(S);
        await sk.StartAsync(b.Doc, new EntityRef { At = [0, 20, 0] }, false);
        await sk.AddAsync(b.Doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 5 }]);
        var boss = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = b.Doc, DepthMm = 5 });
        double pin = 125 * Math.PI;
        Assert.Equal(pin, boss.Verified.VolumeDeltaMm3, 1e-3);
        await M.RenameAsync(b.Doc, b.Extrude, "Blok");
        await M.SuppressAsync(b.Doc, [boss.Feature.Name], true);

        var r = await M.UndoAsync(b.Doc, 1);
        Assert.Equal([boss.Feature.Name], r.Unsuppressed ?? []);
        var ex = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(b.Doc, 1));
        Assert.Equal(ErrorCodes.NotSupported, ex.Code);
        Assert.Contains("feature_rename", ex.Message);
        Assert.Contains("the server's feature_extrude", ex.Message);
        Assert.Equal(120000 + pin, await VolumeAsync(b.Doc), 1e-3);

        // Two steps in one call would pass over it as well.
        await M.SuppressAsync(b.Doc, [boss.Feature.Name], true);
        ex = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(b.Doc, 2));
        Assert.Equal(ErrorCodes.NotSupported, ex.Code);
        Assert.Contains("feature_rename", ex.Message);
        Assert.Contains("steps ≤ 1", ex.Hint!);
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3);
        Assert.Null((await M.InfoAsync(b.Doc, "Blok")).Suppressed); // the rename stays, the base extrude kept
    }

    [Fact]
    public async Task Undo_units_rebuild_and_delete_refuse_the_users_documents()
    {
        string title = await TestHooks.NewForeignPartAsync(S);
        try
        {
            var undo = await Assert.ThrowsAsync<SwException>(() => M.UndoAsync(title, 1));
            Assert.Equal(ErrorCodes.NotOwned, undo.Code);
            var units = await Assert.ThrowsAsync<SwException>(() => M.UnitsSetAsync(title, "ips"));
            Assert.Equal(ErrorCodes.NotOwned, units.Code);
            var rebuild = await Assert.ThrowsAsync<SwException>(() => M.RebuildAsync(title));
            Assert.Equal(ErrorCodes.NotOwned, rebuild.Code);
            var delete = await Assert.ThrowsAsync<SwException>(() => M.DeleteAsync(title, ["Origin"]));
            Assert.Equal(ErrorCodes.NotOwned, delete.Code);
            var info = await M.DimensionListAsync(title); // reading is fine
            Assert.Equal(info.Dimensions.Count, info.Total);
        }
        finally
        {
            await TestHooks.CloseRawAsync(S, title);
        }
    }

    // ------------------------------------------------------------------ doc_units_set

    [Fact]
    public async Task Units_set_switches_the_unit_system_and_tool_values_stay_in_mm()
    {
        var b = await BlockAsync("fm_units");
        var r = await M.UnitsSetAsync(b.Doc, "ips");
        Assert.Equal("MMGS", r.Previous);
        Assert.Equal("IPS", r.Units);
        Assert.True(r.Changed);
        Assert.Equal("IPS", (await new InspectService(S).ModelInfoAsync(b.Doc)).Units);
        var depth = (await M.DimensionListAsync(b.Doc, b.Extrude)).Dimensions.Single(x => x.Name == b.Depth);
        Assert.Equal(20, depth.Value, 1e-9); // still mm
        Assert.Equal(120000, await VolumeAsync(b.Doc), 1e-3);

        Assert.False((await M.UnitsSetAsync(b.Doc, "ips")).Changed);
        var back = await M.UnitsSetAsync(b.Doc, "mmgs");
        Assert.Equal("IPS", back.Previous);
        Assert.Equal("MMGS", back.Units);
    }

    [Fact]
    public async Task Units_set_rejects_unknown_unit_systems()
    {
        var b = await BlockAsync("fm_units_bad");
        var ex = await Assert.ThrowsAsync<SwException>(() => M.UnitsSetAsync(b.Doc, "furlongs"));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        var keep = await Assert.ThrowsAsync<SwException>(() => M.UnitsSetAsync(b.Doc, "template"));
        Assert.Equal(ErrorCodes.InvalidArgument, keep.Code);
        Assert.Equal("MMGS", (await new InspectService(S).ModelInfoAsync(b.Doc)).Units);
    }
}

/// <summary>The COM-free rules of the feature-management tools (FeatureManagementLogic). These run without SOLIDWORKS.</summary>
public class FeatureManagementLogicTests
{
    private const int Linear = 0, Angular = 1, Count = 2, Scalar = -1; // swDimensionParamType_e (Scalar: Unknown, no unit)

    private static string Code(Action a) => Assert.Throws<SwException>(a).Code;

    [Theory]
    [InlineData("this", 1)]
    [InlineData(null, 1)]
    [InlineData(" ALL ", 2)]
    public void Configs_map_to_the_api_options(string? configs, int expected) =>
        Assert.Equal(expected, FeatureManagementLogic.ParseConfigs(configs));

    [Fact]
    public void Empty_pattern_instances_are_named_with_the_way_out()
    {
        // S156: a direction none of whose instances formed anything runs off the body; its flip is the way.
        string lost = FeatureManagementLogic.EmptyInstancesWarning(new LinearInstances("LPattern1", 2, 2, 3, [(2, 1), (2, 2)], true, false))!;
        Assert.StartsWith("'LPattern1' (2 x 2): instance(s) (2, 1), (2, 2) formed nothing", lost);
        Assert.Contains("Direction 1 runs off the body", lost);
        Assert.Contains("feature_delete 'LPattern1'", lost);
        Assert.Contains("only with a count of 2 or more", lost); // S165: a count of 1 along a reference proves no sense
        // Some instances formed along each direction: the last ones fall past the edge, no direction blamed.
        string edge = FeatureManagementLogic.EmptyInstancesWarning(new LinearInstances("LPattern2", 4, 1, 3, [(4, 1)], false, false))!;
        Assert.Contains("(4, 1) formed nothing", edge);
        Assert.Contains("lower the count or the spacing", edge);
        Assert.DoesNotContain("off the body in", edge);
        // A sampled large pattern says how many were checked, and a long list is cut.
        var many = Enumerable.Range(2, 10).Select(i => (i, 1)).ToList();
        string big = FeatureManagementLogic.EmptyInstancesWarning(new LinearInstances("LPattern3", 20, 1, 7, many, true, false))!;
        Assert.Contains("and 2 more (of 7 checked)", big);
        Assert.Null(FeatureManagementLogic.EmptyInstancesWarning(new LinearInstances("LPattern4", 3, 1, 2, [], false, false)));
        Assert.Equal("'D1@LPattern1' went from 1 to 2 and the volume did not change: the instances added formed nothing (off the body?) or merge with it.",
            FeatureManagementLogic.CountVolumeUnchanged("D1@LPattern1", 1, 2));
        // S166: a spacing the batch set is named, and the flip only when it may put the instances on the body.
        var spacing = new List<(string, double, double)> { ("D3@LPattern5", 30, 100) };
        string offBoth = FeatureManagementLogic.EmptyInstancesWarning(
            new LinearInstances("LPattern5", 2, 3, 5, [(2, 1), (2, 2), (2, 3)], true, false, FlipFits: false), spacing)!;
        Assert.Contains("Direction 1 runs off the body in either sense at the spacing set ('D3@LPattern5' 30 to 100 mm): set the spacing back or lower it.", offBoth);
        Assert.DoesNotContain("flipped", offBoth);
        Assert.DoesNotContain("feature_delete", offBoth);
        string flipOn = FeatureManagementLogic.EmptyInstancesWarning(
            new LinearInstances("LPattern5", 2, 3, 5, [(2, 1), (2, 2), (2, 3)], true, false), spacing)!;
        Assert.Contains("own sense at the spacing set ('D3@LPattern5' 30 to 100 mm); flipped, it would run the other way: set the spacing back", flipOn);
        Assert.Contains("feature_delete 'LPattern5'", flipOn);
        string countOff = FeatureManagementLogic.EmptyInstancesWarning(
            new LinearInstances("LPattern6", 2, 1, 1, [(2, 1)], true, false, FlipFits: false))!;
        Assert.EndsWith("Direction 1 runs off the body in either sense: set the count back.", countOff);
        Assert.Contains("merge with it at the spacing set ('D3@LPattern5' 30 to 100 mm): lower",
            FeatureManagementLogic.EmptyInstancesWarning(new LinearInstances("LPattern5", 4, 1, 3, [(4, 1)], false, false), spacing));
    }

    [Fact]
    public void A_flipped_instance_box_is_on_the_body_only_when_it_overlaps_a_body_box()
    {
        // S166: a Ø6 hole's box at x 37..43 in a block -50..50 (mm, here as m), shifted by -100 or +100: off both ways.
        double[] seed = [0.037, 0, -0.023, 0.043, 0.020, -0.017];
        double[][] block = [[-0.050, 0, -0.030, 0.050, 0.020, 0.030]];
        Assert.False(PartFeatureService.BoxOnAnyBody(seed, block, [new Vec3(-0.100, 0, 0), new Vec3(0.100, 0, 0)]));
        Assert.True(PartFeatureService.BoxOnAnyBody(seed, block, [new Vec3(0.030, 0, 0), new Vec3(-0.030, 0, 0)]));
        // Touching the block's face is off: x 50..56.
        Assert.False(PartFeatureService.BoxOnAnyBody(seed, block, [new Vec3(0.013, 0, 0)]));
    }

    [Fact]
    public void A_patterns_sense_told_by_material_is_the_one_asked_unless_another_covers_clearly_more()
    {
        // S329: the points of each sense's copies that lie where material changed, the sense asked for first.
        static (int, bool, bool) Row(int asked, int other) => PartFeatureService.SenseByMaterial([(1, 1), (-1, 1)],
            [new(asked, asked > 0, false), new(other, other > 0, false)]);
        Assert.Equal((0, false, false), Row(120, 0));
        Assert.Equal((1, false, false), Row(0, 120));
        Assert.Equal((1, false, false), Row(60, 120)); // the one asked for covers half of what changed
        Assert.Equal((0, true, false), Row(118, 120)); // both cover it all, sampled a little differently
        Assert.Equal((0, false, false), Row(0, 0));
        // A grid whose rows all lie off the body along direction 2: nothing tells that one, and nothing contradicts it.
        Assert.Equal((0, false, false), PartFeatureService.SenseByMaterial([(1, 1), (1, -1), (-1, 1), (-1, -1)],
            [new(80, true, false), new(80, true, false), new(0, false, false), new(0, false, false)]));
        Assert.Equal((1, false, false), PartFeatureService.SenseByMaterial([(1, 1), (1, -1)], [new(95, true, false), new(100, true, true)]));
    }

    [Fact]
    public void A_linear_patterns_area_and_not_found_lines_name_an_instance_that_formed_nothing()
    {
        // S167: place 4 of 4 formed nothing, so the area is read against 2 copies and the missing faces are named. The
        // ratio has a decimal point whatever the thread's culture (a comma read "2,485" as two thousand).
        var saved = System.Globalization.CultureInfo.CurrentCulture;
        System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("id-ID");
        try { Checks(); }
        finally { System.Globalization.CultureInfo.CurrentCulture = saved; }

        static void Checks()
        {
            string note = PartFeatureService.EmptyNote([(4, 1)], false);
            Assert.Equal("place 4 formed nothing", note);
            Assert.Equal("places (2, 1), (2, 2) formed nothing", PartFeatureService.EmptyNote([(2, 1), (2, 2)], true));
            string area = PartFeatureService.AreaWarning(100, 450, 2, note)!;
            Assert.Contains("x 2 seed copies (place 4 formed nothing and is left out):", area);
            Assert.Contains(" 2.25 x 2 seed copies", area);
            Assert.Contains("is 2.485 x 3 seed", PartFeatureService.AreaWarning(100, 745.5, 3)!);
            Assert.Null(PartFeatureService.AreaWarning(100, 200, 2, note)); // as many copies as formed: no line
            Assert.DoesNotContain("left out", PartFeatureService.AreaWarning(100, 450, 3)!);
            // S347: two places "are" left out, one "is".
            string two = PartFeatureService.EmptyNote([(4, 1), (5, 1)], false);
            Assert.Contains("(places 4, 5 formed nothing and are left out)", PartFeatureService.AreaWarning(100, 450, 2, two)!);
            Assert.Contains("(places 4, 5 formed nothing and are left out):", PartFeatureService.CoincideNote(0.2834, 2, 1, two));
            Assert.Contains("(2 formed nothing and are left out)", PartFeatureService.AreaWarning(100, 450, 2, "2 formed nothing")!);
            // S217: copies found whole read as a check, with the same figures.
            Assert.StartsWith("the new faces' area is 0.283 x 2 seed copies: faces of the copies coincide with geometry already there;", PartFeatureService.CoincideNote(0.2834, 2, 0));
            Assert.Contains("x 2 seed copies (place 4 formed nothing and is left out):", PartFeatureService.CoincideNote(0.2834, 2, 1, note));
            // S125: the volume line over those that formed; S326: none per instance where that can't be told.
            Assert.Equal("volume change per instance 250.5 mm³ (2 instance(s))", PartFeatureService.PerInstance(501e-9, 2));
            Assert.Equal("volume change per instance 300 mm³ (2 of 3 instance(s); place 4 formed nothing and is left out)", PartFeatureService.PerInstance(600e-9, 3, 1, note));
            Assert.Equal("volume change 500 mm³ over 3000 instance(s), none given per instance: only 63 of them were looked at; place 4 formed nothing",
                PartFeatureService.PerInstance(500e-9, 3000, 1, "place 4 formed nothing", unlooked: 2937));
            string untold = PartFeatureService.PerInstance(500e-9, 2, untold: true);
            Assert.StartsWith("volume change 500 mm³ over 2 instance(s), none given per instance", untold);
            Assert.DoesNotContain("volume change per instance", untold);
            Assert.Contains("2 of 15 instance faces were not found where expected (place 4 formed nothing;",
                PartFeatureService.NotFoundWarning(13, 15, note));
            Assert.Equal("2 of 15 instance faces were not found where expected (instances may merge with each other or the body).",
                PartFeatureService.NotFoundWarning(13, 15));
        }
    }

    [Fact]
    public void Configuration_names_are_not_supported() =>
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.ParseConfigs("Default")));

    [Fact]
    public void Values_convert_by_dimension_type()
    {
        Assert.Equal(0.03, FeatureManagementLogic.ToApi(Linear, 30, "D1"), 12);
        Assert.Equal(Math.PI / 2, FeatureManagementLogic.ToApi(Angular, 90, "D2"), 12);
        Assert.Equal(4.0, FeatureManagementLogic.ToApi(Count, 4, "D3"));
        Assert.Equal(30.0, FeatureManagementLogic.FromApi(Linear, 0.03));
        Assert.Equal(90.0, FeatureManagementLogic.FromApi(Angular, Math.PI / 2));
        Assert.Equal(6.0, FeatureManagementLogic.FromApi(Count, 6.0000001));
        Assert.Equal("mm", FeatureManagementLogic.UnitOf(Linear));
        Assert.Equal("deg", FeatureManagementLogic.UnitOf(Angular));
        Assert.Equal("count", FeatureManagementLogic.UnitOf(Count));
        Assert.Equal("scalar", FeatureManagementLogic.UnitOf(Scalar)); // a helix's revolutions: not mm, not ×1000 (S63)
        Assert.Equal(5.527778, FeatureManagementLogic.FromApi(Scalar, 5.5277777777));
        Assert.Equal(6.5, FeatureManagementLogic.ToApi(Scalar, 6.5, "D5"));
        // S324: a mate's distance or angle takes 0, still nothing below it.
        Assert.Equal(0.0, FeatureManagementLogic.ToApi(Linear, 0, "D1@Distance1", zero: true));
        Assert.Equal(0.0, FeatureManagementLogic.ToApi(Angular, 0, "D1@Angle1", zero: true));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.ToApi(Linear, -1, "D1@Distance1", zero: true)));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.ToApi(Angular, -1, "D1@Angle1", zero: true)));
    }

    [Theory]
    [InlineData(Linear, -1.0)]
    [InlineData(Linear, 0.0)]
    [InlineData(Linear, double.NaN)]
    [InlineData(Linear, double.PositiveInfinity)]
    [InlineData(Angular, 0.0)]
    [InlineData(Angular, 400.0)]
    [InlineData(Count, 0.0)]
    [InlineData(Count, 2.5)]
    public void Out_of_range_values_are_refused(int type, double value) =>
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.ToApi(type, value, "D1@X")));

    [Fact]
    public void Read_back_compares_with_a_tight_tolerance()
    {
        Assert.True(FeatureManagementLogic.SameApi(Linear, 0.0300000000001, 0.03));
        Assert.False(FeatureManagementLogic.SameApi(Linear, 0.0301, 0.03));
        Assert.False(FeatureManagementLogic.SameApi(Linear, double.NaN, 0.03));
        Assert.True(FeatureManagementLogic.SameApi(Count, 4.0000001, 4));
        Assert.False(FeatureManagementLogic.SameApi(Count, 5, 4));
    }

    [Theory]
    [InlineData("\"D1@Boss-Extrude1\" = 20mm", "D1@Boss-Extrude1")]
    [InlineData("\"W\" = 60mm", "W")]
    [InlineData("  \"D2@Sketch1\"=\"W\"/2", "D2@Sketch1")]
    [InlineData("no assignment", null)]
    [InlineData("", null)]
    public void Equation_targets_are_the_left_hand_side(string equation, string? expected) =>
        Assert.Equal(expected, FeatureManagementLogic.EquationTarget(equation));

    [Fact]
    public void An_equation_driven_dimension_is_refused_naming_the_equation_and_what_it_uses()
    {
        // S74: the equation found by the name read back or the one given, letter case ignored; a component's equation is not
        // this document's dimension of the same short name.
        string[] equations = ["\"TILT\" = 40", "\"D1@Angle1\" = \"TILT\"", "\"D1@Boss-Extrude1\" = 20mm", "\"D1@Cut1@cube-1.Part\" = 5mm"];
        Assert.Equal(equations[1], FeatureManagementLogic.EquationOn(equations, "d1@angle1"));
        Assert.Equal(equations[2], FeatureManagementLogic.EquationOn(equations, "x", " D1@Boss-Extrude1"));
        Assert.Null(FeatureManagementLogic.EquationOn(equations, "D2@Angle1"));
        Assert.Null(FeatureManagementLogic.EquationOn(equations, "D1@Cut1"));

        var (message, hint) = FeatureManagementLogic.EquationDrivenRefusal("D1@Angle1", equations[1]);
        Assert.Equal("'D1@Angle1' is driven by the equation \"D1@Angle1\" = \"TILT\", which uses \"TILT\"; the next rebuild would " +
                     "overwrite a direct change.", message);
        Assert.Equal("Change it with equation_set: lhs 'TILT' for the value the equation uses, or lhs 'D1@Angle1' for a new expression.", hint);
        // A variable is named before a dimension the expression also uses; a constant names the equation's own left-hand side.
        Assert.Contains("lhs 'W'", FeatureManagementLogic.EquationDrivenRefusal("D2@Sketch1", "\"D2@Sketch1\" = \"D1@Sketch1\" + \"W\"").Hint);
        var constant = FeatureManagementLogic.EquationDrivenRefusal("D1@Boss-Extrude1", equations[2]);
        Assert.DoesNotContain("which uses", constant.Message);
        Assert.Contains("equation_set lhs 'D1@Boss-Extrude1' with", constant.Hint);
    }

    [Fact]
    public void A_listed_dimension_an_equation_drives_gives_the_equation_and_no_driven_flag()
    {
        // S95: SOLIDWORKS reads both an equation-driven and a reference dimension as driven; only the second keeps the flag.
        string[] equations = ["\"D1@Sketch1\" = \"W\" "];
        var tol = new ToleranceInfo { Type = "symmetric", Upper = 0.1 };
        var driven = new DimensionInfo { Name = "D1@Sketch1", Value = 30, Unit = "mm", Driven = true, Tolerance = tol };
        var row = FeatureManagementLogic.WithEquation(driven, equations);
        Assert.Null(row.Driven);
        Assert.Equal("\"D1@Sketch1\" = \"W\"", row.Equation);
        Assert.Equal((30d, "mm", tol), (row.Value, row.Unit, row.Tolerance));
        var reference = new DimensionInfo { Name = "D2@Sketch1", Value = 5, Unit = "mm", Driven = true };
        Assert.Same(reference, FeatureManagementLogic.WithEquation(reference, equations));
    }

    [Fact]
    public void New_names_are_trimmed_and_checked()
    {
        Assert.Equal("Plate", FeatureManagementLogic.ValidateNewName("  Plate "));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.ValidateNewName(" ")));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.ValidateNewName("D1@Plate")));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.ValidateNewName("a\"b")));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.ValidateNewName(new string('x', 201))));
    }

    [Fact]
    public void Feature_names_are_trimmed_and_deduplicated_ignoring_case()
    {
        Assert.Equal(["Fillet1", "Cut-Extrude1"], FeatureManagementLogic.RequireNames([" Fillet1", "fillet1", "Cut-Extrude1"], "features"));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.RequireNames([], "features")));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.RequireNames(["Fillet1", " "], "features")));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.RequireNames(null, "features")));
    }

    [Fact]
    public void Dimension_values_need_unique_names_and_finite_numbers()
    {
        var ok = FeatureManagementLogic.RequireValues([new DimensionValue { Name = " D1@Boss-Extrude1 ", Value = 30 }]);
        Assert.Equal(("D1@Boss-Extrude1", 30.0), Assert.Single(ok));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.RequireValues([])));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.RequireValues(
            [new DimensionValue { Name = "D1@A", Value = 1 }, new DimensionValue { Name = "d1@a", Value = 2 }])));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.RequireValues([new DimensionValue { Name = "D1@A", Value = double.NaN }])));
        Assert.Equal(ErrorCodes.InvalidArgument, Code(() => FeatureManagementLogic.RequireValues([new DimensionValue { Name = "", Value = 1 }])));
    }

    [Fact]
    public void Enum_names_are_snake_case()
    {
        Assert.Equal("blind", FeatureManagementLogic.EndConditionName(0));
        Assert.Equal("mid_plane", FeatureManagementLogic.EndConditionName(6));
        Assert.Equal("through_all_both", FeatureManagementLogic.EndConditionName(9));
        Assert.Equal("42", FeatureManagementLogic.EndConditionName(42));
        Assert.True(FeatureManagementLogic.HasDepth(0));
        Assert.False(FeatureManagementLogic.HasDepth(1));
        Assert.Equal("hole_blind", FeatureManagementLogic.HoleTypeName(22));
        Assert.Null(FeatureManagementLogic.HoleTypeName(-1));
        Assert.Equal("AnsiMetric", FeatureManagementLogic.HoleStandardName(1));
        Assert.Equal("equal_distance", FeatureManagementLogic.ChamferTypeName(16));
        Assert.Equal("constant_radius", FeatureManagementLogic.FilletTypeName(0));
        Assert.Equal("two_direction", FeatureManagementLogic.RevolveTypeName(2));
        Assert.Equal("counter_bore_blind", FeatureManagementLogic.Snake("CounterBoreBlind"));
    }

    [Fact]
    public void Set_value_failures_map_to_typed_errors()
    {
        Assert.Equal(ErrorCodes.InvalidArgument, FeatureManagementLogic.SetValueError(2, "D1@A", 5, "mm").Code);
        Assert.Equal(ErrorCodes.InvalidArgument, FeatureManagementLogic.SetValueError(3, "D1@A", 5, "mm").Code);
        Assert.Equal(ErrorCodes.NotSupported, FeatureManagementLogic.SetValueError(4, "D1@A", 5, "mm").Code);
        Assert.Equal(ErrorCodes.NotSupported, FeatureManagementLogic.SetValueError(5, "D1@A", 5, "mm").Code);
        Assert.Equal(ErrorCodes.FeatureFailed, FeatureManagementLogic.SetValueError(1, "D1@A", 5, "mm").Code);
    }
}
