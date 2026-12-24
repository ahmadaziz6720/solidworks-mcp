using System.Globalization;
using SolidWorksMcp.Core.Geometry;

namespace SolidWorksMcp.Core.Services;

// Pure parts of the assembly area (no SolidWorks types): linked into the offline unit tests.

/// <summary>
/// Rotation matrices and placement math in plain doubles: 3×3 row-major matrices acting on column vectors (v' = R·v),
/// so R's columns are the images of the x, y and z axes. Nothing here touches COM.
/// </summary>
internal static class AsmMath
{
    public static readonly double[] Identity = [1, 0, 0, 0, 1, 0, 0, 0, 1];

    /// <summary>Right-hand rotation by <paramref name="angleRad"/> about <paramref name="axis"/> (Rodrigues).</summary>
    public static double[] Rotation(Vec3 axis, double angleRad)
    {
        var u = axis.Normalized();
        double c = Math.Cos(angleRad), s = Math.Sin(angleRad), k = 1 - c;
        return
        [
            c + u.X * u.X * k, u.X * u.Y * k - u.Z * s, u.X * u.Z * k + u.Y * s,
            u.Y * u.X * k + u.Z * s, c + u.Y * u.Y * k, u.Y * u.Z * k - u.X * s,
            u.Z * u.X * k - u.Y * s, u.Z * u.Y * k + u.X * s, c + u.Z * u.Z * k,
        ];
    }

    public static Vec3 Apply(double[] r, Vec3 v) =>
        new(r[0] * v.X + r[1] * v.Y + r[2] * v.Z, r[3] * v.X + r[4] * v.Y + r[5] * v.Z, r[6] * v.X + r[7] * v.Y + r[8] * v.Z);

    public static double[] Multiply(double[] a, double[] b)
    {
        var m = new double[9];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                m[3 * i + j] = a[3 * i] * b[j] + a[3 * i + 1] * b[3 + j] + a[3 * i + 2] * b[6 + j];
        return m;
    }

    public static double[] Transpose(double[] r) => [r[0], r[3], r[6], r[1], r[4], r[7], r[2], r[5], r[8]];

    /// <summary>The matrix whose columns are <paramref name="x"/>, <paramref name="y"/>, <paramref name="z"/>.</summary>
    public static double[] FromAxes(Vec3 x, Vec3 y, Vec3 z) => [x.X, y.X, z.X, x.Y, y.Y, z.Y, x.Z, y.Z, z.Z];

    /// <summary>The columns of <paramref name="r"/>: the images of the x, y and z axes.</summary>
    public static (Vec3 X, Vec3 Y, Vec3 Z) Axes(double[] r) => (new(r[0], r[3], r[6]), new(r[1], r[4], r[7]), new(r[2], r[5], r[8]));

    /// <summary>The rotation angle of <paramref name="r"/> (0..π).</summary>
    public static double AngleOf(double[] r) => Math.Acos(Math.Clamp((r[0] + r[4] + r[8] - 1) / 2, -1, 1));

    public static double MaxDiff(double[] a, double[] b) => a.Zip(b, (x, y) => Math.Abs(x - y)).DefaultIfEmpty(0).Max();

    /// <summary>Rows of <paramref name="r"/>, rounded for output.</summary>
    public static double[][] Rows(double[] r) =>
        [[Units.R(r[0]), Units.R(r[1]), Units.R(r[2])], [Units.R(r[3]), Units.R(r[4]), Units.R(r[5])], [Units.R(r[6]), Units.R(r[7]), Units.R(r[8])]];

    public static bool IsIdentity(double[] r, double tol = 1e-12) => MaxDiff(r, Identity) <= tol;

    /// <summary>
    /// The 16-element ArrayData of a placement if SOLIDWORKS applies transforms to row vectors (p' = p·M + t, the layout
    /// Geometry/Xform assumes): M's rows are the images of the axes, then the translation and scale 1. With no rotation
    /// this is the VERIFIED layout (rotation 0..8, translation 9..11, scale 12); placements are always read back.
    /// </summary>
    public static double[] RowLayout(Vec3 x, Vec3 y, Vec3 z, Vec3 t) =>
        [x.X, x.Y, x.Z, y.X, y.Y, y.Z, z.X, z.Y, z.Z, t.X, t.Y, t.Z, 1, 0, 0, 0];

    /// <summary>The same placement if SOLIDWORKS applied ArrayData to column vectors (p' = M·p + t): the transpose of <see cref="RowLayout"/>.</summary>
    public static double[] ColumnLayout(Vec3 x, Vec3 y, Vec3 z, Vec3 t) =>
        [x.X, y.X, z.X, x.Y, y.Y, z.Y, x.Z, y.Z, z.Z, t.X, t.Y, t.Z, 1, 0, 0, 0];

    /// <summary>
    /// The placement after a move. Relative: rotate about <paramref name="center"/> (default: the origin
    /// <paramref name="t0"/>), then translate. Absolute: the rotation (about the assembly axes) and translation are the new
    /// orientation and origin; what is not given stays.
    /// </summary>
    public static (double[] R, Vec3 T) Move(double[] r0, Vec3 t0, Vec3? translate, double[]? rotation, Vec3? center, bool absolute)
    {
        if (absolute) return (rotation ?? r0, translate ?? t0);
        var rr = rotation ?? Identity;
        var c = center ?? t0;
        return (Multiply(rr, r0), Apply(rr, t0 - c) + c + (translate ?? Vec3.Zero));
    }

    /// <summary>B's placement seen from A: (Raᵀ·Rb, Raᵀ·(tb − ta)).</summary>
    public static (double[] R, Vec3 T) Relative(double[] ra, Vec3 ta, double[] rb, Vec3 tb)
    {
        var rt = Transpose(ra);
        return (Multiply(rt, rb), Apply(rt, tb - ta));
    }

    /// <summary>True when two ArrayData differ in rotation, translation (m) or scale (elements 0..12) by more than <paramref name="tol"/>.</summary>
    public static bool Changed(double[] a, double[] b, double tol = 1e-9)
    {
        if (a.Length < 13 || b.Length < 13) return a.Length != b.Length;
        for (int i = 0; i < 13; i++)
            if (Math.Abs(a[i] - b[i]) > tol) return true;
        return false;
    }

    /// <summary>
    /// The components that moved between two readings of every component's ArrayData, each read in the top assembly and
    /// keyed by its full name with its parent's (null at the top level) (S78 a): a top-level one when its placement
    /// changed, a nested one when its placement in its parent changed, so the children a subassembly carries along are
    /// not listed besides it. In the order of <paramref name="after"/>; <paramref name="tol"/> in m and per unit axis.
    /// </summary>
    public static List<string> Moved(IReadOnlyDictionary<string, (string? Parent, double[] Raw)> before,
        IReadOnlyList<(string Name, string? Parent, double[] Raw)> after, double tol = 1e-9)
    {
        var now = after.ToDictionary(x => x.Name, x => x.Raw, StringComparer.OrdinalIgnoreCase);
        var moved = new List<string>();
        foreach (var (name, parent, raw) in after)
        {
            if (!before.TryGetValue(name, out var b0)) continue;
            bool changed = parent is not null && b0.Parent is not null && before.TryGetValue(parent, out var p0) && now.TryGetValue(parent, out var p1) &&
                           p0.Raw.Length >= 13 && p1.Length >= 13 && b0.Raw.Length >= 13 && raw.Length >= 13
                ? InParent(b0.Raw, p0.Raw).Zip(InParent(raw, p1)).Any(x => x.First.DistanceTo(x.Second) > tol)
                : Changed(b0.Raw, raw, tol);
            if (changed) moved.Add(name);
        }
        return moved;
    }

    /// <summary>S244: what stays of a component moved in or out of a subassembly: its file, configuration and place in the top assembly.</summary>
    public sealed record Placed(string File, string? Config, double[] Raw);

