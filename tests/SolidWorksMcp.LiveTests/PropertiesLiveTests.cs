using System.Text;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>The properties toolset against a live SOLIDWORKS: materials, custom properties, equations, configurations, appearance.</summary>
public class PropertiesLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double BlockVolumeMm3 = 100 * 20 * 60; // 120 000 mm³ = 1.2e-4 m³

    private PropertiesService P => new(S);

    /// <summary>A 100 (x) × 20 (y) × 60 (z) block on the top plane; returns the document and its depth dimension (D1@Boss-Extrude1).</summary>
    private async Task<(string Doc, string Depth)> BlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(BlockVolumeMm3, r.Verified.VolumeDeltaMm3, 1e-3);
        // The depth is the 20 mm dimension of the extrude (D1@Boss-Extrude1).
        var depth = r.Dimensions!.Where(x => x.Unit == "mm" && Math.Abs(x.Value - 20) < 1e-9).OrderBy(x => x.Name, StringComparer.Ordinal).First();
        return (doc, depth.Name);
    }

    private static async Task<string> Code(Func<Task> call) => (await Assert.ThrowsAsync<SwException>(call)).Code;

    /// <summary>
    /// S339: in a part of one configuration, configs 'this' is that configuration, which is all of them: a new equation was
    /// refused, with SOLIDWORKS' state named as the cause.
    /// </summary>
    [Fact]
    public async Task Configs_this_in_a_part_of_one_configuration_writes_as_all_does()
    {
        var (doc, depth) = await BlockAsync("one_config");
        var added = await P.EquationSetAsync(doc, "W", "5.5mm", "this");
        Assert.Equal(5.5, added.Equation.Value!.Value, 1e-9);
        Assert.Equal(["Default"], added.Configurations);
        var changed = await P.EquationSetAsync(doc, "W", "6.5mm", "this");
        Assert.Equal(6.5, changed.Equation.Value!.Value, 1e-9);
        var batch = await P.EquationSetManyAsync(doc, [new EquationInput { Lhs = "H", Expression = "\"W\" * 2" }, new EquationInput { Lhs = depth, Expression = "\"H\" + 0.5mm" }], configs: "this");
        Assert.Equal([13, 13.5], batch.Equations.Select(e => e.Equation.Value!.Value));
        Assert.Equal(["Default"], batch.Configurations);
        // config_table's global column writes the same way; the one configuration is its only row.
        var table = await P.ConfigTableAsync(doc,
            [new ConfigTableRow { Name = "Default", Values = new Dictionary<string, ConfigCell> { ["W"] = new(null, "7.5mm") } }]);
        Assert.Equal(7.5, Convert.ToDouble(Assert.Single(table.Rows).Values["W"]), 1e-9);
    }

    // ------------------------------------------------------------------ materials

    [Fact]
    public async Task A_custom_material_is_listed_assigned_and_used_by_simulation_with_its_own_stiffness()
    {
        // "Half steel": AISI 1020's density, yield and ν with E = 100 GPa. The 100 mm cantilever under 100 N bends 0.2007 mm in
        // AISI 1020, so twice that in it.
        // It goes into SOLIDWORKS' own "Custom Materials" (S28), whose own materials stay as they were.
        string name = $"MCP Test Half Steel {Guid.NewGuid().ToString("N")[..6]}";
        const string Db = "Custom Materials";
        var before = (await P.MaterialListAsync(Db, 1000, 0)).Databases.FirstOrDefault(d => d.Name == Db);
        Assert.SkipWhen(before is null, "SOLIDWORKS' Custom Materials library is not in the custom material folder on this machine.");
        string file = before!.Path;
        byte[] original = File.ReadAllBytes(file);
        string backup = MaterialXml.BackupPath(file);
        bool hadBackup = File.Exists(backup);
        var theirs = (await P.MaterialListAsync(null, 1000, 0)).Materials.Where(m => m.Database == Db).ToList();
        Assert.NotEmpty(theirs);
        try
        {
            // Into a classification the library already has, so the only new lines are the material's.
            var r = await P.MaterialAddAsync(new MaterialAddRequest
            {
                Name = name, Classification = theirs[0].Classification, DensityKgM3 = 7900, ElasticModulusGpa = 100, PoissonRatio = 0.29,
                YieldMpa = 351.571, TensileMpa = 420.507,
            });
            Assert.Equal(Db, r.Database);
            Assert.Equal(file, r.Path);
            Assert.False(r.CreatedDatabase);
            Assert.Equal(backup, r.Backup);
            if (!hadBackup) Assert.Equal(original, File.ReadAllBytes(backup)); // the library as it was, before the first write
            // The file is what it was, byte for byte, but for the new material's lines (scenario test of build 134233, point 2).
            string was = Encoding.Unicode.GetString(original).TrimStart('﻿'), now = File.ReadAllText(file);
            int at = now.IndexOf($"<material name=\"{name}\"", StringComparison.Ordinal);
            int from = now.LastIndexOf('\n', at) + 1, to = now.IndexOf('\n', now.IndexOf("</material>", at, StringComparison.Ordinal)) + 1;
            Assert.Equal(was, now[..from] + now[to..]);
            Assert.Equal(original[..2], File.ReadAllBytes(file)[..2]);
            Assert.Equal(100e9, r.Properties["EX"]);
            Assert.Equal(100e9 / 2.58, r.Properties["GXY"], 1);
            Assert.Contains(r.Checks, c => c.StartsWith("material_list lists it", StringComparison.Ordinal));
            Assert.Contains(r.Checks, c => c.StartsWith($"the library's other {theirs.Count} materials read back unchanged", StringComparison.Ordinal));
            var after = (await P.MaterialListAsync(null, 1000, 0)).Materials.Where(m => m.Database == Db).ToList();
            Assert.Contains(after, m => m.Name == name);
            static string Row(MaterialRow m) => $"{m.Classification}/{m.Name}/{m.DensityKgM3}";
            Assert.Equal(theirs.Select(Row), after.Where(m => m.Name != name).Select(Row));
            Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.MaterialAddAsync(new MaterialAddRequest
            {
                Name = name, DensityKgM3 = 7900, ElasticModulusGpa = 100, PoissonRatio = 0.29,
            })));
            // A material of SOLIDWORKS' own is never replaced, overwrite or not, and the file is not touched.
            byte[] mine = File.ReadAllBytes(file);
            Assert.Equal(ErrorCodes.NotOwned, await Code(() => P.MaterialAddAsync(new MaterialAddRequest
            {
                Name = theirs[0].Name.ToUpperInvariant(), DensityKgM3 = 1000, ElasticModulusGpa = 2, PoissonRatio = 0.4, Overwrite = true,
            })));
            Assert.Equal(mine, File.ReadAllBytes(file));

            string doc = await NewPartAsync("mat_custom");
            var sk = new SketchService(S);
            await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
            await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[0, 0], [100, 10]] }]);
            await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
            var set = await P.MaterialSetAsync(doc, name, Db);
            Assert.Equal(0.079, set.MassKg!.Value, 1e-6);
            var st = await new SimulationService(S).StaticAsync(new SimStaticRequest
            {
                Doc = doc, FixedFaces = [new EntityRef { At = [0, 5, 5] }],
                Loads = [new SimLoad { Kind = "force", Faces = [new EntityRef { At = [100, 5, 5] }], ValueN = 100,
                    Direction = System.Text.Json.JsonDocument.Parse("[0,-1,0]").RootElement.Clone() }],
            });
            Assert.Equal(2 * 0.200669, st.MaxDisplacementMm, 0.002);
            Assert.Equal(351.571, st.YieldStrengthMpa!.Value, 1e-3);
        }
        finally
        {
            // Leave SOLIDWORKS' library as it was, byte for byte, and no backup the test made.
            File.WriteAllBytes(file, original);
            if (!hadBackup) File.Delete(backup);
        }
    }

    [Fact]
    public async Task A_library_as_SOLIDWORKS_writes_it_keeps_its_bytes_but_for_the_added_material()
    {
        // Scenario test of build 134233, point 2: the declaration's "UTF-16" became "utf-16" and every "/>" of the user's
        // own materials " />". A library laid out as SOLIDWORKS writes its own, under a test name in the custom folder.
        string db = $"swmcp-test-layout-{Guid.NewGuid().ToString("N")[..6]}";
        var made = await P.MaterialAddAsync(new MaterialAddRequest { Name = "MCP Test Seed", Database = db, DensityKgM3 = 1000, ElasticModulusGpa = 1, PoissonRatio = 0.3 });
        string file = made.Path;
        const string Theirs =
            "<?xml version=\"1.0\" encoding=\"UTF-16\" standalone=\"no\"?>\r\n" +
            "<mstns:materials xmlns:mstns=\"http://www.solidworks.com/sldmaterials\" version=\"2008.03\">\r\n" +
            "\t<curves id=\"curve0\">\r\n\t\t<point x=\"1.0\" y=\"1.0\"/>\r\n\t</curves>\r\n" +
            "\t<classification name=\"Plastic\">\r\n" +
            "\t\t<material name=\"MCP Test Theirs\" description=\"-\">\r\n" +
            "\t\t\t<physicalproperties>\r\n" +
            "\t\t\t\t<EX displayname=\"Elastic modulus\" value=\"0.20E+10\"/>\r\n" +
            "\t\t\t\t<NUXY displayname=\"Poisson's ratio\" value=\"0.394\"/>\r\n" +
            "\t\t\t\t<DENS displayname=\"Density\" value=\"0.102E+04\"/>\r\n" +
            "\t\t\t</physicalproperties>\r\n\t\t</material>\r\n\t</classification>\r\n</mstns:materials>\r\n";
        try
        {
            File.WriteAllText(file, Theirs, Encoding.Unicode);
            var r = await P.MaterialAddAsync(new MaterialAddRequest
            {
                Name = "MCP Test Mine", Classification = "Plastic", Database = db, DensityKgM3 = 1270, ElasticModulusGpa = 2, PoissonRatio = 0.38,
            });
            Assert.Equal(MaterialXml.BackupPath(file), r.Backup);
            string now = File.ReadAllText(file);
            int at = now.IndexOf("<material name=\"MCP Test Mine\"", StringComparison.Ordinal);
            int from = now.LastIndexOf('\n', at) + 1, to = now.IndexOf('\n', now.IndexOf("</material>", at, StringComparison.Ordinal)) + 1;
            Assert.Equal(Theirs, now[..from] + now[to..]);
            Assert.Contains("\t\t\t\t<DENS displayname=\"Density\" value=\"1270\"/>\r\n", now); // the new one laid out alike
            Assert.Contains((await P.MaterialListAsync("MCP Test", 100, 0)).Materials, m => m.Name == "MCP Test Mine" && m.Database == db);
        }
        finally
        {
            File.Delete(file);
            File.Delete(MaterialXml.BackupPath(file));
        }
    }

    [Fact]
    public async Task A_material_library_that_does_not_parse_is_a_named_io_error_in_material_add_and_material_set()
    {
        // S28: SOLIDWORKS put its own header in front of a library; material_add then failed INTERNAL: XmlException and
        // material_set hinted at the name.
        string db = $"swmcp-test-broken-{Guid.NewGuid().ToString("N")[..6]}";
        var made = await P.MaterialAddAsync(new MaterialAddRequest { Name = "MCP Test Broken", Database = db, DensityKgM3 = 1270, ElasticModulusGpa = 2, PoissonRatio = 0.38 });
        string file = made.Path;
        try
        {
            string lib = Encoding.Unicode.GetString(File.ReadAllBytes(file)).TrimStart('﻿');
            File.WriteAllText(file, "<?xml version=\"1.0\"?>\r\n<mstns:materials xmlns:mstns=\"http://www.solidworks.com/sldmaterials\">\r\n" + lib, Encoding.Unicode);
            byte[] broken = File.ReadAllBytes(file);

            var add = await Assert.ThrowsAsync<SwException>(() => P.MaterialAddAsync(new MaterialAddRequest
            {
                Name = "MCP Test Broken", Database = db, DensityKgM3 = 1270, ElasticModulusGpa = 2, PoissonRatio = 0.38, Overwrite = true,
            }));
            Assert.Equal(ErrorCodes.IoError, add.Code);
            Assert.Contains($"'{file}' does not parse", add.Message);
            Assert.Contains("Line 3", add.Message);
            Assert.Contains("SOLIDWORKS can rewrite a library", add.Message);
            Assert.Contains("Move the file aside", add.Hint);
            Assert.Equal(broken, File.ReadAllBytes(file)); // nothing written

            Assert.Contains((await P.MaterialListAsync(null, 5, 0)).Warnings!, w => w.Contains(file));
            string doc = await NewPartAsync("mat_broken");
            var named = await Assert.ThrowsAsync<SwException>(() => P.MaterialSetAsync(doc, "MCP Test Broken", db));
            Assert.Equal(ErrorCodes.IoError, named.Code);
            Assert.Contains($"'{file}' does not parse", named.Message);
            var any = await Assert.ThrowsAsync<SwException>(() => P.MaterialSetAsync(doc, "MCP Test Broken"));
            Assert.Equal(ErrorCodes.IoError, any.Code);
            Assert.Contains($"'{db}' can't be read", any.Message);
            // A typo still gets the closest names from the libraries that parse (scenario test of build 134233, point 3).
            var typo = await Assert.ThrowsAsync<SwException>(() => P.MaterialSetAsync(doc, "AISI 102"));
            Assert.Equal(ErrorCodes.IoError, typo.Code);
            Assert.Contains("closest: ", typo.Message);
            Assert.Contains("'AISI 1020'", typo.Message);
            Assert.Null((await new InspectService(S).ModelInfoAsync(doc)).Material); // nothing was applied
            Assert.Equal(broken, File.ReadAllBytes(file));
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public async Task Material_list_has_AISI_1020_at_7900_kg_per_m3()
    {
        var r = await P.MaterialListAsync("aisi 1020", 100, 0);
        var m = Assert.Single(r.Materials, x => x.Name == "AISI 1020" && x.Database == "SOLIDWORKS Materials");
        Assert.Equal(7900, m.DensityKgM3!.Value, 1e-6);
        Assert.Equal("Steel", m.Classification);
        Assert.Equal("SOLIDWORKS Materials", r.Databases[0].Name); // the standard database is listed first
        Assert.True(r.Databases[0].Materials > 100);

        var page = await P.MaterialListAsync(null, 5, 0);
        Assert.Equal(5, page.Materials.Count);
        // S39 (b): a filter's databases are those it reaches, not the whole list repeated on every call.
        Assert.All(r.Databases, db => Assert.Contains(r.Materials, x => x.Database == db.Name));
        Assert.True(r.Databases.Count < page.Databases.Count, $"{r.Databases.Count} of {page.Databases.Count} databases");
        Assert.True(page.Truncated);
        Assert.True(page.Total > 100, $"total {page.Total}");
        var next = await P.MaterialListAsync(null, 5, 5);
        Assert.Empty(next.Materials.Select(m => m.Name).Intersect(page.Materials.Select(m => m.Name)));

        var none = await P.MaterialListAsync("PLA-does-not-exist", 10, 0);
        Assert.Empty(none.Materials);
        Assert.Equal(0, none.Total);
        Assert.Contains(none.Warnings!, w => w.Contains("No material matches"));
    }

    [Fact]
    public async Task A_material_list_miss_names_every_database_it_searched_with_its_count()
    {
        // S97: a miss listed `databases: []`, so a caller could not tell which databases were read.
        var all = await P.MaterialListAsync(null, 1, 0);
        var none = await P.MaterialListAsync("PLA-does-not-exist", 10, 0);
        Assert.Empty(none.Materials);
        Assert.NotEmpty(none.Databases);
        Assert.Equal(all.Databases.Select(d => (d.Name, d.Materials)), none.Databases.Select(d => (d.Name, d.Materials)));
        Assert.Equal("SOLIDWORKS Materials", none.Databases[0].Name);
        // and no database twice (S104): one path each
        Assert.Equal(all.Databases.Count, all.Databases.Select(d => d.Path).Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public async Task Model_mass_says_that_no_material_is_set_as_model_info_does()
    {
        // S328 (b): model_mass gave the mass at the document's default density with nothing saying no material is set.
        var (doc, _) = await BlockAsync("mass_nomaterial");
        var info = await new InspectService(S).ModelInfoAsync(doc);
        string said = Assert.Single(info.Warnings ?? [], w => w.StartsWith("No material is set", StringComparison.Ordinal));
        var measure = new MeasureService(S);
        var bare = await measure.MassAsync(doc, null);
        Assert.Contains(said, bare.Warnings ?? []);
        string body = (await measure.BodyListAsync(doc)).Bodies.Single().Name;
        var one = await measure.MassAsync(doc, new EntityRef { Type = "body", Name = body });
        Assert.Contains(said, one.Warnings ?? []);

        await P.MaterialSetAsync(doc, "AISI 1020");
        var set = await measure.MassAsync(doc, null);
        Assert.Equal("AISI 1020", set.Material);
        Assert.DoesNotContain(set.Warnings ?? [], w => w.Contains("material", StringComparison.OrdinalIgnoreCase));
        var oneSet = await measure.MassAsync(doc, new EntityRef { Type = "body", Name = (await measure.BodyListAsync(doc)).Bodies.Single().Name });
        Assert.DoesNotContain(oneSet.Warnings ?? [], w => w.Contains("material", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Bodies_with_a_material_of_their_own_are_named_beside_the_part_s()
    {
        // S346 (a): with the middle body in brass, model_mass and model_info gave 'AISI 1020' and no word of the brass.
        var (doc, b) = await ThreeBodiesAsync("body_named");
        await P.MaterialSetAsync(doc, "AISI 1020");
        var measure = new MeasureService(S);
        var inspect = new InspectService(S);
        Assert.DoesNotContain((await measure.MassAsync(doc, null)).Checks ?? [], c => c.Contains("of their own"));
        Assert.All((await inspect.ModelInfoAsync(doc)).Bodies!, x => Assert.Null(x.Material));

        await P.MaterialSetAsync(doc, "Brass", bodies: [new EntityRef { Name = b[1] }]);
        var whole = await measure.MassAsync(doc, null);
        Assert.Equal("AISI 1020", whole.Material);
        Assert.Contains($"bodies with a material of their own: '{b[1]}' (Brass)", whole.Checks ?? []);
        var rows = (await inspect.ModelInfoAsync(doc)).Bodies!;
        Assert.Equal("Brass", rows.Single(x => x.Name == b[1]).Material);
        Assert.All(rows.Where(x => x.Name != b[1]), x => Assert.Null(x.Material));
        Assert.Equal("Brass", (await measure.MassAsync(doc, new EntityRef { Type = "body", Name = b[1] })).Material);
        Assert.Equal("AISI 1020", (await measure.MassAsync(doc, new EntityRef { Type = "body", Name = b[0] })).Material);
    }

    [Fact]
    public async Task Config_table_says_once_that_its_masses_have_no_material()
    {
        // S346 (b): config_table's massKg at density 1000 came with no word.
        var (doc, _) = await BlockAsync("table_nomaterial");
        static ConfigTableRow Row(string name, double depth) => new() { Name = name, Values = new Dictionary<string, ConfigCell> { ["D1@Boss-Extrude1"] = new(depth, null) } };
        var t = await P.ConfigTableAsync(doc, [Row("Short", 10), Row("Long", 40)]);
        Assert.All(t.Rows, r => Assert.NotNull(r.MassKg));
        Assert.Single(t.Warnings ?? [], w => w.StartsWith("No material is set", StringComparison.Ordinal) && w.Contains("1000 kg/m³"));

        await P.MaterialSetAsync(doc, "AISI 1020", null, "Short");
        await P.MaterialSetAsync(doc, "AISI 1020", null, "Long");
        var with = await P.ConfigTableAsync(doc, [Row("Short", 12), Row("Long", 42)]);
        Assert.DoesNotContain(with.Warnings ?? [], w => w.Contains("material", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Model_info_says_that_no_material_is_set_beside_the_mass()
    {
        // S261: a new part's mass, at the document's default density, came with nothing saying no material is set.
        var (doc, _) = await BlockAsync("info_nomaterial");
        var bare = await new InspectService(S).ModelInfoAsync(doc);
        string said = string.Join(" | ", bare.Warnings ?? []);
        Assert.True(said.Contains("No material is set") && said.Contains("1000 kg/m³"), $"mass {bare.MassKg} kg; warnings: {said}");

        await P.MaterialSetAsync(doc, "AISI 1020");
        var set = await new InspectService(S).ModelInfoAsync(doc);
        Assert.Equal("AISI 1020", set.Material);
        Assert.DoesNotContain(set.Warnings ?? [], w => w.Contains("material", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Material_set_AISI_1020_gives_the_analytic_mass()
    {
        var (doc, _) = await BlockAsync("material");
        var r = await P.MaterialSetAsync(doc, "AISI 1020");
        Assert.Equal("AISI 1020", r.Material);
        Assert.Null(r.Previous);
        Assert.Equal(7900, r.DatabaseDensityKgM3!.Value, 1e-6);
        Assert.Equal(7900, r.DensityKgM3!.Value, 0.5);
        Assert.Equal(7900 * 1.2e-4, r.MassKg!.Value, 1e-6); // 0.948 kg
        Assert.Contains(r.Checks, c => c.StartsWith("density"));
        Assert.Equal("AISI 1020", (await new InspectService(S).ModelInfoAsync(doc)).Material);

        // A case-insensitive name is accepted and reported in its real spelling; the previous material comes back.
        var alu = await P.MaterialSetAsync(doc, "6061 alloy");
        Assert.Equal("6061 Alloy", alu.Material);
        Assert.Equal("AISI 1020", alu.Previous);
        Assert.Equal(2700 * 1.2e-4, alu.MassKg!.Value, 1e-6); // 0.324 kg
    }

    [Fact]
    public async Task Material_set_applies_after_every_read_of_a_body()
    {
        // S330: after model_mass {body} of a part with no material, SOLIDWORKS ignored the material_set that followed.
        var measure = new MeasureService(S);
        static EntityRef Ref(string body) => new() { Type = "body", Name = body };
        var reads = new (string Name, Func<string, string, Task> Read)[]
        {
            ("model_mass {body}", (doc, body) => measure.MassAsync(doc, Ref(body))),
            ("model_mass {body} twice", async (doc, body) => { await measure.MassAsync(doc, Ref(body)); await measure.MassAsync(doc, Ref(body)); }),
            ("model_mass", (doc, _) => measure.MassAsync(doc, null)),
            ("body_list", (doc, _) => measure.BodyListAsync(doc)),
            ("model_measure {body}", (doc, body) => measure.MeasureAsync(doc, Ref(body), new EntityRef { Name = "right" })),
            ("model_check {body}", (doc, body) => measure.CheckAsync(doc, Ref(body))),
        };
        var failed = new List<string>();
        foreach (var (name, read) in reads)
        {
            var (doc, _) = await BlockAsync("material_after_read");
            await read(doc, (await measure.BodyListAsync(doc)).Bodies.Single().Name);
            try { Assert.Equal(7900 * 1.2e-4, (await P.MaterialSetAsync(doc, "AISI 1020")).MassKg!.Value, 1e-6); }
            catch (SwException e) { failed.Add($"{name}: {e.Message}"); }
            if (await TestHooks.SelectionAsync(S, doc) is { Length: > 0 } left) failed.Add($"{name}: left selected {left}");
        }
        Assert.True(failed.Count == 0, string.Join(" | ", failed));
    }

    [Fact]
    public async Task Material_set_goes_to_the_part_with_a_body_selected()
    {
        // S330: with a body selected SOLIDWORKS gave the material to that body and left the part without one.
        var (doc, _) = await BlockAsync("material_selected");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [100, 0], WidthMm = 20, HeightMm = 20 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        var measure = new MeasureService(S);
        var bodies = (await measure.BodyListAsync(doc)).Bodies.Select(b => b.Name).ToList();
        Assert.Equal(2, bodies.Count);
        foreach (var b in bodies) await measure.MassAsync(doc, new EntityRef { Type = "body", Name = b });
        Assert.Equal("", await TestHooks.SelectionAsync(S, doc));

        // A name SOLIDWORKS does not take still sets nothing, on the part or on the selected body.
        Assert.Equal("swSelSOLIDBODIES", await TestHooks.SelectionAsync(S, doc, bodies[0]));
        Assert.Equal("||", await TestHooks.MaterialNamesAsync(S, doc, "No such material"));

        var set = await P.MaterialSetAsync(doc, "AISI 1020");
        Assert.Equal(7900 * (BlockVolumeMm3 + 4000) * 1e-9, set.MassKg!.Value, 1e-6);
        Assert.Equal("AISI 1020||", await TestHooks.MaterialNamesAsync(S, doc));
        Assert.Equal("swSelSOLIDBODIES", await TestHooks.SelectionAsync(S, doc)); // the user's selection is as it was

        // The same with the configuration named.
        await P.MaterialSetAsync(doc, "6061 Alloy", configuration: "Default");
        Assert.Equal("6061 Alloy||", await TestHooks.MaterialNamesAsync(S, doc));
    }

    /// <summary>S341: three bodies of 20 x 10 x 10, 40 x 10 x 10 and 60 x 10 x 10 mm along x; their names, smallest first.</summary>
    private async Task<(string Doc, string[] Bodies)> ThreeBodiesAsync(string name)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        for (int i = 1; i <= 3; i++)
        {
            await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [i * 100, 0], WidthMm = i * 20, HeightMm = 10 }]);
            await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        }
        return (doc, [.. (await new MeasureService(S).BodyListAsync(doc)).Bodies.OrderBy(b => b.VolumeMm3).Select(b => b.Name)]);
    }

    /// <summary>The mass of each of the three bodies and of the part, against density x volume.</summary>
    private async Task AssertMassesAsync(string doc, string[] bodies, params double[] densities)
    {
        var measure = new MeasureService(S);
        double sum = 0;
        for (int i = 0; i < 3; i++)
        {
            double expected = densities[i] * 2000e-9 * (i + 1);
            sum += expected;
            Assert.Equal(expected, (await measure.MassAsync(doc, new EntityRef { Type = "body", Name = bodies[i] })).MassKg, 1e-6);
        }
        Assert.Equal(sum, (await measure.MassAsync(doc, null)).MassKg, 1e-6);
    }

    [Fact]
    public async Task Material_set_gives_one_body_its_own_and_takes_it_back()
    {
        // S341 (S65 u): brass 8500 on the middle body of a steel part.
        var (doc, b) = await ThreeBodiesAsync("body_material");
        await P.MaterialSetAsync(doc, "AISI 1020");
        await AssertMassesAsync(doc, b, 7900, 7900, 7900);
        Assert.Equal("swSelSOLIDBODIES", await TestHooks.SelectionAsync(S, doc, b[0])); // the user has another body selected
        var set = await P.MaterialSetAsync(doc, "Brass", bodies: [new EntityRef { Name = b[1] }]);
        var row = Assert.Single(set.Bodies!);
        Assert.Equal((b[1], (string?)null, "Brass", "AISI 1020"), (row.Body, row.Previous, set.Material, set.PartMaterial));
        Assert.Equal(8500, row.DensityKgM3!.Value, 1e-3);
        Assert.Equal(8500 * 4000e-9, row.MassKg!.Value, 1e-6);
        Assert.Equal(("polished brass", true), (row.Appearance, row.ColorRgb is [211, 170, 33])); // not in the steel's color
        Assert.Equal((7900 * 8000 + 8500 * 4000) * 1e-9, set.MassKg!.Value, 1e-6);
        Assert.Equal("swSelSOLIDBODIES", await TestHooks.SelectionAsync(S, doc)); // as it was
        await AssertMassesAsync(doc, b, 7900, 8500, 7900);
        Assert.True((await P.MaterialSetAsync(doc, "brass", bodies: [new EntityRef { Name = b[1] }])).Unchanged);

        // Saved, closed and opened again.
        string file = Path.Combine(Directory.CreateTempSubdirectory("swmcp_bodymat").FullName, $"body_material_{Guid.NewGuid().ToString("N")[..6]}.sldprt");
        await new DocumentService(S).SaveAsync(doc, "as", file, false);
        await new DocumentService(S).CloseAsync(doc, false, false);
        string again = (await new OpenService(S).OpenAsync(file, false, null)).Document.Handle;
        Track(again);
        Assert.Equal("AISI 1020", (await new InspectService(S).ModelInfoAsync(again)).Material);
        Assert.Equal("Brass", (await new MeasureService(S).MassAsync(again, new EntityRef { Type = "body", Name = b[1] })).Material);
        await AssertMassesAsync(again, b, 7900, 8500, 7900);

        // The part's own next material leaves it, and says so; two bodies at once, one back on the part's.
        var part = await P.MaterialSetAsync(again, "6061 Alloy");
        Assert.Contains(part.Warnings ?? [], w => w.Contains($"'{b[1]}' (Brass)"));
        await AssertMassesAsync(again, b, 2700, 8500, 2700);
        var two = await P.MaterialSetAsync(again, "Copper", bodies: [new EntityRef { Name = b[0] }, new EntityRef { At = [200, 10, 0] }]);
        Assert.Equal([(b[0], null), (b[1], "Brass")], two.Bodies!.Select(x => (x.Body, x.Previous)));
        await AssertMassesAsync(again, b, 8900, 8900, 2700);
        var back = await P.MaterialSetAsync(again, "", bodies: [new EntityRef { Name = b[0] }, new EntityRef { Name = b[1] }]);
        Assert.Equal(("6061 Alloy", "6061 Alloy"), (back.Material, back.PartMaterial));
        Assert.All(back.Bodies!, x => Assert.Equal(("Copper", null), (x.Previous, x.Appearance)));
        Assert.Equal(2700 * 12000e-9, back.MassKg!.Value, 1e-6);
        await AssertMassesAsync(again, b, 2700, 2700, 2700);
    }

    [Fact]
    public async Task Material_set_on_a_body_is_refused_with_nothing_changed()
    {
        var (doc, b) = await ThreeBodiesAsync("body_material_bad");
        await P.MaterialSetAsync(doc, "AISI 1020");
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.MaterialSetAsync(doc, "Brass", bodies: [new EntityRef { Name = b[0] }, new EntityRef { Name = "No such body" }])));
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.MaterialSetAsync(doc, "PLA", bodies: [new EntityRef { Name = b[0] }])));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.MaterialSetAsync(doc, "Brass", bodies: [])));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.MaterialSetAsync(doc, ""))); // the part's is not taken off so
        Assert.Equal("AISI 1020|||", await TestHooks.MaterialNamesAsync(S, doc));
        await AssertMassesAsync(doc, b, 7900, 7900, 7900);
    }

    [Fact]
    public async Task Material_set_on_a_colored_and_on_a_hidden_body()
    {
        var (doc, b) = await ThreeBodiesAsync("body_material_look");
        await P.MaterialSetAsync(doc, "AISI 1020");
        await P.AppearanceSetAsync(doc, [255, 0, 0], null, new EntityRef { Name = b[1] });
        await P.AppearanceSetAsync(doc, [0, 0, 255], null, new EntityRef { At = [100, 10, 0] }); // the top face of the small one
        var set = await P.MaterialSetAsync(doc, "Copper", bodies: [new EntityRef { Name = b[0] }, new EntityRef { Name = b[1] }]);
        Assert.All(set.Bodies!, x => Assert.Equal("polished copper", x.Appearance));
        Assert.Contains(set.Warnings ?? [], w => w.StartsWith($"The appearance set on body '{b[1]}', 'color' [255, 0, 0], is gone", StringComparison.Ordinal));
        Assert.Contains(set.Warnings ?? [], w => w.StartsWith($"Colors set on faces of '{b[0]}' hide", StringComparison.Ordinal));
        Assert.DoesNotContain(await P.MaterialSetAsync(doc, "Brass", bodies: [new EntityRef { Name = b[1] }]) is { Warnings: { } w2 } ? w2 : [], w => w.Contains("is gone"));

        string id = (await new MeasureService(S).BodyListAsync(doc)).Bodies.Single(x => x.Name == b[2]).Id;
        Assert.Equal(2, await TestHooks.HideLastBodyRawAsync(S, doc)); // the largest
        var hidden = await P.MaterialSetAsync(doc, "Brass", bodies: [new EntityRef { Id = id }]);
        Assert.Equal(8500 * 6000e-9, Assert.Single(hidden.Bodies!).MassKg!.Value, 1e-6);
        Assert.Equal(["AISI 1020", "Brass", "Brass", "Copper"], (await TestHooks.MaterialNamesAsync(S, doc)).Split('|').Order());
    }

    [Fact]
    public async Task Material_set_on_a_body_goes_to_the_configuration_named_alone()
    {
        var (doc, b) = await ThreeBodiesAsync("body_material_cfg");
        await P.MaterialSetAsync(doc, "AISI 1020");
        await P.ConfigAddAsync(doc, "Second");
        await P.ConfigActivateAsync(doc, "Default");
        var other = await P.MaterialSetAsync(doc, "Brass", configuration: "Second", bodies: [new EntityRef { Name = b[1] }]);
        Assert.Equal("Second", other.Configuration);
        Assert.Equal((7900 * 8000 + 8500 * 4000) * 1e-9, other.MassKg!.Value, 1e-6);
        await AssertMassesAsync(doc, b, 7900, 7900, 7900); // 'Default' is active again, and unchanged
        await P.MaterialSetAsync(doc, "Copper", bodies: [new EntityRef { Name = b[2] }]); // the active one
        await AssertMassesAsync(doc, b, 7900, 7900, 8900);
        await P.ConfigActivateAsync(doc, "Second");
        await AssertMassesAsync(doc, b, 7900, 8500, 7900);
        await P.MaterialSetAsync(doc, "", configuration: "Default", bodies: [new EntityRef { Name = b[2] }]);
        await AssertMassesAsync(doc, b, 7900, 8500, 7900);
        await P.ConfigActivateAsync(doc, "Default");
        await AssertMassesAsync(doc, b, 7900, 7900, 7900);
    }

    [Fact]
    public async Task A_selection_the_user_cleared_does_not_come_back()
    {
        // S342: with nothing selected SOLIDWORKS suspends nothing, and a resume brought back the list of the suspension
        // before it; clearing that one, or a rebuild and an appearance, ended SOLIDWORKS.
        var (doc, b) = await ThreeBodiesAsync("selection_stale");
        var measure = new MeasureService(S);
        var calls = new (string Name, Func<Task> Run)[]
        {
            ("model_info", () => new InspectService(S).ModelInfoAsync(doc)),
            ("model_mass", () => measure.MassAsync(doc, null)),
            ("material_set", () => P.MaterialSetAsync(doc, "AISI 1020")),
            ("material_set {bodies}", () => P.MaterialSetAsync(doc, "Brass", bodies: [new EntityRef { Name = b[1] }])),
            ("view_screenshot", () => new ViewService(S).ScreenshotAsync(doc, "iso", true, "shaded_edges", true, true, 400, null, false)),
        };
        foreach (var (name, run) in calls)
        {
            Assert.Equal("swSelSOLIDBODIES", await TestHooks.SelectionAsync(S, doc, b[0]));
            await run();
            Assert.Equal((name, "swSelSOLIDBODIES"), (name, await TestHooks.SelectionAsync(S, doc)));
            await TestHooks.SelectionAsync(S, doc, ""); // the user clears it
            await run();
            Assert.Equal((name, ""), (name, await TestHooks.SelectionAsync(S, doc)));
            await TestHooks.SelectionAsync(S, doc, "");
        }
    }

    [Fact]
    public async Task The_parts_mass_counts_every_body_with_one_selected()
    {
        // S332: with a body selected the document's mass properties counted that body alone.
        var (doc, _) = await BlockAsync("mass_selected");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [100, 0], WidthMm = 20, HeightMm = 20 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        var measure = new MeasureService(S);
        var small = (await measure.BodyListAsync(doc)).Bodies.Single(b => b.VolumeMm3 is > 3999 and < 4001).Name;
        double whole = (await measure.MassAsync(doc, null)).MassKg;
        Assert.Equal("swSelSOLIDBODIES", await TestHooks.SelectionAsync(S, doc, small));

        var failed = new List<string>();
        var info = await new InspectService(S).ModelInfoAsync(doc);
        if (Math.Abs(info.MassKg!.Value - whole) > 1e-9) failed.Add($"model_info: mass {info.MassKg} kg for {whole}");
        try
        {
            var m = await measure.MassAsync(doc, null);
            if (Math.Abs(m.MassKg - whole) > 1e-9) failed.Add($"model_mass: mass {m.MassKg} kg for {whole}");
        }
        catch (SwException e) { failed.Add($"model_mass: {e.Message}"); }
        Assert.True(failed.Count == 0, string.Join(" | ", failed));
        Assert.Equal("swSelSOLIDBODIES", await TestHooks.SelectionAsync(S, doc)); // the user's selection is as it was
    }

    [Fact]
    public async Task Material_set_rejects_unknown_names_with_suggestions()
    {
        var (doc, _) = await BlockAsync("material_bad");
        var pla = await Assert.ThrowsAsync<SwException>(() => P.MaterialSetAsync(doc, "PLA"));
        Assert.Equal(ErrorCodes.EntityNotFound, pla.Code);
        Assert.Contains("Closest:", pla.Message);
        var alu = await Assert.ThrowsAsync<SwException>(() => P.MaterialSetAsync(doc, "Aluminum 6061-T6"));
        Assert.Contains("'6061-T6 (SS)'", alu.Message);
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.MaterialSetAsync(doc, "AISI 1020", "No Such Database")));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.MaterialSetAsync(doc, "  ")));
        Assert.Null((await new InspectService(S).ModelInfoAsync(doc)).Material); // nothing was applied
    }

    // ------------------------------------------------------------------ custom properties

    [Fact]
    public async Task Custom_properties_round_trip()
    {
        string doc = await NewPartAsync("props");
        var a = await P.PropSetAsync(doc, "SwmcpPartNo", "ACME-001");
        Assert.Null(a.Previous);
        Assert.Equal("ACME-001", a.Property.Value);
        Assert.Equal("text", a.Property.Type);
        var b = await P.PropSetAsync(doc, "SwmcpPartNo", "ACME-002");
        Assert.Equal("ACME-001", b.Previous!.Value);
        var n = await P.PropSetAsync(doc, "SwmcpCount", "12", null, "number");
        Assert.Contains(n.Property.Type, new[] { "number", "double" });
        var y = await P.PropSetAsync(doc, "SwmcpBought", "yes", null, "yesno");
        Assert.Equal("Yes", y.Property.Value);

        var list = await P.PropListAsync(doc);
        Assert.Equal("ACME-002", Assert.Single(list.Properties, p => p.Name == "SwmcpPartNo").Value);
        Assert.Contains(list.Properties, p => p.Name == "SwmcpCount");

        var del = await P.PropDeleteAsync(doc, "SwmcpPartNo");
        Assert.Equal("ACME-002", del.Deleted.Value);
        Assert.DoesNotContain((await P.PropListAsync(doc)).Properties, p => p.Name == "SwmcpPartNo");
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.PropDeleteAsync(doc, "SwmcpPartNo")));
    }

    [Fact]
    public async Task Decimal_number_property_reads_back()
    {
        // Probes the locale: the value is passed with a dot whatever the Windows decimal separator is.
        string doc = await NewPartAsync("props_decimal");
        var r = await P.PropSetAsync(doc, "SwmcpMass", "12.5", null, "number");
        Assert.True(PropertiesService.SameValue(3, r.Property.Value, "12.5"), r.Property.Value);
    }

    [Fact]
    public async Task Configuration_properties_are_separate_and_links_resolve()
    {
        var (doc, depth) = await BlockAsync("props_cfg");
        string cfg = (await P.ConfigListAsync(doc)).Active;
        var c = await P.PropSetAsync(doc, "SwmcpFinish", "Anodized", cfg);
        Assert.Equal(cfg, c.Configuration);
        Assert.Contains((await P.PropListAsync(doc, cfg)).Properties, p => p.Name == "SwmcpFinish");
        Assert.DoesNotContain((await P.PropListAsync(doc)).Properties, p => p.Name == "SwmcpFinish");

        var link = await P.PropSetAsync(doc, "SwmcpThickness", $"\"{depth}\"");
        Assert.StartsWith($"\"{depth}", link.Property.Value); // possibly qualified with the document name
        Assert.StartsWith("20", link.Property.Resolved); // "20.00" or "20,00" (Windows locale)
    }

    [Fact]
    public async Task Custom_property_arguments_are_validated()
    {
        string doc = await NewPartAsync("props_bad");
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.PropSetAsync(doc, "SwmcpX", "1", null, "color")));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.PropSetAsync(doc, "SwmcpX", "abc", null, "number")));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.PropSetAsync(doc, "SwmcpX", "maybe", null, "yesno")));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.PropSetAsync(doc, " ", "1")));
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.PropSetAsync(doc, "SwmcpX", "1", "NoSuchConfiguration")));
        Assert.DoesNotContain((await P.PropListAsync(doc)).Properties, p => p.Name == "SwmcpX");
    }

    // ------------------------------------------------------------------ equations

    [Fact]
    public async Task A_global_variable_drives_the_extrude_depth()
    {
        var (doc, depth) = await BlockAsync("equations");
        var w = await P.EquationSetAsync(doc, "W", "60mm");
        Assert.True(w.Created);
        Assert.True(w.Equation.Global);
        Assert.Equal(60, w.Equation.Value!.Value, 1e-6); // document units (MMGS)
        Assert.Null(w.Warnings);

        var w2 = await P.EquationSetAsync(doc, "W", "80mm");
        Assert.False(w2.Created);
        Assert.Contains("60mm", w2.Previous!.Text);
        Assert.Equal(80, w2.Equation.Value!.Value, 1e-6);

        var d = await P.EquationSetAsync(doc, depth, "\"W\" / 2");
        Assert.Equal(40, d.Dimension!.Value, 1e-6);
        Assert.Equal(100 * 40 * 60, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, 1e-3);
        Assert.Equal(2, (await P.EquationListAsync(doc)).Equations.Count);

        // W is used by the depth equation, so it can't go first.
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationDeleteAsync(doc, "W")));
        Assert.Equal(1, (await P.EquationDeleteAsync(doc, depth)).Remaining);
        Assert.Equal(0, (await P.EquationDeleteAsync(doc, "W")).Remaining);
        Assert.Empty((await P.EquationListAsync(doc)).Equations);
        // The dimension keeps its last value once its equation is gone.
        Assert.Equal(100 * 40 * 60, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, 1e-3);
    }

    [Fact]
    public async Task Equation_delete_takes_a_list_checked_before_anything_goes()
    {
        // S54 (b): one lhs per call took seven calls for one feature's equations.
        var (doc, depth) = await BlockAsync("equations_delete_list");
        await P.EquationSetManyAsync(doc, [new EquationInput { Lhs = "W", Expression = "60mm" }, new EquationInput { Lhs = depth, Expression = "\"W\" / 3" }]);
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationDeleteManyAsync(doc, ["W"]))); // the depth uses W
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.EquationDeleteManyAsync(doc, [depth, "Nope"])));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationDeleteManyAsync(doc, ["W", "w"])));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationDeleteManyAsync(doc, ["W"], "W")));
        Assert.Equal(2, (await P.EquationListAsync(doc)).Equations.Count); // nothing was deleted

        var r = await P.EquationDeleteManyAsync(doc, ["W", depth]); // W goes with the equation that uses it
        Assert.Equal(new[] { "W", depth }, r.Deleted.Select(x => x.Lhs), StringComparer.OrdinalIgnoreCase);
        Assert.Equal(0, r.Remaining);
        Assert.Null(r.Warnings);
        Assert.Empty((await P.EquationListAsync(doc)).Equations);
    }

    [Fact]
    public async Task Equation_errors_are_typed_and_bare_numbers_warn()
    {
        var (doc, _) = await BlockAsync("equations_bad");
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.EquationSetAsync(doc, "D9@NoSuchSketch", "5mm")));
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.EquationDeleteAsync(doc, "Nope")));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationSetAsync(doc, "W", "\"W\" = 5mm")));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationSetAsync(doc, "", "5mm")));

        var h = await P.EquationSetAsync(doc, "H", "25.5"); // a whole number alone is taken as a count (S216)
        Assert.Contains(h.Warnings!, x => x.Contains("Bare number"));
        Assert.Equal(25.5, h.Equation.Value!.Value, 1e-6);

        // An unknown name is refused before anything changes (SOLIDWORKS could keep an equation that reads 0).
        var unknown = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "Q", "\"NoSuchVariable\" * 2"));
        Assert.Equal(ErrorCodes.EntityNotFound, unknown.Code);
        Assert.Contains("Global variables: H", unknown.Hint!);

        // Circular references, directly and through another equation.
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationSetAsync(doc, "H", "\"H\" + 1mm")));
        var g = await P.EquationSetAsync(doc, "G", "\"H\" * 2");
        Assert.Equal(51, g.Equation.Value!.Value, 1e-6);
        var loop = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "H", "\"G\" / 2"));
        Assert.Equal(ErrorCodes.InvalidArgument, loop.Code);
        Assert.Contains("circular", loop.Message);

        var list = await P.EquationListAsync(doc);
        Assert.DoesNotContain(list.Equations, e => e.Lhs == "Q");
        Assert.Equal(25.5, Assert.Single(list.Equations, e => e.Lhs == "H").Value!.Value, 1e-6); // unchanged
    }

    [Fact]
    public async Task An_equation_that_breaks_a_feature_names_it_and_its_error()
    {
        // S58 (a): a change that made features fail read as a success, "the rebuild reported problems" its only word.
        // Not a fillet radius: SOLIDWORKS lets a fillet overflow its faces (r100 on the block rebuilds). A shell thicker than
        // the 20 mm block fails.
        var (doc, _) = await BlockAsync("equations_breaks");
        var shell = await new PartFeatureService(S).ShellAsync(new ShellRequest { Doc = doc, RemoveFaces = [new EntityRef { At = [0, 20, 0] }], ThicknessMm = 2 });
        string wall = shell.Dimensions!.First(x => x.Unit == "mm" && Math.Abs(x.Value - 2) < 1e-9).Name;
        var r = await P.EquationSetAsync(doc, wall, "25mm");
        var e = Assert.Single(r.FeatureErrors!);
        Assert.Equal(shell.Feature.Name, e.Feature);
        Assert.Null(e.Warning);
        Assert.Contains(r.Warnings!, w => w.Contains("1 feature(s) now fail") && w.Contains($"'{shell.Feature.Name}'") && w.Contains(e.Error));
        Assert.DoesNotContain(r.Warnings!, w => w.Contains("The rebuild reported problems"));

        // A batch says it too, and one that breaks nothing new carries no list.
        var b = await P.EquationSetManyAsync(doc, [Eq("T", "3mm"), Eq(wall, "\"T\"")]);
        Assert.Null(b.FeatureErrors); // the shell failed before the call and rebuilds now
        var b2 = await P.EquationSetManyAsync(doc, [Eq("T", "30mm")]);
        Assert.Equal(shell.Feature.Name, Assert.Single(b2.FeatureErrors!).Feature);
    }

    [Fact]
    public async Task A_change_that_leaves_a_feature_broken_still_lists_it()
    {
        // S179 (b): a value changed while a feature was already broken listed nothing: "feature_list shows features with errors".
        var (doc, _) = await BlockAsync("equations_still_broken");
        var shell = await new PartFeatureService(S).ShellAsync(new ShellRequest { Doc = doc, RemoveFaces = [new EntityRef { At = [0, 20, 0] }], ThicknessMm = 2 });
        string wall = shell.Dimensions!.First(x => x.Unit == "mm" && Math.Abs(x.Value - 2) < 1e-9).Name;
        await P.EquationSetAsync(doc, wall, "25mm");

        var still = await P.EquationSetAsync(doc, wall, "30mm"); // back towards the value, not far enough
        Assert.DoesNotContain(still.Warnings ?? [], w => w.Contains("feature_list shows"));
        Assert.Equal(shell.Feature.Name, Assert.Single(still.FeatureErrors!).Feature);

        var set = await new FeatureManagementService(S).DimensionSetAsync(doc, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 21 }]);
        Assert.Equal(shell.Feature.Name, Assert.Single(set.FeatureErrors!).Feature);

        var back = await P.EquationSetAsync(doc, wall, "2mm");
        Assert.Null(back.FeatureErrors);
    }

    [Fact]
    public async Task An_equation_on_a_plane_s_offset_gives_where_the_plane_went()
    {
        // S58 (c): the result gave the volume change, not where the plane went.
        string doc = await NewPartAsync("equations_plane");
        var plane = await new ReferenceService(S).PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "top" }, OffsetMm = 30 });
        string offset = plane.Dimensions!.First(x => x.Unit == "mm" && Math.Abs(x.Value - 30) < 1e-9).Name;
        var r = await P.EquationSetAsync(doc, offset, "45mm");
        Assert.Equal(45, Math.Abs(r.Frame!.OffsetMm!.Value), 1e-6);
        Assert.Equal(1, Math.Abs(r.Frame.Normal![1]), 1e-9); // still parallel to the top plane
        Assert.Equal(45, r.Frame.OriginMm[1], 1e-6); // and 45 above it
        var many = await P.EquationSetManyAsync(doc, [Eq("H", "20mm"), Eq(offset, "\"H\"")]);
        Assert.Null(many.Equations[0].Frame); // a global variable
        Assert.Equal(20, many.Equations[1].Frame!.OriginMm[1], 1e-6);
        Assert.Contains("\"frame\":{", ResultJson.Serialize(many)); // the short rows keep it (S48 d)
    }

    [Fact]
    public async Task A_global_named_like_a_function_is_refused_for_its_name()
    {
        // S58 (b): SOLIDWORKS refuses the name of one of its functions as a variable; the message says so (probed 2026-11-13).
        string doc = await NewPartAsync("equations_refused");
        var ex = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "sin", "5mm"));
        Assert.Equal(ErrorCodes.FeatureFailed, ex.Code);
        Assert.Contains("name of a SOLIDWORKS function", ex.Message);
        Assert.Empty((await P.EquationListAsync(doc)).Equations);
    }

    [Fact]
    public void A_refused_plain_global_points_to_a_restart()
    {
        // S58 (b): every equation refused in one SOLIDWORKS session, "X" = 60mm too, the hint naming the syntax only.
        var (why, hint) = EquationText.Refused("X", "60mm", false);
        Assert.Contains("valid", why);
        Assert.Contains("restart SOLIDWORKS", hint);
        Assert.DoesNotContain("syntax", hint);
        Assert.Contains("SOLIDWORKS function", EquationText.Refused("Pi", "3", false).Why);
        var dim = EquationText.Refused("D1@Boss-Extrude1", "0mm", true); // a dimension can refuse a value; a plain one is no proof
        Assert.Equal(".", dim.Why);
        Assert.Contains("syntax", dim.Hint);
        Assert.Contains("restarted", dim.Hint);
        Assert.Equal(".", EquationText.Refused("W", "\"H\" / 2", false).Why);
        // S242: a form SOLIDWORKS does not take is no sign of the state, nor is a unit it does not know.
        foreach (string wrong in new[] { "5.5deg", "0.1rad", "sqrt(2)" })
            Assert.DoesNotContain("restart", EquationText.Refused("X", wrong, false).Why + EquationText.Refused("X", wrong, false).Hint);
        Assert.Equal(".", EquationText.Refused("X", "5.5foo", false).Why);

        // S92 (d): the message names the process start time, the hint the window that leaves the process alive.
        var named = EquationText.Refused("X", "60mm", false, new DateTime(2026, 11, 22, 9, 5, 3), [4120]);
        Assert.Contains("started 2026-11-22 09:05:03", named.Why);
        Assert.Contains("otherServerPids lists (4120)", named.Hint);
    }

    [Fact]
    public async Task A_batch_result_gives_short_rows_unless_asked_in_full()
    {
        // S48 (d): each row gave the equation, the previous one or the driven dimension, and two checks: 3.1k for ten globals.
        var (doc, depth) = await BlockAsync("equations_short");
        await P.EquationSetManyAsync(doc, [.. Enumerable.Range(1, 10).Select(i => Eq($"G{i}", $"{i}mm")), Eq(depth, "\"G10\" * 3")]);
        var r = await P.EquationSetManyAsync(doc, [.. Enumerable.Range(1, 10).Select(i => Eq($"G{i}", $"{i + 1}mm")), Eq(depth, "\"G10\" * 4")]);
        string brief = ResultJson.Serialize(r);
        var rows = System.Text.Json.Nodes.JsonNode.Parse(brief)!["equations"]!.AsArray();
        Assert.Equal(11, rows.Count);
        Assert.Equal(new[] { "lhs", "value", "previousValue" }, rows[0]!.AsObject().Select(p => p.Key));
        Assert.Equal("G1", (string?)rows[0]!["lhs"]);
        Assert.Equal(2, (double)rows[0]!["value"]!, 1e-6);
        Assert.Equal(1, (double)rows[0]!["previousValue"]!, 1e-6);
        Assert.Equal(depth, (string?)rows[10]!["lhs"], StringComparer.OrdinalIgnoreCase);
        Assert.Equal(44, (double)rows[10]!["value"]!, 1e-6);
        Assert.Equal(30, (double)rows[10]!["previousValue"]!, 1e-6);
        Assert.True(brief.Length < 900, $"{brief.Length} characters: {brief}");
        string full = ResultJson.Serialize(r, detail: true);
        Assert.Contains("\"checks\":[", full);
        Assert.Contains("\"previous\":{", full);
        // Everything after the rows (volume, model, warnings) is the same text.
        Assert.Equal(full[full.IndexOf("\"volumeDeltaMm3\"", StringComparison.Ordinal)..],
            brief[brief.IndexOf("\"volumeDeltaMm3\"", StringComparison.Ordinal)..]);
    }

    private static EquationInput Eq(string lhs, string expression) => new() { Lhs = lhs, Expression = expression };

    /// <summary>
    /// The block with a 10 mm slot across its top face, cut 5 mm deep: a slot as deep as the block (20) splits it in two.
    /// Returns the block's depth dimension, the slot's, and the volume the 5 mm slot removed (negative).
    /// </summary>
    private async Task<(string Doc, string Depth, string SlotDepth, double SlotMm3)> SlotBlockAsync(string name)
    {
        var (doc, depth) = await BlockAsync(name);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { At = [0, 20, 0] }, false);
        // 120 long, so it crosses the block whichever way the face's sketch lies.
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 10, HeightMm = 120 }]);
        var cut = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 5 });
        var slot = cut.Dimensions!.Where(x => x.Unit == "mm" && Math.Abs(x.Value - 5) < 1e-9).OrderBy(x => x.Name, StringComparer.Ordinal).First();
        return (doc, depth, slot.Name, cut.Verified.VolumeDeltaMm3);
    }

    [Fact]
    public async Task Several_equations_go_in_one_call_and_the_result_carries_the_volume_and_the_bodies()
    {
        var (doc, depth, slotDepth, slotMm3) = await SlotBlockAsync("equations_batch");
        double start = (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value;

        // The slot's row comes first and uses C, which the second row creates: written in an order that works (S37 a).
        var r = await P.EquationSetManyAsync(doc, [Eq(slotDepth, "\"C\" * 2"), Eq("C", "5mm"), Eq("U", "\"C\" + 1mm")]);
        Assert.Equal(3, r.Equations.Count);
        Assert.All(r.Equations, e => Assert.True(e.Created));
        Assert.Equal(10, r.Equations[0].Dimension!.Value, 1e-6);
        Assert.Equal("C", r.Equations[1].Equation.Lhs);
        Assert.Equal(5, r.Equations[1].Equation.Value!.Value, 1e-6);
        Assert.Equal(6, r.Equations[2].Equation.Value!.Value, 1e-6);
        Assert.Null(r.Warnings);
        // The slot went from 5 to 10 deep: as much again as it had removed (S37 b).
        Assert.Equal(slotMm3, r.VolumeDeltaMm3!.Value, 1e-3);
        Assert.Equal(start + slotMm3, r.Model!.VolumeMm3, 1e-3);
        Assert.Equal(1, r.Model.Bodies);
        Assert.Equal(3, (await P.EquationListAsync(doc)).Equations.Count);

        // A second batch changes two of them and gives the block's depth its first equation.
        var r2 = await P.EquationSetManyAsync(doc, [Eq("C", "2.5mm"), Eq("U", "\"C\" * 4"), Eq(depth, "\"U\" * 3")]);
        Assert.False(r2.Equations[0].Created);
        Assert.Contains("5mm", r2.Equations[0].Previous!.Text);
        Assert.Equal(10, r2.Equations[1].Equation.Value!.Value, 1e-6);
        Assert.True(r2.Equations[2].Created);
        Assert.Equal(30, r2.Equations[2].Dimension!.Value, 1e-6);
        // Back to a 5 mm slot, in a block of 30: 100 x 60 x 10 more.
        Assert.Equal(60_000 - slotMm3, r2.VolumeDeltaMm3!.Value, 1e-3);

        // A single call reports them too, and here the value splits the body: a slot deeper than the block (S7's usage).
        var one = await P.EquationSetAsync(doc, slotDepth, "\"U\" * 4");
        Assert.Equal(40, one.Dimension!.Value, 1e-6);
        Assert.Equal(5 * slotMm3, one.VolumeDeltaMm3!.Value, 1e-3); // 5 deep -> through the 30
        Assert.Equal(2, one.Model!.Bodies);
    }

    [Fact]
    public async Task A_refused_square_root_or_decimal_angle_names_the_form_that_is_taken()
    {
        // S242: sqrt(2) and 5.5deg were refused with "Check the syntax", 5.5deg on a global with a restart.
        string doc = await NewPartAsync("equations_forms");
        var root = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "r", "sqrt(2)"));
        Assert.Contains("sqr(", root.Hint!);
        Assert.DoesNotContain("restart", root.Hint!);
        await P.EquationSetAsync(doc, "r", "sqr(2)");

        foreach (string expression in new[] { "5.5deg", "sin(5.5deg)" })
        {
            var angle = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "a", expression));
            Assert.Contains("5.5 for 5.5deg", angle.Hint!);
            Assert.DoesNotContain("restart", angle.Message + angle.Hint);
        }
        Assert.Equal(Math.Sin(5.5 * Math.PI / 180), (await P.EquationSetAsync(doc, "a", "sin(5.5)")).Equation.Value!.Value, 1e-6);

        // An equation already there: SOLIDWORKS keeps the old text without a word.
        var kept = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "a", "sin(5.5deg)"));
        Assert.DoesNotContain("such as 0?", kept.Message);
        // A whole radian is taken but read rounded (57.3): refused, and not S92's state.
        var rad = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "b", "1rad"));
        Assert.Contains("57.29577951 for 1rad", rad.Hint!);
        Assert.DoesNotContain("restart", rad.Message + rad.Hint);
        Assert.Contains("5.5 for 5.5deg", kept.Hint!);
    }

    [Fact]
    public async Task Counts_factors_and_function_arguments_carry_no_warning_and_a_length_without_a_unit_one()
    {
        // S216: "Bare number(s) 5 in '5' ... write units" on Lanes = 5, on ("Lanes" - 1) / 2 + 1 and on sqr(1 + s ^ 2), a line a row.
        var (doc, depth) = await BlockAsync("equations_bare");
        var r = await P.EquationSetManyAsync(doc, [Eq("Lanes", "5"), Eq("mid", "(\"Lanes\" - 1) / 2 + 1"), Eq("PCD", "40mm"),
            Eq("s", "\"PCD\" / 80mm"), Eq("k", "sqr(1 + \"s\" ^ 2)"), Eq("rest", "\"PCD\" * (1 - \"s\")"), Eq("chord", "\"PCD\" / 2 / sqr(2)")]);
        Assert.Null(r.Warnings);
        Assert.Equal(3, r.Equations[1].Equation.Value!.Value, 1e-6);

        // A length without its unit still warns, all rows in one line.
        var bare = await P.EquationSetManyAsync(doc, [Eq(depth, "25"), Eq("edge", "\"PCD\" + 5"), Eq("edge2", "\"PCD\" + 5")]);
        string line = Assert.Single(bare.Warnings!);
        Assert.Contains("Bare number", line);
        Assert.Contains("25", line);
        Assert.Contains("\"edge2\"", line);
    }

    [Fact]
    public async Task A_refused_batch_names_the_rows_that_hold_one_by_one_and_leaves_none()
    {
        // S227 (2): two rows refused together, the hint on syntax and a restart; one per call both held, in the other order.
        var (doc, depth, slotDepth, _) = await SlotBlockAsync("equations_apart");
        await P.EquationSetManyAsync(doc, [Eq("g", "20mm"), Eq("x", "\"g\" - 20mm"), Eq("n", "1mm")]);
        double start = (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value;

        async Task<SwException> Refused(params EquationInput[] rows)
        {
            var e = await Assert.ThrowsAsync<SwException>(() => P.EquationSetManyAsync(doc, rows));
            TestContext.Current.SendDiagnosticMessage(e.ToAgentText());
            var list = (await P.EquationListAsync(doc)).Equations;
            Assert.Equal(["g", "x", "n"], list.Take(3).Select(r => r.Lhs));
            Assert.Equal([20, 0, 1], list.Take(3).Select(r => r.Value!.Value));
            Assert.Equal(start, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, 1e-3);
            Assert.Contains("Rolled back", e.Message);
            return e;
        }

        // The slot reads x, 0 until g is written: a depth of 0 is refused.
        var both = await Refused(Eq(slotDepth, "\"x\""), Eq("g", "30mm"));
        Assert.Equal(ErrorCodes.FeatureFailed, both.Code);
        Assert.Contains($"2 of 2 held, in this order: \"g\", \"{slotDepth}\"", both.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("None of them stays applied", both.Message);
        Assert.Contains("one a call", both.Hint!);
        Assert.DoesNotContain("restart", both.Message + both.Hint);
        Assert.Equal(3, (await P.EquationListAsync(doc)).Equations.Count);

        // A row wrong on its own is told apart from those that hold without it.
        var one = await Refused(Eq("m", "3mm"), Eq("r", "sqrt(2)"), Eq("n", "\"m\" * 2"));
        Assert.Contains("2 of 3 held, in this order: \"m\", \"n\"", one.Message);
        Assert.Contains("Refused alone too: \"r\"", one.Message);
        Assert.Contains("sqr(", one.Hint!);
        Assert.DoesNotContain("restart", one.Message + one.Hint);

        // None held: the hint as before, a restart only if a plain equation is refused too.
        var none = await Refused(Eq("a", "foo(2)"), Eq("b", "foo(3)"));
        Assert.Contains("none of 2 held", none.Message);
        Assert.Contains("If a plain \"W\" = 1mm is refused too", none.Hint!);

        // The order it named holds, one row a call; the same with the slot's equation there, which SOLIDWORKS keeps in silence.
        await P.EquationSetAsync(doc, "g", "30mm");
        Assert.Equal(10, (await P.EquationSetAsync(doc, slotDepth, "\"x\"")).Dimension!.Value, 1e-6);
        await P.EquationSetManyAsync(doc, [Eq(slotDepth, "5mm"), Eq("g", "20mm")]);
        var kept = await Refused(Eq(slotDepth, "\"x\""), Eq("n", "2mm"));
        Assert.Equal(ErrorCodes.VerifyFailed, kept.Code);
        Assert.Contains("1 of 2 held, in this order: \"n\"", kept.Message);
    }

    [Fact]
    public async Task A_refusal_names_the_row_above_that_reads_the_variable()
    {
        // S227 (1): a global whose dependent row stands above it kept its old value, the hint on the expression.
        string doc = await NewPartAsync("equations_above");
        await P.EquationSetAsync(doc, "wall", "9mm");
        await P.EquationSetManyAsync(doc, [Eq("gap", "8mm"), Eq("wall", "\"gap\" + 1mm")]);
        var e = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "gap", "foo(9)"));
        TestContext.Current.SendDiagnosticMessage(e.ToAgentText());
        Assert.Contains("\"wall\" = \"gap\" + 1mm (row 0) reads \"gap\" and stands above it (row 1)", e.Message);
        Assert.Contains("{lhs:'wall', expression:'\"gap\" + 1mm'}", e.Hint!);
        // The way round it gives: the dependent row again in the same call.
        var r = await P.EquationSetManyAsync(doc, [Eq("gap", "9mm"), Eq("wall", "\"gap\" + 1mm")]);
        Assert.Equal(10, r.Equations[1].Equation.Value!.Value, 1e-6);
    }

    [Fact]
    public async Task Globals_with_decimals_read_back_as_written_and_carry_no_warning()
    {
        // S92 (b): in S58 (b)'s state SOLIDWORKS reads 60.4mm as 60 and equation_list now warns; the good state reads clean.
        var (doc, depth) = await BlockAsync("equations_readback");
        var r = await P.EquationSetManyAsync(doc, [Eq("g", "60.4mm"), Eq("k", "2.5mm"), Eq("s", "0.5mm"), Eq("h", "\"g\" / 2"), Eq(depth, "\"k\" * 8")]);
        Assert.Null(r.Warnings);
        var list = await P.EquationListAsync(doc);
        Assert.Null(list.Warnings);
        Assert.Equal([60.4, 2.5, 0.5, 30.2, 20], list.Equations.OrderBy(e => e.Lhs == depth).Select(e => Math.Round(e.Value!.Value, 6)));
    }

    [Fact]
    public async Task Rows_over_a_dimension_with_no_row_are_judged_from_the_model_and_a_healthy_part_carries_no_warning()
    {
        // S118: the sign evaluates each row from the rows' own definitions; a dimension with no row is read from the model.
        var (doc, depth, slotDepth, _) = await SlotBlockAsync("equations_unjudged");
        var r = await P.EquationSetManyAsync(doc, [Eq("g", "40mm"), Eq("half", "\"g\" / 2"), Eq(depth, "\"half\""),
            Eq("k", $"\"{slotDepth}\" * 2"), Eq("u", $"\"{depth}\" + 1mm")]);
        Assert.Null(r.Warnings);
        var list = await P.EquationListAsync(doc);
        Assert.Null(list.Warnings);
        Assert.Equal(10, list.Equations.Single(e => e.Lhs == "k").Value!.Value, 1e-6);

        // S92's state cannot be brought on: its reads (every row from others 0) judged over this part's rows and model.
        var named = await S.RunAsync("test", ctx =>
        {
            var (rows, known, lin, ang) = PropertiesService.ReadForSign(ctx);
            var state = rows.Select(e => (e.Lhs, e.Text, e.Global == true,
                EquationReadback.Rhs(e.Text) is { } rhs && EquationReadback.Literal(rhs) is null ? 0 : e.Value));
            return EquationReadback.Misreads(state, lin, ang, known).Select(m => m.Lhs).Order(StringComparer.Ordinal).ToList();
        }, RunOptions.Read(doc));
        Assert.Equal(new[] { depth, "half", "k", "u" }.Order(StringComparer.Ordinal), named);
    }

    [Fact]
    public async Task A_global_that_gives_a_dimension_through_another_equation_a_value_it_refuses_fails_and_is_rolled_back()
    {
        // S271: "g" = 0mm under "half" = "g" / 2 and the depth = "half": ok, the volume unchanged, every row over it read 0
        // while the depth stayed. The same 0 on the depth's own row was VERIFY_FAILED; through a global it is now too.
        var (doc, depth) = await BlockAsync("equations_dependent");
        await P.EquationSetManyAsync(doc, [Eq("g", "40mm"), Eq("half", "\"g\" / 2"), Eq(depth, "\"half\""), Eq("u", $"\"{depth}\" + 1mm")]);
        double start = (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value;
        Assert.Equal(BlockVolumeMm3, start, 1e-3);

        var e = await Assert.ThrowsAsync<SwException>(() => P.EquationSetAsync(doc, "g", "0mm"));
        Assert.True(e.Code == ErrorCodes.VerifyFailed, $"{e.Code}: {e.Message}");
        Assert.Contains(depth, e.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Rolled back to", e.Message);
        var list = (await P.EquationListAsync(doc)).Equations;
        Assert.Equal(40.0, list.Single(x => x.Lhs == "g").Value);
        Assert.Equal(20.0, list.Single(x => x.Lhs == "half").Value);
        Assert.Equal(21.0, list.Single(x => x.Lhs == "u").Value);
        Assert.Equal(start, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, 1e-3);

        // In a batch, the row whose global reached it is named; a value the depth takes still goes through.
        var bad = await Assert.ThrowsAsync<SwException>(() => P.EquationSetManyAsync(doc, [Eq("k", "1mm"), Eq("g", "0mm")]));
        Assert.True(bad.Code == ErrorCodes.VerifyFailed, $"{bad.Code}: {bad.Message}");
        Assert.Contains("1 of 2 equations", bad.Message);
        Assert.DoesNotContain((await P.EquationListAsync(doc)).Equations, x => x.Lhs == "k");
        var ok = await P.EquationSetAsync(doc, "g", "30mm");
        Assert.Equal(BlockVolumeMm3 * 15 / 20 - BlockVolumeMm3, ok.VolumeDeltaMm3!.Value, 1e-3);
    }

    [Fact]
    public async Task A_batch_with_a_row_that_fails_leaves_the_model_as_it_was()
    {
        var (doc, depth, slotDepth, _) = await SlotBlockAsync("equations_batch_bad");
        double start = (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value;

        // Refused before anything is written: the arguments, a name twice, an unknown name, a loop inside the batch.
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationSetManyAsync(doc, [])));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationSetManyAsync(doc, [Eq("T", "1mm")], "W", "5mm")));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationSetManyAsync(doc, [Eq("T", "1mm"), Eq("t", "2mm")])));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.EquationSetManyAsync(doc, [Eq("T", "1mm"), Eq("U", "")])));
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.EquationSetManyAsync(doc, [Eq("T", "15mm"), Eq("U", "\"Nope\" * 2")])));
        var loop = await Assert.ThrowsAsync<SwException>(() => P.EquationSetManyAsync(doc, [Eq("A", "\"B\" + 1mm"), Eq("B", "\"A\" * 2")]));
        Assert.Equal(ErrorCodes.InvalidArgument, loop.Code);
        Assert.Contains("circular", loop.Message);
        Assert.Empty((await P.EquationListAsync(doc)).Equations);

        // A new equation SOLIDWORKS won't take: the slot's depth can't be 0. The rows before it were written, the block's
        // depth among them; all of it is taken back, that depth, which had no equation, included.
        var bad = await Assert.ThrowsAsync<SwException>(() =>
            P.EquationSetManyAsync(doc, [Eq("T", "15mm"), Eq(depth, "\"T\" * 2"), Eq(slotDepth, "\"T\" - 15mm")]));
        Assert.True(bad.Code == ErrorCodes.FeatureFailed, $"{bad.Code}: {bad.Message}");
        Assert.Contains("Rolled back: every equation is as it was before the call", bad.Message);
        Assert.Empty((await P.EquationListAsync(doc)).Equations);
        Assert.Equal(start, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, 1e-3);

        // A row that fails after the rebuild, with equations already there: the slot's equation changed to one that gives 0,
        // which SOLIDWORKS drops without a word, keeping the old text (it used to come back ok with a warning).
        // Each is back at its text, the new one is gone, and the volume is the one from before.
        await P.EquationSetManyAsync(doc, [Eq("T", "15mm"), Eq(depth, "\"T\" * 2"), Eq(slotDepth, "\"T\" - 10mm")]);
        double grown = (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value;
        bad = await Assert.ThrowsAsync<SwException>(() =>
            P.EquationSetManyAsync(doc, [Eq("T", "20mm"), Eq("V", "\"T\" + 1mm"), Eq(slotDepth, "\"T\" - 20mm")]));
        Assert.True(bad.Code == ErrorCodes.VerifyFailed, $"{bad.Code}: {bad.Message}");
        Assert.Contains("kept the previous equation", bad.Message);
        Assert.Contains("Rolled back: every equation is as it was before the call", bad.Message);
        var list = (await P.EquationListAsync(doc)).Equations;
        Assert.Equal(3, list.Count);
        Assert.Contains("15mm", Assert.Single(list, e => e.Lhs == "T").Text);
        Assert.Contains("10mm", Assert.Single(list, e => e.Lhs.StartsWith(slotDepth, StringComparison.OrdinalIgnoreCase)).Text);
        Assert.DoesNotContain(list, e => e.Lhs == "V");
        Assert.Equal(grown, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, 1e-3);
    }

    // ------------------------------------------------------------------ configurations

    [Fact]
    public async Task Configurations_add_activate_and_delete()
    {
        string doc = await NewPartAsync("configs");
        var start = await P.ConfigListAsync(doc);
        string first = start.Active;
        int count = start.Configurations.Count;

        var a = await P.ConfigAddAsync(doc, "SwmcpLong");
        Assert.Equal("SwmcpLong", a.Active);
        Assert.Equal(first, a.Previous);
        var b = await P.ConfigAddAsync(doc, "SwmcpShort", activate: false);
        Assert.Equal("SwmcpLong", b.Active);
        Assert.Equal(count + 2, b.Configurations.Count);

        var c = await P.ConfigActivateAsync(doc, first);
        Assert.Equal(first, c.Active);
        Assert.Equal("SwmcpLong", c.Previous);
        Assert.Equal(first, (await P.ConfigListAsync(doc)).Active);

        var d = await P.ConfigDeleteAsync(doc, "swmcpshort"); // names match without case
        Assert.Equal("SwmcpShort", d.Configuration);
        Assert.DoesNotContain("SwmcpShort", d.Configurations);
        Assert.Equal(count + 1, d.Configurations.Count);
    }

    [Fact]
    public async Task Configuration_errors_are_typed()
    {
        string doc = await NewPartAsync("configs_bad");
        string active = (await P.ConfigListAsync(doc)).Active;
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.ConfigDeleteAsync(doc, active)));
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.ConfigActivateAsync(doc, "NoSuchConfiguration")));
        Assert.Equal(ErrorCodes.EntityNotFound, await Code(() => P.ConfigDeleteAsync(doc, "NoSuchConfiguration")));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.ConfigAddAsync(doc, active.ToUpperInvariant())));
        var again = await P.ConfigActivateAsync(doc, active); // already active: a no-op
        Assert.Equal(active, again.Active);
    }

    // ------------------------------------------------------------------ appearance

    [Fact]
    public async Task Appearance_colors_the_part_a_face_and_a_body()
    {
        var (doc, _) = await BlockAsync("appearance");
        var red = await P.AppearanceSetAsync(doc, [255, 0, 0]);
        Assert.Equal("part", red.Target);
        Assert.Equal([255, 0, 0], red.Appearance.ColorRgb);

        var glass = await P.AppearanceSetAsync(doc, [0, 0, 255], 0.5);
        Assert.Equal([255, 0, 0], glass.Previous!.ColorRgb);
        Assert.Equal(0.5, glass.Appearance.Transparency, 1e-3);

        var face = await P.AppearanceSetAsync(doc, [0, 255, 0], null, new EntityRef { At = [0, 20, 0] }); // the top face (y = 20)
        Assert.StartsWith("face", face.Target);
        Assert.Equal([0, 255, 0], face.Appearance.ColorRgb);

        var body = (await new InspectService(S).ModelInfoAsync(doc)).Bodies![0];
        var byId = await P.AppearanceSetAsync(doc, [255, 255, 0], null, new EntityRef { Id = body.Id });
        Assert.StartsWith("body", byId.Target);
        Assert.Equal([255, 255, 0], byId.Appearance.ColorRgb);
        var byName = await P.AppearanceSetAsync(doc, [0, 255, 255], null, new EntityRef { Name = body.Name }); // a body, not the feature
        Assert.StartsWith("body", byName.Target);
        Assert.Equal([255, 255, 0], byName.Previous!.ColorRgb);
    }

    [Fact]
    public async Task Appearance_arguments_are_validated()
    {
        var (doc, _) = await BlockAsync("appearance_bad");
        foreach (var bad in new[] { new[] { 300, 0, 0 }, new[] { 1, 2 }, new[] { -1, 0, 0 } })
            Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.AppearanceSetAsync(doc, bad)));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => P.AppearanceSetAsync(doc, [0, 0, 0], 1.5)));
        Assert.Equal(ErrorCodes.InvalidArgument,
            await Code(() => P.AppearanceSetAsync(doc, [0, 0, 0], null, new EntityRef { Type = "edge", At = [0, 20, 30] })));
        Assert.Equal(ErrorCodes.EntityNotFound,
            await Code(() => P.AppearanceSetAsync(doc, [0, 0, 0], null, new EntityRef { Name = "NoSuchBody" })));

        // 0-1 values are a likely mistake: applied as given (0-255), with a warning.
        var dark = await P.AppearanceSetAsync(doc, [1, 0, 0]);
        Assert.Equal([1, 0, 0], dark.Appearance.ColorRgb);
        Assert.Contains(dark.Warnings!, w => w.Contains("0-255"));

        // S340, through the tool: 'clear' goes with one target and nothing else.
        var tools = new SolidWorksMcp.Server.Tools.PropertiesTools(S);
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => tools.AppearanceSet(clear: true, appearance: "color", doc: doc)));
        Assert.Equal(ErrorCodes.InvalidArgument, await Code(() => tools.AppearanceSet(clear: true, targets: [new EntityRef { At = [0, 20, 30] }], doc: doc)));
        Assert.Contains("\"name\":\"color\"", await tools.AppearanceList(doc));
    }

    // ------------------------------------------------------------------ ownership

    [Fact]
    public async Task Foreign_documents_can_be_read_but_not_changed()
    {
        string title = await TestHooks.NewForeignPartAsync(S);
        try
        {
            Assert.Equal(ErrorCodes.NotOwned, await Code(() => P.PropSetAsync(title, "SwmcpX", "1")));
            Assert.Equal(ErrorCodes.NotOwned, await Code(() => P.MaterialSetAsync(title, "AISI 1020")));
            Assert.Equal(ErrorCodes.NotOwned, await Code(() => P.ConfigAddAsync(title, "SwmcpX")));
            Assert.Equal(ErrorCodes.NotOwned, await Code(() => P.AppearanceSetAsync(title, [255, 0, 0])));
            Assert.Equal(ErrorCodes.NotOwned, await Code(() => P.AppearanceClearAsync(title)));
            Assert.Equal(ErrorCodes.NotOwned, await Code(() => P.AppearanceSetAsync(title, null, appearance: "polished steel")));
            bool dirty = await TestHooks.SaveFlagAsync(S, title);
            Assert.Empty((await P.AppearanceListAsync(title)).Appearances);
            Assert.Equal(dirty, await TestHooks.SaveFlagAsync(S, title));
            await P.PropListAsync(title);
            Assert.NotEmpty((await P.ConfigListAsync(title)).Configurations);
            Assert.Empty((await P.EquationListAsync(title)).Equations);
        }
        finally
        {
            await TestHooks.CloseRawAsync(S, title);
        }
    }
}

