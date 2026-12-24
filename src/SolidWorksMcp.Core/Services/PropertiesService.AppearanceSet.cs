using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;

namespace SolidWorksMcp.Core.Services;

public sealed class AppearanceSetResult : ToolResult
{
    /// <summary>"part", or the body, face or component; with several, how many.</summary>
    public required string Target { get; init; }
    /// <summary>What the target (each of them) shows now.</summary>
    public required AppearanceRow Appearance { get; init; }
    /// <summary>The appearance before the call (null when the target had none of its own).</summary>
    public AppearanceRow? Previous { get; init; }
    /// <summary>With several targets: each with what it had before.</summary>
    public IReadOnlyList<AppearanceTarget>? Targets { get; init; }
    public IReadOnlyList<string>? Checks { get; init; }
    public ResolvedInfo? Resolved { get; init; }
}

public sealed class AppearanceTarget
{
    public required string Target { get; init; }
    public AppearanceRow? Previous { get; init; }
}

public sealed class AppearanceListResult : ToolResult
{
    /// <summary>One row per look: the same appearance, color and transparency.</summary>
    public required IReadOnlyList<AppearanceListRow> Appearances { get; init; }
    /// <summary>Display state the rows are of (the active configuration's).</summary>
    public string? DisplayState { get; init; }
    public string? Note { get; init; }
}

public sealed class AppearanceListRow
{
    /// <summary>The library appearance's name; "color" for a plain color.</summary>
    public required string Name { get; init; }
    public required int[] ColorRgb { get; init; }
    public double Transparency { get; init; }
    /// <summary>What it is on: "the part", "body 'X'", "2 faces of 'X'", "feature 'Y'", "component 'Z-1'"; in an assembly "… of part.sldprt".</summary>
    public required IReadOnlyList<string> On { get; init; }
    /// <summary>How many more it is on than named.</summary>
    public int? More { get; init; }
}

public sealed partial class PropertiesService
{
    // ------------------------------------------------------------------ appearance_set

    /// <summary>
    /// A color, a library appearance, or one in a color of its own (S340), on the part, bodies and faces, or an assembly's components.
    /// A library appearance is one render material on all targets, in every display state.
    /// </summary>
    public Task<AppearanceSetResult> AppearanceSetAsync(string? doc, int[]? colorRgb, double? transparency = null, EntityRef? target = null,
        string? appearance = null, IReadOnlyList<EntityRef>? targets = null, CancellationToken ct = default) =>
        session.RunAsync("appearance_set", ctx =>
        {
            int[]? rgb = appearance is null || colorRgb is not null ? Appearance.Rgb(colorRgb) : null;
            if (transparency is double t && (!double.IsFinite(t) || t < 0 || t > 1))
                throw SwException.InvalidArgument($"'transparency' must be between 0 (opaque) and 1 (clear) (got {F(t)}).");
            if (target is not null && targets is not null)
                throw SwException.InvalidArgument("Pass 'target' or 'targets', not both.");
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            string? file = appearance is null ? null : LibraryFile(ctx, appearance);
            var on = AppearanceTargets(ctx, d, target, targets);
            if (rgb is not null && rgb.All(c => c <= 1) && rgb.Any(c => c == 1))
                ctx.Warn($"colorRgb is 0-255, so [{string.Join(", ", rgb)}] is almost black; multiply 0-1 values by 255 (red is [255, 0, 0]).");

            var rows = RenderMaterials.Read(d);
            foreach (var x in on)
            {
                x.Before = Appearance.Read(d, x.Obj);
                x.Library = Appearance.Valid(x.Before) ? LibraryOn(rows, x.Obj) : null;
            }
            var shownBefore = RenderMaterials.ReadShown(d);
            var checks = new List<string>();
            var now = file is null ? SetColor(ctx, d, on, rgb!, transparency, checks) : SetLibrary(d, on, file, rgb, transparency, checks);
            if (on is [{ Obj: null }] && rows.SelectMany(x => x.Entities).Count(e => e is not IModelDoc2) is > 0 and var over)
                ctx.Warn($"{over} bodies, features or faces have appearances of their own, which hide the part's (appearance_list).");
            ctx.NoUndoStep(); // S79 (b): an appearance is no SOLIDWORKS undo step
            return new AppearanceSetResult
            {
                Doc = ctx.Title(d),
                Target = on.Count == 1 ? on[0].Label : $"{on.Count} targets",
                Appearance = now,
                Previous = on.Count == 1 ? Look(shownBefore, on[0].Obj, on[0].Before, on[0].Library?.Library) : null,
                Targets = on.Count == 1 ? null : [.. on.Select(x => new AppearanceTarget { Target = x.Label, Previous = Look(shownBefore, x.Obj, x.Before, x.Library?.Library) })],
                Checks = checks.Count == 0 ? null : checks,
                Resolved = on.Count == 1 ? on[0].Ref?.Info("target") : null,
            };
        }, RunOptions.Write(doc), ct);

