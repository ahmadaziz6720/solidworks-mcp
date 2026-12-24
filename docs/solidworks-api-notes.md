# SOLIDWORKS API notes (verified live)

These notes come from live testing on **SOLIDWORKS Premium 2025 SP1.2 (revision 33.1.2)**, Windows 11. Each item is
marked:
- **VERIFIED**: the effect was confirmed by geometry, such as a volume, bounding box, face count, file header or screenshot.
- **UNRESOLVED**: still failing after the attempts listed.

The recipes were proven in SolidWorks' own BASIC macro engine (late bound). The API calls are identical from C#, where
the interop types give the signatures. Argument lists are given in the API's parameter order. All API lengths are in
**meters** and all angles in **radians**.

Signatures can be looked up in a local typelib dump: `python tools/dump_typelib.py` (needs pywin32) reads the installed
type libraries and writes `sldworks_api.txt`, `swconst_enums.txt`, `swcommands.txt` and `simulation_api.txt` to
`artifacts/typelib/`, which git ignores. The format is `Interface.Member | kind | dispid | nparams | (Name:TYPE, ...) -> RET`.

---

## 1. Connection, documents, units
- **Attach.** `GetActiveObject` via P/Invoke (oleaut32) plus `CLSIDFromProgID("SldWorks.Application")`, then cast to
  `ISldWorks`. VERIFIED from .NET 10 with embedded interop types (NoPIA).
- **Revision.** `ISldWorks.RevisionNumber()` returns `"33.1.2"`; that is SOLIDWORKS 2025 SP1.2.
- **Cost of a COM call.** From another process one small call (`RevisionNumber`, `GetPathName`) took 1.2 to 1.9 ms on
  2023 SP3 with nothing open and 33 to 35 ms with an assembly of 60 parts open, SOLIDWORKS using CPU at every call. With
  `ISldWorks.CommandInProgress = true` it takes 0.1 ms in both (VERIFIED 2026-12-17). **It is a counter, not a switch**:
  after three `true` it reads true until the third `false`; it does not go below zero; and a `true` left by a process that
  has ended stays. Take it down until it reads false, after
  the COM objects are released: a release costs the same as a call. `SwSession` does this for each operation.
- **Default templates.** `ISldWorks.GetUserPreferenceStringValue(swDefaultTemplatePart = 8)` (assembly 9, drawing 10). On
  the test machine `Part.PRTDOT` was **CGS**. MBD templates (`templates\MBD\part 0051mm to 0250mm.prtdot`) are MMGS.
- **Units.**
  - `IModelDocExtension.SetUserPreferenceInteger(swUnitSystem = 263, 0, swUnitSystem_MMGS = 5)` sets a document to mm
    (VERIFIED). The values are 1 CGS, 2 MKS, 3 IPS, 4 custom, 5 MMGS.
  - The linear unit is preference 47 (`swUnitsLinear`): 0 mm, 1 cm, 2 m, 3 in.
  - These are *document* preferences and need no restore.
- **Activate.** `ISldWorks.ActivateDoc3(title, false, 0, ref errors)` takes the title without an extension. VERIFIED.
  On 2023 SP3, activating a document with no window of its own (`Visible` false: a part an assembly loaded) writes the
  rebuild option into the system preference `RebuildOnActivation` (230), 0 -> 1; a visible document leaves it alone
  (VERIFIED 2026-11-14). `SwContext.ActivateDoc` holds it in a `PreferenceScope` for such a document.
  The document gets a window by it and keeps it when another is activated, so it stays open when its assembly closes.
  `IModelDoc2.Visible = false`, another document active, takes the window back: unsaved changes, save flag and update stamp
  stay, the assembly's too, and the part closes with the assembly again (VERIFIED 2026-12-24 on 2023 SP3, S344).
  Whatever activates a document for a read ends with `SwContext.Back`, which does this (S344, S349).
- **Pack and Go** (VERIFIED 2026-10-31). `IModelDocExtension.GetPackAndGo()` → `IPackAndGo`: as SOLIDWORKS' example does it,
  set `IncludeDrawings`, read `GetDocumentNames` and `GetDocumentSaveToNames`, then `SetSaveToName(true, folder)`,
  `FlattenToSingleFolder`, `AddPrefix`/`AddSuffix`, read the targets again, and `SavePackAndGo(pg)` (0 = success per file).
  Two traps: **it works on the active document** (called through an assembly while its drawing was active, it packed the
  drawing alone), and **it leaves out files under the Windows temp folder** (an assembly there listed only itself, the
  same files under Documents listed both parts). `ISldWorks.GetDocumentDependencies2(path, true, false, false)` (pairs of
  name and full path as last saved) shows what the file needs, so compare before saving; on the copies it confirms they
  reference each other. `ISldWorks.CopyDocument` would rename references too, but needs every document closed.
  References missing on disk are no obstacle (VERIFIED 2026-12-24 on 2023 SP3, S212): Pack and Go lists and copies the rest, each
  status 0, and the copies keep the old paths of the missing ones. A suppressed component of a moved project is given by its
  stored path, gone since the move; `GetDocumentDependencies2(path, true, true, false)` (searchflag) gives the file SOLIDWORKS
  finds, as Pack and Go lists it. Copies checked while the originals are open under the same names (no prefix or suffix) read as
  referencing the originals, though their own files hold the copies' paths (S176): `StoredReferences.Strays` reads both, as a
  file also holds its own old path and that of a part a virtual component was made from. **Into a folder under the Windows temp
  folder it writes plain copies**, each status 0, that still reference the originals, whatever the names (VERIFIED 2026-12-24).
  A virtual component is listed among the names and written inside its assembly only: fewer statuses than names (S317). A part on
  disk inside a virtual subassembly is copied and repointed; `GetDocumentDependencies2` shows the original there while it is open.
- **Which file a reference loads** (VERIFIED 2026-12-23 on 2023 SP3, S211). A loaded document of the reference's file name is
  taken first, whatever its folder; nothing reports it, but for an "internal id mismatch" when the two files are not copies of
  each other. A save of the assembly then stores the wrong path. With none loaded, the first there is of: the Referenced
  Documents folders when `swUseFolderSearchRules` (toggle 0) is on; the file name in the assembly's own folder; there under the
  last folder of the stored path, its last two, …; the same, with at least one folder, in each folder above; the stored path.
  So a copied or moved project loads its own files, and a stray file beside an assembly wins over the stored one. The folder
  is that of the assembly the reference is in, not of the top one.
  With a same-named document open, `GetDocumentDependencies2` and `IModelDoc2.GetDependencies2` give that one's path, with any
  flags, the assembly open or not. The stored path is only in the file (SOLIDWORKS 2015 or later): its stream `Header2`, raw
  deflate, holds the referenced paths and the file's own as UTF-16 strings, and `ReplaceReferencedDocument` changes them there;
  `swXmlContents/COMPINSTANCETREE` lists them too but is not changed by it. `StoredReferences` reads the first.
- **Saving an assembly's parts.** `Save3(swSaveAsOptions_Silent)` of an assembly writes its own file and its virtual parts (in
  the `VC~~` folder of SOLIDWORKS' temp folder), and leaves the file and the save flag of every other part and subassembly as they
  are. Saved parts first, then subassemblies, then the assembly, none is unsaved again (VERIFIED 2026-12-23 on 2023 SP3, S187).
- **Close.** `ISldWorks.CloseDoc(title)` closes without prompting; unsaved changes are discarded.
  - Closing a document that has **Simulation studies** shows a modal "Do you want to save Simulation data?" (Yes/No)
    dialog.
  - Closing a non-active document can switch the active document to an unexpected one.
  - A part or subassembly an open assembly or drawing uses stays loaded (VERIFIED 2026-12-23 on 2023 SP3, S137): `CloseDoc`
    takes its window and its save flag (`GetSaveFlag` false), discards nothing (the changes stay in memory) and marks the
    assembly or drawing changed. No dialog, no error.
  - What a closed document had loaded closes with it, but for two (VERIFIED 2026-12-23 on 2023 SP3, S230): one that got a
    window meanwhile (a subassembly activated while its parent was open), with its own parts, and a derived or mirrored part's
    source, which opening the derived part (or an assembly of it) opens in a window of its own, behind. The source is
    loaded only when it changed since the derived part was saved, and `CloseDoc` of it works with the derived part open.
  - A damaged document raised `RPC_E_SERVERFAULT` from `CloseDoc` and `QuitDoc` while it was active (see §3 Patterns).
    `ClearSelection2` and `ClearUndoList` didn't help, but it closed once another document was active.
- **Titles.** `GetTitle()` omits the extension when Explorer hides extensions. Drawing titles are `"<name> - Sheet1"`.
- **List documents.** `ISldWorks.GetDocuments()` returns an `object[]` of `ModelDoc2` (typed access works).
- **Save As.** `IModelDocExtension.SaveAs(path, 0, swSaveAsOptions_Silent = 1, null, ref err, ref warn)`. The option value
  **3** (silent + copy) saves a copy. It **overwrites silently**. The destination folder must exist, otherwise the error is 1.
- **Import STEP/IGES.** `ISldWorks.GetImportFileData(path)` → `LoadFile4(path, "r", importData, ref err)`. VERIFIED: it
  opens a new unsaved part.
  - `OpenDoc6` with type Part on a `.step` file fails with error 2097152 (`swFileRequiresRepairError`).
  - **An AP242 file** (`FILE_SCHEMA` `AP242_MANAGED_MODEL_BASED_3D_ENGINEERING_MIM_LF`): the reader shows a modal
    "Warning: The file being read in is not a STEP AP203 or AP214 file. Do you want to continue ?" (title "SOLIDWORKS",
    Yes/No) beside its "Progress..." window ("Parsing file, pass 1"), inside `LoadFile4`; Yes imports it (an AP214
    file given that schema name: one solid, its volume), No ends the import.
    2023 SP3 writes no AP242 here (`SaveAs` with integer 75 = 242 writes AP203). VERIFIED on 2023 SP3 (S188 b).
    **The question shows only while SOLIDWORKS is the foreground window**: behind another window (minimized or not)
    the reader waits in a sleep loop, "Progress..." up, no dialog at all, the main window enabled, the CPU idle,
    for good; posted `WM_ACTIVATEAPP`/`WM_ACTIVATE` do not wake it, `SetForegroundWindow` on the main window does
    (the question within a second). doc_open's watchdog brings SOLIDWORKS to the front while "Progress..." reads
    "Parsing file" for a file whose `FILE_SCHEMA` is neither `AUTOMOTIVE_DESIGN` nor `CONFIG_CONTROL_DESIGN`,
    until a question is answered. VERIFIED on 2023 SP3 (S285).
  - **Two STEP translators, chosen by 3D Interconnect** (system toggle 691; VERIFIED 2026-12-22 on 2023 SP3, the system's
    decimal separator a comma; S297). Off, the older one stops reading a number at its decimal point and drops the exponent
    too: 2.75 is read as 2, `27.5E-1` as 27, places and directions alike, so bodies come in with wrong sizes or as surfaces.
    On, a part's STEP is read right. With 791 (maintain links) off as well it gives plain bodies (`Imported1`, no link); with
    791 on a linked `MBimport` feature. 686 (solids and surfaces) off makes it refuse the file (error 1).
    `swUseSystemSeparatorForDims` (82) with a point as separator does not change the older one. **It cuts only after a STEP
    export in the same process** (VERIFIED 2026-12-24, twice, each on a fresh SOLIDWORKS; S336, §11): the same part's STEP came in exact before
    one, cut after it, exact again once the locale was put back. In a process that reads numbers right it brings an assembly STEP in whole
    too: solids, their places and a 45° turn about [1, 1, 0] exact (VERIFIED 2026-12-24, S337; the cases of S5 were met in the state).
    **3D Interconnect loses the placements of an assembly STEP**: every component at the origin, unturned, fixed, by
    `LoadFile4` and `InsertImportedComponent` alike, whatever 579, 701, 161, 183, 207, 220 or 769 say, AP203 too; a part
    with a `MAPPED_ITEM` likewise. Its components' paths are in SOLIDWORKS' working directory. The older translator, in the state above,
    keeps the whole-number places and loses the turns. An assembly by Parasolid (`.x_t`) comes in right.
    It titles each import `<file>.SLDPRT`, twice alike too; `SetTitle2` renames it, a taken name numbered.
  - A STEP with an assembly level in its product structure (one written from an assembly, even of one part) comes in as
    an **assembly**, with 3D Interconnect off too (VERIFIED 2026-11-13 on 2023 SP3). Its components point to
    `<step name>_1.sldprt` next to the STEP, not written until saved; the bodies are read through the components
    (`IComponent2.GetBodies3`), the assembly document has none. The import also leaves an **empty part** ("Part2", no bodies)
    open, used by nothing: closing it leaves the assembly whole.
    **The parts of such an import are not in `GetDocuments`** until something asks a component for its document
    (`IComponent2.GetModelDoc2`), subassemblies only at times (VERIFIED 2026-12-23 on 2023 SP3, S305). Each has a path beside
    the STEP and no file; a name on disk or open there gets `_1`, `_2`, except against another import of the same STEP not
    saved yet: both then hold documents of the same paths. The assembly's save writes the parts to those paths, over a file put
    there since the import; with one component suppressed it writes none of them. `SummaryInfo[swSumInfoSaveDate]` of a part
    never saved is its template's date, and changes with its first save.
