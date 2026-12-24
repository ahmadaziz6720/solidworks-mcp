using System.Collections.Concurrent;
using System.Text;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Com;

/// <summary>
/// Per-operation state shared between the STA thread (the running tool) and the dialog watchdog thread:
/// the dialog rules the tool expects, the dialogs that were auto-handled, and warnings for the result.
/// </summary>
internal sealed class OperationContext
{
    private readonly ConcurrentQueue<HandledDialog> _handled = new();
    private readonly ConcurrentDictionary<IntPtr, DialogInfo> _seen = new();
    private readonly ConcurrentQueue<string> _warnings = new();
    private readonly ConcurrentDictionary<IntPtr, byte> _preExisting = new();

    /// <summary>Dialogs already visible when the operation started: never auto-answered (they aren't ours).</summary>
    public void MarkPreExisting(IEnumerable<DialogInfo> dialogs)
    {
        foreach (var d in dialogs) _preExisting[d.Handle] = 0;
    }

    public bool IsPreExisting(IntPtr handle) => _preExisting.ContainsKey(handle);

    public OperationContext(string name, IReadOnlyList<DialogRule>? rules)
    {
        Name = name;
        Rules = rules ?? [];
    }

    public string Name { get; }
    public IReadOnlyList<DialogRule> Rules { get; }
    public DateTime StartedUtc { get; set; } = DateTime.UtcNow;

    /// <summary>The caller's cancellation (the client's request): none for a call made with no token.</summary>
    public CancellationToken CallerToken { get; init; }

    /// <summary>
    /// True once the caller cancelled the call (S188 a): the dispatcher then runs no work it has not started, and
    /// sw_connect starts no SOLIDWORKS.
    /// </summary>
    public bool CallerGone => CallerToken.IsCancellationRequested;

    /// <summary>
    /// What the call left, in a few words, set by its work (S188 b: doc_open names the document it opened, or says none
    /// is open from it). recentOps and lateCompletions show it for a call its caller gave up on, who never read its result.
    /// </summary>
    public string? Outcome { get; set; }

    /// <summary>When a <see cref="DialogRule.Front"/> rule last tried to bring SOLIDWORKS to the front (S285); watchdog only.</summary>
    public DateTime? LastFrontTryUtc { get; set; }

    /// <summary>Dialogs the watchdog answered automatically during this operation (in order).</summary>
    public IReadOnlyList<HandledDialog> HandledDialogs => _handled.ToArray();

    /// <summary>Dialogs the watchdog saw but left alone (not covered by a rule).</summary>
    public IReadOnlyCollection<DialogInfo> SeenDialogs => _seen.Values.ToArray();

    public IReadOnlyList<string> Warnings => _warnings.ToArray();

    public void AddWarning(string warning) => _warnings.Enqueue(warning);

    /// <summary>Drops the warnings after the first <paramref name="count"/>: those of a try that was undone and is made once more (S337).</summary>
    public void KeepWarnings(int count)
    {
        var all = _warnings.ToArray();
        _warnings.Clear();
        foreach (var w in all.Take(count)) _warnings.Enqueue(w);
    }

    internal void RecordHandled(HandledDialog handled) => _handled.Enqueue(handled);

    internal void RecordSeen(DialogInfo dialog) => _seen[dialog.Handle] = dialog;

    private readonly ConcurrentDictionary<IntPtr, byte> _unanswered = new();

    /// <summary>S309: a dialog a rule covers whose answer could not be given, so it waits for the user as any other.</summary>
    internal void RecordUnanswered(IntPtr handle) => _unanswered[handle] = 0;

    /// <summary>True for a dialog this operation answers, or tolerates, by itself.</summary>
    public bool Covers(DialogInfo dialog) => !_unanswered.ContainsKey(dialog.Handle) && Rules.Any(r => r.Matches(dialog));

    /// <summary>The first handled dialog whose rule is flagged <see cref="DialogRule.IsError"/>, if any.</summary>
    public HandledDialog? FirstErrorDialog => _handled.FirstOrDefault(h => h.Rule.IsError);

    public string DescribeSeenDialogs()
    {
        // S240: a window with no title and no button is no dialog (a placeholder SOLIDWORKS keeps), so it is not named.
        var seen = Dialogs.Named(SeenDialogs);
        if (seen.Count == 0) return "";
        var sb = new StringBuilder(" Dialogs seen: ");
        foreach (var d in seen) sb.Append(d.Describe()).Append("; ");
        return sb.ToString().TrimEnd(' ', ';') + ".";
    }
}