    private sealed class AppearanceOn(object? obj, string label, Resolved? resolved)
    {
        /// <summary>The body, face or component; null for the whole part.</summary>
        public object? Obj { get; } = obj;
        public string Label { get; } = label;
        public Resolved? Ref { get; } = resolved;
        public double[] Before { get; set; } = [];
        /// <summary>The library appearance it had.</summary>
        public RenderMaterials.Item? Library { get; set; }
        public bool Applied { get; set; }
    }

    private static List<AppearanceOn> AppearanceTargets(SwContext ctx, IModelDoc2 d, EntityRef? target, IReadOnlyList<EntityRef>? targets)
    {
        bool assembly = d is IAssemblyDoc;
        EntityKind[] kinds = assembly ? [EntityKind.Component] : [EntityKind.Body, EntityKind.Face];
        if (targets is not null)
            return [.. EntityResolver.ResolveAll(ctx, d, targets.Select(x => assembly ? x : BodyByName(x)), "targets", kinds)
                .Select(r => new AppearanceOn(r.Obj, r.Label, r))];
        if (target is not null)
        {
            var r = EntityResolver.Resolve(ctx, d, assembly ? target : BodyByName(target), "target", kinds);
            return [new(r.Obj, r.Label, r)];
        }
        if (assembly)
            throw SwException.InvalidArgument("In an assembly an appearance goes on components: pass 'target' or 'targets'.",
                "{name:\"<component>\"} from asm_component_list, or the part itself as 'doc'.");
        return [new(null, "part", null)];
    }

    /// <summary>The same body, face or component; null stands for the document.</summary>
    private static bool SameTarget(object? target, object entity) => (target, entity) switch
    {
        (null, IModelDoc2) => true,
        (IComponent2 a, IComponent2 b) => a.Name2 == b.Name2,
        (IBody2 a, IBody2 b) => SameBody(a, b),
        (IFace2 a, IFace2 b) => a.IsSame(b),
        _ => false,
    };

    private static RenderMaterials.Item? LibraryOn(List<RenderMaterials.Item> rows, object? target) =>
        rows.FirstOrDefault(x => x.Library is not null && x.Entities.Any(e => SameTarget(target, e)));

    private static AppearanceRow SetColor(SwContext ctx, IModelDoc2 d, List<AppearanceOn> on, int[] rgb, double? transparency, List<string> checks)
    {
        // A target without an appearance of its own starts from the part's lighting values (a component from its part's).
        double[] doc = Appearance.Read(d, null);
        var set = on.Select(x =>
        {
            double[] basis = Appearance.Valid(x.Before) || x.Obj is null ? x.Before
                : x.Obj is IComponent2 c ? ComArgs.Doubles((object?)c.GetModelMaterialPropertyValues("")) : doc;
            return (On: x, Values: Appearance.Compose(basis, rgb, transparency));
        }).ToList();
        // The part's library appearance takes the color. Written so on a body it is replaced by a plain color, and on a face that
        // shares it with others the list loses it: there the appearance is applied again, in the color.
        foreach (var x in on.Where(x => x.Obj is not null && x.Library is not null))
        {
            string? file = File.Exists(x.Library!.File) ? x.Library.File : LibraryFileOrNull(ctx, x.Library.Name);
            x.Applied = file is not null && RenderMaterials.Apply(d, [x.Obj!], file, rgb, transparency ?? x.Library.Transparency).Applied;
        }
        foreach (var (x, values) in set.Where(s => !s.On.Applied)) Appearance.Write(d, x.Obj, values);
        d.GraphicsRedraw2();
        var bad = set.Where(s => !Appearance.Matches(Appearance.Read(d, s.On.Obj), s.Values)).ToList();
        if (bad.Count > 0)
        {
            var (first, values) = bad[0];
            double[] got = Appearance.Read(d, first.Obj);
            var had = bad.Where(b => Appearance.Valid(b.On.Before) && !b.On.Applied).ToList();
            int restored = 0;
            foreach (var (x, _) in had)
            {
                Appearance.Write(d, x.Obj, x.Before);
                if (Appearance.Matches(Appearance.Read(d, x.Obj), x.Before)) restored++;
            }
            d.GraphicsRedraw2();
            throw new SwException(ErrorCodes.VerifyFailed,
                $"The appearance of {first.Label} reads [{string.Join(", ", got.Select(F))}] after setting [{string.Join(", ", values.Select(F))}]." +
                (had.Count == 0 ? "" : restored == had.Count ? " The previous appearance was restored." : " The previous appearance could not be restored.") +
                (on.Count > 1 ? $" {on.Count - bad.Count} of {on.Count} targets have the color." : ""),
                first.Obj is null ? "A body or face appearance may override the part color; target it directly." : "Try the whole part (omit 'target').");
        }

        var finished = on.Where(x => x.Library is not null).ToList();
        var rows = finished.Count > 0 ? RenderMaterials.Read(d) : [];
        var kept = finished.Select(x => LibraryOn(rows, x.Obj)?.Library).ToList();
        var lost = finished.Where((_, i) => kept[i] is null).ToList();
        var names = kept.OfType<string>().Distinct().ToList();
        if (names.Count > 0) checks.Add($"the finish of {string.Join(", ", names.Select(n => $"'{n}'"))} is kept, in the new color");
        if (lost.Count > 0)
            ctx.Warn($"A plain color replaced '{lost[0].Library!.Library}' on {lost[0].Label}{(lost.Count > 1 ? $" and {lost.Count - 1} more" : "")}.");
        return Look(RenderMaterials.ReadShown(d), on[0].Obj, Appearance.Read(d, on[0].Obj),
            names.Count == 1 && lost.Count == 0 && finished.Count == on.Count ? names[0] : null)!;
    }

