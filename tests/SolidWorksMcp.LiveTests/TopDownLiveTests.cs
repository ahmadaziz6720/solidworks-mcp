using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// Top-down design against a live SOLIDWORKS (skipped without SWMCP_LIVE_TESTS=1): parts made in an assembly (empty in its
/// frame, or in context of a face, following it when it moves), bodies saved as parts with an assembly, and derived parts
/// (inserted, mirrored). Oracles: volumes, assembly-space boxes. Files live in a fresh temp folder.
/// </summary>
public class TopDownLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double B = 0.01; // mm: boxes (padded on curved bodies)
    private readonly string _dir = Path.Combine(Path.GetTempPath(), $"swmcp_td_{Guid.NewGuid():N}");
    private readonly string _tag = Guid.NewGuid().ToString("N")[..6];
    private readonly List<string> _asms = [];

    private TopDownService Td => new(S);
    private AssemblyService Asm => new(S);
    private DocumentService Docs => new(S);
    private SketchService Sk => new(S);
    private FeatureService Fs => new(S);

    public override async ValueTask DisposeAsync()
    {
        if (LiveFixture.Enabled)
            foreach (var h in Enumerable.Reverse(_asms))
            {
                try { await Docs.CloseAsync(h, save: false, discard: true); }
                catch (SwException) { /* closed by the test */ }
            }
        try { await base.DisposeAsync(); }
        finally
        {
            try { if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* best effort */ }
        }
    }

    private async Task<string> SaveAsync(string doc, string name, string ext = ".sldprt")
    {
        Directory.CreateDirectory(_dir);
        return (await Docs.SaveAsync(doc, "as", Path.Combine(_dir, $"{name}_{_tag}{ext}"), false)).SavedTo!;
    }

    /// <summary>A rectangle on the Top plane extruded <paramref name="h"/> up (y 0..h).</summary>
    private async Task Block(string doc, double[][] corners, double h, bool merge = true)
    {
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = corners }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = h, Merge = merge });
    }

    /// <summary>A saved 40 × 20 box, 10 high (x ±20, y 0..10, z ±10) with a Ø6 hole through its centre (7 717.3 mm³).</summary>
    private async Task<(string Doc, string Path)> BoxAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Block(doc, [[-20, -10], [20, 10]], 10);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 6 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        return (doc, await SaveAsync(doc, name));
    }

    private async Task<string> AssemblyAsync(string name, params string[] parts)
    {
        var r = await Docs.NewAsync("assembly", "mmgs", null, $"{name}_{_tag}");
        _asms.Add(r.Document.Handle);
        foreach (var p in parts) await Asm.InsertAsync(new AsmInsertRequest { Doc = r.Document.Handle, Path = p, OriginMm = [0, 0, 0], Fixed = true });
        await SaveAsync(r.Document.Handle, name, ".sldasm");
        return r.Document.Handle;
    }

    private async Task<BoxMm> BoxOf(string asm, string component) =>
        (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.Single(c => c.Name == component).Box!;

    [Fact]
    public async Task An_in_context_part_in_an_unsaved_assembly_names_it_once_and_gives_no_id_for_another_part_s_edge()
    {
        // S315 (c), (d): four equal lines with no assembly name, and "edge E1" for four edges of another part, an id that
        // resolved to nothing.
        string doc = await NewPartAsync("td_u_box");
        await Block(doc, [[-20, -10], [20, 10]], 10);
        string path = await SaveAsync(doc, "td_u_box");
        var a = await Docs.NewAsync("assembly", "mmgs", null, $"td_u_asm_{_tag}");
        _asms.Add(a.Document.Handle);
        var box = await Asm.InsertAsync(new AsmInsertRequest { Doc = a.Document.Handle, Path = path, OriginMm = [0, 0, 0], Fixed = true });
        var r = await Td.PartNewAsync(new AsmPartNewRequest
        {
            Doc = a.Document.Handle, Name = $"td_u_cover_{_tag}", Folder = _dir, Face = new EntityRef { Type = "face", At = [5, 10, 3] }, DepthMm = 3,
        });
        Assert.Equal([$"Sketch1 → {r.Doc}: 4 × Edge of {box.Component.Name} (in context)"], r.ExternalReferences!);

        var ed = new SketchEditService(S);
        var info = await ed.InfoAsync(r.Path, "Sketch1");
        Assert.Equal(4, info.RelationList!.Count);
        Assert.All(info.RelationList, x => Assert.Equal("a model edge", x.Entities[0]));

        // The part's own edges keep theirs: each id is the edge_list edge that the relation's line lies on.
        await Sk.StartAsync(doc, new EntityRef { Type = "face", At = [5, 10, 3] }, false);
        await ed.ConvertAsync(doc, [.. new double[][] { [0, 10, 10], [0, 10, -10], [20, 10, 0], [-20, 10, 0] }.Select(at => new EntityRef { Type = "edge", At = at })]);
        var own = await ed.InfoAsync(doc, null);
        var edges = (await new InspectService(S).EdgeListAsync(doc, null, 100, 0, false)).Edges;
        var ids = new List<string>();
        foreach (var rel in own.RelationList!)
        {
            Assert.StartsWith("edge E", rel.Entities[0]);
            var edge = edges.Single(e => e.Id == rel.Entities[0]["edge ".Length..]);
            var line = own.Segments.Single(x => x.Name == rel.Entities[1]);
            double[] mid = [.. Enumerable.Range(0, 3).Select(i => own.Frame!.OriginMm[i] +
                (line.StartMm![0] + line.EndMm![0]) / 2 * own.Frame.XAxis[i] + (line.StartMm[1] + line.EndMm[1]) / 2 * own.Frame.YAxis[i])];
            for (int i = 0; i < 3; i++) Assert.Equal(mid[i], edge.MidMm![i], 3);
            ids.Add(edge.Id);
        }
        Assert.Equal(4, ids.Distinct().Count());
    }

    [Fact]
    public async Task A_part_made_in_context_goes_into_a_new_unsaved_assembly_titled_as_that_context()
    {
        // S218: AddComponent5 gives nothing for it, and the hint blamed the file.
        var box = await BoxAsync("td_same_box");
        string old = await AssemblyAsync("td_same", box.Path);
        var cover = await Td.PartNewAsync(new AsmPartNewRequest { Doc = old, Name = $"td_same_cover_{_tag}", Face = new EntityRef { Type = "face", At = [10, 10, 5] }, DepthMm = 3 });
        await Docs.SaveAsync(cover.Path, "inPlace", null, false);
        await Docs.CloseAsync(old, save: false, discard: true);
        await Docs.CloseAsync(cover.Path, save: false, discard: true);

        string title = $"td_same_{_tag}";
        var a = await Docs.NewAsync("assembly", "mmgs", null, title);
        _asms.Add(a.Document.Handle);
        for (int n = 1; n <= 2; n++) // the second with the part loaded by the first
        {
            var r = await Asm.InsertAsync(new AsmInsertRequest { Doc = a.Document.Handle, Path = cover.Path, OriginMm = [0, 0, 50 * (n - 1)] });
            Assert.Equal(n, r.ComponentCount);
            Assert.Equal(50 * (n - 1), r.Component.OriginMm![2], 3);
            Assert.Contains(r.Verified, v => v.Contains($"in the context of an assembly named '{title}'"));
        }
        Assert.Equal(title, (await Docs.ListAsync()).Documents.Single(d => d.Handle == a.Document.Handle).Title);

        // Another part needs no second try, and the assembly saves under the name.
        var plain = await Asm.InsertAsync(new AsmInsertRequest { Doc = a.Document.Handle, Path = box.Path, OriginMm = [0, 0, 100] });
        Assert.DoesNotContain(plain.Verified, v => v.Contains("in the context of"));
        Directory.CreateDirectory(Path.Combine(_dir, "new"));
        string to = Path.Combine(_dir, "new", title + ".sldasm");
        await Docs.SaveAsync(a.Document.Handle, "as", to, false);
        Assert.Equal(3, (await Asm.ComponentListAsync(a.Document.Handle, false, 100, 0)).Components.Count);
    }

    [Fact]
    public async Task An_in_context_cover_is_the_faces_outline_extruded_and_follows_the_face_when_the_box_grows()
    {
        var box = await BoxAsync("td_box");
        string asm = await AssemblyAsync("td_asm", box.Path);
        var r = await Td.PartNewAsync(new AsmPartNewRequest { Doc = asm, Name = $"td_cover_{_tag}", Face = new EntityRef { Type = "face", At = [10, 10, 5] }, DepthMm = 3 });
        Assert.True(r.InContext);
        Assert.Equal((800 - Math.PI * 9) * 3, r.VolumeMm3!.Value, 1e-2); // the hole comes along
        Assert.All(r.ExternalReferences!, x => Assert.EndsWith("(in context)", x)); // S185: 3 was read as "broken"
        Assert.True(File.Exists(r.Path), r.Path);
        var cover = await BoxOf(asm, r.Component);
        Assert.Equal(10, cover.Min[1], B);
        Assert.Equal(13, cover.Max[1], B);
        Assert.Equal(-20, cover.Min[0], B);
        Assert.Equal(20, cover.Max[0], B);

        // The box grows to 15 mm: the cover moves up with its face and keeps its shape.
        await new FeatureManagementService(S).DimensionSetAsync(box.Doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 15 }]);
        await new FeatureManagementService(S).RebuildAsync(asm, force: true);
        var moved = await BoxOf(asm, r.Component);
        Assert.Equal(15, moved.Min[1], B);
        Assert.Equal(18, moved.Max[1], B);

        // A curved face is refused, and nothing is added.
        int count = (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.Count;
        var curved = await Assert.ThrowsAsync<SwException>(() => Td.PartNewAsync(new AsmPartNewRequest
        {
            Doc = asm, Name = $"td_bad_{_tag}", Face = new EntityRef { Type = "face", At = [3, 5, 0] }, DepthMm = 3,
        }));
        Assert.Equal(ErrorCodes.InvalidArgument, curved.Code);
        Assert.Equal(count, (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.Count);
    }

    [Fact]
    public async Task A_part_an_in_context_feature_reshapes_when_another_component_moves_is_named()
    {
        // S183 (a): the cover on the box reaches up to the frame's underside by a feature in context. A mate that moves the
        // frame makes the cover longer: the result named the frame alone.
        const double area = 800 - Math.PI * 9; // the box's top with its hole
        var box = await BoxAsync("td_s183_box");
        string f = await NewPartAsync("td_s183_frame");
        await Block(f, [[-20, -10], [20, 10]], 10);
        string frame = await SaveAsync(f, "td_s183_frame");
        string asm = await AssemblyAsync("td_s183_asm", box.Path);
        string nb = (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.Single().Name;
        string nf = (await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = frame, OriginMm = [0, 30, 0], Fixed = false })).Component.Name;
        string nc = (await Td.PartNewAsync(new AsmPartNewRequest
        {
            Doc = asm, Name = $"td_s183_cover_{_tag}", Face = new EntityRef { Type = "face", Component = nb, At = [10, 10, 5] }, DepthMm = 3,
        })).Component;
        var under = new EntityRef { Component = nf, Type = "face", At = [10, 0, 5] };
        double v0 = await TestHooks.ExtrudeUpToInContextAsync(S, asm, nc, new EntityRef { Type = "face", At = [10, 13, 5] }, under);
        Assert.Equal(area * 20, v0, 0.05); // y 10..30
        static string Said(ToolResult r) => string.Join(" | ", r.Warnings ?? ["no warning"]);
        static string Vol(double h) => Math.Round(area * h, 1).ToString(System.Globalization.CultureInfo.InvariantCulture);

        // A move solves nothing; the rebuild after it reshapes the cover, and says so.
        var moved = await Asm.MoveAsync(new AsmMoveRequest { Doc = asm, Component = nf, TranslateMm = [0, 5, 0] });
        var rebuilt = await new FeatureManagementService(S).RebuildAsync(asm);
        Assert.Equal(35, (await BoxOf(asm, nc)).Max[1], B);
        Assert.DoesNotContain(nc, Said(moved));
        Assert.True(Said(rebuilt).Contains($"'{nc}'") && Said(rebuilt).Contains(Vol(20)) && Said(rebuilt).Contains(Vol(25)), Said(rebuilt));
        Assert.DoesNotContain($"'{nf}'", Said(rebuilt)); // it stands where the move put it

        var m = await Asm.MateAddAsync(new AsmMateRequest
        {
            Doc = asm, Type = "distance", A = under, B = new EntityRef { Component = nb, Type = "face", At = [10, 10, 5] }, DistanceMm = 50,
        });
        Assert.Equal(60, (await BoxOf(asm, nc)).Max[1], B);
        Assert.Contains(nf, m.Moved!);
        Assert.True(Said(m).Contains($"'{nc}'") && Said(m).Contains(Vol(25)) && Said(m).Contains(Vol(50)),
            $"moved [{string.Join(", ", m.Moved!)}]; {Said(m)}");

        // Nothing left to change: nothing named, forced or not.
        foreach (bool force in new[] { false, true })
            Assert.DoesNotContain(nc, Said(await new FeatureManagementService(S).RebuildAsync(asm, force)));
    }

    [Fact]
    public async Task An_empty_new_part_has_the_assemblys_frame_so_what_is_modelled_in_it_lands_in_assembly_coordinates()
    {
        var box = await BoxAsync("td_frame_box");
        string asm = await AssemblyAsync("td_frame_asm", box.Path);
        var r = await Td.PartNewAsync(new AsmPartNewRequest { Doc = asm, Name = $"td_new_{_tag}" });
        Assert.False(r.InContext);
        Track(r.PartDoc!);
        await Block(r.PartDoc!, [[30, -5], [40, 5]], 4);
        await new FeatureManagementService(S).RebuildAsync(asm, force: true);
        var b = await BoxOf(asm, r.Component);
        Assert.Equal([30, 0, -5], b.Min.Select(v => Math.Round(v, 3) + 0.0).ToArray());
        Assert.Equal([40, 4, 5], b.Max.Select(v => Math.Round(v, 3) + 0.0).ToArray());
        Assert.Equal(ErrorCodes.IoError, (await Assert.ThrowsAsync<SwException>(() => Td.PartNewAsync(new AsmPartNewRequest { Doc = asm, Name = $"td_new_{_tag}" }))).Code);
    }

    [Fact]
    public async Task Saved_bodies_become_parts_with_their_volumes_and_an_assembly_of_them()
    {
        string doc = await NewPartAsync("td_multi");
        await Block(doc, [[-20, -10], [20, 10]], 10);                // 8 000 mm³
        await Block(doc, [[50, -10], [70, 10]], 10, merge: false);    // 4 000 mm³, a second body
        string path = await SaveAsync(doc, "td_multi");
        var r = await Td.BodySaveAsync(new BodySaveRequest { Doc = doc, Assembly = $"td_bodies_{_tag}" });
        Assert.Equal(2, r.Files.Count);
        Assert.Equal([8000.0, 4000.0], r.Files.Select(f => Math.Round(f.VolumeMm3, 3)).ToArray());
        Assert.All(r.Files, f => Assert.True(File.Exists(f.Path), f.Path));
        Assert.StartsWith(Path.GetFileNameWithoutExtension(path) + "_", Path.GetFileName(r.Files[0].Path), StringComparison.OrdinalIgnoreCase);
        Assert.True(File.Exists(r.Assembly), r.Assembly);
        Assert.Contains(r.Checks, c => c.StartsWith("assembly of the 2 parts", StringComparison.Ordinal));
        // The new parts have the master's units, not the default template's (no units prompt either).
        var part = await new OpenService(S).OpenAsync(r.Files[1].Path, true, null);
        Track(part.Document.Handle);
        Assert.Equal("MMGS", part.Document.Units);
        // A name whose file exists is refused before anything is written; so is a list of the wrong length.
        string taken = Path.GetFileNameWithoutExtension(r.Files[0].Path);
        Assert.Equal(ErrorCodes.IoError, (await Assert.ThrowsAsync<SwException>(() => Td.BodySaveAsync(new BodySaveRequest { Doc = doc, Names = [taken, "td_other"] }))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => Td.BodySaveAsync(new BodySaveRequest { Doc = doc, Names = ["one"] }))).Code);
        Assert.False(File.Exists(Path.Combine(_dir, "td_other.sldprt")));
    }

    [Fact]
    public async Task A_mirrored_part_keeps_the_volume_and_reflects_the_box_and_an_inserted_part_adds_its_volume()
    {
        string doc = await NewPartAsync("td_hand");
        await Block(doc, [[0, -10], [40, 10]], 10); // x 0..40: not symmetric about the Right plane
        string path = await SaveAsync(doc, "td_hand");
        var m = await Td.DeriveAsync(new PartDeriveRequest { Doc = doc, Kind = "mirror", Plane = new EntityRef { Name = "right" } });
        Track(m.NewDoc!);
        Assert.Equal(8000, m.VolumeMm3, 1e-3);
        Assert.Equal(Path.Combine(_dir, $"td_hand_{_tag}_mirror.sldprt"), m.Path, ignoreCase: true);
        Assert.True(File.Exists(m.Path));
        Assert.Contains(m.Checks, c => c.StartsWith("the box is reflected about the plane along x", StringComparison.Ordinal));
        var mirrored = await new MeasureService(S).MassAsync(m.NewDoc, null);
        Assert.Equal(-20, mirrored.CenterOfMassMm[0], 1e-6); // the original's is at +20

        string host = await NewPartAsync("td_host");
        await Block(host, [[-30, -5], [-20, 5]], 5); // 500 mm³, clear of the inserted block
        var ins = await Td.DeriveAsync(new PartDeriveRequest { Doc = host, Kind = "insert", Path = path });
        Assert.Equal(8500, ins.VolumeMm3, 1e-3);
        Assert.Equal(2, ins.Bodies);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => Td.DeriveAsync(new PartDeriveRequest { Doc = host, Kind = "insert" }))).Code);
    }

    [Fact]
    public async Task An_insert_lists_its_bodies_ids()
    {
        string source = await NewPartAsync("td_ins_src");
        await Block(source, [[0, -10], [40, 10]], 10);
        string path = await SaveAsync(source, "td_ins_src");
        string host = await NewPartAsync("td_ins_host");
        await Block(host, [[-30, -5], [-20, 5]], 5);
        var ins = await Td.DeriveAsync(new PartDeriveRequest { Doc = host, Kind = "insert", Path = path });
        var added = Assert.Single(ins.NewBodies ?? []);
        Assert.Equal(8000, added.VolumeMm3!.Value, 1e-3);
        var listed = (await new MeasureService(S).BodyListAsync(host)).Bodies;
        Assert.Contains(listed, b => b.Id == added.Id && b.Name == added.Name);
    }

    [Fact]
    public async Task A_dry_run_of_an_inserted_part_s_delete_lists_as_kept_only_what_the_delete_leaves()
    {
        // S328 (d): the dry run listed the inserted feature's own ten folders under keptAbsorbed.
        string source = await NewPartAsync("td_fold_src");
        await Block(source, [[0, -10], [40, 10]], 10);
        string path = await SaveAsync(source, "td_fold_src");
        string host = await NewPartAsync("td_fold_host");
        await Block(host, [[-30, -5], [-20, 5]], 5);
        var ins = await Td.DeriveAsync(new PartDeriveRequest { Doc = host, Kind = "insert", Path = path });
        var fm = new FeatureManagementService(S);
        var dry = await fm.DeleteAsync(host, [ins.Feature], dryRun: true);
        var real = await fm.DeleteAsync(host, [ins.Feature]);
        string said = $"dry run kept: {string.Join(", ", dry.KeptAbsorbed ?? [])}; removed: {string.Join(", ", real.Removed.Select(x => $"{x.Name} ({x.Type}, {x.Why})"))}; " +
                      $"kept: {string.Join(", ", real.KeptAbsorbed ?? [])}";
        Assert.True((dry.KeptAbsorbed ?? []).SequenceEqual(real.KeptAbsorbed ?? []), said);
        Assert.DoesNotContain(real.Warnings ?? [], w => w.Contains("was not planned"));
    }

    [Fact]
    public async Task Deleting_a_mirrored_part_s_feature_warns_of_none_of_its_folders()
    {
        string doc = await NewPartAsync("td_fold");
        await Block(doc, [[0, -10], [40, 10]], 10);
        await SaveAsync(doc, "td_fold");
        var m = await Td.DeriveAsync(new PartDeriveRequest { Doc = doc, Kind = "mirror", Plane = new EntityRef { Name = "right" } });
        Track(m.NewDoc!);
        var r = await new FeatureManagementService(S).DeleteAsync(m.NewDoc, [m.Feature]);
        Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("was not planned"));
    }

    // ------------------------------------------------------------------ external references (S185)

    /// <summary>A saved 40 × 20 plate, 10 high, with a sketch of one point, 'Sketch2', at [12, 5] on the top plane.</summary>
    private async Task<(string Doc, string Path)> PointedAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Block(doc, [[-20, -10], [20, 10]], 10);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "point", At = [12, 5] }]);
        await Sk.FinishAsync(doc);
        return (doc, await SaveAsync(doc, name));
    }

    private async Task<string> InsertedAsync(string asm, string path, double x) =>
        (await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = path, OriginMm = [x, 0, 0], Fixed = true })).Component.Name;

    private static string Json(object o) => System.Text.Json.JsonSerializer.Serialize(o, o.GetType(), new System.Text.Json.JsonSerializerOptions
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    });

    private static string Said(ToolResult r) => string.Join(" | ", r.Warnings ?? []);

    /// <summary>model_review's issues on external references, "severity where: message".</summary>
    private async Task<List<string>> LostAsync(string doc) =>
        [.. (await new ReviewService(S).ReviewAsync(doc)).Issues.Where(i => i.Kind == "external_reference").Select(i => $"{i.Severity} {i.Where}: {i.Message}")];

    [Fact]
    public async Task A_sketch_on_another_component_s_point_names_it_and_whether_it_still_follows_it()
    {
        // S185 (a): it read "fully", with nothing of the point it hangs on.
        var fm = new FeatureManagementService(S);
        var plate = await PointedAsync("td_x_plate");
        var cover = await PointedAsync("td_x_cover");
        string asm = await AssemblyAsync("td_x_asm");
        string np = await InsertedAsync(asm, plate.Path, 60), nc = await InsertedAsync(asm, cover.Path, 0);
        string sk = await TestHooks.SketchOnPointInContextAsync(S, asm, nc, np, "Sketch1");
        async Task<string> InfoAsync()
        {
            var info = await new SketchEditService(S).InfoAsync(cover.Doc, sk);
            string refs = Json(info), feature = Json(await fm.InfoAsync(cover.Doc, sk));
            Assert.Contains("ExternalReferences", refs);
            string list = refs[refs.IndexOf("\"ExternalReferences\"", StringComparison.Ordinal)..];
            list = list[..(list.IndexOf(']') + 1)];
            Assert.Contains(list, feature); // the same from feature_info
            return $"{info.Constrained} {list}";
        }
        string made = await InfoAsync();
        Assert.StartsWith("fully", made);
        Assert.Contains($"\"Entity\":\"Point1@Sketch1\",\"UsedAs\":\"Point\",\"Component\":\"{np}\",\"Assembly\":\"td_x_asm_{_tag}.SLDASM\",\"Status\":\"in_context\"}}", made);
        Assert.Empty(await LostAsync(cover.Doc));

        await TestHooks.UpdateExternalReferencesAsync(S, cover.Doc, 2, sk);
        Assert.Contains("\"Status\":\"locked\"}", await InfoAsync());
        await TestHooks.UpdateExternalReferencesAsync(S, cover.Doc, 3, sk);
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = np, Suppressed = true });
        Assert.Contains($"\"Status\":\"out_of_context\",\"Note\":\"'{np}' is suppressed in", await InfoAsync());
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = np, Suppressed = false });
        Assert.Contains("\"Status\":\"in_context\"}", await InfoAsync());

        // What has no external reference stays as it was: no field, no issue, nothing among the checks.
        Assert.DoesNotContain("External", Json(await new SketchEditService(S).InfoAsync(cover.Doc, "Sketch1")));
        Assert.DoesNotContain("External", Json(await fm.InfoAsync(cover.Doc, "Boss-Extrude1")));
        Assert.DoesNotContain("external", Json(await new ReviewService(S).ReviewAsync(plate.Doc)), StringComparison.OrdinalIgnoreCase);

        // Its assembly closed, the status can't tell more: said, and no issue of the review.
        await Docs.SaveAsync(cover.Doc, "inPlace", null, false);
        await Docs.CloseAsync(asm, save: false, discard: true);
        Assert.Contains($"\"Status\":\"out_of_context\",\"Note\":\"'td_x_asm_{_tag}.SLDASM' is not open\"", await InfoAsync());
        Assert.Empty(await LostAsync(cover.Doc));
        Assert.Contains((await new ReviewService(S).ReviewAsync(cover.Doc)).Checked, c => c.StartsWith("1 external reference(s): 1 out of context (", StringComparison.Ordinal));

        await TestHooks.UpdateExternalReferencesAsync(S, cover.Doc, 1, sk);
        Assert.Contains("\"Status\":\"broken\"}", await InfoAsync());
        Assert.StartsWith($"info {sk}: ", Assert.Single(await LostAsync(cover.Doc)));
    }

    [Fact]
    public async Task Feature_delete_of_a_component_names_the_sketch_of_another_part_that_hangs_on_it()
    {
        // S185 (c): the dry run listed the mates and in-context holders, not the part whose sketch the delete breaks.
        var fm = new FeatureManagementService(S);
        var plate = await PointedAsync("td_y_plate");
        var cover = await PointedAsync("td_y_cover");
        string asm = await AssemblyAsync("td_y_asm");
        string np = await InsertedAsync(asm, plate.Path, 60), other = await InsertedAsync(asm, plate.Path, 120), nc = await InsertedAsync(asm, cover.Path, 0);
        string sk = await TestHooks.SketchOnPointInContextAsync(S, asm, nc, np, "Sketch2");
        string held = $"{nc}: {sk} (Point1@Sketch2 of '{np}')";

        var free = await fm.DeleteAsync(asm, [other], dryRun: true); // the other instance of the same part: nothing hangs on it
        Assert.True(!Said(free).Contains("refer") && !Json(free).Contains("ReferencedBy"), Json(free));
        var dry = await fm.DeleteAsync(asm, [np], dryRun: true);
        Assert.True(Said(dry).Contains(held) && Said(dry).Contains("would lose it"), $"the dry run: '{Said(dry)}'");
        Assert.Contains("ReferencedBy", Json(dry));
        Assert.Empty(await LostAsync(asm)); // the dry run changed nothing

        var real = await fm.DeleteAsync(asm, [np]);
        Assert.True(Said(real).Contains(held) && Said(real).Contains("have lost it"), $"the delete: '{Said(real)}'");
        string inPart = Assert.Single(await LostAsync(cover.Doc)), inAsm = Assert.Single(await LostAsync(asm));
        Assert.StartsWith($"warning {sk}: ", inPart);
        Assert.StartsWith($"warning {nc}: {sk}: ", inAsm);
        Assert.All(new[] { inPart, inAsm }, m => Assert.Contains($"'{np}' is no longer in 'td_y_asm_{_tag}.SLDASM'", m));

        // S304: nothing read of the component outlives it, so the undo brings it back, and the reference with it.
        await fm.UndoAsync(asm);
        await fm.RebuildAsync(asm, force: true);
        Assert.Empty(await LostAsync(asm));
        Assert.Contains("in_context", Json(await fm.InfoAsync(cover.Doc, sk)));
    }

    [Fact]
    public async Task Feature_delete_names_references_across_the_levels_of_the_open_assemblies()
    {
        // S185 (c): a part in a subassembly hangs on a part of the top assembly, and one of the top on it.
        var fm = new FeatureManagementService(S);
        var plate = await PointedAsync("td_z_plate");
        var cover = await PointedAsync("td_z_cover");
        var lid = await PointedAsync("td_z_lid");
        string sub = await AssemblyAsync("td_z_sub"), subPath = Path.Combine(_dir, $"td_z_sub_{_tag}.sldasm");
        string inSub = await InsertedAsync(sub, cover.Path, 0);
        await Docs.SaveAsync(sub, "inPlace", null, false);
        string asm = await AssemblyAsync("td_z_asm");
        string np = await InsertedAsync(asm, plate.Path, 60), ns = await InsertedAsync(asm, subPath, 0), nl = await InsertedAsync(asm, lid.Path, 120);
        string up = await TestHooks.SketchOnPointInContextAsync(S, asm, $"{ns}/{inSub}", np, "Sketch2");
        string down = await TestHooks.SketchOnPointInContextAsync(S, asm, nl, $"{ns}/{inSub}", "Sketch2");
        async Task<string> DryAsync(string doc, string name, bool children = false) => Said(await fm.DeleteAsync(doc, [name], deleteChildren: children, dryRun: true));

        string onPlate = $"{ns}/{inSub}: {up} (Point1@Sketch2 of '{np}')", onCover = $"{nl}: {down} (Point1@Sketch2 of '{ns}/{inSub}')";
        string top = await DryAsync(asm, np);
        Assert.True(top.Contains(onPlate) && !top.Contains(onCover), $"the top's plate: '{top}'");
        // The subassembly goes with the part that hangs on the plate: only the lid is left without.
        string whole = await DryAsync(asm, ns, children: true);
        Assert.True(whole.Contains(onCover) && !whole.Contains(onPlate), $"the subassembly: '{whole}'");
        // From inside it, and in the part itself: the references are listed by the top assembly alone.
        string inner = await DryAsync(sub, inSub, children: true);
        Assert.True(inner.Contains(onCover), $"in the subassembly: '{inner}'");
        string sketch = await DryAsync(plate.Doc, "Sketch2");
        Assert.True(sketch.Contains(onPlate), $"in the part: '{sketch}'");
        Assert.Equal("", await DryAsync(lid.Doc, "Sketch2"));
        await fm.DeleteAsync(plate.Doc, ["Sketch2"]);
        await fm.RebuildAsync(asm, force: true);
        string lost = Assert.Single(await LostAsync(asm));
        Assert.StartsWith($"warning {ns}/{inSub}: {up}: ", lost);
        Assert.Contains($"'{np}' no longer has it", lost);
    }

    // ------------------------------------------------------------------ external references locked (S185 b)

    private Task<AsmComponentSetResult> LockAsync(string asm, string component, bool on) =>
        Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = component, LockExternalRefs = on });

    /// <summary>The "Status" of the external references the result lists, sorted.</summary>
    private static string Statuses(object result) => string.Join(",", System.Text.RegularExpressions.Regex.Matches(Json(result), "\"Status\":\"(\\w+)\"")
        .Select(m => m.Groups[1].Value).Order(StringComparer.Ordinal));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_part_with_its_external_references_locked_keeps_its_shape_and_unlocked_follows_again(bool isVirtual)
    {
        // S185 (b): no tool locked them, and SOLIDWORKS' calls that do return nothing, which a macro reads as False.
        var fm = new FeatureManagementService(S);
        string box = await NewPartAsync("td_l_box");
        await Block(box, [[-20, -10], [20, 10]], 10);
        string asm = await AssemblyAsync("td_l_asm", await SaveAsync(box, "td_l_box"));
        // The cover on the box's side: its outline is the side's, 20 x the box's height.
        string nc = (await Td.PartNewAsync(new AsmPartNewRequest
        {
            Doc = asm, Name = $"td_l_cover_{_tag}", Face = new EntityRef { Type = "face", At = [20, 5, 0] }, DepthMm = 3,
        })).Component;
        if (isVirtual)
        {
            await TestHooks.MakeVirtualAsync(S, asm, nc);
            nc = (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.Select(c => c.Name).Single(n => n.Contains('^'));
        }
        async Task<double> CoverHeightAsync(double box10)
        {
            await fm.DimensionSetAsync(box, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = box10 }]);
            await fm.RebuildAsync(asm, force: true);
            return (await BoxOf(asm, nc)).Size[1];
        }
        Assert.Equal(12, await CoverHeightAsync(12), B);

        var locked = await LockAsync(asm, nc, true);
        Assert.True(Statuses(locked) == "locked", Json(locked));
        Assert.Contains("4 in context", locked.Changed.Single());
        Assert.Equal(12, await CoverHeightAsync(16), B);
        Assert.StartsWith("nothing", (await LockAsync(asm, nc, true)).Changed.Single());

        var unlocked = await LockAsync(asm, nc, false);
        Assert.True(Statuses(unlocked) == "in_context", Json(unlocked));
        Assert.Equal(20, await CoverHeightAsync(20), B);

        // One undo step, in the assembly the call was made in.
        await LockAsync(asm, nc, true);
        await fm.UndoAsync(asm);
        Assert.StartsWith("nothing", (await LockAsync(asm, nc, false)).Changed.Single());
    }

    [Fact]
    public async Task Locking_reaches_every_instance_at_any_level_and_lasts_with_the_file()
    {
        var plate = await PointedAsync("td_m_plate");
        var cover = await PointedAsync("td_m_cover");
        string sub = await AssemblyAsync("td_m_sub"), subPath = Path.Combine(_dir, $"td_m_sub_{_tag}.sldasm");
        string inSub = await InsertedAsync(sub, cover.Path, 0);
        await Docs.SaveAsync(sub, "inPlace", null, false);
        string asm = await AssemblyAsync("td_m_asm");
        string np = await InsertedAsync(asm, plate.Path, 60), ns = await InsertedAsync(asm, subPath, 0), nc = await InsertedAsync(asm, cover.Path, 120);
        string sk = await TestHooks.SketchOnPointInContextAsync(S, asm, $"{ns}/{inSub}", np, "Sketch2");

        var r = await LockAsync(asm, nc, true); // by the other instance than the one that holds it
        Assert.True(Statuses(r) == "locked" && Json(r).Contains(sk), Json(r));
        Assert.Contains($"td_m_cover_{_tag}", Said(r)); // the part's own file changed
        Assert.StartsWith("nothing", (await LockAsync(asm, $"{ns}/{inSub}", true)).Changed.Single());

        // A reference that was cut stays so; it does not keep the others from the lock.
        await LockAsync(asm, nc, false);
        await TestHooks.UpdateExternalReferencesAsync(S, cover.Doc, 1);
        var none = await Assert.ThrowsAsync<SwException>(() => LockAsync(asm, nc, true));
        Assert.True(none.Code == ErrorCodes.InvalidArgument && none.Message.Contains("broken"), none.Message);
        string sk2 = await TestHooks.SketchOnPointInContextAsync(S, asm, nc, np, "Sketch2");
        var mixed = await LockAsync(asm, nc, true);
        Assert.True(Statuses(mixed) == "broken,locked", Json(mixed));
        Assert.True(Said(mixed).Contains("broken") && Said(mixed).Contains(sk), Said(mixed));

        // Locked in the part's file: with its assembly closed, and opened again.
        await Docs.SaveAsync(cover.Doc, "inPlace", null, false);
        await Docs.CloseAsync(asm, save: false, discard: true);
        await Docs.CloseAsync(sub, save: false, discard: true);
        await Docs.CloseAsync(cover.Doc, save: false, discard: false);
        string again = (await new OpenService(S).OpenAsync(cover.Path, readOnly: false, null)).Document.Handle;
        Track(again);
        Assert.Contains("\"Status\":\"locked\"", Json(await new SketchEditService(S).InfoAsync(again, sk2)));
    }

    [Fact]
    public async Task A_lock_is_refused_for_what_holds_no_reference_and_for_a_part_that_is_not_the_server_s()
    {
        var plate = await PointedAsync("td_n_plate");
        var cover = await PointedAsync("td_n_cover");
        string users = Path.Combine(_dir, $"td_n_users_{_tag}.sldprt"), title = $"td_n_users_{_tag}.sldprt";
        File.Copy(cover.Path, users); // written by no call of the server's
        string sub = await AssemblyAsync("td_n_sub", cover.Path), subPath = Path.Combine(_dir, $"td_n_sub_{_tag}.sldasm");
        await Docs.SaveAsync(sub, "inPlace", null, false);
        string asm = await AssemblyAsync("td_n_asm");
        string np = await InsertedAsync(asm, plate.Path, 60), nu = await InsertedAsync(asm, users, 0), ns = await InsertedAsync(asm, subPath, 120);
        async Task<SwException> RefusedAsync(string component, bool on = true) => await Assert.ThrowsAsync<SwException>(() => LockAsync(asm, component, on));

        foreach (bool on in new[] { true, false })
        {
            var free = await RefusedAsync(np, on);
            Assert.True(free.Code == ErrorCodes.InvalidArgument && free.Message.Contains("no external references"), free.Message);
        }
        var whole = await RefusedAsync(ns);
        Assert.True(whole.Code == ErrorCodes.InvalidArgument && whole.Message.Contains("subassembly"), whole.Message);

        string sk = await TestHooks.SketchOnPointInContextAsync(S, asm, nu, np, "Sketch2");
        var notOurs = await RefusedAsync(nu);
        Assert.True(notOurs.Code == ErrorCodes.NotOwned && notOurs.Message.Contains($"td_n_users_{_tag}"), notOurs.Message);
        Assert.Contains("in_context", Json(await new SketchEditService(S).InfoAsync(title, sk)));

        // A suppressed part is not loaded: nothing to read or lock, unless the same call brings it back.
        await Docs.ActivateAsync(title, allowEdit: true);
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = nu, Suppressed = true });
        var gone = await RefusedAsync(nu);
        Assert.True(gone.Code == ErrorCodes.InvalidArgument && gone.Message.Contains("suppressed"), gone.Message);
        var both = await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = nu, Suppressed = false, LockExternalRefs = true });
        Assert.True(Statuses(both) == "locked" && both.Changed.Count == 2, Json(both));
        // Refused after the same call loaded the part: that change goes back.
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = np, Suppressed = true });
        await Assert.ThrowsAsync<SwException>(() => Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = np, Suppressed = false, LockExternalRefs = true }));
        Assert.Equal("suppressed", (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.Single(c => c.Name == np).Suppression);
        await Docs.CloseAsync(asm, save: false, discard: true);
        await Docs.CloseAsync(title, save: false, discard: true);
    }

    // ------------------------------------------------------------------ closing what the server's own call loaded (S230)

    /// <summary>
    /// A part, a mirror part of it saved before the part changed (so opening the mirror loads the part), and an assembly of the
    /// mirror in a top assembly; all closed. The tests open them in a second session, to which none is known.
    /// </summary>
    private async Task<(string Source, string Mirror, string Sub, string Top)> LoadingFilesAsync(string name)
    {
        var chain = await DerivedChainAsync(name);
        string sub = await AssemblyAsync($"{name}_sub", chain[1].Path);
        string top = await AssemblyAsync($"{name}_top", Path.Combine(_dir, $"{name}_sub_{_tag}.sldasm"));
        foreach (string doc in new[] { top, sub, chain[2].Doc, chain[1].Doc }) await Docs.CloseAsync(doc, save: false, discard: true);
        await new FeatureManagementService(S).DimensionSetAsync(chain[0].Doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 24 }]);
        await Docs.CloseAsync(chain[0].Doc, save: true, discard: false);
        Assert.DoesNotContain(await TestHooks.OpenTitlesAsync(S), t => t.Contains(_tag));
        return (chain[0].Path, chain[1].Path, Path.Combine(_dir, $"{name}_sub_{_tag}.sldasm"), Path.Combine(_dir, $"{name}_top_{_tag}.sldasm"));
    }

    private static async Task<DocInfo?> OpenAtAsync(SwSession s, string path) =>
        (await new DocumentService(s).ListAsync()).Documents.SingleOrDefault(d => string.Equals(d.Path, path, StringComparison.OrdinalIgnoreCase));

    private async Task CloseRawAllAsync()
    {
        for (int pass = 0; pass < 3; pass++) // what an open one uses stays loaded
            foreach (string t in (await TestHooks.OpenTitlesAsync(S)).Where(t => t.Contains(_tag))) await TestHooks.CloseRawAsync(S, t);
    }

    [Fact]
    public async Task The_source_a_derived_part_loaded_is_the_server_s_to_close()
    {
        // S230: opened read-only, a mirrored part loaded its source as 'foreign', which stayed open after the part closed and
        // was refused: "is the user's document; the server doesn't close it".
        var s = Fx.VbaSession;
        var docs = new DocumentService(s);
        var f = await LoadingFilesAsync("s230d");
        try
        {
            string mirror = (await new OpenService(s).OpenAsync(f.Mirror, readOnly: true, null)).Document.Handle;
            var source = await OpenAtAsync(s, f.Source);
            Assert.Equal("foreign", source!.Access);
            var closed = await docs.CloseAsync(mirror, save: false, discard: false);
            Assert.NotNull(await OpenAtAsync(s, f.Source));
            await docs.CloseAsync(source.Handle, save: false, discard: false);
            Assert.Null(await OpenAtAsync(s, f.Source));
            Assert.Contains(closed.Warnings ?? [], w => w.Contains($"({source.Handle})") && w.Contains("still open") && w.Contains("doc_close"));
        }
        finally { await CloseRawAllAsync(); }
    }

    [Theory]
    [InlineData("window")]
    [InlineData("changed")]
    public async Task A_document_the_server_loaded_is_not_closed_once_the_user_has_it_in_a_window_or_changed_it(string how)
    {
        var s = Fx.VbaSession;
        var docs = new DocumentService(s);
        var f = await LoadingFilesAsync("s230u");
        try
        {
            // A component has no window until someone opens it; a derived part's source comes with one, the server's.
            string loader = (await new OpenService(s).OpenAsync(how == "window" ? f.Sub : f.Mirror, readOnly: true, null)).Document.Handle;
            string file = how == "window" ? f.Mirror : f.Source;
            var loaded = (await OpenAtAsync(s, file))!;
            if (how == "window") await Docs.ActivateAsync(loaded.Title, allowEdit: false); // by another session: outside this one
            else Assert.True(await TestHooks.SetSaveFlagRawAsync(S, loaded.Title));
            var closed = await docs.CloseAsync(loader, save: false, discard: false);
            Assert.DoesNotContain(closed.Warnings ?? [], w => w.Contains($"({loaded.Handle})"));
            var ex = await Assert.ThrowsAsync<SwException>(() => docs.CloseAsync(loaded.Handle, save: false, discard: true));
            Assert.Equal(ErrorCodes.NotOwned, ex.Code);
            Assert.Contains(how == "window" ? "in a window this server did not open" : "unsaved changes this server did not make", ex.Message);
            Assert.NotNull(await OpenAtAsync(s, file));
        }
        finally { await CloseRawAllAsync(); }
    }

    [Fact]
    public async Task What_a_closed_assembly_of_the_server_s_leaves_open_and_dirty_is_the_server_s_to_close()
    {
        // S230: subassemblies opened while a top assembly had them loaded stayed after it closed, 'foreign' and dirty, and
        // doc_close {discard:true} refused them; SOLIDWORKS was ended to clear them.
        var s = Fx.VbaSession;
        var docs = new DocumentService(s);
        var open = new OpenService(s);
        var f = await LoadingFilesAsync("s230a");
        try
        {
            string top = (await open.OpenAsync(f.Top, false, null)).Document.Handle;
            string sub = (await open.OpenAsync(f.Sub, readOnly: true, null)).Document.Handle;
            await new FeatureManagementService(s).RebuildAsync(top, force: true);
            static (long, DateTime) Mark(string p) => (new FileInfo(p).Length, File.GetLastWriteTimeUtc(p));
            var was = Mark(f.Sub);
            await docs.CloseAsync(top, save: false, discard: true);
            var left = await OpenAtAsync(s, f.Sub);
            Assert.Equal(("foreign", true), (left!.Access, left.Dirty));
            // Its part, held by it, is refused as any other is, and the holder is not called the user's.
            var part = (await OpenAtAsync(s, f.Mirror))!;
            var held = await Assert.ThrowsAsync<SwException>(() => docs.CloseAsync(part.Handle, save: false, discard: true));
            Assert.Contains($"({sub}) uses it", held.Message);
            Assert.DoesNotContain("user's", held.Message + held.Hint);

            Assert.Equal(ErrorCodes.NotOwned, (await Assert.ThrowsAsync<SwException>(() => docs.CloseAsync(sub, save: true, discard: false))).Code);
            Assert.Equal(ErrorCodes.Dirty, (await Assert.ThrowsAsync<SwException>(() => docs.CloseAsync(sub, save: false, discard: false))).Code);
            var closed = await docs.CloseAsync(sub, save: false, discard: true);
            Assert.True(closed.DiscardedChanges);
            Assert.True(File.Exists(closed.BackupPath), $"no copy of what was dropped: {closed.BackupPath}");
            Assert.Equal(was, Mark(f.Sub));
            if (await OpenAtAsync(s, f.Source) is { } source) await docs.CloseAsync(source.Handle, save: false, discard: true);
            Assert.DoesNotContain(await TestHooks.OpenTitlesAsync(S), t => t.Contains(_tag));
        }
        finally { await CloseRawAllAsync(); }
    }

    [Fact]
    public async Task Parts_loaded_by_a_replacement_and_by_an_unsuppression_are_the_server_s_to_close()
    {
        var s = Fx.VbaSession;
        var docs = new DocumentService(s);
        var asm = new AssemblyService(s);
        var one = await BoxAsync("s230r1");
        var two = await BoxAsync("s230r2");
        string file = Path.Combine(_dir, $"s230r_{_tag}.sldasm");
        string made = await AssemblyAsync("s230r", one.Path, one.Path);
        foreach (string doc in new[] { made, one.Doc, two.Doc }) await Docs.CloseAsync(doc, save: false, discard: true);
        try
        {
            string a = (await new OpenService(s).OpenAsync(file, false, null)).Document.Handle;
            await asm.ReplaceAsync(new AsmReplaceRequest { Doc = a, Component = $"s230r1_{_tag}-1", Path = two.Path });
            // Opened by name, so it gets a window, the server's, and stays when the assembly closes.
            Assert.Equal("foreign", (await new OpenService(s).OpenAsync(two.Path, false, null)).Document.Access);
            await asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = a, Component = $"s230r1_{_tag}-2", Suppressed = true });
            await docs.CloseAsync(a, save: true, discard: false);
            await docs.CloseAsync((await OpenAtAsync(s, two.Path))!.Handle, save: false, discard: true);
            Assert.DoesNotContain(await TestHooks.OpenTitlesAsync(S), t => t.Contains(_tag));

            a = (await new OpenService(s).OpenAsync(file, false, null)).Document.Handle;
            Assert.Null(await OpenAtAsync(s, one.Path)); // suppressed in the file: the opening did not load it
            await asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = a, Component = $"s230r1_{_tag}-2", Suppressed = false });
            Assert.Equal("foreign", (await new OpenService(s).OpenAsync(one.Path, false, null)).Document.Access);
            await docs.CloseAsync(a, save: false, discard: true);
            await docs.CloseAsync((await OpenAtAsync(s, one.Path))!.Handle, save: false, discard: true);
            Assert.DoesNotContain(await TestHooks.OpenTitlesAsync(S), t => t.Contains(_tag));
        }
        finally { await CloseRawAllAsync(); }
    }

    [Fact]
    public async Task A_warning_inside_a_subassembly_is_listed_apart_from_errors_by_its_component_path()
    {
        // S179 (d): a warning of an in-context part was listed under errors, named by the subassembly alone.
        var box = await BoxAsync("td_s179_box");
        string sub = await AssemblyAsync("td_s179_sub", box.Path);
        var cover = await Td.PartNewAsync(new AsmPartNewRequest { Doc = sub, Name = $"td_s179_cover_{_tag}", Face = new EntityRef { Type = "face", At = [10, 10, 5] }, DepthMm = 3 });
        await Docs.SaveAsync(sub, "inPlace", null, false);
        string top = await AssemblyAsync("td_s179_top", Path.Combine(_dir, $"td_s179_sub_{_tag}.sldasm"));
        string nsub = (await Asm.ComponentListAsync(top, false, 100, 0)).Components.Single().Name;
        // The hole the cover's outline copies goes: its sketch loses that edge.
        var fm = new FeatureManagementService(S);
        await fm.DeleteAsync(box.Doc, ["Cut-Extrude1"], false, false);

        var r = await fm.RebuildAsync(top, force: true);
        string Seen(IEnumerable<FeatureError> l) => string.Join(" | ", l.Select(e => $"{e.Feature} {e.Error} warning={e.Warning}"));
        Assert.True(r.Errors.Count == 0, $"errors: {Seen(r.Errors)}");
        string path = $"{nsub}/{cover.Component}";
        var told = Assert.Single(r.FeatureWarnings!, e => e.Component == path && e.Type == "Reference");
        Assert.Contains("swSketchErrorExtRefFail", told.Error);
        Assert.Contains(r.FeatureWarnings!, e => e.Component == path && e.Feature == "Sketch1");
        Assert.DoesNotContain(r.FeatureWarnings!, e => e.Feature == nsub);

        var v = await new ReviewService(S).ReviewAsync(top);
        var issues = v.Issues.Where(i => i.Kind == "rebuild_warning").ToList();
        Assert.Contains(issues, i => i.Where == path && i.Message.Contains("swSketchErrorExtRefFail"));
        Assert.Contains(issues, i => i.Where == path && i.Message.StartsWith("'Sketch1'", StringComparison.Ordinal));
        Assert.DoesNotContain(issues, i => i.Where == nsub);
        Assert.Equal(0, v.ErrorCount);
    }

    /// <summary>S180: a 40 × 20 × 10 block (8 000 mm³), a mirror part of it, and a mirror part of that one: each derived from the one before.</summary>
    private async Task<(string Doc, string Path)[]> DerivedChainAsync(string name)
    {
        string a = await NewPartAsync(name);
        await Block(a, [[0, -10], [40, 10]], 10);
        var chain = new List<(string Doc, string Path)> { (a, await SaveAsync(a, name)) };
        for (int i = 0; i < 2; i++)
        {
            var m = await Td.DeriveAsync(new PartDeriveRequest { Doc = chain[^1].Doc, Kind = "mirror", Plane = new EntityRef { Name = "right" } });
            Track(m.NewDoc!);
            chain.Add((m.NewDoc!, m.Path!));
        }
        return [.. chain];
    }

    private async Task<string> VolumesAsync(IEnumerable<(string Doc, string Path)> parts)
    {
        var v = new List<string>();
        foreach (var p in parts) v.Add($"{Math.Round((await new MeasureService(S).MassAsync(p.Doc, null)).VolumeMm3)}");
        return string.Join(", ", v);
    }

    private async Task<List<string>> NeedsRebuildAsync(string doc) =>
        [.. (await new ReviewService(S).ReviewAsync(doc)).Issues.Where(i => i.Kind == "needs_rebuild").Select(i => i.Message)];

    [Fact]
    public async Task A_rebuild_brings_parts_derived_from_another_up_to_date_and_leaves_nothing_waiting()
    {
        // S180: one pass of SOLIDWORKS' rebuild takes a part derived from another before its base's change reaches it: the
        // assembly read needs_rebuild right after a rebuild with no errors, and a derived part could keep its old volume.
        var chain = await DerivedChainAsync("s180");
        string asm = await AssemblyAsync("s180_asm", [.. chain.Reverse().Select(p => p.Path)]);
        var fm = new FeatureManagementService(S);
        var seen = new List<string>();
        bool right = true;
        double depth = 10;
        foreach (bool rebuiltBase in new[] { true, false })
            foreach (bool force in new[] { true, false })
            {
                depth += 5;
                await TestHooks.SetDimensionRawAsync(S, chain[0].Doc, "D1@Boss-Extrude1", depth, rebuild: rebuiltBase);
                Assert.NotEmpty(await NeedsRebuildAsync(asm)); // an assembly that waits is told of
                var r = await fm.RebuildAsync(asm, force);
                var waits = await NeedsRebuildAsync(asm);
                string volumes = await VolumesAsync(chain), want = string.Join(", ", Enumerable.Repeat($"{depth * 800}", 3));
                right &= r.Rebuilt && r.Errors.Count == 0 && r.FeatureWarnings is null && waits.Count == 0 && volumes == want;
                seen.Add($"base rebuilt {rebuiltBase}, doc_rebuild force {force}: rebuilt {r.Rebuilt}, {r.Errors.Count} error(s), " +
                         $"needs_rebuild [{string.Join(" | ", waits)}], volumes {volumes} (want {want})");
            }
        Assert.True(right, string.Join(Environment.NewLine, seen));
    }

    [Fact]
    public async Task A_base_part_waiting_outside_the_assembly_is_named_by_the_rebuild_and_the_review()
    {
        // S180: a changed base that is no component of the assembly is not reached by the assembly's rebuild, forced or not:
        // needs_rebuild stayed whatever was rebuilt, with no word of the part that waits.
        var chain = await DerivedChainAsync("s180b");
        string asm = await AssemblyAsync("s180b_asm", chain[^1].Path);
        var fm = new FeatureManagementService(S);
        await fm.RebuildAsync(asm, force: true);
        Assert.Empty(await NeedsRebuildAsync(asm));
        await TestHooks.SetDimensionRawAsync(S, chain[0].Doc, "D1@Boss-Extrude1", 15, rebuild: false);
        string title = Path.GetFileName(chain[0].Path);

        var r = await fm.RebuildAsync(asm, force: true);
        string wait = Assert.Single(await NeedsRebuildAsync(asm));
        Assert.True(wait.Contains(title, StringComparison.OrdinalIgnoreCase), $"needs_rebuild names no '{title}': {wait}");
        Assert.True((r.Warnings ?? []).Any(w => w.Contains(title, StringComparison.OrdinalIgnoreCase)), $"doc_rebuild: {string.Join(" | ", r.Warnings ?? [])}");

        // What the message says to do clears it.
        await fm.RebuildAsync(chain[0].Doc);
        var after = await fm.RebuildAsync(asm);
        Assert.Empty(await NeedsRebuildAsync(asm));
        Assert.DoesNotContain(after.Warnings ?? [], w => w.Contains("needs a rebuild", StringComparison.Ordinal));
        Assert.Equal("12000, 12000, 12000", await VolumesAsync(chain));
    }
}
