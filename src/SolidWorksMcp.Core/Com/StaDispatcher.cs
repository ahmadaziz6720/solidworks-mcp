using System.Collections.Concurrent;
using System.Diagnostics;
using SolidWorksMcp.Core.Win32;

namespace SolidWorksMcp.Core.Com;

/// <summary>
/// Snapshot of the operation the STA thread is running. <see cref="ElapsedS"/> is the clock's, now against its start.
/// Past its limit (<see cref="LimitS"/>, S236): SOLIDWORKS' CPU time read once, at the limit when its caller was waiting
/// for it, else at the first read after it (<see cref="CpuSampledUtc"/>).
/// </summary>
public sealed record OperationSnapshot(string Name, DateTime StartedUtc, double ElapsedS, int QueueLength,
    double? LimitS = null, DateTime? CpuSampledUtc = null, CpuSample? CpuAtSample = null);

/// <summary>SOLIDWORKS' CPU time, all its threads, read at one moment, with the process it was read from (S236).</summary>
public sealed record CpuSample(int Pid, TimeSpan Cpu);

/// <summary>
/// An operation that timed out for its caller but kept running and finished later; <paramref name="Outcome"/> what it
/// left, when its tool says (S188 b).
/// </summary>
public sealed record LateCompletion(string Name, DateTime FinishedUtc, double DurationS, bool Succeeded, string? Error, string? Outcome = null);

/// <summary>
/// The most recent operation and how it ended (sw_status shows it, e.g. after a TIMEOUT); <paramref name="Outcome"/> what
/// a call its caller gave up on left, when its tool says (S188 b).
/// </summary>
public sealed record LastOperation(string Name, DateTime StartedUtc, double? DurationS, string Status, string? Error, string? Outcome = null);

/// <summary>
/// Runs every SolidWorks COM call on one dedicated STA thread (SolidWorks objects are apartment-bound, and an
/// out-of-process STA server is happiest with a single caller). Calls are queued, timed, and reported:
/// <list type="bullet">
/// <item>A call that can't start within its queue wait (another call is running, or another solidworks-mcp process
/// holds the SolidWorks lock) is dropped and fails with <c>BUSY</c>, so it can never run later by surprise.</item>
/// <item>A call that started but didn't finish in time fails with <c>TIMEOUT</c>; it keeps running (COM calls can't be
/// aborted) and its eventual outcome is recorded in <see cref="LateCompletions"/> and <see cref="Last"/>.</item>
/// <item>A call its caller cancelled before its work ran (while it waited for the lock below) never runs.</item>
/// </list>
/// Each operation holds the machine-wide mutex <c>Local\solidworks-mcp-com</c>, so several server processes (several
/// Claude sessions, or the tests) never interleave their calls into one SOLIDWORKS.
/// </summary>
public sealed class StaDispatcher : IDisposable
{
    public const string MutexName = @"Local\solidworks-mcp-com";

    private readonly BlockingCollection<WorkItem> _queue = new();
    private readonly Thread _thread;
    private readonly ConcurrentQueue<LateCompletion> _late = new();
    private volatile WorkItem? _current;
    private volatile LastOperation? _last;
    private int _threadId;
    private Mutex? _mutex;

    private readonly string? _mutexName;

    /// <param name="mutexName">Cross-process lock name (null = none; tests use their own).</param>
    public StaDispatcher(string threadName = "SolidWorks STA", string? mutexName = MutexName)
    {
        _mutexName = mutexName;
        var ready = new ManualResetEventSlim();
        _thread = new Thread(() => Run(ready)) { IsBackground = true, Name = threadName };
        _thread.SetApartmentState(ApartmentState.STA);
        _thread.Start();
        ready.Wait();
    }

    /// <summary>Longest time a call waits for its turn before failing with BUSY (SWMCP_QUEUE_WAIT_S, default 20 s).</summary>
    public TimeSpan MaxQueueWait { get; set; } = TimeSpan.FromSeconds(20);