    private static AppearanceRow SetLibrary(IModelDoc2 d, List<AppearanceOn> on, string file, int[]? rgb, double? transparency, List<string> checks)
    {
        string name = Path.GetFileNameWithoutExtension(file);
        var (applied, mended) = RenderMaterials.Apply(d, [.. on.Select(x => x.Obj ?? d)], file, rgb, transparency);
        d.GraphicsRedraw2();
        // Read back: the file on each target, and the color and transparency where they were asked for.
        var rows = RenderMaterials.Read(d).Where(x => SameFile(x, file) &&
            (rgb is null || x.Rgb2.Zip(rgb).All(c => Math.Abs(c.First - c.Second) <= 1)) &&
            (transparency is not double t || Math.Abs(x.Transparency - t) <= 2e-3)).ToList();
        var left = on.ToList();
        foreach (var e in rows.SelectMany(x => x.Entities))
            if (left.FindIndex(x => SameTarget(x.Obj, e)) is >= 0 and var at) left.RemoveAt(at);
        if (left.Count > 0)
            throw new SwException(ErrorCodes.VerifyFailed,
                $"SOLIDWORKS did not put '{name}' on {string.Join(", ", left.Take(6).Select(x => x.Label))}{(left.Count > 6 ? $" and {left.Count - 6} more" : "")}" +
                $"{(applied ? "" : " (it refused the appearance)")}; {on.Count - left.Count} of {on.Count} targets have it.",
                "appearance_list shows what each has.");
        if (mended) checks.Add(MendedNote);
        checks.Add($"'{name}' reads back on {(on.Count == 1 ? on[0].Label : $"all {on.Count} targets")}");
        return new AppearanceRow { ColorRgb = rows[0].Rgb, Transparency = Math.Round(rows[0].Transparency, 4), Name = rows[0].Library };
    }

    /// <summary>The .p2m a name or path means: a name (or the end of its path) from SOLIDWORKS' library, or a file of the user's by its full path.</summary>
    private static string LibraryFile(SwContext ctx, string appearance)
    {
        string want = appearance.Trim();
        if (want.Length == 0) throw SwException.InvalidArgument("'appearance' is a library appearance's name, e.g. 'polished steel', or a .p2m path.");
        if (Path.IsPathFullyQualified(want))
        {
            string full = ctx.Paths.ForRead(want, "appearance");
            return full.EndsWith(".p2m", StringComparison.OrdinalIgnoreCase) ? full
                : throw SwException.InvalidArgument($"'appearance' must be a .p2m file (got '{Path.GetFileName(full)}').");
        }
        string root = InstallFolder(ctx.App) is { } dir ? AppearanceLibrary.Root(dir) : "";
        var all = AppearanceLibrary.All(root);
        var hits = AppearanceLibrary.Match(all, want);
        if (hits.Count == 1) return Path.GetFullPath(Path.Combine(root, hits[0] + ".p2m"));
        if (hits.Count > 1)
            throw new SwException(ErrorCodes.EntityAmbiguous,
                $"{hits.Count} library appearances are named '{want}': {string.Join(", ", hits.Take(6).Select(h => $"'{h}'"))}.", "Pass one of these.");
        var near = MaterialCatalog.Suggest(all.Select(AppearanceLibrary.NameOf), want);
        throw new SwException(ErrorCodes.EntityNotFound,
            $"No appearance named '{want}' among the {all.Count} of SOLIDWORKS' library." +
            (near.Count > 0 ? $" Closest: {string.Join(", ", near.Select(s => $"'{s}'"))}." : ""),
            "Pass one of these, or the full path of a .p2m file.");
    }

