using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Documents;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using SolidWorksMcp.Server.Hosting;

namespace SolidWorksMcp.Server.Tools;

[McpServerToolType, Toolset("documents")]
public sealed class DocumentTools(SwSession session)
{
    private readonly DocumentService _svc = new(session);

    [McpServerTool(Name = "doc_new", Title = "New document", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Creates a new part, assembly or drawing (owned by this server) and makes it the target. A drawing starts as A3 " +
                 "landscape, ISO format, first angle, 1:1 (drw_sheet_setup changes it); with a default template SOLIDWORKS does not " +
                 "ship, its sheet and units stay.")]
    public async Task<string> DocNew(
        [Description("part | assembly | drawing")] string type = "part",
        [Description("mmgs (default: mm, g, s) | cgs | mks | ips | template (the template's).")] string? units = null,
        [Description("Template file (.prtdot/.asmdot/.drwdot); default: the user's.")] string? template = null,
        [Description("Document name (the file name when saved).")] string? name = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.NewAsync(type, units, template, name, cancellationToken));

    [McpServerTool(Name = "doc_list", Title = "List documents", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Lists open documents: handle (D1…), path, dirty, units, access (owned: opened by this server; adopted: by the user, edits " +
                 "allowed; foreign: by the user, read-only; readOnly: opened so); loadedBy: the document whose doc_open loaded this one " +
                 "(closing it may close this one).")]
    public async Task<string> DocList(
        [Description("owned (not foreign) | dirty | owned,dirty (either); the rest counted (total).")] string? filter = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.ListAsync(filter, cancellationToken));

    [McpServerTool(Name = "doc_activate", Title = "Activate document", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Makes a document active and the session's target. With allowEdit=true a user document becomes editable " +
                 "(a backup copy is saved first): only when the user asked you to change it.")]
    public async Task<string> DocActivate(
        [Description("Handle (D2), title or path of an open document.")] string doc,
        [Description("Allow this server to modify the user's document (never rename it).")] bool allowEdit = false,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.ActivateAsync(doc, allowEdit, cancellationToken));

    [McpServerTool(Name = "doc_save", Title = "Save document", ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Saves the target document. mode: inPlace (existing file), as (the document becomes the new file; owned documents " +
                 "only) or copy (writes a copy, the document is unchanged). all or references saves the unsaved documents this server owns in " +
                 "place, parts first, and lists the others with why. Relative paths go under Documents\\solidworks-mcp. Existing files need " +
                 "overwrite=true (one not as this server wrote it is backed up first).")]
    public async Task<string> DocSave(
        [Description("inPlace | as | copy")] string mode = "inPlace",
        [Description("Target file for as/copy (a part also .sldlfp; extension added if missing).")] string? path = null,
        [Description("Replace an existing file.")] bool overwrite = false,
        [Description("Document (handle, title or path); default: the target document.")] string? doc = null,
        [Description("Save every open document.")] bool all = false,
        [Description("Save doc and what it references.")] bool references = false,
        CancellationToken cancellationToken = default) =>
        SavePlan.Many(mode, path, overwrite, doc, all, references)
            ? ResultJson.Serialize(await _svc.SaveManyAsync(doc, all, cancellationToken))
            : ResultJson.Serialize(await _svc.SaveAsync(doc, mode, path, overwrite, cancellationToken));

    [McpServerTool(Name = "doc_pack", Title = "Pack and Go", ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Pack and Go: copies a saved part, assembly or drawing with every file it references (and the models' drawings) into one " +
                 "folder. The open document stays as it is. Verified: every copy is written and references the copies only. A document " +
                 "open read-only is refused (its copies would reference the originals). Drawings are found only next to each model under " +
                 "its name.")]
    public Task<string> DocPack(
        IProgress<ProgressNotificationValue> progress,
        [Description("Target folder (relative paths go under Documents\\solidworks-mcp); default <name>_pack.")] string? folder = null,
        [Description("Put this before every copied file's name.")] string? prefix = null,
        [Description("Put this after every copied file's name.")] string? suffix = null,
        [Description("Also copy the drawings of the models.")] bool includeDrawings = true,
        [Description("All copies in one folder (else the original folder structure).")] bool flatten = true,
        [Description("Replace existing files (backed up unless this server's, unchanged).")] bool overwrite = false,
        [Description("Document (handle, title or path); default: the target document.")] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(new PackService(session).PackAsync(new DocPackRequest
        {
            Doc = doc, Folder = folder, Prefix = prefix, Suffix = suffix, IncludeDrawings = includeDrawings, Flatten = flatten, Overwrite = overwrite,
        }, cancellationToken), progress, "doc_pack");

    [McpServerTool(Name = "doc_close", Title = "Close document", ReadOnly = false, Destructive = true, Idempotent = false, OpenWorld = false)]
    [Description("Closes a document this server owns or only loaded, or the user allowed. Unsaved changes need save=true or " +
                 "discard=true; one opened readOnly closes without them, its changes discarded. Says of each document closed with it " +
                 "whether it was saved.")]
    public async Task<string> DocClose(
        [Description("Save before closing (it must have a file).")] bool save = false,
        [Description("Throw away unsaved changes (adopted or loaded: only this server's, a copy is kept).")] bool discard = false,
        [Description("Document (handle, title or path); default: the target document.")] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.CloseAsync(doc, save, discard, cancellationToken));
}
