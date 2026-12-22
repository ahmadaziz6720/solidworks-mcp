using SolidWorksMcp.Core.Documents;

namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S214: the words on the state a vba_run leaves its document in, which the calls after it do not tell (interop-free,
/// unit-tested): the rollback bar in the tree, and a document SOLIDWORKS no longer answers for.
/// </summary>
public static class RunReadback
{
    /// <summary>The way to put the bar back; feature_rollback takes parts only.</summary>
    private static string BarBack(bool part) =>
        part ? "feature_rollback {to:\"end\"} brings them back" : "in an assembly the user drags the bar to the end of the tree";

    private static string Below(IReadOnlyList<string> rolled) =>
        $"{(rolled.Count == 1 ? "1 feature" : $"{rolled.Count} features")} below it {(rolled.Count == 1 ? "is" : "are")} rolled back and not in the model";

    /// <summary>
    /// S214 (c): the rollback bar not at the end after a run, or null when it is. <paramref name="rolled"/>: the features
    /// below it now, <paramref name="before"/> those before the run. <paramref name="access"/>: the script opens a selection
    /// access, which rolls the model back until it is released.
    /// </summary>
    public static string? Bar(IReadOnlyList<string> rolled, IReadOnlyList<string> before, bool access, bool part)
    {
        if (rolled.Count == 0) return null;
        string where = $"The rollback bar stands before '{rolled[0]}'";
        if (rolled.SequenceEqual(before)) return $"{where}, as before the run: {Below(rolled)}; {BarBack(part)}.";
        return $"{where} after this run: {Below(rolled)}; {BarBack(part)}." +
               (access ? " The script calls AccessSelections: an access that ModifyDefinition did not take or ReleaseSelectionAccess did not " +
                         "end, as after an error between them, leaves the bar so." : "");
    }

    /// <summary>S214 (c): model_review's message on a bar not at the end.</summary>
    public static string BarIssue(IReadOnlyList<string> rolled, bool part) =>
        $"the rollback bar stands here: {Below(rolled)}, so volume, mass and this review are of the model above it; {BarBack(part)}";

    /// <summary>What is wrong with a document SOLIDWORKS no longer answers for, or null: each read's outcome.</summary>
    /// <param name="unitSystem">swUnitSystem as read; null when the read failed.</param>
    /// <param name="equationManager">Whether it gave an equation manager; null for a type that is not asked (a drawing).</param>
    /// <param name="features">Whether its features could be read; null when not asked.</param>
    public static string? Fault(int? unitSystem, bool? equationManager, bool? features)
    {
        var lost = new List<string>();
        if (unitSystem is null or < 1) lost.Add("no units");
        if (equationManager == false) lost.Add("no equation manager");
        if (features == false) lost.Add("no features");
        return lost.Count == 0 ? null : string.Join(" and ", lost);
    }

    /// <summary>
    /// S214 (e): the sentence on such a document. <paramref name="unsaved"/>: the other documents with unsaved changes, to
    /// be saved before the restart. Closed without saving and opened again it was whole (live, 2026-12-23), but one that an
    /// open assembly uses does not leave memory so. <paramref name="heldManager"/>: the script does what is known to break one.
    /// </summary>
    public static string Broken(string name, bool dirty, string fault, IReadOnlyList<string> unsaved, bool heldManager = false) =>
        $"{name} is broken in SOLIDWORKS after this run: it gives {fault}, and later calls on it fail or read wrong. Do not save it over its file. " +
        (unsaved.Count > 0 ? $"First save the other documents with unsaved changes: {SavePlan.Names(unsaved)}. " : "") +
        "Then close it without saving" + (dirty ? " (its unsaved changes are lost)" : "") + " and open it again; if that is refused, as with an open " +
        "assembly that uses it, or it still reads so, ask the user to restart SOLIDWORKS." +
        (heldManager ? " The script adds configurations and uses an equation manager: one got before a configuration was added breaks the document " +
                       "when it is used after. Get it again (swDoc.GetEquationMgr) after each." : "");

    /// <summary>What a run that failed left in the document, as far as it is seen: new features, new components; "" for none.</summary>
    public static string Did(IReadOnlyList<string> featuresAdded, int componentsAdded)
    {
        var did = new List<string>();
        if (featuresAdded.Count > 0) did.Add($"it added {SavePlan.Names(featuresAdded)}");
        if (componentsAdded > 0) did.Add($"the assembly has {componentsAdded} component{(componentsAdded == 1 ? "" : "s")} more than before it");
        return string.Join("; ", did);
    }
}