    /// <summary>The installed appearance of that name, when there is just one.</summary>
    private static string? LibraryFileOrNull(SwContext ctx, string name)
    {
        if (InstallFolder(ctx.App) is not { } dir) return null;
        string root = AppearanceLibrary.Root(dir);
        return AppearanceLibrary.Match(AppearanceLibrary.All(root), name) is [var one] ? Path.GetFullPath(Path.Combine(root, one + ".p2m")) : null;
    }

    // ------------------------------------------------------------------ appearance_list

    private const int MaxLooks = 60;

    public Task<AppearanceListResult> AppearanceListAsync(string? doc, int limit = 40, CancellationToken ct = default) =>
        session.RunAsync("appearance_list", ctx =>
        {
            if (limit is < 1 or > 1000) throw SwException.InvalidArgument($"'limit' must be 1 to 1000 (got {limit}).");
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var looks = new List<(string Name, int[] Rgb, double Transparency, List<string> On)>();
            void Add(RenderMaterials.Item x, IEnumerable<string> on)
            {
                string name = x.Library ?? "color";
                double t = Math.Round(x.Transparency, 3);
                var look = looks.FirstOrDefault(l => l.Name == name && l.Transparency == t && l.Rgb.SequenceEqual(x.Rgb));
                if (look.On is null) looks.Add(look = (name, x.Rgb, t, []));
                look.On.AddRange(on);
            }

            foreach (var x in RenderMaterials.ReadShown(d)) Add(x, RenderMaterials.Names(x));
            if (d is IAssemblyDoc asm) AddParts(ctx, asm, Add);

            var states = ComArgs.Strings((object?)((IConfiguration)d.ConfigurationManager.ActiveConfiguration).GetDisplayStates());
            int others = ConfigNames(d).Length - 1;
            if (states.Length > 1 || others > 0)
                ctx.Warn("Listed as shown now; " + string.Join(" and ", new[]
                {
                    states.Length > 1 ? $"{states.Length - 1} other display state(s)" : null, others > 0 ? $"{others} other configuration(s)" : null,
                }.OfType<string>()) + " can differ (config_activate).");
            if (looks.Count > MaxLooks) ctx.Warn($"{looks.Count} different looks: the {MaxLooks} on the most are listed.");
            int cut = looks.Count(l => l.On.Count > limit);
            if (cut > 0) ctx.Warn($"{cut} appearance(s) are on more than the {limit} named ('more' counts the rest): raise 'limit'.");
            return new AppearanceListResult
            {
                Doc = ctx.Title(d),
                Appearances = [.. looks.OrderByDescending(l => looks.Count > MaxLooks ? l.On.Count : 0).Take(MaxLooks).Select(l =>
                {
                    var (shown, more) = AppearanceLibrary.Cap(l.On, limit);
                    return new AppearanceListRow { Name = l.Name, ColorRgb = l.Rgb, Transparency = l.Transparency, On = shown, More = more > 0 ? more : null };
                })],
                DisplayState = states.FirstOrDefault(),
                Note = looks.Count == 0 ? "none: SOLIDWORKS' default color" : null,
            };
        }, RunOptions.Read(doc), ct);

    /// <summary>What each part of an assembly shows by itself: read once per file, configuration and display state, its components named.</summary>
    private static void AddParts(SwContext ctx, IAssemblyDoc asm, Action<RenderMaterials.Item, IEnumerable<string>> add)
    {
        var light = new List<string>();
        var parts = new Dictionary<string, (IComponent2 First, List<string> Names)>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in asm.Components(false))
        {
            int state = c.GetSuppression2();
            if (state == (int)swComponentSuppressionState_e.swComponentSuppressed) continue;
            string path = c.GetPathName() ?? "";
            if (path.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase)) continue;
            if ((object?)c.GetModelDoc2() is not IModelDoc2 m) { light.Add(c.Name2); continue; }
            if (m is not IPartDoc) continue;
            string key = $"{path}|{c.ReferencedConfiguration}|{c.ReferencedDisplayState2}";
            if (!parts.TryGetValue(key, out var p)) parts[key] = p = (c, []);
            p.Names.Add(c.Name2);
        }
        foreach (var (first, names) in parts.Values)
        {
            string file = Path.GetFileName(first.GetPathName() ?? first.Name2);
            var (shown, more) = AppearanceLibrary.Cap([.. names.Order(StringComparer.OrdinalIgnoreCase)], 6);
            string of = $" of {file} ({string.Join(", ", shown)}{(more > 0 ? $" and {more} more" : "")})";
            foreach (var x in RenderMaterials.ReadShown(first)) add(x, [RenderMaterials.On(x) + of]);
        }
        if (light.Count > 0)
            ctx.Warn($"Not read, as they are lightweight: {string.Join(", ", light.Take(10))}{(light.Count > 10 ? $" and {light.Count - 10} more" : "")} " +
                     "(asm_component_set resolved=true).");
    }
}