- **Undo.** `IModelDoc2.EditUndo2(steps)`. Several API calls as one step: `IModelDocExtension.StartRecordingUndoObject()` ...
  `FinishRecordingUndoObject2(name, false)`, false and no step left when nothing changed (VERIFIED on 2023 SP3, two deletes and an
  equation's in one). An undo of a delete brings the features back with their ids, and the equations. **A dimension's COM object
  (`Parameter(name)`, `GetDimension2`) got before its feature is deleted and released after it crashes SOLIDWORKS at the undo**, the
  user's Ctrl+Z too (heap corruption, or RPC_E_SERVERFAULT at the next read of a dimension): release them before the delete. A
  feature's object does no harm; nor did a dimension's when an undo took its boss away and a redo brought it back (VERIFIED
  2026-12-22, 2023 SP3, S304).
- **What the update stamp does not tell.** On a part, a custom property, the appearance, the summary information, the unit
  system and a feature's name set the save flag and leave `GetUpdateStamp` as it was; a dimension, the material and a
  rebuild move it. A forced rebuild of an assembly marks its parts changed and moves their stamps; an insert, a mate and a
  plain rebuild do not. The file of a loaded document, window or not, cannot be replaced on disk (VERIFIED 2026-12-23 on
  2023 SP3, S306).
- **External references** (VERIFIED 2026-12-23, 2023 SP3, S185): `ListExternalFileReferences2` of `IFeature` and of
  `IModelDocExtension`, its out parameters as `object`, gives parallel arrays: the assembly it was made in (a derived part: its source),
  the component's file, the feature (`Sketch1  of  Boss-Extrude1` for an absorbed sketch, two spaces each side), the kind, the status, the entity
  (`Point1@Sketch2 of sub<1>/plate<1>`, a face or edge only `Face of plate<1>`) and the component that holds it. The status, as
  `swExternalReferenceStatus_e` names it and as observed:

  | Status | Observed |
  |---|---|
  | 0 broken | after `IFeature.UpdateExternalFileReferences` with 1 (break all): the geometry stays, no error |
  | 1 locked | after the same with 2 (lock all); 3 (unlock all) gives 3 again |
  | 3 in context | its assembly is open and the component there |
  | 4 out of context | its assembly is not open, or the component is suppressed, **or deleted**; the entity is then only `SketchEntity` or `Face`, its file empty |
  | 5 dangling | the component is there, the entity (a sketch) deleted in it; or a sketch of the assembly itself deleted |

  Not seen: 2. A deleted component leaves error 1 as a warning on the sketch and 51 on the component, but none on an extrude up to its face. A
  derived part lists its body twice, 3 and 4. An assembly's `IModelDocExtension` lists what its components at every level hold, in 4 to 8 ms for
  60 components; a subassembly lists those made in its parent too. The order of the rows changes between calls.
- **Locking external references** (VERIFIED 2026-12-24, 2023 SP3, S185): `IModelDoc2.LockAllExternalReferences` and `UnlockAllExternalReferences`,
  and `UpdateExternalFileReferences` with 2 and 3 of the part's `IModelDocExtension` and of `IComponent2`, do the same on a part, saved or
  virtual, in a window or not, active or not, at any level: every reference of the part, whatever swExternalFileReferencesConfig_e is given, in all
  its configurations. **They return nothing** (a macro reads the empty result as False): read the statuses. On an assembly's document
  they do nothing, without a word. A reference broken stays 0; one whose component is suppressed or gone locks too, and unlocked is 4. The lock
  is one undo step, taken back from the assembly or the part, and saved with the part's file. `IFeature.UpdateExternalFileReferences`
  with 1 on one sketch broke the references of the part's other sketch too. Locked, the shape stays, but a part made on a face
  (`InsertNewPart2`) still moves with that face: its place is held by the assembly's own in-place mate.
- **A sketch edited in the assembly** (`EditPart2`): `ISketchPoint.Select4` and `ISketchSegment.Select4` of its own entities return true and select
  nothing; `SelectByID2("Point2@Sketch3@part-1@asm", "SKETCHPOINT", ...)` selects, and another component's point goes by `IComponent2.GetCorresponding`
  and `Select4` (VERIFIED 2026-12-23, 2023 SP3).
- **What a delete leaves.** `DeleteSelection2(3)` of a boss and a cut in it leaves the cut's sketch when that is no child of the boss.
- **Two Sheet-Metal features.** With an edge flange added, `IFeatureManager.GetFeatures(false)` gives another `SheetMetal` feature
  (name, id) in place of the one the tree walk (`FirstFeature`, `GetNextFeature`) and `FeatureByName` give.

## 2. Selection
- **`IModelDocExtension.SelectByID2(name, type, x, y, z, append, mark, callout, 0)`.** x, y, z are **model coordinates in
  meters**, even while editing a sketch. VERIFIED type strings:

| Type | Name format |
|---|---|
| `PLANE` | `"Front Plane"`, `"Plane1"`, and in assemblies `"Front Plane@part-1@Assem1"` |
| `SKETCH` | `"Sketch1"` |
| `SKETCHSEGMENT` | a bare `"Line3"` **only while that sketch is open** (`"Line3@Sketch2"` fails there) |
| `EXTSKETCHSEGMENT` | `"Line1@Sketch1"` (sketch closed) |
| `SKETCHPOINT` | name, or `""` plus model XYZ |
| `EXTSKETCHPOINT` | `""` plus XYZ (a 3D-sketch point) |
| `BODYFEATURE` | feature names |
| `AXIS` | `"Axis1"` (**not** `REFAXIS`) |
| `REFERENCECURVES` | `"Helix/Spiral1"` |
| `SOLIDBODY` / `SURFACEBODY` | body name (**not** `BODY`) |
| `COMPONENT` | `"ring-1@Assem1"` |
| `FACE` / `EDGE` / `VERTEX` | `""` plus XYZ (names like `Face<1>` never resolve) |

- `SelectByID2("", "FACE", xyz)` **failed on a face of a surface body**, but `face.Select4(append, selectData)` worked.
  Geometric resolution followed by `IEntity.Select4` is therefore the robust approach.
- **Marks:** `ISelectionMgr.CreateSelectData()` returns a `SelectData`; set `.Mark = n`, then `entity.Select4(append, data)`.
- **Selection persists** between calls, so a previous selection can leak into the next feature. Clear it with
  `ClearSelection2(true)`.
- **Pick points.** `IFace2.GetClosestPointOn(x, y, z)` gives a point on a face; `IEdge.GetClosestPointOn`, and
  `IEdge.GetCurveParams2()` (`[start xyz, end xyz, t0, t1, …]`) with `IEdge.Evaluate2((t0 + t1)/2, 0)` give a mid-edge
  point. Both VERIFIED.
- **A sketch segment's curve is untrimmed.** `ISketchSegment.GetCurve()` of a line gives `GetEndParams` -10000 to
  10000 (m), of an arc its whole circle (0 to 2π); a spline's is its own. The segment's span: `ICurve.ReverseEvaluate`
  of its start and end points (sketch space), on a circle the side whose `GetLength3` is `ISketchSegment.GetLength()`.
  VERIFIED (2023, S173).
- **Persistent references:** `IModelDocExtension.GetPersistReference3(entity)` returns a `byte[]`;
  `IModelDocExtension.GetObjectByPersistReference3(bytes, out status)` resolves it back (status 0 ok, 1 invalid, 2 suppressed, 4 deleted). Persistent ids do NOT follow splits or merges: re-check a stored signature after resolving.

## 3. Sketching
- **Open.** Select a plane or face, then `ISketchManager.InsertSketch(true)`, which **toggles**: called again it closes the
  sketch.
  - A **3D sketch** is `Insert3DSketch(true)` (also a toggle).
  - `IModelDoc2.EditSketch()` re-opens a selected sketch (VERIFIED). `IModelDoc2.MenuCommand` doesn't exist.
- **Active sketch.** `ISketchManager.ActiveSketch` is null when none is open, in parts and assemblies. **In a drawing
  it is never null** (VERIFIED 2023 SP3): it names the sheet's own sketch from the new drawing on (`IDrawingDoc.
  GetFirstView().GetSketch()`), and the active view's own sketch once a view is activated, as for a section line.
  `InsertSketch(true)` does not clear it, and `ActivateSheet` only moves it back to the sheet's. Neither is a sketch in
  edit: compare with those two before treating it as open (`SwExt.SketchInEdit`).
- **Mass properties** return **zeros while a sketch is open**.
- **Inference / snapping.** `ISketchManager.AddToDB = true` disables it. It persists across calls on that document.
  - With it off, a circle drawn near a helix came out as r 0.9289 instead of 1 and gained a driven dimension. With
    `AddToDB = true` the radius was exact and no relations were added. VERIFIED.
  - Corner rectangles still form closed profiles with `AddToDB` on. VERIFIED.
- **Entities** (sketch coordinates in meters, z = 0):
  - `CreateLine`, `CreateCenterLine`, `CreateCircleByRadius(cx, cy, 0, r)`, `CreateArc(cx, cy, 0, sx, sy, 0, ex, ey, 0, dir)`
    where dir +1 = CCW. **In a 3D sketch** dir turns about the normal start × end, not +z: +1 always gives the arc under
    180°, -1 the one over it (270° asked with +1 came out as 90°). Within about 0.01° of 180° that normal is +z, so -1
    then draws the wrong half; `Create3PointArc` is right there. VERIFIED 2026-12-24, 2023 (S319).
  - `CreateCornerRectangle`, `CreateCenterRectangle(cx, cy, 0, cornerX, cornerY, 0)`.
  - `CreatePolygon(cx, cy, 0, vx, vy, 0, sides, inscribed)`, `CreateSpline2((double[] xyz…), true)`, `CreatePoint`.
  - Text: `IModelDoc2.InsertSketchText(x, y, 0, text, 0, 0, 0, 100, 100)`.
  - `CreateEllipse(center, majorPoint, minorPoint)`. Pass the minor point exactly perpendicular to the major axis. The
    old server's rotated ellipse came out wrong (a 8 → 8.124).
- **Naming.** Circles are named **ArcN**. Centerlines are LineN with `ConstructionGeometry = true`. Names count up per
  sketch in creation order. Polygons add a construction circle.
- **Geometry readback.** `ISketch.GetSketchSegments()`; `ISketchSegment.GetName()`, `.GetType()` (0 line, 1 arc, 2 ellipse,
  3 spline, 4 text), `.ConstructionGeometry`, `.GetLength()`. `ISketchLine.GetStartPoint2/GetEndPoint2` return
  `SketchPoint` (.X/.Y). `ISketch.GetArcs2` returns 16 doubles per arc: center at [12..14], start at [6..8].
- **Sketch-to-model transform.** `ISketch.ModelToSketchTransform.Inverse()` applied to points through
  `IMathUtility.CreatePoint`. Plane mappings:

| Sketch on | Model point | Normal |
|---|---|---|
| Front Plane | (x, y, 0) | +Z |
| Top Plane | (x, 0, **−y**) | +Y |
| Right Plane | (0, y, **−x**) | +X |
| Top face (normal +Y) | like Top Plane | +Y |

- **Relations.** `IModelDoc2.SketchAddConstraints(id)` ignores unknown ids, and ids that don't fit the selection,
  silently.
  - VERIFIED ids: `sgHORIZONTAL`, `sgVERTICAL`, `sgPARALLEL`, `sgPERPENDICULAR`, `sgTANGENT`, `sgCONCENTRIC`, `sgCOINCIDENT`,
    `sgSYMMETRIC` (two points plus a centerline), `sgFIXED`, `sgSAMELENGTH` (equal), `sgCOLINEAR`, `sgATMIDDLE` (midpoint),
    `sgATINTERSECT`.
  - **Two points level/plumb:** `sgHORIZPOINTS` / `sgVERTPOINTS` (types 25 / 26). `sgHORIZONTAL` and `sgVERTICAL` do
    nothing for two points. VERIFIED.
  - **Pierce:** `sgATPIERCE` (type 40) with a point of the open sketch and a curve crossing its plane: a segment of
    another sketch (selected with `Select4`, or `SelectByID2("Line1@Sketch1", "EXTSKETCHSEGMENT")`) or a body edge. The
    point moves to the crossing. VERIFIED (line of a Top sketch → (20, 0) on Front; block edge → (50, 20)).
    `sgCOINCIDENT` with an edge that crosses the plane does nothing.
  - **Merge:** `sgMERGEPOINTS` on two **segment end points** joins them into one point, with no relation (one fewer
    sketch point). One of the two `ISketchPoint` objects is then dead (`RPC_E_DISCONNECTED`), so find the points again
    through their segments. It ignores a free point. `sgCOINCIDENT` on two end points merges them the same way; on a free
    point it adds a coincident relation (type 9) and moves the second point onto the first. VERIFIED.
    The solver picks which point moves: an arc merged onto one polyline end moved as a whole, and its other end, merged
    next, pulled that polyline end twice the drawn gap. `ISketchPoint.SetCoords(x, y, z)` (sketch metres) on the new end
    first puts it on the other, the arc bending and the polyline staying, so the merge moves nothing. VERIFIED (S87).
  - Coincident point + line puts the point on the **infinite** line. VERIFIED.
  - **Relations made while drawing, `AddToDB` on** (VERIFIED 2023 SP3): a corner rectangle drawn square gets an equal
    relation besides its horizontals and verticals, a corner on the origin a coincident to it, a polygon a tangent and
    patterned relations; a line or polyline end drawn on an existing segment end is merged onto that point (one point,
    no relation). `SketchAddConstraints` then **ignores** a relation the sketch already has (equal on those two sides,
    coincident of a line's own end and the line): nothing added, nothing moved.
  - **`AddToDB` on does not stop all of it, and the shape can move** (VERIFIED 2023 SP3, S80): a corner rectangle
    drawn on a face, a corner on the face's 5 mm edge 0.5 mm from its midpoint, got `midpoint` to that edge and was
    solved 2.5 tall where 3 was drawn; one drawn 1 mm over another rectangle's bottom got `coincident` to that line and
    was pulled onto it. Without any relation, a point is snapped as it is drawn onto the x or y of another entity's
    point (a polygon's vertex 0.28 mm onto a slot end's height 36 mm away; a centre rectangle drawn 6 tall came out 7).
    How far depends on the view (inference works in pixels). Read the points back after the sketch is solved (the
    `SetAutomaticSolve` off/on of the region refresh solves it) and compare with what was asked.
  - **What a relation relates:** `ISketchRelation.GetEntities` gives model geometry as the sketch's own external point
    (`ISketchPoint.Type` 10) or segment; `GetDefinitionEntities2` gives what it is (for a corner on the origin: the
    origin's point, whose `GetSketch()` is the origin feature, type `OriginProfileFeature`, and the corner point).
    `ISketchSegment.GetRelations` / `ISketchPoint.GetRelations` list the relations on one entity; `GetID` (two ints)
    tells points apart while the sketch is open. VERIFIED.
  - **The two lists match by index** (VERIFIED 2026-12-11, 2023, S184 (a)): a line's end coincident to a model edge
    gives `GetEntities` [`Line2`, the end point] and `GetDefinitionEntities2` [the `IEdge`, the end point]; a converted
    edge's `useedge` [`Line3`, `Line4`] and [the `IEdge`, `Line4`]; a point on the origin [a type-10 point of the
    sketch, the point] and [the origin's point, the point]. `Line2` and `Line3` are hidden reference curves of the
    sketch, not in `GetSketchSegments`, nor the type-10 point in `GetSketchPoints2`. Both lists, and the names and ids
    in them, read the same with the sketch open and closed. `ISketchRelation` has no id of its own.
  - **A sketch point on no segment** (VERIFIED 2026-12-24, 2023, S226): `ISketchPoint.Type` (`swSketchPointType_e`) is 0
    for a segment's end or centre (a text's place too), 1 for a drawn point, a hole's position and a centre rectangle's
    centre (coincident to both diagonals), 2 for a spline's inner fit point, 9 for an ellipse's axis end, -1 for a 3D
    arc's inner point. A dimensioned corner that is filleted leaves a virtual sharp: type 4, `intersection` on its two
    segments; a chamfer's has the relation too, but is of type 1. One of the segments deleted, the relation goes and the
    point stays, of type 1, with its dimensions; those deleted, it stays still, and the sketch reads under for it. Its
    `GetID` stays the same through all of it.
    A 3D arc's or circle's inner point has solve status 1 (under) in a fully defined sketch too (S319); a spline's and
    an ellipse's own points follow the shape's.
  - **A 3D sketch's arc** runs counter-clockwise about its `GetNormalVector` from its start, whatever `GetRotationDir`
    reads (VERIFIED 2026-12-24, 2023: three arcs, of direction 1 and -1).
  - **One relation, or one dimension, deleted alone** (VERIFIED 2026-12-11, 2023, S184 (b)):
    `ISketchRelationManager.DeleteRelation` (it takes the coclass `SketchRelation`) of a line end's coincident to a model
    edge in the open sketch removes that relation only; the line's vertical and its start's coincident to the origin
    stay, and a length the coincident had fixed then takes its dimension. A sketch dimension is listed among the
    relations too, as the relation that carries it (a line's length as type 1 `distance` on the line's two ends,
    `GetDisplayDimension` its dimension): deleting the dimension (its display dimension selected, `EditDelete`) takes
    that relation with it, and nothing else.
  - Verify by counting with `ISketch.RelationManager.GetRelationsCount(0)`. Relation types (`swConstraintType_e`) include
    1 distance, 2 angle, 4 horizontal, 5 vertical, 6 tangent, 9 coincident, 11 symmetric (mirror copies), 12 midpoint,
    13 intersection, 47 sketch offset and 57 patterned.
- **Origin** in a sketch: `SelectByID2("Point1@Origin", "EXTSKETCHPOINT", 0, 0, 0, …)` (selection type 25). Dimensions
  and coincident relations to it work. VERIFIED. For a mate in an assembly the same type takes the assembly's
  `"Point1@Origin"` and a component's `"Point1@Origin@part-1@Assem1"`; the origin feature itself selected gives no mate
  (`AddMate5` status 0). VERIFIED (2023 SP3).
- **Dimensions.** `IModelDoc2.AddDimension2(x, y, z)` returns a `DisplayDimension`; call `.GetDimension2(0)` and
  `.SetSystemValue3(value, swSetValue_InThisConfiguration, null)`.
  - It **opens a modal "Modify" dialog** if the system toggle `swInputDimValOnCreate = 10` is true, which is the user
    default. Switch it off in a PreferenceScope.
  - The text point is in **model** coordinates. For two lines it decides which angle is measured: on the Top plane the
    same point read as sketch coordinates gave 126.87° instead of 53.13°. On a line or two points, `AddDimension2`
    gives the aligned distance wherever the text is; `AddHorizontalDimension2` / `AddVerticalDimension2` give the
    components. VERIFIED.
  - `IParameter("D1@Sketch1").SystemValue` reads and writes values.
  - Setting a value through the parameter and rebuilding (`EditRebuild3`) **closes an open sketch**.
    `SetSystemValue3` alone on a dimension of the sketch in edit solves the sketch at once, which stays open (the
    value and the geometry read back); a value it cannot solve (a triangle's side longer than the other two) still
    returns `swSetValue_Successful`, and only `ISketch.GetConstrainedStatus()` tells: `swNoSolution`. VERIFIED (2023
    SP3, S65 (p)).
  - A model vertex or edge selected with a sketch point (`IEntity.Select4`, the sketch in edit) takes
    `AddHorizontalDimension2` / `AddVerticalDimension2` as a driving dimension to its projection onto the sketch plane:
    a block's corner and its straight edge (lying off the plane) each gave a dimension that `SetSystemValue3` drove,
    the circle centre moving to it. VERIFIED (2023 SP3, S65 (n)).
  - A dimension made driven by inference relations can't be changed (`DrivenState == 2`).
  - `IDimension.GetType()` is `swDimensionParamType_e`: 0 linear (m), 1 angular (rad), 2 integer, -1 unknown. A helix's
    revolutions is -1 (its display dimension `swScalarDimension`, 13), its `SystemValue` the plain number of turns
    (4.25 for 4.25 turns): read as mm it gave 4250. VERIFIED on 2023.
- **Patterns** (all VERIFIED on instance positions; counts include the seed).
  - `ISketchManager.CreateLinearSketchStepAndRepeat(nX, nY, dx, dy, angX, angY, "", false, false, false, false, false)`
    (12 args). Both angles are absolute directions from sketch +x; copies keep their orientation.
  - `CreateCircularSketchStepAndRepeat(R, A, count, spacing, true, "", false, false, false)`:
    - The center is the **middle of the selection's bounding box** (all seeds together; arcs by their real extent)
      **+ R·(cos A, sin A)**.
    - `spacing` is the angle between instances, **positive = clockwise**.
    - When `count × |spacing|` exceeds 360°, the instances are spaced 360°/count apart instead (3 at 150° came out
      120° apart).
    - It returns False for a **negative A** (use 270°, not −90°) and for **R = 0**.
    - It adds one extra sketch point at the pattern center.
  - A linear feature pattern whose copies all join the seed's faces and end off the body, at its far edge or in a wall
    has **no faces at all** (`GetFaceCount` 0) though it changed the volume: a face two copies share belongs to the seed.
    VERIFIED on 2023 (S329).
    - **Avoid failing calls.** After four failed calls in one document, `CloseDoc` and `QuitDoc` raised
      `RPC_E_SERVERFAULT` while that document was active. It closed once another document was active.
- **Mirror.** `IModelDoc2.SketchMirror()` with the entities on mark **1** and the mirror line on mark **2**; a solid
  line works as the axis. With everything on mark 0, a centerline in the selection becomes the axis (even one meant to
  be copied), and a solid line plus another line mirrors nothing. Copies get symmetric relations (type 11), a mirrored
  circle reports rotation direction −1, and free points are mirrored too. VERIFIED.
- **Trim.** `ISketchManager.SketchTrim(0 /*closest*/, x, y, 0)` removes the piece nearest the pick point (sketch
  coordinates); the verified recipe selects the segment first. A circle cut by a line becomes the remaining arc.
  VERIFIED.
- **Extend.** `SketchExtend(x, y, 0)` with the segment selected, the pick point near the end to extend, in **sketch**
  coordinates (on the Top plane the model coordinates of the same point extended the other end). Arcs extend along their
  circle. Without a selection it returns False. VERIFIED.
- **Offset.** `SketchOffset2(d, bothDirections, chain, 0, 0, false)`:
  - A positive `d` goes **outward** on a closed loop, whatever its direction; on an open chain it goes to the
    **right of the first selected segment** (seen from its start to its end).
  - A negative `d` goes the other way, and `bothDirections` makes both.
  - `chain=true` with one segment selected takes the whole connected loop or chain.
  - VERIFIED on loop sizes and arc radii (100×60 ±5 → 110×70 / 90×50, r5 ±2 → r7 / r3).
- **Fillet.** `ISketchManager.CreateFillet(r, swConstrainedCornerKeepGeometry)` on two selected segments. VERIFIED.
- **Chamfer.** `CreateChamfer(type, D, X)` on two selected segments:
  - Types: 0 = distance-angle, 1 = distance-distance, 2 = equal distance.
  - **D goes along the second selected segment and X along the first.**
  - For distance-angle, X is the angle, measured from the second segment.
  - Type 2 with two different values behaves like type 1, so pass the same value twice.
  - VERIFIED on the trimmed lengths.
- **Undo in a sketch.** `EditUndo2(1)` undoes one offset, chamfer, pattern, mirror, relation, merge or extend and keeps
  the sketch open. After a call that changed nothing it undoes an earlier step; once that closed the sketch. VERIFIED.
- **Exit a sketch discarding its changes.** `ISldWorks.RunCommand(swCommands_Skg_Cancel = 2027, "")` with the sketch
  open shows a task dialog titled "SOLIDWORKS", "Do you want to discard all changes to the block?" (Yes/No/Cancel), every
  time, changes or none; its text is drawn by DirectUI, so a Win32 read of the dialog finds no text. Yes: an edited sketch
  is back as it was opened (segments, dimensions, and the features after it), held through `ForceRebuild3` and a
  re-open; a sketch new since `InsertSketch` is removed from the tree; a 3D sketch alike. `EditUndo2` after it takes
  back nothing, the steps before it included. Not a discard: `InsertSketch(false)` (closes keeping the changes, no
  rebuild), `swCommands_Edit_Exit_No_Save = 1787` (closes keeping them unrebuilt and clears the save flag),
  `swCommands_Escape_Key_Down` (nothing), `IModelDoc2.SketchUndo` (nothing), `EditUndo2(1)` in an edited sketch
  (closes it with the changes, the next re-opens it). No `ISketchManager` or `IModelDoc2` member discards. VERIFIED on
  2023 SP3 (S65 t).
- **Convert entities.** `ISketchManager.SketchUseEdge3(false, false)` with model edges (or a face, for its whole
  outline) selected. VERIFIED (a 120° r30 arc becomes Arc2, 62.832 mm; a 100×60 face gives 4 lines, 320 mm).
  A face's loop comes tied to the face's edges by `swConstraintType_OFFSETEDGE` relations, one of them with no entities
  whose `ISketchRelation.GetDisplayDimension` is a driving dimension of 0 owned by the sketch, its annotation
  `swAnnotationHidden`; an edge gets `swConstraintType_USEEDGE` and no dimension. VERIFIED 2026-12-09 (S147).
- **Regions.** `ISketch.GetSketchRegionCount()` on a face counts the regions the face's edges close too: one hexagon on
  a 100×60 face gives 2, the second bounded by the 4 face edges and the hexagon (on a plane, 1). `ISketchRegion.GetEdges()`
  and `ISketchContour.GetEdges()` are model-space `IEdge`s, never the same COM object for one edge, so compare them by
  geometry. Crossing contours (a line across the hexagon) give 2, the halves, and `CheckFeatureUse` then returns 0
  closed and 0 open. A hole of the face inside a contour is an inner loop of that region: `ISketchRegion.GetFirstLoop()`
  / `ILoop2.GetNext()`, `IsOuter()` true for the region's outline; the hole's disc is a region of its own. In an open
  sketch the regions lag what was added since the last solve (entities added with `AddToDB`): two circles drawn in
  two calls read 1 region. `ISketch.SetAutomaticSolve(false)` then `(true)` solves and refreshes them, with no undo
  step and the update stamp unchanged; a redraw, `EditRebuild3` (it closes the sketch) or `Extension.Rebuild` do not.
  VERIFIED on 2023.
- **A finished sketch's contour, read cheaply** (VERIFIED 2026-12-22, 2023, S303). `ISketch.CheckFeatureUse(UNSET, …)` takes
  1 to 2 ms: 0 for closed loops, and for one open contour alone (which `BASEEXTRUDE` gives as `WrongOpen`); `MixedContours`
  or `ManyOpen` for more, its open and closed counts then 0; `EntUnspecBad` for an outline folded over itself, whose
  `ISketchContour.IsClosed` still reads true. A sketch whose feature uses selected contours reads those only, and
  `IExtrudeFeatureData2.GetContoursCount()` counts them without `AccessSelections`. An extrude on a sketch that fails the
  check gets error 51 (`swSketchErrorExtRefFail`), no reference lost, the sketch itself free of errors.
- **A used sketch SOLIDWORKS will not close** (VERIFIED 2026-12-24, 2023 SP3, S314). `InsertSketch(true)` returns after about
  0.15 s with `ActiveSketch` still set, and a "Repair Sketch" window (`#32770`, modeless, the main window enabled, no captions,
  "No problems found") is up, when the profile no longer suits a feature that uses the sketch: a boss (suppressed too) or a revolve
  with one open contour, a boss with an open one beside a closed one or an outline that crosses itself; a cut or a sweep with two
  open contours; a base flange with an open one beside a closed one. An emptied sketch stays open with no window. It does close, and the
  feature then takes the profile or fails: a cut, a sweep or a base flange with one open contour, a thin wall with one or two.
  `WM_COMMAND` IDCANCEL closes the window in 22 to 35 ms, the sketch still open and unchanged. In the open sketch
  `CheckFeatureUse` and the features' definitions read as in a finished one.
- **A converted loop follows the face's outline.** A notch cut in the face afterwards adds segments to the loop, regular
  ones even where the loop is construction, each with its `OFFSETEDGE` relation. The converted loop's segments have
  consecutive numbers (`ISketchSegment.GetID`, the second int, counted per type), added ones come two apart; both survive
  a save and reopen. A hole's placement sketch that gained some stays free of errors. VERIFIED 2026-12-22 (S303).

