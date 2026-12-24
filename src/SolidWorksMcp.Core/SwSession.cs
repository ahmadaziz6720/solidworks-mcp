using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SolidWorks.Interop.sldworks;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Files;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core;

/// <summary>Per-call options for <see cref="SwSession.RunAsync{T}"/>.</summary>
public sealed record RunOptions
{
    /// <summary>Time limit for this call (queue wait included). Null uses <see cref="SwOptions.DefaultTimeout"/>.</summary>
    public TimeSpan? Timeout { get; init; }

    /// <summary>Longest wait for a turn before BUSY. Null: by the tool, <see cref="Com.StaDispatcher.QueueWaitFor"/>.</summary>
    public TimeSpan? QueueWait { get; init; }

    /// <summary>Dialogs the watchdog may answer automatically while this call runs.</summary>
    public IReadOnlyList<DialogRule>? DialogRules { get; init; }

    /// <summary>Which document the call needs, and whether it changes it (ownership is enforced for writes).</summary>
    public DocAccess Access { get; init; } = DocAccess.None;

    /// <summary>Explicit target document (handle "D2", title, file name or path); null = the session's target.</summary>
    public string? Doc { get; init; }

    /// <summary>With <see cref="DocAccess.Read"/>: proceed with no document instead of failing NO_ACTIVE_DOC.</summary>
    public bool OptionalDoc { get; init; }

    /// <summary>
    /// With <see cref="DocAccess.Write"/>: also runs on a document opened read-only (S98), for a call that changes nothing
    /// of its design (doc_rebuild, doc_save mode copy). Every other write is refused there.
    /// </summary>
    public bool ReadOnlyOk { get; init; }

    /// <summary>
    /// The call only switches what is shown (config_activate, sheetmetal_flatten, both with <see cref="ReadOnlyOk"/>), or
    /// SOLIDWORKS does so inside it and back (sheetmetal_export_flat and model_export_all, reads) (S250). On a document opened
    /// read-only, and by a read on any (S344), the save flags it sets, there and in the parts under it, are named as this
    /// call's (<see cref="SaveFlag.AfterSwitch"/>), as nobody edited anything.
    /// </summary>
    public bool SwitchesView { get; init; }

    /// <summary>
    /// With <see cref="DocAccess.Read"/>: what the call changes is not put on record as the server's (S81), so the next
    /// write warns of it as of a change by someone else. For test hooks that act as the user.
    /// </summary>
    public bool Unrecorded { get; init; }

    /// <summary>
    /// With <see cref="DocAccess.Read"/>: the call may change the document (vba_run), so a save flag it sets is not named as
    /// set by a read (S251).
    /// </summary>
    public bool MayEdit { get; init; }

    public static RunOptions Read(string? doc = null) => new() { Access = DocAccess.Read, Doc = doc };
    public static RunOptions Write(string? doc = null) => new() { Access = DocAccess.Write, Doc = doc };

    /// <summary>S250: a write that switches what the document shows, made on one this server opened read-only too.</summary>
    public static RunOptions Switch(string? doc = null) => Write(doc) with { ReadOnlyOk = true, SwitchesView = true };
}

/// <summary>Result of attaching to (or launching) SOLIDWORKS.</summary>
/// <param name="ProcessStarted">When the SLDWORKS.exe process started (local time); null if it can't be read.</param>
/// <param name="PreviousPid">The instance this server was attached to before this call (kept across a lost connection);
/// null on the server process's first connection.</param>
public sealed record ConnectInfo(bool Connected, bool Launched, string Revision, int ProcessId, string? ExecutablePath,
    IReadOnlyList<string> RecoveredPreferences, DateTime? ProcessStarted = null, int? PreviousPid = null, DateTime? PreviousStarted = null);

