using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core;

/// <summary>
/// What the one SOLIDWORKS process out of the running object table shows (S150 a): its start time (local), whether it has a
/// visible top-level window, and its working set and private bytes (null when unread). Read by the caller, so the rule takes
/// plain inputs.
/// </summary>
public sealed record SwProcessLook(int Pid, DateTime? Started, bool HasVisibleWindow, long? WorkingSetBytes, long? PrivateBytes = null);

/// <summary>
/// What sw_connect and NOT_CONNECTED say about the processes around the server (S60 b, c). Free of the SolidWorks
/// interop, so the unit tests compile it in.
/// </summary>
public static class SessionNotes
{
    /// <summary>A process's start time (local), or null when it is gone or can't be read.</summary>
    public static DateTime? StartTime(int pid)
    {
        try
        {
            using var p = Process.GetProcessById(pid);
            return p.StartTime;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception) { return null; }
    }

    /// <summary>Whether the process has a visible top-level window (EnumWindows; its title may still read empty).</summary>
    public static bool HasVisibleWindow(int pid)
    {
        bool found = false;
        NativeMethods.EnumWindows((h, _) =>
        {
            NativeMethods.GetWindowThreadProcessId(h, out uint owner);
            if (owner == (uint)pid && NativeMethods.IsWindowVisible(h)) { found = true; return false; }
            return true;
        }, IntPtr.Zero);
        return found;
    }

