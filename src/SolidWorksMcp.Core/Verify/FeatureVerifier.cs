using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;

namespace SolidWorksMcp.Core.Verify;

/// <summary>What a feature tool must have changed in the volume.</summary>
internal enum VolumeRule
{
    /// <summary>Boss/revolve/sweep/loft (merged): ΔV &gt; 0, or one more body.</summary>
    Increase,
    /// <summary>Cut/hole: ΔV &lt; 0.</summary>
    Decrease,
    /// <summary>Fillet/chamfer/draft/shell: |ΔV| &gt; ε or the face count changed (sign reported, not asserted).</summary>
    Change,
    /// <summary>Surfaces, reference geometry, sheet-metal flatten: no volume rule.</summary>
    Any,
}

/// <summary>The type signature and rules of one feature tool (Tier A).</summary>
internal sealed record FeatureSpec(string Tool, string[] Types, VolumeRule Volume, bool RequireFaces = true);

/// <summary>A verified feature creation.</summary>
internal sealed record FeatureOutcome(IFeature Main, IReadOnlyList<IFeature> Created, Snapshot Before, Snapshot After,
    IReadOnlyList<string> Checks, VolumeRule Rule = VolumeRule.Any);

/// <summary>
/// Tier-A verification and rollback (DESIGN §3.12). New features are identified by the set difference of feature IDs,
/// so void APIs, multi-node features and a rolled-back tree are all handled. Any failure after side effects deletes
/// what the call created (absorbed sketches that existed before are kept) and says so in the error.
/// </summary>
internal static class FeatureVerifier
{
    private const double VolEps = 1e-13; // m³ (0.0001 mm³)

    /// <summary>
    /// Checks the change since <paramref name="before"/>. <paramref name="intent"/> adds Tier-B checks: it returns
    /// failure messages (empty = ok) and may append passed-check descriptions to the list it gets.
    /// </summary>
    public static FeatureOutcome Check(SwContext ctx, IModelDoc2 doc, Snapshot before, FeatureSpec spec,
        Func<IFeature, Snapshot, List<string>, IEnumerable<string>>? intent = null, bool keepOnFailure = false,
        object? apiResult = null, string? nameIfKept = null)
    {
        try
        {
            return CheckCore(ctx, doc, before, spec, intent, keepOnFailure, apiResult);
        }
        catch (SwException ex) when (keepOnFailure && !string.IsNullOrWhiteSpace(nameIfKept) &&
                                     ex.Message.EndsWith(KeptSuffix, StringComparison.Ordinal))
        {
            // A feature kept after a failed check gets the name the call asked for, as one that passed would (S40).
            var kept = Snapshot.Take(doc).Features.Where(kv => !before.Features.ContainsKey(kv.Key)).Select(kv => kv.Value)
                .FirstOrDefault(f => spec.Types.Contains(f.GetTypeName2()));
            if (kept is null) throw;
            string was = kept.Name;
            kept.Name = nameIfKept;
            string named = kept.Name == nameIfKept ? $" The result was kept as '{nameIfKept}' (keepOnFailure)."
                : $" The result was kept as '{kept.Name}' (keepOnFailure); it could not be renamed to '{nameIfKept}'.";
            throw new SwException(ex.Code, ex.Message[..^KeptSuffix.Length].Replace($"'{was}'", $"'{kept.Name}'") + named, ex.Hint, ex);
        }
    }

    private const string KeptSuffix = " The result was kept (keepOnFailure).";