## 4. Features (all VERIFIED by volume unless noted)
| Feature | Call | Notes |
|---|---|---|
| Boss extrude | `IFeatureManager.FeatureExtrusion3(Sd, Flip, Dir, T1, T2, D1, D2, Dchk1, Dchk2, Ddir1, Ddir2, Dang1, Dang2, OffRev1, OffRev2, TransSurf1, TransSurf2, Merge, UseFeatScope, UseAutoSelect, T0, StartOffset, FlipStartOffset)` (23) | Works on the open sketch or the selected sketch. Mid-plane is `T1 = 6`. Draft: `Dchk1 = true` with `Dang1` in radians. Front Plane extrudes toward +Z, Top Plane toward +Y. |
| Cut extrude | `FeatureCut4` (27 args: …, NormalCut, UseFeatScope, UseAutoSelect, AssemblyFeatureScope, AutoSelectComponents, PropagateFeatureToParts, T0, StartOffset, FlipStartOffset, OptimizeGeometry) | **The default direction is opposite the sketch normal.** `Dir=true` reversed it. Through all, both sides: `Sd=false, T1=1, T2=1`. `T1=9` with `Sd=true` returned null. ΔV exact (−1570.8 for a Ø10 hole through 20). |
| Thin extrude | `FeatureExtrusionThin2` (30) | Untested. |
| Revolve | `FeatureRevolve2(SingleDir, IsSolid, IsThin, IsCut, ReverseDir, BothDirUpToSame, Dir1Type, Dir2Type, Dir1Angle, Dir2Angle, OffRev1, OffRev2, OffDist1, OffDist2, ThinType, Thin1, Thin2, Merge, UseFeatScope, UseAutoSelect)` (20) | The sketch has exactly one centerline, so the axis is auto-selected. V = 37 699.1 exact. |
| Fillet | `FeatureFillet3(195, r, 0, 0, 0, 0, 0, Empty×7)` | 195 = propagate (1) + uniform (2) + attach edges (64) + keep features (128). ΔV = −536.5 exact. |
| Chamfer | `InsertFeatureChamfer(4, 1, d, angleRad, 0, 0, 0, 0)` | Options 4 = tangent propagation (+1 flip, +2 keep). Type 1 = angle-distance, 2 = distance-distance, 16 = equal distance (untested). ΔV = −450 exact. **Type 0 produced an empty feature that still reported success.** |
| Shell | `IModelDoc2.InsertFeatureShell(t, outward)` (void) | The faces to remove are pre-selected. Read the new feature from `FeatureByPositionReverse(0)`. `IFeatureManager` has no shell method. VERIFIED visually. |
| Sweep | `InsertProtrusionSwept4(Propagate, Alignment, TwistCtrl, KeepTangency, AdvSmoothing, StartMatch, EndMatch, IsThin, T1, T2, ThinType, PathAlign, Merge, UseFeatScope, UseAutoSelect, TwistAngle, MergeSmoothFaces, CircularProfile, CircularDia, Direction)` (20) | Marks: profile **1**, path **4**, guides 2. V = 3926.99 exact. `CreateDefinition(swFmSweep)` returned null. |
| Loft | `InsertProtrusionBlend2(Closed, KeepTangency, ForceNonRational, TessTol, StartMatch, EndMatch, StartTanLen, EndTanLen, StartTanDir, EndTanDir, IsThin, T1, T2, ThinType, Merge, UseFeatScope, UseAutoSelect, GuideInfluence)` (18), called as `(false, true, false, 1, 0, 0, 1, 1, true, true, false, 0, 0, 0, true, true, true, 0)` | Profiles in order, each on mark **1**; guides on 2. Bounding box VERIFIED. |
| Helix | `IModelDoc2.InsertHelix(reversed, clockwise, tapered, outward, definedBy, height, pitch, revs, taper, startAngle)` (void), with definedBy 0 = pitch & revolutions, 1 = height & revolutions, 2 = height & pitch, 3 = spiral | Creates `"Helix/Spiral1"`, selected with type `REFERENCECURVES`. The **start point is the circle point on the sketch's −Y side** (Top Plane circle at (50, 0), r 8 → model (50, 0, 8)) and it climbs along the sketch normal. The start is readable through `GetSpecificFeature2 → IReferenceCurve.GetFirstSegment().GetStartVertex().GetPoint()`. Spring: profile circle on a Right-parallel plane at the start, then sweep. V = 631.54 (Pappus 631.65). **If the profile isn't at the start, the sweep silently covers part of the path.** The start angle (`IHelixFeatureData.StartingAngle`, a dimension in degrees) turns the start counter-clockwise about the sketch normal, whatever `clockwise` and `reversed` say, from model +Z on a Top Plane sketch (a parallel plane too), +X on Front, −Z on Right: not from the sketch's +x on Top. VERIFIED on 2023. |
| Hole Wizard | `HoleWizard5(GenericType, Standard, FastenerType, Size, EndType, Dia, Depth, Length, V1..V12, ThreadClass, RevDir, FeatScope, AutoSelect, AsmScope, AutoSelComp, PropagateToParts)` (27) | Select the **face at the hole center** (the hole is placed exactly at the pick point). Pick with `SelectByRay` along the face normal: `SelectByID2` with coordinates picks through the screen and its pick point is rounded to a pixel (0.1–0.15 mm off, VERIFIED). **Through all = `swEndCondThroughAllBoth` (9)**: with `swEndCondThroughAll` (1) `HoleWizard5` returns nothing whatever the depth (VERIFIED). Clearance (screw clearances fastener types), counterbore and countersink VERIFIED live by their faces. Simple drill: `(2 hole, 1 ANSI metric, 39 drill sizes, "Ø6.0", 0 blind, 0.006, 0.010, -1, -1×12, "", false, true, true, true, true, false)`. **Every unused value must be −1; zeros gave a Ø25.4 hole with drill angle 0.** Tapped (4, 1, 43, `"M6x1.0"`) with all −1 gave a Ø50.8 hole. Dia 0.005, depth 0.012, V1 0.01, V2 0.005, V3 0.012 gave a Ø5 drill plus a Ø6 × 5 section: semantics unclear, always verify the faces. `Ø` = `Ø`; feature names contain it. |
| Linear pattern | `FeatureLinearPattern5(n1, s1, n2, s2, flip1, flip2, "", "", geomPattern, vary, hasOff1, hasOff2, ctrlNum1, ctrlNum2, fromCentroid1, fromCentroid2, revOff1, revOff2, off1, off2, d2SeedOnly, syncSub)` (22) | Direction edge or axis on mark **1** (dir2 on mark 2), features on mark **4**. The count includes the seed. For an edge parallel to Z the instance went toward −Z, so check and flip. ΔV per instance exact. |
| Circular pattern | `FeatureCircularPattern5(n, totalRad, flip, "", geom, equalSpacing, vary, sync, dir2, symmetric, n2, s2, "", eq2)` (14) | Axis on mark **1**, features on mark **4**. VERIFIED. |
| Mirror | `InsertMirrorFeature2(mirrorBody=false, geom=false, merge=false, knit=false, 0)` | Feature on mark **1**, plane on mark **2**. VERIFIED (volume and symmetric center of mass). A feature of a body of its own (extruded with merge off) whose copy touches no body: the call returns nothing. |
| Mirror body | `InsertMirrorFeature2(true, false, merge, false, 0)` | Solid bodies on mark **256** (`SOLIDBODY`), plane on mark **2**; type `MirrorSolid`. merge off: one new body per seed, the seed reflected (VERIFIED by volume, center of mass and vertices). merge on: a copy touching its seed joins it; **if any copy touches no body, the call returns nothing** (VERIFIED on 2023). |
| Delete | `IModelDocExtension.DeleteSelection2(opt)` with opt 0 = feature only, 1 = + children (dependent features), 2 = + absorbed (for example the sketch) | VERIFIED. |
| Suppress | `IFeature.SetSuppression2(swSuppressFeature = 0 / swUnSuppressFeature = 1, swThisConfiguration = 1, null)` | Per configuration. |
| Rebuild state | `IFeature.GetErrorCode2(out bool isWarning)` gives 0 = OK. `GetTypeName2()` returns types like `ProfileFeature`, `3DProfileFeature`, `Extrusion`/`ICE` (API extrudes show `ICE`), `Cut`, `Revolution`, `Sweep`, `Blend` (loft), `Fillet`, `Chamfer`, `Shell`, `HoleWzd`, `LPattern`, `CirPattern`, `MirrorPattern`, `RefPlane`, `RefAxis`, `RefPoint`, `Helix`, `ExtruRefSurface`, `SheetMetal`, `SMBaseFlange`, `FlatPattern`, `WeldmentFeature`, `MateGroup`, `MateCoincident`, `MateDistanceDim`. | **A failed call still uses up the feature name**: always read `IFeature.Name`. A mate's code 51 (`swSketchErrorExtRefFail` in the 2023 interop, which has no mate error enum beyond `swFeatureErrorMate*` 38-48) means a mate SOLIDWORKS cannot satisfy (VERIFIED 2026-11-16: a distance between two fixed parts set to a value they do not have; a mate on a child of a subassembly made rigid). |

- **Draft** (VERIFIED). `IFeatureManager.InsertMultiFaceDraft(angle, flip, false, 0, false, false)` with the neutral plane or
  face on mark 1 and the faces to draft on mark 2. The Draft feature owns no faces: the tilted faces still report the
  feature they came from, and `Draft1.GetFaceCount()` is 0, so check the faces of the bodies. 5° on the four sides
  of a 100 × 60 × 20 block about its bottom face: V = 125 680.9 mm³ (the analytic tapered block). A rollback rebuilds
  the part, which disconnects faces resolved before it: resolve again before retrying.
- **Moving a feature in the tree** (VERIFIED 2026-12-24). `IModelDocExtension.ReorderFeature(feature, target, where)` with
  `swMoveLocation_e`: to the end 1 (target ""), before 2, after 3, to the top 4, into a folder 5 (target the folder); 0 is
  none, and 1 with a target returns false. The help says a target is valid only with "after": it is with "before" too. It
  needs no selection and rebuilds by itself, and the feature's own sketches go along. **The answer proves nothing**: it was
  false for a move that was made and left a fillet without its edge (error 51), and true for a cut "before" a feature in a
  folder that landed after the folder. Read the tree. False with the tree unchanged: a feature before a parent or after a child
  (`GetParents` of the feature and of its sketch name it: a sketch on a face a body mirror made has the mirror as parent), an
  absorbed sketch, a standard plane or the origin, an open sketch. Next to a feature in a folder it goes into that folder.
  It leaves no undo step, inside an undo object either: `EditUndo2` takes back the step before it; the way back is the reverse
  move. A folder's end is a row of its own in the tree, `FtrFolder` too, named `<folder>___EndTag___`.
- **Error codes across the rollback bar** (VERIFIED 2026-12-23). `EditRollback` returns true when a feature it passes fails to
  build. A rolled-back feature keeps the `GetErrorCode2` of its last build, a plain rebuild with the bar above it included, so
  codes read before and after a move tell a new failure from an old one. A forced rebuild with the bar back clears the code, as
  does suppressing or deleting an earlier feature there. A cut that failed because a notch before it changed its sketch's
  converted loop: the notch deleted with the bar back, the cut builds on the way forward; the notch suppressed there, it fails
  again (51, the volume without it), through a plain rebuild too, until `ForceRebuild3`.
- **Fillets overflow** (VERIFIED). A constant-radius fillet doesn't fail when the radius is larger than a neighbouring
  face: r50 and even r1000 on the top edge of a 100 × 20 × 60 block rebuild without an error (r1000 leaves 7 099 mm³
  of the block). Check the volume change, not the error code, to catch a runaway radius. A shell thicker than the
  part does fail.
