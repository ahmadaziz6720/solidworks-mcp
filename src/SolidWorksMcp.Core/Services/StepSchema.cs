using System.Text;
using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// The schema a STEP file names in its header (interop-free). SOLIDWORKS' STEP reader asks "not a STEP AP203 or AP214
/// file. Do you want to continue ?" of any other schema (S188 b), and shows that question only while SOLIDWORKS is the
/// foreground window (S285), so doc_open brings SOLIDWORKS to the front for such a file only. Also which of SOLIDWORKS'
/// two STEP translators doc_open uses (S297).
/// </summary>
public static partial class StepSchema
{
    /// <summary>The header is at the start of the file; 64 KB holds it with room to spare.</summary>
    private const int HeaderBytes = 64 * 1024;

    [GeneratedRegex(@"FILE_SCHEMA\s*\(\s*\(\s*'([^']*)'", RegexOptions.IgnoreCase)]
    private static partial Regex FileSchema();

    /// <summary>The first schema name in <paramref name="header"/>'s FILE_SCHEMA, or null when it names none.</summary>
    public static string? Name(string header)
    {
        var m = FileSchema().Match(header);
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    /// <summary>
    /// True when the reader asks its question of a file with this header: a schema is named and it is neither AP214's
    /// (AUTOMOTIVE_DESIGN) nor AP203's (CONFIG_CONTROL_DESIGN). A header that names none is not asked about here.
    /// </summary>
    public static bool ReaderAsks(string header) => Name(header) is { } s &&
        !s.StartsWith("AUTOMOTIVE_DESIGN", StringComparison.OrdinalIgnoreCase) &&
        !s.StartsWith("CONFIG_CONTROL_DESIGN", StringComparison.OrdinalIgnoreCase);

    /// <summary><see cref="ReaderAsks(string)"/> of the file's header; false when the file cannot be read.</summary>
    public static bool ReaderAsksOfFile(string path)
    {
        try
        {
            using var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var buffer = new byte[HeaderBytes];
            int n = f.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);
            return ReaderAsks(Encoding.Latin1.GetString(buffer, 0, n));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>An assembly's placements, or a shape placed by reference: either comes in as an assembly.</summary>
    private static readonly byte[][] StructureEntities = ["NEXT_ASSEMBLY_USAGE_OCCURRENCE"u8.ToArray(), "MAPPED_ITEM"u8.ToArray()];

    /// <summary>
    /// True when the STEP places parts (an assembly structure or mapped items). SOLIDWORKS 2023's 3D Interconnect puts
    /// every such part at the origin, unturned, so these files keep the older translator (S297).
    /// </summary>
    public static bool HasStructure(Stream step)
    {
        int overlap = StructureEntities.Max(e => e.Length) - 1;
        var buffer = new byte[1 << 20];
        int kept = 0;
        while (step.Read(buffer, kept, buffer.Length - kept) is > 0 and var read)
        {
            var span = buffer.AsSpan(0, kept + read);
            foreach (var e in StructureEntities)
                if (span.IndexOf(e) >= 0) return true;
            kept = Math.Min(overlap, span.Length);
            span[^kept..].CopyTo(buffer);
        }
        return false;
    }

    /// <summary><see cref="HasStructure(Stream)"/> of a file.</summary>
    public static bool HasStructureInFile(string path)
    {
        using var f = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        return HasStructure(f);
    }

    /// <summary>
    /// The warning on a STEP read by the older translator while SOLIDWORKS read numbers only up to the decimal point, as a STEP
    /// export leaves it where the system's decimal separator is another character (S336), or may have; null where it is a point.
    /// </summary>
    public static string? CutNumbersWarning(string decimalSeparator, bool structure) => decimalSeparator == "." ? null :
        "The sizes, places and turns of this import may be wrong: SOLIDWORKS reads " +
        (structure ? "a STEP with an assembly structure" : "a STEP of this schema") +
        $" with a translator that can drop what follows a number's decimal point where the system's decimal separator is '{decimalSeparator}' " +
        "(2.75 is read as 2, and bodies may come in as surfaces), after a STEP export in the same session; it is not known to be put back. " +
        "Check it against the source, or restart SOLIDWORKS and open it again, or import it as Parasolid (.x_t).";
}
