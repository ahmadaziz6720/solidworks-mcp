using System.Globalization;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

public sealed record AsmStructureRequest
{
    public string? Doc { get; init; }
    /// <summary>form | dissolve.</summary>
    public string Kind { get; init; } = "";
    /// <summary>form: top-level components to move into a new subassembly; dissolve: the subassembly.</summary>
    public IReadOnlyList<string>? Components { get; init; }
    /// <summary>form: save the new (virtual) subassembly to this file.</summary>
    public string? SaveTo { get; init; }
}

public sealed class AsmStructureResult : ToolResult
{
    public required string Kind { get; init; }
    public required string Subassembly { get; init; }
    /// <summary>
    /// The components moved, by the names other tools take for them in this assembly now: form "sub-1/part-1" (S298), in the
    /// order given; dissolve "part-1".
    /// </summary>
    public required IReadOnlyList<string> Moved { get; init; }
    public required IReadOnlyList<string> TopLevel { get; init; }
    /// <summary>Part file → quantity in the whole tree, the same before and after.</summary>
    public required IReadOnlyDictionary<string, int> PartQuantities { get; init; }
    public string? SavedTo { get; init; }
    /// <summary>
    /// S325: the mates with an error or warning after the move: the assembly's, and those inside a new subassembly (named in
    /// 'component'). The warnings tell which the move broke. Null: none.
    /// </summary>
    public IReadOnlyList<FeatureError>? FeatureErrors { get; init; }
    public required IReadOnlyList<string> Checks { get; init; }
}

