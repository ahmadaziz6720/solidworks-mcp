using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S214: reads a vba_run script for the <c>sw…</c> names it uses (pure; unit-tested). The macro resolves the constants of
/// SOLIDWORKS' own two type libraries (swconst, swcommands), but not those of the add-ins (Simulation, Costing, Motion,
/// DimXpert), and BASIC takes such a name, or a misspelt one, for a new, empty variable: 0, with no error.
/// </summary>
public static class VbaCode
{
    /// <summary>The most names one run checks.</summary>
    public const int MaxNames = 40;

    private static readonly HashSet<string> Declarers = new(StringComparer.OrdinalIgnoreCase)
        { "Dim", "ReDim", "Static", "Const", "Public", "Private", "Global", "Friend", "Declare" };
    private static readonly HashSet<string> Procedures = new(StringComparer.OrdinalIgnoreCase) { "Sub", "Function", "Property", "Event" };
    private static readonly HashSet<string> Predefined = new(StringComparer.OrdinalIgnoreCase) { "swApp", "swDoc" };

    /// <summary>
    /// The statements of <paramref name="code"/> as words and signs, without comments; a string literal is one <c>"</c>. A
    /// line's parts after <c>:</c>, <c>Then</c> and <c>Else</c> are statements of their own; <c> _</c> joins lines.
    /// </summary>
    private static List<List<string>> Statements(string code)
    {
        var all = new List<List<string>>();
        var now = new List<string>();
        void End() { if (now.Count > 0) all.Add(now); now = []; }
        int i = 0, n = code.Length;
        void SkipLine()
        {
            // A comment that ends in " _" runs on to the next line.
            while (i < n)
            {
                if (code[i] == '\n' && !(code[..i].TrimEnd('\r', ' ', '\t') is var before && before.EndsWith(" _", StringComparison.Ordinal))) return;
                i++;
            }
        }
        while (i < n)
        {
            char c = code[i];
            if (c == '\n') { End(); i++; }
            else if (char.IsWhiteSpace(c)) i++;
            else if (c == '\'') SkipLine();
            else if (c == '"')
            {
                for (i++; i < n && code[i] != '\n'; i++)
                    if (code[i] == '"') { if (i + 1 < n && code[i + 1] == '"') i++; else break; }
                if (i < n && code[i] == '"') i++;
                now.Add("\"");
            }
            else if (c == '_' && code.AsSpan(i + 1).TrimStart(" \t\r") is var rest && (rest.Length == 0 || rest[0] == '\n'))
                i = rest.Length == 0 ? n : n - rest.Length + 1; // a line continuation
            else if (char.IsLetter(c))
            {
                int from = i;
                while (i < n && (char.IsLetterOrDigit(code[i]) || code[i] == '_')) i++;
                string word = code[from..i];
                if (now.Count == 0 && word.Equals("Rem", StringComparison.OrdinalIgnoreCase)) { SkipLine(); continue; }
                now.Add(word);
                if (Is(word, "Then") || Is(word, "Else")) End();
            }
            else if (char.IsDigit(c))
            {
                while (i < n && (char.IsLetterOrDigit(code[i]) || code[i] == '.')) i++;
                now.Add("0");
            }
            else if (c == ':' && i + 1 < n && code[i + 1] == '=') { now.Add(":="); i += 2; }
            else if (c == ':') { End(); i++; }
            else { now.Add(c.ToString()); i++; }
        }
        End();
        return all;
    }

    private static bool Is(string word, string other) => word.Equals(other, StringComparison.OrdinalIgnoreCase);
    private static bool IsSwName(string word) => word.Length > 2 && word.StartsWith("sw", StringComparison.OrdinalIgnoreCase);
    private static bool IsWord(string token) => char.IsLetter(token[0]);

