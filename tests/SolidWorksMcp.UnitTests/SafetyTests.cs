using System.Diagnostics;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Files;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Win32;
using Xunit;

namespace SolidWorksMcp.UnitTests;

public sealed class PathPolicyTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "swmcp-pathpolicy-" + Guid.NewGuid().ToString("N"));
    private readonly PathPolicy _p;

    public PathPolicyTests()
    {
        Directory.CreateDirectory(_root);
        _p = new PathPolicy(Path.Combine(_root, "out"), [_root], allowNetwork: false, backupDir: Path.Combine(_root, "backups"));
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void A_written_file_is_the_server_s_only_while_it_is_as_the_server_left_it()
    {
        string file = _p.ForWrite("copy.sldprt", overwrite: false, out _);
        Assert.False(_p.IsAsWritten(file)); // not written yet
        File.WriteAllText(file, "server");
        Assert.False(_p.IsAsWritten(file)); // on disk, not recorded as the server's
        _p.RecordWritten(file);
        Assert.True(_p.IsAsWritten(file));
        var at = File.GetLastWriteTimeUtc(file);
        File.WriteAllText(file, "user's");  // the same size, another time
        File.SetLastWriteTimeUtc(file, at.AddSeconds(1));
        Assert.False(_p.IsAsWritten(file));
        File.WriteAllText(file, "another size");
        File.SetLastWriteTimeUtc(file, at);
        Assert.False(_p.IsAsWritten(file));
        File.Delete(file);
        Assert.False(_p.IsAsWritten(file));
        Assert.True(_p.WroteThisSession(file));
    }

    [Fact]
    public void Overwrite_backs_up_a_written_file_only_when_changed_since()
    {
        string file = Path.Combine(_root, "part.sldprt");
        File.WriteAllText(file, "server");
        _p.RecordWritten(file);
        _p.ForWrite(file, true, out var untouched);
        Assert.Null(untouched);

        File.WriteAllText(file, "changed by the user");
        _p.ForWrite(file, true, out var changed);
        Assert.Equal("changed by the user", File.ReadAllText(changed!));

        File.WriteAllText(file, "written again by the server");
        _p.RecordWritten(file);
        _p.ForWrite(file, true, out var again);
        Assert.Null(again);
    }

    [Fact]
    public void A_save_refreshes_the_files_written_before_that_it_changes()
    {
        string written = Path.Combine(_root, "written.sldprt"), users = Path.Combine(_root, "users.sldprt");
        File.WriteAllText(written, "server");
        File.WriteAllText(users, "user");
        _p.RecordWritten(written);
        using (_p.Saving())
        {
            File.WriteAllText(written, "saved again");
            File.WriteAllText(users, "saved in place");
        }
        Assert.True(_p.IsAsWritten(written));
        Assert.False(_p.IsAsWritten(users)); // never written by a path the server chose: still the user's

        File.WriteAllText(written, "changed by the user");
        using (_p.Saving()) { } // a save that leaves it alone claims nothing
        Assert.False(_p.IsAsWritten(written));
    }

    [Fact]
    public void Relative_paths_go_under_the_output_folder()
    {
        string full = _p.ForWrite(@"parts\bracket.step", overwrite: false, out _);
        Assert.Equal(Path.Combine(_root, "out", "parts", "bracket.step"), full);
        Assert.True(Directory.Exists(Path.GetDirectoryName(full))); // folders are created
    }

    [Theory]
    [InlineData(@"\\server\share\x.step")]
    [InlineData(@"\\?\C:\x.step")]
    [InlineData(@"C:\work\x.step:hidden")]
    [InlineData(@"C:\work\CON\x.step")]
    [InlineData(@"C:\work\nul.txt")]
    [InlineData(@"C:\work.\x.step")]
    [InlineData("")]
    public void Rejects_dangerous_paths(string path) =>
        Assert.Equal(ErrorCodes.InvalidArgument, Assert.Throws<SwException>(() => _p.ForWrite(path, true, out _)).Code);

    [Fact]
    public void Refuses_writes_outside_the_allowed_roots()
    {
        var ex = Assert.Throws<SwException>(() => _p.ForWrite(@"C:\Windows\x.step", true, out _));
        Assert.Contains("not allowed", ex.Message);
    }

    [Fact]
    public void Overwrite_needs_consent_and_backs_up_foreign_files()
    {
        string file = Path.Combine(_root, "user.step");
        File.WriteAllText(file, "user data");
        var refused = Assert.Throws<SwException>(() => _p.ForWrite(file, false, out _));
        Assert.Equal(ErrorCodes.IoError, refused.Code);

        _p.ForWrite(file, true, out var backup);
        Assert.NotNull(backup);
        Assert.Equal("user data", File.ReadAllText(backup!));

        _p.RecordWritten(file);
        _p.ForWrite(file, true, out var second);
        Assert.Null(second); // our own file: no backup needed
    }
}