    /// <summary>
    /// Longest time a call of a <see cref="ReadOperations"/> tool waits for its turn (default 120 s, never less than
    /// <see cref="MaxQueueWait"/>), S177: a read sent beside another call waits for it instead of being dropped. A write
    /// keeps <see cref="MaxQueueWait"/>, as the state it was sent against may change behind it.
    /// </summary>
    public TimeSpan ReadQueueWait { get; set; } = TimeSpan.FromSeconds(120);

    /// <summary>The operations (tool names) that only read, so wait <see cref="ReadQueueWait"/> (set by the server).</summary>
    public IReadOnlySet<string> ReadOperations { get; set; } = new HashSet<string>();

    /// <summary>How long a call named <paramref name="name"/> waits for its turn before BUSY.</summary>
    public TimeSpan QueueWaitFor(string name) =>
        ReadOperations.Contains(name) ? Max(ReadQueueWait, MaxQueueWait) : MaxQueueWait;

    /// <summary>The operation currently executing on the STA thread, or null when idle.</summary>
    public OperationSnapshot? Current
    {
        get
        {
            var c = _current;
            if (c is null || c.StartedUtc is null) return null;
            var now = DateTime.UtcNow;
            var limit = c.Limit;
            if (limit is { } l && now >= c.StartedUtc.Value + l) c.SampleCpu(CpuProbe);
            var (at, cpu) = c.Cpu;
            return new OperationSnapshot(c.Name, c.StartedUtc.Value, (now - c.StartedUtc.Value).TotalSeconds,
                _queue.Count, limit?.TotalSeconds, at, cpu);
        }
    }

    /// <summary>Reads SOLIDWORKS' CPU time (set by the session; null when it can't be read), S236.</summary>
    internal Func<CpuSample?>? CpuProbe { get; set; }

    /// <summary>The <see cref="OperationContext"/> of the running operation (null when idle).</summary>
    internal OperationContext? CurrentContext => _current?.Context;

    public int QueueLength => _queue.Count;

    public bool IsDispatcherThread => Environment.CurrentManagedThreadId == _threadId;

    /// <summary>Operations that timed out for their caller and finished afterwards (most recent last, max 20 kept).</summary>
    public IReadOnlyList<LateCompletion> LateCompletions => _late.ToArray();

    /// <summary>The last operation that started (running, completed or failed).</summary>
    public LastOperation? Last => _last;

    /// <summary>The last 10 operations (oldest first), for sw_status.recentOps.</summary>
    public IReadOnlyList<LastOperation> Recent
    {
        get { lock (_recent) return _recent.ToArray(); }
    }

    private readonly Queue<LastOperation> _recent = new();

    /// <summary>
    /// How long an unexpected modal dialog may stay up during an operation before the caller gets DIALOG_BLOCKING
    /// (instead of waiting for the full timeout). The operation itself keeps running, like after a timeout.
    /// </summary>
    public TimeSpan DialogGrace { get; set; } = TimeSpan.FromSeconds(2.5);

    /// <summary>
    /// Runs on the STA thread after each operation and the release of its COM objects, before the cross-process lock is
    /// given back (set by the session). Must not throw.
    /// </summary>
    internal Action? OperationEnded { get; set; }

    /// <summary>Test hook (S279): runs on the STA thread just before a call's record is written; a test delays it.</summary>
    internal Action? BeforeRecord { get; set; }

    /// <summary>Returns the unexpected modal dialogs currently blocking the running operation (set by the session).</summary>
    internal Func<OperationContext, IReadOnlyList<DialogInfo>>? BlockingDialogProbe { get; set; }

