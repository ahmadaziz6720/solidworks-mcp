using System.Globalization;
using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Services;

// Interop-free half of the equation tools' value checks (linked into the offline unit tests).

/// <summary>
/// A global variable set to a plain number that SOLIDWORKS reads back as another value, or (<paramref name="FromOthers"/>)
/// a row defined from others that evaluates to non-zero, read as 0 (or as its numbers alone) as every other such row is (S118).
/// </summary>
public sealed record GlobalMisread(string Lhs, string Text, double Read, bool FromOthers = false);

/// <summary>
/// What a value SOLIDWORKS reads for an equation is checked against (equation_set's tier B), and the sign of the state in
/// which SOLIDWORKS refuses every equation (S58 b, S92): in it, a global set to a plain number reads
/// back as another value (60.4mm as 60, 0.5mm as 0; a whole number reads right) and every row defined from others as 0,
/// before any write (S118). equation_list and equation_set read the sign from the document's own globals; where a STEP export left
/// it they put it back (S337, NumberCure), and name the restart, which clears it too, only where that did not.
/// </summary>
internal static class EquationReadback
{
    private static readonly Regex LiteralRx = new(@"^\s*([+-]?(?:\d+\.?\d*|\.\d+)(?:[eE][+-]?\d+)?)\s*([A-Za-zµ°'""]*)\s*$", RegexOptions.CultureInvariant);
    private static readonly Regex RhsRx = new(@"^\s*""[^""]+""\s*=(.*)$", RegexOptions.CultureInvariant);
    private static readonly Regex QuotedRx = new(@"""([^""]+)""", RegexOptions.CultureInvariant);

    public const string RestartHint = "Save the open documents, restart SOLIDWORKS and repeat the call; the equation needs no change.";

    /// <summary>
    /// The restart's message part (S92 d): when the SOLIDWORKS process started, so a restart is read as a later time (sw_status
    /// solidWorksStarted) and not asked; empty when the time can't be read.
    /// </summary>
    public static string StartedClause(DateTime? started) => started is { } t
        ? $" The SOLIDWORKS process started {t.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}; after a restart sw_status solidWorksStarted reads a later time."
        : "";

    /// <summary>
    /// The restart's hint (S92 d): closing the window can leave the process alive, held by the COM references of the other
    /// server processes (sw_status otherServerPids), so the start time is read again before the call is repeated.
    /// </summary>
    public static string RestartHintFor(IReadOnlyList<int>? otherServerPids) =>
        RestartHint + " Closing the window can leave the process alive under the references of the server processes sw_status " +
        "otherServerPids lists" + (otherServerPids is { Count: > 0 } ? $" ({string.Join(", ", otherServerPids)})" : "") +
        ": if solidWorksStarted did not change, it was not restarted. The state a STEP export leaves was looked for " +
        "first, to be put back without a restart: it is not what is here, or it stayed.";

