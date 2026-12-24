using System.Globalization;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Geometry;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Verify;

namespace SolidWorksMcp.Core.Services;

/// <summary>A config_table cell: a number (a dimension or a global variable, in mm or degrees) or text (a state, property value, material or configuration).</summary>
public sealed record ConfigCell(double? Number, string? Text);

public sealed class ConfigTableRow
{
    /// <summary>The configuration; created from the configuration active at the start when it doesn't exist.</summary>
    public required string Name { get; init; }
    /// <summary>
    /// Column → cell, with design-table column names: a dimension (D1@Boss-Extrude1), $STATE@&lt;feature or component&gt;,
    /// $PRP@&lt;property&gt;, $MATERIAL (parts) and $CONFIGURATION@&lt;component&gt; (assemblies); a global variable by
    /// its name (a design table's $VALUE@&lt;name&gt;@equations is taken too).
    /// </summary>
    public required IReadOnlyDictionary<string, ConfigCell> Values { get; init; }
}

public sealed class ConfigTableRowResult
{
    public required string Configuration { get; init; }
    /// <summary>
    /// Column → value: mm or degrees for dimensions and global variables (a number without a unit as it is, an expression as
    /// its text), "suppressed"/"unsuppressed", text for the rest.
    /// </summary>
    public required IReadOnlyDictionary<string, object?> Values { get; init; }
    /// <summary>Measured with the configuration active (rows this call changed).</summary>
    public double? VolumeMm3 { get; init; }
    public double? MassKg { get; init; }
}

public sealed class ConfigTableResult : ToolResult
{
    public required string Active { get; init; }
    public required IReadOnlyList<string> Columns { get; init; }
    public required IReadOnlyList<ConfigTableRowResult> Rows { get; init; }
    /// <summary>Configurations this call created.</summary>
    public IReadOnlyList<string>? Created { get; init; }
    public IReadOnlyList<string>? Checks { get; init; }
}

public sealed partial class PropertiesService
{
    private static readonly TimeSpan TableTimeout = TimeSpan.FromSeconds(600);
    private const int MaxAutoColumns = 60;

    private enum ColKind { Dimension, State, Property, Material, ComponentConfig, Global }

    /// <summary>A resolved table column. Dimensions are looked up again by name after each rebuild (objects go stale).</summary>
    private sealed class TableColumn
    {
        public required string Name { get; init; }
        public required ColKind Kind { get; init; }
        public int DimType { get; init; }
        /// <summary>The feature, component or property name.</summary>
        public string Target { get; init; } = "";
        public bool IsComponent { get; init; }
        /// <summary>A global that was one equation for every configuration before the call: its right-hand side, for the undo.</summary>
        public string? ForAll { get; set; }
    }

    /// <summary>One configuration's change: the planned values and, for an existing configuration, what they were.</summary>
    private sealed class RowPlan
    {
        public required string Name { get; set; }
        public required Dictionary<TableColumn, object> Values { get; init; }
        public bool Created { get; set; }
        public Dictionary<TableColumn, object?> Previous { get; } = [];
        public double? Volume { get; set; }
        public double? Mass { get; set; }
    }

    /// <summary>
    /// config_table: with rows, creates or updates configurations like a design table (each row activated, set "in this
    /// configuration", rebuilt and read back; every row read again at the end without activating it); without rows, reads
    /// the table for the given columns or, by default, the ones that differ between configurations. A failure undoes the call.
    /// </summary>
    public Task<ConfigTableResult> ConfigTableAsync(string? doc, IReadOnlyList<ConfigTableRow>? rows, IReadOnlyList<string>? columns = null,
        CancellationToken ct = default) =>
        rows is { Count: > 0 }
            ? session.RunAsync("config_table", ctx => WriteTable(ctx, rows), RunOptions.Write(doc) with { Timeout = TableTimeout }, ct)
            : session.RunAsync("config_table", ctx => ReadTable(ctx, columns), RunOptions.Read(doc) with { Timeout = TableTimeout }, ct);

    // ------------------------------------------------------------------ read

    private static ConfigTableResult ReadTable(SwContext ctx, IReadOnlyList<string>? columns)
    {
        var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
        var names = ConfigNames(d);
        var unread = new Dictionary<string, List<string>>(StringComparer.Ordinal); // dimension → configurations not read
        var cols = columns is { Count: > 0 }
            ? columns.Select(c => ParseColumn(d, c, write: false)).DistinctBy(c => c.Name).ToList()
            : AutoColumns(ctx, d, names, unread);
        var rows = names.Select(n => new ConfigTableRowResult
        {
            Configuration = n,
            Values = cols.ToDictionary(c => c.Name, c =>
            {
                var v = ReadIn(d, c, n);
                if (v is null && c.Kind is ColKind.Dimension or ColKind.Global) NotRead(unread, c.Name, n);
                return Shown(c, v);
            }),
        }).ToList();
        if (unread.Count > 0) ctx.Warn(UnreadWarning(unread));
        return new ConfigTableResult { Doc = ctx.Title(d), Active = ActiveConfig(d), Columns = cols.Select(c => c.Name).ToList(), Rows = rows };
    }

    private static void NotRead(Dictionary<string, List<string>> unread, string dim, string cfg)
    {
        if (!unread.TryGetValue(dim, out var list)) unread[dim] = list = [];
        if (!list.Contains(cfg, StringComparer.Ordinal)) list.Add(cfg);
    }

    /// <summary>One sentence for the dimensions not read, grouped by the configurations they were not read in.</summary>
    private static string UnreadWarning(IReadOnlyDictionary<string, List<string>> unread)
    {
        const int MaxDims = 8;
        var groups = unread.GroupBy(kv => string.Join(", ", kv.Value.Select(c => $"'{c}'")), kv => kv.Key)
            .Select(g => $"{string.Join(", ", g.Take(MaxDims))}{(g.Count() > MaxDims ? $" and {g.Count() - MaxDims} more" : "")} in {g.Key}");
        return $"Not read in a configuration that is not active, so left empty or out of the columns that differ: {string.Join("; ", groups)}. " +
               "SOLIDWORKS gives no value there for a dimension an equation drives; config_activate one and read again.";
    }

