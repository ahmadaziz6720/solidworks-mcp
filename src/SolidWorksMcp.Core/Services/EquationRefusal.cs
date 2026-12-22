using System.Globalization;
using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Services;

// Interop-free half of equation_set's refusal texts (linked into the offline unit tests).

/// <summary>
/// What an equation SOLIDWORKS refused says about the reason: a form it does not take (S242), a row that reads the variable
/// from above it, and the rows of a refused batch that hold one by one (S227). None of it is the state that refuses every
/// equation (S92), whose hint is <see cref="EquationReadback.RestartHintFor"/>.
/// </summary>
internal static class EquationRefusal
{
    private static readonly Regex QuotedRx = new(@"""[^""]*""", RegexOptions.CultureInvariant);
    private static readonly Regex SqrtRx = new(@"\bsqrt\s*\(", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex AngleRx = new(@"(?<![\w.])((?:\d+\.?\d*|\.\d+)(?:e[+-]?\d+)?)\s*(deg|°|rad)(?!\w)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public const string Syntax = "Check the syntax: names in double quotes, units on numbers (60mm), operators and function names; and that the " +
                                 "value is one the dimension can take (a depth of 0 is refused).";
    public const string PlainRefused = " If a plain \"W\" = 1mm is refused too, SOLIDWORKS refuses every equation until it is restarted.";

    /// <summary>
    /// The hint for a form SOLIDWORKS 2023 does not take, seen in the text alone, or null: sqrt (its function is sqr), an
    /// angle with a decimal and its unit (5.5deg; 5deg is taken), and one in rad (refused with a decimal, else read rounded:
    /// 1rad as 57.3). <paramref name="ang"/> is the document's radians per angle unit, in which it reads a bare number.
    /// </summary>
    public static string? FormHint(string expression, double ang)
    {
        string s = QuotedRx.Replace(expression, "\"\"");
        var hints = new List<string>();
        if (SqrtRx.IsMatch(s)) hints.Add("SOLIDWORKS' square root is sqr(): write sqr(...) for sqrt(...).");
        var angles = AngleRx.Matches(s)
            .Where(m => m.Groups[1].Value.IndexOfAny(['.', 'e', 'E']) >= 0 || m.Groups[2].Value.Equals("rad", StringComparison.OrdinalIgnoreCase))
            .Select(m => $"{Bare(m.Groups[1].Value, m.Groups[2].Value, ang)} for {m.Value}").Distinct().ToList();
        if (angles.Count > 0)
            hints.Add("SOLIDWORKS does not take an angle with a decimal and a unit, or one in rad: write the bare number, in the document's angle unit (" +
                      string.Join(", ", angles.Take(4)) + ").");
        return hints.Count == 0 ? null : string.Join(" ", hints);
    }

    private static string Bare(string number, string unit, double ang)
    {
        double v = double.Parse(number, NumberStyles.Float, CultureInfo.InvariantCulture) *
                   EquationReadback.UnitFactor(unit.ToLowerInvariant())!.Value.Factor / ang;
        return v.ToString("0.########", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// The message part and the hint for a changed variable whose old value SOLIDWORKS kept while <paramref name="above"/>,
    /// rows it stands below, read it (S227); empty and null when there is none.
    /// </summary>
    public static (string Why, string? Hint) ReadFromAbove(string lhs, string expression, int index,
        IReadOnlyList<(int Index, string Lhs, string Expression)> above)
    {
        if (above.Count == 0) return ("", null);
        string rows = string.Join(", ", above.Take(4).Select(r => $"\"{r.Lhs}\" = {r.Expression} (row {r.Index})")) +
                      (above.Count > 4 ? $" and {above.Count - 4} more" : "");
        string again = string.Join(", ", above.Take(4).Select(r => $"{{lhs:'{r.Lhs}', expression:'{r.Expression}'}}")) + (above.Count > 4 ? ", ..." : "");
        return ($"; {rows} {(above.Count == 1 ? "reads" : "read")} \"{lhs}\" and {(above.Count == 1 ? "stands" : "stand")} above it (row {index}), " +
                "where SOLIDWORKS can refuse the change",
            $"If the value is right, give what reads it again in the same call, unchanged: equations:[{{lhs:'{lhs}', expression:'{expression}'}}, {again}].");
    }

    /// <summary>
    /// What the try row by row of a refused batch showed (S227): the rows that held, in the order they held, those refused
    /// alone too, and those not tried because the time for it, <paramref name="limitSeconds"/>, was up. <paramref name="cause"/> is
    /// what the refused rows' own text shows; the hint is null when neither says anything about the reason.
    /// </summary>
    public static (string Message, string? Hint) Apart(IReadOnlyList<string> held, IReadOnlyList<string> refused, IReadOnlyList<string> untried,
        double trySeconds, int limitSeconds, string? cause = null)
    {
        if (held.Count == 0 && refused.Count == 0)
            return ($"The rows were not tried one by one, which the call's time does not allow (one try takes about {trySeconds.ToString("0", CultureInfo.InvariantCulture)} s); they may hold apart.", null);
        string left = untried.Count == 0 ? "" : $" The {limitSeconds} s for it ran out; not tried: {Names(untried)}.";
        if (held.Count == 0)
            return ($"Tried one by one, none of {refused.Count} held.{left}", cause);
        string message = $"Tried one by one, {held.Count} of {held.Count + refused.Count + untried.Count} held, in this order: {Names(held)}." +
                         (refused.Count == 0 ? "" : $" Refused alone too: {Names(refused)}.") + left + " None of them stays applied.";
        return (message, refused.Count > 0
            ? $"The rows that held can go in without {Names(refused)}. For what is refused: {cause ?? Syntax}"
            : untried.Count > 0 ? "Send the rows one a call, those that held first, in the order named."
            : "Each row is valid: send them one a call, in the order named.");
    }

    private static string Names(IReadOnlyList<string> rows) =>
        string.Join(", ", rows.Take(20).Select(r => $"\"{r}\"")) + (rows.Count > 20 ? $" and {rows.Count - 20} more" : "");
}
