using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksMcp.Core.Com;

namespace SolidWorksMcp.Core.Documents;

/// <summary>Write permission class of an open document (design §3.6).</summary>
public enum DocClass
{
    /// <summary>Created, imported, or opened (not already open) by this server: full access.</summary>
    Owned,
    /// <summary>A user document the agent was explicitly allowed to edit (doc_activate allowEdit=true): edit, never discard.</summary>
    Adopted,
    /// <summary>Everything else: read-only for the server.</summary>
    Foreign,
}

/// <summary>
/// Tracks the documents this server knows: their handle (D1, D2, …), write class, the server's current target, the
/// update stamp after the server's last change (to detect edits by someone else) and the sketch the server opened.
/// Persisted per SOLIDWORKS session so a restarted server re-claims what it created. STA thread only.
/// </summary>
internal sealed class DocumentRegistry
{
    private readonly List<Entry> _entries = [];
    /// <summary>The files of documents this server owned in this session, closed ones included (S62 d).</summary>
    private readonly HashSet<string> _ownedPaths = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>
    /// S305: the paths an import of this server's gave documents that had no file, with SOLIDWORKS' save date of the document
    /// then: while it reads the same, the document was never saved, and a file at its path is someone else's.
    /// </summary>
    private readonly Dictionary<string, string> _noFileYet = new(StringComparer.OrdinalIgnoreCase);
    private int _next;
    private string? _file;

    internal sealed class Entry
    {
        public required IModelDoc2 Doc { get; set; }
        public required string Handle { get; init; }
        public string Title { get; set; } = "";
        public string Path { get; set; } = "";
        public DocClass Class { get; set; }
        public string How { get; set; } = "";
        public DateTime SinceUtc { get; init; } = DateTime.UtcNow;
        /// <summary>The update stamp after the server's last completed change (doc_undo holds to it); sets <see cref="StampSeen"/> too.</summary>
        public int? StampAfterLastOp
        {
            get => _stampAfterLastOp;
            set { _stampAfterLastOp = value; StampSeen = value; }
        }
        private int? _stampAfterLastOp;
        /// <summary>
        /// The update stamp after the server's last call that changed it, a failed call and a change through another
        /// document included (S57): a write warns "modified outside this server" when the stamp no longer matches.
        /// </summary>
        public int? StampSeen { get; set; }
        /// <summary>doc_undo's limit: server writes that changed the document since anyone else last changed it.</summary>
        public int ServerWrites { get; set; }
        /// <summary>The update stamp right after the last counted server write (the count holds only while it matches).</summary>
        public int? ServerWritesStamp { get; set; }
        /// <summary>
        /// The server's counted writes in order and its changes that left no SOLIDWORKS undo step (equation_set, prop_set,
        /// ...) between them: doc_undo refuses an undo that would pass over one (S79 b, S114 a, S117).
        /// </summary>
        public UndoLedger Undo { get; } = new();
        /// <summary>The sketch the server opened and is editing (null when none).</summary>
        public string? ServerSketch { get; set; }
        /// <summary>
        /// S199: a part's solid volume (m³) and bodies read by sketch_edit before it opened a finished sketch, against which
        /// sketch_finish reports what its rebuild changed (inside the sketch the features that use it read as rolled back).
        /// </summary>
        public (string Sketch, double Volume, int Bodies)? SketchEditedOver { get; set; }
        /// <summary>
        /// S65 (t): the open sketch as sketch_start (New) or sketch_edit opened it, its segment count then (construction
        /// included), against which sketch_finish {discard} checks what SOLIDWORKS left. Null for a sketch doc_undo re-opened.
        /// </summary>
        public (string Sketch, bool New, int Segments)? SketchOpened { get; set; }
        /// <summary>The last sketch the server finished in this document (feature tools default to it).</summary>
        public string? LastSketch { get; set; }
        public string? BackupPath { get; set; }
        /// <summary>The handle of the document whose doc_open loaded this one as a reference (S27).</summary>
        public string? LoadedBy { get; set; }
        /// <summary>
        /// S305: made by an import of this server's. The user's import of the same file gives its documents the same paths, so
        /// this entry stands for its own document object only, not for any document at its path.
        /// </summary>
        public bool Imported { get; set; }
        /// <summary>Opened by doc_open {readOnly:true}: the server reads it but refuses to change it (S98).</summary>
        public bool ReadOnly { get; set; }
        /// <summary>
        /// S219 (b): the update stamp right after doc_open opened it waiting for a rebuild (null otherwise): while the stamp
        /// still reads so, nothing has rebuilt or changed it since, and SOLIDWORKS' constrained status is that of before.
        /// </summary>
        public int? OpenedNeedingRebuild { get; set; }
        /// <summary>
        /// S251: the save flag set by a call of this server's that changes nothing it saves (a read: asm_interference; or
        /// doc_open's opening), named, and the update stamp it left. Holds while the flag stays set and the stamp reads so
        /// (<see cref="SaveFlag.OnlyFrom"/>); a write of the server's drops it. The flag itself is never cleared.
        /// </summary>
        public (string By, int Stamp)? FlagOnlyFrom { get; set; }
        /// <summary>
        /// S193: the access the handle had before its document was closed and opened again outside this server, when the
        /// rebuilt entry's differs (null otherwise); cleared once a call has said so.
        /// </summary>
        public string? ReopenedFrom { get; set; }
        /// <summary>S282: as <see cref="ReopenedFrom"/>, but never cleared: why a write is refused (NOT_OWNED) says it for good.</summary>
        public string? ReopenedOutsideFrom { get; set; }
        /// <summary>What doc_list and sw_status report: owned | adopted | foreign, or readOnly.</summary>
        public string Access => ReadOnly ? "readOnly" : Class.ToString().ToLowerInvariant();

