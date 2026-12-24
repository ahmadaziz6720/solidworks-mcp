using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Prefs;
using SolidWorksMcp.Core.Services;

namespace SolidWorksMcp.Core;

/// <summary>What a tool needs from the document it works on.</summary>
public enum DocAccess
{
    /// <summary>No document (session, listing, creation tools).</summary>
    None,
    /// <summary>Reads any document: the explicit one, else the server's target, else the active one.</summary>
    Read,
    /// <summary>Changes an owned or adopted document (never a foreign one); re-activates it if the user switched away.</summary>
    Write,
}

/// <summary>
/// What a service sees while its operation runs on the STA thread: the application, the session registries, the
/// bound target document, and helpers that turn common preconditions into typed errors. Never stored beyond one
/// operation.
/// </summary>
internal sealed class SwContext
{
    /// <summary>S98, S138: how a document opened with readOnly is changed all the same.</summary>
    internal const string ReadOnlyWayBack = "To change it, doc_close it and doc_open it again without readOnly. doc_save mode 'copy' writes a copy as it is.";

    private IModelDoc2? _doc;
    private int? _stampAtBind; // writes: the document's update stamp when the operation started
    private Dictionary<string, List<string>>? _unboundAtBind; // writes: equations naming no existing dimension (S54)
    private bool _selfCleanAtBind; // the document's stamp matched the server's record before the call (S57; reads too, S81)
    private List<(DocumentRegistry.Entry Entry, int Stamp)>? _othersCleanAtBind; // other documents likewise (S57, S81)
    private bool? _onlyOursAtBind; // a document not the server's own: no unsaved change of anyone else's at the start (S306)
    private List<DocumentRegistry.Entry>? _othersOnlyOursAtBind; // the models under an assembly or drawing a write is on, likewise (S306, S313)
    private bool? _noUndoStep; // writes: set by NoUndoStep
    private (bool Dirty, int Stamp, bool Held, bool MayEdit)? _flagAtBind; // reads: the save flag at the start (S251)

    // A switch of the view on a document opened read-only: every open document's save flag at the start (S250).
    private List<(DocumentRegistry.Entry Entry, bool Dirty, int Stamp, bool Held)>? _switchAtBind;

    /// <summary>
    /// For a write that leaves no SOLIDWORKS undo step: doc_undo's count of server steps stays as it was (or restarts at 0
    /// after an outside change) instead of counting this call. <paramref name="change"/>: the call changed what an undo
    /// would be asked to take back (an equation, a property, a name), so doc_undo refuses until the next counted write
    /// (S79 (b)); false for a rebuild.
    /// </summary>
    internal void NoUndoStep(bool change = true) => _noUndoStep = change;

    private string? _undoEndsAt; // writes: set by UndoEndsAt

    /// <summary>
    /// S267: this write left SOLIDWORKS no undo step before it (sketch_finish {discard}): after it doc_undo counts none and
    /// says its stack ends at <paramref name="change"/>, not that someone else changed the document.
    /// </summary>
    internal void UndoEndsAt(string change) => _undoEndsAt = change;

    private bool _undoRecorded; // writes: set by UndoRecorded

    /// <summary>doc_undo set the document's undo accounting itself (the steps it took off); AfterWrite leaves it (S114 a).</summary>
    internal void UndoRecorded() => _undoRecorded = true;

    /// <summary>
    /// Features a feature tool found with a rebuild warning when it made them, by id: reported by
    /// <see cref="Verify.FeatureVerifier.ReportWarnings"/> once the call has renamed and rebuilt them (S84 b).
    /// </summary>
    internal List<(IModelDoc2 Doc, int Id)> DeferredWarnings { get; } = [];

    public SwContext(SwSession session, ISldWorks app, OperationContext op)
    {
        Session = session;
        App = app;
        Op = op;
    }

    public SwSession Session { get; }
    public ISldWorks App { get; }
    public OperationContext Op { get; }
    public DocumentRegistry Documents => Session.Documents;
    public Geometry.EntityRegistry Entities => Session.Entities;
    public Files.PathPolicy Paths => Session.Paths;
    public DocAccess Access { get; private set; }

    public IModelDoc2? ActiveDocOrNull => App.Active();

    /// <summary>The document this operation is bound to (see <see cref="RunOptions.Access"/>).</summary>
    public IModelDoc2 Doc => _doc ?? throw new SwException(ErrorCodes.Internal,
        $"'{Op.Name}' did not declare document access (RunOptions.Access).");