    /// <summary>What the SOLIDWORKS process <paramref name="pid"/> shows for the leftover rule (S150 a).</summary>
    public static SwProcessLook Look(int pid)
    {
        long? workingSet = null, privateBytes = null;
        try { using var p = Process.GetProcessById(pid); workingSet = p.WorkingSet64; privateBytes = p.PrivateMemorySize64; }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception) { }
        return new SwProcessLook(pid, StartTime(pid), HasVisibleWindow(pid), workingSet, privateBytes);
    }

    /// <summary>Free physical memory of the machine in bytes, or null when it can't be read (S60 e).</summary>
    public static long? FreePhysicalBytes()
    {
        try
        {
            var m = new NativeMethods.MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<NativeMethods.MEMORYSTATUSEX>() };
            return NativeMethods.GlobalMemoryStatusEx(ref m) ? (long)m.ullAvailPhys : null;
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException) { return null; }
    }

    /// <summary>A process's CPU time, all its threads, or null when it is gone or can't be read (S236).</summary>
    public static TimeSpan? CpuTime(int pid)
    {
        try
        {
            using var p = Process.GetProcessById(pid);
            return p.TotalProcessorTime;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception) { return null; }
    }

    /// <summary>How long by the clock a call stays past its limit with SOLIDWORKS idle before it reads as hung (S236).</summary>
    public static readonly TimeSpan HungAfter = TimeSpan.FromSeconds(30);

    /// <summary>
    /// SOLIDWORKS' share of one core under which it counts as idle (S236): an idle SOLIDWORKS 2023 used 0.03 s of CPU in 30 s
    /// (0.1 %, probe of 2026-12-20), one that computes about a core.
    /// </summary>
    public const double IdleCpuShare = 0.005;

    /// <summary>
    /// What sw_status and dialog_list say of the running call (S236), and whether it is hung. Its seconds are the clock's
    /// (<paramref name="nowUtc"/> against <paramref name="startedUtc"/>, the start given as a local time), never a count of
    /// polls. Past its limit with SOLIDWORKS' CPU time read then (<paramref name="cpuSampledUtc"/>) and now
    /// (<paramref name="cpuSinceSample"/>, null when unread or from another process): hung when no dialog is up
    /// (<paramref name="dialogUp"/>), <see cref="HungAfter"/> or more passed since that read and SOLIDWORKS used under
    /// <see cref="IdleCpuShare"/> of it.
    /// </summary>
    public static (string Text, bool Hung) Running(string name, DateTime startedUtc, DateTime nowUtc, double? limitS,
        DateTime? cpuSampledUtc, TimeSpan? cpuSinceSample, bool dialogUp)
    {
        var ic = System.Globalization.CultureInfo.InvariantCulture;
        double elapsed = (nowUtc - startedUtc).TotalSeconds;
        string head = string.Format(ic, "{0} ({1:0.0} s, started {2:HH:mm:ss}", name, elapsed, startedUtc.ToLocalTime());
        if (limitS is not double limit || elapsed < limit) return (head + ")", false);
        string past = string.Format(ic, "; past its {0:0} s limit", limit);
        if (cpuSampledUtc is not DateTime at || cpuSinceSample is not TimeSpan cpu || cpu < TimeSpan.Zero) return (head + past + ")", false);
        double window = (nowUtc - at).TotalSeconds;
        bool hung = !dialogUp && window >= HungAfter.TotalSeconds && cpu.TotalSeconds < IdleCpuShare * window;
        return (head + past + string.Format(ic, ", SOLIDWORKS used {0:0.00} s of CPU in the last {1:0} s{2})",
            cpu.TotalSeconds, window, hung ? ": hung" : ""), hung);
    }

    /// <summary>sw_status' note for a call <see cref="Running"/> reads as hung (S236).</summary>
    public static string HungNote(string name) =>
        $"'{name}' is hung: past its limit SOLIDWORKS computes nothing (no CPU) and shows no dialog, so it is unlikely to " +
        "complete and waiting does not help; every call that needs SOLIDWORKS stays BUSY behind it. Ask the user to end SOLIDWORKS " +
        "(its unsaved changes are lost) and start it from its exe, then call sw_connect.";

    /// <summary>Free physical memory under this is a machine that pages (S60 e).</summary>
    public const long LowFreeMemoryBytes = 1L << 30;

    /// <summary>
    /// The warning sw_status gives when the machine is short of memory (S60 e): free physical memory under
    /// <see cref="LowFreeMemoryBytes"/>. Calls then take 20 to 90 s and nothing else in the result says why; the way out is a
    /// restart of SOLIDWORKS (saving first). A working set under half the private bytes is named in that warning, as the
    /// SOLIDWORKS share paged out, but never warns on its own (S275): with memory free, Windows trims an idle process's working
    /// set to the standby list, private bytes count memory committed and never touched, and nothing pages (806 of 2362 MB with
    /// 2.2 GB free and calls under 2.4 s). Null when memory is not low, or when free memory is unread.
    /// </summary>
    public static string? MemoryWarning(long? freeBytes, long? workingSetBytes, long? privateBytes)
    {
        if (freeBytes is not long free || free >= LowFreeMemoryBytes) return null;
        string paged = workingSetBytes is long ws && privateBytes is long priv && ws * 2 < priv
            ? $", and SOLIDWORKS keeps {ws >> 20} MB in memory of its {priv >> 20} MB (under half of it is paged out)" : "";
        return $"Low memory: only {free >> 20} MB of physical memory is free (under 1024 MB){paged}. Calls run slow or time " +
               "out and waiting does not help; ask the user to save their work and restart SOLIDWORKS, with fewer or smaller " +
               "documents open.";
    }

    /// <summary>
    /// How long the one SOLIDWORKS out of the table may still be starting: past it, a windowless one is a leftover of a closed
    /// SOLIDWORKS (S150 a), one with a window is out of the table for good (S189). 963 starts from the exe entered the table
    /// in 5 to 15 s (probe of 2026-12-20).
    /// </summary>
    public static readonly TimeSpan StartupAge = TimeSpan.FromMinutes(3);

    /// <summary>
    /// The SOLIDWORKS process sw_status reports and the other SLDWORKS.exe beside it (S150 b): <see cref="Pid"/> and
    /// <see cref="Started"/> of the process the server is attached to, or of the one process found when none is attached;
    /// with none attached and several running, no process is named as the one and all are in <see cref="Others"/>.
    /// </summary>
    public sealed record SwProcessReport(int? Pid, DateTime? Started, IReadOnlyList<SwProcessLook> Others, SwProcessLook? Attached = null);

    /// <summary>Sorts the SLDWORKS.exe processes <paramref name="found"/> into the attached one and the others (S150 b).</summary>
    public static SwProcessReport Report(IReadOnlyList<SwProcessLook> found, int? attachedPid)
    {
        if (attachedPid is int attached)
        {
            var me = found.FirstOrDefault(p => p.Pid == attached);
            return new(attached, me?.Started, found.Where(p => p.Pid != attached).ToList(), me);
        }
        return found.Count == 1 ? new(found[0].Pid, found[0].Started, [], found[0]) : new(null, null, found);
    }

    /// <summary>Every running SLDWORKS.exe as <see cref="Look"/> reads it, in the order found.</summary>
    public static IReadOnlyList<SwProcessLook> SolidWorksProcesses()
    {
        try
        {
            var procs = Process.GetProcessesByName("SLDWORKS");
            try { return procs.Select(p => Look(p.Id)).ToList(); }
            finally { foreach (var p in procs) p.Dispose(); }
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { return []; }
    }

    /// <summary>The other solidworks-mcp processes on this machine (an older build, another session), with their start time.</summary>
    public static IReadOnlyList<(int Pid, DateTime? Started)> OtherServerProcesses()
    {
        try
        {
            var me = Environment.ProcessId;
            var procs = Process.GetProcessesByName("solidworks-mcp");
            try { return procs.Where(p => p.Id != me).Select(p => (p.Id, StartTime(p.Id))).ToList(); }
            finally { foreach (var p in procs) p.Dispose(); }
        }
        catch (InvalidOperationException) { return []; }
    }

    /// <summary>A process's command line, or null when it is gone or can't be read (another user, an elevated process).</summary>
    public static string? CommandLine(int pid)
    {
        IntPtr h = NativeMethods.OpenProcess(NativeMethods.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
        if (h == IntPtr.Zero) return null;
        IntPtr buf = IntPtr.Zero;
        try
        {
            NativeMethods.NtQueryInformationProcess(h, NativeMethods.ProcessCommandLineInformation, IntPtr.Zero, 0, out int size);
            if (size <= 0) return null;
            buf = Marshal.AllocHGlobal(size);
            if (NativeMethods.NtQueryInformationProcess(h, NativeMethods.ProcessCommandLineInformation, buf, size, out _) != 0) return null;
            // A UNICODE_STRING (Length in bytes, MaximumLength, Buffer) with its text after it in the same block.
            int length = (ushort)Marshal.ReadInt16(buf);
            IntPtr text = Marshal.ReadIntPtr(buf, IntPtr.Size);
            return length == 0 || text == IntPtr.Zero ? "" : Marshal.PtrToStringUni(text, length / 2);
        }
        finally
        {
            if (buf != IntPtr.Zero) Marshal.FreeHGlobal(buf);
            NativeMethods.CloseHandle(h);
        }
    }

    /// <summary>
    /// Whether a command line is that of a COM server started through COM (the DCOM launcher adds -Embedding): such a
    /// SOLIDWORKS stays out of the running object table, so only the process that created it holds it (S89).
    /// </summary>
    public static bool StartedThroughCom(string? commandLine) =>
        commandLine is not null && Regex.IsMatch(commandLine, @"(^|\s)[-/]Embedding(\s|$)", RegexOptions.IgnoreCase);

    /// <summary>The executable in a COM server's LocalServer32 value (quoted or not, its arguments dropped).</summary>
    public static string? ExeFromLocalServer(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        value = value.Trim();
        if (value.StartsWith('"')) { int q = value.IndexOf('"', 1); return q > 1 ? value[1..q] : null; }
        int i = value.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
        return i > 0 ? value[..(i + 4)] : value.Split(' ')[0];
    }

    /// <summary>
    /// NOT_CONNECTED for a SOLIDWORKS that runs but is not in the COM running object table. With another server process
    /// running, the error names it (S60 b): it may have started SOLIDWORKS at its own privilege level, or hold it in a call.
    /// A SOLIDWORKS started through COM (<paramref name="startedThroughCom"/>) is never "still starting" (S89), nor one a
    /// server process had reached (<paramref name="reachedPid"/>, the same pid and start time): it left the table (S231).
    /// The one process (<paramref name="only"/>) with no visible window, <see cref="StartupAge"/> old or more at
    /// <paramref name="now"/>, is a leftover of a closed SOLIDWORKS, reached before or not: it has no window to save from
    /// (S150 a). With a window and as old, never reached, it is out of the table for good, with the same restart as one that
    /// left it (S189).
    /// </summary>
    public static SwException Unreachable(IReadOnlyList<int> solidWorksPids, IReadOnlyList<(int Pid, DateTime? Started)> otherServers,
        bool startedThroughCom = false, int? reachedPid = null, SwProcessLook? only = null, DateTime? now = null)
    {
        string others = string.Join(", ", otherServers.Select(o => o.Started is { } t
            ? $"pid {o.Pid} since {t.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)}"
            : $"pid {o.Pid}"));
        string head = $"SOLIDWORKS is running (pid {string.Join(", ", solidWorksPids)}) but can't be reached over COM: ";
        const string dontEnd = "never end it yourself: ask the user to close that session or restart SOLIDWORKS. ";
        if (startedThroughCom)
            return new SwException(ErrorCodes.NotConnected,
                head + (otherServers.Count == 0
                    ? "it was started through COM by an earlier server process: only it could reach it."
                    : $"it was started through COM, so only the server process that started it can reach it (running: {others})."),
                (otherServers.Count == 0 ? "" : "If that is another session's process, " + dontEnd) +
                "Ask the user to close that SOLIDWORKS (saving their work; with no window shown, end SLDWORKS.exe) and start " +
                "SOLIDWORKS from its exe, then call sw_connect.");
        // The one process, past its start-up: its age read, or null.
        SwProcessLook? past = solidWorksPids.Count == 1 && only is { Started: { } st } l && l.Pid == solidWorksPids[0]
            && (now ?? DateTime.Now) - st >= StartupAge ? only : null;
        if (past is { HasVisibleWindow: false } look)
            return new SwException(ErrorCodes.NotConnected,
                head + "it is a leftover of a closed SOLIDWORKS: no window, started " + StartedAgo(look, now) +
                (look.WorkingSetBytes is long ws ? $", working set {ws >> 20} MB" : "") +
                ". It does not come back by waiting or by sw_connect.",
                $"Ask the user to end SLDWORKS.exe (pid {look.Pid}) and start SOLIDWORKS from its exe, then call sw_connect.");
        if (reachedPid is int reached)
            return LeftTheTable(reached, "a server process had reached it");
        if (past is { } windowed)
            return OutOfTable($"SOLIDWORKS (pid {windowed.Pid}) runs with its window, started {StartedAgo(windowed, now)}, but is not " +
                "in the COM running object table that this server reaches it through, where a SOLIDWORKS started from its exe " +
                "registers within seconds (unless it runs 'as administrator' and this server does not, or the other way round)");
        return new SwException(ErrorCodes.NotConnected,
            head + "it may still be starting, " +
            (otherServers.Count == 0
                ? "or it runs with different privileges than this server."
                : $"run with different privileges than this server, or be held by another server process ({others}: an older build or another session)."),
            (otherServers.Count == 0 ? "" : "That process may have started SOLIDWORKS at its own level, or be stuck in a call; " + dontEnd) +
            "Wait until SOLIDWORKS has finished starting and retry. If it was started 'as administrator' (or the MCP client was), " +
            "restart one of them so both run at the same level. A second SOLIDWORKS is never launched.");
    }

    /// <summary>
    /// NOT_CONNECTED for a call after which the application object failed its probe too, with <paramref name="hresult"/>
    /// (S231). "It closed or crashed" only when its process is gone (<paramref name="processRuns"/>: the same pid and start
    /// time). One that runs on and is out of the running object table (<paramref name="inTable"/>) is reached by no client
    /// again, sw_connect and a new server process included: only a restart brings it back (S109's probe of 2026-12-20).
    /// Plain inputs, so that later cases of the same state (S150 a, S189) extend it.
    /// </summary>
    public static SwException Lost(int hresult, int pid, bool processRuns, bool inTable, Exception? inner = null)
    {
        if (!processRuns)
            return new SwException(ErrorCodes.NotConnected, $"Lost the connection to SOLIDWORKS{(pid > 0 ? $" (pid {pid})" : "")}: it closed or crashed.",
                "If SOLIDWORKS is running again, the next call re-attaches automatically.", inner);
        string how = $"it stopped answering this server's calls, {HResultText(hresult)}";
        if (inTable)
            return new SwException(ErrorCodes.NotConnected,
                $"SOLIDWORKS (pid {pid}) still runs and is still registered for COM, but {how}: the next call attaches again.",
                "Read sw_status, then retry the call if it did not take effect.", inner);
        return LeftTheTable(pid, how, inner);
    }

    private static string Ago(TimeSpan age) =>
        age.TotalMinutes < 120 ? $"{(int)age.TotalMinutes} min ago" : $"{(int)age.TotalHours} h ago";

    private static string StartedAgo(SwProcessLook look, DateTime? now) =>
        $"{look.Started!.Value.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)} " +
        $"({Ago((now ?? DateTime.Now) - look.Started!.Value)})";

    /// <summary>A SOLIDWORKS that runs on but left the running object table a server had reached it through (S231).</summary>
    private static SwException LeftTheTable(int pid, string how, Exception? inner = null) =>
        OutOfTable($"SOLIDWORKS (pid {pid}) still runs but has left the COM running object table that this server reached it " +
                   $"through ({how})", inner);

    /// <summary>
    /// One state, one wording: a SOLIDWORKS with its window that no call reaches through the running object table, whether it
    /// left it (S231) or never entered it past its start-up (S189). <paramref name="what"/> says which.
    /// </summary>
    private static SwException OutOfTable(string what, Exception? inner = null) =>
        new(ErrorCodes.NotConnected,
            what + ": no call reaches it, waiting does not help, and neither sw_connect nor reconnecting the server recovers it.",
            "Stop calling tools that need SOLIDWORKS. Ask the user to save their work from SOLIDWORKS' own window, close it " +
            "(end SLDWORKS.exe if it won't close) and start it again from its exe, then call sw_connect.", inner);

    /// <summary>"0x800706B5 RPC_S_UNKNOWN_IF" for the HRESULTs of a lost connection, the bare number for others.</summary>
    public static string HResultText(int hresult) => $"0x{(uint)hresult:X8}" + ((uint)hresult switch
    {
        0x800706B5 => " RPC_S_UNKNOWN_IF",
        0x800706BA => " RPC_S_SERVER_UNAVAILABLE",
        0x800706BE => " RPC_S_CALL_FAILED",
        0x80010108 => " RPC_E_DISCONNECTED",
        _ => "",
    });

    /// <summary>Whether the process <paramref name="pid"/> runs and is the one started at <paramref name="started"/> (local).</summary>
    public static bool Runs(int pid, DateTime? started) =>
        pid > 0 && started is { } s && StartTime(pid) is { } t && t == s;

    /// <summary>
    /// Records that a server reached the SOLIDWORKS of <paramref name="pid"/> started at <paramref name="started"/> (local),
    /// so that a later server process that cannot reach it knows it left the running object table rather than "may still
    /// be starting" (S231). Markers of processes no longer running go. Best effort.
    /// </summary>
    public static void MarkReached(string dataDir, int pid, DateTime started)
    {
        try
        {
            string dir = Path.Combine(dataDir, "reached");
            Directory.CreateDirectory(dir);
            foreach (var f in Directory.EnumerateFiles(dir))
            {
                var parts = Path.GetFileName(f).Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0], out int p) && long.TryParse(parts[1], out long ticks)
                    && StartTime(p) is { } t && t.ToUniversalTime().Ticks == ticks) continue;
                File.Delete(f);
            }
            File.WriteAllText(ReachedFile(dataDir, pid, started), "");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { /* best effort */ }
    }

    /// <summary>Whether a server reached the SOLIDWORKS of <paramref name="pid"/> started at <paramref name="started"/>.</summary>
    public static bool WasReached(string dataDir, int pid, DateTime started) => File.Exists(ReachedFile(dataDir, pid, started));

    private static string ReachedFile(string dataDir, int pid, DateTime started) =>
        Path.Combine(dataDir, "reached", $"{pid}-{started.ToUniversalTime().Ticks}");

    /// <summary>
    /// Whether sw_connect found the SOLIDWORKS process this server was attached to before (S60 c): the same pid and start
    /// time, so a restart the user was asked for did not happen, or a new one.
    /// </summary>
    public static string ProcessNote(int pid, DateTime? started, int? previousPid, DateTime? previousStarted)
    {
        if (previousPid is not int prev) return "first connection of this server";
        if (prev == pid && (started is null || previousStarted is null || started == previousStarted)) return "same as before";
        return $"a new one (before: pid {prev}" +
               (previousStarted is { } t ? $", started {t.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)})" : ")");
    }
}
