using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using SolidWorksMcp.Server.Hosting;

namespace SolidWorksMcp.Server.Tools;

[McpServerToolType, Toolset("properties")]
public sealed class PropertiesTools(SwSession session)
{
    private const string DocArg = "Document (handle, title or path); default: the target.";
    private readonly PropertiesService _svc = new(session);

    // ------------------------------------------------------------------ materials

    [McpServerTool(Name = "material_list", Title = "List materials", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Installed materials of the SOLIDWORKS databases: name, classification, database and density (kg/m³). " +
                 "Use the exact name with material_set. databases lists every database without a filter or on a miss, else those the filter reaches.")]
    public async Task<string> MaterialList(
        [Description("Case-insensitive substring of the name, classification or database, e.g. \"steel\" or \"6061\".")] string? filter = null,
        [Description("Maximum rows (1-1000).")] int limit = 100,
        [Description("Rows to skip (paging).")] int offset = 0,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.MaterialListAsync(filter, limit, offset, cancellationToken));

    [McpServerTool(Name = "material_set", Title = "Set material", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Assigns a material to the part, or to some of its bodies, e.g. \"AISI 1020\", \"6061 Alloy\", \"ABS\". The name is checked against " +
                 "the installed databases first (a miss lists the closest ones). Verified: the material reads back, the mass has its density and the part " +
                 "or body its appearance; colors set over the part's stay, with a warning. Returns the previous one and the mass.")]
    public Task<string> MaterialSet(
        IProgress<ProgressNotificationValue> progress,
        [Description("Name from material_list.")] string name,
        [Description("Its database (default: the one that has the name).")] string? database = null,
        [Description("Configuration (default: the active one). A named one is set alone: the others keep their material, or none.")] string? configuration = null,
        [Description("Only these solid bodies, whatever the part's material, now or set later; name \"\" gives them the part's again.")] EntityRef[]? bodies = null,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.MaterialSetAsync(doc, name, database, configuration, bodies, cancellationToken), progress, "material_set");

    [McpServerTool(Name = "material_add", Title = "Add a custom material", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Adds a custom material (density, E, ν; optionally G, yield and tensile strength, thermal properties) to SOLIDWORKS' " +
                 "own \"Custom Materials\" library (or another library in the custom material folder), so material_set {name, database} and " +
                 "the simulations can use it. A material this server didn't write is never replaced, and a library it didn't create is " +
                 "copied aside (backup) before its first write. Verified: the library reads back with every value and its other materials " +
                 "unchanged, and material_list lists it.")]
    public Task<string> MaterialAdd(
        IProgress<ProgressNotificationValue> progress,
        [Description("Material name.")] string name,
        [Description("Density, kg/m³.")] double densityKgM3,
        [Description("Elastic modulus E, GPa.")] double elasticModulusGpa,
        [Description("Poisson's ratio ν.")] double poissonRatio,
        [Description("Shear modulus G, GPa (default E/(2(1+ν))).")] double? shearModulusGpa = null,
        [Description("Yield strength, MPa (factor of safety).")] double? yieldMpa = null,
        [Description("Tensile strength, MPa.")] double? tensileMpa = null,
        [Description("Thermal conductivity, W/(m·K).")] double? thermalConductivityWmK = null,
        [Description("Specific heat, J/(kg·K).")] double? specificHeatJkgK = null,
        [Description("Thermal expansion, 1/K.")] double? thermalExpansionPerK = null,
        [Description("Category shown in the material tree (default solidworks-mcp).")] string? classification = null,
        [Description("Library name (default Custom Materials).")] string? database = null,
        [Description("Replace a material of that name that this server wrote.")] bool overwrite = false,
        CancellationToken cancellationToken = default) =>
        Output.Json(_svc.MaterialAddAsync(new MaterialAddRequest
        {
            Name = name, DensityKgM3 = densityKgM3, ElasticModulusGpa = elasticModulusGpa, PoissonRatio = poissonRatio, ShearModulusGpa = shearModulusGpa,
            YieldMpa = yieldMpa, TensileMpa = tensileMpa, ThermalConductivityWmK = thermalConductivityWmK, SpecificHeatJkgK = specificHeatJkgK,
            ThermalExpansionPerK = thermalExpansionPerK, Classification = classification, Database = database, Overwrite = overwrite,
        }, cancellationToken), progress, "material_add");