    /// <summary>
    /// Queue <paramref name="work"/> on the STA thread. It must start within <paramref name="queueWait"/> (default
    /// <see cref="QueueWaitFor"/>; else BUSY) and finish within <paramref name="timeout"/> of starting (else TIMEOUT).
    /// Re-entrant: when called on the STA thread itself the work runs inline.
    /// </summary>
    internal Task<T> InvokeAsync<T>(string name, Func<OperationContext, T> work, TimeSpan timeout,
        IReadOnlyList<DialogRule>? dialogRules = null, CancellationToken cancellationToken = default, TimeSpan? queueWait = null)
    {
        if (IsDispatcherThread)
        {
            // Nested call from inside an operation: run inline with the outer context (no new deadline).
            var outer = _current?.Context ?? new OperationContext(name, dialogRules);
            try { return Task.FromResult(work(outer)); }
            catch (Exception ex) { return Task.FromException<T>(ex); }
        }
        if (_queue.IsAddingCompleted) throw new ObjectDisposedException(nameof(StaDispatcher));

        var startBy = DateTime.UtcNow + (queueWait ?? QueueWaitFor(name));
        var item = new WorkItem<T>(name, work, new OperationContext(name, dialogRules) { CallerToken = cancellationToken }, startBy);
        lock (_enqueueGate)
        {
            // S177 (b): the calls ahead of this one, for its BUSY message. The queue is read before the running call,
            // so a call taken off the queue in between is in one of the two.
            var queued = _queue.Where(q => q.State != WorkItem.Dropped).ToArray(); // a dropped call stays until taken off
            var running = _current;
            var ahead = new List<WorkItem>(queued.Length + 1);
            if (running is not null && !queued.Contains(running)) ahead.Add(running);
            ahead.AddRange(queued);
            item.Ahead = ahead;
            _queue.Add(item, CancellationToken.None);
        }
        return AwaitWithDeadline(item, timeout, startBy, cancellationToken);
    }

    private readonly object _enqueueGate = new();

    /// <summary>
    /// What a BUSY message adds when its two times would disagree (S177 b): the calls that were ahead of
    /// <paramref name="item"/> when it was queued, with what became of each, when the one running now started after it
    /// was queued or more than one was ahead. Empty otherwise.
    /// </summary>
    private static string DescribeAhead(WorkItem item, OperationSnapshot? running)
    {
        var ahead = item.Ahead;
        if (ahead is null || ahead.Count == 0) return "";
        if (ahead.Count == 1 && (running is null || running.StartedUtc <= item.EnqueuedUtc)) return "";
        var parts = ahead.Select(a => a.State switch
        {
            WorkItem.Finished when a.StartedUtc is { } s && a.FinishedUtc is { } f => $"'{a.Name}' (ran {(f - s).TotalSeconds:0} s)",
            WorkItem.Running => $"'{a.Name}' (running)",
            WorkItem.Queued => $"'{a.Name}' (still queued)",
            WorkItem.Dropped => $"'{a.Name}' (dropped)",
            _ => $"'{a.Name}'",
        });
        return $"; the calls ahead of it when it was queued: {string.Join(", ", parts)}";
    }

