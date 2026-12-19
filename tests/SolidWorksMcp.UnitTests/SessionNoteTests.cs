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
}