/// <summary>
/// The connection to one running SOLIDWORKS instance and everything that must be shared by all tools: the STA
/// dispatcher, the dialog watchdog, the document and entity registries, the preference journal and the path policy.
/// Thread-safe: all COM work is marshalled to the dispatcher thread.
/// </summary>
public sealed class SwSession : IDisposable
{
    private readonly ILogger _log;
    private ISldWorks? _app; // STA thread only
    private volatile int _pid;
    private long _mainHwnd;
    private volatile string? _revision;
    private volatile bool _attached;
    private bool _everAttached;
    private DateTime? _started; // the attached SLDWORKS.exe's start time (local)
    private int _lastPid; // the instance last attached, kept across Detach (S60 c)
    private DateTime? _lastStarted;
    private IReadOnlyList<string> _lastRecovered = [];

    public SwSession(SwOptions? options = null, ILoggerFactory? loggerFactory = null)
    {
        Options = options ?? SwOptions.FromEnvironment();
        _log = loggerFactory?.CreateLogger("SolidWorksMcp.Session") ?? NullLogger.Instance;
        Dispatcher = new StaDispatcher { MaxQueueWait = Options.MaxQueueWait, OperationEnded = ReleaseCommand };
        // S236: SOLIDWORKS' CPU time past a call's limit, for sw_status to tell a call that computes from one that hangs.
        Dispatcher.CpuProbe = () => ProcessId is int pid && SessionNotes.CpuTime(pid) is { } cpu ? new CpuSample(pid, cpu) : null;
        Journal = new PreferenceJournal(Options.DataDir);
        Paths = PathPolicy.FromEnvironment(Options.DataDir);
        Documents = new DocumentRegistry(Paths);
        Watchdog = new DialogWatchdog(Dispatcher, () => ProcessId, loggerFactory?.CreateLogger("SolidWorksMcp.Watchdog"));
        // Unexpected modal dialogs (not open before the call, not covered by its rules) end the wait early.
        Dispatcher.BlockingDialogProbe = op =>
        {
            if (!IsUiBlocked || ProcessId is not int pid) return [];
            return Dialogs.List(pid).Where(d => !op.IsPreExisting(d.Handle) && !op.Covers(d)).ToList();
        };
    }

    public SwOptions Options { get; }
    public StaDispatcher Dispatcher { get; }
    public PreferenceJournal Journal { get; }
    public PathPolicy Paths { get; }
    public DialogWatchdog Watchdog { get; }
    internal DocumentRegistry Documents { get; }
    internal EntityRegistry Entities { get; } = new();
    internal ILogger Log => _log;

    /// <summary>True after a successful attach, until a disconnect is detected.</summary>
    public bool IsAttached => _attached;

    /// <summary>The SOLIDWORKS revision ("33.1.2" = 2025 SP1.2) once attached.</summary>
    public string? Revision => _revision;

    /// <summary>The SLDWORKS.exe process id: from the attached instance, or by process lookup (works without COM).</summary>
    public int? ProcessId
    {
        get
        {
            if (_pid != 0) return _pid;
            var ids = SolidWorksProcessIds();
            return ids.Count > 0 ? ids[0] : null;
        }
    }

    /// <summary>The process id of the SOLIDWORKS this server is attached to, null while it is not attached (S150 b).</summary>
    public int? AttachedProcessId => _pid != 0 ? _pid : null;

    private static List<int> SolidWorksProcessIds()
    {
        try
        {
            var procs = Process.GetProcessesByName("SLDWORKS");
            try { return procs.Select(p => p.Id).ToList(); }
            finally { foreach (var p in procs) p.Dispose(); }
        }
        catch { return []; }
    }

    /// <summary>Visible SOLIDWORKS dialogs (Win32 only; never blocked by the STA thread).</summary>
    public IReadOnlyList<DialogInfo> ListDialogs() => ProcessId is int pid ? Dialogs.Named(Dialogs.List(pid)) : [];

