using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Services;

/// <summary>One external reference of a feature (S185): what it holds of another component or file, and whether it still follows it.</summary>
public sealed class ExternalReferenceInfo
{
    /// <summary>The feature that holds it, not in the result: the caller asked for that feature, or reads <see cref="HeldBy"/>.</summary>
    internal string Feature { get; init; } = "";
    /// <summary>In an assembly: the component and the feature of it that hold the reference, e.g. "cover-1: Sketch3".</summary>
    public string? HeldBy { get; init; }
    /// <summary>What it refers to, as SOLIDWORKS names it: "Point1@Sketch2", "Face", "Body"; a lost one only by its kind ("SketchEntity").</summary>
    public required string Entity { get; init; }
    /// <summary>What the feature made of it, SOLIDWORKS' word: "Point", "Surface1", ...</summary>
    public string? UsedAs { get; init; }
    /// <summary>The component it is on, by its full name ("sub-1/plate-1"); none for the assembly's own sketch, or a derived part.</summary>
    public string? Component { get; init; }
    /// <summary>The assembly it was made in.</summary>
    public string? Assembly { get; init; }
    /// <summary>A derived part's source file.</summary>
    public string? File { get; init; }
    /// <summary>in_context | out_of_context | locked | broken (cut on purpose, it stays as it is) | dangling (what it refers to is gone).</summary>
    public required string Status { get; init; }
    /// <summary>Why it is dangling or out of context, as far as the open documents show it.</summary>
    public string? Note { get; init; }
    /// <summary>How many of the same, when more than one (a sketch on four edges of a face).</summary>
    public int? Count { get; init; }
}

/// <summary>The texts of external references, without interop: SOLIDWORKS' "Point1@Sketch2 of sub&lt;1&gt;/plate&lt;2&gt;" taken apart, and back.</summary>
internal static class ExternalReferenceText
{
    // swExternalReferenceStatus_e, as observed on 2023 SP3 (docs/solidworks-api-notes.md).
    public const int Broken = 0, Locked = 1, InContext = 3, OutOfContext = 4, Dangling = 5;

    private const string Of = " of ", OfOwner = "  of  ";
    private static readonly Regex Instance = new(@"^(?<name>.+)<(?<n>\d+)>$", RegexOptions.CultureInvariant);

    public static string StatusName(int status) => status switch
    {
        Broken => "broken", Locked => "locked", InContext => "in_context", OutOfContext => "out_of_context", Dangling => "dangling",
        _ => $"status {status}",
    };

    /// <summary>True when a lock (or, <paramref name="on"/> false, an unlock) still has this reference to change: a broken one never.</summary>
    public static bool LockDiffers(int status, bool on) => status != Broken && (status == Locked) != on;

    /// <summary>"Sketch1  of  Boss-Extrude1", an absorbed sketch with its owner, by the name the tools take: "Sketch1".</summary>
    public static string Own(string feature) => feature.Split(OfOwner)[0];

    /// <summary>"sub&lt;1&gt;/plate&lt;2&gt;" as component names are written here, "sub-1/plate-2"; null when it names no instance (a file).</summary>
    public static string? ComponentName(string? text)
    {
        if (string.IsNullOrEmpty(text)) return null;
        var parts = text.Split('/').Select(p => Instance.Match(p)).ToList();
        return parts.All(m => m.Success) ? string.Join("/", parts.Select(m => $"{m.Groups["name"].Value}-{m.Groups["n"].Value}")) : null;
    }

    /// <summary>
    /// "&lt;entity&gt; of &lt;component or file&gt;" in its two halves. With " of " in a name too, the split is the one whose component is
    /// named after <paramref name="file"/>, else the last. A text without it (another UI language) stays whole.
    /// </summary>
    public static (string Entity, string? Component) Split(string text, string? file)
    {
        string? stem = string.IsNullOrEmpty(file) ? null : Path.GetFileNameWithoutExtension(file);
        int last = text.LastIndexOf(Of, StringComparison.Ordinal), at = last;
        for (int i = last; i > 0 && stem is not null; i = text.LastIndexOf(Of, i - 1, StringComparison.Ordinal))
        {
            string tail = text[(i + Of.Length)..].Split('/')[^1];
            string name = Instance.Match(tail) is { Success: true } m ? m.Groups["name"].Value : tail;
            if (!string.Equals(name, stem, StringComparison.OrdinalIgnoreCase)) continue;
            at = i;
            break;
        }
        return at <= 0 ? (text, null) : (Own(text[..at]), ComponentName(text[(at + Of.Length)..]));
    }

    /// <summary>True when <paramref name="component"/> is <paramref name="deleted"/> or lies in it.</summary>
    public static bool Within(string? component, string deleted) => component is not null &&
        (string.Equals(component, deleted, StringComparison.OrdinalIgnoreCase) || component.StartsWith(deleted + "/", StringComparison.OrdinalIgnoreCase));

    /// <summary>True when "Point1@Sketch2" or "Plane1" is the feature <paramref name="feature"/> or something on it.</summary>
    public static bool OnFeature(string entity, string feature) =>
        string.Equals(entity[(entity.LastIndexOf('@') + 1)..], feature, StringComparison.OrdinalIgnoreCase);

    /// <summary>A component's part as its name gives it: "sub-1/plate-2" → "plate". Its other instances hold the same reference.</summary>
    public static string PartOf(string component)
    {
        string last = component[(component.LastIndexOf('/') + 1)..];
        int dash = last.LastIndexOf('-');
        return dash > 0 ? last[..dash] : last;
    }

    /// <summary>"Point1@Sketch2 of 'plate-1'", for messages.</summary>
    public static string Describe(ExternalReferenceInfo r) =>
        r.Component is { } c ? $"{r.Entity} of '{c}'" : (r.File ?? r.Assembly) is { } f ? $"{r.Entity} of '{Path.GetFileName(f)}'" : r.Entity;

    /// <summary>"3 external reference(s): 2 in context, 1 locked", for model_review's list of what it looked at.</summary>
    public static string Counted(IReadOnlyCollection<ExternalReferenceInfo> refs) =>
        $"{refs.Sum(r => r.Count ?? 1)} external reference(s): " + string.Join(", ", refs.GroupBy(r => r.Status).OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => $"{g.Sum(r => r.Count ?? 1)} {g.Key.Replace('_', ' ')}")) +
        (refs.Where(r => r.Status == "out_of_context").Select(r => r.Note).OfType<string>().Distinct().ToList() is { Count: > 0 } notes
            ? $" ({string.Join("; ", notes.Take(3))})" : "");
}