    /// <summary>
    /// S244: which of <paramref name="now"/> each of <paramref name="was"/> has become, by index (-1: none), each taken once.
    /// SOLIDWORKS makes a moved component anew: another name, and neither its persistent id nor its pointer is good any more
    /// (VERIFIED). So it is found by its file, then its place, then its configuration; one that stands elsewhere is the nearest left.
    /// </summary>
    public static int[] MatchPlaced(IReadOnlyList<Placed> was, IReadOnlyList<Placed> now, double tol)
    {
        static double Far(double[] a, double[] b) => a.Length < 13 || b.Length < 13 ? double.MaxValue
            : new Vec3(a[9], a[10], a[11]).DistanceTo(new Vec3(b[9], b[10], b[11]));
        var pairs = new List<(int W, int N, bool Off, bool OtherConfig, double Far)>();
        for (int w = 0; w < was.Count; w++)
            for (int n = 0; n < now.Count; n++)
                if (SameFile(was[w].File, now[n].File))
                    pairs.Add((w, n, Changed(was[w].Raw, now[n].Raw, tol),
                        !string.Equals(was[w].Config, now[n].Config, StringComparison.OrdinalIgnoreCase), Far(was[w].Raw, now[n].Raw)));
        var found = Enumerable.Repeat(-1, was.Count).ToArray();
        var taken = new HashSet<int>();
        foreach (var x in pairs.OrderBy(x => x.Off).ThenBy(x => x.OtherConfig).ThenBy(x => x.Off ? x.Far : 0).ThenBy(x => x.W).ThenBy(x => x.N))
            if (found[x.W] < 0 && taken.Add(x.N)) found[x.W] = x.N;
        return found;
    }

    /// <summary>
    /// The same file, or the same virtual component: SOLIDWORKS renames that one when it moves, "Part1^asm" to
    /// "Copy of Part1^sub" (VERIFIED), with one more prefix on each move.
    /// </summary>
    public static bool SameFile(string was, string now) =>
        string.Equals(was, now, StringComparison.OrdinalIgnoreCase) || (VirtualName(was) is { } a && VirtualName(now) is { } b &&
            string.Equals(Path.GetExtension(was), Path.GetExtension(now), StringComparison.OrdinalIgnoreCase) &&
            (string.Equals(a, b, StringComparison.OrdinalIgnoreCase) || b.EndsWith(" " + a, StringComparison.OrdinalIgnoreCase)));

    private static string? VirtualName(string path)
    {
        string f = Path.GetFileName(path);
        int i = f.IndexOf('^');
        return i > 0 ? f[..i] : null;
    }

    /// <summary>
    /// S325: a mate as a move into or out of a subassembly can leave it. <paramref name="In"/>: the subassembly whose document
    /// holds it (null: the assembly's own). <paramref name="Entities"/>: the component each entity is on, by its full name ("" for
    /// the assembly itself, the subassembly's name for its own planes), and where the entity stands in the assembly.
    /// </summary>
    public sealed record MateSeen(string Name, string? In, string Type, int Kind, double? Value, bool Suppressed,
        IReadOnlyList<(string Component, string At)> Entities, int Error, bool Warning)
    {
        public string Label => In is null ? $"'{Name}'" : $"'{Name}' of {In}";
    }

    /// <summary>
    /// S325: which of <paramref name="now"/> each of <paramref name="was"/> has become, by index (-1: gone), each taken once.
    /// SOLIDWORKS makes a mate on a moved component anew, with another name and id (VERIFIED), so it is found by what it is: its
    /// type, components, value and place, then with less and less of that, so none is called gone while one of its type is left.
    /// </summary>
    /// <param name="was">The mates before the move.</param>
    /// <param name="now">The mates after it.</param>
    /// <param name="renamed">The full name a component of before has now.</param>
    public static int[] MatchMates(IReadOnlyList<MateSeen> was, IReadOnlyList<MateSeen> now, Func<string, string> renamed)
    {
        static string Key(MateSeen m, int level, Func<string, string> name)
        {
            var on = m.Entities.Select(e => name(e.Component) + (level == 0 ? "@" + e.At : "")).Order(StringComparer.OrdinalIgnoreCase);
            return m.Kind.ToString(CultureInfo.InvariantCulture) + (level < 3 ? "|" + string.Join("|", on) : "") +
                   (level < 2 ? string.Create(CultureInfo.InvariantCulture, $"|{m.Value:0.######}|{m.Suppressed}") : "");
        }
        var found = Enumerable.Repeat(-1, was.Count).ToArray();
        for (int level = 0; level < 4; level++)
        {
            var left = new Dictionary<string, Queue<int>>(StringComparer.OrdinalIgnoreCase);
            foreach (int n in Enumerable.Range(0, now.Count).Except(found))
            {
                string key = Key(now[n], level, x => x);
                if (!left.TryGetValue(key, out var same)) left[key] = same = new Queue<int>();
                same.Enqueue(n);
            }
            for (int w = 0; w < was.Count && left.Count > 0; w++)
                if (found[w] < 0 && left.TryGetValue(Key(was[w], level, renamed), out var same) && same.Count > 0) found[w] = same.Dequeue();
        }
        return found;
    }

    /// <summary>S325: <paramref name="name"/>, a moved component's or one inside it, by the name it has now.</summary>
    public static string Renamed(string name, IReadOnlyList<(string Was, string Now)> moved)
    {
        foreach (var (was, now) in moved)
        {
            if (string.Equals(name, was, StringComparison.OrdinalIgnoreCase)) return now;
            if (name.StartsWith(was + "/", StringComparison.OrdinalIgnoreCase)) return now + name[was.Length..];
        }
        return name;
    }

