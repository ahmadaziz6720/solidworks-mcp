using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Services;
using Xunit;

namespace SolidWorksMcp.UnitTests;

/// <summary>The pure placement math of the assembly area (AsmMath): rotations, moves, ArrayData layouts.</summary>
public class AssemblyMathTests
{
    private const double E = 1e-12;

    private static void Near(Vec3 want, Vec3 got, double tol = E)
    {
        Assert.True(want.DistanceTo(got) <= tol, $"expected {want}, got {got}");
    }

    [Fact]
    public void Rotation_follows_the_right_hand_rule()
    {
        var rz = AsmMath.Rotation(Vec3.UnitZ, Math.PI / 2);
        Near(Vec3.UnitY, AsmMath.Apply(rz, Vec3.UnitX));
        Near(-Vec3.UnitX, AsmMath.Apply(rz, Vec3.UnitY));
        Near(Vec3.UnitZ, AsmMath.Apply(rz, Vec3.UnitZ));
        Assert.Equal(Math.PI / 2, AsmMath.AngleOf(rz), 12);

        // 120° about [1,1,1] permutes the axes x → y → z → x (and the axis needn't be a unit vector).
        var r3 = AsmMath.Rotation(new Vec3(2, 2, 2), Units.Rad(120));
        Near(Vec3.UnitY, AsmMath.Apply(r3, Vec3.UnitX));
        Near(Vec3.UnitZ, AsmMath.Apply(r3, Vec3.UnitY));
        Near(Vec3.UnitX, AsmMath.Apply(r3, Vec3.UnitZ));
    }

    [Fact]
    public void Rotations_are_orthonormal_and_the_transpose_inverts_them()
    {
        var r = AsmMath.Rotation(new Vec3(0.3, -1, 2), Units.Rad(37));
        Assert.True(AsmMath.IsIdentity(AsmMath.Multiply(r, AsmMath.Transpose(r)), 1e-12));
        Assert.True(AsmMath.IsIdentity(AsmMath.Rotation(Vec3.UnitX, 0)));
        var (x, y, z) = AsmMath.Axes(r);
        Assert.Equal(1, x.Length, 12);
        Near(z, x.Cross(y)); // right-handed
        Assert.Equal(r, AsmMath.FromAxes(x, y, z));
    }

    [Fact]
    public void Row_layout_maps_like_Xform_and_the_column_layout_is_its_transpose()
    {
        // Xform (Geometry) assumes SOLIDWORKS applies ArrayData to row vectors; RowLayout encodes "assembly = R·part + t" in it.
        var r = AsmMath.Rotation(Vec3.UnitZ, Math.PI / 2);
        var (x, y, z) = AsmMath.Axes(r);
        var t = new Vec3(0.1, 0.2, 0.3);
        var p = new Vec3(0.04, 0.01, 0.02); // the far corner of a 40 x 10 x 20 box
        var rows = new Xform(AsmMath.RowLayout(x, y, z, t));
        Near(t + AsmMath.Apply(r, p), rows.ApplyPoint(p));
        Near(new Vec3(0.09, 0.24, 0.32), rows.ApplyPoint(p));

        // Read with the row convention, the column layout is the transposed rotation (what a column-vector SOLIDWORKS would want).
        var cols = new Xform(AsmMath.ColumnLayout(x, y, z, t));
        Near(t + AsmMath.Apply(AsmMath.Transpose(r), p), cols.ApplyPoint(p));

        // Without rotation both layouts are the VERIFIED one: rotation 0..8, translation 9..11, scale 12.
        Assert.Equal(AsmMath.RowLayout(Vec3.UnitX, Vec3.UnitY, Vec3.UnitZ, t), AsmMath.ColumnLayout(Vec3.UnitX, Vec3.UnitY, Vec3.UnitZ, t));
        Assert.Equal(new double[] { 1, 0, 0, 0, 1, 0, 0, 0, 1, 0.1, 0.2, 0.3, 1, 0, 0, 0 }, AsmMath.RowLayout(Vec3.UnitX, Vec3.UnitY, Vec3.UnitZ, t));
    }

    [Fact]
    public void Relative_moves_translate_and_rotate_about_the_origin_or_a_point()
    {
        var r0 = AsmMath.Identity;
        var t0 = new Vec3(1, 0, 0);
        var (r1, t1) = AsmMath.Move(r0, t0, new Vec3(0, 2, 0), null, null, absolute: false);
        Assert.Equal(r0, r1);
        Near(new Vec3(1, 2, 0), t1);

        // About the component origin (default): the origin stays, the axes turn.
        var rz = AsmMath.Rotation(Vec3.UnitZ, Math.PI / 2);
        var (r2, t2) = AsmMath.Move(r0, t0, null, rz, null, absolute: false);
        Near(t0, t2);
        Near(Vec3.UnitY, AsmMath.Axes(r2).X);

        // About the assembly origin: the component origin swings from +x to +y, then the translation is added.
        var (_, t3) = AsmMath.Move(r0, t0, new Vec3(0, 0, 5), rz, Vec3.Zero, absolute: false);
        Near(new Vec3(0, 1, 5), t3);

        // Rotations compose: a second 90° turn gives 180°.
        var (r4, _) = AsmMath.Move(r2, t2, null, rz, null, absolute: false);
        Assert.Equal(Math.PI, AsmMath.AngleOf(r4), 9);
    }

    [Fact]
    public void Absolute_moves_replace_only_what_is_given()
    {
        var r0 = AsmMath.Rotation(Vec3.UnitX, 0.5);
        var t0 = new Vec3(1, 2, 3);
        var (r1, t1) = AsmMath.Move(r0, t0, new Vec3(0, 0, 0), null, null, absolute: true);
        Assert.Equal(r0, r1);
        Near(Vec3.Zero, t1);
        var rz = AsmMath.Rotation(Vec3.UnitZ, 1);
        var (r2, t2) = AsmMath.Move(r0, t0, null, rz, null, absolute: true);
        Assert.Equal(rz, r2);
        Near(t0, t2);
    }

    [Fact]
    public void Relative_placement_is_independent_of_a_common_motion()
    {
        var ra = AsmMath.Rotation(Vec3.UnitY, 0.3);
        var rb = AsmMath.Rotation(Vec3.UnitZ, 1.1);
        var ta = new Vec3(1, 2, 3);
        var tb = new Vec3(-4, 5, 0.5);
        var (rel, trel) = AsmMath.Relative(ra, ta, rb, tb);
        // Move both by the same rigid motion: the relative placement stays.
        var m = AsmMath.Rotation(new Vec3(1, 1, 0), 0.7);
        var d = new Vec3(0.2, -0.1, 9);
        var (ra2, ta2) = AsmMath.Move(ra, ta, d, m, Vec3.Zero, absolute: false);
        var (rb2, tb2) = AsmMath.Move(rb, tb, d, m, Vec3.Zero, absolute: false);
        var (rel2, trel2) = AsmMath.Relative(ra2, ta2, rb2, tb2);
        Assert.True(AsmMath.MaxDiff(rel, rel2) < 1e-12);
        Near(trel, trel2, 1e-12);
        var (same, zero) = AsmMath.Relative(ra, ta, ra, ta);
        Assert.True(AsmMath.IsIdentity(same, 1e-12));
        Near(Vec3.Zero, zero);
    }