    /// <summary>Dimensions, feature states, configuration-specific properties and the material that differ between configurations.</summary>
    private static List<TableColumn> AutoColumns(SwContext ctx, IModelDoc2 d, string[] names, Dictionary<string, List<string>> unread)
    {
        var cols = new List<TableColumn>();
        if (names.Length < 2)
        {
            foreach (var n in names)
                foreach (var p in PropNames(PropManager(d, n)))
                    cols.Add(new TableColumn { Name = $"$PRP@{p}", Kind = ColKind.Property, Target = p });
            return cols;
        }
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string active = ActiveConfig(d);
        foreach (var f in Tree.WalkAll(d))
        {
            if (Tree.SystemTypes.Contains(f.GetTypeName2())) continue;
            foreach (var di in FeatureVerifier.Dimensions(f))
            {
                if (!seen.Add(di.Name) || d.DimensionNamed(di.Name) is not { } dim) continue;
                var v = DimValuesIn(dim, names, active);
                var read = v.OfType<double>().ToList();
                for (int i = 0; i < names.Length; i++)
                    if (v[i] is null) NotRead(unread, di.Name, names[i]);
                if (read.Count > 1 && read.Max() - read.Min() > 1e-12)
                    cols.Add(new TableColumn { Name = di.Name, Kind = ColKind.Dimension, DimType = dim.GetType(), Target = di.Name });
            }
            var s = StatesIn(f, names);
            if (s.Length == names.Length && s.Distinct().Count() > 1)
                cols.Add(new TableColumn { Name = $"$STATE@{f.Name}", Kind = ColKind.State, Target = f.Name });
        }
        foreach (var g in Globals(d))
        {
            var c = new TableColumn { Name = g.Lhs, Kind = ColKind.Global, Target = g.Lhs };
            if (names.Select(n => ReadIn(d, c, n) as string ?? "").Where(t => t.Length > 0).DistinctBy(t => t.Replace(" ", "")).Count() > 1) cols.Add(c);
        }
        foreach (var p in names.SelectMany(n => PropNames(PropManager(d, n))).Distinct(StringComparer.OrdinalIgnoreCase))
            cols.Add(new TableColumn { Name = $"$PRP@{p}", Kind = ColKind.Property, Target = p });
        if (d.GetType() == (int)swDocumentTypes_e.swDocPART &&
            names.Select(n => ((IPartDoc)d).GetMaterialPropertyName2(n, out _) ?? "").Distinct().Count() > 1)
            cols.Add(new TableColumn { Name = "$MATERIAL", Kind = ColKind.Material });
        if (cols.Count > MaxAutoColumns)
        {
            ctx.Warn($"{cols.Count} columns differ; the first {MaxAutoColumns} are shown (pass 'columns' for others).");
            cols = cols.Take(MaxAutoColumns).ToList();
        }
        return cols;
    }

    // ------------------------------------------------------------------ write

    private ConfigTableResult WriteTable(SwContext ctx, IReadOnlyList<ConfigTableRow> rows)
    {
        var cure = new EquationCure(ctx);
        int warned = ctx.Op.Warnings.Count;
        try
        {
            ConfigTableResult? done;
            while ((done = WriteTable(ctx, rows, cure)) is null) // each cure runs once, so no endless round
                ctx.Op.KeepWarnings(warned); // those of the try that was undone go
            return done;
        }
        catch
        {
            cure.TitleBack(ctx.Doc);
            throw;
        }
    }

    /// <summary>
    /// Null when a global's equation failed, <paramref name="cure"/> mended the reason (S337, S343) and the call is undone: to be done
    /// once more.
    /// </summary>
    private ConfigTableResult? WriteTable(SwContext ctx, IReadOnlyList<ConfigTableRow> rows, EquationCure cure)
    {
        var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
        NoOpenSketch(ctx, d, "config_table");
        var existing = ConfigNames(d);
        var plans = Plan(ctx, d, rows, existing);
        var cols = plans.SelectMany(p => p.Values.Keys).Distinct().ToList();
        string start = ActiveConfig(d);
        foreach (var c in cols.Where(c => c.Kind == ColKind.Global)) c.ForAll = SharedText(d, c.Name);

        using var prefs = ctx.SystemPrefs();
        prefs.Toggle(SystemPrefIds.ShowErrorsEveryRebuild, false);
        var baseErrors = Errors(d);
        var checks = new List<string>();
        try
        {
            var bare = new List<string>(); // S346: rows whose mass stands on no material, said once
            foreach (var p in plans)
            {
                if (p.Created)
                {
                    Activate(d, start);
                    var made = (object?)d.AddConfiguration3(p.Name, "", "", 0) as IConfiguration; // creates and activates it
                    if (ActiveConfig(d) != p.Name)
                    {
                        string got = ConfigNames(d).FirstOrDefault(x => !existing.Contains(x, StringComparer.Ordinal) && !plans.Any(o => o.Created && o.Name == x)) ?? "";
                        if (got.Length == 0)
                            throw new SwException(ErrorCodes.FeatureFailed,
                                $"SOLIDWORKS did not create configuration '{p.Name}'{(made is null ? " (AddConfiguration3 returned nothing)" : "")}.",
                                "Try a simpler name (letters, digits, spaces, '-' and '_').");
                        ctx.Warn($"SOLIDWORKS named the new configuration '{got}' (requested '{p.Name}').");
                        p.Name = got;
                        Activate(d, got);
                    }
                }
                else
                {
                    Activate(d, p.Name);
                    foreach (var c in p.Values.Keys) p.Previous[c] = ReadActive(d, c, p.Name);
                }
                foreach (var (c, v) in p.Values) SetActive(ctx, d, c, p.Name, v);
                d.EditRebuild3();

                var bad = p.Values.Where(kv => !Same(kv.Key, ReadActive(d, kv.Key, p.Name), kv.Value)).ToList();
                if (bad.Count > 0)
                    throw new SwException(ErrorCodes.VerifyFailed,
                        $"In '{p.Name}' after the rebuild: {string.Join("; ", bad.Select(kv => $"{kv.Key.Name} reads {Fmt(kv.Key, ReadActive(d, kv.Key, p.Name))} instead of {Fmt(kv.Key, kv.Value)}"))}.",
                        "An equation, a design table or a relation may drive it; check dimension_list and equation_list.");
                if (p.Values.Where(kv => kv.Key.Kind == ColKind.Global).ToList() is { Count: > 0 } globals)
                    checks.Add($"'{p.Name}': {CheckGlobals(ctx, d, p.Name, globals)}");
                var broken = Errors(d).Except(baseErrors).ToList();
                if (broken.Count > 0)
                    throw new SwException(ErrorCodes.RebuildError,
                        $"'{p.Name}' doesn't rebuild with these values: {string.Join(", ", broken.Take(6))} fail.",
                        "Use values that fit the geometry (doc_rebuild lists the errors).");
                if (d.MassProps() is { } mp && mp.Volume > 0)
                {
                    p.Volume = mp.Volume;
                    p.Mass = mp.Mass;
                    if (d is IPartDoc part)
                    {
                        int said = ctx.Op.Warnings.Count;
                        InspectService.CheckMaterial(ctx, part, part.GetMaterialPropertyName2(p.Name, out _) is { Length: > 0 } m ? m : null,
                            mp.Mass / mp.Volume);
                        if (ctx.Op.Warnings.Count > said)
                        {
                            bare.Add(p.Name);
                            if (bare.Count > 1) ctx.Op.KeepWarnings(said);
                        }
                    }
                }
            }
            Activate(d, start);
            if (bare.Count > 0 && bare.Count < plans.Count)
                ctx.Warn($"That is so of {string.Join(", ", bare.Take(5).Select(n => $"'{n}'"))}{(bare.Count > 5 ? ", …" : "")} only, not of every row.");

            // Each value once more in its own configuration without activating it: a later row must not have changed it.
            foreach (var p in plans)
                foreach (var (c, v) in p.Values)
                {
                    if (c.IsComponent) continue; // checked while active; the inactive tree isn't read reliably
                    var now = ReadIn(d, c, p.Name);
                    if (!Same(c, now, v))
                        throw new SwException(ErrorCodes.VerifyFailed,
                            $"'{c.Name}' in '{p.Name}' reads {Fmt(c, now)} after the other rows were set (expected {Fmt(c, v)}).",
                            "The value was not stored per configuration (a linked or global value?).");
                }
            checks.Add($"each of {plans.Count} configuration(s) activated, rebuilt without new errors and read back");
            checks.Add($"every value read again per configuration with '{start}' active");
            foreach (var note in cure.Notes(d)) checks.Add($"{note}; the rows were set after that");
        }
        catch (Exception ex) when (ex is SwException || (ex is not OperationCanceledException && !ComArgs.IsDisconnect(ex)))
        {
            // Put back before the undo: in the state the old equations are refused too.
            bool again = ex is SwException { Code: ErrorCodes.FeatureFailed or ErrorCodes.VerifyFailed } && cols.Any(c => c.Kind == ColKind.Global) && cure.Try(d);
            string undone = Undo(ctx, d, plans, start);
            if (again && undone.StartsWith("Nothing was kept", StringComparison.Ordinal)) return null;
            if (ex is SwException se) throw new SwException(se.Code, se.Message + " " + undone, se.Hint);
            throw new SwException(ErrorCodes.FeatureFailed, $"config_table failed: {ex.Message} {undone}");
        }

        if (cols.Any(c => c.Kind == ColKind.Global)) ctx.NoUndoStep(); // S79 (b): an equation is no SOLIDWORKS undo step
        var colNames = cols.Select(c => c.Name).ToList();
        return new ConfigTableResult
        {
            Doc = ctx.Title(d),
            Active = ActiveConfig(d),
            Columns = colNames,
            Rows = plans.Select(p => new ConfigTableRowResult
            {
                Configuration = p.Name,
                Values = cols.Where(p.Values.ContainsKey).ToDictionary(c => c.Name, c => Shown(c, ReadIn(d, c, p.Name, p.Values[c]))),
                VolumeMm3 = p.Volume is double v ? Units.Mm3(v) : null,
                MassKg = p.Mass is double m ? Units.R(m) : null,
            }).ToList(),
            Created = plans.Where(p => p.Created).Select(p => p.Name).ToList() is { Count: > 0 } newOnes ? newOnes : null,
            Checks = checks,
        };
    }