    /// <summary>S244: the files whose quantity differs, in words; a virtual part renamed by the move is the part it was.</summary>
    public static List<string> QuantityChanges(IReadOnlyDictionary<string, int> before, IReadOnlyDictionary<string, int> after)
    {
        var now = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var (file, n) in after)
        {
            // The longest name wins: "Copy of big pin" was "big pin", not "pin".
            string was = before.ContainsKey(file) ? file : before.Keys.Where(b => SameFile(b, file)).MaxBy(b => b.IndexOf('^')) ?? file;
            now[was] = now.GetValueOrDefault(was) + n;
        }
        return before.Keys.Union(now.Keys, StringComparer.OrdinalIgnoreCase).Where(k => before.GetValueOrDefault(k) != now.GetValueOrDefault(k))
            .Select(k => $"{k} {before.GetValueOrDefault(k)} → {now.GetValueOrDefault(k)}").ToList();
    }

    /// <summary>S196: where a component stands beside where it was, from two readings of its ArrayData, in words (mm, degrees).</summary>
    public static string StandsAt(double[] was, double[] now)
    {
        if (was.Length < 13 || now.Length < 13) return "its placement cannot be read";
        static string At(double[] r) =>
            "[" + string.Join(", ", r[9..12].Select(v => (Math.Round(v * 1000, 3) + 0.0).ToString(CultureInfo.InvariantCulture))) + "]";
        double turned = TurnedDeg(was, now);
        string turn = turned > 0 ? $", turned {turned.ToString(CultureInfo.InvariantCulture)}°" : "";
        return At(was) == At(now) && turn.Length > 0 ? $"its origin at {At(now)} mm as before{turn}" : $"its origin at {At(now)} mm (was {At(was)}){turn}";
    }

    /// <summary>The angle between two readings of a component's ArrayData, degrees to 0.001.</summary>
    public static double TurnedDeg(double[] was, double[] now) => Math.Round(AngleOf(Multiply(now[..9], Transpose(was[..9]))) * 180 / Math.PI, 3);

    /// <summary>S183: a part's shape: its solid bodies' volume (m³) and all its bodies' box in its own coordinates (m, six values).</summary>
    public sealed record Shape(double Volume, double[] Box);

    /// <summary>
    /// S183: how far (m) the farthest corner of a component's box moved between two readings of its ArrayData. With its
    /// parent's, a move that only carries it along with the parent counts as none. Without a box, how far its origin moved.
    /// </summary>
    public static double Shift(double[] was, double[] now, double[]? parentWas, double[]? parentNow, double[] box)
    {
        Xform c0 = new(was), back = new Xform(now).Inverse();
        bool inParent = parentWas is { Length: >= 13 } && parentNow is { Length: >= 13 };
        var toParent = inParent ? new Xform(parentWas!).Inverse() : Xform.Identity;
        var carry = inParent ? new Xform(parentNow!) : Xform.Identity;
        var points = box.Length == 6
            ? from x in new[] { box[0], box[3] } from y in new[] { box[1], box[4] } from z in new[] { box[2], box[5] } select new Vec3(x, y, z)
            : [new Xform(now).Translation];
        return points.Max(p => carry.ApplyPoint(toParent.ApplyPoint(c0.ApplyPoint(back.ApplyPoint(p)))).DistanceTo(p));
    }

    /// <summary>S183: worth a warning: more than 1 mm, or more than 1 % of the box's diagonal.</summary>
    public static bool Far(double shift, double[] box)
    {
        double size = box.Length == 6 ? new Vec3(box[0], box[1], box[2]).DistanceTo(new Vec3(box[3], box[4], box[5])) : 0;
        return shift > (size > 0 ? Math.Min(1e-3, 0.01 * size) : 1e-3) + 1e-9;
    }

    /// <summary>The largest difference between the sides of two shapes' boxes, m.</summary>
    public static double BoxShift(Shape was, Shape now) => was.Box.Zip(now.Box).Max(x => Math.Abs(x.First - x.Second));

    private static double VolumeShift(Shape was, Shape now) => Math.Abs(now.Volume - was.Volume) / Math.Max(Math.Max(was.Volume, now.Volume), 1e-15);

    /// <summary>S183: the shape changed: its volume by more than 1e-6 of it, or a side of its box by more than 0.001 mm.</summary>
    public static bool Reshaped(Shape was, Shape now) => VolumeShift(was, now) > 1e-6 || BoxShift(was, now) > 1e-6;

    /// <summary>S183: a changed shape worth a warning: its volume by more than 1 %, or a side of its box as <see cref="Far"/>.</summary>
    public static bool FarShape(Shape was, Shape now) => VolumeShift(was, now) > 0.01 || Far(BoxShift(was, now), was.Box);

    private const int ChangesTold = 5;

    /// <summary>S183: the warning for components that moved and were not named by the call; the first five, the rest counted.</summary>
    public static string MovedNote(string what, IReadOnlyList<(string Name, double[] Was, double[] Now)> moved) =>
        $"The {what} moved {moved.Count} component(s){(what == "rebuild" ? "" : " the call did not name")}: " +
        string.Join("; ", moved.Take(ChangesTold).Select(m => $"'{m.Name}' stands with {StandsAt(m.Was, m.Now)}")) +
        $"{(moved.Count > ChangesTold ? $"; and {moved.Count - ChangesTold} more" : "")}. Check that this is meant (changes lists them; asm_mate_list shows what holds them).";

    /// <summary>S183: the warning for parts whose shape changed; the first five, the rest counted.</summary>
    public static string ReshapedNote(string what, IReadOnlyList<(string Name, Shape Was, Shape Now)> parts)
    {
        static string N(double v, int digits) => (Math.Round(v, digits) + 0.0).ToString(CultureInfo.InvariantCulture);
        static string Box(double[] b) => $"[{string.Join(", ", b[..3].Select(v => N(v * 1000, 3)))}]..[{string.Join(", ", b[3..].Select(v => N(v * 1000, 3)))}]";
        static string One(Shape was, Shape now) => VolumeShift(was, now) > 1e-6
            ? $"{N(was.Volume * 1e9, 1)} → {N(now.Volume * 1e9, 1)} mm³"
            : $"{N(now.Volume * 1e9, 1)} mm³ as before, its box in the part {Box(now.Box)} mm (was {Box(was.Box)})";
        return $"The {what} changed the shape of {parts.Count} part(s) whose features refer to other files (in context): " +
               string.Join("; ", parts.Take(ChangesTold).Select(p => $"'{p.Name}' {One(p.Was, p.Now)}")) +
               $"{(parts.Count > ChangesTold ? $"; and {parts.Count - ChangesTold} more" : "")}. Check that this is meant (changes lists them).";
    }

    /// <summary>
    /// S196: a mate that went into error with a failed new one. <paramref name="Touches"/>: it holds a component the new
    /// mate could move; <paramref name="Still"/>: it is in error with the new mate deleted too (null: not known, the mate was kept).
    /// </summary>
    public sealed record BrokenMate(string Name, IReadOnlyList<string> Components, bool Touches, bool? Still);

    /// <summary>
    /// S196: the hint for an over-defined new mate. A mate still in error without the new one conflicts with other existing
    /// mates; where that is not known, one that holds none of the components the new mate could move likely does.
    /// </summary>
    /// <param name="anyFree">False when every side of the new mate is fixed or the assembly's own.</param>
    /// <param name="broke">The mates the call put in error.</param>
    /// <param name="errorsBefore">The mates in error before the call.</param>
    /// <param name="holding">The components the new mate could move, with the other mates on each.</param>
    /// <param name="flexible">The new mate's components inside a flexible subassembly, with that subassembly.</param>
    public static string OverDefinedHint(bool anyFree, IReadOnlyList<BrokenMate> broke, IReadOnlyList<string> errorsBefore,
        IReadOnlyList<(string Component, IReadOnlyList<string> Mates)> holding, IReadOnlyList<(string Component, string Subassembly)> flexible)
    {
        static string List(IEnumerable<string> items)
        {
            var all = items.ToList();
            return string.Join(", ", all.Take(10)) + (all.Count > 10 ? $" and {all.Count - 10} more" : "");
        }
        static string Quoted(IEnumerable<string> names) => List(names.Select(n => $"'{n}'"));

        var s = new List<string>();
        if (!anyFree)
            s.Add("Nothing can move to satisfy it: both sides are fixed. Float one (asm_component_set fixed=false).");
        if (broke.Count > 0)
            s.Add($"{broke.Count} other mate(s) went into error with it: " +
                  List(broke.Select(b => $"'{b.Name}' ({(b.Components.Count > 0 ? string.Join(", ", b.Components) : "assembly references")})")) + ".");
        var existing = broke.Where(b => b.Still ?? !b.Touches).ToList();
        if (existing.Count > 0)
        {
            string which = existing.Count == broke.Count ? "they" : Quoted(existing.Select(b => b.Name));
            var why = new List<string>();
            if (existing.All(b => b.Still == true)) why.Add($"{which} stay in error without the new mate");
            if (broke.All(b => !b.Touches)) why.Add("none of them holds a component the new mate could move");
            s.Add($"A conflict among existing mates is likely{(why.Count > 0 ? $" ({string.Join(", and ", why)})" : "")}: " +
                  "correct, suppress or delete one of those, then add this mate again.");
        }
        else if (broke.Count > 0 && broke.All(b => b.Still == false))
            s.Add($"{(broke.Count == 1 ? "It holds" : "They hold")} again without the new mate, so the conflict is with the new mate: " +
                  $"change it, or delete {(broke.Count == 1 ? "that one" : "one of those")}.");
        if (errorsBefore.Count > 0)
            s.Add($"{Quoted(errorsBefore)} {(errorsBefore.Count == 1 ? "was" : "were")} in error before this call; mates in error can make a new one fail: correct them first.");
        if (anyFree && broke.Count == 0)
        {
            if (holding.Any(h => h.Mates.Count > 0))
                s.Add($"Mates already hold {string.Join("; ", holding.Where(h => h.Mates.Count > 0).Select(h => $"'{h.Component}' ({List(h.Mates)})"))}: " +
                      "change the new mate to what they allow, or delete the one it conflicts with.");
            foreach (var (component, sub) in flexible)
                s.Add($"'{component}' is inside the flexible subassembly '{sub}', whose own mates may hold it; rigid " +
                      "(asm_component_set flexible=false) the subassembly moves as one.");
        }
        if (s.Count == 0) s.Add("Its components cannot take the place it asks for.");
        s.Add("asm_mate_list shows the mates.");
        return string.Join(" ", s);
    }

    /// <summary>A placement seen from its parent's: its origin and the ends of its unit axes (m) in the parent's space.</summary>
    private static Vec3[] InParent(double[] child, double[] parent)
    {
        var c = new Xform(child);
        var toParent = new Xform(parent).Inverse();
        return [.. new[] { Vec3.Zero, Vec3.UnitX, Vec3.UnitY, Vec3.UnitZ }.Select(p => toParent.ApplyPoint(c.ApplyPoint(p)))];
    }

    /// <summary>The subassemblies that hold the components named (a component inside one has "sub-1/part-1" as its name), each once.</summary>
    public static List<string> SubassembliesOf(IReadOnlyList<string>? among) =>
        (among ?? []).Where(n => n.Contains('/')).Select(n => n[..n.LastIndexOf('/')]).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>
    /// S148 (a): the warning for a subassembly whose own document, open beside its parent, holds other top-level
    /// components (<paramref name="inDoc"/>, by name) than the parent reads for its instances (<paramref name="readHere"/>,
    /// the children's full names "sub-1/part-1"); null when every instance reads them all.
    /// </summary>
    public static string? StaleSubassembly(IReadOnlyList<string> instances, string doc, bool dirty, IReadOnlyList<string> inDoc,
        IReadOnlyList<IReadOnlyList<string>> readHere)
    {
        var cmp = StringComparer.OrdinalIgnoreCase;
        var stale = readHere.Select(r => r.Select(n => n[(n.LastIndexOf('/') + 1)..]).ToHashSet(cmp)).Where(h => !h.SetEquals(inDoc)).ToList();
        if (stale.Count == 0) return null;
        var unread = inDoc.Where(n => stale.Any(h => !h.Contains(n))).Distinct(cmp).ToList();
        var gone = stale.SelectMany(h => h).Where(n => !inDoc.Contains(n, cmp)).Distinct(cmp).ToList();
        static string Few(List<string> l) => string.Join(", ", l.Take(5)) + (l.Count > 5 ? $" and {l.Count - 5} more" : "");
        return $"Subassembly {string.Join(", ", instances)} reads stale here: its document '{doc}', open{(dirty ? " with unsaved changes" : "")}, " +
               $"holds {inDoc.Count} component(s), this assembly reads {string.Join(" or ", stale.Select(h => h.Count).Distinct().Order())}" +
               (unread.Count > 0 ? $" (not read: {Few(unread)})" : "") + (gone.Count > 0 ? $" (no longer in it: {Few(gone)})" : "") +
               ". doc_save it, then doc_rebuild {force:true} this assembly, and read again. " +
               "If it still reads stale, doc_close {save:true} this assembly and doc_open it again.";
    }

    private static string Few(IReadOnlyList<string> l) => string.Join(", ", l.Take(5)) + (l.Count > 5 ? $" and {l.Count - 5} more" : "");

    /// <summary>S209: asm_interference's check line after it rebuilt what waited for a rebuild (<paramref name="pending"/>).</summary>
    public static string Rebuilt(IReadOnlyList<string> pending, bool forced, bool asmLeftUnsaved) =>
        $"rebuilt first{(forced ? " (forced)" : "")}, as {Few(pending)} waited for a rebuild: the pairs are those of the rebuilt geometry" +
        (asmLeftUnsaved ? "; the rebuild left the assembly unsaved" : "");

    /// <summary>
    /// S209: asm_interference's warning on an assembly it may not rebuild (<paramref name="why"/>) while <paramref name="pending"/>
    /// wait for a rebuild: the pairs may be those of the geometry before it. S301: the user is asked only where the server may
    /// not change the assembly (<paramref name="mayChange"/>).
    /// </summary>
    public static string NotRebuilt(string asm, IReadOnlyList<string> pending, string why, bool mayChange) =>
        $"Not rebuilt, as {why}: {Few(pending)} wait for a rebuild, so the pairs may be those of the geometry before it " +
        $"(a part changed since, its mates not solved). " +
        (mayChange ? $"sketch_finish, then doc_rebuild {{force:true}} '{asm}'" : $"Ask the user to rebuild '{asm}' (Ctrl+Q)") + " and check again.";

    /// <summary>
    /// S180: what model_review and doc_rebuild say of a document that waits for a rebuild, naming the components that wait too
    /// and, apart, the referenced documents that are no component of it, with the rebuild that clears each.
    /// </summary>
    public static string WaitsForRebuild(string what, IReadOnlyList<string> components, IReadOnlyList<string> outside) =>
        outside.Count > 0
            ? $"{what} needs a rebuild that its own doc_rebuild may not give: {Few(outside)}, referenced by it but no component of it, " +
              $"wait{(outside.Count == 1 ? "s" : "")} for one. doc_rebuild {{doc:\"{outside[0]}\"}}{(outside.Count > 1 ? " and the others" : "")} first, then this one"
            : $"{what} needs a rebuild (doc_rebuild)" + (components.Count > 0 ? $"; waiting with it: {Few(components)}" : "");

    /// <summary>
    /// S219 (b): asm_component_list's warning while <paramref name="pending"/> wait for a rebuild: each component's
    /// constrained status (and its mates' count) is SOLIDWORKS' of before it, e.g. "fully" for a component whose mates lost
    /// their other side when a subassembly changed on disk.
    /// </summary>
    public static string ConstrainedBeforeRebuild(string asm, IReadOnlyList<string> pending, bool mayChange) =>
        $"constrained was read before a rebuild ({Few(pending)} wait for one), so it may be that of before: doc_rebuild '{asm}'" +
        (mayChange ? "" : " (the user's: ask them to rebuild it, Ctrl+Q)") + " and list again.";

    /// <summary>
    /// asm_interference's filter: with one name, anything that involves it; with more, interferences among them. A named
    /// component stands for its descendants too (S190: a pair reads "sub-1/part-1", and "sub-1" named matches it); a pair
    /// whose two components both fall under the same name is one hit on one name, so it is not "among" two.
    /// </summary>
    public static bool Involves(IReadOnlyList<string> components, IReadOnlyList<string> among)
    {
        static bool Under(string n, string name) =>
            n.Equals(name, StringComparison.OrdinalIgnoreCase) || n.StartsWith(name + "/", StringComparison.OrdinalIgnoreCase);
        var matched = components.Select(n => among.Where(a => Under(n, a)).ToList()).Where(m => m.Count > 0).ToList();
        return among.Count == 1
            ? matched.Count >= 1
            : matched.Count >= 2 && matched.SelectMany(m => m).Distinct(StringComparer.OrdinalIgnoreCase).Count() >= 2;
    }

    /// <summary>S208: the names a pair falls under (a named component stands for its descendants), each once, in the order named.</summary>
    public static List<string> NamesHit(IReadOnlyList<string> components, IReadOnlyList<string> among) =>
        among.Where(a => components.Any(n => n.Equals(a, StringComparison.OrdinalIgnoreCase) ||
                                             n.StartsWith(a + "/", StringComparison.OrdinalIgnoreCase))).ToList();

    /// <summary>
    /// S210 (a): the top-level subassemblies (<paramref name="subs"/>) with two components or more below them (<paramref name="all"/>,
    /// every level's names, "sub-1/part-1"): their inner pairs are what an unfiltered check from the parent does not include.
    /// </summary>
    public static List<string> WithInnerPairs(IEnumerable<string> subs, IReadOnlyList<string> all) =>
        subs.Where(s => all.Count(n => n.StartsWith(s + "/", StringComparison.OrdinalIgnoreCase)) >= 2)
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>
    /// asm_interference's check line (S62 (e), S208, S210 (a)): what SOLIDWORKS listed in the whole assembly; unfiltered, the
    /// subassemblies whose inner pairs are not included; with one name the pairs that involve it; with several, the pairs
    /// among them (<paramref name="kept"/>) and apart those that involve only one of them (<paramref name="others"/>: the
    /// names each such pair falls under), so a clash with the rest never reads as none.
    /// </summary>
    public static string InterferenceLine(int listed, int overlapping, bool includeCoincident, IReadOnlyList<string>? among, int kept,
        IReadOnlyList<IReadOnlyList<string>> others, IReadOnlyList<string> subsWithInnerPairs, int hidden = 0)
    {
        string line = $"SOLIDWORKS listed {listed} pair(s): {overlapping} overlapping" +
                      (includeCoincident ? $", {listed - overlapping} touching (0 mm³: faces in contact, listed because includeCoincident)" : "");
        // S194: counted over the pairs given, so it closes the line.
        string hid = hidden > 0 ? $"; hidden: true on {hidden} (a body hidden in its part, or a component hidden in the assembly)" : "";
        if (among is null)
            return line + (subsWithInnerPairs.Count == 0 ? "" :
                $"; pairs inside each subassembly ({Few(subsWithInnerPairs)}) are not included: asm_interference in its own document checks them") + hid;
        if (among.Count == 1) return line + $"; {kept} of the {listed} involve {among[0]}" + hid;
        string per = string.Join(", ", among.Select(a => (a, n: others.Count(o => o.Contains(a, StringComparer.OrdinalIgnoreCase))))
            .Where(x => x.n > 0).Select(x => $"{x.a}: {x.n}"));
        return line + $"; {kept} of the {listed} are among {string.Join(", ", among)}" +
               (others.Count == 0 ? "; none involves only one of them"
                   : $"; {others.Count} more involve only one of them ({per}), given apart in withOthers") + hid;
    }

    /// <summary>S194: an interference's components as one key, the names in order and in any case.</summary>
    public static string PairKey(IEnumerable<string> names) =>
        string.Join("|", names.Select(n => n.ToLowerInvariant()).Order(StringComparer.Ordinal));

    /// <summary>S194: two overlap volumes (m³) read as the same: within 1e-6 of the larger, or 1e-15 m³ (0.001 mm³).</summary>
    public static bool SameVolume(double a, double b) => Math.Abs(a - b) <= 1e-6 * Math.Max(Math.Abs(a), Math.Abs(b)) + 1e-15;

    /// <summary>
    /// A component's state from the mark on its FeatureManager node (S77): "(f)" fixed, "(-)" under-defined, "(+)"
    /// over-defined, "(?)" not solved, no mark fully defined; named as asm_component_list's 'constrained'.
    /// </summary>
    public static (bool Fixed, string Constrained)? TreeMark(string? text)
    {
        string t = (text ?? "").TrimStart();
        if (t.Length == 0) return null;
        return t.StartsWith("(f) ", StringComparison.Ordinal) ? (true, "fully")
            : t.StartsWith("(-) ", StringComparison.Ordinal) ? (false, "under")
            : t.StartsWith("(+) ", StringComparison.Ordinal) ? (false, "over")
            : t.StartsWith("(?) ", StringComparison.Ordinal) ? (false, "no_solution")
            : (false, "fully");
    }

    /// <summary>
    /// S327: a reference plane's unit normal: square to its displayed corners, in the sense of its own frame's normal
    /// <paramref name="own"/> (front +Z, top +Y, right +X). The corners alone turn the other way round, for every
    /// plane probed (VERIFIED). Null without three corners off one line.
    /// </summary>
    public static Vec3? PlaneNormal(IReadOnlyList<Vec3> corners, Vec3? own)
    {
        if (corners.Count < 3) return null;
        var n = (corners[1] - corners[0]).Cross(corners[2] - corners[0]);
        if (n.Length <= 1e-12) return null;
        return own is Vec3 z && n.Dot(z) < 0 ? -n.Normalized() : n.Normalized();
    }

    /// <summary>Signed distance of <paramref name="q"/> from the plane through <paramref name="p"/> with unit normal <paramref name="n"/>.</summary>
    public static double PointToPlane(Vec3 p, Vec3 n, Vec3 q) => n.Dot(q - p);

    /// <summary>Distance of <paramref name="q"/> from the line through <paramref name="p"/> along the unit vector <paramref name="d"/>.</summary>
    public static double PointToLine(Vec3 p, Vec3 d, Vec3 q)
    {
        var v = q - p;
        return (v - d * v.Dot(d)).Length;
    }

    /// <summary>
    /// Two lines (points p1, p2, directions d1, d2): parallel and perpendicular within <paramref name="angleTolRad"/>, and
    /// the shortest distance between them (for parallel lines the distance of p2 from the first line) (S145).
    /// </summary>
    public static (bool Parallel, bool Perpendicular, double Distance) LineToLine(Vec3 p1, Vec3 d1, Vec3 p2, Vec3 d2,
        double angleTolRad = 1e-6)
    {
        Vec3 a = d1.Normalized(), b = d2.Normalized();
        var n = a.Cross(b);
        double tol = Math.Sin(angleTolRad);
        bool parallel = n.Length <= tol;
        bool perpendicular = Math.Abs(a.Dot(b)) <= tol;
        double distance = parallel ? PointToLine(p1, a, p2) : Math.Abs((p2 - p1).Dot(n)) / n.Length;
        return (parallel, perpendicular, distance);
    }

    /// <summary>The angle between two directions, 0..π.</summary>
    public static double Angle(Vec3 a, Vec3 b) => Math.Acos(Math.Clamp(a.Normalized().Dot(b.Normalized()), -1, 1));

    /// <summary>The angle between two undirected lines or normals, 0..π/2.</summary>
    public static double LineAngle(Vec3 a, Vec3 b) => Math.Acos(Math.Clamp(Math.Abs(a.Normalized().Dot(b.Normalized())), 0, 1));
}