    /// <summary>
    /// True when the SOLIDWORKS main window is disabled, i.e. a modal dialog is up (Win32 only, no COM).
    /// </summary>
    public bool IsUiBlocked
    {
        get
        {
            long h = Interlocked.Read(ref _mainHwnd);
            return h != 0 && NativeMethods.IsWindow((IntPtr)h) && !NativeMethods.IsWindowEnabled((IntPtr)h);
        }
    }

    /// <summary>
    /// Runs <paramref name="work"/> on the STA thread with a live connection and (per <paramref name="options"/>) a
    /// checked target document. Refuses up front while a modal dialog blocks SOLIDWORKS. COM disconnects become
    /// NOT_CONNECTED (the next call re-attaches); calls rejected for &gt;30 s become BUSY.
    /// </summary>
    internal Task<T> RunAsync<T>(string operation, Func<SwContext, T> work, RunOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        options ??= new RunOptions();
        if (IsUiBlocked)
        {
            var dialogs = ListDialogs();
            throw new SwException(ErrorCodes.DialogBlocking,
                "A modal dialog is open in SOLIDWORKS, so no command can run. " +
                (dialogs.Count == 0 ? "" : "Visible: " + string.Join("; ", dialogs.Select(d => $"{d.HandleHex} {d.Describe()}")) + "."),
                "Tell the user what the dialog says and ask how to answer it (or answer it with dialog_respond only if your own last call caused it).");
        }

        return Dispatcher.InvokeAsync(operation, op =>
        {
            try
            {
                var app = Attach(launch: false, op.CallerToken);
                HoldCommand(app);
                if (ProcessId is int pid) op.MarkPreExisting(Dialogs.List(pid));
                var ctx = new SwContext(this, app, op);
                ctx.Bind(options);
                T result;
                try { result = work(ctx); }
                catch
                {
                    ctx.AfterFailedWrite(); // S57: what a failed write left is the server's own
                    throw;
                }
                // S84 (b): rebuild warnings a feature check deferred and no Result reported (it reads them after a rebuild).
                try { Verify.FeatureVerifier.ReportWarnings(ctx); }
                catch (Exception ex) when (!ComArgs.IsDisconnect(ex))
                {
                    ctx.Warn($"The new feature(s) had a rebuild warning when made; it could not be read again ({ex.Message}). feature_list shows it.");
                }
                ctx.AfterWrite();
                if (result is Model.ToolResult tr)
                {
                    var warnings = op.Warnings;
                    if (warnings.Count > 0) tr.Warnings = [.. tr.Warnings ?? [], .. warnings];
                    var handled = op.HandledDialogs;
                    if (handled.Count > 0)
                        tr.DialogsHandled = handled.Select(h => $"'{h.Dialog.Title}' → {h.Pressed} ({h.Rule.Reason})").ToList();
                }
                return result;
            }
            catch (Exception ex) when (ComArgs.IsDisconnect(ex))
            {
                // A stale proxy (e.g. of a closed document) also raises disconnect errors: only a failed probe of
                // the application object means SOLIDWORKS itself is gone.
                if (_app is null || !IsAlive(_app))
                {
                    var (pid, started) = (_lastPid, _lastStarted);
                    Detach();
                    // S231: "it closed or crashed" only when the process is gone; one that runs on left the table.
                    bool runs = SessionNotes.Runs(pid, started);
                    throw SessionNotes.Lost(ex.HResult, pid, runs, runs && InTable(pid), ex);
                }
                throw new SwException(ErrorCodes.EntityStale, "An object used by this call no longer exists (its document was closed or rebuilt).",
                    "List again (doc_list / face_list / feature_tree) and retry with current references.", ex);
            }
            catch (Exception ex) when (ComArgs.IsRejected(ex))
            {
                throw new SwException(ErrorCodes.Busy, "SOLIDWORKS kept rejecting the call because it is busy.",
                    "Wait for SOLIDWORKS to finish (check dialog_list for a modal dialog), then retry.", ex);
            }
            catch (Exception ex) when (ComArgs.IsServerFault(ex))
            {
                throw new SwException(ErrorCodes.Internal, $"SOLIDWORKS raised an internal error during '{operation}' (RPC_E_SERVERFAULT).",
                    "SOLIDWORKS is still running. Check the model state (feature_list / model_info) before continuing; if this repeats, " +
                    "the operation isn't supported in this state.", ex);
            }
        }, options.Timeout ?? Options.DefaultTimeout, options.DialogRules, cancellationToken, options.QueueWait);
    }

