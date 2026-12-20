using System.Runtime.InteropServices;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Com;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>What sw_connect and NOT_CONNECTED say about the processes around the server (S60 b, c).</summary>
public class SessionNoteTests
{
    private static readonly DateTime T = new(2026, 11, 13, 12, 41, 7);

    [Fact]
    public void The_first_connection_of_a_server_says_so() =>
        Assert.Equal("first connection of this server", SessionNotes.ProcessNote(5148, T, null, null));

    [Fact]
    public void The_same_pid_and_start_time_is_the_same_process() =>
        Assert.Equal("same as before", SessionNotes.ProcessNote(5148, T, 5148, T));

    [Fact]
    public void Another_pid_is_a_new_process_naming_the_one_before() =>
        Assert.Equal("a new one (before: pid 5148, started 2026-11-13 12:41:07)", SessionNotes.ProcessNote(23516, T.AddHours(2), 5148, T));

    [Fact]
    public void A_reused_pid_with_another_start_time_is_a_new_process() =>
        Assert.StartsWith("a new one (before: pid 5148", SessionNotes.ProcessNote(5148, T.AddHours(2), 5148, T));

    [Fact]
    public void Unreachable_without_another_server_names_privileges_only()
    {
        var ex = SessionNotes.Unreachable([5148], []);
        Assert.Equal(ErrorCodes.NotConnected, ex.Code);
        Assert.Contains("different privileges", ex.Message);
        Assert.DoesNotContain("server process", ex.ToAgentText());
    }

    [Fact]
    public void Unreachable_names_the_other_server_process_and_says_not_to_end_it()
    {
        var ex = SessionNotes.Unreachable([5148], [(21332, new DateTime(2026, 11, 13, 7, 54, 3))]);
        Assert.Contains("another server process (pid 21332 since 2026-11-13 07:54", ex.Message);
        Assert.Contains("never end it yourself", ex.Hint);
        Assert.Contains("different privileges", ex.Message);
    }

    [Fact]
    public void Unreachable_started_through_COM_names_the_earlier_server_never_still_starting()
    {
        // S89: SOLIDWORKS started by an earlier server's sw_connect {launch} (-Embedding) was reported as "may still be starting".
        var ex = SessionNotes.Unreachable([5148], [], startedThroughCom: true);
        Assert.Equal(ErrorCodes.NotConnected, ex.Code);
        Assert.Contains("started through COM by an earlier server process: only it could reach it", ex.Message);
        Assert.Contains("start SOLIDWORKS from its exe", ex.Hint);
        Assert.DoesNotContain("still starting", ex.ToAgentText());
        Assert.DoesNotContain("Wait until", ex.ToAgentText());
    }

    [Fact]
    public void Unreachable_started_through_COM_with_another_server_running_names_it()
    {
        var ex = SessionNotes.Unreachable([5148], [(21332, new DateTime(2026, 11, 13, 7, 54, 3))], startedThroughCom: true);
        Assert.Contains("only the server process that started it can reach it (running: pid 21332 since 2026-11-13 07:54)", ex.Message);
        Assert.Contains("never end it yourself", ex.Hint);
        Assert.DoesNotContain("still starting", ex.ToAgentText());
    }

    // S231: a SOLIDWORKS this server had reached left the running object table while it ran on. Calls failed with the raw
    // INTERNAL 0x800706B5 (sw_status too), or "it closed or crashed" for 0x800706BA, and then "it may still be starting".
    [Theory]
    [InlineData(0x800706B5u)] // RPC_S_UNKNOWN_IF
    [InlineData(0x800706BAu)] // RPC_S_SERVER_UNAVAILABLE
    public void Both_HRESULTs_of_a_lost_SOLIDWORKS_are_disconnects(uint hresult) =>
        Assert.True(ComArgs.IsDisconnect(new COMException("lost", unchecked((int)hresult))), $"0x{hresult:X8}");