/// <summary>
/// The geometry of one mate entity: 'p' plane (point P, unit normal D), 'l' straight line or axis (P, D), 'a' the axis of
/// a round face or edge (P on the axis, D, radius R), 's' sphere (center P, R), 'v' point (P), 'o' anything else.
/// </summary>
internal readonly record struct AsmGeo(char Kind, Vec3 P, Vec3 D, double R, string What)
{
    public static AsmGeo Other(string what) => new('o', Vec3.Zero, Vec3.Zero, 0, what);

    /// <summary>S255: does <paramref name="at"/> (m) lie on this plane, line or point? False for every other kind.</summary>
    public bool Holds(Vec3 at)
    {
        var off = at - P;
        return Kind switch
        {
            'p' => Math.Abs(off.Dot(D)) <= AsmMateIntent.PosTol,
            'l' => off.Cross(D).Length <= AsmMateIntent.PosTol,
            'v' => off.Length <= AsmMateIntent.PosTol,
            _ => false,
        };
    }
}

/// <summary>
/// S259: a face (plane, cylinder, cone, sphere) at a point of it, in its part's coordinates: <see cref="Out"/> points out of the
/// material there; <see cref="Origin"/> and <see cref="Axis"/> are a round face's (a sphere has its centre only).
/// </summary>
internal sealed record FaceAt(string Kind, Vec3 At, Vec3 Out, Vec3? Origin, Vec3? Axis)
{
    /// <summary>
    /// The same surface, material on the same side: through one point, one normal and one axis there is one plane, cylinder,
    /// cone or sphere (a radius, a hole for a shaft or a cone the other way round changes the normal or the axis). How far
    /// the face reaches is not compared.
    /// </summary>
    public bool SamePlace(FaceAt o)
    {
        const double tol = AsmMateIntent.PosTol, ang = 1e-6;
        if (Kind != o.Kind || At.DistanceTo(o.At) > tol || Out.Length < 0.5 || Out.DistanceTo(o.Out) > ang) return false;
        if (Origin is not Vec3 a || o.Origin is not Vec3 b) return Kind == "plane";
        if (Axis is not Vec3 u || o.Axis is not Vec3 v) return Kind == "sphere" && a.DistanceTo(b) <= tol;
        return u.Cross(v).Length <= ang && AsmMath.PointToLine(a, u, b) <= tol;
    }