    [Fact]
    public void Transform_changes_and_interference_filters()
    {
        double[] a = [1, 0, 0, 0, 1, 0, 0, 0, 1, 0.1, 0, 0, 1, 0, 0, 0];
        double[] b = (double[])a.Clone();
        Assert.False(AsmMath.Changed(a, b));
        b[10] += 1e-6;
        Assert.True(AsmMath.Changed(a, b));
        Assert.True(AsmMath.Changed(a, []));
        Assert.False(AsmMath.Changed([], []));

        Assert.True(AsmMath.Involves(["base-1", "lid-1"], ["LID-1"]));
        Assert.False(AsmMath.Involves(["base-1", "lid-1"], ["pin-1"]));
        Assert.True(AsmMath.Involves(["base-1", "lid-1"], ["base-1", "lid-1", "pin-1"]));
        Assert.False(AsmMath.Involves(["base-1", "pin-2"], ["base-1", "lid-1"]));

        // S190: a named component stands for its descendants ("<name>/" as a prefix), at any depth, and not for a longer name.
        Assert.True(AsmMath.Involves(["sub-1/part-1", "base-1"], ["SUB-1"]));
        Assert.True(AsmMath.Involves(["sub-1/inner-1/part-1", "base-1"], ["sub-1"]));
        Assert.False(AsmMath.Involves(["sub-10/part-1", "base-1"], ["sub-1"]));
        Assert.True(AsmMath.Involves(["sub-1/part-1", "base-1"], ["sub-1", "base-1"]));
        Assert.False(AsmMath.Involves(["sub-1/part-1", "base-1"], ["sub-1", "pin-1"]));
        Assert.False(AsmMath.Involves(["sub-1/part-1", "sub-1/part-2"], ["sub-1", "pin-1"])); // one name matched twice is not two
        Assert.True(AsmMath.Involves(["sub-1/part-1", "sub-1/part-2"], ["sub-1"]));
    }

    [Fact]
    public void A_tree_mark_reads_as_fixed_and_constrained()
    {
        // The node texts SOLIDWORKS 2023 shows (S77's probe): a mark, then the name, the configuration, the display state.
        Assert.Equal((true, "fully"), AsmMath.TreeMark("(f) a<1> (Default) <<Default>_Display State 1>"));
        Assert.Equal((false, "under"), AsmMath.TreeMark("(-) b<1> (Default) <<Default>_Display State 1>"));
        Assert.Equal((false, "fully"), AsmMath.TreeMark("b<1> (Default) <<Default>_Display State 1>"));
        Assert.Equal((false, "over"), AsmMath.TreeMark("(+) b<1> (Default)"));
        Assert.Equal((false, "no_solution"), AsmMath.TreeMark("(?) b<1> (Default)"));
        Assert.Null(AsmMath.TreeMark(""));
        Assert.Null(AsmMath.TreeMark(null));
    }

    [Fact]
    public void Moved_lists_a_top_level_component_that_moved_and_a_nested_one_that_moved_in_its_parent()
    {
        // S78 (a): full names; a child carried along by its subassembly is not listed besides it.
        static double[] At(double x, double y, double z) => [1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z, 1, 0, 0, 0];
        static double[] Turned(double x, double y, double z) => [0, 1, 0, -1, 0, 0, 0, 0, 1, x, y, z, 1, 0, 0, 0];
        var before = new Dictionary<string, (string?, double[])>
        {
            ["sub-1"] = (null, At(0, 0, 0.1)), ["sub-1/b-1"] = ("sub-1", At(0.04, 0, 0.1)), ["sub-1/a-1"] = ("sub-1", At(0, 0, 0.1)),
            ["b-1"] = (null, At(0.04, 0, 0.1)), ["c-1"] = (null, At(0, 0.03, 0)),
            ["sub-2"] = (null, At(0, 0, 0)), ["sub-2/b-1"] = ("sub-2", At(0.01, 0, 0)),
        };
        // sub-1 stays and its b-1 moves in it, the top-level b-1 with it; sub-2 turns and carries its b-1 along.
        (string, string?, double[])[] after =
        [
            ("sub-1", null, At(0, 0, 0.1)), ("sub-1/b-1", "sub-1", At(0.04, 0.03, 0.1)), ("sub-1/a-1", "sub-1", At(0, 0, 0.1)),
            ("b-1", null, At(0.04, 0.03, 0.1)), ("c-1", null, At(0, 0.03, 0)),
            ("sub-2", null, Turned(0, 0, 0)), ("sub-2/b-1", "sub-2", Turned(0, 0.01, 0)), ("new-1", null, At(1, 1, 1)),
        ];
        Assert.Equal(["sub-1/b-1", "b-1", "sub-2"], AsmMath.Moved(before, after));
    }

    [Fact]
    public void A_component_moved_into_a_subassembly_is_found_by_its_file_and_place()
    {
        // S244: SOLIDWORKS numbers it anew and its ids end.
        static AsmMath.Placed P(string file, double x, string cfg = "Default") => new(file, cfg, [1, 0, 0, 0, 1, 0, 0, 0, 1, x, 0, 0, 1, 0, 0, 0]);
        static int[] Match(AsmMath.Placed[] was, AsmMath.Placed[] now) => AsmMath.MatchPlaced(was, now, 1e-6);
        Assert.Equal([1, 0], Match([P("a.sldprt", 0), P("a.sldprt", 1)], [P("a.sldprt", 1), P("A.SLDPRT", 0)]));
        Assert.Equal([0, -1], Match([P("a.sldprt", 0), P("a.sldprt", 0)], [P("a.sldprt", 0), P("b.sldprt", 0)])); // each taken once
        Assert.Equal([1, 0], Match([P("a.sldprt", 0), P("a.sldprt", 0, "Long")], [P("a.sldprt", 0, "Long"), P("a.sldprt", 0)]));
        Assert.Equal([1, 0], Match([P("a.sldprt", 0), P("a.sldprt", 5)], [P("a.sldprt", 5), P("a.sldprt", 0.2)])); // one moved
        Assert.Equal([0], Match([P("Part1^asm.sldprt", 0)], [P("Copy of Part1^sub.SLDPRT", 0)]));
        Assert.Equal([-1], Match([P("Part1.sldprt", 0)], [P("Copy of Part1.sldprt", 0)])); // two files, not virtual
        Assert.Equal([-1], Match([P("X^asm.sldprt", 0)], [P("Copy of X^asm.sldasm", 0)]));
    }

    [Fact]
    public void A_renamed_virtual_part_keeps_its_quantity()
    {
        // S244.
        var before = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { ["a.sldprt"] = 2, ["pin^asm.SLDPRT"] = 1, ["big pin^asm.SLDPRT"] = 3 };
        Assert.Empty(AsmMath.QuantityChanges(before, new Dictionary<string, int>
            { ["a.sldprt"] = 2, ["Copy of pin^sub.SLDPRT"] = 1, ["Copy of big pin^sub.SLDPRT"] = 2, ["big pin^asm.SLDPRT"] = 1 }));
        Assert.Equal(["a.sldprt 2 → 1", "pin^asm.SLDPRT 1 → 0", "b.sldprt 0 → 1"], AsmMath.QuantityChanges(before,
            new Dictionary<string, int> { ["a.sldprt"] = 1, ["b.sldprt"] = 1, ["Copy of big pin^sub.SLDPRT"] = 3 }));
    }

