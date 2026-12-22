using System.Globalization;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S214 (b): SOLIDWORKS' macro engine with a macro suspended in it runs no other, for any server, until it is reset or
/// SOLIDWORKS restarted. No API tells it. What tells: the VBA editor's window in break mode, and the last run that found the
/// engine so, kept in the data folder for every server of this SOLIDWORKS. Neither runs a macro or calls SOLIDWORKS, so
/// sw_status reads both while it is busy.
/// </summary>
public static class MacroEngine
{
    private const string Folder = "macro-engine";
    private const string EditorClass = "wndclass_desked_gsk";

    /// <summary>The way out, for the caller and for the user.</summary>
    public const string WayOut = "ask the user to use Run > Reset in SOLIDWORKS' VBA editor (Tools > Macro > Edit… opens it), or to save " +
                                 "their work and restart SOLIDWORKS";

    private static string FileOf(string dataDir, int pid, DateTime started) =>
        Path.Combine(dataDir, Folder, $"{pid}-{started.ToUniversalTime().Ticks}");

    /// <summary>
    /// Records that a run found the engine running no macros (<paramref name="refusedAt"/>, local), or null: a run went
    /// through. Records of processes no longer running go. Best effort.
    /// </summary>
    public static void Record(string dataDir, int pid, DateTime started, DateTime? refusedAt)
    {
        try
        {
            string file = FileOf(dataDir, pid, started);
            if (refusedAt is not { } at) { if (File.Exists(file)) File.Delete(file); return; }
            string dir = Path.GetDirectoryName(file)!;
            Directory.CreateDirectory(dir);
            foreach (var f in Directory.EnumerateFiles(dir))
            {
                var parts = Path.GetFileName(f).Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0], out int p) && long.TryParse(parts[1], out long ticks)
                    && SessionNotes.StartTime(p) is { } t && t.ToUniversalTime().Ticks == ticks) continue;
                File.Delete(f);
            }
            File.WriteAllText(file, at.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* best effort */ }
    }

    /// <summary>When a run last found the engine of this SOLIDWORKS running no macros, with none gone through since; or null.</summary>
    public static string? RefusedAt(string dataDir, int pid, DateTime started)
    {
        try
        {
            string file = FileOf(dataDir, pid, started);
            return File.Exists(file) ? File.ReadAllText(file).Trim() : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    /// <summary>
    /// Whether the VBA editor's title says a macro is stopped in it. The word is the English editor's; in another language
    /// only the record of a run tells.
    /// </summary>
    public static bool IsBreakTitle(string windowClass, string title) =>
        windowClass == EditorClass && title.Contains("[break]", StringComparison.OrdinalIgnoreCase);

    /// <summary>Whether a macro is stopped in the VBA editor of the process (Win32 only).</summary>
    public static bool InBreakMode(int processId)
    {
        bool found = false;
        NativeMethods.EnumWindows((h, _) =>
        {
            NativeMethods.GetWindowThreadProcessId(h, out uint pid);
            if (pid == (uint)processId && NativeMethods.GetClass(h) == EditorClass && IsBreakTitle(EditorClass, NativeMethods.GetText(h))) found = true;
            return !found;
        }, IntPtr.Zero);
        return found;
    }

    /// <summary>sw_status's sentence, or null when nothing says the engine runs no macros.</summary>
    public static string? Status(bool inBreak, string? refusedAt) =>
        inBreak ? $"a macro is stopped in SOLIDWORKS' VBA editor (break mode), and no vba_run goes through until it ends: {WayOut}."
        : refusedAt is not null ? $"the last vba_run, at {refusedAt}, found SOLIDWORKS running no macros (one is probably suspended in it), for any " +
                                  $"server: {WayOut}. A vba_run that goes through ends this note."
        : null;

    /// <summary>
    /// The error of a run the engine did not take. <paramref name="thisRunStarted"/>: this very run started and was
    /// stopped inside it (its output file was made), so what it did before that stays; <paramref name="did"/> says what is seen of it.
    /// </summary>
    public static SwException Refused(bool thisRunStarted, bool inBreak, string did) => new(ErrorCodes.VbaError,
        "SOLIDWORKS' macro engine is not running any macros right now (even a one-line test macro failed): " +
        (thisRunStarted
            ? "this run started and is suspended inside it, its output lost. What it did before that stays in the document" +
              (did.Length > 0 ? $": {did}" : "; read it before you do it again") + "."
            : (inBreak ? "a macro is stopped in the VBA editor (break mode)" : "an earlier macro is probably still suspended inside it") +
              ". This run did not start."),
        $"{char.ToUpperInvariant(WayOut[0])}{WayOut[1..]}. Until then use the dedicated tools instead of vba_run.");
}