        /// <summary>S193: the note that the document was closed and opened again outside this server, once; else null.</summary>
        public string? TakeReopenedNote()
        {
            if (ReopenedFrom is not string was) return null;
            ReopenedFrom = null;
            if (was == Access) return null; // adopted again by the call that meets it (doc_activate allowEdit)
            return $"{Handle} ('{Title}') was closed and opened again outside this server, so it is {Access} now, no longer {was}.";
        }
    }

    /// <summary>The document server operations act on by default (set by doc_new / doc_open / doc_activate).</summary>
    public IModelDoc2? Target { get; set; }

    public IReadOnlyList<Entry> Entries => _entries;

    /// <summary>
    /// Returns (creating if needed) the entry for <paramref name="doc"/>; new entries are Foreign. S289: an entry found by
    /// path or title whose own object is disconnected was closed and opened again outside the server, as in
    /// <see cref="Prune"/>: rebuilt here too, before the live object replaces the old one, whatever call met it first.
    /// </summary>
    public Entry Track(IModelDoc2 doc)
    {
        var e = Find(doc);
        if (e is not null && !ReferenceEquals(e.Doc, doc) && Disconnected(e.Doc))
        {
            Remember(e);
            e = Reopened(e, doc, SafePath(doc));
            Persist();
            return e;
        }
        if (e is not null)
        {
            Remember(e);
            e.Doc = doc;
            e.Title = SafeTitle(doc);
            e.Path = SafePath(doc);
            Remember(e);
            return e;
        }
        e = Seen(doc, $"D{++_next}", SafePath(doc));
        _entries.Add(e);
        if (e.Class == DocClass.Owned) Persist();
        return e;
    }

    /// <summary>A new entry for a document first seen: the user's (Foreign), unless S62 (d) claims it.</summary>
    private Entry Seen(IModelDoc2 doc, string handle, string path)
    {
        var e = new Entry { Doc = doc, Handle = handle, Title = SafeTitle(doc), Path = path, Class = DocClass.Foreign, How = "seen" };
        // S62 (d), decided by the owner: a part an assembly of this server's loaded, from a file this server owned, is the
        // server's again, not "the user's document".
        if (OwnedLoaderOf(doc, e.Path) is Entry loader)
        {
            e.Class = DocClass.Owned;
            e.How = $"loaded by {loader.Handle} from a file this server owned";
            e.LoadedBy = loader.Handle;
        }
        return e;
    }