- **A fillet that stops at a tangent joint fails** (VERIFIED, S64 c). `FeatureFillet3` without propagate, on an edge
  that ends tangent to an edge not selected (a quarter round R7 running on into a straight edge), returns nothing at
  0.2, 0.5 and 1 mm alike; with propagate, or with that edge selected too, it builds. An edge ending on a sharp corner
  (30°) is no such joint. The server reads the joints before the call (each end's direction by a step of 1e-4 of the
  curve's parameter range) and names them in the hint.
- **Boss or cut** from the feature type name (`Cut`, `RevCut`): `IExtrudeFeatureData2.IsBossFeature()` reads false for an
  API-made boss extrude (`ICE`). VERIFIED.

- **WP9 modelling** (VERIFIED 2026-10-31).
  - Sketch text: `IModelDoc2.InsertSketchText(x, y, z, text, 0, 0, 0, 100, 100)` in sketch coordinates; set the height on
    its own format (`GetTextFormat`, `CharHeight` in m, `SetTextFormat(false, tf)`) and read it back. Text is not a
    segment (`ISketch.GetSketchTextSegments`); a cut extrude of a text-only sketch engraves it.
    `GetSketchSegments` lists it all the same, type `swSketchTEXT` (`SketchText1`), with one sketch point
    (VERIFIED 2026-11-16). `ISketchText.GetCoordinates()` reads the point `InsertSketchText` was given, in sketch
    coordinates (m) on a plane whose frame is not the model's: the left end of the baseline, the outlines starting a
    side bearing to its right (~0.8 mm at 10 mm high) and round letters overshooting the baseline and the height by
    ~0.26 mm. The angle is the format's `Escapement` (rad). `SetCoordinates(x, y, z)` exists; not probed.
  - DXF into a sketch: `ISldWorks.GetImportFileData(path)` as `IImportDxfDwgData`, `set_ImportMethod("",
    ImportToExistingPart)`, `set_LengthUnit("", swMM)`, `SetMergePoints("", true, 1e-7)`, select the plane, then
    `IFeatureManager.InsertDwgOrDxfFile2(path, data)`: the sketch keeps the drawing's coordinates. A minimal R12 file
    (LINE and CIRCLE entities, `$INSUNITS` 4) imports.
  - Split line: the sketch selected with mark 4, the faces with mark 1, `InsertSplitLineProject(directional, flip)`; the
    feature's type is `PLine`.
  - Fillets: face and full-round fillets through `CreateDefinition(swFmFillet)` as `ISimpleFilletFeatureData2`,
    `Initialize(swFaceFillet | swFullRoundFillet)`, `SetFaces(1/2 or 3/4/5, faces)`, `CreateFeature`. Variable radius:
    `FeatureFillet3` with the edge selected with mark 1, `Ftyp` 1, `Radii` = [start vertex, end vertex] (the edge's own
    order) and two-element `Dist2Arr`/`RhoArr`; the feature's type is `VarFillet`; with `swFeatureFilletVarRadiusType` the
    volume is within 0.08 % of a linear radius.
  - Curve-driven and fill patterns take their entities from the selection made *before* `CreateDefinition` (as the API
    examples do); set as properties (`D1Direction`, `PatternFeatureArray`, `PatternFillBoundaryArray`) `CreateFeature`
    returns nothing. Curve: the seeds with mark 4, the curve (edge or sketch segment) with mark 1, then
    `ICurveDrivenPatternFeatureData` (`D1InstanceCount` with the seed, `D1IsEqualSpaced`, `D1Spacing`); five holes along an
    80 mm sketch line came out 20 mm apart. Fill: the seeds mark 4, the rows' edge mark 1, the boundary face mark 16384,
    then `IFillPatternFeatureData` (`PatternLayoutType`, `InstanceSpacing`, `Margins`, `StaggerAngle`); its type is
    `APattern`. Its own seed cut (`FeaturesToPatternType` 1, `CreateSeedCutType` circle) always comes out at the 8 mm
    default whatever `Diameter` says, before or after the other properties; setting it through `ModifyDefinition` left no
    holes at all. Cut a real seed hole and copy it instead (`FeaturesToPatternType` 0).
  - Modelled thread: `CreateDefinition(swFmSweepThread)` as `IThreadFeatureData`, `InitializeThreadData()`, then `Type`
    ("Metric Die" outside, "Metric Tap" inside: the `.SLDLFP` profile libraries), `Size` ("M6x1.0"), `ThreadMethod`
    (cut 0, extrude 1), `EndCondition` blind with `BlindDepth`, `Edge` (the start edge), `CreateFeature`.

## 5. Reference geometry
- **Plane.** Select the base plane or entity (marks 0/1/2 for multiple constraints), then
  `IFeatureManager.InsertRefPlane(c1, v1, c2, v2, c3, v3)`. VERIFIED for an offset (`8` = distance, `+256` = flip).
  Other constraints: 1 parallel, 2 perpendicular, 4 coincident, 16 angle, 128 mid-plane, 32 tangent, 64 project.
  VERIFIED on 2023: `4` alone on a planar face gives the face's plane; `16` with value 0 (plus `4` on the axis) gives
  the plane through the axis parallel to the base; a 2D sketch line (mark 1) is taken as the axis of an angle plane.
  Flip of an existing plane: `IRefPlaneFeatureData` from `GetDefinition`, `AccessSelections`, toggle
  `ReversedReferenceDirection(i)` of the reference whose `Constraint(i)` holds 8 or 16, `ModifyDefinition`: an offset
  plane goes to the other side, an angle plane turns the other way. `ReverseDirection` does not move an offset plane
  (an angle plane it turns too), so it is not the flip.
- **Axis.** Select two planes, then `IModelDoc2.InsertAxis2(true)`, which returns a bool; the new feature is the last one.
  VERIFIED. Select it later with type `AXIS`.
- **Point at XYZ.** Open a 3D sketch, `CreatePoint(x, y, z)`, close it, select `EXTSKETCHPOINT` at XYZ, then
  `IFeatureManager.InsertReferencePoint(7 /*swRefPointSketchPoint*/, 0, 0, 1)`, which returns an `object[]`. VERIFIED.
- **Plane frame.** `IRefPlane.Transform` for a reference plane; for standard planes the frames are known. Row 3 is the
  plane's own normal (front +Z, top +Y, right +X). `CornerPoints`, taken in order, turn about the opposite direction: so
  for the three standard planes and for offset (flipped too) and three-point planes, in a part and in an assembly
  (VERIFIED 2026-12-24, 2023 SP3). A normal worked out from the corners needs the transform's sense (S327).

## 6. Bodies and surfaces
- **Body names** come from `IBody2.Name`, which is the name of the last feature that modified the body. List with
  `IPartDoc.GetBodies2(0 solid / 1 sheet, visibleOnly)`.
- **Move/copy** (VERIFIED). Body selected (`SOLIDBODY`, mark 1), then
  `InsertMoveCopyBody2(tx, ty, tz, tdist, rpx, rpy, rpz, rax, ray, raz, copy, numCopies)` (12 args).
- **Delete body** (VERIFIED). `InsertDeleteBody2(keepBodies=false)` with the body selected.
- **Combine subtract** (VERIFIED). Main body mark 1, tool body mark 2, then
  `InsertCombineFeature(15902 /*SWBODYCUT*/, null, null)`.
  - **Combine add (15903): UNRESOLVED.** Every variant returned null, even with overlapping bodies: marks 2/2, 1/1 and
    1/2, and arrays with main null, tools = both, and main = body. Investigate the `ICombineBodiesFeatureData` definition
    route.
- **Extruded surface** (VERIFIED). On the open sketch: `FeatureExtruRefSurface3(Sd, Dir, StartCond, Offset, T1, T2, D1, D2,
  …)` (22, void).
- **Thicken** (VERIFIED, exact volume). The surface **body** is selected with **mark 1** (`SURFACEBODY`), then
  `FeatureBossThicken(t, dir 0/1/2, 0, false, true, true, true)`. Selecting the face, or omitting the mark, returned null.
- Untested: `IModelDoc2.InsertPlanarRefSurface()`, `InsertSewRefSurface(…)` (knit), `InsertOffsetSurface(t, rev)` and
  `InsertFillSurface2(…)`.

- **Split a body** (VERIFIED). `PreSplitBody2` returns the pieces, but `PostSplitBody2` (and the older pair) created nothing in
  every variant tried (marks, selected pieces, origins/paths arrays, real save paths, consume-cut). **Intersect does it**:
  select the bodies and the plane, `PreIntersect2(false, 0)`, then `PostIntersect(null, false /*merge*/, true)`: a
  100 × 60 × 20 block split by the Right plane gives two bodies of 60 000 mm³.
- **Knit** (VERIFIED). `InsertSewRefSurface(false, true, true, 1e-5, 1e-4)` needs the surface bodies on **mark 1** (mark 0, faces,
  a larger tolerance or gap filters create nothing). `TryToFormSolid` did not make a solid of a closed tube + caps;
  `FeatureBossThicken(t, 0, 0, true /*FillVolume*/, true, true, true)` with the closed surface on mark 1 does.
- **Delete face** (VERIFIED 2026-10-23, also on an imported STEP body). Faces on mark 1, then
  `IModelDocExtension.InsertDeleteFace(swFaceDeleteOption_e)`: 1 patch (the neighbours grow over the gap: a Ø10 through
  hole in a 100 × 20 × 60 block comes back as the full 120 000 mm³ block), 2 fill, 3 fill with tangency, 0 delete only
  (the block becomes an open surface body with 5 faces). The feature type is **`DelFace`**.
- **Move face** (VERIFIED). Faces on mark 1, then `FeatureManager.InsertMoveFace3(type, reverse, angle, distance,
  translation[3] m, rotation, swEndCondBlind, 0)`: type 0 offset (`distance` along each face's normal **out of the
  material**: a hole's face moves towards its axis, r 5 → 3 for +2 mm; `reverse` goes into it), 1 translate (the triad
  vector; a hole moves with its axis). The feature type is `MoveFace`. Moving a hole off the block fails (rolled back).
- **Face normals** (VERIFIED). `IFace2.FaceInSurfaceSense()` is **true when the face normal and the surface normal point
  in opposite directions** (the API help says so, despite the name). The outward normal of a face at a point is the
  surface normal from `ISurface.EvaluateAtPoint` (first three values), reversed when it returns true.

- **Weldment structural members** (VERIFIED 2026-10-23; UNRESOLVED in the old server). With the path sketch finished:
  `FeatureManager.InsertWeldmentFeature()` (once: a `WeldmentFeature`), `CreateStructuralMemberGroup()`, its `Segments`
  = the sketch's lines and arcs as a `DispatchWrapper[]` (read back with `GetSegmentsCount`), `ApplyCornerTreatment`,
  `CornerTreatmentType` (`swSolidworksWeldmentEndCondOptions_e`: 1 miter, 2 butt1, 3 butt2), `Angle` (rad); then
  `InsertStructuralWeldment5(profilePath, 1, false, new[] { new DispatchWrapper(group) }, size)`. Profiles are
  `<weldment profiles>\<standard>\<type>.sldlfp` (`swFileLocationsWeldmentProfiles` 29, e.g.
  `ProgramData\SOLIDWORKS\SOLIDWORKS 2025\weldment profiles\iso\square tube.sldlfp`) and **each size is a configuration**
  of the file (`ISldWorks.GetConfigurationNames(path)`: "40 x 40 x 4"). The feature is `WeldMemberFeat`, one solid body
  per segment. A 400 × 300 rectangle in ISO square tube 40 x 40 x 4 gave 534.8 mm² of section per mm on every member,
  mitered members 20 mm (half the profile) longer than their segment at each end. A group holds contiguous (or parallel)
  segments: a table frame from one 3D sketch is two calls, the top rectangle (miter) and the legs (no corner treatment).
  A group of segments that neither form a path nor are all parallel (two vertical and two horizontal lines, none
  touching) makes no member feature at all; the same segments as one group per parallel set, the groups passed together
  in one `InsertStructuralWeldment5` call, make one feature with a member each, volumes exact (VERIFIED 2026-11-24 on
  2023 SP3, S103 a). Which way a section lies is read from the member body's extreme points along each model axis'
  part across the segment (`IBody2.GetExtremePoint`; S103 b).
  A member holds its path by the segments' ids (`ISketchSegment.GetID`, the first number): with one deleted it warns 51 and is a
  body short, and a new line refills the slot only when it gets the lost id (and gives a body only when it makes a path
  with the others; its place and length may differ). Drawn with `AddToDB` on it gets
  an id never used, until the part is saved, closed and opened again: the count then starts after the highest id left, so only
  the last-drawn line's slot is refilled. With `AddToDB` off it takes the lowest free id (a lost id 0 was not given again). With
  a slot empty, reading the group (`AccessSelections`, `Segments`) raises 0x80010108 and the bodies then read 0. The feature
  deleted and made again has all its bodies (VERIFIED 2026-12-24 on 2023 SP3, S323).
  A `.sldlfp` opens with `OpenDoc6` as `swDocPART`; `SaveAs3` of a part with one sketch to a `.sldlfp` path, nothing
  selected, writes a profile that reopens with its sketch and makes members (VERIFIED 2026-11-24 on 2023 SP3).
  **`SaveAs3` of a library feature part to a `.sldprt`, even with `swSaveAsOptions_Copy`, dissolves the library feature
  of the open document**: `LibFeat1` leaves the tree, the sketch stays at the top, and every later save of the `.sldlfp`
  writes an empty `LibFeat1` (a 74 903-byte shipped profile then saves at about 42 000 bytes and reopens with no sketch;
  deleting its configuration table then removes the sketch too). A copy to a `.sldlfp` keeps it. Probed step by step
  on a copy of ISO square tube (VERIFIED 2026-11-24 on 2023 SP3): the configuration table deleted, a configuration
  added and the others deleted, the sketch edited, its 16 segments deleted and others added, the sketch finished and
  the part saved in place, each keep the sketch; `doc_activate {allowEdit:true}`'s backup, a `.sldprt` copy, was the
  step that dropped it (S100 d).
- **Cut list** (VERIFIED 2026-10-31). The items are the tree's `CutListFolder` features, each `GetSpecificFeature2()` an
  `IBodyFolder` (`GetBodyCount`, `GetBodies`, `GetCutListType()`: `swCutListType_e` 1 solid, 2 sheet metal,
  3 weldment); their parent `SolidBodyFolder` has `GetAutomaticUpdate()` and `UpdateCutList()`. The properties come from
  the folder feature's `IFeature.CustomPropertyManager.GetAll3(ref names, ref types, ref values, ref resolved, ref
  links)`: **the third array holds the evaluated values; the fourth (`Resolved`) is a status per property
  (`swCustomInfoGetResult_e`, 2 for all of them), not text.** The 400 x 300 mitered frame of 40 x 40 x 4 tube: 2 items
  of 2 bodies, LENGTH 440 and 340, ANGLE1/ANGLE2 45°, TOTAL LENGTH 1560. A sheet with one sketched bend: 1 sheet-metal
  item with `Bounding Box Length`/`Width` (the blank), `Sheet Metal Thickness`, `Bends`, `Bend Radius`. The values carry
  no unit (the parts were in mm).
- **Weldment finishing** (VERIFIED 2026-10-31 on a T: a 400 mm beam and a 300 mm post of ISO square tube 40 x 40 x 4).
  - **Body names are feature names**: a member's body is called like its feature ("square tube 40 x 40 x 4(2)"), so a
    name resolves to the feature first; resolve it as a body.
  - **Trim/extend**: `InsertWeldmentTrimFeature2(corner, options, gap, bodies, boundaries)` with corner 4 (trim; 1 miter,
    2 butt1, 3 butt2) and options AllowTrimmedExtension (1) | WeldGap (8, else the gap is the UI's last value). It works
    with the bodies to trim **selected on mark 1 and the boundaries on mark 2 and passed as `DispatchWrapper` arrays**;
    plain arrays, with or without the selection, return a `Trim/Extend<n>` feature with error 1 that never reaches the
    tree (and uses up the name). The post's foot ended exactly on the beam's top (y = 20, 280/300 of its volume), or 2 mm
    above with gap 2. **The trimmed body is renamed after the feature** (`Trim/Extend1`): find it again by position.
  - **End cap**: the end faces on mark 0, then `InsertEndCapFeature3(t, true /*offset*/, false, offset, 0.5, 0, false,
    inset, false, direction)`. **direction is 0 outward, 1 inward, 2 internal**, not `swEndCapThicknessDirection_e`'s 1..3
    (1 made an inward cap, 2 one in the bore). The cap is a plain rectangle, not the profile's rounded outline: 40 x 40
    beyond the end (the member keeps its length); inward the member gets t shorter and the cap (offset from the outer
    edges) fills that; internal it sits in the 32 mm bore, offset from the bore's walls and inset from the end.
  - **Gusset**: the two faces on mark 1, then `InsertGussetFeature3(t, side, location, false /*triangle*/, d1, d2, …)`:
    a triangular plate, d1 along the first face and d2 along the second (6250 mm³ for 50, 50, 5 mm), centred on the
    joint by default; location start put it at the joint's +z end, thickened inwards with side inner. **The chamfer (D5,
    D6, BNeedChamferInGusset) is ignored** by lengths and by angle: UNRESOLVED.
  - **Weld beads**: `InsertFilletBeadFeature3` (the solid fillet bead) made only an empty `DetailFolder` with every
    argument form tried (object, IDispatch and typed face arrays; all edges or one), and the rollback can't delete the
    folder: UNRESOLVED. `InsertCosmeticWeldBead2(0 /*weld geometry*/, from, to, size)` with the weld-from faces on mark 4
    and the weld-to faces on mark 8 as `Face2` arrays works: a `CosmeticWeldBead` ("Weld Bead1") plus a `Weld Folder`
    (`CosmeticWeldCutList`), `Detail Folder1` and `Weld Sub Folder1`. `ICosmeticWeldBeadFeatureData.GetReferenceEdges`
    gives the weld's edges (24 mm where the post's flat side meets the beam's top); `Side` (1 selection, 2 both,
    3 all around; only without tangent propagation), `TangentPropagation`, `IntermittentWeld` + `GapOrPitch` false +
    `IntermittentWeldLength` + `Pitch` go through `ModifyDefinition` (after `AccessSelections`) and read back. 5 mm every
    10 mm over 24 mm gave three edges, 14 mm in all.

## 7. Sheet metal
- **Base flange** (VERIFIED, exact volume).
  - The sketch must be **closed and selected**; an open sketch returns null.
  - Call `InsertSheetMetalBaseFlange2(t, thickenDir=false, r, 0.02, 0.01, false, 0, 0, 1 /*DirToUse*/, null /*custom BA*/,
    false /*UseDefaultRelief*/, 0, 0.0001, 0.0001, 0.5, true, false /*merge*/, true, true)`.
  - It creates `Sheet-Metal1`, `Base-Flange1` and `Flat-Pattern1`, thickened toward −normal.
- **Flatten** (VERIFIED). On the feature of type `FlatPattern`: `SetSuppression2(1 /*unsuppress*/, 1, null)` flattens it,
  and `(0, 1, null)` folds it again. While it is suppressed (folded) `GetErrorCode2` reads 0 of a flat pattern that does not
  build; after a failed flattening it keeps the error, as a warning, until the next rebuild (VERIFIED 2026-12-22, S303).
  It works on a document opened read-only, and marks it changed, folded again or not. The feature's sub-features are the bend
  lines' sketch and the blank's bounding box' sketch (both `ProfileFeature`, construction lines, named in the UI language: while
  the part is folded only the bounding box is suppressed), and a `UiBend` a bend (VERIFIED 2026-12-23 on 2023 SP3, S250).
- **Flat DXF** (VERIFIED). `IPartDoc.ExportToDWG2(path, modelPath /*saved part*/, 1 /*sheet metal*/, true, null, false,
  false, 1 + 4 /*geometry + bend lines*/, null)`. Without a layer map everything is on layer `0`: the outline is
  `Continuous` and each **bend line is a `HIDDEN` LINE** (VERIFIED on an 80 x 40 blank with one sketched bend: 5 LINEs,
  extents exactly 80 x 40 with K = 0.5).
  It brings the part to the front, moves its update stamp and sets its save flag, and the flag of an open assembly that uses it;
  for a part with no window the first call returns false, writes nothing and only gives it one (VERIFIED 2026-12-24 on 2023 SP3, S344).
- **Edge flange.** `InsertSheetMetalEdgeFlange2(edges[], null, 129, π/2, r, 1, 0, 1, 0.5, 0, 0, 1, null)` with edges alone
  returned null. Profile sketches are needed: the server makes them with `IModelDoc2.InsertSketchForEdgeFlange` and passes
  them to `InsertSheetMetalEdgeFlange2` (the live tests pass; the result's `method` names the variant that worked).
- **Weldments**: structural members are VERIFIED, see §6 (*Weldment structural members*).
- **Hem** (VERIFIED 2026-10-23). The edge picked or selected (mark 0), then `FeatureManager.InsertSheetMetalHem2(type,
  position, reverse, length, gap, angle, radius, miterGap, null /*the sheet's bend allowance*/, true, 0, 0, false, 0.5, 0, 0)`
  (types `swHemTypes_e`: 0 open, 1 closed, 2 teardrop, 3 rolled; positions 0 inside, 1 outside). It makes `Hem1` with a
  sketch, `HemBend1` and its flatten feature; **the faces belong to `HemBend1`**, not to the Hem. On the 2 mm test sheet a
  closed 10 mm and an open 8 mm (gap 1.5) hem, a rolled hem (r 2, 180°) and a teardrop with r 1 mm at 200° outside worked;
  **teardrops at 270°** (r 1 or 2, inside or outside) **returned nothing**.
- **Sketched bend** (VERIFIED). A sketch with one line on the sheet's face, then the sketch selected (`Select2`) and the
  fixed side of the face picked (`SelectByRay` onto the face, append), then `FeatureManager.InsertSheetMetal3dBend(angle,
  useDefaultRadius, radius, flip, bendPos /*0 centerline, 1 material inside, 2 material outside, 3 bend outside*/, null)`:
  a `SM3dBend` feature ("Sketched Bend1"). Bending the 15 mm side of the 50 x 30 x 2 plate up by 90° kept the volume, and
  nothing reached past the line any more.
- **Miter flange** (VERIFIED 2026-10-24). An open profile sketch on a plane normal to the first edge at the chain's free
  end (the sheet's end face there, or a `RefPlane` from the edge (perpendicular) and the end vertex (coincident)) holding
  one line from the vertex away from the face, then the sketch selected on **mark 0** and the edges on **mark 1**, then
  `FeatureManager.InsertSheetMetalMiterFlange(useDefaultRadius, r, ripGap, true /*default relief*/, false, 0.5, 0.0001,
  0.0001, 1 /*rectangular*/, false, flangePos /*1 material inside, 2 outside, 3 bend outside*/, 0, 0, null)`: a
  `SMMiteredFlange` ("Miter Flange1") with one `Miterbend<n>` sub-feature per edge. On the 50 x 30 x 2 plate (r 1) a 10 mm
  profile on one 50 mm edge added exactly 50 x (12 + 2π) mm³ (material inside: the base loses r + t), 50 x (16 + 2π)
  (outside) and 50 x (18 + 2π) (bend outside); two edges round a corner, three (a U) and all four (a tray) work, and the
  flat blank with K 0.5 is exact (the tray's 68.283 x 48.283). The new feature sits before `Flat-Pattern1`, which stays
  last in the tree.
- **Jog: UNRESOLVED.** `IModelDoc2.InsertSheetMetalJog(angle, radius, offset, flip, fixProjLen, 1, 1)` with the same
  selections (the fixed face on mark 0, 1 or 2) made nothing.

- **Base flange side** (VERIFIED). For a closed profile `InsertSheetMetalBaseFlange2`'s `ThickenDir` changes nothing (both values
  thicken toward −normal), and neither does `IBaseFlangeFeatureData.ReverseThickness`; `ReverseDirection` (through
  `ModifyDefinition`) moves the plate to the + side (y −2..0 → 0..2 mm).

## 8. Assembly
- **A STEP as a component** (VERIFIED 2026-11-16 on 2023 SP3). `IAssemblyDoc.AddComponent5` of a `.step` returns null,
  with 3D Interconnect on or off, and with the STEP loaded first by `LoadFile4` (a part titled `<name>.SLDPRT`, no path).
  `IAssemblyDoc.InsertImportedComponent(path, x, y, z, out component)` with 3D Interconnect on (system toggle 691)
  returns 0 and the component, linked to the file (an `MBimport` feature, `IFeature.Is3DInterconnectFeature` true); with
  it off it returns 1 and nothing. The component's part is `<step file name>.SLDPRT` in SOLIDWORKS' **working
  directory** (`ISldWorks.GetCurrentWorkingDirectory`, here a folder of the user's, not the STEP's), not written until the
  assembly is saved, which writes it there: `SetCurrentWorkingDirectory` to the STEP's folder for the call puts it
  beside the STEP. x, y, z do not place its origin; set the transform after.
  **A file already at `<step file name>.SLDPRT` is neither read nor avoided** (VERIFIED 2026-12-23): the part holds the STEP's
  body under that path, and the assembly's save writes over the file. An assembly STEP goes in as a subassembly with every
  part at the origin. `asm_insert` refuses both (S305).
  **The assembly's save writes that part only when it is the first component** (VERIFIED 2026-11-21): inserted after
  another component (fixed or floating alike), `SaveAs3` or `Save3` of the assembly reports success and leaves the part
  unwritten, open, dirty and hidden, and the reopened assembly misses it (suppressed, its file a missing reference).
  The part's own `Save3` then fails with `swReadOnlySaveError` (2) though `IsOpenedReadOnly` is false, while
  `IModelDocExtension.SaveAs3` to its own path writes it. **Written so, before or after the assembly's save, the part is
  still lost on reopen when the assembly lies in another folder** (VERIFIED 2026-11-21): such a component is not among
  the assembly's references (`IModelDoc2.GetDependencies2` leaves it out), and the saved file stores the part in the
  assembly's own folder. `ISldWorks.GetDocumentDependencies2` of the saved file never lists a 3D Interconnect component,
  not even the first one, which resolves. `ReplaceComponents2` with the same file returns false. What holds: write the
  part, **delete** the linked component, then `AddComponent5` the written file and set the old transform: a plain
  reference, listed by both, resolved on reopen; the part keeps its `MBimport` feature, so its link to the STEP. Added
  before the linked one is deleted, the new component shares its fault. `asm_insert` does this at once (no mates yet);
  `doc_save` and `doc_close {save}` still write an owned component part not on disk before the save, read the
  references back after it, and warn of any other.
- **In-context parts** (VERIFIED 2026-10-31). `IAssemblyDoc.InsertNewPart2(path, face)` returns 1 on success and leaves the
  assembly editing the new part (`GetEditTargetComponent`) with its Front plane on the face; open a sketch on the face
  if none is active. `SketchUseEdge3(chain, innerLoops)` with the face selected converts its outer loop only
  (innerLoops false) or its inner loops only (true): select every edge of the face instead and call it with
  (false, false). `FeatureExtrusion3` then works on the edited part; `EditAssembly` returns. The part follows the face:
  a cover on a box moved from y 10 to 15 when the box grew. New parts made from the default template take its units
  (here CGS): set the part's unit system before saving.
- **Save Bodies** (VERIFIED). `IFeatureManager.CreateSaveBodyFeature(bodies, paths, assemblyPath, false, true)` writes the
  parts (and the assembly) at once and leaves them open. When the default template's units differ from the part's, it
  asks "The template used for making the derived part has different units of measurement than that of the base part"
  (a task dialog, its text readable only through UI Automation) for each part: giving the master the template's units
  for the call avoids it, and the new parts get the master's units after. Afterwards the master's bodies are named
  "Save Bodies1[1]", "[2]"; the order of `IPartDoc.GetBodies2` changes between rebuilds.
- **Derived parts** (VERIFIED). `IPartDoc.InsertPart3(path, ImportSolids | ImportSurfaces | ImportMaterial, "")` adds the
  part's bodies at the origin as separate bodies. `IPartDoc.MirrorPart2(breakLink, ImportSolids, out result)` with a
  plane selected opens a new, unsaved part: the mirror of a block at x 0..40 about the Right plane lies at x -40..0.
- **Standard parts without Toolbox** (VERIFIED 2026-10-31). The Toolbox masters under `C:\SOLIDWORKS Data\browser\<standard>`
  are read-only files that the Toolbox add-in sizes from `swbrowser.sldedb` when it inserts them; there is no insertion API.
  Parts built with ordinary features from the ISO tables work in every edition: a screw on the Top plane with its head
  underside at the origin and the shank along -y mates with one concentric (shank, hole) and one coincident (head
  underside, the face around the hole, anti-aligned) mate and lands exactly on the hole (origin within 1e-6 mm). A hole is
  a cylinder whose face normal points to its axis (`IFace2.FaceInSurfaceSense`); its circular edges give its extent along
  the axis, and the flat faces next to them its entry and exit.
- **Interference** (VERIFIED). `IInterferenceDetectionMgr.GetInterferences` answers with the options the manager had when
  it was obtained: after setting `TreatCoincidenceAsInterference = true`, call `GetInterferenceCount()` first (it
  recomputes), then `GetInterferences`. Touching cubes: 0 listed before the count, 1 (volume 0) after it.
- **Mate entities** (VERIFIED). `IMateEntity2.ReferenceType` is the geometric kind (`swMateEntity2ReferenceType_e`:
  3 plane, 4 cylinder); `ReferenceType2` is a `swSelectType_e` (4 = datum plane). `Reference` (VERIFIED 2026-11-13, 2023
  SP3) is the plane's `IFeature` ("Front Plane" of the component, or of the assembly with `ReferenceComponent` the root
  component), or the `IFace2` / `IEdge` / `IVertex` in the assembly's context: its persistent reference on the assembly
  is the one a face listed through `IComponent2.GetBodies3` gets, so the ids match. `EntityParams` gives a point and a
  direction in assembly metres (a vertex: its point).
- **A mate whose component is gone** (VERIFIED 2026-12-18, 2023 SP3). A subassembly swapped on disk for a copy without
  the child a mate of its parent took: on the parent's open (load warning "needs a rebuild", `NeedsRebuild2` 1 on it),
  that entity's `ReferenceComponent` is the root component and `Reference` null, `EntityParams` still the old point.
  `GetErrorCode2` reads 0 on the mate (and, as a session met it, after a rebuild too), so only the null `Reference`
  tells it (S219). The assembly's own plane or origin has its feature or sketch point as `Reference`.
- **The side a distance or angle mate solves to** (VERIFIED 2026-12-18, 2023 SP3). `AddMate5` with flip false puts the
  component on one side of b whatever side it is on: a subassembly at x +75 and one at -75, each mated 75 mm from the
  assembly's Right Plane, both landed at -75, against that plane's own normal; flip true gives the other. An angle
  mate of 30°, anti-aligned, turned a component set at +10° about y to 210°, not 150°; aligned it kept the sense. So neither value keeps the side by itself: `asm_mate_add` reads it after the solve and makes the
  mate again flipped when flip is not given (S191).
- **A distance or angle mate of 0** (VERIFIED 2026-12-24, 2023 SP3). `AddMate5` and `CreateMate` take a distance of 0 and
  `SetSystemValue3` takes 0 on either mate's dimension, no error, and an equation drives it there and away. But made at 0 the
  mate drops the flip given: above 0 it goes to the same side whatever flip and whatever side the component came from. Made at
  0.1 mm with flip and then set to 0, it goes back to that side, after a forced rebuild and a save and reopening too, and so
  does an angle mate (its axis too, with no other mate on the component). Between two vertices or two edges the direction is
  kept only until a forced rebuild or a reopening; then SOLIDWORKS takes one of its own (S324).
- **Mates that conflict after a part edit** (VERIFIED 2026-12-22, 2023 SP3). Two coincident mates on faces of a part whose
  thickness was changed in its own document read `GetErrorCode2` 0 until the assembly solves; the next `AddMate5` plus
  `EditRebuild3` puts both at 51, one as a warning. A mate on another component can then come back over-defined,
  or with status 1 and an existing mate in error in its place, so the other mates have to be read either way.
  A `Transform2` set to a place the mates refuse reads back as set and lasts only to the next rebuild (S196).
- **Reading every placement** (VERIFIED 2026-12-22, 2023 SP3, 300 components). `IComponent2.GetXform` (marked obsolete) gives
  the same 16 numbers as `Transform2.ArrayData`, for a turned, nested, flexible or suppressed one too, and makes no COM
  object: about 0.2 ms each against 3 ms. A feature in context of a component is
  rebuilt by the next `EditRebuild3`, not when `Transform2` moves that component (S183).
- **What `NeedsRebuild2` reads after a rebuild** (VERIFIED 2026-12-22, 2023 SP3). Not the dirty state: `ForceRebuild3` marks
  every document of the assembly unsaved with every flag at 0. With a part derived from another (inserted, mirrored) and its
  base both in the assembly, one `ForceRebuild3` or `EditRebuild3` can return true and leave the derived part and the
  assemblies above it at 1, a chain's last part with its old volume; one `EditRebuild3` more clears it, another `ForceRebuild3`
  does not. A changed base that is no component keeps the assembly at 1 until its own document is rebuilt. A flexible subassembly
  with a mate reads 1 on its own document whatever is rebuilt, its parent 0 (S180).
- **Limit mates and constrained status** (VERIFIED 2026-11-13). A component held by concentric, coincident and a limit
  angle mate (30..50°) reads `GetConstrainedStatus` 3 (fully) and loses its "(-)" in the tree, a part as a subassembly,
  though it can still turn 20°: SOLIDWORKS counts a limit mate as fixing its degree of freedom.
  A limit distance mate reads the same, and a plain distance mate's flip is not counted as a freedom: one to three of
  them, with coincident mates for the rest, read 3 right after the mate, after a rebuild and reopened. A component
  held only to one that floats reads 2 (under) (VERIFIED 2026-12-22, 2023 SP3, S232).
- **Flexible subassemblies** (VERIFIED 2026-11-16, 2023 SP3). `IComponent2.Solving` (`swComponentSolvingOption_e`: 0
  rigid, 1 flexible) is read-only in the interop. With the subassembly component selected,
  `IAssemblyDoc.CompConfigProperties4(suppression, solving, visible, useNamedConfig, configName, excludeFromBom)`, the
  other values passed as they are, sets it, and `Solving` reads it back after `EditRebuild3`. Flexible, a floating
  child follows a top-level mate on its plane while the subassembly stays where it is.
  A child read in the top assembly (`GetComponents(false)` or the subassembly's `GetChildren`) answers `IsFixed()` true
  and `GetConstrainedStatus` 3 (fully), rigid or flexible, floating in its own file or not (VERIFIED 2026-11-16, 2023
  SP3). The same component in the subassembly's own document (`GetModelDoc2`) reads its file's state, with no top-level
  mate. The child's node in the top assembly's FeatureManager tree, under the subassembly's node, carries the true mark:
  "(f)" fixed, "(-)" under-defined, none once top-level mates hold it fully (three plane mates, flexible).
- **Interference counts** (VERIFIED 2026-11-13). On a fresh manager with `TreatCoincidenceAsInterference = true`, the
  first `GetInterferenceCount()` can answer 1 (the overlaps only) while `GetInterferences` lists 3 (the overlap and two
  touching pairs, volume 0); the list is right, and a second `GetInterferenceCount()` after the list matched it in
  every run since. Touching pairs come back with volume 0 and a face body.
- **Interference manager per document** (VERIFIED 2026-12-18, 2023 SP3). An assembly open in its own window gives its
  `InterferenceDetectionManager` while another document is active; one loaded only as a component of another
  (`IModelDoc2.Visible` false) gives null. With `TreatSubAssembliesAsComponents = true` the pairs inside one
  subassembly are not listed; pairs of its children with other top-level components are, named `sub-1/part-1`.
  Touching pairs too (VERIFIED 2026-12-22, 2023 SP3): on a child two levels down, turned, flexible, or against a child
  of another subassembly. `IInterference.GetInterferenceBody` is in the assembly's coordinates, turned components too.
- **Insert** (VERIFIED). `IAssemblyDoc.AddComponent5(path, 0, "", false, "", x, y, z)` returns `Component2`.
  - **x, y, z place the component's bounding-box center, not its origin.** A plate whose box center was at y = 17.5 had its
    origin placed at y = −17.5. Correct it with `Component2.Transform2` (a `MathTransform` built from a 16-element array:
    rotation 0..8, translation 9..11, scale 12).
  - **The first component is fixed automatically.**
  - **Null for a part made in the context of an assembly of the same name** (VERIFIED 2026-12-24, 2023 SP3): the assembly
    is unsaved and its title is that context's file name without the extension (case counts), in any folder, the part open
    or not. Taken: the assembly saved under that name, or under another title for the call (`SetTitle2`, then back); a
    subassembly that holds the part; `ReplaceComponents2`.
  - VERIFIED again from C# (2026-10-22): a 40 x 10 x 20 part whose box center is (20, 5, -10) mm, inserted at
    (100, 200, 300) mm, got the translation (80, 195, 310) mm; `Transform2.ArrayData` = rotation 0..8, translation
    9..11 (m), scale 12.
- **Coordinate spaces in assemblies** (VERIFIED): bodies from `IComponent2.GetBodies3` report their geometry in the
  component's **part space**. That covers `IBody2.GetBodyBox`, `IFace2.GetClosestPointOn` and the surface and curve
  parameters. `IComponent2.GetBox(false, false)` is in **assembly space**. Point queries must therefore map the
  assembly point into component space with the inverse of the component transform, then map results back. The
  server's `TopoQuery` does this.
- **Mates** (VERIFIED for planes). Select entity 1 and entity 2 on mark 1, then
  `IAssemblyDoc.AddMate5(type, align, flip, d, dMax, dMin, gearNum, gearDen, angle, angMax, angMin, forPositioningOnly,
  lockRotation, widthOption, out int errorStatus)` (15). An error status of 1 means no error.
  - Types (`swMateType_e`): 0 coincident, 1 concentric, 2 perpendicular, 3 parallel, 4 tangent, 5 distance, 6 angle,
    8 symmetric, 10 gear, 11 width, 13 rack-pinion, 15 path, 16 lock, 17 screw, 18 linear coupler, 19 universal joint,
    21 slot, 22 hinge, 23 slider, 24 profile center, 25 magnetic.
  - Alignment: 0 aligned, 1 anti-aligned, 2 closest.
  - Component plane names: `"Front Plane@part-1@Assem1"`. A component inside a subassembly: the form
    `IComponent2.GetSelectByIDString()` gives, `"Top Plane@sub-1@Assem1/part-1@sub"`; `"Top Plane@sub-1/part-1@Assem1"`
    (its `Name2`) returns false and yet selects the plane. VERIFIED (2023 SP3).
  - A round face's axis (its temporary axis), VERIFIED on 2023 SP3. The face itself gives no coincident or parallel mate with a
    plane, a limit distance to its wall, and a cone no distance; the axis takes them all. It is picked by
    `SelectByID2("", "AXIS", x, y, z)` at a point on it, only while `swDisplayTemporaryAxes` is on and
    `swViewDisplayHideAllTypes` off (neither marks the document changed); `SelectByRay` picks none. The object is an
    `IFeature` with no name, its `IRefAxis` in the part's coordinates; it is disconnected once deselected or hidden, the
    selection staying when hidden. The pick goes through the view: of two axes on one line it gives either. Picked in the
    part's own document and mapped (`IComponent2.GetCorresponding`) it is the component's; a part loaded only as a component
    has no view until `Visible` was set true once. `AddMate5` takes it, limits included (its upper and lower values);
    `CreateMate` refuses it (status "can't take this mate"). `ClosestDistance` reads a component's in the part's coordinates.
- **Mate dimensions** (`"D1@Distance1"`) can be driven through `IParameter`.
- **Advanced and mechanical mates** (VERIFIED 2026-10-23). Select the entities, then `IAssemblyDoc.CreateMateData(type)`,
  put the selected objects into the data and `IAssemblyDoc.CreateMate(data)`:
  - limit distance / angle: `IDistanceMateFeatureData` / `IAngleMateFeatureData` with `IsAdvancedMate = true`,
    `MinimumDistance` / `MaximumDistance` (`MinimumAngle` / `MaximumAngle`); the type stays 5 / 6 and the limits read back;
  - symmetric (8): `EntitiesToMate` = the two entities, `SymmetryPlane` = the plane (a cube's face mirrored about the
    Right plane landed at the mirror position). VERIFIED (2023 SP3): a reference plane as one of the two gives no mate
    (`ErrorStatus` 0) in any alignment, from the feature or its `IRefPlane`; a mate of two planar faces takes the planes
    through `GetDefinition` / `ModifyDefinition`. After it read `ErrorStatus`: on 5 (over-defined) don't suppress and
    unsuppress the mate, which turned the component and flipped another mate's alignment with no error. Two faces of one
    component are taken and centre it;
  - width (11): `WidthSelection` = the two width faces, `TabSelection` = the two tab faces, `ConstraintType` 0 centred;
  - hinge (22): `EntitiesToMate` is indexed by `swHingeMateEntityType_e`: [0] the concentric pair, [1] the coincident pair;
  - gear (10): `GearRatioNumerator` = a, `GearRatioDenominator` = b; **they read back the other way round** (20:40 reads
    40:20, entities still in the order a, b). A rebuild doesn't turn the second gear when the first is moved: gear mates
    act while dragging;
  - rack and pinion (13): `EntitiesToMate` indexed by role ([0] rack: a straight edge, [1] pinion: a round face),
    `DiameterType` 1 (rack travel per revolution), `DiameterVal` (m) reads back;
  - **screw (17): UNRESOLVED.** `RevolutionVal` stays at the default 1 mm per revolution whatever is set (distance per
    revolution or revolutions per unit length, at creation or through `ModifyDefinition`), so the tool refuses screws.
  - Object arrays as plain `object[]` work for these data objects; not the symmetric one's `EntitiesToMate` (2023 SP3: it
    reads back empty, `ErrorStatus` 4), which takes dispatch wrappers or a typed array.
- **Fix/float.** Select the component, then `IAssemblyDoc.FixComponent()` / `UnfixComponent()`.
- **Interference** (VERIFIED). `IAssemblyDoc.InterferenceDetectionManager`; set
  `TreatCoincidenceAsInterference = false` and `TreatSubAssembliesAsComponents = true`; then `GetInterferenceCount()`,
  `GetInterferences()` (`.Volume` in m³, `.Components`), and `Done()`.
- **Replace.** `ReplaceComponents2(path, config, allInstances, useConfigChoice, reattachMates)`. Plane mates survived a
  replacement. A face mate follows the old part's face ids (VERIFIED, 2023 SP3): a copy keeps them, a part modelled anew
  loses them (error 51, the entity's `Reference` null, its component kept; some ids can coincide and survive).
  - It is re-pointed by `GetDefinition`, `EntitiesToMate` (dispatch wrappers, the null one replaced) and `ModifyDefinition`;
    `EditMate4` with the mate and both faces selected works too. What it held must be read before the replacement.
  - The alignment follows a round face's axis (`CylinderParams`), which can run the other way on a hole cut from the other
    side: concentric and parallel then need the other alignment, or the part turns 180°; tangent keeps its own (the side).
    An `IMate2` read before the rebuild still gives the old alignment.
  - `ModifyDefinition` gives every other configuration the active one's value and suppression, seen only once it is
    activated: until then `GetSystemValue3` and `IsSuppressed2` read the old ones. Setting both again by name
    (`SetSystemValue3`, `SetSuppression2`, option 3) keeps them. A configuration with no value of its own reads 0.
- **Components.** `GetComponents(topLevelOnly)`, `Name2`, `GetPathName()`, `GetSuppression2()` (2 resolved,
  0 suppressed), `Visible` (1 = visible), `IsFixed()`, `Transform2.ArrayData`. **`GetComponentByName("part-1")` can
  return a nested `"sub-1/part-1"`** that comes before the top-level `part-1`: match `Name2` over `GetComponents(false)`
  first. VERIFIED (2023 SP3).
  - A STEP opened as an assembly gives components that are not virtual (`IsVirtual` false): documents in memory only, paths
    beside the STEP, no files. Suppressing the last instance of one drops its document for good; `SetSuppression2` then returns 2
    (`swSuppressionChangeOk`) and changes nothing. A virtual one keeps a file under `%TEMP%` and resolves. A nested
    component's `Transform2` is its place in the top assembly, and follows its subassembly while suppressed (VERIFIED
    2026-12-22, 2023 SP3, S294).
- **Component patterns** (VERIFIED 2026-10-23, linear 1 x 3, 2 x 2 and along a component edge; circular about a
  component's cylindrical face). Select first, then make the definition, as SOLIDWORKS' own examples do: direction 1
  (or the circular axis) on **mark 2**, direction 2 on **mark 4**, the seed components on **mark 1**; then
  `FeatureManager.CreateDefinition(swFmLocalLPattern = 108 | swFmLocalCirPattern = 109)` → `ILocalLinearPatternFeatureData`
  (`D1TotalInstances` with the seed, `D1Spacing` m, `D1ReverseDirection`, `D2…`, `D2PatternSeedOnly = false`) or
  `ILocalCircularPatternFeatureData` (`TotalInstances`, `EqualSpacing`, `Spacing` = the total angle with equal
  spacing, else the step, rad); then `CreateFeature(data)`.
  - Filling an empty definition instead does not work: setting `SeedComponentArray` to an `object[]` makes SOLIDWORKS
    fault (RPC_E_SERVERFAULT); with a `DispatchWrapper[]` the seeds read back but `D1Axis` never takes (`GetD1AxisType`
    −1, `D1TotalInstances` back to 1) and `CreateFeature` returns null, for a plane, its `IRefPlane` and a selected edge.
  - A **reference plane** works as a direction (its normal). Along a standard plane's normal SOLIDWORKS runs **+**
    (Right +x, Top +y, Front +z), so "−x" needs `D1ReverseDirection = true`. Along an edge the sense is its own.
  - Type names: `LocalLPattern`, `LocalCirPattern`; each instance is a component feature of type `ReferencePattern`.
    Deleting the pattern feature (`DeleteSelection2(0)`) deletes its instances.
- **Exploded views** (VERIFIED 2026-10-23). `IAssemblyDoc.CreateExplodedView()` (the new name from
  `GetExplodedViewNames`), `ShowExploded2(true, name)`, then per step: the components on mark 1 and
  `IConfiguration.AddExplodeStep2(dist m, swExplodeDirectionIndex_e (0 x, 1 y, 2 z), reverse, 0, -1, false, true, false,
  out err)` and `EditRebuild3`. The manipulator axes are the assembly's: "−x 40" moved a component by (−40, 0, 0).
  - **A new view can come with steps SOLIDWORKS made itself**: with a shaft in the assembly, a cube moved 37 to 62 mm in
    z on top of its own step, depending on the layout. Delete them (`GetExplodeStep(i).Name`, `DeleteExplodeStep`) before
    adding yours.
  - Read the collapsed positions before exploding: `IComponent2.GetSpecificTransform(true)` was 40.7 mm off in z for
    that cube.
  - Delete a view by selecting it: `SelectByID2(name, "EXPLODEDVIEWS", …)` (the type name of `swSelEXPLVIEWS`), then
    `DeleteSelection2`.
- **Mirror components** (VERIFIED). `IAssemblyDoc.MirrorComponents3(plane, ComponentsToInstance, orientations,
  orientAboutCenterOfMass:false, ComponentsToMirror:null, false, null, swMirrorComponentName_Suffix, "", "", 0, false,
  false, false)` with the components as a `DispatchWrapper[]` and `swMirrorComponentOrientation_RotatePlaneY` (0) per
  component copies them as instances (no new files): a `MirrorCompFeat` feature, its copies `ReferencePattern`. A copy's
  part bounding-box centre lands on the reflection of the seed's; about the Front plane its axes came out x, y mirrored
  and z flipped (a rigid copy can't mirror all three).
- **Opposite-hand components** (VERIFIED 2026-10-24). `MirrorComponents3` with the seeds as `ComponentsToMirror` (from
  VBA) returned Empty and made nothing. What works is `FeatureManager.CreateDefinition(swFmMirrorComponent = 116)` as
  `IMirrorComponentFeatureData`: `MirrorPlane` (the plane feature), `MirrorType` 0 (bounding-box centre),
  `OppositeHandComponents` (`DispatchWrapper[]`), `CreateDerivedConfigurations = false`, `PlaceFilesInOneFolder = true`,
  `MirrorComponentsFolderLocation` (no trailing backslash), `MirroredComponentFilenames` (names without extension) with
  `NameModifierType = swMirrorComponentName_Custom` (2), `ReplaceFileLocations` (one "" per name),
  `MirrorTransferOptions = ImportSolids` (1), `BreakLinksToOriginalPart = false`, **`PreserveZAxis = false`**, then
  `CreateFeature`: a `MirrorCompFeat` whose new component references the new part file, which SOLIDWORKS writes at once
  (its path comes back lower-cased). With `PreserveZAxis = true` (SOLIDWORKS' example) the copy sat turned 180° about y
  off its mirror image; with false, a handed L at x 40..70 landed exactly on x -70..-40, every vertex reflected.

- **BOM as data** (VERIFIED 2026-10-31). Walk `IAssemblyDoc.GetComponents(true)` and each subassembly's
  `IComponent2.GetChildren`, leaving out components with `GetSuppression2() == swComponentSuppressed`, `ExcludeFromBOM`
  or `IsEnvelope()`; a line is a file path plus `ReferencedConfiguration`. **`GetComponents` returns the components in no
  fixed order** (the same assembly came back cube, cube, subassembly in one run and subassembly first in the next), so
  number the items in tree order: the `Reference` and `ReferencePattern` features (`Tree.WalkAll`), whose
  `GetSpecificFeature2()` is the `IComponent2`; a subassembly's children by its own document's tree (their names in
  the top assembly are `sub-1/child-1`). Part number and description: `Extension.CustomPropertyManager[config]`, then `[""]`, with
  `Get6(name, false, out raw, out resolved, …)`; material `IPartDoc.GetMaterialPropertyName2(config, out db)`; mass
  `Extension.CreateMassProperty2().Mass` (kg). Two cubes and a subassembly (a cube and a box): top level 2 rows for
  3 instances, parts only 3 cubes and 1 box, indented items 1, 2, 2.1, 2.2. Write the CSV in UTF-8 with the byte-order
  mark, or Excel reads it in the ANSI code page.
- **Release package** (VERIFIED 2026-10-31). The model files are the distinct `IComponent2.GetPathName()` of
  `GetComponents(false)` (every level), each exported from its own `GetModelDoc2()`. A drawing next to a model (same
  name, `.slddrw`) that isn't open is opened with `OpenDoc6(path, swDocDRAWING, Silent | ReadOnly)`, saved as PDF and
  closed again (`CloseDoc(title)`), so the user's open drawings stay as they are.

## 9. Drawing
- **Default drawing template:** US Letter (279.4 × 215.9), 1:1, third angle, **no sheet format**, units **CGS**. Set MMGS
  with document preference 263.
- **Sheet** (VERIFIED). `IDrawingDoc.SetupSheet5(name, paper, template, s1, s2, firstAngle, formatPath, w, h, "Default",
  true)`. Paper sizes: 6 A4, 7 A4 portrait, 8 A3, 9 A2, 10 A1, 11 A0, 12 user-defined. Template: 12 = custom format file,
  13 = none. Formats live at `ProgramData\SOLIDWORKS\SOLIDWORKS 2025\lang\english\sheetformat\a3 - iso.slddrt` and so on.
- **Views** (VERIFIED). `CreateDrawViewFromModelView3(modelPath, "*Front" | "*Top" | "*Right" | "*Isometric" | …, x, y, 0)`,
  with x, y the view center on the sheet **in meters**. A model not open is loaded, with no window, and an assembly's parts with
  it; deleting the view does not unload it, and `CloseDoc` of it does nothing until the drawing is closed (VERIFIED 2026-12-23 on 2023 SP3, S313). `Create1stAngleViews2(path)` / `Create3rdAngleViews2(path)`
  creates three standard views.
- **Projected view:** select the parent `DRAWINGVIEW`, then `CreateUnfoldedViewAt3(x, y, 0, false)`. The direction follows
  the position.
- **View objects** (VERIFIED). Methods on the `IView` objects `ISheet.GetViews` / `IDrawingDoc.GetViews` return
  (`GetAnnotations`, `AutoInsertCenterMarks2`, counts) did nothing; the same calls on views from `GetFirstView` /
  `GetNextView` work. A heavily used session can also stop listing a view's annotations: restart SOLIDWORKS.
- **Session state (open issue).** After other modeling in the same session (here: a plate with a fillet, holes and a
  screenshot), `AutoInsertCenterMarks2` and `InsertModelAnnotations3` sometimes stopped adding anything, and new views
  listed no annotations, until SOLIDWORKS was restarted. Neither alone reproduced it (two screenshots, or the plate
  without a screenshot); forcing a rebuild and `UpdateViewDisplayGeometry` didn't help. Cause unknown.
- **Don't pick to confirm** (VERIFIED). A `SelectByID2` pick at a sheet point (to confirm a cut line or detail circle)
  deactivated the parent view; the entity then went to the sheet's sketch and `CreateSectionViewAt5` /
  `CreateDetailViewAt4` made nothing. Draw with the view active and `AddToDB` on, in sheet coordinates (m), and select
  the segment with `Select4(false, null)`.
- **Model edges in a view** (VERIFIED). `IView.SelectEntity(edge, append)` (or `IEntity.Select4` with `SelectData.View`)
  selects the exact edge; a pick by sheet coordinates found no edge, and a failed pick with append dropped the
  earlier selection.
- **Sheet scale** (VERIFIED). An empty sheet is rescaled when its first view is inserted (1:2 set before read 1:1 after
  the rebuild): set the scale after the views exist; views with `UseSheetScale = 1` follow it.
- **BOM of a part** (VERIFIED): bomType 1 (parts only); top-level (2) returns nothing for a part.
- **Dimension between edges in a view** (VERIFIED, 60 mm).
  - `ActivateView(name)`, select edges with `SelectByID2("", "EDGE", sheetX, sheetY, 0, …)`, then `AddDimension2(x, y, 0)`
    produces `"RD1@Drawing View1"`, a reference dimension.
  - Sheet position: the view center is the model bounding-box center times the view scale. The robust mapping is
    `IView.ModelToViewTransform`.
- **Note** (VERIFIED). `InsertNote(text)`, then `.GetAnnotation().SetPosition2(x, y, 0)`.
- **Listing, moving and deleting annotations** (VERIFIED 2026-11-09, 2023 SP3). `IView.GetAnnotations` on the views of the
  `GetFirstView` / `GetNextView` walk (the sheet's own view first, for the notes on the sheet); `IAnnotation.GetType`
  and `GetSpecificAnnotation` give the `IDisplayDimension` (name: `GetDimension2(0).FullName`, `RD1@Drawing View1`) or
  `INote` (`GetName`, `DetailItem…`). `SetPosition2(x, y, 0)` (sheet m) moves a dimension's text or a note and reads back
  exactly through `GetPosition`; `Select2(false, 0)` and `DeleteSelection2(0)` delete one. `INote.SetText` changes a
  note's text (`\r\n` between lines).
  - The sheet's own view also lists the **sheet format's notes** (an ISO A3 format: 64, the border zone letters and the
    title block's labels and fields): `IAnnotation.OwnerType` is `swAnnotationOwner_DrawingTemplate` (2) for them, 1
    for a note on the sheet, 0 for one in a view.
  - A **view label** ("SECTION A-A") is an `INote` whose `GetText` reads `" "`; its `PropertyLinkedText` holds
    `<VLNAME>` / `<VLLABEL>`, and `GetTextCount` / `GetTextAtIndex` give its words.
  - `IView.GetNoteCount` on the sheet's view counts the format's notes too.
- **Moving and deleting views** (VERIFIED 2026-11-09, 2023 SP3). Setting `IView.Position` moves a view; a projected view
  aligned to it moves with it, and a projected view set off its parent's alignment is kept on it (the position read
  back differs). `SelectByID2(name, "DRAWINGVIEW")` and `DeleteSelection2(0)` delete a view with its annotations; a
  projected view whose parent was deleted stays, a section view goes with its parent (its cut line is in the parent).
  A detail view's `IView.Position` is not its centre (VERIFIED 2026-11-24, 2023 SP3): it is where the model origin
  falls at the detail's scale, often outside its outline, and read in the call that made the view it was another,
  stale value. The server gives a detail's centre as its `GetOutline` centre and moves it by the offset (S127).
  A new detail view is laid out after the call that made it returns: for up to about a second its `GetOutline` and
  `Position` read stale (an outline 43 mm across for a 64 mm circle), after `EditRebuild3` too, then current with no
  further call (VERIFIED 2026-11-24, 2023 SP3). The server waits, up to 5 s, until the outline holds the circle.
- **Center marks** (VERIFIED). `ActivateView`, then `IView.AutoInsertCenterMarks2(1 /*holes*/, 0, true, true, true, 0.0025,
  0.0005, true, false, 0)`. Where a mark stands (VERIFIED 2026-12-21, 2023 SP3, front, top and right views at 1:1
  and 1:2, a view moved): `ICenterMark.GetPosition(i)` (the annotation's `GetSpecificAnnotation`, `i` < `GroupCount`) is
  the hole's centre in the view's own axes (x right, y up on the sheet, z out of it) measured from the view's centre, in
  model units (m), not scaled: on the sheet it stands at `IView.Position + scale × (x, y)`. It is **not** model
  coordinates (an earlier note said so): in a front view of a part centred on its origin the two agree, in a top view
  (up −Z) model (15, y, 15) of a block whose box centre is z 30 reads (15, 15, y). The annotation's `IAnnotation.GetPosition`
  is not the centre either: it lies one radius of the marked circle off it, and two marks on one hole read up to 0.09 mm
  apart at 1:2. A countersunk or counterbored hole seen face-on draws two or three concentric circles, one mark.
- **Section view** (VERIFIED). Activate the parent view, set `AddToDB = true`, `CreateLine` in **sheet coordinates**,
  `Select4`, then `CreateSectionViewAt5(x, y, 0, "A", 0, null, 0)` gives `"Section View A-A"`.
- **Detail view.** A circle in the parent view, `Select4`, then `CreateDetailViewAt4(x, y, 0, 0, s1, s2, "B", 0, true,
  false, false, 0)`. The view was created but **looked empty** in the export, so check it.
- **BOM** (VERIFIED). `IView.InsertBomTable4(UseAnchorPoint=false, x, y, anchor 2 = top-right, bomType 2 = top-level,
  config, templatePath, false, 0, false)`.
  - `UseAnchorPoint=true` ignores x, y and uses the format anchor, which was outside the border on `a3 - iso`.
  - Templates: `Program Files\SOLIDWORKS Corp\SOLIDWORKS\lang\english\bom-standard.sldbomtbt`.
- **Model dimensions:** `InsertModelAnnotations3(0, 32776, true, false, false, false)` returned nothing for parts whose
  sketches had no dimensions.
- **Export:** PDF (`%PDF-1.4`), DWG (`AC1015` = R2000) and DXF through `SaveAs`. A PNG export of a drawing renders the
  current window.
- **Annotations on a model edge** (VERIFIED 2026-10-23). Activate the view and select the edge, then:
  - datum: `IModelDoc2.InsertDatumTag2()` → `IDatumTag`; `SetLabel("A")`, `GetLabel()`;
  - surface finish: `IModelDocExtension.InsertSurfaceFinishSymbol3(swSFSymType_e, swSTRAIGHT, x, y, 0, swSFNone,
    swDOT_ARROWHEAD, "", "", "", "", maxRoughness, "", "")` → `ISFSymbol`; `GetSymbol()` is the type,
    `GetText(swSFSymbolMaximumRoughness = 5)` the roughness;
  - tolerance frame: `IModelDoc2.InsertGtol()` → `IGtol`; `SetFrameSymbols2(1, "<IGTOL-POSI>", diameter, "<MOD-MMC>",
    false, "", "", "", "")` and `SetFrameValues2(1, "0.1", "", "A", "B", "C")`; `GetFrameValues(1)` = [tol1, tol2, datum1,
    datum2, datum3], `GetFrameSymbols3(1)[0]` = the symbol. The codes are the ISO ones in
    `ProgramData\SOLIDWORKS\SOLIDWORKS 2025\lang\english\gtol.sym` (FLAT, STRAIGHT, CIRC, CYL, LPROF, SPROF, PARA, PERP,
    ANGULAR, POSI, CONC, SYMMETRY, SRUN, TRUN; modifiers MMC, LMC);
  - balloon: `IModelDocExtension.InsertBOMBalloon2(CreateBalloonOptions())` → `INote`; `IsBomBalloon()`,
    `GetBomBalloonText(true)` ("1" with a BOM in the drawing).
  - Each is attached (`IAnnotation.GetAttachedEntityCount3()` = 1) and moved with `SetPosition2(x, y, 0)` (sheet m).
- **Balloons for a whole view** (VERIFIED, an assembly of two parts gave balloons 1 and 2). Select the view, then
  `IDrawingDoc.AutoBalloon5(CreateAutoBalloonOptions())` (`IgnoreMultiple = true`, item numbers) returns the notes.
- **Hole table** (VERIFIED). Activate the view; the datum origin **vertex on mark 1** (picked at its sheet position) and
  the **face on mark 2** (`IEntity.Select4` with `SelectData.View`), then `IView.InsertHoleTable3(false, x, y, TopLeft,
  "A", "standard hole table--letters.sldholtbt", swHoleTableTagOrder_XY, swHoleTable_AlphaNumericTags, null)` →
  `IHoleTableAnnotation`. X LOC / Y LOC are model mm from the origin along the sheet's x and y (the Ø20 hole of the
  100 × 60 block read 50 / 30 from the lower-left corner, −50 / −30 from the upper-right one).
- **Revision table** (VERIFIED). `ISheet.InsertRevisionTable2(false, x, y, TopRight, "standard revision block.sldrevtbt",
  swRevisionTable_CircleSymbol, true)` (null when the sheet has one: `ISheet.RevisionTable`), then per row
  `AddRevision("A")` → id, `GetRowNumberForId(id)`, and `ITableAnnotation.Text[row, descriptionColumn] = …`;
  `CurrentRevision` reads the last letter. Templates come from the file locations (`swFileLocationsHoleTableTemplates`
  33, `swFileLocationsRevisionTableTemplates` 35).
- **Dimension tolerances** (VERIFIED 2026-10-31, parts and drawings). `IDimension.Tolerance` → `IDimensionTolerance`:
  set `Type` (`swTolType_e`: 1 basic, 2 bilateral, 3 limit, 4 symmetric, 5 MIN, 6 MAX, 7 fit, 8 fit with tolerance,
  9 fit tolerance only), then the deviations with **`SetValues(min, max)`** (signed deviations in m: −0.05 mm / +0.1 mm;
  symmetric: (−v, v)). **`SetValues2(min, max, config, names)` returned False** from VBA and from C#, whatever the
  configuration option and names (null, "", Nothing). Fits: `SetFitValues("H7", "g6")` (either may be ""); with type 8
  or 9, `GetMinValue2` / `GetMaxValue2` return the deviations SOLIDWORKS computes from ISO 286: a 20 mm dimension read
  H7 0 / +0.021 and g6 −0.020 / −0.007. The getters return `swDimensionTolerance_NotValidForType` (1) where a value
  doesn't apply (symmetric's minimum, basic, fit). Tolerances survive a forced rebuild. Drawing reference dimensions
  (`RD1@Drawing View1`, from `IModelDoc2.Parameter`) take them the same way. `IDisplayDimension.GetText` is empty for
  plain dimensions.
- **Hole callout** (VERIFIED). The hole's circular edge selected in the view, then `IDrawingDoc.AddHoleCallout2(x, y, 0)`
  (sheet m) → an `IDisplayDimension` with `IsHoleCallout()` true; `GetText(0)` holds the callout,
  `<MOD-DIAM> 6.60 <HOLE-DEPTH> 20.00` for an M6 clearance hole through a 20 mm block, and `GetDimension2(0)` is the
  diameter.
- **More sheets** (VERIFIED 2026-10-31). `IDrawingDoc.NewSheet4(name, paper, template, scale1, scale2, firstAngle, format,
  width, height, "Default", 0, 0, 0, 0, 0, 0)` adds the sheet and makes it current; `ActivateSheet(name)` switches. A sheet
  is deleted by `SelectByID2(name, "SHEET")` and `DeleteSelection2` (there is no DeleteSheet).
- **Flat-pattern view** (VERIFIED). `CreateFlatPatternViewFromModelView3(path, "", x, y, 0, hideBendLines, false)` →
  `IView` with `IsFlatPatternView()` and `GetBendLineCount()` (1 for one sketched bend). Its `GetOutline` carries a margin
  (91.9 mm for an 80 mm blank): the blank's size comes from `GetVisibleEntities2(null, swViewEntityType_Edge)` mapped
  through the view's transform and divided by the scale (exactly 80 x 40). On 2023 SP3 it returns null for a part that is not
  open, and loads nothing; one another view loaded, or `doc_open`, will do. It sets the part's save flag (VERIFIED 2026-12-23, S313).
- **Auxiliary view** (VERIFIED). The angled edge selected in the parent view, then `CreateAuxiliaryViewAt2(x, y, 0, false,
  label, true, false)` → a `swDrawingAuxiliaryView` (5) looking square to the edge. **It leaves the view's
  PropertyManager open**, so the next call would see a running command: `ISldWorks.RunCommand(swCommands_PmOK = -2, "")`
  presses OK. Its outline is centred on the point given (2023 SP3), and `IView.Position` set to a point along the
  alignment moves it there; its size is known only once made, so the server places it, then moves it to the first free
  spot along the alignment on that side (S128).
- **View arrow** (VERIFIED 2026-12-24, 2023 SP3, S129). `IView.GetProjectionArrow` of the auxiliary view → `IProjectionArrow`,
  drawn in its `GetView` (the parent); `GetCoordinates` (sheet m): tail 0..2, tip 3..5, the letter's point 21..23, the middle of
  its left side. SOLIDWORKS puts it on the line through the parent's centre, square to the edge, wherever the edge was picked
  and the new view goes. It is no annotation, and nothing moves it: `IView.MoveViewArrow` (in the interop, not in the help)
  changes nothing and gives no error, also with the arrow selected (`SelectByID2` type `VIEWARROW`).
- **Broken view** (VERIFIED). `IView.InsertBreak3(orientation, p1, p2, style, intensity, true)` with the positions relative to
  `IView.Position` (sheet m) **only draws the break lines**; `IDrawingDoc.BreakView()` on the selected view applies them.
  `GetOutline` keeps the unbroken outline afterwards; `IView.IsBroken()` and `IBreakLine.GetPosition(0/1)` read the break
  back, `IView.BreakLineGap` the gap.
- **Broken-out section** (VERIFIED). In the activated view, `SketchManager.CreateCircleByRadius` in sheet coordinates (m),
  the segment selected, then `IDrawingDoc.CreateBreakOutSection(depth)`; `IView.GetBreakOutSectionCount` goes up by one.
- **Weldment cut-list table** (VERIFIED). `IView.InsertWeldmentTable(false, x, y, swBOMConfigurationAnchor_TopRight, config,
  "cut list.sldwldtbt")` needs a configuration name (SOLIDWORKS' example uses "Default<As Welded>"); an empty one gave
  nothing. It casts to `ITableAnnotation`; a 400 x 300 frame of square tube listed 2 rows (the two member lengths).
- **Weld symbol** (VERIFIED). The edge selected in the view, `IModelDoc2.InsertWeldSymbol3()` → `IWeldSymbol`, then
  `SetText(top, left /*size*/, "FILL", right /*length*/, "", swWeldContourNone)` (top = above the reference line; the
  symbol names are gtol.sym's #WELD block: FILL, BUSQ, BUSV, BUSB, BUSU, BUSJ, BUTT, BACK, PLUG, SPOT, SEAM),
  `SetPeripheral` (all around) and `SetFieldWeld`; `GetText(swWeldSymbolTextBelow / Above, Left…, Right…)` read them back.
- **Sheet scale of an empty sheet** (VERIFIED again): a 250 mm assembly put on a 1:1 sheet came out 1:2 after its first
  view; set the planned scale after the views exist.
- **Leaders attach where the edge was picked** (VERIFIED). `IView.SelectEntity(edge)` selects it without a point, and a
  leader then ends at the edge's start (a view corner). `SelectByID2("", "EDGE", sheetX, sheetY, z, …)` in the active view
  selects **two** objects, the view itself (type 12) and the edge: deselect the view, and the leader ends at the pick.

## 10. Export (system preferences: always restore)
- **Through `SaveAs`, by extension:** `.step/.stp`, `.igs`, `.x_t`, `.stl` (written with an **uppercase `.STL`**
  extension), `.3mf`, `.eprt`, `.pdf`, `.png` (a real PNG of the viewport, about 1805 × 986).
  - `.obj` needs the ScanTo3D add-in (error 256).
- **STEP AP** is system integer **75** (203/214/242). The user had 203.
  - VERIFIED: setting 214 makes `SaveAs` write `FILE_SCHEMA (('AUTOMOTIVE_DESIGN'))`.
  - VERIFIED on 2025 SP1.2 Premium: 75 = 242 sticks (it reads back 242), yet `SaveAs` still writes an AP203 file
    (`CONFIG_CONTROL_DESIGN`). AP242 output depends on the installation/license, so check the schema of the file.
- **STL:**
  - Binary/ASCII is system toggle **69**. Quality is integer **78** (1 coarse, 2 fine, 3 custom).
  - **The quality is derived from deviation (double 2, m) and angle (double 3, rad)** (VERIFIED by probe):
    - setting 78 to coarse or fine overwrites 2 and 3 with that preset (coarse: 0.000595238 m and 30°);
    - writing non-preset values to 2/3 turns 78 into 3 on its own;
    - writing 78 = 3 while 2/3 hold a preset does nothing.
  - So save and restore 2, 3 and 78 as one group: write 2 and 3 back first, then 78, and verify all three. Treat
    the 2/3 changes that follow a 78 write as your own (compare-and-swap would otherwise call them external and keep
    them; that left a user's options at coarse once). `PreferenceScope` does this for `SystemPrefIds.Coupled`.
  - SOLIDWORKS stores angles with its own rounding: writing 0.174532925199433 may read back 0.17453292519943336.
    Compare doubles with a relative tolerance (1e-12), not as strings.
- **STL import** (`LoadFile4`): integer **208** `swImportStlVrmlModelType` (0 graphics, 1 surface, 2 solid) decides
  what the part gets. With 0 (the default) the part has **no bodies**. Integer **210** is the unit the mesh is read
  in. VERIFIED: 208 = 2 and 210 = 0 (mm) give a solid body.
- **Never write unrelated preferences.** The old server's STL export overwrote preference 75.

## 11. Materials, properties, equations, configurations, appearance
- **Custom properties.** `ICustomPropertyManager.Add3(name, type, value, 2 /*replace*/)`: type `swCustomInfoNumber` (3) takes **whole numbers only** ("12.5" gives result 1); `swCustomInfoDouble` (5) takes "12.5" (a dot, whatever the Windows decimal separator; a comma fails), stores "12.500000" and reads back as type 3. VERIFIED.
- **Material.** `IPartDoc.SetMaterialPropertyName2("", "SOLIDWORKS Materials", name)` **silently ignores unknown names**;
  check with `GetMaterialPropertyName2("", out db)`.
  **With a body selected the material goes to that body**, by "" or by a configuration's name, and the part reads none; a face,
  an edge, a feature or a plane selected does no harm. `IMassProperty2.SelectedItems` leaves its body selected (`AddBodies` of
  `IMassProperty` does not), and `CreateMassProperty2` counts only the one body selected. `SuspendSelectionList` before and
  `ResumeSelectionList` after mend all three and keep the user's selection (VERIFIED 2026-12-24 on 2023 SP3, S330).
  `SuspendSelectionList` returns how many it set aside. **At 0 don't resume**: the list of an earlier suspension comes back, and
  clearing it, or adding an appearance after a rebuild, ended SOLIDWORKS (access violation in `slduiu.dll`, VERIFIED 2026-12-24, S342).
- **A body's own material** (VERIFIED 2026-12-24 on 2023 SP3, S341). `IBody2` has no `SetMaterialPropertyName2`.
  `IBody2.SetMaterialProperty(cfg, db, name)` returns 1 (no error) with the configuration's name and **applies nothing**, after a
  rebuild too; "" gives 5 (invalid configuration), an unknown material 6. What works is `IPartDoc.SetMaterialPropertyName2(cfg, db,
  name)` with that one body selected: in the configuration named only, active or not; `(cfg, "", "")` takes it off again.
  - `IBody2.GetMaterialPropertyName(cfg, out db)` reads the **active** configuration's whatever `cfg` is, "" for a body on the part's.
  - The document's mass keeps a material taken off, or set in a configuration not shown, until `EditRebuild3`, which also drops
    the selection; the body's own mass (`SelectedItems`) is right at once.
  - The body gets the material's appearance in place of a color set on it, in the color of the part's material when the part has
    one, and loses it with the material. The display state is shared, so other configurations show it too.
  - A weldment's cut list follows at once: an item of two equal members splits when one has another material, and joins again.
- **Custom materials** (VERIFIED 2026-10-31). A library is a .sldmat file in a configured material folder (here
  `ProgramData\SolidWorks\SOLIDWORKS 2025\Custom Materials`): UTF-16 XML, `<classification name>` holding `<material name>`
  with `<physicalproperties>`: EX, NUXY, GXY, ALPX, DENS, KX, C, SIGXT, SIGYLD (`displayname` and `value` in SI). A new
  file there is used **without a restart**: `SetMaterialPropertyName2("", "<file name>", name)` took it at once, the mass
  followed DENS, and Simulation used EX and SIGYLD (E = 100 GPa doubled the cantilever's deflection, to 0.401339 mm).
  - The material databases are UTF-16 XML (`lang\english\sldmaterials\*.sldmat`), with `<classification name>` and
    `<material name>` elements.
  - The file-locations option `swFileLocationsMaterialDatabases` (string 28) can list **only the custom folders**
    (here: `Custom Materials` and `Sustainability` under ProgramData). SOLIDWORKS still loads the standard databases
    from `<GetExecutablePath()>\lang\<GetCurrentLanguage()>\sldmaterials`, so search that folder too. VERIFIED.
  - Valid names include "AISI 1020", "AISI 304", "Plain Carbon Steel", "6061 Alloy", "6061-T6 (SS)", "7075-T6, Plate
    (SS)", "Brass", "Copper", "ABS", "ABS PC", "Nylon 101", "PC High Viscosity", "PE High Density" and "PTFE (general)".
  - There is **no "PLA"** and **no "Aluminum 6061-T6"**.
- **Custom properties.** `IModelDocExtension.CustomPropertyManager(config).Add3(name, 30 /*text*/, value, 2 /*replace*/)`
  and `Get6`/`Get4`. Linked values like `"D1@Boss-Extrude1"` resolve, formatted in the locale (`20,00`). Use raw values.
- **Equations.** `IModelDoc2.GetEquationMgr()`:
  - `Add2(-1, "\"W\" = 60mm", true)`;
  - `Equation(i)` can be **assigned** to update one (VERIFIED), in **every** configuration: a row set per configuration
    becomes one for all, the others' values gone (VERIFIED 2026-12-18);
  - per configuration (VERIFIED 2026-12-18, 2023 SP3): `GetConfigurationOption(i)` is 1 (`swThisConfiguration`) for a row
    with a value per configuration, 2 for one for all; `SetEquationAndConfigurationOption(i, text, 1, null)` changes the
    active configuration's only (option 1 after, from a row for all too), 2 = all, as the assignment; 3 with a `string[]`
    of names returned -1 and changed nothing. It **returns the row's index** when done (0 only for the first row), -1
    when refused (a bad text, an index past the last), the row then unchanged (VERIFIED 2026-12-19). Another
    configuration's text reads from the manager only with it shown (`ShowConfiguration2`), from one taken **after** that:
    one taken before keeps the texts it was taken with. In a document of **one** configuration it returns -1 and changes nothing, for
    1 and for 2 alike (VERIFIED 2026-12-24); the assignment works there. Without showing it (VERIFIED 2026-12-24, 2023 SP3; after a reopen
    too, the document left clean): `IConfigurationManager.GetConfigurationParams(cfg, out names, out values)` lists a row
    with a value per configuration under the design table's header, `$VALUE@D@Equations` = `'=6mm`; a row for all is not
    listed. `SetConfigurationParams` takes that header only (`D` and `D@equations` return false) and only a bare number:
    `7` is written as `"D" = 7`, `7mm` returns false. `IModelDoc2.Parameter` finds a global under none of these names;
  - `GlobalVariable(i)`, `Value(i)`, `Delete(i)`, `GetCount()`;
  - write the unit on a length, since bare numbers are document units;
  - forms (VERIFIED 2026-12-23 on 2023 SP3, a system with a decimal comma): the square root is `sqr()`, `sqrt()` is refused; an angle
    with a decimal and `deg` (`5.5deg`, `5.0deg`) is refused, `5deg` and the bare `5.5` are taken; `0.1rad` is refused, `1rad` reads 57.3;
  - a refused new row is -1 from `Add2`; a refused change of an existing one is silent, the old text stays. A row is evaluated as it is
    written: one that gives a depth of 0 is refused though a row written after it would change that (S227).
  - In a part of one configuration `SetEquationAndConfigurationOption(i, text, 1, null)` is refused (-1), while `Add2` and `Equation(i) =` work (VERIFIED
    2026-12-24, S339).
  - **In a document with no path and a dot in its title no equation is taken** (VERIFIED 2026-12-24 on 2023 SP3, S343): `Add2` and
    `SetEquationAndConfigurationOption` give -1, `Equation(i) =` keeps the old text, silently. Part or assembly, imported or new: `a.SLDPRT`, `v1.2`,
    `n1.x`. The rows there still read, and follow a dimension at a rebuild. Taken at once after `SetTitle2` of a title with no dot, or a save.
    A rebuild, `SetSaveFlag` and `BreakAllExternalFileReferences2` change nothing. The import's route matters by the title it gives only:
    Parasolid `a.sldprt`; STEP, IGES and ACIS `a.SLDPRT` through 3D Interconnect, `a` without. A virtual or an imported component has a path, so takes them.
    `SetTitle2("a")` of the document titled `a.SLDPRT` gives `a1`; with another title set between, `a`.