    private ISldWorks? _commandHeld; // STA thread only: the instance whose CommandInProgress this operation holds

    /// <summary>
    /// Holds ISldWorks.CommandInProgress until the operation and the release of its COM objects are over: it tells
    /// SOLIDWORKS that an outside application is making a sequence of API calls. Without it SOLIDWORKS 2023 goes through its
    /// idle work after each COM call: 1.5 ms a call with nothing open and about 34 ms with an assembly of 60 parts, however
    /// small the call, instead of 0.1 ms (measured live 2026-12-17, S238); an operation makes hundreds to thousands, and as
    /// many releases. An optimisation: a failure to set it never fails the operation.
    /// </summary>
    private void HoldCommand(ISldWorks app)
    {
        if (_commandHeld is not null) return; // a nested call
        try
        {
            app.CommandInProgress = true;
            _commandHeld = app;
        }
        catch (Exception ex) { _log.LogDebug(ex, "CommandInProgress not set"); }
    }

    /// <summary>
    /// Gives CommandInProgress back (the dispatcher's <see cref="StaDispatcher.OperationEnded"/>). SOLIDWORKS counts it:
    /// each true needs its false, and one left by a process that ended inside an operation stays. So it is taken down
    /// until it reads false.
    /// </summary>
    private void ReleaseCommand()
    {
        if (_commandHeld is not { } app) return;
        _commandHeld = null;
        try
        {
            app.CommandInProgress = false;
            for (int left = 0; left < 100 && app.CommandInProgress; left++) app.CommandInProgress = false;
        }
        catch (Exception ex) when (ComArgs.IsDisconnect(ex)) { /* SOLIDWORKS closed: it went with it */ }
        catch (Exception ex) { _log.LogWarning(ex, "CommandInProgress not given back; the next operation takes it down"); }
    }

    /// <summary>Attaches to the running SOLIDWORKS, or launches it when <paramref name="launch"/> is true.</summary>
    public Task<ConnectInfo> ConnectAsync(bool launch, CancellationToken cancellationToken = default) =>
        Dispatcher.InvokeAsync("sw_connect", op =>
        {
            bool alreadyRunning = SolidWorksProcessIds().Count > 0;
            var (prevPid, prevStarted) = (_lastPid, _lastStarted);
            var app = Attach(launch, op.CallerToken);
            bool launched = launch && !alreadyRunning;
            var recovered = _lastRecovered;
            _lastRecovered = [];
            string? exe = null;
            try { exe = app.GetExecutablePath(); } catch { /* optional */ }
            return new ConnectInfo(true, launched, _revision ?? "", _pid, exe, recovered, _started,
                prevPid == 0 ? null : prevPid, prevPid == 0 ? null : prevStarted);
        }, launch ? TimeSpan.FromSeconds(Math.Max(200, Options.DefaultTimeout.TotalSeconds)) : Options.DefaultTimeout,
            null, cancellationToken);

