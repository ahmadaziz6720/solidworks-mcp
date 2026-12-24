using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

public sealed class BodySummary
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Type { get; init; }
    public double VolumeMm3 { get; init; }
    public int Faces { get; init; }
    /// <summary>A material of the body's own, in the active configuration (null: the part's).</summary>
    public string? Material { get; init; }
}

public sealed class ModelInfoResult : ToolResult
{
    public required string Type { get; init; }
    public string? Path { get; init; }
    public string? Units { get; init; }
    public string? Configuration { get; init; }
    public IReadOnlyList<string>? Configurations { get; init; }
    public string? Material { get; init; }
    public string? OpenSketch { get; init; }
    public int Features { get; init; }
    public IReadOnlyList<BodySummary>? Bodies { get; init; }
    public double? VolumeMm3 { get; init; }
    public double? AreaMm2 { get; init; }
    public double? MassKg { get; init; }
    public double[]? CenterOfMassMm { get; init; }
    public BoxMm? Box { get; init; }
    public int? Components { get; init; }
    public int? TopLevelComponents { get; init; }
}

public sealed class FeatureRow
{
    public required string Name { get; init; }
    public required string Type { get; init; }
    public int? Error { get; init; }
    public bool? Warning { get; init; }
    public bool? Suppressed { get; init; }
    public bool? RolledBack { get; init; }
    public IReadOnlyList<string>? Children { get; init; }
    public IReadOnlyList<string>? Parents { get; init; }
    public string? Note { get; init; }
}

public sealed class FeatureListResult : ToolResult
{
    public required IReadOnlyList<FeatureRow> Features { get; init; }
    public int Total { get; init; }
    public bool? Truncated { get; init; }
}

public sealed class FaceListResult : ToolResult
{
    /// <summary>In an assembly: the frame every point and direction of the rows is in (S178).</summary>
    public string? Frame { get; init; }
    public required IReadOnlyList<FaceInfo> Faces { get; init; }
    public int Total { get; init; }
    public bool? Truncated { get; init; }
}

public sealed class EdgeListResult : ToolResult
{
    /// <summary>In an assembly: the frame every point and direction of the rows is in (S178).</summary>
    public string? Frame { get; init; }
    public required IReadOnlyList<EdgeInfo> Edges { get; init; }
    public int Total { get; init; }
    public bool? Truncated { get; init; }
}

public sealed class VertexListResult : ToolResult
{
    /// <summary>In an assembly: the frame every point and direction of the rows is in (S178).</summary>
    public string? Frame { get; init; }
    public required IReadOnlyList<VertexInfo> Vertices { get; init; }
    public int Total { get; init; }
    public bool? Truncated { get; init; }
}