- **Configurations.** `IConfigurationManager.AddConfiguration2(...)` / `IModelDoc2.AddConfiguration3(name, "", "", 0)`
  creates **and activates** one. `ShowConfiguration2(name)` activates; `GetConfigurationNames()` lists them.
  On a document opened read-only it activates too: an assembly then reads changed (its update stamp can go back to an
  earlier value when the first configuration returns), a part did not (VERIFIED 2026-12-23 on 2023 SP3, S250).
- **Configuration tables** (VERIFIED, config_table). Per configuration, with it active:
  `IDimension.SetSystemValue3(v, swSetValue_InThisConfiguration = 1, null)`, `IFeature.SetSuppression2(action,
  swThisConfiguration = 1, null)`, `IComponent2.SetSuppression2` / `ReferencedConfiguration`, a per-configuration
  `CustomPropertyManager[name]`, `IPartDoc.SetMaterialPropertyName2(name, db, material)`, a global variable by
  `SetEquationAndConfigurationOption(i, text, 1, null)` (Equations, above; S65 (s)); the other configurations keep
  their values. Read without activating: `IDimension.GetSystemValue3(swSpecifyConfiguration = 3, string[] names)` gives one
  value per name (after a reopen too), except for a dimension an equation drives (a global set per configuration): 0 for
  every configuration but the active one, `GetValue3` the active one's value, rebuilt or not; only activating reads it,
  and that dirties the document (VERIFIED 2026-12-18). `IFeature.IsSuppressed2(3, names)` gives one flag per name, in the
  document's configuration order whatever the order of `names` (VERIFIED 2026-12-18: `["Second", "Default"]` answered
  Default's first), so ask one name at a time; `IFeature.SetSuppression2(swSuppressFeature, 3, names)` suppresses a mate
  in the configurations named only. A new mate comes in suppressed in a configuration whose
  `IConfiguration.SuppressNewFeatures` is true (an assembly's 'Default' from the template the live tests use had it;
  VERIFIED 2026-12-18), active in the others. A component as a configuration has it comes
  from `IConfiguration.GetRootComponent3(true).GetChildren()` (suppression and referenced configuration both read
  correctly). A fillet too big for its faces doesn't fail (it overflows); a shell wall thicker than the part does.
