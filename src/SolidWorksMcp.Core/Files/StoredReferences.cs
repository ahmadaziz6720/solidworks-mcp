using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace SolidWorksMcp.Core.Files;

/// <summary>
/// The paths of the files a saved assembly references, as its own file stores them (interop-free, S211). No API gives them
/// once a document of the same file name is open: ISldWorks.GetDocumentDependencies2, IModelDoc2.GetDependencies2 and the
/// component all give the open one's path, the file closed or not and with any flags. A file written by SOLIDWORKS 2015 or
/// later holds them in its stream "Header2"; ReplaceReferencedDocument changes them there (VERIFIED 2026-12-23 on 2023 SP3).
/// </summary>
public static class StoredReferences
{
    /// <summary>A stream's record: this mark, 4 bytes, CRC, packed size, size, name length (4 bytes each), the name, the data (raw deflate).</summary>
    private static readonly byte[] Mark = [0x14, 0x00, 0x06, 0x00, 0x08, 0x00];

    /// <summary>A name is stored with the two halves of each byte swapped.</summary>
    private static readonly byte[] Header2 = [.. "Header2"u8.ToArray().Select(b => (byte)((b << 4) | (b >> 4)))];

    /// <summary>A string in the stream: this mark, its length (one byte, or 0xFF and two), UTF-16.</summary>
    private static readonly byte[] TextMark = [0xFF, 0xFE, 0xFF];

    /// <summary>The part and assembly paths stored in <paramref name="file"/> (its own among them); null when it cannot be read.</summary>
    public static IReadOnlyList<string>? Read(string file)
    {
        try
        {
            using var f = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var bytes = new byte[f.Length];
            f.ReadExactly(bytes);
            return Parse(bytes);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or OverflowException)
        {
            return null;
        }
    }

    /// <summary><see cref="Read"/> of a file's content; null when it holds no such stream (a file of before 2015).</summary>
    public static IReadOnlyList<string>? Parse(ReadOnlySpan<byte> file)
    {
        const int before = 26; // from the record's mark to its name
        for (int at = 0; ;)
        {
            int next = file[at..].IndexOf(Header2);
            if (next < 0) return null;
            int name = at + next;
            at = name + 1;
            if (name < before || !file.Slice(name - before, Mark.Length).SequenceEqual(Mark)) continue;
            uint packed = BinaryPrimitives.ReadUInt32LittleEndian(file[(name - 12)..]), size = BinaryPrimitives.ReadUInt32LittleEndian(file[(name - 8)..]);
            int data = name + Header2.Length;
            // The file also holds records that only look like one, and a list of the records at its end: neither unpacks to its size.
            if (BinaryPrimitives.ReadUInt32LittleEndian(file[(name - 4)..]) != Header2.Length || packed > file.Length - data || size > 64u << 20) continue;
            if (Unpack(file.Slice(data, (int)packed), (int)size) is { } stream) return Paths(stream);
        }
    }

    private static byte[]? Unpack(ReadOnlySpan<byte> packed, int size)
    {
        try
        {
            using var from = new DeflateStream(new MemoryStream(packed.ToArray()), CompressionMode.Decompress);
            var to = new byte[size];
            return from.ReadAtLeast(to, size, throwOnEndOfStream: false) == size && from.ReadByte() < 0 ? to : null;
        }
        catch (InvalidDataException) { return null; }
    }

    private static List<string> Paths(ReadOnlySpan<byte> stream)
    {
        var list = new List<string>();
        for (int at = 0; stream[at..].IndexOf(TextMark) is >= 0 and int next;)
        {
            at += next + TextMark.Length;
            if (at >= stream.Length) break;
            int length = stream[at], text = at + 1;
            if (length == 0xFF && text + 2 <= stream.Length)
            {
                length = BinaryPrimitives.ReadUInt16LittleEndian(stream[text..]);
                text += 2;
            }
            if (text + 2 * length > stream.Length) continue;
            string s = Encoding.Unicode.GetString(stream.Slice(text, 2 * length));
            if (Path.GetExtension(s).ToLowerInvariant() is ".sldprt" or ".sldasm" or ".sldlfp" && Path.IsPathFullyQualified(s)) list.Add(s);
        }
        return list;
    }

    /// <summary>
    /// The file SOLIDWORKS loads for a reference with no document of its name open, the first there is of: the file name in the
    /// assembly's folder, then there under the last folder of the stored path, its last two, and so on; the same (with at least one
    /// folder) in each folder above the assembly's; the stored path itself. So the files of a moved or copied project come from
    /// the new place, though the old one is still there (VERIFIED 2026-12-23 on 2023 SP3). Null when none of them exists, or
    /// when <paramref name="loaded"/> is it. An assembly that stands where it was saved (<paramref name="stands"/>) shows the right file
    /// with the stored one loaded, whatever lies nearer; a copy that shows the original's part does not.
    /// </summary>
    public static string? InsteadOf(string loaded, string assembly, string stored, bool stands, Func<string, bool> exists)
    {
        if (stands && Same(loaded, stored)) return null;
        foreach (string p in Places(assembly, stored))
        {
            if (Same(p, loaded)) return null;
            if (exists(p)) return p;
        }
        return null;
    }

