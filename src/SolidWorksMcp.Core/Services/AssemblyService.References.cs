using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using Text = SolidWorksMcp.Core.Services.ExternalReferenceText;

namespace SolidWorksMcp.Core.Services;

public sealed partial class AssemblyService
{
    /// <summary>
    /// S185 (b): locks or unlocks every external reference of a component's part, in all its configurations and so for every
    /// instance. SOLIDWORKS' calls return nothing, so the statuses are read back; on an assembly's document they do nothing.
    /// Returns the references as they are now, and adds what changed.
    /// </summary>
    private static List<ExternalReferenceInfo> LockReferences(SwContext ctx, IModelDoc2 d, IComponent2 c, bool on, List<(string What, Action Revert)> undo, List<string> changed)
    {
        string name = c.Name2;
        if (!IsResolved(c.GetSuppression2()) || c.AsmModelDoc() is not { } part)
            throw SwException.InvalidArgument($"'{name}' is {AsmParse.SuppressionName(c.GetSuppression2())}, so its external references can't be read.",
                "Load it in the same call: suppressed:false or resolved:true.");
        RequirePartEditable(ctx, d, c, part, "The lock is kept in that file.");
        if (part.SketchManager.ActiveSketch is IFeature open)
            throw new SwException(ErrorCodes.SketchState, $"Sketch '{open.Name}' is open in '{ctx.Title(part)}'.", "Finish it first (sketch_finish).");
        var was = ExternalReferences.Of(part);
        if (was.Count == 0)
            throw SwException.InvalidArgument($"'{name}' holds no external references: nothing to lock or unlock.",
                "It follows no other part; its place in the assembly is held by mates or fixed (asm_mate_list).");
        if (was.All(r => r.Status == Text.Broken))
            throw SwException.InvalidArgument($"The external references of '{name}' are all broken: a broken one can't be locked or unlocked, and follows nothing.");
        if (was.Any(r => Text.LockDiffers(r.Status, on)))
        {
            int stamp = part.GetUpdateStamp();
            undo.Add(("external references", () =>
            {
                Lock(part, was.All(r => r.Status is Text.Locked or Text.Broken));
                if (!SameLocks(was, ExternalReferences.Of(part))) throw new SwException(ErrorCodes.VerifyFailed, "The external references are not as they were.");
            }));
            Lock(part, on);
            var now = ExternalReferences.Of(part);
            int left = now.Count(r => Text.LockDiffers(r.Status, on));
            if (left > 0 || now.Count == 0)
                throw new SwException(ErrorCodes.VerifyFailed, $"SOLIDWORKS left {left} of the {was.Count} external reference(s) of '{name}' {(on ? "unlocked" : "locked")}.");
            changed.Add($"{Text.Counted(ExternalReferences.Describe(ctx, was))} → {Text.Counted(ExternalReferences.Describe(ctx, now))}");
            // A virtual part is kept in the assembly's own file.
            if (!Safe(() => c.IsVirtual, false)) FeatureManagementService.WarnChangedOthers(ctx, [(part, stamp)]);
        }
        var refs = ExternalReferences.Describe(ctx, ExternalReferences.Of(part), by: name);
        if (refs.Where(r => r.Status == "broken").ToList() is { Count: > 0 } broken)
            ctx.Warn($"{broken.Sum(r => r.Count ?? 1)} external reference(s) of '{name}' are broken and stay so ({string.Join(", ", broken.Take(5).Select(r => r.Feature))}): they follow nothing.");
        return refs;
    }

    private static void Lock(IModelDoc2 part, bool on)
    {
        if (on) part.LockAllExternalReferences();
        else part.UnlockAllExternalReferences();
    }

    /// <summary>The same number locked and broken: the rows' order changes between calls, and a locked one may lose its entity's name.</summary>
    private static bool SameLocks(List<ExternalReferences.Row> a, List<ExternalReferences.Row> b) =>
        a.Count(r => r.Status == Text.Locked) == b.Count(r => r.Status == Text.Locked) && a.Count(r => r.Status == Text.Broken) == b.Count(r => r.Status == Text.Broken);

    /// <summary>
    /// The part's own file is what changes, so NOT_OWNED unless it is the server's or adopted. A virtual part is in the file of the
    /// assembly it stands in: the bound one, checked at the bind, or a subassembly's.
    /// </summary>
    private static void RequirePartEditable(SwContext ctx, IModelDoc2 d, IComponent2 c, IModelDoc2 part, string why)
    {
        var owner = part;
        for (IComponent2? at = c; at is not null && Safe(() => at.IsVirtual, false);)
        {
            at = Safe(() => (object?)at.GetParent() as IComponent2, null);
            if (at is null || IsRootComponent(at)) return;
            owner = at.AsmModelDoc() ?? d;
        }
        if (ReferenceEquals(owner, d)) return;
        var e = ctx.Documents.Track(owner);
        if (e.Class == DocClass.Foreign)
            throw new SwException(ErrorCodes.NotOwned, OwnerWording.NotOwned(e.Title, e.Handle, e.ReopenedOutsideFrom),
                $"{why} If the user asked for it, call doc_activate {{doc:'{e.Handle}', allowEdit:true}} first (a backup copy is made), then target the assembly again.");
        if (e.ReadOnly)
            throw new SwException(ErrorCodes.NotOwned, $"'{e.Title}' ({e.Handle}) was opened with readOnly, so this server won't modify it.", SwContext.ReadOnlyWayBack);
    }
}
