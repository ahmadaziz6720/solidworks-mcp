using SolidWorks.Interop.sldworks;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Services;

public sealed class DialogRow
{
    public required string Handle { get; init; }
    public required string Title { get; init; }
    public string? Text { get; init; }
    public required IReadOnlyList<string> Buttons { get; init; }
}

public sealed class DialogListResult : ToolResult
{
    public required IReadOnlyList<DialogRow> Dialogs { get; init; }
    public bool UiBlocked { get; init; }
    public string? RunningOperation { get; init; }
}

public sealed class DialogRespondResult : ToolResult
{
    public required string Dialog { get; init; }
    public required string Pressed { get; init; }
    public bool Closed { get; init; }
    /// <summary>S309: the dialogs that came up after the answer (Save As after "Save all"): it led on to them, they wait for one.</summary>
    public IReadOnlyList<DialogRow>? Next { get; init; }
}

public sealed class StatusResult : ToolResult
{
    public required string ServerVersion { get; init; }
    public required bool Attached { get; init; }
    public string? Revision { get; init; }
    public int? SolidWorksPid { get; init; }
    /// <summary>When that SLDWORKS.exe started (local time): a restart is a later one (S92 d).</summary>
    public string? SolidWorksStarted { get; init; }
    /// <summary>Any other SLDWORKS.exe running (S150 b): a leftover of a closed SOLIDWORKS when it has no window.</summary>
    public IReadOnlyList<OtherSolidWorksRow>? OtherSolidWorks { get; init; }
    /// <summary>Free physical memory of the machine in MB (S60 e).</summary>
    public long? FreeMemoryMb { get; init; }
    /// <summary>
    /// The attached SOLIDWORKS' working set in MB (S60 e). Far under its private bytes it is paged out only when free memory is
    /// low too: with memory free, Windows trims an idle process's working set and nothing pages (S275).
    /// </summary>
    public long? SolidWorksWorkingSetMb { get; init; }
    /// <summary>The attached SOLIDWORKS' private bytes in MB (S60 e).</summary>
    public long? SolidWorksPrivateMb { get; init; }
    public bool UiBlocked { get; init; }
    public IReadOnlyList<DialogRow>? Dialogs { get; init; }
    public string? RunningOperation { get; init; }
    public IReadOnlyList<LastOperation>? RecentOps { get; init; }
    public IReadOnlyList<LateCompletion>? LateCompletions { get; init; }
    public string? ActiveDocument { get; init; }
    public string? TargetDocument { get; init; }
    /// <summary>The server's documents and the unsaved ones, in full (S149 b); the rest are counted in <see cref="MoreOpen"/>.</summary>
    public IReadOnlyList<DocInfo>? Documents { get; init; }
    /// <summary>Open documents not in <see cref="Documents"/>: saved, the user's or loaded by this server with a document it opened (S149 b, S282). doc_list lists them.</summary>
    public int? MoreOpen { get; init; }
    public string? OpenSketch { get; init; }
    public IReadOnlyList<JournalRow>? PendingPreferenceRestores { get; init; }
    public IReadOnlyList<int>? OtherServerPids { get; init; }
    public bool VbaEnabled { get; init; }
    /// <summary>S214 (b): set, on a server with vba_run on, when SOLIDWORKS runs no macros (<see cref="Services.MacroEngine"/>): what is known and the way out.</summary>
    public string? MacroEngine { get; init; }
    public string? Note { get; init; }
}

/// <summary>An SLDWORKS.exe the server is not attached to (S150 b).</summary>
public sealed class OtherSolidWorksRow
{
    public required int Pid { get; init; }
    public string? Started { get; init; }
    /// <summary>False: no visible window, so a leftover of a closed SOLIDWORKS if it has been running for minutes.</summary>
    public required bool Window { get; init; }
}

public sealed class JournalRow
{
    public required string Preference { get; init; }
    public required string Original { get; init; }
    public required string Operation { get; init; }
}

public sealed class ConnectResult : ToolResult
{
    public required string Revision { get; init; }
    public int ProcessId { get; init; }
    /// <summary>When that SLDWORKS.exe started (local time).</summary>
    public string? ProcessStarted { get; init; }
    /// <summary>"same as before", "a new one (before: …)" or "first connection of this server" (S60 c).</summary>
    public string? Process { get; init; }
    public bool Launched { get; init; }
    public string? ExecutablePath { get; init; }
    public IReadOnlyList<string>? RecoveredPreferences { get; init; }
}

