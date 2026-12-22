using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>M0 tools against a live SOLIDWORKS, with analytic oracles (DESIGN §6.3).</summary>
public class M0LiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double V = 1e-3; // mm³ tolerance for planar oracles

    /// <summary>A 100 (x) × 20 (y) × 60 (z) block on the top plane, centred on the origin in x and z.</summary>
    private async Task<string> BlockAsync(string name)
    {
        string doc = await NewPartAsync(name);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(120000, r.Verified.VolumeDeltaMm3, V);
        return doc;
    }

    [Fact]
    public async Task Connect_reports_the_revision()
    {
        var st = await new SessionService(S).StatusAsync();
        Assert.True(st.Attached);
        // sw2023 only (S60 d): this fork is tested on SOLIDWORKS 2023, revision 31.x, so sw_connect warns of no untested revision.
        Assert.StartsWith("31.", st.Revision);
        var c = await new SessionService(S).ConnectAsync(false);
        Assert.Null(c.Warnings);
    }

    [Fact]
    public async Task Connect_says_whether_it_found_the_same_SOLIDWORKS_process_as_before()
    {
        // S60 (c): a session that asked the user to restart SOLIDWORKS could not tell that the restart had not happened.
        var c = await new SessionService(S).ConnectAsync(false);
        string json = ResultJson.Serialize(c);
        Assert.Contains("\"process\":\"same as before\"", json);
        Assert.Matches("\"processStarted\":\"\\d{4}-\\d\\d-\\d\\d \\d\\d:\\d\\d:\\d\\d\"", json);
    }

    [Fact]
    public async Task Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid()
    {
        // S92 (d): "restarted?" was asked, not read: a session was told SOLIDWORKS had been restarted when it had not.
        var st = await new SessionService(S).StatusAsync();
        Assert.NotNull(st.SolidWorksPid);
        using var p = System.Diagnostics.Process.GetProcessById(st.SolidWorksPid!.Value);
        Assert.Equal(p.StartTime.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture), st.SolidWorksStarted);
        Assert.Contains("\"solidWorksStarted\":\"" + st.SolidWorksStarted + "\"", ResultJson.Serialize(st));
    }

    [Fact]
    public async Task Status_gives_free_memory_and_the_SOLIDWORKS_working_set_and_private_bytes()
    {
        // S60 (e): a SOLIDWORKS paged out on a machine short of memory made every call take 20 to 90 s, and nothing sw_status
        // returned named memory. The fields are the attached process's own counters, read beside the call.
        var st = await new SessionService(S).StatusAsync();
        Assert.NotNull(st.SolidWorksPid);
        using var p = System.Diagnostics.Process.GetProcessById(st.SolidWorksPid!.Value);
        p.Refresh();
        long ws0 = p.WorkingSet64 >> 20, priv0 = p.PrivateMemorySize64 >> 20;
        st = await new SessionService(S).StatusAsync();
        p.Refresh();
        long ws1 = p.WorkingSet64 >> 20, priv1 = p.PrivateMemorySize64 >> 20;
        Assert.NotNull(st.SolidWorksWorkingSetMb);
        Assert.NotNull(st.SolidWorksPrivateMb);
        Assert.NotNull(st.FreeMemoryMb);
        // The counters move while SOLIDWORKS runs: the reading lies between the two taken round it, with a little slack.
        Assert.InRange(st.SolidWorksWorkingSetMb!.Value, Math.Min(ws0, ws1) * 0.9 - 8, Math.Max(ws0, ws1) * 1.1 + 8);
        Assert.InRange(st.SolidWorksPrivateMb!.Value, Math.Min(priv0, priv1) * 0.9 - 8, Math.Max(priv0, priv1) * 1.1 + 8);
        long totalMb = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes >> 20;
        Assert.InRange(st.FreeMemoryMb!.Value, 1, totalMb);
        // S275: with 1 GB or more free nothing pages, however far Windows trimmed the working set: no memory warning.
        if (st.FreeMemoryMb >= 1024)
            Assert.DoesNotContain(st.Warnings ?? [], w => w.StartsWith("Low memory", StringComparison.Ordinal));
        string json = ResultJson.Serialize(st);
        Assert.Contains("\"freeMemoryMb\":", json);
        Assert.Contains("\"solidWorksWorkingSetMb\":", json);
        Assert.Contains("\"solidWorksPrivateMb\":", json);
    }

    [Fact]
    public async Task Status_gives_the_attached_process_and_lists_another_SLDWORKS_exe_beside_it()
    {
        // S150 (b): with a windowless leftover beside the SOLIDWORKS the server was attached to, sw_status gave the first process
        // found's start time beside the attached pid, and named no other. A harmless process named SLDWORKS.exe stands for it
        // (a copy of ping.exe): a second SOLIDWORKS needs a licence seat and could not be taken down safely.
        string dir = Path.Combine(Path.GetTempPath(), "swmcp_leftover_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string exe = Path.Combine(dir, "SLDWORKS.exe");
        File.Copy(Path.Combine(Environment.SystemDirectory, "ping.exe"), exe);
        using var dummy = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe, "-n 120 127.0.0.1")
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true })!;
        try
        {
            int real = (await new SessionService(S).StatusAsync()).SolidWorksPid!.Value;
            Assert.NotEqual(dummy.Id, real);
            string started;
            using (var rp = System.Diagnostics.Process.GetProcessById(real))
                started = rp.StartTime.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

            // The attached session, and a new one whose first call is sw_status (nothing attached before it).
            using var fresh = new SwSession(SwOptions.FromEnvironment());
            foreach (var st in new[] { await new SessionService(S).StatusAsync(), await new SessionService(fresh).StatusAsync() })
            {
                Assert.Equal(real, st.SolidWorksPid);
                Assert.Equal(started, st.SolidWorksStarted);
                var other = Assert.Single(st.OtherSolidWorks ?? []);
                Assert.Equal(dummy.Id, other.Pid);
                Assert.False(other.Window);
                Assert.Contains("solidWorksPid is the one attached", st.Note);
                Assert.Matches(@"^\d{4}-\d\d-\d\d \d\d:\d\d:\d\d$", other.Started);
                Assert.Contains("\"otherSolidWorks\":[{\"pid\":" + dummy.Id, ResultJson.Serialize(st));
            }
        }
        finally
        {
            try { dummy.Kill(); dummy.WaitForExit(10_000); } catch (InvalidOperationException) { }
            try { Directory.Delete(dir, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    [Fact]
    public async Task Launch_starts_a_SOLIDWORKS_that_any_later_process_reaches()
    {
        // S89: SOLIDWORKS started through COM (-Embedding) was not in the running object table, so only the server process
        // that launched it could reach it; a restarted server, or any other client, got "Operation unavailable".
        Assert.SkipWhen(Fx.UserDocsAtStart.Count > 0 || (await new DocumentService(S).ListAsync()).Documents.Count > 0,
            "This test closes SOLIDWORKS: run it with no document open.");
        foreach (var p in System.Diagnostics.Process.GetProcessesByName("SLDWORKS"))
            using (p) { p.Kill(); p.WaitForExit(60_000); }

        using (var launcher = new SwSession(SwOptions.FromEnvironment()))
        {
            var c = await new SessionService(launcher).ConnectAsync(launch: true);
            Assert.True(c.Launched);
        }

        string vbs = Path.Combine(Path.GetTempPath(), $"swmcp_rot_{Guid.NewGuid():N}.vbs");
        File.WriteAllText(vbs, "Set sw = GetObject(, \"SldWorks.Application\")\r\nWScript.Echo \"revision \" & sw.RevisionNumber()\r\n");
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo("cscript.exe", $"//nologo \"{vbs}\"")
            { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            using var cs = System.Diagnostics.Process.Start(psi)!;
            string output = cs.StandardOutput.ReadToEnd() + cs.StandardError.ReadToEnd();
            cs.WaitForExit(60_000);
            Assert.True(output.Contains("revision 31."), "An outside COM client could not reach the launched SOLIDWORKS: " + output.Trim());
        }
        finally { File.Delete(vbs); }

        // The fixture's session, attached to the instance killed above, finds the new one by itself.
        var again = await new SessionService(S).ConnectAsync(false);
        Assert.StartsWith("a new one", again.Process);
        // SOLIDWORKS' own startup popup closes by itself a few seconds after the start; the base class checks for dialogs.
        for (int i = 0; i < 40 && S.ListDialogs().Count > 0; i++) await Task.Delay(1000);
    }

    [Fact]
    public async Task A_call_holds_CommandInProgress_for_its_length_and_gives_it_back()
    {
        // S238: without it SOLIDWORKS answers each COM call in 1.5 to 34 ms instead of 0.1 ms. Left on, it would hold
        // SOLIDWORKS' own updates for the user after the call.
        Assert.False(await TestHooks.CommandInProgressAsync(S));
        bool[] seen = await TestHooks.CommandInProgressInCallAsync(S); // at its start, in a nested call, after that one
        Assert.Equal([true, true, true], seen);
        Assert.False(await TestHooks.CommandInProgressAsync(S));
        var ex = await Assert.ThrowsAsync<SwException>(() => TestHooks.CommandInProgressInCallAsync(S, fail: true));
        Assert.Equal(ErrorCodes.InvalidArgument, ex.Code);
        Assert.False(await TestHooks.CommandInProgressAsync(S));

        // SOLIDWORKS counts it, so what server processes that ended inside a call left stays through a plain true and
        // false: the next call takes it all down, and so does the next server to connect.
        await TestHooks.LeaveCommandInProgressAsync(S);
        await TestHooks.LeaveCommandInProgressAsync(S);
        Assert.True(await TestHooks.CommandInProgressAsync(S));
        await TestHooks.CommandInProgressInCallAsync(S);
        Assert.False(await TestHooks.CommandInProgressAsync(S));
        await TestHooks.LeaveCommandInProgressAsync(S);
        using (var next = new SwSession(SwOptions.FromEnvironment())) await next.ConnectAsync(launch: false);
        Assert.False(await TestHooks.CommandInProgressAsync(S));
    }

    [Fact]
    public async Task A_write_while_a_PropertyManager_is_open_is_USER_BUSY()
    {
        // CheckUserCommand reads the running command inside the call, where CommandInProgress is true (S238).
        string doc = await BlockAsync("user_busy");
        string page = await TestHooks.RunCommandAsync(S, 554 /* swCommands_Plane */);
        try
        {
            Assert.NotEqual("", page);
            var ex = await Assert.ThrowsAsync<SwException>(() => new FeatureManagementService(S).RebuildAsync(doc, false));
            Assert.Equal(ErrorCodes.UserBusy, ex.Code);
            Assert.Contains(page, ex.Message);
        }
        finally { Assert.Equal("", await TestHooks.RunCommandAsync(S, -1 /* swCommands_PmCancel */)); }
    }

    [Fact]
    public async Task Status_names_the_commit_the_server_was_built_from()
    {
        var st = await new SessionService(S).StatusAsync();
        // The SDK stamps the commit (+<sha>, .dirty from a changed tree); sw_status keeps it, shortened to 7.
        Assert.Matches(@"^\d+\.\d+\.\d+[^+]*\+[0-9a-f]{7}(\.dirty)?$", st.ServerVersion);
    }

    [Fact]
    public async Task Status_gives_a_failed_call_s_error_code_not_its_text()
    {
        // The caller of a failed call has read its error; recentOps repeated the whole text, hint included, for ten calls.
        string doc = await BlockAsync("status_ops");
        var failed = await Assert.ThrowsAsync<SwException>(() => new PropertiesService(S).MaterialSetAsync(doc, "No Such Material 12345"));
        Assert.True(failed.ToAgentText().Length > 60, failed.ToAgentText());
        var st = await new SessionService(S).StatusAsync();
        var op = st.RecentOps!.Last(o => o.Name == "material_set");
        Assert.StartsWith("failed", op.Status);
        Assert.Equal(failed.Code, op.Error);
    }

    [Fact]
    public async Task Box_extrude_matches_the_oracle()
    {
        string doc = await BlockAsync("box");
        var info = await new InspectService(S).ModelInfoAsync(doc);
        Assert.Equal(120000, info.VolumeMm3!.Value, V);
        Assert.Equal([100, 20, 60], info.Box!.Size);
        Assert.Equal("MMGS", info.Units);
    }

    [Fact]
    public async Task Top_plane_sketch_frame_is_x_0_minus_y()
    {
        string doc = await NewPartAsync("frame");
        var st = await new SketchService(S).StartAsync(doc, new EntityRef { Name = "top" }, false);
        Assert.Equal([1, 0, 0], st.Frame!.XAxis);
        Assert.Equal([0, 0, -1], st.Frame.YAxis);
        Assert.Equal([0, 1, 0], st.Frame.Normal);
        await new SketchService(S).FinishAsync(doc);
    }

    [Fact]
    public async Task Mid_plane_extrude_has_caps_at_plus_minus_half_depth()
    {
        string doc = await NewPartAsync("mid");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 10 }]);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "mid_plane", DepthMm = 30 });
        Assert.Equal(Math.PI * 100 * 30, r.Verified.VolumeDeltaMm3, 1e-2);
        Assert.Equal([-15], [r.Model.Box!.Min[2]]);
        Assert.Equal([15], [r.Model.Box.Max[2]]);
        Assert.Contains("cap at 15 mm", r.Verified.Checks!);
        Assert.Contains("cap at -15 mm", r.Verified.Checks!);
    }

    [Fact]
    public async Task A_direction_off_the_sketch_normal_extrudes_along_it()
    {
        // S53: a Ø10 boss on the top plane (normal +y), 10 mm along [0, cos 40°, sin 40°]; it went along the normal.
        string doc = await NewPartAsync("slanted");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], RadiusMm = 5 }]);
        double c = Math.Cos(40 * Math.PI / 180), s = Math.Sin(40 * Math.PI / 180);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest
        {
            Doc = doc, DepthMm = 10, Direction = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"0,{c},{s}"),
        });
        Assert.Equal(0, r.DirectionModel![0], 1e-6);
        Assert.Equal(c, r.DirectionModel[1], 1e-6);
        Assert.Equal(s, r.DirectionModel[2], 1e-6);
        // An oblique cylinder: the cap is the circle moved 10 mm along the direction, 10·cos 40° above the plane.
        Assert.Equal(Math.PI * 25 * 10 * c, r.Verified.VolumeDeltaMm3, 5e-2); // SOLIDWORKS' mass properties of the slanted side: 4e-5 off
        Assert.Contains("cap at 10 mm", r.Verified.Checks!);
        Assert.Contains(r.Verified.Checks!, x => x.StartsWith("profile moved along [0, 0.766, 0.643]"));

        // A cut from the top face into the block, 10 mm along [0, -cos 40°, sin 40°].
        string doc2 = await BlockAsync("slanted_cut");
        await sk.StartAsync(doc2, new EntityRef { At = [0, 20, 0] }, false);
        await sk.AddAsync(doc2, [new SketchEntity { Kind = "circle", Center = [0, 20, 0], RadiusMm = 5 }]);
        var cut = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest
        {
            Doc = doc2, Cut = true, DepthMm = 10, Direction = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"0,{-c},{s}"),
        });
        Assert.Equal(-Math.PI * 25 * 10 * c, cut.Verified.VolumeDeltaMm3, 5e-2);
        Assert.Contains("floor at 10 mm", cut.Verified.Checks!);
        Assert.Contains(cut.Verified.Checks!, x => x.StartsWith("profile moved along [0, -0.766, 0.643]"));
    }

    [Fact]
    public async Task Convex_fillet_removes_the_analytic_volume()
    {
        string doc = await BlockAsync("fillet_convex");
        // The top edge along x at y=20, z=30 is 100 mm long and convex.
        var r = await new FeatureService(S).FilletAsync(doc, [new EntityRef { At = [0, 20, 30] }], null, 5, true, null, false);
        Assert.Equal(-(25 - 25 * Math.PI / 4) * 100, r.Verified.VolumeDeltaMm3, 1e-2);
        Assert.Equal("removed", r.Verified.Material);
        Assert.Contains(r.NewFaces!, f => f.Surface == "cylinder" && f.RadiusMm == 5);
    }

    [Fact]
    public async Task Concave_fillet_adds_the_analytic_volume()
    {
        string doc = await BlockAsync("fillet_concave");
        // A 100 × 20 × 30 step on top of the back half (z from -30 to 0) makes a concave 100 mm edge at y=20, z=0.
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { At = [0, 20, -15] }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-50, 20, -30], [50, 20, 0]] }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        var r = await new FeatureService(S).FilletAsync(doc, [new EntityRef { At = [0, 20, 0] }], null, 5, true, null, false);
        Assert.Equal((25 - 25 * Math.PI / 4) * 100, r.Verified.VolumeDeltaMm3, 1e-2);
        Assert.Equal("added", r.Verified.Material);
    }

    [Fact]
    public async Task Cut_from_an_open_sketch_goes_into_the_material()
    {
        string doc = await BlockAsync("cut");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "top" }, false); // the plane is the bottom face: material is on +y
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 0], DiameterMm = 10 }]);
        var r = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });
        Assert.Equal(-Math.PI * 25 * 20, r.Verified.VolumeDeltaMm3, 1e-2);
        Assert.Equal([0, 1, 0], r.DirectionModel!);
    }

    [Fact]
    public async Task A_boss_buried_in_the_body_is_rolled_back()
    {
        string doc = await BlockAsync("rollback");
        var before = await new InspectService(S).FeatureListAsync(doc, false, 500, 0);
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { At = [0, 20, 0] }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [0, 20, 0], RadiusMm = 5 }]);
        var ex = await Assert.ThrowsAsync<SwException>(() =>
            new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Direction = "reverse" }));
        Assert.Equal(ErrorCodes.VerifyFailed, ex.Code);
        Assert.Contains("Rolled back", ex.Message);
        var after = await new InspectService(S).FeatureListAsync(doc, false, 500, 0);
        Assert.Equal(before.Total + 1, after.Total); // only the (kept) sketch is new
        Assert.Equal("ProfileFeature", after.Features[^1].Type);
    }

    [Fact]
    public async Task Point_on_a_corner_is_ambiguous_and_listing_pick_points_resolve_back()
    {
        string doc = await BlockAsync("picks");
        var ex = await Assert.ThrowsAsync<SwException>(() =>
            new FeatureService(S).FilletAsync(doc, null, [new EntityRef { At = [-50, 20, -30] }], 1, true, null, false));
        Assert.Equal(ErrorCodes.EntityAmbiguous, ex.Code);

        var faces = await new InspectService(S).FaceListAsync(doc, null, 100, 0);
        Assert.Equal(6, faces.Total);
        var edges = await new InspectService(S).EdgeListAsync(doc, null, 100, 0, false);
        Assert.Equal(12, edges.Total);
        // Every face's pick point is inside that face: a fillet on the face given by point finds exactly that face.
        foreach (var f in faces.Faces)
        {
            var q = await new InspectService(S).FaceListAsync(doc, new EntityFilter { Near = f.PickMm, WithinMm = 0.001 }, 10, 0);
            Assert.Equal(f.Id, Assert.Single(q.Faces).Id);
        }
    }

    [Fact]
    public async Task An_edge_id_listed_before_a_cut_split_it_is_refused_stale()
    {
        // S66: a notch cut across the top front edge (x from 30 to 40) splits it in two; the id listed before resolved to
        // the fragment that holds the listed mid-point (x -50..30) and a fillet on it reported ok on part of the edge.
        string doc = await BlockAsync("stale_edge");
        var inspect = new InspectService(S);
        string Edge(EdgeListResult l) => Assert.Single(l.Edges).Id;
        string top = Edge(await inspect.EdgeListAsync(doc, new EntityFilter { Near = [0, 20, 30], WithinMm = 0.001 }, 10, 0, false));
        string bottom = Edge(await inspect.EdgeListAsync(doc, new EntityFilter { Near = [0, 0, 30], WithinMm = 0.001 }, 10, 0, false));
        string back = Edge(await inspect.EdgeListAsync(doc, new EntityFilter { Near = [0, 0, -30], WithinMm = 0.001 }, 10, 0, false));

        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { At = [0, 10, 30] }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[30, 15, 30], [40, 25, 30]] }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });

        var ex = await Assert.ThrowsAsync<SwException>(() =>
            new FeatureService(S).FilletAsync(doc, [new EntityRef { Id = top }], null, 1, false, null, false));
        Assert.Equal(ErrorCodes.EntityStale, ex.Code);
        Assert.Contains("edge_list", ex.Hint);

        // Edges no feature touched keep their ids from that one listing: after the cut, a fillet on another edge and a
        // boss elsewhere, each still takes a feature.
        var r = await new FeatureService(S).FilletAsync(doc, [new EntityRef { Id = bottom }], null, 1, false, null, false);
        Assert.Equal(-(1 - Math.PI / 4) * 100, r.Verified.VolumeDeltaMm3, 1e-2);
        await sk.StartAsync(doc, new EntityRef { At = [-20, 20, 0] }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "circle", Center = [-20, 20, 0], RadiusMm = 5 }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 });
        r = await new FeatureService(S).FilletAsync(doc, [new EntityRef { Id = back }], null, 1, false, null, false);
        Assert.Equal(-(1 - Math.PI / 4) * 100, r.Verified.VolumeDeltaMm3, 1e-2);
    }

    [Fact]
    public async Task Queries_with_expect_guard_the_count()
    {
        string doc = await BlockAsync("query");
        var ex = await Assert.ThrowsAsync<SwException>(() => new FeatureService(S).FilletAsync(doc,
            [new EntityRef { Where = System.Text.Json.JsonSerializer.SerializeToElement(new { curve = "line", parallelTo = "y" }), Expect = 3 }],
            null, 2, true, null, false));
        Assert.Equal(ErrorCodes.EntityAmbiguous, ex.Code);
        var r = await new FeatureService(S).FilletAsync(doc,
            [new EntityRef { Where = System.Text.Json.JsonSerializer.SerializeToElement(new { curve = "line", parallelTo = "y" }), Expect = 4 }],
            null, 2, true, null, false);
        Assert.Equal(4, r.Resolved!.Count);
    }

    [Fact]
    public async Task Foreign_documents_are_read_only()
    {
        // A document created through the raw API is not owned by the session.
        string title = await TestHooks.NewForeignPartAsync(S);
        try
        {
            var ex = await Assert.ThrowsAsync<SwException>(() => new SketchService(S).StartAsync(title, new EntityRef { Name = "top" }, false));
            Assert.Equal(ErrorCodes.NotOwned, ex.Code);
            var close = await Assert.ThrowsAsync<SwException>(() => new DocumentService(S).CloseAsync(title, false, true));
            Assert.Equal(ErrorCodes.NotOwned, close.Code);
            var info = await new InspectService(S).ModelInfoAsync(title); // reading is fine
            Assert.Equal("part", info.Type);
        }
        finally
        {
            await TestHooks.CloseRawAsync(S, title);
        }
    }

    [Fact]
    public async Task Dirty_owned_documents_need_save_or_discard()
    {
        string doc = await BlockAsync("dirty");
        var ex = await Assert.ThrowsAsync<SwException>(() => new DocumentService(S).CloseAsync(doc, false, false));
        Assert.Equal(ErrorCodes.Dirty, ex.Code);
    }

    [Fact]
    public async Task Save_copy_writes_a_fresh_file_and_refuses_overwrites()
    {
        string doc = await BlockAsync("save");
        string file = Path.Combine(Path.GetTempPath(), $"swmcp_test_{Guid.NewGuid():N}.sldprt");
        try
        {
            var r = await new DocumentService(S).SaveAsync(doc, "copy", file, false);
            Assert.True(File.Exists(r.SavedTo!) && r.FileSizeBytes > 10000);
            var ex = await Assert.ThrowsAsync<SwException>(() => new DocumentService(S).SaveAsync(doc, "copy", file, false));
            Assert.Equal(ErrorCodes.IoError, ex.Code);
            await new DocumentService(S).SaveAsync(doc, "copy", file, true); // our own file: overwrite allowed without a backup
        }
        finally { File.Delete(file); }
    }

    [Fact]
    public async Task Screenshot_returns_a_png_and_restores_display_settings()
    {
        string doc = await BlockAsync("shot");
        var r = await new ViewService(S).ScreenshotAsync(doc, "iso", true, "shaded_edges", true, true, 640, null, false);
        Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, r.Png[..4]);
        Assert.InRange(Math.Max(r.WidthPx, r.HeightPx), 600, 640);
    }

    [Fact]
    public async Task Vba_is_disabled_by_default()
    {
        var ex = await Assert.ThrowsAsync<SwException>(() => new AutomationService(S).VbaRunAsync(null, "Echo 1", 10));
        Assert.Equal(ErrorCodes.Disabled, ex.Code);
    }

    [Fact]
    public async Task Vba_captures_output_errors_and_syntax_failures()
    {
        var vba = new AutomationService(Fx.VbaSession);
        string doc = await NewPartAsync("vba", Fx.VbaSession);
        var ok = await vba.VbaRunAsync(doc, "Echo MM(25)\nEcho \"Ø 6\"", 20);
        Assert.Equal(["0.025", "Ø 6"], ok.Output);
        var rt = await Assert.ThrowsAsync<SwException>(() => vba.VbaRunAsync(doc, "Dim x As Double\nx = 1 / 0", 20));
        Assert.Equal(ErrorCodes.VbaError, rt.Code);
        Assert.Contains("11", rt.Message);
        var syn = await Assert.ThrowsAsync<SwException>(() => vba.VbaRunAsync(doc, "Echo (\"unclosed", 20));
        Assert.Contains("did not run", syn.Message);
    }

    // ------------------------------------------------------------------ vba_run: its document closed during the run (S230)

    [Fact]
    public async Task A_vba_run_that_closes_its_target_returns_its_lines_and_says_the_document_is_closed()
    {
        // S230: ENTITY_STALE "An object used by this call no longer exists", its echo lines lost, though the run did its work.
        var session = Fx.VbaSession;
        string doc = await NewPartAsync("vbaclose", session);
        var r = await new AutomationService(session).VbaRunAsync(doc, "Echo \"one\"\nswApp.CloseDoc swDoc.GetTitle\nEcho \"two\"", 20);
        Assert.Equal(["one", "two"], r.Output);
        Assert.True(r.Completed);
        Assert.StartsWith("vbaclose_", r.Doc);
        Assert.Contains("\"docClosed\":true", ResultJson.Serialize(r));
        Assert.Contains(r.Warnings ?? [], w => w.Contains($"({doc})") && w.Contains("closed during the run"));
        Assert.Contains(r.Warnings ?? [], w => w.Contains("no target document now"));
        var docs = await new DocumentService(session).ListAsync();
        Assert.Null(docs.Target);
        Assert.DoesNotContain(docs.Documents, d => d.Handle == doc);
    }

    [Fact]
    public async Task A_vba_run_that_fails_after_closing_its_target_says_both()
    {
        var session = Fx.VbaSession;
        string doc = await NewPartAsync("vbafail", session);
        var ex = await Assert.ThrowsAsync<SwException>(() => new AutomationService(session).VbaRunAsync(doc,
            "Dim x As Double\nEcho \"one\"\nswApp.CloseDoc swDoc.GetTitle\nx = 1 / 0", 20));
        Assert.Equal(ErrorCodes.VbaError, ex.Code);
        Assert.Contains("one", ex.Message);
        Assert.Contains("closed during the run", ex.Message);
    }

    [Fact]
    public async Task A_vba_run_that_closes_everything_names_what_it_closed_and_whose_it_was()
    {
        Assert.SkipWhen((await TestHooks.OpenTitlesAsync(S)).Count > 0, "Closes every open document: run it with none open.");
        var session = Fx.VbaSession;
        string other = await NewPartAsync("vbaother", session);
        string users = await TestHooks.NewForeignPartAsync(S);
        string doc = await NewPartAsync("vbaall", session);
        var r = await new AutomationService(session).VbaRunAsync(doc, "swApp.CloseAllDocuments True\nEcho \"done\"", 20);
        Assert.Equal(["done"], r.Output);
        string told = string.Join(" ", r.Warnings ?? []);
        Assert.Contains($"({other})", told);
        Assert.Contains($"the user's '{users}'", told);
        Assert.Contains("no target document now", told);
        Assert.Empty(await TestHooks.OpenTitlesAsync(S));
    }

    [Theory]
    [InlineData("owned")]
    [InlineData("readOnly")]
    [InlineData("foreign")]
    public async Task A_document_a_vba_run_closes_and_opens_again_keeps_its_handle_and_its_access(string access)
    {
        var session = Fx.VbaSession;
        var docs = new DocumentService(session);
        string dir = Path.Combine(Path.GetTempPath(), $"swmcp_vba_{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        string file = Path.Combine(dir, $"vbareopen_{Guid.NewGuid().ToString("N")[..6]}.sldprt"), title = Path.GetFileName(file);
        try
        {
            string made = await BlockAsync("vbareopen");
            await new DocumentService(S).SaveAsync(made, "as", file, false);
            await new DocumentService(S).CloseAsync(made, save: false, discard: true);
            if (access == "foreign") await TestHooks.OpenRawAsync(S, file);
            else await new OpenService(session).OpenAsync(file, access == "readOnly", null);
            string doc = (await docs.ActivateAsync(title, allowEdit: false)).Document.Handle;

            var r = await new AutomationService(session).VbaRunAsync(doc,
                "Dim p As String, e As Long, w As Long\np = swDoc.GetPathName\nswApp.CloseDoc swDoc.GetTitle\n" +
                "swApp.OpenDoc6 p, 1, 1, \"\", e, w\nEcho \"again\"", 30);
            Assert.Equal(["again"], r.Output);
            Assert.DoesNotContain("docClosed", ResultJson.Serialize(r));
            Assert.Contains(r.Warnings ?? [], w => w.Contains($"({doc})") && w.Contains("opened again") && w.Contains(access));
            var now = Assert.Single((await docs.ListAsync()).Documents, d => string.Equals(d.Path, file, StringComparison.OrdinalIgnoreCase));
            Assert.Equal((doc, access, true), (now.Handle, now.Access, now.Target));
            var depth = new FeatureManagementService(session).DimensionSetAsync(null, [new DimensionValue { Name = "D1@Boss-Extrude1", Value = 24 }]);
            if (access == "owned") Assert.DoesNotContain((await depth).Warnings ?? [], w => w.Contains("outside this server"));
            else Assert.DoesNotContain("outside this server", (await Assert.ThrowsAsync<SwException>(() => depth)).Message);
        }
        finally
        {
            if ((await TestHooks.OpenTitlesAsync(S)).Contains(title, StringComparer.OrdinalIgnoreCase)) await TestHooks.CloseRawAsync(S, title);
            try { Directory.Delete(dir, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* swept later */ }
        }
    }

    // ------------------------------------------------------------------ vba_run: what a run leaves behind (S214)

    [Fact]
    public async Task A_vba_run_that_leaves_the_rollback_bar_in_the_tree_says_so_and_so_does_model_review()
    {
        // S214 (c): the run and model_review said nothing, and every figure after was of the model above the bar.
        string doc = await BlockAsync("vbabar");
        string title = (await new DocumentService(S).ListAsync()).Documents.Single(d => d.Handle == doc).Title;
        var vba = new AutomationService(Fx.VbaSession);
        var r = await vba.VbaRunAsync(title, "Echo swDoc.FeatureManager.EditRollback(3, \"Boss-Extrude1\")", 20);
        Assert.Equal(["True"], r.Output);
        var told = Assert.Single(r.Warnings ?? [], w => w.Contains("rollback bar"));
        Assert.Contains("before 'Sketch1' after this run: 2 features", told); // the bar goes before the sketch the extrude absorbs (S67)
        Assert.Contains("feature_rollback {to:\"end\"}", told);
        Assert.DoesNotContain("AccessSelections", told);

        var issue = Assert.Single((await new ReviewService(S).ReviewAsync(doc)).Issues, i => i.Kind == "rolled_back");
        Assert.Equal("warning", issue.Severity);
        Assert.Contains("feature_rollback {to:\"end\"}", issue.Message);

        // A later run that did not move it says that it was there before.
        Assert.Contains((await vba.VbaRunAsync(title, "Echo 1", 20)).Warnings ?? [], w => w.Contains("rollback bar") && w.Contains("before the run"));
        await new FeatureManagementService(S).RollbackAsync(doc, "end");
        Assert.DoesNotContain((await vba.VbaRunAsync(title, "Echo 1", 20)).Warnings ?? [], w => w.Contains("rollback bar"));
        Assert.DoesNotContain((await new ReviewService(S).ReviewAsync(doc)).Issues, i => i.Kind == "rolled_back");
    }

    [Fact]
    public async Task A_vba_run_that_fails_with_a_selection_access_open_says_what_left_the_model_rolled_back()
    {
        string doc = await BlockAsync("vbaaccess");
        string title = (await new DocumentService(S).ListAsync()).Documents.Single(d => d.Handle == doc).Title;
        var ex = await Assert.ThrowsAsync<SwException>(() => new AutomationService(Fx.VbaSession).VbaRunAsync(title,
            "Dim f As Object, x As Object, q As Double\nSet f = swDoc.FeatureByName(\"Boss-Extrude1\")\nSet x = f.GetDefinition\n" +
            "Echo x.AccessSelections(swDoc, Nothing)\nq = \"abc\"", 20));
        Assert.Contains("13:", ex.Message);
        Assert.Contains("AccessSelections", ex.Message);
        Assert.Contains("feature_rollback {to:\"end\"}", ex.Message);
        var back = await new FeatureManagementService(S).RollbackAsync(doc, "end");
        Assert.Equal(120000, back.Model.VolumeMm3, V);
    }

    [Fact]
    public async Task A_vba_run_that_breaks_its_document_says_so_and_closed_and_opened_again_it_is_whole()
    {
        // S214 (e): an equation manager got before a configuration was added, used after it, breaks the document at the next
        // configuration ("61704: Internal application error"): units -1, no equation manager. Nothing said so.
        string dir = Path.Combine(Path.GetTempPath(), $"swmcp_vba_{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        string file = Path.Combine(dir, $"vbabroken_{Guid.NewGuid().ToString("N")[..6]}.sldprt");
        try
        {
            var docs = new DocumentService(S);
            string other = await NewPartAsync("vbaunsaved");
            string otherTitle = (await docs.ListAsync()).Documents.Single(d => d.Handle == other).Title;
            await TestHooks.SetSaveFlagRawAsync(S, otherTitle);
            string doc = await BlockAsync("vbabroken");
            await docs.SaveAsync(doc, "as", file, false);
            var ex = await Assert.ThrowsAsync<SwException>(() => new AutomationService(Fx.VbaSession).VbaRunAsync(file,
                "Dim m As Object\nSet m = swDoc.GetEquationMgr\nm.Add2 -1, \"\"\"Len\"\" = 20\", True\nm.Add2 -1, \"\"\"D1@Boss-Extrude1\"\" = \"\"Len\"\"\", True\nswDoc.AddConfiguration3 \"L1\", \"\", \"\", 0\n" +
                "m.SetEquationAndConfigurationOption 0, \"\"\"Len\"\" = 25\", 1\nswDoc.AddConfiguration3 \"L2\", \"\", \"\", 0", 20));
            Assert.Contains("61704", ex.Message);
            Assert.Contains("no units and no equation manager", ex.Message);
            Assert.Contains($"'{otherTitle}'", ex.Message);
            Assert.Contains("restart SOLIDWORKS", ex.Message);
            Assert.Contains("GetEquationMgr", ex.Message);

            await docs.CloseAsync(doc, save: false, discard: true);
            string again = (await new OpenService(S).OpenAsync(file, false, null)).Document.Handle;
            Track(again);
            Assert.Equal("MMGS", (await docs.ListAsync()).Documents.Single(d => d.Handle == again).Units);
            Assert.Null((await new AutomationService(Fx.VbaSession).VbaRunAsync(file, "Echo 1", 20)).Warnings);
        }
        finally
        {
            string title = Path.GetFileName(file);
            if ((await TestHooks.OpenTitlesAsync(S)).Contains(title, StringComparer.OrdinalIgnoreCase)) await TestHooks.CloseRawAsync(S, title);
            try { Directory.Delete(dir, recursive: true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* swept later */ }
        }
    }

    [Fact]
    public async Task A_vba_run_names_the_constants_it_reads_as_empty_and_no_others()
    {
        // S214 (d): the macro knows the constants of swconst and swcommands; one of an add-in's library, or a misspelt one,
        // is 0 with no error, so a preference set with it changed nothing and the run read completed.
        string doc = await NewPartAsync("vbanames", Fx.VbaSession);
        var vba = new AutomationService(Fx.VbaSession);
        var fine = await vba.VbaRunAsync(doc,
            "Const swMine = 4\nDim swSeen As Long\nswLate = 5\n' swsNotRead\nEcho \"swsNorThis\"\nEcho swUnitSystem\nEcho swCommands_Open\nEcho swMine + swSeen + swLate", 20);
        Assert.Equal(["swsNorThis", "263", "0", "9"], fine.Output);
        Assert.Null(fine.Warnings);

        var r = await vba.VbaRunAsync(doc, "Echo swUnitSystemm + swDocPART\nEcho swsAnalysisStudyTypeFrequency + 0", 20);
        Assert.Equal(["1", "0"], r.Output);
        Assert.Contains(r.Warnings ?? [], w => w.Contains("swUnitSystemm") && w.Contains("spelling") && !w.Contains("swDocPART"));
        Assert.Contains(r.Warnings ?? [], w => w.Contains("swsAnalysisStudyTypeFrequency = 1"));

        var ex = await Assert.ThrowsAsync<SwException>(() => vba.VbaRunAsync(doc, "Echo swsAnalysisStudyType_e.swsAnalysisStudyTypeFrequency", 20));
        Assert.Contains("write 1 for swsAnalysisStudyType_e.swsAnalysisStudyTypeFrequency", ex.Message);
        ex = await Assert.ThrowsAsync<SwException>(() => vba.VbaRunAsync(doc, "Dim t As swsAnalysisStudyType_e\nEcho 1", 20));
        Assert.Contains("did not run", ex.Message);
        Assert.Contains("declare it As Long", ex.Message);
    }

    [Fact]
    public async Task Status_says_that_a_macro_is_stopped_in_SOLIDWORKS_to_a_second_server_too()
    {
        // S214 (b): a macro suspended in the engine lets no other run, for any server; only the next failed vba_run told it.
        string doc = await BlockAsync("vbastop");
        string title = (await new DocumentService(S).ListAsync()).Documents.Single(d => d.Handle == doc).Title;
        var session = Fx.VbaSession;
        Assert.Null((await new SessionService(session).StatusAsync()).MacroEngine);
        using var second = new SwSession(SwOptions.FromEnvironment() with { EnableVba = true, MaxQueueWait = TimeSpan.FromSeconds(1) });
        try
        {
            var ex = await Assert.ThrowsAsync<SwException>(() => new AutomationService(session).VbaRunAsync(title, "Echo \"one\"\nStop\nEcho \"two\"", 5));
            Assert.Equal(ErrorCodes.Timeout, ex.Code);
            foreach (var server in new[] { session, second })
                Assert.Contains("break mode", (await new SessionService(server).StatusAsync()).MacroEngine ?? "(nothing)");
            Assert.Null((await new SessionService(S).StatusAsync()).MacroEngine); // vba_run is off there
        }
        finally
        {
            await TestHooks.EndBreakModeAsync(session);
            for (int i = 0; i < 100 && session.Dispatcher.Current is not null; i++) await Task.Delay(100);
        }
        Assert.Null(session.Dispatcher.Current);
        Assert.Equal(["alive"], (await new AutomationService(session).VbaRunAsync(title, "Echo \"alive\"", 20)).Output);
        Assert.Null((await new SessionService(session).StatusAsync()).MacroEngine);
    }

    [Fact]
    public async Task Status_keeps_what_the_last_refused_vba_run_found_until_one_goes_through()
    {
        // The refusal itself needs the server that suspended the macro gone, so its record is written here.
        var session = Fx.VbaSession;
        string doc = await NewPartAsync("vbarefused", session);
        int pid = session.ProcessId!.Value;
        MacroEngine.Record(session.Options.DataDir, pid, SessionNotes.StartTime(pid)!.Value, new DateTime(2026, 1, 2, 3, 4, 5));
        using var second = new SwSession(SwOptions.FromEnvironment() with { EnableVba = true });
        Assert.Contains("2026-01-02 03:04:05", (await new SessionService(second).StatusAsync()).MacroEngine);
        await new AutomationService(session).VbaRunAsync(doc, "Echo 1", 20);
        Assert.Null((await new SessionService(second).StatusAsync()).MacroEngine);
    }

    [Fact]
    public async Task A_vba_run_that_fails_says_what_it_added_before()
    {
        string doc = await NewPartAsync("vbaadded", Fx.VbaSession);
        var ex = await Assert.ThrowsAsync<SwException>(() => new AutomationService(Fx.VbaSession).VbaRunAsync(doc,
            "swDoc.SketchManager.Insert3DSketch True\nswDoc.SketchManager.CreateLine 0, 0, 0, 0.01, 0, 0\nswDoc.SketchManager.Insert3DSketch True\nDim q As Double\nq = \"abc\"", 20));
        Assert.Contains("stays: it added 3DSketch1", ex.Message);
    }

    [Fact]
    public async Task A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered()
    {
        var session = Fx.VbaSession;
        string doc = await NewPartAsync("dialog", session);
        var call = new AutomationService(session).VbaRunAsync(doc, "MsgBox \"swmcp-live-test\"\nEcho \"after\"", 60);
        var ex = await Assert.ThrowsAsync<SwException>(() => call);
        Assert.Equal(ErrorCodes.DialogBlocking, ex.Code);
        var dlg = Assert.Single(session.ListDialogs(), d => d.Text.Contains("swmcp-live-test"));
        var st = await new SessionService(session).StatusAsync(); // answers while SOLIDWORKS is blocked
        Assert.True(st.UiBlocked);
        var answered = await new SessionService(session).RespondAsync(dlg.HandleHex, "OK", false);
        Assert.True(answered.Closed);
        for (int i = 0; i < 50 && session.Dispatcher.Current is not null; i++) await Task.Delay(100);
        Assert.Contains(session.Dispatcher.LateCompletions, l => l.Name == "vba_run" && l.Succeeded);
        Assert.False(await TestHooks.CommandInProgressAsync(session)); // S238: a call its caller gave up on gives it back too
    }

    [Fact]
    public async Task Cancel_on_the_question_about_unsaved_work_cancels_it()
    {
        // S309: its buttons share the control id 0, and "Cancel" (as "Don't Save") went on to Save As.
        string doc = await BlockAsync("askcancel");
        try
        {
            var ask = await TestHooks.AskToSaveAsync(S, doc);
            var r = await new SessionService(S).RespondAsync(ask.HandleHex, "Cancel", false);
            await Task.Delay(1500);
            Assert.Equal("(none)", string.Join("; ", S.ListDialogs().Select(d => d.Title).DefaultIfEmpty("(none)")));
            Assert.Equal(("Cancel", true), (r.Pressed, r.Closed));
            Assert.Null(r.Next);
            Assert.Contains((await new DocumentService(S).ListAsync()).Documents, d => d.Handle == doc);
        }
        finally { await TestHooks.CancelDialogsAsync(S); }
    }

    [Fact]
    public async Task Dont_save_on_the_question_about_unsaved_work_needs_confirm_and_closes_the_document()
    {
        string doc = await BlockAsync("askdiscard");
        try
        {
            var ask = await TestHooks.AskToSaveAsync(S, doc);
            var svc = new SessionService(S);
            var ex = await Assert.ThrowsAsync<SwException>(() => svc.RespondAsync(ask.HandleHex, "Don't Save", false));
            Assert.Contains("can discard", ex.Message);
            Assert.True(Assert.Single(S.ListDialogs()).HandleHex == ask.HandleHex);
            var r = await svc.RespondAsync(ask.HandleHex, "Don't Save", true);
            await Task.Delay(1500);
            Assert.Equal("(none)", string.Join("; ", S.ListDialogs().Select(d => d.Title).DefaultIfEmpty("(none)")));
            Assert.Equal(("Don't Save", true), (r.Pressed, r.Closed));
            Assert.Null(r.Next);
            Assert.DoesNotContain((await new DocumentService(S).ListAsync()).Documents, d => d.Handle == doc);
        }
        finally { await TestHooks.CancelDialogsAsync(S); }
    }

    [Fact]
    public async Task An_ok_the_question_about_unsaved_work_does_not_have_is_refused_and_save_all_names_the_dialog_it_leads_to()
    {
        // S309: "ok" was sent as IDOK, which that question takes as its default button, "Save all".
        string doc = await BlockAsync("asknext");
        try
        {
            var ask = await TestHooks.AskToSaveAsync(S, doc);
            var svc = new SessionService(S);
            var ex = await Assert.ThrowsAsync<SwException>(() => svc.RespondAsync(ask.HandleHex, "ok", true));
            Assert.Contains("has no button 'ok'; none was pressed", ex.Message);
            Assert.Contains("Buttons: Save all, Don't Save, Cancel", ex.Hint);
            await Task.Delay(1500);
            Assert.Equal(ask.HandleHex, Assert.Single(S.ListDialogs()).HandleHex);

            var r = await svc.RespondAsync(ask.HandleHex, "Save all", false);
            Assert.Equal(("Save all", true), (r.Pressed, r.Closed));
            var next = Assert.Single(r.Next!);
            Assert.Equal("Save As", next.Title);
            var cancelled = await svc.RespondAsync(next.Handle, "Cancel", false); // a plain control id: the dialog's command
            Assert.Equal(("Cancel", true), (cancelled.Pressed, cancelled.Closed));
            Assert.Null(cancelled.Next);
            var open = Assert.Single((await new DocumentService(S).ListAsync()).Documents, d => d.Handle == doc);
            Assert.True(string.IsNullOrEmpty(open.Path), $"saved to {open.Path}");
        }
        finally { await TestHooks.CancelDialogsAsync(S); }
    }

    [Fact]
    public async Task A_box_that_names_no_button_is_still_answered_ok_by_its_rule()
    {
        // The Modify box of a new dimension: its only captions are parts of its number field (S309).
        string doc = await NewPartAsync("modifybox");
        var sk = new SketchService(S);
        await sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await sk.AddAsync(doc, [new SketchEntity { Kind = "line", From = [0, 0], To = [50, 0] }]);
        try
        {
            var r = await TestHooks.DimensionWithModifyBoxAsync(S, doc);
            Assert.Contains("'Modify' → OK", Assert.Single(r.DialogsHandled!));
        }
        finally { await TestHooks.CancelDialogsAsync(S); }
        await sk.FinishAsync(doc);
    }

    [Fact]
    public async Task Status_reads_a_call_past_its_limit_as_hung_when_SOLIDWORKS_idles_and_not_when_it_computes()
    {
        // S236: a call past its limit was read as running (175 s, then 194 s) while SOLIDWORKS used no CPU. A macro that
        // waits on a hidden ping holds SOLIDWORKS idle; one that loops keeps it computing. Each runs ~40 s against a 5 s limit.
        var session = Fx.VbaSession;
        string doc = await NewPartAsync("hung", session);
        var status = new SessionService(session);
        async Task<StatusResult> PastLimit(string code)
        {
            var ex = await Assert.ThrowsAsync<SwException>(() => new AutomationService(session).VbaRunAsync(doc, code, 5));
            Assert.Equal(ErrorCodes.Timeout, ex.Code);
            await Task.Delay(TimeSpan.FromSeconds(SessionNotes.HungAfter.TotalSeconds + 3));
            var st = await status.StatusAsync();
            for (int i = 0; i < 600 && session.Dispatcher.Current is not null; i++) await Task.Delay(100);
            Assert.Null(session.Dispatcher.Current);
            return st;
        }

        var idle = await PastLimit("CreateObject(\"WScript.Shell\").Run \"ping -n 41 127.0.0.1\", 0, True");
        Assert.True(idle.RunningOperation?.EndsWith(": hung)", StringComparison.Ordinal) == true, $"{idle.RunningOperation} | {idle.Note}");
        Assert.Contains("'vba_run' is hung", idle.Note ?? "");

        var busy = await PastLimit("Dim t As Double, n As Double\nt = Timer\nDo While Timer < t + 40\n n = n + 1\nLoop");
        Assert.True(busy.RunningOperation?.Contains("past its 5 s limit, SOLIDWORKS used", StringComparison.Ordinal) == true &&
                    !busy.RunningOperation.Contains("hung", StringComparison.Ordinal), $"{busy.RunningOperation} | {busy.Note}");
        Assert.DoesNotContain("hung", busy.Note ?? "");
    }

    [Fact]
    public async Task Status_lists_the_server_s_and_the_unsaved_documents_and_counts_the_rest()
    {
        // S149 (b): with 36 to 190 documents loaded, nearly all the user's, sw_status and doc_list gave every one in full
        // (20 000 to 60 000 characters a call) to learn that none or three were unsaved. sw_status now lists the server's
        // documents and the unsaved ones and counts the rest; doc_list takes that filter.
        var docs = new DocumentService(S);
        var foreign = new List<string>();
        try
        {
            string clean = await NewPartAsync("s149_clean");     // the server's, saved state (new and empty)
            string dirty = await BlockAsync("s149_dirty");       // the server's, unsaved
            for (int i = 0; i < 34; i++) foreign.Add(await TestHooks.NewForeignPartAsync(S));
            Assert.True(await TestHooks.SetSaveFlagRawAsync(S, foreign[0])); // one of the user's, unsaved
            var all = (await docs.ListAsync()).Documents;
            Assert.InRange(all.Count, 36, int.MaxValue);
            string userDirty = all.Single(d => d.Title == foreign[0]).Handle;
            Assert.False(all.Single(d => d.Handle == clean).Dirty);
            var mine = all.Where(d => d.Access != "foreign").Select(d => d.Handle).ToHashSet();
            var unsaved = all.Where(d => d.Dirty).Select(d => d.Handle).ToHashSet();
            var either = mine.Union(unsaved).ToHashSet();
            Assert.Subset(either, new HashSet<string> { clean, dirty, userDirty });

            var st = await new SessionService(S).StatusAsync();
            var listed = st.Documents!.Select(d => d.Handle).ToHashSet();
            Assert.True(listed.SetEquals(either), $"sw_status listed {listed.Count} of {all.Count} documents: [{string.Join(", ", listed.Order())}], " +
                $"the server's and the unsaved: [{string.Join(", ", either.Order())}]");
            Assert.Equal(all.Count - either.Count, st.MoreOpen);
            Assert.Contains($"{all.Count - either.Count} more open", st.Note);
            Assert.Contains("doc_list", st.Note);
            Assert.True(st.Documents!.Single(d => d.Handle == dirty).Dirty); // listed in full, as before

            async Task<HashSet<string>> Filtered(string f)
            {
                var r = await docs.ListAsync(f);
                Assert.Equal(all.Count, r.Total);
                return r.Documents.Select(d => d.Handle).ToHashSet();
            }
            Assert.True((await Filtered("owned")).SetEquals(mine));
            Assert.True((await Filtered("dirty")).SetEquals(unsaved));
            Assert.True((await Filtered("owned,dirty")).SetEquals(either));
            Assert.Null((await docs.ListAsync()).Total);
            Assert.Equal(ErrorCodes.InvalidArgument, (await Assert.ThrowsAsync<SwException>(() => docs.ListAsync("mine"))).Code);
        }
        finally
        {
            foreach (string t in foreign) await TestHooks.CloseRawAsync(S, t);
        }
    }

    [Fact]
    public async Task A_handle_whose_document_was_closed_and_opened_again_outside_is_found_by_its_path_as_the_user_s()
    {
        // S193: doc_activate by a handle whose document was closed and opened again outside the server (its COM object
        // disconnected) failed DOC_CLOSED, while by title it worked. The handle is found again by its path and kept; the
        // document is the user's now, an opening the server did not make: owned (through doc_activate, which prunes
        // nothing) and adopted (through doc_list, which prunes) both come back foreign, and the first call says so.
        var docs = new DocumentService(S);
        string dir = Path.Combine(Path.GetTempPath(), $"swmcp_reopen_{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        string doc = await BlockAsync("reopen");
        string file = Path.Combine(dir, "reopen.sldprt");
        await docs.SaveAsync(doc, "as", file, false);
        string title = (await docs.ListAsync()).Documents.Single(x => x.Handle == doc).Title;
        await TestHooks.CloseRawAsync(S, title);
        string raw = await TestHooks.OpenRawAsync(S, file);
        try
        {
            var r = await docs.ActivateAsync(doc, false);
            Assert.Equal(doc, r.Document.Handle);
            Assert.Equal("foreign", r.Document.Access);
            Assert.Contains(r.Warnings ?? [], w => w.Contains("opened again outside this server") && w.Contains("no longer owned"));
            // S286: the note of doc_activate says it too, instead of calling a part the server made "the user's document".
            Assert.Contains("closed and opened again outside this server", r.Message);
            Assert.Contains("no longer owned", r.Message);
            Assert.DoesNotContain("the user's document", r.Message);
            Assert.Contains("allowEdit=true", r.Message);
            // S286: doc_close's refusal, on the same handle, says why and names the way to close it.
            var close = await Assert.ThrowsAsync<SwException>(() => docs.CloseAsync(doc, false, false));
            Assert.Equal(ErrorCodes.NotOwned, close.Code);
            Assert.Contains("closed and opened again outside this server", close.Message);
            Assert.Contains("no longer owned", close.Message);
            Assert.DoesNotContain("the user's document", close.Message);
            Assert.Contains("allowEdit=true", close.Hint);
            var write =await Assert.ThrowsAsync<SwException>(() => new SketchService(S).StartAsync(doc, new EntityRef { Name = "top" }, false));
            Assert.Equal(ErrorCodes.NotOwned, write.Code);
            // S282: the refusal says why it is foreign, after doc_activate said so already, not "did not create or open".
            Assert.Contains("closed and opened again outside this server", write.Message);
            Assert.Contains("no longer owned", write.Message);
            Assert.DoesNotContain("did not create or open", write.Message);
            Assert.Equal(doc, (await docs.ActivateAsync(raw, false)).Document.Handle);

            Assert.Equal("adopted", (await docs.ActivateAsync(doc, allowEdit: true)).Document.Access);
            await TestHooks.CloseRawAsync(S, raw);
            raw = await TestHooks.OpenRawAsync(S, file);
            Assert.Equal("foreign", (await docs.ListAsync()).Documents.Single(x => x.Handle == doc).Access);
            var again = await docs.ActivateAsync(doc, false);
            Assert.Contains(again.Warnings ?? [], w => w.Contains("no longer adopted"));
            Assert.Contains("no longer adopted", again.Message);
        }
        finally
        {
            await TestHooks.CloseRawAsync(S, raw);
            try { Directory.Delete(dir, recursive: true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the sweep removes it */ }
        }
    }

    [Fact]
    public async Task A_part_closed_and_opened_again_outside_reads_foreign_when_doc_activate_by_title_comes_first()
    {
        // S289: after a part made by doc_new was closed and opened again outside the server, doc_activate by its title as
        // the first call read it owned, under its old handle, with no word; doc_close then closed it as owned. The title
        // resolves to the new document, whose entry was found by its path and took it over before any check of the old
        // one. The reopen reads the same whatever the first call: foreign, and said.
        var docs = new DocumentService(S);
        string dir = Path.Combine(Path.GetTempPath(), $"swmcp_reopen_{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        string doc = await BlockAsync("reopen-title");
        string file = Path.Combine(dir, "reopen-title.sldprt");
        await docs.SaveAsync(doc, "as", file, false);
        string title = (await docs.ListAsync()).Documents.Single(x => x.Handle == doc).Title;
        await TestHooks.CloseRawAsync(S, title);
        string raw = await TestHooks.OpenRawAsync(S, file);
        try
        {
            var r = await docs.ActivateAsync(raw, false);
            Assert.Equal(doc, r.Document.Handle);
            Assert.Equal("foreign", r.Document.Access);
            Assert.Contains(r.Warnings ?? [], w => w.Contains("opened again outside this server") && w.Contains("no longer owned"));
            Assert.Contains("closed and opened again outside this server", r.Message);
            var close = await Assert.ThrowsAsync<SwException>(() => docs.CloseAsync(raw, false, false));
            Assert.Equal(ErrorCodes.NotOwned, close.Code);
            Assert.Contains("closed and opened again outside this server", close.Message);
        }
        finally
        {
            await TestHooks.CloseRawAsync(S, raw);
            try { Directory.Delete(dir, recursive: true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* the sweep removes it */ }
        }
    }

    [Fact]
    public async Task Dirty_reads_unsaved_changes_made_through_another_process()
    {
        // S60 (a), probe kept as a test: a part holding unsaved work read dirty:false in a session with a second server
        // process. GetSaveFlag is SOLIDWORKS's own: a change through another COM client (a VBScript here) reads dirty in
        // doc_list, sw_status and doc_activate; an export and a saved copy leave it dirty, a save clears it.
        var docs = new DocumentService(S);
        string dir = Path.Combine(Path.GetTempPath(), $"swmcp_status_{Guid.NewGuid():N}");
        Directory.CreateDirectory(dir);
        try
        {
            async Task<bool> Dirty(string doc)
            {
                bool listed = (await docs.ListAsync()).Documents.Single(x => x.Handle == doc).Dirty;
                bool status = (await new SessionService(S).StatusAsync()).Documents!.Single(x => x.Handle == doc).Dirty;
                Assert.Equal(listed, status);
                return listed;
            }
            string doc = await NewPartAsync("dirty");
            var sk = new SketchService(S);
            await sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
            await sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [0, 0], WidthMm = 100, HeightMm = 60 }]);
            string f = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 })).Feature.Name;
            string file = Path.Combine(dir, "dirty.sldprt");
            await docs.SaveAsync(doc, "as", file, false);
            Assert.False(await Dirty(doc));
            await new FeatureManagementService(S).DimensionSetAsync(doc, [new DimensionValue { Name = $"D1@{f}", Value = 25 }]);
            Assert.True(await Dirty(doc));
            await new ExportService(S).ExportAsync(new ExportRequest { Doc = doc, Path = Path.Combine(dir, "dirty.stl") });
            await docs.SaveAsync(doc, "copy", Path.Combine(dir, "copy.sldprt"), false);
            Assert.True(await Dirty(doc));
            await docs.SaveAsync(doc, "inPlace", null, false);
            Assert.False(await Dirty(doc));

            // Another process changes the depth to 30 mm through COM (whole millimetres: CDbl would read the locale).
            string vbs = Path.Combine(dir, "change.vbs");
            File.WriteAllText(vbs, string.Join("\r\n",
                "Set sw = GetObject(, \"SldWorks.Application\")",
                "Set doc = sw.GetOpenDocumentByName(WScript.Arguments(0))",
                "Set d = doc.Parameter(WScript.Arguments(1))",
                "d.SystemValue = CLng(WScript.Arguments(2)) / 1000",
                "doc.EditRebuild3",
                "WScript.Echo \"saveflag \" & doc.GetSaveFlag()"));
            var psi = new System.Diagnostics.ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cscript.exe"),
                $"//nologo \"{vbs}\" \"{file}\" \"D1@{f}\" 30")
            { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
            using (var p = System.Diagnostics.Process.Start(psi)!)
            {
                string output = await p.StandardOutput.ReadToEndAsync() + await p.StandardError.ReadToEndAsync();
                await p.WaitForExitAsync();
                Assert.True(p.ExitCode == 0 && output.Contains("saveflag True"), output);
            }
            Assert.True(await Dirty(doc));
            Assert.True((await docs.ActivateAsync(doc, false)).Document.Dirty);
            Assert.Equal(30 * 100 * 60, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, V);
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* SOLIDWORKS may hold it; the sweep removes it */ }
        }
    }
}
