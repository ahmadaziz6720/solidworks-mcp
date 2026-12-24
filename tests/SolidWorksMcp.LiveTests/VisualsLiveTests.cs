using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// Section views in screenshots against a live SOLIDWORKS (skipped without SWMCP_LIVE_TESTS=1). Oracles: the sectioned
/// image differs from the plain one, and the plain one is the same before and after.
/// </summary>
public class VisualsLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private ViewService V => new(S);

    private async Task<string> HoledBlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        var fs = new FeatureService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 20 }]);
        await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        return doc;
    }

    [Fact]
    public async Task A_section_cuts_the_image_and_is_removed_afterwards()
    {
        string doc = await HoledBlockAsync("vis_section");
        var plain = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        var cut = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false,
            new EntityRef { Name = "front" }, 0, false);
        Assert.NotNull(cut.Section);
        Assert.NotEqual(plain.Png, cut.Png);
        var again = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        Assert.Equal(plain.Png, again.Png); // the section is gone
        await Assert.ThrowsAsync<SwException>(() => V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false,
            new EntityRef { Type = "face", At = [0, 10, 10] }, 0, false)); // the hole's face isn't planar
    }

    /// <summary>
    /// S65 (d): zoom to fit took in geometry far from the part that the image does not show, leaving the part a sliver of
    /// it. SOLIDWORKS' fit takes in every sketch, shown or hidden (a construction line in an absorbed sketch, the 3D sketch
    /// holding an axis's points), not reference axes. Oracle: the block's share of the image (pixels that differ from the
    /// empty part's image) against its share before the far geometry was added.
    /// </summary>
    [Fact]
    public async Task Zoom_to_fit_takes_what_the_image_shows_and_axes_are_hidden()
    {
        const int AxesToggle = 4; // swDisplayAxes
        string doc = await NewPartAsync("vis_fit");
        Assert.True(await TestHooks.DocToggleAsync(S, doc, AxesToggle, true)); // axes shown, as in the session that met it
        var blank = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        var sk = new SketchService(S);
        var fs = new FeatureService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 40, HeightMm = 40 }]);
        await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        var block = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        double alone = Share(blank.Png, block.Png);

        // An axis through the block: hidden by default and the toggle back on after; shown with hideAxes:false.
        await new ReferenceService(S).AxisAsync(doc, "two_planes", [new EntityRef { Name = "front" }, new EntityRef { Name = "right" }], null, null);
        var hidden = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        Assert.True(await TestHooks.DocToggleAsync(S, doc, AxesToggle));
        var shown = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false, false);
        Assert.True(await TestHooks.DocToggleAsync(S, doc, AxesToggle));
        double axisPixels = Share(block.Png, shown.Png) - Share(block.Png, hidden.Png);
        Assert.True(axisPixels > 2e-4, $"the axis drawn with hideAxes:false: {axisPixels:0.00000} of the image");
        Assert.False(await TestHooks.DocToggleAsync(S, doc, AxesToggle, false)); // hidden by the document: stays so
        await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        Assert.False(await TestHooks.DocToggleAsync(S, doc, AxesToggle));
        Assert.True(await TestHooks.DocToggleAsync(S, doc, AxesToggle, true));

        // A hole whose sketch holds a construction line 150 mm out: the sketch is absorbed, hidden, and out of the fit.
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 10 },
            new SketchEntity { Kind = "centerline", From = [150, -60], To = [150, 60] }]);
        await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        double withLine = Share(blank.Png, (await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false)).Png);
        Assert.True(withLine >= 0.95 * alone && withLine <= 1.05 * alone,
            $"the block's share of the image with a hidden construction line 150 mm out: {withLine:0.0000}, without it {alone:0.0000}");

        // An axis 300 mm out through coordinates: its points' 3D sketch is shown, so in the fit, until hideSketches.
        await new ReferenceService(S).AxisAsync(doc, "two_points", null, [[300, 0, -200], [300, 0, 200]], null);
        double sketchShown = Share(blank.Png, (await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false)).Png);
        Assert.True(sketchShown < 0.2 * alone, $"the shown 3D sketch left out of the fit: {sketchShown:0.0000} of {alone:0.0000}");
        double sketchHidden = Share(blank.Png, (await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, true, 512, null, false)).Png);
        Assert.True(sketchHidden >= 0.95 * alone && sketchHidden <= 1.05 * alone,
            $"with hideSketches the block's share {sketchHidden:0.0000}, without the axis {alone:0.0000}");
        Assert.True(await TestHooks.DocToggleAsync(S, doc, AxesToggle));    }

    /// <summary>
    /// S88: a shown sketch past the bodies (the 3D sketch of an axis through points 300 mm out) is in the fit by design
    /// (S65 (d)), which leaves the part small; the result says so, naming the sketch and <c>hideSketches</c>. Not when the
    /// sketches are hidden, nor for the block alone, nor for a shown arc 3 mm past it whose circle reaches far past.
    /// </summary>
    [Fact]
    public async Task A_fit_that_takes_in_a_shown_sketch_past_the_bodies_warns()
    {
        string doc = await NewPartAsync("vis_fitwarn");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 40, HeightMm = 40 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 40 });
        var alone = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        Assert.DoesNotContain(alone.Warnings ?? [], w => w.Contains("hideSketches"));

        // A shown sketch 3 mm past the block, a shallow arc whose circle (r ≈ 200 mm) reaches far past it: no warning.
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "arc", Start = [-20, 22], Mid = [0, 23], End = [20, 22] }]);
        await sk.FinishAsync(doc);
        var near = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        Assert.False((near.Warnings ?? []).Any(w => w.Contains("hideSketches")), $"a warning for a sketch 3 mm past: [{string.Join(" | ", near.Warnings ?? [])}]");

        await new ReferenceService(S).AxisAsync(doc, "two_points", null, [[0, -20, 300], [0, 20, 300]], null);
        var shown = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, false, 512, null, false);
        string? warning = (shown.Warnings ?? []).FirstOrDefault(w => w.Contains("hideSketches"));
        Assert.True(warning is not null, $"no warning of the fit taking in the axis's sketch: [{string.Join(" | ", shown.Warnings ?? [])}]");
        Assert.Contains("3DSketch", warning);
        Assert.DoesNotContain("Sketch2", warning);
        var hidden = await V.ScreenshotAsync(doc, "iso", true, "shaded_edges", true, true, 512, null, false);
        Assert.DoesNotContain(hidden.Warnings ?? [], w => w.Contains("hideSketches"));
        var unfitted = await V.ScreenshotAsync(doc, "iso", false, "shaded_edges", true, false, 512, null, false);
        Assert.DoesNotContain(unfitted.Warnings ?? [], w => w.Contains("hideSketches"));
    }

    // ------------------------------------------------------------------ appearances (S335)

    private PropertiesService P => new(S);

    private static readonly int[] Steel = [144, 144, 136], Copper = [160, 88, 72]; // what AISI 1020 and Copper show from above

    /// <summary>A 60 x 60 x 10 block at the origin and a 20 x 20 x 10 one beside it, two bodies, colored: part yellow, small body red, the big one's top green.</summary>
    private async Task<string> TwoBlocksAsync(string name, bool colored = false)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        foreach (var (x, size) in new[] { (0.0, 60.0), (50.0, 20.0) })
        {
            await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [x, 0], WidthMm = size, HeightMm = size }]);
            await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false });
        }
        if (!colored) return doc;
        await P.AppearanceSetAsync(doc, [200, 200, 0]);
        await P.AppearanceSetAsync(doc, [255, 0, 0], null, new EntityRef { Name = await BodyAsync(doc, 4000) });
        await P.AppearanceSetAsync(doc, [0, 255, 0], null, new EntityRef { At = [0, 10, 0] });
        return doc;
    }

    private async Task<string> BodyAsync(string doc, double volumeMm3) =>
        (await new MeasureService(S).BodyListAsync(doc)).Bodies.Single(b => Math.Abs(b.VolumeMm3!.Value - volumeMm3) < 1).Name;

    /// <summary>The picture from above: the color at its middle (the big block's top) and the share of it in strong colors.</summary>
    private async Task<(int[] Middle, double Strong)> LookAsync(string doc)
    {
        var (w, h, p) = Decode((await V.ScreenshotAsync(doc, "top", true, "shaded", true, true, 256, null, false)).Png);
        int at = 3 * (h / 2 * w + w / 2);
        return ([p[at], p[at + 1], p[at + 2]],
            Enumerable.Range(0, w * h).Count(i => Math.Max(p[3 * i], Math.Max(p[3 * i + 1], p[3 * i + 2])) - Math.Min(p[3 * i], Math.Min(p[3 * i + 1], p[3 * i + 2])) > 60) / (double)(w * h));
    }

    private static void Shows(int[] want, int[] got, string when) =>
        Assert.True(want.Zip(got).All(c => Math.Abs(c.First - c.Second) <= 14), $"{when}: the block shows [{string.Join(", ", got)}] for [{string.Join(", ", want)}]");

    /// <summary>
    /// S335: the colors a STEP brings in stay over the material's appearance, and nothing took them away. The file is the two
    /// blocks below, colored, exported once: an export here would leave SOLIDWORKS refusing every material after it (S336).
    /// </summary>
    [Fact]
    public async Task Clear_gives_a_step_part_its_material_s_appearance()
    {
        string dir = Directory.CreateTempSubdirectory("swmcp_vis").FullName;
        try
        {
            string step = Path.Combine(dir, "colored-blocks.step");
            File.Copy(Path.Combine(AppContext.BaseDirectory, "Data", "colored-blocks.step"), step);
            string doc = (await new OpenService(S).OpenAsync(step, false, null)).Document.Handle;
            Track(doc);
            var set = await P.MaterialSetAsync(doc, "AISI 1020");
            Shows([0, 184, 0], (await LookAsync(doc)).Middle, "the material set");
            Assert.Contains(set.Warnings ?? [], w => w.Contains("clear:true"));
            var again = await P.MaterialSetAsync(doc, "AISI 1020");
            Assert.True(again.Unchanged);

            var clear = await P.AppearanceClearAsync(doc);
            Assert.Equal((4, 1), (clear.AppearancesBefore, clear.AppearancesAfter)); // two bodies, a face and the material's
            Assert.Equal("polished steel", clear.MaterialAppearance);
            Assert.Equal([198, 193, 188], clear.Shows!.ColorRgb);
            Assert.Equal(3, clear.Removed!.Count);
            var look = await LookAsync(doc);
            Shows(Steel, look.Middle, "cleared");
            Assert.Equal(0, look.Strong);

            var nothing = await P.AppearanceClearAsync(doc);
            Assert.Contains(nothing.Checks, c => c.Contains("nothing changed"));
            Assert.Equal((1, 1), (nothing.AppearancesBefore, nothing.AppearancesAfter));
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch (IOException) { /* SOLIDWORKS' current directory */ }
        }
    }

    [Fact]
    public async Task Material_set_puts_a_lost_appearance_back_and_says_when_nothing_changed()
    {
        string doc = await TwoBlocksAsync("vis_material");
        var first = await P.MaterialSetAsync(doc, "AISI 1020");
        Shows(Steel, (await LookAsync(doc)).Middle, "the material set");
        Assert.Null(first.Unchanged);
        Assert.True((await P.MaterialSetAsync(doc, "AISI 1020")).Unchanged);

        // The material's appearance taken away: SOLIDWORKS alone gives the default color back under the material's name.
        Assert.True(await TestHooks.RemovePartAppearanceRawAsync(S, doc));
        var back = await P.MaterialSetAsync(doc, "AISI 1020");
        Shows(Steel, (await LookAsync(doc)).Middle, "its appearance gone, the same material set");
        Assert.Null(back.Unchanged);
        Assert.Contains(back.Checks, c => c.Contains("applied again"));
        Assert.Equal("polished steel", back.Appearance);

        // Another material: its own color, not the steel's on the copper's appearance.
        var copper = await P.MaterialSetAsync(doc, "Copper");
        Shows(Copper, (await LookAsync(doc)).Middle, "another material set");
        Assert.Equal("polished copper", copper.Appearance);
        Assert.Null(copper.Warnings);

        // A color set over the material's stays, and is told.
        await P.AppearanceSetAsync(doc, [0, 0, 255]);
        foreach (string name in new List<string> { "Copper", "AISI 1020" })
        {
            var kept = await P.MaterialSetAsync(doc, name);
            Assert.Equal([0, 0, 255], kept.ColorRgb!);
            Assert.Contains(kept.Warnings ?? [], w => w.Contains("[0, 0, 255]") && w.Contains("clear:true"));
            Assert.Equal(name == "Copper" ? true : null, kept.Unchanged);
        }
        var tools = new SolidWorksMcp.Server.Tools.PropertiesTools(S);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => tools.AppearanceSet([1, 2, 3], clear: true, doc: doc))).Code);
        Assert.Null((await P.AppearanceClearAsync(doc)).Warnings);
        Shows(Steel, (await LookAsync(doc)).Middle, "cleared");
        await P.ConfigAddAsync(doc, "Other");
        Assert.Contains((await P.AppearanceClearAsync(doc)).Warnings ?? [], w => w.Contains("can have appearances of their own"));
    }

    [Fact]
    public async Task Every_result_gives_an_appearance_the_color_the_part_shows()
    {
        // S345: material_set said polished steel is [198, 193, 188], appearance_list and the rest [165, 158, 150]; the
        // part shows the first (the screenshot's [144, 144, 136] is 0.73 of it, as a pure 255 shows as 184).
        int[] steel = [198, 193, 188], brass = [211, 170, 33];
        string doc = await TwoBlocksAsync("vis_onecolor");
        var set = await P.MaterialSetAsync(doc, "AISI 1020");
        Shows(Steel, (await LookAsync(doc)).Middle, "the material set");
        Assert.Equal(steel, set.ColorRgb!);
        Assert.Equal(steel, Assert.Single((await P.AppearanceListAsync(doc)).Appearances).ColorRgb);

        var lib = await P.AppearanceSetAsync(doc, null, appearance: "polished brass");
        Assert.Equal(brass, lib.Appearance.ColorRgb);
        Assert.Equal(steel, lib.Previous!.ColorRgb);
        Assert.Equal(brass, Assert.Single((await P.AppearanceListAsync(doc)).Appearances).ColorRgb);

        var clear = await P.AppearanceClearAsync(doc);
        Assert.Contains(clear.Removed!, x => x.Contains("[211, 170, 33]"));
        Assert.Equal(steel, clear.Shows!.ColorRgb);

        // A plain color over the finish: the result and the next call's 'previous' say the color set.
        var plain = await P.AppearanceSetAsync(doc, [0, 0, 255]);
        Assert.Equal([0, 0, 255], plain.Appearance.ColorRgb);
        var next = await P.AppearanceSetAsync(doc, [255, 0, 0]);
        Assert.Equal([0, 0, 255], next.Previous!.ColorRgb);
    }

    [Fact]
    public async Task Clear_takes_every_kind_in_every_display_state_and_keeps_a_body_s_material()
    {
        string doc = await TwoBlocksAsync("vis_clear", colored: true);
        string small = await BodyAsync(doc, 4000);
        // No material: what is left is SOLIDWORKS' default color.
        var none = await P.AppearanceClearAsync(doc);
        Assert.Equal((3, 0), (none.AppearancesBefore, none.AppearancesAfter));
        Assert.Null(none.MaterialAppearance);
        Assert.Equal(0, (await LookAsync(doc)).Strong);

        await P.MaterialSetAsync(doc, "AISI 1020");
        Assert.Equal("Copper", await TestHooks.BodyMaterialRawAsync(S, doc, small, "Copper"));
        await TestHooks.ColorRawAsync(S, doc, "feature", [255, 0, 255]);
        string first = (await P.ConfigListAsync(doc)).DisplayStates![0];
        await TestHooks.ColorRawAsync(S, doc, "body in this state", [255, 0, 0]);
        await P.DisplayStateAsync(doc, "add", "Second");
        await TestHooks.ColorRawAsync(S, doc, "body in this state", [0, 0, 255]);
        await P.AppearanceSetAsync(doc, [0, 255, 0], null, new EntityRef { At = [0, 10, 0] });
        await P.AppearanceSetAsync(doc, [9, 9, 9]);

        // One face, then a body: the rest stays.
        var face = await P.AppearanceClearAsync(doc, new EntityRef { At = [0, 10, 0] });
        Assert.StartsWith("face", face.Target);
        Assert.Equal((1, 0), (face.AppearancesBefore, face.AppearancesAfter));
        var part = await P.AppearanceSetAsync(doc, [9, 9, 9]);
        Assert.Equal([9, 9, 9], part.Previous!.ColorRgb);

        var all = await P.AppearanceClearAsync(doc);
        Assert.Equal(2, all.AppearancesAfter); // the part's material's and the body's
        foreach (string state in new List<string> { "Second", first })
        {
            await P.DisplayStateAsync(doc, "activate", state);
            Shows(Steel, (await LookAsync(doc)).Middle, state);
            var body = await P.AppearanceClearAsync(doc, new EntityRef { Name = small });
            Assert.Equal([214, 119, 94], body.Shows!.ColorRgb);
            Assert.Contains(body.Checks, c => c.Contains("nothing changed"));
        }
    }

    [Fact]
    public async Task Clear_takes_a_component_s_color_and_leaves_its_part()
    {
        string part = await TwoBlocksAsync("vis_comp");
        await P.MaterialSetAsync(part, "AISI 1020");
        string dir = Directory.CreateTempSubdirectory("swmcp_vis").FullName;
        string file = Path.Combine(dir, $"vis_comp_{Guid.NewGuid().ToString("N")[..6]}.sldprt");
        await new DocumentService(S).SaveAsync(part, "as", file, false);
        string asm = (await new DocumentService(S).NewAsync("assembly", "mmgs", null, $"vis_asm_{Guid.NewGuid().ToString("N")[..6]}")).Document.Handle;
        Track(asm);
        var names = new List<string>();
        foreach (double y in new[] { 0.0, 100 })
            names.Add((await new AssemblyService(S).InsertAsync(new AsmInsertRequest { Doc = asm, Path = file, OriginMm = [0, y, 0] })).Component.Name);
        foreach (var n in names) await TestHooks.ColorRawAsync(S, asm, n, [255, 0, 0]);
        Shows([184, 0, 0], (await LookAsync(asm)).Middle, "colored");

        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => P.AppearanceClearAsync(asm))).Code);
        var clear = await P.AppearanceClearAsync(asm, new EntityRef { Name = names[1] }); // the upper one
        Assert.Equal((1, 0), (clear.AppearancesBefore, clear.AppearancesAfter));
        Shows(Steel, (await LookAsync(asm)).Middle, "the upper one cleared");
        Assert.Equal(1, (await P.AppearanceClearAsync(asm, new EntityRef { Name = names[0] })).AppearancesBefore); // the other kept its own
        Assert.Contains((await P.AppearanceClearAsync(part)).Checks, c => c.Contains("nothing changed"));
    }

    // ------------------------------------------------------------------ library appearances and their list (S340)

    private const string Satin = "satin finish aluminum", Glass = "clear glass";

    /// <summary>"name [r,g,b] t: on, on" per row, sorted: a listing to compare before and after a save.</summary>
    private static List<string> Listed(AppearanceListResult list) =>
        [.. list.Appearances.Select(a => $"{a.Name} [{string.Join(",", a.ColorRgb)}] {a.Transparency.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)}: " +
                                         string.Join(", ", a.On.Order(StringComparer.Ordinal))).Order(StringComparer.Ordinal)];

    private static void Lists(IEnumerable<string> want, AppearanceListResult list) =>
        Assert.True(want.Order(StringComparer.Ordinal).SequenceEqual(Listed(list)), "listed: " + string.Join(" | ", Listed(list)));

    /// <summary>A block 60 x 60 x 10 at the origin and three 20 x 20 x 10 ones beside it: four bodies, their names by place.</summary>
    private async Task<(string Doc, string[] Bodies)> FourBlocksAsync(string name)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        var names = new List<string>();
        foreach (var (x, size) in new[] { (0.0, 60.0), (50.0, 20.0), (80.0, 20.0), (110.0, 20.0) })
        {
            await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [x, 0], WidthMm = size, HeightMm = size }]);
            names.Add((await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10, Merge = false })).Feature!.Name);
        }
        return (doc, [.. names]);
    }

    private async Task<string> SavedAgainAsync(string doc, string file)
    {
        await new DocumentService(S).SaveAsync(doc, "inPlace", null, false);
        await new DocumentService(S).CloseAsync(doc, false, false);
        string again = (await new OpenService(S).OpenAsync(file, false, null)).Document.Handle;
        Track(again);
        return again;
    }

    [Fact]
    public async Task Library_appearances_go_on_several_bodies_in_one_call_are_listed_and_saved()
    {
        var (doc, b) = await FourBlocksAsync("vis_library");
        Assert.Empty((await P.AppearanceListAsync(doc)).Appearances);
        string file = Path.Combine(Directory.CreateTempSubdirectory("swmcp_vis").FullName, $"vis_library_{Guid.NewGuid().ToString("N")[..6]}.sldprt");
        await new DocumentService(S).SaveAsync(doc, "as", file, false);
        Assert.False(await TestHooks.SaveFlagAsync(S, doc));

        // Three bodies in one call: one look, and the part reads changed, which SOLIDWORKS does not do for it.
        var three = await P.AppearanceSetAsync(doc, null, appearance: Satin, targets: [.. b[..3].Select(n => new EntityRef { Name = n })]);
        Assert.Equal((3, Satin), (three.Targets!.Count, three.Appearance.Name));
        Assert.True(await TestHooks.SaveFlagAsync(S, doc), "the part does not read changed after a library appearance");
        string[] want = [$"{Satin} [221,232,255] 0: body '{b[0]}', body '{b[1]}', body '{b[2]}'"];
        Lists(want, await P.AppearanceListAsync(doc));
        doc = await SavedAgainAsync(doc, file);
        Lists(want, await P.AppearanceListAsync(doc));
        Assert.False(await TestHooks.SaveFlagAsync(S, doc), "appearance_list marked the part changed");

        // One of them recolored in the same finish, the fourth in glass by the end of its path.
        var red = await P.AppearanceSetAsync(doc, [200, 0, 0], null, new EntityRef { Name = b[0] }, appearance: Satin);
        Assert.Equal((Satin, Satin), (red.Appearance.Name, red.Previous!.Name));
        Assert.Equal([200, 0, 0], red.Appearance.ColorRgb);
        var glass = await P.AppearanceSetAsync(doc, null, 0.25, new EntityRef { Name = b[3] }, appearance: "gloss/Clear Glass.p2m");
        Assert.Equal(0.25, glass.Appearance.Transparency);
        want =
        [
            $"{Satin} [200,0,0] 0: body '{b[0]}'", $"{Satin} [221,232,255] 0: body '{b[1]}', body '{b[2]}'", $"{Glass} [255,255,255] 0.25: body '{b[3]}'",
        ];
        Lists(want, await P.AppearanceListAsync(doc));
        Assert.True((await LookAsync(doc)).Middle is [> 100, < 60, < 60]);
        var capped = await P.AppearanceListAsync(doc, 1);
        Assert.Equal(1, capped.Appearances.Single(a => a.More is not null).More);
        Assert.Contains(capped.Warnings!, w => w.Contains("raise 'limit'"));
        doc = await SavedAgainAsync(doc, file);
        Lists(want, await P.AppearanceListAsync(doc));

        // Cleared, saved and opened again: none.
        var clear = await P.AppearanceClearAsync(doc);
        Assert.Equal((3, 0), (clear.AppearancesBefore, clear.AppearancesAfter));
        doc = await SavedAgainAsync(doc, file);
        Assert.Contains("default color", (await P.AppearanceListAsync(doc)).Note);
    }

    [Fact]
    public async Task A_color_keeps_the_finish_of_a_library_appearance()
    {
        var (doc, b) = await FourBlocksAsync("vis_finish");
        // A name not in the library, one that two files have, no color or appearance, 'target' beside 'targets': refused, nothing set.
        var wrong = await Assert.ThrowsAsync<SwException>(() => P.AppearanceSetAsync(doc, null, appearance: "satin finish aluminium"));
        Assert.Equal(ErrorCodes.EntityNotFound, wrong.Code);
        Assert.Contains($"'{Satin}'", wrong.Message);
        Assert.Equal(ErrorCodes.EntityAmbiguous, (await Assert.ThrowsAsync<SwException>(() => P.AppearanceSetAsync(doc, null, appearance: "cosmetic hole pattern"))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => P.AppearanceSetAsync(doc, null))).Code);
        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() =>
            P.AppearanceSetAsync(doc, [1, 2, 3], null, new EntityRef { Name = b[0] }, targets: [new EntityRef { Name = b[1] }]))).Code);
        Assert.Empty((await P.AppearanceListAsync(doc)).Appearances);

        await P.AppearanceSetAsync(doc, null, appearance: "polished steel");
        var part = await P.AppearanceSetAsync(doc, [0, 0, 200]);
        Assert.Contains(part.Checks!, c => c.Contains("'polished steel' is kept"));
        Assert.Equal("polished steel", part.Appearance.Name);
        Lists(["polished steel [0,0,200] 0: the part"], await P.AppearanceListAsync(doc));
        Assert.True((await LookAsync(doc)).Middle is [< 60, < 60, > 100]);

        // The faces on top by a query, then a color on one of them and on two bodies, one of those with a finish. SOLIDWORKS' own
        // color call on a face that shares its appearance takes it off the list, and on a body it replaces the finish.
        var tops = await P.AppearanceSetAsync(doc, null, appearance: Satin, targets: [new EntityRef { Where = System.Text.Json.JsonSerializer.SerializeToElement(new { type = "face", normal = "+y" }), Expect = 4 }]);
        Assert.Equal(4, tops.Targets!.Count);
        var face = await P.AppearanceSetAsync(doc, [0, 200, 0], null, new EntityRef { At = [0, 10, 0] });
        Assert.Contains(face.Checks!, c => c.Contains($"'{Satin}' is kept"));
        Assert.Equal(Satin, face.Appearance.Name);
        await P.AppearanceSetAsync(doc, null, appearance: Satin, targets: [new EntityRef { Name = b[3] }]);
        var two = await P.AppearanceSetAsync(doc, [200, 0, 0], targets: [new EntityRef { Name = b[2] }, new EntityRef { Name = b[3] }]);
        Assert.Null(two.Warnings);
        Assert.Equal([null, Satin], two.Targets!.Select(t => t.Previous?.Name));
        await P.AppearanceSetAsync(doc, [0, 0, 7], null, new EntityRef { At = [50, 10, 0] }, appearance: "color");
        Assert.Contains((await P.AppearanceSetAsync(doc, [9, 9, 9])).Warnings!, w => w.Contains("hide the part's"));
        Lists([
            "polished steel [9,9,9] 0: the part", $"color [200,0,0] 0: body '{b[2]}'", $"{Satin} [200,0,0] 0: body '{b[3]}'",
            $"{Satin} [0,200,0] 0: a face of '{b[0]}'", $"color [0,0,7] 0: a face of '{b[1]}'", $"{Satin} [221,232,255] 0: a face of '{b[2]}', a face of '{b[3]}'",
        ], await P.AppearanceListAsync(doc));
    }

    [Fact]
    public async Task Components_take_appearances_and_are_listed_with_their_parts_own()
    {
        var (part, b) = await FourBlocksAsync("vis_asmlook");
        await P.AppearanceSetAsync(part, null, appearance: "polished steel");
        await P.AppearanceSetAsync(part, [0, 200, 0], null, new EntityRef { Name = b[1] });
        await P.ConfigAddAsync(part, "Other");
        Assert.Contains((await P.AppearanceListAsync(part)).Warnings!, w => w.Contains("1 other configuration"));
        string file = Path.Combine(Directory.CreateTempSubdirectory("swmcp_vis").FullName, $"vis_asmlook_{Guid.NewGuid().ToString("N")[..6]}.sldprt");
        await new DocumentService(S).SaveAsync(part, "as", file, false);
        string asm = (await new DocumentService(S).NewAsync("assembly", "mmgs", null, $"vis_asm_{Guid.NewGuid().ToString("N")[..6]}")).Document.Handle;
        Track(asm);
        var c = new List<string>();
        foreach (var (y, config) in new[] { (0.0, "Default"), (100, "Default"), (200, "Other") })
            c.Add((await new AssemblyService(S).InsertAsync(new AsmInsertRequest { Doc = asm, Path = file, OriginMm = [0, y, 0], Configuration = config })).Component.Name);
        string own = Path.ChangeExtension(Path.GetFileName(file), ".SLDPRT"), first = $" of {own} ({c[0]}, {c[1]})", other = $" of {own} ({c[2]})";
        string green = string.Join(", ", new[] { $"body '{b[1]}'{first}", $"body '{b[1]}'{other}" }.Order(StringComparer.Ordinal));
        string[] parts = [$"polished steel [198,193,188] 0: the part{first}, the part{other}", $"color [0,200,0] 0: {green}"];
        Lists(parts, await P.AppearanceListAsync(asm));

        Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => P.AppearanceSetAsync(asm, [1, 2, 3]))).Code);
        var red = await P.AppearanceSetAsync(asm, [200, 0, 0], null, new EntityRef { Name = c[2] }); // the uppermost
        Assert.Null(red.Previous);
        Assert.True((await LookAsync(asm)).Middle is [> 100, < 60, < 60]);
        var both = await P.AppearanceSetAsync(asm, null, appearance: Satin, targets: [new EntityRef { Name = c[0] }, new EntityRef { Name = c[1] }]);
        Assert.Equal(2, both.Targets!.Count);
        Assert.Contains((await P.AppearanceSetAsync(asm, [200, 200, 0], null, new EntityRef { Name = c[1] })).Checks!, x => x.Contains($"'{Satin}' is kept"));
        Lists([.. parts, $"color [200,0,0] 0: component '{c[2]}'", $"{Satin} [221,232,255] 0: component '{c[0]}'", $"{Satin} [200,200,0] 0: component '{c[1]}'"],
            await P.AppearanceListAsync(asm));
        Assert.DoesNotContain(Listed(await P.AppearanceListAsync(part)), x => x.Contains(Satin)); // the part itself keeps its own
        Assert.Equal(1, (await P.AppearanceClearAsync(asm, new EntityRef { Name = c[1] })).AppearancesBefore);
    }

    /// <summary>The share of pixels that differ from <paramref name="blank"/>'s (same size) by more than a faint shade.</summary>
    private static double Share(byte[] blank, byte[] png)
    {
        var (w, h, a) = Decode(blank);
        var (w2, h2, b) = Decode(png);
        Assert.Equal((w, h), (w2, h2));
        int n = 0;
        for (int i = 0; i < a.Length; i += 3)
            if (Math.Abs(a[i] - b[i]) + Math.Abs(a[i + 1] - b[i + 1]) + Math.Abs(a[i + 2] - b[i + 2]) > 48) n++;
        return (double)n / (w * h);
    }

    /// <summary>Decodes the server's own PNG (8-bit RGB, filters None or Sub).</summary>
    private static (int W, int H, byte[] Rgb) Decode(byte[] png)
    {
        int w = 0, h = 0;
        using var idat = new MemoryStream();
        for (int p = 8; p < png.Length;)
        {
            int len = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(p));
            string type = System.Text.Encoding.ASCII.GetString(png, p + 4, 4);
            if (type == "IHDR")
            {
                w = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(p + 8));
                h = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(p + 12));
            }
            else if (type == "IDAT") idat.Write(png, p + 8, len);
            p += 12 + len;
        }
        idat.Position = 0;
        using var z = new System.IO.Compression.ZLibStream(idat, System.IO.Compression.CompressionMode.Decompress);
        using var raw = new MemoryStream();
        z.CopyTo(raw);
        var data = raw.ToArray();
        int stride = w * 3;
        var rgb = new byte[stride * h];
        for (int y = 0; y < h; y++)
        {
            byte filter = data[y * (stride + 1)];
            Assert.InRange(filter, (byte)0, (byte)1);
            for (int i = 0; i < stride; i++)
            {
                byte v = data[y * (stride + 1) + 1 + i];
                rgb[y * stride + i] = (byte)(filter == 1 && i >= 3 ? v + rgb[y * stride + i - 3] : v);
            }
        }
        return (w, h, rgb);
    }
}
