using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using SolidWorksMcp.Core.Com;

namespace SolidWorksMcp.Core.Win32;

/// <summary>
/// While an operation runs on the STA thread, polls the SOLIDWORKS process for modal dialogs every 250 ms.
/// Dialogs matching one of the operation's <see cref="DialogRule"/>s are answered automatically and recorded;
/// all others are only recorded (they show up in TIMEOUT errors and in sw_status). Runs on a thread-pool timer and
/// never touches COM.
/// </summary>
public sealed class DialogWatchdog : IDisposable
{
    private readonly StaDispatcher _dispatcher;
    private readonly Func<int?> _processId;
    private readonly ILogger _log;
    private readonly Timer _timer;
    private readonly HashSet<IntPtr> _answered = [];
    private int _busy;

    /// <summary>Operations shorter than this are never inspected (most calls finish well within it).</summary>
    public static TimeSpan Grace { get; set; } = TimeSpan.FromMilliseconds(400);

    public DialogWatchdog(StaDispatcher dispatcher, Func<int?> processId, ILogger? log = null)
    {
        _dispatcher = dispatcher;
        _processId = processId;
        _log = log ?? NullLogger.Instance;
        _timer = new Timer(_ => Tick(), null, 250, 250);
    }

    private void Tick()
    {
        if (Interlocked.Exchange(ref _busy, 1) == 1) return;
        try
        {
            var ctx = _dispatcher.CurrentContext;
            if (ctx is null)
            {
                lock (_answered) _answered.Clear();
                return;
            }
            if (DateTime.UtcNow - ctx.StartedUtc < Grace) return;
            if (_processId() is not int pid) return;

            foreach (var dialog in Dialogs.List(pid))
            {
                // Provenance: a dialog that was already open when the operation started belongs to the user.
                var rule = ctx.IsPreExisting(dialog.Handle) ? null : ctx.Rules.FirstOrDefault(r => r.Matches(dialog));
                if (rule is { BringsToFront: true })
                {
                    ctx.RecordSeen(dialog); // still named by a TIMEOUT when SOLIDWORKS cannot be brought to the front
                    ToFront(ctx, dialog, rule, pid);
                    continue;
                }
                if (rule is null || rule.Button.Length == 0) // an empty Button only tolerates the dialog: never pressed
                {
                    ctx.RecordSeen(dialog);
                    continue;
                }
                lock (_answered)
                {
                    if (!_answered.Add(dialog.Handle)) continue; // already answered; give it time to close
                }
                try
                {
                    string pressed = Dialogs.Press(dialog, rule.Button);
                    ctx.RecordHandled(new HandledDialog(dialog, rule, pressed, DateTime.UtcNow));
                    _log.LogInformation("Watchdog answered dialog {Dialog} with '{Button}' during {Operation} ({Reason})",
                        dialog.Describe(), pressed, ctx.Name, rule.Reason);
                }
                catch (Exception ex)
                {
                    _log.LogWarning(ex, "Watchdog could not answer dialog {Dialog}", dialog.Describe());
                    ctx.RecordSeen(dialog);
                    ctx.RecordUnanswered(dialog.Handle); // so the call ends with DIALOG_BLOCKING, not at its time limit (S309)
                }
            }
        }
        catch (Exception ex)
        {
            _log.LogDebug(ex, "Dialog watchdog tick failed");
        }
        finally
        {
            Volatile.Write(ref _busy, 0);
        }
    }

    /// <summary>How often a <see cref="DialogRule.Front"/> rule tries again while SOLIDWORKS stays behind another window.</summary>
    public static readonly TimeSpan FrontRetry = TimeSpan.FromSeconds(1);

    /// <summary>
    /// S285: whether a <see cref="DialogRule.Front"/> rule brings SOLIDWORKS to the front now: not once a dialog of the
    /// call was answered (the question it waited to show), not while SOLIDWORKS is already in front, and at most once per
    /// <see cref="FrontRetry"/>.
    /// </summary>
    public static bool ShouldBringToFront(bool answeredOne, bool solidWorksInFront, DateTime? lastTryUtc, DateTime nowUtc) =>
        !answeredOne && !solidWorksInFront && (lastTryUtc is not { } last || nowUtc - last >= FrontRetry);

    private void ToFront(OperationContext ctx, DialogInfo dialog, DialogRule rule, int pid)
    {
        var now = DateTime.UtcNow;
        bool answered = ctx.HandledDialogs.Any(h => !h.Rule.BringsToFront);
        if (!ShouldBringToFront(answered, Dialogs.ProcessInFront(pid), ctx.LastFrontTryUtc, now)) return;
        ctx.LastFrontTryUtc = now;
        if (Dialogs.BringOwnerToFront(dialog, pid))
        {
            if (!ctx.HandledDialogs.Any(h => h.Rule == rule)) ctx.RecordHandled(new HandledDialog(dialog, rule, DialogRule.Front, now));
            _log.LogInformation("Watchdog brought SOLIDWORKS to the front for {Dialog} during {Operation} ({Reason})",
                dialog.Describe(), ctx.Name, rule.Reason);
        }
        else
        {
            _log.LogWarning("Watchdog could not bring SOLIDWORKS to the front for {Dialog} during {Operation}", dialog.Describe(), ctx.Name);
        }
    }

    public void Dispose() => _timer.Dispose();
}
