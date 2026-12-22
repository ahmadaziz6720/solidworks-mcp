using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>equation_set's refusal texts (S227, S242) and its bare-number warning (S216).</summary>
public class EquationRefusalTests
{
    private const double Deg = Math.PI / 180;

    [Theory]
    [InlineData("sqrt(2)", "write sqr(...) for sqrt(...)")]
    [InlineData("\"W\" * SQRT (2)", "write sqr(...) for sqrt(...)")]
    [InlineData("5.5deg", "(5.5 for 5.5deg)")]
    [InlineData("\"A\" + 5.0 deg", "(5 for 5.0 deg)")]
    [InlineData("sin(.5deg) + cos(12.25deg)", "(0.5 for .5deg, 12.25 for 12.25deg)")]
    [InlineData("1rad", "(57.29577951 for 1rad)")]
    public void A_form_SOLIDWORKS_does_not_take_names_the_one_it_does(string expression, string hint) =>
        Assert.Contains(hint, EquationRefusal.FormHint(expression, Deg));

    [Theory]
    [InlineData("sqr(2)")]
    [InlineData("5deg")]
    [InlineData("sin(5.5)")]
    [InlineData("5.5mm + \"sqrt(5.5deg)\"")] // a name
    [InlineData("2.5 * \"degree\"")]
    [InlineData("foo(2)")]
    public void Any_other_expression_has_no_form_hint(string expression) => Assert.Null(EquationRefusal.FormHint(expression, Deg));

    [Fact]
    public void A_bare_angle_is_given_in_the_document_s_unit() =>
        Assert.Contains("(0.09599311 for 5.5deg)", EquationRefusal.FormHint("5.5deg", 1));

    [Fact]
    public void A_row_above_that_reads_the_variable_is_named_with_the_call_that_restates_it()
    {
        Assert.Equal(("", null), EquationRefusal.ReadFromAbove("gap", "9mm", 54, []));
        var (why, hint) = EquationRefusal.ReadFromAbove("gap", "9mm", 54, [(52, "x", "\"end\" - \"gap\"")]);
        Assert.Equal("; \"x\" = \"end\" - \"gap\" (row 52) reads \"gap\" and stands above it (row 54), where SOLIDWORKS can refuse the change", why);
        Assert.Contains("equations:[{lhs:'gap', expression:'9mm'}, {lhs:'x', expression:'\"end\" - \"gap\"'}]", hint);
    }

    [Fact]
    public void The_try_row_by_row_tells_what_held_what_did_not_and_what_was_not_tried()
    {
        var all = EquationRefusal.Apart(["D4", "D3"], [], [], 0.3, 20);
        Assert.Equal("Tried one by one, 2 of 2 held, in this order: \"D4\", \"D3\". None of them stays applied.", all.Message);
        Assert.Contains("one a call, in the order named", all.Hint);

        var some = EquationRefusal.Apart(["a"], ["b"], ["c"], 9, 20, "write sqr");
        Assert.Equal("Tried one by one, 1 of 3 held, in this order: \"a\". Refused alone too: \"b\". The 20 s for it ran out; not tried: \"c\". " +
                     "None of them stays applied.", some.Message);
        Assert.Contains("without \"b\". For what is refused: write sqr", some.Hint);

        var none = EquationRefusal.Apart([], ["a", "b"], [], 0.3, 20);
        Assert.Equal("Tried one by one, none of 2 held.", none.Message);
        Assert.Null(none.Hint);

        var slow = EquationRefusal.Apart([], [], ["a", "b"], 34.2, 20);
        Assert.Contains("not tried one by one, which the call's time does not allow (one try takes about 34 s); they may hold apart", slow.Message);
        Assert.Null(slow.Hint);
        foreach (var r in new[] { all, some, none, slow }) Assert.DoesNotContain("restart", r.Message + r.Hint);
    }

    // The names of the bare-number tests: a length, counts, a ratio, an angle; "far" is not known.
    private static readonly Func<string, UnitKind?> Kinds = EquationUnits.Resolver(
        [("PCD", "\"PCD\" = 40mm"), ("Lanes", "\"Lanes\" = 5"), ("mid", "\"mid\" = (\"Lanes\" - 1) / 2 + 1"), ("s", "\"s\" = \"PCD\" / \"D1@Sketch1\""),
            ("A", "\"A\" = 30deg"), ("loop", "\"loop\" = \"loop\" + 1")],
        name => name == "D1@Sketch1" ? UnitKind.Len : null);

