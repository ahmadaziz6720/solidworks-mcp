using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// The appearances (render materials) of a document: read, removed, applied from a library file (S335). A colour set by
/// appearance_set or brought in by a STEP is one too (color.p2m), and so is the look a material gives its part. An
/// assembly's hold the colours set on its components; a component's own list is its part's.
/// </summary>
internal static class RenderMaterials
{
    private const int AllStates = (int)swDisplayStateOpts_e.swAllDisplayState;
    private const int AllConfigurations = (int)swInConfigurationOpts_e.swAllConfiguration;

    /// <summary>
    /// One appearance: its file, its two colours (0-255) and the entities it is on (a part or assembly document, bodies,
    /// features, faces, components). S345: the part shows <c>Rgb</c>, the first, which every result gives; the legacy
    /// material values read <c>Rgb2</c>, the second.
    /// </summary>
    internal sealed record Item(int Id, int Id2, string File, int[] Rgb, int[] Rgb2, double Transparency, double Reflectivity,
        IReadOnlyList<object> Entities)
    {
        public string Name => Path.GetFileNameWithoutExtension(File);
        public bool OnDocument => Entities.Any(e => e is IModelDoc2);
        /// <summary>A library appearance; a plain color is one too (color.p2m), and has no name of its own here.</summary>
        public string? Library => Name.Length == 0 || Name.Equals("color", StringComparison.OrdinalIgnoreCase) ? null : Name;
    }

    /// <summary>Every appearance of the active configuration's display states, once each (SOLIDWORKS lists one per state).</summary>
    public static List<Item> Read(IModelDoc2 d) => Rows((object?)d.Extension.GetRenderMaterials2(AllStates, null));

    /// <summary>Those of the display state shown.</summary>
    public static List<Item> ReadShown(IModelDoc2 d) => Rows((object?)d.Extension.GetRenderMaterials2((int)swDisplayStateOpts_e.swThisDisplayState, null));

    /// <summary>What a component's own document gives it, in the configuration it uses: not the colors set on it in the assembly.</summary>
    public static List<Item> ReadShown(IComponent2 c) => Rows((object?)c.GetRenderMaterials2((int)swDisplayStateOpts_e.swThisDisplayState, null));

    private static List<Item> Rows(object? found)
    {
        var rows = new List<Item>();
        // Not ComArgs.Objects<object>: an array is an object itself, and would come back as the one element.
        foreach (var o in found as Array ?? Array.Empty<object>())
        {
            if (o is not IRenderMaterial m) continue;
            m.GetMaterialIds(out int id, out int id2);
            if (rows.Any(r => r.Id == id && r.Id2 == id2)) continue;
            var on = ((object?)m.GetEntities() as Array ?? Array.Empty<object>()).Cast<object?>().OfType<object>().ToList();
            rows.Add(new Item(id, id2, m.FileName ?? "", Rgb(m.PrimaryColor), Rgb(m.SecondaryColor), m.Transparency, m.Reflectivity, on));
        }
        return rows;
    }

    /// <summary>What an appearance is on, in words: "the part", "body 'X'", "2 faces of 'X'", "feature 'Y'", "component 'Z'".</summary>
    public static string On(Item row)
    {
        var parts = Names(row);
        return parts.Count == 0 ? "nothing" : string.Join(", ", parts.Take(6)) + (parts.Count > 6 ? $" and {parts.Count - 6} more" : "");
    }

    /// <summary>The same one by one, the faces counted per body.</summary>
    public static List<string> Names(Item row)
    {
        var parts = new List<string>();
        foreach (var e in row.Entities.Where(e => e is not IFace2)) parts.Add(Label(e));
        foreach (var g in row.Entities.OfType<IFace2>().GroupBy(f => f.Body()?.Name ?? "?"))
            parts.Add($"{(g.Count() == 1 ? "a face" : $"{g.Count()} faces")} of '{g.Key}'");
        return parts;
    }

