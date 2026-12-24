using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using Text = SolidWorksMcp.Core.Services.ExternalReferenceText;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S185: the external references of a feature or a document (ListExternalFileReferences2), and those that a delete breaks. An
/// assembly lists the references its components hold at every level in one call, so no part is read for them.
/// </summary>
internal static class ExternalReferences
{
    /// <summary>One reference as SOLIDWORKS lists it.</summary>
    /// <param name="Holder">The component that holds the feature ("sub-1/cover-1"), when made in an assembly.</param>
    /// <param name="Context">The assembly it was made in, or a derived part's source.</param>
    internal sealed record Row(string Feature, string UsedAs, string Entity, string? Component, string? Holder, string Context, string File, int Status)
    {
        public bool InAssembly => Context.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase) || Holder is not null;
    }

    public static List<Row> Of(IModelDoc2 d) => Read(() => d.Extension.ListExternalFileReferencesCount(), () =>
    {
        d.Extension.ListExternalFileReferences2(out object models, out object comps, out object features, out object types, out object status,
            out object entities, out object holders, out _, out _);
        return Rows(models, comps, features, types, status, entities, holders);
    });

    public static List<Row> Of(IFeature f) => Read(() => f.ListExternalFileReferencesCount(), () =>
    {
        f.ListExternalFileReferences2(out object models, out object comps, out object features, out object types, out object status,
            out object entities, out object holders, out _, out _);
        return Rows(models, comps, features, types, status, entities, holders);
    });

    private static List<Row> Read(Func<int> count, Func<List<Row>> list)
    {
        try { return count() > 0 ? list() : []; }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return []; }
    }

    private static List<Row> Rows(object models, object comps, object features, object types, object status, object entities, object holders)
    {
        string[] m = ComArgs.Strings(models), c = ComArgs.Strings(comps), f = ComArgs.Strings(features), t = ComArgs.Strings(types),
                 e = ComArgs.Strings(entities), h = ComArgs.Strings(holders);
        static string At(string[] a, int i) => i < a.Length ? a[i] : "";
        var rows = ComArgs.Ints(status).Select((s, i) =>
        {
            var (entity, component) = Text.Split(At(e, i), At(c, i));
            return new Row(Text.Own(At(f, i)), At(t, i), entity, component, Text.ComponentName(At(h, i)), At(m, i), At(c, i), s);
        }).ToList();
        // A derived part's body is listed twice, in and out of context.
        return rows.Where(r => r.InAssembly || r.Status != Text.OutOfContext || !rows.Any(o => o != r && o with { Status = r.Status } == r)).ToList();
    }

    /// <summary>
    /// The references as the tools list them. SOLIDWORKS gives one status, 4, to a reference whose assembly is not open, whose
    /// component is suppressed and whose component is gone: with the assembly open the last is told as dangling.
    /// </summary>
    /// <param name="holders">Names what holds each: for an assembly's list.</param>
    /// <param name="by">The component that holds them all, when the caller asked for that one.</param>
    public static List<ExternalReferenceInfo> Describe(SwContext ctx, IReadOnlyList<Row> rows, bool holders = false, string? by = null)
    {
        var open = new Dictionary<string, IModelDoc2?>(StringComparer.OrdinalIgnoreCase);
        var names = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        return rows.GroupBy(r => r).Select(same =>
        {
            var r = same.Key;
            string? note = null;
            int status = r.Status;
            string file = Path.GetFileName(r.Context);
            if (status == Text.Dangling)
                note = r.Component is null ? $"'{file}' no longer has it" : $"'{r.Component}' no longer has it";
            else if (status == Text.OutOfContext && r.InAssembly)
            {
                if (!open.TryGetValue(r.Context, out var asm)) open[r.Context] = asm = (object?)ctx.App.GetOpenDocumentByName(r.Context) as IModelDoc2;
                if (asm is not IAssemblyDoc a) note = $"'{file}' is not open";
                else if (r.Component is { } name)
                {
                    var c = Component(a, name);
                    if (c is null) (status, note) = (Text.Dangling, $"'{name}' is no longer in '{file}'");
                    else if (Safe(() => c.GetSuppression2(), -1) == (int)swComponentSuppressionState_e.swComponentSuppressed) note = $"'{name}' is suppressed in '{file}'";
                    else if (c.AsmModelDoc() is null) note = $"'{name}' is not resolved in '{file}'";
                }
            }
            return new ExternalReferenceInfo
            {
                Feature = r.Feature,
                HeldBy = by is not null ? $"{by}: {r.Feature}" : holders ? $"{Holder(ctx, r, names) ?? "?"}: {r.Feature}" : null,
                Entity = r.Entity,
                UsedAs = r.UsedAs.Length > 0 ? r.UsedAs : null,
                Component = r.Component,
                Assembly = r.InAssembly ? file : null,
                File = r.InAssembly ? null : r.File.Length > 0 ? r.File : r.Context,
                Status = Text.StatusName(status),
                Note = note,
                Count = same.Count() > 1 ? same.Count() : null,
            };
        }).ToList();
    }

    /// <summary>The component that holds the reference; when that instance is gone, another one of its part.</summary>
    private static string? Holder(SwContext ctx, Row r, Dictionary<string, List<string>> names)
    {
        if (r.Holder is not { } holder || ctx.Doc is not IAssemblyDoc asm) return r.Holder;
        if (!names.TryGetValue(r.Context, out var all)) names[r.Context] = all = Names(asm);
        return all.Contains(holder, StringComparer.OrdinalIgnoreCase) ? holder
            : all.FirstOrDefault(n => string.Equals(Text.PartOf(n), Text.PartOf(holder), StringComparison.OrdinalIgnoreCase)) ?? holder;
    }

    private static List<string> Names(IAssemblyDoc asm) => asm.Components(false).Select(c => Safe(() => c.Name2, "") ?? "").ToList();

    /// <summary>The component of that full name. GetComponentByName may give a nested one of the same short name (S70).</summary>
    private static IComponent2? Component(IAssemblyDoc asm, string name)
    {
        bool Is(IComponent2? c) => c is not null && string.Equals(Safe(() => c.Name2, null), name, StringComparison.OrdinalIgnoreCase);
        var c = Safe(() => (object?)asm.GetComponentByName(name) as IComponent2, null);
        return Is(c) ? c : asm.Components(false).FirstOrDefault(Is);
    }

    /// <summary>A reference that a delete leaves without what it refers to.</summary>
    /// <param name="Cause">What of the delete takes it: a component or a feature, by its name.</param>
    /// <param name="Text">"cover-1: Sketch3 (Point1@Sketch2 of 'plate-1')".</param>
    internal sealed record Hit(string Cause, string Text);

    /// <summary>
    /// The references of parts that stay into what a delete takes out of <paramref name="d"/>: a component with all in it, or a
    /// sketch or plane SOLIDWORKS names in the reference. Of every open assembly the reference was made in, that is <paramref name="d"/>
    /// or has it as a component. A locked or broken one follows nothing, so it loses nothing.
    /// </summary>
    /// <remarks>Not inlined: the components it reads must be out of reach when the caller releases them before the delete (S304).</remarks>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static List<Hit> Into(SwContext ctx, IModelDoc2 d, IReadOnlyList<(string Name, bool Component)> going)
    {
        var hits = new List<Hit>();
        string path = DocumentRegistry.SafePath(d);
        foreach (var a in ctx.App.Documents())
        {
            if (Safe(() => a.GetType(), 0) != (int)swDocumentTypes_e.swDocASSEMBLY) continue;
            string own = DocumentRegistry.SafePath(a), title = Safe(() => a.GetTitle(), "") ?? "";
            var rows = Of(a).Where(r => r.Status is Text.InContext or Text.OutOfContext &&
                (string.Equals(r.Context, own, StringComparison.OrdinalIgnoreCase) || own.Length == 0 && string.Equals(r.Context, title, StringComparison.OrdinalIgnoreCase))).ToList();
            if (rows.Count == 0) continue;
            bool self = own.Length > 0 ? string.Equals(own, path, StringComparison.OrdinalIgnoreCase) : string.Equals(title, d.GetTitle(), StringComparison.OrdinalIgnoreCase);
            if (!self && path.Length == 0) continue;
            var comps = ((IAssemblyDoc)a).Components(false);
            var all = comps.Select(c => Safe(() => c.Name2, "") ?? "").ToList();
            // What d is in this assembly: the assembly itself (""), or each component of its file.
            var places = self ? [""] : all.Where((_, i) => string.Equals(Safe(() => comps[i].GetPathName(), ""), path, StringComparison.OrdinalIgnoreCase)).ToList();
            if (places.Count == 0) continue;
            string Full(string place, string name) => place.Length == 0 ? name : $"{place}/{name}";
            var gone = places.SelectMany(p => going.Where(g => g.Component).Select(g => (g.Name, Full: Full(p, g.Name)))).ToList();
            foreach (var r in rows)
            {
                string? cause = gone.FirstOrDefault(g => Text.Within(r.Component, g.Full)).Name;
                if (cause is null && places.Contains(r.Component ?? "", StringComparer.OrdinalIgnoreCase))
                    cause = going.FirstOrDefault(g => !g.Component && Text.OnFeature(r.Entity, g.Name)).Name;
                if (cause is null || r.Holder is not { } holder) continue;
                // The part's features are the same in all its instances: one that stays is enough.
                var stay = all.Where(n => !gone.Any(g => Text.Within(n, g.Full)) && string.Equals(Text.PartOf(n), Text.PartOf(holder), StringComparison.OrdinalIgnoreCase)).ToList();
                if (stay.Count == 0) continue;
                string held = stay.FirstOrDefault(n => string.Equals(n, holder, StringComparison.OrdinalIgnoreCase)) ?? stay[0];
                hits.Add(new Hit(cause, $"{held}: {r.Feature} ({Text.Describe(new ExternalReferenceInfo
                {
                    Entity = r.Entity, Component = r.Component, Assembly = r.Context, Status = "",
                })})"));
            }
        }
        return hits.Distinct().ToList();
    }

    private static T Safe<T>(Func<T> read, T fallback)
    {
        try { return read(); }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return fallback; }
    }
}