/// <summary>Read-only inspection: model summary, feature tree, faces, edges, vertices.</summary>
public sealed class InspectService(SwSession session)
{
    public Task<ModelInfoResult> ModelInfoAsync(string? doc, CancellationToken ct = default) =>
        session.RunAsync("model_info", ctx =>
        {
            var d = ctx.Doc;
            int type = d.GetType();
            var sketch = d.SketchInEdit();
            string? sketchName = sketch is null ? null : ((IFeature)sketch).Name;
            string? material = null;
            List<BodySummary>? bodies = null;
            double? vol = null, area = null, mass = null;
            double[]? com = null;
            BoxMm? box = null;
            int? comps = null, top = null;
            if (type == (int)swDocumentTypes_e.swDocPART)
            {
                var part = (IPartDoc)d;
                try { material = part.GetMaterialPropertyName2("", out _) is { Length: > 0 } m ? m : null; } catch { /* none */ }
                var snap = Snapshot.Take(d);
                bodies = [];
                Dictionary<string, (string Name, string Database)> own = [];
                try { own = PropertiesService.OwnMaterials(part); } catch (COMException e) when (!ComArgs.IsDisconnect(e)) { /* not said */ }
                foreach (var b in part.AllBodies(visibleOnly: false))
                {
                    var mp = ComArgs.Doubles((object?)b.GetMassProperties(1.0));
                    bodies.Add(new BodySummary
                    {
                        Id = ctx.Entities.IdFor(d, b, 'B', "body"),
                        Name = b.Name,
                        Type = b.GetType() == (int)swBodyType_e.swSolidBody ? "solid" : "surface",
                        VolumeMm3 = mp.Length >= 4 ? Units.Mm3(mp[3]) : 0,
                        Faces = b.GetFaceCount(),
                        Material = own.TryGetValue(b.Name ?? "", out var its) && its.Name.Length > 0 ? its.Name : null,
                    });
                }
                box = snap.TightMm();
                vol = Units.Mm3(snap.Volume);
                area = Units.Mm2(snap.Area);
                if (sketch is null)
                {
                    // Document mass properties include the material density; they read zero while a sketch is open.
                    if (d.MassProps() is { } mp2)
                    {
                        mass = Units.R(mp2.Mass);
                        com = ComArgs.Doubles((object?)mp2.CenterOfMass) is { Length: 3 } c ? Units.Mm(c) : null;
                        if (mp2.Volume > 0) material = CheckMaterial(ctx, part, material, mp2.Mass / mp2.Volume);
                    }
                }
                else
                {
                    ctx.Warn($"Sketch '{sketchName}' is open: mass and center of mass are unavailable until sketch_finish (volumes are per-body and still valid).");
                }
            }
            else if (type == (int)swDocumentTypes_e.swDocASSEMBLY)
            {
                var asm = (IAssemblyDoc)d;
                comps = asm.GetComponentCount(false);
                top = asm.GetComponentCount(true);
            }
            var names = ComArgs.Strings((object?)d.GetConfigurationNames());
            return new ModelInfoResult
            {
                Doc = ctx.Title(d),
                Type = SwContext.TypeName(type),
                Path = d.GetPathName() is { Length: > 0 } p ? p : null,
                Units = DocumentService.UnitName(d.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitSystem, 0)),
                Configuration = d.ConfigurationManager?.ActiveConfiguration?.Name,
                Configurations = names.Length > 1 ? names : null,
                Material = material,
                OpenSketch = sketchName,
                Features = Tree.CountUserFeatures(d),
                Bodies = bodies,
                VolumeMm3 = vol,
                AreaMm2 = area,
                MassKg = mass,
                CenterOfMassMm = com,
                Box = box,
                Components = comps,
                TopLevelComponents = top,
            };
        }, RunOptions.Read(doc), ct);

    /// <summary>
    /// What the mass beside it stands on: a material SOLIDWORKS names and does not apply is none, with model_mass's
    /// words (S30); none set on a solid body (of <paramref name="measured"/>, default all of them) is said, with the density its
    /// mass has (S261). The material to report. model_mass says it with this too (S328).
    /// </summary>
    internal static string? CheckMaterial(SwContext ctx, IPartDoc part, string? material, double densityKgM3, IReadOnlyList<IBody2>? measured = null)
    {
        string cfg = ((IModelDoc2)part).ConfigurationManager?.ActiveConfiguration?.Name ?? "";
        if (material is not null)
        {
            part.GetMaterialPropertyName2("", out var db);
            if (PropertiesService.MaterialNotApplied(ctx, part, cfg, material, db, densityKgM3) is not { } notApplied) return material;
            ctx.Warn($"{notApplied} material_set \"{material}\" with configuration '{cfg}' applies it again.");
            return null;
        }
        var solids = measured ?? part.Bodies(swBodyType_e.swSolidBody, visibleOnly: false).ToList();
        var bare = solids.Where(b => string.IsNullOrEmpty(b.GetMaterialPropertyName("", out _))).ToList();
        if (bare.Count == 0) return null;
        ctx.Warn(bare.Count == solids.Count
            ? $"No material is set: the mass assumes a density of {Math.Round(densityKgM3, 3).ToString(System.Globalization.CultureInfo.InvariantCulture)} kg/m³ (material_set sets one)."
            : $"No material is set on {string.Join(", ", bare.Take(5).Select(b => $"'{b.Name}'"))}{(bare.Count > 5 ? ", …" : "")}: " +
              "the mass counts such a body at the document's default density (material_set sets one).");
        return null;
    }

    public Task<FeatureListResult> FeatureListAsync(string? doc, bool includeSystem, int limit, int offset, CancellationToken ct = default) =>
        session.RunAsync("feature_list", ctx =>
        {
            var d = ctx.Doc;
            var all = Tree.Walk(d).Where(f => includeSystem || !Tree.SystemTypes.Contains(f.GetTypeName2())).ToList();
            var page = all.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 500)).ToList();
            var rows = page.Select(f =>
            {
                int err = f.GetErrorCode2(out bool warn);
                var kids = Tree.Children(f).Select(c => c.Name).ToList();
                var parents = ComArgs.Objects<IFeature>((object?)f.GetParents()).Select(p => p.Name).ToList();
                bool suppressed = false;
                try { suppressed = f.IsSuppressed(); } catch { /* not applicable */ }
                bool rolledBack = false;
                try { rolledBack = f.IsRolledBack(); } catch { /* not applicable */ }
                string type = f.GetTypeName2();
                return new FeatureRow
                {
                    Name = f.Name,
                    Type = type,
                    Error = err == 0 ? null : err,
                    Warning = warn && err != 0 ? true : null,
                    Suppressed = suppressed ? true : null,
                    RolledBack = rolledBack ? true : null,
                    Children = kids.Count == 0 ? null : kids,
                    Parents = parents.Count == 0 ? null : parents,
                    Note = LibraryFeatureNote(type, kids),
                };
            }).ToList();
            return new FeatureListResult
            {
                Doc = ctx.Title(d),
                Features = rows,
                Total = all.Count,
                Truncated = offset + rows.Count < all.Count ? true : null,
            };
        }, RunOptions.Read(doc), ct);

    /// <summary>A library feature part (.sldlfp, e.g. a weldment profile) lists its marked sketch inside a LibFeat row;
    /// the FeatureManager shows that sketch at the top, marked L, and no such row (S100 c).</summary>
    internal static string? LibraryFeatureNote(string type, IReadOnlyList<string> children) =>
        type != "LibraryFeature" ? null
        : "SOLIDWORKS' internal wrapper of the library feature, not a fault in the part; " +
          (children.Count == 0 ? "it holds no sketch" : $"its profile is the sketch {string.Join(", ", children)}") + ".";

    public Task<FaceListResult> FaceListAsync(string? doc, EntityFilter? filter, int limit, int offset, CancellationToken ct = default) =>
        session.RunAsync("face_list", ctx =>
        {
            var d = ctx.Doc;
            var items = TopoQuery.Find(ctx, d, EntityKind.Face, filter);
            if (items.Count == 0 && TopoQuery.NearMissed(d, filter) is string missed) ctx.Warn(missed);
            var page = items.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(i => Describe.Face(ctx, d, i)).ToList();
            return new FaceListResult
            {
                Doc = ctx.Title(d),
                Frame = page.Count > 0 ? TopoQuery.Frame(d) : null,
                Faces = page,
                Total = items.Count,
                Truncated = offset + page.Count < items.Count ? true : null,
            };
        }, RunOptions.Read(doc), ct);

    public Task<EdgeListResult> EdgeListAsync(string? doc, EntityFilter? filter, int limit, int offset, bool withFaces, CancellationToken ct = default) =>
        session.RunAsync("edge_list", ctx =>
        {
            var d = ctx.Doc;
            var items = TopoQuery.Find(ctx, d, EntityKind.Edge, filter);
            if (items.Count == 0 && TopoQuery.NearMissed(d, filter) is string missed) ctx.Warn(missed);
            var page = items.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(i => Describe.Edge(ctx, d, i, withFaces)).ToList();
            return new EdgeListResult
            {
                Doc = ctx.Title(d),
                Frame = page.Count > 0 ? TopoQuery.Frame(d) : null,
                Edges = page,
                Total = items.Count,
                Truncated = offset + page.Count < items.Count ? true : null,
            };
        }, RunOptions.Read(doc), ct);

    public Task<VertexListResult> VertexListAsync(string? doc, EntityFilter? filter, int limit, int offset, CancellationToken ct = default) =>
        session.RunAsync("vertex_list", ctx =>
        {
            var d = ctx.Doc;
            var items = TopoQuery.Find(ctx, d, EntityKind.Vertex, filter);
            if (items.Count == 0 && TopoQuery.NearMissed(d, filter) is string missed) ctx.Warn(missed);
            var page = items.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(i => Describe.Vertex(ctx, d, i)).ToList();
            return new VertexListResult
            {
                Doc = ctx.Title(d),
                Frame = page.Count > 0 ? TopoQuery.Frame(d) : null,
                Vertices = page,
                Total = items.Count,
                Truncated = offset + page.Count < items.Count ? true : null,
            };
        }, RunOptions.Read(doc), ct);
}