    [Theory]
    [InlineData(0x800706B5u, "RPC_S_UNKNOWN_IF")]
    [InlineData(0x800706BAu, "RPC_S_SERVER_UNAVAILABLE")]
    public void A_lost_SOLIDWORKS_that_runs_on_out_of_the_table_is_named_with_the_restart(uint hresult, string name)
    {
        var ex = SessionNotes.Lost(unchecked((int)hresult), 5148, processRuns: true, inTable: false);
        string text = ex.ToAgentText();
        Assert.Equal(ErrorCodes.NotConnected, ex.Code);
        Assert.Contains("pid 5148", ex.Message);
        Assert.Contains("still runs", ex.Message);
        Assert.Contains("left the COM running object table", ex.Message);
        Assert.Contains($"0x{hresult:X8} {name}", ex.Message);
        Assert.Contains("neither sw_connect nor reconnecting the server recovers it", ex.Message);
        Assert.Contains("save their work from SOLIDWORKS' own window", ex.Hint);
        Assert.Contains("start it again from its exe", ex.Hint);
        Assert.DoesNotContain("closed or crashed", text);
        Assert.DoesNotContain("re-attaches", text);
    }

    [Fact]
    public void A_lost_SOLIDWORKS_whose_process_is_gone_closed_or_crashed()
    {
        var ex = SessionNotes.Lost(unchecked((int)0x800706BAu), 5148, processRuns: false, inTable: false);
        Assert.Equal(ErrorCodes.NotConnected, ex.Code);
        Assert.Contains("closed or crashed", ex.Message);
        Assert.Contains("the next call re-attaches", ex.Hint);
        Assert.DoesNotContain("running object table", ex.ToAgentText());
    }

    [Fact]
    public void A_lost_SOLIDWORKS_still_in_the_table_is_attached_again_by_the_next_call()
    {
        var ex = SessionNotes.Lost(unchecked((int)0x800706B5u), 5148, processRuns: true, inTable: true);
        Assert.Equal(ErrorCodes.NotConnected, ex.Code);
        Assert.Contains("still registered", ex.Message);
        Assert.Contains("the next call attaches again", ex.Message);
        Assert.DoesNotContain("closed or crashed", ex.ToAgentText());
        Assert.DoesNotContain("start it again", ex.ToAgentText());
    }

    [Fact]
    public void Unreachable_SOLIDWORKS_a_server_reached_before_left_the_table_never_still_starting()
    {
        var ex = SessionNotes.Unreachable([5148], [], reachedPid: 5148);
        string text = ex.ToAgentText();
        Assert.Equal(ErrorCodes.NotConnected, ex.Code);
        Assert.Contains("left the COM running object table", ex.Message);
        Assert.Contains("neither sw_connect nor reconnecting the server recovers it", ex.Message);
        Assert.Contains("start it again from its exe", ex.Hint);
        Assert.DoesNotContain("still starting", text);
        Assert.DoesNotContain("different privileges", text);
    }

    [Fact]
    public void Unreachable_reached_before_with_another_server_running_still_says_the_restart()
    {
        // 2026-12-19: every sw_connect's hint blamed another session's server; only a restart of SOLIDWORKS brought it back.
        var ex = SessionNotes.Unreachable([5148], [(21332, new DateTime(2026, 11, 13, 7, 54, 3))], reachedPid: 5148);
        Assert.Contains("left the COM running object table", ex.Message);
        Assert.Contains("start it again from its exe", ex.Hint);
        Assert.DoesNotContain("held by another server process", ex.ToAgentText());
    }

    // S150 (a): after the user closed SOLIDWORKS, its process stayed, out of the table and windowless, hours old with a 30 MB
    // working set; NOT_CONNECTED said "it may still be starting", for 35 min and more.
    private static readonly DateTime Now = new(2026, 11, 25, 18, 40, 0);

    private static SwProcessLook Look(TimeSpan age, bool window = false, long? workingSet = 30L << 20) =>
        new(5148, Now - age, window, workingSet);

