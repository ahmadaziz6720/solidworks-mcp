using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// The assembly tools against a live SOLIDWORKS (skipped without SWMCP_LIVE_TESTS=1). Every test builds and saves its own
/// parts (in a fresh temp folder), creates its own assemblies and closes everything again (assemblies first). Oracles:
/// SOLIDWORKS' own assembly-space component boxes and interference volumes (two 20 mm cubes 10 mm apart overlap by
/// 4 000 mm³), Measure distances, and the analytic placement R·p + origin.
/// </summary>
public class AssemblyLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double P = 1e-3;  // mm: placements read back (the service checks 1e-6 m itself)
    private const double V = 1e-2;  // mm³: interference volumes of planar overlaps
    private static readonly double[][] Identity = [[1, 0, 0], [0, 1, 0], [0, 0, 1]];
    private static readonly double[][] RotZ90 = [[0, -1, 0], [1, 0, 0], [0, 0, 1]]; // assembly = R·part: x → y, y → -x

    private readonly string _dir = Path.Combine(Path.GetTempPath(), $"swmcp_asm_{Guid.NewGuid():N}");
    private readonly string _tag = Guid.NewGuid().ToString("N")[..6];
    private readonly List<string> _asms = [];

    private AssemblyService Asm => new(S);
    private DocumentService Docs => new(S);
    private SketchService Sk => new(S);
    private FeatureService Fs => new(S);

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        Directory.CreateDirectory(_dir);
    }

    public override async ValueTask DisposeAsync()
    {
        if (LiveFixture.Enabled)
        {
            // Assemblies first, newest first (a subassembly after its parent): a part an open assembly references can't be closed.
            foreach (var h in Enumerable.Reverse(_asms))
            {
                try { await Docs.CloseAsync(h, save: false, discard: true); }
                catch (SwException) { /* closed by the test */ }
            }
        }
        try { await base.DisposeAsync(); }
        finally
        {
            try { if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* best effort */ }
        }
    }

    // ------------------------------------------------------------------ fixtures

    /// <summary>An open, saved part: its handle, file and file name (component names are "&lt;Name&gt;-1", "-2", …).</summary>
    private sealed record PartFile(string Doc, string Path, string Name);

    private async Task<PartFile> SaveAsync(string doc, string name)
    {
        var r = await Docs.SaveAsync(doc, "as", Path.Combine(_dir, $"{name}_{_tag}.sldprt"), overwrite: false);
        Assert.True(File.Exists(r.SavedTo), $"{r.SavedTo} was not written");
        return new PartFile(doc, r.SavedTo!, Path.GetFileNameWithoutExtension(r.SavedTo!));
    }

    /// <summary>A cube of side <paramref name="s"/> centred on its origin (x, y, z from -s/2 to s/2).</summary>
    private async Task<PartFile> CubeAsync(string name, double s = 20)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = s, HeightMm = s }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = s });
        Assert.Equal(s * s * s, r.Verified.VolumeDeltaMm3, V);
        AssertBox(r.Model.Box, [-s / 2, -s / 2, -s / 2], [s / 2, s / 2, s / 2]);
        return await SaveAsync(doc, name);
    }

    /// <summary>A 40 (x) × 10 (y) × 20 (z) box with a corner on its origin (x 0..40, y 0..10, z 0..20; box centre (20, 5, 10)).</summary>
    private async Task<PartFile> BoxAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[0, 0], [40, 10]] }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(8000, r.Verified.VolumeDeltaMm3, V);
        AssertBox(r.Model.Box, [0, 0, 0], [40, 10, 20]);
        return await SaveAsync(doc, name);
    }

    /// <summary>A shaft r 5 along +y from its origin (y 0..30).</summary>
    private async Task<PartFile> ShaftAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 5 }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 30 });
        Assert.Equal(Math.PI * 25 * 30, r.Verified.VolumeDeltaMm3, 0.05);
        return await SaveAsync(doc, name);
    }

    /// <summary>
    /// A handed L, 10 thick (y 0..10): the outline x 0..30, z 0..20 with the corner x 20..30, z 10..20 cut away, so no turn
    /// of it is its mirror image (12 vertices, 5000 mm³).
    /// </summary>
    private async Task<PartFile> LAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Closed = true, Points = [[0, 0, 0], [30, 0, 0], [30, 0, 10], [20, 0, 10], [20, 0, 20], [0, 0, 20]] }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        Assert.Equal(5000, r.Verified.VolumeDeltaMm3, V);
        AssertBox(r.Model.Box, [0, 0, 0], [30, 10, 20]);
        return await SaveAsync(doc, name);
    }

    /// <summary>A 40 × 10 × 40 plate (y 0..10, centred in x and z) with an r 5 bore along y through its origin.</summary>
    private async Task<PartFile> PlateAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 40, HeightMm = 40 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 5 }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        Assert.Equal(16000 - Math.PI * 25 * 10, r.Model.VolumeMm3, 0.05);
        return await SaveAsync(doc, name);
    }

    /// <summary>
    /// A 60 × 10 × 30 plate (y 0..10, centred in x and z) with bores along y at (x, z = 0). <paramref name="how"/>: "cut" from the
    /// bottom, "drilled" from the top, or "one" sketch and one extrude.
    /// </summary>
    private async Task<PartFile> BoredAsync(string name, string how, params (double X, double R)[] bores)
    {
        string doc = await NewPartAsync(name);
        var circles = bores.Select(b => new SketchEntity { Kind = "circle", Center = [b.X, 0], RadiusMm = b.R }).ToArray();
        var outline = new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 60, HeightMm = 30 };
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, how == "one" ? [.. circles, outline] : [outline]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        if (how != "one")
        {
            await Sk.StartAsync(doc, how == "cut" ? new EntityRef { Name = "top" } : new EntityRef { At = [0, 10, 0] }, false);
            await Sk.AddAsync(doc, circles);
            r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        }
        Assert.Equal(18000 - bores.Sum(b => Math.PI * b.R * b.R * 10), r.Model.VolumeMm3, 0.05);
        return await SaveAsync(doc, name);
    }

    /// <summary>A new owned assembly (closed with discard after the test, before the parts).</summary>
    private async Task<string> NewAssemblyAsync(string name)
    {
        var r = await Docs.NewAsync("assembly", "mmgs", null, $"{name}_{_tag}");
        _asms.Add(r.Document.Handle);
        Assert.Equal("assembly", r.Document.Type);
        return r.Document.Handle;
    }

    private Task<AsmInsertResult> InsertAsync(string asm, string path, double[]? originMm = null, AsmRotation? rotation = null,
        bool? fixedState = null, string? configuration = null) =>
        Asm.InsertAsync(new AsmInsertRequest
        {
            Doc = asm, Path = path, OriginMm = originMm, Rotation = rotation, Fixed = fixedState, Configuration = configuration,
        });

    private Task<AsmMateAddResult> Mate(string asm, string type, EntityRef a, EntityRef b, double? distanceMm = null,
        double? angleDeg = null, string alignment = "closest") =>
        Asm.MateAddAsync(new AsmMateRequest
        {
            Doc = asm, Type = type, A = a, B = b, DistanceMm = distanceMm, AngleDeg = angleDeg, Alignment = alignment,
        });

    private Task<AsmComponentSetResult> Set(AsmComponentSetRequest q) => Asm.ComponentSetAsync(q);

    private Task<AsmMoveResult> Move(AsmMoveRequest q) => Asm.MoveAsync(q);

    private async Task<AsmComponentInfo> ComponentAsync(string asm, string name) =>
        (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.Single(c => c.Name == name);

    private static AsmRotation Rot(double[] axis, double angleDeg, double[]? pointMm = null) =>
        new() { Axis = axis, AngleDeg = angleDeg, PointMm = pointMm };

    private static EntityRef Plane(string component, string plane) => new() { Component = component, Name = plane };

    private static void AssertBox(BoxMm? box, double[] min, double[] max, double tol = 0.01)
    {
        Assert.NotNull(box);
        for (int i = 0; i < 3; i++)
        {
            Assert.True(Math.Abs(min[i] - box.Min[i]) <= tol && Math.Abs(max[i] - box.Max[i]) <= tol,
                $"box [{string.Join(", ", box.Min)}] .. [{string.Join(", ", box.Max)}], expected [{string.Join(", ", min)}] .. [{string.Join(", ", max)}]");
        }
    }

    private static void AssertPoint(double[] want, double[]? got, double tol = P)
    {
        Assert.NotNull(got);
        Assert.True(got.Length == 3 && want.Zip(got).All(x => Math.Abs(x.First - x.Second) <= tol),
            $"got [{string.Join(", ", got)}], expected [{string.Join(", ", want)}]");
    }

    private static void AssertRows(double[][] want, double[][]? got, double tol = 1e-9)
    {
        Assert.NotNull(got);
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                Assert.True(Math.Abs(want[i][j] - got[i][j]) <= tol,
                    $"rotation [{string.Join("; ", got.Select(r => string.Join(", ", r)))}], expected [{string.Join("; ", want.Select(r => string.Join(", ", r)))}]");
    }

    private static void AssertFailed(SwException ex) =>
        Assert.True(ex.Code is ErrorCodes.FeatureFailed or ErrorCodes.RebuildError or ErrorCodes.VerifyFailed,
            $"expected a refused/rolled-back mate, got {ex.ToAgentText()}");

    // ------------------------------------------------------------------ asm_insert

    [Fact]
    public async Task A_call_reads_each_loaded_document_a_fixed_number_of_times()
    {
        // S238: binding a call compared every tracked document with every open one, a path read over COM each time: about
        // N²/2 reads a call, so 120 loaded documents cost 7 000 before the tool did anything.
        const int parts = 24;
        var cube = await CubeAsync("many");
        var files = Enumerable.Range(0, parts).Select(i => Path.Combine(_dir, $"many{i:00}_{_tag}.sldprt")).ToList();
        foreach (var f in files) File.Copy(cube.Path, f);
        string asm = await NewAssemblyAsync("many");
        Assert.Equal(parts, await TestHooks.AddComponentsRawAsync(S, asm, files));
        int loaded = (await Docs.ListAsync()).Documents.Count; // and every loaded document is tracked from here on
        Assert.InRange(loaded, parts + 2, int.MaxValue);
        long reads = await TestHooks.EmptyCallReadsAsync(S, asm);
        Assert.True(reads <= 3 * loaded, $"{reads} reads of a title or path for {loaded} loaded documents");

        // The COM objects a call made are released after it, and the next call waits for that: 34 ms each when SOLIDWORKS no
        // longer knows that a sequence of calls is running.
        int made = await TestHooks.WalkFeaturesAsync(S);
        Assert.InRange(made, 200, int.MaxValue);
        var wait = System.Diagnostics.Stopwatch.StartNew();
        await TestHooks.EmptyCallReadsAsync(S, asm);
        Assert.True(wait.Elapsed.TotalSeconds < 2, $"the call after one that made {made} COM objects took {wait.Elapsed.TotalSeconds:0.0} s");

        // The same for a restarted server, which re-claims the documents its registry file names.
        var opt = SwOptions.FromEnvironment() with { DataDir = Path.Combine(_dir, "data") };
        Directory.CreateDirectory(opt.DataDir);
        using (var first = new SwSession(opt)) Assert.Equal(loaded, await TestHooks.OwnAllAsync(first));
        using var second = new SwSession(opt);
        long claimed = await TestHooks.ConnectReadsAsync(second);
        Assert.All((await new DocumentService(second).ListAsync()).Documents, d => Assert.Equal("owned", d.Access));
        Assert.True(claimed <= 6 * loaded, $"{claimed} reads of a title or path to re-claim {loaded} documents");
    }

    [Fact]
    public async Task Opening_saving_and_closing_read_each_loaded_document_a_fixed_number_of_times()
    {
        // S241: doc_open compared the documents open after it with those before pair by pair, a path read over COM each time, and
        // looked for the owned assembly of each part it loaded through all components of all of them.
        const int parts = 60;
        var cube = await CubeAsync("few");
        var files = Enumerable.Range(0, parts).Select(i => Path.Combine(_dir, $"few{i:00}_{_tag}.sldprt")).ToList();
        foreach (var f in files) File.Copy(cube.Path, f);
        string small = await CopyOfAsync(cube, "small"), left = await CopyOfAsync(cube, "left"), right = await CopyOfAsync(cube, "right");
        var pair = await SavedAssemblyAsync("pair", left, right);
        await Docs.CloseAsync(pair.Doc, save: false, discard: true);
        string step = await NestedStepFileAsync("fewstep");
        string two = await NewPartAsync("two");
        foreach (double x in new[] { 0.0, 50 })
        {
            await Sk.StartAsync(two, new EntityRef { Name = "front" }, false);
            await Sk.AddAsync(two, [new SketchEntity { Kind = "rectangle", Center = [x, 0], WidthMm = 10, HeightMm = 10 }]);
            await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = two, DepthMm = 10, Merge = false });
        }
        await SaveAsync(two, "two");
        var frame = await SavedAssemblyAsync("frame", cube.Path);
        string many = await NewAssemblyAsync("fewmany");
        Assert.Equal(parts, await TestHooks.AddComponentsRawAsync(S, many, files));
        int loaded = (await Docs.ListAsync()).Documents.Count;
        Assert.InRange(loaded, parts + 4, parts + 8);

        var rows = new List<string>();
        var over = new List<string>();
        async Task<T> Reads<T>(string what, int most, Func<Task<T>> call)
        {
            long before = SolidWorksMcp.Core.Documents.DocumentRegistry.DocReads;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var r = await call();
            long reads = SolidWorksMcp.Core.Documents.DocumentRegistry.DocReads - before;
            rows.Add($"{what}: {reads} reads, {watch.Elapsed.TotalSeconds:0.00} s");
            if (reads > most * loaded) over.Add(rows[^1]);
            return r;
        }
        Task<DocResult> Close(string doc) => Docs.CloseAsync(doc, save: false, discard: true);
        var open = new OpenService(S);
        var o = await Reads("doc_open of a part", 3, () => open.OpenAsync(small, false, null));
        await Reads("doc_close of it", 8, () => Close(o.Document.Handle));
        var p = await Reads("doc_open of two parts in an assembly", 4, () => open.OpenAsync(pair.Path, false, null));
        await Reads("doc_close of it", 8, () => Close(p.Document.Handle));
        var im = await Reads("doc_open of a STEP", 5, () => open.OpenAsync(step, false, null));
        _asms.Add(im.Document.Handle);
        await Reads("doc_close of it", 8, () => Close(im.Document.Handle));
        var made = await Reads("asm_part_new", 10, () => new TopDownService(S).PartNewAsync(new AsmPartNewRequest { Doc = frame.Doc, Name = $"fewnew_{_tag}" }));
        Track(made.PartDoc!);
        await Reads("body_save", 6, () => new TopDownService(S).BodySaveAsync(new BodySaveRequest { Doc = two, Assembly = $"fewbodies_{_tag}" }));

        // An assembly of the server's own parts, opened again: each of them is claimed (S62 d).
        await TestHooks.OwnAllAsync(S);
        string path = (await Reads("doc_save", 8, () => Docs.SaveAsync(many, "as", Path.Combine(_dir, $"fewmany_{_tag}.sldasm"), overwrite: false))).SavedTo!;
        await RebuiltAsync(many); // every part unsaved now
        var kept = await Reads("doc_save with references", 24, () => SaveManyAsync(many));
        Assert.InRange(kept.Saved, parts, parts + 1);
        await Reads("doc_close of the large assembly", 10, () => Close(many));
        var again = await Reads("doc_open of the large assembly", 9, () => open.OpenAsync(path, false, null));
        _asms.Add(again.Document.Handle);
        Assert.Equal(parts, (await Docs.ListAsync()).Documents.Count(d => files.Contains(d.Path ?? "", StringComparer.OrdinalIgnoreCase) && d.Access == "owned"));
        await Close(again.Document.Handle);
        string top = await NewAssemblyAsync("fewtop");
        await Reads("asm_insert of the large assembly", 8, () => InsertAsync(top, path, [0, 0, 0]));
        Assert.Equal(parts, (await Docs.ListAsync()).Documents.Count(d => files.Contains(d.Path ?? "", StringComparer.OrdinalIgnoreCase) && d.Access == "owned"));
        await Close(top);
        // Loaded by something else than a tool of the server's (a macro), into an assembly of its own.
        string raw = await NewAssemblyAsync("fewraw");
        Assert.Equal(parts, await TestHooks.AddComponentsRawAsync(S, raw, files));
        var listed = await Reads("doc_list of parts not met before", 14, () => Docs.ListAsync());
        Assert.Equal(parts, listed.Documents.Count(d => files.Contains(d.Path ?? "", StringComparer.OrdinalIgnoreCase) && d.Access == "owned"));
        TestContext.Current.SendDiagnosticMessage(string.Join(" | ", rows));
        Assert.True(over.Count == 0, $"with {loaded} documents loaded, {over.Count} call(s) read too many titles and paths: {string.Join(" | ", over)}");
    }

    [Fact]
    public async Task The_assemblys_mass_counts_every_component_with_one_selected()
    {
        // S332: with a component selected the assembly's mass properties counted that component alone.
        var box = await BoxAsync("box_selected");
        string asm = await NewAssemblyAsync("asm_selected");
        await InsertAsync(asm, box.Path, [0, 0, 0]);
        var second = (await InsertAsync(asm, box.Path, [100, 0, 0])).Component.Name;
        var measure = new MeasureService(S);
        var whole = await measure.MassAsync(asm, null);
        Assert.Equal("swSelCOMPONENTS", await TestHooks.SelectionAsync(S, asm, second));

        var m = await measure.MassAsync(asm, null);
        Assert.Equal(whole.MassKg, m.MassKg, 1e-9);
        Assert.Equal(whole.VolumeMm3, m.VolumeMm3, 1e-3);
        Assert.Equal("swSelCOMPONENTS", await TestHooks.SelectionAsync(S, asm)); // the user's selection is as it was
    }

    [Fact]
    public async Task Insert_puts_the_origin_at_originMm_not_the_box_center_and_reports_the_auto_fix()
    {
        var box = await BoxAsync("box");
        string asm = await NewAssemblyAsync("asm_insert");
        // AddComponent5 alone would put the box centre (20, 5, 10) at the point; the origin must land there instead.
        var r = await InsertAsync(asm, box.Path, [100, 200, 300]);
        string name = r.Component.Name;
        Assert.Equal($"{box.Name}-1", name);
        Assert.Equal(1, r.ComponentCount);
        Assert.Equal(box.Path, r.File, ignoreCase: true);
        AssertPoint([100, 200, 300], r.Component.OriginMm);
        AssertRows(Identity, r.Component.Rotation);
        AssertBox(r.Component.Box, [100, 200, 300], [140, 210, 320]); // SOLIDWORKS' assembly-space box
        Assert.True(r.Component.Fixed); // the first component is fixed by SOLIDWORKS, and that is reported
        Assert.Contains("fixed", r.Message);
        Assert.Contains(r.Verified, c => c.StartsWith("component count 0 → 1", StringComparison.Ordinal));
        Assert.Contains(r.Verified, c => c.StartsWith("placed with", StringComparison.Ordinal));

        // By handle (an open, saved document): the second instance floats.
        var r2 = await InsertAsync(asm, box.Doc, [0, 0, 0]);
        Assert.Equal($"{box.Name}-2", r2.Component.Name);
        Assert.False(r2.Component.Fixed);
        Assert.Null(r2.Message);
        AssertPoint([0, 0, 0], r2.Component.OriginMm);
        AssertBox(r2.Component.Box, [0, 0, 0], [40, 10, 20]);

        var list = await Asm.ComponentListAsync(asm, false, 100, 0);
        Assert.Equal(2, list.Total);
        var first = list.Components.Single(c => c.Name == name);
        Assert.Equal(box.Path, first.Path, ignoreCase: true);
        Assert.Equal("resolved", first.Suppression);
        Assert.True(first.Visible);
        Assert.True(first.Fixed);
        Assert.Null(first.Children);
        Assert.Equal(0, first.Mates);
        AssertPoint([100, 200, 300], first.OriginMm);
        var page = await Asm.ComponentListAsync(asm, false, 1, 0);
        Assert.Single(page.Components);
        Assert.True(page.Truncated);
    }

    [Fact]
    public async Task Insert_with_doc_after_doc_new_of_a_part_says_the_target_is_still_that_part()
    {
        // S107: doc names the assembly but does not move the target; the re-activation warning says so.
        var box = await BoxAsync("tgtbox");
        string asm = await NewAssemblyAsync("asm_tgt");
        await NewPartAsync("tgt_part"); // the target and the active document are now this part
        var r = await InsertAsync(asm, box.Path, [0, 0, 0]);
        var warnings = r.Warnings ?? [];
        Assert.Contains(warnings, w => w.StartsWith("Re-activated", StringComparison.Ordinal));
        Assert.Contains(warnings, w => w.Contains("the target is still 'tgt_part_", StringComparison.Ordinal)
            && w.Contains("doc_activate", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Insert_with_a_rotation_puts_a_known_vertex_where_the_rotation_maps_it()
    {
        // The corner (40, 10, 20) of the box, turned 90° about +z and moved to (100, 0, 0), belongs at (90, 40, 20).
        // SOLIDWORKS' Measure and component box are independent of the ArrayData convention; the resolver's pick (the 'resolved'
        // echo) maps through Geometry/Xform, which assumes row vectors: this test settles that convention.
        var box = await BoxAsync("rotbox");
        string asm = await NewAssemblyAsync("asm_rot");
        var r = await InsertAsync(asm, box.Path, [100, 0, 0], Rot([0, 0, 1], 90), fixedState: false);
        string name = r.Component.Name;
        Assert.False(r.Component.Fixed); // the auto-fixed first component, floated on request
        Assert.Null(r.Message);
        AssertPoint([100, 0, 0], r.Component.OriginMm);
        AssertRows(RotZ90, r.Component.Rotation);
        AssertBox(r.Component.Box, [90, 0, 0], [100, 40, 20]);

        var m = await new MeasureService(S).MeasureAsync(asm,
            new EntityRef { Type = "vertex", Component = name, At = [40, 10, 20] }, new EntityRef { Name = "origin" });
        Assert.Equal(Math.Sqrt(90 * 90 + 40 * 40 + 20 * 20), m.DistanceMm!.Value, P);
        AssertPoint([90, 40, 20], m.DeltaMm?.Select(Math.Abs).ToArray());
        var pick = m.Resolved[0].PickMm;
        Assert.True(pick is not null && Math.Abs(pick[0] - 90) < P && Math.Abs(pick[1] - 40) < P && Math.Abs(pick[2] - 20) < P,
            $"Geometry/Xform maps the corner to [{string.Join(", ", pick ?? [])}], SOLIDWORKS has it at (90, 40, 20); " +
            "[110, -40, 20] would mean ArrayData holds the rotation for column vectors (Xform must transpose it).");
    }

    /// <summary>A 40 × 10 × 40 plate (y 0..10, centred in x and z) with a hole of <paramref name="diameterMm"/> along y through its origin.</summary>
    private async Task<PartFile> HolePlateAsync(string name, double diameterMm)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [
            new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 40, HeightMm = 40 },
            new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = diameterMm },
        ]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        Assert.Equal(16000 - Math.PI * diameterMm * diameterMm / 4 * 10, r.Verified.VolumeDeltaMm3, 0.05);
        return await SaveAsync(doc, name);
    }

    [Fact]
    public async Task Two_parallel_holes_in_an_assembly_measure_parallel_from_their_axes()
    {
        // S145: a Ø5.5 and a Ø5.2 hole on one axis (the second plate turned 90° about it, 20 mm up), and a third plate
        // turned 90° about x, its hole along z. SOLIDWORKS' Measure read IsParallel false for the coaxial pair; the axes
        // are read in assembly space (part space alone would make the third parallel too).
        var big = await HolePlateAsync("hole55", 5.5);
        var small = await HolePlateAsync("hole52", 5.2);
        string asm = await NewAssemblyAsync("asm_holes");
        string a = (await InsertAsync(asm, big.Path, [0, 0, 0])).Component.Name;
        string b = (await InsertAsync(asm, small.Path, [0, 20, 0], Rot([0, 1, 0], 90))).Component.Name;
        string c = (await InsertAsync(asm, small.Path, [100, 0, 0], Rot([1, 0, 0], 90))).Component.Name;
        var measure = new MeasureService(S);
        EntityRef Wall(string comp, double r) => new() { Type = "face", Component = comp, At = [r, 5, 0] };

        var ab = await measure.MeasureAsync(asm, Wall(a, 2.75), Wall(b, 2.6));
        Assert.True(ab.Parallel == true, $"parallel {ab.Parallel}");
        Assert.False(ab.Perpendicular);
        Assert.Equal(0, ab.AxisDistanceMm!.Value, P);
        // The third hole runs along z through (100, 0, 0): perpendicular to the first, 100 mm from its axis.
        var ac = await measure.MeasureAsync(asm, Wall(a, 2.75), Wall(c, 2.6));
        Assert.False(ac.Parallel);
        Assert.True(ac.Perpendicular);
        Assert.Equal(100, ac.AxisDistanceMm!.Value, P);
    }

    [Fact]
    public async Task A_partial_circular_edge_and_another_component_s_hole_measure_the_least_distance()
    {
        // S266 between components: a half cylinder of radius 5 turned 180° about y at x = -60, its round side away from the
        // Ø5.5 hole at the origin; the edge's nearest points are its ends, (-60, ±5), not its center, 60 from the axis.
        var plate = await HolePlateAsync("hole55_arc", 5.5);
        string doc = await NewPartAsync("half_round");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [
            new SketchEntity { Kind = "arc", Start = [0, -5], Mid = [5, 0], End = [0, 5] },
            new SketchEntity { Kind = "line", From = [0, 5], To = [0, -5] },
        ]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        var half = await SaveAsync(doc, "half_round");
        string asm = await NewAssemblyAsync("asm_arc");
        string a = (await InsertAsync(asm, plate.Path, [0, 0, 0])).Component.Name;
        string b = (await InsertAsync(asm, half.Path, [-60, 0, 0], Rot([0, 1, 0], 180))).Component.Name;
        var wall = new EntityRef { Type = "face", Component = a, At = [2.75, 5, 0] };
        var edge = new EntityRef { Type = "edge", Component = b, At = [5, 10, 0] };
        var measure = new MeasureService(S);
        foreach (var r in new[] { await measure.MeasureAsync(asm, edge, wall), await measure.MeasureAsync(asm, wall, edge) })
        {
            Assert.Equal(Math.Sqrt(60 * 60 + 5 * 5) - 2.75, r.DistanceMm!.Value, 1e-5);
            Assert.Equal(60, r.CenterDistanceMm!.Value, P);
        }
    }

    [Fact]
    public async Task Parallel_faces_of_two_components_give_their_normal_distance()
    {
        // S197 (a): Measure gave angle 0 and parallel, no distance. Cube b is turned 90° about +y (its -z face looks -x)
        // and stands 30 mm off a's +x face; c is offset sideways so that the faces do not overlap.
        var cube = await CubeAsync("cube_par");
        string asm = await NewAssemblyAsync("asm_par");
        string a = (await InsertAsync(asm, cube.Path, [0, 0, 0])).Component.Name;
        string b = (await InsertAsync(asm, cube.Path, [50, 0, 0], Rot([0, 1, 0], 90))).Component.Name;
        string c = (await InsertAsync(asm, cube.Path, [50, 40, 0], Rot([0, 1, 0], 90))).Component.Name;
        string d = (await InsertAsync(asm, cube.Path, [20, 0, 0], Rot([0, 1, 0], 90))).Component.Name; // touches a
        string e = (await InsertAsync(asm, cube.Path, [20, 30, 0], Rot([0, 1, 0], 90))).Component.Name; // on that plane, apart
        var measure = new MeasureService(S);
        var seen = new List<string>();
        var want = new List<string>();
        async Task Read(string what, EntityRef one, EntityRef two, double normal, double least)
        {
            foreach (var (order, x, y) in new[] { ("", one, two), (" reversed", two, one) })
            {
                var r = await measure.MeasureAsync(asm, x, y);
                want.Add($"{what}{order}: parallel True, normal {normal:0.####}, distance {least:0.####}");
                seen.Add($"{what}{order}: parallel {r.Parallel}, normal {r.NormalDistanceMm:0.####}, distance {r.DistanceMm:0.####}");
            }
        }
        EntityRef On(string comp, double x, double y, double z) => new() { Type = "face", Component = comp, At = [x, y, z] };
        var right = On(a, 10, 0, 0);
        await Read("facing", right, On(b, 0, 0, -10), 30, 30);
        await Read("offset", right, On(c, 0, 0, -10), 30, Math.Sqrt(30 * 30 + 20 * 20));
        await Read("coplanar", On(a, 0, 10, 0), On(b, 0, 10, 0), 0, 30);
        await Read("touching", right, On(d, 0, 0, -10), 0, 0);
        await Read("one plane, apart", right, On(e, 0, 0, -10), 0, 10);
        await Read("same way", right, On(b, 0, 0, 10), 50, 50);
        Assert.Equal(string.Join("\n", want), string.Join("\n", seen));
    }

    [Fact]
    public async Task Parallel_faces_of_two_bodies_of_a_part_give_their_normal_distance()
    {
        // S197 (a) in a part: two 10 mm cubes, x 0..10 / z 0..10 and x 40..50 / z 30..40.
        string doc = await NewPartAsync("two_blocks");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [
            new SketchEntity { Kind = "polyline", Closed = true, Points = [[0, 0, 0], [10, 0, 0], [10, 0, 10], [0, 0, 10]] },
            new SketchEntity { Kind = "polyline", Closed = true, Points = [[40, 0, 30], [50, 0, 30], [50, 0, 40], [40, 0, 40]] },
        ]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        var measure = new MeasureService(S);
        EntityRef At(double x, double y, double z) => new() { Type = "face", At = [x, y, z] };
        double diagonal = Math.Sqrt(30 * 30 + 20 * 20);
        var seen = new List<string>();
        var want = new List<string>();
        async Task Read(string what, EntityRef one, EntityRef two, double normal, double least)
        {
            foreach (var (order, x, y) in new[] { ("", one, two), (" reversed", two, one) })
            {
                var r = await measure.MeasureAsync(doc, x, y);
                want.Add($"{what}{order}: parallel True, normal {normal:0.####}, distance {least:0.####}");
                seen.Add($"{what}{order}: parallel {r.Parallel}, normal {r.NormalDistanceMm:0.####}, distance {r.DistanceMm:0.####}");
            }
        }
        await Read("offset", At(10, 5, 5), At(40, 5, 35), 30, diagonal);
        await Read("coplanar", At(5, 10, 5), At(45, 10, 35), 0, diagonal);
        await Read("overlapping", At(5, 10, 5), At(5, 0, 5), 10, 10);
        Assert.Equal(string.Join("\n", want), string.Join("\n", seen));
    }

    private static EntityRef Comp(string name) => new() { Type = "component", Name = name };

    private static EntityRef BodyOf(string component, string name) => new() { Type = "body", Component = component, Name = name };

    private static System.Text.Json.JsonElement Json(MeasureResult r) => System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(r)).RootElement;

    private static string Warned(MeasureResult r) => string.Join(" ", r.Warnings ?? []);

    [Fact]
    public async Task Two_components_measure_the_least_distance_over_their_bodies()
    {
        // S197 (b): a component was refused ("resolved to component"). Cube b is turned 45° about z, an edge toward a: its
        // nearest point is 10√2 from its axis. Shafts r 5 along +y, 30 apart, are 20 apart at their walls, not 30.
        var cube = await CubeAsync("cmp_cube");
        var shaft = await ShaftAsync("cmp_shaft");
        string body = (await new MeasureService(S).BodyListAsync(cube.Doc)).Bodies.Single().Name;
        string asm = await NewAssemblyAsync("asm_cmp");
        string a = (await InsertAsync(asm, cube.Path, [0, 0, 0])).Component.Name;
        string b = (await InsertAsync(asm, cube.Path, [50, 0, 0], Rot([0, 0, 1], 45))).Component.Name;
        string c = (await InsertAsync(asm, cube.Path, [0, 0, 70])).Component.Name;
        string s1 = (await InsertAsync(asm, shaft.Path, [0, 200, 0])).Component.Name;
        string s2 = (await InsertAsync(asm, shaft.Path, [30, 200, 0])).Component.Name;
        var measure = new MeasureService(S);
        var seen = new List<string>();
        var want = new List<string>();
        async Task Read(string what, EntityRef one, EntityRef two, double least)
        {
            foreach (var (order, x, y) in new[] { ("", one, two), (" reversed", two, one) })
            {
                var r = await measure.MeasureAsync(asm, x, y);
                want.Add($"{what}{order}: {least:0.####}");
                seen.Add($"{what}{order}: {r.DistanceMm:0.####}");
                Assert.True(r.Warnings is null or { Count: 0 }, $"{what}{order}: {Warned(r)}");
            }
        }
        double edge = 40 - 10 * Math.Sqrt(2);
        await Read("component, component", Comp(a), Comp(b), edge);
        await Read("component, named body", Comp(a), BodyOf(b, body), edge);
        await Read("named body, named body", BodyOf(a, body), BodyOf(b, body), edge);
        await Read("component, face", Comp(b), new EntityRef { Type = "face", Component = a, At = [10, 0, 0] }, edge);
        await Read("named body, face", BodyOf(b, body), new EntityRef { Type = "face", Component = a, At = [10, 0, 0] }, edge);
        // b's own planes are read where b stands: its right plane passes (50, 0, 0) square to (1, 1, 0)/√2.
        await Read("component, turned component's plane", Comp(a), Plane(b, "right"), (50 - 20) / Math.Sqrt(2));
        await Read("component, assembly's plane", Comp(b), new EntityRef { Name = "right" }, 50 - 10 * Math.Sqrt(2));
        await Read("component, component's origin", Comp(a), new EntityRef { Type = "origin", Component = b }, 40);
        await Read("component, vertex", Comp(a), new EntityRef { Type = "vertex", Component = b, At = [-10, 10, 10] }, edge);
        await Read("shaft, circular edge", Comp(s1), new EntityRef { Type = "edge", Component = s2, At = [-5, 30, 0] }, 20);
        await Read("parallel shafts", Comp(s1), Comp(s2), 20);
        await Read("parallel cubes", Comp(a), Comp(c), 50);
        Assert.Equal(string.Join("\n", want), string.Join("\n", seen));

        // The nearest faces are named in the order asked, with the planes' distance when they face each other.
        var j = Json(await measure.MeasureAsync(asm, Comp(c), Comp(a)));
        string Face(MeasureResult f) => f.Resolved[0].Id!;
        string ofC = Face(await measure.MeasureAsync(asm, new EntityRef { Type = "face", Component = c, At = [0, 0, -10] }, null));
        string ofA = Face(await measure.MeasureAsync(asm, new EntityRef { Type = "face", Component = a, At = [0, 0, 10] }, null));
        Assert.Equal([ofC, ofA], j.GetProperty("nearestFaces").EnumerateArray().Select(e => e.GetString()!));
        Assert.Equal(50, j.GetProperty("normalDistanceMm").GetDouble(), P);
        Assert.Equal([0, 0, -50], j.GetProperty("deltaMm").EnumerateArray().Select(e => Math.Round(e.GetDouble(), 6)));
        var f1 = Json(await measure.MeasureAsync(asm, Comp(c), new EntityRef { Type = "face", Component = a, At = [0, 0, 10] }));
        Assert.Equal(ofC, f1.GetProperty("nearestFace").GetString());

        // A component alone, and a component against what is its own, have no distance to give.
        foreach (var (x, y) in new (EntityRef, EntityRef?)[]
        {
            (Comp(a), null), (Comp(a), BodyOf(a, body)), (new EntityRef { Type = "face", Component = a, At = [10, 0, 0] }, Comp(a)),
        })
            Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(asm, x, y))).Code);
        // Without 'component' the name is a body of each cube.
        Assert.Equal(ErrorCodes.EntityAmbiguous, (await Assert.ThrowsAsync<SwException>(() =>
            measure.MeasureAsync(asm, new EntityRef { Type = "body", Name = body }, Comp(s1)))).Code);
        // A hidden component is measured where it stands, and said to be hidden.
        await Set(new() { Doc = asm, Component = c, Visible = false });
        var hid = await measure.MeasureAsync(asm, Comp(a), Comp(c));
        Assert.Equal(50, hid.DistanceMm!.Value, P);
        Assert.Contains("hidden", Warned(hid));
    }

    [Fact]
    public async Task A_component_s_body_is_measured_by_its_name_and_a_hidden_one_left_out()
    {
        // S203: {type:'body', component, name} was refused as the component's feature of that name. The part has the cubes
        // x -10..10 and x 30..50, at x + 100 in the assembly; the probe cube is at x -10..10.
        string doc = await NewPartAsync("two_named");
        foreach (double x in new double[] { 0, 40 })
        {
            await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
            await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [x, 0], WidthMm = 20, HeightMm = 20 }]);
            await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = 20, Merge = false });
        }
        var measure = new MeasureService(S);
        var rows = (await measure.BodyListAsync(doc)).Bodies.OrderBy(b => b.Box!.Min[0]).ToList();
        string left = rows[0].Name, right = rows[1].Name;
        var two = await SaveAsync(doc, "two_named");
        var cube = await CubeAsync("named_probe");
        string asm = await NewAssemblyAsync("asm_named");
        string t = (await InsertAsync(asm, two.Path, [100, 0, 0])).Component.Name;
        string near = (await InsertAsync(asm, cube.Path, [0, 0, 0])).Component.Name;
        string far = (await InsertAsync(asm, cube.Path, [200, 0, 0])).Component.Name;
        var face = new EntityRef { Type = "face", Component = near, At = [10, 0, 0] };
        Assert.Equal(80, (await measure.MeasureAsync(asm, BodyOf(t, left), face)).DistanceMm!.Value, P);
        Assert.Equal(120, (await measure.MeasureAsync(asm, face, BodyOf(t, right))).DistanceMm!.Value, P);
        Assert.Equal(20, (await measure.MeasureAsync(asm, BodyOf(t, left), BodyOf(t, right))).DistanceMm!.Value, P);
        var byId = await measure.MeasureAsync(asm, BodyOf(t, right), Comp(near));
        Assert.Equal(120, byId.DistanceMm!.Value, P);
        Assert.Equal(120, (await measure.MeasureAsync(asm, new EntityRef { Id = byId.Resolved[0].Id }, Comp(near))).DistanceMm!.Value, P);
        Assert.Equal(40, (await measure.MeasureAsync(asm, Comp(t), Comp(far))).DistanceMm!.Value, P);
        // Without the type the name is the feature's: the refusal names the form that reaches the body.
        var untyped = await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(asm, new EntityRef { Component = t, Name = left }, face));
        Assert.Contains("type:'body'", untyped.Hint ?? "");
        var none = await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(asm, BodyOf(t, "no such body"), face));
        Assert.Equal(ErrorCodes.EntityNotFound, none.Code);
        Assert.Contains(left, none.Hint ?? "");

        // A body hidden in its part is no longer reached by name, as in a part (S172), and is left out of the component, said.
        Assert.Equal(1, await TestHooks.HideLastBodyRawAsync(S, doc));
        Assert.Equal(ErrorCodes.EntityNotFound, (await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(asm, BodyOf(t, right), face))).Code);
        var shown = await measure.MeasureAsync(asm, Comp(t), Comp(far));
        Assert.Equal(80, shown.DistanceMm!.Value, P);
        Assert.Contains("hidden", Warned(shown));
    }

    [Fact]
    public async Task Touching_components_read_0_and_overlapping_ones_say_they_interfere()
    {
        // S197 (b): cubes 20: b touches a's +x face, c overlaps a by 20 × 20 × 5, the 6 mm cube lies wholly inside a, its skin
        // 7 from a's; a rod r 4 stands in a bore r 5, inside the plate's box and clear of it by 1.
        var cube = await CubeAsync("tch_cube");
        var small = await CubeAsync("tch_small", 6);
        var plate = await PlateAsync("tch_plate");
        string rodDoc = await NewPartAsync("tch_rod");
        await Sk.StartAsync(rodDoc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(rodDoc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 4 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = rodDoc, DepthMm = 10 });
        var rod = await SaveAsync(rodDoc, "tch_rod");
        string asm = await NewAssemblyAsync("asm_tch");
        string a = (await InsertAsync(asm, cube.Path, [0, 0, 0])).Component.Name;
        string b = (await InsertAsync(asm, cube.Path, [20, 0, 0])).Component.Name;
        string c = (await InsertAsync(asm, cube.Path, [0, 15, 0])).Component.Name;
        string d = (await InsertAsync(asm, small.Path, [0, 0, 0])).Component.Name;
        string p = (await InsertAsync(asm, plate.Path, [200, 0, 0])).Component.Name;
        string r = (await InsertAsync(asm, rod.Path, [200, 0, 0])).Component.Name;
        var measure = new MeasureService(S);
        foreach (var (x, y) in new[] { (a, b), (b, a) })
        {
            var touch = await measure.MeasureAsync(asm, Comp(x), Comp(y));
            Assert.Equal(0, touch.DistanceMm!.Value, P);
            Assert.DoesNotContain("overlap", Warned(touch));
            Assert.Equal(0, touch.NormalDistanceMm!.Value, P);
        }
        foreach (var (x, y, volume) in new[] { (a, c, "2000"), (c, a, "2000"), (a, d, "216"), (d, a, "216") })
        {
            var over = await measure.MeasureAsync(asm, Comp(x), Comp(y));
            Assert.Equal(0, over.DistanceMm!.Value, P);
            Assert.Contains("overlap", Warned(over));
            Assert.Contains($"{volume} mm³", Warned(over));
        }
        // A face of the inner cube is 7 from the outer one's skin, which is no clearance either.
        Assert.Contains("overlap", Warned(await measure.MeasureAsync(asm, new EntityRef { Type = "face", Component = d, At = [3, 0, 0] }, Comp(a))));
        foreach (var (x, y) in new[] { (p, r), (r, p) })
        {
            var clear = await measure.MeasureAsync(asm, Comp(x), Comp(y));
            Assert.Equal(1, clear.DistanceMm!.Value, P);
            Assert.DoesNotContain("overlap", Warned(clear));
        }
    }

    [Fact]
    public async Task A_subassembly_measures_over_its_parts_and_a_component_without_geometry_is_refused()
    {
        // S197 (b): the subassembly holds cubes at x 0 and 30, y 100; the probe cube stands at x 80, so the second is nearest,
        // 30 away, and once that is suppressed the first, 60 away.
        var cube = await CubeAsync("sub_cube");
        var light = await CubeAsync("sub_light");
        await Docs.CloseAsync(light.Doc, save: false, discard: true); // only a part with no window of its own goes lightweight
        string sub = await NewAssemblyAsync("sub_m");
        await InsertAsync(sub, cube.Path, [0, 0, 0]);
        await InsertAsync(sub, cube.Path, [30, 0, 0]);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"sub_m_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("top_m");
        string s = (await InsertAsync(top, saved.SavedTo!, [0, 100, 0])).Component.Name;
        string one = (await InsertAsync(top, cube.Path, [80, 100, 0])).Component.Name;
        string l = (await InsertAsync(top, light.Path, [200, 100, 0])).Component.Name;
        var measure = new MeasureService(S);
        foreach (var (x, y) in new[] { (s, one), (one, s) })
        {
            var r = await measure.MeasureAsync(top, Comp(x), Comp(y));
            Assert.Equal(30, r.DistanceMm!.Value, P);
            string second = $"{s}/{cube.Name}-2";
            Assert.Equal(x == s ? [second, one] : [one, second], Json(r).GetProperty("nearestComponents").EnumerateArray().Select(e => e.GetString()!));
        }
        Assert.Equal(90, (await measure.MeasureAsync(top, Comp(s), new EntityRef { Name = "top" })).DistanceMm!.Value, P);
        // A part inside it is a component like any other; against the subassembly that holds it there is no distance.
        Assert.Equal(60, (await measure.MeasureAsync(top, Comp($"{s}/{cube.Name}-1"), Comp(one))).DistanceMm!.Value, P);
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(top, Comp($"{s}/{cube.Name}-1"), Comp(s)))).Code);

        await Set(new() { Doc = top, Component = $"{s}/{cube.Name}-2", Suppressed = true });
        Assert.Equal(60, (await measure.MeasureAsync(top, Comp(s), Comp(one))).DistanceMm!.Value, P);
        await Set(new() { Doc = top, Component = s, Suppressed = true });
        var gone = await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(top, Comp(s), Comp(one)));
        Assert.Contains("suppressed", gone.Message);

        Assert.Equal(100, (await measure.MeasureAsync(top, Comp(l), Comp(one))).DistanceMm!.Value, P);
        await Set(new() { Doc = top, Component = l, Resolved = false });
        var unread = await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(top, Comp(l), Comp(one)));
        Assert.Contains("lightweight", unread.Message);
    }

    [Fact]
    public async Task Components_of_many_faces_measure_within_a_call()
    {
        // S197 (b): two plates of 150 faces (22 500 pairs), 25 apart, then turned 70° about x.
        string doc = await NewPartAsync("grid");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var es = new List<SketchEntity> { new() { Kind = "rectangle", Corners = [[0, 0], [120, 120]] } };
        for (int i = 0; i < 12; i++)
            for (int k = 0; k < 12; k++)
                es.Add(new() { Kind = "circle", Center = [5 + 10 * i, 5 + 10 * k], DiameterMm = 4 });
        await Sk.AddAsync(doc, [.. es]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 });
        var grid = await SaveAsync(doc, "grid");
        string asm = await NewAssemblyAsync("asm_grid");
        string a = (await InsertAsync(asm, grid.Path, [0, 0, 0])).Component.Name;
        string b = (await InsertAsync(asm, grid.Path, [5, 30, 3])).Component.Name;
        string c = (await InsertAsync(asm, grid.Path, [5, 200, 3], Rot([1, 0, 0], 70))).Component.Name;
        var measure = new MeasureService(S);
        var w = System.Diagnostics.Stopwatch.StartNew();
        Assert.Equal(25, (await measure.MeasureAsync(asm, Comp(a), Comp(b))).DistanceMm!.Value, P);
        Assert.Equal(25, (await measure.MeasureAsync(asm, Comp(a), new EntityRef { Type = "face", Component = b, At = [1, 0, -1] })).DistanceMm!.Value, P);
        Assert.Equal(Math.Sqrt(195 * 195 + 3 * 3), (await measure.MeasureAsync(asm, Comp(c), Comp(a))).DistanceMm!.Value, P);
        Assert.True(w.Elapsed.TotalSeconds < 20, $"three measures took {w.Elapsed.TotalSeconds:0.0} s");
    }

    [Fact]
    public async Task A_tilted_component_s_box_is_its_body_s_extremes()
    {
        // S52 (b): a shaft r 5 along +y (y 0..30) turned 45° about [1, 1, 0]. Its box was the part's box turned and
        // re-boxed; the cylinder's extremes are its ends ± r·sin(angle of the axis to each direction).
        var shaft = await ShaftAsync("tilted");
        string asm = await NewAssemblyAsync("asm_tilt");
        var r = await InsertAsync(asm, shaft.Path, [0, 0, 0], Rot([1, 1, 0], 45));
        double t = Math.PI / 4, c = Math.Cos(t), s = Math.Sin(t), k = Math.Sqrt(0.5);
        // Rodrigues: a = v cos t + (k × v) sin t + k (k · v)(1 − cos t), v = +y, k = [1, 1, 0]/√2.
        double[] a = [k * k * (1 - c), c + k * k * (1 - c), k * s];
        var min = new double[3];
        var max = new double[3];
        for (int i = 0; i < 3; i++)
        {
            double rim = 5 * Math.Sqrt(1 - a[i] * a[i]);
            min[i] = Math.Min(0, 30 * a[i]) - rim;
            max[i] = Math.Max(0, 30 * a[i]) + rim;
        }
        AssertBox(r.Component.Box, min, max, 1e-3);
        AssertBox((await ComponentAsync(asm, r.Component.Name)).Box, min, max, 1e-3);
        Assert.Null(r.Component.Box!.Approximate);
    }

    [Fact]
    public async Task Insert_refuses_unsaved_missing_and_foreign_files_and_needs_an_assembly()
    {
        string unsaved = await NewPartAsync("unsaved");
        var cube = await CubeAsync("negins");
        string asm = await NewAssemblyAsync("asm_negins");

        var ex1 = await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, unsaved));
        Assert.Equal(ErrorCodes.InvalidArgument, ex1.Code);
        Assert.Contains("saved", ex1.Message);
        var ex2 = await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, Path.Combine(_dir, "missing.sldprt")));
        Assert.Equal(ErrorCodes.IoError, ex2.Code);
        var ex3 = await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, Path.Combine(_dir, "part.igs")));
        Assert.Equal(ErrorCodes.InvalidArgument, ex3.Code);
        Assert.Equal(ErrorCodes.IoError, (await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, Path.Combine(_dir, "missing.step")))).Code);
        var ex4 = await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, cube.Path, rotation: Rot([0, 0, 0], 90)));
        Assert.Equal(ErrorCodes.InvalidArgument, ex4.Code);
        var ex5 = await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, cube.Path, configuration: "NoSuchConfig"));
        Assert.Equal(ErrorCodes.InvalidArgument, ex5.Code);
        Assert.Equal(0, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);

        // The assembly tools refuse a part document.
        Assert.Equal(ErrorCodes.WrongDocType, (await Assert.ThrowsAsync<SwException>(() => InsertAsync(cube.Doc, cube.Path))).Code);
        Assert.Equal(ErrorCodes.WrongDocType, (await Assert.ThrowsAsync<SwException>(() => Asm.ComponentListAsync(cube.Doc, false, 100, 0))).Code);
        Assert.Equal(ErrorCodes.WrongDocType, (await Assert.ThrowsAsync<SwException>(() => Asm.MateListAsync(cube.Doc, 100, 0))).Code);
        Assert.Equal(ErrorCodes.WrongDocType, (await Assert.ThrowsAsync<SwException>(() => Asm.InterferenceAsync(cube.Doc))).Code);
    }

    [Fact]
    public async Task Subassemblies_are_inserted_and_listed_with_their_children()
    {
        var cube = await CubeAsync("subcube");
        string sub = await NewAssemblyAsync("sub");
        await InsertAsync(sub, cube.Path, [0, 0, 0]);
        await InsertAsync(sub, cube.Path, [30, 0, 0]);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("top");
        var s = await InsertAsync(top, saved.SavedTo!, [0, 0, 100]);
        Assert.Equal(2, s.Component.Children);
        AssertPoint([0, 0, 100], s.Component.OriginMm);
        AssertBox(s.Component.Box, [-10, -10, 90], [40, 10, 110]);
        await InsertAsync(top, cube.Path, [-50, 0, 0]);

        Assert.Equal(2, (await Asm.ComponentListAsync(top, false, 100, 0)).Total);
        var all = await Asm.ComponentListAsync(top, allLevels: true, 100, 0);
        Assert.Equal(4, all.Total);
        var inner = all.Components.Where(c => c.Parent == s.Component.Name).ToList();
        Assert.Equal(2, inner.Count);
        Assert.All(inner, c => Assert.StartsWith(s.Component.Name + "/", c.Name));
        // A component inside a subassembly moves with it.
        var ex = await Assert.ThrowsAsync<SwException>(() => Move(new() { Doc = top, Component = inner[0].Name, TranslateMm = [1, 0, 0] }));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
    }

    // ------------------------------------------------------------------ asm_insert of a STEP (S61 a)

    [Fact]
    public async Task A_step_is_inserted_as_a_component_linked_to_the_file_with_its_solid()
    {
        // A STEP of a 20 mm cube (written from the part), inserted into an assembly: one component, one solid of 8000 mm³,
        // its box the cube's at the origin given.
        var cube = await CubeAsync("stepins");
        string step = Path.Combine(_dir, $"stepins_{_tag}.step");
        await new ExportService(S).ExportAsync(new ExportRequest { Doc = cube.Doc, Path = step, StepAp = 214 });
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);
        string asm = await NewAssemblyAsync("stepins_asm");

        var before = (await Docs.ListAsync()).Documents.Select(d => d.Handle).ToHashSet();
        AsmInsertResult r;
        try
        {
            r = await InsertAsync(asm, step, [50, 0, 0]);
        }
        finally
        {
            foreach (var d in (await Docs.ListAsync()).Documents.Where(d => !before.Contains(d.Handle) && d.Handle != asm))
                Track(d.Handle);
        }
        string dump = System.Text.Json.JsonSerializer.Serialize(r);
        Assert.True(r.ComponentCount == 1, dump);
        AssertPoint([50, 0, 0], r.Component.OriginMm);
        AssertBox(r.Component.Box, [40, -10, -10], [60, 10, 10]);
        Assert.Contains(r.Verified, c => c.Contains("1 solid body", StringComparison.Ordinal));
        Assert.Contains(r.Verified, c => c.Contains("3D Interconnect", StringComparison.Ordinal));
        var mass = await new MeasureService(S).MassAsync(asm, null);
        Assert.Equal(8000, mass.VolumeMm3, 0.5);
        // The part SOLIDWORKS makes for it lies beside the STEP, written at once (S61 a: the component then a plain reference).
        Assert.Equal(Path.Combine(_dir, $"stepins_{_tag}.step.SLDPRT"), r.Component.Path, ignoreCase: true);
        Assert.Contains(r.Component.Path!, r.Message);
        Assert.Contains("is written beside the STEP", r.Message);
        Assert.True(File.Exists(r.Component.Path), r.Message);

        // A STEP has no configurations to choose.
        var ex = await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, step, configuration: "Default"));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.Equal(1, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);

        // Saving the assembly keeps that part, with no warning of a missing component file.
        var saved = await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"stepins_asm_{_tag}.sldasm"), overwrite: false);
        Assert.True(File.Exists(r.Component.Path), $"{r.Component.Path} is gone after the assembly's save");
        Assert.DoesNotContain(saved.Warnings ?? [], w => w.Contains("missing", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_step_inserted_after_a_part_is_written_by_the_assemblys_save_and_resolves_on_reopen()
    {
        // S61 (a) again: a part first, the STEP after (not the first component, so not fixed): the assembly's save must
        // write the STEP's part beside the STEP, and the reopened assembly must find it.
        var block = await BoxAsync("stepafter_block");
        var cube = await CubeAsync("stepafter");
        string step = Path.Combine(_dir, $"stepafter_{_tag}.step");
        await new ExportService(S).ExportAsync(new ExportRequest { Doc = cube.Doc, Path = step, StepAp = 214 });
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);
        string asm = await NewAssemblyAsync("stepafter_asm");
        await InsertAsync(asm, block.Path);

        var before = (await Docs.ListAsync()).Documents.Select(d => d.Handle).ToHashSet();
        AsmInsertResult r;
        try
        {
            r = await InsertAsync(asm, step, [80, 0, 0]);
        }
        finally
        {
            foreach (var d in (await Docs.ListAsync()).Documents.Where(d => !before.Contains(d.Handle) && d.Handle != asm))
                Track(d.Handle);
        }
        Assert.Equal(2, r.ComponentCount);
        string part = r.Component.Path!;
        Assert.Equal(Path.Combine(_dir, $"stepafter_{_tag}.step.SLDPRT"), part, ignoreCase: true);

        string asmPath = Path.Combine(_dir, $"stepafter_asm_{_tag}.sldasm");
        // The part the insert made is the server's (doc_save and doc_close can act on it), not "the user's document".
        Assert.Contains((await Docs.ListAsync()).Documents,
            d => string.Equals(d.Path, part, StringComparison.OrdinalIgnoreCase) && d.Access == "owned");
        var saved = await Docs.SaveAsync(asm, "as", asmPath, overwrite: false);
        var docs = (await Docs.ListAsync()).Documents;
        string state = System.Text.Json.JsonSerializer.Serialize(saved) + " | open: " +
                       string.Join(", ", docs.Select(d => $"{d.Handle} '{d.Title}' {d.Access} dirty={d.Dirty}"));
        Assert.True(File.Exists(part), $"{part} was not written by the assembly's save: {state}");
        Assert.DoesNotContain(docs, d => d.Dirty && string.Equals(d.Path, part, StringComparison.OrdinalIgnoreCase));

        // Closed and reopened, the component still finds its part.
        await Docs.CloseAsync(asm, save: false, discard: true);
        var o = await new OpenService(S).OpenAsync(asmPath, false, null);
        _asms.Add(o.Document.Handle);
        Assert.True(o.MissingReferences is null, System.Text.Json.JsonSerializer.Serialize(o));
        var comps = (await Asm.ComponentListAsync(o.Document.Handle, false, 100, 0)).Components;
        var stepComp = Assert.Single(comps, c => string.Equals(c.Path, part, StringComparison.OrdinalIgnoreCase));
        Assert.Equal("resolved", stepComp.Suppression);
    }

    [Fact]
    public async Task A_step_from_a_subfolder_inserted_after_a_part_resolves_on_reopen_after_save_as()
    {
        // S61 (a) a third time, the scenario's case (g): a part first, the STEP from a subfolder of the assembly's folder,
        // doc_save as. The part was written beside the STEP, yet the assembly stored it in its own folder: lost on reopen.
        var block = await BoxAsync("stepsub_block");
        string step = await StepOfCubeAsync("stepsub", Path.Combine(_dir, "steps"));
        string asm = await NewAssemblyAsync("stepsub_asm");
        await InsertAsync(asm, block.Path);
        var ins = await InsertStepAsync(asm, step, [80, 0, 0]);
        string part = ins.Component.Path!;
        Assert.Equal(step + ".SLDPRT", part, ignoreCase: true);

        string asmPath = Path.Combine(_dir, $"stepsub_asm_{_tag}.sldasm");
        var saved = await Docs.SaveAsync(asm, "as", asmPath, overwrite: false);
        await AssertStepPartWrittenAndResolvedAsync(asm, asmPath, part, saved, ins);
    }

    [Fact]
    public async Task A_step_from_an_unrelated_folder_inserted_into_a_saved_assembly_resolves_on_reopen_after_save_in_place()
    {
        // S61 (a) a third time, the scenario's case (e): an assembly saved in its folder, the STEP from a folder beside it
        // inserted after a part, doc_save in place.
        var block = await BoxAsync("stepin_block");
        string step = await StepOfCubeAsync("stepin", Path.Combine(_dir, "vendor"));
        string asm = await NewAssemblyAsync("stepin_asm");
        await InsertAsync(asm, block.Path);
        Directory.CreateDirectory(Path.Combine(_dir, "asm"));
        string asmPath = Path.Combine(_dir, "asm", $"stepin_asm_{_tag}.sldasm");
        await Docs.SaveAsync(asm, "as", asmPath, overwrite: false);
        var ins = await InsertStepAsync(asm, step, [80, 0, 0]);
        string part = ins.Component.Path!;
        Assert.Equal(step + ".SLDPRT", part, ignoreCase: true);

        var saved = await Docs.SaveAsync(asm, "inPlace", null, overwrite: false);
        await AssertStepPartWrittenAndResolvedAsync(asm, asmPath, part, saved, ins);
    }

    /// <summary>A STEP of a 20 mm cube in <paramref name="dir"/> (the cube's part closed).</summary>
    private async Task<string> StepOfCubeAsync(string name, string dir)
    {
        var cube = await CubeAsync(name);
        Directory.CreateDirectory(dir);
        string step = Path.Combine(dir, $"{name}_{_tag}.step");
        await new ExportService(S).ExportAsync(new ExportRequest { Doc = cube.Doc, Path = step, StepAp = 214 });
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);
        return step;
    }

    /// <summary>asm_insert of a STEP, the documents it leaves open tracked for cleanup.</summary>
    private async Task<AsmInsertResult> InsertStepAsync(string asm, string step, double[] origin)
    {
        var before = (await Docs.ListAsync()).Documents.Select(d => d.Handle).ToHashSet();
        try
        {
            return await InsertAsync(asm, step, origin);
        }
        finally
        {
            foreach (var d in (await Docs.ListAsync()).Documents.Where(d => !before.Contains(d.Handle) && d.Handle != asm))
                Track(d.Handle);
        }
    }

    /// <summary>
    /// After the assembly's save: the STEP's part is on disk and clean, the save warned of nothing, the saved assembly
    /// references the part where it lies, and closed and reopened the assembly finds it (no missing reference, resolved).
    /// </summary>
    private async Task AssertStepPartWrittenAndResolvedAsync(string asm, string asmPath, string part, DocResult saved, AsmInsertResult ins)
    {
        var docs = (await Docs.ListAsync()).Documents;
        string state = $"insert: {ins.Component.Name} {ins.Message} {string.Join(" ", ins.Warnings ?? [])} | " +
                       System.Text.Json.JsonSerializer.Serialize(saved) + " | open: " +
                       string.Join(", ", docs.Select(d => $"{d.Handle} '{d.Title}' {d.Access} dirty={d.Dirty}"));
        Assert.True(File.Exists(part), $"{part} was not written by the assembly's save: {state}");
        Assert.DoesNotContain(docs, d => d.Dirty && string.Equals(d.Path, part, StringComparison.OrdinalIgnoreCase));
        Assert.True(saved.Warnings is null or { Count: 0 }, state);

        await Docs.CloseAsync(asm, save: false, discard: true);
        var o = await new OpenService(S).OpenAsync(asmPath, false, null);
        _asms.Add(o.Document.Handle);
        string reopened = System.Text.Json.JsonSerializer.Serialize(o) + " | save: " + state;
        Assert.True(o.MissingReferences is null, reopened);
        var comps = (await Asm.ComponentListAsync(o.Document.Handle, false, 100, 0)).Components;
        var stepComp = comps.SingleOrDefault(c => string.Equals(c.Path, part, StringComparison.OrdinalIgnoreCase));
        Assert.True(stepComp is { Suppression: "resolved" }, System.Text.Json.JsonSerializer.Serialize(comps) + " | " + reopened);
    }

    /// <summary>
    /// A STEP of a cube and a subassembly (the same cube, a box), opened as an assembly with nothing of the source left open:
    /// the import's handle and the full names of its subassembly and of the box in it. None of its parts has a file. Nothing is
    /// turned in the source: an import can lose a turn (S5).
    /// </summary>
    private async Task<(string Asm, string Sub, string Part)> NestedStepAsync(string name)
    {
        string h = await ImportAsync(await NestedStepFileAsync(name));
        var part = (await Asm.ComponentListAsync(h, true, 100, 0)).Components
            .Single(c => c.Name.Contains('/') && c.Name.Contains("_box", StringComparison.Ordinal));
        return (h, part.Name.Split('/')[0], part.Name);
    }

    /// <summary>The STEP of <see cref="NestedStepAsync"/>, not opened: in <paramref name="folder"/>, away from the source's files, when given.</summary>
    private async Task<string> NestedStepFileAsync(string name, string? folder = null)
    {
        var box = await BoxAsync(name + "_box");
        var cube = await CubeAsync(name + "_cube");
        string sub = await NewAssemblyAsync(name + "_sub");
        await InsertAsync(sub, cube.Path, [0, 0, 0]);
        await InsertAsync(sub, box.Path, [12, 34, 56]);
        string subFile = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"{name}_sub_{_tag}.sldasm"), false)).SavedTo!;
        string top = await NewAssemblyAsync(name + "_top");
        await InsertAsync(top, cube.Path, [-50, 0, 0]);
        await InsertAsync(top, subFile, [100, -20, 7]);
        string step = Directory.CreateDirectory(Path.Combine(_dir, folder ?? "")).FullName;
        step = Path.Combine(step, $"{name}_{_tag}.step");
        await new ExportService(S).ExportAsync(new ExportRequest { Doc = top, Path = step, StepAp = 214 });
        foreach (var h in new[] { top, sub, box.Doc, cube.Doc }) await Docs.CloseAsync(h, save: false, discard: true);
        return step;
    }

    /// <summary>doc_open of a STEP, what it leaves open closed after the test; the import's handle.</summary>
    private async Task<string> ImportAsync(string step)
    {
        var before = (await Docs.ListAsync()).Documents.Select(d => d.Handle).ToHashSet();
        var r = await new OpenService(S).OpenAsync(step, false, null);
        _asms.Add(r.Document.Handle);
        foreach (var d in (await Docs.ListAsync()).Documents.Where(d => !before.Contains(d.Handle) && d.Handle != r.Document.Handle)) Track(d.Handle);
        return r.Document.Handle;
    }

    [Fact]
    public async Task Insert_like_a_suppressed_part_inside_an_imported_subassembly_takes_its_place_in_the_assembly()
    {
        // S186 (a). The subassembly is turned and moved, so the part's place in it is not its place in the assembly.
        var (asm, sub, part) = await NestedStepAsync("like");
        async Task<AsmComponentInfo> At(string name) => (await Asm.ComponentListAsync(asm, true, 100, 0)).Components.Single(c => c.Name == name);
        double[] sub0 = (await At(sub)).OriginMm!, part0 = (await At(part)).OriginMm!;
        double[] local = [part0[0] - sub0[0], part0[1] - sub0[1], part0[2] - sub0[2]];
        await Set(new AsmComponentSetRequest { Doc = asm, Component = part, Suppressed = true });
        await Move(new AsmMoveRequest { Doc = asm, Component = sub, TranslateMm = [15, 25, -35], Rotation = Rot([1, 2, 3], 40), Absolute = true });
        var r = (await At(sub)).Rotation!;
        double[] want = [.. new[] { 15.0, 25, -35 }.Select((t, i) => t + r[i][0] * local[0] + r[i][1] * local[1] + r[i][2] * local[2])];
        Assert.True(Math.Abs(want[0] - local[0]) > 1, $"the part's place in its subassembly [{string.Join(", ", local)}] must differ");

        var l = await LAsync("like_new");
        int before = (await Asm.ComponentListAsync(asm, false, 100, 0)).Total;
        var n = await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = l.Path, Like = part });
        AssertPoint(want, n.Component.OriginMm);
        AssertRows(r, n.Component.Rotation, 1e-6);
        Assert.Equal(before + 1, n.ComponentCount);
        Assert.Contains(n.Verified, v => v.Contains($"'{part}'", StringComparison.Ordinal));
        Assert.Equal("suppressed", (await At(part)).Suppression);
    }

    [Fact]
    public async Task Insert_like_with_a_place_of_its_own_or_no_such_component_is_refused()
    {
        var box = await BoxAsync("likebox");
        string asm = await NewAssemblyAsync("asm_like");
        string first = (await InsertAsync(asm, box.Path, [10, 20, 30], Rot([1, 2, 3], 40))).Component.Name;
        async Task<string> Code(AsmInsertRequest q) => (await Assert.ThrowsAsync<SwException>(() => Asm.InsertAsync(q))).Code;
        var like = new AsmInsertRequest { Doc = asm, Path = box.Path, Like = first };
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(like with { OriginMm = [0, 0, 0] }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(like with { Rotation = Rot([0, 0, 1], 90) }));
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(like with { Like = "nothing-1" }));
        Assert.Equal(1, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);
    }

    [Fact]
    public async Task A_step_part_with_no_file_is_said_to_be_lost_when_suppressed_and_when_asked_back()
    {
        // S186 (b): the import's parts are in memory only, and SOLIDWORKS drops one with its last instance suppressed.
        var (asm, sub, part) = await NestedStepAsync("lost");
        string cube = (await Asm.ComponentListAsync(asm, true, 100, 0)).Components
            .Single(c => c.Name.StartsWith(sub + "/", StringComparison.Ordinal) && c.Name != part).Name;
        var kept = await Set(new AsmComponentSetRequest { Doc = asm, Component = cube, Suppressed = true }); // the top-level cube holds its document
        Assert.DoesNotContain(kept.Warnings ?? [], w => w.Contains("not on disk", StringComparison.Ordinal));
        Assert.Equal("resolved", (await Set(new AsmComponentSetRequest { Doc = asm, Component = cube, Suppressed = false })).Component.Suppression);

        var gone = await Set(new AsmComponentSetRequest { Doc = asm, Component = part, Suppressed = true });
        var e = await Assert.ThrowsAsync<SwException>(() => Set(new AsmComponentSetRequest { Doc = asm, Component = part, Suppressed = false }));
        TestContext.Current.SendDiagnosticMessage(string.Join(" | ", gone.Warnings ?? []) + " || " + e.ToAgentText());
        Assert.Contains("not on disk", e.Message, StringComparison.Ordinal);
        Assert.Equal(ErrorCodes.IoError, e.Code);
        Assert.Contains(gone.Warnings ?? [], w => w.Contains("not on disk", StringComparison.Ordinal) && w.Contains($"'{part}'", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_virtual_part_suppressed_resolves_again()
    {
        // S186 (b): a virtual part keeps a file of its own in SOLIDWORKS' temp folder.
        var box = await BoxAsync("virtres");
        string asm = await NewAssemblyAsync("asm_virtres");
        await TestHooks.MakeVirtualAsync(S, asm, (await InsertAsync(asm, box.Path)).Component.Name);
        string v = (await Asm.ComponentListAsync(asm, true, 100, 0)).Components.Single().Name;
        var off = await Set(new AsmComponentSetRequest { Doc = asm, Component = v, Suppressed = true });
        Assert.Equal("suppressed", off.Component.Suppression);
        Assert.DoesNotContain(off.Warnings ?? [], w => w.Contains("not on disk", StringComparison.Ordinal));
        Assert.Equal("resolved", (await Set(new AsmComponentSetRequest { Doc = asm, Component = v, Suppressed = false })).Component.Suppression);
    }

    // ------------------------------------------------------------------ doc_open of a STEP that comes in as an assembly (S61 b, c)

    [Fact]
    public async Task A_step_imported_as_an_assembly_counts_bodies_through_its_components_and_names_what_it_left_open()
    {
        // A STEP with a product structure (here: written from an assembly of one 20 mm cube) comes in as an assembly.
        var cube = await CubeAsync("stepone");
        string asm = await NewAssemblyAsync("stepone_asm");
        await InsertAsync(asm, cube.Path);
        string step = Path.Combine(_dir, $"stepone_{_tag}.step");
        await new ExportService(S).ExportAsync(new ExportRequest { Doc = asm, Path = step, StepAp = 214 });
        Assert.False(await TestHooks.NumbersCutAsync(S, asm)); // S336: an assembly's export leaves nothing behind either
        await Docs.CloseAsync(asm, save: false, discard: true); // nothing of the source left open under the names the import uses
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);

        var before = (await Docs.ListAsync()).Documents.Select(d => d.Handle).ToHashSet();
        var r = await new OpenService(S).OpenAsync(step, false, null);
        _asms.Add(r.Document.Handle);
        var after = (await Docs.ListAsync()).Documents;
        var others = after.Where(d => !before.Contains(d.Handle) && d.Handle != r.Document.Handle).ToList();
        foreach (var d in others) Track(d.Handle);
        string dump = System.Text.Json.JsonSerializer.Serialize(r) + " | new documents: " +
                      string.Join(", ", others.Select(d => $"{d.Handle} '{d.Title}' {d.Type} {d.Access} loadedBy={d.LoadedBy}"));

        Assert.True(r.Document.Type == "assembly", dump);
        Assert.True(r.Imported!.Components == 1, dump);
        Assert.True(r.Imported.SolidBodies == 1, dump);   // read 0 before S61 (b)
        Assert.Equal(0, r.Imported.SurfaceBodies);
        Assert.Equal(8000, r.Imported.VolumeMm3!.Value, V);
        Assert.Contains("1 component(s) (1 solid body)", r.Message);
        // SOLIDWORKS 2023 also leaves an empty part ("Part2") open; the result names every such document (S61 c), and not the
        // component's own, which is the server's and listed too (S305).
        string own = (await Asm.ComponentListAsync(r.Document.Handle, false, 100, 0)).Components[0].Path!;
        var ownDoc = Assert.Single(others, d => string.Equals(d.Path, own, StringComparison.OrdinalIgnoreCase));
        Assert.Equal("owned", ownDoc.Access);
        others.Remove(ownDoc);
        Assert.True(others.Count == (r.Imported.OtherDocuments?.Count ?? 0), dump);
        foreach (var d in others)
        {
            Assert.Contains(r.Imported.OtherDocuments!, o => o.StartsWith($"{d.Handle} '{d.Title}'", StringComparison.Ordinal));
            Assert.Contains(d.Handle, r.Message);
            Assert.Equal("owned", d.Access);
        }
        // Closing the empty part leaves the import whole.
        foreach (var d in others) await Docs.CloseAsync(d.Handle, save: false, discard: true);
        var comps = await Asm.ComponentListAsync(r.Document.Handle, false, 100, 0);
        Assert.Equal(1, comps.Total);
        AssertBox(comps.Components[0].Box, [-10, -10, -10], [10, 10, 10]);
    }

    [Fact]
    public async Task A_turned_shaft_in_an_assembly_s_step_imports_as_a_solid_with_its_turn_and_the_box_of_its_faces()
    {
        // S5, S337: with the state a STEP export leaves put back before the import, the shaft comes in whole; till then:
        // S52, the STEP case of 2026-11-14: a cube and a shaft r 5 × 30 turned 45° about [1, 1, 0], written to STEP and
        // opened. SOLIDWORKS 2023 brought the shaft in as 3 surface bodies at the identity, its turn lost and its two
        // caps bounded by two spline curves out to x 6, z 5.43 (S5, the import). Its row's box must be those faces'
        // extremes, or say it is approximate. Oracle: the faces' tessellation (within its chord tolerance).
        var cube = await CubeAsync("stepcyl_cube");
        var shaft = await ShaftAsync("stepcyl_shaft");
        string asm = await NewAssemblyAsync("stepcyl_asm");
        await InsertAsync(asm, cube.Path, [40, 0, 0]);
        await InsertAsync(asm, shaft.Path, [0, 0, 0], Rot([1, 1, 0], 45));
        string step = Path.Combine(_dir, $"stepcyl_{_tag}.step");
        await new ExportService(S).ExportAsync(new ExportRequest { Doc = asm, Path = step, StepAp = 214 });
        Assert.True(await TestHooks.StepExportRawAsync(S, asm, Path.Combine(_dir, $"stepcyl_{_tag}_raw.step"))); // the state, as the user's own export leaves it
        await Docs.CloseAsync(asm, save: false, discard: true);
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);
        await Docs.CloseAsync(shaft.Doc, save: false, discard: true);

        var before = (await Docs.ListAsync()).Documents.Select(d => d.Handle).ToHashSet();
        var r = await new OpenService(S).OpenAsync(step, false, null);
        _asms.Add(r.Document.Handle);
        foreach (var d in (await Docs.ListAsync()).Documents.Where(d => !before.Contains(d.Handle) && d.Handle != r.Document.Handle))
            Track(d.Handle);
        // S297: a STEP with an assembly structure keeps the translator that can cut numbers at the decimal point; S337: not here.
        Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("2.75 is read as 2", StringComparison.Ordinal));
        Assert.True(r.Imported is { SolidBodies: 2, SurfaceBodies: 0 } && Math.Abs(r.Imported.VolumeMm3!.Value - (8000 + 750 * Math.PI)) < 0.01,
            $"{r.Imported!.SolidBodies} solid and {r.Imported.SurfaceBodies} surface bodies, volume {r.Imported.VolumeMm3}");
        var row = (await Asm.ComponentListAsync(r.Document.Handle, false, 100, 0)).Components
            .Single(c => c.Name.Contains("stepcyl_shaft", StringComparison.OrdinalIgnoreCase));
        double half = Math.Sqrt(0.5), up = (1 + half) / 2, side = (1 - half) / 2;
        Assert.Equal([up, side, 0.5, side, up, -0.5, -0.5, 0.5, half], row.Rotation!.SelectMany(x => x), (a, b) => Math.Abs(a - b) < 1e-6);
        Assert.NotNull(row.Box);
        if (row.Box.Approximate == true) return;
        var tess = await TestHooks.TessBoxAsync(S, r.Document.Handle, row.Name);
        AssertBox(row.Box, tess[..3], tess[3..], 0.05);
        for (int i = 0; i < 3; i++)
            Assert.True(row.Box.Min[i] <= tess[i] + 1e-6 && row.Box.Max[i] >= tess[i + 3] - 1e-6,
                $"box [{string.Join(", ", row.Box.Min)}] .. [{string.Join(", ", row.Box.Max)}] does not hold the faces' " +
                $"tessellation [{string.Join(", ", tess)}]");
    }

    // ------------------------------------------------------------------ whose an import's documents are (S187 a, b)

    /// <summary>The files an assembly's components (all levels) name, each once.</summary>
    private async Task<List<string>> ComponentFilesAsync(string asm) =>
        (await Asm.ComponentListAsync(asm, true, 100, 0)).Components.Select(c => c.Path!).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>doc_list's rows of a file, as "D5 owned dirty".</summary>
    private async Task<List<string>> RowsOf(string file) =>
        (await Docs.ListAsync()).Documents.Where(d => string.Equals(d.Path, file, StringComparison.OrdinalIgnoreCase))
            .Select(d => $"{d.Handle} {d.Access}{(d.Dirty ? " dirty" : "")}").ToList();

    /// <summary>A file's bytes, also while SOLIDWORKS has it open.</summary>
    private static byte[] Bytes(string file)
    {
        using var f = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var m = new MemoryStream();
        f.CopyTo(m);
        return m.ToArray();
    }

    /// <summary>A part file nobody has open, its document closed: it stands for a file of the user's.</summary>
    private async Task<string> UsersFileAsync(string name)
    {
        var l = await LAsync(name);
        await Docs.CloseAsync(l.Doc, save: false, discard: true);
        return l.Path;
    }

    [Fact]
    public async Task A_step_assembly_with_a_part_suppressed_is_saved_with_its_other_parts()
    {
        // S187 (a). With a component suppressed SOLIDWORKS' save writes none of the import's parts, and the server took them
        // for the user's: the top file alone was written, one warning a component.
        var (asm, _, part) = await NestedStepAsync("impsave");
        string lost = (await Asm.ComponentListAsync(asm, true, 100, 0)).Components.Single(c => c.Name == part).Path!;
        var files = await ComponentFilesAsync(asm);
        Assert.Equal(3, files.Count);
        Assert.DoesNotContain(files, File.Exists);
        await Set(new AsmComponentSetRequest { Doc = asm, Component = part, Suppressed = true });

        var saved = await Docs.SaveAsync(asm, "as", Path.Combine(_dir, "out", $"impsave_{_tag}.sldasm"), overwrite: false);
        string dump = System.Text.Json.JsonSerializer.Serialize(saved);
        foreach (string f in files.Where(f => f != lost)) Assert.True(File.Exists(f), $"{f} was not written: {dump}");
        // The suppressed part is in no memory and no file (S186 b): the one warning left.
        string w = Assert.Single(saved.Warnings ?? []);
        Assert.Contains(Path.GetFileName(lost), w, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("not loaded", w, StringComparison.Ordinal);
        foreach (string f in files.Where(f => f != lost)) Assert.Contains(Path.GetFileName(f), saved.Message ?? "", StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task A_form_of_an_import_s_part_saved_to_a_file_names_the_part_file_it_wrote()
    {
        // S298: an import's parts have no file yet. The one moved is written, so that the subassembly's file finds it, and said so.
        string asm = await ImportAsync(await NestedStepFileAsync("impform", "vendor"));
        async Task<AsmComponentInfo> Cube() => (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.Single(c => c.Name.Contains("_cube", StringComparison.Ordinal));
        string file = (await Cube()).Path!;
        Assert.False(File.Exists(file));
        // A file put at the part's path since is not written over.
        File.Copy(await UsersFileAsync("impform_l"), file);
        byte[] was = Bytes(file);
        string there = Path.Combine(_dir, "out", $"impform_no_{_tag}.sldasm"), sub = Path.Combine(_dir, "out", $"impform_new_{_tag}.sldasm");
        string cube = (await Cube()).Name;
        var ex = await Record.ExceptionAsync(() => Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = [cube], SaveTo = there }));
        Assert.True(was.SequenceEqual(Bytes(file)), $"the file put at the part's path was written over ({ex?.Message ?? "no error"})");
        Assert.Equal(ErrorCodes.IoError, Assert.IsType<SwException>(ex).Code);
        Assert.False(File.Exists(there));
        File.Delete(file);

        cube = (await Cube()).Name;
        var r = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = [cube], SaveTo = sub });
        Assert.True(File.Exists(file), Dump(r));
        Assert.Contains(r.Warnings ?? [], w => w.Contains(Path.GetFileName(file), StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task A_step_assembly_s_parts_are_the_server_s_when_imported_and_when_opened_again()
    {
        // S187 (a) and (b): edited with no allowEdit after the import, and again once saved, closed and opened.
        var (asm, _, part) = await NestedStepAsync("impown");
        var files = await ComponentFilesAsync(asm);
        foreach (string f in files) Assert.EndsWith("owned dirty", Assert.Single(await RowsOf(f)), StringComparison.Ordinal);
        // A server started again takes them as its own too.
        using (var again = new SwSession(SwOptions.FromEnvironment()))
        {
            await again.ConnectAsync(launch: false);
            var seen = await TestHooks.ComponentAccessAsync(again, (await Docs.ListAsync()).Documents.Single(d => d.Handle == asm).Title);
            Assert.Equal(4, seen.Count);
            Assert.All(seen, x => Assert.EndsWith(" Owned", x, StringComparison.Ordinal));
        }
        string file = (await Asm.ComponentListAsync(asm, true, 100, 0)).Components.Single(c => c.Name == part).Path!;
        var props = new PropertiesService(S);
        await props.PropSetAsync((await RowsOf(file))[0].Split(' ')[0], "Note", "imported");
        // A part saved alone, before its assembly has a file.
        await Docs.SaveAsync((await RowsOf(file))[0].Split(' ')[0], "inPlace", null, overwrite: false);
        Assert.True(File.Exists(file), file);

        string asmPath = Path.Combine(_dir, "out", $"impown_{_tag}.sldasm");
        var saved = await Docs.SaveAsync(asm, "as", asmPath, overwrite: false);
        Assert.DoesNotContain(saved.Warnings ?? [], w => !w.StartsWith("Re-activated", StringComparison.Ordinal));
        foreach (string f in files) Assert.EndsWith(" owned", Assert.Single(await RowsOf(f)), StringComparison.Ordinal);
        await Docs.CloseAsync(asm, save: false, discard: true);
        await Docs.CloseAsync((await RowsOf(file))[0].Split(' ')[0], save: false, discard: true); // its own save gave it a window
        foreach (string f in files) Assert.Empty(await RowsOf(f));

        var o = await new OpenService(S).OpenAsync(asmPath, false, null);
        _asms.Add(o.Document.Handle);
        Assert.Null(o.MissingReferences);
        foreach (string f in files) Assert.EndsWith(" owned", Assert.Single(await RowsOf(f)), StringComparison.Ordinal);
        string h = (await RowsOf(file))[0].Split(' ')[0];
        await props.PropSetAsync(h, "Note", "reopened");
        await Docs.SaveAsync(h, "inPlace", null, overwrite: false);
        Assert.Equal("reopened", (await props.PropListAsync(h)).Properties.Single(p => p.Name == "Note").Value);
        Assert.EndsWith(" owned", Assert.Single(await RowsOf(file)), StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_import_beside_the_user_s_part_leaves_it_foreign_and_as_it_was()
    {
        // The user's file has the name the STEP gives one of its parts, and is open.
        string step = await NestedStepFileAsync("impuser", "vendor");
        string users = Path.Combine(_dir, "vendor", $"impuser_cube_{_tag}.sldprt");
        File.Copy(await UsersFileAsync("impuser_l"), users);
        byte[] was = Bytes(users);
        string title = await TestHooks.OpenRawAsync(S, users);
        try
        {
            string asm = await ImportAsync(step);
            var files = await ComponentFilesAsync(asm);
            Assert.DoesNotContain(users, files, StringComparer.OrdinalIgnoreCase);
            foreach (string f in files) Assert.EndsWith("owned dirty", Assert.Single(await RowsOf(f)), StringComparison.Ordinal);
            string row = Assert.Single(await RowsOf(users));
            Assert.EndsWith(" foreign", row, StringComparison.Ordinal);
            await Docs.SaveAsync(asm, "as", Path.Combine(_dir, "out", $"impuser_{_tag}.sldasm"), overwrite: false);
            Assert.All(files, f => Assert.True(File.Exists(f), f));
            Assert.True(was.SequenceEqual(Bytes(users)), "the user's file was written");
            Assert.Equal(row, Assert.Single(await RowsOf(users)));
            Assert.Equal(ErrorCodes.NotOwned, (await Assert.ThrowsAsync<SwException>(() =>
                new PropertiesService(S).PropSetAsync(row.Split(' ')[0], "Note", "x"))).Code);
        }
        finally { await TestHooks.CloseRawAsync(S, title); }
    }

    [Fact]
    public async Task A_save_that_would_write_an_import_s_part_over_a_file_put_there_since_is_refused()
    {
        string users = await UsersFileAsync("impover_l");
        string asm = await ImportAsync(await NestedStepFileAsync("impover", "vendor"));
        string file = (await ComponentFilesAsync(asm)).Single(f => f.Contains("impover_box", StringComparison.OrdinalIgnoreCase));
        File.Copy(users, file);
        byte[] was = Bytes(file);
        string outFile = Path.Combine(_dir, "out", $"impover_{_tag}.sldasm");
        foreach (string mode in new[] { "as", "copy" })
        {
            var ex = await Record.ExceptionAsync(() => Docs.SaveAsync(asm, mode, outFile, overwrite: false));
            Assert.True(was.SequenceEqual(Bytes(file)), $"mode {mode}: the file put at the part's path was written over ({ex?.Message ?? "no error"})");
            Assert.Equal(ErrorCodes.IoError, Assert.IsType<SwException>(ex).Code);
            Assert.Contains(Path.GetFileName(file), ex.Message, StringComparison.OrdinalIgnoreCase);
            Assert.False(File.Exists(outFile), $"mode {mode} wrote the assembly");
        }
        // The part's own save would do the same.
        string part = (await RowsOf(file)).Single(r => r.Contains(" owned", StringComparison.Ordinal)).Split(' ')[0];
        Assert.Equal(ErrorCodes.IoError, (await Assert.ThrowsAsync<SwException>(() => Docs.SaveAsync(part, "inPlace", null, overwrite: false))).Code);
        Assert.True(was.SequenceEqual(Bytes(file)));

        File.Delete(file);
        await Docs.SaveAsync(asm, "as", outFile, overwrite: false);
        Assert.True(File.Exists(file), "with the file gone the save writes the part");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task The_user_s_own_import_of_the_same_step_stays_the_user_s(bool usersFirst)
    {
        // Two imports of one STEP give their parts the same paths, with no file at them: a path does not tell whose a part is.
        string step = await NestedStepFileAsync("imptwice", "vendor");
        var before = (await Docs.ListAsync()).Documents.Select(d => d.Handle).ToHashSet();
        string raw = "", mine = "";
        try
        {
            if (!usersFirst) mine = await ImportAsync(step);
            raw = await TestHooks.ImportRawAsync(S, step);
            string users = (await Docs.ListAsync()).Documents.Single(d => d.Title == raw).Handle;
            if (!usersFirst) await Docs.ActivateAsync(mine, allowEdit: false);
            else
            {
                await ComponentFilesAsync(users);
                var o = await new OpenService(S).OpenAsync(step, false, null);
                _asms.Add(mine = o.Document.Handle);
                Assert.Contains(o.Warnings ?? [], w => w.Contains("foreign", StringComparison.Ordinal));
            }
            await ComponentFilesAsync(users);
            Assert.Equal("foreign", (await Docs.ListAsync()).Documents.Single(d => d.Handle == users).Access);
            // The user's parts: never owned. The server's: owned when it imported first, else foreign, as they cannot be told apart.
            var owned = await TestHooks.ComponentAccessAsync(S, users);
            Assert.All(owned, x => Assert.EndsWith(" Foreign", x, StringComparison.Ordinal));
            Assert.All(await TestHooks.ComponentAccessAsync(S, mine), x => Assert.EndsWith(usersFirst ? " Foreign" : " Owned", x, StringComparison.Ordinal));
        }
        finally
        {
            if (mine.Length > 0) try { await Docs.CloseAsync(mine, save: false, discard: true); } catch (SwException) { /* closed */ }
            if (raw.Length > 0) await TestHooks.CloseRawAsync(S, raw);
            foreach (var d in (await Docs.ListAsync()).Documents.Where(d => !before.Contains(d.Handle))) await TestHooks.CloseRawAsync(S, d.Title);
        }
    }

    [Fact]
    public async Task A_file_put_at_the_path_of_an_import_that_was_never_saved_is_the_user_s()
    {
        // S62 (d) takes a file the server owned as its own again; an import closed unsaved owned a path, never a file.
        string users = await UsersFileAsync("impgone_l");
        string asm = await ImportAsync(await NestedStepFileAsync("impgone", "vendor"));
        string file = (await ComponentFilesAsync(asm)).Single(f => f.Contains("impgone_box", StringComparison.OrdinalIgnoreCase));
        Assert.EndsWith("owned dirty", Assert.Single(await RowsOf(file)), StringComparison.Ordinal);
        await Docs.CloseAsync(asm, save: false, discard: true);
        File.Copy(users, file);
        string host = await NewAssemblyAsync("impgone_host");
        await InsertAsync(host, file);
        Assert.Contains(" foreign", Assert.Single(await RowsOf(file)), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Insert_of_a_step_with_an_assembly_structure_is_refused_with_the_reason_and_leaves_nothing()
    {
        // S5: 3D Interconnect, the only way a STEP goes in as a component, puts every part of it at the origin, unturned.
        string step = await NestedStepFileAsync("insasm", "vendor");
        string asm = await NewAssemblyAsync("insasm_host");
        var before = (await Docs.ListAsync()).Documents.Select(d => d.Title).Order().ToList();
        try
        {
            var ex = await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, step, [200, 0, 0]));
            Assert.True(ex.Code == ErrorCodes.NotSupported, ex.ToAgentText());
            Assert.Contains("origin", ex.Message, StringComparison.Ordinal);
            Assert.Contains("doc_open", ex.Hint ?? "", StringComparison.Ordinal);
            Assert.Equal(0, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);
            Assert.Equal(before, (await Docs.ListAsync()).Documents.Select(d => d.Title).Order().ToList());
            Assert.Equal([step], Directory.EnumerateFiles(Path.GetDirectoryName(step)!));
        }
        finally
        {
            await Docs.CloseAsync(asm, save: false, discard: true);
            foreach (var d in (await Docs.ListAsync()).Documents.Where(d => !before.Contains(d.Title))) await TestHooks.CloseRawAsync(S, d.Title);
        }
    }

    [Fact]
    public async Task Insert_of_a_step_whose_part_file_is_the_user_s_is_refused_and_the_file_kept()
    {
        // SOLIDWORKS names the STEP's part "<step>.SLDPRT" even when that file is there, and the assembly's save writes over it.
        string step = await StepOfCubeAsync("insover", Path.Combine(_dir, "vendor"));
        string file = step + ".SLDPRT";
        File.Copy(await UsersFileAsync("insover_l"), file);
        byte[] was = Bytes(file);
        string asm = await NewAssemblyAsync("insover_host");
        var ex = await Record.ExceptionAsync(() => InsertStepAsync(asm, step, [0, 0, 0]));
        if (ex is null) await Docs.SaveAsync(asm, "as", Path.Combine(_dir, "out", $"insover_{_tag}.sldasm"), overwrite: false);
        Assert.True(was.SequenceEqual(Bytes(file)), $"the user's file was written over ({ex?.Message ?? "no error"})");
        Assert.Equal(ErrorCodes.IoError, Assert.IsType<SwException>(ex).Code);
        Assert.Contains(Path.GetFileName(file), ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);

        File.Delete(file);
        await InsertStepAsync(asm, step, [0, 0, 0]);
        Assert.True(File.Exists(file));
        await InsertStepAsync(asm, step, [50, 0, 0]); // the file is the server's now
        Assert.Equal(2, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);
    }

    [Fact]
    public async Task A_file_the_server_saved_and_someone_changed_since_is_backed_up_before_overwrite()
    {
        // S307: overwrite:true went over it with no backup, and the other program's work in it was lost with no word.
        var cube = await CubeAsync("s307");
        string file = await CopyOfAsync(cube, "s307copy");
        File.Copy(await CopyOfAsync(cube, "s307other", users: true), file, overwrite: true);
        File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddMinutes(-1));
        byte[] theirs = Bytes(file);
        var r = await Docs.SaveAsync(cube.Doc, "copy", file, overwrite: true);
        Assert.True(r.BackupPath is not null, "the changed file was written over with no backup");
        Assert.True(theirs.SequenceEqual(Bytes(r.BackupPath!)));
        Assert.Null((await Docs.SaveAsync(cube.Doc, "copy", file, overwrite: true)).BackupPath); // the server's again
    }

    [Theory]
    [InlineData("the part saved in place")]
    [InlineData("the assembly saved with all it references")]
    public async Task A_part_the_server_saved_again_is_overwritten_with_no_backup(string how)
    {
        // S307, the false side: a later save of the server's writes the part again; it is still the server's file.
        var part = await CubeAsync("s307a");
        var other = await CubeAsync("s307b", 30);
        string asm = await NewAssemblyAsync("s307_asm");
        try
        {
            await InsertAsync(asm, part.Path, [0, 0, 0]);
            await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"s307_asm_{_tag}.sldasm"), overwrite: false);
            var at = File.GetLastWriteTimeUtc(part.Path);
            await DepthAsync(part.Doc, 24);
            if (how == "the part saved in place") await Docs.SaveAsync(part.Doc, "inPlace", null, overwrite: false);
            else await Docs.SaveManyAsync(asm, all: false);
            Assert.NotEqual(at, File.GetLastWriteTimeUtc(part.Path));
            await Docs.CloseAsync(asm, save: false, discard: true);
            if (await LoadedAsync(part.Path) is { } left) await Docs.CloseAsync(left.Handle, save: false, discard: true);
            Assert.Null((await Docs.SaveAsync(other.Doc, "copy", part.Path, overwrite: true)).BackupPath);
        }
        finally { await CloseWithPartsAsync(asm, part.Path); }
    }

    [Fact]
    public async Task Insert_of_a_step_whose_part_file_changed_since_the_server_wrote_it_is_refused()
    {
        // S307: the server wrote "<step>.SLDPRT"; the assembly's save writes it again (still the server's), then someone else does.
        string step = await StepOfCubeAsync("s307s", Path.Combine(_dir, "vendor"));
        string file = step + ".SLDPRT";
        string asm = await NewAssemblyAsync("s307s_asm");
        await InsertStepAsync(asm, step, [0, 0, 0]);
        await new PropertiesService(S).PropSetAsync((await LoadedAsync(file))!.Handle, "Note", "s307");
        await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"s307s_asm_{_tag}.sldasm"), overwrite: false);
        await InsertStepAsync(asm, step, [50, 0, 0]);
        File.SetLastWriteTimeUtc(file, File.GetLastWriteTimeUtc(file).AddSeconds(2));
        var ex = await Record.ExceptionAsync(() => InsertStepAsync(asm, step, [100, 0, 0]));
        Assert.True(ex is not null, "inserted over a part file changed since the server wrote it");
        Assert.Equal(ErrorCodes.IoError, Assert.IsType<SwException>(ex).Code);
        Assert.Contains(Path.GetFileName(file), ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(2, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);
    }

    // ------------------------------------------------------------------ ref_plane / ref_axis in an assembly (S59 b)

    private static double PlaneDist(RefFrame f, double[] p) => p.Select((v, i) => (v - f.OriginMm[i]) * f.Normal![i]).Sum();

    private static double LineDist(RefFrame f, double[] p)
    {
        var v = p.Select((x, i) => x - f.OriginMm[i]).ToArray();
        double along = v.Select((x, i) => x * f.Direction![i]).Sum();
        return Math.Sqrt(v.Select((x, i) => x - along * f.Direction![i]).Sum(x => x * x));
    }

    private static void AlongAxis(int axis, double[]? unit)
    {
        Assert.NotNull(unit);
        Assert.True(Math.Abs(Math.Abs(unit[axis]) - 1) < 1e-6, $"[{string.Join(", ", unit)}] is not along axis {axis}");
    }

    [Fact]
    public async Task Ref_plane_and_ref_axis_in_an_assembly_take_component_and_assembly_references()
    {
        // The box (part x 0..40, y 0..10, z 0..20) turned 90° about z and moved to (100, 0, 0): part (x, y, z) is at
        // (100 − y, x, z), so the box fills x 90..100, y 0..40, z 0..20. Its part face y = 10 is the plane x = 90 (outward
        // −x), its Top plane x = 100 (normal −x), its Front plane z = 0. An identity mapping would put all of it elsewhere.
        var box = await BoxAsync("refbox");
        var shaft = await ShaftAsync("refshaft");
        string asm = await NewAssemblyAsync("asm_ref");
        string b = (await InsertAsync(asm, box.Path, [100, 0, 0], Rot([0, 0, 1], 90))).Component.Name;
        // The shaft (r 5 along part +y) turned 90° about x and moved to (0, 0, −50): its axis is the line x = y = 0 along z.
        string s = (await InsertAsync(asm, shaft.Path, [0, 0, -50], Rot([1, 0, 0], 90))).Component.Name;
        var refs = new ReferenceService(S);
        var inspect = new InspectService(S);
        int partFeatures = (await inspect.FeatureListAsync(box.Doc, false, 500, 0)).Total;

        // Offset from a component's face, picked in assembly coordinates: 5 mm outward is x = 85.
        var p1 = await refs.PlaneAsync(new RefPlaneRequest { Doc = asm, Kind = "offset", Base = new EntityRef { Type = "face", At = [90, 20, 10] }, OffsetMm = 5, Name = "OffFace" });
        Assert.Equal("OffFace", p1.Feature.Name);
        AlongAxis(0, p1.Frame.Normal);
        Assert.Equal(0, PlaneDist(p1.Frame, [85, 3, 7]), 1e-6);
        Assert.Contains(p1.Verified.Checks!, c => c.Contains("assembly"));
        var tree = await inspect.FeatureListAsync(asm, false, 500, 0);
        Assert.Contains(tree.Features, f => f.Name == "OffFace" && f.Type == "RefPlane");
        Assert.Equal(partFeatures, (await inspect.FeatureListAsync(box.Doc, false, 500, 0)).Total); // made in the assembly, not the part

        // Offset from a component's plane: its Top plane (x = 100, normal −x), 10 along its normal is x = 90.
        var p2 = await refs.PlaneAsync(new RefPlaneRequest { Doc = asm, Kind = "offset", Base = new EntityRef { Component = b, Name = "top" }, OffsetMm = 10 });
        AlongAxis(0, p2.Frame.Normal);
        Assert.Equal(0, PlaneDist(p2.Frame, [90, 5, 5]), 1e-6);

        // Offset from the assembly's own Right plane.
        var p3 = await refs.PlaneAsync(new RefPlaneRequest { Doc = asm, Kind = "offset", Base = new EntityRef { Name = "right" }, OffsetMm = 20 });
        Assert.Equal(0, PlaneDist(p3.Frame, [20, 1, 2]), 1e-6);

        // 30° about the component's edge x = 90, z = 20 (along y) from its face z = 20.
        var p4 = await refs.PlaneAsync(new RefPlaneRequest
        {
            Doc = asm, Kind = "angle", Base = new EntityRef { Type = "face", At = [95, 20, 20] }, Axis = new EntityRef { Type = "edge", At = [90, 20, 20] }, AngleDeg = 30,
        });
        Assert.Equal(0, p4.Frame.Normal![1], 1e-6);
        Assert.Equal(Math.Cos(Math.PI / 6), Math.Abs(p4.Frame.Normal[2]), 1e-6);
        Assert.Equal(0, PlaneDist(p4.Frame, [90, 5, 20]), 1e-6);
        Assert.Equal(0, PlaneDist(p4.Frame, [90, 35, 20]), 1e-6);

        // Midway between the component's faces x = 90 and x = 100; normal to its edge through a point on it.
        var p5 = await refs.PlaneAsync(new RefPlaneRequest
        {
            Doc = asm, Kind = "mid_plane", Base = new EntityRef { Type = "face", At = [90, 20, 10] }, Second = new EntityRef { Type = "face", At = [100, 20, 10] },
        });
        Assert.Equal(0, PlaneDist(p5.Frame, [95, 9, 9]), 1e-6);
        var p6 = await refs.PlaneAsync(new RefPlaneRequest { Doc = asm, Kind = "normal_to_curve", Base = new EntityRef { Type = "edge", At = [90, 20, 20] }, Point = [90, 25, 20] });
        AlongAxis(1, p6.Frame.Normal);
        Assert.Equal(0, PlaneDist(p6.Frame, [3, 25, 4]), 1e-6);

        // Three points, kept in an assembly 3D sketch.
        var p7 = await refs.PlaneAsync(new RefPlaneRequest { Doc = asm, Kind = "three_points", Points = [[0, 0, 100], [10, 0, 100], [0, 10, 100]] });
        AlongAxis(2, p7.Frame.Normal);
        Assert.Equal(0, PlaneDist(p7.Frame, [5, 5, 100]), 1e-6);

        // Axes: the component's Top plane with the assembly's Front plane (x = 100, z = 0, along y); the component's
        // edge x = 90, y = 40 (along z); two of its vertices; the shaft's cylinder.
        var a1 = await refs.AxisAsync(asm, "two_planes", [new EntityRef { Component = b, Name = "top" }, new EntityRef { Name = "front" }], null, null);
        AlongAxis(1, a1.Frame.Direction);
        Assert.Equal(0, LineDist(a1.Frame, [100, 7, 0]), 1e-6);
        var a2 = await refs.AxisAsync(asm, "edge", [new EntityRef { Type = "edge", At = [90, 40, 10] }], null, null);
        AlongAxis(2, a2.Frame.Direction);
        Assert.Equal(0, LineDist(a2.Frame, [90, 40, 3]), 1e-6);
        var a3 = await refs.AxisAsync(asm, "two_points", [new EntityRef { Type = "vertex", At = [90, 40, 20] }, new EntityRef { Type = "vertex", At = [100, 40, 20] }], null, null);
        AlongAxis(0, a3.Frame.Direction);
        Assert.Equal(0, LineDist(a3.Frame, [50, 40, 20]), 1e-6);
        var a4 = await refs.AxisAsync(asm, "cylinder", [new EntityRef { Type = "face", Component = s, At = [5, 15, 0] }], null, null);
        AlongAxis(2, a4.Frame.Direction);
        Assert.Equal(0, LineDist(a4.Frame, [0, 0, -40]), 1e-6);

        Assert.All(new[] { p2, p3, p4, p5, p6, p7, a1, a2, a3, a4 }, r => Assert.Contains(r.Verified.Checks!, c => c.Contains("assembly")));
        Assert.Equal(partFeatures, (await inspect.FeatureListAsync(box.Doc, false, 500, 0)).Total);

        // The flip of an existing plane stays a part's: refused in an assembly, nothing changed.
        int count = (await inspect.FeatureListAsync(asm, false, 500, 0)).Total;
        var ex = await Assert.ThrowsAsync<SwException>(() => refs.PlaneAsync(new RefPlaneRequest { Doc = asm, Edit = "OffFace", Flip = true }));
        Assert.Equal(ErrorCodes.WrongDocType, ex.Code);
        Assert.Equal(count, (await inspect.FeatureListAsync(asm, false, 500, 0)).Total);
    }

    // ------------------------------------------------------------------ asm_interference

    [Fact]
    public async Task Interference_of_two_overlapping_cubes_is_4000_mm3_and_none_when_they_only_touch()
    {
        var a = await CubeAsync("cubeA");
        var b = await CubeAsync("cubeB");
        string asm = await NewAssemblyAsync("asm_intf");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [10, 0, 0])).Component.Name;

        var r = await Asm.InterferenceAsync(asm);
        Assert.Equal(1, r.Count);
        var hit = Assert.Single(r.Interferences);
        Assert.Equal(4000, hit.VolumeMm3, V); // 10 × 20 × 20
        Assert.Equal(4000, r.TotalVolumeMm3, V);
        Assert.Contains(na, hit.Components);
        Assert.Contains(nb, hit.Components);
        AssertPoint([5, 0, 0], hit.CenterMm, 0.01); // the overlap x 0..10 (from the overlap body: best guess)
        Assert.Equal(1, (await Asm.InterferenceAsync(asm, [nb])).Count);
        Assert.Equal(1, (await Asm.InterferenceAsync(asm, [na, nb])).Count);

        // Face to face: coincident faces are not an interference unless asked for.
        await Move(new() { Doc = asm, Component = nb, TranslateMm = [20, 0, 0], Absolute = true });
        var clear = await Asm.InterferenceAsync(asm);
        Assert.Equal(0, clear.Count);
        Assert.Empty(clear.Interferences);
        Assert.Equal(0, clear.TotalVolumeMm3, V);
        var touching = await Asm.InterferenceAsync(asm, null, includeCoincident: true);
        Assert.True(touching.IncludeCoincident);
        Assert.True(touching.Count >= 1, "with includeCoincident the touching faces should be reported");
        Assert.All(touching.Interferences, i => Assert.Equal(0, i.VolumeMm3, V));
    }

    [Fact]
    public async Task Interference_with_coincident_faces_says_what_SOLIDWORKS_listed_overlapping_touching_and_kept()
    {
        // S62 (e): with includeCoincident the result gave pairs of 0 mm³ beside a warning that SOLIDWORKS "counted 2 but
        // listed 25", and the numbers did not explain each other. Now it gives what SOLIDWORKS listed, how many of those
        // overlap and how many only touch (0 mm³: faces in contact), and how many the components filter kept.
        var a = await CubeAsync("icA");
        var b = await CubeAsync("icB");
        var c = await CubeAsync("icC");
        string asm = await NewAssemblyAsync("asm_intc");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [20, 0, 0], fixedState: true)).Component.Name;  // touches A at x = 10
        string nc = (await InsertAsync(asm, c.Path, [0, 15, 0], fixedState: true)).Component.Name;  // overlaps A by 5 mm in y

        System.Text.Json.JsonElement J(ToolResult r) => System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(r)).RootElement;
        static int N(System.Text.Json.JsonElement e, string p) => e.TryGetProperty(p, out var v) ? v.GetInt32() : -1;
        var all = await Asm.InterferenceAsync(asm, null, includeCoincident: true);
        var j = J(all);
        int touching = all.Interferences.Count(i => i.VolumeMm3 == 0), overlapping = all.Interferences.Count(i => i.VolumeMm3 > 0);
        Assert.Equal(1, overlapping);
        Assert.Equal(2000, all.TotalVolumeMm3, V);
        Assert.True(all.Warnings is null, string.Join(" | ", all.Warnings ?? []));
        Assert.True(N(j, "listed") == all.Count && N(j, "overlapping") == overlapping && N(j, "touching") == touching, j.GetRawText());
        Assert.Contains(all.Checks ?? [], x => x.Contains("0 mm³", StringComparison.Ordinal) && x.Contains("touch", StringComparison.Ordinal));

        // Limited to B: SOLIDWORKS still lists every pair; the result keeps those with B and says so, its listed /
        // overlapping / touching those of the pairs kept, the whole assembly's beside them (S208).
        var onlyB = await Asm.InterferenceAsync(asm, [nb], includeCoincident: true);
        var jb = J(onlyB);
        Assert.All(onlyB.Interferences, i => Assert.Contains(nb, i.Components));
        Assert.True(N(jb, "listed") == onlyB.Count && onlyB.Count < all.Count && N(jb, "overlapping") == 0 && N(jb, "touching") == onlyB.Count &&
                    jb.TryGetProperty("whole", out var whole) && N(whole, "listed") == all.Count && N(whole, "touching") == touching, jb.GetRawText());
        Assert.Contains(onlyB.Checks ?? [], x => x.Contains($"{onlyB.Count} of the {all.Count}", StringComparison.Ordinal));

        // Without includeCoincident only the overlap is listed, and nothing is said of touching pairs.
        var plain = J(await Asm.InterferenceAsync(asm));
        Assert.True(N(plain, "listed") == 1 && N(plain, "overlapping") == 1 && N(plain, "touching") == -1, plain.GetRawText());
        Assert.Contains(na, (await Asm.InterferenceAsync(asm)).Interferences.Single().Components);
        Assert.Contains(nc, (await Asm.InterferenceAsync(asm)).Interferences.Single().Components);
    }

    [Fact]
    public async Task Interference_of_a_component_inside_a_subassembly_says_its_inner_pairs_are_not_checked()
    {
        // S152: asm_interference {components:[<a part inside a subassembly>]} answered "0 touching" with no word that
        // the parent does not check the components of one subassembly against each other (the same call in the
        // subassembly lists the pair). Now a warning names the subassembly and the way: run it in the subassembly.
        var a = await CubeAsync("sbiA");
        var b = await CubeAsync("sbiB");
        string sub = await NewAssemblyAsync("sbi_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0]);
        await InsertAsync(sub, b.Path, [20, 0, 0], fixedState: true);   // touches A at x = 10
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"sbi_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("sbi_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string nb = $"{ns}/{b.Name}-1";

        // In the subassembly itself the touching pair is listed.
        var inner = await Asm.InterferenceAsync(sub, null, includeCoincident: true);
        Assert.Equal(1, inner.Touching);
        Assert.True(inner.Warnings is null, string.Join(" | ", inner.Warnings ?? []));

        // From the parent: the pair is not checked, and the result says so, naming the subassembly and the way.
        var r = await Asm.InterferenceAsync(top, [nb], includeCoincident: true);
        string w = string.Join(" | ", r.Warnings ?? []);
        Assert.Equal(0, r.Touching);
        Assert.True(w.Contains("not checked", StringComparison.Ordinal) && w.Contains(ns, StringComparison.Ordinal) &&
                    w.Contains("subassembly", StringComparison.Ordinal), $"no warning naming {ns}: '{w}'");

        // A top-level component (the subassembly itself) draws no such warning.
        var plain = await Asm.InterferenceAsync(top, [ns], includeCoincident: true);
        Assert.True(plain.Warnings is null, string.Join(" | ", plain.Warnings ?? []));
    }

    [Fact]
    public async Task Interference_with_a_subassembly_named_counts_the_pairs_of_its_children()
    {
        // S190: asm_interference {components:[<subassembly>]} answered "0 of the N involve <sub>-1", count 0, while every
        // pair SOLIDWORKS listed was <sub>-1/<child> against a top-level part: the filter matched names exactly. A named
        // component now stands for its descendants too (<name>/ as a prefix).
        var a = await CubeAsync("s190A");
        var b = await CubeAsync("s190B");
        var c = await CubeAsync("s190C");
        var d = await CubeAsync("s190D");
        string sub = await NewAssemblyAsync("s190_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0], fixedState: true);
        await InsertAsync(sub, b.Path, [100, 0, 0], fixedState: true);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s190_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("s190_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [10, 0, 100], fixedState: true)).Component.Name;   // overlaps the child of A by 10 mm in x
        string nd = (await InsertAsync(top, d.Path, [0, 300, 100], fixedState: true)).Component.Name;  // clear of everything

        var all = await Asm.InterferenceAsync(top);
        var pair = Assert.Single(all.Interferences);
        Assert.Equal(4000, pair.VolumeMm3, V);
        Assert.Contains(nc, pair.Components);
        Assert.Contains(pair.Components, n => n.StartsWith(ns + "/", StringComparison.OrdinalIgnoreCase));

        // The subassembly named: its child's pair with the part is counted, and the check line says so.
        var r = await Asm.InterferenceAsync(top, [ns]);
        Assert.True(r.Count == 1, $"asm_interference [{ns}] counted {r.Count}: {string.Join(" | ", r.Checks ?? [])}");
        Assert.Equal(4000, r.TotalVolumeMm3, V);
        Assert.Contains(r.Checks ?? [], x => x.Contains($"1 of the {all.Listed} involve {ns}", StringComparison.Ordinal));

        // Several names: a child of the named subassembly against another named part counts; against one not named it does not.
        Assert.Equal(1, (await Asm.InterferenceAsync(top, [ns, nc])).Count);
        Assert.Equal(0, (await Asm.InterferenceAsync(top, [ns, nd])).Count);
        Assert.Equal(0, (await Asm.InterferenceAsync(top, [nc, nd])).Count);
        Assert.Equal(1, (await Asm.InterferenceAsync(top, [nc])).Count);
    }

    [Fact]
    public async Task Interference_with_several_names_counts_apart_the_pairs_with_the_rest()
    {
        // S208: asm_interference {components:[E, F]}, each into a third part G, answered "0 of the N involve E, F",
        // count 0, with no word: with several names only the pairs among them are kept, so a clash with the rest read
        // as none. Now the check line says "among" and counts apart the pairs that involve one of the names only, given
        // in withOthers; listed / overlapping / touching are those of the pairs kept, the whole assembly's in 'whole'.
        // S210 (e): a nested name is matched as SOLIDWORKS lists it. (a): unfiltered, the check line says that pairs
        // inside a subassembly are not included. (c): an assembly open but not active is activated for the check, the
        // active document given back; one loaded only as a component is refused, naming doc_open.
        var a = await CubeAsync("s208A");
        var b = await CubeAsync("s208B");
        var c = await CubeAsync("s208C");
        var e = await CubeAsync("s208E");
        var f = await CubeAsync("s208F");
        var g = await CubeAsync("s208G");
        string sub = await NewAssemblyAsync("s208_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0], fixedState: true);
        await InsertAsync(sub, b.Path, [100, 0, 0], fixedState: true);
        string subPath = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s208_sub_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(sub, save: false, discard: true); // from here on loaded only as a component of the top
        string top = await NewAssemblyAsync("s208_top");
        string ns = (await InsertAsync(top, subPath, [0, 0, 100], fixedState: true)).Component.Name;
        string na = $"{ns}/{a.Name}-1";
        string nc = (await InsertAsync(top, c.Path, [10, 0, 100], fixedState: true)).Component.Name; // into A by 10 mm in x
        string ne = (await InsertAsync(top, e.Path, [200, 0, 0], fixedState: true)).Component.Name;  // x 190..210
        string ng = (await InsertAsync(top, g.Path, [215, 0, 0], fixedState: true)).Component.Name;  // x 205..225: into E and F
        string nf = (await InsertAsync(top, f.Path, [230, 0, 0], fixedState: true)).Component.Name;  // x 220..240, clear of E

        static System.Text.Json.JsonElement J(ToolResult r) => System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(r)).RootElement;
        static int N(System.Text.Json.JsonElement e, string p) => e.TryGetProperty(p, out var v) ? v.GetInt32() : -1;
        static int Rows(System.Text.Json.JsonElement e, string p) => e.TryGetProperty(p, out var v) ? v.GetArrayLength() : -1;
        static string Seen(AsmInterferenceResult r) =>
            $"count {r.Count}; checks: {string.Join(" | ", r.Checks ?? [])}; warnings: {string.Join(" | ", r.Warnings ?? [])}; " +
            ResultJson.Serialize(r);

        // Unfiltered: A–C, E–G, F–G; the check line says the pairs inside the subassembly are not included (S210 (a)).
        var all = await Asm.InterferenceAsync(top);
        Assert.True(all.Count == 3, Seen(all));
        Assert.True((all.Checks ?? []).Any(x => x.Contains("inside", StringComparison.Ordinal) && x.Contains(ns, StringComparison.Ordinal)),
            $"no word of the pairs inside {ns}: {Seen(all)}");

        // E and F named, each into G, clear of each other: none among them, two with the rest, said and given apart.
        var two = await Asm.InterferenceAsync(top, [ne, nf]);
        var j = J(two);
        Assert.True(two.Count == 0 && Rows(j, "withOthers") == 2 && N(j, "listed") == 0 &&
                    j.TryGetProperty("whole", out var whole) && N(whole, "listed") == 3, $"[{ne}, {nf}]: {Seen(two)}");
        Assert.True((two.Checks ?? []).Any(x => x.Contains($"among {ne}, {nf}", StringComparison.Ordinal) &&
                    x.Contains("2 more involve only one of them", StringComparison.Ordinal)), $"[{ne}, {nf}]: {Seen(two)}");

        // A nested name with a top-level one (S210 (e)): A's pair with C and F's with G, each with one name.
        var nested = await Asm.InterferenceAsync(top, [na, nf]);
        Assert.True(nested.Count == 0 && Rows(J(nested), "withOthers") == 2, $"[{na}, {nf}]: {Seen(nested)}");
        var alone = await Asm.InterferenceAsync(top, [na]);
        Assert.True(alone.Count == 1 && N(J(alone), "listed") == 1, $"[{na}]: {Seen(alone)}");
        Assert.Equal(1, (await Asm.InterferenceAsync(top, [na, nc])).Count);
        Assert.Contains(ng, (await Asm.InterferenceAsync(top, [ne, ng])).Interferences.Single().Components);

        // Another document active (S210 (c)): the check runs (SOLIDWORKS 2023 gives the manager of an assembly in its own
        // window; the server activates it only when it does not), and the active document stays the other one.
        string other = await NewPartAsync("s208_other");
        var act = await Asm.InterferenceAsync(top, [nc]);
        Assert.True(act.Count == 1, Seen(act));
        Assert.True((await Docs.ListAsync()).Documents.Single(d => d.Handle == other).Active, "the active document changed");

        // The subassembly, loaded only as a component: refused, naming the way.
        var ex = await Assert.ThrowsAsync<SwException>(() => Asm.InterferenceAsync($"s208_sub_{_tag}"));
        Assert.True(ex.Code == ErrorCodes.NotSupported && (ex.Hint ?? "").Contains("doc_open", StringComparison.Ordinal), ex.ToAgentText());
    }

    [Fact]
    public async Task Interference_after_a_part_grew_in_its_own_document_rebuilds_first_or_says_it_did_not()
    {
        // S209: a part changed through its own document leaves its assembly's mates unsolved, and asm_interference read
        // the components where they were: the pairs of before, with no word. Now it rebuilds what waits for a rebuild
        // first and says so; on an assembly that is not the server's it warns instead.
        // A fixed (z -10..10); B mated face to face on A's +z face (z 10..30); C fixed at z 35..55, 5 mm clear of B.
        var a = await CubeAsync("s209A");
        var b = await CubeAsync("s209B");
        var c = await CubeAsync("s209C");
        string asm = await NewAssemblyAsync("s209_asm");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [0, 0, 25], fixedState: false)).Component.Name;
        string nc = (await InsertAsync(asm, c.Path, [0, 0, 45], fixedState: true)).Component.Name;
        await Mate(asm, "coincident", new EntityRef { Component = nb, At = [0, 0, -10] }, new EntityRef { Component = na, At = [0, 0, 10] });
        var clear = await Asm.InterferenceAsync(asm);
        Assert.True(clear.Count == 0 && clear.Rebuilt is null, $"before: count {clear.Count}, rebuilt {clear.Rebuilt}");

        static string Seen(AsmInterferenceResult r) =>
            $"{string.Join("; ", r.Interferences.Select(i => $"{string.Join("/", i.Components)} {i.VolumeMm3} mm³"))}; " +
            $"checks: {string.Join(" | ", r.Checks ?? [])}; warnings: {string.Join(" | ", r.Warnings ?? [])}";
        bool Pair(AsmInterference i, string x, string y) => i.Components.Contains(x) && i.Components.Contains(y);

        // A grown through its own document, 20 → 40 mm deep about its middle (z -20..20): the mate takes B to z 20..40,
        // into C by 20 × 20 × 5 = 2000 mm³, B touching A. Read before the assembly's rebuild: A into B, 4000 mm³.
        var fm = new FeatureManagementService(S);
        await fm.DimensionSetAsync(a.Doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 40 }]);
        Assert.NotEqual(0, (await TestHooks.NeedsRebuildAsync(S, asm))[$"s209_asm_{_tag}"]);
        var r = await Asm.InterferenceAsync(asm, null, includeCoincident: true);
        var over = r.Interferences.Where(i => i.VolumeMm3 > 0).ToList();
        Assert.True(over.Count == 1 && Pair(over[0], nb, nc), $"asm_interference after {na} grew, its mate taking {nb} into {nc}: {Seen(r)}");
        Assert.Equal(2000, over[0].VolumeMm3, V);
        Assert.Contains(r.Interferences, i => i.VolumeMm3 == 0 && Pair(i, na, nb));
        Assert.True(r.Rebuilt == true && (r.Checks ?? []).Any(x => x.Contains("rebuilt first", StringComparison.Ordinal) &&
                    x.Contains($"s209_asm_{_tag}", StringComparison.Ordinal)), $"rebuilt {r.Rebuilt}: {Seen(r)}");
        // The rebuild is recorded as doc_rebuild's: the next write reads no change from outside the server.
        var hide = await Set(new() { Doc = asm, Component = nc, Visible = false });
        Assert.True(hide.Warnings?.Any(w => w.Contains("outside this server", StringComparison.Ordinal)) != true, string.Join(" | ", hide.Warnings ?? []));
        await Set(new() { Doc = asm, Component = nc, Visible = true });
        // Nothing waits now: no rebuild, nothing said of one.
        var again = await Asm.InterferenceAsync(asm);
        Assert.True(again.Rebuilt is null && again.Count == 1, $"again: rebuilt {again.Rebuilt}; {Seen(again)}");

        // The same assembly saved, closed and opened by the user: not the server's to rebuild. A grown again, 40 → 60
        // (z -30..30): the check warns that the pairs may be those of before, naming what waits.
        string path = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"s209_asm_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(asm, save: false, discard: true);
        string raw = await TestHooks.OpenRawAsync(S, path);
        try
        {
            await fm.DimensionSetAsync(a.Doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 60 }]);
            var u = await Asm.InterferenceAsync(raw);
            string w = string.Join(" | ", u.Warnings ?? []);
            Assert.True(u.Rebuilt == false && w.Contains("Not rebuilt", StringComparison.Ordinal) && w.Contains(raw, StringComparison.Ordinal),
                $"the user's assembly: rebuilt {u.Rebuilt}; {Seen(u)}");
            Assert.NotEqual(0, (await TestHooks.NeedsRebuildAsync(S, raw))[raw]);
        }
        finally
        {
            await TestHooks.CloseRawAsync(S, raw);
        }
    }

    [Fact]
    public async Task Interference_says_which_pairs_hold_a_body_hidden_in_its_part()
    {
        // S194: an overlap with a body hidden in its part was listed like any other, with no word that it is hidden. Now
        // each such pair says `hidden: true` and the check line counts them.
        // P: two bodies, the cube at x -10..10 and a second at x 30..50, hidden in the part. Q (x 30..50) lies in the hidden
        // body (8 000 mm³); R (y 5..25) overlaps the visible one (2 000 mm³).
        string doc = await NewPartAsync("s194P");
        foreach (double x in new double[] { 0, 40 })
        {
            await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
            await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [x, 0], WidthMm = 20, HeightMm = 20 }]);
            await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = 20, Merge = false });
        }
        Assert.Equal(1, await TestHooks.HideLastBodyRawAsync(S, doc));
        var p = await SaveAsync(doc, "s194P");
        var q = await CubeAsync("s194Q");
        var r = await CubeAsync("s194R");
        string asm = await NewAssemblyAsync("s194_asm");
        string np = (await InsertAsync(asm, p.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string nq = (await InsertAsync(asm, q.Path, [40, 0, 0], fixedState: true)).Component.Name;
        string nr = (await InsertAsync(asm, r.Path, [0, 15, 0], fixedState: true)).Component.Name;

        var res = await Asm.InterferenceAsync(asm);
        var j = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(res)).RootElement;
        string seen = $"{j.GetRawText()}";
        System.Text.Json.JsonElement Row(string other) => j.GetProperty("interferences").EnumerateArray()
            .Single(e => e.GetProperty("components").EnumerateArray().Select(c => c.GetString()).Contains(other));
        static bool Hidden(System.Text.Json.JsonElement e) => e.TryGetProperty("hidden", out var h) && h.GetBoolean();
        Assert.Equal(2, res.Count);
        Assert.Equal(8000, Row(nq).GetProperty("volumeMm3").GetDouble(), V);
        Assert.Equal(2000, Row(nr).GetProperty("volumeMm3").GetDouble(), V);
        Assert.True(Hidden(Row(nq)), $"{np} / {nq} lies in a body hidden in its part, no word of it: {seen}");
        Assert.False(Hidden(Row(nr)), $"{np} / {nr} overlaps the visible body: {seen}");
        Assert.Contains(res.Checks ?? [], x => x.Contains("hidden: true on 1 ", StringComparison.Ordinal));

        // With SOLIDWORKS' own "ignore hidden bodies" on in the session, the hidden body's pair is not left out: the check
        // turns it off, says so, and gives the pair marked.
        Assert.True(await TestHooks.SetIgnoreHiddenBodiesRawAsync(S, asm, true), "the option did not stay on for the next manager");
        try
        {
            var ign = await Asm.InterferenceAsync(asm);
            var ji = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(ign)).RootElement;
            Assert.True(ign.Count == 2 && Hidden(Row2(ji, nq)), $"with the option on: {ji.GetRawText()}");
            Assert.Contains(ign.Checks ?? [], x => x.Contains("ignore hidden bodies was on", StringComparison.Ordinal));
        }
        finally
        {
            await TestHooks.SetIgnoreHiddenBodiesRawAsync(S, asm, false);
        }
    }

    private static System.Text.Json.JsonElement Row2(System.Text.Json.JsonElement j, string other) => j.GetProperty("interferences").EnumerateArray()
        .Single(e => e.GetProperty("components").EnumerateArray().Select(c => c.GetString()).Contains(other));

    [Fact]
    public async Task Interference_lists_the_touching_pairs_across_a_subassembly_s_boundary()
    {
        // S210 (b): two new parts were listed touching each other, not touching the subassembly's part they rest on. SOLIDWORKS
        // lists those pairs, at any depth and turned; with several names they are pairs with the rest, given apart (S208).
        var a = await CubeAsync("s210bA");
        var c = await CubeAsync("s210bC");
        var d = await CubeAsync("s210bD");
        string sub = await NewAssemblyAsync("s210b_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0], fixedState: true);
        string subPath = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s210b_sub_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        string mid = await NewAssemblyAsync("s210b_mid");
        await InsertAsync(mid, subPath, [0, 0, 0], fixedState: true);
        string midPath = (await Docs.SaveAsync(mid, "as", Path.Combine(_dir, $"s210b_mid_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        string top = await NewAssemblyAsync("s210b_top");
        string nm = (await InsertAsync(top, midPath, [0, 0, 0], Rot([0, 1, 0], 135.7147), fixedState: true)).Component.Name;
        string na = $"{nm}/{Path.GetFileNameWithoutExtension(subPath)}-1/{a.Name}-1";
        // C on the turned A's side face by three mates, D on C's far side.
        async Task<string> Beside(PartFile p, string on, double[] at)
        {
            string n = (await InsertAsync(top, p.Path, at)).Component.Name;
            await Mate(top, "coincident", new EntityRef { Component = n, Type = "face", At = [-10, 0, 0] },
                new EntityRef { Component = on, Type = "face", At = [10, 0, 0] }, alignment: "anti_aligned");
            await Mate(top, "coincident", Plane(n, "top"), Plane(on, "top"), alignment: "aligned");
            await Mate(top, "coincident", Plane(n, "front"), Plane(on, "front"), alignment: "aligned");
            return n;
        }
        string nc = await Beside(c, na, [-15, 0, -15]);
        string nd = await Beside(d, nc, [-30, 0, -30]);

        var all = await Asm.InterferenceAsync(top, null, includeCoincident: true);
        string seen = ResultJson.Serialize(all);
        static bool Pair(AsmInterference i, string x, string y) => i.VolumeMm3 == 0 && i.Components.Contains(x) && i.Components.Contains(y);
        Assert.True(all.Count == 2 && all.Interferences.Any(i => Pair(i, na, nc)) && all.Interferences.Any(i => Pair(i, nc, nd)), seen);
        // A touching pair has its center, 10 mm from A's origin, and no box.
        var touch = all.Interferences.Single(i => Pair(i, na, nc));
        Assert.True(touch.Box is null && touch.CenterMm is { Length: 3 } m && Math.Abs(Math.Sqrt(m.Sum(v => v * v)) - 10) < 0.01, seen);
        var two = await Asm.InterferenceAsync(top, [nc, nd], includeCoincident: true);
        Assert.True(two.Count == 1 && Pair(two.Interferences[0], nc, nd) && two.WithOthers is { Count: 1 } w && Pair(w[0], na, nc), ResultJson.Serialize(two));
    }

    [Fact]
    public async Task Interference_gives_each_overlap_s_box_in_the_assembly_s_frame()
    {
        // S210 (d): a pair gave its volume and center only, so how far one part stands into or through another took three
        // vba_run calls. Now each pair has its box, and the result names the frame once.
        var a = await CubeAsync("s210A");
        var b = await CubeAsync("s210B");
        string asm = await NewAssemblyAsync("s210_asm");
        await InsertAsync(asm, a.Path, [100, 0, 0], fixedState: true);
        await InsertAsync(asm, b.Path, [110, 5, -3], fixedState: false);

        // A x 90..110, y and z -10..10; B x 100..120, y -5..15, z -13..7.
        var r = await Asm.InterferenceAsync(asm);
        var j = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(r)).RootElement;
        var row = Assert.Single(j.GetProperty("interferences").EnumerateArray());
        Assert.Equal(2550, row.GetProperty("volumeMm3").GetDouble(), V);
        Assert.True(row.TryGetProperty("box", out var box), $"no box of the overlap: {row.GetRawText()}");
        double[] Of(string p) => [.. box.GetProperty(p).EnumerateArray().Select(v => v.GetDouble())];
        AssertPoint([100, -5, -10], Of("min"));
        AssertPoint([110, 10, 7], Of("max"));
        Assert.Equal("assembly", j.TryGetProperty("frame", out var f) ? f.GetString() : null);

        // A child of a turned subassembly, and a round overlap: the box is the assembly's, not a part's.
        // The shaft (r 5, y 0..30 in its part) lies along z in the subassembly, turned 90° about x, 30° on about y in the top:
        // its overlap with a cube of 100 at the origin of the shaft is the whole shaft, 30 long, turned.
        var shaft = await ShaftAsync("s210S");
        var big = await CubeAsync("s210Big", 100);
        string sub = await NewAssemblyAsync("s210_sub");
        await InsertAsync(sub, shaft.Path, [0, 0, 0], Rot([1, 0, 0], 90), fixedState: true);
        string subPath = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s210_sub_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        string top = await NewAssemblyAsync("s210_top");
        await InsertAsync(top, subPath, [200, 0, 0], Rot([0, 1, 0], 30), fixedState: true);
        await InsertAsync(top, big.Path, [200, 0, 0], fixedState: true);
        var turned = Assert.Single((await Asm.InterferenceAsync(top)).Interferences);
        Assert.Equal(Math.PI * 25 * 30, turned.VolumeMm3, 0.05);
        // Axis (sin 30, 0, cos 30), each end's circle reaching r·cos 30 in x and r·sin 30 in z.
        double cx = 5 * Math.Cos(Math.PI / 6), cz = 2.5;
        AssertBox(turned.Box, [200 - cx, -5, -cz], [200 + 15 + cx, 5, 30 * Math.Cos(Math.PI / 6) + cz]);
        Assert.Null(turned.Box!.Approximate);

        // Clear of each other: no pair, no frame.
        await Move(new() { Doc = asm, Component = $"{b.Name}-1", TranslateMm = [50, 0, 0] });
        Assert.Null((await Asm.InterferenceAsync(asm)).Frame);
    }

    [Fact]
    public async Task Interference_says_which_pairs_hold_a_component_hidden_in_the_assembly()
    {
        // S194: a component hidden in the assembly (asm_component_set {visible:false}) is listed in its pairs, with no word
        // that it is hidden: 36 of 121 pairs of a large assembly were such. B (x 0..20) overlaps A (x -10..10) by 4 000 mm³,
        // C (y 5..25) overlaps A by 2 000 mm³ and B by 1 000 mm³; B is hidden.
        var a = await CubeAsync("s194cA");
        var b = await CubeAsync("s194cB");
        var c = await CubeAsync("s194cC");
        string asm = await NewAssemblyAsync("s194c_asm");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [10, 0, 0], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(asm, c.Path, [0, 15, 0], fixedState: true)).Component.Name;
        await Set(new() { Doc = asm, Component = nb, Visible = false });

        var res = await Asm.InterferenceAsync(asm);
        var j = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(res)).RootElement;
        static bool Hidden(System.Text.Json.JsonElement e) => e.TryGetProperty("hidden", out var h) && h.GetBoolean();
        bool Pair(System.Text.Json.JsonElement e, string x, string y) =>
            e.GetProperty("components").EnumerateArray().Select(k => k.GetString()).Intersect([x, y]).Count() == 2;
        var rows = j.GetProperty("interferences").EnumerateArray().ToList();
        Assert.Equal(3, rows.Count);
        Assert.True(rows.Where(r => Pair(r, na, nb) || Pair(r, nb, nc)).All(Hidden), $"pairs with the hidden {nb}: {j.GetRawText()}");
        Assert.False(Hidden(rows.Single(r => Pair(r, na, nc))), $"{na} / {nc}, both shown: {j.GetRawText()}");
        Assert.Contains(res.Checks ?? [], x => x.Contains("hidden: true on 2 ", StringComparison.Ordinal));

        // A component hidden inside a subassembly (and so the pair with it): the same.
        var cx = await CubeAsync("s194nX");
        var cy = await CubeAsync("s194nY");
        string sub = await NewAssemblyAsync("s194n_sub");
        await InsertAsync(sub, cx.Path, [0, 0, 0], fixedState: true);
        await InsertAsync(sub, cy.Path, [50, 0, 0], fixedState: true);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s194n_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("s194n_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 0], fixedState: true)).Component.Name;
        await InsertAsync(top, cx.Path, [50, 0, 0], fixedState: true);
        var shown = await Asm.InterferenceAsync(top);
        Assert.True(shown.Count == 1 && shown.Interferences[0].Hidden is null, $"shown: {ResultJson.Serialize(shown)}");
        await Set(new() { Doc = top, Component = $"{ns}/{cy.Name}-1", Visible = false });
        var inner = await Asm.InterferenceAsync(top);
        Assert.True(inner.Count == 1 && inner.Interferences[0].Hidden == true, $"hidden inside {ns}: {ResultJson.Serialize(inner)}");
    }
    [Fact]
    public async Task A_subassembly_changed_unsaved_beside_its_parent_is_named_by_the_parent_s_listing_and_interference()
    {
        // S148 (a): three components inserted in a subassembly open beside its parent, unsaved; the parent's
        // asm_component_list {allLevels} listed the old children and asm_interference ran over them, both with no word.
        // Now both warn when the open subassembly holds other components than the parent reads, naming it and the way
        // (doc_save it, doc_rebuild {force} the parent).
        var a = await CubeAsync("s148A");
        var b = await CubeAsync("s148B");
        string sub = await NewAssemblyAsync("s148_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0], fixedState: true);
        string nb = (await InsertAsync(sub, b.Path, [40, 0, 0])).Component.Name;
        string subPath = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s148_sub_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        string top = await NewAssemblyAsync("s148_top");
        string ns = (await InsertAsync(top, subPath, [0, 0, 100], fixedState: true)).Component.Name;
        var before = await Asm.ComponentListAsync(top, allLevels: true, 100, 0);
        Assert.True(before.Warnings is null, string.Join(" | ", before.Warnings ?? []));

        // A move in the subassembly, unsaved, reads at once from the parent; its rebuild leaves the subassembly dirty.
        // Neither draws the warning: the children are the same.
        await Move(new() { Doc = sub, Component = nb, TranslateMm = [0, 30, 0] });
        await new FeatureManagementService(S).RebuildAsync(top);
        var moved = await Asm.ComponentListAsync(top, allLevels: true, 100, 0);
        AssertPoint([40, 30, 100], moved.Components.Single(c => c.Name == $"{ns}/{nb}").OriginMm);
        Assert.True(moved.Warnings is null, string.Join(" | ", moved.Warnings ?? []));

        // Three more components in the subassembly, not saved.
        foreach (double x in new double[] { 80, 120, 160 }) await InsertAsync(sub, b.Path, [x, 0, 0]);
        Assert.Equal(5, (await Asm.ComponentListAsync(sub, false, 100, 0)).Total);

        var list = await Asm.ComponentListAsync(top, allLevels: true, 100, 0);
        int read = list.Components.Single(c => c.Name == ns).Children ?? 0;
        string w = string.Join(" | ", list.Warnings ?? []);
        Assert.True(w.Contains(ns, StringComparison.Ordinal) && w.Contains("doc_save", StringComparison.Ordinal) &&
                    w.Contains("doc_rebuild", StringComparison.Ordinal),
            $"no warning naming {ns} (the parent reads {read} children of 5, total {list.Total}): '{w}'");
        var ir = await Asm.InterferenceAsync(top, null, includeCoincident: false);
        string wi = string.Join(" | ", ir.Warnings ?? []);
        Assert.True(wi.Contains(ns, StringComparison.Ordinal) && wi.Contains("doc_save", StringComparison.Ordinal),
            $"interference: no warning naming {ns}: '{wi}'");

        // The way the warning gives: the subassembly saved, the parent rebuilt with force; then no warning.
        await Docs.SaveAsync(sub, "inPlace", null, overwrite: false);
        await new FeatureManagementService(S).RebuildAsync(top, force: true);
        var after = await Asm.ComponentListAsync(top, allLevels: true, 100, 0);
        Assert.Equal(5, after.Components.Single(c => c.Name == ns).Children);
        Assert.True(after.Warnings is null, string.Join(" | ", after.Warnings ?? []));

        // S233: the warning's second way, where that one does not clear it: the parent saved, closed and reopened, no
        // rebuild, reads the open subassembly's new child.
        string topPath = (await Docs.SaveAsync(top, "as", Path.Combine(_dir, $"s148_top_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await InsertAsync(sub, b.Path, [200, 0, 0]);
        await Docs.SaveAsync(sub, "inPlace", null, overwrite: false);
        var again = await Asm.ComponentListAsync(top, allLevels: true, 100, 0);
        Assert.Contains(again.Warnings ?? [], x => x.Contains("doc_close {save:true}", StringComparison.Ordinal));
        await Docs.CloseAsync(top, save: true, discard: false);
        _asms.Remove(top);
        top = (await new OpenService(S).OpenAsync(topPath, false, null)).Document.Handle;
        _asms.Add(top);
        var reopened = await Asm.ComponentListAsync(top, allLevels: true, 100, 0);
        Assert.Equal(6, reopened.Components.Single(c => c.Name == ns).Children);
        Assert.DoesNotContain(reopened.Warnings ?? [], x => x.Contains("reads stale", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_forced_rebuild_names_the_documents_it_left_unsaved_owned_and_foreign_apart()
    {
        // S148 (b): after a forced rebuild of a parent every document it references read unsaved, the user's included
        // (about 30 in one session), and the result named none, so a session could not tell which ones were its own to
        // save. Now the result names, apart, the owned and the foreign documents the rebuild left unsaved.
        var a = await CubeAsync("s148bA");
        var b = await CubeAsync("s148bB");
        await Docs.CloseAsync(b.Doc, save: false, discard: true);
        string rawTitle = await TestHooks.OpenRawAsync(S, b.Path); // the user's part, opened by them
        try
        {
            string top = await NewAssemblyAsync("s148b_top");
            await InsertAsync(top, a.Path, [0, 0, 0]);
            await InsertAsync(top, b.Path, [40, 0, 0]);
            var dirtyBefore = (await Docs.ListAsync()).Documents.Where(x => x.Dirty && x.Handle != top).Select(x => x.Handle).ToHashSet();

            var r = await new FeatureManagementService(S).RebuildAsync(top, force: true);
            var left = (await Docs.ListAsync()).Documents.Where(x => x.Dirty && x.Handle != top && !dirtyBefore.Contains(x.Handle)).ToList();
            string seen = string.Join(", ", left.Select(x => $"{x.Title} ({x.Handle}, {x.Access})"));
            var json = System.Text.Json.JsonSerializer.Serialize(r, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            IReadOnlyList<string> Named(string field) => doc.RootElement.TryGetProperty(field, out var el)
                ? el.EnumerateArray().Select(x => x.GetString()!).ToList() : [];
            var owned = Named("leftDirtyOwned");
            var foreign = Named("leftDirtyForeign");

            Assert.True(left.Any(x => x.Access == "owned") && left.Any(x => x.Access == "foreign"),
                $"the forced rebuild left unsaved: [{seen}]; the result names owned [{string.Join(", ", owned)}], foreign [{string.Join(", ", foreign)}]");
            Assert.Equal(left.Where(x => x.Access is "owned" or "adopted").Select(x => $"{x.Title} ({x.Handle})").Order(), owned.Order());
            Assert.Equal(left.Where(x => x.Access is not ("owned" or "adopted")).Select(x => $"{x.Title} ({x.Handle})").Order(), foreign.Order());
        }
        finally
        {
            await TestHooks.CloseRawAsync(S, rawTitle);
        }
    }

    [Fact]
    public async Task A_forced_rebuild_names_five_of_the_user_s_documents_it_left_unsaved_and_counts_them_all()
    {
        // S149 (c): a forced rebuild of a large assembly named about 100 of the user's documents it left unsaved, in full
        // (5 000 characters), where a count would do. The first five are named, all are counted.
        var cube = await CubeAsync("s149r");
        var files = Enumerable.Range(0, 7).Select(i => Path.Combine(_dir, $"s149r{i}_{_tag}.sldprt")).ToList();
        foreach (var f in files) File.Copy(cube.Path, f);
        var titles = new List<string>();
        try
        {
            foreach (var f in files) titles.Add(await TestHooks.OpenRawAsync(S, f)); // the user's parts, opened by them
            string top = await NewAssemblyAsync("s149r_top");
            Assert.Equal(7, await TestHooks.AddComponentsRawAsync(S, top, files));
            var r = await new FeatureManagementService(S).RebuildAsync(top, force: true);
            var left = (await Docs.ListAsync()).Documents.Where(x => x.Dirty && x.Access == "foreign" && titles.Contains(x.Title)).ToList();
            Assert.Equal(7, left.Count);
            Assert.True(r.LeftDirtyForeign?.Count == 5 && r.LeftDirtyForeignCount == 7,
                $"leftDirtyForeign {r.LeftDirtyForeign?.Count} names [{string.Join(", ", r.LeftDirtyForeign ?? [])}], leftDirtyForeignCount {r.LeftDirtyForeignCount}");
            Assert.All(r.LeftDirtyForeign!, n => Assert.Contains(left, x => n == $"{x.Title} ({x.Handle})"));
        }
        finally
        {
            foreach (string t in titles) await TestHooks.CloseRawAsync(S, t);
        }
    }

    [Fact]
    public async Task Component_list_keeps_a_name_prefix_and_the_components_not_fully_constrained()
    {
        // S149 (c): asm_component_list had no filter, so 30 to 90 components with paths, rotations and boxes were read in
        // full up to five times in a job, to learn that all were constrained or to read one part's box.
        var a = await CubeAsync("s149cA");
        var b = await CubeAsync("s149cB");
        string asm = await NewAssemblyAsync("s149c_asm");
        string a1 = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;                     // the first: fixed
        string a2 = (await InsertAsync(asm, a.Path, [40, 0, 0], fixedState: false)).Component.Name;  // floating, no mate
        string b1 = (await InsertAsync(asm, b.Path, [0, 40, 0], fixedState: true)).Component.Name;
        string b2 = (await InsertAsync(asm, b.Path, [40, 40, 0], fixedState: false)).Component.Name;
        async Task<(string[] Names, int Total, int? Matched)> List(string? name, bool unconstrained, int limit = 100)
        {
            var r = await Asm.ComponentListAsync(asm, false, limit, 0, name, unconstrained);
            return ([.. r.Components.Select(c => c.Name).Order()], r.Total, r.Matched);
        }
        var all = await List(null, false);
        Assert.Equal([a1, a2, b1, b2], all.Names);
        Assert.Null(all.Matched);
        var named = await List(a.Name, false);
        Assert.True(named.Names.SequenceEqual([a1, a2]) && named.Matched == 2 && named.Total == 4,
            $"name '{a.Name}': [{string.Join(", ", named.Names)}], matched {named.Matched} of {named.Total}");
        Assert.Equal([a1, a2], (await List(a.Name.ToUpperInvariant(), false)).Names);
        var loose = await List(null, true);
        Assert.True(loose.Names.SequenceEqual([a2, b2]) && loose.Matched == 2, $"unconstrained: [{string.Join(", ", loose.Names)}], matched {loose.Matched}");
        Assert.Equal([a2], (await List(a.Name, true)).Names);
        var page = await Asm.ComponentListAsync(asm, false, 1, 0, null, true);
        Assert.True(page.Components.Count == 1 && page.Truncated == true && page.Matched == 2);
    }

    // ------------------------------------------------------------------ asm_mate_add / asm_mate_list

    [Fact]
    public async Task A_distance_mate_says_which_side_the_component_landed_on()
    {
        // S50: a cube inserted at x +75, its right plane 75 mm from the assembly's, could land at x -75, reported ok. The
        // result now gives the signed offset along b's normal, and warns when the component crossed b; flip as given.
        var a = await CubeAsync("sideA");
        var b = await CubeAsync("sideB");
        var c = await CubeAsync("sideC");
        string asm = await NewAssemblyAsync("asm_side");
        await InsertAsync(asm, a.Path, [0, 0, 0]);
        string nb = (await InsertAsync(asm, b.Path, [75, 0, 0])).Component.Name;
        string nc = (await InsertAsync(asm, c.Path, [0, 0, 40])).Component.Name;
        foreach (var (name, plane, axis, mm, flip) in new[] { (nb, "right", 0, 75.0, false), (nc, "front", 2, 40.0, true) })
        {
            var m = await Asm.MateAddAsync(new AsmMateRequest
            {
                Doc = asm, Type = "distance", A = Plane(name, plane), B = new EntityRef { Name = plane }, DistanceMm = mm, Flip = flip,
            });
            double at = m.Components.Single(x => x.Name == name).OriginMm![axis];
            Assert.Equal(mm, Math.Abs(at), P);
            var side = Assert.Single(m.Verified, v => v.Contains("mm along"));
            // The offset is signed along b's normal as read, printed with it: offset × normal is where the component is.
            var g = System.Text.RegularExpressions.Regex.Match(side, @"at (-?[\d.]+) mm along the normal of b .*\[(-?[\d.]+), (-?[\d.]+), (-?[\d.]+)\]");
            Assert.True(g.Success, side);
            double offset = double.Parse(g.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            double n = double.Parse(g.Groups[2 + axis].Value, System.Globalization.CultureInfo.InvariantCulture);
            Assert.True(Math.Abs(offset * n - at) <= P, $"{side}; component at {at} mm");
            // Inserted on the + side of the axis: warned exactly when it landed on the − side.
            Assert.Equal(at < 0, m.Warnings?.Any(w => w.Contains("other side")) == true);
        }
    }

    [Fact]
    public async Task A_distance_mate_s_side_is_told_along_the_reference_plane_s_own_normal()
    {
        // S327: the side was told along [0, -1, 0] for the top plane and [0, 0, -1] for the front (the turn of the displayed
        // corners), against the planes' own normals (+Y, +Z, +X) and the frame ref_plane gives.
        var cube = await CubeAsync("s327");
        string asm = await NewAssemblyAsync("asm_s327");
        var refs = new ReferenceService(S);
        var own = await refs.PlaneAsync(new RefPlaneRequest { Doc = asm, Kind = "offset", Base = new EntityRef { Name = "top" }, OffsetMm = 100, Flip = true, Name = "Own" });
        var tilted = await refs.PlaneAsync(new RefPlaneRequest
        {
            Doc = asm, Kind = "three_points", Points = [[300, 0, 0], [300, 0, 10], [310, 10, 0]], Name = "Tilted",
        });
        string held = (await InsertAsync(asm, cube.Path, [0, 0, 500], Rot([0, 0, 1], 90), fixedState: true)).Component.Name;
        var bad = new List<string>();
        async Task Check(string what, EntityRef plane, double[] normal, double[] onPlane, double[] face, AsmRotation? turn, double side)
        {
            // The cube's centre 40 mm off the plane on that side, the face toward the plane 30 mm: the mate keeps it there.
            var at = onPlane.Zip(normal, (p, n) => p + side * n * 40).ToArray();
            string name = (await InsertAsync(asm, cube.Path, at, turn, fixedState: false)).Component.Name;
            var m = await Mate(asm, "distance", Face(name, face[0], face[1], face[2]), plane, distanceMm: 30);
            AssertPoint(at, m.Components.Single(c => c.Name == name).OriginMm);
            string line = Assert.Single(m.Verified, v => v.Contains("mm along the normal of"));
            string dir = string.Join(", ", normal.Select(x => (Math.Round(x, 3) + 0.0).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)));
            if (!line.Contains($"at {(side > 0 ? "30" : "-30")} mm along the normal of b ") || !line.EndsWith($"[{dir}]"))
                bad.Add($"{what}, {side * 30} along [{dir}]: {line}");
        }
        EntityRef Own(string name) => new() { Name = name };
        await Check("top", Own("top"), [0, 1, 0], [100, 0, 0], [0, -10, 0], null, 1);
        await Check("top, below it", Own("top"), [0, 1, 0], [150, 0, 0], [0, 10, 0], null, -1);
        await Check("front", Own("front"), [0, 0, 1], [200, 50, 0], [0, 0, -10], null, 1);
        await Check("right", Own("right"), [1, 0, 0], [0, 50, 200], [-10, 0, 0], null, 1);
        var on = own.Frame.Normal!;
        await Check("ref_plane's", Own("Own"), on, [0, -100, -100], [0, on[1] > 0 ? -10 : 10, 0], null, 1);
        // Turned 90° about z, a component's top plane faces -X in the assembly.
        await Check("a turned component's top", Plane(held, "top"), [-1, 0, 0], [0, 80, 500], [10, 0, 0], null, 1);
        // Tilted 45° about z, the cube turned with it.
        var tn = tilted.Frame.Normal!;
        await Check("a tilted plane", Own("Tilted"), tn, [300, 0, 60], [0, tn[1] > 0 ? -10 : 10, 0], Rot([0, 0, 1], 45), 1);
        Assert.True(bad.Count == 0, string.Join("\n", bad));

        // The same normal where a mirror names its plane.
        string seed = (await InsertAsync(asm, cube.Path, [-100, 60, 100])).Component.Name;
        var mir = await Pattern(new() { Doc = asm, Kind = "mirror", Components = [seed], Plane = Own("top") });
        Assert.Contains(mir.Verified, v => v.Contains("[0, 1, 0]"));
    }

    [Fact]
    public async Task A_distance_mate_with_flip_that_crosses_says_so_as_asked()
    {
        // S83: a cube inserted at x +80, a distance mate of 80 (aligned) took it to -80, warned (S50); the mate deleted and
        // added again with flip took it back to +80, and the warning said "if it should stay on the side it was on, delete
        // the mate", a second failure in its words. With flip asked, crossing is what was asked: said so.
        var a = await CubeAsync("flipA");
        var b = await CubeAsync("flipB");
        string asm = await NewAssemblyAsync("asm_flip");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [80, 0, 0])).Component.Name;
        var req = new AsmMateRequest
        {
            Doc = asm, Type = "distance", A = Plane(nb, "right"), B = Plane(na, "right"), DistanceMm = 80, Alignment = "aligned",
        };
        // flip false given: as SOLIDWORKS solves it (left out, the side would be kept, S191).
        var m1 = await Asm.MateAddAsync(req with { Flip = false });
        double at1 = m1.Components.Single(x => x.Name == nb).OriginMm![0];
        Assert.Equal(80, Math.Abs(at1), P);
        await new FeatureManagementService(S).DeleteAsync(asm, [m1.Mate.Name]);

        var m2 = await Asm.MateAddAsync(req with { Flip = true });
        double at2 = m2.Components.Single(x => x.Name == nb).OriginMm![0];
        Assert.True(Math.Abs(at2 + at1) <= P, $"precondition: flip moved the cube from {at1} to {at2} mm, not across");
        var w = Assert.Single(m2.Warnings ?? [], x => x.Contains("other side"));
        Assert.Contains("as flip asks", w);
        Assert.DoesNotContain("If it should stay on the side it was on", w);
    }

    [Fact]
    public async Task A_distance_or_angle_mate_without_flip_keeps_the_side_the_component_is_on()
    {
        // S191: a subassembly inserted at its exact place, a distance mate to where it already was: SOLIDWORKS moved it to
        // the mirror side, warned (S50), and each such mate took a delete and a second call with flip. An angle mate the
        // same. Without flip the side the component is on is kept: the mate is made again flipped when it crossed.
        var cube = await CubeAsync("s191");
        string sub = await NewAssemblyAsync("s191_sub");
        await InsertAsync(sub, cube.Path, [0, 0, 0], fixedState: true);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s191_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("s191_top");
        var c1 = await CubeAsync("s191C1");
        var c2 = await CubeAsync("s191C2");
        await InsertAsync(top, cube.Path, [0, 300, 0], fixedState: true);
        var cases = new List<string>();
        var bad = new List<string>();
        // Distance: one subassembly on each side of the top's right plane, each mated 75 mm to where it is.
        foreach (double x in new[] { -75.0, 75.0 })
        {
            string ns = (await InsertAsync(top, saved.SavedTo!, [x, 0, 0], fixedState: false)).Component.Name;
            var m = await Asm.MateAddAsync(new AsmMateRequest
            {
                Doc = top, Type = "distance", A = Plane(ns, "right"), B = new EntityRef { Name = "right" }, DistanceMm = 75,
            });
            double at = m.Components.Single(c => c.Name == ns).OriginMm![0];
            cases.Add($"{ns} from x {x}: x {at}; {string.Join(" | ", m.Verified)}; warnings: {string.Join(" | ", m.Warnings ?? [])}");
            if (Math.Abs(at - x) > P || m.Warnings?.Any(w => w.Contains("other side")) == true) bad.Add(ns);
            Assert.Contains(m.Verified, v => v.Contains("mm along the normal of b"));
        }
        // Angle: cubes turned +10° and -10° about y, each top on the top plane; an angle mate of 30° between its front and
        // the top's keeps the sense it was turned in (the sign of its x axis' z). Anti-aligned, SOLIDWORKS turned both the
        // other way (+10° to 210°, not 150°).
        foreach (var (part, deg, z, align) in new[]
                 {
                     (c1, 10.0, 100.0, "aligned"), (c2, -10.0, -100.0, "aligned"),
                     (c1, 10.0, 200.0, "anti_aligned"), (c2, -10.0, -200.0, "anti_aligned"),
                 })
        {
            var ins = await InsertAsync(top, part.Path, [0, 0, z], Rot([0, 1, 0], deg));
            string nc = ins.Component.Name;
            double zx0 = ins.Component.Rotation![2][0];
            await Mate(top, "coincident", Plane(nc, "top"), new EntityRef { Name = "top" });
            var m = await Asm.MateAddAsync(new AsmMateRequest
            {
                Doc = top, Type = "angle", A = Plane(nc, "front"), B = new EntityRef { Name = "front" }, AngleDeg = 30, Alignment = align,
            });
            double zx = m.Components.Single(c => c.Name == nc).Rotation![2][0];
            cases.Add($"{nc} turned {deg}° ({align}): x axis z {zx0:0.###} → {zx:0.###}; {string.Join(" | ", m.Verified)}; warnings: {string.Join(" | ", m.Warnings ?? [])}");
            if (Math.Sign(zx) != Math.Sign(zx0) || m.Warnings?.Any(w => w.Contains("other side")) == true) bad.Add(nc);
            Assert.Contains(m.Verified, v => v.Contains("planes at 30°"));
            Assert.Contains(m.Verified, v => v.Contains("° from b"));
        }
        Assert.True(bad.Count == 0, $"moved to the other side: {string.Join(", ", bad)}\n{string.Join("\n", cases)}");
        // A distance and an angle mate crossed at first and were made again, which the result says.
        Assert.True(cases.Any(c => c.Contains(": x ") && c.Contains("made again with flip")) &&
                    cases.Any(c => c.Contains("anti_aligned") && c.Contains("made again with flip")), string.Join("\n", cases));
    }

    [Fact]
    public async Task A_distance_mate_of_0_leaves_0_to_the_side_the_component_was_on()
    {
        // S324: a plane offset driven by a variable that is 0 now was refused ("distanceMm > 0"), so it was made coincident and
        // replaced when the variable changed. SOLIDWORKS takes 0; above it the mate's flip decides the side, whatever side the
        // component came from: without flip the side it was on is kept, by dimension_set and by an equation.
        var cube = await CubeAsync("s324");
        string asm = await NewAssemblyAsync("asm_s324");
        var fm = new FeatureManagementService(S);
        var eq = new PropertiesService(S);
        var right = new EntityRef { Name = "right" };
        async Task<double> X(string name) => (await ComponentAsync(asm, name)).OriginMm![0];
        foreach (double x in new[] { 30.0, -30.0 })
        {
            string n = (await InsertAsync(asm, cube.Path, [x, 0, x * 2], fixedState: false)).Component.Name;
            await Mate(asm, "coincident", Plane(n, "top"), new EntityRef { Name = "top" });
            var m = await Mate(asm, "distance", Plane(n, "right"), right, distanceMm: 0);
            Assert.Equal("distance", m.Mate.Type);
            Assert.Equal(0, m.Mate.DistanceMm!.Value, 1e-9);
            Assert.Equal(0, m.Components.Single(c => c.Name == n).OriginMm![0], P);
            Assert.Contains("planes 0 mm apart", m.Verified);
            Assert.Contains(m.Verified, v => v.Contains("above 0 it goes to the") && v.EndsWith("the side it was on"));
            Assert.DoesNotContain(m.Warnings ?? [], w => w.Contains("other side"));
            string dim = m.Mate.Dimension!;
            foreach (double v in new[] { 10.0, 0.0, 25.0, 0.0 })
            {
                var r = await fm.DimensionSetAsync(asm, [new DimensionValue { Name = dim, Value = v }]);
                Assert.Equal(v, r.Changes.Single().Value, 1e-9);
                Assert.Equal(Math.Sign(x) * v, await X(n), P);
                if (v == 0) await fm.RebuildAsync(asm, force: true); // the side is kept through it, unlike a point's below
            }
            string g = x > 0 ? "GAP_A" : "GAP_B";
            await eq.EquationSetManyAsync(asm, [new EquationInput { Lhs = g, Expression = "0" }, new EquationInput { Lhs = dim, Expression = $"\"{g}\"" }]);
            foreach (double v in new[] { 15.0, 0.0, 5.0 })
            {
                await eq.EquationSetManyAsync(asm, [new EquationInput { Lhs = g, Expression = v.ToString(System.Globalization.CultureInfo.InvariantCulture) }]);
                Assert.Equal(Math.Sign(x) * v, await X(n), P);
            }
        }

        // Where it already is, there is no side to keep: the result says which one it takes, and flip gives the other.
        var ends = new List<double>();
        foreach (bool flip in new[] { false, true })
        {
            string n = (await InsertAsync(asm, cube.Path, [0, 0, flip ? 200 : 300], fixedState: false)).Component.Name;
            var m = await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "distance", A = Plane(n, "right"), B = right, DistanceMm = 0, Flip = flip });
            string line = Assert.Single(m.Verified, v => v.Contains("above 0 it goes to the"));
            var side = System.Text.RegularExpressions.Regex.Match(line, @"to the ([+-]) side of the normal \[(-?[\d.]+), ");
            Assert.True(side.Success, line);
            Assert.Contains(flip ? "(flip false: the other)" : "(flip true: the other)", line);
            await fm.DimensionSetAsync(asm, [new DimensionValue { Name = m.Mate.Dimension!, Value = 10 }]);
            double at = await X(n), normal = double.Parse(side.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
            Assert.True(Math.Abs(at - (side.Groups[1].Value == "+" ? 10 : -10) * normal) <= P, $"{line}; at 10 mm it stands at {at}");
            ends.Add(at);
        }
        Assert.Equal(ends[0], -ends[1], P);

        // A limit mate that starts at its minimum of 0: the same side.
        string nl = (await InsertAsync(asm, cube.Path, [30, 0, 400], fixedState: false)).Component.Name;
        var lim = await Asm.MateAddAsync(new AsmMateRequest
        {
            Doc = asm, Type = "distance", A = Plane(nl, "right"), B = right, DistanceMm = 0, MinMm = 0, MaxMm = 20,
        });
        Assert.Equal(0, await X(nl), P);
        await fm.DimensionSetAsync(asm, [new DimensionValue { Name = lim.Mate.Dimension!, Value = 10 }]);
        Assert.Equal(10, await X(nl), P);

        // Two vertices: no plane keeps the side (after a forced rebuild SOLIDWORKS picked another direction), so 0 is warned of.
        string nf = (await InsertAsync(asm, cube.Path, [0, 0, 500], fixedState: true)).Component.Name;
        string nv = (await InsertAsync(asm, cube.Path, [-30, 20, 440], fixedState: false)).Component.Name;
        EntityRef Corner(string c) => new() { Component = c, Type = "vertex", At = [10, 10, 10] };
        var pt = await Mate(asm, "distance", Corner(nv), Corner(nf), distanceMm: 0);
        Assert.Contains(pt.Warnings ?? [], w => w.Contains("joins no plane"));
        Assert.Null((await fm.DimensionSetAsync(asm, [new DimensionValue { Name = pt.Mate.Dimension!, Value = 10 }])).Warnings);
        var zero = await fm.DimensionSetAsync(asm, [new DimensionValue { Name = pt.Mate.Dimension!, Value = 0 }]);
        Assert.Contains(zero.Warnings ?? [], w => w.Contains($"'{pt.Mate.Name}' joins no plane"));
        var neg = await Assert.ThrowsAsync<SwException>(() => Mate(asm, "distance", Plane(cube.Name + "-1", "front"), new EntityRef { Name = "front" }, distanceMm: -5));
        Assert.Contains("flip", neg.Hint ?? "");
    }

    [Fact]
    public async Task An_angle_mate_s_dimension_takes_0_and_turns_back_to_the_side_it_was_on()
    {
        // S324: dimension_set refused 0 on an angle mate's dimension ("must be in (0, 360] degrees"), the whole batch with it.
        // SOLIDWORKS takes it, and from 0 turns the component back to the side it was on. A part's own dimension still
        // refuses 0.
        var cube = await CubeAsync("s324a");
        string asm = await NewAssemblyAsync("asm_s324a");
        var fm = new FeatureManagementService(S);
        async Task<double> Turn(string name)
        {
            var r = (await ComponentAsync(asm, name)).Rotation!;
            return Math.Atan2(-r[2][0], r[0][0]) * 180 / Math.PI;
        }
        string last = "";
        foreach (double deg in new[] { 20.0, -20.0 })
        {
            string n = last = (await InsertAsync(asm, cube.Path, [0, 0, deg * 5], Rot([0, 1, 0], deg), fixedState: false)).Component.Name;
            await Mate(asm, "coincident", Plane(n, "top"), new EntityRef { Name = "top" });
            var m = await Mate(asm, "angle", Plane(n, "front"), new EntityRef { Name = "front" }, angleDeg: 30, alignment: "aligned");
            Assert.Equal(Math.Sign(deg) * 30, await Turn(n), 1e-4);
            foreach (double v in new[] { 0.0, 30.0, 0.0, 10.0 })
            {
                var r = await fm.DimensionSetAsync(asm, [new DimensionValue { Name = m.Mate.Dimension!, Value = v }]);
                Assert.Equal(v, r.Changes.Single().Value, 1e-9);
                Assert.Equal(Math.Sign(deg) * v, await Turn(n), 1e-4);
            }
        }
        var ex = await Assert.ThrowsAsync<SwException>(() => fm.DimensionSetAsync(asm, [new DimensionValue { Name = $"D1@Boss-Extrude1@{last}", Value = 0 }]));
        Assert.Contains("must be > 0 mm", ex.Message);
    }

    [Fact]
    public async Task Plane_mates_coincident_and_distance_reproduce_the_4000_mm3_overlap()
    {
        var a = await CubeAsync("mateA");
        var b = await CubeAsync("mateB");
        string asm = await NewAssemblyAsync("asm_mates");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [37, 23, -15])).Component.Name;

        var m1 = await Mate(asm, "coincident", Plane(na, "front"), Plane(nb, "front"));
        Assert.Equal("coincident", m1.Mate.Type);
        Assert.Null(m1.Mate.Error);
        Assert.Contains("planes coincide (0 mm apart)", m1.Verified);
        Assert.Contains(nb, m1.Moved!);
        Assert.All(m1.Resolved!, x => Assert.Equal("plane", x.Type));
        var m2 = await Mate(asm, "coincident", Plane(na, "top"), Plane(nb, "top"));
        Assert.Contains("planes coincide (0 mm apart)", m2.Verified);
        var m3 = await Mate(asm, "distance", Plane(na, "right"), Plane(nb, "right"), distanceMm: 10);
        Assert.Equal("distance", m3.Mate.Type);
        Assert.Equal(10, m3.Mate.DistanceMm!.Value, P);
        Assert.NotNull(m3.Mate.Dimension); // D1@Distance1: dimension_set drives it
        Assert.Contains("planes 10 mm apart", m3.Verified);

        var bInfo = m3.Components.Single(c => c.Name == nb);
        Assert.Equal(10, Math.Abs(bInfo.OriginMm![0]), P);
        Assert.Equal(0, bInfo.OriginMm[1], P);
        Assert.Equal(0, bInfo.OriginMm[2], P);
        Assert.Equal("fully", bInfo.Constrained); // GetConstrainedStatus after three plane mates (best guess)
        Assert.Equal(4000, (await Asm.InterferenceAsync(asm)).TotalVolumeMm3, V);

        var list = await Asm.MateListAsync(asm, 100, 0);
        Assert.Equal(3, list.Total);
        Assert.Equal(0, list.InError);
        Assert.Equal(["coincident", "coincident", "distance"], list.Mates.Select(x => x.Type));
        Assert.All(list.Mates, x =>
        {
            Assert.Equal(2, x.Entities.Count);
            Assert.All(x.Entities, e => Assert.Equal("plane", e.Kind));
            Assert.Equal(new[] { na, nb }.Order(StringComparer.Ordinal), x.Entities.Select(e => e.Component ?? "").Order(StringComparer.Ordinal));
            Assert.Null(x.Suppressed);
            Assert.Null(x.Error);
        });
        Assert.Equal(10, list.Mates[2].DistanceMm!.Value, P);
        Assert.Equal(3, (await ComponentAsync(asm, nb)).Mates);
        Assert.Single((await Asm.MateListAsync(asm, 1, 2)).Mates);
    }

    [Fact]
    public async Task Coincident_mates_take_the_assembly_s_origin_and_a_component_s_origin()
    {
        // S68: a coincident mate with an origin failed "SOLIDWORKS created no coincident mate … (unknown error (status 0))".
        var a = await CubeAsync("orgA");
        var b = await CubeAsync("orgB");
        var c = await CubeAsync("orgC");
        string asm = await NewAssemblyAsync("asm_origin");
        string na = (await InsertAsync(asm, a.Path, [37, 23, -15], fixedState: false)).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [80, 0, 0])).Component.Name;
        string nc = (await InsertAsync(asm, c.Path, [0, 80, 0])).Component.Name;

        // A's origin on the assembly's: A's origin lands at (0, 0, 0).
        var m1 = await Mate(asm, "coincident", new EntityRef { Component = na, Name = "origin" }, new EntityRef { Name = "origin" });
        Assert.Equal("coincident", m1.Mate.Type);
        Assert.All(m1.Resolved!, x => Assert.Equal("origin", x.Type));
        AssertPoint([0, 0, 0], m1.Components.Single(x => x.Name == na).OriginMm);
        AssertPoint([0, 0, 0], (await ComponentAsync(asm, na)).OriginMm);

        // B's origin on A's corner (10, 10, 10), and C's corner (-10, -10, -10) on B's origin: (10, 10, 10) and (20, 20, 20).
        var m2 = await Mate(asm, "coincident", new EntityRef { Component = nb, Name = "origin" }, new EntityRef { Component = na, Type = "vertex", At = [10, 10, 10] });
        AssertPoint([10, 10, 10], m2.Components.Single(x => x.Name == nb).OriginMm);
        var m3 = await Mate(asm, "coincident", new EntityRef { Component = nc, Type = "vertex", At = [-10, -10, -10] }, new EntityRef { Component = nb, Name = "origin" });
        AssertPoint([20, 20, 20], m3.Components.Single(x => x.Name == nc).OriginMm);
        var listed = await Asm.MateListAsync(asm, 100, 0);
        Assert.Equal(3, listed.Total);
        // S219: the assembly's origin has no component and is not a component gone.
        Assert.True(listed.InError == 0, ResultJson.Serialize(listed));
    }

    [Fact]
    public async Task A_plane_of_a_component_inside_a_subassembly_takes_a_mate()
    {
        // S69: "Could not select 'b' (plane 'Top Plane' of sub-1/part-1)": a nested component's plane was never selected.
        var cube = await CubeAsync("nestA");
        var other = await CubeAsync("nestB");
        string sub = await NewAssemblyAsync("nest_sub");
        await InsertAsync(sub, cube.Path, [0, 15, 0]);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"nest_sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("nest_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100])).Component.Name;
        string nb = (await InsertAsync(top, other.Path, [50, 40, 0], fixedState: false)).Component.Name;
        string inner = (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.Single(c => c.Parent == ns).Name;

        // B's top plane on the nested cube's (y = 15 in the top assembly): B's origin goes to y 15, x and z kept.
        var m = await Mate(top, "coincident", Plane(nb, "top"), Plane(inner, "top"));
        Assert.Equal("coincident", m.Mate.Type);
        Assert.Contains("planes coincide (0 mm apart)", m.Verified);
        Assert.Equal(15, m.Components.Single(x => x.Name == nb).OriginMm![1], P);
        Assert.Equal(15, (await ComponentAsync(top, nb)).OriginMm![1], P);
        var e = Assert.Single((await Asm.MateListAsync(top, 100, 0)).Mates).Entities;
        Assert.Contains(e, x => x.Component == inner && x.Name == "Top Plane");
    }

    [Fact]
    public async Task A_top_level_component_is_reached_by_its_name_when_a_nested_one_has_the_same_short_name()
    {
        // S70: a top-level component reached the nested one of the same short name (GetComponentByName returns the nested
        // one when it comes first). The same cube is in a subassembly (inserted first, twice) and at the top level:
        // "twin-1" must reach the top-level one, "sub-1/twin-1" the nested one.
        var cube = await CubeAsync("twin");
        string sub = await NewAssemblyAsync("twin_sub");
        await InsertAsync(sub, cube.Path, [0, 15, 0]);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"twin_sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("twin_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100])).Component.Name;
        string ns2 = (await InsertAsync(top, saved.SavedTo!, [0, 0, -100])).Component.Name;
        async Task<AsmComponentInfo> All(string n) => (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.Single(c => c.Name == n);
        string inner = (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.Single(c => c.Parent == ns).Name;
        string inner2 = (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.Single(c => c.Parent == ns2).Name;

        // With no top-level one yet, the short name is in both subassemblies: refused, naming both, nothing changed.
        string shortName = inner[(inner.LastIndexOf('/') + 1)..];
        var amb = await Assert.ThrowsAsync<SwException>(() => Set(new() { Doc = top, Component = shortName, Visible = false }));
        Assert.Equal(ErrorCodes.EntityAmbiguous, amb.Code);
        Assert.Contains(inner, amb.Message);
        Assert.Contains(inner2, amb.Message);
        Assert.True((await All(inner)).Visible && (await All(inner2)).Visible);

        string nt = (await InsertAsync(top, cube.Path, [50, 40, 0], fixedState: false)).Component.Name;
        Assert.Equal(shortName, nt);
        AssertPoint([0, 15, 100], (await All(inner)).OriginMm);

        // asm_component_move and asm_component_set by the short name act on the top-level one.
        Assert.Equal(nt, (await Move(new() { Doc = top, Component = nt, TranslateMm = [0, 0, 10] })).Component.Name);
        AssertPoint([50, 40, 10], (await All(nt)).OriginMm);
        AssertPoint([0, 15, 100], (await All(inner)).OriginMm);
        Assert.Equal(nt, (await Set(new() { Doc = top, Component = nt, Visible = false })).Component.Name);
        Assert.False((await All(nt)).Visible);
        Assert.True((await All(inner)).Visible);
        await Set(new() { Doc = top, Component = nt, Visible = true });

        // A plane and a face of the top-level one take a mate against the nested one's planes.
        var m = await Mate(top, "coincident", Plane(nt, "top"), Plane(inner, "top"));
        Assert.Contains("planes coincide (0 mm apart)", m.Verified);
        Assert.Equal(15, (await All(nt)).OriginMm![1], P);
        Assert.Equal("coincident", (await Mate(top, "coincident", new EntityRef { Component = nt, At = [10, 0, 0] }, Plane(inner, "right"))).Mate.Type);
        Assert.Equal(10, Math.Abs((await All(nt)).OriginMm![0]), P);
        AssertPoint([0, 15, 100], (await All(inner)).OriginMm);
        var mates = (await Asm.MateListAsync(top, 100, 0)).Mates;
        Assert.Equal(2, mates.Count);
        Assert.All(mates, x => Assert.Contains(x.Entities, e => e.Component == nt));
        Assert.All(mates, x => Assert.Contains(x.Entities, e => e.Component == inner));
    }

    [Fact]
    public async Task A_subassembly_mated_by_its_parts_counts_those_mates_apart()
    {
        // S255: a subassembly held by mates to its parts' faces and planes read "mates: 0", with no word of them.
        var cube = await CubeAsync("s255A");
        string sub = await NewAssemblyAsync("s255_sub");
        await InsertAsync(sub, cube.Path, [0, 0, 0]);
        await InsertAsync(sub, cube.Path, [0, 40, 0], fixedState: true);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s255_sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("s255_top");
        string nc = (await InsertAsync(top, cube.Path, [0, 0, 0])).Component.Name;
        string ns = (await InsertAsync(top, saved.SavedTo!, [60, 3, 4], fixedState: false)).Component.Name;
        var parts = (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.Where(c => c.Parent == ns)
            .Select(c => c.Name).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(2, parts.Count);
        // A face of one part, a plane of the other, and a plane of the subassembly itself.
        await Mate(top, "distance", new EntityRef { Component = nc, At = [10, 0, 0] }, new EntityRef { Component = parts[0], At = [-10, 0, 0] }, distanceMm: 5);
        await Mate(top, "distance", Plane(nc, "front"), Plane(parts[1], "front"), distanceMm: 7);
        await Mate(top, "coincident", Plane(nc, "top"), Plane(ns, "top"));

        var all = await Asm.ComponentListAsync(top, allLevels: true, 100, 0);
        var rows = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(all)).RootElement.GetProperty("components").EnumerateArray()
            .ToDictionary(r => r.GetProperty("name").GetString()!);
        static int? Int(System.Text.Json.JsonElement e, string p) => e.TryGetProperty(p, out var v) ? v.GetInt32() : null;
        string Counts(string n) => $"{Int(rows[n], "mates")}+{Int(rows[n], "matesToChildren")}";
        Assert.Equal("1+2", Counts(ns));
        Assert.Equal("3+", Counts(nc));
        Assert.Equal("1+", Counts(parts[0]));
        Assert.Equal("1+", Counts(parts[1]));

        // Every entity says where it is, in the assembly's coordinates.
        var listed = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(await Asm.MateListAsync(top, 100, 0))).RootElement;
        Assert.Equal("assembly", listed.GetProperty("frame").GetString());
        var mates = listed.GetProperty("mates").EnumerateArray().Select(m => m.GetProperty("entities").EnumerateArray().ToList()).ToList();
        static double[] Pick(System.Text.Json.JsonElement e)
        {
            Assert.True(e.TryGetProperty("pickMm", out var p), e.GetRawText());
            return p.EnumerateArray().Select(v => v.GetDouble()).ToArray();
        }
        // The two faces, 5 mm apart: each point is on its own face and on no other.
        foreach (var e in mates[0])
        {
            var on = await new InspectService(S).FaceListAsync(top, new EntityFilter { Near = Pick(e), WithinMm = 0.001 }, 50, 0);
            Assert.Equal(e.GetProperty("id").GetString(), Assert.Single(on.Faces).Id);
        }
        Assert.Equal(5, Math.Abs(Pick(mates[0][0])[0] - Pick(mates[0][1])[0]), P);
        // Front planes 7 mm apart: the cube's at z = 0, the part's at z = 7 or -7.
        Assert.Equal(0, Pick(mates[1].Single(e => e.GetProperty("component").GetString() == nc))[2], P);
        Assert.Equal(7, Math.Abs(Pick(mates[1].Single(e => e.GetProperty("component").GetString() == parts[1]))[2]), P);
        Assert.All(mates[2], e => Assert.Equal(0, Pick(e)[1], P));
    }

    [Fact]
    public async Task Mate_list_names_the_plane_face_edge_or_vertex_each_mate_takes()
    {
        // S62 (a): every entity read {component, kind: "plane"} alone, so a plane of a component and a planar face of it
        // could not be told apart. Now a plane or other feature gives its name, a face, edge or vertex the id face_list,
        // edge_list and vertex_list give it on the assembly, and a vertex its point.
        var a = await CubeAsync("mlA");
        var b = await CubeAsync("mlB");
        var c = await CubeAsync("mlC");
        string asm = await NewAssemblyAsync("asm_matelist");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [50, 7, 3])).Component.Name;
        string nc = (await InsertAsync(asm, c.Path, [0, 80, 0])).Component.Name;
        await Mate(asm, "coincident", Plane(na, "front"), Plane(nb, "front"));
        await Mate(asm, "coincident", new EntityRef { Component = na, At = [10, 0, 0] }, new EntityRef { Component = nb, At = [-10, 0, 0] });
        await Mate(asm, "coincident", new EntityRef { Name = "top" }, new EntityRef { Component = nb, Type = "edge", At = [0, -10, 10] });
        await Mate(asm, "coincident", Plane(na, "right"), new EntityRef { Component = nc, Type = "vertex", At = [10, 10, 10] });

        // An axis of the assembly (x = 0, z = 0, along y) on an edge of a fourth cube.
        var d = await CubeAsync("mlD");
        string nd = (await InsertAsync(asm, d.Path, [30, -60, 30])).Component.Name;
        var axis = await new ReferenceService(S).AxisAsync(asm, "two_planes", [new EntityRef { Name = "right" }, new EntityRef { Name = "front" }], null, null);
        await Mate(asm, "coincident", new EntityRef { Name = axis.Feature.Name }, new EntityRef { Component = nd, Type = "edge", At = [-10, 0, -10] });

        var listed = await Asm.MateListAsync(asm, 100, 0);
        var json = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(listed)).RootElement;
        var mates = json.GetProperty("mates").EnumerateArray().Select(m => m.GetProperty("entities").EnumerateArray().ToList()).ToList();
        Assert.Equal(5, mates.Count);
        // S219: the assembly's own plane has no component and is not a component gone.
        Assert.True(listed.InError == 0 && listed.Mates.All(m => m.ErrorName is null), json.GetRawText());
        static string? Str(System.Text.Json.JsonElement e, string p) => e.TryGetProperty(p, out var v) ? v.GetString() : null;
        string Row(System.Text.Json.JsonElement e) => e.GetRawText();
        // Two planes of two components, by name.
        Assert.All(mates[0], e => Assert.True(Str(e, "name") == "Front Plane" && Str(e, "id") is null, Row(e)));
        // Two faces, by the ids face_list gives on the assembly (B's -x face lies at assembly x = 10 after the mate).
        Assert.All(mates[1], e => Assert.True(Str(e, "id") is string id && id.StartsWith('F') && Str(e, "name") is null, Row(e)));
        var faces = await new InspectService(S).FaceListAsync(asm, new EntityFilter { Component = nb }, 50, 0);
        string bFace = faces.Faces.Single(f => Math.Abs(f.PickMm[0] - 10) < P).Id;
        Assert.Equal(bFace, Str(mates[1].Single(e => Str(e, "component") == nb), "id"));
        // The assembly's own plane (no component) and an edge of B.
        var top = mates[2].Single(e => Str(e, "component") is null);
        Assert.True(Str(top, "name") == "Top Plane", Row(top));
        var edge = mates[2].Single(e => Str(e, "component") == nb);
        Assert.True(Str(edge, "id") is string eid && eid.StartsWith('E'), Row(edge));
        // A plane and a vertex, with the vertex's point: C's corner (10, 10, 10) on A's right plane (x = 0).
        Assert.True(Str(mates[3].Single(e => Str(e, "component") == na), "name") == "Right Plane", Row(mates[3][0]));
        var vertex = mates[3].Single(e => Str(e, "component") == nc);
        Assert.True(Str(vertex, "id") is string vid && vid.StartsWith('V'), Row(vertex));
        // S255: each entity gives its point, the frame said once. A face's and an edge's are the listings' own.
        Assert.Equal("assembly", Str(json, "frame"));
        double[] Pick(System.Text.Json.JsonElement e)
        {
            Assert.True(e.TryGetProperty("pickMm", out var p), Row(e));
            return p.EnumerateArray().Select(v => v.GetDouble()).ToArray();
        }
        var aFaces = await new InspectService(S).FaceListAsync(asm, new EntityFilter { Component = na }, 50, 0);
        foreach (var e in mates[1]) AssertPoint(faces.Faces.Concat(aFaces.Faces).Single(f => f.Id == Str(e, "id")).PickMm, Pick(e));
        var edges = await new InspectService(S).EdgeListAsync(asm, new EntityFilter { Component = nb }, 50, 0, false);
        AssertPoint(edges.Edges.Single(x => x.Id == Str(edge, "id")).MidMm, Pick(edge));
        Assert.All(mates[0], e => Assert.Equal(0, Pick(e)[2], P));                          // the Front planes, together
        Assert.Equal(0, Pick(top)[1], P);                                                   // the assembly's Top plane
        Assert.Equal(0, Pick(mates[3].Single(e => Str(e, "component") == na))[0], P);      // A's Right plane
        Assert.Equal(0, Pick(vertex)[0], P);
        var onAxis = Pick(mates[4].Single(e => Str(e, "component") is null));
        Assert.Equal(0, onAxis[0], P);
        Assert.Equal(0, onAxis[2], P);
    }

    [Fact]
    public async Task Mates_to_a_child_gone_from_a_subassembly_on_disk_read_in_error()
    {
        // S219: a subassembly swapped on disk for a copy that lacks a child mated from outside. Its mates read healthy:
        // entities with no component, "inError": 0, model_review clean; and asm_component_list, before any rebuild, read
        // the constrained status of before. Now each such mate is in error ("its component is gone"), counted in inError
        // and in the review's errors, and a listing before the rebuild says constrained was read before it.
        var a = await CubeAsync("goneA");
        var b = await CubeAsync("goneB");
        var c = await CubeAsync("goneC");
        string sub = await NewAssemblyAsync("gone_sub");
        string na = (await InsertAsync(sub, a.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string subPath = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"gone_sub_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        string lackPath = Path.Combine(_dir, $"gone_lack_{_tag}.sldasm");
        await Docs.SaveAsync(sub, "copy", lackPath, overwrite: false);
        string nb = (await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: true)).Component.Name;
        await Docs.SaveAsync(sub, "inPlace", null, overwrite: false);

        string top = await NewAssemblyAsync("gone_top");
        string ns = (await InsertAsync(top, subPath, [0, 0, 0], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [100, 5, 3], fixedState: false)).Component.Name;
        string toB1 = (await Mate(top, "coincident", new EntityRef { Component = nc, At = [-10, 0, 0] },
            new EntityRef { Component = $"{ns}/{nb}", At = [10, 0, 0] })).Mate.Name;
        string toB2 = (await Mate(top, "coincident", Plane(nc, "top"), Plane($"{ns}/{nb}", "top"))).Mate.Name;
        string toA = (await Mate(top, "coincident", Plane(nc, "front"), Plane($"{ns}/{na}", "front"))).Mate.Name;
        Assert.Equal("fully", (await ComponentAsync(top, nc)).Constrained);
        string topPath = (await Docs.SaveAsync(top, "as", Path.Combine(_dir, $"gone_top_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(top, save: false, discard: true);
        await Docs.CloseAsync(sub, save: false, discard: true);

        // The subassembly on disk swapped for the copy without B; the top assembly opened again.
        File.Copy(lackPath, subPath, overwrite: true);
        var o = await new OpenService(S).OpenAsync(topPath, false, null);
        _asms.Add(o.Document.Handle);
        string h = o.Document.Handle;
        var raw = await TestHooks.MateEntitiesRawAsync(S, h);
        var pending = await TestHooks.NeedsRebuildAsync(S, h);
        string state = $"open: {ResultJson.Serialize(o)} | raw: {string.Join(" ; ", raw)} | needsRebuild: " +
                       string.Join(", ", pending.Select(x => $"{x.Key}={x.Value}"));

        // (b) Listed before any rebuild: constrained is said to be read before it.
        var listed = await Asm.ComponentListAsync(h, false, 100, 0);
        string lw = string.Join(" | ", listed.Warnings ?? []);
        string comps = string.Join(", ", listed.Components.Select(x => $"{x.Name} {x.Constrained} mates={x.Mates}"));

        var ml = await Asm.MateListAsync(h, 100, 0);
        string mates = ResultJson.Serialize(ml);
        Assert.True(ml.InError == 2, $"inError {ml.InError}, expected 2 (the mates to {nb}): {mates} | {state}");
        foreach (string gone in new[] { toB1, toB2 })
        {
            var row = ml.Mates.Single(m => m.Name == gone);
            Assert.True(row.ErrorName?.Contains("component is gone", StringComparison.Ordinal) == true, $"{gone}: {mates}");
        }
        var healthy = ml.Mates.Single(m => m.Name == toA);
        Assert.True(healthy.ErrorName is null, $"{toA}: {mates}");

        var review = await new ReviewService(S).ReviewAsync(h);
        string rv = ResultJson.Serialize(review);
        Assert.True(review.ErrorCount >= 2, $"review: {rv}");
        foreach (string gone in new[] { toB1, toB2 })
            Assert.True(review.Issues.Any(i => i.Kind == "mate_error" && i.Severity == "error" && i.Where == gone &&
                                               i.Message.Contains("component is gone", StringComparison.Ordinal)), $"{gone}: {rv}");
        Assert.DoesNotContain(review.Issues, i => i.Where == toA);

        Assert.True(lw.Contains("constrained", StringComparison.Ordinal) && lw.Contains("doc_rebuild", StringComparison.Ordinal),
            $"asm_component_list before the rebuild: no word that constrained was read before it: '{lw}' | {comps} | {state}");
        Assert.True(listed.ReadBeforeRebuild == true, comps);

        // Rebuilt, SOLIDWORKS still gives the mates no error: they stay in error here, and the listing has no such word.
        await new FeatureManagementService(S).RebuildAsync(h);
        var after = await Asm.MateListAsync(h, 100, 0);
        Assert.True(after.InError == 2, ResultJson.Serialize(after));
        Assert.All(after.Mates.Where(m => m.Name != toA), m => Assert.Contains(m.Entities, e => e.Gone == true && e.Component is null));
        var relisted = await Asm.ComponentListAsync(h, false, 100, 0);
        Assert.True(relisted.ReadBeforeRebuild is null && relisted.Warnings is null, ResultJson.Serialize(relisted));
    }

    [Fact]
    public async Task Concentric_mate_puts_the_shaft_on_the_bore_axis_and_tangent_lays_one_on_the_plate()
    {
        var plate = await PlateAsync("plate");
        var shaft = await ShaftAsync("shaft");
        string asm = await NewAssemblyAsync("asm_conc");
        string np = (await InsertAsync(asm, plate.Path, [0, 0, 0])).Component.Name;
        // Lying along z, away from the bore: the mate has to turn and move it.
        string ns = (await InsertAsync(asm, shaft.Path, [25, 40, -30], Rot([1, 0, 0], 90))).Component.Name;

        var r = await Mate(asm, "concentric",
            new EntityRef { Component = np, At = [5, 5, 0] },   // the bore, in the plate's coordinates
            new EntityRef { Component = ns, At = [5, 15, 0] }); // the shaft's side, in the shaft's coordinates
        Assert.Equal("concentric", r.Mate.Type);
        Assert.Contains("axes coincide", r.Verified);
        Assert.All(r.Resolved!, x => Assert.Equal("face", x.Type));
        Assert.Contains(ns, r.Moved!);
        var s = r.Components.Single(c => c.Name == ns);
        // The shaft axis (its y axis through its origin) is now the bore axis, the assembly y axis.
        Assert.Equal(0, s.OriginMm![0], P);
        Assert.Equal(0, s.OriginMm[2], P);
        Assert.Equal(1, Math.Abs(s.Rotation![1][1]), 1e-9);
        // r 5 in an r 5 bore: touching, no overlap volume.
        Assert.Equal(0, (await Asm.InterferenceAsync(asm, [np, ns])).TotalVolumeMm3, 1e-3);

        // A second shaft, tangent to the plate's top face (y = 10): its axis ends up 5 mm from it, parallel to it.
        string ns2 = (await InsertAsync(asm, shaft.Path, [0, 60, 60], Rot([1, 0, 0], 90))).Component.Name;
        var t = await Mate(asm, "tangent", new EntityRef { Component = np, At = [15, 10, 15] }, new EntityRef { Component = ns2, At = [5, 15, 0] });
        Assert.Equal("tangent", t.Mate.Type);
        Assert.Contains(t.Verified, c => c.StartsWith("cylinder touches the plane", StringComparison.Ordinal));
        var s2 = t.Components.Single(c => c.Name == ns2);
        Assert.Equal(0, s2.Rotation![1][1], 1e-9); // the shaft axis is horizontal
        Assert.Equal(5, Math.Abs(s2.OriginMm![1] - 10), P);
    }

    [Fact]
    public async Task A_distance_mate_takes_a_hole_s_axis_by_a_point_on_its_wall()
    {
        // S243: {component, type:"axis", at} was refused: "'at' works for face, edge, vertex and sketch_point; use 'name' for axis".
        var plate = await PlateAsync("axis_plate");
        string asm = await NewAssemblyAsync("asm_axis_at");
        string p = (await InsertAsync(asm, plate.Path, [50, 7, 3], fixedState: false)).Component.Name;
        // The bore runs along y through the plate's origin; 12 mm is to its axis, not to its wall (r 5).
        var m = await Mate(asm, "distance", new EntityRef { Component = p, Type = "axis", At = [5, 5, 0] }, new EntityRef { Name = "right" }, distanceMm: 12);
        AssertPoint([12, 7, 3], m.Components.Single(c => c.Name == p).OriginMm);
        Assert.Contains(m.Verified, v => v.Contains("line 12 mm from the plane"));
        Assert.Equal("axis", m.Resolved!.Single(r => r.Input == "a").Type);
        Assert.Single(m.Mate.Entities, x => x.Component == p);
        // The other side is kept too (S191): the axis at -30 goes to -12.
        await new FeatureManagementService(S).DeleteAsync(asm, [m.Mate.Name]);
        await Move(new AsmMoveRequest { Doc = asm, Component = p, TranslateMm = [-42, 0, 0] });
        m = await Mate(asm, "distance", new EntityRef { Component = p, Type = "axis", At = [5, 5, 0] }, new EntityRef { Name = "right" }, distanceMm: 12);
        AssertPoint([-12, 7, 3], m.Components.Single(c => c.Name == p).OriginMm);
    }

    /// <summary>A 40 × 10 × 40 plate (y 0..10, centred) with one hole along y at x 3, z -4: r 5, or a cone r 5 at y 0.</summary>
    private async Task<PartFile> OffsetHoleAsync(string name, bool cone)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 40, HeightMm = 40 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [3, 4], RadiusMm = 5 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all", DraftDeg = cone ? 10 : null });
        return await SaveAsync(doc, name);
    }

    [Fact]
    public async Task The_axis_of_a_round_face_takes_the_mates_the_face_does_not()
    {
        // S243: the face itself gives no coincident or parallel mate with a plane, a limit distance to its wall, and a cone
        // no distance; its axis takes them. The parts have no window of their own, as a component's usually has not.
        var hole = await OffsetHoleAsync("axis_hole", cone: false);
        var cone = await OffsetHoleAsync("axis_cone", cone: true);
        foreach (var f in new[] { hole, cone }) await Docs.CloseAsync(f.Doc, save: false, discard: true);
        string asm = await NewAssemblyAsync("asm_axis_mates");
        var right = new EntityRef { Name = "right" };
        foreach (var (part, wall) in new[] { (hole, 5.0), (cone, 5.0) })
        {
            double z = part == hole ? 0 : 100;
            string n = (await InsertAsync(asm, part.Path, [70, 31, z], fixedState: false)).Component.Name;
            // A rim point: the flat face there is not taken for the round one.
            var axis = new EntityRef { Component = n, Type = "axis", At = [3 + wall, 0, -4] };
            async Task<double> X(AsmMateRequest q, string check)
            {
                var m = await MateQ(q);
                Assert.Null(m.Mate.Error);
                Assert.True(m.Verified.Any(v => v.Contains(check)), $"'{check}' not in {string.Join(" / ", m.Verified)}");
                double x = m.Components.Single(c => c.Name == n).OriginMm![0];
                await new FeatureManagementService(S).DeleteAsync(asm, [m.Mate.Name]);
                return x;
            }
            Assert.Equal(9, await X(new() { Doc = asm, Type = "distance", A = axis, B = right, DistanceMm = 12 }, "line 12 mm from the plane"), P);
            Assert.Equal(9, await X(new() { Doc = asm, Type = "distance", A = axis, B = right, DistanceMm = 12, MinMm = 5, MaxMm = 20 }, "distance 12 mm, within the limits"), P);
            Assert.Equal(-3, await X(new() { Doc = asm, Type = "coincident", A = axis, B = right }, "line lies in the plane"), P);
            Assert.Equal(-3, await X(new() { Doc = asm, Type = "parallel", A = axis, B = right }, "line and plane parallel"), P);
        }

        // The types CreateMate makes: a limit angle of two axes, and the axes mirrored about a plane.
        string s1 = (await InsertAsync(asm, hole.Path, [-40, 0, 200], fixedState: true)).Component.Name;
        string s2 = (await InsertAsync(asm, hole.Path, [90, 0, 205], fixedState: false)).Component.Name;
        EntityRef Hole(string comp) => new() { Component = comp, Type = "axis", At = [8, 5, -4] };
        var turned = await MateQ(new() { Doc = asm, Type = "angle", A = Hole(s2), B = Hole(s1), AngleDeg = 30, MinDeg = 10, MaxDeg = 60 });
        Assert.Contains(turned.Verified, v => v.Contains("within the limits 10..60°"));
        await new FeatureManagementService(S).DeleteAsync(asm, [turned.Mate.Name]);
        var mirror = await MateQ(new() { Doc = asm, Type = "symmetric", A = Hole(s1), B = Hole(s2), Plane = right });
        Assert.Contains("the axes are mirror images in the symmetry plane", mirror.Verified);

        // Two components at one place: the axis taken is the named one's, whichever a pick in the assembly would give, and a
        // measure that has to look into the part leaves the assembly unchanged and the part without a window.
        string fixedOne = (await InsertAsync(asm, hole.Path, [0, 0, 300], fixedState: true)).Component.Name;
        string free = (await InsertAsync(asm, hole.Path, [0, 0, 300], fixedState: false)).Component.Name;
        await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"axis_mates_{_tag}.sldasm"), overwrite: false);
        foreach (string n in new[] { free, fixedOne })
            Assert.Equal(3, (await new MeasureService(S).MeasureAsync(asm, Hole(n), right)).DistanceMm!.Value, P);
        var open = await Docs.ListAsync();
        Assert.False(open.Documents.Single(x => x.Handle == asm).Dirty);
        foreach (var (a, b) in new[] { (free, fixedOne), (fixedOne, free) })
        {
            var m = await Mate(asm, "coincident", new EntityRef { Component = a, Type = "axis", At = [8, 5, -4] }, new EntityRef { Component = b, Type = "axis", At = [8, 5, -4] });
            Assert.Equal(new[] { a, b }.Order(), m.Mate.Entities.Select(x => x.Component).OfType<string>().Order()); // SOLIDWORKS orders them
            Assert.Contains("lines coincide", m.Verified);
            await new FeatureManagementService(S).DeleteAsync(asm, [m.Mate.Name]);
        }

        // A flat face has no axis; the hole's centre is on no wall.
        int mates = (await Asm.MateListAsync(asm)).Total;
        var flat = await Assert.ThrowsAsync<SwException>(() => Mate(asm, "distance", new EntityRef { Component = free, Type = "axis", At = [15, 10, 15] }, right, distanceMm: 12));
        Assert.Equal(ErrorCodes.InvalidArgument, flat.Code);
        Assert.Contains("is a plane, not a cylinder or a cone", flat.Message);
        Assert.Contains("wall", flat.Hint ?? "");
        var centre = await Assert.ThrowsAsync<SwException>(() => Mate(asm, "distance", new EntityRef { Component = free, Type = "axis", At = [3, 5, -4] }, right, distanceMm: 12));
        Assert.Equal(ErrorCodes.EntityNotFound, centre.Code);
        Assert.Contains("wall", centre.Hint ?? "");
        Assert.Equal(mates, (await Asm.MateListAsync(asm)).Total);
    }

    [Fact]
    public async Task The_axis_of_a_round_face_is_measured_as_a_reference_axis_on_it_is()
    {
        // S243: the hole's wall reads its own distance (68), its axis the axis' (73), as the part's reference axis does.
        var hole = await OffsetHoleAsync("axis_meas", cone: false);
        await new ReferenceService(S).AxisAsync(hole.Doc, "cylinder", [new EntityRef { Type = "face", At = [8, 5, -4] }], null, "HoleAxis");
        await Docs.SaveAsync(hole.Doc, "in_place", null, overwrite: false);
        var cone = await OffsetHoleAsync("axis_measc", cone: true);
        string asm = await NewAssemblyAsync("asm_axis_meas");
        string a = (await InsertAsync(asm, hole.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string b = (await InsertAsync(asm, hole.Path, [70, 31, 9], fixedState: false)).Component.Name;
        string c = (await InsertAsync(asm, cone.Path, [170, 31, 9], fixedState: false)).Component.Name;
        var measure = new MeasureService(S);
        EntityRef At(string comp) => new() { Component = comp, Type = "axis", At = [8, 0, -4] };
        var named = new EntityRef { Component = b, Type = "axis", Name = "HoleAxis" };
        var others = new (string What, EntityRef R)[]
        {
            ("plane", new() { Name = "right" }), ("face", new() { Component = a, Type = "face", At = [20, 5, 0] }),
            ("vertex", new() { Component = a, Type = "vertex", At = [20, 10, 20] }), ("edge", new() { Component = a, Type = "edge", At = [20, 5, 20] }),
            ("component", new() { Type = "component", Name = a }),
        };
        foreach (var (what, r) in others)
        {
            var want = await measure.MeasureAsync(asm, named, r);
            var got = await measure.MeasureAsync(asm, At(b), r);
            Assert.True(want.DistanceMm is double w && got.DistanceMm is double g && Math.Abs(w - g) <= P, $"{what}: {got.DistanceMm}, the reference axis {want.DistanceMm}");
            Assert.Equal(want.AngleDeg, got.AngleDeg);
            Assert.Equal(want.Parallel, got.Parallel);
        }
        var plane = await measure.MeasureAsync(asm, At(b), new EntityRef { Name = "right" });
        Assert.Equal(73, plane.DistanceMm!.Value, P);
        Assert.Equal(("axis", "assembly"), (plane.Resolved[0].Type, plane.Resolved[0].Frame));
        Assert.Equal(173, (await measure.MeasureAsync(asm, new EntityRef { Name = "right" }, At(c))).DistanceMm!.Value, P);
        // Both of them axes: 70 along x and 9 along z.
        Assert.Equal(Math.Sqrt(70 * 70 + 81), (await measure.MeasureAsync(asm, At(a), At(b))).DistanceMm!.Value, P);
        // In the part itself, no component named.
        Assert.Equal(3, (await measure.MeasureAsync(cone.Doc, new EntityRef { Type = "axis", At = [8, 0, -4] }, new EntityRef { Name = "right" })).DistanceMm!.Value, P);
        var flat = await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(cone.Doc, new EntityRef { Type = "axis", At = [15, 10, 15] }, new EntityRef { Name = "right" }));
        Assert.Contains("is a plane, not a cylinder or a cone", flat.Message);
    }

    [Fact]
    public async Task The_axis_of_one_of_two_small_holes_close_together_is_the_one_asked()
    {
        // S243: a pick goes through the screen; fitted to a 600 mm part, axes 2 mm apart fall within a pixel or two.
        string doc = await NewPartAsync("axis_small");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 600, HeightMm = 40 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [.. new[] { 100.0, 102, 104 }.Select(x => new SketchEntity { Kind = "circle", Center = [x, 0], RadiusMm = 0.5 })]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        var part = await SaveAsync(doc, "axis_small");
        var measure = new MeasureService(S);
        foreach (int view in new[] { 5, 7 }) // top (end-on), isometric
        {
            await TestHooks.ShowViewAsync(S, doc, view);
            foreach (double x in new[] { 100.0, 102, 104 })
                Assert.Equal(x, (await measure.MeasureAsync(doc, new EntityRef { Type = "axis", At = [x + 0.5, 5, 0] }, new EntityRef { Name = "right" })).DistanceMm!.Value, P);
        }
        await Docs.CloseAsync(doc, save: false, discard: true);
        string asm = await NewAssemblyAsync("asm_axis_small");
        string n = (await InsertAsync(asm, part.Path, [0, 0, 0], fixedState: false)).Component.Name;
        foreach (double x in new[] { 100.0, 102, 104 })
        {
            var m = await Mate(asm, "distance", new EntityRef { Component = n, Type = "axis", At = [x + 0.5, 5, 0] }, new EntityRef { Name = "right" }, distanceMm: 50);
            Assert.Equal(50 - x, m.Components.Single(c => c.Name == n).OriginMm![0], P);
            await new FeatureManagementService(S).DeleteAsync(asm, [m.Mate.Name]);
        }
    }

    [Fact]
    public async Task Parallel_perpendicular_and_angle_mates_orient_the_component()
    {
        var a = await CubeAsync("angA");
        var b = await CubeAsync("angB");
        string asm = await NewAssemblyAsync("asm_angle");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [60, 0, 0])).Component.Name;

        var par = await Mate(asm, "parallel", Plane(na, "top"), Plane(nb, "top"));
        Assert.Equal("parallel", par.Mate.Type);
        Assert.Contains("planes parallel", par.Verified);
        var ang = await Mate(asm, "angle", Plane(na, "front"), Plane(nb, "front"), angleDeg: 30);
        Assert.Equal("angle", ang.Mate.Type);
        Assert.Contains(ang.Verified, c => c.Contains("planes at 30°", StringComparison.Ordinal));
        var rows = ang.Components.Single(c => c.Name == nb).Rotation!;
        Assert.Equal(1, Math.Abs(rows[1][1]), 1e-9);                       // still upright: the top planes stay parallel
        Assert.Equal(Math.Cos(Units.Rad(30)), Math.Abs(rows[2][2]), 1e-9); // turned 30° about y
        var listed = (await Asm.MateListAsync(asm, 100, 0)).Mates.Single(x => x.Type == "angle");
        Assert.True(Math.Abs(listed.AngleDeg!.Value - 30) < 1e-6 || Math.Abs(listed.AngleDeg.Value - 150) < 1e-6, $"angle {listed.AngleDeg}");

        // A third instance, tilted 45° about z: perpendicular turns its top plane square to A's right plane.
        string nc = (await InsertAsync(asm, b.Path, [0, 60, 0], Rot([0, 0, 1], 45))).Component.Name;
        var per = await Mate(asm, "perpendicular", Plane(na, "right"), Plane(nc, "top"));
        Assert.Equal("perpendicular", per.Mate.Type);
        Assert.Contains("planes perpendicular", per.Verified);
        Assert.Equal(0, per.Components.Single(c => c.Name == nc).Rotation![0][1], 1e-9); // its y axis has no x component
    }

    [Fact]
    public async Task Lock_mate_keeps_the_relative_position_of_two_components()
    {
        var a = await CubeAsync("lockA");
        var b = await CubeAsync("lockB");
        string asm = await NewAssemblyAsync("asm_lock");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [30, 5, -7], Rot([0, 1, 0], 30))).Component.Name;

        var r = await Mate(asm, "lock", new EntityRef { Name = na }, new EntityRef { Name = nb });
        Assert.Equal("lock", r.Mate.Type);
        Assert.Contains(r.Verified, c => c.Contains("keep their relative position", StringComparison.Ordinal));
        Assert.Null(r.Moved);
        var info = await ComponentAsync(asm, nb);
        AssertPoint([30, 5, -7], info.OriginMm);
        Assert.Equal("fully", info.Constrained); // best guess for a component locked to a fixed one
    }

    [Fact]
    public async Task A_lock_mate_s_components_give_no_point_and_an_origin_at_the_origin_keeps_its_own()
    {
        // S300 (b): a lock mate's entities read pickMm [0, 0, 0] for components standing elsewhere.
        var a = await CubeAsync("lkA");
        string asm = await NewAssemblyAsync("asm_lockpt");
        string na = (await InsertAsync(asm, a.Path, [40, 0, 0], fixedState: true)).Component.Name;
        string nb = (await InsertAsync(asm, a.Path, [80, 5, -7], fixedState: false)).Component.Name;
        var lk = await Mate(asm, "lock", new EntityRef { Name = na }, new EntityRef { Name = nb });
        // A real point at the origin still has its point.
        string nc = (await InsertAsync(asm, a.Path, [20, 30, 40], fixedState: false)).Component.Name;
        var og = await Mate(asm, "coincident", new EntityRef { Component = nc, Name = "origin" }, new EntityRef { Name = "origin" });
        var rows = (await Asm.MateListAsync(asm, 100, 0)).Mates;
        foreach (var row in new[] { lk.Mate, rows.Single(m => m.Name == lk.Mate.Name) })
            Assert.All(row.Entities, e => Assert.True(e.PickMm is null, ResultJson.Serialize(lk) + " | " + string.Join(", ", row.Entities.Select(x => x.Kind))));
        foreach (var row in new[] { og.Mate, rows.Single(m => m.Name == og.Mate.Name) })
            Assert.All(row.Entities, e => AssertPoint([0, 0, 0], e.PickMm));
    }

    [Fact]
    public async Task Mates_put_in_error_by_a_part_edit_are_all_counted()
    {
        // S300 (a): inError 1 above two rows with error 51, one of them marked a warning.
        var a = await CubeAsync("errA");
        var b = await CubeAsync("errB");
        string asm = await NewAssemblyAsync("asm_errcount");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [0, 0, 25], fixedState: false)).Component.Name;
        await Mate(asm, "coincident", new EntityRef { Component = nb, At = [0, 0, -10] }, new EntityRef { Component = na, At = [0, 0, 10] });
        var plane = await new ReferenceService(S).PlaneAsync(new RefPlaneRequest { Doc = asm, Kind = "offset", Base = new EntityRef { Name = "front" }, OffsetMm = 30 });
        await Mate(asm, "coincident", new EntityRef { Component = nb, At = [0, 0, 10] }, new EntityRef { Name = plane.Feature.Name });
        Assert.Equal(0, (await Asm.MateListAsync(asm, 100, 0)).InError);
        var fm = new FeatureManagementService(S);
        await fm.DimensionSetAsync(a.Doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 30 }]);
        await fm.RebuildAsync(asm);
        var list = await Asm.MateListAsync(asm, 100, 0);
        var json = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(list)).RootElement;
        int counted = json.GetProperty("inError").GetInt32() + (json.TryGetProperty("inWarning", out var w) ? w.GetInt32() : 0);
        int rows = list.Mates.Count(m => m.Error is not null);
        Assert.True(rows == 2 && counted == rows && list.Mates.Any(m => m.Warning == true), $"{rows} rows in error, {counted} counted: {json.GetRawText()}");
    }

    [Fact]
    public async Task A_plane_off_a_component_s_face_names_that_face_on_a_tie()
    {
        // S299, the component path: a plane parallel to a face of a cube, 10 off it.
        var a = await CubeAsync("tieA");
        string asm = await NewAssemblyAsync("asm_tie");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0], fixedState: true)).Component.Name;
        var measure = new MeasureService(S);
        var refs = new ReferenceService(S);
        foreach (var (name, flip, at) in new[] { ("right", false, new double[] { 10, 0, 0 }), ("right", true, [-10, 0, 0]), ("top", false, [0, 10, 0]), ("front", false, [0, 0, 10]) })
        {
            var plane = await refs.PlaneAsync(new RefPlaneRequest { Doc = asm, Kind = "offset", Base = new EntityRef { Name = name }, OffsetMm = 20, Flip = flip });
            var p = new EntityRef { Name = plane.Feature.Name };
            var body = new EntityRef { Type = "component", Name = na };
            var end = await measure.MeasureAsync(asm, p, new EntityRef { Type = "face", Component = na, At = at });
            foreach (var r in new[] { await measure.MeasureAsync(asm, p, body), await measure.MeasureAsync(asm, body, p) })
            {
                Assert.Equal(10, r.DistanceMm!.Value, P);
                Assert.True(r.NearestFace == end.Resolved[1].Id && r.Parallel == true && r.NormalDistanceMm is double n && Math.Abs(n - 10) < P,
                    $"{name} {flip}: expected {end.Resolved[1].Id}: {ResultJson.Serialize(r)}");
            }
        }
    }

    [Fact]
    public async Task Mates_that_cant_hold_are_refused_rolled_back_and_nothing_moves()
    {
        var a = await CubeAsync("negA");
        var b = await CubeAsync("negB");
        string asm = await NewAssemblyAsync("asm_neg");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [50, 0, 0])).Component.Name;

        // Refused before any COM call.
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => Mate(asm, "distance", Plane(na, "front"), Plane(nb, "front")))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => Mate(asm, "glue", Plane(na, "front"), Plane(nb, "front")))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => Mate(asm, "angle", Plane(na, "front"), Plane(nb, "front"), angleDeg: 270))).Code);
        // Refused after resolving: one component on both sides, or no component at all.
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => Mate(asm, "coincident", Plane(nb, "front"), Plane(nb, "top")))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => Mate(asm, "coincident", new EntityRef { Name = "front" }, new EntityRef { Name = "top" }))).Code);
        Assert.Equal(ErrorCodes.EntityNotFound,
            (await Assert.ThrowsAsync<SwException>(() => Mate(asm, "coincident", Plane(na, "front"), Plane("nope-1", "front")))).Code);

        // Planes can't be concentric: SOLIDWORKS refuses; nothing is left and B stays where it was.
        AssertFailed(await Assert.ThrowsAsync<SwException>(() => Mate(asm, "concentric", Plane(na, "front"), Plane(nb, "front"))));
        Assert.Equal(0, (await Asm.MateListAsync(asm, 100, 0)).Total);
        AssertPoint([50, 0, 0], (await ComponentAsync(asm, nb)).OriginMm);

        // Over-defined: three coincident plane mates place B completely; a 10 mm distance between the right planes conflicts.
        await Mate(asm, "coincident", Plane(na, "front"), Plane(nb, "front"));
        await Mate(asm, "coincident", Plane(na, "top"), Plane(nb, "top"));
        await Mate(asm, "coincident", Plane(na, "right"), Plane(nb, "right"));
        AssertPoint([0, 0, 0], (await ComponentAsync(asm, nb)).OriginMm);
        AssertFailed(await Assert.ThrowsAsync<SwException>(() => Mate(asm, "distance", Plane(na, "right"), Plane(nb, "right"), distanceMm: 10)));
        var after = await Asm.MateListAsync(asm, 100, 0);
        Assert.Equal(3, after.Total);
        Assert.Equal(0, after.InError);
        AssertPoint([0, 0, 0], (await ComponentAsync(asm, nb)).OriginMm);
    }

    [Fact]
    public async Task An_over_defined_mate_names_the_existing_mates_that_conflict_and_where_the_component_stands()
    {
        // S196: M's thickness 20 -> 36 in its own document makes the two mates that hold its faces disagree by 16; the
        // assembly has not solved them yet, so none reads in error. X follows M's face by a distance mate. A mate of X to G
        // then fails over-defined: the hint blamed X and G ("both sides are fixed"), and the rollback said X was moved
        // back to a place its own distance mate refuses, so the next rebuild moved it.
        var f = await CubeAsync("ovF");
        var m = await BoxAsync("ovM");
        string asm = await NewAssemblyAsync("asm_ov");
        string nf = (await InsertAsync(asm, f.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string nr = (await InsertAsync(asm, f.Path, [0, 0, 20], fixedState: true)).Component.Name;
        string nm = (await InsertAsync(asm, m.Path, [0, 60, 0], fixedState: false)).Component.Name;
        string ng = (await InsertAsync(asm, f.Path, [200, 0, 0], fixedState: true)).Component.Name;
        string nx = (await InsertAsync(asm, f.Path, [0, 60, 45], fixedState: false)).Component.Name;
        string m1 = (await Mate(asm, "coincident", Plane(nm, "front"), Plane(nf, "front"))).Mate.Name;
        string m2 = (await Mate(asm, "coincident", Face(nm, 20, 5, 20), Plane(nr, "front"))).Mate.Name;
        string held = (await Mate(asm, "distance", Plane(nx, "front"), Face(nm, 20, 5, 20), distanceMm: 25)).Mate.Name;
        await TestHooks.SetDimensionRawAsync(S, m.Doc, "D1@Boss-Extrude1", 36);
        Assert.Equal(0, (await Asm.MateListAsync(asm)).InError);
        AssertPoint([0, 60, 45], (await ComponentAsync(asm, nx)).OriginMm);

        async Task<SwException> Refused(EntityRef to, double? distanceMm = null)
        {
            var e = await Assert.ThrowsAsync<SwException>(() => Mate(asm, distanceMm is null ? "coincident" : "distance", Plane(nx, "front"), to, distanceMm));
            Assert.Contains("over-defined", e.Message);
            Assert.Equal(3, (await Asm.MateListAsync(asm)).Total);
            return e;
        }
        var ex = await Refused(Plane(ng, "front"));
        var told = (await ComponentAsync(asm, nx)).OriginMm!;
        await new FeatureManagementService(S).RebuildAsync(asm, force: true);
        var stands = (await ComponentAsync(asm, nx)).OriginMm!;
        string seen = $"X [{string.Join(", ", told)}] after the call, [{string.Join(", ", stands)}] after a rebuild; {ex.ToAgentText()}";
        // The hint: the two mates by name, as an existing conflict, apart from X's own mate, which holds again; not the new mate's sides.
        Assert.True(ex.Hint!.Contains($"'{m1}'") && ex.Hint.Contains($"'{m2}'") && ex.Hint.Contains("conflict among existing mates") &&
                    ex.Hint.Contains($"('{m1}', '{m2}' stay in error without the new mate)") && ex.Hint.Contains($"'{held}'") && !ex.Hint.Contains("both sides are fixed"), seen);
        // The rollback: X stands where its distance mate has it (61 = 36 + 25), and the result says so.
        AssertPoint([0, 60, 61], stands);
        Assert.True(told.Zip(stands).All(p => Math.Abs(p.First - p.Second) < P), seen);
        Assert.True(ex.Message.Contains($"'{nx}'") && ex.Message.Contains("[0, 60, 61]") && ex.Message.Contains("[0, 60, 45]") &&
                    !ex.Message.Contains($"Moved {nx} back"), seen);

        // Another: the two were in error before this call, and are told apart from what it put in error.
        var again = await Refused(Face(nm, 20, 5, 36), 30);
        Assert.True(again.Hint!.Contains($"'{m1}', '{m2}' were in error before this call") && !again.Hint.Contains($"'{m1}' (") &&
                    !again.Hint.Contains("both sides are fixed"), again.ToAgentText());
        AssertPoint([0, 60, 61], (await ComponentAsync(asm, nx)).OriginMm);
        Assert.DoesNotContain("Not back", again.Message);

        // The mate to G once more: SOLIDWORKS now takes it, and puts X's distance mate in error; the result says so.
        var taken = await Mate(asm, "coincident", Plane(nx, "front"), Plane(ng, "front"));
        Assert.Equal(held, Assert.Single((await Asm.MateListAsync(asm)).Mates, x => x.Error is not null && x.Name != m1 && x.Name != m2).Name);
        Assert.True(taken.Warnings?.Any(w => w.Contains("went into error") && w.Contains($"'{held}'") && !w.Contains($"'{m1}'")) == true,
            string.Join(" | ", taken.Warnings ?? ["no warning"]));
    }

    [Fact]
    public async Task An_over_defined_mate_of_its_own_making_does_not_blame_the_existing_mates_and_puts_every_component_back()
    {
        // S196: B held on the fixed A by three planes, C on B by three: nothing wrong among them. A mate of C that asks for
        // another place fails, B and C stand where they were (a rebuild included), and no existing conflict is claimed.
        var f = await CubeAsync("onF");
        string asm = await NewAssemblyAsync("asm_own");
        string na = (await InsertAsync(asm, f.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string nb = (await InsertAsync(asm, f.Path, [50, 0, 0], fixedState: false)).Component.Name;
        string nc = (await InsertAsync(asm, f.Path, [0, 50, 0], fixedState: false)).Component.Name;
        string ng = (await InsertAsync(asm, f.Path, [200, 0, 0], fixedState: true)).Component.Name;
        foreach (var p in new[] { "front", "top", "right" })
        {
            await Mate(asm, "coincident", Plane(nb, p), Plane(na, p));
            await Mate(asm, "coincident", Plane(nc, p), Plane(nb, p));
        }
        var ex = await Assert.ThrowsAsync<SwException>(() => Mate(asm, "distance", Plane(nc, "front"), Plane(ng, "front"), distanceMm: 30));
        Assert.Contains("over-defined", ex.Message);
        Assert.False(ex.Hint!.Contains("conflict among existing mates") || ex.Hint.Contains("both sides are fixed"), ex.ToAgentText());
        Assert.True(ex.Hint.Contains(nc) && ex.Hint.Contains("again without the new mate"), ex.ToAgentText());
        Assert.DoesNotContain("stands at", ex.Message);
        await new FeatureManagementService(S).RebuildAsync(asm, force: true);
        Assert.Equal(0, (await Asm.MateListAsync(asm)).InError);
        foreach (string n in new[] { nb, nc }) AssertPoint([0, 0, 0], (await ComponentAsync(asm, n)).OriginMm);
    }

    [Fact]
    public async Task A_rebuild_names_the_components_a_part_edit_moves_and_one_its_mates_take_back()
    {
        // S183 (b), (c): M grows 20 -> 26 in its own document, and the mate on its face moves X 6 mm at the next rebuild;
        // doc_rebuild read clean, and only asm_component_list showed it.
        var f = await CubeAsync("rbF");
        var m = await BoxAsync("rbM");
        string asm = await NewAssemblyAsync("asm_rb");
        string nm = (await InsertAsync(asm, m.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string nx = (await InsertAsync(asm, f.Path, [0, 60, 45], fixedState: false)).Component.Name;
        string nfree = (await InsertAsync(asm, f.Path, [200, 0, 0], fixedState: false)).Component.Name;
        var mate = await Mate(asm, "distance", Plane(nx, "front"), Face(nm, 20, 5, 20), distanceMm: 25);
        Assert.Null(mate.Warnings);
        await TestHooks.SetDimensionRawAsync(S, m.Doc, "D1@Boss-Extrude1", 26);
        AssertPoint([0, 60, 45], (await ComponentAsync(asm, nx)).OriginMm);
        async Task<string> Rebuild(bool force = false) =>
            string.Join(" | ", (await new FeatureManagementService(S).RebuildAsync(asm, force)).Warnings ?? ["no warning"]);

        string said = await Rebuild();
        AssertPoint([0, 60, 51], (await ComponentAsync(asm, nx)).OriginMm);
        Assert.True(said.Contains($"'{nx}'") && said.Contains("[0, 60, 51]") && said.Contains("[0, 60, 45]"), said);
        Assert.False(said.Contains(nm) || said.Contains(nfree), said);
        Assert.DoesNotContain(nx, await Rebuild(force: true));

        // (c): a place the mates do not allow reads back as set; the rebuild that takes the component back says so.
        await Move(new() { Doc = asm, Component = nx, TranslateMm = [0, 60, 80], Absolute = true });
        said = await Rebuild(force: true);
        AssertPoint([0, 60, 51], (await ComponentAsync(asm, nx)).OriginMm);
        Assert.True(said.Contains($"'{nx}'") && said.Contains("(was [0, 60, 80])"), said);
    }

    [Fact]
    public async Task A_mate_names_a_component_it_moved_that_the_call_did_not_and_how_far_it_turned_its_own()
    {
        // S183: C hangs on B by a distance mate; a mate of B moves C too. (d): what the call names is told with its turn.
        var f = await CubeAsync("mvF");
        string asm = await NewAssemblyAsync("asm_mv");
        string na = (await InsertAsync(asm, f.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string nb = (await InsertAsync(asm, f.Path, [50, 0, 60], fixedState: false)).Component.Name;
        string nc = (await InsertAsync(asm, f.Path, [100, 0, 90], fixedState: false)).Component.Name;
        await Mate(asm, "distance", Plane(nc, "front"), Plane(nb, "front"), distanceMm: 30);
        var r = await Mate(asm, "coincident", Plane(nb, "front"), Plane(na, "front"));
        AssertPoint([100, 0, 30], (await ComponentAsync(asm, nc)).OriginMm);
        string said = string.Join(" | ", r.Warnings ?? ["no warning"]);
        Assert.True(said.Contains($"'{nc}'") && said.Contains("[100, 0, 30]") && said.Contains("[100, 0, 90]") && !said.Contains($"'{nb}'"),
            $"moved [{string.Join(", ", r.Moved ?? [])}]; {said}");

        string nd = (await InsertAsync(asm, f.Path, [0, 100, 0], fixedState: false)).Component.Name;
        var turned = await Mate(asm, "coincident", Plane(nd, "top"), Plane(na, "right"), alignment: "anti_aligned");
        string json = System.Text.Json.JsonSerializer.Serialize(turned);
        Assert.True(json.Contains("\"TurnedDeg\":90"), json);
    }

    [Fact]
    public async Task A_failed_mate_puts_back_a_component_inside_a_flexible_subassembly()
    {
        // S196: B, a child of a flexible subassembly, is held at y 0; a mate of its edge along x with G's along y cannot
        // hold, and the solve leaves B elsewhere. The rollback looked at the top-level components only.
        var a = await CubeAsync("neA");
        var b = await CubeAsync("neB");
        string sub = await NewAssemblyAsync("ne_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0]);
        await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: false);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"ne_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("ne_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string ng = (await InsertAsync(top, a.Path, [90, 30, 150], fixedState: true)).Component.Name;
        string nb = $"{ns}/{b.Name}-1";
        await Set(new() { Doc = top, Component = ns, Flexible = true });
        await Mate(top, "coincident", Plane(nb, "top"), new EntityRef { Name = "top" });
        async Task<double[]> At() => (await Asm.ComponentListAsync(top, allLevels: true)).Components.Single(c => c.Name == nb).OriginMm!;
        AssertPoint([40, 0, 100], await At());

        var ex = await Assert.ThrowsAsync<SwException>(() => Mate(top, "coincident",
            new EntityRef { Component = nb, Type = "edge", At = [0, 10, 10] }, new EntityRef { Component = ng, Type = "edge", At = [10, 0, 10] }));
        Assert.Contains("over-defined", ex.Message);
        var now = await At();
        Assert.True(new[] { 40.0, 0, 100 }.Zip(now).All(p => Math.Abs(p.First - p.Second) < P), $"B at [{string.Join(", ", now)}]; {ex.ToAgentText()}");
        Assert.True(ex.Message.Contains($"Moved {nb} back.") && !ex.Message.Contains("Not back"), ex.ToAgentText());
        await new FeatureManagementService(S).RebuildAsync(top, force: true);
        AssertPoint([40, 0, 100], await At());
    }

    // ------------------------------------------------------------------ asm_component_set

    [Fact]
    public async Task Component_set_floats_hides_suppresses_and_returns_the_previous_state()
    {
        var a = await CubeAsync("setA");
        var b = await CubeAsync("setB");
        string asm = await NewAssemblyAsync("asm_set");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [10, 0, 0])).Component.Name; // overlapping A by 4 000 mm³

        var fl = await Set(new() { Doc = asm, Component = na, Fixed = false });
        Assert.True(fl.Previous.Fixed);
        Assert.False(fl.Component.Fixed);
        Assert.Contains("floating", fl.Changed);
        Assert.False((await ComponentAsync(asm, na)).Fixed);
        Assert.Equal(["nothing: it was already as requested"], (await Set(new() { Doc = asm, Component = na, Fixed = false })).Changed);
        var fx = await Set(new() { Doc = asm, Component = nb, Fixed = true });
        Assert.False(fx.Previous.Fixed);
        Assert.True(fx.Component.Fixed);

        var hide = await Set(new() { Doc = asm, Component = nb, Visible = false });
        Assert.True(hide.Previous.Visible);
        Assert.False(hide.Component.Visible);
        Assert.False((await ComponentAsync(asm, nb)).Visible);
        Assert.True((await Set(new() { Doc = asm, Component = nb, Visible = true })).Component.Visible);

        // Suppressed, B has no geometry: the overlap disappears, and comes back with B.
        Assert.Equal(4000, (await Asm.InterferenceAsync(asm)).TotalVolumeMm3, V);
        var sup = await Set(new() { Doc = asm, Component = nb, Suppressed = true });
        Assert.Equal("resolved", sup.Previous.Suppression);
        Assert.Equal("suppressed", sup.Component.Suppression);
        Assert.Equal(0, (await Asm.InterferenceAsync(asm)).Count);
        var unsup = await Set(new() { Doc = asm, Component = nb, Suppressed = false });
        Assert.Equal("suppressed", unsup.Previous.Suppression);
        Assert.Equal("resolved", unsup.Component.Suppression);
        AssertPoint([10, 0, 0], unsup.Component.OriginMm);
        Assert.Equal(4000, (await Asm.InterferenceAsync(asm)).TotalVolumeMm3, V);

        var both = await Set(new() { Doc = asm, Component = na, Fixed = true, Visible = false });
        Assert.Equal(2, both.Changed.Count);
        Assert.True(both.Component.Fixed);
        Assert.False(both.Component.Visible);

        Assert.Equal(ErrorCodes.EntityNotFound,
            (await Assert.ThrowsAsync<SwException>(() => Set(new() { Doc = asm, Component = "nope-1", Fixed = true }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => Set(new() { Doc = asm, Component = na }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => Set(new() { Doc = asm, Component = na, Configuration = "NoSuchConfig" }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument,
            (await Assert.ThrowsAsync<SwException>(() => Set(new() { Doc = asm, Component = na, Suppressed = true, Resolved = true }))).Code);
    }

    [Fact]
    public async Task A_subassembly_is_solved_flexible_and_rigid_again_as_SOLIDWORKS_reads_it()
    {
        // S62 (b): asm_component_set had no "solve as flexible" for a subassembly. Oracles: SOLIDWORKS' own
        // IComponent2.Solving, and a mate on a floating child that only a flexible subassembly lets move.
        var a = await CubeAsync("flexA");
        var b = await CubeAsync("flexB");
        var c = await CubeAsync("flexC");
        string sub = await NewAssemblyAsync("flex_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0]);
        await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: false);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"flex_sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("flex_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [40, 30, 100], fixedState: true)).Component.Name;
        string nb = $"{ns}/{b.Name}-1";
        Assert.False((await ComponentAsync(top, ns)).Flexible);
        Assert.Equal(0, (await TestHooks.ComponentSolvingAsync(S, top))[ns]);

        var fl = await Set(new() { Doc = top, Component = ns, Flexible = true });
        Assert.False(fl.Previous.Flexible);
        Assert.True(fl.Component.Flexible);
        Assert.Equal(["rigid → flexible"], fl.Changed);
        Assert.Equal(1, (await TestHooks.ComponentSolvingAsync(S, top))[ns]);
        Assert.True((await ComponentAsync(top, ns)).Flexible);
        Assert.Equal(["nothing: it was already as requested"], (await Set(new() { Doc = top, Component = ns, Flexible = true })).Changed);

        var rg = await Set(new() { Doc = top, Component = ns, Flexible = false });
        Assert.True(rg.Previous.Flexible);
        Assert.False(rg.Component.Flexible);
        Assert.Equal(["flexible → rigid"], rg.Changed);
        Assert.Equal(0, (await TestHooks.ComponentSolvingAsync(S, top))[ns]);

        // A part has no rigid or flexible: refused, nothing changed.
        var part = await Assert.ThrowsAsync<SwException>(() => Set(new() { Doc = top, Component = nc, Flexible = true }));
        Assert.Equal(ErrorCodes.InvalidArgument, part.Code);
        Assert.Contains("subassembly", part.Message);
        Assert.Null((await ComponentAsync(top, nc)).Flexible);

        // Flexible, B (floating inside the subassembly) follows a mate to C's top plane (y 30) while the subassembly stays.
        await Set(new() { Doc = top, Component = ns, Flexible = true });
        var m = await Mate(top, "coincident", Plane(nc, "top"), Plane(nb, "top"));
        Assert.Contains("planes coincide (0 mm apart)", m.Verified);
        var all = (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components;
        AssertPoint([40, 30, 100], all.Single(x => x.Name == nb).OriginMm);
        AssertPoint([0, 0, 100], all.Single(x => x.Name == ns).OriginMm);
    }

    [Fact]
    public async Task Interference_with_a_flexible_subassembly_does_not_rebuild_what_no_rebuild_clears()
    {
        // S180: the own document of a flexible subassembly with a mate reads NeedsRebuild2 after every rebuild of its parent,
        // which itself reads rebuilt; asm_interference took it for a rebuild to do, forced, at every call.
        var a = await CubeAsync("flrA");
        var b = await CubeAsync("flrB");
        string sub = await NewAssemblyAsync("flr_sub");
        string na = (await InsertAsync(sub, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: false)).Component.Name;
        await Mate(sub, "coincident", Plane(nb, "front"), Plane(na, "front"));
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"flr_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("flr_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        await Set(new() { Doc = top, Component = ns, Flexible = true });
        await new FeatureManagementService(S).RebuildAsync(top, force: true);

        var flags = await TestHooks.NeedsRebuildAsync(S, top);
        Assert.True(flags[$"flr_top_{_tag}"] == 0 && flags.Any(x => x.Key.StartsWith("flr_sub", StringComparison.OrdinalIgnoreCase) && x.Value != 0),
            string.Join(", ", flags));
        var check = await Asm.InterferenceAsync(top);
        Assert.True(check.Rebuilt is null, string.Join(" | ", (check.Checks ?? []).Concat(check.Warnings ?? [])));
    }

    [Fact]
    public async Task A_flexible_subassembly_s_box_covers_its_children_as_they_are_placed()
    {
        // S52 (c): a subassembly gives no bodies, so its row kept IComponent2.GetBox, the box of its own file's
        // placement, marked approximate: after a top-level mate moved its floating child out, the box no longer held it.
        // Oracle: the cubes' own extents, A at (0, 0, 100) and B mated to C's top plane (y 60) at x 40, z 100.
        var a = await CubeAsync("fbxA");
        var b = await CubeAsync("fbxB");
        var c = await CubeAsync("fbxC");
        string sub = await NewAssemblyAsync("fbx_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0]);
        await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: false);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"fbx_sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("fbx_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [80, 60, 100], fixedState: true)).Component.Name;
        string nb = $"{ns}/{b.Name}-1";
        var rigid = await ComponentAsync(top, ns);
        AssertBox(rigid.Box, [-10, -10, 90], [50, 10, 110], 1e-3);

        await Set(new() { Doc = top, Component = ns, Flexible = true });
        await Mate(top, "coincident", Plane(nc, "top"), Plane(nb, "top"));
        AssertPoint([40, 60, 100], (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.Single(x => x.Name == nb).OriginMm);
        var row = await ComponentAsync(top, ns);
        AssertBox(row.Box, [-10, -10, 90], [50, 70, 110], 1e-3);
        Assert.Null(row.Box!.Approximate);
        var set = await Set(new() { Doc = top, Component = ns, Visible = true });
        AssertBox(set.Component.Box, [-10, -10, 90], [50, 70, 110], 1e-3);
        Assert.Null(rigid.Box!.Approximate); // rigid, from its children's bodies too
    }

    [Fact]
    public async Task Moving_a_child_of_a_flexible_subassembly_names_a_mate_and_a_mate_moves_it()
    {
        // S213: the refusal said the subassembly moves as one and to move it instead, which a flexible one does not.
        var a = await CubeAsync("fxA");
        var b = await CubeAsync("fxB");
        var c = await CubeAsync("fxC");
        string sub = await NewAssemblyAsync("fx_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0]);
        await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: false);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"fx_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("fx_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [40, 30, 100], fixedState: true)).Component.Name;
        string nb = $"{ns}/{b.Name}-1";
        Task<AsmMoveResult> Move() => Asm.MoveAsync(new() { Doc = top, Component = nb, TranslateMm = [0, 10, 0] });

        // Rigid: the subassembly is what moves.
        var rigid = await Assert.ThrowsAsync<SwException>(Move);
        Assert.Contains($"Move '{ns}' instead.", rigid.ToAgentText());

        await Set(new() { Doc = top, Component = ns, Flexible = true });
        var ex = await Assert.ThrowsAsync<SwException>(Move);
        string said = ex.ToAgentText();
        Assert.True(said.Contains("flexible") && said.Contains("asm_mate_add") && said.Contains($"component:'{nb}'")
            && !said.Contains($"Move '{ns}'") && !said.Contains("moves as one"), said);

        // The way named works: a mate in this assembly moves the child (y 0 to C's top plane, y 30).
        await Mate(top, "coincident", Plane(nc, "top"), Plane(nb, "top"));
        var row = (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.Single(x => x.Name == nb);
        AssertPoint([40, 30, 100], row.OriginMm);
    }

    [Fact]
    public async Task A_child_of_a_flexible_subassembly_reads_as_able_to_move()
    {
        // S77: a child floating in its subassembly's own file read fixed and fully constrained in every row, rigid or
        // flexible, as IComponent2 reads it in the top assembly. Oracle: SOLIDWORKS' own mark on the child in the top
        // assembly's FeatureManager tree ("(f)", "(-)", none when fully defined), as the probe of 2026-11-16 read it.
        var a = await CubeAsync("flcA");
        var b = await CubeAsync("flcB");
        var c = await CubeAsync("flcC");
        string sub = await NewAssemblyAsync("flc_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0]);
        await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: false);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"flc_sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("flc_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [40, 30, 100], fixedState: true)).Component.Name;
        string nb = $"{ns}/{b.Name}-1", na = $"{ns}/{a.Name}-1";
        async Task<AsmComponentInfo> Row(string name) =>
            (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.Single(x => x.Name == name);
        static string Read(AsmComponentInfo r) => $"fixed: {r.Fixed}, constrained: {r.Constrained}";

        // Rigid, B moves only with its subassembly: fixed in the top, as before.
        Assert.True((await Row(nb)).Fixed);

        // Flexible: B floats (one plane mate leaves it under-defined), A stays fixed as its own file has it.
        await Set(new() { Doc = top, Component = ns, Flexible = true });
        var m = await Mate(top, "coincident", Plane(nc, "top"), Plane(nb, "top"));
        var mated = m.Components.Single(x => x.Name == nb);
        Assert.False(mated.Fixed, $"the mate's row for '{nb}' reads {Read(mated)}");
        Assert.Equal("under", mated.Constrained);
        var listed = await Row(nb);
        Assert.False(listed.Fixed, $"asm_component_list's row for '{nb}' reads {Read(listed)}");
        Assert.Equal("under", listed.Constrained);
        var fixedChild = await Row(na);
        Assert.True(fixedChild.Fixed);
        Assert.Equal("fully", fixedChild.Constrained);

        // Two mates more hold B completely: fully defined, still not fixed.
        await Mate(top, "coincident", Plane(nc, "front"), Plane(nb, "front"));
        var held = (await Mate(top, "coincident", Plane(nc, "right"), Plane(nb, "right"))).Components.Single(x => x.Name == nb);
        Assert.False(held.Fixed);
        Assert.Equal("fully", held.Constrained);
        AssertPoint([40, 30, 100], held.OriginMm);
    }

    [Fact]
    public async Task A_mate_names_every_component_it_moved_by_its_full_name()
    {
        // S78 (a): 'moved' compared the top-level components only, so a child of a flexible subassembly that a mate moved
        // was left out, and the top-level component of the same short name that moved with it read as if it were the
        // child. Oracle: the rows of asm_component_list (allLevels) before and after the mate.
        var a = await CubeAsync("mvA");
        var b = await CubeAsync("mvB");
        var c = await CubeAsync("mvC");
        string sub = await NewAssemblyAsync("mv_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0]);
        await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: false);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"mv_sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("mv_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [40, 30, 100], fixedState: true)).Component.Name;
        string nt = (await InsertAsync(top, b.Path, [100, -50, 0], fixedState: false)).Component.Name;
        string nb = $"{ns}/{b.Name}-1", na = $"{ns}/{a.Name}-1";
        Assert.Equal($"{b.Name}-1", nt);

        // The top-level twin held on the nested B by three plane mates (the subassembly rigid, so the twin moves).
        foreach (var p in new[] { "top", "front", "right" }) await Mate(top, "coincident", Plane(nt, p), Plane(nb, p));
        async Task<Dictionary<string, double[]>> Origins() =>
            (await Asm.ComponentListAsync(top, allLevels: true, 100, 0)).Components.ToDictionary(x => x.Name, x => x.OriginMm!);
        AssertPoint([40, 0, 100], (await Origins())[nt]);

        // Flexible, B follows C's top plane (y 30) and the twin with it; the subassembly, A and C stay.
        await Set(new() { Doc = top, Component = ns, Flexible = true });
        var before = await Origins();
        var m = await Mate(top, "coincident", Plane(nc, "top"), Plane(nb, "top"));
        var after = await Origins();
        var reallyMoved = after.Where(kv => before[kv.Key].Zip(kv.Value).Any(x => Math.Abs(x.First - x.Second) > 1e-6)).Select(kv => kv.Key).ToList();
        Assert.Equal([nb, nt], reallyMoved.Order().ToList());
        AssertPoint([40, 30, 100], after[nt]);
        string got = $"moved: [{string.Join(", ", m.Moved ?? [])}]";
        Assert.True(m.Moved is not null && m.Moved.Order().SequenceEqual(new[] { nb, nt }.Order()), $"{got}, expected [{nb}, {nt}]");
        Assert.DoesNotContain(na, m.Moved!);
    }

    [Fact]
    public async Task An_origin_is_taken_by_its_type_alone()
    {
        // S78 (b): {component, type:"origin"} with no name was refused "'a' needs 'id', 'where', 'at' or 'name'", though a
        // component (and the assembly) has one origin.
        var a = await CubeAsync("otA");
        var b = await CubeAsync("otB");
        string asm = await NewAssemblyAsync("asm_otype");
        await InsertAsync(asm, a.Path, [0, 0, 0], fixedState: true);
        string nb = (await InsertAsync(asm, b.Path, [37, 23, -15], fixedState: false)).Component.Name;

        var m = await Mate(asm, "coincident", new EntityRef { Component = nb, Type = "origin" }, new EntityRef { Type = "origin" });
        Assert.Equal("coincident", m.Mate.Type);
        Assert.All(m.Resolved!, x => Assert.Equal("origin", x.Type));
        AssertPoint([0, 0, 0], (await ComponentAsync(asm, nb)).OriginMm);
    }

    [Fact]
    public async Task A_mate_s_row_reads_an_origin_as_one()
    {
        // S78 (c): an origin in a mate's row read {kind: "point", pointMm} (now pickMm) only, as a sketch point would.
        var a = await CubeAsync("orA");
        var b = await CubeAsync("orB");
        string asm = await NewAssemblyAsync("asm_orow");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0], fixedState: true)).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [37, 23, -15], fixedState: false)).Component.Name;

        var m = await Mate(asm, "coincident", new EntityRef { Component = nb, Name = "origin" }, new EntityRef { Component = na, Type = "vertex", At = [10, 10, 10] });
        static string Show(AsmMateEntity e) => $"{{component: {e.Component}, kind: {e.Kind}, name: {e.Name}, id: {e.Id}}}";
        foreach (var row in new[] { m.Mate, Assert.Single((await Asm.MateListAsync(asm, 100, 0)).Mates) })
        {
            var o = row.Entities.Single(e => e.Component == nb);
            Assert.True(o.Kind == "origin" && o.Name is not null, $"the origin reads {Show(o)}");
            AssertPoint([10, 10, 10], o.PickMm);
            Assert.Equal("point", row.Entities.Single(e => e.Component == na).Kind);
        }
    }

    [Fact]
    public async Task Setting_a_subassembly_rigid_names_the_mates_it_puts_in_error()
    {
        // S76: flexible, a mate holds the subassembly's floating child B at C's top plane (y 30), where the
        // subassembly's own file does not put it (y 0). Rigid again, B goes back and the mate cannot hold: the change
        // was reported with no warning, and the mate's error read as a sketch error (swSketchErrorExtRefFail).
        var a = await CubeAsync("rigA");
        var b = await CubeAsync("rigB");
        var c = await CubeAsync("rigC");
        string sub = await NewAssemblyAsync("rig_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0]);
        await InsertAsync(sub, b.Path, [40, 0, 0], fixedState: false);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"rig_sub_{_tag}.sldasm"), overwrite: false);

        string top = await NewAssemblyAsync("rig_top");
        string ns = (await InsertAsync(top, saved.SavedTo!, [0, 0, 100], fixedState: true)).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [40, 30, 100], fixedState: true)).Component.Name;
        string nb = $"{ns}/{b.Name}-1";
        Assert.Null((await Set(new() { Doc = top, Component = ns, Flexible = true })).Warnings);
        var m = await Mate(top, "coincident", Plane(nc, "top"), Plane(nb, "top"));
        Assert.Equal(0, (await Asm.MateListAsync(top, 100, 0)).InError);

        var rg = await Set(new() { Doc = top, Component = ns, Flexible = false });
        Assert.Equal(["flexible → rigid"], rg.Changed);
        var bad = Assert.Single((await Asm.MateListAsync(top, 100, 0)).Mates, x => x.Error is not null);
        Assert.Equal(m.Mate.Name, bad.Name);
        string warned = string.Join(" | ", rg.Warnings ?? []);
        Assert.True(rg.Warnings?.Any(w => w.Contains($"'{bad.Name}'") && w.Contains("error")) == true,
            $"no warning names the mate put in error ('{bad.Name}', error {bad.Error} {bad.ErrorName}); warnings: [{warned}]");
        Assert.Equal(51, bad.Error);
        Assert.Equal("mate not satisfied", bad.ErrorName); // not the interop's sketch name for 51
        Assert.Contains("1 mate(s) in error", warned);

        // Flexible again, the mate holds again: nothing newly in error, no warning.
        var back = await Set(new() { Doc = top, Component = ns, Flexible = true });
        Assert.Null(back.Warnings);
        Assert.Equal(0, (await Asm.MateListAsync(top, 100, 0)).InError);
    }

    [Fact]
    public async Task Configurations_are_chosen_at_insert_and_switched_by_component_set()
    {
        // A 20 mm cube whose configuration "Tall" is 40 mm deep (z -20..20): the component box tells which one is used.
        string doc = await NewPartAsync("cfg");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 20, HeightMm = 20 }]);
        var ex = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = 20 });
        string depth = ex.Dimensions!.First(d => d.Unit == "mm").Name;
        var props = new PropertiesService(S);
        string original = (await props.ConfigListAsync(doc)).Active;
        await props.ConfigAddAsync(doc, "Tall", activate: true);
        await new FeatureManagementService(S).DimensionSetAsync(doc, [new DimensionValue { Name = depth, Value = 40 }], "this");
        await props.ConfigActivateAsync(doc, original);
        var part = await SaveAsync(doc, "cfg");

        string asm = await NewAssemblyAsync("asm_cfg");
        var std = await InsertAsync(asm, part.Path, [0, 0, 0]);
        Assert.Equal(original, std.Component.Configuration);
        AssertBox(std.Component.Box, [-10, -10, -10], [10, 10, 10]);
        var tall = await InsertAsync(asm, part.Path, [100, 0, 0], configuration: "tall"); // matched case-insensitively
        Assert.Equal("Tall", tall.Component.Configuration);
        AssertBox(tall.Component.Box, [90, -10, -20], [110, 10, 20]);
        AssertPoint([100, 0, 0], tall.Component.OriginMm);

        var sw = await Set(new() { Doc = asm, Component = std.Component.Name, Configuration = "Tall" });
        Assert.Equal(original, sw.Previous.Configuration);
        Assert.Equal("Tall", sw.Component.Configuration);
        AssertBox(sw.Component.Box, [-10, -10, -20], [10, 10, 20]);

        var bad = await Assert.ThrowsAsync<SwException>(() => InsertAsync(asm, part.Path, [0, 0, 50], configuration: "Nope"));
        Assert.Equal(ErrorCodes.InvalidArgument, bad.Code);
        Assert.Contains("Tall", bad.Hint);
        Assert.Equal(2, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);
    }

    [Fact]
    public async Task Component_set_names_the_assembly_configurations_it_left_as_they_were()
    {
        // S253: a component's configuration set with the assembly's 'Second' configuration not active.
        string doc = await NewPartAsync("cfgs");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 20, HeightMm = 20 }]);
        var ex = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = 20 });
        string depth = ex.Dimensions!.First(d => d.Unit == "mm").Name;
        var props = new PropertiesService(S);
        string original = (await props.ConfigListAsync(doc)).Active;
        await props.ConfigAddAsync(doc, "Tall", activate: true);
        await new FeatureManagementService(S).DimensionSetAsync(doc, [new DimensionValue { Name = depth, Value = 40 }], "this");
        await props.ConfigActivateAsync(doc, original);
        var part = await SaveAsync(doc, "cfgs");

        string asm = await NewAssemblyAsync("asm_cfgs");
        string na = (await InsertAsync(asm, part.Path, [0, 0, 0])).Component.Name;
        string first = (await props.ConfigListAsync(asm)).Active;
        await props.ConfigAddAsync(asm, "Second", activate: false);

        // configs 'this' (the default): the active configuration only, and the result says 'Second' kept the old one.
        var one = await Set(new() { Doc = asm, Component = na, Configuration = "Tall" });
        Assert.Equal("Tall", one.Component.Configuration);
        string warned = string.Join(" | ", one.Warnings ?? []);
        Assert.True(one.Warnings?.Any(w => w.Contains("'Second'") && w.Contains($"'{original}'")) == true,
            $"no warning names 'Second' left on '{original}'; warnings: [{warned}]");
        Assert.Equal("this", one.Configs);
        Assert.Equal([first], one.Configurations!);
        await props.ConfigActivateAsync(asm, "Second");
        Assert.Equal(original, (await ComponentAsync(asm, na)).Configuration);
        await props.ConfigActivateAsync(asm, first);

        // configs 'all': each configuration, 'Second' read back with it shown; the active one stays active.
        var both = await Set(new() { Doc = asm, Component = na, Configuration = "Tall", Configs = "all" });
        Assert.Null(both.Warnings);
        Assert.Equal("all", both.Configs);
        Assert.Equal([first, "Second"], both.Configurations!);
        Assert.Contains(both.Changed, x => x.Contains("'Second'"));
        Assert.Equal(first, (await props.ConfigListAsync(asm)).Active);
        await props.ConfigActivateAsync(asm, "Second");
        var inSecond = await ComponentAsync(asm, na);
        Assert.Equal("Tall", inSecond.Configuration);
        AssertBox(inSecond.Box, [-10, -10, -20], [10, 10, 20]);

        // suppressed with 'all' from 'Second': suppressed in both; 'this' then unsuppresses 'Second' only and names the first.
        var off = await Set(new() { Doc = asm, Component = na, Suppressed = true, Configs = "all" });
        Assert.Equal(["Second", first], off.Configurations!);
        var on = await Set(new() { Doc = asm, Component = na, Suppressed = false });
        Assert.Contains(on.Warnings ?? [], w => w.Contains($"'{first}' keeps it suppressed"));
        await props.ConfigActivateAsync(asm, first);
        Assert.Equal("suppressed", (await ComponentAsync(asm, na)).Suppression);

        // configs 'all' is refused with the states it does not set, before anything changes.
        var bad = await Assert.ThrowsAsync<SwException>(() => Set(new() { Doc = asm, Component = na, Fixed = true, Configs = "all" }));
        Assert.Equal(ErrorCodes.InvalidArgument, bad.Code);
    }

    [Fact]
    public async Task A_mate_added_in_one_of_two_configurations_is_suppressed_in_the_other_and_named()
    {
        // S229: a mate added in one of two assembly configurations came in active in both, the result naming none.
        var a = await CubeAsync("cfgMateA");
        var b = await CubeAsync("cfgMateB");
        string asm = await NewAssemblyAsync("asm_cfg_mates");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [37, 23, -15])).Component.Name;
        var props = new PropertiesService(S);
        string first = (await props.ConfigListAsync(asm)).Active;
        await props.ConfigAddAsync(asm, "Second", activate: false);

        // configs 'this': active in the first only, suppressed in 'Second', and the result says so.
        var one = await Asm.MateAddAsync(new AsmMateRequest
        {
            Doc = asm, Type = "coincident", A = Plane(na, "front"), B = Plane(nb, "front"), Configs = "this",
        });
        Assert.Null(one.Mate.Suppressed);
        Assert.Equal("this", one.Configs);
        Assert.Equal([first], one.Configurations!);
        Assert.Contains($"active in '{first}' only, suppressed in 'Second'", one.Verified);
        await props.ConfigActivateAsync(asm, "Second");
        var inSecond = (await Asm.MateListAsync(asm, 100, 0)).Mates.Single(m => m.Name == one.Mate.Name);
        Assert.True(inSecond.Suppressed == true, $"'{one.Mate.Name}' is active in 'Second': {ResultJson.Serialize(inSecond)}");

        // The default 'all', from 'Second': active where SOLIDWORKS put it, and named. A configuration that suppresses new
        // mates (the default template's 'Default' does, IConfiguration.SuppressNewFeatures) is named in a warning instead.
        var two = await Mate(asm, "coincident", Plane(na, "top"), Plane(nb, "top"));
        Assert.Equal("all", two.Configs);
        Assert.Equal("Second", two.Configurations![0]);
        await props.ConfigActivateAsync(asm, first);
        var twoInFirst = (await Asm.MateListAsync(asm, 100, 0)).Mates.Single(m => m.Name == two.Mate.Name);
        if (two.Configurations.Contains(first))
        {
            Assert.Equal(["Second", first], two.Configurations);
            Assert.Contains("active in all 2 configurations", two.Verified);
            Assert.Null(two.Warnings);
            Assert.Null(twoInFirst.Suppressed);
        }
        else
        {
            Assert.Contains(two.Warnings ?? [], w => w.StartsWith($"Suppressed in '{first}': set to suppress new features and mates."));
            Assert.True(twoInFirst.Suppressed == true, $"'{two.Mate.Name}' is active in '{first}', not named: {ResultJson.Serialize(twoInFirst)}");
            await new FeatureManagementService(S).SuppressAsync(asm, [two.Mate.Name], false, "all"); // the warning's way
        }
        var listed = await Asm.MateListAsync(asm, 100, 0);
        Assert.Equal(2, listed.Total);
        Assert.Equal(0, listed.InError);
        Assert.All(listed.Mates, m => Assert.Null(m.Suppressed));

        // An unknown configs is refused before anything changes.
        var bad = await Assert.ThrowsAsync<SwException>(() => Asm.MateAddAsync(new AsmMateRequest
        {
            Doc = asm, Type = "coincident", A = Plane(na, "right"), B = Plane(nb, "right"), Configs = "Second",
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, bad.Code);
        Assert.Equal(2, (await Asm.MateListAsync(asm, 100, 0)).Total);
    }

    [Fact]
    public async Task Suppress_with_configs_all_names_the_other_configurations_it_changed()
    {
        // S272: feature_suppress_set {configs:'all'} gave the active configuration's 'previous' only, no word of the others.
        var a = await CubeAsync("cfgSupA");
        var b = await CubeAsync("cfgSupB");
        string asm = await NewAssemblyAsync("asm_cfg_suppress");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [37, 23, -15])).Component.Name;
        var props = new PropertiesService(S);
        var fm = new FeatureManagementService(S);
        string first = (await props.ConfigListAsync(asm)).Active;
        await props.ConfigAddAsync(asm, "Second", activate: false);
        var mate = (await Asm.MateAddAsync(new AsmMateRequest
        {
            Doc = asm, Type = "coincident", A = Plane(na, "front"), B = Plane(nb, "front"), Configs = "this",
        })).Mate.Name; // active in the first configuration, suppressed in 'Second'

        // 'all' unsuppress from the first, where the mate is active: 'previous' is false, and 'Second' is named as changed.
        var on = await fm.SuppressAsync(asm, [mate], false, "all");
        Assert.False(on.Features[0].Suppressed);
        Assert.False(on.Features[0].Previous);
        Assert.Equal(["Second"], on.ChangedIn!);
        Assert.Contains(on.Warnings ?? [], w => w.Contains("'Second'") && w.Contains("previous"));

        // Already active in both: nothing changed anywhere, nothing named.
        var same = await fm.SuppressAsync(asm, [mate], false, "all");
        Assert.Null(same.ChangedIn);
        Assert.DoesNotContain(same.Warnings ?? [], w => w.Contains("'Second'"));

        // Suppressed in both: 'Second' named again. With 'this' no other configuration is named.
        var off = await fm.SuppressAsync(asm, [mate], true, "all");
        Assert.True(off.Features[0].Suppressed);
        Assert.Equal(["Second"], off.ChangedIn!);
        Assert.Null((await fm.SuppressAsync(asm, [mate], false, "this")).ChangedIn);
    }

    // ------------------------------------------------------------------ asm_component_move

    [Fact]
    public async Task Move_translates_and_rotates_a_floating_component_and_refuses_a_fixed_one()
    {
        var a = await CubeAsync("moveA");
        var b = await BoxAsync("moveB");
        string asm = await NewAssemblyAsync("asm_move");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [50, 0, 0])).Component.Name;

        var t = await Move(new() { Doc = asm, Component = nb, TranslateMm = [5, -3, 2] });
        AssertPoint([55, -3, 2], t.Component.OriginMm);
        AssertPoint([5, -3, 2], t.TranslationMm);
        AssertPoint([50, 0, 0], t.PreviousOriginMm);
        Assert.Equal(0, t.RotatedDeg, 1e-6);
        AssertBox(t.Component.Box, [55, -3, 2], [95, 7, 22]);

        // 90° about +z through its own origin: the origin stays, the box swings to -x.
        var r = await Move(new() { Doc = asm, Component = nb, Rotation = Rot([0, 0, 1], 90) });
        AssertPoint([55, -3, 2], r.Component.OriginMm);
        AssertRows(RotZ90, r.Component.Rotation);
        Assert.Equal(90, r.RotatedDeg, 1e-6);
        AssertBox(r.Component.Box, [45, -3, 2], [55, 37, 22]);

        // Another 90° about the assembly z axis (pointMm at the origin): the origin swings to (3, 55, 2); 180° in all.
        var p = await Move(new() { Doc = asm, Component = nb, Rotation = Rot([0, 0, 1], 90, [0, 0, 0]) });
        AssertPoint([3, 55, 2], p.Component.OriginMm);
        AssertRows([[-1, 0, 0], [0, -1, 0], [0, 0, 1]], p.Component.Rotation);

        // Absolute: the identity orientation at (0, 100, 0).
        var abs = await Move(new() { Doc = asm, Component = nb, TranslateMm = [0, 100, 0], Rotation = Rot([1, 0, 0], 0), Absolute = true });
        AssertPoint([0, 100, 0], abs.Component.OriginMm);
        AssertRows(Identity, abs.Component.Rotation);
        AssertBox(abs.Component.Box, [0, 100, 0], [40, 110, 20]);

        // With a mate the move still happens, and the result warns that the next rebuild pulls it back.
        await Mate(asm, "coincident", Plane(na, "front"), Plane(nb, "front"));
        var w = await Move(new() { Doc = asm, Component = nb, TranslateMm = [0, 0, 5] });
        AssertPoint([0, 100, 5], w.Component.OriginMm);
        Assert.Contains(w.Warnings!, x => x.Contains("mate", StringComparison.Ordinal));

        // Refusals: the fixed first component, nothing to do, pointMm with absolute.
        var fixedEx = await Assert.ThrowsAsync<SwException>(() => Move(new() { Doc = asm, Component = na, TranslateMm = [1, 0, 0] }));
        Assert.Equal(ErrorCodes.InvalidArgument, fixedEx.Code);
        Assert.Contains("fixed", fixedEx.Message);
        AssertPoint([0, 0, 0], (await ComponentAsync(asm, na)).OriginMm);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => Move(new() { Doc = asm, Component = nb }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Move(new() { Doc = asm, Component = nb, Rotation = Rot([0, 0, 1], 10, [0, 0, 0]), Absolute = true }))).Code);
    }

    // ------------------------------------------------------------------ asm_replace

    [Fact]
    public async Task Replace_swaps_the_file_keeps_the_plane_mates_and_refuses_bad_files()
    {
        var a = await CubeAsync("repA");
        var b = await CubeAsync("repB");
        var c = await CubeAsync("repC", 30);
        string asm = await NewAssemblyAsync("asm_replace");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [50, 0, 0])).Component.Name;
        await Mate(asm, "coincident", Plane(na, "front"), Plane(nb, "front"));
        await Mate(asm, "coincident", Plane(na, "top"), Plane(nb, "top"));

        var r = await Asm.ReplaceAsync(new AsmReplaceRequest { Doc = asm, Component = nb, Path = c.Path });
        var rep = Assert.Single(r.Replaced);
        Assert.Equal(nb, rep.From);
        Assert.Equal($"{c.Name}-1", rep.To);
        Assert.Equal(b.Path, r.OldPath, ignoreCase: true);
        Assert.Equal(c.Path, r.NewPath, ignoreCase: true);
        Assert.Empty(r.MatesInError); // plane mates survive a replacement (VERIFIED)
        var list = await Asm.ComponentListAsync(asm, false, 100, 0);
        Assert.Equal(2, list.Total);
        Assert.DoesNotContain(list.Components, x => string.Equals(x.Path, b.Path, StringComparison.OrdinalIgnoreCase));
        var nc = list.Components.Single(x => x.Name == rep.To);
        Assert.Equal(c.Path, nc.Path, ignoreCase: true);
        Assert.Equal(2, nc.Mates);
        AssertBox(nc.Box, [nc.OriginMm![0] - 15, -15, -15], [nc.OriginMm[0] + 15, 15, 15]); // the 30 mm cube, on A's front and top planes
        Assert.Equal(2, (await Asm.MateListAsync(asm, 100, 0)).Total);

        Assert.Equal(ErrorCodes.IoError, (await Assert.ThrowsAsync<SwException>(() =>
            Asm.ReplaceAsync(new AsmReplaceRequest { Doc = asm, Component = rep.To, Path = Path.Combine(_dir, "nope.sldprt") }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Asm.ReplaceAsync(new AsmReplaceRequest { Doc = asm, Component = rep.To, Path = Path.Combine(_dir, "x.step") }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Asm.ReplaceAsync(new AsmReplaceRequest { Doc = asm, Component = rep.To, Path = c.Path }))).Code);
        Assert.Equal(ErrorCodes.EntityNotFound, (await Assert.ThrowsAsync<SwException>(() =>
            Asm.ReplaceAsync(new AsmReplaceRequest { Doc = asm, Component = nb, Path = b.Path }))).Code); // nb is gone
    }

    private static EntityRef At(string component, double x, double y, double z) => new() { Component = component, At = [x, y, z] };

    private static string Told(IEnumerable<AsmMateInfo> mates, bool roundAlignment = true) =>
        string.Join("; ", mates.Select(m => $"{m.Name}: {m.Type} {(roundAlignment || m.Entities.All(e => e.Kind == "plane") ? m.Alignment : "round")} {m.DistanceMm ?? m.AngleDeg} [{m.MinMm}..{m.MaxMm}] {(m.Suppressed == true ? "suppressed " : "")}{m.Error} {m.ErrorName}"));

    [Fact]
    public async Task Replace_by_a_part_modelled_anew_takes_its_mates_to_the_faces_at_the_same_place()
    {
        // S259: SOLIDWORKS' own re-attachment follows the faces' ids, which a part modelled anew does not have.
        var bed = await BoredAsync("bed", "cut", (-20, 3), (20, 3));
        var old = await BoredAsync("old", "cut", (-20, 3), (20, 3));
        var anew = await BoredAsync("anew", "one", (-20, 3), (20, 3));
        var drilled = await BoredAsync("drilled", "drilled", (-20, 3), (20, 3));
        var wider = await BoredAsync("wider", "one", (-20, 3), (20, 4));
        string asm = await NewAssemblyAsync("anew");
        string nb = (await InsertAsync(asm, bed.Path, [0, 0, 0])).Component.Name;
        string no = (await InsertAsync(asm, old.Path, [5, 30, 5])).Component.Name;
        await Mate(asm, "concentric", At(no, -17, 5, 0), At(nb, -17, 5, 0));
        await Mate(asm, "concentric", At(nb, 17, 5, 0), At(no, 17, 5, 0));
        await Mate(asm, "coincident", At(no, 0, 0, 5), At(nb, 0, 10, 5));
        AssertPoint([0, 10, 0], (await ComponentAsync(asm, no)).OriginMm);

        // The same holes, modelled anew, then drilled from the other side.
        foreach (var part in new[] { anew, drilled })
        {
            var r = await Asm.ReplaceAsync(new AsmReplaceRequest { Doc = asm, Component = no, Path = part.Path });
            no = Assert.Single(r.Replaced).To;
            Assert.True(r.MatesInError.Count == 0, $"{Told(r.MatesInError)} | {string.Join(" | ", r.Warnings ?? [])}");
            // The drilled one's faces share some ids with the one before it, so SOLIDWORKS keeps some of its mates itself.
            if (part == anew) Assert.Equal(["Concentric1", "Concentric2", "Coincident1"], r.MatesRepointed!);
            await new FeatureManagementService(S).RebuildAsync(asm, true);
            var c = await ComponentAsync(asm, no);
            AssertPoint([0, 10, 0], c.OriginMm);
            AssertBox(c.Box, [-30, 10, -15], [30, 20, 15]);
            var mates = (await Asm.MateListAsync(asm, 100, 0)).Mates;
            Assert.True(mates.Count == 3 && mates.All(m => m.Error is null && m.Entities.Select(e => e.Component).Order().SequenceEqual(new[] { nb, no }.Order())), Told(mates));
            Assert.All(mates.Single(m => m.Name == "Concentric1").Entities, e => Assert.True(e.PickMm![0] < 0));
            Assert.All(mates.Single(m => m.Name == "Concentric2").Entities, e => Assert.True(e.PickMm![0] > 0));
        }

        // One hole of another size: its mate is left in error and named, the other two hold.
        var w = await Asm.ReplaceAsync(new AsmReplaceRequest { Doc = asm, Component = no, Path = wider.Path });
        Assert.DoesNotContain("Concentric2", w.MatesRepointed!);
        Assert.Equal("Concentric2", Assert.Single(w.MatesInError).Name);
        Assert.Contains(w.Warnings!, x => x.Contains("Concentric2 (no face like the cylinder at", StringComparison.Ordinal) && x.Contains("only a copy of the old part", StringComparison.Ordinal));
        AssertPoint([0, 10, 0], (await ComponentAsync(asm, w.Replaced[0].To)).OriginMm);
    }

    [Fact]
    public async Task Replace_of_all_instances_keeps_each_kind_of_mate_its_value_and_limits()
    {
        // S259: four instances replaced at once, a distance that differs by configuration among their mates.
        var bed = await BoredAsync("bedk", "cut", (-20, 3), (20, 3));
        var old = await BoredAsync("oldk", "cut", (-20, 3), (20, 3));
        var anew = await BoredAsync("anewk", "drilled", (-20, 3), (20, 3));
        string asm = await NewAssemblyAsync("kinds");
        string nb = (await InsertAsync(asm, bed.Path, [0, 0, 0])).Component.Name;
        string a = (await InsertAsync(asm, old.Path, [4, 10, 0])).Component.Name;
        string b = (await InsertAsync(asm, old.Path, [0, 40, 0])).Component.Name;
        string c = (await InsertAsync(asm, old.Path, [0, 75, 12])).Component.Name;
        string e = (await InsertAsync(asm, old.Path, [0, 120, 50])).Component.Name;
        await Mate(asm, "coincident", At(a, 0, 0, 5), At(nb, 0, 10, 5));
        await Mate(asm, "parallel", At(a, 0, 5, 15), At(nb, 0, 5, 15));
        string dist = (await Mate(asm, "distance", At(a, 30, 5, 5), At(nb, 30, 5, 5), distanceMm: 4)).Mate.Dimension!;
        await Mate(asm, "concentric", At(b, -17, 5, 0), At(nb, -17, 5, 0));
        await Mate(asm, "angle", At(b, 0, 5, 15), At(nb, 0, 5, 15), angleDeg: 30);
        await Mate(asm, "tangent", At(c, 20, 5, 3), At(nb, 0, 5, 15));
        await Mate(asm, "perpendicular", At(c, 30, 5, 5), At(nb, 0, 5, 15));
        await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "distance", A = At(c, 0, 0, 5), B = At(nb, 0, 10, 5), DistanceMm = 65, MinMm = 40, MaxMm = 80 });
        await Mate(asm, "parallel", At(e, -17, 5, 0), At(nb, -17, 5, 0));
        var props = new PropertiesService(S);
        string first = (await props.ConfigListAsync(asm)).Active!;
        await props.ConfigAddAsync(asm, "Far");
        await new FeatureManagementService(S).DimensionSetAsync(asm, [new DimensionValue { Name = dist, Value = 9 }]);

        await props.ConfigActivateAsync(asm, first);
        await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "distance", A = At(e, 17, 5, 0), B = At(nb, 17, 5, 0), DistanceMm = 50, Configs = "this" });

        async Task<string> ReadAsync(string config)
        {
            await props.ConfigActivateAsync(asm, config);
            var at = await Asm.ComponentListAsync(asm, false, 100, 0);
            // A round face's axis runs with the side it was drilled from, and the mate's alignment with it.
            return Told((await Asm.MateListAsync(asm, 100, 0)).Mates, roundAlignment: false) + " | " +
                   string.Join("; ", at.Components.Select(x => string.Join(", ", x.OriginMm!.Select(v => Math.Round(v, 3) + 0.0))).Order());
        }
        string far = await ReadAsync("Far"), near = await ReadAsync(first);
        Assert.NotEqual(far, near);

        var r = await Asm.ReplaceAsync(new AsmReplaceRequest { Doc = asm, Component = a, Path = anew.Path, AllInstances = true });
        Assert.Equal(4, r.Replaced.Count);
        Assert.True(r.MatesInError.Count == 0 && r.MatesRepointed?.Count == 10, $"{r.MatesRepointed?.Count} | {Told(r.MatesInError)} | {string.Join(" | ", r.Warnings ?? [])}");
        Assert.Null(r.Warnings);
        Assert.Equal(near, await ReadAsync(first));
        Assert.Equal(far, await ReadAsync("Far"));
    }

    // ------------------------------------------------------------------ asm_pattern

    private Task<AsmPatternResult> Pattern(AsmPatternRequest q) => Asm.PatternAsync(q);

    private static double[] Center(BoxMm? b)
    {
        Assert.NotNull(b);
        return [(b.Min[0] + b.Max[0]) / 2, (b.Min[1] + b.Max[1]) / 2, (b.Min[2] + b.Max[2]) / 2];
    }

    [Fact]
    public async Task Linear_pattern_places_instances_at_the_spacing_along_one_and_two_directions()
    {
        var cube = await CubeAsync("lin");
        string asm = await NewAssemblyAsync("asm_pattern_lin");
        string seed = (await InsertAsync(asm, cube.Path, [0, 0, 0])).Component.Name;

        // 3 along +x, 30 mm apart: the 20 mm cube (x -10..10) repeats at x 20..40 and 50..70.
        var r = await Pattern(new() { Doc = asm, Kind = "linear", Components = [seed], Count = 3, SpacingMm = 30, Direction = "+x" });
        Assert.Equal("linear", r.Kind);
        Assert.Equal(2, r.InstanceCount);
        Assert.Equal(3, r.ComponentCount);
        var boxes = r.Instances.Select(i => i.Box).OrderBy(b => b!.Min[0]).ToList();
        AssertBox(boxes[0], [20, -10, -10], [40, 10, 10]);
        AssertBox(boxes[1], [50, -10, -10], [70, 10, 10]);
        Assert.All(r.Instances, i => AssertRows(Identity, i.Rotation));
        Assert.All(r.Instances, i => Assert.Equal(cube.Path, i.Path, ignoreCase: true));
        Assert.Contains(r.Verified, c => c.StartsWith("every instance at the seed moved by", StringComparison.Ordinal));
        Assert.Equal(3, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);

        // A second pattern of the same seed: 2 along -x (sign given) by 2 along -z, 25 mm apart.
        var r2 = await Pattern(new()
        {
            Doc = asm, Kind = "linear", Components = [seed], Count = 2, SpacingMm = 30, Direction = "-x", Direction2 = "-z", Count2 = 2, Spacing2Mm = 25,
        });
        Assert.Equal(3, r2.InstanceCount);
        var centers = r2.Instances.Select(i => Center(i.Box)).OrderBy(c => c[0]).ThenBy(c => c[2]).ToList();
        AssertPoint([-30, 0, -25], centers[0], 0.01);
        AssertPoint([-30, 0, 0], centers[1], 0.01);
        AssertPoint([0, 0, -25], centers[2], 0.01);
        Assert.Equal(6, r2.ComponentCount);
    }

    [Fact]
    public async Task Linear_pattern_along_an_edge_follows_the_given_sign()
    {
        var box = await BoxAsync("edge"); // x 0..40, y 0..10, z 0..20
        var cube = await CubeAsync("edgecube");
        string asm = await NewAssemblyAsync("asm_pattern_edge");
        string nb = (await InsertAsync(asm, box.Path, [0, 0, 0])).Component.Name;
        string nc = (await InsertAsync(asm, cube.Path, [0, 50, 0])).Component.Name;
        // The box's edge along z at x = y = 0 (part mm); "-z" gives the sign along it.
        var r = await Pattern(new()
        {
            Doc = asm, Kind = "linear", Components = [nc], Count = 3, SpacingMm = 40, Direction = "-z",
            DirectionRef = new EntityRef { Component = nb, Type = "edge", At = [0, 0, 10] },
        });
        Assert.Equal(2, r.InstanceCount);
        var centers = r.Instances.Select(i => Center(i.Box)).OrderBy(c => c[2]).ToList();
        AssertPoint([0, 50, -80], centers[0], 0.01);
        AssertPoint([0, 50, -40], centers[1], 0.01);
        Assert.NotNull(r.Resolved);
    }

    [Fact]
    public async Task Circular_pattern_turns_the_seed_about_a_bore_and_mirror_reflects_an_asymmetric_part()
    {
        var plate = await PlateAsync("hub");   // bore r 5 along y through the origin
        var box = await BoxAsync("arm");       // x 0..40, y 0..10, z 0..20: not symmetric about its own planes
        string asm = await NewAssemblyAsync("asm_pattern_circ");
        string np = (await InsertAsync(asm, plate.Path, [0, 0, 0])).Component.Name;
        string na = (await InsertAsync(asm, box.Path, [30, 20, 0])).Component.Name; // box x 30..70, centre (50, 25, 10)

        // 4 instances about the bore (a cylindrical face, part mm): 90° apart.
        var r = await Pattern(new() { Doc = asm, Kind = "circular", Components = [na], Count = 4, Axis = new EntityRef { Component = np, At = [5, 5, 0] } });
        Assert.Equal(3, r.InstanceCount);
        // Right-hand 90° about +y takes (x, z) to (z, -x): the centre (50, 25, 10) goes to (10, 25, -50); the rotation
        // of each instance is fixed by where it sits (the same whichever way SOLIDWORKS runs the axis).
        var byCenter = r.Instances.ToDictionary(i => Center(i.Box), i => i.Rotation);
        double[][] ry90 = [[0, 0, 1], [0, 1, 0], [-1, 0, 0]];
        double[][] ry180 = [[-1, 0, 0], [0, 1, 0], [0, 0, -1]];
        double[][] ry270 = [[0, 0, -1], [0, 1, 0], [1, 0, 0]];
        foreach (var (want, rot) in new[] { (new double[] { 10, 25, -50 }, ry90), ([-50, 25, -10], ry180), ([-10, 25, 50], ry270) })
        {
            var hit = byCenter.Single(kv => want.Zip(kv.Key).All(x => Math.Abs(x.First - x.Second) <= 0.01));
            AssertRows(rot, hit.Value, 1e-6);
        }

        // Mirror the arm about the assembly's right plane (x = 0): its box x 30..70 lands at x -70..-30.
        var m = await Pattern(new() { Doc = asm, Kind = "mirror", Components = [na], Plane = new EntityRef { Name = "right" } });
        Assert.Equal("mirror", m.Kind);
        var copy = Assert.Single(m.Instances);
        AssertBox(copy.Box, [-70, 20, 0], [-30, 30, 20]);
        Assert.Equal(box.Path, copy.Path, ignoreCase: true);
        Assert.Contains(m.Verified, c => c.Contains("reflection", StringComparison.Ordinal));
        Assert.Equal(6, m.ComponentCount);
    }

    [Fact]
    public async Task Opposite_hand_mirrors_write_new_mirrored_parts_at_the_mirror_image()
    {
        // VERIFIED recipe (IMirrorComponentFeatureData, PreserveZAxis false). The L at x = 40 (box x 40..70, z 0..20) mirrored
        // about the right plane: a new part file next to the seed, its component on x -70..-40, every vertex reflected.
        var l = await LAsync("hand");
        string asm = await NewAssemblyAsync("asm_hand");
        string nl = (await InsertAsync(asm, l.Path, [40, 0, 0])).Component.Name;
        var right = new EntityRef { Name = "right" };
        var m = await Pattern(new() { Doc = asm, Kind = "mirror", Components = [nl], Plane = right, OppositeHand = true });
        Assert.Equal("MirrorCompFeat", m.FeatureType);
        var copy = Assert.Single(m.Instances);
        AssertBox(copy.Box, [-70, 0, 0], [-40, 10, 20]);
        string file = Assert.Single(m.Files!);
        Assert.Equal(Path.Combine(_dir, $"{l.Name}_mirror.sldprt"), file, ignoreCase: true);
        Assert.True(File.Exists(file));
        Assert.Equal(file, copy.Path, ignoreCase: true);
        Assert.Contains(m.Verified, c => c.Contains("all 12 vertices reflected, the same volume", StringComparison.Ordinal));

        // Again: the file exists, so nothing is made; with another suffix about the front plane (z = 0) it works.
        var again = await Assert.ThrowsAsync<SwException>(() => Pattern(new() { Doc = asm, Kind = "mirror", Components = [nl], Plane = right, OppositeHand = true }));
        Assert.Equal(ErrorCodes.IoError, again.Code);
        Assert.Equal(2, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);
        var lh = await Pattern(new() { Doc = asm, Kind = "mirror", Components = [nl], Plane = new EntityRef { Name = "front" }, OppositeHand = true, Suffix = "-LH" });
        AssertBox(Assert.Single(lh.Instances).Box, [40, 0, -20], [70, 10, 0]);
        Assert.EndsWith($"{l.Name}-LH.sldprt", Assert.Single(lh.Files!), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(3, lh.ComponentCount);

        // Refused before anything changes: two instances of one part, a bad suffix, a folder outside the write roots,
        // and the opposite-hand options on other kinds.
        string n2 = (await InsertAsync(asm, l.Path, [40, 40, 0])).Component.Name;
        async Task<string> Refused(AsmPatternRequest q) => (await Assert.ThrowsAsync<SwException>(() => Pattern(q))).Code;
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "mirror", Components = [nl, n2], Plane = right, OppositeHand = true, Suffix = "_x" }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "mirror", Components = [nl], Plane = right, OppositeHand = true, Suffix = "a/b" }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "mirror", Components = [nl], Plane = right, OppositeHand = true, Suffix = "_y", Folder = @"C:\Windows\swmcp" }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "mirror", Components = [nl], Plane = right, Suffix = "_y" }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "linear", Components = [nl], Count = 2, SpacingMm = 50, Direction = "+x", OppositeHand = true }));
        Assert.Equal(4, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);
        Assert.False(File.Exists(Path.Combine(_dir, $"{l.Name}_x.sldprt")));
    }

    // ------------------------------------------------------------------ asm_bom (M8 WP3)

    [Fact]
    public async Task Bom_counts_top_level_parts_and_indented_lines_and_writes_a_csv()
    {
        // top = 2 x cube + sub; sub = 1 x cube + 1 x box. The cube carries PartNo and Description.
        var cube = await CubeAsync("bomcube");
        var props = new PropertiesService(S);
        await props.PropSetAsync(cube.Doc, "PartNo", "A-100");
        await props.PropSetAsync(cube.Doc, "Description", "Cube, 20 mm");
        var box = await BoxAsync("bombox");
        string sub = await NewAssemblyAsync("bom_sub");
        await InsertAsync(sub, cube.Path, [0, 0, 0]);
        await InsertAsync(sub, box.Path, [50, 0, 0], fixedState: false);
        var subSaved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"bom_sub_{_tag}.sldasm"), false);
        string top = await NewAssemblyAsync("bom_top");
        await InsertAsync(top, cube.Path, [0, 0, 0]);
        await InsertAsync(top, cube.Path, [0, 40, 0], fixedState: false);
        await InsertAsync(top, subSaved.SavedTo!, [0, 0, 100], fixedState: false);

        var t = await Asm.BomAsync(new AsmBomRequest { Doc = top });
        Assert.Equal(3, t.Instances);
        Assert.Equal(2, t.RowCount);
        var cubeRow = t.Rows.Single(r => r.Kind == "part");
        Assert.Equal(("A-100", "Cube, 20 mm", 2), (cubeRow.PartNumber, cubeRow.Description, cubeRow.Quantity));
        Assert.Equal(1, t.Rows.Single(r => r.Kind == "assembly").Quantity);

        var parts = await Asm.BomAsync(new AsmBomRequest { Doc = top, Levels = "parts" });
        Assert.Equal(4, parts.Instances);
        Assert.Equal(3, parts.Rows.Single(r => r.PartNumber == "A-100").Quantity);
        Assert.Equal(1, parts.Rows.Single(r => r.PartNumber == box.Name).Quantity); // no PartNo: the file name

        var ind = await Asm.BomAsync(new AsmBomRequest { Doc = top, Levels = "indented", Path = Path.Combine(_dir, "bom.csv") });
        Assert.Equal(["1", "2", "2.1", "2.2"], ind.Rows.Select(r => r.Item));
        Assert.Equal([2, 1, 1, 1], ind.Rows.Select(r => r.Quantity));
        Assert.True(File.Exists(ind.File));
        Assert.Contains(ind.Checks, c => c.StartsWith("CSV written and read back: 4 row(s)", StringComparison.Ordinal));
        Assert.Contains("\"Cube, 20 mm\"", await File.ReadAllTextAsync(ind.File!));
        var again = await Assert.ThrowsAsync<SwException>(() => Asm.BomAsync(new AsmBomRequest { Doc = top, Path = ind.File }));
        Assert.Equal(ErrorCodes.IoError, again.Code); // never overwritten without overwrite:true
    }

    [Fact]
    public async Task Release_package_writes_a_step_per_model_the_drawing_pdf_the_flat_dxf_and_the_bom()
    {
        // A sheet-metal bracket (80 x 40 x 2, one bend) and a block with a drawing saved next to it, in a saved assembly.
        string bracket = await NewPartAsync("rel_bracket");
        await Sk.StartAsync(bracket, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(bracket, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 80, HeightMm = 40 }]);
        await Sk.FinishAsync(bracket);
        var sm = new SheetMetalService(S);
        await sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = bracket, ThicknessMm = 2, BendRadiusMm = 2 });
        await sm.BendAsync(new SketchedBendRequest { Doc = bracket, FromMm = [20, 0, -20], ToMm = [20, 0, 20] });
        var br = await SaveAsync(bracket, "rel_bracket");
        var block = await BoxAsync("rel_block");
        var dr = await Docs.NewAsync("drawing", "mmgs", null, $"rel_drw_{_tag}");
        _asms.Add(dr.Document.Handle);
        await new DrawingService(S).ViewsStandardAsync(block.Path, ["front"], null, dr.Document.Handle);
        await Docs.SaveAsync(dr.Document.Handle, "as", Path.ChangeExtension(block.Path, ".slddrw"), false);
        string asm = await NewAssemblyAsync("rel_asm");
        await InsertAsync(asm, br.Path, [0, 0, 0]);
        await InsertAsync(asm, block.Path, [100, 0, 0], fixedState: false);
        await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"rel_asm_{_tag}.sldasm"), false);

        string folder = Path.Combine(_dir, "release");
        var r = await new ReleaseService(S).ExportAllAsync(new ExportAllRequest { Doc = asm, Folder = folder });
        Assert.Equal(Path.GetFullPath(folder), r.Folder, ignoreCase: true);
        Assert.Equal(3, r.Files.Count(f => f.Format == "step")); // the assembly, the bracket, the block
        Assert.False(await TestHooks.NumbersCutAsync(S, asm)); // S336
        var pdf = Assert.Single(r.Files, f => f.Format == "pdf");
        Assert.Equal(Path.GetFileName(Path.ChangeExtension(block.Path, ".slddrw")), pdf.Source, ignoreCase: true);
        var dxf = Assert.Single(r.Files, f => f.Format == "dxf");
        Assert.Contains("rel_bracket", dxf.Source, StringComparison.OrdinalIgnoreCase);
        Assert.Single(r.Files, f => f.Format == "bom");
        Assert.All(r.Files, f => Assert.True(File.Exists(f.Path) && new FileInfo(f.Path).Length > 0, f.Path));
        Assert.Contains(r.Skipped!, s => s.Format == "pdf" && s.Source.Contains("rel_bracket", StringComparison.OrdinalIgnoreCase)); // no drawing
        // Again without overwrite: every file exists, so nothing is written and each is reported.
        var again = await Assert.ThrowsAsync<SwException>(() => new ReleaseService(S).ExportAllAsync(new ExportAllRequest { Doc = asm, Folder = folder, Formats = ["step"] }));
        Assert.Equal(ErrorCodes.FeatureFailed, again.Code);
        // S344: what the BOM leaves out is named, as asm_bom does.
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = $"{block.Name}-1", Suppressed = true });
        var less = await new ReleaseService(S).ExportAllAsync(new ExportAllRequest { Doc = asm, Folder = folder, Formats = ["bom"], Overwrite = true });
        Assert.Contains($"{block.Name}-1: suppressed", Assert.Single(less.Skipped!).Why);
        Assert.Contains(less.Checks, c => c.Contains("1 left out"));
    }

    /// <summary>
    /// S344: each part the package exported got a window of its own and stayed open when the assembly closed. The documents end as
    /// they were: a part with no window has none, one in a window keeps it, the active document stays active.
    /// </summary>
    [Fact]
    public async Task A_release_package_leaves_every_document_as_it_was()
    {
        string bracket = await NewPartAsync("win_bracket");
        await Sk.StartAsync(bracket, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(bracket, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 80, HeightMm = 40 }]);
        await new SheetMetalService(S).BaseFlangeAsync(new BaseFlangeRequest { Doc = bracket, ThicknessMm = 2, BendRadiusMm = 2 });
        var br = await SaveAsync(bracket, "win_bracket");
        var box = await BoxAsync("win_box");
        var cube = await CubeAsync("win_cube");
        var dr = await Docs.NewAsync("drawing", "mmgs", null, $"win_drw_{_tag}");
        await new DrawingService(S).ViewsStandardAsync(box.Path, ["front"], null, dr.Document.Handle);
        await Docs.SaveAsync(dr.Document.Handle, "as", Path.ChangeExtension(box.Path, ".slddrw"), false);
        await Docs.CloseAsync(dr.Document.Handle, save: false, discard: true);
        string made = await NewAssemblyAsync("win_asm");
        await InsertAsync(made, br.Path, [0, 0, 0]);
        await InsertAsync(made, box.Path, [100, 0, 0], fixedState: false);
        await InsertAsync(made, cube.Path, [200, 0, 0], fixedState: false);
        string file = (await Docs.SaveAsync(made, "as", Path.Combine(_dir, $"win_asm_{_tag}.sldasm"), false)).SavedTo!;
        await Docs.CloseAsync(made, save: false, discard: true);
        foreach (var p in new[] { br, box, cube }) await Docs.CloseAsync(p.Doc, save: false, discard: true);
        Assert.Empty(await TestHooks.WindowsAsync(S));

        string asm = (await new OpenService(S).OpenAsync(file, false, null)).Document.Handle;
        _asms.Add(asm);
        Track((await Docs.ActivateAsync(cube.Name, allowEdit: false)).Document.Handle); // the one part in a window of its own
        await Docs.ActivateAsync(asm, allowEdit: false);
        var before = await TestHooks.WindowsAsync(S);
        Assert.Equal(2, before.Count(w => w.Contains("hidden")));

        var r = await new ReleaseService(S).ExportAllAsync(new ExportAllRequest { Doc = asm, Folder = Path.Combine(_dir, "win"), Formats = ["parasolid", "stl", "pdf", "bom"] });
        Assert.Equal(4 + 4 + 1 + 1, r.Files.Count);
        Assert.Equal(before, await TestHooks.WindowsAsync(S));
        Assert.Contains(r.Checks, c => c.StartsWith("each of 4 parasolid: ", StringComparison.Ordinal));

        // The flat DXF marks the part and the assembly changed (SOLIDWORKS flattens the part and folds it back): said, as only a save clears it.
        r = await new ReleaseService(S).ExportAllAsync(new ExportAllRequest { Doc = asm, Folder = Path.Combine(_dir, "win"), Formats = ["dxf"] });
        Assert.Single(r.Files);
        Assert.Contains(r.Checks, c => c.Contains("_flat.dxf: ", StringComparison.Ordinal) && c.Contains("= the flat blank"));
        var after = await TestHooks.WindowsAsync(S);
        Assert.Equal(before, after.Select(w => w.Replace("dirty", "clean")));
        Assert.Equal(2, after.Count(w => w.Contains("dirty")));
        Assert.All((await Docs.ListAsync()).Documents.Where(x => x.Dirty), x => Assert.Contains("model_export_all", x.DirtyOnlyFrom));
        var skip = Assert.Single(r.Skipped!, s => s.Format == "dxf"); // one line for the two parts that are not sheet metal
        Assert.Contains("win_box", skip.Source, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("win_cube", skip.Source, StringComparison.OrdinalIgnoreCase);

        // model_export of a part with no window does the same.
        await new ExportService(S).ExportAsync(new ExportRequest { Doc = Path.GetFileName(box.Path), Path = Path.Combine(_dir, "one.x_t") });
        Assert.Equal(after, await TestHooks.WindowsAsync(S));

        await Docs.CloseAsync(asm, save: false, discard: true);
        Assert.StartsWith("win_cube", Assert.Single(await TestHooks.WindowsAsync(S)), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// S348: a part and its assembly saved under one base name gave the same file, the second over the first, both listed. Each
    /// has a file of its own, the assembly's named "_asm", and the one drawing beside the two is one PDF.
    /// </summary>
    [Fact]
    public async Task A_release_package_gives_a_part_and_an_assembly_of_one_name_a_file_each()
    {
        var box = await BoxAsync("same");
        var dr = await Docs.NewAsync("drawing", "mmgs", null, $"same_drw_{_tag}");
        await new DrawingService(S).ViewsStandardAsync(box.Path, ["front"], null, dr.Document.Handle);
        await Docs.SaveAsync(dr.Document.Handle, "as", Path.ChangeExtension(box.Path, ".slddrw"), false);
        await Docs.CloseAsync(dr.Document.Handle, save: false, discard: true);
        string asm = await NewAssemblyAsync("same_asm");
        await InsertAsync(asm, box.Path, [0, 0, 0]);
        await InsertAsync(asm, box.Path, [100, 0, 0], fixedState: false);
        await Docs.SaveAsync(asm, "as", Path.ChangeExtension(box.Path, ".sldasm"), false);

        var r = await new ReleaseService(S).ExportAllAsync(new ExportAllRequest { Doc = asm, Folder = Path.Combine(_dir, "same"), Formats = ["step", "pdf"], Overwrite = true });
        Assert.Equal(r.Files.Count, Directory.GetFiles(r.Folder).Length); // every file listed is on the disk
        string FileOf(string ext) => Path.GetFileName(Assert.Single(r.Files, f => f.Format == "step" && f.Source.EndsWith(ext, StringComparison.OrdinalIgnoreCase)).Path);
        Assert.Equal($"{box.Name}.step", FileOf(".sldprt"), ignoreCase: true);
        Assert.Equal($"{box.Name}_asm.step", FileOf(".sldasm"), ignoreCase: true);
        Assert.All(r.Files, f => Assert.Equal(f.SizeBytes, new FileInfo(f.Path).Length));
        Assert.Equal($"{box.Name}.pdf", Path.GetFileName(Assert.Single(r.Files, f => f.Format == "pdf").Path), ignoreCase: true);
        Assert.Contains(r.Checks, c => c.Contains($"{box.Name}_asm", StringComparison.OrdinalIgnoreCase) && c.Contains("same name"));
        Assert.Null(r.Skipped);
        // The STEP under the assembly's name holds the two blocks, the part's the one.
        int Solids(string ext) => System.Text.RegularExpressions.Regex.Count(
            File.ReadAllText(r.Files.Single(f => f.Format == "step" && f.Source.EndsWith(ext, StringComparison.OrdinalIgnoreCase)).Path), "NEXT_ASSEMBLY_USAGE_OCCURRENCE");
        Assert.Equal((0, 2), (Solids(".sldprt"), Solids(".sldasm")));
    }

    /// <summary>An assembly of one part in <paramref name="dir"/>, everything closed and only the assembly opened again: its part has no window.</summary>
    private async Task<(string Asm, PartFile Part)> ReopenedAsync(string name, string dir)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 20, HeightMm = 20 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        string part = (await Docs.SaveAsync(doc, "as", Path.Combine(dir, $"{name}_{_tag}.sldprt"), false)).SavedTo!;
        string made = await NewAssemblyAsync($"{name}_asm");
        await InsertAsync(made, part, [0, 0, 0]);
        string file = (await Docs.SaveAsync(made, "as", Path.Combine(dir, $"{name}_asm_{_tag}.sldasm"), false)).SavedTo!;
        await Docs.CloseAsync(made, save: false, discard: true);
        await Docs.CloseAsync(doc, save: false, discard: true);
        Assert.Empty(await TestHooks.WindowsAsync(S));
        string asm = (await new OpenService(S).OpenAsync(file, false, null)).Document.Handle;
        _asms.Add(asm);
        Assert.Contains("hidden", Assert.Single(await TestHooks.WindowsAsync(S), w => w.StartsWith($"{name}_{_tag}", StringComparison.OrdinalIgnoreCase)));
        return (asm, new PartFile(Path.GetFileName(part), part, Path.GetFileNameWithoutExtension(part)));
    }

    /// <summary>S349: an image of an assembly's part gave it a window it kept, and it stayed open when the assembly closed.</summary>
    [Fact]
    public async Task A_screenshot_of_an_assembly_s_part_leaves_it_with_no_window()
    {
        var (asm, part) = await ReopenedAsync("shot", _dir);
        var before = await TestHooks.WindowsAsync(S);
        var view = new ViewService(S);
        foreach (string v in new[] { "iso", "current" })
        {
            var shot = await view.ScreenshotAsync(part.Doc, v, true, "shaded_edges", true, true, 400, null, false, null, 0, false);
            Assert.True(shot.Png.Length > 0);
            Assert.Equal(before, await TestHooks.WindowsAsync(S));
        }
        // Refused after the part came to the front: the same.
        await Assert.ThrowsAsync<SwException>(() => view.ScreenshotAsync(part.Doc, "iso", true, "shaded_edges", true, true, 400, null, false, new EntityRef { Name = "no such plane" }, 0, false));
        Assert.Equal(before, await TestHooks.WindowsAsync(S));
        await Docs.CloseAsync(asm, save: false, discard: true);
        Assert.Empty(await TestHooks.WindowsAsync(S));
    }

    /// <summary>S349, for doc_pack of the assembly and of its part alone.</summary>
    [Fact]
    public async Task Pack_and_go_leaves_an_assembly_s_part_with_no_window()
    {
        // Pack and Go leaves out files under the Windows temp folder.
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "solidworks-mcp", $"swmcp_packwin_{_tag}");
        Directory.CreateDirectory(dir);
        string? open = null;
        try
        {
            (open, var part) = await ReopenedAsync("pkwin", dir);
            var before = await TestHooks.WindowsAsync(S);
            var pack = new PackService(S);
            await pack.PackAsync(new DocPackRequest { Doc = open, Folder = Path.Combine(dir, "all"), Prefix = "P_", IncludeDrawings = false });
            Assert.Equal(before, await TestHooks.WindowsAsync(S));
            await pack.PackAsync(new DocPackRequest { Doc = part.Doc, Folder = Path.Combine(dir, "one"), Prefix = "Q_", IncludeDrawings = false });
            Assert.Equal(before, await TestHooks.WindowsAsync(S));
            await Docs.CloseAsync(open, save: false, discard: true);
            open = null;
            Assert.Empty(await TestHooks.WindowsAsync(S));
        }
        finally
        {
            if (open is not null)
            {
                try { await Docs.CloseAsync(open, save: false, discard: true); }
                catch (SwException) { /* closed already */ }
            }
            try { Directory.Delete(dir, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* best effort */ }
        }
    }

    [Fact]
    public async Task Pack_and_go_copies_the_assembly_its_parts_and_drawing_and_the_copies_reference_each_other()
    {
        // Pack and Go leaves out files under the Windows temp folder, so this assembly lives in Documents\solidworks-mcp.
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "solidworks-mcp", $"swmcp_pack_{_tag}");
        Directory.CreateDirectory(dir);
        var open = new List<string>();
        try
        {
            async Task<string> BlockAt(string name, double w)
            {
                string p = await NewPartAsync(name);
                open.Add(p);
                await Sk.StartAsync(p, new EntityRef { Name = "top" }, false);
                await Sk.AddAsync(p, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = w, HeightMm = 20 }]);
                await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = p, DepthMm = 10 });
                return (await Docs.SaveAsync(p, "as", Path.Combine(dir, name + ".sldprt"), false)).SavedTo!;
            }
            string a = await BlockAt("pk_a", 40), b = await BlockAt("pk_b", 20);
            string asm = await NewAssemblyAsync("pk_asm");
            open.Insert(0, asm);
            await InsertAsync(asm, a, [0, 0, 0]);
            await InsertAsync(asm, b, [0, 10, 0], fixedState: false);
            string asmPath = (await Docs.SaveAsync(asm, "as", Path.Combine(dir, "pk_asm.sldasm"), false)).SavedTo!;
            var dr = await Docs.NewAsync("drawing", "mmgs", null, $"pk_drw_{_tag}");
            open.Insert(0, dr.Document.Handle);
            await new DrawingService(S).ViewsStandardAsync(asmPath, ["front"], null, dr.Document.Handle);
            await Docs.SaveAsync(dr.Document.Handle, "as", Path.ChangeExtension(asmPath, ".slddrw"), false);

            var pack = new PackService(S);
            string to = Path.Combine(dir, "packed");
            var r = await pack.PackAsync(new DocPackRequest { Doc = asm, Folder = to, Prefix = "P_" });
            Assert.Equal(["P_PK_A.SLDPRT", "P_PK_ASM.SLDASM", "P_PK_ASM.SLDDRW", "P_PK_B.SLDPRT"],
                r.Files.Select(f => Path.GetFileName(f.To).ToUpperInvariant()).Order(StringComparer.Ordinal).ToArray());
            Assert.All(r.Files, f => Assert.True(File.Exists(f.To), f.To));
            Assert.Contains(r.Checks, c => c.StartsWith("the 2 copied assembl(ies)/drawing(s) reference the copies only", StringComparison.Ordinal));
            Assert.Contains(r.Checks, c => c == "the open document still has its own file");
            // Again: the copies exist, so nothing is written without overwrite.
            Assert.Equal(ErrorCodes.IoError, (await Assert.ThrowsAsync<SwException>(() => pack.PackAsync(new DocPackRequest { Doc = asm, Folder = to, Prefix = "P_" }))).Code);
            // One part, renamed with a suffix, no drawings.
            var one = await pack.PackAsync(new DocPackRequest { Doc = a, Folder = Path.Combine(dir, "one"), Suffix = "_rev2", IncludeDrawings = false });
            Assert.Equal("pk_a_rev2.SLDPRT", Path.GetFileName(Assert.Single(one.Files).To), ignoreCase: true);
            Assert.Null(one.NoDrawingsFound); // none asked for
            Assert.Null(r.NoDrawingsFound);    // the assembly's drawing came along

            // S18 (2): drawings asked for, none next to the model: said, not passed over.
            var lone = await pack.PackAsync(new DocPackRequest { Doc = a, Folder = Path.Combine(dir, "lone") });
            Assert.True(lone.NoDrawingsFound);
            Assert.Contains(lone.Warnings!, w => w.Contains("no drawing", StringComparison.Ordinal));

            // S18 (1): from an assembly opened read-only the copies kept referencing the originals; refused before writing.
            foreach (var h in open)
                await Docs.CloseAsync(h, save: false, discard: true);
            open.Clear();
            var ro = await new OpenService(S).OpenAsync(asmPath, readOnly: true, null);
            open.Add(ro.Document.Handle);
            Assert.True(ro.ReadOnly);
            string roDir = Path.Combine(dir, "readonly");
            var refused = await Assert.ThrowsAsync<SwException>(() => pack.PackAsync(new DocPackRequest { Doc = ro.Document.Handle, Folder = roDir }));
            Assert.Equal(ErrorCodes.InvalidArgument, refused.Code);
            Assert.Contains("read-only", refused.Message, StringComparison.Ordinal);
            Assert.False(Directory.Exists(roDir) && Directory.EnumerateFiles(roDir).Any(), "nothing written");
        }
        finally
        {
            foreach (var h in open)
            {
                try { await Docs.CloseAsync(h, save: false, discard: true); }
                catch (SwException) { /* closed already */ }
            }
            try { Directory.Delete(dir, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* best effort */ }
        }
    }

    [Fact]
    public async Task Compare_cannot_open_a_revision_of_an_open_name_and_an_assembly_copy_reads_its_parts_from_memory()
    {
        // S35, confirmed live; both cases are named in model_compare's description, not worked around.
        var cube = await CubeAsync("cmp_rev");
        string asm = await NewAssemblyAsync("cmp_rev_asm");
        await InsertAsync(asm, cube.Path, [0, 0, 0]);
        string asmPath = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"cmp_rev_asm_{_tag}.sldasm"), false)).SavedTo!;
        // The earlier revision, copied aside: the part under its own name in another folder, the assembly renamed.
        string old = Path.Combine(_dir, "rev1");
        Directory.CreateDirectory(old);
        string oldPart = Path.Combine(old, Path.GetFileName(cube.Path));
        File.Copy(cube.Path, oldPart);
        string oldAsm = Path.Combine(old, $"cmp_rev_asm_old_{_tag}.sldasm");
        File.Copy(asmPath, oldAsm);
        await new FeatureManagementService(S).DimensionSetAsync(cube.Doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 30 }]);
        var cmp = new CompareService(S);

        // (1) A file whose name is open already is not opened: SOLIDWORKS hands back the open part, which was then refused
        // as "'other' is this document" (or, for another open document of that name, compared in place of the file).
        var part = await Assert.ThrowsAsync<SwException>(() => cmp.CompareAsync(cube.Doc, oldPart));
        Assert.Equal(ErrorCodes.IoError, part.Code);
        Assert.Contains("is open already", part.Message, StringComparison.Ordinal);
        Assert.Contains(await TestHooks.OpenTitlesAsync(S), x => x.StartsWith(cube.Name, StringComparison.OrdinalIgnoreCase)); // left open

        // (2) The renamed assembly opens, but its component is the open part: the earlier revision reads 30 mm deep, the
        // open part's size, not the 20 mm its own files hold. Nothing says so.
        var r = await cmp.CompareAsync(asm, oldAsm);
        Assert.Equal(30, r.Metrics.Single(m => m.Name == "sizeZMm").Other, P);
    }

    [Fact]
    public async Task Review_of_an_assembly_counts_the_floating_component_and_lists_a_suppressed_one()
    {
        var cube = await CubeAsync("rv");
        string asm = await NewAssemblyAsync("rv_asm");
        await InsertAsync(asm, cube.Path, [0, 0, 0]); // fixed: the first component
        string free = (await InsertAsync(asm, cube.Path, [0, 50, 0], fixedState: false)).Component.Name;
        var review = new ReviewService(S);
        var r = await review.ReviewAsync(asm);
        Assert.Equal("assembly", r.Type);
        Assert.Equal(0, r.ErrorCount);
        Assert.StartsWith("1 component(s) not fully positioned", Assert.Single(r.Issues, i => i.Kind == "component_floating").Message, StringComparison.Ordinal);
        Assert.Contains(r.Checked, c => c.StartsWith("2 component(s)", StringComparison.Ordinal));
        await Set(new AsmComponentSetRequest { Doc = asm, Component = free, Suppressed = true });
        var r2 = await review.ReviewAsync(asm);
        Assert.Contains(r2.Issues, i => i.Kind == "component_suppressed" && i.Where == free);
        Assert.DoesNotContain(r2.Issues, i => i.Kind == "component_floating");
    }

    [Fact]
    public async Task Review_of_an_assembly_lists_a_part_file_missing_inside_a_subassembly_as_an_error()
    {
        // S257: model_review read 0 errors, 0 warnings of a top assembly whose subassembly's part file was gone, where
        // doc_open listed the file under missingReferences. It lists the references missing at any level, as errors.
        var cube = await CubeAsync("rvmiss");
        string sub = await NewAssemblyAsync("rvmiss_sub");
        await InsertAsync(sub, cube.Path, [0, 0, 0]);
        string subPath = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"rvmiss_sub_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        string top = await NewAssemblyAsync("rvmiss_top");
        await InsertAsync(top, subPath, [0, 0, 0]);
        string topPath = (await Docs.SaveAsync(top, "as", Path.Combine(_dir, $"rvmiss_top_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        foreach (var h in new[] { top, sub, cube.Doc })
            await Docs.CloseAsync(h, save: false, discard: true);
        File.Move(cube.Path, cube.Path + ".gone");

        var o = await new OpenService(S).OpenAsync(topPath, false, null);
        _asms.Add(o.Document.Handle);
        Assert.Contains(o.MissingReferences ?? [], p => string.Equals(p, cube.Path, StringComparison.OrdinalIgnoreCase));
        var r = await new ReviewService(S).ReviewAsync(o.Document.Handle);
        string state = System.Text.Json.JsonSerializer.Serialize(r);
        var missing = r.Issues.Where(i => i.Kind == "component_missing" && i.Severity == "error").ToList();
        Assert.True(missing.Count == 1 && missing[0].Message.Contains(cube.Path, StringComparison.OrdinalIgnoreCase), state);
        Assert.True(r.ErrorCount >= 1, state);
    }

    /// <summary>
    /// Runs <paramref name="run"/> with a folder under Documents\solidworks-mcp (Pack and Go leaves out files under the Windows temp
    /// folder), then closes the assemblies and the <paramref name="parts"/> and deletes the folder.
    /// </summary>
    private async Task InDocumentsAsync(string name, List<PartFile> parts, Func<string, Task> run)
    {
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "solidworks-mcp", $"swmcp_{name}_{_tag}");
        Directory.CreateDirectory(dir);
        try
        {
            await run(dir);
        }
        finally
        {
            foreach (var h in Enumerable.Reverse(_asms).Concat(parts.Select(p => p.Doc)))
            {
                try { await Docs.CloseAsync(h, save: false, discard: true); }
                catch (SwException) { /* closed already */ }
            }
            try { Directory.Delete(dir, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* best effort */ }
        }
    }

    /// <summary>A block of 20 × 10 mm and <paramref name="w"/> mm wide, saved in <paramref name="dir"/>.</summary>
    private async Task<PartFile> BlockInAsync(string dir, string name, double w)
    {
        string p = await NewPartAsync(name);
        await Sk.StartAsync(p, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(p, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = w, HeightMm = 20 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = p, DepthMm = 10 });
        string path = (await Docs.SaveAsync(p, "as", Path.Combine(dir, $"{name}_{_tag}.sldprt"), false)).SavedTo!;
        return new PartFile(p, path, Path.GetFileNameWithoutExtension(path));
    }

    private async Task<string> SaveAsmInAsync(string dir, string asm, string name) =>
        (await Docs.SaveAsync(asm, "as", Path.Combine(dir, $"{name}_{_tag}.sldasm"), false)).SavedTo!;

    [Fact]
    public async Task Pack_and_go_goes_on_past_references_already_missing_at_any_level_and_names_them()
    {
        // S212: refused as "would leave out <the missing file>", with no way on. Missing here: a part of the assembly, a part of
        // its subassembly, and the base a part of it is derived from.
        List<PartFile> parts = [];
        await InDocumentsAsync("packmiss", parts, async dir =>
        {
            async Task<PartFile> Block(string name, double w) { var p = await BlockInAsync(dir, name, w); parts.Add(p); return p; }
            PartFile a = await Block("pm_a", 40), gone = await Block("pm_gone", 20), deep = await Block("pm_deep", 30),
                     origin = await Block("pm_base", 25), vendor = await Block("pm_vendor", 5);
            await new TopDownService(S).DeriveAsync(new PartDeriveRequest { Doc = vendor.Doc, Kind = "insert", Path = origin.Path });
            await Docs.SaveAsync(vendor.Doc, "inPlace", null, false);
            string sub = await NewAssemblyAsync("pm_sub");
            await InsertAsync(sub, a.Path, [0, 0, 0]);
            await InsertAsync(sub, deep.Path, [0, 10, 0]);
            string subPath = await SaveAsmInAsync(dir, sub, "pm_sub");
            string top = await NewAssemblyAsync("pm_top");
            await InsertAsync(top, a.Path, [0, 0, 0]);
            await InsertAsync(top, gone.Path, [0, 10, 0]);
            await InsertAsync(top, subPath, [0, 50, 0]);
            await InsertAsync(top, vendor.Path, [0, 90, 0]);
            string topPath = await SaveAsmInAsync(dir, top, "pm_top");
            foreach (var h in new[] { top, sub, vendor.Doc, origin.Doc, deep.Doc, gone.Doc, a.Doc })
                await Docs.CloseAsync(h, save: false, discard: true);
            string[] missing = [gone.Path, deep.Path, origin.Path];
            foreach (var f in missing) File.Move(f, f + ".away");

            top = (await new OpenService(S).OpenAsync(topPath, false, null)).Document.Handle;
            _asms.Add(top);
            string to = Path.Combine(dir, "packed");
            var r = await new PackService(S).PackAsync(new DocPackRequest { Doc = top, Folder = to, Prefix = "P_", IncludeDrawings = false });
            static string[] Sorted(IEnumerable<string> paths) => [.. paths.Select(p => Path.GetFullPath(p).ToUpperInvariant()).Order(StringComparer.Ordinal)];
            Assert.Equal(Sorted(missing), Sorted(r.MissingReferences ?? []));
            Assert.Contains(r.Warnings!, w => w.StartsWith("3 referenced file(s) were already missing", StringComparison.Ordinal));
            string Copy(string path) => Path.Combine(to, "P_" + Path.GetFileName(path));
            Assert.Equal(Sorted(new[] { topPath, subPath, a.Path, vendor.Path }.Select(Copy)), Sorted(r.Files.Select(f => f.To)));
            Assert.Contains(r.Checks, c => c == "the 2 copied assembl(ies)/drawing(s) reference the copies only, but for the missing files");

            // S176: with no prefix the copies have the names of the open originals, which SOLIDWORKS then gives as their references.
            string plain = Path.Combine(dir, "plain");
            var p2 = await new PackService(S).PackAsync(new DocPackRequest { Doc = top, Folder = plain, IncludeDrawings = false });
            Assert.Equal(Sorted(missing), Sorted(p2.MissingReferences ?? []));
            Assert.Equal(Sorted(new[] { topPath, subPath, a.Path, vendor.Path }.Select(p => Path.Combine(plain, Path.GetFileName(p)))), Sorted(p2.Files.Select(f => f.To)));
            Assert.Contains(p2.Checks, c => c == "the 2 copied assembl(ies)/drawing(s) reference the copies only, but for the missing files");

            // The copy, with the originals closed: its own parts from the pack, the same files missing.
            await Docs.CloseAsync(top, save: false, discard: true);
            var o = await new OpenService(S).OpenAsync(Copy(topPath), false, null);
            _asms.Add(o.Document.Handle);
            Assert.Equal(Sorted(missing), Sorted(o.MissingReferences ?? []));
            var stored = SolidWorksMcp.Core.Files.StoredReferences.Read(Copy(topPath))!.Select(p => p.ToUpperInvariant()).ToList();
            Assert.All(new[] { Copy(a.Path), Copy(subPath), Copy(vendor.Path), gone.Path }, p => Assert.Contains(p.ToUpperInvariant(), stored));
        });
    }

    [Fact]
    public async Task Pack_and_go_under_the_same_names_beside_the_open_originals_passes_and_plain_copies_do_not()
    {
        // S176: VERIFY_FAILED for right copies, as SOLIDWORKS gives the open original for a reference of its name.
        List<PartFile> parts = [];
        await InDocumentsAsync("packsame", parts, async dir =>
        {
            async Task<PartFile> Block(string name, double w) { var p = await BlockInAsync(dir, name, w); parts.Add(p); return p; }
            PartFile a = await Block("ps_a", 40), origin = await Block("ps_base", 25), derived = await Block("ps_der", 5);
            await new TopDownService(S).DeriveAsync(new PartDeriveRequest { Doc = derived.Doc, Kind = "insert", Path = origin.Path });
            await Docs.SaveAsync(derived.Doc, "inPlace", null, false);
            string top = await NewAssemblyAsync("ps_top");
            await InsertAsync(top, a.Path, [0, 0, 0]);
            await InsertAsync(top, derived.Path, [0, 50, 0]);
            string topPath = await SaveAsmInAsync(dir, top, "ps_top");

            string to = Path.Combine(dir, "packed");
            var r = await new PackService(S).PackAsync(new DocPackRequest { Doc = top, Folder = to, IncludeDrawings = false });
            Assert.Equal(4, r.Files.Count);
            Assert.Contains(r.Checks, c => c == "the 1 copied assembl(ies)/drawing(s) reference the copies only");
            Assert.Contains(r.Checks, c => c == "the 1 copied part(s) built on another file reference the copies only");

            // The check on files that are plain copies of the originals, as Pack and Go leaves them under the temp folder: caught,
            // with a suffix and under the originals' names.
            foreach (string suffix in new[] { " u6", "" })
            {
                string bad = Directory.CreateDirectory(Path.Combine(dir, "bad" + suffix)).FullName;
                string Copied(string f) => Path.Combine(bad, Path.GetFileNameWithoutExtension(f) + suffix + Path.GetExtension(f));
                string[] all = [topPath, a.Path, derived.Path, origin.Path];
                foreach (string f in all) File.Copy(f, Copied(f));
                var copies = all.Select(Copied).ToHashSet(StringComparer.OrdinalIgnoreCase);
                async Task<string[]> Strays(string f) => [.. SolidWorksMcp.Core.Files.StoredReferences.Strays(await TestHooks.DependenciesAsync(S, Copied(f)),
                    SolidWorksMcp.Core.Files.StoredReferences.Read(Copied(f)), copies, new HashSet<string>()).Order(StringComparer.OrdinalIgnoreCase)];
                Assert.Equal([a.Path, derived.Path], await Strays(topPath), StringComparer.OrdinalIgnoreCase);
                Assert.Equal([origin.Path], await Strays(derived.Path), StringComparer.OrdinalIgnoreCase);
            }

            foreach (var h in new[] { top, derived.Doc, origin.Doc, a.Doc })
                await Docs.CloseAsync(h, save: false, discard: true);
            top = (await new OpenService(S).OpenAsync(r.Files.Single(f => f.To.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase)).To, false, null)).Document.Handle;
            _asms.Add(top);
            Assert.All(await ComponentFilesAsync(top), p => Assert.StartsWith(to, p, StringComparison.OrdinalIgnoreCase));
        });
    }

    [Fact]
    public async Task Pack_and_go_into_the_temp_folder_is_refused_before_it_writes_copies_of_the_originals_references()
    {
        // S176: there Pack and Go copies the files as they are, whatever the names: the copied assembly opened the original parts.
        List<PartFile> parts = [];
        await InDocumentsAsync("packtemp", parts, async dir =>
        {
            var a = await BlockInAsync(dir, "pt_a", 40);
            parts.Add(a);
            string top = await NewAssemblyAsync("pt_top");
            await InsertAsync(top, a.Path, [0, 0, 0]);
            await SaveAsmInAsync(dir, top, "pt_top");
            string to = Path.Combine(_dir, "packed");
            var refused = await Assert.ThrowsAsync<SwException>(() => new PackService(S).PackAsync(new DocPackRequest { Doc = top, Folder = to, Suffix = " u6" }));
            Assert.True(refused.Code == ErrorCodes.InvalidArgument, $"{refused.Code}: {refused.Message}");
            Assert.Contains("under the Windows temp folder", refused.Message, StringComparison.Ordinal);
            Assert.False(Directory.Exists(to) && Directory.EnumerateFiles(to).Any(), "nothing written");
            // A part that references nothing is right there.
            var one = await new PackService(S).PackAsync(new DocPackRequest { Doc = a.Doc, Folder = to, Suffix = " u6" });
            Assert.True(File.Exists(Assert.Single(one.Files).To));
        });
    }

    [Fact]
    public async Task A_refused_pack_leaves_no_folder_it_made_and_touches_none_that_was_there()
    {
        // S328 (a): refused into the temp folder, doc_pack left the folder it had made, empty.
        List<PartFile> parts = [];
        await InDocumentsAsync("packfold", parts, async dir =>
        {
            var a = await BlockInAsync(dir, "pf_a", 40);
            parts.Add(a);
            string top = await NewAssemblyAsync("pf_top");
            await InsertAsync(top, a.Path, [0, 0, 0]);
            await SaveAsmInAsync(dir, top, "pf_top");
            Task<DocPackResult> Pack(string to) => new PackService(S).PackAsync(new DocPackRequest { Doc = top, Folder = to, Suffix = " s328" });

            string made = Path.Combine(_dir, "s328_made");
            var refused = await Assert.ThrowsAsync<SwException>(() => Pack(Path.Combine(made, "inner")));
            Assert.Contains("under the Windows temp folder", refused.Message, StringComparison.Ordinal);
            Assert.False(Directory.Exists(made), $"the folder the call made is still there: {made}");

            string there = Directory.CreateDirectory(Path.Combine(_dir, "s328_there")).FullName;
            string kept = Path.Combine(there, "kept.txt");
            File.WriteAllText(kept, "mine");
            await Assert.ThrowsAsync<SwException>(() => Pack(there));
            Assert.Equal("mine", File.ReadAllText(kept));
            Assert.Equal([kept], Directory.GetFileSystemEntries(there));
            string empty = Directory.CreateDirectory(Path.Combine(_dir, "s328_empty")).FullName;
            await Assert.ThrowsAsync<SwException>(() => Pack(empty));
            Assert.True(Directory.Exists(empty), "an empty folder that was there before is gone");
        });
    }

    [Fact]
    public async Task Pack_and_go_of_an_assembly_with_virtual_components_writes_no_file_for_them_and_takes_their_parts_along()
    {
        // S317: VERIFY_FAILED "did not write Copy of ...": a virtual component is inside its assembly's file.
        List<PartFile> parts = [];
        await InDocumentsAsync("packvirt", parts, async dir =>
        {
            async Task<PartFile> Block(string name, double w) { var p = await BlockInAsync(dir, name, w); parts.Add(p); return p; }
            PartFile a = await Block("pw_a", 40), v = await Block("pw_v", 20), b = await Block("pw_b", 30);
            string sub = await NewAssemblyAsync("pw_sub");
            await InsertAsync(sub, b.Path, [0, 0, 0]);
            string subPath = await SaveAsmInAsync(dir, sub, "pw_sub");
            string top = await NewAssemblyAsync("pw_top");
            await InsertAsync(top, a.Path, [0, 0, 0]);
            string nv = (await InsertAsync(top, v.Path, [0, 30, 0])).Component.Name, ns = (await InsertAsync(top, subPath, [0, 50, 0])).Component.Name;
            await TestHooks.MakeVirtualAsync(S, top, nv);
            await TestHooks.MakeVirtualAsync(S, top, ns);
            string topPath = await SaveAsmInAsync(dir, top, "pw_top");

            async Task<string> Packed(string folder, string? suffix)
            {
                var r = await new PackService(S).PackAsync(new DocPackRequest { Doc = top, Folder = Path.Combine(dir, folder), Suffix = suffix, IncludeDrawings = false });
                Assert.Equal(new[] { a.Path, b.Path, topPath }.Select(p => Path.GetFileNameWithoutExtension(p).ToUpperInvariant() + suffix?.ToUpperInvariant()),
                    r.Files.Select(f => Path.GetFileNameWithoutExtension(f.To).ToUpperInvariant()).Order(StringComparer.Ordinal));
                Assert.Contains(r.Checks, c => c.StartsWith("3 file(s) written", StringComparison.Ordinal));
                Assert.Contains(r.Checks, c => c.StartsWith("2 virtual component(s) are saved inside", StringComparison.Ordinal));
                Assert.Null(r.MissingReferences);
                return r.Files.Single(f => f.To.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase)).To;
            }
            string[] copies = [await Packed("plain", null), await Packed("suffixed", " u6")];

            foreach (var h in new[] { top, sub, a.Doc, v.Doc, b.Doc })
                await Docs.CloseAsync(h, save: false, discard: true);
            foreach (string copy in copies)
            {
                top = (await new OpenService(S).OpenAsync(copy, false, null)).Document.Handle;
                _asms.Add(top);
                var files = (await ComponentFilesAsync(top)).Where(p => !p.Contains('^')).ToList();
                Assert.Equal(2, files.Count); // a, and b inside the virtual subassembly
                Assert.All(files, p => Assert.StartsWith(Path.GetDirectoryName(copy)!, p, StringComparison.OrdinalIgnoreCase));
                await Docs.CloseAsync(top, save: false, discard: true);
            }

            // Opened again, the virtual part suppressed, so not loaded: neither missing nor left out.
            top = (await new OpenService(S).OpenAsync(topPath, false, null)).Document.Handle;
            _asms.Add(top);
            string virt = (await Asm.ComponentListAsync(top, false, 100, 0)).Components.Single(c => c.Name.Contains("pw_v", StringComparison.OrdinalIgnoreCase)).Name;
            await Set(new AsmComponentSetRequest { Doc = top, Component = virt, Suppressed = true });
            await Docs.SaveAsync(top, "inPlace", null, false);
            await Docs.CloseAsync(top, save: false, discard: true);
            top = (await new OpenService(S).OpenAsync(topPath, false, null)).Document.Handle;
            _asms.Add(top);
            await Packed("again", " u6");
        });
    }

    [Fact]
    public async Task Pack_and_go_still_refuses_a_file_that_is_there_beside_one_already_missing()
    {
        // S212's other side: of an assembly under %TEMP%, Pack and Go lists neither part; the one that is there is the reason to
        // refuse, the missing one is not.
        var there = await CubeAsync("pk_there");
        var gone = await CubeAsync("pk_gone");
        string top = await NewAssemblyAsync("pk_left");
        await InsertAsync(top, there.Path, [0, 0, 0]);
        await InsertAsync(top, gone.Path, [0, 50, 0]);
        string topPath = await SaveAsmInAsync(_dir, top, "pk_left");
        await Docs.CloseAsync(top, save: false, discard: true);
        await Docs.CloseAsync(gone.Doc, save: false, discard: true);
        File.Move(gone.Path, gone.Path + ".away");

        top = (await new OpenService(S).OpenAsync(topPath, false, null)).Document.Handle;
        _asms.Add(top);
        string to = Path.Combine(_dir, "packed");
        var refused = await Assert.ThrowsAsync<SwException>(() => new PackService(S).PackAsync(new DocPackRequest { Doc = top, Folder = to }));
        Assert.True(refused.Code == ErrorCodes.InvalidArgument, $"{refused.Code}: {refused.Message}");
        Assert.Contains($"would leave out {Path.GetFileName(there.Path)}, so", refused.Message, StringComparison.OrdinalIgnoreCase);
        Assert.False(Directory.Exists(to) && Directory.EnumerateFiles(to).Any(), "nothing written");
    }

    [Fact]
    public async Task Pack_and_go_of_a_moved_project_takes_a_suppressed_part_found_beside_the_assembly_and_calls_nothing_missing()
    {
        // S212: a suppressed component is not loaded, so the assembly gives its stored path, gone since the move; Pack and Go
        // finds the file beside the assembly as SOLIDWORKS does. It was refused as left out, and is not a missing file either.
        List<PartFile> parts = [];
        await InDocumentsAsync("packmove", parts, async dir =>
        {
            string before = Path.Combine(dir, "before"), after = Path.Combine(dir, "after");
            Directory.CreateDirectory(before);
            PartFile a = await BlockInAsync(before, "pv_a", 40), b = await BlockInAsync(before, "pv_b", 20);
            parts.AddRange([a, b]);
            string top = await NewAssemblyAsync("pv_top");
            await InsertAsync(top, a.Path, [0, 0, 0]);
            string nb = (await InsertAsync(top, b.Path, [0, 10, 0])).Component.Name;
            await Set(new AsmComponentSetRequest { Doc = top, Component = nb, Suppressed = true });
            string topPath = await SaveAsmInAsync(before, top, "pv_top");
            foreach (var h in new[] { top, a.Doc, b.Doc })
                await Docs.CloseAsync(h, save: false, discard: true);
            Directory.Move(before, after);

            top = (await new OpenService(S).OpenAsync(Path.Combine(after, Path.GetFileName(topPath)), false, null)).Document.Handle;
            _asms.Add(top);
            var r = await new PackService(S).PackAsync(new DocPackRequest { Doc = top, Folder = Path.Combine(dir, "packed"), Prefix = "P_", IncludeDrawings = false });
            Assert.Null(r.MissingReferences);
            Assert.Equal(3, r.Files.Count);
            Assert.Contains(r.Files, f => string.Equals(f.From, Path.Combine(after, Path.GetFileName(b.Path)), StringComparison.OrdinalIgnoreCase));
            Assert.Contains(r.Checks, c => c == "the 1 copied assembl(ies)/drawing(s) reference the copies only");
        });
    }

    [Fact]
    public async Task Pack_and_go_is_refused_for_files_in_the_temp_folder_that_it_would_leave_out()
    {
        // This class saves its files under %TEMP%, which Pack and Go skips: the copies would still point at the originals.
        var cube = await CubeAsync("pk_tmp");
        string asm = await NewAssemblyAsync("pk_tmp_asm");
        await InsertAsync(asm, cube.Path, [0, 0, 0]);
        await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"pk_tmp_asm_{_tag}.sldasm"), false);
        var refused = await Assert.ThrowsAsync<SwException>(() => new PackService(S).PackAsync(new DocPackRequest { Doc = asm, Folder = Path.Combine(_dir, "packed") }));
        Assert.Equal(ErrorCodes.InvalidArgument, refused.Code);
        Assert.Contains("would leave out", refused.Message, StringComparison.Ordinal);
        Assert.False(Directory.Exists(Path.Combine(_dir, "packed")) && Directory.EnumerateFiles(Path.Combine(_dir, "packed")).Any(), "nothing written");
    }

    [Fact]
    public async Task Pattern_requests_that_cant_work_are_refused_before_anything_changes()
    {
        var cube = await CubeAsync("bad");
        var shaft = await ShaftAsync("badshaft");
        string asm = await NewAssemblyAsync("asm_pattern_bad");
        string nc = (await InsertAsync(asm, cube.Path, [0, 0, 0])).Component.Name;
        string ns = (await InsertAsync(asm, shaft.Path, [50, 0, 0])).Component.Name;

        async Task<string> Refused(AsmPatternRequest q) => (await Assert.ThrowsAsync<SwException>(() => Pattern(q))).Code;
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "spiral", Components = [nc] }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "linear", Components = [nc], Count = 3, Direction = "+x" })); // no spacing
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "linear", Components = [nc], Count = 1, SpacingMm = 10, Direction = "+x" }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "linear", Components = [nc, nc], Count = 2, SpacingMm = 10, Direction = "+x" }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "linear", Components = [nc], Count = 2, SpacingMm = 10, Direction = "+x", Plane = new EntityRef { Name = "right" } }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "circular", Components = [nc], Count = 3 })); // no axis
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "circular", Components = [nc], Count = 5, TotalAngleDeg = 100, EqualSpacing = false, Axis = new EntityRef { Component = ns, At = [5, 10, 0] } }));
        // The shaft's side is round: not a mirror plane.
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Kind = "mirror", Components = [nc], Plane = new EntityRef { Component = ns, At = [5, 10, 0] } }));
        Assert.Equal(ErrorCodes.EntityNotFound, await Refused(new() { Doc = asm, Kind = "mirror", Components = ["nope-1"], Plane = new EntityRef { Name = "right" } }));
        Assert.Equal(2, (await Asm.ComponentListAsync(asm, false, 100, 0)).Total);
    }

    // ------------------------------------------------------------------ more mate types

    private Task<AsmMateAddResult> MateQ(AsmMateRequest q) => Asm.MateAddAsync(q);

    private static EntityRef Face(string component, double x, double y, double z) => new() { Component = component, At = [x, y, z] };

    [Fact]
    public async Task Limit_distance_and_symmetric_mates_hold_their_geometry_and_read_back()
    {
        var a = await CubeAsync("limA");
        var b = await CubeAsync("limB");
        string asm = await NewAssemblyAsync("asm_limit");
        string na = (await InsertAsync(asm, a.Path, [-30, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [60, 5, 0])).Component.Name;
        // A's +x face (x = -20) and B's -x face: a limit distance between 10 and 40 mm, starting at 20.
        var lim = await MateQ(new() { Doc = asm, Type = "distance", A = Face(na, 10, 0, 0), B = Face(nb, -10, 0, 0), DistanceMm = 20, MinMm = 10, MaxMm = 40 });
        Assert.Equal("distance", lim.Mate.Type);
        Assert.Contains(lim.Verified, c => c.StartsWith("distance 20 mm, within the limits 10..40 mm", StringComparison.Ordinal));
        Assert.Contains(lim.Verified, c => c.StartsWith("limits 10..40 mm read back", StringComparison.Ordinal));

        // Symmetric about the assembly's right plane (x = 0): B's -x face mirrors A's +x face, so it sits at x = +20.
        var c = await CubeAsync("symC");
        string nc = (await InsertAsync(asm, c.Path, [80, 50, 0])).Component.Name;
        var sym = await MateQ(new() { Doc = asm, Type = "symmetric", A = Face(na, 10, 0, 0), B = Face(nc, -10, 0, 0), Plane = new EntityRef { Name = "right" } });
        Assert.Equal("symmetric", sym.Mate.Type);
        Assert.Contains(sym.Verified, x => x.Contains("mirror images in the symmetry plane", StringComparison.Ordinal));
        Assert.Equal(30, sym.Components.Single(x => x.Name == nc).OriginMm![0], P);
    }

    [Fact]
    public async Task Symmetric_mate_takes_the_planes_of_two_components_whichever_way_they_face()
    {
        // S254: two components' planes about an assembly plane: "SOLIDWORKS created no symmetric mate ... (status 0)" in every
        // alignment, planar faces taken. CreateMate makes none of reference planes; one of faces takes them when changed.
        var cube = await CubeAsync("symP");
        string asm = await NewAssemblyAsync("asm_sym_planes");
        var right = new EntityRef { Name = "right" };
        double z = 0;
        foreach (var (turn, alignment) in new[] { (180.0, "aligned"), (0.0, "anti_aligned") })
        {
            z += 60;
            string na = (await InsertAsync(asm, cube.Path, [-30, 0, z], fixedState: true)).Component.Name;
            string nb = (await InsertAsync(asm, cube.Path, [60, 7, z + 3], Rot([0, 1, 0], turn), fixedState: false)).Component.Name;
            var m = await MateQ(new() { Doc = asm, Type = "symmetric", A = Plane(na, "right"), B = Plane(nb, "right"), Plane = right });
            Assert.Equal("symmetric", m.Mate.Type);
            Assert.Equal(alignment, m.Mate.Alignment);
            Assert.Null(m.Mate.Error);
            Assert.Contains("the planes are mirror images in the symmetry plane", m.Verified);
            Assert.Equal([na, nb], m.Mate.Entities.Select(e => e.Component).OfType<string>());
            // Solved from where it stood: only x changed, nothing turned.
            var b = m.Components.Single(c => c.Name == nb);
            AssertPoint([30, 7, z + 3], b.OriginMm);
            Assert.Equal(turn == 0 ? 1 : -1, b.Rotation![0][0], 1e-6);
            Assert.Equal([nb], m.Moved!);

            // The other alignment, given, is not swapped for the one that holds: B held square, it is refused, nothing left behind.
            await new FeatureManagementService(S).DeleteAsync(asm, [m.Mate.Name]);
            var par = await Mate(asm, "parallel", Plane(nb, "right"), right);
            await Move(new AsmMoveRequest { Doc = asm, Component = nb, TranslateMm = [15, 0, 0] });
            int mates = (await Asm.MateListAsync(asm)).Total;
            var ex = await Assert.ThrowsAsync<SwException>(() => MateQ(new()
            {
                Doc = asm, Type = "symmetric", A = Plane(na, "right"), B = Plane(nb, "right"), Plane = right,
                Alignment = alignment == "aligned" ? "anti_aligned" : "aligned",
            }));
            Assert.Contains("alignment", ex.Hint ?? "");
            Assert.Contains("closest", ex.Hint ?? "");
            Assert.Equal(mates, (await Asm.MateListAsync(asm)).Total);
            var back = await ComponentAsync(asm, nb);
            AssertPoint([45, 7, z + 3], back.OriginMm);
            Assert.Equal(turn == 0 ? 1 : -1, back.Rotation![0][0], 1e-6);
            // Nor is the mate that holds it turned: SOLIDWORKS flipped its alignment, no error, when the refused one was solved again.
            Assert.Equal(par.Mate.Alignment, (await Asm.MateListAsync(asm)).Mates.Single(x => x.Name == par.Mate.Name).Alignment);
        }

        // A plane beside a face: B's -x face mirrors A's right plane, no component turned, held square or free. The first
        // alignment tried is the right one since the plane's normal is read as its own (S327); before, the second was.
        foreach (bool held in new[] { false, true })
        {
            z += 60;
            string na = (await InsertAsync(asm, cube.Path, [-30, 0, z], fixedState: true)).Component.Name;
            string nb = (await InsertAsync(asm, cube.Path, [60, 7, z], fixedState: false)).Component.Name;
            if (held) await Mate(asm, "parallel", Plane(nb, "right"), right);
            var m = await MateQ(new() { Doc = asm, Type = "symmetric", A = Plane(na, "right"), B = Face(nb, -10, 0, 0), Plane = right });
            Assert.Equal("aligned", m.Mate.Alignment);
            Assert.DoesNotContain(m.Verified, v => v.Contains("tried"));
            var b = m.Components.Single(c => c.Name == nb);
            AssertPoint([40, 7, z], b.OriginMm);
            Assert.Equal(1, b.Rotation![0][0], 1e-6);
            Assert.All((await Asm.MateListAsync(asm)).Mates, x => Assert.Null(x.Error));
        }
    }

    [Fact]
    public async Task Symmetric_mate_of_two_faces_of_one_component_centres_it_on_the_plane()
    {
        // S254: refused as "both in ...; a mate joins two different components", which SOLIDWORKS does not ask of this type.
        var cube = await CubeAsync("symO");
        string asm = await NewAssemblyAsync("asm_sym_one");
        await InsertAsync(asm, cube.Path, [0, 0, 100], fixedState: true);
        string n = (await InsertAsync(asm, cube.Path, [35, 4, 0], fixedState: false)).Component.Name;
        var m = await MateQ(new() { Doc = asm, Type = "symmetric", A = Face(n, 10, 0, 0), B = Face(n, -10, 0, 0), Plane = new EntityRef { Name = "right" } });
        Assert.Contains("the planes are mirror images in the symmetry plane", m.Verified);
        AssertPoint([0, 4, 0], Assert.Single(m.Components).OriginMm);
        // Its own plane as the symmetry plane places nothing.
        var ex = await Assert.ThrowsAsync<SwException>(() => MateQ(new() { Doc = asm, Type = "symmetric", A = Face(n, 0, 10, 0), B = Face(n, 0, -10, 0), Plane = Plane(n, "top") }));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.Equal(1, (await Asm.MateListAsync(asm)).Total);
    }

    [Fact]
    public async Task Dimension_set_of_a_limit_mates_nominal_outside_its_limits_names_the_limits_and_the_tool_that_moves_them()
    {
        // S110: SOLIDWORKS refuses a limit mate's nominal outside its limits; the refusal said "rejected 15 mm ... as invalid",
        // without the limits or the way to change them (dimension_tolerance_set, type limit).
        var a = await CubeAsync("limNomA");
        var b = await CubeAsync("limNomB");
        string asm = await NewAssemblyAsync("asm_limit_nominal");
        string na = (await InsertAsync(asm, a.Path, [-30, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [60, 5, 0])).Component.Name;
        var lim = await MateQ(new() { Doc = asm, Type = "distance", A = Face(na, 10, 0, 0), B = Face(nb, -10, 0, 0), DistanceMm = 30, MinMm = 20, MaxMm = 72.5 });
        string dimName = lim.Mate.Dimension ?? throw new Xunit.Sdk.XunitException("the limit mate names no dimension");
        var fm = new FeatureManagementService(S);

        var ex = await Assert.ThrowsAsync<SwException>(() => fm.DimensionSetAsync(asm, [new DimensionValue { Name = dimName, Value = 15 }]));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        string all = ex.Message + " " + ex.Hint;
        Assert.True(all.Contains("20") && all.Contains("72.5"), $"the limits 20 and 72.5 are not named: {all}");
        Assert.Contains("limit", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("dimension_tolerance_set", ex.Hint ?? "");
        Assert.Equal(30, Assert.Single((await fm.DimensionListAsync(asm, lim.Mate.Name)).Dimensions).Value, 1e-6); // nothing changed

        // Inside the limits it still sets.
        var ok = await fm.DimensionSetAsync(asm, [new DimensionValue { Name = dimName, Value = 40 }]);
        Assert.Equal(40, Assert.Single(ok.Changes).Value, 1e-6);

        // The tool the hint names does move the limits: widened to 5..72.5, the 15 sets.
        var tol = await fm.DimensionToleranceSetAsync(asm, [new ToleranceRequest { Name = dimName, Type = "limit", Upper = 32.5, Lower = -35 }]);
        Assert.Equal([5, 72.5], Assert.Single(tol.Changes).Limits!);
        var widened = await fm.DimensionSetAsync(asm, [new DimensionValue { Name = dimName, Value = 15 }]);
        Assert.Equal(15, Assert.Single(widened.Changes).Value, 1e-6);
    }

    [Fact]
    public async Task Mate_list_gives_a_limit_distance_mates_limits_beside_its_distance()
    {
        // S111: asm_mate_list gave a limit mate's distance and dimension but not its limits (minimum, maximum), readable only
        // through dimension_tolerance_set's 'previous' or a refused dimension_set. A plain mate lists none.
        var a = await CubeAsync("limListA");
        var b = await CubeAsync("limListB");
        var c = await CubeAsync("limListC");
        string asm = await NewAssemblyAsync("asm_limit_list");
        string na = (await InsertAsync(asm, a.Path, [-30, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [60, 5, 0])).Component.Name;
        string nc = (await InsertAsync(asm, c.Path, [0, 80, 0])).Component.Name;
        var lim = await MateQ(new() { Doc = asm, Type = "distance", A = Face(na, 10, 0, 0), B = Face(nb, -10, 0, 0), DistanceMm = 10, MinMm = 5, MaxMm = 20 });
        var plainDist = await Mate(asm, "distance", Face(nb, 10, 0, 0), Face(nc, 10, 0, 0), distanceMm: 50);

        var rows = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(await Asm.MateListAsync(asm, 100, 0))).RootElement
            .GetProperty("mates").EnumerateArray().ToList();
        static double? Num(System.Text.Json.JsonElement e, string p) => e.TryGetProperty(p, out var v) ? v.GetDouble() : null;
        var limit = rows.Single(r => r.GetProperty("name").GetString() == lim.Mate.Name);
        Assert.True(Num(limit, "distanceMm") is 10, limit.GetRawText());
        Assert.True(Num(limit, "minMm") is { } lo && Math.Abs(lo - 5) < 1e-6 && Num(limit, "maxMm") is { } hi && Math.Abs(hi - 20) < 1e-6,
            $"the limits 5 and 20 are not listed: {limit.GetRawText()}");
        var plain = rows.Single(r => r.GetProperty("name").GetString() == plainDist.Mate.Name);
        Assert.True(Num(plain, "distanceMm") is 50, plain.GetRawText());
        Assert.True(Num(plain, "minMm") is null && Num(plain, "maxMm") is null && Num(plain, "minDeg") is null && Num(plain, "maxDeg") is null, plain.GetRawText());
    }

    [Fact]
    public async Task Mate_list_gives_a_limit_angle_mates_limits_in_degrees()
    {
        // S111: an angle mate's minimum and maximum angle, beside its angle.
        var plate = await PlateAsync("limListPlate");
        var shaft = await ShaftAsync("limListShaft");
        string sub = await NewAssemblyAsync("lim_list_sub");
        await InsertAsync(sub, plate.Path, [0, 0, 0]);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"lim_list_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("lim_list_top");
        string nsh = (await InsertAsync(top, shaft.Path, [0, 0, 0])).Component.Name;
        string ns = (await InsertAsync(top, saved.SavedTo!, [60, 20, 0], fixedState: false)).Component.Name;
        string child = $"{ns}/{plate.Name}-1";
        await Mate(top, "concentric", new EntityRef { Component = nsh, At = [5, 15, 0] }, new EntityRef { Component = child, At = [5, 5, 0] });
        await Mate(top, "coincident", Plane(nsh, "top"), new EntityRef { Component = child, At = [15, 0, 15] });
        await Asm.MateAddAsync(new AsmMateRequest
        {
            Doc = top, Type = "angle", A = Plane(nsh, "right"), B = new EntityRef { Component = child, At = [20, 5, 0] }, AngleDeg = 40, MinDeg = 30, MaxDeg = 50,
        });

        var row = System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(await Asm.MateListAsync(top, 100, 0))).RootElement
            .GetProperty("mates").EnumerateArray().Single(r => r.GetProperty("type").GetString() == "angle");
        static double? Num(System.Text.Json.JsonElement e, string p) => e.TryGetProperty(p, out var v) ? v.GetDouble() : null;
        Assert.True(Num(row, "minDeg") is { } lo && Math.Abs(lo - 30) < 1e-6 && Num(row, "maxDeg") is { } hi && Math.Abs(hi - 50) < 1e-6,
            $"the limits 30 and 50 degrees are not listed: {row.GetRawText()}");
        Assert.True(Num(row, "minMm") is null && Num(row, "maxMm") is null, row.GetRawText());
    }

    [Fact]
    public async Task Width_centres_a_cube_between_the_box_ends_and_hinge_seats_a_shaft_in_the_bore()
    {
        var box = await BoxAsync("wbox");   // x 0..40
        var cube = await CubeAsync("wcube"); // x -10..10 about its origin
        string asm = await NewAssemblyAsync("asm_width");
        string nbx = (await InsertAsync(asm, box.Path, [0, 0, 0])).Component.Name;
        string ncu = (await InsertAsync(asm, cube.Path, [100, 30, 50])).Component.Name;
        var w = await MateQ(new()
        {
            Doc = asm, Type = "width", A = Face(nbx, 0, 5, 10), B = Face(nbx, 40, 5, 10), C = Face(ncu, -10, 0, 0), D = Face(ncu, 10, 0, 0),
        });
        Assert.Equal("width", w.Mate.Type);
        Assert.Contains("the tab is centred between the width faces", w.Verified);
        Assert.Equal(20, w.Components.Single(x => x.Name == ncu).OriginMm![0], P);

        var plate = await PlateAsync("hplate"); // bore r 5 along y, top face y = 10
        var shaft = await ShaftAsync("hshaft"); // r 5 along +y from its origin
        string asm2 = await NewAssemblyAsync("asm_hinge");
        string np = (await InsertAsync(asm2, plate.Path, [0, 0, 0])).Component.Name;
        string ns = (await InsertAsync(asm2, shaft.Path, [50, 40, 20])).Component.Name;
        var h = await MateQ(new()
        {
            Doc = asm2, Type = "hinge", A = Face(np, 5, 5, 0), B = Face(ns, 5, 15, 0), C = Face(np, 15, 10, 15), D = Face(ns, 2, 0, 0),
        });
        Assert.Equal("hinge", h.Mate.Type);
        Assert.Contains("axes coincide", h.Verified);
        Assert.Contains("planes coincide (0 mm apart)", h.Verified);
        var s = h.Components.Single(x => x.Name == ns);
        Assert.Equal(0, s.OriginMm![0], P);
        Assert.Equal(0, s.OriginMm[2], P);
    }

    [Fact]
    public async Task Gear_and_rack_mates_read_their_numbers_back_and_screws_are_refused()
    {
        var plate = await PlateAsync("gplate");
        var shaft = await ShaftAsync("gshaft");
        var box = await BoxAsync("grack");
        string asm = await NewAssemblyAsync("asm_mech");
        string np = (await InsertAsync(asm, plate.Path, [0, 0, 0])).Component.Name;
        string s1 = (await InsertAsync(asm, shaft.Path, [60, 0, 0])).Component.Name;
        string s2 = (await InsertAsync(asm, shaft.Path, [100, 0, 0])).Component.Name;
        string rk = (await InsertAsync(asm, box.Path, [0, 0, 80])).Component.Name;

        var gear = await MateQ(new() { Doc = asm, Type = "gear", A = Face(s1, 5, 15, 0), B = Face(s2, 5, 15, 0), Ratio = [20, 40] });
        Assert.Equal("gear", gear.Mate.Type);
        Assert.Contains(gear.Verified, c => c.StartsWith("gear ratio", StringComparison.Ordinal));

        // Rack and pinion: the box's long edge (along x at y = z = 0) is the rack, the second shaft the pinion.
        var rack = await MateQ(new()
        {
            Doc = asm, Type = "rack_pinion", A = new EntityRef { Component = rk, Type = "edge", At = [20, 0, 0] }, B = Face(s2, 5, 15, 0), PitchMm = 31.4,
        });
        Assert.Equal("rack_pinion", rack.Mate.Type);
        Assert.Contains(rack.Verified, c => c.StartsWith("rack travel per revolution 31.4 mm read back", StringComparison.Ordinal));

        // Screw mates are refused: SOLIDWORKS ignores their pitch through the API.
        Assert.Equal(ErrorCodes.NotSupported, (await Assert.ThrowsAsync<SwException>(() =>
            MateQ(new() { Doc = asm, Type = "screw", A = Face(np, 5, 5, 0), B = Face(s1, 5, 15, 0), PitchMm = 1.5 }))).Code);
        Assert.Equal(2, (await Asm.MateListAsync(asm, 100, 0)).Total);
    }

    // ------------------------------------------------------------------ asm_explode

    [Fact]
    public async Task Exploded_view_moves_each_component_by_the_sum_of_its_steps()
    {
        var plate = await PlateAsync("xplate");
        var shaft = await ShaftAsync("xshaft");
        var cube = await CubeAsync("xcube");
        string asm = await NewAssemblyAsync("asm_explode");
        await InsertAsync(asm, plate.Path, [0, 0, 0]);
        string ns = (await InsertAsync(asm, shaft.Path, [0, 10, 0])).Component.Name;
        string nc = (await InsertAsync(asm, cube.Path, [60, 10, 0])).Component.Name;
        var r = await Asm.ExplodeAsync(new AsmExplodeRequest
        {
            Doc = asm,
            Steps =
            [
                new AsmExplodeStep { Components = [ns], Direction = "+y", DistanceMm = 60 },
                new AsmExplodeStep { Components = [ns, nc], Direction = "-x", DistanceMm = 40 },
            ],
        });
        Assert.Equal(2, r.StepNames.Count);
        Assert.True(r.Exploded);
        AssertPoint([-40, 60, 0], r.Components.Single(x => x.Name == ns).OffsetMm);
        AssertPoint([-40, 0, 0], r.Components.Single(x => x.Name == nc).OffsetMm);
        AssertPoint([0, 10, 0], r.Components.Single(x => x.Name == ns).CollapsedOriginMm);
        Assert.Contains(r.Verified, c => c.Contains("every component moved by the sum of its steps", StringComparison.Ordinal));

        // A second view, shown collapsed at the end: the components are back at their places.
        var r2 = await Asm.ExplodeAsync(new AsmExplodeRequest
        {
            Doc = asm, Steps = [new AsmExplodeStep { Components = [nc], Direction = "+z", DistanceMm = 25 }], Collapse = true,
        });
        Assert.NotEqual(r.View, r2.View);
        Assert.False(r2.Exploded);
        AssertPoint([0, 0, 25], r2.Components.Single().OffsetMm);
        AssertPoint([60, 10, 0], (await ComponentAsync(asm, nc)).OriginMm);
    }

    [Fact]
    public async Task Explode_steps_that_cant_work_are_refused()
    {
        var cube = await CubeAsync("xbad");
        string asm = await NewAssemblyAsync("asm_explode_bad");
        string nc = (await InsertAsync(asm, cube.Path, [0, 0, 0])).Component.Name;
        async Task<string> Refused(AsmExplodeStep[] steps) =>
            (await Assert.ThrowsAsync<SwException>(() => Asm.ExplodeAsync(new AsmExplodeRequest { Doc = asm, Steps = steps }))).Code;
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused([]));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused([new AsmExplodeStep { Components = [nc], Direction = "up", DistanceMm = 10 }]));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused([new AsmExplodeStep { Components = [nc], Direction = "1,1,0", DistanceMm = 10 }]));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused([new AsmExplodeStep { Components = [nc], Direction = "+x", DistanceMm = 0 }]));
        Assert.Equal(ErrorCodes.EntityNotFound, await Refused([new AsmExplodeStep { Components = ["nope-1"], Direction = "+x", DistanceMm = 10 }]));
    }

    [Fact]
    public async Task New_mate_types_without_their_entities_or_numbers_are_refused()
    {
        var a = await CubeAsync("refA");
        var b = await CubeAsync("refB");
        string asm = await NewAssemblyAsync("asm_mref");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [50, 0, 0])).Component.Name;
        var fa = Face(na, 10, 0, 0);
        var fb = Face(nb, -10, 0, 0);
        async Task<string> Refused(AsmMateRequest q) => (await Assert.ThrowsAsync<SwException>(() => MateQ(q))).Code;
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "width", A = fa, B = fb }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "symmetric", A = fa, B = fb }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "gear", A = fa, B = fb }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "gear", A = fa, B = fb, Ratio = [1, 0] }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "rack_pinion", A = fa, B = fb }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "distance", A = fa, B = fb, DistanceMm = 20, MinMm = 30, MaxMm = 10 }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "distance", A = fa, B = fb, DistanceMm = 50, MinMm = 10, MaxMm = 40 }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "coincident", A = fa, B = fb, MinMm = 1, MaxMm = 2 }));
        Assert.Equal(ErrorCodes.InvalidArgument, await Refused(new() { Doc = asm, Type = "coincident", A = fa, B = fb, PitchMm = 2 }));
        Assert.Equal(ErrorCodes.NotSupported, await Refused(new() { Doc = asm, Type = "slot", A = fa, B = fb }));
        Assert.Equal(0, (await Asm.MateListAsync(asm, 100, 0)).Total);
    }

    [Fact]
    public async Task A_change_through_a_document_an_assembly_loads_does_not_read_as_the_users()
    {
        // S57: a document changed only by this server's calls on another one warned on its own next call "'…' was modified
        // outside this server since its last change (by the user?)": a part after dimension_set through its assembly, a
        // top assembly after asm_insert into its subassembly, the subassembly after a change to its part. A change made
        // outside the server still warns.
        const string Outside = "modified outside this server";
        var fm = new FeatureManagementService(S);
        var cube = await CubeAsync("outside");
        string sub = await NewAssemblyAsync("outside_sub");
        string comp = (await InsertAsync(sub, cube.Path, [0, 0, 0])).Component.Name;
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"outside_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("outside_top");
        await InsertAsync(top, saved.SavedTo!, [0, 0, 100]);
        async Task Next(string doc, string step)
        {
            var w = (await fm.RebuildAsync(doc)).Warnings ?? [];
            Assert.False(w.Any(x => x.Contains(Outside)), $"after {step}: {string.Join(" | ", w)}");
        }

        await fm.DimensionSetAsync(sub, [new DimensionValue { Name = $"D1@Boss-Extrude1@{comp}", Value = 30 }]);
        await Next(cube.Doc, "dimension_set through the subassembly");
        await InsertAsync(sub, cube.Path, [40, 0, 0]);
        await Next(top, "asm_insert into the subassembly");
        await fm.DimensionSetAsync(cube.Doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 25 }]);
        await Next(sub, "dimension_set on its part");
        await Next(top, "dimension_set on a part two levels down");

        // The part changed outside the server: its own next call warns.
        await TestHooks.SetDimensionRawAsync(S, cube.Doc, "D1@Boss-Extrude1", 20, asUser: true);
        var outside = (await fm.RebuildAsync(cube.Doc)).Warnings ?? [];
        Assert.Contains(outside, x => x.Contains(Outside));
    }

    [Fact]
    public async Task Moves_and_rebuilds_in_a_limit_mate_configuration_of_a_subassembly_open_beside_its_parent_keep_the_connection()
    {
        // S109: in a limit-mate configuration of a subassembly open beside its parent, two asm_component_move calls with a
        // doc_rebuild after each, then asm_component_list failed NOT_CONNECTED "running but can't be reached over COM", with
        // SOLIDWORKS responding. Not reproduced on 2023 SP3 with SOLIDWORKS started from its exe (2026-11-22); kept as the
        // guard of that sequence, each step's time and the dialogs up after it in the message.
        var a = await CubeAsync("s109A");
        var b = await CubeAsync("s109B");
        var c = await CubeAsync("s109C");
        string sub = await NewAssemblyAsync("s109_sub");
        string na = (await InsertAsync(sub, a.Path, [-30, 0, 0])).Component.Name;
        string nb = (await InsertAsync(sub, b.Path, [60, 5, 0])).Component.Name;
        await new PropertiesService(S).ConfigAddAsync(sub, "Limit", activate: true);
        var lim = await MateQ(new() { Doc = sub, Type = "distance", A = Face(na, 10, 0, 0), B = Face(nb, -10, 0, 0), DistanceMm = 30, MinMm = 20, MaxMm = 72.5 });
        string dim = lim.Mate.Dimension ?? throw new Xunit.Sdk.XunitException("the limit mate names no dimension");
        var fm = new FeatureManagementService(S);
        await fm.DimensionToleranceSetAsync(sub, [new ToleranceRequest { Name = dim, Type = "limit", Upper = 42.5, Lower = -15 }]); // 15..72.5
        await fm.DimensionSetAsync(sub, [new DimensionValue { Name = dim, Value = 15 }]);
        string subPath = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s109_sub_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        string top = await NewAssemblyAsync("s109_top");
        string ns = (await InsertAsync(top, subPath, [0, 0, 0])).Component.Name;
        string nc = (await InsertAsync(top, c.Path, [0, 0, 80])).Component.Name;
        await Mate(top, "coincident", Plane(ns, "right"), Plane(nc, "right")); // a mate in the parent too

        var log = new List<string>();
        async Task Step(string what, Func<Task> call)
        {
            var t = System.Diagnostics.Stopwatch.StartNew();
            string outcome = "ok";
            try { await call(); }
            catch (SwException ex) { outcome = ex.ToAgentText(); }
            var dialogs = S.ListDialogs();
            log.Add($"{what}: {outcome}, {t.Elapsed.TotalSeconds:F1} s, attached {S.IsAttached}, pid {S.ProcessId}, " +
                    $"dialogs [{string.Join("; ", dialogs.Select(d => d.Describe()))}]");
            Assert.True(outcome == "ok" && dialogs.Count == 0, string.Join(" || ", log));
        }

        // In the subassembly (open beside its parent, its limit configuration active): move, rebuild, move, rebuild, list.
        await Step("move sub +10", () => Move(new() { Doc = sub, Component = nb, TranslateMm = [10, 0, 0] }));
        await Step("rebuild sub", () => fm.RebuildAsync(sub));
        await Step("move sub -5", () => Move(new() { Doc = sub, Component = nb, TranslateMm = [-5, 0, 5] }));
        await Step("rebuild sub (force)", () => fm.RebuildAsync(sub, force: true));
        await Step("list sub", () => Asm.ComponentListAsync(sub, false, 100, 0));
        // In the parent: its other component moved, rebuilt, listed through every level; the subassembly listed again.
        await Step("move parent's part", () => Move(new() { Doc = top, Component = nc, TranslateMm = [0, 10, 0] }));
        await Step("rebuild parent", () => fm.RebuildAsync(top));
        await Step("move parent's part again", () => Move(new() { Doc = top, Component = nc, TranslateMm = [0, 0, 5] }));
        await Step("rebuild parent (force)", () => fm.RebuildAsync(top, force: true));
        await Step("list parent", () => Asm.ComponentListAsync(top, true, 100, 0));
        await Step("list sub again", () => Asm.ComponentListAsync(sub, false, 100, 0));
    }

    [Fact]
    public async Task An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user()
    {
        // S81 (1): the user's assembly open, its parts (loaded only by it) adopted, edited and saved by this server, the
        // assembly then adopted with doc_activate allowEdit: equation_set and doc_save on it each warned "'…' was modified
        // outside this server since its last change (by the user?)", though the only changes were the server's own. Not
        // reproduced on 2023 SP3 (2026-11-22): the assembly's update stamp does not move when its parts change or are saved,
        // here or in the variants of the probe in S81. Kept as the guard of that path; the stamps are in the message.
        const string Outside = "modified outside this server";
        var cube = await CubeAsync("adopt");
        var cube2 = await CubeAsync("adopt2");
        string mine = await NewAssemblyAsync("adopt_asm");
        string n1 = (await InsertAsync(mine, cube.Path, [0, 0, 0])).Component.Name;
        string n2 = (await InsertAsync(mine, cube2.Path, [0, 0, 50])).Component.Name;
        await Mate(mine, "coincident", Face(n1, 0, 0, 10), Face(n2, 0, 0, -10));
        string asmPath = (await Docs.SaveAsync(mine, "as", Path.Combine(_dir, $"adopt_asm_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(mine, save: false, discard: true);
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);
        await Docs.CloseAsync(cube2.Doc, save: false, discard: true);

        string title = await TestHooks.OpenRawAsync(S, asmPath); // the user's assembly, its parts loaded only by it
        var partTitles = new List<string>();
        try
        {
            var probe = new List<string>();
            async Task<IReadOnlyList<string>> Stamp(string at, IReadOnlyList<string>? w)
            {
                var (now, seen) = await TestHooks.UpdateStampAsync(S, title);
                probe.Add($"{at}: {now} (seen {seen?.ToString() ?? "none"})");
                return w ?? [];
            }
            var listed = (await Docs.ListAsync()).Documents;
            var fm = new FeatureManagementService(S);
            var handles = new List<string>();
            foreach (var path in new[] { cube.Path, cube2.Path })
            {
                var row = listed.Single(d => string.Equals(d.Path, path, StringComparison.OrdinalIgnoreCase));
                handles.Add(row.Handle);
                partTitles.Add(row.Title);
                Assert.Equal("foreign", row.Access);
                Assert.Equal("adopted", (await Docs.ActivateAsync(row.Handle, allowEdit: true)).Document.Access);
                await Stamp($"{row.Handle} dimension_set", (await fm.DimensionSetAsync(row.Handle, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 30 }])).Warnings);
                await Stamp($"{row.Handle} saved", (await Docs.SaveAsync(row.Handle, "inPlace", null, overwrite: false)).Warnings);
            }
            Assert.Equal("adopted", (await Docs.ActivateAsync(title, allowEdit: true)).Document.Access);
            await Stamp("adopted", null);

            var props = new PropertiesService(S);
            var eq = await Stamp("equation_set", (await props.EquationSetAsync(title, "\"adoptW\"", "12")).Warnings);
            var eq2 = await Stamp("equation_set", (await props.EquationSetAsync(title, "\"adoptW\"", "13")).Warnings);
            var save = await Stamp("doc_save", (await Docs.SaveAsync(title, "inPlace", null, overwrite: false)).Warnings);
            foreach (var (step, w) in new[] { ("equation_set", eq), ("a second equation_set", eq2), ("doc_save", save) })
                Assert.False(w.Any(x => x.Contains(Outside)), $"{step}: {string.Join(" | ", w)} || {string.Join("; ", probe)}");

            // A change made outside the server still warns.
            await TestHooks.SetDimensionRawAsync(S, handles[0], "D1@Boss-Extrude1", 25, asUser: true);
            var after = (await fm.RebuildAsync(handles[0])).Warnings ?? [];
            Assert.Contains(after, x => x.Contains(Outside));
        }
        finally
        {
            // The assembly first; the parts adopted got windows of their own and stay open after it.
            await TestHooks.CloseRawAsync(S, title);
            foreach (var t in partTitles) await TestHooks.CloseRawAsync(S, t);
        }
    }

    [Fact]
    public async Task A_save_after_the_servers_own_reads_and_configuration_switch_does_not_read_as_the_users_change()
    {
        // S81: doc_save (or the next write) after this server's own asm_interference, view_screenshot, config_activate or
        // vba_run warned "'…' was modified outside this server since its last change (by the user?)": the stamp went on
        // record after a write only, so a read that moved it left the old one there. A change outside the server still warns.
        const string Outside = "modified outside this server";
        var a = await CubeAsync("s81A");
        var b = await CubeAsync("s81B");
        string asm = await NewAssemblyAsync("s81_asm");
        await InsertAsync(asm, a.Path, [0, 0, 0]);
        await InsertAsync(asm, b.Path, [10, 0, 0]); // overlapping: the check has an interference to show
        string first = (await new PropertiesService(S).ConfigAddAsync(asm, "S81", activate: false)).Active;
        await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"s81_asm_{_tag}.sldasm"), overwrite: false);

        var log = new List<string>();
        var bad = new List<string>();
        async Task Stamp(string at)
        {
            var (now, seen) = await TestHooks.UpdateStampAsync(S, asm);
            log.Add($"{at}: {now} (seen {seen?.ToString() ?? "none"})");
        }
        async Task SaveAfter(string step, Func<Task> call)
        {
            await Stamp($"before {step}");
            await call();
            await Stamp($"after {step}");
            var w = (await Docs.SaveAsync(asm, "inPlace", null, overwrite: false)).Warnings ?? [];
            if (w.Any(x => x.Contains(Outside))) bad.Add($"doc_save after {step}: {string.Join(" | ", w)}");
            await Stamp($"saved after {step}");
        }

        var fm = new FeatureManagementService(S);
        var props = new PropertiesService(S);
        await SaveAfter("asm_interference", () => Asm.InterferenceAsync(asm));
        await SaveAfter("view_screenshot", () => new ViewService(S).ScreenshotAsync(asm, "iso", true, "shaded_edges", true, true, 400, null, false));
        await SaveAfter("config_activate", () => props.ConfigActivateAsync(asm, "S81"));
        await SaveAfter("config_activate back", () => props.ConfigActivateAsync(asm, first));
        await SaveAfter("a forced rebuild", () => fm.RebuildAsync(asm, force: true));
        Assert.True(bad.Count == 0, $"{string.Join(" || ", bad)} || stamps: {string.Join("; ", log)}");

        // A change made outside the server, then a read: the next write still warns.
        await TestHooks.SetDimensionRawAsync(S, a.Doc, "D1@Boss-Extrude1", 25, asUser: true);
        await Asm.InterferenceAsync(asm);
        var after = (await fm.RebuildAsync(a.Doc)).Warnings ?? [];
        Assert.Contains(after, x => x.Contains(Outside));
    }

    [Fact]
    public async Task A_save_flag_set_only_by_asm_interference_or_by_the_opening_is_named_until_a_change()
    {
        // S251, probed 2026-12-20: SOLIDWORKS marks an assembly changed when its interference check ends (Done), and an
        // assembly opened with a component file missing reads dirty at once; doc_list, sw_status and doc_close said "dirty"
        // and nothing more, so a check could not tell its own reads from a change. The flag itself is left as it is.
        var a = await CubeAsync("s251A");
        var b = await CubeAsync("s251B");
        await Docs.CloseAsync(a.Doc, false, false);
        await Docs.CloseAsync(b.Doc, false, false);
        string asm = await NewAssemblyAsync("s251_asm");
        string ca = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string cb = (await InsertAsync(asm, b.Path, [10, 0, 0], fixedState: false)).Component.Name;
        string mateDim = (await Mate(asm, "distance", Plane(ca, "right"), Plane(cb, "right"), 10)).Mate.Dimension!;
        string asmPath = Path.Combine(_dir, $"s251_asm_{_tag}.sldasm");
        await Docs.SaveAsync(asm, "as", asmPath, overwrite: false);
        async Task<DocInfo> Listed() => (await Docs.ListAsync()).Documents.Single(d => d.Handle == asm);
        Assert.False((await Listed()).Dirty);

        await Asm.InterferenceAsync(asm);
        var l = await Listed();
        Assert.True(l.Dirty);
        Assert.True(l.DirtyOnlyFrom?.Contains("asm_interference") == true, $"doc_list: dirty {l.Dirty}, dirtyOnlyFrom '{l.DirtyOnlyFrom}'");
        var st = (await new SessionService(S).StatusAsync()).Documents!.Single(d => d.Handle == asm);
        Assert.Contains("asm_interference", st.DirtyOnlyFrom ?? "");
        var refused = await Assert.ThrowsAsync<SwException>(() => Docs.CloseAsync(asm, false, false));
        Assert.Equal(ErrorCodes.Dirty, refused.Code);
        Assert.Contains("asm_interference", refused.Message);
        await Asm.InterferenceAsync(asm); // a second read keeps it
        Assert.Contains("asm_interference", (await Listed()).DirtyOnlyFrom ?? "");

        // The server's own change drops it; so does a change outside the server after the read.
        await Set(new AsmComponentSetRequest { Doc = asm, Component = cb, Fixed = true });
        l = await Listed();
        Assert.True(l.Dirty);
        Assert.Null(l.DirtyOnlyFrom);
        await Docs.SaveAsync(asm, "inPlace", null, overwrite: false);
        await Asm.InterferenceAsync(asm);
        await TestHooks.SetDimensionRawAsync(S, asm, mateDim, 15, asUser: true);
        l = await Listed();
        Assert.True(l.Dirty);
        Assert.Null(l.DirtyOnlyFrom);

        // The opening: a component's file missing.
        await Docs.SaveAsync(asm, "inPlace", null, overwrite: false);
        await Docs.CloseAsync(asm, false, false);
        File.Move(b.Path, b.Path + ".moved");
        var o = await new OpenService(S).OpenAsync(asmPath, true, null);
        _asms.Add(o.Document.Handle);
        Assert.True(o.Document.Dirty);
        Assert.Contains("doc_open", o.Document.DirtyOnlyFrom ?? "");
        var closed = await Docs.CloseAsync(o.Document.Handle, false, false);
        Assert.Contains("doc_open", closed.Message);
    }

    [Fact]
    public async Task Dimension_set_through_an_assembly_names_the_component_the_volume_and_the_part_it_changed()
    {
        // S49: a component's dimension set through its assembly came back as 'D1@Boss-Extrude1', without the component (two
        // components holding one could not be told apart), with no volume change, and nothing said that the part's own
        // document had changed and was not saved.
        var a = await CubeAsync("dimA");
        var b = await CubeAsync("dimB");
        string asm = await NewAssemblyAsync("dim_asm");
        string ca = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string cb = (await InsertAsync(asm, b.Path, [100, 0, 0])).Component.Name;
        string na = $"D1@Boss-Extrude1@{ca}", nb = $"D1@Boss-Extrude1@{cb}";

        var r = await new FeatureManagementService(S).DimensionSetAsync(asm,
            [new DimensionValue { Name = na, Value = 30 }, new DimensionValue { Name = nb, Value = 25 }]);
        Assert.Equal([na, nb], r.Changes.Select(c => c.Name).ToArray());
        Assert.Equal([20.0, 20.0], r.Changes.Select(c => c.Previous).ToArray());
        Assert.Equal([30.0, 25.0], r.Changes.Select(c => c.Value).ToArray());
        Assert.NotNull(r.VolumeDeltaMm3);
        Assert.Equal(20 * 20 * 10 + 20 * 20 * 5, r.VolumeDeltaMm3!.Value, V); // 4 000 + 2 000 mm³
        var w = r.Warnings ?? [];
        foreach (var part in new[] { a, b })
            Assert.True(w.Any(x => x.Contains(part.Name, StringComparison.OrdinalIgnoreCase) && x.Contains("not saved")),
                $"no line names {part.Name}: {string.Join(" | ", w)}");
        // The assembly's own documents are named, not the assembly itself.
        Assert.DoesNotContain(w, x => x.Contains("dim_asm", StringComparison.OrdinalIgnoreCase) && x.Contains("not saved"));
    }

    [Fact]
    public async Task Dimension_list_on_an_assembly_lists_the_components_dimensions_by_the_names_dimension_set_takes()
    {
        // S115: dimension_list on an assembly answered an empty list, though dimension_set sets a component's dimension from there
        // by 'D1@<feature>@<component>'. It now lists each part component's dimensions by those names, beside the assembly's own
        // (a mate's), capped by limit with the rest counted.
        var a = await CubeAsync("dlistA");
        var b = await CubeAsync("dlistB", 30);
        string asm = await NewAssemblyAsync("dlist_asm");
        string ca = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string cb = (await InsertAsync(asm, b.Path, [100, 0, 0])).Component.Name;
        string mateDim = (await Mate(asm, "distance", Plane(ca, "right"), Plane(cb, "right"), 50)).Mate.Dimension!;
        var fm = new FeatureManagementService(S);

        var r = await fm.DimensionListAsync(asm);
        string na = $"D1@Boss-Extrude1@{ca}", nb = $"D1@Boss-Extrude1@{cb}";
        Assert.Equal(20, r.Dimensions.Single(x => x.Name == na).Value, 1e-6);
        Assert.Equal(30, r.Dimensions.Single(x => x.Name == nb).Value, 1e-6);
        Assert.Contains(r.Dimensions, x => x.Name == mateDim); // the assembly's own
        Assert.Equal(r.Dimensions.Count, r.Total);

        // A listed name is the one dimension_set takes.
        var set = await fm.DimensionSetAsync(asm, [new DimensionValue { Name = nb, Value = 35 }]);
        Assert.Equal(35, set.Changes.Single().Value, 1e-6);

        // Capped: the rest is counted.
        var one = await fm.DimensionListAsync(asm, limit: 1);
        Assert.Single(one.Dimensions);
        Assert.Equal(r.Total, one.Total);
        Assert.True(one.Truncated);
    }

    [Fact]
    public async Task Feature_delete_of_a_mate_is_as_the_dry_run_says_and_one_undo_step()
    {
        // S215: the delete is recorded as one undo step and read back from the tree, in an assembly too.
        var a = await CubeAsync("delMateA");
        var b = await CubeAsync("delMateB");
        string asm = await NewAssemblyAsync("del_mate_asm");
        string ca = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string cb = (await InsertAsync(asm, b.Path, [60, 0, 0])).Component.Name;
        string mate = (await Mate(asm, "parallel", Plane(ca, "top"), Plane(cb, "top"))).Mate.Name;
        var fm = new FeatureManagementService(S);
        var dry = await fm.DeleteAsync(asm, [mate], dryRun: true);
        var r = await fm.DeleteAsync(asm, [mate]);
        Assert.Equal(mate, Assert.Single(r.Removed).Name);
        Assert.Equal(dry.Removed.Select(x => (x.Name, x.Why)), r.Removed.Select(x => (x.Name, x.Why)));
        Assert.Null(r.Warnings);
        Assert.Equal([mate], (await fm.UndoAsync(asm, 1)).Restored ?? []);
    }

    [Fact]
    public async Task Undo_in_an_assembly_names_a_mate_unsuppressed_and_refuses_after_a_components_dimension()
    {
        // S114 (b): a component's dimension set from the assembly leaves no undo step the assembly's undo reaches; doc_undo
        // answered VERIFY_FAILED "Nothing changed" with the length kept. (c): the undone suppress of a mate named nothing.
        var a = await CubeAsync("undoA");
        var b = await CubeAsync("undoB");
        string asm = await NewAssemblyAsync("undo_asm");
        string ca = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string cb = (await InsertAsync(asm, b.Path, [60, 0, 0])).Component.Name;
        string mate = (await Mate(asm, "parallel", Plane(ca, "top"), Plane(cb, "top"))).Mate.Name;
        var fm = new FeatureManagementService(S);

        await fm.SuppressAsync(asm, [mate], true);
        var r = await fm.UndoAsync(asm, 1);
        Assert.Equal([mate], r.Unsuppressed ?? []);

        string dim = $"D1@Boss-Extrude1@{ca}";
        await fm.DimensionSetAsync(asm, [new DimensionValue { Name = dim, Value = 30 }]);
        var ex = await Assert.ThrowsAsync<SwException>(() => fm.UndoAsync(asm, 1));
        Assert.True(ex.Code == ErrorCodes.NotSupported, ex.ToAgentText());
        Assert.Contains("dimension_set", ex.Message);
        var dims = await fm.DimensionListAsync(a.Doc);
        Assert.Equal(30, dims.Dimensions.Single(x => x.Name == "D1@Boss-Extrude1").Value, 1e-6);
    }

    [Fact]
    public async Task Dimension_set_through_an_assembly_names_a_part_not_listed_yet_by_its_handle_and_access()
    {
        // S49: in a new assembly of parts the server had not listed (closed, then loaded by the assembly), the line naming the
        // part changed read "'<part>.SLDPRT', a component's own document.", without a handle or access. The line now always
        // reads "'<title>' (<handle>, <access>)", the part registered first, as doc_list then has them.
        var cube = await CubeAsync("unlisted");
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);
        string asm = await NewAssemblyAsync("unlisted_asm");
        string comp = (await InsertAsync(asm, cube.Path, [0, 0, 0])).Component.Name;

        var r = await new FeatureManagementService(S).DimensionSetAsync(asm,
            [new DimensionValue { Name = $"D1@Boss-Extrude1@{comp}", Value = 30 }]);
        var w = r.Warnings ?? [];
        string line = w.FirstOrDefault(x => x.Contains(cube.Name, StringComparison.OrdinalIgnoreCase) && x.Contains("not saved"))
            ?? throw new Xunit.Sdk.XunitException($"no line names {cube.Name}: {string.Join(" | ", w)}");
        var m = System.Text.RegularExpressions.Regex.Match(line, @"'([^']+)' \((D\d+), (owned|adopted|foreign)\)");
        Assert.True(m.Success, $"no handle and access: {line}");

        // The handle and the access are the ones doc_list gives that part.
        var listed = (await Docs.ListAsync()).Documents.FirstOrDefault(d => d.Handle == m.Groups[2].Value);
        Assert.True(listed is not null, $"doc_list has no {m.Groups[2].Value}: {line}");
        Assert.Equal(m.Groups[1].Value, listed!.Title);
        Assert.Equal(m.Groups[3].Value, listed.Access);
        Assert.True(listed.Dirty);
    }

    [Fact]
    public async Task Dimension_set_on_a_mate_angle_an_equation_drives_names_the_equation_and_its_variable()
    {
        // S74: an angle mate's dimension driven by an equation was refused as "a driven (reference) dimension: it reports a
        // value but doesn't control the geometry". It drives, through the equation: the refusal names that equation and the
        // variable it uses, with equation_set, and nothing changes.
        var a = await CubeAsync("eqangA");
        var b = await CubeAsync("eqangB");
        string asm = await NewAssemblyAsync("eqang_asm");
        string na = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string nb = (await InsertAsync(asm, b.Path, [60, 0, 0])).Component.Name;
        await Mate(asm, "parallel", Plane(na, "top"), Plane(nb, "top"));
        string mate = (await Mate(asm, "angle", Plane(na, "front"), Plane(nb, "front"), angleDeg: 30)).Mate.Name;
        var fm = new FeatureManagementService(S);
        var dim = Assert.Single((await fm.DimensionListAsync(asm, mate)).Dimensions);
        Assert.Equal("deg", dim.Unit);
        await new PropertiesService(S).EquationSetManyAsync(asm,
            [new EquationInput { Lhs = "TILT", Expression = "40" }, new EquationInput { Lhs = dim.Name, Expression = "\"TILT\"" }]);
        Assert.Equal(40, Assert.Single((await fm.DimensionListAsync(asm, mate)).Dimensions).Value, 1e-6);

        var ex = await Assert.ThrowsAsync<SwException>(() => fm.DimensionSetAsync(asm, [new DimensionValue { Name = dim.Name, Value = 50 }]));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.DoesNotContain("reference", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("equation", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"TILT\"", ex.Message);
        Assert.Contains("equation_set", ex.Hint ?? "");
        Assert.Contains("TILT", ex.Hint ?? "");
        Assert.Equal(40, Assert.Single((await fm.DimensionListAsync(asm, mate)).Dimensions).Value, 1e-6); // nothing changed
    }

    [Fact]
    public async Task A_part_the_server_owned_comes_back_owned_when_its_owned_assembly_loads_it()
    {
        // S62 (d): a part the server had saved and closed, loaded again by an assembly doc_open opened, read 'foreign' ("the
        // user's document") on doc_open, and equation_set on it failed NOT_OWNED. A part the user opened stays foreign.
        var cube = await CubeAsync("owned");
        string asm = await NewAssemblyAsync("owned_asm");
        await InsertAsync(asm, cube.Path, [0, 0, 0]);
        string asmPath = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"owned_asm_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(asm, save: false, discard: true);
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);

        var open = new OpenService(S);
        var reopened = await open.OpenAsync(asmPath, false, null);
        _asms.Add(reopened.Document.Handle);
        Assert.Equal("owned", reopened.Document.Access);
        var part = await open.OpenAsync(cube.Path, false, null);
        Assert.True(part.Document.Access == "owned", $"{part.Document.Access}: {part.Message}");
        // A write on it goes through (dimension_set binds as a write, as equation_set does).
        await new FeatureManagementService(S).DimensionSetAsync(part.Document.Handle, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 24 }]);
        // The assembly first: SOLIDWORKS keeps a part an open assembly holds.
        await Docs.CloseAsync(reopened.Document.Handle, save: false, discard: true);
        if ((await TestHooks.OpenTitlesAsync(S)).Contains(part.Document.Title))
            await Docs.CloseAsync(part.Document.Handle, save: false, discard: true);
        Assert.DoesNotContain(part.Document.Title, await TestHooks.OpenTitlesAsync(S));

        // Opened by the user before the server's assembly loads it: the user's, as before.
        string title = await TestHooks.OpenRawAsync(S, cube.Path);
        try
        {
            var again = await open.OpenAsync(asmPath, false, null);
            _asms.Add(again.Document.Handle);
            var users = await open.OpenAsync(cube.Path, false, null);
            Assert.Equal("foreign", users.Document.Access);
            await Docs.CloseAsync(again.Document.Handle, save: false, discard: true);
        }
        finally
        {
            await TestHooks.CloseRawAsync(S, title);
        }
    }

    /// <summary>S306: a file a cube was copied to; by the server (doc_save copy) or, <paramref name="users"/>, with no record of it.</summary>
    private async Task<string> CopyOfAsync(PartFile part, string name, bool users = false)
    {
        string path = Path.Combine(_dir, $"{name}_{_tag}.sldprt");
        if (users) await TestHooks.SaveCopyRawAsync(S, part.Doc, path);
        else path = (await Docs.SaveAsync(part.Doc, "copy", path, overwrite: false)).SavedTo!;
        return path;
    }

    private async Task<DocInfo?> LoadedAsync(string path) =>
        (await Docs.ListAsync()).Documents.SingleOrDefault(d => string.Equals(d.Path, path, StringComparison.OrdinalIgnoreCase));

    private Task DepthAsync(string doc, double mm) =>
        new FeatureManagementService(S).DimensionSetAsync(doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = mm }]);

    /// <summary>Closes the assembly, then the parts at <paramref name="files"/> still open (through the raw API: whoever's they are).</summary>
    private async Task CloseWithPartsAsync(string asm, params string[] files)
    {
        try { await Docs.CloseAsync(asm, save: false, discard: true); }
        catch (SwException) { /* closed by the test */ }
        foreach (string f in files)
            if (await LoadedAsync(f) is { } d) await TestHooks.CloseRawAsync(S, d.Title);
    }

    [Fact]
    public async Task A_part_an_open_drawing_uses_is_not_closed_and_the_drawing_is_named()
    {
        // S137: doc_close {discard:true} was VERIFY_FAILED "still open after CloseDoc" with a dialog's hint and no dialog;
        // CloseDoc had discarded nothing, only taken the part's window and save flag.
        var cube = await CubeAsync("s137d");
        var dr = await Docs.NewAsync("drawing", "mmgs", null, $"s137drw_{_tag}");
        _asms.Add(dr.Document.Handle);
        await new DrawingService(S).ViewsStandardAsync(cube.Path, ["front"], null, dr.Document.Handle);
        await DepthAsync(cube.Doc, 24);
        var ex = await Assert.ThrowsAsync<SwException>(() => Docs.CloseAsync(cube.Doc, save: false, discard: true));
        Assert.Contains("the drawing '", ex.Message);
        Assert.Contains($"s137drw_{_tag}", ex.Message);
        Assert.Contains("Nothing was saved or discarded", ex.Message);
        Assert.DoesNotContain("dialog", ex.Hint ?? "");
        Assert.True((await LoadedAsync(cube.Path))!.Dirty);
        await Docs.CloseAsync(dr.Document.Handle, save: false, discard: true);
        Assert.True((await Docs.CloseAsync(cube.Doc, save: false, discard: true)).DiscardedChanges);
        Assert.Null(await LoadedAsync(cube.Path));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_part_an_open_assembly_loads_is_not_closed_saved_or_discarded(bool save)
    {
        var cube = await CubeAsync("s137a");
        string asm = await NewAssemblyAsync("s137asm");
        await InsertAsync(asm, cube.Path, [0, 0, 0]);
        await DepthAsync(cube.Doc, 24);
        var was = File.GetLastWriteTimeUtc(cube.Path);
        var ex = await Assert.ThrowsAsync<SwException>(() => Docs.CloseAsync(cube.Doc, save, discard: !save));
        Assert.Contains($"the assembly 's137asm_{_tag}", ex.Message);
        Assert.Contains("Nothing was saved or discarded", ex.Message);
        Assert.DoesNotContain("dialog", ex.Hint ?? "");
        Assert.Equal(was, File.GetLastWriteTimeUtc(cube.Path));
        Assert.True((await LoadedAsync(cube.Path))!.Dirty);
    }

    [Fact]
    public async Task A_nested_part_s_close_names_the_open_assembly_and_not_the_subassembly_on_the_way()
    {
        var cube = await CubeAsync("s137n");
        string sub = await NewAssemblyAsync("s137sub");
        await InsertAsync(sub, cube.Path, [0, 0, 0]);
        string subFile = (await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s137sub_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        string top = await NewAssemblyAsync("s137top");
        await InsertAsync(top, subFile, [0, 0, 0]);
        string topFile = (await Docs.SaveAsync(top, "as", Path.Combine(_dir, $"s137top_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(top, save: false, discard: true);
        foreach (string f in new[] { subFile, cube.Path })
            if (await LoadedAsync(f) is { } d) await Docs.CloseAsync(d.Handle, save: false, discard: true);
        top = (await new OpenService(S).OpenAsync(topFile, false, null)).Document.Handle;
        _asms.Add(top);
        foreach (string f in new[] { cube.Path, subFile })
        {
            string handle = (await LoadedAsync(f))!.Handle;
            var ex = await Assert.ThrowsAsync<SwException>(() => Docs.CloseAsync(handle, save: false, discard: true));
            Assert.Contains($"s137top_{_tag}", ex.Message);
            Assert.DoesNotContain("the assembly 's137sub", ex.Message);
            Assert.Contains("closes with", ex.Hint ?? "");
        }
    }

    [Fact]
    public async Task Activate_with_allowEdit_on_a_read_only_document_says_it_does_not_apply()
    {
        // S138: "Active and targeted.", access readOnly, and no word.
        var cube = await CubeAsync("s138");
        string copy = await CopyOfAsync(cube, "s138copy");
        var ro = (await new OpenService(S).OpenAsync(copy, readOnly: true, null)).Document;
        _asms.Add(ro.Handle);
        var r = await Docs.ActivateAsync(ro.Handle, allowEdit: true);
        Assert.Equal("readOnly", r.Document.Access);
        Assert.Contains(r.Warnings ?? [], w => w.Contains("allowEdit does not apply") && w.Contains("without readOnly"));
    }

    [Fact]
    public async Task Open_readOnly_of_a_part_an_assembly_loaded_says_it_was_not_applied_and_whose_it_is()
    {
        // S138, met again 2026-12-15: of a foreign one nothing said readOnly was not applied.
        var cube = await CubeAsync("s138l");
        string users = await CopyOfAsync(cube, "s138users", users: true);
        string own = await CopyOfAsync(cube, "s138own");
        string asm = await NewAssemblyAsync("s138asm");
        try
        {
            await InsertAsync(asm, users, [0, 0, 0]);
            await InsertAsync(asm, own, [40, 0, 0]);
            var theirs = await new OpenService(S).OpenAsync(users, readOnly: true, null);
            Assert.Equal("foreign", theirs.Document.Access);
            Assert.Contains("the user's document", theirs.Message);
            Assert.Contains(theirs.Warnings ?? [], w => w.Contains("readOnly was not applied"));
            var mine = await new OpenService(S).OpenAsync(own, readOnly: true, null);
            Assert.Equal("owned", mine.Document.Access);
            Assert.Contains(mine.Warnings ?? [], w => w.Contains("readOnly was not applied") && w.Contains("owned"));
        }
        finally { await CloseWithPartsAsync(asm, users, own); }
    }

    [Fact]
    public async Task A_copy_the_server_saved_is_the_server_s_when_an_assembly_loads_it()
    {
        // S306 (S187 f): a part file written by doc_save {mode:"copy"}, never open under that path, inserted into an assembly the
        // server made: doc_open of it said "already open in SOLIDWORKS (the user's document)", foreign, dimension_set NOT_OWNED.
        var cube = await CubeAsync("s306");
        string copy = await CopyOfAsync(cube, "s306copy");
        string asm = await NewAssemblyAsync("s306_asm");
        try
        {
            await InsertAsync(asm, copy, [0, 0, 0]);
            var open = new OpenService(S);
            var part = await open.OpenAsync(copy, false, null);
            Assert.True(part.Document.Access == "owned", $"{part.Document.Access}: {part.Message}");
            await DepthAsync(part.Document.Handle, 24);

            // Written again by the save of the assembly that holds it, and closed: still the file as the server left it.
            string asmPath = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"s306_asm_{_tag}.sldasm"), overwrite: false)).SavedTo!;
            await DepthAsync(part.Document.Handle, 22);
            await Docs.CloseAsync(asm, save: true, discard: false);
            if (await LoadedAsync(copy) is { } left) await Docs.CloseAsync(left.Handle, save: left.Dirty, discard: false);
            Assert.Null(await LoadedAsync(copy));
            asm = (await open.OpenAsync(asmPath, false, null)).Document.Handle;
            Assert.Equal("owned", (await LoadedAsync(copy))!.Access);
        }
        finally { await CloseWithPartsAsync(asm, copy); }
    }

    [Theory]
    [InlineData("a copy")]
    [InlineData("a document it closed")]
    public async Task A_file_of_the_server_s_that_someone_replaced_since_is_not_the_server_s(string how)
    {
        // S306, the refused side: another file put over the one the server wrote.
        var cube = await CubeAsync("s306r");
        string file, other = await CopyOfAsync(cube, "s306other", users: true);
        if (how == "a copy") file = await CopyOfAsync(cube, "s306repl");
        else
        {
            var own = await CubeAsync("s306own", 30);
            file = own.Path;
            await Docs.CloseAsync(own.Doc, save: false, discard: true);
        }
        File.Copy(other, file, overwrite: true);
        string asm = await NewAssemblyAsync("s306r_asm");
        try
        {
            await InsertAsync(asm, file, [0, 0, 0]);
            var r = await new OpenService(S).OpenAsync(file, false, null);
            Assert.True(r.Document.Access == "foreign", $"{r.Document.Access}: {r.Message}");
        }
        finally { await CloseWithPartsAsync(asm, file); }
    }

    [Fact]
    public async Task A_copy_the_server_saved_that_the_user_opened_is_the_user_s()
    {
        var cube = await CubeAsync("s306u");
        string copy = await CopyOfAsync(cube, "s306users");
        string asm = await NewAssemblyAsync("s306u_asm");
        try
        {
            await TestHooks.OpenRawAsync(S, copy);
            await InsertAsync(asm, copy, [0, 0, 0]);
            var r = await new OpenService(S).OpenAsync(copy, false, null);
            Assert.True(r.Document.Access == "foreign", $"{r.Document.Access}: {r.Message}");
        }
        finally { await CloseWithPartsAsync(asm, copy); }
    }

    /// <summary>S306: the user's part, loaded only by an assembly of the server's, then adopted, as S187 (f) met it.</summary>
    private async Task<(string Asm, string Part, string File)> AdoptedAsync(string name, Func<string, Task>? beforeAdopting = null)
    {
        var cube = await CubeAsync(name);
        string file = await CopyOfAsync(cube, $"{name}users", users: true);
        string asm = await NewAssemblyAsync($"{name}_asm");
        await InsertAsync(asm, file, [0, 0, 0]);
        await new FeatureManagementService(S).RebuildAsync(asm, force: true);
        var part = (await new OpenService(S).OpenAsync(file, false, null)).Document;
        Assert.Equal("foreign", part.Access);
        if (beforeAdopting is not null) await beforeAdopting(part.Handle);
        Assert.Equal("adopted", (await Docs.ActivateAsync(part.Handle, allowEdit: true)).Document.Access);
        return (asm, part.Handle, file);
    }

    private async Task<string> DiscardRefusedAsync(string doc)
    {
        var ex = await Assert.ThrowsAsync<SwException>(() => Docs.CloseAsync(doc, save: false, discard: true));
        Assert.Equal(ErrorCodes.NotOwned, ex.Code);
        Assert.Contains("doc_save", ex.Hint ?? "");
        Assert.Contains((await Docs.ListAsync()).Documents, d => d.Handle == doc && d.Dirty);
        return ex.Message;
    }

    [Fact]
    public async Task An_adopted_part_the_server_s_assembly_loaded_is_closed_with_discard()
    {
        // S306 (S187 f): adopted with doc_activate {allowEdit:true} and changed by one dimension_set, the part could not be closed
        // without saving: doc_close {discard:true} was NOT_OWNED, "belongs to the user; the server never discards its changes".
        var (asm, part, file) = await AdoptedAsync("s306a");
        try
        {
            static (long, DateTime) Mark(string f) => (new FileInfo(f).Length, File.GetLastWriteTimeUtc(f));
            var was = Mark(file);
            await DepthAsync(part, 24);
            await new FeatureManagementService(S).RebuildAsync(asm, force: true); // it changes the part too
            await Docs.CloseAsync(asm, save: false, discard: true);
            var closed = await Docs.CloseAsync(part, save: false, discard: true);
            Assert.True(closed.DiscardedChanges);
            Assert.Null(await LoadedAsync(file));
            Assert.Equal(was, Mark(file));
            Assert.True(File.Exists(closed.BackupPath), $"no copy of what was dropped: {closed.BackupPath}");
        }
        finally { await CloseWithPartsAsync(asm, file); }
    }

    [Fact]
    public async Task An_adopted_part_the_user_changed_since_is_not_discarded_until_it_is_saved()
    {
        var (asm, part, file) = await AdoptedAsync("s306b");
        try
        {
            await DepthAsync(part, 24);
            await TestHooks.SetDimensionRawAsync(S, part, "D1@Boss-Extrude1", 25, asUser: true);
            await Docs.CloseAsync(asm, save: false, discard: true);
            Assert.Contains("did not make", await DiscardRefusedAsync(part));
            // Neither a write of the server's after it nor a doc_activate makes the user's change the server's.
            await DepthAsync(part, 26);
            await Docs.ActivateAsync(part, allowEdit: true);
            Assert.Contains("did not make", await DiscardRefusedAsync(part));
            // Nor a change by hand that leaves the update stamp as it was (a property, a colour, a name).
            await Docs.SaveAsync(part, "inPlace", null, overwrite: false);
            Assert.True(await TestHooks.SetSaveFlagRawAsync(S, (await LoadedAsync(file))!.Title));
            await DepthAsync(part, 27);
            Assert.Contains("did not make", await DiscardRefusedAsync(part));
            // Saved, nothing of the user's is unsaved any more: what the server changes after that is dropped.
            await Docs.SaveAsync(part, "inPlace", null, overwrite: false);
            await DepthAsync(part, 28);
            Assert.True((await Docs.CloseAsync(part, save: false, discard: true)).DiscardedChanges);
        }
        finally { await CloseWithPartsAsync(asm, file); }
    }

    [Fact]
    public async Task A_part_with_unsaved_changes_of_the_user_s_when_adopted_is_not_discarded()
    {
        var (asm, part, file) = await AdoptedAsync("s306c",
            h => TestHooks.SetDimensionRawAsync(S, h, "D1@Boss-Extrude1", 25, asUser: true));
        try
        {
            await DepthAsync(part, 24);
            await Docs.CloseAsync(asm, save: false, discard: true);
            Assert.Contains("did not make", await DiscardRefusedAsync(part));
        }
        finally { await CloseWithPartsAsync(asm, file); }
    }

    [Fact]
    public async Task An_adopted_part_the_user_had_open_is_not_discarded()
    {
        var cube = await CubeAsync("s306d");
        string file = await CopyOfAsync(cube, "s306dusers", users: true);
        string title = await TestHooks.OpenRawAsync(S, file);
        try
        {
            string part = (await Docs.ActivateAsync(title, allowEdit: true)).Document.Handle;
            await DepthAsync(part, 24);
            Assert.Contains("window", await DiscardRefusedAsync(part));
        }
        finally { await TestHooks.CloseRawAsync(S, title); }
    }

    // ------------------------------------------------------------------ doc_save {all} and {references}, doc_close's word (S187 c to e)

    private Task<SaveManyResult> SaveManyAsync(string? doc = null) => Docs.SaveManyAsync(doc, all: doc is null);

    private Task RebuiltAsync(string asm) => new FeatureManagementService(S).RebuildAsync(asm, force: true);

    private async Task<List<string>> DirtyFilesAsync() =>
        (await Docs.ListAsync("dirty")).Documents.Where(d => d.Dirty).Select(d => d.Path is null ? d.Title : Path.GetFileName(d.Path).ToLowerInvariant()).Order().ToList();

    private static (long, DateTime) MarkOf(string f) => (new FileInfo(f).Length, File.GetLastWriteTimeUtc(f));

    private static string Dump(object r) => System.Text.Json.JsonSerializer.Serialize(r);

    /// <summary>An assembly of the parts at <paramref name="files"/>, 40 mm apart, saved: its handle and file.</summary>
    private async Task<(string Doc, string Path)> SavedAssemblyAsync(string name, params string[] files)
    {
        string asm = await NewAssemblyAsync(name);
        for (int i = 0; i < files.Length; i++) await InsertAsync(asm, files[i], [40 * i, 0, 0]);
        return (asm, (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"{name}_{_tag}.sldasm"), overwrite: false)).SavedTo!);
    }

    [Fact]
    public async Task Save_all_writes_every_unsaved_document_of_the_server_s_and_none_of_the_user_s()
    {
        // S187 (d), (e): a forced rebuild left 37 documents unsaved, the user's and read-only ones too: 74 calls, or a macro.
        var a = await CubeAsync("s187a");
        var c = await CubeAsync("s187c");
        string users = await CopyOfAsync(a, "s187users", users: true), readOnly = await CopyOfAsync(a, "s187ro", users: true);
        string once = await CopyOfAsync(a, "s187once", users: true), adopted = await CopyOfAsync(a, "s187adopted", users: true);
        var open = new OpenService(S);
        await Docs.CloseAsync((await open.OpenAsync(once, false, null)).Document.Handle, save: false, discard: false);
        await open.OpenAsync(readOnly, true, null);
        var sub = await SavedAssemblyAsync("s187sub", c.Path);
        var asm = await SavedAssemblyAsync("s187asm", sub.Path, a.Path, users, readOnly, once, adopted);
        try
        {
            await Docs.ActivateAsync((await LoadedAsync(adopted))!.Handle, allowEdit: true);
            var dr = await Docs.NewAsync("drawing", "mmgs", null, $"s187drw_{_tag}");
            _asms.Add(dr.Document.Handle);
            await new DrawingService(S).ViewsStandardAsync(a.Path, ["front"], null, dr.Document.Handle);
            string drw = (await Docs.SaveAsync(dr.Document.Handle, "as", Path.Combine(_dir, $"s187drw_{_tag}.slddrw"), overwrite: false)).SavedTo!;
            string fresh = await NewPartAsync("s187new");
            await Sk.StartAsync(fresh, new EntityRef { Name = "front" }, false);
            await Sk.AddAsync(fresh, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 5 }]);
            await Sk.FinishAsync(fresh);
            await DepthAsync(a.Doc, 24);
            await RebuiltAsync(asm.Doc);
            await TestHooks.SetSaveFlagRawAsync(S, (await LoadedAsync(drw))!.Title);
            Assert.Equal("owned", (await LoadedAsync(once))!.Access); // S62 (d): the user's file, once opened by the server
            string[] theirs = [users, readOnly, once, adopted], ours = [a.Path, c.Path, sub.Path, asm.Path, drw];
            var dirty = await DirtyFilesAsync();
            foreach (string f in theirs.Concat(ours)) Assert.Contains(Path.GetFileName(f).ToLowerInvariant(), dirty);
            var was = theirs.Concat(ours).ToDictionary(f => f, MarkOf);
            var at = await Docs.ListAsync();

            var r = await SaveManyAsync();
            string dump = Dump(r);
            Assert.All(theirs, f => Assert.True(was[f] == MarkOf(f), $"{f} was written: {dump}"));
            Assert.All(ours, f => Assert.True(was[f] != MarkOf(f), $"{f} was not written: {dump}"));
            dirty = await DirtyFilesAsync();
            Assert.All(ours, f => Assert.DoesNotContain(Path.GetFileName(f).ToLowerInvariant(), dirty));
            Assert.True(r is { Saved: 5, Failed: null, StillDirty: null }, dump);
            var times = ours.Select(f => MarkOf(f).Item2).ToList();
            Assert.True(times[0] <= times[2] && times[1] <= times[2] && times[2] <= times[3] && times[3] <= times[4], $"order: {string.Join(", ", times.Select(t => t.ToString("ss.fff")))}");
            foreach (var (file, why) in new[] { (users, "foreign"), (readOnly, "read-only"), (once, "never wrote"), (adopted, "adopted") })
            {
                var g = Assert.Single(r.Skipped!, g => g.Why.Contains(why, StringComparison.Ordinal));
                Assert.Contains(Path.GetFileName(file), Assert.Single(g.Documents), StringComparison.OrdinalIgnoreCase);
            }
            Assert.Contains("s187new", Assert.Single(Assert.Single(r.Skipped!, g => g.Why.Contains("mode 'as'", StringComparison.Ordinal)).Documents), StringComparison.Ordinal);
            Assert.Equal(5, r.Skipped!.Count);
            var now = await Docs.ListAsync();
            Assert.Equal((at.Active, at.Target), (now.Active, now.Target));

            // The part that only S62 (d) makes the server's is saved once the call names it.
            await Docs.SaveAsync(once, "inPlace", null, overwrite: false);
            Assert.NotEqual(was[once], MarkOf(once));
            var none = await SaveManyAsync();
            Assert.True(none.Saved == 0 && none.Message is { } m && m.Contains("skipped", StringComparison.Ordinal), Dump(none));
        }
        finally { await CloseWithPartsAsync(asm.Doc, users, once, adopted, readOnly); }
    }

    [Fact]
    public async Task Config_activate_on_a_read_only_assembly_writes_nothing_and_closes_without_a_word_of_changes()
    {
        // S250: NOT_OWNED, so another configuration of a large assembly took a close and a reopen, minutes each.
        var a = await CubeAsync("s250a");
        var props = new PropertiesService(S);
        string original = (await props.ConfigListAsync(a.Doc)).Active;
        await props.ConfigAddAsync(a.Doc, "Tall", activate: true);
        await new FeatureManagementService(S).DimensionSetAsync(a.Doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 40 }], "this");
        await props.ConfigActivateAsync(a.Doc, original);
        await Docs.SaveAsync(a.Doc, "inPlace", null, overwrite: false);
        string users = await CopyOfAsync(a, "s250users", users: true);
        string asm = await NewAssemblyAsync("s250_asm");
        string own = (await InsertAsync(asm, a.Path, [0, 0, 0])).Component.Name;
        string theirs = (await InsertAsync(asm, users, [50, 0, 0])).Component.Name;
        // Suppressed in the first configuration, so SOLIDWORKS loads its file only with the switch.
        string later = await CopyOfAsync(a, "s250later", users: true);
        string late = (await InsertAsync(asm, later, [100, 0, 0])).Component.Name;
        string first = (await props.ConfigListAsync(asm)).Active;
        await props.ConfigAddAsync(asm, "Second", activate: true);
        await Set(new() { Doc = asm, Component = own, Configuration = "Tall" });
        await Set(new() { Doc = asm, Component = theirs, Configuration = "Tall" });
        await props.ConfigActivateAsync(asm, first);
        await Set(new() { Doc = asm, Component = late, Suppressed = true });
        string path = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"s250_asm_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await CloseWithPartsAsync(asm, a.Path, users, later);
        var files = new[] { path, users, later }.ToDictionary(f => f, File.ReadAllBytes);
        string ro = (await new OpenService(S).OpenAsync(path, readOnly: true, null)).Document.Handle;
        try
        {
            Assert.Null(await LoadedAsync(later));
            var r = await props.ConfigActivateAsync(ro, "Second");
            Assert.Equal((first, "Second"), (r.Previous, r.Active));
            Assert.Contains("'Second' stays active", r.Message);
            AssertBox((await ComponentAsync(ro, theirs)).Box, [40, -10, -20], [60, 10, 20]);
            var listed = (await Docs.ListAsync()).Documents;
            Assert.Equal(listed.Single(d => d.Handle == ro).Dirty, r.Dirty);
            string dump = string.Join(" | ", listed.Select(d => $"{d.Title} {d.Access} dirty {d.Dirty} only from {d.DirtyOnlyFrom}"));
            var loaded = await LoadedAsync(later);
            Assert.True(loaded is { Access: "foreign" } && loaded.LoadedBy == ro, $"{loaded?.Access} loaded by {loaded?.LoadedBy}; {dump}");
            Assert.All(listed, d => Assert.True(!d.Dirty || d.DirtyOnlyFrom?.Contains("config_activate", StringComparison.Ordinal) == true, dump));

            await Docs.SaveManyAsync(null, all: true);
            Assert.Equal("Second", (await props.ConfigListAsync(ro)).Active);
            var closed = await Docs.CloseAsync(ro, save: false, discard: false);
            Assert.True(closed.DiscardedChanges is null && !closed.Message!.Contains("unsaved", StringComparison.Ordinal), closed.Message);
            Assert.DoesNotContain(closed.Warnings ?? [], w => w.Contains("NOT saved", StringComparison.Ordinal));
        }
        finally { await CloseWithPartsAsync(ro, a.Path, users, later); }
        foreach (string f in files.Keys) Assert.True(files[f].AsSpan().SequenceEqual(File.ReadAllBytes(f)), $"{f} was written");
    }

    [Fact]
    public async Task Save_references_writes_a_document_and_what_it_references_only()
    {
        var a = await CubeAsync("s187ra");
        var other = await CubeAsync("s187rb");
        string users = await CopyOfAsync(a, "s187rusers", users: true);
        var sub = await SavedAssemblyAsync("s187rsub", a.Path);
        var asm = await SavedAssemblyAsync("s187rasm", sub.Path, users);
        try
        {
            await DepthAsync(a.Doc, 24);
            await DepthAsync(other.Doc, 24);
            await RebuiltAsync(asm.Doc);
            var was = MarkOf(users);
            var r = await SaveManyAsync(asm.Doc);
            Assert.True(r is { Saved: 3, Failed: null, StillDirty: null }, Dump(r));
            Assert.Contains("foreign", Assert.Single(r.Skipped!).Why, StringComparison.Ordinal);
            Assert.Equal(was, MarkOf(users));
            Assert.Equal(new[] { other.Path, users }.Select(f => Path.GetFileName(f).ToLowerInvariant()).Order(), await DirtyFilesAsync());

            // A drawing and its model; an adopted part named by the call.
            var dr = await Docs.NewAsync("drawing", "mmgs", null, $"s187rdrw_{_tag}");
            _asms.Add(dr.Document.Handle);
            await new DrawingService(S).ViewsStandardAsync(a.Path, ["front"], null, dr.Document.Handle);
            Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => SaveManyAsync(dr.Document.Handle))).Code);
            await Docs.SaveAsync(dr.Document.Handle, "as", Path.Combine(_dir, $"s187rdrw_{_tag}.slddrw"), overwrite: false);
            await DepthAsync(a.Doc, 22);
            r = await SaveManyAsync(dr.Document.Handle);
            Assert.True(r.SavedDocuments?.Any(n => n.StartsWith("s187ra", StringComparison.OrdinalIgnoreCase)) == true, Dump(r));
            Assert.DoesNotContain(Path.GetFileName(a.Path).ToLowerInvariant(), await DirtyFilesAsync());
            string part = (await LoadedAsync(users))!.Handle;
            Assert.Equal(ErrorCodes.NotOwned, (await Assert.ThrowsAsync<SwException>(() => SaveManyAsync(part))).Code);
            await Docs.ActivateAsync(part, allowEdit: true);
            Assert.Equal(1, (await SaveManyAsync(part)).Saved);
            Assert.NotEqual(was, MarkOf(users));
        }
        finally { await CloseWithPartsAsync(asm.Doc, users); }
    }

    [Fact]
    public async Task Save_all_names_what_could_not_be_saved_and_saves_the_rest()
    {
        // An import's part whose path someone put a file at since (S305), beside its other parts and a file locked by its attribute.
        string users = await UsersFileAsync("s187l");
        var locked = await CubeAsync("s187locked");
        string asm = await ImportAsync(await NestedStepFileAsync("s187imp", "vendor"));
        var files = await ComponentFilesAsync(asm);
        string file = files.Single(f => f.Contains("s187imp_box", StringComparison.OrdinalIgnoreCase));
        File.Copy(users, file);
        byte[] was = Bytes(file);
        await DepthAsync(locked.Doc, 24);
        File.SetAttributes(locked.Path, FileAttributes.ReadOnly);
        try
        {
            var r = await SaveManyAsync();
            string dump = Dump(r);
            Assert.True(was.SequenceEqual(Bytes(file)), $"the file put at the part's path was written over: {dump}");
            Assert.Contains(r.FailedDocuments ?? [], f => f.Contains(Path.GetFileName(file), StringComparison.OrdinalIgnoreCase));
            Assert.Contains(r.FailedDocuments ?? [], f => f.StartsWith("s187locked", StringComparison.OrdinalIgnoreCase));
            Assert.Equal(r.Failed, r.FailedDocuments!.Count);
            Assert.True(r.Saved > 0, dump);
            Assert.Contains(files, f => f != file && File.Exists(f));
            Assert.Contains(r.Skipped ?? [], g => g.Why.StartsWith("never saved", StringComparison.Ordinal)); // the assembly itself
            Assert.Contains(r.Warnings ?? [], w => w.Contains("not saved", StringComparison.Ordinal));
        }
        finally { File.SetAttributes(locked.Path, FileAttributes.Normal); }
    }

    [Fact]
    public async Task Closing_says_of_each_document_that_closed_along_whether_it_was_saved()
    {
        // S187 (c): "SOLIDWORKS also closed: ..." with no word whether they were saved, and "dirty": true for one just saved.
        var cube = await CubeAsync("s187k");
        string own = await CopyOfAsync(cube, "s187own"), users = await CopyOfAsync(cube, "s187kusers", users: true);
        var asm = await SavedAssemblyAsync("s187kasm", own, users, cube.Path);
        string doc = asm.Doc;
        try
        {
            await TestHooks.MakeVirtualAsync(S, doc, (await Asm.ComponentListAsync(doc, true, 100, 0)).Components.Single(c => c.Name.StartsWith("s187k_", StringComparison.OrdinalIgnoreCase)).Name);
            await RebuiltAsync(doc);
            var was = MarkOf(own);
            var closed = await Docs.CloseAsync(doc, save: true, discard: false);
            Assert.False(closed.Document.Dirty, Dump(closed));
            Assert.StartsWith("Saved and closed", closed.Message, StringComparison.Ordinal);
            string w = Assert.Single(closed.Warnings ?? [], w => w.StartsWith("SOLIDWORKS also closed: ", StringComparison.Ordinal));
            Assert.Matches(@"1 saved \([^)]*\^", w); // the virtual part, written with the assembly
            Assert.Matches(@"2 with changes NOT saved \([^)]*\)", w);
            Assert.Contains("s187own", w, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(was, MarkOf(own));

            // Saved with its references before the close, its own part is unchanged by it.
            doc = (await new OpenService(S).OpenAsync(asm.Path, false, null)).Document.Handle;
            await RebuiltAsync(doc);
            Assert.Equal(2, (await SaveManyAsync(doc)).Saved);
            closed = await Docs.CloseAsync(doc, save: false, discard: false);
            w = Assert.Single(closed.Warnings ?? [], w => w.StartsWith("SOLIDWORKS also closed: ", StringComparison.Ordinal));
            Assert.Matches(@"unchanged \([^)]*s187own", w);
            Assert.Matches(@"1 with changes NOT saved \([^)]*s187kusers", w);
        }
        finally { await CloseWithPartsAsync(doc, own, users); }
    }

    [Fact]
    public async Task Activating_a_part_an_assembly_loaded_leaves_the_rebuild_preference_as_it_was()
    {
        // SOLIDWORKS 2023 writes ActivateDoc3's rebuild option into RebuildOnActivation (230) when the document it brings
        // to the front had no window (a part its assembly loaded): doc_open of that part left it 0 -> 1. The other ways a
        // call brings such a part forward: a write bound to its handle, and doc_activate.
        var cube = await CubeAsync("hidden");
        string asm = await NewAssemblyAsync("hidden_asm");
        await InsertAsync(asm, cube.Path, [0, 0, 0]);
        string asmPath = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"hidden_asm_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(asm, save: false, discard: true);
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);
        var open = new OpenService(S);
        string before = (await Fx.PreferencesAsync())["Integer230"];

        // The part comes back owned (S62 d), its window not open.
        async Task<(string Asm, string Part)> Load()
        {
            var a = await open.OpenAsync(asmPath, false, null);
            _asms.Add(a.Document.Handle);
            var p = (await Docs.ListAsync()).Documents.Single(d => string.Equals(d.Path, cube.Path, StringComparison.OrdinalIgnoreCase));
            Assert.False(p.Active);
            return (a.Document.Handle, p.Handle);
        }

        var (a1, part) = await Load();
        await new FeatureManagementService(S).DimensionSetAsync(part, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 24 }]);
        Assert.Equal(before, (await Fx.PreferencesAsync())["Integer230"]);
        await CloseBoth(a1, part);

        var (a2, part2) = await Load();
        await Docs.ActivateAsync(part2, allowEdit: false);
        Assert.Equal(before, (await Fx.PreferencesAsync())["Integer230"]);
        await CloseBoth(a2, part2);

        // The assembly first: brought forward, the part has a window of its own and stays open.
        async Task CloseBoth(string a, string p)
        {
            string t = (await Docs.ListAsync()).Documents.Single(d => d.Handle == p).Title;
            await Docs.CloseAsync(a, save: false, discard: true);
            if ((await TestHooks.OpenTitlesAsync(S)).Contains(t)) await Docs.CloseAsync(p, save: false, discard: true);
        }
    }

    [Fact]
    public async Task A_read_on_a_part_loaded_only_as_a_component_answers_by_its_path()
    {
        // S236: feature_list {doc:<path of a part loaded only as a component of an assembly opened read-only>} ran past its
        // limit and never completed. The part has no window of its own; the read answers within its limit, by its path and
        // by its file name, and leaves the active document as it was.
        var cube = await CubeAsync("s236");
        string asm = await NewAssemblyAsync("s236_asm");
        await InsertAsync(asm, cube.Path, [0, 0, 0]);
        string asmPath = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"s236_asm_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(asm, save: false, discard: true);
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);

        var opened = await new OpenService(S).OpenAsync(asmPath, true, null);
        _asms.Add(opened.Document.Handle);
        var row = (await Docs.ListAsync()).Documents.Single(d => string.Equals(d.Path, cube.Path, StringComparison.OrdinalIgnoreCase));
        Assert.False(row.Active);
        var inspect = new InspectService(S);
        foreach (string spec in new[] { cube.Path, Path.GetFileName(cube.Path), row.Handle })
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var tree = await inspect.FeatureListAsync(spec, false, 500, 0);
            Assert.True(tree.Features.Any(f => f.Type == "Extrusion"), $"{spec}: {ResultJson.Serialize(tree)}");
            Assert.True(sw.Elapsed < TimeSpan.FromSeconds(20), $"{spec}: {sw.Elapsed.TotalSeconds:0.0} s");
        }
        Assert.True((await Docs.ListAsync()).Documents.Single(d => d.Handle == opened.Document.Handle).Active, "the active document changed");
    }

    [Fact]
    public async Task A_limit_angle_mate_reads_fully_constrained_as_SOLIDWORKS_marks_it_in_the_tree()
    {
        // S62 (c), probed: a subassembly held by a concentric, a coincident and a limit angle mate (30..50°) on its child read
        // constrained "fully" and model_review named no floating component. SOLIDWORKS says the same: GetConstrainedStatus
        // is fully constrained and the tree drops its "(-)", for a subassembly as for a part, though the limit leaves it
        // 20° to turn. Before the limit mate both read "under" and "(-)".
        var plate = await PlateAsync("limplate");
        var shaft = await ShaftAsync("limshaft");
        string sub = await NewAssemblyAsync("lim_sub");
        await InsertAsync(sub, plate.Path, [0, 0, 0]);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"lim_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("lim_top");
        string nsh = (await InsertAsync(top, shaft.Path, [0, 0, 0])).Component.Name;
        string ns = (await InsertAsync(top, saved.SavedTo!, [60, 20, 0], fixedState: false)).Component.Name;
        string child = $"{ns}/{plate.Name}-1";
        await Mate(top, "concentric", new EntityRef { Component = nsh, At = [5, 15, 0] }, new EntityRef { Component = child, At = [5, 5, 0] });
        await Mate(top, "coincident", Plane(nsh, "top"), new EntityRef { Component = child, At = [15, 0, 15] });
        Assert.Equal("under", (await ComponentAsync(top, ns)).Constrained);
        Assert.StartsWith("(-)", (await TestHooks.ComponentTreeTextAsync(S, top))[ns], StringComparison.Ordinal);

        await Asm.MateAddAsync(new AsmMateRequest
        {
            Doc = top, Type = "angle", A = Plane(nsh, "right"), B = new EntityRef { Component = child, At = [20, 5, 0] }, AngleDeg = 40, MinDeg = 30, MaxDeg = 50,
        });
        Assert.Equal("fully", (await ComponentAsync(top, ns)).Constrained);
        string text = (await TestHooks.ComponentTreeTextAsync(S, top))[ns];
        Assert.False(text.StartsWith('('), text);
        Assert.DoesNotContain((await new ReviewService(S).ReviewAsync(top)).Issues, i => i.Kind == "component_floating");
    }

    /// <summary>
    /// S178: the box of <see cref="BoxAsync"/> turned 90° about z and moved 100 along x, beside a second box as it was made.
    /// The part's point (x, y, z) is the assembly's (100 - y, x, z): the +x face's (40, 5, 10) is at (95, 40, 10).
    /// </summary>
    private async Task<(string Asm, string Turned)> TurnedBoxAsync(string name)
    {
        var box = await BoxAsync(name);
        string asm = await NewAssemblyAsync($"asm_{name}");
        await InsertAsync(asm, box.Path, [0, 0, 200]);
        return (asm, (await InsertAsync(asm, box.Path, [100, 0, 0], Rot([0, 0, 1], 90), fixedState: false)).Component.Name);
    }

    private static System.Text.Json.JsonElement Where(object filter) => System.Text.Json.JsonSerializer.SerializeToElement(filter);

    /// <summary>The frame a result or a row of it names, or "none".</summary>
    private static string FrameOf(System.Text.Json.JsonElement e) => e.TryGetProperty("frame", out var f) ? f.GetString()! : "none";

    private static System.Text.Json.JsonElement JsonOf(ToolResult r) => System.Text.Json.JsonDocument.Parse(ResultJson.Serialize(r)).RootElement;

    [Fact]
    public async Task Near_with_a_component_is_read_in_that_parts_coordinates_by_the_lists_and_by_a_query()
    {
        var (asm, c) = await TurnedBoxAsync("nearbox");
        var inspect = new InspectService(S);

        var faces = await inspect.FaceListAsync(asm, new EntityFilter { Component = c, Near = [40, 5, 10] }, 10, 0);
        Assert.True(faces.Faces.Count == 1, $"face_list: {faces.Faces.Count} face(s) near the part's (40, 5, 10), not 1");
        AssertPoint([0, 1, 0], faces.Faces[0].Normal);
        Assert.Equal(40, faces.Faces[0].PickMm[1], P);

        var edges = await inspect.EdgeListAsync(asm, new EntityFilter { Component = c, Near = [40, 10, 10] }, 10, 0, false);
        AssertPoint([90, 40, 10], Assert.Single(edges.Edges).MidMm);
        var vertices = await inspect.VertexListAsync(asm, new EntityFilter { Component = c, Near = [40, 10, 20] }, 10, 0);
        AssertPoint([90, 40, 20], Assert.Single(vertices.Vertices).PointMm);

        // A query reads it so too, the component given in it or beside it.
        var measure = new MeasureService(S);
        foreach (var r in new[]
                 {
                     new EntityRef { Where = Where(new { type = "face", component = c, near = new[] { 40, 5, 10 } }) },
                     new EntityRef { Component = c, Where = Where(new { type = "face", near = new[] { 40, 5, 10 } }) },
                 })
            Assert.Equal(faces.Faces[0].Id, (await measure.MeasureAsync(asm, r, null)).Resolved[0].Id);

        // Without a component it is the assembly's point.
        var all = await inspect.FaceListAsync(asm, new EntityFilter { Near = [95, 40, 10] }, 10, 0);
        Assert.Equal(faces.Faces[0].Id, Assert.Single(all.Faces).Id);
    }

    [Fact]
    public async Task A_result_names_the_frame_of_a_components_points()
    {
        var (asm, c) = await TurnedBoxAsync("framebox");
        var inspect = new InspectService(S);
        var planes = new EntityFilter { Component = c, Surface = "plane" };
        var faces = await inspect.FaceListAsync(asm, planes, 10, 0);
        var edges = await inspect.EdgeListAsync(asm, new EntityFilter { Component = c }, 1, 0, false);
        var vertices = await inspect.VertexListAsync(asm, new EntityFilter { Component = c }, 1, 0);
        var measured = await new MeasureService(S).MeasureAsync(asm, new EntityRef { Id = vertices.Vertices[0].Id }, null);
        var m = await Mate(asm, "coincident", new EntityRef { Type = "face", Component = c, At = [40, 5, 10] }, new EntityRef { Name = "top" });
        var sides = JsonOf(m).GetProperty("resolved").EnumerateArray().Select(FrameOf);
        Assert.Equal("faces assembly, edges assembly, vertices assembly, measure assembly, mate assembly/none",
            $"faces {FrameOf(JsonOf(faces))}, edges {FrameOf(JsonOf(edges))}, vertices {FrameOf(JsonOf(vertices))}, " +
            $"measure {FrameOf(JsonOf(measured))}, mate {string.Join("/", sides)}");

        // A listing's pick is the assembly's: it resolves with no component. (The mate moved the box: it is listed again.)
        faces = await inspect.FaceListAsync(asm, planes, 10, 0);
        Assert.Equal(6, faces.Faces.Count);
        foreach (var f in faces.Faces)
        {
            var back = await new MeasureService(S).MeasureAsync(asm, new EntityRef { Type = "face", At = f.PickMm }, null);
            Assert.Equal(f.Id, back.Resolved[0].Id);
        }

        // In a part there is one frame, and none is named.
        string part = await NewPartAsync("frameless");
        await Sk.StartAsync(part, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(part, [new SketchEntity { Kind = "rectangle", Corners = [[0, 0], [40, 10]] }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = part, DepthMm = 20 });
        Assert.Equal("none", FrameOf(JsonOf(await inspect.FaceListAsync(part, null, 10, 0))));
    }

    [Fact]
    public async Task A_point_of_the_assembly_given_with_a_component_is_told_which_frame_it_was_read_in()
    {
        var (asm, c) = await TurnedBoxAsync("missbox");
        var inspect = new InspectService(S);
        double[] assembly = [95, 40, 10]; // the part's (40, 5, 10)
        void Told(string call, string text)
        {
            Assert.True(text.Contains($"in {c}'s coordinates", StringComparison.Ordinal), $"{call} names no frame: \"{text}\"");
            Assert.True(text.Contains("[40, 5, 10]", StringComparison.Ordinal), $"{call} does not give the point in the part's coordinates: \"{text}\"");
        }
        var filter = new EntityFilter { Component = c, Near = assembly };
        var none = await inspect.FaceListAsync(asm, filter, 10, 0);
        Assert.Equal(0, none.Total);
        Told("face_list", string.Join(" ", none.Warnings ?? []));
        Told("edge_list", string.Join(" ", (await inspect.EdgeListAsync(asm, filter, 10, 0, false)).Warnings ?? []));
        Told("vertex_list", string.Join(" ", (await inspect.VertexListAsync(asm, filter, 10, 0)).Warnings ?? []));
        var measure = new MeasureService(S);
        foreach (var (call, r) in new[]
                 {
                     ("where", new EntityRef { Where = Where(new { type = "face", component = c, near = assembly }) }),
                     ("where, expect", new EntityRef { Where = Where(new { type = "face", component = c, near = assembly }), Expect = 1 }),
                     ("at", new EntityRef { Type = "face", Component = c, At = assembly }),
                 })
        {
            var e = await Assert.ThrowsAsync<SwException>(() => measure.MeasureAsync(asm, r, null));
            Assert.Equal(ErrorCodes.EntityNotFound, e.Code);
            Told(call, $"{e.Message} {e.Hint}");
        }

        // The candidates named for a part's point are the part's points too: the +x face's pick has x 40, not the assembly's 95.
        var tie = await Assert.ThrowsAsync<SwException>(() =>
            measure.MeasureAsync(asm, new EntityRef { Type = "face", Component = c, At = [40, 10, 10] }, null));
        Assert.Equal(ErrorCodes.EntityAmbiguous, tie.Code);
        Assert.Contains("(pick [40, ", tie.Message);
    }

    [Fact]
    public async Task A_subassembly_named_as_component_lists_the_faces_of_its_parts()
    {
        // S220: face_list {component:<subassembly>} answered total 0, unsaid: a subassembly has no bodies of its own.
        // It now stands for its descendants. The subassembly holds cubes A at (0, 0, 0) and B at (50, 30, 0) and stands at
        // (0, 100, 0); a third cube stands lower in the top.
        var a = await CubeAsync("s220A");
        var b = await CubeAsync("s220B");
        await Docs.CloseAsync(b.Doc, save: false, discard: true); // only a part with no window of its own goes lightweight
        string sub = await NewAssemblyAsync("s220_sub");
        await InsertAsync(sub, a.Path, [0, 0, 0], fixedState: true);
        await InsertAsync(sub, b.Path, [50, 30, 0], fixedState: true);
        var saved = await Docs.SaveAsync(sub, "as", Path.Combine(_dir, $"s220_sub_{_tag}.sldasm"), overwrite: false);
        string top = await NewAssemblyAsync("s220_top");
        string s = (await InsertAsync(top, saved.SavedTo!, [0, 100, 0], fixedState: true)).Component.Name;
        await InsertAsync(top, a.Path, [200, -50, 0], fixedState: true);
        var inspect = new InspectService(S);

        // The extreme is taken over both parts together: A's bottom face alone, at y 90.
        var low = new EntityFilter { Component = s, Extreme = "-y", Surface = "plane" };
        var faces = await inspect.FaceListAsync(top, low, 10, 0);
        Assert.True(faces.Total == 1, $"face_list {{component:{s}}}: total {faces.Total}, not 1");
        Assert.Equal(90, faces.Faces[0].PickMm[1], P);
        Assert.Equal(12, (await inspect.FaceListAsync(top, new EntityFilter { Component = s }, 20, 0)).Total);
        Assert.Equal(4, (await inspect.EdgeListAsync(top, new EntityFilter { Component = s, Extreme = "-y" }, 20, 0, false)).Total);
        Assert.Equal(4, (await inspect.VertexListAsync(top, new EntityFilter { Component = s, Extreme = "+y" }, 20, 0)).Total);

        // 'near' is read in the subassembly's own coordinates: B's top face, (50, 40, 0) there.
        var near = await inspect.FaceListAsync(top, new EntityFilter { Component = s, Near = [50, 40, 0] }, 10, 0);
        AssertPoint([0, 1, 0], Assert.Single(near.Faces).Normal);
        Assert.Equal(140, near.Faces[0].PickMm[1], P);

        // The same filter as a reference, the component in the query or beside it (a mate reads its part, not the subassembly).
        var measure = new MeasureService(S);
        var inQuery = new EntityRef { Where = Where(new { type = "face", component = s, extreme = "-y", surface = "plane" }) };
        var beside = new EntityRef { Component = s, Where = Where(new { type = "face", extreme = "-y", surface = "plane" }) };
        foreach (var r in new[] { inQuery, beside })
            Assert.Equal(faces.Faces[0].Id, (await measure.MeasureAsync(top, r, null)).Resolved[0].Id);
        var mate = await Mate(top, "parallel", beside, new EntityRef { Name = "top" });
        Assert.Equal($"{s}/{a.Name}-1", mate.Mate.Entities.Select(e => e.Component).First(n => n is not null));

        // A lightweight part below is left out and said; a subassembly with nothing to search says so.
        await Set(new() { Doc = top, Component = $"{s}/{b.Name}-1", Resolved = false });
        var light = await inspect.FaceListAsync(top, new EntityFilter { Component = s }, 20, 0);
        Assert.Equal(6, light.Total);
        Assert.Contains(light.Warnings ?? [], w => w.Contains("Lightweight", StringComparison.Ordinal) && w.Contains($"{b.Name}-1", StringComparison.Ordinal));
        await Set(new() { Doc = top, Component = s, Suppressed = true });
        var gone = await inspect.FaceListAsync(top, new EntityFilter { Component = s }, 20, 0);
        Assert.Equal(0, gone.Total);
        Assert.Contains(gone.Warnings ?? [], w => w.Contains(s, StringComparison.Ordinal) && w.Contains("suppressed", StringComparison.Ordinal));
        var unknown = await Assert.ThrowsAsync<SwException>(() => inspect.FaceListAsync(top, new EntityFilter { Component = "nosuch-1" }, 20, 0));
        Assert.Equal(ErrorCodes.EntityNotFound, unknown.Code);
    }

    // ------------------------------------------------------------------ a component's file taken from another folder (S211)

    /// <summary>
    /// A cube of <paramref name="side"/> in <paramref name="folder"/> under <paramref name="file"/> and an assembly of it there,
    /// both closed: the paths, the assembly's own first.
    /// </summary>
    private async Task<(string Asm, string Part)> ClosedPairAsync(string folder, string file, string asmName, double side, string partFolder = "")
    {
        string dir = Path.Combine(_dir, folder);
        Directory.CreateDirectory(Path.Combine(dir, partFolder));
        var cube = await CubeAsync($"s211_{asmName}", side);
        string part = (await Docs.SaveAsync(cube.Doc, "as", Path.Combine(dir, partFolder, $"{file}_{_tag}.sldprt"), overwrite: false)).SavedTo!;
        string asm = await NewAssemblyAsync(asmName);
        await InsertAsync(asm, part, [0, 0, 0]);
        string asmPath = (await Docs.SaveAsync(asm, "as", Path.Combine(dir, $"{asmName}_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(asm, save: false, discard: true);
        await Docs.CloseAsync(cube.Doc, save: false, discard: true);
        return (asmPath, part);
    }

    private async Task<OpenResult> OpenFileAsync(string path)
    {
        var o = await new OpenService(S).OpenAsync(path, false, null);
        _asms.Add(o.Document.Handle);
        return o;
    }

    private static bool Names(string text, params string[] paths) => paths.All(p => text.Contains($"'{p}'", StringComparison.OrdinalIgnoreCase));

    private static List<string> OtherFile(IReadOnlyList<string>? warnings) =>
        (warnings ?? []).Where(w => w.Contains("same name", StringComparison.Ordinal)).ToList();

    [Fact]
    public async Task Doc_open_names_a_component_taken_from_a_same_named_open_document_of_another_folder()
    {
        // S211: SOLIDWORKS takes an open document for a reference of its file name, whatever the folder, and doc_open of the
        // assembly said nothing. One level down, as it was met: top -> sub -> part, the part of another folder open.
        var (sub, right) = await ClosedPairAsync("right", "clash", "s211_sub", 20);
        var (_, wrong) = await ClosedPairAsync("wrong", "clash", "s211_other", 40);
        string top = await NewAssemblyAsync("s211_top");
        await InsertAsync(top, sub, [0, 0, 0]);
        string topPath = (await Docs.SaveAsync(top, "as", Path.Combine(_dir, $"s211_top_{_tag}.sldasm"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(top, save: false, discard: true);

        // Sound, nothing of that name open: no word from either tool.
        var clean = await OpenFileAsync(topPath);
        Assert.Empty(OtherFile(clean.Warnings));
        Assert.DoesNotContain((await new ReviewService(S).ReviewAsync(clean.Document.Handle)).Issues, i => i.Kind == "component_other_file");
        await Docs.CloseAsync(clean.Document.Handle, save: false, discard: true);

        var other = await new OpenService(S).OpenAsync(wrong, false, null);
        var o = await OpenFileAsync(topPath);
        Assert.Contains((await Asm.ComponentListAsync(o.Document.Handle, allLevels: true)).Components, c => string.Equals(c.Path, wrong, StringComparison.OrdinalIgnoreCase));
        string state = System.Text.Json.JsonSerializer.Serialize(o);
        Assert.True(OtherFile(o.Warnings) is [var w] && Names(w, right, wrong) && w.Contains("s211_sub", StringComparison.Ordinal), state);

        var r = await new ReviewService(S).ReviewAsync(o.Document.Handle);
        var issue = r.Issues.Where(i => i.Kind == "component_other_file").ToList();
        Assert.True(issue.Count == 1 && issue[0].Severity == "warning" && Names(issue[0].Message, right, wrong), System.Text.Json.JsonSerializer.Serialize(r));

        // The way out the warning gives: both closed, the assembly opened again, the right part.
        await Docs.CloseAsync(o.Document.Handle, save: false, discard: true);
        if ((await Docs.ListAsync()).Documents.Any(d => d.Handle == other.Document.Handle)) await Docs.CloseAsync(other.Document.Handle, save: false, discard: true);
        var again = await OpenFileAsync(topPath);
        Assert.Empty(OtherFile(again.Warnings));
        Assert.Contains((await Asm.ComponentListAsync(again.Document.Handle, allLevels: true)).Components, c => string.Equals(c.Path, right, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Asm_insert_of_a_second_subassembly_whose_part_shares_a_file_name_with_the_first_names_both_files()
    {
        // S211: into an assembly not saved yet; the second subassembly shows the first one's part, 20 wide for 40.
        var (a, partA) = await ClosedPairAsync("one", "arm", "s211_a", 20);
        var (b, partB) = await ClosedPairAsync("two", "arm", "s211_b", 40);
        string top = await NewAssemblyAsync("s211_two");
        Assert.Empty(OtherFile((await InsertAsync(top, a, [0, 0, 0])).Warnings));
        var r = await InsertAsync(top, b, [100, 0, 0]);
        Assert.True(OtherFile(r.Warnings) is [var w] && Names(w, partB, partA), System.Text.Json.JsonSerializer.Serialize(r));
        var review = await new ReviewService(S).ReviewAsync(top);
        var issue = Assert.Single(review.Issues, i => i.Kind == "component_other_file");
        Assert.True(Names(issue.Message, partB, partA) && issue.Where.Contains("s211_b", StringComparison.Ordinal), issue.Where + ": " + issue.Message);
    }

    [Fact]
    public async Task A_project_folder_copied_or_moved_opens_without_a_word_of_other_files()
    {
        // S211, the sound side: the assembly's file stores the paths of the old folder, which are still there, and SOLIDWORKS takes
        // the files at the same relative places in the new one, first. The part is in a folder beneath the assembly's.
        var (sub, part) = await ClosedPairAsync("proj", "rod", "s211_c", 20, "parts");
        string copy = Path.Combine(_dir, "copy"), copied = Path.Combine(copy, "parts", Path.GetFileName(part));
        Directory.CreateDirectory(Path.GetDirectoryName(copied)!);
        File.Copy(sub, Path.Combine(copy, Path.GetFileName(sub)));
        File.Copy(part, copied);
        var o = await OpenFileAsync(Path.Combine(copy, Path.GetFileName(sub)));
        Assert.Contains((await Asm.ComponentListAsync(o.Document.Handle)).Components, c => string.Equals(c.Path, copied, StringComparison.OrdinalIgnoreCase));
        Assert.Empty(OtherFile(o.Warnings));
        Assert.DoesNotContain((await new ReviewService(S).ReviewAsync(o.Document.Handle)).Issues, i => i.Kind == "component_other_file");
        string top = await NewAssemblyAsync("s211_top2");
        Assert.Empty(OtherFile((await InsertAsync(top, o.Document.Path!, [0, 0, 0])).Warnings));
        await Docs.CloseAsync(top, save: false, discard: true);
        await Docs.CloseAsync(o.Document.Handle, save: false, discard: true);

        // The copy's assembly with the original's part open: the copy is not what it shows.
        var original = await new OpenService(S).OpenAsync(part, false, null);
        var mixed = await OpenFileAsync(Path.Combine(copy, Path.GetFileName(sub)));
        Assert.True(OtherFile(mixed.Warnings) is [var w] && Names(w, copied, part), System.Text.Json.JsonSerializer.Serialize(mixed));
        await Docs.CloseAsync(mixed.Document.Handle, save: false, discard: true);
        if ((await Docs.ListAsync()).Documents.Any(d => d.Handle == original.Document.Handle)) await Docs.CloseAsync(original.Document.Handle, save: false, discard: true);

        // One file under two paths (a junction, a mapped drive) is one file.
        string link = Path.Combine(_dir, "link");
        using (var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("cmd.exe", ["/c", "mklink", "/J", link, Path.GetDirectoryName(part)!]) { CreateNoWindow = true, RedirectStandardOutput = true })!)
            await p.WaitForExitAsync(TestContext.Current.CancellationToken);
        try
        {
            var linked = await new OpenService(S).OpenAsync(Path.Combine(link, Path.GetFileName(part)), false, null);
            var same = await OpenFileAsync(sub);
            Assert.Contains((await Asm.ComponentListAsync(same.Document.Handle)).Components, c => c.Path?.StartsWith(link, StringComparison.OrdinalIgnoreCase) == true);
            Assert.Empty(OtherFile(same.Warnings));
            await Docs.CloseAsync(same.Document.Handle, save: false, discard: true);
            if ((await Docs.ListAsync()).Documents.Any(d => d.Handle == linked.Document.Handle)) await Docs.CloseAsync(linked.Document.Handle, save: false, discard: true);
        }
        finally { Directory.Delete(link); }
    }
}