    private async Task<T> AwaitWithDeadline<T>(WorkItem<T> item, TimeSpan timeout, DateTime startBy, CancellationToken ct)
    {
        // Phase 1: wait for the item to start (or to finish quickly).
        using (var cts = CancellationTokenSource.CreateLinkedTokenSource(ct))
        {
            var wait = Max(startBy - DateTime.UtcNow, TimeSpan.Zero);
            await Task.WhenAny(item.Started, item.Task, Task.Delay(wait, cts.Token)).ConfigureAwait(false);
            cts.Cancel();
        }
        if (!item.Started.IsCompleted && item.TryCancelQueued())
        {
            var cur = Current;
            string ahead = DescribeAhead(item, cur);
            item.Ahead = null;
            if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
            string running = cur is null ? "another operation" : $"'{cur.Name}' (running for {cur.ElapsedS:0} s)";
            throw new SwException(ErrorCodes.Busy,
                $"'{item.Name}' could not start within {(startBy - item.EnqueuedUtc).TotalSeconds:0} s because {running} is still in progress{ahead}.",
                "The request was dropped and will not run. Call sw_status / dialog_list (a dialog may be blocking SOLIDWORKS), then retry.");
        }

        // Phase 2: wait for completion until start + timeout, checking for an unexpected modal dialog meanwhile.
        var deadline = (item.StartedUtc ?? DateTime.UtcNow) + timeout;
        item.Limit = timeout;
        DateTime? blockedSince = null;
        IReadOnlyList<DialogInfo> blocking = [];
        while (true)
        {
            var wait = Min(Max(deadline - DateTime.UtcNow, TimeSpan.Zero), TimeSpan.FromMilliseconds(500));
            using (var cts = CancellationTokenSource.CreateLinkedTokenSource(ct))
            {
                var finished = await Task.WhenAny(item.Task, Task.Delay(wait, cts.Token)).ConfigureAwait(false);
                cts.Cancel();
                if (finished == item.Task) return await item.Task.ConfigureAwait(false);
            }
            if (ct.IsCancellationRequested || DateTime.UtcNow >= deadline) break;
            blocking = BlockingDialogProbe?.Invoke(item.Context) ?? [];
            if (blocking.Count == 0) { blockedSince = null; continue; }
            blockedSince ??= DateTime.UtcNow;
            if (DateTime.UtcNow - blockedSince.Value >= DialogGrace) break;
        }

        // S236: at the limit, SOLIDWORKS' CPU time, so sw_status can tell a call that computes from one that hangs.
        if (DateTime.UtcNow >= deadline) item.SampleCpu(CpuProbe);
        // Started but not finished: abandon (it keeps running) and report its eventual outcome as a late completion.
        if (!item.TryAbandon(RecordLate)) return await item.Task.ConfigureAwait(false); // finished in the meantime
        if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
        double elapsed = item.StartedUtc is null ? 0 : (DateTime.UtcNow - item.StartedUtc.Value).TotalSeconds;
        if (blocking.Count > 0 && DateTime.UtcNow < deadline)
            throw new SwException(ErrorCodes.DialogBlocking,
                $"'{item.Name}' is waiting on a SOLIDWORKS dialog: {string.Join("; ", blocking.Select(d => $"{d.HandleHex} {d.Describe()}"))}. " +
                "The command is still pending inside SOLIDWORKS and will continue once the dialog is answered.",
                "Tell the user what the dialog asks. Answer it with dialog_respond (handle) only if the answer is clearly safe " +
                "(e.g. OK on an error message); then check sw_status (recentOps) and the model before continuing.");
        throw new SwException(ErrorCodes.Timeout,
            $"'{item.Name}' has been running for {elapsed:0} s and exceeded its {timeout.TotalSeconds:0} s limit. " +
            "SOLIDWORKS is still executing it and it may still complete — do not simply retry." +
            item.Context.DescribeSeenDialogs(),
            "Check dialog_list for a blocking dialog (ask the user before answering one), then sw_status (lastOperation) and the model state before doing anything else.");
    }

    private static TimeSpan Max(TimeSpan a, TimeSpan b) => a > b ? a : b;
    private static TimeSpan Min(TimeSpan a, TimeSpan b) => a < b ? a : b;

    private void RecordLate(LateCompletion late)
    {
        _late.Enqueue(late);
        while (_late.Count > 20 && _late.TryDequeue(out _)) { }
    }

