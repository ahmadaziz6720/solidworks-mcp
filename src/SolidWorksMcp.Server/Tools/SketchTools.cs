using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using SolidWorksMcp.Core;
using SolidWorksMcp.Core.Model;
using SolidWorksMcp.Core.Services;
using SolidWorksMcp.Server.Hosting;

namespace SolidWorksMcp.Server.Tools;

[McpServerToolType, Toolset("sketch")]
public sealed class SketchTools(SwSession session)
{
    private readonly SketchService _svc = new(session);

    [McpServerTool(Name = "sketch_start", Title = "Start sketch", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Opens a new sketch on a plane ({name:'top'|'front'|'right'} or a plane's name) or on a planar face ({id:'F3'} or " +
                 "{at:[x,y,z]}). Returns the sketch name, its frame in model space (origin, axes, normal) and for a face " +
                 "its extents in sketch coordinates. SOLIDWORKS may still snap; sketch_add warns of it.")]
    public async Task<string> SketchStart(
        [Description("Plane or planar face to sketch on.")] EntityRef? on = null,
        [Description("Open a 3D sketch instead (points are then model [x,y,z]).")] bool threeD = false,
        [Description("Document (handle, title or path); default: the target document.")] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.StartAsync(doc, on, threeD, cancellationToken));

    [McpServerTool(Name = "sketch_add", Title = "Add sketch entities", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Draws entities in the open sketch, all or nothing. Points: [x,y] sketch mm or [x,y,z] model mm (projected). Kinds and fields: " +
                 "line/centerline {from,to}; polyline {points,closed}; rectangle {corners:[p1,p2]} or {center,widthMm,heightMm}; " +
                 "circle {center,radiusMm|diameterMm}; arc {start,mid,end} or {center,radiusMm,startDeg,endDeg} (CCW); slot {from,to,widthMm}; " +
                 "polygon {center,sides,circumradiusMm|inradiusMm,rotationDeg}; ellipse {center,majorRadiusMm,minorRadiusMm,rotationDeg}; " +
                 "spline {points}; point {at}. Any kind: construction, label. Returns per entity its segments (rectangle sides, a centre " +
                 "rectangle's diagonals), relations SOLIDWORKS made, ends merged where they meet, and the contour status (extrudes need closed loops).")]
    public async Task<string> SketchAdd(
        [Description("Entities to draw, e.g. [{kind:'rectangle',center:[0,0],widthMm:100,heightMm:60}].")] SketchEntity[] entities,
        [Description("Document (handle, title or path); default: the target document.")] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.AddAsync(doc, entities, cancellationToken));

    [McpServerTool(Name = "sketch_import", Title = "Import DXF/DWG", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("A DXF or DWG drawing into a new sketch on a plane or flat face of the part, with the " +
                 "drawing's coordinates and unit; coincident ends are merged. Returns the segments by type and their extents (mm, sketch " +
                 "coordinates); feature tools use it next.")]
    public Task<string> SketchImport(
        IProgress<ProgressNotificationValue> progress,
        [Description("The .dxf or .dwg file.")] string path,
        [Description("Plane or flat face (default: the Front plane).")] EntityRef? on = null,
        [Description("The drawing's unit: mm | cm | m | in | ft.")] string units = "mm",
        [Description("Document (handle, title or path); default: the target document.")] string? doc = null,
        CancellationToken cancellationToken = default) =>
        Output.Json(new SketchImportService(session).ImportAsync(new SketchImportRequest { Doc = doc, Path = path, On = on, Units = units }, cancellationToken),
            progress, "sketch_import");

    [McpServerTool(Name = "sketch_finish", Title = "Finish sketch", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Closes the open sketch. Returns its segment and relation counts, constrained and contour status (closed/open " +
                 "loops, regions). Feature tools use it by default.")]
    public async Task<string> SketchFinish(
        [Description("Drop the changes since sketch_start/sketch_edit; a new sketch is removed.")] bool discard = false,
        [Description("Document (handle, title or path); default: the target document.")] string? doc = null,
        CancellationToken cancellationToken = default) =>
        ResultJson.Serialize(await _svc.FinishAsync(doc, discard, cancellationToken));
}
