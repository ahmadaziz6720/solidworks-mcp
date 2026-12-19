using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Com;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>The STA dispatcher's queueing, BUSY, TIMEOUT, late-completion and cancellation rules (no COM involved).</summary>
public class DispatcherTests
{
    private static StaDispatcher New(TimeSpan? queueWait = null) =>
        new("test STA", mutexName: null) { MaxQueueWait = queueWait ?? TimeSpan.FromSeconds(5), DialogGrace = TimeSpan.FromSeconds(30) };

    /// <summary>
    /// Last, once the STA thread has written how a call ended that its caller gave up on (cancelled or timed out): that
    /// caller's exception does not wait for the record. For a call whose caller got its result the record is written
    /// first (S279), and a test reads <c>Last</c> at once.
    /// </summary>
    private static LastOperation Settled(StaDispatcher d)
    {
        SpinWait.SpinUntil(() => d.Last is { Status: not "running" }, TimeSpan.FromSeconds(2));
        return d.Last!;
    }

    [Fact]
    public async Task Runs_work_on_an_sta_thread_and_returns_the_result()
    {
        using var d = New();
        var apt = await d.InvokeAsync("probe", _ => Thread.CurrentThread.GetApartmentState(), TimeSpan.FromSeconds(5));
        Assert.Equal(ApartmentState.STA, apt);
        Assert.Equal("probe", d.Last!.Name); // S279: settled the moment the caller has its answer
        Assert.Equal("completed", d.Last.Status);
    }

    [Fact]
    public async Task Exceptions_propagate_and_are_recorded()
    {
        using var d = New();
        var ex = await Assert.ThrowsAsync<SwException>(() =>
            d.InvokeAsync<int>("bad", _ => throw new SwException(ErrorCodes.InvalidArgument, "nope"), TimeSpan.FromSeconds(5)));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.Equal("failed", d.Last!.Status); // S279: settled the moment the caller has its answer
    }

    [Fact]
    public async Task A_call_s_record_is_written_before_its_caller_gets_the_answer()
    {
        // S279: the result was handed back before the record, so a caller that read recentOps at once (the next
        // sw_status) could read a call that had failed as "running". The hook delays the write to make it certain.
        using var d = New();
        d.BeforeRecord = () => Thread.Sleep(300);
        string? seenAtOnce = null, seenRecent = null;
        await Assert.ThrowsAsync<SwException>(async () =>
        {
            try { await d.InvokeAsync<int>("bad", _ => throw new SwException(ErrorCodes.InvalidArgument, "nope"), TimeSpan.FromSeconds(5)); }
            finally { seenAtOnce = d.Last?.Status; seenRecent = d.Recent.LastOrDefault()?.Status; }
        });
        Assert.Equal("failed", seenAtOnce);
        Assert.Equal("failed", seenRecent);

        string? okAtOnce = null;
        await d.InvokeAsync("fine", _ => 1, TimeSpan.FromSeconds(5));
        okAtOnce = d.Last?.Status;
        Assert.Equal("completed", okAtOnce);
    }

    [Fact]
    public async Task A_call_that_cannot_start_is_dropped_with_BUSY_and_never_runs()
    {
        using var d = New(queueWait: TimeSpan.FromMilliseconds(300));
        var release = new ManualResetEventSlim();
        var blocker = d.InvokeAsync("blocker", _ => { release.Wait(); return 1; }, TimeSpan.FromSeconds(30));
        bool ran = false;
        var ex = await Assert.ThrowsAsync<SwException>(() => d.InvokeAsync("queued", _ => { ran = true; return 2; }, TimeSpan.FromSeconds(30)));
        Assert.Equal(ErrorCodes.Busy, ex.Code);
        Assert.Contains("blocker", ex.Message);
        release.Set();
        Assert.Equal(1, await blocker);
        await d.InvokeAsync("after", _ => 0, TimeSpan.FromSeconds(5));
        Assert.False(ran); // dropped work must never run later
    }

    [Fact]
    public async Task An_overrunning_call_times_out_and_its_outcome_is_recorded_later()
    {
        using var d = New();
        var release = new ManualResetEventSlim();
        var ex = await Assert.ThrowsAsync<SwException>(() =>
            d.InvokeAsync("slow", _ => { release.Wait(); return 1; }, TimeSpan.FromMilliseconds(300)));
        Assert.Equal(ErrorCodes.Timeout, ex.Code);
        Assert.Contains("may still complete", ex.Message);
        release.Set();
        await d.InvokeAsync("next", _ => 0, TimeSpan.FromSeconds(5)); // runs after 'slow' finished
        var late = Assert.Single(d.LateCompletions);
        Assert.Equal("slow", late.Name);
        Assert.True(late.Succeeded);
        Assert.Contains(d.Recent, r => r.Name == "slow" && r.Status.Contains("after the caller gave up"));
    }