    /// <summary>The two axes run opposite ways, as for a hole cut from the other side.</summary>
    public bool Turned(FaceAt o) => Axis is Vec3 u && o.Axis is Vec3 v && u.Dot(v) < 0;
}

/// <summary>
/// S255: the mates by component. <see cref="Direct"/>: those that reference it. <see cref="ToChildren"/>: those that
/// reference a component inside it ("sub-1/part-1" is inside "sub-1", not inside "sub-10") and not the component itself.
/// </summary>
internal sealed record AsmMateCounts(IReadOnlyDictionary<string, int> Direct, IReadOnlyDictionary<string, int> ToChildren)
{
    /// <param name="mates">Per mate, the full names of the components its entities belong to.</param>
    public static AsmMateCounts Of(IEnumerable<IReadOnlyCollection<string>> mates)
    {
        var direct = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var below = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var named in mates)
        {
            var own = new HashSet<string>(named, StringComparer.OrdinalIgnoreCase);
            var above = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var n in own)
                for (int i = n.IndexOf('/'); i > 0; i = n.IndexOf('/', i + 1))
                    above.Add(n[..i]);
            above.ExceptWith(own);
            foreach (var n in own) direct[n] = direct.GetValueOrDefault(n) + 1;
            foreach (var n in above) below[n] = below.GetValueOrDefault(n) + 1;
        }
        return new AsmMateCounts(direct, below);
    }
}