    [Fact]
    public void A_mate_made_anew_by_a_move_is_found_by_what_it_is()
    {
        // S325: SOLIDWORKS gives it another name.
        static AsmMath.MateSeen M(string name, int kind, double? value, params (string, string)[] on) => new(name, null, "Mate", kind, value, false, on, 0, false);
        static string Now(string n) => AsmMath.Renamed(n, [("p-1", "sub-1/p-1"), ("p-10", "sub-1/p-2")]);
        AsmMath.MateSeen[] was =
        [
            M("Coincident1", 0, null, ("p-1", "x"), ("b-1", "x")), M("Coincident2", 0, null, ("p-1", "z"), ("b-1", "z")),
            M("Distance1", 5, 40, ("p-10/c-1", "y"), ("", "y")), M("Distance2", 5, 70, ("p-10/c-1", "y"), ("", "y")),
        ];
        AsmMath.MateSeen[] now =
        [
            M("Distance4", 5, 70, ("", "y"), ("sub-1/p-2/c-1", "y")), M("Distance3", 5, 40, ("", "y"), ("sub-1/p-2/c-1", "y")),
            M("Coincident4", 0, null, ("b-1", "z"), ("sub-1/p-1", "z")), M("Coincident3", 0, null, ("b-1", "x"), ("sub-1/p-1", "x")),
        ];
        Assert.Equal([3, 2, 1, 0], AsmMath.MatchMates(was, now, Now));
        Assert.Equal([3, 2, -1, 0], AsmMath.MatchMates(was, [now[0], M("Lock1", 16, null), now[2], now[3]], Now)); // the other distance went
        // One that stands elsewhere, or reads another value, is still that mate.
        Assert.Equal([1, 0], AsmMath.MatchMates([was[0], was[2]],
            [M("Distance3", 5, 41, ("", "q")), M("Coincident3", 0, null, ("sub-1/p-1", "q"), ("b-1", "q"))], Now));
        Assert.Equal(["sub-1/p-1", "sub-1/p-1/c-1", "sub-1/p-2", "p-11", ""], new[] { "p-1", "P-1/c-1", "p-10", "p-11", "" }.Select(Now));
    }

    [Fact]
    public void An_over_defined_hint_tells_an_existing_conflict_from_one_with_the_new_mate()
    {
        // S196.
        static AsmMath.BrokenMate B(string name, bool touches, bool? still) => new(name, ["M-1", "F-1"], touches, still);
        static string Hint(IReadOnlyList<AsmMath.BrokenMate> broke, bool anyFree = true, string[]? before = null, string[]? holding = null, bool flexible = false) =>
            AsmMath.OverDefinedHint(anyFree, broke, before ?? [], [("X-1", holding ?? [])], flexible ? [("sub-1/X-1", "sub-1")] : []);
        const string likely = "A conflict among existing mates is likely";

        // Two that stay in error without the new mate, one that held X and holds again.
        string h = Hint([B("C1", false, true), B("C2", false, true), B("D1", true, false)]);
        Assert.StartsWith("3 other mate(s) went into error with it: 'C1' (M-1, F-1), 'C2' (M-1, F-1), 'D1' (M-1, F-1). " + likely, h, StringComparison.Ordinal);
        Assert.Contains("('C1', 'C2' stay in error without the new mate)", h, StringComparison.Ordinal);
        // The new mate kept: known only by what the mates hold.
        Assert.Contains(likely + " (none of them holds a component the new mate could move)", Hint([B("C1", false, null)]), StringComparison.Ordinal);
        Assert.DoesNotContain(likely, Hint([B("C1", true, null)]), StringComparison.Ordinal);
        // All hold again: the new mate is the conflict, though none holds its component.
        h = Hint([B("C1", false, false), B("C2", true, false)]);
        Assert.Contains("They hold again without the new mate", h, StringComparison.Ordinal);
        Assert.DoesNotContain(likely, h, StringComparison.Ordinal);
        // In error before the call: apart from what it put in error.
        h = Hint([], before: ["C1", "C2"]);
        Assert.Contains("'C1', 'C2' were in error before this call", h, StringComparison.Ordinal);
        Assert.DoesNotContain("went into error", h, StringComparison.Ordinal);
        // No other mate in error: what holds the component, and a flexible subassembly around it.
        h = Hint([], holding: ["C3", "C4"], flexible: true);
        Assert.Contains("Mates already hold 'X-1' (C3, C4)", h, StringComparison.Ordinal);
        Assert.Contains("inside the flexible subassembly 'sub-1'", h, StringComparison.Ordinal);
        Assert.DoesNotContain("both sides are fixed", h, StringComparison.Ordinal);
        Assert.StartsWith("Nothing can move to satisfy it: both sides are fixed.", Hint([], anyFree: false), StringComparison.Ordinal);
        // Ten are named, the rest counted.
        Assert.Contains("'C10' (M-1, F-1) and 2 more", Hint([.. Enumerable.Range(1, 12).Select(i => B($"C{i}", false, true))]), StringComparison.Ordinal);
    }

    [Fact]
    public void How_far_a_component_moved_is_its_box_s_farthest_corner_without_what_its_parent_carried()
    {
        // S183.
        static double[] At(double x, double y, double z) => [1, 0, 0, 0, 1, 0, 0, 0, 1, x, y, z, 1, 0, 0, 0];
        double[] box = [0, 0, 0, 0.1, 0.02, 0.02];
        Assert.Equal(0.006, AsmMath.Shift(At(0, 0, 0), At(0, 0, 0.006), null, null, box), 12);
        // Turned half about its own origin's x axis: the origin stays, the far corner goes across.
        double[] turned = [1, 0, 0, 0, -1, 0, 0, 0, -1, 0, 0, 0, 1, 0, 0, 0];
        Assert.Equal(2 * Math.Sqrt(0.02 * 0.02 * 2), AsmMath.Shift(At(0, 0, 0), turned, null, null, box), 12);
        Assert.Equal(180, AsmMath.TurnedDeg(At(0, 0, 0), turned), 3);
        // Carried by its parent alone: none; moved in it besides: that part alone.
        Assert.Equal(0, AsmMath.Shift(At(0, 0, 0.1), At(0, 0, 0.3), At(0, 0, 0), At(0, 0, 0.2), box), 12);
        Assert.Equal(0.005, AsmMath.Shift(At(0, 0, 0.1), At(0, 0.005, 0.3), At(0, 0, 0), At(0, 0, 0.2), box), 12);
        // No box: its origin.
        Assert.Equal(0.006, AsmMath.Shift(At(0, 0, 0), At(0, 0, 0.006), null, null, []), 12);

        // A warning past 1 mm, or 1 % of a small one's size.
        Assert.True(AsmMath.Far(0.0011, [0, 0, 0, 1, 1, 1]));
        Assert.False(AsmMath.Far(0.0009, [0, 0, 0, 1, 1, 1]));
        Assert.True(AsmMath.Far(0.0002, [0, 0, 0, 0.01, 0.001, 0.001]));
        Assert.False(AsmMath.Far(0.0002, []));
    }

    [Fact]
    public void What_a_solve_moved_or_reshaped_is_told_with_the_first_five_named()
    {
        // S183.
        double[] a = [1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0], b = [.. a];
        b[11] = 0.006;
        string note = AsmMath.MovedNote("rebuild", [.. Enumerable.Range(1, 7).Select(i => ($"p-{i}", a, b))]);
        Assert.StartsWith("The rebuild moved 7 component(s): 'p-1' stands with its origin at [0, 0, 6] mm (was [0, 0, 0]); ", note, StringComparison.Ordinal);
        Assert.Contains("'p-5'", note, StringComparison.Ordinal);
        Assert.DoesNotContain("'p-6'", note, StringComparison.Ordinal);
        Assert.Contains("; and 2 more.", note, StringComparison.Ordinal);
        Assert.StartsWith("The mate moved 1 component(s) the call did not name: ", AsmMath.MovedNote("mate", [("p-1", a, b)]), StringComparison.Ordinal);

        AsmMath.Shape s = new(1e-6, [0, 0, 0, 0.01, 0.01, 0.01]), longer = new(2e-6, [0, 0, 0, 0.01, 0.01, 0.02]), aside = new(1e-6, [0, 0.005, 0, 0.01, 0.015, 0.01]);
        Assert.False(AsmMath.Reshaped(s, s with { Volume = 1e-6 * (1 + 1e-8) }));
        Assert.True(AsmMath.Reshaped(s, s with { Volume = 1.001e-6 }));
        Assert.False(AsmMath.FarShape(s, s with { Volume = 1.001e-6 }));
        Assert.True(AsmMath.FarShape(s, longer) && AsmMath.FarShape(s, aside));
        Assert.Contains("'c-1' 1000 → 2000 mm³.", AsmMath.ReshapedNote("mate", [("c-1", s, longer)]), StringComparison.Ordinal);
        Assert.Contains("'c-1' 1000 mm³ as before, its box in the part [0, 5, 0]..[10, 15, 10] mm (was [0, 0, 0]..[10, 10, 10]).",
            AsmMath.ReshapedNote("mate", [("c-1", s, aside)]), StringComparison.Ordinal);
    }

