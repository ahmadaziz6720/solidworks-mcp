using System.Globalization;
using System.Text.RegularExpressions;

namespace SolidWorksMcp.Core.Services;

// Interop-free half of equation_set's bare-number warning (linked into the offline unit tests).

/// <summary>What the value of an equation's right-hand side is used as; Global = a global variable that says nothing about it.</summary>
internal enum EquationTarget { Global, Length, Angle, Count, Unknown }

/// <summary>The powers of length and angle in a value: 60mm is (1, 0), 30deg (0, 1), a count or a ratio (0, 0).</summary>
internal readonly record struct UnitKind(double Length, double Angle)
{
    public static readonly UnitKind None = new(0, 0), Len = new(1, 0), Ang = new(0, 1);
}

/// <summary>
/// The numbers of an equation written without a unit that stand for a length (S216). SOLIDWORKS reads a bare number in the
/// document's units: right for a count, a factor, a function's argument and an angle in degrees (whose decimals it takes
/// only bare, S242), a likely slip on a length. What a number stands for is read from what it is added to or compared
/// with, through the definitions of the names used, and from what the equation drives.
/// </summary>
internal static class EquationUnits
{
    /// <summary>
    /// A part of an expression: its unit kind (null = not known), whether it is made of bare numbers only, and the bare
    /// numbers whose meaning the rest of the expression still decides.
    /// </summary>
    private sealed record Term(UnitKind? Kind, bool Bare, List<string> Free);

    /// <summary>
    /// The bare numbers of <paramref name="expression"/> to warn of. <paramref name="kindOf"/> gives the unit kind of a
    /// quoted name (null = not known); <paramref name="degrees"/> is false in a document whose angles are in radians, where
    /// a bare angle is one to warn of too. What does not parse gives the numbers found up to there.
    /// </summary>
    public static List<string> BareNumbers(string expression, EquationTarget target, Func<string, UnitKind?>? kindOf = null, bool degrees = true)
    {
        var p = new Parser(expression, kindOf ?? (_ => null), degrees);
        var t = p.Sum();
        bool warn = target switch
        {
            EquationTarget.Length => true,
            EquationTarget.Angle => !degrees,
            EquationTarget.Count => false,
            // A whole number alone on a global is taken as a count (Lanes = 5); with a decimal it may be a length.
            EquationTarget.Global when t.Bare => t.Free.Any(n => n.Contains('.')),
            _ => t.Kind is null,
        };
        if (warn) p.Found.AddRange(t.Free);
        return p.Found.Distinct().ToList();
    }

    /// <summary>
    /// The unit kind of each name an equation can use: a dimension's as <paramref name="dimension"/> gives it, a global
    /// variable's from its definition in <paramref name="rows"/> (a bare number is a count or a factor), through others.
    /// </summary>
    public static Func<string, UnitKind?> Resolver(IEnumerable<(string Lhs, string Text)> rows, Func<string, UnitKind?> dimension)
    {
        var defs = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var (lhs, text) in rows) defs.TryAdd(lhs.Trim(), EquationReadback.Rhs(text));
        var memo = new Dictionary<string, UnitKind?>(StringComparer.OrdinalIgnoreCase);
        return Resolve;