/// <summary>
/// Tier B of asm_mate_add: does the solved geometry (assembly space) satisfy the mate? Returns problems (empty = ok)
/// and appends passed checks. Combinations it can't judge are reported as not checked, never as failures.
/// </summary>
internal static class AsmMateIntent
{
    public const double PosTol = 1e-6; // m
    public const double AngTol = 1e-6; // rad

    private static bool IsPlane(AsmGeo g) => g.Kind == 'p';
    private static bool IsLine(AsmGeo g) => g.Kind == 'l';
    private static bool IsAxis(AsmGeo g) => g.Kind is 'l' or 'a';
    private static bool IsPoint(AsmGeo g) => g.Kind == 'v';
    private static bool IsSphere(AsmGeo g) => g.Kind == 's';
    private static bool IsCylinder(AsmGeo g) => g.Kind == 'a' && g.What == "cylinder";
    private static bool HasDir(AsmGeo g) => g.Kind is 'p' or 'l' or 'a';

    private static bool Pick(AsmGeo a, AsmGeo b, Func<AsmGeo, bool> first, Func<AsmGeo, bool> second, out AsmGeo x, out AsmGeo y)
    {
        if (first(a) && second(b)) { x = a; y = b; return true; }
        if (first(b) && second(a)) { x = b; y = a; return true; }
        x = y = default;
        return false;
    }

    private static string Mm(double m) => Units.Mm(m).ToString("0.######", CultureInfo.InvariantCulture);

    private static string Deg(double rad) => Units.Deg(rad).ToString("0.####", CultureInfo.InvariantCulture);

    /// <summary>True when <paramref name="checks"/> holds a real geometric check (not only "… not checked …").</summary>
    public static bool Judged(IEnumerable<string> checks) => checks.Any(c => !c.Contains("not checked", StringComparison.Ordinal));