    [Theory]
    // A count, a factor, a function's argument, an angle: none.
    [InlineData("5", EquationTarget.Global)]
    [InlineData("5", EquationTarget.Count)]
    [InlineData("(\"Lanes\" - 1) / 2 + 1", EquationTarget.Global)]
    [InlineData("(\"mid\" - 1) * \"PCD\"", EquationTarget.Length)]
    [InlineData("\"PCD\" / 2 / sqr(2)", EquationTarget.Length)]
    [InlineData("sqr(1 + \"s\" ^ 2)", EquationTarget.Global)]
    [InlineData("\"PCD\" * (1 - \"s\" / \"mid\")", EquationTarget.Length)]
    [InlineData("\"PCD\" * sin(5.5)", EquationTarget.Length)]
    [InlineData("\"A\" + 5.5", EquationTarget.Angle)]
    [InlineData("\"A\" + 5.5", EquationTarget.Global)]
    [InlineData("5.5", EquationTarget.Angle)]
    [InlineData("60mm", EquationTarget.Length)]
    [InlineData("\"D1@Sketch1\" + 2.5 in", EquationTarget.Length)]
    [InlineData("1e-3m + .5mm - 30deg", EquationTarget.Global)]
    [InlineData("iif(\"PCD\" > 50mm, 3, 2)", EquationTarget.Global)]
    // A length without its unit: told.
    [InlineData("25", EquationTarget.Length, "25")]
    [InlineData("25.5", EquationTarget.Global, "25.5")]
    [InlineData("2 * \"PCD\" + 5", EquationTarget.Global, "5")]
    [InlineData("(\"PCD\" + 5) / 2", EquationTarget.Length, "5")]
    [InlineData("abs(\"PCD\" - 5)", EquationTarget.Global, "5")]
    [InlineData("iif(\"PCD\" > 50, 3, 2)", EquationTarget.Length, "50", "3", "2")]
    [InlineData("\"Lanes\" + 1", EquationTarget.Length, "1")]
    [InlineData("\"far\" + 5", EquationTarget.Global, "5")]
    [InlineData("\"loop\" + 5 + 5", EquationTarget.Global, "5")]
    public void Only_a_length_without_a_unit_is_told(string expression, object target, params string[] bare) =>
        Assert.Equal(bare, EquationUnits.BareNumbers(expression, (EquationTarget)target, Kinds));

    [Fact]
    public void A_bare_angle_is_told_in_a_document_in_radians() =>
        Assert.Equal(["5.5"], EquationUnits.BareNumbers("5.5", EquationTarget.Angle, Kinds, degrees: false));

    [Fact]
    public void A_global_that_was_a_length_stays_one()
    {
        Assert.Equal(EquationTarget.Length, EquationUnits.TargetOf(Kinds("PCD")));
        Assert.Equal(EquationTarget.Angle, EquationUnits.TargetOf(Kinds("A")));
        Assert.Equal(EquationTarget.Global, EquationUnits.TargetOf(Kinds("Lanes")));
        Assert.Equal(EquationTarget.Global, EquationUnits.TargetOf(null));
    }

    [Fact]
    public void A_call_gives_one_warning_for_all_its_rows()
    {
        Assert.Null(EquationUnits.Warning([("\"Lanes\" = 5", [])]));
        string text = EquationUnits.Warning([("\"a\" = 2.5", ["2.5"]), ("\"n\" = 5", []), ("\"b\" = \"a\" + 5", ["5"])])!;
        Assert.StartsWith("Bare number(s) 2.5 in \"a\" = 2.5; 5 in \"b\" = \"a\" + 5 are read in the document's units", text);
        Assert.DoesNotContain("deg", text.Replace("degrees", "")); // the form with a decimal is refused (S242)
        Assert.Contains("in 4 more rows", EquationUnits.Warning([.. Enumerable.Range(0, 10).Select(i => ($"\"a{i}\" = 2.5", new List<string> { "2.5" }))]));
    }
}
