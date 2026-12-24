using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// Configuration families against a live SOLIDWORKS (skipped without SWMCP_LIVE_TESTS=1): config_table rows (dimensions,
/// suppression, properties, material; components in assemblies), the table read back, a failing table undone, and display
/// states. Oracles: volumes per configuration, values read in each configuration.
/// </summary>
public class ConfigurationLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double V = 1e-3; // mm³
    private static readonly double Hole = Math.PI * 25; // Ø10 hole area, mm²
    private readonly string _dir = Path.Combine(Path.GetTempPath(), $"swmcp_cfg_{Guid.NewGuid():N}");
    private readonly string _tag = Guid.NewGuid().ToString("N")[..6];
    private readonly List<string> _asms = [];

    private PropertiesService P => new(S);
    private SketchService Sk => new(S);
    private FeatureService Fs => new(S);
    private DocumentService Docs => new(S);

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

    /// <summary>A 100 × 60 block, 20 high (D1@Boss-Extrude1), with a Ø10 hole through its centre (Cut-Extrude1).</summary>
    private async Task<string> HoledBlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 10 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        return doc;
    }

    private static ConfigTableRow Row(string name, params (string Column, object Value)[] values) => new()
    {
        Name = name,
        Values = values.ToDictionary(v => v.Column, v => v.Value is string s ? new ConfigCell(null, s) : new ConfigCell(Convert.ToDouble(v.Value), null)),
    };

    private static double Block(double h, bool hole) => 100 * 60 * h - (hole ? Hole * h : 0);

    [Fact]
    public async Task A_material_set_in_one_configuration_stays_out_of_the_others()
    {
        // On SOLIDWORKS 2023 a material set in the active configuration reaches the others; the mass of each, activated, is the oracle.
        string doc = await HoledBlockAsync("cfg_mat");
        string start = (await P.ConfigListAsync(doc)).Active;
        await P.ConfigTableAsync(doc, [Row("Short", ("D1@Boss-Extrude1", 10)), Row("Long", ("D1@Boss-Extrude1", 40))]);
        var far = await P.MaterialSetAsync(doc, "AISI 304", null, "Long"); // not the active one
        Assert.Equal("Long", far.Configuration);
        await P.ConfigActivateAsync(doc, "Short");
        var here = await P.MaterialSetAsync(doc, "AISI 1020", null, "Short"); // the active one, named
        Assert.Null(here.Warnings);
        Assert.Equal("Short", (await P.ConfigListAsync(doc)).Active);
        Assert.Equal(7900, here.DensityKgM3!.Value, 1.0);

        var t = (await P.ConfigTableAsync(doc, null, ["$MATERIAL"])).Rows.ToDictionary(x => x.Configuration);
        Assert.Equal("AISI 304", t["Long"].Values["$MATERIAL"]);
        Assert.Equal("AISI 1020", t["Short"].Values["$MATERIAL"]);
        Assert.Null(t[start].Values["$MATERIAL"]);
        foreach (var (cfg, h, density) in new[] { ("Long", 40.0, 8000.0), (start, 20.0, 1000.0), ("Short", 10.0, 7900.0) })
        {
            await P.ConfigActivateAsync(doc, cfg);
            Assert.Equal(Block(h, true) * 1e-9 * density, (await new MeasureService(S).MassAsync(doc, null)).MassKg, 1e-5);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_material_named_but_not_applied_reads_as_none_and_is_applied_again(bool named)
    {
        // S30, on SOLIDWORKS 2023: after rows A to C, A with a material, the first configuration names that material once
        // activated again, while its mass has the default density. The tools say it has none, and material_set applies it.
        string doc = await HoledBlockAsync("cfg_named");
        string start = (await P.ConfigListAsync(doc)).Active;
        await P.ConfigTableAsync(doc,
            [Row("A", ("D1@Boss-Extrude1", 10), ("$MATERIAL", "AISI 1020")), Row("B", ("D1@Boss-Extrude1", 30)), Row("C", ("D1@Boss-Extrude1", 40))]);
        await P.MaterialSetAsync(doc, "6061 Alloy", null, "C");
        foreach (var c in new[] { "A", "B", "C", start }) await P.ConfigActivateAsync(doc, c);

        var mass = await new MeasureService(S).MassAsync(doc, null);
        Assert.Equal(1000, mass.DensityKgM3, 1.0);
        Assert.Null(mass.Material);
        Assert.Contains(mass.Warnings ?? [], w => w.Contains("'AISI 1020'") && w.Contains(start));

        var set = await P.MaterialSetAsync(doc, "AISI 1020", null, named ? start : null); // named: as the warning says
        Assert.Null(set.Previous);
        // S48 (b): the warning is about the state before the call (why `previous` is absent), not the material it applied.
        var was = Assert.Single(set.Warnings ?? [], w => w.Contains("'AISI 1020'"));
        Assert.Contains("was not applied, so the previous one is reported as none", was);
        Assert.DoesNotContain("is not applied", was);
        Assert.Contains(mass.Warnings ?? [], w => w.Contains("is not applied, so it is reported as none"));
        Assert.Equal(7900, set.DensityKgM3!.Value, 1.0);
        var after = await new MeasureService(S).MassAsync(doc, null);
        Assert.Equal("AISI 1020", after.Material);
        Assert.Equal(Block(20, true) * 1e-9 * 7900, after.MassKg, 1e-5);
    }

    [Fact]
    public async Task A_table_makes_three_sizes_each_with_its_own_volume_and_reads_back()
    {
        string doc = await HoledBlockAsync("cfg_table");
        string start = (await P.ConfigListAsync(doc)).Active;
        var r = await P.ConfigTableAsync(doc,
        [
            Row(start, ("D1@Boss-Extrude1", 20), ("$PRP@PartNo", "B-20")),
            Row("Short", ("D1@Boss-Extrude1", 10), ("$STATE@Cut-Extrude1", "suppressed"), ("$PRP@PartNo", "B-10"), ("$MATERIAL", "AISI 1020")),
            Row("Long", ("D1@Boss-Extrude1", 40), ("$PRP@PartNo", "B-40")),
        ]);
        Assert.Equal(start, r.Active);
        Assert.Equal(["Short", "Long"], r.Created);
        Assert.Equal(Block(20, true), r.Rows[0].VolumeMm3!.Value, V);
        Assert.Equal(Block(10, false), r.Rows[1].VolumeMm3!.Value, V);
        Assert.Equal(Block(40, true), r.Rows[2].VolumeMm3!.Value, V);
        Assert.Equal(Block(10, false) * 1e-9 * 7900, r.Rows[1].MassKg!.Value, 1e-5); // AISI 1020: 7900 kg/m³
        Assert.Equal("suppressed", r.Rows[1].Values["$STATE@Cut-Extrude1"]);
        Assert.Equal(40.0, r.Rows[2].Values["D1@Boss-Extrude1"]);

        // Read mode: the columns that differ, per configuration.
        var t = await P.ConfigTableAsync(doc, null);
        Assert.Contains("D1@Boss-Extrude1", t.Columns);
        Assert.Contains("$STATE@Cut-Extrude1", t.Columns);
        Assert.Contains("$PRP@PartNo", t.Columns);
        Assert.Contains("$MATERIAL", t.Columns);
        var byName = t.Rows.ToDictionary(x => x.Configuration);
        Assert.Equal(10.0, byName["Short"].Values["D1@Boss-Extrude1"]);
        Assert.Equal("unsuppressed", byName["Long"].Values["$STATE@Cut-Extrude1"]);
        Assert.Equal("B-40", byName["Long"].Values["$PRP@PartNo"]);
        Assert.Equal("AISI 1020", byName["Short"].Values["$MATERIAL"]);
        Assert.Null(byName["Long"].Values["$MATERIAL"]); // the material went to its own row only
        Assert.Null(byName[start].Values["$MATERIAL"]);

        // An update of one existing configuration leaves the others alone.
        var u = await P.ConfigTableAsync(doc, [Row("Long", ("D1@Boss-Extrude1", 30))]);
        Assert.Null(u.Created);
        Assert.Equal(Block(30, true), u.Rows[0].VolumeMm3!.Value, V);
        var again = (await P.ConfigTableAsync(doc, null, ["D1@Boss-Extrude1"])).Rows.ToDictionary(x => x.Configuration);
        Assert.Equal(10.0, again["Short"].Values["D1@Boss-Extrude1"]);
        Assert.Equal(20.0, again[start].Values["D1@Boss-Extrude1"]);
        Assert.Equal(30.0, again["Long"].Values["D1@Boss-Extrude1"]);
    }

    /// <summary>A part with three configurations of one length (100, 150, 400), saved, closed and opened again.</summary>
    private async Task<(string Doc, string Start)> ReopenedLengthsAsync(string name)
    {
        string doc = await HoledBlockAsync(name);
        string start = (await P.ConfigListAsync(doc)).Active;
        await P.ConfigTableAsync(doc, [Row(start, ("D1@Boss-Extrude1", 100)), Row("Mid", ("D1@Boss-Extrude1", 150)), Row("Long", ("D1@Boss-Extrude1", 400))]);
        Directory.CreateDirectory(_dir);
        string path = (await Docs.SaveAsync(doc, "as", Path.Combine(_dir, $"{name}_{_tag}.sldprt"), false)).SavedTo!;
        await Docs.CloseAsync(doc, save: false, discard: true);
        var o = await new OpenService(S).OpenAsync(path, false, null);
        Track(o.Document.Handle);
        return (o.Document.Handle, start);
    }

    [Fact]
    public async Task A_dimension_an_equation_drives_is_left_empty_in_a_configuration_not_active_never_read_as_0()
    {
        // S263: a global set per configuration drives the length. SOLIDWORKS gives GetSystemValue3 with another configuration
        // named 0 (GetValue3 the active one's value), reopened or not; the table showed 0 for them, reported ok.
        string part = await HoledBlockAsync("cfg_eq");
        string start = (await P.ConfigListAsync(part)).Active;
        await P.EquationSetAsync(part, "\"L\"", "100mm");
        await P.EquationSetAsync(part, "D1@Boss-Extrude1", "\"L\"");
        await P.ConfigAddAsync(part, "Mid", activate: true);
        await P.ConfigAddAsync(part, "Long", activate: true);
        Assert.Equal(0, await TestHooks.SetGlobalInConfigAsync(S, part, "Mid", "L", 150));
        Assert.Equal(0, await TestHooks.SetGlobalInConfigAsync(S, part, "Long", "L", 400));
        await P.ConfigActivateAsync(part, start);
        Directory.CreateDirectory(_dir);
        string path = (await Docs.SaveAsync(part, "as", Path.Combine(_dir, $"cfg_eq_{_tag}.sldprt"), false)).SavedTo!;
        await Docs.CloseAsync(part, save: false, discard: true);
        var o = await new OpenService(S).OpenAsync(path, false, null);
        string doc = o.Document.Handle;
        Track(doc);

        // The columns that differ: the length is not read outside the active row, so it is no column, and the warning names it.
        var auto = await P.ConfigTableAsync(doc, null);
        Assert.DoesNotContain(auto.Rows.SelectMany(r => r.Values), kv => kv.Key == "D1@Boss-Extrude1" && kv.Value is 0.0);
        Assert.DoesNotContain("D1@Boss-Extrude1", auto.Columns);
        var w = Assert.Single(auto.Warnings ?? [], x => x.Contains("D1@Boss-Extrude1"));
        Assert.Contains("not active", w);

        // Named: the active row read, the others empty (not 0) and named in the warning.
        var named = await P.ConfigTableAsync(doc, null, ["D1@Boss-Extrude1"]);
        var byName = named.Rows.ToDictionary(x => x.Configuration);
        Assert.Equal(100.0, byName[start].Values["D1@Boss-Extrude1"]);
        Assert.Null(byName["Mid"].Values["D1@Boss-Extrude1"]);
        Assert.Null(byName["Long"].Values["D1@Boss-Extrude1"]);
        var wn = Assert.Single(named.Warnings ?? [], x => x.Contains("D1@Boss-Extrude1"));
        Assert.Contains("'Mid'", wn);
        Assert.Contains("'Long'", wn);
        Assert.DoesNotContain($"'{start}'", wn);

        // A read changes nothing: the active configuration kept, the document left clean.
        Assert.Equal(start, named.Active);
        Assert.False(Assert.Single((await Docs.ListAsync()).Documents, d => d.Handle == doc).Dirty);

        // Activated, a configuration's row reads its own length.
        await P.ConfigActivateAsync(doc, "Long");
        var longRow = (await P.ConfigTableAsync(doc, null, ["D1@Boss-Extrude1"])).Rows.Single(r => r.Configuration == "Long");
        Assert.Equal(400.0, longRow.Values["D1@Boss-Extrude1"]);
    }

    [Fact]
    public async Task Config_activate_gives_the_volume_after_the_switch_and_its_change()
    {
        // S269: a switch that changes the model unasked said nothing; the result now carries the volume shown and its change.
        string doc = await HoledBlockAsync("cfg_actvol");
        string start = (await P.ConfigListAsync(doc)).Active;
        await P.ConfigTableAsync(doc, [Row("Short", ("D1@Boss-Extrude1", 10)), Row("Long", ("D1@Boss-Extrude1", 40))]);
        var mass = new MeasureService(S);
        double before = (await mass.MassAsync(doc, null)).VolumeMm3; // the configuration shown now

        foreach (var cfg in new[] { "Short", "Long", start })
        {
            var r = await P.ConfigActivateAsync(doc, cfg);
            double shown = (await mass.MassAsync(doc, null)).VolumeMm3;
            Assert.True(r.VolumeMm3.HasValue, $"config_activate '{cfg}' gave no volumeMm3");
            Assert.Equal(shown, r.VolumeMm3!.Value, V);
            Assert.True(r.VolumeChangeMm3.HasValue, $"config_activate '{cfg}' gave no volumeChangeMm3");
            Assert.Equal(shown - before, r.VolumeChangeMm3!.Value, 2 * V); // each volume is rounded to 0.001 on its own
            before = shown;
        }

        // Block(40) vs Block(20): the oracle by arithmetic, not by the tool.
        var again = await P.ConfigActivateAsync(doc, "Long");
        Assert.Equal(Block(40, true), again.VolumeMm3!.Value, 1e-2);
        Assert.Equal(Block(40, true) - Block(20, true), again.VolumeChangeMm3!.Value, 1e-2);

        // Already active: the volume shown, no change.
        var same = await P.ConfigActivateAsync(doc, "Long");
        Assert.Equal(Block(40, true), same.VolumeMm3!.Value, 1e-2);
        Assert.Equal(0.0, same.VolumeChangeMm3!.Value, V);
    }

    [Fact]
    public async Task Config_activate_on_a_read_only_part_switches_it_and_says_nothing_is_saved()
    {
        // S250: NOT_OWNED on a document this server opened read-only, so another configuration took a close and a reopen.
        Directory.CreateDirectory(_dir);
        string doc = await HoledBlockAsync("cfg_ro");
        string start = (await P.ConfigListAsync(doc)).Active;
        await P.ConfigTableAsync(doc, [Row("Long", ("D1@Boss-Extrude1", 40))]);
        await P.ConfigActivateAsync(doc, start);
        await P.DisplayStateAsync(doc, "add", "Second look", activate: false);
        string path = (await Docs.SaveAsync(doc, "as", Path.Combine(_dir, $"cfg_ro_{_tag}.sldprt"), overwrite: false)).SavedTo!;
        await Docs.CloseAsync(doc, save: false, discard: false);
        byte[] file = File.ReadAllBytes(path);
        string ro = (await new OpenService(S).OpenAsync(path, readOnly: true, null)).Document.Handle;
        Track(ro);

        var r = await P.ConfigActivateAsync(ro, "Long");
        Assert.Equal((start, "Long"), (r.Previous, r.Active));
        Assert.Equal(Block(40, true), r.VolumeMm3!.Value, 1e-2);
        Assert.Contains("'Long' stays active", r.Message);
        Assert.Contains("read-only", r.Message);
        Assert.Equal("Long", (await P.ConfigListAsync(ro)).Active);
        var listed = (await Docs.ListAsync()).Documents.Single(d => d.Handle == ro);
        Assert.Equal(listed.Dirty, r.Dirty);
        Assert.True(!listed.Dirty || listed.DirtyOnlyFrom?.Contains("config_activate", StringComparison.Ordinal) == true, $"dirtyOnlyFrom {listed.DirtyOnlyFrom}");
        await P.ConfigActivateAsync(ro, start);
        var look = await P.DisplayStateAsync(ro, "activate", "Second look");
        Assert.Equal("Second look", look.ActiveDisplayState);
        Assert.Contains("read-only", look.Message);

        // What edits is refused, as before; doc_save {all} leaves it out.
        foreach (var edit in new Func<Task>[] { () => P.ConfigAddAsync(ro, "New"), () => P.ConfigDeleteAsync(ro, "Long"), () => P.DisplayStateAsync(ro, "add", "Third") })
            Assert.Equal(ErrorCodes.NotOwned, (await Assert.ThrowsAsync<SwException>(edit)).Code);
        Assert.Equal(0, (await Docs.SaveManyAsync(null, all: true)).Saved);

        var closed = await Docs.CloseAsync(ro, save: false, discard: false);
        Assert.True(closed.DiscardedChanges is null && !closed.Message!.Contains("unsaved", StringComparison.Ordinal), closed.Message);
        Assert.True(file.AsSpan().SequenceEqual(File.ReadAllBytes(path)), "the file was written");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Config_activate_and_flatten_stay_refused_on_the_user_s_own_document(bool openedReadOnly)
    {
        // S250, the refused side: the user has it open, read-only or not; doc_open {readOnly} of it does not make it the server's.
        Directory.CreateDirectory(_dir);
        string doc = await HoledBlockAsync("cfg_users");
        string start = (await P.ConfigListAsync(doc)).Active;
        await P.ConfigAddAsync(doc, "Other", activate: false);
        string path = Path.Combine(_dir, $"cfg_users_{_tag}.sldprt");
        await TestHooks.SaveCopyRawAsync(S, doc, path);
        string title = await TestHooks.OpenRawAsync(S, path, openedReadOnly);
        try
        {
            var r = await new OpenService(S).OpenAsync(path, readOnly: true, null);
            Assert.Equal("foreign", r.Document.Access);
            string users = r.Document.Handle;
            foreach (var call in new Func<Task>[]
                { () => P.ConfigActivateAsync(users, "Other"), () => P.DisplayStateAsync(users, "activate", "x"), () => new SheetMetalService(S).FlattenAsync(users, true) })
                Assert.Equal(ErrorCodes.NotOwned, (await Assert.ThrowsAsync<SwException>(call)).Code);
            Assert.Equal(start, (await P.ConfigListAsync(users)).Active);
            Assert.False((await Docs.ListAsync()).Documents.Single(d => d.Handle == users).Dirty);
        }
        finally { await TestHooks.CloseRawAsync(S, title); }
    }

    [Fact]
    public async Task A_feature_made_in_a_second_configuration_names_the_ones_it_comes_in_suppressed_in()
    {
        // S283: a cut made with a second configuration active came in suppressed in the first (the default template's
        // configuration suppresses new features, IConfiguration.SuppressNewFeatures): feature_extrude ok, no word.
        string doc = await NewPartAsync("cfg_newfeat");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        string first = (await P.ConfigListAsync(doc)).Active;
        await P.ConfigAddAsync(doc, "Second"); // and active
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 10 }]);
        var cut = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        string name = cut.Feature.Name;

        var inFirst = await P.ConfigActivateAsync(doc, first); // the oracle: the volume there, by arithmetic
        bool suppressed = Math.Abs(inFirst.VolumeMm3!.Value - Block(20, false)) < 1e-2;
        if (!suppressed)
        {
            Assert.Equal(Block(20, true), inFirst.VolumeMm3!.Value, 1e-2);
            Assert.DoesNotContain(cut.Warnings ?? [], w => w.StartsWith("Suppressed in", StringComparison.Ordinal));
            return;
        }
        Assert.Contains(cut.Warnings ?? [], w => w.StartsWith($"Suppressed in '{first}': set to suppress new features.", StringComparison.Ordinal));
        Assert.DoesNotContain(cut.Warnings ?? [], w => w.Contains("'Second'"));

        // The warning's way: unsuppressed in every configuration, the hole is in the first too.
        await new FeatureManagementService(S).SuppressAsync(doc, [name], false, "all");
        Assert.Equal(Block(20, true), (await new MeasureService(S).MassAsync(doc, null)).VolumeMm3, 1e-2);
    }

    /// <summary>The value of the global <paramref name="name"/> with <paramref name="cfg"/> active (mm).</summary>
    private async Task<double?> GlobalInAsync(string doc, string cfg, string name)
    {
        await P.ConfigActivateAsync(doc, cfg);
        return (await P.EquationListAsync(doc)).Equations.Single(e => e.Lhs == name).Value;
    }

    /// <summary>The 100 × 60 × 20 block, its through hole's diameter (D1@Sketch2) driven by the global D, 10 mm.</summary>
    private async Task<(string Doc, string Start)> BoreByGlobalAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var c = await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 10 }]);
        var dia = await new SketchEditService(S).DimensionAddAsync(doc, [new EntityRef { Name = c.Entities[0].Segments[0] }], "diameter", valueMm: 10);
        Assert.Equal("D1@Sketch2", dia.Dimension.Name);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        await P.EquationSetAsync(doc, "D", "10mm");
        await P.EquationSetAsync(doc, "D1@Sketch2", "\"D\"");
        return (doc, (await P.ConfigListAsync(doc)).Active);
    }

    private static double Bored(double dia) => (100 * 60 - Math.PI * dia * dia / 4) * 20;

    [Fact]
    public async Task A_table_of_globals_reads_back_without_activating_and_refuses_what_a_cell_cannot_hold()
    {
        // S65 (s): the values read per configuration after a reopen too, and each refusal before anything is changed.
        var (part, start) = await BoreByGlobalAsync("cfg_globals");
        await P.EquationSetManyAsync(part, [new EquationInput { Lhs = "H", Expression = "20mm" }, new EquationInput { Lhs = "N", Expression = "4" },
            new EquationInput { Lhs = "A", Expression = "30deg" }, new EquationInput { Lhs = "R", Expression = "\"D\" / 2" },
            new EquationInput { Lhs = "D1@Boss-Extrude1", Expression = "\"H\"" }]);

        async Task Refused(string code, string says, string column, object cell)
        {
            var e = await Assert.ThrowsAsync<SwException>(() => P.ConfigTableAsync(part, [Row("X", ("D", 12), (column, cell))]));
            Assert.True(e.Code == code && $"{e.Message} {e.Hint}".Contains(says), $"{column} = {cell}: {e.Code}: {e.Message} {e.Hint}");
        }
        await Refused(ErrorCodes.EntityNotFound, "No dimension or global variable named 'Q'", "Q", 5);
        await Refused(ErrorCodes.EntityNotFound, "Global variables: D, H, N, A, R", "$VALUE@Q@equations", 5);
        await Refused(ErrorCodes.InvalidArgument, "worked out from an expression", "R", 5);
        await Refused(ErrorCodes.InvalidArgument, "equation_set {lhs:'H'", "H", "\"D\" * 2");
        await Refused(ErrorCodes.InvalidArgument, "is a length", "H", "30deg");
        await Refused(ErrorCodes.InvalidArgument, "is a length", "H", "12");
        await Refused(ErrorCodes.InvalidArgument, "write the bare number", "A", 5.5);
        Assert.Equal([start], (await P.ConfigListAsync(part)).Configurations);

        // A design table's own header, inches, a count, an angle, and a dimension beside them.
        var r = await P.ConfigTableAsync(part, [Row("Inch", ("$VALUE@D@equations", "0.5in"), ("h", 30), ("N", 6), ("A", 45)),
            Row("Prop", ("D", 14), ("$PRP@PartNo", "P-14"))]);
        Assert.Equal(["D", "H", "N", "A", "$PRP@PartNo"], r.Columns);
        Assert.Equal(12.7, r.Rows[0].Values["D"]);
        Assert.Equal((100 * 60 - Math.PI * 12.7 * 12.7 / 4) * 30, r.Rows[0].VolumeMm3!.Value, 1e-2);

        Directory.CreateDirectory(_dir);
        string path = (await Docs.SaveAsync(part, "as", Path.Combine(_dir, $"cfg_globals_{_tag}.sldprt"), false)).SavedTo!;
        await Docs.CloseAsync(part, save: false, discard: true);
        string doc = (await new OpenService(S).OpenAsync(path, false, null)).Document.Handle;
        Track(doc);
        var t = await P.ConfigTableAsync(doc, null);
        foreach (string c in new[] { "D", "H", "N", "A" }) Assert.Contains(c, t.Columns);
        Assert.DoesNotContain("R", t.Columns); // one equation for all
        var by = t.Rows.ToDictionary(x => x.Configuration, x => x.Values);
        Assert.Equal([10.0, 20.0, 4.0, 30.0], new[] { "D", "H", "N", "A" }.Select(c => by[start][c]));
        Assert.Equal([12.7, 30.0, 6.0, 45.0], new[] { "D", "H", "N", "A" }.Select(c => by["Inch"][c]));
        Assert.Equal([14.0, 20.0, 4.0, 30.0], new[] { "D", "H", "N", "A" }.Select(c => by["Prop"][c]));
        var named = await P.ConfigTableAsync(doc, null, ["R", "D"]);
        Assert.All(named.Rows, x => Assert.Equal("\"D\" / 2", x.Values["R"]));
        Assert.Equal(start, named.Active);
        Assert.False(Assert.Single((await Docs.ListAsync()).Documents, x => x.Handle == doc).Dirty);
    }

    [Fact]
    public async Task A_table_whose_global_gives_a_dimension_a_value_it_cannot_have_is_undone()
    {
        // S65 (s) with S271: a depth of 0 is refused in silence, the global's row reading 0; and the undo makes the global
        // one equation for every configuration again.
        var (doc, start) = await BoreByGlobalAsync("cfg_global_undo");
        await P.EquationSetAsync(doc, "H", "20mm");
        await P.EquationSetAsync(doc, "D1@Boss-Extrude1", "\"H\"");
        await P.ConfigAddAsync(doc, "Second", activate: true);
        await P.ConfigActivateAsync(doc, start);
        var e = await Assert.ThrowsAsync<SwException>(() => P.ConfigTableAsync(doc, [Row("Second", ("H", 25), ("D", 12)), Row("Flat", ("H", 0))]));
        Assert.True(e.Code == ErrorCodes.VerifyFailed && e.Message.Contains("In 'Flat'") && e.Message.Contains("Nothing was kept"), $"{e.Code}: {e.Message}");
        var list = await P.ConfigListAsync(doc);
        Assert.Equal(start, list.Active);
        Assert.Equal([start, "Second"], list.Configurations.Order(StringComparer.Ordinal));
        foreach (string c in new[] { start, "Second" })
        {
            Assert.Equal(20.0, await GlobalInAsync(doc, c, "H"));
            Assert.Equal(10.0, await GlobalInAsync(doc, c, "D"));
            Assert.Equal(Bored(10), (await new MeasureService(S).MassAsync(doc, null)).VolumeMm3, 1e-2);
        }
        var all = await P.EquationSetAsync(doc, "H", "22mm"); // one for all again: nothing of its own to overwrite
        Assert.DoesNotContain(all.Warnings ?? [], w => w.Contains("overwr"));
    }

    [Fact]
    public async Task An_assembly_table_sets_a_global_variable_per_configuration()
    {
        string asm = (await Docs.NewAsync("assembly", "mmgs", null, $"cfg_gasm_{_tag}")).Document.Handle;
        _asms.Add(asm);
        await P.EquationSetAsync(asm, "Gap", "5mm");
        string start = (await P.ConfigListAsync(asm)).Active;
        var r = await P.ConfigTableAsync(asm, [Row("Wide", ("Gap", 12.5))]);
        Assert.Equal(12.5, r.Rows[0].Values["Gap"]);
        var t = (await P.ConfigTableAsync(asm, null)).Rows.ToDictionary(x => x.Configuration, x => x.Values["Gap"]);
        Assert.Equal(5.0, t[start]);
        Assert.Equal(12.5, t["Wide"]);
    }

    [Fact]
    public async Task A_table_sets_a_global_variable_per_configuration_and_the_bore_it_drives_follows()
    {
        // S65 (s): config_table took no global variable, so a plan's bore D could not be the configured value.
        var (doc, start) = await BoreByGlobalAsync("cfg_global");
        var sizes = new (string Name, double D)[] { (start, 10), ("D12", 12), ("D16", 16), ("D20.5", 20.5), ("D25", 25) };
        var r = await P.ConfigTableAsync(doc, sizes.Select(x => Row(x.Name, ("D", x.D))).ToList());
        Assert.Equal(["D"], r.Columns);
        Assert.Equal(start, r.Active);
        Assert.Equal(4, r.Created!.Count);
        foreach (var (row, x) in r.Rows.Zip(sizes))
        {
            Assert.Equal(x.D, Assert.IsType<double>(row.Values["D"]), 1e-6);
            Assert.Equal(Bored(x.D), row.VolumeMm3!.Value, 1e-2);
        }
        foreach (var x in sizes)
        {
            Assert.Equal(x.D, (await GlobalInAsync(doc, x.Name, "D"))!.Value, 1e-6);
            Assert.Equal(Bored(x.D), (await new MeasureService(S).MassAsync(doc, null)).VolumeMm3, 1e-2);
        }
    }

    [Fact]
    public async Task Equation_set_writes_the_active_configuration_only_with_this_and_names_what_all_overwrites()
    {
        // S252: a global set per configuration (100, 150, 400); equation_set wrote every configuration, ok, no word.
        string part = await HoledBlockAsync("cfg_eqset");
        string start = (await P.ConfigListAsync(part)).Active;
        await P.EquationSetAsync(part, "\"L\"", "100mm");
        await P.EquationSetAsync(part, "D1@Boss-Extrude1", "\"L\"");
        await P.ConfigAddAsync(part, "Mid", activate: true);
        await P.ConfigAddAsync(part, "Long", activate: true);
        Assert.Equal(0, await TestHooks.SetGlobalInConfigAsync(S, part, "Mid", "L", 150));
        Assert.Equal(0, await TestHooks.SetGlobalInConfigAsync(S, part, "Long", "L", 400));
        await P.ConfigActivateAsync(part, "Mid");

        // this: the active configuration only, named; the others keep theirs.
        var one = await P.EquationSetAsync(part, "L", "200mm", "this");
        Assert.Equal(["Mid"], one.Configurations);
        Assert.Contains(one.Checks, c => c.Contains("'Mid' only"));
        Assert.DoesNotContain(one.Warnings ?? [], w => w.Contains("overwr"));
        Assert.Equal(100.0, await GlobalInAsync(part, start, "L"));
        Assert.Equal(400.0, await GlobalInAsync(part, "Long", "L"));
        Assert.Equal(200.0, await GlobalInAsync(part, "Mid", "L"));

        // A new equation with this is refused in a document of several configurations, nothing written.
        var e = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(part, "W", "5mm", "this"));
        Assert.Equal(ErrorCodes.InvalidArgument, e.Code);
        Assert.DoesNotContain((await P.EquationListAsync(part)).Equations, x => x.Lhs == "W");

        // all (the default) over values that differed: each one overwritten named with its old value, all read back.
        var all = await P.EquationSetAsync(part, "L", "250mm");
        Assert.Equal(3, all.Configurations!.Count);
        var w = Assert.Single(all.Warnings ?? [], x => x.Contains("overwr"));
        Assert.Contains($"'{start}' (\"L\" = 100mm)", w);
        Assert.Contains("'Long' (\"L\" = 400mm)", w);
        Assert.DoesNotContain("'Mid'", w);
        Assert.Contains(all.Checks, c => c.Contains("all 3 configurations"));
        Assert.Equal("Mid", (await P.ConfigListAsync(part)).Active);
        foreach (var c in new[] { start, "Mid", "Long" }) Assert.Equal(250.0, await GlobalInAsync(part, c, "L"));
    }

    [Fact]
    public async Task Equation_set_with_this_on_a_row_past_the_first_writes_it_and_says_so()
    {
        // S252 again: SetEquationAndConfigurationOption returns the row's index, so every row past the first read as refused:
        // FEATURE_FAILED "rejected ... though valid" with a restart hint, over a value already written and not put back.
        string part = await HoledBlockAsync("cfg_eqrow");
        string start = (await P.ConfigListAsync(part)).Active;
        await P.EquationSetAsync(part, "\"A\"", "3mm");
        await P.EquationSetAsync(part, "\"L\"", "20mm"); // row 1
        await P.EquationSetAsync(part, "D1@Boss-Extrude1", "\"L\"");
        await P.EquationSetAsync(part, "\"T\"", "5mm"); // row 3, drives nothing
        await P.ConfigAddAsync(part, "Second", activate: true); // just added, active

        var one = await P.EquationSetAsync(part, "L", "18mm", "this");
        Assert.Equal(["Second"], one.Configurations);
        Assert.Contains(one.Checks, c => c.Contains("'Second' only"));
        Assert.Equal(Block(18, true) - Block(20, true), one.VolumeDeltaMm3!.Value, V);
        var zero = await P.EquationSetAsync(part, "T", "0mm", "this");
        Assert.Equal(5.0, zero.Previous!.Value);
        Assert.Equal(0.0, zero.Equation.Value);
        Assert.Equal(18.0, await GlobalInAsync(part, "Second", "L"));
        Assert.Equal(20.0, await GlobalInAsync(part, start, "L"));
        Assert.Equal(5.0, await GlobalInAsync(part, start, "T"));
    }

    [Fact]
    public async Task Equation_set_of_a_global_that_gives_a_dimension_a_value_SOLIDWORKS_refuses_fails_and_is_rolled_back()
    {
        // S271: "L" = 0mm with configs 'this' made the depth row "L" + "O" read 0 while the extrude stayed 18: ok, volume
        // delta 0, rebuild and review clean. The rows the written global drives are read against their dimensions.
        string part = await HoledBlockAsync("cfg_eqdep");
        string start = (await P.ConfigListAsync(part)).Active;
        await P.EquationSetManyAsync(part, [new EquationInput { Lhs = "O", Expression = "0mm" }, new EquationInput { Lhs = "L", Expression = "18mm" },
            new EquationInput { Lhs = "D1@Boss-Extrude1", Expression = "\"L\" + \"O\"" }]);
        await P.ConfigAddAsync(part, "Second", activate: true);
        var mass = new MeasureService(S);
        double before = (await mass.MassAsync(part, null)).VolumeMm3;
        Assert.Equal(Block(18, true), before, 1e-2);

        var e = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(part, "L", "0mm", "this"));
        Assert.True(e.Code == ErrorCodes.VerifyFailed, $"{e.Code}: {e.Message}");
        Assert.Contains("D1@Boss-Extrude1", e.Message);
        Assert.Contains("Rolled back", e.Message);
        Assert.Equal(18.0, await GlobalInAsync(part, "Second", "L"));
        Assert.Equal(18.0, await GlobalInAsync(part, start, "L"));
        await P.ConfigActivateAsync(part, "Second");
        Assert.Equal(before, (await mass.MassAsync(part, null)).VolumeMm3, V);
        var depthRow = (await P.EquationListAsync(part)).Equations.Single(x => x.Lhs.StartsWith("D1@Boss-Extrude1", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(18.0, depthRow.Value);

        // A global that gives the depth a value it takes still goes through, the depth with it.
        var ok = await P.EquationSetAsync(part, "L", "12mm", "this");
        Assert.Equal(Block(12, true) - Block(18, true), ok.VolumeDeltaMm3!.Value, 1e-2);
    }

    [Fact]
    public async Task A_table_read_after_reopening_gives_each_configuration_its_own_length()
    {
        // S263's first suspect, held: values set per configuration read right without activating, after a reopen too.
        var (doc, start) = await ReopenedLengthsAsync("cfg_reopen");
        var t = await P.ConfigTableAsync(doc, null);
        var byName = t.Rows.ToDictionary(x => x.Configuration);
        Assert.Equal(start, t.Active);
        Assert.Equal(100.0, byName[start].Values["D1@Boss-Extrude1"]);
        Assert.Equal(150.0, byName["Mid"].Values["D1@Boss-Extrude1"]);
        Assert.Equal(400.0, byName["Long"].Values["D1@Boss-Extrude1"]);
        var named = (await P.ConfigTableAsync(doc, null, ["D1@Boss-Extrude1"])).Rows.ToDictionary(x => x.Configuration);
        Assert.Equal(150.0, named["Mid"].Values["D1@Boss-Extrude1"]);
        Assert.Equal(400.0, named["Long"].Values["D1@Boss-Extrude1"]);
        Assert.Equal(start, (await P.ConfigListAsync(doc)).Active);
    }

    [Fact]
    public async Task A_table_that_breaks_a_feature_is_undone_completely()
    {
        string doc = await HoledBlockAsync("cfg_undo");
        await new PartFeatureService(S).ShellAsync(new ShellRequest { Doc = doc, RemoveFaces = [new EntityRef { Type = "face", At = [30, 20, 10] }], ThicknessMm = 2 });
        string start = (await P.ConfigListAsync(doc)).Active;
        var before = (await P.ConfigListAsync(doc)).Configurations.Count;

        var e = await Assert.ThrowsAsync<SwException>(() => P.ConfigTableAsync(doc,
        [
            Row(start, ("D1@Boss-Extrude1", 25)),
            Row("TooThick", ("D1@Shell1", 40)), // a 40 mm wall in a 20 mm block fails (a too-big fillet would just overflow)
        ]));
        Assert.Equal(ErrorCodes.RebuildError, e.Code);
        Assert.Contains("Nothing was kept", e.Message);
        var list = await P.ConfigListAsync(doc);
        Assert.Equal(before, list.Configurations.Count);
        Assert.Equal(start, list.Active);
        var t = await P.ConfigTableAsync(doc, null, ["D1@Boss-Extrude1", "D1@Shell1"]);
        Assert.Equal(20.0, t.Rows.Single().Values["D1@Boss-Extrude1"]);
        Assert.Equal(2.0, t.Rows.Single().Values["D1@Shell1"]);

        // Bad input is refused before anything changes.
        Assert.Equal(ErrorCodes.EntityNotFound, (await Assert.ThrowsAsync<SwException>(() => P.ConfigTableAsync(doc, [Row("X", ("D9@Nothing", 5))]))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => P.ConfigTableAsync(doc, [Row("X", ("$STATE@Shell1", "maybe"))]))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => P.ConfigTableAsync(doc, [Row("X", ("$COLOR", "red"))]))).Code);
        Assert.Equal(before, (await P.ConfigListAsync(doc)).Configurations.Count);
    }

    [Fact]
    public async Task Display_states_are_added_activated_and_deleted()
    {
        string doc = await HoledBlockAsync("cfg_ds");
        var list = await P.ConfigListAsync(doc);
        string first = Assert.Single(list.DisplayStates!);

        var a = await P.DisplayStateAsync(doc, "add", "SwmcpShaded");
        Assert.Equal("SwmcpShaded", a.ActiveDisplayState);
        Assert.Equal(first, a.PreviousDisplayState);
        var b = await P.DisplayStateAsync(doc, "add", "SwmcpWire", activate: false);
        Assert.Equal("SwmcpShaded", b.ActiveDisplayState);
        Assert.Equal(3, b.DisplayStates!.Count);

        var c = await P.DisplayStateAsync(doc, "activate", "swmcpwire");
        Assert.Equal("SwmcpWire", c.ActiveDisplayState);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => P.DisplayStateAsync(doc, "delete", "SwmcpWire"))).Code);
        var d = await P.DisplayStateAsync(doc, "delete", "SwmcpShaded");
        Assert.DoesNotContain("SwmcpShaded", d.DisplayStates!);
        Assert.Equal(ErrorCodes.EntityNotFound, (await Assert.ThrowsAsync<SwException>(() => P.DisplayStateAsync(doc, "activate", "NoSuchState"))).Code);
        Assert.Equal("SwmcpWire", (await P.ConfigListAsync(doc)).DisplayStates![0]);
    }

    [Fact]
    public async Task An_assembly_table_picks_component_configurations_and_suppresses_components()
    {
        string part = await HoledBlockAsync("cfg_comp");
        await P.ConfigTableAsync(part, [Row("Thin", ("D1@Boss-Extrude1", 5)), Row("Thick", ("D1@Boss-Extrude1", 30))]);
        Directory.CreateDirectory(_dir);
        string path = (await Docs.SaveAsync(part, "as", Path.Combine(_dir, $"cfg_comp_{_tag}.sldprt"), false)).SavedTo!;

        var a = await Docs.NewAsync("assembly", "mmgs", null, $"cfg_asm_{_tag}");
        string asm = a.Document.Handle;
        _asms.Add(asm);
        var asmSvc = new AssemblyService(S);
        await asmSvc.InsertAsync(new AsmInsertRequest { Doc = asm, Path = path, OriginMm = [0, 0, 0], Fixed = true });
        await asmSvc.InsertAsync(new AsmInsertRequest { Doc = asm, Path = path, OriginMm = [0, 100, 0], Fixed = true });
        string start = (await P.ConfigListAsync(asm)).Active;
        string c1 = $"cfg_comp_{_tag}-1", c2 = $"cfg_comp_{_tag}-2";

        var r = await P.ConfigTableAsync(asm,
        [
            Row("Light", ($"$CONFIGURATION@{c1}", "Thin"), ($"$STATE@{c2}", "suppressed")),
            Row("Heavy", ($"$CONFIGURATION@cfg_comp_{_tag}<1>", "Thick"), ($"$CONFIGURATION@{c2}", "Thick")),
        ]);
        Assert.Equal(start, r.Active);
        Assert.Equal(Block(5, true), r.Rows[0].VolumeMm3!.Value, V);
        Assert.Equal(2 * Block(30, true), r.Rows[1].VolumeMm3!.Value, V);
        Assert.Equal("Thin", r.Rows[0].Values[$"$CONFIGURATION@{c1}"]);
        Assert.Equal("suppressed", r.Rows[0].Values[$"$STATE@{c2}"]);

        var t = (await P.ConfigTableAsync(asm, null, [$"$CONFIGURATION@{c1}", $"$STATE@{c2}"])).Rows.ToDictionary(x => x.Configuration);
        Assert.Equal("Thick", t["Heavy"].Values[$"$CONFIGURATION@{c1}"]);
        Assert.Equal("unsuppressed", t["Heavy"].Values[$"$STATE@{c2}"]);
        Assert.Equal(ErrorCodes.EntityNotFound, (await Assert.ThrowsAsync<SwException>(() =>
            P.ConfigTableAsync(asm, [Row("Odd", ($"$CONFIGURATION@{c1}", "NoSuchConfiguration"))]))).Code);
    }
}