    [Fact]
    public void A_windowless_SOLIDWORKS_hours_old_out_of_the_table_is_a_leftover_never_still_starting()
    {
        var ex = SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromHours(4)), now: Now);
        string text = ex.ToAgentText();
        Assert.Equal(ErrorCodes.NotConnected, ex.Code);
        Assert.Contains("leftover of a closed SOLIDWORKS", ex.Message);
        Assert.Contains("no window", ex.Message);
        Assert.Contains("started 2026-11-25 14:40 (4 h ago)", ex.Message);
        Assert.Contains("working set 30 MB", ex.Message);
        Assert.Contains("end SLDWORKS.exe (pid 5148) and start SOLIDWORKS from its exe", ex.Hint);
        Assert.DoesNotContain("still starting", text);
        Assert.DoesNotContain("Wait until", text);
    }

    [Fact]
    public void A_windowless_SOLIDWORKS_30_s_old_may_still_be_starting()
    {
        var ex = SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromSeconds(30)), now: Now);
        Assert.Contains("may still be starting", ex.Message);
        Assert.DoesNotContain("leftover", ex.ToAgentText());
    }

    [Theory]
    [InlineData(179, false)] // under 3 minutes
    [InlineData(180, true)]
    [InlineData(600, true)]
    public void A_windowless_SOLIDWORKS_is_a_leftover_from_3_minutes_on(int seconds, bool leftover) =>
        Assert.Equal(leftover, SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromSeconds(seconds)), now: Now)
            .ToAgentText().Contains("leftover"));

    [Fact]
    public void A_SOLIDWORKS_with_a_visible_window_is_no_leftover()
    {
        // A fresh SOLIDWORKS read MainWindowTitle empty for 170 s with its window listed: the window, not the title, counts.
        var ex = SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromHours(4), window: true), now: Now);
        Assert.DoesNotContain("leftover", ex.ToAgentText());
    }

    [Fact]
    public void A_windowless_SOLIDWORKS_of_unknown_start_is_no_leftover()
    {
        var ex = SessionNotes.Unreachable([5148], [], only: new SwProcessLook(5148, null, false, null), now: Now);
        Assert.DoesNotContain("leftover", ex.ToAgentText());
    }

    [Fact]
    public void Two_SOLIDWORKS_processes_are_never_named_a_leftover()
    {
        var ex = SessionNotes.Unreachable([5148, 6392], [], only: Look(TimeSpan.FromHours(4)), now: Now);
        Assert.DoesNotContain("leftover", ex.ToAgentText());
    }

    [Fact]
    public void A_leftover_a_server_reached_before_has_no_window_to_save_from()
    {
        var ex = SessionNotes.Unreachable([5148], [], reachedPid: 5148, only: Look(TimeSpan.FromHours(4)), now: Now);
        Assert.Contains("leftover of a closed SOLIDWORKS", ex.Message);
        Assert.DoesNotContain("own window", ex.Hint);
    }

    [Fact]
    public void A_leftover_of_unread_working_set_is_named_without_it()
    {
        var ex = SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromMinutes(35), workingSet: null), now: Now);
        Assert.Contains("(35 min ago)", ex.Message);
        Assert.DoesNotContain("working set", ex.Message);
    }

    [Fact]
    public void A_windowless_SOLIDWORKS_started_through_COM_keeps_its_own_message()
    {
        var ex = SessionNotes.Unreachable([5148], [], startedThroughCom: true, only: Look(TimeSpan.FromHours(4)), now: Now);
        Assert.Contains("started through COM", ex.Message);
        Assert.DoesNotContain("leftover", ex.ToAgentText());
    }

    // S189: a SOLIDWORKS started by the user from its exe or the shell, its window shown and responding, no -Embedding,
    // stayed out of the running object table for 8 and for 55 minutes while NOT_CONNECTED said "it may still be starting";
    // an unattended run waited on it. Probed 2026-12-20: a start from the exe or the shell enters the table in 5 to 15 s.
    [Fact]
    public void A_windowed_SOLIDWORKS_8_min_old_out_of_the_table_needs_a_restart_never_still_starting()
    {
        var ex = SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromMinutes(8), window: true), now: Now);
        string text = ex.ToAgentText();
        Assert.Equal(ErrorCodes.NotConnected, ex.Code);
        Assert.Contains("pid 5148", ex.Message);
        Assert.Contains("started 2026-11-25 18:32 (8 min ago)", ex.Message);
        Assert.Contains("not in the COM running object table", ex.Message);
        Assert.Contains("waiting does not help", ex.Message);
        Assert.Contains("neither sw_connect nor reconnecting the server recovers it", ex.Message);
        Assert.Contains("save their work from SOLIDWORKS' own window", ex.Hint);
        Assert.Contains("start it again from its exe", ex.Hint);
        Assert.DoesNotContain("still starting", text);
        Assert.DoesNotContain("Wait until", text);
        Assert.DoesNotContain("leftover", text);
    }

    [Fact]
    public void A_windowed_SOLIDWORKS_30_s_old_may_still_be_starting()
    {
        var ex = SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromSeconds(30), window: true), now: Now);
        Assert.Contains("may still be starting", ex.Message);
        Assert.DoesNotContain("waiting does not help", ex.ToAgentText());
    }

    [Theory]
    [InlineData(179, false)]
    [InlineData(180, true)]
    [InlineData(55 * 60, true)] // the case of 2026-12-15
    public void A_windowed_SOLIDWORKS_out_of_the_table_needs_a_restart_from_3_minutes_on(int seconds, bool restart) =>
        Assert.Equal(restart, SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromSeconds(seconds), window: true), now: Now)
            .ToAgentText().Contains("waiting does not help"));

    [Fact]
    public void A_windowed_SOLIDWORKS_out_of_the_table_with_another_server_running_still_needs_the_restart()
    {
        var ex = SessionNotes.Unreachable([5148], [(21332, new DateTime(2026, 11, 13, 7, 54, 3))],
            only: Look(TimeSpan.FromMinutes(8), window: true), now: Now);
        Assert.Contains("waiting does not help", ex.Message);
        Assert.Contains("start it again from its exe", ex.Hint);
        Assert.DoesNotContain("still starting", ex.ToAgentText());
    }

    [Fact]
    public void A_windowed_SOLIDWORKS_out_of_the_table_names_another_privilege_level()
    {
        // An instance run "as administrator" registers where a server at the user's level can't read it: the same restart.
        var ex = SessionNotes.Unreachable([5148], [], only: Look(TimeSpan.FromMinutes(8), window: true), now: Now);
        Assert.Contains("as administrator", ex.ToAgentText());
    }

    [Fact]
    public void A_windowed_SOLIDWORKS_a_server_reached_before_keeps_the_left_the_table_wording()
    {
        var ex = SessionNotes.Unreachable([5148], [], reachedPid: 5148, only: Look(TimeSpan.FromMinutes(8), window: true), now: Now);
        Assert.Contains("left the COM running object table", ex.Message);
        Assert.Contains("waiting does not help", ex.Message); // one wording for one state: the same tail and hint
        Assert.Contains("save their work from SOLIDWORKS' own window", ex.Hint);
    }

    [Theory]
    [InlineData(false)] // two processes
    [InlineData(true)]  // a start time that can't be read
    public void A_windowed_SOLIDWORKS_of_unknown_age_or_beside_another_may_still_be_starting(bool unknownStart)
    {
        var ex = unknownStart
            ? SessionNotes.Unreachable([5148], [], only: new SwProcessLook(5148, null, true, null), now: Now)
            : SessionNotes.Unreachable([5148, 6392], [], only: Look(TimeSpan.FromMinutes(8), window: true), now: Now);
        Assert.Contains("may still be starting", ex.Message);
    }

    [Fact]
    public void A_process_that_is_gone_has_no_window() =>
        Assert.False(SessionNotes.HasVisibleWindow(int.MaxValue - 7));

    [Fact]
    public void A_process_runs_while_its_pid_and_start_time_match()
    {
        DateTime me = SessionNotes.StartTime(Environment.ProcessId)!.Value;
        Assert.True(SessionNotes.Runs(Environment.ProcessId, me));
        Assert.False(SessionNotes.Runs(Environment.ProcessId, me.AddMinutes(-5))); // a reused pid
        Assert.False(SessionNotes.Runs(0, me));
    }

    [Fact]
    public void A_SOLIDWORKS_a_server_reached_is_known_to_the_next_server_by_its_pid_and_start_time()
    {
        string dir = Path.Combine(Path.GetTempPath(), "swmcp-reached-" + Guid.NewGuid().ToString("N"));
        try
        {
            DateTime me = SessionNotes.StartTime(Environment.ProcessId)!.Value;
            Assert.False(SessionNotes.WasReached(dir, Environment.ProcessId, me));
            // A marker of a process that is gone is cleared by the next mark.
            Directory.CreateDirectory(Path.Combine(dir, "reached"));
            string stale = Path.Combine(dir, "reached", $"{int.MaxValue - 7}-{me.ToUniversalTime().Ticks}");
            File.WriteAllText(stale, "");
            SessionNotes.MarkReached(dir, Environment.ProcessId, me);
            Assert.True(SessionNotes.WasReached(dir, Environment.ProcessId, me));
            Assert.False(SessionNotes.WasReached(dir, Environment.ProcessId, me.AddMinutes(-5)));
            Assert.False(File.Exists(stale));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true); }
    }

    // S150 (b): with a windowless leftover (14:44) and the SOLIDWORKS the server is attached to (18:42), sw_status gave the
    // leftover's start time beside the attached pid, because it read the first SLDWORKS.exe found.
    private static readonly SwProcessLook Leftover = new(4100, new DateTime(2026, 11, 25, 14, 44, 2), false, 30L << 20);
    private static readonly SwProcessLook Attached = new(9200, new DateTime(2026, 11, 25, 18, 42, 33), true, 263L << 20);

    [Fact]
    public void Status_reports_the_attached_process_and_its_start_not_the_first_one_found()
    {
        var r = SessionNotes.Report([Leftover, Attached], attachedPid: 9200);
        Assert.Equal(9200, r.Pid);
        Assert.Equal(new DateTime(2026, 11, 25, 18, 42, 33), r.Started);
        Assert.Equal([4100], r.Others.Select(o => o.Pid));
    }

    [Fact]
    public void Status_lists_every_other_SLDWORKS_whatever_the_order_found()
    {
        var r = SessionNotes.Report([Attached, Leftover], attachedPid: 9200);
        Assert.Equal(9200, r.Pid);
        Assert.Equal(Attached.Started, r.Started);
        Assert.Equal([4100], r.Others.Select(o => o.Pid));
        Assert.False(r.Others[0].HasVisibleWindow);
    }

    [Fact]
    public void Status_of_the_one_process_found_has_no_others()
    {
        var r = SessionNotes.Report([Attached], attachedPid: null);
        Assert.Equal(9200, r.Pid);
        Assert.Equal(Attached.Started, r.Started);
        Assert.Empty(r.Others);
        Assert.Empty(SessionNotes.Report([Attached], attachedPid: 9200).Others);
    }

    [Fact]
    public void Status_names_no_process_as_the_one_when_none_is_attached_and_two_run()
    {
        var r = SessionNotes.Report([Leftover, Attached], attachedPid: null);
        Assert.Null(r.Pid);
        Assert.Null(r.Started);
        Assert.Equal([4100, 9200], r.Others.Select(o => o.Pid));
    }

    [Fact]
    public void Status_keeps_the_attached_pid_when_its_process_is_no_longer_listed()
    {
        var r = SessionNotes.Report([Leftover], attachedPid: 9200);
        Assert.Equal(9200, r.Pid);
        Assert.Null(r.Started);
        Assert.Equal([4100], r.Others.Select(o => o.Pid));
    }

    private const long Mb = 1L << 20;

    [Theory]
    // S60 (e): free memory under 1 GB warns, naming a restart; a working set under half the private bytes is named in that
    // warning but never warns on its own (S275): with memory free, Windows trims an idle process's working set and nothing pages.
    [InlineData(850, 400, 1300, true)]       // the observed state: 850 MB free, 400 MB in memory of 1.3 GB
    [InlineData(972, 92, 1500, true)]        // free just under 1 GB and paged out
    [InlineData(850, 1300, 1300, true)]      // short of memory only
    [InlineData(1023, 900, 1000, true)]      // one MB under the limit
    [InlineData(1024, 900, 1000, false)]     // at the limit: not low
    [InlineData(1024, 92, 1500, false)]      // trimmed, but free memory at the limit: not paging
    [InlineData(2200, 806, 2362, false)]     // S275's healthy SOLIDWORKS: trimmed after a STEP import, 2.2 GB free
    [InlineData(2150, 684, 1403, false)]     // the same, no document open
    [InlineData(2470, 559, 1141, false)]     // the same, later
    [InlineData(4000, 499, 1000, false)]     // one MB under half, memory free
    [InlineData(4000, 1400, 1300, false)]    // working set above private bytes: normal
    public void Low_memory_or_a_paged_out_SOLIDWORKS_warns_and_names_a_restart(long freeMb, long workingSetMb, long privateMb, bool warns)
    {
        string? w = SessionNotes.MemoryWarning(freeMb * Mb, workingSetMb * Mb, privateMb * Mb);
        Assert.Equal(warns, w is not null);
        if (w is not null) Assert.Contains("restart SOLIDWORKS", w);
    }

    [Fact]
    public void The_warning_names_what_it_found_in_megabytes()
    {
        string both = SessionNotes.MemoryWarning(850 * Mb, 400 * Mb, 1300 * Mb)!;
        Assert.Contains("only 850 MB of physical memory is free", both);
        Assert.Contains("SOLIDWORKS keeps 400 MB in memory of its 1300 MB", both);
        Assert.DoesNotContain("keeps", SessionNotes.MemoryWarning(850 * Mb, 1300 * Mb, 1300 * Mb)!);
        Assert.DoesNotContain("keeps", SessionNotes.MemoryWarning(850 * Mb, null, 1300 * Mb)!);
    }

    [Fact]
    public void Counters_that_are_not_read_never_warn_on_their_own()
    {
        Assert.Null(SessionNotes.MemoryWarning(null, null, null));
        Assert.Null(SessionNotes.MemoryWarning(4000 * Mb, 100 * Mb, null));
        Assert.Null(SessionNotes.MemoryWarning(4000 * Mb, null, 1300 * Mb));
        Assert.NotNull(SessionNotes.MemoryWarning(500 * Mb, null, null));
    }

    [Fact]
    public void Free_memory_and_a_process_s_own_counters_are_read()
    {
        Assert.True(SessionNotes.FreePhysicalBytes() > 0);
        var me = SessionNotes.Look(Environment.ProcessId);
        Assert.True(me.WorkingSetBytes > 0);
        Assert.True(me.PrivateBytes > 0);
    }

    [Fact]
    public void The_report_carries_the_look_of_the_attached_process()
    {
        var mine = new SwProcessLook(9200, T, true, 400 * Mb, 1300 * Mb);
        var r = SessionNotes.Report([mine, Leftover], attachedPid: 9200);
        Assert.Equal(mine, r.Attached);
        Assert.Equal(mine, SessionNotes.Report([mine], attachedPid: null).Attached);
        Assert.Null(SessionNotes.Report([mine, Leftover], attachedPid: null).Attached);
        Assert.Null(SessionNotes.Report([Leftover], attachedPid: 9200).Attached);
    }

    [Theory]
    [InlineData(@"C:\PROGRA~1\SOLIDW~1\SOLIDW~1\SLDWORKS.exe -Embedding", true)]
    [InlineData(@"""C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe"" /Embedding", true)]
    [InlineData(@"""C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe""", false)]
    [InlineData(@"C:\Embedding\SLDWORKS.exe", false)]
    [InlineData(null, false)]
    public void A_COM_started_process_is_told_by_Embedding_on_its_command_line(string? commandLine, bool expected) =>
        Assert.Equal(expected, SessionNotes.StartedThroughCom(commandLine));

    [Fact]
    public void The_command_line_of_a_running_process_is_read() =>
        Assert.False(string.IsNullOrEmpty(SessionNotes.CommandLine(Environment.ProcessId)));

    [Theory]
    [InlineData(@"C:\PROGRA~1\SOLIDW~1\SOLIDW~1\SLDWORKS.exe", @"C:\PROGRA~1\SOLIDW~1\SOLIDW~1\SLDWORKS.exe")]
    [InlineData(@"""C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe"" -automation", @"C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe")]
    [InlineData(@"C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe /automation", @"C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe")]
    [InlineData("", null)]
    public void The_exe_is_read_from_a_LocalServer32_value(string value, string? expected) =>
        Assert.Equal(expected, SessionNotes.ExeFromLocalServer(value));
    // ------------------------------------------------------------------ S236: a call past its limit, hung or computing

    private static readonly DateTime Start = new(2026, 12, 11, 9, 0, 0, DateTimeKind.Utc);
    private static string Local(DateTime utc) => utc.ToLocalTime().ToString("HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

    [Fact]
    public void A_call_within_its_limit_reads_its_seconds_from_the_clock_and_its_start()
    {
        var (text, hung) = SessionNotes.Running("feature_list", Start, Start.AddSeconds(12.34), 50, null, null, false);
        Assert.Equal($"feature_list (12.3 s, started {Local(Start)})", text);
        Assert.False(hung);
    }

    [Fact]
    public void A_call_past_its_limit_with_SOLIDWORKS_idle_since_reads_hung()
    {
        // The finding's case: 50 s limit, read at 175 s, SOLIDWORKS' CPU time unchanged since the limit, no dialog.
        var (text, hung) = SessionNotes.Running("feature_list", Start, Start.AddSeconds(175), 50, Start.AddSeconds(50),
            TimeSpan.FromSeconds(0.03), false);
        Assert.True(hung, text);
        Assert.Equal($"feature_list (175.0 s, started {Local(Start)}; past its 50 s limit, SOLIDWORKS used 0.03 s of CPU in the last 125 s: hung)", text);
        Assert.Contains("'feature_list' is hung", SessionNotes.HungNote("feature_list"));
    }

    [Fact]
    public void A_call_past_its_limit_that_SOLIDWORKS_works_on_is_not_hung()
    {
        var (text, hung) = SessionNotes.Running("asm_interference", Start, Start.AddSeconds(175), 50, Start.AddSeconds(50),
            TimeSpan.FromSeconds(110), false);
        Assert.False(hung, text);
        Assert.EndsWith("SOLIDWORKS used 110.00 s of CPU in the last 125 s)", text);
    }

    [Theory]
    [InlineData(20, 0.0, false, "under HungAfter since the read")]
    [InlineData(125, 0.0, true, "a dialog is up")]
    [InlineData(125, 0.7, false, "0.56 % of a core: over IdleCpuShare")]
    public void A_call_past_its_limit_is_not_called_hung_too_soon(double since, double cpuS, bool dialog, string why)
    {
        var (text, hung) = SessionNotes.Running("x", Start, Start.AddSeconds(50 + since), 50, Start.AddSeconds(50),
            TimeSpan.FromSeconds(cpuS), dialog);
        Assert.False(hung, $"{why}: {text}");
    }

    [Fact]
    public void A_call_past_its_limit_with_its_CPU_unread_or_from_another_process_says_only_the_limit()
    {
        var unread = SessionNotes.Running("x", Start, Start.AddSeconds(175), 50, null, null, false);
        Assert.Equal(($"x (175.0 s, started {Local(Start)}; past its 50 s limit)", false), unread);
        // A restarted SOLIDWORKS under the same pid reads less CPU than at the limit.
        Assert.False(SessionNotes.Running("x", Start, Start.AddSeconds(175), 50, Start.AddSeconds(50), TimeSpan.FromSeconds(-3), false).Hung);
    }
}
