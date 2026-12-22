using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Files;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S211: the components whose loaded file is not the one the assembly they are in uses. SOLIDWORKS takes a loaded document for
/// a reference of its file name, whatever its folder, and reports nothing. Two reads a component and one of each assembly's file.
/// </summary>
internal static class ComponentFiles
{
    private sealed record Hit(string Loaded, string Assembly, string? Right, List<string> Names);

    /// <summary>
    /// Every component of an open assembly, at all levels. <paramref name="unread"/> gets the assembly files that give no stored paths.
    /// </summary>
    public static List<StoredReferences.Other> OfAssembly(SwContext ctx, IModelDoc2 asm, List<string>? unread = null) =>
        Check(ctx, ((IAssemblyDoc)asm).Components(false), DocumentRegistry.SafePath(asm), unread);

    /// <summary>The components inside <paramref name="sub"/>, not itself: the caller just named its file.</summary>
    public static List<StoredReferences.Other> Inside(SwContext ctx, IComponent2 sub)
    {
        var all = new List<IComponent2> { sub };
        for (int i = 0; i < all.Count; i++) all.AddRange(all[i].AsmChildren());
        return all.Count == 1 ? [] : Check(ctx, all, "", null);
    }

    private static List<StoredReferences.Other> Check(SwContext ctx, List<IComponent2> components, string top, List<string>? unread)
    {
        var rows = components.Select(c => (Comp: c, Name: Safe(() => c.Name2) ?? "", Path: Safe(() => DocumentRegistry.ComponentPath(c)) ?? "")).ToList();
        var paths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in rows) paths[r.Name] = r.Path;
        var stored = new Dictionary<string, IReadOnlyList<string>?>(StringComparer.OrdinalIgnoreCase);
        var hits = new Dictionary<string, Hit>(StringComparer.OrdinalIgnoreCase);
        foreach (var (comp, name, path) in rows)
        {
            int slash = name.LastIndexOf('/');
            string assembly = slash < 0 ? top : paths.GetValueOrDefault(name[..slash], "");
            // A virtual component ("part^assembly") is inside its assembly's file.
            if (path.Length == 0 || assembly.Length == 0 || path.Contains('^') || assembly.Contains('^')) continue;
            string key = assembly + "|" + path; // '|' is in no path
            if (!hits.TryGetValue(key, out var hit))
            {
                if (!stored.TryGetValue(assembly, out var refs))
                {
                    stored[assembly] = refs = StoredReferences.Read(assembly);
                    if (refs is null) unread?.Add(assembly);
                }
                hits[key] = hit = new Hit(path, assembly, refs is null ? null : Right(ctx, path, assembly, refs), []);
            }
            if (hit.Right is not null && Safe(() => comp.GetSuppression2()) != (int)swComponentSuppressionState_e.swComponentSuppressed) hit.Names.Add(name);
        }
        var unsaved = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        bool Unsaved(string assembly) => unsaved.TryGetValue(assembly, out bool u) ? u
            : unsaved[assembly] = ctx.App.OpenDocNamed(assembly) is { } d && Safe(d.GetSaveFlag);
        return [.. hits.Values.Where(h => h.Names.Count > 0).Select(h => new StoredReferences.Other(h.Loaded, h.Right!, h.Assembly, Unsaved(h.Assembly), h.Names))];
    }

    /// <summary>The file the assembly would load with nothing else open, when it is another than the loaded one; else null.</summary>
    private static string? Right(SwContext ctx, string loaded, string assembly, IReadOnlyList<string> stored)
    {
        string name = Path.GetFileName(loaded);
        // None of that name stored: the component is newer than the assembly's file.
        if (stored.FirstOrDefault(s => string.Equals(Path.GetFileName(s), name, StringComparison.OrdinalIgnoreCase)) is not { } reference) return null;
        // The file stores its own path too: another than where it is now for a copied or moved assembly.
        bool stands = stored.Contains(assembly, StringComparer.OrdinalIgnoreCase);
        return StoredReferences.InsteadOf(loaded, assembly, reference, stands, File.Exists) is { } right &&
               !NativeMethods.SameFile(right, loaded) && !FromSearchFolder(ctx, loaded) ? right : null;
    }

    /// <summary>
    /// With "Search file locations for external references" on, the Referenced Documents folders come before the assembly's own
    /// (VERIFIED 2026-12-23 on 2023 SP3): a file from one of them is the user's setting, not a mix-up.
    /// </summary>
    private static bool FromSearchFolder(SwContext ctx, string loaded) =>
        ctx.App.GetUserPreferenceToggle((int)swUserPreferenceToggle_e.swUseFolderSearchRules) &&
        StoredReferences.Beneath(loaded, ctx.App.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swFileLocationsDocuments));

    private static T? Safe<T>(Func<T> read)
    {
        try { return read(); }
        catch (COMException e) when (!ComArgs.IsDisconnect(e)) { return default; }
    }
}
