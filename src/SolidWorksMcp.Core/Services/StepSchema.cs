using System.Text;
using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// The schema a STEP file names in its header (interop-free). SOLIDWORKS' STEP reader asks "not a STEP AP203 or AP214
/// file. Do you want to continue ?" of any other schema (S188 b), and shows that question only while SOLIDWORKS is the
/// foreground window (S285), so doc_open brings SOLIDWORKS to the front for such a file only.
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
}
