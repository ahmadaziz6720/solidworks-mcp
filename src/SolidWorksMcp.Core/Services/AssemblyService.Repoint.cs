using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

public sealed partial class AssemblyService
{
    /// <summary>S259: a face a mate took on a part about to be replaced, in that part's coordinates; null: not a face (<see cref="What"/>).</summary>
    private sealed record HeldFace(FaceAt? Face, string What);

    /// <summary>S259: a mate as it stood before the replace. Held: by entity index, what it took on the replaced part.</summary>
    private sealed record HeldMate(string Name, int Type, int Alignment, double? Value, bool Suppressed, Dictionary<int, HeldFace> Held,
        Dictionary<string, double> ByConfig, List<string> SuppressedIn);

    private static IDimension? MateDimension(IFeature f) =>
        (object?)f.GetFirstDisplayDimension() is IDisplayDimension dd ? dd.GetDimension2(0) : null;

    /// <summary>The configurations of several the mate is suppressed in.</summary>
    private static List<string> SuppressedIn(IFeature f, string[] configs) => configs.Length < 2 ? [] :
        [.. configs.Where(cfg => Safe(() => SwExt.Bools((object?)f.IsSuppressed2((int)swInConfigurationOpts_e.swSpecifyConfiguration, new[] { cfg })), []) is [true])];

    /// <summary>
    /// The mate's own value (m, rad) in each configuration of several; one that has none of its own reads 0 and is left out.
    /// </summary>
    private static Dictionary<string, double> MateValues(IFeature f, string[] configs)
    {
        var map = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        if (configs.Length > 1 && Safe(() => MateDimension(f), null) is { } dim)
            foreach (var cfg in configs)
                if (Safe(() => ComArgs.Doubles((object?)dim.GetSystemValue3((int)swInConfigurationOpts_e.swSpecifyConfiguration, new[] { cfg })), []) is { Length: > 0 } v && v[0] != 0)
                    map[cfg] = v[0];
        return map;
    }

    private static double? MateValue(IFeature f) =>
        Safe(() => FeatureVerifier.Dimensions(f), new List<DimensionInfo>()).FirstOrDefault(x => x.Unit is "mm" or "deg")?.Value;

    /// <summary>
    /// S259: what each good mate takes on the components <paramref name="names"/>, read before they are replaced: SOLIDWORKS
    /// re-attaches by the faces' ids, and an entity it loses reads as nothing afterwards (VERIFIED).
    /// </summary>
    private static List<HeldMate> HeldMates(IModelDoc2 d, IReadOnlyCollection<string> names)
    {
        var list = new List<HeldMate>();
        var configs = d.ConfigNames();
        foreach (var m in Mates(d))
        {
            if (MateError(m).Error != 0) continue;
            var held = new Dictionary<int, HeldFace>();
            var ents = MateEntities(m.Mate);
            for (int i = 0; i < ents.Count; i++)
            {
                if (EntityComponent(ents[i]) is not IComponent2 c || !names.Any(n => Eq(n, c.Name2))) continue;
                int k = i;
                object? r = Safe<object?>(() => ents[k].Reference, null);
                held[i] = r is IFace2 f && Safe(() => FaceAtPlace(f, Topology.InteriorPoint(f)), null) is FaceAt at
                    ? new HeldFace(at, at.Kind)
                    : new HeldFace(null, r switch { IFace2 => "face of another shape", IEdge => "edge", IVertex => "vertex", _ => "plane, axis or point" });
            }
            if (held.Count > 0)
                list.Add(new HeldMate(m.Name, Safe(() => m.Mate.Type, -1), Safe(() => m.Mate.Alignment, -1), MateValue(m.Feature),
                    Safe(() => m.Feature.IsSuppressed(), false), held, MateValues(m.Feature, configs), SuppressedIn(m.Feature, configs)));
        }
        return list;
    }

    /// <summary>The face as it stands at <paramref name="p"/>; null for a shape two parts are not compared by.</summary>
    private static FaceAt? FaceAtPlace(IFace2 f, Vec3 p)
    {
        var g = Topology.Describe(f);
        if (g.Surface is not ("plane" or "cylinder" or "cone" or "sphere")) return null;
        return new FaceAt(g.Surface, p, Topology.OutwardNormal(f, g, p), g.AxisOrigin, g.Axis);
    }

    private static bool StandsAt(IFace2 f, FaceAt want) =>
        Topology.DistanceToFace(f, want.At) <= PosTol && FaceAtPlace(f, want.At) is FaceAt x && want.SamePlace(x);