        UnitKind? Resolve(string name)
        {
            if (memo.TryGetValue(name, out var known)) return known;
            memo[name] = null; // a circular reference has no kind
            return memo[name] = name.Contains('@') ? dimension(name)
                : defs.TryGetValue(name, out var rhs) && rhs is not null ? new Parser(rhs, Resolve, true).Sum().Kind : null;
        }
    }

    /// <summary>What a global variable stands for by the definition it had, or Global when that says nothing.</summary>
    public static EquationTarget TargetOf(UnitKind? before) =>
        before == UnitKind.Len ? EquationTarget.Length : before == UnitKind.Ang ? EquationTarget.Angle : EquationTarget.Global;

    /// <summary>The call's one warning for every row's bare numbers, or null.</summary>
    public static string? Warning(IReadOnlyList<(string Text, List<string> Bare)> rows)
    {
        var with = rows.Where(r => r.Bare.Count > 0).ToList();
        if (with.Count == 0) return null;
        return "Bare number(s) " + string.Join("; ", with.Take(6).Select(r => $"{string.Join(", ", r.Bare)} in {r.Text}")) +
               (with.Count > 6 ? $"; and in {with.Count - 6} more rows" : "") +
               " are read in the document's units: write the unit on a length (60mm). A count, a factor or an angle in degrees is right without one.";
    }

    private sealed class Parser(string s, Func<string, UnitKind?> kindOf, bool degrees)
    {
        private static readonly Regex NumberRx = new(@"\G(?:\d+\.?\d*|\.\d+)(?:[eE][+-]?\d+)?", RegexOptions.CultureInvariant);
        private static readonly Regex WordRx = new(@"\G[A-Za-zµ°_][A-Za-zµ°_0-9]*", RegexOptions.CultureInvariant);

        private int _i;
        private int _inFunction;

        /// <summary>The bare numbers already known to stand for a length (or for something not known).</summary>
        public List<string> Found { get; } = [];

        public Term Sum()
        {
            var terms = new List<Term> { Product() };
            while (Eat('+') || Eat('-')) terms.Add(Product());
            return Alike(terms);
        }

        private bool Eat(char c)
        {
            while (_i < s.Length && char.IsWhiteSpace(s[_i])) _i++;
            if (_i >= s.Length || s[_i] != c) return false;
            _i++;
            return true;
        }

        /// <summary>Values that are added, compared or given in place of each other, so of one kind.</summary>
        private Term Alike(List<Term> terms)
        {
            if (terms.Count == 1) return terms[0];
            var free = terms.SelectMany(t => t.Free).ToList();
            var known = terms.Where(t => !t.Bare).ToList();
            if (known.Count == 0) return new(UnitKind.None, true, free);
            if (known.Any(t => t.Kind == UnitKind.Len)) return Told(UnitKind.Len, free);
            if (known.Any(t => t.Kind is null)) return new(null, false, free);
            var kind = known[0].Kind!.Value;
            if (kind == UnitKind.None) return new(kind, false, free); // unless it drives a length
            return kind == UnitKind.Ang && !degrees ? Told(kind, free) : new(kind, false, []);
        }

        private Term Told(UnitKind kind, List<string> free)
        {
            Found.AddRange(free);
            return new(kind, false, []);
        }

        private Term Product()
        {
            var a = Signed();
            while (true)
            {
                bool times = Eat('*');
                if (!times && !Eat('/')) return a;
                var b = Signed();
                Drop(a);
                Drop(b);
                UnitKind? kind = a.Kind is { } x && b.Kind is { } y
                    ? times ? new UnitKind(x.Length + y.Length, x.Angle + y.Angle) : new UnitKind(x.Length - y.Length, x.Angle - y.Angle)
                    : null;
                a = new(kind, a.Bare && b.Bare, []);
            }
        }

        /// <summary>A factor's bare numbers: no length, unless they are added to something not known outside a function.</summary>
        private void Drop(Term t)
        {
            if (!t.Bare && t.Kind is null && _inFunction == 0) Found.AddRange(t.Free);
        }

        private Term Signed()
        {
            if (Eat('-') || Eat('+')) return Signed();
            var a = Atom();
            if (!Eat('^')) return a;
            double sign = Eat('-') ? -1 : 1;
            int start = _i;
            var b = Atom();
            Drop(a);
            Drop(b);
            UnitKind? kind = null;
            if (a.Kind == UnitKind.None) kind = UnitKind.None;
            else if (a.Kind is { } k && double.TryParse(s[start.._i], NumberStyles.Float, CultureInfo.InvariantCulture, out double n))
                kind = new UnitKind(k.Length * sign * n, k.Angle * sign * n);
            return new(kind, a.Bare && b.Bare, []);
        }

        private Term Atom()
        {
            if (Eat('('))
            {
                var t = Sum();
                Eat(')');
                return t;
            }
            if (Eat('"'))
            {
                int close = s.IndexOf('"', _i);
                string name = (close < 0 ? s[_i..] : s[_i..close]).Trim();
                _i = close < 0 ? s.Length : close + 1;
                return new(kindOf(name), false, []);
            }
            if (NumberRx.Match(s, _i) is { Success: true } m)
            {
                _i += m.Length;
                if (_i < s.Length && s[_i] is '"' or '\'')
                {
                    _i++; // 5" or 5'
                    return new(UnitKind.Len, false, []);
                }
                int end = _i;
                while (_i < s.Length && s[_i] == ' ') _i++;
                if (WordRx.Match(s, _i) is { Success: true } unit)
                {
                    _i += unit.Length;
                    UnitKind? kind = EquationReadback.UnitFactor(unit.Value.ToLowerInvariant()) is { } u ? (u.Angle ? UnitKind.Ang : UnitKind.Len) : null;
                    return new(kind, false, []);
                }
                _i = end;
                return new(UnitKind.None, true, [m.Value]);
            }
            if (WordRx.Match(s, _i) is { Success: true } word)
            {
                _i += word.Length;
                if (Eat('(')) return Function(word.Value.ToLowerInvariant());
                return new(word.Value.Equals("pi", StringComparison.OrdinalIgnoreCase) ? UnitKind.None : null, false, []);
            }
            return new(null, false, []);
        }

        private Term Function(string name)
        {
            _inFunction++;
            var args = new List<Term>();
            do args.Add(Compared());
            while (Eat(',') || Eat(';'));
            Eat(')');
            _inFunction--;
            var first = args[0];
            switch (name)
            {
                case "iif" when args.Count == 3: // either value is the result
                    return Alike([args[1], args[2]]);
                case "abs" or "int":
                    return new(first.Kind, first.Bare, []);
                case "sqr":
                    return new(first.Kind is { } k ? new UnitKind(k.Length / 2, k.Angle / 2) : null, first.Bare, []);
                case "arcsin" or "arccos" or "atn" or "arcsec" or "arccosec" or "arccotan":
                    return new(UnitKind.Ang, false, []);
                case "sin" or "cos" or "tan" or "sec" or "cosec" or "cotan" or "exp" or "log" or "sgn":
                    return new(UnitKind.None, false, []);
                default:
                    return new(null, false, []);
            }
        }

        private Term Compared()
        {
            var a = Sum();
            bool compared = false;
            while (Eat('<') || Eat('>') || Eat('=')) compared = true;
            if (!compared) return a;
            Alike([a, Sum()]);
            return new(UnitKind.None, false, []);
        }
    }
}
