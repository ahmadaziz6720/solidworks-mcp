using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;

namespace SolidWorksMcp.Core.Services;

/// <summary>S183: a component whose placement, or whose part's shape, a solve changed (mm, degrees).</summary>
public sealed class AsmComponentChange
{
    /// <summary>The full name ("sub-1/part-1" for one that changed inside its subassembly).</summary>
    public required string Component { get; init; }
    /// <summary>True for one the call named.</summary>
    public bool? Named { get; init; }
    /// <summary>With a changed placement: its origin now and before, assembly mm.</summary>
    public double[]? OriginMm { get; init; }
    public double[]? WasOriginMm { get; init; }
    public double? TurnedDeg { get; init; }
    /// <summary>With a changed shape (a part with external references, e.g. in-context features): its volume now and before.</summary>
    public double? VolumeMm3 { get; init; }
    public double? WasVolumeMm3 { get; init; }
    /// <summary>With a changed shape: its bodies' box in the part's own coordinates, when that changed.</summary>
    public BoxMm? PartBox { get; init; }
    public BoxMm? WasPartBox { get; init; }
}

public sealed partial class AssemblyService
{
    /// <summary>How many changed components a result lists; the rest are counted.</summary>
    private const int ChangesListed = 20;

    /// <summary>
    /// S183: what a solve can change without a word: every component's placement at every level, and the shape of the parts
    /// with external references (their bodies' volume and box), which a move of another component can rebuild.
    /// </summary>
    internal sealed record AsmReading(List<IComponent2> Components, List<(string Name, string? Parent, double[] Raw)> Places,
        Dictionary<string, AsmMath.Shape> Shapes);

    /// <summary>
    /// Reads the assembly once: about four COM calls a component, three with <paramref name="like"/>, the reading before the
    /// change, whose parts with external references are read again without looking for them.
    /// </summary>
    internal static AsmReading ReadState(IAssemblyDoc asm, AsmReading? like = null)
    {
        var comps = asm.Components(false);
        var places = Placements(comps);
        List<(IComponent2 C, string Name)> inContext;
        if (like is not null)
            inContext = [.. comps.Select((c, i) => (c, places[i].Name)).Where(x => like.Shapes.ContainsKey(x.Name))];
        else
            // A lightweight or suppressed component gives no document; an instance that does answers for its file.
            inContext = [.. comps.Select((c, i) => (C: c, places[i].Name, Path: Safe(() => c.GetPathName(), "") ?? ""))
                .Where(x => x.Path.EndsWith(".sldprt", StringComparison.OrdinalIgnoreCase))
                .GroupBy(x => x.Path, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Select(x => Safe(() => x.C.AsmModelDoc(), null)).FirstOrDefault(m => m is not null) is { } part &&
                            Safe(() => part.Extension.ListExternalFileReferencesCount(), 0) > 0)
                .SelectMany(g => g.Select(x => (x.C, x.Name)))];
        // Instances of one part in one configuration have one shape: read once.
        var read = new Dictionary<string, AsmMath.Shape?>(StringComparer.OrdinalIgnoreCase);
        var shapes = new Dictionary<string, AsmMath.Shape>(StringComparer.OrdinalIgnoreCase);
        foreach (var (c, name) in inContext)
        {
            string key = $"{CompPath(c)}|{Safe(() => c.ReferencedConfiguration, "")}";
            if (!read.TryGetValue(key, out var shape)) read[key] = shape = Safe(() => ShapeOf(c), null);
            if (shape is not null) shapes[name] = shape;
        }
        return new AsmReading(comps, places, shapes);
    }

    private static AsmMath.Shape? ShapeOf(IComponent2 c)
    {
        var solids = c.Bodies(swBodyType_e.swSolidBody);
        var boxes = solids.Concat(c.Bodies(swBodyType_e.swSheetBody)).Select(b => b.Box()).Where(b => b.Length == 6).ToList();
        if (boxes.Count == 0) return null;
        return new AsmMath.Shape(solids.Sum(b => b.MassOfBody() is { Length: > 3 } mp ? mp[3] : 0),
            [.. Enumerable.Range(0, 6).Select(i => i < 3 ? boxes.Min(b => b[i]) : boxes.Max(b => b[i]))]);
    }