- **Display states.** `IConfiguration.GetDisplayStates()` lists the active configuration's, the active one first;
  `CreateDisplayState(name)`, `ApplyDisplayState(name)`, `DeleteDisplayState(name)` (VERIFIED; the active one can't be
  deleted). No API creates sensors: `ISensor` only reads and edits existing ones.
- **Appearance.** `IModelDoc2.MaterialPropertyValues = double[9] {r, g, b (0–1), ambient, diffuse, specular, shininess,
  transparency, emission}`, followed by `GraphicsRedraw2()`. VERIFIED red.
  - `IModelDocExtension.SetMaterialPropertyValues(v, 2, null)` threw "object disconnected".
  - Per body: `IBody2.MaterialPropertyValues2`.
  - **Render materials** (VERIFIED 2026-12-24 on 2023 SP3, S335). Every color is one (`color.p2m`), and so is a material's look
    (`polished steel.p2m` on the part). `IModelDocExtension.GetRenderMaterials2(2, null)` lists each once per display state
    (same `GetMaterialIds`); `GetEntities()` gives the document, bodies, faces, features or components it is on. An array of
    arrays: cast each element, an array is an object too. In an assembly the components' colors are the assembly's;
    `IComponent2.GetRenderMaterials2` lists the part's, and a color written to a component's body or face changes the part.
  - A STEP's colors come in on the bodies and faces, over the material's. A color set on the part recolors the material's
    own render material in place.
  - Removing: `RemoveMaterialProperty(2, null)` (document, body), `RemoveMaterialProperty2(2, null)` (face, feature,
    component) in every display state; a face's answers False when it is done. By id,
    `DeleteDisplayStateSpecificRenderMaterial(int[], int[])` works on any of them. On the document it takes the material's own
    too: the part shows the default color, and the **same material set again keeps that color** on the appearance it brings.
  - A different material set over one keeps the old one's color on the new appearance (copper shown in steel's color).
  - Applying: `CreateRenderMaterial(<.p2m>)`, `AddEntity(<the document, a body, a face>)`,
    `AddDisplayStateSpecificRenderMaterial(m, 2, null, …)` replaces what that entity has, in its place. A material's file is
    its `pwshader2 path` in the .sldmat, below `data\graphics\materials`; with it the part looks as after a first
    `SetMaterialPropertyName2`. `PrimaryColor` reads the file's `col1`, `SecondaryColor` its `col2`, and
    `MaterialPropertyValues` the second where `num_cols` is 2. The screen shows the first (S345).
  - `SetMaterialPropertyName2("", "", "")` took the material from the other configurations too.
  - One material takes several entities (`AddEntity` for each, a component on the assembly's extension too). `PrimaryColor`,
    `SecondaryColor` and `Transparency` are kept when set **before** it is added; `SecondaryColor` is the one shown. The save flag
    stays clear after it: `SetSaveFlag`, or a save writes nothing (VERIFIED 2026-12-24, S340).
  - A color by `MaterialPropertyValues` over a library appearance: on the part or a component it goes into it and keeps the
    finish; on a body it replaces it with `color.p2m`; on a **face that shares it with other faces** it leaves the list, the
    face still reading the color, or another of the faces loses its own. Add the same file again in the color instead.
  - A configuration added to a part shares its one display state: a look set in either shows in both.
- **A STEP export spoils the process** (VERIFIED 2026-12-24 on 2023 SP3, a system with a decimal comma; S336). After one,
  AP203 or AP214, SOLIDWORKS reads numbers in text only up to the decimal point: a database material's `0.79E+04` kg/m³ is applied as
  1, `"W" = 60mm` is refused, a .p2m's colors come in black, the older STEP import cuts sizes and places.
  - Cause: the C runtime's locale in the process (ucrtbase's global one, read from outside): its decimal point is `.` in a
    fresh SOLIDWORKS and `,` after the export, which leaves the user's locale set.
  - Not brought on by: export to x_t, x_b, IGES, STL, 3MF, AMF, PLY, SAT, PDF, PNG, eDrawings; a drawing's DXF, DWG, PDF, eDrawings;
    import of x_t, STL and STEP (3D Interconnect on or off).
  - Not put back by: those exports and imports, a second STEP export, a 3D PDF, a native save or open, a rebuild, mass
    properties, new documents, other units, `swUseSystemSeparatorForDims` toggled, a plain VBA macro, the FeatureWorks add-in.
  - **Put back by loading an add-in** (`LoadAddIn`, then `UnloadAddIn`; no startup setting changes): `Toolbox\SwBrowser.dll` (0.5 s), `sldtoolboxconfigureaddin.dll`
    (3 s), `Simulation\cosworks.dll` (7 s), `sldCostingAddinu.dll`. One already loaded answers 2 and changes nothing.
    `GetCostingManager` does it at its first call in a process only, and marks the part changed.
  - Read without a document of its own: `CreateRenderMaterial` of `data\graphics\materials\color.p2m` on any open model, put on
    nothing: its `PrimaryColor` and `Reflectivity` are 0 in the state. The model is not marked changed. `model_export` does all this (`NumberReading`).
    With no document open nothing found reads it: `IUserUnit.ConvertToSystemValue("5.5mm", …)` gives 0.0055 in it and out of it.
  - On a document that is open (VERIFIED 2026-12-24, S337): in the state `IEquationMgr.Value` reads `60.4mm` as 60 and a row from others as 0; put back,
    the same rows read right at once, with no rebuild, the document not marked changed and its update stamp the same. A rebuild in the state, forced
    too, left a dimension that such rows drive as it was. An equation can't be written back in it either, so put the reading back before undoing.
  - Files in it (VERIFIED 2026-12-24, S337, S338): IGES, Parasolid and ACIS are **read** right; IGES, an STL as text, 3MF and AMF are **written**
    with decimal commas (`1,050000e+01`; in an IGES the comma ends the field); Parasolid, ACIS, PLY and a drawing's DXF and PDF with points. Such an
    IGES is refused with a modal message. `model_export` puts the reading back before it writes IGES, 3MF or a text STL.

