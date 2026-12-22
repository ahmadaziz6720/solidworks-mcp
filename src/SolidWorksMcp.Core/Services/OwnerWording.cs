namespace SolidWorksMcp.Core.Services;

/// <summary>
/// S282: the words of messages that say whose a document is or why a flag stays (interop-free, unit-tested). A message that
/// misnames a document's owner is a result reported wrong, so each says what the record says.
/// </summary>
public static class OwnerWording
{
    /// <summary>
    /// The NOT_OWNED text for a foreign document. One closed and opened again outside the server (S193) says so and what it
    /// was before, as "a document this server did not create or open" is false of one the server created.
    /// </summary>
    public static string NotOwned(string title, string handle, string? reopenedFrom) => reopenedFrom is null
        ? $"'{title}' ({handle}) is a document this server did not create or open, so it won't modify it."
        : $"'{title}' ({handle}) {ReopenedClause(reopenedFrom)}: this server won't modify it.";

    /// <summary>
    /// S286: the sentence "closed and opened again outside this server, so it is foreign now, no longer X", shared by the
    /// messages that say whose a reopened document is (NotOwned, doc_activate's note, doc_close's refusal).
    /// </summary>
    private static string ReopenedClause(string reopenedFrom) =>
        $"was closed and opened again outside this server, so it is foreign now, no longer {reopenedFrom}";

    /// <summary>
    /// S286: doc_activate's note for a foreign document: "the user's document" unless the record says it was closed and
    /// opened again outside (<paramref name="reopenedFrom"/>), when it says that, as <see cref="NotOwned"/> does.
    /// </summary>
    public static string ActivatedForeign(string? reopenedFrom) => reopenedFrom is null
        ? "Active and targeted for reading. It is the user's document: pass allowEdit=true (only if the user asked) to modify it."
        : $"Active and targeted for reading. It {ReopenedClause(reopenedFrom)}: pass allowEdit=true (only if the user asked) to modify it.";

    /// <summary>S286: doc_close's NOT_OWNED text for a foreign document, worded as <see cref="NotOwned"/> for a reopened one.</summary>
    public static string CloseRefused(string title, string? reopenedFrom) => reopenedFrom is null
        ? $"'{title}' is the user's document; the server doesn't close it."
        : $"'{title}' {ReopenedClause(reopenedFrom)}: this server won't close it.";

    /// <summary>S286: doc_close's hint; for a reopened document it names how a server's own part is closed.</summary>
    public static string CloseHint(string? reopenedFrom) => reopenedFrom is null
        ? "Leave it open, or ask the user to close it."
        : "If it is the server's own part, doc_activate with allowEdit=true adopts it (a backup copy is made), then doc_close closes it. " +
          "Otherwise leave it open, or ask the user to close it.";

    /// <summary>
    /// S306: doc_close {discard} of a user's document the server was let edit, refused: it is in a window of the user's
    /// (<paramref name="usersWindow"/>), or not every unsaved change in it is known to be the server's.
    /// </summary>
    public static string DiscardRefused(string title, bool usersWindow) => usersWindow
        ? $"'{title}' is the user's document, in a window this server did not open, so this server doesn't close it with changes discarded."
        : $"'{title}' is the user's document and has unsaved changes this server did not make (there when it was let edit it, or made since), " +
          "so it doesn't discard them.";

    /// <summary>S306: the way out of <see cref="DiscardRefused"/>.</summary>
    public const string DiscardHint = "Ask the user: doc_save keeps all its changes, after which doc_close closes it; or they close it themselves.";

    /// <summary>
    /// S230: doc_close of a document not the server's own that a call of the server's loaded, refused:
    /// <paramref name="usersWindow"/>, or it has unsaved changes not known to be the server's.
    /// </summary>
    public static string LoadedCloseRefused(string title, bool usersWindow) => usersWindow
        ? $"'{title}' was loaded by this server, but it is in a window this server did not open, so it is the user's to close."
        : $"'{title}' was loaded by this server, but it has unsaved changes this server did not make, so it doesn't close it.";