    /// <summary>
    /// S259: the mates the replacement left in error are taken to the face at the same place of the new part: the only one of
    /// the same kind through the same point, facing the same way, about the same axis. ModifyDefinition keeps the rest of the
    /// mate (VERIFIED). Each is read back: no error, its type, alignment and value, and nothing moved. Returns those that hold,
    /// why each of the others does not, and those whose alignment was swapped with the axis of the new face.
    /// </summary>
    private static (List<string> Done, List<string> Left, List<string> Swapped) Repoint(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm, List<HeldMate> before,
        Dictionary<string, (string? Parent, double[] Raw)> placed0)
    {
        var done = new List<string>();
        var left = new List<string>();
        var took = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var faces = new Dictionary<string, List<IFace2>>(StringComparer.OrdinalIgnoreCase);
        List<IFace2> FacesOf(IComponent2 c)
        {
            if (!faces.TryGetValue(c.Name2, out var l))
                faces[c.Name2] = l = c.Bodies(swBodyType_e.swSolidBody).Concat(c.Bodies(swBodyType_e.swSheetBody)).SelectMany(b => b.Faces()).ToList();
            return l;
        }
        var mates = Mates(d).GroupBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        bool changed = false;

        string? One(HeldMate was, MateFeat m, List<IMateEntity2> ents, List<KeyValuePair<int, HeldFace>> lost)
        {
            object? def = m.Feature.GetDefinition();
            var objs = ((MateFaces(def) as Array)?.Cast<object?>() ?? []).ToArray();
            if (objs.Length != 2 || ents.Count != 2) return $"a {AsmParse.MateTypeName(was.Type)} mate is not taken over";
            bool turned = false;
            foreach (var (i, h) in lost)
            {
                if (h.Face is not FaceAt want) return $"it took a {h.What}; only a flat, round or spherical face is taken over";
                if (EntityComponent(ents[i]) is not IComponent2 c) return "its component is gone";
                var hits = FacesOf(c).Where(f => StandsAt(f, want)).ToList();
                string at = $"the {want.Kind} at [{Pt(want.At)}] in '{c.Name2}'";
                if (hits.Count == 0) return $"no face like {at}";
                if (hits.Count > 1) return $"{hits.Count} faces like {at}";
                objs[i] = hits[0];
                if (want.Turned(FaceAtPlace(hits[0], want.At)!)) turned = !turned;
            }
            if (objs.Any(o => o is null)) return "it lost an entity of another component too";
            var prior = AsmMath.Moved(placed0, Placements(asm), PosTol);
            List<string> Moved() => AsmMath.Moved(placed0, Placements(asm), PosTol).Except(prior, StringComparer.OrdinalIgnoreCase).ToList();
            int status = 0;
            // ErrorStatus is read, and the mate never unsuppressed to try it: S254's trap.
            bool Take(int to)
            {
                changed = true;
                if (!SetMateFaces(def, ComArgs.DispatchArray(objs.OfType<object>()), to) || !m.Feature.ModifyDefinition(def, d, null)) return false;
                status = ((IMateFeatureData)def!).ErrorStatus;
                return true;
            }
            bool Bad() => status != (int)swAddMateError_e.swAddMateError_NoError || MateError(m).Error != 0;
            // An axis that runs the other way turns the component round unless the alignment is swapped with it (VERIFIED,
            // concentric); a tangent mate's is the side of the round face, and stays.
            const int Aligned = (int)swMateAlign_e.swMateAlignALIGNED, Anti = (int)swMateAlign_e.swMateAlignANTI_ALIGNED;
            int swapped = was.Alignment switch { Aligned => Anti, Anti => Aligned, _ => was.Alignment }; // two round faces at a distance: neither
            int al = turned && was.Type != (int)swMateType_e.swMateTANGENT ? swapped : was.Alignment;
            if (!Take(al)) return "SOLIDWORKS did not take the face at the same place";
            if (turned && swapped != was.Alignment && (Bad() || Moved().Count > 0) && Take(al = al == swapped ? was.Alignment : swapped)) RestoreMoved(ctx, d, asm, placed0);
            const string Taken = "taken to the face at the same place, ";
            string? wrong = Bad() ? $"in error: {(MateError(m).Error is var err && err != 0 ? FeatureVerifier.ErrorName(err, "Mate") : AsmParse.MateStatus(status))}" : null;
            var moved = Moved();
            if (moved.Count > 0)
            {
                // What it lost cannot be given back to it, so it is suppressed: the assembly stays where it stood.
                m.Feature.SetSuppression2((int)swFeatureSuppressionAction_e.swSuppressFeature, (int)swInConfigurationOpts_e.swAllConfiguration, null);
                return $"{Taken}it moved {string.Join(", ", moved.Take(5))}, so it was suppressed.{RestoreMoved(ctx, d, asm, placed0)}".TrimEnd('.');
            }
            if (wrong is not null) return Taken + wrong;
            took[was.Name] = al; // a perpendicular mate's definition has none
            return null;
        }

        foreach (var was in before)
        {
            if (!mates.TryGetValue(was.Name, out var m)) continue; // removed: told by the caller
            var ents = MateEntities(m.Mate);
            bool failed = MateError(m).Error != 0;
            // Lost, or in error on another face: a part modelled anew can have the old one's face ids on other faces.
            var lost = was.Held.Where(h => h.Key < ents.Count && Safe<object?>(() => ents[h.Key].Reference, null) switch
            {
                null => true,
                IFace2 f => failed && h.Value.Face is FaceAt want && !StandsAt(f, want),
                _ => false,
            }).ToList();
            if (!failed && (!was.Suppressed || lost.Count == 0)) continue;
            string? why;
            try
            {
                why = was.Suppressed ? "suppressed, and it lost what it took"
                    : lost.Count == 0 ? "it kept what it took, which stands elsewhere or is not a face"
                    : One(was, m, ents, lost);
            }
            catch (COMException e) when (!ComArgs.IsDisconnect(e)) { why = e.Message; }
            if (why is null) done.Add(was.Name);
            else left.Add($"{was.Name} ({why})");
        }
        if (changed) d.EditRebuild3();
        // Read again after the rebuild: a mate read before it gives its old alignment, and a later one may have broken it.
        var fresh = Mates(d);
        foreach (var was in before.Where(b => done.Contains(b.Name)))
        {
            if (fresh.FirstOrDefault(x => Eq(x.Name, was.Name)) is not { } m) continue;
            // ModifyDefinition gives the other configurations the active one's value and state, seen only when they are next
            // activated: until then they read as before, so each is set again whatever it reads (VERIFIED).
            string[] cfgs = [.. was.ByConfig.Keys];
            List<string> Off() => MateValues(m.Feature, cfgs).Where(x => Math.Abs(x.Value - was.ByConfig[x.Key]) > 1e-9).Select(x => x.Key).ToList();
            foreach (var cfg in cfgs)
                MateDimension(m.Feature)?.SetSystemValue3(was.ByConfig[cfg], (int)swSetValueInConfiguration_e.swSetValue_InSpecificConfigurations, new[] { cfg });
            foreach (var cfg in was.SuppressedIn)
                m.Feature.SetSuppression2((int)swFeatureSuppressionAction_e.swSuppressFeature, (int)swInConfigurationOpts_e.swSpecifyConfiguration, new[] { cfg });
            double? now = MateValue(m.Feature);
            string? why = MateError(m).Error != 0 ? "in error after the rebuild"
                : Off() is { Count: > 0 } off ? $"its value in configuration {string.Join(", ", off)} was not kept"
                : m.Mate.Type == was.Type && (m.Mate.Alignment == took[was.Name] || was.Type == (int)swMateType_e.swMatePERPENDICULAR) && Math.Abs((now ?? 0) - (was.Value ?? 0)) <= 1e-6 ? null
                : $"it reads {AsmParse.MateTypeName(m.Mate.Type)}, {AsmParse.AlignmentName(m.Mate.Alignment)}{(now is null ? "" : $", {now}")}, was " +
                  $"{AsmParse.MateTypeName(was.Type)}, {AsmParse.AlignmentName(was.Alignment)}{(was.Value is null ? "" : $", {was.Value}")}";
            if (why is null) continue;
            done.Remove(was.Name);
            left.Add($"{was.Name} (taken to the face at the same place, {why})");
        }
        return (done, left, [.. before.Where(b => done.Contains(b.Name) && took[b.Name] != b.Alignment && b.Type != (int)swMateType_e.swMatePERPENDICULAR).Select(b => b.Name)]);
    }