    private void Run(ManualResetEventSlim ready)
    {
        _threadId = Environment.CurrentManagedThreadId;
        try { OleMessageFilter.Register(); }
        catch (Exception ex) { Trace.TraceWarning($"OLE message filter not registered: {ex.Message}"); }
        try { if (_mutexName is not null) _mutex = new Mutex(false, _mutexName); }
        catch (Exception ex) { Trace.TraceWarning($"Cross-process lock unavailable: {ex.Message}"); }
        ready.Set();

        foreach (var item in _queue.GetConsumingEnumerable())
        {
            if (!item.TryStart()) continue; // dropped while queued
            _current = item;
            _last = new LastOperation(item.Name, item.StartedUtc!.Value, null, "running", null);
            bool locked = false;
            var started = DateTime.UtcNow;
            OleMessageFilter.ShouldStop = () => item.Abandoned;
            try
            {
                locked = AcquireLock(item);
                // S188 (a): a caller that cancelled while the call waited for the lock gets nothing run for it, as a call
                // dropped from the queue never runs (a cancelled sw_connect {launch:true} still started SOLIDWORKS).
                if (locked && item.Context.CallerGone)
                    item.Fail(new OperationCanceledException("Not run: its caller gave up while it waited for its turn."));
                else if (locked) item.Execute();
            }
            finally
            {
                OleMessageFilter.ShouldStop = null;
                _current = null;
                // S279: the call's record is written before its caller gets the answer, so what the caller reads next
                // (sw_status, recentOps) is settled, never a finished call as "running". The cleanup below follows, as
                // the answer used to, so the caller does not wait for it.
                try
                {
                    BeforeRecord?.Invoke();
                    string status = (item.Succeeded ? "completed" : "failed") + (item.Abandoned ? " (after the caller gave up)" : "");
                    _last = new LastOperation(item.Name, item.StartedUtc!.Value,
                        Math.Round((DateTime.UtcNow - item.StartedUtc!.Value).TotalSeconds, 2), status, item.Error,
                        item.Abandoned ? item.Context.Outcome : null);
                    lock (_recent)
                    {
                        _recent.Enqueue(_last);
                        while (_recent.Count > 10) _recent.Dequeue();
                    }
                }
                finally { item.Complete(); }
                // Release the transient RCWs (faces, edges, features…) the operation created, so SOLIDWORKS can free
                // the API objects they pin. Cheap for small heaps; only after operations that did real work.
                if (DateTime.UtcNow - started > TimeSpan.FromMilliseconds(100))
                    ReleaseUnused();
                if (locked)
                {
                    OperationEnded?.Invoke();
                    _mutex?.ReleaseMutex();
                }
            }
        }
        OleMessageFilter.Revoke();
        _mutex?.Dispose();
    }

    /// <summary>
    /// STA thread only: releases the COM objects no managed code holds any more, those an earlier call left included. Called
    /// before a delete too: a dimension's object released after its dimension is deleted makes SOLIDWORKS free what its undo
    /// brings back, and that undo, the user's Ctrl+Z too, ends SOLIDWORKS (S304, live on 2023 SP3).
    /// </summary>
    internal static void ReleaseUnused()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Takes the machine-wide SolidWorks lock, waiting at most until the item's start deadline.</summary>
    private bool AcquireLock(WorkItem item)
    {
        if (_mutex is null) return true;
        var wait = Max(item.StartBy - DateTime.UtcNow, TimeSpan.FromMilliseconds(50));
        try
        {
            if (_mutex.WaitOne(wait)) return true;
        }
        catch (AbandonedMutexException)
        {
            return true; // a process died holding it: we own it now
        }
        item.Fail(new SwException(ErrorCodes.Busy,
            "Another solidworks-mcp process (another Claude session, or the test suite) is using SOLIDWORKS right now.",
            "Retry in a moment. Running two agents against one SOLIDWORKS at the same time is not recommended."));
        return false;
    }

    public void Dispose()
    {
        _queue.CompleteAdding();
        if (!IsDispatcherThread) _thread.Join(TimeSpan.FromSeconds(5));
    }

    private abstract class WorkItem
    {
        private readonly object _gate = new();
        private readonly TaskCompletionSource _started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public const int Queued = 0, Running = 1, Finished = 2, Dropped = 3;
        private int _state; // Queued, Running, Finished, Dropped
        private Action<LateCompletion>? _onLate;

        public int State => Volatile.Read(ref _state);
        public DateTime? FinishedUtc { get; private set; }

        /// <summary>The calls ahead of this one when it was queued (S177 b); let go once it starts, so none chain up.</summary>
        public volatile IReadOnlyList<WorkItem>? Ahead;

        protected WorkItem(string name, OperationContext context, DateTime startBy)
        {
            Name = name;
            Context = context;
            StartBy = startBy;
        }