/// <summary>Connection, status and dialog tools. The dialog parts are Win32-only and never wait for the STA thread.</summary>
public sealed class SessionService(SwSession session)
{
    public static string ServerVersion { get; } = BuildVersion.Of(typeof(SessionService));

    /// <summary>
    /// recentOps without the error texts their callers already read: a failed call keeps its error code only. A call its
    /// caller gave up on (a timeout) keeps the whole text, since nobody received it.
    /// </summary>
    internal static IReadOnlyList<LastOperation> Brief(IReadOnlyList<LastOperation> ops) =>
        ops.Select(o => o.Error is { } e && !o.Status.Contains("gave up", StringComparison.Ordinal) ? o with { Error = CodeOf(e) } : o).ToList();

    private static string CodeOf(string error)
    {
        int colon = error.IndexOf(':');
        if (colon is > 0 and <= 40 && error[..colon].All(c => char.IsAsciiLetterUpper(c) || c == '_')) return error[..colon];
        return error.Length > 80 ? error[..80] + "…" : error;
    }

    /// <summary>
    /// Status that never hangs: the Win32 part (dialogs, UI blocked, running operation) is read directly; the COM part
    /// is skipped with a note when SOLIDWORKS is blocked or busy.
    /// </summary>
    public async Task<StatusResult> StatusAsync(CancellationToken ct = default)
    {
        var dialogs = Rows(session.ListDialogs());
        bool blocked = session.IsUiBlocked;
        var current = session.Dispatcher.Current;
        var running = Running(current, blocked || dialogs.Count > 0);
        var others = SessionNotes.OtherServerProcesses().Select(o => o.Pid).ToList();
        var pending = session.Journal.Entries.Select(e => new JournalRow
        {
            Preference = $"{e.Kind} {e.Pref}", Original = e.OldValue, Operation = e.Operation,
        }).ToList();

        // Read at each answer, not once: the attach inside the call below can change which process is the attached one (S150 b).
        StatusResult Partial(string? note)
        {
            var procs = SessionNotes.Report(SessionNotes.SolidWorksProcesses(), session.AttachedProcessId);
            long? free = SessionNotes.FreePhysicalBytes();
            return new()
            {
                ServerVersion = ServerVersion,
                Attached = session.IsAttached,
                Revision = session.Revision,
                SolidWorksPid = procs.Pid,
                SolidWorksStarted = Stamp(procs.Started),
                OtherSolidWorks = procs.Others.Count == 0 ? null : procs.Others.Select(o => new OtherSolidWorksRow
                    { Pid = o.Pid, Started = Stamp(o.Started), Window = o.HasVisibleWindow }).ToList(),
                FreeMemoryMb = free >> 20,
                SolidWorksWorkingSetMb = procs.Attached?.WorkingSetBytes >> 20,
                SolidWorksPrivateMb = procs.Attached?.PrivateBytes >> 20,
                Warnings = SessionNotes.MemoryWarning(free, procs.Attached?.WorkingSetBytes, procs.Attached?.PrivateBytes) is { } w ? [w] : null,
                UiBlocked = blocked,
                Dialogs = dialogs.Count == 0 ? null : dialogs,
                RunningOperation = running?.Text,
                RecentOps = session.Dispatcher.Recent is { Count: > 0 } r ? Brief(r) : null,
                LateCompletions = session.Dispatcher.LateCompletions is { Count: > 0 } l ? l : null,
                PendingPreferenceRestores = pending.Count == 0 ? null : pending,
                OtherServerPids = others.Count == 0 ? null : others,
                VbaEnabled = session.Options.EnableVba,
                MacroEngine = session.Options.EnableVba && procs is { Pid: int pid, Started: { } started }
                    ? Services.MacroEngine.Status(Services.MacroEngine.InBreakMode(pid), Services.MacroEngine.RefusedAt(session.Options.DataDir, pid, started))
                    : null,
                Note = OthersNote(note, procs),
            };
        }

        if (blocked) return Partial("A modal dialog blocks SOLIDWORKS; document details are unavailable until it is answered.");
        if (running is { Hung: true }) return Partial(SessionNotes.HungNote(current!.Name) + " Document details are skipped.");
        if (current is not null && current.ElapsedS > 2)
            return Partial($"SOLIDWORKS is busy with '{current.Name}'; document details are skipped.");
        if (session.ProcessId is null && !session.IsAttached)
            return Partial("SOLIDWORKS is not running. Ask the user to start it, or call sw_connect with launch=true.");

        try
        {
            // S177: sw_status keeps the write's short wait for its turn (not a read's 120 s): it answers in part instead.
            return await session.RunAsync("sw_status", ctx =>
            {
                var docs = ctx.App.Documents();
                ctx.Documents.Prune(docs);
                var active = ctx.ActiveDocOrNull;
                // S149 (b): the server's documents and the unsaved ones in full, the rest (the user's, saved) counted.
                var infos = DocumentService.Infos(ctx, docs, active, (Owned: true, Dirty: true));
                // S282: of the ones counted, those this server loaded (references of a document it opened) are not the user's.
                var listedHandles = infos.Select(i => i.Handle).ToHashSet();
                int loaded = docs.Count(d => ctx.Documents.Track(d) is { LoadedBy: not null } e && !listedHandles.Contains(e.Handle));
                string? more = ListTrim.MoreOpenNote(docs.Count - infos.Count, loaded);
                var target = ctx.Documents.Target;
                string? sketch = null;
                if (active?.SketchInEdit() is ISketch s) sketch = ((IFeature)s).Name;
                var st = Partial(null!);
                return new StatusResult
                {
                    ServerVersion = st.ServerVersion,
                    Attached = true,
                    Revision = session.Revision,
                    SolidWorksPid = st.SolidWorksPid,
                    SolidWorksStarted = st.SolidWorksStarted,
                    OtherSolidWorks = st.OtherSolidWorks,
                    FreeMemoryMb = st.FreeMemoryMb,
                    SolidWorksWorkingSetMb = st.SolidWorksWorkingSetMb,
                    SolidWorksPrivateMb = st.SolidWorksPrivateMb,
                    Warnings = st.Warnings,
                    UiBlocked = st.UiBlocked,
                    Dialogs = st.Dialogs,
                    RunningOperation = st.RunningOperation,
                    RecentOps = st.RecentOps,
                    LateCompletions = st.LateCompletions,
                    ActiveDocument = active is null ? null : ctx.Title(active),
                    TargetDocument = target is null ? null : ctx.Title(target),
                    Documents = infos,
                    MoreOpen = docs.Count > infos.Count ? docs.Count - infos.Count : null,
                    OpenSketch = sketch,
                    PendingPreferenceRestores = st.PendingPreferenceRestores,
                    OtherServerPids = st.OtherServerPids,
                    VbaEnabled = st.VbaEnabled,
                    MacroEngine = st.MacroEngine,
                    Note = Join(st.Note ?? (target is null && docs.Count > 0
                        ? "No target document yet: doc_new creates one; doc_activate picks an open one (allowEdit=true only if the user asked you to change it)."
                        : null), more),
                };
            }, new RunOptions { Timeout = TimeSpan.FromSeconds(15), QueueWait = session.Options.MaxQueueWait }, ct).ConfigureAwait(false);
        }
        catch (SwException ex) when (ex.Code is ErrorCodes.NotConnected or ErrorCodes.Busy or ErrorCodes.Timeout or ErrorCodes.DialogBlocking)
        {
            return Partial(ListTrim.StatusSkipped(ex));
        }
    }