    private void Remember(Entry e)
    {
        // S305: only a file the document has: a file put later at the path of an import never saved is not the server's.
        if (e.Class == DocClass.Owned && e.Path.Length > 0 && !_ownedPaths.Contains(e.Path) && File.Exists(e.Path) && !NeverSaved(e.Doc, e.Path))
            _ownedPaths.Add(e.Path);
    }

    /// <summary>
    /// A document an import of this server's made is the server's (S305). The caller has checked that no file lies at its path
    /// and that no document open before has it.
    /// </summary>
    public void SetImported(IModelDoc2 doc, string how)
    {
        NoteNoFile(doc);
        Track(doc).Imported = true;
        SetClass(doc, DocClass.Owned, how);
    }

    /// <summary>Records that an imported document has a path and no file there (S305), whoever it belongs to.</summary>
    public void NoteNoFile(IModelDoc2 doc)
    {
        string path = SafePath(doc);
        if (path.Length > 0 && !File.Exists(path)) _noFileYet[path] = SaveDate(doc) ?? "";
    }

    /// <summary>An import gave this path to a document that had no file (S305); <see cref="NeverSaved"/> tells whether it has one now.</summary>
    public bool GivenByImport(string path) => _noFileYet.ContainsKey(path);

    /// <summary>
    /// True while a document an import gave <paramref name="path"/> has not been saved there, by the server or by hand
    /// (S305); also when it is closed and cannot be read any more.
    /// </summary>
    public bool NeverSaved(IModelDoc2 doc, string path) =>
        _noFileYet.TryGetValue(path, out string? then) && (SaveDate(doc) is not { } now || now == then);

    /// <summary>The server wrote <paramref name="path"/>: it is its document's file from now on.</summary>
    public void Written(string path) => _noFileYet.Remove(path);

    /// <summary>SOLIDWORKS' save date of a document (of its template for one never saved); null when it cannot be read.</summary>
    private static string? SaveDate(IModelDoc2 doc)
    {
        try { return doc.SummaryInfo[(int)swSummInfoField_e.swSumInfoSaveDate] ?? ""; }
        catch (Exception ex) when (ex is COMException || ComArgs.IsDisconnect(ex)) { return null; }
    }

    /// <summary>
    /// The owned assembly that holds <paramref name="doc"/> as a component, when its file is one this server owned and it
    /// has no window of its own (only loaded as a reference: a document the user opened is visible). Else null.
    /// </summary>
    private Entry? OwnedLoaderOf(IModelDoc2 doc, string path)
    {
        if (path.Length == 0 || !_ownedPaths.Contains(path)) return null;
        try
        {
            if (doc.Visible) return null;
            foreach (var a in _entries)
            {
                if (a.Class != DocClass.Owned || ReferenceEquals(a.Doc, doc) || a.Doc.GetType() != (int)swDocumentTypes_e.swDocASSEMBLY) continue;
                // S305: the component's own document, as the user's import of the same file has the same path.
                if (((IAssemblyDoc)a.Doc).Components(false).Any(c => string.Equals(c.GetPathName(), path, StringComparison.OrdinalIgnoreCase) &&
                                                                     ((object?)c.GetModelDoc2() is not IModelDoc2 m || ReferenceEquals(m, doc))))
                    return a;
            }
        }
        catch (COMException) { /* no claim when it cannot be read */ }
        return null;
    }

    public void SetClass(IModelDoc2 doc, DocClass cls, string how, bool readOnly = false)
    {
        var e = Track(doc);
        // Never downgrade Owned to Adopted.
        if (!(e.Class == DocClass.Owned && cls == DocClass.Adopted)) e.Class = cls;
        e.How = how;
        e.ReadOnly = readOnly && cls == DocClass.Owned;
        Remember(e);
        Persist();
    }

