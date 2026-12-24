using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.LiveTests;

/// <summary>
/// The sketch-edit tools (sketch_edit, sketch_info, dimensions, relations, trim, extend, offset, fillet, chamfer, pattern,
/// mirror, convert, construction, delete) against a live SOLIDWORKS, with analytic oracles read back through sketch_info.
/// Most tests sketch on the Front plane, where sketch [x, y] is model [x, y, 0].
/// </summary>
public class SketchEditLiveTests(LiveFixture fx) : LiveTest(fx)
{
    private const double L = 1e-4; // mm tolerance for sketch geometry read back (the tools check to 1e-4 mm)

    private SketchService Sk => new(S);
    private SketchEditService Ed => new(S);

    private static SketchEntity Rect(double w, double h) => new() { Kind = "rectangle", Center = [0, 0], WidthMm = w, HeightMm = h };
    private static SketchEntity Line(double[] from, double[] to) => new() { Kind = "line", From = from, To = to };
    private static SketchEntity Centerline(double[] from, double[] to) => new() { Kind = "centerline", From = from, To = to };
    private static SketchEntity Circle(double[] center, double r) => new() { Kind = "circle", Center = center, RadiusMm = r };
    private static SketchEntity Point(double[] at) => new() { Kind = "point", At = at };
    private static EntityRef Seg(string name) => new() { Name = name };
    private static EntityRef At(double x, double y) => new() { At = [x, y] };

    /// <summary>A new part with an open sketch on <paramref name="plane"/> holding <paramref name="entities"/>.</summary>
    private async Task<(string Doc, string Sketch, SketchAddResult Added)> SketchAsync(string name, string plane, params SketchEntity[] entities)
    {
        string doc = await NewPartAsync(name);
        var st = await Sk.StartAsync(doc, new EntityRef { Name = plane }, false);
        var added = await Sk.AddAsync(doc, entities);
        return (doc, st.Sketch, added);
    }

    private static string Fmt(double[] p) => $"[{string.Join(", ", p.Select(v => v.ToString(System.Globalization.CultureInfo.InvariantCulture)))}]";

    private static string Name(SketchAddResult added, int entity) => added.Entities[entity].Segments[0];

    private static string[] Sides(SketchAddResult added, int entity) =>
        new[] { "bottom", "right", "top", "left" }.Select(k => added.Entities[entity].Sides![k]).ToArray();

    private async Task<SketchSegmentInfo> SegmentAsync(string doc, string name) =>
        Assert.Single((await Ed.InfoAsync(doc, null)).Segments, s => s.Name == name);

    private static IEnumerable<SketchSegmentInfo> Solid(SketchInfoResult info, string kind) =>
        info.Segments.Where(s => s.Kind == kind && s.Construction != true);

    private static void Near(double[] expected, double[]? actual, double tol = L)
    {
        Assert.NotNull(actual);
        Assert.Equal(expected.Length, actual!.Length);
        for (int i = 0; i < expected.Length; i++) Assert.Equal(expected[i], actual[i], tol);
    }

    /// <summary>True when the line runs between a and b (in either direction).</summary>
    private static bool Joins(SketchSegmentInfo l, double[] a, double[] b, double tol = L)
    {
        bool At(double[] p, double[]? q) => q is not null && Math.Abs(p[0] - q[0]) < tol && Math.Abs(p[1] - q[1]) < tol;
        return (At(a, l.StartMm) && At(b, l.EndMm)) || (At(a, l.EndMm) && At(b, l.StartMm));
    }

    /// <summary>Distance from p to the infinite line through the segment.</summary>
    private static double DistToLine(double[] p, SketchSegmentInfo l)
    {
        double dx = l.EndMm![0] - l.StartMm![0], dy = l.EndMm[1] - l.StartMm[1];
        return Math.Abs(dx * (p[1] - l.StartMm[1]) - dy * (p[0] - l.StartMm[0])) / Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>p mirrored about the infinite line through the segment.</summary>
    private static double[] Mirror(double[] p, SketchSegmentInfo l)
    {
        double dx = l.EndMm![0] - l.StartMm![0], dy = l.EndMm[1] - l.StartMm[1];
        double t = ((p[0] - l.StartMm[0]) * dx + (p[1] - l.StartMm[1]) * dy) / (dx * dx + dy * dy);
        double fx = l.StartMm[0] + t * dx, fy = l.StartMm[1] + t * dy;
        return [2 * fx - p[0], 2 * fy - p[1]];
    }

    private static async Task<SwException> Fails(string code, Func<Task> call)
    {
        var ex = await Assert.ThrowsAsync<SwException>(call);
        Assert.True(ex.Code == code, $"expected {code}, got {ex.ToAgentText()}");
        return ex;
    }

    // ------------------------------------------------------------------ sketch_edit

    [Fact]
    public async Task Edit_reopens_a_finished_sketch_with_its_frame()
    {
        var (doc, sketch, _) = await SketchAsync("edit", "top", Rect(100, 60));
        await Sk.FinishAsync(doc);

        var r = await Ed.EditAsync(doc, sketch);
        Assert.Equal(sketch, r.Sketch);
        Assert.Null(r.AlreadyOpen);
        Assert.Equal([1, 0, 0], r.Frame!.XAxis);
        Assert.Equal([0, 0, -1], r.Frame.YAxis);
        Assert.Equal([0, 1, 0], r.Frame.Normal);
        Assert.True(r.Segments >= 4, $"{r.Segments} segments");

        var again = await Ed.EditAsync(doc, sketch); // idempotent
        Assert.True(again.AlreadyOpen);
        var fin = await Sk.FinishAsync(doc); // the server owns the re-opened sketch
        Assert.Equal(sketch, fin.Sketch);
    }

    [Fact]
    public async Task Edit_refuses_non_sketches_unknown_names_and_a_second_open_sketch()
    {
        var (doc, sketch, _) = await SketchAsync("edit_neg", "top", Rect(100, 60));
        var boss = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Fails(ErrorCodes.InvalidArgument, () => Ed.EditAsync(doc, boss.Feature.Name));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.EditAsync(doc, "NoSuchSketch"));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.EditAsync(doc, " "));