    public DocumentRegistry.Entry DocEntry => Documents.Track(Doc);

    /// <summary>The bound document, or null when the call allowed running without one (<see cref="RunOptions.OptionalDoc"/>).</summary>
    public IModelDoc2? DocOrNull => _doc;

    /// <summary>Resolves and checks the target document. Called by <see cref="SwSession.RunAsync{T}"/>.</summary>
    internal void Bind(RunOptions options)
    {
        Access = options.Access;
        if (Access == DocAccess.None) return;

        var open = App.Documents();
        string? closedTarget = Documents.Target is not null && !open.Any(d => ReferenceEquals(d, Documents.Target))
            ? DocumentRegistry.SafeTitle(Documents.Target) : null;
        Documents.Prune(open);

        IModelDoc2 doc;
        if (!string.IsNullOrWhiteSpace(options.Doc)) doc = DocLocator.Find(Documents, open, options.Doc!);
        else if (Documents.Target is not null) doc = Documents.Target;
        else if (closedTarget is not null && Access == DocAccess.Write)
            throw new SwException(ErrorCodes.DocClosed, $"The document this session was working on ('{closedTarget}') was closed.",
                "Use doc_list, then doc_activate (or doc_new / doc_open) to choose the document to work on.");
        else if (ActiveDocOrNull is IModelDoc2 active0) doc = active0;
        else if (options.OptionalDoc && Access == DocAccess.Read) return;
        else throw new SwException(ErrorCodes.NoActiveDoc, "No document is open in SOLIDWORKS.",
            "Create one with doc_new or open one with doc_open.");

        var entry = Documents.Track(doc);
        // Before a re-activation, which can set a flag. A read that switches the view and back edits nothing in any document (S344).
        if (options.SwitchesView && (entry.ReadOnly || Access == DocAccess.Read)) _switchAtBind = FlagsNow(open);
        if (Access == DocAccess.Write)
        {
            if (entry.Class == DocClass.Foreign)
            {
                entry.TakeReopenedNote(); // S282: the refusal says it, whether or not doc_activate did before
                throw new SwException(ErrorCodes.NotOwned,
                    OwnerWording.NotOwned(entry.Title, entry.Handle, entry.ReopenedOutsideFrom),
                    "If the user asked you to edit it, call doc_activate with allowEdit=true first (a backup copy is made). Otherwise create your own with doc_new.");
            }
            if (entry.ReadOnly && !options.ReadOnlyOk)
                throw new SwException(ErrorCodes.NotOwned,
                    $"'{entry.Title}' ({entry.Handle}) was opened with readOnly, so this server won't modify it.",
                    ReadOnlyWayBack);
            CheckUserCommand();
            if (entry.Class != DocClass.Owned) _onlyOursAtBind = entry.OnlyServersChanges();
            if (doc.GetType() is (int)swDocumentTypes_e.swDocASSEMBLY or (int)swDocumentTypes_e.swDocDRAWING) // S313: a flat-pattern view marks its part changed
                _othersOnlyOursAtBind = Documents.Entries.Where(e => !ReferenceEquals(e, entry) && e.Class != DocClass.Owned &&
                    (e.LoadedByServer || e.Class == DocClass.Adopted) && e.OnlyServersChanges()).ToList();
            // S57: read before the re-activation below, which can bring in changes the server made through another document.
            int seen = doc.GetUpdateStamp();
            _selfCleanAtBind = entry.StampSeen is not int s0 || s0 == seen;
            _othersCleanAtBind = CleanOthers(entry);
            var active = ActiveDocOrNull;
            if (active is null || !DocLocator.SameDoc(active, doc))
            {
                int err = ActivateDoc(doc, entry.Title);
                var now = ActiveDocOrNull;
                if (now is null || !DocLocator.SameDoc(now, doc))
                    throw new SwException(ErrorCodes.VerifyFailed, $"Could not re-activate '{entry.Title}' (error {err}).");
                // S107: doc re-activates its document but does not move the target; say where the target is.
                string stays = !string.IsNullOrWhiteSpace(options.Doc) && Documents.Target is { } t && !DocLocator.SameDoc(t, doc)
                    ? $"; the target is still '{DocumentRegistry.SafeTitle(t)}', doc_activate to change it" : "";
                Warn($"Re-activated '{entry.Title}' (the active document was '{(active is null ? "none" : DocumentRegistry.SafeTitle(active))}'{stays}).");
            }
            _stampAtBind = doc.GetUpdateStamp();
            if (!_selfCleanAtBind)
                Warn($"'{entry.Title}' was modified outside this server since its last change (by the user?).");
            try { _unboundAtBind = Services.EquationBindings.Unbound(doc); }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { _unboundAtBind = null; /* a check, not the call's work */ }
        }
        else if (!options.Unrecorded)
        {
            if (entry.Class != DocClass.Owned) _onlyOursAtBind = entry.OnlyServersChanges();
            // S81: a read that moves the stamp (vba_run, a rebuild inside a check) is the server's too; only a document
            // with a stamp on record that nobody changed since, so a read never takes in a change made before it.
            try
            {
                int stamp = doc.GetUpdateStamp();
                _selfCleanAtBind = entry.StampSeen is int s0 && s0 == stamp;
                _othersCleanAtBind = CleanOthers(entry);
                // S251: the save flag at the start, to name a read that sets it.
                bool dirty = doc.GetSaveFlag();
                _flagAtBind = (dirty, stamp, SaveFlag.OnlyFrom(entry.FlagOnlyFrom, dirty, stamp) is not null, options.MayEdit);
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { _selfCleanAtBind = false; _flagAtBind = null; /* a check, not the call's work */ }
        }
        _doc = doc;
    }

    /// <summary>
    /// After a successful call: remember the update stamp to detect edits by others. After a read (S81) the stamp only, as
    /// <see cref="DocumentRegistry.Entry.StampSeen"/>: doc_undo's count and limit stay with the writes.
    /// </summary>
    internal void AfterWrite()
    {
        if (Access == DocAccess.Read) { SeeSelf(); NoteFlag(); return; }
        if (Access != DocAccess.Write || _doc is null) return;
        SeeOnlyOurs();
        DropFlagNote();
        // S54: equations left by a deleted feature that this call gave a dimension again, by a new name or a rename.
        if (_unboundAtBind is { Count: > 0 } unbound)
            try { Services.EquationBindings.WarnBound(this, _doc, unbound); }
            catch { /* the document may have been closed by the operation */ }
        try
        {
            var e = Documents.Find(_doc);
            if (e is not null)
            {
                int now = _doc.GetUpdateStamp();
                // doc_undo's limit: count writes that changed the document, restarting after a change by anyone else.
                // An operation that leaves no undo step says so with NoUndoStep.
                bool chained = e.ServerWritesStamp is int s && s == _stampAtBind;
                if (_undoRecorded) { /* doc_undo set the count and the steps itself */ }
                else if (_noUndoStep is bool change)
                {
                    // S79 (b): no SOLIDWORKS undo step, so not counted; a change is on record until the next counted write.
                    if (!chained) { e.ServerWrites = 0; e.Undo.Clear(); }
                    e.ServerWritesStamp = now;
                    if (change) e.Undo.NoUndo(Op.Name);
                }
                else
                {
                    if (!chained) e.Undo.Clear();
                    if (e.ServerWritesStamp != now)
                    {
                        e.ServerWrites = (chained ? e.ServerWrites : 0) + (now != _stampAtBind ? 1 : 0);
                        e.ServerWritesStamp = now;
                        if (now != _stampAtBind) e.Undo.Counted(Op.Name); // S117: the changes on record go with the step
                    }
                }
                if (_undoEndsAt is { } ends) { e.ServerWrites = 0; e.Undo.EndAt(ends); }
                e.StampAfterLastOp = now;
            }
        }
        catch { /* the document may have been closed by the operation */ }
        SeeOthers();
    }

    /// <summary>
    /// After a call that failed, a write (S57) or a read (S81): what it left (a rollback, a feature kept or made in error)
    /// is the server's, so the next call does not read it as the user's. A document already changed by someone else at the
    /// start keeps its warning.
    /// doc_undo still holds to <see cref="DocumentRegistry.Entry.StampAfterLastOp"/>, the last completed change.
    /// </summary>
    internal void AfterFailedWrite()
    {
        SeeSelf();
        if (Access == DocAccess.Read) NoteFlag();
        else if (Access == DocAccess.Write) DropFlagNote();
    }

    /// <summary>
    /// S251: after a read, the save flag it set with no change on record is named as set by this call
    /// (<see cref="SaveFlag.AfterRead"/>); a read that moved the stamp or may edit drops the name.
    /// </summary>
    private void NoteFlag()
    {
        if (_switchAtBind is not null) { NoteSwitch(); return; }
        if (_flagAtBind is not { } at || _doc is null) return;
        try
        {
            if (Documents.Find(_doc) is not { } e) return;
            e.FlagOnlyFrom = SaveFlag.AfterRead(e.FlagOnlyFrom, at.Held, at.Dirty, at.Stamp, _doc.GetSaveFlag(), _doc.GetUpdateStamp(),
                Op.Name, at.MayEdit, _doc.GetType() == (int)swDocumentTypes_e.swDocDRAWING);
        }
        catch { /* the document may have been closed, or SOLIDWORKS lost */ }
    }

    private List<(DocumentRegistry.Entry Entry, bool Dirty, int Stamp, bool Held)> FlagsNow(IEnumerable<IModelDoc2> open)
    {
        var flags = new List<(DocumentRegistry.Entry, bool, int, bool)>();
        foreach (var d in open)
            try
            {
                var e = Documents.Track(d);
                bool dirty = d.GetSaveFlag();
                int stamp = d.GetUpdateStamp();
                flags.Add((e, dirty, stamp, SaveFlag.OnlyFrom(e.FlagOnlyFrom, dirty, stamp) is not null));
            }
            catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* not readable: gets no name; a check, not the call's work */ }
        return flags;
    }

    /// <summary>
    /// S250: after a switch of the view on a document opened read-only, or by a read (S344), done or failed: the save flags it
    /// set, in that document, the other models open and those the switch loaded, are named as this call's (<see cref="SaveFlag.AfterSwitch"/>). Not a
    /// drawing's: an edit of it leaves its update stamp as it was (S139), so one made later would go under that name.
    /// </summary>
    private void NoteSwitch()
    {
        if (_doc is null || _switchAtBind is not { } before) return;
        string by = SaveFlag.Switch(Op.Name, DocumentRegistry.SafeTitle(_doc), Documents.Find(_doc)?.ReadOnly == true);
        try
        {
            foreach (var d in App.Documents().Where(d => d.GetType() != (int)swDocumentTypes_e.swDocDRAWING))
            {
                var e = Documents.Track(d);
                bool dirty = d.GetSaveFlag();
                int stamp = d.GetUpdateStamp();
                int i = before.FindIndex(b => ReferenceEquals(b.Entry, e));
                if (i >= 0) e.FlagOnlyFrom = SaveFlag.AfterSwitch(e.FlagOnlyFrom, before[i].Held, before[i].Dirty, before[i].Stamp, dirty, stamp, by);
                else if (e.LoadedByServer) e.FlagOnlyFrom = SaveFlag.AfterSwitch(null, held: false, dirtyBefore: false, 0, dirty, stamp, by);
            }
        }
        catch { /* a document may have been closed, or SOLIDWORKS lost */ }
    }

    /// <summary>S251: a write of the server's, done or failed, is a change: the bound document's flag is no longer only a read's.</summary>
    private void DropFlagNote()
    {
        if (_switchAtBind is not null) { NoteSwitch(); return; } // S250: no change, on a document opened read-only
        try { if (_doc is not null && Documents.Find(_doc) is { } e) e.FlagOnlyFrom = null; }
        catch { /* the document may have been closed */ }
    }

    /// <summary>
    /// S251: names <paramref name="by"/> as what set <paramref name="d"/>'s save flag when it reads dirty now, for a call that
    /// changes nothing the document saves (doc_open's opening; a cut-list table on its weldment part, S139).
    /// </summary>
    internal void FlagSetBy(IModelDoc2 d, string by)
    {
        try
        {
            if (d.GetSaveFlag()) Documents.Track(d).FlagOnlyFrom = (by, d.GetUpdateStamp());
        }
        catch (Exception ex) when (!ComArgs.IsDisconnect(ex)) { /* a note, not the call's work */ }
    }

    /// <summary>The bound document's stamp, when it was clean at the bind, and the other clean ones', put on record as seen.</summary>
    private void SeeSelf()
    {
        if (Access == DocAccess.None || _doc is null) return;
        SeeOnlyOurs();
        try
        {
            if (_selfCleanAtBind && Documents.Find(_doc) is { } e) e.StampSeen = _doc.GetUpdateStamp();
        }
        catch { /* the document may have been closed, or SOLIDWORKS lost */ }
        SeeOthers();
    }

    /// <summary>
    /// S306: what this call left unsaved in a user's document, the bound one or a model under the bound assembly or drawing, is the server's
    /// alone when nothing of anyone else's was unsaved in it before the call.
    /// </summary>
    private void SeeOnlyOurs()
    {
        if (_onlyOursAtBind is bool only && _doc is not null && Documents.Entries.FirstOrDefault(e => ReferenceEquals(e.Doc, _doc)) is { } self)
            self.NoteServersChanges(only);
        foreach (var e in _othersOnlyOursAtBind ?? []) e.NoteServersChanges(only: true);
    }

    /// <summary>The other documents with a stamp on record that nobody changed since: what this call changes in them is the server's.</summary>
    private List<(DocumentRegistry.Entry Entry, int Stamp)> CleanOthers(DocumentRegistry.Entry self)
    {
        var clean = new List<(DocumentRegistry.Entry, int)>();
        foreach (var e in Documents.Entries)
        {
            if (ReferenceEquals(e, self) || e.StampSeen is not int s) continue;
            try { if (e.Doc.GetUpdateStamp() == s) clean.Add((e, s)); }
            catch { /* not readable (a stale proxy): left as it is; a check, not the call's work */ }
        }
        return clean;
    }

    /// <summary>
    /// S209: a rebuild that a read call runs on a document the server may change, recorded as doc_rebuild's write records
    /// its own (no undo step, no change to undo): the stamp after it is the server's, and so is what it changed in other
    /// documents whose stamp was on record. A document someone else had changed keeps the next write's "modified outside
    /// this server" warning. Call before the rebuild; run the action returned after it.
    /// </summary>
    internal Action ServerRebuild(IModelDoc2 d)
    {
        var e = Documents.Track(d);
        int before = d.GetUpdateStamp();
        bool clean = e.StampSeen is not int s0 || s0 == before;
        var others = CleanOthers(e);
        return () =>
        {
            try
            {
                int now = d.GetUpdateStamp();
                if (clean && now != before)
                {
                    if (e.ServerWritesStamp != before) { e.ServerWrites = 0; e.Undo.Clear(); }
                    e.ServerWritesStamp = now;
                    e.StampAfterLastOp = now;
                }
            }
            catch { /* the document may have been closed, or SOLIDWORKS lost */ }
            See(others);
        };
    }

    /// <summary>S57: a change this call made through the bound document (a component's part, a subassembly's parent) is the server's.</summary>
    private void SeeOthers() => See(_othersCleanAtBind);

    private static void See(List<(DocumentRegistry.Entry Entry, int Stamp)>? clean)
    {
        if (clean is null) return;
        foreach (var (e, s) in clean)
        {
            try
            {
                int now = e.Doc.GetUpdateStamp();
                if (now != s && e.StampSeen == s) e.StampSeen = now;
            }
            catch { /* closed by the operation */ }
        }
    }

    /// <summary>USER_BUSY when the user is in the middle of a SOLIDWORKS command (a PropertyManager is open).</summary>
    public void CheckUserCommand()
    {
        App.GetRunningCommandInfo(out int commandId, out string pmTitle, out bool uiActive);
        if (!string.IsNullOrWhiteSpace(pmTitle))
            throw new SwException(ErrorCodes.UserBusy,
                $"SOLIDWORKS is running the command '{pmTitle}' (id {commandId}) — probably the user is working in it.",
                "Ask the user to finish or cancel that command, then retry. The server never cancels a user's command.");
    }

    /// <summary>The bound document as a part, or WRONG_DOC_TYPE.</summary>
    public IPartDoc Part(IModelDoc2? doc = null) => As<IPartDoc>(doc ?? Doc, swDocumentTypes_e.swDocPART);

    public IAssemblyDoc Assembly(IModelDoc2? doc = null) => As<IAssemblyDoc>(doc ?? Doc, swDocumentTypes_e.swDocASSEMBLY);

    public IDrawingDoc Drawing(IModelDoc2? doc = null) => As<IDrawingDoc>(doc ?? Doc, swDocumentTypes_e.swDocDRAWING);

    /// <summary>Throws WRONG_DOC_TYPE unless the bound document is one of <paramref name="types"/>.</summary>
    public IModelDoc2 DocOfType(params swDocumentTypes_e[] types)
    {
        var doc = Doc;
        int t = doc.GetType();
        if (types.Any(x => (int)x == t)) return doc;
        throw WrongType(doc, string.Join(" or ", types.Select(TypeName)));
    }

    private static T As<T>(IModelDoc2 doc, swDocumentTypes_e type) where T : class
    {
        if (doc.GetType() == (int)type && doc is T typed) return typed;
        throw WrongType(doc, TypeName(type));
    }

    private static SwException WrongType(IModelDoc2 doc, string expected) => new(ErrorCodes.WrongDocType,
        $"This tool needs a {expected}, but '{DocumentRegistry.SafeTitle(doc)}' is a {TypeName((swDocumentTypes_e)doc.GetType())}.",
        "Switch with doc_activate (doc_list shows what is open), or pass 'doc'.");

    public static string TypeName(swDocumentTypes_e t) => t switch
    {
        swDocumentTypes_e.swDocPART => "part",
        swDocumentTypes_e.swDocASSEMBLY => "assembly",
        swDocumentTypes_e.swDocDRAWING => "drawing",
        _ => "document",
    };

    public static string TypeName(int t) => TypeName((swDocumentTypes_e)t);

    /// <summary>A preference scope for system options; restore problems become warnings of this operation.</summary>
    public PreferenceScope SystemPrefs() => new(App, Session.Journal, Op.Name, Session.Revision, Op.AddWarning);

    /// <summary>
    /// Brings <paramref name="doc"/> to the front with ActivateDoc3 and the option not to rebuild; returns its error code.
    /// SOLIDWORKS 2023 writes that option into the system preference RebuildOnActivation when the document has no window
    /// of its own (a part an assembly loaded), 0 -> 1, and leaves it alone for a visible one (verified live 2026-11-14).
    /// For such a document the preference is held in a scope for the call, so the user's value comes back.
    /// </summary>
    public int ActivateDoc(IModelDoc2 doc, string title)
    {
        int err = 0;
        bool visible;
        try { visible = doc.Visible; }
        catch (System.Runtime.InteropServices.COMException ex) when (!ComArgs.IsDisconnect(ex)) { visible = false; }
        if (visible)
        {
            App.ActivateDoc3(title, false, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref err);
            return err;
        }
        // S306: the window it gets now is this server's, and so is a change the activation makes.
        var entry = Documents.Find(doc);
        bool only = entry?.OnlyServersChanges() == true;
        using var prefs = SystemPrefs();
        prefs.Integer(SystemPrefIds.RebuildOnActivation, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc);
        App.ActivateDoc3(title, false, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref err);
        if (entry is not null)
        {
            try { entry.WindowByServer = doc.Visible; }
            catch (System.Runtime.InteropServices.COMException ex) when (!ComArgs.IsDisconnect(ex)) { /* stays the user's */ }
            entry.NoteServersChanges(only);
        }
        return err;
    }

    /// <summary>
    /// S344: after a call's work in <paramref name="doc"/>, which had to be active: <paramref name="previous"/> is active again, and a
    /// document that was <paramref name="hidden"/> (a part an assembly loaded) loses the window it got. With one it stays open
    /// when the assembly closes. Its unsaved changes, save flag and stamp stay as they are, and the assembly's (VERIFIED
    /// 2026-12-24 on 2023 SP3).
    /// </summary>
    public void Back(IModelDoc2 doc, IModelDoc2? previous, bool hidden)
    {
        if (previous is null || DocLocator.SameDoc(previous, doc)) return;
        try
        {
            int err = 0;
            App.ActivateDoc3(Title(previous), false, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref err);
            if (!hidden || !doc.Visible) return;
            var entry = Documents.Find(doc);
            bool only = entry?.OnlyServersChanges() == true;
            doc.Visible = false;
            if (entry is null) return;
            entry.WindowByServer = false;
            entry.NoteServersChanges(only);
        }
        catch (System.Runtime.InteropServices.COMException ex) when (!ComArgs.IsDisconnect(ex))
        {
            Warn($"'{Title(previous)}' could not be brought back to the front as it was: {ex.Message}");
        }
    }

    public void Warn(string warning) => Op.AddWarning(warning);

    public IMathUtility Math => App.MathUtil();

    public string Title(IModelDoc2 doc) => DocumentRegistry.SafeTitle(doc);
}
