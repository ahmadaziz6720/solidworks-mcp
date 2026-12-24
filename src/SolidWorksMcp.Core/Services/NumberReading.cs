using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// Puts back how SOLIDWORKS reads numbers in text after a STEP export (S336). VERIFIED 2026-12-24 on 2023 SP3, the system's
/// decimal separator a comma: the STEP translator leaves the process's C locale at the user's, so equations are refused, a
/// material's density 0.79E+04 is applied as 1, an appearance's 0.796 is read as 0 and the older STEP import cuts its
/// numbers. Loading one of these add-ins sets the locale back at once; another export, an import, a rebuild, the separator
/// option or a plain macro does not.
/// </summary>
internal static class NumberReading
{
    /// <summary>
    /// The quickest first (0.5 s and 3 s). One the user has loaded does nothing when loaded again and is left alone, so
    /// there is a second.
    /// </summary>
    private static readonly (string Name, string File)[] Addins =
        [("Toolbox Library", @"Toolbox\SwBrowser.dll"), ("Toolbox configuration", "sldtoolboxconfigureaddin.dll")];

    /// <summary>
    /// Whether SOLIDWORKS reads decimals cut: one of its appearance files is read into an object that is put on nothing, and
    /// its color held against the file's text. No document is made or changed. Null when it can't be read.
    /// </summary>
    public static bool? IsCut(SwContext ctx, IModelDoc2 d)
    {
        try
        {
            if (Folder(ctx) is not { } dir) return null;
            string file = Path.Combine(dir, "data", "graphics", "materials", "color.p2m");
            if (P2mFile.Load(file) is not { Color1: not null } look) return null;
            if ((object?)d.Extension.CreateRenderMaterial(file) is not IRenderMaterial m) return null;
            int c = m.PrimaryColor;
            int[] rgb = [c & 255, (c >> 8) & 255, (c >> 16) & 255];
            return look.ReadCut(rgb, m.Reflectivity) ? true : look.HasFirstColor(rgb) ? false : null;
        }
        catch (COMException ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>
    /// After a STEP export: reads the state, puts it back where it is there and reads it again. The check for the result, or
    /// null when nothing was to be put back; warns when the state stays.
    /// </summary>
    public static string? PutBack(SwContext ctx, IModelDoc2 d)
    {
        bool? cut = IsCut(ctx, d);
        if (!NumberReadingText.NeedsCure(cut, NativeMethods.UserDecimalSeparator())) return null;
        string? by = null;
        foreach (var (name, file) in Addins)
        {
            if (!Reload(ctx, file)) continue;
            by = name;
            cut = IsCut(ctx, d);
            if (cut != true) break;
        }
        if (NumberReadingText.Warning(cut) is { } warning) ctx.Warn(warning);
        return NumberReadingText.Check(cut, by);
    }

    /// <summary>Loads an add-in and unloads it again; false when the user has it loaded (left as it is) or it can't be loaded.</summary>
    private static bool Reload(SwContext ctx, string file)
    {
        try
        {
            if (Folder(ctx) is not { } dir) return false;
            string path = Path.Combine(dir, file);
            if (!File.Exists(path) || ctx.App.LoadAddIn(path) != (int)swLoadAddinError_e.swSuccess) return false;
            int r = ctx.App.UnloadAddIn(path);
            if (r != 0) ctx.Warn($"The add-in '{Path.GetFileName(path)}', loaded to put SOLIDWORKS' number reading back, could not be unloaded ({r}).");
            return true;
        }
        catch (COMException ex) when (!ComArgs.IsDisconnect(ex)) { return false; }
    }

    private static string? Folder(SwContext ctx)
    {
        string? exe = ctx.App.GetExecutablePath();
        return string.IsNullOrWhiteSpace(exe) ? null
            : exe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? Path.GetDirectoryName(exe) : exe;
    }
}