    [Fact]
    public void Where_a_component_stands_is_told_beside_where_it_was()
    {
        double[] at0 = [1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0.06, 0.045, 1, 0, 0, 0];
        double[] at1 = [1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0.06, 0.061, 1, 0, 0, 0];
        double[] turned = [0, 1, 0, -1, 0, 0, 0, 0, 1, 0, 0.06, 0.045, 1, 0, 0, 0];
        Assert.Equal("its origin at [0, 60, 61] mm (was [0, 60, 45])", AsmMath.StandsAt(at0, at1));
        Assert.Equal("its origin at [0, 60, 45] mm as before, turned 90°", AsmMath.StandsAt(at0, turned));
        Assert.Equal("its placement cannot be read", AsmMath.StandsAt(at0, []));
        // The tolerance of a reading after a solve: 0.0005 mm is not a move at 1e-6 m, and is at the default.
        double[] near = [.. at0]; near[11] += 5e-7;
        Assert.True(AsmMath.Changed(at0, near));
        Assert.False(AsmMath.Changed(at0, near, 1e-6));
    }

    [Fact]
    public void Distances_and_angles()
    {
        Assert.Equal(-2, AsmMath.PointToPlane(new Vec3(0, 1, 0), Vec3.UnitY, new Vec3(5, -1, 7)), 12);
        Assert.Equal(5, AsmMath.PointToLine(Vec3.Zero, Vec3.UnitY, new Vec3(3, 100, 4)), 12);
        Assert.Equal(0, AsmMath.LineAngle(Vec3.UnitY, -Vec3.UnitY), 12);
        Assert.Equal(Math.PI, AsmMath.Angle(Vec3.UnitY, -Vec3.UnitY), 12);
        Assert.Equal(Math.PI / 4, AsmMath.LineAngle(new Vec3(1, 1, 0), Vec3.UnitX), 12);
    }

    [Fact]
    public void Two_axes_are_parallel_perpendicular_or_skew_with_their_distance()
    {
        // S145: anti-parallel axes are parallel; their distance is that of one point from the other line.
        var par = AsmMath.LineToLine(new Vec3(-0.02, 0, 0), Vec3.UnitY, new Vec3(0.02, 5, 0), -Vec3.UnitY * 3);
        Assert.True(par.Parallel);
        Assert.False(par.Perpendicular);
        Assert.Equal(0.04, par.Distance, 12);
        // Coaxial: distance 0.
        Assert.Equal(0, AsmMath.LineToLine(Vec3.Zero, Vec3.UnitZ, new Vec3(0, 0, 7), Vec3.UnitZ).Distance, 12);
        // Skew and perpendicular: the common perpendicular's length.
        var skew = AsmMath.LineToLine(Vec3.Zero, Vec3.UnitY, new Vec3(0.1, 0, 0), Vec3.UnitZ);
        Assert.False(skew.Parallel);
        Assert.True(skew.Perpendicular);
        Assert.Equal(0.1, skew.Distance, 12);
        // 1e-5 rad apart is not parallel at the default tolerance, 1e-7 rad is.
        Assert.False(AsmMath.LineToLine(Vec3.Zero, Vec3.UnitY, Vec3.UnitX, new Vec3(1e-5, 1, 0)).Parallel);
        Assert.True(AsmMath.LineToLine(Vec3.Zero, Vec3.UnitY, Vec3.UnitX, new Vec3(1e-7, 1, 0)).Parallel);
    }
}

/// <summary>S255: the mates by component, and the point a plane or axis mate entity may give.</summary>
public class AssemblyMateCountTests
{
    [Fact]
    public void A_mate_to_a_child_counts_apart_for_every_subassembly_above_it()
    {
        var c = AsmMateCounts.Of([
            ["sub-1/inner-1/pin-1", "plate-1"], // two levels down
            ["sub-10/pin-1", "plate-1"],        // another subassembly whose name begins the same
            ["sub-1/a-1", "sub-1/b-1"],         // both inside: once
            ["sub-1", "sub-1/a-1"],             // names it: in its direct count alone
            [],
        ]);
        Assert.Equal(1, c.Direct["sub-1"]);
        Assert.Equal(2, c.ToChildren["sub-1"]);
        Assert.Equal(1, c.ToChildren["sub-1/inner-1"]);
        Assert.Equal(1, c.ToChildren["sub-10"]);
        Assert.Equal(2, c.Direct["plate-1"]);
        Assert.False(c.ToChildren.ContainsKey("plate-1"));
        Assert.Equal(2, c.Direct["sub-1/a-1"]);
    }

    [Fact]
    public void A_point_is_a_planes_or_an_axis_only_when_it_lies_on_it()
    {
        var plane = new AsmGeo('p', new Vec3(0, 0.01, 0), Vec3.UnitY, 0, "plane");
        Assert.True(plane.Holds(new Vec3(5, 0.01, -3)));
        Assert.False(plane.Holds(new Vec3(0, 0.011, 0)));
        var axis = new AsmGeo('l', Vec3.Zero, Vec3.UnitX, 0, "axis");
        Assert.True(axis.Holds(new Vec3(7, 0, 0)));
        Assert.False(axis.Holds(new Vec3(7, 0.001, 0)));
        Assert.False(AsmGeo.Other("sketch").Holds(Vec3.Zero));
    }
}

/// <summary>Tier B of asm_mate_add (AsmMateIntent): solved geometry against the mate's intent, in meters.</summary>
public class AssemblyMateIntentTests
{
    private static AsmGeo Plane(Vec3 p, Vec3 n) => new('p', p, n.Normalized(), 0, "plane");
    private static AsmGeo Cyl(Vec3 p, Vec3 d, double r) => new('a', p, d.Normalized(), r, "cylinder");
    private static AsmGeo Line(Vec3 p, Vec3 d) => new('l', p, d.Normalized(), 0, "line");
    private static AsmGeo Point(Vec3 p) => new('v', p, Vec3.Zero, 0, "point");

    private static (List<string> Problems, List<string> Checks) Run(string type, AsmGeo a, AsmGeo b, double d = 0, double ang = 0)
    {
        var checks = new List<string>();
        var problems = AsmMateIntent.Check(type, a, b, d, ang, checks);
        return (problems, checks);
    }

    [Fact]
    public void Coincident_planes_pass_and_report_gaps_and_tilts()
    {
        var (ok, checks) = Run("coincident", Plane(Vec3.Zero, Vec3.UnitY), Plane(new Vec3(0.05, 0, -0.02), -Vec3.UnitY));
        Assert.Empty(ok);
        Assert.Contains("planes coincide (0 mm apart)", checks);
        Assert.True(AsmMateIntent.Judged(checks));

        var (gap, _) = Run("coincident", Plane(Vec3.Zero, Vec3.UnitY), Plane(new Vec3(0, 0.001, 0), Vec3.UnitY));
        Assert.Contains(gap, p => p.Contains("1 mm apart"));

        var (tilt, _) = Run("coincident", Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, new Vec3(0, 1, 0.01)));
        Assert.Contains(tilt, p => p.Contains("° apart"));