public sealed class PreferenceJournalTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "swmcp-journal-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
    }

    private static JournalEntry Entry(int pref, string old = "True", string now = "False") =>
        new(PrefKind.Toggle, pref, old, now, DateTime.UtcNow, Environment.ProcessId, "test", "33.1.2");

    [Fact]
    public void First_entry_wins_and_only_its_owner_removes_it()
    {
        var j = new PreferenceJournal(_dir);
        Assert.True(j.Add(Entry(10, "True", "False")));
        Assert.False(j.Add(Entry(10, "False", "True"))); // a nested change must not replace the user's original
        Assert.Equal("True", Assert.Single(j.Entries).OldValue);
        j.Remove(PrefKind.Toggle, 10);
        Assert.Empty(j.Entries);
        Assert.False(File.Exists(j.FilePath)); // empty journals are deleted
    }

    [Fact]
    public void Journals_of_dead_processes_are_orphans_and_live_ones_are_not()
    {
        Directory.CreateDirectory(_dir);
        // A process id that is certainly not running (and a start time that can't match).
        string dead = Path.Combine(_dir, "prefs-journal-999999-1.json");
        File.WriteAllText(dead, "[{\"Kind\":\"Toggle\",\"Pref\":10,\"OldValue\":\"True\",\"NewValue\":\"False\",\"SetAtUtc\":\"2026-01-01T00:00:00Z\",\"ServerPid\":999999,\"Operation\":\"x\"}]");
        using var me = Process.GetCurrentProcess();
        string alive = Path.Combine(_dir, $"prefs-journal-{Environment.ProcessId}-{me.StartTime.ToUniversalTime().Ticks}0.json");
        File.WriteAllText(alive, "[]");
        var j = new PreferenceJournal(_dir);
        var orphans = j.Orphans();
        var o = Assert.Single(orphans, x => x.File == dead);
        Assert.Equal(10, Assert.Single(o.Entries).Pref);
        j.ReplaceOrphan(dead, []);
        Assert.False(File.Exists(dead));
    }

    [Fact]
    public void A_corrupt_journal_is_kept_for_inspection()
    {
        var j = new PreferenceJournal(_dir);
        Directory.CreateDirectory(_dir);
        File.WriteAllText(j.FilePath, "{ not json");
        Assert.Empty(j.Entries);
        Assert.True(File.Exists(j.FilePath + ".corrupt"));
    }

    [Fact]
    public void Only_allow_listed_system_preferences_are_writable()
    {
        Assert.True(SystemPrefIds.IsAllowed(PrefKind.Toggle, SystemPrefIds.InputDimValOnCreate));
        Assert.True(SystemPrefIds.IsAllowed(PrefKind.Integer, SystemPrefIds.StepAp));
        Assert.False(SystemPrefIds.IsAllowed(PrefKind.Toggle, 5));   // swDisplayPlanes is a document toggle
        Assert.False(SystemPrefIds.IsAllowed(PrefKind.Integer, 99)); // background colour: never
    }
}

public class DialogPressTests
{
    private static DialogButton B(string caption, int id, int handle, bool answers = true) => new(caption, id, true, handle) { Answers = answers };

    private static DialogInfo D(params DialogButton[] buttons) => new(1, "SOLIDWORKS", "#32770", "", buttons);

    private static SwException Refused(DialogInfo dialog, string button)
    {
        var ex = Assert.Throws<SwException>(() => Dialogs.Choose(dialog, button));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.Contains("none was pressed", ex.Message);
        return ex;
    }

    // S309: as read on 2023 SP3 when one unsaved document is closed: a task dialog, every button's control id 0.
    private static readonly DialogInfo Unsaved = D(B("Save all", 0, 11), B("Don't Save", 0, 12), B("Cancel", 0, 13)) with { DrawsContent = true };

