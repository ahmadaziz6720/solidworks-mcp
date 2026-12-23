using System.Globalization;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// The drawing tools (doc_new type=drawing, drw_*) against a live SOLIDWORKS (skipped without SWMCP_LIVE_TESTS=1). Oracle:
/// a 100 (x) × 60 (y) × 20 (z) block on the front plane, centred on the origin in x and y (z from 0 to 20), whose width
/// and height are driving sketch dimensions, optionally with a Ø20 hole through its centre, saved under a test folder
/// (views need a saved model). Its front view is 100:60 at the view scale, the top view 100:20, the right view 20:60.
/// Every tool has a positive test and negative ones (typed errors, nothing left behind). Drawings are closed before the
/// parts they show.
/// </summary>
public class DrawingLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double L = 1e-3; // mm: sheet positions and model lengths read back
    private readonly string _dir = Path.Combine(Path.GetTempPath(), $"swmcp_drawing_{Guid.NewGuid():N}");
    private readonly List<string> _drawings = [];

    private DrawingService Drw => new(S);
    private DocumentService Docs => new(S);
    private SketchService Sk => new(S);
    private SketchEditService Ed => new(S);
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
            // Drawings first: a part a drawing still shows stays loaded behind it.
            foreach (var h in _drawings)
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

    /// <summary>The oracle block (see the class summary), saved as &lt;name&gt;.sldprt in the test folder: (handle, file).</summary>
    private async Task<(string Doc, string Path)> BlockAsync(string name, bool hole = false, bool dimensions = true)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var add = await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        if (dimensions)
        {
            var sides = add.Entities[0].Sides!;
            await Ed.DimensionAddAsync(doc, [new EntityRef { Name = sides["bottom"] }], "linear", valueMm: 100);
            await Ed.DimensionAddAsync(doc, [new EntityRef { Name = sides["left"] }], "vertical", valueMm: 60);
        }
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(120000, r.Verified.VolumeDeltaMm3, 1e-3);
        if (hole)
        {
            await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
            await Sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 20 }]);
            var cut = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
            Assert.Equal(-Math.PI * 100 * 20, cut.Verified.VolumeDeltaMm3, 2e-2);
        }
        var saved = await Docs.SaveAsync(doc, "as", Path.Combine(_dir, name + ".sldprt"), false);
        Assert.True(File.Exists(saved.SavedTo), $"{saved.SavedTo} was not written");
        return (doc, saved.SavedTo!);
    }

    /// <summary>A new owned drawing (closed with discard after the test, before the parts).</summary>
    private async Task<string> DrawingAsync(string name)
    {
        var r = await Docs.NewAsync("drawing", "mmgs", null, $"{name}_{Guid.NewGuid().ToString("N")[..6]}");
        _drawings.Add(r.Document.Handle);
        Assert.Equal("drawing", r.Document.Type);
        // A default template of the user's own keeps its sheet (S108): the tests' oracle is the ISO A3 sheet, set here.
        if (r.Message!.Contains("not one SOLIDWORKS ships", StringComparison.Ordinal))
            await Drw.SheetSetupAsync(new DrwSheetRequest
            {
                Doc = r.Document.Handle, Size = "a3", Orientation = "landscape", Format = "iso", Scale = "1:1", Projection = "first_angle",
            });
        return r.Document.Handle;
    }

    /// <summary>A drawing of the block with the given standard views (default scale).</summary>
    private async Task<(string Drawing, DrwViewsResult Views)> ViewsAsync(string name, string[] views, bool hole = false, bool dimensions = true)
    {
        var (_, path) = await BlockAsync(name, hole, dimensions);
        string drw = await DrawingAsync(name);
        var r = await Drw.ViewsStandardAsync(path, views, null, drw);
        Assert.Equal(views.Length, r.Views.Count);
        return (drw, r);
    }

    private static double ScaleOf(string scale)
    {
        var p = scale.Split(':');
        return double.Parse(p[0], CultureInfo.InvariantCulture) / double.Parse(p[1], CultureInfo.InvariantCulture);
    }

    /// <summary>The model box of a view on the sheet is exactly the block's projection at the view scale.</summary>
    private static void AssertBoxSize(DrwView v, double w, double h)
    {
        double s = ScaleOf(v.Scale);
        var b = v.ModelBoxMm!;
        Assert.Equal(w * s, b[2] - b[0], L);
        Assert.Equal(h * s, b[3] - b[1], L);
    }

    private static bool Overlap(double[] a, double[] b) => a[0] < b[2] && b[0] < a[2] && a[1] < b[3] && b[1] < a[3];

    private async Task<int> ViewCountAsync(string drw) => (await Drw.InfoAsync(drw)).ViewCount;

    private static async Task<SwException> Fails(string code, Func<Task> call)
    {
        var ex = await Assert.ThrowsAsync<SwException>(call);
        Assert.True(ex.Code == code, $"expected {code}, got {ex.ToAgentText()}");
        return ex;
    }

    // ------------------------------------------------------------------ doc_new type=drawing, drw_sheet_setup

    /// <summary>A file SOLIDWORKS installs under ProgramData (e.g. templates\Drawing.DRWDOT), the newest version first; null if none.</summary>
    private static string? ShippedFile(string relative) =>
        (Directory.Exists(@"C:\ProgramData\SOLIDWORKS") ? Directory.GetDirectories(@"C:\ProgramData\SOLIDWORKS", "SOLIDWORKS 20*") : [])
            .OrderDescending().Select(d => Path.Combine(d, relative)).FirstOrDefault(File.Exists);

    /// <summary>
    /// Runs <paramref name="body"/> with SOLIDWORKS' default drawing template set to <paramref name="template"/>, and puts
    /// the user's own default back afterwards, also when the body fails (read back: it must equal what it was).
    /// </summary>
    private async Task WithDefaultDrawingTemplate(string template, Func<Task> body)
    {
        string before = await TestHooks.DefaultDrawingTemplateAsync(S);
        try
        {
            Assert.Equal(template, await TestHooks.DefaultDrawingTemplateAsync(S, template), ignoreCase: true);
            await body();
        }
        finally
        {
            string after = await TestHooks.DefaultDrawingTemplateAsync(S, before);
            Assert.Equal(before, after);
        }
    }

    [Fact]
    public async Task New_drawing_is_A3_landscape_iso_first_angle_in_mm()
    {
        // With SOLIDWORKS' own default template: the sheet is set up as ISO A3 (a custom default keeps its sheet, below).
        string? shipped = ShippedFile(@"templates\Drawing.DRWDOT");
        Assert.SkipWhen(shipped is null, "SOLIDWORKS' installed drawing template is not there.");
        await WithDefaultDrawingTemplate(shipped!, NewIsoDrawingAsync);
    }

    [Fact]
    public async Task A_custom_default_drawing_template_keeps_its_sheet_format_and_units()
    {
        // S108: a default drawing template SOLIDWORKS does not ship is kept as it is: its sheet format and its units.
        string? shipped = ShippedFile(@"templates\Drawing.DRWDOT");
        string? iso = ShippedFile(@"lang\english\sheetformat\a3 - iso.slddrt");
        Assert.SkipWhen(shipped is null || iso is null, "SOLIDWORKS' installed drawing template or A3 ISO format is not there.");
        // The custom template: a drawing from the shipped one, in IPS, on a copied format of its own name, saved as .drwdot.
        string format = Path.Combine(_dir, "custom a3.slddrt");
        File.Copy(iso!, format);
        var made = await Docs.NewAsync("drawing", "ips", shipped, $"drw_tpl_{Guid.NewGuid().ToString("N")[..6]}");
        _drawings.Add(made.Document.Handle);
        await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = made.Document.Handle, Size = "a3", Orientation = "landscape", Format = format });
        string custom = Path.Combine(_dir, "custom.drwdot");
        await TestHooks.SaveCopyRawAsync(S, made.Document.Handle, custom);
        await Docs.CloseAsync(made.Document.Handle, save: false, discard: true);

        await WithDefaultDrawingTemplate(custom, async () =>
        {
            var r = await Docs.NewAsync("drawing", null, null, $"drw_custom_{Guid.NewGuid().ToString("N")[..6]}");
            _drawings.Add(r.Document.Handle);
            Assert.Equal("IPS", r.Document.Units);
            Assert.Contains("custom.drwdot", r.Message);
            Assert.Contains("not one SOLIDWORKS ships", r.Message);
            var s = Assert.Single((await Drw.InfoAsync(r.Document.Handle)).Sheets);
            Assert.Equal("custom a3.slddrt", s.Format, ignoreCase: true);
            // Units the caller names still win; the sheet stays the template's.
            var mm = await Docs.NewAsync("drawing", "mmgs", null, $"drw_custom_mm_{Guid.NewGuid().ToString("N")[..6]}");
            _drawings.Add(mm.Document.Handle);
            Assert.Equal("MMGS", mm.Document.Units);
            Assert.Equal("custom a3.slddrt", Assert.Single((await Drw.InfoAsync(mm.Document.Handle)).Sheets).Format, ignoreCase: true);
        });
    }

    private async Task NewIsoDrawingAsync()
    {
        var r = await Docs.NewAsync("drawing", "mmgs", null, $"drw_new_{Guid.NewGuid().ToString("N")[..6]}");
        _drawings.Add(r.Document.Handle);
        Assert.Equal("drawing", r.Document.Type);
        Assert.Equal("MMGS", r.Document.Units);
        Assert.Contains("A3", r.Message);
        var info = await Drw.InfoAsync(r.Document.Handle);
        var s = Assert.Single(info.Sheets);
        Assert.Equal("a3", s.Size);
        Assert.Equal(420, s.WidthMm, 0.5);
        Assert.Equal(297, s.HeightMm, 0.5);
        Assert.Equal("landscape", s.Orientation);
        Assert.Equal("first_angle", s.Projection);
        Assert.Equal("1:1", s.Scale);
        Assert.Equal("a3 - iso.slddrt", s.Format, ignoreCase: true);
        Assert.Empty(s.Views!);
    }

    [Fact]
    public async Task Closing_a_drawing_names_what_solidworks_closed_with_it()
    {
        // A drawing opened from its file loads the part it shows behind it; closing the drawing may close that too.
        var (drw, _) = await ViewsAsync("drw_close", ["front"]);
        string drwFile = (await Docs.SaveAsync(drw, "as", Path.Combine(_dir, "drw_close.slddrw"), false)).SavedTo!;
        await Docs.CloseAsync(drw, save: false, discard: false);
        string partFile = Path.Combine(_dir, "drw_close.sldprt"), other = Path.Combine(_dir, "other.sldprt");
        await TestHooks.SaveCopyRawAsync(S, partFile, other);
        await Docs.CloseAsync(partFile, save: false, discard: true);
        var own = await new OpenService(S).OpenAsync(drwFile, false, null);
        _drawings.Add(own.Document.Handle);
        Assert.Equal("owned", (await OpenAtAsync(partFile))!.Access);
        await Docs.CloseAsync(own.Document.Handle, save: false, discard: true);
        Assert.Null(await OpenAtAsync(partFile));
        File.Copy(other, partFile, overwrite: true);
        var opened = await new OpenService(S).OpenAsync(drwFile, false, null);
        _drawings.Add(opened.Document.Handle);
        // S27: the part it loaded showed as a foreign document of its own; it now names the drawing that loaded it. Someone else's
        // file, put over the one the server wrote: the server's own would be owned (S313).
        var part = Assert.Single((await Docs.ListAsync()).Documents, x => x.Type == "part" && x.Title.StartsWith("drw_close", StringComparison.OrdinalIgnoreCase));
        Assert.Equal("foreign", part.Access);
        Assert.Equal(opened.Document.Handle, part.LoadedBy);
        Assert.Null(opened.Document.LoadedBy);
        // S282: sw_status counts that part among the documents it does not list, and does not call it the user's.
        var status = await new SessionService(S).StatusAsync();
        Assert.Contains("loaded by this server", status.Note ?? "");
        var closed = await Docs.CloseAsync(opened.Document.Handle, save: false, discard: true);
        var empty = await Docs.CloseAsync((await Docs.NewAsync("drawing", "mmgs", null, $"drw_close_new_{Guid.NewGuid().ToString("N")[..6]}")).Document.Handle,
            save: false, discard: true);
        foreach (var w in (closed.Warnings ?? []).Concat(empty.Warnings ?? []).Where(w => w.StartsWith("SOLIDWORKS also closed", StringComparison.Ordinal)))
        {
            var names = w["SOLIDWORKS also closed: ".Length..].TrimEnd('.').Split(", ");
            Assert.All(names, n => Assert.False(string.IsNullOrWhiteSpace(n), $"a blank name in \"{w}\""));
        }
    }

    // ------------------------------------------------------------------ whose a model is that a view loaded (S313)

    /// <summary>
    /// A saved and closed part: the block, or with <paramref name="kind"/> flat_pattern an 80 x 40 x 2 sheet with one bend.
    /// With <paramref name="users"/> its file is a copy the server has no record of.
    /// </summary>
    private async Task<string> ClosedPartAsync(string name, string kind = "views", bool users = false)
    {
        string doc, path;
        if (kind == "flat_pattern")
        {
            doc = await NewPartAsync(name);
            await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 80, HeightMm = 40 }]);
            await Sk.FinishAsync(doc);
            var sm = new SheetMetalService(S);
            await sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = doc, ThicknessMm = 2, BendRadiusMm = 2 });
            await sm.BendAsync(new SketchedBendRequest { Doc = doc, FromMm = [20, 0, -20], ToMm = [20, 0, 20] });
            path = (await Docs.SaveAsync(doc, "as", Path.Combine(_dir, name + ".sldprt"), false)).SavedTo!;
        }
        else (doc, path) = await BlockAsync(name);
        if (users)
        {
            path = Path.Combine(_dir, name + "_users.sldprt");
            await TestHooks.SaveCopyRawAsync(S, doc, path);
        }
        await Docs.CloseAsync(doc, save: false, discard: true);
        Assert.Null(await OpenAtAsync(path));
        return path;
    }

    private async Task<DocInfo?> OpenAtAsync(string path) =>
        (await Docs.ListAsync()).Documents.SingleOrDefault(d => string.Equals(d.Path, path, StringComparison.OrdinalIgnoreCase));

    /// <summary>A front view of the file, which loads it when it is not open.</summary>
    private Task FrontOfAsync(string drw, string path) => Drw.ViewsStandardAsync(path, ["front"], null, drw);

    private Task FlatOfAsync(string drw, string path) =>
        Drw.ViewAddAsync(new DrwViewAddRequest { Doc = drw, Kind = "flat_pattern", Model = path, Scale = "1:1" });

    /// <summary>Closes the drawing, then the files still open (through the raw API: whoever's they are).</summary>
    private async Task CloseWithModelsAsync(string drw, params string[] files)
    {
        try { await Docs.CloseAsync(drw, save: false, discard: true); }
        catch (SwException) { /* closed by the test */ }
        foreach (string f in files)
            if (await OpenAtAsync(f) is { } d) await TestHooks.CloseRawAsync(S, d.Title);
    }

    [Fact]
    public async Task A_part_the_server_saved_is_the_server_s_when_a_drawing_s_view_loads_it()
    {
        // S313: doc_open of it said "already open in SOLIDWORKS (the user's document)", foreign, and doc_close was NOT_OWNED, so
        // S137's refusal that names the drawing was not reached.
        string file = await ClosedPartAsync("drw_s313o");
        string drw = await DrawingAsync("drw_s313o");
        try
        {
            await FrontOfAsync(drw, file);
            var part = await new OpenService(S).OpenAsync(file, false, null);
            Assert.True(part.Document.Access == "owned", $"{part.Document.Access}: {part.Message}");
            var held = await Fails(ErrorCodes.InvalidArgument, () => Docs.CloseAsync(part.Document.Handle, save: false, discard: true));
            Assert.Contains("the drawing '", held.Message);
            Assert.Contains($"({drw}) uses it", held.Message);
            await Docs.CloseAsync(drw, save: false, discard: true);
            await Docs.CloseAsync(part.Document.Handle, save: false, discard: true);
            Assert.Null(await OpenAtAsync(file));
        }
        finally { await CloseWithModelsAsync(drw, file); }
    }

    [Theory]
    [InlineData("views")]
    [InlineData("flat_pattern")]
    [InlineData("replaced")]
    public async Task A_user_s_part_a_drawing_s_view_loads_stays_the_user_s_and_is_the_server_s_to_close(string how)
    {
        // S313, the other side: never owned; named as loaded by the drawing, closed by S230's rule.
        string kind = how == "flat_pattern" ? how : "views";
        string file = await ClosedPartAsync("drw_s313u", kind, users: true);
        if (how == "replaced") // the user's file put over one the server wrote
        {
            string own = await ClosedPartAsync("drw_s313r");
            File.Copy(file, own, overwrite: true);
            file = own;
        }
        var was = (new FileInfo(file).Length, File.GetLastWriteTimeUtc(file));
        string drw = await DrawingAsync("drw_s313u");
        try
        {
            await FrontOfAsync(drw, file);
            var loaded = (await OpenAtAsync(file))!;
            Assert.Equal(("foreign", drw), (loaded.Access, loaded.LoadedBy));
            var part = (await new OpenService(S).OpenAsync(file, false, null)).Document;
            Assert.Equal("foreign", part.Access);
            await Fails(ErrorCodes.NotOwned, () => Docs.SaveAsync(part.Handle, "inPlace", null, false));
            var held = await Fails(ErrorCodes.InvalidArgument, () => Docs.CloseAsync(part.Handle, save: false, discard: true));
            Assert.Contains($"({drw}) uses it", held.Message);
            // Later calls of the server's on the drawing: what they leave in the part is the server's.
            if (how == "flat_pattern") await FlatOfAsync(drw, file);
            else await Drw.DimensionsAutoAsync(null, drw);
            Assert.Equal(how == "flat_pattern", (await OpenAtAsync(file))!.Dirty); // a flat-pattern view marks its part changed
            var closed = await Docs.CloseAsync(drw, save: false, discard: true);
            Assert.Contains(closed.Warnings ?? [], w => w.Contains($"({part.Handle})") && w.Contains("still open"));
            var dropped = await Docs.CloseAsync(part.Handle, save: false, discard: true);
            Assert.Equal(how == "flat_pattern", dropped.BackupPath is not null);
            Assert.Null(await OpenAtAsync(file));
            Assert.Equal(was, (new FileInfo(file).Length, File.GetLastWriteTimeUtc(file)));
        }
        finally { await CloseWithModelsAsync(drw, file); }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_part_the_user_had_open_is_the_user_s_after_a_drawing_s_view_shows_it(bool servers)
    {
        // The server's own file or not: opened by the user, it is in front of them.
        string file = await ClosedPartAsync("drw_s313w", users: !servers);
        string drw = await DrawingAsync("drw_s313w");
        try
        {
            await TestHooks.OpenRawAsync(S, file);
            await FrontOfAsync(drw, file);
            var part = (await OpenAtAsync(file))!;
            Assert.Equal(("foreign", (string?)null), (part.Access, part.LoadedBy));
            await Docs.CloseAsync(drw, save: false, discard: true);
            await Fails(ErrorCodes.NotOwned, () => Docs.CloseAsync(part.Handle, save: false, discard: true));
            Assert.NotNull(await OpenAtAsync(file));
        }
        finally { await CloseWithModelsAsync(drw, file); }
    }

    [Fact]
    public async Task An_assembly_a_drawing_s_view_loads_brings_in_each_part_as_its_file_says()
    {
        string own = await ClosedPartAsync("drw_s313a"), users = await ClosedPartAsync("drw_s313b", users: true);
        string asm = (await Docs.NewAsync("assembly", "mmgs", null, $"drw_s313_{Guid.NewGuid().ToString("N")[..6]}")).Document.Handle;
        Track(asm);
        var asms = new AssemblyService(S);
        await asms.InsertAsync(new AsmInsertRequest { Doc = asm, Path = own, OriginMm = [0, 0, 0] });
        await asms.InsertAsync(new AsmInsertRequest { Doc = asm, Path = users, OriginMm = [0, 0, 60] });
        string file = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, "drw_s313.sldasm"), false)).SavedTo!;
        await Docs.CloseAsync(asm, save: false, discard: true);
        foreach (string f in new[] { own, users, file }) Assert.Null(await OpenAtAsync(f));
        string drw = await DrawingAsync("drw_s313a");
        try
        {
            await FrontOfAsync(drw, file);
            string access = $"{(await OpenAtAsync(file))!.Access} {(await OpenAtAsync(own))!.Access}";
            Assert.Equal("owned owned", access);
            var theirs = (await OpenAtAsync(users))!;
            Assert.Equal(("foreign", drw), (theirs.Access, theirs.LoadedBy));
            await Docs.CloseAsync(drw, save: false, discard: true);
            foreach (string f in new[] { own, users, file }) Assert.Null(await OpenAtAsync(f));
        }
        finally { await CloseWithModelsAsync(drw, file, own, users); }
    }

    [Fact]
    public async Task A_part_of_an_assembly_the_user_has_open_is_the_user_s_though_a_drawing_shows_the_assembly()
    {
        // The part's file is the server's, but the user's opening loaded it, not the drawing.
        string own = await ClosedPartAsync("drw_s313v");
        string asm = (await Docs.NewAsync("assembly", "mmgs", null, $"drw_s313v_{Guid.NewGuid().ToString("N")[..6]}")).Document.Handle;
        Track(asm);
        await new AssemblyService(S).InsertAsync(new AsmInsertRequest { Doc = asm, Path = own, OriginMm = [0, 0, 0] });
        string file = (await Docs.SaveAsync(asm, "as", Path.Combine(_dir, "drw_s313v_asm.sldasm"), false)).SavedTo!;
        await Docs.CloseAsync(asm, save: false, discard: true);
        string drw = await DrawingAsync("drw_s313v");
        try
        {
            await TestHooks.OpenRawAsync(S, file);
            await FrontOfAsync(drw, file);
            foreach (string f in new[] { file, own })
            {
                var d = (await OpenAtAsync(f))!;
                Assert.Equal(("foreign", (string?)null), (d.Access, d.LoadedBy));
            }
        }
        finally { await CloseWithModelsAsync(drw, file, own); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task What_a_failed_view_loaded_is_as_its_file_says(bool users)
    {
        // A part with no body: the first view loads it, then the call fails on its box and deletes the view.
        string doc = await NewPartAsync("drw_s313f");
        string file = (await Docs.SaveAsync(doc, "as", Path.Combine(_dir, "drw_s313f.sldprt"), false)).SavedTo!;
        if (users) await TestHooks.SaveCopyRawAsync(S, doc, file = Path.Combine(_dir, "drw_s313f_users.sldprt"));
        await Docs.CloseAsync(doc, save: false, discard: true);
        string drw = await DrawingAsync("drw_s313f");
        try
        {
            await Fails(ErrorCodes.VerifyFailed, () => FrontOfAsync(drw, file));
            var left = await OpenAtAsync(file);
            if (left is not null)
            {
                Assert.Equal(users ? ("foreign", drw) : ("owned", null), (left.Access, left.LoadedBy));
                await Docs.CloseAsync(drw, save: false, discard: true); // it holds the part though the view is deleted
                Assert.Null(await OpenAtAsync(file));
            }
        }
        finally { await CloseWithModelsAsync(drw, file); }
    }

    [Fact]
    public async Task Sheet_setup_changes_what_is_given_and_keeps_the_rest()
    {
        string drw = await DrawingAsync("drw_sheet");
        var a4 = await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Size = "a4", Orientation = "portrait", Scale = "1:2" });
        Assert.Equal("a4", a4.Sheet.Size);
        Assert.Equal(210, a4.Sheet.WidthMm, 0.5);
        Assert.Equal(297, a4.Sheet.HeightMm, 0.5);
        Assert.Equal("portrait", a4.Sheet.Orientation);
        Assert.Equal("1:2", a4.Sheet.Scale);
        Assert.Equal("first_angle", a4.Sheet.Projection);               // kept
        Assert.Equal("a4 - iso.slddrt", a4.Sheet.Format, ignoreCase: true); // the ISO family, now for A4

        var ansi = await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Format = "ansi" });
        Assert.Equal("third_angle", ansi.Sheet.Projection);             // the ANSI family's projection
        Assert.Equal("a4 - portrait.slddrt", ansi.Sheet.Format, ignoreCase: true);
        Assert.Equal("1:2", ansi.Sheet.Scale);                          // kept

        var user = await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Size = "user", WidthMm = 500, HeightMm = 300, Format = "none" });
        Assert.Equal("user", user.Sheet.Size);
        Assert.Equal(500, user.Sheet.WidthMm, 0.5);
        Assert.Equal(300, user.Sheet.HeightMm, 0.5);
        Assert.Null(user.Sheet.Format);
        var info = await Drw.InfoAsync(drw);
        Assert.Equal(500, info.Sheets[0].WidthMm, 0.5);
        Assert.Equal("third_angle", info.Sheets[0].Projection);
    }

    [Fact]
    public async Task Sheet_setup_rejects_bad_settings_and_parts()
    {
        string drw = await DrawingAsync("drw_sheet_bad");
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Size = "a3", Orientation = "portrait" }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Size = "a7" }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Scale = "big" }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Format = "din" }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Projection = "second_angle" }));
        await Fails(ErrorCodes.IoError, () => Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Format = Path.Combine(_dir, "missing.slddrt") }));
        var s = (await Drw.InfoAsync(drw)).Sheets[0]; // untouched
        Assert.Equal("a3", s.Size);
        Assert.Equal("1:1", s.Scale);

        string part = await NewPartAsync("drw_sheet_part");
        await Fails(ErrorCodes.WrongDocType, () => Drw.SheetSetupAsync(new DrwSheetRequest { Doc = part, Size = "a4" }));
        await Fails(ErrorCodes.WrongDocType, () => Drw.InfoAsync(part));
        await Fails(ErrorCodes.WrongDocType, () => Drw.NoteAddAsync("x", [10, 10], null, null, part));
    }

    // ------------------------------------------------------------------ drw_views_standard (+ PDF export)

    [Fact]
    public async Task Standard_views_have_the_block_proportions_without_overlaps_and_export_to_pdf()
    {
        var (_, path) = await BlockAsync("drw_views");
        string drw = await DrawingAsync("drw_views");
        var r = await Drw.ViewsStandardAsync(path, null, null, drw); // front, top, right, iso
        Assert.Equal(4, r.Views.Count);
        Assert.Equal(path, r.Model, ignoreCase: true);
        var front = Assert.Single(r.Views, v => v.Orientation == "front");
        var top = Assert.Single(r.Views, v => v.Orientation == "top");
        var right = Assert.Single(r.Views, v => v.Orientation == "right");
        Assert.Single(r.Views, v => v.Orientation == "iso");
        AssertBoxSize(front, 100, 60);
        AssertBoxSize(top, 100, 20);
        AssertBoxSize(right, 20, 60);

        // The front view's outline holds its model box; SOLIDWORKS may add a margin, so its proportions are 100:60 up to that.
        var fb = front.BoundsMm!;
        var mb = front.ModelBoxMm!;
        Assert.True(fb[0] <= mb[0] + L && fb[1] <= mb[1] + L && fb[2] >= mb[2] - L && fb[3] >= mb[3] - L,
            $"outline [{string.Join(", ", fb)}] does not hold the model box [{string.Join(", ", mb)}]");
        double ratio = (fb[2] - fb[0]) / (fb[3] - fb[1]);
        Assert.InRange(ratio, 100.0 / 60 * 0.9, 100.0 / 60 * 1.1);

        // First angle (the new sheet's projection): the top view below the front view, the right view on its left.
        Assert.True(top.CenterMm![1] < front.CenterMm![1], "the top view is not below the front view");
        Assert.True(right.CenterMm![0] < front.CenterMm![0], "the right view is not left of the front view");
        Assert.Equal(front.CenterMm[0], top.CenterMm[0], 0.5);
        Assert.Equal(front.CenterMm[1], right.CenterMm[1], 0.5);

        // No two views overlap, and all are on the sheet.
        for (int i = 0; i < r.Views.Count; i++)
        {
            var b = r.Views[i].BoundsMm!;
            Assert.True(b[0] >= 0 && b[1] >= 0 && b[2] <= 420 && b[3] <= 297, $"{r.Views[i].Name} leaves the sheet");
            for (int j = i + 1; j < r.Views.Count; j++)
                Assert.False(Overlap(b, r.Views[j].BoundsMm!), $"{r.Views[i].Name} overlaps {r.Views[j].Name}");
        }

        // drw_info lists every view created, with its model.
        var info = await Drw.InfoAsync(drw);
        Assert.Equal(r.Views.Select(v => v.Name).OrderBy(n => n), info.Sheets[0].Views!.Select(v => v.Name).OrderBy(n => n));
        // The file's full path in the first view, its file name in the others (S22).
        Assert.Equal(path, info.Sheets[0].Views![0].Model, ignoreCase: true);
        Assert.All(info.Sheets[0].Views!.Skip(1), v => Assert.Equal(Path.GetFileName(path), v.Model, ignoreCase: true));

        // The drawing exports to PDF through model_export.
        var pdf = await new ExportService(S).ExportAsync(new ExportRequest { Doc = drw, Path = Path.Combine(_dir, "views.pdf") });
        Assert.Equal("pdf", pdf.Format);
        Assert.Equal("PDF", pdf.Details.Header);
        Assert.True(new FileInfo(pdf.Path).Length > 1000);
    }

    [Fact]
    public async Task Standard_views_at_a_given_scale_set_the_empty_sheets_scale()
    {
        var (_, path) = await BlockAsync("drw_scale");
        string drw = await DrawingAsync("drw_scale");
        var r = await Drw.ViewsStandardAsync(path, ["front", "top", "right"], "1:2", drw);
        Assert.Equal("1:2", r.Scale);
        Assert.All(r.Views, v => Assert.Equal("1:2", v.Scale));
        AssertBoxSize(r.Views.Single(v => v.Orientation == "front"), 100, 60);
        Assert.Equal("1:2", (await Drw.InfoAsync(drw)).Sheets[0].Scale);
    }

    /// <summary>A saved block of the given size, drawn on the front plane: its file.</summary>
    private async Task<string> SizedBlockAsync(string name, double x, double y, double z)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = x, HeightMm = y }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = z });
        return (await Docs.SaveAsync(doc, "as", Path.Combine(_dir, name + ".sldprt"), false)).SavedTo!;
    }

    /// <summary>S221: the views lie inside the ISO A3 format's border, off its title block and clear of each other, the first-angle L aligned.</summary>
    private static void AssertLaidOut(DrwViewsResult r, IReadOnlyList<DrwView> views)
    {
        string seen = string.Join("; ", r.Views.Select(v => $"{v.Orientation} [{string.Join(", ", v.BoundsMm!)}]")) + "; warnings: " + string.Join(" | ", r.Warnings ?? []);
        double[] title = [230, 10, 410, 65.25];
        for (int i = 0; i < views.Count; i++)
        {
            var b = views[i].BoundsMm!;
            Assert.True(b[0] >= 20 - L && b[1] >= 10 - L && b[2] <= 410 + L && b[3] <= 287 + L, $"the {views[i].Orientation} view leaves the drawable area: {seen}");
            Assert.False(Overlap(b, title), $"the {views[i].Orientation} view lies on the title block: {seen}");
            for (int j = i + 1; j < views.Count; j++)
                Assert.False(Overlap(b, views[j].BoundsMm!), $"the {views[i].Orientation} view overlaps the {views[j].Orientation} view: {seen}");
        }
        var (front, top, right) = (views.Single(v => v.Orientation == "front"), views.Single(v => v.Orientation == "top"), views.Single(v => v.Orientation == "right"));
        Assert.Equal(front.CenterMm![0], top.CenterMm![0], 0.5);
        Assert.Equal(front.CenterMm[1], right.CenterMm![1], 0.5);
        Assert.True(top.CenterMm[1] < front.CenterMm[1] && right.CenterMm[0] < front.CenterMm[0], $"not first angle: {seen}");
    }

    [Fact]
    public async Task Standard_views_at_a_given_scale_are_laid_in_the_sheets_free_area()
    {
        // S221: 1:1 on A3, in a grid with the iso view under the front they need 1:1.169642; with the iso beside them they fit.
        // The same at 1:2 of twice the size, where the sheet's scale changes once the views are there.
        foreach (var (k, scale) in new[] { (1, "1:1"), (2, "1:2") })
        {
            string path = await SizedBlockAsync($"drw_free_area{k}", 120 * k, 90 * k, 60 * k);
            string drw = await DrawingAsync($"drw_free_area{k}");
            var r = await Drw.ViewsStandardAsync(path, null, scale, drw);
            Assert.All(r.Views, v => Assert.Equal(scale, v.Scale));
            AssertLaidOut(r, r.Views);
            Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("overlap", StringComparison.Ordinal) || w.Contains("runs off", StringComparison.Ordinal)
                                                         || w.Contains("border", StringComparison.Ordinal));
            Assert.Contains(r.Checks!, c => c.Contains("no overlaps", StringComparison.Ordinal));
        }
    }

    [Fact]
    public async Task Standard_views_with_no_place_at_the_given_scale_are_named_with_the_way_to_one()
    {
        // S221: at 1:1 the front, top and right views fit on the A3 sheet, the iso (177 x 176 mm) beside them does not.
        string path = await SizedBlockAsync("drw_no_place", 150, 90, 100);
        string drw = await DrawingAsync("drw_no_place");
        var r = await Drw.ViewsStandardAsync(path, null, "1:1", drw);
        var iso = r.Views.Single(v => v.Orientation == "iso");
        AssertLaidOut(r, r.Views.Where(v => v != iso).ToList());
        string said = string.Join(" | ", r.Warnings ?? []);
        Assert.True((r.Warnings ?? []).Any(w => w.Contains($"'{iso.Name}' (iso)", StringComparison.Ordinal) && w.Contains("drw_view_delete", StringComparison.Ordinal)
                                               && w.Contains("scale:'1:2'", StringComparison.Ordinal)), $"the way is not named: {said}");

        // The way it names.
        await Drw.ViewDeleteAsync(iso.Name, false, drw);
        var again = await Drw.ViewsStandardAsync(path, ["iso"], "1:2", drw);
        Assert.Equal("1:2", again.Views.Single().Scale);
        Assert.DoesNotContain(again.Warnings ?? [], w => w.Contains("overlap", StringComparison.Ordinal) || w.Contains("border", StringComparison.Ordinal));
        AssertLaidOut(again, [.. r.Views.Where(v => v != iso), again.Views.Single()]);
    }

    [Fact]
    public async Task Standard_views_too_large_for_the_sheet_are_told_the_scale_they_fit_at()
    {
        // S221: a 200 x 260 front view at 1:1 takes the A3 sheet's height, with no place for the top view under it.
        string path = await SizedBlockAsync("drw_too_large", 200, 260, 100);
        string drw = await DrawingAsync("drw_too_large");
        var r = await Drw.ViewsStandardAsync(path, ["front", "top"], "1:1", drw);
        string said = string.Join(" | ", r.Warnings ?? []);
        Assert.True((r.Warnings ?? []).Any(w => w.Contains("holds front, top", StringComparison.Ordinal) && w.Contains("fit at here is 1:2", StringComparison.Ordinal)),
            $"the scale is not named: {said}");
        foreach (var v in r.Views) await Drw.ViewDeleteAsync(v.Name, false, drw);
        var again = await Drw.ViewsStandardAsync(path, ["front", "top"], "1:2", drw);
        Assert.Contains(again.Checks!, c => c.Contains("no overlaps", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Standard_views_refuse_unsaved_models_bad_names_and_drawings()
    {
        string unsaved = await NewPartAsync("drw_unsaved");
        string drw = await DrawingAsync("drw_views_bad");
        var ex = await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewsStandardAsync(unsaved, null, null, drw));
        Assert.Contains("saved", ex.Message);
        await Fails(ErrorCodes.IoError, () => Drw.ViewsStandardAsync(Path.Combine(_dir, "missing.sldprt"), null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewsStandardAsync(Path.Combine(_dir, "x.sldprt"), ["front", "diagonal"], null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewsStandardAsync(Path.Combine(_dir, "x.sldprt"), null, "huge", drw));
        await Fails(ErrorCodes.WrongDocType, () => Drw.ViewsStandardAsync(drw, null, null, drw));
        Assert.Equal(0, await ViewCountAsync(drw));
    }

    // ------------------------------------------------------------------ drw_view_projected

    [Fact]
    public async Task Projected_views_follow_first_angle_projection()
    {
        var (drw, r) = await ViewsAsync("drw_proj", ["front"]);
        var front = r.Views[0];
        var left = await Drw.ProjectedAsync(front.Name, "left", drw);
        Assert.Equal("projected", left.View.Type);
        Assert.Equal(front.Name, left.View.Parent);
        Assert.Equal("right", left.View.Orientation); // first angle: the view on the left shows the right side
        Assert.True(left.View.CenterMm![0] < front.BoundsMm![0], "the projected view is not left of the front view");
        AssertBoxSize(left.View, 20, 60);
        var up = await Drw.ProjectedAsync(front.Name, "up", drw);
        Assert.Equal("bottom", up.View.Orientation);  // first angle: the view above shows the bottom
        Assert.True(up.View.CenterMm![1] > front.BoundsMm![3], "the projected view is not above the front view");
        AssertBoxSize(up.View, 100, 20);
        Assert.Equal(3, await ViewCountAsync(drw));
    }

    [Fact]
    public async Task Projected_view_rejects_bad_directions_and_parents()
    {
        var (drw, r) = await ViewsAsync("drw_proj_bad", ["front"]);
        await Fails(ErrorCodes.InvalidArgument, () => Drw.ProjectedAsync(r.Views[0].Name, "diagonal", drw));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.ProjectedAsync("No Such View", "left", drw));
        Assert.Equal(1, await ViewCountAsync(drw));
    }

    // ------------------------------------------------------------------ drw_view_section

    [Fact]
    public async Task Section_through_the_middle_is_a_hatched_section_view()
    {
        var (drw, r) = await ViewsAsync("drw_section", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        double cx = (b[0] + b[2]) / 2;
        var sec = await Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], null, null, drw);
        Assert.Equal("section", sec.View.Type);
        Assert.Equal("A", sec.Label);
        Assert.Contains("A", sec.View.Name);
        Assert.Equal(front.Name, sec.View.Parent);
        // A vertical cut in the front view lies in the model's YZ plane: the section looks along ±X and shows 20 (z) x 60 (y).
        Assert.True(sec.View.Orientation is "right" or "left", $"the section looks {sec.View.Orientation ?? "along another direction"}");
        AssertBoxSize(sec.View, 20, 60);
        // No hatch assertion: SOLIDWORKS' face/solid hatch counts read 0 for this hatched section (verified live).
        var info = await Drw.InfoAsync(drw);
        Assert.Contains(info.Sheets[0].Views!, v => v.Name == sec.View.Name && v.Type == "section");
    }

    /// <summary>
    /// S130: a section is aligned with its parent, so SOLIDWORKS puts it on the line square to the cut through the parent
    /// whatever atMm says; the result said nothing of it. Now a centre more than 1 mm from atMm is warned of, naming both
    /// points and the alignment; an atMm on the alignment gives no such word.
    /// </summary>
    [Fact]
    public async Task A_section_given_an_atMm_off_its_alignment_warns_of_where_it_went()
    {
        var (drw, r) = await ViewsAsync("drw_section_atmm", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        var fb = front.BoundsMm!;
        double cx = (b[0] + b[2]) / 2, fcx = (fb[0] + fb[2]) / 2, fcy = (fb[1] + fb[3]) / 2;
        // A vertical cut: the section lines up with the parent on its row (same y), so a y 40 mm off the row is not kept.
        double[] off = [fcx + 90, fcy + 40];
        var sec = await Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], null, off, drw);
        var c = sec.View.CenterMm!;
        string seen = $"atMm [{off[0]}, {off[1]}], centre [{c[0]}, {c[1]}]; warnings: {string.Join(" | ", sec.Warnings ?? [])}";
        Assert.True(Math.Abs(c[1] - off[1]) > 1, $"the section was not moved off atMm, so the test shows nothing: {seen}");
        Assert.True((sec.Warnings ?? []).Any(w => w.Contains("atMm", StringComparison.Ordinal) && w.Contains("alignment", StringComparison.Ordinal)
                                                  && w.Contains(Math.Round(c[1], 1).ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)
                                                  && w.Contains(Math.Round(off[1], 1).ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)),
            $"no warning that the section is not at atMm: {seen}");

        // On the alignment (the parent's row): no such warning.
        var (drw2, r2) = await ViewsAsync("drw_section_atmm_ok", ["front"]);
        var f2 = r2.Views[0];
        var b2 = f2.ModelBoxMm!;
        double cx2 = (b2[0] + b2[2]) / 2, fcy2 = (f2.BoundsMm![1] + f2.BoundsMm[3]) / 2, fcx2 = (f2.BoundsMm[0] + f2.BoundsMm[2]) / 2;
        var ok = await Drw.SectionAsync(f2.Name, [cx2, b2[1] - 10], [cx2, b2[3] + 10], null, [fcx2 + 90, fcy2], drw2);
        Assert.DoesNotContain(ok.Warnings ?? [], w => w.Contains("atMm", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_section_s_model_box_is_what_lies_behind_the_cut()
    {
        // The block with a taller end: 100 (y) from x = 30 to 50, 60 elsewhere. Cut at x = 0, the section draws one side
        // only: 60 high looking towards -x, 100 high towards +x. The whole model's box is 100 high either way.
        string doc = await NewPartAsync("drw_section_box");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [40, 0], WidthMm = 20, HeightMm = 100 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        string path = (await Docs.SaveAsync(doc, "as", Path.Combine(_dir, "drw_section_box.sldprt"), false)).SavedTo!;
        string drw = await DrawingAsync("drw_section_box");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views[0];
        var b = front.ModelBoxMm!;
        double s = ScaleOf(front.Scale);
        Assert.Equal(100 * s, b[3] - b[1], L);
        double cx = b[0] + 50 * s; // x = 0

        var one = (await Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], null, null, drw)).View;
        var other = (await Drw.SectionAsync(front.Name, [cx, b[3] + 10], [cx, b[1] - 10], null, null, drw)).View;
        Assert.NotEqual(one.Orientation, other.Orientation); // the line's direction turns the view around
        foreach (var v in new[] { one, other })
        {
            double high = v.Orientation == "right" ? 60 : 100; // "right" shows the right side: it looks towards -x
            Assert.True(v.Orientation is "right" or "left", $"the section looks {v.Orientation}");
            AssertBoxSize(v, 20, high);
            var box = v.ModelBoxMm!;
            Assert.True(box[0] >= v.BoundsMm![0] && box[2] <= v.BoundsMm[2] && box[1] >= v.BoundsMm[1] && box[3] <= v.BoundsMm[3], "inside the outline");
        }
        // drw_info gives the same boxes.
        var info = (await Drw.InfoAsync(drw)).Sheets[0].Views!;
        Assert.Equal(one.ModelBoxMm, info.Single(v => v.Name == one.Name).ModelBoxMm);
        Assert.Equal(other.ModelBoxMm, info.Single(v => v.Name == other.Name).ModelBoxMm);
    }

    [Fact]
    public async Task A_section_with_no_atMm_is_placed_so_its_own_label_clears_the_title_block()
    {
        // S90: the free-space search counted the view's box, not the label SOLIDWORKS draws under it, so a section "down"
        // from a view near the title block came to lie with its label across it (1:2 sheet, the sheet's scale).
        var (_, path) = await BlockAsync("drw_section_label");
        string drw = await DrawingAsync("drw_section_label");
        var sheet = (await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Scale = "1:2" })).Sheet;
        var title = sheet.TitleBlockMm!;
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views[0];
        // The front view (50 x 30 at 1:2) above the title block: the section under it (50 x 10) would end 1 mm over the block.
        double wantY0 = title[3] + 1 + 10 + 15; // the parent's bottom: section 10 high, 15 mm gap
        var at = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = front.Name, AtMm = [320, wantY0 + 15] });
        var bounds = at.View.BoundsMm!;
        var shift = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = front.Name,
            AtMm = [320, at.View.CenterMm![1] + (wantY0 - bounds[1])] });
        Assert.Equal(wantY0, shift.View.BoundsMm![1], 0.5);

        var b = shift.View.ModelBoxMm!;
        double cy = (b[1] + b[3]) / 2;
        var sec = await Drw.SectionAsync(front.Name, [b[0] - 10, cy], [b[2] + 10, cy], null, null, drw);
        string said = string.Join(" | ", sec.Warnings ?? []);
        // "Down" has no room for the section and its label; the section is above its parent, its label between them, clear.
        Assert.True(!(sec.Warnings ?? []).Any(w => w.Contains("overlaps")), $"warnings: {said}; section [{string.Join(", ", sec.View.BoundsMm!)}] parent [{string.Join(", ", shift.View.BoundsMm!)}]");
        Assert.Contains(sec.Checks!, c => c.Contains("clear of the title block"));
        Assert.True(sec.View.BoundsMm![1] >= shift.View.BoundsMm![3], $"the section {string.Join(", ", sec.View.BoundsMm)} is not above its parent {string.Join(", ", shift.View.BoundsMm)}");
        Assert.Equal(shift.View.CenterMm![0], sec.View.CenterMm![0], 0.5);
    }

    /// <summary>
    /// S136: a cut line's letters are drawn by SOLIDWORKS at its ends, in the parent view, and are not among its
    /// annotations, so the overlap check after a section left them out: a vertical cut whose lower letter fell on a hole
    /// table drawn before it read "no overlaps with other views or their annotations".
    /// </summary>
    [Fact]
    public async Task A_cut_line_s_letter_on_a_table_is_warned()
    {
        var (drw, r) = await ViewsAsync("drw_section_letter", ["front"], hole: true);
        var front = r.Views[0];
        var m = front.ModelBoxMm!;
        double cx = (m[0] + m[2]) / 2;
        // The table under the front view, across the cut's lower end, where its letter goes.
        var t = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole", View = front.Name, AtMm = [cx - 30, m[1] - 5] });
        var e = t.ExtentMm!;
        var sec = await Drw.SectionAsync(front.Name, [cx, m[1] - 10], [cx, m[3] + 10], null, null, drw);
        string seen = $"table [{string.Join(", ", e)}], front [{string.Join(", ", front.BoundsMm!)}]; checks: {string.Join(" | ", sec.Checks ?? [])}; " +
                      $"warnings: {string.Join(" | ", sec.Warnings ?? [])}";
        Assert.DoesNotContain(sec.Checks ?? [], c => c.StartsWith("no overlaps", StringComparison.Ordinal));
        Assert.True((sec.Warnings ?? []).Any(w => w.Contains($"cut line letter '{sec.Label}' of '{front.Name}'", StringComparison.Ordinal) && w.Contains("overlaps table '", StringComparison.Ordinal)),
            $"no warning of the cut line's letter on the table: {seen}");
    }

    [Fact]
    public async Task A_drawing_shows_no_open_sketch_before_or_after_a_section()
    {
        // In a drawing SketchManager.ActiveSketch always names the sheet's or the active view's own sketch, from the new
        // drawing on; read as a sketch in edit, it made sw_status show one open and doc_undo and doc_rebuild refuse it
        // (SKETCH_STATE).
        var (drw, r) = await ViewsAsync("drw_section_sketch", ["front"]);
        await AssertNoOpenSketchAsync(drw);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        double cx = (b[0] + b[2]) / 2;
        await Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], null, null, drw);
        await AssertNoOpenSketchAsync(drw); // the parent view's sketch, where the cut line went, is active now
    }

    /// <summary>sw_status and model_info show no open sketch, doc_rebuild runs, and doc_undo refuses for no sketch.</summary>
    private async Task AssertNoOpenSketchAsync(string drw)
    {
        Assert.Null((await new SessionService(S).StatusAsync()).OpenSketch);
        Assert.Null((await new InspectService(S).ModelInfoAsync(drw)).OpenSketch);
        var m = new FeatureManagementService(S);
        await m.RebuildAsync(drw);
        // doc_undo in a drawing has other limits (open_items.md); what matters here is that no sketch blocks it.
        try { await m.UndoAsync(drw, 1); }
        catch (SwException e) { Assert.NotEqual(ErrorCodes.SketchState, e.Code); }
    }

    [Fact]
    public async Task Section_lines_that_do_not_cross_the_part_are_refused()
    {
        var (drw, r) = await ViewsAsync("drw_section_bad", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        double cx = (b[0] + b[2]) / 2, cy = (b[1] + b[3]) / 2;
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, cy], null, null, drw)); // ends inside
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SectionAsync(front.Name, [b[2] + 5, b[1] - 10], [b[2] + 5, b[3] + 10], null, null, drw)); // misses
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SectionAsync(front.Name, [cx, cy], [cx, cy + 0.5], null, null, drw)); // too short
        await Fails(ErrorCodes.InvalidArgument, () => Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], "A1", null, drw)); // bad label
        Assert.Equal(1, await ViewCountAsync(drw));
    }

    // ------------------------------------------------------------------ drw_view_detail

    [Fact]
    public async Task Detail_of_a_corner_has_the_requested_scale()
    {
        var (drw, r) = await ViewsAsync("drw_detail", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        var det = await Drw.DetailAsync(front.Name, [b[2] - 5, b[3] - 5], 10, "2:1", null, null, drw);
        Assert.Equal("detail", det.View.Type);
        Assert.Equal("2:1", det.View.Scale);
        Assert.Equal("A", det.Label);
        Assert.Equal(front.Name, det.View.Parent);
        // Detail views looked empty in earlier testing: the result says whether SOLIDWORKS reports visible edges in it.
        Assert.True(det.Checks!.Any(c => c.Contains("visible edge")) || (det.Warnings ?? []).Any(w => w.Contains("no visible edges")),
            "the detail view result says nothing about its content");
        Assert.Contains((await Drw.InfoAsync(drw)).Sheets[0].Views!, v => v.Name == det.View.Name && v.Type == "detail");
    }

    /// <summary>
    /// S127: a 2:1 detail of a 1:2 view placed by default. Its centre is the centre of its outline, and drw_info reads
    /// the same centre and outline as drw_view_detail (IView.Position of a detail lay outside its own bounds, and moved).
    /// </summary>
    [Fact]
    public async Task Detail_center_is_the_center_of_its_bounds_in_both_reads()
    {
        var (_, path) = await BlockAsync("drw_detail_center");
        string drw = await DrawingAsync("drw_detail_center");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], "1:2", drw)).Views[0];
        var b = front.ModelBoxMm!;
        var det = (await Drw.DetailAsync(front.Name, [b[2] - 5, b[3] - 5], 8, "2:1", null, null, drw)).View;
        var info = (await Drw.InfoAsync(drw)).Sheets[0].Views!.Single(v => v.Name == det.Name);
        string seen = $" (drw_view_detail centerMm [{string.Join(", ", det.CenterMm!)}], boundsMm [{string.Join(", ", det.BoundsMm!)}]; " +
                      $"drw_info centerMm [{string.Join(", ", info.CenterMm!)}], boundsMm [{string.Join(", ", info.BoundsMm!)}])";
        foreach (var (v, what) in new[] { (det, "drw_view_detail"), (info, "drw_info") })
        {
            var c = v.CenterMm!;
            var o = v.BoundsMm!;
            Assert.True(c[0] >= o[0] && c[0] <= o[2] && c[1] >= o[1] && c[1] <= o[3],
                $"{what}: centerMm [{c[0]}, {c[1]}] lies outside boundsMm [{string.Join(", ", o)}]" + seen);
            Assert.True(Math.Abs(c[0] - (o[0] + o[2]) / 2) <= 0.5 && Math.Abs(c[1] - (o[1] + o[3]) / 2) <= 0.5,
                $"{what}: centerMm [{c[0]}, {c[1]}] is not the centre of boundsMm [{string.Join(", ", o)}]" + seen);
            // The detail circle, 8 mm on the 1:2 view, is 64 mm across at 2:1: the outline holds it (a stale read was 43 mm).
            Assert.True(o[2] - o[0] >= 63.5 && o[3] - o[1] >= 63.5, $"{what}: boundsMm [{string.Join(", ", o)}] do not hold the 64 mm detail circle" + seen);
        }
        Assert.True(Math.Abs(det.CenterMm![0] - info.CenterMm![0]) <= 0.01 && Math.Abs(det.CenterMm[1] - info.CenterMm[1]) <= 0.01,
            $"centerMm [{string.Join(", ", det.CenterMm)}] in drw_view_detail, [{string.Join(", ", info.CenterMm!)}] in drw_info");
        for (int i = 0; i < 4; i++)
            Assert.True(Math.Abs(det.BoundsMm![i] - info.BoundsMm![i]) <= 0.5,
                $"boundsMm [{string.Join(", ", det.BoundsMm)}] in drw_view_detail, [{string.Join(", ", info.BoundsMm!)}] in drw_info");
        // drw_view_edit move takes the same centre: the detail's outline lands centred on atMm, not its model origin.
        double[] to = [info.CenterMm[0] + 20, info.CenterMm[1] - 10];
        var moved = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = det.Name, AtMm = to });
        var again = (await Drw.InfoAsync(drw)).Sheets[0].Views!.Single(v => v.Name == det.Name);
        foreach (var (v, what) in new[] { (moved.View, "drw_view_edit"), (again, "drw_info after the move") })
        {
            var o = v.BoundsMm!;
            Assert.True(Math.Abs((o[0] + o[2]) / 2 - to[0]) <= 0.1 && Math.Abs((o[1] + o[3]) / 2 - to[1]) <= 0.1,
                $"{what}: boundsMm [{string.Join(", ", o)}] are not centred on atMm [{string.Join(", ", to)}]");
            Assert.Equal(to[0], v.CenterMm![0], 0.1);
            Assert.Equal(to[1], v.CenterMm[1], 0.1);
        }
    }

    /// <summary>
    /// S128: a detail with no atMm beside a hole table. The free-space search counted the views, the border and the
    /// title block, not tables, so the detail landed over the table (warned "overlaps table" only after).
    /// </summary>
    [Fact]
    public async Task A_detail_with_no_atMm_is_placed_clear_of_a_hole_table()
    {
        var (drw, r) = await ViewsAsync("drw_detail_table", ["front"], hole: true);
        var front = r.Views[0];
        var b = front.BoundsMm!;
        // The table where the detail would go: right of the front view, across its centre line.
        var t = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole", View = front.Name, AtMm = [b[2] + 20, (b[1] + b[3]) / 2 + 5] });
        var e = t.ExtentMm!;
        var m = front.ModelBoxMm!;
        var det = await Drw.DetailAsync(front.Name, [m[2] - 5, m[3] - 5], 10, "2:1", null, null, drw);
        var o = det.View.BoundsMm!;
        string seen = $"detail [{string.Join(", ", o)}], table [{string.Join(", ", e)}], front [{string.Join(", ", b)}]; warnings: {string.Join(" | ", det.Warnings ?? [])}";
        Assert.False(Overlap(o, e), $"the detail lies over the table: {seen}");
        Assert.DoesNotContain(det.Warnings ?? [], w => w.Contains("overlaps", StringComparison.Ordinal));
        Assert.Contains(det.Checks!, c => c.StartsWith("no overlaps", StringComparison.Ordinal));
    }

    /// <summary>
    /// S135: a hole table with no atMm went 10 mm below its view whatever lay there: under a view just above the title
    /// block (1:2 sheet) it covered the title block, only warned after. It goes to a free spot by the view now.
    /// </summary>
    [Fact]
    public async Task A_hole_table_with_no_atMm_is_placed_clear_of_the_title_block()
    {
        var (_, path) = await BlockAsync("drw_table_free", hole: true);
        string drw = await DrawingAsync("drw_table_free");
        var title = (await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Scale = "1:2" })).Sheet.TitleBlockMm!;
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views[0];
        // The view (50 x 30 at 1:2) over the title block's middle, its outline 8 mm above the block: no room below it.
        var at = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = front.Name, AtMm = [320, title[3] + 40] });
        var moved = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = front.Name,
            AtMm = [320, at.View.CenterMm![1] + (title[3] + 8 - at.View.BoundsMm![1])] });
        var b = moved.View.BoundsMm!;
        Assert.Equal(title[3] + 8, b[1], 0.5);

        var t = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole", View = front.Name });
        Assert.True(t.ExtentMm is not null, $"no extent; warnings: {string.Join(" | ", t.Warnings ?? [])}");
        var e = t.ExtentMm!;
        string seen = $"table [{string.Join(", ", e)}], title block [{string.Join(", ", title)}], view [{string.Join(", ", b)}]; " +
                      $"checks: {string.Join(" | ", t.Checks ?? [])}; warnings: {string.Join(" | ", t.Warnings ?? [])}";
        Assert.False(Overlap(e, title), $"the table lies over the title block: {seen}");
        Assert.False(Overlap(e, b), $"the table lies over its view: {seen}");
        Assert.True(e[0] >= 20 - 0.5 && e[2] <= 410 + 0.5 && e[1] >= 10 - 0.5 && e[3] <= 287 + 0.5, $"the table crosses the border: {seen}");
        Assert.DoesNotContain(t.Warnings ?? [], w => w.Contains("title block", StringComparison.Ordinal));
        Assert.Contains(t.Checks!, c => c.StartsWith("clear of the views", StringComparison.Ordinal));
        Assert.Contains(t.Checks!, c => c.Contains("free spot", StringComparison.Ordinal));
        // atMm is where the table's anchor is: its top-left corner.
        Assert.Equal(t.AtMm![0], e[0], 0.5);
        Assert.Equal(t.AtMm[1], e[3], 0.5);
    }

    [Fact]
    public async Task Detail_leaves_no_sketch_open()
    {
        var (drw, r) = await ViewsAsync("drw_detail_sketch", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        await Drw.DetailAsync(front.Name, [b[2] - 5, b[3] - 5], 10, "2:1", null, null, drw);
        await AssertNoOpenSketchAsync(drw); // the circle went into the parent view's sketch
    }

    [Fact]
    public async Task Detail_circles_off_the_part_or_out_of_range_are_refused()
    {
        var (drw, r) = await ViewsAsync("drw_detail_bad", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        await Fails(ErrorCodes.InvalidArgument, () => Drw.DetailAsync(front.Name, [b[2] + 100, b[3] + 100], 5, null, null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.DetailAsync(front.Name, [b[0], b[1]], 0.1, null, null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.DetailAsync(front.Name, [b[0], b[1]], 10, "zoom", null, null, drw));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.DetailAsync("No Such View", [b[0], b[1]], 10, null, null, null, drw));
        Assert.Equal(1, await ViewCountAsync(drw));
    }

    // ------------------------------------------------------------------ drw_dimensions_auto

    [Fact]
    public async Task Auto_dimensions_bring_in_the_sketch_dimensions_once()
    {
        var (drw, r) = await ViewsAsync("drw_auto", ["front", "top", "right"]);
        var first = await Drw.DimensionsAutoAsync(null, drw);
        Assert.True(first.Added >= 2, $"only {first.Added} model dimension(s) inserted (the sketch has 100 and 60)");
        Assert.Equal(first.Added, first.Views.Sum(v => v.Added));
        Assert.All(first.Views, v => Assert.Equal(v.After - v.Before, v.Added));
        var front = first.Views.Single(v => v.View == r.Views.Single(x => x.Orientation == "front").Name);
        Assert.True(front.Added >= 2, $"the front view (where 100 and 60 lie) got {front.Added}");
        var info = await Drw.InfoAsync(drw);
        Assert.Equal(first.Added, info.Sheets[0].Views!.Sum(v => v.Annotations!.Dimensions));

        var again = await Drw.DimensionsAutoAsync(null, drw); // each model dimension appears once
        Assert.Equal(0, again.Added);
        Assert.NotNull(again.Hint);
    }

    [Fact]
    public async Task Auto_dimensions_report_why_nothing_came_and_refuse_unknown_views()
    {
        var (drw, r) = await ViewsAsync("drw_auto_none", ["front"], dimensions: false);
        var none = await Drw.DimensionsAutoAsync([r.Views[0].Name], drw);
        if (none.Added == 0) Assert.NotNull(none.Hint);
        Assert.Equal(none.Added, Assert.Single(none.Views).Added);
        await Fails(ErrorCodes.EntityNotFound, () => Drw.DimensionsAutoAsync(["No Such View"], drw));
    }

    // ------------------------------------------------------------------ drw_dimension_add

    [Fact]
    public async Task Dimensions_on_model_edges_read_the_model_lengths()
    {
        var (drw, r) = await ViewsAsync("drw_dim", ["front", "top"], hole: true);
        var front = r.Views.Single(v => v.Orientation == "front");
        var top = r.Views.Single(v => v.Orientation == "top");

        var width = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 30, 20] }, null, "linear", null, drw);
        Assert.Equal(100, width.Value, 1e-6);
        Assert.Equal("mm", width.Unit);
        Assert.Equal(100, width.Expected!.Value, 1e-6);
        Assert.Equal(front.Name, width.View);
        Assert.Contains(width.Checks!, c => c.Contains("matches the geometry"));

        var height = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [50, 0, 20] }, null, "vertical", null, drw);
        Assert.Equal(60, height.Value, 1e-6);

        var dia = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [10, 0, 20] }, null, "diameter", null, drw);
        Assert.Equal(20, dia.Value, 1e-6);
        var rad = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 10, 20] }, null, "radial", null, drw);
        Assert.Equal(10, rad.Value, 1e-6);

        // Two parallel edges in the top view: the front and back top edges are the block's depth apart.
        var depth = await Drw.DimensionAddAsync(top.Name, new EntityRef { Type = "edge", At = [0, 30, 20] },
            new EntityRef { Type = "edge", At = [0, 30, 0] }, "linear", null, drw);
        Assert.Equal(20, depth.Value, 1e-6);
        Assert.Equal(2, depth.Resolved!.Count);

        var info = await Drw.InfoAsync(drw);
        Assert.Equal(4, info.Sheets[0].Views!.Single(v => v.Name == front.Name).Annotations!.Dimensions);
        Assert.Equal(1, info.Sheets[0].Views!.Single(v => v.Name == top.Name).Annotations!.Dimensions);
    }

    [Fact]
    public async Task Hole_callouts_and_tolerances_on_drawing_dimensions()
    {
        // The block plus a Ø6 x 10 Hole Wizard drill on its front face (z = 20) at (30, 15).
        var (doc, path) = await BlockAsync("drw_callout");
        await new PartFeatureService(S).HoleAsync(new HoleRequest { Doc = doc, Points = [[30, 15, 20]], Type = "drill", DiameterMm = 6, End = "blind", DepthMm = 10 });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        string drw = await DrawingAsync("drw_callout");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views.Single();

        var hc = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [33, 15, 20] }, null, "hole_callout", null, drw);
        Assert.Equal("hole_callout", hc.Kind);
        Assert.Equal(6, hc.Value, 1e-6);
        Assert.Contains(hc.Checks!, c => c.StartsWith("a hole callout", StringComparison.Ordinal));
        var notRound = await Assert.ThrowsAsync<SwException>(() =>
            Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 30, 20] }, null, "hole_callout", null, drw));
        Assert.Equal(ErrorCodes.InvalidArgument, notRound.Code);

        // A drawing's own (reference) dimension takes a tolerance; a model dimension is toleranced in its part.
        var width = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 30, 20] }, null, "linear", null, drw);
        var fm = new FeatureManagementService(S);
        var tol = Assert.Single((await fm.DimensionToleranceSetAsync(drw, [new ToleranceRequest { Name = width.Dimension, Type = "symmetric", Upper = 0.1 }])).Changes);
        Assert.Equal(("symmetric", 0.1), (tol.Tolerance.Type, tol.Tolerance.Upper!.Value));
        Assert.Equal([99.9, 100.1], tol.Limits!);
        var model = await Assert.ThrowsAsync<SwException>(() => fm.DimensionToleranceSetAsync(drw, [new ToleranceRequest { Name = "D1@Sketch1", Type = "basic" }]));
        Assert.Equal(ErrorCodes.EntityNotFound, model.Code);
        Assert.Contains("part", model.Hint);
    }

    [Fact]
    public async Task Dimensions_to_hole_edges_are_checked_at_the_hole_centres()
    {
        // S20: a dimension with a circular edge in it came back with no expected value and no warning. The block with its
        // Ø20 hole at the origin, plus a Ø6 x 10 drill on the front face at (30, 15).
        var (doc, path) = await BlockAsync("drw_dim_holes", hole: true);
        await new PartFeatureService(S).HoleAsync(new HoleRequest { Doc = doc, Points = [[30, 15, 20]], Type = "drill", DiameterMm = 6, End = "blind", DepthMm = 10 });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        string drw = await DrawingAsync("drw_dim_holes");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views.Single().Name;
        var right = new EntityRef { Type = "edge", At = [50, 0, 20] };
        var top = new EntityRef { Type = "edge", At = [0, 30, 20] };
        var big = new EntityRef { Type = "edge", At = [10, 0, 20] };
        var small = new EntityRef { Type = "edge", At = [33, 15, 20] };

        async Task Checked(EntityRef a, EntityRef b, string kind, double mm, string arcs)
        {
            var r = await Drw.DimensionAddAsync(front, a, b, kind, null, drw);
            Assert.Equal(mm, r.Value, 1e-6);
            Assert.True(r.Expected is double e && Math.Abs(e - mm) < 1e-6, $"{kind}: expected {r.Expected?.ToString() ?? "none"}, wanted {mm}");
            Assert.Contains(r.Checks!, c => c.Contains("matches the geometry") && c.Contains(arcs));
            Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("not compared"));
        }

        await Checked(right, big, "horizontal", 50, "'b' to its centre");          // a line to a hole edge
        await Checked(top, small, "vertical", 15, "'b' to its centre");
        await Checked(big, top, "linear", 30, "'a' to its centre");
        await Checked(big, small, "horizontal", 30, "'a' to its centre, 'b' to its centre"); // two hole edges
        await Checked(big, small, "vertical", 15, "'a' to its centre, 'b' to its centre");
        await Checked(big, small, "linear", Math.Sqrt(30 * 30 + 15 * 15), "'a' to its centre, 'b' to its centre");
    }

    [Fact]
    public async Task Linear_on_a_single_hole_edge_is_checked_as_what_SOLIDWORKS_made()
    {
        // S20 (a): SOLIDWORKS makes linear on one circle a diameter; it came back kind linear, unchecked, with a garbled warning.
        var (drw, r) = await ViewsAsync("drw_dim_circle", ["front"], hole: true);
        var dim = await Drw.DimensionAddAsync(r.Views[0].Name, new EntityRef { Type = "edge", At = [10, 0, 20] }, null, "linear", null, drw);
        Assert.True(dim.Kind is "diameter" or "radial", $"kind {dim.Kind}");
        double want = dim.Kind == "diameter" ? 20 : 10;
        Assert.Equal(want, dim.Value, 1e-6);
        Assert.True(dim.Expected is double e && Math.Abs(e - want) < 1e-6, $"expected {dim.Expected?.ToString() ?? "none"}, wanted {want}");
        Assert.Contains(dim.Checks!, c => c.Contains("matches the geometry"));
        Assert.Contains(dim.Checks!, c => c.Contains($"made a {dim.Kind} dimension of the circle for kind linear"));
        Assert.DoesNotContain(dim.Warnings ?? [], w => w.Contains("not compared"));
    }

    [Fact]
    public async Task A_direction_not_made_to_edge_on_circles_is_refused_with_a_hint_that_says_so()
    {
        // S20 (b): in a section view a hole's edge is seen edge-on. A horizontal between two of them that SOLIDWORKS measured
        // otherwise was refused with a hint to use horizontal / vertical, which the call already did.
        var (doc, path) = await BlockAsync("drw_dim_edge_on", hole: true);
        await new PartFeatureService(S).HoleAsync(new HoleRequest { Doc = doc, Points = [[30, 0, 20]], Type = "drill", DiameterMm = 6, End = "blind", DepthMm = 10 });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        string drw = await DrawingAsync("drw_dim_edge_on");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views.Single();
        var b = front.ModelBoxMm!;
        double cy = (b[1] + b[3]) / 2; // the block's y = 0, through both holes' centres
        var sec = (await Drw.SectionAsync(front.Name, [b[0] - 10, cy], [b[2] + 10, cy], null, null, drw)).View;
        Assert.True(sec.Orientation is "top" or "bottom", $"the section looks {sec.Orientation ?? "along another direction"}");
        // The kept half's side of the cut: one of the two picks below lies on it.
        double side = sec.Orientation == "top" ? -1 : 1;
        var bigBack = new EntityRef { Type = "edge", At = [0, 10 * side, 0] };      // Ø20 at z 0, centre (0, 0) on the sheet's x, z
        var drillFloor = new EntityRef { Type = "edge", At = [30, 3 * side, 10] }; // Ø6 drill's floor edge at z 10, centre (30, 10)

        var v = await Drw.DimensionAddAsync(sec.Name, bigBack, drillFloor, "vertical", null, drw);
        Assert.True(v.Expected is double ev && Math.Abs(ev - 10) < 1e-6, $"vertical: expected {v.Expected?.ToString() ?? "none"}, value {v.Value}");

        var ex = await Fails(ErrorCodes.VerifyFailed, () => Drw.DimensionAddAsync(sec.Name, bigBack, drillFloor, "horizontal", null, drw));
        Assert.Contains("seen edge-on", ex.Hint);
        Assert.DoesNotContain("use kind horizontal / vertical", ex.Hint);
    }

    [Fact]
    public async Task A_single_circle_seen_edge_on_is_checked_as_its_diameter()
    {
        // S20 (c): in a section view the Ø20 hole's back edge is drawn as a segment of its diameter. SOLIDWORKS makes linear
        // and horizontal on it a linear dimension with Ø (live: Type2 linear, prefix <MOD-DIAM>, 20 mm); they came back
        // unchecked with a warning.
        var (drw, r) = await ViewsAsync("drw_dim_edge_on_circle", ["front"], hole: true);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        double cy = (b[1] + b[3]) / 2;
        var sec = (await Drw.SectionAsync(front.Name, [b[0] - 10, cy], [b[2] + 10, cy], null, null, drw)).View;
        Assert.True(sec.Orientation is "top" or "bottom", $"the section looks {sec.Orientation ?? "along another direction"}");
        double side = sec.Orientation == "top" ? -1 : 1;
        var back = new EntityRef { Type = "edge", At = [0, 10 * side, 0] };

        foreach (var kind in new[] { "linear", "horizontal" })
        {
            var dim = await Drw.DimensionAddAsync(sec.Name, back, null, kind, null, drw);
            Assert.Equal(kind, dim.Kind);
            Assert.Equal(20, dim.Value, 1e-6);
            Assert.True(dim.Expected is double e && Math.Abs(e - 20) < 1e-6, $"{kind}: expected {dim.Expected?.ToString() ?? "none"}, wanted 20");
            Assert.Contains(dim.Checks!, c => c.Contains("matches the geometry"));
            Assert.Contains(dim.Checks!, c => c.Contains("with Ø across the circle, seen edge-on"));
            Assert.DoesNotContain(dim.Warnings ?? [], w => w.Contains("not compared"));
        }

        // S20 (d): the edge is drawn horizontally, so there is no vertical dimension of it. The refusal's hint told to
        // check that the entity can carry the dimension, "a circle for radial/diameter"; it now says why and what to use.
        var ex = await Fails(ErrorCodes.FeatureFailed, () => Drw.DimensionAddAsync(sec.Name, back, null, "vertical", null, drw));
        Assert.Contains("seen edge-on", ex.Hint);
        Assert.Contains("Use kind linear or horizontal", ex.Hint);
        Assert.DoesNotContain("can carry this kind", ex.Hint);
    }

    [Fact]
    public async Task A_point_at_a_hole_s_centre_takes_the_circle_and_says_so()
    {
        // S25: a pick at the centre of a small hole resolved to its edge with "no edge exactly at ...; used the nearest
        // one, 1 mm away" (the radius), which reads as a near miss. The centre is a way to name the hole: say so.
        var (doc, path) = await BlockAsync("drw_dim_centre");
        await new PartFeatureService(S).HoleAsync(new HoleRequest { Doc = doc, Points = [[30, 0, 20]], Type = "drill", DiameterMm = 2, End = "blind", DepthMm = 10 });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        string drw = await DrawingAsync("drw_dim_centre");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views.Single();
        var dim = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [30, 0, 20] }, null, "diameter", null, drw);
        Assert.Equal(2, dim.Value, 1e-6);
        Assert.Contains(dim.Warnings!, w => w.Contains("is the centre of a circular edge (radius 1 mm)") && w.Contains("used the circle centred there"));
        Assert.DoesNotContain(dim.Warnings!, w => w.Contains("used the nearest one"));
        // A point off the edge that is not its centre is still a near miss.
        var near = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [30.5, 0, 20] }, null, "diameter", null, drw);
        Assert.Contains(near.Warnings!, w => w.Contains("used the nearest one"));
        // One diameter off the centre the pick is a radius away from the edge, which read as the centre case (S32): the
        // warning names the circle it took.
        var off = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [32, 0, 20] }, null, "diameter", null, drw);
        Assert.Contains(off.Warnings!, w => w.Contains("used the nearest one, 1 mm away: a circular edge of radius 1 mm centred at [30, 0, 20] mm"));
    }

    [Fact]
    public async Task View_results_name_the_model_s_full_path_once()
    {
        // S32: drw_info names the full path once; the views and section results gave it in every view.
        var (drw, r) = await ViewsAsync("drw_paths", ["front", "top"]);
        Assert.True(Path.IsPathRooted(r.Model), r.Model);
        Assert.All(r.Views, v => Assert.Equal(Path.GetFileName(r.Model), v.Model, ignoreCase: true));
        var front = r.Views.Single(v => v.Orientation == "front");
        var b = front.ModelBoxMm!;
        double cx = (b[0] + b[2]) / 2;
        var sec = await Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], null, null, drw);
        Assert.Equal(Path.GetFileName(r.Model), sec.View.Model, ignoreCase: true);
    }

    // ------------------------------------------------------------------ M8 WP2: sheets, flat-pattern / auxiliary views, breaks

    [Fact]
    public async Task Sheets_are_added_made_current_and_chosen_by_name()
    {
        string drw = await DrawingAsync("drw_sheets");
        var add = await Drw.SheetAddAsync(new DrwSheetAddRequest { Doc = drw, Size = "a4", Orientation = "portrait", Scale = "1:2" });
        Assert.Equal(2, add.Sheets.Count);
        Assert.Equal(("a4", "portrait", "1:2"), (add.Sheet.Size, add.Sheet.Orientation, add.Sheet.Scale));
        var info = await Drw.InfoAsync(drw);
        Assert.True(info.Sheets.Single(s => s.Name == add.Sheet.Name).Current);
        var dup = await Assert.ThrowsAsync<SwException>(() => Drw.SheetAddAsync(new DrwSheetAddRequest { Doc = drw, Name = add.Sheet.Name }));
        Assert.Equal(ErrorCodes.InvalidArgument, dup.Code);
        var first = info.Sheets.Single(s => s.Name != add.Sheet.Name).Name;
        var back = await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Sheet = first, Scale = "1:1" });
        Assert.Equal(first, back.Sheet.Name);
        Assert.True((await Drw.InfoAsync(drw)).Sheets.Single(s => s.Name == first).Current);
        var missing = await Assert.ThrowsAsync<SwException>(() => Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Sheet = "NoSuchSheet" }));
        Assert.Equal(ErrorCodes.EntityNotFound, missing.Code);
    }

    [Fact]
    public async Task A_view_on_another_sheet_is_refused_naming_the_call_that_makes_its_sheet_current()
    {
        // S65 (m): the hint said "switch sheets in SOLIDWORKS", which no caller can do.
        var (_, path) = await BlockAsync("drw_s65m");
        string drw = await DrawingAsync("drw_s65m");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views.Single();
        string first = (await Drw.InfoAsync(drw)).Sheets.Single().Name;
        await Drw.SheetAddAsync(new DrwSheetAddRequest { Doc = drw }); // the new sheet is current
        var refused = await Fails(ErrorCodes.InvalidArgument, () => Drw.AnnotationListAsync(front.Name, null, drw));
        Assert.Contains($"drw_sheet_setup {{sheet:\"{first}\"}}", refused.Hint);
        await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Sheet = first });
        await Drw.AnnotationListAsync(front.Name, null, drw);
        Assert.True((await Drw.InfoAsync(drw)).Sheets.Single(s => s.Name == first).Current);
    }

    [Fact]
    public async Task A_flat_pattern_view_of_a_part_that_is_not_open_is_refused_naming_doc_open()
    {
        // S316: SOLIDWORKS makes no flat-pattern view of a part that is not open, and the hint named sheet metal and the save.
        string file = await ClosedPartAsync("drw_s316", "flat_pattern");
        string drw = await DrawingAsync("drw_s316");
        try
        {
            var refused = await Fails(ErrorCodes.FeatureFailed, () => FlatOfAsync(drw, file));
            Assert.Contains("not open", refused.Message);
            Assert.Contains("doc_open", refused.Hint);
            Assert.Null(await OpenAtAsync(file)); // nothing was opened for the caller
            await new OpenService(S).OpenAsync(file, false, null);
            await FlatOfAsync(drw, file);
        }
        finally { await CloseWithModelsAsync(drw, file); }
    }

    [Fact]
    public async Task Flat_pattern_view_draws_the_blank_of_a_bent_sheet()
    {
        // An 80 x 40 x 2 sheet (K 0.5) bent 90° along x = 20: its blank stays 80 x 40.
        string part = await NewPartAsync("drw_flat");
        await Sk.StartAsync(part, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(part, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 80, HeightMm = 40 }]);
        await Sk.FinishAsync(part);
        var sm = new SheetMetalService(S);
        await sm.BaseFlangeAsync(new BaseFlangeRequest { Doc = part, ThicknessMm = 2, BendRadiusMm = 2 });
        await sm.BendAsync(new SketchedBendRequest { Doc = part, FromMm = [20, 0, -20], ToMm = [20, 0, 20] });
        var saved = await Docs.SaveAsync(part, "as", Path.Combine(_dir, "drw_flat.sldprt"), false);
        string drw = await DrawingAsync("drw_flat");
        var r = await Drw.ViewAddAsync(new DrwViewAddRequest { Doc = drw, Kind = "flat_pattern", Model = saved.SavedTo, Scale = "1:1" });
        Assert.Contains(r.Checks!, c => c.StartsWith("a flat-pattern view", StringComparison.Ordinal));
        Assert.Equal(80, r.FlatSizeMm![0], 0.05); // measured from the view's edges (the outline carries a margin)
        Assert.Equal(40, r.FlatSizeMm[1], 0.05);
        Assert.Contains(r.Checks!, c => c.StartsWith("1 bend line", StringComparison.Ordinal));

        var notSheetMetal = await BlockAsync("drw_flat_block");
        var refused = await Assert.ThrowsAsync<SwException>(() => Drw.ViewAddAsync(new DrwViewAddRequest { Doc = drw, Kind = "flat_pattern", Model = notSheetMetal.Path }));
        Assert.Equal(ErrorCodes.InvalidArgument, refused.Code);
    }

    [Fact]
    public async Task Auxiliary_view_looks_square_onto_a_chamfer()
    {
        // The block's corner edge along z at (50, 30) chamfered 10 mm: in the front view a 45° line from (40, 30) to (50, 20).
        var (doc, path) = await BlockAsync("drw_aux", dimensions: false);
        await new PartFeatureService(S).ChamferAsync(new ChamferRequest { Doc = doc, Edges = [new EntityRef { At = [50, 30, 10] }], DistanceMm = 10 });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        string drw = await DrawingAsync("drw_aux");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], "1:2", drw)).Views.Single();
        var aux = await Drw.ViewAddAsync(new DrwViewAddRequest { Doc = drw, Kind = "auxiliary", Parent = front.Name, Edge = new EntityRef { Type = "edge", At = [45, 25, 20] } });
        Assert.Equal("auxiliary", aux.View.Type);
        Assert.Equal(front.Name, aux.View.Parent);
        Assert.Contains(aux.Checks!, c => c.Contains("square to", StringComparison.Ordinal));
        var straight = await Assert.ThrowsAsync<SwException>(() =>
            Drw.ViewAddAsync(new DrwViewAddRequest { Doc = drw, Kind = "auxiliary", Parent = front.Name, Edge = new EntityRef { Type = "edge", At = [0, 10, 20] } }));
        Assert.Contains(straight.Code, new[] { ErrorCodes.InvalidArgument, ErrorCodes.EntityNotFound });
    }

    /// <summary>
    /// S128: an auxiliary view with no atMm. It was put a fixed reach from its parent's centre, whatever its own size, and
    /// said nothing when it landed over the parent or off the sheet; now it goes to the first free spot along its
    /// alignment, and where there is none the result says so, with the hint (atMm, a smaller scale).
    /// </summary>
    [Fact]
    public async Task An_auxiliary_with_no_atMm_goes_clear_along_its_alignment_or_says_there_is_no_room()
    {
        var (doc, path) = await BlockAsync("drw_aux_place", dimensions: false);
        await new PartFeatureService(S).ChamferAsync(new ChamferRequest { Doc = doc, Edges = [new EntityRef { At = [50, 30, 10] }], DistanceMm = 10 });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        var edge = new EntityRef { Type = "edge", At = [45, 25, 20] };

        // 1:1: room along the alignment, clear of the parent.
        string drw = await DrawingAsync("drw_aux_place");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], "1:1", drw)).Views.Single();
        var aux = await Drw.ViewAddAsync(new DrwViewAddRequest { Doc = drw, Kind = "auxiliary", Parent = front.Name, Edge = edge });
        string seen = $"aux [{string.Join(", ", aux.View.BoundsMm!)}], front [{string.Join(", ", front.BoundsMm!)}]; warnings: {string.Join(" | ", aux.Warnings ?? [])}";
        Assert.False(Overlap(aux.View.BoundsMm!, front.BoundsMm!), $"the auxiliary lies over its parent: {seen}");
        Assert.DoesNotContain(aux.Warnings ?? [], w => w.Contains("overlaps", StringComparison.Ordinal));
        Assert.Contains(aux.Checks!, c => c.Contains("along its alignment", StringComparison.Ordinal));
        // Still aligned: the chamfer runs at 45°, so the view's centre lies on the diagonal through its parent's.
        var (ac, fc) = (aux.View.BoundsMm!, front.BoundsMm!);
        double dx = (ac[0] + ac[2] - fc[0] - fc[2]) / 2, dy = (ac[1] + ac[3] - fc[1] - fc[3]) / 2;
        Assert.True(Math.Abs(Math.Abs(dx) - Math.Abs(dy)) <= 1, $"off its alignment: centre offset [{dx}, {dy}]; {seen}");

        // 2:1: no room along the alignment on the sheet: said, with the hint.
        string drw2 = await DrawingAsync("drw_aux_noroom");
        var big = (await Drw.ViewsStandardAsync(path, ["front"], "2:1", drw2)).Views.Single();
        var aux2 = await Drw.ViewAddAsync(new DrwViewAddRequest { Doc = drw2, Kind = "auxiliary", Parent = big.Name, Edge = edge });
        string said = string.Join(" | ", aux2.Warnings ?? []);
        Assert.True((aux2.Warnings ?? []).Any(w => w.Contains("No free spot", StringComparison.Ordinal) && w.Contains("alignment", StringComparison.Ordinal)
                                                   && w.Contains("atMm", StringComparison.Ordinal) && w.Contains("smaller scale", StringComparison.Ordinal)),
            $"no hint: aux [{string.Join(", ", aux2.View.BoundsMm!)}], front [{string.Join(", ", big.BoundsMm!)}]; warnings: {said}");
    }

    /// <summary>
    /// S129: SOLIDWORKS puts an auxiliary view's arrow on the line through its parent's centre, not at the edge, and gives
    /// no call to move it: here about 40 mm off the edge at 24.23° of a 1:2 plan, on the view above. The result said
    /// "no overlaps"; now it says how far the arrow is from the edge and warns of the view it lies on, and so does a move
    /// of that view onto it.
    /// </summary>
    [Fact]
    public async Task An_auxiliary_s_arrow_on_another_view_is_warned()
    {
        string part = await NewPartAsync("drw_aux_arrow");
        await Sk.StartAsync(part, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(part, [new SketchEntity { Kind = "polyline", Closed = true, Points = [[-100, -60], [100, -60], [100, 0], [0, 45], [-100, 45]] }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = part, DepthMm = 20 });
        var saved = await Docs.SaveAsync(part, "as", Path.Combine(_dir, "drw_aux_arrow.sldprt"), false);
        string drw = await DrawingAsync("drw_aux_arrow");
        var front = (await Drw.ViewsStandardAsync(saved.SavedTo, ["front"], "1:2", drw)).Views.Single();
        var m = front.ModelBoxMm!;
        double[] mid = [m[0] + 75, m[3] - 11.25]; // the edge's middle on the sheet
        // The view above, across the place the arrow goes to.
        var above = (await Drw.ProjectedAsync(front.Name, "up", drw)).View;
        double cx = (above.BoundsMm![0] + above.BoundsMm[2]) / 2;
        await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = above.Name, AtMm = [cx, mid[1] + 47] });

        var aux = await Drw.ViewAddAsync(new DrwViewAddRequest { Doc = drw, Kind = "auxiliary", Parent = front.Name, Label = "K", Edge = new EntityRef { Type = "edge", At = [50, 22.5, 20] } });
        string seen = $"checks: {string.Join(" | ", aux.Checks ?? [])}; warnings: {string.Join(" | ", aux.Warnings ?? [])}";
        Assert.True((aux.Warnings ?? []).Any(w => w.Contains($"view arrow 'K' of '{front.Name}'", StringComparison.Ordinal) && w.Contains($"overlaps view '{above.Name}'", StringComparison.Ordinal)),
            $"no warning of the arrow on '{above.Name}': {seen}");
        Assert.DoesNotContain(aux.Checks ?? [], c => c.StartsWith("no overlaps", StringComparison.Ordinal));
        string place = Assert.Single(aux.Checks!, c => c.StartsWith("its arrow 'K'", StringComparison.Ordinal));
        double off = double.Parse(System.Text.RegularExpressions.Regex.Match(place, @"([\d.]+) mm from ").Groups[1].Value, CultureInfo.InvariantCulture);
        Assert.InRange(off, 30, 50);

        // The view moved off the arrow lies free; moved back onto it, it is warned of.
        var away = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = above.Name, AtMm = [cx, mid[1] + 70] });
        Assert.DoesNotContain(away.Warnings ?? [], w => w.Contains("view arrow", StringComparison.Ordinal));
        var back = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = above.Name, AtMm = [cx, mid[1] + 47] });
        Assert.Contains(back.Warnings ?? [], w => w.Contains($"'{above.Name}' overlaps view arrow 'K' of '{front.Name}'", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Break_shortens_a_long_bar_and_broken_out_cuts_a_window()
    {
        // A 300 x 20 x 20 bar along x, front view at 1:1, broken between sheet x = center ± 50.
        string bar = await NewPartAsync("drw_bar");
        await Sk.StartAsync(bar, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(bar, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 300, HeightMm = 20 }]);
        await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = bar, DepthMm = 20 });
        var saved = await Docs.SaveAsync(bar, "as", Path.Combine(_dir, "drw_bar.sldprt"), false);
        string drw = await DrawingAsync("drw_bar");
        var front = (await Drw.ViewsStandardAsync(saved.SavedTo, ["front"], "1:1", drw)).Views.Single();
        double cx = (front.BoundsMm![0] + front.BoundsMm[2]) / 2, cy = (front.BoundsMm[1] + front.BoundsMm[3]) / 2;
        var br = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "break", View = front.Name, Lines = "vertical", FromMm = cx - 50, ToMm = cx + 50 });
        Assert.Contains(br.Checks!, c => c.StartsWith($"'{front.Name}' is broken between", StringComparison.Ordinal));
        Assert.Contains(br.Checks!, c => c.Contains("mm shorter", StringComparison.Ordinal));
        var outside = await Assert.ThrowsAsync<SwException>(() =>
            Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "break", View = front.Name, Lines = "vertical", FromMm = cx - 500, ToMm = cx }));
        Assert.Equal(ErrorCodes.InvalidArgument, outside.Code);

        var (_, blockPath) = await BlockAsync("drw_bo");
        string drw2 = await DrawingAsync("drw_bo");
        var bf = (await Drw.ViewsStandardAsync(blockPath, ["front"], "1:1", drw2)).Views.Single();
        double bx = (bf.BoundsMm![0] + bf.BoundsMm[2]) / 2 + 20, by = (bf.BoundsMm[1] + bf.BoundsMm[3]) / 2;
        var bo = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw2, Kind = "broken_out", View = bf.Name, CenterMm = [bx, by], RadiusMm = 12, DepthMm = 10 });
        Assert.Contains(bo.Checks!, c => c.Contains("1 broken-out section", StringComparison.Ordinal));
        await AssertNoOpenSketchAsync(drw2); // the circle went into the view's sketch
    }

    [Fact]
    public async Task Cut_list_table_lists_a_frames_members_and_weld_symbols_read_back()
    {
        // A 400 x 300 frame of 40 x 40 x 4 square tube, mitered: two cut-list items (the 400 and the 300 members), two each.
        string frame = await NewPartAsync("drw_frame");
        await Sk.StartAsync(frame, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(frame, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 400, HeightMm = 300 }]);
        await new WeldmentService(S).MemberAsync(new WeldmentMemberRequest { Doc = frame, Type = "square tube", Size = "40x40x4" });
        var saved = await Docs.SaveAsync(frame, "as", Path.Combine(_dir, "drw_frame.sldprt"), false);
        string drw = await DrawingAsync("drw_frame");
        var top = (await Drw.ViewsStandardAsync(saved.SavedTo, ["top"], "1:5", drw)).Views.Single();
        var t = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "cut_list", View = top.Name });
        Assert.Equal("cut_list", t.Kind);
        Assert.Equal(2, t.Rows);
        Assert.Contains(t.Checks!, c => c.StartsWith("2 row(s), one per cut-list item", StringComparison.Ordinal));
        Assert.DoesNotContain(t.Warnings ?? [], w => w.Contains("in metres", StringComparison.Ordinal)); // S284: no false alarm on mm cells
        // S106: its extent, anchored by its top-right corner (the default 10 mm in from the sheet's top-right).
        Assert.Equal(t.AtMm![0], t.ExtentMm![2], 0.5);
        Assert.Equal(t.AtMm[1], t.ExtentMm[3], 0.5);
        Assert.True(t.ExtentMm[2] - t.ExtentMm[0] > 20 && t.ExtentMm[3] - t.ExtentMm[1] > 5, $"extent [{string.Join(", ", t.ExtentMm)}]");
        // An ISO fillet weld a5 x 50 on both sides, all around, on the block's top front edge.
        var (_, bpath) = await BlockAsync("drw_weld");
        string drw2 = await DrawingAsync("drw_weld");
        var front = (await Drw.ViewsStandardAsync(bpath, ["front"], null, drw2)).Views.Single();
        var w = await Drw.AnnotationAddAsync(new DrwAnnotationRequest
        {
            Doc = drw2, Kind = "weld", View = front.Name, At = new EntityRef { Type = "edge", At = [0, 30, 20] }, Weld = "fillet", Size = "a5",
            Length = "50", Side = "both", AllAround = true,
        });
        Assert.Equal("weld", w.Kind);
        Assert.Equal("fillet a5 x 50, both side, all around", w.Text);
        Assert.True(w.AttachedTo >= 1);
        var notWeldment = await Assert.ThrowsAsync<SwException>(() => Drw.TableAddAsync(new DrwTableRequest { Doc = drw2, Kind = "cut_list", View = front.Name }));
        Assert.Equal(ErrorCodes.InvalidArgument, notWeldment.Code);
        var bad = await Assert.ThrowsAsync<SwException>(() =>
            Drw.AnnotationAddAsync(new DrwAnnotationRequest { Doc = drw2, Kind = "weld", View = front.Name, At = new EntityRef { Type = "edge", At = [0, 30, 20] }, Weld = "glue" }));
        Assert.Equal(ErrorCodes.InvalidArgument, bad.Code);
    }

    /// <summary>
    /// S139, probed 2026-12-20: SOLIDWORKS 2023 marks a drawing with a detail view changed on every export (SaveAs3 as a
    /// copy: PDF, DXF), its update stamp unchanged, and a weldment part changed when a cut-list table of it is inserted. A
    /// drawing the server saved itself is saved again in place after the export, so it reads as it was; one it may not save
    /// (opened read-only) keeps the flag, named; the part's flag is named.
    /// </summary>
    [Fact]
    public async Task An_export_leaves_a_saved_drawing_clean_and_a_flag_it_cannot_clear_is_named()
    {
        var (_, path) = await BlockAsync("drw_s139", hole: true);
        string drw = await DrawingAsync("drw_s139");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], "1:2", drw)).Views[0];
        var b = front.ModelBoxMm!;
        await Drw.DetailAsync(front.Name, [b[2] - 5, b[3] - 5], 8, "2:1", null, null, drw);
        string file = (await Docs.SaveAsync(drw, "as", Path.Combine(_dir, "drw_s139.slddrw"), false)).SavedTo!;
        async Task<DocInfo> Listed(string h) => (await Docs.ListAsync()).Documents.Single(d => d.Handle == h);
        Assert.False((await Listed(drw)).Dirty);

        var pdf = await new ExportService(S).ExportAsync(new ExportRequest { Doc = drw, Path = Path.Combine(_dir, "drw_s139.pdf") });
        var l = await Listed(drw);
        Assert.False(l.Dirty, $"doc_list after the export: dirty {l.Dirty}, dirtyOnlyFrom '{l.DirtyOnlyFrom}'");
        Assert.Contains(pdf.Details.Checks!, c => c.Contains("saved again in place", StringComparison.Ordinal));
        await Docs.CloseAsync(drw, save: false, discard: false); // no DIRTY

        // Opened read-only, the server may not save it: the flag stays, named, and the file is not written.
        var o = await new OpenService(S).OpenAsync(file, true, null);
        _drawings.Add(o.Document.Handle);
        var written = File.GetLastWriteTimeUtc(file);
        var pdf2 = await new ExportService(S).ExportAsync(new ExportRequest { Doc = o.Document.Handle, Path = Path.Combine(_dir, "drw_s139_ro.pdf") });
        Assert.DoesNotContain(pdf2.Details.Checks!, c => c.Contains("saved again", StringComparison.Ordinal));
        // S282: the export's own result says it left the flag, and why.
        Assert.Contains(pdf2.Details.Checks!, c => c.StartsWith("left unsaved", StringComparison.Ordinal) &&
            c.Contains("opened read-only, so this server cannot save it again", StringComparison.Ordinal));
        l = await Listed(o.Document.Handle);
        Assert.True(l.Dirty);
        Assert.Contains("model_export", l.DirtyOnlyFrom ?? "");
        Assert.Contains("not ruled out", l.DirtyOnlyFrom ?? ""); // a drawing's edits leave its stamp as it was
        Assert.Equal(written, File.GetLastWriteTimeUtc(file));
        await Docs.CloseAsync(o.Document.Handle, save: false, discard: false);

        // A cut-list table marks the weldment part changed: named on the part.
        string frame = await NewPartAsync("drw_s139_frame");
        await Sk.StartAsync(frame, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(frame, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 400, HeightMm = 300 }]);
        await new WeldmentService(S).MemberAsync(new WeldmentMemberRequest { Doc = frame, Type = "square tube", Size = "40x40x4" });
        var saved = await Docs.SaveAsync(frame, "as", Path.Combine(_dir, "drw_s139_frame.sldprt"), false);
        string drw2 = await DrawingAsync("drw_s139_frame");
        var top = (await Drw.ViewsStandardAsync(saved.SavedTo, ["top"], "1:5", drw2)).Views.Single();
        Assert.False((await Listed(frame)).Dirty);
        await Drw.TableAddAsync(new DrwTableRequest { Doc = drw2, Kind = "cut_list", View = top.Name });
        l = await Listed(frame);
        Assert.True(l.Dirty && l.DirtyOnlyFrom?.Contains("drw_table_add") == true, $"the part after the cut-list table: dirty {l.Dirty}, dirtyOnlyFrom '{l.DirtyOnlyFrom}'");
    }

    [Fact]
    public async Task Dimensions_that_cannot_be_drawn_are_refused()
    {
        var (drw, r) = await ViewsAsync("drw_dim_bad", ["front"]);
        string front = r.Views[0].Name;
        var topEdge = new EntityRef { Type = "edge", At = [0, 30, 20] };
        await Fails(ErrorCodes.InvalidArgument, () => Drw.DimensionAddAsync(front, topEdge, null, "oblique", null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.DimensionAddAsync(front, topEdge, null, "radial", null, drw)); // a line
        await Fails(ErrorCodes.InvalidArgument, () => Drw.DimensionAddAsync(front, // an edge along z points at the viewer
            new EntityRef { Type = "edge", At = [50, 30, 10] }, null, "linear", null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.DimensionAddAsync(front, topEdge, // parallel: no angle
            new EntityRef { Type = "edge", At = [0, -30, 20] }, "angular", null, drw));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.DimensionAddAsync("No Such View", topEdge, null, "linear", null, drw));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.DimensionAddAsync(front, new EntityRef { Type = "edge", At = [500, 500, 500] }, null, "linear", null, drw));
        Assert.Equal(0, (await Drw.InfoAsync(drw)).Sheets[0].Views![0].Annotations!.Dimensions);
    }

    // ------------------------------------------------------------------ drw_note_add

    [Fact]
    public async Task Deleting_a_dimension_names_the_others_solidworks_moved()
    {
        var (drw, r) = await ViewsAsync("drw_del_stack", ["front"], hole: true);
        var front = r.Views[0];
        double x = front.CenterMm![0], y0 = front.BoundsMm![1];
        // A stack below the view, as in the scenario test: text at 10, 18 and 26 mm under it.
        var dims = new List<DrwDimensionResult>();
        foreach (var (at, to, dy) in new (double[] At, double[]? To, double Dy)[] { ([0, -30, 20], null, 10), ([0, 30, 20], null, 18), ([-50, 0, 20], [50, 0, 20], 26) })
            dims.Add(await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = at }, to is null ? null : new EntityRef { Type = "edge", At = to },
                "horizontal", [x, y0 - dy], drw));
        var before = (await Drw.AnnotationListAsync(front.Name, "dimension", drw)).Annotations;

        var del = await Drw.AnnotationEditAsync(dims[0].Dimension, "delete", null, null, null, drw);
        var after = (await Drw.AnnotationListAsync(front.Name, "dimension", drw)).Annotations;
        var shifted = after.Where(a => before.Single(b => b.Name == a.Name).AtMm is { } p && (Math.Abs(p[0] - a.AtMm![0]) > 0.01 || Math.Abs(p[1] - a.AtMm[1]) > 0.01))
            .Select(a => a.Name).OrderBy(n => n).ToList();
        Assert.NotEmpty(shifted); // SOLIDWORKS closes up the stack
        Assert.Equal(shifted, del.OthersMoved!.Select(m => m.Name).OrderBy(n => n).ToList());
        var m0 = del.OthersMoved![0];
        Assert.Equal(after.Single(a => a.Name == m0.Name).AtMm!, m0.AfterMm);
        Assert.Contains(del.Warnings ?? [], w => w.Contains("SOLIDWORKS moved") && w.Contains(m0.Name));
    }

    // ------------------------------------------------------------------ where things land on the sheet (S14)

    [Fact]
    public async Task Drw_info_gives_the_border_the_title_block_and_each_view_s_axes()
    {
        var (drw, r) = await ViewsAsync("drw_frame", ["front", "top"]);
        var sheet = (await Drw.InfoAsync(drw)).Sheets[0];
        // SOLIDWORKS 2023's ISO A3 format: the border inside a 20 mm binding margin and 10 mm elsewhere, the title block
        // in its lower right corner.
        Assert.Equal([20, 10, 410, 287], sheet.DrawableMm!);
        Assert.Equal([230, 10, 410, 65.25], sheet.TitleBlockMm!);
        Assert.Null(sheet.FormatBlocksMm);
        var front = sheet.Views!.Single(v => v.Orientation == "front");
        Assert.Equal(("+X", "+Y", "+Z"), (front.Axes!.Right, front.Axes.Up, front.Axes.Out));
        // drw_views_standard's result carries them too: in a top view the model's -Z points up the sheet.
        var top = r.Views.Single(v => v.Orientation == "top");
        Assert.Equal(("+X", "-Z", "+Y"), (top.Axes!.Right, top.Axes.Up, top.Axes.Out));

        var none = await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Format = "none" });
        Assert.Null(none.Sheet.DrawableMm);
        Assert.Null(none.Sheet.TitleBlockMm);
    }

    [Fact]
    public async Task The_frame_is_in_sheet_mm_at_a_sheet_scale_other_than_1_1()
    {
        // S47: the format's lines read through the sheet's own view came in that view's units, which scale with the sheet:
        // at 1:2 the border and the title block read twice their size, and every check on them passed wrong.
        string drw = await DrawingAsync("drw_frame_scale");
        var half = (await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Scale = "1:2" })).Sheet;
        Assert.Equal("1:2", half.Scale);
        Assert.Equal([20, 10, 410, 287], half.DrawableMm!);
        Assert.Equal([230, 10, 410, 65.25], half.TitleBlockMm!);
        var info = (await Drw.InfoAsync(drw)).Sheets[0];
        Assert.Equal([20, 10, 410, 287], info.DrawableMm!);
        Assert.Equal([230, 10, 410, 65.25], info.TitleBlockMm!);

        // On the real title block, though inside the doubled frame's free area: warned.
        var onTitle = await Drw.NoteAddAsync("SWMCP ON THE TITLE BLOCK", [300, 40], 3.5, null, drw);
        Assert.Contains(onTitle.Warnings ?? [], w => w.Contains("overlaps the title block"));
        // Inside the real border at x 20, though left of the doubled one at x 40: clear.
        var inside = await Drw.NoteAddAsync("SWMCP INSIDE", [30, 200], 3.5, null, drw);
        Assert.Contains(inside.Checks!, c => c.Contains("clear of the border"));
        Assert.DoesNotContain(inside.Warnings ?? [], w => w.Contains("border"));

        // At 2:1 the same frame, not halved.
        var twice = (await Drw.SheetSetupAsync(new DrwSheetRequest { Doc = drw, Scale = "2:1" })).Sheet;
        Assert.Equal("2:1", twice.Scale);
        Assert.Equal([20, 10, 410, 287], twice.DrawableMm!);
        Assert.Equal([230, 10, 410, 65.25], twice.TitleBlockMm!);
    }

    [Fact]
    public async Task A_note_gives_its_extent_and_is_warned_off_the_page_on_the_title_block_or_on_another()
    {
        string drw = await DrawingAsync("drw_note_frame");
        var free = await Drw.NoteAddAsync("SWMCP FREE NOTE", [100, 200], 5, null, drw);
        var e = free.ExtentMm!;
        Assert.Equal(100, e[0], 1.0);
        Assert.Equal(200, e[3], 1.0);
        Assert.True(e[2] > e[0] + 20 && e[1] < e[3] - 3, $"extent [{string.Join(", ", e)}]");
        Assert.Contains(free.Checks!, c => c.Contains("clear of the border"));
        Assert.DoesNotContain(free.Warnings ?? [], w => w.Contains("note's text"));

        // 120 mm from the right edge with a line far longer than that: the line is cut off at the page edge in a PDF.
        var off = await Drw.NoteAddAsync(new string('W', 60), [300, 150], 5, null, drw);
        Assert.True(off.ExtentMm![2] > 420, $"extent [{string.Join(", ", off.ExtentMm)}]");
        Assert.Contains(off.Warnings ?? [], w => w.Contains("runs off the sheet"));

        var onTitle = await Drw.NoteAddAsync("SWMCP ON THE TITLE BLOCK", [300, 45], 3.5, null, drw);
        Assert.Contains(onTitle.Warnings ?? [], w => w.Contains("overlaps the title block"));

        var onNote = await Drw.NoteAddAsync("SWMCP SECOND", [104, 199], 5, null, drw);
        Assert.Contains(onNote.Warnings ?? [], w => w.Contains(free.Note));
    }

    [Fact]
    public async Task A_dimension_on_the_same_point_or_past_the_border_is_warned()
    {
        var (drw, r) = await ViewsAsync("drw_dim_frame", ["front"], hole: true);
        var front = r.Views[0];
        var dia = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [10, 0, 20] }, null, "diameter", null, drw);
        Assert.NotNull(dia.TextBoxMm);
        Assert.Contains(dia.Checks!, c => c.Contains("clear of the border"));

        // The same hole again without textAtMm: SOLIDWORKS puts it on the first one's text.
        var again = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [10, 0, 20] }, null, "diameter", null, drw);
        Assert.Contains(again.Warnings ?? [], w => w.Contains(dia.Dimension) && w.Contains("duplicate"));

        // Text at y 292 on a 297 high A3 sheet: over the border's zone strip.
        var high = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 30, 20] }, null, "linear", [front.CenterMm![0], 292], drw);
        Assert.Contains(high.Warnings ?? [], w => w.Contains("crosses the format's border"));
    }

    [Fact]
    public async Task A_dimension_whose_line_runs_into_the_title_block_is_warned_though_its_text_lies_clear()
    {
        // S222: the check read the dimension's text box only. A dimension line 8 mm below the title block's top edge
        // (y 65.25), its text left of the block (x 230) and its right extension line and arrow inside it, passed as
        // "clear of ... the title block", added and moved alike.
        var (drw, r) = await ViewsAsync("drw_dim_lines", ["front"]);
        var front = r.Views[0];
        var b0 = front.ModelBoxMm!;
        // The view's model box ends 20 mm right of the block's left edge, 25 mm above its top.
        double dx = 250 - b0[2], dy = 90 - b0[1];
        var moved = await Drw.ViewEditAsync(new DrwViewEditRequest
        {
            Doc = drw, Kind = "move", View = front.Name, AtMm = [front.CenterMm![0] + dx, front.CenterMm[1] + dy],
        });
        var b = moved.View.ModelBoxMm!;
        Assert.Equal(250, b[2], 0.5);
        double tx = b[0] + 15;

        var width = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, -30, 20] }, null, "horizontal", [tx, 57], drw);
        Assert.True(width.TextBoxMm![2] < 229, $"text box [{string.Join(", ", width.TextBoxMm)}]");
        Assert.DoesNotContain(width.Checks!, c => c.StartsWith("clear of the border, the title block") || c.Contains("lines and arrows clear"));
        Assert.Contains(width.Warnings ?? [], w => w.Contains("overlaps the title block"));

        // Above the view, all of it clear: said so, lines and arrows named.
        var up = await Drw.AnnotationEditAsync(width.Dimension, "move", [tx, b[3] + 10], null, null, drw);
        Assert.DoesNotContain(up.Warnings ?? [], w => w.Contains("title block"));
        Assert.Contains(up.Checks!, c => c.Contains("lines and arrows clear of"));

        // Back down: the move is warned too.
        var down = await Drw.AnnotationEditAsync(width.Dimension, "move", [tx, 57], null, null, drw);
        Assert.Contains(down.Warnings ?? [], w => w.Contains("overlaps the title block"));
    }

    [Fact]
    public async Task Moving_an_annotation_or_a_view_s_label_onto_another_text_is_warned()
    {
        var (drw, r) = await ViewsAsync("drw_move_clash", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        double cx = (b[0] + b[2]) / 2;
        var sec = await Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], null, null, drw);
        var width = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 30, 20] }, null, "linear", null, drw);

        var label = (await Drw.AnnotationListAsync(null, null, drw)).Annotations.Single(a => a.Kind == "view_label" && a.View == sec.View.Name);
        // A note at the label's height, left of the front view; the section, aligned with its parent, moves along x only.
        var target = await Drw.NoteAddAsync("SWMCP TARGET", [40, label.AtMm![1] + 2], 5, null, drw);
        Assert.Contains(target.Checks!, c => c.Contains("clear of the border"));

        var moved = await Drw.AnnotationEditAsync(width.Dimension, "move", [50, label.AtMm[1] + 1], null, null, drw);
        Assert.Contains(moved.Warnings ?? [], w => w.Contains(target.Note));
        await Drw.AnnotationEditAsync(width.Dimension, "move", [front.CenterMm![0], b[3] + 10], null, null, drw);

        double dx = 60 - label.AtMm[0];
        var view = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = sec.View.Name, AtMm = [sec.View.CenterMm![0] + dx, sec.View.CenterMm[1]] });
        // A moved view's label reads its old extent from SOLIDWORKS: the check moves it with the view.
        Assert.Contains(view.Warnings ?? [], w => w.Contains("view label") && w.Contains(target.Note));
    }

    [Fact]
    public async Task Note_reads_back_its_text_position_and_height()
    {
        string drw = await DrawingAsync("drw_note");
        int before = (await Drw.InfoAsync(drw)).Sheets[0].Annotations?.Notes ?? 0;
        var n = await Drw.NoteAddAsync("SWMCP NOTE\nsecond line", [100, 50], 5, null, drw);
        Assert.Equal("SWMCP NOTE\nsecond line", n.Text);
        Assert.Equal(100, n.AtMm![0], 0.01);
        Assert.Equal(50, n.AtMm[1], 0.01);
        Assert.Equal(5, n.HeightMm!.Value, 1e-3);
        Assert.Null(n.View);
        Assert.Contains("text read back", n.Checks!);
        Assert.Contains("position read back", n.Checks!);
        int after = (await Drw.InfoAsync(drw)).Sheets[0].Annotations?.Notes ?? 0;
        Assert.Equal(before + 1, after);
    }

    [Fact]
    public async Task Note_in_a_view_belongs_to_it_and_bad_notes_are_refused()
    {
        var (drw, r) = await ViewsAsync("drw_note_view", ["front"]);
        var front = r.Views[0];
        var n = await Drw.NoteAddAsync("IN VIEW", [front.CenterMm![0], front.BoundsMm![1] - 8], null, front.Name, drw);
        Assert.Equal(front.Name, n.View);
        Assert.DoesNotContain(n.Warnings ?? [], w => w.Contains("belongs to"));
        Assert.Equal(1, (await Drw.InfoAsync(drw)).Sheets[0].Views!.Single(v => v.Name == front.Name).Annotations!.Notes);

        await Fails(ErrorCodes.InvalidArgument, () => Drw.NoteAddAsync(" ", [10, 10], null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.NoteAddAsync("x", [10], null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.NoteAddAsync("x", [10, 10], 0.1, null, drw));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.NoteAddAsync("x", [10, 10], null, "No Such View", drw));
    }

    // ------------------------------------------------------------------ doc_undo in a drawing

    [Fact]
    public async Task Undo_in_a_drawing_is_refused_and_takes_nothing_back()
    {
        // A section puts a server step on record; without the refusal, EditUndo2 after the note removed the note and
        // doc_undo reported VERIFY_FAILED "Nothing changed" (2023 SP3). Before the section it refused NOT_OWNED, blaming the user.
        var (drw, r) = await ViewsAsync("drw_undo", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        double cx = (b[0] + b[2]) / 2;
        await Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], null, null, drw);
        await Drw.NoteAddAsync("SWMCP UNDO", [100, 50], null, null, drw);
        var before = await Drw.InfoAsync(drw);

        var ex = await Fails(ErrorCodes.NotSupported, () => new FeatureManagementService(S).UndoAsync(drw, 1));
        Assert.Contains("drawings", ex.Message);
        Assert.Contains("drw_info", ex.Hint!);

        var after = await Drw.InfoAsync(drw);
        Assert.Equal(before.ViewCount, after.ViewCount);
        Assert.Equal(before.Sheets[0].Annotations?.Notes ?? 0, after.Sheets[0].Annotations?.Notes ?? 0);
    }

    // ------------------------------------------------------------------ drw_annotation_list, drw_annotation_edit

    [Fact]
    public async Task Annotations_are_listed_moved_retexted_and_deleted()
    {
        var (drw, r) = await ViewsAsync("drw_ann_edit", ["front"]);
        var front = r.Views[0];
        var width = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 30, 20] }, null, "linear", null, drw);
        var height = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [50, 0, 20] }, null, "vertical", null, drw);
        var sheetNote = await Drw.NoteAddAsync("SWMCP SHEET NOTE", [60, 40], null, null, drw);
        var viewNote = await Drw.NoteAddAsync("SWMCP VIEW NOTE", [front.CenterMm![0], front.BoundsMm![1] - 8], null, front.Name, drw);
        string sheet = (await Drw.InfoAsync(drw)).Sheets[0].Name;

        // The list holds both dimensions under the names drw_dimension_add returned, and both notes under drw_note_add's.
        var list = await Drw.AnnotationListAsync(null, null, drw);
        var w = Assert.Single(list.Annotations, a => a.Name == width.Dimension);
        Assert.Equal("dimension", w.Kind);
        Assert.Equal(front.Name, w.View);
        Assert.Equal(100, w.Value!.Value, 1e-6);
        Assert.Equal("mm", w.Unit);
        Assert.Contains(list.Annotations, a => a.Name == height.Dimension && Math.Abs(a.Value!.Value - 60) < 1e-6);
        var sn = Assert.Single(list.Annotations, a => a.Name == sheetNote.Note);
        Assert.Equal(("note", "SWMCP SHEET NOTE", sheet), (sn.Kind, sn.Text, sn.View));
        Assert.Equal(60, sn.AtMm![0], 0.01);
        var vn = Assert.Single(list.Annotations, a => a.Name == viewNote.Note);
        Assert.Equal(front.Name, vn.View);
        Assert.Equal(2, (await Drw.AnnotationListAsync(front.Name, "dimension", drw)).Count);
        // The ISO A3 format's own notes (zone letters, title block) are left out, and listed marked on request; drw_info
        // counts the sheet's notes the same way.
        Assert.DoesNotContain(list.Annotations, a => a.Format == true);
        Assert.Equal(list.Annotations.Count(a => a.View == sheet && a.Kind == "note"), (await Drw.InfoAsync(drw)).Sheets[0].Annotations!.Notes);
        Assert.True(list.FormatNotesSkipped > 20, $"{list.FormatNotesSkipped} format notes skipped");
        var withFormat = await Drw.AnnotationListAsync(null, null, true, drw);
        Assert.Equal(list.Count + list.FormatNotesSkipped!.Value, withFormat.Count);
        var zone = withFormat.Annotations.First(a => a.Format == true);
        var refused = await Fails(ErrorCodes.InvalidArgument, () => Drw.AnnotationEditAsync(zone.Name, "move", [10, 10], null, null, drw));
        Assert.Contains("sheet format", refused.Message);
        Assert.Equal(zone.AtMm, (await Drw.AnnotationListAsync(null, null, true, drw)).Annotations.Single(a => a.Name == zone.Name).AtMm);
        Assert.DoesNotContain((await Drw.AnnotationListAsync(sheet, null, drw)).Annotations, a => a.View == front.Name);

        // Move the width's text and the sheet note; the list reads the new positions.
        double[] to = [front.CenterMm[0] + 15, front.BoundsMm[3] + 12];
        var moved = await Drw.AnnotationEditAsync(width.Dimension, "move", to, null, null, drw);
        Assert.Contains("position read back", moved.Checks!);
        Assert.Equal(to[0], moved.After!.AtMm![0], 0.01);
        Assert.Equal(to[1], moved.After.AtMm[1], 0.01);
        await Drw.AnnotationEditAsync(sheetNote.Note, "move", [80, 45], null, null, drw);
        var again = await Drw.AnnotationListAsync(null, null, drw);
        Assert.Equal(to[1], again.Annotations.Single(a => a.Name == width.Dimension).AtMm![1], 0.01);
        Assert.Equal(80, again.Annotations.Single(a => a.Name == sheetNote.Note).AtMm![0], 0.01);

        // A note's text changes; a dimension's does not. A backslash-n typed as two characters is a line break too (the
        // scenario test of build 230924 got it stored literally, reported "text read back").
        var retext = await Drw.AnnotationEditAsync(viewNote.Note, "text", null, "SWMCP NEW\nSECOND", null, drw);
        Assert.Equal("SWMCP NEW\nSECOND", retext.After!.Text);
        Assert.Contains("text read back", retext.Checks!);
        var typed = await Drw.AnnotationEditAsync(viewNote.Note, "text", null, @"SWMCP TYPED\nLINE", null, drw);
        Assert.Equal("SWMCP TYPED\nLINE", typed.After!.Text);
        var typedNote = await Drw.NoteAddAsync(@"SWMCP ADD\nTYPED", [60, 70], null, null, drw);
        Assert.Contains("text read back", typedNote.Checks!);
        Assert.Equal("SWMCP ADD\nTYPED", typedNote.Text); // what the note holds, not the input as typed
        Assert.Equal("SWMCP ADD\nTYPED", (await Drw.AnnotationListAsync(null, "note", drw)).Annotations.Single(a => a.Name == typedNote.Note).Text);
        // A long text comes back cut in the edit's result and in the list (S22), whole in the list with fullText.
        string longText = string.Join("\n", Enumerable.Range(1, 12).Select(n => $"SWMCP LONG LINE {n}"));
        var lng = await Drw.AnnotationEditAsync(typedNote.Note, "move", [60, 75], null, null, drw);
        var lngText = await Drw.AnnotationEditAsync(typedNote.Note, "text", null, longText, null, drw);
        Assert.Contains("characters)", lngText.After!.Text);
        Assert.True(lngText.After.Text!.Length < 100, lngText.After.Text);
        Assert.Equal(lngText.After.Text, (await Drw.AnnotationListAsync(null, "note", drw)).Annotations.Single(a => a.Name == typedNote.Note).Text);
        Assert.Equal(longText, (await Drw.AnnotationListAsync(null, "note", false, true, drw)).Annotations.Single(a => a.Name == typedNote.Note).Text);
        Assert.Equal(60, lng.After!.AtMm![0], 0.01);

        // Delete one dimension and the sheet note: gone from the list, the counts one fewer each.
        var before = await Drw.InfoAsync(drw);
        var del = await Drw.AnnotationEditAsync(height.Dimension, "delete", null, null, front.Name, drw);
        Assert.Null(del.After);
        Assert.Contains("no longer listed", del.Checks!);
        await Drw.AnnotationEditAsync(sheetNote.Note, "delete", null, null, null, drw);
        var after = await Drw.InfoAsync(drw);
        Assert.Equal(before.Sheets[0].Views![0].Annotations!.Dimensions - 1, after.Sheets[0].Views![0].Annotations!.Dimensions);
        Assert.Equal((before.Sheets[0].Annotations?.Notes ?? 0) - 1, after.Sheets[0].Annotations?.Notes ?? 0);
        var left = await Drw.AnnotationListAsync(null, null, drw);
        Assert.DoesNotContain(left.Annotations, a => a.Name == height.Dimension || a.Name == sheetNote.Note);
        Assert.Contains(left.Annotations, a => a.Name == width.Dimension);
        Assert.Contains(left.Annotations, a => a.Name == viewNote.Note);
    }

    [Fact]
    public async Task Annotation_edits_that_cannot_work_are_refused_and_change_nothing()
    {
        var (drw, r) = await ViewsAsync("drw_ann_bad", ["front"]);
        var front = r.Views[0];
        var width = await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 30, 20] }, null, "linear", null, drw);
        var before = await Drw.AnnotationListAsync(null, null, drw);

        await Fails(ErrorCodes.EntityNotFound, () => Drw.AnnotationEditAsync("RD99@No View", "delete", null, null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.AnnotationEditAsync(width.Dimension, "text", null, "100", null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.AnnotationEditAsync(width.Dimension, "move", null, null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.AnnotationEditAsync(width.Dimension, "delete", [10, 10], null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.AnnotationEditAsync(width.Dimension, "rotate", null, null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.AnnotationListAsync(null, "arrow", drw));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.AnnotationListAsync("No Such View", null, drw));

        var after = await Drw.AnnotationListAsync(null, null, drw);
        Assert.Equal(before.Count, after.Count);
        Assert.Equal(before.Annotations.Single(a => a.Name == width.Dimension).AtMm, after.Annotations.Single(a => a.Name == width.Dimension).AtMm);
    }

    // ------------------------------------------------------------------ drw_view_edit kind=move, drw_view_delete

    [Fact]
    public async Task Views_move_with_their_aligned_children_and_are_deleted()
    {
        var (drw, r) = await ViewsAsync("drw_view_move", ["front"]);
        var front = r.Views[0];
        var left = (await Drw.ProjectedAsync(front.Name, "left", drw)).View;

        // The parent moves where asked, and its projected view follows it.
        double[] to = [front.CenterMm![0] + 20, front.CenterMm[1] - 10];
        var mv = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = front.Name, AtMm = to });
        Assert.Equal(to[0], mv.View.CenterMm![0], 0.01);
        Assert.Equal(to[1], mv.View.CenterMm[1], 0.01);
        Assert.Contains("position read back", mv.Checks!);
        Assert.Equal([left.Name], mv.AlsoMoved);
        var info = await Drw.InfoAsync(drw);
        var leftNow = info.Sheets[0].Views!.Single(v => v.Name == left.Name);
        Assert.Equal(left.CenterMm![1] - 10, leftNow.CenterMm![1], 0.01); // aligned: it keeps level with the front view

        // The projected view keeps level with its parent: a move off that line is put back and refused.
        var stuck = await Fails(ErrorCodes.VerifyFailed, () => Drw.ViewEditAsync(new DrwViewEditRequest
            { Doc = drw, Kind = "move", View = left.Name, AtMm = [leftNow.CenterMm[0] - 5, leftNow.CenterMm[1] + 30] }));
        Assert.Contains(front.Name, stuck.Hint!);
        var leftAfter = (await Drw.InfoAsync(drw)).Sheets[0].Views!.Single(v => v.Name == left.Name);
        Assert.Equal(leftNow.CenterMm, leftAfter.CenterMm);

        // A note in the front view, then delete the front view: it goes with its note; the projected view stays, named.
        await Drw.NoteAddAsync("SWMCP IN FRONT", [to[0], front.BoundsMm![1] - 18], null, front.Name, drw);
        var del = await Drw.ViewDeleteAsync(front.Name, drw);
        Assert.Equal(1, del.Annotations!.Notes);
        Assert.Equal([front.Name], del.Removed);
        Assert.Equal([left.Name], del.ChildrenKept); // SOLIDWORKS keeps a projected view whose parent is deleted
        Assert.Contains(del.Warnings!, w => w.Contains(left.Name) && w.Contains("stays"));
        var views = (await Drw.InfoAsync(drw)).Sheets[0].Views!;
        Assert.DoesNotContain(views, v => v.Name == front.Name);
        Assert.Equal(views.Count, del.ViewCount);
        Assert.DoesNotContain((await Drw.AnnotationListAsync(null, null, drw)).Annotations, a => a.Text == "SWMCP IN FRONT");
    }

    [Fact]
    public async Task A_parent_with_a_section_is_deleted_only_with_its_children()
    {
        // The scenario test of build 230924 deleted a parent and lost its section view with it, unasked.
        var (drw, r) = await ViewsAsync("drw_view_children", ["front"]);
        var front = r.Views[0];
        var b = front.ModelBoxMm!;
        double cx = (b[0] + b[2]) / 2;
        var sec = (await Drw.SectionAsync(front.Name, [cx, b[1] - 10], [cx, b[3] + 10], null, null, drw)).View;
        await Drw.DimensionAddAsync(front.Name, new EntityRef { Type = "edge", At = [0, 30, 20] }, null, "linear", null, drw);

        // The section's label is listed as a view label, not as a note reading " ".
        var label = Assert.Single((await Drw.AnnotationListAsync(sec.Name, null, drw)).Annotations, a => a.Kind == "view_label");
        Assert.Contains("A-A", label.Text);
        Assert.DoesNotContain("label of", label.Text); // its own wording, e.g. "SECTION A-A"

        // drw_info counts it apart, not as a note: the scenario test of build 010708 read notes 1 for each section view
        // while the list held no note there.
        var secCounts = (await Drw.InfoAsync(drw)).Sheets[0].Views!.Single(v => v.Name == sec.Name).Annotations!;
        Assert.Equal(0, secCounts.Notes);
        Assert.Equal(1, secCounts.ViewLabels);

        var ex = await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewDeleteAsync(front.Name, drw));
        Assert.Contains(sec.Name, ex.Message);
        Assert.Contains("withChildren", ex.Hint!);
        Assert.Equal(2, await ViewCountAsync(drw));

        var del = await Drw.ViewDeleteAsync(front.Name, true, drw);
        Assert.Equal(2, del.Removed.Count);
        Assert.Contains(sec.Name, del.Removed);
        Assert.Equal(1, del.Annotations!.Dimensions);
        Assert.Equal(1, del.Annotations.ViewLabels); // the section's label went with it, counted apart from the notes
        Assert.Equal(0, del.Annotations.Notes);
        Assert.DoesNotContain(del.Warnings ?? [], w => w.Contains("also removed"));
        Assert.Equal(0, await ViewCountAsync(drw));
    }

    [Fact]
    public async Task View_moves_and_deletes_that_cannot_work_are_refused()
    {
        var (drw, r) = await ViewsAsync("drw_view_bad", ["front"]);
        var front = r.Views[0];
        string sheet = (await Drw.InfoAsync(drw)).Sheets[0].Name;
        await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = front.Name }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = front.Name, AtMm = [10, 10], DepthMm = 5 }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "break", View = front.Name, AtMm = [10, 10] }));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = "No Such View", AtMm = [10, 10] }));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.ViewDeleteAsync("No Such View", drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewDeleteAsync(" ", drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.ViewDeleteAsync(sheet, drw)); // a sheet, not a view
        var info = await Drw.InfoAsync(drw);
        Assert.Equal(1, info.ViewCount);
        Assert.Equal(front.CenterMm, info.Sheets[0].Views![0].CenterMm);
    }

    // ------------------------------------------------------------------ drw_bom_add

    [Fact]
    public async Task Bom_of_a_part_lists_one_row()
    {
        var (drw, r) = await ViewsAsync("drw_bom", ["front"]);
        var bom = await Drw.BomAddAsync(r.Views[0].Name, null, null, drw);
        Assert.Equal(1, bom.Rows);
        var row = Assert.Single(bom.Items);
        Assert.Contains(row, cell => cell.Contains("drw_bom", StringComparison.OrdinalIgnoreCase)); // the part number is the file name
        Assert.Contains(row, cell => cell.Trim() == "1");                                         // quantity
        Assert.EndsWith(".sldbomtbt", bom.Template, StringComparison.OrdinalIgnoreCase);
        Assert.True(bom.Columns.Count >= 3);
        var info = await Drw.InfoAsync(drw);
        Assert.True(info.Sheets[0].Annotations!.Tables + info.Sheets[0].Views!.Sum(v => v.Annotations!.Tables) >= 1);
    }

    [Fact]
    public async Task Bom_rejects_bad_templates_and_views()
    {
        var (drw, r) = await ViewsAsync("drw_bom_bad", ["front"]);
        await Fails(ErrorCodes.InvalidArgument, () => Drw.BomAddAsync(r.Views[0].Name, null, "bom.txt", drw));
        await Fails(ErrorCodes.IoError, () => Drw.BomAddAsync(r.Views[0].Name, null, Path.Combine(_dir, "missing.sldbomtbt"), drw));
        await Fails(ErrorCodes.EntityNotFound, () => Drw.BomAddAsync("No Such View", null, null, drw));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.BomAddAsync(r.Views[0].Name, [1, 2, 3], null, drw));
    }

    // ------------------------------------------------------------------ drw_center_marks

    [Fact]
    public async Task Center_marks_mark_the_hole_in_the_front_view()
    {
        var (drw, r) = await ViewsAsync("drw_marks", ["front"], hole: true);
        // The new view brings the hole's mark with it (S239): take it off, so that the call has a hole to mark.
        var own = Assert.Single((await Drw.AnnotationListAsync(r.Views[0].Name, "center_mark", drw)).Annotations);
        await Drw.AnnotationEditAsync(own.Name, "delete", null, null, null, drw);
        Assert.Equal(0, (await Drw.InfoAsync(drw)).Sheets[0].Views![0].Annotations!.CenterMarks);

        var cm = await Drw.CenterMarksAsync(null, drw);
        var front = Assert.Single(cm.Views);
        Assert.Equal(r.Views[0].Name, front.View);
        Assert.True(front.Added >= 1, $"no center mark on the Ø20 hole (before {front.Before}, after {front.After})");
        Assert.Null(cm.Hint);
        Assert.Null(cm.AlreadyMarked);
        Assert.Equal(front.After, (await Drw.InfoAsync(drw)).Sheets[0].Views![0].Annotations!.CenterMarks);
    }

    [Fact]
    public async Task Center_marks_without_holes_add_none_and_unknown_views_are_refused()
    {
        var (drw, r) = await ViewsAsync("drw_marks_none", ["front"]);
        var cm = await Drw.CenterMarksAsync([r.Views[0].Name], drw);
        Assert.Equal(0, cm.Added);
        Assert.NotNull(cm.Hint);
        Assert.DoesNotContain(cm.Warnings ?? [], w => w.Contains("restart SOLIDWORKS")); // S262: no face-on circle, nothing to warn of
        await Fails(ErrorCodes.EntityNotFound, () => Drw.CenterMarksAsync(["No Such View"], drw));
    }

    /// <summary>
    /// S239: a second call put a second mark on every hole that already had one, reported ok (the view of ten holes went from
    /// 10 marks to 20). Holes with a mark are skipped and counted in alreadyMarked, so the second call adds 0 and says why.
    /// </summary>
    [Fact]
    public async Task A_second_call_adds_no_second_mark_on_a_marked_hole_and_counts_them()
    {
        var (doc, path) = await BlockAsync("drw_marks_twice");
        var points = new[] { new[] { -30.0, -15, 20 }, new[] { 30.0, -15, 20 }, new[] { -30.0, 15, 20 }, new[] { 30.0, 15, 20 } };
        await new PartFeatureService(S).HoleAsync(new HoleRequest { Doc = doc, Points = [.. points], Type = "drill", DiameterMm = 6, End = "blind", DepthMm = 10 });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        string drw = await DrawingAsync("drw_marks_twice");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views.Single().Name;
        async Task<int> Marks() => (await Drw.InfoAsync(drw)).Sheets[0].Views![0].Annotations!.CenterMarks;

        // The view brought its four marks with it.
        int marked = await Marks();
        Assert.True(marked == 4, $"the new view holds {marked} center marks, one per hole is 4");

        // Each call then, the first as much as the second, adds none and says why.
        for (int call = 1; call <= 2; call++)
        {
            var r = await Drw.CenterMarksAsync([front], drw);
            int after = await Marks();
            Assert.True(r.Added == 0 && after == 4, $"call {call} added {r.Added} marks, {marked} before it and {after} after (alreadyMarked {r.AlreadyMarked?.ToString() ?? "none"})");
            Assert.Equal(4, r.AlreadyMarked);
            Assert.Equal(4, r.Views.Single().AlreadyMarked);
            Assert.NotNull(r.Hint);
            Assert.Contains("already", r.Hint, StringComparison.OrdinalIgnoreCase);
            // S262: four holes marked already are not "no mark there"; the call does not warn of a long session's state.
            Assert.DoesNotContain(r.Warnings ?? [], w => w.Contains("restart SOLIDWORKS"));
        }
    }

    /// <summary>
    /// S262: the warning of a long session's state fired on a view whose every hole was marked, every call, when some holes were
    /// countersunk: the countersink's rim and the bore seen through it were counted as two circles against one mark.
    /// </summary>
    [Fact]
    public async Task Countersunk_and_counterbored_holes_all_marked_give_no_restart_warning()
    {
        var (doc, path) = await BlockAsync("drw_marks_csk");
        var pf = new PartFeatureService(S);
        await pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[-30, -15, 20], [-30, 15, 20]], Type = "countersink", Size = "M4", End = "through_all" });
        await pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[0, 0, 20]], Type = "counterbore", Size = "M4", End = "through_all" });
        await pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[30, 0, 20]], Type = "drill", DiameterMm = 6, End = "through_all" });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        string drw = await DrawingAsync("drw_marks_csk");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views.Single().Name;

        for (int call = 1; call <= 2; call++)
        {
            var r = await Drw.CenterMarksAsync([front], drw);
            var v = r.Views.Single();
            string seen = $"call {call}: added {r.Added}, before {v.Before}, after {v.After}, alreadyMarked {r.AlreadyMarked?.ToString() ?? "none"}; " +
                          $"warnings [{string.Join(" | ", r.Warnings ?? [])}]";
            Assert.True(v.After == 4, seen); // one mark per hole
            Assert.False((r.Warnings ?? []).Any(w => w.Contains("restart SOLIDWORKS")), seen);
        }
    }

    /// <summary>
    /// A 120 (x) × 80 (y) × 60 (z) block (front plane, z from 0 to 60) with a countersunk M4, a counterbored M4 and a Ø6 drilled
    /// hole, all through, along each axis: along z from the front face (at y = 25), along y from the top face (at z = 15), along
    /// x from the right face (at y = -25). No two holes meet, and each standard view sees three of them face-on.
    /// </summary>
    private async Task<string> HolesThreeWaysAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 120, HeightMm = 80 }]);
        var r = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 60 });
        Assert.Equal(576000, r.Verified.VolumeDeltaMm3, 1e-3);
        var pf = new PartFeatureService(S);
        double[][][] at =
        [
            [[-45, 25, 60], [-25, 25, 60], [-5, 25, 60]],  // along z
            [[15, 40, 15], [35, 40, 15], [52, 40, 15]],    // along y
            [[60, -25, 27], [60, -25, 40], [60, -25, 52]], // along x
        ];
        foreach (var p in at)
        {
            await pf.HoleAsync(new HoleRequest { Doc = doc, Points = [p[0]], Type = "countersink", Size = "M4", End = "through_all" });
            await pf.HoleAsync(new HoleRequest { Doc = doc, Points = [p[1]], Type = "counterbore", Size = "M4", End = "through_all" });
            await pf.HoleAsync(new HoleRequest { Doc = doc, Points = [p[2]], Type = "drill", DiameterMm = 6, End = "through_all" });
        }
        var saved = await Docs.SaveAsync(doc, "as", Path.Combine(_dir, name + ".sldprt"), false);
        return saved.SavedTo!;
    }

    /// <summary>
    /// S262: on a top view (up -Z), every hole marked, the call warned "6 hole centre(s) face-on, 6 with no mark" and named a
    /// restart: a mark's ICenterMark.GetPosition was taken for model coordinates, which it is not (it is in the view's own axes,
    /// from the view's centre), and in a front view of a part centred on its origin the two agree. And at 1:2 the S239 match of
    /// marks before and after by their annotation positions missed (they move by up to 0.09 mm), so the call put a second
    /// mark on the countersunk and counterbored holes. Front, top and right views, at 1:1 and 1:2, each called twice.
    /// </summary>
    [Fact]
    public async Task Holes_in_front_top_and_right_views_all_marked_give_no_restart_warning_and_no_second_mark()
    {
        string path = await HolesThreeWaysAsync("drw_marks_3way");
        var problems = new List<string>();
        foreach (var scale in new[] { "1:1", "1:2" })
        {
            string drw = await DrawingAsync("drw_marks_3way");
            var views = (await Drw.ViewsStandardAsync(path, ["front", "top", "right"], scale, drw)).Views.Select(v => v.Name).ToList();
            for (int call = 1; call <= 2; call++)
            {
                var r = await Drw.CenterMarksAsync(views, drw);
                foreach (var v in r.Views.Where(v => v.After != 3 || v.Added != 0))
                    problems.Add($"{scale} call {call} '{v.View}': added {v.Added}, before {v.Before}, after {v.After}, alreadyMarked {v.AlreadyMarked?.ToString() ?? "none"}");
                problems.AddRange((r.Warnings ?? []).Where(w => w.Contains("restart SOLIDWORKS")).Select(w => $"{scale} call {call}: {w}"));
            }
        }
        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    // ------------------------------------------------------------------ drw_annotation_add

    private Task<DrwAnnotationResult> Annotate(string drw, string view, string kind, EntityRef? at, Func<DrwAnnotationRequest, DrwAnnotationRequest>? more = null)
    {
        var q = new DrwAnnotationRequest { Doc = drw, View = view, Kind = kind, At = at };
        return Drw.AnnotationAddAsync(more is null ? q : more(q));
    }

    private static EntityRef Edge(double x, double y, double z) => new() { Type = "edge", At = [x, y, z] };

    [Fact]
    public async Task Datum_surface_finish_and_tolerance_frames_attach_to_model_edges_and_read_back()
    {
        var (drw, r) = await ViewsAsync("drw_gdt", ["front"], hole: true);
        string front = r.Views[0].Name;

        var datum = await Annotate(drw, front, "datum", Edge(0, 30, 20), q => q with { Label = "A" });
        Assert.Equal("A", datum.Text);
        Assert.True(datum.AttachedTo >= 1);
        Assert.Contains(datum.Checks!, c => c.Contains("label 'A' read back", StringComparison.Ordinal));

        var finish = await Annotate(drw, front, "surface_finish", Edge(50, 0, 20), q => q with { Roughness = "1.6", Finish = "machining_required" });
        Assert.Equal("machining_required Ra 1.6", finish.Text);
        Assert.True(finish.AttachedTo >= 1);

        // Position of the Ø20 hole: Ø0.1 at MMC relative to datum A, on the hole's edge on the front face.
        var pos = await Annotate(drw, front, "gtol", Edge(10, 0, 20),
            q => q with { Characteristic = "position", Tolerance = "0.1", Diameter = true, Material = "mmc", Datums = ["A"] });
        Assert.Equal("position Ø0.1 (MMC) | A", pos.Text);
        Assert.True(pos.AttachedTo >= 1);

        // Flatness of the top face's edge: a form tolerance, no datum; placed where asked.
        var flat = await Annotate(drw, front, "gtol", Edge(0, 30, 20), q => q with { Characteristic = "flatness", Tolerance = "0.05", AtMm = [60, 250] });
        Assert.Equal("flatness 0.05", flat.Text);
        Assert.Equal(60, flat.AtMm![0], 1e-3);
        Assert.Equal(250, flat.AtMm![1], 1e-3);
    }

    [Fact]
    public async Task Balloon_on_a_part_view_with_a_bom_shows_item_1()
    {
        var (drw, r) = await ViewsAsync("drw_balloon", ["front"]);
        string front = r.Views[0].Name;
        await Drw.BomAddAsync(front, null, null, drw);
        var b = await Annotate(drw, front, "balloon", Edge(0, 30, 20));
        Assert.Equal("1", b.Text);
        Assert.True(b.AttachedTo >= 1);
    }

    [Fact]
    public async Task Balloons_for_a_whole_assembly_view_number_each_part_once()
    {
        var (_, a) = await BlockAsync("drw_asm_a");
        var (_, b) = await BlockAsync("drw_asm_b", hole: true);
        var asmSvc = new AssemblyService(S);
        var asm = await Docs.NewAsync("assembly", "mmgs", null, $"drw_asm_{Guid.NewGuid().ToString("N")[..6]}");
        string asmDoc = asm.Document.Handle;
        await asmSvc.InsertAsync(new AsmInsertRequest { Doc = asmDoc, Path = a });
        await asmSvc.InsertAsync(new AsmInsertRequest { Doc = asmDoc, Path = b, OriginMm = [150, 0, 0] });
        var saved = await Docs.SaveAsync(asmDoc, "as", Path.Combine(_dir, "drw_asm.sldasm"), false);
        string drw = await DrawingAsync("drw_asm");
        _drawings.Add(asmDoc); // closed after the drawing, before the parts
        var views = await Drw.ViewsStandardAsync(saved.SavedTo!, ["front"], null, drw);
        string front = views.Views[0].Name;
        await Drw.BomAddAsync(front, null, null, drw);
        var r = await Annotate(drw, front, "balloon", null);
        Assert.Equal(2, r.Count);
        Assert.Equal(["1", "2"], r.Text.Split(", ").Order().ToArray());
    }

    // ------------------------------------------------------------------ drw_table_add

    [Fact]
    public async Task Hole_table_lists_the_hole_from_the_lower_left_corner_and_from_a_given_origin()
    {
        var (drw, r) = await ViewsAsync("drw_holes", ["front"], hole: true);
        string front = r.Views[0].Name;
        // Default: the front face (toward the viewer) and its lowest-left vertex (-50, -30): the hole is 50 right, 30 up.
        var t = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole", View = front });
        Assert.Equal(1, t.Rows);
        var row = Assert.Single(t.Items);
        int cx = t.Columns.ToList().FindIndex(c => c.Contains("X", StringComparison.OrdinalIgnoreCase));
        int cy = t.Columns.ToList().FindIndex(c => c.Contains("Y", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(50, double.Parse(row[cx], CultureInfo.InvariantCulture), 0.01);
        Assert.Equal(30, double.Parse(row[cy], CultureInfo.InvariantCulture), 0.01);
        Assert.Contains(t.Checks!, c => c.Contains("X/Y from the origin and size read back", StringComparison.Ordinal));
        Assert.EndsWith(".sldholtbt", t.Template, StringComparison.OrdinalIgnoreCase);
        // From the top-right corner (50, 30) the hole is at (-50, -30).
        var t2 = await Drw.TableAddAsync(new DrwTableRequest
        {
            Doc = drw, Kind = "hole", View = front, Origin = new EntityRef { Type = "vertex", At = [50, 30, 20] }, AtMm = [30, 120],
        });
        var row2 = Assert.Single(t2.Items);
        Assert.Equal(-50, double.Parse(row2[cx], CultureInfo.InvariantCulture), 0.01);
        Assert.Equal(-30, double.Parse(row2[cy], CultureInfo.InvariantCulture), 0.01);
    }

    [Fact]
    public async Task Hole_table_default_face_counts_countersunk_holes_and_names_the_face()
    {
        // S131: a tab with one plain hole was chosen over a floor with six countersunk holes facing the same way.
        // The block's front face (z = 20) is the floor; a 20 x 20 x 5 tab on it (z = 25) has a Ø4.5 drill.
        // Before the fix: the tab chosen, one row.
        var (doc, path) = await BlockAsync("drw_csk");
        await Sk.StartAsync(doc, new EntityRef { Type = "face", At = [40, 20, 20] }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [40, 20, 20], WidthMm = 20, HeightMm = 20 }]);
        var tab = await Fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 });
        Assert.Equal(2000, tab.Verified.VolumeDeltaMm3, 1e-3);
        var pf = new PartFeatureService(S);
        await pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[40, 20, 25]], Type = "drill", DiameterMm = 4.5, End = "blind", DepthMm = 4 });
        await pf.HoleAsync(new HoleRequest
        {
            Doc = doc, Points = [[-35, -15, 20], [-15, -15, 20], [5, -15, 20], [-35, 15, 20], [-15, 15, 20], [5, 15, 20]],
            Type = "countersink", Size = "M4", End = "through_all",
        });
        // And a counterbored one, counted too.
        await pf.HoleAsync(new HoleRequest { Doc = doc, Points = [[25, -15, 20]], Type = "counterbore", Size = "M4", End = "through_all" });
        await Docs.SaveAsync(doc, "inPlace", null, false);
        string drw = await DrawingAsync("drw_csk");
        var front = (await Drw.ViewsStandardAsync(path, ["front"], null, drw)).Views.Single();

        var t = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole", View = front.Name });
        string seen = $"rows [{string.Join(" | ", t.Items.Select(r => string.Join(", ", r)))}]; checks [{string.Join(" | ", t.Checks ?? [])}]";
        Assert.True(t.Rows == 7, seen);
        // The floor's lowest-left vertex (-50, -30) is the origin: the holes sit 15 and 45 up.
        int cy = t.Columns.ToList().FindIndex(c => c.Contains("Y", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(new double[] { 15, 15, 15, 15, 45, 45, 45 }, t.Items.Select(r => Math.Round(double.Parse(r[cy], CultureInfo.InvariantCulture), 2)).Order().ToArray());
        // The result names the face chosen and its hole count.
        var face = Assert.Single(t.Resolved!, r => r.Input.StartsWith("face", StringComparison.Ordinal));
        Assert.StartsWith("F", face.Id);
        Assert.Contains(t.Checks!, c => c.Contains($"face {face.Id}", StringComparison.Ordinal) && c.Contains("7 hole(s)", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_table_over_a_view_gives_its_extent_and_is_warned_and_so_is_a_note_across_it()
    {
        // S106: a table landed over a view with no extent and no warning, and a note added across it read "clear".
        var (drw, r) = await ViewsAsync("drw_table_clash", ["front"], hole: true);
        var front = r.Views[0];
        var b = front.BoundsMm!;
        double[] at = [b[0] + 2, b[3] - 2];
        var t = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole", View = front.Name, AtMm = at });
        Assert.True(t.ExtentMm is not null, $"no extent; warnings: {string.Join(" | ", t.Warnings ?? [])}");
        var e = t.ExtentMm!;
        // A hole table is anchored by its top-left corner.
        Assert.Equal(at[0], e[0], 0.5);
        Assert.Equal(at[1], e[3], 0.5);
        Assert.True(e[2] - e[0] > 20 && e[3] - e[1] > 5, $"extent [{string.Join(", ", e)}]");
        Assert.Contains(t.Warnings ?? [], w => w.StartsWith("The table") && w.Contains($"view '{front.Name}'"));
        Assert.DoesNotContain(t.Checks!, c => c.Contains("clear of the views"));

        // A note across the table: warned of the table, not "clear".
        var note = await Drw.NoteAddAsync("SWMCP ACROSS THE TABLE", [e[0] + 2, e[3] - 1], 3.5, null, drw);
        Assert.Contains(note.Warnings ?? [], w => w.Contains("overlaps") && w.Contains("table '"));
        Assert.DoesNotContain(note.Checks ?? [], c => c.Contains("clear of the border"));

        // The view moved 5 mm, still under the table: warned of it too.
        var moved = await Drw.ViewEditAsync(new DrwViewEditRequest { Doc = drw, Kind = "move", View = front.Name, AtMm = [front.CenterMm![0] + 5, front.CenterMm[1]] });
        Assert.Contains(moved.Warnings ?? [], w => w.Contains($"'{front.Name}' overlaps table '"));
    }

    [Fact]
    public async Task Revision_table_gets_rows_A_B_and_then_C()
    {
        var (drw, _) = await ViewsAsync("drw_revs", ["front"]);
        var t = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "revision", Revisions = ["First release", "Hole added"] });
        Assert.Equal(2, t.Rows);
        Assert.Equal("B", t.CurrentRevision);
        int desc = t.Columns.ToList().FindIndex(c => c.Contains("DESCRIPTION", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(t.Items, row => row[desc] == "First release");
        Assert.Contains(t.Items, row => row[desc] == "Hole added");
        var t2 = await Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "revision", Revisions = ["Material changed"] });
        Assert.Equal(3, t2.Rows);
        Assert.Equal("C", t2.CurrentRevision);
        Assert.Contains(t2.Checks!, c => c.Contains("added to the sheet's revision table", StringComparison.Ordinal));
        // S106: anchored by its top-right corner; the row added makes it taller downward.
        var e = t.ExtentMm!;
        Assert.Equal(t.AtMm![0], e[2], 0.5);
        Assert.Equal(t.AtMm[1], e[3], 0.5);
        var e2 = t2.ExtentMm!;
        Assert.Equal(e[3], e2[3], 0.5);
        Assert.True(e2[1] < e[1] - 1, $"extent before [{string.Join(", ", e)}], after [{string.Join(", ", e2)}]");
    }

    [Fact]
    public async Task Tables_that_cant_work_are_refused()
    {
        var (drw, r) = await ViewsAsync("drw_tables_bad", ["front"]);
        string front = r.Views[0].Name;
        await Fails(ErrorCodes.InvalidArgument, () => Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "weld" }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole" }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "revision" }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "revision", Revisions = [" "] }));
        await Fails(ErrorCodes.InvalidArgument, () => Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole", View = front, Template = "x.sldbomtbt" }));
        // The block without a hole: nothing to list.
        await Fails(ErrorCodes.InvalidArgument, () => Drw.TableAddAsync(new DrwTableRequest { Doc = drw, Kind = "hole", View = front }));
        Assert.Equal(0, (await Drw.InfoAsync(drw)).Sheets[0].Views!.Sum(v => v.Annotations!.Tables));
    }

    [Fact]
    public async Task Annotations_that_cant_work_are_refused()
    {
        var (drw, r) = await ViewsAsync("drw_gdt_bad", ["front"]);
        string front = r.Views[0].Name;
        var edge = Edge(0, 30, 20);
        await Fails(ErrorCodes.InvalidArgument, () => Annotate(drw, front, "glue", edge));
        await Fails(ErrorCodes.InvalidArgument, () => Annotate(drw, front, "datum", null));
        await Fails(ErrorCodes.InvalidArgument, () => Annotate(drw, front, "datum", edge, q => q with { Label = "I" }));
        await Fails(ErrorCodes.InvalidArgument, () => Annotate(drw, front, "datum", edge, q => q with { Roughness = "1.6" }));
        await Fails(ErrorCodes.InvalidArgument, () => Annotate(drw, front, "gtol", edge, q => q with { Characteristic = "perpendicularity", Tolerance = "0.1" }));
        await Fails(ErrorCodes.InvalidArgument, () => Annotate(drw, front, "gtol", edge, q => q with { Characteristic = "flatness", Tolerance = "0.1", Datums = ["A"] }));
        await Fails(ErrorCodes.InvalidArgument, () => Annotate(drw, front, "gtol", edge, q => q with { Characteristic = "flatness", Tolerance = "-1" }));
        await Fails(ErrorCodes.InvalidArgument, () => Annotate(drw, front, "gtol", edge, q => q with { Characteristic = "wobble", Tolerance = "0.1" }));
        await Fails(ErrorCodes.EntityNotFound, () => Annotate(drw, "No Such View", "datum", edge));
    }
}