        var (onPlane, _) = Run("coincident", Point(new Vec3(3, 0, 4)), Plane(Vec3.Zero, Vec3.UnitY));
        Assert.Empty(onPlane);
    }

    [Fact]
    public void A_distance_mate_s_side_is_the_signed_offset_and_a_crossing_is_warned()
    {
        // S50: b the assembly's right plane (normal +x); a component's right plane inserted at x +75, solved at -75 or +75.
        var b = Plane(Vec3.Zero, Vec3.UnitX);
        var a0 = Plane(new Vec3(0.075, 0, 0), Vec3.UnitX);
        var crossed = AsmMateIntent.Side(a0, b, Plane(new Vec3(-0.075, 0.01, 0), Vec3.UnitX), b, "a", "b")!.Value;
        Assert.Equal("a at -75 mm along the normal of b [1, 0, 0]", crossed.Line);
        Assert.Contains("other side", crossed.Warning);
        Assert.Contains("If it should stay on the side it was on", crossed.Warning);
        // S83: with flip asked, the crossing is what was asked, and said so; not worded as a fault.
        var flipped = AsmMateIntent.Side(a0, b, Plane(new Vec3(-0.075, 0.01, 0), Vec3.UnitX), b, "a", "b", flip: true)!.Value;
        Assert.Contains("other side of b from where it was before the mate, as flip asks: 75 mm along its normal before, -75 mm after.", flipped.Warning);
        Assert.DoesNotContain("If it should stay", flipped.Warning);
        var stayed = AsmMateIntent.Side(a0, b, Plane(new Vec3(0.075, 0, 0.02), -Vec3.UnitX), b, "a", "b")!.Value;
        Assert.Equal("a at 75 mm along the normal of b [1, 0, 0]", stayed.Line);
        Assert.Null(stayed.Warning);
        // Inserted on b (0 mm): no side to keep, nothing warned.
        Assert.Null(AsmMateIntent.Side(Plane(Vec3.Zero, Vec3.UnitX), b, Plane(new Vec3(-0.075, 0, 0), Vec3.UnitX), b, "a", "b")!.Value.Warning);
        // A plane and a point the other way round: the point's offset along the plane's normal.
        Assert.Equal("b at -5 mm along the normal of a [0, 1, 0]",
            AsmMateIntent.Side(Plane(Vec3.Zero, Vec3.UnitY), Point(new Vec3(0, -0.005, 0)), Plane(Vec3.Zero, Vec3.UnitY), Point(new Vec3(0, -0.005, 0)), "a", "b")!.Value.Line);
        // Two axes: no plane, no side.
        Assert.Null(AsmMateIntent.Side(Line(Vec3.Zero, Vec3.UnitX), Line(Vec3.UnitY, Vec3.UnitX), Line(Vec3.Zero, Vec3.UnitX), Line(Vec3.UnitY, Vec3.UnitX), "a", "b"));
        Assert.True(crossed.Crossed);
        Assert.False(stayed.Crossed);
    }

    [Fact]
    public void A_distance_mate_of_0_names_the_side_it_takes_above_0()
    {
        // S324: at 0 the offset shows no side; it is read with the value just above 0.
        var b = Plane(Vec3.Zero, Vec3.UnitX);
        AsmGeo At(double x) => Plane(new Vec3(x, 0, 0), Vec3.UnitX);
        var kept = AsmMateIntent.SideAtZero(At(0.03), b, At(0.0001), b, "a", "b")!.Value;
        Assert.Equal("a at 0 mm from b; above 0 it goes to the + side of the normal [1, 0, 0], the side it was on", kept.Line);
        Assert.Null(kept.Warning);
        Assert.False(kept.Crossed);
        var crossed = AsmMateIntent.SideAtZero(At(0.03), b, At(-0.0001), b, "a", "b")!.Value;
        Assert.True(crossed.Crossed);
        Assert.Contains("other side of b: it was 30 mm along its normal before", crossed.Warning);
        Assert.Contains("as flip asks", AsmMateIntent.SideAtZero(At(0.03), b, At(-0.0001), b, "a", "b", flip: true)!.Value.Warning);
        // Already on b: no side to keep, the one it takes is told with the flip for the other.
        var on = AsmMateIntent.SideAtZero(b, b, At(-0.0001), b, "a", "b")!.Value;
        Assert.EndsWith("goes to the - side of the normal [1, 0, 0] (flip true: the other)", on.Line);
        Assert.Null(on.Warning);
        // Made at 0 because other mates hold it there: not read, and said so.
        Assert.Contains("could not be read", AsmMateIntent.SideAtZero(At(0.03), b, b, b, "a", "b")!.Value.Line);
        // Points: no plane, so no side is kept.
        Assert.Contains("joins no plane", AsmMateIntent.SideAtZero(Point(Vec3.UnitX), Point(Vec3.Zero), Point(Vec3.Zero), Point(Vec3.Zero), "a", "b")!.Value.Warning);
    }

    /// <summary>A front plane turned by <paramref name="deg"/> about +y: its normal (sin, 0, cos).</summary>
    private static AsmGeo Turned(double deg) =>
        Plane(Vec3.Zero, new Vec3(Math.Sin(deg * Math.PI / 180), 0, Math.Cos(deg * Math.PI / 180)));

    [Fact]
    public void A_reference_plane_s_normal_is_its_frame_s_own_not_the_turn_of_its_corners()
    {
        // S327: the top plane's displayed corners turn about -Y; its frame's normal is +Y.
        Vec3[] top = [new(-1, 0, -1), new(1, 0, -1), new(1, 0, 1), new(-1, 0, 1)];
        Assert.Equal(new Vec3(0, -1, 0), AsmMath.PlaneNormal(top, null));
        Assert.Equal(new Vec3(0, 1, 0), AsmMath.PlaneNormal(top, new Vec3(0, 1, 0)));
        Assert.Equal(new Vec3(0, -1, 0), AsmMath.PlaneNormal(top, new Vec3(0, -1, 0)));
        Assert.Null(AsmMath.PlaneNormal([new(0, 0, 0), new(1, 0, 0), new(2, 0, 0)], new Vec3(0, 1, 0)));
        Assert.Null(AsmMath.PlaneNormal([], new Vec3(0, 1, 0)));
    }

    [Fact]
    public void An_angle_mate_s_sense_is_the_signed_angle_about_the_axis_it_had_and_a_turn_to_the_other_side_is_crossed()
    {
        // S191: a component's front turned +10° about y from the assembly's front, an angle mate of 30°: at +30° or 150°
        // it kept its sense, at -30° or 210° it went to the mirror side of b.
        var b = Plane(Vec3.Zero, Vec3.UnitZ);
        var a0 = Turned(10);
        foreach (double kept in new[] { 30.0, 150.0 })
        {
            var t = AsmMateIntent.Turn(a0, b, Turned(kept), b, "a", "b")!.Value;
            Assert.False(t.Crossed, t.Line);
            Assert.Null(t.Warning);
            Assert.Equal($"a at {kept}° from b about [0, 1, 0]", t.Line);
        }
        foreach (double other in new[] { -30.0, 210.0 })
        {
            var t = AsmMateIntent.Turn(a0, b, Turned(other), b, "a", "b")!.Value;
            Assert.True(t.Crossed, t.Line);
            Assert.Contains("turned a to the other side of b: 10° about [0, 1, 0] before", t.Warning);
            Assert.Contains("with flip left out", t.Warning);
        }
        // With flip given the crossing is what was asked, said so.
        Assert.Contains("as flip asks", AsmMateIntent.Turn(a0, b, Turned(-30), b, "a", "b", flip: true)!.Value.Warning);
        // Parallel before: no sense to keep; parallel now: no sense at all.
        Assert.False(AsmMateIntent.Turn(b, b, Turned(-30), b, "a", "b")!.Value.Crossed);
        Assert.Null(AsmMateIntent.Turn(a0, b, Turned(180), b, "a", "b"));
        // The axis turned more than 60° (no hinge): the sense is not judged.
        var tilted = Plane(Vec3.Zero, new Vec3(0, -0.5, Math.Sqrt(0.75)));
        Assert.False(AsmMateIntent.Turn(a0, b, tilted, b, "a", "b")!.Value.Crossed);
    }

    [Fact]
    public void Concentric_needs_coinciding_axes()
    {
        var shaft = Cyl(new Vec3(0, 0.007, 0), -Vec3.UnitY, 0.005);
        var (ok, checks) = Run("concentric", Cyl(Vec3.Zero, Vec3.UnitY, 0.005), shaft);
        Assert.Empty(ok);
        Assert.Contains("axes coincide", checks);

        var (off, _) = Run("concentric", Cyl(Vec3.Zero, Vec3.UnitY, 0.005), Cyl(new Vec3(0.001, 0, 0), Vec3.UnitY, 0.005));
        Assert.Contains(off, p => p.Contains("parallel but 1 mm apart"));

        // Two planes can't be judged: reported as not checked, never as a failure.
        var (none, notChecked) = Run("concentric", Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, Vec3.UnitX));
        Assert.Empty(none);
        Assert.False(AsmMateIntent.Judged(notChecked));
    }

    [Fact]
    public void Distance_between_planes_is_measured()
    {
        var a = Plane(Vec3.Zero, Vec3.UnitX);
        var (ok, checks) = Run("distance", a, Plane(new Vec3(-0.01, 0.3, 0.2), -Vec3.UnitX), d: 0.01);
        Assert.Empty(ok);
        Assert.Contains("planes 10 mm apart", checks);
        var (bad, _) = Run("distance", a, Plane(new Vec3(0.009, 0, 0), Vec3.UnitX), d: 0.01);
        Assert.Contains(bad, p => p.Contains("9 mm apart, expected 10 mm"));
        var (pts, _) = Run("distance", Point(Vec3.Zero), Point(new Vec3(0.003, 0.004, 0)), d: 0.005);
        Assert.Empty(pts);
    }

    [Fact]
    public void Parallel_perpendicular_and_angle()
    {
        Assert.Empty(Run("parallel", Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.UnitX, -Vec3.UnitY)).Problems);
        Assert.NotEmpty(Run("parallel", Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, Vec3.UnitX)).Problems);
        Assert.Empty(Run("perpendicular", Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, Vec3.UnitX)).Problems);
        // A line is parallel to a plane when it is perpendicular to the plane's normal.
        Assert.Empty(Run("parallel", Plane(Vec3.Zero, Vec3.UnitY), Line(Vec3.Zero, Vec3.UnitZ)).Problems);
        Assert.NotEmpty(Run("parallel", Plane(Vec3.Zero, Vec3.UnitY), Line(Vec3.Zero, Vec3.UnitY)).Problems);

        var tilted = new Vec3(0, Math.Cos(Units.Rad(30)), Math.Sin(Units.Rad(30)));
        Assert.Empty(Run("angle", Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, tilted), ang: Units.Rad(30)).Problems);
        Assert.Empty(Run("angle", Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, -tilted), ang: Units.Rad(30)).Problems); // either sense
        Assert.Contains(Run("angle", Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, tilted), ang: Units.Rad(45)).Problems,
            p => p.Contains("expected 45°"));
    }

    [Fact]
    public void Tangent_cylinder_touches_the_plane()
    {
        var floor = Plane(Vec3.Zero, Vec3.UnitY);
        Assert.Empty(Run("tangent", floor, Cyl(new Vec3(0, 0.005, 0), Vec3.UnitX, 0.005)).Problems);
        Assert.Contains(Run("tangent", floor, Cyl(new Vec3(0, 0.006, 0), Vec3.UnitX, 0.005)).Problems, p => p.Contains("expected 5 mm"));
        Assert.Empty(Run("tangent", Cyl(Vec3.Zero, Vec3.UnitZ, 0.01), Cyl(new Vec3(0.015, 0, 0), Vec3.UnitZ, 0.005)).Problems);
    }

    [Fact]
    public void A_line_s_distance_from_a_plane_is_checked_and_has_a_side()
    {
        // S243: read "not checked" for an axis and a plane, whatever the mate had done.
        AsmGeo Axis(double x, Vec3 dir) => new('l', new Vec3(x, 0.3, 0.2), dir, 0, "axis");
        var plane = Plane(Vec3.Zero, Vec3.UnitX);
        var (ok, checks) = Run("distance", Axis(0.012, Vec3.UnitY), plane, d: 0.012);
        Assert.Empty(ok);
        Assert.Contains("line 12 mm from the plane", checks);
        Assert.Contains(Run("distance", plane, Axis(0.017, Vec3.UnitY), d: 0.012).Problems, p => p.Contains("17"));
        Assert.Contains(Run("distance", Axis(0.012, new Vec3(1, 1, 0).Normalized()), plane, d: 0.012).Problems, p => p.Contains("not parallel"));
        Assert.Contains(AsmMateIntent.Range("distance", Axis(0.017, Vec3.UnitY), plane, 0.005, 0.015, []), p => p.Contains("outside the limits"));
        Assert.True(AsmMateIntent.Side(Axis(0.03, Vec3.UnitY), plane, Axis(-0.012, Vec3.UnitY), plane, "a", "b")!.Value.Crossed);
        Assert.False(AsmMateIntent.Side(Axis(-0.03, Vec3.UnitY), plane, Axis(-0.012, Vec3.UnitY), plane, "a", "b")!.Value.Crossed);
        // Before the mate the line crossed the plane: it was on neither side.
        Assert.False(AsmMateIntent.Side(Axis(0.03, new Vec3(1, 1, 0).Normalized()), plane, Axis(-0.012, Vec3.UnitY), plane, "a", "b")!.Value.Crossed);
    }

    [Fact]
    public void Limit_mates_hold_the_distance_or_angle_between_their_limits()
    {
        var a = Plane(new Vec3(-0.02, 0, 0), Vec3.UnitX);
        var b = Plane(new Vec3(0.0, 0.3, 0), -Vec3.UnitX); // 20 mm from a
        var checks = new List<string>();
        Assert.Equal(0.02, AsmMateIntent.Measure("distance", a, b)!.Value, 12);
        Assert.Empty(AsmMateIntent.Range("distance", a, b, 0.01, 0.04, checks));
        Assert.Contains(checks, c => c.StartsWith("distance 20 mm, within the limits 10..40 mm", StringComparison.Ordinal));
        Assert.Contains(AsmMateIntent.Range("distance", a, b, 0.025, 0.04, []), p => p.Contains("outside the limits"));
        // Angles count either sense: 150° between planes is 30° the other way.
        var tilted = Plane(Vec3.Zero, new Vec3(Math.Cos(Units.Rad(150)), Math.Sin(Units.Rad(150)), 0));
        Assert.Empty(AsmMateIntent.Range("angle", a, tilted, Units.Rad(20), Units.Rad(40), []));
        // Planes that aren't parallel have no distance: not checked, not failed.
        var skew = new List<string>();
        Assert.Empty(AsmMateIntent.Range("distance", a, tilted, 0, 1, skew));
        Assert.Contains(skew, c => c.Contains("not checked", StringComparison.Ordinal));
    }

    [Fact]
    public void Symmetric_planes_are_aligned_when_the_mirror_image_of_one_faces_as_the_other()
    {
        // S254.
        var mirror = Plane(Vec3.Zero, Vec3.UnitX);
        Assert.True(AsmMateIntent.SymmetricAligned(Plane(new Vec3(-0.02, 0, 0), Vec3.UnitX), Plane(new Vec3(0.03, 0, 0), -Vec3.UnitX), mirror));
        Assert.False(AsmMateIntent.SymmetricAligned(Plane(new Vec3(-0.02, 0, 0), Vec3.UnitX), Plane(new Vec3(0.03, 0, 0), Vec3.UnitX), mirror));
        Assert.True(AsmMateIntent.SymmetricAligned(Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, Vec3.UnitY), mirror));
    }

    [Fact]
    public void The_face_at_the_same_place_is_the_same_surface_facing_the_same_way()
    {
        // S259: a bore r 3 along y at x = 20, the point on its wall at x = 23.
        var at = new Vec3(0.023, 0.005, 0);
        var bore = new FaceAt("cylinder", at, -Vec3.UnitX, new Vec3(0.02, 0, 0), Vec3.UnitY);
        Assert.True(bore.SamePlace(bore with { Origin = new Vec3(0.02, 0.01, 0) }));
        var drilled = bore with { Axis = -Vec3.UnitY };
        Assert.True(bore.SamePlace(drilled) && bore.Turned(drilled) && !bore.Turned(bore));
        Assert.False(bore.SamePlace(bore with { Out = Vec3.UnitX }));                      // a shaft
        Assert.False(bore.SamePlace(bore with { Origin = new Vec3(0.019, 0, 0) }));        // r 4 through the same point
        Assert.False(bore.SamePlace(bore with { Axis = Vec3.UnitZ }));
        Assert.False(bore.SamePlace(bore with { Kind = "cone" }));

        var flat = new FaceAt("plane", at, Vec3.UnitY, null, null);
        Assert.True(flat.SamePlace(flat) && !flat.Turned(flat));
        Assert.False(flat.SamePlace(flat with { Out = -Vec3.UnitY }));
        Assert.False(flat.SamePlace(flat with { At = new Vec3(0.023, 0.006, 0) }));
        Assert.False((flat with { Out = Vec3.Zero }).SamePlace(flat with { Out = Vec3.Zero })); // a normal that was not read
    }

    [Fact]
    public void Symmetric_mate_needs_mirror_images_in_the_plane()
    {
        var mirror = Plane(Vec3.Zero, Vec3.UnitX);
        var checks = new List<string>();
        Assert.Empty(AsmMateIntent.Symmetric(Plane(new Vec3(-0.02, 0, 0), Vec3.UnitX), Plane(new Vec3(0.02, 0.1, 0), -Vec3.UnitX), mirror, checks));
        Assert.Contains("the planes are mirror images in the symmetry plane", checks);
        Assert.Contains(AsmMateIntent.Symmetric(Plane(new Vec3(-0.02, 0, 0), Vec3.UnitX), Plane(new Vec3(0.03, 0, 0), Vec3.UnitX), mirror, []),
            p => p.Contains("mm off the second", StringComparison.Ordinal));
        Assert.Empty(AsmMateIntent.Symmetric(Cyl(new Vec3(-0.05, 0, 0), Vec3.UnitY, 0.005), Cyl(new Vec3(0.05, 0.2, 0), -Vec3.UnitY, 0.005), mirror, []));
        Assert.NotEmpty(AsmMateIntent.Symmetric(Point(new Vec3(-0.01, 0, 0)), Point(new Vec3(0.011, 0, 0)), mirror, []));
    }

    [Fact]
    public void Width_mate_centres_the_tab_between_the_width_faces()
    {
        var w1 = Plane(Vec3.Zero, -Vec3.UnitX);
        var w2 = Plane(new Vec3(0.04, 0, 0), Vec3.UnitX);
        var checks = new List<string>();
        Assert.Empty(AsmMateIntent.Width(w1, w2, Plane(new Vec3(0.01, 0, 0), -Vec3.UnitX), Plane(new Vec3(0.03, 1, 1), Vec3.UnitX), checks));
        Assert.Contains("the tab is centred between the width faces", checks);
        Assert.Contains(AsmMateIntent.Width(w1, w2, Plane(new Vec3(0.012, 0, 0), -Vec3.UnitX), Plane(new Vec3(0.03, 0, 0), Vec3.UnitX), []),
            p => p.Contains("mid-plane", StringComparison.Ordinal));
        Assert.NotEmpty(AsmMateIntent.Width(w1, w2, Plane(Vec3.Zero, Vec3.UnitY), Plane(Vec3.Zero, Vec3.UnitY), []));
    }

    [Fact]
    public void A_subassembly_reads_stale_when_its_open_document_holds_other_components()
    {
        string[] doc = ["a-1", "b-1", "b-2"];
        // The same children (any case), dirty or not: no warning.
        Assert.Null(AsmMath.StaleSubassembly(["sub-1"], "sub.SLDASM", true, doc, [["sub-1/A-1", "sub-1/b-1", "sub-1/b-2"]]));
        // One added in the document, unsaved: named, with the way.
        string? w = AsmMath.StaleSubassembly(["sub-1", "sub-2"], "sub.SLDASM", true, doc,
            [["sub-1/a-1", "sub-1/b-1"], ["sub-2/a-1", "sub-2/b-1", "sub-2/b-2"]]);
        Assert.NotNull(w);
        Assert.Contains("sub-1, sub-2", w, StringComparison.Ordinal);
        Assert.Contains("with unsaved changes", w, StringComparison.Ordinal);
        Assert.Contains("holds 3 component(s), this assembly reads 2 (not read: b-2)", w, StringComparison.Ordinal);
        Assert.Contains("doc_save it, then doc_rebuild {force:true}", w, StringComparison.Ordinal);
        // S233: that way did not clear it in two sessions; in one of them closing and reopening the parent did.
        Assert.Contains("If it still reads stale, doc_close {save:true} this assembly and doc_open it again.", w, StringComparison.Ordinal);
        // One replaced, the count kept: still named.
        string? r = AsmMath.StaleSubassembly(["sub-1"], "sub.SLDASM", false, doc, [["sub-1/a-1", "sub-1/b-1", "sub-1/c-1"]]);
        Assert.NotNull(r);
        Assert.Contains("(not read: b-2) (no longer in it: c-1)", r, StringComparison.Ordinal);
        Assert.DoesNotContain("unsaved", r, StringComparison.Ordinal);
    }

    [Fact]
    public void Interference_says_what_waited_for_a_rebuild_and_whether_it_was_rebuilt()
    {
        // S209: rebuilt, the check line names what waited and says the pairs are the rebuilt geometry's.
        string ok = AsmMath.Rebuilt(["top", "a.SLDPRT"], forced: false, asmLeftUnsaved: true);
        Assert.Contains("rebuilt first, as top, a.SLDPRT waited", ok, StringComparison.Ordinal);
        Assert.Contains("left the assembly unsaved", ok, StringComparison.Ordinal);
        string forced = AsmMath.Rebuilt([.. Enumerable.Range(1, 7).Select(i => $"p{i}")], forced: true, asmLeftUnsaved: false);
        Assert.Contains("rebuilt first (forced), as p1, p2, p3, p4, p5 and 2 more waited", forced, StringComparison.Ordinal);
        Assert.DoesNotContain("unsaved", forced, StringComparison.Ordinal);
        // Not the server's: a warning that names the assembly, what waits, and the way.
        string w = AsmMath.NotRebuilt("top.SLDASM", ["top.SLDASM"], "it is not this server's document", mayChange: false);
        Assert.Contains("Not rebuilt, as it is not this server's document: top.SLDASM wait", w, StringComparison.Ordinal);
        Assert.Contains("may be those of the geometry before it", w, StringComparison.Ordinal);
        Assert.Contains("rebuild 'top.SLDASM'", w, StringComparison.Ordinal);
    }

    [Fact]
    public void A_pending_rebuild_names_what_waits_and_the_rebuild_that_clears_it()
    {
        // S180: nothing else waits; components wait with it; a base part outside the assembly waits, which its rebuild does not reach.
        Assert.Equal("the model needs a rebuild (doc_rebuild)", AsmMath.WaitsForRebuild("the model", [], []));
        Assert.Equal("the model needs a rebuild (doc_rebuild); waiting with it: a.SLDPRT, b.SLDPRT",
            AsmMath.WaitsForRebuild("the model", ["a.SLDPRT", "b.SLDPRT"], []));
        string one = AsmMath.WaitsForRebuild("the model", ["b.SLDPRT"], ["base.SLDPRT"]);
        Assert.Contains("base.SLDPRT, referenced by it but no component of it, waits for one", one, StringComparison.Ordinal);
        Assert.Contains("doc_rebuild {doc:\"base.SLDPRT\"} first, then this one", one, StringComparison.Ordinal);
        Assert.Contains("wait for one. doc_rebuild {doc:\"x\"} and the others first", AsmMath.WaitsForRebuild("the model", [], ["x", "y"]), StringComparison.Ordinal);
    }

    [Fact]
    public void A_listing_before_a_rebuild_says_constrained_may_be_that_of_before()
    {
        // S219 (b): asm_component_list right after an open that needs a rebuild read "fully" for components whose mates
        // had lost their other side; the warning names what waits and the way.
        string w = AsmMath.ConstrainedBeforeRebuild("top.SLDASM", ["top.SLDASM", "sub.SLDASM"], mayChange: false);
        Assert.Contains("constrained was read before a rebuild (top.SLDASM, sub.SLDASM wait for one)", w, StringComparison.Ordinal);
        Assert.Contains("doc_rebuild 'top.SLDASM'", w, StringComparison.Ordinal);
        Assert.Contains("Ctrl+Q", w, StringComparison.Ordinal);
    }

    [Fact]
    public void The_user_is_asked_to_rebuild_only_a_document_the_server_may_not_change()
    {
        // S301: "the user's: ask them to rebuild it, Ctrl+Q" was said of an assembly the server owns.
        string owned = AsmMath.ConstrainedBeforeRebuild("top.SLDASM", ["top.SLDASM"], mayChange: true);
        Assert.Contains("doc_rebuild 'top.SLDASM' and list again", owned, StringComparison.Ordinal);
        Assert.DoesNotContain("user", owned, StringComparison.Ordinal);
        Assert.DoesNotContain("Ctrl+Q", owned, StringComparison.Ordinal);
        Assert.Contains("(the user's: ask them to rebuild it, Ctrl+Q)", AsmMath.ConstrainedBeforeRebuild("top.SLDASM", ["top.SLDASM"], mayChange: false), StringComparison.Ordinal);
        // The same clause in asm_interference's: an owned assembly is left alone for an open sketch.
        string sketch = AsmMath.NotRebuilt("top.SLDASM", ["top.SLDASM"], "its sketch 'Sketch1' is open", mayChange: true);
        Assert.Contains("doc_rebuild {force:true} 'top.SLDASM'", sketch, StringComparison.Ordinal);
        Assert.DoesNotContain("user", sketch, StringComparison.Ordinal);
        Assert.DoesNotContain("Ctrl+Q", sketch, StringComparison.Ordinal);
        string theirs = AsmMath.NotRebuilt("top.SLDASM", ["top.SLDASM"], "it is not this server's document", mayChange: false);
        Assert.Contains("Ask the user to rebuild 'top.SLDASM' (Ctrl+Q)", theirs, StringComparison.Ordinal);
        Assert.DoesNotContain("doc_rebuild", theirs, StringComparison.Ordinal);
    }

    [Fact]
    public void Interference_with_several_names_says_among_and_counts_apart_the_pairs_with_one_name()
    {
        // S208: E and F named, each into G: none among them, two with one name only, said and counted per name.
        string[] among = ["E-1", "F-1"];
        Assert.False(AsmMath.Involves(["E-1", "G-1"], among));
        Assert.Equal(["E-1"], AsmMath.NamesHit(["G-1", "e-1"], among));
        Assert.Equal(["sub-1"], AsmMath.NamesHit(["sub-1/a-1", "C-1"], ["sub-1", "F-1"]));
        Assert.Empty(AsmMath.NamesHit(["G-1", "H-1"], among));
        string line = AsmMath.InterferenceLine(3, 3, false, among, 0, [["E-1"], ["F-1"]], []);
        Assert.Contains("SOLIDWORKS listed 3 pair(s): 3 overlapping; 0 of the 3 are among E-1, F-1; 2 more involve only one of them " +
                        "(E-1: 1, F-1: 1), given apart in withOthers", line, StringComparison.Ordinal);
        Assert.EndsWith("; none involves only one of them", AsmMath.InterferenceLine(1, 1, false, among, 1, [], []), StringComparison.Ordinal);
        // One name: as before.
        Assert.EndsWith("; 1 of the 3 involve E-1", AsmMath.InterferenceLine(3, 1, true, ["E-1"], 1, [], []), StringComparison.Ordinal);
    }

    [Fact]
    public void Interference_unfiltered_names_the_subassemblies_whose_inner_pairs_are_not_included()
    {
        // S210 (a): a subassembly with two components or more below it has pairs the parent's check does not include.
        string[] all = ["s-1", "s-1/a-1", "s-1/b-1", "t-1", "t-1/a-1", "u-1", "u-1/v-1", "u-1/v-1/a-1", "p-1"];
        Assert.Equal(["s-1", "u-1"], AsmMath.WithInnerPairs(["s-1", "t-1", "u-1"], all));
        string line = AsmMath.InterferenceLine(2, 2, false, null, 2, [], ["s-1", "u-1"]);
        Assert.Contains("; pairs inside each subassembly (s-1, u-1) are not included", line, StringComparison.Ordinal);
        Assert.Equal("SOLIDWORKS listed 2 pair(s): 2 overlapping", AsmMath.InterferenceLine(2, 2, false, null, 2, [], []));
    }

    [Fact]
    public void Interference_counts_the_pairs_marked_hidden_at_the_end_of_the_line_and_matches_a_pair_by_its_names_and_volume()
    {
        // S194: hidden pairs close the line, filtered or not; none, nothing said.
        const string tail = "; hidden: true on 3 (a body hidden in its part, or a component hidden in the assembly)";
        Assert.Equal("SOLIDWORKS listed 5 pair(s): 5 overlapping" + tail, AsmMath.InterferenceLine(5, 5, false, null, 5, [], [], 3));
        Assert.EndsWith("; 4 of the 5 involve E-1" + tail, AsmMath.InterferenceLine(5, 5, false, ["E-1"], 4, [], [], 3), StringComparison.Ordinal);
        Assert.EndsWith("; none involves only one of them" + tail, AsmMath.InterferenceLine(5, 5, false, ["E-1", "F-1"], 4, [], [], 3), StringComparison.Ordinal);
        Assert.DoesNotContain("hidden", AsmMath.InterferenceLine(5, 5, false, null, 5, [], [], 0), StringComparison.Ordinal);
        // The pair's key does not depend on the order or the case of the names; a volume is the same within 1e-6.
        Assert.Equal(AsmMath.PairKey(["B-1", "sub-1/a-1"]), AsmMath.PairKey(["SUB-1/A-1", "b-1"]));
        Assert.NotEqual(AsmMath.PairKey(["B-1", "C-1"]), AsmMath.PairKey(["B-1", "D-1"]));
        Assert.True(AsmMath.SameVolume(8e-6, 8e-6 * (1 + 1e-7)));
        Assert.False(AsmMath.SameVolume(10e-6, 8e-6));
        Assert.True(AsmMath.SameVolume(0, 0));
    }
}