    /// <summary>S230: the way out of <see cref="LoadedCloseRefused"/>.</summary>
    public const string LoadedCloseHint = "Leave it open, or ask the user: they save or close it themselves, or let you keep its changes " +
        "(doc_activate with allowEdit=true, doc_save, doc_close).";

    /// <summary>S230: save:true of such a document: its file is not the server's to write.</summary>
    public static string LoadedNotSaved(string title) => $"'{title}' is the user's file, only loaded by this server, which doesn't save it.";

    /// <summary>
    /// S230: what a vba_run closed (<paramref name="bound"/>: the document it was bound to, null when that is still open), or
    /// null for nothing. <paramref name="others"/>: the other documents, each as it is to be named.
    /// </summary>
    public static string? ClosedInRun(string? bound, IReadOnlyList<string> others)
    {
        if (bound is null && others.Count == 0) return null;
        string rest = Documents.SavePlan.Names(others);
        return bound is null ? $"Closed during the run: {rest}."
            : $"{bound}, the document the run was bound to, was closed during the run{(others.Count > 0 ? $", and so were {rest}" : "")}.";
    }

    /// <summary>S230: the session's target went with what a vba_run closed.</summary>
    public const string NoTargetNow = "This session has no target document now: doc_activate, doc_open or doc_new sets one.";

    /// <summary>S230: a document a vba_run closed and opened again, with the access it keeps.</summary>
    public static string ReopenedInRun(string name, string access) =>
        $"{name} was closed and opened again during the run: it keeps its handle and its access ({access}); ids of its faces and edges are to be listed again.";

    /// <summary>
    /// Why a drawing that an export marked changed (S139) is not saved again in place, or null when it may be: the user's and
    /// adopted documents and ones opened read-only are not written by a read, and a file that is not on disk cannot be.
    /// <paramref name="access"/> is owned, adopted or foreign.
    /// </summary>
    public static string? WhyNotSavedAgain(string access, bool readOnly, bool fileOnDisk) =>
        readOnly ? "it was opened read-only, so this server cannot save it again"
        : access != "owned" ? "it is the user's document, which an export does not save"
        : !fileOnDisk ? "it has no file on disk to save to"
        : null;

    /// <summary>S250: config_activate's message on a document this server opened read-only: the switch stays, nothing is saved.</summary>
    public static string SwitchedReadOnly(string name, string? message = null) =>
        (message is null ? "" : message + " ") +
        $"The document is open read-only: '{name}' stays active in it until another is activated or it is closed; its file is not changed.";

    /// <summary>
    /// S250: sheetmetal_flatten's message on a document this server opened read-only: what the part is now, and whose the
    /// figures are, so nobody measures the folded part believing it flat. <paramref name="foldedBack"/> null: the call
    /// unfolded nothing.
    /// </summary>
    public static string FlattenedReadOnly(bool? foldedBack, bool flat) => foldedBack switch
    {
        true => "The part is folded now: opened read-only, it was flattened, measured and folded back in this call. flatSizeMm, thicknessMm, " +
                "flatBox, flatVolumeMm3 and bendLines are the flat's; box, volumeMm3 and every later call read the folded part. To work on " +
                "the flat itself: doc_save mode 'copy', then flatten the copy. sheetmetal_export_flat writes the flat from the folded part.",
        false => "The part could not be folded back and still shows its flat pattern: sheetmetal_flatten {flat:false}, or close it (its file is not changed).",
        _ => $"The document is open read-only: it stays {(flat ? "flat" : "folded")}; its file is not changed.",
    };

    /// <summary>model_export's check line for a drawing the export left marked changed (S139): the flag, and why it stays.</summary>
    public static string FlagLeftByExport(string why) =>
        "left unsaved: SOLIDWORKS marked the drawing changed during the export (it does so for a detail view), with no change " +
        $"in it, and {why}, so it reads dirty";
}