    /// <summary>
    /// S183: compares two readings. Returns the changed components, the farthest moved first, at most
    /// <see cref="ChangesListed"/> with the rest counted, and warns of what the call did not name that moved, and of every
    /// part that changed shape, by more than 1 mm or 1 % (<see cref="AsmMath.Far"/>).
    /// </summary>
    /// <param name="what">What did it, as the warnings say it: "mate", "move", "rebuild".</param>
    /// <param name="named">The components the call named.</param>
    /// <param name="tellNamed">False leaves the placement of those out: the call's own result gives it.</param>
    internal static (IReadOnlyList<AsmComponentChange>? Rows, int? More) TellChanges(SwContext ctx, AsmReading before, AsmReading after,
        string what, IReadOnlyCollection<string> named, bool tellNamed = true)
    {
        var was = PlacementMap(before.Places);
        var now = PlacementMap(after.Places);
        bool Named(string n) => named.Any(x => Eq(x, n));
        var moved = AsmMath.Moved(was, after.Places, PosTol)
            .Where(n => was[n].Raw.Length >= 13 && now[n].Raw.Length >= 13 && (tellNamed || !Named(n))).ToList();
        var reshaped = after.Shapes.Where(x => before.Shapes.TryGetValue(x.Key, out var s0) && AsmMath.Reshaped(s0, x.Value)).Select(x => x.Key).ToList();
        if (moved.Count == 0 && reshaped.Count == 0) return (null, null);

        var comps = after.Components.Zip(after.Places).ToDictionary(x => x.Second.Name, x => x.First, StringComparer.OrdinalIgnoreCase);
        var shifts = new Dictionary<string, (double Shift, bool Far)>(StringComparer.OrdinalIgnoreCase);
        foreach (string n in moved)
        {
            var box = Safe(() => comps[n].AsmCompBox(), []);
            bool inParent = was[n].Parent is { } p && was.ContainsKey(p) && now.ContainsKey(p);
            double shift = AsmMath.Shift(was[n].Raw, now[n].Raw, inParent ? was[was[n].Parent!].Raw : null, inParent ? now[was[n].Parent!].Raw : null, box);
            shifts[n] = (shift, AsmMath.Far(shift, box));
        }
        var far = moved.Where(n => shifts[n].Far && !Named(n)).OrderByDescending(n => shifts[n].Shift).ToList();
        if (far.Count > 0) ctx.Warn(AsmMath.MovedNote(what, [.. far.Select(n => (n, was[n].Raw, now[n].Raw))]));
        var changedShape = reshaped.Where(n => AsmMath.FarShape(before.Shapes[n], after.Shapes[n])).ToList();
        if (changedShape.Count > 0) ctx.Warn(AsmMath.ReshapedNote(what, [.. changedShape.Select(n => (n, before.Shapes[n], after.Shapes[n]))]));

        var all = reshaped.Concat(moved).Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(n => changedShape.Contains(n) || far.Contains(n)).ThenByDescending(n => shifts.TryGetValue(n, out var s) ? s.Shift : 0).ToList();
        var rows = all.Take(ChangesListed).Select(n =>
        {
            bool place = shifts.ContainsKey(n), shape = reshaped.Contains(n);
            var (s0, s1) = shape ? (before.Shapes[n], after.Shapes[n]) : (null, null);
            bool box = shape && AsmMath.BoxShift(s0!, s1!) > PosTol;
            double turned = place ? AsmMath.TurnedDeg(was[n].Raw, now[n].Raw) : 0;
            return new AsmComponentChange
            {
                Component = n,
                Named = Named(n) ? true : null,
                OriginMm = place ? Units.Mm(new Xform(now[n].Raw).Translation) : null,
                WasOriginMm = place ? Units.Mm(new Xform(was[n].Raw).Translation) : null,
                TurnedDeg = turned > 0 ? turned : null,
                VolumeMm3 = shape ? Units.Mm3(s1!.Volume) : null,
                WasVolumeMm3 = shape ? Units.Mm3(s0!.Volume) : null,
                PartBox = box ? BoxMm.FromMeters(s1!.Box) : null,
                WasPartBox = box ? BoxMm.FromMeters(s0!.Box) : null,
            };
        }).ToList();
        return (rows, all.Count > rows.Count ? all.Count - rows.Count : null);
    }

    /// <summary>
    /// The reading around a rebuild: null for a part or drawing, and when the assembly cannot be read (warned of: a check,
    /// not the call's work).
    /// </summary>
    internal static AsmReading? ReadStateOrNull(SwContext ctx, IModelDoc2 d, AsmReading? like = null)
    {
        if (d is not IAssemblyDoc asm || d.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY) return null;
        try { return ReadState(asm, like); }
        catch (COMException e) when (!ComArgs.IsDisconnect(e))
        {
            ctx.Warn($"The components could not be read ({e.Message}), so what the rebuild moved is not told; asm_component_list shows where they are.");
            return null;
        }
    }
}