    [Theory]
    [InlineData("Save all", 11)]
    [InlineData("don't save", 12)]
    [InlineData("&Cancel", 13)]
    public void A_button_without_a_control_id_is_clicked_through_its_own_window(string button, int handle)
    {
        var press = Dialogs.Choose(Unsaved, button);
        Assert.True(press.Click);
        Assert.Equal((IntPtr)handle, press.Handle);
        Assert.Equal(button.Replace("&", ""), press.Caption, ignoreCase: true);
    }

    [Fact]
    public void A_button_with_a_control_id_of_its_own_goes_by_that_id()
    {
        // "Save Modified Documents", of two or more unsaved documents.
        var press = Dialogs.Choose(D(B("Cancel", 2, 21), B("Save All", 469, 22), B("Don't Save", 910, 23), B("Help", 1065, 24)), "Don't Save");
        Assert.Equal(new DialogPress("Don't Save", 910, 23, Click: false), press);
    }

    [Fact]
    public void A_control_id_another_button_has_too_is_not_used()
    {
        Assert.True(Dialogs.Choose(D(B("Yes", 7, 31), B("No", 7, 32)), "No").Click);
        var icon = D(B("Yes", 6, 31), B("No", 7, 32)) with { Unnamed = [B("", 7, 33)] };
        Assert.Equal(new DialogPress("No", 7, 32, Click: true), Dialogs.Choose(icon, "No"));
        Assert.False(Dialogs.Choose(icon, "Yes").Click);
    }

    [Fact]
    public void Two_buttons_of_one_caption_are_refused() =>
        Assert.Contains("2 buttons 'Replace'", Refused(D(B("Replace", 5, 41), B("Replace", 6, 42), B("Cancel", 2, 43)), "replace").Message);

    [Theory]
    [InlineData("ok")]
    [InlineData("cancel")]
    public void Ok_and_cancel_go_by_id_only_to_a_dialog_that_names_no_button(string button)
    {
        int id = button == "ok" ? 1 : 2;
        var expected = new DialogPress(button.ToUpperInvariant(), id, IntPtr.Zero, Click: false);
        Assert.Equal(expected, Dialogs.Choose(D(), button));
        Assert.Equal(expected, Dialogs.Choose(D(B("THUMB WHEEL", 5555, 51, answers: false)), button)); // the Modify box
        Assert.Equal(expected, Dialogs.Choose(D() with { Unnamed = [B("", id, 52)] }, button));

        Assert.Contains("Buttons: Yes, No", Refused(D(B("Yes", 6, 53), B("No", 7, 54)), button).Hint);
        Assert.Contains("Buttons: Save", Refused(D(B("Save", id, 55)), button).Hint);
        Refused(D(B("Drawn", id, 56, answers: false)), button);
        Refused(D() with { Unnamed = [B("", id, 57), B("", id, 58)] }, button);
        Assert.Contains("draws its buttons itself", Refused(D() with { DrawsContent = true }, button).Hint);
    }

    [Fact]
    public void Ok_is_not_the_default_button_of_the_question_about_unsaved_work() =>
        Assert.Contains("Buttons: Save all, Don't Save, Cancel", Refused(Unsaved, "ok").Hint);

    [Theory]
    [InlineData("No", "", false, true)] // no text read: what "No" does is not known
    [InlineData("&No", " ", false, true)]
    [InlineData("No", "a caption beside the drawn question", true, true)]
    [InlineData("No", "Do you want to save the changes?", false, true)]
    [InlineData("No", "Do you want to continue?", false, false)]
    [InlineData("Don't Save", "", true, true)]
    [InlineData("Don’t Save", "Part1", false, true)]
    [InlineData("Replace", "The file exists.", false, true)]
    [InlineData("Cancel", "", true, false)]
    [InlineData("OK", "", true, false)]
    [InlineData("Save all", "", true, false)]
    public void An_answer_that_can_discard_work_needs_confirm_and_no_does_where_the_text_can_t_be_read(
        string caption, string text, bool drawn, bool needsConfirm)
    {
        var dialog = D(B(caption.Replace("&", ""), 0, 71)) with { Text = text, DrawsContent = drawn };
        string pressed = Dialogs.Choose(dialog, caption).Caption;
        if (!needsConfirm) { Dialogs.RefuseWithoutConfirm(dialog, pressed); return; }
        var ex = Assert.Throws<SwException>(() => Dialogs.RefuseWithoutConfirm(dialog, pressed));
        Assert.Contains("confirm=true", ex.Hint);
        bool unread = drawn || text.Trim().Length == 0;
        Assert.Equal(unread, ex.Message.Contains("text can't be read"));
        Assert.Equal(!unread, ex.Message.Contains($"dialog says: \"{text}\""));
    }

