using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// Puts back how SOLIDWORKS reads numbers in text after a STEP export (S336), and for the tools that meet what an export made
/// outside the server left (S337: <see cref="NumberCure"/>, <see cref="BeforeImport"/>). VERIFIED 2026-12-24 on 2023 SP3, the system's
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

    /// <summary>Set by a live test only (TestHooks.NoNumberCure): a SOLIDWORKS with none of the add-ins, so the state stays.</summary>
    internal static bool NoAddins { get; set; }

    /// <summary>
    /// Whether SOLIDWORKS reads decimals cut: one of its appearance files is read into an object that is put on nothing, and
    /// its color held against the file's text. No document is made or changed. Null when it can't be read, with no document
    /// open too (without <paramref name="d"/> any open one serves).
    /// </summary>
    public static bool? IsCut(SwContext ctx, IModelDoc2? d)
    {
        try
        {
            d ??= ctx.App.Documents().OrderBy(x => x.GetType() == (int)swDocumentTypes_e.swDocDRAWING).FirstOrDefault();
            if (d is null) return null;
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
        var (before, cut, by) = Cure(ctx, d);
        if (!NumberReadingText.NeedsCure(before, NativeMethods.UserDecimalSeparator())) return null;
        if (NumberReadingText.Warning(cut) is { } warning) ctx.Warn(warning);
        return NumberReadingText.Check(cut, by);
    }

    /// <summary>
    /// Before a model_export of a kind that writes its numbers as text (S338): in the state SOLIDWORKS writes them with the
    /// system's decimal comma. What the result says of it once put back, and the warning for the file where it stays.
    /// </summary>
    public static (string? Check, string? Warning) BeforeWrite(SwContext ctx, IModelDoc2 d)
    {
        var (before, after, by) = Cure(ctx, d);
        return NumberReadingText.NeedsCure(before, NativeMethods.UserDecimalSeparator())
            ? (NumberReadingText.Met(before, after, by), NumberReadingText.CommaWarning(after))
            : (null, null);
    }

    /// <summary>
    /// For a tool that met the sign of the state (S337): reads it, puts it back where it is there and reads it again. What the
    /// result says of it, or null when it was not there or stays: the tool then says what it says today.
    /// </summary>
    public static string? PutBackFor(SwContext ctx, IModelDoc2 d)
    {
        var (before, after, by) = Cure(ctx, d);
        return NumberReadingText.Met(before, after, by);
    }

    /// <summary>
    /// Before an import by the older STEP translator, which cuts its numbers in the state (S5, S297). What the result says of it,
    /// if anything, and whether numbers are known to read right: with no document open nothing reads the state, so it is put back
    /// unread where the system's separator is not a point, and the caller reads it with the imported document.
    /// </summary>
    public static (string? Note, bool Right) BeforeImport(SwContext ctx)
    {
        var (before, after, by) = Cure(ctx, null);
        return (before == true ? NumberReadingText.Met(before, after, by) : null, after == false);
    }

    /// <summary>The state before, the state after, and the add-in that was loaded for it (null: none was, or none could be).</summary>
    private static (bool? Before, bool? After, string? By) Cure(SwContext ctx, IModelDoc2? d)
    {
        bool? before = IsCut(ctx, d), cut = before;
        string? by = null;
        if (!NumberReadingText.NeedsCure(before, NativeMethods.UserDecimalSeparator())) return (before, before, null);
        foreach (var (name, file) in Addins)
        {
            if (!Reload(ctx, file)) continue;
            by = name;
            cut = IsCut(ctx, d);
            if (cut != true) break;
        }
        return (before, cut, by);
    }

    /// <summary>Loads an add-in and unloads it again; false when the user has it loaded (left as it is) or it can't be loaded.</summary>
    private static bool Reload(SwContext ctx, string file)
    {
        try
        {
            if (NoAddins || Folder(ctx) is not { } dir) return false;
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

/// <summary>
/// The one cure a call may run when its own reading shows the state (S337): the tool undoes what it wrote and does its work once
/// more. A second <see cref="Try"/> is always false, so no call goes round.
/// </summary>
internal sealed class NumberCure(SwContext ctx)
{
    private bool _tried;

    /// <summary>What the result says of it; null while nothing was put back.</summary>
    public string? Note { get; private set; }

    /// <summary>True when the state was there and is put back: the work is worth doing once more.</summary>
    public bool Try(IModelDoc2 d)
    {
        if (_tried) return false;
        _tried = true;
        return (Note = NumberReading.PutBackFor(ctx, d)) is not null;
    }
}

/// <summary>
/// What a tool that writes equations may mend when SOLIDWORKS refuses one, each once: an unsaved document's title with a dot
/// (S343, <see cref="UnsavedTitle"/>), then the number reading (S337). The tool undoes what it wrote after it, as in either the old
/// equations are refused too, and does its work once more.
/// </summary>
internal sealed class EquationCure(SwContext ctx)
{
    private string? _was;
    private bool _titleTried;

    public NumberCure Numbers { get; } = new(ctx);

    /// <summary>What the result says of what was mended; empty while nothing was.</summary>
    public List<string> Notes(IModelDoc2 d) =>
        new[] { _was is null ? null : UnsavedTitle.Note(_was, ctx.Title(d)), Numbers.Note }.OfType<string>().ToList();

    /// <summary>True when something was mended: the work is worth doing once more. At most twice in a call.</summary>
    public bool Try(IModelDoc2 d) => Retitled(d) || Numbers.Try(d);

    private bool Retitled(IModelDoc2 d)
    {
        if (_titleTried) return false;
        _titleTried = true;
        string own = ctx.Title(d);
        if (!UnsavedTitle.RefusesEquations(DocumentRegistry.SafePath(d), own)) return false;
        // Another title between: SOLIDWORKS takes "a" for taken while the document itself is "a.SLDPRT", and makes it "a1".
        if (!d.SetTitle2(Guid.NewGuid().ToString("N"))) return false;
        bool plain = d.SetTitle2(UnsavedTitle.Plain(own)) && !UnsavedTitle.RefusesEquations("", ctx.Title(d));
        _was = own;
        if (!plain) TitleBack(d);
        ctx.Documents.Track(d); // an unsaved document is known by its title
        return plain;
    }

    /// <summary>For a call that fails all the same: the document has the title it had before it.</summary>
    public void TitleBack(IModelDoc2 d)
    {
        if (_was is not { } own) return;
        _was = null;
        try
        {
            if (!d.SetTitle2(own)) ctx.Warn($"The document's title was changed to '{ctx.Title(d)}', and SOLIDWORKS did not take '{own}' back.");
            ctx.Documents.Track(d);
        }
        catch (COMException) { /* the call's own error is the one to tell */ }
    }
}