    // ------------------------------------------------------------------ custom properties

    [McpServerTool(Name = "prop_list", Title = "List custom properties", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Custom properties (File > Properties): name, raw value, resolved value (when different, e.g. a linked dimension; numbers " +
                 "in the Windows locale) and type. File level by default, or one configuration's.")]
    public async Task<string> PropList(
        [Description("Configuration for configuration-specific properties (default: file level).")] string? configuration = null,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.PropListAsync(doc, configuration, cancellationToken));

    [McpServerTool(Name = "prop_set", Title = "Set custom property", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Adds or replaces a custom property. Text values may link to a dimension, e.g. \"\\\"D1@Boss-Extrude1\\\"\". " +
                 "Verified by reading the value and type back (on a mismatch the previous state is restored). Returns the previous value.")]
    public async Task<string> PropSet(
        [Description("Property name, e.g. \"PartNo\".")] string name,
        [Description("Value, e.g. \"ACME-001\"; number: \"12.5\"; yesno: \"Yes\"; date: \"2026-10-22\".")] string value,
        [Description("Configuration for a configuration-specific property (default: file level).")] string? configuration = null,
        [Description("text | number | date | yesno")] string type = "text",
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.PropSetAsync(doc, name, value, configuration, type, cancellationToken));

    [McpServerTool(Name = "prop_delete", Title = "Delete custom property", ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Deletes a custom property and verifies it is gone. Returns what was deleted.")]
    public async Task<string> PropDelete(
        [Description("Property name.")] string name,
        [Description("Configuration for a configuration-specific property (default: file level).")] string? configuration = null,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.PropDeleteAsync(doc, name, configuration, cancellationToken));

    // ------------------------------------------------------------------ equations

    [McpServerTool(Name = "equation_list", Title = "List equations", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Equations and global variables: index, text, left-hand side, value (as SOLIDWORKS evaluates it, document units) " +
                 "and whether it is a global variable.")]
    public async Task<string> EquationList(
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.EquationListAsync(doc, cancellationToken));

    [McpServerTool(Name = "equation_set", Title = "Set equation", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Creates or updates the equation of a global variable (lhs W) or a dimension (lhs D1@Boss-Extrude1). Write units: " +
                 "bare numbers are document units (a length without one warns). Unknown names and circular references are refused. Rebuilds, " +
                 "then verifies the value and the driven dimension; rolled back on failure. " +
                 "Several at once with 'equations': one rebuild, each verified, all rolled back if one fails; a row may use a variable " +
                 "another row creates. Returns the previous equation(s) and, for a part, volumeDeltaMm3 and model: read bodies, a value " +
                 "can split the body.")]
    public Task<string> EquationSet(
        IProgress<ProgressNotificationValue> progress,
        [Description("Left-hand side without quotes: a global variable (W) or a dimension (D1@Sketch1). With 'expression', for one equation.")] string? lhs = null,
        [Description("Right-hand side, e.g. 60mm or \"W\" / 2 + 5mm; names in double quotes.")] string? expression = null,
        [Description("Several equations instead of lhs / expression, e.g. [{lhs:'W', expression:'60mm'}].")] EquationInput[]? equations = null,
        [Description("true: full rows, not lhs/value/previousValue.")] bool equationDetail = false,
        [Description("all | this (the active configuration)")] string configs = "all",
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        equations is null
            ? Output.Json(_svc.EquationSetAsync(doc, lhs, expression, configs, cancellationToken), progress, "equation_set")
            : Output.Json(_svc.EquationSetManyAsync(doc, equations, lhs, expression, configs, cancellationToken), progress, "equation_set", equationDetail);

    [McpServerTool(Name = "equation_delete", Title = "Delete equation", ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Deletes the equation of a left-hand side (a global variable, or a dimension's driving equation; the dimension stays), " +
                 "or of several with 'equations' (one rebuild). Refuses a global variable other equations use, unless they go too. " +
                 "Nothing is deleted if one is missing. Rebuilds and verifies they are gone.")]
    public Task<string> EquationDelete(
        IProgress<ProgressNotificationValue> progress,
        [Description("Left-hand side without quotes: W or D1@Sketch1.")] string? lhs = null,
        [Description("Several left-hand sides instead of lhs, e.g. ['D1@Sketch1', 'W'].")] string[]? equations = null,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        equations is null
            ? Output.Json(_svc.EquationDeleteAsync(doc, lhs, cancellationToken), progress, "equation_delete")
            : Output.Json(_svc.EquationDeleteManyAsync(doc, equations, lhs, cancellationToken), progress, "equation_delete");

    // ------------------------------------------------------------------ configurations

    [McpServerTool(Name = "config_list", Title = "List configurations", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Configurations of the part or assembly, the active one, and the active configuration's display states (active first).")]
    public async Task<string> ConfigList(
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.ConfigListAsync(doc, cancellationToken));

    [McpServerTool(Name = "config_add", Title = "Add configuration", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Adds a configuration and activates it (activate=false keeps the current one active); kind display_state: a display " +
                 "state of the active configuration; kind speedpak: a SpeedPak of the active assembly configuration (name not used). " +
                 "Verified by listing and by the active one; returns the previously active one.")]
    public Task<string> ConfigAdd(
        IProgress<ProgressNotificationValue> progress,
        [Description("New configuration (or display state) name.")] string name,
        [Description("Make it the active one.")] bool activate = true,
        [Description(KindArg + " Also speedpak.")] string kind = "configuration",
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default)
    {
        async Task<ConfigChangeResult> Run() =>
            (kind ?? "").Trim().Equals("speedpak", StringComparison.OrdinalIgnoreCase) ? await _svc.SpeedPakAsync(doc, cancellationToken)
            : DisplayState(kind) ? await _svc.DisplayStateAsync(doc, "add", name, activate, cancellationToken)
            : await _svc.ConfigAddAsync(doc, name, activate, cancellationToken);
        return Output.Json(Run(), progress, "config_add");
    }

    [McpServerTool(Name = "config_activate", Title = "Activate configuration", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Makes a configuration active, or with kind display_state a display state of the active configuration; also on a " +
                 "document opened readOnly. Verified; returns the one active before.")]
    public Task<string> ConfigActivate(
        IProgress<ProgressNotificationValue> progress,
        [Description("Configuration (or display state) name; config_list shows them.")] string name,
        [Description(KindArg)] string kind = "configuration",
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default)
    {
        async Task<ConfigChangeResult> Run() => DisplayState(kind)
            ? await _svc.DisplayStateAsync(doc, "activate", name, true, cancellationToken)
            : await _svc.ConfigActivateAsync(doc, name, cancellationToken);
        return Output.Json(Run(), progress, "config_activate");
    }

    [McpServerTool(Name = "config_delete", Title = "Delete configuration", ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Deletes a configuration (or with kind display_state a display state) that is not active (activate another first). " +
                 "Verified by listing.")]
    public async Task<string> ConfigDelete(
        [Description("Configuration (or display state) name.")] string name,
        [Description(KindArg)] string kind = "configuration",
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(DisplayState(kind)
            ? await _svc.DisplayStateAsync(doc, "delete", name, false, cancellationToken)
            : await _svc.ConfigDeleteAsync(doc, name, cancellationToken));

    [McpServerTool(Name = "config_table", Title = "Configuration table", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Design table without Excel: each row names a configuration (created from the active one when missing) and its values. " +
                 "Columns: a dimension 'D1@Boss-Extrude1' or global variable 'W' (mm or deg), '$STATE@Fillet1' or a component ('suppressed'/'unsuppressed'), " +
                 "'$PRP@PartNo' (text), '$MATERIAL' (parts), '$CONFIGURATION@bolt-1' (assemblies). Each is activated, rebuilt " +
                 "and read back with volume and mass; a failure undoes the call. Without rows it reads the table: the given columns, or " +
                 "those that differ.")]
    public Task<string> ConfigTable(
        IProgress<ProgressNotificationValue> progress,
        [Description("[{name:'Long', values:{'D1@Boss-Extrude1':40, '$STATE@Fillet1':'suppressed', '$PRP@PartNo':'P-40'}}]; omit to read.")]
        ConfigTableRowArg[]? rows = null,
        [Description("Columns to read when rows are omitted.")] string[]? columns = null,
        [Description(DocArg)] string? doc = null,
        CancellationToken cancellationToken = default)
    {
        async Task<ConfigTableResult> Run() =>
            await _svc.ConfigTableAsync(doc, rows?.Select(r => r.ToRow()).ToList(), columns, cancellationToken);
        return Output.Json(Run(), progress, "config_table");
    }

    private const string KindArg = "\"configuration\" (default) or \"display_state\" (of the active configuration).";

    private static bool DisplayState(string? kind) => (kind ?? "").Trim().ToLowerInvariant() switch
    {
        "" or "configuration" => false,
        "display_state" => true,
        _ => throw SwException.InvalidArgument($"kind must be \"configuration\" or \"display_state\" (got '{kind}')."),
    };

    // ------------------------------------------------------------------ appearance

    [McpServerTool(Name = "appearance_list", Title = "List appearances", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("The appearances of a part, or of an assembly's components and their parts: library name or \"color\", color, transparency and what " +
                 "each is on. A face's hides its feature's, that the body's, that the part's; a component's hides them all.")]
    public async Task<string> AppearanceList(
        [Description(DocArg)] string? doc = null,
        [Description("Names per appearance.")] int limit = 40,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.AppearanceListAsync(doc, limit, cancellationToken));

    [McpServerTool(Name = "appearance_set", Title = "Set appearance", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Gives the part, bodies, faces or an assembly's components a color or a library appearance, or clears them. A color alone, on a " +
                 "part with a library appearance too, keeps the finish (a plain color: appearance 'color'). Verified by reading back; returns the previous one.")]
    public async Task<string> AppearanceSet(
        [Description("[r, g, b], 0-255 each; with 'appearance': instead of its own.")] int[]? colorRgb = null,
        [Description("0 (opaque) to 1 (clear); default: as it is, or the appearance's.")] double? transparency = null,
        [Description("A body ({name:'Boss-Extrude1'}), a face ({id:'F3'} or {at:[x,y,z]}) or, in an assembly, a component; default: the part.")] EntityRef? target = null,
        [Description("Instead of a color: remove all set over the material's appearance, a STEP's colors too, in every display state.")] bool clear = false,
        [Description(DocArg)] string? doc = null,
        [Description("Library appearance, e.g. 'polished steel' (a miss lists the closest), or a .p2m path.")] string? appearance = null,
        [Description("Several instead of 'target'.")] EntityRef[]? targets = null,
        CancellationToken cancellationToken = default)
    {
        if (!clear) return ResultJson.Serialize(await _svc.AppearanceSetAsync(doc, colorRgb, transparency, target, appearance, targets, cancellationToken));
        if (colorRgb is not null || transparency is not null || appearance is not null)
            throw SwException.InvalidArgument("'clear' goes without 'colorRgb', 'transparency' and 'appearance'.", "Clear first, then set the color in a second call.");
        if (targets is not null)
            throw SwException.InvalidArgument("'clear' takes one 'target', or none for the whole part.");
        return ResultJson.Serialize(await _svc.AppearanceClearAsync(doc, target, cancellationToken));
    }
}

/// <summary>A config_table row as the tool receives it.</summary>
public sealed class ConfigTableRowArg
{
    [Description("Configuration name.")]
    public string Name { get; set; } = "";

    [Description("Column → value: a number (mm or deg), text for the $ columns.")]
    public Dictionary<string, JsonElement> Values { get; set; } = [];

    internal ConfigTableRow ToRow() => new()
    {
        Name = Name,
        Values = Values.ToDictionary(kv => kv.Key, kv => kv.Value.ValueKind switch
        {
            JsonValueKind.Number => new ConfigCell(kv.Value.GetDouble(), null),
            JsonValueKind.String => new ConfigCell(null, kv.Value.GetString()),
            _ => throw SwException.InvalidArgument($"'{kv.Key}' in row '{Name}': give a number or a string (got {kv.Value.ValueKind})."),
        }),
    };
}