    /// <summary>Validates every row and cell before anything changes.</summary>
    private static List<RowPlan> Plan(SwContext ctx, IModelDoc2 d, IReadOnlyList<ConfigTableRow> rows, string[] existing)
    {
        var cols = new Dictionary<string, TableColumn>(StringComparer.OrdinalIgnoreCase);
        var plans = new List<RowPlan>();
        MaterialCatalog.Catalog? cat = null;
        foreach (var r in rows)
        {
            string name = (r?.Name ?? "").Trim();
            if (name.Length == 0) throw SwException.InvalidArgument("Every row needs a 'name' (the configuration).");
            if (name.Any(char.IsControl)) throw SwException.InvalidArgument($"'{name}' contains control characters.");
            if (plans.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw SwException.InvalidArgument($"Configuration '{name}' is listed twice.");
            if (r!.Values is not { Count: > 0 })
                throw SwException.InvalidArgument($"Row '{name}' has no values.", "e.g. {name:'Long', values:{'D1@Boss-Extrude1':40}}.");
            string? have = existing.FirstOrDefault(x => x.Equals(name, StringComparison.OrdinalIgnoreCase));
            var values = new Dictionary<TableColumn, object>();
            foreach (var (key, cell) in r.Values)
            {
                var c = cols.TryGetValue(key.Trim(), out var known) ? known : ParseColumn(d, key);
                c = cols.Values.FirstOrDefault(x => x.Name == c.Name) ?? c; // "bolt<1>" and "bolt-1" are one column
                cols[key.Trim()] = c;
                if (values.Keys.Any(x => x.Name == c.Name)) throw SwException.InvalidArgument($"Row '{name}' sets '{c.Name}' twice.");
                if (c.Kind == ColKind.Material) cat ??= LoadCatalog(ctx);
                values[c] = c.Kind == ColKind.Global ? PlanGlobal(d, c, cell, name, have ?? ActiveConfig(d)) : PlanCell(d, c, cell, name, cat);
            }
            plans.Add(new RowPlan { Name = have ?? name, Values = values, Created = have is null });
        }
        return plans;
    }

    /// <summary>A cell as the value SetActive writes: m/rad/count for dimensions, bool (suppressed) for states, text otherwise.</summary>
    private static object PlanCell(IModelDoc2 d, TableColumn c, ConfigCell? cell, string row, MaterialCatalog.Catalog? cat)
    {
        string where = $"'{c.Name}' in row '{row}'";
        string? text = cell?.Text?.Trim() ?? (cell?.Number is double num ? num.ToString(CultureInfo.InvariantCulture) : null);
        switch (c.Kind)
        {
            case ColKind.Dimension:
                if (cell?.Number is not double v)
                    throw SwException.InvalidArgument($"{where} needs a number in {FeatureManagementLogic.UnitOf(c.DimType)} (got '{text}').");
                return FeatureManagementLogic.ToApi(c.DimType, v, c.Name);
            case ColKind.State:
                return (text ?? "").ToUpperInvariant() switch
                {
                    "S" or "SUPPRESSED" or "SUPPRESS" => true,
                    "U" or "R" or "UNSUPPRESSED" or "UNSUPPRESS" or "RESOLVED" => false,
                    _ => throw SwException.InvalidArgument($"{where} must be \"suppressed\" or \"unsuppressed\" (or S / U), got '{text}'."),
                };
            case ColKind.Material:
                if (string.IsNullOrEmpty(text)) throw SwException.InvalidArgument($"{where} needs a material name, e.g. \"AISI 1020\".");
                if (cat is { Materials.Count: > 0 }) return PickMaterial(cat, text, null);
                return new MaterialCatalog.Entry(text, "", MaterialCatalog.ApiName(MaterialCatalog.DefaultDatabase), null);
            case ColKind.ComponentConfig:
                if (string.IsNullOrEmpty(text)) throw SwException.InvalidArgument($"{where} needs the component's configuration name.");
                var comp = Component(d, c.Target);
                var model = (object?)comp?.GetModelDoc2() as IModelDoc2;
                if (model is not null)
                {
                    var names = ConfigNames(model);
                    return names.FirstOrDefault(x => x.Equals(text, StringComparison.OrdinalIgnoreCase))
                           ?? throw new SwException(ErrorCodes.EntityNotFound, $"{where}: '{c.Target}' has no configuration '{text}'.",
                               $"Its configurations: {string.Join(", ", names.Take(20))}.");
                }
                return text;
            default:
                if (text is null) throw SwException.InvalidArgument($"{where} needs a value.");
                return text;
        }
    }

    /// <summary>A column by name; <paramref name="write"/> refuses a dimension that can't be set (driven or read-only).</summary>
    private static TableColumn ParseColumn(IModelDoc2 d, string raw, bool write = true)
    {
        string name = (raw ?? "").Trim();
        if (name.Length == 0) throw SwException.InvalidArgument("A column name is empty.");
        bool part = d.GetType() == (int)swDocumentTypes_e.swDocPART;
        if (name.StartsWith('$'))
        {
            int at = name.IndexOf('@');
            string head = (at < 0 ? name : name[..at]).Trim().ToUpperInvariant();
            string arg = at < 0 ? "" : name[(at + 1)..].Trim();
            switch (head)
            {
                case "$VALUE" when arg.EndsWith(GlobalSuffix, StringComparison.OrdinalIgnoreCase): // a design table's header for a global
                    return GlobalColumn(d, arg) ?? throw NoGlobal(d, arg[..^GlobalSuffix.Length].Trim(), dimension: false);
                case "$STATE":
                    if (arg.Length == 0) throw SwException.InvalidArgument("'$STATE@' needs a feature or component, e.g. $STATE@Fillet1.");
                    if (!part && Component(d, arg) is { } comp)
                        return new TableColumn { Name = $"$STATE@{comp.Name2}", Kind = ColKind.State, Target = comp.Name2, IsComponent = true };
                    var f = EntityResolver.FeatureByName(d, arg)
                            ?? throw new SwException(ErrorCodes.EntityNotFound, $"No feature{(part ? "" : " or component")} named '{arg}'.",
                                part ? "feature_list shows the names." : "feature_list and asm_component_list show the names.");
                    return new TableColumn { Name = $"$STATE@{f.Name}", Kind = ColKind.State, Target = f.Name };
                case "$PRP":
                    if (arg.Length == 0) throw SwException.InvalidArgument("'$PRP@' needs a property name, e.g. $PRP@PartNo.");
                    return new TableColumn { Name = $"$PRP@{arg}", Kind = ColKind.Property, Target = arg };
                case "$MATERIAL":
                    if (!part) throw SwException.InvalidArgument("$MATERIAL is for parts (an assembly's parts keep their own).");
                    return new TableColumn { Name = "$MATERIAL", Kind = ColKind.Material };
                case "$CONFIGURATION":
                    if (part) throw SwException.InvalidArgument("$CONFIGURATION@<component> is for assemblies.");
                    var c = Component(d, arg) ?? throw new SwException(ErrorCodes.EntityNotFound, $"No component named '{arg}'.",
                        "asm_component_list shows the names, e.g. bracket-1.");
                    return new TableColumn { Name = $"$CONFIGURATION@{c.Name2}", Kind = ColKind.ComponentConfig, Target = c.Name2, IsComponent = true };
                default:
                    throw SwException.InvalidArgument($"Unknown column '{name}'.",
                        "Columns: a dimension (D1@Boss-Extrude1), a global variable (its name), $STATE@<feature or component>, $PRP@<property>, $MATERIAL (parts), " +
                        "$CONFIGURATION@<component> (assemblies).");
            }
        }
        if (GlobalColumn(d, name) is { } global) return global;
        if (!name.Contains('@')) throw NoGlobal(d, name, dimension: true);
        var dim = d.DimensionNamed(name)
                  ?? throw new SwException(ErrorCodes.EntityNotFound, $"No dimension named '{name}'.",
                      "dimension_list shows the names (D1@Boss-Extrude1), equation_list the global variables; other columns start with $: " +
                      "$STATE@, $PRP@, $MATERIAL, $CONFIGURATION@.");
        string full = FeatureVerifier.ShortName(dim.FullName);
        if (write && dim.DrivenState == (int)swDimensionDrivenState_e.swDimensionDriven)
            throw SwException.InvalidArgument($"'{full}' is a driven (reference) dimension; set the driving one.");
        if (write && dim.ReadOnly)
            throw SwException.InvalidArgument($"'{full}' is read-only (a design table or link drives it).");
        return new TableColumn { Name = full, Kind = ColKind.Dimension, DimType = dim.GetType(), Target = full };
    }

    // ------------------------------------------------------------------ global variables (S65 s)

    private const string GlobalSuffix = "@equations";

    /// <summary>The document's global variables, as equation_list reads them in the active configuration.</summary>
    private static List<EquationRow> Globals(IModelDoc2 d) =>
        ReadEquations(EquationMgr(d)).Where(e => e.Global == true && !e.Lhs.Contains('@')).ToList();

    /// <summary>The column of a global variable by its name (or name@equations), null when there is none.</summary>
    private static TableColumn? GlobalColumn(IModelDoc2 d, string name)
    {
        string n = (name.EndsWith(GlobalSuffix, StringComparison.OrdinalIgnoreCase) ? name[..^GlobalSuffix.Length] : name).Trim().Trim('"').Trim();
        return n.Contains('@') || Globals(d).FirstOrDefault(e => EquationText.SameLhs(e.Lhs, n)) is not { } g ? null
            : new TableColumn { Name = g.Lhs, Kind = ColKind.Global, Target = g.Lhs };
    }

    private static SwException NoGlobal(IModelDoc2 d, string name, bool dimension)
    {
        var have = Globals(d).Select(e => e.Lhs).ToList();
        return new SwException(ErrorCodes.EntityNotFound, $"No {(dimension ? "dimension or " : "")}global variable named '{name}'.",
            (have.Count == 0 ? "The document has no global variable; equation_set makes one. " : $"Global variables: {string.Join(", ", have.Take(12))}. ") +
            "Other columns: a dimension (D1@Boss-Extrude1), $STATE@, $PRP@, $MATERIAL, $CONFIGURATION@.");
    }

    /// <summary>
    /// A global's cell as the right-hand side written: a number in the unit its present value has (mm, deg, or none), or
    /// text that is one number with its unit. A global another equation gives (an expression) and an expression in the cell
    /// are refused, as equation_set {configs:'this'} is the way to them.
    /// </summary>
    private static string PlanGlobal(IModelDoc2 d, TableColumn c, ConfigCell? cell, string row, string cfg)
    {
        string where = $"'{c.Name}' in row '{row}'";
        string now = ReadIn(d, c, cfg) as string ?? "";
        if (EquationText.Literal(now) is not { } have || (have.Unit.Length > 0 && EquationText.UnitFactor(have.Unit) is null))
            throw SwException.InvalidArgument($"{where}: in '{cfg}' \"{c.Name}\" = {now} is worked out from an expression, not set to a number.",
                $"Set the variable it uses instead, or first give it a number in '{cfg}' with equation_set {{configs:'this'}}.");
        var (lin, ang) = DocUnitFactors(d);
        bool? angle = have.Unit.Length == 0 ? null : EquationText.UnitFactor(have.Unit)!.Value.Angle;
        string text;
        if (cell?.Number is double v)
        {
            if (!double.IsFinite(v)) throw SwException.InvalidArgument($"{where} needs a finite number.");
            if (angle is null && lin != 1e-3)
                throw SwException.InvalidArgument($"{where}: \"{c.Name}\" = {now} has no unit, so a number here would be in the document's unit, not mm.",
                    $"Give the cell as text, with its unit (\"{F(v)}mm\") or, for a count, without (\"{F(v)}\").");
            text = v.ToString("0.#########", CultureInfo.InvariantCulture) + (angle switch { null => "", true => "deg", false => "mm" });
        }
        else
        {
            text = cell?.Text?.Trim() ?? "";
            if (EquationText.Literal(text) is not { } lit || (lit.Unit.Length > 0 && EquationText.UnitFactor(lit.Unit) is null))
                throw SwException.InvalidArgument($"{where} needs a number (mm or deg), or text of one number with its unit such as \"0.5in\" (got '{text}').",
                    $"An expression for one configuration: config_activate it, then equation_set {{lhs:'{c.Name}', expression, configs:'this'}}.");
            if (angle is bool a && (lit.Unit.Length == 0 ? !a : EquationText.UnitFactor(lit.Unit)!.Value.Angle != a))
                throw SwException.InvalidArgument($"{where}: \"{c.Name}\" = {now} is {(a ? "an angle" : "a length")}, '{text}' is not.",
                    a ? "Write degrees, e.g. \"30deg\"." : "Write the unit, e.g. \"12mm\", or give a number (mm).");
        }
        if (EquationRefusal.FormHint(text, ang) is { } form) throw SwException.InvalidArgument($"{where}: SOLIDWORKS does not take '{text}'.", form);
        return text;
    }

    /// <summary>
    /// A global's right-hand side in a named configuration, without activating it: for a row with a value per configuration
    /// GetConfigurationParams lists it as $VALUE@name@Equations = '=6mm (VERIFIED, S65 s), a row for all reads the same everywhere.
    /// </summary>
    private static string? GlobalIn(IModelDoc2 d, string name, string cfg)
    {
        if (cfg == ActiveConfig(d) || SharedText(d, name) is not null)
            return Globals(d).FirstOrDefault(e => EquationText.SameLhs(e.Lhs, name)) is { } row ? EquationReadback.Rhs(row.Text) : null;
        try
        {
            if (!d.ConfigurationManager.GetConfigurationParams(cfg, out object names, out object values)) return null;
            string[] n = ComArgs.Strings(names), v = ComArgs.Strings(values);
            int i = Array.FindIndex(n, x => x.Equals($"$VALUE@{name}{GlobalSuffix}", StringComparison.OrdinalIgnoreCase));
            return i < 0 || i >= v.Length ? null : v[i].Trim().TrimStart('\'').TrimStart('=').Trim();
        }
        catch (COMException ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>The right-hand side of a global that is one equation for every configuration, null for one set per configuration.</summary>
    private static string? SharedText(IModelDoc2 d, string name)
    {
        var em = EquationMgr(d);
        int at = IndexOfEquation(em, name);
        return at < 0 || em.GetConfigurationOption(at) == (int)swInConfigurationOpts_e.swThisConfiguration ? null : EquationReadback.Rhs(em.Equation[at] ?? "");
    }

    /// <summary>
    /// The globals a row set, checked with its configuration active as equation_set checks them: each evaluates to its number
    /// and every dimension it drives took the value (S271). Returns the check line; a failure throws, and the call is undone.
    /// </summary>
    private static string CheckGlobals(SwContext ctx, IModelDoc2 d, string cfg, IReadOnlyList<KeyValuePair<TableColumn, object>> globals)
    {
        var plan = globals.Select(kv => new EquationPlan(kv.Key.Name, (string)kv.Value)).ToList();
        var (lin, ang) = DocUnitFactors(d);
        List<EquationRow> now = [];
        var found = Verify();
        if (found.Any(c => c.Problems.Count > 0))
        {
            d.ForceRebuild3(false);
            found = Verify();
        }
        var problems = found.SelectMany(c => c.Problems).ToList();
        if (problems.Count > 0)
        {
            var (message, hint) = EquationReadback.VerifyFailed($"In '{cfg}': {string.Join("; ", problems)}", "", Misreads(d, now, lin, ang),
                SwStarted(ctx), OtherServers(), "Use a value every dimension it drives can take (equation_list shows what uses it).");
            throw new SwException(ErrorCodes.VerifyFailed, message.TrimEnd(), hint);
        }
        return string.Join(", ", plan.Select(p => p.Text)) +
               (found.SelectMany(c => c.Checks).Any(c => c.Contains("it drives")) ? ", the dimensions driven read back" : "");

        List<EquationCheck> Verify()
        {
            now = ReadEquations(EquationMgr(d));
            return plan.Select(p =>
            {
                var check = VerifyEquation(d, now, p, null, lin, ang, false, []);
                if (check.Row is not null) CheckDriven(d, now, plan, p, check, lin, ang);
                return check;
            }).ToList();
        }
    }

    /// <summary>A global's number as the table shows it: mm, degrees, or as written without a unit; the text of an expression.</summary>
    private static object? ShownGlobal(string text) =>
        EquationText.Literal(text) is not { } lit ? text
        : lit.Unit.Length == 0 ? lit.Value
        : EquationText.UnitFactor(lit.Unit) is not { } u ? text
        : Units.R(lit.Value * u.Factor / (u.Angle ? Math.PI / 180 : 1e-3));

    // ------------------------------------------------------------------ cells

    private void SetActive(SwContext ctx, IModelDoc2 d, TableColumn c, string cfg, object v)
    {
        switch (c.Kind)
        {
            case ColKind.Dimension:
                var dim = d.DimensionNamed(c.Name) ?? throw new SwException(ErrorCodes.EntityNotFound, $"Dimension '{c.Name}' is gone.");
                int st = dim.SetSystemValue3((double)v, (int)swSetValueInConfiguration_e.swSetValue_InThisConfiguration, ComArgs.Empty);
                if (st != (int)swSetValueReturnStatus_e.swSetValue_Successful)
                {
                    var e = FeatureManagementLogic.SetValueError(st, c.Name, FeatureManagementLogic.FromApi(c.DimType, (double)v), FeatureManagementLogic.UnitOf(c.DimType));
                    throw new SwException(e.Code, $"In '{cfg}': {e.Message}", e.Hint);
                }
                break;
            case ColKind.State when c.IsComponent:
                var comp = Component(d, c.Target) ?? throw new SwException(ErrorCodes.EntityNotFound, $"Component '{c.Target}' is gone.");
                comp.SetSuppression2((int)((bool)v ? swComponentSuppressionState_e.swComponentSuppressed : swComponentSuppressionState_e.swComponentFullyResolved));
                break;
            case ColKind.State:
                var f = EntityResolver.FeatureByName(d, c.Target) ?? throw new SwException(ErrorCodes.EntityNotFound, $"Feature '{c.Target}' is gone.");
                f.SetSuppression2((int)((bool)v ? swFeatureSuppressionAction_e.swSuppressFeature : swFeatureSuppressionAction_e.swUnSuppressFeature),
                    (int)swInConfigurationOpts_e.swThisConfiguration, ComArgs.Empty);
                break;
            case ColKind.Property:
                var mgr = PropManager(d, cfg);
                string target = FindProp(PropNames(mgr), c.Target) ?? c.Target;
                if (v is null) { mgr.Delete2(target); break; }
                int r = mgr.Add3(target, (int)swCustomInfoType_e.swCustomInfoText, (string)v, (int)swCustomPropertyAddOption_e.swCustomPropertyReplaceValue);
                if (r != 0) mgr.Add3(target, (int)swCustomInfoType_e.swCustomInfoText, (string)v, (int)swCustomPropertyAddOption_e.swCustomPropertyDeleteAndAdd);
                break;
            case ColKind.Material:
                var m = (MaterialCatalog.Entry)v;
                SetMaterialIn(ctx, d, cfg, m.Database, m.Name);
                break;
            case ColKind.ComponentConfig:
                var cc = Component(d, c.Target) ?? throw new SwException(ErrorCodes.EntityNotFound, $"Component '{c.Target}' is gone.");
                cc.ReferencedConfiguration = (string)v;
                break;
            case ColKind.Global:
                var em = EquationMgr(d); // taken now: one from before a configuration was shown keeps that one's texts
                int at = IndexOfEquation(em, c.Name);
                if (at < 0) throw new SwException(ErrorCodes.EntityNotFound, $"Global variable '{c.Name}' is gone.");
                string eq = EquationText.Build(c.Name, (string)v);
                // S339: SOLIDWORKS refuses "this configuration" (-1) where the part has one, which is all of them. The row's
                // checks read the value back.
                if (ConfigNames(d).Length == 1) em.Equation[at] = eq;
                else if (em.SetEquationAndConfigurationOption(at, eq, (int)swInConfigurationOpts_e.swThisConfiguration, null) < 0 &&
                    !EquationText.SameText(em.Equation[at] ?? "", eq))
                {
                    var (why, hint) = EquationText.Refused(c.Name, (string)v, false, SwStarted(ctx), OtherServers(), DocUnitFactors(d).Angular, DottedTitle(ctx, d));
                    throw new SwException(ErrorCodes.FeatureFailed, $"In '{cfg}' SOLIDWORKS rejected the equation {eq}{why}", hint);
                }
                break;
        }
    }

    /// <summary>
    /// Sets the material of one configuration and of no other. On SOLIDWORKS 2023 SetMaterialPropertyName2 with a
    /// configuration's name reaches other configurations too: the active one when another is named, and the rest when
    /// the active one is named (their mass shows it once they are activated, the name read back not always). Two
    /// measures, which together held against each configuration's mass: with other configurations present the call is
    /// made while another one is active, and the others are read before and after, one that changed given back what
    /// it had. One that can't be put back is warned about.
    /// </summary>
    private static void SetMaterialIn(SwContext ctx, IModelDoc2 d, string cfg, string db, string name)
    {
        var part = (IPartDoc)d;
        var others = new List<(string Name, string Material, string Db)>();
        foreach (var n in ConfigNames(d))
        {
            if (n.Equals(cfg, StringComparison.OrdinalIgnoreCase)) continue;
            string had = part.GetMaterialPropertyName2(n, out string hadDb) ?? "";
            others.Add((n, had, hadDb ?? ""));
        }
        string active = ActiveConfig(d);
        bool away = others.Count > 0 && active.Equals(cfg, StringComparison.OrdinalIgnoreCase);
        if (away) Activate(d, others[0].Name);
        try { SetMaterialName(part, cfg, db, name); }
        finally { if (away) Activate(d, active); }
        var stuck = new List<string>();
        foreach (var o in others)
        {
            if ((part.GetMaterialPropertyName2(o.Name, out _) ?? "") == o.Material) continue;
            SetMaterialName(part, o.Name, o.Db, o.Material);
            if ((part.GetMaterialPropertyName2(o.Name, out _) ?? "") != o.Material) stuck.Add(o.Name);
        }
        // Putting the others back must not have taken the material from this one.
        if (stuck.Count == 0 && others.Count > 0 && (part.GetMaterialPropertyName2(cfg, out _) ?? "") != name)
        {
            SetMaterialName(part, cfg, db, name);
            stuck.AddRange(others.Where(o => (part.GetMaterialPropertyName2(o.Name, out _) ?? "") != o.Material).Select(o => o.Name));
        }
        if (stuck.Count > 0)
            ctx.Warn($"SOLIDWORKS also set the material '{name}' in {string.Join(", ", stuck.Select(x => $"'{x}'"))}, " +
                     $"not only in '{cfg}', and it could not be put back there (set each one's material to keep them apart).");
    }

    /// <summary>A value in the active configuration, as SetActive takes it (null: a missing property or component).</summary>
    private static object? ReadActive(IModelDoc2 d, TableColumn c, string cfg) => c.Kind switch
    {
        ColKind.Dimension => d.DimensionNamed(c.Name) is { } dim ? Safe(() => dim.SystemValue) : null,
        ColKind.State when c.IsComponent => Component(d, c.Target)?.GetSuppression2() is int s ? s == (int)swComponentSuppressionState_e.swComponentSuppressed : null,
        ColKind.State => EntityResolver.FeatureByName(d, c.Target) is { } f ? f.SuppressionStates((int)swInConfigurationOpts_e.swThisConfiguration).FirstOrDefault() : null,
        ColKind.ComponentConfig => Component(d, c.Target)?.ReferencedConfiguration,
        _ => ReadIn(d, c, cfg),
    };

    /// <summary>A value in a named configuration without activating it; components through that configuration's tree.</summary>
    private static object? ReadIn(IModelDoc2 d, TableColumn c, string cfg, object? hint = null)
    {
        switch (c.Kind)
        {
            case ColKind.Dimension:
                return d.DimensionNamed(c.Name) is { } dim && DimValuesIn(dim, [cfg], ActiveConfig(d)) is [double v] ? v : null;
            case ColKind.State when !c.IsComponent:
                return EntityResolver.FeatureByName(d, c.Target) is { } f && StatesIn(f, [cfg]) is [bool s] ? s : null;
            case ColKind.Property:
                var mgr = PropManager(d, cfg);
                return FindProp(PropNames(mgr), c.Target) is { } p ? ReadProp(mgr, p)?.Value : null;
            case ColKind.Global:
                return GlobalIn(d, c.Name, cfg);
            case ColKind.Material:
                string m = ((IPartDoc)d).GetMaterialPropertyName2(cfg, out string db) ?? "";
                return m.Length == 0 ? null : hint is MaterialCatalog.Entry e && e.Name == m ? e : new MaterialCatalog.Entry(m, "", db ?? "", null);
            default:
                var comp = ComponentIn(d, cfg, c.Target);
                if (comp is null) return null;
                return c.Kind == ColKind.ComponentConfig ? comp.ReferencedConfiguration
                    : comp.GetSuppression2() == (int)swComponentSuppressionState_e.swComponentSuppressed;
        }
    }

    private static bool Same(TableColumn c, object? actual, object expected) => (c.Kind, actual, expected) switch
    {
        (ColKind.Dimension, double a, double e) => FeatureManagementLogic.SameApi(c.DimType, a, e),
        (ColKind.State, bool a, bool e) => a == e,
        (ColKind.Material, MaterialCatalog.Entry a, MaterialCatalog.Entry e) => a.Name == e.Name,
        (ColKind.Global, string a, string e) => EquationText.SameText(a, e),
        (ColKind.Property or ColKind.ComponentConfig, string a, string e) => string.Equals(a.Trim(), e.Trim(), StringComparison.OrdinalIgnoreCase),
        _ => false,
    };

    /// <summary>The value as the result shows it: mm/deg/count, "suppressed"/"unsuppressed", text.</summary>
    private static object? Shown(TableColumn c, object? v) => (c.Kind, v) switch
    {
        (ColKind.Dimension, double a) => FeatureManagementLogic.FromApi(c.DimType, a),
        (ColKind.State, bool s) => s ? "suppressed" : "unsuppressed",
        (ColKind.Material, MaterialCatalog.Entry e) => e.Name,
        (ColKind.Global, string t) => ShownGlobal(t),
        (_, null) => null,
        _ => v.ToString(),
    };

    private static string Fmt(TableColumn c, object? v) => c.Kind == ColKind.Global ? v as string ?? "(none)" : Shown(c, v) switch
    {
        null => "(none)",
        double x => $"{F(x)} {FeatureManagementLogic.UnitOf(c.DimType)}",
        var s => $"'{s}'",
    };

    private static double[] ValuesIn(IDimension dim, string[] cfgs)
    {
        try { return ComArgs.Doubles((object?)dim.GetSystemValue3((int)swInConfigurationOpts_e.swSpecifyConfiguration, cfgs)); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return []; }
    }

    /// <summary>
    /// A dimension's value per configuration, null where SOLIDWORKS gives none: for a dimension an equation drives (a global
    /// set per configuration) GetSystemValue3 with another configuration named gives 0 and GetValue3 the active one's value,
    /// reopened or not, rebuilt or not; only activating it reads it (S263). A driving dimension is never 0.
    /// </summary>
    private static double?[] DimValuesIn(IDimension dim, string[] cfgs, string active)
    {
        var raw = ValuesIn(dim, cfgs);
        bool driven = Safe(() => dim.DrivenState) == (int)swDimensionDrivenState_e.swDimensionDriven;
        return cfgs.Select((n, i) =>
            n == active ? (raw.Length == cfgs.Length ? raw[i] : Safe(() => dim.SystemValue))
            : raw.Length != cfgs.Length || driven || raw[i] == 0 ? null : (double?)raw[i]).ToArray();
    }

    private static bool[] StatesIn(IFeature f, string[] cfgs)
    {
        try { return SwExt.Bools((object?)f.IsSuppressed2((int)swInConfigurationOpts_e.swSpecifyConfiguration, cfgs)); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return []; }
    }

    private static double? Safe(Func<double> read)
    {
        try { return read(); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>A top-level component by name ("bracket-1"; the design-table form "bracket&lt;1&gt;" too).</summary>
    private static IComponent2? Component(IModelDoc2 d, string name)
    {
        if (d is not IAssemblyDoc asm) return null;
        string n = name.Trim();
        if (n.EndsWith('>') && n.LastIndexOf('<') is int lt and > 0) n = $"{n[..lt]}-{n[(lt + 1)..^1]}";
        try { return EntityResolver.ComponentByName(asm, n); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>A top-level component as a given configuration has it (its root component's children).</summary>
    private static IComponent2? ComponentIn(IModelDoc2 d, string cfg, string name)
    {
        if ((object?)d.GetConfigurationByName(cfg) is not IConfiguration conf) return null;
        if ((object?)conf.GetRootComponent3(true) is not IComponent2 root) return null;
        return ComArgs.Objects<IComponent2>((object?)root.GetChildren())
            .FirstOrDefault(x => string.Equals(x.Name2, name, StringComparison.OrdinalIgnoreCase));
    }

    private static void Activate(IModelDoc2 d, string cfg)
    {
        if (ActiveConfig(d) == cfg) return;
        d.ShowConfiguration2(cfg);
        if (ActiveConfig(d) != cfg)
            throw new SwException(ErrorCodes.VerifyFailed, $"Configuration '{cfg}' could not be activated ('{ActiveConfig(d)}' is active).",
                "A modal dialog may have interrupted it (dialog_list).");
    }

    /// <summary>Names of the features with rebuild errors (not warnings) in the active configuration.</summary>
    private static HashSet<string> Errors(IModelDoc2 d) =>
        d.Extension.WhatsWrong().Where(x => !x.Warning).Select(x => x.Feature.Name).ToHashSet(StringComparer.Ordinal);

    /// <summary>Deletes the configurations this call created and puts the previous values back; a sentence for the error.</summary>
    private string Undo(SwContext ctx, IModelDoc2 d, List<RowPlan> plans, string start)
    {
        var problems = new List<string>();
        try { Activate(d, start); }
        catch (SwException) { problems.Add($"'{start}' could not be activated again"); }
        foreach (var p in plans.Where(p => p.Created && ConfigNames(d).Contains(p.Name, StringComparer.Ordinal)))
            if (!d.DeleteConfiguration2(p.Name)) problems.Add($"'{p.Name}' could not be deleted");
        foreach (var p in plans.Where(p => !p.Created && p.Previous.Count > 0))
        {
            try
            {
                Activate(d, p.Name);
                foreach (var (c, v) in p.Previous)
                    if (v is not null || c.Kind == ColKind.Property) SetActive(ctx, d, c, p.Name, v!);
                d.EditRebuild3();
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { problems.Add($"'{p.Name}' was not fully restored ({ex.Message})"); }
        }
        // A global that was one equation for every configuration is made one again.
        foreach (var c in plans.SelectMany(p => p.Values.Keys).Distinct().Where(c => c.ForAll is not null))
        {
            var em = EquationMgr(d);
            if (IndexOfEquation(em, c.Name) is var at and >= 0) em.Equation[at] = EquationText.Build(c.Name, c.ForAll!);
            if (SharedText(d, c.Name) is not { } t || !EquationText.SameText(t, c.ForAll!)) problems.Add($"\"{c.Name}\" was not put back to {c.ForAll}");
        }
        try { Activate(d, start); d.EditRebuild3(); }
        catch (SwException) { problems.Add($"'{start}' could not be activated again"); }
        return problems.Count == 0 ? "Nothing was kept: new configurations were deleted and changed values restored."
            : $"Undo incomplete: {string.Join("; ", problems)}.";
    }

    // ------------------------------------------------------------------ display states

    /// <summary>The active configuration's display states, the active one first (IConfiguration.GetDisplayStates).</summary>
    private static string[] DisplayStates(IModelDoc2 d)
    {
        if (d.ConfigurationManager?.ActiveConfiguration is not IConfiguration conf) return [];
        try { return ComArgs.Strings((object?)conf.GetDisplayStates()); }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { return []; }
    }

    /// <summary>config_add / config_activate / config_delete with kind display_state, on the active configuration.</summary>
    public Task<ConfigChangeResult> DisplayStateAsync(string? doc, string action, string name, bool activate = true, CancellationToken ct = default) =>
        session.RunAsync($"config_{action}", ctx =>
        {
            string n = (name ?? "").Trim();
            if (n.Length == 0 || n.Any(char.IsControl)) throw SwException.InvalidArgument("'name' is required (the display state's name).");
            var d = ctx.DocOfType(swDocumentTypes_e.swDocPART, swDocumentTypes_e.swDocASSEMBLY);
            var conf = d.ConfigurationManager?.ActiveConfiguration
                       ?? throw new SwException(ErrorCodes.NotSupported, "The document has no active configuration.");
            var before = DisplayStates(d);
            string previous = before.FirstOrDefault() ?? "";
            string? have = before.FirstOrDefault(x => x == n) ?? before.FirstOrDefault(x => x.Equals(n, StringComparison.OrdinalIgnoreCase));
            string? message = null;
            switch (action)
            {
                case "add":
                    if (have is not null)
                        throw SwException.InvalidArgument($"Display state '{have}' already exists in '{conf.Name}'.", "Activate it with config_activate {kind:'display_state'}.");
                    bool made = conf.CreateDisplayState(n);
                    if (!DisplayStates(d).Contains(n, StringComparer.Ordinal))
                        throw new SwException(ErrorCodes.FeatureFailed, $"SOLIDWORKS did not create display state '{n}' (CreateDisplayState returned {made}).",
                            "Try a simpler name.");
                    string want = activate ? n : previous;
                    if (DisplayStates(d).FirstOrDefault() != want) conf.ApplyDisplayState(want);
                    if (DisplayStates(d).FirstOrDefault() != want) ctx.Warn($"'{n}' was created, but '{want}' is not the active display state.");
                    if (!activate) message = $"Created '{n}'; '{previous}' stays active.";
                    break;
                case "activate":
                    string target = have ?? throw NoDisplayState(n, conf.Name, before);
                    if (target == previous) { message = $"'{target}' was already active."; n = target; break; }
                    bool ok = conf.ApplyDisplayState(target);
                    if (DisplayStates(d).FirstOrDefault() != target)
                        throw new SwException(ErrorCodes.VerifyFailed,
                            $"'{target}' did not become the active display state (ApplyDisplayState returned {ok}; '{DisplayStates(d).FirstOrDefault()}' is active).");
                    n = target;
                    break;
                default:
                    string gone = have ?? throw NoDisplayState(n, conf.Name, before);
                    if (gone == previous)
                        throw SwException.InvalidArgument($"'{gone}' is the active display state, which SOLIDWORKS can't delete.",
                            "Activate another one first (config_activate {kind:'display_state'}).");
                    bool del = conf.DeleteDisplayState(gone);
                    if (DisplayStates(d).Contains(gone, StringComparer.Ordinal))
                        throw new SwException(del ? ErrorCodes.VerifyFailed : ErrorCodes.FeatureFailed,
                            $"Display state '{gone}' still exists (DeleteDisplayState returned {del}).");
                    message = $"Deleted '{gone}'.";
                    n = gone;
                    break;
            }
            var now = DisplayStates(d);
            bool readOnly = ctx.DocEntry.ReadOnly; // S250: 'activate' only, the others are refused there
            if (readOnly) message = OwnerWording.SwitchedReadOnly(n, message);
            return new ConfigChangeResult
            {
                Doc = ctx.Title(d), Configuration = conf.Name, Active = ActiveConfig(d), Configurations = ConfigNames(d),
                DisplayState = n, ActiveDisplayState = now.FirstOrDefault(), PreviousDisplayState = previous, DisplayStates = now, Message = message,
                Dirty = readOnly ? d.GetSaveFlag() : null,
            };
        }, action == "activate" ? RunOptions.Switch(doc) : RunOptions.Write(doc), ct);

    private static SwException NoDisplayState(string name, string cfg, string[] have) =>
        new(ErrorCodes.EntityNotFound, $"No display state named '{name}' in '{cfg}'.", $"Display states: {string.Join(", ", have)}.");

    // ------------------------------------------------------------------ SpeedPak

    /// <summary>
    /// config_add {kind:"speedpak"}: IConfigurationManager.AddSpeedPak2 on the active assembly configuration (geometry, all
    /// faces, no whole bodies). Verified: the new configuration is listed and IConfiguration.IsSpeedPak.
    /// </summary>
    public Task<ConfigChangeResult> SpeedPakAsync(string? doc, CancellationToken ct = default) =>
        session.RunAsync("config_add", ctx =>
        {
            var d = ctx.DocOfType(swDocumentTypes_e.swDocASSEMBLY);
            NoOpenSketch(ctx, d, "config_add");
            var names = ConfigNames(d);
            string previous = ActiveConfig(d);
            var made = (object?)d.ConfigurationManager.AddSpeedPak2(1, 1.0) as IConfiguration;
            var after = ConfigNames(d);
            var added = after.Where(x => !names.Contains(x, StringComparer.Ordinal)).ToList();
            string name = made?.Name ?? added.FirstOrDefault()
                          ?? throw new SwException(ErrorCodes.FeatureFailed, "SOLIDWORKS made no SpeedPak configuration.",
                              "SpeedPak needs a saved assembly with resolved components.");
            var conf = (object?)d.GetConfigurationByName(name) as IConfiguration;
            if (conf is null || !conf.IsSpeedPak())
                throw new SwException(ErrorCodes.VerifyFailed, $"'{name}' is not a SpeedPak configuration.");
            return new ConfigChangeResult
            {
                Doc = ctx.Title(d), Configuration = name, Active = ActiveConfig(d), Previous = previous, Configurations = after,
                Message = $"SpeedPak '{name}' (all faces, no whole bodies) for '{previous}'; activate it to work with the light version.",
            };
        }, RunOptions.Write(doc) with { Timeout = TimeSpan.FromSeconds(300) }, ct);
}