    private static string Label(object entity) => entity switch
    {
        IPartDoc => "the part",
        IAssemblyDoc => "the assembly",
        IBody2 b => $"body '{b.Name}'",
        IComponent2 c => $"component '{c.Name2}'",
        IFeature f => $"feature '{f.Name}'",
        _ => "another entity",
    };

    /// <summary>Removes an appearance from everything it is on, in every display state.</summary>
    public static void Delete(IModelDoc2 d, IEnumerable<Item> rows)
    {
        foreach (var r in rows)
            d.Extension.DeleteDisplayStateSpecificRenderMaterial(new[] { r.Id }, new[] { r.Id2 });
    }

    /// <summary>
    /// Removes what one entity has of its own, in every display state; what it shares the appearance with keeps it. The
    /// answers prove nothing (a face's reads false when it is done): read the list again.
    /// </summary>
    public static void RemoveFrom(object entity)
    {
        switch (entity)
        {
            case IBody2 b: b.RemoveMaterialProperty(AllConfigurations, null); break;
            case IFace2 f: f.RemoveMaterialProperty2(AllConfigurations, null); break;
            case IComponent2 c: c.RemoveMaterialProperty2(AllConfigurations, null); break;
            case IFeature f: f.RemoveMaterialProperty2(AllConfigurations, null); break;
        }
    }

    /// <summary>
    /// Applies a library appearance (.p2m) to an entity (the document itself for the whole part), in every display state,
    /// in place of the one it has. True for <c>Mended</c>: SOLIDWORKS read the file's numbers cut at the decimal point (its
    /// process does after a STEP export, with a decimal comma set), and they were written from the file.
    /// </summary>
    public static (bool Applied, bool Mended) Apply(IModelDoc2 d, object entity, string file) => Apply(d, [entity], file, null, null);

    /// <summary>The same for several entities at once, one appearance on them all, in a color and transparency of its own when given.</summary>
    public static (bool Applied, bool Mended) Apply(IModelDoc2 d, IReadOnlyList<object> entities, string file, int[]? rgb, double? transparency)
    {
        if ((object?)d.Extension.CreateRenderMaterial(file) is not IRenderMaterial m) return (false, false);
        bool mended = P2mFile.Load(file) is { } look && look.ReadCut(Rgb(m.PrimaryColor), m.Reflectivity);
        if (mended) Mend(m, P2mFile.Load(file)!);
        // Set before it is added: a color set on one that is there already is not kept.
        if (rgb is not null) m.PrimaryColor = m.SecondaryColor = ColorRef(rgb);
        if (transparency is double t) m.Transparency = t;
        foreach (var e in entities)
            if (!m.AddEntity(e)) return (false, mended);
        bool applied = d.Extension.AddDisplayStateSpecificRenderMaterial((RenderMaterial)m, AllStates, null, out _, out _);
        if (applied) d.SetSaveFlag(); // SOLIDWORKS leaves it clear, and a save would write nothing
        return (applied, mended);
    }

    private static void Mend(IRenderMaterial m, P2mFile look)
    {
        m.PrimaryColor = ColorRef(look.Color1!);
        m.SecondaryColor = ColorRef(look.Shown!);
        if (look["reflectivity"] is double reflectivity) m.Reflectivity = reflectivity;
        if (look["roughness"] is double roughness) m.Roughness = roughness;
        if (look["specular_factor"] is double specular) m.Specular = specular;
        if (look["diffuse_factor"] is double diffuse) m.Diffuse = diffuse;
        if (look["transparency"] is double transparency) m.Transparency = transparency;
        if (look.Rgb("specular_color") is { } color) m.SpecularColor = ColorRef(color);
    }

    private static int[] Rgb(int colorRef) => [colorRef & 255, (colorRef >> 8) & 255, (colorRef >> 16) & 255];

    private static int ColorRef(int[] rgb) => rgb[0] | rgb[1] << 8 | rgb[2] << 16;
}