    [Fact]
    public async Task Cancelling_a_queued_call_drops_it()
    {
        using var d = New();
        var release = new ManualResetEventSlim();
        var blocker = d.InvokeAsync("blocker", _ => { release.Wait(); return 1; }, TimeSpan.FromSeconds(30));
        using var cts = new CancellationTokenSource(200);
        bool ran = false;
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            d.InvokeAsync("cancelled", _ => { ran = true; return 2; }, TimeSpan.FromSeconds(30), null, cts.Token));
        release.Set();
        await blocker;
        await d.InvokeAsync("after", _ => 0, TimeSpan.FromSeconds(5));
        Assert.False(ran);
    }

    [Fact]
    public async Task Nested_calls_run_inline_without_deadlock()
    {
        using var d = New();
        int v = await d.InvokeAsync("outer", _ => d.InvokeAsync("inner", __ => 41, TimeSpan.FromSeconds(1)).Result + 1, TimeSpan.FromSeconds(5));
        Assert.Equal(42, v);
    }

    [Fact]
    public async Task A_read_waits_for_its_turn_past_the_write_wait_and_a_write_is_dropped_at_20_s()
    {
        // S177 (a): the defaults, 20 s for a write and 120 s for a read, behind a 25 s call.
        using var d = new StaDispatcher("test STA", mutexName: null)
            { DialogGrace = TimeSpan.FromSeconds(60), ReadOperations = new HashSet<string> { "face_list" } };
        var blocker = d.InvokeAsync("feature_extrude", _ => { Thread.Sleep(TimeSpan.FromSeconds(25)); return 1; }, TimeSpan.FromSeconds(60));
        var queued = DateTime.UtcNow;
        bool wrote = false;
        var read = d.InvokeAsync("face_list", _ => DateTime.UtcNow, TimeSpan.FromSeconds(60));
        var write = d.InvokeAsync("feature_fillet", _ => { wrote = true; return DateTime.UtcNow; }, TimeSpan.FromSeconds(60));
        var ex = await Assert.ThrowsAsync<SwException>(() => write);
        double busyAt = (DateTime.UtcNow - queued).TotalSeconds;
        Assert.Equal(ErrorCodes.Busy, ex.Code);
        Assert.InRange(busyAt, 19.5, 23);
        Assert.Contains("within 20 s", ex.Message);
        var readStarted = await read; // not BUSY: it ran once the blocker ended
        Assert.Equal(1, await blocker);
        Assert.InRange((readStarted - queued).TotalSeconds, 24, 30);
        Assert.False(wrote);
        Assert.Equal(TimeSpan.FromSeconds(120), d.QueueWaitFor("face_list"));
        Assert.Equal(TimeSpan.FromSeconds(20), d.QueueWaitFor("feature_fillet"));
    }

    [Fact]
    public void A_read_waits_at_least_the_write_wait()
    {
        using var d = new StaDispatcher("test STA", mutexName: null)
            { MaxQueueWait = TimeSpan.FromSeconds(200), ReadOperations = new HashSet<string> { "face_list" } };
        Assert.Equal(TimeSpan.FromSeconds(200), d.QueueWaitFor("face_list"));
        Assert.Equal(TimeSpan.FromSeconds(200), d.QueueWaitFor("feature_fillet"));
    }

    [Fact]
    public async Task BUSY_names_the_calls_queued_ahead_when_the_one_running_started_after_it()
    {
        // S177 (b): "running for 1 s" against 2 s waited, read alone, looks wrong; the calls ahead explain it.
        using var d = new StaDispatcher("test STA", mutexName: null)
        {
            MaxQueueWait = TimeSpan.FromSeconds(2), DialogGrace = TimeSpan.FromSeconds(30),
            ReadOperations = new HashSet<string> { "first", "second", "third" },
        };
        var releaseFirst = new ManualResetEventSlim();
        var releaseSecond = new ManualResetEventSlim();
        var first = d.InvokeAsync("first", _ => { releaseFirst.Wait(); return 1; }, TimeSpan.FromSeconds(30));
        var second = d.InvokeAsync("second", _ => { releaseSecond.Wait(); return 2; }, TimeSpan.FromSeconds(30));
        var third = d.InvokeAsync("third", _ => 3, TimeSpan.FromSeconds(30));
        var mine = d.InvokeAsync("mine", _ => 4, TimeSpan.FromSeconds(30));
        await Task.Delay(1000);
        releaseFirst.Set(); // 'second' starts after 'mine' was queued
        var ex = await Assert.ThrowsAsync<SwException>(() => mine);
        Assert.Equal(ErrorCodes.Busy, ex.Code);
        Assert.Matches(@"'second' \(running for \d+ s\)", ex.Message);
        Assert.Matches(@"'first' \(ran \d+ s\)", ex.Message);
        Assert.Contains("'third' (still queued)", ex.Message);
        releaseSecond.Set();
        Assert.Equal(1, await first);
        Assert.Equal(2, await second);
        Assert.Equal(3, await third);
    }

    [Fact]
    public async Task BUSY_behind_the_one_call_running_reads_as_before()
    {
        using var d = New(queueWait: TimeSpan.FromMilliseconds(300));
        var release = new ManualResetEventSlim();
        var blocker = d.InvokeAsync("blocker", _ => { release.Wait(); return 1; }, TimeSpan.FromSeconds(30));
        await Task.Delay(100);
        var ex = await Assert.ThrowsAsync<SwException>(() => d.InvokeAsync("queued", _ => 2, TimeSpan.FromSeconds(30)));
        Assert.Matches(@"^'queued' could not start within 0 s because 'blocker' \(running for \d+ s\) is still in progress\.$", ex.Message);
        release.Set();
        await blocker;
    }

    [Fact]
    public async Task Recent_keeps_the_last_ten()
    {
        using var d = New();
        for (int i = 0; i < 12; i++) await d.InvokeAsync($"op{i}", _ => i, TimeSpan.FromSeconds(5));
        Assert.Equal(10, d.Recent.Count);
        Assert.Equal("op11", d.Recent[^1].Name);
    }
    [Fact]
    public async Task A_call_past_its_limit_has_SOLIDWORKS_CPU_read_at_the_limit_and_its_time_from_the_clock()
    {
        // S236: sw_status read a call past its limit as running, 175 s then 194 s, while SOLIDWORKS used no CPU, and its
        // seconds seemed to move only when polled. The dispatcher reads SOLIDWORKS' CPU time at the limit, not at a poll,
        // and the snapshot's seconds are the clock's.
        using var d = New();
        int probes = 0;
        d.CpuProbe = () => { Interlocked.Increment(ref probes); return new CpuSample(4242, TimeSpan.FromSeconds(5)); };
        var release = new ManualResetEventSlim();
        try
        {
            var ex = await Assert.ThrowsAsync<SwException>(() => d.InvokeAsync("hangs", _ => { release.Wait(); return 1; }, TimeSpan.FromMilliseconds(300)));
            Assert.Equal(ErrorCodes.Timeout, ex.Code);
            var caught = DateTime.UtcNow;
            Assert.Equal(1, probes);
            await Task.Delay(400);
            var cur = d.Current!;
            Assert.Equal("hangs", cur.Name);
            Assert.Equal(0.3, cur.LimitS!.Value, 3);
            Assert.True(cur.CpuSampledUtc <= caught, $"sampled {cur.CpuSampledUtc:O}, the TIMEOUT caught {caught:O}");
            Assert.Equal(new CpuSample(4242, TimeSpan.FromSeconds(5)), cur.CpuAtSample);
            Assert.True(cur.ElapsedS >= 0.7, $"{cur.ElapsedS} s: not the clock's");
            await Task.Delay(300);
            Assert.True(d.Current!.ElapsedS >= cur.ElapsedS + 0.25, "the seconds moved less than the clock");
            Assert.Equal(1, probes); // read once, not at every poll
        }
        finally { release.Set(); }
    }

    [Fact]
    public async Task A_call_within_its_limit_has_no_CPU_read()
    {
        using var d = New();
        int probes = 0;
        d.CpuProbe = () => { Interlocked.Increment(ref probes); return new CpuSample(1, TimeSpan.Zero); };
        var release = new ManualResetEventSlim();
        var call = d.InvokeAsync("busy", _ => { release.Wait(); return 1; }, TimeSpan.FromSeconds(30));
        SpinWait.SpinUntil(() => d.Current is not null, TimeSpan.FromSeconds(2));
        var cur = d.Current!;
        Assert.Equal(30, cur.LimitS ?? 30, 3);
        Assert.Null(cur.CpuSampledUtc);
        release.Set();
        Assert.Equal(1, await call);
        Assert.Equal(0, probes);
    }

    /// <summary>Holds the named cross-process lock on a thread of its own (a mutex belongs to the thread that took it).</summary>
    private static (Thread Holder, ManualResetEventSlim Release) HoldLock(string name)
    {
        var held = new ManualResetEventSlim();
        var release = new ManualResetEventSlim();
        var holder = new Thread(() =>
        {
            using var m = new Mutex(false, name);
            m.WaitOne();
            held.Set();
            release.Wait();
            m.ReleaseMutex();
        }) { IsBackground = true };
        holder.Start();
        Assert.True(held.Wait(TimeSpan.FromSeconds(5)));
        return (holder, release);
    }

    [Fact]
    public async Task A_call_whose_caller_gave_up_while_it_waited_for_the_lock_never_runs()
    {
        // S188 (a): sw_connect {launch:true} cancelled by its caller still started SOLIDWORKS, recentOps "completed (after
        // the caller gave up)". A started call waits for the cross-process lock before its work runs; a cancel then must
        // keep the work from running at all, as a call dropped from the queue never runs.
        string name = @"Local\swmcp-test-" + Guid.NewGuid().ToString("N");
        var (holder, release) = HoldLock(name);
        using var d = new StaDispatcher("test STA", mutexName: name)
            { MaxQueueWait = TimeSpan.FromSeconds(10), DialogGrace = TimeSpan.FromSeconds(30) };
        using var cts = new CancellationTokenSource();
        bool ran = false;
        var call = d.InvokeAsync("sw_connect", _ => { ran = true; return 1; }, TimeSpan.FromSeconds(30), null, cts.Token);
        Assert.True(SpinWait.SpinUntil(() => d.Current is not null, TimeSpan.FromSeconds(2)), "the call did not start");
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
        release.Set();
        holder.Join(TimeSpan.FromSeconds(5));
        var last = Settled(d);
        Assert.False(ran, $"the work ran for a caller that was gone; recentOps read '{last.Status}'");
        Assert.Equal("failed (after the caller gave up)", last.Status);
        Assert.Contains("its caller gave up", last.Error);
        Assert.Equal(2, await d.InvokeAsync("next", _ => 2, TimeSpan.FromSeconds(5))); // a caller still there is served
    }

    [Fact]
    public async Task A_running_call_reads_that_its_caller_gave_up()
    {
        // S188 (a): sw_connect reads it just before it would start SOLIDWORKS, and then starts nothing.
        using var d = New();
        using var cts = new CancellationTokenSource();
        var started = new ManualResetEventSlim();
        var cancelled = new ManualResetEventSlim();
        bool? before = null, after = null;
        var call = d.InvokeAsync("sw_connect", op =>
        {
            before = op.CallerGone;
            started.Set();
            cancelled.Wait();
            after = op.CallerGone;
            return 1;
        }, TimeSpan.FromSeconds(30), null, cts.Token);
        Assert.True(started.Wait(TimeSpan.FromSeconds(5)));
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call); // the caller is gone while the work waits
        cancelled.Set();
        Settled(d);
        Assert.False(before);
        Assert.True(after);
        Assert.False(await d.InvokeAsync("no token", op => op.CallerGone, TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public async Task A_call_its_caller_gave_up_on_names_what_it_left_and_one_read_in_time_does_not()
    {
        // S188 (b): a doc_open that completed after its caller gave up read only "completed (after the caller gave up)",
        // while doc_list showed no document from it; recentOps now says what the call left, as its tool words it.
        using var d = New();
        var release = new ManualResetEventSlim();
        var ex = await Assert.ThrowsAsync<SwException>(() =>
            d.InvokeAsync("doc_open", op => { release.Wait(); op.Outcome = "opened D4 'block' (part)"; return 1; }, TimeSpan.FromMilliseconds(300)));
        Assert.Equal(ErrorCodes.Timeout, ex.Code);
        release.Set();
        await d.InvokeAsync("doc_open", op => { op.Outcome = "opened D5 'other' (part)"; return 2; }, TimeSpan.FromSeconds(5));
        var late = d.Recent[^2];
        Assert.Equal("completed (after the caller gave up)", late.Status);
        Assert.Equal("opened D4 'block' (part)", late.Outcome);
        Assert.Equal("opened D4 'block' (part)", Assert.Single(d.LateCompletions).Outcome);
        Assert.Null(d.Recent[^1].Outcome); // its caller read the result
    }

    [Fact]
    public void Doc_open_s_outcome_names_the_document_or_says_none_is_open()
    {
        Assert.Equal("opened D4 'block' (part); it is the target", Core.Services.OpenOutcome.Describe("D4", "block", "part", false, true, []));
        Assert.Equal("D2 'a' (part) was already open; it is the target", Core.Services.OpenOutcome.Describe("D2", "a", "part", true, true, []));
        Assert.Equal("no document is open from it: D4 'block' was no longer open when it ended",
            Core.Services.OpenOutcome.Describe("D4", "block", "part", false, false, []));
        Assert.Equal("no document is open from it", Core.Services.OpenOutcome.Describe(null, null, null, false, false, []));
        Assert.Equal("it failed and left open D6 'Part2' (part)", Core.Services.OpenOutcome.Describe(null, null, null, false, false, ["D6 'Part2' (part)"]));
        Assert.StartsWith("it failed; which documents it left open could not be read", Core.Services.OpenOutcome.Describe(null, null, null, false, false, null));
    }
}