        public string Name { get; }
        public OperationContext Context { get; }
        public DateTime EnqueuedUtc { get; } = DateTime.UtcNow;
        public DateTime StartBy { get; }
        public DateTime? StartedUtc { get; private set; }
        public Task Started => _started.Task;
        public bool Succeeded { get; protected set; }
        public string? Error { get; protected set; }

        public bool TryStart()
        {
            if (Interlocked.CompareExchange(ref _state, 1, 0) != 0) return false;
            Ahead = null;
            StartedUtc = DateTime.UtcNow;
            Context.StartedUtc = StartedUtc.Value;
            _started.TrySetResult();
            return true;
        }

        public bool TryCancelQueued() => Interlocked.CompareExchange(ref _state, 3, 0) == 0;

        private long _limitTicks; // 0: none yet
        private (DateTime? At, CpuSample? Sample) _cpu;

        /// <summary>The call's time limit, set when its caller starts waiting for it to finish (S236).</summary>
        public TimeSpan? Limit
        {
            get { long t = Interlocked.Read(ref _limitTicks); return t == 0 ? null : TimeSpan.FromTicks(t); }
            set => Interlocked.Exchange(ref _limitTicks, value?.Ticks ?? 0);
        }

        /// <summary>SOLIDWORKS' CPU time read past the limit, and when (S236).</summary>
        public (DateTime? At, CpuSample? Sample) Cpu
        {
            get { lock (_gate) return _cpu; }
        }

        /// <summary>Reads SOLIDWORKS' CPU time once (the first read that gets one stays).</summary>
        public void SampleCpu(Func<CpuSample?>? probe)
        {
            lock (_gate) if (_cpu.At is not null) return;
            CpuSample? s;
            try { s = probe?.Invoke(); }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or System.ComponentModel.Win32Exception) { s = null; }
            if (s is null) return;
            var at = DateTime.UtcNow;
            lock (_gate) if (_cpu.At is null) _cpu = (at, s);
        }

        /// <summary>Marks a running item as abandoned by its caller; false if it already finished.</summary>
        public bool TryAbandon(Action<LateCompletion> onLate)
        {
            lock (_gate)
            {
                if (_state == 2) return false;
                _onLate = onLate;
                return true;
            }
        }

        public bool Abandoned
        {
            get { lock (_gate) return _onLate is not null; }
        }

        protected void Finish(bool ok, string? error)
        {
            Succeeded = ok;
            Error = error;
            Action<LateCompletion>? cb;
            FinishedUtc = DateTime.UtcNow;
            lock (_gate)
            {
                _state = 2;
                cb = _onLate;
            }
            if (cb is not null && StartedUtc is not null)
                cb(new LateCompletion(Name, DateTime.UtcNow, (DateTime.UtcNow - StartedUtc.Value).TotalSeconds, ok, error, Context.Outcome));
        }

        public abstract void Execute();
        public abstract void Fail(Exception ex);

        /// <summary>Hands the outcome to the caller's task; the dispatcher calls it after the call's record is written (S279).</summary>
        public abstract void Complete();
    }

    private sealed class WorkItem<T> : WorkItem
    {
        private readonly Func<OperationContext, T> _work;
        private readonly TaskCompletionSource<T> _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public WorkItem(string name, Func<OperationContext, T> work, OperationContext context, DateTime startBy)
            : base(name, context, startBy) => _work = work;

        public Task<T> Task => _tcs.Task;

        // The outcome is kept here and given to _tcs by Complete(), after the dispatcher has recorded the call (S279).
        private T? _result;
        private Exception? _exception;

        public override void Execute()
        {
            try
            {
                _result = _work(Context);
                Finish(true, null);
            }
            catch (Exception ex)
            {
                Fail(ex);
            }
        }

        public override void Fail(Exception ex)
        {
            _exception = ex;
            Finish(false, ex is SwException sw ? sw.ToAgentText() : ex.Message);
        }

        public override void Complete()
        {
            if (State != Finished) _exception ??= new InvalidOperationException("The call ended without an outcome.");
            if (_exception is not null) _tcs.TrySetException(_exception);
            else _tcs.TrySetResult(_result!);
        }
    }
}
