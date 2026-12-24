namespace SolidWorksMcp.Core.Documents;

/// <summary>
/// S251: a document's save flag set with no change on record, by a call of this server's that changes nothing it saves.
/// SOLIDWORKS 2023 sets it when an assembly's interference check ends (IInterferenceDetectionManager.Done, VERIFIED
/// 2026-12-20, its update stamp unchanged) and on the opening of an assembly with a component file missing. The API clears
/// the flag only by a save, and a wrong clear would lose a user's edit, so the server says what set it instead.
/// </summary>
internal static class SaveFlag
{
    /// <summary>What doc_open records of a document that reads changed as soon as it opened.</summary>
    public const string Opened = "this server's doc_open (it read changed as soon as it opened)";

    /// <summary>
    /// What a read call records when it set the flag: its name. A drawing's own edits (a view, a note) leave its update stamp
    /// as it was (S139), so the record cannot rule one out there, and says so.
    /// </summary>
    public static string Read(string call, bool drawing = false) =>
        drawing ? $"this server's {call} (a read; a drawing's edits leave its update stamp as it was, so one since is not ruled out)"
                : $"this server's {call} (a read)";

    /// <summary>
    /// S139: what drw_table_add records on a weldment part when its cut-list table set the part's flag (VERIFIED 2026-12-20
    /// on 2023 SP3, the part's update stamp unchanged).
    /// </summary>
    public const string CutListTable = "this server's drw_table_add (SOLIDWORKS marks a weldment part changed when a cut-list table of it is inserted)";

    /// <summary>
    /// The call that alone set the flag, while the record holds: the document still dirty and its update stamp the one the
    /// call left (a change by anyone since moves it). Null otherwise.
    /// </summary>
    public static string? OnlyFrom((string By, int Stamp)? record, bool dirty, int stamp) =>
        dirty && record is { } r && r.Stamp == stamp ? r.By : null;

    /// <summary>
    /// The record after a read call (S251): <paramref name="dirtyBefore"/> / <paramref name="stampBefore"/> at its start,
    /// <paramref name="held"/> whether the record held then. A read that moved the stamp (a rebuild inside it) or that may
    /// change the document (vba_run, <paramref name="mayEdit"/>) is no longer "only a read": the record goes.
    /// </summary>
    public static (string By, int Stamp)? AfterRead((string By, int Stamp)? record, bool held, bool dirtyBefore, int stampBefore,
        bool dirty, int stamp, string call, bool mayEdit, bool drawing = false)
    {
        if (!dirty || mayEdit || stamp != stampBefore) return null;
        if (!dirtyBefore) return (Read(call, drawing), stamp);
        return held ? record : null;
    }

    /// <summary>
    /// S250: what a switch of the view on <paramref name="title"/> records: on a document opened read-only, or inside a read that
    /// switches it back (S344: the flat pattern's export).
    /// </summary>
    public static string Switch(string call, string title, bool readOnly = true) =>
        $"this server's {call} on '{title}' ({(readOnly ? "opened read-only: " : "")}it switches what is shown, and nothing was edited)";

    /// <summary>
    /// The record after a switch of the view on a document opened read-only (S250), for it and for each document open with it:
    /// the switch moves the update stamp, so the stamp after it is the one to hold to. A document that held changes of
    /// anyone's before the call (<paramref name="dirtyBefore"/>, not <paramref name="held"/>) gets no name.
    /// </summary>
    public static (string By, int Stamp)? AfterSwitch((string By, int Stamp)? record, bool held, bool dirtyBefore, int stampBefore,
        bool dirty, int stamp, string by)
    {
        if (!dirty || (dirtyBefore && !held)) return null;
        return dirtyBefore && stamp == stampBefore ? record : (by, stamp);
    }
}