    /// <summary>The names the script gives a meaning of its own: declared, assigned, a loop's or a procedure's.</summary>
    private static HashSet<string> Defined(List<List<string>> statements)
    {
        var names = new HashSet<string>(Predefined, StringComparer.OrdinalIgnoreCase);
        bool block = false; // inside Enum or Type … End
        foreach (var s in statements)
        {
            if (block)
            {
                if (Is(s[0], "End")) block = false;
                else names.Add(s[0]);
                continue;
            }
            int at = 0;
            while (at < s.Count && Declarers.Contains(s[at])) at++;
            string word = at < s.Count ? s[at] : "";
            if (Is(word, "Enum") || Is(word, "Type"))
            {
                block = true;
                if (at + 1 < s.Count) names.Add(s[at + 1]);
            }
            else if (Procedures.Contains(word))
            {
                for (int k = at + 1; k < s.Count; k++)
                    if (IsWord(s[k]) && !Is(s[k - 1], "As")) names.Add(s[k]);
            }
            else if (at > 0)
            {
                int depth = 0;
                bool name = true;
                foreach (string t in s.Skip(at))
                {
                    if (t == "(") depth++;
                    else if (t == ")") depth--;
                    else if (t == "," && depth == 0) name = true;
                    else if (name && IsWord(t) && !Is(t, "Preserve") && !Is(t, "WithEvents")) { names.Add(t); name = false; }
                }
            }
            else
            {
                int first = Is(word, "Set") || Is(word, "Let") || Is(word, "For") ? 1 : 0;
                if (first == 1 && s.Count > 1 && Is(s[1], "Each")) first = 2;
                if (first < s.Count && IsWord(s[first]) && (first == 2 || (first + 1 < s.Count && s[first + 1] == "="))) names.Add(s[first]);
            }
        }
        return names;
    }

    /// <summary>
    /// The <c>sw…</c> names the script reads as values and gives no value itself, in the order met. Not a member (after a
    /// dot), a type, a call or an argument's name. The run tells which of them are empty (<see cref="VbaText.Wrap"/>).
    /// </summary>
    public static IReadOnlyList<string> UnsetNames(string code)
    {
        var statements = Statements(code);
        var defined = Defined(statements);
        var found = new List<string>();
        foreach (var s in statements)
            for (int k = 0; k < s.Count && found.Count < MaxNames; k++)
            {
                if (!IsSwName(s[k]) || defined.Contains(s[k]) || found.Contains(s[k], StringComparer.OrdinalIgnoreCase)) continue;
                string before = k > 0 ? s[k - 1] : "", after = k + 1 < s.Count ? s[k + 1] : "";
                if (before is "." or "!" || Is(before, "As") || Is(before, "New") || Is(before, "GoTo") || Is(before, "GoSub") || Is(before, "Resume")) continue;
                if (after is "." or "!" or "(" or ":=" || s.Count == 1) continue; // alone: a label or a call
                found.Add(s[k]);
            }
        return found;
    }

    /// <summary>The enum types (<c>sw…_e</c>) the script names, each with the member asked of it, or null for <c>As sw…_e</c>.</summary>
    public static IReadOnlyList<(string Type, string? Member)> EnumTypes(string code)
    {
        var statements = Statements(code);
        var defined = Defined(statements);
        var found = new List<(string, string?)>();
        foreach (var s in statements)
            for (int k = 0; k < s.Count; k++)
            {
                if (!IsSwName(s[k]) || !s[k].EndsWith("_e", StringComparison.OrdinalIgnoreCase) || defined.Contains(s[k])) continue;
                if (k + 2 < s.Count && s[k + 1] == "." && IsWord(s[k + 2])) found.Add((s[k], s[k + 2]));
                else if (k > 0 && Is(s[k - 1], "As")) found.Add((s[k], null));
            }
        return found.Distinct().ToList();
    }

    /// <summary>Whether the script uses <paramref name="name"/>, outside comments and strings.</summary>
    public static bool Uses(string code, string name) => Statements(code).Any(s => s.Any(t => Is(t, name)));