    private static string? Join(string? a, string? b) => a is null ? b : b is null ? a : a + " " + b;

    /// <summary>The running call as <see cref="SessionNotes.Running"/> words it, SOLIDWORKS' CPU read now (S236).</summary>
    private static (string Text, bool Hung)? Running(OperationSnapshot? cur, bool dialogUp)
    {
        if (cur is null) return null;
        TimeSpan? used = cur.CpuAtSample is { } at && SessionNotes.CpuTime(at.Pid) is { } now ? now - at.Cpu : null;
        return SessionNotes.Running(cur.Name, cur.StartedUtc, DateTime.UtcNow, cur.LimitS, cur.CpuSampledUtc, used, dialogUp);
    }

    private static string? Stamp(DateTime? t) => t?.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>
    /// <paramref name="note"/> with what the other SLDWORKS.exe mean (S150 b): the attached one is solidWorksPid; one with no
    /// window beside it is a leftover of a closed SOLIDWORKS; with none attached and several running none is named.
    /// </summary>
    internal static string? OthersNote(string? note, SessionNotes.SwProcessReport procs)
    {
        if (procs.Others.Count == 0) return note;
        string about = procs.Pid is null
            ? $"{procs.Others.Count} SLDWORKS.exe run and none is attached, so solidWorksPid is left out (otherSolidWorks)."
            : $"{procs.Others.Count} other SLDWORKS.exe run (otherSolidWorks): solidWorksPid is the one attached; one with no window is a leftover of a closed SOLIDWORKS.";
        return note is null ? about : note + " " + about;
    }

