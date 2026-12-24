using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Services;

// Interop-free half of EquationCure (linked into the offline unit tests).

/// <summary>
/// S343: SOLIDWORKS takes no new or changed equation in a document that has no file yet and a dot in its title: an import it
/// titles "X.SLDPRT", a new document named "v1.2". The rows there still read and drive. VERIFIED 2026-12-24 on 2023 SP3.
/// </summary>
internal static class UnsavedTitle
{
    private static readonly Regex ExtensionRx = new(@"\.sld(prt|asm)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Whether SOLIDWORKS refuses equations in a document with this path and title.</summary>
    public static bool RefusesEquations(string path, string title) => path.Length == 0 && title.Contains('.');

    /// <summary>The title without the extension, any other dot as "_".</summary>
    public static string Plain(string title) =>
        ExtensionRx.Replace(title, "").Replace('.', '_') is { Length: > 0 } plain ? plain : "Untitled";

    /// <summary>What a result says of the document titled anew.</summary>
    public static string Note(string was, string now) =>
        $"SOLIDWORKS takes no equation in an unsaved document with a dot in its title, so '{was}' is titled '{now}' now (same handle, not saved)";

    /// <summary>A refused equation's reason and way out where the title could not be changed: no restart cures it.</summary>
    public static (string Why, string Hint) Refused(string title) =>
        ($": it takes none in an unsaved document with a dot in its title ('{title}').",
         "Save it with doc_save {mode:'as', path} and repeat the call; the equation needs no change, and SOLIDWORKS no restart.");
}