    [Fact]
    public void A_button_that_answers_is_told_from_a_check_box_and_a_control_s_own_part()
    {
        foreach (int push in new[] { 0x0, 0x1, 0xC, 0xD, 0xE, 0xF }) Assert.True(Dialogs.Answers(push, false)); // a task dialog's are nested
        foreach (int other in new[] { 0x2, 0x3, 0x4, 0x7, 0x9 }) Assert.False(Dialogs.Answers(other, true));
        Assert.True(Dialogs.Answers(0xB, true));
        Assert.False(Dialogs.Answers(0xB, false));
    }

    [Fact]
    public void A_dialog_whose_answer_was_refused_blocks_its_operation_as_any_other()
    {
        var op = new OperationContext("sketch_finish", [DialogRules.DiscardSketchYes]);
        var asked = D(B("Yes", 0, 61), B("Yes", 0, 62));
        Assert.True(op.Covers(asked));
        op.RecordUnanswered(asked.Handle);
        Assert.False(op.Covers(asked));
    }
}

public class DialogRuleTests
{
    private static DialogInfo D(string title, string text, params string[] buttons) =>
        new(IntPtr.Zero, title, "#32770", text, buttons.Select((b, i) => new DialogButton(b, i + 1, true, IntPtr.Zero)).ToList());

    [Fact]
    public void Rules_match_title_and_text()
    {
        Assert.True(DialogRules.VbaRuntimeError.Matches(D("Microsoft Visual Basic", "Run-time error '11'", "Continue", "End", "Debug")));
        Assert.True(DialogRules.SimulationSaveNo.Matches(D("Simulation", "Do you want to save Simulation data?", "Yes", "No")));
        Assert.False(DialogRules.SimulationSaveNo.Matches(D("Simulation", "Mesh failed", "OK")));
        Assert.False(DialogRules.ModifyDimension.Matches(D("Modify Something", "")));
    }

    [Fact]
    public void The_step_reader_s_question_of_an_ap242_file_is_answered_yes_and_nothing_else_is()
    {
        // S188 (b): the text as SOLIDWORKS 2023 SP3 shows it, read by the watchdog.
        var asked = D("SOLIDWORKS", "Warning: The file being read in is not a STEP AP203 or AP214 file. Do you want to continue ?", "Yes", "No");
        Assert.True(DialogRules.StepSchemaContinueYes.Matches(asked));
        Assert.Equal("Yes", DialogRules.StepSchemaContinueYes.Button);
        Assert.False(DialogRules.StepSchemaContinueYes.Matches(D("Progress...", "Parsing file, pass 1")));
        Assert.False(DialogRules.StepSchemaContinueYes.Matches(D("SOLIDWORKS", "Do you want to save changes to Part1?", "Yes", "No", "Cancel")));
    }

    [Fact]
    public void The_step_reader_s_progress_window_brings_solidworks_to_the_front_until_a_question_is_answered()
    {
        // S285: the reader holds its question back while SOLIDWORKS is behind another window, "Progress..." up meanwhile.
        var rule = DialogRules.StepReaderToFront;
        Assert.True(rule.Matches(D("Progress...", "Parsing file, pass 1")));
        Assert.True(rule.BringsToFront);
        Assert.False(DialogRules.StepSchemaContinueYes.BringsToFront);
        Assert.False(rule.Matches(D("SOLIDWORKS", "Warning: The file being read in is not a STEP AP203 or AP214 file. Do you want to continue ?", "Yes", "No")));
        Assert.False(rule.Matches(D("Progress...", "Rebuilding")));

        var now = new DateTime(2026, 12, 21, 1, 0, 0, DateTimeKind.Utc);
        Assert.True(DialogWatchdog.ShouldBringToFront(answeredOne: false, solidWorksInFront: false, lastTryUtc: null, now));
        Assert.False(DialogWatchdog.ShouldBringToFront(answeredOne: true, solidWorksInFront: false, lastTryUtc: null, now));
        Assert.False(DialogWatchdog.ShouldBringToFront(answeredOne: false, solidWorksInFront: true, lastTryUtc: null, now));
        Assert.False(DialogWatchdog.ShouldBringToFront(false, false, now.AddMilliseconds(-500), now));
        Assert.True(DialogWatchdog.ShouldBringToFront(false, false, now - DialogWatchdog.FrontRetry, now));
    }

