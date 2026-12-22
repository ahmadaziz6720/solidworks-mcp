using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>S214: what a vba_run's script and the state it leaves are read for.</summary>
public class VbaCodeTests
{
    private enum swTestKind_e { swTestOne = 1, swTestSeven = 7 }

    /// <summary>The constants of this test assembly, as an add-in's (not in a macro) or as swconst's.</summary>
    private static SwConstants Constants(bool inMacro = false)
    {
        Assert.Equal(7, (int)swTestKind_e.swTestSeven);
        return new SwConstants().Add(typeof(VbaCodeTests).Assembly.Location, inMacro);
    }

    [Theory]
    [InlineData("x = swTestSeven", "swTestSeven")]
    [InlineData("swDoc.Extension.SetUserPreferenceInteger swFoo, 0, swBar_Baz", "swFoo,swBar_Baz")]
    [InlineData("Select Case t\nCase swFoo, SWFOO\nEnd Select", "swFoo")]
    [InlineData("If t = swFoo Then swBar = 1 Else Echo swBaz", "swFoo,swBaz")]
    [InlineData("Echo a, _\n   swFoo", "swFoo")]
    [InlineData("Echo \"a \"\"swNo\"\" b\" & swFoo ' swNo", "swFoo")]
    public void A_name_the_script_reads_and_never_sets_is_found(string code, string names) =>
        Assert.Equal(names.Split(','), VbaCode.UnsetNames(code));

    [Theory]
    [InlineData("Const swFoo = 3, swBar = 4\nEcho swFoo + swBar")]
    [InlineData("Dim swFoo As Long, swBar(3) As Double\nEcho swFoo\nx = swBar")]
    [InlineData("swFoo = 3: Echo swFoo")]
    [InlineData("Set swModel = swApp.ActiveDoc\nx = swModel Is Nothing\nEcho swModel.GetTitle")]
    [InlineData("For swI = 1 To 3\nEcho swI\nNext swI\nFor Each swF In a\nEcho swF\nNext")]
    [InlineData("End Sub\nPublic Enum swKind\nswFoo\nswBar = 4\nEnd Enum\nFunction swSum(swA As Long, ByVal swB) As Long\nswSum = swA + swB\nEcho swFoo + swBar")]
    [InlineData("' swFoo\nRem swFoo\nEcho \"swFoo\"")]
    [InlineData("' a comment that runs on _\nswFoo\nEcho 1")]
    [InlineData("On Error GoTo swErr\nx.swProp = 1\ny = x.swProp\nf swArg:=2\nswErr:\nEcho swCall(1)")]
    [InlineData("Dim t As swFoo_e\nEcho swFoo_e.swBar")]
    [InlineData("Echo swDoc Is Nothing")]
    public void A_name_the_script_sets_or_that_is_no_value_is_left_alone(string code) => Assert.Empty(VbaCode.UnsetNames(code));

    [Fact]
    public void The_wrapper_checks_the_names_before_the_code_runs()
    {
        string w = VbaText.Wrap("Echo swFoo", @"C:\t\o.txt", "", ["swFoo"]);
        int check = w.IndexOf("If IsEmpty(swFoo) Then Print #mcpFn, \"N|swFoo\"", StringComparison.Ordinal);
        Assert.InRange(check, w.IndexOf("\"started\"", StringComparison.Ordinal), w.IndexOf("    mcpUser", StringComparison.Ordinal));
        Assert.DoesNotContain("IsEmpty", VbaText.Wrap("Echo 1", @"C:\t\o.txt", ""));
    }

    [Fact]
    public void An_empty_name_is_told_with_its_number_where_that_is_known()
    {
        var notes = VbaCode.EmptyNotes(["swTestSeven", "swTestOnee"], Constants());
        Assert.Equal(2, notes.Count);
        Assert.Contains("Write the number: swTestSeven = 7.", notes[0]);
        Assert.Contains("swTestOnee", notes[1]);
        Assert.Contains("check the spelling", notes[1]);
        Assert.Empty(VbaCode.EmptyNotes([], Constants()));
    }

    [Fact]
    public void An_enum_type_the_macro_does_not_know_is_told_after_a_failed_run()
    {
        const string code = "Dim t As swTestKind_e\nt = swTestKind_e.swTestSeven";
        Assert.Equal(["A macro has no type 'swTestKind_e': declare it As Long.",
            "A macro has no type 'swTestKind_e': write 7 for swTestKind_e.swTestSeven."], VbaCode.TypeNotes(code, Constants()));
        Assert.Empty(VbaCode.TypeNotes(code, Constants(inMacro: true)));
        Assert.Empty(VbaCode.TypeNotes(code, SwConstants.FromInstall(Path.Combine(Path.GetTempPath(), "no such folder")))); // nothing read: nothing said
    }

    [Fact]
    public void A_call_is_seen_in_the_code_and_not_in_a_comment()
    {
        Assert.True(VbaCode.Uses("ok = d.accessselections(m, Nothing)", "AccessSelections"));
        Assert.False(VbaCode.Uses("' d.AccessSelections\nEcho \"AccessSelections\"", "AccessSelections"));
    }

