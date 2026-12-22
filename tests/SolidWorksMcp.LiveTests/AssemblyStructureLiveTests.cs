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
        Assert.Equal([n[0], n[1]], f.Moved);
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
            Assert.Equal(i * 40, all.Single(c => c.Name == $"{f.Subassembly}/{f.Moved[i - 1]}").OriginMm![0], 3);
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