    [Fact]
    public void The_step_reader_asks_of_every_schema_but_ap203_s_and_ap214_s()
    {
        static string H(string schema) => $"ISO-10303-21;\nHEADER;\nFILE_NAME('a.step','2026-12-21',(''),(''),'','','');\nFILE_SCHEMA (('{schema}'));\nENDSEC;\n";
        Assert.False(Core.Services.StepSchema.ReaderAsks(H("AUTOMOTIVE_DESIGN { 1 0 10303 214 3 1 1 }")));
        Assert.False(Core.Services.StepSchema.ReaderAsks(H("CONFIG_CONTROL_DESIGN")));
        Assert.True(Core.Services.StepSchema.ReaderAsks(H("AP242_MANAGED_MODEL_BASED_3D_ENGINEERING_MIM_LF { 1 0 10303 442 1 1 4 }")));
        Assert.True(Core.Services.StepSchema.ReaderAsks(H("AP203_CONFIGURATION_CONTROLLED_3D_DESIGN_OF_MECHANICAL_PARTS_AND_ASSEMBLIES_MIM_LF")));
        Assert.Equal("CONFIG_CONTROL_DESIGN", Core.Services.StepSchema.Name("FILE_SCHEMA(( 'CONFIG_CONTROL_DESIGN' ));"));
        Assert.False(Core.Services.StepSchema.ReaderAsks("ISO-10303-21;\nHEADER;\nENDSEC;\n")); // names none
        Assert.False(Core.Services.StepSchema.ReaderAsksOfFile(Path.Combine(Path.GetTempPath(), $"swmcp-{Guid.NewGuid():N}.step")));

        string file = Path.Combine(Path.GetTempPath(), $"swmcp-{Guid.NewGuid():N}.step");
        try
        {
            File.WriteAllText(file, H("AP242_MANAGED_MODEL_BASED_3D_ENGINEERING_MIM_LF") + "DATA;\n" + new string('x', 100_000));
            Assert.True(Core.Services.StepSchema.ReaderAsksOfFile(file));
        }
        finally { File.Delete(file); }
    }

    [Fact]
    public void A_step_that_places_parts_is_told_from_one_of_a_part()
    {
        static bool Has(string text) => Core.Services.StepSchema.HasStructure(new MemoryStream(System.Text.Encoding.Latin1.GetBytes(text)));
        Assert.False(Has(""));
        Assert.False(Has("DATA;\n#1 = MANIFOLD_SOLID_BREP ( 'Boss', #2 ) ;\n" + new string(' ', 3 << 20)));
        Assert.True(Has("#5 = NEXT_ASSEMBLY_USAGE_OCCURRENCE ( 'NAUO1', ' ', ' ', #1, #2, $ ) ;"));
        Assert.True(Has("#5=MAPPED_ITEM('',#1,#2);"));
        foreach (int at in new[] { (1 << 20) - 31, (1 << 20) - 15, (1 << 20) - 1, 1 << 20, 3 << 20 }) // across the 1 MB reads
            Assert.True(Has(new string(' ', at) + "NEXT_ASSEMBLY_USAGE_OCCURRENCE('')"), $"at {at}");
    }

    [Fact]
    public void Numbers_cut_at_the_decimal_point_are_warned_of_only_where_the_separator_is_no_point()
    {
        Assert.Null(Core.Services.StepSchema.CutNumbersWarning(".", structure: true));
        Assert.Contains("','", Core.Services.StepSchema.CutNumbersWarning(",", structure: true));
        Assert.Contains("of this schema", Core.Services.StepSchema.CutNumbersWarning(",", structure: false));
    }

    [Fact]
    public void Describe_is_compact()
    {
        var d = D("SOLIDWORKS", new string('x', 400), "OK");
        Assert.True(d.Describe().Length < 400);
        Assert.Contains("[buttons: OK]", d.Describe());
    }
}