public sealed partial class AssemblyService
{
    /// <summary>
    /// asm_structure. form: IAssemblyDoc.InsertNewVirtualAssembly, then ReorganizeComponents moves the components into it
    /// (optionally saved to a file, <see cref="SaveFormed"/>). dissolve: the subassembly selected, DissolveSubAssembly.
    /// Verified: the top level and the subassembly hold the expected components, found by file and place, as SOLIDWORKS names
    /// them anew (S244), and every part's quantity in the whole tree is unchanged. A form that fails is dissolved again.
    /// The mates the move broke or took away are named (S325, <see cref="TellMates"/>).
    /// </summary>
    public Task<AsmStructureResult> StructureAsync(AsmStructureRequest q, CancellationToken ct = default) =>
        session.RunAsync("asm_structure", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocASSEMBLY);
            var asm = (IAssemblyDoc)d;
            string kind = (q.Kind ?? "").Trim().ToLowerInvariant();
            if (kind is not ("form" or "dissolve")) throw SwException.InvalidArgument($"kind must be form or dissolve (got '{q.Kind}').");
            if (q.Components is not { Count: > 0 }) throw SwException.InvalidArgument("'components' must name at least one component.");
            var comps = q.Components.Select(n => Geometry.EntityResolver.ComponentByName(asm, n)
                                                ?? throw new SwException(ErrorCodes.EntityNotFound, $"No top-level component named '{n}'.",
                                                    "asm_component_list shows the names, e.g. bracket-1.")).ToList();
            if (comps.Any(c => (object?)c.GetParent() is IComponent2))
                throw SwException.InvalidArgument("Give top-level components (not ones inside a subassembly).");
            comps = comps.DistinctBy(c => c.Name2, StringComparer.OrdinalIgnoreCase).ToList();
            // S244: a file that cannot be written is refused before anything changes.
            string? path = kind == "form" && !string.IsNullOrWhiteSpace(q.SaveTo)
                ? ctx.Paths.ForWrite(q.SaveTo!.EndsWith(".sldasm", StringComparison.OrdinalIgnoreCase) ? q.SaveTo : q.SaveTo + ".sldasm", false, out _, "saveTo")
                : null;
            using var prefs = ctx.SystemPrefs();
            prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
            var before = Quantities(d);
            var checks = new List<string>();
            List<FeatureError> faults;
            string sub;
            List<string> moved;
            Dictionary<string, int> after;
            if (kind == "form")
            {
                // S305: an import's part never saved would be written over a file put at its path since: refused before the move.
                if (path is not null)
                    foreach (var c in comps)
                        if ((object?)c.GetModelDoc2() is IModelDoc2 m) DocumentService.RefuseOverOthersFiles(ctx, m);
                FeatureManagementService.RebuildIfNeeded(d); // S325: a mate's error is that of the last solve
                var was = ReadTop(d, asm);
                var mates = SeeMates(d, null);
                var given0 = comps.Select(c => c.Name2).ToList(); // their pointers end with the move
                int st = asm.InsertNewVirtualAssembly(out Component2 made);
                var newSub = (object?)made as IComponent2
                             ?? throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS made no subassembly (InsertNewVirtualAssembly status {st}).");
                int subId = newSub.GetID();
                try
                {
                    var given = Form(ctx, asm, newSub, comps);
                    if (path is not null) SaveFormed(ctx, newSub, path, checks, "asm_structure");
                    // After the save, which names the subassembly anew, and with it a virtual component inside.
                    sub = newSub.Name2;
                    checks.Insert(0, $"{given.Count} component(s) moved into {sub}");
                    moved = Find(ctx, given, newSub.AsmChildren(), "in the subassembly", $"move into '{sub}'", checks);
                    after = CheckQuantities(d, before, checks);
                }
                catch (Exception e) when (e is SwException || (e is COMException ce && !ComArgs.IsDisconnect(ce)))
                {
                    string back = RollBackForm(ctx, d, asm, newSub, subId, was);
                    if (path is not null && File.Exists(path))
                    {
                        ctx.Paths.RecordWritten(path);
                        back += $" The file '{path}', written before the failure, is left; delete it or give another saveTo.";
                    }
                    throw new SwException((e as SwException)?.Code ?? ErrorCodes.FeatureFailed, $"{e.Message} {back}", (e as SwException)?.Hint, e);
                }
                faults = TellMates(ctx, d, mates, newSub, sub, [.. given0.Zip(moved)]);
            }
            else
            {
                if (comps.Count != 1) throw SwException.InvalidArgument("dissolve takes one subassembly.");
                var s = comps[0];
                if ((object?)s.GetModelDoc2() is not IModelDoc2 sm || sm.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY)
                    throw SwException.InvalidArgument($"'{s.Name2}' is not a subassembly.");
                sub = s.Name2;
                int subId = s.GetID();
                FeatureManagementService.RebuildIfNeeded(d); // S325, as for form
                var mates = SeeMates(d, s);
                var children = s.AsmChildren().Select(c => (Name: Leaf(c.Name2), At: PlacedOf(c))).ToList();
                var stayed = asm.Components(true).Select(c => c.GetID()).ToHashSet();
                d.ClearSelection2(true);
                s.Select4(false, null, false);
                if (!asm.DissolveSubAssembly())
                    throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS did not dissolve '{sub}'.");
                d.ClearSelection2(true);
                var nowTop = asm.Components(true);
                if (nowTop.Any(c => c.GetID() == subId))
                    throw new SwException(ErrorCodes.VerifyFailed, $"'{sub}' is still in the assembly.");
                moved = Find(ctx, children, nowTop.Where(c => !stayed.Contains(c.GetID())).ToList(), "at the top level", $"dissolving of '{sub}'", checks);
                checks.Add($"{sub} dissolved; its {moved.Count} component(s) are at the top level");
                after = CheckQuantities(d, before, checks);
                faults = TellMates(ctx, d, mates, null, sub, [.. children.Select(c => $"{sub}/{c.Name}").Zip(moved)]);
            }
            return new AsmStructureResult
            {
                Doc = ctx.Title(d), Kind = kind, Subassembly = sub, Moved = moved, TopLevel = asm.Components(true).Select(c => c.Name2).ToList(),
                PartQuantities = after, SavedTo = path, FeatureErrors = faults.Count > 0 ? faults : null, Checks = checks,
            };
        }, RunOptions.Write(q.Doc) with { Timeout = TimeSpan.FromSeconds(300) }, ct);

    /// <summary>
    /// S325: the assembly's mates, and those in the document of its subassembly <paramref name="sub"/>, by the assembly's names
    /// and coordinates.
    /// </summary>
    private static List<AsmMath.MateSeen> SeeMates(IModelDoc2 d, IComponent2? sub)
    {
        var list = See(d, null, Xform.Identity);
        if (sub is not null && Safe(() => (object?)sub.GetModelDoc2(), null) is IModelDoc2 m && m.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY)
            list.AddRange(See(m, sub.Name2, Safe(() => sub.AsmXformQuick(), []) is { Length: >= 13 } raw ? new Xform(raw) : Xform.Identity));
        return list;

        static List<AsmMath.MateSeen> See(IModelDoc2 doc, string? sub, Xform at) => Mates(doc).Select(m =>
        {
            var (error, warning) = MateError(m);
            var on = MateEntities(m.Mate).Select(e => (EntityComponent(e)?.Name2 is { } c ? sub is null ? c : $"{sub}/{c}" : sub ?? "", PlaceOf(e, at)));
            return new AsmMath.MateSeen(m.Name, sub, Safe(() => m.Feature.GetTypeName2(), "Mate"), Safe(() => m.Mate.Type, -1), MateValue(m.Feature),
                Safe(() => m.Feature.IsSuppressed(), false), on.ToList(), error, warning);
        }).ToList();

        // Its point and direction, given in the coordinates of the document that holds the mate.
        static string PlaceOf(IMateEntity2 e, Xform at)
        {
            var p = Safe(() => ComArgs.Doubles((object?)e.EntityParams), []);
            if (p.Length < 6) return "";
            var (o, n) = (at.ApplyPoint(new Vec3(p[0], p[1], p[2])), at.ApplyVector(new Vec3(p[3], p[4], p[5])));
            return string.Join(",", new[] { o.X, o.Y, o.Z, n.X, n.Y, n.Z }.Select(v => (Math.Round(v, 5) + 0.0).ToString(CultureInfo.InvariantCulture)));
        }
    }

    /// <summary>
    /// S325: returns the mates in error or warning after the move, and warns of those the move broke (with what mends them, when
    /// they hold a part of the new rigid subassembly), those that were so before it, and those it took away.
    /// </summary>
    /// <param name="made">form: the new subassembly; null: dissolve.</param>
    /// <param name="sub">The name of the subassembly made or dissolved.</param>
    /// <param name="moved">The full names of the components moved, before and now.</param>
    private static List<FeatureError> TellMates(SwContext ctx, IModelDoc2 d, List<AsmMath.MateSeen> before, IComponent2? made, string sub,
        List<(string Was, string Now)> moved)
    {
        var now = SeeMates(d, made);
        var found = AsmMath.MatchMates(before, now, n => AsmMath.Renamed(n, moved));
        var bad = new List<FeatureError>();
        List<AsmMath.MateSeen> broke = [], old = [];
        for (int i = 0; i < now.Count; i++)
        {
            var m = now[i];
            if (m.Error == 0) continue;
            var b = Array.IndexOf(found, i) is >= 0 and var w ? before[w] : null;
            (b is not null && b.Error == m.Error && (!b.Warning || m.Warning) ? old : broke).Add(m);
            bad.Add(new FeatureError
            {
                Component = m.In, Feature = m.Name, Type = m.Type, Code = m.Error, Error = FeatureVerifier.ErrorName(m.Error, m.Type),
                Warning = m.Warning ? true : null,
            });
        }
        if (broke.Count > 0)
        {
            bool rigid = made is not null && !IsFlexible(made) &&
                         broke.Any(m => m.In is null && m.Entities.Any(e => e.Component.StartsWith(sub + "/", StringComparison.OrdinalIgnoreCase)));
            string told = Some([.. broke.Select(m => $"{m.Label} ({(m.Warning ? "warning" : "error")} {m.Error}, {FeatureVerifier.ErrorName(m.Error, m.Type)})")]);
            ctx.Warn($"The {(made is null ? "dissolve" : "move")} put {broke.Count} mate(s) in error (featureErrors): {told}. " +
                     (rigid
                         ? "The new subassembly is rigid, so mates that hold its parts one by one to something outside it over-define it, even when " +
                           $"they agree. asm_component_set {{component:'{sub}', flexible:true}} lets its parts move again."
                         : "Correct, suppress or delete one that conflicts (asm_mate_list)."));
        }
        if (old.Count > 0) ctx.Warn($"{old.Count} mate(s) had the same error or warning before this call (featureErrors): {Some([.. old.Select(m => m.Label)])}.");
        var gone = before.Where((_, w) => found[w] < 0).ToList();
        if (gone.Count > 0)
            ctx.Warn($"{gone.Count} mate(s) are gone: {Some([.. gone.Select(m => m.Label)])}." +
                     (made is null && gone.All(m => m.Entities.Any(e => Eq(e.Component, sub)))
                         ? " They were to the subassembly's own planes, axes or origin, which went with it; what they held is free unless other mates hold it."
                         : " What they held is free unless other mates hold it."));
        return bad;
    }

    /// <summary>
    /// S298: saves a virtual subassembly to <paramref name="path"/> by its document's SaveAs3, which writes that file and the
    /// virtual components in it. Not by IComponent2.SaveVirtualComponent: that one also writes the file of every component
    /// inside, at any level, whose document is marked unsaved, the user's too (VERIFIED 2026-12-23 on 2023 SP3). An import's
    /// part that has no file yet is written first, as doc_save does, and named; what stays unsaved is told in the checks.
    /// </summary>
    private static void SaveFormed(SwContext ctx, IComponent2 newSub, string path, List<string> checks, string tool)
    {
        var m = (object?)newSub.GetModelDoc2() as IModelDoc2
                ?? throw new SwException(ErrorCodes.IoError, $"The subassembly was not saved to '{path}': SOLIDWORKS gives no document for it.");
        using var saving = ctx.Paths.Saving(); // S307
        var wrote = DocumentService.WriteUnwrittenComponents(ctx, m);
        try
        {
            int errors = 0, warnings = 0;
            if (!m.Extension.SaveAs3(path, (int)swSaveAsVersion_e.swSaveAsCurrentVersion, (int)swSaveAsOptions_e.swSaveAsOptions_Silent,
                    null, null, ref errors, ref warnings) || errors != 0 || !File.Exists(path))
                throw new SwException(ErrorCodes.IoError, $"The subassembly was not saved to '{path}' ({DocumentService.SaveErrors(errors)}).");
            ctx.Paths.RecordWritten(path);
            ctx.Documents.SetClass(m, DocClass.Owned, tool);
            wrote = DocumentService.CheckComponentFiles(ctx, m, path, wrote);
            ctx.Documents.RememberFiles(); // S306
        }
        catch (SwException e) when (DocumentService.AlsoWrote(wrote) is { } also)
        {
            throw new SwException(e.Code, $"{e.Message} {also}", e.Hint, e);
        }
        checks.Add($"saved as {Path.GetFileName(path)}");
        if (DocumentService.AlsoWrote(wrote) is { } told) ctx.Warn(told);
        var unsaved = ((IAssemblyDoc)m).Components(false).Where(c => !Safe(() => c.IsVirtual, false))
            .DistinctBy(CompPath, StringComparer.OrdinalIgnoreCase)
            .Where(c => Safe(() => (object?)c.GetModelDoc2() is IModelDoc2 x && x.GetSaveFlag(), false))
            .Select(c => Path.GetFileName(CompPath(c))).ToList();
        if (unsaved.Count > 0) checks.Add($"inside it, marked unsaved and not saved by this call: {Some(unsaved)} (doc_save)");
    }

    /// <summary>
    /// Moves the components into the new subassembly and checks that each is in it; returns what they were, to find them by
    /// (<see cref="Find"/>).
    /// </summary>
    private static List<(string Name, AsmMath.Placed At)> Form(SwContext ctx, IAssemblyDoc asm, IComponent2 newSub, List<IComponent2> comps)
    {
        var given = comps.Select(c => (Name: c.Name2, At: PlacedOf(c))).ToList();
        // The source array's flavour matters to some members (typed arrays worked where object[] didn't): try each.
        var tried = new List<string>();
        bool ok = false;
        foreach (var (how, arr) in new (string, object)[]
                 {
                     ("Component2[]", comps.Cast<Component2>().ToArray()),
                     ("dispatch array", ComArgs.DispatchArray(comps)),
                     ("object[]", comps.Cast<object>().ToArray()),
                 })
        {
            ok = asm.ReorganizeComponents(arr, newSub);
            tried.Add($"{how}: {ok}");
            if (ok) break;
        }
        if (!ok)
        {
            ctx.Warn($"ReorganizeComponents: {string.Join("; ", tried)}");
            throw new SwException(ErrorCodes.FeatureFailed, "SOLIDWORKS did not move the components into the new subassembly.",
                "Components that share mates with ones staying behind may need those mates first.");
        }
        MatchMoved(given, newSub.AsmChildren().Select(PlacedOf).ToList(), "in the subassembly");
        return given;
    }

    /// <summary>Which of <paramref name="now"/> each of <paramref name="given"/> is (S244), by index; throws for one that is not there.</summary>
    private static int[] MatchMoved(List<(string Name, AsmMath.Placed At)> given, List<AsmMath.Placed> now, string where)
    {
        var found = AsmMath.MatchPlaced([.. given.Select(g => g.At)], now, PosTol);
        var missing = given.Where((_, i) => found[i] < 0).Select(g => g.Name).ToList();
        if (missing.Count > 0) throw new SwException(ErrorCodes.VerifyFailed, $"Not {where} afterwards: {string.Join(", ", missing)}.");
        return found;
    }

    /// <summary>
    /// S244: the names that <paramref name="given"/> have among <paramref name="now"/>, matched by file and place, as a move
    /// in or out of a subassembly names them anew and ends their ids: the full names, which the next call takes (S298).
    /// Throws for one that is not there, warns of one that stands elsewhere, and puts in <paramref name="checks"/> the new
    /// names of those whose own part of the name changed.
    /// </summary>
    private static List<string> Find(SwContext ctx, List<(string Name, AsmMath.Placed At)> given, List<IComponent2> now, string where,
        string what, List<string> checks)
    {
        var at = now.Select(PlacedOf).ToList();
        var found = MatchMoved(given, at, where);
        var names = found.Select(i => now[i].Name2).ToList();
        var shifted = given.Select((g, i) => (Name: names[i], Was: g.At.Raw, Now: at[found[i]].Raw))
            .Where(x => AsmMath.Changed(x.Was, x.Now, PosTol)).ToList();
        if (shifted.Count > 0)
            ctx.Warn($"The {what} moved {shifted.Count} component(s): " +
                     string.Join("; ", shifted.Take(5).Select(x => $"'{x.Name}' stands with {AsmMath.StandsAt(x.Was, x.Now)}")) +
                     $"{(shifted.Count > 5 ? $"; and {shifted.Count - 5} more" : "")}.");
        var renamed = given.Zip(names).Where(x => !Eq(x.First.Name, Leaf(x.Second))).Select(x => $"{x.First.Name} → {x.Second}").ToList();
        if (renamed.Count > 0) checks.Add($"named anew by SOLIDWORKS: {Some(renamed)}");
        return names;
    }

    private static string Some(IReadOnlyList<string> names) =>
        string.Join(", ", names.Take(10)) + (names.Count > 10 ? $" and {names.Count - 10} more" : "");

    private static AsmMath.Placed PlacedOf(IComponent2 c) =>
        new(CompPath(c), Safe(() => c.ReferencedConfiguration, ""), Safe(() => c.AsmXformQuick(), Array.Empty<double>()));

    private static Dictionary<string, int> CheckQuantities(IModelDoc2 d, Dictionary<string, int> before, List<string> checks)
    {
        d.EditRebuild3();
        var after = Quantities(d);
        var diff = AsmMath.QuantityChanges(before, after);
        if (diff.Count > 0) throw new SwException(ErrorCodes.VerifyFailed, $"Part quantities changed: {string.Join(", ", diff)}.");
        checks.Add($"part quantities unchanged ({after.Values.Sum()} part(s))");
        return after;
    }

    private sealed record TopComponent(string Name, int Id, AsmMath.Placed At, bool Fixed, int Suppression);

    /// <summary>A mate: what it is but for its name (type, value, suppressed, error), and the components it holds.</summary>
    private sealed record TopMate(string Name, string What, IReadOnlyList<string> Holds);

    /// <summary>S244: what a form that fails must leave as it was.</summary>
    private sealed record TopState(List<TopComponent> Components, Dictionary<string, (string? Parent, double[] Raw)> Places, List<TopMate> Mates);

    private static TopState ReadTop(IModelDoc2 d, IAssemblyDoc asm) => new(
        asm.Components(true).Select(c => new TopComponent(c.Name2, c.GetID(), PlacedOf(c), IsFixedComponent(c), Safe(() => c.GetSuppression2(), -1))).ToList(),
        PlacementMap(Placements(asm)),
        Mates(d).Select(m => new TopMate(m.Name,
            string.Create(CultureInfo.InvariantCulture,
                $"{Safe(() => m.Mate.Type, -1)}|{MateValue(m.Feature):0.######}|{Safe(() => m.Feature.IsSuppressed(), false)}|{MateError(m).Error}"),
            MateComponents(m.Mate).Select(Top).ToList())).ToList());

    /// <summary>"sub-1/bracket-1" → "sub-1".</summary>
    private static string Top(string name) => name.Contains('/') ? name[..name.IndexOf('/')] : name;

    /// <summary>
    /// S244: dissolves the subassembly a failed form made (deletes it when nothing went into it) and reads back that it is
    /// gone and that the components stand, are fixed, suppressed and mated as before. Returns what was done, what could not
    /// be, and the names SOLIDWORKS gave anew.
    /// </summary>
    private static string RollBackForm(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm, IComponent2 sub, int subId, TopState was)
    {
        string name = Safe(() => sub.Name2, "") ?? "";
        try
        {
            int inside = sub.AsmChildren().Count;
            if (inside == 0) TryDelete(d, sub);
            else
            {
                if (SelectComponent(d, sub, false, 0)) asm.DissolveSubAssembly();
                d.ClearSelection2(true);
            }
            if (asm.Components(true).FirstOrDefault(c => c.GetID() == subId) is IComponent2 left)
            {
                var kids = left.AsmChildren().Select(c => Leaf(c.Name2)).ToList();
                return $"Rollback incomplete: the subassembly '{left.Name2}' is still in the assembly" +
                       (kids.Count > 0 ? $" with {Some(kids)} in it; asm_structure kind dissolve takes it apart." : ", empty; feature_delete removes it.");
            }
            d.EditRebuild3();
            return (inside == 0 ? $"Rolled back: the empty subassembly '{name}' was deleted." : $"Rolled back: the subassembly '{name}' was dissolved.") +
                   " " + TellTop(ctx, d, asm, was);
        }
        catch (Exception e) when (e is SwException || (e is COMException ce && !ComArgs.IsDisconnect(ce)))
        {
            return $"Rollback incomplete ({e.Message}): look for the subassembly '{name}' (asm_component_list).";
        }
    }

    /// <summary>The assembly beside <paramref name="was"/>, in sentences; a component that moved is put back (<see cref="RestoreMoved"/>).</summary>
    private static string TellTop(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm, TopState was)
    {
        var top = ReadTop(d, asm).Components;
        static bool Same(TopComponent a, TopComponent b) => a.Id == b.Id && Eq(a.Name, b.Name);
        var old = was.Components.Where(w => !top.Any(t => Same(w, t))).ToList();
        var fresh = top.Where(t => !was.Components.Any(w => Same(w, t))).ToList();
        var found = AsmMath.MatchPlaced([.. old.Select(o => o.At)], [.. fresh.Select(f => f.At)], PosTol);
        var named = was.Components.Except(old).ToDictionary(w => w.Name, w => w.Name, StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < old.Count; i++)
            if (found[i] >= 0) named[old[i].Name] = fresh[found[i]].Name;
        string Now(string n) => named.TryGetValue(Top(n), out var t) ? t + n[Top(n).Length..] : n;

        var text = new List<string>();
        var gone = old.Where((_, i) => found[i] < 0).Select(o => o.Name).ToList();
        if (gone.Count > 0) text.Add($"Not found at the top level: {Some(gone)}.");
        var places = was.Places.Where(p => named.ContainsKey(Top(p.Key)))
            .Select(p => (Name: Now(p.Key), Parent: p.Value.Parent is { } parent ? Now(parent) : null, p.Value.Raw)).ToList();
        string moved = RestoreMoved(ctx, d, asm, PlacementMap(places)).Trim();
        if (moved.Length > 0) text.Add(moved);

        var now = ReadTop(d, asm);
        foreach (var w in was.Components)
        {
            if (!named.TryGetValue(w.Name, out var n) || now.Components.FirstOrDefault(c => Eq(c.Name, n)) is not { } c) continue;
            if (c.Fixed != w.Fixed) text.Add($"'{n}' is {(c.Fixed ? "fixed" : "floating")} now, not before.");
            if (c.Suppression != w.Suppression) text.Add($"'{n}' is {AsmParse.SuppressionName(c.Suppression)}, was {AsmParse.SuppressionName(w.Suppression)}.");
        }

        static string Key(string what, IEnumerable<string> holds) => $"{what}|{string.Join("|", holds.Order(StringComparer.OrdinalIgnoreCase))}";
        var mates = now.Mates.ToList();
        var lost = new List<string>();
        var mateNames = new List<string>();
        foreach (var m in was.Mates.OrderBy(m => !mates.Any(x => Eq(x.Name, m.Name))).ToList()) // those that kept their name first
        {
            var same = mates.Where(x => Eq(Key(x.What, x.Holds), Key(m.What, m.Holds.Select(Now)))).ToList();
            if ((same.FirstOrDefault(x => Eq(x.Name, m.Name)) ?? same.FirstOrDefault()) is not { } it)
            {
                lost.Add(m.Name);
                continue;
            }
            mates.Remove(it);
            if (!Eq(it.Name, m.Name)) mateNames.Add($"{m.Name} → {it.Name}");
        }
        if (lost.Count > 0) text.Add($"{lost.Count} mate(s) are not as they were: {Some(lost)} (asm_mate_list).");
        if (text.Count == 0) text.Add("The components' places, fixed states, suppression and mates are as they were.");
        var names = named.Where(x => !Eq(x.Key, x.Value)).Select(x => $"{x.Key} → {x.Value}").ToList();
        if (names.Count > 0) text.Add($"SOLIDWORKS named components anew: {Some(names)}.");
        if (mateNames.Count > 0) text.Add($"SOLIDWORKS named mates anew: {Some(mateNames)}.");
        return string.Join(" ", text);
    }

    /// <summary>"Assem2^asm-1/bracket-1" → "bracket-1".</summary>
    private static string Leaf(string name) => name.Contains('/') ? name[(name.LastIndexOf('/') + 1)..] : name;

    /// <summary>Every resolved part in the tree by file name, with its quantity.</summary>
    private static Dictionary<string, int> Quantities(IModelDoc2 d)
    {
        var q = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var root = (IComponent2)((IConfiguration)d.ConfigurationManager.ActiveConfiguration).GetRootComponent3(true);
        void Walk(IComponent2 c)
        {
            foreach (var ch in ComArgs.Objects<IComponent2>((object?)c.GetChildren()))
            {
                if (ch.IsSuppressed()) continue;
                string path = ch.GetPathName() ?? "";
                if (path.EndsWith(".sldprt", StringComparison.OrdinalIgnoreCase))
                {
                    string k = Path.GetFileName(path);
                    q[k] = q.GetValueOrDefault(k) + 1;
                }
                else Walk(ch);
            }
        }
        Walk(root);
        return q;
    }

    private static void TryDelete(IModelDoc2 d, IComponent2 c)
    {
        try
        {
            d.ClearSelection2(true);
            c.Select4(false, null, false);
            d.Extension.DeleteSelection2((int)swDeleteSelectionOptions_e.swDelete_Absorbed);
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* best effort */ }
    }
}