    private static FeatureOutcome CheckCore(SwContext ctx, IModelDoc2 doc, Snapshot before, FeatureSpec spec,
        Func<IFeature, Snapshot, List<string>, IEnumerable<string>>? intent, bool keepOnFailure, object? apiResult)
    {
        var after = Snapshot.Take(doc);
        var created = after.Features.Where(kv => !before.Features.ContainsKey(kv.Key)).Select(kv => kv.Value).ToList();
        if (created.Count == 0)
            throw new SwException(ErrorCodes.FeatureFailed,
                $"{spec.Tool}: SOLIDWORKS created no feature{(apiResult is null ? " (the API returned nothing)" : "")}.",
                Hint(spec));

        // Before anything reads names: the bodies are called after the feature.
        if (NameDefaults(doc, created)) after = Snapshot.Take(doc);

        var main = created.FirstOrDefault(f => spec.Types.Contains(f.GetTypeName2()));
        if (main is null)
            Fail(ctx, doc, before, created, keepOnFailure, ErrorCodes.FeatureFailed,
                $"{spec.Tool}: expected a {string.Join("/", spec.Types)} feature but got {string.Join(", ", created.Select(f => $"{f.Name} ({f.GetTypeName2()})"))}.",
                Hint(spec));

        int err = main!.GetErrorCode2(out bool isWarning);
        if (err != 0 && !isWarning)
            Fail(ctx, doc, before, created, keepOnFailure, ErrorCodes.RebuildError,
                $"{spec.Tool}: '{main.Name}' has rebuild error {err} ({ErrorName(err)}).", Hint(spec));
        // Reported once the call is done with the feature (S84 b): Result, or the end of the call (ReportWarnings).
        if (err != 0) ctx.DeferredWarnings.Add((doc, main.GetID()));

        if (spec.RequireFaces && main.GetFaceCount() == 0)
            Fail(ctx, doc, before, created, keepOnFailure, ErrorCodes.VerifyFailed,
                $"{spec.Tool}: '{main.Name}' was created but has no faces, so it changed no geometry.", Hint(spec));

        double dv = after.Volume - before.Volume;
        var checks = new List<string>();
        switch (spec.Volume)
        {
            case VolumeRule.Increase when !(dv > VolEps || after.SolidBodies > before.SolidBodies):
                Fail(ctx, doc, before, created, keepOnFailure, ErrorCodes.VerifyFailed,
                    $"{spec.Tool}: '{main.Name}' added no material (ΔV = {Units.Mm3(dv)} mm³).",
                    "The new material may lie entirely inside the existing body; check the sketch position and direction.");
                break;
            case VolumeRule.Decrease when !(dv < -VolEps):
                Fail(ctx, doc, before, created, keepOnFailure, ErrorCodes.VerifyFailed,
                    $"{spec.Tool}: '{main.Name}' removed no material (ΔV = {Units.Mm3(dv)} mm³).",
                    "The cut probably points away from the body: use direction 'auto' (default), 'reverse', or through_all_both.");
                break;
            case VolumeRule.Change when !(Math.Abs(dv) > VolEps || after.Faces != before.Faces):
                Fail(ctx, doc, before, created, keepOnFailure, ErrorCodes.VerifyFailed,
                    $"{spec.Tool}: '{main.Name}' changed neither volume nor faces.", Hint(spec));
                break;
        }
        if (spec.Volume != VolumeRule.Any) checks.Add("volume");

        if (intent is not null)
        {
            var problems = intent(main, after, checks).ToList();
            if (problems.Count > 0)
                Fail(ctx, doc, before, created, keepOnFailure, ErrorCodes.VerifyFailed,
                    $"{spec.Tool}: '{main.Name}' doesn't match the request: {string.Join("; ", problems)}.", Hint(spec));
        }
        return new FeatureOutcome(main, created, before, after, checks, spec.Volume);
    }