    public async Task<ConnectResult> ConnectAsync(bool launch, CancellationToken ct = default)
    {
        var info = await session.ConnectAsync(launch, ct).ConfigureAwait(false);
        var r = new ConnectResult
        {
            Revision = info.Revision,
            ProcessId = info.ProcessId,
            ProcessStarted = info.ProcessStarted?.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture),
            Process = SessionNotes.ProcessNote(info.ProcessId, info.ProcessStarted, info.PreviousPid, info.PreviousStarted),
            Launched = info.Launched,
            ExecutablePath = info.ExecutablePath,
            RecoveredPreferences = info.RecoveredPreferences.Count == 0 ? null : info.RecoveredPreferences,
        };
        string major = info.Revision.Split('.')[0];
        if (major != TestedMajor) r.Warnings = [$"SOLIDWORKS revision {info.Revision} is untested (tested: {TestedMajor}.x = {TestedRelease}). Please report problems."];
        return r;
    }

    // sw2023 only (S60 d, the owner's decision of 2026-11-13; not for upstream): this fork is built and tested on 2023.
    private const string TestedMajor = "31";
    private const string TestedRelease = "2023";

    public DialogListResult ListDialogs()
    {
        var dialogs = Rows(session.ListDialogs());
        bool blocked = session.IsUiBlocked;
        return new DialogListResult
        {
            Dialogs = dialogs,
            UiBlocked = blocked,
            RunningOperation = Running(session.Dispatcher.Current, blocked || dialogs.Count > 0)?.Text,
        };
    }

    /// <summary>
    /// How long a dialog that follows an answer is waited for, and the most while SOLIDWORKS stays blocked with none shown:
    /// Save As came up 0.5 to 0.7 s after "Save all", the main window enabled for the first 0.07 s (2023 SP3, S309).
    /// </summary>
    private static readonly TimeSpan NextDialogWait = TimeSpan.FromSeconds(1), NextDialogLimit = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Presses a button on a dialog by handle. Destructive answers need <paramref name="confirm"/>, by the caption of the
    /// button that is really pressed.
    /// </summary>
    public async Task<DialogRespondResult> RespondAsync(string handle, string button, bool confirm, CancellationToken ct = default)
    {
        if (session.ProcessId is not int pid) throw new SwException(ErrorCodes.NotConnected, "SOLIDWORKS is not running.");
        var dialogs = Dialogs.List(pid);
        var target = dialogs.FirstOrDefault(x => string.Equals(x.HandleHex, handle.Trim(), StringComparison.OrdinalIgnoreCase))
                     ?? throw new SwException(ErrorCodes.EntityNotFound, $"No visible SOLIDWORKS dialog with handle {handle}.",
                         dialogs.Count == 0 ? "No dialogs are open." : $"Open dialogs: {string.Join("; ", dialogs.Select(x => $"{x.HandleHex} '{x.Title}'"))}.");
        var press = Dialogs.Choose(target, button);
        if (!confirm) Dialogs.RefuseWithoutConfirm(target, press.Caption);
        string pressed = Dialogs.Press(target, press);
        for (int i = 0; i < 20 && Dialogs.IsOpen(target.Handle); i++) await Task.Delay(100, ct).ConfigureAwait(false);
        var known = dialogs.Select(d => d.Handle).ToHashSet();
        IReadOnlyList<DialogInfo> next;
        for (var since = System.Diagnostics.Stopwatch.StartNew(); ; await Task.Delay(100, ct).ConfigureAwait(false))
        {
            next = Dialogs.Named(Dialogs.List(pid).Where(d => !known.Contains(d.Handle)));
            bool blockedByNone = session.IsUiBlocked && !dialogs.Any(d => Dialogs.IsOpen(d.Handle));
            if (next.Count > 0 || since.Elapsed > (blockedByNone ? NextDialogLimit : NextDialogWait)) break;
        }
        return new DialogRespondResult
        {
            Dialog = target.Title, Pressed = pressed, Closed = !Dialogs.IsOpen(target.Handle), Next = next.Count == 0 ? null : Rows(next),
        };
    }

    private static List<DialogRow> Rows(IEnumerable<DialogInfo> dialogs) => dialogs.Select(d => new DialogRow
    {
        Handle = d.HandleHex,
        Title = d.Title,
        Text = d.Text.Length == 0 ? null : Clip(d.Text, 600),
        Buttons = d.Buttons.Select(b => b.Caption).ToList(),
    }).ToList();

    private static string Clip(string s, int n) => s.Length <= n ? s : s[..n] + "…";
}
