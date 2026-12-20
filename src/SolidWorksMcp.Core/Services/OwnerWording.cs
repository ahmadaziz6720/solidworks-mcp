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
        : $"'{title}' ({handle}) was closed and opened again outside this server, so it is foreign now, no longer {reopenedFrom}: " +
          "this server won't modify it.";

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