    /// <summary>
    /// The sentences on the names a run read as empty (<paramref name="empty"/>), with the number to write where
    /// <paramref name="constants"/> knows it; none for no name.
    /// </summary>
    public static IReadOnlyList<string> EmptyNotes(IReadOnlyList<string> empty, SwConstants constants)
    {
        var known = empty.Where(n => constants.Value(n) is not null).ToList();
        var unknown = empty.Except(known).ToList();
        var notes = new List<string>();
        if (known.Count > 0)
            notes.Add($"The script reads {string.Join(", ", known)} as empty (0): a macro has no type library for " +
                      $"{(known.Count > 1 ? "these constants" : "this constant")}. Write the number: {string.Join(", ", known.Select(n => $"{n} = {constants.Value(n)}"))}.");
        if (unknown.Count > 0)
            notes.Add($"The script reads {string.Join(", ", unknown)} as empty (0): {(unknown.Count > 1 ? "they get" : "it gets")} no value in it and " +
                      $"{(unknown.Count > 1 ? "are no constants" : "is no constant")} known here. If meant as a constant of the API, check the spelling or write the number.");
        return notes;
    }

    /// <summary>
    /// For a run that failed: the enum types the macro cannot know (an add-in's, or none at all), on which
    /// <c>As sw…_e</c> does not compile and <c>sw…_e.name</c> fails with 424. None when the constants could not be read.
    /// </summary>
    public static IReadOnlyList<string> TypeNotes(string code, SwConstants constants)
    {
        if (constants.IsEmpty) return [];
        return EnumTypes(code).Where(t => !constants.MacroKnowsType(t.Type)).Select(t => t.Member is null
            ? $"A macro has no type '{t.Type}': declare it As Long."
            : $"A macro has no type '{t.Type}': write {(constants.Value(t.Member) is long v ? $"{v} for {t.Type}.{t.Member}" : $"the number for {t.Type}.{t.Member}")}.").ToList();
    }
}

/// <summary>
/// S214: the names and numbers of the API's constants, read from the interop assemblies SOLIDWORKS installs
/// (<c>api\redist</c>), so they are those of the running release and none is kept in this repository.
/// </summary>
public sealed class SwConstants
{
    private static readonly string[] InMacro = ["swconst", "swcommands"];
    private static readonly string[] Libraries = [.. InMacro, "cosworks", "sldcostingapi", "swmotionstudy", "swdimxpert"];

    private readonly Dictionary<string, long> _values = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _macroTypes = new(StringComparer.OrdinalIgnoreCase);

    public bool IsEmpty => _values.Count == 0;
    public long? Value(string name) => _values.TryGetValue(name, out long v) ? v : null;
    /// <summary>Whether <paramref name="type"/> is an enum of a type library a macro has.</summary>
    public bool MacroKnowsType(string type) => _macroTypes.Contains(type);

    /// <summary>The constants of the SOLIDWORKS installed in <paramref name="installDir"/>; what can't be read is left out.</summary>
    public static SwConstants FromInstall(string? installDir)
    {
        var c = new SwConstants();
        if (string.IsNullOrEmpty(installDir)) return c;
        foreach (string lib in Libraries)
            c.Add(Path.Combine(installDir, "api", "redist", $"SolidWorks.Interop.{lib}.dll"), InMacro.Contains(lib));
        return c;
    }

    /// <summary>Adds the enums of one assembly, read as data: nothing of it is loaded.</summary>
    public SwConstants Add(string assembly, bool inMacro)
    {
        try
        {
            using var pe = new PEReader(File.OpenRead(assembly));
            var md = pe.GetMetadataReader();
            foreach (var type in md.TypeDefinitions.Select(md.GetTypeDefinition))
            {
                if (type.BaseType.Kind != System.Reflection.Metadata.HandleKind.TypeReference) continue;
                var parent = md.GetTypeReference((TypeReferenceHandle)type.BaseType);
                if (!md.StringComparer.Equals(parent.Name, "Enum") || !md.StringComparer.Equals(parent.Namespace, "System")) continue;
                if (inMacro) _macroTypes.Add(md.GetString(type.Name));
                foreach (var field in type.GetFields().Select(md.GetFieldDefinition))
                {
                    var constant = field.GetDefaultValue();
                    if (constant.IsNil) continue;
                    var value = md.GetConstant(constant);
                    if (value.TypeCode == ConstantTypeCode.Int32)
                        _values.TryAdd(md.GetString(field.Name), md.GetBlobReader(value.Value).ReadInt32());
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or BadImageFormatException or InvalidOperationException)
        {
            // no such library in this release: its names stay unknown
        }
        return this;
    }
}