    [Fact]
    public void The_rollback_bar_is_named_with_what_left_it_and_the_way_back()
    {
        Assert.Null(RunReadback.Bar([], ["Cut1"], access: true, part: true));
        string moved = RunReadback.Bar(["Cut1", "Fillet1"], [], access: true, part: true)!;
        Assert.Contains("before 'Cut1' after this run: 2 features below it are", moved);
        Assert.Contains("feature_rollback {to:\"end\"}", moved);
        Assert.Contains("AccessSelections", moved);
        string stood = RunReadback.Bar(["Cut1"], ["Cut1"], access: true, part: true)!;
        Assert.Contains("as before the run: 1 feature below it is", stood);
        Assert.DoesNotContain("AccessSelections", stood);
        Assert.DoesNotContain("feature_rollback", RunReadback.Bar(["Cut1"], [], access: false, part: false)); // it takes parts only
    }

    [Fact]
    public void A_document_that_gives_no_units_or_equation_manager_is_broken_and_the_unsaved_ones_come_first()
    {
        Assert.Null(RunReadback.Fault(5, true, true));
        Assert.Null(RunReadback.Fault(1, null, null)); // a drawing is not asked for an equation manager
        Assert.Equal("no units", RunReadback.Fault(null, true, true));
        Assert.Equal("no features", RunReadback.Fault(5, true, false));
        string fault = RunReadback.Fault(-1, false, true)!;
        Assert.Equal("no units and no equation manager", fault);
        string told = RunReadback.Broken("'a'", dirty: true, fault, ["'b'", "'c'"]);
        Assert.InRange(told.IndexOf("'b', 'c'", StringComparison.Ordinal), 0, told.IndexOf("ask the user to restart", StringComparison.Ordinal));
        Assert.Contains("its unsaved changes are lost", told);
        Assert.DoesNotContain("equation manager:", told);
        Assert.DoesNotContain("unsaved changes", RunReadback.Broken("'a'", dirty: false, fault, []));
        Assert.Contains("GetEquationMgr) after each", RunReadback.Broken("'a'", dirty: false, fault, [], heldManager: true));
    }

    [Fact]
    public void A_refused_run_says_whether_it_started_and_that_what_it_did_stays()
    {
        // Seen 2026-12-19: the refusal came after the run had inserted a component, and said nothing of it.
        var stopped = MacroEngine.Refused(thisRunStarted: true, inBreak: false, RunReadback.Did([], 1));
        Assert.Equal(ErrorCodes.VbaError, stopped.Code);
        Assert.Contains("What it did before that stays in the document: the assembly has 1 component more than before it.", stopped.Message);
        Assert.Contains("read it before you do it again", MacroEngine.Refused(true, false, "").Message);
        var never = MacroEngine.Refused(false, true, "");
        Assert.Contains("This run did not start.", never.Message);
        Assert.Contains("break mode", never.Message);
        Assert.Contains("restart SOLIDWORKS", never.Hint);
    }

    [Fact]
    public void The_engine_s_refusal_is_kept_for_every_server_of_the_process_until_a_run_goes_through()
    {
        string dir = Path.Combine(Path.GetTempPath(), "swmcp_unit_" + Guid.NewGuid().ToString("N"));
        try
        {
            int pid = Environment.ProcessId;
            var me = SessionNotes.StartTime(pid)!.Value;
            Assert.Null(MacroEngine.RefusedAt(dir, pid, me));
            MacroEngine.Record(dir, pid, me, null); // nothing kept: nothing to take away
            MacroEngine.Record(dir, pid, me.AddMinutes(-5), new DateTime(2026, 1, 1)); // an earlier process of that pid
            MacroEngine.Record(dir, pid, me, new DateTime(2026, 1, 2, 3, 4, 5));
            Assert.Equal("2026-01-02 03:04:05", MacroEngine.RefusedAt(dir, pid, me));
            Assert.Single(Directory.GetFiles(Path.Combine(dir, "macro-engine")));
            Assert.Contains("2026-01-02 03:04:05", MacroEngine.Status(false, MacroEngine.RefusedAt(dir, pid, me)));
            MacroEngine.Record(dir, pid, me, null);
            Assert.Null(MacroEngine.Status(false, MacroEngine.RefusedAt(dir, pid, me)));
            Assert.Contains("break mode", MacroEngine.Status(true, null));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void Only_the_editor_s_break_mode_counts()
    {
        Assert.True(MacroEngine.IsBreakTitle("wndclass_desked_gsk", "Microsoft Visual Basic for Applications [break]"));
        Assert.False(MacroEngine.IsBreakTitle("wndclass_desked_gsk", "Microsoft Visual Basic for Applications - [Module1 (Code)]"));
        Assert.False(MacroEngine.IsBreakTitle("Notepad", "[break] - Notepad"));
    }
}
