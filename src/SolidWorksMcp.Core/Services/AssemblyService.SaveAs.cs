using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;

namespace SolidWorksMcp.Core.Services;

public sealed partial class AssemblyService
{
    /// <summary>
    /// S186 (c): saves a virtual component to a file of its own, which makes it, and every instance of it, an external
    /// component named after the file. A part by IComponent2.SaveVirtualComponent; a subassembly by its document's SaveAs3
    /// (<see cref="SaveFormed"/>, S298). A save can't be taken back, so it is the call's only change, and everything that
    /// can be refused is refused before it. Verified: the file is there, the instances are those from before, at their
    /// places, not virtual, and the mates are the same.
    /// </summary>
    private static AsmComponentSetResult SaveOut(SwContext ctx, IModelDoc2 d, IAssemblyDoc asm, IComponent2 c, string file)
    {
        string name = c.Name2;
        int supp = c.GetSuppression2();
        if (!IsResolved(supp) || c.AsmModelDoc() is not { } model)
            throw SwException.InvalidArgument($"'{name}' is {AsmParse.SuppressionName(supp)}, so it can't be saved.",
                "Load it first, in a call of its own: suppressed:false or resolved:true.");
        if (!Safe(() => c.IsVirtual, false))
            throw SwException.InvalidArgument($"'{name}' is not a virtual component: it has a file of its own, '{CompPath(c)}'.",
                "doc_save {mode:'copy'} of that document writes a copy.");
        bool sub = IsSubassembly(c);
        string ext = sub ? ".sldasm" : ".sldprt";
        if (Path.GetExtension(file) is { Length: > 0 } given && !Eq(given, ext))
            throw SwException.InvalidArgument($"'{name}' is a {(sub ? "subassembly" : "part")}: saveAs takes a {ext} path, not '{given}'.");
        string path;
        try { path = ctx.Paths.ForWrite(Path.HasExtension(file) ? file : file + ext, false, out _, "saveAs", create: false); }
        catch (SwException e) when (e.Code == ErrorCodes.IoError) { throw new SwException(e.Code, e.Message, "Give another name: saveAs replaces no file."); }
        RequirePartEditable(ctx, d, c, model, "The component is renamed in that file.");
        if (model.SketchManager.ActiveSketch is IFeature open)
            throw new SwException(ErrorCodes.SketchState, $"Sketch '{open.Name}' is open in '{ctx.Title(model)}'.", "Finish it first (sketch_finish).");
        // S305: an import's part never saved, inside the subassembly, would be written over a file put at its path since.
        if (sub) DocumentService.RefuseOverOthersFiles(ctx, model);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var previous = State(c);
        var was = Instances(asm, CompPath(c));
        int self = was.FindIndex(i => Eq(i.Name, name));
        var matesBefore = MatesSeen(d);
        var checks = new List<string>();
        try
        {
            if (sub) SaveFormed(ctx, c, path, checks, "asm_component_set");
            else
            {
                using var saving = ctx.Paths.Saving(); // S307
                bool ok = c.SaveVirtualComponent(path);
                if (!ok || !File.Exists(path))
                    throw new SwException(ErrorCodes.IoError, $"'{name}' was not saved to '{path}' (SaveVirtualComponent returned {ok}).");
                ctx.Paths.RecordWritten(path);
            }
            var now = Instances(asm, path);
            var found = AsmMath.MatchPlaced([.. was.Select(i => i.At)], [.. now.Select(i => i.At)], PosTol);
            var lost = was.Where((_, i) => found[i] < 0).Select(i => i.Name).ToList();
            if (self < 0 || lost.Count > 0 || now.Count != was.Count)
                throw new SwException(ErrorCodes.VerifyFailed, $"The components of '{path}' are not those of '{name}' from before" +
                    (lost.Count > 0 ? $": {Some(lost)} not found at their places." : $" ({now.Count}, were {was.Count})."));
            var saved = now[found[self]].Component;
            if (now.Any(i => Safe(() => i.Component.IsVirtual, true)))
                throw new SwException(ErrorCodes.VerifyFailed, $"'{saved.Name2}' is still virtual.");
            if (!sub)
            {
                if (saved.AsmModelDoc() is not { } part)
                    throw new SwException(ErrorCodes.VerifyFailed, $"SOLIDWORKS gives no document for '{saved.Name2}' after the save.");
                ctx.Documents.SetClass(part, DocClass.Owned, "asm_component_set");
                ctx.Documents.RememberFiles(); // S306
            }
            var mates = MatesSeen(d);
            var changedMates = matesBefore.Except(mates).Select(m => m.Split('|')[0]).ToList();
            if (changedMates.Count > 0 || mates.Count != matesBefore.Count)
                ctx.Warn($"The mates are not as before the save ({matesBefore.Count} then, {mates.Count} now; changed: {Some(changedMates)}); see asm_mate_list.");

            var renamed = was.Select((i, k) => $"{i.Name} → {now[found[k]].Name}").ToList();
            ctx.Warn($"'{ctx.Title(d)}' is changed and not saved: its file on disk still holds the {(sub ? "subassembly" : "part")} inside it (doc_save).");
            d.GraphicsRedraw2();
            return new AsmComponentSetResult
            {
                Doc = ctx.Title(d),
                Component = Info(ctx, saved, MateCounts(d)),
                Previous = previous,
                Changed = [$"virtual → saved as '{path}'", $"named anew by SOLIDWORKS: {Some(renamed)}",
                    .. checks.Where(x => !x.StartsWith("saved as ", StringComparison.Ordinal))],
                Configs = "this",
                Configurations = [d.ConfigurationManager?.ActiveConfiguration?.Name ?? ""],
                SavedTo = path,
            };
        }
        catch (Exception e) when (File.Exists(path) && (e is SwException || (e is COMException ce && !ComArgs.IsDisconnect(ce))))
        {
            var sw = e as SwException;
            throw new SwException(sw?.Code ?? ErrorCodes.Internal,
                $"{e.Message} The file '{path}' was written and is left. The assembly was not saved: close it without saving " +
                "(doc_close discard) to get it back as its file has it, or check it (asm_component_list, asm_mate_list).", sw?.Hint, e);
        }

        static List<(string Name, AsmMath.Placed At, IComponent2 Component)> Instances(IAssemblyDoc asm, string path) =>
            asm.Components(false).Where(x => Eq(CompPath(x), path))
                .Select(x => (x.Name2, PlacedOf(x) with { File = "" }, x)).ToList();

        // What each mate is, by name: a save changes none of it.
        static List<string> MatesSeen(IModelDoc2 d) => Mates(d).Select(m =>
            $"{m.Name}|{Safe(() => m.Mate.Type, -1)}|{Safe(() => m.Feature.IsSuppressed(), false)}|{MateError(m).Error}").ToList();
    }
}