    /// <summary>
    /// STA thread only: returns a live application object, attaching (or launching) as needed. Nothing is launched once
    /// <paramref name="caller"/> is cancelled (S188 a).
    /// </summary>
    internal ISldWorks Attach(bool launch, CancellationToken caller = default)
    {
        if (_app is not null)
        {
            if (IsAlive(_app)) return _app;
            Detach();
        }

        var app = TryGetRunning();
        if (app is null)
        {
            var running = SolidWorksProcessIds();
            if (running.Count > 0)
                throw SessionNotes.Unreachable(running, SessionNotes.OtherServerProcesses(),
                    running.Any(id => SessionNotes.StartedThroughCom(SessionNotes.CommandLine(id))),
                    running.Cast<int?>().FirstOrDefault(id => ReachedBefore(id!.Value)),
                    running.Count == 1 ? SessionNotes.Look(running[0]) : null);
            // Auto-launch only on the very first attach of this process; after a disconnect only sw_connect may launch.
            bool mayLaunch = launch || (Options.AutoLaunch && !_everAttached);
            if (!mayLaunch)
                throw new SwException(ErrorCodes.NotConnected, "SOLIDWORKS is not running.",
                    "Ask the user to start SOLIDWORKS, or call sw_connect with launch=true (this starts it and takes a license seat).");
            // S188 (a): the last moment the start can be left out for a caller that cancelled the call.
            if (caller.IsCancellationRequested)
                throw new OperationCanceledException("SOLIDWORKS was not started: the call's caller gave up before the start.", caller);
            app = Launch();
        }

        _app = app;
        HoldCommand(app); // for the registry's reads below
        _pid = app.GetProcessID();
        _revision = app.RevisionNumber();
        _started = SessionNotes.StartTime(_pid);
        (_lastPid, _lastStarted) = (_pid, _started);
        if (_started is { } st) SessionNotes.MarkReached(Options.DataDir, _pid, st); // S231: for a later server process
        try { Interlocked.Exchange(ref _mainHwnd, ((IFrame)(object)app.Frame()).GetHWndx64()); }
        catch { Interlocked.Exchange(ref _mainHwnd, 0); }
        _attached = true;
        _everAttached = true;
        _log.LogInformation("Attached to SOLIDWORKS {Revision} (pid {Pid})", _revision, _pid);
        _lastRecovered = RecoverJournal(app);
        try
        {
            using var p = Process.GetProcessById(_pid);
            Documents.Load(Options.DataDir, _pid, p.StartTime.ToUniversalTime(), app.Documents());
        }
        catch (Exception ex) { _log.LogDebug(ex, "Document registry not restored"); }
        return app;
    }

    /// <summary>False only when the instance is gone (disconnect errors); "busy" rejections propagate to the caller.</summary>
    private static bool IsAlive(ISldWorks app)
    {
        try
        {
            _ = app.RevisionNumber();
            return true;
        }
        catch (Exception ex) when (ComArgs.IsDisconnect(ex))
        {
            return false;
        }
    }

    /// <summary>Forgets the instance and every COM object obtained from it (they died with it).</summary>
    private void Detach()
    {
        if (_app is not null) _log.LogWarning("Detached from SOLIDWORKS (pid {Pid})", _pid);
        _app = null;
        _pid = 0;
        _started = null;
        Interlocked.Exchange(ref _mainHwnd, 0);
        _attached = false;
        Documents.Clear();
        Entities.Clear();
    }

    /// <summary>
    /// Whether this server process, or an earlier one (its marker), reached the SOLIDWORKS of <paramref name="pid"/> as it
    /// runs now (the same start time): out of the table, it left it, rather than "may still be starting" (S231).
    /// </summary>
    private bool ReachedBefore(int pid) =>
        SessionNotes.StartTime(pid) is { } st &&
        ((pid == _lastPid && st == _lastStarted) || SessionNotes.WasReached(Options.DataDir, pid, st));

    /// <summary>Whether the running object table holds the SOLIDWORKS of <paramref name="pid"/> (STA thread).</summary>
    private static bool InTable(int pid)
    {
        try { return TryGetRunning() is { } app && app.GetProcessID() == pid; }
        catch (Exception ex) when (ex is COMException or InvalidComObjectException) { return false; }
    }

    private static ISldWorks? TryGetRunning()
    {
        if (NativeMethods.CLSIDFromProgID("SldWorks.Application", out var clsid) != 0) return null;
        int hr = NativeMethods.GetActiveObject(ref clsid, IntPtr.Zero, out var obj);
        return hr == 0 ? obj as ISldWorks : null;
    }