    /// <summary>The entities of the mates of two faces that are taken over; null for any other type.</summary>
    private static object? MateFaces(object? def) => def switch
    {
        ICoincidentMateFeatureData x => x.EntitiesToMate,
        IConcentricMateFeatureData x => x.EntitiesToMate,
        IParallelMateFeatureData x => x.EntitiesToMate,
        IPerpendicularMateFeatureData x => x.EntitiesToMate,
        ITangentMateFeatureData x => x.EntitiesToMate,
        IDistanceMateFeatureData x => x.EntitiesToMate,
        IAngleMateFeatureData x => x.EntitiesToMate,
        _ => null,
    };

    private static bool SetMateFaces(object? def, object faces, int align)
    {
        switch (def)
        {
            case ICoincidentMateFeatureData x: x.EntitiesToMate = faces; x.MateAlignment = align; return true;
            case IConcentricMateFeatureData x: x.EntitiesToMate = faces; x.MateAlignment = align; return true;
            case IParallelMateFeatureData x: x.EntitiesToMate = faces; x.MateAlignment = align; return true;
            case IPerpendicularMateFeatureData x: x.EntitiesToMate = faces; return true;
            case ITangentMateFeatureData x: x.EntitiesToMate = faces; x.MateAlignment = align; return true;
            case IDistanceMateFeatureData x: x.EntitiesToMate = faces; x.MateAlignment = align; return true;
            case IAngleMateFeatureData x: x.EntitiesToMate = faces; x.MateAlignment = align; return true;
            default: return false;
        }
    }
}
