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
    /// Why a drawing that an export marked changed (S139) is not saved again in place, or null when it may be: the user's and
    /// adopted documents and ones opened read-only are not written by a read, and a file that is not on disk cannot be.
    /// <paramref name="access"/> is owned, adopted or foreign.
    /// </summary>
    public static string? WhyNotSavedAgain(string access, bool readOnly, bool fileOnDisk) =>
        readOnly ? "it was opened read-only, so this server cannot save it again"
        : access != "owned" ? "it is the user's document, which an export does not save"
        : !fileOnDisk ? "it has no file on disk to save to"
        : null;

    /// <summary>model_export's check line for a drawing the export left marked changed (S139): the flag, and why it stays.</summary>
    public static string FlagLeftByExport(string why) =>
        "left unsaved: SOLIDWORKS marked the drawing changed during the export (it does so for a detail view), with no change " +
        $"in it, and {why}, so it reads dirty";
}
