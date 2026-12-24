using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// Assembly structure against a live SOLIDWORKS (skipped without SWMCP_LIVE_TESTS=1): components formed into a
/// subassembly and dissolved again, and a SpeedPak configuration. Oracles: where each component ends up, part quantities.
/// </summary>
public class AssemblyStructureLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), $"swmcp_struct_{Guid.NewGuid():N}");
    private readonly string _tag = Guid.NewGuid().ToString("N")[..6];
    private readonly List<string> _asms = [];

    private DocumentService Docs => new(S);
    private AssemblyService Asm => new(S);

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

    private async Task<string> BoxAsync(string name, double size)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = size, HeightMm = size }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        Directory.CreateDirectory(_dir);
        return (await Docs.SaveAsync(doc, "as", Path.Combine(_dir, $"{name}_{_tag}.sldprt"), false)).SavedTo!;
    }

    private async Task<(string Asm, string[] Names)> AssemblyAsync(params (string Path, double X)[] parts)
    {
        var a = await Docs.NewAsync("assembly", "mmgs", null, $"struct_asm_{_tag}");
        _asms.Add(a.Document.Handle);
        var names = new List<string>();
        foreach (var (path, x) in parts)
            names.Add((await Asm.InsertAsync(new AsmInsertRequest { Doc = a.Document.Handle, Path = path, OriginMm = [x, 0, 0], Fixed = true })).Component.Name);
        Directory.CreateDirectory(_dir);
        await Docs.SaveAsync(a.Document.Handle, "as", Path.Combine(_dir, $"struct_asm_{_tag}.sldasm"), false);
        return (a.Document.Handle, names.ToArray());
    }

    [Fact]
    public async Task Two_components_form_a_subassembly_and_dissolve_back_with_the_same_parts()
    {
        string small = await BoxAsync("st_small", 20);
        string big = await BoxAsync("st_big", 40);
        var (asm, n) = await AssemblyAsync((small, 0), (small, 50), (big, 120));

        var f = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = [n[0], n[1]] });
        Assert.Equal([$"{f.Subassembly}/{n[0]}", $"{f.Subassembly}/{n[1]}"], f.Moved); // S298: the names the next call takes
        Assert.Contains(f.Checks, c => c.Contains("moved into", StringComparison.Ordinal));
        TestContext.Current.SendDiagnosticMessage(string.Join(" | ", f.Checks));
        Assert.Contains(f.Subassembly, f.TopLevel);
        Assert.Contains(n[2], f.TopLevel);
        Assert.DoesNotContain(n[0], f.TopLevel);
        Assert.Equal(2, f.PartQuantities[$"st_small_{_tag}.sldprt"]);
        Assert.Equal(1, f.PartQuantities[$"st_big_{_tag}.sldprt"]);

        var d = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "dissolve", Components = [f.Subassembly] });
        Assert.DoesNotContain(f.Subassembly, d.TopLevel);
        Assert.Equal(3, d.TopLevel.Count);
        Assert.Equal(2, d.PartQuantities[$"st_small_{_tag}.sldprt"]);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "dissolve", Components = [n[2]] }))).Code); // a part, not a subassembly
    }

    private static EntityRef Plane(string component, string plane) => new() { Component = component, Name = plane };

    /// <summary>
    /// Five instances of one 20 mm box along x, the first fixed, the others free, each held to the one before it by three
    /// mates of their planes (a distance and two coincident): places by hand, 40 mm apart.
    /// </summary>
    private async Task<(string Asm, string[] Names)> ChainAsync()
    {
        string small = await BoxAsync("st_chain", 20);
        var a = await Docs.NewAsync("assembly", "mmgs", null, $"struct_asm_{_tag}");
        _asms.Add(a.Document.Handle);
        string asm = a.Document.Handle;
        var n = new List<string>();
        for (int i = 0; i < 5; i++)
            n.Add((await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = small, OriginMm = [i * 40, 0, 0], Fixed = i == 0 })).Component.Name);
        for (int i = 1; i < 5; i++)
        {
            await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "distance", A = Plane(n[i - 1], "right"), B = Plane(n[i], "right"), DistanceMm = 40 });
            await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "coincident", A = Plane(n[i - 1], "top"), B = Plane(n[i], "top") });
            await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "coincident", A = Plane(n[i - 1], "front"), B = Plane(n[i], "front") });
        }
        await Docs.SaveAsync(asm, "as", Path.Combine(_dir, $"struct_asm_{_tag}.sldasm"), false);
        return (asm, [.. n]);
    }

    [Fact]
    public async Task Instances_renumbered_inside_the_new_subassembly_are_found_in_it()
    {
        // S244: the four become st_chain-1.. inside the subassembly, so their old names are not there.
        var (asm, n) = await ChainAsync();
        string file = Path.Combine(_dir, $"st_sub_{_tag}.sldasm");
        var f = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = n[1..], SaveTo = file });
        TestContext.Current.SendDiagnosticMessage($"{f.Subassembly}: {string.Join(", ", f.Moved)} | {string.Join(" | ", f.Checks)}");
        Assert.True(File.Exists(file));
        Assert.Equal(file, f.SavedTo, ignoreCase: true);
        Assert.Equal(2, f.TopLevel.Count);
        Assert.Contains(n[0], f.TopLevel);
        Assert.Contains(f.Subassembly, f.TopLevel);
        Assert.Equal(5, f.PartQuantities[$"st_chain_{_tag}.sldprt"]);
        var all = (await Asm.ComponentListAsync(asm, true, 100, 0)).Components;
        Assert.Equal(4, f.Moved.Count);
        for (int i = 1; i < 5; i++) // in the order asked for, each where it stood
            Assert.Equal(i * 40, all.Single(c => c.Name == f.Moved[i - 1]).OriginMm![0], 3);
        Assert.Equal(0, (await Asm.MateListAsync(asm)).InError);
    }

    [Fact]
    public async Task A_form_that_cannot_be_saved_is_dissolved_and_leaves_the_assembly_as_it_was()
    {
        // S244: a folder has the file's name, so SOLIDWORKS cannot write it after the components moved.
        var (asm, n) = await ChainAsync();
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = n[2], Fixed = true });
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = n[3], Suppressed = true });
        var was = (await Asm.ComponentListAsync(asm, true, 100, 0)).Components;
        var mates = await Asm.MateListAsync(asm);
        string file = Path.Combine(_dir, $"st_taken_{_tag}.sldasm");
        Directory.CreateDirectory(file);
        var e = await Assert.ThrowsAsync<SwException>(() =>
            Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = n[1..4], SaveTo = file }));
        TestContext.Current.SendDiagnosticMessage(e.ToAgentText());
        var now = (await Asm.ComponentListAsync(asm, true, 100, 0)).Components;
        static string Row(AsmComponentInfo c) => $"{Math.Round(c.OriginMm![0], 3)} {c.Fixed} {c.Suppression}";
        Assert.Equal(was.Select(Row).Order(), now.Select(Row).Order());
        Assert.All(now, c => Assert.DoesNotContain("/", c.Name, StringComparison.Ordinal));
        var after = await Asm.MateListAsync(asm);
        Assert.Equal((mates.Total, mates.InError), (after.Total, after.InError));
        Assert.Equal(ErrorCodes.IoError, e.Code);
        Assert.Contains("was dissolved. The components' places, fixed states, suppression and mates are as they were.", e.Message, StringComparison.Ordinal);
        Assert.Contains($"{n[1]} → ", e.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_saveTo_that_exists_is_refused_before_anything_changes()
    {
        string small = await BoxAsync("st_there", 20);
        var (asm, n) = await AssemblyAsync((small, 0), (small, 50), (small, 100));
        string there = Path.Combine(_dir, $"st_there_{_tag}.sldasm");
        File.WriteAllText(there, "x");
        Assert.Equal(ErrorCodes.IoError, (await Assert.ThrowsAsync<SwException>(() =>
            Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = n[..2], SaveTo = there }))).Code);
        Assert.Equal(n.Order(), (await Asm.ComponentListAsync(asm, true, 100, 0)).Components.Select(c => c.Name).Order());
        Assert.Equal("x", File.ReadAllText(there));
    }

    [Fact]
    public async Task Virtual_parts_SOLIDWORKS_renames_are_followed_in_and_out_of_a_subassembly()
    {
        // S244: "X^asm" becomes "Copy of X^sub" inside, and again when dissolved.
        string small = await BoxAsync("st_virt", 20);
        var (asm, n) = await AssemblyAsync((small, 0), (small, 50), (small, 100));
        await TestHooks.MakeVirtualAsync(S, asm, n[0]);
        var v = (await Asm.ComponentListAsync(asm, false, 100, 0)).Components.OrderBy(c => c.OriginMm![0]).Select(c => c.Name).ToArray();
        var f = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = v[1..] });
        TestContext.Current.SendDiagnosticMessage(string.Join(" | ", f.Checks));
        Assert.Equal(2, f.Moved.Count);
        Assert.Equal(3, f.PartQuantities.Values.Sum());
        var d = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "dissolve", Components = [f.Subassembly] });
        TestContext.Current.SendDiagnosticMessage(string.Join(" | ", d.Checks));
        Assert.Equal(2, d.Moved.Count);
        Assert.All(d.Moved, m => Assert.Contains(m, d.TopLevel)); // the names they have now
        Assert.Equal(3, d.TopLevel.Count);
    }

    /// <summary>A fixed block and two plates over it, each held by a distance mate to the block's top: 40 and 70 mm.</summary>
    private async Task<(string Asm, string[] Names)> PlatesAsync()
    {
        string block = await BoxAsync("st_block", 60), plate = await BoxAsync("st_plate", 30);
        var a = await Docs.NewAsync("assembly", "mmgs", null, $"struct_asm_{_tag}");
        string asm = a.Document.Handle;
        _asms.Add(asm);
        var n = new List<string>();
        foreach (var (path, y) in new[] { (block, 0), (plate, 60), (plate, 90) })
            n.Add((await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = path, OriginMm = [0, y, 0], Fixed = y == 0 })).Component.Name);
        var top = new EntityRef { Component = n[0], At = [0, 10, 0] };
        await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "distance", A = Plane(n[1], "top"), B = top, DistanceMm = 40 });
        await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "distance", A = Plane(n[2], "top"), B = top, DistanceMm = 70 });
        Assert.Equal((0, null), await FaultsAsync(asm));
        return (asm, [.. n]);
    }

    private async Task<(int InError, int? InWarning)> FaultsAsync(string asm)
    {
        var m = await Asm.MateListAsync(asm);
        return (m.InError, m.InWarning);
    }

    [Fact]
    public async Task A_form_names_the_mates_it_breaks_and_the_way_that_mends_them()
    {
        // S325: two parallel distances to one rigid subassembly over-define it, and the result said nothing.
        var (asm, n) = await PlatesAsync();
        var f = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = n[1..] });
        string said = string.Join(" | ", f.Warnings ?? []);
        TestContext.Current.SendDiagnosticMessage(said);
        var mates = (await Asm.MateListAsync(asm)).Mates;
        Assert.Equal([51, 51], mates.Select(m => m.Error));
        Assert.True(mates.All(m => said.Contains($"'{m.Name}'", StringComparison.Ordinal)), $"warnings: {said}; mates in error: {string.Join(", ", mates.Select(m => m.Name))}");
        Assert.Contains($"asm_component_set {{component:'{f.Subassembly}', flexible:true}}", said, StringComparison.Ordinal);
        Assert.Equal(mates.Select(m => (m.Name, 51, (bool?)true)), f.FeatureErrors!.Select(e => (e.Feature, e.Code, e.Warning)));

        // The way it names holds, and a dissolve that breaks nothing says nothing.
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = f.Subassembly, Flexible = true });
        Assert.Equal((0, null), await FaultsAsync(asm));
        var d = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "dissolve", Components = [f.Subassembly] });
        Assert.Null(d.Warnings);
        Assert.Null(d.FeatureErrors);
        Assert.Equal((0, null), await FaultsAsync(asm));
    }

    [Fact]
    public async Task A_mate_in_error_before_the_move_is_told_apart_from_one_the_move_broke()
    {
        // S325: plate 1 fixed at 40 mm, its mate then set to 45.
        var (asm, n) = await PlatesAsync();
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = n[1], Fixed = true });
        string dim = (await Asm.MateListAsync(asm)).Mates.Single(m => m.DistanceMm == 40).Dimension!;
        await TestHooks.SetDimensionRawAsync(S, asm, dim, 45);
        Assert.Equal((1, null), await FaultsAsync(asm));
        var f = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = n[1..] });
        TestContext.Current.SendDiagnosticMessage(string.Join(" | ", f.Warnings ?? []));
        var mates = (await Asm.MateListAsync(asm)).Mates;
        string old = mates.Single(m => m.DistanceMm == 45).Name, broke = mates.Single(m => m.DistanceMm == 70).Name;
        var now = Assert.Single(f.Warnings ?? [], w => w.Contains($"'{broke}'", StringComparison.Ordinal));
        Assert.DoesNotContain($"'{old}'", now, StringComparison.Ordinal);
        Assert.Contains(f.Warnings!, w => w.Contains($"'{old}'", StringComparison.Ordinal) && w.Contains("before this call", StringComparison.Ordinal));
        Assert.Equal([old, broke], f.FeatureErrors!.Select(e => e.Feature));

        // Dissolved, the second one holds again; the first is still told as from before.
        var d = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "dissolve", Components = [f.Subassembly] });
        TestContext.Current.SendDiagnosticMessage(string.Join(" | ", d.Warnings ?? []));
        Assert.Equal((1, null), await FaultsAsync(asm));
        Assert.Contains("before this call", Assert.Single(d.Warnings ?? []), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_dissolve_names_the_mates_to_the_subassembly_s_own_planes_that_go_with_it()
    {
        // S325: SOLIDWORKS deletes them, those inside the subassembly and those of the assembly, and the result said nothing.
        string block = await BoxAsync("st_block", 60), plate = await BoxAsync("st_plate", 30);
        string sd = (await Docs.NewAsync("assembly", "mmgs", null, $"st_own_{_tag}")).Document.Handle;
        _asms.Add(sd);
        string p = (await Asm.InsertAsync(new AsmInsertRequest { Doc = sd, Path = plate, OriginMm = [0, 0, 0], Fixed = false })).Component.Name;
        string q = (await Asm.InsertAsync(new AsmInsertRequest { Doc = sd, Path = plate, OriginMm = [0, 30, 0], Fixed = false })).Component.Name;
        string inside = (await Asm.MateAddAsync(new AsmMateRequest { Doc = sd, Type = "coincident", A = Plane(p, "top"), B = new EntityRef { Name = "top" } })).Mate.Name;
        await Asm.MateAddAsync(new AsmMateRequest { Doc = sd, Type = "distance", A = Plane(p, "top"), B = Plane(q, "top"), DistanceMm = 30 });
        string file = (await Docs.SaveAsync(sd, "as", Path.Combine(_dir, $"st_own_{_tag}.sldasm"), false)).SavedTo!;
        string asm = (await Docs.NewAsync("assembly", "mmgs", null, $"struct_asm_{_tag}")).Document.Handle;
        _asms.Add(asm);
        string b = (await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = block, OriginMm = [0, 0, 0], Fixed = true })).Component.Name;
        string s = (await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = file, OriginMm = [0, 50, 0], Fixed = false })).Component.Name;
        string outside = (await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "distance", A = Plane(s, "top"), B = Plane(b, "top"), DistanceMm = 50 })).Mate.Name;
        await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "coincident", A = Plane($"{s}/{p}", "front"), B = Plane(b, "front") });

        var d = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "dissolve", Components = [s] });
        TestContext.Current.SendDiagnosticMessage(string.Join(" | ", d.Warnings ?? []));
        Assert.Equal(["coincident", "distance"], (await Asm.MateListAsync(asm)).Mates.Select(m => m.Type).Order()); // the two between components
        string told = Assert.Single(d.Warnings ?? []);
        Assert.Contains("2 mate(s)", told, StringComparison.Ordinal);
        Assert.Contains($"'{outside}'", told, StringComparison.Ordinal);
        Assert.Contains($"'{inside}' of {s}", told, StringComparison.Ordinal);
    }

    private async Task<DocInfo> LoadedAsync(string path) =>
        (await Docs.ListAsync()).Documents.Single(d => string.Equals(d.Path, path, StringComparison.OrdinalIgnoreCase));

    private static byte[] Bytes(string file)
    {
        using var f = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var m = new MemoryStream();
        f.CopyTo(m);
        return m.ToArray();
    }

    /// <summary>Closes every document of this test, the user's parts too, dropping what is unsaved.</summary>
    private async Task CloseAllRawAsync()
    {
        for (int pass = 0; pass < 3; pass++)
            foreach (var d in (await Docs.ListAsync()).Documents.Where(d => d.Path?.StartsWith(_dir, StringComparison.OrdinalIgnoreCase) == true))
                await TestHooks.CloseRawAsync(S, d.Title);
    }

    [Fact]
    public async Task A_form_saved_to_a_file_leaves_the_files_of_its_parts_as_they_were()
    {
        // S298 (a): SaveVirtualComponent wrote every part inside that was marked unsaved, the user's too, and said nothing.
        string own = await BoxAsync("st_own", 20), marked = await BoxAsync("st_marked", 20);
        string users = Path.Combine(_dir, $"st_users_{_tag}.sldprt");
        await TestHooks.SaveCopyRawAsync(S, (await LoadedAsync(own)).Handle, users);
        var (asm, n) = await AssemblyAsync((own, 0), (marked, 50), (users, 100), (marked, 150));
        string top = Path.Combine(_dir, $"struct_asm_{_tag}.sldasm"), sub = Path.Combine(_dir, $"st_sub_{_tag}.sldasm");
        try
        {
            await new FeatureManagementService(S).RebuildAsync(asm, force: true);
            var mine = await LoadedAsync(own);
            var theirs = await LoadedAsync(users);
            Assert.Equal(("owned", "foreign"), (mine.Access, theirs.Access));
            await TestHooks.SetDimensionRawAsync(S, mine.Handle, "D1@Boss-Extrude1", 15);
            await TestHooks.SetDimensionRawAsync(S, theirs.Handle, "D1@Boss-Extrude1", 15, asUser: true);
            string[] files = [own, marked, users];
            foreach (string f in files) Assert.True((await LoadedAsync(f)).Dirty, f);
            var was = files.ToDictionary(f => f, Bytes);

            var r = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = n[..3], SaveTo = sub });
            string said = System.Text.Json.JsonSerializer.Serialize(r);
            TestContext.Current.SendDiagnosticMessage(said);
            var written = files.Where(f => !was[f].SequenceEqual(Bytes(f))).Select(Path.GetFileName).ToList();
            Assert.True(written.Count == 0, $"written: {string.Join(", ", written)}; {said}");
            Assert.Contains($"3 component(s) moved into {r.Subassembly}", r.Checks); // S315 (b): the name before the save
            foreach (string f in files)
            {
                Assert.True((await LoadedAsync(f)).Dirty, $"{f} reads saved");
                Assert.Contains(r.Checks, c => c.Contains("not saved", StringComparison.Ordinal) && c.Contains(Path.GetFileName(f), StringComparison.OrdinalIgnoreCase));
            }
            Assert.Equal("owned", (await LoadedAsync(sub)).Access);

            // What was written is whole: the assembly opened again finds the subassembly and each part at its place.
            await Docs.SaveAsync(asm, "inPlace", null, false);
            await CloseAllRawAsync();
            var o = await new OpenService(S).OpenAsync(top, false, null);
            _asms.Add(o.Document.Handle);
            var all = (await Asm.ComponentListAsync(o.Document.Handle, true, 100, 0)).Components;
            Assert.All(all, c => Assert.Equal("resolved", c.Suppression));
            for (int i = 0; i < 3; i++) Assert.Equal(i * 50, all.Single(c => c.Name == r.Moved[i]).OriginMm![0], 3);
        }
        finally { await CloseAllRawAsync(); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task The_names_in_moved_are_taken_by_the_next_call(bool saved)
    {
        // S298 (b): "part-1" was given for "sub-1/part-1", which is also the name of an instance left at the top level.
        string small = await BoxAsync("st_name", 20), virt = await BoxAsync("st_nvirt", 20);
        var (asm, n) = await AssemblyAsync((small, 0), (small, 50), (virt, 100));
        await TestHooks.MakeVirtualAsync(S, asm, n[2]);
        async Task<List<AsmComponentInfo>> All() => [.. (await Asm.ComponentListAsync(asm, true, 100, 0)).Components];
        string v = (await All()).Single(c => Math.Abs(c.OriginMm![0] - 100) < 1e-3).Name;
        string? file = saved ? Path.Combine(_dir, $"st_named_{_tag}.sldasm") : null;

        async Task Usable(IReadOnlyList<string> moved)
        {
            Assert.Equal(2, moved.Count);
            for (int i = 0; i < 2; i++)
            {
                var c = (await All()).SingleOrDefault(c => c.Name == moved[i]);
                Assert.True(c is not null, $"no component '{moved[i]}' of {string.Join(", ", (await All()).Select(x => x.Name))}");
                Assert.Equal(50 * (i + 1), c.OriginMm![0], 3);
                Assert.Equal(6, (await new InspectService(S).FaceListAsync(asm, new EntityFilter { Component = moved[i] }, 50, 0)).Total);
                await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = moved[i], Suppressed = true });
                Assert.Equal(moved[i], Assert.Single(await All(), c => c.Suppression == "suppressed").Name);
                await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = moved[i], Suppressed = false });
            }
        }

        var f = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = [n[1], v], SaveTo = file });
        TestContext.Current.SendDiagnosticMessage(string.Join(", ", f.Moved) + " | " + string.Join(" | ", f.Checks));
        await Usable(f.Moved);
        if (saved)
        {
            // The subassembly's file holds the virtual part too: both are there when the assembly is opened again.
            string top = (await Docs.SaveAsync(asm, "inPlace", null, false)).SavedTo!;
            await CloseAllRawAsync();
            asm = (await new OpenService(S).OpenAsync(top, false, null)).Document.Handle;
            _asms.Add(asm);
            await Usable(f.Moved);
        }
        var d = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "dissolve", Components = [f.Subassembly] });
        TestContext.Current.SendDiagnosticMessage(string.Join(", ", d.Moved) + " | " + string.Join(" | ", d.Checks));
        await Usable([.. d.Moved.OrderBy(m => m.Contains("nvirt", StringComparison.Ordinal))]);
    }

    private Task<AsmComponentSetResult> SaveOutAsync(string asm, string component, string file) =>
        Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = component, SaveAs = file });

    private async Task<string> MatesAsync(string asm) => string.Join("; ", (await Asm.MateListAsync(asm)).Mates
        .Select(m => $"{m.Name} {m.Type} {m.Error} {m.DistanceMm}").Order(StringComparer.Ordinal));

    [Fact]
    public async Task A_virtual_part_is_saved_to_a_file_of_its_own_with_its_instances_and_mates()
    {
        // S186 (c): no tool did it; vba_run's Component2.SaveVirtualComponent did.
        string small = await BoxAsync("st_sv_small", 20), virt = await BoxAsync("st_sv_virt", 20);
        var (asm, n) = await AssemblyAsync((small, 0), (virt, 50));
        await TestHooks.MakeVirtualAsync(S, asm, n[1]);
        async Task<List<AsmComponentInfo>> All() => [.. (await Asm.ComponentListAsync(asm, true, 100, 0)).Components];
        var first = (await All()).Single(c => c.Name.Contains('^'));
        // A second instance of the virtual part, free, mated to the first.
        var second = (await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = first.Path!, OriginMm = [100, 0, 0] })).Component.Name;
        await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "coincident", A = Plane(first.Name, "top"), B = Plane(second, "top") });
        await Asm.MateAddAsync(new AsmMateRequest { Doc = asm, Type = "distance", A = Plane(first.Name, "right"), B = Plane(second, "right"), DistanceMm = 50 });
        string top = (await Docs.SaveAsync(asm, "inPlace", null, false)).SavedTo!;
        string mates = await MatesAsync(asm);
        var before = await All();
        Assert.Equal(2, before.Count(c => c.Name.Contains('^')));
        byte[] assembly = Bytes(top), other = Bytes(small);

        string file = Path.Combine(_dir, $"st_saved_{_tag}.sldprt");
        var r = await SaveOutAsync(asm, first.Name, Path.ChangeExtension(file, null));
        TestContext.Current.SendDiagnosticMessage(System.Text.Json.JsonSerializer.Serialize(r));
        Assert.True(File.Exists(file));
        Assert.Equal(assembly, Bytes(top));
        Assert.Equal(other, Bytes(small));
        var after = await All();
        var saved = after.Where(c => string.Equals(c.Path, file, StringComparison.OrdinalIgnoreCase)).ToList();
        Assert.Equal(2, saved.Count);
        Assert.DoesNotContain(after, c => c.Name.Contains('^'));
        foreach (var c in saved) Assert.Contains(before, b => Math.Abs(b.OriginMm![0] - c.OriginMm![0]) < 1e-3);
        Assert.Contains(r.Component.Name, saved.Select(c => c.Name));
        Assert.Equal(mates, await MatesAsync(asm));
        Assert.Contains(r.Warnings ?? [], w => w.Contains("not saved", StringComparison.Ordinal));
        var rebuilt = await new FeatureManagementService(S).RebuildAsync(asm, force: true);
        Assert.Empty(rebuilt.Errors);
        Assert.Null(rebuilt.FeatureWarnings);
        Assert.Contains((await Docs.ListAsync()).Documents, d => d.Title.StartsWith($"st_saved_{_tag}", StringComparison.OrdinalIgnoreCase) && d.Access == "owned");
        // What was written is whole: saved, closed and opened again.
        await Docs.SaveAsync(asm, "inPlace", null, false);
        await CloseAllRawAsync();
        asm = (await new OpenService(S).OpenAsync(top, false, null)).Document.Handle;
        _asms.Add(asm);
        Assert.Equal(mates, await MatesAsync(asm));
        Assert.Equal(2, (await All()).Count(c => string.Equals(c.Path, file, StringComparison.OrdinalIgnoreCase)));
        await CloseAllRawAsync();
    }

    [Fact]
    public async Task A_virtual_subassembly_and_a_part_inside_one_are_saved_to_files_of_their_own()
    {
        string own = await BoxAsync("st_sv_own", 20), virt = await BoxAsync("st_sv_in", 20), deep = await BoxAsync("st_sv_deep", 20);
        var (asm, n) = await AssemblyAsync((own, 0), (virt, 50), (deep, 100));
        await TestHooks.MakeVirtualAsync(S, asm, n[1]);
        await TestHooks.MakeVirtualAsync(S, asm, n[2]);
        async Task<List<AsmComponentInfo>> All() => [.. (await Asm.ComponentListAsync(asm, true, 100, 0)).Components];
        string At(List<AsmComponentInfo> all, double x) => all.Single(c => Math.Abs(c.OriginMm![0] - x) < 1e-3 && !c.Name.EndsWith("-sub", StringComparison.Ordinal) && c.Path!.EndsWith(".sldprt", StringComparison.OrdinalIgnoreCase)).Name;
        var all = await All();
        var f = await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = [n[0], At(all, 100)] });
        try
        {
            var mine = await LoadedAsync(own);
            await TestHooks.SetDimensionRawAsync(S, mine.Handle, "D1@Boss-Extrude1", 15);
            byte[] was = Bytes(own);

            // A virtual part inside a virtual subassembly.
            string inner = At(await All(), 100);
            Assert.Contains('/', inner);
            string part = Path.Combine(_dir, $"st_inner_{_tag}.sldprt");
            var p = await SaveOutAsync(asm, inner, part);
            TestContext.Current.SendDiagnosticMessage(System.Text.Json.JsonSerializer.Serialize(p));
            Assert.True(File.Exists(part));
            Assert.StartsWith(f.Subassembly + "/", p.Component.Name);
            Assert.Equal(100, p.Component.OriginMm![0], 3);
            Assert.Equal(was, Bytes(own));

            // The virtual subassembly itself: its own file only, not the unsaved part inside it (S298).
            string sub = Path.Combine(_dir, $"st_vsub_{_tag}.sldasm");
            var r = await SaveOutAsync(asm, f.Subassembly, sub);
            TestContext.Current.SendDiagnosticMessage(System.Text.Json.JsonSerializer.Serialize(r));
            Assert.True(File.Exists(sub));
            Assert.Equal(was, Bytes(own));
            Assert.Equal(sub, r.SavedTo, ignoreCase: true);
            Assert.Contains(r.Changed, c => c.Contains("unsaved", StringComparison.Ordinal));
            var after = await All();
            Assert.Equal(sub, after.Single(c => c.Name == r.Component.Name).Path, ignoreCase: true);
            Assert.DoesNotContain('^', r.Component.Name);
            Assert.Contains(after, c => c.Name.StartsWith(r.Component.Name + "/", StringComparison.Ordinal) && string.Equals(c.Path, part, StringComparison.OrdinalIgnoreCase));

            // A virtual part inside a subassembly with a file of the server's.
            string nested = after.Single(c => Math.Abs(c.OriginMm![0] - 50) < 1e-3 && c.Name.Contains('^')).Name;
            await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = [nested] });
            var formed = (await All()).Single(c => Math.Abs(c.OriginMm![0] - 50) < 1e-3 && c.Path!.EndsWith(".sldprt", StringComparison.OrdinalIgnoreCase));
            var again = await SaveOutAsync(asm, formed.Name, Path.Combine(_dir, $"st_formed_{_tag}.sldprt"));
            Assert.DoesNotContain('^', again.Component.Name.Split('/')[^1]);
            var rebuilt = await new FeatureManagementService(S).RebuildAsync(asm, force: true);
            Assert.Empty(rebuilt.Errors);
        }
        finally { await CloseAllRawAsync(); }
    }

    [Fact]
    public async Task Saving_a_component_out_is_refused_before_anything_changes()
    {
        string small = await BoxAsync("st_rf_small", 20), virt = await BoxAsync("st_rf_virt", 20);
        var (asm, n) = await AssemblyAsync((small, 0), (virt, 50));
        await TestHooks.MakeVirtualAsync(S, asm, n[1]);
        async Task<List<AsmComponentInfo>> All() => [.. (await Asm.ComponentListAsync(asm, true, 100, 0)).Components];
        string v = (await All()).Single(c => c.Name.Contains('^')).Name;
        string file = Path.Combine(_dir, $"st_rf_{_tag}.sldprt");
        async Task Refused(string component, string to, string code, string said)
        {
            var e = await Assert.ThrowsAsync<SwException>(() => SaveOutAsync(asm, component, to));
            Assert.True(e.Code == code && e.ToAgentText().Contains(said, StringComparison.Ordinal), e.ToAgentText());
        }

        await Refused(n[0], file, ErrorCodes.InvalidArgument, "not a virtual component");
        byte[] was = Bytes(small);
        await Refused(v, small, ErrorCodes.IoError, "replaces no file");
        Assert.Equal(was, Bytes(small));
        await Refused(v, Path.ChangeExtension(file, ".sldasm"), ErrorCodes.InvalidArgument, ".sldprt path");
        foreach (var q in new AsmComponentSetRequest[] { new() { Configs = "all" }, new() { Visible = false } })
        {
            var e = await Assert.ThrowsAsync<SwException>(() => Asm.ComponentSetAsync(q with { Doc = asm, Component = v, SaveAs = file }));
            Assert.True(e.Code == ErrorCodes.InvalidArgument && e.Message.Contains("only change", StringComparison.Ordinal), e.Message);
        }
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = v, Suppressed = true });
        await Refused(v, file, ErrorCodes.InvalidArgument, "suppressed");
        await Asm.ComponentSetAsync(new AsmComponentSetRequest { Doc = asm, Component = v, Suppressed = false });
        Assert.False(File.Exists(file));

        // Inside a subassembly that is not the server's: the component is renamed in that file.
        await Asm.StructureAsync(new AsmStructureRequest { Doc = asm, Kind = "form", Components = [v], SaveTo = Path.Combine(_dir, $"st_rf_sub_{_tag}.sldasm") });
        string users = Path.Combine(_dir, $"st_rf_users_{_tag}.sldasm");
        File.Copy(Path.Combine(_dir, $"st_rf_sub_{_tag}.sldasm"), users);
        var (top, _) = (await Docs.NewAsync("assembly", "mmgs", null, $"struct_top_{_tag}"), 0);
        _asms.Add(top.Document.Handle);
        asm = top.Document.Handle;
        await Asm.InsertAsync(new AsmInsertRequest { Doc = asm, Path = users });
        string nested = (await All()).Single(c => c.Name.Contains('/')).Name;
        await Refused(nested, file, ErrorCodes.NotOwned, "renamed in that file");
        Assert.False(File.Exists(file));
        await CloseAllRawAsync();
    }

    [Fact]
    public async Task A_speedpak_configuration_is_added_to_a_saved_assembly()
    {
        string small = await BoxAsync("sp_small", 20);
        var (asm, _) = await AssemblyAsync((small, 0), (small, 50));
        var p = new PropertiesService(S);
        int before = (await p.ConfigListAsync(asm)).Configurations.Count;
        var r = await p.SpeedPakAsync(asm);
        Assert.Contains("SpeedPak", r.Configuration, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(before + 1, r.Configurations.Count);
    }
}