    public DocClass ClassOf(IModelDoc2 doc) => Find(doc)?.Class ?? DocClass.Foreign;

    public bool IsOwned(IModelDoc2 doc) => ClassOf(doc) == DocClass.Owned;

    public Entry? Find(IModelDoc2 doc)
    {
        foreach (var e in _entries)
            if (ReferenceEquals(e.Doc, doc)) return e;
        string path = SafePath(doc);
        if (path.Length > 0)
        {
            foreach (var e in _entries)
                if (string.Equals(e.Path, path, StringComparison.OrdinalIgnoreCase) && !(e.Imported && !Disconnected(e.Doc))) return e;
            return null;
        }
        // Untitled document: titles are unique within a SOLIDWORKS session.
        string title = SafeTitle(doc);
        foreach (var e in _entries)
            if (e.Path.Length == 0 && title.Length > 0 && string.Equals(e.Title, title, StringComparison.Ordinal)) return e;
        return null;
    }

    public Entry? FindHandle(string handle) =>
        _entries.FirstOrDefault(e => string.Equals(e.Handle, handle.Trim(), StringComparison.OrdinalIgnoreCase));

    public void Remove(IModelDoc2 doc)
    {
        var e = Find(doc);
        if (e is null) return;
        Remember(e);
        _entries.Remove(e);
        if (Target is not null && ReferenceEquals(Target, doc)) Target = null;
        Persist();
    }

    public void Clear()
    {
        _entries.Clear();
        _ownedPaths.Clear();
        _noFileYet.Clear();
        Target = null;
        _file = null;
    }

    /// <summary>
    /// Drops entries of documents that are no longer open (and refreshes titles/paths of the rest). An entry's document is
    /// the same COM object, else the one with its path, else (both untitled) with its title. Runs before every call that
    /// needs a document. S193: an entry whose own object is disconnected (the document was closed) and whose path is open
    /// again was opened again outside the server: it keeps its handle, the rest rebuilt as for a document first seen.
    /// </summary>
    public void Prune(IReadOnlyCollection<IModelDoc2> openDocs)
    {
        int before = _entries.Count;
        foreach (var e in _entries) Remember(e);

        var open = new OpenIndex(openDocs);
        var reopened = new List<Entry>();
        _entries.RemoveAll(e =>
        {
            bool held = open.Holds(e.Doc);
            var live = held ? e.Doc : open.Find(e.Path, e.Title);
            if (live is null) return true;
            if (!held)
            {
                if (Disconnected(e.Doc)) reopened.Add(e);
                else if (e.Imported) return true; // S305: another document at its path (the user's import of the same file)
            }
            e.Doc = live;
            e.Title = SafeTitle(live);
            e.Path = open.PathOf(live);
            return false;
        });
        // After the pass, so that S62 (d)'s search for an owned loader reads every entry's live document.
        foreach (var old in reopened) Reopened(old, old.Doc, old.Path);
        if (Target is not null && !open.Holds(Target)) Target = null;
        if (_entries.Count != before || reopened.Count > 0) Persist();
    }

    /// <summary>S193: <paramref name="old"/>'s handle kept for <paramref name="live"/>, the rest as for a document first seen.</summary>
    private Entry Reopened(Entry old, IModelDoc2 live, string path)
    {
        var e = Seen(live, old.Handle, path);
        if (e.Access != old.Access) e.ReopenedFrom = e.ReopenedOutsideFrom = old.Access;
        _entries[_entries.IndexOf(old)] = e;
        return e;
    }

    /// <summary>The COM object no longer reaches a document: SOLIDWORKS closed it (RPC_E_DISCONNECTED, S193 probe).</summary>
    private static bool Disconnected(IModelDoc2 doc)
    {
        try
        {
            doc.GetTitle();
            return false;
        }
        catch (Exception ex) when (ComArgs.IsDisconnect(ex)) { return true; }
        catch (COMException) { return false; }
    }