    /// <summary>Where <see cref="InsteadOf"/> looks, in order.</summary>
    public static IEnumerable<string> Places(string assembly, string stored)
    {
        string name = Path.GetFileName(stored), root = Path.GetPathRoot(stored) ?? "";
        var folders = stored[root.Length..].Split('\\', '/')[..^1];
        string? own = Path.GetDirectoryName(assembly);
        for (string? dir = own; dir is not null; dir = Path.GetDirectoryName(dir))
            for (int n = dir == own ? 0 : 1; n <= folders.Length; n++)
                yield return Path.Combine([dir, .. folders[^n..], name]);
        yield return stored;
    }

    /// <summary>True for a file in or under one of <paramref name="folders"/> (separated by ';', as SOLIDWORKS keeps them).</summary>
    public static bool Beneath(string file, string? folders) =>
        (folders ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Any(f => file.StartsWith(f.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// True for the path SOLIDWORKS gives a virtual component: "part^assembly" in a folder VC~~ of its temp folder. Such a component is
    /// saved inside its assembly and has no file of its own, so Pack and Go lists it and writes none (S317).
    /// </summary>
    public static bool IsVirtual(string path) =>
        Path.GetFileName(path).Contains('^') && (Path.GetDirectoryName(path) ?? "").Split('\\', '/').Contains("VC~~", StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The files a packed copy references that are neither copies nor <paramref name="gone"/> (missing before the pack), S176.
    /// <paramref name="dependencies"/> is SOLIDWORKS' word, which names the open document for a reference of its file name: a file it
    /// names is no stray when the copy's own file (<paramref name="stored"/>, <see cref="Read"/>) holds a copy of that name and not the
    /// file named, and a copy it names hides one when the own file holds only another file of that name. The other stored paths prove
    /// nothing: a file also keeps its own old path, and that of a part a virtual component was made from.
    /// With <paramref name="stored"/> null SOLIDWORKS' word stands.
    /// </summary>
    public static List<string> Strays(IEnumerable<string> dependencies, IReadOnlyList<string>? stored, IReadOnlySet<string> copies, IReadOnlySet<string> gone)
    {
        var strays = new List<string>();
        var held = stored?.Select(Path.GetFullPath).ToList() ?? [];
        foreach (string file in dependencies.Where(d => d.Length > 0 && !IsVirtual(d)).Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (gone.Contains(file)) continue;
            var named = held.Where(h => Same(Path.GetFileName(h), Path.GetFileName(file))).ToList();
            bool holds = named.Contains(file, StringComparer.OrdinalIgnoreCase);
            if (copies.Contains(file))
            {
                if (!holds && !named.Any(copies.Contains) && named.Find(h => !gone.Contains(h)) is { } other) strays.Add(other);
            }
            else if (holds || !named.Any(copies.Contains)) strays.Add(file);
        }
        return strays;
    }

    /// <summary>One loaded file that is not the one its assembly uses, with the components that show it.</summary>
    /// <param name="Loaded">The file the components show.</param>
    /// <param name="Right">The file the assembly loads with nothing else open.</param>
    /// <param name="Assembly">The file of the assembly the components are in.</param>
    /// <param name="Unsaved">That assembly has unsaved changes, a component replaced perhaps.</param>
    /// <param name="Components">Their names, at least one.</param>
    public sealed record Other(string Loaded, string Right, string Assembly, bool Unsaved, IReadOnlyList<string> Components)
    {
        public string Where => $"'{Components[0]}'{(Components.Count > 1 ? $" and {Components.Count - 1} more" : "")}";
    }

    private const string WayOut = "Without saving (a save stores the wrong path), close the assembly and the document of the same name (doc_close), then " +
                                  "doc_open the assembly; if both files are needed at once, asm_replace one by a copy under a unique file name.";

    /// <summary>The one warning of a call, the first files named; null for none.</summary>
    public static string? Warning(IReadOnlyList<Other> others) => others.Count == 0 ? null
        : $"{others.Count} component file(s) are not the ones the assembly uses, as SOLIDWORKS takes a document of the same name that is already loaded: " +
          string.Join("; ", others.Take(Named).Select(o => $"'{o.Loaded}' instead of '{o.Right}' ({o.Where})")) +
          $"{(others.Count > Named ? $"; and {others.Count - Named} more (model_review lists them)" : "")}. {WayOut}";

    private const int Named = 3;

    /// <summary>model_review's message for one file.</summary>
    public static string Issue(Other o) =>
        $"shows '{o.Loaded}', where '{Path.GetFileName(o.Assembly)}' uses '{o.Right}': SOLIDWORKS takes a document of the same name that is already loaded" +
        $"{(o.Unsaved ? " (if the component was replaced on purpose since that assembly was last saved, save it and this goes)" : "")}. {WayOut}";

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