    /// <summary>
    /// SOLIDWORKS names some features it makes through the API "-1", "-2" (a body delete, a body move/copy): each is renamed
    /// to what its own UI calls it, with the first free number. A name the caller asked for is given after this, so it wins.
    /// True when one was renamed.
    /// </summary>
    public static bool NameDefaults(IModelDoc2 doc, IReadOnlyList<IFeature> created)
    {
        var unnamed = created.Where(f => System.Text.RegularExpressions.Regex.IsMatch(f.Name ?? "", "^-[0-9]+$")).ToList();
        if (unnamed.Count == 0) return false;
        var taken = Snapshot.Take(doc).Features.Values.Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var f in unnamed)
        {
            string type = f.GetTypeName2();
            string stem = type.Contains("Delete", StringComparison.Ordinal) ? "Body-Delete"
                : type.Contains("MoveCopy", StringComparison.Ordinal) ? "Body-Move/Copy" : type;
            int n = 1;
            while (taken.Contains(stem + n)) n++;
            f.Name = stem + n;
            taken.Add(f.Name);
        }
        return true;
    }

    /// <summary>Rolls back (unless <paramref name="keep"/>) and throws <paramref name="code"/>.</summary>
    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    public static void Fail(SwContext ctx, IModelDoc2 doc, Snapshot before, IReadOnlyList<IFeature> created, bool keep,
        string code, string message, string? hint)
    {
        if (keep)
            throw new SwException(code, message + KeptSuffix, hint);
        string rb = Rollback(ctx, doc, before);
        throw new SwException(code, message + " " + rb, hint);
    }

    /// <summary>Deletes every feature created since <paramref name="before"/>; returns a one-line report.</summary>
    public static string Rollback(SwContext ctx, IModelDoc2 doc, Snapshot before)
    {
        var removed = new List<string>();
        for (int pass = 0; pass < 3; pass++)
        {
            var now = ComArgs.Objects<IFeature>((object?)doc.FeatureManager.GetFeatures(true));
            var extra = now.Where(f => { try { return !before.Features.ContainsKey(f.GetID()); } catch { return false; } }).ToList();
            if (extra.Count == 0) break;
            doc.ClearSelection2(true);
            foreach (var f in extra)
            {
                removed.Add(f.Name);
                f.Select2(true, 0);
            }
            // Feature only: a sketch that existed before (absorbed by the new feature) comes back for a retry.
            doc.Extension.DeleteSelection2(0);
            doc.ClearSelection2(true);
        }
        // S247: a folder or system node SOLIDWORKS remade under a new id (feature_list does not show them) is not a feature
        // the call left; it read "Rollback incomplete: 1 new feature(s) remain" with none in the tree.
        var left = Snapshot.Take(doc).Features.Where(kv => !before.Features.ContainsKey(kv.Key)).Select(kv => kv.Value).ToList();
        return RollbackReport.Line(removed, left.Select(f => (Named(f, x => x.Name), Named(f, x => x.GetTypeName2()))).ToList(), Tree.SystemTypes);

        static string Named(IFeature f, Func<IFeature, string> read)
        {
            try { return read(f) ?? "?"; }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex) && ex is System.Runtime.InteropServices.COMException) { return "?"; }
        }
    }

    /// <summary>
    /// The swFeatureError_e name of a rebuild error. <paramref name="type"/>: the feature's GetTypeName2; a mate's code
    /// outside the enum's swFeatureErrorMate* names is not named by the enum (S76: SOLIDWORKS 2023 gives 51,
    /// swSketchErrorExtRefFail, to a mate it cannot satisfy, VERIFIED live: a distance between two fixed parts set to a
    /// value they do not have, and a mate on a child of a subassembly made rigid).
    /// </summary>
    public static string ErrorName(int code, string? type = null)
    {
        string? name = Enum.IsDefined(typeof(swFeatureError_e), code) ? ((swFeatureError_e)code).ToString() : null;
        if (type is null || !type.StartsWith("Mate", StringComparison.Ordinal) || type == "MateGroup"
            || name?.StartsWith("swFeatureErrorMate", StringComparison.Ordinal) == true)
            return name ?? code.ToString();
        return code == 51 ? "mate not satisfied" : code.ToString();
    }

    private static string? Hint(FeatureSpec spec) => spec.Tool switch
    {
        "feature_extrude" => "For a cut, the direction may point away from the material (use direction 'auto', the default, or " +
                             "through_all_both); for a boss, check that the profile is closed and the depth positive, and that the boss does not meet a body " +
                             "it merges into along an edge only (a line, no face shared: non-manifold; overlap a face instead).",
        "feature_fillet" => "A radius too large for the adjacent faces fails; try a smaller radius or fewer edges.",
        _ => null,
    };

    /// <summary>
    /// Builds the standard result of a feature tool. <paramref name="alsoFaces"/>: newFaces lists the faces of the
    /// features in alsoCreated too, after the main feature's (feature_chamfer: an edge moved to a chamfer of its own, S75).
    /// </summary>
    public static FeatureResult Result(SwContext ctx, IModelDoc2 doc, FeatureOutcome o, string? consumedSketch = null,
        Vec3? direction = null, IReadOnlyList<ResolvedInfo>? resolved = null, IReadOnlyList<PlacementSketch>? placementSketches = null,
        bool alsoFaces = false)
    {
        ReportWarnings(ctx); // after the call's rename: the feature is named as the caller asked
        WarnSuppressedElsewhere(ctx, doc, o.Main);
        WarnJoinedBodies(ctx, doc, o);
        double dv = o.After.Volume - o.Before.Volume;
        var alsoFeats = o.Created.Where(f => !ReferenceEquals(f, o.Main) && !IsSubFeatureOf(f, o.Main)).ToList();
        var faces = Describe.FeatureFaces(ctx, doc, o.Main, 12, out int faceTotal);
        if (alsoFaces)
            foreach (var f in alsoFeats)
            {
                faces.AddRange(Describe.FeatureFaces(ctx, doc, f, Math.Max(0, 12 - faces.Count), out int n));
                faceTotal += n;
            }
        int err = o.Main.GetErrorCode2(out bool warn);
        var also = alsoFeats.Select(f => new FeatureRef { Name = f.Name, Type = f.GetTypeName2() }).ToList();
        return new FeatureResult
        {
            Doc = ctx.Title(doc),
            Feature = new FeatureRef { Name = o.Main.Name, Type = o.Main.GetTypeName2(), Error = err == 0 ? null : err, Warning = warn ? true : null },
            AlsoCreated = also.Count == 0 ? null : also,
            ConsumedSketch = consumedSketch,
            DirectionModel = direction is Vec3 d ? Units.Unit(d) : null,
            Verified = new Verified
            {
                VolumeDeltaMm3 = Units.Mm3(dv),
                AreaDeltaMm2 = Units.Mm2(o.After.Area - o.Before.Area),
                BodyCountDelta = o.After.Bodies - o.Before.Bodies,
                FaceCountDelta = o.After.Faces - o.Before.Faces,
                Material = dv > VolEps ? "added" : dv < -VolEps ? "removed" : "none",
                Checks = o.Checks.Count == 0 ? null : o.Checks,
            },
            Model = o.After.ToState(),
            NewFaces = faces,
            NewFaceCount = faceTotal,
            Dimensions = Dimensions(o.Main),
            PlacementSketches = placementSketches,
            Resolved = resolved,
        };
    }

    /// <summary>
    /// S84 (b): reports the rebuild warnings <see cref="CheckCore"/> deferred, read after a rebuild and named as the
    /// features are called now. A feature taken back since (a pattern redone in the other sense, a failed attempt) or
    /// whose warning the rebuild cleared is left out (<see cref="RebuildWarnings.Lines"/>). Called by
    /// <see cref="Result"/>, which tools call after their rename, and at the end of every call for the rest.
    /// </summary>
    public static void ReportWarnings(SwContext ctx)
    {
        if (ctx.DeferredWarnings.Count == 0) return;
        var deferred = ctx.DeferredWarnings.ToList();
        ctx.DeferredWarnings.Clear();
        foreach (var g in deferred.GroupBy(p => p.Doc))
        {
            var d = g.Key;
            var ids = g.Select(p => p.Id).ToList();
            var now = Services.FeatureManagementService.ErrorMap(d);
            if (ids.Any(now.ContainsKey))
            {
                using var prefs = ctx.SystemPrefs();
                prefs.Toggle(Prefs.SystemPrefIds.ShowErrorsEveryRebuild, false); // the What's Wrong box is modal
                d.ForceRebuild3(false);
                now = Services.FeatureManagementService.ErrorMap(d);
            }
            var states = now.ToDictionary(kv => kv.Key, kv => new RebuildState(kv.Value.Name, kv.Value.Code, kv.Value.Warning,
                ErrorName(kv.Value.Code, kv.Value.Type)));
            foreach (var line in RebuildWarnings.Lines(ids, states)) ctx.Warn(line);
        }
    }

    /// <summary>
    /// S283: a new feature comes in suppressed in the configurations set to suppress new features
    /// (IConfiguration.SuppressNewFeatures; the default part template's first configuration is, VERIFIED 2026-12-21), the
    /// result reading ok with no word. Each other configuration's state is read (IsSuppressed2, one name at a time, as
    /// S229 does for mates) and the ones it is suppressed in are named in a warning.
    /// </summary>
    private static void WarnSuppressedElsewhere(SwContext ctx, IModelDoc2 doc, IFeature main)
    {
        try
        {
            string current = doc.ConfigurationManager?.ActiveConfiguration?.Name ?? "";
            var others = doc.ConfigNames().Where(n => !string.Equals(n, current, StringComparison.Ordinal)).ToList();
            if (others.Count == 0) return;
            const int Specify = (int)swInConfigurationOpts_e.swSpecifyConfiguration;
            var off = others.Where(n => SwExt.Bools((object?)main.IsSuppressed2(Specify, new[] { n })) is [true]).ToList();
            if (off.Count == 0) return;
            bool set = off.All(n => (object?)doc.GetConfigurationByName(n) is IConfiguration c && c.SuppressNewFeatures);
            ctx.Warn($"Suppressed in {string.Join(", ", off.Select(n => $"'{n}'"))}{(set ? ": set to suppress new features" : "")}. " +
                     "feature_suppress_set {configs:'all'} unsuppresses it there.");
        }
        catch (System.Runtime.InteropServices.COMException ex) when (!ComArgs.IsDisconnect(ex)) { /* not read: no word, not a wrong one */ }
    }

    /// <summary>
    /// S225: a merged boss joins every body it reaches, the result reading only a lower body count. When the solid bodies
    /// are fewer than before it, the ones gone (no body of that name and volume is left) and the ones in their place are named.
    /// </summary>
    private static void WarnJoinedBodies(SwContext ctx, IModelDoc2 doc, FeatureOutcome o)
    {
        if (o.Rule != VolumeRule.Increase || o.After.SolidBodies >= o.Before.SolidBodies) return;
        var left = Snapshot.Take(doc).Solid.ToList();
        var gone = new List<string>();
        foreach (var b in o.Before.Solid)
        {
            int same = left.FindIndex(a => a.Name == b.Name && Math.Abs(a.Volume - b.Volume) <= VolEps);
            if (same < 0) gone.Add(b.Name);
            else left.RemoveAt(same);
        }
        // A part gives its bodies in an order that differs from one part to the next, though they were made alike
        // (VERIFIED 2026-12-24): they are named in the order of the features they are called after, the tree's.
        var tree = o.Before.Features.Values.Select(Name).ToList();
        ctx.Warn($"'{o.Main.Name}' joined bodies {Names(gone.OrderBy(Place))} (their names before it), now {Names(left.Select(a => a.Name))}.");

        int Place(string body)
        {
            int i = tree.IndexOf(System.Text.RegularExpressions.Regex.Replace(body, @"\[\d+\]$", "")); // "Split1[2]"
            return i < 0 ? int.MaxValue : i;
        }
        static string? Name(IFeature f)
        {
            try { return f.Name; }
            catch (System.Runtime.InteropServices.COMException ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
        }
        static string Names(IEnumerable<string> names) => string.Join(", ", names.Select(n => $"'{n}'"));
    }

    private static bool IsSubFeatureOf(IFeature f, IFeature parent)
    {
        foreach (var c in Tree.Children(parent))
            if (c.GetID() == f.GetID()) return true;
        return false;
    }

    /// <summary>The feature's dimensions (D1@Boss-Extrude1 …) with values in mm / deg / count / scalar.</summary>
    public static List<DimensionInfo> Dimensions(IFeature f)
    {
        var list = new List<DimensionInfo>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        object? dd = f.GetFirstDisplayDimension();
        int guard = 0;
        Dictionary<string, HashSet<string>>? offsets = null;
        while (dd is IDisplayDimension disp && guard++ < 200)
        {
            // S123: a dimension can come up twice in the feature's chain of display dimensions (a sketch chamfer's); list it once.
            var dim = disp.GetDimension2(0);
            if (dim is not null && seen.Add(dim.FullName))
                list.Add(Dimension(dim, IsConvertOffset(disp, dim, ref offsets) ? ConvertOffsetRole : null));
            dd = f.GetNextDisplayDimension(disp);
        }
        return list.Count > 0 && f.GetTypeName2() == "LPattern" ? PatternRoles(f, list) : list;
    }

    /// <summary>S147: the role of a converted face loop's offset from the face's edges.</summary>
    public const string ConvertOffsetRole = "convert_offset";

    /// <summary>
    /// S147: Convert Entities of a face ties the loop to the face's edges by an offset-edge relation of 0, with a dimension
    /// SOLIDWORKS makes and hides (VERIFIED 2026-12-09: the relation's GetDisplayDimension, its annotation hidden; a converted
    /// edge gets a use-edge relation and none). Only a hidden dimension is looked up, the relations read once per sketch.
    /// </summary>
    private static bool IsConvertOffset(IDisplayDimension disp, IDimension dim, ref Dictionary<string, HashSet<string>>? offsets)
    {
        try
        {
            if (disp.SkAnnotation() is not { } ann || ann.Visible != (int)swAnnotationVisibilityState_e.swAnnotationHidden) return false;
            if ((object?)dim.GetFeatureOwner() is not IFeature owner || owner.Specific() is not ISketch sk) return false;
            offsets ??= new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            if (!offsets.TryGetValue(owner.Name, out var names))
            {
                offsets[owner.Name] = names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (sk.RelationManager is ISketchRelationManager rm)
                    foreach (var r in rm.SkRelations((int)swSketchRelationFilterType_e.swAll))
                        if (r.GetRelationType() == (int)swConstraintType_e.swConstraintType_OFFSETEDGE &&
                            (object?)r.GetDisplayDimension() is IDisplayDimension rd && rd.GetDimension2(0) is { } rdim)
                            names.Add(rdim.FullName);
            }
            return names.Contains(dim.FullName);
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return false; }
    }

    /// <summary>S146: a linear pattern's dimensions with their roles (count1, spacing1, count2, spacing2), read from its definition.</summary>
    private static List<DimensionInfo> PatternRoles(IFeature f, List<DimensionInfo> dims)
    {
        try
        {
            if ((object?)f.GetDefinition() is not ILinearPatternFeatureData p) return dims;
            bool two = p.IsDirection2Specified();
            return LinearPatternRoles.Apply(dims, p.D1TotalInstances, Units.Mm(p.D1Spacing),
                two ? p.D2TotalInstances : null, two ? Units.Mm(p.D2Spacing) : null);
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return dims; }
    }

    public static DimensionInfo Dimension(IDimension dim, string? role = null)
    {
        int type = dim.GetType();
        var tol = Services.FeatureManagementService.ReadTolerance(dim, type);
        return new DimensionInfo
        {
            Name = ShortName(dim.FullName),
            Value = Services.FeatureManagementLogic.FromApi(type, dim.SystemValue),
            Unit = Services.FeatureManagementLogic.UnitOf(type),
            Driven = dim.DrivenState == (int)swDimensionDrivenState_e.swDimensionDriven ? true : null,
            Tolerance = tol is { Type: not "none" } ? tol : null,
            Role = role,
        };
    }

    /// <summary>"D1@Boss-Extrude1@Part1.Part" → "D1@Boss-Extrude1" (the name IModelDoc2.Parameter and dimension_set take).</summary>
    public static string ShortName(string fullName)
    {
        var parts = fullName.Split('@');
        if (parts.Length >= 3 && (parts[^1].EndsWith(".Part", StringComparison.OrdinalIgnoreCase) ||
                                  parts[^1].EndsWith(".Assembly", StringComparison.OrdinalIgnoreCase) ||
                                  parts[^1].EndsWith(".Drawing", StringComparison.OrdinalIgnoreCase)))
            return string.Join('@', parts[..^1]);
        return fullName;
    }
}