    public static List<string> Check(string type, AsmGeo a, AsmGeo b, double distance, double angle, List<string> checks)
    {
        var problems = new List<string>();
        string pair = $"{a.What}/{b.What}";
        void NotChecked(string why = "") => checks.Add($"{type} geometry not checked for {pair}{why}");
        AsmGeo x, y;
        switch (type)
        {
            case "coincident":
                if (Pick(a, b, IsPlane, IsPlane, out x, out y))
                {
                    double ang = AsmMath.LineAngle(x.D, y.D);
                    double dist = Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P));
                    if (ang > AngTol) problems.Add($"the planes are {Deg(ang)}° apart");
                    else if (dist > PosTol) problems.Add($"the planes are parallel but {Mm(dist)} mm apart");
                    else checks.Add("planes coincide (0 mm apart)");
                }
                else if (Pick(a, b, IsPlane, IsPoint, out x, out y)) Within(problems, checks, Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)), 0, "the point is", "off the plane", "point lies on the plane");
                else if (Pick(a, b, IsPoint, IsPoint, out x, out y)) Within(problems, checks, x.P.DistanceTo(y.P), 0, "the points are", "apart", "points coincide");
                else if (Pick(a, b, IsPlane, IsLine, out x, out y))
                {
                    double tilt = Math.Abs(x.D.Dot(y.D));
                    if (tilt > AngTol) problems.Add($"the line is not parallel to the plane ({Deg(Math.Asin(Math.Min(1, tilt)))}°)");
                    else Within(problems, checks, Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)), 0, "the line is", "off the plane", "line lies in the plane");
                }
                else if (Pick(a, b, IsLine, IsLine, out x, out y)) Coaxial(problems, checks, x, y, "lines");
                else if (Pick(a, b, IsPoint, IsLine, out x, out y)) Within(problems, checks, AsmMath.PointToLine(y.P, y.D, x.P), 0, "the point is", "off the line", "point lies on the line");
                else NotChecked();
                break;

            case "concentric":
                if (Pick(a, b, IsAxis, IsAxis, out x, out y)) Coaxial(problems, checks, x, y, "axes");
                else if (Pick(a, b, IsSphere, IsSphere, out x, out y)) Within(problems, checks, x.P.DistanceTo(y.P), 0, "the centers are", "apart", "sphere centers coincide");
                else if (Pick(a, b, IsSphere, IsAxis, out x, out y)) Within(problems, checks, AsmMath.PointToLine(y.P, y.D, x.P), 0, "the sphere center is", "off the axis", "sphere center lies on the axis");
                else if (Pick(a, b, IsPoint, IsAxis, out x, out y)) Within(problems, checks, AsmMath.PointToLine(y.P, y.D, x.P), 0, "the point is", "off the axis", "point lies on the axis");
                else NotChecked();
                break;

            case "parallel":
            case "perpendicular":
            {
                if (!HasDir(a) || !HasDir(b)) { NotChecked(); break; }
                // Planes compare normals; a plane and a line are parallel when the line is perpendicular to the normal.
                bool mixed = IsPlane(a) != IsPlane(b);
                double ang = AsmMath.LineAngle(a.D, b.D); // 0..90°
                double want = (type == "parallel") != mixed ? 0 : Math.PI / 2;
                string what = mixed ? "line and plane" : IsPlane(a) ? "planes" : "directions";
                if (Math.Abs(ang - want) > AngTol)
                    problems.Add($"the {what} are {Deg(mixed ? Math.PI / 2 - ang : ang)}° apart, expected {(type == "parallel" ? 0 : 90)}°");
                else checks.Add($"{what} {type}");
                break;
            }

            case "tangent":
                if (Pick(a, b, IsPlane, IsCylinder, out x, out y))
                {
                    double tilt = Math.Abs(x.D.Dot(y.D));
                    if (tilt > AngTol) problems.Add($"the cylinder axis is not parallel to the plane ({Deg(Math.Asin(Math.Min(1, tilt)))}°)");
                    else Within(problems, checks, Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)), y.R, "the cylinder axis is", "from the plane", $"cylinder touches the plane (axis {Mm(y.R)} mm away)");
                }
                else if (Pick(a, b, IsPlane, IsSphere, out x, out y))
                    Within(problems, checks, Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)), y.R, "the sphere center is", "from the plane", "sphere touches the plane");
                else if (Pick(a, b, IsCylinder, IsCylinder, out x, out y))
                {
                    double ang = AsmMath.LineAngle(x.D, y.D);
                    if (ang > AngTol) { NotChecked(" (axes not parallel)"); break; }
                    double dist = AsmMath.PointToLine(x.P, x.D, y.P);
                    if (Math.Abs(dist - (x.R + y.R)) <= PosTol || Math.Abs(dist - Math.Abs(x.R - y.R)) <= PosTol)
                        checks.Add($"cylinders touch (axes {Mm(dist)} mm apart)");
                    else problems.Add($"the cylinder axes are {Mm(dist)} mm apart, expected {Mm(x.R + y.R)} or {Mm(Math.Abs(x.R - y.R))} mm");
                }
                else if (Pick(a, b, IsSphere, IsSphere, out x, out y))
                {
                    double dist = x.P.DistanceTo(y.P);
                    if (Math.Abs(dist - (x.R + y.R)) <= PosTol || Math.Abs(dist - Math.Abs(x.R - y.R)) <= PosTol) checks.Add("spheres touch");
                    else problems.Add($"the sphere centers are {Mm(dist)} mm apart, expected {Mm(x.R + y.R)} or {Mm(Math.Abs(x.R - y.R))} mm");
                }
                else NotChecked();
                break;

            case "distance":
                if (Pick(a, b, IsPlane, IsPlane, out x, out y))
                {
                    double ang = AsmMath.LineAngle(x.D, y.D);
                    if (ang > AngTol) problems.Add($"the planes are {Deg(ang)}° apart, so no distance applies");
                    else Within(problems, checks, Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)), distance, "the planes are", "apart", $"planes {Mm(distance)} mm apart");
                }
                else if (Pick(a, b, IsPlane, IsPoint, out x, out y))
                    Within(problems, checks, Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)), distance, "the point is", "from the plane", $"point {Mm(distance)} mm from the plane");
                else if (Pick(a, b, IsPoint, IsPoint, out x, out y))
                    Within(problems, checks, x.P.DistanceTo(y.P), distance, "the points are", "apart", $"points {Mm(distance)} mm apart");
                else if (Pick(a, b, IsPlane, IsLine, out x, out y))
                {
                    double tilt = Math.Abs(x.D.Dot(y.D));
                    if (tilt > AngTol) problems.Add($"the line is not parallel to the plane ({Deg(Math.Asin(Math.Min(1, tilt)))}°), so no distance applies");
                    else Within(problems, checks, Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)), distance, "the line is", "from the plane", $"line {Mm(distance)} mm from the plane");
                }
                else if (Pick(a, b, IsLine, IsLine, out x, out y) && AsmMath.LineAngle(x.D, y.D) <= AngTol)
                    Within(problems, checks, AsmMath.PointToLine(x.P, x.D, y.P), distance, "the lines are", "apart", $"lines {Mm(distance)} mm apart");
                else if (Pick(a, b, IsPoint, IsLine, out x, out y))
                    Within(problems, checks, AsmMath.PointToLine(y.P, y.D, x.P), distance, "the point is", "from the line", $"point {Mm(distance)} mm from the line");
                else NotChecked(" (round entities are measured from their center or their surface)");
                break;

            case "angle":
                if (Pick(a, b, IsPlane, IsPlane, out x, out y) || Pick(a, b, IsAxis, IsAxis, out x, out y))
                {
                    double got = AsmMath.Angle(x.D, y.D); // 0..180°, either sense accepted
                    if (Math.Abs(got - angle) <= AngTol || Math.Abs(got - (Math.PI - angle)) <= AngTol) checks.Add($"{(IsPlane(x) ? "planes" : "axes")} at {Deg(angle)}°");
                    else problems.Add($"the {(IsPlane(x) ? "planes" : "axes")} are at {Deg(got)}°, expected {Deg(angle)}°");
                }
                else NotChecked();
                break;

            default:
                NotChecked();
                break;
        }
        return problems;
    }

    /// <summary>
    /// The side a distance mate put <paramref name="a1"/> on (S50): its signed offset along the normal of the plane
    /// <paramref name="b1"/> (a plane, a point or a line parallel to it of a; or, with b one of those and a a plane, b's offset along a's normal), as a
    /// check line; and a warning when that sign is not the one before the mate (<paramref name="a0"/>, <paramref name="b0"/>):
    /// the component crossed to the other side. With <paramref name="flip"/> asked the crossing is what was asked, and
    /// the warning says so rather than read as a fault (S83). Crossed: it changed sides (S191: then made again flipped when
    /// flip was not given). Null for geometry without a plane.
    /// </summary>
    public static (string Line, string? Warning, bool Crossed)? Side(AsmGeo a0, AsmGeo b0, AsmGeo a1, AsmGeo b1, string aLabel,
        string bLabel, bool flip = false)
    {
        if (Offset(a1, b1) is not double now) return null;
        bool alongB = IsPlane(b1);
        string what = alongB ? $"{aLabel} at {Mm(now)} mm along the normal of {bLabel} [{Dir(b1.D)}]"
            : $"{bLabel} at {Mm(now)} mm along the normal of {aLabel} [{Dir(a1.D)}]";
        if (Offset(a0, b0) is not double was || Math.Abs(was) <= PosTol || Math.Abs(now) <= PosTol || Math.Sign(was) == Math.Sign(now))
            return (what, null, false);
        string warn = $"The distance mate put {(alongB ? aLabel : bLabel)} on the other side of {(alongB ? bLabel : aLabel)}" +
                      (flip ? " from where it was before the mate, as flip asks" : "") +
                      $": {Mm(was)} mm along its normal before, {Mm(now)} mm after. " + Redo(flip);
        return (what, warn, true);
    }

    /// <summary>The signed offset <see cref="Side"/> judges by; null for geometry without a plane.</summary>
    private static double? Offset(AsmGeo a, AsmGeo b)
    {
        // A line has a side only while it is parallel to the plane (S243).
        static bool Beside(AsmGeo g, AsmGeo plane) => IsPoint(g) || (IsLine(g) && Math.Abs(g.D.Dot(plane.D)) <= AngTol);
        return IsPlane(b) && (IsPlane(a) || Beside(a, b)) ? AsmMath.PointToPlane(b.P, b.D, a.P)
            : IsPlane(a) && Beside(b, a) ? AsmMath.PointToPlane(a.P, a.D, b.P) : null;
    }

    /// <summary>
    /// S324: <see cref="Side"/> for a distance mate of 0, whose offset shows no side: judged by where the entities stood with
    /// the value just above 0 (<paramref name="a1"/>, <paramref name="b1"/>); still at 0 there, other mates held them and the
    /// side is said not to be read. Without a plane the way back is lost (<see cref="ZeroHasNoSide"/>), which is warned of;
    /// null for a plane and a round face.
    /// </summary>
    public static (string Line, string? Warning, bool Crossed)? SideAtZero(AsmGeo a0, AsmGeo b0, AsmGeo a1, AsmGeo b1, string aLabel,
        string bLabel, bool flip = false)
    {
        bool alongB = IsPlane(b1);
        var (x, y) = alongB ? (aLabel, bLabel) : (bLabel, aLabel);
        if (!alongB && !IsPlane(a1)) return ($"{aLabel} at 0 mm from {bLabel}", ZeroHasNoSide("The distance mate"), false);
        if (Offset(a1, b1) is not double now) return null;
        if (Math.Abs(now) <= PosTol) return ($"{x} at 0 mm from {y}; the side it takes above 0 could not be read (other mates hold it there)", null, false);
        string line = $"{x} at 0 mm from {y}; above 0 it goes to the {(now > 0 ? "+" : "-")} side of the normal [{Dir((alongB ? b1 : a1).D)}]";
        if (Offset(a0, b0) is not double was || Math.Abs(was) <= PosTol) return ($"{line} (flip {(flip ? "false" : "true")}: the other)", null, false);
        if (Math.Sign(was) == Math.Sign(now)) return ($"{line}, the side it was on", null, false);
        return (line, $"Above 0 the distance mate puts {x} on the other side of {y}{(flip ? " from where it was before the mate, as flip asks" : "")}: " +
                      $"it was {Mm(was)} mm along its normal before. " + Redo(flip), true);
    }

    /// <summary>
    /// S324: the warning for a distance of 0 between points, lines or axes: above 0 they went back the way they came until a
    /// forced rebuild or a reopening, then another way (VERIFIED); a plane keeps its side through both.
    /// </summary>
    public static string ZeroHasNoSide(string mate) =>
        $"{mate} joins no plane: at 0 its direction is lost at a forced rebuild or a reopening, and above 0 SOLIDWORKS then picks another. " +
        "Mate a plane or planar face to keep a side.";

    private static string Redo(bool flip) => flip
        ? "If it should have stayed, add the mate again without flip."
        : "If it should stay on the side it was on, delete the mate and add it again with flip left out.";

    /// <summary>
    /// S191: the sense an angle mate turned <paramref name="a1"/> in: the signed angle from b's direction to a's about the
    /// axis b × a had before the mate (or has now, when they were parallel), as a check line; Crossed and a warning when
    /// the sense is not the one before (the mirror side of b). Null without two directions or with them parallel now; the
    /// sense is not judged when the axis turned more than 60°.
    /// </summary>
    public static (string Line, string? Warning, bool Crossed)? Turn(AsmGeo a0, AsmGeo b0, AsmGeo a1, AsmGeo b1, string aLabel,
        string bLabel, bool flip = false)
    {
        if (!HasDir(a0) || !HasDir(b0) || !HasDir(a1) || !HasDir(b1)) return null;
        Vec3 s0 = b0.D.Normalized().Cross(a0.D.Normalized()), s1 = b1.D.Normalized().Cross(a1.D.Normalized());
        if (s1.Length <= AngTol) return null;
        bool judged = s0.Length > AngTol && Math.Abs(s0.Normalized().Dot(s1.Normalized())) >= 0.5;
        Vec3 k = (judged ? s0 : s1).Normalized();
        double Signed(Vec3 s, AsmGeo a, AsmGeo b) => Math.Atan2(s.Dot(k), b.D.Normalized().Dot(a.D.Normalized()));
        double now = Signed(s1, a1, b1);
        string what = $"{aLabel} at {Deg(now)}° from {bLabel} about [{Dir(k)}]";
        if (!judged || now >= 0) return (what, null, false);
        string warn = $"The angle mate turned {aLabel} to the other side of {bLabel}" +
                      (flip ? " from where it was before the mate, as flip asks" : "") +
                      $": {Deg(Signed(s0, a0, b0))}° about [{Dir(k)}] before, {Deg(now)}° after. " + Redo(flip);
        return (what, warn, true);
    }

    private static string Dir(Vec3 v) => string.Join(", ", new[] { v.X, v.Y, v.Z }.Select(x => (Math.Round(x, 3) + 0.0).ToString("0.###", CultureInfo.InvariantCulture)));

    /// <summary>The distance or angle between two entities as a distance or angle mate measures it, when that is clear.</summary>
    public static double? Measure(string type, AsmGeo a, AsmGeo b)
    {
        AsmGeo x, y;
        if (type == "angle")
            return Pick(a, b, IsPlane, IsPlane, out x, out y) || Pick(a, b, IsAxis, IsAxis, out x, out y) ? AsmMath.Angle(x.D, y.D) : null;
        if (Pick(a, b, IsPlane, IsPlane, out x, out y))
            return AsmMath.LineAngle(x.D, y.D) <= AngTol ? Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)) : null;
        if (Pick(a, b, IsPlane, IsPoint, out x, out y)) return Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P));
        if (Pick(a, b, IsPlane, IsLine, out x, out y)) return Math.Abs(x.D.Dot(y.D)) <= AngTol ? Math.Abs(AsmMath.PointToPlane(x.P, x.D, y.P)) : null;
        if (Pick(a, b, IsPoint, IsPoint, out x, out y)) return x.P.DistanceTo(y.P);
        if (Pick(a, b, IsLine, IsLine, out x, out y)) return AsmMath.LineAngle(x.D, y.D) <= AngTol ? AsmMath.PointToLine(x.P, x.D, y.P) : null;
        if (Pick(a, b, IsPoint, IsLine, out x, out y)) return AsmMath.PointToLine(y.P, y.D, x.P);
        return null;
    }

    /// <summary>A limit mate: the distance or angle it holds now lies between its limits (either sense of an angle).</summary>
    public static List<string> Range(string type, AsmGeo a, AsmGeo b, double min, double max, List<string> checks)
    {
        var problems = new List<string>();
        bool angular = type == "angle";
        if (Measure(type, a, b) is not double got)
        {
            checks.Add($"limit {type} not checked for {a.What}/{b.What}");
            return problems;
        }
        double tol = angular ? AngTol : PosTol;
        bool inside = got >= min - tol && got <= max + tol || angular && Math.PI - got >= min - tol && Math.PI - got <= max + tol;
        string show = angular ? $"{Deg(got)}°" : $"{Mm(got)} mm";
        string range = angular ? $"{Deg(min)}..{Deg(max)}°" : $"{Mm(min)}..{Mm(max)} mm";
        if (inside) checks.Add($"{type} {show}, within the limits {range}");
        else problems.Add($"the {type} is {show}, outside the limits {range}");
        return problems;
    }

    /// <summary>S254: how two planes stand about a symmetry plane: aligned when the mirror image of a's normal points b's way.</summary>
    public static bool SymmetricAligned(AsmGeo a, AsmGeo b, AsmGeo plane)
    {
        var n = plane.D.Normalized();
        return (a.D - n * (2 * a.D.Dot(n))).Dot(b.D) >= 0;
    }

    /// <summary>Symmetric: b is the mirror image of a in the symmetry plane (planes, axes and points).</summary>
    public static List<string> Symmetric(AsmGeo a, AsmGeo b, AsmGeo plane, List<string> checks)
    {
        var problems = new List<string>();
        if (!IsPlane(plane)) { checks.Add("symmetry not checked (the symmetry entity is not a plane)"); return problems; }
        var n = plane.D.Normalized();
        Vec3 Mirror(Vec3 p) => p - n * (2 * (p - plane.P).Dot(n));
        Vec3 MirrorDir(Vec3 v) => v - n * (2 * v.Dot(n));
        if (a.Kind != b.Kind) { checks.Add($"symmetry not checked for {a.What}/{b.What}"); return problems; }
        switch (a.Kind)
        {
            case 'p':
            {
                var mp = Mirror(a.P);
                var md = MirrorDir(a.D);
                double ang = AsmMath.LineAngle(md, b.D), off = Math.Abs(AsmMath.PointToPlane(b.P, b.D.Normalized(), mp));
                if (ang > AngTol || off > PosTol) problems.Add($"the mirror image of the first plane is {Deg(ang)}° and {Mm(off)} mm off the second");
                else checks.Add("the planes are mirror images in the symmetry plane");
                break;
            }
            case 'l' or 'a':
            {
                var mp = Mirror(a.P);
                var md = MirrorDir(a.D);
                double ang = AsmMath.LineAngle(md, b.D), off = AsmMath.PointToLine(b.P, b.D.Normalized(), mp);
                if (ang > AngTol || off > PosTol) problems.Add($"the mirror image of the first axis is {Deg(ang)}° and {Mm(off)} mm off the second");
                else checks.Add("the axes are mirror images in the symmetry plane");
                break;
            }
            case 'v' or 's':
            {
                double off = Mirror(a.P).DistanceTo(b.P);
                if (off > PosTol) problems.Add($"the mirror image of the first point is {Mm(off)} mm from the second");
                else checks.Add("the points are mirror images in the symmetry plane");
                break;
            }
            default:
                checks.Add($"symmetry not checked for {a.What}/{b.What}");
                break;
        }
        return problems;
    }

    /// <summary>Width (centred): the tab faces c, d sit centred between the width faces a, b (all parallel planes).</summary>
    public static List<string> Width(AsmGeo a, AsmGeo b, AsmGeo c, AsmGeo d, List<string> checks)
    {
        var problems = new List<string>();
        if (!(IsPlane(a) && IsPlane(b) && IsPlane(c) && IsPlane(d)))
        {
            checks.Add("width not checked (all four entities must be planar)");
            return problems;
        }
        var n = a.D.Normalized();
        foreach (var (g, name) in new[] { (b, "second width face"), (c, "first tab face"), (d, "second tab face") })
            if (AsmMath.LineAngle(n, g.D) > AngTol) { problems.Add($"the {name} is {Deg(AsmMath.LineAngle(n, g.D))}° off the first width face"); return problems; }
        double mid1 = (n.Dot(a.P) + n.Dot(b.P)) / 2, mid2 = (n.Dot(c.P) + n.Dot(d.P)) / 2;
        if (Math.Abs(mid1 - mid2) > PosTol) problems.Add($"the tab's mid-plane is {Mm(Math.Abs(mid1 - mid2))} mm from the width's");
        else checks.Add("the tab is centred between the width faces");
        return problems;
    }

    private static void Coaxial(List<string> problems, List<string> checks, AsmGeo x, AsmGeo y, string what)
    {
        double ang = AsmMath.LineAngle(x.D, y.D);
        if (ang > AngTol)
        {
            problems.Add($"the {what} are {Deg(ang)}° apart");
            return;
        }
        double dist = AsmMath.PointToLine(x.P, x.D, y.P);
        if (dist > PosTol) problems.Add($"the {what} are parallel but {Mm(dist)} mm apart");
        else checks.Add($"{what} coincide");
    }

    private static void Within(List<string> problems, List<string> checks, double got, double want, string subject, string relation, string ok)
    {
        if (Math.Abs(got - want) <= PosTol) checks.Add(ok);
        else problems.Add($"{subject} {Mm(got)} mm {relation}{(want > 0 ? $", expected {Mm(want)} mm" : "")}");
    }
}