    /// <summary>A single literal such as "60mm", "2.5in", "30deg" or "12": its value and lower-case unit ("" for none).</summary>
    public static (double Value, string Unit)? Literal(string expression)
    {
        var m = LiteralRx.Match(expression);
        if (!m.Success || !double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double v)) return null;
        return (v, m.Groups[2].Value.ToLowerInvariant());
    }

    /// <summary>SI factor of an equation unit (meters or radians per unit), or null for a unit not known here.</summary>
    public static (double Factor, bool Angle)? UnitFactor(string unit) => unit switch
    {
        "mm" => (1e-3, false),
        "cm" => (1e-2, false),
        "m" => (1, false),
        "um" or "µm" => (1e-6, false),
        "nm" => (1e-9, false),
        "in" or "\"" => (0.0254, false),
        "ft" or "'" => (0.3048, false),
        "mil" => (2.54e-5, false),
        "deg" or "°" => (Math.PI / 180, true),
        "rad" => (1, true),
        _ => null,
    };

    /// <summary>The right-hand side of a stored equation ("g" = 60.4mm gives 60.4mm), or null.</summary>
    public static string? Rhs(string text)
    {
        var m = RhsRx.Match(text);
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    /// <summary>
    /// A value SOLIDWORKS reports agrees with an SI quantity, read either in SI or in document units (which one
    /// IEquationMgr.Value uses is not pinned down, so both are accepted; the check still catches wrong values).
    /// </summary>
    public static bool Agrees(double reported, double si, double docFactor) =>
        Close(reported, si) || (docFactor > 0 && Close(reported, si / docFactor));

    /// <summary>A value read agrees with a literal; a unit not known here is not judged (true).</summary>
    public static bool LiteralAgrees(double reported, (double Value, string Unit) lit, double lin, double ang)
    {
        if (lit.Unit.Length == 0) return Close(reported, lit.Value) || Close(reported, lit.Value * lin) || Close(reported, lit.Value * ang);
        if (UnitFactor(lit.Unit) is not { } u) return true;
        return Agrees(reported, lit.Value * u.Factor, u.Angle ? ang : lin);
    }

    public static bool Close(double a, double b) => Math.Abs(a - b) <= 1e-6 * Math.Max(1, Math.Abs(b));

    /// <summary>
    /// Every global variable defined by a plain number whose value read back is another (rows as equation_list reads them;
    /// lin and ang are the document's meters and radians per unit). A row with no value, or not a plain number, or in a
    /// unit not known here, is not judged. In the state a whole number reads right, so the rows defined from others are
    /// judged too (S118): each is evaluated from the rows' own definitions, through globals, dimension rows and the
    /// dimensions with no row whose values <paramref name="known"/> gives (document units); when every row that evaluates
    /// to a non-zero value reads 0, or its numbers alone with every name taken as 0 ("W" + 5mm as 5), each is named. A row
    /// that evaluates to 0, or uses a function, a comment or a name with no row and no value, is not judged.
    /// </summary>
    public static List<GlobalMisread> Misreads(IEnumerable<(string Lhs, string Text, bool Global, double? Value)> rows, double lin, double ang,
        IReadOnlyDictionary<string, double>? known = null)
    {
        var all = rows.ToList();
        var found = new List<GlobalMisread>();
        foreach (var r in all)
        {
            if (!r.Global || r.Value is not double read || Rhs(r.Text) is not { } rhs || Literal(rhs) is not { } lit) continue;
            if (lit.Unit.Length > 0 && UnitFactor(lit.Unit) is null) continue;
            if (lit.Unit == "rad") continue; // read rounded in a good session too: 1rad as 57.3 (S242's probe)
            if (!LiteralAgrees(read, lit, lin, ang) && !found.Any(f => string.Equals(f.Lhs, r.Lhs, StringComparison.OrdinalIgnoreCase)))
                found.Add(new GlobalMisread(r.Lhs, r.Text, read));
        }
        var derived = FromOthers(all, lin, ang, known);
        if (derived.Count > 0 && derived.All(d => d.InState))
            found.AddRange(derived.Where(d => !found.Any(f => string.Equals(f.Lhs, d.Row.Lhs, StringComparison.OrdinalIgnoreCase)))
                .Select(d => new GlobalMisread(d.Row.Lhs, d.Row.Text, d.Row.Value!.Value, FromOthers: true)));
        return found;
    }

    /// <summary>
    /// The rows with a value that are not a plain number and evaluate, from the rows' definitions, to a value that is
    /// neither 0 nor what the row's numbers give alone; each with whether it reads as in the state (0, or those numbers
    /// alone) and not its value (in document units or SI).
    /// </summary>
    private static List<((string Lhs, string Text, bool Global, double? Value) Row, bool InState)> FromOthers(
        List<(string Lhs, string Text, bool Global, double? Value)> rows, double lin, double ang, IReadOnlyDictionary<string, double>? known)
    {
        var defs = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in rows) defs.TryAdd(r.Lhs.Trim(), Rhs(r.Text));
        var memo = new Dictionary<string, double?>(StringComparer.OrdinalIgnoreCase);
        var busy = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        double? Resolve(string name)
        {
            if (memo.TryGetValue(name, out var v)) return v;
            if (!defs.TryGetValue(name, out var rhs)) return known is not null && known.TryGetValue(name, out var k) ? k : null;
            if (rhs is null || !busy.Add(name)) return null; // no expression, or a circular reference
            v = Evaluate(rhs, Resolve, lin, ang);
            busy.Remove(name);
            return memo[name] = v;
        }
        bool Agree(double read, double v) => Close(read, v) || Close(read, v * lin) || Close(read, v * ang);
        var list = new List<((string Lhs, string Text, bool Global, double? Value) Row, bool InState)>();
        foreach (var r in rows)
        {
            if (r.Value is not double read || Rhs(r.Text) is not { } rhs || Literal(rhs) is not null) continue;
            if (Resolve(r.Lhs.Trim()) is not double t || Close(t, 0)) continue;
            double? alone = Evaluate(rhs, _ => 0, lin, ang);
            if (alone is double a && Close(t, a)) continue;
            list.Add((r, !Agree(read, t) && (read == 0 || alone is double z && Agree(read, z))));
        }
        return list;
    }

    /// <summary>The names an equation uses that no row defines (dimensions driven in the model), each once.</summary>
    public static List<string> NamesWithNoRow(IEnumerable<string> texts)
    {
        var list = texts.ToList();
        var lhs = new HashSet<string>(list.Select(t => QuotedRx.Match(t) is { Success: true } m ? m.Groups[1].Value.Trim() : ""),
            StringComparer.OrdinalIgnoreCase);
        return list.Select(Rhs).OfType<string>().SelectMany(rhs => QuotedRx.Matches(rhs).Select(m => m.Groups[1].Value.Trim()))
            .Where(n => !lhs.Contains(n)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>
    /// An equation's right-hand side evaluated in document units: numbers (a unit converted to the document's, a bare
    /// number taken as one), quoted names through <paramref name="resolve"/>, + - * / ^ and parentheses. Null for anything
    /// else (a function, a comment, an unknown unit or name, a chained power, a division by 0), so such a row is not judged.
    /// </summary>
    public static double? Evaluate(string rhs, Func<string, double?> resolve, double lin, double ang)
    {
        int i = 0;
        double? r = Sum();
        Skip();
        return r is double v && i == rhs.Length && double.IsFinite(v) ? v : null;

        void Skip() { while (i < rhs.Length && char.IsWhiteSpace(rhs[i])) i++; }
        bool Eat(char c) { Skip(); if (i < rhs.Length && rhs[i] == c) { i++; return true; } return false; }
        double? Sum()
        {
            double? a = Product();
            while (a is not null)
                if (Eat('+')) a = Product() is double b ? a + b : null;
                else if (Eat('-')) a = Product() is double b ? a - b : null;
                else break;
            return a;
        }
        double? Product()
        {
            double? a = Signed();
            while (a is not null)
                if (Eat('*')) a = Signed() is double b ? a * b : null;
                else if (Eat('/')) a = Signed() is double b && b != 0 ? a / b : null;
                else break;
            return a;
        }
        double? Signed() => Eat('-') ? -Signed() : Eat('+') ? Signed() : Power();
        double? Power()
        {
            double? a = Atom();
            if (a is null || !Eat('^')) return a;
            double? b = Eat('-') ? -Atom() : Atom();
            if (b is null || Eat('^')) return null; // a chained power's order is not pinned down here
            double p = Math.Pow(a.Value, b.Value);
            return double.IsFinite(p) ? p : null;
        }
        double? Atom()
        {
            Skip();
            if (i >= rhs.Length) return null;
            if (rhs[i] == '(') { i++; double? v = Sum(); return Eat(')') ? v : null; }
            if (rhs[i] == '"')
            {
                int end = rhs.IndexOf('"', i + 1);
                if (end < 0) return null;
                string name = rhs[(i + 1)..end].Trim();
                i = end + 1;
                return resolve(name);
            }
            var m = NumberRx.Match(rhs, i);
            if (!m.Success || m.Index != i) return null;
            i += m.Length;
            double n = double.Parse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture);
            string unit = m.Groups[2].Value.ToLowerInvariant();
            if (unit.Length == 0) return n;
            return UnitFactor(unit) is { } u ? n * u.Factor / (u.Angle ? ang : lin) : null;
        }
    }

    private static readonly Regex NumberRx = new(@"(\d+\.?\d*|\.\d+)([A-Za-zµ°]*)", RegexOptions.CultureInvariant);

    /// <summary>The sign, as a sentence without its full stop: which globals read as what, and the state it shows.</summary>
    public static string Sign(IReadOnlyList<GlobalMisread> misreads)
    {
        var plain = misreads.Where(m => !m.FromOthers).ToList();
        var derived = misreads.Where(m => m.FromOthers).ToList();
        var reads = new List<string>();
        if (plain.Count > 0)
            reads.Add(string.Join(", ", plain.Take(4).Select(m => $"{m.Text.Trim()} as {F(m.Read)}")) +
                      (plain.Count > 4 ? $" and {plain.Count - 4} more" : ""));
        if (derived.Count > 0)
            reads.Add((derived.Count == 1 ? "the one row" : $"all {derived.Count} rows") + " defined from others that evaluate to non-zero as 0" +
                      (derived.Any(m => m.Read != 0) ? " or as their numbers alone, the names taken as 0" : "") + " (" +
                      string.Join(", ", derived.Take(3).Select(m => $"\"{m.Lhs}\"")) +
                      (derived.Count > 3 ? $" and {derived.Count - 3} more" : "") + ")");
        var what = new List<string>();
        if (plain.Count > 0) what.Add("a global set to a number read back as another");
        if (derived.Count > 0) what.Add("rows over non-zero values read as if every name were 0");
        return "SOLIDWORKS reads " + string.Join("; it reads ", reads) + ": " + string.Join(" and ", what) +
               ", the sign of the state in which SOLIDWORKS refuses or misreads every equation, in any document, until it is restarted";
    }

    /// <summary>equation_list's warning: its values are not to be trusted.</summary>
    public static string ListWarning(IReadOnlyList<GlobalMisread> misreads, DateTime? started = null) =>
        Sign(misreads) + ". The values listed are not to be trusted (rows defined from others read wrong too). Save the open " +
        "documents and restart SOLIDWORKS before any equation_set, then read again." + StartedClause(started);

    /// <summary>equation_set's warning after a call whose own checks passed.</summary>
    public static string SetWarning(IReadOnlyList<GlobalMisread> misreads, DateTime? started = null) =>
        Sign(misreads) + ". Values read in this state are not to be trusted; save the open documents and restart SOLIDWORKS." +
        StartedClause(started);

    /// <summary>
    /// equation_set's VERIFY_FAILED message and hint: <paramref name="what"/> is what failed, <paramref name="restored"/> the
    /// rollback's sentence. While the sign shows, the state and the restart are named in place of the expression;
    /// without it, <paramref name="hint"/> names the reason where one is known.
    /// </summary>
    public static (string Message, string Hint) VerifyFailed(string what, string restored, IReadOnlyList<GlobalMisread> misreads,
        DateTime? started = null, IReadOnlyList<int>? otherServerPids = null, string? hint = null) =>
        misreads.Count == 0
            ? ($"{what}. {restored}", hint ?? "Check the expression (units, quoted names, existing variables) and the dimension name.")
            : ($"{what}. {Sign(misreads)}; the expression is likely not at fault.{StartedClause(started)} {restored}", RestartHintFor(otherServerPids));

    /// <summary>An equation changed in place that SOLIDWORKS dropped, keeping the old text; the guess at the value only when the sign or another reason is not <paramref name="told"/>.</summary>
    public static string KeptPrevious(string previous, string expression, bool told) =>
        $"SOLIDWORKS kept the previous equation {previous} and did not take {expression}" +
        (told ? "" : " (a value the dimension can't have, such as 0?)");

    private static string F(double v) => v.ToString("0.######", CultureInfo.InvariantCulture);
}
