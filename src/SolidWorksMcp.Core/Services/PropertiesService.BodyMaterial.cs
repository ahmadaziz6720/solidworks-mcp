using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Prefs;

namespace SolidWorksMcp.Core.Services;

/// <summary>One body material_set gave a material of its own, or the part's back.</summary>
public sealed class BodyMaterialRow
{
    public required string Body { get; init; }
    /// <summary>Its own material before (null = none: it had the part's).</summary>
    public string? Previous { get; init; }
    public double? MassKg { get; init; }
    public double? DensityKgM3 { get; init; }
    /// <summary>The appearance on the body itself now (null = it shows the part's).</summary>
    public string? Appearance { get; init; }
    public int[]? ColorRgb { get; init; }
}

public sealed partial class PropertiesService
{
    /// <summary>
    /// S341: a material on bodies of the part. IBody2.SetMaterialProperty answers "no error" and applies nothing on 2023
    /// SP3, so it is done as the user does it: with the body selected, IPartDoc.SetMaterialPropertyName2 gives the material
    /// to that body (S330), in the configuration named; an empty name takes it off again. A body's material reads in the
    /// active configuration only, whatever name is asked, so another configuration is activated for the call.
    /// </summary>
    private MaterialSetResult SetBodyMaterials(SwContext ctx, string want, string? database, string? configuration, IReadOnlyList<EntityRef> refs)
    {
        var d = ctx.Doc;
        var part = ctx.Part();
        ctx.CheckUserCommand(); // the selection would land in the user's command
        NoOpenSketch(ctx, d, "material_set with 'bodies'");
        string start = ActiveConfig(d);
        string cfg = ConfigArg(d, configuration, "configuration") is { Length: > 0 } named ? named : start;

        var cat = LoadCatalog(ctx);
        MaterialCatalog.Entry? entry = null;
        if (want.Length > 0)
        {
            if (cat.Materials.Count > 0) entry = PickMaterial(cat, want, database);
            else ctx.Warn("No material database could be read, so the name was not checked in advance (the read-back still is).");
        }
        string material = entry?.Name ?? want;
        string db = want.Length == 0 ? ""
            : entry?.Database ?? MaterialCatalog.ApiName(string.IsNullOrWhiteSpace(database) ? MaterialCatalog.DefaultDatabase : database.Trim());

        using var prefs = ctx.SystemPrefs();
        prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false); // no modal What's Wrong box
        try
        {
            Activate(d, cfg);
            return SetBodyMaterials(ctx, d, part, cfg, cat, entry, material, db, refs, switched: cfg != start);
        }
        finally { Activate(d, start); }
    }

    private static MaterialSetResult SetBodyMaterials(SwContext ctx, IModelDoc2 d, IPartDoc part, string cfg, MaterialCatalog.Catalog cat,
        MaterialCatalog.Entry? entry, string material, string db, IReadOnlyList<EntityRef> refs, bool switched)
    {
        var targets = BodyKit.ResolveBodies(ctx, d, refs, "bodies", BodyKind.Solid);
        var names = targets.Select(t => ((IBody2)t.Obj).Name ?? "").ToList();
        var was = OwnMaterials(part);
        string partMaterial = part.GetMaterialPropertyName2(cfg, out string partDb) ?? "";
        var looksBefore = RenderMaterials.Read(d);
        bool clear = material.Length == 0;
        // What the bodies have after the call: their own, or the part's again.
        string has = clear ? partMaterial : material;
        double? expect = clear ? DensityOf(cat, partMaterial, partDb) : entry?.DensityKgM3;
        var checks = new List<string>();
        var masses = new List<(double Mass, double Density)>();
        bool matches;

        // The bodies are taken by name again: a rebuild can leave the earlier objects without theirs.
        IBody2 Body(string name) => part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false).FirstOrDefault(b => b.Name == name)
            ?? throw new SwException(ErrorCodes.VerifyFailed, $"Body '{name}' is gone after its material was set.", "Look at body_list.");

        string PutBack()
        {
            foreach (string n in names.Where(n => OwnMaterials(part).GetValueOrDefault(n) != was[n]))
                SetBodyMaterialName(d, part, n, cfg, was[n].Database, was[n].Name);
            d.EditRebuild3();
            var now = OwnMaterials(part);
            var stuck = names.Where(n => now.GetValueOrDefault(n).Name != was[n].Name).ToList();
            return stuck.Count == 0 ? " Rolled back." : $" Could not roll back {string.Join(", ", stuck.Select(n => $"'{n}'"))}.";
        }

        var cure = new NumberCure(ctx);
    Apply: // once more only, where the number reading was put back (S337)
        try { foreach (string n in names) SetBodyMaterialName(d, part, n, cfg, db, material); }
        catch (SwException e) when (e.Code == ErrorCodes.FeatureFailed) // one that can't be selected: the others go back
        {
            throw new SwException(e.Code, e.Message + PutBack(), "Show the body if it is hidden, or set it in the window.");
        }
        // The part's mass keeps a material taken off a body until a rebuild, which drops the user's selection.
        if (clear || switched) d.EditRebuild3();
        ctx.NoUndoStep(); // each body is an undo step of its own, and its appearance is none
        var own = OwnMaterials(part);
        var missed = names.Where(n => own.GetValueOrDefault(n).Name != material).ToList();
        if (missed.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed,
                (clear ? "SOLIDWORKS did not take the material off " : $"SOLIDWORKS did not apply '{material}' from '{db}' to ") +
                $"{string.Join(", ", missed.Select(n => $"'{n}' (it reads '{(own.GetValueOrDefault(n).Name is { Length: > 0 } x ? x : "(none)")}')"))}.{PutBack()}",
                "Check the name and database with material_list, or set it in the window (right-click the body > Material).");
        string partNow = part.GetMaterialPropertyName2(cfg, out _) ?? "";
        var others = was.Where(x => !names.Contains(x.Key) && own.GetValueOrDefault(x.Key).Name != x.Value.Name).Select(x => $"'{x.Key}'").ToList();
        if (partNow != partMaterial || others.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed,
                $"More than the bodies named changed: {(partNow != partMaterial ? $"the part reads '{partNow}', not '{partMaterial}'" : $"{string.Join(", ", others)} too")}.{PutBack()}");

        masses.Clear();
        matches = true;
        foreach (string n in names)
        {
            var m = OnBody(d, null, () => MeasureService.MassOfOne(d, Body(n)));
            masses.Add(m);
            if (expect is not (double e and > 0)) continue;
            var judged = MaterialDensity.Judge(has, m.Density, e, false, d.MassProps() is { } mp && MassOverridden(mp));
            if (judged.Verdict == DensityVerdict.Matches) continue;
            if (!clear && cure.Try(d)) goto Apply;
            matches = false;
            // A body back on the part's material shows what the part's is worth: nothing this call could mend.
            if (clear || judged.Verdict == DensityVerdict.Warn) ctx.Warn($"Body '{n}': {judged.Text}");
            else throw new SwException(ErrorCodes.VerifyFailed, $"Body '{n}': {judged.Text}{PutBack()}", judged.Hint);
        }

        checks.Add(clear
            ? $"no material of its own on {names.Count} bod(ies): " + (partMaterial.Length > 0 ? $"the part's, '{partMaterial}', applies" : "the part has none either")
            : $"material reads back '{material}' on {names.Count} bod(ies)");
        checks.Add($"the part ({(partMaterial.Length > 0 ? $"'{partMaterial}'" : "no material")}) and its other bodies keep theirs");
        if (expect is null) { if (has.Length > 0) checks.Add("density not checked (the database gives none)"); }
        else if (matches) checks.Add($"the density of each matches the database ({F(expect.Value)} kg/m³)");
        if (cure.Note is { } note) checks.Add($"{note}; the material was applied again after that");
        int configurations = ConfigNames(d).Length;
        if (configurations > 1)
            checks.Add($"set in '{cfg}' only: in the other {configurations - 1} configuration(s) the bodies keep their material, though they can show this one's " +
                       "appearance (a display state they share)");
        if (has.Length > 0) CheckCutList(ctx, d, names, has, checks);

        var looks = ShowBodyMaterials(ctx, d, part, cat, names, was, clear ? null : AppearanceFile(ctx, cat, material, db), material, looksBefore);
        bool unchanged = names.All(n => was[n].Name == material && (clear || MaterialCatalog.SameDatabase(was[n].Database, db)) &&
            OnBodyItself(looksBefore, n) is var x && OnBodyItself(looks, n) is var y && x?.Name == y?.Name && (x is null || x.Rgb.SequenceEqual(y!.Rgb)));
        if (unchanged) checks.Add("they had it already: nothing changed");

        return new MaterialSetResult
        {
            Doc = ctx.Title(d),
            Material = has.Length == 0 ? null : has,
            Database = clear ? (string.IsNullOrEmpty(partDb) ? null : partDb) : db,
            Classification = entry?.Classification is { Length: > 0 } c ? c : null,
            Configuration = cfg,
            PartMaterial = partMaterial.Length == 0 ? null : partMaterial,
            DatabaseDensityKgM3 = expect,
            MassKg = d.MassProps() is { } whole ? Units.R(whole.Mass) : null,
            Unchanged = unchanged ? true : null,
            Bodies = [.. names.Select((n, i) => new BodyMaterialRow
            {
                Body = n,
                Previous = was[n].Name.Length == 0 ? null : was[n].Name,
                MassKg = Units.R(masses[i].Mass),
                DensityKgM3 = Math.Round(masses[i].Density, 3),
                Appearance = OnBodyItself(looks, n)?.Name,
                ColorRgb = OnBodyItself(looks, n)?.Rgb,
            })],
            Checks = checks,
        };
    }

    /// <summary>The material each solid body has of its own in the active configuration, by the body's name; "" for the part's.</summary>
    internal static Dictionary<string, (string Name, string Database)> OwnMaterials(IPartDoc part)
    {
        var map = new Dictionary<string, (string, string)>(StringComparer.Ordinal);
        foreach (var b in part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false))
            map[b.Name ?? ""] = (b.GetMaterialPropertyName("", out string db) ?? "", db ?? "");
        return map;
    }

    /// <summary>
    /// S330's rule of a part's material_set, said: the bodies with another material of their own, which keep it. Null when
    /// there are none, or they can't be read.
    /// </summary>
    private static string? KeepTheirOwn(IPartDoc part, string name)
    {
        try
        {
            var own = OwnMaterials(part).Where(x => x.Value.Name.Length > 0 && x.Value.Name != name).ToList();
            return own.Count == 0 ? null
                : $"{own.Count} bod(ies) keep a material of their own: {Named(own)}. material_set with name \"\" and those 'bodies' gives them the part's.";
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    private static string Named(IReadOnlyList<KeyValuePair<string, (string Name, string Database)>> own) =>
        string.Join(", ", own.Take(5).Select(x => $"'{x.Key}' ({x.Value.Name})")) + (own.Count > 5 ? ", …" : "");

    /// <summary>S346: the bodies with a material of their own, named; null when there are none, or they can't be read.</summary>
    internal static string? BodiesOfTheirOwn(IPartDoc part)
    {
        try
        {
            var own = OwnMaterials(part).Where(x => x.Value.Name.Length > 0).ToList();
            return own.Count == 0 ? null : $"bodies with a material of their own: {Named(own)}";
        }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return null; }
    }

    private static void SetBodyMaterialName(IModelDoc2 d, IPartDoc part, string body, string cfg, string db, string name) =>
        OnBody(d, part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false).First(b => b.Name == body), () => { part.SetMaterialPropertyName2(cfg, db, name); return true; });

    /// <summary>
    /// Runs <paramref name="work"/> with that one body selected (null: nothing), the user's selection set aside for it. Without
    /// the body selected the part itself would get the material, so that is checked first.
    /// </summary>
    private static T OnBody<T>(IModelDoc2 d, IBody2? body, Func<T> work)
    {
        var sel = d.Sel();
        bool suspended = sel.SuspendSelection();
        try
        {
            d.ClearSelection2(true);
            if (body is not null)
            {
                body.Select2(false, null);
                if (sel.GetSelectedObjectCount2(-1) != 1 || sel.GetSelectedObjectType3(1, -1) != (int)swSelectType_e.swSelSOLIDBODIES)
                    throw new SwException(ErrorCodes.FeatureFailed, $"Could not select body '{body.Name}', so its material was not set.");
            }
            return work();
        }
        finally
        {
            d.ClearSelection2(true);
            if (suspended) sel.ResumeSelectionList();
        }
    }

    /// <summary>The database density of a material a part or body names; null when it can't be told.</summary>
    private static double? DensityOf(MaterialCatalog.Catalog cat, string name, string? database)
    {
        if (name.Length == 0) return null;
        var hits = cat.Materials.Where(m => m.Name == name && m.DensityKgM3 is > 0).ToList();
        return (hits.FirstOrDefault(m => !string.IsNullOrEmpty(database) && MaterialCatalog.SameDatabase(database, m.Database)) ??
                (hits.Count == 1 ? hits[0] : null))?.DensityKgM3;
    }

    /// <summary>The MATERIAL of the cut-list items that hold the bodies: SOLIDWORKS regroups and fills them by itself, unless its update is off.</summary>
    private static void CheckCutList(SwContext ctx, IModelDoc2 d, List<string> bodies, string material, List<string> checks)
    {
        var items = CutListService.Materials(d).Where(i => i.Bodies.Any(bodies.Contains)).ToList();
        if (items.Count == 0) return;
        var behind = items.Where(i => i.Material != material).ToList();
        if (behind.Count == 0) checks.Add($"the cut list's MATERIAL follows on {items.Count} item(s)");
        else
            ctx.Warn($"The cut list does not follow: {string.Join("; ", behind.Take(4).Select(i => $"'{i.Item}' has MATERIAL '{i.Material}'"))}. " +
                     "model_cut_list {update:true} refreshes it.");
    }

    /// <summary>The appearance on the body itself, not on the part or on its faces.</summary>
    private static RenderMaterials.Item? OnBodyItself(IEnumerable<RenderMaterials.Item> looks, string body) =>
        looks.FirstOrDefault(x => x.Entities.Any(e => e is IBody2 b && b.Name == body));

    /// <summary>
    /// S335's rule on a body: it shows its material's appearance. SOLIDWORKS gives it that one's in the color of the part's
    /// material, over a color the user had set on the body, and takes it off with the material.
    /// </summary>
    private static List<RenderMaterials.Item> ShowBodyMaterials(SwContext ctx, IModelDoc2 d, IPartDoc part, MaterialCatalog.Catalog cat, List<string> bodies,
        Dictionary<string, (string Name, string Database)> was, string? file, string material, List<RenderMaterials.Item> before)
    {
        var now = RenderMaterials.Read(d);
        if (!AppliesMaterialAppearance(part)) return now;
        if (file is not null)
        {
            var wrong = bodies.Where(n => OnBodyItself(now, n) is not { } x || !LooksLike(x, file)).ToList();
            foreach (var b in part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false).Where(b => wrong.Contains(b.Name)))
                RenderMaterials.Apply(d, b, file);
            if (wrong.Count > 0)
            {
                d.GraphicsRedraw2();
                now = RenderMaterials.Read(d);
                wrong = [.. wrong.Where(n => OnBodyItself(now, n) is not { } x || !LooksLike(x, file))];
                if (wrong.Count > 0)
                    ctx.Warn($"{string.Join(", ", wrong.Select(n => $"'{n}'"))} do(es) not show the appearance of '{material}': SOLIDWORKS did not apply it.");
            }
        }
        foreach (string n in bodies)
        {
            if (OnBodyItself(before, n) is { } had && OnBodyItself(now, n)?.Id != had.Id &&
                !(was[n].Name.Length > 0 && AppearanceFile(ctx, cat, was[n].Name, was[n].Database) is { } of && CameWith(had, of)))
                ctx.Warn($"The appearance set on body '{n}', '{had.Name}' [{string.Join(", ", had.Rgb)}], is gone: SOLIDWORKS puts the material's in its place (appearance_set sets it again).");
            if (now.Any(x => x.Entities.Any(e => e is IFace2 f && f.Body()?.Name == n)))
                ctx.Warn($"Colors set on faces of '{n}' hide its material's appearance: appearance_set {{clear:true, target}} removes them.");
        }
        return now;
    }
}