## 12. Measurement and inspection
- **Mass properties.** `IModelDocExtension.CreateMassProperty2()` gives `.Mass`, `.Volume` (m³), `.SurfaceArea`,
  `.CenterOfMass` and `.PrincipalMomentsOfInertia`. Per body, `IBody2.GetMassProperties(0)` returns
  `[cx, cy, cz, volume, area, mass, …]`.
- **Part box.** `IPartDoc.GetPartBox(true)` gives `[xmin, ymin, zmin, xmax, ymax, zmax]` across all bodies;
  `IBody2.GetBodyBox()` gives one body's box. Boxes on curved bodies are padded by about 0.002 mm.
- **Measure** (VERIFIED). Select two entities, then `IModelDocExtension.CreateMeasure()`, `Calculate(null)`, and read
  `Distance`, `NormalDistance`, `DeltaX/Y/Z` and `Angle`.
- **Surface queries.** `IFace2.GetSurface()` returns an `ISurface`: `IsPlane`/`IsCylinder`/…; `CylinderParams` is
  `[point xyz, axis xyz, r]`; `IFace2.Normal` gives the plane normal. `IEdge.GetCurve()` returns an `ICurve`:
  `IsLine`/`IsCircle`, `CircleParams` (`[center xyz, axis xyz, r]`), `GetLength3(t0, t1)`.
- **Geometry check.** `IBody2.Check3` returns faults. The old server's check was fake.
- **Section properties** (VERIFIED 2026-10-31). `IModelDocExtension.GetSectionProperties2(faces)` (an array of flat faces in
  one plane; it clears the selection) returns 24 numbers in SI: status (0 = ok), area, centroid xyz, six moments about the
  model axes, the polar moment and the principal moments about the centroid, the principal angle and the three principal
  axes. A 100 x 60 face: 6000 mm², 5 000 000 and 1 800 000 mm⁴ (b·h³/12); with a Ø10 hole through its centre each less
  π·d⁴/64. Two parallel faces at different levels come back with moments that don't add up: refuse them. Section moduli
  aren't returned: I over the farthest tessellation vertex from each principal axis gave b·h²/6.

- **Costing** (VERIFIED 2026-10-31; `SolidWorks.Interop.sldcostingapi`). `IModelDocExtension.GetCostingManager()` →
  `CostManager` (call `WaitForUIUpdate()`), `CostingModel` is a `CostPart`; `GetBodies()` gives `CostBody` objects whose
  `GetBodyType()` says machined, sheet metal or structural. The part needs a common analysis
  (`CostPart.CreateCostAnalysis(<common template>)`) and each body its own (`CostBody.CreateCostAnalysis(<machining
  template>)`); `GetTemplatePathnames(swcCostingType_e)` lists the installed templates (metric and imperial). The part's
  `CostAnalysis` then reads `GetMaterialCost`, `GetManufacturingCost`, `GetSetupCost`, `GetTotalCostToManufacture` (=
  material + manufacturing) and `GetTotalCostToCharge`; `LotSize` and `TotalQuantity` are writable. The 100 × 20 × 60 steel
  block with a Ø10 hole: material 2.91 + manufacturing 3.07 = 5.98 USD at lot 100; at lot 10 the setup is spread over fewer
  parts and it costs more. Cost items (`GetFirstCostFeature` / `GetNextFeature`) read -1 for "no cost".
- **Design review** (VERIFIED 2026-10-31). `IFeature.GetErrorCode2(out warning)` flags rebuild errors;
  `ISketch.GetConstrainedStatus()` (swConstrainedStatus_e: 2 under, 3 fully, 4 over, 5/6 no or invalid solution) the sketch
  state; `IComponent2.GetConstrainedStatus()` floating components. Walking the tree with sub-features meets an absorbed
  sketch twice (in the tree and under its feature). SOLIDWORKS lets a fillet overflow its faces (r200 on a 60 mm face
  rebuilds without an error); a shell thicker than the part fails.
