# Findings

What sessions found using `solidworks-mcp`, this fork's server, written by them without
being asked, one dated entry per session at the end of this file. Those sessions mostly
run in other repos: by the owner's Git rule they write here and never commit. The
paragraph that tells them to is in the owner's global `CLAUDE.md`.

What an entry holds:

- a call that failed, or that reported `ok` while the result was wrong (these matter
  most: the server's value is that its checks can be trusted);
- a workaround the session needed, and what it cost (calls, a document thrown away);
- a tool or option that was missing for the task at hand;
- a call pattern that wasted tokens (many calls for one thing, a large result read once);
- what the session learned about using the server on SOLIDWORKS 2023 that the next
  session should know.

Check [`open_items.md`](open_items.md) first: when a point bears on an item, name it
(`S3, met again`). A session with no findings writes no entry.

One entry: heading `**YYYY-MM-DD: <what was done, in general terms>**`, then a line naming
the server build (the `bin\0.1.0-<stamp>` folder `sw_status` or the registration points
at), then numbered points. Each point names the tool, what happened against what was
expected, the workaround if any, and whether the server reported success.

**The problem only, never its source** (owner's rule, 2026-11-09; this fork is public once
pushed). An entry does not say where the problem was met:

- no repo, project or client name;
- no file, part, assembly, drawing or document name, and no path;
- no report, section or session reference.

It describes the geometry in general terms ("a slope rising 7.5° from the end of a flat
line", "a sheet-metal part with a blind hole"). It gives the tool calls and the numbers
that show the fault, and nothing that identifies the design. The same holds for the items
in `open_items.md` and `closed_items.md` and for an issue or PR sent upstream.

**Sorting.** A session in this repo sorts the entries into `open_items.md`, and adds a line
under each entry it sorted, naming where each point went by the entry's own numbers:
`Sorted into S6 (1, 3); S2 (2). Held: S1 (5). Not filed (4): one-off.` (`Held:` names the
Waiting items a point proves.) Nothing here is decided until it is an item there. An entry is not edited once its session has ended, and none is deleted.

---

**2026-11-09: first tests of the fork on SOLIDWORKS 2023 SP3**

Written by the session that set up this register, from that day's four test sessions.
Builds `0.1.0-20261109-145700` (interop patch) and `…-163234` (plus the section fix).
Tasks: a sheet-like tray part with sloped walls, ears and holes; a hinge assembly with a
limit mate; an A3 working drawing of the tray with two sections, made twice.

1. **`drw_view_section` drew its cut line at `viewCentre + scale · input`**, so both sections
   missed the part, while every check reported passed. Cause in `DrawInView`
   (`Xform.Identity`). Fixed locally (`1de5067` + `3f43c50`), run and held in build
   `…-163234`: both sections hatched and in place. Sent as PR #1.
2. **After any `drw_view_section` the view's sketch stays open**: `doc_undo` refuses with
   `SKETCH_STATE`, and `sketch_finish` refuses drawings (`WRONG_DOC_TYPE`). Nothing added
   after a section can be undone. Still there with the fix.
3. **No tool deletes or moves a drawing view, dimension or note.** With 2, every misplaced
   annotation meant throwing the drawing away: the second drawing test was rebuilt four
   times (≈160 calls against ≈45 for a clean run). The largest token cost of the day.
4. **`drw_dimension_add` kept two wrong dimensions**: an angular that came out as the
   supplement (155.77° for 24.23°) was reported as "matches the geometry", and a
   `vertical` between two edge-on circles came out as a 180° angle, unchecked. Issue #5.
5. **`doc_open` on a valid STEP gave 16 surface bodies and no solid, reported `ok`**; an
   older AP203 STEP failed with a modal dialog. 3D Interconnect is forced off, and the
   legacy translator fails on this install. File > Open gives the right solid. Each import
   also leaves system option `Double 2` changed. Issue #2.
6. **`sketch_dimension_add` angular refuses the acute angle at a shared vertex**
   (`VERIFY_FAILED`, "7.5° instead of 172.5°") although 7.5° was asked. Workaround: a
   construction line collinear with the first line, the other way. Issue #3.
7. **`dimension_set` left the part in two solid bodies without a warning** (an extrude
   raised past a later cut's profile); seen only as `bodies: 2`. Issue #4.
8. **A fully defined sketch costs about 15 calls**: `sketch_relation_add` and
   `sketch_dimension_add` take one relation or dimension each. The tray's geometry took
   ≈53 calls, two sketches of ≈15 calls each.
9. **Five `sw_help` calls at session start read 23.5k characters**, the largest result of
   the modelling session. A session that knows the tools does not need them.
10. **Drawing output that needs manual work**: dimensions as `100,00` (2 decimals, decimal
    comma from the locale, no precision option); no parentheses for reference dimensions;
    hole callouts without `4×` / `6×` and as blind depth (the holes were modelled blind,
    one feature each); the title block's DWG NO is the file name, material and weight
    empty; "SECTION A-A" labels fixed below the view; an aligned section cannot be
    unaligned or moved.
11. **A dimension at a section's cut face is not possible**: `drw_dimension_add` takes model
    edges and vertices only, so the wall height where the plane cuts (42.5) went into a note.
12. **Section orientation, not in the tool description**: the arrows point along the line
    direction turned 90° clockwise, and the view is drawn as seen along them. Above a top
    view, a line drawn right → left gives the section floor-down.
13. **Lesson**: make the risky drawing dimensions (angles, edge-on circles) before the first
    section, while `doc_undo` still works, or try them on a throwaway drawing.
14. **Held, worth keeping**: Hole Wizard countersink with `dimension_set` on
    `Near C'Sink Dia.` (6.9 → 6.5) survives a forced rebuild; `material_add` +
    `material_set` gave PETG without registering a folder; custom properties linked to a
    dimension (`"D1@Wall"`) read back; hinge and limit mates stop the drag at both limits;
    interference matches the hand value; saving to the project folder works without
    `SWMCP_WRITE_ROOTS`.
15. **Small**: a component reported `fully` defined after the limit mate, `under` after a
    drag. Two open documents can share a title (an import named like its source); handles
    tell them apart.

Sorted into S1 (1); S2 (2); S3 (3); S4 (4); S5 (5); S6 (6); S7 (7); S8 (8); S9 (9);
S10 (10); S11 (11); S12 (12). Held: (13), (14), kept here as notes. Not filed (15): minor,
seen once.

**2026-11-09: drawing and setup lessons from the first tests, moved here from a memory**

Builds `0.1.0-20261109-145700` and `…-163234`. These were kept as a memory in the testing
workspace; they are workarounds for the server, so they belong here. Point 6 is the
baseline for S8 and S9, measured before any fix, to compare against after.

1. **`drw_dimensions_auto` is not usable.** On a part whose sketches are fully defined it
   gave 25 dimensions: construction dimensions of a cut profile and of an extrude height
   that only serves a later cut, two of the same length, overlapping texts, some off the
   sheet, and none for features whose sketches had no dimensions. With no tool to remove
   them (S3) the drawing was restarted. Reported as success. Workaround: manual
   `drw_dimension_add` only.
2. **Which model axis points where on the sheet is not reported.** In a top view model −Z
   points up the sheet. `textAtMm` for an angular is placed by that sign; guessed wrong,
   the dimension came out as the supplement (S4). Proposal: the view's model-to-sheet axes
   in the `drw_view_add` / `drw_info` result.
3. **The sheet format's drawable area is not reported.** The ISO A3 format's left border is
   at x ≈ 19 mm; a note placed at x = 18 overwrote the zone letters. Proposal: border and
   title block rectangles in `drw_info`.
4. **A projected side view from a top view came rotated 90°** (model Y horizontal), not
   usable as a side view, with no option to rotate it (upstream ROADMAP T10.10).
5. **Hole callouts follow the model, with no override**: `n×` only when the holes are one
   feature patterned, "through" only for through holes. Holes made one feature each, blind
   to the plate's thickness, gave `Ø4,50 ↧5,00` without a count (S10). Usage until then:
   model holes as one feature plus a pattern, end condition through.
6. **Baseline before S8/S9, build `…-163234`**: tool schemas 161 tools, 247 690 characters
   (median 1 355, `sketch_add` 4 407); server instructions 2 786. A part with two fully
   defined sketches, shell, mirror and two Hole Wizard holes: ≈53 calls for the geometry,
   ≈35k characters of results, 560–750 characters per call on average; each fully defined
   sketch ≈15 calls. Five `sw_help` calls at the start: 23.5k characters. A two-section A3
   drawing: ≈45–68 calls in a clean run, ≈160 with four restarts (S2, S3).
7. **Setup**: `tools\install.ps1` without `-NoRegister` registers the server at user scope
   under the name `solidworks`, which clashes with any other server of that name. Register
   by hand at local scope instead.

Sorted into S13 (1); S14 (2, 3); S10 (4, 5); S8, S9 (6); S15 (7).

**2026-11-09: which build a session is running cannot be told from inside it**

Builds `…-163234` (running) and `…-181555` (registered).

1. **`sw_status` reports `"serverVersion":"0.1.0"` only**, with no build stamp and no commit.
   A session that was open while the server was rebuilt and registered again under a new
   name kept running the old process (the old name, build `…-163234`), while
   `claude mcp list` already showed the new exe (`…-181555`). Nothing inside the session
   shows the difference. Entries here are asked to name the build, and test results are
   kept per build, so a wrong guess pins a result to the wrong commit. Proposal: the build
   stamp and the commit in `serverVersion` (for example `0.1.0-20261109-181555+18cbc57`,
   from the publish folder name and `SourceRevisionId` / `InformationalVersion`), and a
   `-dirty` mark when built from a tree with uncommitted changes.

Sorted into S16 (1).

**2026-11-09: scenario test of the angular fix: a shelled part with two fully defined sketches, mirror and Hole Wizard holes, then a two-section A3 drawing**

Build `…-181555` (`18cbc57`, from the registration; `sw_status` shows `0.1.0` only).

1. **S6 held.** `sketch_dimension_add` angular between a flat line and a slope rising 7.5°
   from its end (shared vertex), `textAt` inside the 7.5°, `valueDeg` 7.5: accepted at once,
   checks `"textAt lies in the supplementary angle, so 7.5° is dimensioned, not the 172.5°
   between the rays"`, sketch fully defined without the construction line. The cut gave
   the same volume as before, and later `dimension_set` 7.5 → 10 → 7.5 on that dimension
   rebuilt clean with one body. The other side still works: `textAt` in the obtuse sector
   with `valueDeg` 170 was accepted and measured 170. That sketch now takes 11 calls (16
   with the workaround).
2. **Angular without `textAt` on the same pair of lines, `valueDeg` 10: refused with a hint
   that points the wrong way.** `VERIFY_FAILED: After setting 10°, the geometry measures
   170° (the sketch did not solve to it); the old value was restored and it was removed.
   Hint: Other relations or dimensions may fix this geometry; check sketch_info.` The
   sketch had no relations or dimensions at all. The default text point lies in the ray
   angle (172.5°), so the obtuse one was dimensioned and the value given was the acute one.
   Correctly refused and rolled back; only the hint misleads. Proposal: when `textAt` is
   absent and `valueDeg` is nearer the supplement than the ray angle, either take the
   supplement or say "pass textAt inside the angle you mean". Bears on S6.
3. **S2, met again**, and its hint is wrong: `doc_undo` after `drw_view_section` →
   `SKETCH_STATE: Sketch 'Sketch3' is open; undo would act on the sketch edits. Hint: The
   user is editing it; ask them to exit the sketch first.` Nobody was: the section call
   left the view sketch open (`sw_status` `openSketch`).
4. **`feature_mirror` warns on a correct result**: mirroring a boss whose base face merges
   into a face of the body gave `"The new faces' area is 1.05 x 1 seed copies: instances
   overlap, merge or are clipped."` Volume and 9/9 reflected faces were right; same warning
   in build `…-145700`. Noise that a session has to read past.
5. **Calls (S8/S9, before S8 is built)**: no `sw_help` call at all, the session followed a
   recorded call sequence. Part geometry, material, properties and the design-intent
   changes: 47 calls, 25.8k characters of results (baseline ≈53 and ≈35k plus 23.5k for
   `sw_help`). The drawing with two sections, up to the failed undo: 12 calls, 6.8k.
   Sections: both lines in plain sheet mm, cut where drawn, 1 and 3 hatched faces (S1 holds).

Sorted into S6 (1, 2); S2 (3); S17 (4); S8, S9, S1 (5).

**2026-11-09: moving a part with its drawings, and an assembly with its parts, to new folders by Pack and Go**

Build `bin\0.1.0-20261109-181555`.

1. **`doc_pack` from a document opened with `doc_open readOnly:true` left every copy
   referencing the originals.** Three runs: a drawing whose views all show one part, a
   second drawing of the same part, and an assembly of two parts, each into a new folder,
   no prefix or suffix. Each time the copies were written and the call failed with
   `VERIFY_FAILED: Some copies still reference other files: <drawing> → <original part path>`.
   The error is honest (the hint says the copies exist), but it does not say why, and
   read-only is the likely cause (not tested with a writable open). Workaround that held:
   close everything, remove the originals, reopen the copies. SOLIDWORKS then found each
   reference in the referencing document's folder, no missing-reference warning, so the
   copies work, though the paths stored in them are still the old ones. Proposal: refuse a
   read-only source up front, or reopen it writable for the pack, or name read-only as the
   cause in the error.
2. **`doc_pack includeDrawings:true` on a part whose drawings lie in another folder copied
   no drawing and reported success** (`1 file(s) written`). Pack and Go only looks for
   drawings next to the model, which the description does not say. Proposal: say so in the
   description, and add `noDrawingsFound` (or similar) to the result when the flag was set
   and none was copied.
3. **Missing: renaming a file with its references.** `doc_pack` only adds a prefix or
   suffix, so a part and its drawings cannot be given new names (e.g. a suffix dropped)
   without breaking the references. A rename tool, or `doc_pack` taking new names per file,
   would cover it.
4. **Every `doc_open` of a native part, drawing or assembly warned that system option
   `Double 2` changed** (e.g. `0.000131… → 0.0000787…`, a different value per document),
   telling the session to tell the user. So far it was noted only for STEP imports (S5).
   `Double 2` is `swSTLDeviation` (`SystemPrefIds.StlDeviation`), coupled with the STL
   quality. The values scale with the opened model (in metres: ≈0.13 mm for the largest
   part, ≈0.028 mm for the smallest assembly), which fits SOLIDWORKS deriving the deviation
   from the model size while the STL quality is a preset. `doc_open` does not write it, so
   SOLIDWORKS changes it on its own and the warning is noise on every open, asking the
   session to bother the user about an STL export setting. Proposal: leave the coupled STL
   group out of the after-call comparison unless the call itself wrote it. Bears on S5.
5. **`doc_close` of an assembly warned `SOLIDWORKS also closed: , .`**: the closed
   components' names are blank. Same on closing a drawing (`also closed: .`).

Sorted into S18 (1, 2, 3); S17 (4, 5).

**2026-11-09: scenario test of the angular hint without textAt: the shelled part with two fully defined sketches, holes and design-intent changes, then two drawing sections**

Build `bin\0.1.0-20261109-195750` (`f87a3df`, from the registration and `open_items.md`;
`sw_status` shows `0.1.0` only).

1. **S6, second part, held in a real sketch.** In the slope-cut sketch (closed profile, a
   horizontal line, two verticals, a vertical point relation and one dimension already in
   it), `sketch_dimension_add` angular between the flat line and the slope sharing its end,
   `valueDeg` 7.5, no `textAt`: `VERIFY_FAILED: After setting 7.5°, the lines make 172.5°
   between the rays, so 7.5° went to the angle across the vertex; the dimension was on the
   172.5° between the rays, not the 7.5°; … Hint: To set the 7.5° angle, pass textAt inside
   it, e.g. textAt [60.388, 38.958] (sketch mm).` The point lies on the bisector of the
   acute wedge. The same call with that `textAt` was accepted (`textAt lies in the
   supplementary angle`), the sketch went fully defined, and every later check of the
   part came out as before (cut volume, holes, mass, the angle driven 7.5 → 10 → 7.5 with
   one body). In a bare sketch of two free lines, the earlier repro (`valueDeg` 10, no
   `textAt`) gave the same message and hint, and following the hint set 10° (geometry
   measures 10°). The plain case is unchanged: 170° without `textAt` on a second pair was
   accepted and measured 170°. One extra call over a sketch made with `textAt` from the
   start.
2. **The texts name the acute angle by its current size, which reads like a value when
   another one is asked.** With `valueDeg` 10 the hint says `To set the 7.5° angle, pass
   textAt…`, and the accepted call then checks `"so 7.5° is dimensioned, not the 172.5°
   between the rays"` while the value set and measured is 10°. A session can take 7.5 for
   a value to use. Proposal: "the acute angle (now 7.5°)" or "the angle that is now 7.5°".
   Wording only; the server reported correctly. Bears on S6.
3. **S17, met again**: `feature_mirror` of the two ear bosses still warns `"The new faces'
   area is 1.05 x 1 seed copies: instances overlap, merge or are clipped."` on a correct
   result (volume and 9/9 reflected faces right).
4. **Calls (S8/S9)**: part geometry, material, properties and design intent 51 calls,
   27.4k characters of results, no `sw_help` (the slope sketch 12 calls, one of them the
   deliberate refusal). The bare two-line check 8 calls; the drawing with both sections 8
   calls, 3.7k. Both sections cut where drawn, 1 and 3 hatched faces (S1 holds).

Sorted into S6 (1, 2); S17 (3); S8, S9, S1 (4). The build line: S16. Point 4 of the
`…-181555` entry, rewritten in the same session: S17.

**2026-11-09: scenario test of the drawing-sketch fix: a two-section A3 drawing of a shelled part with 23 dimensions, two hole callouts and notes, with undo tried after each kind of step; short checks of a part, a STEP round trip and an assembly**

Build `bin\0.1.0-20261109-204719` (`44fb220`, from the registration and `open_items.md`;
`sw_status` shows `0.1.0` only).

1. **S2 held.** `sw_status` and `model_info` show no open sketch in a drawing: a new one,
   after a standard view, after each of two `drw_view_section`, and in a saved drawing with
   two sections opened read-only. `doc_rebuild` runs in both (it refused with
   `SKETCH_STATE` before), and `doc_undo` after a section no longer refuses for a sketch.
   In a part a real open sketch is still reported (`openSketch: Sketch1`) and
   `doc_rebuild` still refuses it; after `sketch_finish`, `doc_undo` of a boss extrude
   took it back (−1 617 000 mm³). Both sections cut where drawn, 3 and 1 hatched faces
   (S1 holds).
2. **S19, met again, and worse than refusing: `doc_undo` removed a sheet note while
   reporting that nothing changed.** With a section on record, `drw_note_add` then
   `doc_undo` answered `VERIFY_FAILED: Nothing changed: SOLIDWORKS had nothing to undo, or
   the last step can't be undone. Hint: Check the model with feature_list.`, while
   `drw_info` counted the sheet's notes 65 before and 64 after; the note was gone from the
   sheet. Seen twice: once with a 17-line note, once with a one-word probe note, counted
   before and after. A session that trusts the error goes on without the note. Also as
   S19 says: `doc_undo` after `drw_views_standard` and after a `drw_dimension_add` (no
   section yet) refuses `NOT_OWNED`, and after a section `VERIFY_FAILED` with the section
   kept. The hint names `feature_list`, which says nothing about drawing annotations.
3. **`drw_dimension_add` returned 9 of 23 dimensions without a value check, silently.**
   Every one with a circular edge in it (a line to a hole edge, two hole edges, `vertical`
   or `horizontal`): the result has no `expected` and no "matches the geometry" among the
   checks, and no warning that the value was not compared, while the tool says each value
   is verified or removed. The other 14 (lines, vertices, angles, single edges, both
   callouts) carry the check. Here all 9 values were right by the design; with a wrong
   pick they would have been kept the same way. Bears on S4.
4. **S17, met again.** Every `doc_open` (drawing, part, assembly, STEP import) warned that
   system option `Double 2` changed, each time another value. `doc_close` listed the
   documents it also closed with blank names (`also closed: .` / `, .`).
5. **A document opened `readOnly:true` became dirty without an edit**: an assembly after
   only `asm_interference`, `model_info` and `view_screenshot`; a drawing after
   `doc_rebuild`. `doc_close` then refused with `DIRTY` and needed `discard:true`: one extra
   call each.
6. **Large results read once**: `drw_note_add` echoes the whole note text (1.4k characters
   back for a 1.4k note); `sw_status` repeats ten `recentOps` with their full error texts,
   up to 2.6k characters per call.
7. **Calls (S8/S9)**: the drawing 50 calls, 30.8k characters of results, of which 16 were
   this test's undo, status, rebuild and count probes and the note added again; the drawing itself followed a
   recorded call sequence, no `sw_help`, nothing rebuilt. Whole session 79 calls, 43.9k.
   STEP export and import still give 16 surface bodies and no solid (S5).

Sorted into S2, S1 (1); S19 (2); S20 (3); S17 (4); S21 (5); S22 (6); S8, S9, S5 (7). The
build line: S16.

**2026-11-09: scenario test of the drawing-undo refusal: undo tried in a new drawing before and after a section, and in a part; short checks of a STEP round trip and an assembly**

Build `bin\0.1.0-20261109-215810`; `sw_status` reports `serverVersion`
`0.1.0-sw2023-20261109-215810`, tag `build-20261109-215810` on `6bb5d94`.

1. **S19 held.** `doc_undo` in a drawing refused `NOT_SUPPORTED` before anything was
   undone, both after a plan view and a note (no section yet) and after a section and a
   second note. `drw_info` read back the same views and every note: 2 views, the second
   note still there (sheet notes up by one, not down as in build `…-204719`). The hint
   (undo in SOLIDWORKS with Ctrl+Z, then `drw_info`) is clear and blames no one. In a
   new part, `doc_undo` after a boss extrude still removed it (volume back to 0).
2. **S16, the stamp part held.** `sw_status` names the build without the registration
   being read. The commit is still not in it; it came from the tag.
3. **S17, met again.** Each `doc_open` (a part read-only, a STEP import, an assembly
   read-only) warned that `Double 2` changed, each time another value. `doc_close` of a
   new drawing warned `also closed: .`, of the assembly `also closed: , .`.
4. **S21, met again.** An assembly opened `readOnly:true` was dirty after only
   `asm_interference`; closed with `discard:true`.
5. **S5, met again.** STEP AP214 export then `doc_open`: 16 surface bodies, no solid.
6. **Calls**: 28 for the whole test, 13.2k characters of results, 2 errors (the two
   intended refusals). No `sw_help`.

Sorted into S19 (1); S16 (2); S17 (3); S21 (4); S5 (5); S9 (6).

**2026-11-09: scenario test of the drawing edit tools: list, move, delete and note text in a finished drawing (a plan view and two section views, 21 dimensions, 2 hole callouts, a 17-line sheet note); short checks of undo in a part, a STEP round trip and an assembly**

Build `bin\0.1.0-20261109-230924`; `sw_status` reports `serverVersion`
`0.1.0-sw2023-20261109-230924`, tag `build-20261109-230924` on `1dcb6ed` (code `ddca400`).

1. **S3 held.** `drw_annotation_list` per view gave every dimension and callout with name,
   value and position (13 + 2 callouts, 5, 3). `drw_annotation_edit` moved a dimension and
   the sheet note (positions read back), deleted a dimension (view 25 → 24 annotations, no
   longer listed). `drw_view_edit` move of the parent view by +10 mm in x: both section
   views followed, named in `alsoMoved`, their dimensions and the callouts with them. A
   section view moved off its alignment was refused `VERIFY_FAILED`, put back (bounds
   before the next move confirm it) and the hint said to move along the alignment; along
   it the move held. `drw_view_delete` of a section view removed it with its 5 dimensions
   and label. `doc_undo` in the drawing refused `NOT_SUPPORTED` with the hint naming the
   three edit tools. Saved, exported to PDF: the PDF shows every change.
2. **`drw_annotation_edit` action `text` wrote a literal backslash-n into a note and
   reported `text read back`.** The parameter says "\n starts a new line". Typed as the two
   characters `\` `n`, the text was stored as one long line with `\n` printed in it; the
   check compared it with the input and passed. Sent again with real line breaks it was
   right. `drw_note_add` has the same wording and, from the code, the same handling. Either
   turn a literal `\n` into a line break, or refuse text that holds one, and say "a line
   break" in the description.
3. **`drw_view_edit` move: "no overlaps with other views" while the moved view's label
   landed on another view's annotation.** A section view above its parent lowered 4 mm
   along its alignment: its label ("SECTION X-X") then sat on the letter of the other
   section line's arrow in the parent view. The check covers view bounds only, not labels,
   section-line letters or dimensions. Bears on S14.
4. **`drw_view_delete` of a parent took its section view with it**, against the
   description ("the child views … that stay"). Reported honestly (`removed` lists both, a
   warning says SOLIDWORKS also removed it), but `annotations` counts the named view only
   (14 dimensions, 10 center marks), not the section's 3 dimensions and label that went
   too. The description could say a section or detail view goes with its parent, before a
   caller relies on it staying; nothing brings it back in a drawing (no undo).
5. **Sheet-format notes are listed and edited as if they were the caller's.**
   `drw_annotation_list` for the sheet's notes returned 65, of which 64 belong to the sheet
   format (border zone letters and numbers, title block labels and fields): 9.5k characters
   to find the one note the session made, with nothing marking which is which.
   `drw_annotation_edit` then moved a border zone letter, reported `position read back`, and
   the drawing reported `dirty:false` afterwards (closed without `discard`), so whether the
   move would have been saved is unknown. Suggest a `format:true` flag and a filter, and a
   refusal or a warning for an edit in the format. Bears on S14, S22.
6. **A section view's label is listed with text `" "`** (a single space), kind `note`, in
   both section views: the caller cannot tell it is the view label.
7. **Lesson**: moving a parent view in x also moved the section view placed beside it
   (aligned horizontally) by the same 10 mm in x; `alsoMoved` says so. Plan the parent's
   move with every child in mind.
8. **S22, met again.** A `drw_annotation_edit` move or text change of the 1.4k-character
   note returned the whole text twice (before and after), 3.2k characters per call.
9. **Short checks.** In a new part `doc_undo` after a boss extrude still removed it (volume
   → 0). An assembly opened `readOnly:true`: `asm_interference` 0 at the saved position,
   then `doc_close` refused `DIRTY` (S21, met again). STEP AP214 export reported `solids:
   1`; `doc_open` of it gave 16 surface bodies, no solid (S5, met again). Every `doc_open`
   warned `Double 2` changed, each time another value, and `doc_close` of the drawing and
   the assembly listed `also closed: .` / `, .` (S17, met again).
10. **Calls**: 41 for the whole test, 43.2k characters of results, 3 errors (the two
    intended refusals and the `DIRTY` above). The drawing edits 25 calls; the sheet's note
    list (9.5k) and the three note edits (3.2k each) are 44% of the characters. No
    `sw_help`.

Sorted into S3 (1, 2, 4 to 7); S14 (3); S22 (8); S19, S21, S5, S17 (9); S9 (10).

**2026-11-10: scenario test of the drawing edit tools' follow-ups: a literal backslash-n in a note, deleting a parent view, the sheet format's notes, a section view's label and the cut echo, in a finished drawing (a plan view and two section views, 21 dimensions, 2 hole callouts, a 17-line sheet note); short checks of undo in a part, a STEP round trip and an assembly**

Build `bin\0.1.0-20261109-235702`; `sw_status` reports `serverVersion`
`0.1.0-sw2023-20261109-235702`, tag `build-20261109-235702` on `3926863` (code `79c7b4b`).

1. **S3's five follow-ups held.** (a) `drw_note_add` with `\` `n` typed as two characters
   stored three lines (read back by `drw_annotation_list`, and the PDF shows them);
   `drw_annotation_edit` action `text` the same, two lines. (b) `drw_view_delete` of the
   parent was refused `INVALID_ARGUMENT`, naming both section views, nothing deleted; with
   `withChildren:true` all three went, `removed` lists them, and `annotations` summed every
   view (15 + 5 + 3 = 23 dimensions, 2 labels, 10 center marks); the sheet's notes stayed.
   (c) The sheet's list returned the one note the session made, `formatNotesSkipped: 64`;
   with `format:true` the 64 are marked `format: true`; a move of a border zone letter was
   refused with a hint pointing to `prop_set` for the title block. (d) A section view's
   label is `kind: view_label`, and a move of it read back. (e) A move of the 1.4k note
   echoed `NOTES… (1405 characters)` in `before` and `after`, 371 characters for the call.
2. **`drw_note_add` echoes its input, not what was stored.** With `\n` typed as two
   characters the result's `text` held the backslash and the n (shown escaped in the JSON),
   next to `text read back`, while the note held real line breaks. A caller reading the
   result would think the backslash went in. `drw_annotation_edit`'s `after` shows the
   read-back text; `drw_note_add` could do the same (and cut it as in edits, S22).
3. **A view label's `text` is a placeholder**, `"label of 'Section View X-X'"`, not the
   label's own text (`SECTION X-X` on the sheet). Enough to tell which view it belongs to;
   the label's wording cannot be read.
4. **S14, met again, for an annotation move.** `drw_annotation_edit` moved a section view's
   label 4.3 mm down, `position read back`, no warning; on the PDF the label's first letters
   sit on the arrow letter of the other section line in the parent view. Moving a label is
   new in this build, so it is the easiest way to land one on another view's annotation.
5. **`drw_info` still counts the sheet format's notes.** It reported `notes: 65` for the
   sheet (66 after one note was added) while `drw_annotation_list` reported 1 (2) with 64
   skipped. The two tools disagree on what a sheet note is.
6. **Short checks.** In a new part `doc_undo` after a boss extrude removed it (volume →
   0). STEP AP214 export reported `solids: 1`; `doc_open` of it gave 16 surface bodies, no
   solid (S5, met again). An assembly opened `readOnly:true`: `asm_interference` 0 at the
   saved position, then `doc_close` refused `DIRTY` (S21, met again). Every `doc_open`
   warned `Double 2` changed, each time another value; `doc_close` of the drawing and of
   the assembly listed `also closed: .` and `, .` (S17, met again).
7. **Calls**: 33 for the whole test, 27.1k characters of results, 3 errors (the two
   intended refusals and the `DIRTY` above). The drawing 17 calls; the one `format:true`
   list is 10.5k, 39% of the characters. No `sw_help`.

Sorted into S3 (1, 2, 3, 5); S22 (2, 7); S14 (4); S5, S21, S17 (6); S9 (7).

**2026-11-10: scenario test of the drawing follow-ups (text read back by `drw_note_add`, a view label's words, the sheet's note count in `drw_info`) in a finished drawing (a plan view and two section views, 23 dimensions, 2 hole callouts, a 17-line sheet note); short checks of undo in a part, a STEP round trip and an assembly**

Build `bin\0.1.0-20261110-010708`; `sw_status` reports `serverVersion`
`0.1.0-sw2023-20261110-010708`, tag `build-20261110-010708` on `7e99e8d` (code `c5df767`).

1. **S3's three follow-ups held.** (f) `drw_note_add` with `\` `n` typed as two characters
   returned `"text":"PROBE F\nLINE 2"`, a real line break in the JSON, not the escaped
   backslash of the last build; a 134-character note (two lines) came back as its first 60
   characters and `… (134 characters)`, the count of the stored text (the typed `\n` counted
   once). `drw_annotation_list` and the PDF show both notes on two lines. (g) The two view
   labels list as `SECTION A-A` and `SECTION B-B`. (h) `drw_info` gives the sheet `notes: 1`
   (3 after the two probes), the same as `drw_annotation_list` (1, 3; `formatNotesSkipped:
   64`).
2. **`drw_info` counts a view's label as a note.** Each section view reports `notes: 1`,
   while `drw_annotation_list` for that view with `kind: note` returns 0; the 1 is its
   `view_label`. The sheet-level count now agrees with the list, but the per-view counts
   still differ from the list's kinds. The labels could be counted apart or left out, as
   the template's notes were.
3. **S14, met again, for a new note.** `drw_note_add` at a point 120 mm from the sheet's
   right edge, a first line about 180 mm long at 2.5 mm text height: `position read back`,
   no warning. In the PDF the line runs past the page edge and its last words are cut off.
   The result has the position but not the note's extent, so a caller can't see the
   overrun without exporting the PDF.
4. **Short checks.** In a new part `doc_undo` after a boss extrude removed it (volume →
   0). STEP AP214 export reported `solids: 1`; `doc_open` of it gave 16 surface bodies, no
   solid (S5, met again). An assembly opened `readOnly:true`: `asm_interference` 0 at the
   saved position, then `doc_close` refused `DIRTY` (S21, met again). Every `doc_open`
   warned `Double 2` changed, each time another value; `doc_close` of the drawing and of
   the assembly listed `also closed: .` and `, .` (S17, met again).
5. **Calls**: 28 for the whole test, 16.0k characters of results, 1 error (the `DIRTY`
   above). The drawing took 12 calls; the two full sheet lists (1.6k and 2.0k, mostly the
   1.4k note in full) and the two `drw_info` calls (1.6k each) are 42% of the characters.
   No `sw_help`.

Sorted into S3 (1, 2); S14 (3); S5, S21, S17 (4); S9 (5).

**2026-11-10: scenario test of build 014952 (a view's label counted apart in drw_info)**

Build `bin\0.1.0-20261110-014952`; `sw_status` reports `serverVersion`
`0.1.0-sw2023-20261110-014952`, tag `build-20261110-014952` on `a0d55c5` (code `59a15f4`).

1. **S3's follow-up (i) held.** On a copy of a finished drawing (a plan view, two section
   views cut from it), `drw_info` gives each section view `notes: 0, viewLabels: 1`; the plan
   view and the sheet carry no `viewLabels` field. `drw_annotation_list` agrees: `kind:
   view_label` 2 (`SECTION A-A`, `SECTION B-B`), `kind: note` 1 (the sheet's own note). After
   `drw_note_add` into one section view, that view reads `dimensions: 5, notes: 1,
   viewLabels: 1`, the same as its list (5 dimensions, 1 `view_label`, 1 `note`). Then
   `drw_view_delete` of the plan with `withChildren` removed all three views and summed
   `dimensions: 23, notes: 1, centerMarks: 10, viewLabels: 2`, each matching the counts
   read before. Reported success throughout, and correct.
2. **S22, met again.** The sheet's `drw_annotation_list` with `kind: note` returned the
   one sheet note's 1.4k text in full (1.6k characters for one annotation).
3. **Short checks.** In a new part `doc_undo` after a boss extrude removed it (volume →
   0). STEP AP214 export reported `solids: 1`; `doc_open` of it gave 16 surface bodies, no
   solid (S5, met again). An assembly opened `readOnly:true`: `asm_interference` 0 at the
   saved position, then `doc_close` refused `DIRTY` (S21, met again). Every `doc_open`
   warned `Double 2` changed, each time another value; `doc_close` of the drawing and of
   the assembly listed `also closed: .` and `, .` (S17, met again).
4. **Calls**: 28 for the whole test, 16.5k characters of results, 1 error (the `DIRTY`
   above). The drawing took 11 calls. Each `drw_info` is 1.6k for three views, the model's
   full path repeated in every view. No `sw_help`.

Sorted into S3, closed (1); S22 (2, 4); S19, S5, S21, S17 (3); S9 (4).

**2026-11-10: scenario test of build 024431 (dimensions to circular edges checked)**

Build `bin\0.1.0-20261110-024431`; `sw_status` reports `serverVersion`
`0.1.0-sw2023-20261110-024431`, tag `build-20261110-024431` on `f07c42e` (code `8c88427`).

1. **S20 held.** On a copy of a finished drawing, the nine plan-view dimensions that came
   back unchecked in build `…-204719` were deleted and added again with the same calls
   (`horizontal` and `vertical`, a line to a hole edge or two hole edges). All nine now
   carry `expected` equal to `value` and a check naming how the circle was measured
   (`value 100 mm matches the geometry ('b' to its centre)`, `('a' to its centre, 'b' to
   its centre)`). Values right by the design; the exported PDF shows them where asked.
2. **A single circle with `linear` warns, as designed, but the warning reads garbled and
   the value could be checked.** SOLIDWORKS made it a diameter (Ø4.5 in the PDF); the result
   has `kind: linear`, no `expected`, and the warning "the expected linear between the
   circle alone is not computed here". The circle's diameter is known, so this one could be
   compared like `diameter`. Reported success, value right.
3. **An edge-on circle (not yet run by the live tests).** In a section view a hole's edge
   is seen edge-on as a line. `vertical` from a vertex to it: `expected 2`, `('b' to its
   centre)`, right. `horizontal` with the same two entities: SOLIDWORKS made 2 mm (the
   vertical distance, it seems) and the tool refused `VERIFY_FAILED` against the expected
   57 to the centre and removed it: the right outcome. The hint ("pass textAtMm next to the
   quantity … or use kind horizontal / vertical") was already followed by the call and does
   not say that SOLIDWORKS could not make that direction to an edge-on circle (S17).
   A near or far arc condition was not tried: no tool sets one.
4. **`drw_annotation_edit` delete moved other dimensions, unreported.** Three horizontal
   dimensions were stacked below the view (text at y 109, 101, 93). After the one at 109
   was deleted, the `before` of the next two deletes gave both at y 109: SOLIDWORKS had
   closed up the stack. The delete result says only the count went down by one and the
   name is no longer listed. Here they were deleted too, so no harm; in a drawing that
   keeps them, the layout changes without a word. Bears on S3.
5. **Short checks.** In a new part `doc_undo` after a boss extrude removed it (volume →
   0). STEP AP214 export reported `solids: 1`; `doc_open` of it gave 16 surface bodies, no
   solid (S5, met again). An assembly opened `readOnly:true` was `dirty: true` after only
   `asm_interference` (0 at the saved position); closed with `discard:true` up front
   (S21, met again). Every `doc_open` warned `Double 2` changed, each time another value;
   `doc_close` of the drawing and of the assembly listed `also closed: .` and `, .`
   (S17, met again).
6. **Calls**: 42 for the whole test, 21.2k characters of results, 1 error (the
   `VERIFY_FAILED` in 3). The drawing took 27: nine deletes and nine adds, one at a time,
   ~290 and ~590 characters each. No `sw_help`.

Sorted into S20, held, stays Waiting (1, 3); S20 follow-ups (a) and (b) (2, 3); S24, new
(4); S19, S5, S21, S17 (5); S9, S8 (6).

**2026-11-10: scenario test of build 034022 (S20 follow-ups: linear on one circle, edge-on hint)**

Build `bin\0.1.0-20261110-034022`; `sw_status` reports `serverVersion`
`0.1.0-sw2023-20261110-034022`, tag `build-20261110-034022` on `0ac1b7a` (code `8b0fbbd`).

1. **S20 follow-up (a) held.** On a copy of a finished drawing, `drw_dimension_add` `linear`
   on a single hole edge seen face-on: `kind: diameter`, `expected` equal to `value`, checks
   "SOLIDWORKS made a diameter dimension of the circle for kind linear" and "value … matches
   the geometry". The PDF shows it as a diameter, as asked.
2. **S20 follow-up (b) held.** In a section view, `horizontal` from a vertex to a hole edge
   seen edge-on: refused `VERIFY_FAILED` (SOLIDWORKS made 2 mm, the vertical distance) and
   removed, hint "SOLIDWORKS did not make a horizontal dimension to the centre of edge E2,
   a circle seen edge-on in this view. Dimension to a vertex or a straight edge instead, or
   in a view where the circle is seen face-on." Right and actionable. `vertical` with the
   same two entities is still checked (`expected 2`, `('b' to its centre)`), and a
   `horizontal` from a straight edge to a face-on hole edge still carries `expected` and
   `('b' to its centre)`. Not run: the hint for a mismatch with no edge-on circle (no case
   found that SOLIDWORKS gets wrong), and a near or far arc condition (no tool sets one).
3. **`linear` on a single edge-on circle: the warning now reads clearly, but SOLIDWORKS
   draws it as a diameter.** The result has `kind: linear`, no `expected`, and the warning
   "no expected linear value is computed for a circle seen edge-on alone in this view".
   The value is the circle's diameter, and the PDF prints it with a Ø prefix: SOLIDWORKS
   made a linear diameter dimension of the edge-on hole. The diameter is known, so it
   could be compared as in 1, and `kind` could say what the sheet shows. Reported success,
   value right. Small; bears on S20.
4. **A dimension laid on another accepted without a word.** A `horizontal` given
   `textAtMm` on the row of an existing dimension from the same edge: its dimension line
   lies on the other's, the two texts side by side, `textAtMm` echoed, no warning. Placed
   so by the call; the result does not show the clash. Bears on S14.
5. **Short checks.** In a new part `doc_undo` after a boss extrude removed it (volume → 0).
   STEP AP214 export reported `solids: 1`; `doc_open` of it gave 16 surface bodies, no
   solid (S5, met again). An assembly opened `readOnly:true` was `dirty: true` after only
   `asm_interference` (0 at the saved position) (S21, met again). Every `doc_open` warned
   `Double 2` changed; `doc_close` of the drawing and of the assembly listed `also closed:
   .` and `, .` (S17, met again).
6. **Calls**: 25 for the whole test, 11.6k characters of results, 1 error (the intended
   `VERIFY_FAILED` in 2). The drawing took 10. No `sw_help`.

Sorted into S20, held, follow-up (c) new (1, 2, 3); S14 (4); S5, S21, S17, S19 (5); S9 (6).

**2026-11-10: scenario test of build 064352 (S20 follow-up c: linear on one circle seen edge-on)**

Build `bin\0.1.0-20261110-064352`; `sw_status` reports `serverVersion`
`0.1.0-sw2023-20261110-064352`, tag `build-20261110-064352` on `b00311b` (code `23bd0d7`).

1. **S20 follow-up (c) held.** On a copy of a finished drawing, in a section view where a
   hole's edge is seen edge-on (drawn as a horizontal segment): `linear` on that edge
   alone came back `kind: linear`, `expected` equal to `value` (the hole's diameter),
   checks "SOLIDWORKS made a linear dimension with Ø across the circle, seen edge-on" and
   "value … matches the geometry", no warning. `horizontal` on the same edge: the same,
   `kind: horizontal`, checked. In a second section view, rotated so the same kind of
   edge is drawn as a vertical segment, `vertical` on it alone was checked too (the
   diameter, check with Ø). So the projected share works in both sheet directions. The
   PDF prints all three as Ø with the diameter.
2. **Follow-ups (a) and (b) still hold.** `linear` on a hole edge seen face-on: `kind:
   diameter`, checked. In the section, `horizontal` from a vertex to the edge-on hole:
   `VERIFY_FAILED` (2 mm made), removed, with the edge-on hint; `vertical` with the same
   two entities checked (`('b' to its centre)`).
3. **`vertical` on a single edge-on circle drawn horizontally: the hint is generic.**
   `FEATURE_FAILED: SOLIDWORKS created no vertical dimension on edge E1 …`, hint "Check
   that the entities can carry this kind of dimension (two parallel lines or two points
   for a distance, a circle for radial/diameter)". The edge is a circle, so the hint reads
   as if it should have worked. The server knows the circle is seen edge-on and in which
   sheet direction it is drawn; the hint could say so and point to `linear` or the other
   direction. Nothing made, failure reported honestly. Small; bears on S20.
4. **Dimension text outside the drawing frame accepted without a word.** A `textAtMm` at
   y 292 on an A3 sheet (297 high) put the text over the border's zone strip; the result
   echoed `textAtMm`, no warning. Placed so by the call. Bears on S14.
5. **Lesson: pick a hole's edge on the circle, not at its centre.** A point at a hole's
   centre resolved to its edge with "no edge exactly at …; used the nearest one, 2.25 mm
   away" (the radius), and `strict: true` refused it `ENTITY_NOT_FOUND`. Right, since the
   centre is not on the edge; a session that thinks in hole centres should expect it. The
   warning could say the point is the centre of the circle it chose.
6. **Short checks.** In a new part `doc_undo` after a boss extrude removed it (volume →
   0). STEP AP214 export reported `solids: 1`; `doc_open` of it gave 16 surface bodies, no
   solid (S5, met again). An assembly opened `readOnly:true` was `dirty: true` after only
   `asm_interference` (0 at the saved position) (S21, met again). Every `doc_open` warned
   `Double 2` changed; `doc_close` of the drawing and of the assembly listed `also closed:
   .` and `, .` (S17, met again).
7. **Calls**: 28 for the whole test, 13.2k characters of results, 3 errors (the intended
   `VERIFY_FAILED` in 2, the `FEATURE_FAILED` probe in 3, the centre pick in 5). The
   drawing took 13, of them 8 dimension adds at ~110–600 characters each and one
   `drw_info` (1.6k) to read the second section's orientation. No `sw_help`.

Sorted into S20, held, follow-up (d) new (1, 2, 3); S14 (4); S25 new (5); S19, S5, S21, S17 (6); S9 (7).

**2026-11-10: scenario test of build 091645 (build identity, three noise fixes, read-only close)**

Build `bin\0.1.0-20261110-091645`, `serverVersion` `0.1.0-sw2023-20261110-091645+76edd54`.

1. **S16 held.** `sw_status` gave `serverVersion` `0.1.0-sw2023-20261110-091645+76edd54`
   from the first call; the commit equals the one tag `build-20261110-091645` points at,
   no `.dirty`. The session no longer needs the registration or git to name its build.
2. **S17 held, all three.** (a) On a copy of a finished part, an ear feature's mirror was
   deleted and made again with `feature_mirror` about the front plane: volume +7183.229,
   9/9 faces reflected, the area ratio (1.052) only as a check line ("it meets the body
   differently from the seed"), no warning. (b) No `doc_open` warned `Double 2`: an
   assembly and a drawing opened with nothing active, a ~230 mm part and a STEP import
   opened while a 10 mm part was active. (c) `doc_close` of an assembly listed `also
   closed: <part>, <part>.` and of a drawing `also closed: <part>.`, names filled.
3. **S21 held.** An assembly opened `readOnly:true`, then `asm_interference`,
   `model_info` and `view_screenshot` (dirty after): `doc_close` with no flags closed it,
   "opened read-only, so its unsaved changes were discarded", `discardedChanges: true`.
   A drawing opened read-only, then `doc_rebuild`: the same. A part opened for editing and
   changed still got `DIRTY` from `doc_close` with no flags, as it should. File dates of
   the read-only documents unchanged on disk.
4. **`feature_delete` with `deleteChildren` warned once per absorbed sketch of a child.**
   Deleting a mirror feature with two hole features under it: `removed` listed the
   mirror, the two holes and their four sketches, each with a `why` ("absorbed by
   <hole>"), and `warnings` repeated each sketch, "SOLIDWORKS also removed 'SketchN'
   (absorbed by <hole>), which was not planned." Four warnings on a delete that did what
   was asked: a child's absorbed sketches go with the child in SOLIDWORKS whatever
   `deleteAbsorbed` says. The `why` already says it; the warning reads as if something
   went wrong. Same kind as S17.
5. **A drawing's referenced part is listed `foreign`.** After `doc_open` of a drawing
   (read-only), `doc_list` showed the part it references as a separate document, `access:
   foreign`, though the user never opened it; `doc_close` of the drawing then closed it
   too (`also closed`). Right in SOLIDWORKS terms, but `foreign` reads as "the user's
   document", which the `doc_close` description says is never closed. Small; a session
   reading `doc_list` should know a reference loaded by a drawing or assembly shows up so.
6. **Short checks.** In a new part `doc_undo` after a boss extrude removed it (volume →
   0). STEP AP214 export reported `solids: 1`; `doc_open` of it gave 16 surface bodies, no
   solid (S5, met again). Assembly interference 0 at the saved position.
7. **Calls**: 30 for the whole test, 16.8k characters of results, 2 errors (the intended
   `DIRTY` in 3, and one call sent without its arguments). The largest results were
   `feature_list` (2.1k) to find the mirror and `feature_mirror` (1.9k, nine new faces).
   No `sw_help`.

Sorted into S16, held, closed (1); S17, held, closed (2); S21, held, closed (3); S26 new (4);
S27 new (5); S19, S5 (6); S9 (7). Not filed (6): interference 0, as expected.

**2026-11-10: scenario test of build 115800 (`sketch_constrain`)**

Build `bin\0.1.0-20261110-115800`, `serverVersion` `0.1.0-sw2023-20261110-115800+4f4699c`.

1. **S8 held.** A thin-walled tray part was built again from the recorded call sequence of
   an earlier build, with each sketch's relations and dimensions sent as one
   `sketch_constrain` call. A six-line profile with a centreline (horizontal, vertical, two
   coincident with the origin, two symmetric, four dimensions): 10 steps in one call, every
   check as the single tools give it, `relationsAfter` 13, `constrained: fully`, 1.2k
   characters (before: 10 calls, 4.7k). A five-line cut profile with a slope rising 7.5°
   from the end of a flat line (two relations, a `vertical` between the origin and a point
   `{at}` on a segment end, five dimensions, the angle with `textAt` in the supplementary
   sector): 8 steps in one call, the angle accepted with the S6 check line, `fully`, 1.2k
   (before: 8 calls, 3.3k, without the deliberate refusal). Volumes at every step equal
   the earlier builds' to the last digit, and the design-intent changes (angle, wall,
   length, width) rebuilt clean with one body. The part's geometry and design-intent steps
   took 33 calls and 21.1k characters against 49 and 26.9k for the same sequence in build
   `…-195750` (baseline `…-163234`: ≈53, ≈35k).
2. **`material_set` from this server's library failed, and SOLIDWORKS corrupted the
   library while doing it.** `material_set {name:"PETG", database:"solidworks-mcp"}` gave
   `VERIFY_FAILED` ("the material of 'Default' reads '(none)'"), where earlier builds applied
   it. During that call (inside its 0.42 s) the `.sldmat` was rewritten: SOLIDWORKS' own
   header (`<?xml version="1.0"?>` and an opening `mstns:materials` element with its four
   namespaces) was put in front of the server's UTF-16 file, BOM and second declaration
   included. Afterwards `material_list` only warned "Could not parse … Unexpected XML
   declaration … Line 3" and found no PETG; `material_add {…, overwrite:true}` failed
   `INTERNAL: XmlException` instead of saying the library is unreadable and what to do.
   With the file moved aside, `material_add` wrote a new library (both checks passed) and
   the next `material_set` failed and corrupted it in the same way, so it can be repeated.
   `material_set` only calls `SetMaterialPropertyName2`, so the write is SOLIDWORKS'. The
   material code has not changed since the interop commit, so the cause is probably in how
   this SOLIDWORKS session loads a custom library (the SOLIDWORKS process was restarted
   since the last build that passed). Not proven. The `VERIFY_FAILED` was right; nothing
   reported `ok` wrongly. What is missing is a clear error in `material_add` and
   `material_set` when a library does not parse, and some guard against SOLIDWORKS
   rewriting a library the server wrote (or at least a way to recover from it). The
   library was left as the last `material_add` wrote it, and the part without a material.
   **After the owner restarted SOLIDWORKS** (same build, server process unchanged), the
   saved part reopened, `material_set` with the same arguments on that clean library
   passed (PETG, 0.221 kg, density matches) and the library was not touched (same size and
   date). So the rewrite came from the state of the earlier SOLIDWORKS session, not from
   the build. How that session got there is not known. What remains for the server: a
   library SOLIDWORKS corrupts makes `material_add` fail `INTERNAL`, and `material_set`
   gives a hint about the name, not about a library that no longer parses.
3. **A custom property linked to a dimension resolved in metres.** `prop_set
   {name:"Wall", value:"\"D1@Wall\""}` on a 3 mm shell read back `resolved:
   "0,0030000000000000"` (also in `prop_list`); earlier builds gave `"3,00"`. The part was
   made with `doc_new` (MMGS). Seen in the same SOLIDWORKS session as point 2. After the
   restart the same saved part read back `"3,00"` in `prop_list`: the session's state
   again, not the build.
4. **Short checks.** Two sections on a 1:2 plan of the part: the centreline one had one
   hatched face, the one through the ear holes had three, as before. STEP AP214 export
   `solids: 1`; `doc_open` of it gave 16 surface bodies, no solid (S5, met again).
   Interference 0 at the saved position in an assembly opened read-only, closed without
   flags (S21 still holds).
5. **Calls**: 56 for the whole test, 33.3k characters, 3 errors (the two `material_set`
   failures and the `material_add` on the corrupted library). Seven calls went on point 2,
   and four more for the check after the restart.
   No `sw_help`.

Sorted into S8, held, closed (1, 5); S28 new (2); S5 (4). Not filed (3): the SOLIDWORKS
session's state, gone after the restart; (4) S21 still holds.

**2026-11-10: scenario test of build 134233 (S28: `material_add` into `Custom Materials`)**

Build `bin\0.1.0-20261110-134233`, `serverVersion` `0.1.0-sw2023-20261110-134233+943e3e9`
(= tag `build-20261110-134233`). Same SOLIDWORKS process as the fork's live tests of the
build; one other server process was attached (`otherServerPids`).

1. **S28 held.** On a copy of a thin-walled tray part, with
   `Custom Materials.sldmat` holding one material SOLIDWORKS wrote (a plastic with seven
   properties) and the old `solidworks-mcp` library holding PETG:
   (a) `material_add {name:"PETG", 1270, 2 GPa, 0.38}` with no `database` went into
   `Custom Materials`, `backup` named, and the backup was the old file byte for byte; all
   three checks passed. A second write kept that backup unchanged.
   (b) `material_set {name:"PETG"}` was `ENTITY_AMBIGUOUS` (in `Custom Materials` and
   `solidworks-mcp`), hint "Pass 'database'"; with `database:"Custom Materials"` it passed,
   0.221420661 kg, density matches. The library was not touched by SOLIDWORKS (same hash
   and time after the call).
   (c) `material_add` of the existing material's name in lower case with `overwrite:true`:
   `NOT_OWNED`, left alone. `PETG` again without `overwrite`: `INVALID_ARGUMENT` with the
   hint to pass it; with it, `replaced: true`, other material unchanged. `PETG` with
   `overwrite:true` into the old `solidworks-mcp` library: replaced, no backup (its own).
   (d) A copy of the library SOLIDWORKS corrupted in the test of build `…-115800`, put in
   the custom material folder under another name: `material_list` warns with the parser's
   line and leaves it out of `databases`; `material_add` into it, `material_set` from it,
   and `material_set` of a name found nowhere all `IO_ERROR`, naming the file, "Line 3,
   position 4", that SOLIDWORKS can rewrite a library it has loaded, and to move it aside or
   restore it. The file was not written (same hash). The rewrite during `material_set` was
   not met in this SOLIDWORKS session either, so that branch is still untested.
2. **The library keeps tabs and CRLF, not its bytes.** After the first `material_add`, the
   declaration read `encoding="utf-16"` (was `UTF-16`) and every empty element of the
   material the server did not write gained a space before `/>`
   (`<EX … value="0.20E+10" />`). Values and order unchanged, SOLIDWORKS reads it, and
   the check "other materials read back unchanged" is true by value. Only cosmetic, but a
   diff of the user's library shows every line of their own materials changed.
   Writing the same material twice gives the same bytes.
3. **A name typo becomes a library error while any library does not parse.**
   `material_set` of an unknown name with an unreadable library present gives only the
   `IO_ERROR` about that library; the closest names from the libraries that parse (the
   usual miss) are not listed. Right that it can't say "not found" for sure; the closest
   names would still help.
4. **Lesson: PETG now sits in two libraries**, so every `material_set {name:"PETG"}`
   needs `database` until the old `solidworks-mcp` library is retired.
5. **Short checks.** A 10 mm block extruded in a new part, `doc_undo` removed it (volume →
   0). STEP AP214 export `solids: 1`; `doc_open` of it gave 16 surface bodies, no solid
   (S5, met again). Interference 0 at the saved position in an assembly opened read-only,
   closed without flags. Two sections on a 1:2 plan of the part: the centreline one had one
   hatched face, the one through the ear holes three.
6. **Calls**: 34 for the whole test, 16.2k characters, 6 errors (all deliberate: the
   ambiguous name, `NOT_OWNED`, the missing `overwrite`, three `IO_ERROR`). 14 calls on S28.
   No `sw_help`.

Sorted into S28, held, closed (1); its follow-ups fixed in `9ab2fbe` (2, 3); point 4
done on the test machine (the old library moved aside), recorded under S28; S5 (5); S9
(6).

**2026-11-10: scenario test of build 144220 (S28's follow-ups)**

Build `bin\0.1.0-20261110-144220`, `serverVersion` `0.1.0-sw2023-20261110-144220+9fd26ce`
(= tag `build-20261110-144220`). One other server process was attached (`otherServerPids`).

1. **S28's follow-ups held.** On a copy of a thin-walled tray part, with
   `Custom Materials.sldmat` holding a material SOLIDWORKS wrote and the server's PETG, and
   the old `solidworks-mcp` library moved aside:
   (a) `material_set {name:"PETG"}` with no `database` passed (only one library has it
   now), 0.221420661 kg; the library's hash and time unchanged after the call.
   (b) `material_add` of a new material (1240 kg/m³, 3.5 GPa, 0.36, yield 55 MPa) into
   `Custom Materials`: a diff of the library before and after (UTF-16 decoded) shows only
   the 11 added lines; the BOM, the declaration's `UTF-16`, the user's empty elements
   (`"/>"` with no space), CRLF and the last line end are byte for byte as before. The
   backup kept from the earlier test was not touched. All three checks passed.
   (c) With a library SOLIDWORKS had corrupted put in the custom material folder,
   `material_set` of a typo (`PETGG`) is `IO_ERROR` that now starts with the closest names
   from the libraries that parse (`PETG`, `PET`, …) and then names the bad library, its
   line and what to do. `material_set` of a name found in a library that parses passed,
   with the parse warning, and SOLIDWORKS did not rewrite the library (same bytes after).
   The bad library was not written (same hash). The rewrite during `material_set` was not
   met, so that branch is still untested.
2. **`drw_view_section`: `modelBoxMm` of a section is the whole model's box, not what the
   view shows.** A section across a tray where the cut shows a shorter profile than the
   model's full height (cut through the side ears, looking along +X): `boundsMm`
   horizontal 72.68–107.32, `modelBoxMm` 67.24–101.38, the full 68.28 mm model extent at
   1:2, so it reaches 5.4 mm outside the view's own outline on the cut-away side. The PDF
   draws the section from 78.6 to 101.35: the box's one edge is right, the other is
   11.4 sheet mm off. The section's checks all passed (one view, three hatched faces).
   A caller that places dimension text or another view from `modelBoxMm` (as the
   description of `drw_views_standard` suggests for plain views) lands beside the section.
   Bears on S14 (what a view's frame and extents are on the sheet). Either the cut
   geometry's box, or a word in the description that a section keeps the model's box.
3. **Short checks.** A 20 mm block extruded 10 in a new part, `doc_undo` removed it
   (volume → 0). STEP AP214 export `solids: 1`; `doc_open` of it gave 16 surface bodies, no
   solid (S5, met again). Interference 0 at the saved position in an assembly opened
   read-only, closed without flags. Two sections on a 1:2 plan of the part: the
   centreline one one hatched face, the one through the ear holes three.
4. **Calls**: 28 for the whole test, 13.3k characters, 1 error (deliberate: the typo
   beside a bad library). 5 calls on S28. No `sw_help`.

Sorted into S28, its follow-ups held (1); S14, met again, a section's `modelBoxMm` (2); S5
(3); S9 (4).

**2026-11-11: scenario test of build 140208 (S29, S14, S22, S25, S26, S20 d, S6)**

Build `bin\0.1.0-20261111-140208`, `serverVersion` `0.1.0-sw2023-20261111-140208+8ea77a4`
(= tag `build-20261111-140208`).

1. **S29 held; `model_mass` and `material_set` still read a stale material name.** A 20 ×
   20 block, `config_table` rows A, B, C (`D1` 10/20/30) with `$MATERIAL` `AISI 1020` in A
   only, `Default` active: rows A 0.0316 kg, B 0.008, C 0.012. Then `material_set
   {name:"6061 Alloy", configuration:"C"}` with `Default` active. Each configuration
   activated and measured: A 7900 kg/m³ 0.0316, B 1000 0.008, C 2700 0.0324, `Default` 1000
   0.004; the table read back `Default` null, A `AISI 1020`, B null, C `6061 Alloy`. Right.
   But `model_mass` in `Default` gave `"material":"AISI 1020"` beside density 1000, and a
   following `material_set {name:"ABS"}` (no `configuration`, `Default` active) reported
   `"previous":"AISI 1020"`, both reported `ok`. `model_mass` reads
   `GetMaterialPropertyName2("")`; the table reads by the configuration's name and gets none.
   Likely the row's material that reached `Default` (S29's cause) and was taken back by name
   still answers to `""`; not probed further, and `material_set`'s read of `previous` not
   looked up in the code. That `material_set` changed `Default`
   only (A, B, C kept theirs): the branch S29 had not looked into held on this part.
2. **S6 held; one wording left.** Two lines at a shared vertex, the slope at 7.5°,
   `sketch_dimension_add angular` 10° without `textAt`: refused `VERIFY_FAILED`, hint "To
   set the angle that is now 7.500423°, pass textAt inside it, e.g. textAt [62.581, 0.825]".
   With that `textAt` accepted, 10° measured. The accepted call's check reads "the dimension
   is on the angle that is now 7.500423°, not on the one between the rays, now 172.499577°",
   while after the call they are 10° and 170°: in a result, "was" fits.
3. **S26 held; `dryRun` disagrees.** On a copy of a thin-walled tray part, `feature_delete`
   of a mirror with `deleteChildren`: the mirror, its two Hole Wizard children and their four
   sketches (`absorbed by <hole>`), no warning. The same call with `dryRun:true` just before
   listed those four sketches under `keptAbsorbed`, then the real call removed them. A
   `dryRun` that says kept what will go.
4. **S14's section point held.** A section through a tray's side holes (looking along +X,
   1:2): `modelBoxMm` horizontal 78.624–101.376, the PDF's 78.6–101.35 (was 67.24–101.38),
   both in `drw_info` of a saved drawing and in a new `drw_view_section` result; the
   centreline section's box is the full height, as it should be. Met again (S14): two
   `diameter` dimensions on the same hole edge, no `textAtMm`, both placed at the same sheet
   point, the second one a duplicate; no warning for either.
5. **S22 held.** `sw_status` after a failed call: 1.26k characters for ten `recentOps`, the
   failure as `"error":"VERIFY_FAILED"` only. A sheet's note list with a 1405-character
   note: 232 characters, `"NOTES… (1405 characters)"`. `drw_info` with three views 1.44k
   (was 1.6k), the full path in the first view only. Left: `drw_views_standard` and
   `drw_view_section` results still carry the full path, which `drw_info` cut.
6. **S25 held.** `drw_dimension_add diameter` picked at a 4.5 mm hole's centre: "… is the
   centre of a circular edge (radius 2.25 mm), not a point on it; used the circle centred
   there". Lesson: a first pick 4.5 mm off the centre (on the circle's far side, mistaken for
   it) got the old warning, "used the nearest one, 2.25 mm away", rightly, but 2.25 is also
   the radius and read as the centre case; an `edge_list` call found the real centre. The
   old warning naming the circle's centre when the edge is a circle would have saved it.
7. **S20 (d) held.** In a section view, `vertical` on a hole edge seen edge-on and drawn
   horizontally: `FEATURE_FAILED`, hint "a circle seen edge-on in this view, drawn as a
   horizontal segment of its diameter, so it has no vertical extent. Use kind linear or
   horizontal …". (c) held again: `linear` on the same edge, `expected` 4.5 with the Ø check.
8. **Short checks.** A 20 mm block extruded 10, `doc_undo` removed it (volume → 0). STEP
   AP214 export `solids: 1`; `doc_open` of it gave 16 surface bodies, no solid (S5, met
   again). Interference 0 at the saved position in an assembly opened read-only. Two new
   sections on a 1:2 plan: the centreline one one hatched face, the one through the side
   holes three.
9. **Calls**: 60 for the whole test, 25.2k characters, 2 errors (both deliberate: S6's
   refusal and S20 d's). One `edge_list` spent on the wrong pick of point 6. No `sw_help`.

Sorted into S30 new, S9 (1, 9). Held: S29 (1); S6, one wording left (2); S26, follow-up (a)
(3); S14's section point, and met again (4); S22, follow-up (a) (5); S25, follow-up (a)
(6); S20 d (7). S5 and S19 met again (8).

**2026-11-11: a caller's manual written against the tool reference: tools missing for a design of several parts**

No build was run. Read from `docs/tools.md`, `ROADMAP.md` and the source on `sw2023`
(the tree of build `20261111-140208`), while writing the note S9 asks for: how a
session plans a part, a design of several part files, and a change to an existing
model. Every point is a missing tool or an untested path, none a failure seen.

1. **Missing: a document's equations linked to a text file.** `equation_set`,
   `equation_list` and `equation_delete` act on one document, and nothing in the source
   reaches `IEquationMgr.FilePath` or `LinkToFile`. A design of several part files that
   share key sizes (a wheel diameter three parts fit to) has no way to hold one number
   once: each part gets its own global variable of the same name, a change is one
   `equation_set` per part, and a change the user makes by hand in one part does not
   reach the others. The other ways to link files are short of it too: `asm_part_new`
   with a face is one extrude off that face (T9.22 partly, T9.23 not built), and
   `part_derive` `insert` carries solids, surfaces and material, not sketches or
   planes. Proposed: link, unlink and read a document's external equation file, the
   file's variables listed by `equation_list` with their source. General: fit for a PR.
2. **`model_review` against a rules file (T20.8, partly built).** The rules a caller now
   checks by reading `feature_list`: a feature left with its default name; a fillet or
   chamfer that is not after the last boss, cut or hole; a sketch placed on a face or
   edge of a later feature; a dimension holding a literal where a global variable of
   that meaning exists; no global variable at all. As a server check they cost almost
   no tokens and give the same answer each time. The first of points 2 to 4 to build.
3. **Explain a model in one call (T20.7, not built).** Reading a part to change it
   takes `model_info`, `feature_list`, `dimension_list` and `equation_list`, three to
   five listings of raw rows. One call returning each feature with the dimensions that
   drive it, the sketch relations, and the fragile references (a sketch on a face a
   fillet made, an under-defined sketch) is what an edit and a text index of a model
   both need.
4. **Session export as a replayable recipe (T3.15, not built).** A part's successful
   calls as text would give a SOLIDWORKS part a diffable source. The heaviest of the
   three; an idea for now.
5. **`model_compare` against an earlier revision of the same file, from the source,
   not run.** `other` as a file is opened read-only with `OpenDoc6`. A revision copied
   out of version control keeps its file name, and SOLIDWORKS does not open a second
   document of that name: the call ends in `IoError`, whose hint says to compare by
   handle, which cannot help when the two are one name. The caller has to write the
   copy under another name. For an assembly the copy opens, but its components resolve
   to the documents of those names already in memory, so two revisions of an assembly
   compare the same parts and only the top level differs; nothing in the result says
   so. Proposed: the description names both, or the tool copies `other` to a temporary
   name itself and warns when an assembly's components came from memory.
6. **Tools a manual leans on that no entry here has met.** `equation_set`,
   `feature_rename`, `model_review`, `model_compare`, `asm_component_list` and
   `asm_mate_list` on an assembly the user built by hand, `asm_part_new`, `asm_replace`,
   and `doc_activate` with `allowEdit`. The scenario test covers a part, a STEP round
   trip, a two-part assembly and a drawing. Proposed: a scenario item that opens an
   existing assembly, reads its components and mates, and changes one dimension; and one
   that sets a global variable, renames a feature and reads `model_review`.

Sorted into S33 new (1); S34 new (2, 3, 4); S35 new (5); S36 new (6). The manual itself:
S9.

**2026-11-11: a machined part from scratch by a caller's manual: global variables, equations, renames, `model_review`**

Build `bin\0.1.0-20261111-140208` (`8ea77a4`). A plate with a cylindrical boss, a bore
through it, a blind counterbore from the boss top on an offset plane, four clearance holes
(one Hole Wizard hole and a 2 × 2 linear pattern) and four corner fillets; every key size
a global variable. 83 calls, 32.4k characters of results, no error, no `sw_help`. Bears on
the previous entry's point 6 (tools no entry had met): `equation_set`, `feature_rename` and
`model_review` met here, all held.

1. **`equation_set` held on 2023.** Ten global variables created (`PlateLength = 120mm`
   …); thirteen dimensions linked to them, among them a dimension whose feature had been
   renamed to a name with spaces (`D1@Base plate sketch = "PlateLength"`), an offset
   plane's offset (`"PlateThickness" + "BossHeight"`), a linear pattern's two spacings,
   and a Hole Wizard placement sketch's two dimensions (`"HolePitchX" / 2`). Each result
   read the value back and `driven: true`. All ten globals then changed to a second set
   and the volume compared with a hand figure: 173487.816 mm³ against 173487.8, one body,
   `model_review` clean; set back, 108553.103 mm³ as before. Reported `ok` and right.
2. **No batch form: 43 of 83 calls were `equation_set`.** One `lhs` per call: 10 to
   create the globals, 13 to link dimensions (two of them the placement sketch of point
   4), 20 to change the ten globals and set them
   back. Each call rebuilds. Proposed: `equations:[{lhs, expression}]` with one rebuild,
   all or nothing and verified per row, as `dimension_set {values}` and
   `sketch_constrain {steps}` already are. Wasteful pattern; no item covers it.
3. **`equation_set`'s result carries no volume or body count**, unlike `dimension_set`'s.
   `dimension_set` refuses an equation-driven dimension, so in a model whose key sizes
   are global variables every size change goes through `equation_set`, and S7's usage
   line (read `bodies` after each `dimension_set`) cannot be followed from the result: a
   `model_mass` (or `model_review`) after the change was needed. A global change can split
   a body as a dimension change can. Proposed: the same `volumeDeltaMm3` and `bodies` in
   the result. Bears on S7.
4. **`feature_hole` leaves its placement sketch under-defined and does not say so.** The
   result names the hole's own sketch dimensions (`Hole Dia.@Sketch5`, `Hole Depth@…`) but
   not the placement sketch (`Sketch6`) or its status. The only sign was `model_review`:
   `{"severity":"info","kind":"sketch_under_defined","where":"Sketch6"}`; a pattern of
   that hole then rests on a point that can move. Workaround, 5 calls: `sketch_edit`,
   one `sketch_constrain` (horizontal and vertical from the origin, `fully`),
   `sketch_finish`, two `equation_set`. Proposed: `feature_hole` returns the placement
   sketch's name and constrained status, and an option to dimension each point from the
   origin; perhaps `model_review` ranks an under-defined sketch as a warning, not info.
5. **`feature_rename` held**, on a feature and on a sketch: `previous` and the renamed
   dimensions came back (`D1@Base plate`, `D1@Base plate sketch`). Every feature tool's
   `name` does the same in the creating call, so `feature_rename` is needed only for a
   sketch or after the fact.
6. **`model_review` held**: 459 characters with a missing material (warning) and the
   under-defined sketch of point 4 (info); 177 characters with nothing found, `20
   feature(s), 6 sketch(es)`, `geometry checked`.
7. **Small**: `sketch_add` of a centre rectangle returns six segments, `sides` names four;
   the two construction diagonals (`Line5`, `Line6`, needed for a midpoint relation to
   the origin) are not named as such, and were guessed. `material_list {filter:"6061"}`
   returned 4 rows in 1268 characters, about two thirds of it the list of databases,
   repeated on every call.

Sorted into S37 new (2, 3); S38 new (4); S39 new (7); S36, held (1, 5, 6). S7 (3); S9,
the call count.

**2026-11-11: two printed parts of ~25 and ~10 features built from sketches, and their assembly**

Build `0.1.0-sw2023-20261110-064352`. About 330 calls over two parts and an assembly.

1. `feature_extrude` cut, blind, whose far end leaves the body (a hole through a plate, a
   pocket that opens through a slanted underside): `VERIFY_FAILED: ... no floor face at 12 mm
   along [-1, 0, 0]`, rolled back, though SOLIDWORKS made the right cut. `through_all` was no
   option, the cut would have gone on through other walls. Workaround: `keepOnFailure:true`,
   then the volume read from the next feature's result; the `name` given is not applied on
   that path (the feature stays `Cut-Extrude2`), one `feature_rename` more. Met twice. No
   open item covers it. Asked: a blind cut that breaks out passes on its volume, or an
   `upToFace` / `through next` end.
2. `feature_pattern_linear` with `direction2`: the second direction ran toward +z whether
   `direction2` was `-z` or `+z`, reported `ok` with two warnings (`4/6 instance faces`,
   `2 of 6 instance faces were not found`) and a volume change of one instance for a
   2 x 2 pattern. The instances in the wrong place cut air, so nothing failed. Direction 1
   is flipped when SOLIDWORKS runs it backwards; direction 2 is not. A mirror made from
   that pattern then cut two holes where none belonged. Workaround: a pattern in one
   direction, then `feature_mirror`. Reported success: yes, wrongly. No open item.
3. `feature_pattern_linear` with `directionRef`: `direction:"-y"` was refused (`not parallel
   to edge`), its hint says to give the sign as `"+"/"-"`, and `"+"` is then refused (`'+' is
   not an axis`). Leaving `direction` out worked. The hint names a value the tool does not
   take.
4. `sketch_dimension_add` angular between two lines that meet at a vertex, `textAt` inside
   the wedge between the rays, 50 asked where the rays stood 130 apart: the solver flipped
   one line to the mirrored solution, the result said `value reads back 50°, geometry
   measures 50°`, and only the `changed` list showed a line now running the other way. The
   sketch then went `fully` defined in the wrong shape. Bears on S6. Workaround: delete the
   line, redraw it, dimension the angle the rays really make (130) first, the distances
   after. Asked: a warning when a dimension flips a segment's direction or moves an end
   point further than the value's own change explains.
5. `sketch_relation_add` `merge` of a free line's end onto a point held by relations moved
   the free line whole, so a second merge pulled the shape back into the flipped solution
   of point 4. Right in SOLIDWORKS terms; for the next session: redraw at the exact
   coordinates of the held points, do not merge onto them.
6. `sketch_offset`: the offset has no dimension a caller can name (`D5@<sketch>` not found
   after four dimensions), so it cannot be driven by an equation; and a sketch that reads
   `constrained: fully` while open is listed `sketch_under_defined` by `model_review` once
   it holds an offset. Met in both parts. No open item.
7. `feature_chamfer` `equal`, on a concave edge and on a circular edge: `'Chamfer1' was
   created but has no faces`, then the tool fell back to distance-distance by itself and
   held. Twice in two tries: the equal type may never work on this version.
8. `sketch_add` draws without relations (a closed polyline of axis-parallel lines has
   none), so each sketch took 2 relation calls and 3 to 6 dimension calls; of the ~330
   calls about 150 were `sketch_relation_add` and `sketch_dimension_add`. S8 met again:
   relations and dimensions in the `sketch_add` call, or horizontal / vertical inferred
   for lines drawn so, would have halved the job.
9. Relations on several entities in one call (`vertical` on three lines, `equal` on three
   circles, points aligned with `horizontal` / `vertical`) all worked and are worth using;
   a polygon's side is picked by a point off its midpoint, since the midpoint lies on the
   construction circle too (`ENTITY_AMBIGUOUS`, rightly).
10. `doc_open` of a part: `SOLIDWORKS system options changed during this call and are not
    back to the user's values: Double 2 was 0.000131..., now 0.0000920...`. Bears on S17 if
    that is among the noise it lists; otherwise new.
11. Results of `feature_extrude`, `feature_mirror` and `feature_fillet` list up to twelve
    new faces each, 2 to 4k characters, read for one id or none. S22 met again: a
    `faces:false`, or ids only.
12. SOLIDWORKS was restarted between two turns; the document the user had saved reopened
    with `access: owned` and every feature there. A sketch open at the time of the save
    came back closed with its segments kept.

Sorted into S40 new (1); S41 new (2, 3); S42 new (4, 5); S43 new (6); S44 new (7); S45 new
(11). S8, Closed, met on a build before its fix (8), cause in S46. S17, Closed, met on a
build before its fix (10). Not filed (9, 12): held as documented.

**2026-11-11: a release left unregistered in a second project that uses the server**

Build `0.1.0-sw2023-20261110-064352` (the one a second project still runs); latest
release `0.1.0-sw2023-20261111-140208`. Found while reading a session's call count, not
by a call.

1. The release steps in `CLAUDE.md`, step 4, register the new exe "(scope local, in the
   owner's project)", one project. The server is registered at local scope in two of the
   owner's projects, each holding its own exe path in `~/.claude.json`. Builds `…-064352`
   and before were registered in both; the five after it (`…-091645` to `…-140208`) only
   in the project where the scenario test runs. A session in the other project then ran a
   job of two parts and an assembly on `…-064352`, without `sketch_constrain` (build
   `…-115800`), and spent ~150 of ~330 calls on `sketch_relation_add` and
   `sketch_dimension_add` one each. `sw_status` reported the old build rightly; nothing
   compared it with the latest release. Bears on S15 (registration by hand at local
   scope) and S16 (the build seen from inside a session). Proposed: step 4 lists every
   project that registers the server and re-registers each, or reads them from
   `~/.claude.json` (`projects.*.mcpServers.solidworks-mcp.command`) and names any left on
   an older build in the question to the owner.

Sorted into S46 new (1).

**2026-11-12: scenario test of the modelling items (a shelled tray, a machined part of global variables, probes in throwaway parts)**

Build `0.1.0-sw2023-20261112-091908` (`serverVersion` `…-091908+276d378`). 128 calls, 69.9k
characters, 2 errors, both refusals the test asked for.

1. Held: S37, S42, S41, S45, S40, S38, S43, S18, S31, S44, S39, S27, S35, S30 and S6's
   wording. In order: ten global variables in one `equation_set`, thirteen dimension links
   in one more, each row read back, `bodies: 1` in each result, the ten changed and set back
   in one call each with the volume back exact; a machined part of ten globals took 39
   calls and 26.3k characters against 83 and 32.4k on build `20261111-140208`. No "turned" /
   "moved" warning in nine fully defined sketches; a 130° wedge given 50° with `textAt`
   inside it warns with both angles, the line that turned and a `textAt` in the other
   angle. A 2 x 2 pattern toward `-x` and `-z` lands all four holes, "direction flipped",
   no instance-face warning. `newFaces` id and surface only (a boss's result 0.75k), in
   full with `faceDetail:true`. A blind cut 15 deep in a 10 mm block passes on its volume
   with the no-floor line and takes its `name`. `feature_hole` names each placement sketch
   `under` with a warning; after `sketch_constrain` and two equations `model_review` is
   clean. `sketch_offset` names `D3@<sketch>` = 5, stays `fully`, an equation of 8 gives
   the 116 x 76 loop, the sketch not in `model_review`. `doc_pack` of an assembly open
   read-only refused before writing; a part with no drawing beside it `noDrawingsFound`.
   `feature_delete` `deleteChildren`: dry run and delete list the same seven items.
   `feature_chamfer` `equal` on a bore's circular edge: no warning, volume as computed. A
   centre rectangle's `diagonals`; `material_list {filter:"6061"}` 0.65k, one database.
   `doc_open` of a drawing read-only: its model in `doc_list` with `loadedBy`.
   `model_compare` against a file whose name is open: refused, both paths named. Rows A to C,
   a material in A and C: `model_mass` in `Default` names none, with the warning; then
   `material_set` in `Default` reads 7900 kg/m³ and `model_mass` names it. The accepted
   angle's check reads "the angle that was 7.5°, … then 172.5°" (S6).
2. `feature_extrude` cut with `name`, no floor (S40): the check line names the depth
   dimension by the feature's name before the rename, "no floor at 15 mm: … (D1@Cut-Extrude1
   reads 15 mm)", while `dimensions` in the same result gives `D1@<name>`. A caller who
   takes the name from the check gets one that no longer exists. Reported success, rightly;
   wording.
3. `material_set` with the configuration whose material SOLIDWORKS names but does not
   apply (S30): the call applies it (`densityKgM3` 7900, "matches the database") and still
   carries the warning "… its mass has 1000 kg/m³ … the material is not applied, so it is
   reported as none", written as of now. It is the reason `previous` is absent; in a result
   whose material is applied it reads as if the call failed. "was not applied" / "the
   previous one is reported as none" would fit.
4. `feature_hole` with several points (S38): one warning per hole, the same 220-character
   sentence with the feature and sketch names changed. Six holes: 1.3k of the result's 3.6k,
   four holes 0.9k. One warning naming the sketches, then the way out once, would say the
   same. Wasteful, not wrong.
5. `equation_set` with `equations` (S37): the largest results of the session, 3.9k for
   thirteen dimension links and 3.1k for ten globals changed, each row giving the equation,
   the previous equation (or the driven dimension) and two checks. Few calls now, but these
   two kinds of call are a quarter of the part's characters. A short row form (lhs, value,
   previous value), the full one by a flag as `faceDetail` does for faces, would cut it.
   Not wrong.

Sorted into S48 new (2 to 5). Held: S37, S42, S41, S45, S40, S38, S43, S18, S31, S44, S39,
S27, S35, S30 and S6's wording (1).

**2026-11-12: scenario test of the drawing and assembly items (a hand-mated two-part assembly, a drawing of a shelled tray at 1:2, a STEP round trip, a two-part assembly's interference)**

Build `bin\0.1.0-20261112-091908` (`serverVersion` `0.1.0-sw2023-20261112-091908+276d378`).
42 calls, 21.4k characters, no errors.

1. `drw_info` and `drw_sheet_setup` (S14): on an ISO A3 sheet at scale 1:2, `drawableMm`
   reads [40, 20, 820, 574] and `titleBlockMm` [460, 20, 820, 130.5], twice the right
   [20, 10, 410, 287] and [230, 10, 410, 65.25] (the sheet is 420 × 297). A new drawing
   at 1:1 reads them right; `drw_sheet_setup {scale:"1:2"}` on it returns the doubled pair
   at once, so the factor is the sheet scale. Every check built on them is then wrong and
   reported success: a note at x 18 warns of crossing the border, but against x 40 (a note
   at x 30 would be warned wrongly); a note at [300, 40], on the real title block, gets
   "clear of the border, the title block and the other annotations"; a dimension with
   `textAtMm` [150, 292], over the zone strip and outside the border at 287, gets the same;
   a section view whose `boundsMm` reaches y 289.01 gets "inside the border". The live
   tests that hold these values are likely on a 1:1 sheet; a test on a 1:2 sheet would
   fail now.
2. Held: `drw_info` `axes` on all three views (a top view: right +X, up −Z, out +Y);
   `drw_note_add` `extentMm` and `drw_dimension_add` `textBoxMm`; a second `diameter` on
   the same hole edge without `textAtMm` warned "overlaps dimension '…' (the same value: a
   duplicate?)" with the first one's name (S14). `drw_annotation_edit` delete of the first
   of three stacked dimensions: `othersMoved` names the three SOLIDWORKS closed up, before
   and after, with the warning; other deletes "stayed where they were" (S24). The views of
   `drw_views_standard` and of two new sections name the model's file only, the path once
   at the top; a pick one diameter off a hole's centre warns "used the nearest one, 2.25 mm
   away: a circular edge of radius 2.25 mm centred at […]" (S32). `drw_dimensions_auto`'s
   description says it needs cleaning and points to `drw_dimension_add` (S13). Sections
   through a centreline (1 hatched face) and through two holes (3) as before. An assembly
   mated by hand (S36): `asm_component_list` 2 components, the first fixed, the second
   `under` with 2 mates; `asm_mate_list` concentric and coincident, `inError: 0`;
   `model_mass` volume 127 402.659 mm³ as computed; a part's length 60 → 80 through the
   assembly, rebuild, mates still without error, 133 685.844 mm³ as computed.
3. `dimension_set` on an assembly with a component's dimension
   (`D1@Boss-Extrude1@<component>-1`): the change is right, but the result names it
   `D1@Boss-Extrude1`, without the component, and carries no volume change, which the
   description promises and a part's result gives. With two components holding a
   `D1@Boss-Extrude1` the row would not say which changed. Reported success, rightly.
4. `dimension_set` through an assembly the server opened changed a part that `doc_list`
   lists as `foreign` (`loadedBy` the assembly), leaving it dirty; closing the assembly
   with `discard` closed and discarded it too ("SOLIDWORKS also closed"), and the part's
   file was not touched. Whether a referenced part counts as the assembly's for rule 5 is
   not said anywhere; the result does not mention the other document either. Not wrong as
   such; worth a word in the result ("also changes <part>, not saved").
5. STEP AP214 export of a shelled solid and `doc_open` of it: 16 surface bodies, as before
   (S5). Interference of a two-part assembly at its saved position: 0, as before.

Sorted into S47 new (1); S49 new (3, 4). Held: S14 but for its frame, S24, S32, S13 and
S36's assembly item (2). S5 met again (5).

**2026-11-12: reading a two-part assembly made by an earlier session, and moving it to a new folder**

Build `0.1.0-sw2023-20261112-091908+276d378`, SOLIDWORKS 2023 (revision 31.3.0).

1. `asm_mate_list` gave three coincident mates, each entity `{"component": ..., "kind":
   "plane"}` with no name, face id or point. Two of the three had been made on planar
   faces picked by `at`, one on two Right Planes: all six read the same, so which plane
   or face a mate takes cannot be told. `feature_info` on a mate gives its type and
   parents only. Workaround: none in the server; the earlier session's own `asm_mate_add`
   inputs were read instead. Reported success. Bears on S36 (`asm_mate_list` on an
   assembly built by hand). Proposed: per entity, a reference plane's name, or for a face
   its id and a point on it, as `face_list` gives.
2. `sw_connect {launch:true}` warned "SOLIDWORKS revision 31.3.0 is untested (tested: 33.x
   = 2025). Please report problems." This build is made and tested on 2023 (31.x); the
   warning has the tested revision the wrong way round. Same root as M0's revision check
   expecting `33.` (S2, S17).
3. S21 held: an assembly opened `readOnly:true` was dirty right after opening (its parts
   resolved from a new folder), and `doc_close` closed it without `discard`,
   `discardedChanges: true`, "SOLIDWORKS also closed" naming both parts.
4. Learned: an assembly and its parts moved together into a new folder while SOLIDWORKS
   was closed open with no load warning, the parts found beside the assembly; one
   `doc_open` for edit and `doc_save` in place stores the new paths.
5. Later in the same session, ~35 min after the last call: `doc_list`, `sw_status` and
   `sw_connect` all `NOT_CONNECTED: SOLIDWORKS is running (pid 19144) but can't be
   reached over COM`, the SOLIDWORKS this server had launched itself, not as
   administrator. `sw_status` listed `otherServerPids: [17116]`: a second server
   process, from another session started meanwhile on the same machine. Whether the
   second server took the COM attachment, or SOLIDWORKS stopped answering (its process
   at ~29 MB), the hint does not tell; it names privileges only. Proposed: when another
   server process is listed, the hint says it may hold SOLIDWORKS.

Sorted into S62 new (1); S60 new (2, 5). Held: S21 (3). Not filed (4): a lesson.

**2026-11-12: six printed and stand-in parts from sketches, a three-part subassembly redone in its own frame, and a ten-component assembly with a driven angle mate**

Build `0.1.0-sw2023-20261112-091908+276d378`, SOLIDWORKS 2023 (revision 31.3.0). Written
by the next session from the first one's transcript: the first ran out of its limit
before writing.

1. `asm_mate_add` `distance` between a component's plane and the assembly's parallel
   plane put the component on the opposite side, twice: a profile inserted at X +75 with
   `distanceMm: 75` landed at X -75, a side plate inserted at Z +85.2 landed at Z -85.2.
   Each reported success, `"planes 75 mm apart"`. Workaround: `feature_delete` of the
   mate, `asm_component_move` back, the mate again with `flip: true`; then every
   distance mate's side read from the result's `originMm`. Reported success. No item
   covers it. Proposed: a check that the component stayed on the side it was inserted
   (or a signed distance), or at least the side in the `verified` line.
2. `ref_plane` has no plane on a face: `kind: offset` with `offsetMm: 0` is refused
   ("needs offsetMm (non-zero ...)"), `kind: angle` with `angleDeg: 0` is refused
   ("between 0 and 180 (exclusive)"), and a sketch line as the axis of an angled plane is
   refused ("'axis' resolved to sketch segment Line7, but this parameter needs edge or
   axis"). So a named plane on a planar face, for mates to take in place of the face, could
   not be made; the mates stayed on faces. Missing tool or option. No item covers it.
3. `ref_plane` (and so `ref_axis`) in an assembly: `WRONG_DOC_TYPE: This tool needs a
   part, but '...' is a assembly`. An assembly-level axis for a pivot could not be made;
   the pivot was mated to a component's hole instead. Missing. Bears on S36.
4. `sketch_constrain` with 24 steps (horizontals, verticals, linear dimensions on a
   16-segment closed profile) passed the 50 s limit: `TIMEOUT: ... SOLIDWORKS is still
   executing it`. It completed at ~66 s, all steps applied. Workaround: waited, did not
   retry. Bears on S8 (one call for many steps): a batch this size needs the limit
   raised, or the result's time.
5. `sketch_constrain` `equal` on two lines of a rectangle: `VERIFY_FAILED: ... SOLIDWORKS
   ignored the relation 'equal' ... no relation was added`, steps after it not run. The
   relation was in fact added: the next call's second side dimension was refused as
   over-defining ("SOLIDWORKS made it a driven reference dimension"), and the sketch
   finished fully defined with one 56 dimension. Reported failure while it succeeded. No
   item covers it.
6. Learned: `sketch_add` merges segment ends given at the same point exactly, but a
   line end typed to 4 decimals at an arc's computed end (3 µm off) stays open; a
   `coincident` between `at` picks on each merged them ("points merged (9 → 8 sketch
   points)"). A `coincident` of two `at` picks at the same already-merged point is refused
   ("needs 2 different entities"), which is right but reads like a fault.
7. Held: `equation_set` with an `int()` expression driving a circular pattern's count
   (`int((Hi - Lo) / 10) + 1`) gave count 3 and read back. `equation_set` on an
   assembly's angle mate dimension (`D1@Angle1`) drove the mate; three values of the
   global variable each solved, with `asm_interference` 0 at each. `material_set` found
   PETG in `Custom Materials`. `equation_delete` removed an unused global.

Sorted into S50 new (1); S59 new (2, 3); S55 new (4); S56 new (5, 6). Held (7).

**2026-11-12: STEP parts brought toward an existing assembly, then stopped**

Build `0.1.0-sw2023-20261112-091908`, SOLIDWORKS revision 31.3.0 (`sw_connect`
warned "untested (tested: 33.x = 2025)").

1. `asm_insert` refuses a STEP: "'path' must be a .sldprt or .sldasm file, not
   '.step'". SOLIDWORKS inserts one by 3D Interconnect, a component linked to the STEP
   that follows it when the file changes, and an assembly made by hand held five such.
   Missing option; no item covers it. Not needed by the job in the end.
2. `doc_open` of a single-solid STEP written by build123d imported it as an
   **assembly** with one virtual component (`SOLID-1`, a path to a `SOLID.sldprt` never
   written), and reported `"solidBodies":0,"surfaceBodies":0`. `model_mass` on that
   assembly read 234 829 mm3, a solid, so S5 (surfaces only) did not show here, but the
   body counts in the import result read zero for an assembly import: reported as
   success with a count that is wrong. Bears on S5's "check `solidBodies` after
   `doc_open`" usage line: for an assembly import that check reads 0 on a good solid.
3. The same import left an empty part `Part2` open (`model_info`: 4 features, no
   bodies, `access: owned`), not named in `doc_open`'s result. `doc_close` of another,
   read-only assembly then closed it with that assembly's references ("SOLIDWORKS also
   closed: Part2, ..."), and a later `doc_close {doc:"D1"}` gave `DOC_CLOSED`. Stray
   document from the import; S27-like, no item covers the import case.

Sorted into S61 new (1 to 3), and a line in S5 (2).

**2026-11-12: a helical screw part rebuilt from a script, mated into an assembly**

Build `0.1.0-sw2023-20261112-091908`, SOLIDWORKS revision 31.3.0.

1. `feature_helix` on a circle sketched on the top plane (sketch x = model +X),
   `startAngleDeg` 0: the helix started at `[0,0,15]`, model +Z, not on the sketch's
   +x. The result's `startMm` showed it, so this was caught; the description does not
   say where the angle is measured from. `dimension_set` of the start angle to 90 then
   moved it (a sweep with its profile on the plane through +X ran), but nothing reads
   the start point back after such a change: `feature_info` on the helix gives only its
   dimensions, and `model_measure` refuses a point by `at` ("'at' works for face, edge,
   vertex and sketch_point"). The hand was confirmed only after the sweep, by two
   `face_list {near}` probes on the swept face. Proposed: the description says the
   angle's zero, and `feature_info` on a helix returns `startMm` as the create does.
2. `feature_helix` and `feature_info` list the revolutions dimension as
   `"D5@...","value":5527.777778,"unit":"mm"` for 5.527778 turns: a count reported in
   mm and scaled by 1000. Reported as success. S-items on units do not name it.
3. `feature_sweep` (merged into an existing body, the profile partly buried in it)
   warned "The sweep's start face is 109.52 mm², but the profile sketch encloses
   155.295 mm² (SOLIDWORKS may have used only some of its contours)". The sweep was
   right: the 45.8 mm² missing was the part of the start face inside the existing body.
   A false alarm on a merged sweep; worth comparing only for an unmerged one.
4. `model.box` in every feature, `equation_set` and component result is a loose bound
   over B-spline faces: ±30.63 for a body trimmed to Ø60, and Y -16.3 to 216.3 where
   the real lowest and highest faces were -4 and 215 (`face_list {extreme}`). After a
   change of global variables the box looked like a failed trim; the volume, matching
   the reference to 0.003%, was the check that held. Proposed: the box tight
   (`GetPartBox` with the tight option, or bodies' `GetExtremePoint`), or flagged
   approximate.
5. `sketch_constrain` coincident of a polygon's centre with the origin, on a face
   sketch at 179 mm off the origin: "SOLIDWORKS ignored the relation ... no relation
   was added". `sketch_add`'s polygon had already brought a coincident relation with it
   (`sketch_info`: coincident 1). The error's hint names the case; one call more.
6. What held: `sketch_constrain` (ten calls, each sketch fully defined in one),
   `equation_set` with 15 dimension equations in one call, its `volumeMm3` and `bodies`
   reading a three-variable change and its undo (S7's usage line met with no extra
   `model_mass`), `feature_chamfer` with a query `{curve:'line', extreme:'+y'}`
   `expect` 6, `ref_axis` two planes, `asm_mate_add` axis-to-axis and plane-to-plane,
   `asm_interference` with an overlap of 17.904 mm³ that matched a hand figure exactly.

Sorted into S63 new (1, 2); S64 new (3); S52 new (4); S56 (5). Held (6).

**2026-11-12: a second helical part rebuilt from a script, mated on the first**

Build `0.1.0-sw2023-20261112-091908`, SOLIDWORKS revision 31.3.0.

1. **`equation_set` refused every equation in one SOLIDWORKS session**, reported as a
   syntax fault: `FEATURE_FAILED: SOLIDWORKS rejected the equation "ScrewD" = 60mm. Hint:
   Check the syntax ...`, from `EquationMgr.Add2 < 0`. It failed alike for a global
   variable, for a bare `60`, for a dimension equation (`D1@<extrude> = 199.5mm`), on a
   part with a body, after `doc_save` to a file, after `doc_close` and `doc_open`, and on
   a new empty part made by `doc_new` for the test. Nine calls in all. The same build had
   set 4 calls of equations earlier the same day in the same session (PID unchanged);
   before the failure the session had opened one part read-only and closed it, and run
   some hours. No dialog (`sw_status`: `uiBlocked:false`). After SOLIDWORKS was exited
   and started again (new PID), the same 21 equations went in one call, and a five-variable
   change and its undo ran. Workaround: the geometry built with plain values, the
   equations set after the restart; cost the restart and ~12 calls. The hint sends the
   caller to the syntax, where a plain `"X" = 60mm` is not the cause. Proposed: when
   `Add2` refuses an equation of the form `"Name" = <number><unit>`, the error says the
   syntax is valid and SOLIDWORKS refused it, and suggests a restart; or a probe on a
   scratch equation tells the two apart. No item covers it.
2. **`sw_connect` after a restart the owner thought was done** returned
   `processId 22664`, the PID before, with no word that it was the same process; only
   comparing it with `sw_status` showed SOLIDWORKS had not been exited. Proposed:
   `sw_connect` says whether it attached to the process it last saw or a new one. Bears on
   S16 (telling what a session runs).
3. `sketch_add` of one hexagon (`polygon`, 6 sides) on a planar face reported
   `"regions":2` for a single closed contour (`segments 6`); on a reference plane the
   same call reported `regions 1`. The cut that followed took the hexagon only (volume
   change exactly the hexagon's area times the depth). Count looks like it includes the
   face's own boundary; reported as success, harmless here, misleading when a caller
   checks regions before a feature.
4. What held: `feature_helix` `height_pitch`, start 90°, `startMm [15,0,0]` on +X and the
   end point read back at the expected 120° past it, right-hand; `feature_sweep` of a
   ten-turn flight merged into one body with the profile 1 mm off the helix's start;
   `face_list {near, withinMm}` probes confirming the swept face's phase at a cut plane;
   `equation_set` with 21 rows in one call; `asm_mate_add` axis-to-axis and two
   plane-to-plane between two floating parts; `asm_interference` reading only a known
   overlap.

Sorted into S58 new (1); S60 (2); S64 (3). Held (4).

**2026-11-12: a part of extrudes, chamfers and reference planes, one sketch of two splines with driven points**

Build `0.1.0-sw2023-20261112-091908`.

1. `sketch_constrain` with 31 steps (15 relations, symmetric pairs among them, and 16
   dimensions from the origin to spline through-points) ran 83 s and returned `TIMEOUT`
   at 50 s; `sw_status` then showed it `completed (after the caller gave up)`,
   `succeeded: true`. The earlier calls of 9 to 14 steps took ~15 s, so ~1.5 to 2.7 s a
   step, rising with the sketch's size. No item covers a batch tool's time limit. A caller
   cannot tell beforehand that a batch will pass the limit: proposed, either a limit that
   scales with the step count, or the description saying the rough cost per step.
2. `sketch_constrain` `coincident` of `{name:"origin"}` with `{at:[0,0]}`, where an arc's
   centre and a centerline's start sit at the same point: it took one of them ("point on
   the entity"), and a step naming `{at:[0,-44.2], type:"sketch_point"}` for the arc failed
   `ENTITY_NOT_FOUND`, since an arc's mid is not a sketch point. The sketch came out fully
   defined (the two points had merged when drawn), so no harm; a caller cannot name an
   arc's centre otherwise.
3. What held: `equation_set` with `sin ( 60deg )` in an expression; `feature_chamfer`
   equal distance on three concave edges (arc and two lines) adding material;
   `ref_plane` offset with a negative offset; `sketch_add` of a polyline and two splines
   meeting end to end as one closed contour.
4. `feature_extrude` blind cut (`cut:true`, `depthMm:13`, `direction:"normal"`) from a
   plane inside the body whose end lies outside the body (the cut runs out of a sloped
   face before its depth): `VERIFY_FAILED` "no floor face at 13 mm along [0, 1, 0]
   (planar faces at 0, 0 mm)", rolled back. The cut was right; with `keepOnFailure:true`
   it stayed, its volume as figured. The floor check assumes a blind cut ends inside
   material; proposed, accept a cut whose end cap lies wholly outside the body when the
   volume fell. Then `feature_extrude` with `sketch` naming the consumed sketch made a
   second feature from it (a shared sketch, a 45° draft cut), verified, which the
   description does not say is allowed.

Sorted into S55 (1); S65 new (2); S64 (4). Held (3).

**2026-11-12: two parts mated into a subassembly; a limit angle mate in a second configuration of the top assembly**
Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `asm_component_set` has no "solve as flexible" for a subassembly component: a
   subassembly's own free motion (a part turning about an axis inside it) cannot be
   opened up in the assembly above from the server. Not done; left to the owner by hand.
   Missing option, no open item seen covering it.
2. After `feature_suppress_set` of an angle mate in the active configuration and
   `asm_mate_add` of a limit angle mate (min 30, max 50) on the same two planes,
   `asm_component_list` still gives the subassembly component `constrained: "fully"`
   (`mates: 0`, its mates being on its child), and `model_review` reports no floating
   component. A limit mate leaves one degree of freedom, so "fully" may be wrong, or may
   be what SOLIDWORKS itself says of a limit mate; not settled in the session (the
   owner was to drag it). Worth a live test: a component held by a limit mate only on
   its last degree of freedom, its constrained status read against the tree's (-).
3. What held: `asm_mate_add` of a limit angle mate, verified "angle 40°, within the
   limits 30..50°" and the limits read back; `feature_rename` of it reported its one
   dimension with the limits as a tolerance (40 ± 10), which tells a caller the limits
   cannot be driven by `equation_set`. `config_add` then `feature_suppress_set
   {configs:"this"}`: a mate added in a new configuration came already suppressed in the
   other one (`previous: true`), as SOLIDWORKS does by default. `doc_close` of an
   assembly closed its parts with it and said so in a warning.

Sorted into S62 (1, 2). Held (3).

**2026-11-12: a feature with children replaced in a part driven by equations**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `feature_delete {deleteChildren:true, deleteAbsorbed:true}` removed an extrude, its
   sketch, a child cut on its face and a mirror of that cut, and reported `ok` with the
   warning "'Equations' now has rebuild error 51 (swSketchErrorExtRefFail)". The seven
   equations that drove the deleted sketches' dimensions stayed behind, dangling. The
   dry run did not list them. Workaround: seven `equation_delete` calls, one per lhs,
   since it takes no list. Proposal: `feature_delete` lists the equations whose lhs
   dimension it removes (dry run too) and deletes them with an option; `equation_delete`
   takes several lhs in one call, as `equation_set` does since S37.
2. Lesson, held: `equation_set` with `sqr()` and `^` on mm globals
   (`a - (b - c/2) * sqr((c/2)^2 + (d - a)^2) / (c/2)`) evaluated as plain numbers and
   verified the driven values to 1e-6. `feature_rollback` to insert a feature mid-tree, then
   to `end`, worked as described: the later cuts took the new boss.

Sorted into S54 new (1). Held (2).

**2026-11-12: a part edited while an assembly the server opened held it**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `doc_open` of a part the server had itself opened, saved and closed earlier in the
   session, now loaded by an assembly the server opened (`access: owned`), returned the
   part as `foreign` ("was already open ... the user's document ... this server won't
   change it", `loadedBy: D61`). The next `equation_set` failed `NOT_OWNED`. Workaround:
   `doc_activate {allowEdit:true}` (a backup made), one call. Expected: a part loaded by an
   owned assembly, opened from the same path the server had owned, counts as owned, or
   the message says the assembly loaded it rather than "the user's document".

Sorted into S62 (1).

**2026-11-12: a part's body raised by its variables, two small parts made, two assemblies re-mated**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `sketch_constrain`, 18 steps on a closed 9-line polyline and a centreline (8 horizontal/vertical/collinear, 2 coincident, 2 `symmetric` of two lines about the centreline, 6 dimensions): `TIMEOUT` at 50 s; `sw_status` showed it completed at 54.6 s, succeeded. The same tool ran 83 s earlier the same day. Calls of 14 steps without `symmetric` took a few seconds, so the two `symmetric` steps are the suspect. Two `sw_status` calls to recover. No open item covers it.
2. Same sketch: the two `symmetric` (line, line, centreline) steps left the far ends of the second pair free: `constrained: under` until one more vertical dimension. A test dimension that would duplicate an X was refused as over-defining, so the lines' X was held and their Y was not. Lesson, or a hint: symmetric lines do not fix their endpoints along the centreline.
3. `feature_extrude` boss, sketch on an offset plane parallel to Right (normal +X), `direction:"normal"` and then `"+x"`: `FEATURE_FAILED: SOLIDWORKS created no feature (the API returned nothing)`. `direction:"reverse"` built it at once. The +X side had the body touching the profile's edges, no overlap. Workaround: the plane moved 2 out and the boss reversed. The hint (closed profile, positive depth) did not apply. No open item covers it.
4. `sketch_info` on a sketch of text lists each text's characters but not its position, and no tool moves a sketch text: text placed with no relation cannot be read or moved after the part's sizes change. Workaround: `feature_delete` with `deleteAbsorbed`, a new sketch, the text again (5 calls). Missing: the text's insertion point in `sketch_info`, and a move.
5. `asm_component_list {allLevels:true}`: a rotated component's `box` is its part box transformed, not tight: min Y 285.83 where the lowest vertex, by `model_measure`, is at 290.85. Reported without a word that it is loose; a session checking a clearance from it would be 5 mm wrong. A word in the description, or a tight box.
6. `asm_mate_add` distance, no `flip`: the component landed on the side opposite the one meant (Y -55 for +55), `ok`, "planes 55 mm apart": met again, as in the entry of 2026-11-12 on the side of a distance mate.
7. `asm_insert` into an assembly and `doc_rebuild` of another warned "was modified outside this server since its last change (by the user?)" while the owner was not in SOLIDWORKS; both had only been changed by this server's calls on documents they load. A false alarm that reads as the owner editing.

Sorted into S55 (1); S56 (2); S64 (3); S65 (4); S52 (5); S50 (6); S57 new (7).

**2026-11-12: a part placed in an assembly by hand, turned and tilted, no mates**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `asm_component_move` / `asm_component_list`: after a rotation off the 90° grid (7.5° about X), the component's `box` is the part's own box rotated and re-boxed, not the box of its geometry: it read max Y 295.78 while the highest face, read with `face_list {component, normal:+y}`, lay at 262.9 (a corner of the part's box that no geometry reaches). Reported `ok`, nothing says the box is loose. Workaround: place by a face from `face_list`, 1 call. Proposal: a tight box (`IBody2.GetExtremePoint` along each axis, or the body's box computed in the assembly frame), or the word "loose after rotation" in the result. No open item covers it.
2. Worked as described, worth knowing: `asm_replace` of a fixed, unmated part by another file kept the old transform; float, `asm_component_move {absolute, rotation}`, fix took 3 calls, each read back.

Sorted into S52 (1). Held (2).

**2026-11-12: a printed part's walls redrawn to hang plumb in the world, through a tilted plane**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `feature_extrude` boss, `direction:"0,-0.642788,0.766044"` (a vector 40° off the sketch normal), blind 55: built along the sketch normal, `directionModel:[0,0,1]`, checks `volume`, `cap at 55 mm`, no warning. The code (`ResolveDirection`) uses a vector only to pick the side by its sign against the normal; the tool's description ("a model axis like +y | x,y,z") reads as an extrude along that vector. Workaround: an angle reference plane square to the wanted direction, the profile converted onto it (`sketch_convert` of the sketch's segments, linked, fully defined), `through_all_both`, then a trim cut; 6 calls more. Proposal: refuse a direction not parallel to the normal, or extrude along it (`FeatureExtrusion3` with a direction reference), and say which in the description. No open item covers it.
2. `sketch_constrain`, 20 steps on a closed 10-line polyline and a centreline, 3 `symmetric` (point, point, centreline) among them: `TIMEOUT` at 50 s, completed at 89.5 s, succeeded. Met again, as point 1 of the entry before (symmetric steps the suspect); 10 `sw_status` calls while waiting. An 18-step call on the next sketch with no `symmetric` (horizontals, verticals, two `collinear`, 8 dimensions) came back in a few seconds.
3. `feature_delete ["Side wall","Wall plane","Mirror"]` with `deleteAbsorbed`: `VERIFY_FAILED: 'Side wall' still exist after the delete (removed: 'Wall plane', 'Mirror')`. The call failed but changed the model: two of the three were gone. A second call for the one left held. The `dryRun` before it, on the first two, listed `dependents: ["Mirror"]` and no word that the real call would refuse them without `deleteChildren` (it did: `INVALID_ARGUMENT`). Lesson: a failed delete may have deleted part of its list; read `removed` in the error.
4. Worth knowing, held: `feature_mirror` warned "the copy's faces have 1.271 x the seed's area: it meets the body differently from the seed". It was right: a later boss had filled the seed counterbore on one side, so the mirror was not symmetric. The check caught a design clash nothing else reported.

Sorted into S53 new (1); S55 (2); S64 (3). Held (4).

**2026-11-12: a printed part's tree deleted to its sketches and rebuilt as bodies combined, across two sessions**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `sw_status` and `doc_activate` reported `dirty:false` for a part that carried ~2 hours of unsaved feature work from the session before (no `doc_save` in that session; a second server process listed in `otherServerPids`). The work was intact in the open document and saved by this session. A session that trusts `dirty` to decide whether to save would have closed or left it. No open item covers it.
2. `sketch_constrain` `collinear` between a segment of the open sketch and one of another, closed sketch: `INVALID_ARGUMENT: 'collinear' needs 2 different entities; some references name the same one`, both with `{name:"Line1", sketch:"<other>", type:"sketch_segment"}` (the open sketch also had a `Line1`) and with `{at:[...], sketch:"<other>"}`. The reference with `sketch` set resolved to the open sketch's segment. Workaround: `sketch_convert` the other sketch's segment, then constrain to the converted one (3 calls more). No open item covers it.
3. `sketch_constrain` with 3 `symmetric` steps among ~20: `TIMEOUT` at 50 s, finished at ~95 s; `sketch_info` meanwhile `BUSY`. Met again, as point 2 of the entry before.
4. `ref_plane {kind:"angle", axis:{name:"Line2", sketch:..., type:"sketch_segment"}}`: `INVALID_ARGUMENT: 'axis' resolved to sketch segment Line2, but this parameter needs edge or axis`. SOLIDWORKS takes a sketch line as a plane's rotation axis; workaround `ref_axis {kind:"two_planes"}` first, one call more. No open item covers it.
5. `sketch_constrain` `merge` of two coincident endpoints given by the same `at` point: refused, "needs 2 different entities"; a `coincident` of the endpoint to the other segment then `VERIFY_FAILED ... no relation was added` (the points were already merged by `sketch_add`). The sketch was fully defined by one more dimension. Lesson: endpoints a polyline was drawn onto are merged already; `sketch_info`'s relation count says so.
6. `view_screenshot` zoom-to-fit includes reference axes: a construction axis ~150 mm from a ~100 mm part left the part ~8% of a 1870 px image. Proposal: `hideAxes` (default true, as `hidePlanes`) or fit to bodies only. No open item covers it.
7. Held, worth knowing: `body_combine` add and subtract read back each body's volume and the overlap (`union 535043.921 = 25588.063 + 527223.352 − overlap 17767.494`); `feature_mirror` of two cuts checked 6/6 faces at their reflected positions; `asm_interference` filtered to one component came back in one call.

Sorted into S60 (1); S64 (2); S55 (3); S59 (4); S56 (5); S65 (6). Held (7).

**2026-11-12: two parts changed mid-tree: tool bodies cut from two bodies before a combine, and a through-all cut replaced by a loft**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `feature_mirror {features:[two extrudes made with merge:false]}` about the Right Plane: `FEATURE_FAILED: feature_mirror: SOLIDWORKS created no feature (the API returned nothing). Hint: The mirrored copy must touch the body`. The copies were separate tool bodies, not meant to touch. There is no body mirror tool (Insert > Features > Mirror with bodies to mirror). Workaround: the other side built feature by feature, axis, two planes, two sketches, two extrudes, ~12 calls more. No open item covers it.
2. `sketch_add` of a rectangle on a plane that cuts through an existing tool body: the rectangle came back with 1 or 2 `coincident` relations to that body's edges, though inference is said to be off while the server draws. Two later `sketch_constrain` dimensions were then refused as over-defining ("SOLIDWORKS made it a driven reference dimension; it was removed"). The sketch ended fully defined through those relations. The result of `sketch_add` does not say a relation was added; `sketch_info` showed it (`relationTypes: coincident`). No open item covers it.
3. Renaming a new sketch to the name of a deleted one (`feature_rename`): SOLIDWORKS bound the deleted sketch's equations to the new sketch's `D1`-`D4` by name, though they meant other sizes. The result showed it only as `driven:true` on those dimensions. Proposal: `feature_rename` warns when the new name makes existing equations drive the renamed feature's dimensions, and lists them.
4. `feature_delete {deleteChildren:true}` of a plane whose offset an equation drove: `warnings: ["'Equations' now has rebuild error 51 (swSketchErrorExtRefFail)."]`; the equation stayed, its left side renamed with the feature (`D1@<renamed plane>`), until `equation_delete`. Proposal: the dry run lists the equations that drive the features to be deleted, and the delete removes them with them, or offers to.
5. `equation_set` on a reference plane's offset gives the volume change but not where the plane went; an offset that put the plane on the wrong side of its base passed every check, found only by a later feature's volume against a hand figure. Proposal: when an equation drives a reference plane or axis, the result gives its frame (origin, normal), as `ref_plane` does.
6. `equation_set` with a negative offset for a plane: refused, "a value the dimension can't have, such as 0?". Right, but no tool changes an existing plane's flip; it had to be made again with its sketch. Proposal: `ref_plane` edit of `flip` on an existing plane, or the hint naming the flip.
7. Warning `'<part>' was modified outside this server since its last change (by the user?)` came after the server's own calls and nothing by the user: after `feature_rollback` re-activated the part, after a failed `feature_mirror` that was rolled back, and after `feature_delete`. A false alarm in this session. No open item covers it.
8. Held, worth knowing: `ref_axis {kind:"two_points", entities:[{type:"sketch_point", sketch:<closed sketch>, at:[...]} x2]}` made an axis through two points of a closed sketch, a way round point 4 of the earlier entry of the same day (a sketch segment refused as a plane's axis). `body_combine` subtract with two tools at once gave each body's overlap; `feature_loft` cut between two closed five-line sketches mapped vertex to vertex, all faces planar.

Sorted into S65 (1); S56 (2); S54 (3, 4); S58 (5); S59 (6, 8); S57 (7).

**2026-11-13: an existing part edited: a section changed by a variable, a loft cut, a boss added and removed, grooves patterned**

Build `bin\0.1.0-sw2023-20261112-091908`.

1. `equation_set` (three globals changed) returned `volumeDeltaMm3: 32995.863`, `bodies: 1` and only `warnings: ["The rebuild reported problems; feature_list shows features with errors."]`, while three features had failed (`ICE: swSketchErrorExtRefFail` on a boss, the cut on it and a mirror), so the volume and box read as a success with the boss missing. A `model_review` call was needed to name them. Proposal: the warning names the failing features and their error, as `feature_delete`'s warning names `'Equations' ... error 51`. Reported as success, with a warning. No open item covers it.
2. `feature_delete` of three features with `deleteAbsorbed` left the equations of their dimensions: `'Equations' now has rebuild error 51 (swSketchErrorExtRefFail)`. Cleared by six `equation_delete` calls, one each: no batch form. Proposals: `feature_delete` lists the equations that drive the deleted dimensions (and an option removes them), and `equation_delete` takes several left-hand sides in one call, as `equation_set` does.
3. Held, worth knowing: `feature_loft` cut between two fully defined five-line sketches on parallel planes, one with a 0.05 edge standing for nothing (a loft cannot start from a point), gave the expected volume (-898 against ~-880); `sketch_mirror` of a closed four-line profile about a centreline left the sketch fully defined; `feature_pattern_linear` of a cut whose instance meets the body differently reported `volume change per instance` with a clear warning that the area differs, correct here. `equation_set` with an expression that reads another sketch's dimension (`"D4@<sketch>"`) set and verified fine.
4. `sketch_add` of a construction line drawn from one converted corner to the opposite one (after `sketch_convert` of a face) merged its ends onto the corners without saying so; the following `sketch_constrain` `coincident` of that end with the converted line then failed `VERIFY_FAILED: SOLIDWORKS ignored the relation 'coincident' ... no relation was added`, and steps 2 to 6 were not run. The sketch was in fact fully defined after a `midpoint`. Proposal: `sketch_add` reports end points it merged onto existing points (as `sketch_constrain` reports relation counts), and the ignored-relation hint names an existing coincidence when that is the reason. Reported as a failure; no harm, one extra call.

Sorted into S58 (1); S54 (2); S56 (4). Held (3).

**2026-11-13: four small printed parts (a plate on a tilted seat, a sleeve, a tube, a bearing stand-in) and six components mated into an existing assembly**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `asm_mate_add` `distance` between parallel planes, no `flip`: the component landed on the side opposite the one meant, twice in one assembly (Y 29.28 for 268.76, Y 142.42 for 195.62), each reported `ok`, "planes … mm apart". Met again, as in the entries of 2026-11-12 on the side of a distance mate; no item yet. The pattern held all session: unflipped puts `a` on the minus side of `b`'s normal, `flip:true` on the plus side. Workaround: `feature_delete` of the mate and the same call with `flip:true`, two extra calls each; after that, each distance mate was given its flip from the side it should land on and read back from `originMm`, all four right first time. The proposal stands: a signed distance, or the side in the `verified` line.
2. `sketch_add` `rectangle` by corners that happened to be square (7 x 7) got an `equal` relation from SOLIDWORKS that the result did not report. The next `sketch_constrain` then failed at its last step: `VERIFY_FAILED: … would over-define the sketch (SOLIDWORKS made it a driven reference dimension)`, because the height was already tied to the width. `sketch_info` showed `relationTypes: {equal: 1}`. Workaround: `sketch_finish`, `feature_delete` of the sketch, and a `polyline` drawn not square, four extra calls. Proposal: `sketch_add` lists the relations SOLIDWORKS added to the entities it drew (a square rectangle's `equal`), or suppresses that inference as it does snapping. The error itself was clear and no harm was done.
3. `asm_interference` with `includeCoincident:true` returned 9 touching pairs, each with volume 0, plus the warning `SOLIDWORKS counted 2 interference(s) but listed 25.` The three numbers (9, 2, 25) do not explain each other. Without `includeCoincident` it read 0, which was right. Proposal: drop the warning when every listed pair has zero volume, or say what each count is.
4. Held, worth knowing: `feature_revolve` `cut:true` with `axis` naming a solid line of the closed profile, not a centerline, worked. It was a stepped profile on a standard plane, its axis tilted 30° (a Ø3 hole and a Ø6 counterbore along one axis): "3 face(s) coaxial with the axis [0.866, 0, 0.5]", -800.0 against ~800 by hand, and `feature_mirror` of it reflected right. A fully defined sketch on the Top Plane took 15 steps in one `sketch_constrain`, with the angle measured against a construction line from the origin.

Sorted into S50 (1); S56 (2); S62 (3). Held (4).

**2026-11-13 (later): a groove's overhanging side chamfered away in a part with a pattern, a hole swapped from through to blind**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `feature_chamfer` `angle_distance` and `distance_distance` do not say which face takes the distance (or the angle), and `flip` is one switch for every edge in the call. Two edges in one call, the same groove's side mirrored and then patterned, took the distance on opposite faces: in the result one chamfer face stood 60° from the face meant, the other 30°. The leg check caught it: `VERIFY_FAILED … no chamfer face with legs 1/1.732051 or 0.57735/1 mm along edge E6 (found legs 1/1.085649 mm)`. Only one edge was named, though both were in the call. Workaround: one feature per edge, each with its own `flip`, found by trying. Five attempts and four deletions before a pair was right. Proposal: the result names, per edge, the face that took the distance and the angle the chamfer face makes with each adjacent face; `flip` per edge.
2. `feature_chamfer` `distance_distance` 1.4835 / 2.2 on an edge whose one face is 1.4835 wide: `VERIFY_FAILED … (found legs 1.4835/1.550921 mm)` with and without `flip`, the face then 32° off the roof, not what either order asks. The intent (consume the 1.48 face, steep along the other) needed `angle_distance` with the distance on the narrow face. A short note in the description would save the tries: a distance equal to a face's width consumes it; give the steepness as an angle from that face.
3. A chamfer meant to consume a face whole, its distance typed to 4 decimals (1.4835 for 1.483537), passed with `ok` and left a sliver of that face, 0.0003 mm², seen only in a later `face_list`. A typed 1 for an exact 1 consumed the face with `faceCountDelta: 0`. Driving the distance by an equation to the exact value removed the sliver. Proposal: the chamfer's check flags a face of the selected edges left with an area under, say, 0.01 mm².
4. `feature_delete` of a feature that an earlier call had kept with `keepOnFailure` warned `'… .SLDPRT' was modified outside this server since its last change (by the user?)`, three times in a row. Nobody else touched the part; the owner was not in SolidWorks. Likely a false alarm from the kept feature. Proposal: a feature this server kept on failure counts as its own change.
5. Held: `equation_delete` of a sketch's two driven dimensions before `feature_delete` with `deleteAbsorbed` left no equation error (the lesson of the 2026-11-12 entry, done in that order). `dimension_set` on a plain hole diameter in a part full of equations: -10.933 against -10.9 by hand.

Sorted into S51 new (1 to 3); S57 (4). Held (5).

**2026-11-13: a revolved part remade as one extrude, a groove set patterned again and chamfered, parts swapped and mated in an assembly**

Build `0.1.0-sw2023-20261112-091908`.

1. `asm_mate_add` `distance` between two parallel planes, twice: with the alignment the earlier mates of the same kind used (`aligned` or `anti_aligned`, no `flip`), the component was solved onto the far side of the other plane, 73 mm and 5.5 mm the wrong way. Reported `ok`, correctly for the parameters given. Workaround: `feature_delete` of the mate and the same call with `flip:true`, 2 calls each time. Proposal: the result gives the signed offset of the component's plane along `b`'s normal, or the call takes a point the component should end up toward, so the side is chosen and not found by trying.
2. `feature_chamfer` `angle_distance` on the edges of a second pattern instance, one side each: one side needed `flip:true`, the other none. The first try failed `VERIFY_FAILED: … no chamfer face with legs 1/1.732051 or 0.57735/1 mm along edge E12 (found legs 1/1.085649 mm)` and was rolled back. The check held. This was met before in the 2026-11-13 entry; it is the same here.
3. The `feature_chamfer` that followed that rollback warned `'… .SLDPRT' was modified outside this server since its last change (by the user?)`. Nobody else was in SolidWorks; this server had only run `equation_set`, `feature_pattern_linear` and the failed chamfer. Point 4 of the previous entry meets it after a `keepOnFailure`; this case had none. Likely cause: the rolled-back feature. Proposal as there: a rollback counts as this server's own change.
4. `asm_interference` with `includeCoincident:true` returned 10 pairs, all 0 mm³, with the warning `SOLIDWORKS counted 2 interference(s) but listed 26.` Neither 2 nor 26 matches the 10 returned. Without `includeCoincident`, count 0. Proposal: say what the two counts are and how 26 became 10.
5. Replacing a revolve whose sketch had 6 dimensions driven by equations took 6 `equation_delete` calls for those, 2 more for the variables they used, then `feature_delete` with `deleteAbsorbed`. That is 9 calls for one feature. No equation error came of it. Proposal: `equation_delete` takes a list, or `feature_delete` offers to drop the equations of the dimensions it removes.
6. S33, met again: four key sizes of one part (a thickness, a length, a washer, a flange) were typed again as global variables in a second part that places a groove from them. A change to one means an `equation_set` in each.
7. Held: `asm_insert` with a 180° rotation about X read the placement back. `material_list {filter}` found the steel at once. `doc_close` of an assembly warned which of its references it closed with it.
8. Point 3, met again with its cause narrowed: on a second round, `'… was modified outside this server since its last change (by the user?)'` came on the two `feature_chamfer` calls that each followed a `VERIFY_FAILED` rollback, and on no other call. The rollback is the trigger.
9. Held: `doc_activate {allowEdit:true}` on three documents the owner had open as references of an open assembly; each backup was written, and the edits and `doc_save` went through with no conflict. `dimension_set` on two mates' `D1@DistanceN` moved the parts that depend on them.
10. `feature_chamfer` `angle_distance` on the two circular end edges of a tube, in one call: `ok`, with `2 edge(s) not leg-checked (curved edge or non-planar faces)`. One end came out right and the other with its legs swapped, 1 radial and 0.577 axial. Only the volume showed it: -28.07 against -28.32 by hand, the sum of -14.16 and -13.91. `edge_list` on the feature confirmed it. This is the flip case of point 2 on curved edges, which the leg check skips, so here the server reported success on a wrong result. Proposal: on circular edges, measure the legs from the chamfer's two boundary circles (their radii and axial offset). Workaround: one chamfer per end, the second with `flip`. `feature_mirror` of the first chamfer about the mid-plane failed: `FEATURE_FAILED: … SOLIDWORKS created no feature (the API returned nothing)`.

Sorted into S50 (1); S51 (2, 10); S57 (3, 8); S62 (4); S54 (5); S33, met again (6). Held
(7, 9).

**2026-11-13: one chamfer over three edges split into two, mid-tree, in a part with 50 features**

Build `0.1.0-sw2023-20261112-091908`.

1. Missing: no call changes an existing chamfer's edge set or gives one edge its own distance. A distance-distance chamfer ran over three concave edges at the back of a flange, an arc and two straight ones, the flange 10 wide along the arc and 8.07 along the straight ones, so one distance (7.57) left 2.43 of flat along the arc. The fix took 7 calls: `feature_rollback` to the chamfer, `feature_delete`, two `feature_chamfer`, `equation_set`, `dimension_set`, `feature_rollback {to:'end'}`. All reported success and were right; the 42 features below the bar rebuilt with no error. Proposal: an edit of a chamfer's or fillet's edges, or per-edge distances in one `feature_chamfer`.
2. `feature_delete` of a chamfer whose `D1` an equation drives: removed, with the warning `'Equations' now has rebuild error 51 (swSketchErrorExtRefFail)`. The equation stayed. A new `feature_chamfer` given the same `name` took it over: its result read `D1@… value 9.5, driven:true` while the equation still held the old expression (7.57), so for one call a dimension was marked driven by an equation it did not follow. `equation_set` on that lhs then reported `created:false` with the old text as `previous`, and the value held. Bears on the earlier proposal that `feature_delete` offers to drop the equations of the dimensions it removes; here keeping it was what the job wanted, so it should be a choice.
3. The curved-edge leg check, met again (`1 edge(s) not leg-checked (curved edge or non-planar faces)`). Workaround that cost one call: make the chamfer with legs 0.1 apart (9.5 and 9.4), read the new cone face with `faceDetail:true`, `axisOriginMm` y 15.4 on an edge at y 6 and `halfAngleDeg` 45.30, which says `distance2Mm` is the axial leg, then `dimension_set` the second leg to its real value. The cone's apex height and half angle are in the result already: the server could work the two legs from them itself.

Sorted into S51 (1, 3); S54 (2).

**2026-11-13: a plate's two ends cut to a quarter round through its thickness, mirrored, and its top edges rounded**

Build `0.1.0-sw2023-20261112-091908`.

1. `feature_fillet` and `feature_chamfer` over a tangent chain, a 99 mm straight edge running into a quarter-round R7 edge at each end, the round ending at a vertex on a face 30° off its tangent, in a plate 10 thick: radius or distance 1 failed five times, `FEATURE_FAILED: … SOLIDWORKS created no feature (the API returned nothing)`, with `propagate` on and off, by `at` and by id, and on the round edge alone. The straight edges alone took R1. R0.5 over the whole chain with `propagate:true` went through, -13.0 against 13.0 by hand. The hint (`A radius too large for the adjacent faces`) was right in the end but the faces are 7 and 10 wide, so nothing in it pointed at 1 being too large. Proposal: on this failure, retry per edge internally and name the edge that fails.
2. `model.box` in the result of that fillet, and of every `equation_set` after it, read 0.09 outside the body: max x 56.649842 on a body that ends at 56.559923, y ±5.089919 on a plate ±5. The fillet's faces there are tori; before the fillet the box was exact. Reported with `ok`. The volume was right.
3. A stale edge id: after a fillet changed the edges, a second `feature_fillet {edges:[{id:"E25"}]}`, an id from the listing before it, resolved to another, short edge and filleted it (`ok`, -0.666). `edge_list` after showed the round edges as E28 to E31. Proposal: an id from before a topology change is refused, or the result says the ids were renumbered.
4. The `modified outside this server` warning, met again: it came on each call that followed a `FEATURE_FAILED` with no feature made, as it does after a `VERIFY_FAILED` rollback.
5. Held: `equation_set` with `equations`, three driven dimensions and then two variables, each one rebuild with the volume in the result; `feature_mirror` of a revolved cut and an extruded cut together, `3/3` faces reflected; `feature_delete` of the two fillets in one call.

Sorted into S64 (1); S52 (2); S66 new (3); S57 (4). Held (5).

**2026-11-13: two printed plates of the same features with opposite extrude sides, and an assembly's mates redone**

Build `0.1.0-sw2023-20261112-091908+276d378`.

1. `sketch_constrain` past the 50 s limit with no `symmetric` step: 12 relations and 42 dimensions on a sketch of six closed polylines (27 lines) returned `TIMEOUT` and completed at 359 s, all applied; the same batch on a second part, again ~360 s. A 15-step batch of `coincident`, `tangent` and `horizontal` on 8 segments took 55 s, a 17-step one on 9 segments 42 s. The time per step grows with the sketch, ~6.7 s a step at 27 segments. Each wait cost 3 to 4 `sw_status` and background sleeps. S55, met again; its suspect, `symmetric`, was not in these.
2. `feature_pattern_circular` reported `ok` with its instances turned the other way from what was meant: a 10° pattern of a cut at 30° about a hole whose cylinder face reads its axis as [0,0,-1] put them at 20° and 10°, the result saying "instance faces at the expected positions: 10/10 (3 x 10° about [0, 0, -1], counter-clockwise)". The check confirms the sense the server chose, and the tool has no option for the sense. `totalAngleDeg` 350 was refused ("go past 360°"). Workaround: the seed moved to the other end of the range, 4 calls. On the same part a 270° pattern said "rotation sense flipped (SOLIDWORKS' default missed the part)" and landed right. Proposal: a `reverse` option, and the instances' angles reported about a model axis the caller names. Bears on S41.
3. `feature_pattern_linear` of a rib and its own linear pattern together failed "SOLIDWORKS created no feature (the API returned nothing). (tried 2 senses of the direction)"; with `direction2` the same axis as `direction` it is refused. Four ribs at uneven spacing along one axis took a pattern and a mirror about a new plane.
4. A `vertical` relation between `{at}` on an arc centre and the origin failed "'vertical' conflicts with existing relations or dimensions (the sketch became no_solution)", where three concentric arcs from `sketch_offset` and three line ends sat on that point. The same relation worked in a sketch with one circle there. Likely resolved to an offset arc's centre, which the offset relation holds; the result does not say which point it took. Workaround: `concentric` with the model's hole edge. S65 (c), met again.
5. No way to merge two segment ends drawn at the same coordinates: `{at}` twice is refused "'merge' needs 2 different entities; some references name the same one", and a polyline with a separate arc at its ends leaves them unmerged ("ManyOpen"). Workaround: the arc drawn 0.2 to 0.5 off, then `coincident` on the two distinct points, 1 call more per joint. Proposal: a segment's end named (`{name:'Line1', end:'start'}`), or `sketch_add` merging ends that meet.
6. On a face sketch a rectangle's corner on the face's vertex got a relation from SOLIDWORKS, unreported; a `horizontal` dimension from the origin to it was then refused "would over-define the sketch". The opposite corner, also on a vertex, got none. S56, met again.
7. `dimension_set` on a mate's angle driven by an equation refused it "is a driven (reference) dimension: it reports a value but doesn't control the geometry". It is driving, through an equation; the hint should name the equation's variable, as for a part's dimension.
8. Held: the angular dimension's warning that `textAt` lay in the supplement, which let it be fixed by `dimension_set` 130; `feature_rib` flipping its side when the first met no wall, with a warning; `asm_replace` keeping 21 of 22 mates and naming the one on a face it lost; `asm_mate_add` coincident of two faces anti-aligned, `originMm` read back; `equation_set` with 27 equations in one call.

Sorted into S73 new (2); S64 (h) new (3); S65 (c), met again (4), and S65 (e) new (5); S74
new (7). S55 (1) and S56 (b) (6), met again on the build before their fixes in build
`20261114-024455`, both Closed. Not filed (8): works as described.

**2026-11-14: scenario test of the run's items (S47 to S59, S60 b-d, S61 b-c, S62 a/d/e, S63, S64 a/d-g, S65 a, S66)**

Build `0.1.0-sw2023-20261114-024455+cfd987e` (`sw_status` and the tag agree).

1. A SOLIDWORKS process in a bad state, met before only as the restart hint's reason: on a process started before the session (what ran in it earlier is not known), every equation was refused, a batch of ten globals and then `"W" = 60mm` alone in a new part; S58 (b)'s message came as designed ("though the equation is valid … restart SOLIDWORKS"). In the same process `material_set "AISI 1020"`, with or without a configuration, applied the material at 1 kg/m³: the result gave `densityKgM3: 1`, `databaseDensityKgM3: 7900`, the check "material reads back" and only a warning ("The mass properties give 1 kg/m³, the database 7900 kg/m³ (bodies with their own material, or an overridden mass?)"), with no error, though the description says the mass properties are verified to show its density. A material from the user library at 1270 kg/m³ read right in that process. A property linked to a 3 mm dimension (`"D1@<feature>"`) resolved `0,0030000000000000`, metres. After a restart of SOLIDWORKS (by the session, on the owner's word) the equations went in at once, a database material read 2700 = its database, and the restart message was the right advice. The same three symptoms were met together once before, in an old SOLIDWORKS session (S28's test). Proposals: `material_set` refuses (`VERIFY_FAILED`, rolled back) when the density read differs from the database's, as it once did; and its message, like S58 (b)'s, names a restart when a database material reads ~1 kg/m³. Bears on S58 (b), S30.
2. `feature_chamfer` `edit` with `flipEdges` flips every edge, not the indexed ones, reported `ok`: a `distance_distance` 1/2 chamfer on two bottom edges of a block meeting at a corner (one along x, one along z) took 1 mm on the bottom face for both. `edit` with the same two edges and `flipEdges:[1]` made both take 1 mm on their side faces (the per-edge checks say so, and the chamfer faces' normals [0, -0.894, -0.447] and [0.447, -0.894, 0] confirm it), with no mixed-sides warning; `flipEdges:[0]` put both back on the bottom. A new chamfer with `flipEdges:[1]` on two other edges gave both their first distance on the side faces, consistent with each other, so what index 0 got there cannot be told. S51 (a), (d).
3. `ref_plane` `angle` with `axis: {name:"Line1", sketch:"Sketch6"}` failed `ENTITY_NOT_FOUND: No feature named 'Line1'`; with `type:"sketch_segment"` added it went through and checked right ("contains sketch segment Line1, 30° to plane 'Front Plane'"). With `sketch` given the reference is a sketch segment or point (the server's own convention), so the type could be inferred. One call more. S59 (c).
4. `dimension_set` through an assembly: the line naming the part reads "Also changed, not saved: '<part>.SLDPRT', a component's own document." without handle and access in a new assembly whose parts the server had not listed yet, and "'<part>.SLDPRT' (D19, foreign), …" in an assembly opened from file. S49, wording.
5. `doc_open` of a STEP written by `model_export` from an assembly of three 20 mm cubes and a cylinder r 5 × 30 turned 45° about [1, 1, 0]: the cubes came in as solids where they were, the cylinder as 3 surface bodies, its component at the identity rotation with box [-5.0001, 0, -5] .. [6, 30, 5.427], neither the turned cylinder's box nor a tight one of r 5, and without `approximate`. S61 (b)'s message said "3 solid bodies, 3 surface bodies" plainly. Bears on S5 and on S52's fallback. `model_export` of that assembly reported `solids: 2` (two distinct parts, four components).
6. Held, each as its item says: S47 frame [20, 10, 410, 287] / [230, 10, 410, 65.25] on a 1:2 sheet in `drw_info` and `drw_sheet_setup`, a note on the title block, one across the border, one clear, dimension text at y 292 and a section reaching y 289.01 warned; S66 an edge id from before a notch `ENTITY_STALE`, an untouched one used; S53 a boss along a vector 40° off the normal, volume π·r²·h·cos 40°; S52 (a) a disc's torus fillet box exact, (b) a turned component's box the expected extremes; S50 the signed side and the crossing warning; S48 (a) to (d); S49 the component in the row and the volume, in a hand-mated assembly too; S54 (a) to (c) with `deleteEquations` and a list delete; S55 `durationS` (10 steps 9.7 s); S56 (a) "already held" and (b) relations listed; S57 no warning after a rolled-back `VERIFY_FAILED` and after a change through an assembly; S58 (a) features named in `featureErrors`, (b) both messages, (c) `frame` in a batch row; S59 (a), (b), (d); S60 (c) "same as before" and, after the restart, "a new one (before: pid …)", (d) no revision warning; S61 (c) the empty part named; S62 (a) plane names and face ids, (d) a part loaded by the server's assembly owned, (e) listed/overlapping/touching; S63 start at +Z, 90° to +X read back, turns `scalar`; S64 (a), (d) (the dry run's refusal word for word), (e), (f), (g); S65 (a). Regression: the shelled tray step by step, each volume as before, and its design intent with one body; the machined part of global variables in 37 calls, 16.3k (39 / 26.3k before), intent and back; the two sections (1 and 3 hatched faces); STEP of the tray still 16 surface bodies (S5).

Sorted into S72 new (1); S51, back to Open (2); S59, back to Open (3); S49, back to Open (4);
S52, back to Open, and S5, met again (5). Held (6): S47, S48, S50, S53 to S58, S63 and S66,
closed; the held parts of S49, S52, S59 to S62, S64 and S65. S58 (b) held in (1) too.

**2026-11-16: scenario test of build 20261116-050908 (S51, S73)**

Build `bin\0.1.0-sw2023-20261116-050908` (`serverVersion` `…-050908+dedd986`, tag
`build-20261116-050908`), SOLIDWORKS 2023 SP3.

1. S51, held. A `distance_distance` 1/2 chamfer on a 60 × 40 × 20 block's two bottom edges meeting at a corner (one along x, one along z) took 1 mm on the bottom face for both; `edit` with the same two edges and `flipEdges:[1]` left edge 0 with 1 mm on the bottom face and gave edge 1 its 1 mm on the side face, the chamfer faces' normals [0, -0.447, 0.894] and [0.447, -0.894, 0] (read with `face_list`) agree. The result: `alsoCreated` `Chamfer2`, the warning "SOLIDWORKS keeps one flip for chamfer edges that meet at a corner: edge E1 moved to 'Chamfer2' …" and the mixed-sides warning. A new chamfer with `flipEdges:[1]` on the opposite corner's two edges: edge 0 unflipped (1 mm on the bottom, its face [0, -0.447, -0.894] in the chamfer split off), edge 1 flipped, the same two warnings. Two edges apart (the top's long edges) with `flipEdges:[1]`: one chamfer, no split, the per-edge flip held; `edit` of it with `flipEdges:[0]` swapped exactly the two sides. Reported `ok`, right each time.
2. S51, small, reported `ok`: when an edge moves to a chamfer of its own, `newFaces` lists only the named chamfer's face. The new chamfer with `flipEdges:[1]` above said `faceCountDelta` 2 and `newFaces` one face; the split-off chamfer's face had to be found with `face_list {feature}` (one call). Expected: the faces of both chamfers, or those of `alsoCreated` named apart.
3. S51, lesson: `edit` with `flipEdges` alone is refused, `INVALID_ARGUMENT: 'flipEdges' indexes 'edges': pass the chamfer's edges in 'edges' as well.` The edges must be repeated, in the order the indexes mean, though the chamfer holds them; one call more. The message is clear.
4. S73, held. A 100 × 100 × 10 plate on the front plane, a Ø10 hole at the origin whose face reads its axis [0, 0, -1], a Ø4 seed cut at 30° on r 30; `feature_pattern_circular` 3 × 10° (`equalSpacing:false`) about the Ø10 face: the instances at 20° and 10° (read with `face_list`), the check "3 x 10° about [0, 0, -1] (the axis as read), counter-clockwise: the instances at +10°, +20° from the seed; the axis as read points the other way from +z: about +z, clockwise, at -10°, -20°". After `doc_undo`, the same with `reverse:true`: the instances at 40° and 50°, the check the mirror of it ("clockwise … about +z, counter-clockwise, at +10°, +20°"). Not met: a pattern whose default misses the part ("as reverse:true"), and `reverse` that misses it ("or drop reverse").
5. Held, regression: `feature_chamfer` `equal` 2 mm on a bore's circular bottom edge (a plate with a Ø20 bore), −134.041, legs measured on the circle ("2 mm along … plane, 2 mm along … cylinder r 10", 45° and 45°), no warning; `doc_undo` of a pattern and of 2 steps (a cut and a pattern); a 1:2 sheet's frame, the two sections of the shelled tray (1 and 3 hatched faces); interference 0 in a saved hinge assembly. STEP of the shelled tray still 16 surface bodies (S5, met again).

Sorted into S75 (2), new; S5 (5), met again. Held: S51 (1), S73 (4). Not filed (3): by design,
`flipEdges` indexes the edges as the call names them, and the message says so.

**2026-11-16: scenario test of build 20261116-080311 (S68, S69, S70, S62 b, S75)**

Build `bin\0.1.0-20261116-080311` (`serverVersion` `0.1.0-sw2023-20261116-080311+643fc77`, tag
`build-20261116-080311`), SOLIDWORKS 2023 SP3, started by the session (`sw_connect launch`)
after the first attempt stopped for low memory.

Setup: a 20 mm cube part (origin at a corner); a subassembly of it twice (one fixed at the
origin, one floating at [0, 15, 30]); a top assembly with the subassembly fixed at z 100
inserted first, then the cube twice at the top level, floating, so `<cube>-1` and `<cube>-2`
exist both at the top level and as `<sub>-1/<cube>-1`, `<sub>-1/<cube>-2`.

1. S70, held. `asm_component_move` `<cube>-1` by [0, 0, 10] moved the top-level one (50, 40, 0 → 50, 40, 10); `asm_component_set` `<cube>-2` `visible:false` hid the top-level one, the nested ones visible and in place (`asm_component_list allLevels`). A mate with `component: "<cube>-2"` also took the top-level one. Not met: the refusal of a short name only nested components share.
2. S69, held. `asm_mate_add` coincident, `{component:"<cube>-2", name:"Top Plane"}` with `{component:"<sub>-1/<cube>-2", name:"Top Plane"}`: "planes coincide (0 mm apart)", the top-level cube's origin to y 15, the mate listing the nested component's `Top Plane`.
3. S68, held. Coincident `{component:"<cube>-1", name:"Origin"}` with `{name:"Origin"}` (the assembly's): "points coincide", the component's origin read back [0, 0, 0]. A component's origin with a vertex of a component inside the subassembly (`type:"vertex", at` in that part's mm): the origin at the vertex, [20, 15, 150]. Small: `{component, type:"origin"}` with no name was refused `INVALID_ARGUMENT: 'a' needs 'id', 'where', 'at' or 'name'.` (one call more), though the server's instructions list `origin` as a reference type and a component has one origin; and in the mate's row (result and `asm_mate_list`) an origin reads `kind: "point"` with `pointMm` only, so it cannot be told from a sketch point.
4. S62 (b), held. `asm_component_set` on the subassembly: `flexible:true` "rigid → flexible", `false` "flexible → rigid", `false` again "nothing: it was already as requested", each row with `flexible` and `previous.flexible`; on a part `INVALID_ARGUMENT: '…' is a part: only a subassembly is solved as flexible or rigid.` Flexible again, with the top-level cube fixed: `Front Plane` of the nested floating cube coincident with the top-level cube's `Front Plane` moved the nested cube from z 130 to z 0 while the subassembly stayed at z 100.
5. S62 (b), reported `ok`: setting the subassembly rigid while that mate held its child where the subassembly's own file does not put it returned "flexible → rigid" with no warning; the child went back to z 130 and the mate went into error (`asm_mate_list`: `inError: 1`, `error: 51`, `errorName: "swSketchErrorExtRefFail"`). Expected: a warning, or a check line, naming the mates the change put in error. The error name, a sketch-error name on a mate, may come from the wrong enum.
6. S62 (b), reported `ok`: a child of a flexible subassembly that floats in its own file, and that the mate in 4 had just moved, reads `fixed: true, constrained: "fully"` in `asm_component_list allLevels` and in the mate's `components`; the same before, while rigid. A caller cannot see from the rows that the child can move.
7. Bears on S70, reported `ok`: the mate in 4 moved the nested cube and, through the two earlier mates, the top-level cube of the same short name (20, 15, 150 → 20, 15, 20). The result gave `moved: ["<cube>-2"]`, one short name that is the top-level one's full name, and `components` listed the nested cube and the fixed one but not the top-level one that moved. Expected: `moved` with full names (`<sub>-1/<cube>-2`), every component that moved listed.
8. S75, held. A `distance_distance` 1/2 chamfer with `flipEdges:[1]` on a 60 × 40 × 20 block's two bottom edges meeting at a corner: `newFaces` two faces, the second with `feature: "Chamfer2"`, `newFaceCount` 2 = `faceCountDelta`, `alsoCreated` `Chamfer2` and both warnings as before. A plain chamfer elsewhere: one face, no `feature`.
9. `doc_undo` right after that split chamfer: `VERIFY_FAILED: Nothing changed: SOLIDWORKS had nothing to undo, or the last step can't be undone. Hint: Check the model with feature_list.` Both chamfers stayed. In the same part, `doc_undo` of a cut made after it worked, and of a plain `equal` chamfer in another part. Not reported `ok`; the hint could say that a chamfer split by `flipEdges` is undone by `feature_delete` of both chamfers. Bears on S51, S75. Not tried on the build before.
10. Held, regression: a hand-mated two-part assembly (fixed part, shaft with concentric and coincident): 2 components, 2 mates without error, volume 127 402.659; the shaft's length 60 → 80 through the assembly, +6283.185, mates without error, and back; closed with `discard`, the files byte for byte unchanged. Interference 0 in a saved hinge assembly. A 1:2 sheet's frame [20, 10, 410, 287] / [230, 10, 410, 65.25], the shelled tray's two sections (1 and 3 hatched faces). `feature_chamfer` `equal` 2 mm on a Ø20 bore's bottom edge −134.041, no warning. STEP of the shelled tray still 16 surface bodies (S5, met again).

Sorted into S76 (5), new; S77 (6), new; S78 (3, 7), new; S79 (9), new; S5 (10), met again. Held: S70 (1), S69 (2), S68 (3), S62 (4), S75 (8). Not filed (10): the rest held, regression.

**2026-11-16: scenario test of build 20261116-124830 (S49, S74, S67, S76, S77, S78)**

Build `bin\0.1.0-20261116-124830` (`serverVersion` `0.1.0-sw2023-20261116-124830+ad5f6ba`, tag
`build-20261116-124830`), SOLIDWORKS 2023 SP3, started by the session (`sw_connect launch`).

Setup for 3–6: a 20 mm cube part (origin at a corner), saved and closed; a subassembly of it
twice (one fixed at the origin, one floating at [0, 15, 30]); a top assembly with the
subassembly fixed at z 100, the cube fixed at [50, 40, 0] and the cube floating at the top
level, so `<cube>-2` exists both at the top level and as `<sub>-1/<cube>-2`.

1. S67, held. A 100 × 60 × 20 block: `feature_rollback {to:"Boss-Extrude1", before:true}` → `rolledBack: ["Sketch1", "Boss-Extrude1"]`, −120 000, volume 0, bodies 0; `end` restores. The same after `feature_rename` to `Plate`. A 10 × 10 × 5 boss on top, `before` it: `["Sketch2", "Boss-Extrude2"]`, −500, the block's extrude active; `end` +500.
2. S74, held, a part's dimension and a mate's. `"H" = 20mm` and `D1@Plate = "H"` in one `equation_set`; `dimension_set D1@Plate 25`: `INVALID_ARGUMENT: 'D1@Plate' is driven by the equation "D1@Plate" = "H", which uses "H"; …` with the hint naming `equation_set` lhs `H` or `D1@Plate`. In an assembly of two cubes (parallel top planes, angle mate 30° on the front planes), `"TILT" = 40`, `D1@Angle1 = "TILT"`, `dimension_set D1@Angle1 50`: the same refusal naming `"TILT"`; the angle still 40 (`asm_mate_list`). Following the hint, `equation_set TILT 50deg`: the mate's angle read 50.
3. S78, held, all three. (b) `asm_mate_add` coincident `{component:"<cube>-2", type:"origin"}` with `{component:"<sub>-1/<cube>-2", type:"origin"}`, no name: accepted, both resolved "origin 'Origin' of …". (c) The rows, in the result and in `asm_mate_list`: `kind: "origin"`, `name: "Origin"`, `pointMm`. (a) With the top-level `<cube>-2` held on the nested one by that and two plane mates, the subassembly flexible, the nested cube's `Top Plane` coincident with the fixed cube's: `moved: ["<cube>-2", "<sub>-1/<cube>-2"]`, the nested cube's sibling not listed. The same for the two mates after it.
4. S77, held. In that mate's row the nested cube reads `fixed: false`, `constrained: "under"`; after its `Front Plane` and `Right Plane` too, `fixed: false`, `"fully"`, at the fixed cube's origin; `asm_component_list allLevels` the same, its fixed sibling `fixed: true`. While rigid (before), the nested floating cube read `fixed: true, "fully"`, as decided.
5. S76, held. `asm_component_set` the subassembly `flexible:false`: "flexible → rigid" with the warning "The change put 3 mate(s) in error: 'Coincident4' (error 51, mate not satisfied), 'Coincident5' (…), 'Coincident6' (…). They no longer hold; set it back, or edit or delete them (asm_mate_list)."; `asm_mate_list` `inError: 3`, `errorName: "mate not satisfied"`. `flexible:true` again: no warning, `inError: 0`.
6. S49, held. In the top assembly, the cube's own document closed and never listed: `dimension_set D1@Boss-Extrude1@<cube>-1` 20 → 25: the row named as given, `volumeDeltaMm3` 8000 (four instances), "Also changed, not saved: '<cube>.SLDPRT' (D5, owned), a component's own document."; `doc_list` gives D5, owned, dirty. In a hand-mated assembly opened from file, the shaft's length 60 → 80 → 60 through it: "'<shaft>.SLDPRT' (D10, foreign)", ±6283.185, mates without error; closed with `discard`, the three files byte for byte unchanged.
7. Bears on S52, reported `ok`: with the subassembly flexible and its child moved by top-level mates from [0, 15, 130] to [50, 40, 0], the subassembly's row (`asm_component_list`, `asm_component_set`) kept `box` [0, 0, 100]–[20, 35, 150], `approximate: true`: the box of its own file's placement, which no longer holds the child at all. "Approximate" reads as loose, not as a box of another state.
8. `doc_undo` (1 step) right after an `equation_set` (a variable and the extrude's depth linked to it, no geometry change) in a part where the last feature was a 10 × 10 × 5 boss: the result `volumeDeltaMm3: -500`, the boss gone, the equation kept (a `dimension_set` on the depth was still refused naming it). SOLIDWORKS undid the step before the server's last change, which itself is not an undo step. The result named no feature removed (the description: "Returns the features removed or restored") and said nothing of the `equation_set` left in place. Reported `ok`. Bears on S79 (`doc_undo`).
9. Held, regression: `feature_chamfer` `equal` 2 mm on a Ø20 bore's bottom edge −134.041, legs measured, no warning; a 1:2 sheet's frame [20, 10, 410, 287] / [230, 10, 410, 65.25]; the shelled tray's two sections (1 and 3 hatched faces); interference 0 in a saved hinge assembly. STEP of the shelled tray still 16 surface bodies (S5, met again).

90 calls, 45.6k characters of results; 4 errors (3 refusals meant, 1 feature name mistyped by the session).

Sorted into S52 (7), part (c); S79 (8), part (b); S5 (9), met again. Held: S67 (1), S74 (2),
S78 (3), S77 (4), S76 (5), S49 (6). Not filed (9): the rest of it held, regression.

**2026-11-16: an edit of two mirrored printed parts and their assembly: features replaced in place, new ribs on end faces, mates moved, interference over a tilt range**

Server build `0.1.0-sw2023-20261116-124830+ad5f6ba`.

1. **`sketch_add` made relations to model edges and changed the size drawn, reported ok.** A rectangle drawn on a planar face with corners [[100,40],[-95,43]] (its bottom on the face's boundary edge) came back with `relations: ["coincident: a model entity, Line1 start", "midpoint: Line3 end, a model edge"]`, 2.5 tall where 3 was drawn, and the sketch fully defined with no dimension. No warning that the solved shape differed from the input. The first `sketch_constrain` dimension was then refused as over-defining. The tool's own description says inference snapping is off while the server draws. Workaround: `sketch_delete` of the four lines, the rectangle redrawn clear of every model edge (Y 54..57) and moved into place by its dimensions in one `sketch_constrain`: 3 calls more. The same pattern drawn clear of edges held five more times (triangles on end faces, a rectangle on the other part).
2. **`equation_set` and `doc_save` on an assembly warned "'…SLDASM' was modified outside this server since its last change (by the user?)"** on every call after `doc_activate {allowEdit:true}`, when the only changes were the server's own: its parts edited and saved earlier in the session, and the assembly dirty from their rebuild when adopted. The owner was not working in SOLIDWORKS. A false alarm that, read literally, would stop a session from saving under the "never while the owner is working" rule. Bears on S60.
3. **Held, worth knowing:** `feature_delete {deleteAbsorbed, deleteEquations}` removed a flange, a pattern and the mirror of that pattern in one call, with their five equations: no rebuild error 51, the volume as figured to the mm³. `feature_rollback` to after a feature, a new sketch and extrude inserted there, and back to the end, held three times a part. `feature_mirror` of a rib about a reference plane: volume and instance faces checked.

Sorted into S80 (1), new; S81 (2), new, S57 again. Held: S54 (3), closed.

**2026-11-16: the same edit, a second round: sketches reshaped in place, a pattern and mirror remade, an edge chamfer driven by equation**

Server build `0.1.0-sw2023-20261116-124830+ad5f6ba`.

1. **`feature_chamfer {type:"equal"}` returns two dimensions (`D1@…`, `D3@…`) that are independent once one is driven**: an equation on D1 alone left D3 at its old value when the driving variable changed, a chamfer of 6 x 5 where 6 x 6 was meant; no warning, `equation_set` ok. Found only by a hand-figured volume (+24 mm³). Workaround: drive both. The result could say that an equal chamfer's two legs are separate dimensions.
2. **Held:** `sketch_edit` + `sketch_delete` of one line + `sketch_add` of two lines with exact end points (merged onto the existing ones, reported) + two relations reshaped a fully defined triangle into a rectangle keeping its dimensions and equations, twice a part. `feature_pattern_linear` reported faces merged by an instance flush with an existing face ("0.612 x 1 seed copies: instances overlap, merge or are clipped"), which was the intent.

Sorted into S64 (1), part (i). Held: S56 (2), closed.

**2026-11-16: layout sketches added to an existing part, driven by global variables, no solid changed**

Server build `0.1.0-sw2023-20261116-124830+ad5f6ba`.

1. **Held: `sketch_fillet` on a corner whose sharp point carried two dimensions** (a horizontal and a vertical from the origin, and a horizontal to another point) kept all three on the virtual sharp; the sketch stayed fully defined and the dimensions were then driven by equation and moved correctly at a second set of values. Worth knowing: dimension the sharp corner first, fillet after.
2. **Held: `sketch_constrain` angular `textAt` in the supplementary sector** was reported plainly ("textAt lies in the supplementary angle, so the dimension is on the angle that was 45°…") and the value read back right; no retry needed.
3. **Held: `equation_set` with `equations`**, 11 new globals one of them derived from two others, then 8 and 9 dimension equations, one call each, `volumeDeltaMm3: 0` as expected for sketches only.
4. **Held: `feature_delete {deleteEquations:true}` on a sketch with 9 driven dimensions** removed the sketch and all 9 equations in one call, listed in the result, no rebuild error after. The same call warned "'<doc>' was modified outside this server since its last change (by the user?)" on a document the user had only been viewing; harmless here, but it gave no hint of what changed.

Sorted into S81 (4), new. Held: S6 (2), closed; S37 (3), closed. Not filed (1): held, a usage lesson (dimension the sharp corner first, fillet after).

**2026-11-16: a part edited by rollback (a cut and a loft cut before a later cut, a boss from offsets, one mirror), three new parts from side and section sketches, one part copied and its outline driven, an assembly with a component replaced and two parts mated**

Server build `0.1.0-sw2023-20261116-124830+ad5f6ba`.

1. **`sketch_constrain` angular between two lines that meet only virtually, far away (a 3 mm line at 20° and a long horizontal line 55 above it), `valueDeg` 60 meant as the other line's slope: the line flipped to 120°, the trapezoid's corners collapsed onto the axis (126 wide became 6), reported `ok`** with "textAt lies in the supplementary angle, so the dimension is on the angle that was 119.99°… then 60°" and "geometry measures 60°". The geometry did measure 60 on the dimension's own angle, so the check passed a shape turned inside out; only the `changed` list (a line from 126 to 6 long) showed it. Workaround: finish the sketch and `dimension_set` the same dimension to 120, which flipped it back. The result could flag a `changed` length that drops by more than half, or refuse a flip when `textAt` names one sector and the value moves the line to the other.
2. **The same tool, angular 45 at a sketch point made the intersection of two lines (a lead-in's virtual sharp), drawn at 135° between the rays: it took the angle between the rays, mirrored three segments, and said so plainly in a warning** (held as a warning). The repair by `dimension_set` 135 after `sketch_finish` then left a perpendicular 3 mm segment solved to the far side, so the closed profile crossed itself (`contours.problem: "EntXEnt"`); `dimension_set` reported `ok`, volume 0, since no feature used the sketch yet. Workaround: delete the sketch and draw again with the angle dimensioned first, at the value between the rays as drawn (135), before any distance; held. Lesson: an angle at a virtual intersection goes in before the distances, as the warning's own text says.
3. **`sketch_add` of a 3-point arc whose centre falls exactly on an existing corner merged the centre onto it** (reported in `merged`), which made the arc's radius equal to a plate thickness and left the radius dimension redundant. Workaround: a mid point 0.02 off, so the centre lands near, then tangents and a radius. Worth a line in the tool's description: a 3-point arc's centre is merged like its ends.
4. **`sketch_add` of two `rectangle`s with corners on edges of the body projected into the sketch plane added relations to model edges** ("coincident: a model edge", "midpoint: Line8 end, a model edge") and **moved one rectangle: 10 wide drawn, 9 wide after**, a corner pulled to a model edge's midpoint. Reported in `relations`, not as a warning. Workaround: draw 1 off every model edge and place by dimensions. The result could warn when an auto relation moves a point the caller gave.
5. **`asm_mate_add` distance between two parallel planes, `alignment: aligned`, 80: landed on the far side (origin at -80, the part inserted at +80)**, with the warning that says so; again with `flip: true` it landed right (origin read back +80) but warned in the same words ("80 mm along its normal before, -80 mm after… If it should stay on the side it was on, delete the mate…"), which reads as a second failure. The second warning could say the side now differs from where it was inserted, not that it is wrong. The side check on `originMm` held.
6. **`feature_mirror` of a cut, a loft cut and a boss about the symmetry plane warned "the copy's faces have 0.86 x the seed's area"** while the volume was exactly twice the seeds' net (-2 627.2 = 2 x -1 313.6) and 14/14 instance faces were found. Here the loft cut's seed also cut a plate that a later feature removes, and faces merged differently; no clash. Lesson for callers: the area ratio alone is not a clash when the volume and the instance faces both match.
7. **Held: `feature_rollback` to insert before a cut, then `equation_set` on the cut's sketch dimension after rolling to the end**: the step moved and the volume change matched the hand figure to the mm³ (+2 887.2).
8. **Held: `asm_replace` of a part mated by two faces and a plane**: three mates reattached to the new file, none in error; the new part sat where the old did.
9. **S52, met again in part:** `body_list` gave a box max of 149.016816 on a part whose `equation_set` and `model_mass` boxes said 149.016716, same body, no change between.

Sorted into S82 (1, 2), new, S42 again; S80 (3, 4), new; S83 (5), new; S84 (6), new; S52 (9), met again. Not filed (7, 8): held.

**2026-11-16: an edit to four printed parts and their assembly: features deleted and mirrored again, slots, pilots, a pattern, a second set**

Build `0.1.0-sw2023-20261116-124830+ad5f6ba`.

1. **`sketch_add` slot made 2 lines and 2 arcs with no relations** (`sketch_info`: `"relations":0`), where SOLIDWORKS' own slot tool ties them. Two slots took 8 `tangent`, 4 `vertical` and 1 `equal` in `sketch_constrain` before they could be dimensioned, and the first call, with 2 `vertical` short, left the sketch under-defined (24.8 s). Missing: a slot with its tangencies and its centreline, so it is defined by its two centres and a width.
2. **`feature_pattern_linear` warned "'LPattern1' has rebuild warning 51 (swSketchErrorExtRefFail)"**, naming the feature by the name it had before the call's own `name` renamed it; the next `model_review` was clean, no warning. Either the warning is transient and could be dropped after the rename's rebuild, or it should name the renamed feature.
3. **Held: `equation_set` that left a sketch self-intersecting reported it plainly**: "the equations went in, but 2 feature(s) now fail to rebuild … error 51 swSketchErrorExtRefFail", the volume "the model without them", and `sketch_info` gave the contour `"invalid"`, `"problem":"EntXEnt"`, which named the cause.
4. **Held: `feature_delete` dry run** listed the dependent mirror and said the real call would refuse; with `deleteChildren`, `deleteAbsorbed` and `deleteEquations` it took the features, the mirror and the four equations, and `feature_mirror` made the mirror again over the rest.
5. **`feature_mirror` warned "the copy's faces have 1.001 x the seed's area"** on a boss and a hole mirrored about the symmetry plane, the instance faces 7/7 and the volume as figured; no clash (the earlier entry's point 6, met again).
6. **`sketch_add` polygon: the contour read `"closed"` with `"regions":0`**, and the cut from it worked (volume to the hand figure). The regions count looks wrong for a closed hexagon.
7. **Carried from earlier the same day, in that session's own words, not seen here:** "textAt pada dimensi angular membalik garis ke sudut suplemen", an angular dimension's `textAt` turning a line to the supplementary angle; the earlier entry's points 1 and 2, met again.

Sorted into S65 (1), part (f); S84 (2, 5), new; S64 (6), part (l); S82 (7), new. Held: S54 (4), closed. Not filed (3): held.

**2026-11-16: an edit to three printed parts: a loft cut and its offset plane removed, a cut extended or made again from the loft's start sketch, a mirror and four chamfers made again, second sets**

Server build `0.1.0-sw2023-20261116-124830+ad5f6ba`.

1. **`feature_chamfer` `angle_distance` 1 / 60° on two edges where a groove's side meets a flat wall face, both unflipped and then both `flip: true`: `VERIFY_FAILED` "no chamfer face with legs 1/1.732051 or 0.57735/1 mm along edge E25 (found legs 1/1.085649 mm)", Hint "A distance larger than the adjacent faces fails; use smaller distances or fewer edges".** The cause was the side: one edge needed the flip and the other did not, and on the wrong side the 1.73 leg ran past the 1-deep side face, so the chamfer was cut short. The hint pointed at the distances, not the side; and the error named only the edge that failed, not that the other one held. Workaround: `flipEdges: [0]` on the pair, which held on all four grooves, `-16.0` each as figured (S51 bears on `edit` only; the new chamfer's `flipEdges` held). The hint could say, when the found legs share the requested distance and the other leg is short, that the angle's side may be swapped (`flip` / `flipEdges`), and name each edge's result.
2. **`feature_chamfer`'s leg check, reported `ok`, gave both faces of each edge the same plane**: "edge E24: 1 mm along F252 (plane [-0.866, 0, -0.5]), 1.732051 mm along F253 (plane [-0.866, 0, -0.5])". One of the two is a face square to the axis, normal ±Y; only the wall's normal was right. The volume matched to the mm³, so the chamfer was right and the report's normals are not.
3. **`equation_set` on an offset plane's distance to 0 was refused and rolled back**, plainly ("a value the dimension can't have, such as 0?"). So a cut sketched on an offset plane cannot be brought down onto its base plane: the cut had to be made again from a sketch on the base plane, which took its children (a mirror and seven chamfers) with it, ~14 calls. Lesson for callers: a feature that may one day start from the base plane is sketched on it, with a blind depth, not on an offset plane.
4. **`feature_delete` dry run said `keptAbsorbed: ["…start sketch", "…run sketch<2>"]`; the real call removed the `<2>` one** and said so: "SOLIDWORKS also removed '…<2>' (absorbed by …), which was not planned." The `<2>` is the loft's reference to a sketch another feature owns; the dry run could list it as going.
5. **Held: `feature_delete` with `deleteChildren`, `deleteEquations`**, dry run first, took a loft cut, its plane, two cuts' mirror and seven chamfers with their equations, nothing left for error 51; `feature_rollback`, a cut from the kept sketch, the mirror and the chamfers made again, every volume to the hand figure (-20 529.0 against 20 528, -16.0 each).
6. **Held: the face count at the second set** (`body_list`): 242, 19 and 94 faces at both sets on the three parts, the loft's faces gone as figured.
7. **`feature_mirror` area ratio again (0.996, 1.006)** with the volume exactly the seed's and the instance faces all found: no clash, as the earlier entries' point 6.

Sorted into S64 (1), part (j); S64 (2), part (k); S85 (4), new; S84 (7), new. Held: S54 (5), closed. Not filed (3, 6): SOLIDWORKS' own limit, refused plainly with its cause, a lesson for callers (3); held (6).

**2026-11-16: an edit to two printed parts: a chamfer deleted and made again earlier in the tree by rollback, a sketch line deleted, second sets**

Server build `0.1.0-sw2023-20261116-124830+ad5f6ba`.

1. **`feature_chamfer` `distance_distance` 9.5 / 9.4 on three edges (a cylinder's and two planes' concave edges against one flat face): the leg check named two different faces per edge, with their right normals** ("9.5 mm along F284 (plane [0, 1, 0]), 9.4 mm along F285 (cylinder r 34.2)"). The earlier entry's point 2, both faces given the same plane, did not recur here; it may belong to `angle_distance` or to plane-plane edges.
2. **Held**: `feature_delete` with `deleteEquations` (dry run first), `feature_rollback` to a feature and back to the end, `equation_delete` then `sketch_delete` of the line its dimension sat on, a `coincident` of two loose ends solved to the right one of two intersections, and the face count at the second set (`body_list`), every volume near the hand figure.
3. **`sketch_delete` of a polygon's six lines also removed its construction circle**, which carried the polygon's centre dimensions, its diameter and an `equal` to the other polygon's circle: `"removed":["Arc1","Line1",…,"Line6"]` while the checks said "6 segment(s) gone". The other polygon was left with no size (under-defined). The result does list it; a warning that a segment not asked for went, with the dimensions and relations that went with it, would have saved a `sketch_info`. The new dimensions took the freed names (`D1`, `D2`, `D3`), so the old equations on `D2`/`D3` bound to them again; right here by luck of order.

Sorted into S64 (1), part (k); S86 (3), new. Not filed (2): held.

**2026-11-16: scenario test of build 20261116-205845 (S59 (c), S65 (e), S65 (c), S65 (b), S65 (d))**

Build `bin\0.1.0-20261116-205845` (`serverVersion` `0.1.0-sw2023-20261116-205845+ba2ce83`, tag
`build-20261116-205845`), SOLIDWORKS 2023 SP3, started by the session (`sw_connect launch`), then
started again by hand (point 6).

1. S59 (c), held. A line on the Top plane in a finished sketch: `ref_plane` `angle` 30° on `top`
   with `axis: {name:"Line1", sketch:"Sketch1"}`, no `type`: resolved "sketch segment Line1",
   checked "contains sketch segment Line1, 30° to plane 'Top Plane'". `ref_axis` `two_points`
   with `entities: [{at:[-20, 0], sketch:"Sketch1"}, {at:[20, 0], sketch:"Sketch1"}]`, no `type`:
   two sketch points, the axis along [-20, 0, 0] → [20, 0, 0].
2. S65 (e), held. An open polyline typed to 4 decimals ([32.5, 14.3301] … [32.5, 5.6699]) and an
   arc from its centre [30, 10], r 5, −60° to 60° on its ends, in one call: `endsMerged: 2`, 1
   closed contour; the same arc in a later call onto an older polyline: 2 merged; an arc drawn
   0.2 mm off (centre x + 0.2): not merged, the contour still open. Small, reported `ok`: the
   second merge read "0.000054 mm apart" where the drawn gap was 0.000027: the first merge had
   moved the arc (its centre to y 10.000027), and the second then moved the line's end 0.000054
   from where it was typed (`sketch_info`: the polyline's top line at y 14.330154, typed 14.3301).
   Within the 1e-4 tolerance, so nothing wrong in the geometry; the reported distance is the one
   after the earlier merge, not the gap drawn, and one end moved twice the gap.
3. S65 (c), held. A circle r 5 at [20, 10], `sketch_offset` `both` 2 (two offset circles, own
   centres), three lines from [20, 10] (`sketch_add` merged their starts onto the inner offset's
   centre, listed in `merged`), the circle fixed. `sketch_relation_add vertical` `{at:[20, 10]}`
   with the origin: `VERIFY_FAILED: 'vertical' on sketch point at [20, 10] (Arc1 centre; 2 other
   points there), origin 'Origin' conflicts …` (a true conflict: the fixed centre is at x 20).
   `horizontal` `{at:[20, 10]}` with a line's end: accepted, `resolved` label with the owner and
   the count, the warning listing "Arc2 centre; Arc3 centre, Line1 start, Line2 start, Line3
   start" and that no reference picks them; the same warning from a `sketch_constrain` step; the
   lone point in the same calls unwarned.
4. S65 (b), held. A text "UJI 7", 6 mm, at [12, −8] on the Right plane (a sketch frame not the
   model's): `sketch_info` `atMm: [12, -8]`, `heightMm: 6`, `angleDeg: 0`, open and after finish.
5. S65 (d), held as designed, and a gap. A 40 mm block, a plane 300 mm out on `right` and an axis
   of it with `top`: the default screenshot fills the image with the block; with
   `hidePlanes:false, hideAxes:false` the plane is in the fit (the block small, as asked). Then an
   axis by `ref_axis two_points` at z 300: the default screenshot shows the block at about a tenth
   of the image beside two near-invisible dots (the axis's 3D sketch points); with
   `hideSketches:true` it fills the image. Reported `ok`, with nothing in the result saying the
   fit took in a sketch that reaches past the bodies, which the server checks for. A caller who
   made the axis by points and wants the part gets a small one, as in the finding that opened
   (d). Proposed: a warning in that case naming the sketch and `hideSketches`, or the 3D sketch
   `ref_axis` makes for its points hidden when made.
6. Bears on S60 (b), met again. SOLIDWORKS started by `sw_connect {launch:true}` runs as
   `SLDWORKS.exe -Embedding` (parent: the DCOM launcher). After the session's client was
   restarted, the new server process got `NOT_CONNECTED: SOLIDWORKS is running (pid …) but can't
   be reached over COM: it may still be starting, or it runs with different privileges …` on
   every call, `sw_connect` too, with SOLIDWORKS responding, its window up, the old server
   process gone and none listed, same user and level. Likely: a SOLIDWORKS started through COM
   is not in the running object table, so only the process that started it holds it. Workaround:
   SOLIDWORKS stopped (a throwaway part's unsaved changes lost) and started from its exe, then
   `sw_connect` attached at once. The hint named neither cause; it could say SOLIDWORKS was
   started by another server process with `-Embedding`, and `launch` could start the exe so any
   later process attaches.
7. Held, regression: the shelled tray rebuilt from the procedure, every volume exact (1 617 000 →
   201 850.83 → 160 562.414 → 174 928.873 → −318.086 → 174 346.977, the 6.5 c'sink kept after a
   force rebuild), PETG 221.42 g, a dimension-linked property `3,00`, the design-intent round
   clean with 1 body; `feature_chamfer` `equal` 2 mm on a Ø20 bore's edge −134.041; a hand-mated
   assembly's two mates without error and 127 402.659 → +6283.185 → back; interference 0 in a
   saved hinge assembly; a 1:2 sheet's frame and the tray's two sections (1 and 3 hatched faces).
   STEP of the shelled tray still 16 surface bodies (S5, met again).

106 calls, 46.8k characters of results; 7 errors (6 `NOT_CONNECTED`: 3 before SOLIDWORKS was
started, 3 after the restart of point 6; 1 refusal meant).

Sorted into S87 (2), new, S65 (e) held; S88 (5), new, S65 (d) held; S89 (6), new, S60 again; S5 (7), met again. Held: S59 (1), closed; S65 (3, 4), parts (c) and (b), closed.

**2026-11-17: scenario test of build 20261117-012659 (S52 (c), S61 (a), S72, S71, S87, S88)**

Build `bin\0.1.0-20261117-012659` (`serverVersion` `0.1.0-sw2023-20261117-012659+098a10b`, tag
`build-20261117-012659`), SOLIDWORKS 2023 SP3 started from its exe by the session (not by `launch`,
S89), `sw_connect` attached at once.

1. S61 (a), held for a STEP inserted as an assembly's first component; **not held when another
   component is already in the assembly**, reported `ok`. `asm_insert` of a STEP of a 20 mm cube:
   every time one component, "1 solid body (8000 mm³)", "linked … by 3D Interconnect", the part
   named `<step folder>\<name>.step.SLDPRT` and "not written until the assembly is saved". Five
   cases, each with a fresh copy of the STEP in its own folder:
   (a) first component of a new assembly (fixed by SOLIDWORKS), `doc_save as` in the STEP's
   folder: part written there; (b) the same with the assembly saved one folder up: written beside
   the STEP; (c) a part inserted first, then the STEP (floating), `doc_save as`: **not written**;
   (d) the STEP inserted into an assembly already holding a subassembly and a part, `doc_save as`
   then `doc_save` in place: **not written**; (e) the STEP inserted, after a subassembly, into the
   saved assembly of (b), `doc_save` in place: **not written**. In (c) to (e) the part stays open,
   `dirty: true`, listed `foreign` (so `doc_save` cannot save it either), and nothing in any result
   says so; `doc_save` reports the assembly saved. Closing the assembly closed the part unsaved
   (warning "SOLIDWORKS also closed: …step.SLDPRT" only). Reopened, (c) reads `missingReferences`
   `<assembly folder>\<name>.step.sldprt` (the assembly's folder, not the STEP's) and the component
   `suppression: suppressed`: the STEP's component is lost from the saved assembly. The live test
   covers the first-component case only. Also seen: the assemblies of (d) and (e) read `dirty:
   true` again after their in-place save, with no change made, once other documents had been
   activated. Proposed: after the assembly's save, check that each such part was written, and save
   it (the component's document) when not, or say in the save's result that it was not.
2. S52 (c), held. A subassembly of two 20 mm cubes (one fixed, one floating) at [0, 0, 100], made
   flexible, its floating child mated by Top/Front/Right planes onto a top-level cube at [50, 40,
   0]: `asm_component_list` row of the subassembly [0, 0, 0] .. [70, 60, 120], not `approximate`
   (the union of its children as placed); rigid at insert [0, 0, 100] .. [20, 35, 150] exact; made
   rigid again (`asm_component_set`) [0, 0, 100] .. [20, 35, 150] with the three mates named in
   error (S76 held), flexible again [0, 0, 0] .. [70, 60, 120].
3. S88, held. A 40 mm block and an axis by `ref_axis two_points` at z 300: the default screenshot
   warns "The fit takes in 3DSketch1, shown past the bodies, which leaves them small in the image;
   hideSketches:true leaves sketches out of the image and the fit."; with `hideSketches:true` the
   block fills the image and no warning.
4. S71, held. `sim_run frequency` on the same 40 mm AISI 1020 block, 8 modes, no fixtures: check
   "solver FFEPlus for the free body (read back)", solver status 0, six modes 0 .. 0.0021 Hz, then
   35 490.8 Hz, 13.5 s; with the bottom face fixed, 4 modes from 13 380 Hz and no solver check.
5. S87, held. The polyline typed to 4 decimals and the arc centre [30, 10] r 5, −60° to 60°, in one
   call: both merges read "0.000027 mm apart" (the gap as drawn); `sketch_info` gives the polyline's
   ends exactly as typed (y 14.3301 and 5.6699) and the arc's centre at x 29.999953, radius 5 (the
   arc took the gap). The same arc onto an older polyline in a later call: 0.000027 twice; the arc
   0.2 mm off not merged.
6. S72, held as far as can be tried: `material_set` AISI 1020 "density 7900 kg/m³ matches the
   database", PETG from the custom library 1270 the same, no warning. The refusal (a process that
   applies 1 kg/m³) was not met, so not tried.
7. Small, met in three scenario tests now: `drw_view_section` with no `atMm` places Section B-B of
   a 1:2 plan so that its own view label overlaps the title block by about 0.2 mm, and warns of it
   ("view label … overlaps the title block"). The warning is right; the free-space placement could
   count the label it is about to make.
8. Held, regression: the shelled tray rebuilt from the procedure, every volume exact (1 617 000 →
   201 850.83 → 160 562.414 → 174 928.873 → −318.086 → 174 346.977, the 6.5 c'sink kept after a
   force rebuild), PETG 221.42 g, a dimension-linked property `3,00`, the design-intent round clean
   with 1 body; both sketches `fully` in one `sketch_constrain` (11.2 s / 7.8 s);
   `feature_chamfer` `equal` 2 mm on a Ø20 bore's edge −134.041; a hand-mated assembly's two mates
   without error, 127 402.659 → +6283.185 → back, the shaft's box Ø20 × 60 tight; interference 0
   in a saved hinge assembly; a 1:2 sheet and the tray's two sections (1 and 3 hatched faces). STEP
   of the shelled tray still 16 surface bodies (S5, met again).

128 calls, 73.0k characters of results; 1 error (`doc_close` `DIRTY` on an assembly that had
read clean after its save, point 1).

Sorted into S61 (1), part (a) failed, reported `ok` while wrong; S90 (7), new; S5 (8), met again, the rest of the regression held. Held: S52 (2), part (c), closed (S76 held again there); S88 (3), S71 (4), S87 (5) and S72 (6), closed.

**2026-11-17: an edit to three parts and their assembly: tabs and holes square to a tilted face, a handle, a limit mate in a second configuration**

Build `0.1.0-sw2023-20261117-012659`.

1. S58 (b)'s state met again, in a session's first writes: `equation_set` of six globals failed with "SOLIDWORKS rejected the equation ... though the equation is valid ... restart", right. The next call, three globals that already existed, failed with `VERIFY_FAILED`: "SOLIDWORKS kept the previous equation "<var>"= 100mm and did not take 73.5mm (a value the dimension can't have, such as 0?)", and the hint "Check the expression (units, quoted names, existing variables)": wrong, the same state. A new empty part's `equation_set` then gave the restart message. Proposed: the `VERIFY_FAILED` path tries one equation on a scratch part, or names the restart, before blaming the expression. Not reported `ok`.
2. In that state, before any write, `equation_list` reported wrong values with no warning: a global `= 60.4mm` read `"value":60`, `3.4mm` as 3, `2.5mm` as 2, and `"value":0` for every expression row. After a restart the same model reads 60.4, and the expressions their values. Reported `ok` while wrong. Proposed: `equation_list` warns when a global set to a number reads back another value, which also detects the state before the first write.
3. No tool exits SOLIDWORKS: the restart was `Stop-Process` from the shell, every document saved first, then `sw_connect launch:true`, which reported `"process":"a new one (before: pid 24492, ...)"` (S60 (c) held). Missing: an exit that refuses with a dirty document open.
4. S84, met again: `feature_mirror` of three features about the Right Plane warned "the copy's faces have 1.004 x the seed's area: it meets the body differently from the seed", on a mirror whose volume closed exactly against the hand figure (the seed side's volume and its two refilled holes, to 0.01 mm³).
5. Held: `feature_revolve` with `axis:{name:'Line1'}`, a profile side used as the axis, cut and boss, on a plane offset from the Top Plane, the faces checked coaxial with [0.866, 0, 0.5]; `asm_mate_add` distance with `minMm`/`maxMm` in a new configuration, read back "within the limits", created suppressed in the other configuration with no call; `feature_delete` `deleteChildren` with `deleteAbsorbed` and `deleteEquations`, its dry run naming the child first.
6. S81, met again: `doc_save` of an assembly warned "'…' was modified outside this server since its last change (by the user?)" after this server had saved two of its parts and nothing else had touched it.
7. Held: `model_measure` between two cylindrical faces of two components, picked by `at` with `tolMm` 0.3, gave `centerDistanceMm: 0` and the radial gap, which proved two holes made in two parts coaxial in one call.

Sorted into S92 (1, 2, 3), new; S84 (4), met again; S81 (6), met again. Not filed (5, 7): held, no item.

**2026-11-17: fillets and a trim cut on three parts of an assembly, edited in place**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. S81, met again: `doc_save` of the assembly warned "'…' was modified outside this server since its last change (by the user?)" after this server had saved three of its parts and the user had not touched SOLIDWORKS; the assembly was dirty only from their rebuild.
2. Held: `doc_activate {allowEdit:true}` on a part loaded only by an open assembly (`access: foreign`) adopted it with a backup, and `feature_delete` with `deleteEquations` then `feature_fillet` remade a fillet at the end of its tree under the old name; `face_list {near}` read the small face it had left open before and its absence after.
3. `feature_extrude` of a boss whose end lands coplanar with an existing face, so the cap merges into it, fails `VERIFY_FAILED: … no cap face at 12.2 mm along [0, -1, 0]` and is rolled back, though the boss is right. Worked round with `keepOnFailure: true` and `model_mass` before and after (+1 280.58, as by hand less what was solid already); two calls lost. Proposed: when no cap face is found, accept a face of the merged body lying in the cap's plane, or report the volume and say the cap merged.

Sorted into S81 (1), met again; S64 (3), part (m). Not filed (2): held, no item.

**2026-11-17: a part's two plates cut back by redrawing one sketch and shortening another, a fillet at the end of the tree remade**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. A rebuild warning on a feature far from the change was carried by no write's result. `dimension_set` of one sketch dimension, then a sketch redrawn (`equation_delete` of its one equation, `sketch_edit`, `sketch_delete` of all five segments, `sketch_add` of a closed polyline, `sketch_constrain`, `sketch_finish`) and `equation_set` binding the new dimension to the old global: none of these results named that a fillet at the end of the tree now had rebuild warning 13 (`swFeatureErrorFilletNoEdge`), one of its four edges lost; `equation_set` read `"volumeDeltaMm3":0` and the model's volume, nothing else. Only `model_review` showed it. The hand figure caught it first: +37.6 mm³ over it, one R5 edge of 7 mm. Reported `ok`, the result incomplete, not wrong. Proposed: a write that rebuilds compares the tree's rebuild errors and warnings before and after, and names each feature that gained one. Workaround: `model_review` after every sketch redrawn, before the next step; the fillet `feature_delete`d and remade by `at` on its four edges, -72.728 as first made (3 calls).
2. Learned: a sketch redrawn reuses the dimension names `D1@`, `D2@`... in the order the new dimensions are added, so an old name can point at another size: `D5@<sketch>` was the 12.2 bound to a global before, and a 20 after. Deleting the equation before deleting the geometry held, with no rebuild error 51; the new binding went to the name `sketch_constrain` returned for that step.
3. Held: `sketch_add` polyline `closed:true` of 8 points gave 8 lines with merged ends and no relations, then one `sketch_constrain` of 8 relations and 8 dimensions to the origin gave `fully` in 17.8 s; `feature_fillet` by four `at` points within 0.0012 mm picked the right edges on both sides of a mirror; `doc_activate {allowEdit:true}` on an assembly open and saved by the user, then `doc_rebuild` and `model_review` read no mate error.
4. Point 1 met again in the same session: a second redraw of the same sketch dropped the same fillet edge, again named by no write's result (`sketch_finish`, `equation_set`), again only by `model_review`. The fillet references a mirrored body's edge far from the sketch; `feature_fillet` by `at` on the same four points resolved three of the four edges to the same ids as before and the dropped one to a new id each time (`E53`, then `E60`).

Sorted into S93 (1, 4), new; S86 (2), met again. Not filed (3): held, no item.

**2026-11-17: one corner of a multi-edge fillet raised to its own radius, and a sketch dimension change on a part opened by the user**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. Missing tool: no way to change the edge set of an existing fillet. Two of a ten-edge constant fillet had to take a larger radius; it cost `feature_delete` (dry run, then real), `feature_rollback {before}` to the fillet's place, `feature_fillet` on the other eight, a new `feature_fillet` on the two, `feature_rollback {to:'end'}`: 6 calls where an edit of the fillet's edges (and a new one on the two) would be 2. Proposal: `feature_fillet {edit:"<name>", removeEdges, addEdges}` or a `feature_edges_set`.
2. Learned: `feature_fillet` by `at` on a point 0 mm from an edge picked that edge, as asked, but the point was the wrong edge (an 8 mm edge of a hex pocket beside the 6 mm corner meant). The call reported `ok` correctly. What caught it was `face_list {feature}` after: each new face's `axisOriginMm` and area set against the deleted fillet's faces, read before the delete (33.5 mm² against 69.9). Reading the old fillet's faces before a delete, and comparing axes after the remake, cost 2 calls and is the check that tells the edges apart; the volume alone could not, with no hand figure per edge.
3. Held: `dimension_set` of two sketch dimensions in one call moved a tilted strut's lower edge and left its upper edge to 0.0001 mm; `feature_rollback {before:true}` then a fillet inserted at the bar, then `{to:'end'}`, rebuilt every later feature with the final volume equal to the hand sum to 0.001 mm³, face count unchanged.

Sorted into S65 (1), part (g). Not filed (2, 3): the point given picked the edge asked, a lesson on reading the old faces before a delete (2); held (3).

**2026-11-17: a strip and its children deleted from a part, two horizontal holes cut, the holes' height to be driven by a new global**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. `equation_set` refused every equation in a part where the session's earlier calls had held: `FEATURE_FAILED: SOLIDWORKS rejected the equation "<name>" = 6mm, though the equation is valid: a global variable set to a number. SOLIDWORKS can come to refuse every equation, in a new part too, until it is restarted.` A batch of six, then one global alone, then one dimension equation (`"D2@<sketch>" = "ExtH" - 6mm`) all failed. In the same part, `feature_delete {deleteEquations:true}` had just deleted seven equations with no error. The diagnosis in the message was clear and nothing was half-applied. No open item covers it; the fork's own record names it only in a live-test note (a valid equation refused, passing alone after a restart). Not restarted: the user had sixteen documents open, so the dimension was left a plain value. Proposed: an item for it, with what puts SOLIDWORKS into that state if it can be found (here the process had run a long session with many `equation_set` and `feature_delete {deleteEquations}` across parts), and whether a document close and reopen clears it short of a restart.
2. Held: `feature_delete {dryRun}` then real, six features with `deleteAbsorbed` and `deleteEquations`, listed exactly the nine features and seven equations it then removed; the volume change matched the hand figure to the 23 mm³ a fillet left behind took.
3. Held: one sketch on a standard plane with two circles, `sketch_constrain` of six steps to `fully`, then `feature_extrude {cut, end:"through_all_both"}` cut both side walls of a hollow part at once: -145.267 against 145.27 by hand, four cylinder faces.

Sorted into S92 (1), new. Not filed (2, 3): held, no item.

**2026-11-17: a part's hole positions driven by globals after a restart, a tapered hollow part of drafted extrudes and cuts, mated in an assembly**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. The entry of 2026-11-17 ("a strip and its children deleted", point 1), met again and cleared: `equation_set` refused a batch of six (`FEATURE_FAILED: SOLIDWORKS rejected the equation "<name>" = 6mm, though the equation is valid …`) after the user said SOLIDWORKS had been restarted. It had not been since the failure: the process's start time (read outside the server) was 44 min before the first refused call, and `sw_status.recentOps` held those failed calls in the same process. Learned for the restart: `CloseMainWindow` on `SLDWORKS.exe`, with no document dirty, closed the window with no prompt but left the process running (no title, responding), most likely held by the COM references of the two `solidworks-mcp` processes `sw_status.otherServerPids` listed; ending the process, then `sw_connect {launch:true}`, gave `"process":"a new one (before: pid …)"`, and the same batch of six held at once, `volumeDeltaMm3: 0`. Proposed: `sw_status` names the process start time beside the PID, and a refusal of this kind names it, so "restarted?" is answered by reading, not by a shell; the refusal's hint may say that closing the window can leave the process alive under another server's references.
2. `feature_chamfer {type:"distance_distance", distanceMm:2, distance2Mm:3.464}` on six convex edges between a 3-wide face and a deep face, then the same with `flip:true`: both `VERIFY_FAILED` with the identical text "no chamfer face with legs 2/3.464 mm along edge E23 (found legs 2/3.011938 mm)", six edges each. `keepOnFailure` showed the chamfer face 30° from the narrow face, i.e. 3.464 on the 3-wide face both times: `flip` changed nothing. Swapping the values (`distanceMm:3.464, distance2Mm:2`, no flip) held, -2 081.668 against -2 081.73 by hand, each edge's legs named on its faces. Bears on S64 (j): there an `angle_distance` side was swapped per edge; here `flip` on a `distance_distance` had no effect at all, and the hint again pointed at the distances. Not reported as success.
3. `sketch_offset {segments:[Line1], chain:true, side:"inward"}` on a loop drawn by one `sketch_add` polyline `closed:true, construction:true` (6 lines): `INVALID_ARGUMENT: The segments form an open chain, which has no inside`. Passing all six segments without `chain` worked, and the offset lines came out regular, not construction (what was wanted). Either `chain` does not follow construction segments or the closing joint of a closed polyline is not merged for it.
4. Held: `feature_extrude {draftDeg:30, draftOutward:true}` on a 6-line outline converted from a face, boss and cut, volumes to 0.02 mm³ of hand figures; `feature_extrude {cut, sketch:"<used sketch>"}` reusing the sketch of a previous cut in the other direction; `sketch_start` on a cut's ceiling face (normal −Y) with `sketch_convert` of its face; one `equation_set` batch of 20 globals in a new part; `asm_insert` with `rotation` matching another component's transform read from `asm_component_list`, then three plane mates, fully defined; `asm_interference {components, includeCoincident}` naming the one touching pair.
5. Learned, the same session: `sw_connect {launch:true}` started SOLIDWORKS with no visible window (`MainWindowTitle` empty). The user, seeing none, started a second instance and opened an assembly there; the next `doc_open` of a part in the hidden instance came back `"readOnly":true` with `"the file is open elsewhere (sharing violation)"`, and `sw_status` listed only the hidden instance's documents, nothing of the other process. The warning was clear; what was missing was any sign that a second `SLDWORKS.exe` was running. Workaround: the hidden instance's documents closed (none dirty), its process ended, `sw_connect` attached to the user's (`"process":"a new one (before: pid …)"`), then `doc_activate {allowEdit:true}` on the user's word. Proposed: `sw_status` lists every `SLDWORKS.exe` with its start time and which one the server is attached to, and `sw_connect {launch:true}` shows the window (or says it is hidden).

Sorted into S92 (1), new; S64 (2, 3), parts (n) and (o); S89 (5), met again. Not filed (4): held, no item.

**2026-11-17: two assemblies re-linked after their parts were moved into a subfolder**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. Missing tool (bears on S65): no call repoints an assembly's component references to a new folder. Workaround that held: `doc_open {readOnly:true}` of the assembly listed every missing path in `missingReferences` (16 of 20, then 4 of 28 for the parent); `doc_close`; `doc_open {readOnly:true}` of each moved part (16, then 4, one call each); the assembly opened again editable with no load warning, `model_review` 0 errors, `doc_save` in place, and `asm_component_list {allLevels:true}` read every path in the new folder. 24 opens for 20 parts; a `doc_relink {from, to}` or `doc_open {searchFolders}` would make it two calls.
2. Learned: an assembly opened read-only with missing references reads `dirty: true` at once, with no change made; `doc_close` then discards silently, as it says. Closing it also closed a reference opened with it (a warning names it), so a part needed later must be opened on its own.

Sorted into S65 (1), part (h). Not filed (2): SOLIDWORKS' own behaviour on a read-only open with missing references, and the warning said it.

**2026-11-17: a turned printed part with two swept internal threads (one tapered), a two-part assembly**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. S58 (b)'s state, met again twice. (a) On a new empty part, the first `equation_set` (a batch of 37 global variables) failed `FEATURE_FAILED: SOLIDWORKS rejected the equation "<name>" = 59.614mm, though the equation is valid`; one alone failed the same. SOLIDWORKS closed until no process was left, `sw_connect {launch:true}` gave "a new one (before: pid …)", and the same batch passed. (b) About 30 minutes and some 80 calls later, after a `feature_delete {deleteAbsorbed, deleteEquations}` of a sweep, a `feature_rollback` to before the next feature, a new profile sketch and sweep inserted there, and that sketch renamed to the deleted one's name: every equation on that sketch's dimensions failed `FEATURE_FAILED` (a plain `30.47039mm` too, and after a second rename to a new name), `"Above" = 4mm` on an existing variable passed, and `"D1@<sketch>" = "ZWindow"` on another sketch, an equation it already had, failed `VERIFY_FAILED: … the equation evaluates to 0` and was rolled back. `equation_list` then read every value wrong: `59` for `= 59.614mm`, `0` for each variable defined from others. A save, a restart (new PID) and a reopen cleared it; the same four equations then passed. Proposal: `equation_list` and `equation_set` flag this state when a global variable set to a constant reads back another value, and name a restart then, before the next call is spent on syntax.
2. Learned, `feature_sweep` along a tapered `feature_helix`: the profile is carried without tilting with the taper, so a profile placed off the helix's start, above or below it, gives a thread whose depth is off by that height × tan(taper). A ridge profile hung about 1 mm below the start came out about 0.03 deep against the taper, 120 mm³ on one thread; drawn with each point's radius on the taper, it matched. Reported `ok` both ways, rightly: the geometry is SOLIDWORKS'. Proposal: one line in `feature_sweep`'s or `feature_helix`'s description ("a profile off the start of a tapered helix: draw its points on the taper").
3. `feature_sweep`, merged, same profile and helix: at the end of the tree it said "the start face is 2.103 mm², but the profile sketch encloses 2.113 mm²: the rest lies inside the existing body"; inserted before the rollback bar it said "(SOLIDWORKS may have used only some of its contours)" for the same geometry. The S64 (g) let-off does not seem to apply to a sweep inserted mid-tree. The result was right both times.
4. `feature_delete` of a sweep reported "'<revolve cut>' now has rebuild error 51 (swSketchErrorExtRefFail)" for the next feature, whose sketch is on a standard plane with the origin only; after the sweep was re-made before it, `model_review` read no error. Whether the error was real while it lasted is not known.
5. `body_list`'s `box` for a part with swept threads read Y -2.03 to 104.80 while `model.box` in every feature result read 0 to 102.89, the part's real extent (the sweeps were trimmed at both ends). It looks like the B-spline faces' control-point box. Read `model.box` for extents.

Sorted into S92 (1), new; S94 (2), new; S64 (3), part (p), S64 (g) again; S84 (4), met again; S52 (5), met again.

**2026-11-17: a turned printed part with a flange and a swept internal thread, rebuilt from a script**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. S89, met again. SOLIDWORKS started by an earlier session's `sw_connect {launch:true}` (after a restart for S58 (b)) was still running and responding, with no main window title, when the next session's server started. `sw_status` and `sw_connect` both gave `NOT_CONNECTED: SOLIDWORKS is running (pid …) but can't be reached over COM: it may still be starting, or it runs with different privileges …`, and no other `solidworks-mcp` process was running. Workaround as in S89: the user's word, the process ended, `sw_connect {launch:true}` gave a new pid and attached. A tell the hint could use: a process with no main window and no other server alive is S89's case, never "still starting".
2. Learned, `feature_helix` start azimuth. Same inputs as a helix built earlier today (a circle at the origin on a planar face with normal +Y, frame xAxis [1,0,0], yAxis [0,0,-1]; `height_pitch`, `clockwise:true`, `startAngleDeg` 0): that one started at +Z, this one at -X (`startMm` [-29.25, …, 0], `profilePlaneNormal` [0,0,1]). The description says 0 is at Z for a top-like sketch. The part had no phase to keep, so the profile went on the plane the result named and the volume matched. The result's `startMm` is what to read, not the description. Proposal: find what sets the start (the circle's start point?) and say so in the description, or make `startAngleDeg` measured from a stated axis whatever the circle.
3. Learned, `feature_extrude {cut, end:"through_all"}` from a sketch on the bed plane, for two holes in a flange under a part that steps out above it: it cut on through the step-out (-193.2 against -61.6 for the flange alone), reported `ok`, rightly. A blind cut to the flange's thickness gave the figure, with the check line "no floor at 5 mm: the cut broke out of the body before its end", which read well. No server change.
4. Entry of today ("a turned printed part with two swept internal threads"), point 5, met again: `body_list`'s box read Y to 99.86 where `model.box` read 97.954, the swept thread trimmed at the top. Read `model.box`.

Sorted into S89 (1), met again; S94 (2), new; S52 (4), met again. Not filed (3): the cut went through as asked, and the entry says no server change.

**2026-11-17: a printed part with a plate tilted 20°, holes and a notch sketched on the tilted face, one mirror, driven by global variables**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0), started by `sw_connect {launch:true}`.

1. S64 (l), met again: `sketch_add` of a closed 4-point polyline on a planar face tilted 20° from vertical (with one converted, construction edge in the sketch) read `"status":"closed","closedContours":1,"regions":0`. The `through_all` cut from it removed -2 277.150 mm³, the hand figure exactly. Not reported `ok` while wrong; the region count only.
2. S84, met again in another tool: `feature_extrude {cut, depthMm:4, direction:"+x"}` from a standard plane through a 4 thick wall, the depth equal to the wall on purpose, said in `checks` "no floor at 4 mm: the cut broke out of the body before its end (D1@... reads 4 mm)". The volume matched (-45.804). Right result, worded as a fault; a blind cut whose depth equals the material it crosses could say "through: the end lies on the far face".
3. Held, for the next session: `sketch_start` on a tilted face returns a frame whose origin is the part origin projected onto the face; `{name:"origin"}` in `sketch_constrain` then dimensions from that projection (a horizontal 37.5 along the face's x, which was model Z). `sketch_convert` of the face's bottom edge, `sketch_construction_set`, and a linear dimension from a circle centre `{at}` to that converted line placed the holes; they followed the face at a second set of variables (tilt 20 to 15, the plate moved 4 forward). `relation:"vertical"` between two circle centres given by `{at}` worked.
4. Held: an angular dimension of 110° and of 70° at a real corner, `textAt` inside the interior sector, came back as asked (S82 not met); `equation_set` on an angular dimension with `90deg + "Tilt"` and `"Tilt" = 20deg`, and `tan("Tilt")` in a length equation, both evaluated in degrees.
5. Held: `feature_chamfer {type:"equal"}` on four circular hole edges on a tilted face, `checks` naming each edge's two faces with their own normals (S64 (k) not met: a cylinder and a plane), -230.383 as figured; both returned legs (`D1`, `D3`) driven by one expression each (S64 (i)'s workaround). `feature_mirror` of three cut features about the Front Plane: "instance faces 7/7", no area line (S84 (a) not met).

Sorted into S64 (1), met again; S84 (2), part (c). Not filed (3, 4, 5): held, no item.

**2026-11-17: a read-only check of a printed part driven by global variables, against the script it was rebuilt from**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. `dimension_list` marks every dimension an equation drives `driven: true` (38 of 42 here), and only the four set as plain values (two hole diameters, one 45° angle) without it. Its description says the flag is for reference dimensions, so the result reads as 38 reference dimensions in a part whose sketches are all fully defined. Reported `ok`; the values were right. Bears on the closed item where SOLIDWORKS' `swDimensionDriven` for an equation-driven dimension was met in `dimension_set`; earlier entries read `driven:true` as "an equation drives it". Proposal: two fields, `reference` (a true reference dimension) and `equation` (the equation's text when one drives it), or the description changed to say what the flag means.
2. Held: `doc_open {readOnly:true}`, `model_review`, `equation_list`, `body_list`, `feature_list`, `face_list` by surface type (axes, cone apex radius and half angle read straight off), `edge_list {ofFace, loop}`, `model_measure` between two parallel tilted faces, `doc_close` with no prompt: thirteen calls for a full interface check, none wasted.

Sorted into S95 (1), new. Not filed (2): held, no item.

**2026-11-17: a printed strap-and-tab part, one profile of lines and two concentric arcs extruded, a cut, a full round fillet and a fillet, driven by global variables**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. Held, first use in these findings: `feature_fillet {kind:"full_round"}` with `faces`, `centerFaces` and `faces2` each one `{at, type:"face"}` (the two side faces 15 apart and the end face between them): one cylindrical face r 7.5, `checks` "round face r 7.5 mm", -120.714 mm³ as figured, and it followed a second set of variables (side faces 18 apart, r 9) with no rebuild warning. Its result carries no dimension, rightly: the radius is the width's.
2. Held: `sketch_add` of two arcs given by the same `center` merged the second's centre onto the first's ("Arc2 centre merged onto [0, 8.5] (Arc1 centre)"), so the arcs were concentric with no relation asked; a 10-segment profile then took 15 relations and 5 dimensions in one `sketch_constrain` to fully defined, each step verified (19 s).
3. Held: `feature_extrude {cut, end:"through_all", direction:"-z"}` from the Front Plane into a part lying wholly at Z <= 0, -118.791 as figured; a 9-row `equation_set` driving sketch, extrude and fillet dimensions, `volumeDeltaMm3: 0`, and a 7-row second set returning the figured volume to 0.001 mm³ (S7's usage: `model.bodies` read in the result, 1).

Not filed (1, 2, 3): held, no item.

**2026-11-17: a flat printed plate with holes, two windows and two ribs, one mirror, driven by global variables**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. S64 (i), met again (one line, as this day's earlier entries): an equation on `D1` of a `feature_chamfer {type:"equal"}` left `D3` at its old value at a second set of variables, +11.272 mm³ against the hand figure, `equation_set` ok with no warning; driving `D3` too gave the figure. The workaround is not on a `Usage` line, so a session reading only those does not meet it.
2. Held: a centre rectangle drawn at [0, 0] on the Top Plane came out coincident with the origin (`sketch_constrain` said "already held"); `relation:"horizontal"` and `"vertical"` between a centre point `{at, type:"sketch_point"}` and `{name:"origin"}`, and a `vertical` dimension from the origin to a line, each verified; a 26-row and a 24-row `equation_set` in one call each, the 24 driving dimensions with `volumeDeltaMm3: 0`; `feature_fillet` and `feature_chamfer` by `{at}` on 4 to 8 edges, each to the figured volume.

Sorted into S64 (1), met again. Not filed (2): held, no item.

**2026-11-17: three printed parts of a box and its lid, driven by global variables: walls, corner bosses as arc-and-tangent-line profiles, a mirror, and a lid variant made from a copy of the first lid**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. S64 (l), met again, on two parts: `sketch_add` on a planar face of two closed profiles, each a 3-point arc of 270° and an open 2-segment polyline whose ends merged onto the arc's ("endsMerged":4), read `"closedContours":2,"regions":0`, and again at `sketch_finish`. The boss from it (+5 545.081 mm³) and the cut (-137.847) were the hand figures exactly. The region count only.
2. S84, met again: `feature_mirror` of four features (two boss profiles, a pad, two holes) about the plane of symmetry of a symmetric box, `checks` "the copy's faces have 1.021 x the seed's area: it meets the body differently from the seed", and of two cuts on a plate, 1.003 x; "instance faces 8/8" and "7/7", the volumes exact (+4 959.740, -186.102). Right results worded as faults. And as this day's earlier entry, point 2: a blind cut of depth equal to the wall it crosses said "no floor at 2 mm: the cut broke out of the body before its end", the volume exact.
3. `sketch_constrain {relation:"concentric"}` between a sketch circle and a model circular edge `{at, type:"edge"}` lying in the sketch's face: `checks` "geometry not checked (model geometry, or a segment of a non-parallel sketch)", relation added, `ok`. It was right (read after the cut by `face_list {surface:"cylinder", radiusMm}`, the axes on the edges' centres), but the check is the one the session needs most for a relation to a model edge. Proposal: for a circular edge parallel to the sketch, the check reads the edge's centre and radius against the sketch circle's centre.
4. Held, a variant part from a copy in 12 calls: `doc_save {mode:"copy"}` of an owned part, `doc_open` of the copy (owned, editable), `feature_delete {deleteAbsorbed:true, deleteEquations:true}` of a cut (its sketch and four equations listed and gone, +3 578.470), `equation_delete` of the global variable no equation then read, `feature_rollback {to, before:true}` before the last fillet, a new sketch and cut inserted there, `feature_rollback {to:"end"}`: the fillet back, the volume as figured (-23.177 on the roll forward), `model_review` clean at both sets.
5. Held: `feature_rollback` before a through-all cut that had also cut material a later feature was planned to remove, a cut inserted above it, and `to:"end"`: the roll forward's `volumeDeltaMm3` read the through-all cut's own share (-48.255), so the reorder was checked against the hand figure with no extra call.

Sorted into S64 (1), met again; S84 (2), met again; S96 (3), new. Not filed (4, 5): held, no item.

**2026-11-17: a printed plate with two walls standing off it in an L, a boss and its bore, four through holes, four countersunk holes in the walls by chamfer, a mitred root fillet, driven by global variables**

Build `0.1.0-sw2023-20261117-012659+098a10b`, SOLIDWORKS 2023 (31.3.0).

1. `feature_fillet` r 3 on two concave edges at right angles, each where a wall meets the plate, meeting in a corner whose third edge (the walls' own inside corner) is not filleted: `volumeDeltaMm3` +470.443 against +470.609 figured, which a second kernel gives exactly; at a second set (r 4) the part read -0.237 against the figure. The faces are the mitre the figure assumes: each round's area is its full length's less 9(π/2 - 1) = 5.137 mm², read 5.137 and 5.132. So the 0.166 (2 ppm of the part) is SOLIDWORKS' own volume of that corner, and every other feature of the part read its figure to 0.001. Reported `ok`, rightly. Lesson for the next session: a hand figure held to 0.001 mm³ misses by a few tenths at a fillet-to-fillet corner; tell a shape fault from it by the rounds' areas (`face_list {surface:"cylinder"}`), not by the volume alone. No open item covers it.
2. `material_list {filter}` with no match returns `"materials":[]`, `"databases":[]` and a warning naming the closest names. Since `databases` lists only the databases the filter reaches, a miss does not show which databases were read, so a caller cannot tell from it that a custom database was searched before calling a material missing (here a custom database is on the machine and was not named). Reported `ok`. Proposal: on a miss, `databases` lists every database searched, with its count, as a call with no filter does. No open item covers it.
3. S64 (i), the workaround held from the start: an equal chamfer of 2 mm on four circular hole edges (two on a face normal +Z, two on one normal +X), both `D1` and `D3` driven by one expression in the same `equation_set`; the second set (legs 2.25) read the figure. `checks` named each edge's two faces and 45° on both, the volume -146.608 as figured.
4. Held: a global variable written `( "A" + "B" + "C" + abs( "A" - "B" - "C" ) ) / 2`, a max with no IIF, evaluated on both branches across two sets; a sketch on a face whose frame came back with sketch x along model -Z (`faceBoundsMm` [-100, 4, -5, 35]), circles placed in those sketch coordinates and dimensioned from `{name:"origin"}`, each verified; 30 dimension equations in one `equation_set`, `volumeDeltaMm3: 0`.

Sorted into S97 (2), new. Not filed (1, 3, 4): SOLIDWORKS' own volume at a fillet-to-fillet corner, reported `ok` rightly, a lesson (1); S64 (i)'s workaround and the rest held (3, 4).

**2026-11-17: a printed bracket of one extruded profile, a through hole and a concentric counterbore sketched on the same face, one mirror, driven by global variables**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. S64 (l), met again, and narrowed: on one planar face, `sketch_add` of a circle Ø3.2 read `"closedContours":1,"regions":1`; after the through cut from it, `sketch_add` of a concentric circle Ø6.5 on the same face, enclosing the new hole's edge, read `"closedContours":1,"regions":0`, and again at `sketch_finish`. The blind cut from it (-50.281 mm³) and the mirror after were the hand figures exactly. So the under-count is met when the region the contour closes holds an inner loop of the face: S64 (f)'s rule counts a region only when every edge lies on the sketch's own contour, and the hole's edge is a model edge. Proposed for (l): a model edge that is an inner loop of the face, wholly inside the contour, does not disqualify the region. The region count only; nothing reported `ok` while wrong.

Sorted into S64 (1), met again.

**2026-11-17: a printed C-profile part, two bands off its side face, two hole pairs and two rectangular slots cut, two fillets and a countersink chamfer, driven by global variables**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. S80, met again, here with the coordinates kept: `sketch_add` of a `rectangle` by corners on a planar face, its two short sides on the face's boundary edges, returned `relations` "coincident: a model edge, Line1 start" and "coincident: a model entity, Line3 end" (a vertex); `sketch_info` read the corners as drawn, nothing moved. The next `sketch_constrain` horizontal dimension from `{name:"origin"}` to a corner was refused: "would over-define the sketch (SOLIDWORKS made it a driven reference dimension); it was removed", no step applied. The relations were what the part wanted (the band follows the base's edges) and were kept: one length dimension then fully defined it, and it held at a second set of the variables. The same on the second band (both ends on edges). So the auto relations are sometimes wanted: a proposal for S80's fix, an option to keep or drop relations to model geometry, with the result naming them as now. Reported `ok`, and the refusal was clear.

Sorted into S80 (1), met again.

**2026-11-17: an existing printed bracket's copy edited: its base made wider on both sides of its sketch plane, a gusset mirrored about a new plane, two fillets, driven by global variables**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. **Missing: a change to an existing extrude's end condition.** A base extruded blind from a standard plane had to grow on both sides of a plane 22 from its sketch plane. `feature_extrude` makes a new extrude only (blind, through all, mid plane, a direction); nothing changes an existing one's end condition, gives it a second direction or an offset start, and `dimension_set` reaches only its depth. Workaround: the same consumed sketch extruded a second time, `direction:"reverse"`, its depth driven by an equation: one more feature for one function. Proposed: an `edit` on `feature_extrude`, as `feature_chamfer` has, taking `end`, a second direction's depth, and a start offset.
2. **A dimension's entities are not given.** `sketch_info` and `dimension_list` returned two dimensions of 6 mm in one profile sketch (`D1`, `D2`) with no word of which segment or points each measures; telling the web's thickness from the flange's took a `dimension_set` probe and a hand-figured volume (+2 298.222 for one, +4 224 expected for the other). Proposed: each dimension in `sketch_info` (and `dimension_list {sketch}`) names its kind and the entities it measures (`Line6`-`Line8`, horizontal).
3. **`feature_extrude` of an already consumed sketch: the result names the shared sketch, and the delete calls its copy unplanned.** The result read `"consumedSketch":"<the profile sketch>"`, while `feature_list` then showed the new feature's child as `<the profile sketch><3>`, a derived copy SOLIDWORKS makes for a shared sketch. Deleting a first such extrude (made at the tree's end by mistake) warned `SOLIDWORKS also removed '<the profile sketch><2>' (absorbed by ...), which was not planned.`: the copy the server's own extrude had made. Nothing was lost (the volume came back exactly). Proposed: the extrude result names the derived copy when the sketch was already consumed, and the delete's dry run lists it as absorbed, not unplanned.
4. **Lesson: `feature_mirror` and `feature_fillet` read exactly against the hand figures** on a part edited in place: a 3-face gusset mirrored about an offset plane +4 960.000, two root fillets R5 (one stopping at the gussets' inner faces) +518.263, four corner fillets by a `{where:{curve, parallelTo, lengthMm, extreme}, expect:2}` query twice -128.761. The `equation_set` batch of eleven new globals and nine existing dimensions in one call held (+5 465.378 as figured), and so did the second set of nine variables (+20 419.903) and the set back.

Sorted into S65 (1, 2), parts (i) and (j); S85 (3), met again. Not filed (4): held, no item.

**2026-11-17: read-only checks of rebuilt parts and an assembly**

1. **`doc_open` with `readOnly: true` reports the document as `access: "owned"`** and says this server may edit it. A read-only check opened six parts and an assembly so, and wrote nothing only because its brief said so: the result invites an edit the open was meant to rule out. No open item names it (grep of `open_items.md` for readOnly / owned). Proposed: a read-only open reports its own access (`readOnly`), and the edit tools refuse on it with NOT_OWNED's hint.

Sorted into S98 (1), new.

**2026-11-17: a weldment profile made from a vendor's DXF of an aluminium extrusion section, for a weldment frame**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. **`sketch_import` of an R12 DXF whose geometry sits in a BLOCK placed by one INSERT** (ENTITIES holds only the INSERT at 0,0, scale 1): `FEATURE_FAILED: The sketch from '...' has no segments; it was removed. Hint: Check the drawing's layers and units.` The hint points at layers and units; the cause is the block. Workaround: the block's 106 LINE and 8 ARC entities written out flat into ENTITIES by a short script; the import then read `114 segment(s) ... 8 arc, 106 line` and a 100 mm extrude of it gave `volumeDeltaMm3` 29 998.945 against 29 998.9 figured from the DXF's loops (net 299.989 mm²). Proposed: explode INSERTs on import (or say the drawing holds only block references). No open item covers it.
2. **`sketch_edit` refuses an imported sketch**: right after the import (sketch renamed by `feature_rename`, its test extrude deleted with `feature_delete`, the sketch kept, not suppressed, `feature_list` showing it as `ProfileFeature` with parent Front Plane), `sketch_edit` twice: `FEATURE_FAILED: SOLIDWORKS did not open sketch '<name>' for editing. Hint: It may be suppressed, rolled back or derived`. None of the three held. So the 114 segments could not be fixed or dimensioned and the sketch stays under-defined. Not probed whether the rename (a name starting with a digit) or the import is the cause. No open item covers it.
3. **Missing: saving a part as a library feature part (.sldlfp)**, which is what a weldment profile is and what `weldment_member` reads (`<weldment profiles>\<standard>\<type>.sldlfp`, sizes as its configurations). `doc_save` refuses any extension but the native one ("doc_save writes native .sldprt files"), and `model_export` has no such format, so a custom profile cannot be made end to end through the server: the user had to Save As by hand and add the folder to File Locations. Proposed: `doc_save` takes `.sldlfp` for a part (SaveAs3 to that extension), and `weldment_member` (or a small tool) can add a profile folder to the Weldment Profiles file location. No open item covers it.
4. **`weldment_member` with a custom profile fails, cause not found**: a library feature part saved by hand from a part holding one imported profile sketch (point 2's, 4 closed contours, 114 segments, under-defined), in its own standard folder under an added Weldment Profiles location, size as its one configuration. The lookup found it (no "No profile" error). On a 100 mm line on the Front plane: `VERIFY_FAILED: weldment_member: 'Weldment' was created but has no faces ... Hint: The segments must form a path a profile can follow`; on a new line on the Top plane with `keepOnFailure`: `FEATURE_FAILED: SOLIDWORKS created no feature (the API returned nothing)`. A built-in square tube on the first line worked (13 369.911 mm³, as figured). So the path is fine and the hint misleads; whether the profile file or the server's insert is at fault is not yet known. Also: `doc_open` refuses `.sldlfp` ("can't open '.SLDLFP' files"), so the profile could not be read back through the server. No open item covers it.

Sorted into S99 (1, 2), new; S100 (3, 4), new; S91 (4), its cause found by the entry of 2026-11-18.

**2026-11-18: reading a hand-saved weldment profile (.sldlfp) that would not sweep, read-only**

1. **The likely cause of the previous entry's point 4, found by reading, not yet proved.** `feature_list` on the open library feature part: `LibFeat1` (type `LibraryFeature`) with the profile sketch as its child, and the References folder empty. A built-in profile shipped with SOLIDWORKS 2023 (`iso\square tube.sldlfp`, opened by the user, which sweeps on the same path) shows its sketch at the top of the tree, marked L, with a plane and a sketch point under References and no `LibFeat1`. `sketch_info` on the custom profile: 114 segments, 4 closed contours, 0 open, 4 regions, so the sketch itself is not the fault. The custom file is being saved again with only the sketch selected; a sweep after that settles it. The hint "The segments must form a path a profile can follow" misleads here: the path was fine. Proposed: `weldment_member`, when the profile it found holds no top-level sketch (or its sketch sits inside a library feature), say so in place of the path hint. No open item covers it.
2. Held: `feature_list`, `config_list`, `sketch_info` and `feature_info` read a document the user had open (foreign, not adopted) with `doc` given, no edit asked. Still missing: `doc_open` of a `.sldlfp` (previous entry, point 4), so the built-in profile had to be opened by the user for the comparison.

Sorted into S100 (2), new. Not filed (1): its likely cause was wrong, as the next entry's point 3 says (filed into S100), and its path hint is S91's.

**2026-11-18: a custom weldment profile with one size made to work, and why `weldment_member` cannot reach it**

Build `0.1.0-sw2023-20261117-012659+098a10b`.

1. **Cause of the 2026-11-17 entry's point 4, proved: the folder layout of a profile with one configuration.** SOLIDWORKS reads a library feature part with several configurations at `<standard>\<type>.sldlfp` (type = file name, size = configuration), as the shipped profiles are, but one with a single configuration only at `<standard>\<type>\<size>.sldlfp` (type = subfolder, size = file name). A one-configuration profile placed directly in the standard folder is ignored: the Structural Member PropertyManager lists no Type, and clicking the path then raises "`<standard>\.sldlfp` was not found"; `InsertStructuralWeldment5` with its explicit path made no member, and `weldment_member` reported `VERIFY_FAILED: 'Weldment' was created but has no faces ... Hint: The segments must form a path a profile can follow`, a hint about the path when the profile was the fault. Moved into `<standard>\<type>\<size>.sldlfp`, the same file swept by hand at once, 29 998.945 mm³ on 100 mm = its area × length. **Missing: `weldment_member` resolves only `<standard>\<type>.sldlfp`** (`WeldmentService.Profile`: `Directory.GetFiles(stdDir, "*.sldlfp")`, size from `GetConfigurationNames`), so it cannot use this layout. Proposed: resolve `type` as a subfolder too, sizes from its file names, and pass that file's configuration; and refuse a one-configuration file found directly in a standard folder, naming the layout, instead of inserting. A shipped profile copied in under another name worked in both places, so only the layout decides.
2. **A subfolder of a standard folder is a Type to SOLIDWORKS.** A `ref` subfolder beside the profile made the UI list `ref` as the only Type. The server's resolution is unaffected; a note for whoever lays profiles out.
3. **The 2026-11-18 read-only entry's point 1 was wrong.** `feature_list` on a library feature part shows its marked sketch inside a `LibFeat1` of type `LibraryFeature`; the FeatureManager shows the sketch at the top level marked L and no `LibFeat1`. Taken as the fault, it cost two hand re-saves (Dissolve Library Feature, Add to Library). Proposed: `feature_list` says the wrapper is internal, or lists the sketch as the library feature it is.
4. **`doc_save` of an adopted library feature part reported success and the profile sketch was gone on reopening.** On a copy of a shipped profile, adopted by `doc_activate {allowEdit:true}` after the user opened it: its configuration table deleted (`feature_delete`, one table refused "Could not select"), `config_add` and three `config_delete`, `sketch_edit` of its profile sketch, `sketch_delete` of all 16 segments, `sketch_add` of 112, `sketch_finish` (112 segments, 4 closed contours), `doc_save` (`savedTo` the .sldlfp, 41 145 bytes against 74 903 before), `doc_close`. Reopened by the user: no profile sketch, `LibFeat1` with no children. Not known which step dropped it; nothing reported a fault. A `feature_list` after the save would have caught it before the file was closed.
5. **`sketch_add` of 112 entities (106 lines, 4 arcs, 2 circles) took 183 s in a library feature part and 254 s in a new part**, `TIMEOUT` at 50 s both times, completed later (`sw_status` `lateCompletions`, succeeded). About 1.6 to 2.3 s an entity; a hand-sized sketch would need a batch path or a longer limit for large adds.
6. Held: `feature_sweep` of a 4-contour profile along a 100 mm line read exactly profile area × length (29 998.945 = 299.989 × 100); `weldment_member` with a shipped profile copied into a custom standard folder, under its own and under another file name, made the member at once (13 369.911 mm³).

Sorted into S91 (1), the item made from it; S100 (3, 4), new; S101 (5), new. Not filed (2, 6): a note on how SOLIDWORKS reads a profile folder (2); held (6).

**2026-11-18: scenario test of build 20261118-060615 (S91)**

Build `0.1.0-sw2023-20261118-060615+ab34750` (`bin\0.1.0-20261118-060615`).

1. **S91, proof held.** A custom one-size profile laid out as `<standard>\<type>\<size>.sldlfp`, in a profile folder already registered in SOLIDWORKS, used as it is: `weldment_member` along a 100 mm line, `size` typed `"20x40"`, read `profile` `<standard> / <type> / 20 x 40` with the size file as `profilePath`, 1 member, 29 998.945 mm³, the same as that profile swept by hand in the 2026-11-18 entry's point 1. Along a closed 300 × 200 rectangle with mitered corners: 4 members, lengths 320 and 220, one body each. A wrong type was refused listing the subfolder type, a wrong size listing `20 x 40`. A copy of the same file put directly in the standard folder (removed afterwards) was refused `INVALID_ARGUMENT` "has one configuration ... would make no member", the hint naming `<standard>\<name>\<size>.sldlfp`; `feature_list` afterwards showed no feature added. A shipped iso `square tube 40 x 40 x 4` in the same part still worked (53 479.645 mm³ on 100 mm).
2. **"No profile" lists a profile the server refuses.** With that one-configuration copy in the standard folder, a wrong `type` was refused with "Profiles: <the copy's name>, <the subfolder type>". The copy is offered as a type although the next call with it is refused. Proposed: leave a one-configuration file in the standard folder out of the list, or mark it ("not usable: one configuration").
3. Lesson for callers: `weldment_member` takes a `SketchN` number for the profile sketch it brings in (shown under the member as the library sketch's name), so the next `sketch_start` returned `Sketch3`, not `Sketch2`. A call guessing `sketch:"Sketch2"` was refused `ENTITY_NOT_FOUND`: use the name `sketch_start` returned.
4. Held in the short checks: part A read-only with a forced rebuild 174 346.977 mm³, 221.42 g PETG; STEP export and re-import still 16 surface bodies (S5, met again); drawing at 1:2 with both sections (1 and 3 hatched faces); the bore chamfer on a copy of the machined part −134.041 mm³ with no warning; hinge assembly interference 0 at its saved position; the hand-mated assembly 2 mates without error, 127 402.659 mm³, shaft 60 → 80 → 60 with ±6 283.185 mm³ and mates still clean, closed without saving.

Sorted into S102 (2), new; S5 (4), met again, the rest of the regression held. Held: S91 (1), closed. Not filed (3): a lesson for callers, `sketch_start` returns the sketch's name.

**2026-11-18: a weldment frame of 16 members in one custom profile, from five path sketches on offset planes, every dimension driven by global variables**

Build `0.1.0-sw2023-20261118-060615+ab34750`.

1. **`weldment_member` on a sketch whose lines run in two directions and do not touch fails with the path hint.** One 2D sketch of four lines, two vertical and two horizontal, no line touching another, all segments by default, `corner:"none"`: `VERIFY_FAILED: weldment_member: 'Weldment' was created but has no faces, so it changed no geometry. Rolled back: deleted Weldment. Hint: The segments must form a path a profile can follow (no zero-length or overlapping lines).` The same sketch with `segments:["Line1","Line2"]` (the two parallel lines), then `["Line3","Line4"]`, made both members at once, volumes exact. Likely cause: SOLIDWORKS takes a group of segments only when they are contiguous or all parallel. Proposed: the server splits the segments into groups by that rule (one group per parallel set, as groups of one feature), or the hint names the rule. Bears on S91's hint point, met again with another cause.
2. **The result does not say which way the profile lies.** `rotateDeg` 0 on vertical lines in a sketch on a Right-offset plane put the section's long side along the sketch normal; 90 put it in the plane, the same for horizontal lines there and in Front-offset sketches; a Top-offset sketch needed 0 for the long side vertical. Found only from `model.box` and `body_list` boxes, one undo. Proposed: each member in the result gives its section's extents along the model axes (or the long side's direction), so a wrong rotation shows in the call that made it.
3. **`material_list` lists one database twice**, under its short (8.3) path and its long path, so every row comes twice (`filter:"606"`: 24 rows for 12 materials, `databases` two entries of 259 each). New; no open item covers it.
4. **`model_review` lists 8 under-defined profile sketches for 9 member features** (`2040 profile` to `2040 profile7`, info). The profile sketch is an imported DXF (S99: it cannot be opened to be defined), so the info is expected; the count one short is not explained. Not probed.
5. Held: `equation_set` with 43 rows in one call (5 reference-plane offsets, 38 sketch dimensions), `volumeDeltaMm3` 0; a Front-offset plane made with `offsetMm:-590` reads its dimension as 590 and an equation drives it; the second set of three globals +194 993.145 = 650 mm × the section area, bodies 16 and 114 faces each before and after, and back to the first volume exactly; `doc_undo` of one member feature removed it with its profile sketch and its internal plane; `feature_rename` of finished features while another sketch was open; `model_cut_list {update:true}` 9 items, `TOTAL LENGTH` 12950, every body once; S91's layout, nine members in one session.
6. **Missing: a tool to hide or show reference geometry and sketches.** At the end of a part the owner wants every reference plane, path sketch and structural member's profile sketch hidden; no tool does it (`view_screenshot`'s `hidePlanes`/`hideSketches` only hide them for the picture and restore them after), and `vba_run` was off. Left to the owner by hand: 5 planes, 5 path sketches, 9 profile sketches. Proposed: a `feature_visibility {features:[...] | kinds:["plane","sketch","profile_sketch"], show:false}` that hides by name or by kind (a structural member's profile sketch as a kind of its own), verified by reading each feature's visibility back; or a `hide` option on `doc_save`. No open item covers it.

Sorted into S103 (1, 2), new; S104 (3), new; S105 (6), new. Held: S91 (5), closed. Not filed (4): the profile sketches' info is expected (S99, an imported sketch cannot be defined), the count one short not probed.

**2026-11-18: a two-sheet A3 drawing of a 16-member weldment part: three views at 1:10, nine dimensions, lettered members, notes, an iso view and its cut-list table**

Build `0.1.0-sw2023-20261118-060615+ab34750`.

1. **The overlap checks pass a note laid over a table and over another view's geometry.** `drw_table_add {kind:"cut_list", atMm:[408,285]}` returned the rows but no extent; the table at the default template came out about 201 × 71 mm (sheet 211..412 × 214..285), over a side view at 179..251. A 145 × 118 mm note added after it at [238,222] read `"clear of the border, the title block and the other annotations"`, while it lay across both the table and the side view's members; only the PDF showed it. Proposed: `drw_table_add` returns the table's `extentMm` and warns of what it lands on; the note and dimension checks count tables and the views' `boundsMm`, not only annotations.
2. **Missing: a cut-list item's properties.** The cut-list table's DESCRIPTION column came empty for all 9 items, and no tool sets a cut-list item's `Description` (or any of its properties), so the table cannot name its members; a note mapping item numbers to member letters stood in. Proposed: `model_cut_list` takes `set: [{item, properties}]`, or `prop_set` takes a cut-list item.
3. **The part read as changed after the drawing was made from it.** The part was saved (`dirty:false`), then `drw_views_standard` of it warned `'pilot frame.SLDPRT' is open with unsaved changes`, and a later `doc_save` of the part warned `was modified outside this server since its last change (by the user?)`. Not known whether the user had edited it meanwhile or the drawing's views (cut list in `Default<As Welded>`) dirtied it. Not probed.
4. Lesson for callers: on an extrusion with rounded corners, an edge picked on the face next to the corner sits inset by the radius: two such edges read 599 for 600 (correctly, the geometry is 599 apart); the edges on the faces square to the measured direction gave 600.
5. Held: `drw_views_standard` at an explicit scale with its overflow warning; `drw_view_delete`, five `drw_view_edit` moves; ten `drw_dimension_add`, each value checked against the geometry; `drw_annotation_edit` move and delete of notes, a dimension and a table; `drw_sheet_add`; `model_export` of the two sheets into one PDF. Still open, met: S10 (dimensions at two decimals with a comma, `1200,00`; title block not filled).

Sorted into S106 (1), new; S65 (2), part (k); S81 (3), met again; S10 (5), met again, the rest held. Not filed (4): a lesson for callers, an edge on the face beside a rounded corner sits inset by the radius.

**2026-11-18: an edit to a printed plate (a wall and two pilots) and a new flat part with a pattern and a mirror, mated into a subassembly**

Build `0.1.0-sw2023-20261118-060615`.

1. **S92 (b), met again, at a session's start.** `equation_list` on a part, before any write, read every global set to a number truncated (`60.4mm` as 60, `73.5mm` as 73, `3.4mm` as 3) and `0` for every row defined from others, with no warning; reported `ok`. SOLIDWORKS had been started by an earlier session about 25 minutes before, and `sw_status.otherServerPids` listed a second server process. Ended by `Stop-Process` with no document dirty (`Get-Process` read no `SLDWORKS.exe` after), `sw_connect {launch:true}` reported "a new one (before: pid …)" (S60 (c) held); after it the same list read true and every `equation_set` held. S92's proposal (b), a warning when a constant reads back other than it was set, would have shown this without the caller comparing text to value.
2. Held, each figure against a hand figure: `feature_extrude` boss mid-plane and blind, cuts blind and through all from a reference plane; `feature_pattern_linear` (5 at 10 along +x, "12/12 instance faces"); `feature_mirror` of a cut and its pattern; two `equation_set` batches of 14 and 19 rows on fresh sketches; second sets read by `body_list` face counts, `face_list {near}` and `sketch_info`; `asm_insert` floating, three plane `coincident` mates; `asm_interference` with a limited component list, an overlap of 130 mm³ matching the hand figure; `dimension_set` on an assembly's distance mate, three settings; `model_export` STEP twice.
3. **A lesson for callers, small**: after `doc_new` of a part, `asm_insert {doc:<assembly>}` placed it and warned "Re-activated '<assembly>' (the active document was '<part>')"; the next `asm_mate_add` calls without `doc` were refused `WRONG_DOC_TYPE`, the target still the new part. Correct by the rules (the target is set by `doc_new` / `doc_activate`, not by a `doc` argument), but the warning reads as if the assembly were now the target. One `doc_activate` fixed it, three calls lost. Proposed: the warning adds "the target is still '<part>'".

Sorted into S92 (1), met again; S107 (3), new. Not filed (2): held, no item waits on these tools.

**2026-11-18: a part's outline sketch redrawn and driven, a local boss added by rollback, both checked in an assembly**

Build `0.1.0-sw2023-20261118-060615`.

1. **S92 (b), met again, mid-session, and read too late.** The first `equation_list` of the job, on a part opened earlier in the same SOLIDWORKS session, read every global set to a number truncated (`60.4mm` as 60, `3.4mm` as 3, `0.5mm` as 0) and every derived row as `0`, reported `ok`. Two reads later the first `equation_set` (a batch of eight, one a new global `= 0.5mm`) was refused `FEATURE_FAILED` with the restart hint, and a plain one-row `equation_set` of an existing dimension was refused too. The sketch had already been redrawn with plain values, so it was saved so and its equations bound after the restart (SOLIDWORKS ended by PID, started again, `sw_connect` read "a new one", documents reopened and `doc_activate {allowEdit:true}` again): every `equation_set` after held, ten in all. Cost: ~6 calls and one restart; had the truncated read been taken as the sign, the restart would have come before any write. The server could say so in `equation_list`'s result: a warning when a numeric global's `value` differs from the number its `text` gives.
2. Held, each against a hand figure to 0.01 mm³: a closed polyline redrawn in an existing extrude's sketch (old lines deleted, a centreline from the origin to the top line's midpoint, symmetric, equal, five dimensions, fully defined) and driven by five closed forms; a two-rectangle boss sketched on a face of an earlier feature with the bar rolled back before a cut, extruded blind 4 along the sketch normal (+800.000), the cut after it whole again on `rollback to end` (-58.905); second sets of three and six variables, back to the first volume exactly.
3. **A lesson for callers**: `sketch_add` `rectangle` adds an `equal` relation between two adjacent sides when they are drawn the same length (here 8 x 8), which makes it a square for good: a later width and height from different variables would conflict. Drawn as a closed `polyline` instead, with horizontal and vertical added in `sketch_constrain`, it held. The result did list the relation (`"equal: Line2, Line1"`), so it is a read, not a fault.

Sorted into S92 (1), met again; S80 (3), part (c). Not filed (2): held, no item waits on these tools.

**2026-11-18: a custom sheet format made from the ISO one with `vba_run`, then filled by properties on a two-sheet drawing**

Build `0.1.0-sw2023-20261118-060615+ab34750`.

1. **S89, met again.** `sw_connect {launch:true}` started SOLIDWORKS; after the server process was restarted (to turn on `SWMCP_VBA`), every call returned `NOT_CONNECTED: SOLIDWORKS is running (pid …) but can't be reached over COM`. An outside COM client (`GetActiveObject("SldWorks.Application")`) failed the same way, `Operation unavailable`, so nothing but the process that launched it could reach it. Workaround: the user closed SOLIDWORKS and started it from the Start menu; unsaved drawing properties were lost and set again (9 calls). Cost here: two user round trips.
2. **S10, done with `vba_run`, and it held.** No tool edits a sheet format (`drw_annotation_list {format:true}` lists the format's notes, "not editable here"). With `vba_run`: `DrawingDoc.EditTemplate`; the format sketch's lines by `GetActiveSketch2().GetSketchSegments()`, selected with `Select4(True, Nothing)` when both ends lie in the block's box, deleted with `Extension.DeleteSelection2(0)` (25 lines); the format's notes from the sheet view's `GetFirstNote` chain, which `Annotation.Select3(True, Nothing)` did **not** select (0 of 36, no error) while `Annotation.Select2(True, 0)` did (36); new lines by `SketchManager.CreateLine` with `AddToDB = True`, circles and centrelines; notes by `ModelDoc2.InsertNote("$PRP:""Name""")`, then `GetTextFormat`/`SetTextFormat` for height, `SetPosition2`, `Annotation.Color`; `DrawingDoc.EditSheet`; `Sheet.SaveFormat(path)` wrote the `.slddrt` (True). `drw_sheet_setup {format:<path>}` on each sheet then read back the new format, `titleBlockMm` found from the new lines. 4 `vba_run` calls. Proposed for S10: a tool for the format, built on these calls (delete in a box, add lines, add linked notes, save the format).
3. **`drw_annotation_list {format:true}` gives a format note's resolved text, not its link**: an empty title-block field read `""`, so which property fills it could not be told without `vba_run` (`Note.PropertyLinkedText`). Proposed: list the link beside the text.
4. **A lesson for callers: `$PRPSHEET:"Weight"` with the part's `Weight` = `"SW-Mass@<part>"` is evaluated in the drawing's mass unit, not the part's.** The part set to kg read `10.49` in `prop_list`; the drawing's note still read `10489.13` after `ForceRebuild3`, until the drawing's own units were set custom with mass in kg (`swUnitSystem` 4, `swUnitsMassPropMass` kg). `doc_units_set` takes only the four systems, so no tool sets a mass unit; proposed: a `massUnit` option.
5. Held: `prop_set` with a linked value (`"SW-Material@<part>"`) read back its resolved value; `doc_activate {allowEdit:true}` with its backup; `model_export` of both sheets into one PDF.
6. **`doc_new {type:"drawing"}` with no `template` replaces the default template's sheet format with ISO, and its units with MMGS.** With SOLIDWORKS' default drawing template set to one holding a custom format and custom units (mass in kg), `doc_new` reported "Created drawing from <that template>; ... format a3 - iso.slddrt" and units MMGS; with `template:<the same file>, units:"template"` it kept both ("as the template has it", units custom). Not reported wrong, but a user who set a default template does not get it. Proposed: keep the template's sheet whenever the default drawing template is not the shipped one, and say so; or a server setting for the default drawing template.
7. Held: `vba_run` setting system options (`SetUserPreferenceStringValue` for the default drawing template and the template and sheet-format file locations) and saving a drawing as a template (`Extension.SaveAs3` to `.drwdot`, errs 0).

Sorted into S89 (1), met again; S10 (2, 3), met again; S65 (4), part (l); S108 (6), new. Not filed (5, 7): held, no item waits on these calls.

**2026-11-18: a shared global variable changed in two parts, their assembly checked**

Build `0.1.0-sw2023-20261118-060615`.

1. **S92 (b), met again, on a part opened read-only with no write in the session yet.** `equation_list` read a global `= 60.4mm` as 60 and every row defined from others as 0, with no warning, after some 15 calls in the session (`doc_new`, `drw_sheet_setup`, `vba_run`, `doc_save`, `doc_close` on drawings, then `doc_open {readOnly}`, `model_export`, `doc_close`). After a restart (a new process, `sw_connect {launch:true}`: "a new one (before: pid ...)") the same part read right and two `equation_set` calls held. So the state came before any `equation_set` of this session; what brought it on is still not known.
2. Held: `equation_set` with two rows, one a new dimension equation, verified both; `asm_interference {includeCoincident}` on an assembly opened read-only after a `doc_rebuild`; `doc_close` of that assembly discarded its rebuild and closed its parts, said so.
3. **S92 (c), a lead on what brings it on: both times it followed a read-only open.** After the restart in point 1, two parts opened for edit read right and took `equation_set`; then an assembly was opened `{readOnly:true}`, rebuilt, checked and closed ("SOLIDWORKS also closed: ..." its parts). A part of that assembly, opened again for edit 15 minutes later, read `= 60.4mm` as 60, `= 2.5mm` as 2 and every derived row 0. The state of point 1 had also followed a `doc_open {readOnly:true}`. A second restart (`Stop-Process`, nothing dirty, `sw_connect {launch:true}`: "a new one (before: pid ...)") cleared it again, and the same part took `equation_set` (`-6.743` mm³, as figured). Not proved, two cases; proposed: a live test that opens a part read-only, closes it, opens it for edit and reads `equation_list`.
4. **S92 (c), the lead firmed up: the state follows an assembly being loaded, read-only or not, by the server or by the user.** Third and fourth times in the session. (i) After a restart, the server edited and saved two parts (reads right); the user then opened an assembly holding them in SOLIDWORKS' own window, and the next `equation_list`, on both parts, read every global truncated and every derived row 0. (ii) After another restart, a part read right and took four `equation_set`, a linear pattern and its spacing equation; then the server opened an assembly holding it, editable this time (not read-only), set a distance mate three times, ran `asm_interference` and closed it with `discard`; `equation_list` on the part, still open, read wrong at once. So point 3's read-only open is not the cause; loading an assembly that contains the part is the one step all four share. The geometry did not change (`body_list` the same volume), and a STEP exported in that state carried it. Proposed: a live test, a part with a global of `60.4mm`, read; an assembly containing it opened and closed; read again. And until it is fixed: edit parts first and open the assembly last, as this session did in its last round.
5. `feature_pattern_linear` returned `ok` with "warning 51 (swSketchErrorExtRefFail)" on the new pattern; after an `equation_set` on its spacing the warning was gone and `model_review` clean. Not wrong, but the result left it unsaid whether the warning was real; the session spent a review on it.
6. **The connection was lost after `asm_component_move` and `doc_rebuild` on a subassembly open beside its parent.** In an assembly's limit-mate configuration, a component was moved twice (13.2 s and 14.5 s) with a rebuild after each (the second 6.7 s); the next call, `asm_component_list`, failed `NOT_CONNECTED` "SOLIDWORKS is running (pid ...) but can't be reached over COM". The process answered `Responding: True` with a 77 MB working set, its window title naming the subassembly as dirty. The user brought it back by hand; what it showed is not known. Before it, `dimension_tolerance_set` had changed a limit mate's range (type `limit`, lower -23.5), read back as `limits: [15, 72.5]`; `dimension_set` of the nominal to the new minimum was refused first (`INVALID_ARGUMENT`, "rejected 15 mm ... as invalid") until the tolerance was widened. Proposed: `dimension_set`'s hint could say a limit mate's nominal must lie inside its limits, and `dimension_tolerance_set` is the way to move them.

Sorted into S92 (1, 3, 4), met again; S84 (5), met again; S109 (6), new; S110 (6), new. Not filed (2): held, no item waits on these tools.

**2026-11-21: scenario test of build 20261121-175345 (S61 (a) again)**

Build `bin\0.1.0-20261121-175345` (`serverVersion` `0.1.0-sw2023-20261121-175345+e3b1b7e`, tag
`build-20261121-175345`), SOLIDWORKS 2023 SP3 already running, attached at once.

1. **S61 (a), not held where the assembly is saved in another folder than the STEP; reported `ok`
   with "Also wrote …".** `asm_insert` of a STEP of a 20 mm cube, each case a fresh copy of the STEP
   in its own folder, the STEP never the first component unless said. Every insert: one component,
   "1 solid body (8000 mm³)", linked by 3D Interconnect, part `<step folder>\<name>.step.SLDPRT`, and
   that part now listed `owned` (was `foreign`). Held, reopened with every component `resolved`:
   (a) STEP first, assembly saved in the STEP's folder (no "Also wrote", SOLIDWORKS wrote it);
   (c) a part first, the STEP after, `doc_save as` in the STEP's folder: "Also wrote '<step
   folder>\<name>.step.SLDPRT': the assembly's save left it unwritten", the part `dirty: false`,
   reopened 2 components, 16 000 mm³; (d) the STEP after a subassembly and a part, `doc_save as`
   then `doc_save` in place (the in-place save quiet, the assembly not dirty again); (f) a part
   first, the assembly saved, the STEP inserted, `doc_close {save:true}`: warning "Also wrote …",
   reopened resolved. **Not held** where the assembly lies in another folder than the STEP: (e) the
   STEP inserted after a subassembly into a saved assembly whose folder is not the STEP's, `doc_save`
   in place: "Also wrote '<step folder>\<name>.step.SLDPRT'", the file there, yet `doc_open` of the
   assembly read `missingReferences` `<assembly folder>\<name>.step.sldprt`, the component
   `suppression: suppressed`, the assembly `dirty: true` on open. Proved twice more: (g) a part
   first, the STEP in a subfolder of the assembly's folder, `doc_save as`: written, reopened the same
   way, missing in the assembly's folder; (h) the same with a second `doc_save` in place after the
   part was on disk (the file grew 49 635 → 50 683 bytes): still missing on reopen. So the assembly
   file stores the part as if it lay in the assembly's own folder; the cases that held are the ones
   where that folder is the STEP's. The live test of the fix saves the assembly in the STEP's folder,
   so it cannot see this. The STEP as first component in another folder (assembly one folder up)
   resolved as before. Proposed: write the owned unwritten part before the assembly's save, so the
   assembly stores the path the part has, or repoint the component after writing it; and read the
   reference back (reopen, or the saved file's dependencies) before saying the part was written.
2. Held, short checks: a part's `doc_save as` with no message; a drawing's `doc_save as`
   (.SLDDRW) written; a part opened read-only, force rebuild 174 346.977 mm³, mass 221.42 g; STEP
   export and `doc_open` of it, 16 surface bodies (S5, as before); a hinge assembly read-only,
   interference 0; a hand-built two-part assembly read-only, 2 components, 2 mates, 127 402.659
   mm³; a 1:2 plan with two sections, 1 and 3 hatched faces.

Sorted into S61 (1), not held, back to Open; S5 (2), met again. Not filed (2): the other short checks held, no item waits on these tools.

**2026-11-21: scenario test of build 20261121-205309 (S61 (a), S83, S107, S110)**

Build `bin\0.1.0-20261121-205309` (`serverVersion` `0.1.0-sw2023-20261121-205309+1fb1fda`, tag
`build-20261121-205309`), SOLIDWORKS 2023 SP3 already running, attached at once. An older server
process of the previous build was still running beside it (`otherServerPids`), not touched.

1. **S61 (a), held in every case, the three that failed included.** `asm_insert` of a STEP of a
   20 mm cube, each case a fresh copy of the STEP in its own folder. Every insert: one component, "1
   solid body (8000 mm³)", linked by 3D Interconnect, and the message now "its part '<step
   folder>\<name>.step.SLDPRT' is written beside the STEP"; the file was on disk right after the
   insert, the part listed `owned` and clean. Reopened after each save, every component `resolved`,
   no `missingReferences`, the assembly not dirty on open: (g) a part first, the STEP from a
   subfolder of the assembly's folder, `doc_save as` (2 components, 16 000 mm³); (h) the same with a
   second `doc_save` in place; (e) the STEP from an unrelated folder into a saved assembly holding a
   subassembly, a part and an earlier STEP component, `doc_save` in place (4 components, 40 000 mm³);
   (d) the STEP after a subassembly and a part, `doc_save as` then in place (no dirty-again); (a) the
   STEP first, assembly in the STEP's folder, its fixed state kept; (b) the STEP first, assembly one
   folder up; (c) a part first, the STEP after, `doc_save as` in the STEP's folder; (f) a part first,
   the assembly saved, the STEP inserted, a coincident mate added to the STEP component, `doc_close
   {save:true}`: reopened with the mate (0 in error) and the component where the mate put it. No
   "Also wrote" and no warning in any save, as the part was already written at the insert. The
   "modified outside this server" warning the fork's session saw on a `doc_save as` after a STEP
   inserted first did not appear in case (a) (no refused insert or listing in between).
2. Seen with S61 (a), not faults: the STEP component is named `<name>.step-2` even as the only
   instance in the assembly (the repoint deletes the linked `-1` and adds the written part); the
   result names it, so a mate by that name works, but a caller guessing `-1` would miss it. On
   reopen the repointed components were listed before the others (`<step>-2`, part, `<step>-2`,
   subassembly), not in insert order.
3. **S83, held.** Two 20 mm cubes, the second inserted at x +80; distance 80 `aligned` between their
   right planes: landed at x −80 with the old wording ("…-80 mm along its normal before, 80 mm
   after. If it should stay on the side it was on, delete the mate and add it again with flip the
   other way."). Mate deleted, added again with `flip:true`: landed at +80, warning "…on the other
   side of b … from where it was before the mate, as flip asks: 80 mm along its normal before, -80
   mm after. If it should have stayed, add the mate again without flip."
4. **S110, held.** Limit distance mate 20..72.5 at 30; `dimension_set` 15: `INVALID_ARGUMENT` "is a
   limit mate's nominal: 15 mm lies outside its limits 20 to 72.5 mm. Nothing was changed. Hint: …
   move the limits first with dimension_tolerance_set (type limit, upper and lower deviations from
   the nominal)". Following it, `dimension_tolerance_set` limit upper 42.5 lower −15 read back
   `limits: [15, 72.5]`; 15 then set, 50 set, 80 refused naming "15 to 72.5" (the limits stay put
   when the nominal moves).
5. Missing, small: `asm_mate_list` gives a limit mate's distance and dimension but not its limits;
   they were readable only through `dimension_tolerance_set`'s `previous` or a refused
   `dimension_set`.
6. **S107, held.** `doc_new` of a part, then `asm_insert {doc:<assembly>}`: warning "Re-activated
   '<assembly>' (the active document was '<part>'; the target is still '<part>', doc_activate to
   change it)."
7. Held, regression: a hand-built two-part assembly (2 components, plate fixed, shaft 2 mates,
   127 402.659 mm³; shaft length 60 → 80 through `dimension_set` in the assembly, mates without
   error, 133 685.844 mm³, back to 60, closed discarded, files unchanged); a part opened read-only,
   force rebuild 174 346.977 mm³, mass 221.42 g, area 116 546.84 mm²; STEP export and `doc_open` of
   it, 16 surface bodies (S5, as before); a 1:2 plan with two sections on the owner's A3 template, 1
   and 3 hatched faces, `doc_save as` .SLDDRW written; a hinge assembly read-only, interference 0.

Sorted into S111 (5), new; S5 (7), met again, the rest of the regression held. Held: S61 (1), S83 (3), S110 (4), S107 (6). Not filed (2): seen with S61 (a), not faults (the STEP component named `<name>.step-2`, which the result names; the reopen order).

**2026-11-22: scenario test of S112, S113 and S95, with a short regression run**

Build `bin\0.1.0-20261122-002030` (`serverVersion` `0.1.0-sw2023-20261122-002030+c2026da`).

1. **S112, held in the good state.** A 60 × 40 × 10 block; one `equation_set` with `g` = 60.4mm,
   `k` = 2.5mm, `s` = 0.5mm, `h` = "g" / 2 and the boss depth = "k" * 4 + "s": read back 60.4,
   2.5, 0.5, 30.2, 10.5, +1200 mm³, no warning; `equation_list` the same values, no warning. On a
   part with ten globals and thirteen linked dimensions, `equation_list` clean and one batch of the
   ten globals to new values and back: 173 487.816 then 108 553.103 mm³, `bodies` 1, no warning.
   The restart state did not occur, so its warning and refusal wording stay proved by unit tests only.
2. **S113, held.** On the block: `doc_undo` after the `equation_set` refused `NOT_SUPPORTED`,
   naming `equation_set` and the step it would take back, the server's `feature_extrude`. A second
   boss, then `prop_set`: refused the same, naming `prop_set`. `dimension_set` 5 → 6 on the second
   boss, then `doc_undo`: ran, −78.54 mm³. `feature_rename`: refused. `feature_suppress_set`, then
   `doc_undo`: ran, +392.699 mm³. A part opened read-only, force `doc_rebuild`, then `doc_undo`:
   `NOT_OWNED` (the rebuild is not counted). A drawing: refused as before.
3. **S113, wording.** After a `doc_undo` had taken back the server's `dimension_set`, the refusal
   after `feature_rename` said "undo would take back a step before it that isn't the server's",
   though the step it would take back is the server's own `feature_extrude` (the second boss): after
   an undo the server no longer knows which of its steps is next. The refusal itself was right.
4. **S113, assembly: a component's dimension.** In a two-part assembly (opened read-only),
   `dimension_set` `D1@Boss-Extrude1@<component>-1.Part` 60 → 80 (+6283.185 mm³), then `doc_undo`:
   `VERIFY_FAILED` "Nothing changed: SOLIDWORKS had nothing to undo, or the last step can't be
   undone. Hint: Check the model with feature_list."; the length stayed 80. Again with a mate
   suppressed first (`feature_suppress_set`, which leaves an undo step there: suppress alone, then
   `doc_undo`, ran), then the component `dimension_set`, then `doc_undo`: the same `VERIFY_FAILED`,
   the mate still suppressed, the length 80. So a component's dimension set from an assembly leaves
   no undo step the assembly's undo reaches, the server still counts it as one, and the answer is
   the generic "Nothing changed" instead of S113's refusal naming `dimension_set`. Nothing was lost
   in either case. The undo that did run (the mate's unsuppress taken back) returned only
   `{"steps":1}`, without naming the mate or its state, where the description promises the features
   removed or restored.
5. **S95, held.** On the part of point 1's second half, `dimension_list` gave `equation` (the
   equation's text) and no `driven` for each of the 14 dimensions an equation drives; the five
   others (three Hole Wizard values, two pattern counts, a fillet) plain. On the block the depth the
   same. Not tested: a true reference dimension (`vbaEnabled` false, and the server makes none).
6. Missing, small: `dimension_list` on an assembly returned `"dimensions":[], "total":0`, though a
   component's dimension is set from there by `D1@<feature>@<component>-1.Part`; the name had to be
   known beforehand.
7. Held, regression: a part opened read-only, force rebuild 174 346.977 mm³, mass 221.42 g, area
   116 546.84 mm², box 233 × 68.28 × 174; STEP export and `doc_open` of it, 16 surface bodies (S5,
   as before); a hinge assembly read-only, interference 0; a hand-built two-part assembly, 2
   components, plate fixed, shaft 2 mates without error, 127 402.659 mm³, shaft 60 → 80 from the
   assembly, 133 685.844 mm³, back to 60, closed discarded, files unchanged; a 1:2 plan with two
   sections on the owner's A3 template, 1 and 3 hatched faces.

Sorted into S114 (3, 4), new; S115 (6), new; S5 (7), met again, the rest of the regression held. Held: S112 (1), S113 (2), S95 (5).

**2026-11-22: scenario test of S89, S116 and S114, with a short regression run**

Build `bin\0.1.0-20261122-030022` (`serverVersion` `0.1.0-sw2023-20261122-030022+b45312d`).

1. **S116, held, in the state too.** `sw_status` gave `solidWorksStarted` "2026-11-22 03:03:15",
   the process's own creation time read outside the server to the second, beside its pid. Later
   in the session the state of point 5 came on, and a refused plain global (`equation_set` "g" =
   60.4mm, then "m" = 6mm, on a new part) answered `FEATURE_FAILED` "... though the equation is
   valid ... The SOLIDWORKS process started 2026-11-22 03:03:15; after a restart sw_status
   solidWorksStarted reads a later time", the hint naming the other server process `otherServerPids`
   listed. So S112's restart message and S116's start time are now seen live, on the `Add2` path.
2. **S89, not proved.** SOLIDWORKS was running (started from its exe, no `-Embedding` on its
   command line) and the session's permission check refused ending it, so `sw_connect
   {launch:true}` could not start one, and the `-Embedding` hint could not be brought on. With it
   running, `sw_connect {launch:true}` attached: `"launched":false`, `"process":"same as before"`,
   no second instance. The launch path stays proved by the live test only.
3. **S114, held.** A block with a Ø10 × 5 boss: `dimension_set` 5 → 6 then `doc_undo` returned
   `dimensions: ["D1@Boss-Extrude2"]`, −78.54; `feature_rename` of the boss then `doc_undo`:
   refused, "undo would take back the step before it, the server's feature_extrude instead" (the
   wording after an undo, (a)); `feature_suppress_set` then `doc_undo`: `unsuppressed: ["Pin"]`,
   +392.699. In a two-part assembly opened read-only: a mate suppressed then `doc_undo`,
   `unsuppressed: ["Coincident1"]`; a component's `dimension_set` 60 → 80 (+6283.185) then
   `doc_undo`: `NOT_SUPPORTED` naming `dimension_set` ("the assembly's undo would leave the
   dimension_set in place, and may take back a step before it that isn't the server's or
   nothing"), where the last build answered "Nothing changed" (b). An undone extrude names it in
   `removed` (c).
4. **S113 / S114: after an undo, a change that left no undo step is passed over.** A second boss
   extruded, then `feature_rename` of the base extrude (`Boss-Extrude1` → `Plate`), then
   `feature_suppress_set` of the second boss, then `doc_undo` (ran, `unsuppressed` the boss,
   right), then `doc_undo` again: it ran, `removed: ["Boss-Extrude3"]`, −392.699, and the rename
   stayed (`feature_list` shows `Plate`). Expected: the refusal S113 gives straight after a rename
   ("feature_rename left no SOLIDWORKS undo step: undo would take back the step before it ... and
   leave the feature_rename in place"), since the rename is now the server's last change not
   undone. The same on the first try, where the rename was of the boss itself (the boss went, and
   its new name with it). The result named truly what it removed, so nothing was hidden; the
   refusal rule is just not armed again once an undo has run past the step after it. Reported
   `ok`.
5. **S92 met again, live, and S112's sign misses it.** A part with ten globals, all set to whole
   numbers (`120mm`, `80mm`, ...), and thirteen dimension equations driven by them, opened
   read-only as the first equation read of the session: `equation_list` read the ten globals
   right and every one of the thirteen dimension rows `"value":0`, `ok`, no warning. One batch
   `equation_set` of the ten globals to new values: `VERIFY_FAILED` "SOLIDWORKS kept the previous
   equation "<global>"= 120mm and did not take 140mm (a value the dimension can't have, such
   as 0?) ... and 6 more", hint "Check the expression (units, quoted names, existing variables)",
   rolled back: the expression blamed, S112 (a)'s restart wording absent. The cause is S112's
   sign: only a global set to a decimal number reads wrong in the state (cut at the point), and a
   whole number reads right, so a document whose globals are whole numbers shows no sign though
   every derived row reads 0. Proposed: take "every dimension row reads 0 while the globals it
   uses read non-zero" (or a dimension row's value against the dimension's own value) as the sign
   too; and in a batch where every row is refused, say the state before the expression. The
   single `Add2` refusal on a new part did name the state (point 1). The run's live tests met
   the same state once on this machine (an assembly test's equation refused).
6. **S92 (c): the separator lead fails.** In the state, on a new part: `"q" = 60,4mm` refused
   `FEATURE_FAILED` with the syntax hint, and `"m" = 6mm` refused with the restart message. So
   neither the comma form nor a whole number is taken: not a decimal separator switch. What ran
   before in that SOLIDWORKS process (started about 4 min before the session's first call, no
   equation read or written before point 5, so when the state came on is not known): a new part
   with two extrudes, `dimension_set`, `feature_rename`, `feature_suppress_set` and `doc_undo`; a
   two-part assembly opened read-only, a mate suppressed and the suppress undone, a component's
   dimension set and set back, closed discarded (its parts closed with it); a part opened
   read-only, force rebuild, STEP export and the STEP imported, closed; a drawing with a plan and
   two sections, discarded; a second assembly read-only, `asm_interference`, closed. A second
   `solidworks-mcp` process of an older build was alive throughout. As in S92's lead, an
   assembly holding a part had been loaded and a component dimension set before the bad read.
   SOLIDWORKS was not restarted (ending it was refused here), so the state is still on.
7. Held, regression: a part opened read-only, force rebuild 174 346.977 mm³, mass 221.42 g, area
   116 546.84 mm², box 233 × 68.28 × 174; STEP export and `doc_open` of it, 16 surface bodies (S5,
   as before); a hinge assembly read-only, interference 0; the hand-built two-part assembly, 2
   components, plate fixed, shaft 2 mates without error, 127 402.659 mm³, shaft 60 → 80 from the
   assembly 133 685.844, back to 60, closed discarded, files unchanged; a 1:2 plan with two
   sections on the owner's A3 template, 1 and 3 hatched faces; `doc_undo` in a drawing refused.
   Not run: the ten-global intent round trip (point 5's state refused it).

Sorted into S89 (2), checked; S117 (4), new; S118 (5), new; S92 (6), met again; S5 (7), met again, the rest of the regression held. Held: S116 (1), S114 (3); S112 (1), closed.

**2026-11-22: scenario test of S119, S84, S120, S121, S122, S93, S117 and S118, with a short regression run**

Build `bin\0.1.0-20261122-142805` (`serverVersion` `0.1.0-sw2023-20261122-142805+ed486b0`).

1. **S119, held.** (a) A copy of a part whose mirrored ears were deleted with their children,
   the ears mirrored again about the front plane: `checks` "the copy's faces have 1.052 x the
   seed's area: faces merge differently from the seed's; the instance faces match", instance
   faces 9/9, +7 183.229 mm³ as on earlier builds, no warning. (c) On a 100 × 60 × 20 block, a
   blind Ø10 cut 20 deep from the top, renamed by `name`: "through: the end lies on the far face
   (D1@<new name> reads 20 mm)", −1 570.796; a Ø4 cut 30 deep from the top of a 10 mm boss down
   through the 20 mm block (30 of material along the cut): "through" too, −376.991; a Ø6 cut 25
   deep through the 20 mm block keeps "no floor at 25 mm: the cut broke out of the body before
   its end".
2. **S84 (b), held.** A Ø10 boss at x = 40 patterned toward −x, 3 × 30, `name` "Row":
   "direction flipped", +1 570.796, no rebuild line. A 10 × 10 × 3 block on the top patterned
   toward −x, 4 × 30, `name` "Row2", the last instance off the block: one line, "'Row2' has
   rebuild warning 51 (swSketchErrorExtRefFail).", `feature.warning` true, +600.
3. **S120, held.** A Ø3.2 hole cut through a block's top face, then on that face a concentric
   Ø6.5 circle: `regions: 1` (the ring); a Ø8 circle beside it in a second `sketch_add`:
   `regions: 2`; a 2 mm cut from both, −150.812 = the hand figure (ring 50.281 + disc 100.531).
   On the front plane, two circles in two calls read 2, a circle around the first plus a hexagon
   in a third call 4, a line joining two opposite corners of the hexagon 5.
4. **S121, held.** Equal 3 mm chamfers on two block edges, one of them named by `name`: each
   result's `checks` names both legs ("legs D1@<name> and D3@<name> are separate dimensions:
   drive both ..."), by the new name. One batch with a global `W` = 5mm and an equation on one
   leg of the first: written, −300, and the warning naming the other leg and its 3 mm; a batch
   with `V` = 4mm on both legs of the second: no warning, −350; the other leg of the first in a
   later call of its own: no warning, −500. The equal chamfer of a bore's edge on an earlier part
   carries the legs line too, −134.041, no warning.
5. **S122, held.** The plate whose ends run in a quarter round R7 into a face 30° off their
   tangent, 10 thick mid-plane: the right round alone at 1 mm, `propagate` off: `FEATURE_FAILED`
   with "edge E5 ends tangent to E6, not in the call: turn `propagate` on or add it."; both
   rounds at 0.5: both joints named. Adding the top edge to the call (all three, `propagate`
   off) builds, −25.993, round face r 1.
6. **S93, held.** A block with an r 5 fillet on two vertical edges (`propagate` off), the
   block's sketch reopened and the corner under one edge chamfered 10 in the sketch:
   `sketch_finish` warned "'Fillet1' now has rebuild warning 13 (swFeatureErrorFilletNoEdge).";
   the sketch reopened and closed again unchanged: no warning. Small: both `sketch_finish`
   results list `dimensions` `D3@Sketch1` twice, where `dimension_list` of the sketch has the one
   dimension the sketch chamfer made; and `sketch_edit` reads `segments: 7` where
   `sketch_finish` of the same sketch reads 5 (the rectangle's two construction diagonals counted
   by one and not the other).
7. **S117, held.** A boss patterned, the base extrude renamed, the pattern suppressed, then
   `doc_undo`: `unsuppressed` the pattern; `doc_undo` again: `NOT_SUPPORTED` naming
   `feature_rename` and "the server's feature_pattern_linear" before it. The pattern suppressed
   again, then `doc_undo {steps:2}`: refused, "before its last 1 undo step(s) (feature_rename)",
   hint "Pass steps ≤ 1."; one step then ran.
8. **S118, the good state only.** SOLIDWORKS was in the good state: a part with ten whole-number
   globals and thirteen rows from them listed every row right, no warning; the ten globals
   changed in one batch and back, 173 487.816 then 108 553.103, no warning. On a probe part, a
   global defined as `"W" - "V" - 1mm` reading 0 beside rows that read non-zero gave only the
   old "evaluates to 0" line, no sign of the state. The state did not come on, so the new sign
   and the refusal's wording were not seen live.
9. **`feature_fillet` builds a radius twice the faces' width, consuming a face, reported `ok`
   with no warning** (S64, a new point). On that 10 × 10 plate section, a constant R20 fillet
   of the long bottom front edge, `propagate` off, meant as a probe of the radius hint, built:
   −4 675.894 mm³ (42 % of the part), `faceCountDelta` −1, the box's bottom rising from y −5 to
   −3.84; `checks` only "volume" and "round face r 20 mm". The round runs across most of the
   front and bottom faces (a screenshot from the side shows a quarter of the section cut off by
   the arc). SOLIDWORKS overflowed the fillet; a session would expect a refusal or at least a
   warning. Proposed: warn when a face of the edge is gone after the fillet, or the radius
   exceeds the width of a face it blends, naming that face.
10. **`feature_pattern_linear` averages the volume over an instance that formed nothing.** In
    point 2's second case: "volume change per instance 200 mm³ (3 instance(s))", where two
    instances added 300 each and the one off the block added nothing. The warnings said that 2
    of 15 instance faces were not found, so nothing was hidden, but the per-instance figure
    names no instance's real volume. Small.
11. Held, regression: a part opened read-only, force rebuild 174 346.977 mm³, mass 221.42 g,
    area 116 546.84 mm², box 233 × 68.28 × 174; STEP export and `doc_open` of it, 16 surface
    bodies (S5, as before); a hinge assembly read-only, interference 0; the hand-built two-part
    assembly, 2 components, plate fixed, shaft 2 mates without error, 127 402.659 mm³, shaft
    60 → 80 from the assembly +6 283.185, mates without error, back to 60, closed discarded,
    files unchanged; a 1:2 plan with two sections on the owner's A3 template, 1 and 3 hatched
    faces; `doc_undo` in a drawing refused.

Sorted into S118 (8), checked; S123 (6), new; S124 (9), new; S125 (10), new; S5 (11), met again, the rest of the regression held. Held: S119 (1), S84 (2), S120 (3), S121 (4), S122 (5), S93 (6), S117 (7).

**2026-11-22: scenario test of S106, S90, S126, S97, S104, S98, S108 and S1's proof (a detail and a view at an angle), with a short regression run**

Build `bin\0.1.0-20261122-194424` (`serverVersion` `0.1.0-sw2023-20261122-194424+a6a39d4`).

1. **S98, held.** A part opened with `readOnly:true`: `access: "readOnly"`, the message "the
   target document for reading: the edit tools refuse it"; `dimension_set`, `sketch_start`,
   `doc_save` mode `as` and `inPlace` all `NOT_OWNED` with the reopen hint; `doc_rebuild
   {force:true}`, `doc_save` mode `copy` and a STEP `model_export` ran. A read-only assembly the
   same: `access: readOnly`, a component dimension's `dimension_set` refused; its parts listed
   `foreign` with `loadedBy`. Closing discarded the rebuild's dirt as before.
2. **S108, held.** With SOLIDWORKS' default drawing template set to the owner's own A3 template
   (not shipped), `doc_new {type:"drawing"}` with no `template`: format kept (`drw_info`: that
   template's `.slddrt`, its title block), units `custom` (the template's), the message "the
   default template, kept as it is (its sheet and units) since it is not one SOLIDWORKS ships".
   `units:"mmgs"` gives MMGS on the same kept sheet, the message saying "(its sheet)"; the
   same template named with `units:"template"` gives the same sheet and units as the default.
3. **S90, held.** A 1:2 plan of a tray, a horizontal section with no `atMm` below it: on the ISO
   A3 format (title block top 65.25) the section's geometry box bottom came at y 80, its label
   anchor at y 73.4, "clear of the title block", no warning; in the PDF the label clears the
   block by about 1.5 mm. On the owner's A3 format (block top 60) the same: label at y 73.0.
4. **S106, held.** A hole table placed with its corner inside the plan view: `extentMm` [165,
   202.52, 309.763, 215] (the PDF matches) and "The table [..] overlaps view 'Drawing View1'
   [..]". A note across the table: warned of the table and the view; a note on the view only:
   warned of the view; a note in empty space: "clear of the border, the title block, the other
   views and the other annotations". A detail view placed by default over the table's corner:
   "overlaps table" (see 7).
5. **S1, held for the detail and for a view at an angle.** (a) `drw_view_detail` on the 1:2
   plan, circle centre [236.75, 140.7] r 8, 2:1: the circle lands on the hole asked for (PDF,
   measured to 0.1 mm), the detail shows that tab with its hole centred, "4 visible edges".
   (b) `drw_view_add auxiliary` square to a straight floor edge running at 24.23° in the plan:
   looks along [−0.41, 0, 0.912], turned on the sheet with that edge, its fold edge at −24° in
   the PDF. (c) On that turned auxiliary view, a detail at one corner ([108.5, 104.1], r 10,
   1:1): the circle sits on the corner (measured [108.8, 104.0]) and the detail shows the same
   two edges at the same angles. (d) A section across the turned view (line [153.4, 42] →
   [198.6, 142.1], which is model +Y on that view): cut line drawn where asked (ends measured
   within 1.7 mm on the raster), looks along [−0.912, 0.001, −0.41] = the expected normal, 2
   hatched faces, a floor-and-wall cross-section in the PDF. `drw_view_edit broken_out` not run.
6. **A detail view's `centerMm` is wrong, and changes between calls** (new). The 2:1 detail of 5
   (a), placed by default: the PDF shows it centred at about [331, 178]. The `drw_view_detail`
   result gave `centerMm` [287.467, 251.306] with `boundsMm` [310.627, 155.566, 351.307,
   201.046] (the centre outside its own bounds); the next `drw_info` gave `centerMm` [243.967,
   328.306] (above the 297 mm sheet) and `boundsMm` [286.627, 133.966, 375.307, 222.646]. The
   bounds' centres are right ([331, 178.3]), the sizes differ (40.7 × 45.5 against 88.7 × 88.7;
   the detail circle drawn is about 64 mm across). The 1:1 detail of 5 (c), given `atMm` [70,
   220]: `centerMm` [194.941, 191.813], bounds centred at [69.9, 220.1]. Sections, auxiliary and
   named views read right. Reported `ok`; a caller placing an annotation from `centerMm` would
   put it elsewhere.
7. **The default placement of an auxiliary view is not a free spot, and `Place` ignores
   tables** (bears on S90, S106). `drw_view_add auxiliary` with no `atMm` (the description:
   "default: a free spot (beside the parent for auxiliary)") on the 1:2 plan put the
   155 × 101 mm view over the plan, the section below it and the title block, with the three
   warnings. Along its alignment there was no free spot on that sheet, so a refusal or a hint
   (a smaller scale, `atMm`) would have served; `drw_view_edit move` off the alignment is
   refused `VERIFY_FAILED` with the alignment hint (right). Separately, the 2:1 detail with no
   `atMm` was placed with its outline over the hole table's corner: the free-space search counts
   views, the border and the title block, not tables; the overlap check after it does.
8. **An auxiliary view's arrow lands far from its edge** (new, may be SOLIDWORKS'). The arrow
   and letter of the auxiliary of 5 (b) were drawn at about [178, 101], inside the section
   view's area, about 90 mm from the edge it was made from in the plan; the view's label sat at
   y ≈ 35, 7 mm under the view. Nothing reported it. In the SOLIDWORKS UI the arrow comes up
   next to the selected edge.
9. **A section's `atMm` is moved onto the alignment line without a word** (small). The section
   of 5 (d), `atMm` [340, 100]: placed at [309.4, 32.3], the projection of that point on the
   line square to the cut through the parent, partly off the sheet. The warnings said it ran
   off the sheet and over the title block; none said `atMm` was not where the view went.
10. **S126, held in what could be checked.** A slot 100 long, 10 wide, 10 high with its top edge
    rounded R2 (torus ends), and a second body, a slot turned 30° in the front plane with its
    face edge rounded R1.5: `body_list` boxes [−55, 0, −5] .. [55, 10, 5] and [−35, 35, 0] ..
    [35, 79.641, 8], the exact extremes, equal to `model.box`, no `approximate`. Whether the old
    read was loose on these is not known; the live test's failing plate was not rebuilt.
11. **S97, held; S104, held as far as this machine allows.** `material_list` on a filter that
    matches nothing: `databases` lists all five databases with their counts (259, 207, 8, 2, 0),
    the warning "No material matches". A filter "606": 12 rows, one database, no row twice.
    This machine's File Locations name no folder by its 8.3 path, so the doubled database could
    not occur live; only the offline tests hold that case.
12. **A hole table's default face has one hole where the facing floor has six** (new, small).
    `drw_table_add {kind:"hole"}` on a top plan view with no `face`: one row, a Ø4.5 hole through
    a 5 mm tab, origin a tab vertex, while the floor facing the same way holds six countersunk
    holes. The description says "default: the face toward the viewer with the most holes".
    Whether countersinks count as holes there, or "toward the viewer" means the nearest face, is
    not said. Reported `ok`.
13. Held, regression: a part opened read-only, force rebuild 174 346.977 mm³, mass 221.42 g,
    area 116 546.84 mm², box 233 × 68.28 × 174; STEP export and `doc_open` of it, 16 surface
    bodies (S5, as before); a hinge assembly read-only, interference 0; the hand-built two-part
    assembly read-only, 2 components, plate fixed, shaft 2 mates without error, 127 402.659 mm³
    (its 60 → 80 step is now refused under `readOnly`, by S98's design: a session that runs it
    opens the assembly without `readOnly`); a 1:2 plan with two sections, 1 and 3 hatched faces.
    Files unchanged.

Sorted into S127 (6), new; S128 (7), new; S129 (8), new; S130 (9), new; S131 (12), new; S5 (13), met again, the rest of the regression held. Held: S98 (1), S108 (2), S90 (3), S106 (4), S1 (5), S126 (10), S97 (11), S104 (11).

**2026-11-24: scenario test of S100, S102, S103, S127, S128, S130, S131, S132 and S133, with a short regression run**

Build `bin\0.1.0-20261124-174916` (`serverVersion` `0.1.0-sw2023-20261124-174916+3276b18`, the tag's commit).

1. **S132, held.** `doc_open` of a copy of SOLIDWORKS' shipped ISO square tube profile (`.sldlfp`): a part, `owned`,
   its four sizes as `configurations`. A new part with a 40 × 20 rectangle on the front plane, `doc_save {mode:"as"}` to
   a `.sldlfp`: the document reads back at that path, and `feature_list` shows `LibFeat1` holding `Sketch1`. The same
   save to `.sldasm` is `INVALID_ARGUMENT` naming ".sldprt or .sldlfp". Put in a standard's type folder as
   `<type>\40 x 20.sldlfp`, it made members of 800 mm² (128 000 mm³ on a 160 mm line).
2. **S133, held.** The `LibFeat1` row carries the note "SOLIDWORKS' internal wrapper of the library feature, not a
   fault in the part; its profile is the sketch Sketch1." on the shipped copy, on the copies edited in 3 and on the
   part saved in 1; no other row has a note.
3. **S100 (d), held, on both routes.** The finding's sequence (the first configuration table deleted, `config_add`,
   the four sizes deleted, `sketch_edit`, the 16 segments deleted, two rectangles added, `sketch_finish`, `doc_save`
   in place, `doc_close`) on (a) a copy opened by `doc_open`, and (b) a copy opened outside the server (COM
   `OpenDoc`, as the user would) and adopted by `doc_activate {allowEdit:true}`. The backup of (b) is now a `.sldlfp`.
   Both saved 66–67 KB (the shipped file 74.9 KB, the finding's broken one 41 KB); reopened read-only, `LibFeat1`
   holds `Sketch1` with the eight new lines. On a third owned copy, `doc_save {mode:"copy"}` to a `.sldprt` is
   `VERIFY_FAILED` naming the file written and "SOLIDWORKS dissolved the open part's library feature (it held
   Sketch1)", hint to close without saving; a `doc_save` in place after it is `VERIFY_FAILED` "written without a
   sketch in its library feature". Small: that second save has already overwritten the only good file (a document
   opened by `doc_open` has no backup), while its hint says "open the last good copy (the file before, or
   doc_activate's backup)". The open document was already known dissolved from the first call, so the save in place
   could be refused before writing. Unchanged from the finding: `feature_delete` of the second table of the
   `Tables` folder (`Configuration Table`) is `FEATURE_FAILED` "Could not select"; not reported `ok`.
4. **S102, held.** With a one-configuration copy put directly in a standard folder beside two type folders,
   `weldment_member` with a wrong `type`: "Profiles: <type>, <type>, <copy> (not usable: one configuration)." The
   call with the copy as `type` is refused with the folder-layout hint, as before.
5. **S103, held.** (a) A top-plane sketch of four lines, two along X and two along Z, none touching, default segments,
   `corner:"none"`: 4 members in one feature, `groups` [[Line1, Line2], [Line3, Line4]], the warning naming both
   groups, the check "in 2 groups, one per parallel set", volumes exact (128 000 and 48 000 mm³). (b) `sectionMm`
   equals each body's box across its line: lines along X [0, 20, 40], along Z [40, 20, 0]; a vertical line on the
   right plane at `rotateDeg` 0 [20, 0, 40], at 90 [40, 0, 20], each matching `body_list`.
6. **S127, held.** A 2:1 detail of a 1:2 plan with no `atMm`: `centerMm` [330.967, 178.306] = the centre of `boundsMm`
   [286.627, 133.966, 375.307, 222.646] (88.7 mm, holding the 64 mm circle); `drw_info` the same values.
   `drw_view_edit move` to [340, 230]: `centerMm` [340, 230], check "outline centre read back"; the PDF shows it there.
7. **S128, held.** (b) The same detail, with a hole table on the sheet at [150.8, 45.0, 295.6, 118.8], was placed
   clear of it. (a) An auxiliary with no `atMm` square to a slanted edge of the 1:2 plan: "No free spot of 155 x 110 mm
   … along its alignment … Pass atMm, or give 'Drawing View1' a smaller scale.", with the overlap warnings; the same
   on a 1:5 plan alone: "moved 1.2 mm along its alignment … to the first free spot", no overlap.
8. **S130, held.** A vertical cut on the plan with `atMm` [80, 140]: placed at [80, 178.2], warning "… is at [80,
   178.2] mm, not at atMm [80, 140]: a section view keeps its alignment …". 3 hatched faces.
9. **S131, held.** `drw_table_add {kind:"hole"}` on the top plan, no `face`: the floor, 6 countersunk rows, `resolved`
   "face (default)" F25, check "face F25 by default: toward the viewer, the most holes, 6 hole(s); next of 4 other
   face(s): 1".
10. **A hole table's default place lies over the title block** (new, small; bears on S128). The table of 9 with no
    `atMm` ("default below the view") went to [150.8, 45.0, 295.6, 118.8], over the title block, with a warning. The
    free-space search S128 gave views does not place tables.
11. **A cut line's letters overlap a table and a view label, with "no overlaps"** (S14, met again). The vertical cut of
    8, drawn after the table, put its lower letter on the table's header row and its upper letter on the other
    section's label (PDF); its result said "no overlaps with other views or their annotations".
12. **`doc_close` of a part an open drawing uses: `VERIFY_FAILED` with a hint that misses** (new). `doc_close
    {discard:true}` on an owned part whose drawing was still open: "… is still open after CloseDoc. Hint: A dialog may
    have interrupted the close; check dialog_list." No dialog was up; the drawing held it (`doc_list` then showed the
    part `dirty: false`, its changes gone), and closing the drawing later said "SOLIDWORKS also closed: <part>". Not
    reported `ok`; the hint could name the open drawing that references it.
13. **`doc_activate {allowEdit:true}` on a document opened read-only says nothing** (new, small). The result was
    "Active and targeted." with `access` still `readOnly`; nothing said `allowEdit` did not apply.
14. Small: a drawing saved by `doc_save {mode:"as"}` and then exported to PDF read `dirty: true`, and `doc_close` was
    refused `DIRTY`, with no change made in between.
15. Held, regression: the part, force rebuild 174 346.977 mm³, 221.42 g, area 116 546.84 mm², box 233 × 68.28 × 174;
    STEP export and `doc_open` of it, 16 surface bodies (S5, as before); a hinge assembly read-only, interference 0;
    the hand-built two-part assembly read-only, 2 components, plate fixed, shaft 2 mates without error, 127 402.659
    mm³; a 1:2 plan with two sections, 1 and 3 hatched faces. Files unchanged.

Sorted into S134 (3), new; S135 (10), new; S136 (11), new, S14 again; S137 (12), new; S138 (13), new; S139 (14), new; S5 (15), met again, the rest of the regression held. Held: S132 (1), S133 (2), S100 (3), S102 (4), S103 (5), S127 (6), S128 (7), S130 (8), S131 (9).

**2026-11-24: a multi-body envelope part from a vendor drawing, a weldment's global changed, the part placed in an assembly, a two-sheet drawing updated**

Build `0.1.0-sw2023-20261124-174916+3276b18`.

1. `feature_extrude` boss whose cap lands coplanar with a face of the body: refused
   `VERIFY_FAILED: ... no cap face at 80 mm along [0, 1, 0]` (stems up to a leg's end
   face) and `no cap face at 142 mm ...; no cap face at -142 mm` (a mid-plane boss whose
   two caps met two side members' inner faces), rolled back though right. Worked round
   both times with `keepOnFailure: true` and `body_list` (+26 138 and +1 817 600, as by
   hand): four calls lost. S64 (m), met again twice in one part; the proposal there
   (accept a face of the merged body in the cap's plane) would have saved all four.
2. `sketch_add` rectangle `{corners}` on the Front plane, its corners on the projection of
   two model edges (a plate's outline over existing members): `FEATURE_FAILED: SOLIDWORKS
   could not create the rectangle`, hint about degenerate geometry, which it was not. The
   same four corners as a closed `polyline` were drawn at once. Likely the inference S80
   is about, refusing outright here. Workaround: polyline. New, near S80.
3. `feature_extrude` mid-plane boss of a plate whose end edge met another body's edge along
   a line only (edge to edge, no face shared): `FEATURE_FAILED: SOLIDWORKS created no
   feature (the API returned nothing)`, hint on profile closure and depth. The cause was the
   line contact (non-manifold); run 40 further over the member, it built at once
   (+1 725 000 as figured). The unused sketch had to be deleted afterwards. Proposed: the
   hint names edge-only contact with an existing body as a cause. Bears on S64.
4. `sketch_constrain` on a closed 8-line profile (3 lines fixed, 2 horizontal, 1 vertical,
   a midpoint to the origin, 3 lengths): result `constrained: "under"`; then a horizontal
   and a vertical dimension each refused as over-defining ("SOLIDWORKS made it a driven
   reference dimension"). `sketch_info` and `model_review` (info) still read under, the
   geometry right. Either the status or the over-define refusal is wrong; nothing said
   which. New.
5. Missing: a tool to make another drawing sheet current. `drw_annotation_list {view}` on a
   view of another sheet refused `View ... is on sheet 'Sheet1', not on the current sheet
   'Sheet2'. Hint: ... switch sheets in SOLIDWORKS.` Worked round with `vba_run`
   (`swDoc.ActivateSheet`), one call. Proposed: a `sheet` argument on the drawing tools, or
   `drw_sheet_setup {activate}`.
6. `doc_close {save:false}` of a weldment part saved in place earlier in the session
   refused `DIRTY` after its drawing was opened, rebuilt, saved and closed; the part had not
   been edited since its save. Closed with `save: true`. Likely the drawing's rebuild
   updating the cut list; worth knowing before reading `dirty` as an edit. New, small.
7. Held: `asm_mate_add` distance put the component on the far side and said so in a
   warning; deleted and added with `flip: true`, origin read back as planned. `feature_mirror {features}` of features not touching the mirror
   plane: "no faces", its hint to use `bodies` right; with `bodies` it held. `equation_set`
   on a weldment global: volume delta to the hand figure to 0.3 mm³, the cut list followed.

Sorted into S64 (1), met again; S80 (2), part (d); S64 (3), part (q); S143 (4), new; S65 (5), part (m); S139 (6), met again. Not filed (7): held, no item.

**2026-11-25: seven parts and two assemblies modelled from a design doc, printed plates and stock envelopes, then checked against a neighbouring assembly**

Build `0.1.0-sw2023-20261124-174916+3276b18`.

1. S65 (f), met again: `sketch_add` of two slots (`{from, to, widthMm}`) returned 2 lines
   and 2 arcs each with `relationsBefore: 0` in the next `sketch_constrain`. Each slot
   took 4 `tangent`, 1 `equal`, 1 `horizontal` before its centres and width defined it;
   done on two plates, 20 steps a sketch, 19 to 33 s. Held once added.
2. New, missing: a dimension from a sketch point to model geometry. `sketch_constrain`
   `{dimension:"horizontal", entities:[{type:"vertex", at:[...]}, {at:[...]}]}` refused:
   "'steps[2].entities[0]' resolved to vertex V1, but this parameter needs sketch_segment
   or sketch_point or origin". Wanted: two holes placed from the tip of a tilted plate,
   so they follow it. Workaround: dimensioned from the origin and driven by equations of
   the same global variables as the tip (4 more equations). Proposed: a model vertex or
   edge allowed as a dimension's entity, as SOLIDWORKS allows.
3. New: a centre rectangle's centre cannot be referenced. `rectangle {center, widthMm,
   heightMm}`, then a dimension to `{at: <centre>}`: ENTITY_AMBIGUOUS "2 segments pass
   through [46, -66]: Line5, Line6" (the diagonals); to `{type:"sketch_point", at:
   <centre>}`: ENTITY_NOT_FOUND "No sketch point within 0.01 mm". Workaround: a corner
   dimensioned instead, its equation offset by half the width. Proposed: the result names
   the centre point, or a reference to the diagonals' intersection. Bears on S140's
   wording ("a centre rectangle's own centre point").
4. Small: `asm_mate_add {type:"distance"}` takes only a gap > 0, so a plane offset driven
   by a variable now at 0 is made `coincident` and must be replaced when the variable
   changes. Proposed: distance 0 allowed, or the schema's hint says to use coincident.
5. Held: `equation_set {equations}` set 3 to 6 globals in one call with the volume and box
   in its result, on five parts at a second set and back, each within 0.1 mm³ of a hand
   figure; `feature_sweep` of a two-circle profile (`pierce` on the path) along
   line-arc-line, +657.388 against 657.419; `collinear` with model edges in
   `sketch_constrain` snapped the drawn corners onto the vertices and the dimensions after
   it solved exactly, twice; `asm_interference {includeCoincident:true}` listed the 12
   contacts planned and no overlap; an assembly inserted into another at an origin read
   back within 1 µm; the interference against the neighbour found 2 overlaps of 1058.4 mm³,
   each cross-checked.

Sorted into S65 (1), met again; S65 (2), part (n); S144 (3), new; S65 (4), part (o). Not filed (5): held, no item.

**2026-11-25: two printed plates trimmed and their bolt pattern cut from 2 x 2 to 1 x 2, read against a neighbour in an assembly**

Build `0.1.0-sw2023-20261124-174916+3276b18`.

1. New, reported `ok` with a wrong-looking field: `model_measure` between two cylindrical
   faces in an assembly (a Ø5.5 hole and a Ø5.2 hole, both axes along Z, `face_list`
   giving `axis: [0,0,1]` for both, and on the other side `[0,0,-1]` for both) returned
   `centerDistanceMm: 0.00497` and `parallel: false`, four pairs alike. The axes are
   parallel; a reader taking `parallel` at its word would think the holes skewed.
   Proposed: `parallel` computed from the cylinders' axes for two cylinders (or cones), or
   left out when the tool did not compute it.
2. Missing, small: `dimension_list {feature:<linear pattern>}` gives two counts and two
   spacings (`D1`..`D4`) without saying which direction each belongs to. Told apart by a
   `dimension_set` of a count to 1 and a `face_list {surface:"cylinder", radiusMm}` after
   it (the volume, +285.1, was the same for either direction). Proposed: the direction
   (1 or 2, and its reference) in each row. Bears on what `edit`-type work needs from a
   dimension's meaning.
3. Slow: `face_list {surface:"cylinder", radiusMm:2.75, near, withinMm:95}` in an
   assembly of 46 components took 33.4 s, where the same query just before the parts
   were changed returned in a few seconds. Not reproduced; noted for timing.
4. Held: a linear pattern's direction-1 count set to 1 by `dimension_set` (accepted, the
   pattern left as a 1 x 2), the seed moved and an outline line moved in one call,
   -13 254 mm³ against -47 x 47 x 6 by hand, exact on both plates; `asm_interference`
   after it gave each remaining overlap as the strip's 16 x 2.8 x 6 = 268.8 mm³.

Sorted into S145 (1), new; S146 (2), new. Not filed (3, 4): a slow `face_list` not reproduced, a timing note (3); held (4).

**2026-11-25: a printed nozzle with a tilted slot, two stock envelopes and a hose sweep, a mount extended by rollback, components replaced and added in a subassembly read from its parent**

Build `0.1.0-sw2023-20261124-174916+3276b18`.

1. S80 / S140, met again on this build: `sketch_add` of a corner rectangle
   `[[-36.2, 14.6], [-31.6, -14.6]]` on a planar face 1 x 30 (a slot's floor, its edges
   converted as construction) came back with `"coincident: a model edge, Line19 end"` and
   no warning that anything moved; `sketch_info` then read that side at x -31.891, 0.29
   from where it was drawn, and the next `sketch_constrain` linear dimension on it was
   refused as over-defining (made driven, removed). No model edge of the part lies on that
   line that the session could find. Workaround: the four lines deleted and drawn again 1.3
   clear, then placed by dimensions (3 calls). S140's warning did not fire.
2. New, reported `ok`: in the same sketch, after point 1, `sketch_info` and
   `sketch_finish` listed a dimension `D1@<sketch>` of value 0 that no step had made. It
   stayed after the four lines were deleted (`relations 13 → 5`) and redrawn, and it is in
   the cut feature's dimension list after `feature_extrude`. `model_review` says nothing
   of it. Not removed; nothing seems to depend on it.
3. New, a check that can pass on stale data: three components inserted and mated in an
   open subassembly, unsaved; then on its open parent `asm_component_list {allLevels}`
   listed the subassembly with its old 9 children and `asm_interference` ran over those 9,
   both `ok` with no word that the subassembly had changed in memory. Only after
   `doc_save` of the subassembly and `doc_rebuild {force:true}` of the parent did the
   parent list 12 and the interference cover the new parts. Proposed: the parent's
   listing and interference warn when a subassembly is dirty or its child count differs
   from the subassembly document open beside it.
4. After that `doc_rebuild {force:true}` (no errors), `model_review` on the same parent
   gave `needs_rebuild` ("the model needs a rebuild"); a plain `doc_rebuild` (0.27 s)
   cleared it. And the forced rebuild left every document the parent references dirty,
   read-only and foreign ones included (about 30), so a session must take care to save
   only its own. Proposed: the forced rebuild's result names the documents it left dirty.
5. Held: `feature_extrude {cut, direction:"0.64278761,-0.766044443,0"}` cut a plenum
   from a slot's floor away from the tilted tip face, -1 800 as figured; a profile with
   a construction axis, an angle of 50° and two flanks at 15° to it fully defined in one
   `sketch_constrain` of 15 steps, the body exact to the hand figure (23 251.963 against
   23 252); `asm_replace` re-attached three plane mates and closed the old part's
   document; `asm_mate_add` distance first solved on the far side (origin -57 where +57
   was meant), its result saying so in "at 57 mm along the normal of b [-1, 0, 0]" and
   `originMm`; deleted and added again with `flip:true`, it warned it had flipped and
   landed right. Each part's second set of variables gave its volume to the hand figure.

   Added by the same session's main agent, from the item's own account of its cost (50
   min, 273 calls, 375k tokens for three new parts, a mount edit and their mates):
   about 15 calls went on renaming sketches and features one per call, and about 10 on
   equations set one per call; a batch form of `feature_rename` and `equation_set` was
   missing. `sw_status` and `doc_list` each returned 36 documents in full (the user's
   foreign documents included) and were read several times for context, with an
   all-levels `asm_component_list` of 46 children: an estimated 60-80k tokens. A filter
   (`dirty` only, owned only, one assembly's documents) would have done. The server
   reported success throughout.

Sorted into S147 (2), new; S148 (3, 4), new; S149 (5), new. Before its fix: S140 (1), build 20261124-174916.

**2026-11-25: reading two parts the owner had edited by hand, interference, STEP export**

Build `0.1.0-sw2023-20261124-174916+3276b18`, SOLIDWORKS started 16:08, read at about 18:15.

1. S58 (b), met again, with a pattern: `equation_list` on two parts warned of the
   restart state. In both, every global with a negative constant read 0 (`= -30.578mm`,
   `= -16.284mm`, `= -6mm`, `= -66mm`), every positive one read right (`= 50deg`,
   `= 30mm`, `= 46mm`), and every derived row read only its literal part (`"X" + 10mm` read
   10, `"X" + 46mm` read 46, `-"Y" - 9mm` read 0), as if each variable on a right-hand side
   were 0 and a negative result clamped to 0. `dimension_list` in the same minute read
   every driven dimension right (30.578, 56, 92, ...), and the volumes matched the
   models. No write was made, so whether `equation_set` is refused was not tried. Worth
   knowing for S58: the state's first visible sign here was negatives only; a session
   checking a positive global alone would have missed it. The warning itself held.
2. Held: `model_export` of a part over an existing STEP with `overwrite:true`
   (`replaced:true`), and a new STEP, both one solid, AP214; `asm_interference` 0
   overlapping, `model_review` clean on the parts and the assembly.

Sorted into S92 (1), met again; S118 (1), checked. Not filed (2): held, no item.

**2026-11-25: reconnecting after the owner restarted SOLIDWORKS**

Build `0.1.0-sw2023-20261124-174916+3276b18`, server process started 16:32, read at 18:40.

1. S89, a case its fix does not cover. After the owner closed and restarted SOLIDWORKS,
   `sw_status` and `sw_connect` both gave `NOT_CONNECTED: SOLIDWORKS is running (pid …)
   but can't be reached over COM: it may still be starting, or it runs with different
   privileges …`. The one `SLDWORKS.exe` alive had started 4 h before, from its exe
   (command line the bare exe path, no `-Embedding`), with no main window (handle 0),
   a 30 MB working set and `Responding: True`: a SOLIDWORKS that was closed but whose
   process never exited, so no fresh one had started. With no `-Embedding`, the S89
   hint falls back to "still starting", which is wrong for a process hours old with no
   window. Proposed: a process out of the running object table with no main window and
   a start time minutes old or more is reported as a leftover of a closed SOLIDWORKS,
   the hint "end SLDWORKS.exe (pid …) and start SOLIDWORKS from its exe". Cost here: the
   run blocked, and one owner round trip.

Sorted into S150 (1), new.

**2026-11-25: a new part from a face sketch, an assembly with two concentric mates, interference**

Build `0.1.0-sw2023-20261124-174916+3276b18`, SOLIDWORKS started 18:42 by the owner, read at about 19:10.

1. S89, met again, a sign of it: `sw_status` reported `solidWorksStarted` "2026-11-25 14:44:02"
   (the start time of a windowless leftover `SLDWORKS.exe`, one of two processes) while the
   server was attached to the other, started 18:42:33. A later `sw_status` in the same
   session read 18:42:33, the attached process's. So the field seems to name another process than the
   attached one (not proved; it read right the second time): a session that checks "was it restarted" by this
   field is told yes or no by the wrong process. Proposed: report the attached process's
   id and start time, and list other `SLDWORKS.exe` as leftovers. Server reported success.
2. S58 (b) not met: on SOLIDWORKS freshly restarted, `equation_list` of an existing part read
   its negative globals right (`-103.5`, `-36`), and `equation_set` of seven globals, three
   of them negative, on a new empty part read back right. A fresh restart is not the state.
3. `sketch_start` on an angled planar face, then `sketch_convert` of the whole face
   (to dimension from its edges): the four converted lines are real geometry, so the
   sketch had 3 closed contours and a cut would have removed the face's outline. One more
   call, `sketch_construction_set` on the four lines, made it 2 (the circles). Not a fault;
   worth a line in the tool's description: convert a face's edges as construction.
4. `sketch_constrain` with a `horizontal` relation between two circle centres and then
   linear dimensions from a centre to a converted line: fully defined, and the sketch's
   dimension list then carried a `D1` of 0 that no step created and nothing reads
   (both sketches, and again in a second part). A harmless dimension of value 0 appears
   after the relation; the result reports success and the geometry is right. Unexplained.
5. `asm_interference` with `components` naming one component inside a subassembly, with
   `includeCoincident:true`, in an assembly that holds the subassembly: `touching` 0 and
   `count` 0, though the same component touches three others inside its own assembly
   (those are the subassembly's inner pairs, not checked from outside). Right, but the
   result reads like "touches nothing"; its `checks` line said "0 of the 2 involve ...",
   which is the honest part. A note that inner pairs of a subassembly are not looked at
   would stop a misreading.
6. Held: `asm_mate_add` coincident (anti_aligned) between two faces on tilted planes, then two
   concentric mates on parallel holes, picked by `at` points on the cylinders: fully
   constrained, no mate error, the inserted component did not move (origin 0,0,0 before
   and after), `model_measure` centre distance 0 on both pairs. Hand volumes matched on
   every step (cut -95.426 against -95.4, boss 38 400 against 38 400).

Sorted into S150 (1), new, S116 again; S92 (2), a line in (c); S151 (3), new; S147 (4), new; S152 (5), new. Not filed (6): held, no item.

**2026-11-25: a swept shell part with mirrored tabs, two plates' outline sketches grown, an assembly mated by holes**

Build `0.1.0-sw2023-20261124-174916+3276b18` (the registration of the entry above, not read again), SOLIDWORKS process started 18:42:33, met at about 20:30.

1. S92 met again, on the process the entry before called fresh (S58 (b) "not met" at
   19:10). About 1 h 50 later `equation_set` of three positive globals on a new empty part
   was refused with S58 (b)'s message, and again after the part had its first feature.
   `equation_list` of an existing part read its negative globals as 0 and every dimension row
   0, with S112's warning (right). What was new: three rebuilds of that part (an outline
   sketch edited, a cut added) did not apply the zeros: its thickness stayed 6 and every
   volume matched the hand figure (+38 764.1, -190.852). So in this state the reads are wrong
   and the writes refused, while the stored values held through rebuilds. Data for S92 (c):
   the state came on inside one process after about two hours of sketch edits, mates and
   saves, no restart between. Workaround: no equations, every size typed; the part's
   second-set round was not run. Not reported `ok`.
2. `model_measure` between a sketch spline and a cylindrical face it crosses: `NOT_SUPPORTED`
   "SOLIDWORKS reported no applicable measurement", twice. Expected a distance of 0 (or the
   crossing point). Workaround: sketch points on the curve either side of the crossing, each
   measured against the face, `centerDistanceMm` against the face's radius telling which
   side a point is on (inside the wall: 121.73 between 120 and 123); 6 calls where 2 were
   meant. Proposed: when Measure returns nothing for a curve and a face, report whether they
   intersect (distance 0). Not reported `ok`.
3. `model_measure` to a whole body: `b: {type:'body', at:[...]}` was refused "'at' works
   for face, edge, vertex and sketch_point; use 'name' for body", and then
   `b: {type:'body', id:'B13'}` was refused "needs face or edge or vertex or plane or axis
   or point or sketch_segment or sketch_point or origin or coordsys". The first hint points
   at a form the tool does not take (S64). Missing: a distance from an entity to a body (the
   minimum over its faces), the plain way to read a clearance; each face was measured
   instead.
4. A sketch with collinear relations to a base feature's edges: after the base sketch's
   outline was changed (those edges shortened, one cut back by 100), the dependent sketch
   and its cut came back with rebuild warning `swFeatureErrorUnknown`
   (`sketch_finish`'s warnings said so, good), while `sketch_info` of it read
   `constrained: "fully"` and the same relation counts, nothing about dangling relations;
   the geometry had not moved. Workaround: the two related lines deleted and drawn again with
   dimensions to the origin at the same values, 4 calls a part, `model_review` then clean.
   Proposed: `sketch_info` names relations whose external reference is lost, and the
   warning says "dangling relation" where SOLIDWORKS knows it.
5. Missing: changing an existing sketch dimension while its sketch is open.
   `dimension_set` refuses an open sketch, and a new dimension on the same point was refused
   as over-defining (clear, right). The only way left was to delete the line carrying the
   point and draw it again, 2 calls more. Proposed: `sketch_constrain` takes an existing
   dimension by name with a new value.
6. S65 (e) met again: arcs drawn in centre form end to end at exactly the same coordinates
   were not merged (`ManyOpen`). Drawn 0.3 to 0.6 off and joined by `coincident`, held on
   six junctions in three sketches; `sketch_add` of a polyline whose end lay exactly on an
   existing segment's end merged it and said so ("merged onto ... (Line5 start)").
7. Lesson, a wasteful pattern of the session's own: six `model_measure` calls sent in
   parallel; three were dropped `BUSY` ("could not start within 20 s") and sent again. Send
   measures one at a time.
8. Held: `feature_sweep` of a 3 x 172 rectangle along a path of three tangent arcs, the
   profile on an offset plane at the path's start with the path on its edge: +94 760.6
   against 94 757 by hand, its check "1.016 x profile area x path length" explained by the
   offset to the convex side. `feature_fillet` with `propagate:false` on edges that end
   tangent to others failed with a hint naming each pair and saying to turn `propagate` on:
   exact, and with it the fillet held (-68.48 against -68.7). A coincident and two concentric
   mates on a mirrored tab's holes: fully constrained, the component did not move, centre
   distance 0 on the other side's two pairs.

Sorted into S92 (1), met again; S118 (1), checked; S153 (2, 3), new; S154 (4), new; S65 (5), part (p); S155 (6), new, S65 again. Not filed (7, 8): a lesson for callers, measures sent one at a time, `BUSY` by design (7); held (8).

**2026-11-25: two plain plates with a hole cut each, two flat wall parts (one a mirror part), an assembly mated by a face and holes**

Build as the entry above (not read again), same SOLIDWORKS process.

1. `asm_interference` with `components` naming one part that sits inside a subassembly of
   the open assembly (`includeCoincident: true`) answered `count 0`, `touching 0`, with the
   check line "listed 2 pair(s): 2 overlapping, 0 touching ...; 0 of the 2 involve <the
   part>". The part does touch its neighbours inside the subassembly (the same call in the
   subassembly itself listed 5 touching pairs for it): the parent assembly does not check
   components of one subassembly against each other, and the result does not say so. A
   reader takes "0 touching" for a part that rests on others. Proposed: when every
   component named is inside a subassembly, say that pairs inside it are not checked and
   name the subassembly. Reported `ok`, true for what it checked.
2. `part_derive {kind:"mirror"}` made a part of one `Mirror part` feature that stays linked
   to the source part's file (a change of the source reaches it); the result's checks name
   volume and box only and do not say it is linked. Not a fault, a thing to know before the
   mirrored part is treated as independent. `material_set` on it afterwards worked.
3. `ref_plane {kind:"offset", base: front, offsetMm: -92}` reported its dimension as
   `D1@<plane>: 92` (positive) with the plane at Z -92: the sign is in the flip, not the
   value. A later `dimension_set` of 92 would be read as the same plane. Not a fault, a
   thing to know when reading `dimension_list`.
4. Held: `feature_extrude` cut `through_all_both` from a sketch on a plane through two
   solids' boundary (a plate whose far side carries a flange elsewhere): volume exactly the
   hand figure (4 x pi x 2.25 squared x 6). `asm_mate_add` concentric with `at` on a hole's
   cylindrical face of each component, in part coordinates: solved, fully constrained after
   a coincident and two concentric mates, the component did not move. `model_measure` of two
   cylindrical faces gave `centerDistanceMm` 0, and of a planar face against `{name:"right"}`
   the plane-to-face distance (30), a way to place a face against a plane no part holds.

Sorted into S152 (1), new; S151 (2, 3), new. Not filed (4): held, no item.

**2026-11-26: a printed plate revised: a bolt pattern grown, sketch rounds, a thinned region and an edge rim**

Build `0.1.0-sw2023-20261124-174916+3276b18`.

1. `dimension_set` of a linear pattern's direction-1 count, 1 to 2 (a 1 x 2 pattern of a
   through hole, made earlier with direction 1 unused), reported `ok`,
   `volumeDeltaMm3: 0`, no warning: the new column went along SOLIDWORKS' default sense
   of direction 1, off the body, and formed nothing. Expected -285.1 (two Ø5.5 x 6
   holes). Caught only by the hand figure. Workaround: the pattern deleted and made
   again by `feature_pattern_linear {direction:"-x", direction2:"-y"}`, which checked the
   instance faces (3/3) and flipped direction 1 itself ("SOLIDWORKS' default ran the
   other way"); 3 calls with the rollback. Proposed: `dimension_set` on a pattern's count
   checks what `feature_pattern_linear` checks (instance faces formed), or at least warns
   when a count change leaves the volume unchanged. Bears on S125 (an instance that
   formed nothing) and S7 (`dimension_set`'s checks).
2. `sketch_fillet` takes one corner a call: 9 corners of one closed outline, 9 calls
   (~1.2k characters each), every one `ok`, tangent, the sketch fully defined after. A
   `corners: [{at, radiusMm}, ...]` batch would make it one. Missing option, S65.
3. Held: `sketch_convert {entities:[{where:{ofFace:"F..", loop:"outer"}}]}` of a plate's
   flat face took its 23-edge outer loop and none of its 10 hole edges, one call, total
   length checked; `sketch_offset {segments:[one of them], chain:true, side:"inward",
   distanceMm:3}` offset all 23 and the band extruded to an area of exactly
   3 x perimeter - 9π (2 361.946). `feature_fillet {faces:[the band's top face]}` rounded
   both its loops (45 faces) in one call, volume as figured (-760.3).
4. Held: `feature_delete {deleteAbsorbed, deleteEquations}` of a feature with its sketch,
   volume to the thousandth of the hand figure twice; `equation_set` of 7 globals in one
   batch and back, +13 776.844 against +13 776.8 worked by hand, the part back to the
   same volume.

Sorted into S156 (1), new; S65 (2), part (q). Not filed (3, 4): held, no item.

**2026-11-26: a left part remade in place as the mirror of the right one, two sheet-like parts edited, an assembly's mates remade**

Build `0.1.0-sw2023-20261124-174916+3276b18`.

1. Missing option, `part_derive {kind:"mirror"}`: it writes a new file only. A left part whose file is already in an assembly (its fixed base) had to keep its name and path, so the mirror was made in place in 3 calls: `part_derive {kind:"insert"}` of the right part, `feature_mirror {bodies}` about the Front plane, `body_delete` of the inserted body. Each call held (volumes, reflected vertices). Proposed: `part_derive mirror` with `into: <the target document>` doing those three, or a note in its description that the in-place route exists.
2. Wasteful call, `part_derive {kind:"insert"}` then `feature_mirror {bodies:[<the inserted feature's name>]}`: refused `ENTITY_NOT_FOUND: No body named 'extender wall R'`, the body being `<extender wall R>-<Lip screw holes>`. The insert's result names the feature but gives no body id; one call lost each time until `body_list` was read. Proposed: the insert's result lists the new bodies' ids, as `feature_mirror` and `body_delete` do.
3. `body_delete` names its feature `-1` (a `DeleteBody` feature), seen twice; `feature_rename` of `-1` worked. Proposed: a readable default name ("Body-Delete1") or a `name` input, as `feature_mirror` has.
4. `feature_delete` of a `MirrorStock` feature (SOLIDWORKS' Mirror Part) warned ten times "SOLIDWORKS also removed 'Surface Bodies1' (absorbed by ...), which was not planned" for the folders that feature carries (`Solid Bodies1`, `Planes1`, their `___EndTag___` entries). Nothing wrong was removed; the warnings are noise. Proposed: those folder types left out of the "not planned" list.
5. Held, worth knowing: `asm_mate_add` took face ids (`F630`, `F655`) copied from an `asm_mate_list` read earlier in the same session, after the parts on the other side of those mates had been rebuilt, and resolved them to the right faces.
6. Held: `feature_mirror {bodies}` of an inserted body gave 128 894.458 mm³ against the source's 128 894.445 (0.013, tessellation), reported with its reflected-vertex check; read as a match.

Sorted into S65 (1), part (r); S157 (2, 3, 4), new. Not filed (5, 6): held, no item.

**2026-11-26: two printed parts from a written plan, one with five configurations by design table**

Build `0.1.0-sw2023-20261124-174916+3276b18`.

1. Missing option, `config_table`: its columns take a dimension, `$STATE`, `$PRP`, `$MATERIAL` and `$CONFIGURATION`, but not a global variable (SOLIDWORKS' design-table column `$VALUE@<name>@equations`). A size set per configuration (a bore diameter, five values) could not be the global variable the plan named; the dimension it drives was configured directly, holding the printed radius, (D - 0.3)/2, not D. Held: five configurations created, each rebuilt and read back, volumes exact against the hand figure. Proposed: a global-variable column, so the configured value is the size the plan names and the sketch's equation does the arithmetic.
2. `feature_pattern_linear` with two directions returns `dimensions` as `D4`, `D2`, `D3`, `D1` (two counts and two spacings, the counts marked `count`), with nothing saying which spacing is direction 1 and which direction 2. Both read 55 at the nominal, so the session guessed `D3` = direction 1 and checked it only at a second set of variables, by `face_list` of the instance cylinders (±60 against ±55). Reported `ok` both times. Proposed: each dimension labelled with its role (`spacing1`, `count2`), as `sketch_offset` names its distance.
3. `sketch_convert` of a face's outer loop then `sketch_offset {chain:true, side:"inward"}`: the sketch then lists `D1@<sketch> = 0 mm` beside the offset's `D2 = 2 mm`, in `sketch_finish`'s and the extrude's `dimensions`. Nothing explains it; `model_review` was clean and the second set held (the offset driven by a variable, 2 to 3). Proposed: the result says what `D1` is (likely the offset feature's own parameter), or leaves it out.
4. Held, worth knowing: pads drawn 1 mm clear of the rim's edges and set `collinear` with the model edges (10 relations, 8 dimensions, one `sketch_constrain` of 43 s) followed the walls exactly at a second set (+30 798.035, the hand figure to 0.02).
5. Held: `feature_revolve {cut:true, axis:{name:<centerline>}}` of a half profile on an offset reference plane (centerline drawn past the profile, `collinear` with its edge on the axis), -10.430 against 10.430 by hand, coaxial check passed; its pattern 4 x 2 gave 7 instances at -10.43 each.

Sorted into S65 (1), part (s); S146 (2), new; S147 (3), new. Not filed (4, 5): held, no item.

**2026-11-27: scenario test of S101, S123, S140, S141, S142, S144, S155 and S160, with part A rebuilt in full and a short regression run**

Build `bin\0.1.0-20261127-085502` (`serverVersion` `0.1.0-sw2023-20261127-085502+51b6387`).

1. **S101, held.** A closed staircase of 100 lines on the front plane, each its own entity, in
   one `sketch_add`: 20.66 s (`sw_status` `recentOps`), no `TIMEOUT`, `endsMerged` 100, one
   closed contour of 100 segments.
2. **S123, held.** A 100 × 60 × 20 block's sketch reopened (`sketch_edit` `segments: 4`, the
   centre rectangle's diagonals not counted), one corner chamfered 10 in the sketch:
   `sketch_finish` `segments: 5` and `dimensions` `D3@<sketch>` once; reopened, `sketch_edit`
   `segments: 5`, `sketch_finish` the same, `dimension_list` of the sketch the one dimension;
   volume 119 000 (120 000 − 1 000).
3. **S144, held.** A centre rectangle 100 × 10 off the origin: the result carries `centerMm`;
   a horizontal dimension from the origin to `{at:<centre>}` and a vertical one to
   `{type:"sketch_point", at:<centre>}` were taken (46 and 66, no warning). On a second one,
   0.05 mm off its centre along the long centre line: `{type:"sketch_point"}` refused
   `ENTITY_NOT_FOUND` "...; nearest: [-60, 40] (on Line11, Line12), 0.05 mm away"; plain `{at}`
   took the point with the warning "no sketch point within 0.01 mm of [-59.95, 40], and Line11,
   Line12 pass through it; used the sketch point [-60, 40] where they cross, 0.05 mm away."; a
   model point `{at:[-60, 0, -40]}` (the same centre, top plane) projected and taken, 40.
4. **S155, held.** A slot of two lines and two centre-form arcs at exact coordinates, one call:
   4 merges, closed. Tangent arcs r 120 and r 60 sharing an end at an angle typed 36.87: the
   warning "Arc4 start 0.000107 mm from Arc3 end at [196, 72]" with the three ways to join
   them; the same pair typed 36.8699 merged; two lines 0.3 mm apart not warned.
5. **S140, held.** (a) On a 195 × 5 × 10 block, a corner rectangle on its front face from
   [100, 40] to [-95, 43]: the warning names `corners[1]` [-95, 43] to [-95, 42.5] (0.5 mm), the
   implied corner [100, 43] the same, and the `midpoint` relation to a model edge, not the
   corner's `coincident`. (c) A centre rectangle 8 × 8 and a corner one 8 × 8 each warned
   naming their `equal`; a 10 × 12 not.
6. **S141, held.** A trapezoid on the front plane (bottom 70 fixed, sides 60°, top 133.508
   wide symmetric about a fixed centreline, the right side a 3 mm line and a long one
   collinear): `sketch_constrain` angular 60 between the 3 mm line and the top with `textAt`
   across the vertex warned "'Line5' 133.509 to 6.491 mm ... dimension_set 'D1@Sketch1' back to
   119.999999"; after `sketch_finish`, `dimension_set` 120 silent, 60 warned the same with
   "back to 120", 120 again silent and the extrude exact (55 964.845). No false alarm in the
   design-intent batches of part A (a width 120 → 130 → 120 among four values).
7. **S142, held.** A hexagon, its construction circle dimensioned Ø24, its six lines deleted:
   `removed` lists the circle, and the warning names it ("construction circle, diameter 24
   mm"), the relations that went with it (tangent, diameter) and `D1@<sketch>` = 24 mm lost.
8. **S160, held on its own case.** A frame outline (a top member and two posts) 142 mm in
   front of the front plane, extruded 40; on the front plane a corner rectangle from
   [-755, 964] to [-105, 974]: `checks` "drawn as 4 lines, made horizontal and vertical:
   SOLIDWORKS refused it as a corner rectangle ...", 2 horizontal and 2 vertical, 4 points, one
   closed contour, no drift warning; a rectangle clear of the edges drawn as before. A frame of
   another shape first tried (an L outline 132 to 142 mm in front, corners at its joint) was
   drawn by SOLIDWORKS as a corner rectangle, with "coincident: a model entity": the fallback
   is not met there, as its record says.
9. **S64 (l), met again (S120 closed 2026-11-22), not a regression.** `contours.regions` reads
   0 for closed contours in two shapes S120's rule does not cover: (a) a closed polyline with a
   construction centreline drawn across it, on a plane with no model geometry (`closedContours`
   1, `regions` 0 at `sketch_add` and `sketch_finish`, twice: a six-sided outline and the
   trapezoid of point 6); the extrudes from them were exact (1 617 000 and 55 964.845);
   (b) two closed four-sided profiles on a planar face that run past the face's outer edge
   (`closedContours` 2, `regions` 0); the boss from them +7 183.229, exact. The same sketches read
   the same on build `20261117-012659`. The count only; the features were right.
10. **Wasteful pattern, small.** The 100-line `sketch_add` of point 1 returned 12.7k characters
    (about 127 a line): each entity repeats `"checks":["1 line created"]` and its merge line.
    For a large call a summary (entities drawn, merges, warnings, contour) with per-entity rows
    only where something differs would carry the same.
11. **Regression, held.** Part A rebuilt in full in a new document: volume at each step
    1 617 000 → 201 850.83 → 160 562.414 → 174 928.873 → −318.086 → 174 346.977, the 7.5°
    angle taken with `textAt`, both sketches `fully` in one `sketch_constrain` each, no drift
    warning in any of the four sketches; countersink 6.5 held after a forced rebuild; PETG
    221.42 g; area 116 546.84; bbox 233 × 68.28 × 174; property linked to the wall reads 3,00;
    height 70 → 100 and cut profile 80 → 120 volume unchanged; intent (10°, 4, 240, 130)
    rebuilt, one body, inner face still at z 65, and back to 174 346.977. STEP export and open:
    16 surface bodies, as before (S5). A two-part hinge assembly read-only: interference 0. A
    hand-mated two-part assembly read-only: 2 components, the base fixed, the shaft 2 mates
    without error, 127 402.659. A drawing (owner's template, plan 1:2): both sections, 1 and 3
    hatched faces. A bore's equal 2 mm chamfer on a copy of a part: −134.041 with its legs line.

Sorted into S161 (9), new, S64 (l) again; S162 (10), new; S5 (11), met again, the rest of the regression held. Held: S101 (1), S123 (2), S144 (3), S155 (4), S140 (5), S141 (6), S142 (7), S160 (8).

**2026-11-27: a printed part redrawn in place, a second part's sketch and lip trimmed, a component placed reversed in an assembly**

Build `0.1.0-sw2023-20261127-085502+51b6387`.

1. **S65 (n), met again.** `sketch_constrain {dimension:"linear", entities:[{at:[60,-135.33]}, {at:[x,y,z], type:"edge"}]}` on a sketch on a slanted face was refused "'steps[3].entities[1]' resolved to edge E1, but this parameter needs sketch_segment or sketch_point or origin. Nothing was changed." Wanted: two holes placed from the face's upper edge and its end edges. Workaround: dimensioned from the projected origin, the vertical one written as a closed form of four globals (one equation per sketch, two sketches). No call lost beyond the refused one.
2. **New, a parallel call dropped.** `asm_mate_list` on a 16-component assembly took 21 s; `asm_component_list` sent beside it in the same turn came back "BUSY: 'asm_component_list' could not start within 20 s because 'asm_mate_list' (running for 20 s) is still in progress ... The request was dropped and will not run." The server said so plainly. Lesson: a read of an assembly's mates is not sent beside another call. Proposed: `asm_mate_list`'s cost named in its description, or a queue that waits for a read already running.
3. **Lesson, no mate-delete tool needed:** `feature_delete {features:["Coincident7", ..., "Concentric7"]}` removed six mates in one call, verified.
4. **Lesson, a component turned 180° about a slanted axis:** `asm_component_move {rotation:{axis:[-27,-65,0], angleDeg:180, pointMm:[...]}}` placed it exactly, read back (origin and axes), then `asm_component_set {fixed:true}`. No mate set gives that pose from the part's planes. A later `asm_mate_add` on a part mated to it solved with the mated part's origin at (-6.7E-05, 2.8E-05, 0), the transform's rounding; negligible.
5. **Small, the frames in a mate result:** `asm_mate_add` with `b: {component, at}` in that component's own coordinates (the component turned) warned "no face exactly at [-126.046, -94.187, -61.6] mm (in splitter-1's coordinates); used the nearest one, 0.2 mm away" (the pick was on a Ø2.8 hole at radius 1.6, so right), and gave `pickMm` [-117.734, -97.640, 61.4], in the assembly's frame, unlabelled. With an untransformed component the two frames agree and the difference does not show. Proposed: `pickMm` labelled with its frame, or given in the frame the input used.
6. **Lesson, `asm_component_move {absolute:true}` takes the orientation too:** sent with `translateMm` (the old origin) and `rotation {axis:[0,0,1], angleDeg:0}` to put a turned component back, it reset the component's axes to identity, as its description says ("makes them the new origin and orientation"); read back at once ("axes read back: x → [1, 0, 0]"). Undone in 2 calls (absolute to the origin, then the 180° turn again). For a return after a travel test, a relative `translateMm` of the opposite step is the safe call.

Sorted into S65 (1), met again; S177 (2), new; S178 (5), new. Nothing to file (3, 4): held. Not filed (6): the tool did as its description says.

**2026-11-27: a hole in a part's sketch replaced by a slot, a part lengthened by a new global, a component's tilt range checked in an assembly**

Build `0.1.0-sw2023-20261127-085502+51b6387`.

1. **S86 (b), met again, the other way:** `sketch_delete` of an equation-driven circle (its two position dimensions each driven by an equation, its diameter driving an `equal` to a second circle) reported `"removed":["Arc1"]`, "relations 6 → 2", and nothing about dimensions or equations. The diameter dimension, held on the deleted circle, went too, leaving the second circle with no size. The new dimensions added next took the freed names: `D1` the slot's width, `D2` the second circle's diameter, `D3` a position. `equation_list` after `sketch_finish` showed that the two equations on the old `D2` and `D3` had been **deleted** with the circle, so nothing bound to the new `D2` (a diameter, which the old equation would have set to 102.562). Safe here, but no result said so: the session expected a rebinding (as S86 (b) records) and had to read `equation_list` to know. Proposed, with S86 (a): `sketch_delete` lists the dimensions and equations that went with the segments.
2. **Lesson, `equation_delete` / `equation_set` refuse while the sketch is open** (`SKETCH_STATE`), so equations on dimensions a sketch edit renames cannot be fixed before `sketch_finish` rebuilds with them. A sketch edit that may free dimension names is read with `equation_list` right after `sketch_finish`.
3. **Held, a tilt range checked by a relative rotation:** `asm_component_set {fixed:false}`, `asm_component_move {rotation:{axis:[0,0,1], angleDeg:-19.669, pointMm:[pivot]}}`, `doc_rebuild` (a part mated to it followed), `asm_interference`, then the same rotation +19.669 and `fixed:true`: origin and axes read back to the original within 0.001. The relative form avoided the `absolute:true` orientation reset met earlier.

Sorted into S86 (1), met again. Nothing to file (3): held. Not filed (2): a lesson, the refusal right.

**2026-11-27: a tilted plate given an arc slot, an arc notch and a redrawn wedge profile, with equations**

Build `0.1.0-sw2023-20261127-085502`.

1. **`model_review` clean on a sketch that broke at the first change of a variable.** A hole sketch on a planar face held a zero offset of that face's outer loop (construction lines) as its references. A later cut (inserted before it by rollback) notched that face's boundary; at the nominal values the part rebuilt and `model_review` read 0 errors, 0 warnings, while `sketch_info` showed the offset loop now carrying 8 extra non-construction segments along the notch and `contours.problem: "ManyOpen"` with `constrained: "fully"`. The first `equation_set` of other variables gave error 51 (`swSketchErrorExtRefFail`) on that feature, and it stayed in error after every variable was set back (`doc_rebuild {force:true}` the same). Workaround: the offset loop deleted, the holes dimensioned from the origin by closed forms, about 5 calls. Proposed: `model_review` warns of a sketch whose contour status is not closed while its feature uses it, and of an offset/convert loop that gained segments.
2. **`equation_set` back to the nominal named no feature.** The call that broke it listed `featureErrors` with the feature and code; the call that set the values back said only "The rebuild reported problems; feature_list shows features with errors", with the volume still the model without the holes. Proposed: the same `featureErrors` list on every call whose rebuild has errors.
3. **Lesson, 3-point arcs and their centres.** Concentric 3-point arcs drawn with approximate mid points do not share a centre point; a centerline drawn to that centre merges onto one arc's only, and a later `{at}` there takes the nearest (warned, correctly). Held: arcs related `concentric` and `tangent` first, then the centerlines drawn to the solved centres (read from `changed` or `sketch_info`), which then merged.
4. **Held, `sketch_add` reporting ends left 0.000365 mm apart** (a centre-form arc's angles rounded) with the fix in its warning; the cap redrawn by start/mid/end merged.

Sorted into S179 (1, 2), new. Nothing to file (4): held. Not filed (3): a lesson, the warning right.

**2026-11-28: two cut profiles redrawn in place in two parts, a reversed part unfixed and mated on its holes, interference at both ends of its travel**

Build `0.1.0-sw2023-20261127-085502+51b6387`.

1. **`sketch_constrain`: S42's mirrored-shape warning fired on a shape that was right** (S42, Closed, met as a false positive). A closed annular-sector profile (two concentric 3-point arcs, two lines) with a construction line from the arcs' centre to its foot on one line; angular dimension first, then relations, radii, the centre placed from the origin, then a horizontal and a vertical dimension between the centre and the foot. Steps 11 and 12 warned "'Arc6' moved 0.958 mm for a value that changed by 0.184 mm ... The sketch may have solved to the mirrored shape". The `changed` list and every corner read back within 0.001 of the hand-figured points, and the cut came to its figure (0.02 %). The "value changed" is from where the foot was dragged to by the earlier relations, not from where it was drawn, so the ratio compared a small step with the whole profile's move. Reported `ok` with the warning; no workaround needed, the corners were read instead. Proposed: the warning compares against the geometry after the previous step, or names the corners for checking rather than a mirror.
2. **Lesson, held: the angle between two lines that meet only at a virtual sharp,** dimensioned first at the value between the rays as drawn, `textAt` inside that wedge, solved right in both parts (55°, then bound to a global + 30 by `equation_set`). The bare `30` drew the units warning, as expected for an angle.
3. **Lesson, held: a reversed part placed by a transform and fixed, replaced by mates.** `asm_component_set {fixed:false}`, then `concentric` of the part's hole with a slot's end arc (a partial cylinder), `concentric` of an arc slot's end with another slot's end, and a `coincident` of faces, anti-aligned: fully constrained, no redundant warning. The other end of the travel was checked by `feature_suppress_set` on one mate, a temporary mate, `asm_interference`, then `feature_delete` of the temporary one and the first unsuppressed; a forced rebuild put the part back, read by `asm_component_list {offset, limit:1}`, a small result.

Sorted into S181 (1), new, S42 met again. Nothing to file (2, 3): held.

**2026-11-29: two leftovers of a mirrored end tab removed from a part, one by a driven length, one by a new cut whose sketch converts a notch's edges**

Build `0.1.0-sw2023-20261127-085502+51b6387`.

1. **Missing: no tool moves a feature in the tree.** A cut was appended after the part's one mirror and had to go before it, so the mirror could take it. `vba_run` with `swDoc.Extension.ReorderFeature("<cut>", "<mirror>", 1)` returned `False`, and with the feature before the mirror and location `0` and `2` also `False`; the feature list read back unchanged. The cut's sketch sat on the end face and converted two edges of a feature before the mirror. Workaround: a second mirror of the cut alone, 1 call, both copies verified by `feature_mirror` (2/2 faces at the expected positions). The proper route, delete and redraw after `feature_rollback`, would have cost about 8 calls. Proposed: a `feature_reorder {feature, before|after}` that reports why SOLIDWORKS refuses (a reference to a later face is the likely cause). No open item covers it.
2. **`model_review` on an assembly read `needs_rebuild` right after `doc_rebuild {force:true}`** returned `errors: []`, `rebuilt: true`; no other call between them. The save that followed went through and the file reads clean. Reported as a warning; likely the flag the open's "needs a rebuild" load warning set, not cleared by the forced rebuild. Worth a look: a warning after a forced rebuild reads as a fault that is not there.
3. **Lesson, held: a cut bounded by another feature's edges, made to follow it.** `sketch_convert` of four edges on the face (a notch's arc and line, the knife edge, the bottom edge), `sketch_construction_set` on all four, then the profile drawn with its ends on them (`sketch_add` merged the shared corner onto the converted arc's and line's start) and `concentric`, `equal`, `collinear`, `parallel` and two distances in one `sketch_constrain`: fully defined in 8 steps, 11.7 s. A second set that moved the tip and changed the tilt rebuilt clean, and the volume change matched the notch's own change exactly, so the cut followed.
4. **Lesson, held: `sw_connect {launch:true}`** with SOLIDWORKS closed started it in under a minute; the first `equation_list` read every constant and expression correctly (S92's state not met).

Sorted into S182 (1), new; S180 (2), new; S89 (4), checked. Nothing to file (3): held.

**2026-11-29: a tab's arc ear widened and its end redrawn into a line, two cut leftovers removed, holes resized, a through hole replaced by a blind one and its two mates remade**

Build `0.1.0-sw2023-20261127-085502+51b6387`.

1. **`sketch_constrain` refuses a linear dimension between two parallel lines**: a new line made `parallel` to a construction line through a fixed point (the step held), then `{"dimension":"linear","entities":[{"name":"Line4"},{"name":"Line3"}],"valueMm":4.5}`, with `textAt` and without, and the same from the construction line's fixed end point to the line: each `FEATURE_FAILED: ... SOLIDWORKS created no linear dimension on sketch segment Line4 and sketch segment Line3`, hint "Check that the entities can carry this dimension". Both are lines, parallel, 4.5 apart was the target; the geometry was 0 apart (collinear) at the call, which may be the cause: SOLIDWORKS takes no distance between collinear lines. Workaround, 3 calls: a construction line from the fixed point, `perpendicular` to the line, then its length dimensioned **before** `coincident` of its end on the line (the other order: `VERIFY_FAILED ... conflicts with existing relations`, since the solver shortens the new line to 0 rather than move the arcs' ends). Proposal: on a parallel pair at distance 0, the hint names it and suggests drawing the line off first. No open item covers it.
2. **Lesson: `asm_mate_add` `at` on a component placed with its Z reversed is in the part's frame**, so the hole at part Z +60 is the one at assembly Z -60. Paired crosswise, the second concentric solved `ok`, "solved without errors, axes coincide", with the other component turned 180° about the first hole's axis, 120 off in Z; only the result's `box` showed it. Remade in the right pairs, the second mate turned it back. A result line comparing the moved component's box before and after would flag a move of that size.
3. **Lesson, held: `feature_delete` of a through cut keeps its sketch** (`keptAbsorbed`), its equations on the sketch kept and still driving; the sketch's diameter set by `dimension_set` while unused (0 volume change), then `feature_extrude {sketch, cut, blind 5}` read -61.575 against π 1.4² 5 × 2 = 61.575, `floor at 5 mm`. The new cut lands last in the tree; the mates on the old cut's faces go into error 51 and are remade.

Sorted into S64 (1), part (r); S183 (2), new. Nothing to file (3): held.

**2026-11-29: scenario test of S156, S125, S124, S146, S163 and S164, with part E rebuilt in full and a short regression run**

Build `bin\0.1.0-20261129-201751` (`serverVersion` `0.1.0-sw2023-20261129-201751+f89653a`).

1. **S156, held.** A 100 × 20 × 60 block, a Ø6 through hole at x 40, z -20, patterned 1 × 2
   (direction 1 `+x` 20 unused, direction 2 `+z` 30); `dimension_set D1 = 2`: `volumeDeltaMm3`
   0 with both warnings, "instance(s) (2, 1), (2, 2) formed nothing ... Direction 1 runs off
   the body in SOLIDWORKS' own sense ..." and "went from 1 to 2 and the volume did not change".
   Back to 1 with direction 2 raised to 3 rows 20 apart in one batch: -565.487, no warning. The
   finding's own case also reproduced: the pattern made with `direction:"-x"`, count 1, then
   `D1 = 2`: the new column went to +x, off the block, and was warned the same way.
2. **S156, new point: with count 1 in direction 1, `feature_pattern_linear` reports a sense
   SOLIDWORKS does not use, and the way out the warning names does not work for that case.**
   The `-x`, count 1 pattern above read `directionModel [-1, 0, 0]` and "instance faces at the
   expected positions: 1/1 (1 x 20 mm along [-1, 0, 0] ...)", reported `ok`, while SOLIDWORKS'
   own sense was +x (shown by the count raised to 2). The warning says to make the pattern again
   "by feature_pattern_linear with the direction's sign ..., which checks each instance and flips
   the direction itself": done with count 1 again, it came out the same (no instance to check,
   so no flip). Only with count 2 at once was it flipped ("direction flipped (SOLIDWORKS' default
   ran the other way)"), and a later `D1 = 3` then formed (-1 130.973). Proposed: a direction of
   count 1 is set to the requested sense when the pattern is made (its definition's reverse flag
   read and set), or the result says the sense is not proven and the warning's way names a count
   of 2 or more. Bears on S41.
3. **S156, new point: a spacing that pushes a column off the body is blamed on the direction.**
   A 2 × 3 pattern (direction 1 `-x` 30, made flipped by the server and proven), `D3` (spacing 1)
   set 30 → 100: the warning reads "Direction 1 runs off the body in SOLIDWORKS' own sense;
   flipped, it would run the other way: set the count back, or feature_delete ... and make it
   again ... with the direction's sign". The direction was the one asked for; the new spacing put
   the column at x -60, off a block ending at -50, and flipped it would be at x 140, off it as
   well. Volume +1 696.46, the three instances gone, so the instance list was right. Proposed:
   when the batch set a spacing, the warning names the spacing; the flip line only when the
   flipped sense would put the instances on the body (both senses are tried, per the fix).
4. **S125, held.** A 10 × 10 × 3 boss at x 10..20 on the block's top patterned `-x`, 4 × 30:
   "volume change per instance 300 mm³ (2 of 3 instance(s); place 4 formed nothing and is left
   out)", volume +600.
5. **S125, small: the same result's area line still counts the empty instance.** Beside it:
   "The new faces' area is 2.485 x 3 seed copies: instances overlap, merge or are clipped" and
   "2 of 15 instance faces were not found", both from the one instance that formed nothing,
   with SOLIDWORKS' rebuild warning 51 on the pattern. Three lines for one cause, and the area
   ratio is against 3 copies where the volume line now uses 2. Proposed: the area ratio over the
   instances that formed, and the not-found line naming the empty place as the volume line does.
6. **S124, held.** A bar x ±50, y 0..10, z ±5: R1 on the top back edge (`propagate:false`), no
   warning; R20 on the bottom front edge: -4 702.984, `faceCountDelta` -1, and the warning naming
   F43 (normal [0, 0, 1]) and F39 (normal [0, -1, 0]), each 10 mm wide, the round reaching 20 mm,
   gone. R8 on a plate's four vertical corners (faces 80 and 120 wide) in part E: no warning.
7. **S146, held.** A 2 × 3 pattern, 30 and 20 mm: `D1` count 2 `count1`, `D2` 3 `count2`, `D3`
   30 `spacing1`, `D4` 20 `spacing2`, in the result and in `dimension_list {feature}`; the same in
   a 1 × 2 pattern and in a part saved by an older build (opened read-only, `D3` 90 `spacing1`,
   `D4` 50 `spacing2`).
8. **S163, held.** The U-shaped body (50 × 20 × 10 with a 10 × 10 notch) and a 20 × 20 plate on
   the front plane, mid-plane 20: `FEATURE_FAILED`, the hint now ending "... and that the boss
   does not meet a body it merges into along an edge only (a line, no face shared: non-manifold;
   overlap a face instead)"; volume 9 000 after.
9. **S164, held.** A groove 4 wide and 1 deep across a block's top, `angle_distance` 1 / 60°,
   `flipEdges [0, 1]`: -103.923, "edge E3: 1 mm along a face taken whole (plane [1, 0, 0]; the leg
   ends on F66 (plane [0, 1, 0])), 1.732051 mm along F67 (plane [0, 1, 0])", E4 with plane [-1, 0,
   0], no mixed-sides warning. A second groove 3 deep (the side kept), unflipped: each edge's
   legs on two different planes by id, no warning.
10. **S95, met again in another tool: `feature_rename` marks equation-driven dimensions `driven:
    true`.** A Hole Wizard placement sketch whose two dimensions are driven by equations
    (`"HolePitchX" / 2`): renaming the sketch, and then the hole, listed both as
    `{"name":"D1@<sketch>","value":45,"driven":true}` with no `equation`, where `dimension_list`
    of the same sketch gives them with `equation` and no `driven`. Reported `ok`. A caller reading
    the rename result would take them for reference dimensions. Proposed: the rename result reads
    the dimensions as `dimension_list` does (S95's fix).
11. **Part E rebuilt in full, held**: 10 globals in one `equation_set`, every sketch fully defined
    by one `sketch_constrain` each, no "turned"/"moved" warning; Hole Wizard M6 placement `under`
    with its warning, fully after `sketch_edit` + one `sketch_constrain`; pattern 4 holes
    "direction flipped", -1 026.358, roles given; fillet with `faceDetail` full, 108 553.103 =
    reference; 13 links in one `equation_set`; `model_review` clean after the material; intent
    173 487.816 then 108 553.103, 1 body each; chamfer `equal` 2 on the bore's bottom edge
    -134.041 with the legs line. Pattern count 2 → 3 (a column off the plate): `REBUILD_ERROR`
    (SOLIDWORKS' own error 51), restored, as it should.
12. **Regression, held**: part A read-only, forced rebuild 174 346.977, 221.42 g, area
    116 546.84, box 233 × 68.28 × 174. STEP export and open: 16 surface bodies (S5, as before).
    Hinge assembly: interference 0. Hand-mated assembly: 2 components, plate fixed, 127 402.659.
    Drawing with the owner's template at 1:2: both sections right (1 and 3 hatched faces).

121 calls, 59.9k characters of results, 2 errors (S163's `FEATURE_FAILED` on purpose, the
`REBUILD_ERROR` of point 11); no `sw_help`.

Sorted into S165 (2), new, the run's group 3; S166 (3), new, the run's group 3; S167 (5), new, the run's group 3; S168 (10), new, S95 again; S5 (12), met again, the rest of the regression held. Held: S156 (1), S125 (4), S124 (6), S146 (7), S163 (8), S164 (9). Not filed (11): held, no item.

**2026-11-30: scenario test of S145, S152, S169, S170, S171, S172, S111, S115, S165, S166 and S167, with a hand-mated assembly changed from a parent and a short regression run**

Build `bin\0.1.0-20261130-090728` (`serverVersion` `0.1.0-sw2023-20261130-090728+e614682`).

1. **S145, held.** A 100 × 20 × 60 block with a Ø5.5 and a Ø5.2 hole along y, 40 apart, and a
   Ø4 hole along z: the two y holes `parallel: true`, `axisDistanceMm` 40, their top circular
   edges the same; a y hole and the z hole `perpendicular: true`, `axisDistanceMm` 20; a hole and
   a side face parallel to its axis give neither field. In a hinge assembly opened read-only, a
   Ø5 pin in a Ø5.2 hole: distance 0.1, `axisDistanceMm` 0, `parallel: true`.
2. **S171, held for a spline; new point: a straight line through a hole reports one crossing,
   not two.** A front-plane spline through the Ø5.5 hole: `distanceMm` 0 and both crossings
   ([-22.75, 10.497, 0] and [-17.25, 13.101, 0]); a spline that misses: 12.25 by SOLIDWORKS. Four
   straight sketch lines, each passing through a hole's wall twice (one level at y 10 from x -30
   to -10 across the Ø5.5 hole at x -20; three sloped), each read `distanceMm` 0 with **one**
   point in `crossingsMm`: the level line [-17.25, 10, 0] only (not -22.75); a line (10, 3) →
   (30, 17) across the Ø5.2 hole at x 20 [17.4, 8.18, 0] only (not [22.6, 11.82, 0]), the same
   with a and b swapped; another sloped line its far crossing only. Reported `ok`; the field
   reads as every point where the curve meets the face. Distance 0 is right, the list is short.
3. **S172, held; small: a body by `name` alone is taken for the feature of that name.** A sketch
   point 8 from one body and 12 from another: by id 8 with `nearestFace`, by `{type:'body', at}`
   12, by `{type:'body', name}` both right; a body alone and two bodies refused with a useful
   hint. `b: {name:'Box'}` (the body named after the feature that made it, as SOLIDWORKS names
   bodies) was refused "resolved to feature 'Box', but this parameter needs face or ... or body",
   with no word of adding `type:'body'`, while the description reads "a body (id, name or
   {type:'body',at})". A body's name is nearly always a feature's name too, so the name form works
   only with the type. Bears on S64's kind (a hint that does not name the form that works).
4. **S152, held.** A parent holding a hand-mated two-part assembly as a subassembly (a shaft
   concentric in a plate's bore and on its face) and a cube: `asm_interference
   {components:[<sub>/shaft-1], includeCoincident}` from the parent, 0 touching with the warning
   naming the subassembly; the same call in the subassembly listed the touching pair; a top-level
   component drew no warning.
5. **S169, held.** A cube inserted into the open subassembly, unsaved: the parent's
   `asm_component_list {allLevels}` and `asm_interference` both warned "reads stale here ... holds
   3 component(s), this assembly reads 2 (not read: cube-1)"; after `doc_save` of the subassembly
   and `doc_rebuild {force:true}` of the parent, 5 components and no warning.
6. **S170, held.** That forced rebuild: `leftDirtyOwned` the cube part and the subassembly,
   `leftDirtyForeign` the plate; the shaft, unsaved before the call, not named (as designed). A
   forced rebuild of the hinge assembly opened read-only: `leftDirtyForeign` its two parts.
7. **S111, held.** The hinge assembly's limit angle mate reads `angleDeg` 110, `minDeg` 0,
   `maxDeg` 110; the hinge mate no limit fields.
8. **S115, held.** `dimension_list` on the hinge assembly: 8 rows (the limit mate's and the
   components'); on the hand-mated assembly 21. A listed `D1@Boss-Extrude1@shaft-1` set 60 → 80
   by `dimension_set`: +6 283.185, mates without error, 133 685.844; set back.
9. **S165, held.** A Ø6 hole patterned `-x` count 1 and `+z` 2 × 30 on a block whose +x side is
   off the body: "direction 1 (count 1) set to run along [-1, 0, 0] when its count is raised", no
   flip line; `D1` 1 → 2 formed the new column (-1 130.973). Along an edge reference with count 1:
   the "no instance proves which way" warning; raised to 2 it formed nothing and the warning named
   the way ("along an edge or face reference only with a count of 2 or more there").
10. **S166, held.** A 2 × 3 pattern (`-x` 30, made flipped), `D3` 30 → 100: "Direction 1 runs off
    the body in either sense at the spacing set ('D3@LPattern2' 30 to 100 mm): set the spacing back
    or lower it", no flip line, +1 696.46.
11. **S167, held.** A 10 × 10 × 3 boss patterned `-x` 4 × 30, place 4 off the block: "volume
    change per instance 300 mm³ (2 of 3 ...; place 4 formed nothing ...)", the not-found line
    "2 of 15 ... (place 4 formed nothing; other instances may merge ...)", and no area line (240 =
    2 copies: the empty place no longer counted).
12. **New: equations rebound by name to a remade pattern do not drive it, and `equation_set`
    reports `ok`.** A part whose linear pattern's two spacings are driven by globals
    (`"D3@<pattern>" = "PitchX"`, `"D4@<pattern>" = "PitchZ"`, the seed's placement sketch by
    `"PitchX" / 2` and `"PitchZ" / 2`): the pattern deleted (`feature_delete`, equations kept,
    "'Equations' now has rebuild error 51") and made again by `feature_pattern_linear` under the
    same name, which warned "2 equation(s) ... now bind by name to '<pattern>'", the volume equal
    to the original. Then ten globals in one `equation_set` (the pitches 90/50 → 110/60): `ok`, the
    volume equal to the reference, only "The rebuild reported problems"; `doc_rebuild`, plain and
    forced, gave error 51 on the Equations folder each time; `dimension_list` showed the spacings
    at 90 and 50 with the equations attached, and `face_list` put the holes at x 55 and -35, z 30
    and -20 (the seed moved, the instances did not follow) where ±55, ±30 were meant. Hole
    positions do not change the volume, so no volume check could see it, and `equation_set`
    verified the globals it wrote, not the dimensions that depend on them. Bears on S54 (closed:
    "a feature given that name later takes them over"). Proposed: after a pick-up the server reads
    each picked-up dimension against its equation and warns where they differ (or where error 51
    stays on the Equations folder), and `equation_set` checks every equation-driven dimension,
    not only the rows it wrote.
13. **S92 met again, mid-session.** About 25 calls after point 12 (the globals set back fine,
    then a read-only part rebuilt, a STEP exported and imported, a drawing with two sections, the
    same part reopened, the pattern deleted and remade again), rewriting the two pattern equations
    failed `VERIFY_FAILED` with S92's message (13 rows read 0, restart), a plain two-global change
    likewise, and `"T" = 15mm` on a new part `FEATURE_FAILED` with the restart hint: the messages
    were right. A second server process was in `otherServerPids` throughout. Not restarted (the
    owner's call). Whether point 12 was an early stage of this state is not known: then every other
    equation still drove its dimension.
14. **New: `doc_pack` reports `VERIFY_FAILED` for copies that are right.** An assembly mated by
    hand in SOLIDWORKS (two parts in its folder), opened editable, packed to a new folder: "Some
    copies still reference other files: <asm> → <original folder>\<part> (twice) ... The copies were
    written". With the original closed, the copied assembly opened and loaded both parts from the
    copy folder (`asm_component_list` paths, `doc_list`), 2 mates without error, the same volume.
    A failure reported for a pack that worked; perhaps the check reads the references while the
    originals are still open. Bears on S18 (closed).
15. **Regression, held.** Part A read-only: forced rebuild 174 346.977, 221.42 g, area
    116 546.84, box 233 × 68.28 × 174. STEP export and open: 16 surface bodies (S5, as before).
    Hinge assembly: interference 0. Hand-mated assembly (a copy): 2 components, plate fixed, shaft
    2 mates, 127 402.659, shaft 60 → 80 → 60 from the assembly. Drawing with the owner's template
    at 1:2: both sections right (1 and 3 hatched faces).

158 calls, 76.2k characters of results, 8 errors (two body refusals on purpose; one
`SKETCH_STATE` of mine, a sketch point without `sketch`; point 3's refusal; point 14's
`VERIFY_FAILED`; three in point 13's state); no `sw_help`.

Sorted into S173 (2), new, the run's group 4; S174 (3), new, the run's group 4; S175 (12), new, bearing on S54; S92 (13), met again; S176 (14), new, bearing on S18; S5 (15), met again, the rest of the regression held. Held: S145 (1), S171 (2), S172 (3), S152 (4), S169 (5), S170 (6), S111 (7), S115 (8), S165 (9), S166 (10), S167 (11).

**2026-12-01: a vendor STEP assembly imported, one nested part swapped for a new one, a second part added, the assembly exported to STEP**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `asm_replace` on a part inside an imported STEP's subassembly: refused,
   `INVALID_ARGUMENT: '<sub>-1/<part>-1' is inside subassembly '<sub>-1'. Hint: Replace it
   inside that subassembly, or replace the subassembly.` The subassembly is virtual (the
   import's, no file of its own yet), so "inside that subassembly" had no document to open.
   Workaround, 2 calls, both held: `asm_component_set {suppressed:true}` on the nested name
   (accepted, read back `suppressed`), then `asm_insert` of the new part at the old part's
   `originMm` with the rotation its `asm_component_list` row gave (`[[1,0,0],[0,0,-1],[0,1,0]]`
   as `{axis:[1,0,0], angleDeg:90}`), read back within 0.001 mm, box equal to the old part's
   along the two unchanged axes. Missing: a replace of a nested component in place, or an
   `asm_insert` option taking another component's transform. No open item found for it.
2. `sw_connect {launch:true}`: the client's call was rejected by the user mid-call, yet the
   next `sw_status` showed SOLIDWORKS started that second and `recentOps`
   `"sw_connect" ... "completed (after the caller gave up)"`, `succeeded: true`. A launch the
   client cancelled still ran to the end. Worth a line in the tool's description, or a check
   that the caller is still there before starting SOLIDWORKS.
3. `doc_open` of a STEP written by a newer SOLIDWORKS: an assembly of 33 components, 60 solid
   bodies, no surfaces (S5, not met this time), the components' paths already pointing into
   the STEP's folder before any save. It left an empty part and a second assembly open; the
   message named both and how to close the empty one, which held.
4. Held: `asm_interference {components:[a,b]}` reported `0 of the 7 involve` them, the 7 being
   overlaps among the import's own parts; `model_export` STEP of the unsaved imported assembly
   left the suppressed nested part out and took the inserted ones (52 - 1 + 2 = 53 solids,
   read in the file). No `sw_help`.
5. Same session, later: `doc_save {mode:"as"}` of the imported assembly saved the top file
   only and warned, per component, `which is not on disk (its document is not the server's to
   save)`: the import's own parts and subassemblies (21 documents) are listed `foreign` by
   `doc_list`, though the import made them. Saving them by tools would have taken a
   `doc_activate {allowEdit}` and a `doc_save` each, ~42 calls. Workaround: one `vba_run`,
   `swDoc.Save3(5, e, w)` (silent + save referenced) on the assembly, `ok=True errors=0
   warnings=0`, all 21 written beside the STEP. Missing: a save-with-references option, and the
   import's documents counted as the server's own. Also: the nested part suppressed in point 1,
   asked back to resolved to save it, refused `VERIFY_FAILED ... SetSuppression2 returned 2`;
   it stays suppressed with no file.
6. Same session, later: `equation_set` on a new part, its first equation a global set to a
   number, refused `FEATURE_FAILED: SOLIDWORKS rejected the equation ... though the equation is
   valid`, after two earlier parts in the same SOLIDWORKS process had taken 26 equations
   without fault (S92, met again: it came on the third part of a process ~1 h old, after an
   import of 33 components and a `vba_run` save). Workaround: sizes typed, the equations left
   for after a restart.

Sorted into S186 (1, 5), new; S188 (2), new; S187 (5), new; S92 (6), met again. Nothing to file (3, 4): held.

**2026-12-02: reading two printed parts' joint in an assembly, read-only**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `sw_status`, then `sw_connect` three times over about 8 minutes: `NOT_CONNECTED: SOLIDWORKS
   is running (pid …) but can't be reached over COM: it may still be starting, or it runs with
   different privileges …`. Neither cause held: SOLIDWORKS had been started by the user from
   its exe (parent the Windows shell, command line without `-Embedding`), its main window
   titled, `Responding: True`, readable from the non-elevated session (so not elevated), no
   window of it up but the main one and a hidden helper; one `solidworks-mcp` process, started
   1.5 min after SOLIDWORKS. An outside client's
   `[Runtime.InteropServices.Marshal]::GetActiveObject('SldWorks.Application')` (Windows
   PowerShell 5.1) failed `MK_E_UNAVAILABLE`: the instance never entered the running object
   table. Workaround: the user closed SOLIDWORKS, `sw_connect {launch:true}` started it and
   attached at once; 5 calls and two user round trips lost. S89's and S150's cases do not fit
   (no `-Embedding`, not windowless, not a leftover); S109 met again in kind (responding, out
   of reach, hint fits neither). Proposed: past 3 minutes with a main window and no
   `-Embedding`, the server tries the running object table itself and the hint says "not in
   the running object table: restart SOLIDWORKS", not "still starting".
2. A lesson, with an inconsistency: in an assembly, `model_measure {a:{type:"face", at,
   component}}` reads `at` in that part's coordinates (as the server's instructions say: an
   `at` 0.6 into a part whose origin sits 149 along Y came back `pickMm` at 298.6), while
   `face_list {where:{component, near}}` reads `near` in the assembly's: the part-coordinate
   point found no face, the assembly-coordinate one found it. The measure returned `ok`,
   parallel, distance 0.0003, right only because the face it took runs the part's whole
   length; on a short face the same input would have measured the wrong face or none. The two
   tools could read a component's point the same way, or each result could say which frame it
   used.
3. Held: `asm_interference {components:[five], includeCoincident:true}` told the five's
   touching pairs (0 mm³) from overlaps elsewhere in the assembly; `face_list {surface:
   "cylinder", radiusMm, radiusTolMm, parallelTo}` on each of two components gave four bolt
   holes each with their axes, which compared exactly. No `sw_help`.

Sorted into S189 (1), new; S89 (1), checked; S178 (2), new. Nothing to file (3): held.

**2026-12-02: a vendor STEP assembly imported, one part cut, materials on 16 parts, the assembly swapped into a machine assembly for a rough model**

Build `0.1.0-20261130-090728`.

1. `asm_interference {components:["<a top-level subassembly>"]}` returned `count: 0` with
   "SOLIDWORKS listed 44 pair(s): 44 overlapping; 0 of the 44 involve <it>", reported `ok`.
   The same call with no filter gave all 44, every one a part inside that subassembly
   against another top-level component: 96 473 mm³ of real clash. Expected: a pair whose
   component is `<sub>-1/<child>` counts as involving `<sub>-1`. Bears on S152 (a different
   case: there a component inside a subassembly is named). Workaround: no filter, read the
   pairs. The filtered call alone would have passed a clash.
2. `asm_mate_add` distance, plane to plane, on a subassembly inserted by `asm_insert` at its
   exact place (origin and a 120° rotation read back within 0.001): three mates with the
   distances that keep it there, each needed two tries. Without `flip` the first two moved
   the component to the mirror side (warned), with `flip` the third did; which one keeps
   the inserted side could not be told from `alignment`. After a wrong mate was deleted the
   component stayed where it had moved, so the next try's warning ("put a on the other
   side ... If it should stay on the side it was on ...") compared with that wrong place
   and read as an error on the right result. Cost: 3 extra mates and 3 `feature_delete`.
   Proposed: an optional `expectOriginMm` (or "keep the side it is on") so the tool picks
   the flip itself.
3. Parts written by the server's own STEP import (paths set at `doc_open`, files written
   by `doc_save {mode:"as"}` of the assembly) were listed `access: "foreign"` when opened
   again, "the user's document": each needed `doc_activate {allowEdit:true}` and a backup
   before `material_set`, 17 extra calls. Expected: `owned`, as the assembly was.
4. `doc_close {save:true}` on that assembly closed six subassemblies it loaded, each
   listed dirty and `foreign` just before (dirty from the parts' material change), with
   "SOLIDWORKS also closed: ..." and no word whether they were saved.
5. Wasteful pattern: two calls sent together (`asm_component_list` with `asm_mate_list`,
   then three `model_measure`) dropped all but the first with `BUSY ... could not start
   within 20 s`; `asm_component_list` on an assembly of 83 components ran past 20 s. One
   call at a time on a large assembly.
6. `NOT_CONNECTED` met with S150's neighbour case: SOLIDWORKS had been started by another
   session's server process (its parent; command line without `-Embedding`). The note named
   that process and said not to end it; on the owner's word both were stopped and
   SOLIDWORKS started from its exe, and `sw_connect` attached at once. The note held.
7. Held: `doc_open` of a STEP assembly in a folder of its own put every component's file
   there (its parts share names with an earlier import elsewhere); `feature_extrude {cut,
   through_all_both}` -778.521 against -778.57 figured; `equation_set` of four globals and
   three driven dimensions in two calls, no refusal (S92 not met); `material_set` on 16
   parts, each density read back. Two empty documents (`Part1`, `Assem2`) the import left
   were closed with the assembly they came with.
8. Missing tool: no way to clear an appearance. After `material_set` on parts imported
   from STEP, their colours stayed the STEP's (part, body and face appearances override the
   material's), and `appearance_set` only sets a colour. Wanted: `appearance_set {clear:
   true}` (or a `appearance_clear`) on a part, body, face or assembly component, so the
   material's appearance shows. Left for a `vba_run` macro.

Sorted into S190 (1), new; S191 (2), new; S187 (3, 4), new; S177 (5), new; S189 (6), new; S192 (8), new. Nothing to file (7): held.

**2026-12-02: STEP-imported parts made to show their material's appearance, by `vba_run`**

Build `0.1.0-20261130-090728`.

1. The missing tool of the entry before (point 8, not sorted yet), done by `vba_run` on 17
   parts imported from STEP, each with a material set. Where the colours sat: one render
   material (`color.p2m`) per part on the part, and one on every imported feature
   (`Imported1` ... `ImportedN`, type `BaseBody`, one per body), plus the legacy
   `MaterialPropertyValues` flag on every body; no face had one. What cleared them, in API
   terms: `ModelDocExtension.RemoveMaterialProperty(2, Empty)` (the part's), then
   `Body2.RemoveMaterialProperty(2, Empty)` on each body (the flag), then
   `Feature.RemoveMaterialProperty2(2, Empty)` on every feature (the imported features'
   `color.p2m`). Volumes and materials read the same after, to 0.1 mm3.
2. Traps on the way, 4 macros spent: `Body2.RemoveMaterialProperty2` does not exist
   ("Object doesn't support this property or method"; the body's is
   `RemoveMaterialProperty`). After the part and body calls, `Body2.HasMaterialPropertyValues`
   read False on every body while `GetRenderMaterialsCount2` still read 1, the render
   material's entities the imported features; `DeleteDisplayStateSpecificRenderMaterial`
   with its ids returned False, and `RemoveMaterialProperty` with all bodies selected
   returned True and removed nothing. `HasMaterialPropertyValues` is no check that a colour
   is gone: the render-material count is. On a single-body part where the part's call ran
   before the body's, the part's call removed both render materials at once.
3. Wanted, so it is one call: `appearance_set {clear: true}` on a part (part, bodies,
   features and faces, every display state) or an assembly (component overrides), its
   result the render-material count before and after.
4. Correction to point 1, the same day: the owner looked at the assembly after the save and
   the parts all showed one grey, no different from before, not their materials'
   appearances. The render-material count 0 was taken as the check and was not one. Not
   found why; likely the part-level render material removed (a `polished steel.p2m` on a
   stainless part) was the material's own appearance. A screenshot of two parts of
   different materials, before and after, would have caught it.

Sorted into S192 (1, 2, 3, 4), new.

**2026-12-02: a printed part edited (a plane's offset, a boss, five fillets) and its assembly's mate made again**

Build `0.1.0-20261130-090728`.

1. `doc_activate {doc:"D56"}` (an assembly the session had targeted, still listed by `sw_status` under that handle, `active:true`) failed `DOC_CLOSED: Document D56 ... is not open any more`. The same call by its title, a few seconds later, worked and returned handle D56. The owner had used the document in SOLIDWORKS in between (`doc_rebuild` warned it was "modified outside this server"). Workaround: activate by title. Reported as failure, so no harm; the hint (doc_list) points away from the cause.
2. `model_review` on the assembly, called right after a `doc_rebuild {force:true}` that returned `errors: []`, reported the warning `needs_rebuild` ("the model needs a rebuild"), twice in the session, once after a second plain rebuild too. The rebuild also left a part dirty (`leftDirtyOwned`). Either the review's flag reads a part's dirty state as the assembly's, or the rebuild does not clear it; a session may loop on rebuilds chasing it.
3. A mate on a face that a part edit moved 6 mm (a plane's offset changed in the part) solved without error by moving the component: `asm_mate_list` `inError: 0`, `model_review` clean, `constrained: fully`. Not a server fault, but no tool reports that a fully constrained component moved since the last save; only `asm_component_list`'s `originMm` showed it. A check that compares components' placements against the saved file, or a `moved` list in `doc_rebuild`'s result, would have caught it.

Sorted into S193 (1), new; S180 (2), new; S183 (3), new.

**2026-12-03: a multibody part's broken feature traced to in-context references, the fix abandoned for a rebuild**

Build `0.1.0-20261130-090728`.

1. S154, met again: a sketch whose position came from in-context references to an assembly (the assembly had moved, the sketch with it, 21.74 mm) read `constrained: "fully"` in `sketch_info`, nothing said about external references. `sketch_info` lists only the sketch's own segments; the model edges its relations hold (four, here) appear only as relation type counts. Finding which relation set the position took `vba_run` over `RelationManager.GetRelations` (entities by `GetEntities`, external lines by their end points). No tool lists a relation's entities, says a sketch or feature has external references, or deletes one relation: `vba_run` `RelationManager.DeleteRelation` did, returning True.
2. With that one coincident deleted and the sketch still open, `sketch_info` still read `fully` and the relation count one fewer, and `sketch_constrain` refused a horizontal dimension as over-defining twice (on two different line pairs). After `sketch_finish` the sketch read `under`. Either the open sketch's status is not re-solved after a relation is deleted by the API, or the refusal came from a relation not yet found; not told apart.
3. `doc_undo {steps:1}` right after that `sketch_finish` did not undo the sketch's change: it reopened the sketch (warning "an undone step was leaving it") and reported `volumeDeltaMm3: -29265.271`, the features after the sketch rolled back while it is open. A session that means to drop a sketch edit has no tool to leave a sketch discarding its changes; `sketch_finish` then `doc_undo` is not that.
4. Lesson: read-only calls sent in parallel serialize; one returned `BUSY: ... could not start within 20 s` while another ran 2 s. Send them one at a time.

Sorted into S154 (1), met again; S184 (1), new; S143 (2), met again; S65 (3), part (t); S177 (4), new.

**2026-12-03: a multibody part's one body removed by its features, and an imported part mated in its place**

Build `0.1.0-20261130-090728`.

1. S5, met again: `doc_open {path:<a .STEP>, readOnly:true}` imported 12 surface bodies and no solid (`solidBodies: 0`, `surfaceBodies: 12`), reported as success with the counts stated, and the warning that `readOnly` applies to SOLIDWORKS files only. The same STEP opened by the owner through File > Open gave one solid of the expected volume (81 218.657 mm3, the box equal).
2. Lesson: `feature_delete {dryRun:true, deleteAbsorbed:true}` on the 18 features that built one body of a five-body part listed them and their 12 sketches, nothing else depending on them; run for real, `volumeDeltaMm3` was exactly that body's volume (-65 445.167) and the four other bodies summed to the new total. The way to remove a body together with the features (and the in-context references) behind it, where a Delete Body feature would keep them.
3. `model_review` after that edit reported `error` "2 geometry fault(s)"; `model_check` put both (`GeomStateSelfIntersect`) on a body no deleted feature touched, its volume unchanged. Not a server fault, but the review cannot say whether a fault is new: a session must run `model_check` before its first edit to tell.

Sorted into S5 (1), met again. Nothing to file (2): held. Not filed (3): a lesson; the faults were the model's own.

**2026-12-03: an assembly with in-context virtual parts re-mated (a frame moved onto a bracket, a conveyor onto a part's face, legs lengthened)**

Build `0.1.0-20261130-090728`.

1. `asm_mate_add` that moved a component whose in-context features are referenced by other parts reported success, `moved: [<frame>]`, nothing else. Two other virtual parts with unlocked in-context references followed the moved geometry and changed shape on that solve: one body +34 781.7 mm3 (four members each 21.74 longer), another +9 007.8 mm3 (59.43 tall where it was 37.69). Neither the mate's result nor `model_review` (no error) said so; found by `body_list` on the frame, and by the owner on the other. Wanted: the mate's (and `doc_rebuild`'s) result names every part whose volume or box changed in that solve, in-context parts especially.
2. Missing tool: no way to list a component's external references with their status, or to lock them. `vba_run` `ModelDoc2.LockAllExternalReferences()` returned `False` on the virtual part, on the assembly, and after `ActivateDoc3` of the part; `Feature.ListExternalFileReferences2` with nine Variants gave `13: Type mismatch`. `Feature.ListExternalFileReferencesCount` worked (counts per feature). The owner locked them by hand (External References > Lock All), after which the same move left the part unchanged.
3. Lesson: `asm_component_move` of a component back to its old place, then `doc_rebuild`, was pulled back again by a mate to another component that had been moved with it; that one had to be moved back first. The move's warning named the mates, which was enough.
4. A coincident mate whose face was covered by a later boss in the part (the face became internal) failed at the next rebuild `swSketchErrorExtRefFail` / "mate not satisfied", as a warning on the mate group; deleted and made again on the new face.

Sorted into S183 (1), new; S185 (2), new. Nothing to file (3): held. Not filed (4): the model's own, reported as SOLIDWORKS gave it.

**2026-12-03: a sloped printed cover part, then placed and mated in an assembly**

Build `0.1.0-sw2023-20261130-090728`. No open item names these.

1. `edge_list {where:{ofFace:"F97"}}` on a face of a component, in an assembly of 47
   components, hit `TIMEOUT` at 50 s and finished at 108 s; the next `view_screenshot`
   was refused `BUSY`. `model_measure {a:{id}}` (area, perimeter) and a two-face
   `model_measure` (distance) gave what was needed in 4 s each. Lesson: in a large
   assembly, size a face by `model_measure`, not by its edges.
2. `equation_set` with a value that made a side-wall outline cross itself (its bend
   raised above a fixed top line) reported `error 51 swSketchErrorExtRefFail` on that
   sketch and the features after it. The sketch holds collinear relations to model
   edges, so the name read as a lost reference; the cause was the outline folding. One
   value back (48 for 45) rebuilt clean. Wanted: when a driven sketch fails, say whether
   its contour is still a valid loop.
3. `feature_extrude` of a boss whose region met an earlier feature only along a line
   (a lip's end against a wedge's corner) returned `FEATURE_FAILED ... the API returned
   nothing`; the hint's non-manifold line was the cause. Ending the lip 0.5 short held.
   Two calls, both direction variants, before the hint was read.
4. `sketch_add` of a `rectangle` on the Top plane snapped one corner to a projected
   model edge (`coincident: a model edge, Line3 end`), so a later horizontal dimension
   on that side was refused as over-defining. Reported in the result; read it before
   dimensioning.
5. `asm_interference` listed overlaps with a body that is hidden in its part (two of
   3 164 mm³), with nothing saying it is hidden; found by `face_list {near}` naming the
   body, then the part's `body_list` (`hidden: true`). Wanted: a `hidden` flag per pair.

Sorted into S177 (1), new; S179 (2), new; S194 (5), new. Held: S163 (3), closed; S140 (4), closed.

**2026-12-03: a printed sloped cover edited (a cut's outline redrawn, a feature removed, its plate lowered) and a subassembly moved in an assembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `sketch_constrain` (horizontal dimension, origin to a line) refused: "would over-define
   the sketch (SOLIDWORKS made it a driven reference dimension)", hint "Delete the dimension
   or relation that already fixes this size (sketch_info lists them)". The size was fixed by
   a coincident relation from a line's endpoint to a model edge, left after `sketch_delete`
   of the line beside it. `sketch_info` lists relations by type and count only
   (`"coincident":1`), not which entity holds one, and no tool deletes a relation, so the
   hint could not be followed. Workaround, 4 calls: a line drawn across the two side lines,
   `sketch_trim` of each side line's piece beyond it (the endpoint went with its relation, the
   segment kept, so a later sketch on the face it cuts stayed attached), the new line's ends
   trimmed. Wanted: relations listed per entity, and a relation delete. Not reported `ok`.
2. `sketch_finish` on an open sketch with no segments: result `"sketch":"<name>",
   "segments":0`, nothing more; SOLIDWORKS had dropped the empty sketch, and the next
   `feature_delete` of that name failed `ENTITY_NOT_FOUND`. Wanted: the result says the empty
   sketch is gone.
3. Seven `sketch_info` calls sent in one turn: six ran, one came back `BUSY: 'sketch_info'
   could not start within 20 s because 'sketch_info' (running for 0 s) is still in progress`
   and was dropped. Lesson: calls run one at a time; a batch of reads longer than about 20 s
   in all loses its tail.
4. S174, met again: `model_measure {a:{type:"body", name:"<body>", component}}` refused
   "'a' resolved to feature '<body>' ... but this parameter needs body", with `type:"body"`
   given, the body named after the feature that made it.
5. `asm_interference` on a 13-component assembly with a part holding a hidden body: 40 pairs,
   about 30 of them against the hidden body, with nothing saying so (met before, the entry of
   the same day on a sloped cover, point 5). Telling the real pairs apart took `face_list
   {component, near, withinMm}` at the overlap centre (it named the hidden body) and the
   part's `body_list` for its box.

Sorted into S184 (1), new; S195 (2), new; S177 (3), new; S174 (4), met again; S194 (5), new.

**2026-12-03: two printed parts edited (Hole Wizard diameters changed, a cut and a ledge added before a mirror, the mirror remade) and an assembly that mates them rebuilt**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `dimension_set` on a Hole Wizard hole's `Hole Dia.@<placement-cut sketch>` (an M5
   clearance, 5.5 to 5.2) worked and was verified: the volume change matched
   pi/4 x (5.5² - 5.2²) x depth x holes exactly (+30.254 mm³), and the pattern and mirror of
   the hole followed. No tool edits a Hole Wizard hole's size; this is the way until one
   does. Reported `ok`, correctly.
2. `feature_delete` of a mirror in a part, then `feature_mirror` remade over the same seeds
   plus new ones, broke a mate in an assembly that held a face of the old mirror instance:
   the assembly's `doc_rebuild {force:true}` then listed `Mates` error 51
   (`swSketchErrorExtRefFail`) and the coincident `mate not satisfied`. Neither the delete
   nor the mirror can know of the assembly, but neither result warned that the deleted
   feature's faces might be referenced from outside the part. A lesson: before remaking a
   mirror or pattern in a part an open assembly mates, list that assembly's mates on the
   part (`asm_mate_list`) and plan their remake.
3. `doc_rebuild {force:true}` of the assembly returned `leftDirtyOwned` naming both parts
   just saved (no change made to them since): a second `doc_save` of each was needed. The
   result said so, which is right; it costs two calls after any parent rebuild.

Sorted into S185 (2), new. Held: S170 (3), closed. Nothing to file (1): held.

**2026-12-03: an edit to a part in an open assembly: a sketch redrawn, a mirror remade, a one-sided cut**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Six `sketch_info` calls sent in parallel, read-only: five returned, one failed `BUSY:
   'sketch_info' could not start within 20 s because another operation is still in
   progress`, the request dropped. Calls serialise; parallel read-only calls are not a
   saving and can be dropped. Retried alone, it held. A lesson for sessions (send reads
   one at a time) or a longer wait for read-only tools; no open item names it.
2. `sketch_constrain` refused a length dimension on a new line as over-defining: a
   dimension of a deleted line had stayed on the kept line's endpoint. Right, and the
   hint pointed at it ("Delete the dimension or relation that already fixes this size").
   There is no tool to delete one sketch dimension by name, so the kept one was driven by
   an equation instead. Missing: a dimension delete in the open sketch.
3. `feature_mirror` remade over a face an assembly mate used (a mirror instance face): the
   mate re-resolved with no error, read by `model_review` of the assembly with no rebuild
   call. The same remake broke a mate in an earlier session (entry above): not certain
   either way.

Sorted into S177 (1), new; S184 (2), new. Not filed (3): not settled either way; the case that broke is in S185.

**2026-12-03: an assembly's lost mate remade, suppressed components deleted, a part sketch's broken in-context reference replaced**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S154, met again, in-context form: a part sketch with one relation to a sketch point of
   another component (made in context in the assembly) read `constrained: "fully"` and 13
   relations in `sketch_info`, with no word of the external entity; `model_review` of the
   part gave only `swFeatureErrorUnknown` on the sketch and its extrude, and of the
   assembly `swSketchErrorExtRefFail` placed on `MateGroup` while the referenced component
   was suppressed, then on the part's component once it was deleted. Found only by
   `vba_run`: `Feature.ListExternalFileReferences2` named the referenced entity
   (`SketchEntity of <component><1>`, status 4), and the relation manager's entities read
   three segments (`Arc3`, `Line2`, `Line6`) that `GetSketchSegments` and `sketch_info`
   leave out: the hidden reference curves of converted entities and model-edge relations.
   Proposed: `sketch_info` and `feature_info` name a feature's external references, the
   component and entity and their status (in context, out of context, broken), and
   `model_review` lists a broken one by the feature that holds it.
2. Missing tool: deleting one sketch relation. Workaround in `vba_run`: the point selected,
   `SketchConstraintsDelAll` (it took a second relation with it), the second added back
   with `sketch_constrain`; 3 calls.
3. `feature_delete {dryRun:true}` on assembly components listed their dependents (an
   in-place mate, mates, six suppressed `InContextFeatHolder`s) but not that a part
   elsewhere in the assembly held an in-context reference to one of them: the delete went
   through clean and left that part's sketch reference broken (it was failing already, the
   component suppressed). Proposed: the dry run names parts with external references into
   the components to delete.
4. `asm_mate_add` with `b:{id:"F117"}`, an id read from `asm_mate_list` of a mate in error,
   took the face with no pick point and solved with 0 mm: worked as hoped.

Sorted into S154 (1), met again; S185 (1, 3), new; S184 (2), new. Nothing to file (4): held.

**2026-12-03: an assembly edited: components deleted, two parts mated on a motor shaft, a subassembly placed on a frame**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `asm_mate_add` (a concentric, then a plain parallel of two planes) to a floating
   subassembly, in a parent of about 25 mates: `REBUILD_ERROR` "SOLIDWORKS reported an
   over-defined assembly", hint "Nothing can move to satisfy it: both sides are fixed or
   already constrained". The cause was elsewhere: two existing mates on other components
   (an in-place mate of a virtual part and a face coincident to a bracket) disagreed by
   21.74 mm. A forced `doc_rebuild` read clean until any new mate made SOLIDWORKS solve the
   whole set; then 8 to 10 mates with no part in the new one went to error 51. Found by
   suppressing one of the pair and reading which components moved (four moved 21.74).
   Proposed: on over-defined, the hint lists the other mates that went into error, and
   says a conflict among existing mates is likely when none of them touches the new
   mate's components.
2. The first failed concentric's rollback said "Rolled back: deleted Concentric3" and left
   the subassembly moved 21.74 mm (origin z 37.587 to 59.326), with no word of it; the
   next `asm_component_list` showed the new place. A failed distance mate in the same
   session said "moved back". Reported as failed, correctly; the move was not undone.
3. `asm_component_move {absolute:true}` on that floating subassembly read the new origin
   back within 0.001 mm; the next forced `doc_rebuild` (clean) put it back at the place
   item 2 left. Twice. `fixed:true` right after the move held it.
4. No tool deletes an assembly component: `feature_delete` does it, the dry run listing
   its mates as dependents, `deleteChildren` removing them. Worked; no description says
   so.
5. `model_measure` of two parallel planar faces of two components returned `angleDeg: 0,
   parallel: true` and no distance. Expected the normal distance.
6. `asm_mate_add` angle, `alignment:"aligned"`, between a part's plane and the assembly's
   plane: the arm landed on the mirror side of the one wanted, twice (two parts inserted
   with opposite axes); `flip:true` on a second call gave the right one. The result's
   rotation told it at once: one wasted call each.
7. No tool saves a virtual (in-assembly) part to its own file. `vba_run` on the assembly,
   `GetComponentByName(...)` then `Component2.SaveVirtualComponent(<path>)`, did it in one
   call: true, the component renamed to the file's name, its mates kept, a forced rebuild
   clean; the assembly and the new part each needed a `doc_save` after. Proposed: an
   option on `asm_component_set` or `doc_save`.

Sorted into S196 (1, 2), new; S183 (3), new; S151 (4), part (d); S197 (5), new; S191 (6), new; S186 (7), new.

**2026-12-03: an existing hand-made part edited (an arc's centre moved by a new dimension, features added, holes moved), and its assemblies rebuilt**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `sketch_constrain`, a horizontal dimension from the origin to an arc's centre after
   deleting the construction line that had set it: `ok`, and a warning "'Arc2' moved 7.44
   mm for a value that changed by 2.837 mm ... The sketch may have solved to the mirrored
   shape". It had not: freed of the line, the centre slid along the circle through the
   arc's fixed start point, so the arc's move was bound to exceed the value's change. A
   false alarm; the next `sketch_info` showed the intended shape. Proposed: the warning
   compares a moved segment against the change only where the segment is not one the
   dimension itself places (here the arc owns the centre point).
2. `doc_rebuild {force:true}` on an assembly listed under `errors` an entry
   `{"feature":"<subassembly>-1","type":"Reference","code":51,"error":"swSketchErrorExtRefFail","warning":true}`:
   a warning filed under errors, and named by the subassembly. `model_review` on that
   subassembly named the component inside it (an in-context part whose external
   reference had moved). Two calls where one would do. Proposed: report the component
   path inside the subassembly, and list warnings apart from errors.

Sorted into S181 (1), new; S179 (2), new.

**2026-12-03: an in-context part's sketch redrawn without its external references; every open document saved**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **No tool saves every dirty document.** Asked to save everything open, the session had
   37 dirty documents, most of them `foreign` (dirty from an assembly rebuild only, the
   user's own files). `doc_save` saves one target per call, and a `foreign` one needs a
   `doc_activate {allowEdit:true}` first: about 74 calls. Workaround: one `vba_run`
   looping `swApp.GetDocuments`, parts first then assemblies, `Save3(1, e, w)` on each
   whose `GetSaveFlag` is set and not `IsOpenedReadOnly`: 36 saved with `err=0 warn=0`,
   one read-only skipped, and a second `vba_run` read one dirty left, the read-only one.
   Proposed: `doc_save {all:true}`, the same order (parts, then assemblies bottom-up), the
   read-only ones listed as skipped, the dirty ones left after it read back.
2. **Redrawing a sketch whose external references broke held in five calls**, no fault:
   `sketch_edit`, `sketch_delete` of every segment (the result read `relations 11 → 0`,
   the external ones with them), `sketch_add`, one `sketch_constrain` to fully defined,
   `sketch_finish`; the extrude over it rebuilt with no repair and the assembly's
   `swSketchErrorExtRefFail` warning was gone after a forced `doc_rebuild`.

Sorted into S187 (1), new. Nothing to file (2): held.

**2026-12-03: a material's appearance lost with a STEP's colours, brought back**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`material_set` with the material the part already has reports `ok` and changes
   nothing**, its appearance included: on a part whose render materials had all been
   removed (count 0, so the default colour shows), `material_set {name:"AISI 304"}` read
   back "AISI 304" and the density, and the part stayed default blue-grey. Workaround, one
   `vba_run`: `SetMaterialPropertyName2("Default","","")`, then the material again;
   `Extension.GetRenderMaterialsCount2(2, Nothing)` then reads 1, the file the database
   names (`polished steel.p2m`). Proposed: `material_set` reports the render material it
   leaves (file, count) and, given the same material, re-applies it when the count is 0,
   or says the call was a no-op.
2. **No tool lists a part's or an assembly's render materials** (appearances), nor removes
   or re-applies one; `appearance_set` only colours. Reading them took `vba_run` on
   `GetRenderMaterials2` and, per component, `GetMaterialPropertyValues2(2, Nothing)`.
   Proposed: `appearance_list {doc}` giving each render material's file and its entities,
   and the components with an appearance of their own.
3. **`swApp.CloseAllDocuments(False)` in `vba_run` closes the target too, and the call
   ends `ENTITY_STALE`**, its `Echo` lines lost; `doc_list` then read empty. Harmless here
   (every document was saved), but the output said nothing of what was closed.
4. **Applying a library appearance (`.p2m`) needs `vba_run`**: `appearance_set` takes an
   RGB only. Held in one macro for 6 parts: `Extension.CreateRenderMaterial(<p2m>)`,
   `AddEntity` (the part, a body, or faces picked by `GetBox`), then
   `AddDisplayStateSpecificRenderMaterial(rm, 1, names, id1, id2)`. A part-level one
   replaced the material's (count stayed 1); body and face ones stack over it (count 2).
   The document's save flag stayed clear after it, so `SetSaveFlag` before `Save3`, or
   the save writes nothing. Proposed: `appearance_set {appearance:"<p2m name or path>"}`
   beside `colorRgb`, with the same targets.

Sorted into S192 (1, 2, 4), new. Not filed (3): a macro closed the target itself; the stale error right.

**2026-12-03: a subassembly inserted into a large assembly and mated to a part two levels down**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`asm_interference {components:["<sub>-1"]}` with a top-level subassembly named
   reported `count: 0` while eight pairs involved its children.** Its check line: "SOLIDWORKS
   listed 10 pair(s): 10 overlapping; 0 of the 10 involve <sub>-1". The same call without
   `components` listed the ten, eight of them `<sub>-1/<part>-1` against a part of the
   parent or a part inside another subassembly (8 806 mm³ and 2 005 mm³). The filter matches
   the pair's component names exactly, so a name with `<sub>-1/` before it is missed. Reported
   as success; the result was wrong. Near S152 (a component inside a subassembly named), not
   the same: here the subassembly itself is named and its children are outside the match.
   Proposed: a named component matches its descendants too (`<name>/` as a prefix), and the
   check line counts them. Test: a subassembly whose child overlaps a part of the parent, the
   subassembly named (fails now: `count: 0`).
2. **Held: a mate between a part inside an inserted subassembly and a part two levels down in
   another**, by face ids from `face_list {near}` in the parent's coordinates (`coincident`
   anti-aligned, two `concentric`): each verified, the subassembly fully constrained, no
   redundancy warning with two concentric holes 0.005 off their nominal before the mate.
   `face_list` with `parallelTo:"z"` on planar faces returned nothing where `surface:"plane"`
   alone found both faces with normal ±z; `normal` is the filter for a planar face.
3. **No tool sets one body's material in a multibody part**, and `vba_run` cannot reach it:
   `IBody2.SetMaterialPropertyName2(cfg, "SOLIDWORKS Materials", "5052-H32")` and
   `SetMaterialPropertyName` raise 438 "Object doesn't support this property or method", on a
   body from `GetBodies2` and on one from `Feature.GetFaces()(0).GetBody` alike;
   `GetMaterialPropertyName2` the same. `material_set` sets the part's only. Left to the owner
   by hand. Proposed: `material_set {body}` (a body id or name), read back per body, the cut
   list's MATERIAL with it.
4. **An extrude's start offset cannot be set back to the sketch plane** by `dimension_set`
   ("the value must be > 0 mm (got 0)"); `vba_run` on `ExtrudeFeatureData2.FromType = 0` and
   `ModifyDefinition` held, one call. Proposed: `feature_extrude`'s definition editable
   (`startOffsetMm: 0` meaning from the sketch plane), or `dimension_set` turning 0 there into
   that.

Sorted into S190 (1), new; S151 (2), part (d); S65 (3), part (u); S65 (4), met again. Nothing to file (2): held.

**2026-12-03: a check before an export, SOLIDWORKS already running with another server process attached**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`sw_status` timed out twice**, though its description says it never hangs and works
   while SOLIDWORKS is busy, with 88 documents open (the user's, nearly all foreign), one pid
   in `otherServerPids`. The first call returned `TIMEOUT` at its 15 s limit with
   `attached:false`; `recentOps` later showed it completed after 28 s, succeeded. The second
   returned `attached:true` and its fields, yet carried the same `TIMEOUT` note in `note`,
   so it read as both an answer and a timeout. S149 (b) met again (`sw_status` reading every
   document in full), now as a timeout and not only a cost. `doc_list` afterwards returned
   all 88 in full to check one document's `dirty` flag. Proposed, beside S149 (b): a
   `doc_list {doc}` reading one document, and `sw_status` answering within its limit from
   what it can read, with no stale `TIMEOUT` note on a call that answered.
2. **Held: `model_export` of a foreign, clean part to STEP AP214** by its path, the part open
   in the user's session: one call, verified from the file (header, schema, 1 solid).
9. Point 5 again, later the same day: the four-edge `sheetmetal_edge_flange` kept with
   `keepOnFailure` carried a rebuild warning 51 (swSketchErrorExtRefFail) and `model_review`
   found 6 geometry faults in the body; the call had reported only the volume. Remade as two
   flanges of two opposite edges each: no warning, no fault (volume +544 085 against
   2 × 455.2 × 498.8 × 1.2 = 544 920). Proposed: `sheetmetal_edge_flange` reads the feature's
   rebuild state and the body check before it reports, and refuses edges that meet at a corner
   until it handles them.
10. `doc_rebuild {force:true}` on an assembly leaves every part and subassembly under it dirty
    (`leftDirtyOwned` lists them), with no edit; so does placing a saved part in a new assembly.
    A session that saves its parts before building the assemblies leaves them dirty for the user.
    Workaround: save bottom-up after the last forced rebuild.

Sorted into S149 (1), met again; S198 (9), new; S187 (10), new. Nothing to file (2): held.

**2026-12-03: an envelope block placed and mated in a large assembly; a vendor STEP import abandoned**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `doc_open` of a 4.3 MB AP242 STEP (an assembly written by another CAD system): after
   120 s the call went to the background and failed `DIALOG_BLOCKING` on SOLIDWORKS'
   "The file being read in is not a STEP AP203 or AP214 file. Do you want to continue ?"
   [Yes, No]. `dialog_respond {handle, button:"Yes"}` a moment later: `ENTITY_NOT_FOUND`,
   only the "Progress..." dialog left, the import going on. `sw_status` then read
   `doc_open` "completed (after the caller gave up)", 308 s, `lateCompletions`
   `succeeded: true`; yet `doc_list` showed no imported document, and a 7.5 MB `.err`
   file was left beside the STEP. Expected: the AP242 question answered by the server or
   named before the import starts, and a late-completed import's document listed (or
   its absence said). The import was cancelled by the owner; the `.err` deleted by hand.
2. `asm_mate_add` distance, a component's Top plane to a face of another with normal -Y,
   `alignment: aligned`: the component turned 180° about Z and landed above the face. The
   warning named the side, not the turn. Redone `anti_aligned`, right. Then the
   component's Right plane to the assembly's Right plane, `aligned`, 100: the result read
   the assembly plane's normal as [-1, 0, 0] and put the component at X -100, warned;
   right only with `flip: true`. Each wrong side cost three calls (`feature_delete` the
   mate, `asm_component_move` absolute back, the mate again). Proposed: `distance` takes
   the side wanted (the component's current side by default), so the first call lands.
3. S81, met again: `doc_save` in place of an adopted assembly warned "modified outside
   this server since its last change (by the user?)"; the owner may have saved it by hand
   in the hour before, not known.
4. `sw_status` hit its 15 s limit twice with about 90 documents open (`doc_list` alone
   took 21 s); its document details are what take the time. A lean form without them
   would answer in time.

Sorted into S188 (1), new; S191 (2), new; S81 (3), met again; S149 (4), met again.

**2026-12-03: a STEP export of one part with an assembly session left open**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `sw_status`, the first call of the session, about 80 documents open: it returned with the note "TIMEOUT: 'sw_status' has been running for 15 s and exceeded its 15 s limit", its `recentOps` showing two earlier `sw_status` calls of 28 and 34 s, both "completed (after the caller gave up)". Its description says it never hangs. `doc_list` then answered in full; `model_export` (STEP AP214, overwrite, backup made) went through and verified. S149 (b), the lean `sw_status`, met again, as point 4 of the entry before.
2. `body_list` sent in parallel with `equation_list` on the same part: "BUSY: 'body_list' could not start within 20 s because 'equation_list' (running for 3 s) is still in progress". The two durations disagree (20 s waited, the blocker 3 s old); the retry alone went through. Not covered by an open item found.

Sorted into S149 (1), met again; S177 (2), new.

**2026-12-03: a weldment frame's member with a lost path segment, two members added, stock parts placed in an assembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `equation_set` of six sketch dimensions (`equations`, one rebuild) after two lines were added to a weldment path sketch: the result read `"volumeDeltaMm3":0` while its own `model` read 5 861 414.134 mm³ and 17 bodies against 5 726 418.879 and 16 just before (the same `model` block of the previous `equation_set`). A structural member feature whose path segment had been deleted earlier (rebuild warning 51, `swSketchErrorExtRefFail`) took one of the new lines on the rebuild and made a body along it, +134 995.255. Reported as success; the delta was wrong, the change seen only by setting the two `model` blocks side by side. Expected: the delta from the volume before the call, whatever made the change.
2. No tool edits the segments of an existing structural member (`weldment_member` only creates). The member's lost segment was cleared without one: a line added to the same path sketch was taken into the empty slot at the next rebuild, warning 51 gone (`model_review` 0 warnings). Lesson: a member's lost segment can be refilled by a new line in its sketch, so a deleted path line is better replaced than left. Reading the member by `vba_run` (`GetDefinition`, `Groups`, `Segments`) worked; `.Standard` and `.Type` of `StructuralMemberFeatureData` raised 438.
3. `sw_status` and `doc_list` with a large assembly open and about 850 MB of physical memory free: `sw_status` ran 65 to 90 s, every other call "BUSY: ... could not start within 20 s", then `doc_list` "TIMEOUT ... 50 s"; the process was at about 1 CPU s/s and a 400 MB working set against 1.3 GB private (paging). The owner ended SOLIDWORKS; after a restart, with the part opened alone first and the assembly last, calls took 1 to 20 s. Met again: the first point of the entry above. Proposed: `sw_status` reports free physical memory and SOLIDWORKS' working set against its private bytes, so the cause is named.

Sorted into S199 (1), new; S65 (2), part (v); S60 (3), part (e).

**2026-12-03: two mirrored printed brackets built as native parts and mated into an existing assembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S81, met again. `doc_save {mode:"inPlace"}` of an assembly adopted with `doc_activate {allowEdit:true}` (loaded earlier as a child of another assembly, `dirty:false`, not touched by the user in the session; the server's own two inserts and six mates the only changes) saved, and warned "'….SLDASM' was modified outside this server since its last change (by the user?)." Reported ok; the warning was false.
2. `asm_mate_add {type:"distance"}` of a part's plane to a face, the part inserted at the right place: the mate moved it to the far side (origin 148 → 299 along the face normal), and said so in `warnings` ("put a … on the other side of b … If it should stay on the side it was on, delete the mate and add it again with flip"). `feature_delete` of the mate, then the same call with `flip:true`, put it back at 148. The warning worked; the second, mirror-image mate was given `flip:true` at once and landed right. Cost: two calls.
3. Call pattern: three read-only calls sent together (`asm_component_list`, two `body_list`; later three `face_list`) - the first ran, the others came back "BUSY: … could not start within 20 s … The request was dropped and will not run." Calls run one at a time; sending them in parallel only costs a retry each.
4. S81 again, the same session: a second `doc_save` of the same adopted assembly after only `dimension_set` of two mate distances by the server gave the same "modified outside this server" warning.
5. Calls the client moved to the background while one ran (two `feature_fillet`, a `face_list`) went on in order; the `face_list` queued behind them failed "BUSY: … could not start within 20 s" and was dropped. With fillets of ~25 s each, any call queued behind two of them is lost; send the next only after the last result.

Sorted into S81 (1, 4), met again; S191 (2), new; S177 (3, 5), new.

**2026-12-04: a read-only check of SOLIDWORKS' state before measuring a vendor part**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `sw_status`, the session's only call, SOLIDWORKS up since the evening before with the owner's assemblies open: it came back with the note "TIMEOUT: 'sw_status' has been running for 15 s and exceeded its 15 s limit", its `lateCompletions` listing eight earlier `sw_status` calls of 22 to 124 s, all succeeded. Met again: the 2026-12-03 entry's points on `sw_status` timing out, its description still saying it never hangs. Workaround: the part's volume was measured offline from its STEP with build123d, no further call to the server.

Sorted into S149 (1), met again.

**2026-12-04: reading three printed parts against their models, then planning an equation edit on one**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S92, met again, before any write: `equation_list` on a part opened read-only, the first equation call of the session, warned that globals read rounded (`103.278mm` as 103, `43.85mm` as 43) and all 24 derived rows read 0. The server reported it in its warning, as it should. The edit was held for a restart, which the owner's dirty assemblies left to the owner. The SOLIDWORKS process had started 02:22:51 the same night, so the state came within hours of a start with no `equation_set` in this session.
2. `sw_status` came back with "TIMEOUT: 'sw_status' has been running for 15 s and exceeded its 15 s limit" again, the same night as the entry above, after reads only (`asm_component_list`, `face_list`, `model_export`).
3. Worked well: `model_export` of three parts the owner had open (read-only, `doc_activate` without `allowEdit`) to the scratchpad, 22 to 28 s each, then an OCCT boolean diff against the print STEPs. "Is the model what was printed" was answered without reading features, one of the parts being an imported body with none.

Sorted into S92 (1), met again; S118 (1), checked; S149 (2), met again. Nothing to file (3): held.

**2026-12-04: shortening a frame's legs and changing a printed part's globals, then reading interference in the parent assembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `asm_interference {components:[<six top-level parts>, "<subassembly>-1"]}` in an assembly holding that subassembly: "SOLIDWORKS listed 33 pair(s): 33 overlapping; 5 of the 33 involve …", and none of the 5 with the subassembly, while the unfiltered call listed 28 pairs as `["<part>-1","<subassembly>-1/<child>-1"]`. Naming the subassembly does not match its children's pairs, and nothing says so; read as a clearance check, the filtered result says "no overlap with" the subassembly by omission. Reported ok. Bears on S152 (a component inside a subassembly named), not the same case. Expected: a subassembly named matches every pair with one of its children, or a warning names the pairs left out. Workaround: the unfiltered call, read pair by pair (33 rows, ~6k characters).
2. `model_measure` of two assembly components: refused, "'a' resolved to component …, but this parameter needs face or edge or … body"; `{type:"body", component, id:"B1"}` refused as an unknown id (no `body_list` gives a component's body ids in an assembly). Wanted: the least distance between two components, or a component's body by its name. Workaround: `face_list {component, near, withinMm}` for the faces facing each other, then `model_measure` face to face, 3 calls. Bears on S153 (b).
3. S92: after `sw_connect {launch:true}` (no process running), the first `equation_list` on two parts read globals and derived rows true; `equation_set` and `dimension_set` held for the session. Nothing new; the clean start held.

Sorted into S190 (1), new; S197 (2), new; S92 (3), a line in (c); S89 (3), checked.

**2026-12-08: an assembly copied to a new folder with every part it uses, then widened**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `doc_pack {flatten:false, includeDrawings:false}` on an assembly whose one vendor part references a file already missing on disk (the open reported it in `missingReferences`): refused, "INVALID_ARGUMENT: Pack and Go would leave out <a vendor library part>, so the copies would still reference them. Hint: Check that they can be found". The reference was missing before the copy and stays missing after it; there was no way to tell the tool so. Wanted: an option to leave a reference that is already missing as it is, named in the result. Workaround: the 24 files copied by the shell, every document closed, then one `vba_run` over the copies with `swApp.GetDocumentDependencies2(copy, False, False, False)` and `swApp.ReplaceReferencedDocument(copy, old, new)` for each reference under the source folder: 33 references repointed, in-context ones of parts to the assembly included, each `True`; checked by listing the loaded documents' paths after `doc_open` of the copy (all in the new folder but the two parts deliberately left out). Before that, `doc_pack` on the assembly opened read-only was refused as its description says; a close and reopen.
2. `asm_mate_list {limit:100}` on an assembly of 36 components and 56 mates: "TIMEOUT: 'asm_mate_list' has been running for 50 s and exceeded its 50 s limit"; `sw_status` then showed it "completed (after the caller gave up)" at 55-57 s, its result lost. A `vba_run` walking the MateGroup (name, type, each entity's component, the mate's dimension) answered the same question in a few seconds. Bears on S177 (c).
3. No tool deletes a component from an assembly. Workaround: `vba_run` with `SelectByID2` of two components (the second with append) and `Extension.DeleteSelection2(1)`: it returned `True`, the first component and its mates went, the second stayed; a second call for it alone removed it. Not reported by any tool; seen in a component listing.
4. `asm_component_move` on a child of a flexible subassembly whose part grew, the child having no axial mate: refused, "'…' is inside subassembly '…', which moves as one. Hint: Move '…' instead." The child stays where it was in the top assembly while its neighbours followed the part. Wanted: moving a child of a flexible subassembly in the parent. Left as found.
5. S81, met again: `doc_rebuild {force:true}` after the server's own `vba_run` delete in an assembly it owned: "'….SLDASM' was modified outside this server since its last change (by the user?)."
6. Held: `dimension_set` on six parts adopted by `doc_activate {allowEdit:true}` while loaded by the assembly, each volume change matching a hand figure (a profile's extension 49 814 mm³, a plate's 399 360 with its edge chamfers, two shafts to the mm³), and in-context parts and mirror components of the assembly followed the moved members at the rebuild. Saved through `vba_run` `Save3(1+4)` (save referenced), every dirty document written in one call. Bears on S187 (no save with references).

Sorted into S212 (1), new; S65 (1), met again; S177 (2), met again; S151 (3), met again; S213 (4), new; S81 (5), met again; S187 (6), met again. Nothing to file (6): held.

**2026-12-08: a second assembly copied to a new folder and widened, and a subassembly placed in a check assembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `vba_run` setting a fixed component's placement: `Component2.Transform2 = swApp.GetMathUtility.CreateTransform(d)`, `d` a `Dim d(15) As Double` filled from the old `Transform2.ArrayData` with a new translation, then `ForceRebuild3`: returned `completed: true`, no error, and the component's translation read back `0, 0, 0` (moved to the assembly origin, not to the point given). The next `vba_run` (the same with the array assigned to a `Variant` first) was refused: "VBA_ERROR: SOLIDWORKS' macro engine is not running any macros right now (even a one-line test macro failed): an earlier macro is probably still suspended inside it". `vba_run` stayed unusable for the rest of the session. The first call reported success. Workaround: `asm_component_set {fixed:false}`, `asm_component_move {absolute:true, translateMm}` ("origin read back ... within 0.001 mm"), `asm_component_set {fixed:true}`: 3 calls, held.
2. `swApp.GetDocumentDependencies2(<closed copy>, False, False, False)` listed, for a reference whose file name matched a document already open from another folder, the open document's path, not the one stored in the file: read alone, the reference looked repointed already. `ReplaceReferencedDocument(<copy>, <old stored path>, <new path>)` returned `True` all the same, and the copy loaded the right file. A check of repointed copies by that call is only good with no same-named document open.
3. S81, met again: `doc_save` after the server's own `vba_run` (`ForceRebuild3` on parts it opened, `ReplaceReferencedDocument` on closed copies) warned "'….SLDPRT' was modified outside this server since its last change (by the user?)", on four documents.
4. Held: the shell-copy-and-repoint route of the entry above, a second time: 19 references repointed, each `True`; after `doc_open` of the copy no document from the source folder was loaded. `equation_set` with several rows (a new global and three dimensions bound to it) in one call, its `volumeDeltaMm3` matching a hand figure to 2 mm³ of 87 976.

Sorted into S214 (1), new; S211 (2), new; S81 (3), met again. Nothing to file (4): held.

**2026-12-08: a multibody drum part lengthened, a ring of holes patterned along its axis, a hub's bore enlarged; a cap part cut down to one body**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S157 (b), met again on this build, which the run of 2026-11-27 was to fix: `body_delete {bodies:[{id}], mode:"keep_only"}` named its `DeleteBody` feature `-1`. The result was otherwise right (-48 295.216 mm³, the three bodies' sum, 83 faces fewer, "1 left unchanged"); `feature_rename` of `-1` worked.
2. `feature_delete {features:[four cuts and a chamfer], deleteAbsorbed:true}`: the `dryRun` listed the four absorbed sketches to go; the real call warned "'Sketch…' (absorbed by Cut-Extrude…) was expected to go but is still in the model" for one of them (a cut with `up_to_surface` whose end face was another deleted cut's), and "'Fillet…' now has rebuild error 51 (swSketchErrorExtRefFail)" for a fillet the dry run had not listed (its edges were on the deleted cuts). Both said plainly; a second `feature_delete` of the sketch and the fillet cleared them. Wanted: the dry run listing a feature that will lose its references (the fillet), as it lists children.
3. `doc_close {save:true}` of a part changed by one `body_delete`: the result's `document` read `"dirty": true` with "Closed '….SLDPRT'." and no word of a save; the file's mtime and size showed it written. Reported ok and was right; the `dirty` flag is the state before the save. Bears on S187 (c) (a close that says nothing of saving).
4. `equation_set` with a count global (`Lanes = 5`, written bare as a count) warned each time "Bare number(s) 5 in '5' are in the document's units; write units … unless they are counts or factors". Noise on a count; harmless.
5. Held: `sketch_delete` of a construction line carrying three midpoint relations (relations 6 to 2), then `sketch_constrain` with a `vertical` relation ("already held … no relation added") and a vertical dimension from the origin, so a hole that had followed the tube's mid-length moved back by its own dimension. `feature_pattern_linear {features:[a cut, its circular pattern], count:5, spacingMm:60, direction:"+y"}`: "instance faces at the expected positions: 80/80", -271.419 against -271.43 by hand. `equation_set` of five globals at once to a second set: -34 851.297 against -34 851.2 by hand, and back to the same volume to the 0.001. A through-all cut across two bodies from a base plane: -17 907.078 against -17 907.1.

Sorted into S157 (1), met again; S215 (2), new; S187 (3), met again; S216 (4), new. Nothing to file (5): held.

**2026-12-08: a one-lane printed part widened and its per-lane features (a slot cut, a one-sided lip, a nose boss, a trim cut) patterned to five lanes both ways from a seed on the mid-plane**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Missing option: `feature_pattern_linear` cannot pattern both ways along one axis from a seed in the middle (SOLIDWORKS' direction 2 along the same line with "pattern seed only", or a symmetric pattern). The seed could not move (one seed is a mid-plane cut on the symmetry plane), so five instances at -120..120 took two patterns, `direction:"+z"` and `direction:"-z"`, count 3 each, and their counts driven as `("Lanes" - 1) / 2 + 1`. A one-sided seed (the lip, whose other side came from an earlier mirror that also carries walls and holes) then needed a third feature, a `feature_mirror` of both patterns about the mid-plane, so each pattern's one-sided copies land as the other's missing halves. Wanted: `feature_pattern_linear` with a second direction that is the first reversed, seed only, or a `symmetric` flag. Bears on S65 (missing options).
2. Warnings on right results, S84 / S119 met again in other forms: `feature_pattern_linear` of two cuts and two bosses warned "The new faces' area is 0.479 x 2 seed copies: instances overlap, merge or are clipped." though every instance's faces matched the seed's area for area (`face_list {near}` at the seed and at one instance, 20 faces each, equal areas) and the volume per instance matched a hand figure to 0.06 mm³. `feature_mirror` of the two patterns warned the same at 0.554 and "8 of 70 instance faces were not found where expected (instances may merge with each other or the body)", where the mirrored cuts and bosses fell on existing geometry by design and only the one-sided bosses added anything: +8 640 against 4 x 2 160 by hand, exact. Reported `ok` with the warnings; the result was right. Expected: a copy that coincides with geometry already there named as such, not as a possible fault.
3. Held: `feature_rollback` step by step returns `volumeDeltaMm3` and the model's volume at each bar, which gave each seed feature's own volume (-6 082.665, +2 160, +22 598.444, -21 738.424) in four calls with nothing suppressed; a suppress would have taken a mirror and its walls with the lip. `equation_set` on a pattern's count dimension (`D1@<pattern>` = an expression of a count global) drove the count: the global 5 to 3 removed two instances, +1 805.117 against 2 x 902.6 by hand, and back. A spacing equation on both patterns followed a second value (the instance faces read at the new pitch by `face_list`), so S175's case did not arise on patterns made fresh. `direction:"-z"` was flipped by the tool itself ("direction flipped (SOLIDWORKS' default ran the other way)"), the instances where asked.
4. The bare-number warning on a count global and on a count expression (`(... - 1) / 2 + 1`), as in the entry above, point 4: noise on counts.

Sorted into S65 (1), part (w); S217 (2), new; S216 (4), new. Nothing to file (3): held.

**2026-12-08: a one-lane printed part whose lane is an outward shell with open faces, widened and the lane copied to five along one axis**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `feature_pattern_linear {features:[a mid-plane extrude, its outward shell (4 faces open), a cut through all], direction:"+z", count:3, spacingMm:60}`, inserted by rollback where those three were the only body: "VERIFY_FAILED: ... 'LPattern2' was created but has no faces, so it changed no geometry. ... (tried 2 senses of the direction) Hint: Instances must land on the body (cuts) or touch it (bosses)". Refused rightly, but the hint names only spacing and direction; a shell among the seeds (which SOLIDWORKS does not pattern) is not named. Missing option: a pattern of bodies (SOLIDWORKS' "Bodies to Pattern"), which would have taken the body as it stood. Bears on S65.
2. Workaround, held: `body_move {bodies:[{id}], copies:2, translateMm:[0,0,60]}` and again with `[0,0,-60]`, each "2 copies of 1 body at the expected places", +13 788.154 each (2 x 6 894.077). The translation is a dimension (`D3@<feature>` 60, its magnitude for both signs) and an equation on it followed a second value (copies read at the new pitch by `face_list {near}`). The copy count is no dimension, so a count global cannot drive it. Wanted: the copy count reported as not drivable in the result, or a body pattern (point 1).
3. S157 (b), met again in another tool: `body_move` with `copies` named its `MoveCopyBody` features `-1` and `-2`; `feature_rename` worked.
4. Lesson: bodies added by rollback before existing extrudes are not merged by them when the bar goes back to the end (their feature scope held only the body they were made on). `feature_rollback {to:"end"}` read `bodies: 5`, no warning. `body_combine {operation:"add"}` (experimental) of the main body and four copies held: "union 108017.493 mm³ = 84536.369 + 27576.308 - overlap 4095.184 mm³", the overlap 4 x 1 023.796 by hand, exact; it then followed a second set of three globals (-3 247.252 against -3 247.25 by hand) and back to the same volume.

Sorted into S65 (1, 2), part (x); S157 (3), met again. Nothing to file (4): held.

**2026-12-08: eight small new parts: a round bar, a welded stand of two plates and a square tube, a slotted plate, a profile stub, a block, three vendor placeholders (two revolves)**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S64 (m), met again: `feature_extrude {depthMm:155.628, direction:"normal"}` of a square-tube profile sketched on one plate's top face, its depth set to end exactly on a second plate's underside, failed `VERIFY_FAILED: ... no cap face at 155.628 mm along [0, 1, 0]` and was rolled back, though the boss was right. Repeated with `keepOnFailure: true`: kept, `body_list` read one body of 269 774.192 mm³, the two plates plus 564 x 155.628 = 87 774.192 by hand, exact. Two calls lost, which (m)'s proposal would save.
2. Held: `sketch_add` of two centre rectangles drawn square warned of the `equal` relation SOLIDWORKS made (useful), and snapped the inner square's corner onto the outer one's diagonal (`coincident: Line5, Line9 end`), harmless for concentric squares. `sketch_constrain` with `coincident` of `{at:[0,0], type:"sketch_point"}` and the origin warned that two points lay there and took a free one ("already held ... no relation added"); the sketch read fully defined after two dimensions.
3. Held: `sketch_add` `slot {from, to, widthMm}` makes 2 arcs and 2 lines with no relations; four `tangent`, one `horizontal`, one `equal`, a radius, the centre distance and the centre's position fully defined it in one `sketch_constrain` (9 and 10 steps). Cuts from it matched hand figures to 0.02 mm³; `feature_pattern_linear` 2 x 2 (`direction:"+x"`, `direction2:"-z"`) flipped direction 1 itself and placed 12/12 faces.
4. Held: one `fix` step over 21 segments (a 20-line polyline and a circle) fully defined a placeholder section in 8.6 s; `feature_revolve` with no `axis` took the sketch's only centerline (volumes to the hand figure, exact). `equation_set` of two and five globals to a second set and back, on three parts, each `model.volumeMm3` matching a hand figure to 0.01 mm³ and returning to the first value; no S92 state met in about 2.5 hours of the process.

Sorted into S64 (1), met again. Nothing to file (2, 3, 4): held.

**2026-12-08: an assembly of 18 parts placed by transforms and fixed, then a check assembly of it and a second subassembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `asm_insert` of a saved part (not open) into an assembly just made by `doc_new` and never saved: "FEATURE_FAILED: asm_insert: SOLIDWORKS did not insert '….SLDPRT'. Hint: Check that the file opens in SOLIDWORKS (doc_open) and is not this assembly's parent." The file was fine: after `doc_save {mode:"as"}` of the assembly the same call worked, and the 17 inserts after it too. In a second new, unsaved assembly, `asm_insert` of an assembly already open worked at once. Not probed which of the two (unsaved assembly, file not yet loaded) is the cause. Reported as a failure; the hint points at the file. Wanted: the hint naming a save of the new assembly first, or the server saving it or loading the file first. One call lost.
2. `asm_interference {includeCoincident:true}`, unfiltered, on an assembly of two subassemblies (rigid, both fixed): "SOLIDWORKS listed 0 pair(s): 0 overlapping, 0 touching". Pairs between children of the two subassemblies are found (one moved 1 mm gave 20 overlaps, each named `<sub>/<child>`), but pairs inside one subassembly are not: the same subassembly checked open alone had 40 pairs, one an overlap of 0.204 mm³. Nothing in the result says pairs within a subassembly were left out, so `count: 0` reads as the whole tree clear. Near S190 (a subassembly named in the filter), not the same case. Wanted: a check line saying pairs within each subassembly are not included (or an option to include them).
3. `asm_insert` of a subassembly one of whose parts has the same file name as a part already loaded from another folder: SOLIDWORKS used the loaded one. `asm_component_list {allLevels:true}` showed it (the child's `path` in the other folder); `asm_insert`'s result said nothing. Saving only the top assembly kept the subassembly's own reference. Wanted: a warning in `asm_insert` when a child resolves to a document of another folder.
4. S197, met again: `model_measure {a:{type:"component", name:"<sub>/<child>"}, b:{type:"component", …}}` refused: "'a' resolved to component …, but this parameter needs face or edge or vertex or plane or axis or point or sketch_segment or sketch_point or origin or coordsys or body." Clearances between components were worked from `asm_component_list`'s boxes instead.
5. Held: `asm_insert {originMm, rotation:{axis, angleDeg}}` with angles of 90 and 135.7147 deg read back the rows given to 6 places; `asm_component_move {absolute:true, rotation:{axis:[0,1,1], angleDeg:180}}` gave rows [[-1,0,0],[0,0,1],[0,1,0]]; float, move, fix again in three calls. Overlap volumes "cross-checked against the overlap bodies". Faces 0.00007 mm apart were not listed as touching under `includeCoincident`, as expected of SOLIDWORKS' tolerance.
6. Held: `doc_rebuild {force:true}` on the top assembly listed the 36 documents it left dirty (`leftDirtyOwned`, `leftDirtyForeign`); `doc_close` of the saved top assembly then closed the second subassembly's 22 documents, dirty from that rebuild, unsaved, naming them in a warning ("SOLIDWORKS also closed: …"); `doc_close {discard:true}` of the first subassembly closed its 15. No part file's mtime changed.

Sorted into S218 (1), new; S210 (2), new; S211 (3), new; S197 (4), met again. Nothing to file (5, 6): held.

**2026-12-08: a hung macro engine carried over from another session's server, and a job split over five sequential subagents on one SOLIDWORKS**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `vba_run` (a one-file `swApp.GetDocumentDependencies2` read, nothing open of this session's) failed at once: "VBA_ERROR: SOLIDWORKS' macro engine is not running any macros right now (even a one-line test macro failed): an earlier macro is probably still suspended inside it." `sw_status` showed `otherServerPids` and, in `recentOps`, a `vba_run` of the other server's that had ended `failed`, `VBA_ERROR`. The hang belongs to the SOLIDWORKS process, not the server, so a second server attached to it inherits it with no way to tell before its first call. Workaround: SOLIDWORKS ended (on the owner's word) and `sw_connect {launch:true}`; the new process took `vba_run` again. Wanted: `sw_status` reporting the macro engine's state (the hint's own test), so a session plans around it before the first call. Near the open `vba_run` items; no item names a hang shared between servers.
2. Held: `doc_open {readOnly:true}` of an assembly whose children share file names with documents another server had left open would have resolved them to the open ones; closing those first (by the restart) avoided it. The tool's result names missing references, not same-name substitutions (the earlier entry's point 3, the same gap at open).
3. Held: five subagents in turn, one SOLIDWORKS, each opening, editing, saving and closing its own files; `sw_status` at each start showed no document left by the one before. No call collided. One `BUSY` in this session when two reads were sent in parallel ("could not start within 20 s because 'feature_list' ... is still in progress"): send reads one at a time to the one process.
4. `doc_close {save:true}` returned `"dirty": true` for both parts, saved (file times 11:32:51, the call's second): the result reads as unsaved. Met by a subagent the same day (its entry); confirmed here.

Sorted into S214 (1), new; S211 (2), new; S177 (3), met again; S187 (4), met again. Nothing to file (2, 3): held.

**2026-12-08: two subassemblies of a top assembly swapped for same-named copies on the closed file, one component added and seven mates remade**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. After `swApp.ReplaceReferencedDocument` on the closed top assembly swapped a subassembly for a copy that lacks a child the old one had, six of the top assembly's mates reached components no longer there. `doc_open` warned only "internal id mismatch (a referenced file may have been replaced)" and "needs a rebuild". `asm_mate_list` gave those mates with entities of `kind: plane` / `cylinder` and a `pointMm` but no `component`, and `"inError": 0`; `doc_rebuild` returned `errors: []`; `model_review` 0 errors, 0 warnings, one info "37 component(s) not fully positioned by mates". The components those mates held stayed in place and were free. Read as healthy by every check; only the missing `component` field in the mate list showed it. Workaround: the six deleted (`feature_delete`, it took mates by name) and made again. Wanted: a mate whose entity has no component reported in error by `asm_mate_list` and `model_review`. Bears on S185 (external references not listed with their status) and S179.
2. `asm_component_list`, right after that open and before any rebuild, read both swapped subassemblies `"constrained": "fully"` with `"mates": 0`; after `doc_rebuild` they read `under`. The first read was wrong, reported `ok`. Near S180.
3. `face_list {where:{component:"<subassembly>-1", extreme:"-y", surface:"plane"}}` returned `faces: [], total: 0` with no hint; with `"<subassembly>-1/<part>-1"` it returned the face. A component filter naming a subassembly matches none of its children's faces, unsaid.
4. `face_list {where:{component:"<weldment part>-1", extreme:"+y", surface:"plane", near:[…], withinMm:400}}` on a weldment part of 18 bodies timed out at 50 s and ran on for over 2 minutes, every call in that time dropped `BUSY` (S177, met again). Workaround: the face picked in the mate itself by `{component, at, type:"face"}`, one call. A wide `near` on a large part is the costly form.
5. S191, met again in a new form: `asm_mate_add` distance warned "put a on the other side of b: 83.016782 mm along its normal before, -289.019428 mm after", where the side was the right one. The "before" was a position an earlier `width` mate had dragged the floating component to along its free axis (about 280 mm, listed under `moved`, S183). The warning compares against where the last solve left it, not where it was inserted.
6. Held: `ReplaceReferencedDocument` on a closed parent while a same-named copy was open (the earlier entry's point 2: `GetDocumentDependencies2` read the copy's path before the call, as warned); the open then loaded the copies, a `vba_run` over `GetComponents(False)` listing 144 components, none from the original folders. `asm_insert` with `rotation {axis:[0,1,0], angleDeg:180}` read back within 0.001. `asm_mate_add width` with four face ids, "the tab is centred between the width faces". `doc_save` in place of the top assembly wrote that file only: no subassembly or part file's mtime changed, the subassemblies' own references untouched.

Sorted into S219 (1, 2), new; S220 (3), new; S177 (4), met again; S191 (5), met again. Nothing to file (6): held.

**2026-12-08: a hole in a weldment part's plate widened by two sketch dimensions, its appearance changed, and the parent assembly's interference read again**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. `asm_interference`, unfiltered, on a top assembly of 144 components that a session before had saved (not dirty, its result then 18 pairs): "SOLIDWORKS listed 0 pair(s): 0 overlapping", `count: 0`, reported `ok`. After `doc_rebuild {force:true}` the same call read the 18 pairs, 11 250.354 mm³. Nothing in the first result hinted it was stale. Wanted: `asm_interference` forcing the rebuild it needs, or a check line when the assembly or its components carry a pending rebuild. Near S190 and the earlier entry of this date (point 2: pairs within a subassembly left out); not the same case: here no pair at all, the components at the top level and in subassemblies alike.
2. `doc_rebuild {force:true}` on that assembly left 80 documents dirty (`leftDirtyOwned`, `leftDirtyForeign`), most of them vendor parts no edit touched. Listed as it should be; the cost is that a save of the parent would write them all. Held: the part edited was saved alone by `doc_save` on it, the parent not saved.
3. Missing tool: a component's extent at a given level (a section's box), to tell what of one part stands through a plate. Done by `vba_run`, three calls: `IComponent2.GetBox` for whole boxes, then the faces of one component's bodies by `GetBodies2` / `Face2.GetBox`, which come in the part's frame, mapped by `Transform2.ArrayData` by hand. A first try through `InterferenceDetectionMgr.GetInterferences` failed on the interference body: neither `InterferenceBody` nor `Body` is a property of the object late-bound in the macro ("438: Object doesn't support this property or method"). Wanted: `asm_interference` returning each overlap body's box (it already cross-checks their volumes), which would have answered this in the one call.
4. Held: `dimension_set` of two sketch dimensions in one batch, `volumeDeltaMm3: -64560` against the hand figure -64 560 exactly. `appearance_set` on the whole part, the previous colour returned; bodies with no colour of their own took it.

Sorted into S209 (1), new; S187 (2), met again; S210 (3), new. Nothing to file (4): held.

**2026-12-08: copied parts driven by new equations, a body pattern made by `vba_run`, two subassemblies placed by plane mates**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **Missing tool: a linear pattern of bodies.** `feature_pattern_linear` takes features only, and a feature pattern of a shell made no geometry (an earlier session), so a body's copies counted by a variable needed `vba_run`, five calls. `FeatureLinearPattern4` with 10 arguments: `VBA_ERROR: 449: Argument not optional` (it takes 20); the signatures were read from `SolidWorks.Interop.sldworks.dll` by reflection. `FeatureLinearPattern5` with a standard plane selected at mark 1 (its normal the direction) and the body at mark 256 (`CreateSelectData`, `Body2.Select2`) worked, its count and spacing then ordinary dimensions `equation_set` drives. Failed: one feature both ways, the second direction seed-only, because `SelectByID2` of the same plane again with append and mark 2 deselected it (selection count 0, the call returned Nothing); `CreateDefinition(6)` (`swFmLPattern`) with `Set D1Axis` to the plane's feature or to its `GetSpecificFeature2` read back Nothing and `CreateFeature` returned Nothing. So two features, one each way. Proposed: `feature_pattern_linear` takes bodies, and both ways of one direction with the seed only.
2. **S191, met again** (this build predates its fix): a distance mate from a subassembly's Top plane to the assembly's, `aligned`, no `flip`, put the subassembly at -95.493 where it was inserted at +95.493; warned. `feature_delete` of the mate and the mate again with `flip`: right, three calls. The flipped call's warning read "put a ... on the other side of b ... from where it was before the mate, as flip asks: 95.493 mm along its normal before, -95.493 mm after" while the component ended where it was first inserted: "before" was the place the deleted mate had left (S191 (a)).
3. **S81, met again**: after two `vba_run` calls that each added a feature, the next `feature_rename` warned "'<part>' was modified outside this server since its last change (by the user?)". The only change was the server's own `vba_run`.
4. **NOT_CONNECTED at the session's start** with a SOLIDWORKS the user started from its exe, an assembly open in it: `Process.Responding` false and no CPU over 5 s, while the hint said "it may still be starting, or it runs with different privileges". It was hung; minutes later it was gone, and `sw_connect {launch:true}` attached. A tell for the hint: a process not responding with no CPU is hung, not starting (S150, S189 nearby).
5. Held: `equation_set` of six globals on a new empty part (S92 not met); every `equation_set` volume against hand figures to the third decimal, on five parts and two variable sets; `sketch_constrain` with an arc's centre made coincident with the origin by `{at, type:"sketch_point", tolMm:0.0001}`; `body_combine add` read its overlap exactly; `asm_insert` with an axis and angle read back as the matrix wanted; `doc_rebuild {force:true}` before `asm_interference` after the parts changed under two subassemblies.

Sorted into S65 (1), parts (w) and (x); S191 (2), met again; S81 (3), met again; S189 (4), met again. Nothing to file (5): held.

**2026-12-08: a small machined bracket (six features) and its A3 drawing, 14 dimensions**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **S65, met again**: `sketch_add` slot `{from, to, widthMm:16}` made 2 lines and 2 arcs with no relations (`relationsBefore: 0` at the next `sketch_constrain`). Two horizontal point relations, a radius and two distances left it `under`; four tangents left it `under`; `equal` on the arcs made it `fully`. Three `sketch_constrain` calls and 10 relations/dimensions for one slot. The server reported success at every step.
2. **S10, met again**: the drawing's dimensions read in the PDF with two decimals and a comma (`120,00`, `R8,00`).
3. **`drw_views_standard {scale:"1:1"}`** on an A3 sheet placed the front and right views partly off the sheet. It warned ("runs off the sheet ... they fit at 1:1.169642 or less"), so not a false `ok`; four `drw_view_edit move` calls laid the views out by hand at 1:1, each move's overlap check read cleanly. Proposed: with an explicit scale, lay the views out from the sheet's drawable area and title block box instead of the default positions, or say in the warning which views to move where.
4. **`drw_dimension_add` horizontal on one straight edge** of a plate whose two end corners are filleted gave 110 against the 120 overall length (the edge stops at the fillets). The value check matched the edge, so the result was correct for what was picked; two vertices (one on the plate's end face beside the fillet) gave 120. A lesson for the next session rather than a fault.
5. Held: every feature's `volumeDeltaMm3` against hand figures to the third decimal (base, a boss with a full-round top, a through hole, the slot, a mid-plane rib, two R10 fillets: 151 033.141 against 151 033.1); `material_set` read back density 7 900; custom properties linked to `SW-Material@` resolved; 14 `drw_dimension_add` calls each checked against the geometry (radial, diameter, to an arc's centre), with no false values (S4 not met); `drw_annotation_edit` move, delete and text; PDF export.
6. **`drw_dimension_add` and `drw_annotation_edit move` report "clear of ... the title block" for a dimension whose line runs into it**, reported `ok`. A horizontal chain dimension placed 8 mm below the title block's top edge, its text box left of the block, had its dimension line and arrow end inside the block's left edge; both calls' checks said clear. The check reads the text box only, not the dimension and extension lines. Found by the owner on the sheet; the PDF read by the session had passed it. Fixed by moving the view up 8 and the dimension text above the block's top. Bears on S136 (a "no overlaps" result that missed an overlap). Proposed: the clearance check takes the dimension's line and arrows' extent, not only its text.

Sorted into S65 (1), met again; S10 (2), met again; S221 (3), new; S222 (6), new. Nothing to file (5): held. Not filed (4): a lesson, the edge picked stops at the fillets.

**2026-12-08: two printed parts from a written plan (13 and 11 features, globals and a second set each), one replacing a component in a subassembly, an envelope part for a clearance check**

Server build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`feature_pattern_circular` names the same sense for both senses, reported `ok`.** A rib seeded at 12 o'clock, `count 3`, `equalSpacing:false`, `totalAngleDeg 60`, axis a cylindrical face along Y: the copies went to the +X side, where the plan wanted the -X side. The check read "instance faces at the expected positions: 6/6 (3 x 60° about [0, 1, 0])". Undone and made again with `reverse:true`: the copies went to the -X side and the check read the same words, "3 x 60° about [0, 1, 0]". Only a `face_list {near}` at a point on the wanted side told the two apart (0 faces, then 2). The tool's description says "the sense named"; the sense named did not change with the result. Proposed: the check names the side of the first copy in model terms (its centroid's direction from the axis, or the signed angle about the axis's world direction), so a pattern turned the wrong way reads differently from one turned the right way. No open item found on it.
2. **`sketch_add`, two centre-form arcs and two lines meant to close a sector**: the arcs' ends, from angles typed to whole degrees, fell 0.0003 and 0.0007 mm from the lines' ends typed to six decimals; the contour read `ManyOpen` and the warning said so and why. `sketch_constrain {relation:"merge"}` on the two pairs closed it (one call); the warning that `at` took the nearest of two points 0.0003 apart was right. Not a fault; the warning's advice held. A lesson: a sector is drawn with its arcs in the 3-point form at the lines' ends, or the lines from the arcs' ends as read back.
3. **`asm_replace` keeps the old component's transform** (by design), and the new part's origin sits 3 mm off the old one's: putting it at its place took `asm_component_set fixed:false`, `asm_component_move absolute`, `asm_component_set fixed:true`, three calls after the replace. Missing: an `originMm` / `rotation` on `asm_replace`, as `asm_insert` has.
4. Held: every boss and cut's `volumeDeltaMm3` against hand figures worked to the third decimal (24 features, two parts), the equations' `model` volume at two sets of globals each, `face_list {feature}` reading a round's area to find where it ran, `asm_interference {components, includeCoincident}` on a scratch assembly holding an assembly and an envelope part, both closed with `discard`. `equation_set` held through about 60 equations in one session, no restart.

Sorted into S223 (1), new; S224 (3), new. Nothing to file (2, 4): held.

**2026-12-08: a printed disc part edited (features deleted, a pattern split in two, a boss and holes added), then the connection lost**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`NOT_CONNECTED` mid-session, SOLIDWORKS responding, its document dirty (S109, met again).** After about 40 calls that held on one SOLIDWORKS (started 15:38), `model_measure {a:{type:"face",at:[..]}, b:{type:"face",where:{feature,near,withinMm:3}}}` failed `ENTITY_AMBIGUOUS` (right: two faces matched), and the next call, `model_measure {a:{type:"face",at:[..]}, b:{type:"face",at:[..],tolMm:0.1}}`, failed after 1.57 s with `NOT_CONNECTED: Lost the connection to SOLIDWORKS (it closed or crashed)`. It had not: `Get-Process` read the same PID, `Responding: True`, its window titled with the edited part and `*`. `sw_status` and `sw_connect` then read `attached:false`, "can't be reached over COM", and named another `solidworks-mcp` process started 15:35, before this SOLIDWORKS, which had been there through every call that held. No dialog (`uiBlocked:false`). The part's unsaved edits are left to the owner to save by hand. Whether the second `model_measure` itself broke the link is not known: it is the call it happened on.
2. **`feature_delete {features:[two features, their two absorbed sketches], deleteEquations:true}` failed `VERIFY_FAILED`** ("'… sketch', '… sketch' still exist after the delete (removed: …)") **with the two features deleted and not restored**, and the equation on one of them (`"D1@<feature>" = "RimL"`) left in place in spite of `deleteEquations:true`, read by `equation_list` after. The dry run had listed the sketches as `keptAbsorbed`. Workaround: the sketches deleted by a second `feature_delete`, the equation by `equation_delete {lhs}`; 2 calls. Proposed: absorbed sketches named in `features` are deleted with their feature (or refused before anything is deleted), and `deleteEquations` applies to what was removed even when the verify of the rest fails.
3. Held: `feature_pattern_circular {count:2, equalSpacing:false, totalAngleDeg:114}` without `reverse` read "counter-clockwise: the instances at +114° from the seed" about `[0, 1, 0]`, and the copy was where that sense puts it (checked by `face_list {near}`); `dimension_set` of a pattern's count and angle (3 at 60 to 2 at 120) read one instance less, -2 768.558 to the third decimal. Every cut and boss against hand figures to 0.1 mm³; the second set of eight globals in one `equation_set` and back.
4. **After the owner closed SOLIDWORKS's window, its process stayed (S150, met again)**: no window (`MainWindowHandle` 0), CPU idle over 5 s and over a 90 s `Wait-Process`; `sw_status` still read it as "running … can't be reached over COM … may still be starting". `sw_connect {launch:true}` would not start a second, rightly. Ended by `Stop-Process` on the owner's word to start SOLIDWORKS, then `launch` held (new PID, 17:48), and the part the owner had saved read back its volume and face count exactly.

Sorted into S109 (1), met again; S215 (2), new; S150 (4), met again. Nothing to file (3): held.

**2026-12-08: three printed multi-body and single-body parts made pattern-from-the-first-instance, a new flange variant, an assembly re-checked; the connection lost three times**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`NOT_CONNECTED` three times in one session on a responding SOLIDWORKS (S109, met again, twice more than the entry before this one).** Each time the next call failed with `NOT_CONNECTED: SOLIDWORKS is running (pid …) but can't be reached over COM: it may still be starting, …`, `Get-Process` read the same PID `Responding: True` with its main window, `uiBlocked:false`, one `solidworks-mcp.exe`; `sw_connect` gave the same. The processes had lived about 22, 6 and 23 minutes. The first two losses came within a minute after a `vba_run` that walked a sketch's relations (`SketchRelationManager.GetRelations`, `GetEntities`, `GetDisplayDimension` under `On Error Resume Next`), the second on the very next call; the third after about 10 minutes with no such run (the last `vba_run` there selected two dimensions and `EditDelete`d them). So the relation walk is a suspect, not the cause. Workaround each time: the owner's Ctrl+S where the document was dirty, `Stop-Process`, `sw_connect {launch:true}` (new PID), the part read back exact; about 4 calls and one owner action each. Proposed: S109's probe gains a repro candidate (the relation walk); the `NOT_CONNECTED` hint names this state (responding, a main window, no dialog) and the restart.
2. **A `vba_run` that failed mid-way left a feature rolled back, and no later result said so.** The run called `GetDefinition`, `AccessSelections`, set properties, and `ModifyDefinition` returned False, then a later line failed (`VBA_ERROR: 13: Type mismatch`); the next run's `ModifyDefinition` read True, but `model_mass` then read +23 543.59 over the expected volume. Only `feature_info` showed it (`"rolledBack":true` on that feature); `model_review` gave a single warning, `needs_rebuild`. `feature_rollback {to:"end"}` brought the volume back exactly. Proposed: `vba_run` reports the rollback bar's position after a run (as `feature_rollback` does), or calls `ReleaseSelectionAccess` on an error; `model_review` names a feature rolled back by an access left open.
3. **Missing: change a sketch's plane.** Needed to move a mid-plane extrude's sketch onto an offset plane. By `vba_run`: `swDoc.Extension.ChangeSketchPlane(True, Nothing)` and `(False, Nothing)` with the sketch and the plane selected (marks 0, and 0 then 1), also in sketch edit mode, returned False with no error; `(planeFeature, False)`, `(planeFeature, Nothing)` and `(refPlane, Nothing)` raised `Type mismatch`. Workarounds: a Move/Copy Body of the seed (`body_move`, its distance then driven by an equation, held) for a body seed; a sketch drawn again on the new plane for a cut, 4 calls and every dimension's equation bound again.
4. **Missing: delete one dimension or one relation of a sketch.** `sketch_delete` takes segments and points only. Workaround: `vba_run` in sketch edit mode, `SelectByID2("D1@<sketch>@<doc>", "DIMENSION", …)` then `EditDelete` (held, 2 runs); a relation went with its point by `sketch_delete` of the point, which was then drawn again and constrained (intersection relation and two dimensions), 3 calls.
5. **Missing: an extrude's feature scope.** A boss had to merge every body of a body pattern whose count an equation drives. `body_combine {operation:"add"}` held at the count it was made at, but it stores the bodies picked: at a higher count the new instance stayed a second body, no warning, read only from `bodies:2` in the next result. Workaround by `vba_run`: `ExtrudeFeatureData2.FeatureScope = False` (all bodies) and `ModifyDefinition` (held: one body at 2, 3, 4 and 5 instances, each volume to 0.002). Setting `AutoSelect = True` with `FeatureScope = True` read back `AutoSelect False` and kept the bodies then present.
6. **An extrude's start offset has no dimension.** `ExtrudeFeatureData2.FromType = 3`, `FromOffsetDistance` set: `ModifyDefinition` True, but the feature listed only its depth `D1`; `Parameter("D2@…")` and up were Nothing. So no equation can drive it. Mid-plane with a start offset: `ModifyDefinition` False.
7. Held: `body_move {translateMm}` then `equation_set` on its `D3@`, the body following at three values; `feature_pattern_linear {direction:"-z"}` flipping SOLIDWORKS' sense itself and saying so; `feature_mirror` of a linear pattern of four features, the volume back to the third decimal; `sketch_constrain` with 24 steps in one call (33 s), fully defined; `feature_pattern_circular` about a cylindrical face, 3 at 120°, to the third decimal; `asm_interference {includeCoincident:true}` after an assembly equation and a forced rebuild.

Sorted into S109 (1), met again; S214 (2), new; S65 (3), part (z); S65 (5), part (y); S65 (6), a line in (i). Before its fix: S206 (4). Nothing to file (7): held.

**2026-12-08: a printed stand redesigned (ribbed web, tapered ribs, slots with sketch fillets), its mirror part derived, a vendor placeholder built, two subassemblies re-placed**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`vertex_list` in an assembly of about 20 components took 30 to 60 s and timed out at 50 s**; calls sent beside it came back `BUSY` (S177, met again). Workaround: geometry read in the part documents, calls sent one at a time. Proposed: `vertex_list` in an assembly takes a `component` filter, or says in its description that it walks every body.
2. **A second set of globals failed a sketch as error 51 (`swSketchErrorExtRefFail`, a lost external reference) where the cause was two R3 sketch fillets that no longer fitted**: a slot's top edge at 4.4 wide against the 5.4 the two rounds need. The sketch's only outside reference, a converted model edge, was replaced by a driven construction line first, and the error stayed the same; moving the slot's start (a wider top) cleared it, and the second set then read its hand figure to the third decimal. The code's name sent the first fix the wrong way (S198 bears on error 51 named for something else). Proposed: on error 51 after an `equation_set`, the result names the sketch's fillets whose radius exceeds what the new geometry allows, or at least says that 51 can come from a fillet that does not fit.
3. **`asm_replace` keeps the old component's transform, three calls more to place the new one (the entry before this one's point 3, met again twice)**: the replacing part's origin sits 8 off the old one's; `asm_component_set fixed:false`, `asm_component_move absolute`, `asm_component_set fixed:true`.
4. Held: `part_derive` mirror about a standard plane, linked, the mirror's volume exact and following the source after its second set (S151's link point); `equation_set` with 13 globals at once and back, every feature reading its hand figure; `asm_interference {components, includeCoincident}` naming the meant contacts only; `model_review` clean on a 70-face part and a 20-component assembly after a forced rebuild.

Sorted into S177 (1), met again; S179 (2), part (e); S224 (3), new. Nothing to file (4): held.

**2026-12-08: a vendor part replaced a placeholder in two subassemblies, its frame mapped and the instances re-placed**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`face_list {surface:"cylinder", parallelTo:"y", radiusTolMm:50}` on a 440-face imported body took 30.5 s**; a second `face_list` sent beside it came back `BUSY: 'face_list' could not start within 20 s`, dropped (S177 bears on it: the same pattern as `vertex_list` in an assembly). The one result (55 faces) gave the frame. Workaround: calls one at a time on a large body. Proposed: `face_list`'s description says a broad filter on a large imported body walks every face and can take tens of seconds.
2. **`asm_replace` keeps the old transform (the entry before this one's point 3, met again twice)**: here wanted, as the new part's frame differed by a rotation, not an offset; `asm_component_set fixed:false`, `asm_component_move {absolute:true, rotation:{axis:[1,0,1], angleDeg:180}}`, `fixed:true`, 3 calls per instance. Held: the move read back the axes exactly, and its `rotatedDeg` reported the relative angle from the old orientation (180 for an absolute -90 about Y over a Z 180), which is right but reads like the input was ignored.
3. Held: `asm_replace {allInstances:true}` on a component with no mates, `matesInError` empty; `asm_interference {components, includeCoincident:true}` naming only the meant contacts in each subassembly; the top assembly 0 overlapping after a rebuild.

Sorted into S177 (1), met again; S224 (2), new. Nothing to file (2, 3): held.

**2026-12-08: a printed drum's hub rebuilt as a body apart (flange, tube, land, gussets), a stand's motor arm, a new bracket, two subassemblies re-placed and their parent's mates moved**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`feature_pattern_circular` of a gusset, 4 about a cylindrical face, failed twice with "SOLIDWORKS created no feature (the API returned nothing)"**, the hint "Instances must land on the body". First the seed was a `merge:false` extrude, a triangle 4 thick, a body of its own touching a tube that was a body of its own too; then the seed's body was joined to the tube and flange by `body_combine {operation:"add"}` and the pattern tried again, the same failure. The same call about a cylindrical face held earlier the same day on a seed merged into its body. Workaround: the seed's sketch reopened, a centreline added and the triangle mirrored in it (`sketch_mirror`), extruded `merge:false`; a second sketch on the other plane did the same; then one `body_combine` of the six bodies. About 10 calls instead of 1; the union's volume matched the hand figure to 0.002. Proposed: the hint says that a feature whose body stands apart, or was consumed by a later Combine, cannot be patterned as a feature, and names a body pattern or a sketch mirror instead; or `feature_pattern_circular` takes `bodies`.
2. **A boss with `merge:true` joined a body it reached only through a third body's face** (a lesson, reported right). A tube extruded from a flange's top face, the flange a body of its own (`merge:false`) lying on a floor of the main body: `bodyCountDelta: -1`, the tube, the flange and the main body one. Seen from that number alone. Workaround: the tube deleted and made `merge:false`, every later hub feature too, joined at the end by `body_combine`. Proposed: when `merge:true` lowers the body count by more than the feature's own body, the result names the bodies it joined.
3. **S81, met again**: `doc_rebuild` of an assembly warned "'….SLDASM' was modified outside this server since its last change (by the user?)" after this session's own `equation_set`, a forced `doc_rebuild`, `asm_interference` and `model_review` on it, nothing else in between; `sw_status` showed only the server's operations. **S180, met again**: that `model_review` read `needs_rebuild` right after the forced rebuild, with only `asm_component_list` and `asm_interference` between.
4. **`equation_set`'s bare-number warning fires on a factor**: `"HubBoltPCD" / 2 / sqr(2)` warned "Bare number(s) 2 … are in the document's units" once per equation, four times for four equations, though a divisor and the argument of `sqr` are factors, as the warning itself allows. Proposed: no warning for a number that divides, multiplies or is a function's argument; one warning per call for the same text.
5. Held: `feature_delete` of two components by name in an assembly (no mates), the count read back; `asm_component_list`'s warning that a parent read a stale subassembly (9 against 10 children), naming the save and forced rebuild that cleared it; `asm_component_move {absolute:true, rotation:{axis:[0,0,1], angleDeg:0}}` for an identity, and 180 about (1,0,1) and -90 about Y, each read back; `body_combine {operation:"add"}` with six tool bodies, the overlap figured in its check; `equation_set` of four and five globals as a second set and back, each part reading its hand figure to the third decimal.

Sorted into S65 (1), part (x); S225 (2), new; S81 (3), met again; S180 (3), met again; S216 (4), new. Nothing to file (5): held.

**2026-12-08: a body taken out of a multi-body printed part into a part of its own, placed in its subassembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **`feature_delete {features:[8 features], deleteAbsorbed:true, deleteEquations:true}` left two absorbed sketches and their equations, while the dry run listed every absorbed sketch as going** (S85 bears on it, the other way round: there the real call removed more than the dry run said). The real call warned "'<holes sketch>' (absorbed by <holes cut>) was expected to go but is still in the model" and the same for a bore's sketch. Both were through-all cuts sketched on the Top plane whose parents included another deleted feature (the boss they cut). Its `equations` list named seven deleted and was silent on the five left on those two sketches; `equation_list` after showed them. Workaround: `equation_delete` of the four and `feature_delete` of one sketch, 2 calls; the other sketch was reused for a new cut. The volume came back exactly. The same pattern as the entries of two earlier sessions, sketches kept after `deleteAbsorbed` (a cut ending on another deleted cut; a `VERIFY_FAILED` with the equation left). Proposed: absorbed sketches the call cannot remove are deleted in a second pass by the server, or the result lists their equations left in place under a `keptEquations` field.
2. **`equation_set`'s bare-number warning on a factor (the entry before this one's point 4, met again)**: four warnings for `"<var>" / 2 / sqr(2)`, and one for a count (`Lanes = 2`) that the message itself exempts.
3. **`sketch_constrain` resolved `{at:[x,y]}` given at where a circle's centre would be after earlier steps moved it** to the circle itself, warning "no segment exactly at [-17.678, -17.678]; used Arc3, 0.94163 mm away"; the dimension still went to the centre and read back right. Caller's error (the tool says references resolve before the first step). The warning saved a check. Held.
4. Held: a new part rebuilt from a body's features in another part's frame moved along one axis, each feature reading the old body's figure to the third decimal (+14 137.167, +18 067.299, +143.139, +1 375.564 twice, -226.823), the total exact; `asm_insert` with a rotation about Y of 135.7147 deg, the matrix read back identical to a sibling's; `asm_interference {includeCoincident:true}` naming the new contact only; a parent's forced rebuild showing the same contacts at the same coordinates.
5. **S92, met again, mid-session after writes had held**: after this entry's part was built and its second set read right, with an assembly's forced rebuild and interference in between, `equation_list` on two parts read every derived row as 0 (`"DrumL" = "Lanes" * "RingPitch"` value 0, `"<var>" / 2 / sqr(2)` value 2), and the server's warning named the restart state. SOLIDWORKS had run about 4 h. Caught before any write; the restart was left to the owner, nothing written.

Sorted into S215 (1), new; S216 (2), new; S92 (5), met again. Nothing to file (3, 4): held.

**2026-12-08: printed parts edited across a two-stand assembly, a linked mirror part and a new bracket, three assemblies checked**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **S180, met again, with a lead**: an assembly opened with the load warning "needs a rebuild", then `doc_rebuild {force:true}` (`errors: []`, `rebuilt: true`), `model_review` read `needs_rebuild`. After `asm_interference`, a plain `doc_rebuild` (0.21 s) and `model_review` read clean. The forced rebuild did not clear the flag; the plain one that followed did.
2. **S81, met again**: that plain `doc_rebuild` of the same top assembly warned "'….SLDASM' was modified outside this server since its last change (by the user?)". Between the two rebuilds the server only ran `model_review`, `asm_interference` and `sw_status`; no change by the owner is known. Reported as a warning, the result was right.
3. **S187 (e), met again**: the top assembly's forced rebuild left the 7 owned parts and 2 owned subassemblies dirty again, each saved just before with nothing changed. 10 more `doc_save` calls to leave them clean, each warning "Re-activated '…' (the active document was '…')". The 11 `foreign` documents (vendor parts, other parts loaded by the subassemblies) stayed dirty from the rebuild alone. `doc_save {all:true}` as proposed would have made this one call.
4. **S92 held after a fresh launch**: once the owner closed SOLIDWORKS and `sw_connect` launched it again (a new PID read), equations read right for about 2.5 h: 6 parts edited or made, second sets on four of them and set back, then 3 assemblies opened last, two forced rebuilds and three `asm_interference` runs. In this session the parts were edited first and the assemblies opened last, as the usage notes advise.
5. Held: `part_derive {kind:"mirror"}` about the Right plane (same volume, box reflected), and a linked mirror part following a later feature in its parent by a forced rebuild, the delta exactly the parent's; `asm_component_move` with a rotation of 180 about Z and a translation in one call, both read back; `asm_insert` with a rotation of 180 about Z, fixed; `equation_set` of seven globals as a second set and back, each new part's volume matching the hand figure to the third decimal.

Sorted into S180 (1), met again; S81 (2), met again; S187 (3), met again; S92 (4), a line in (c). Nothing to file (5): held.

**2026-12-09: two printed parts of a fixed pair re-mounted in an assembly: features deleted, a profile sketch redrawn, a flange, holes and mirrors added, second sets, interference with touching**

Build: `0.1.0-sw2023-20261130-090728+e614682`.

1. **New, a stray point no tool shows**: in a fully defined sketch, a horizontal dimension had been placed to the virtual sharp of a line and an arc. `sketch_delete` of that line and two arcs, then the dimension deleted, left the virtual sharp's point as a free sketch point. The sketch read `under` from then on (`sketch_finish`, `model_review` info "the sketch is under defined"), and `sketch_info` lists segments only, so nothing named the point. Found by `vba_run` (`GetSketchPoints2`: a point at the old sharp's place, no segment there); `sketch_delete {at, type:"sketch_point"}` removed it and the sketch read `fully`. Cost 4 calls. Wanted: `sketch_info` to list free points, and `sketch_delete` to name the points it leaves orphaned.
2. **S184, met again**: no tool deletes one sketch dimension. The one above went by `vba_run` (`SelectByID2("D4@<sketch>@<part>", "DIMENSION")` and `EditDelete`).
3. **S81, met again**: a forced `doc_rebuild` of the top assembly warned "'….SLDASM' was modified outside this server since its last change (by the user?)"; between it and the previous forced rebuild the server ran only part `equation_set` calls. Reported as a warning, the result was right.
4. Held: `feature_delete {deleteAbsorbed, deleteEquations, dryRun}` then real, on a mirror and the features it mirrored (two parts), its list matching the dry run; `equation_set` of nine rows in one call rewiring a plane, two extrudes and new globals, `volumeDeltaMm3` exact against a hand figure (-20 263.774); `feature_mirror` of four features, the copy's area 0.81 and 0.974 of the seed's with the warning explained by a merge, volume exact; `asm_interference {includeCoincident:true}` listing 15 touching pairs, which is how a 0.002 gap between a flange and the face it sits on was found (the flange's face missing from the touching list).

Sorted into S226 (1), new; S81 (3), met again. Before its fix: S206 (2). Nothing to file (4): held.

**2026-12-09: edits to a part and its linked mirror (a T-shaped rib, three fillets, a slot width, a filled hole), interference read in two subassemblies**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **S92, met again, and its warning held**: the first `equation_list` of the session, on a part adopted from a SOLIDWORKS started 4 h 25 min earlier (several assemblies had been loaded in it), read four globals rounded (`224.5mm` as 224, `73.848mm` as 73, `22.5mm` as 22, `58.6mm` as 58) and said so in its `warnings`, before any write. The process was ended (`Stop-Process`, no document dirty, no `SLDWORKS.exe` left), `sw_connect {launch:true}` reported "a new one (before: pid ..., started ...)", and every equation after it read right: 26 `equation_set` rows and two 18-row second sets, each value read back.
2. Held: a second set checked by `feature_rollback {before:true}` to the first new feature *while the second set's values were in*: the `volumeDeltaMm3` of the rollback (-1 642.869) was the new features' own volume at those values, equal to the hand figure. That avoids figuring the whole part again at the second set.
3. Held: `sketch_convert` of a hole's circular edge in a derived (mirrored) part, extruded 6 back into the hole (`+570.199`, the hole's exact volume, `faceCountDelta` -1): a hole closed in the derived part while the parent keeps it.
4. Note: `doc_close` of an assembly opened `readOnly` also closed the parts it had loaded, which the result listed under `warnings` ("SOLIDWORKS also closed: ..."). A part the session had open and saved before stayed open.

Sorted into S92 (1), met again. Nothing to file (2, 3, 4): held.

**2026-12-09: four subassemblies placed in a new top assembly, one of them Z-up, at transforms read from an older assembly; one subassembly copied and a part in it replaced**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **S191, met again, four times in one assembly**: `asm_mate_add` distance, plane to plane, each component inserted floating at its exact place. Without `flip`: three landed on the far side (`aligned`, `closest` read as `anti_aligned`, `closest` read as `anti_aligned`), each warned. With `flip:true` on the fourth, chosen by the pattern of the first three, it landed on the far side too ("as flip asks"); the same mate without `flip` was right. So `flip` cannot be chosen ahead from the earlier results. Each cost three calls (`feature_delete`, `asm_component_move {absolute}`, the mate again): 12 calls for 4 mates.
2. **`doc_close` refuses `NOT_OWNED` for documents an earlier session's server opened** in the same SOLIDWORKS process, none dirty: `sw_status` listed two of its parts `owned` and the top assembly and the rest `foreign`. The user had agreed to close them; no tool closes a document on the user's word. Workaround: `vba_run` `swApp.CloseAllDocuments(False)`, which closed them all (`sw_status` then listed no document), but **the call returned `ENTITY_STALE`**: a success reported as an error, as the target document it had bound to `swDoc` was among those closed. Bears on S187 (the access of documents the server did not open in this session).
3. **`face_list` with no `component` on an assembly of ~106 components** (`{surface:"plane", normal:"-y", extreme:"-y"}`) passed its 50 s limit (`TIMEOUT`) and completed after 165.7 s (`recentOps`: "completed (after the caller gave up)"); SOLIDWORKS was busy for that time. With a `component` filter the same query took under 2 s. Also: `{component:"<sub>-1", normal, extreme}` with a top-level subassembly name returned 0 faces; with the nested name (`<sub>-1/<part>-1`), or with `near`, it found the face. Lesson: give the nested component.
4. **S196, met again**: a distance mate from a Z-up subassembly's `front` plane to the assembly's `front` failed `REBUILD_ERROR` over-defined, hint "Nothing can move ... both sides are fixed or already constrained". The cause: in that placement the subassembly's Front plane (its XY) is horizontal, parallel to a coincident already holding it on the assembly's Top plane. The plane across was its `top`. Rolled back cleanly.
5. Held: `asm_component_set {visible:false}` on a nested component (`<sub>-1/<part>-1`) of the top assembly hid it there; the subassembly's file was not written (mtime unchanged after the top assembly's save). `asm_interference` then listed no pair with that hidden part, though it overlaps a visible part almost wholly; the result does not say hidden components were skipped.
6. Held: `doc_save {mode:"copy"}` of an assembly opened `readOnly`, then the copy opened and `asm_replace` of one part: "1 component(s) now reference ...; 0 still reference ...", 22 mates none in error. The copy's references to a part of the same file name as one already open resolve to the open one, so the copy names that file's path, not the original's; nothing in the results says so.
7. Lesson, `vba_run`: `swDoc.GetComponentByName("<sub>-1/<part>-1")` returned Nothing for a nested component; the subassembly's `GetChildren` with `Name2` and `Transform2.ArrayData` read its transform.
8. Held: `asm_interference` on the whole assembly answered in seconds, 10 pairs, each volume cross-checked against its overlap body.

Sorted into S191 (1), met again; S230 (2), new; S177 (3), met again; S220 (3), new; S196 (4), met again; S194 (5), met again; S211 (6), new. Nothing to file (5, 6, 8): held. Not filed (7): a `vba_run` lesson.

**2026-12-09: an owner-made part edited (an outline dimension driven by new globals, a hole pair replaced and mirrored), then its two parent assemblies rebuilt, checked and saved**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **S190, met again** (built on 2026-12-09, not in this build): `asm_interference {components:["<sub>-1"]}` on the top assembly answered `count: 0`, "SOLIDWORKS listed 12 pair(s): 12 overlapping; 0 of the 12 involve <sub>-1", while two of the 12 were `<sub>-1/<part>-1` against another component; the call without a filter listed them. Workaround: no filter, read the list.
2. **S180, met again**: `doc_rebuild {force:true}` on an assembly returned `rebuilt: true` with one warning, and the next call, `model_review`, warned `needs_rebuild`. Nothing between them.
3. Held: `equation_set` creating two globals and driving a dimension in one call on a part that had no equations returned the volume change (+3 048.539) and the model; the second set and its return read back the first volume exactly.
4. Held: `feature_delete {deleteAbsorbed:true}` of two cut features returned +81.179, and of a mirror +39.631, each the removed holes' volume; `feature_mirror` of three features about a plane, -120.81, "instance faces at the expected positions: 8/8".
5. Held: a sketch's `concentric` relation to a model circular edge given by `{at:[x,y,z], type:"edge"}` defined the sketch fully; the check said "geometry not checked (model geometry ...)", and the cut's volume confirmed the place.

Sorted into S180 (2), met again. Before its fix: S190 (1). Nothing to file (3, 4, 5): held.

**2026-12-09: a printed part's outline cut short and its rib sketch drawn again, a mirror and two fillets made again after their edges went; two subassemblies' components moved, a part inserted into a top assembly at a transform read from another**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. **S194, met again**: `asm_interference` listed 3 overlaps (7 909.2 mm³) of a component against a part whose overlapping body is hidden in that part (`body_list` on the part: `"hidden": true`). Nothing in the result said so; found by `face_list {component, near}` at the overlap's centre, whose faces named the hidden body.
2. **S81, met again**: `asm_component_set {fixed:false}` warned "'….SLDASM' was modified outside this server since its last change (by the user?)" right after the server's own `doc_rebuild {force:true}`, `asm_interference` and `face_list` on that assembly; `doc_rebuild` repeated it later. `sw_status` showed no dialog and no other change.
3. Lesson: a part inserted at a transform read to 6 decimals from another assembly sat 0.000475 and 0.002514 mm off the faces it should meet; `asm_interference {includeCoincident:true}` then listed neither a touch nor an overlap for those pairs. With the origin set to the nominal values (`asm_component_move {absolute:true}`), all six contacts were listed. A placement meant to touch is set to the nominal, not the read figure.
4. Held: `feature_delete` of five features with `deleteAbsorbed` and `deleteEquations` deleted 23 equations with them; the dry run first named the dependent mirror that the real call would have refused for.
5. Held: `sketch_constrain` `coincident` of an arc's centre, given as `{at:[0,-0.005561], tolMm:0.001, type:"sketch_point"}`, with `{name:"origin"}`, while a second arc's centre sat 0.00006 from the origin: the right point was taken, and a 23-step call fully defined a 12-segment sketch of two nested loops.
6. Held: `feature_fillet` at `{at, tolMm:0.5}` on edges re-made by an edited sketch, after the fillets of the same radius lost their references (error 51): each returned the volume the old fillet had (-420.62, +16.995), and a derived mirrored part followed its parent's change exactly (-86 587.536 against -86 587.535).
7. Held: `feature_delete` of a component (`"type":"Reference"`) removed it from an assembly; floating, `asm_component_move {absolute:true}` and fixing again placed three components in 9 calls.

Sorted into S194 (1), met again; S81 (2), met again. Nothing to file (4, 5, 6, 7): held. Not filed (3): a lesson, a placement meant to touch set to the nominal.

**2026-12-09: two driven parts re-parameterised (a length decoupled from a pitch, three equations rewritten), each tried at a second set; an assembly opened read-only for interference**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S92, met again, and caught before any write: the first `equation_list` of the session's second part read `81.15mm` as 81, `0.5mm` as 0 and every derived row as 0, and its warning named the state and asked for a restart. The first part's list, read just before, showed the derived rows at 0 too but carried no warning (its globals were whole numbers, so none read rounded). After `sw_connect {launch:true}` (a new PID, the old process already gone) every read and every `equation_set` held: five `equation_set` calls of up to 18 rows, each volume as figured to the mm³.
2. Held: `equation_set` with 18 rows in one call (a second set) and back in one call, the volume returning exactly; a pattern seed's position rewritten as a closed form gave Δ 0 as expected.
3. Lesson: `asm_interference {includeCoincident:true}` ran on an assembly opened read-only whose load warned "needs a rebuild"; the result does not say whether the components' geometry was the rebuilt one. A read-only document cannot be force-rebuilt and saved, so a check after a part edit is uncertain there. Bears on nothing open that I found; a `rebuilt:false` flag in the result would say it.
4. Held: `doc_close` of a read-only assembly discarded its rebuild and closed its 18 loaded parts, saying so in `warnings`; the two parts edited and saved before stayed open.

Sorted into S92 (1), met again; S118 (1), failed; S209 (3), new. Nothing to file (2, 4): held.

**2026-12-09: a printed part's internal galleries replaced by one cavity under a 45-degree gable roof (a body extruded, trimmed by a second body, subtracted), and a radial jet revolved and patterned**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Held: `sketch_convert` took another sketch's segments (`{type:"sketch_segment", sketch:"<name>", name:"Arc1"}`) and `sketch_offset {side:"inward"}` then offset the loop, its distance returned as a dimension equations could drive.
2. Missing option, worked around: `feature_extrude {cut:true}` has no feature scope, so a cut that should trim one body of two cannot be made. The cavity's roof was made as its own body (`merge:false`, mid-plane), then `body_combine subtract` twice: roof from cavity, cavity from the part. Each combine's result named the overlap removed and matched the figure to 0.2 mm³. Three features where a scoped cut would have needed one.
3. Held: `ref_axis {two_planes}` then `ref_plane {kind:"angle", axis:{name, type:"axis"}}` twice; each frame's normal read as figured before the call, no flip needed. Driving the angle by `equation_set` afterwards returned the plane's frame again, a useful check.
4. Held: `feature_revolve {cut:true}` of a half-strip about a centreline on an angled plane made a radial hole; `feature_pattern_linear` flipped its own direction and said so.
5. Observed, cause unknown: two documents opened earlier in the session (one opened for edit and saved, one read-only) were no longer open some calls later, with no close call between; `doc_open` again found the first unchanged on disk. The owner may have closed them by hand; nothing was lost.

Sorted into S65 (2), part (y). Nothing to file (1, 3, 4): held. Not filed (5): cause not known, likely the owner's own close, nothing lost.

**2026-12-09: a printed part's clearance changed by one global and six edges rounded, picked by id from a filtered edge list**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Lesson: `equation_set` warned "'<part>' was modified outside this server since its last change (by the user?)" when, as far as the result shows, the owner had only turned the view: the volume before the change was the one this session had left (the delta added up). A view change may set the flag; the warning could say whether geometry changed (the volume against the last one the server saw).
2. Held: `feature_fillet` on six edges by id with `propagate:false`, each round face listed by `face_list {feature}` with its area, from which each corner's turn could be read; the rounds held through a second set of 18 globals.

Sorted into S81 (1), met again. Nothing to file (2): held.

**2026-12-09: two driven parts re-parameterised by three equations each and tried at a second set; an assembly force-rebuilt for interference**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S92, met again, at the session's first read: a process that had served earlier sessions' writes the same day read `98.85mm` as 98 and every derived row 0 on a part just activated. `equation_list`'s warning named the state and the restart; no write was tried. After the process was ended and `sw_connect {launch:true}` started a new one, eight `equation_set` calls of up to three rows each held, every volume as figured.
2. Noise: `equation_set` warns "Bare number(s) 3 in '3' are in the document's units ... unless they are counts or factors" on a row whose left side is a count variable (a lane count). The warning cannot tell a count from a length, so it fires on every count change; it could stay silent where the global's current value is unitless, or where the number is an integer and the lhs is a global with no unit.
3. Lesson: `doc_rebuild {force:true}` on an assembly lists the parts just saved under `leftDirtyOwned`: a forced rebuild dirties every loaded part again. Nothing is wrong in them, but a session that saves "the dirty ones" after it re-saves parts it did not change.

Sorted into S92 (1), met again; S216 (2), new; S187 (3), met again.

**2026-12-09: a printed part's lane features cut and a 45-degree ridge lofted between two triangles, both driven by long closed forms**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Held: `feature_loft` between two isosceles triangles on two offset planes gave seven planar faces, as figured for linearly scaled sections, +2 125.286 against +2 125.3; its warning that the second profile "lies up to 3.06 mm off the loft's faces" was the part merged into existing material, as it said.
2. Held: `equation_set` of twelve rows, the longest with nested `sqr()` and `^ 2`, in one call: each value as figured to 1e-6, -0.004 mm³ against the typed sizes they replaced.
3. Noise, the same as this day's earlier entry point 2: the bare-number warning fired five times on the `1` inside `sqr(1 + s ^ 2)` and `(1 - x / y)`, unitless factors.
4. Lesson: `doc_rebuild {force:true}` on an assembly warned "'<assembly>' was modified outside this server since its last change (by the user?)" after only reads and a forced rebuild in this session; the flag may be set by a rebuild of its parts' new geometry. Not saved, so nothing was lost.

Sorted into S216 (3), new; S81 (4), met again. Nothing to file (1, 2): held.

**2026-12-09: a bolt hole moved by a new global on two printed parts and a tab lengthened in two directions, each by equations only**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Refused, not the S92 state: on a part whose `equation_list` read every value right, a new global (`<gap>` = 8mm) and an existing global rewritten to read it (`<x>` = "<end>" - "<gap>") were taken in one call, Δ 0 as figured. Setting `<gap>` = 9mm alone next failed `VERIFY_FAILED: equation_set "<gap>" = 9mm: SOLIDWORKS kept the previous equation "<gap>" = 8mm and did not take 9mm (a value the dimension can't have, such as 0?)`, its hint blaming the expression. The same 9mm in one call with the dependent row restated (`<x>` = "<end>" - "<gap>") was taken, the dependent read 82.877 as figured, and the set back held the same way. The row reading `<gap>` stood above it in the list (index 52 against 54): the new global had been appended below the row already rewritten to use it. On the other part, where the new globals were appended in the same call and the dependent rows sat above them too, each later single-row change was not tried, only batches, which all held. Bears on S92 (a), the hint that blames the expression, though no restart was needed: the refusal could name a dependent row that stands above the variable, and the workaround (restate it in the same call).
2. Held: `face_list {near, withinMm:2}` at a tab's end found the 0.4088 mm² face figured by hand before the call (the tab's back left open under a sloped plate's bottom, 0.787 x 1.03 / 2 = 0.40); `body_list`'s face count had not changed (59 against 59), so the count alone would not have shown it.

Sorted into S227 (1), new. Nothing to file (2): held.

**2026-12-09: a printed part's sketch arc replaced by a line parallel to another, then its new dimension bound to a global**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S92, met mid-session: after some 25 writes on three parts that all held (the entry above among them), and right after `sketch_delete` of an arc, `sketch_add` of a line merged on both ends, `sketch_constrain` (parallel and one length, the free end landing on the figured intersection to 0.001) and `sketch_finish`, the next `equation_set` (`D5@<sketch>` = "<global>") failed `FEATURE_FAILED` naming the state: "SOLIDWORKS reads "<a>"= 132.5mm as 132, "<b>"= 82.5mm as 82 ... and 4 more". The message was right and gave the start time; the geometry rebuilt by the sketch edit read right (volume to 0.001 of the hand figure), so the state had not yet reached the model. The part was saved and exported, the binding left typed for after a restart. What brought it on is still not known: the last writes before it were sketch edits, not equations.

Sorted into S92 (1), met again.

**2026-12-10: reads only on an open assembly of some 75 documents, before planning a change to a printed bracket**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S149 (b), met again: `sw_status`, the session's first call, timed out at its 15 s limit twice in a row ("TIMEOUT: 'sw_status' has been running for 15 s and exceeded its 15 s limit"), the second completing at 16.5 s "after the caller gave up", with 76 documents loaded under one assembly and nothing running. `doc_list` then answered at once with the same 76 rows. The tool's description says it "never hangs"; with a large assembly open it cannot be the first call.
2. S190, met again: `asm_interference {components:["<subassembly>-1"]}` returned count 0, "0 of the 31 involve <subassembly>-1", while the unfiltered call right after listed seven pairs whose first or second component was a child of that subassembly (`<subassembly>-1/<part>-1`, 220 to 455 mm³ each). The result said 0 with no warning that children are not matched.
3. Held: `asm_mate_add` took faces by the ids an assembly-level `face_list {where:{component, normal, near}}` had just returned (`{id:"F25"}`, `{id:"F21"}`), across two subassemblies, and read back "planes coincide (0 mm apart)"; a distance mate from such a face to a subassembly's Right plane landed on the side wanted at the first try.

Sorted into S149 (1), met again. Before its fix: S190 (2). Nothing to file (3): held.

**2026-12-10: a printed tray shortened and its walls lowered by equations, its back wall's lean deleted, two sketch dimensions moved to the origin**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S92, met again, on the first `equation_list` of a part in a process that had served only reads and assembly mates that day: every derived row read 0, the warning named the state. After the process was ended and `sw_connect {launch:true}` started a new one, one `equation_set` of eight rows (three new globals, an `atn()` angle among them) and two of five rows held, each volume as figured.
2. Missing tool: no way to delete a sketch relation or a sketch dimension. A fully defined outline held symmetric by a vertical-points relation between a line's midpoint point and the origin, and two sketches dimensioned from an edge of a feature to be deleted, needed `vba_run`: `Extension.SelectByID2("D1@<sketch>", "DIMENSION", ...)` then `DeleteSelection2` works only while that sketch is open for edit (outside it, and by `DisplayDimension.GetAnnotation.Select3`, selection returned False); the midpoint point was cleared by `SketchConstraintsDelAll` on it (relations 15 to 13), and the `EditDelete` after it raised "Automation error -2147417848", though the point was gone. A `sketch_relation_delete` (by type and entities, as `sketch_info` could list them) and a `sketch_dimension_delete` would have done it.
3. Lesson: `sketch_info` lists relation types and counts only; finding which relation held the line needed `vba_run` over `RelationManager.GetRelations` with each entity's coordinates.
4. S190, met again, with parts named: `asm_interference {components:[four parts, each inside a subassembly, given by path]}` returned 0, "0 of the 31 involve" them, while the unfiltered call listed three pairs with one of them (`<sub>/<part>` against a part of another subassembly, 349 to 455 mm³). Its warning named only pairs within one subassembly as unchecked.
5. Held: `dimension_set` on two sketch dimensions that broke a later sketch's external reference was refused and rolled back with the feature names ("Tongue bolt recess: swSketchErrorExtRefFail"), which told where the outline was anchored.

Sorted into S92 (1), met again. Before its fix: S206 (2), S205 (3), S190 (4). Nothing to file (5): held.

**2026-12-10: a printed U-shaped part built from globals (two side sketches, a mid-plane boss and cut from one sketch, a one-sided ear mirrored), then swapped into an assembly and its clearance measured**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S92, met again, on the first write of a new empty part: `equation_set` of 21 globals (the first a plain `80mm`) refused with the restart message, in a process about an hour old that had served assembly rebuilds, interference, saves and, on another part, a fillet and three `equation_set` that held. After the process was ended and `sw_connect {launch:true}` started a new one, the same 21 rows held in one call, and every equation of the next two hours held (some 20 calls, a second set of 21 globals and back included).
2. `sketch_constrain` put a dimension on a line where a point was meant, reported `ok`: a vertical dimension `{name:"origin"}` to `{at:[0,43.5]}` (the point was at `[1,43.5]`: the session's own slip) came back "value reads back 43 mm" with the warning "no segment exactly at [0, 43.5]; used Line1, 0.05705 mm away". The dimension went to the slanted line, as a perpendicular distance, and the point solved to 43.065. The only signals were that warning and the missing "geometry measures" check that every other step carried. Workaround: the four lines deleted and drawn again, the point dimensioned at its exact position (+2 calls). Proposed: when an `{at}` meant for a dimension resolves to a segment and the step names a dimension kind that takes points (`vertical`, `horizontal`), refuse, or name the segment and the distance it will measure in the check.
3. Missing: `sketch_constrain` refuses a model edge in a dimension ("'steps[4].entities[0]' resolved to edge E8, but this parameter needs sketch_segment or sketch_point or origin. Nothing was changed."). Workaround: `sketch_convert` of the two edges, `sketch_construction_set`, then the dimensions to the converted lines: 2 calls more a sketch, done three times (the floor's top edge and tip face for a cheek outline, a face's two edges for holes).
4. S190, met again: `asm_interference {components:["<subassembly>-1"]}` read "0 of the 27 involve" it, the unfiltered call listing five pairs with its children.
5. Held: `sketch_add` of a closed outline whose arc crossed one of its own lines reported `contours.problem: "EntXEnt"` at once, which told the session its outline was wrong before any feature; `sketch_info` then gave the coordinates to find the crossing.
6. Held: `feature_extrude {sketch:"<used sketch>", cut:true, end:"mid_plane"}` took the sketch a boss had consumed and cut its middle, -65 981.975 against -65 981.5 figured; `asm_replace {reattachMates:false}` listed the four old mates in error with their entities, `feature_delete` removed them, and three new mates read back fully defined; `asm_insert` with `{axis:[1,1,-1], angleDeg:120}` read the axes back as figured.

Sorted into S92 (1), met again; S228 (2), new. Before its fix: S202 (3), S190 (4). Nothing to file (5, 6): held.

**2026-12-10: a subassembly raised on a new support, a part and a subassembly given a size configuration for it**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S194, met again: unfiltered `asm_interference` listed 27 pairs, 21 of them one component's hidden body overlapping another subassembly's parts (up to 98 005 mm³ a pair), with no word that the body is hidden. Workaround: `body_list` of the part for each body's box, mapped through the component's rotation by hand, to tell the hidden body's pairs from the shown one's (+1 call, a hand transform).
2. S81, met again: `doc_save` of the session's own assembly warned "'…SLDASM' was modified outside this server since its last change (by the user?)". The only other changes were the server's: `asm_component_set {configuration}` on it, and a part and a subassembly under it adopted with `doc_activate {allowEdit:true}`, given a configuration and saved just before. The owner was not working in SOLIDWORKS. The save reported success.
3. Wasteful pattern, the session's: `model_review` and `asm_interference` sent in parallel on a ~100-component assembly; the second came back `BUSY: … could not start within 20 s because 'model_review' (running for 20 s) is still in progress` and was sent again. Calls on one SOLIDWORKS go one at a time.
4. `model_review` right after `doc_rebuild {force:true}` (which returned no error but the known reference warning) still listed `needs_rebuild` "the model needs a rebuild (doc_rebuild)" on the assembly. Bears on S180. The save after it reported nothing about it.
5. Held: `config_table` with `$CONFIGURATION@<part>-N` columns made a new assembly configuration and set four component configurations in one call, read back per configuration with the default untouched; `dimension_set {configs:"this"}` changed one configuration only, read back by `config_table {columns}`; `asm_component_set {configuration}` moved the subassembly by the expected 20 and read its new origin back; a mate deleted by `feature_delete` and made again on a face id from an assembly `face_list` held, `planes coincide (0 mm apart)`.

Sorted into S194 (1), met again; S81 (2), met again; S177 (3), met again; S180 (4), met again. Nothing to file (5): held.

**2026-12-10: a broken rebuild warning traced in a nested assembly: a component loaded from the wrong file, a flexible subassembly's angle mate**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Missing warning: a subassembly's part component loaded, inside a parent that also holds another part of the **same file name from another folder**, as that other file (SOLIDWORKS uses an open document of the same name). Nothing said so: the parent's `doc_open` had reported one unrelated missing reference, `model_review` of the subassembly gave only `Concentric1` "mate not satisfied" (error 51) and `MateGroup: swFeatureErrorUnknown`, and the top assembly's review only `swSketchErrorExtRefFail` on the subassembly. Found by `asm_component_list`, whose `path` for that component pointed into the other folder, its box 149 long where the part is 37. Workaround: the part copied to a unique file name and `asm_replace` (held: "1 component(s) now reference …; 0 still reference …", 60 mates none in error, the position the hand figure). Proposed: `doc_open` and `model_review` warn when a component's loaded path differs from the path stored in its assembly, or when two loaded documents' components share a file name from different folders.
2. `model_review` of the middle assembly named the warning's `where` as the subassembly component ("Reference: swSketchErrorExtRefFail"), its own angle mate unnamed; `doc_rebuild {force:true}` then named the mate group (`swSketchErrorExtRefFail`) and the angle mate ("mate not satisfied") at the angle the component already stood at (read from its rotation: acos 0.766 = 40°). Suppressing that mate cleared both.
3. S196, a new case: `asm_mate_add {type:"angle"}` between a plane of a part inside a **flexible** subassembly and a parent plane, the same planes and angle as the failing mate it replaced: `REBUILD_ERROR` "over-defined", hint "Nothing can move to satisfy it: both sides are fixed or already constrained". No existing mate conflicted (rotation lock off on the pivot's concentric, read by `vba_run` `GetDefinition.LockRotation`). `asm_component_set {flexible:false}` on the subassembly, then a forced rebuild: fully constrained, no error, and the angle mate kept by `keepOnFailure` held and drove the tilt at 30°, 40° and 50°. Proposed: the over-defined hint names a flexible subassembly among the mate's components.
4. `asm_mate_add` in an assembly with two configurations: the new mate came in unsuppressed in the other configuration, where the mate it replaced had been suppressed; the result does not say so and there is no `configs` option. Workaround: `config_activate`, `feature_suppress_set {configs:"this"}`, a rebuild, back (+4 calls).
5. S180, met again: `doc_rebuild {force:true}` on the top assembly returned no errors and `leftDirtyOwned` the subassembly saved just before; `model_review` then read `needs_rebuild`; a plain `doc_rebuild` (0.27 s) cleared it.
6. `sw_status` came back with data and a `TIMEOUT` note ("exceeded its 15 s limit") on the first call of the session; the data was usable.
7. Held: `feature_delete {deleteEquations:true}` removed the mate and its equation; `feature_rename` to the old name and `equation_set` on `D1@<mate>` bound again (`driven: true`); `doc_activate {allowEdit:true}` on two subassemblies loaded by the session's parent, each with a backup.

Sorted into S211 (1), new; S179 (2), met again; S196 (3), met again; S229 (4), new; S180 (5), met again; S149 (6), met again. Nothing to file (7): held.

**2026-12-10: a part copied and widened by equations, a cut moved to an offset plane; the connection lost twice mid-session**

Build `20261130-090728`.

1. S109 and S189, met again, a third case: a SOLIDWORKS that the server **had reached** left the running object table mid-session, **twice**. (a) An instance started by the user from its exe at 14:02, used by this server for about 30 calls (each 14 to 22 s), failed at `sketch_add` (a circle in a sketch just opened on a part face, `sketch_start` ok 15.3 s before): `NOT_CONNECTED: Lost the connection to SOLIDWORKS (it closed or crashed)`, then `sw_status` and `sw_connect` `NOT_CONNECTED: ... can't be reached over COM: it may still be starting, or it runs with different privileges`. The process was `Responding: True`, not elevated, its only visible window titled with the open sketch, no dialog; an outside client's `GetActiveObject('SldWorks.Application')` failed `MK_E_UNAVAILABLE`. The client reconnecting the server (a new server process) changed nothing. (b) Stopped on the owner's word (unsaved user work lost), `sw_connect {launch:true}` started a new instance (attached at once); 8 calls later, `sketch_constrain` on a 4-line sketch on an offset plane failed `INTERNAL: COMException: The interface is unknown. (0x800706B5)`, and `sw_status` failed the same way twice; `GetActiveObject` again `MK_E_UNAVAILABLE`, the process `Responding: True`, its title naming the open sketch. One server process throughout; no other client. Both times the call that failed was the first or second sketch-entity call after a `sketch_start`; no modal dialog seen. Workaround: none found; the job stopped. (c) `sw_status` after (b) returned the raw `INTERNAL` error instead of its usual data with a `NOT_CONNECTED` note. Proposed: on `0x800706B5` / `0x800706BA` the server answers `NOT_CONNECTED` with "SOLIDWORKS left the running object table while running: save from its window and restart it", and `sw_status` keeps answering; a probe of what makes a reached instance revoke its table entry (an add-in, the CEF welcome pane, a sketch opened on a face).
2. Held: `feature_delete {deleteAbsorbed:true, deleteEquations:true}` on three cut features (`volumeDeltaMm3` +1226.812 against +1226.9 by hand); `equation_set` with six rows creating two globals and driving a mid-plane depth, a second mid-plane depth and two hole offsets: +9236.542, the volume 33171.995 against 33172.1 by hand. Same figures on the repeat after the restart.

Sorted into S109 (1), met again; S231 (1), new. Nothing to file (2): held.

**2026-12-10 (later): a part's cuts rebuilt on an offset plane and mirrored, a second part widened, an assembly's parts replaced; the connection lost a third time, at a mate**

Build `20261130-090728`. A new SOLIDWORKS instance, started by `sw_connect {launch:true}` after the entry above (PID read the same before and after the session's first call).

1. S109 and S189, the case of the entry above, a third time in a day: about 75 calls held (sketches on an offset plane and on a part face, `sketch_constrain` with 8 steps twice, extrudes, a mirror, `asm_replace` twice, `asm_mate_add` twice), then `asm_mate_add {type:"distance", a:<component Front Plane>, b:{name:"front"}, distanceMm:12.5, alignment:"aligned", flip:true}` failed in 1.7 s with `INTERNAL: InvalidCastException: Specified cast is not valid.`, and the next `sw_status` read `attached:false` with `NOT_CONNECTED: SOLIDWORKS is running (pid 16072) but can't be reached over COM`; `sw_connect` the same. The same call without `flip` had just succeeded (it solved to the wrong side, see 2). This time the call that failed was not a sketch call; the failing call's error was an `InvalidCastException` rather than `0x800706B5`. Proposed, beside the entry above's: read whether `flip:true` on a plane-to-assembly-plane distance mate reaches a cast that fails (a `Mate2` result read as the wrong interface?), and whether that failure, or the instance leaving the table, comes first.
2. `asm_mate_add` distance, `alignment:"aligned"`, no flip: `ok`, "a ... at 12.5 mm along the normal of b ... [0, 0, -1]", the component's origin at Z -12.5 where +12.5 was meant, and its `constrained` read `"under"` where the coincident mate it replaced left it `fully`. The side is reported, so it was caught (as the skill asks: origin read back); the `under` is unexplained.
3. `feature_chamfer {type:"angle_distance", distanceMm:1.5, angleDeg:45}` on two concave edges whose one adjacent face is only 1.47 wide (a cut's ceiling meeting a tilted floor): `VERIFY_FAILED: ... no chamfer face with legs 1.5/1.5 ... (found legs 1.307396/1.5 ...)`, rolled back. With `keepOnFailure:true` the chamfer stood, its faces 16.4254 mm² each, identical to the same chamfer in the part it was copied from, made earlier by the same tool. A chamfer SOLIDWORKS clips at a neighbouring face is refused, where a warning ("leg clipped to 1.31 by face Fx") would let it stand.
4. `feature_mirror` of four cut features: `ok`, volume equal to the seeds', "the copy's faces have 0.923 x the seed's area: faces merge differently from the seed's; the instance faces match". Volume, face count and a second set all agreed; the warning was noise here.
5. Held: `feature_delete {deleteAbsorbed, deleteEquations}` +1226.812 (again); `equation_set` of ten rows creating three globals and driving a plane offset, three depths and four sketch dimensions, +12526.8 exactly; `sketch_edit` + `sketch_delete` of one circle of two (`relations 6 → 3`, still fully defined); `asm_replace {path:"D3"}` with an open part's handle, plane mates carried, the one face mate on a removed hole reported in error 51 by name and point.

Sorted into S109 (1), met again; S191 (2), met again; S232 (2), new; S64 (3), part (s); S217 (4), new. Nothing to file (5): held.

**2026-12-10 (later still): the assembly finished after a restart; a distance mate's side cannot be chosen without `flip`**

Build `20261130-090728`, a new instance (PID 23064) by `sw_connect {launch:true}` after the old one was stopped; about 30 calls, no loss of connection.

1. `asm_mate_add {type:"distance"}` between a component's Front Plane and the assembly's Front, 12.5: the side follows the order of `a` and `b` and the alignment, never the component's position. Aligned: a = component landed at Z -12.5, with the component moved first to Z +11 ("-11 mm along its normal before, 12.5 mm after", warned); a = assembly gave +12.5. Anti-aligned (the component turned 180° about X): both orders, and from both sides (moved to -12.5 first), gave +12.5. Without `flip`, which failed with the connection the session before (`InvalidCastException`), one side of an anti-aligned distance is out of reach. Workaround: a coincident mate on a part's reference plane that stands at the wanted offset. Proposed: a `side` input (`"+"`/`"-"` along b's normal, or "keep the side it is on") that the tool sets with the mate's flip after creating it and reads back, as it already reports.
2. A component mated Top coincident, Right distance and Front distance read `constrained: "under"` in `asm_mate_add`'s and `asm_component_move`'s results, where `model_review` reported nothing floating and the same component with Front coincident read `fully`. The flag may count a distance mate's flip as a freedom.
3. Held: `asm_insert` with `rotation {axis:[1,0,0], angleDeg:180}`, origin and axes read back; face mates by ids from `face_list {component}` (its `pickMm` are assembly coordinates, while `asm_mate_add`'s `at` takes the part's: a pick of a turned part's face by `at` failed `ENTITY_NOT_FOUND ... (in MAC 35A envelope-2's coordinates)` until the id was used); `asm_interference` one pair, its centre and volume (17 mm³) matching a 0.1 offset worked by hand; `doc_rebuild {force:true}` listing the parts it left dirty (`leftDirtyForeign`).

Sorted into S191 (1), met again; S232 (2), new; S178 (3), met again. Nothing to file (3): held.

**2026-12-10 (evening): a printed part widened, a fin and cavity chamfers added; an instance left unreachable between sessions**

Build `20261130-090728`. About 45 calls.

1. S109 and S189, met again, at a session's start: the instance the previous session had launched (and left running, responding, its window titled with an open part) answered the new session's first `sw_status` with `INTERNAL: COMException: The interface is unknown. (0x800706B5)`, and `sw_connect {}` the same, twice over about 20 minutes. Nothing had run in between from this session. Workaround: the process stopped on the owner's word (its unsaved state lost, whatever it held), `sw_connect {launch:true}` attached at once ("a new one (before: pid ...)"), and about 40 calls held after. `sw_status` again returned the raw `INTERNAL` error instead of its data with a `NOT_CONNECTED` note (the point (c) of the first entry of the day). Proposed, beside that entry's: `sw_status` names this state and says the instance must be restarted; it cannot be reached by the session to say whether a document is dirty, so the owner must be asked before it is stopped.
2. `feature_chamfer` on eight concave edges at 2 mm, then on four of them: `FEATURE_FAILED: ... SOLIDWORKS created no feature (the API returned nothing). Hint: A distance larger than the adjacent faces fails`. The hint was right: an adjacent face ran 1.786 and another 0.418 past the edge (read from `edge_list {withFaces}` before). 1.5 held. Proposed: the hint names the shortest edge of the faces next to each picked edge, which the server can read, so the distance that fits is known without a second try.
3. `model_review` on an assembly right after `doc_rebuild {force:true}` (no errors, 2.43 s) reported `needs_rebuild: the model needs a rebuild (doc_rebuild)`. The force rebuild had left its parts dirty (`leftDirtyOwned`, `leftDirtyForeign`); the flag may read those, not the assembly. Not checked further.
4. Held: `equation_set` creating a global and redefining another as an expression of it, its volume to the 0.001 against a hand figure (+2023.551), on two parts; `sketch_convert` of a model edge onto a parallel plane (the projection), then a closed polyline with its ends merged on the converted line, and `sketch_constrain` with two angles of 100° between rays as drawn, a parallel and a distance, fully defined; `feature_extrude {end:"mid_plane"}` against a hand figure (+451.592 against 451.6), `faceCountDelta` 4 as figured (two of the new faces merged into coplanar ones); `feature_chamfer` taking a face whole (a 2 leg on a 2-wide face), which its checks named ("2 mm along a face taken whole"), +176 exactly; three-chamfer corner patches reported as their own faces (1.95 mm²), not as slivers.

Sorted into S109 (1), met again; S231 (1), new; S64 (2), part (t); S180 (3), met again. Nothing to file (4): held.

**2026-12-10 (night): a printed part's holes and a cut resized, ribs added, a mirror remade**

Build `20261130-090728`. About 40 calls, no loss of connection.

1. S92, a refusal outside its state: `equation_set {equations:[{lhs:"D3@<sketch>", expression:"\"RibT\" / 2"}, {lhs:"D4@<sketch>", expression:"\"LanePitch\" / 2 + 9.5mm - \"RibT\" / 2"}]}`, the first row redefining an existing equation on a rectangle's offset (4 to 1.5), the second a new equation on its plain length (18 to 20.5), together a valid rectangle: `FEATURE_FAILED: SOLIDWORKS rejected the equation "D4@..." ... Rolled back`, hint naming syntax and a restart. The same two rows one per call, D4 first, held at once (-247.5 then 0, the volume as figured by hand), and six-row batches of globals held before and after, so not S92's state. Not reported `ok`. Proposed: when a batch is refused, try its rows one at a time before rolling back, or say that the rows may hold apart, since the hint sends the session toward a restart.
2. Held: `feature_delete` of a mirror alone (+970.419, the seeds' cuts by hand 970.42); `feature_mirror` of three cuts and a boss in one feature (-623.919, by hand -623.92, "instance faces at the expected positions: 10/10"); `feature_extrude {end:"mid_plane"}` on the mirror plane, +346.5 exactly, `faceCountDelta` 5 as figured; `dimension_set` of four sketch dimensions in one call, -270 as figured; a six-global `equation_set` and back, 46 560.166 against 46 560.17 by hand; `asm_interference` after `doc_rebuild {force:true}` unchanged.
3. Held, the same session later: `sketch_edit` of a sketch an extrude had consumed, a second closed triangle added beside the first (`contours` "closedContours":2), `sketch_finish`: the extrude took both regions on rebuild and a mirror of that extrude followed, +3 363 exactly; `equation_set` with a dimension's name on the right (`"D3@<sketch>"`), held; a global redefined as an expression of others, -1 047 exactly.

Sorted into S227 (1), new. Nothing to file (2, 3): held.

**2026-12-10 (late): a part inserted into an open subassembly; the parent kept reading the old subassembly**

Build `20261130-090728`. About 20 calls, no loss of connection.

1. S148 (a), met again: its warning's way did not clear it. A part was inserted with `asm_insert` into a subassembly open in its own window, which was then saved (`doc_save` in place, verified). The parent was then given `doc_rebuild {force:true}` (no errors, `leftDirtyOwned` naming the subassembly again). After that, `asm_component_list` and `asm_interference` on the parent read 11 children against the subassembly's 12, with the warning "doc_save it, then doc_rebuild {force:true} this assembly, and read again". Doing exactly that, twice, and once a save with no rebuild after it, gave the same stale count each time. Each forced rebuild of the parent left the subassembly dirty again. `view_screenshot` of the parent showed the new part in place, so the graphics had it and the API's component tree did not. Because the parent's tree did not list the new part, `asm_interference {components:["<sub>-1/<new part>-1"]}` failed `ENTITY_NOT_FOUND`, and a full-parent interference run did not check the part at all. Workaround: the interference was read inside the subassembly, and the clearance to the parent's other parts was worked out by hand. No call reported success wrongly: the warning appeared every time. Proposed: when the counts still differ after the save and the rebuild, the warning gives a step that works, or the tool does it itself, for example by closing and reopening the parent, or by reloading the subassembly component (`ReloadOrReplace`).
2. Held: `asm_insert` of a part already open read-only, given by its handle, with `rotation {axis:[0,1,0], angleDeg:54}` and `fixed:true`. Origin and axes read back. Its three hole axes from `face_list {component}` matched the mating part's holes to 0.005 mm.

Sorted into S233 (1), new. Nothing to file (2): held.

**2026-12-11: the group 4 live test run stopped on the owner's word; a status read from another session met it**

Build `20261130-090728` (the registered server; the run itself on 2b2598a). Three calls.

1. Stopping the run: `Stop-Process` on the launcher (`run-1127\group4-launch.ps1`, pid 1252) took its `dotnet test` and test host with it, but a SOLIDWORKS the launcher had started at 10:52:42, seconds before, kept running (its parent the dead launcher) and was stopped apart. The run had reached M0LiveTests, at `Launch_starts_a_SOLIDWORKS_that_any_later_process_reaches`, just after a `RESTART SW`. Lesson: a stop of a live run lists `SLDWORKS.exe` again after the launcher is gone. Proposed: the launcher writes the pids of the SOLIDWORKS it starts beside `group<n>.pid`, or a `stop` script that ends the tree.
2. Possibly caused by this session, not proven: `sw_status` from a design project's session, at about 10:52:35, attached to the SOLIDWORKS the live run had started (pid 21144, `documents: []`, one untitled dialog "Title / Description / Button1"). The launcher then logged `[M0LiveTests.Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid] status=failed exit= ... :: Test run summary: Passed! ; total: 1 ; failed: 0 ; succeeded: 1` and restarted SOLIDWORKS: a passed test read as failed, its exit code empty. Bears on the live-run rules (no second client beside a live test): a session that only wants to know whether a test runs is safer with the process list than with `sw_status`.

Sorted into rule open_items.md "Run 2026-11-27, Lessons" (1, 2).

**2026-12-11: an edge break on a printed part to clear an interference in an assembly the user had open**

Build `20261130-090728`. 14 calls, no loss of connection.

1. S177, met again: `equation_list` was sent in the same turn as `body_list`, on the same part. It came back as `BUSY: 'equation_list' could not start within 20 s because 'body_list' (running for 6 s) is still in progress`. A read-only call was dropped behind another read, which is S177 (a) as it stands. It was not retried, so the restart-state read that equation list was for was skipped. Lesson until S177 is fixed: send reads to the server one at a time.
2. Held: `doc_rebuild {force:true}` on an assembly the user had open (not adopted) gave `NOT_OWNED`, as rule 5 says. `asm_interference` on that same assembly, filtered to the edited part's two instances with `includeCoincident`, ran without a rebuild. It already read the part's new geometry, saved a moment before: 0 pairs, where the same call had found 6.9 mm³ per instance before the edit. When a part is edited and saved, its parents' interference can be read without adopting the parent.
3. Held: `feature_chamfer` equal 8 on two straight edges found by `at`. It returned −320 exactly, the legs measured per edge with 45° on each face, and a note that the two leg dimensions are separate.

Sorted into S177 (1), met again. Nothing to file (2, 3): held.

**2026-12-11: a subassembly inserted into a large assembly the user had open (adopted) and mated by three faces**

Build `20261130-090728`. 14 calls, no loss of connection.

1. S180, met again, with what cleared it: `doc_rebuild {force:true}` on the parent (44 s, `errors: []`, every other open document listed in `leftDirty*`) and then `model_review` gave `needs_rebuild` ("the model needs a rebuild"). A second `model_review` gave the same. A plain `doc_rebuild` (0.78 s, `errors: []`, warning "was modified outside this server since its last change (by the user?)") cleared it, and the next `model_review` was clean. The inserted subassembly reads "needs a rebuild" when opened alone, so the flag may come from it. The "modified outside" warning came without the user touching the file: the forced rebuild was the only change. Not reported `ok` wrongly.
2. S177, met again: `asm_interference` was sent in the same turn as `doc_rebuild` and `model_review`. It came back `BUSY: 'asm_interference' could not start within 20 s because 'model_review' (running for 20 s) is still in progress`, and it was sent again alone. Lesson as before: one call at a time on a large assembly.
3. Held: `asm_insert` of a subassembly with `rotation {axis:[0,1,0], angleDeg:180}`, `fixed:false`, at an origin worked out from the mating part's holes. Origin and axes were read back. `face_list {component:"<sub>-1/<part>-1", near, withinMm}` gave the subcomponent's faces in assembly coordinates, and its hole axes matched the mating holes exactly. Three mates (one coincident, anti-aligned, and two concentric) followed: fully constrained, and the component did not move. `asm_interference {components:["<sub>-1"]}` ran in about a minute: "0 of the 27 involve" it. `doc_save` in place wrote only the top assembly.

Sorted into S180 (1), met again; S81 (1), met again; S177 (2), met again. Nothing to file (3): held.

**2026-12-11: a symmetric printed part of two side walls joined by a bridge, built in a SOLIDWORKS starved of memory, then inserted and mated in an assembly configuration**

Build `20261130-090728`. About 75 calls, about 25 of them waiting on a SOLIDWORKS that paged.

1. S92, met again, and caught: the first `equation_list` of the session, on a reference part, warned that `"BeltTopY"= 5.655mm` read back as 5. Every derived row read 0, and the warning said to restart before any `equation_set`. SOLIDWORKS had been running for about 75 min, with a 95-document assembly loaded and a second server process listed in `otherServerPids`. The geometry was built with typed sizes. After the restart (new PID, start time later) 17 globals and 19 dimension equations went in two `equation_set` calls, every value right, the volume delta 0.016 from typed precision. Held: S118's sign, now on a non-integer global.
2. S60 (e), the case it is for, met before the build that has it: 972 MB free of 7.5 GB, and SOLIDWORKS' working set at 92 MB (paged out). Every call on a part of 20 features took 22 to 35 s. `face_list`, `feature_chamfer` (105 s), `feature_list`, `model_mass`, `body_list` and `asm_component_list` each ran past their 50 s limit and completed late (`recentOps`, `lateCompletions`). `sw_status` itself ran past its 15 s limit twice. Nothing the server returned named memory. The cause was read from `Win32_OperatingSystem` and `Get-Process`. After a restart with the one part open, the same calls took 1 to 5 s.
3. S161, met again: `sketch_add {kind:"slot"}` drawn so that its lower end runs past the face's edge gave `regions: 0` for two closed contours. `sketch_info` then listed each arc's start, end and centre with no point on the arc and no sweep direction, so it could not tell whether an end arc bulged out of the slot or into it. A tool gap: `sketch_info` gives an arc no mid point. Workaround: the slots deleted and redrawn as two lines, a 3-point arc and a closing line, then made tangent. Fully defined, cut -334.396 against -334.4 by hand.
4. Held, the hint right: `feature_mirror {features:[5 features]}` about Front, whose copy would not touch the seed (a gap of 41 between the sides), gave `FEATURE_FAILED: ... created no feature`. Its hint was "The mirrored copy must touch the body ... A body of its own (merge:false): mirror it with 'bodies'". `feature_mirror {bodies:["B1"], merge:false}` worked, checked against reflected vertices. A later extrude that touched both bodies merged them into one (`bodyCountDelta: -1`).
5. S191, met again: `asm_mate_add {type:"distance"}` from a component's Right plane to a rail's end face put the component on the far side, 43.518 the wrong way, with a warning that said so. `feature_delete` of the mate, then the same call with `flip:true`, gave the side intended. The flipped result's warning reads as if the flip were unexpected ("If it should have stayed, add the mate again without flip").
6. S96, met again, harmless here: four `collinear` relations and one `coincident` to model edges or a vertex came back "geometry not checked". The sketches solved to the right places (the extrudes' volumes matched to 0.001).
7. Held: `asm_component_set {suppressed:true}` acts on the active configuration only. Suppressing two components in one configuration and the new one in the other left each configuration as intended (`model_review` in each). `asm_interference {components:[one]}` on a 31-component assembly took about 20 s with memory free.
8. Later the same session: `asm_interference {doc:"D97", components:[...]}` on an open, owned assembly that was not the active document gave `NOT_SUPPORTED: SOLIDWORKS returned no interference detection manager for this assembly`. After `doc_activate {doc:"D97"}`, the same call worked (0 of 51). The error and its lack of a hint read as if the assembly could never be checked. Proposed: the tool activates the document it is given, or its error names activation as the fix. Held: the same call on a user's assembly made active for reading only (not adopted), with a nested component `"<sub>-1/<part>-1"`, worked. It warned that pairs inside the subassembly are not checked from there.
9. A correction to point 3: `sketch_info` later listed the arc I drew myself, whose mid point bulges out of the slot, with start, end and centre in the same order as the `slot` kind's arcs. So the slot kind's arcs were probably right, and only `regions: 0` (S161) and the missing mid point or sweep direction made them unreadable. The redraw was likely not needed. The tool gap stands: an arc in `sketch_info` should carry its mid point.
10. `sketch_delete` of two lines whose dimensions had equations (`D1`..`D3@<sketch>`) removed the equations too, and its result did not say so (`relations 12 → 6` only). The redrawn dimensions came back with the same names, and `equation_list` showed the rows gone. They were set again by hand. Proposed: `sketch_delete` lists the equations it took with the dimensions, as `feature_delete` does.
11. `sketch_constrain {dimension:"horizontal", entities:[origin, a point straight above it]}` with `valueMm` 20.36 failed: `SOLIDWORKS created no horizontal dimension ... Hint: Check that the entities can carry this dimension`. The cause is that the two points stood at a horizontal distance of 0 when the dimension was made, and the hint does not name that. Workaround: the length of the adjacent line dimensioned instead (an equation `FinEndX - BridgeStartX`). Proposed: the hint names a zero current distance, or the tool nudges the point first.
12. Held: `sketch_finish` after moving a sketch's segments named each dependent feature that lost its references ("'Bridge sketch' now has rebuild warning 1", "'Corner rounds' ... swFeatureErrorFilletNoEdge"), which made the repair list one read. `sketch_info` on a sketch whose model-edge relations had dangled still read `constrained: "fully"` (S154, met again).
13. Missing tool: the server cannot read what the user has selected in SOLIDWORKS. The user asked "can you see the edges I picked?" and `vba_run` read them (`SelectionManager.GetSelectedObjectType3`, `GetCurveParams2`, start and end in metres, the decimal comma of the locale in `Format`). A first try had `&amp;` in place of `&` and failed as "probably a syntax error". Proposed: a `selection_list` tool giving each selected entity's type, id, pick point and component.
14. `feature_fillet` R3, and then R1.5, on a 5 mm concave edge where two faces meet at about 55° (free side), with its foot on a vertex shared by three other edges, gave `FEATURE_FAILED: SOLIDWORKS created no feature`. It failed the same way after rolling back before the chamfer that trims the edge's top. The hint, "A radius too large for the adjacent faces fails", was wrong at R1.5. Not resolved: left sharp. Proposed: on a fillet SOLIDWORKS refuses, the result says so as the API gives it (`GetErrorCode`), not a guess at the radius.

Sorted into S92 (1), met again; S60 (2), met again; S161 (3, 9), met again; S226 (3, 9), new; S191 (5), met again; S96 (6), met again; S210 (8), new; S86 (10), met again; S228 (11), new; S235 (13), new; S64 (14), part (v). Before its fix: S154 (12). Nothing to file (4, 7, 8, 12): held.

**2026-12-11: a large assembly opened read-only to read component positions for a new mount**

Build `20261130-090728`.

1. S109 and S189, met again, at the first document call after a launch: `sw_connect {launch:true}` attached (new process), and the next call, `doc_open {path:<a 130-component assembly>, readOnly:true}`, failed at once with `INTERNAL: COMException: The interface is unknown. (0x800706B5)`. `sw_status` and `sw_connect {}` then failed the same way; the process was `Responding: True`. No document had been open, nothing of the owner's. Workaround: the instance this session had launched was stopped, `sw_connect {launch:true}` attached a new one ("a new one (before: pid ...)"), and the same `doc_open` worked (one missing reference reported, a library bearing), followed by `view_screenshot` and `asm_component_list {allLevels:true}` without trouble. `sw_status` again returned the raw `INTERNAL` error, not its data with a `NOT_CONNECTED` note (point (c) of the first entry of 2026-12-10). New here: the failing call was neither a sketch call nor a mate, and came within seconds of the launch, so the instance may leave the running object table while still starting up (the welcome pane or add-ins loading).
2. Wasteful pattern: `asm_component_list {allLevels:true, limit:80}` on that assembly returned about 60 KB for the 80 rows, most of it children of subassemblies not needed. A filter by name prefix or by subassembly would have cut it to a third.
3. Later the same session, memory at 1.6 GB free of 7.5: `feature_list {doc:<path of a part loaded only as a component of the open assembly>}` ran past its 50 s limit (`TIMEOUT`). `sw_status` went on reading it as running (175 s, then 194 s) while SOLIDWORKS' CPU time stood still and `dialog_list` showed none. It never completed. Workaround: the instance was stopped (this session's, nothing dirty) and launched again. Proposed: a path that names a document open only as a component is refused, or opened read-only first. A running op whose SOLIDWORKS stays idle past its limit is reported as hung in `sw_status`.
4. S-item of point 10 of 2026-12-11's earlier entry (`sketch_delete` and equations), met again: deleting two lines of a 14-line profile took with them `D6` (on the deleted arm line, its equation `"Arm" / 2` gone too) and `D15` (a typed dimension to the deleted foot line). The result said only `relations 28 → 24`. Both were found by `sketch_info` and set again. Proposed as before: the result lists the dimensions and equations it removed.
5. Held: `sketch_finish` after that edit named the dependent sketch that lost its face ("'M5 holes sketch' now has rebuild warning 51 (swSketchErrorExtRefFail)"). `feature_delete {deleteAbsorbed, deleteEquations}` then listed the three equations it removed.
6. `asm_interference {components:[two new parts], includeCoincident:true}` listed the two parts touching each other, but not either new part touching a part inside a subassembly: one rests on a rail of a part two levels down (a coincident mate on those faces), and one touches a stand's face (figured, 12.5 x 350 of contact). No overlap was expected or reported. Whether touching pairs across a subassembly's boundary are listed at all is not known. Not reported `ok` wrongly, since the overlapping count is what was asked.

Sorted into S109 (1), met again; S231 (1), new; S149 (2), met again; S236 (3), new; S86 (4), met again; S210 (6), new. Nothing to file (5): held.

**2026-12-11: a revolved two-body placeholder of a bought ring-shaped part, with a tapped-hole pattern and a radial cut**

Build `20261130-090728`. About 30 calls, 4 of them lost to the connection.

1. S109, met again, on a new empty part: `doc_new` (1.1 s), then `sketch_start {on:{name:"front"}}` took 24.8 s, and the next call, `sketch_add` (a centerline, a 4-line polyline and an arc), failed after 17.4 s with `NOT_CONNECTED: Lost the connection to SOLIDWORKS (it closed or crashed)`. The process answered `Responding: True`, its window title naming the open sketch. `sw_status` and `sw_connect {}` then gave `NOT_CONNECTED ... can't be reached over COM`, with a second server process in `otherServerPids` (started 50 min earlier, another session's). No modal dialog could be checked, since nothing reached SOLIDWORKS. Workaround: on the owner's word, the process was stopped (nothing dirty but the empty part) and `sw_connect {launch:true}` attached a new one. The same calls then worked, and so did every call after them. Unlike the previous entry's point 1, the error was `NOT_CONNECTED`, not `INTERNAL`.
2. Held: `feature_revolve {merge:false}` on a second closed profile that shares a toroidal face with the first body gave a separate body, +16 868.166 against 16 868.4 by hand (a polygon approximation). The first revolve gave +150 729.546 against 150 729.1.
3. Held: `feature_hole {type:"tapped", size:"M3", standard:"iso", depthMm:6}` gave -30.681. That is the Ø2.5 tap drill × 6 (29.45) plus the 118° tip (1.23). Its warning named the under-defined placement sketch, and one `fix` on the point made it fully defined. `feature_pattern_circular` about a cylindrical face, 4 instances, gave -30.681 each.
4. S65, met again (per-body material): `material_set` sets one material on a two-body part of aluminium and acrylic, so the mass is wrong for the second body. Left as is; the gap is written in the design's notes.
5. A cut extruded 10 from an offset plane tangent to a Ø120 cylinder, through a Ø5 circle, gave -195.966. By hand: 196.35 less the 0.256 sliver between the plane and the cylinder, so 196.09, a difference of 0.13 (0.07%). Taken as the mass properties' tessellation. Not chased.

Sorted into S109 (1), met again; S65 (4), met again. Nothing to file (2, 3): held. Not filed (5): the mass properties' tessellation, 0.07%.

**2026-12-11: a large assembly opened read-only to read the space around a new mount, before a new part**

Build `20261130-090728`. No feature was built: the connection was lost first.

1. S109 and S189, met again, the third time that day on the same SOLIDWORKS instance (launched by another session 20 min earlier): `doc_open {readOnly:true}` of a 7-component assembly worked (one missing library reference), and so did `view_screenshot {view:"front", section:{name:"front"}}` and `asm_component_list`. About 10 min later, with no call between, `body_list {doc:<handle of a part opened before the assembly>}` and two `face_list` calls on it failed at once with `INTERNAL: COMException: The interface is unknown. (0x800706B5)`, and so did `sw_status` and `sw_connect {}`. The process was `Responding: True`. After the client reconnected the server: `NOT_CONNECTED ... can't be reached over COM`, with another server process in `otherServerPids` (another session's, started an hour earlier). Once that session had closed, `sw_status` listed no other server, but `sw_connect {}` still gave `NOT_CONNECTED`. So the other server was not the cause, or not the only one. Not resolved in the session: the instance had to be restarted.
2. Closing that instance with `CloseMainWindow` closed its window (title empty) and left the process running for over 60 s. The documents open were one saved part and one read-only assembly. This matches the restart note that a closed window can leave the process.
3. Proposed, as for S109: `sw_status` returns its data with a `NOT_CONNECTED` note on a COM `0x800706B5`, not the raw `INTERNAL` error. That note says that a client reconnect does not recover this state and the instance needs a restart, so the next session does not spend calls on `sw_connect`.

Sorted into S109 (1), met again; S231 (1, 3), new; S150 (2), met again. Held: S89 (1).

**2026-12-11: one printed part built and saved, then the connection lost before an assembly opened**

Server build `0.1.0-20261130-090728`.

1. S109, met again, the second day running. SOLIDWORKS was started by `sw_connect {launch:true}` at 17:15:26 (plain exe, no `-Embedding` on its command line; its parent the server process itself, still running). About 50 calls went `ok`: equations, sketches, extrudes, a circular pattern, a mirror, material, `doc_save {mode:"as"}`. About 90 s after the save the next call failed. That call was `doc_open` on a saved assembly, with nothing else between. It returned `NOT_CONNECTED: SOLIDWORKS is running (pid ...) but can't be reached over COM`, and so did `sw_status` and `sw_connect {}`. At that moment `dialog_list` read `{"dialogs":[],"uiBlocked":false}`, the process answered `Responding: True` with a 688 MB working set, and its window title named the part just saved. No subassembly move or rebuild came before it, so the trigger is not S109's limit-mate case. Not recovered in the session.

Sorted into S109 (1), met again. Held: S89 (1).

**2026-12-11: two parts inserted and mated into a large assembly (134 components), checked and saved**

Server build `0.1.0-20261130-090728`, on a SOLIDWORKS instance restarted after the entry above.

1. S81, met again: after `asm_insert` x2, six `asm_mate_add`, `doc_rebuild {force:true}`, `asm_interference` and `model_review`, all this server's calls on the assembly, the plain `doc_rebuild` that followed warned `'<assembly>.SLDASM' was modified outside this server since its last change (by the user?)`. Nobody else was in SOLIDWORKS. The forced rebuild left about 95 loaded parts and subassemblies dirty (`leftDirtyForeign`); the likeliest trigger is the forced rebuild or the `model_review` that reported "the model needs a rebuild" right after it. Reported as a warning, not a failure; the save went through.
2. Each `asm_mate_add` took about 40 s on this assembly, and a forced rebuild 48 s, so six mates and the checks took about 6 min. A `view_screenshot` and a `model_review` sent in parallel with a running call were dropped with `BUSY` after 20 s: in an assembly this size calls go one at a time.
3. Held: every distance and coincident mate landed on the side asked (`alignment:"anti_aligned"`), read back in the result's `verified` line ("at 12 mm along the normal of b"), so no separate read-back call was needed; an `asm_insert` with a 180 deg rotation about a tilted axis placed the part with its axes as figured by hand, and the mates then moved it by under 0.001 mm.

Sorted into S81 (1), met again; S177 (2), met again. Nothing to file (3): held.

**2026-12-11: two placeholder parts of a bought item built (revolves, cuts from reference planes) and placed, three components, in a large assembly**

Server build `0.1.0-20261130-090728`.

1. S81, met again, and it narrows the trigger: `doc_save {mode:"inPlace"}` of the assembly warned `'<assembly>.SLDASM' was modified outside this server since its last change (by the user?)`. Before it the server's calls on the assembly were `asm_insert` x3, `asm_mate_add` x9, `asm_interference` and `model_review`. No forced or plain rebuild came between, and nobody else was in SOLIDWORKS. The assembly read `dirty:false` in `doc_list` at the session's start. So the forced rebuild the previous entry suspected is not needed for it. Reported as a warning; the save went through.
2. S177, met again: a `view_screenshot` sent in the same message as a `model_review` on a 1-body part came back `BUSY` after 20 s, the review taking 21 s. On this build every call takes 20 to 30 s, so a pair sent together costs a retry: send them one at a time.
3. Held: one `sketch_constrain` step `{relation:"fix"}` with 19 entities fixed a whole 18-line profile and its centerline in one step ("relations 0 → 19", fully defined, 12.1 s). `asm_mate_add` with `at` points in each component's own part frame resolved the right faces every time; the result's `pickMm` echoes them in assembly coordinates, which checks the frame.

Sorted into S81 (1), met again; S177 (2), met again. Nothing to file (3): held.

**2026-12-11: a printed bracket revised in place (a profile sketch edited, bosses, cuts, a mirror remade by rollback, fillets and a chamfer), a mast lengthened, a distance mate reset in a large assembly**

Server build `0.1.0-20261130-090728`.

1. New, no open item: `feature_fillet {faces:[three planar faces], radiusMm:1}` returned `TIMEOUT` at 50 s and failed after 71 s with `FEATURE_FAILED: SOLIDWORKS created no feature (the API returned nothing)` and only the generic radius hint. The same two of those faces' edges sent as `edges` with `propagate:false` failed at once with a useful hint: `edge E48 ends tangent to E45; edge E43 ends tangent to E44 ... not in the call: turn propagate on or add them`. With that, the outer edges alone took (-18.335 mm³). The `faces` form gives no diagnosis where the `edges` form does: a face whose edges include a concave one meeting another round seems to be the cause. Proposed: run the same tangency/edge diagnosis for `faces` when SOLIDWORKS returns nothing. Cost: two failed calls, about 3 minutes.
2. S177, met again: a `face_list` sent beside another `face_list`, a `view_screenshot` beside `sketch_info`, and a `body_list` beside a `view_screenshot` were dropped `BUSY` after 20 s. With about 100 documents loaded (the assembly open) every call took 15 to 25 s, `sw_status` itself once 15 s (its own timeout), so any pair sent together costs a retry.
3. Held: `feature_delete` of a mirror, `feature_rollback` before the next feature, three new features, `feature_mirror` of four seeds (old and new) and `feature_rollback {to:"end"}`: every volume matched the hand figure to 0.001 (`-191.056` against -191.055), and the mirror's check "instance faces at the expected positions: 7/7".
4. Held: `sketch_delete` of three lines in a fully defined profile left a dimension on a kept endpoint (`D14`, a value with no equation) that `sketch_info` listed; a new line merged onto both kept ends (`endsMerged: 2`), and driving that kept dimension by an equation after `sketch_finish` moved the end to where the deleted geometry had been, with no relation added to the new line. The equations of the dimensions the deleted lines carried were removed first with one `equation_delete` of three; the new dimensions reused freed names (`D5`, `D12`), as S-known.

Sorted into S64 (1), part (u); S177 (2), met again. Nothing to file (3, 4): held.

**2026-12-11: edge breaks on a printed bracket - a cove boss and a cut inserted by rollback before four edge features, the edge features remade**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. New, no open item: mid-session, after an idle stretch of a few minutes (an `AskUserQuestion` wait), every call failed with `INTERNAL: COMException: The interface is unknown. (0x800706B5)`, `feature_info`, `sw_status` and `sw_connect` included. SOLIDWORKS kept responding (`Get-Process` `Responding: True`, the same PID, a document in its title). Reconnecting the MCP server (`/mcp`) changed the answer to `NOT_CONNECTED: SOLIDWORKS is running (pid ...) but can't be reached over COM: it may still be starting, or it runs with different privileges`, which was wrong on both counts: it had been reached minutes earlier, at the same level. Only ending SOLIDWORKS and `sw_connect {launch:true}` brought it back. Nothing was lost (no document dirty). Proposed: map `0x800706B5` (RPC_S_UNKNOWN_IF, the COM proxy lost) to a code of its own whose hint says the SOLIDWORKS process must be restarted, and have `sw_status` name it rather than fail with `INTERNAL`. Cost: a server reconnect, a SOLIDWORKS restart, about 5 minutes.
2. New, no open item: a concave round made as an extruded boss (`sketch_add` of a line, a line and an arc tangent to both, then `feature_extrude`) whose arc was tangent to a face exactly on that face's outer edge (radius = the wall's thickness) built and checked exactly (+53.650 mm³ against +53.650). But `feature_fillet` of R1 on that outer edge then failed four ways. With the faces before it (propagate on): `FEATURE_FAILED ... (the API returned nothing)` with the generic radius hint. `propagate:false` with the edge and its tangent neighbour: the same. Without the neighbour: the useful `edge E35 ends tangent to E37, not in the call`. One `feature_fillet {edges:[{at:...}], propagate:false}` on the collinear stretch alone came back `ok` with -5.262 mm³ for a 5 mm R1 (about -1.07 expected): its face was one R1 cylinder over the whole 30 mm edge with its axis 0.084 off the flat top's tangent, `faceCountDelta: 1`. So the `ok` hid a wrong result, caught only by the hand figure. Workaround: the boss's radius one round smaller (R - 1), so its tangent line meets the R1's; then the R1 took the whole edge at the first call (-15.900 against about -15.5). Proposed: warn in `feature_extrude`'s result, or `model_check`, when a new face is tangent to a face along that face's boundary edge (a zero-width strip a later fillet cannot roll on); and `feature_fillet {propagate:false}` should say when SOLIDWORKS took a longer edge than the one picked.
3. New, no open item (S60 holds a `TIMEOUT` of another kind): `feature_chamfer {edges:[{where:{ofFace}}], distanceMm:0.5}` on the bed face's 33 edges returned `TIMEOUT` at 50 s and finished 73 s later, `succeeded: true` in `sw_status`'s `lateCompletions`, the feature in place and named as asked. Two `sw_status` reads in a row were 2.5 s apart; a background `sleep 45` then one `sw_status` was the cheap wait.
4. Held: `feature_rollback {before:true}` to the first edge feature, then a boss and a cut inserted, rolled to the end: the edge features after them failed (`swFeatureErrorFilletInvalidRadius`, `swFeatureErrorFilletNoEdge` x2), and `model_review` named each. `feature_delete` of the four with `dryRun` first, then remade on `edge_list {where:{curve:"line", parallelTo:"y"}}` ids and `face_list {where:{feature}}` read before the delete. A rolled-back second set before the edges read the hand figure to the third decimal (47 577.656), and the face count held (135) at both sets.

Sorted into S109 (1), met again; S231 (1), new; S234 (2), new. Nothing to file (3, 4): held.

**2026-12-12: an edit to a printed part (features deleted, a global changed, a boss and a cut added), its assembly reopened and saved**

Build `0.1.0-sw2023-20261130-090728+e614682`.
1. S81, met again: `doc_open` of an assembly that was not open in SOLIDWORKS (one of its parts had just been edited and saved by this server, then closed) returned `dirty:true` at once. `model_review` was clean, and the `doc_save` with no other change warned "'….SLDASM' was modified outside this server since its last change (by the user?)". Nobody else touched it: SOLIDWORKS was windowless, and no document was open before the session. The save went through and was verified. The warning seems to come from the rebuild on open that the changed part caused.
2. Held: `feature_delete {deleteAbsorbed, deleteEquations, dryRun}` then real, `equation_delete` of the two globals left unread, `equation_set` of eleven globals at once to a second set and back (volume exact both ways), `sketch_start` on a face {at} with the frame read from the result, a polyline then one `sketch_constrain` with 8 steps, fully defined. 27 calls in all for the part, its assembly check and the saves.

Sorted into S81 (1), met again. Nothing to file (2): held.

**2026-12-12: one part placed and mated in a large assembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S149, met again: with about 100 documents open, nearly all the user's, `sw_status` returned its answer carrying `TIMEOUT: 'sw_status' has been running for 15 s and exceeded its 15 s limit`. Its own description says it never hangs. `doc_list` then returned all ~100 documents in full (tens of KB) to find the one assembly to adopt.
2. Held: `asm_insert` with a -90° rotation about Y, then two `coincident` (a face `{at}` in each part's own frame, and a plane pair) and one `distance` to a face `{id}`. Each one was verified and read back. The distance mate's result now names the side ("a ... at 10 mm along the normal of b"), so no separate read-back was needed. `doc_save` of the adopted assembly warned "modified outside this server since its last change (by the user?)" although it was clean when adopted (S81's pattern).

Sorted into S149 (1), met again; S81 (2), met again. Nothing to file (2): held.

**2026-12-12: two cuts added to an adopted printed part (hex pockets, holes through a tilted plate from an offset plane)**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S149, met again: `sw_status` returned its answer carrying its own 15 s `TIMEOUT` note, and `doc_list` returned all ~100 open documents in full to find the one part to adopt. S177, met again: `feature_list` sent beside `equation_list` was dropped `BUSY` after 20 s (the `equation_list` took 20 s on its own).
2. Lesson, no fault: a `feature_extrude {cut, end:"through_all"}` of two Ø7 circles along +X through a plate tilted 20° came back -491.382 mm³ against the exact 2·π·3.5²·6/cos 20° = -491.452, and each cylinder 140.4096 mm² against 140.415. Every square cut in the same part matched to 0.001. The 0.015% gap is SOLIDWORKS' figure on a cylinder cut obliquely, not a wrong shape (`faceCountDelta: 2`, axes exact): a hand check on an oblique hole should allow a few hundredths per hundred mm³.
3. Held: `sketch_add` of four `polygon` (6 sides, `inradiusMm`) drawn 1 mm off the hole centres on the plane they lie on, then one `sketch_constrain` of 16 steps (horizontal flats, a diameter on the construction circle, equal, centre dimensions from the origin, horizontal/vertical alignment of centres by `{at}`), fully defined, no snap to the model's hole edges. `ref_plane {kind:"offset"}` then `equation_set` on its `D1@<plane>`. Second set of eight globals and back, volume exact both ways.
4. Same session, later: S81, met again: `feature_delete` warned "modified outside this server since its last change (by the user?)" right after this server's own `doc_save` of the same part, with nobody else in SOLIDWORKS. S177, met again: `view_screenshot` sent beside a `face_list {near, withinMm:4}` (21 s) was dropped `BUSY`. Held: `feature_extrude {cut, end:"mid_plane"}` from a sketch on a tilted face; its result said "no floor at ±30 mm: the cut broke out of the body", which was correct and expected. `feature_fillet` of ten edges by id, with `propagate:false`, came out at the hand figure to 0.001 (-23.177).

Sorted into S149 (1), met again; S177 (1, 4), met again; S81 (4), met again. Nothing to file (3, 4): held. Not filed (2): a lesson, SOLIDWORKS' figure on an oblique hole.

**2026-12-12: two new printed parts from empty documents (a round air nozzle with a gallery and radial jets, a split clamp bracket)**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. New, no item found (S144 is the centre rectangle's centre only): `sketch_constrain` with a point given as `{at:[0,0]}`, as its own `entities` description reads ("sketch points {at:[x,y]} (where they are before this call)"), was refused before any step: "INVALID_ARGUMENT: 'steps[0].entities[0]': 'at' needs a 'type' (face, edge or vertex) here. Nothing was changed." `{at:[0,0], type:"sketch_point"}` worked at once, and in every later sketch. Either the bare `{at}` resolves to a sketch point in an open sketch, or the description says the `type` is needed; the hint names face, edge or vertex, not `sketch_point`, so it does not lead to the fix. Cost one call.
2. S149, met again: `sw_status` at the session's start came back with its own 15 s `TIMEOUT` note; `doc_list` returned ~110 open documents in full only to see whether another session held SOLIDWORKS. S177, met again: `model_review` sent beside `body_list` (20 s on a 1-body part) was dropped `BUSY` after 20 s.
3. Held: `equation_set {equations}` of 3 and 5 globals on two new empty parts, then 6 and 8 dimension equations in one call each, then the second set and back in one call each; no S92 recurrence, values exact. Every cut and boss read against a hand figure: the jet (Ø1.5 from the axis through one wall of a Ø20 tube) -12.400 against about -12.4, a chamfer C0.5 on two circular end edges -15.446 against -15.4, a slit through a bore -505.777 against -506.3 figured flat; second sets exact to the hand work within those.
4. Same session, later (two parts inserted in a large assembly, read, deleted again): S81, met again: `asm_component_move` and `feature_delete` each warned "'<assembly>' was modified outside this server since its last change (by the user?)" right after this server's own `asm_insert` and move, nobody else in SOLIDWORKS. Lesson, no fault: `asm_interference {components:[A, B]}` reads only the pairs among A and B ("0 of the 62 involve A, B" while each clashed with a third component); each component alone gave the clashes. Held: `asm_insert` with an axis-angle worked out from a wanted 3x3 rotation read back within 0.001 mm and the axes as figured; `asm_component_move {absolute}` the same. `face_list {where:{component:"<sub>-1/<part>-1", extreme:"+x"}}` worked where the subassembly's name alone returned no faces. S177, met again: a second `face_list` sent beside the first was dropped `BUSY`.

Sorted into S228 (1), new; S149 (2), met again; S177 (2, 4), met again; S81 (4), met again; S208 (4), new; S220 (4), new. Nothing to file (3, 4): held.

**2026-12-12: a vendor's STEP imported, saved as a part and mated into a large assembly (a coincident face, a concentric hole, a parallel plane)**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S5, not met this time: `doc_open` of a vendor STEP (one product, one `MANIFOLD_SOLID_BREP`, written by Pro/ENGINEER) gave `solidBodies: 1, surfaceBodies: 0` and the vendor's box to the micron, reported so; `doc_save {mode:"as"}` to `.SLDPRT` then held. The case S5 records (a STEP this server exported, or the earlier vendor part) still stands; a single-solid foreign STEP came in clean.
2. S149, met again: `sw_status` at the session's start came back with its own 15 s `TIMEOUT` note; `doc_list` returned ~110 open documents in full.
3. Lesson, no fault: `face_list {where:{normal:[0,0,-1]}}` was refused, `normal` being a string (`"-z"`); the refusal printed the full schema, and the retry with `"-z"` listed the 31 faces in one call. An `asm_mate_add` pick at a point worked out from the vendor's sizes missed by 0.4 (`ENTITY_NOT_FOUND`, the nearest three faces listed with their distances): the face was recessed there. The listing made the retry exact.
4. Held: `asm_insert` with a rotation and `fixed:false`, then `asm_mate_add` coincident (faces, `anti_aligned`), concentric (two cylinders picked by `at` in each part's coordinates, `tolMm 0.05`), parallel (two named planes): each solved and verified, the last reporting `constrained: fully`. `asm_interference {components:[one], includeCoincident:true}` gave 14 touching pairs, 0 mm³, all with the intended neighbour, in one call on a 140-component assembly; `model_review` clean.
5. Same session, later: missing tool, no item found: an image on a face (a decal, or a texture appearance sized and placed). `appearance_set` takes a colour and transparency only. Through `vba_run`: `Extension.CreateDecal` returns a `Decal` whose late-bound object offers only `MaskType` and its mask members; `TextureFilename`, `Width` and the rest live on `RenderMaterial`, which a decal is cast to, and `vba_run`'s BASIC has no type library (`Dim x As SldWorks.RenderMaterial` would not run: "RunMacro2 returned False"), so a decal cannot be made there. Workaround that held: `Extension.CreateRenderMaterial("<install>\data\graphics\Materials\texture.p2m")`, `TextureFilename`, `FixedAspectRatio = False`, `Width`/`Height` in metres, `Emission 0.8`, `AddEntity(face)`, `AddRenderMaterial`: the image fitted the face, centred, the default mapping (4). A first try with the default 75.5 mm tile left a tiled image; `DeleteRenderMaterial(id, False|True)` then returned True and deleted nothing (the count stayed 3, the tile still shown) until `RemoveAllEntities` was called on it first (itself returning False with its entities at 0), after which the same delete took it. Proposed: an `appearance_set {textureFile, widthMm, heightMm}` option, or a `decal` tool built in the server where the cast is available.
6. Same session, the workaround of point 5 went wrong, unreported: after `appearance_set` on the whole part and on one face, the part held two render materials, the whole part's colour first. A script that took `GetRenderMaterials()(0)` as "the tiled texture", read its entity and deleted it, removed the part's colour and put the new texture on the part document (the entity read was `PartDoc`, not the face), so the image wrapped every face, the back among them. Caught only by the owner's view of the back. Lesson: in `vba_run`, pick a render material by its `TextureFilename` and its entity's type, never by index; after `appearance_set`, the colours are render materials too. Fixed by removing the texture's entities and deleting it, adding it again on the face, and `appearance_set` on the part again.

Sorted into S149 (2), met again; S192 (5), part (g). Nothing to file (1, 4): held. Not filed (3, 6): a lesson (3); the session's own script, its lesson in the entry (6).

**2026-12-12: a split clamp bracket redrawn for another face of an upright, then two new parts placed and mated into a large assembly (three face/plane mates, a concentric, a distance, an angle)**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S190, its decision of 2026-12-09 met as a trap, reported `ok`: `asm_interference {components:["<new bracket>-2","<new nozzle>-2"], includeCoincident:true}` answered "SOLIDWORKS listed 73 pair(s): 27 overlapping, 46 touching ...; 0 of the 73 involve <new bracket>-2, <new nozzle>-2", `count: 0`, while the bracket stood face to face on a third part through a coincident mate made a minute before. Named with that third part instead, the same call listed the contact (2 touching pairs). With several names the filter keeps only pairs between them, as S190's run decided, but the check line's "involve" reads as each named part against the whole assembly: read so, as the clearance check of a new part and its mating part, the filtered call passes any clash with the rest. The first call of the session, without `includeCoincident`, was read that way, and the doubt came only from the second. Worked: one unfiltered call, its 27 pairs read for the two names (about 5k characters). Proposed: with several names the check line says "between" (or "among"), not "involve"; or a note that pairs with unnamed components were left out.
2. Lesson, no fault: `sketch_constrain {relation:"coincident", entities:[{name:"Arc3"},{name:"origin"}]}`, meant to put a redrawn arc's centre on the origin, put the origin on the arc's curve (`changed`: the centre to (-12.70, 7.99), the length 39.84 to 15.71, the sketch under-defined). SOLIDWORKS' meaning, and the `changed` list showed it at once. Worked: the arc and its line deleted and drawn again, `concentric` with the arc it continues and `equal`; 3 calls lost.
3. Held: `asm_mate_add {type:"distance"}` from a part's plane to a face of another put the part on the far side (Y 7.36 where 313.94 was meant) and its warning said so in plain words, with the remedy; `feature_delete {features:["Distance17"]}` on the assembly removed the mate, and the same call with `flip:true` landed it at 313.940112. `angle` 2.57° between two parts' planes solved to the expected rotation rows (-0.04484, 0.99899).
4. S149, met again: `doc_rebuild {force:true}` on the assembly returned ~100 documents of `leftDirtyForeign` in full (about 5k characters) where a count would do; `model_review` right after the forced rebuild and two interference runs still warned "the model needs a rebuild". S81, met again: `asm_mate_add` and `doc_save` on the assembly warned "modified outside this server since its last change (by the user?)"; the owner was not known to be working in it.
5. Lesson, no fault: `model_measure {a:{type:"body", component:"<c>", at:[assembly point]}}` was refused (ENTITY_NOT_FOUND, "in <c>'s coordinates"), `at` being in the component's own frame as documented; a face `id` from an assembly `face_list {component, near}` measured at once.

Sorted into S208 (1), new; S191 (3), met again; S149 (4), met again; S180 (4), met again; S81 (4), met again. Nothing to file (3): held. Not filed (2, 5): lessons, SOLIDWORKS' meaning of the relation (2) and the documented frame of `at` (5).

**2026-12-12: no connection after the owner restarted SOLIDWORKS (S150 met again)**

Build `0.1.0-sw2023-20261130-090728+e614682`. 1. S150, met again: `sw_status` and `sw_connect` gave `NOT_CONNECTED: SOLIDWORKS is running (pid 17580) but can't be reached over COM: it may still be starting, or it runs with different privileges than this server.` four times over about 35 minutes. The one `SLDWORKS.exe` had started 16:36:15, with no main window (`MainWindowTitle` empty) and `Responding: True`: a closed SOLIDWORKS whose process stayed. `sw_status` reported `uiBlocked:false` and `solidWorksStarted` of that process, with no word that it was windowless. Cost: the session's build could not start, and the job moved to a new session; the hint "still starting" sent the owner nowhere.

Sorted into S150 (1), met again.

**2026-12-12: a large assembly read for clearances (component lists at all levels, faces of named components, one section screenshot), after a leftover SOLIDWORKS was ended**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S150, met again and resolved by hand: `doc_list` and `sw_status` still gave `NOT_CONNECTED` on the same windowless `SLDWORKS.exe` the entry before this one named (pid 17580, about 50 minutes old, working set 222 MB, `MainWindowHandle` 0, parent the shell host). Ended on the owner's word (`Stop-Process`), no `SLDWORKS.exe` left, then started by `Start-Process SLDWORKS.exe`. Its process still read `MainWindowTitle` empty for 170 s (a visible top-level window "SOLIDWORKS Premium 2023 SP3.0" listed by `EnumWindows`), and the first `sw_connect` after that attached at once ("first connection of this server", `launched:false`). So `MainWindowTitle` empty is no sign of a leftover on its own; a working set far below a loaded session's and an age of many minutes were. Bears on S150 (a)'s rule.
2. S189, not met: a SOLIDWORKS started from its exe, by a script and not by the server, entered the running object table within about 3 minutes.
3. S177, met again, the caller's fault: two `sketch_info` calls sent while a third ran both came back `BUSY: 'sketch_info' could not start within 20 s ...`; sent again one at a time, each answered in under 2 s.
4. Lesson, no fault: `face_list {where:{component, near, withinMm:25}}` on a component whose faces lay 30-40 mm off the point returned `total: 0`, and `extreme:"+x"` / `"+y"` with the same component gave the one face needed in one call each; on a large assembly the `extreme` read is the cheaper first probe for "how far does this neighbour reach".
5. Same session, later, two new parts built (a clamp plate of one extrude, three cuts, a pattern and a round; a plain cylinder): every feature's `volumeDeltaMm3` and `faceCountDelta` matched an exact solid figured beforehand to the third decimal; `equation_set` of three globals at once moved the plate by +3 421.299 and back by the same. Held.
6. Lesson, no fault: two arcs drawn with their centres at the origin (a hoop broken by a tongue) had two sketch points within 1.4e-5 mm of each other; `sketch_constrain {relation:"coincident", entities:[{at:[-3e-6,7e-6], tolMm:1e-5, strict:true},{name:"origin"}]}` took the one meant, then `concentric` and `equal` brought the other. The check line read "point on the entity" for a point-to-point coincident, as it did when the origin went onto a curve in the entry before; the geometry (`sketch_info` centres at [0,0]) was what told them apart.
7. S149, met again: `doc_list` at the end, with a large assembly open read-only, returned 106 documents in full (about 25k characters) to learn that none was dirty; a `dirtyOnly` filter or a count would do.

Sorted into S150 (1), a line in (a); S189 (2), a line; S177 (3), met again; S149 (7), met again. Nothing to file (5): held. Not filed (4, 6): lessons, the cheaper `extreme` read (4) and a point picked by a tight `tolMm` (6).

**2026-12-12: a two-part subassembly made (a bracket fixed, a rod by concentric, coincident, parallel), inserted rigid into a large assembly and mated by two faces and a distance, two old components deleted with their mates**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S208, met again: `asm_interference {components:["<sub>-1/<bracket>-1","<sub>-1/<rod>-1"], includeCoincident:true}` answered "SOLIDWORKS listed 74 pair(s): 27 overlapping, 47 touching ...; 0 of the 74 involve ...", `count: 0`, with the bracket's face held on a third part's face by a coincident mate made minutes before. It also warned that pairs inside the subassembly are not checked from there, which was right and useful. The unfiltered call (27 pairs, none with the subassembly) and the subassembly's own call (0 pairs, 0 touching) were what the check rested on.
2. S197, met again: `model_measure {a:{component, type:"face", at}, b:{id}}` on the two faces of that coincident mate returned `angleDeg: 0, parallel: true` and no `distanceMm` at all; the pick point read back on the plane (Z equal to the other face's to 1e-6) was what showed the gap was 0.
3. S191, held as documented: `asm_mate_add {type:"distance"}` from a part's Top plane to a face below put it 147.29 under where it was meant, warned in plain words; `feature_delete` of the mate, then the same call with `flip:true`, landed it at the expected Y to 1e-4. The second warning read "put a on the other side of b from where it was before the mate, as flip asks ... If it should have stayed, add the mate again without flip": "before" was the wrong place the deleted mate had left, so the warning reads as if the right call were the mistake. Proposed: when the component was moved by a mate since deleted, say so, or compare with the insert's placement.
4. S149, met again: `doc_rebuild {force:true}` listed ~100 `leftDirtyForeign` documents in full, and the end `doc_list` 110 documents in full (about 25k characters) to learn which few the session owned were dirty.
5. S81, met again: `doc_rebuild` on the top assembly, right after `doc_save` of the subassembly it holds, warned "'....SLDASM' was modified outside this server since its last change (by the user?)"; nobody else was working in it.
6. Lesson, no fault: `doc_open` of an existing assembly gives `access: "owned"`, so the backup that `doc_activate {allowEdit:true}` makes is not made; the file was copied by hand before the first change.

Sorted into S208 (1), met again; S197 (2), met again; S191 (3), met again; S149 (4), met again; S81 (5), met again. Not filed (6): the access of a document `doc_open` opened, as documented.

**2026-12-12: a second upright placed by two face mates and a distance, a rod lengthened, a new printed clamp of seven extrudes and cuts, inserted turned 180 deg into a subassembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Missing word, reported `ok`: `face_list {where:{component:"<subassembly>-1", extreme:"+x"}}` on a top assembly returned `faces: [], total: 0` for two subassemblies of 14 and 29 components, with no hint that a subassembly is not taken there; a nested part's name (`"<sub>-1/<part>-1"`) answered at once. Read as "nothing there", it would have passed a clearance. Proposed: refuse a subassembly's name, or take its children, or say so in a warning. Near S210.
2. Held: each of the seven features' `volumeDeltaMm3` and `faceCountDelta` matched an exact figure to the second decimal (the cases the hand figure first missed, a circular cap already removed by an earlier cut, showed as a 0.86 mm3 gap and were explained); `equation_set` of two globals moved the part by +829.787 and back by the same; `asm_insert {rotation:{axis:[0,1,0], angleDeg:180}}` read back the rows as asked.
3. Lesson, the caller's: `sketch_constrain {relation:"midpoint", entities:[{name:"origin"},{name:"Line2"}]}`, meant to centre a slot, put the left edge through the origin and dragged the rectangle; `sketch_info` showed it, and the slot was kept by dimensioning its length from there. The `changed` list was not in that step's result, as it is for a dimension.
4. S197, met again: `model_measure` between two parallel faces of two components gave `normalDistanceMm: 0.99` and `distanceMm: 27.06` (the faces' nearest points), which was the useful pair; no body-to-body least distance between the two components was available to say how near they come.

Sorted into S220 (1), met again; S197 (4), met again. Nothing to file (2): held. Not filed (3): the caller's relation, shown by `sketch_info`.

**2026-12-12: a configuration of a profile part with its length global set per configuration, a printed L bracket of five extrudes and cuts with a mirrored rib, three components placed by face, width and plane mates**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. S65 (s), workaround held: no tool sets a global variable per configuration (`config_table` takes none). One `vba_run` did it: `swDoc.GetEquationMgr.SetEquationAndConfigurationOption(0, """Length""= 150mm", 1, Empty)` with the new configuration active (1 = this configuration), `ForceRebuild3`, the volume read in that configuration, then `ShowConfiguration2` to the other and the variable and volume read there (400, unchanged): one call, every value as figured.
2. S81, met again: `doc_save` after that `vba_run` warned the part "was modified outside this server since its last change (by the user?)"; the change was the server's own `vba_run`. The same warning on the top assembly's save after `asm_insert` and mates made by this session.
3. S208, met again: `asm_interference {components:[three new parts], includeCoincident:true}` listed only the pairs among those three, so the faces mated to two components not named (0 mm3 contacts by mates) were missing; naming those two as well listed them. The check line said "4 of the 91 involve ...", where "among" was meant.
4. S177, met again, the caller's: `model_review` and `asm_interference` sent together on a large assembly; the second came back `BUSY` after 20 s and was sent again alone.
5. New, small: `model_review` on the assembly right after `doc_rebuild {force:true}` (no error, 26 s) gave a warning "the model needs a rebuild (doc_rebuild)", with nothing changed between the two calls.
6. S149, met again: the forced rebuild's result listed ~105 `leftDirtyForeign` documents in full.
7. Held: `sketch_constrain` `collinear` of a sketch line with a model edge and `coincident` of a sketch point with a model vertex ("geometry not checked") placed the geometry right, read by the feature's exact volume at two values of the global that moves those edges; `ref_plane {kind:"mid_plane"}` between two faces; `feature_mirror` of a rib whose copy's merged faces differ from the seed's warned "0.73 x the seed's area" with the volume and face count both as figured; `asm_insert` with `rotation {axis:[1,0,-1], angleDeg:180}` read back the rows as worked by hand; `width` mate centred the tab.

Sorted into S252 (1), new; S81 (2), met again; S208 (3), met again; S177 (4), met again; S180 (5), met again; S149 (6), met again. Nothing to file (7): held.

**2026-12-12: a printed part of 12 features with arcs about an off-origin centre driven by globals, a flat strip part, six components mated plane-to-axis, face and angle in a subassembly, checked in a large assembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. New, reported as a failure with a misleading hint: `equation_set` of a global with `sqrt(...)` gave `FEATURE_FAILED` "Check the syntax: names in double quotes, units on numbers ..."; SOLIDWORKS' square root is `sqr()`, and with it the same equation went through. Four calls spent. Proposed: the hint names `sqr` when the expression holds `sqrt`.
2. New: `equation_set` of a global with `sin(5.5deg)` (and `"W" * sin(5.5deg)`) was refused, `VERIFY_FAILED` "SOLIDWORKS kept the previous equation"; `sin(5.5)` was taken as degrees, with the warning "Bare number(s) 5.5 ... write units (60mm, 30deg)", the very form refused. On a dimension's equation `tan(15deg)` was taken. So a global takes trig of bare degrees only; the warning should not ask for `deg` there.
3. S191, met again, reported `ok`: `asm_mate_add {type:"distance"}` from a component's Top plane to another's reference axis, `alignment: closest`, 4 mm, moved the component to the axis's other side (its origin from 4 mm one side to 4 mm the other, 8 mm), the result saying "distance geometry not checked for plane/axis". `feature_delete` of the mate (and the angle mate after it), then `flip:true` put it back. On three identical cases after, inserted at the same pose, `flip:true` kept the inserted side: which side `flip` gives is not predictable from the call.
4. Missing: a cylindrical face's axis cannot be a mate entity: `asm_mate_add` with `{component, type:"axis", at:[...]}` on a hole's face answered "'at' works for face, edge, vertex and sketch_point; use 'name' for axis". A reference axis per hole was added to the part (`ref_axis {kind:"cylinder"}`), four calls. Proposed: `type:"axis"` with `at` on a cylinder resolves to its axis (a temporary axis).
5. S177, met again, the caller's: two `model_measure` sent together on a 100-component assembly; the second `BUSY` at 20 s, sent again alone.
6. S81, met again: `doc_save` of the top assembly warned it "was modified outside this server since its last change (by the user?)" after `doc_open`; nothing but the server had touched it since.
7. Held: `sketch_constrain {relation:"merge"}` with `{at, tolMm: 5e-06 .. 5e-05, strict:true}` picked arc centres that sat 1e-5 to 2e-3 mm from a construction-line end, one by one, where a plain `at` named the same point twice ("needs 2 different entities"). Each of 15 features' `volumeDeltaMm3` and `faceCountDelta` matched an exact solid to the third decimal, at both values of seven globals.

Sorted into S242 (1, 2), new; S191 (3), met again; S243 (4), new; S177 (5), met again; S81 (6), met again. Nothing to file (7): held.

**2026-12-13: a printed part's twelve features replaced in place from an exact-solid plan, its face mates in a subassembly made again, a placing distance changed in a large assembly**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. New, extends the entry of 2026-12-12 ("a printed part of 12 features ...", point 2): `equation_set` of 13 dimension equations at once was refused `FEATURE_FAILED`, the hint "Check the syntax: names in double quotes, units on numbers ...", on the one row `"<angle var>" + 5.5deg`; the same batch without that row went through, with `+ 3deg`, `+ 11deg` and `+ 13deg` taken. `"<angle var>" + 5.5` alone was taken, with the warning "Bare number(s) 5.5 ... write units (60mm, 30deg)", the very form refused. So a decimal followed by `deg` fails in a dimension's equation too, not only inside a trig function of a global; a whole number with `deg` passes. One call lost; the batch's rollback was right.
2. S215, met again: `feature_delete {deleteAbsorbed:true, deleteChildren:true, deleteEquations:true}` of a part's 15 features (every body feature and two reference axes) warned for four absorbed sketches "expected to go but is still in the model" (sketches of cuts made on the deleted boss, and of a revolve cut), and the 10 equations on their dimensions stayed, not named in the result's `equations`. A second `feature_delete {deleteEquations:true}` on the three sketches not reused removed them with their equations, one call; `equation_list` read after the first delete found them.
3. S149, met again: `asm_component_list {allLevels:true, limit:200}` on an assembly of about 150 components ran out at 50 s (`TIMEOUT`, done at 56 s after the caller gave up); the next `sw_status` ran past its own 15 s, its note naming a dialog `'': "Title / Description / Button1 / Button2" [buttons: ]` that `dialog_list` right after did not list (`dialogs: []`). The top-level `asm_component_list {limit:40}` answered, and was enough: placements inside a rigid subassembly were worked from its `originMm` and the subassembly's own component list.
4. S81, met again: `doc_save` of that assembly warned it "was modified outside this server since its last change (by the user?)"; it had opened dirty from its load rebuild, and the only change after was this server's `dimension_set` of one mate distance.
5. Small, the caller's: `feature_revolve` with no `axis` refused "Sketch has 3 centerlines (Line3, Line4, Line9)", two of them converted model edges set to construction by `sketch_construction_set`, not centerlines drawn; with `axis {name:"Line9", sketch}` it went. SOLIDWORKS counts construction lines as axes, so the message is right; the hint could say a construction line counts.
6. Held: `sketch_constrain {relation:"concentric", entities:[{name:"Arc2"}, {at:[<construction-line end>]}]}` put a three-point arc's centre on a point where six construction lines meet, the arc's own centre 0.002 mm off; later `{at}` on that spot took the arc's centre ("took the nearest, Arc2 centre"), harmless once concentric. Each of 12 features' `volumeDeltaMm3` and `faceCountDelta` matched an exact solid to the third decimal; seven globals set to a second set read its figure (42 900.967, 55 faces) and back. 14 mates on deleted faces and axes errored (code 51) and the plane-to-plane, distance and angle mates on reference planes held; the 14 deleted by `feature_delete` on the assembly and made again, each solved and verified, `asm_interference` 0.

Sorted into S242 (1), new; S215 (2), met again; S149 (3), met again; S240 (3), met again; S81 (4), met again. Nothing to file (6): held. Not filed (5): the message was right, a construction line counts as an axis.

**2026-12-13 (2): rounds and edge breaks on a printed part of 12 features, with a large assembly loaded beside it**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Timing, with an assembly of about 150 components and 110 documents loaded (the part not in it at top level, its subassembly is): every call on the part, a `sketch_info` or a `face_list` included, took 19 to 29 s (`sw_status` recentOps: sketch_info 19.2, edge_list 22.8, face_list 21.9, feature_fillet 21.7 to 29.3), the part's own rebuild 0.5 s. `feature_chamfer` of 0.5 on a face's outer loop (27 edges) and `feature_fillet` R1 on another's (25 edges) each ran past the 50 s limit (`TIMEOUT`) and finished later, right (a `body_list` after them read the figured volume and faces); the first `body_list` sent at 77 s came back `BUSY`. S149's family: the call's own overhead, not the feature, grows with what is loaded.
2. Held: `sketch_delete` of two construction lines carrying an angle dimension, then `sketch_constrain {relation:"tangent"}` of a line and an arc, left the sketch fully defined, the arc's end moved to the tangent point (`changed` named both segments with their lengths before). Deleting three sides of a revolve's rectangle dropped two dimensions on the line kept (relations 8 -> 2, its `D3`, `D4` gone, not said in the result); a `sketch_info` read them missing. Small: the result could name the dimensions it removed.
3. Held: every fillet and chamfer's `volumeDeltaMm3` and `faceCountDelta` matched an exact solid to the third decimal but the last (R1 round a face of 25 edges: -55.789 against -55.801, 118 faces as figured), a vertex blend's difference.

Sorted into S86 (2), met again. Before its fix: S238 (1). Nothing to file (3): held.

**2026-12-13 (3): counterbores and edge breaks on two printed clamp plates, after a restart for S92's state**

Build `0.1.0-sw2023-20261130-090728+e614682`.

1. Held, S92 / S118's sign: on a SOLIDWORKS running about 3 h, `equation_list` of two parts warned before any write ("all 3 rows defined from globals that read non-zero as 0 ... restart SOLIDWORKS before any equation_set"; on the second part also "reads \"MastBX\"= 90.6mm as 90"), the globals whole numbers (10, 45, 118) and one decimal. The feature dimensions themselves read right (53.4386, 63.4386) in `sketch_info`. After the process was ended (`Stop-Process`, no document dirty) and `sw_connect {launch:true}` (new pid, "a new one (before: pid ...)", S189 not met), both parts' equations read their values, and two `equation_set` batches per part (a second set and back) held, volumes to the third decimal.
2. `sw_status` as the first call with about 110 documents loaded: `TIMEOUT` at 15 s, its result still returned in full with the note. `doc_list` before it answered.
3. S177, met by the caller: five `sketch_info` sent together, four dropped `BUSY` after 20 s; sent again one at a time, each answered.
4. Held: `sketch_constrain {relation:"concentric", entities:[{name:"Arc1"}, {name:"Arc1", sketch:"<another sketch>", type:"sketch_segment"}]}` tied a new circle to a hole's circle in a consumed sketch, the sketch fully defined with one diameter; the cut that followed matched its figure. `feature_pattern_linear` over two seeds (a through hole and its counterbore) after the old pattern was deleted: -815.008, the sum of both seeds.
5. Small: `doc_save` of an assembly opened by `doc_open` (reported `dirty:true` at once, from the rebuild of two parts changed just before) warned "was modified outside this server since its last change (by the user?)": nothing but that rebuild had touched it. The warning could tell a document dirty on open from one changed by hand.

Sorted into S118 (1), a line; S92 (1), met again; S177 (3), met again; S81 (5), met again. Before its fix: S238 (2). Nothing to file (4): held.

**2026-12-13 (4): components inserted and mated in an assembly of about 160 components**

1. S177 (the `edge_list` cost on a component of a large assembly), met again: `edge_list {where:{ofFace:"F176", curve:"line", parallelTo:"y"}}` on a face of one component, an id from an assembly-level `face_list`, `TIMEOUT` at 50 s and still running at 87 s; a `feature_delete {dryRun}` sent then came back `BUSY` after 20 s, a write waiting 20 s as decided. The face's edge was not needed: its plane was figured from the part's `face_list` (normal and pick point) instead. The description does not yet say the cost.
2. Held: `asm_insert` with a rotation and `asm_mate_add` on faces picked `{component, at}` in part coordinates, eleven mates over five new components, each resolved on its first call; a slot's end arc taken as a concentric target for a hole.
3. Small, as entry (3) point 5: `doc_save` of an assembly adopted with `doc_activate {allowEdit}` warned "was modified outside this server since its last change (by the user?)", `doc_list` having read it not dirty at the start.
4. `asm_structure {kind:"form", components:[four parts], saveTo:"<folder>/<name>.SLDASM"}` on four top-level parts with mates among them and to a fifth part: `VERIFY_FAILED: Not in the subassembly afterwards: <the four>`, yet the assembly then held a virtual subassembly `Assem1^<assembly>-1` (path under `%TEMP%/swx<pid>/VC~~/`) with the four as its children, unsaved, and no file at `saveTo`. Nothing rolled back. `asm_structure {kind:"dissolve"}` on it then held: the four back at the top under new instance numbers, their mates kept, `model_review` clean. The verify likely looks the parts up by their old names, which the form renumbers; a failed form should roll back or report what it left. Worked around by a new assembly (`doc_new`, the parts inserted and mated, `doc_save {mode:"as"}`) and `feature_delete {deleteChildren}` of the loose parts.

Sorted into S177 (1), met again; S81 (3), met again; S244 (4), new. Nothing to file (2): held.

**2026-12-13 (5): two edges the owner marked on a screenshot, rounded then chamfered on a printed part**

Build 0.1.0-sw2023-20261130-090728+e614682.

1. Missing, telling edges marked on the owner's screenshot: `view_screenshot {view:"current"}` returns the picture but not the view's orientation, so which model axis runs up the screen had to be guessed. Two wrong readings (axis +y, then +x) were reasoned from face shading before one `vba_run` read `swDoc.ActiveView.Orientation3.ArrayData`: each model axis's screen direction, after which the marked edges' screen lengths settled it in one step (28 against 13 mm projected, the image's ratio 2.05). A `view_screenshot` result giving the view matrix, or the screen up and right as model vectors, would save this. Also `GetSelectedObjectCount2` read 0: the blue edges in the owner's image were not a live selection.
2. Held: `feature_fillet` on two convex edges with a radius equal to the adjacent face's width warned "F227 ... is gone after the fillet", as planned, volume -172.746 against -172.74 by hand. `feature_delete` of it restored the volume exactly. `feature_chamfer {distanceMm:3.059412}` at `at` points on the same edges: -402.48 against -402.48, and its per-edge leg check ("a face taken whole ... the leg ends on F253") named the consumed face, which is what was meant.
3. S177 / entry (2) point 2, met again: `sw_status` first, `TIMEOUT` at 15 s with ~110 documents; then `model_info` sent with `view_screenshot` came back `BUSY` after 20 s.

Sorted into S245 (1), new; S177 (3), met again. Before its fix: S238 (3). Nothing to file (2): held.

**2026-12-15: a welded tube frame, a sheet-metal enclosure of about 30 parts and four subassemblies placed in an assembly of about 220 components, over four sessions (2026-12-14 and 15)**

Build `0.1.0-sw2023-20261214-135811+3f7a705` for the last sessions; the first steps of 2026-12-14 likely on the build before it. Points gathered from each step's subagent and three read-only checks.

1. S177 / S60, timing in a large assembly, met again and worse: with an assembly of about 200 to 220 components open, every call took 150 to 380 s of SOLIDWORKS CPU, `sw_status`, `config_list` and `doc_list` included, memory fine; they came back `TIMEOUT` at 50 to 120 s with the result lost and completed later (recentOps). A restart did not help in one session; in the next, on a freshly started SOLIDWORKS, the same assembly answered in seconds. With 144 to 158 components, 11 to 14 s a call, `asm_component_list {allLevels}` 27.6 s; paged at 20, about 20 s a page; `{allLevels, limit 60}` on ~190 components `TIMEOUT` at 50 s, done at 66 s. `doc_list` with it open lists ~120 loaded documents.
2. `vertex_list {where:{ofFace}}` on a 144-component assembly: `TIMEOUT` at 50 s, SOLIDWORKS at one full core past 600 s, never finished, process killed. `edge_list {component, extreme:"+y"}` gave the face's outline in ~15 s. `face_list {component, near, withinMm:4}` on one imported STEP body ran 223 s and held the session; `face_list {component:"sub-1/part-1", extreme}` on an 18-body part `TIMEOUT` at 50 s, result lost, while picking the face inside `asm_mate_add {component, at}` worked at once.
3. `sw_status` ("never hangs") came back `TIMEOUT` at 15 s while a late completion was pending and kept the lock: the next call `BUSY ... 'sw_status' (running for 39 s)` (S60 (e)). Also twice at 15 s with SOLIDWORKS idle after a `vba_run`.
4. `model_review` on ~220 components hits the fixed 50 s limit, no timeout parameter; one run "completed (after the caller gave up)", result lost; a `view_screenshot` sent after a review had returned got `BUSY ... 'model_review' (running for 22 s)`. On an 18-body part over 20 s. After `asm_insert` it warned `needs_rebuild` until `doc_rebuild`; on a top assembly it kept `needs_rebuild` after two `doc_rebuild` and only a save cleared it. `doc_rebuild` reported `durationS` 0.29 where recentOps shows 50.74 s for the same call.
5. `vba_run`: two trivial reads (`GetUserPreferenceInteger`; a body's face count) took 10 and 30 minutes wall time, reported completed, no error; another started 18 min after it was sent while a 158-component assembly was open. Enum names compile but read empty: `SetUserPreferenceInteger` with them returned False, set nothing, reported completed, while the owner saw SOLIDWORKS "stuck in VBA". `Extension.SetUserPreferenceInteger(263,0,4)` returned True and changed nothing; `ModelDoc2.SetUserPreferenceIntegerValue(263,4)` and `(259,3)` set custom units with mass in kg. Missing: a mass unit on `doc_units_set`, so `vba_run` was needed on every new part.
6. `weldment_member`: the ISO square tube offers 20x20x2, 30x30x2.6, 40x40x4, 80x80x5; no tool writes a custom profile, so a common 40x40x2 tube cannot be a member. Fallback: extruded tube bodies (rectangle, `sketch_offset` inward, extrude), exact volumes; `model_cut_list` then refuses the multibody non-weldment part, so the fallback has no cut-list read. A sloped member: a parallelogram extruded at tube width, `feature_shell` of that one body with both end faces removed, a body mirror, exact. Missing also: `material_set` per body, body rename, hide planes and sketches.
7. `sketch_add`: a rectangle on a plane lying on body faces, or on an empty offset plane, took coincident relations to model edges or planes; an inner rectangle 2 inside an outer one snapped to its corners (moved 2.83, warned); a rectangle at X 1.5 snapped to the origin's axis (warned) and the base flange in the same batch came out under-defined. A slot gets no tangent relations (under-defined; one vertical and four tangents by hand). A sketch dimension from the origin has no sign: a square drawn on the + side and dimensioned 20 landed at +20 where -20 was meant; drawn far off on the side where it lands, then dimensioned, it held. A signed value or a side option would prevent it.
8. S198, met again in another form: `sheetmetal_edge_flange` on a pan's second pair of flanges (and on a plate on a 1.56 deg plane) gives `VERIFY_FAILED ... the model grew 0 mm along the sheet normal, expected about 20 mm` every time, though the flange is right (volume to 0.15 mm3 of the hand figure); without `keepOnFailure` the first try gave `ENTITY_STALE` three times on a valid edge. The box check misses a flange inside a box already filled. On two adjacent edges in one call: a rebuild warning and 6 geometry faults in `model_review`; one edge per call built clean. In one later session the second flange passed with no false failure.
9. Not said by the tool (S151): an edge flange's length is measured from the inner face (20 gives 21.2 deep on 1.2 sheet); a 45 deg flange with `material_inside` lays its outer face through the plate's inner edge, 1.5 lower than expected; two collinear lines in a base-flange sketch merge into one body edge, and a flange picked on either runs the whole length. `sheetmetal_base_flange` takes a closed sketch only: a folded profile is a plate plus edge flanges. A sheet-metal cut reaching into a bend broke the flat pattern (`swSketchErrorExtRefFail`) after `model_review` had passed.
10. `sheetmetal_flatten`: refuses a document opened read-only (`NOT_OWNED`), so a read-only check opens each part editable and closes it with discard, two more calls a part. On a tilted plate it warns "smallest extent 8.5 mm, not the sheet thickness", returns `thicknessMm` 8.50 beside `sheet.thicknessMm` 1.2, and takes `flatSizeMm` from the axis-aligned box (268.202, the blank 268.27).
11. S190 / S208 / S210, met again: unfiltered `asm_interference` in a top assembly does not list pairs between two parts of one subassembly (two 0.593 mm3 overlaps and a 9-pair set seen only in the subassembly), with no note. Filtered with nested names (`components:["sub-1/part-1"]`) it reported "0 of 25 involve" them though the unfiltered run listed pairs with them. On a subassembly loaded only as a component: `NOT_SUPPORTED: SOLIDWORKS returned no interference detection manager for this assembly`, while the top-level result says to run it in the subassembly's own document (S210 (c)). With `includeCoincident`, the touching pairs of one opened door's handle were listed and none for its mirror twin or a lid's handle placed the same way. The same pair once as overlap and once as 0 mm3 contact (different regions), easy to misread. S209: an assembly opened needing a rebuild gave the same figures after a forced rebuild here, but forcing it needs an editable open and a discard on close. Once under 50 s, once 248 s on the same assembly.
12. Read-only opens: an assembly opened `readOnly` comes back `dirty:true` from `doc_open` and stays dirty after reads only; `doc_open {readOnly:true}` of subassemblies a top assembly had loaded gave one "owned, readOnly was not applied" and two foreign (S138's family). After the top assembly closed, the foreign ones stayed open and dirty and `doc_close {discard:true}` refused them (`NOT_OWNED: ... is the user's document; the server doesn't close it`): 12 documents left, SOLIDWORKS ended to clear them. `doc_close` of a part an open assembly loads: `VERIFY_FAILED` "still open after CloseDoc" with a dialog hint, no dialog shown; it should say the assembly holds it. `doc_close` refused `DIRTY` on an assembly saved and then only reviewed and screenshotted; a part flattened and folded back is dirty too. `doc_open` left a foreign subassembly dirty with nothing done to it.
13. Warning "modified outside this server since its last change (by the user?)" on `config_activate`, `doc_rebuild` and `asm_insert` where only this server's own inserts, suppressions or an interference run had touched the document (entry 2026-12-13 (3) point 5's family).
14. S192, met again: `appearance_set` refuses an assembly (`WRONG_DOC_TYPE`), so a vendor's part cannot be coloured on its component; it sets colour and transparency only, no finish (satin, brushed), no emissive, no library appearance. Called without a transparency it keeps the material's (0.65 on an acrylic part), so an opaque colour came in see-through and needed a second call; the result says so. No tool reads an appearance: a check read colours from the `previous` field of `appearance_set` called with the expected colour, which dirties the part, 40 to 48 s a call.
15. Missing: no tool saves or lists a named view (one `vba_run` of `NameView` per view, seconds each; a check could not verify them). `asm_insert` takes a rotation as axis and angle only: a component turned twice needed the composed rotation worked by hand; a matrix input would save it.
16. S65 (s), met again: `equation_set` on a global writes every configuration and reports ok with no warning (two other configurations overwritten). Workaround: `vba_run` `SetEquationAndConfigurationOption(0, ..., 1, Empty)` per configuration.
17. Mates: a distance mate without `flip` twice landed on the far side; a delete and a re-add with `flip`; a `keepSide` option would save the round. `asm_mate_add` symmetric refuses two faces of one component (worked around by a distance mate from one end face). `asm_mate_add` in a 3-component assembly with an imported vendor body loaded: 23 to 25 s per plane-to-plane mate. `asm_mate_list` gives face ids with no position, each needing a `model_measure` against a plane; `model_measure` of one face returns only area and perimeter. `asm_component_list`'s `mates` count leaves out mates that name a nested child (0 where four mates hold a subassembly's parts; 2 where 3 hold it). `face_list {component:<subassembly>}` returned 0 faces with no warning; it needs the nested part's name.
18. Held, worth keeping: `feature_delete {dryRun}` confirms a mate's name cheaply when `asm_mate_list` is too slow; face ids from `face_list` resolved in `asm_mate_add` after a `feature_delete` of other components; a subassembly built in the top assembly's own frame and mated by its three planes to an in-place part's planes needed no face picks and held when reads were too slow; `doc_open` lists configurations only when there are several, which saved a `config_list` per part (the description could say so); four `feature_rename` sent at once all succeeded (S177's rule kept otherwise); `ref_plane three_points` leaves its 3D sketch in the tree, which `model_review` then lists as under-defined.

Sorted into S177 (2), a line in (c); S180 (4), met again; S214 (5), part (d); S65 (5, 6, 7, 15), parts (aa) and (bb) new, (f), (l) and (u) met again; S105 (6), met again; S80 (7), met again; S246 (7), new; S247 (8), new; S198 (8), met again; S151 (9), part (e); S179 (9), part (f); S248 (10), new; S250 (10), new; S210 (11), part (e), (a) and (c) met again; S209 (11), a line; S251 (12), new; S230 (12), met again; S137 (12), met again; S138 (12), met again; S81 (13), met again; S192 (14), met again; S245 (15), new; S252 (16), new; S191 (17), met again; S254 (17), new; S255 (17), new; S220 (17), met again. Before its fix: S238 (1, 3). Nothing to file (18): held.

**2026-12-15: an unattended CAD run stopped before its first call**

Build `0.1.0-sw2023-20261214-135811+3f7a705`.

1. S189, met again: SOLIDWORKS 2023 started by the user from the shell (parent `sihost`, no `-Embedding`), one assembly open in a visible, responding main window, not elevated and neither was the client; 55 minutes after its start `sw_status` (twice) and `sw_connect` gave `NOT_CONNECTED` "it may still be starting, or it runs with different privileges", `dialog_list` no dialog, `uiBlocked` false. The text sent the session to wait, which could never help; the run stopped as blocked instead of ending a process it had not started, which might hold unsaved edits. The message should say the process is not in the running object table and that the user has to save, close and restart it.

Sorted into S189 (1), met again.

**2026-12-15: a read-only check of a large assembly (about 220 components)**

Build `0.1.0-sw2023-20261214-135811+3f7a705`.

1. S60, met again: twice `NOT_CONNECTED` "held by another server process" while SOLIDWORKS responded and showed no dialog, a second server process (another session's, idle) listed in `otherServerPids`; once after a series of reads, once after about 40 s idle following three screenshots. `sw_connect` never brought the connection back; the first time SOLIDWORKS had to be ended and launched again. Earlier the same day one step of the same work lost COM the same way with another session's server attached.
2. `asm_component_list {allLevels:true, limit:300}` ran past the fixed 50 s limit (no timeout parameter); SOLIDWORKS finished at 68 s and the result was lost. Pages of 12 to 30 components took 20 to 34 s each. `sw_status` itself overran its 15 s limit several times with the assembly loaded (S149).
3. `config_activate` is refused on a document opened read-only (`NOT_OWNED`); reading the other configuration took a close and a reopen with `configuration`, which reloads the whole assembly. A configuration switch that saves nothing could be allowed on a read-only document.
4. `asm_interference` from a top assembly skips pairs inside one subassembly (it warns), and named on that subassembly while it is loaded only as a reference it returns `NOT_SUPPORTED: no interference detection manager`: pairs inside a subassembly cannot be checked without opening it on its own.
5. `asm_interference` counts hidden components (here 67 pairs, all against components hidden by the user on purpose) and has no option to leave them out (bears on S194, which is a body hidden in its part).
6. A read-only document read back `dirty:true` after `asm_interference` and `model_measure`, and `doc_close` reported "unsaved changes discarded": read tools mark the document dirty, which makes a reader doubt it changed something.
7. `model_measure` refuses a body in an assembly ("A body is measured in a part") and has no component-to-component minimum distance, so a near-contact check needs a guessed face point (bears on S153 (b)).
8. S60, again later the same session: after the other server process holding COM was ended, the remaining server's `sw_connect` still could not attach to the running SOLIDWORKS ("can't be reached over COM", no call in progress); only ending SOLIDWORKS and `sw_connect {launch:true}` helped.
9. `dimension_set` with three dimensions of one rectangle sketch (width, height, offset from the origin) hung: `TIMEOUT` at 120 s, SOLIDWORKS "not responding" with idle CPU over about 3 min, `dialog_list` empty; a kill was the only way out. After the relaunch the same values, one per call, took about 2 s each; the same three-value call had held on three sibling parts just before.
10. `sw_status`'s `runningOperation` read 121, 124, 130 and 142 s across several minutes of real time: the counter seems to advance only when polled.
11. Wasteful: moving a fixed component takes three calls (`asm_component_set {fixed:false}`, `asm_component_move`, `asm_component_set {fixed:true}`), 21 calls for 7 components; a `keepFixed` option on the move would make it one.
12. S60, again: `NOT_CONNECTED` ("can't be reached over COM") on a SOLIDWORKS this same server had launched 10 min earlier, after 8 good calls, SOLIDWORKS responding and no other server process attached; only a kill and `sw_connect {launch:true}` helped. So the loss is not only another server's doing.
13. `feature_delete {deleteChildren, deleteAbsorbed}` on a sheet-metal part's Sheet-Metal feature, base-flange plane and Flat-Pattern returned `VERIFY_FAILED` "'?' still exist" on 4 of 4 parts, though every named feature was gone; the '?' names nothing. The edge flanges' profile sketches stayed and needed a second call.
14. `sketch_add`: a rectangle drawn 1.5 off a sketch axis snapped onto the axis (warned); a dimension from the origin to the snapped line then failed (`FEATURE_FAILED`, no dimension made). Dimensioning the far side from the origin placed it.
15. Point 5 met again: 36 of 121 interference pairs were hidden components, filtered by hand from a 40 000-character result.
16. `sheetmetal_edge_flange`: its profile sketches carry no relations, so a base flange made wider per configuration (`config_table`) left the flanges on the edges across that width at their old length; rebuild clean, reported `ok`, the volume 73 514.7 against about 92 242 expected. Workaround: a dimension on each flange sketch's end, set per configuration.
17. `sheetmetal_edge_flange {lengthMm: 23.8}` gave a flange 25 from the base's outer face (23.8 from its inner): the result does not say which face the length runs from.
18. `doc_open` of a large assembly returned it dirty at once (needs rebuild); closed with discard to leave it unchanged on disk. With points 5, 6 and 15: a read-only check cannot tell its own reads from a change.

Sorted into S109 (1, 8, 12), met again; S250 (3), new; S210 (4), (c) met again; S194 (5, 15), met again; S251 (6, 18), new; S197 (7), met again; S256 (9), new; S236 (10), a line; S224 (11), part (b); S215 (13), met again; S80 (14), met again; S249 (16), new; S151 (17), part (e). Before its fix: S238 (2).

**2026-12-15: a second read-only check of the same large assembly and its sheet-metal parts**

Build `0.1.0-sw2023-20261214-135811+3f7a705`.

1. `sheetmetal_flatten` is refused on a part opened read-only (`NOT_OWNED`), like `config_activate` in the entry above (point 3): a flatten check of 11 parts needed each opened editable and closed discarding. A flatten undone before the call returns could be allowed on a read-only document.
2. No tool reads a part's or a component's colour or appearance (`appearance_set` only writes), so a colour check was done from screenshots, where the lighting turns a light finish mid-grey in an orthographic view (bears on S192's `appearance_list`).
3. `model_measure` refuses a component as an entity ("needs face or edge ... or body"); a gap between two components needs a face pick first (the entry above, point 7; S153 (b)).
4. The entry above's point 6, met again: a read-only assembly read back `dirty:true` after interference, screenshots and edge lists only.
5. With the same assembly open, calls took about 20 to 60 s, against 150 to 380 s the day before on the same model: the load time differs widely between sessions for no reason the caller can see.
6. Building two sheet-metal parts into the same assembly afterwards: `asm_interference` with several names in `components` reports only pairs among them, not every pair involving each; checking each part against the rest took one call per component, each re-running the whole detection. A "pairs involving" mode would make it one call.
7. `config_activate` on an assembly warned "modified outside this server since its last change (by the user?)" right after the server's own `asm_insert` and moves, with nothing else touching it: the warning looks false there.
8. The entry above's point 18, met again: `doc_open` of the large assembly reports it dirty at once (a missing toolbox reference, a pending rebuild), so "save only if it changed" cannot be read from the dirty flag.
9. `sheetmetal_edge_flange` on three adjacent edges of a base, corners at 105 and 90 deg, returned `ok` with rebuild warning 51 (swSketchErrorExtRefFail); the body had 6 FaceFaceInconsistency faults that only `model_check` found. `sheetmetal_miter_flange` on the same chain was clean. A flange call that leaves a faulty body should not report `ok`.
10. A square-ended flange on a sloped edge dips t x sin(slope) under the base's lower edge (0.31 at 1.2 and 15 deg), with no warning.
11. `ref_plane {three_points}` puts the points in a 3D sketch left undefined, and the plane follows the input rounding (0.003 off). An angle plane through a dimensioned sketch line gave the exact plane.
12. `feature_extrude {merge:true}` for a head on a separate stem also merged the plate the stem stood on; it reported `bodyCountDelta: -1` with no warning.
13. `asm_interference` with a nested name in `components` ("sub-1/part-1") reports "0 of N involve" and warns that pairs inside a subassembly are skipped; it does not say whether pairs between that nested part and other top-level components were matched.
14. Point 7 met again: `config_activate` and `doc_save` warned "modified outside this server" on documents only this server had changed.
15. Point 3 met again: `model_measure` has no component-to-component or body-to-body minimum distance in an assembly; a gap took faces picked by point, whose part coordinates are unknown for nested parts.
16. `sketch_constrain` with an angular dimension of 45 deg and `textAt` in the supplementary angle drove the line to the mirror side (a 135 deg reading); its checks said so. `dimension_set` to 135 fixed it.
17. No tool applies a decal (an image on a face); `appearance_set` sets a colour only (bears on S192).

Sorted into S250 (1), new; S192 (2, 17), met again; S197 (3, 15), met again; S251 (4, 8), new; S208 (6), met again; S81 (7, 14), met again; S198 (9), met again; S151 (10), part (e); S225 (12), met again; S210 (13), part (e). Held: S42 (16), closed. Before its fix: S238 (5). Not filed (11): SOLIDWORKS' own plane through three points.

**2026-12-16: library finishes on about 30 sheet-metal parts by macro, a configuration's doors re-placed, and a read-only check of an assembly of about 240 components**

Build `0.1.0-sw2023-20261214-135811+3f7a705`. Points from two building steps' subagents and one read-only check.

1. S192, met again, with the way that worked: a library appearance (p2m) applied in `vba_run` took, but its colour set on the appearance (`PrimaryColor`) was not kept, before or after the appearance was added: it read back as the p2m's own colour. The part's `MaterialPropertyValues` setter, set after the p2m, recolours it and keeps the finish; on a body, `MaterialPropertyValues2` replaces the p2m with a plain colour. `appearance_set` on a part that already has a library appearance keeps it and changes only its colour, the one tool path to a coloured finish, worth saying in its description. An `appearance_apply {p2m, colour}` would replace the macro.
2. `vba_run`: `GetDisplayStateSetting` raised -2147417848 (RPC disconnected). A macro that opened, saved and closed several parts crashed SOLIDWORKS on the third part; it held once the macro cleared its references to each document before closing it. A macro that closed the server's current target document ended `ENTITY_STALE` and lost all its echo lines, though its work completed.
3. S149, met again: with the large assembly open, `model_review`, `doc_list` and `sw_status` took about 50 s and hit their fixed 50 s / 15 s limits, results lost, overlapping calls `BUSY`; `vba_run`'s own timeout got through. After a save, `model_review` answered at once.
4. No tool reads a part's appearance (p2m, colour) or lists or selects an assembly's named views: a check without VBA could verify neither, and a screenshot from a named view fell back to the standard views at the same framing (S192's `appearance_list`; the 2026-12-15 entry's point 15).
5. `config_activate` refuses a document opened read-only (`NOT_OWNED`): reading a second configuration of a large assembly cost a close and a reopen with `configuration`, minutes each (S187; the 2026-12-15 check's point 3, met again).
6. `doc_close` of an assembly opened read-only and only read returns `dirty:true`, `discardedChanges:true`, "its unsaved changes were discarded"; its open had said "needs a rebuild", the likely change. Reads as an edit lost (S180's family).
7. `model_review` on the top assembly returned 0 errors and 0 warnings while `doc_open` had reported a referenced toolbox part missing inside a subassembly: the review does not name a missing reference. Possibly a result `ok` that was wrong.
8. `asm_component_list`'s mate count on a subassembly component counts only mates that name it, not those made to its children: 2 where `asm_mate_list` lists 3, 0 on a subassembly whose parts are mated. A check took it for a figure wrong in a document. No open item found; the nearest S180.
9. Wasteful: `asm_interference` with `components` on a top assembly runs the whole detection and filters after, at the same cost; one unfiltered run with `includeCoincident` gave every pair in one call. `asm_component_move` refuses a fixed component: three calls per re-placement (the 2026-12-15 check's point 11, met again).
10. S60, met again in this form: another session's server process attached at the start (`otherServerPids`) and left running through two building steps and a check; COM was not lost this time.

Sorted into S192 (1, 4), met again; S214 (2), part (d); S230 (2), met again; S245 (4), new; S250 (5), new; S251 (6), new; S257 (7), new; S255 (8), new; S208 (9), met again; S224 (9), part (b). Before its fix: S238 (3). Not filed (10): another server attached, the connection not lost.

**2026-12-16: a probe of sketch text and DXF import for embossed legends and a traced wordmark**

Build `0.1.0-sw2023-20261214-135811+3f7a705`. Points from one probing step's subagent.

1. S65 (b), met again: `sketch_add {kind:"text", text, at, heightMm, font}` held and extruded 0.1, but it has no alignment (centre) option, and neither its result nor `sketch_info` gives the text's size. The width was read only by extruding with `merge:false` and `body_list`, one body per letter: a feature and a read for one figure. A text box in `sketch_add`'s result would replace both.
2. `sketch_import {path, on, units:"mm"}` of a traced DXF (530 lines, 33 closed loops) held, and `feature_extrude {depthMm:0.2, direction:"reverse", merge:false}` matched the traced area; the extrude took 56.6 s on an otherwise empty part. Worth a line in the description: a caller's timeout for an imported outline needs that margin.
3. No tool adds a light (point light, spot) to a part or assembly, and `appearance_set` takes a colour only: no p2m, no illumination (luminous) setting. A lit diffuser for a render needs `vba_run` (S192's family).

Sorted into S65 (1), part (cc); S99 (2), part (c); S258 (3), new; S192 (3), met again.

**2026-12-16: a sheet-metal console, modelled controls, sloped sheets, finishes, scene lights and a caster, with three read-only checks of an assembly of about 240 components**

Build `0.1.0-sw2023-20261214-135811+3f7a705`. Points from ten building subagents and three read-only checks. SOLIDWORKS ran 5 h without a restart.

1. `sheetmetal_flatten` on a flat sheet lying on a tilted plane reported `ok` with wrong sizes: `flatSizeMm` 586.99 x 142.92 and `thicknessMm` 48.2 for a 1.2 sheet of 586.99 x 150.11. They are read from the axis-aligned box; a check line hints the flat may lie skew. Met twice. Wanted: measured in the sheet's own plane.
2. `sheetmetal_bend` refused two right folds: a second bend back toward the first leg ("reaches 0.310938 mm farther off the face, expected about 285.261678") and a 105 deg fold inward at the sheet's end ("reaches -2.623227 ... expected about 11.252815"). The reach seems read from the whole part's box, which the first leg already fills. `keepOnFailure:true` kept folds right to 0.001. Its "Rollback incomplete: 1 new feature(s) remain" was wrong too: `feature_list` showed none. The fold's direction is not said, and the failure's hint names "the other fixed side", not `flip`, which was the fix. The bend line's sketch is left under-defined along the sheet.
3. `asm_replace` with `reattachMates` at its default, the new part on the same origin with the same holes: all 12 mates came back in error 51, and a forced rebuild did not repair them. Workaround: `feature_delete` on the mates, 12 `asm_mate_add` (bears on S224).
4. `feature_fillet` on edges of several bodies rounded one body only and reported success, `error 13 (swFeatureErrorFilletNoEdge)` among its warnings and a third of the volume; `feature_chamfer` in the same case was refused and rolled back. One feature per body holds. `feature_fillet` also warns "0 mm wide ... the round reaching 6 mm into it" on every rim of a plain disc, wrongly.
5. S225, met again: `feature_extrude` with merge on joined every body in a chain of touching ones; `bodyCountDelta -2` was the only sign.
6. S105, met again: no tool hides a sketch or a reference plane. One sketch left shown drew a line through every parent up to the top assembly; it took a `vba_run` `BlankSketch`. `model_review` does not name a sketch left shown.
7. Missing: a tool that lists, adds or sets a light of the scene. By `vba_run`: `AddLightSource` type 2, `SetLightSourcePropertyValuesVB`, `SetLightEnabledInRender`; the light is a feature, so `SetSuppression2` on it and its intensity both act on the active configuration alone, and held after a reopen. No API call for its PhotoView brightness was found.
8. S192, met again: no read of a part's, body's or face's appearance (p2m, colour, luminous intensity); `material_set` takes a part, not a body. `appearance_set` on a part or a face that carries a library p2m keeps the p2m and changes its colour (held on parts and faces), but takes one target a call: 42 calls for 38 bodies, 6 for a tyre. A list of targets would do.
9. `asm_interference {includeCoincident}` right after a component was floated, moved and fixed listed no contact for it (0 of 190) where it touches; after `doc_rebuild` 2 each (bears on S209). One sheet standing 0.00002 off its neighbour was left out where its three sisters were listed.
10. `asm_interference` costs: one component named still computes every pair (57 s); its `listed`, `overlapping` and `touching` then give the whole assembly's totals beside the filtered `count`; a multibody part is listed once per body (26 rows for one pair); no summary or exclude, so 140 pairs were read to learn that 8 matter (S208's family).
11. `asm_component_list` has no filter by name or box: 67 to 90 rows read for one part's box, in several steps. With `allLevels:true, limit:260` it hit its 50 s limit, ran on to 94.5 s, and the result was lost; `sw_status` then timed out at 15 s inside its own answer. It gives no box for a suppressed component.
12. `view_screenshot` has no zoom to a component or a box and no free angle: small details were cropped from a whole-model picture, or a scratch assembly was made. After a reopen and a `config_activate` it drew one sheet-metal face with a triangle missing, the same in four pictures; opening straight in that configuration drew it whole.
13. The false warning "modified outside this server since its last change (by the user?)" from `config_activate`, `doc_rebuild` and `doc_save`, in eight of the thirteen jobs, after this server's own changes or reads only.
14. `feature_delete {deleteAbsorbed}` left an absorbed sketch its dry run had listed, twice (S215, met again; it warned).
15. `sketch_add`: a rectangle's corner snapped onto a line of another, unused sketch, and centre rectangles in a row snapped to other widths (30 to 34.667) or to a model edge; the relations had to be deleted before dimensioning. A construction centre `rectangle` sent with four circles on its corners failed `VERIFY_FAILED` "4 lines created". A level line gets no horizontal relation.
16. `sketch_import` has no offset or placement, so a script moved the DXF first. An extrude of a 359-line imported sketch on a 50-body part passed the 50 s limit (TIMEOUT) and completed; the next call was BUSY.
17. `feature_split_line` on a sheet-metal part held, side faces included, but reported `alsoCreated: Sheet-Metal5`, which `feature_list` does not show, and renamed the body.
18. `dimension_set` refuses a negative value, so an edge cannot cross the origin; `ref_plane {edit, flip}` refuses `kind` though `kind` heads its description; `asm_component_move` refuses a fixed component, three calls a part (both reported before).
19. `doc_rebuild {force}` on an assembly marks every part under it dirty, foreign ones too (37 documents once); the save did not write them. `doc_close` of the large assembly lists 100 to 130 closed documents each time. `vba_run` that adds a render material leaves the document's dirty flag false.
20. `model_info` gives a mass with no material set (density 1000) and no warning beside it.
21. Held: text in one `sketch_add` with several words, each its own `at`; text on an arc as glyph outlines in a DXF, imported and extruded; a finish on split faces through save and reopen. Calls sent behind a 20 s one in the same message came back BUSY in nearly every job.

Sorted into S248 (1), new; S247 (2), new; S259 (3), new; S260 (4), new; S225 (5), met again; S105 (6), met again; S258 (7), new; S192 (8), met again; S209 (9), met again; S208 (10), met again; S149 (11), part (c); S245 (12), new; S81 (13), met again; S215 (14), met again; S80 (15), met again; S99 (16), part (c); S64 (17, 18), parts (w) and (x); S246 (18), new; S224 (18), part (b); S187 (19), met again; S214 (19), part (d); S261 (20), new; S177 (21), met again. Nothing to file (21): held.

**2026-12-16: a vinyl lettering part scaled and a second one made from a font, then PhotoView renders of a large assembly in two configurations, by `vba_run`**

Build `0.1.0-sw2023-20261214-135811+3f7a705`.

1. `vba_run` `EditSketch` (after `SelectByID2` of the sketch, `True`, and after `ActivateDoc3`) on an imported-outline sketch of a part open as a component of a large assembly left no active sketch, three tries, no error; the sketch could not be scaled. Workaround: `FeatureManager.InsertScale(2, True, 1.4, 1.4, 1.4)` about a coordinate system, which returned Nothing with the coordinate system alone selected and worked with every body selected too (marks 0 and 0). Bears on S99 (an imported sketch not edited).
2. `ref_coordsys` at a point made a `3DSketch1` beside it (`alsoCreated`), reported; the sketch stays shown (S105).
3. Sketch text by `vba_run` `InsertSketchText` with `SetTextFormat` (a TrueType font, bold, 30): the sketch held one text segment, `GetSketchContours` and `GetSketchRegions` empty, and `feature_extrude` on it failed `FEATURE_FAILED` with a hint about open profiles; `FeatureExtrusion2/3` by VBA returned Nothing too. `SetTextFormat` outside the sketch's edit returns False. Workaround: the glyph outlines written to a DXF of lines (matplotlib `TextPath`), `sketch_import`, `feature_extrude`: 13 bodies, held. `sketch_add`'s own text was not tried.
4. Missing: a render tool (DESIGN.md's `view_render`). By `vba_run`: `GetRayTraceRenderer(1)`, `RayTraceRendererOptions` (`ImageWidth`, `ImageHeight`, `FinalRenderQuality`, `ImageFormat` 8 PNG, `Gamma`), `DisplayPreviewWindow`, `RenderToFile(path, 0, 0)`, `CloseRayTraceRender`. 1920 x 1280 at Better took 166 to 342 s on an assembly of 243 components, so every render call outlived 120 s and went to the background; one shot a call kept it under the 600 s limit.
5. `RenderToFile` of an orthographic view raised SOLIDWORKS' "Use Perspective Views in Renderings" dialog (`DIALOG_BLOCKING`); "Continue without Camera or Perspective" let it go on, and the file, reported True, showed a close-up of two feet in place of the zoomed-to-fit front view. Workaround: `ModelView.AddPerspective` before every render (`HasPerspective` to check).
6. Lights by `vba_run`: `IModelDocExtension.Set/GetLightEnabledInRender` and `SetKeepLightInRenderScene` take the light's index, not its name (a name: error 13, type mismatch). `GetLightSourcePropertyValuesVB` does not exist (438); `LightSourcePropertyValues(i)` reads and writes an array: [1] diffuse, [2..4] colour 0..1, [5..7] a directional light's direction or a spot's position (m), [8..10] a spot's direction, [11] its cone (deg), [15] ambient, [16] specular. `GetDirectionLightProperties` with the light's feature name returns False. `GetLightSourceName` gives `UnNamed` for every scene light, and `SetLightSourcePropertyValuesVB("UnNamed", 0, ...)` returned True and changed the first of them, unasked. `AddLightSource` (type 2) added one light; a second, under any id, returned False. A spot light added for the render changed nothing visible in PhotoView (its PhotoView power has no API); the scene's own directional lights turned on in PhotoView did. `IConfiguration.GetScene` works (`IModelDocExtension.GetScene` does not); its `EnvironmentRotation` set read back 0 and changed nothing.
7. Every call with that assembly open took about 34 s (a `vba_run` of three `Echo` lines, `feature_delete`, `view_screenshot`, `body_list`), `sketch_import` 54 s and `feature_extrude` past its 50 s limit (it completed); `sw_status` answered with a 15 s TIMEOUT note and its data. Bears on S149.
8. `view_screenshot` cannot show the framing a render will take: an exported JPG of the current view (`Extension.SaveAs3`) served to check each named view before its render.

Sorted into S99 (1), (b) met again; S105 (2), met again; S258 (4, 5, 6, 8), new. Before its fix: S238 (7). Not filed (3): `vba_run`'s own text, `sketch_add`'s not tried.

**2026-12-16: a turned and drilled tube with a welded disc, a hub and a shaft, sheet-metal stands, a motor plate and a guard, mated in a subassembly; reads of a large assembly, all through subagents**

Build `0.1.0-sw2023-20261214-135811+3f7a705`.

1. On an assembly of about 100 components (a vendor STEP set inside), every read ran past the fixed 50 s limit and its result was lost though it completed: `asm_component_list` 331 s, `asm_mate_list` 211 s, `face_list {component, surface}` on one part 217 s, `doc_close` of a read-only document over 175 s. No read tool takes a `timeoutS`; only `SWMCP_TIMEOUT_S` sets it, so the probe got nothing back. Bears on S177 (c).
2. `sw_status`, said never to hang, ran 277 s with that assembly open; two later calls came back BUSY (S177).
3. Right after `sw_connect {launch:true}`, `sw_status` listed a dialog with an empty title, text "Title / Description / Button1" and no buttons; nothing was blocked.
4. S191, met again: `asm_mate_add` distance from the assembly's own Right or Top plane, `alignment: aligned`, no `flip`, put the part on the negative side where it stood on the positive (b's normal [-1,0,0] and [0,-1,0]); the Front plane's came out right. The warning caught it; each cost a `feature_delete` and a second mate. Twice more the same, plane to plane, in the next job.
5. `sketch_add` `slot` makes 4 segments with no relations: each slot needed 6 relations (2 vertical, 4 tangent) before any dimension.
6. `feature_thread_cosmetic` refuses a radial hole's outer rim on a cylinder (a bspline edge), rightly; the rim at a flat face worked. The hint could suggest the hole's other end.
7. `sheetmetal_edge_flange` returns `VERIFY_FAILED` "the model grew 0 mm" whenever the new flange lies inside the part's existing box; each was right, so every such call needed `keepOnFailure` and a volume read. It failed `ENTITY_STALE` three times on the free edge of the previous edge flange, by `at` and by a fresh id; it took after a flange on another edge.
8. The edge flanges' profile sketches are under-defined and not tied to their edge: changing the base's width fails them (error 51), and a height change or a shorter edge leaves the flange at its old length, so such a part cannot take a second set of sizes. Four pan flanges in one call gave warning 51 and six geometry faults; two calls of two flanges came out clean (S198, met again).
9. `doc_rebuild {force}` on the subassembly listed read-only parts from other folders as dirty with access `owned`, so a save-all would have written them (S187, S148 (b)).

Sorted into S240 (3), met again; S191 (4), met again; S65 (5), (f) met again; S64 (6), part (x); S247 (7), new; S249 (8), new; S198 (8), met again; S187 (9), met again. Before its fix: S238 (1, 2).

**2026-12-16: a read-only check of a finished drum subassembly against its spec (parts read, sheet parts flattened on renamed copies, interference and review on the assembly), by a subagent**

Build `0.1.0-sw2023-20261214-135811+3f7a705`.

1. `sheetmetal_flatten` on a sheet part whose flat pattern lies tilted to the part's axes returned only the tilted bounding box, with a "thickness" of 125 or 16, and no blank size; three parts could not be read for their blank. Missing: the flat's own size (its outline's extent in the flat's plane, the gauge as thickness).
2. S149, met again: a fresh `sw_status` that answered carried a stale `TIMEOUT` note from an earlier call.
3. S177, met again: four reads sent in one message came back BUSY and were dropped (the caller's error, but no result said which ran).
4. The documents to check were already open as the user's (foreign, read-only): `sheetmetal_flatten` refuses them and `doc_close` will not close them, so each sheet part was copied on disk under a new name, opened, flattened and closed discarding. Held, at one copy per part.

Sorted into S248 (1), new; S149 (2), met again; S177 (3), met again; S250 (4), new.

**2026-12-16: fixes to sheet-metal parts and a machined part after a design check (holes moved off bends, a notch recut, a bolt pattern moved), a bearing envelope replaced by a copy in another material, by a subagent**

Build `0.1.0-sw2023-20261214-135811+3f7a705`.

1. S198, met again: `sheetmetal_edge_flange` reported `VERIFY_FAILED` "grew 0 mm" for a flange inside the part's existing box; the flange was right.
2. Redrawing a base flange's sketch segments (deleted and drawn again) broke the edge flanges and Hole Wizard holes on those edges (error 51). No tool re-points an edge flange to a new edge, so each was deleted and made again. Missing: moving a sketch segment in place (keeping its id), or re-pointing a feature's edge.
3. `doc_close` on a part held by an open assembly returned `VERIFY_FAILED` with a dialog hint, not naming the assembly's reference as the cause.
4. `face_list` with `near` on an assembly of 48 components took 87 s, past the 50 s limit (S177 (c)).
5. S177, met again: two reads sent together came back BUSY (the caller's error).
6. Held: `asm_replace` with a copy of the old part under a new name kept all 60 mates, none in error.

Sorted into S247 (1), new; S249 (2), new; S137 (3), met again; S177 (5), met again. Before its fix: S238 (4). Nothing to file (6): held.

**2026-12-16: a second read-only check of the same subassembly after its fixes, by a subagent**

Build `0.1.0-sw2023-20261214-135811+3f7a705`.

1. After `asm_interference` and `view_screenshot` (one with a section) on two assemblies adopted by an earlier step, `sw_status` showed both `dirty: true` with no edit made; a later save would write them for nothing, and a cautious caller cannot tell a real edit from this.
2. `sheetmetal_flatten` on a part whose flat lies tilted again gave only the tilted box (as the first check's entry). S177, met again: two reads sent together came back BUSY.
3. (The fix step after it.) `model_measure` on an assembly of 48 components timed out at 50 s and its result was lost (S177 (c)).

Sorted into S251 (1), new; S248 (2), new; S177 (2), met again. Before its fix: S238 (3).

**2026-12-17: where a call's time goes with a large assembly open, measured with the released server core on a throwaway assembly of plain copied parts**

Build `0.1.0-sw2023-20261214-135811+3f7a705` (its `SolidWorksMcp.Core.dll`), on SOLIDWORKS 2023 SP3 started for the test.

1. S177 / S149 / S60 (e), a cause: the time goes in the server's own fixed cost per call, before the tool's work. Every call with a document binds first (`SwContext.Bind`), which lists the open documents and runs `DocumentRegistry.Prune`; for each tracked document that walks the open ones from the first and reads each one's path over COM until it meets its own, about N²/2 reads for N loaded documents. One `sw_status` or `doc_list` makes every loaded document a tracked one.
2. Each COM call costs far more than its own work: `RevisionNumber` or `GetPathName` took 1.2 to 1.9 ms with nothing open and 33 to 35 ms with an assembly of 60 or 120 parts open, SOLIDWORKS using CPU at every call and idle between. With `ISldWorks.CommandInProgress` true, 0.1 ms in both. The server never sets it. SOLIDWORKS' help gives the property for an out-of-process application about to make a sequence of calls.
3. The two multiply. With 121 documents tracked the empty read call (bind only) passed a 50 s limit (`TIMEOUT`); with `CommandInProgress` true 0.80 s. By the count of reads it would take about 250 s, which fits the 150 to 380 s of CPU per call in the entry of 2026-12-15.
4. `CommandInProgress` is a counter, not a switch: after three `true` it reads true until the third `false`, and a `true` left by a process that has ended stays. Earlier measurements of this entry read a left count as "SOLIDWORKS answers fast at times"; with the count at zero the slow price held every time.
5. The release of the COM objects a call made costs the same, after the caller has its answer: the call after one that made 515 of them waited 17 s, and one after a walk of about 2 200 was refused `BUSY` at 20 s with "another operation" in progress and nothing running in `sw_status`.

   Sorted into S238 (1 to 5). Bears on S177, S149 and S60 (e).

Sorted into S238 (1 to 5), its record.

**2026-12-17: center marks that stop in a long SOLIDWORKS session, met in the full live tests before a release and repeated on purpose**

The server core at `077f3f7` (build `0.1.0-20261217-164952`), on SOLIDWORKS 2023 SP3.

1. `drw_center_marks` added 0 marks on a plain through hole seen face-on, with its hint and no error, after 18 other drawing tests in one SOLIDWORKS session. Alone on a fresh SOLIDWORKS it passed 20 of 20.
2. Repeated on purpose: a fresh SOLIDWORKS, the same 19 drawing tests, then the same small drawing made and marked again and again. The 19 passed and so did the first 12 repeats; the last 8 all added 0. Once it starts it stays: a second call at once and a third after 2 s added 0 too, in every one. A restart of SOLIDWORKS cures it.
3. Not from S238: with `CommandInProgress` never set, the same sequence added 0 already at the 19th test and in both repeats run after it.
4. Other insertions went on in the same session: `drw_dimensions_auto`, notes, tables and balloons passed after the first failure. So the state can hold for center marks alone, unlike in `docs/solidworks-api-notes.md`, *Session state*, where model annotations stopped with them.
5. For a session that makes many drawings: when `drw_center_marks` adds 0 on a view that shows a hole face-on, restart SOLIDWORKS instead of calling it again.

Sorted into S262 (1 to 5), new.

**2026-12-17: scenario test of S238, calls timed in an assembly of 380 components**

Build `0.1.0-sw2023-20261217-164952+077f3f7`, on SOLIDWORKS 2023 SP3 started by `sw_connect {launch:true}`. A real machine assembly, 380 components through all levels, about 184 documents loaded, opened read-only; the edits on a copy of it opened beside it, never saved. Times are the calls' own, waiting left out.

1. S238, held. Reads: `prop_list` 0.17 s, `model_info` 0.22 s, `feature_list` 0.33 s, `model_measure` 0.6 s, `view_screenshot` 1.1 s, `asm_mate_list` 1.4 s, `model_mass` 1.5 s, `sw_status` 2.5 s, `face_list` on one component 2.7 s, `asm_component_list` through all levels 3.9 and 5.9 s, `face_list` with `near` 5.1 s, `asm_interference` for one component 11 s (336 pairs listed). On earlier builds `asm_component_list` took 331 s and `asm_mate_list` 211 s at about 100 components, `face_list` with `near` 87 s at 48.
2. S238, held, edits on the copy, run twice: `dimension_set` on a mate 2.1 and 3.1 s, `ref_plane` 1.0 and 1.2 s, `asm_insert` 1.8 and 4.2 s, `asm_mate_add` 6.4 and 7.1 s, `asm_component_move` 2.3 and 2.6 s, `asm_bom` 10 and 8.6 s, `doc_rebuild` 0.7 and 1.5 s.
3. S238, held: the call after a walk of every face of the assembly took 0.12 s. An outside reader saw `CommandInProgress` true during a call and false after it, also after a call its caller had given up on.
4. S238, held, on a part with the large assembly open: sketch, extrude, hole, chamfer and dimension calls 0.4 to 1.3 s each. What is left there: `doc_open` of a small part or a two-part assembly took 5.2 to 6.4 s (a STEP import 1.9 s); S238 names `OpenService` as left.
5. S177 (c), met again: `face_list {surface, radiusMm}` with no component, on the whole assembly, passed the 50 s limit twice (`TIMEOUT`), done at 99 and 102 s. With `component` or `near` it answers in 3 to 5 s.
6. S109, met again: the same whole-assembly `face_list`, the first time it was sent, failed at 39 s with `NOT_CONNECTED` "Lost the connection to SOLIDWORKS (it closed or crashed)". It had done neither: the same process ran on, `Responding: True`, its window titled with the open copy, no crash event, 2.0 GB private memory, 8 514 handles, 1.8 of 7.3 GB physical memory free, no `-Embedding` on its command line. It had left the running object table (an outside `GetActiveObject` failed `MK_E_UNAVAILABLE`), and `sw_status` said "it may still be starting" (S231). It was ended and started again; unsaved edits would have been lost. Before it came the edits of point 2. Sent again on a fresh SOLIDWORKS, once with no edits before it and once after the same edits, it kept the connection: one in three, cause not found. Builds before S238 met the same loss; whether the held flag changes how often is not known.
7. `drw_center_marks` on a view whose holes already had their marks (inserted with the view) added 10 more: `before` 10, `after` 20, reported `ok` with no warning. Expected: holes already marked skipped, or a warning.
8. The `TIMEOUT` text of the second whole-assembly `face_list` added "Dialogs seen: '': "Title / Description / Button1 / Button2" [buttons: ]", a window with no title and placeholder texts. The call completed with nothing answered, so it did not block; the text sends the caller after a dialog.
9. `doc_save {mode:"copy"}` of the assembly opened read-only, after reads only, warned that it "was modified outside this server since its last change (by the user?)". No one had edited it; it read `dirty: true` from its opening on, with one referenced file missing.
10. S177, met again: eight calls sent in one message, the seventh dropped `BUSY` behind `asm_interference` (the caller's error). S149 (b), met again: `sw_status` and `doc_list` about 60 000 characters each with this assembly open.
11. Regression, held: a tray part rebuilt to its reference volume, area and mass, a five-dimension change and back exact; a plate's chamfer; interference 0 in a hinge; a hand-made assembly's two mates and volume; an A3 drawing with two sections in place (1 and 3 hatched faces). A STEP export read back still gives 16 surface bodies (S5).

Sorted into S239 (7), new; S240 (8), new; S241 (4), new; S177 (5, 10), met again; S149 (10), met again; S109 (6), met again; S231 (6), met again; S81 (9), met again; S5 (11), met again. Held: S238 (1 to 4). Nothing to file (11): held.

**2026-12-17: reads on a large assembly opened read-only, then a restart before modelling**

Server build `bin\0.1.0-sw2023-20261217-164952+077f3f7`.

1. S149 (b), met again: `doc_list` then `sw_status`, as the start asks, with 111 documents loaded by one assembly: each result carried the full document list, about 20 000 characters each, read once. `sw_status` with no filter repeats `doc_list` whole.
2. Held: `face_list {component, normal|parallelTo|near}` and `edge_list {component, ofFace}` on a nested component of a read-only assembly of about 110 parts, each under 3 s; a face id from `face_list` used by the next call's `ofFace`. `body_list` on a part loaded under the assembly gave every body's box in one call. `doc_activate {allowEdit:true}` and `doc_save` on a part dirty before the session made the backup and saved. `sw_connect {launch:true}` after the old process was ended reported the old and new process ids.

Sorted into S149 (1), met again. Nothing to file (2): held.

**2026-12-17: two bought-part placeholders, five length configurations of a profile part, and a frame of 13 components mated by planes and faces**

Server build `bin\0.1.0-sw2023-20261217-164952+077f3f7`.

1. S191, met again: `asm_mate_add {type:"distance"}` between a component's plane and an assembly plane landed on the far side 4 times in 7 (two with the component inserted at the exact target transform, so the mate had only to hold it there), each warned and reported `ok`. Workaround each time: `feature_delete` the mate, `asm_component_move` back, the mate again with `flip:true`: 3 extra calls a time, 12 in all. The side the component is on before the call is not kept even at a distance already satisfied.
2. New: `asm_mate_add {type:"symmetric"}` of two components' planes about an assembly plane, the two planes facing opposite ways (anti-aligned normals), failed: `FEATURE_FAILED ... SOLIDWORKS created no symmetric mate ... (it reported an unknown error (status 0))`. The hint names only the entity forms. Workaround: a distance mate (with S191's flip) and two coincident mates to the first component. Proposed: say in the hint that a symmetric mate of planes wants their normals aligned, or try the other alignment.
3. New, a read reported as success that was wrong: `config_table` with no rows and no columns on a part with six configurations returned the active configuration's values right and every value of the other five as `0` (dimension columns of a profile, its length 150 or 497.45 in those configurations). Read by activating one (`config_activate`, then `equation_list`): 150. Proposed: read each configuration, or leave the inactive rows out with a warning.
4. S65, workaround held: no tool sets a global per configuration. One `vba_run` added five configurations (`AddConfiguration2`), set the global in each with `SetEquationAndConfigurationOption(0, ..., 1, Empty)`, rebuilt and echoed each volume; three earlier configurations read after it unchanged. All five volumes = length x the section's area to 0.001.
5. S81, met again, a variant: after that save, every `asm_insert` of the part in another configuration warned "'<part>' has unsaved changes: the assembly shows them, but its file doesn't have them"; `doc_list` showed the part dirty from the inserts alone. A save of the part and the assembly cleared it.
6. Usage, not a fault: in parallel calls a `sketch_constrain {fix}` failed (`ENTITY_NOT_FOUND ... 'Line19'`, the segment names were not the ones guessed) while the `feature_extrude` sent in the same batch ran on the under-defined sketch, two rectangles snapped 0.6 by a `midpoint` to a model edge (`sketch_add` warned). The volume (-775.2 against -912 figured) showed it. Fixed by `sketch_edit` and a `fix` of the 20 segments by their real names.
7. Held: `asm_insert` with `rotation` placed every component at the transform asked, box read back; `asm_mate_add` coincident of a component's plane or face picked by `at` in its own part frame onto another component's face, 22 times, none wrong; `appearance_set` on one face of a black part (a diffuser) by `at`; `asm_interference` 0 on 13 components.
8. New, a fault: on a part open in its own window and loaded under an open assembly that uses four of its configurations, one `vba_run` added a configuration, set a global in it and read its volume (right), then `ShowConfiguration2` to another configuration and `ForceRebuild3` raised `VBA_ERROR: 61704: Internal application error`. After it, `sw_status` listed the part with `units: "-1"`; `equation_list` returned `NOT_SUPPORTED: SOLIDWORKS returned no equation manager for this document`; `config_activate` raised `INTERNAL ... (RPC_E_SERVERFAULT)` while `config_list` then read the target configuration as active. The part was left unsaved, the session ended there. The same macro of five configurations had run clean on the part before it was loaded under the assembly. Lesson until probed: add configurations to a part with no open assembly using it.

Sorted into S191 (1), met again; S254 (2), new; S263 (3), new; S252 (4), new; S251 (5), new; S214 (8), part (e). Nothing to file (7): held. Not filed (6): the caller's guess at segment names.

**2026-12-17: a length configuration added to a profile part after a restart, and an assembly's components switched to it**

Server build `bin\0.1.0-sw2023-20261217-164952+077f3f7`.

1. The previous entry's point 8, its lesson held: after a restart, the part opened alone (no assembly open), one `vba_run` of `AddConfiguration2`, `SetEquationAndConfigurationOption(0, ..., 1, Empty)` and `ForceRebuild3` ran clean, volume right; `config_activate` to two other configurations and `equation_list` then answered (no `RPC_E_SERVERFAULT`, an equation manager present). `config_activate` warned "'<part>' was modified outside this server since its last change (by the user?)" after the server's own `vba_run`: S81's wording, met again.
2. S81, met again, a variant: `asm_component_set {configuration}` on two components of an assembly left the part they use dirty (`doc_list` `dirty: true`) after the assembly was saved, no edit made to the part. A save of the part cleared it; the file grew from 163 to 260 KB.
3. Held: `feature_delete` of two mates; `asm_component_set {configuration}` read the new box back; `asm_mate_add` coincident of two faces picked by `at` in their parts' frames, both solved with the component already in place; `asm_interference` 0; `asm_component_list` all fully constrained.

Sorted into S214 (1), part (e); S81 (1), met again; S251 (2), new. Nothing to file (3): held.

**2026-12-17: two small printed parts driven by globals, and two mirrored hinge groups mated into a frame**

Server build `bin\0.1.0-sw2023-20261217-164952+077f3f7`.

1. S191, met again: `asm_mate_add {type:"distance"}` of a component's top plane 128 over the assembly's top plane, the component already there, put it at -128, warned and reported `ok`. The mates made after it in the same batch followed it to the wrong side. Workaround: `feature_delete`, the mate again with `flip:true`, which brought the component and the parts mated to it back; 2 extra calls. The mirrored one, `flip:true` from the start, landed right.
2. New: `dimension_set` refuses 0 on an angle mate's dimension, `INVALID_ARGUMENT: 'D1@Angle1' is an angle: the value must be in (0, 360] degrees (got 0)`, the whole batch of six values with it. 0.01 was taken, and set back to 30 the parts returned to the same side. Proposed: say in the hint that a small angle works or that a coincident mate gives 0; whether SOLIDWORKS itself takes 0 there was not tried.
3. `model_measure` takes no body in an assembly (`A body is measured in a part`), so the least gap between two components has no call: a face pair has to be known first.
4. Held: `equation_set` of 8 and 10 globals in one call, there and back; `feature_extrude` cuts with `direction` `"+x"`, `"-y"`, `"-z"`; `feature_pattern_linear` in two directions, its spacings then driven by equations through the dimension names and roles the result gives; `feature_fillet` and `feature_chamfer` on edges picked by `at`; `asm_insert` with a 180 deg rotation about a slanted axis; `asm_mate_add` concentric on two hole faces picked by `at`, and angle on two planes; `dimension_set` of six mate dimensions at once; `asm_interference {includeCoincident:true}` listing the new contact pairs.

Sorted into S191 (1), met again; S65 (2), a line in (o); S197 (3), met again. Nothing to file (4): held.

**2026-12-17: a printed bracket driven by globals, ten stock brackets and a light mated into a frame, two assembly configurations, and the frame swapped into a large assembly**

Server build `bin\0.1.0-sw2023-20261217-164952+077f3f7`.

1. S191, met again, twice in two: `asm_mate_add {type:"distance"}` of a component's plane to an assembly plane, and of a subassembly's plane to another component's plane, each on a component inserted at its exact place, moved it to the mirror side (30.15 to -30.15; 281 mm away), warned and reported `ok`. `feature_delete` and the mate again with `flip:true` brought it back, the parts mated to it after the first try with it. Avoided for ten stock brackets by two coincident mates and a `width` mate each (the sides of the bracket as the tab, the two faces of the member as the width): 30 mates, none wrong at the first call.
2. S81, met again, about ten times: `dimension_set`, `config_activate`, `config_delete` and `doc_save` on an assembly only this server touched warned "was modified outside this server since its last change (by the user?)", mostly after an `asm_interference` or a `config_activate` of its own; on the large assembly after `asm_component_set {configuration}` and `asm_interference`.
3. `body_delete {mode:"keep_only"}` named its feature `-1` again (the readable default name proposed there).
4. Tokens: to read that every component is fully constrained, `asm_component_list` gave 34 components with paths, rotations and boxes in full, three times. `doc_list` on the large assembly gave over 110 documents to learn which were dirty. `asm_interference` listed the same 27 known pairs in full three times where only a comparison with an earlier read was wanted. Proposed: a filter or a short form (only components not fully constrained, only dirty documents, pairs involving one component with its children).
5. Missing: `view_screenshot` has no zoom to a component. One `vba_run` (`SelectByID2`, `ViewZoomToSelection`), then `view:"current", zoomToFit:false` did it.
6. Held: `config_table` made two configurations of an assembly from 13 `$STATE@<component>` columns in one call, each activated, rebuilt and read back; `dimension_set {configs:"all"}` of seven mate dimensions, there and back; `asm_mate_add` of type `width` with four faces picked by `at`; a mate from a face of a subassembly's child (`sub-1/part-1`) to a face of another subassembly's child; `asm_component_set {configuration}` on a subassembly inside a large one, its mates held in both; `feature_delete {deleteChildren}` of two components naming their six mates in the dry run and deleting the same six; `doc_save` writing the target alone with a referenced subassembly dirty; `doc_close` of a document opened read-only and dirty from its load.

Sorted into S191 (1), met again; S81 (2), met again; S157 (3), met again; S149 (4), part (c); S245 (5), new. Nothing to file (6): held.

**2026-12-18: one status read before planning a change, a large assembly open**

Server build `bin\0.1.0-sw2023-20261217-164952+077f3f7`.

1. S149 (b), met again: one `sw_status`, called only to see whether SOLIDWORKS was free, listed all 116 open documents in full with their paths, none owned by the session and none dirty. It was the largest result of the session by far; the count and the active document would have answered it.

Sorted into S149 (1), met again.

**2026-12-18: a frame's revision: four printed parts driven by globals, three lengths as configurations, components deleted and re-mated in two assembly configurations, and the result in a large assembly**

Server build `bin\0.1.0-sw2023-20261217-164952+077f3f7`.

1. S191, met again: `asm_mate_add {type:"distance"}` of a component's plane 135 from an assembly plane, the component placed at +135 just before, put it at -135, warned and reported `ok`. `feature_delete`, `asm_component_move` back and the mate again with `flip:true`: 3 calls. The rule seen in this job: without `flip` the component lands on the positive side of the second plane's normal as the result prints it (here `[0, 0, -1]` for an assembly's front plane, `[0, -1, 0]` for its top), whatever side it is on; 4 of 4 fitted, and `flip:true` given by that rule landed right 2 of 2.
2. New: `asm_component_set {configuration}` changes the component's configuration in the assembly's active configuration only, and its result does not say so. Another assembly configuration kept the old lengths, with no error and a clean `model_review`. `feature_suppress_set` and `dimension_set` have `configs: this | all` and report it; this tool has neither. Workaround: `config_activate` and the same calls again. Proposed: the same `configs` option, or a warning naming the configurations left as they were.
3. `feature_delete {deleteAbsorbed, deleteEquations}` of a feature left its sketch and the two equations on that sketch's dimensions behind, with a warning; a second call on the sketch took them out. Bears on S85.
4. `body_delete` named its feature `-1` again.
5. S81, met again, about twelve times: "was modified outside this server since its last change (by the user?)" on `dimension_set`, `config_activate`, `asm_component_set` and `doc_save`, mostly after an `asm_interference` or a `view_screenshot` of the server's own, and on `doc_save` after its own `vba_run`.
6. S149 (b), met again: `doc_list` on a large assembly to learn which documents were dirty gave 112 documents in full; three were. `asm_component_list` in full (30 components) five times, to read a few origins and that all were constrained. `asm_interference` gave the same 27 pairs in full twice. Proposed before, again: a short form or a filter.
7. `config_table` read with no rows on a part or an assembly shows 0 for every dimension of the configurations that are not active, next to the active one's true values, with no word that they were not read. The same call's `$STATE` columns are right. Taken at its word it says every other configuration is empty. The values read by `vba_run`, each configuration shown in turn.
8. Missing: an equation's value set in one configuration only. `equation_set` writes all of them; `SetEquationAndConfigurationOption(index, text, 1)` by `vba_run` did three new configurations in one call, the fourteen older ones read back the same.
9. Held: `feature_delete {deleteChildren}` of 12 components and a mate, naming the same 43 mates in the dry run; `asm_insert` with rotations about slanted axes; `asm_mate_add` on faces picked by `at` and on a subassembly child's plane by name; `dimension_set` of seven mate dimensions in one call; `feature_suppress_set` in one configuration, naming the two components that went with the feature.
10. Held, in a later edit of the same parts: `feature_rollback` to a feature mid-tree, six features and a `feature_mirror` of three of them added there, then `to:"end"`, the fillets and the chamfer after them rebuilt clean; `equation_set` of 17 dimensions in one call, a global replaced in an equation and then deleted; `feature_fillet` on eight edges picked by `at`, an arc among them. S81 met again twice, after the server's own `asm_interference`.
11. Held: `asm_replace` of a part in a subassembly and of that subassembly in an assembly, the new file a changed copy of the old: every mate re-attached by itself (9 and 90, none in error), in two assembly configurations. `sketch_delete` of a circle and a `slot` in its place in two consumed sketches, the later features rebuilt with no edge lost. `slot` in `sketch_add` makes no relations of its own: 8 steps of tangent, equal and coincident to define it fully. Proposed: the tangent and equal relations made with it, as `rectangle` makes its horizontals and verticals.
12. `sketch_finish` gave `regions: 0` beside three closed contours for a sketch whose cut rebuilt right. Bears on no item looked for.

Sorted into S191 (1), met again; S253 (2), new; S215 (3), met again; S157 (4), met again; S81 (5, 10), met again; S149 (6), part (c); S263 (7), new; S252 (8), new; S65 (11), (f) met again; S161 (12), met again. Nothing to file (9, 10, 11): held.

**2026-12-18: scenario test of group 4 (S190, S199, S143, S147, S154, S200, S201, S202, S173, S174, S195, S204, S181, S205, S206, S207) and S210 (e), in throwaway parts and a cube assembly with a subassembly, with a short regression run**

Build `bin\0.1.0-20261217-164952` (`serverVersion` `0.1.0-sw2023-20261217-164952+077f3f7`).

1. Held, each on its item's failure case: S195 (an empty sketch finished: the warning names it, `feature_delete` of it `ENTITY_NOT_FOUND`); S199 (a 40 × 30 × 10 boss's sketch re-opened, a Ø20 circle apart: `sketch_finish` +3141.593 mm³, 1 → 2 bodies with the warning; `equation_set` after it delta 0, its `model` the same); S207 (the same sketch edited, a circle and a Ø12 dimension added, `discard`: 5 segments, no circle or dimension, 2 bodies 15 141.593 as before; a new sketch with a circle discarded: gone from `feature_list`; `doc_undo` after it refused); S200 (`D1` of the open sketch 10 → 12, the line 12, the sketch still open; a triangle's side 25 refused "no_solution", 10 again); S201 (four corners r 5/4/3/2 in one call, each tangent; a corner point that is no corner at place 2 and r 70 at place 2 each refused with the corner before it undone); S202 (a horizontal 10 to a model vertex and a vertical 3 to a model edge off the plane, both read back and measured; a vertex with the origin refused "drives nothing", a face refused); S204 (a line on a construction line made `parallel`, a 4.5 `linear` and a 3 `vertical` refused "lie on one line" with the hint, by both tools; the line drawn 3 off takes 4.5); S181 (a 126° arc of r 10, its start fixed, its radius dimensioned, its centre 20 → 21 from the origin: no warning, centre [21, 3.425]); S205 (the coincident to a model edge listed with the edge's `edge_list` id); S206 (that coincident deleted by its id, a length 25 then taken, deleted by its name, the id again `ENTITY_NOT_FOUND` naming the ids left); S154 (a line `collinear` to a block's front edge, the base sketch's front side made an arc: `sketch_finish` names the dangling relation, `sketch_info` `dangling`); S147 (a face converted: `D1` 0 `convert_offset` in `sketch_convert`, the cut's `dimensions` and `sketch_info`); S173 (a line through a Ø5.5 hole across its axis: both crossings; a sloped line through a Ø5.2 hole: both, either order); S174 (a body's bare name refused with the `{type:'body', name}` hint, the typed form measured); S190 (a subassembly named whose two children each overlap a top-level part: 2 of 2, 4000 and 6000 mm³). S210 (e): a nested part named, `sub-1/<child>`, matched as listed (1 of 2), with the warning that pairs inside the subassembly are not checked. S208 not yet in this build: a nested part and an unrelated top-level part named together read `count: 0`, "0 of the 2 involve", while each pair holds one of them.
2. S143, half held. Three lines of a U each `fix`, a horizontal dimension on the bottom line: the refusal now names what defines it ("fix: Line2; fix: Line1; fix: Line3"). The sketch read `under`, as before, and the refusal gave no "reads under for its under-defined segments" sentence: what was free were the top ends of the two fixed side lines (a vertical 30 on one of them was then taken). The finding's question, which of the two reads to believe, stays open when the free part is an end point and no segment.
3. `model_measure {a:{name:'right'}, b:{type:'body', name}}` on a 100 × 20 × 60 block centred on the origin read `distanceMm` 50, `nearestFace` an end face, `parallel: true`, reported `ok`. The Right plane cuts the body through its middle: the distance is 0. The plane against the top face alone gives an angle and no distance (perpendicular), so the least over the faces kept only the two parallel end faces. Bears on S172 (closed): a body's least distance taken over faces that gave none.
4. `model_measure` of a sketch arc against a hole's cylindrical face read the arc's centre-to-axis distance as `distanceMm`, with `arcOption: "minimum"`, reported `ok`: an arc of r 4 centred 4 mm from a Ø5.5 hole's axis, spanning ±60° on the far side, gave 4 (its nearest points, the arc's ends, are 8·cos 30° − 2.75 = 4.178 from the wall); an arc of r 10 whose middle passes 6 mm from the axis gave 4 as well (true 3.25), `distanceMm` equal to `centerDistanceMm` both times. No crossings were reported off the arc (S173's arc case holds). Bears on S173.
5. The over-defining refusal names a model edge "a model entity" ("coincident: a model entity, Line1 end") where `sketch_info` of the same relation names it "edge E2". Bears on S143 and S205.
6. `doc_undo` after `sketch_finish {discard}` in a part the server created: `NOT_OWNED` "... since it was opened or last changed by someone else", for a document nobody else touched. The refusal is the decided one; the code and the "someone else" text are not what happened.
7. S251, met again: an assembly just saved by the server, and one opened read-only, each read `dirty:true` after `asm_interference` calls only. S137, met again: `doc_close` of a subassembly and of a part that an open top assembly loads, `VERIFY_FAILED` "still open after CloseDoc" with the dialog hint and no dialog up; closing the top assembly closed both.
8. Not reached: S200's refusal of a batch holding another feature's dimension (`SKETCH_STATE`); the feature dimension in the batch carried an equation and was refused for that first, the sketch line left as it was.
9. Short regression run held: two hinge parts' assembly opened read-only, interference 0 at its saved position; a hand-mated two-part assembly read-only, 2 components, the fixed one and the floating one with 2 mates, 127 402.659 mm³. Every document closed without saving; the test files' hashes unchanged.

Sorted into S264 (2, 5), new, the run's group 10; S265 (3), new, the run's group 8; S266 (4), new, the run's group 8; S267 (6), new, the run's group 6; S210 (1), a line in (e); S208 (1), met again; S251 (7), met again; S137 (7), met again. Held: S195 (1), S199 (1), S207 (1), S200 (1), S201 (1), S202 (1), S204 (1), S181 (1), S205 (1), S206 (1), S154 (1), S147 (1), S173 (1), S174 (1), S190 (1), S143 (2). Not filed (8): S200's batch refusal not reached, said in its Held line. Nothing to file (9): held.

**2026-12-18: a second configuration of a printed bracket through one global, then a third configuration of an assembly with two components added**

Server build `0.1.0-sw2023-20261218-122110+458c538`.

1. S252's new option, failed: `equation_set {lhs, expression:"0mm", configs:"this"}` on a global of a part with two configurations, the new one active, gave `FEATURE_FAILED` "SOLIDWORKS rejected the equation ... though the equation is valid" with the hint to restart SOLIDWORKS. The value had been written, in the active configuration, and was not rolled back. Seen so: the same with `18mm` refused alike, then `20mm` with `configs:"all"` went through, its `previous` reading 18 mm and its volume delta that of 18 to 20. 4 of 4 calls with `this` refused, all 4 written. No restart was needed: after the refusal `doc_rebuild {force}` read the right volume, and the other configuration kept its value. Two faults: the refusal is false, and the model is left changed under an error that says nothing was done. The hint would have cost the user a restart for nothing.
2. Lesson: a dimension from the sketch origin driven to 0 or negative by an equation in one configuration solves right there, but when the first configuration is shown again its sketch keeps the other side: every equation read right, `doc_rebuild` had no errors, and the volume was 685 mm3 off. Dimensions taken from an edge instead, positive in both configurations, held: both volumes and the holes' axes read back right after switching. `config_activate` said nothing. Proposed: `config_activate` returns the volume, as `config_table` does.
3. S81, met again: "was modified outside this server" on `config_activate` after the server's own `asm_interference`, `model_review` and `view_screenshot`, and on `doc_save` after `asm_interference`.
4. Held: `config_table` with one dimension and eight component states in one new assembly configuration, and the two new components suppressed in the other two, each read back; `asm_mate_add` naming the configurations a mate is active in; `asm_component_move {absolute}` about a slanted axis; `sketch_delete` of one dimension and `sketch_constrain` to a model edge in its place in three consumed sketches, volume unchanged.

Sorted into S252 (1), failed; S269 (2), new; S81 (3), met again; S229 (4), checked. Nothing to file (4): held.

**2026-12-19: an unattended run of four days: about 90 new parts (sheet metal, turned, milled, printed), seven subassemblies, their mates in an assembly of 420 components, four independent checks, a cost read and pictures**

Three builds in turn: the one before `20261217-164952` (points marked "old build"), `20261217-164952`, and `0.1.0-sw2023-20261218-122110+458c538`. Collected step by step, written at the end.

Reported `ok` and wrong, or refused and right:

1. S247, met again many times: `sheetmetal_edge_flange` and `sheetmetal_bend` answer `VERIFY_FAILED` ("the model grew 0 mm", "reaches 0 mm farther off the face, expected about 17.06") for right flanges and bends whose result stays inside the part's box: 7 of 9 flanges in one part, the second of two symmetric bends, a U's second flange. `keepOnFailure:true` and the volume against a hand figure, every time. Once "Rollback incomplete: 1 new feature(s) remain" with none in the tree.
2. `sheetmetal_bend` moved its line's start onto the part's origin, 0.26 mm away, with a coincident relation, and reported `ok`: three bends 0.26 off. Also snapped to a vertex 0.4 to 0.6 away, the fold then up to 1 mm off under a generic `VERIFY_FAILED`. Workaround: a blank vertex exactly on the bend line, or the line redrawn in the bend's sketch with its ends fixed. The side it folds to follows the material, not the sketch normal; not in the description.
3. `sheetmetal_edge_flange` on three or four edges in one call returned `ok` with warning 51 only, leaving 6 geometry faults; the parallel pair in one call and the rest in another came out clean. Bears on S198.
4. S249, met again: a flange's profile not tied to its edge, so a sheet part cannot take a second set of sizes. S248, met again: a tilted base plate's flat read with a thickness of 14 to 125.
5. `feature_chamfer` refused right chamfers, rolled back: equal legs on an edge between a plane and a cylinder ("found legs 1.484021/1.5 mm"), and 1.2 / 4.5 on a 1.5 sheet's end ("found legs 1.2/1.7 mm"). Kept by `keepOnFailure`, the first lost the `name` asked for.
6. `feature_revolve` partial: 90 degrees went the wrong way, `ok`; `angleDeg` 0 with `angle2Deg` 90 refused. The centerline drawn from its other end turned it. No direction option.
7. `feature_extrude` cut `through_all` with direction auto, the sketch on the plate's face: "created no feature"; blind with a direction worked.
8. S215 and S64, met again: `feature_delete` on a copied sheet part's features said "'?' still exist" though gone, and left the absorbed sketches with equations that gave error 51; a second call with `deleteEquations:true` cleared them. A cut's delete also took the part's Sheet-Metal feature (warned).
9. S191 (built 2026-12-18), before its fix: a plane-to-plane distance mate landed on the far side about ten times; a rule "`flip` = plus side" held for aligned planes (11 of 11) and not for anti-aligned ones, where one component sat 578 mm off under "solved without errors", its side warning lost with a timed-out result.
10. S244, met again: `asm_structure` form with several instances of one part, `VERIFY_FAILED` though right; the instances had been renumbered.
11. S211, met again, a worse case: a subassembly inserted while a sibling just deleted was still loaded took three same-named parts from the sibling's folder, no warning. Closed and reopened, the paths were right.
12. S233, met again: `asm_interference` called a subassembly stale after a save and a forced rebuild; only close and reopen cleared it.
13. `vba_run`, S214, met again: a loop inserting components returned "macro engine is not running any macros" after it had inserted one, at the origin, and said nothing of it. A macro that sets only units leaves the document not dirty, and `doc_close {save:true}` then writes nothing: `SetSaveFlag`, then `doc_save`.
14. `doc_close {save:true}` on a part an open assembly uses: `VERIFY_FAILED` "still open after CloseDoc" with a hint of a dialog; saved, and only still loaded. S137's shape.

State and documents:

15. S81, met again about ten times: "modified outside this server" on the server's own work: after `asm_insert`, on the first `asm_component_set` after `doc_open`, on `config_activate`, on `doc_save`.
16. S251, met again: documents dirty after reads alone; `doc_close` refused `DIRTY` right after a clean save with only reads between. `doc_rebuild {force:true}` on 420 components left about 190 referenced documents dirty and listed each, twice (some 25 000 characters). The top file alone was written by the save, read by file times.
17. A mirrored part opened read-only loads its source as `foreign`; it stays open after the mirrored part closes and is refused (`NOT_OWNED`) until `doc_activate {allowEdit:true}`, which makes a backup. Wanted: the server may close what its own call loaded. S187, S230.
18. S250, met again: `config_activate` and `sheetmetal_flatten` refused on a read-only document. `doc_open {configuration}` in another configuration just after closing the same file crashed SOLIDWORKS once (`NOT_CONNECTED` after 14.6 s); after a restart the same call took 16 s.
19. S231 and S189, met again: the server lost COM to the SOLIDWORKS it had launched 23 minutes before, between two calls, the process alive and responding. Every `sw_connect` returned `NOT_CONNECTED`, the hint blaming another session. Only ending the process and launching again brought it back.
20. SOLIDWORKS held 6.5 GB private with no document open after about three hours of steps; closed, free memory went from 1.2 to 3.6 GB. Restarted between steps from then on. Wanted: `sw_status` gives the process's memory.

Cost of calls:

21. Old build only: on 48 to 120 components every `asm_mate_add` took 64 to 153 s, past its 90 s limit, all succeeding late with the result lost; reads past 50 s lost; `feature_delete` of one component over 9 min. On `20261217-164952` the same on 380 components: a mate 7 s, one component's interference 11 s, all of it 11 to 15 s, open 15 to 18 s. S238 held for the whole run.
22. S177, met again: calls sent beside a slow one are dropped `BUSY` (about 30 in all). Several quick `asm_component_set` calls in one message ran in order, none dropped.
23. S149, met again: no name filter or short form for `asm_component_list {allLevels}` (45 000 to 50 000 characters a call), `doc_list`, `doc_close`'s list of files closed (about 200 names), `asm_interference` with known pairs (136 of 178 rows were one hidden component's). One component's box took `edge_list` and 32 edges: a box by child path would be one line.
24. S220, met again: `face_list` with a subassembly as `component` gives 0 faces and no hint (seven walls took twelve calls); with `parallelTo` beside `normal` it gives 0 where `normal` alone gives 14 or 33, no warning.
25. S245 and S258, met again: no zoom to a component, no view direction, no list of components to hide for one picture (about 35 calls for four pictures), no way to dim a scene light, so an assembly lit for a render gives a washed-out shot. Zoom to fit right after `asm_insert` into a new assembly was cropped, `ok`, until a `doc_rebuild`. A section on a 122-component assembly left a modal dialog, seen only when the next call failed `DIALOG_BLOCKING`. Workaround for the rest: the assembly put into a new unsaved one, hidden and turned there.
26. Missing: one component inserted at many placings (23 calls); a `fix` for a whole sketch; `sketch_add` slots with their own tangent relations (six relations each by hand). S65.

Held, worth keeping: `model_compare` against an earlier revision copied out under another name answers "what did this save change" in one call, part or assembly; `asm_replace` onto a configuration of an unmated component; `feature_delete {dryRun}` on a component names its dependent mates; `face_list`, `model_cut_list` and `model_review` with `doc` naming a part loaded by an open assembly, so one open covered 13 parts; `asm_interference` right after `asm_insert`, before any mate, proves a place.

Sorted into S247 (1), met again; S270 (2), new; S198 (3), met again; S249 (4), met again; S248 (4), met again; S64 (5, 7), (s) met again, part (y); S65 (6, 26), parts (dd) to (ff), (f) met again; S215 (8), met again; S244 (10), met again; S211 (11), met again; S233 (12), met again; S214 (13), met again; S137 (14), met again; S81 (15), met again; S251 (16), met again; S230 (17), met again; S250 (18), met again; S231 (19), met again; S189 (19), met again; S60 (20), met again; S177 (22), met again; S149 (23), met again; S220 (24), met again; S151 (24), met again; S245 (25), met again; S258 (25), met again. Before its fix: S191 (9); S238 (21). Held: S238 (21), closed.

**2026-12-20: scenario test of group 5 (S134, S263, S209, S208, S268, S194, S219, S257, S253, S229, S191, S118, S252, S269), in throwaway parts and cube assemblies, with a short regression run**

Build `bin\0.1.0-20261220-020103` (`serverVersion` `0.1.0-sw2023-20261220-020103+061a072`).

1. Held, each on its item's failure case: S134 (a copy of a shipped square-tube profile opened by `doc_open`, `doc_save {mode:"copy"}` to a `.sldprt` `VERIFY_FAILED` "dissolved", then `doc_save` in place refused `IO_ERROR` "... Nothing was written.", the `.sldlfp` hash unchanged, reopened read-only with `LibFeat1` holding `Sketch1`); S252 (a block of two configurations, the second just made by `config_add` and active, globals at rows 0 to 3 and the depth `"L" + "O"` at row 4: `L` (row 2) 25 → 18 mm and `O` (row 3) 2 → 0 mm with `configs:"this"`, both `ok`, "set in 'Second' only", `configurations` ["Second"], volume 32 400 → 24 000 → 21 600; the first configuration kept 25 and 2, 32 400; `configs:"all"` from the first configuration named the second's `"L"= 18mm` as overwritten); S269 (`config_activate` 32 400 / +10 800, then 21 600 / −10 800, equal to `model_mass`; already active: change 0); S263 (that part saved, closed, opened again: `config_table` with no rows left the dimension out and warned, with the column named it read `null` for the configuration not active and 18 for the active one, never 0; the guard held: a part of three configurations of one length (20, 40, 30) set by `config_table`, saved and reopened read-only, read all three); S209 (three cubes, the middle one mated on the first one's top face and the third fixed 5 mm above: the first grown 20 → 40 mm through its own document, then `asm_interference` `rebuilt: true` with its check line, the pair 6 000 mm³ and the contact at the grown face; a second call with nothing waiting gave no `rebuilt`); S208 (two cubes each 5 mm into a third and clear of each other, named together: `count` 0, `withOthers` 2, `listed` 0, `whole.listed` 4, "0 of the 4 are among ...; 2 more involve only one of them"; one of them with the third: 1 among, 1 apart; a nested name with a top-level one: 0 among, 2 apart, with the subassembly warning); S268 (unfiltered, the check line named the subassembly whose inner pair it did not include; `asm_interference {doc}` on that subassembly, loaded only as a component, `NOT_SUPPORTED` with `doc_open` and its path in the hint; after that `doc_open` the call read the inner pair, 2 000 mm³); S194 (a top-level cube hidden by `asm_component_set {visible:false}`: its two pairs `hidden: true`, the check line counting 2; a cube hidden inside a subassembly: its pair `hidden: true` in a filtered call); S219 (a subassembly's file replaced on disk by its copy saved before its second cube, the top opened again, "needs a rebuild": `asm_component_list` `readBeforeRebuild: true` with the warning, the floating cube "fully"; `asm_mate_list` `inError` 2, both mates to the gone cube "its component is gone" with `gone: true`, the mate to the first cube clean; `model_review` 2 `mate_error`; after `doc_rebuild` still 2, the cube `under`, no warning); S257 (a cube's file renamed away below a subassembly: `doc_open` of the top listed it under `missingReferences`, `model_review` one `component_missing` error naming the file); S253 (`asm_component_set {configuration}` with the default `this`: the warning named the other configuration keeping the old one; `all`: "the same in 'Second'", read back there; `suppressed` with `all` from the second, then `false` with `this`: the first named as keeping it suppressed; `all` with `fixed` refused `INVALID_ARGUMENT`); S229 (a mate with `this`: "active in 'Default' only, suppressed in 'Second'", read suppressed there; the default `all` from the second configuration: the first named in the warning, the template's setting; `configs:"Second"` refused, no mate added); S191 (a subassembly of one cube inserted at x −75 and +75, each a `distance` 75 mm to the top's Right plane without `flip`: the first kept at once, the second "made again with flip, to keep the side it was on", both where they were; cubes turned ±10° about y: the aligned 30° angle kept at once, the anti-aligned one made again with flip, each with its side line); S118, no false alarm (a block with a slot: `g` 40mm, `half` = `"g" / 2`, the depth = `"half"`, `k` = the slot's depth with no row `* 2`, `u` = the depth `+ 1mm`: every row right and no warning, after `g` 50 and the slot 5 → 7 too; S92's state did not come on).
2. `equation_set` of a global that another equation turns into a value its dimension cannot take is `ok`, the model unchanged: in a part of two configurations, `"L" = 0mm` with `configs:"this"` while `"O"` was 0 made the depth row `"L" + "O"` read 0, `volumeDeltaMm3` 0, the extrude still 18 deep (`dimension_list` 18 beside the equation), `doc_rebuild {force}` `errors: []`, `model_review` clean; the same with `configs:"all"` (`"L" = -2mm`, depth row 0, the extrude still 27). In a part of one configuration too: `"g" = 0mm` under `"half" = "g" / 2` and the depth `= "half"`: `ok`, volume unchanged, every row over it read 0 while the dimension stayed 25 (and `"u" = <depth> + 1mm` read 26). The same 0 set on the dimension row itself was `VERIFY_FAILED` and rolled back, as it should be. Reported `ok` while the equations and the model disagree. Bears on S175 (`equation_set` verifies the rows it wrote, not the dimensions that depend on them).
3. A part file written by `doc_save {mode:"copy"}`, never open under that path, then inserted into an assembly the server made: `doc_open` of it said "already open in SOLIDWORKS (the user's document)", `access: foreign`, `dimension_set` `NOT_OWNED`. After `doc_activate {allowEdit:true}` (a backup made) and one `dimension_set`, `doc_close {discard:true}` was refused `NOT_OWNED` "belongs to the user", so the scratch part could not be closed without saving, and stayed open to the end. Bears on S62 (closed, its point (d): a path the server owned comes back owned; a path the server wrote as a copy is not counted).
4. `feature_suppress_set {features:[<mate>], suppressed:false, configs:"all"}`, the way out S229's warning names, gave only `previous: false` (the active configuration's state) and no word that it unsuppressed the mate in the other configuration, which it did (read active there after `config_activate`). The result reads as if nothing changed.
5. S251, met again: two-hinge-part assembly opened read-only read `dirty: true` at close after one `asm_interference` (no `rebuilt` in its result).
6. Not tested: S194's body hidden in its part (no tool hides a body, `vba_run` off); S209's warning on an assembly the server may not rebuild; S118 in S92's state.
7. Short regression run held: the hinge assembly read-only, interference 0 at its saved position; the hand-mated two-part assembly read-only, 2 components, the fixed one and the floating one with 2 mates, none in error, 127 402.659 mm³. The test files' hashes unchanged. 191 calls, 8 errors (6 the refusals tested, 2 the ownership of point 3), 94.3k characters.

Sorted into S271 (2), new; S187 (3), part (f); S272 (4), new; S251 (5), met again; S194 (1, 6), checked. Held: S134 (1), S263 (1), S209 (1), S208 (1), S268 (1), S219 (1), S257 (1), S253 (1), S229 (1), S191 (1), S118 (1), S252 (1), S269 (1). Not filed (6): S209's warning on an assembly the server may not rebuild and S118 in S92's state not reached, said in their Held lines. Nothing to file (7): held.

**2026-12-20: scenario test of group 6 (S231, S273, S189, S274, S275, S81, S267, S251, S139, S276, S277, S278, S193, S236, S240, S280, S281, S271, S272, S279), in throwaway parts, a throwaway assembly and drawings, with a short regression run**

Build `bin\0.1.0-20261220-085932` (`serverVersion` `0.1.0-sw2023-20261220-085932+0059f68`), SOLIDWORKS 2023 SP3, one `SLDWORKS.exe` started from its exe.

1. Held: S267 (a 40 × 30 × 10 boss, its sketch edited, a circle added, `sketch_finish {discard}`: `doc_undo` `NOT_SUPPORTED` "the undo stack ... ends at this server's sketch_finish {discard}"; a new boss after it, `doc_undo {steps:20}` `INVALID_ARGUMENT` "Only 1 change(s) ... Pass steps ≤ 1", `doc_undo` took the boss back, −392.699); S271 (`"O"` 0, `"L"` 10, the depth `"L" + "O"`: `"L" = 0mm` `VERIFY_FAILED` "evaluates to 0, but ... is 10 mm after the rebuild" and rolled back, in one configuration and with `configs:"this"` in the second of two; `"L" = 12mm` with the check "1 dimension(s) it drives through other equations read back", +2400); S272 (a cut suppressed in the second configuration only, `all` from the first: `previous: true`, `changedIn ['Second']` and the warning; `all` suppress the same; `this`: none); S81 (a part: a screenshot, `edge_list`, `model_measure`, two `config_activate`, then `dimension_set` and `doc_save`; an assembly of two instances of it: the part changed and saved through its own document, then `asm_interference` (`rebuilt: true`, 3 600 mm³), `asm_component_list`, a screenshot, `asm_component_set {fixed}`, `doc_save`, `doc_rebuild {force}`: no "modified outside" warning anywhere); S251 (an assembly opened read-only, one `asm_interference`: `dirtyOnlyFrom` "this server's asm_interference (a read)" in `doc_list`, `sw_status` and the close message); S139 (an owned drawing with a plan, two sections and a detail view, saved as, exported to PDF: "saved again in place", clean, closed with no flag; the same drawing opened read-only and exported: the flag kept and named with the drawing wording in `doc_list` and at close; a cut-list table of a weldment part: the check line and `dirtyOnlyFrom` naming `drw_table_add`, also in the `DIRTY` refusal of `doc_close`); S276 (`doc_list {filter}` `owned`, `dirty`, `owned,dirty` with `total`, an unknown word `INVALID_ARGUMENT`; `sw_status` listing the owned and dirty ones, `moreOpen` 2 with its note); S277 (`name` case-blind, `matched` 1 of `total` 2; `unconstrained` keeping the floating one and leaving out the fixed ones; `doc_rebuild {force}` on a read-only assembly `leftDirtyForeign` 2 with `leftDirtyForeignCount` 2; `leftDirtyOwned` named whole); S193 (an owned part closed and opened again by an outside COM client: `doc_activate` by its old handle found it, `access: foreign` with the warning "was closed and opened again outside this server"; a write `NOT_OWNED`; `allowEdit` adopted it back); S274 (a copy of `ping.exe` named `SLDWORKS.exe` running beside it: `otherSolidWorks` [pid, start, `window: false`] and the note, `solidWorksPid` and `solidWorksStarted` still the attached one's); S275 (the three fields in every answer); S281 (a STEP of AP214 content given AP242's schema name: `dialogsHandled` "STEP reader's question of an AP242 file (continued)"); S279 (every `recentOps` row read `completed` or `failed` with its code, none `running`); S240 (`dialog_list` empty with nothing up).
2. **S275's low-memory warning is a false alarm on a healthy SOLIDWORKS.** From the first STEP import on, every `sw_status` warned "Low memory: SOLIDWORKS keeps 806 MB in memory of its 2362 MB (under half of it is paged out). Calls run slow or time out and waiting does not help; ask the user to ... restart SOLIDWORKS", with 2 150 to 2 470 MB of physical memory free (of 7.5 GB) and calls taking 0.01 to 2.4 s; it kept warning with no document open (684 of 1 403 MB, then 559 of 1 141 MB). The process's peak working set was 1 374 MB: Windows trims an idle process's working set while memory is plentiful, and private bytes count memory committed and never touched, so a working set under half the private bytes says nothing of paging. Neither "paged out" nor "calls run slow" was true. Bears on S275 (the paging rule alone, no free-memory or page-fault condition) and S60.
3. **`doc_pack {suffix}` wrote plain copies.** An assembly of two parts opened editable, packed to a new folder with a suffix: `VERIFY_FAILED` "Some copies still reference other files", and true this time: the three copies were byte-identical to the originals (their file times too), so the copied assembly still pointed at the original parts. `doc_open` of that copy gave `access: owned` and no word that both components were loaded from the original folder (`asm_component_list` paths); an edit through it would have changed the originals. Bears on S176 (there the same refusal for right copies) and S18. The hint "The copies were written; check the references before using them" does not say the copies are unusable.
4. **A feature made while the second configuration is active comes in suppressed in the first, unsaid.** A part from the default template, `config_add` a second configuration (active), a cut extruded there: `feature_extrude` `ok` with its volume; `config_activate` of the first read the volume without the cut, and `feature_suppress_set` read it `previous: true` there. The template's first configuration suppresses new features, as S229 found for mates in an assembly template, which `asm_mate_add` now warns of; the feature tools do not.
5. A weldment cut-list table (`drw_table_add {kind:"cut_list"}`) of a part made by `doc_new` (MMGS) gave its description and length cells in metres with 16 decimals ("0,2100000000000000" for 210 mm, the profile "0,0200000000000000 X ..."). Reported `ok` with its rows read back. An earlier entry saw a property linked to a dimension resolve in metres the same way and put it down to that SOLIDWORKS session's state; not probed here.
6. Small: the `NOT_OWNED` refusal after S193's case says "a document this server did not create or open" of one it had created (the warning on `doc_activate` said it right); `model_export` to PDF of a drawing opened read-only set its flag with nothing in the export's own checks (only the lists name it); `sw_status`'s note "2 more open (the user's, saved)" counted the two parts that this server's own read-only open of an assembly loaded.
7. Not reached: S231, S273 and S189 (SOLIDWORKS out of the running object table, a leftover process: not made; their fields in the normal state as above); S280 (a cancelled call: this client cannot cancel); S278 and S236's `runningOperation` (this client sends one call at a time, so `sw_status` never ran beside another call); S240's untitled window; S279's race beyond the rows above.
8. Short regression run held: the tray part read-only, force rebuild 174 346.977 mm³, 221.42 g, 116 546.84 mm², box 233 × 68.28 × 174; its STEP AP214 export opened as 16 surface bodies (S5, as before); the hinge assembly read-only, interference 0 at its saved position; the hand-mated two-part assembly, 2 components, the fixed one and the floating one with 2 mates, none in error, 127 402.659 mm³ (read only: point 3); a drawing from the owner's A3 template at 1:2, the centreline section with one hatched face and the one through the ear holes with three. The test files' hashes unchanged. 123 calls, 8 errors (7 the refusals tested, 1 point 3), 60.1k characters; every document closed without saving.

Sorted into S275 (2), failed; S176 (3), met again; S283 (4), new; S284 (5), new; S282 (6), new; S240 (1, 7), checked; S231 (7), checked; S273 (7), checked; S189 (7), checked; S280 (7), checked; S278 (7), checked; S236 (7), checked. Held: S267 (1), S271 (1), S272 (1), S81 (1), S251 (1), S139 (1), S276 (1), S277 (1), S193 (1), S274 (1), S281 (1), S279 (1, 7). Nothing to file (8): held.

**2026-12-20: scenario test of S275 and S282 (group 6 again), in a throwaway part, a STEP import and a drawing opened read-only, with a short regression run**

Build `bin\0.1.0-20261220-121503` (`serverVersion` `0.1.0-sw2023-20261220-121503+7ce400b`), SOLIDWORKS 2023 SP3, one `SLDWORKS.exe`.

1. Held: S275, on its failure case. `freeMemoryMb`, `solidWorksWorkingSetMb` and `solidWorksPrivateMb` in every `sw_status` (with documents, with none, after a STEP import). No "Low memory" warning in any of them, free memory 2 105 to 3 131 MB throughout, including the state that warned before: after a STEP import, the SOLIDWORKS working set trimmed once from outside (`EmptyWorkingSet`, what Windows does to a minimised window) to 13 MB of 1 369 MB private with 2 875 MB free, and later, untouched, 589 of 1 245 MB with 2 613 MB free and no document open (78 of 1 115 just before). The call after the trim took 0.15 s. The warning under 1 GB free was not met (not made).
2. Held: S282 (a). A part made by `doc_new`, saved, then closed and opened again by another COM client: `prop_set` `NOT_OWNED` "'…' (D3) was closed and opened again outside this server, so it is foreign now, no longer owned: this server won't modify it.", the same words on two more `prop_set` after `doc_activate`.
3. Held: S282 (b). A drawing with a detail view opened read-only, `model_export` to PDF: its checks hold "left unsaved: SOLIDWORKS marked the drawing changed during the export (it does so for a detail view), with no change in it, and it was opened read-only, so this server cannot save it again, so it reads dirty". `doc_list` `dirtyOnlyFrom` and the close message agree.
4. Held: S282 (c). The same drawing just opened read-only, its part loaded with it: `sw_status` `moreOpen` 1, note "1 more open (loaded by this server with the documents it opened, saved): doc_list lists them."; `doc_list` gives the part `loadedBy` the drawing.
5. Two more messages in point 2's case still call the document the user's, beside the refusal now worded right: `doc_activate` (no `allowEdit`) said "Active and targeted for reading. It is the user's document: pass allowEdit=true (only if the user asked) to modify it.", with no warning that it was closed and opened again outside (the first refusal had come before it); `doc_close` was refused `NOT_OWNED` "'…' is the user's document; the server doesn't close it. Hint: … ask the user to close it." of a part this server created and saved, so a scratch part of the server's own could be closed only by `doc_activate {allowEdit:true}` (a backup made) and then `doc_close`. Bears on S282 (a), S193.
6. Short regression run held: the tray part read-only, 174 346.977 mm³, 221.42 g PETG, 116 546.84 mm²; its STEP AP214 export imported as 16 surface bodies (S5, as before); the hand-mated two-part assembly read-only, 2 components, the fixed one and the floating one with 2 mates, 127 402.659 mm³; the hinge assembly read-only, interference 0 (close named `dirtyOnlyFrom` asm_interference). Test files' hashes unchanged. 42 calls, 4 errors (the refusals tested), 27.1k characters; every document closed without saving.

Sorted into S286 (5), new. Held: S275 (1), S282 (2, 3, 4). Nothing to file (6): held.

**2026-12-21: scenario test of group 7 (S248, S260, S249, S247, S270, S198, S228, S223, S222, S136, S239, S262, S135, S283, S284, S285, S286), in throwaway sheet-metal, part and weldment documents and two drawings, with a short regression run**

Build `bin\0.1.0-20261221-040058` (`serverVersion` `0.1.0-sw2023-20261221-040058+0645af3`), SOLIDWORKS 2023 SP3, one `SLDWORKS.exe` (started 2 min after the build, about 7 min before this test's first call).

1. Held: S248. A 200 x 100 x 1.2 base flange on a three-point plane through x at 30° to the top plane (model box 200 x 51.04 x 87.2): `sheetmetal_flatten` `flatSizeMm` [200, 100], `thicknessMm` 1.2, "flat: 200 x 100 mm in its own plane, as thin as the sheet"; folded, saved, `sheetmetal_export_flat` DXF 186.603 x 223.205 on the file's axes, "the DXF's geometry lies turned 60°; measured along its longest line", `alignedSize` [200, 100] "= the flat blank".
2. Held: S260 (a) and (b). Two 40 x 40 x 10 blocks as two bodies, R2 on one top edge of each in one call: `VERIFY_FAILED` "edge E8 (body 'Boss-Extrude2') got no round, while the edges of body 'Boss-Extrude1' did: ... round 'Boss-Extrude2', 'Boss-Extrude1' in a call each", rolled back; one call per body: -34.336 mm³ each. (b) R6 on the rim of a disc R40 x 10: -1876.616 mm³, no warning. Small: the same error ends with the generic hint "A radius too large for the adjacent faces fails; try a smaller radius or fewer edges.", which is not the cause it just named.
3. Held: S249. A 100 x 40 x 2 sheet from a dimensioned rectangle, an edge flange of 20 on a 100 edge (+3742.478 mm³), check "profile tied to the edge's end vertices, fully defined ..."; the base's 100 set to 140: +4696.991 mm³ = 3200 + 0.4 x 3742.478.
4. Held: S247. A 200 x 30 x 2 strip bent at x = 50, then at x = -50 keeping the middle: both "the bent side reaches 51.287611 mm" (the second one was refused before); an edge flange of 20 on the strip's edge between the two legs, inside the part's box: `ok` at the first try, "the flange reaches 20 mm off the sheet face", no `ENTITY_STALE`.
5. Held: S270. A 50 x 30 x 2 plate whose edge runs through the origin, bend line at x = 0.26: "the bend line's ends where asked", the bend sketch's line at x 0.26 with 0 relations; a 500 x 300 plate, a slanted line ending 0.5 mm from a corner: "where asked" too.
6. Held: S198. A 50 x 30 x 2 plate, edge flanges of 20 on its four edges in one call: `ok` with the warnings "The solid body has 6 geometry fault(s) after this flange (0 before; model_check lists them). Edges meeting at a corner in one call leave them: undo, then one call per edge or per pair of opposite edges, or sheetmetal_miter_flange." and rebuild warning 51.
7. `sheetmetal_edge_flange`'s new check names the profile's length dimension in a sketch that does not exist: "its length: D1@Sketch8" while the result's `dimensions` and `dimension_list` give `D1@Sketch9`; in point 6 "D1@Sketch8, D1@Sketch11, D1@Sketch14, D1@Sketch17" against `D1@Sketch18` to `D1@Sketch21`; in point 4 "D1@Sketch10" against `D1@Sketch11`. `dimension_list {sketch:"Sketch8"}`: `ENTITY_NOT_FOUND`. A caller who sets the handle the check names (S249's per-configuration workaround) misses. Reported `ok`. Bears on S249.
8. Held: S228 (a), (b), (c). A slanted line 0.0495 mm from [0, 43.5] and a sketch point at [1, 43.5]: vertical dimension origin to `{at:[0,43.5]}` refused `ENTITY_NOT_FOUND` "nearest: sketch point [1, 43.5] at 1 mm; Line1 at 0.049497 mm. Neither was taken."; `sketch_relation_add vertical` with the bare model point [1, 43.5, 0] resolved to "sketch point at [1, 43.5]"; horizontal dimension origin to a free point straight above it: hint "... stand 0 mm apart horizontally now, and SOLIDWORKS makes no dimension of 0: move one off first (sketch_edit), then dimension."
9. Held: S223. A Ø40 x 10 cylinder with a 2 x 20 rib at -z, pattern count 3, 60° apart: "the first copy toward [0.866, 0, -0.5] from the axis", box to +x 30.81; deleted and made with `reverse`: "... toward [-0.866, 0, -0.5]", box to -x 30.81. The two lines differ.
10. Held: S283. Default template, `config_add` a second configuration, a through-all cut there: "Suppressed in 'Default': set to suppress new features. feature_suppress_set {configs:'all'} unsuppresses it there."; done so, `changedIn ['Default']`, the first configuration then reads the hole (12 681.473 mm³). No such word on features made with one configuration.
11. Held: S239, S135, S136, S222, on a 1:2 top view of a tray part with ten through holes (four plain, six countersunk), owner's A3 template. Center marks: `before` 10, `after` 10, `alreadyMarked` 10, twice, no second mark. Hole table with no `atMm`: "its default spot [150.81, 45.048, 295.573, 118.76] was not free: moved to the first free spot, its corner at [80, 118.712] mm", clear. A vertical section through the table's region afterwards: "cut line letter 'A' of 'Drawing View1' [192.824, 116.167, 197.713, 122.517] overlaps table ..." (and the new view's label). A horizontal dimension with its text at y 57 left of the title block: "A line or arrow of 'RD1@Drawing View1' from [242.75, 133.7] to [242.75, 56] overlaps the title block"; moved above the view: "its lines and arrows clear of the border and the title block". Both sections as before (1 and 3 hatched faces).
12. S262's warning fires falsely in a normal state, beside point 11's correct count: "drw_center_marks added no mark on 'Drawing View1' (16 face-on, 10 marked), which show circular edges face-on that carry no mark. If those are holes, SOLIDWORKS may be in the state of a long session ...: save the open documents, restart SOLIDWORKS and repeat the call.", every call. Every hole had its mark. The 16 are the four plain holes' top circles and the six countersunk holes' two concentric circles each (the countersink's rim and the bore seen through it): circles are counted per edge, not per centre. Any countersunk or counterbored hole, or a through hole whose far circle shows, gives it. The way it names (a restart) is wrong here. Bears on S262.
13. Held: S284, in its own state, met here and not made: in a SOLIDWORKS process about 7 min old, after about ten throwaway parts, `weldment_member` (square tube 20 x 20 x 2, two members) already listed its cut-list folders "TUBE, SQUARE 0,0200000000000000 X 0,0200000000000000 X 0,0020000000000000<1>"; `model_cut_list` warned "12 name(s) or value(s) read in metres with 16 decimals ... restart SOLIDWORKS and call model_cut_list with update:true."; a cut-list table warned "4 cell(s) ...", with the way out; `model_cut_list {update:true}` without a restart: still metres, warned again, as the warning says. So the state is not a long session's only. Small: the count takes ANGLE1 and ANGLE2 ("0,7853981633974482", 45° in radians; "0,0000000000000069") as metres; `weldment_member`'s result lists the metre folder names with no word. Bears on S284, S72.
14. Held: S285, from the owner's session. Another program's window brought in front of SOLIDWORKS (foreground read back as that program, not in the server's process tree), then `doc_open` of an AP242 STEP: 2.74 s, `dialogsHandled` "'Progress...' → front (STEP reader holds its schema question until SOLIDWORKS is in front (brought to the front))" and "'SOLIDWORKS' → Yes"; SOLIDWORKS in front afterwards. So the item's "not probed" point holds here: the server got the foreground while another program held it. The same with an AP214 STEP: no "front", the other window stayed in front. Both imports 16 surface bodies (S5, as before). `model_export {stepAp:242}` of a part: `NOT_SUPPORTED` "This SOLIDWORKS wrote STEP AP203 although AP242 was selected (... an extra license ...)", removed; the AP242 file was made by renaming an AP214 file's schema, as before.
15. Held: S286, its "not probed" point too. A part made by `doc_new`, saved, closed and opened again by another COM client; a write first: `dimension_set` `NOT_OWNED` "... was closed and opened again outside this server, so it is foreign now, no longer owned"; `doc_activate`: "Active and targeted for reading. It was closed and opened again outside this server, so it is foreign now, no longer owned: pass allowEdit=true ..."; `doc_close` refused with the two-step hint; `doc_activate {allowEdit:true}` (backup made) then `doc_close`: closed.
16. The same case without a write first: the part made by `doc_new` and saved, closed and opened again by the other client, then `doc_activate {doc:"<title>"}` as the first call: `access: "owned"`, the same handle, "Active and targeted.", no warning that it was reopened; `doc_close` then closed it as owned. Point 15 differs only in the part being opened by `doc_open` before the reopen and a write coming first. The document is the server's own, so nothing was lost, but the class depends on the call order, which S193's fix meant to rule out. Bears on S193 (closed), S286.
17. `sheetmetal_bend` with its line 0.26 mm from the sheet's edge (my slip: the plate's corner was at the origin): `FEATURE_FAILED` "expected a SM3dBend/SketchBend feature but got Sketch6 (ProfileFeature)", rolled back, hint "The line must cross the sheet's face from edge to edge ..., away from other bends": the hint does not name a line too near the sheet's edge for the bend radius, the likely cause.
18. Short regression run held: the tray part read-only, force rebuild 174 346.977 mm³, 221.42 g PETG, 116 546.84 mm²; the hand-mated two-part assembly read-only, 2 components, the fixed one and the floating one with 2 mates, no error, 127 402.659 mm³; the hinge assembly read-only, interference 0. Test files' hashes unchanged. 160 calls, 10 errors (8 refusals tested, the AP242 export of point 14, point 17's slip), 84.2k characters; every document closed without saving.

Sorted into S262 (12), failed; S287 (7), new; S288 (13), new; S289 (16), new; S290 (2, 17), new. Held: S248 (1), S260 (2), S249 (3), S247 (4), S270 (5), S198 (6), S228 (8), S223 (9), S283 (10), S239 (11), S135 (11), S136 (11), S222 (11), S284 (13), S285 (14), S286 (15). Nothing to file (18): held.

**2026-12-21: scenario test of S262, S287, S288, S289, S290 (group 7's second round)**

Build `bin\0.1.0-20261221-072222` (`serverVersion` `0.1.0-sw2023-20261221-072222+29251cc`), SOLIDWORKS 2023 SP3, a SOLIDWORKS process started minutes before (not a long session).

1. S262, failed again. `drw_center_marks` on a 1:1 top view (axes right +X, up −Z, out +Y; the drawing template inserts center marks with the view) of a 120 × 80 × 10 plate with two countersunk, two counterbored and two plain through holes, every hole marked: `before` 6, `after` 6, `alreadyMarked` 6, and the warning "added no mark on 'Drawing View2' (6 hole centre(s) face-on, 6 with no mark) ... restart SOLIDWORKS and repeat the call". One mark deleted: the call added 1; called again, the same warning (6, 6). The same on a 1:2 top view of a part with ten through holes (four plain, six countersunk), all marked: "(10 hole centre(s) face-on, 10 with no mark)". A 1:1 front view (axes right +X, up +Y, out +Z) of a plate with two countersunk and two plain holes along Z, all marked: no warning. So the centres are now counted per hole (6, 10, as S262's second fix meant), but in the top view no mark is matched to any centre: the marks' centres as the rule reads them (`ICenterMark.GetPosition` through the model-to-sheet transform) seem not to land on the holes in a view whose up is −Z. For the record, `drw_annotation_list` gives each mark one radius off its hole's centre (3.3, 5.5 and 4.0 mm for Ø6.6, Ø11 and Ø8). The call reports success with a false warning that names a restart. Bears on S262.
2. Held: S287. `sheetmetal_edge_flange` on one edge: check "its length: D1@Sketch9", result `dimensions` and `dimension_list {sketch:"Sketch9"}` give `D1@Sketch9`; `dimension_set` of it 20 → 25: `ok`, +999.976 mm³. Three edges in one call (two meeting at corners; the 6-fault warning and warning 51 as S198 says): check "D1@Sketch19, D1@Sketch20, D1@Sketch21", the same three in `dimension_list {feature:"Edge-Flange2"}`.
3. Held: S288, the normal state only (the metre state did not appear). `weldment_member` (iso square tube 20 x 20 x 2, two lines at a corner, miter): cut-list folders "TUBE, SQUARE 20,00 X 20,00 X 2,00<1>"/"<2>", no warning; `model_cut_list {update:true}`: ANGLE1/ANGLE2 "45°"/"0°", LENGTH 210 and 110, no warning.
4. Held: S289. A part made by `doc_new`, saved, closed and opened again by another COM client (`CloseDoc`, `OpenDoc`), then `doc_activate {doc:"<title>"}` as the first call: the same handle, `access: "foreign"`, "It was closed and opened again outside this server, so it is foreign now, no longer owned" with the warning; `doc_close {discard:true}` refused `NOT_OWNED` with the two-step hint. (A part the server closed itself and another client then opened reads as a new handle, foreign, "It is the user's document"; as expected, the server had let it go.)
5. Held: S290. (a) `feature_fillet` R3 on one edge of each of two separate boxes: `VERIFY_FAILED` naming the body left unrounded, rolled back, hint "Call feature_fillet once for each body's edges: 'Boss-Extrude2', 'Boss-Extrude1'." with no radius hint. (b) `sheetmetal_bend` on a 50 × 30 × 2 plate, radius 1, line 0.26 mm from an edge, `fixedAtMm` on that strip: `FEATURE_FAILED`, hint "The line is too near the sheet's edge: the side that stays reaches only 0.26 mm from it, against the bend radius 1 mm (thickness 2 mm). Move the line farther ... or put fixedAtMm on the other side ...", ahead of the general hint.
6. Small, in 5 (b)'s second call (the same line, the larger side staying): `ok`, check "the bent side reaches 2 mm off the face (≈ 0.26 mm x sin 90°)". The check passes a reach about eight times the one it names as expected; the strip is real, so the result is right, but the line reads as a check that compares nothing. Bears on S270.
7. Short regression run held: the tray part read-only, 174 346.977 mm³, 221.42 g PETG, 116 546.84 mm²; the hand-mated two-part assembly read-only, 2 components, the fixed one and the floating one with 2 mates, 127 402.659 mm³; the hinge assembly read-only, interference 0. 86 calls, 3 errors (the refusals tested in 4 and 5), 50.7k characters; every document closed without saving, the two foreign ones (point 4) by the outside client that had opened them.

Sorted into S262 (1), failed; S288 (3), checked; S291 (6), new. Held: S287 (2), S289 (4), S290 (5). Nothing to file (7): held.

**2026-12-21: scenario test of S262 and S291 (group 7's third round)**

Build `bin\0.1.0-20261221-102904` (`serverVersion` `0.1.0-sw2023-20261221-102904+1a7c9fd`), SOLIDWORKS 2023 SP3, a SOLIDWORKS process started minutes before (not a long session).

1. Held: S262 and S239. A 160 × 60 × 80 block with a countersunk M4, a counterbored M4 and a Ø6 drilled through hole along each axis (nine holes, through holes along different axes kept apart), its front (up +Y), top (up −Z) and right (right −Z) views at 1:1 and at 1:2 in two drawings; the drawing template inserts a center mark on each hole with the view (9). `drw_center_marks` on the sheet, twice per drawing: `added` 0, `alreadyMarked` 9, `before` = `after` 3 on each view, the hint "9 holes already have their mark", no warning; the count stayed 9. One mark deleted (1:1: the counterbore's in the top view; 1:2: the counterbore's in the right view): the call added exactly 1, on that view (2 → 3, `alreadyMarked` 8), no warning, the new mark at the deleted one's place within 0.2 mm (1:1) and to the digit (1:2); called again, 0 added, 9 marked. Also a 1:2 top view of a part with ten through holes (four plain, six countersunk), the case that failed in the two rounds before: 10 → 10, `alreadyMarked` 10, no warning.
2. Held: S291's wording. `sheetmetal_bend` on a 50 × 30 × 2 plate (radius 1, K 0.5), 90°, its line 0.26 mm from an edge, the larger side staying: `ok`, check "the bent side reaches 2 mm off the face (expected 0.26 mm x sin 90° = 0.26 mm, within 5 mm for the bend radius and thickness)". On the same plate a 45° bend 10 mm from the other edge: "reaches 7.13192 mm off the face (expected 10 mm x sin 45° = 7.071068 mm, within 5 mm ...)", and 7.13192 is the box's top, so there the figures named are the ones compared.
3. Small, reported `ok`, in 2's first bend: the reach it names, 2 mm, is not the bent strip's. After that bend nothing on the moving side stands 2 mm above the face: the box top is 1.118407 mm and the leg's vertices read y 1 and 1.118407. The 2 mm is the sheet's thickness below the face: `BendIntent` takes the larger of the new faces' span above and below the face's plane at the line (`max(hi, −lo)`), and the bend region's faces run down to the sheet's other side, so any bend whose strip rises less than the thickness reports the thickness as its reach. The window passed it either way (from 0.26 − 5, below zero, to 0.26 + 5). Also the wording "within 5 mm" reads as ± 5 mm about the expected figure, while the window is [expected − 5, moving side's length + 5]; at 45° on a 10 mm strip that is [2.07, 15], up to 7.9 mm above the expected. Neither makes the result wrong; both make the line say more than it held. Bears on S291 and S247.
4. 50 calls, 0 errors, 31.9k characters; no `sw_help`. Every document closed (the drawings and the bend part without saving; the hole block saved to a scratch folder first, as `drw_views_standard` needs a saved model); the ten-hole part was loaded read-only by the view and closed with its drawing, its file unchanged.

Sorted into S292 (3), new. Held: S262 (1), S291 (2); S239 (1), closed. Not filed (4): the session's tally of calls and documents.

**2026-12-21: where-used map of a project's assemblies, to move and rename folders**

Build `0.1.0-20261221-102904` (`sw_status` serverVersion `0.1.0-sw2023-20261221-102904+1a7c9fd`).

1. No tool reads where a file is used or moves a file with its references; `doc_pack` copies. Workaround: one `vba_run` of `swApp.GetDocumentDependencies2(path, False, False, False)` over a list of 75 assemblies and drawings read from a text file and written to a TSV (513 references, about 20 s), then the same with the search flag `True`. Reported `completed`, right. The move itself is planned as files moved on disk plus `ReplaceReferencedDocument` on the closed files (S65 (h), the workaround of the earlier entry on copied files).
2. The two scans differ on 9 of 513 references: with search off a reference reads the path stored, with it on the file that loads, and SOLIDWORKS takes a file at the same relative path beside the referencing file before the stored absolute path, even when the stored one exists (a vendor motor of the same name in two folders). A move that only rewrites stored paths can so change which file loads without any missing reference. Lesson: a move is checked by both scans, stored = loaded for every reference and each top assembly's tree the same files as before. Proposed: a read-only `doc_where_used` / `doc_references` tool giving both paths per reference, flagging where they differ.
3. `sw_connect {launch:true}` started SOLIDWORKS in one call, fine.

Sorted into S356 (1, 2), new; S65 (1), (h) met again. Nothing to file (3): held.

**2026-12-22: folders moved with their references, a second step of the same work**

Build `0.1.0-20261221-102904` (`sw_status` serverVersion `0.1.0-sw2023-20261221-102904+1a7c9fd`). Bears on S65 (h). The same method as the entry of 2026-12-21: one `vba_run` scan of every `.SLDASM`, `.SLDDRW` and `.SLDPRT` (507 files, `GetDocumentDependencies2` with the search flag off then on), 113 files moved on disk, 66 `ReplaceReferencedDocument` calls on the closed files, each `True`, the scan again, then each top assembly opened read-only (`doc_open {readOnly:true}`) and its components counted for a missing model, none. All reported `completed`, right.
1. The scan with search on gives, for a reference that resolves nowhere, the stored path itself: stored = loaded does not tell a found file from a missing one. Lesson: a check of a move adds a file-exists test on the loaded path. Proposed, for the `doc_references` tool of the earlier entry: a `found` flag per reference.
2. A move can make an old missing reference resolve on its own: three references stored as absolute paths into a folder long gone loaded once their files moved to a folder whose relative path matched the stored one's tail (`ref\<file>`), so the tree of an assembly changed with nothing repointed. Another long-missing reference now binds to an unrelated part of the same file name in another folder, the search finding it by name alone. Lesson: the before-and-after comparison of each tree catches both, and the rows found this way are repointed or named, never taken as unchanged.
3. `sw_status` warned "Low memory: only 728 MB of physical memory is free" at the start; the scans (about 10 s each) and three read-only opens of 144 to 422 components ran without a timeout.

Sorted into S65 (the opening lines), (h) met again; S356 (1, 2), new. Held: S275 (3), closed.

**2026-12-22: scenario test of group 8 (S265, S266, S293, S197, S203, S196, S183, S178, S220, S255, S233, S210, S254, S243, S259, S244, S294, S292)**

Build `bin\0.1.0-20261222-182557` (`serverVersion` `0.1.0-sw2023-20261222-182557+0a273a5`), SOLIDWORKS 2023 SP3, a process started minutes before. Throwaway parts: a 100 x 20 x 60 block centred on the origin with a Ø5.5 hole, a 20 mm cube with a Ø6 hole off its centre, an 80 x 10 x 40 plate with two Ø8 holes. Nearly every expected figure was worked out by hand first; the rise of the 0.26 mm strip (16) is held against the last test's.

1. Held: S265. The right, top and front planes against the block's body: 0 each, one of them in the other order.
2. Held: S266. An arc of r 4 centred 4 mm from the hole's axis, ±60° on the far side: 4.178203 (8·cos 30° − 2.75); an arc of r 10 whose middle passes 6 mm from the axis: 3.25; `centerDistanceMm` 4 beside both.
3. Held: S293, S197, S203, between components: faces 20 apart `normalDistanceMm` 20; on one plane 0 with `distanceMm` 20; touching 0 and 0. Two components 20; `{type:"body", name, component}` of the block against a cube turned 30°, 56.339746 (86.339746 − 30); two that overlap: 0 with the warning "overlap by 1024.879 mm³ ... 0 is no clearance".
4. Held: S210. The same overlap in `asm_interference`: 1024.879 mm³, `box` [35, 5, 15] to [50, 10, 30], as worked out (15 x 5 x 15 less the part of the cube's hole inside the block). Touching pairs across a subassembly's boundary were not run.
5. Held: S178. `near` in the turned cube's own coordinates finds its one face, `frame: "assembly"` on the list; the assembly's point with `component` finds none in `face_list` (warning) and in `at` (`ENTITY_NOT_FOUND`), both giving the converted point to pass.
6. Held: S220. A subassembly as `component`: `extreme:"-y"` 1 face of the right child, `surface:"cylinder"` both children's holes; an unknown name `ENTITY_NOT_FOUND` with the names.
7. Held: S243, the case with no test too. By a point on the wall of a hole in a part inside a subassembly turned 30°: axis to the right plane 23.4641 (4·cos 30° + 40·sin 30°), axis to axis of two children 40, and a distance mate of 50 to the plane, the subassembly moved to x 46.535898 (50 − 4·cos 30°). On a top-level turned part a mate of 90, "line 90 mm from the plane".
8. Held: S255. A subassembly with one mate by its own plane and one by its child: `mates` 1, `matesToChildren` 1; `pickMm` on every entity of `asm_mate_list`, `frame` once.
9. Held: S254. Right planes of two components about the assembly's right plane, both facing the same way (partner to x −100 of 100) and facing opposite ways (−130 of 130); two faces of one component, centred from x 7 to 0. No component turned.
10. Held: S183. A distance mate on one of two locked components: a warning and `changes` name the other, moved 50, with both places; a part edit that moved a mated face 5: `doc_rebuild` names the component, −60 to −65, and back again.
11. Held: S196. Two coincident mates made to disagree by 10 mm by a part edit not yet solved. (a) An impossible coincident mate on another component held by a symmetric mate: refused over-defined, the hint names three mates, "A conflict among existing mates is likely ('Coincident3', 'Coincident4' stay in error without the new mate)"; the component and the one locked to it stand where they were. (b) The same on a component whose own mate follows the edited face: "Not back where it was", with both places. (c) A distance mate that can hold: `ok`, "2 other mate(s) went into error with it", both named.
12. Held: S233. A part inserted into the open subassembly: `asm_component_list` and `asm_interference` on the parent both warn, naming both ways; save and forced rebuild read 3 children, and after another insert, save, parent closed with `save:true` and opened again, 4. The state in which the first way fails did not appear.
13. Held: S259. A plate on two concentric mates and one coincident replaced by one drawn anew (another sketch plane, holes cut from the other side): `matesRepointed` all three, alignment swapped on two and said so, no error, place kept, after a forced rebuild too. That one replaced again by one drawn anew with one hole Ø10: only that hole's mate named as lost, the other two re-pointed, place kept.
14. Held: S244. Instances 2 to 5 of one part formed with `saveTo`, a mate among them and one to instance 1: old → new names listed, quantities 5, file written, the outer mate kept; dissolved: the four at their places under new names, both mates there, none in error.
15. Held: S294. A STEP import's subassembly moved and turned 30°, a part in it suppressed: the warning that it is lost and names `like`; `asm_insert {like}` at [20.490381, 31.830127, 30], as worked out, with its turn; unsuppress refused `IO_ERROR` naming the file; `like` with `originMm` refused; `asm_replace` of a nested component refused, its hint naming this way (that hint had no test).
16. Held: S292. A strip of 0.26 mm: "reaches 1.118407 mm off the face (expected ... 0.26 mm, between 0 and 5.26 mm ...)", the box's top 1.118407 above the face; 45° at 10 mm: 7.13192, "between 2.071068 and 15 mm".
17. **`doc_open` of a STEP cuts decimals off, reported `ok`: the lead in S5, met in a part's own geometry.** The STEP `model_export` wrote holds the hole's cylinder as `2.749999999999999112`; the import has it at radius 2, wall area 251.3274 (2π·2·20), and `imported.volumeMm3` 158 177.876 for a sum of 157 954.037, the difference 223.839 being π·20·(2.75² − 2²). Radii 3 and 4 and whole-number places came in right, all as solids. The number is cut, not rounded. The system's decimal separator is a comma (id-ID), the likely cause, not proven: the same import with a decimal point set was not run. So an import can come in as clean solids with wrong sizes and no warning, worse than S5's surfaces, which may have the same cause. Proposed: until fixed, a warning on every STEP import where the decimal separator is not a point, or the import's radii and extents held against the file's.
18. `asm_structure {kind:"form", saveTo}` seems to have written the moved part's own file too: that file, of a part with unsaved changes, carries a time 0.09 s before the subassembly's file; the result names only `savedTo`. Read from the file times, not isolated in a run of its own. The changes were only a rebuild's here; an unsaved edit would go to disk unsaid. Bears on S244.
19. `model_measure` of a plane against a body, where the end face parallel to the plane and the side faces that meet it at its edges are equally near: `nearestFace` a side face, `parallel: false`, `angleDeg` 90, no `normalDistanceMm`, for a plane 10 mm off the end face (`distanceMm` 10 right; twice). S265's note has the parallel face named at 30. On a tie the parallel face is the useful one. Bears on S265.
20. `asm_mate_list` gives `inError: 1` above two rows with `error: 51` "mate not satisfied", one of them also `warning: true`; `asm_mate_add` had just said that both went into error. The count leaves out rows marked warning (`MateListAsync`) and does not say so: a caller who reads the count alone misses one. `doc_rebuild` calls the same state on the mates folder `swSketchErrorExtRefFail`.
21. Small. (a) A lock mate's entities read `kind: "set"`, `pickMm` [0, 0, 0] for components standing elsewhere: not a point of either (S255). (b) `asm_structure`'s `moved` gives names inside the new subassembly without it ("part-1"), the same as a component left at the top level; the usable name is "sub-1/part-1" (S244). (c) `asm_component_list`'s warning before a rebuild says "doc_rebuild '<assembly>' (the user's: ask them to rebuild it, Ctrl+Q)" of an assembly that is `owned`: it reads as a claim, not a condition.
22. `model_export` to STEP warned "SOLIDWORKS system options changed during this call and are not back to the user's values: Double 2 was 4.302048085334688E-05, now 4.391662965336484E-05". No STL option was given. Bears on S158: here in an ordinary call, not a test.
23. Short regression run held: a tray part read-only, 174 346.977 mm³ and 116 546.84 mm²; a hinge assembly read-only, interference 0; a hand-mated assembly read-only, 2 mates, none in error. Test files' hashes unchanged. 211 calls, 7 errors (all refusals tested), 137.5k characters; no `sw_help`. Every document closed at the end without saving, none refused.

Sorted into S297 (17), new; S5 (17), a line in its lead; S298 (18, 21), new; S299 (19), new; S300 (20, 21), new; S301 (21), new; S158 (22), met again. Held: S265 (1), S266 (2), S293 (3), S197 (3), S203 (3), S210 (4), S178 (5), S220 (6), S243 (7), S255 (8), S254 (9), S183 (10), S196 (11), S233 (12), S259 (13), S244 (14), S294 (15), S292 (16). Nothing to file (23): held.

**2026-12-23: files moved across folders and their references repointed on the closed files**

Build `0.1.0-sw2023-20261222-182557+0a273a5`.

1. S109, S189, met again: `sw_status` at the session's first call `NOT_CONNECTED`, SOLIDWORKS started by the user 27 minutes before, with a window, not in the running object table. The new wording held: it said that waiting and a reconnect do not help and to restart, and no further call was wasted. The process's `MainWindowTitle` read empty twice before it read the program's name. After the user closed it, `sw_connect {launch:true}` attached at once.
2. `doc_close` of a large assembly lists every document SOLIDWORKS closed with it, 90 to 190 names in one warning, three times here. A count with the first few names would do.
3. Held: `vba_run` with `GetDocumentDependencies2` over 507 files and `ReplaceReferencedDocument` over 114 references, each in one call with `timeoutS` 600.

Sorted into S109 (1), met again; S65 (3), (h) met again. Held: S189 (1). Before its fix: S187 (2).

**2026-12-23: a printed part redrawn in place, one mate remade in each of two assemblies**

Build `0.1.0-sw2023-20261222-182557+0a273a5`.

1. S301, met again: `asm_component_list` on an assembly this session opened by `doc_open` (`access: "owned"`), before its rebuild, warned "doc_rebuild '<assembly>' (the user's: ask them to rebuild it, Ctrl+Q)". `doc_rebuild` then ran on it at once.
2. A part saved just before a forced rebuild of its assembly read dirty again after it, in both assemblies (`leftDirtyOwned`, right), so it was saved three times for one change. Next session: save the part once, after the last assembly's rebuild.
3. Held: `sketch_delete` of 5 of a sketch's 8 segments took the dimensions on them and kept the 3 on the rest, and `sketch_add` merged a new line onto both open ends; `feature_delete {deleteEquations:true}` removed exactly the 5 equations its dry run listed; `feature_extrude {direction:"+y"}` from a face whose normal is -Y went the right way.

Before its fix: S301 (1), S187 (2). Nothing to file (3): held.

**2026-12-23: a bought part's envelope redrawn in detail in a copy and swapped in two assemblies**

Build `0.1.0-sw2023-20261222-182557+0a273a5`.

1. S215, met again on this build: `feature_delete {features:[shaft, pilot, body], deleteAbsorbed:true}`, three bosses on one offset plane, the later two merged into the first: the first's sketch went, the other two stayed, each with "was expected to go but is still in the model". Harmless here, the sketches were used again by name.
2. `feature_extrude {cut:true}` of a text sketch through a 0.1 thick label body: `ok`, `bodyCountDelta: 5`, the closed counters of the digits left as loose bodies. Reported in the count, with no warning that a cut had split a body (S7's kind, for a cut). Each loose body then needed its own `appearance_set`.
3. `appearance_set` takes one target a call: 12 calls to colour one part (4 faces, 7 bodies, the part). A list of targets would do it in three.
4. `asm_interference {components:[...]}` on a large assembly gave 50 to 54 KB a call, nearly all of it the pairs not asked for (`withOthers`), three times over. A count of them, or the list on request, would do.
5. Held: `asm_replace` with a part made from a copy of the old one, 5 mates of 5 kept and none in error, and a fixed instance at the same transform; `asm_component_set {configuration, configs:"all"}`.
6. On point 4: with one component named, `asm_interference` answered in a few lines, the rest as a count (`whole: {listed: 136, overlapping: 136}`), twice. Name one component a call where that is enough.
7. `face_list` in an assembly with `near` in assembly mm, `parallelTo` and `withinMm`, no `component`: both parts' cylinders at a hole with `axisOriginMm` in the assembly, 2 to 6 rows. The shortest way met to check bolt holes across parts; no usage note names it.
8. Held: `sketch_delete` of one of two profiles in a sketch a multibody extrude uses, its equations deleted first: "went from 18 to 17 bodies", volume as worked out; nine cuts through a plate and tube walls below it, several bodies in one cut, each volume right; faces that three assembly mates stand on kept through all of it, 24 mates of 24 without error; `feature_delete` of a component and `asm_insert` with three distance mates to the assembly's planes, two of them flipped by the server to keep the side.
9. `doc_close` listed all 190 documents closed with a large assembly, twice more, and 42 with a smaller one: point 2 of the entry on moved files.

Sorted into S357 (2), new; S149 (4, 6), (c) met again; S34 (7), a line. Before its fix: S215 (1), S340 (3), S187 (9). Nothing to file (5, 8): held.

**2026-12-23: imported parts given a second configuration, carried up through nested assemblies**

Build `0.1.0-sw2023-20261222-182557+0a273a5`.

1. `asm_insert` into an assembly of two configurations, the second active: `ok`, the new instance resolved in both, not said in the result. It was wanted in one only; seen by the other configuration's mass. A line naming the configurations it stands in, or a `configs` argument as `asm_component_set` has, would do.
2. `asm_component_list {allLevels:true}` has no short form: 94 rows of one subassembly came to about 45 KB, path, rotation and origin on every row, where a name and a box were wanted. Next session: name the child itself (`sub-1/part`), never the whole subassembly.
3. `asm_interference` on a large assembly with nothing named lists every pair, 136 here, about 60 KB, in a run whose question was whether the count and the kind had changed. A count by pair of components, or a limit, would do. With one component named it gave a few lines and the whole as a count, met before.
4. `doc_close` listed 160 documents closed with a large assembly: met before.
5. Files saved, then a forced rebuild of the assembly over them: all read dirty again (`leftDirtyOwned`), with nothing of theirs changed. Met before.
6. Held: `asm_component_set {configuration, configs:"all"}`, a component set to a nested configuration, its mates kept, 30 of 30 without error; `feature_suppress_set` by configuration on an imported body, the first configuration's volume the same to 0.001 after; `model_measure` between two components two levels down, with the nearest components named.

Sorted into S358 (1), new; S149 (2, 3), (c) met again. Before its fix: S187 (4, 5). Nothing to file (6): held.

**2026-12-23: scenario test of group 9 (S297, S180, S302, S303, S215, S304, S305, S306, S187, S307, S211, S250, S137, S138, S230, S214, S309, S227, S242, S216, S310, S241, S298, S299, S300, S301)**

Build `0.1.0-sw2023-20261223-223934+54d5a60`. Parts and assemblies made for the test, small, numbers worked out by hand first. Held as each item's
fix says: S297 (a part's STEP back at radius 2.75, place 10.5, 5.25, the volume to 0.001; an assembly STEP warned), S180, S305, S306, S187, S307, S211, S250,
S138, S310, S298, S299, S300, S301, and in a second SOLIDWORKS process (points 10 to 12) S227, S242, S216, S215/S304 with equations and S302's
error case; S137 and S303 in part, as below. Not reachable: S230 and S214 (`vba_run` off). S227, S242 and S216 were refused in the first process
by S92's state (point 1). S309: the "Save all" question did not come up.

1. S92, met again: in a SOLIDWORKS process started minutes before, every `equation_set` was refused with S92's restart hint, a plain global
   (`"W"` = 60mm) in a new empty part too. No equation had been tried in that process before. What ran before it: two STEP imports (a part's,
   through 3D Interconnect as S297 now does, and an assembly's through the older translator), read-only opens with `config_activate` and
   `sheetmetal_flatten`, a drawing. Whether the new import route leaves the state was not tried; the process was not this session's to restart
   (another server attached), so S227, S242 and S216 went untested.
2. S306 / S230: a part file the server wrote in this session, not open, loaded by `drw_views_standard` into the server's new drawing, reads
   `foreign`: `doc_open` of it "already open in SOLIDWORKS (the user's document)", `doc_close` `NOT_OWNED` "is the user's document", so S137's
   refusal naming the drawing was not reached that way. After the drawing closed the part stayed open (the `doc_open` had given it a window), still
   `foreign`, and closed only after `doc_activate {allowEdit:true}`, which made a backup. A drawing's view load is not recorded as the server's.
   With the part opened first, S137 held: `INVALID_ARGUMENT` "the drawing ... uses it. Nothing was saved or discarded", the same for an assembly.
3. A result reported `ok` while a feature broke: `feature_rollback {to:"end"}` returned `volumeDeltaMm3: 0` and no warning while a through cut below
   the bar failed on the way forward (error 51; it had been rolled past while a notch was inserted before it). The volume read was the part's
   without the cut. `model_review` then named it right (S303 (a): the error with `contour`, and `sketch_gained_segments` naming the four lines; making
   them construction as it says gave the volume worked out). A rollback to the end could name the features that fail there.
4. S303, the open side not reachable: on a used sketch with one line of its profile deleted, `sketch_finish` made SOLIDWORKS show its Repair Sketch
   window (no buttons, "No problems found") and keep the sketch open, twice; the server said `SKETCH_STATE` "did not close. Hint: Check dialog_list",
   nothing of the feature needing a closed profile. `dialog_respond {button:"cancel"}` closed the window (S309's rule for a dialog naming no button).
   `sketch_finish {discard:true}` then warned "'Sketch5' was re-opened by doc_undo", where `sketch_edit` had opened it: the wording is wrong.
5. S303 (c) held: `dimension_set` refused with "its sketch ... closes but crosses or touches itself (EntXEnt); no relation of it has lost its
   reference". Its hint stays generic ("e.g. a fillet radius smaller than the faces it joins"). Small. A flat pattern that does not build was not
   made (a cut across the bend still flattened); the folded info and the flattened "builds" line held.
6. S302 held for warnings only: a forced rebuild of the top assembly listed the in-context part's three rows under `featureWarnings` by
   `sub-1/part-1`, `errors` empty; `model_review` the same plus `external_reference`. A failed feature (an error) inside a subassembly was not made.
7. S215/S304 by the route without equations (point 1): `feature_info` of the sketches, then `feature_delete` of two bosses and a through cut whose
   sketch is on a plane that stays, `deleteAbsorbed`: the real delete removed the six the dry run listed; `doc_undo` brought all six back, the
   volume and a sketch dimension read right after, SOLIDWORKS alive, the same process.
8. Small: `asm_structure {form, saveTo}`'s `checks` read "2 component(s) moved into Assem7^<assembly>-1 (Component2[])", the virtual name before the
   save, where `subassembly` and `moved` give the saved one (S298). `asm_part_new` in an unsaved assembly listed `externalReferences` as four equal
   lines "Sketch1 → : Edge of <component> (in context)", the assembly's name empty; `sketch_info` gives them once with `count` 4. `sketch_info`'s
   `relationList` names all four on-edge relations "edge E2" for four edges.
9. S241: with 91 documents loaded (a large assembly opened read-only, 15.4 s), `doc_open` of a small part took 1.07 s. The large assembly's own
   open warned of S211's case inside itself: two parts of one file name from two folders, one component shown from the other's file.
10. In a second SOLIDWORKS process, restarted by another session, no document open, equations first, before any import: S216 held (a count
    `"N"` = 5, `("N" - 1) / 2 + 1`, `"W"` = 60mm, `"W"` / 3 on a depth and `"W"` * 0.2 + 4mm on a diameter: no warning; `"W"` + 5 one warning,
    naming that row only). S242 held: `sqrt(16)` refused with "write sqr(...)", `sin(5.5deg)` with "write the bare number ... (5.5 for 5.5deg)";
    `sqr(16)` = 4 and `sin(5.5)` = 0.0958458 (sin 5.5°) then taken, no warning. S227 held: a batch of four with an unknown function in the third row
    refused with "Tried one by one, 3 of 4 held, in this order: "P", "Q", "D1@Boss-Extrude1". Refused alone too: "R". None of them stays applied";
    `equation_list` after it as before the call.
11. S215/S304 with equations, same process: two bosses and a through cut whose sketch is on a plane that stays, four of their dimensions driven by
    equations; `feature_delete {deleteAbsorbed, deleteEquations}`: the real call removed the six features and four equations the dry run listed,
    seven equations left; `doc_undo` brought back the six and the four equations with their values, the volume as before (to 0.001), SOLIDWORKS
    alive, the same process.
12. S302's error case held: a fillet in a part derived from another, inside a subassembly, whose edge a cut in the source part took away; the
    forced rebuild of the top assembly listed `Fillet1` under `errors` by `sub-1/part-1` (code 51), `model_review` the same as an error. Before it a
    fillet of 4 on a side the source's change made 3 high still built, with no error or warning.
13. S92's trigger not found: after S216, S242, S227, S215/S304 and S302 above, a plain global (`"W"` = 60mm) in a new empty part was taken, and again
    after each of a part's STEP import, an assembly's STEP import, a read-only part's `config_activate`, a read-only `sheetmetal_flatten` and a drawing
    with a view, each closed before the probe. So none of what ran before point 1 sets the state in a fresh process; the first process may have had it
    from before this session (it was started minutes before by another session, nothing of what ran in it known).
14. S297 / S5: in that process the same assembly STEP came in as three solids, the hole at radius 2.75 and its place 10.5, 5.25, the volume the sum
    to 0.001, where the first process gave two solids and two surfaces and a volume short by one part. The older translator read the decimals right
    there, and the warning (sizes may be wrong) was given all the same. The cut decimals may be a state of the process, as S92's is, not of the
    system's separator alone; both met in the same process is the lead.

Sorted into S92 (1, 13), met again; S313 (2), new; S312 (3), new; S314 (4), new; S315 (5, 8), new; S5 (14), a line in its lead; S309 (4), checked; S230, S214 (the opening lines), checked, not reached. Held: S137 (2); S303 (3, 5), in part; S302 (6, 12); S215 (7, 11); S304 (7, 11); S241 (9); S211 (9); S227 (10); S242 (10); S216 (10); S297 (14); S310 (8); S180, S305, S306, S187, S307, S250, S138, S298, S299, S300, S301 (the opening lines).

**2026-12-24: scenario test of group 10 (S312, S313, S314, S315, S264, S212, S176, S317, S218, S225, S226, S319, S217, S221, S213, S261, S157, S320, S316, S129, S321, S151, S177, S322, S323, S324)**

Build `0.1.0-sw2023-20261224-080454` (`e223b96`), SOLIDWORKS 2023 SP3, one process started minutes before. Small parts and assemblies made for it, the
numbers worked out by hand first. S92's state did not come up: a plain global in a new empty part was taken first, and equations held after it.

Held as each fix says: S312, S313, S314, S315 (a) to (d), S264, S212, S176, S218, S225, S226, S319, S217, S221, S213, S261, S157, S320, S316, S129,
S321, S324, and by comparing the words with what the tools did S151, S322 and S177's edge-flange and `where` clauses (S177's cost in a large assembly
was not timed). S317 held for a virtual subassembly only: no tool makes a virtual part (`vba_run` off; a STEP put in by `asm_insert` gets a file of its
own). **Did not hold: S323 (point 2).**

1. **A result reported `ok` while mates broke**: `asm_structure {kind:"form"}` of two components, each held by a distance mate to something outside the
   pair, parallel planes both times. Before: `asm_mate_list` `inError` 0, no warning. The call's result: "2 component(s) moved", "part quantities
   unchanged", no warning. After it `asm_mate_list` gives both distance mates (renamed) error 51 "mate not satisfied", `inWarning` 2, and the subassembly
   reads `constrained: "over"`. The new subassembly is rigid, so two parallel distances to it over-define it though they agree. Met twice: mates to the
   assembly's own plane with `saveTo` (there with an angle mate too, which stayed good), and mates to a face of a fixed part with a virtual
   subassembly. `doc_rebuild {force:true}` and `model_review` name them; in the first case `asm_component_set {flexible:true}` took `constrained` back to
   "under". The result could name the mates that fail after the move, as S312 does for the bar. `doc_open` of a packed copy of the second assembly said
   nothing of the two mates either.
2. S323: "a new line in its path sketch refills a lost segment" (`weldment_member`'s description) was not true in three tries on two layouts. An L of
   two lines, one member feature: one line deleted (`sketch_finish`: warning 51, one body fewer, as it should), then a line drawn at the same end point in
   a second edit. Once 150 long, read after `sketch_finish` only; once the same 200 as the lost one, read after `doc_rebuild` and after `{force:true}`: no
   body came back, warning 51 stayed. Two separate parallel lines: the lost one redrawn at its place in the same edit, then a third line added in
   another, each with a forced rebuild: no body, warning 51. What the session of the original finding had that these lack is not known (more groups or segments,
   perhaps). A caller who follows the sentence is left with a member short of a body; the way that works is not known from here.
3. S217: with a real overlap the warning came (seed 10 wide, 3 x 5 mm: 1.107 x, 3 of 10 faces not found), but the lines beside it are wrong: "place 2
   formed nothing and is left out" and "volume change per instance 500 mm³ (1 of 2 instance(s))". Place 2 did add material, 250 mm³, and so did place 3,
   250; 500 is the two together, and by chance the seed's own volume, so that check line reads as a clean instance.
4. S176: a pack into the Windows temp folder is refused, "No file was written", which is true, but the target folder is made and left behind, empty.
5. S261's words are in `model_info` only: `model_mass` of a part with no material still gives `massKg` at `densityKgM3` 1000 with no warning (S261's
   note says it has no words for it).
6. S314, small: for an open chain of lines `sketch_add`, `sketch_delete`, `sketch_info` and `sketch_finish` give `contours` `status: "invalid"`,
   `openContours: 0`, `problem: "WrongOpen"`, where the new refusal of `sketch_finish` says "1 open contour" of the same sketch.
7. S157 / S85: `feature_delete {dryRun}` of an inserted part's feature lists its ten folders (`Surface Bodies1`, `Planes1___EndTag___` ...) under
   `keptAbsorbed`; the real delete of a Mirror Part's feature removed the same ten. The real delete of the inserted one was not run.
8. S324, small: the side is told along a "normal" that is the mate's, not the plane's: [0, 0, -1] for the front plane and [0, -1, 0] for the top, against
   the server's own rule 2 (front +Z, top +Y). The vector is given, so the sentence is right, but a distance of 30 to the top plane from a component lying
   on it, no `flip` given, put it at y -30.
9. S129, S221, checked by hand: the arrow's tip and its distance from the edge (28.4 mm, to the edge's end) agree with the geometry; at 1:1 four views of
   a 120 x 90 x 60 block lay free on an A3 with a title block, and a fifth with no place was told so with a scale that fits.
10. A lesson: calls whose arguments do not depend on each other's results can go in one message, in order, also writes: about 300 calls here, up to 15 in
    a message, none dropped `BUSY`, as each takes 2 s or less on small parts.

Sorted into S325 (1), new; S323 (2), failed; S326 (3), new; S328 (4, 5, 6, 7), new; S327 (8), new; S317 (the opening lines), checked, held in part; S92 (the opening lines), a line. Held: S129, S221 (9); S312, S313, S314, S315, S264, S212, S176, S218, S225, S226, S319, S217, S213, S261, S157, S320, S316, S321, S324, S151, S322, S177 (the opening lines). Not filed (10): a lesson on sending calls together, no usage line of the items covers it.

**2026-12-24: scenario test of group 11 (S336, S339, S333, S325, S334, S186, S182, S326, S329, S331, S327, S330, S332, S335, S340, S341, S323, S328, S337, S338, S342)**

Build `0.1.0-sw2023-20261224-200437` (`ea411f4`), SOLIDWORKS 2023 SP3, one process started a minute before the first call, a system with a decimal comma. Small
parts and assemblies made for it, the numbers worked out by hand first. The first equation, `"W"` = 5.5mm in a new empty part, was taken (S92).

Held as each fix says: S336, S339, S333, S325, S334, S186, S182, S326, S329, S331, S327, S330, S335, S340, S341, S323, S328 (a) to (d), S338. Held as far as the
tools reach: S337 (equations, a table, a material and the older STEP import of decimal sizes read right after STEP exports, a wrong equation refused with its
own hint; the state itself was not made), S332 (the whole document's mass right after readings by body; a body selected by the user was not made), S342 (no
crash, no selection seen; nothing selected by hand). S186's virtual part, two instances with four mates, was made by one raw `MakeVirtual` call from outside
the server, as no tool makes one.

1. **`equation_set` refuses every equation in a part just imported from STEP or Parasolid and not saved, and the message sends the caller to a restart that is
   not needed.** `doc_open` of a part's STEP (AP203 and AP214, one solid each) or `.x_t`, then `"W"` = 5.5mm, also 60mm: `FEATURE_FAILED` "though the equation is
   valid ... SOLIDWORKS can come to refuse every equation, in a new part too, until it is restarted ... The state a STEP export leaves was looked for first ...
   it is not what is here, or it stayed". It is the document, not the process: new parts took the same equation just before and just after, in the same process.
   A forced rebuild and a second configuration did not help; `doc_save {mode:"as"}` did, the next `equation_set` was taken (two STEP parts, one of them with only
   an export between the import and the save). An IGES import and an assembly's STEP import, both unsaved too, took it at once. What sets them apart in the
   results: the refused ones have a title with an extension and no path (`X.SLDPRT`), the taken ones a title without (`X1`); that this is the cause is inferred.
   Bears on S92 (c): a session that imports a part and writes an equation reads it as that state. Wanted: the message names the save, or the import's result does.
2. **`model_export_all` drops what the export says of the number reading, a warning too.** After STEP packages of a part (twice) and an assembly the result has no
   word of the state being put back, where `model_export` to STEP said so each time; equations and the material held after it, so the cure ran. Read in
   the code, not run: `ReleaseService`'s `Add` keeps only `Details.Header`, so S336's warning (not put back, restart) and S338's (the file holds decimal commas)
   would be lost as well, and a bad file listed as good. S338's note counts the package as covered by sharing `ExportDoc`: the cure is, the words are not.
3. One appearance is given two colors. `material_set` says `colorRgb` [198, 193, 188] for polished steel and [211, 170, 33] for polished brass;
   `appearance_list`, `appearance_set` and `clear`'s `shows` say [165, 158, 150] and [165, 132, 0] for the same ones, and `clear`'s `removed` and `material_set`'s
   warning give [221, 232, 255] for a satin finish listed as [229, 234, 237]. Read in the code: the appearance's first color in one, its second in the other.
   A caller comparing the two reads a change that did not happen.
4. S341, small: with one body of three in brass, `model_mass` of the part gives `material` "AISI 1020" beside `densityKgM3` 7985.71, and `model_info` lists the
   bodies with no material, no word in either that a body has its own. The mass is right (0.0559 kg). `model_mass` of a body that has the part's material gives
   no `material`.
5. S7, met again by another tool: a `config_table` value of a global that made a bore wider than the block left two bodies, reported `ok` with no warning and no
   body count; `equation_set` gives `bodies` in its result. The table also gives `massKg` of a part with no material (density 1000) with no word (S328 (b)'s kind).
6. S85, met again on a member: `feature_delete {dryRun}` of a structural member lists its plane and profile sketch under `keptAbsorbed`; the real delete of the
   same kind of member removed both, with two warnings "which was not planned".
7. A part imported from Parasolid with no material reads a density of 1 kg/m³ (8.718E-06 kg for 8717.6 mm³), where STEP and IGES imports and a new part read
   1000. The warning gives the number, so the result is true; it looks like S72's state and is not (AISI 1020 then applied at 7900).
8. S331 / S329, small, beside a right volume line: a grid of 10 x 2 with one copy on the block says "instance faces at the expected positions: 33/75", though that
   copy has five faces: most likely faces that lie in the plane of a place off the block are counted as found. The warning's text reads "places 4, 5 formed
   nothing and is left out".
9. Small: `model_export_all` lists no reason for the flat DXF of a part that is not sheet metal, though its description says it does. After it ran on an assembly,
   `doc_close` of the assembly left its part open as a document of its own; before it the same close took the part along.
10. A lesson: with every document closed an emptied scratch folder could not be removed (`Device or resource busy`); opening and closing a file elsewhere in
    SOLIDWORKS released it, so it most likely keeps the last file's folder as its working folder.

Sorted into S343 (1), new; S344 (2, 9), new; S345 (3), new; S346 (4, 5), new; S347 (8), new; S7 (5), met again; S85 (6), met again; S92 (the opening lines), a line. Held: S336, S338 (2); S337, S332, S342 (the opening lines), as far as the tools reach, the rest on their own live tests; S339, S333, S325, S334, S186, S182, S326, S329, S331, S327, S330, S335, S340, S341, S323, S328, S5 (the opening lines). Not filed (7, 10): the result is true and warns, so it stands (7); a lesson on SOLIDWORKS keeping the last file's folder, no usage line of the items covers it (10).

**2026-12-25: scenario test of the release of S343 to S349**

Build `0.1.0-sw2023-20261225-081247` (`7486846`), SOLIDWORKS 2023 SP3, one process started just before the first call, a system with a decimal comma. Small parts and
assemblies made for it, the numbers worked out by hand first. The first equation, `"W"` = 5.5mm in a new empty part, was taken (S92).

Held as each fix says: S343 by `equation_set` (a block's STEP, its `.x_t` and a new part named "v1.2", all unsaved: taken, both titles named, the volume unchanged; a wrong
expression in a part named "v2.7" kept its own hint and the title), S344 (the reason for no flat DXF; an assembly of a plain and a sheet-metal part: each check names its
files, the flags the flat DXF sets are named, no part left open after the close), S345 (polished steel, polished brass, a satin finish and a color over it: one color in
`material_set`, its warning, `appearance_list`, `appearance_set`, `previous`, `removed` and `shows`; the first color in the library's files), S346 (0.0237 + 0.034 = 0.0577 kg,
8242.857 kg/m³; `config_table` of two rows warns once), S347 (10 x 2 with one copy on the block: -500 mm³, 5/5, 1 of 19; places 4, 5 "are", place 4 "is"; circular with one and
two empty places 5/5; a boss already there: 288 mm³, no warning), S348 (part, assembly and drawing of one name, twice: four files listed, the same four on the disk, `X_asm`
named), S349 (a screenshot and a pack of the part through `doc`: it closed with the assembly).
Not reached: S343 by `config_table` with a global's column. The column must be there first ("equation_set makes one"), and `equation_set` titles the document anew when it makes
it; no way was found by the tools to an unsaved document with a global and a dot in its title. That case rests on its live test, which sets the title itself.

1. S347 / S217, small, reported `ok`: the check's count of faces that coincide is too low. A 6 x 6 x 4 boss patterned four times, 10 apart, the last place holding the same boss
   already: "instance faces at the expected positions: 15/15 (...; 2 of them coincide with geometry already there)", where all five faces of place 4 were there before. Read in
   the code: the number is `placed.Total - placed.Matched`, the faces that did not match among the new ones, not those found on the old geometry; most likely the other three
   (the top, two sides) match because they lie in planes they share with the copies that formed. The same cause as S347 (a). The rest of the line is right.
2. S346 (b)'s kind in an assembly: with a part in it that has no material, `model_mass` of the assembly gives `massKg` 0.0087 at `densityKgM3` 1000 and `asm_bom` 0.008718 (also in
   the CSV that `model_export_all` writes) with no word that no material is set. `config_table` does warn, and by S328 (b) `model_mass` of a part.
3. `doc_new {template}` given a part file renamed to `.prtdot` (a copy of a saved `.sldprt`, no real template): "Created part from ...", but the document has the template file's own
   path and title, `access: owned`, so `doc_save` in place would most likely write over that file (not tried). The only sign is "Could not set the title", and with no `name` given
   there is none. A copy of SOLIDWORKS' own template in the same folder gave a new document with no path. Wanted: a new document that has a path is refused or warned of.
4. Small: the circular pattern says "1 formed nothing (off the body, ...)" where the linear one says "place 4 formed nothing": as a warning of its own it can be read as place 1,
   and which place it was is not told. That it is unnamed where the sense is not known is on record (S331's notes); in 3 x 90° with only the middle one empty it is place 2 in
   either sense.
5. Small: `model_export_all`'s check reads "2 model file(s): X, X" for a part and an assembly of one name; the extension would tell them apart, as the next line does.

Sorted into S352 (1), new; S353 (2), new; S354 (3), new; S355 (4, 5), new; S92 (the opening lines), a line. Held: S343 (the opening lines), its `config_table` case on its own live test; S344, S345, S346, S347, S348, S349 (the opening lines).

**2026-12-28: a floor layout, plain blocks and an enclosure assembly, drawn on three sheets**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. S80, met again, twice. A rectangle drawn about 14 mm from another block's edge ended flush with it, with a coincident relation; a rectangle nested 2 mm inside another merged with it. Reported `ok`. Workaround: a closed polyline and a shell, two features deleted first.
2. A closed `polyline` gets no horizontal or vertical relations where `rectangle` does, so four more `sketch_constrain` steps make it fully defined. Wanted: an option for them on axis-parallel sides.
3. A `feature_extrude` that failed left the sketch closed: the `sketch_finish` with discard after it found no sketch open, and the sketch's points stayed for the next one to snap to.
4. `config_table` with `$STATE@<first feature>` "suppressed": "reads 'unsuppressed' instead of 'suppressed'", its hint an equation, a design table or a relation. The likelier cause: the second extrude had merged into the first one's body and so depended on it. Made again with `merge:false`, the same call passed. The refusal was right and kept nothing; the hint could name a dependent feature.
5. `drw_dimension_add` between two straight edges of an assembly's view: "not compared with the geometry: no expected horizontal value is computed for a curve and a curve", on all 19 there; in a part's view the same kind is compared. All 19 values were right.
6. S10, met again: dimensions at two decimals with a comma (`1999,97`). No tool sets the precision; `vba_run` with `SetPrecision3(0, 0, 0, 0)` on every display dimension of the three sheets did it in one call.
7. `drw_note_add` warns of an overlap with the view for every label meant to stand inside it, 40 or so here, so a real clash is found only in the PDF. Wanted: the warning only for a note on model lines, dimensions or other notes. Nor does it say that a dimension's extension line crosses the text, which happened twice.
8. Missing: a sheet's rename (`drw_sheet_add` names a new one, the first stays `Sheet1`), and a leader on a note.

Sorted into S80 (1), met again; S65 (2), part (gg); S64 (3, 4), parts (z) and (aa); S359 (5), new; S10 (6), met again; S360 (7), new; S361 (8), new.

**2026-12-28: a four-sheet A3 drawing of a multibody part of extruded tubes and one plate, a laser DXF of the plate**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. `drw_table_add` kind hole, a plate body with 26 round holes and one cornered opening, the origin vertex and the face both given: "VERIFY_FAILED: The hole table doesn't match the holes: 27 row(s) for 26 hole(s); it was removed", the hint asking for what was given. Not found which row is the 27th; the opening is the likely one. The part had other bodies and the view showed one of them. Workaround: a general table by `vba_run` (`InsertTableAnnotation2`), its values typed, so it does not follow the model.
2. Missing: which bodies a view shows. `vba_run` with `View.Bodies` set to an array of the wanted bodies did it, on 10 views, and `drw_dimension_add` went on working in them, hidden bodies' edges included.
3. `drw_view_edit` kind break on such a view: reported `ok` ("break lines read back"), but the two zigzag lines are drawn at the whole part's middle, 60 mm beside the one body shown, off the sheet's edge in one view. Seen only in the PDF. Workaround: the view deleted, the body drawn whole and turned 90° (`View.Angle`).
4. In a view with hidden bodies `modelBoxMm` stays the whole part's; `boundsMm` follows the shown body. `drw_view_edit` move sets the centre of the whole box, so the shown body lands elsewhere.
5. Missing: a view's rotation, a dimension's text before and after the value (`4x`, "one wall, M6 rivet nut"), a horizontal broken leader, a general table. All by `vba_run` (`Angle`, `SetText`, `SetBrokenLeader2`, `InsertTableAnnotation2`). `SetBrokenLeader2` returned False and worked.
6. `drw_dimension_add`, `ENTITY_AMBIGUOUS` where two bodies touch, 7 times: the candidates carry the same pick point and no body name, so which is which is a guess. Either gave the right value. Wanted: the body in the candidate, and the one shown in the view preferred.
7. `drw_annotation_add` weld: "fillet a2, arrow side, all around" read back, but the PDF shows no fillet triangle, and the size's text about twice the height of the sheet's other text. Deleted.
8. A lesson: in `vba_run` a walk over the sheet's notes (`GetFirstView`, `GetFirstNote`) meets the sheet format's zone letters too, and a match on a note's text moved six of them; a zone letter moved shows the zone it lands in. Match by the note's name, from `drw_annotation_list`, which leaves the format's out.
9. `ExportToDWG2` of a selected face, by `vba_run`: False with no file when the alignment is passed as `Double()`, True when it is put in a `Variant` first and the views argument is an empty `Variant`. The DXF held 26 circles and 12 lines, all as the model's. Wanted: a tool, the flat face of a plain part to DXF (`sheetmetal_export_flat` is for sheet metal).
10. S10, met again: precision by `SetPrecision3`, as the entry before.
11. A drawing split in two later the same day. `drw_view_delete`, `part_derive` insert and `body_delete` keep_only held. Missing: a sheet's delete (`vba_run`, `SelectByID2` type SHEET, `DeleteSelection2`). After it, with one sheet left, that sheet's scale read 1:10 where it had been 1:5, the view's own scale unchanged; `drw_sheet_setup {scale}` put it back. Which step changed it was not looked for.
12. `drw_info` on a sheet that is not current: `titleBlockMm` missing, `formatBlocksMm` other figures, two notes more than the sheet has, or every position doubled (`drawableMm` [40,20,820,574] on an A3). Right again once the sheet is made current. Reported with no warning.

Sorted into S362 (1), new; S361 (2, 5, 11), new; S363 (3, 4), new; S364 (6), new; S365 (7), new; S65 (9), part (hh); S10 (10), met again; S366 (12), new. Not filed (8): a lesson on a walk by `vba_run`, not the server's.

**2026-12-28: fixed components moved out of one subassembly into a new one beside it, in an assembly of about 430 components**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. Held: `asm_insert` of 11 components at their old placements into a new assembly, the assembly inserted at the parent's origin, six mates deleted by `feature_delete` and made again by `asm_mate_add`, each right the first time. A nested component's face took `at` in the part's mm, and the other side the face id `asm_mate_list` had given before the old mate was deleted. Mass, centre of mass, inertia and 136 overlap pairs were the same before and after.
2. Missing: moving components from one subassembly to another, or up a level, with their mates kept. `asm_structure` forms from top-level components and dissolves whole subassemblies only. It took some 20 calls.
3. S149, met again: `asm_interference` on the parent, unfiltered: 136 pairs with boxes and full nested names, all with a hidden body on one side, read twice only to compare. The count and the total volume were enough. Wanted: a summary (count, total, pairs grouped by component), or hidden bodies left out.
4. `doc_rebuild {force:true}` on the subassembly left 39 of the user's documents dirty (S149 (c)), their files unchanged, so SOLIDWORKS asks to save each at the close. The plain rebuild of the parent after it reported none.

Sorted into S65 (2), part (ii); S149 (3), (c) met again; S194 (3), checked; S367 (4), new. Nothing to file (1): held.

**2026-12-28: a part opened read-only to look at it, SOLIDWORKS lost over COM twice within the hour**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. S109 and S231, met again: after 30 min with no call, `sw_status` said `NOT_CONNECTED`, "has left the COM running object table", SOLIDWORKS responding, its assembly saved, no dialog. It closed normally and was started again. `sw_connect` attached (new pid), `doc_open` readOnly of a multibody part answered right, and the next call, `view_screenshot`, about 10 s of other work later, failed with the same `NOT_CONNECTED`. So a fresh start does not hold the connection, even with one read-only document open. SOLIDWORKS was not started a third time; the task went on from the design docs.
2. S231's text held: it named the state and the way out, and nothing was retried in vain.
3. A lesson: SOLIDWORKS started by `Start-Process` from the session's shell hung on its welcome screen (over 3 min, 0.1 s of CPU in 45 s, no main window title). Stopped, and started through `explorer.exe "<sldworks.exe>"`, it was up in under 52 s. Once each, so the cause is not proven.

Sorted into S109 (1, 3), met again. Held: S231 (1, 2).

**2026-12-28: a frame part and three sheet-metal parts edited, four sheet-metal and five plain parts and two assemblies made, both put into an assembly of about 450 components**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. S303 (f), its proof: a cut reaching into two bends of a folded part. `feature_extrude` verified it, `model_review` said `flat_pattern`, "not checked: the part is folded", and `sheetmetal_flatten` then failed with "the flat pattern has rebuild error Flat-Pattern1: swSketchErrorExtRefFail; the part was set back". The cut's upright end crossed the bend at a slant; started just above the bend, with the part of it through the bend square, it flattened. The error names the flat pattern, not the cut or the bend. Wanted: a warning from the cut itself when it crosses a bend at an angle.
2. `sheetmetal_edge_flange` with three edges that meet at two corners: verified, with error 51 on the feature and a warning of 6 geometry faults. The warning's own way out (one call per edge, or per pair of opposite edges) held, five times on three parts, 0 faults by `model_check` and each flattened.
3. Held: `doc_open` of the large assembly warned that a part of the same file name, already loaded from another folder, had taken the place of the assembly's own, and said not to save. Closed with discard, the new part saved as another name (its open assembly followed), opened again: right. Without that warning the wrong path would have been saved.
4. `sketch_add` of a square rectangle warned that its sides were made equal; the second dimension was then refused, as said. No harm.
5. A slot from `sketch_add` has no relations of its own (tangents, equal ends): 5 to 13 steps of `sketch_constrain` a slot. Wanted: a slot that comes with them, or SOLIDWORKS' own slot entity.
6. S109: after the second restart of the day, started through `explorer.exe`, the connection held for the rest of the job, some 250 calls, the large assembly opened twice.
7. S149, bears on: `asm_interference {components:[one]}` now gives `whole: {listed, overlapping}` beside the filtered list, so the count against the baseline is read without the 136 pairs. That was enough here.

Sorted into S368 (1), new; S65 (5), (f) met again; S109 (6), a line; S149 (7), (c) a line. Held: S303 (1); S198 (2), closed; S211 (3), closed; S140 (4), closed.

**2026-12-28: drawings of two sheet-metal parts, two sheets each: the bent shape, and the flat pattern with bend lines, details and a bend table**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. Missing: dimensions on a flat-pattern view. `drw_dimension_add` with a vertex of the flat (`[-66, 1.5, 150.5]`) answered `ENTITY_NOT_FOUND`: it looks in the folded model, and a bend line cannot be named at all. All 24 dimensions of the flats and of their details went through `vba_run`: `SelectByID2` at the sheet position in metres, type `EDGE`, `VERTEX` or `EXTSKETCHSEGMENT` for a bend line, then `AddDimension2`. `AddVerticalDimension2` on two such picks returned nothing once and still made nothing listed; `AddDimension2` made it.
2. Missing: a view turned on the sheet. The flat came upright and ran off the A3 at 1:2; `View.Angle` by `vba_run` turned it.
3. After that turn `drw_view_detail` read the view's span from the folded part's box, not the flat's: [83.2, 143.5, 293.3, 256.5] for a flat that spans [46.7, 137.2, 293.3, 262.8]. A detail at the flat's left end was refused as "off the part". Another place of the same shape was used. `drw_view_add` gives the same folded box as the flat view's `modelBoxMm`.
4. Missing: a dimension to the sharp corner where two outer faces meet, the usual one on a bent part. A sketch point in the view by `vba_run` (`CreatePoint`, model metres from the model box's centre) and `AddDimension2` to it held.
5. `sheetmetal_export_flat` puts the bend lines on layer 0 with the outline, and says so; on a part whose bend lines came out solid it reported "no bend lines found" while two were in the file. A laser shop cuts what is on the layer. They were moved to a layer of their own by a script after the export. Wanted: a layer option.
6. Held: `drw_view_add {kind:"flat_pattern"}` with its bend notes, `drw_view_detail` on a turned view, bilateral tolerances on a drawing's own dimension, notes with their box and warnings.

Sorted into S369 (1), new; S361 (2, 4), new; S363 (3), new; S370 (5), new. Nothing to file (6): held.

**2026-12-28: a three-sheet drawing of a welded group of three sheet-metal parts, from a small assembly made for it, and two flat DXFs**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. `drw_view_delete` of a detail view: reported `ok`, "no longer listed", but its circle and letter stayed in the parent view. A new detail of the same letter then stood beside the old one. By `vba_run`: `SelectByID2` type DETAILCIRCLE and `EditDelete` took the letter, and the circle's sketch arc had to be deleted after it as a SKETCHSEGMENT. Seen in a screenshot and in the PDF only.
2. `drw_view_detail {scale:"3:1"}` on a parent at 1:2: right, but the radius on the sheet is then six times the circle's, and the view ran off the sheet. The warning said so after the view was made. Wanted: the size worked before, or in the tool's text.
3. `drw_dimension_add` in an assembly's side view, where a sheet's edge lies on another part's: radial, "needs a circular edge seen face-on; edge E154 is a curve", and angular, "needs two straight edges", on a true arc and two true lines. The same edges were taken by `vba_run` (`SelectByID2` at the sheet position, `AddDimension2`): R40, R10 and 75° right.
4. Met again from the entry on two sheet-metal parts of the same day: no dimensions on a flat-pattern view, no view angle, no sharp-corner dimension, the bend lines on layer 0. All by `vba_run` and a script. A dimension made to a sketch point comes as a driving one (black, `DrivenState` 2) and was set to driven.
5. A lesson: `SetText` with a prefix (`6x `) takes away the dimension's own Ø or R. The prefix must hold it: `6x <MOD-DIAM>`, `4x R`.
6. `doc_units_set` has no custom system, so an assembly's mass in kg took `vba_run`: `SetUserPreferenceInteger` 263 (unit system) to 4, then 259 (mass) to 3. With 263 at 5 (MMGS) the second returned False.
7. Held: `asm_insert` at given origins, `asm_interference` with touching pairs, `drw_view_section` on an assembly, `drw_view_add` flat pattern, its bend notes.

Sorted into S371 (1, 2), new; S359 (3), new; S361 (4, 5), new; S369 (4), new; S370 (4), new; S65 (6), (l) met again. Nothing to file (7): held.

**2026-12-28: a top assembly of 13 components split into an assembly of the machine and one of the machine plus its covers**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. `asm_component_set {visible:true}` on a hidden subassembly: "shown", `visible: true`, and `asm_component_list` the same, while 18 of its 59 children were still hidden one by one in the parent's display state. The next `view_screenshot` showed none of the subassembly, its visible children included, until a rebuild and `GraphicsRedraw2`. Found by the picture only. By `vba_run`: `GetChildren`, `IsHidden(False)`, `Visible = 1`, per configuration. Wanted: the count of children still hidden in the result and in the listing, and an option to show them all.
2. `asm_interference` on the whole assembly: 146 pairs in full, about 60 KB, where a count and a volume by pair of top-level components was the question (before and after a restructure). By `vba_run` with `InterferenceDetectionManager`: one line. Wanted: a summary option. Bears on S34, S149.
3. After a restructure the pairs move between files: 146 in the old top assembly became 71 there and 75 in the new subassembly, since pairs inside a subassembly are left out. The tool's own note says so, and the sum held to the mm3.
4. `ForceRebuild3` by `vba_run` on the top assembly marked about a hundred loaded, foreign parts dirty with no change to them. `doc_rebuild` was not tried in its place. A lesson: no forced rebuild of a top assembly that holds the user's open files.
5. Held: `doc_save {mode:"copy"}` of an adopted assembly, the copy's mass, inertia and mates equal to the source's with both open; `feature_delete` of 12 components with 27 mates; `asm_insert` at the origin, fixed; `config_delete`.
6. Later the same day, by `vba_run`: `GetDocumentDependencies2` (no search) on a closed assembly gave, for one component, the path of another file of the same name that was open, not the path the file holds. The stored one, right, was read from the file's own streams. A lesson for any tool that maps references: with a file of that name open from another folder, the answer is the open one.
7. `sheetmetal_base_flange` and `sheetmetal_edge_flange` (two edges in one call, 90 deg) held: both volumes equal to the hand figure to 0.03 mm3, the flat to 0.001. `doc_units_set` has no custom system, met again; read off a sibling part and set by `vba_run` (263 to 4, 259 to 3).
8. A fixed component moved by float, `asm_component_move`, fix: three calls, held.

Sorted into S372 (1), new; S149 (2), (c) met again; S367 (4), new; S356 (6), new; S65 (7), (l) met again; S224 (8), (b) met again. Nothing to file (3, 5): held.

**2026-12-28: a bought part in a small assembly replaced by a longer one, two sheet-metal parts resized for it**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. `doc_save {mode:"copy"}` on a saved part the user had open: refused `NOT_OWNED`, though a copy leaves the document unchanged, as the tool's own text says. The hint's way, `allowEdit:true`, adopts a file that is not to be edited. Workaround: the file copied on disk (it was not dirty), then `doc_open`. Wanted: `copy` allowed on a foreign document.
2. `asm_component_list {allLevels:true, name:"<sub>/"}` to find one child's name: 45 rows of path, rotation and box, some 20 KB. Wanted: a names-only option.
3. Held: `asm_replace {allInstances:true}` of two fixed instances (placement and fixed state kept), `equation_set` with a new global and three edge-flange lengths bound to it in one call, `sheetmetal_flatten` on and off after it, `model_measure` between two components inside subassemblies.

Sorted into S373 (1), new; S149 (2), (c) met again. Nothing to file (3): held.

**2026-12-28: a three-sheet drawing of a multibody part taken to its next revision, one sheet redone for a small part in two configurations, and a copy of it in another language**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. A view of a part's second configuration, made by `vba_run` (`CreateDrawViewFromModelView3`, then `ReferencedConfiguration` set to it while the part stood in the other), held its geometry at first: three dimensions on its slots read right. After a precision pass and `ForceRebuild3` it showed the other configuration's round holes, the slots' dimensions hanging, while `ReferencedConfiguration` still named the right one. `doc_rebuild {force:true}` left it so, "errors": []. Found in the PDF only. Workaround: the view deleted and made again with that configuration active in the part; it then held with the part put back to the first. Wanted: a tool for a named view with its configuration, and a check of the view's edges against that configuration.
2. Missing, met again: a named view of one's choice (`drw_views_standard` places a set), the bodies a view shows, a view's angle, a general table's text and rows, dimension text and precision. All by `vba_run`. A body added to the part is not in a view whose `Bodies` was set: the views had to be given the list again.
3. `drw_dimension_add` on a view of a configuration that is not the part's active one: the slot's edges `ENTITY_NOT_FOUND`, or "drawn at the same place", as it looks in the active one. By `vba_run`, `SelectByID2` at the sheet position and `AddDimension2`: right.
4. `sketch_add` kind slot gives four segments with no relation at all: 40 steps in two `sketch_constrain` calls for four slots, 3.2 s each, all held. Wanted: the slot's own tangents and equal radii made with it.
5. `drw_info` on the whole drawing gives every sheet though one was asked about; some 6 KB a call on three sheets. Wanted: a sheet option.
6. A lesson: `model_export` to PDF and a look at it after every rebuild, not only at the end: point 1's view was right when it was dimensioned and wrong one call later.
7. Held: `doc_save {mode:"copy"}` of a drawing, its views, body lists and configurations kept in the copy; `asm_component_set {configuration, configs:"all"}`; `drw_annotation_edit` text of long notes; a new cut suppressed in the other configuration, with the warning saying so.
8. Later the same day, the same drawings: `drw_center_marks` on one view with three holes face-on gave `added: 0` and its long-session warning; the same call again, one call later, added all three. No restart was needed: one repeat before the restart the hint asks for.
9. `drw_note_add` with `heightMm` gave, for two notes at the top left and the right of the sheet, one and the same `extentMm` in the title block, and warned that they overlap it and each other. The PDF shows both where `atMm` put them. Likewise `drw_annotation_edit` move warned of an overlap from a box that still reached up to the note's old top.
10. Point 1's workaround held: the new view made with its configuration active in the part, `drw_dimension_add` then right on it too (point 3), and the view kept its holes after the part went back.

Sorted into S361 (1, 2, 10), new; S10 (2), met again; S369 (3, 10), new; S65 (4), (f) met again; S149 (5), part (d); S377 (8), new; S360 (9), new. Not filed (6): a lesson on looking at the PDF after each rebuild. Nothing to file (7): held.

**2026-12-28: a turning drum, a sliding drawer and five hinged doors given motion mates, made flexible two and three levels up**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. A limit angle mate with its nominal at its own lower limit (40, limits 40..140) could be made so, but once moved off it could not be set back: `dimension_set` "SOLIDWORKS rejected 40 deg ... as invalid". By `vba_run`, `SetSystemValue3` changed nothing and raised no error. Rounding, by the look of it: with the limits at 39.99 and 140.01 (`ModifyDefinition`) every end pose is accepted. A limit distance at 0 and at 550 had no such fault. Wanted: `asm_mate_add` widens an angle's limit by a hair, or says so.
2. Reported `ok` while wrong: a limit angle whose range starts at 0 between a door's face and a fixed plane solved to the other side (the door inward) on a change of configuration, `inError: 0`, `model_review` clean. Found by the component's box only. Workaround: a reference plane in the part tilted 40 deg, the range 40..140, clear of 0 and 180.
3. `asm_component_move` moved a mated component 100 mm against a coincident mate, and lock mates to it then held the wrong relative place. `DragOperator` by `vba_run` (Drag, DragAsUI, each mode) likewise does not solve mates. A lesson: neither is a test of a mechanism's motion. Wanted: a tool that drives a mate through its range and reports the boxes, collisions and which components followed.
4. From a parent, a flexible subassembly's limit distance could not be exercised: every member moved together by `Transform2`, then a rebuild, all went back to the mate's nominal. A free rotation (a concentric mate, no angle) set the same way held. Wanted: the driving mate of a flexible child set from the parent.
5. `asm_mate_list` shows `minDeg`, `maxDeg` and the nominal: S111 held. `constrained` reads `fully` for a component on a limit mate, S62 (c), so a movable part and a fixed one read alike. Wanted: a mark that a limit mate is among its mates.
6. `asm_component_set {configs:"all", flexible}` is refused, `flexible` being for this configuration only: a call and a `config_activate` per configuration. Clear error. Wanted: `flexible` with `configs:"all"`.
7. `doc_rebuild {force:true}` marked about 60 loaded foreign parts dirty with no change to them; it was done here once and avoided after.
8. `sw_status` listed all of those 60 dirty documents in full, some 18 KB, though only the busy state was asked. Wanted: a short form.
9. Held: `flexible:true` three levels deep, the parent's 27 mates none in error; `ref_axis` and `ref_plane` in a part open under its assembly; `dimension_set` on several mates in one call, per configuration.
10. Missing, for leaving only the main assembly open at the end of a job: neither `doc_list` nor `sw_status` says which documents have a window of their own and which are only loaded by an assembly (166 loaded, 1 with a window, read by `vba_run`, `ModelDoc2.Visible`), and `doc_close` takes one document a call. Wanted: a `window` field and filter in `doc_list`, and `doc_close` taking a list, or "every saved document this server opened but these". `doc_close` was not tried in this job.

Sorted into S374 (1), new; S375 (2), new; S376 (3, 4, 5), new; S65 (6), part (jj); S367 (7), new; S149 (8, 10), parts (f) and (e). Held: S111 (5), closed. Nothing to file (9): held.

**2026-12-29: two large assemblies read for a baseline, and 70 sheet-metal parts exported as STEP and flat**

Build `0.1.0-sw2023-20261225-081247+7486846`. All read only.

1. `model_export_all` on an assembly of about 120 components lost SOLIDWORKS after 163 s and 43 files. After the restart `sw_status` went on listing two `pendingPreferenceRestores` (Integer 75, original 203; Integer 230, original 0) through a new process and many later exports. Read by `vba_run`, both preferences stood at their originals: the list was stale, nothing was left to restore. Wanted: the pending list checked against the new process and cleared, or restored.
2. `asm_bom` gave every configuration of one part the active configuration's mass: three configurations all 0.376 kg, their volumes 48 202, 92 242 and 123 098 mm3. Reported with no warning.
3. `sheetmetal_export_flat` and `model_export_all` said "no bend lines found" on flats that have bends, and the DXF has no layer to tell a bend line from a cut. S370, met again.
4. `asm_component_list {name:"<subassembly>/"}` without `allLevels` returned 0 components and no warning, though the parameter's text gives that form for a subassembly's children.
5. `asm_component_list {allLevels, unconstrained}` took 68 s on 440 components, past its 50 s limit: it completed late and its result was lost. 44 s on 388.
6. `asm_interference` with one component named costs the whole assembly's detection each call, 10 to 21 s: 13 calls for what one call could give, grouped by component. 75 pairs with hidden bodies came as one very long answer. Wanted: a summary by pair.
7. On the large assembly the interference result did not say that pairs inside a subassembly are left out; on a smaller one its `checks` did. Five real overlaps inside a subassembly were found only in its own file. S152 and S268, closed, bear on it.
8. SOLIDWORKS' private memory rose from 1688 to 2988 MB over some 20 small files opened and closed one at a time, none left open.
9. Held: `model_export_all` on a read-only subassembly, every STEP and flat in one call; `config_activate` on a read-only document.

Sorted into S399 (1), new; S400 (1, 8), new; S378 (2), new; S370 (3), met again; S398 (4), new; S397 (5), new; S149 (6), (c) met again; S391 (7), new. Nothing to file (9): held.

**2026-12-29: a hinged mechanism of six swinging parts, milled and bent parts, a bought box with a door, and a read-only check of a machine**

Build `0.1.0-sw2023-20261225-081247+7486846`. Six sessions' work one after another.

1. `asm_component_move` on a part held by a limit angle verifies the new place, and the next `doc_rebuild` puts it back to the mate's nominal (warned). `dimension_set` on the mate's dimension moves it. S376.
2. No tool moves a child of a flexible subassembly from the parent. Workaround met three times: a temporary angle mate in the parent, `dimension_set` back, `feature_delete`; three calls more each. S376.
3. `asm_mate_add` concentric between two reference axes fails with status 0, though its hint allows axes; between round faces it works.
4. `asm_component_list` reads `constrained: fully` for a part a limit angle still lets swing. S376.
5. `sheetmetal_base_flange` (3 mm, R3) in a file whose former sheet-metal features (R1.5) had been deleted: VERIFY_FAILED "reads bend radius 1.5 mm, not 3 mm", rolled back; the same call again, with `keepOnFailure`, read 3 mm and verified.
6. Reported clean while not: `asm_interference` listed neither a 0.02 mm3 overlap nor, with `includeCoincident`, faces 0 to 0.00002 apart; `model_measure` between the two components showed them.
7. `feature_chamfer {type:"angle_distance", distanceMm:1, angleDeg:20}` on a bore's edge took the 1 mm along the end face and 0.364 along the bore, the reverse of a lead-in. The side can not be known before the call; the result's leg check names it. Made again with `flip:true`. S159.
8. `feature_chamfer {edit}` can not change the type: a `distance_distance` chamfer asked for `type:"equal"` is refused; two equal distances do it.
9. `equation_set` that leaves a chamfer unable to rebuild keeps the value and names error 51 "ExtRefFail"; the cause was two chamfers wider than the wall, not a lost reference. S179.
10. `sketch_add`: two nested rectangles 1.2 apart in one call, the second snapped onto the first's corners (warned), S80; four circles overlapping in pairs gave contours `invalid`; a circle drawn on the origin gets no centre relation, a polygon does.
11. `sketch_constrain`: coincident of a line with a reference axis is VERIFY_FAILED, a sketch point with the axis works; `fix` on a 3D sketch's spline tangent to fixed lines over-defines, and with only its through-points fixed the sketch reads under-defined; `fix` on a 3D sketch's point needs `type:"sketch_point"` beside `at`.
12. `feature_hole` and `sheetmetal_bend` leave their own sketches under-defined: an edit, a constrain and a finish each. `feature_hole`'s countersink for M4 takes 9.2 from the table with no input for another.
13. The volume check of a cut was 0.2 % off on a thin lens-shaped spot-face.
14. Wasteful: each `asm_mate_add` result repeats both components whole, over about 40 mates; `asm_component_list` with a prefix gives 34 to 60 full rows where names and boxes would do. Wanted: a batch of mates in one call, a short row. S149.
15. `asm_interference` naming a top-level subassembly gives no note that its inner pairs are left out; naming a nested one does.
16. `sheetmetal_flatten` gives no flag for a corner where two bends touch with no relief: the flat reads as clean.
17. Held: `sheetmetal_flatten` on read-only files (15 parts, folded back); `part_derive` mirror; `asm_insert {fixed}` at a worked place; a free rotor turned by `asm_component_move` about a point, the rebuild listing what turned along; `doc_rebuild` on a read-only document.
18. A limit mate inside a flexible subassembly, point 2 met a fourth time: a temporary angle mate that was refused still left the subassembly posed, and was used so. S376.
19. A component pattern outlived `deleteChildren` when the component it patterned was deleted.

Sorted into S376 (1, 2, 4), met again; S413 (3), new; S384 (5), new; S390 (6), new; S64 (7), (j) met again; S65 (8), part (mm); S179 (9), (e) met again; S80 (10), met again; S65 (10), (gg) met again; S408 (11), new; S65 (12), part (ll); S64 (13), part (bb); S149 (14), part (g), (c) met again; S391 (15), new; S389 (16), new; S381 (18), new; S414 (19), new. Nothing to file (17): held.

**2026-12-29: mates re-made in an assembly with a turning part, and its motions tried through two assemblies above it**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. `asm_mate_add` of a trial angle mate onto a part two or three levels down in flexible subassemblies was refused as over-defined and rolled back though the part was free. With `keepOnFailure:true` it listed no error and `dimension_set` turned the part. One level down it is accepted at once. S376.
2. An angle mate between two children of one flexible subassembly failed with a bare "status 0", no cause given.
3. `dimension_set` cannot take a distance mate across zero; a distance at exactly a limit mate's end stuck at another value with no mate in error, 1 mm inside worked.
4. No tool poses a child of a flexible subassembly: each trial cost a mate, a rebuild and a close without saving. S376.
5. `asm_interference` in a top assembly gives the whole count but not the other pairs: finding 2 new pairs took one call a suspect. Wanted: a compact list of pair names.
6. `asm_component_list` with `allLevels` on 50 parts returns a very long answer; a choice of fields (name, origin, flexible, constrained) would save most of it. S149.
7. The two pending preference restores (Integer 75 and 230) are listed still, through one more process.

Sorted into S381 (1, 2), new; S374 (3), a line; S376 (4), met again; S149 (5, 6), (c) met again; S399 (7), new.

**2026-12-29: a panel of bought valves and regulators as envelopes with swept links, put through three assemblies**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. `dimension_set` returned no error on a mate that stayed "not satisfied" and moved nothing; only the rebuild and the part's origin told.
2. A trial angle mate onto a part three levels down never turned it, `keepOnFailure` or not; two levels down it did. With the wrong plane pair it turned nothing and named two innocent mates as the conflict. Way round: the part posed in its loaded subassembly, that set rigid in the parent, read, all closed unsaved. S376.
3. `sketch_add` in a 3D sketch: an arc snapped its end onto another arc's centre, 35 mm off (warned), and the sweep then refused two chains. Lines first and arcs last avoided it.
4. `material_list` finds nothing for "Silicone" though "Silicon Rubber" is there.
5. `sw_status`, and `doc_list` with `owned,dirty`, list every owned clean part too: a long answer with a large assembly open.
6. `doc_open {readOnly:true}` on a file already loaded as a component gives it as foreign and dirty; it closes only after its parent.
7. SOLIDWORKS stood at 5.3 GB private 25 minutes after a start, after part work and one large assembly.

Sorted into S382 (1), new; S381 (2), new; S80 (3), met again; S416 (4), new; S149 (5), (f) met again; S403 (6), new; S400 (7), new.

**2026-12-29: two read-only checks of an assembly with swinging parts, and a moulded pocket and a port redrawn between them**

Build `0.1.0-sw2023-20261225-081247+7486846`. Three subagents' work.

1. `asm_mate_add` of an angle mate onto a part inside a flexible subassembly answers "over-defined, rolled back", yet the part stays at the new place. Good for a trial, wrong as a report. Met by all three. S376.
2. An angle mate between two parts of one flexible subassembly fails with "unknown error (status 0)". `asm_component_move` cannot move such a part. S376.
3. A document opened `readOnly` refuses `dimension_set`, so a motion trial needs a copy of the assembly saved elsewhere.
4. `asm_interference` leaves a read-only document marked dirty.
5. `asm_interference` warns for each pair whose overlap body differs by 0.002 mm3 or less, some with both figures printed equal ("measures 3.05, reports 3.05"): 24 such warnings in two calls. A tolerance would do.
6. `sketch_delete` of a segment drops its dimension's equation with no warning; the part's second set of sizes showed it.
7. `sketch_constrain` cannot make a dimension of 0.
8. `asm_mate_list` has no filter by name: 63 mates come whole. `asm_component_list` with `name` for one top-level component took 39 s on 383 components and 12 s on 435, and has no short form where one flag was wanted. S149.
9. A flexible subassembly's child places stay stale in each parent until that parent is rebuilt and saved.
10. Held: six limit-angle mates driven by one `dimension_set`, moved and read back; `model_measure` between nested components; a read-only open, rebuild and close that left the file untouched.

Sorted into S381 (1, 2), new; S376 (3), met again; S394 (5), new; S86 (6), (b) met again; S65 (7), part (oo); S149 (8), part (h), (c) met again; S380 (9), new. Not filed (4): decided in S251 (closed), the flag of a read is named, not cleared. Nothing to file (10): held.

**2026-12-29: two clamped hoses as sweeps, with their posts and fittings, put through four nested assemblies**

Build `0.1.0-sw2023-20261225-081247+7486846`.

1. `sketch_constrain` on a point given by `at` in a 3D sketch needs `type:"sketch_point"`; fixing a 3D line or arc leaves its free end points under-defined, so the ends are fixed too.
2. `asm_component_list` with a nested name and no `allLevels` returns nothing and does not say why.
3. An angle mate on a part inside a flexible subassembly, measured to the parent's plane, moved nothing where the hinge is tilted to that plane. S376.
4. `sheetmetal_export_flat` on a read-only part marks it dirty (it says so).
5. Closing an assembly opened read-only reports subassemblies closed "with changes NOT saved" though nothing was edited: only a pending rebuild.
6. One `doc_open` of a large assembly gave "file not found" for a component; opened again after the save it did not.

Sorted into S408 (1), new; S398 (2), new; S376 (3), met again; S404 (6), new. Not filed (4, 5): said in the result (4); decided in S251 (closed), a read's rebuild is kept as a change (5).

**2026-12-29: six swept hoses in one part with their clamp blocks, put through three assemblies, and a read-only check of the whole**

Build `0.1.0-sw2023-20261225-081247+7486846`. Two subagents' work.

1. `asm_mate_add`: a distance mate on a child of a flexible subassembly was reported "created and solved without errors" while the mate showed warning 51, not satisfied. The part's origin told.
2. `asm_mate_add` of an angle or coincident mate on a child two flexible levels down is refused as "over-defined" and taken back, yet the pose stays. Good for a trial, wrong as a rollback. `dimension_set` on the angle mate already there, then `doc_rebuild`, turned the part in the proper way. S376.
3. A distance mate added without `flip` often landed on the wrong side and was made again; for a nested part `flip` true and false landed on the same side.
4. `sketch_add` lines and polylines come without horizontal or vertical relations, and a circle at the origin without a coincident one: the relations cost calls of their own.
5. `asm_component_list` with `unconstrained` and `allLevels`, on an assembly nested two deep, ran past the 50 s limit (58 s) and finished late. S149.
6. `asm_interference` on a large assembly returns every known pair of a bought set, about 50 000 characters a call: no way to give it a list of pairs already known. The check read one component a call for that reason alone.
7. `sw_status` lists every loaded document of a large assembly: a long answer for a question about memory.
8. Held: `model_export` to STEP from an assembly open read-only, for trials outside; a nested part's place has to be composed from its parents' by hand.

Sorted into S381 (1 to 3), new; S65 (4), (gg) met again; S397 (5), new; S149 (6, 7), (c) and (f) met again. Nothing to file (8): held.

**2026-12-29: a shared bought part redrawn, two camera portals tied, a frame's plate cut and a removal path tried, through four nested assemblies**

Build `0.1.0-sw2023-20261225-081247+7486846`. Four subagents' work.

1. `asm_mate_add` of an angle mate onto a part nested in a flexible subassembly turned the WHOLE subassembly until a forced rebuild. It warned, but every read in between was false. S376.
2. The same kind of mate, to a plane of the top assembly, was refused as over-defined against one plane and accepted against the perpendicular one in a fresh open. After the refusal later mates failed too, until the file was opened again. The refused one still left the part at the asked angle, and said so ("Not back where it was"). S376.
3. Suppressing a component whose children wait for a rebuild opened the modal "Save Modified Documents", which blocked every later call until it was cancelled.
4. `asm_interference` has no way to leave out components or hidden bodies: a copy overlapping its original gave 60 to 100 pairs, and naming a bought set as an obstacle returned its 73 hidden pairs. Way round: a scratch assembly of the parts that stay, the moving part alone named.
5. `doc_activate` on a subassembly the server itself had loaded makes it a document of its own: it stays open after its parent closes, and `doc_close` refuses it as not owned, with `allowEdit` too. It could only be saved, then closed.
6. `asm_component_list` with `allLevels` and a name filter over a nested subassembly timed out (82 s, finished late); with the full path to one part it answers. S149.
7. `asm_mate_list` with limit 1 still returns the whole's `inError`: the cheap health check. It has no filter by component.
8. `asm_interference` and `config_activate` on a read-only assembly set its save flag. After a parent's rebuild, subassemblies saved a moment before read dirty again with nothing changed.
9. `material_set` replaces an appearance set before it, with no word: the colour goes on after. Met by two sessions. S192.
10. `config_table` does not read equation-driven dimensions of configurations that are not active.
11. `sketch_add` takes automatic relations to model vertices, edges and planes unasked; one was deleted and made again.
12. SOLIDWORKS' private memory grew from 213 to 4618 MB over about 25 opens and closes, and fell only to 4241 with nothing open.
13. Held: `doc_rebuild` names mate errors inside subassemblies by component; component to component `model_measure` gave the nearest parts and matched the figures by hand.

Sorted into S381 (1, 2), new; S295 (3), met again; S149 (4), (c) met again; S403 (5), new; S397 (6), new; S149 (7), part (h); S367 (8), met again; S410 (9), new; S412 (10), new; S80 (11), met again; S400 (12), new. Nothing to file (13): held.

**2026-12-29: a bent bracket, a catch box and funnel, a drawer's front and cable runs, put through four nested assemblies and driven to both ends**

Build `0.1.0-sw2023-20261225-081247+7486846`. Three subagents' work.

1. `sheetmetal_base_flange` of 3 mm that failed in a part whose sheet bodies are 1.2 was rolled back, but left the part's sheet thickness at 3, which broke the first body. Setting that dimension back cured it. The rollback reported nothing.
2. `dimension_set` with `doc` a subassembly opened under a parent sets the configuration last active in the subassembly's own window, not the one the parent shows: it reported the value set and the parent did not move. `config_activate` on the subassembly first. S376.
3. The same pose is carried into the parent's other configuration at that one's next rebuild, and the subassembly stays open, posed and unsaved, after the parent is closed with discard: each has to be closed with discard too. S376.
4. A mate in a flexible subassembly is posed only from the subassembly's own dimension: `asm_component_move` refuses the child, and a temporary mate in the parent was refused each time. S376.
5. `asm_mate_add` refuses a limit distance with a negative minimum. Way round: a datum plane behind the part, the limit counted from it.
6. `sheetmetal_flatten` fails on a part with several flat patterns. Way round: unsuppress each flat pattern alone, `body_list`, back.
7. A feature made with one configuration active came in unsuppressed in the others: the feature calls have no "this configuration only". `config_table` with `$STATE@` for every feature in every row cured it.
8. `sheetmetal_bend` refuses a bend zone with tapered ends. It leaves its sketch undimensioned.
9. A base flange made after the sheet metal of the part was deleted read the old bend radius the first time, the right one the second.
10. `ref_plane three_points` leaves its 3D sketch's points free, to be fixed in a second step; a profile of fixed 3D segments still reads `under` after a `fix` on all of them.
11. `asm_component_move` returns the whole component each time and has no batch of moves; `asm_component_list` with a prefix gives every nested part, with no depth limit. S149.
12. `appearance_set {clear:true}` looks at the active configuration only.
13. Held: one unnamed `asm_interference` in a scratch assembly read four moved parts at once in about 4 s; `config_table` with `$CONFIGURATION@component` and `$STATE@mate` in one call set a second pose of an assembly; `asm_component_set` in one configuration warned that the other kept its value.

Sorted into S385 (1), new; S382 (2), new; S376 (3, 4), met again; S65 (5), part (nn); S386 (6), new; S65 (7), part (kk); S388 (8), new; S65 (8), part (ll); S384 (9), new; S408 (10), new; S149 (11), part (g), (c) met again; S411 (12), new. Nothing to file (13): held.

**2026-12-29: a read-only check of a large assembly, and flat sheets rebuilt as folded pans with several configurations**

Build `0.1.0-sw2023-20261225-081247+7486846`. Two subagents' work.

1. `dimension_set` shortened a base flange's profile, and an edge flange on it kept its old length, its own profile sketch not following the edge. The call and `model_review` both read clean; only the box and the flat's size showed it, after a save.
2. Bends made with one configuration active leave their bend sub-features suppressed in the others: folded reads right, the flat stays part folded. `sheetmetal_flatten` warns, `model_review` lists it as info only.
3. `sheetmetal_bend` reports VERIFY_FAILED on a second bend of a tab that already leaves the face, though the geometry is right. Way round: `keepOnFailure`, then the box.
4. After a sheet-metal part's features are deleted, the first new base flange at another gauge reads the old bend radius and rolls back; the same call again works. Seen on two parts.
5. `model_review` keeps saying "needs a rebuild" on parts with several configurations, straight after a forced rebuild with no error.
6. `sheetmetal_flatten` on a read-only part of several sheet bodies fails its own check ("did not become unsuppressed"). Way round: STEP out, unfolded outside.
7. Fourteen `asm_interference` calls queued on a large assembly: ten were dropped as busy after 120 s. With `includeCoincident` one takes about 49 s, without about 10.
8. On a large assembly SOLIDWORKS warns that lightweight components "may be skipped" in an interference run; the result does not say which were.
9. A pose of a flexible child is refused on an assembly open read-only, so a read-only check cannot read a mechanism's other end. S376.
10. `vba_run` was used once to read a reference plane's normal: no other call was found for it.
11. Held: `model_export` to STEP from a read-only assembly, for hundreds of poses outside.

Sorted into S383 (1), new; S387 (2), new; S388 (3), new; S384 (4), new; S395 (5), new; S386 (6), new; S396 (7), new; S392 (8), new; S376 (9), met again; S65 (10), part (pp). Held: S278 (7), in part. Nothing to file (11): held.

**2026-12-30: sheet-metal parts made and redrawn, put through an assembly of some 90 components and a larger one that holds it flexible, and ways out read in scratch assemblies**

Build `0.1.0-sw2023-20261225-081247`. Four subagents' work, one after another.

1. S109, met again: about a minute after a save, a forced rebuild and an `asm_interference` that all answered, every call gave `NOT_CONNECTED`, SOLIDWORKS' window alive. Only ending the process and starting it again helped.
2. Reported clean while wrong: a FIXED component moved in a subassembly's own file kept its old place in the parent that holds the subassembly flexible, also after a forced rebuild of the parent, with no warning; the part's origin told. More than the stale places of 2026-12-29, which a rebuild and a save of the parent cured. Way round: the subassembly set rigid, then `flexible:true` again, in each configuration of the parent. New fixed components put into the same subassembly came in at the right place in both configurations with no such turn. No open item has it; S376 is the nearest.
3. That turn has a price: `asm_component_set {flexible:true}` after rigid takes the poses of the subassembly's file and drops those the parent held, with no warning. A way to set them again, new for S376 (b): with the subassembly open and in the configuration the parent shows, `dimension_set` on its limit mates moves the flexible instance in the parent at once; the parent is saved, the subassembly closed with discard. The poses held after a restart of SOLIDWORKS. With another configuration active there it reports `ok` and nothing moves in the parent (as on 2026-12-29, met once more).
4. A fixed component floated, moved by `asm_component_move` and fixed again moves in the active configuration only, and the result does not say so: the other configuration keeps the old place. No `configs` choice. Beside S358, the same silence in `asm_insert`, and S65 (jj).
5. `doc_open` warns "file not found" and names no file: two sessions, on one assembly and on what holds it. All its components resolved, `model_review` was clean, a rebuild and a save did not clear it. The paths stored in the file were read by a script: every part and appearance in use was on disk, the missing ones only history. Three removed parts put back at their old paths for a trial did not clear it either. Wanted: the file's name in the warning. A case for S356. `doc_pack` could not be used to look for it in the temp folder, refused there by design (S176).
6. `asm_interference` warns that lightweight components "may be skipped" (as on 2026-12-29); a control pose against a lightweight part did hit. `model_measure` refuses a lightweight component; a second copy of the part put in by `asm_insert {like}` could be measured.
7. `model_review` on a large assembly lists every lightweight component, some 200 lines. S149's kind, a tool not named there.
8. `asm_interference` on an assembly that holds a part with two bent configurations rebuilds everything first at each call, as that part always "waits for a rebuild": 47 s for 25. S180, closed, cured this for a flexible subassembly and for derived parts; this is another source.
9. Calls sent in one batch behind `asm_interference` runs of 36 to 40 s each were dropped `BUSY` after 120 s (S278's wait), but the `config_activate` later in the same batch still ran. So a batch can lose its reads and still change the configuration: read which one is active before the reads are sent again.
10. A reference axis on a cylinder's face, in a part whose two configurations have that cylinder at different places, was right in the part's own file in each; in an assembly the second configuration's axis stood where the first one's is, 19.5 off. The mate to it was refused, rightly. A mate to the hole's face held.
11. Reported `ok` while wrong: `sketch_constrain` coincident to `{name:"origin"}` in an edge flange's profile sketch took the model's origin, not the sketch's, 1.5 off, and moved the profile. A vertical dimension from the origin put it back. Beside S96.
12. S370, met again, both halves in one result of `sheetmetal_export_flat {bendLines}`: "bend lines" among the contents and "no bend lines found" among the checks. They were there, on layer 0 with the outline. Moved to a layer of their own by a script.
13. S369 (a), met again, with a way that needs no `vba_run`: on a flat-pattern view `drw_dimension_add` refuses the flat's coordinates with `ENTITY_NOT_FOUND`, but takes the FOLDED part's coordinates. The message says nothing of it.
14. After round holes of a part became open slots, a dimension in its drawing's flat view went over to the slot on the other side with no word (20 read 281), and another moved across the sheet. Only the picture showed it. Deleting it moved a neighbour (warned). No open item seen.
15. S192, met again with a library appearance: `material_set` replaced the one on the part by the new material's own (a powder coat became polished steel, a matte rubber glossy), and warned only of the colour it kept. `appearance_list` after it, then the appearance set again.
16. `ref_plane` on an angle plane needed `flip` about every other time; the normal in the result shows it, nothing tells it before the call.
17. SOLIDWORKS' memory, as on 2026-12-29: at 5.2 GB, with 0.5 GB free, it was ended by its process id with all saved, which left 166 lock files to delete; it was restarted twice more for memory in the next job, closed from its own window once the scratch assemblies were closed one by one.
18. Held: a scratch assembly with the whole standing machine in it as one rigid component. Unfiltered, `asm_interference` lists the moved copies' pairs only; with one component named, twelve poses of a part were read in two calls; with the machine named, the copies' pairs with each other stay out. One `fix` step naming all segments defined a whole blank's sketch.

Sorted into S109 (1), met again; S380 (2, 3), new; S382 (3), new; S376 (3), met again; S405 (4), new; S404 (5), new; S392 (6), new; S149 (7), part (i); S395 (8), new; S396 (9), new; S406 (10), new; S407 (11), new; S370 (12), met again; S369 (13), (a) met again; S409 (14), new; S410 (15), new; S65 (16), part (pp); S400 (17), new. Held: S278 (9), in part. Nothing to file (18): held.

**2026-12-30: sheet parts of a large assembly mended to a shop's limits, then its bought parts drawn in several bodies in place of boxes**

Build `0.1.0-sw2023-20261225-081247`. Two subagents' work, one after another.

1. `doc_open` of a large assembly that had been opened and closed once in the same SOLIDWORKS session ran 12 minutes on one core and did not end; on a fresh SOLIDWORKS the same call took 14 s. `sw_status` told it well. After the process was ended it went on listing a pending preference restore (integer 230) that later calls did not clear.
2. A `sheetmetal_base_flange` at a new gauge after the part's sheet features were deleted, met again (as on 2026-12-29, point 4).
3. `sketch_add` with a rectangle near model edges came out 1 to 1.4 off by snapping, and warned; closed polylines at the same places did not. S80's kind.
4. `asm_mate_list` has no filter: 25 KB to learn that no mate is in error. A choice of only those in error would do.
5. `BUSY` after 120 s, met again: of several `asm_interference` calls sent together, about 40 s each, the fourth and a read behind it were dropped. No more than two at a time went through.
6. After a component is replaced and the assembly saved, twice, the old file's name still stands as text in the saved file, though no component uses it and it opens with nothing missing. A text search for a file's users before deleting it then names a user that is none. No call here answers "which files on disk use this one".
7. Ending SOLIDWORKS' process left 44 lock files of an assembly that was open, met again (2026-12-30, point 17 of the entry above).
8. Held: `asm_bom {levels:"parts"}` gave every part file with material and mass in one call; one `model_export` of an assembly to STEP gave every part by name and configuration, against three calls a part; `readOnly` opens and closes left no file touched.

Sorted into S401 (1), new; S399 (1), new; S384 (2), new; S80 (3), met again; S149 (4), part (h); S396 (5), new; S356 (6), a line; S400 (7), new. Held: S278 (5), in part. Nothing to file (8): held.

**2026-12-30: thirteen bought parts drawn in several bodies in place of boxes, ten files renamed with their users open, in an assembly of some 570 components**

Build `0.1.0-sw2023-20261225-081247`. One subagent's work.

1. `body_move` with a rotation: the axis it reports is not the one asked for, and it ends `VERIFY_FAILED` although the body stands right.
2. `feature_extrude`: a boss that ends inside other bodies gives a false "no cap face".
3. `feature_mirror {features}` fails on a feature made with `merge:false`; `bodies` works.
4. `appearance_list` stops at 60 looks with no way to ask for the next, and skips lightweight parts, so each subassembly had to be opened by itself. An offset or a filter by component is missing.
5. `asm_interference` for one component that is in most of the pairs returns all 75 in full, about 50 000 characters: a count only, or a limit, is missing. `model_review` lists each lightweight part as an issue, met again.
6. `asm_interference` warns that lightweight parts may be skipped, yet lists pairs with parts it calls lightweight (as on 2026-12-30, point 6 of the entry on some 90 components).
7. Its forced rebuild leaves the loaded parts dirty, and it goes on saying that the same parts wait for a rebuild.
8. `asm_component_set {resolved:true}` on a subassembly answers "already as requested" while its children are lightweight.
9. Held: `doc_save {mode:"as"}` on a part with all its users open moved every user to the new name, the component names too, ten times of ten.

Sorted into S415 (1), new; S64 (2), (m) met again; S64 (3), part (cc); S411 (4), new; S149 (5), part (i), (c) met again; S392 (6), new; S395 (7), new; S393 (8), new. Nothing to file (9): held.

**2026-12-30: a read-only check of an assembly of some 570 components, then the small mends it asked for**

Build `0.1.0-sw2023-20261225-081247`. Two subagents' work, one after another.

1. A read-only assembly closed after its rebuild leaves the subassemblies it loaded open and dirty: 20 documents. `doc_close`, with `discard` too, refuses them as `NOT_OWNED`, though `sw_status` names this server's own document as their loader. Way round: SOLIDWORKS ended and started again.
2. Reported clean while wrong: `asm_bom {levels:"parts"}` gives every configuration of a part the active one's mass. Two configurations of one panel, 0.88 and 0.45 kg, both read 0.45.
3. SOLIDWORKS died (`NOT_CONNECTED`) on `doc_close` of a part opened `readOnly`, right after `appearance_list` and `model_info`, nothing dirty. Once, not repeated.
4. `config_table` without columns left out a component's `$CONFIGURATION@` column that differs between configurations; asked for by name it reads.
5. Large answers for one thing looked for: `asm_mate_list` has no filter by component or by error, about 25 KB for three mates; `asm_component_list` has no short form, 15 to 30 KB; `sw_status` 83 KB with a large assembly open; `asm_interference` on one component among many pairs about 50 000 characters; `model_review` one line for each lightweight part, about 200.
6. `model_measure` refuses a lightweight component and points to `asm_component_set`; `asm_interference` just before it read the same component's geometry without that step.
7. `asm_interference` keeps warning "still waiting for a rebuild" after its own rebuild, met again. `doc_open` says "file not found" without naming the file, met again (S356).

Sorted into S403 (1), new; S378 (2), new; S402 (3), new; S412 (4), new; S149 (5), parts (h) and (i), (c) and (f) met again; S392 (6), new; S395 (7), new; S404 (7), new.

**2026-12-30: a second read-only check of the same large assembly**

Build `0.1.0-sw2023-20261225-081247`. One subagent's work.

1. `asm_interference` warned that 256 lightweight components may be skipped in one configuration and not in the other; the result does not say whether any was. Met again.
2. Against point 1 of the entry above: this time closing a read-only assembly closed the subassemblies it had loaded too, dirty ones among them, and nothing stayed open. What makes the difference was not found.
3. A read of 13 s queued behind two `asm_interference` calls was dropped `BUSY` after 120 s, met again.

Sorted into S392 (1), new; S403 (2), new; S396 (3), new. Held: S278 (3), in part.

**2026-12-30: some 130 shop drawings with their DXFs and STEPs, frames, sheet, turned and welded parts**

Build `0.1.0-sw2023-20261225-081247`. Five subagents' work, one after another. The drawings were made by a macro run from `vba_run`, a command list worked outside; by single calls it would have been hundreds a set.

1. Read back right while wrong later: a sheet added at 1:20 stood at 1:10 after views were put on it by the API. `drw_sheet_setup {scale}` after the views holds. Met in two jobs.
2. `drw_info` gave wrong drawable and title-block boxes for a sheet of another scale that was not current (S366, met again).
3. `drw_annotation_list {view: <sheet>}` gave 0 for notes made by `InsertNote` after dimensions: they belonged to a view. An edit looking for them on the sheet finds nothing and says nothing. Sheet notes were not removed by select and `DeleteSelection2` either; the sheet was made anew.
4. After many exports in one session, a title block's `SW-Mass` prints 14 digits until SOLIDWORKS is restarted. Met in three jobs. `material_set` reported by itself that an export had left number parsing cut at the decimal point, and put it back: held.
5. A view of a configuration that is not the part's active one can draw the active one's edges, its dimensions reading right (beside S369). Activating and rebuilding the configuration in the part first cured it. A flat-pattern view came out folded once; the same run again cured it.
6. The flat view of a sheet part can show either face, so a bend is up or down by the view and not by the part: on symmetric blanks fifteen sheets had it swapped with every size right. A read of each bend line's direction as the view shows it is missing.
7. `ExportToDWG2` of a plate's bottom face comes mirrored whatever its flip flags.
8. A part's edges in a drawing view come in another order at each opening, with several bodies or configurations and in an assembly's view, there in component space too: they are picked by place on the sheet, not by number.
9. Missing: several dimensions in one call, a general table, a dimension's precision and prefix (S361, met again). One sheet took 17 dimension calls.
10. `vba_run` calling `RunMacro2` on a `.swb` that is not there hangs SOLIDWORKS until it is ended; the call then reads `NOT_CONNECTED`.
11. In `vba_run`: `MathUtility.CreatePoint` gives the origin whatever is passed, while the same code in a nested macro works; silhouette edges cannot be used (their curve calls fail late bound), so a turned diameter is picked by an edge-on circle; a variable `mid`, or `p` beside a Sub `P`, fails as "probably a syntax error" with no line; `Line Input` reads a file with LF alone as one line, and the macro then draws nothing and answers True; a file number left open by a failed run gives "55: File already open", `FreeFile` cures it; numbers print with the system's decimal comma; `SetName2` does not rename a section view, and `EditDelete` does not remove centre marks.
12. `vba_run` calls parts that its own macro opened "the user's" (beside S230).
13. SOLIDWORKS' own mass of a thin tube with six holes through one wall read 0.011 % high, 2.2 mm3, against its STEP and the hand figure: no fault of the server, but a comparison by mass needs that room.
14. `asm_component_list` of a large assembly costs about 40 000 tokens, met again.
15. Held: `part_derive` insert and `body_move` made two linked parts of several bodies at the first try.

Sorted into S361 (1), a line; S366 (2), met again; S418 (3), new; S379 (4), new; S361 (5), (a) met again; S417 (6), new; S65 (7), a line in (hh); S369 (8), a line; S361 (9), part (i), (d) and (g) met again; S10 (9), met again; S420 (10, 11), new; S403 (12), new; S149 (14), (c) met again. Held: S337 (4), closed. Not filed (13): SOLIDWORKS' own mass, not the server's. Nothing to file (15): held.

**2026-12-30: the same shop drawings checked against their models, and mended**

Build `0.1.0-sw2023-20261225-081247`. Three subagents' work.

1. Wrong while no call said so: after a macro run by `vba_run` exports STEPs, SOLIDWORKS reads numbers with a decimal comma. A part with equations opened after that shows one configuration's body in all of them, a forced rebuild reports no error and a save writes it: 20 configurations, all 400 long. `doc_open`, `config_activate` and `doc_rebuild` do not warn; only `equation_list` does, and its cure does not mend a document already open. The file stays wrong in a fresh process. A restart after such an export avoids it.
2. A part with such stale bodies reads right in `config_table` and `equation_list`; only `model_info`'s box or a volume shows it.
3. `asm_bom` gives every configuration of a part one mass, met again, and returns the whole list (63 to 80 KB) although a CSV path is given.
4. `drw_dimension_add`: no precision field; a reference with both `where` and `at` is refused as ambiguous (52 matches), `at` alone works.
5. "File not found" on load names no file (S356, met again).
6. `config_activate` returns the volume: a part of many configurations is read in one call each.

Sorted into S379 (1, 2), new; S378 (3), new; S149 (3), part (i); S10 (4), met again; S419 (4), new; S404 (5), new. Nothing to file (6): held.