/// <summary>The interop-free helpers of the properties toolset (no SOLIDWORKS needed).</summary>
public class PropertiesOfflineTests
{
    [Theory]
    [InlineData("\"W\" = 60mm", "W")]
    [InlineData("\"D1@Sketch1\" = \"W\" / 2", "D1@Sketch1")]
    [InlineData("  \"D1@Boss-Extrude1\"= 20", "D1@Boss-Extrude1")]
    public void The_left_hand_side_is_the_first_quoted_name(string text, string lhs) => Assert.Equal(lhs, EquationText.Lhs(text));

    [Fact]
    public void Left_hand_sides_are_normalized_and_checked()
    {
        Assert.Equal("W", EquationText.NormalizeLhs("\"W\""));
        Assert.Equal("D1@Sketch1", EquationText.NormalizeLhs("D1@Sketch1@Part1.Part"));
        Assert.True(EquationText.SameLhs("D1@Sketch1@Part1.Part", "d1@sketch1"));
        Assert.False(EquationText.SameLhs("W", "W2"));
        Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => EquationText.NormalizeLhs("W = 5")).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => EquationText.Expression("\"W\" = 5mm")).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => EquationText.Expression("\"W / 2")).Code);
        Assert.Equal("\"W\" = 60mm", EquationText.Build("W", "60mm"));
        Assert.True(EquationText.SameText("\"W\"=60MM", "\"W\" = 60mm"));
    }

    [Fact]
    public void Equations_name_their_features_and_dimensions()
    {
        // S54: what binds an equation to a feature is the name after '@' (or a suppression equation's left-hand side).
        Assert.Equal("Boss-Extrude1", EquationText.FeatureOf("D1@Boss-Extrude1"));
        Assert.Equal("Fillet1", EquationText.FeatureOf("Fillet1"));
        Assert.Null(EquationText.FeatureOf("W", global: true));
        Assert.Null(EquationText.FeatureOf("D1@Sketch1@bracket-1.Part"));
        Assert.Equal(["D1@Sketch1", "D2@Boss-Extrude1"], EquationText.DimensionNames("\"D1@Sketch1\" = \"W\" / 2 + \"D2@Boss-Extrude1\""));
        Assert.Equal(["D3@Cut1"], EquationText.DimensionNames("\"W\" = \"D3@Cut1\" * 2 + \"SW-Mass@Part1.SLDPRT\""));
        Assert.Empty(EquationText.DimensionNames("\"Fillet1\" = \"suppressed\""));
    }

    [Fact]
    public void Literals_and_references_parse()
    {
        Assert.Equal((60.0, "mm"), EquationText.Literal("60mm"));
        Assert.Equal((2.5, "in"), EquationText.Literal(" 2.5 in "));
        Assert.Equal((12.0, ""), EquationText.Literal("12"));
        Assert.Equal((-30.0, "deg"), EquationText.Literal("-30deg"));
        Assert.Null(EquationText.Literal("\"W\" / 2"));
        Assert.Equal(["W", "D2@Sketch1"], EquationText.References("\"D1@Sketch1\" = \"W\" / 2 + \"D2@Sketch1\""));
        Assert.Equal((0.0254, false), EquationText.UnitFactor("in"));
        Assert.Null(EquationText.UnitFactor("furlong"));
    }

    [Fact]
    public void Circular_references_are_found_through_other_equations()
    {
        (string, string)[] eqs = [("H", "\"H\" = \"W\" * 2"), ("D1@Sketch1", "\"D1@Sketch1\" = \"H\" + 5mm"), ("X", "\"X\" = 3mm")];
        Assert.Equal(["W", "W"], EquationText.Cycle("W", ["W"], eqs));
        Assert.Equal(["W", "H", "W"], EquationText.Cycle("W", ["h"], eqs));
        Assert.Equal(["W", "D1@Sketch1", "H", "W"], EquationText.Cycle("W", ["X", "D1@Sketch1"], eqs));
        Assert.Null(EquationText.Cycle("W", ["X"], eqs));
        Assert.Null(EquationText.Cycle("Y", ["H", "D1@Sketch1"], eqs)); // H uses W, which has no equation
        Assert.Null(EquationText.Cycle("W", [], eqs));
    }

    [Fact]
    public void The_rows_above_that_read_a_variable_are_found()
    {
        (int, string, string)[] rows = [(0, "end", "\"end\"= 91mm"), (1, "x", "\"x\"= \"end\" - \"gap\""), (2, "D1@Sketch1@Part1.Part", "\"D1@Sketch1@Part1.Part\" = \"GAP\" * 2"),
            (4, "late", "\"late\"= \"gap\"")];
        Assert.Equal([(1, "x", "\"end\" - \"gap\""), (2, "D1@Sketch1", "\"GAP\" * 2")], EquationText.ReadersAbove(3, "gap", rows));
        Assert.Empty(EquationText.ReadersAbove(1, "gap", rows));
    }

    [Fact]
    public void Expression_names_skip_keywords_and_other_documents()
    {
        Assert.Equal(["W", "D2@Sketch1"],
            EquationText.ExpressionReferences("iif(\"W\" > 5mm, \"suppressed\", \"Unsuppressed\") + \"D2@Sketch1\""));
        Assert.Empty(EquationText.ExpressionReferences("60mm"));
        Assert.True(EquationText.IsExternal("D1@Sketch1@bracket-1.Part"));
        Assert.True(EquationText.IsExternal("W@Part1<1>.Part"));
        Assert.True(EquationText.IsExternal("SW-Mass@Part1.SLDPRT"));
        Assert.False(EquationText.IsExternal("D1@Sketch1"));
        Assert.False(EquationText.IsExternal("W"));
    }

    [Fact]
    public void Property_values_are_validated_per_type()
    {
        Assert.Equal((30, "x"), PropertiesService.PropValue("text", "x"));
        Assert.Equal((5, "12.5"), PropertiesService.PropValue("number", " 12.5 ")); // swCustomInfoDouble: swCustomInfoNumber (3) takes whole numbers only
        Assert.Equal((11, "Yes"), PropertiesService.PropValue("yesno", "true"));
        Assert.Equal((64, "2026-10-22"), PropertiesService.PropValue("date", "2026-10-22"));
        Assert.Throws<SwException>(() => PropertiesService.PropValue("number", "12,5"));
        Assert.Throws<SwException>(() => PropertiesService.PropValue("color", "red"));
        Assert.True(PropertiesService.SameValue(3, "12.50", "12.5"));
        Assert.True(PropertiesService.SameValue(11, "YES", "Yes"));
        Assert.False(PropertiesService.SameValue(30, "a", "b"));
        Assert.True(PropertiesService.SameValue(30, "\"D1@Boss-Extrude1@Part1.SLDPRT\"", "\"D1@Boss-Extrude1\""));
        Assert.False(PropertiesService.SameValue(30, "\"D1@Boss-Extrude2@Part1.SLDPRT\"", "\"D1@Boss-Extrude1\""));
        Assert.Equal("yesno", PropertiesService.TypeName(11));
    }

    [Fact]
    public void Databases_load_from_folders_with_the_standard_one_first()
    {
        string dir = Path.Combine(Path.GetTempPath(), $"swmcp_mat_{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        try
        {
            static string Db(string cls, string name, string dens) =>
                "<?xml version=\"1.0\" encoding=\"utf-16\"?><mstns:materials xmlns:mstns=\"http://www.solidworks.com/sldmaterials\">" +
                $"<classification name=\"{cls}\"><material name=\"{name}\"><physicalproperties><DENS value=\"{dens}\" />" +
                "</physicalproperties></material></classification></mstns:materials>";
            File.WriteAllText(Path.Combine(dir, "a custom.sldmat"), Db("Custom", "My Alloy", "2800"), Encoding.Unicode);
            File.WriteAllText(Path.Combine(dir, "solidworks materials.sldmat"), Db("Steel", "Test Steel", "7850"), Encoding.Unicode);
            File.WriteAllText(Path.Combine(dir, "broken.sldmat"), "<not xml", Encoding.Unicode);
            var cat = MaterialCatalog.Load($"{dir};{dir}\\", allowNetwork: false); // the same folder twice is read once
            Assert.Equal(["SOLIDWORKS Materials", "a custom"], cat.Databases.Select(d => d.Name));
            Assert.Equal(["Test Steel", "My Alloy"], cat.Materials.Select(m => m.Name));
            Assert.Contains(cat.Warnings, w => w.Contains("broken.sldmat"));
            Assert.Equal(2800, cat.Materials[1].DensityKgM3);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    private static extern uint GetShortPathName(string longPath, StringBuilder shortPath, uint size);

    [Fact]
    public void One_folder_given_by_its_short_and_its_long_path_is_read_once()
    {
        // S104: a custom database under its 8.3 path and under its long path was listed twice.
        string dir = Path.Combine(Path.GetTempPath(), $"swmcp_material_folder_{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        try
        {
            File.WriteAllText(Path.Combine(dir, "a custom database.sldmat"),
                "<?xml version=\"1.0\" encoding=\"utf-16\"?><mstns:materials xmlns:mstns=\"http://www.solidworks.com/sldmaterials\">" +
                "<classification name=\"Custom\"><material name=\"My Alloy\"><physicalproperties><DENS value=\"2800\" />" +
                "</physicalproperties></material></classification></mstns:materials>", Encoding.Unicode);
            var sb = new StringBuilder(520);
            uint n = GetShortPathName(dir, sb, (uint)sb.Capacity);
            string shortDir = n > 0 ? sb.ToString() : dir;
            Assert.SkipWhen(string.Equals(shortDir, dir, StringComparison.OrdinalIgnoreCase), "8.3 names are off on this volume.");
            var cat = MaterialCatalog.Load($"{shortDir};{dir}", allowNetwork: false);
            Assert.Single(cat.Databases);
            Assert.Single(cat.Materials);
            Assert.Equal(Path.Combine(dir, "a custom database.sldmat"), cat.Databases[0].Path, ignoreCase: true);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void Folders_the_resolver_takes_to_one_long_path_are_read_once()
    {
        string dir = Path.Combine(Path.GetTempPath(), $"swmcp_material_alias_{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        try
        {
            File.WriteAllText(Path.Combine(dir, "one.sldmat"),
                "<?xml version=\"1.0\" encoding=\"utf-16\"?><mstns:materials xmlns:mstns=\"http://www.solidworks.com/sldmaterials\">" +
                "<classification name=\"Custom\"><material name=\"A\"><physicalproperties><DENS value=\"1\" />" +
                "</physicalproperties></material></classification></mstns:materials>", Encoding.Unicode);
            string alias = dir + "-8dot3"; // does not exist: only the resolver knows it is `dir`
            var cat = MaterialCatalog.Load($"{alias};{dir.ToUpperInvariant()}\\;{dir}", allowNetwork: false,
                longPath: p => p.StartsWith(alias, StringComparison.OrdinalIgnoreCase) ? dir : p);
            Assert.Single(cat.Databases);
            Assert.Single(cat.Materials);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void Material_databases_parse_classification_name_and_density()
    {
        const string xml = "<?xml version=\"1.0\" encoding=\"utf-16\"?>" +
            "<mstns:materials xmlns:mstns=\"http://www.solidworks.com/sldmaterials\" version=\"2008.03\">" +
            "<curves id=\"curve0\"><point x=\"1.0\" y=\"1.0\" /></curves>" +
            "<classification name=\"Metals\"><material name=\"Test Steel\" matid=\"1\"><shaders /><physicalproperties>" +
            "<EX displayname=\"Elastic modulus\" value=\"2.1E+11\" /><DENS displayname=\"Mass density\" value=\"0.79E+04\" />" +
            "</physicalproperties><custom><DENS value=\"1\" /></custom></material>" +
            "<material name=\"No Density\" /></classification>" +
            "<classification name=\"Plastics\"><material name=\"Test Plastic\"><physicalproperties><DENS value=\"1020\" />" +
            "</physicalproperties></material></classification></mstns:materials>";
        using var ms = new MemoryStream([.. Encoding.Unicode.GetPreamble(), .. Encoding.Unicode.GetBytes(xml)]);
        var rows = MaterialCatalog.Parse(ms, "Test DB");
        Assert.Equal(3, rows.Count);
        Assert.Equal(new MaterialCatalog.Entry("Test Steel", "Metals", "Test DB", 7900), rows[0]);
        Assert.Equal(new MaterialCatalog.Entry("No Density", "Metals", "Test DB", null), rows[1]);
        Assert.Equal(new MaterialCatalog.Entry("Test Plastic", "Plastics", "Test DB", 1020), rows[2]);
    }

    [Fact]
    public void Missing_or_network_folders_are_reported_not_thrown()
    {
        var cat = MaterialCatalog.Load(@"\\server\share\materials;C:\swmcp-no-such-folder", allowNetwork: false);
        Assert.Empty(cat.Materials);
        Assert.Contains(cat.Warnings, w => w.Contains("network folder"));
        Assert.Contains(cat.Warnings, w => w.Contains("No material database"));
        Assert.Equal("SOLIDWORKS Materials", MaterialCatalog.ApiName("solidworks materials"));
        Assert.True(MaterialCatalog.SameDatabase(@"C:\x\solidworks materials.sldmat", "SOLIDWORKS Materials"));
    }

    [Fact]
    public void Suggestions_rank_shared_words_first()
    {
        string[] names = ["6061 Alloy", "6061-T6 (SS)", "7075-T6, Plate (SS)", "AISI 1020", "AISI 1020 Steel, Cold Rolled", "ABS", "ABS PC",
            "Plain Carbon Steel"];
        Assert.Equal("6061-T6 (SS)", MaterialCatalog.Suggest(names, "Aluminum 6061-T6")[0]);
        Assert.Equal("AISI 1020", MaterialCatalog.Suggest(names, "AISI1020")[0]);
        Assert.Equal("ABS", MaterialCatalog.Suggest(names, "abs plastic")[0]);
        Assert.InRange(MaterialCatalog.Suggest(names, "PLA").Count, 1, 5);
        Assert.Empty(MaterialCatalog.Suggest([], "PLA"));
    }

    [Fact]
    public void The_installed_SOLIDWORKS_database_parses()
    {
        string? dir = InstalledMaterialFolder();
        Assert.SkipWhen(dir is null, "No SOLIDWORKS material folder (lang\\english\\sldmaterials) on this machine.");
        var cat = MaterialCatalog.Load(dir!, allowNetwork: false);
        var aisi = Assert.Single(cat.Materials, m => m.Name == "AISI 1020" && m.Database == MaterialCatalog.DefaultDatabase);
        Assert.Equal(7900, aisi.DensityKgM3);
        Assert.Equal("Steel", aisi.Classification);
        Assert.DoesNotContain(cat.Materials, m => m.Name == "PLA");
        Assert.Contains("6061-T6 (SS)", MaterialCatalog.Suggest(cat.Materials.Select(m => m.Name), "Aluminum 6061-T6"));
        Assert.All(cat.Materials.Where(m => m.Database == MaterialCatalog.DefaultDatabase), m => Assert.NotNull(m.DensityKgM3));
    }

    private static string? InstalledMaterialFolder()
    {
        foreach (var version in new[] { "2026", "2025", "2024", "2023" })
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey($@"SOFTWARE\SolidWorks\SOLIDWORKS {version}\Setup");
            if (key?.GetValue("SolidWorks Folder") is string root && Path.Combine(root, "lang", "english", "sldmaterials") is var dir &&
                Directory.Exists(dir))
                return dir;
        }
        return null;
    }
}