    /// <summary>
    /// The open documents, each one's path read once and then matched in memory: compared pair by pair, an assembly of 120
    /// parts cost about 7 000 COM reads a call (S238).
    /// </summary>
    private sealed class OpenIndex
    {
        private readonly Dictionary<object, string> _paths = new(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<string, IModelDoc2> _byPath = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _shared = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, IModelDoc2> _untitled = new(StringComparer.Ordinal);

        public OpenIndex(IReadOnlyCollection<IModelDoc2> docs)
        {
            foreach (var d in docs)
            {
                string path = SafePath(d);
                _paths[d] = path;
                if (path.Length > 0)
                {
                    if (!_byPath.TryAdd(path, d)) _shared.Add(path);
                }
                else _untitled.TryAdd(SafeTitle(d), d);
            }
        }

        /// <summary>More than one open document has this path (two imports of one file, neither saved).</summary>
        public bool Shared(string path) => _shared.Contains(path);

        public bool Holds(IModelDoc2 doc) => _paths.ContainsKey(doc);

        public string PathOf(IModelDoc2 doc) => _paths[doc];

        /// <summary>The document with this path or, for an empty one, the unsaved document with this title.</summary>
        public IModelDoc2? Find(string path, string title) =>
            path.Length > 0 ? _byPath.GetValueOrDefault(path) : _untitled.GetValueOrDefault(title);
    }

    // ------------------------------------------------------------------ persistence

    private sealed record Saved(string Handle, string Title, string Path, DocClass Class, string How, string? BackupPath, bool ReadOnly = false,
        bool Imported = false, string? NoFileThen = null);

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };

    /// <summary>Binds the registry to one SOLIDWORKS session and re-claims documents recorded by an earlier server.</summary>
    public void Load(string dataDir, int swPid, DateTime swStartUtc, IReadOnlyCollection<IModelDoc2> openDocs)
    {
        _file = System.IO.Path.Combine(dataDir, $"registry-{swPid}-{swStartUtc.Ticks}.json");
        if (!File.Exists(_file)) return;
        try
        {
            var saved = JsonSerializer.Deserialize<List<Saved>>(File.ReadAllText(_file), Json) ?? [];
            var open = new OpenIndex(openDocs);
            foreach (var s in saved)
            {
                var doc = open.Find(s.Path, s.Title);
                if (doc is null || s.Class == DocClass.Foreign) continue;
                if (s.Imported && s.Path.Length > 0 && open.Shared(s.Path)) continue; // S305: which of the two is not known
                if (s.NoFileThen is not null) _noFileYet[s.Path] = s.NoFileThen;
                var e = Track(doc);
                e.Imported = s.Imported;
                e.Class = s.Class;
                e.How = s.How + " (re-claimed)";
                e.BackupPath = s.BackupPath;
                e.ReadOnly = s.ReadOnly;
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException) { /* start fresh */ }
    }

    private void Persist()
    {
        if (_file is null) return;
        try
        {
            var data = _entries.Where(e => e.Class != DocClass.Foreign)
                .Select(e => new Saved(e.Handle, e.Title, e.Path, e.Class, e.How, e.BackupPath, e.ReadOnly,
                    e.Imported, _noFileYet.GetValueOrDefault(e.Path))).ToList();
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(_file)!);
            File.WriteAllText(_file + ".tmp", JsonSerializer.Serialize(data, Json));
            File.Move(_file + ".tmp", _file, overwrite: true);
        }
        catch (IOException) { /* best effort */ }
    }

    // ------------------------------------------------------------------ safe accessors

    /// <summary>Titles and paths read over COM so far, so that a live test can hold what one call reads (S238).</summary>
    internal static long DocReads;

    internal static string SafeTitle(IModelDoc2 doc)
    {
        DocReads++;
        try { return doc.GetTitle() ?? ""; }
        catch { return ""; }
    }

    internal static string SafePath(IModelDoc2 doc)
    {
        DocReads++;
        try { return doc.GetPathName() ?? ""; }
        catch { return ""; }
    }
}