        await Sk.StartAsync(doc, new EntityRef { At = [0, 20, 0] }, false); // a second sketch, on the top face
        await Fails(ErrorCodes.SketchState, () => Ed.EditAsync(doc, sketch));
        await Sk.FinishAsync(doc);
    }

    // ------------------------------------------------------------------ sketch_info

    [Fact]
    public async Task Info_lists_segments_contours_frame_and_dimensions()
    {
        var (doc, sketch, added) = await SketchAsync("info", "front", Rect(100, 60), Circle([0, 0], 10));
        var info = await Ed.InfoAsync(doc, null);
        Assert.True(info.Open);
        Assert.Equal(sketch, info.Sketch);
        Assert.Equal([0, 0, 1], info.Frame!.Normal);
        var lines = Solid(info, "line").Select(s => s.LengthMm!.Value).OrderBy(x => x).ToList();
        Assert.Equal(4, lines.Count);
        Assert.Equal(60, lines[0], L);
        Assert.Equal(60, lines[1], L);
        Assert.Equal(100, lines[2], L);
        Assert.Equal(100, lines[3], L);
        var bottom = Assert.Single(info.Segments, s => s.Name == added.Entities[0].Sides!["bottom"]);
        var ends = new[] { bottom.StartMm!, bottom.EndMm! }.OrderBy(p => p[0]).ToArray();
        Near([-50, -30], ends[0]);
        Near([50, -30], ends[1]);
        var circle = Assert.Single(Solid(info, "circle"));
        Assert.Equal(Name(added, 1), circle.Name);
        Assert.Equal(10, circle.RadiusMm!.Value, L);
        Near([0, 0], circle.CenterMm);
        Assert.Equal(2 * Math.PI * 10, circle.LengthMm!.Value, 1e-3);
        Assert.Equal("closed", info.Contours.Status);
        Assert.Equal(2, info.Contours.ClosedContours);
        Assert.True(info.Points > 0);

        await Ed.DimensionAddAsync(doc, [Seg(circle.Name)], "diameter", valueMm: 20);
        await Sk.FinishAsync(doc);
        var closed = await Ed.InfoAsync(doc, sketch); // a closed sketch, by name
        Assert.False(closed.Open);
        Assert.Equal(info.SegmentCount, closed.SegmentCount);
        var dim = Assert.Single(closed.Dimensions!);
        Assert.StartsWith("D1@", dim.Name);
        Assert.Equal(20, dim.Value, L);
    }

    [Fact]
    public async Task Info_lists_the_points_on_no_segment_and_none_that_a_shape_brings()
    {
        // S226: a centre rectangle's centre, an ellipse's axis ends, a spline's inner points and a text's place are points on
        // no segment's end or centre too, and are the shapes' own.
        var (doc, sketch, _) = await SketchAsync("s226_info", "front", Rect(40, 20),
            new SketchEntity { Kind = "ellipse", Center = [0, 50], MajorRadiusMm = 12, MinorRadiusMm = 6 },
            new SketchEntity { Kind = "spline", Points = [[60, 40], [70, 50], [80, 45], [90, 60]] },
            new SketchEntity { Kind = "polygon", Center = [60, 0], Sides = 6, CircumradiusMm = 10 },
            new SketchEntity { Kind = "text", At = [0, 80], HeightMm = 5, Text = "AB" });
        Assert.Null((await Ed.InfoAsync(doc, null)).FreePoints);
        await Sk.AddAsync(doc, [Point([-50, 5])]);
        string dim = (await Ed.DimensionAddAsync(doc, [new EntityRef { Name = "origin" }, At(-50, 5)], "horizontal")).Dimension.Name;
        async Task CheckAsync(string? name)
        {
            var info = await Ed.InfoAsync(doc, name);
            var p = Assert.Single(info.FreePoints!);
            Near([-50, 5], p.AtMm);
            Assert.Equal([dim], p.HeldBy!);
            Assert.Null(info.FreePointCount);
        }
        await CheckAsync(null);
        await Sk.FinishAsync(doc);
        await CheckAsync(sketch);
    }

    [Fact]
    public async Task Info_gives_an_arc_its_mid_point_so_a_slots_ends_read_as_bulging_out()
    {
        // S226: start, end and centre are the same for the half circle that bulges out and the one that bulges in.
        var (doc, _, added) = await SketchAsync("s226_mid", "front",
            new SketchEntity { Kind = "slot", From = [100, 0], To = [120, 0], WidthMm = 8 },
            new SketchEntity { Kind = "arc", Center = [0, 0], RadiusMm = 10, StartDeg = 0, EndDeg = 270 },
            new SketchEntity { Kind = "arc", Start = [40, 0], Mid = [50, -10], End = [60, 0] }, Circle([0, 50], 5));
        var info = await Ed.InfoAsync(doc, null);
        double[] Mid(string name) => Assert.Single(info.Segments, s => s.Name == name).MidMm!;
        var ends = added.Entities[0].Segments.Where(n => info.Segments.Single(s => s.Name == n).Kind == "arc").Select(Mid).OrderBy(m => m[0]).ToList();
        Assert.Equal(2, ends.Count);
        Near([96, 0], ends[0]);
        Near([124, 0], ends[1]);
        Near([10 * Math.Cos(135 * Math.PI / 180), 10 * Math.Sin(135 * Math.PI / 180)], Mid(Name(added, 1)));
        Near([50, -10], Mid(Name(added, 2)));
        Assert.All(info.Segments.Where(s => s.Kind != "arc"), s => Assert.Null(s.MidMm));

        string doc3 = await NewPartAsync("s226_mid3d");
        await Sk.StartAsync(doc3, null, true);
        double c = 10 * Math.Sqrt(2); // half circles of radius 10√2 about [10, 0, 10], one through each side
        await Sk.AddAsync(doc3, [new SketchEntity { Kind = "arc", Start = [0, 0, 0], Mid = [10, c, 10], End = [20, 0, 20] },
            new SketchEntity { Kind = "arc", Start = [50, 0, 0], Mid = [60, -10, 0], End = [70, 0, 0] }]);
        var three = await Ed.InfoAsync(doc3, null);
        Near([10, c, 10], three.Segments[0].MidMm);
        Near([60, -10, 0], three.Segments[1].MidMm);
        Assert.Null(three.FreePoints); // a 3D arc's own inner point is not one
    }

    [Fact]
    public async Task A_centre_form_arc_runs_from_start_to_end_as_far_as_asked_in_a_3D_sketch_too()
    {
        // S319: in a 3D sketch an arc over 180 degrees was drawn the short way round (270 as 90), and nothing said so.
        (double Start, double End, double Sweep)[] arcs = [(0, 90, 90), (0, 180, 180), (30, 210, 180), (90, 270, 180), (135, 315, 180),
            (0, 179.99, 179.99), (0, 180.0001, 180.0001), (0, 180.01, 180.01), (0, 200, 200), (0, 270, 270), (0, 270.01, 270.01),
            (0, 359, 359), (90, 0, 270), (0, -90, 270), (-45, 200, 245), (0, 450, 90)];
        foreach (bool three in new[] { true, false })
        {
            string doc = await NewPartAsync("s319" + three);
            await Sk.StartAsync(doc, three ? null : new EntityRef { Name = "front" }, three);
            double[] P(double x, double y) => three ? [x, y, 7] : [x, y];
            var added = await Sk.AddAsync(doc, arcs.Select((a, i) => new SketchEntity
            {
                Kind = "arc", Center = P(30 * i, 50), RadiusMm = 5, StartDeg = a.Start, EndDeg = a.End,
            }).Append(new SketchEntity { Kind = "arc", Center = P(0, 0), RadiusMm = 5, StartDeg = 30, EndDeg = 390 }).ToArray());
            Assert.Null(added.Warnings);
            Assert.All(arcs.Select((a, i) => (a.Sweep, i)), x => Assert.Contains(
                FormattableString.Invariant($"sweep {x.Sweep}°"), added.Entities[x.i].Checks!));
            var info = await Ed.InfoAsync(doc, null);
            var wrong = new List<string>();
            for (int i = 0; i < arcs.Length; i++)
            {
                var (start, end, sweep) = arcs[i];
                var s = Assert.Single(info.Segments, x => x.Name == Name(added, i));
                double mid = (start + sweep / 2) * Math.PI / 180, len = 5 * sweep * Math.PI / 180;
                double off = Math.Sqrt(Math.Pow(s.MidMm![0] - 30 * i - 5 * Math.Cos(mid), 2) + Math.Pow(s.MidMm[1] - 50 - 5 * Math.Sin(mid), 2));
                if (Math.Abs(s.LengthMm!.Value - len) > L || off > L)
                    wrong.Add($"3D {three}, {start} to {end}: length {s.LengthMm} for {len:0.###}, its mid point {off:0.###} mm off");
            }
            Assert.True(wrong.Count == 0, string.Join("; ", wrong));
            Assert.Equal("circle", Assert.Single(info.Segments, x => x.Name == Name(added, arcs.Length)).Kind);
        }
    }

    [Fact]
    public async Task UnderDefined_leaves_out_the_points_a_shape_brings()
    {
        // S319: a 3D arc's own inner point read as a free point on no segment.
        string doc = await NewPartAsync("s319_under");
        await Sk.StartAsync(doc, null, true);
        string arc = Name(await Sk.AddAsync(doc, [new SketchEntity { Kind = "arc", Center = [0, 50, 0], RadiusMm = 5, StartDeg = 0, EndDeg = 90 }]), 0);
        Assert.Equal([arc], (await Ed.InfoAsync(doc, null)).UnderDefined!);
        await Sk.AddAsync(doc, [Point([5, 6, 7])]);
        Assert.Equal([arc, "point [5, 6, 7]"], (await Ed.InfoAsync(doc, null)).UnderDefined!);
        await Ed.RelationAddAsync(doc, "fix", [Seg(arc)]); // its ends slide along it still
        Assert.Equal([$"{arc} start", $"{arc} end", "point [5, 6, 7]"], (await Ed.InfoAsync(doc, null)).UnderDefined!);

        // A 2D sketch's: a centre rectangle's centre, an ellipse's axis ends, a spline's inner points, a text's place.
        var (flat, _, added) = await SketchAsync("s319_under2d", "front",
            new SketchEntity { Kind = "rectangle", Center = [40, 0], WidthMm = 20, HeightMm = 10 },
            new SketchEntity { Kind = "ellipse", Center = [0, 50], MajorRadiusMm = 12, MinorRadiusMm = 6 },
            new SketchEntity { Kind = "spline", Points = [[60, 40], [70, 50], [80, 45], [90, 60]] },
            new SketchEntity { Kind = "text", At = [0, 80], HeightMm = 5, Text = "AB" }, Point([-50, 5]), Line([0, 20], [30, 20]), Point([10, 20]));
        await Ed.RelationAddAsync(flat, "coincident", [new EntityRef { Type = "sketch_point", At = [10, 20] }, Seg(Name(added, 5))]);
        var under = (await Ed.InfoAsync(flat, null)).UnderDefined!; // a point on one line slides along it: its own, not the line's
        Assert.Equal(["point [-50, 5]", "point [10, 20]"], under.Where(x => x.StartsWith("point", StringComparison.Ordinal)));
        Assert.Contains(Name(added, 1), under);
        Assert.Contains(Name(added, 2), under);

        // A dimensioned corner filleted or chamfered leaves its virtual sharp, where the two lines would meet.
        foreach (bool chamfer in new[] { false, true })
        {
            var (part, _, corner) = await SketchAsync("s319_sharp" + chamfer, "front", Line([10, 0], [40, 0]), Line([40, 0], [40, 30]));
            await Ed.DimensionAddAsync(part, [new EntityRef { Name = "origin" }, At(40, 0)], "horizontal");
            string made = Assert.Single((chamfer ? await Ed.ChamferAsync(part, null, [40, 0], "equal", 5) : await Ed.FilletAsync(part, null, [40, 0], 5)).Created!).Name;
            Assert.Equal(new[] { Name(corner, 0), Name(corner, 1), made }.Order(StringComparer.Ordinal),
                (await Ed.InfoAsync(part, null)).UnderDefined!.Order(StringComparer.Ordinal));
        }
    }

    [Fact]
    public async Task Info_gives_a_texts_position_height_and_angle_where_it_was_added()
    {
        // On the Top plane, where sketch [x, y] is model [x, 0, -y]: a position in model coordinates would read otherwise.
        var (doc, sketch, added) = await SketchAsync("text_at", "top", new SketchEntity { Kind = "text", Text = "MCP 42", At = [-30, -5], HeightMm = 10 });
        string name = Name(added, 0);
        foreach (var info in new[] { await Ed.InfoAsync(doc, null), await FinishedInfoAsync() })
        {
            var t = Assert.Single(info.Segments, s => s.Name == name);
            Assert.Equal("text", t.Kind);
            Assert.Equal("MCP 42", t.Text);
            Near([-30, -5], t.AtMm);
            Assert.Equal(10, t.HeightMm!.Value, L);
            Assert.Equal(0, t.AngleDeg!.Value, 1e-6);
        }
        // The position is the left end of the baseline: the outlines start a side bearing to its right and stand on it,
        // up to the height (round letters overshoot both lines a little). Sketch y is model -z here.
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Sketch = sketch, DepthMm = 2 });
        var box = (await new InspectService(S).ModelInfoAsync(doc)).Box!;
        Assert.InRange(box.Min[0], -30, -29);
        Assert.InRange(-box.Max[2], -5.5, -5);
        Assert.InRange(-box.Min[2], 5, 5.5);

        async Task<SketchInfoResult> FinishedInfoAsync()
        {
            await Sk.FinishAsync(doc);
            return await Ed.InfoAsync(doc, sketch);
        }
    }

    [Fact]
    public async Task Info_needs_an_open_sketch_or_a_sketch_name()
    {
        string doc = await NewPartAsync("info_neg");
        await Fails(ErrorCodes.SketchState, () => Ed.InfoAsync(doc, null));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.InfoAsync(doc, "NoSuchSketch"));
    }

    // ------------------------------------------------------------------ sketch_dimension_add

    [Fact]
    public async Task Dimension_80_on_a_100_wide_rectangle_makes_the_side_80()
    {
        // Top Plane: the text point goes through the sketch → model mapping.
        var (doc, sketch, added) = await SketchAsync("dim", "top", Rect(100, 60));
        string bottom = added.Entities[0].Sides!["bottom"];
        var r = await Ed.DimensionAddAsync(doc, [Seg(bottom)], "linear", valueMm: 80);
        Assert.Equal(sketch, r.Sketch);
        Assert.StartsWith("D1@" + sketch, r.Dimension.Name);
        Assert.Equal(80, r.Dimension.Value, L);
        Assert.Equal("mm", r.Dimension.Unit);
        Assert.Null(r.Dimension.Driven);
        Assert.Equal(80, r.Measured!.Value, L);
        Assert.Equal(80, (await SegmentAsync(doc, bottom)).LengthMm!.Value, L);

        // The height is independent of the width: a vertical dimension of 50 on the left side.
        string left = added.Entities[0].Sides!["left"];
        var v = await Ed.DimensionAddAsync(doc, [Seg(left)], "vertical", valueMm: 50);
        Assert.Equal(50, v.Dimension.Value, L);
        var ls = await SegmentAsync(doc, left);
        Assert.Equal(50, Math.Abs(ls.EndMm![1] - ls.StartMm![1]), L);
        Assert.Equal(80, (await SegmentAsync(doc, bottom)).LengthMm!.Value, L); // the first dimension still holds
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal(2, info.Dimensions!.Count);
    }

    /// <summary>
    /// S65 (p): dimension_set of a dimension of the open sketch is set there, the sketch solved and the value read back, the
    /// sketch left open, not refused; a batch that also holds another feature's dimension is refused, nothing set.
    /// </summary>
    [Fact]
    public async Task Dimension_set_of_the_open_sketch_s_dimension_solves_it_and_leaves_it_open()
    {
        var (doc, _, _) = await SketchAsync("dimset_open", "top", Rect(100, 60));
        var block = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        string depth = block.Dimensions!.First(x => x.Unit == "mm" && Math.Abs(x.Value - 20) < 1e-6).Name;

        var st = await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        string line = Name(await Sk.AddAsync(doc, [Line([0, 40], [10, 40])]), 0);
        var d1 = await Ed.DimensionAddAsync(doc, [Seg(line)], "linear", valueMm: 10);
        var fm = new FeatureManagementService(S);

        var r = await fm.DimensionSetAsync(doc, [new DimensionValue { Name = d1.Dimension.Name, Value = 12 }]);
        var c = Assert.Single(r.Changes);
        Assert.Equal(10, c.Previous, 1e-9);
        Assert.Equal(12, c.Value, 1e-9);
        Assert.Equal(12, (await SegmentAsync(doc, line)).LengthMm!.Value, L); // read in the sketch, still open
        Assert.Equal(st.Sketch, r.Sketch);
        Assert.Null(r.VolumeDeltaMm3); // no rebuild: sketch_finish gives the change

        // With another feature's dimension in the batch: refused (its rebuild would close the sketch), nothing set.
        var mixed = await Assert.ThrowsAsync<SwException>(() => fm.DimensionSetAsync(doc,
            [new DimensionValue { Name = d1.Dimension.Name, Value = 15 }, new DimensionValue { Name = depth, Value = 30 }]));
        Assert.Equal(ErrorCodes.SketchState, mixed.Code);
        Assert.Contains(depth, mixed.Message);
        Assert.Equal(12, (await SegmentAsync(doc, line)).LengthMm!.Value, L);

        // A value the sketch cannot solve (a triangle's side longer than the other two): refused, the value set back.
        var tri = await Sk.AddAsync(doc, [Line([0, 60], [10, 60]), Line([10, 60], [5, 68]), Line([5, 68], [0, 60])]);
        var sides = new List<string>();
        for (int i = 0; i < 3; i++)
            sides.Add((await Ed.DimensionAddAsync(doc, [Seg(Name(tri, i))], "linear")).Dimension.Name);
        var impossible = await Assert.ThrowsAsync<SwException>(() => fm.DimensionSetAsync(doc, [new DimensionValue { Name = sides[0], Value = 25 }]));
        Assert.Equal(ErrorCodes.VerifyFailed, impossible.Code);
        Assert.Contains("the sketch became no_solution. The previous values were restored.", impossible.Message);
        Assert.Equal(10, (await SegmentAsync(doc, Name(tri, 0))).LengthMm!.Value, L);
        Assert.Equal(12, (await SegmentAsync(doc, line)).LengthMm!.Value, L);

        await Sk.FinishAsync(doc);
        Assert.Equal(120000, (await new InspectService(S).ModelInfoAsync(doc)).VolumeMm3!.Value, 1e-3);
    }

    [Fact]
    public async Task Diameter_and_angular_dimensions_drive_the_geometry()
    {
        var (doc, _, added) = await SketchAsync("dim_kinds", "front",
            Circle([-40, 0], 10), Line([20, 0], [70, 0]), Line([20, 0], [55, 35]));
        string circle = Name(added, 0), l1 = Name(added, 1), l2 = Name(added, 2);

        var dia = await Ed.DimensionAddAsync(doc, [Seg(circle)], "diameter", valueMm: 30);
        Assert.Equal(30, dia.Dimension.Value, L);
        Assert.Equal(15, (await SegmentAsync(doc, circle)).RadiusMm!.Value, L);

        var ang = await Ed.DimensionAddAsync(doc, [Seg(l1), Seg(l2)], "angular", valueDeg: 60);
        Assert.Equal("deg", ang.Dimension.Unit);
        Assert.Equal(60, ang.Dimension.Value, 1e-6);
        Assert.Equal(60, ang.Measured!.Value, 1e-4);
        var a = await SegmentAsync(doc, l1);
        var b = await SegmentAsync(doc, l2);
        double Dir(SketchSegmentInfo s) => Math.Atan2(s.EndMm![1] - s.StartMm![1], s.EndMm[0] - s.StartMm[0]);
        double between = Math.Abs(Dir(a) - Dir(b)) * 180 / Math.PI % 180;
        Assert.True(Math.Abs(between - 60) < 1e-3 || Math.Abs(between - 120) < 1e-3, $"angle between the lines is {between}°");
    }

    [Fact]
    public async Task Radial_horizontal_and_point_to_point_vertical_dimensions_drive_the_geometry()
    {
        var (doc, _, added) = await SketchAsync("dim_more", "front",
            Circle([0, 0], 10), Line([20, 0], [50, 40]), Circle([60, 0], 3), Circle([80, 10], 3));
        string circle = Name(added, 0), line = Name(added, 1), c1 = Name(added, 2), c2 = Name(added, 3);

        var rad = await Ed.DimensionAddAsync(doc, [Seg(circle)], "radial", valueMm: 12);
        Assert.Equal(12, rad.Dimension.Value, L);
        Assert.Equal(12, (await SegmentAsync(doc, circle)).RadiusMm!.Value, L);

        // The slanted line's horizontal extent (30 → 20), not its length (50).
        var hor = await Ed.DimensionAddAsync(doc, [Seg(line)], "horizontal", valueMm: 20);
        Assert.Equal(20, hor.Measured!.Value, L);
        var ls = await SegmentAsync(doc, line);
        Assert.Equal(20, Math.Abs(ls.EndMm![0] - ls.StartMm![0]), L);

        // Between the two circle centers (Δy 10 → 25).
        var ver = await Ed.DimensionAddAsync(doc, [At(60, 0), At(80, 10)], "vertical", valueMm: 25);
        Assert.Equal(25, ver.Dimension.Value, L);
        Assert.Equal(25, Math.Abs((await SegmentAsync(doc, c2)).CenterMm![1] - (await SegmentAsync(doc, c1)).CenterMm![1]), L);
        Assert.Equal(3, (await Ed.InfoAsync(doc, null)).Dimensions!.Count);
    }

    [Fact]
    public async Task Angular_dimension_on_the_top_plane_takes_the_drawn_angle()
    {
        // Top Plane (sketch y = model -z): the text point goes to AddDimension2 in model coordinates. Read in sketch
        // coordinates it would land in the other angle (126.87°), and the drawn 53.13° could not be set to 60°.
        var (doc, _, added) = await SketchAsync("dim_angle_top", "top", Line([0, 100], [50, 100]), Line([0, 100], [30, 140]));
        string l1 = Name(added, 0), l2 = Name(added, 1);
        var ang = await Ed.DimensionAddAsync(doc, [Seg(l1), Seg(l2)], "angular", valueDeg: 60);
        Assert.Equal(60, ang.Dimension.Value, 1e-6);
        Assert.Equal(60, ang.Measured!.Value, 1e-4);
        var a = await SegmentAsync(doc, l1);
        var b = await SegmentAsync(doc, l2);
        double Dir(SketchSegmentInfo s) => Math.Atan2(s.EndMm![1] - s.StartMm![1], s.EndMm[0] - s.StartMm[0]);
        double between = Math.Abs(Dir(a) - Dir(b)) * 180 / Math.PI % 180;
        Assert.True(Math.Abs(between - 60) < 1e-3 || Math.Abs(between - 120) < 1e-3, $"angle between the lines is {between}°");
    }

    [Fact]
    public async Task Angular_dimension_takes_the_supplement_when_textAt_is_in_it()
    {
        // A slope rising 7.5° from the end of a flat line: the rays from the shared vertex make 172.5°, and textAt inside
        // the 7.5° (between the flat line extended and the slope) asks for the supplement.
        var (doc, _, added) = await SketchAsync("dim_angle_supplement", "front", Line([-10, 35], [0, 35]), Line([0, 35], [240, 66.6]));
        string l1 = Name(added, 0), l2 = Name(added, 1);
        var ang = await Ed.DimensionAddAsync(doc, [Seg(l1), Seg(l2)], "angular", valueDeg: 10, textAt: [100, 42]);
        Assert.Equal(10, ang.Dimension.Value, 1e-6);
        Assert.Equal(10, ang.Measured!.Value, 1e-4);
        Assert.Contains(ang.Checks, c => c.Contains("supplementary", StringComparison.Ordinal));
        var a = await SegmentAsync(doc, l1);
        var b = await SegmentAsync(doc, l2);
        double Dir(SketchSegmentInfo s) => Math.Atan2(s.EndMm![1] - s.StartMm![1], s.EndMm[0] - s.StartMm[0]);
        double between = Math.Abs(Dir(a) - Dir(b)) * 180 / Math.PI % 180;
        Assert.True(Math.Abs(between - 10) < 1e-3 || Math.Abs(between - 170) < 1e-3, $"angle between the lines is {between}°");
    }

    [Fact]
    public async Task Angular_dimension_without_textAt_points_to_the_supplement_when_the_value_lands_there()
    {
        // The same 7.5° slope with no textAt: the default text point is in the 172.5° between the rays, and 10° set on that
        // dimension goes to the angle across the vertex. Refused and removed, with a hint that names a textAt inside the
        // 7.5°, which then works.
        var (doc, _, added) = await SketchAsync("dim_angle_no_textat", "front", Line([-10, 35], [0, 35]), Line([0, 35], [240, 66.6]));
        string l1 = Name(added, 0), l2 = Name(added, 1);
        var ex = await Fails(ErrorCodes.VerifyFailed, () => Ed.DimensionAddAsync(doc, [Seg(l1), Seg(l2)], "angular", valueDeg: 10));
        Assert.Contains("across the vertex", ex.Message, StringComparison.Ordinal);
        Assert.NotNull(ex.Hint);
        var m = System.Text.RegularExpressions.Regex.Match(ex.Hint!, @"textAt \[(-?[\d.]+), (-?[\d.]+)\]");
        Assert.True(m.Success, $"no textAt in the hint: {ex.Hint}");
        // The 7.5° is the slope as drawn, not a value to pass: the hint names it as what the angle is now, and the accepted
        // call's check, read after the change, as what it was (S6).
        Assert.Matches(@"the angle that is now 7[.,]5\d*°", ex.Hint!);
        Assert.Empty((await Ed.InfoAsync(doc, null)).Dimensions ?? []);

        double[] at = [double.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture),
                       double.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture)];
        var ang = await Ed.DimensionAddAsync(doc, [Seg(l1), Seg(l2)], "angular", valueDeg: 10, textAt: at);
        Assert.Equal(10, ang.Dimension.Value, 1e-6);
        Assert.Equal(10, ang.Measured!.Value, 1e-4);
        Assert.Contains(ang.Checks, c => c.Contains("supplementary", StringComparison.Ordinal) &&
                                         System.Text.RegularExpressions.Regex.IsMatch(c, @"the angle that was 7[.,]5\d*°, not on the one between the rays, then 172[.,]4\d*°"));
    }

    [Fact]
    public async Task The_origin_takes_dimensions_and_relations()
    {
        // Top Plane: the circle center (30, 40) is 50 mm from the origin; dimension it to 40, then put the other circle's
        // center on the origin.
        var (doc, _, added) = await SketchAsync("origin_refs", "top", Circle([30, 40], 5), Circle([-20, 10], 3));
        EntityRef origin = new() { Name = "origin" };
        var dim = await Ed.DimensionAddAsync(doc, [origin, At(30, 40)], "linear", valueMm: 40);
        Assert.Equal(40, dim.Dimension.Value, L);
        var c0 = (await SegmentAsync(doc, Name(added, 0))).CenterMm!;
        Assert.Equal(40, Math.Sqrt(c0[0] * c0[0] + c0[1] * c0[1]), L);

        await Ed.RelationAddAsync(doc, "coincident", [At(-20, 10), origin]);
        Near([0, 0], (await SegmentAsync(doc, Name(added, 1))).CenterMm);
    }

    [Fact]
    public async Task A_dimension_takes_a_model_vertex_or_edge_and_drives_the_sketch_to_it()
    {
        // S65 (n). Block 100 (x) × 20 (y) × 60 (z) from the Top plane; a sketch on the Front plane (sketch [x, y] = model
        // [x, y, 0]) with a circle at [20, 5]. The block's corner at [50, 20, 30] projects to [50, 20]: 30 mm across, set
        // to 40. Its top edge along x at y 20, z 30 projects to the line y = 20: 15 mm up, set to 12 by sketch_constrain.
        string doc = await NewPartAsync("dim_model_vertex_edge");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [Rect(100, 60)]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        string circle = Name(await Sk.AddAsync(doc, [Circle([20, 5], 3)]), 0);

        var vertex = new EntityRef { Type = "vertex", At = [50, 20, 30] };
        var hor = await Ed.DimensionAddAsync(doc, [At(20, 5), vertex], "horizontal", valueMm: 40);
        Assert.Equal(40, hor.Dimension.Value, L);
        Assert.Equal(40, hor.Measured!.Value, L);
        Assert.Contains(hor.Checks!, c => c.StartsWith("value reads back 40", StringComparison.Ordinal));
        Assert.Contains(hor.Resolved!, r => r.Type == "vertex");
        Near([10, 5], (await SegmentAsync(doc, circle)).CenterMm);

        var edge = new EntityRef { Type = "edge", At = [0, 20, 30] };
        var c = await Ed.ConstrainAsync(doc, [Dim("vertical", 12, At(10, 5), edge)]);
        var step = Assert.Single(c.Steps);
        Assert.Equal(12, step.Dimension!.Value, L);
        Assert.Contains(step.Checks!, x => x.StartsWith("geometry measures 12", StringComparison.Ordinal));
        Near([10, 8], (await SegmentAsync(doc, circle)).CenterMm);
        Assert.Equal(2, (await Ed.InfoAsync(doc, null)).Dimensions!.Count);

        // Model geometry alone sizes nothing in the sketch (SOLIDWORKS would make it driven); a face is no dimension's entity.
        var alone = await Fails(ErrorCodes.InvalidArgument, () => Ed.DimensionAddAsync(doc, [vertex, edge], "vertical"));
        Assert.Contains("drives nothing in the sketch", alone.Message, StringComparison.Ordinal);
        await Fails(ErrorCodes.InvalidArgument, () => Ed.DimensionAddAsync(doc, [At(10, 8), new EntityRef { Type = "face", At = [0, 10, 30] }], "linear"));
        await Sk.FinishAsync(doc);
    }

    [Fact]
    public async Task An_over_defining_dimension_is_refused_and_removed()
    {
        var (doc, _, added) = await SketchAsync("dim_over", "front", Line([0, 0], [50, 0]));
        string line = Name(added, 0);
        await Ed.DimensionAddAsync(doc, [Seg(line)], "linear", valueMm: 40);
        try
        {
            var ex = await Assert.ThrowsAsync<SwException>(() => Ed.DimensionAddAsync(doc, [Seg(line)], "linear", valueMm: 45));
            if (ex.Code == ErrorCodes.DialogBlocking)
            {
                // The over-defining prompt was not matched by DialogRules.OverdefiningDimension: answer it so the run can go on.
                foreach (var d in S.ListDialogs()) await new SessionService(S).RespondAsync(d.HandleHex, "Cancel", false);
                Assert.Fail("The over-defining dimension prompt was not answered automatically: " + ex.Message);
            }
            Assert.Equal(ErrorCodes.VerifyFailed, ex.Code);
        }
        finally
        {
            for (int i = 0; i < 50 && S.Dispatcher.Current is not null; i++) await Task.Delay(100);
        }
        var info = await Ed.InfoAsync(doc, null);
        var dim = Assert.Single(info.Dimensions!);
        Assert.Equal(40, dim.Value, L);
        Assert.Equal(40, (await SegmentAsync(doc, line)).LengthMm!.Value, L);
    }

    [Fact]
    public async Task A_distance_between_parallel_lines_that_lie_on_each_other_is_refused_naming_that()
    {
        // S64 (r): a line made parallel to a construction line it lies on has no distance to it; SOLIDWORKS makes no
        // dimension, and the refusal said only "check that the entities can carry this dimension".
        var (doc, _, added) = await SketchAsync("dim_collinear", "front", Centerline([0, 0], [40, 0]), Line([10, 0], [30, 0]));
        string construction = Name(added, 0), line = Name(added, 1);
        await Ed.ConstrainAsync(doc, [Rel("parallel", Seg(line), Seg(construction))]);

        var ex = await Fails(ErrorCodes.InvalidArgument, () => Ed.ConstrainAsync(doc, [Dim("linear", 4.5, Seg(line), Seg(construction))]));
        Assert.Contains("lie on one line", ex.Message, StringComparison.Ordinal);
        Assert.Contains("Draw one of the lines off", ex.Hint ?? "", StringComparison.Ordinal);
        var alone = await Fails(ErrorCodes.InvalidArgument, () => Ed.DimensionAddAsync(doc, [Seg(line), Seg(construction)], "linear", valueMm: 4.5));
        Assert.Contains("lie on one line", alone.Message, StringComparison.Ordinal);
        Assert.Null((await Ed.InfoAsync(doc, null)).Dimensions);

        // Drawn off first, the same pair takes the dimension.
        await Sk.FinishAsync(doc);
        var (doc2, _, added2) = await SketchAsync("dim_apart", "front", Centerline([0, 0], [40, 0]), Line([10, 3], [30, 3]));
        await Ed.ConstrainAsync(doc2, [Rel("parallel", Seg(Name(added2, 1)), Seg(Name(added2, 0)))]);
        var ok = await Ed.ConstrainAsync(doc2, [Dim("linear", 4.5, Seg(Name(added2, 1)), Seg(Name(added2, 0)))]);
        Assert.Equal(4.5, Assert.Single(ok.Steps).Dimension!.Value, L);
    }

    [Fact]
    public async Task A_point_dimension_whose_point_misses_is_refused_naming_the_nearest_point_and_segment()
    {
        // S228 (a): a vertical dimension from the origin to {at:[0,43.5]}, the point standing at [1,43.5]. No point lay
        // within the tolerance, so the slanted line 0.057 mm away took it, reported ok as a perpendicular distance.
        var (doc, _, added) = await SketchAsync("dim_pointmiss", "front", Line([-30, 41.73], [1, 43.5]), Line([1, 43.5], [1, 10]));
        string slanted = Name(added, 0);
        var origin = new EntityRef { Name = "origin" };
        var ex = await Fails(ErrorCodes.EntityNotFound, () => Ed.ConstrainAsync(doc, [Dim("vertical", 43, origin, At(0, 43.5))]));
        Assert.Contains("[1, 43.5]", ex.Message, StringComparison.Ordinal);
        Assert.Contains(slanted, ex.Message, StringComparison.Ordinal);
        Assert.Contains("Nothing was changed", ex.Message, StringComparison.Ordinal);
        var alone = await Fails(ErrorCodes.EntityNotFound, () => Ed.DimensionAddAsync(doc, [origin, At(0, 43.5)], "vertical", valueMm: 43));
        Assert.Contains("[1, 43.5]", alone.Message, StringComparison.Ordinal);
        Assert.Null((await Ed.InfoAsync(doc, null)).Dimensions);

        // Given where it stands, the point takes the dimension and the geometry is measured.
        var ok = await Ed.ConstrainAsync(doc, [Dim("vertical", 43, origin, At(1, 43.5))]);
        Assert.Contains(Assert.Single(ok.Steps).Checks!, c => c.StartsWith("geometry measures 43", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_bare_model_point_in_a_relation_is_the_sketch_point_there()
    {
        // S228 (b): a bare {at} for a point was refused "'at' needs a 'type' (face, edge or vertex)", which did not name
        // sketch_point. In an open sketch the sketch point there comes first, in sketch or model coordinates.
        var (doc, _, added) = await SketchAsync("rel_barepoint", "front", Line([10, 5], [30, 5]), Line([40, 8], [60, 20]));
        string first = Name(added, 0), second = Name(added, 1);
        var origin = new EntityRef { Name = "origin" };
        await Ed.ConstrainAsync(doc, [Rel("coincident", new EntityRef { At = [40, 8, 0] }, new EntityRef { At = [30, 5, 0] })]);
        Near((await SegmentAsync(doc, first)).EndMm!, (await SegmentAsync(doc, second)).StartMm, 1e-6);
        await Ed.ConstrainAsync(doc, [Rel("coincident", At(10, 5), origin)]);
        Near([0, 0], (await SegmentAsync(doc, first)).StartMm);

        // No sketch point there: the refusal names sketch_point.
        var ex = await Fails(ErrorCodes.InvalidArgument, () => Ed.ConstrainAsync(doc, [Rel("coincident", new EntityRef { At = [5, 50, 0] }, origin)]));
        Assert.Contains("sketch_point", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_dimension_between_points_0_apart_that_way_names_it()
    {
        // S228 (c): a horizontal dimension from the origin to a point straight above it failed "SOLIDWORKS created no
        // horizontal dimension ... Check that the entities can carry this dimension": the points stood 0 apart that way.
        var (doc, _, _) = await SketchAsync("dim_zero", "front", Line([0, 20], [15, 30]));
        var ex = await Fails(ErrorCodes.FeatureFailed, () => Ed.ConstrainAsync(doc, [Dim("horizontal", 20.36, new EntityRef { Name = "origin" }, At(0, 20))]));
        Assert.Contains("0 mm apart horizontally", ex.Hint ?? "", StringComparison.Ordinal);
    }

    [Fact]
    public async Task Dimension_arguments_are_checked_before_anything_changes()
    {
        var (doc, _, added) = await SketchAsync("dim_args", "front", Line([0, 0], [50, 0]), Circle([0, 30], 5));
        string line = Name(added, 0), circle = Name(added, 1);
        await Fails(ErrorCodes.InvalidArgument, () => Ed.DimensionAddAsync(doc, [Seg(line)], "radial", valueMm: 5));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.DimensionAddAsync(doc, [Seg(circle)], "linear", valueMm: 5));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.DimensionAddAsync(doc, [Seg(line)], "linear", valueDeg: 30));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.DimensionAddAsync(doc, [Seg(line)], "linear", valueMm: -3));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.DimensionAddAsync(doc, [Seg(line)], "oblique", valueMm: 3));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.DimensionAddAsync(doc, [Seg("Line99")], "linear", valueMm: 3));
        Assert.Null((await Ed.InfoAsync(doc, null)).Dimensions);
    }

    // ------------------------------------------------------------------ sketch_relation_add

    [Fact]
    public async Task Horizontal_relation_levels_a_slanted_line()
    {
        var (doc, _, added) = await SketchAsync("rel_h", "front", Line([0, 0], [50, 20]));
        string line = Name(added, 0);
        var r = await Ed.RelationAddAsync(doc, "horizontal", [Seg(line)]);
        Assert.Equal(r.RelationsBefore + 1, r.RelationsAfter);
        var s = await SegmentAsync(doc, line);
        Assert.Equal(s.StartMm![1], s.EndMm![1], 1e-6);
        Assert.Contains(r.Segments!, x => x.Name == line);
    }

    [Fact]
    public async Task Equal_and_perpendicular_relations_hold_on_the_solved_geometry()
    {
        var (doc, _, added) = await SketchAsync("rel_eq", "front", Line([0, 0], [40, 0]), Line([60, 0], [90, 40]));
        string a = Name(added, 0), b = Name(added, 1);
        await Ed.RelationAddAsync(doc, "equal", [Seg(a), Seg(b)]);
        var sa = await SegmentAsync(doc, a);
        var sb = await SegmentAsync(doc, b);
        Assert.Equal(sa.LengthMm!.Value, sb.LengthMm!.Value, L);

        var r = await Ed.RelationAddAsync(doc, "perpendicular", [Seg(a), Seg(b)]);
        sa = await SegmentAsync(doc, a);
        sb = await SegmentAsync(doc, b);
        double dot = (sa.EndMm![0] - sa.StartMm![0]) * (sb.EndMm![0] - sb.StartMm![0]) + (sa.EndMm[1] - sa.StartMm[1]) * (sb.EndMm[1] - sb.StartMm[1]);
        Assert.Equal(0, dot / (sa.LengthMm!.Value * sb.LengthMm!.Value), 1e-6);
        Assert.Equal(r.RelationsBefore + 1, r.RelationsAfter);
        Assert.Equal(sa.LengthMm!.Value, sb.LengthMm!.Value, L); // the equal relation still holds
    }

    [Fact]
    public async Task Horizontal_relation_of_two_points_levels_the_circle_centers()
    {
        var (doc, _, added) = await SketchAsync("rel_hpts", "front", Circle([60, 0], 3), Circle([80, 10], 3));
        string c1 = Name(added, 0), c2 = Name(added, 1);
        var r = await Ed.RelationAddAsync(doc, "horizontal", [At(60, 0), At(80, 10)]);
        Assert.Equal(r.RelationsBefore + 1, r.RelationsAfter);
        Assert.Equal((await SegmentAsync(doc, c1)).CenterMm![1], (await SegmentAsync(doc, c2)).CenterMm![1], 1e-6);
    }

    [Fact]
    public async Task Merge_and_coincident_join_two_line_ends_into_one_point()
    {
        var (doc, _, added) = await SketchAsync("rel_merge", "front",
            Line([0, 0], [20, 0]), Line([25, 5], [40, 20]), Line([0, 50], [20, 50]), Line([25, 55], [40, 70]), Line([60, 0], [80, 0]), Point([100, 30]));
        string a1 = Name(added, 0), a2 = Name(added, 1), b1 = Name(added, 2), b2 = Name(added, 3);
        int points = (await Ed.InfoAsync(doc, null)).Points;

        var m = await Ed.RelationAddAsync(doc, "merge", [At(20, 0), At(25, 5)]);
        Assert.Equal(m.RelationsBefore, m.RelationsAfter); // a merge adds no relation: the two points become one
        Assert.Contains(m.Checks!, c => c.StartsWith("points merged"));
        Near((await SegmentAsync(doc, a1)).EndMm!, (await SegmentAsync(doc, a2)).StartMm, 1e-6);

        // SOLIDWORKS merges two end points for 'coincident' as well.
        var c = await Ed.RelationAddAsync(doc, "coincident", [At(20, 50), At(25, 55)]);
        Assert.Contains(c.Checks!, x => x.StartsWith("points merged"));
        Near((await SegmentAsync(doc, b1)).EndMm!, (await SegmentAsync(doc, b2)).StartMm, 1e-6);
        Assert.Equal(points - 2, (await Ed.InfoAsync(doc, null)).Points);

        // A free point can't merge: 'merge' makes it coincident with the line end (a relation) instead.
        var f = await Ed.RelationAddAsync(doc, "merge", [At(100, 30), At(80, 0)]);
        Assert.Equal(f.RelationsBefore + 1, f.RelationsAfter);
        Assert.Contains(f.Checks!, x => x.StartsWith("coincident relation instead"));
        Assert.Contains(f.Checks!, x => x == "point on the entity");
    }

    [Fact]
    public async Task Pierce_puts_a_point_where_a_line_of_another_sketch_crosses_the_plane()
    {
        // Sketch on Top: (10,-20) → (30,20) is model (10,0,20) → (30,0,-20), which crosses the Front plane at (20,0,0).
        string doc = await NewPartAsync("rel_pierce");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var line = await Sk.AddAsync(doc, [Line([10, -20], [30, 20])]);
        var first = await Sk.FinishAsync(doc);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [Point([5, 7])]);

        var r = await Ed.RelationAddAsync(doc, "pierce", [At(5, 7), new EntityRef { Name = Name(line, 0), Sketch = first.Sketch }]);
        Assert.Equal(r.RelationsBefore + 1, r.RelationsAfter);
        Assert.Contains(r.Checks!, c => c.StartsWith("the point lies on the curve"));
        Assert.Equal("fully", r.Constrained);
        await Fails(ErrorCodes.EntityNotFound, () => Ed.DeleteAsync(doc, [At(5, 7)])); // the point left (5, 7) ...
        await Ed.DeleteAsync(doc, [At(20, 0)]);                                          // ... for the pierce point
    }

    [Fact]
    public async Task Pierce_puts_a_point_where_a_model_edge_crosses_the_plane()
    {
        // Block 100 (x) × 20 (y) × 60 (z) from the Top plane: its edge at x = 50, y = 20 runs along z through the Front plane.
        string doc = await NewPartAsync("rel_pierce_edge");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [Rect(100, 60)]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var added = await Sk.AddAsync(doc, [Point([5, 7]), Line([0, -10], [40, -10])]);
        // A segment of the open sketch lies in its plane, so it can't be pierced.
        await Fails(ErrorCodes.InvalidArgument, () => Ed.RelationAddAsync(doc, "pierce", [At(5, 7), Seg(Name(added, 1))]));

        var r = await Ed.RelationAddAsync(doc, "pierce", [At(5, 7), new EntityRef { Type = "edge", At = [50, 20, 10] }]);
        Assert.Equal(r.RelationsBefore + 1, r.RelationsAfter);
        Assert.Contains(r.Checks!, c => c.StartsWith("the point lies on the curve"));
        await Ed.DeleteAsync(doc, [At(50, 20)]); // the point is at the pierce point
        await Sk.FinishAsync(doc);
    }

    [Fact]
    public async Task Tangent_concentric_midpoint_symmetric_collinear_parallel_intersection_and_fix_hold()
    {
        // Circle centers stand in for points, so their solved positions can be read back.
        var (doc, _, added) = await SketchAsync("rel_more", "front",
            Circle([0, 0], 10), Line([-20, 15], [20, 15]),                                            // 0, 1 tangent
            Circle([60, 0], 3), Circle([63, 2], 6),                                                    // 2, 3 concentric
            Line([90, 0], [130, 0]), Circle([100, 7], 2),                                              // 4, 5 midpoint
            Centerline([160, -20], [160, 40]), Circle([150, 10], 2), Circle([175, 12], 2),             // 6, 7, 8 symmetric
            Line([0, -40], [20, -40]), Line([30, -45], [50, -44]),                                     // 9, 10 collinear
            Line([0, -80], [20, -70]), Line([30, -80], [60, -75]),                                     // 11, 12 parallel
            Line([100, -80], [140, -40]), Line([100, -40], [140, -80]), Circle([125, -55], 2));        // 13, 14, 15 intersection
        string N(int i) => Name(added, i);
        async Task<SketchSegmentInfo> G(int i) => await SegmentAsync(doc, N(i));

        await Ed.RelationAddAsync(doc, "tangent", [Seg(N(1)), Seg(N(0))]);
        var big = await G(0);
        Assert.Equal(big.RadiusMm!.Value, DistToLine(big.CenterMm!, await G(1)), L);

        await Ed.RelationAddAsync(doc, "concentric", [Seg(N(2)), Seg(N(3))]);
        Near((await G(2)).CenterMm!, (await G(3)).CenterMm);

        await Ed.RelationAddAsync(doc, "midpoint", [At(100, 7), Seg(N(4))]);
        var ml = await G(4);
        Near([(ml.StartMm![0] + ml.EndMm![0]) / 2, (ml.StartMm[1] + ml.EndMm[1]) / 2], (await G(5)).CenterMm);

        await Ed.RelationAddAsync(doc, "symmetric", [At(150, 10), At(175, 12), Seg(N(6))]);
        Near(Mirror((await G(7)).CenterMm!, await G(6)), (await G(8)).CenterMm);

        await Ed.RelationAddAsync(doc, "collinear", [Seg(N(9)), Seg(N(10))]);
        var c9 = await G(9);
        var c10 = await G(10);
        Assert.Equal(0, DistToLine(c10.StartMm!, c9), L);
        Assert.Equal(0, DistToLine(c10.EndMm!, c9), L);

        await Ed.RelationAddAsync(doc, "parallel", [Seg(N(11)), Seg(N(12))]);
        var p11 = await G(11);
        var p12 = await G(12);
        double cross = (p11.EndMm![0] - p11.StartMm![0]) * (p12.EndMm![1] - p12.StartMm![1]) - (p11.EndMm[1] - p11.StartMm[1]) * (p12.EndMm[0] - p12.StartMm[0]);
        Assert.Equal(0, cross / (p11.LengthMm!.Value * p12.LengthMm!.Value), 1e-6);

        await Ed.RelationAddAsync(doc, "intersection", [At(125, -55), Seg(N(13)), Seg(N(14))]);
        var a = await G(13);
        var b = await G(14);
        var h = (await G(15)).CenterMm!;
        Assert.Equal(0, DistToLine(h, a), L);
        Assert.Equal(0, DistToLine(h, b), L);

        var fix = await Ed.RelationAddAsync(doc, "fix", [Seg(N(9))]);
        Assert.Equal(fix.RelationsBefore + 1, fix.RelationsAfter);
        Assert.NotEqual("over", fix.Constrained);
    }

    [Fact]
    public async Task Relation_misuse_and_conflicts_are_refused()
    {
        var (doc, _, added) = await SketchAsync("rel_neg", "front", Line([0, 0], [10, 40]), Line([20, 0], [60, 0]));
        string a = Name(added, 0), b = Name(added, 1);
        await Fails(ErrorCodes.InvalidArgument, () => Ed.RelationAddAsync(doc, "sideways", [Seg(a)]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.RelationAddAsync(doc, "parallel", [Seg(a)]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.RelationAddAsync(doc, "tangent", [Seg(a), Seg(b)]));

        await Ed.RelationAddAsync(doc, "vertical", [Seg(a)]);
        int before = (await Ed.InfoAsync(doc, null)).Relations;
        await Fails(ErrorCodes.VerifyFailed, () => Ed.RelationAddAsync(doc, "horizontal", [Seg(a)])); // conflicts with vertical
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal(before, info.Relations);
        Assert.NotEqual("over", info.Constrained);
    }

    // ------------------------------------------------------------------ sketch_constrain

    private static SketchConstraint Rel(string relation, params EntityRef[] entities) => new() { Relation = relation, Entities = entities };

    private static SketchConstraint Dim(string kind, double valueMm, params EntityRef[] entities) =>
        new() { Dimension = kind, Entities = entities, ValueMm = valueMm };

    /// <summary>
    /// Two lines from one vertex, 130° apart, on the Front plane: the first drawn toward +x, the second 60 mm long. The
    /// angle across the vertex is 50° as drawn.
    /// </summary>
    private async Task<(string Doc, string L1, string L2)> WedgeAsync(string name)
    {
        double x = 60 * Math.Cos(130 * Math.PI / 180), y = 60 * Math.Sin(130 * Math.PI / 180);
        var (doc, _, added) = await SketchAsync(name, "front", Line([0, 0], [60, 0]), Line([0, 0], [x, y]));
        return (doc, Name(added, 0), Name(added, 1));
    }

    [Fact]
    public async Task A_dimension_that_solves_to_the_mirrored_shape_says_so()
    {
        // 50° asked with textAt between the rays, which stand 130° apart: the dimension is on the 130°, and 50° turns a line
        // into the mirrored shape. The value reads back 50° and the geometry measures 50° (S42).
        var (doc, l1, l2) = await WedgeAsync("flip_dimension");
        var held = await Ed.ConstrainAsync(doc, [Rel("horizontal", Seg(l1))]);
        Assert.Null(held.Warnings);
        var ang = await Ed.DimensionAddAsync(doc, [Seg(l1), Seg(l2)], "angular", valueDeg: 50, textAt: [10.5, 22.5]);
        Assert.Equal(50, ang.Measured!.Value, 1e-4);
        Assert.NotNull(ang.Changed);
        var w = Assert.Single(ang.Warnings!, x => x.Contains("mirrored shape", StringComparison.Ordinal));
        Assert.Matches(@"already 50[.,]?\d*° across the vertex", w);
        Assert.Matches(@"textAt \[-?[\d.]+, -?[\d.]+\]", w);

        // A dimension that only moves what it measures gives no warning.
        var len = await Ed.DimensionAddAsync(doc, [Seg(l1)], "linear", valueMm: 45);
        Assert.Equal(45, len.Dimension.Value, 1e-6);
        Assert.Null(len.Warnings);

        // A line turned round: its start fixed at x = 10, its end 100 mm from a fixed point at x = -40, then 30 mm from it.
        var (doc2, _, added) = await SketchAsync("flip_line", "front", Line([10, 0], [60, 0]), Point([-40, 0]));
        string line = Name(added, 0);
        await Ed.ConstrainAsync(doc2, [Rel("horizontal", Seg(line)), Rel("fix", At(10, 0)), Rel("fix", At(-40, 0))]);
        var dim = await Ed.DimensionAddAsync(doc2, [At(60, 0), At(-40, 0)], "horizontal", valueMm: 30);
        Assert.Equal(30, dim.Dimension.Value, 1e-6);
        var w2 = Assert.Single(dim.Warnings!);
        Assert.Contains("After the horizontal dimension", w2);
        Assert.Contains($"'{line}' now runs the other way", w2);
    }

    [Fact]
    public async Task Constrain_names_the_step_that_mirrored_the_shape_and_a_relation_that_turns_a_line_says_so()
    {
        var (doc, l1, l2) = await WedgeAsync("flip_constrain");
        var r = await Ed.ConstrainAsync(doc,
        [
            Rel("horizontal", Seg(l1)),
            new SketchConstraint { Dimension = "angular", Entities = [Seg(l1), Seg(l2)], ValueDeg = 50, TextAt = [10.5, 22.5] },
        ]);
        var w = Assert.Single(r.Warnings!, x => x.Contains("mirrored shape", StringComparison.Ordinal));
        Assert.StartsWith("Step 2: The lines made", w);

        // A relation: a horizontal line whose start is fixed, its end put on a fixed point on the other side of the start.
        var (doc2, _, added) = await SketchAsync("flip_relation", "front", Line([10, 0], [60, 0]), Point([-40, 0]));
        string line = Name(added, 0);
        await Ed.ConstrainAsync(doc2, [Rel("horizontal", Seg(line)), Rel("fix", At(10, 0)), Rel("fix", At(-40, 0))]);
        var rel = await Ed.RelationAddAsync(doc2, "coincident", [At(60, 0), At(-40, 0)]);
        var w2 = Assert.Single(rel.Warnings!);
        Assert.Contains("After the 'coincident' relation", w2);
        Assert.Contains($"'{line}' now runs the other way", w2);
    }

    [Fact]
    public async Task A_dimension_that_moves_an_end_much_further_than_its_value_changed_says_so()
    {
        // A point on a fixed line that rises 80°: 5 mm more of horizontal distance from the origin moves it 28.8 mm along
        // the line (S42's second sign, the end that moves further than the value explains).
        double t = Math.Tan(80 * Math.PI / 180);
        var (doc, _, added) = await SketchAsync("far_move", "front", Line([0, 0], [20, 20 * t]), Line([-30, 0], [10, 10 * t]));
        string steep = Name(added, 0), free = Name(added, 1);
        await Ed.ConstrainAsync(doc, [Rel("fix", Seg(steep)), Rel("fix", At(-30, 0)), Rel("coincident", At(10, 10 * t), Seg(steep))]);
        var dim = await Ed.DimensionAddAsync(doc, [At(10, 10 * t), new EntityRef { Name = "origin" }], "horizontal", valueMm: 15);
        Assert.Equal(15, dim.Dimension.Value, 1e-6);
        var w = Assert.Single(dim.Warnings!);
        Assert.Contains($"'{free}' moved 28.", w);
        Assert.Contains("for a value that changed by 5 mm", w);
    }

    [Fact]
    public async Task An_arc_whose_centre_the_dimension_places_is_not_named_a_mirrored_shape()
    {
        // S181: an arc of radius 10 (centre [20, 0], -6° to 120°) whose start is fixed and whose centre is free. A horizontal
        // dimension from the origin to the centre, 20 to 21: the centre slides along the circle of radius 10 about the start,
        // to [21, 3.425], and the arc swings with it. Its ends move further than 1 mm, as they must: the dimension places the
        // arc, so its move is no sign of a mirrored shape.
        double a = -6 * Math.PI / 180, sx = 20 + 10 * Math.Cos(a), sy = 10 * Math.Sin(a);
        var (doc, _, added) = await SketchAsync("s181_centre", "front",
            new SketchEntity { Kind = "arc", Center = [20, 0], RadiusMm = 10, StartDeg = -6, EndDeg = 120 });
        string arc = Name(added, 0);
        var held = await Ed.ConstrainAsync(doc, [Rel("fix", At(sx, sy)), Dim("radial", 10, Seg(arc))]);
        Assert.Null(held.Warnings);

        var dim = await Ed.DimensionAddAsync(doc, [At(20, 0), new EntityRef { Name = "origin" }], "horizontal", valueMm: 21);
        Assert.Equal(21, dim.Dimension.Value, 1e-6);
        Assert.Null(dim.Warnings);

        // Every corner where it must be: the start kept, the centre on the circle about it, the end on the arc.
        var g = await SegmentAsync(doc, arc);
        double cy = sy + Math.Sqrt(100 - (21 - sx) * (21 - sx));
        Near([sx, sy], g.StartMm);
        Near([21, cy], g.CenterMm);
        Assert.Equal(10, g.RadiusMm!.Value, 1e-4);
        Assert.Equal(10, Math.Sqrt(Math.Pow(g.EndMm![0] - 21, 2) + Math.Pow(g.EndMm[1] - cy, 2)), 1e-4);
    }

    /// <summary>
    /// S82 (a): a trapezoid on the Front plane, 70 wide at the bottom (fixed), its sides leaning out 60° to a top 133.508
    /// wide at y 55, the top's ends symmetric about a fixed vertical centreline; the right side is a 3 mm line and a long
    /// one collinear with it, so the 3 mm line meets the top only virtually, at the top's right end. Returns the 3 mm line
    /// and the top.
    /// </summary>
    private async Task<(string Doc, string Short, string Top)> InsideOutTrapezoidAsync(string name)
    {
        double s3 = 1.5 * Math.Sqrt(3), x = 36.5 + (55 - s3) / Math.Sqrt(3); // 66.754199
        var (doc, _, added) = await SketchAsync(name, "front",
            Line([-35, 0], [35, 0]), Line([35, 0], [36.5, s3]), Line([36.5, s3], [x, 55]), Line([x, 55], [-x, 55]),
            Line([-x, 55], [-35, 0]), Centerline([0, -10], [0, 70]));
        string bottom = Name(added, 0), sh = Name(added, 1), side = Name(added, 2), top = Name(added, 3), axis = Name(added, 5);
        var held = await Ed.ConstrainAsync(doc,
        [
            Rel("fix", Seg(bottom)), Rel("fix", Seg(axis)), Rel("collinear", Seg(sh), Seg(side)), Rel("horizontal", Seg(top)),
            Rel("symmetric", At(x, 55), At(-x, 55), Seg(axis)),
        ]);
        Assert.Null(held.Warnings);
        return (doc, sh, top);
    }

    [Fact]
    public async Task An_angle_that_turns_the_shape_inside_out_warns_of_the_line_it_shrank()
    {
        // S82 (a): angular 60 between the 3 mm line and the top, textAt in the angle across the vertex (120° as drawn): the
        // sides turned to lean in 60°, the top went from 133.5 to 6.5 long. The value read back 60 and the geometry measured
        // 60 on the dimension's own angle; only `changed` showed the shape turned inside out.
        var (doc, sh, top) = await InsideOutTrapezoidAsync("s82_constrain");
        var r = await Ed.ConstrainAsync(doc,
            [new SketchConstraint { Dimension = "angular", Entities = [Seg(sh), Seg(top)], ValueDeg = 60, TextAt = [76.75, 37.7] }]);
        var now = Assert.Single(r.Changed!, c => c.Name == top);
        Assert.Equal(6.4916, now.LengthMm!.Value, 1e-3); // what SOLIDWORKS made of it: the warning tells it
        string w = Assert.Single(r.Warnings ?? [], x => x.Contains("less than half", StringComparison.Ordinal));
        Assert.StartsWith("Step 1: After the angular dimension", w);
        Assert.Matches($@"'{top}' 133\.5\d* to 6\.49\d* mm", w);
        Assert.Contains("dimension_set 'D1@", w);
        Assert.Matches(@"back to (119\.99\d*|120)\.$", w); // the angle across the vertex as drawn
    }

    [Fact]
    public async Task Dimension_set_of_a_sketch_angle_that_turns_the_shape_inside_out_warns_of_the_line_it_shrank()
    {
        // S82 (a), dimension_set: the same angle dimensioned between the rays as drawn (60°), the sketch finished, then set to
        // 120: the sides lean in and the top shrinks to 6.5. Set back to 60, the top grows again: no warning.
        var (doc, sh, top) = await InsideOutTrapezoidAsync("s82_set");
        var dim = await Ed.DimensionAddAsync(doc, [Seg(sh), Seg(top)], "angular", textAt: [49.4, 45]);
        Assert.Equal(60, dim.Dimension.Value, 1e-3);
        await Sk.FinishAsync(doc);
        var fm = new FeatureManagementService(S);
        var set = await fm.DimensionSetAsync(doc, [new DimensionValue { Name = dim.Dimension.Name, Value = 120 }]);
        string w = Assert.Single(set.Warnings ?? [], x => x.Contains("less than half", StringComparison.Ordinal));
        Assert.StartsWith($"After the dimension_set of '{dim.Dimension.Name}'", w);
        Assert.Matches($@"'{top}' 133\.5\d* to 6\.49\d* mm", w);
        Assert.Contains($"dimension_set '{dim.Dimension.Name}' back to 60", w);

        var back = await fm.DimensionSetAsync(doc, [new DimensionValue { Name = dim.Dimension.Name, Value = 60 }]);
        Assert.DoesNotContain(back.Warnings ?? [], x => x.Contains("less than half", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_centre_rectangle_names_its_two_construction_diagonals()
    {
        // S39 (a): six segments came back and sides named four; the two construction diagonals had to be guessed.
        var (doc, _, added) = await SketchAsync("rect_diag", "front", Rect(100, 60),
            new SketchEntity { Kind = "rectangle", Corners = [[100, 0], [140, 30]] });
        var centre = added.Entities[0];
        Assert.Equal(6, centre.Segments.Count);
        Assert.Equal(2, centre.Diagonals!.Count);
        Assert.Empty(centre.Diagonals.Intersect(centre.Sides!.Values));
        var info = await Ed.InfoAsync(doc, null);
        foreach (var n in centre.Diagonals)
        {
            var s = Assert.Single(info.Segments, x => x.Name == n);
            Assert.True(s.Construction);
            Assert.Equal(Math.Sqrt(100 * 100 + 60 * 60), s.LengthMm!.Value, L);
        }
        Assert.Null(added.Entities[1].Diagonals); // a corner rectangle draws none
    }

    [Fact]
    public async Task A_centre_rectangle_s_centre_point_is_named_and_dimensioned_to()
    {
        // S144: a dimension to a centre rectangle's centre was ENTITY_AMBIGUOUS "2 segments pass through": a point a little
        // off the centre of a long, low rectangle passes within the tolerance of both diagonals and of no sketch point. As a
        // sketch point it was ENTITY_NOT_FOUND with no word of the centre point 0.05 mm away; a model point was not projected.
        var (doc, _, added) = await SketchAsync("s144_centre", "top",
            new SketchEntity { Kind = "rectangle", Center = [46, -66], WidthMm = 100, HeightMm = 10 });
        var rect = added.Entities[0];
        Assert.Equal(46, rect.CenterMm![0], L);
        Assert.Equal(-66, rect.CenterMm[1], L);
        var origin = new EntityRef { Name = "origin" };

        var h = await Ed.DimensionAddAsync(doc, [origin, At(46.05, -66)], "horizontal", valueMm: 46);
        Assert.Equal(46, h.Dimension.Value, L);
        string w = Assert.Single(h.Warnings ?? [], x => x.Contains("Line5, Line6", StringComparison.Ordinal));
        Assert.Contains("used the sketch point [46, -66] where they cross, 0.05 mm away", w);

        var miss = await Assert.ThrowsAsync<SwException>(() => Ed.DimensionAddAsync(doc,
            [origin, new EntityRef { Type = "sketch_point", At = [46.05, -66] }], "vertical"));
        Assert.Equal(ErrorCodes.EntityNotFound, miss.Code);
        Assert.Contains("nearest: [46, -66] (on Line5, Line6), 0.05 mm away", miss.Message);

        var v = await Ed.DimensionAddAsync(doc, [origin, new EntityRef { At = [46, 0, 66] }], "vertical", valueMm: 66);
        Assert.Equal(66, v.Dimension.Value, L);
        Assert.Contains(v.Resolved!, r => r.Type == "sketch_point");
    }

    [Fact]
    public async Task Constrain_defines_a_rectangle_fully_in_one_call()
    {
        var (doc, sketch, added) = await SketchAsync("con_rect", "front",
            new SketchEntity { Kind = "rectangle", Corners = [[-50, -30], [50, 30]] });
        string bottom = added.Entities[0].Sides!["bottom"], left = added.Entities[0].Sides!["left"];
        // The corner is given where it is before the call; the two dimensions move it first, and the step still finds it.
        var r = await Ed.ConstrainAsync(doc,
        [
            Dim("linear", 80, Seg(bottom)),
            Dim("vertical", 40, Seg(left)),
            Rel("coincident", At(-50, -30), new EntityRef { Name = "origin" }),
        ]);
        Assert.Equal(sketch, r.Sketch);
        Assert.Equal([1, 2, 3], r.Steps.Select(s => s.Step));
        Assert.Equal("linear", r.Steps[0].Kind);
        Assert.StartsWith("D1@" + sketch, r.Steps[0].Dimension!.Name);
        Assert.Equal(40, r.Steps[1].Dimension!.Value, L);
        Assert.Equal("coincident", r.Steps[2].Relation);
        Assert.Equal(2, r.Dimensions);
        Assert.Contains(r.Steps[2].Checks!, c => c.StartsWith("relations ")); // its own count, before → after
        Assert.True(r.RelationsAfter > r.RelationsBefore);
        Assert.Equal("fully", r.Constrained);
        Assert.NotNull(r.Changed);

        var b = await SegmentAsync(doc, bottom);
        Assert.Equal(80, b.LengthMm!.Value, L);
        Assert.Equal(40, (await SegmentAsync(doc, left)).LengthMm!.Value, L);
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal("fully", info.Constrained);
        // The bottom-left corner sits on the origin.
        Assert.Contains(info.Segments, s => s.Kind == "line" && new[] { s.StartMm, s.EndMm }.Any(p => Math.Abs(p![0]) < L && Math.Abs(p[1]) < L));
    }

    [Fact]
    public async Task Constrain_follows_a_point_through_a_merge()
    {
        var (doc, _, added) = await SketchAsync("con_merge", "front", Line([0, 0], [20, 0]), Line([25, 5], [40, 20]));
        string a = Name(added, 0), b = Name(added, 1);
        var r = await Ed.ConstrainAsync(doc,
        [
            Rel("merge", At(20, 0), At(25, 5)),
            Dim("linear", 30, At(25, 5), At(0, 0)),
        ]);
        Assert.Contains(r.Steps[0].Checks!, c => c.StartsWith("points merged"));
        var sa = await SegmentAsync(doc, a);
        var sb = await SegmentAsync(doc, b);
        Near(sa.EndMm!, sb.StartMm, 1e-6);
        double dx = sb.StartMm![0] - sa.StartMm![0], dy = sb.StartMm[1] - sa.StartMm[1];
        Assert.Equal(30, Math.Sqrt(dx * dx + dy * dy), L);
    }

    [Fact]
    public async Task Constrain_stops_at_a_failing_step_and_keeps_the_ones_before()
    {
        var (doc, _, added) = await SketchAsync("con_fail", "front", Line([0, 0], [10, 40]), Line([20, 0], [60, 10]));
        string a = Name(added, 0), b = Name(added, 1);
        int before = (await Ed.InfoAsync(doc, null)).Relations;
        var ex = await Fails(ErrorCodes.VerifyFailed, () => Ed.ConstrainAsync(doc,
        [
            Rel("vertical", Seg(a)),
            Rel("horizontal", Seg(a)), // conflicts with step 1
            Rel("horizontal", Seg(b)),
        ]));
        Assert.Contains("Step 2 of 3", ex.Message);
        Assert.Contains("Steps 1-1 were applied and kept (vertical)", ex.Message);
        Assert.Contains("steps 3-3 were not run", ex.Message);
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal(before + 1, info.Relations); // step 1 kept, step 2 undone, step 3 not run
        var sb = await SegmentAsync(doc, b);
        Assert.NotEqual(sb.StartMm![1], sb.EndMm![1], 1e-3);
        var sa = await SegmentAsync(doc, a);
        Assert.Equal(sa.StartMm![0], sa.EndMm![0], 1e-6);
    }

    [Fact]
    public async Task Constrain_checks_every_step_before_the_first_one_runs()
    {
        var (doc, _, added) = await SketchAsync("con_args", "front", Line([0, 0], [10, 40]));
        string a = Name(added, 0);
        int before = (await Ed.InfoAsync(doc, null)).Relations;
        var ex = await Fails(ErrorCodes.EntityNotFound, () => Ed.ConstrainAsync(doc, [Rel("vertical", Seg(a)), Rel("horizontal", Seg("Line99"))]));
        Assert.Contains("steps[1]", ex.Message);
        Assert.Contains("Nothing was changed", ex.Message);
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ConstrainAsync(doc,
            [Rel("vertical", Seg(a)), new SketchConstraint { Relation = "horizontal", Dimension = "linear", Entities = [Seg(a)] }]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ConstrainAsync(doc, [Rel("vertical", Seg(a)), Rel("sideways", Seg(a))]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ConstrainAsync(doc,
            [new SketchConstraint { Relation = "vertical", Entities = [Seg(a)], ValueMm = 5 }]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ConstrainAsync(doc, [Dim("linear", -3, Seg(a))]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ConstrainAsync(doc, []));
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal(before, info.Relations); // nothing ran
        Assert.True(info.Dimensions is null || info.Dimensions.Count == 0);
    }

    [Fact]
    public async Task A_dimension_redundant_to_fixed_lines_in_an_under_defined_sketch_names_what_defines_it()
    {
        // S143: an 8-line U, three lines fixed (a fixed line's ends still slide along it), two horizontal, one vertical,
        // a midpoint on the origin and three lengths. The sketch is under-defined (Line7's ends are free), yet Line1 (its
        // ends where fixed lines meet) and the 10 mm from Line1's start up to Line5's end are already set.
        var (doc, _, added) = await SketchAsync("con_s143", "front", new SketchEntity
        {
            Kind = "polyline", Closed = true,
            Points = [[-50, -10], [50, -10], [50, 40], [40, 40], [40, 0], [-40, 0], [-40, 40], [-50, 40]],
        });
        var l = added.Entities[0].Segments;
        var r = await Ed.ConstrainAsync(doc,
        [
            Rel("fix", Seg(l[0])), Rel("fix", Seg(l[1])), Rel("fix", Seg(l[7])),
            Rel("horizontal", Seg(l[2])), Rel("horizontal", Seg(l[4])), Rel("vertical", Seg(l[3])),
            Rel("midpoint", new EntityRef { Name = "origin" }, Seg(l[4])),
            Dim("linear", 10, Seg(l[2])), Dim("linear", 40, Seg(l[3])), Dim("linear", 40, Seg(l[5])),
        ]);
        Assert.Equal("under", r.Constrained);
        var h = await Fails(ErrorCodes.VerifyFailed, () => Ed.ConstrainAsync(doc,
            [new SketchConstraint { Dimension = "horizontal", Entities = [Seg(l[0])] }]));
        var v = await Fails(ErrorCodes.VerifyFailed, () => Ed.ConstrainAsync(doc,
            [new SketchConstraint { Dimension = "vertical", Entities = [At(-50, -10), At(-40, 0)] }]));
        // Line1 set by the fixed lines through its ends; the sketch under for Line6 and Line7 (Line7's ends are loose).
        Assert.Contains($"{l[0]} is fully defined", h.Message);
        Assert.Contains($"fix: {l[1]}", h.Message);
        Assert.Contains($"under-defined segments: {l[5]}, {l[6]}.", h.Message);
        Assert.Contains("[-50, -10] is fully defined", v.Message);
        Assert.Contains("[-40, 0] is fully defined", v.Message);
        Assert.Contains($"midpoint: origin, {l[4]}", v.Message);
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal(3, info.Dimensions!.Count); // both refused dimensions removed
        Assert.Equal("under", info.Constrained);
    }

    [Fact]
    public async Task A_dimension_redundant_to_a_fixed_U_names_the_end_points_still_free()
    {
        // S264: three fixed lines of a U. The bottom line's ends are where fixed lines meet; the side lines' top ends still
        // slide along them, so the sketch reads under with no segment under-defined.
        var (doc, sketch, added) = await SketchAsync("con_s264", "front",
            new SketchEntity { Kind = "polyline", Points = [[-20, 30], [-20, 0], [20, 0], [20, 30]] });
        var l = added.Entities[0].Segments;
        var r = await Ed.ConstrainAsync(doc, [Rel("fix", Seg(l[0])), Rel("fix", Seg(l[1])), Rel("fix", Seg(l[2]))]);
        Assert.Equal("under", r.Constrained);
        var h = await Fails(ErrorCodes.VerifyFailed, () => Ed.DimensionAddAsync(doc, [Seg(l[1])], "horizontal"));
        Assert.Contains($"{l[1]} is fully defined", h.Message);
        Assert.Contains($"The sketch reads under for its under-defined points: {l[0]} start, {l[2]} end.", h.Message);

        var open = await Ed.InfoAsync(doc, null);
        Assert.Equal([$"{l[0]} start", $"{l[2]} end"], open.UnderDefined!);
        Assert.Null(open.UnderDefinedCount);
        // A line and a point drawn apart: the line named, not its own ends; the point by its place.
        string free = Name(await Sk.AddAsync(doc, [Line([50, 0], [60, 5]), Point([5, 10])]), 0);
        string[] all = [free, $"{l[0]} start", $"{l[2]} end", "point [5, 10]"];
        Assert.Equal(all.Order(StringComparer.Ordinal), (await Ed.InfoAsync(doc, null)).UnderDefined!.Order(StringComparer.Ordinal));
        await Sk.FinishAsync(doc);
        var closed = await Ed.InfoAsync(doc, sketch);
        Assert.Equal("under", closed.Constrained);
        Assert.Equal(all.Order(StringComparer.Ordinal), closed.UnderDefined!.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task An_over_defining_refusal_names_a_model_edge_by_its_id()
    {
        // S264: a line from the origin, vertical, its end on the block's bottom front edge (z 30): 30 long already.
        var (doc, _, _) = await SketchAsync("over_edge", "top", Rect(100, 60));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        string line = Name(await Sk.AddAsync(doc, [Line([0, 0], [0, -25])]), 0);
        await Ed.RelationAddAsync(doc, "coincident", [At(0, 0), new EntityRef { Name = "origin" }]);
        await Ed.RelationAddAsync(doc, "coincident", [At(0, -25), new EntityRef { Type = "edge", At = [20, 0, 30] }]);
        Assert.Equal([line], (await Ed.InfoAsync(doc, null)).UnderDefined!); // no point of the edge's hidden curve
        await Ed.RelationAddAsync(doc, "vertical", [Seg(line)]);
        Assert.Null((await Ed.InfoAsync(doc, null)).UnderDefined);
        var ex = await Fails(ErrorCodes.VerifyFailed, () => Ed.DimensionAddAsync(doc, [Seg(line)], "linear"));
        string front = Assert.Single((await new InspectService(S).EdgeListAsync(doc,
            new EntityFilter { Near = [0, 0, 30], WithinMm = 0.001 }, 10, 0, false)).Edges).Id;
        Assert.Contains($"edge {front}", ex.Message);
        Assert.DoesNotContain("a model entity", ex.Message);
        var held = Assert.Single((await Ed.InfoAsync(doc, null)).RelationList!, x => x.Entities.Contains($"edge {front}"));
        Assert.Contains($"coincident: {string.Join(", ", held.Entities)}", ex.Message); // named as sketch_info names it
    }

    [Fact]
    public async Task Sketch_add_lists_the_relations_and_merges_SOLIDWORKS_made()
    {
        // S56 (b): a rectangle drawn square came with an equal relation, a line drawn onto its corner was merged onto it,
        // and sketch_add said neither; the next dimension was then refused as over-defining.
        var (doc, _, added) = await SketchAsync("s56_add", "front",
            new SketchEntity { Kind = "rectangle", Corners = [[0, 0], [40, 40]] },
            Line([40, 40], [70, 60]),
            new SketchEntity { Kind = "polygon", Center = [0, 100], Sides = 6, CircumradiusMm = 20 },
            Line([-50, -50], [-20, -50]));
        var rect = added.Entities[0];
        Assert.NotNull(rect.Relations);
        Assert.Contains(rect.Relations!, r => r.StartsWith("equal: "));
        Assert.Equal(2, rect.Relations!.Count(r => r.StartsWith("horizontal: ")));
        Assert.Equal(2, rect.Relations!.Count(r => r.StartsWith("vertical: ")));
        Assert.Contains(rect.Relations!, r => r.StartsWith("coincident: ") && r.Contains("origin")); // its corner on the origin
        Assert.Null(rect.Merged);

        var line = added.Entities[1];
        string merged = Assert.Single(line.Merged!);
        Assert.StartsWith($"{line.Segments[0]} start merged onto [40, 40]", merged);
        Assert.Null(line.Relations);
        Assert.NotNull(added.Entities[2].Relations); // a polygon's own relations
        Assert.Null(added.Entities[3].Relations);
        Assert.Null(added.Entities[3].Merged);

        // Every relation in the sketch is one sketch_add listed.
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal(info.Relations, added.Entities.Sum(e => e.Relations?.Count ?? 0));
    }

    [Fact]
    public async Task Sketch_add_warns_when_SOLIDWORKS_moves_what_it_drew_onto_a_model_edge()
    {
        // S80 (a): a rectangle drawn 3 tall on a planar face, its bottom on the face's boundary edge and its left side on
        // the face's left edge, came back 2.5 tall: SOLIDWORKS related a corner to that edge's midpoint and solved it
        // there. The relations were listed; nothing said the shape was not the one drawn.
        string doc = await NewPartAsync("s80_moved");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-95, 40], [100, 45]] }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Sk.StartAsync(doc, new EntityRef { Type = "face", At = [0, 42, 10] }, false);
        var added = await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[100, 40, 10], [-95, 43, 10]] }]);
        var rect = added.Entities[0];
        string moved = Assert.Single(added.Warnings ?? [], w => w.StartsWith("entities[0] (rectangle) is not where it was drawn"));
        var heights = (await Ed.InfoAsync(doc, null)).Segments.Where(s => rect.Segments.Contains(s.Name) && Math.Abs(s.StartMm![0] - s.EndMm![0]) < L)
            .Select(s => s.LengthMm!.Value).ToList();
        Assert.All(heights, h => Assert.Equal(2.5, h, 1e-4)); // what SOLIDWORKS made of it: the warning tells it
        Assert.Contains("corners[1] [-95, 43] to [-95, 42.5] (0.5 mm)", moved);
        Assert.Contains("[100, 43] to [100, 42.5] (0.5 mm)", moved);
        string mid = Assert.Single(rect.Relations!, r => r.StartsWith("midpoint: "));
        Assert.Contains(mid, moved);
        Assert.DoesNotContain("coincident: ", moved); // the corner on the vertex did not move: not named

        // Drawn 1 mm over the first one's bottom, it was related to that line and pulled onto it: warned, the relation named.
        var near = await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[90, 41, 10], [-90, 44, 10]] }]);
        string pulled = Assert.Single(near.Warnings ?? [], w => w.StartsWith("entities[0] (rectangle) is not where it was drawn"));
        Assert.Contains("corners[0] [90, 41] to [90, 40] (1 mm)", pulled);
        Assert.Contains($"coincident: {rect.Sides!["bottom"]}, ", pulled);

        // One drawn clear of every edge stays where it was drawn: no warning.
        var clear = await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-50, 70, 10], [50, 80, 10]] }]);
        Assert.False(clear.Warnings?.Any(w => w.Contains("is not where it was drawn")) == true, string.Join(" | ", clear.Warnings ?? []));
    }

    [Fact]
    public async Task Sketch_add_of_every_kind_drawn_apart_stays_where_it_was_drawn()
    {
        // S80 (a)'s check against a false alarm: each kind solved where its points were asked. SOLIDWORKS snaps a point as
        // it draws onto the height or the x of another entity's point (seen: a polygon's vertex 0.28 mm onto a slot end's
        // height, 36 mm away, no relation added; the warning then is true), so the kinds stand on a staircase, no two
        // points within 4 mm in x or in y but those an entity makes so.
        var (_, _, added) = await SketchAsync("s80_kinds", "front",
            Line([0, 0], [10, 6]),
            Centerline([20, 20], [30, 26]),
            new SketchEntity { Kind = "polyline", Points = [[40, 40], [50, 44], [55, 50], [44, 55]], Closed = true },
            new SketchEntity { Kind = "rectangle", Corners = [[62, 62], [74, 69]] },
            new SketchEntity { Kind = "rectangle", Center = [88, 88], WidthMm = 14, HeightMm = 6 },
            Circle([110, 110], 4),
            new SketchEntity { Kind = "arc", Start = [122, 120], Mid = [129, 127], End = [136, 124] },
            new SketchEntity { Kind = "arc", Center = [150, 150], RadiusMm = 6, StartDeg = 20, EndDeg = 150 },
            new SketchEntity { Kind = "slot", From = [165, 165], To = [180, 172], WidthMm = 6 },
            new SketchEntity { Kind = "polygon", Center = [200, 200], Sides = 6, CircumradiusMm = 7, RotationDeg = 15 },
            new SketchEntity { Kind = "ellipse", Center = [222, 222], MajorRadiusMm = 8, MinorRadiusMm = 4, RotationDeg = 30 },
            new SketchEntity { Kind = "spline", Points = [[238, 238], [244, 247], [251, 242], [257, 251]] },
            Point([268, 268]),
            new SketchEntity { Kind = "polyline", Points = [[280, 280, 0], [292, 286, 0]] });
        Assert.Equal(14, added.Entities.Count);
        Assert.False(added.Warnings?.Any(w => w.Contains("is not where it was drawn")) == true, string.Join(" | ", added.Warnings ?? []));
        Assert.DoesNotContain(added.Warnings ?? [], w => w.Contains("was drawn square"));
    }

    [Fact]
    public async Task Sketch_add_warns_when_a_rectangle_drawn_square_gets_an_equal()
    {
        // S80 (c): a rectangle drawn 8 x 8 came back with "equal: Line2, Line1", a square for good, so a width and a height
        // driven apart later conflict. Listed among its relations; nothing said what it does.
        var (doc, _, added) = await SketchAsync("s80_square", "front",
            Rect(8, 8),
            new SketchEntity { Kind = "rectangle", Corners = [[20, 0], [30, 12]] });
        string eq = Assert.Single(added.Entities[0].Relations!, r => r.StartsWith("equal: "));
        string w = Assert.Single(added.Warnings ?? [], x => x.StartsWith("entities[0] (rectangle) was drawn square"));
        Assert.Contains(eq, w);
        Assert.DoesNotContain(added.Warnings ?? [], x => x.StartsWith("entities[1]")); // 10 x 12: no equal, no warning
        Assert.DoesNotContain(added.Warnings ?? [], x => x.Contains("is not where it was drawn"));
    }

    [Fact]
    public async Task Sketch_add_draws_a_corner_rectangle_SOLIDWORKS_refuses_on_model_edges_as_four_lines()
    {
        // S80 (d): a plate's outline on the Front plane over a frame 142 mm in front of it, its first corner where two of
        // the frame's edges meet in projection (the top edge and a post's inner edge), failed "SOLIDWORKS could not create
        // the rectangle", the hint naming degenerate geometry; the same corners as a closed polyline were drawn at once.
        string doc = await NewPartAsync("s80_edges");
        var plane = await new ReferenceService(S).PlaneAsync(new RefPlaneRequest { Doc = doc, Kind = "offset", Base = new EntityRef { Name = "front" }, OffsetMm = 142 });
        await Sk.StartAsync(doc, new EntityRef { Name = plane.Feature.Name }, false);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Closed = true, Points =
            [[-795, 80], [-105, 80], [-105, 964], [-484, 964], [-484, 1262], [-524, 1262], [-524, 964], [-755, 964], [-755, 1262], [-795, 1262]] }]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 40, Direction = "normal" });
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);

        var added = await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-755, 964], [-105, 974]] }]);
        var rect = Assert.Single(added.Entities);
        Assert.Equal(4, rect.Segments.Count);
        Assert.Equal(2, rect.Relations!.Count(r => r.StartsWith("horizontal: ")));
        Assert.Equal(2, rect.Relations!.Count(r => r.StartsWith("vertical: ")));
        Assert.Contains(rect.Checks!, c => c.StartsWith("drawn as 4 lines"));
        Assert.Null(rect.Merged); // each line starts where the one before ends: nothing to merge
        Assert.Equal("closed", added.Contours.Status);
        Assert.Equal(1, added.Contours.ClosedContours);
        Assert.DoesNotContain(added.Warnings ?? [], w => w.Contains("is not where it was drawn"));
        var info = await Ed.InfoAsync(doc, null);
        var seg = info.Segments.ToDictionary(s => s.Name);
        Assert.True(Joins(seg[rect.Sides!["bottom"]], [-755, 964], [-105, 964]));
        Assert.True(Joins(seg[rect.Sides!["right"]], [-105, 964], [-105, 974]));
        Assert.True(Joins(seg[rect.Sides!["top"]], [-105, 974], [-755, 974]));
        Assert.True(Joins(seg[rect.Sides!["left"]], [-755, 974], [-755, 964]));
        Assert.Equal(4, info.Points); // the four lines share their corners

        // One SOLIDWORKS takes stays its own corner rectangle: no such note.
        var clear = await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Corners = [[-700, 1000], [-600, 1010]] }]);
        Assert.DoesNotContain(clear.Entities[0].Checks!, c => c.StartsWith("drawn as 4 lines"));
    }

    [Fact]
    public async Task Sketch_add_of_a_hundred_lines_finishes_within_its_limit()
    {
        // S101: a profile of 112 entities in one sketch_add took 183 to 254 s and ended TIMEOUT at 50 s, completing later.
        // A closed staircase of 100 lines, each its own entity, end on end.
        var pts = new List<double[]> { new double[] { 0, 0 } };
        for (int k = 0; k < 49; k++)
        {
            var p = pts[^1];
            pts.Add([p[0], p[1] + 2]);
            pts.Add([p[0] + 2, p[1] + 2]);
        }
        pts.Add([pts[^1][0], 0]);
        pts.Add([0, 0]);
        var lines = pts.Zip(pts.Skip(1), (a, b) => Line(a, b)).ToArray();
        Assert.Equal(100, lines.Length);
        string doc = await NewPartAsync("s101_hundred");
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var added = await Sk.AddAsync(doc, lines);
        double s = clock.Elapsed.TotalSeconds;
        Assert.Equal(100, added.Entities.Count);
        Assert.Equal("closed", added.Contours.Status);
        Assert.Equal(1, added.Contours.ClosedContours);
        Assert.Equal(100, added.Contours.Segments);
        Assert.True(s < 30, $"100 lines took {s:0.0} s");
    }

    [Fact]
    public async Task An_open_chain_is_counted_as_one_open_contour_by_every_sketch_read()
    {
        // S328 (c): three sides of a rectangle read "invalid" with openContours 0, where sketch_finish's refusal says 1.
        static string Said(ContourStatus c) => $"{c.Status}, {c.ClosedContours} closed, {c.OpenContours} open";
        var (doc, _, added) = await SketchAsync("s328c", "front",
            new SketchEntity { Kind = "polyline", Points = [[0, 0], [40, 0], [40, 20], [0, 20]] });
        Assert.Equal("open, 0 closed, 1 open", Said(added.Contours));
        Assert.Equal("open, 0 closed, 1 open", Said((await Ed.InfoAsync(doc, null)).Contours!));
        var two = await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [80, 10], WidthMm = 20, HeightMm = 20 },
            Line([0, 40], [30, 40])]);
        Assert.Equal("mixed, 1 closed, 2 open", Said(two.Contours));
        var less = await Ed.DeleteAsync(doc, [new EntityRef { Name = two.Entities[1].Segments[0] }]);
        Assert.Equal("mixed, 1 closed, 1 open", Said(less.Contours!));
        var finished = await Sk.FinishAsync(doc);
        Assert.Equal("mixed, 1 closed, 1 open", Said(finished.Contours));
        // Counting them does not make the sketch a profile: the extrude refuses it as before.
        var refused = await Assert.ThrowsAsync<SwException>(() => new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 }));
        Assert.Equal(ErrorCodes.InvalidArgument, refused.Code);
        Assert.Contains("has no closed contour (mixed", refused.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sketch_add_merges_an_arc_drawn_on_a_polyline_s_ends_into_one_closed_contour()
    {
        // S65 (e): a polyline and a separate arc drawn on its two ends left those ends unmerged ("ManyOpen"), and no
        // relation could merge them ({at} twice names one point). SOLIDWORKS merges an end drawn on another only within
        // ~1e-5 mm: an arc from its centre and angles (ends at x 30 ± 4.330127) on a polyline typed to 4 decimals stayed
        // open. sketch_add merges ends that meet to 1e-4 mm, in one call and onto the ends already in the sketch.
        var (doc, _, added) = await SketchAsync("s65e", "front",
            new SketchEntity { Kind = "polyline", Points = [[34.3301, 12.5], [34.3301, 0], [25.6699, 0], [25.6699, 12.5]] },
            new SketchEntity { Kind = "arc", Center = [30, 10], RadiusMm = 5, StartDeg = 30, EndDeg = 150 });
        var c = added.Contours;
        Assert.True(c is { Status: "closed", ClosedContours: 1, OpenContours: 0, Problem: null },
            $"contours {c.Status}, {c.ClosedContours} closed, {c.OpenContours} open, problem {c.Problem ?? "none"}");
        Assert.Null(added.Entities[0].Merged);
        var arcMerged = added.Entities[1].Merged!;
        Assert.Equal(2, arcMerged.Count);
        Assert.Contains(arcMerged, m => m.Contains("merged onto [34.33, 12.5]") && m.EndsWith("0.000027 mm apart"));
        Assert.Contains(arcMerged, m => m.Contains("merged onto [25.67, 12.5]"));
        Assert.Equal(2, added.EndsMerged);
        // S87: each merge reports its gap as drawn and moves an end by at most it. The first merge had moved the arc, and the
        // second read the gap that left (0.000054) and moved the polyline's end that far from where it was typed.
        Assert.All(arcMerged, m => Assert.EndsWith("0.000027 mm apart", m));
        var polyEnds = (await Ed.InfoAsync(doc, null)).Segments.Where(s => added.Entities[0].Segments.Contains(s.Name))
            .SelectMany(s => new[] { s.StartMm!, s.EndMm! }).ToList();
        foreach (var typed in new double[][] { [34.3301, 12.5], [25.6699, 12.5] })
        {
            var read = polyEnds.MinBy(p => double.Hypot(p[0] - typed[0], p[1] - typed[1]))!;
            Assert.True(double.Hypot(read[0] - typed[0], read[1] - typed[1]) <= 0.0000275,
                $"the polyline's end typed at {Fmt(typed)} reads {Fmt(read)}");
        }

        // The arc in a later call, onto the ends of a polyline drawn before.
        var poly = await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Points = [[64.3301, 12.5], [64.3301, 0], [55.6699, 0], [55.6699, 12.5]] }]);
        Assert.Null(poly.EndsMerged);
        var arc = await Sk.AddAsync(doc, [new SketchEntity { Kind = "arc", Center = [60, 10], RadiusMm = 5, StartDeg = 30, EndDeg = 150 }]);
        Assert.Equal(2, arc.EndsMerged);
        Assert.True(arc.Contours is { Status: "closed", ClosedContours: 2, OpenContours: 0, Problem: null }, $"contours {arc.Contours.Status}");

        // Ends SOLIDWORKS merged itself (a 3-point arc on the exact ends) count as well.
        var exact = await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Points = [[100, 0], [140, 0], [140, 20], [100, 20]] },
            new SketchEntity { Kind = "arc", Start = [100, 20], Mid = [90, 10], End = [100, 0] }]);
        Assert.Equal(2, exact.EndsMerged);
        Assert.All(exact.Entities[1].Merged!, m => Assert.DoesNotContain("apart", m));
        Assert.Equal(3, exact.Contours.ClosedContours);
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal(3 * (4 + 1), info.Points); // each polyline's 4 and the arc's centre: its ends are the polyline's
        Assert.Equal(0, info.Relations); // a merge is no relation

        // Not merged: an end on a segment's middle, an end 0.001 mm off another (10 x the tolerance), one 0.2 mm off.
        var off = await Sk.AddAsync(doc, [Line([120, 0], [120, -20]), Line([140.001, 20], [160, 40]), Line([100.2, 20], [80, 40])]);
        Assert.Null(off.EndsMerged);
        Assert.All(off.Entities, e => Assert.Null(e.Merged));
        Assert.Equal(info.Points + 6, (await Ed.InfoAsync(doc, null)).Points);
    }

    [Fact]
    public async Task Sketch_add_names_ends_that_nearly_meet_and_stay_apart_as_centre_form_arcs_typed_rounded_do()
    {
        // S155: centre-form arcs end to end "at exactly the same coordinates" stayed apart ("ManyOpen"), with no word why.
        // Probed: a slot of two lines and two centre-form arcs at exact coordinates merges. Tangent arcs whose shared end
        // comes from an angle typed to 2 decimals (36.87 for atan(3/4)) are 0.000107 mm apart, past the 1e-4 mm merge.
        var (doc, _, slot) = await SketchAsync("s155", "front",
            Line([0, 5], [20, 5]), new SketchEntity { Kind = "arc", Center = [20, 0], RadiusMm = 5, StartDeg = -90, EndDeg = 90 },
            Line([20, -5], [0, -5]), new SketchEntity { Kind = "arc", Center = [0, 0], RadiusMm = 5, StartDeg = 90, EndDeg = 270 });
        Assert.True(slot.Contours is { Status: "closed", ClosedContours: 1, OpenContours: 0 }, $"slot contours {slot.Contours.Status}");
        Assert.Equal(4, slot.EndsMerged);
        Assert.Null(slot.Warnings);

        // 36.87: the ends stay apart, and the result says which, how far, and why.
        var rounded = await Sk.AddAsync(doc, [
            new SketchEntity { Kind = "arc", Center = [100, 0], RadiusMm = 120, StartDeg = 0, EndDeg = 36.87 },
            new SketchEntity { Kind = "arc", Center = [148, 36], RadiusMm = 60, StartDeg = 36.87, EndDeg = 90 }]);
        Assert.Null(rounded.EndsMerged);
        string near = Assert.Single(rounded.Warnings ?? [], w => w.Contains("nearly meet", StringComparison.Ordinal));
        string a = rounded.Entities[0].Segments[0], b = rounded.Entities[1].Segments[0];
        Assert.Contains($"{b} start 0.000107 mm from {a} end at [196, 72]", near);
        Assert.Contains("angles to more decimals", near);

        // 36.8699: within 1e-4 mm, merged as before, no warning.
        var typed = await Sk.AddAsync(doc, [
            new SketchEntity { Kind = "arc", Center = [300, 0], RadiusMm = 120, StartDeg = 0, EndDeg = 36.8699 },
            new SketchEntity { Kind = "arc", Center = [348, 36], RadiusMm = 60, StartDeg = 36.8699, EndDeg = 90 }]);
        Assert.Equal(1, typed.EndsMerged);
        Assert.Null(typed.Warnings);

        // A gap drawn on purpose (0.3 mm, to be joined by a relation) is no near miss.
        var gap = await Sk.AddAsync(doc, [Line([500, 0], [520, 0]), Line([520.3, 0], [540, 10])]);
        Assert.Null(gap.EndsMerged);
        Assert.Null(gap.Warnings);
    }

    [Fact]
    public async Task A_point_where_offset_arcs_centres_and_line_ends_sit_names_the_one_taken_and_warns_of_the_others()
    {
        // S65 (c): 'vertical' between {at} on an arc's centre and the origin failed "conflicts ... no_solution" where three
        // concentric arcs from sketch_offset and three line ends sat on that point, and nothing said which point it took.
        // The point taken is still the nearest (the first of those at one place); its label names it by its segments, a
        // relation that fails names it too, and a warning lists the others there, which no reference picks alone.
        var (doc, _, added) = await SketchAsync("s65c", "front",
            new SketchEntity { Kind = "arc", Center = [20, 10], RadiusMm = 10, StartDeg = 0, EndDeg = 90 });
        string arc = Name(added, 0);
        var off = await Ed.OffsetAsync(doc, [Seg(arc)], 5, "both");
        var arcs = new[] { arc }.Concat(off.Created!.Where(c => c.Kind == "arc").Select(c => c.Name)).ToList();
        Assert.Equal(3, arcs.Count);
        var lines = await Sk.AddAsync(doc, [Line([20, 10], [50, -20]), Line([20, 10], [-10, -20]), Line([20, 10], [20, -30])]);
        string ends = string.Join(", ", lines.Entities.Select(e => e.Segments[0] + " start")); // one point: SOLIDWORKS merged them on a centre
        await Ed.RelationAddAsync(doc, "fix", [Seg(arc)]);
        const string Taken = @"sketch point at \[20, 10\] \((Arc\d centre)(, Line\d start)*; 2 other points there\)";

        // The session's call: the centre is held at x 20, so 'vertical' to the origin conflicts; the error names the point.
        var ex = await Fails(ErrorCodes.VerifyFailed, () => Ed.RelationAddAsync(doc, "vertical", [At(20, 10), new EntityRef { Name = "origin" }]));
        Assert.Matches($"'vertical' on {Taken}, origin .* conflicts with existing relations", ex.Message);

        await Sk.AddAsync(doc, [Point([60, 40]), Point([70, 50])]);
        var r = await Ed.RelationAddAsync(doc, "horizontal", [At(20, 10), At(60, 40)]);
        Assert.Matches($"^{Taken}$", r.Resolved![0].Label);
        string took = System.Text.RegularExpressions.Regex.Match(r.Resolved[0].Label, @"\((.*); 2 other").Groups[1].Value;
        var w = Assert.Single(r.Warnings!, x => x.StartsWith("entities[0]: 3 sketch points lie within 0.01 mm of [20, 10]; "));
        Assert.Contains($"took the nearest, {took}. Not taken: ", w);
        foreach (var a in arcs) Assert.Single(System.Text.RegularExpressions.Regex.Matches(w, $@"\b{a} centre\b"));
        Assert.Contains(ends, w);
        Assert.Contains("No reference picks one of those", w);
        Assert.DoesNotContain(r.Warnings!, x => x.StartsWith("entities[1]")); // one point at [60, 40]: no warning
        Assert.Equal("sketch point at [60, 40]", r.Resolved[1].Label);

        // sketch_constrain resolves through the same path: the same warning, for its step.
        var c = await Ed.ConstrainAsync(doc, [Rel("horizontal", At(20, 10), At(70, 50))]);
        Assert.Contains(c.Warnings!, x => x.StartsWith("steps[0].entities[0]: 3 sketch points lie within 0.01 mm of [20, 10]; ") &&
                                          x.Contains($"took the nearest, {took}. Not taken: "));
        Assert.Equal(r.RelationsAfter + 1, c.RelationsAfter);
    }

    [Fact]
    public async Task Constrain_reads_a_relation_the_sketch_already_has_as_held_and_runs_the_next_steps()
    {
        // S56 (a): 'equal' on two sides of a rectangle drawn square, which SOLIDWORKS had related while drawing, failed
        // VERIFY_FAILED "SOLIDWORKS ignored the relation" and stopped the steps after it, while the relation was there.
        var (doc, _, added) = await SketchAsync("s56_eq", "front", new SketchEntity { Kind = "rectangle", Corners = [[0, 0], [40, 40]] });
        string a = added.Entities[0].Segments[0], b = added.Entities[0].Segments[1];
        int before = (await Ed.InfoAsync(doc, null)).Relations;
        var r = await Ed.ConstrainAsync(doc, [Rel("equal", Seg(a), Seg(b)), Dim("linear", 30, Seg(a))]);
        Assert.Equal(2, r.Steps.Count);
        Assert.Contains(r.Steps[0].Checks!, c => c.StartsWith("already held: equal"));
        Assert.Equal(before + 1, r.RelationsAfter); // the dimension only (it counts as a relation): no equal was added
        Assert.Equal(30, (await SegmentAsync(doc, b)).LengthMm!.Value, L); // the equal holds: b follows a

        // The corner on the origin, which SOLIDWORKS related while drawing, reads as held too.
        var o = await Ed.RelationAddAsync(doc, "coincident", [At(0, 0), new EntityRef { Name = "origin" }]);
        Assert.Equal(o.RelationsBefore, o.RelationsAfter);
        Assert.Contains(o.Checks!, c => c.StartsWith("already held: coincident"));

        // A line drawn with an end on another line's end: that point is already on the line.
        var (doc2, _, added2) = await SketchAsync("s56_co", "front", Line([0, 10], [40, 10]), Line([40, 10], [60, 40]));
        string first = Name(added2, 0), second = Name(added2, 1);
        var c = await Ed.ConstrainAsync(doc2, [Rel("coincident", At(40, 10), Seg(first)), Rel("horizontal", Seg(first))]);
        Assert.Equal(2, c.Steps.Count);
        Assert.Contains(c.Steps[0].Checks!, x => x.StartsWith("already held: ") && x.Contains(first));
        Assert.Equal(c.RelationsBefore + 1, c.RelationsAfter); // only the horizontal was added
        Near((await SegmentAsync(doc2, first)).EndMm!, (await SegmentAsync(doc2, second)).StartMm, 1e-6);
        Assert.DoesNotContain(c.Steps[1].Checks!, x => x.StartsWith("already held"));
    }

    [Fact]
    public async Task Constrain_runs_twenty_steps_on_a_sketch_of_two_dozen_segments_within_its_limit_and_says_how_long()
    {
        // S55: 18 to 31 steps, three symmetric among them, on a closed outline and a centerline returned TIMEOUT at 50 s
        // and completed at 55-95 s. The time went into reading the sketch back three times a step, not into the solve.
        var (doc, _, added) = await SketchAsync("s55_steps", "front",
            new SketchEntity { Kind = "polyline", Closed = true, Points =
                [[-40, 0], [40, 0], [40, 20], [30, 20], [30, 50], [10, 60], [-10, 60.5], [-30.5, 50], [-30, 20.5], [-40, 20]] },
            Centerline([0, 0], [0, 70]),
            new SketchEntity { Kind = "polyline", Closed = true, Points = [[-10, 25], [10, 25], [15, 35], [10, 45], [-10, 45], [-15, 35.5]] },
            Circle([-20, 10], 3), Circle([20.5, 10], 3.2), Circle([-20, 40], 2), Circle([21, 40], 2), Circle([0.5, 10], 4), Circle([0, 52], 2));
        var o = added.Entities[0].Segments;
        string cl = Name(added, 1), inner = Name(added, 2);
        var steps = new[]
        {
            Rel("horizontal", Seg(o[0])), Rel("vertical", Seg(o[1])), Rel("horizontal", Seg(o[2])), Rel("vertical", Seg(o[3])),
            Rel("vertical", Seg(o[7])), Rel("horizontal", Seg(o[8])), Rel("vertical", Seg(o[9])),
            Rel("coincident", At(0, 0), new EntityRef { Name = "origin" }),
            Rel("symmetric", At(40, 20), At(-40, 20), Seg(cl)),
            Rel("symmetric", At(30, 50), At(-30.5, 50), Seg(cl)),
            Rel("symmetric", At(10, 60), At(-10, 60.5), Seg(cl)),
            Dim("linear", 84, Seg(o[0])), Dim("vertical", 22, Seg(o[1])), Dim("linear", 12, Seg(o[2])), Dim("vertical", 28, Seg(o[3])),
            Dim("linear", 18, Seg(o[5])),
            Rel("horizontal", Seg(inner)), Rel("equal", Seg(Name(added, 3)), Seg(Name(added, 4))), Dim("diameter", 6, Seg(Name(added, 3))),
            Rel("coincident", At(0.5, 10), Seg(cl)),
        };
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var r = await Ed.ConstrainAsync(doc, steps);
        double wall = clock.Elapsed.TotalSeconds;
        Assert.Equal(20, r.Steps.Count);
        Assert.InRange(r.DurationS, 0.1, wall + 0.1);
        // One sketch read a step instead of three: back under the 50 s it ran past (34 s on the 2023 SP3 rig, ~80 s before).
        Assert.True(r.DurationS < 50, $"20 steps took {r.DurationS} s");
        Assert.All(r.Steps.Skip(8).Take(3), s => Assert.Contains("points symmetric", s.Checks!));
        Assert.Equal(84, (await SegmentAsync(doc, o[0])).LengthMm!.Value, L);
        Assert.Equal(18, (await SegmentAsync(doc, o[5])).LengthMm!.Value, L);

        // The limit grows with the steps, past the default for a long call; a short one keeps the default.
        Assert.Equal(130, SketchEditService.ConstrainTimeout(TimeSpan.FromSeconds(50), 20).TotalSeconds);
        Assert.Equal(50, SketchEditService.ConstrainTimeout(TimeSpan.FromSeconds(50), 3).TotalSeconds);
    }

    /// <summary>
    /// A closed sketch on the Front plane with Line1 (0,10)-(40,10) and Line2 (0,0)-(0,-30), and an open one on it with
    /// Line1 (10,30)-(50,30) and Line2 (60,-10)-(70,-40): each sketch's segments answer to the same names.
    /// </summary>
    private async Task<(string Doc, string Other)> TwoSketchesAsync(string name)
    {
        string doc = await NewPartAsync(name);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var first = await Sk.AddAsync(doc, [Line([0, 10], [40, 10]), Line([0, 0], [0, -30])]);
        var other = await Sk.FinishAsync(doc);
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var open = await Sk.AddAsync(doc, [Line([10, 30], [50, 30]), Line([60, -10], [70, -40])]);
        Assert.Equal(Name(first, 0), Name(open, 0));
        Assert.Equal(Name(first, 1), Name(open, 1));
        return (doc, other.Sketch);
    }

    [Fact]
    public async Task Constrain_relates_a_segment_to_the_segment_of_the_same_name_in_another_sketch()
    {
        // S64 (e): collinear between the open sketch's Line1 and {name:'Line1', sketch:<other>} was refused "needs 2
        // different entities": the two segments, one per sketch, were taken for one.
        var (doc, other) = await TwoSketchesAsync("s64_other_name");
        string l2 = "Line2";
        var r = await Ed.ConstrainAsync(doc, [Rel("collinear", Seg(l2), new EntityRef { Name = l2, Sketch = other, Type = "sketch_segment" })]);
        Assert.Equal(r.RelationsBefore + 1, r.RelationsAfter);
        var moved = await SegmentAsync(doc, l2);
        Assert.Equal(0, moved.StartMm![0], L); // onto the other sketch's Line2, on x = 0
        Assert.Equal(0, moved.EndMm![0], L);
        var mine = await SegmentAsync(doc, "Line1");
        Near([10, 30], mine.StartMm); // the open sketch's Line1 is not touched
    }

    [Fact]
    public async Task Dimension_and_relation_take_a_point_in_another_sketch_on_a_segment_of_the_same_name()
    {
        // S64 (e), the {at, sketch} form: the other sketch's Line1, found through a point on it, was taken for the open
        // sketch's Line1.
        var (doc, other) = await TwoSketchesAsync("s64_other_at");
        var onOther = new EntityRef { At = [20, 10], Sketch = other };
        var d = await Ed.DimensionAddAsync(doc, [Seg("Line1"), onOther], "linear", valueMm: 25);
        Assert.Equal(25, d.Dimension.Value, L);
        var line = await SegmentAsync(doc, "Line1");
        Assert.Equal(25, Math.Abs(line.StartMm![1] - 10), L);
        Assert.Equal(25, Math.Abs(line.EndMm![1] - 10), L);

        var r = await Ed.RelationAddAsync(doc, "parallel", [Seg("Line2"), new EntityRef { At = [0, -15], Sketch = other }]);
        Assert.Equal(r.RelationsBefore + 1, r.RelationsAfter);
        var l2 = await SegmentAsync(doc, "Line2");
        Assert.Equal(l2.StartMm![0], l2.EndMm![0], L); // parallel to the other sketch's vertical Line2
    }

    [Fact]
    public async Task Regions_count_the_sketchs_own_closed_regions_on_a_face_as_on_a_plane()
    {
        // S64 (f): one hexagon on a planar face reported regions 2, on a plane 1.
        var (planeDoc, _, onPlane) = await SketchAsync("s64_regions_plane", "front",
            new SketchEntity { Kind = "polygon", Center = [0, 0], Sides = 6, CircumradiusMm = 10 });
        Assert.Equal(1, onPlane.Contours.Regions);
        // A line across it: SOLIDWORKS reads no closed contour (the sketch's contours cross), so the edges are checked,
        // and the two halves the line splits the hexagon into, all of whose edges are the sketch's, are kept. (Before
        // S64 (l)'s refresh this read 1, SOLIDWORKS' regions from before the line.)
        var across = await Sk.AddAsync(planeDoc, [Line([0, -20], [0, 20])]);
        // S328: the hexagon and the line are counted as the contours they are, beside the open one.
        Assert.Equal(("mixed", 1, 1), (across.Contours.Status, across.Contours.ClosedContours, across.Contours.OpenContours));
        Assert.Equal(2, across.Contours.Regions);

        string doc = await NewPartAsync("s64_regions_face");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [Rect(100, 60)]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { Type = "face", At = [0, 20, 0] }, false);
        var hex = await Sk.AddAsync(doc, [new SketchEntity { Kind = "polygon", Center = [0, 0], Sides = 6, CircumradiusMm = 10 }]);
        Assert.Equal(1, hex.Contours.ClosedContours);
        Assert.Equal(1, hex.Contours.Regions);
        var two = await Sk.AddAsync(doc, [Circle([30, 0], 5)]);
        Assert.Equal(2, two.Contours.Regions);
        Assert.Equal(2, (await Ed.InfoAsync(doc, null)).Contours.Regions);
    }

    [Fact]
    public async Task Regions_count_a_contour_around_a_hole_of_the_face()
    {
        // S64 (l): after a Ø3.2 hole is cut through, a concentric Ø6.5 circle on the same face read regions 0: the region
        // it closes holds the hole's edge, a model edge, which (f)'s rule took for a region not the sketch's own.
        string doc = await NewPartAsync("s64_regions_hole");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [Rect(100, 60)]);
        var fs = new FeatureService(S);
        await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { Type = "face", At = [20, 20, 0] }, false);
        var small = await Sk.AddAsync(doc, [Circle([0, 0], 1.6)]);
        Assert.Equal(1, small.Contours.Regions);
        await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, End = "through_all" });

        await Sk.StartAsync(doc, new EntityRef { Type = "face", At = [20, 20, 0] }, false);
        var ring = await Sk.AddAsync(doc, [Circle([0, 0], 3.25)]);
        Assert.Equal(1, ring.Contours.ClosedContours);
        Assert.Equal(1, ring.Contours.Regions);
        // A second circle clear of the hole: two regions, the face around both still not counted.
        var two = await Sk.AddAsync(doc, [Circle([20, 0], 4)]);
        Assert.Equal(2, two.Contours.Regions);
        var cut = await fs.ExtrudeAsync(new ExtrudeRequest { Doc = doc, Cut = true, DepthMm = 2 });
        Assert.Equal(-Math.PI * (3.25 * 3.25 - 1.6 * 1.6 + 16) * 2, cut.Verified.VolumeDeltaMm3, 0.01);
    }

    [Fact]
    public async Task Regions_count_what_a_later_sketch_add_drew()
    {
        // S64 (l): SOLIDWORKS' regions lag a second sketch_add in the open sketch: two circles drawn in two calls on a
        // plane read 1 region with 2 closed contours.
        var (doc, _, one) = await SketchAsync("s64_regions_later", "front", Circle([0, 0], 3));
        Assert.Equal(1, one.Contours.Regions);
        var two = await Sk.AddAsync(doc, [Circle([20, 0], 4)]);
        Assert.Equal(2, two.Contours.ClosedContours);
        Assert.Equal(2, two.Contours.Regions);
        var three = await Sk.AddAsync(doc, [Circle([0, 0], 6)]); // around the first: a ring and its core
        Assert.Equal(3, three.Contours.Regions);
        var seg = Assert.Single((await Ed.InfoAsync(doc, null)).Segments, s => s.RadiusMm is double r && Math.Abs(r - 4) < L);
        Near([20, 0], seg.CenterMm); // solving the sketch moved nothing
    }

    // ------------------------------------------------------------------ sketch_trim

    [Fact]
    public async Task Trim_removes_the_picked_piece_of_a_crossing_line()
    {
        var (doc, _, added) = await SketchAsync("trim", "front", Line([-50, 0], [50, 0]), Line([0, -50], [0, 50]));
        string vertical = Name(added, 1);
        var r = await Ed.TrimAsync(doc, [25, 0]);
        Assert.Equal("trim", r.Operation);
        var info = await Ed.InfoAsync(doc, null);
        var level = Solid(info, "line").Where(s => Math.Abs(s.StartMm![1]) < L && Math.Abs(s.EndMm![1]) < L).ToList();
        Assert.Equal(50, level.Sum(s => s.LengthMm!.Value), L);
        Assert.True(level.All(s => Math.Max(s.StartMm![0], s.EndMm![0]) < L), "the piece right of the crossing is gone");
        Assert.Equal(100, Assert.Single(info.Segments, s => s.Name == vertical).LengthMm!.Value, L);
    }

    [Fact]
    public async Task Trim_cuts_the_picked_half_of_a_circle()
    {
        // A line through the center of an r10 circle: trimming at the top leaves the lower half-arc (length 10π).
        var (doc, _, added) = await SketchAsync("trim_circle", "front", Circle([0, 0], 10), Line([-20, 0], [20, 0]));
        await Ed.TrimAsync(doc, [0, 10]);
        var info = await Ed.InfoAsync(doc, null);
        Assert.Empty(Solid(info, "circle"));
        var arc = Assert.Single(Solid(info, "arc"));
        Assert.Equal(10, arc.RadiusMm!.Value, L);
        Assert.Equal(10 * Math.PI, arc.LengthMm!.Value, 1e-3);
        Assert.True(Joins(arc, [10, 0], [-10, 0]), "the arc ends where the line crosses the circle");
        Assert.Equal(40, Assert.Single(info.Segments, s => s.Name == Name(added, 1)).LengthMm!.Value, L);
    }

    [Fact]
    public async Task Trim_needs_a_point_on_a_segment()
    {
        var (doc, _, _) = await SketchAsync("trim_neg", "front", Line([-50, 0], [50, 0]));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.TrimAsync(doc, [200, 200]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.TrimAsync(doc, null));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.TrimAsync(doc, [1, 2, 3, 4]));
        Assert.Equal(100, Assert.Single((await Ed.InfoAsync(doc, null)).Segments).LengthMm!.Value, L);
    }

    // ------------------------------------------------------------------ sketch_extend

    [Fact]
    public async Task Extend_reaches_the_next_segment()
    {
        var (doc, _, added) = await SketchAsync("extend", "front", Line([50, -20], [50, 20]), Line([0, 0], [10, 0]));
        string stub = Name(added, 1);
        var r = await Ed.ExtendAsync(doc, Seg(stub), "auto");
        Assert.Contains(r.Changed!, c => c.Name == stub && c.LengthBeforeMm is > 9.99 and < 10.01);
        var s = await SegmentAsync(doc, stub);
        Assert.Equal(50, s.LengthMm!.Value, L);
        Assert.Equal(50, Math.Max(s.StartMm![0], s.EndMm![0]), L);
    }

    [Fact]
    public async Task Extend_on_the_top_plane_moves_only_the_requested_end()
    {
        // Top Plane (sketch y = model -z): a stub from (10,0) to (10,10) between lines at y = 40 and y = -20. The pick point
        // is in sketch coordinates; the same point in model coordinates would extend the start instead.
        var (doc, _, added) = await SketchAsync("extend_top", "top", Line([10, 0], [10, 10]), Line([-20, 40], [40, 40]), Line([-20, -20], [40, -20]));
        string stub = Name(added, 0);
        await Ed.ExtendAsync(doc, Seg(stub), "end");
        var s = await SegmentAsync(doc, stub);
        Near([10, 0], s.StartMm);
        Near([10, 40], s.EndMm);
        await Ed.ExtendAsync(doc, Seg(stub), "start");
        s = await SegmentAsync(doc, stub);
        Near([10, -20], s.StartMm);
        Near([10, 40], s.EndMm);
        await Fails(ErrorCodes.VerifyFailed, () => Ed.ExtendAsync(doc, Seg(stub), "end")); // it already ends on the top line
        Assert.Equal(60, (await SegmentAsync(doc, stub)).LengthMm!.Value, L);
    }

    [Fact]
    public async Task Extend_carries_an_arc_along_its_circle_to_the_next_line()
    {
        // Arc r10 about the origin from 0° to 90°; the line x = -5 is 30° ahead of its end (at 120°) and 120° behind its
        // start, so 'auto' extends the end to (-5, 8.66): the arc then spans 120°.
        var (doc, _, added) = await SketchAsync("extend_arc", "front",
            new SketchEntity { Kind = "arc", Center = [0, 0], RadiusMm = 10, StartDeg = 0, EndDeg = 90 }, Line([-5, -20], [-5, 20]));
        string arc = Name(added, 0);
        await Ed.ExtendAsync(doc, Seg(arc), "auto");
        var s = await SegmentAsync(doc, arc);
        Near([0, 0], s.CenterMm);
        Assert.Equal(10, s.RadiusMm!.Value, L);
        Assert.True(Joins(s, [10, 0], [-5, 10 * Math.Sin(Math.PI * 2 / 3)]), $"arc from [{string.Join(", ", s.StartMm!)}] to [{string.Join(", ", s.EndMm!)}]");
        Assert.Equal(10 * 2 * Math.PI / 3, s.LengthMm!.Value, 1e-3);
    }

    [Fact]
    public async Task Extend_refuses_circles_and_lines_with_nothing_ahead()
    {
        var (doc, _, added) = await SketchAsync("extend_neg", "front", Line([50, -20], [50, 20]), Circle([0, 0], 5));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ExtendAsync(doc, Seg(Name(added, 1))));
        await Fails(ErrorCodes.VerifyFailed, () => Ed.ExtendAsync(doc, Seg(Name(added, 0))));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ExtendAsync(doc, Seg(Name(added, 0)), "middle"));
        Assert.Equal(40, (await SegmentAsync(doc, Name(added, 0))).LengthMm!.Value, L);
    }

    // ------------------------------------------------------------------ sketch_offset

    [Fact]
    public async Task Offset_names_its_dimension_and_leaves_a_defined_sketch_defined()
    {
        // S43: SketchOffset2 was called without its dimension. The offset had no name to drive it by, the sketch read
        // fully while open and under once rebuilt, and model_review listed it as sketch_under_defined.
        var (doc, sketch, added) = await SketchAsync("offset_dim", "front",
            new SketchEntity { Kind = "rectangle", Corners = [[-50, -30], [50, 30]] });
        string bottom = added.Entities[0].Sides!["bottom"], left = added.Entities[0].Sides!["left"];
        await Ed.ConstrainAsync(doc, [Dim("linear", 100, Seg(bottom)), Dim("vertical", 60, Seg(left)),
            Rel("coincident", At(-50, -30), new EntityRef { Name = "origin" })]);
        var r = await Ed.OffsetAsync(doc, Sides(added, 0).Select(Seg).ToArray(), 5, "outward");
        var dim = Assert.Single(r.Dimensions!);
        Assert.Equal("D3@" + sketch, dim.Name);
        Assert.Equal(5, dim.Value, L);
        Assert.Contains(r.Checks!, c => c.Contains($"{dim.Name} = 5 mm drives the distance"));
        Assert.Equal("fully", r.Constrained);

        await Sk.FinishAsync(doc);
        var review = await new ReviewService(S).ReviewAsync(doc);
        Assert.DoesNotContain(review.Issues, i => i.Kind == "sketch_under_defined" && i.Where == sketch);

        // The dimension drives the distance: 8 mm makes the outer loop 116 x 76.
        await new FeatureManagementService(S).DimensionSetAsync(doc, [new DimensionValue { Name = dim.Name, Value = 8 }]);
        await Ed.EditAsync(doc, sketch);
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal("fully", info.Constrained);
        Assert.Contains(Solid(info, "line"), s => Math.Abs(s.LengthMm!.Value - 116) < L);
        Assert.Contains(Solid(info, "line"), s => Math.Abs(s.LengthMm!.Value - 76) < L);
    }

    [Fact]
    public async Task Offset_rectangle_5_outward_is_110_by_70_and_inward_90_by_50()
    {
        var (doc, _, added) = await SketchAsync("offset", "front", Rect(100, 60));
        var sides = Sides(added, 0).Select(Seg).ToArray();
        var outward = await Ed.OffsetAsync(doc, sides, 5, "outward");
        Assert.Equal("outward", outward.Side);
        Near([-55, -35, 55, 35], outward.BoxMm);
        Assert.Equal(4, outward.Created!.Count(c => c.Kind == "line" && c.Construction != true));

        var inward = await Ed.OffsetAsync(doc, sides, 5, "inward"); // the original rectangle again
        Assert.Equal("inward", inward.Side);
        Near([-45, -25, 45, 25], inward.BoxMm);
    }

    [Fact]
    public async Task Offset_circle_outward_and_by_chain()
    {
        var (doc, _, added) = await SketchAsync("offset_circle", "front", Circle([0, 0], 5), Rect(100, 60));
        var r = await Ed.OffsetAsync(doc, [Seg(Name(added, 0))], 2, "outward");
        Assert.Equal(7, Assert.Single(r.Created!, c => c.Kind == "circle").RadiusMm!.Value, L);

        // One side of the rectangle with chain=true offsets the whole loop.
        var chained = await Ed.OffsetAsync(doc, [Seg(added.Entities[1].Sides!["top"])], 3, "outward", chain: true);
        Near([-53, -33, 53, 33], chained.BoxMm);
    }

    [Fact]
    public async Task Offset_both_sides_makes_the_outer_and_inner_loops()
    {
        var (doc, _, added) = await SketchAsync("offset_both", "front", Rect(100, 60));
        var r = await Ed.OffsetAsync(doc, Sides(added, 0).Select(Seg).ToArray(), 5, "both");
        Assert.Equal("both", r.Side);
        var lines = r.Created!.Where(c => c.Kind == "line" && c.Construction != true).Select(c => c.LengthMm!.Value).OrderBy(x => x).ToList();
        Assert.Equal(new double[] { 50, 50, 70, 70, 90, 90, 110, 110 }, lines.Select(x => Math.Round(x, 6)).ToArray());
        Near([-55, -35, 55, 35], r.BoxMm);
        // One dimension per side, each named (S43).
        Assert.Equal(2, r.Dimensions!.Count);
        Assert.All(r.Dimensions, x => Assert.Equal(5, x.Value, L));
    }

    [Fact]
    public async Task Offset_open_chain_goes_left_or_right_of_its_first_segment()
    {
        // Line (0,0) → (50,0): right of it is -y. An L from (100,0) → (140,0) and (140,30) → (140,0) (drawn backwards):
        // seen along the first segment given, right is -y then +x; seen along the second, right is -x then +y.
        var (doc, _, added) = await SketchAsync("offset_open", "front",
            Line([0, 0], [50, 0]), Line([100, 0], [140, 0]), Line([140, 30], [140, 0]));
        string line = Name(added, 0), a = Name(added, 1), b = Name(added, 2);
        var right = await Ed.OffsetAsync(doc, [Seg(line)], 5, "right");
        Assert.Equal("right", right.Side);
        Near([0, -5, 50, -5], right.BoxMm);
        var left = await Ed.OffsetAsync(doc, [Seg(line)], 5, "left");
        Near([0, 5, 50, 5], left.BoxMm);

        var ab = await Ed.OffsetAsync(doc, [Seg(a), Seg(b)], 5, "right");
        Near([100, -5, 145, 30], ab.BoxMm);
        var ba = await Ed.OffsetAsync(doc, [Seg(b), Seg(a)], 5, "right");
        Near([100, 5, 135, 30], ba.BoxMm);

        await Fails(ErrorCodes.InvalidArgument, () => Ed.OffsetAsync(doc, [Seg(line)], 5, "outward")); // an open chain has no inside
    }

    [Fact]
    public async Task Offset_arguments_are_checked()
    {
        var (doc, _, added) = await SketchAsync("offset_neg", "front", Rect(100, 60));
        var sides = Sides(added, 0).Select(Seg).ToArray();
        await Fails(ErrorCodes.InvalidArgument, () => Ed.OffsetAsync(doc, sides, 0, "outward"));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.OffsetAsync(doc, sides, 5, "up"));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.OffsetAsync(doc, sides, 5, "left")); // a closed loop has no left
        await Fails(ErrorCodes.InvalidArgument, () => Ed.OffsetAsync(doc, [], 5, "outward"));
        Assert.Equal(4, Solid(await Ed.InfoAsync(doc, null), "line").Count());
    }

    // ------------------------------------------------------------------ sketch_fillet

    [Fact]
    public async Task Fillet_r5_rounds_a_rectangle_corner()
    {
        var (doc, _, added) = await SketchAsync("fillet", "front", Rect(100, 60));
        var byPoint = await Ed.FilletAsync(doc, null, [50, 30], 5);
        var arc = Assert.Single(byPoint.Created!, c => c.Kind == "arc");
        Assert.Equal(5, arc.RadiusMm!.Value, L);
        Near([45, 25], arc.CenterMm);
        Assert.Equal(Math.PI * 5 / 2, arc.LengthMm!.Value, 1e-3);

        var sides = added.Entities[0].Sides!;
        var bySegments = await Ed.FilletAsync(doc, [Seg(sides["left"]), Seg(sides["bottom"])], null, 5);
        Near([-45, -25], Assert.Single(bySegments.Created!, c => c.Kind == "arc").CenterMm);
    }

    [Fact]
    public async Task Fillet_needs_one_corner_and_a_positive_radius()
    {
        var (doc, _, added) = await SketchAsync("fillet_neg", "front", Rect(100, 60));
        var sides = added.Entities[0].Sides!;
        await Fails(ErrorCodes.InvalidArgument, () => Ed.FilletAsync(doc, null, [50, 30], 0));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.FilletAsync(doc, null, null, 5));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.FilletAsync(doc, [Seg(sides["top"]), Seg(sides["right"])], [50, 30], 5));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.FilletAsync(doc, null, [10, 10], 5));
        Assert.Empty(Solid(await Ed.InfoAsync(doc, null), "arc"));
    }

    [Fact]
    public async Task Fillet_of_four_corners_in_one_call_rounds_each_or_none()
    {
        var (doc, _, _) = await SketchAsync("fillet_four", "front", Rect(100, 60));
        // All or none: a corner of the call that is no corner, or a radius too large for the sides, leaves the sketch as it was.
        await Fails(ErrorCodes.EntityNotFound, () => Ed.FilletAsync(doc, null, null, null,
            [Corner([50, 30], 5), Corner([-50, 30], 5), Corner([10, 10], 5)]));
        await Fails(ErrorCodes.FeatureFailed, () => Ed.FilletAsync(doc, null, null, null,
            [Corner([50, 30], 5), Corner([-50, 30], 70)]));
        Assert.Empty(Solid(await Ed.InfoAsync(doc, null), "arc"));
        Assert.Equal(4, Solid(await Ed.InfoAsync(doc, null), "line").Count());
        await Fails(ErrorCodes.InvalidArgument, () => Ed.FilletAsync(doc, null, [50, 30], 5, [Corner([-50, 30], 5)]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.FilletAsync(doc, null, null, null, [Corner([50, 30], 5), Corner([50, 30], 4)]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.FilletAsync(doc, null, null, 5, [Corner([50, 30], 5)]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.FilletAsync(doc, null, null, null, [Corner([50, 30], 0)]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.FilletAsync(doc, null, null, null, []));

        var r = await Ed.FilletAsync(doc, null, null, null,
            [Corner([50, 30], 5), Corner([-50, 30], 4), Corner([-50, -30], 3), Corner([50, -30], 2)]);
        var arcs = Solid(await Ed.InfoAsync(doc, null), "arc").OrderBy(a => a.RadiusMm).ToList();
        Assert.Equal(new double[] { 2, 3, 4, 5 }, arcs.Select(a => Math.Round(a.RadiusMm!.Value, 6)).ToArray());
        Near([48, -28], arcs[0].CenterMm);
        Near([-47, -27], arcs[1].CenterMm);
        Near([-46, 26], arcs[2].CenterMm);
        Near([45, 25], arcs[3].CenterMm);
        Assert.Equal(4, r.Created!.Count(c => c.Kind == "arc"));
        Assert.Equal(4, r.Checks!.Count(c => c.Contains("tangent to both lines")));
        Assert.Equal(4, Solid(await Ed.InfoAsync(doc, null), "line").Count());
    }

    private static FilletCorner Corner(double[] at, double radiusMm) => new() { At = at, RadiusMm = radiusMm };

    // ------------------------------------------------------------------ sketch_chamfer

    [Fact]
    public async Task Chamfer_equal_and_two_distances_cut_the_corner()
    {
        var (doc, _, added) = await SketchAsync("chamfer", "front", Rect(100, 60));
        // The chamfer line is the new regular line that is neither horizontal nor vertical (robust to renamed sides).
        static bool Slanted(SketchSegmentInfo c) => c.Kind == "line" && c.Construction != true &&
            Math.Abs(c.StartMm![0] - c.EndMm![0]) > L && Math.Abs(c.StartMm[1] - c.EndMm[1]) > L;
        var eq = await Ed.ChamferAsync(doc, null, [50, 30], "equal", 5);
        var cut = Assert.Single(eq.Created!, Slanted);
        Assert.Equal(5 * Math.Sqrt(2), cut.LengthMm!.Value, L);
        var ends = new[] { cut.StartMm!, cut.EndMm! }.OrderBy(p => p[0]).ToArray();
        Near([45, 30], ends[0]);
        Near([50, 25], ends[1]);

        // distanceMm goes along the first segment (the bottom loses 5 of its 100 mm), distance2Mm along the second (the left
        // side loses 10 of its 60 mm).
        var sides = added.Entities[0].Sides!;
        var dd = await Ed.ChamferAsync(doc, [Seg(sides["bottom"]), Seg(sides["left"])], null, "distance_distance", 5, distance2Mm: 10);
        Assert.Equal(Math.Sqrt(125), Assert.Single(dd.Created!, Slanted).LengthMm!.Value, L);
        Assert.Equal(95, (await SegmentAsync(doc, sides["bottom"])).LengthMm!.Value, L);
        Assert.Equal(50, (await SegmentAsync(doc, sides["left"])).LengthMm!.Value, L);
    }

    [Fact]
    public async Task Chamfer_distance_angle_measures_both_from_the_first_segment()
    {
        // Corner (50,30) of a 100x60 rectangle: 5 mm along the top, 30° from the top, so the right side loses 5·tan 30°.
        var (doc, _, added) = await SketchAsync("chamfer_da", "front", Rect(100, 60));
        var sides = added.Entities[0].Sides!;
        var r = await Ed.ChamferAsync(doc, [Seg(sides["top"]), Seg(sides["right"])], null, "distance_angle", 5, angleDeg: 30);
        double cut = 5 * Math.Tan(Math.PI / 6);
        var line = Assert.Single(r.Created!, c => c.Kind == "line");
        Assert.Equal(5 / Math.Cos(Math.PI / 6), line.LengthMm!.Value, L);
        var ends = new[] { line.StartMm!, line.EndMm! }.OrderBy(p => p[0]).ToArray();
        Near([45, 30], ends[0]);
        Near([50, 30 - cut], ends[1]);
        Assert.Equal(95, (await SegmentAsync(doc, sides["top"])).LengthMm!.Value, L);
        Assert.Equal(60 - cut, (await SegmentAsync(doc, sides["right"])).LengthMm!.Value, L);
    }

    [Fact]
    public async Task Chamfer_arguments_are_checked()
    {
        var (doc, _, _) = await SketchAsync("chamfer_neg", "front", Rect(100, 60));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ChamferAsync(doc, null, [50, 30], "distance_distance", 5));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ChamferAsync(doc, null, [50, 30], "distance_angle", 5, angleDeg: 0));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ChamferAsync(doc, null, [50, 30], "equal", 5, distance2Mm: 3));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ChamferAsync(doc, null, [50, 30], "round", 5));
        Assert.Equal(4, Solid(await Ed.InfoAsync(doc, null), "line").Count());
    }

    // ------------------------------------------------------------------ sketch_pattern

    [Fact]
    public async Task Linear_pattern_of_a_circle_places_3_circles_20_apart()
    {
        var (doc, _, added) = await SketchAsync("pattern_lin", "front", Circle([0, 0], 5));
        var r = await Ed.PatternAsync(new SketchPatternRequest
        {
            Doc = doc, Kind = "linear", Entities = [Seg(Name(added, 0))], CountX = 3, SpacingXMm = 20,
        });
        Assert.Equal("pattern", r.Operation);
        var circles = Solid(await Ed.InfoAsync(doc, null), "circle").OrderBy(c => c.CenterMm![0]).ToList();
        Assert.Equal(3, circles.Count);
        for (int i = 0; i < 3; i++)
        {
            Near([20 * i, 0], circles[i].CenterMm);
            Assert.Equal(5, circles[i].RadiusMm!.Value, L);
        }
    }

    [Fact]
    public async Task Linear_pattern_3_by_2_at_30_degrees_moves_circles_and_lines()
    {
        // Rows along 30° (20 mm apart), the second direction along 120° (10 mm apart); counts include the seed.
        var (doc, _, added) = await SketchAsync("pattern_lin2d", "front", Circle([0, 0], 2), Line([100, 0], [104, 3]));
        await Ed.PatternAsync(new SketchPatternRequest
        {
            Doc = doc, Kind = "linear", Entities = [Seg(Name(added, 0)), Seg(Name(added, 1))],
            CountX = 3, SpacingXMm = 20, CountY = 2, SpacingYMm = 10, AngleDeg = 30,
        });
        var info = await Ed.InfoAsync(doc, null);
        var circles = Solid(info, "circle").ToList();
        var lines = Solid(info, "line").ToList();
        Assert.Equal(6, circles.Count);
        Assert.Equal(6, lines.Count);
        double c30 = Math.Cos(Math.PI / 6), s30 = Math.Sin(Math.PI / 6);
        for (int ix = 0; ix < 3; ix++)
            for (int iy = 0; iy < 2; iy++)
            {
                double dx = ix * 20 * c30 - iy * 10 * s30, dy = ix * 20 * s30 + iy * 10 * c30;
                Assert.Contains(circles, c => Math.Abs(c.CenterMm![0] - dx) < L && Math.Abs(c.CenterMm[1] - dy) < L && Math.Abs(c.RadiusMm!.Value - 2) < L);
                Assert.Contains(lines, l => Joins(l, [100 + dx, dy], [104 + dx, 3 + dy]));
            }
    }

    [Fact]
    public async Task Circular_pattern_places_4_circles_around_the_center()
    {
        var (doc, _, added) = await SketchAsync("pattern_circ", "front", Circle([30, 0], 3));
        await Ed.PatternAsync(new SketchPatternRequest
        {
            Doc = doc, Kind = "circular", Entities = [Seg(Name(added, 0))], Center = [0, 0], Count = 4,
        });
        var centers = Solid(await Ed.InfoAsync(doc, null), "circle").Select(c => c.CenterMm!).ToList();
        Assert.Equal(4, centers.Count);
        double[][] wanted = [[30, 0], [0, 30], [-30, 0], [0, -30]];
        foreach (var want in wanted)
            Assert.Contains(centers, c => Math.Abs(c[0] - want[0]) < L && Math.Abs(c[1] - want[1]) < L);
    }

    [Fact]
    public async Task Circular_pattern_over_90_degrees_spans_the_angle_either_way()
    {
        // 3 instances over 90°: the seed at 0°, copies at 45° and 90° (counter-clockwise), or -45° and -90° (clockwise).
        var (doc, _, added) = await SketchAsync("pattern_arc90", "front", Circle([30, 0], 3));
        EntityRef[] seed = [Seg(Name(added, 0))];
        double h = 30 / Math.Sqrt(2);
        await Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = seed, Center = [0, 0], Count = 3, TotalAngleDeg = 90 });
        await Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = seed, Center = [0, 0], Count = 3, TotalAngleDeg = -90 });
        var centers = Solid(await Ed.InfoAsync(doc, null), "circle").Select(c => c.CenterMm!).ToList();
        Assert.Equal(5, centers.Count);
        double[][] wanted = [[30, 0], [h, h], [0, 30], [h, -h], [0, -30]];
        foreach (var want in wanted)
            Assert.Contains(centers, c => Math.Abs(c[0] - want[0]) < L && Math.Abs(c[1] - want[1]) < L);
    }

    [Fact]
    public async Task Circular_pattern_rotates_lines_groups_and_points_about_the_center()
    {
        // SOLIDWORKS rotates about the selection's bounding-box center plus an offset, so every kind of seed is checked
        // against the requested center: a slanted line, two circles together, and a sketch point.
        var (doc, _, added) = await SketchAsync("pattern_kinds", "front",
            Line([20, -5], [40, 5]), Circle([130, 0], 3), Circle([140, 0], 2), Point([-60, 10]));
        string line = Name(added, 0), c1 = Name(added, 1), c2 = Name(added, 2);
        await Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = [Seg(line)], Center = [0, 0], Count = 4 });
        var lines = Solid(await Ed.InfoAsync(doc, null), "line").ToList();
        double[][][] wantLines = [[[5, 20], [-5, 40]], [[-20, 5], [-40, -5]], [[-5, -20], [5, -40]]]; // +90°, 180°, 270°
        foreach (var w in wantLines)
            Assert.Contains(lines, l => new[] { l.StartMm!, l.EndMm! }.All(p => w.Any(q => Math.Abs(p[0] - q[0]) < L && Math.Abs(p[1] - q[1]) < L)));

        // Both circles turned 180° about (100, 0) as a group.
        await Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = [Seg(c1), Seg(c2)], Center = [100, 0], Count = 2 });
        var circles = Solid(await Ed.InfoAsync(doc, null), "circle").ToList();
        Assert.Contains(circles, c => Math.Abs(c.CenterMm![0] - 70) < L && Math.Abs(c.CenterMm[1]) < L && Math.Abs(c.RadiusMm!.Value - 3) < L);
        Assert.Contains(circles, c => Math.Abs(c.CenterMm![0] - 60) < L && Math.Abs(c.CenterMm[1]) < L && Math.Abs(c.RadiusMm!.Value - 2) < L);

        // The point (-60, 10) about (-60, 0), below it (the API angle is 270°, not -90°): copies at (-70, 0), (-60, -10)
        // and (-50, 0), plus the point SOLIDWORKS adds at every circular pattern's center.
        int points = (await Ed.InfoAsync(doc, null)).Points;
        var p = await Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = [At(-60, 10)], Center = [-60, 0], Count = 4 });
        Assert.Contains(p.Checks!, c => c.StartsWith("SOLIDWORKS added a sketch point at the center [-60, 0]"));
        Assert.Equal(points + 4, (await Ed.InfoAsync(doc, null)).Points);
        await Ed.DeleteAsync(doc, [At(-70, 0), At(-60, -10), At(-50, 0), At(-60, 0)]); // the points are where they belong
    }

    [Fact]
    public async Task Circular_pattern_of_an_arc_turns_it_about_the_center()
    {
        // The arc r10 about (0, 0) from 45° to 135°: its box (x ±7.07, y 7.07…10) differs from the box of its center and
        // end points (y 0…10), so the rotation reference is tested. Turned 180° about (0, -50): center (0, -100).
        var (doc, _, added) = await SketchAsync("pattern_arc", "front",
            new SketchEntity { Kind = "arc", Center = [0, 0], RadiusMm = 10, StartDeg = 45, EndDeg = 135 });
        string arc = Name(added, 0);
        await Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = [Seg(arc)], Center = [0, -50], Count = 2 });
        var copy = Assert.Single(Solid(await Ed.InfoAsync(doc, null), "arc"), a => a.Name != arc);
        Near([0, -100], copy.CenterMm);
        double h = 10 / Math.Sqrt(2);
        Assert.True(Joins(copy, [h, -100 - h], [-h, -100 - h]), $"arc copy from [{string.Join(", ", copy.StartMm!)}] to [{string.Join(", ", copy.EndMm!)}]");
    }

    [Fact]
    public async Task Pattern_arguments_are_checked()
    {
        var (doc, _, added) = await SketchAsync("pattern_neg", "front", Circle([0, 0], 5));
        EntityRef[] seed = [Seg(Name(added, 0))];
        await Fails(ErrorCodes.InvalidArgument, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "linear", Entities = seed, CountX = 1 }));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "linear", Entities = seed, CountX = 3 }));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = seed, Count = 4 }));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = seed, Count = 1, Center = [0, 0] }));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = seed, Count = 3, Center = [20, 0], TotalAngleDeg = 0 }));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = seed, Count = 3, Center = [20, 0], TotalAngleDeg = 400 }));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "spiral", Entities = seed, Count = 3 }));
        // 3 instances over 300° would be 150° apart; SOLIDWORKS would space them 120° apart instead (verified), so it is refused.
        await Fails(ErrorCodes.InvalidArgument, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = seed, Count = 3, Center = [20, 0], TotalAngleDeg = 300 }));
        // The circle's own center is the middle of its box: SOLIDWORKS can't pattern about it (radius 0).
        var ex = await Fails(ErrorCodes.NotSupported, () => Ed.PatternAsync(new SketchPatternRequest { Doc = doc, Kind = "circular", Entities = seed, Count = 4, Center = [0, 0] }));
        Assert.Contains("bounding box", ex.Message);
        var info = await Ed.InfoAsync(doc, null);
        Assert.Single(Solid(info, "circle"));
        Assert.Equal(0, info.Relations);
    }

    // ------------------------------------------------------------------ sketch_mirror

    [Fact]
    public async Task Mirror_copies_a_circle_across_a_centerline()
    {
        var (doc, _, added) = await SketchAsync("mirror", "front", Centerline([0, -50], [0, 50]), Circle([20, 10], 5));
        string axis = Name(added, 0), circle = Name(added, 1);
        var r = await Ed.MirrorAsync(doc, [Seg(circle)], Seg(axis));
        Assert.Equal("mirror", r.Operation);
        var copy = Assert.Single(Solid(await Ed.InfoAsync(doc, null), "circle"), c => c.Name != circle);
        Near([-20, 10], copy.CenterMm);
        Assert.Equal(5, copy.RadiusMm!.Value, L);
    }

    [Fact]
    public async Task Mirror_about_a_solid_line_also_copies_a_centerline()
    {
        // The axis is a regular line at x = -60. A centerline among the entities must be mirrored, not used as the axis.
        var (doc, _, added) = await SketchAsync("mirror_solid", "front",
            Line([-60, -50], [-60, 50]), Centerline([10, -20], [10, 20]), Circle([20, 10], 5), Line([30, 0], [40, 10]));
        string axis = Name(added, 0), cl = Name(added, 1), circle = Name(added, 2), line = Name(added, 3);
        var r = await Ed.MirrorAsync(doc, [Seg(cl), Seg(circle), Seg(line)], Seg(axis));
        Assert.Equal(3, r.Created!.Count);
        var info = await Ed.InfoAsync(doc, null);
        var copy = Assert.Single(Solid(info, "circle"), c => c.Name != circle);
        Near([-140, 10], copy.CenterMm);
        var clCopy = Assert.Single(info.Segments, s => s.Kind == "line" && s.Construction == true && s.Name != cl);
        Assert.True(Math.Abs(clCopy.StartMm![0] + 130) < L && Math.Abs(clCopy.EndMm![0] + 130) < L, "the centerline's copy is at x = -130");
        Assert.Contains(Solid(info, "line"), l => new[] { l.StartMm!, l.EndMm! }.All(p =>
            (Math.Abs(p[0] + 150) < L && Math.Abs(p[1]) < L) || (Math.Abs(p[0] + 160) < L && Math.Abs(p[1] - 10) < L)));
    }

    [Fact]
    public async Task Mirror_about_a_slanted_centerline_reverses_an_arc_and_copies_a_point()
    {
        // About y = x, (x, y) → (y, x): the arc centered (30, 0) from 0° to 90° (r 5) becomes the arc centered (0, 30)
        // from (0, 35) to (5, 30); the point (20, 5) lands at (5, 20).
        var (doc, _, added) = await SketchAsync("mirror_arc", "front",
            Centerline([0, 0], [40, 40]), new SketchEntity { Kind = "arc", Center = [30, 0], RadiusMm = 5, StartDeg = 0, EndDeg = 90 }, Point([20, 5]));
        string axis = Name(added, 0), arc = Name(added, 1);
        var r = await Ed.MirrorAsync(doc, [Seg(arc), At(20, 5)], Seg(axis));
        var copy = Assert.Single(r.Created!, c => c.Kind == "arc");
        Near([0, 30], copy.CenterMm);
        Assert.Equal(5, copy.RadiusMm!.Value, L);
        Assert.True(Joins(copy, [0, 35], [5, 30]), $"arc copy from [{string.Join(", ", copy.StartMm!)}] to [{string.Join(", ", copy.EndMm!)}]");
        Assert.Equal(Math.PI * 5 / 2, copy.LengthMm!.Value, 1e-3);
        await Ed.DeleteAsync(doc, [At(5, 20)]); // the point's copy is where it belongs
    }

    [Fact]
    public async Task Mirror_needs_a_line_that_is_not_mirrored_itself()
    {
        var (doc, _, added) = await SketchAsync("mirror_neg", "front", Centerline([0, -50], [0, 50]), Circle([20, 10], 5));
        string axis = Name(added, 0), circle = Name(added, 1);
        await Fails(ErrorCodes.InvalidArgument, () => Ed.MirrorAsync(doc, [Seg(axis)], Seg(circle)));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.MirrorAsync(doc, [Seg(axis), Seg(circle)], Seg(axis)));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.MirrorAsync(doc, [Seg(circle)], null));
        Assert.Single(Solid(await Ed.InfoAsync(doc, null), "circle"));
    }

    // ------------------------------------------------------------------ sketch_convert

    [Fact]
    public async Task Convert_turns_a_100_mm_block_edge_into_a_100_mm_line()
    {
        // Block 100 (x) × 20 (y) × 60 (z) on the top plane; the top face is at y = 20.
        string doc = await NewPartAsync("convert");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [Rect(100, 60)]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { At = [0, 20, 0] }, false);

        var r = await Ed.ConvertAsync(doc, [new EntityRef { Type = "edge", At = [0, 20, 30] }]);
        var line = Assert.Single(r.Created!);
        Assert.Equal("line", line.Kind);
        Assert.Equal(100, line.LengthMm!.Value, L);
        Assert.Contains(r.Checks!, c => c.Contains("equals the edges' length"));
    }

    [Fact]
    public async Task Convert_of_a_face_gives_its_closed_outline()
    {
        // The top face of a 100 × 60 block: four lines, 320 mm in all, one closed loop.
        string doc = await NewPartAsync("convert_face");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [Rect(100, 60)]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await Sk.StartAsync(doc, new EntityRef { At = [0, 20, 0] }, false);

        var r = await Ed.ConvertAsync(doc, [new EntityRef { Type = "face", At = [0, 20, 0] }]);
        Assert.Equal(4, r.Created!.Count(c => c.Kind == "line"));
        Assert.Equal(320, r.Created!.Sum(c => c.LengthMm!.Value), L);
        Assert.Equal("closed", r.Contours.Status);
        Assert.Equal(1, r.Contours.ClosedContours);
    }

    [Fact]
    public async Task A_converted_face_s_hidden_offset_of_0_is_named_where_it_is_listed()
    {
        // S147: Convert Entities of a face ties its loop to the face's edges by an offset-edge relation of 0 whose dimension
        // SOLIDWORKS makes and hides. It came up unexplained in sketch_info and the extrude's dimensions.
        string doc = await NewPartAsync("convert_offset0");
        await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        await Sk.AddAsync(doc, [Rect(100, 60)]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        var st = await Sk.StartAsync(doc, new EntityRef { At = [0, 10, 30] }, false); // the front face: sketch [x, y] = model [x, y, 30]

        var conv = await Ed.ConvertAsync(doc, [new EntityRef { Type = "face", At = [0, 10, 30] }]);
        string top = Assert.Single(conv.Created!, c => c.StartMm![1] > 19.99 && c.EndMm![1] > 19.99).Name;
        string left = Assert.Single(conv.Created!, c => c.StartMm![0] < -49.99 && c.EndMm![0] < -49.99).Name;
        await Ed.ConstructionSetAsync(doc, conv.Created!.Select(c => Seg(c.Name)).ToArray(), true);

        await Sk.AddAsync(doc, [Circle([-20, 8], 3), Circle([20, 10], 3)]);
        var r = await Ed.ConstrainAsync(doc,
        [
            Rel("horizontal", At(-20, 8), At(20, 10)),
            Dim("vertical", 8, At(-20, 8), Seg(top)), // points as drawn: the call follows them as steps move them
            Dim("horizontal", 30, At(-20, 8), Seg(left)),
        ]);
        var made = r.Steps.Where(s => s.Dimension is not null).Select(s => s.Dimension!.Name).ToHashSet();
        Assert.Equal(2, made.Count);

        var info = await Ed.InfoAsync(doc, null);
        var zero = Assert.Single(info.Dimensions!, d => !made.Contains(d.Name)); // made by no constrain step
        Assert.Equal(0, zero.Value, L);
        Assert.True(zero.Role == "convert_offset", $"sketch_info lists {zero.Name} = {zero.Value} {zero.Unit} with role '{zero.Role}'");
        var named = Assert.Single(conv.Dimensions ?? []); // sketch_convert says it made it
        Assert.Equal(zero.Name, named.Name);
        Assert.Equal("convert_offset", named.Role);
        // S184 (a): the relation list gives the relation that carries it, and each converted line's offset to the face.
        Assert.True(info.RelationList!.Any(rel => rel.Dimension == zero.Name),
            $"no relation carries {zero.Name}: {string.Join("; ", info.RelationList!.Select(rel => $"{rel.Type} [{string.Join(", ", rel.Entities)}] {rel.Dimension}"))}");
        Assert.Contains(info.RelationList!, rel => rel.Type == "offsetedge" && rel.Entities.Contains(top) && rel.Entities.Any(e => e.StartsWith("face F", StringComparison.Ordinal)));

        await Sk.FinishAsync(doc);
        var cut = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, Sketch = st.Sketch, Cut = true, DepthMm = 5 });
        var inCut = Assert.Single(cut.Dimensions!, d => d.Name == zero.Name);
        Assert.True(inCut.Role == "convert_offset", $"the cut lists {inCut.Name} = {inCut.Value} with role '{inCut.Role}'");
        Assert.All(cut.Dimensions!.Where(d => d.Name != zero.Name), d => Assert.Null(d.Role));
    }

    [Fact]
    public async Task Convert_needs_model_edges()
    {
        var (doc, _, added) = await SketchAsync("convert_neg", "front", Line([0, 0], [50, 0]));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.ConvertAsync(doc, [new EntityRef { Type = "edge", At = [0, 0, 0] }])); // no bodies
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ConvertAsync(doc, [Seg(Name(added, 0))])); // already in this sketch
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ConvertAsync(doc, []));
    }

    // ------------------------------------------------------------------ sketch_construction_set

    [Fact]
    public async Task Construction_flag_toggles_and_reads_back()
    {
        var (doc, _, added) = await SketchAsync("construction", "front", Line([0, 0], [50, 0]), Circle([20, 20], 5));
        string line = Name(added, 0);
        var on = await Ed.ConstructionSetAsync(doc, [Seg(line)], true);
        Assert.Contains(on.Changed!, c => c.Name == line && c.Construction == true);
        Assert.True((await SegmentAsync(doc, line)).Construction);
        Assert.Equal(1, on.Contours.Segments); // only the circle still counts for features

        var again = await Ed.ConstructionSetAsync(doc, [Seg(line)], true); // idempotent
        Assert.Null(again.Changed);

        await Ed.ConstructionSetAsync(doc, [Seg(line)], false);
        Assert.Null((await SegmentAsync(doc, line)).Construction);
    }

    [Fact]
    public async Task Construction_relation_and_delete_work_in_a_3D_sketch()
    {
        // 3D sketch: points are model [x, y, z] mm, and so is the geometry read back.
        string doc = await NewPartAsync("sketch3d");
        await Sk.StartAsync(doc, null, true);
        var added = await Sk.AddAsync(doc, [Line([0, 0, 0], [30, 40, 50]), Line([10, 0, 0], [10, 25, 0])]);
        string slanted = Name(added, 0), upright = Name(added, 1);
        var info = await Ed.InfoAsync(doc, null);
        Assert.True(info.ThreeD);
        var s = Assert.Single(info.Segments, x => x.Name == slanted);
        Near([30, 40, 50], new[] { s.StartMm!, s.EndMm! }.Single(p => p[2] > 1));
        Assert.Equal(Math.Sqrt(30 * 30 + 40 * 40 + 50 * 50), s.LengthMm!.Value, L);

        var on = await Ed.ConstructionSetAsync(doc, [Seg(slanted)], true);
        Assert.Contains(on.Changed!, c => c.Name == slanted && c.Construction == true);
        var fix = await Ed.RelationAddAsync(doc, "fix", [Seg(upright)]);
        Assert.Equal(fix.RelationsBefore + 1, fix.RelationsAfter);

        await Ed.DeleteAsync(doc, [Seg(slanted)]);
        Assert.Equal(upright, Assert.Single((await Ed.InfoAsync(doc, null)).Segments).Name);
        await Fails(ErrorCodes.NotSupported, () => Ed.OffsetAsync(doc, [Seg(upright)], 5, "left")); // a 2D-only tool

        var fin = await Sk.FinishAsync(doc);
        var again = await Ed.EditAsync(doc, fin.Sketch); // a 3D sketch re-opens too
        Assert.True(again.ThreeD);
        Assert.Null(again.Frame);
        Assert.Equal(1, again.Segments);
        Assert.Equal(fin.Sketch, (await Sk.FinishAsync(doc)).Sketch);
    }

    [Fact]
    public async Task Construction_set_needs_existing_segments()
    {
        var (doc, _, _) = await SketchAsync("construction_neg", "front", Line([0, 0], [50, 0]));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.ConstructionSetAsync(doc, [Seg("Line99")], true));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.ConstructionSetAsync(doc, [], true));
    }

    // ------------------------------------------------------------------ sketch_delete

    [Fact]
    public async Task Delete_removes_the_segment()
    {
        var (doc, _, added) = await SketchAsync("delete", "front", Line([0, 0], [50, 0]), Line([0, 10], [50, 10]));
        string first = Name(added, 0), second = Name(added, 1);
        var r = await Ed.DeleteAsync(doc, [Seg(first)]);
        Assert.Equal([first], r.Removed!);
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal(second, Assert.Single(info.Segments).Name);
    }

    [Fact]
    public async Task Delete_of_a_polygons_lines_warns_that_its_construction_circle_went_too()
    {
        // S86 (a): deleting a polygon's six lines removed its construction circle as well, with the diameter dimension on it
        // and the relations that tied it, and said only "6 segment(s) gone".
        var (doc, _, _) = await SketchAsync("s86_delete", "front",
            new SketchEntity { Kind = "polygon", Center = [0, 0], Sides = 6, CircumradiusMm = 10 },
            Circle([60, 0], 5));
        var info = await Ed.InfoAsync(doc, null);
        var circle = Assert.Single(info.Segments, s => s.Kind == "circle" && s.Construction == true);
        var lines = Solid(info, "line").Select(s => s.Name).ToList();
        Assert.Equal(6, lines.Count);
        var dim = await Ed.DimensionAddAsync(doc, [Seg(circle.Name)], "diameter", valueMm: 24);

        var r = await Ed.DeleteAsync(doc, lines.Select(Seg).ToList());
        Assert.Contains(circle.Name, r.Removed!);
        var w = Assert.Single(r.Warnings!);
        Assert.Contains($"'{circle.Name}'", w, StringComparison.Ordinal);
        Assert.Contains("not named", w, StringComparison.Ordinal);
        Assert.Contains(dim.Dimension.Name, w, StringComparison.Ordinal); // the dimension that went with it
        Assert.Contains("Relations that tied it went too: ", w, StringComparison.Ordinal);
        Assert.Contains($"coincident: origin, {circle.Name} centre", w, StringComparison.Ordinal); // a relation of the circle itself

        // Naming everything that goes warns of nothing.
        var (doc2, _, added2) = await SketchAsync("s86_delete_named", "front", Line([0, 0], [50, 0]), Line([0, 10], [50, 10]));
        var plain = await Ed.DeleteAsync(doc2, [Seg(Name(added2, 0)), Seg(Name(added2, 1))]);
        Assert.Null(plain.Warnings);
    }

    [Fact]
    public async Task Delete_names_the_virtual_sharp_it_leaves_and_the_dimensions_that_went()
    {
        // S226: a line and an arc meet at [40, 0], a horizontal dimension on that corner, then a fillet: the dimension stays on
        // the virtual sharp. The line and both arcs deleted, then the dimension: the sharp's point stayed on no segment, the
        // sketch read under from then on and nothing named the point.
        var (doc, _, added) = await SketchAsync("s226_delete", "front", Line([0, 0], [40, 0]),
            new SketchEntity { Kind = "arc", Center = [60, 0], RadiusMm = 20, StartDeg = 90, EndDeg = 180 }, Circle([0, 50], 5));
        string line = Name(added, 0), arc = Name(added, 1), circle = Name(added, 2);
        var origin = new EntityRef { Name = "origin" };
        await Ed.RelationAddAsync(doc, "fix", [Seg(circle)]);
        string sharp = (await Ed.DimensionAddAsync(doc, [origin, At(40, 0)], "horizontal")).Dimension.Name;
        var f = await Ed.FilletAsync(doc, null, [40, 0], 4);
        string fillet = Assert.Single(f.Created!, x => x.Kind == "arc").Name;
        string radius = Assert.Single((await Ed.InfoAsync(doc, null)).Dimensions!, x => Math.Abs(x.Value - 4) < L).Name;

        var r = await Ed.DeleteAsync(doc, [Seg(line), Seg(arc), Seg(fillet)]);
        string w = Assert.Single(r.Warnings ?? []);
        Assert.Contains($"left a sketch point on no segment: [40, 0] (held by {sharp})", w);
        Assert.Contains("sketch_delete {at:[40, 0], type:\"sketch_point\"}", w);
        Assert.Contains(r.Checks!, c => c.StartsWith($"dimension(s) gone too: {radius} = 4 mm", StringComparison.Ordinal));
        var held = await Ed.InfoAsync(doc, null);
        var p = Assert.Single(held.FreePoints!);
        Near([40, 0], p.AtMm);
        Assert.Equal([sharp], p.HeldBy!);

        var d = await Ed.DeleteAsync(doc, [Seg(sharp)]);
        Assert.Contains("left on no segment: sketch point [40, 0] (nothing holds it)", d.Checks!);
        Assert.Null(d.Warnings);
        var loose = await Ed.InfoAsync(doc, null);
        Assert.Equal("under", loose.Constrained);
        Assert.Null(Assert.Single(loose.FreePoints!).HeldBy);

        // The call the warning gives removes it, and says nothing more of points.
        var gone = await Ed.DeleteAsync(doc, [new EntityRef { Type = "sketch_point", At = [40, 0] }]);
        Assert.Null(gone.Warnings);
        var end = await Ed.InfoAsync(doc, null);
        Assert.Equal("fully", end.Constrained);
        Assert.Null(end.FreePoints);
    }

    [Fact]
    public async Task Delete_names_a_point_it_leaves_in_a_fully_defined_sketch_and_a_live_sharp_is_not_one()
    {
        // S226: the sharp of two lines set by two dimensions: fully defined before and after its lines are gone.
        var (doc, _, added) = await SketchAsync("s226_fully", "front",
            new SketchEntity { Kind = "polyline", Points = [[10, 10], [40, 10], [40, 30]] });
        string[] l = [.. added.Entities[0].Segments];
        var origin = new EntityRef { Name = "origin" };
        string h = (await Ed.DimensionAddAsync(doc, [origin, At(40, 10)], "horizontal")).Dimension.Name;
        string v = (await Ed.DimensionAddAsync(doc, [origin, At(40, 10)], "vertical")).Dimension.Name;
        string fillet = Assert.Single((await Ed.FilletAsync(doc, null, [40, 10], 5)).Created!, x => x.Kind == "arc").Name;
        Assert.Null((await Ed.InfoAsync(doc, null)).FreePoints); // on both its lines

        // One of its two lines gone, the sharp stays with its dimensions.
        var r = await Ed.DeleteAsync(doc, [Seg(l[1])]);
        Assert.Contains($"[40, 10] (held by {h}; {v})", Assert.Single(r.Warnings!));
        Assert.Null((await Ed.DeleteAsync(doc, [Seg(l[0]), Seg(fillet)])).Warnings); // said once
        var info = await Ed.InfoAsync(doc, null);
        Assert.Equal("fully", info.Constrained);
        Assert.Null(info.UnderDefined);
        Assert.Equal([h, v], Assert.Single(info.FreePoints!).HeldBy!);

        // The point deleted takes its dimensions with it, named.
        var gone = await Ed.DeleteAsync(doc, [new EntityRef { Type = "sketch_point", At = [40, 10] }]);
        Assert.Contains(gone.Checks!, c => c.StartsWith("dimension(s) gone too: ", StringComparison.Ordinal) &&
            c.Contains($"{h} = 40 mm", StringComparison.Ordinal) && c.Contains($"{v} = 10 mm", StringComparison.Ordinal));
        Assert.Null((await Ed.InfoAsync(doc, null)).Dimensions);

        // A centre rectangle's centre is its diagonals' own while they are there, and stays when all six lines go.
        var rect = (await Sk.AddAsync(doc, [new SketchEntity { Kind = "rectangle", Center = [80, 60], WidthMm = 20, HeightMm = 10 }])).Entities[0];
        Assert.Null((await Ed.InfoAsync(doc, null)).FreePoints);
        var all = await Ed.DeleteAsync(doc, rect.Segments.Select(Seg).ToList());
        Assert.Contains("left a sketch point on no segment: [80, 60] (nothing holds it)", Assert.Single(all.Warnings ?? []));
    }

    [Fact]
    public async Task Delete_needs_existing_segments_and_an_open_sketch()
    {
        var (doc, _, added) = await SketchAsync("delete_neg", "front", Line([0, 0], [50, 0]));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.DeleteAsync(doc, [Seg("Line99")]));
        await Sk.FinishAsync(doc);
        await Fails(ErrorCodes.SketchState, () => Ed.DeleteAsync(doc, [Seg(Name(added, 0))]));
    }

    [Fact]
    public async Task Delete_takes_one_relation_by_its_id_or_one_dimension_by_its_name_alone()
    {
        // S184 (b): a 100 × 60 × 20 block from the Top plane; a Top-plane sketch with a vertical line from the origin whose end
        // is coincident to the block's bottom front edge (z 30), so the coincident fixes its length at 30 and a length of 25
        // is refused as over-defining. No tool deleted that one relation (SketchConstraintsDelAll on the point takes the
        // others on it), nor one dimension of the open sketch.
        var (doc, _, _) = await SketchAsync("rel_delete", "top", Rect(100, 60));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        var st = await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        string line = Name(await Sk.AddAsync(doc, [Line([0, 0], [0, -25])]), 0);
        await Ed.ConstrainAsync(doc,
        [
            new SketchConstraint { Relation = "coincident", Entities = [At(0, 0), new EntityRef { Name = "origin" }] },
            new SketchConstraint { Relation = "vertical", Entities = [Seg(line)] },
            new SketchConstraint { Relation = "coincident", Entities = [At(0, -25), new EntityRef { Type = "edge", At = [20, 0, 30] }] },
        ]);
        await Fails(ErrorCodes.VerifyFailed, () => Ed.DimensionAddAsync(doc, [Seg(line)], "linear", valueMm: 25));
        var info = await Ed.InfoAsync(doc, null);
        var co = Assert.Single(info.RelationList!, r => r.Type == "coincident" && r.Entities.Any(e => e.StartsWith("edge ", StringComparison.Ordinal)));
        var others = info.RelationList!.Where(r => r.Id != co.Id).Select(r => r.Id).Order().ToList();
        Assert.NotEmpty(others);

        var r1 = await Ed.DeleteAsync(doc, [new EntityRef { Id = co.Id }]);
        Assert.Equal([co.Id], r1.Removed!);
        Assert.True(r1.Warnings is null, string.Join(" | ", r1.Warnings ?? []));
        Assert.Contains(r1.Checks!, c => c.Contains(co.Id, StringComparison.Ordinal) && c.Contains("coincident", StringComparison.Ordinal));
        Assert.Contains(r1.Checks!, c => c.StartsWith("the other ", StringComparison.Ordinal));
        var after = await Ed.InfoAsync(doc, null);
        Assert.Equal(others, after.RelationList!.Select(r => r.Id).Order().ToList()); // the others kept, by the same ids
        Assert.Equal(info.Relations - 1, after.Relations);
        Assert.Equal(info.SegmentCount, after.SegmentCount);

        // The length the coincident fixed now takes its dimension.
        var dim = await Ed.DimensionAddAsync(doc, [Seg(line)], "linear", valueMm: 25);
        Assert.Equal(25, (await Ed.InfoAsync(doc, null)).Segments.Single(s => s.Name == line).LengthMm!.Value, L);

        // That dimension deleted by its name, alone: the relations stay.
        var r2 = await Ed.DeleteAsync(doc, [new EntityRef { Name = dim.Dimension.Name }]);
        Assert.Equal([dim.Dimension.Name], r2.Removed!);
        Assert.Contains(r2.Checks!, c => c.StartsWith($"dimension {dim.Dimension.Name} = 25", StringComparison.Ordinal));
        Assert.True(r2.Warnings is null, string.Join(" | ", r2.Warnings ?? []));
        var noDim = await Ed.InfoAsync(doc, null);
        Assert.Null(noDim.Dimensions);
        Assert.Equal(others, noDim.RelationList!.Select(r => r.Id).Order().ToList());
        Assert.Equal(25, noDim.Segments.Single(s => s.Name == line).LengthMm!.Value, L); // nothing moved

        // Refused before anything changes: an id gone, a dimension of another sketch, a relation with a segment.
        await Fails(ErrorCodes.EntityNotFound, () => Ed.DeleteAsync(doc, [new EntityRef { Id = co.Id }]));
        await Fails(ErrorCodes.EntityNotFound, () => Ed.DeleteAsync(doc, [new EntityRef { Name = $"D9@{st.Sketch}" }]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.DeleteAsync(doc, [new EntityRef { Name = "D1@Sketch1" }]));
        await Fails(ErrorCodes.InvalidArgument, () => Ed.DeleteAsync(doc, [Seg(line), new EntityRef { Id = others[0] }]));
        var kept = await Ed.InfoAsync(doc, null);
        Assert.Equal(others, kept.RelationList!.Select(r => r.Id).Order().ToList());
        Assert.Equal(info.SegmentCount, kept.SegmentCount);
    }

    // ------------------------------------------------------------------ workflow and sketch state

    [Fact]
    public async Task Edit_dimension_finish_rebuilds_the_extrude()
    {
        // A Ø20 × 20 cylinder; re-open its sketch, dimension the circle Ø30 and finish: V = π·15²·20.
        var (doc, sketch, added) = await SketchAsync("edit_flow", "top", Circle([0, 0], 10));
        var boss = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        Assert.Equal(Math.PI * 100 * 20, boss.Verified.VolumeDeltaMm3, 1e-2);
        await Ed.EditAsync(doc, sketch);
        var dim = await Ed.DimensionAddAsync(doc, [Seg(Name(added, 0))], "diameter", valueMm: 30);
        await Sk.FinishAsync(doc);
        var info = await new InspectService(S).ModelInfoAsync(doc);
        Assert.Equal(Math.PI * 225 * 20, info.VolumeMm3!.Value, 1e-2);
        var kept = Assert.Single((await Ed.InfoAsync(doc, sketch)).Dimensions!);
        Assert.Equal(dim.Dimension.Name, kept.Name);
        Assert.Equal(30, kept.Value, L);
    }

    [Fact]
    public async Task A_relation_whose_model_edge_was_lost_is_named_dangling_and_the_sketch_not_read_fully_defined()
    {
        // S154: a 100 × 60 × 20 block from the Top plane; a second sketch on the Top plane, a line collinear to the block's
        // bottom front edge (z 30), 40 long and 20 from the origin, fully defined. The base sketch's front side replaced by
        // an arc: the edge is gone (a straight side redrawn, or an arc seen from the Front plane, still projects to the same
        // line and the relation holds), the collinear relation dangles and SOLIDWORKS gives the sketch a rebuild warning.
        // sketch_info read 'fully' and named nothing; sketch_finish named only the rebuild warning.
        var (doc, baseSketch, _) = await SketchAsync("dangling_rel", "top", Rect(100, 60));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        var st = await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var added = await Sk.AddAsync(doc, [Line([-20, -30], [20, -30])]);
        string line = Name(added, 0);
        await Ed.RelationAddAsync(doc, "collinear", [Seg(line), new EntityRef { Type = "edge", At = [0, 0, 30] }]);
        await Ed.DimensionAddAsync(doc, [Seg(line)], "linear", valueMm: 40);
        await Ed.DimensionAddAsync(doc, [new EntityRef { Name = "origin" }, At(-20, -30)], "horizontal", valueMm: 20);
        var held = await Sk.FinishAsync(doc);
        Assert.Equal("fully", held.Constrained);
        var before = await Ed.InfoAsync(doc, st.Sketch);
        Assert.Equal("fully", before.Constrained);
        Assert.Null(before.Dangling);

        await Ed.EditAsync(doc, baseSketch);
        await Ed.DeleteAsync(doc, [At(0, -30)]);
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "arc", Start = [-50, -30], Mid = [0, -40], End = [50, -30] }]);
        var fin = await Sk.FinishAsync(doc);

        var info = await Ed.InfoAsync(doc, st.Sketch);
        Assert.True(info.Constrained != "fully", $"sketch_info read '{info.Constrained}' with its collinear to a lost edge");
        Assert.Equal("dangling", info.Constrained);
        var lost = Assert.Single(info.Dangling!);
        Assert.StartsWith("collinear: ", lost);
        Assert.Contains(line, lost);
        Assert.Contains("a model edge", lost);
        Assert.Contains(fin.Warnings ?? [], w => w.Contains($"'{st.Sketch}'", StringComparison.Ordinal) && w.Contains("dangling relation", StringComparison.Ordinal)
                                                 && w.Contains(lost, StringComparison.Ordinal));
        // S184 (a): the relation list marks it, its id the same as before the edge was lost.
        var gone = Assert.Single(info.RelationList!, r => r.Dangling == true);
        Assert.Equal("collinear", gone.Type);
        Assert.Contains(line, gone.Entities);
        Assert.Contains(before.RelationList!, r => r.Id == gone.Id && r.Type == "collinear" && r.Dangling is null);
    }

    [Fact]
    public async Task Info_lists_each_relation_with_the_entities_it_holds_and_a_stable_id()
    {
        // S184 (a): a 100 × 60 × 20 block from the Top plane; a second Top-plane sketch, a line whose end is made coincident
        // to the block's bottom front edge (z 30), and the right bottom edge converted. sketch_info read the relations by
        // type and count only ("coincident":1), so the relation that fixed a size could not be found to delete. SOLIDWORKS
        // keeps a hidden curve for each model edge held (not in GetSketchSegments): they are counted apart.
        var (doc, _, _) = await SketchAsync("rel_list", "top", Rect(100, 60));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        var inspect = new InspectService(S);
        string front = Assert.Single((await inspect.EdgeListAsync(doc, new EntityFilter { Near = [0, 0, 30], WithinMm = 0.001 }, 10, 0, false)).Edges).Id;
        string right = Assert.Single((await inspect.EdgeListAsync(doc, new EntityFilter { Near = [50, 0, 0], WithinMm = 0.001 }, 10, 0, false)).Edges).Id;

        var st = await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        string line = Name(await Sk.AddAsync(doc, [Line([0, 0], [0, -25])]), 0);
        await Ed.RelationAddAsync(doc, "coincident", [At(0, -25), new EntityRef { Type = "edge", At = [20, 0, 30] }]);
        string conv = Assert.Single((await Ed.ConvertAsync(doc, [new EntityRef { Type = "edge", At = [50, 0, 0] }])).Created!).Name;

        var info = await Ed.InfoAsync(doc, null);
        Assert.True(info.RelationList is not null,
            $"sketch_info lists no relation with what it holds, only {string.Join(", ", info.RelationTypes?.Select(kv => $"{kv.Key}:{kv.Value}") ?? [])}");
        Assert.Equal(info.Relations, info.RelationList!.Count);
        var co = Assert.Single(info.RelationList, r => r.Type == "coincident");
        Assert.Equal(new[] { $"edge {front}", $"{line} end" }.Order(StringComparer.Ordinal), co.Entities.Order(StringComparer.Ordinal));
        var use = Assert.Single(info.RelationList, r => r.Type == "useedge");
        Assert.Equal(new[] { $"edge {right}", conv }.Order(StringComparer.Ordinal), use.Entities.Order(StringComparer.Ordinal));
        Assert.All(info.RelationList, r => Assert.Matches("^R[0-9a-f]{8}$", r.Id));
        Assert.Equal(info.RelationList.Count, info.RelationList.Select(r => r.Id).Distinct().Count());
        Assert.Equal(2, info.SegmentCount); // the line and the converted line; the two hidden curves apart
        Assert.Equal(2, info.ReferenceCurves);

        // The ids stay while what they hold stays: another relation added, and the sketch closed.
        await Ed.RelationAddAsync(doc, "coincident", [At(0, -5), new EntityRef { Name = "origin" }]);
        var more = await Ed.InfoAsync(doc, null);
        Assert.Equal(3, more.RelationList!.Count);
        Assert.Contains(more.RelationList, r => r.Id == co.Id && r.Type == "coincident");
        Assert.Contains(more.RelationList, r => r.Id == use.Id && r.Type == "useedge");
        var origin = Assert.Single(more.RelationList, r => r.Id != co.Id && r.Id != use.Id);
        Assert.Equal(new[] { "origin", $"{line} start" }.Order(StringComparer.Ordinal), origin.Entities.Order(StringComparer.Ordinal));
        await Sk.FinishAsync(doc);
        var closed = await Ed.InfoAsync(doc, st.Sketch);
        Assert.Equal(more.RelationList.Select(r => r.Id).Order(), closed.RelationList!.Select(r => r.Id).Order());
        Assert.Equal(2, closed.ReferenceCurves);
    }

    [Fact]
    public async Task Finishing_an_edited_sketch_whose_rebuild_adds_a_body_gives_the_change()
    {
        // S199: a 40 × 30 × 10 boss; a Ø20 circle apart added to its sketch makes a second body at sketch_finish's rebuild.
        // That change was reported by no call: equation_set after it read volumeDeltaMm3 0 against a model it had not made.
        var (doc, sketch, _) = await SketchAsync("finish_body", "top", Rect(40, 30));
        var boss = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        Assert.Equal(12_000, boss.Verified.VolumeDeltaMm3, 1e-2);
        await Ed.EditAsync(doc, sketch);
        await Sk.AddAsync(doc, [Circle([100, 0], 10)]);
        var fin = await Sk.FinishAsync(doc);
        double disc = Math.PI * 100 * 10;
        Assert.True(fin.VolumeDeltaMm3 is not null, "sketch_finish gave no volumeDeltaMm3 for the body its rebuild added");
        Assert.Equal(disc, fin.VolumeDeltaMm3!.Value, 1e-2);
        Assert.Equal(2, fin.Model!.Bodies);
        Assert.Equal(12_000 + disc, fin.Model.VolumeMm3, 1e-2);
        Assert.Contains(fin.Warnings ?? [], w => w.Contains("from 1 to 2 bodies", StringComparison.Ordinal));

        // equation_set's delta is its own call's: nothing it drove changed the model, and its model is sketch_finish's.
        var eq = await new PropertiesService(S).EquationSetAsync(doc, "W", "10mm");
        Assert.Equal(0, eq.VolumeDeltaMm3!.Value, 1e-6);
        Assert.Equal(fin.Model.VolumeMm3, eq.Model!.VolumeMm3, 1e-6);
        Assert.Equal(2, eq.Model.Bodies);

        // A new sketch that no feature uses changes nothing, and its finish carries no model.
        await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [Circle([0, 50], 5)]);
        var plain = await Sk.FinishAsync(doc);
        Assert.Null(plain.VolumeDeltaMm3);
        Assert.Null(plain.Model);
    }

    [Fact]
    public async Task Finishing_with_discard_leaves_an_edited_sketch_and_the_model_as_they_were_and_removes_a_new_one()
    {
        // S65 (t): no way to leave a sketch dropping its changes; doc_undo after sketch_finish re-opened the sketch, the
        // features after it rolled back. A 40 × 30 × 10 boss; a Ø20 circle apart and a 50 mm dimension on its 40 mm side
        // added in sketch_edit would make a second body and a 50 wide boss.
        var (doc, sketch, _) = await SketchAsync("discard", "top", Rect(40, 30));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        var opened = await Ed.EditAsync(doc, sketch);
        await Sk.AddAsync(doc, [Circle([100, 0], 10)]);
        var side = Solid(await Ed.InfoAsync(doc, null), "line").First(l => Math.Abs((l.LengthMm ?? 0) - 40) < L);
        await Ed.DimensionAddAsync(doc, [Seg(side.Name)], "linear", valueMm: 50);
        var fin = await Sk.FinishAsync(doc, discard: true);
        var bodies = await new MeasureService(S).BodyListAsync(doc);
        Assert.True(bodies.Solids == 1 && Math.Abs(bodies.Bodies[0].VolumeMm3!.Value - 12_000) < 1e-2,
            $"after sketch_finish {{discard}}: {bodies.Solids} solids, {bodies.Bodies.Sum(b => b.VolumeMm3 ?? 0):F3} mm³ (12000 before the edit)");
        Assert.True(fin.Discarded);
        Assert.Equal(sketch, fin.Sketch);
        Assert.Equal(opened.Segments, fin.Segments);
        Assert.Null(fin.VolumeDeltaMm3);
        var info = await Ed.InfoAsync(doc, sketch);
        Assert.False(info.Open);
        Assert.DoesNotContain(info.Segments, s => s.Kind == "circle");
        Assert.Empty(info.Dimensions ?? []);
        Assert.Equal(2, Solid(info, "line").Count(l => Math.Abs((l.LengthMm ?? 0) - 40) < L));
        // SOLIDWORKS keeps no undo step across the discard: doc_undo has nothing of the server's to take back (S267: says so).
        await Fails(ErrorCodes.NotSupported, () => new FeatureManagementService(S).UndoAsync(doc));

        // A new sketch discarded is gone, and the feature tools no longer take it as the last sketch.
        var st = await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [Circle([0, 50], 5)]);
        var gone = await Sk.FinishAsync(doc, discard: true);
        Assert.True(gone.Discarded);
        Assert.Equal(0, gone.Segments);
        Assert.Contains(gone.Warnings ?? [], w => w.Contains(st.Sketch, StringComparison.Ordinal) && w.Contains("removed", StringComparison.Ordinal));
        Assert.DoesNotContain((await new InspectService(S).FeatureListAsync(doc, false, 100, 0)).Features, f => f.Name == st.Sketch);
        Assert.Equal(12_000, (await new MeasureService(S).BodyListAsync(doc)).Bodies.Single().VolumeMm3!.Value, 1e-2);

        // A 3D sketch's added line is dropped too.
        var three = await Sk.StartAsync(doc, null, true);
        await Sk.AddAsync(doc, [Line([0, 0, 0], [10, 10, 10])]);
        await Sk.FinishAsync(doc);
        await Ed.EditAsync(doc, three.Sketch);
        await Sk.AddAsync(doc, [Line([10, 10, 10], [20, 0, 0])]);
        var fin3 = await Sk.FinishAsync(doc, discard: true);
        Assert.True(fin3.Discarded);
        Assert.Equal(1, fin3.Segments);
    }

    [Fact]
    public async Task Finishing_a_used_profile_left_open_names_the_feature_and_a_discard_after_it_goes_back()
    {
        // S314: on a sketch a boss uses, one line of its profile deleted, SOLIDWORKS puts up its Repair Sketch window and keeps
        // the sketch open; sketch_finish said only "Check dialog_list", and the discard after it "re-opened by doc_undo".
        var (doc, sketch, added) = await SketchAsync("s314_discard", "top", Rect(40, 30));
        string boss = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 })).Feature.Name;
        await Ed.EditAsync(doc, sketch);
        await Ed.DeleteAsync(doc, [Seg(Sides(added, 0)[0])]);
        for (int i = 0; i < 2; i++) // the second one says the same
        {
            var ex = await Fails(ErrorCodes.SketchState, () => Sk.FinishAsync(doc));
            string left = string.Join("; ", S.ListDialogs().Select(w => w.Describe()));
            Assert.True(ex.Message.Contains($"'{boss}'", StringComparison.Ordinal), $"{ex.ToAgentText()} || windows left: {left}");
            Assert.Contains("closed profile", ex.Message);
            Assert.Contains("1 open contour; loose ends: ", ex.Message);
            Assert.Contains("[20, -15]", ex.Message);
            Assert.Contains("[-20, -15]", ex.Message);
            Assert.Contains("discard:true", ex.Hint);
            Assert.DoesNotContain("dialog_list", ex.ToAgentText());
            Assert.Equal("", left);
            Assert.True((await Ed.InfoAsync(doc, null)).Open);
        }

        var fin = await Sk.FinishAsync(doc, discard: true);
        Assert.True(fin.Discarded);
        Assert.Equal(4, fin.Segments);
        Assert.True(fin.Warnings is null, string.Join(" | ", fin.Warnings ?? []));
        Assert.Equal(12_000, (await new MeasureService(S).BodyListAsync(doc)).Bodies.Single().VolumeMm3!.Value, 1e-2);
    }

    [Fact]
    public async Task Finishing_a_used_profile_closed_again_after_a_refusal_gives_the_change_against_the_model_before()
    {
        // S314: the refused sketch_finish also forgot the model sketch_edit had read, so the next one gave no change.
        var (doc, sketch, added) = await SketchAsync("s314_close", "top", Rect(40, 30));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Ed.EditAsync(doc, sketch);
        var right = await SegmentAsync(doc, Sides(added, 0)[1]);
        double x = right.StartMm![0];
        await Ed.DeleteAsync(doc, [Seg(right.Name)]);
        await Fails(ErrorCodes.SketchState, () => Sk.FinishAsync(doc));
        await Sk.AddAsync(doc, [new SketchEntity { Kind = "polyline", Points = [[x, -15], [x + 10, 0], [x, 15]] }]);
        var fin = await Sk.FinishAsync(doc);
        Assert.True(fin.VolumeDeltaMm3 is not null, "sketch_finish gave no volumeDeltaMm3 after a refused one");
        Assert.Equal(1_500, fin.VolumeDeltaMm3!.Value, 1e-2); // a 30 x 10 triangle, 10 high
    }

    [Fact]
    public async Task Finishing_a_used_sketch_says_what_keeps_it_open_and_leaves_a_cut_its_open_line()
    {
        // S314: what else SOLIDWORKS keeps a used sketch open for, and what it does not.
        async Task<string> RefusedAsync(string doc)
        {
            var ex = await Fails(ErrorCodes.SketchState, () => Sk.FinishAsync(doc));
            Assert.Empty(S.ListDialogs());
            Assert.True((await Sk.FinishAsync(doc, discard: true)).Discarded);
            return ex.Message;
        }
        var (doc, sketch, added) = await SketchAsync("s314_boss", "top", Rect(40, 30));
        string boss = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 })).Feature.Name;
        await Ed.EditAsync(doc, sketch);
        await Sk.AddAsync(doc, [Line([60, 0], [60, 20])]);
        string mixed = await RefusedAsync(doc);
        Assert.Contains($"'{boss}' uses it and needs a closed profile, and its profile does not close: 1 open contour beside 1 closed (MixedContours); loose ends: ", mixed);
        Assert.Contains("[60, 20]", mixed);
        await Ed.EditAsync(doc, sketch);
        await Ed.DeleteAsync(doc, Sides(added, 0).Select(Seg).ToArray());
        Assert.Contains($"'{boss}' uses it and needs a closed profile, and nothing drawn in it makes one", await RefusedAsync(doc));

        // A cut takes one open line: the sketch closes, as before.
        var cutSketch = await Sk.StartAsync(doc, new EntityRef { At = [0, 10, 0], Type = "face" }, false);
        var hole = await Sk.AddAsync(doc, [Rect(10, 10)]);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Cut = true });
        await Ed.EditAsync(doc, cutSketch.Sketch);
        await Ed.DeleteAsync(doc, [Seg(Sides(hole, 0)[0])]);
        Assert.Equal(3, (await Sk.FinishAsync(doc)).Segments);

        var (rev, profile, ring) = await SketchAsync("s314_revolve", "front",
            new SketchEntity { Kind = "rectangle", Corners = [[10, 0], [20, 20]] }, Centerline([0, 0], [0, 30]));
        string revolve = (await new PartFeatureService(S).RevolveAsync(new RevolveRequest { Doc = rev })).Feature.Name;
        await Ed.EditAsync(rev, profile);
        await Ed.DeleteAsync(rev, [Seg(Sides(ring, 0)[1])]);
        Assert.Contains($"'{revolve}' uses it and needs a closed profile, and its profile does not close: 1 open contour; loose ends: ", await RefusedAsync(rev));
    }

    [Fact]
    public async Task Undo_after_a_discard_says_the_undo_stack_ends_there_and_the_discard_is_the_servers()
    {
        // S267: doc_undo after sketch_finish {discard} in a part the server made was NOT_OWNED, "since it was opened or last
        // changed by someone else", for a part nobody else touched. The refusal stands (S207: SOLIDWORKS keeps no undo step
        // across the discard); it says so, and the stamp the discard leaves is the server's.
        var (doc, sketch, _) = await SketchAsync("discard_undo", "top", Rect(40, 30));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 10 });
        await Ed.EditAsync(doc, sketch);
        await Sk.AddAsync(doc, [Circle([100, 0], 10)]);
        var fin = await Sk.FinishAsync(doc, discard: true);
        Assert.True(fin.Discarded);
        var (now, seen) = await TestHooks.UpdateStampAsync(S, doc);
        string stamps = $"stamp after the discard {now} (seen {seen})";
        var ex = await Assert.ThrowsAsync<SwException>(() => new FeatureManagementService(S).UndoAsync(doc));
        Assert.True(ex.Code == ErrorCodes.NotSupported && ex.Message.Contains("discard", StringComparison.Ordinal)
            && !ex.Message.Contains("someone else", StringComparison.Ordinal), $"{ex.ToAgentText()} || {stamps}");
        Assert.Equal(now, seen);

        // The next writes read the discard as the server's; a step after it is undone, and none before it.
        var st = await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        var add = await Sk.AddAsync(doc, [Circle([0, 50], 5)]);
        var fin2 = await Sk.FinishAsync(doc);
        var boss = await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 });
        var warned = new[] { st.Warnings, add.Warnings, fin2.Warnings, boss.Warnings }.SelectMany(w => w ?? [])
            .Where(w => w.Contains("outside this server", StringComparison.Ordinal)).ToList();
        Assert.True(warned.Count == 0, $"{string.Join(" | ", warned)} || {stamps}");
        var many = await Fails(ErrorCodes.InvalidArgument, () => new FeatureManagementService(S).UndoAsync(doc, 20));
        Assert.Contains("discard", many.Message, StringComparison.Ordinal);
        var undone = await new FeatureManagementService(S).UndoAsync(doc);
        Assert.Contains(boss.Feature.Name, undone.Removed ?? []);
    }

    [Fact]
    public async Task Finishing_an_empty_sketch_says_solidworks_dropped_it()
    {
        // S195: SOLIDWORKS drops a sketch left with nothing drawn when it closes; sketch_finish said only "segments":0, and the
        // next feature_delete of the name failed ENTITY_NOT_FOUND. A drawn sketch's finish carries no such word.
        string doc = await NewPartAsync("finish_empty");
        var st = await Sk.StartAsync(doc, new EntityRef { Name = "top" }, false);
        var fin = await Sk.FinishAsync(doc);
        Assert.Equal(0, fin.Segments);
        Assert.True(fin.Warnings?.Any(w => w.Contains("dropped", StringComparison.Ordinal) && w.Contains(st.Sketch, StringComparison.Ordinal)) == true,
            $"sketch_finish of the empty '{st.Sketch}' did not say SOLIDWORKS dropped it (warnings: {string.Join(" | ", fin.Warnings ?? [])})");
        await Fails(ErrorCodes.EntityNotFound, () => new FeatureManagementService(S).DeleteAsync(doc, [st.Sketch]));


        var st2 = await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [Circle([0, 0], 5)]);
        var drawn = await Sk.FinishAsync(doc);
        Assert.Equal(st2.Sketch, drawn.Sketch);
        Assert.Null(drawn.Warnings);
    }

    [Fact]
    public async Task Editing_tools_need_the_servers_open_sketch()
    {
        string doc = await NewPartAsync("no_sketch");
        await Fails(ErrorCodes.SketchState, () => Ed.TrimAsync(doc, [0, 0]));
        await Fails(ErrorCodes.SketchState, () => Ed.DimensionAddAsync(doc, [Seg("Line1")], "linear", valueMm: 5));
        await Fails(ErrorCodes.SketchState, () => Ed.RelationAddAsync(doc, "horizontal", [Seg("Line1")]));
        await Fails(ErrorCodes.SketchState, () => Ed.OffsetAsync(doc, [Seg("Line1")], 5, "outward"));
        await Fails(ErrorCodes.SketchState, () => Ed.ConvertAsync(doc, [new EntityRef { Type = "edge", At = [0, 0, 0] }]));
    }

    // ------------------------------------------------------------------ S303: a contour that broke under its feature

    private static EntityRef BlockTop => new() { At = [40, 20, 20], Type = "face" };

    /// <summary>A 100 x 20 x 60 block with a material, so a clean model_review of it reads 0 errors, 0 warnings.</summary>
    private async Task<string> CleanBlockAsync(string name)
    {
        var (doc, _, _) = await SketchAsync(name, "top", Rect(100, 60));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 20 });
        await new PropertiesService(S).MaterialSetAsync(doc, "AISI 1020");
        return doc;
    }

    private async Task<string> SketchOnTopAsync(string doc, params SketchEntity[] entities)
    {
        var s = await Sk.StartAsync(doc, BlockTop, false);
        await Sk.AddAsync(doc, entities);
        return s.Sketch;
    }

    /// <summary>The block's top face converted into the open sketch, its first <paramref name="construction"/> segments made construction.</summary>
    private async Task ConvertTopAsync(string doc, int construction = 4)
    {
        var c = await Ed.ConvertAsync(doc, [BlockTop]);
        Assert.Equal(4, c.Created!.Count);
        await Ed.ConstructionSetAsync(doc, c.Created.Take(construction).Select(x => Seg(x.Name)).ToArray(), true);
    }

    /// <summary>Cuts <paramref name="cut"/> through the block, inserted right after it (before the features that use its top face).</summary>
    private async Task CutBeforeAsync(string doc, params SketchEntity[] cut)
    {
        var fm = new FeatureManagementService(S);
        await fm.RollbackAsync(doc, "Boss-Extrude1");
        await SketchOnTopAsync(doc, cut);
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, End = "through_all", Cut = true });
        await fm.RollbackAsync(doc, "end");
    }

    private static SketchEntity Corners(double x0, double y0, double x1, double y1) => new() { Kind = "rectangle", Corners = [[x0, y0], [x1, y1]] };

    private static string Told(ReviewResult r) => $"{r.ErrorCount} errors, {r.WarningCount} warnings: " +
        string.Join(" | ", r.Issues.Where(i => i.Severity != "info").Select(i => $"{i.Severity} {i.Kind} {i.Where}: {i.Message}"));

    [Fact]
    public async Task Review_warns_of_a_converted_loop_that_gained_segments()
    {
        // S179 (a): a hole's sketch held the face's outline as construction lines. A cut inserted before it notched the
        // face: the loop gained 8 regular segments along the notches, and model_review read 0 errors, 0 warnings.
        string doc = await CleanBlockAsync("s303_gain");
        var hole = await new PartFeatureService(S).HoleAsync(new HoleRequest { Doc = doc, Points = [[-20, 20, 0]], DiameterMm = 5, End = "through_all" });
        string sketch = hole.PlacementSketches![0].Sketch;
        await Ed.EditAsync(doc, sketch);
        await ConvertTopAsync(doc);
        await Sk.FinishAsync(doc);
        var review = new ReviewService(S);
        var sound = await review.ReviewAsync(doc);
        Assert.True(sound is { ErrorCount: 0, WarningCount: 0 }, Told(sound));

        // The notch away from the outline first: the loop keeps its 4 segments, nothing to tell.
        await CutBeforeAsync(doc, Circle([20, 0], 5));
        var still = await review.ReviewAsync(doc);
        Assert.True(still is { ErrorCount: 0, WarningCount: 0 }, Told(still));

        await CutBeforeAsync(doc, Corners(-10, 20, 10, 40), Corners(-10, -40, 10, -20));
        var info = await Ed.InfoAsync(doc, sketch);
        Assert.Equal((12, 8), (info.SegmentCount, Solid(info, "line").Count()));
        Assert.Equal("ManyOpen", info.Contours.Problem);
        var r = await review.ReviewAsync(doc);
        Assert.True(r is { ErrorCount: 0, WarningCount: 1 }, Told(r));
        var w = Assert.Single(r.Issues, i => i.Severity == "warning");
        Assert.Equal(("sketch_gained_segments", sketch), (w.Kind, w.Where));
        Assert.Contains("8 segments", w.Message);
        Assert.Contains(hole.Feature.Name, w.Message);
    }

    [Fact]
    public async Task A_cut_that_failed_as_its_sketchs_loop_gained_segments_says_so_and_they_made_construction_repair_it()
    {
        string doc = await CleanBlockAsync("s303_cut");
        var s = await Sk.StartAsync(doc, BlockTop, false);
        await ConvertTopAsync(doc);
        await Sk.AddAsync(doc, [Circle([-30, 0], 4), Circle([30, 0], 4)]);
        string cut = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Cut = true })).Feature.Name;
        await CutBeforeAsync(doc, Corners(-10, 20, 10, 40));
        var fm = new FeatureManagementService(S);
        var e = Assert.Single((await fm.RebuildAsync(doc, force: true)).Errors);
        Assert.Equal((cut, 51), (e.Feature, e.Code));
        Assert.Contains("1 open contour beside 2 closed", e.Contour);
        Assert.Contains("gained 4 segments", e.Contour);
        var w = Assert.Single((await new ReviewService(S).ReviewAsync(doc)).Issues, i => i.Kind == "sketch_gained_segments");
        Assert.Equal(s.Sketch, w.Where);

        await Ed.EditAsync(doc, s.Sketch);
        var added = Solid(await Ed.InfoAsync(doc, null), "line").Select(l => Seg(l.Name)).ToArray();
        Assert.Equal(4, added.Length);
        await Ed.ConstructionSetAsync(doc, added, true);
        await Sk.FinishAsync(doc);
        Assert.Empty((await fm.RebuildAsync(doc, force: true)).Errors);
        var r = await new ReviewService(S).ReviewAsync(doc);
        Assert.True(r is { ErrorCount: 0, WarningCount: 0 }, Told(r));
    }

    [Fact]
    public async Task Review_does_not_warn_of_a_contour_its_feature_uses_as_it_is()
    {
        // The sound side of S179 (a): sketches that are open, or hold more than one loop, or a loop part construction, by design.
        string doc = await CleanBlockAsync("s303_sound");
        string thin = await SketchOnTopAsync(doc, Line([-40, 10], [-20, 25]));
        await Sk.FinishAsync(doc);
        await TestHooks.RawExtrudeAsync(S, doc, thin, "thin");
        // One side of the face's outline as a thin wall's line, the other three construction, as a user leaves them.
        await Sk.StartAsync(doc, BlockTop, false);
        await ConvertTopAsync(doc, 3);
        string side = (await Sk.FinishAsync(doc)).Sketch;
        await TestHooks.RawExtrudeAsync(S, doc, side, "thin");
        // A selected contour of a rectangle crossed by a line.
        string region = await SketchOnTopAsync(doc, Corners(0, -20, 20, 0), Line([10, -25], [10, 5]));
        await Sk.FinishAsync(doc);
        await TestHooks.RawExtrudeAsync(S, doc, region, "region");
        // Several closed loops, one inside another, with a construction line.
        await SketchOnTopAsync(doc, Circle([-30, -10], 6), Circle([-30, -10], 3), Circle([-10, 5], 2), Centerline([-40, -20], [0, 20]));
        await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Cut = true });
        // Two hole points, an open path, a sketch no feature uses.
        await new PartFeatureService(S).HoleAsync(new HoleRequest { Doc = doc, Points = [[32, 20, 10], [32, 20, -10]], DiameterMm = 3, End = "through_all" });
        var path = await Sk.StartAsync(doc, new EntityRef { Name = "front" }, false);
        await Sk.AddAsync(doc, [Line([80, 0], [80, 40]), Line([80, 40], [110, 40])]);
        await Sk.FinishAsync(doc);
        await new AdvancedFeatureService(S).SweepAsync(new SweepRequest { Doc = doc, Path = new EntityRef { Name = path.Sketch }, CircularProfileDiameterMm = 4 });
        await SketchOnTopAsync(doc, Corners(-45, -25, -40, -20), Line([-38, -25], [-38, -20]));
        await Sk.FinishAsync(doc);
        string open = await SketchOnTopAsync(doc, Line([46, -40], [46, 40]));
        await Sk.FinishAsync(doc);
        await TestHooks.RawExtrudeAsync(S, doc, open, "open_cut");

        var r = await new ReviewService(S).ReviewAsync(doc);
        Assert.True(r is { ErrorCount: 0, WarningCount: 0 }, Told(r));
    }

    [Fact]
    public async Task Review_warns_of_a_profile_left_open_before_the_rebuild_fails_its_feature()
    {
        string doc = await CleanBlockAsync("s303_open");
        string sketch = await SketchOnTopAsync(doc, Corners(0, -20, 20, 0));
        string cut = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5, Cut = true })).Feature.Name;
        await TestHooks.DrawUnrebuiltAsync(S, doc, sketch, [30, -20], [30, 0]);
        var r = await new ReviewService(S).ReviewAsync(doc);
        Assert.Equal(0, r.ErrorCount);
        var w = Assert.Single(r.Issues, i => i.Kind == "sketch_contour");
        Assert.Equal(("warning", sketch), (w.Severity, w.Where));
        Assert.Contains($"'{cut}'", w.Message);
        Assert.Contains("1 open contour", w.Message);
    }

    [Fact]
    public async Task A_profile_that_crosses_itself_is_told_apart_from_a_lost_reference()
    {
        // S179 (c): a side wall grown past the opposite one folds the outline over itself. SOLIDWORKS gives error 51,
        // swSketchErrorExtRefFail, on a sketch held collinear to model edges, which read as a lost reference.
        string doc = await CleanBlockAsync("s303_cross");
        string sketch = await SketchOnTopAsync(doc, new SketchEntity
        {
            Kind = "polyline", Closed = true,
            Points = [[-50, -30], [50, -30], [50, 25], [40, 25], [40, -20], [-40, -20], [-40, 25], [-50, 25]],
        });
        EntityRef E(double x, double z) => new() { At = [x, 20, z], Type = "edge" };
        await Ed.ConstrainAsync(doc, [Rel("collinear", Seg("Line8"), E(-50, 0)), Rel("collinear", Seg("Line2"), E(50, 0)),
            Rel("collinear", Seg("Line1"), E(0, 30)), Dim("linear", 10, Seg("Line8"), Seg("Line6")), Dim("linear", 10, Seg("Line2"), Seg("Line4")),
            Dim("linear", 10, Seg("Line1"), Seg("Line5"))]);
        string boss = (await new FeatureService(S).ExtrudeAsync(new ExtrudeRequest { Doc = doc, DepthMm = 5 })).Feature.Name;
        const string Crosses = "crosses or touches itself";
        var fm = new FeatureManagementService(S);
        string wall = "D1@" + sketch;
        var ex = await Fails(ErrorCodes.RebuildError, () => fm.DimensionSetAsync(doc, [new DimensionValue { Name = wall, Value = 95 }]));
        Assert.Contains("swSketchErrorExtRefFail", ex.Message);
        Assert.True(ex.Message.Contains(Crosses), "dimension_set: " + ex.Message);
        Assert.Contains("no relation of it has lost its reference", ex.Message);
        Assert.True(ex.Hint!.Contains("outline closed", StringComparison.Ordinal), "hint: " + ex.Hint); // S315 (a): it spoke of a fillet

        var props = new PropertiesService(S);
        var set = await props.EquationSetAsync(doc, wall, "95");
        string Rows(object? rows) => System.Text.Json.JsonSerializer.Serialize(rows);
        Assert.True(Rows(set.FeatureErrors).Contains(Crosses), "equation_set: " + Rows(set.FeatureErrors));
        Assert.Contains(set.Warnings!, w => w.Contains(boss) && w.Contains(Crosses));
        var rebuilt = await fm.RebuildAsync(doc, force: true);
        Assert.True(Rows(rebuilt.Errors).Contains(Crosses), "doc_rebuild: " + Rows(rebuilt.Errors));
        var r = await new ReviewService(S).ReviewAsync(doc);
        Assert.Contains(Crosses, Assert.Single(r.Issues, i => i.Kind == "rebuild_error" && i.Where == boss).Message);
        Assert.DoesNotContain(r.Issues, i => i.Kind is "sketch_contour" or "sketch_gained_segments"); // told once

        // The other cause of 51: the outline still closes, its reference is what went (a converted edge that a cut split).
        await props.EquationSetAsync(doc, wall, "10");
        Assert.Empty((await fm.RebuildAsync(doc, force: true)).Errors);
    }
}