- **A sketch entity's own status** (VERIFIED 2026-12-09, 2023, S143). `ISketchSegment.Status` and `ISketchPoint.Status`
  read one below swConstrainedStatus_e: 1 still free, 2 fully defined, while `ISketch.GetConstrainedStatus()` read 2
  (under). A fixed line's ends slide along it: a dimension of a fixed line's length is taken, unless its ends sit where
  other fixed lines meet it; then SOLIDWORKS makes it driven while the sketch still reads under for the segments left
  free. A relation deleted through `ISketchRelationManager.DeleteRelation` in the open sketch is solved at once (a
  horizontal or the corner's coincident to the origin: `GetConstrainedStatus` 3 → 2 in the same call).
- **A relation whose model edge is gone** (VERIFIED 2026-12-11, 2023, S154). A line collinear to a block's bottom edge,
  the base sketch's side under it replaced by an arc: the sketch gets rebuild warning 1 (`swFeatureErrorUnknown`),
  `ISketch.GetConstrainedStatus()` still reads 3 (fully), and `ISketchRelationManager.GetRelationsCount(swDangling)`
  reads 1 (0 before). The model edge comes back from `ISketchRelation.GetEntities` as an `ISketchSegment` of the sketch
  itself (`Line2`, not in `GetSketchSegments`). A side redrawn straight, or an arc seen from a plane it projects to
  a line on, keeps the relation solved (no warning, nothing dangling).
- **Measure with arcs/circles** (VERIFIED). `IMeasure.Distance` follows `ArcOption`, default 0 = center: a hole's top circle
  to the Top Plane under it read 20.62 (center to the hole's bottom circle on that plane), 1 = minimum gave the true 20,
  2 = maximum 22.36. Set `ArcOption = 1` before `Calculate` for "the distance".
- **Touching faces** (VERIFIED): `Distance` is -1 (not applicable); `Angle` (rad) and `IsPerpendicular` still read.
  Two parallel planar faces on one plane get no `NormalDistance` (-1), touching or apart (VERIFIED 2026-12-22, 2023,
  S293); on two planes they read right, overlapping or not.
- **Closest distance** (VERIFIED 2026-12-22, 2023, S265). `IModelDoc2.ClosestDistance(a, b, out p, out q)` gives the true
  least distance (m) between trimmed geometry and its two points, 0 where they cross or touch: a face or a body against a
  face, edge, vertex, sketch segment (an arc over its own span), `IRefPlane`, `IRefAxis` (both unbounded), `IRefPoint` or
  coordinate system (`IFeature.GetSpecificFeature2`, not the feature). Measure gives an angle and no distance for two
  faces, or a plane and a face, that are not parallel, and read a cylinder's end face 53.85 from a face 44.72 away.
  `IEntity.GetDistance` measures untrimmed surfaces (0 for faces 20 apart) and returns -1 for reference geometry.
  **Not for circles on one plane, or parallel cylinders** (S266): there it gives the distance between the centers or axes,
  its two points on neither entity (40 for hole walls 34.65 apart), whatever `ArcOption` was; check that the points lie on
  the entities (`IFace2.GetClosestPointOn`). Measure reads those pairs right with `ArcOption = 1`, except an arc (a sketch
  arc, a partial circular edge) on a plane square to a full cylinder's axis: the center distance again, and a circle there
  that crosses the wall gets no `Distance` (-1). Sample the curve over its span against the face.
- **Closest distance between bodies** (VERIFIED 2026-12-22, 2023, S197). Between two components' `IBody2`s, or an edge and
  a body, `ClosestDistance` is exact in assembly space, both orders, parallel cylinders and arcs included, and fast (two
  bodies of 150 faces: 15 ms, against 22 500 face pairs). It reads 0 for touching and overlapping bodies alike, and the gap
  between the skins for a body wholly inside another: intersect copies (`Copy`, `ApplyTransform` with the component's
  transform, `Operations2`) to tell. `IComponent2` works as an argument, but a subassembly's gives -1. **A component's
  `IRefPlane` reads in its part's coordinates** (0 for a plane 55 away), unlike its axis, point, origin and coordinate
  system: move a copy of the body into that part's space. `IComponent2.GetBodies3` lists the bodies hidden in the part too
  (`IBody2.Visible` false); a hidden component's bodies read visible.

## 13. Display, views, images
- **Named views.** `IModelDoc2.ShowNamedView2("*Isometric", -1)`, then `ViewZoomtofit2()`.
- **Display mode.** `IModelView.DisplayMode` takes `swViewDisplayMode_e` values: 1 wireframe, 2 hidden lines removed,
  3 hidden lines grayed, 4 shaded, 5 shaded with edges. The old server was off by one.
- **Hiding.** Document toggles `swDisplayPlanes = 5`, `swDisplaySketches = 196`, `swDisplayAxes = 4` and
  `swDisplayOrigins = 6` hide and show reference geometry, followed by `GraphicsRedraw2()`.
- **Zoom to fit** (VERIFIED 2023 SP3). `ViewZoomtofit2()` fits the part's box (`IPartDoc.GetPartBox`), which takes in
  every sketch whose feature is shown, even with `swDisplaySketches` off (a circle 300 mm out, the 3D sketch holding the
  points of an axis through coordinates), and reference points; not a sketch hidden in the tree (absorbed by a feature),
  not reference planes or axes (an axis of two planes 300 mm out, shown, left the fit as it was). Blanking or toggling
  does not change the box. To fit what is shown: select the faces that reach each body's box extremes (`IEntity.Select4`)
  and the shown sketches and points (`IFeature.Select2`), `ViewZoomToSelection()`, clear the selection; the margin is
  `ViewZoomtofit2`'s. A sketch selected is fitted to its curves and points, not an arc's centre (a shallow arc's centre
  180 mm out left the fit as without it). A body selected (`IBody2.Select2`) zooms to more than the body. `ViewZoomTo2` does not take a model
  box (a 40 mm block's box overflowed the window).
- **Background** is a *system* preference (305 appearance, 99 colour): avoid it or restore it. The user had 305 = 3 and
  99 = 13813955.
- **Images.** `IModelDoc2.SaveBMP(path, w, h)` writes **BMP**. `SaveAs` to `.png` writes a real PNG of the window.
  Selected entities render light blue, so clear the selection first.

## 14. Simulation (static, VERIFIED end to end)
- **Add-in.** `ISldWorks.LoadAddIn(@"...\SOLIDWORKS\Simulation\cosworks.dll")` returns 0 when OK; there were no dialogs.
  Then `GetAddInObject("SldWorks.Simulation")` → `.CosmosWorks` (`ICosmosWorks`) → `.ActiveDoc` → `.StudyManager`.
- **Study.** `CreateNewStudy3(name, 0 /*static*/, 0 /*solid mesh*/, out err)`. Study types: 1 frequency, 2 buckling,
  3 thermal, 5 nonlinear, 6 drop, 7 fatigue.
- **Fixture.** `study.LoadsAndRestraintsManager.AddRestraint(0 /*fixed*/, faces, null, out err)`. **The faces array must be
  passed by value as a variant array.** The VBA form was `(Array(face))`; an array variable passed by reference gave
  NoEntities (10) and InvalidArray (6). From C#, pass `new object[] { new DispatchWrapper(face) }` and verify.
- **Pressure.** `AddPressure(0 /*normal*/, faces, null, out err)`, then `PressureBeginEdit()`, `Unit = 0` (SI Pa),
  `Value = 1e5`, `PressureEndEdit()`.
- **Mesh.** `study.Mesh.Quality = 1`, `GetDefaultElementSizeAndTolerance(0, out es, out tol)` (**doubles**), then
  `CreateMesh(0, es, tol)`.
- **Run.** `RunAnalysis()` returns 0 when OK; 30 means invalid loads or boundary conditions. It blocks.
- **Results.** `GetMinMaxStress(9 /*VON*/, 0, 1, null, 3 /*N/mm²*/, out err)` and
  `GetMinMaxDisplacement(3 /*URES*/, 1, null, 0 /*mm*/, out err)` return `[nodeMin, min, nodeMax, max]`.
- **Oracle.** A 100 × 10 × 10 AISI 1020 cantilever fixed at x = 0 with 0.1 MPa on top gives σvM max 32.04 MPa (beam theory
  30) and δmax 0.07530 mm (theory 0.075).
- **Cleanup.** `ISldWorks.UnloadAddIn(path)`. Closing a document that has studies prompts "save Simulation data?".
- **Frequency** (VERIFIED 2026-10-31). `CreateNewStudy3(name, 1, 0, …)`, fixtures as for static, mesh, then
  `study.FrequencyStudyOptions.Options = 0` (number of frequencies) and `.NoOfFrequencies = n` before `RunAnalysis`.
  `ICWResults.GetResonantFrequencies(out err)` returns groups of four: mode number, rad/s, Hz, period. A 10 x 10 x 200
  AISI 1020 column fixed at its foot: 203.29 Hz twice (beam theory 203.2), then 1259 Hz (6.27 x f1 in Euler-Bernoulli,
  lower with shear) and 3464 Hz (torsion). Without fixtures: six modes at 0 Hz, then 1281 Hz (free-free theory 1293).
  On SOLIDWORKS 2023 that free-free study stops with `RunAnalysis` 24 under the automatic solver (`SolverType` 0, the
  default) and under Direct Sparse (1), soft springs or not; FFEPlus (2) solves it, and so does automatic with
  `UseSoftSpring2 = true`. `sim_run` sets FFEPlus when there are no fixtures (VERIFIED 2026-11-16).
- **Buckling** (VERIFIED). `CreateNewStudy3(name, 2, 0, …)`, fixtures and loads, mesh, `BucklingStudyOptions.BucklingModes
  = n`, solve; `GetBucklingLoadFactors(out err)` gave one plain factor: 10.2848 for 1 kN on that column's head (Euler,
  fixed-free: π²EI/(2L)² = 10.28 kN). Both study types ran with SOLIDWORKS Premium's Simulation licence here.
- **Gravity** (VERIFIED). `AddGravity(plane, out err)` (one per study), then `GravityBeginEdit`, `Unit = 0` (SI, m/s²),
  `SetGravitationalAcclerationValues(dir1, dir2, normal)` along the reference plane's axes, `GravityEndEdit`;
  `GetGravitationalAcclerationValues` reads them back. The 100 x 10 x 10 cantilever under 10 g bent 0.005828 mm
  (wL⁴/(8EI) = 0.00581) and its fixture carried 7.747 N, the part's weight.
- **Fixtures** (VERIFIED). `AddRestraint` with `swsRestraintType_e` 3 roller/slider (flat faces: no motion along their
  normal), 2 symmetric (flat), 4 fixed hinge (cylindrical); `RestraintType` reads back. On a solid's end face roller and
  symmetry hold the same: the 100 mm cantilever with its end on either bent 0.2562 mm under 500 N (free: 1.0034 mm), the
  guided cantilever's PL³/(12EI) = 0.25 mm plus shear.
- **Thermal** (VERIFIED 2026-10-31). `CreateNewStudy3(name, 3, 0, …)`, `ThermalStudyOptions.SolutionType = 1` (steady
  state). `AddTemperature`, `AddConvection`, `AddHeatPower`, `AddHeatFlux` take faces as for pressures; set the values
  inside their Begin/EndEdit with `Unit = 0` (Kelvin, and SI for the rest): `TemperatureValue` (K),
  `ConvectionCoefficient` (W/(m²·K)) and `BulkAmbientTemperature` (K), `HPValue` (W), `HFValue` (W/m²); all read back.
  SOLIDWORKS' own example uses `Unit = 1`, which makes them °F and English units. `GetMinMaxThermal(0 TEMP, 1, null,
  2 °C, …)` and `(8 HFLUXN, 1, null, 0, …)` return [node, min, node, max], but the node numbers aren't usable for a
  location. The 100 x 10 x 10 AISI 1020 bar (k 47): 100 °C to 20 °C gave a flux of exactly 37 600 W/m² (kΔT/L); with h
  100 to 20 °C off its end, that end reached 85.9649 °C (series resistance: 85.965); 1 W in and h 50 out gave 220 and
  241.277 °C (theory 220, 241.28).
- **Plots** (VERIFIED). `ICWResults.CreatePlot(type, component, units, false, out err)` with `swsPlotResultTypes_e` 2
  stress (component 9 von Mises), 1 displacement or amplitude (3 URES), 5 thermal (0 TEMP, 8 HFLUXN); `ICWPlot.SetModeShape(n)`
  picks a frequency or buckling mode, `ShowDeformedPlot(true, 0, 0, true)`, `ActivatePlot()` shows it in the graphics
  area, and a viewport capture then has the plot, legend and title. **CreatePlot ignores its unit**: a displacement plot
  came in ångström (swsLinearUnit_e 6, 10⁷ x mm). `SetComponentUnitAndValueByElem(component, unit, false)` afterwards
  sets it. `GetMinMaxResultValues` returns [node, min, node, max] in that unit, equal to the study's results. A factor
  of safety plot (type 4, criterion 0) gave -1.53 x 10⁶ … 1.48 x 10⁶: UNRESOLVED.
- **Assemblies** (VERIFIED). The same study flow on an assembly: the solids are the components' bodies (boxes from
  `IComponent2.GetBox`), fixtures and loads on component faces in assembly context, the materials each part's own
  (Simulation takes them from the parts). Two 50 mm AISI 1020 halves end to end bent 0.200681 mm under 100 N, the
  one-piece 100 mm bar 0.200669: touching parts are bonded by default (`GetGlobalContact` reads 0).
- **Global contact: UNRESOLVED.** `ICWContactManager.SetGlobalContact(1 free | 2 no penetration, 0)` reads back, but the
  two halves still gave 0.200681 mm (a free half would leave the load unsupported). Component contact
  (`CreateContactComponent`) and contact sets (`CreateContactSet2`) are untried.
- **Beyond these** (connectors, local contacts): the API survey in §17.

## 15. VBA engine facts (for `vba_run`)
- **Format and runner.** `RunMacro2(path, module, proc, 0, out err)` runs plain-text `.swb` files written in SolidWorks
  BASIC.
- **Compile and syntax errors are SILENT:** nothing runs, there's no dialog, and the error is 0.
- **Runtime errors** without a handler open a modal "Microsoft Visual Basic" dialog (Continue/End/Debug/Help).
- **Reserved names:** `Log`, `Imp`, `Eqv` and `Mod` break silently as identifiers.
- **Encoding.** The file is read in cp1252; non-Latin-1 characters become `?` (use `Chr(216)` for Ø).
- **Coding rules.** Declare variables `As Object/Variant/Double/Long/String/Boolean`.
- **Constants by name** (all of them read live 2026-12-23, 2023 SP3): a macro knows the enums of `swconst` (7,890 names, each
  its right value) and `swcommands`, bare or as `swX_e.name`. It does not know those of the add-ins (`cosworks`,
  `sldcostingapi`, `swmotionstudy`, `swdimxpert`): with no `Option Explicit` such a name, or a misspelt one, is a new empty
  variable, 0 with no error; `swX_e.name` of one fails with 424, and `As swX_e` does not compile. `vba_run` names them
  (S214), with the numbers from the interop assemblies in `api\redist`.
- **An equation manager does not outlive a new configuration** (2026-12-23). One got by `GetEquationMgr` before
  `AddConfiguration3` and used after it (`SetEquationAndConfigurationOption`) breaks the document at the next
  `AddConfiguration3`: "61704: Internal application error", `swUnitSystem` reads -1, `GetEquationMgr` gives nothing, tree
  reads raise `RPC_E_SERVERFAULT`. Seen on the active document; one behind another came through. Other documents stay whole. Got again after each configuration, all runs. The broken
  document closed without saving and opened again is whole.
- **An open selection access rolls the model back.** After `AccessSelections` with neither `ModifyDefinition` taken nor
  `ReleaseSelectionAccess` called (an error between them), every feature from the accessed one's sketch on reads
  `IsRolledBack`, and it stays after the macro ended; `EditRollback(swMoveRollbackBarToEnd, "")` brings the model back.
  `Environ("TEMP")` and `Array()` work.
- **Late binding** exposes only the default interface (ellipse methods give error 438). `face.Select4` and line
  `GetStartPoint2` work.
- **Locale.** `Print` and `Format` use the decimal comma; `Str()` uses a dot (and drops the leading zero: `.025`).
- **A macro can wedge the engine** (seen 2026-10-22). After a macro created an assembly, called `AddComponent5`, and
  assigned an object to `comp.Transform2` without `Set`:
  - `RunMacro2` returned while that macro still held its output file open;
  - from then on **every** `RunMacro2` returned False with error 0, and nothing ran;
  - `GetCurrentMacroPathName` raised `RPC_E_SERVERFAULT`.

  Recovery: reset the VBA project or restart SOLIDWORKS. `vba_run` detects this with a canary macro and says so,
  instead of reporting a syntax error. Always use `Set` for object assignments. The same assignment ran without a wedge
  on 2023 SP3 (2026-12-23).
- **A macro suspended at will** (2026-12-23): `Stop` opens the VBA editor in break mode, its window (class
  `wndclass_desked_gsk`) titled "Microsoft Visual Basic for Applications [break]", and `RunMacro2` does not return. With the
  calling process gone, every later `RunMacro2`, from any process, runs nothing at once, as in the wedge above, while
  other COM calls go through. The suspended macro's output file is there with 0 bytes: `Print #` is written out only when
  the macro ends. Run > Reset, or closing the editor's window, ends it. `sw_status` reads the title.
- **The engine can also be wedged before any macro ran** (seen 2026-10-24). In a session restarted before a live-test
  run that uses no VBA, the first `vba_run` found the canary failing. Closing SOLIDWORKS then crashed it ("SOLIDWORKS
  Error Report", `SLDEXITAPP.exe`, fault module `vbe7`). While that report window is open, starting SOLIDWORKS fails
  with `CO_E_SERVER_EXEC_FAILURE` (0x80080005): the report has to be closed first (it offers to send the report, so a
  person decides). Cause unknown; see M8's infrastructure items (DESIGN §7.2).
- `Print #` output is ANSI. The `vba_run` wrapper's `Echo` escapes non-ASCII characters as `\uXXXX`, and string
  literals with non-ASCII characters are rewritten to `ChrW()`, so the macro file is pure ASCII.

## 16. Win32 dialog handling
- **Discovery.** SolidWorks dialogs are top-level `#32770` windows owned by the SLDWORKS.exe process.
- **Pressing buttons.** `PostMessage(dialog, WM_COMMAND, GetDlgCtrlID(button), buttonHwnd)` works without focus;
  `BM_CLICK` does not. For owner-drawn dialogs such as Modify, send `WM_COMMAND(IDOK=1 / IDCANCEL=2)`.
- **Seen in testing:**
  - `Microsoft Visual Basic` (run-time error: Continue/End/Debug/Help);
  - `Modify` (dimension);
  - `Simulation` ("Do you want to save Simulation data?", Yes/No).

## 17. Add-in and extended APIs (survey of 2026-10-24, for M8)
Names checked against the 2025 help and the interop assemblies; behaviour **UNVERIFIED** unless a line says otherwise.
The plan that uses them is DESIGN §7.2.
- **Where.** The help is `<SOLIDWORKS>\api\*.chm` (core, Simulation `cworksapi`, Costing, Motion, Utilities, DimXpert,
  FeatureWorks, Design Checker, Inspection, Toolbox, Routing, Visualize, 3D printing, Document Manager, PDM, eDrawings,
  Sustainability); the interop assemblies are in `api\redist`.
- **On the test machine** (Premium 2025 SP1.2): CAM, Flow Simulation, Plastics, Inspection, Visualize, Electrical,
  Composer, PDM, Manage and eDrawings are installed as products. The SOLIDWORKS folder also holds Toolbox, Utilities
  (`sldutils`), DFMXpress, DriveWorksXpress, FloXpress, ScanTo3D, FeatureWorks (`fworks`), Design Checker (`dsgnchk`),
  the Animator and the ray-trace renderer (`sldraytracerenderu.dll`).
- **Add-in ids.** Simulation is `{081FC34C-496D-42E2-8A3D-E885172C6BCB}` (`Simulation\cosworks.dll`); SOLIDWORKS CAM
  is `{CCAC6208-0E19-6455-2022-2025CEB541FA}` (`SOLIDWORKS CAM\cwaddinu.dll`). Start-up flags live in
  `HKCU\SOFTWARE\SolidWorks\AddInsStartup`; this server never writes them (it uses `LoadAddIn`/`UnloadAddIn`).
- **Toolbox: no insertion API.** `SolidWorks.Interop.swbrowser` exposes only `IApplication` and `IPDMDocManager`
  (PDM document events); `toolboxapi.chm` documents the configurator (`IToolBoxConfiguratorApplication`);
  `IAssemblyDoc.UpdateToolboxComponent(level)` refreshes existing Toolbox components from the Toolbox settings;
  `IModelDocExtension.ToolboxPartType` reads or sets whether a part is a Toolbox part. The master parts are plain
  files: 1,844 `.sldprt` under `C:\SOLIDWORKS Data\browser\<standard>\<category>\…` (ISO, DIN, ANSI, SKF, …).
- **Costing** (`sldcostingapi`). `IModelDocExtension.GetCostingManager` → `ICostManager` (`CostingModel`,
  `GetTemplatePathnames`) → `ICostPart` (`CreateCostAnalysis`, `GetCostAnalysis`, `SetCostingMethod`, the bodies) →
  `ICostAnalysis` (`GetTotalCostToManufacture`, `GetTotalCostToCharge`, `GetMaterialCost`, `GetManufacturingCost`,
  `GetSetupCost`, `LotSize`, `TotalQuantity`, `GetSpecificAnalysis`), with the specific analyses
  `ICostAnalysisMachining`, `…SheetMetal`, `…Plastic`, `…Casting`, `…3dPrinting` and `…Structural`.
- **Motion** (`swmotionstudy`). `IModelDocExtension.GetMotionStudyManager` → `IMotionStudyManager` → `IMotionStudy`,
  with results and plots (`IMotionStudyResults`, `IMotionPlotFeatureOutput`) and AVI output (`IAVIParameter`).
- **Utilities** (`gtswutilities`). `IUtilities` → `ICompareDocument`, `ICompareFeature`, `ICompareGeometry`
  (`CompareGeometry3`, `SaveCompareVolumeResults`), `IGeometryAnalysis`, `IThicknessAnalysis`, `IPowerSelect`,
  `IFeaturePaint`, `IFindReplaceAnnotations`.
- **Others.** FeatureWorks `IFeatureWorksApp`; Design Checker `ISWDesignCheck`; Inspection (`IInspectionAddinMgr`,
  `IInspectionProject`, characteristics and balloon settings); Visualize (`IVisualizeAddin`, render options); 3D printing
  `ISw3DPrinter`; Sustainability `IModelDocExtension.GetSustainability`. No API was found for DFMXpress or Smart
  Fasteners.
- **Simulation beyond static** (`cosworks`).
  - Study types (`swsAnalysisStudyType_e`): 0 static, 1 frequency, 2 buckling, 3 thermal, 4 optimization,
    5 nonlinear, 6 drop test, 7 fatigue, 8 dynamic, 9 pressure vessel, 13 topology. Which ones the licence allows is
    unverified: frequency, buckling and thermal may need Simulation Professional.
  - Fixtures (`swsRestraintType_e`): 0 fixed, 1 immovable, 2 symmetric, 3 roller, 4 hinge, 5 reference geometry,
    6 flat face, 7 cylindrical faces, 8 spherical surface, 9 cyclic symmetry.
  - `ICWLoadsAndRestraintsManager`: `AddForce3`, `AddPressure`, `AddGravity`, `AddCentrifugalForce`, `AddBearingLoad`,
    `AddRemoteLoad`, `AddTemperature`, `AddConvection`, `AddHeatFlux`, `AddHeatPower`, `AddRadiation`,
    `AddPrescribedDisplacement`, and the connectors `AddBoltConnector`, `AddPinConnector`, `AddSpringConnector`,
    `AddBearingConnector`, `AddRigidConnector`, `AddSpotWeldConnector`, `AddEdgeWeldConnector`.
  - `ICWContactManager`: `SetGlobalContact`, `CreateContactSet2`, `FindTouchingFacePairs`. `ICWMesh.ApplyMeshControl`.
  - `ICWResults`: `GetResonantFrequencies`, `GetBucklingLoadFactors`, `GetMinMaxFactorOfSafety2`, `GetMinMaxThermal`,
    `GetConnectorForces2`, `GetContactForcesAndFriction`, `CreatePlot`, `CreateStressHotSpotPlot`; `ICWPlot`:
    `SetFOSPlot`, `SetModeShape`, `GetResultsProbeManager`.
- **Core API for M8** (present in 2025): `IDimensionTolerance` (`Type`, `SetValues2`, `SetFitValues`),
  `IDrawingDoc.AddHoleCallout2`, `NewSheet4`, `CreateFlatPatternViewFromModelView3`, `InsertBreakHorizontal`,
  `CreateAuxiliaryViewAt2`, `CreateBreakOutSection`, `IView.InsertWeldmentTable`, `IModelDoc2.InsertWeldSymbol3`,
  `IBomTableAnnotation.SaveAsExcel`, `ITableAnnotation.SaveAsText2`, `IConfiguration.GetCutListItems`, `IBodyFolder`,
  `InsertWeldmentTrimFeature2`, `InsertEndCapFeature3`, `InsertGussetFeature3`, `InsertFilletBeadFeature3`,
  `GetSectionProperties2`, `GetPackAndGo` / `SavePackAndGo` (`IPackAndGo`), `InsertNewVirtualPart`, `EditPart2`,
  `CreateSaveBodyFeature`, `IPartDoc.InsertPart3`, `IPartDoc.MirrorPart2`, `InsertDwgOrDxfFile2`, `InsertSketchText`,
  `InsertSplitLineProject` / `InsertSplitLineSil`, `IThreadFeatureData`, `swFmFillPattern` (105), `swFmCurvePattern`
  (103), `InsertMoldPartingLine`, `InsertMoldShutOffSurface`, `InsertFillSurface2`, `ISldWorks.GetRayTraceRenderer`,
  `IModelViewManager.CreateSectionViewData`, `InsertFamilyTableNew`, `IAssemblyDoc.DissolveSubAssembly`,
  `IHoleSeriesFeatureData`, `IConfigurationManager.AddSpeedPak2`.

## 18. M9 recipes (2026-10-31)
- **Sheet bodies' area.** `IBody2.MassOfBody()[4]` is wrong for surface bodies (320 000 mm² for a 100 × 60 sheet):
  sum `IFace2.GetArea()` over their faces.
- **Fill surface** (VERIFIED). Boundary edges selected with mark 1 (contact) or 513 (tangent), then
  `IFeatureManager.InsertFillSurface2(2, options, null, null, null, null)`; `swMergeResult` 4 joins the patch to its
  neighbours and `swTryToFormSolid` 2 closes a tube into a solid.
- **Trim surface** (VERIFIED). Select the tool (plane, sketch or surface body) first, then
  `PreTrimSurface(mutual, true, false, removePicked)`, pick the pieces with `SelectByID2("", "SURFACEBODY", x, y, z,
  true, 0, null, 0)` at points on them, and `PostTrimSurface(true)`. A ray with `swSelFACES` as the piece made nothing.
- **Extend / untrim** (VERIFIED). `IModelDoc2.InsertExtendSurface(linear, 0, distance)` on selected surface edges (void:
  find the feature by the tree); `IFeatureManager.InsertUntrimSurface2(swFaceUntrimTypeInternalEdges, …, 0, true, false)`
  on one face fills its holes (type `UnTrimRefSurf`).
- **Curves** (VERIFIED). Projected: faces mark 1, sketch mark 2 (and a second sketch mark 4 for sketch on sketch), then
  `CreateDefinition(swFmRefCurve = 14)` as `IProjectionCurveFeatureData` and `CreateFeature`; a line projected through
  a cylinder lands on both sides. Composite: entities on mark 1, `IModelDoc2.InsertCompositeCurve()`. Through points:
  `InsertCurveFileBegin`, `InsertCurveFilePoint(x, y, z)` in m, `InsertCurveFileEnd`. The curve's segments:
  `IFeature.GetSpecificFeature2()` as `IReferenceCurve`, `GetSegments()` (edges, not selectable).
- **Wrap, dome, indent** (VERIFIED). Wrap: faces mark 1, sketch mark 4, `InsertWrapFeature2(type, depth, reverse, 0, 5)`
  (type name `Emboss` for every kind). Dome: the face on mark 1, `IModelDoc2.InsertDome(h, reverse, elliptic)` (void;
  within 0.01 % of a spherical cap). Indent: target body mark 1, a face of the tool mark 4,
  `InsertIndent(thickness, clearance, false, true, cut, false)` (type `Punch`); a zero thickness makes nothing even
  for a cut, and a tool wholly inside the target makes nothing. The target body is renamed afterwards.
- **Flex: not verifiable.** `InsertFlexFeature` makes a feature only with the body selected on mark 1; its twist (type 1)
  of a 10 × 10 × 100 bar by 90° grew the volume by 20 % with a bulging section, whatever the triad's axis roles.
- **Ray casts** (VERIFIED). `IModelDocExtension.RayIntersections(DispatchArray(bodies), points, directions, 0, 1e-7,
  1e-7, true)` then `IModelDoc2.GetRayIntersectionsPoints()`: per hit body index, ray index, type, x, y, z (with
  `swRayPtsOptsNORMALS` the normal after). Thousands of rays in one call are fine.
- **Mold tools.** `InsertMoldPartingLine(flip)` (pull plane mark 1, edges mark 4) and `InsertMoldPartingSurface(4, …,
  distance, 0, 1, 0, true)` work (and hide the part); `InsertMoldCoreCavitySolids(d1, d2, false, 0)` with the block sketch
  selected made nothing, on or off the parting surface's plane. A block split by a plane after the part was subtracted
  counts the void as a third piece; split the plain block first. `InsertMoveCopyBody2(0, …, 0, true, 1)` copies a body in
  place (the body on mark 1).
- **Section views** (VERIFIED). `IModelViewManager.CreateSectionViewData()` (cast to `SectionViewData`), `FirstPlane` = a
  plane or planar face, `FirstOffset`, `ShowSectionCap`, `GraphicsOnlySection = false`, `CreateSectionView`; then
  `RemoveSectionView()` restores the view exactly. With `GraphicsOnlySection = true` the section stays.
- **Renders.** `ISldWorks.GetRayTraceRenderer(swPhotoView)` returns nothing in SOLIDWORKS 2025.
- **Subassemblies** (VERIFIED). `IAssemblyDoc.InsertNewVirtualAssembly(out comp)`, then
  `ReorganizeComponents(Component2[] components, comp)`: a typed array; object arrays and dispatch arrays return false.
  Dissolve: select the subassembly, `DissolveSubAssembly()`.
  Both make each component moved anew (VERIFIED, 2023, S244): another instance number, sometimes one another component
  had, and its persistent reference (status 1), `GetID` (-1) and pointer end. A virtual one's file is renamed too
  (`X^asm` to `Copy of X^sub`). What stays: the file, the configuration, the place, fixed, suppression, and the mates
  under other names. The subassembly's own pointer lives on when it is saved to a file too.
  The mates (VERIFIED 2026-12-24, 2023 SP3, S325): each one on a moved component is made anew, with another id too, its
  type, value and entities (`EntityParams`) the same. A new subassembly is rigid, so two distance mates from two of its parts
  to one plane or face outside it read 51 (as warnings) after the rebuild though they agree; flexible, or dissolved again,
  both read 0. `DissolveSubAssembly` deletes every mate to the subassembly's own planes, those in its document and the
  assembly's, with no error; the others in its document come up to the assembly. `GetErrorCode2` and `GetWhatsWrong` give the
  51s right after `OpenDoc6`, with no rebuild.
  Save it with `SaveAs3` of its document (`Silent`): that writes its own file, the virtual components with it, and makes it
  no longer virtual. `IComponent2.SaveVirtualComponent` also writes the file of every component inside, at any level,
  whose document is marked unsaved, the user's and those only a rebuild marked too (VERIFIED, 2023, S298).
  A virtual **part** is saved with `IComponent2.SaveVirtualComponent(path)`: every instance then points at the new file, not virtual
  and named after it, mates unchanged; the assembly's file is not written (VERIFIED 2026-12-24, 2023 SP3, S186).
  SpeedPak: `IConfigurationManager.AddSpeedPak2(1, 1.0)`,
  checked with `IConfiguration.IsSpeedPak()`.
- **Contact sets** (VERIFIED). `ICWContactManager.CreateContactSet2(swsContactSetTypeStaticNonLinearNoPenetration 0,
  swsSelectionFaceEdgeVertexPoint 0, source faces, target faces, out error)` with the same array flavours the loads use;
  `ContactSetCount` goes up by one. Two stacked bars bend 3–5 times as much as bonded ones.
- **Nonlinear statics and reports** (VERIFIED). A nonlinear study (type 5) takes the static fixtures and loads; its
  `StressRange` / `DisplacementRange` are step 1 (1 % of the load): read `GetMinMaxStress(VON, 0, n, null, units, out e)` and
  `GetMinMaxDisplacement(URES, n, null, units, out e)` at `n = GetMaximumAvailableSteps()`. `ICWStudy.GenerateReport(folder,
  name, false)` returns 0 on success (1 is a wrong path, despite SOLIDWORKS' example testing for 1) and writes
  `<folder>/<document>-<name>.docx`.
- **FeatureWorks** (VERIFIED). Load `<SOLIDWORKS>\fworks\fworks.dll`, `GetAddInObject("FeatureWorks.FeatureWorksApp")` as
  `IFeatureWorksApp`, make the part the active document (otherwise it recognizes nothing), `RecognizeFeatureAutomatic(
  (short)options)` returns the count, `CreateFeatures((short)options)`.
- **Motion studies: results UNRESOLVED.** `GetMotionStudyManager().CreateMotionStudy()`, `StudyType` 4 or 2,
  `SetDuration`, a motor from `CreateDefinition(swFmAEMRotationalMotor)` with `DirectionReference` and `Location` both the
  face from `GetSelectedObject6` (direction alone moves nothing), `ConstantSpeedMotor(rpm)`, `CreateFeature`,
  `Calculate()` all succeed and the component turns. But `SetTime` + transforms gave inconsistent angles,
  `GetCMPosition` returns a `MathVector` (zeros for Basic Motion, the final position for Motion Analysis), and
  `ICosmosMotionStudyResults.GetValues` (entities selected before `Calculate`, typed `IEntity[]`) gave a constant centre
  of mass and a zero motor torque under gravity.