    /// <summary>
    /// Starts SLDWORKS.exe as the user would, window shown, and attaches once it is in the running object table. Never
    /// through COM activation (S89): that runs it with -Embedding, out of the table, so no later process could reach it.
    /// </summary>
    private ISldWorks Launch()
    {
        _log.LogInformation("Launching SOLIDWORKS");
        string? exe = null;
        if (NativeMethods.CLSIDFromProgID("SldWorks.Application", out var clsid) == 0)
        {
            using var key = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey($@"CLSID\{clsid:B}\LocalServer32");
            exe = SessionNotes.ExeFromLocalServer(key?.GetValue(null) as string);
        }
        if (exe is null || !File.Exists(exe))
            throw new SwException(ErrorCodes.NotConnected, "SOLIDWORKS is not installed (SldWorks.Application has no executable registered).");
        using var proc = Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true })
                         ?? throw new SwException(ErrorCodes.NotConnected, "Could not start SOLIDWORKS.");
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(180);
        ISldWorks? app = null;
        while (DateTime.UtcNow < deadline)
        {
            if (proc.HasExited)
                throw new SwException(ErrorCodes.NotConnected, $"SOLIDWORKS exited during its startup (exit code {proc.ExitCode}).",
                    "Ask the user to start SOLIDWORKS and look at what it says (license, installation).");
            try
            {
                app ??= TryGetRunning();
                if (app is not null && app.StartupProcessCompleted) return app;
            }
            catch (COMException) { /* still starting */ }
            Thread.Sleep(500);
        }
        throw new SwException(ErrorCodes.Timeout, "SOLIDWORKS started but did not finish its startup within 180 s.",
            "Check for a startup dialog (license, what's new) with dialog_list and ask the user to answer it, then call sw_connect again.");
    }

    /// <summary>
    /// Replays journals of server processes that died while holding system preferences (compare-and-swap, same
    /// SOLIDWORKS major version only). Runs on every attach.
    /// </summary>
    private IReadOnlyList<string> RecoverJournal(ISldWorks app)
    {
        var report = new List<string>();
        string? major = _revision?.Split('.')[0];
        foreach (var (file, entries) in Journal.Orphans())
        {
            var remaining = new List<JournalEntry>();
            var replay = new List<JournalEntry>();
            foreach (var e in entries)
            {
                if (e.SwRevision is not null && major is not null && e.SwRevision.Split('.')[0] != major)
                    remaining.Add(e); // written for another SOLIDWORKS release: never replay into this one
                else
                    replay.Add(e);
            }
            try
            {
                foreach (var (e, outcome) in PreferenceScope.RestoreAll(app, replay))
                {
                    if (outcome == PreferenceScope.RestoreOutcome.Failed)
                    {
                        remaining.Add(e);
                        _log.LogWarning("Could not restore journaled preference {Kind} {Pref} to {Old}", e.Kind, e.Pref, e.OldValue);
                        continue;
                    }
                    if (outcome is PreferenceScope.RestoreOutcome.Restored or PreferenceScope.RestoreOutcome.ChangedExternally)
                    {
                        string what = outcome == PreferenceScope.RestoreOutcome.Restored
                            ? $"{e.Kind} {e.Pref} restored to {e.OldValue} (left at {e.NewValue} by '{e.Operation}' of a crashed server)"
                            : $"{e.Kind} {e.Pref} was changed by someone else after a crash; left as is";
                        report.Add(what);
                        _log.LogWarning("Preference recovery: {What}", what);
                    }
                }
            }
            catch (Exception ex)
            {
                remaining.AddRange(replay.Where(e => !remaining.Contains(e)));
                _log.LogWarning(ex, "Could not replay the preference journal {File}", file);
            }
            Journal.ReplaceOrphan(file, remaining);
        }
        return report;
    }

    public void Dispose()
    {
        Watchdog.Dispose();
        Dispatcher.Dispose();
    }
}
