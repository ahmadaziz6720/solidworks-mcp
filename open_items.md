# Open Items

What sessions found in this fork's server and what was decided about each, S-numbered.
The raw entries are in [`findings.md`](findings.md); this file holds the items. Each item
names where it goes: **upstream** (an issue or PR at `soheil-mp/solidworks-mcp`), **local**
(a fix on `sw2023`, sent upstream as a PR when it is general), **usage** (a note for the
sessions that use the server), or **not taken**.

In the `backlog` plugin's format since 2026-11-15 (its `format.md`; `.claude/backlog.json`
is the config). Two sections here: **Open**, not yet fixed, an item's status marking it
`parked` when it is not for the next run; **Waiting**, fixed and not yet run and held in a
session, its status naming the proof. **Closed**, run and held, so ready to use, or
decided against, is in [`closed_items.md`](closed_items.md), with the runs done; an item
whose PR was merged at `soheil-mp/solidworks-mcp` is marked `merged upstream` in its
status there. A PR is optional (the owner, 2026-11-14): an item with a PR open goes to
Closed all the same, its PR named, and an open PR no longer holds an item in Waiting. An
item sent upstream ends with `**Upstream: PR #9, open.**`, one per PR or issue
(`merged`, `closed unmerged`; an issue `open` or `closed`), kept to its state.

**Open: S4, S7, S10 to S12, S33, S34, S60, S64, S65, S79, S80, S82, S85, S86, S94, S96, S99, S105, S109, S149, S158, S159, S161, S162, S168, S175, S179, S185, S188, S192, S224, S232, S234, S235, S245, S246, S256, S258, S295, S296, S308, S311, S318, S350 to S420.**
**Next: the run of 2026-12-28**, planned that day, its section below, the items sorted 2026-12-30 added that
day: 85 steps in six groups, from the first step not ticked.
S92 and S237 closed the same day on the owner's word.
Sorted 2026-12-30, 17 working sessions' entries of 2026-12-29 and 2026-12-30 on build `20261225-081247`: S378 to S420 new, in the run below but S411, of
which reported `ok` while wrong: S378, S379, S380, S381, S382, S383, S385, S390, S391, S393, S398, S399, S405, S407, S409, S410, S412. New parts S64
(bb) and (cc), S65 (kk) to (pp), S149 (g) to (i), S361 (i); S10, S64, S65, S80, S86, S109, S149, S179, S295, S361, S366, S367, S369, S370 and S376 met
again, S376 with a way for (b) that held; S278 held in part, kept Waiting.
Sorted 2026-12-28, 17 working sessions' entries of 2026-12-21 to 2026-12-28 on builds `20261221-102904`, `20261222-182557` and
`20261225-081247`: S189, S231 and S303 held and closed; S356 to S377 new; S64 (z) and (aa), S65 (gg) to (jj) and S149 (d) to (f) new
parts; S10, S65, S80, S109, S149 and S224 met again, S109 with a lead (how SOLIDWORKS was started); S194 checked, kept Waiting.
Sorted 2026-12-25, the scenario test of build `20261225-081247` (findings 2026-12-25): S343 to S349 held and closed (S343's
`config_table` case on its own live test); S352 to S355 new; S92 a line.
Released 2026-12-25 on the owner's grant of 2026-12-24: build `20261225-081247` (7486846), S343 to S349, tagged, registered in the
three projects, its scenario test done.
- Full live tests: on 8657f2c 880 passed and one failed by the code, S347 having broken S217; fixed in 7486846, the
  52 cases that pattern or mirror a part's features run again on it, all passed, then what had no valid result: ten
  classes (Template's one test skipped, it wants SOLIDWORKS 2025's templates), the AP242 import, the 36-document
  test with 16, S158's test (failed on the first run of a fresh SOLIDWORKS on Double2, passed on the second, as
  known). The custom material test fails on this laptop for want of a library, known.
- SOLIDWORKS stopped at its splash from 01:01 with "Toolbar information is inconsistent, default toolbar setting
  will be used." (likely the runner's forced stops, not proven). `swrestart.ps1` now ends it by `ExitApp`
  (`swexit.py`) and forces it only on a hang; no dialog since.
- Scripts for the next release, in `%LOCALAPPDATA%\solidworks-mcp\livetest\release-1224\`: `full.ps1` with
  `launch.ps1`, `runall.ps1`, `rest.ps1` (what runs apart: S158's test twice, 16 documents from a worktree, AP242
  last), `tally.py` (it reads the newest log of a name: a later partial run of a class hides the earlier chunks),
  `register.py`, `mark.py`, `mknotes.py`, `check.ps1`. Started by `Win32_Process.Create` with `powershell.exe`,
  not `pwsh`, or the memory guard is off. The lessons are at the end of `closed_items.md`, `### Lessons`.
Sorted 2026-12-24, the scenario test of group 11 on build `20261224-200437` (findings 2026-12-24,
"scenario test of group 11"): its 21 items held and closed (S325, S323, S326 to S332, S182, S333,
S334, S186, S335 to S342), S332, S337 and S342 in part on their own live tests; S5 closed too, an
assembly's STEP now coming in as solids; S343 to S347 new, S344 the one that can list a bad file as
good (`model_export_all` drops the export's warnings), all decided by the run, three steps before
its report, each its own test its proof; S7 and S85 met again, S92 a line; group 11 done.
Sorted 2026-12-24, the scenario test of group 10 on build `20261224-080454` (findings 2026-12-24,
"scenario test of group 10"): 24 of its 26 items held and closed (S312 to S315, S264, S212, S176,
S218, S225, S226, S319, S217, S221, S213, S261, S157, S320, S316, S129, S321, S324, S151, S322,
S177); S317 held in part and kept Waiting, its proof moved to the first session that packs an
assembly with a virtual part; S323 failed (a new line in a member's path sketch refilled no lost
segment) and back to Open; S325 new, reported `ok` while wrong (`asm_structure` form says nothing of
the mates it breaks), first in group 11; S326 to S328 new, after it and S323, all decided by the
run; group 10 done.
Sorted 2026-12-23, the scenario test of group 9 on build `20261223-223934` (findings 2026-12-23,
"scenario test of group 9"): 22 of its 26 items held and closed (S297, S180, S302, S215, S304, S305,
S306, S187, S307, S211, S250, S137, S138, S227, S242, S216, S310, S241, S298 to S301); S303 held in
part, S230, S214 and S309 not reached, the four kept Waiting, each proof moved to the first session
that meets its case; S312 new, reported `ok` while wrong (`feature_rollback` to the end says nothing
of a feature that fails), first in group 10; S313 to S315 new, after it, all four decided by the
run; S92 and S158 met again, a lead in S5; group 9 done.
Sorted 2026-12-22, the scenario test of group 8 on build `20261222-182557` (findings 2026-12-22,
"scenario test of group 8"): its 18 items held and closed (S265, S266, S293, S197, S203, S196, S183,
S178, S220, S255, S233, S210, S254, S243, S259, S244, S294, S292); S297 new, reported `ok` while
wrong (`doc_open` of a STEP cuts decimals off, a radius 2.75 read as 2), first in group 9; S298 to
S301 new, small, at group 9's end, all five decided by the run; S158 met again; group 8 done.
Sorted 2026-12-21, the third scenario test of group 7 on build `20261221-102904` (findings
2026-12-21, its third entry): S262 (front, top and right views at 1:1 and 1:2, no warning, a deleted
mark re-added exactly, the ten-hole top view that failed twice now clean) and S291 (the line names
the figure it compares) held and closed; S239 checked (its count steady at 1:2); S292 new
(`sheetmetal_bend`'s check line gives the sheet's thickness as the reach of a strip that rises less,
and reads its window as ± 5 mm), of S291's kind, decided by the run, into group 8; group 7 done.
Sorted 2026-12-21, the second scenario test of group 7 on build `20261221-072222` (findings
2026-12-21, its second entry): S287, S289 and S290 held and closed; S288 checked in the normal
state only (its metre state did not appear) and kept Waiting, its proof moved to the first
session that meets that state; S262 failed again (in a top view, up −Z, no mark matched to any
centre; a front view held) and back to Open; S291 new (`sheetmetal_bend`'s check line names an
expected reach it does not compare), of group 7's kind, decided by the run, into group 7's third
round with S262; the regression run held.
Sorted 2026-12-21, the scenario test of group 7 on build `20261221-040058` (findings
2026-12-21): S248, S260, S249, S247, S270, S198, S228, S223, S283, S239, S135, S136, S222, S284
(met live in its own state), S285 and S286 (their points not probed held too) held and closed;
S262 failed (its warning fired on a view whose every hole was marked, a countersunk hole's two
concentric circles counted apart) and back to Open; S287 new (the edge flange's check names its
length dimension in a sketch that does not exist), S288 new (S284's metre count takes angles,
`weldment_member` unsaid), S289 new (a server-made part reopened outside reads `owned` when
`doc_activate` comes first) and S290 new (two hints that miss: the fillet refusal's, the bend
too near the sheet's edge), all four of group 7's kind, decided by the run, into group 7's second
round with S262; the regression run held.
Sorted 2026-12-20, the scenario test of S275 and S282 on build `20261220-121503` (findings
2026-12-20, its third entry): S275 and S282 held and closed; S286 new (two more messages in S282
(a)'s case that call a part the server created the user's), of group 6's kind, decided by the run,
its step not yet written; the regression run held.
Sorted 2026-12-20, the scenario test of group 6 on build `20261220-085932` (findings
2026-12-20, its second entry): S267, S271, S272, S81, S251, S139, S276, S277, S193, S274, S281
and S279 (on its own test) held and closed; S231, S273, S189, S280, S278, S236 and S240 checked
and kept Waiting, each proof moved to the first session that meets its case; S275 failed (its
paging warning a false alarm on a healthy SOLIDWORKS) and back to Open; S282 new (three wordings
of group 6's fixes), of group 6's kind; S283 new (a feature made in another configuration comes
in suppressed, `ok` and no word) and S284 new (a cut-list table's cells in metres), of group 7's
kind; all four decided by the run, their steps not yet written; S176 met again.
Sorted 2026-12-20, the scenario test of group 5 on build `20261220-020103` (findings
2026-12-20): S134, S263, S209, S208, S268, S219, S257, S253, S229, S191, S118, S252 and S269
held and closed; S194 checked and kept Waiting, its proof moved to the first session that
meets a body hidden in its part; S271 new (`equation_set` `ok` while a dimension refused the
value its equation gives, reported `ok` while wrong) and S272 new (`feature_suppress_set
{configs:"all"}` naming no other configuration it changed), both of group 5's kind and
decided by the run, their groups not yet written; S187 (f) new (a file the server wrote as a
copy reads `foreign`, an adopted document refused a discard); S251 met again.
Planned 2026-12-19, on the owner's fourth answer: S252 (again) and S269 added to the run of
2026-11-27 as two steps of group 5, which is built again before its scenario test; S270 into
group 7, after S247. The run goes on with S252's step.
Sorted 2026-12-19, two working sessions' entries of 2026-12-18 and 2026-12-19 on builds up to
`20261218-122110`: S252 failed (`configs:"this"` refused `FEATURE_FAILED` though written, not
rolled back) and back to Open, its run step left ticked; S269 new (`config_activate` saying
nothing of a model that solved otherwise) and S270 new (`sheetmetal_bend` snapping its line's
ends, reported `ok` while wrong), neither in the run; S64 (y) and S65 (dd) to (ff) new parts;
S229 checked in a working session, kept Waiting; S81, S251, S247 and S149 met again with 21
more; S191 and S238 met on builds before their fixes, S238 held on its own. Decided the same day
by the owner: S252, S269 and S270 taken into the run. Next: their steps added to the run's groups not started (`backlog:plan`, items added to a run in progress), before group 5's scenario test.
Sorted 2026-12-18, the scenario test of group 4 on build `20261217-164952` (findings 2026-12-18):
S143, S147, S154, S173, S174, S181, S190, S195, S199 to S202 and S204 to S207 held and closed;
S264 to S267 new, reported `ok` while wrong S265 and S266 (`model_measure`), taken into groups
10, 8, 8 and 6; S210 (e) held through S190's fix; S208, S251 and S137 met again.
Sorted 2026-12-18, the 32 entries of 2026-12-12 to 12-18 not sorted before, builds
`20261130-090728`, `20261214-135811` and `20261217-164952`: S242 to S263 new, reported `ok`
while wrong or misleading S263 (`config_table` reading 0 for every configuration not active),
S248 (a tilted flat's size), S249 (edge flanges left at their old length), S260 (a fillet on one
body of several), S252 and S253 (configurations written or left out unsaid), S255, S257 and
S261; new parts S64 (w) and (x), S65 (aa) to (cc), S99 (c), S149 (c), S151 (e), S179 (f), S210
(e), S214 (d) and (e), S224 (b). Met again most: S81 (twelve entries, now with a lead in the
code), S177 (eleven, before S238's fix), S149 (nine), S191 (eight), S208 (five), S109 (three
times in one session). The slow calls of those entries are S238's, before its fix.
Planned 2026-12-18, on the owner's third answer: S118, S208 to S263, S81 and S109 (both no
longer parked) taken into the run of 2026-11-27, its steps not started regrouped by importance
into groups 5 to 11; left out S105, S224, S235, S245, S246 and S258. The run goes on with group
4's scenario test.
Sorted 2026-12-17, the scenario test of build `20261217-164952` (findings 2026-12-17): S238 held
and closed; S239 new (center marks doubled, reported `ok`), S240 new (a `TIMEOUT` naming a window
that is no dialog) and S241 new (`doc_open` slow with many documents loaded, what S238 left);
S109 and S231 met again, the connection lost once in three on one call; S177, S149, S81 and S5
met again. Taken into the run 2026-12-18.
Sorted 2026-12-12, 61 working sessions' entries of 2026-12-08 to 2026-12-12 on build
`20261130-090728`: S208 to S236 new, reported `ok` while wrong or misleading S208 (several
components named in `asm_interference` passing clashes with the rest), S209 (a stale
interference read of 0 pairs before a rebuild), S219 (mates to components gone read healthy),
S222, S223, S228 (a) and S234; S64 (s) to (v), S65 (w) to (z), S179 (e) and S192 (g) new parts;
S89 held and closed (a launched SOLIDWORKS reached by a later server process); S118 failed
(whole-number globals in S92's state, derived rows 0, no warning) and back to Open; S81
(eighteen times) and S109 (in ten entries: a reached SOLIDWORKS leaving the running object
table, S231 its reporting) met again, both parked "taken up when met again"; S177 in fourteen
entries, S92, S149 and S180 eight times each, S191 seven, S187 six; S154, S190, S202, S205 and
S206 met on the build before their fixes. Taken into the run 2026-12-18.
Sorted 2026-12-05, 32 working sessions' entries of 2026-11-27 to 2026-12-04 on builds
`20261127-085502` and `20261130-090728`: S177 to S199 new, reported `ok` while wrong S190
(`asm_interference` with a subassembly named passing its children's clashes) and S199
(`equation_set`'s volume delta 0 on a rebuild that added a body); S60 (e), S64 (r), S65 (t) to
(v) and S151 (d) new parts; S5, S65, S81 (three times), S86, S92 (twice), S143, S149 (b) (five
times, `sw_status` past its limit), S154 (twice) and S174 met again; S163, S140 and S170 held
again; S89 and S118 checked, kept Waiting (S89's launch held, a later process's reach met
failing once, S189). None taken into the run. Next: the owner's decisions on S177 to S199 and
the new parts, for the next plan; S190, S199 and S189 first.
Planned 2026-12-05, on the owner's second opening answer: all of them taken into `## Run
2026-11-27` below, the small points into its groups 4 to 6 (S190 and S199 first in group 4),
the rest into its new groups 7 and 8; S185 (d) left out.
Sorted 2026-11-30, the scenario test of build `20261130-090728` (findings 2026-11-30): S145,
S152, S169 to S172, S111, S115 and S165 to S167 held and closed; S173 and S174 new, small
points in group 3's files, taken into the run's group 4 (S173 reported `ok` while wrong); S175
new (equations rebound by name to a remade pattern not driving it, reported `ok`; bears on
S54) and S176 new (`doc_pack` `VERIFY_FAILED` for copies that are right; bears on S18), not in
this run; S92 and S5 met again. The run goes on with group 4.
Sorted 2026-11-29, the scenario test of build `20261129-201751` (findings 2026-11-29): S156,
S125, S124, S146, S163 and S164 held and closed; S165 to S167 new, small points in group 2's
files, taken into the run's group 3 (S165 reported `ok` while wrong); S168 new (S95 again in
`feature_rename`), not in this run; S5 met again. The run goes on with group 3.
Sorted 2026-11-27, the scenario test of build `20261127-085502` (findings 2026-11-27): S101,
S123, S144, S155, S140, S141, S142 and S160 held and closed, S160 on its own case only (an L
outline drew as a corner rectangle, the fallback not needed there), S80 (a), (c) and (d),
S82 (a) and S86 (a) with them; S161 new (`contours.regions` 0 in two shapes S120's rule
does not cover, the count only; S64 (l) again) and S162 new (a large `sketch_add`'s result
repeating its per-entity rows, the owner's choice of its shape), not in this run; S5 met
again. The run goes on with group 2.
Planned 2026-11-27, `## Run 2026-11-27` below, on the owner's opening answer: S52 closed
(every point held or done), S81 and S109 parked (probed, not reproduced, not met since),
S158 and S159 filed from the run of 2026-11-21's leftovers at its closing.
Sorted 2026-11-27, twelve working sessions' entries of 2026-11-24 to 2026-11-26 on build
`20261124-174916`: S143 to S157 new, reported `ok` while wrong S145 (`parallel: false` for
parallel cylinders), S148 (a) (a stale subassembly read from its parent), S152 (`0 touching`
for a part inside a subassembly) and S156 (a pattern count raised with nothing formed); S64
(q), S65 (m) to (s) and S80 (d) new parts; S64, S65, S92 (twice, with a lead: the state met
about two hours into a process, negatives read 0, stored values held through rebuilds) and
S139 met again; S118 checked in S92's state, its own sign not seen alone; S140's case met
before its fix. Next: the owner's decisions on S143 to S157 and the new parts, for the next
plan; S156, S145 and S148 first.
Sorted 2026-11-24, the scenario test of build `20261124-174916` (findings 2026-11-24): S132,
S133, S100 (whole, its (a) to (d)), S102, S103, S127, S128, S130 and S131 held and closed;
S134 (a save in place of a library feature part already known dissolved overwrites the only
good file) and S135 (a hole table's default place over the title block) new, taken into the
run's group 7; S136 new (a cut line's letters over a table and a label, with "no overlaps",
reported `ok` while wrong; S14 and S106 again), not in this run, a probe first; S137, S138
and S139 new (a close held by an open drawing, `allowEdit` on a read-only document, a
drawing dirty after a save and a PDF export), not in this run; S5 met again. The run goes on
with group 7.
Sorted 2026-11-22, the scenario test of build `20261122-194424` (findings 2026-11-22): S98,
S108, S90, S106, S126, S97 and S104 held and closed, S104 as far as this machine allows (no
8.3 folder in its File Locations); S1 held for `drw_view_detail` and a view at an angle and
closed (`broken_out` not run); S127, S128, S130 and S131 new, S127 reported `ok` while
wrong, taken into the run's group 6; S129 new (an auxiliary view's arrow far from its edge),
not in this run, a probe first; S5 met again. The run goes on with group 6, in a new
session.
Sorted 2026-11-22, the scenario test of build `20261122-142805` (findings 2026-11-22): S119,
S84, S120, S121, S122, S93 and S117 held and closed; S118 not proved there (SOLIDWORKS in
the good state, no false alarm), its proof moved to a session that meets S92's state; S123
to S125 new, S124 reported `ok` while wrong, taken into the run's group 7; S5 met again. The
run goes on with group 5.
Sorted 2026-11-22, the scenario test of build `20261122-030022` (findings 2026-11-22): S116
and S114 held and closed; S89 not proved there, its proof moved to a session that launches
SOLIDWORKS; S117 and S118 new, reported `ok` while wrong, taken into the run's group 4; S92
met again live; S5 met again. The run goes on with group 4.
Sorted 2026-11-22, the scenario test of build `20261122-002030` (findings 2026-11-22): S112,
S113 and S95 held and closed; S114 new, taken into the run's group 3; S115 new, not in this
run; S5 met again. The run goes on with group 3.
Sorted 2026-11-21, the scenario test of build `20261121-205309` (findings 2026-11-21): S61,
S83, S107 and S110 held and closed, S61 (a) in every case, the three that failed before
included; S111 new (`asm_mate_list` gives no limits of a limit mate), not in this run, for
the next plan; S5 met again. The run goes on with group 2.
Sorted 2026-11-21, the scenario test of build `20261121-175345` (findings 2026-11-21): S61
(a) not held again (a STEP inserted after another component, the assembly saved in another
folder than the STEP, lost on reopen, reported `ok`), fixed a third time in the run, group
5 built and checked again; S5 met again.
Sorted 2026-11-21, six working sessions' entries of 2026-11-18 on build `20261118-060615`:
S103 to S110 new, reported `ok` while wrong S106; S65 (k) and (l) and S80 (c) new parts;
S10, S81, S84, S89 and S92 met again, S92 six times more, with a lead on what brings it on
(an assembly holding the part loaded); S91 held again. Next: the owner's decisions on S92 to
S110 and the new parts, for the next plan; S92 (now with a test to start from), S100 (d) and
S106 first.
Sorted 2026-11-18, 22 working sessions' entries of 2026-11-17 and 2026-11-18 on build
`20261117-012659` and the scenario test of build `20261118-060615`: S91 held and closed;
S92 to S102 new, reported `ok` while wrong S92 (b) and S100 (d); S64 (m) to (p) and S65 (g)
to (j) new parts, S84 (c) a new part; S5, S52, S64, S80, S81, S84 to S86 and S89 met again.
Sorted 2026-11-17, the scenario test of build `20261117-012659` (findings 2026-11-17): S71,
S72, S87 and S88 held and closed, S52 (c) held and closed (S52 stays Open for `body_list`'s
box); S61 (a) not held (a STEP inserted into an assembly that already holds a component is
not written by the assembly's save and is lost on reopen, reported `ok`), fixed again in the
run, group 5 built and checked again; S90 new, not in this run, for the next plan; S5 met
again. Sorted 2026-11-16, the scenario test of build `20261116-205845` (findings 2026-11-16): S59
held and closed, S65 (b) to (e) held and those parts closed; S87 and S88 new, taken into
the run's group 5; S89 new (S60 (b) again, a SOLIDWORKS started by `launch`), not in this
run, for the next plan; S5 met again. Sorted 2026-11-16, working sessions' entries on build `20261116-124830` (findings
2026-11-16, seven entries): S80 to S86 new, S64 (i) to (l) and S65 (f) new parts, reported
`ok` while wrong S80 (a), S82 (a) and S64 (k); S52 met again. None of them taken into the
run: groups 4 and 5 go as planned (the owner, 2026-11-16); they wait for the next plan. Sorted 2026-11-16, the scenario test of build `20261116-124830` (findings 2026-11-16):
S49, S74, S67, S76, S77 and S78 held and closed; S52 (c) new, taken into the run's group
5; S79 (b) new, reported `ok` while wrong, not in this run, for the next plan first.
Sorted 2026-11-16, the scenario test of build `20261116-080311` (findings 2026-11-16):
S68, S69, S70, S62 and S75 held and closed; S76, S77 and S78 new, taken into the run's
group 3; S79 new, not in this run. Sorted 2026-11-16, the scenario test of build `20261116-050908` (findings 2026-11-16):
S51 and S73 held and closed; S75 new, taken into the run's group 2. The scenario test of build `20261114-024455` (`cfd987e`) ran 2026-11-14 (findings
2026-11-14). Held, and closed on the owner's word: S47, S48, S50, S53 to S58, S63, S66,
and the fixed parts of S60 to S62, S64 and S65. Back to Open: S51 (`flipEdges` in a
chamfer's edit flips every edge, reported `ok`), S49 (a line's wording), S52 (the box of a
STEP's surface bodies) and S59 (c) (the type of a sketch line not inferred). New: S72 (a
process in a bad state, a material applied at 1 kg/m³, reported `ok`). S60 to S62, S64
and S65 are from twenty working sessions on build `20261112-091908` (findings 2026-11-12
and 13), S67 to S71 seen by the run of 2026-11-13 in its own tests. Reported `ok` while
wrong or misleading: S51, S52, S60 (a), S72.
S24's fix joined PR #9 (`2c2a98a`) and S20 (d) PR #10 (`d801b06`) on 2026-11-14, as S3
and S20 say. Next: the owner's decisions on S79, S49, S51, S52, S59 (c), S72, and on what the
`findings.md` entry of 2026-11-13 added, sorted 2026-11-16: S73 and S74, new, S64 (h) and
S65 (e). The run of 2026-11-13 is done, its section in
`closed_items.md`. Not in it: S4, S5, S7 and S12 wait on upstream; S10, S11, S33 and S34 are parked until a job
needs them; S61 (a), S62 (b), S64 (c) and S65 (b to d) were offered for this run and not
chosen (2026-11-13), and stay open. The round before (S37 to S46, S6's wording, S13, S14,
S24, S32) went out in build `20261112-091908` (`276d378`) and its scenario test of
2026-11-12; the record is in each item.

The run of 2026-11-21 was closed 2026-11-27 on the owner's word, its group 7 not built (S140
to S142 committed, S101 fixed in the tree, the rest not started), its section in
`closed_items.md`, its leftovers filed as S158 and S159. The run of 2026-11-27 is
done, 2026-12-24: eleven groups, the last build `20261224-200437`, its section with its lessons
for live tests at the end of `closed_items.md`. S343 to S349, after it, went out in
build `20261225-081247`; its leftovers still open are S350 and S351.

## Run 2026-12-28

The run takes 53 steps in four groups, each group its own build and its own scenario test: 33 of what was
sorted and left open up to 2026-12-28 (first in each group what is reported `ok` while wrong), and what the
owner added in the opening answer: the new options (group 4), the two probes of tests that disturb a release
(group 1) and the old hints of S64 (group 2). Phase 2 (`backlog:run`) goes unattended after the opening
answer below, across as many sessions as it needs, from the first step not ticked under *Where the run stands*.

Added 2026-12-30, before any of its steps was taken: the items sorted that day, S378 to S420 without S411, and the
new parts of S64, S65 and S149 but for the new options. The run is now 85 steps in six groups: 32 steps new, seven
old ones widened by an item or a part in the same code, two groups more (3 and 5), each its own build and scenario
test. What is reported `ok` while wrong comes before the new options, which stay last.

### How it runs

- **Unattended.** After the opening answer nothing is asked. A decision met mid-run is the run's: the option
  that keeps the server's checks honest and its results true, the smaller change when two are equal, written
  into its item as "Decided <date> by the run, not the owner: ..., because ..." and listed in the report.
  Questions of other plugins' hooks are not asked; each is one line of the report. No timer is kept by the run.
- **Never stop on one item.** A fix that does not hold after a fair try, or a probe that finds no way, stays
  Open with what was tried written into it, its partial code in a stash named for it (`git stash push -m
  run-1228-<S> -- <files>`), and the run goes on, from group to group with no hand-over between them. A
  permission prompt or a dialog nobody answers is the one thing it cannot pass: it writes where it stood
  below and stops, the steps that do not need it going on first.
- **SOLIDWORKS is the owner's too.** Before the run first uses or restarts it, `sw_status`: with a document of
  the owner's unsaved, or another session in `otherServerPids`, it is not restarted and that session's server
  is not ended (the opening answer); the steps, or the parts of steps, that need no SOLIDWORKS go first
  (code, offline unit tests), then the run is Blocked with what it saw.
- **One SOLIDWORKS, so serial** (`serial: true`): one step at a time, in the main tree on `sw2023`, never a
  live test beside a scenario session. **One fresh subagent per step**, the main session thin: it hands the
  step over, reads the report and the diff, and commits. Models as each step names: *default* for a fix or a
  probe that needs diagnosis, *Sonnet* where the fix is written out here; the run moves a step up or down by
  its reading, with a line in the report.
- **Kept outside the scratchpad**, in `%LOCALAPPDATA%\solidworks-mcp\livetest\run-1228\`: the first session
  makes it, with `brief-rules.md` copied from `run-1127\`, its run, dates and stash prefix changed to this
  run's and its `board.py` path to the installed plugin's; each group's launchers and outputs go in `g<n>\`.
- **Per step**, as `CONTRIBUTING.md` (*Tests*) and the owner's rules give it: first the live test that shows
  the fault, run on the current code, its message kept (one that does not fail closes the point instead);
  then the fix; then that test and the live tests that call the changed code, never the whole area
  (`$env:SWMCP_LIVE_TESTS=1; dotnet test --project tests/SolidWorksMcp.LiveTests --filter-method
  "*.<Class>.<Method>"`); the offline unit tests; `python tools/check_repo.py`; with a description changed,
  `--check-catalog`, `ContractTests.Tool_catalog_follows_the_conventions` and `docs/tools.md` regenerated.
  A probe step is a live probe first, its result written into the item; the fix follows when it shows the
  cause. What cannot be made live goes into an interop-free function with a unit test.
- **The tool list is at its byte budget**: build `20261225-081247` reads `CATALOG: 167 tools, tools/list
  250.2 KB` against 1536 bytes a tool on average (`CatalogCheck.AverageToolBudget`), which is 250.5 KB. A new
  option or line is paid for by trimming another description; a field in a result costs nothing; a new tool
  brings its own 1536 bytes.
- **The item, after its step**: moved to the end of Waiting with its cause, fix, the test before (its
  message), the tests after with counts, "Made stricter: ...", its "Decided ... by the run" lines, and
  "Local: on `sw2023`, in the commit that moves it here; not yet in a build. Upstream: not yet decided.";
  status `BUILT <date>, proof: the scenario test of the group <n> build`. Of a lettered item only the point
  done moves, under a new number (`board.py --next-code`), the item staying Open for the rest.
- **Commits**: one per step, its fix and its note, as `git-workflow:pr` gives a commit on `sw2023`: as the
  owner, no trailer. Pushed at the group's release. No pull request upstream.
- **Per group, the release** (the main session's, its long run detached and watched): the area's live tests in
  full once, on the commit to be built (the owner's global `CLAUDE.md`), by the scripts of
  `livetest\release-1224\` copied to `run-1228\g<n>\` with their names and stamps changed: `full.ps1` with
  `launch.ps1` and `runall.ps1`, then `rest.ps1` for what runs apart, read by `tally.py`; started by
  `Win32_Process.Create` with `powershell.exe`, never `pwsh`. It took 1 h 52 min to 4 h 21 min a group in the
  run of 2026-11-27. A flake is run again alone after a restart and named. Then `CLAUDE.md`'s *Build, release
  and run*, steps 1 to 5: push, publish at the pushed commit from a clean tree, `--check-catalog`, register in
  every project `~/.claude.json` lists with `solidworks-mcp` (at planning three, all on `20261225-081247`;
  only `command` changes, each project's `env` kept and read back), tag, release page. The group's items
  name the build.
- **Per group, the check**, a headless session on the new build. Before it: `dotnet build-server shutdown`,
  free memory written into the line (about 2.7 GB with SOLIDWORKS started is enough), SOLIDWORKS started from
  `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe`, never by `sw_connect launch`. The launcher is
  `release-1224\check.ps1` copied to `run-1228\g<n>\`, with `check.id` (a new uuid, written on the check's
  line first) and `stamp.txt`; from `~\Data\Project\claude_solidworks` it runs `claude -p "<sentence>"
  --session-id <uuid> --permission-mode auto --allowedTools mcp__solidworks-mcp --add-dir "<this repo>"`,
  started and watched as the plugin's `skills/run/check.md` says, resumed with `--resume <uuid>` and the same
  flags. The sentence: "Uji skenario build 0.1.0-sw2023-<stamp> (<the group's S-items>), menurut
  reports/uji-skenario.md. Kasus gagal tiap item ada di catatannya di open_items.md bagian Waiting; ...",
  then one line per item with its failure case and the expected figure, never the fix, its first call one
  plain global in an empty part, and `check.ps1`'s closing lines on closing every document unsaved. The checks
  of the last run took 5 to 29 minutes. `claude_solidworks` has no `SWMCP_VBA`, so a case that needs
  `vba_run` is held by its live test alone, and the sentence says so.
- **What a check finds** goes four ways: **held**, to `closed_items.md`, `CLOSED <date>`; **a fix not
  holding**, back under `## Open`, fixed, and the group built and checked again before the next, at most two
  rounds more; **a new point, small and in the group's files**, a new item in the next group (after the last
  group, its own test its proof); **a new point needing the owner**, a new Open item, not in this run. An
  item the check could not reach stays in Waiting, its proof moved to the first session that meets it. The
  entry is committed and sorted (`backlog:sort`), the release page updated.

### Items

Files are under `src/SolidWorksMcp.Core/Services/` unless said. Each step's case to test first is its item's
"Test to start from", or the case its record gives.
The groups were renumbered 2026-12-30, none of them built: a line dated 2026-12-28, here or in an item, means the first numbering, in
which today's group 4 was group 3, group 6 was group 4, and S370, S368 with S350 and S175, now in group 3, were in group 2.

- **Group 1, drawings, and the two tests that disturb a release** (`Drawing*.cs`): 15 steps.
  - S366 with S149 (d) (default): how `FrameOf` and `SheetInfo` read a sheet that is not current, probed on two
    A3 sheets at 1:2; the figures corrected if one rule gives them, else left out for that sheet with a
    warning naming `drw_sheet_setup {sheet}`. The sheets are not made current in turn: `drw_info` is a read.
    `drw_info` takes `sheet`, giving that one alone.
  - S371 (default): (a) `ViewDeleteAsync` deletes a detail's circle and its arc in the parent, a section's cut
    line likewise, and reads the parent's count back; (b) the detail's size (circle × scale ratio) worked out
    before it is made: refused, naming the largest scale that fits, where no place on the sheet can hold it.
  - S363 (default): a flat-pattern view and a view of some bodies measured by what they draw (`VisibleBox`, used
    today for sections only) in `ModelBoxMm` and `GeometryBox`; then the break's positions, probed on a view
    whose bodies are limited, checked against the drawn box and not only counted. The test sets `View.Bodies`
    itself, as S361 (b) comes in group 6.
  - S409 (default, a probe): whether a dimension that went over to another edge shows in its value, its attached
    entity or its place, read before and after `doc_rebuild` of the drawing and after an open that updates it.
    `doc_rebuild` of a drawing then names the dimensions its rebuild changed, old and new value; a change made
    before the open can not be known, and the result does not claim it.
  - S365 (default, a probe): what draws the fillet's triangle on 2023, looked at in an exported PDF and not in the
    read-back; the text height set to the sheet's. Not found: the tool warns that the symbol must be looked
    at, and the item stays Open.
  - S359 (default): the cause is in the code: `Seen` calls every edge of an assembly's view "a curve". The edge's
    own geometry is taken through its component's transform, so lines and arcs are compared and dimensioned
    as in a part's view; an edge whose component gives no transform stays as now.
  - S369 with S364 (default, a probe): whether the view's own visible edges (`GetVisibleEntities2`) carry the
    flat's and the shown configuration's geometry; `a` and `b` are then resolved among them first. Where `at`
    cannot name the entity, `drw_dimension_add` alone takes a place on the sheet; no new form in the shared
    reference. A refusal names its cause (folded, or another configuration active). Candidates name their
    body, one the view shows preferred.
  - S360 (default): (c) first, a probe of when a note's extent is right after `heightMm`; then (a) the warning
    only where the text meets drawn model lines, dimensions, notes or tables, not the view's box; (b) a
    dimension's extension and dimension lines counted.
  - S362 (default, a probe): which row is the extra one; a row that is no hole asked for is named in a warning
    and the table kept.
  - S377 (Sonnet): `drw_center_marks` repeats once when it added none where marks are expected, before S262's
    warning; the result says it repeated.
  - S417 (default, `DrawingService.cs`): each bend line's direction, up or down, as the flat view shows it, a field
    of `drw_info` and of the flat view's own result: the bend's sense in the part turned by the view's own
    orientation and flip. Tested on one blank seen from both faces.
  - S418 (Sonnet, `DrawingService.Annotations.cs`): with none on the sheet itself, a warning names the views that
    hold notes, with their counts.
  - S419 (default, `Geometry/EntityResolver.cs`): `at` picks the nearest among what `where` matches; with `expect`
    the count is checked before that pick. The reference is shared by every tool, so its live tests run in a part
    and an assembly too.
  - S158 (default, a probe): Double2 read around each call of `A_step_assembly_s_parts_are_the_server_s_when_imported_and_when_opened_again`
    in a fresh SOLIDWORKS; the server puts it back where its own call moves it; moved by SOLIDWORKS' start,
    the fixture reads it after a first import instead.
  - S296 (default, a probe): the AP242 import from a detached process, the foreground window read before and
    after; then another way to answer the reader's question, or the call ended early with the reason. The
    test's "front" check allows an import that needed none. The hanging call gets 20 s, as *Lessons* say.
- **Group 2, parts, files, `vba_run`, and S64's old hints**: 15 steps.
  - S354 (default, `DocumentService.cs`): a new document that has a path is the template file itself: refused
    `INVALID_ARGUMENT`, before it is registered as owned. It is closed unsaved only if it was not open before
    the call; a template already open as a document is refused before `NewDocument`.
  - S353 with S378 (default, `MeasureService.cs`, `AssemblyService.cs`): one line in `model_mass` and `asm_bom`
    naming the parts with no material (five, then a count), in the CSV's result too. S378 in the same method, first:
    `BomProps` takes the mass of a component of that row's configuration, or gives none and says so where it can not
    be read; default, not Sonnet.
  - S379 with S420 (default, `AutomationService.cs`, `NumberReading.cs`): after a run `NumberReading` reads the
    state and puts it back, as `model_export` does, the result saying so, and `doc_open` of a part with equations
    checks it first; what a file already saved wrong shows is not mended. S420 (a): a `RunMacro2` in the script on a
    path written out that is not there is refused before the run; (b) the traps as a list in the docs `sw_help`
    gives. `vba_run` is off in the test project, so its live tests are its proof.
  - S82 (b) with S311 (default, `FeatureManagementService.cs`): after `dimension_set`'s rebuild the sketch's own
    status and contours are read: no solution or over-defined is refused and put back; a contour that became
    invalid is a warning. In an open sketch the values go back in reverse order and are read back, an undo
    the way out where they do not hold.
  - S168 (Sonnet, `FeatureManagementService.cs`): `feature_rename` reads its dimensions as `dimension_list` does.
  - S357 (Sonnet, `Verify/FeatureVerifier.cs`): a cut that raises the body count warns and names the bodies made.
  - S404 (default, `OpenService.cs`, `Files/StoredReferences.cs`): the warning names the stored references that
    resolve nowhere, read from the file as S211 reads them, or says that none in use is missing. S356's tool (group
    6) uses the same reading.
  - S373 (Sonnet, `DocumentService.cs`): `doc_save` `copy` allowed on a foreign document, to a path that is no
    existing file; no foreign file is written by it, its components' included. The hint of `as` already
    names `copy` for this case.
  - S352 with S355 (Sonnet, `PartFeatureService.cs`, `ReleaseService.cs`): as each proposes.
  - S64 (j), (n) and (t), S159 and S79 (a) (default, chamfers): the hint names the swap or the side where the legs
    found show it, each edge's result, and the shortest neighbour edge; `flip` on `distance_distance` probed.
    `dimension_set` on one leg warns as `equation_set` does; the edit path gives the legs; the undo's hint
    after a split names both chamfers.
  - S64 (u) and (v) (default, fillets): the tangency diagnosis for `faces` as for `edges`; SOLIDWORKS' own error
    code in the refusal in place of a guess at the radius.
  - S64 (o) (default, a probe): why `chain` stops on a closed construction polyline; then it follows the loop.
  - S64 (p) (default, a probe): the sweep's start-face check with the rollback bar mid-tree.
  - S64 (w), (x) and (cc) (Sonnet): what `feature_list` does not show left out and the body's new name given; the
    two hints. (cc): the mirror's hint names `bodies` for a feature made with `merge:false`.
  - S65 (kk), (mm), (oo) and (pp) (default): (kk) a usage line in the docs `sw_help` gives, naming `config_table`
    with `$STATE@`, no option on the feature tools; (mm) the refusal names two equal distances; (oo) a probe of a
    dimension of 0, else the hint names the relation; (pp) a plane's normal in `feature_info`, and which way an
    angle turns in `ref_plane`'s result.
- **Group 3, sheet metal, configurations, materials and sketches**: 14 steps.
  - S384 with S385 (default, `SheetMetalService.cs`): a base flange whose radius reads the deleted one's is made
    once more by the server, and the result says so. A refused one puts the sheet-metal folder's thickness and
    radius back and reads them, the other bodies' volumes with them.
  - S383 (default, a probe, `SheetMetalService.cs`, `FeatureManagementService.cs`): whether an edge flange made by
    this build follows a shortened edge. It does: `dimension_set` and `model_review` name a flange whose profile is
    not tied to its edge. It does not: S249's tie is mended first.
  - S370 (default, `SheetMetalService.cs`, `FlatPatternDxf.cs`): in a DXF the bend lines are found by their
    places in the flat pattern and written on a layer `BEND`, by default; none found where the part has bends
    is a warning. A DWG cannot be rewritten: its result says on which layer they are.
  - S368 with S350 (default, `SheetMetalService.cs`, `PartFeatureService.cs`): a cut that touches a bend's face
    names `sheetmetal_flatten` as the check to run, and the flatten's failure names the features that cut a
    bend; no judging of the angle. The edge flange's result names the face its length is measured to and, on
    a sloped edge, how far a square end dips.
  - S387 (default): S283's check takes in the bend sub-features of the flange or bend just made, and names the
    configurations they are suppressed in; `model_review` gives it as a warning, not `info`.
  - S386 (default): a part with several flat patterns is flattened one at a time, each with its body and its size in
    the result, and put back; on a read-only part too. No `body` argument unless the result does not fit.
  - S388 (default, a probe, `SheetMetalService.Bend.cs`): both cases made live; the reach is then read on the faces
    that this bend moved, and the tapered zone taken if SOLIDWORKS makes it, else the refusal says so.
  - S389 (default): `sheetmetal_flatten` warns, naming the two bends, where their zones meet in the flat with no cut
    between them.
  - S410 with S416 (default, `PropertiesService*.cs`): a library appearance set by hand stays over the new material
    and is named, as S335 has a color stay; where SOLIDWORKS drops it, the server sets it again. S416: with no
    match, the three nearest names given.
  - S412 (default, `PropertiesService.ConfigTable.cs`): (b) a component's `$CONFIGURATION@` that differs becomes a
    column. (a) The code has a warning for it already (`UnreadWarning`): the test first, and with the warning there
    (a) closes on it.
  - S175 (default, `EquationBindings.cs`, `PropertiesService.cs`): after a pick-up, and after `equation_set`, each
    equation-driven dimension's value is read against its equation's; those that differ are named in a
    warning. A probe of what makes a picked-up equation drive again (setting it anew), then done or named.
  - S407 (default, `SketchEditService.cs`): the result names the origin it took and warns where the sketch's own
    lies elsewhere. Which one `origin` means does not change.
  - S408 (default, `SketchEditService.cs`, `ReferenceService.cs`): (a) `fix` on a 3D segment fixes its ends too, a
    spline by its through-points only (b); (e) `ref_plane` fixes the points it draws; (c) and (d) by the hint.
  - S415 (default, a probe, `BodyService.cs`): a box turned about each axis in turn and about one that is no model
    axis, through a point off the origin; then the check that refuses the right result (`MoveIntent`, `MoveMath`)
    mended.
- **Group 4, assemblies, and refusals and long results met often**: 15 steps.
  - S372 with S393 (default, `AssemblyService.cs`): the children still hidden counted and named in the result and in
    the listing, and the view redrawn after the change. No option to show them all: the result names them for the
    next call. S393, the like for `resolved:true`: the children still lightweight are resolved with it, and those
    that stay so are named.
  - S375 (default, `PropertiesService.cs`, `AssemblyService.cs`): the test of the item first, not yet run; then
    `config_activate` names a component whose angle mate changed side, and `asm_mate_add` warns of an angle
    range that touches 0 or 180.
  - S374 (default): the refusal probed; where SOLIDWORKS refuses a mate's own limit, the limits are widened by
    0.001° and the result says so.
  - S358 with S405 (Sonnet): the result names the other configurations the new component stands resolved in. No
    `configs` argument: `asm_component_set` has it. S405, the same line in `asm_component_move` of a fixed
    component: the configurations where it stands elsewhere.
  - S351 (default): `config_table` takes 0 for a mate's distance or angle, as `dimension_set` does; `equation_set`
    warns as `asm_mate_add` does where the side cannot be read.
  - S413 with S65 (nn) (default, a probe): two reference axes by `concentric` and by `coincident`; the hint then
    names what holds. (nn): the refusal of a negative minimum names the way by a plane behind the part.
  - S318 (Sonnet): the title clash refused before the part is opened, naming the way (a save, another title).
  - S367 (Sonnet, `FeatureManagementService.cs`): a line in `doc_rebuild`'s description: `force` on an assembly
    marks every document it loads unsaved.
  - S64 (m), (s) and (bb) (default, `PartFeatureService.cs`, `Verify/`): right results no longer refused: a cap
    merged into a face in its plane is accepted, and said; a chamfer leg clipped by a neighbour face is kept with a
    warning naming the leg and the face, and keeps the `name` asked for. (bb), a probe: a thin lens-shaped
    spot-face, whether it is refused, then a tolerance by the cut's own size.
  - S64 (y), (z) and (aa) (Sonnet): `through_all` with the direction left to auto tries the other way before it
    fails; a failed extrude names the sketch left closed and how to remove it; `config_table`'s hint names a
    dependent feature.
  - S86 (b) (default, `SketchEditService.cs`): `sketch_delete` lists the dimensions and equations that went with
    the segments, those of segments kept too; the pick-up warning probed for a freed name.
  - S85 with S414 (default, `FeatureManagementService.cs`): the dry run counts a derived sketch copy (`<n>`) and a
    member's plane and profile as going with their feature; the extrude's result names the copy it makes. S414: a
    component pattern left with nothing to pattern goes with `deleteChildren`, or is named as left.
  - S161 (default, `SketchService.cs`): the regions counted from the closed contours where SOLIDWORKS gives 0 for them.
  - S149 (c) and (i) (default): `asm_interference {summary:true}`: count, volume and pairs grouped by top-level
    component; `withOthers` as a count with the first five unless one component is named; `asm_component_list` names
    only; `doc_close`'s list of files cut by `ListTrim`. (i): `model_review` gives lightweight components as one
    line with a count, `asm_bom` with a path its first rows.
  - S149 (e) and (f) (Sonnet, `DocumentService.cs`): `doc_list` says which documents have a window and filters by
    it; `doc_close` takes a list; `sw_status` gives the user's unsaved ones as a count with the first five.
- **Group 5, interference, flexible subassemblies, and the session**: 13 steps.
  - S391 with S394 (default, `AssemblyMath.cs`, `AssemblyService.cs`): `InterferenceLine` names the inner pairs left
    out when a component named is a subassembly. S394: the overlap body's volume is compared with a tolerance no
    finer than the figure is printed.
  - S390 with S392 (default, a probe): two cubes overlapping less and less, and touching with `includeCoincident`,
    for the smallest overlap SOLIDWORKS lists, given in the check line; the same pair with one of them lightweight.
    Never skipped: the warning goes; skipped: those are named.
  - S381 (default, `AssemblyService.cs`): on a child of a flexible subassembly the places are read after a forced
    rebuild, after a refusal and after a success alike, so (a) to (c) and (e) say where the parts stand and whether
    the mate is satisfied; (d) the hint names the subassembly's own file.
  - S380 (default): `doc_rebuild` of the parent compares a flexible subassembly's fixed children with their places
    in its own file and names those that differ, with the way round; `asm_component_set {flexible:true}` says that
    it takes the file's poses.
  - S382 (default, `FeatureManagementService.cs`): (a) the mate's own state read after the rebuild, a mate not
    satisfied named and not reported as set; (b) a warning where an open parent shows another configuration of the
    document than the one set.
  - S399 (default, `SwSession.cs`, `Prefs/PreferenceJournal.cs`): at an attach to a new SOLIDWORKS process this
    server's own pending entries go through the same restore as a dead server's.
  - S398 with S397 (default): a name with a `/` turns `allLevels` on. S397, a probe on some 440 patterned components
    of what costs the time; the constrained state then read last, and the rows read so far given with a warning when
    the limit nears.
  - S395 (default, a probe): what holds `NeedsRebuild2` on a part of several bent configurations; then a part whose
    flag a forced rebuild does not clear is not rebuilt for again, nor called waiting.
  - S396 (default, `Com/StaDispatcher.cs`): a read's wait counts from the last call that ended ahead of it, not from
    its own start, up to a limit below the client's own; a write keeps its 20 s. The `BUSY` text gives the times
    S278 waits for, and says to send long reads one by one.
  - S403 (default, a probe, `Documents/DocumentRegistry.cs`, `DocumentService.cs`): (a) which read or rebuild leaves
    a loaded document refused, then S230's gap closed; (b) a window this server's own `doc_activate` gave counts as
    the server's; (c) and (d) by the same rule where it reaches them.
  - S406 (default, a probe): the axis read in the assembly for each configuration, by the server and by the raw
    call. The server's reading: mended. SOLIDWORKS' own: a warning, or the item stays Open with what was read.
  - S400 (default, a probe): the same opens and closes by the server and by a bare client, the private bytes after
    each. References the server holds are let go at `doc_close`; SOLIDWORKS' own growth becomes a usage line on when
    to restart.
  - S401 with S402 (default, a probe): the second open of a large assembly, and `doc_close` of a read-only part
    right after `appearance_list` and `model_info`, ten times over, each with what the server still holds of the
    closed one (S304's cause). Not met: both stay Open with what was tried.
- **Group 6, new options and tools** (the owner's choice; each in its cheapest form, paid for by trimming): 13 steps.
  - S361 (a) (default): `drw_view_add` places a named view with its configuration, the view's edges checked
    against that configuration after a forced rebuild, a warning where they are another's.
  - S361 (b) (default): the bodies a view shows, on `drw_view_edit`, read back; a body added later named by `drw_info`.
  - S361 (c) (default): a view's angle on the sheet, on `drw_view_edit`.
  - S361 (d) (default): text before and after a dimension's value, the Ø or R kept when a prefix is given.
  - S65 (f) (default, `SketchService.cs`): a slot drawn with its four tangents and the equal arcs, so its centres
    and width define it; a slot whose relations SOLIDWORKS refuses is kept, with a warning.
  - S65 (gg) (Sonnet): `sketch_add`'s polyline takes an option for horizontal and vertical on axis-parallel sides,
    off by default.
  - S65 (l) (Sonnet, `FeatureManagementService.cs`): `massUnit` on `doc_units_set`, by the two preferences the item names.
  - S105 (default): features named, or by kind (planes, sketches, a member's profile sketches), hidden or shown,
    read back, on `feature_suppress_set` or a tool of its own, whichever costs less of the catalog;
    `model_review` names a sketch left shown.
  - S356, the reading (default, `Files/StoredReferences.cs`, a new tool `doc_references`): per reference the path
    stored, the file that loads and whether it is there, a difference flagged; the stored path read from the
    file and never from an open document of the same name; nothing is opened.
  - S356, where used (default): the same over a folder, a limit and a count of files read in the result.
  - S224 with S65 (jj) (default, `AssemblyService.cs`): `originMm` and `rotation` on `asm_replace`, as `asm_insert`
    has; `keepFixed` on `asm_component_move`; `flexible` with `configs:"all"`; the move's `rotatedDeg` said to be
    from the old orientation.
  - S376 (a), a probe (default): a limit or driving mate stepped through its range by its dimension, each step
    rebuilt, on a hinge and a slider; whether every follower moves and the end state comes back whole. Not
    found: the item stays Open with the probe, and the next step is closed unrun.
  - S376 (a) and (c), the tool (default): `asm_mate_drive`: the steps, the boxes, the clashes and which components
    followed, the mate put back as it was; a limit mate marked in `constrained`'s result.
- **Closed at planning**: S92 and S237, on the owner's word.
- **Out of this run**: S4, S7, S10 to S12, S33, S34, S60, S109, S232, S234 and S256 (parked); S361 (e) to (h) and
  S376 (b), not offered; S185 (d), left out by the owner 2026-12-05; S188 (its last point, the owner's choice); what
  is left of S64 ((b), not reproduced), S65, S80 (b), S94, S96, S99, S162, S179 (e), S192 (g), S235, S245, S246,
  S258, S295 and S308: for the next plan. The items in Waiting whose proof is a session that meets their case
  are not run; one that a step or a check meets is sorted.
  Added 2026-12-30: S411, S149 (g) and (h), S361 (i) and S65 (ll), offered that day and not picked; S308, near
  S401's probe, which only writes down what it sees of it.

### Lessons

The lessons at the end of `closed_items.md` (`## Run 2026-11-27`, `### Lessons`) hold for every live test and probe
of this run, and each brief carries those that bear on its step.

### Opening answer

2026-12-28, the owner, in one `AskUserQuestion` call:

- Grants: **"Semua, di sesi baru (Recommended)"**: "Lanjut dari grup ke grup tanpa berhenti. Sesi ini sudah berat
  karena baca semua item, jadi run mulai di sesi baru dengan satu kalimat yang kukasih. Kalau sesi lain sedang
  tersambung ke SOLIDWORKS, server sesi itu tidak dimatikan: langkah yang tidak butuh SOLIDWORKS jalan dulu. Tanpa
  PR upstream." Its question named what is granted: "Izin untuk run ini, berlaku di setiap grup sampai selesai tanpa
  nanya lagi. Yang dipakai: push sw2023, tag build-<stamp>, halaman release tanpa file, registrasi exe baru di semua
  proyek yang mendaftarkan solidworks-mcp (sekarang claude_solidworks, clove sorter dengan env VBA-nya tetap, dan
  solidworks-mcp), uji skenario headless dari claude_solidworks berikut stop dan resume-nya, commit entry uji itu,
  dan restart SOLIDWORKS kalau hang."
- Scope: **"3 grup, 33 langkah (Recommended)"**, its question saying: "Usulan (Proposed) di tiap item dipakai
  sebagai keputusannya."
- New options, all four, in a group of their own at the end: **"Gambar: S361 (a) sampai (d)"**, **"Sketch dan
  satuan"** (S65 (f), (gg) and (l), S105), **"Referensi file: S356"**, **"Gerak assembly: S376 dan S224"**.
- Extras, all four: **"Tutup S92"**, **"Tutup S237, kalau memang sudah"** ("Pilih ini hanya kalau vba_run di clove
  sorter sudah tidak lagi meminta persetujuanmu tiap panggilan"), **"Probe test yang mengganggu rilis"** (S158 and
  S296, in the first group), **"Hint lama di S64"** ((j), (n), (o), (p), (t), (u), (v), (w), (x), 5 steps, with the parts).

Decided 2026-12-28 in the plan, not the owner: the decisions under *Items* that a "Proposed" left open; S351, S367 and
S161 in group 3 and not with the parts, because group 2 with the old hints would hold 18 steps; S350, S159, S79 (a),
S364, S149 (d) and S65 (jj) joined to steps in the same code, because each is a line or a small option there.

2026-12-30, the owner, asked to put the new items into the run if one was active ("kalau ada gabungin item baru ke dalam run"), then in one
`AskUserQuestion` call:

- Scope: **"Semua, 6 grup (Recommended)"**: "53 jadi 85 langkah: S378 sampai S420 (kecuali S411, lihat pertanyaan kedua) plus bagian kecil di
  S64, S65, S149. Yang filenya sama digabung ke langkah lama. Tambah 2 grup, masing-masing satu build, live test penuh (di run lalu 1 jam 52
  menit sampai 4 jam 21 menit) dan satu uji skenario." Its question said that the grants of 2026-12-28 hold for every group, and that the
  changed plan is committed and pushed to `sw2023`.
- New options (S149 (g) and (h), S361 (i), S411, S65 (ll)): the question came back with no answer; it said that what is not picked stays Open.

Decided 2026-12-30 in the plan, not the owner: the decisions of the new steps under *Items*, where a "Proposed" left a choice; the renumbering, so
that wrong results come before new options; S175, S370 and S368 with S350 moved to group 3, because group 2 would have held 18 steps.

### Where the run stands

- [x] Phase 1: the opening question asked and answered (2026-12-28; items added 2026-12-30)
- [ ] S366 with S149 (d): committed
- [ ] S371: committed
- [ ] S363: committed
- [ ] S409: probed, committed
- [ ] S365: probed, committed
- [ ] S359: committed
- [ ] S369 with S364: probed, committed
- [ ] S360: committed
- [ ] S362: probed, committed
- [ ] S377: committed
- [ ] S417: committed
- [ ] S418: committed
- [ ] S419: committed
- [ ] S158: probed, committed
- [ ] S296: probed, committed
- [ ] Group 1: full live tests and release (build: )
- [ ] Group 1: scenario test (session id: ), its entry committed and sorted
- [ ] S354: committed
- [ ] S353 with S378: committed
- [ ] S379 with S420: committed
- [ ] S82 (b) with S311: committed
- [ ] S168: committed
- [ ] S357: committed
- [ ] S404: committed
- [ ] S373: committed
- [ ] S352 with S355: committed
- [ ] S64 (j), (n) and (t), S159 and S79 (a): committed
- [ ] S64 (u) and (v): committed
- [ ] S64 (o): probed, committed
- [ ] S64 (p): probed, committed
- [ ] S64 (w), (x) and (cc): committed
- [ ] S65 (kk), (mm), (oo) and (pp): committed
- [ ] Group 2: full live tests and release (build: )
- [ ] Group 2: scenario test (session id: ), its entry committed and sorted
- [ ] S384 with S385: committed
- [ ] S383: probed, committed
- [ ] S370: committed
- [ ] S368 with S350: committed
- [ ] S387: committed
- [ ] S386: committed
- [ ] S388: probed, committed
- [ ] S389: committed
- [ ] S410 with S416: committed
- [ ] S412: committed
- [ ] S175: committed
- [ ] S407: committed
- [ ] S408: committed
- [ ] S415: probed, committed
- [ ] Group 3: full live tests and release (build: )
- [ ] Group 3: scenario test (session id: ), its entry committed and sorted
- [ ] S372 with S393: committed
- [ ] S375: committed
- [ ] S374: committed
- [ ] S358 with S405: committed
- [ ] S351: committed
- [ ] S413 with S65 (nn): probed, committed
- [ ] S318: committed
- [ ] S367: committed
- [ ] S64 (m), (s) and (bb): committed
- [ ] S64 (y), (z) and (aa): committed
- [ ] S86 (b): committed
- [ ] S85 with S414: committed
- [ ] S161: committed
- [ ] S149 (c) and (i): committed
- [ ] S149 (e) and (f): committed
- [ ] Group 4: full live tests and release (build: )
- [ ] Group 4: scenario test (session id: ), its entry committed and sorted
- [ ] S391 with S394: committed
- [ ] S390 with S392: probed, committed
- [ ] S381: committed
- [ ] S380: committed
- [ ] S382: committed
- [ ] S399: committed
- [ ] S398 with S397: committed
- [ ] S395: probed, committed
- [ ] S396: committed
- [ ] S403: probed, committed
- [ ] S406: probed, committed
- [ ] S400: probed, committed
- [ ] S401 with S402: probed, committed
- [ ] Group 5: full live tests and release (build: )
- [ ] Group 5: scenario test (session id: ), its entry committed and sorted
- [ ] S361 (a): committed
- [ ] S361 (b): committed
- [ ] S361 (c): committed
- [ ] S361 (d): committed
- [ ] S65 (f): committed
- [ ] S65 (gg): committed
- [ ] S65 (l): committed
- [ ] S105: committed
- [ ] S356, the reading: committed
- [ ] S356, where used: committed
- [ ] S224 with S65 (jj): committed
- [ ] S376 (a): probed, committed
- [ ] S376 (a) and (c), the tool: committed
- [ ] Group 6: full live tests and release (build: )
- [ ] Group 6: scenario test (session id: ), its entry committed and sorted
- [ ] The report

## Open

### S4 - `drw_dimension_add` keeps wrong values: a supplement reported as a match, an angle for `vertical` - OPEN 2026-11-09, parked: waits on upstream

Upstream: issue #5.

**Upstream: issue #5, open.**

### S7 - `dimension_set` accepts a change that splits the body - OPEN 2026-11-09, parked: waits on upstream

Upstream: issue #4. Usage:
read `bodies` in the result after each `dimension_set`. A model driven by global variables
changes through `equation_set`, whose result has no `bodies`: read `model_mass` after it
until the build with S37 (b), then `model.bodies` in its result.
Met again 2026-12-24 (findings 2026-12-24, "scenario test of group 11", point 5), build
`20261224-200437`, by another tool: a `config_table` value of a global that made a bore wider than
the block left two bodies, reported `ok` with no warning and no body count, where `equation_set`
gives `bodies`.

**Upstream: issue #4, open.**

### S10 - Drawing format and title block - OPEN 2026-11-09, parked: taken up when a job needs it

Precision and decimal separator of drawing
dimensions, parentheses for reference dimensions, `n×` in hole callouts, DWG NO from a
property, material and weight, section label text and place, unaligning a view, rotating
a projected view (a side view projected from a top view came rotated 90°). Upstream
ROADMAP T10.3, T10.10, T10.12 partly. Not yet decided which to build. Usage for hole
callouts until then: model holes as one feature plus a pattern, end condition through, so
the callout gets `n×` and "through". Parked 2026-11-11 by the owner: taken up when a job
needs it.
Met again 2026-11-18 (findings 2026-11-18, "a two-sheet A3 drawing of a 16-member weldment
part", point 5), build `20261118-060615`: dimensions at two decimals with a comma
(`1200,00`), the title block not filled.
Met again 2026-11-18 (findings 2026-11-18, "a custom sheet format made from the ISO one with
`vba_run`", points 2 and 3), the same build: a custom format made with `vba_run` in 4 calls,
and it held. `DrawingDoc.EditTemplate`; the format sketch's lines from
`GetActiveSketch2().GetSketchSegments()`, selected by `Select4(True, Nothing)` when both ends
lie in the block's box, deleted by `Extension.DeleteSelection2(0)`; the format's notes from
the sheet view's `GetFirstNote` chain, selected by `Annotation.Select2(True, 0)`
(`Select3(True, Nothing)` selected none, with no error); new lines by
`SketchManager.CreateLine` with `AddToDB = True`; notes by
`ModelDoc2.InsertNote("$PRP:""Name""")`, then `SetTextFormat` and `SetPosition2`;
`DrawingDoc.EditSheet`; `Sheet.SaveFormat(path)`. `drw_sheet_setup {format}` then read the
new format back, `titleBlockMm` found from its lines. And `drw_annotation_list
{format:true}` gives a format note's resolved text, not its link: an empty field reads `""`,
and which property fills it cannot be told without `vba_run` (`Note.PropertyLinkedText`).
Proposed by the session: a tool for the format on these calls (delete in a box, add lines,
add linked notes, save the format), and the link listed beside a note's text.
Met again 2026-12-08 (findings 2026-12-08, "a small machined bracket (six features) and its A3
drawing", point 2), build `20261130-090728`: a drawing's dimensions in the PDF at two decimals
with a decimal comma (`120,00`, `R8,00`). Nothing new.
Met again 2026-12-28 (findings 2026-12-28, "a floor layout", point 6; "a four-sheet A3 drawing", point 10; "a three-sheet drawing of a multibody
part", point 2), build `20261225-081247`: dimensions at two decimals with a comma (`1999,97`), and no tool sets the precision. New, a way that held:
`vba_run` with `SetPrecision3(0, 0, 0, 0)` on every display dimension of three sheets, one call. A view's angle and a dimension's own
text, met in the same entries, are in S361.
Met again 2026-12-30 (findings 2026-12-30, "some 130 shop drawings", point 9; "the same shop drawings checked", point 4), build `20261225-081247`:
`drw_dimension_add` has no field for a dimension's precision.

### S11 - No dimension to a section's cut face - OPEN 2026-11-09, parked: taken up when a job needs it

`drw_dimension_add` takes model entities only.
Parked 2026-11-11 by the owner: taken up when a job needs it.

### S12 - Section orientation is not in the tool description - OPEN 2026-11-09, parked: waits on upstream

Arrow side and view direction
(findings 2026-11-09, point 12). Upstream: proposed in PR #1's text; a description change
when PR #1 is settled.

### S33 - No equations linked to a file - OPEN 2026-11-11, parked: taken up when a job needs it

From reading the source (findings 2026-11-11,
first entry, point 1): `equation_set`, `equation_list` and `equation_delete` act on one
document, and nothing reaches `IEquationMgr.FilePath` or `LinkToFile`. A design of several
part files that share key sizes holds each as its own global variable per part: a change
is one `equation_set` per part, and one made by hand in one part does not reach the others.
`asm_part_new` with a face (T9.22 partly, T9.23 not built) and `part_derive` `insert`
(solids, surfaces, material) do not cover it. Local: link, unlink and read a document's
external equation file, `equation_list` naming each variable's source; general, fit for a
PR. Parked 2026-11-11 by the owner: taken up when a design of several parts needs it.
Met 2026-11-13 (findings, "a revolved part remade", point 6): four key sizes of one part
typed again as global variables in a second part, one `equation_set` in each per change.

### S34 - Reading and checking a model costs a caller listings and judgment - OPEN 2026-11-11, parked: taken up when a job needs it

From reading
`ROADMAP.md` and the tool reference (findings 2026-11-11, first entry, points 2 to 4).
(a) `model_review` against a rules file (T20.8, partly built): a feature left with its
default name, a fillet or chamfer before the last boss, cut or hole, a sketch on a face or
edge of a later feature, a literal dimension where a global variable of that meaning
exists, no global variable at all. A caller now checks these from `feature_list`. (b)
Explain a model in one call (T20.7, not built): each feature with the dimensions that drive
it, sketch relations and fragile references, in place of `model_info`, `feature_list`,
`dimension_list` and `equation_list`. (c) Session export as a replayable recipe (T3.15,
not built), an idea for now. Upstream roadmap items; (a) first if built. Parked 2026-11-11
by the owner: taken up when a job needs it.
A line 2026-12-28 (findings 2026-12-23, "a bought part's envelope redrawn", point 7), build `20261222-182557`: `face_list` in an assembly with `near` in
assembly mm, `parallelTo` and `withinMm`, no `component`, gives both parts' cylinders at a hole with `axisOriginMm` in the assembly, 2 to
6 rows: the shortest way met to check bolt holes across parts, and no usage note names it.

### S60 - What a session cannot tell about the process it runs on - OPEN 2026-11-12, parked: (a) not reproduced, taken up when met again

On build
`20261112-091908`. (a) `sw_status` and `doc_activate` gave `dirty:false` for a part
holding ~2 hours of unsaved work from the session before, a second server process listed
in `otherServerPids` (findings 2026-11-12, "a printed part's tree deleted", point 1): a
session trusting it would have left the work unsaved. (b) `NOT_CONNECTED: SOLIDWORKS is
running … but can't be reached over COM`, with another server process listed, the hint
naming privileges only (findings 2026-11-12, "a two-part assembly", point 5). (c) `sw_connect` after a restart that had not happened gave
the same PID with no word (findings 2026-11-12, "a second helical part", point 2; bears on
S16). (d) `sw_connect` warns "revision 31.3.0 is untested (tested: 33.x = 2025)" on a
build made and tested on 2023 (findings 2026-11-12, "a two-part assembly", point 2); the
same check as M0's live test that expects `33.` (S2, S17). Local: (a) probe how `dirty`
is read and whether another process's changes hide it; (b) the hint names the other server
process; (c) "same process as before" or "a new one"; (d) the fork's tested revision is
31.x. Taken into the run of 2026-11-13: (a) a probe first, fixed in the run when it shows
the cause; (b) and (c) as proposed, no choice in them. (d) Decided 2026-11-13 by the
owner: on `sw2023` only, the tested revision 31.x, M0's live test with it; not for
upstream. (b) to (d) fixed in the run of 2026-11-13; (a) probed, its cause not found,
still open. (a) The probe: `dirty` is SOLIDWORKS's own `IModelDoc2.GetSaveFlag`, read the
same way by `doc_list`, `sw_status` and `doc_activate` (`DocumentService.Info`); nothing in
the server sets or clears it (no `SetSaveFlag`). Live on 2023 SP3, a part saved and then
changed read `dirty:true` in all three after a change by the server, and after a change
made by another process through COM (a VBScript client setting a dimension and
rebuilding, the way a second server process would); it stayed true through
`model_export` (STL, 3MF, STEP, PNG, PDF, Parasolid), `view_screenshot`, `doc_save`
`copy`, `doc_undo` back to the saved state, `feature_rename`, `feature_suppress` and back,
`doc_rebuild` `force`, a sketch, `feature_delete`, and 13 minutes idle with SOLIDWORKS'
auto-recover on (every 10 minutes); only a save cleared it, and a call refused before any
change left it false. So another process's changes do not hide it; what cleared it in that
session is not known (a save the session did not make, by the user or by a tool that saves
another document, is left). Kept as
`M0LiveTests.Dirty_reads_unsaved_changes_made_through_another_process` (passes on the code
before and after). Usage until found: a part opened before the session, of unknown
history, is saved or asked about, never closed on `dirty:false` alone. (b) Cause: the
`NOT_CONNECTED` text named only "still starting" and privileges. Fix: the error (now
`SessionNotes.Unreachable`) names each other `solidworks-mcp` process with its start time,
"an older build or another session", and the hint says it may have started SOLIDWORKS at its
own level or be stuck in a call, never to end it, and to ask the user to close that session
or restart SOLIDWORKS; with no other process the text is as before. (c) Cause: the result
carried the PID only. Fix: `sw_connect` gives `processStarted` and `process`: "same as
before" (the same PID and start time as the instance this server was last attached to, kept
across a lost connection), "a new one (before: pid …, started …)", or "first connection of
this server". (d) Fix: `sw_connect` warns of an untested revision unless it is 31.x
(2023), `SessionService.TestedMajor`; `M0LiveTests.Connect_reports_the_revision` expects
`31.` and no warning. Before, on the code before the fix:
`Connect_reports_the_revision` failed ("Assert.Null() Failure: … SOLIDWORKS revision 31.3.0
is untested (tested: 33…"), and the new
`Connect_says_whether_it_found_the_same_SOLIDWORKS_process_as_before` failed ("Sub-string
not found … "process":"same as before""). (b) and (c)'s "a new one" cannot be shown live
(another server holding COM, a SOLIDWORKS restart mid-test): unit tests instead,
`SessionNoteTests` (6, the logic in the interop-free `SessionNotes.cs`, compiled into the
unit tests). After: both pass, with `Status_names_the_commit_…`,
`Status_gives_a_failed_call_s_error_code_…`, `A_modal_dialog_returns_DIALOG_BLOCKING_…`,
`Dirty_owned_documents_need_save_or_discard` and the new dirty test, 7/7 live; unit tests
284/284; `check_repo` ok; no description changed. Made stricter: none. Decided 2026-11-13
by the run, not the owner: (1) "before" is the instance this server process was last
attached to, through any call, not a previous server's, because a new process has no
connection of its own to compare and says "first connection of this server"; (2) the same
PID with another start time reads as a new process, because Windows reuses PIDs; (3) (a)
stays open with a usage line rather than a change to how `dirty` is read, because the probe
found the reading right in every case it tried. Local: (b) to (d) on `sw2023`, `7601276`;
in build `20261114-024455`. Upstream: not yet decided; (d) never.
Held in the scenario test of build `20261114-024455` (findings 2026-11-14, point 6): (c)
"same as before" and, after a restart, "a new one (before: pid …)"; (d) no revision
warning; (b) is not named in the entry. Those parts closed 2026-11-14 on the owner's word;
the item stays Open for (a).
Parked 2026-11-16 by the owner: (a), probed 2026-11-13 and not reproduced, taken up when
met again; the usage line above holds.
(e) Sorted out of the entry of 2026-12-03 ("a weldment frame's member with a lost path
segment", point 3), on build `20261130-090728`: with a large assembly open and about 850 MB of physical
memory free, `sw_status` ran 65 to 90 s, every other call came back `BUSY`, then `doc_list`
`TIMEOUT` at 50 s; SOLIDWORKS used about 1 CPU s/s with a 400 MB working set against 1.3 GB
private (paging). After a restart, the part opened alone first and the assembly last, calls
took 1 to 20 s. Nothing the server reported named memory as the cause. Proposed by the
session: `sw_status` reports free physical memory and SOLIDWORKS' working set against its
private bytes. Local. Not decided.
Decided 2026-12-05 by the owner: (e) taken into the run of 2026-11-27, group 5: `sw_status` reports free memory, the working set and private bytes, warning when SOLIDWORKS pages; (a) stays parked (`## Run 2026-11-27`).
Met again 2026-12-11 ((e); findings 2026-12-11, "a symmetric printed part of two side walls",
point 2), build `20261130-090728`, before group 5's build that is to hold (e): 972 MB free of
7.5 GB and SOLIDWORKS' working set at 92 MB (paged out); every call on a part of 20 features
took 22 to 35 s, six tools ran past their 50 s limit and completed late, `sw_status` past its
15 s twice, and nothing the server returned named memory. After a restart with one part open
the same calls took 1 to 5 s.
(e) fixed 2026-12-20 in the run of 2026-11-27, group 6, split out as S275 (Waiting): `sw_status`
reports free memory, the working set and private bytes, and warns. The item stays Open, parked,
for (a).
Met again 2026-12-19 ((e); findings 2026-12-19, "an unattended run of four days", point 20),
builds up to `20261218-122110`: SOLIDWORKS held 6.5 GB private with no document open after about
three hours of steps; closed, free memory went from 1.2 to 3.6 GB; restarted between steps from
then on. Wanted, as (e): `sw_status` gives the process's memory.

### S64 - Feature calls refused, failed or counted wrong, with hints that miss - OPEN 2026-11-12

On build
`20261112-091908`. (a) A blind cut from a plane inside the body whose end lies outside it
was refused, "no floor face at 13 mm … (planar faces at 0, 0 mm)", while right; kept with
`keepOnFailure` (findings 2026-11-12, "a part of extrudes", point 4; bears on S40, whose
fix passes a cut with no floor face at all). The same point: a second feature from a
consumed sketch worked, which the description does not say. (b) `feature_extrude` boss
toward +X from an offset plane failed `FEATURE_FAILED` (nothing created), `reverse` built
at once; the hint did not apply ("a part's body raised", point 3). (c) `feature_fillet`
and `feature_chamfer` of 1 mm over a tangent chain failed five times, `FEATURE_FAILED`,
the hint "a radius too large" on faces 7 and 10 wide; 0.5 went through (2026-11-13, "a
plate's two ends", point 1). Proposed: retry per edge and name the one that fails. (d)
`feature_delete` of three named features failed `VERIFY_FAILED` after removing two of
them, and the dry run had not said the call would need `deleteChildren` ("a printed part's
walls", point 3): a failure that changed the model. (e) `sketch_constrain` with a
reference `{name:"Line1", sketch:"<other>"}` resolved to the open sketch's `Line1` ("a
printed part's tree deleted", point 2). (f) `sketch_add` of one hexagon on a planar face
reported `regions: 2`, on a plane 1 ("a second helical part", point 3). (g)
`feature_sweep` merged into a body warned that the start face (109.52 mm²) is smaller than
the profile (155.295), the difference inside the existing body: a false alarm on a merged
sweep ("a helical screw part", point 3). Taken into the run of 2026-11-13: (a), (d), (e),
(f), (g), no choice in them: (a) by S40's rule, the cut passing on its volume; (d) the
delete's arguments checked before the first removal, so a refusal changes nothing. (b) a
probe first. (c) offered 2026-11-13 and not chosen; stays open. **Done in the run of
2026-11-13: (a), (d), (e), (f) and (g)** (in that order: (e) and (f), then (a), (d), (g)).
**Left open: (b)**, probed and not reproduced, **and (c)**, not chosen. (e) Cause: the sketch
tools' resolver did resolve `{name, sketch}` and `{at, sketch}` in the named sketch, but
then dropped duplicates by label, and a segment's label is its name alone ("sketch
segment Line1"), so the other sketch's `Line1` was dropped as the open sketch's (a point
the same way, by its coordinates, which are its own sketch's). Fix
(`SketchEditService.SameEntity`): two segments are one only when name and owning sketch
match, two points only in the same sketch; an entity of another sketch is labelled "… of
<sketch>" in `resolved`. `sketch_constrain`, `sketch_relation_add` and
`sketch_dimension_add` share that resolver (`Refs`), so all three are fixed. (f) Cause:
`regions` was `ISketch.GetSketchRegionCount()`, which on a face counts the region the
face's edges close around the sketch (probed: the second region's edges are the face's 4
and the hexagon's 6). Fix (`SketchService.Contours`): when the count exceeds the closed
contours, a region counts only when every edge of it lies on the sketch's own contour
edges (compared by geometry: the COM objects are never the same). Decided 2026-11-13 by
the run, not the owner: the edges are read only when `regions` exceeds the closed
contours, because a region closed by model edges adds to the count past them and every
`sketch_add` and feature reads the contours, where an edge read costs a few COM calls.
Before, on the code
before the fix:
`Constrain_relates_a_segment_to_the_segment_of_the_same_name_in_another_sketch` failed
"Step 1 of 1 (collinear relation) failed: 'collinear' needs 2 different entities; some
references name the same one.",
`Dimension_and_relation_take_a_point_in_another_sketch_on_a_segment_of_the_same_name`
failed "'entities' names the same entity twice.", and
`Regions_count_the_sketchs_own_closed_regions_on_a_face_as_on_a_plane` failed "Expected:
1, Actual: 2" for the hexagon on the face. After: the three pass, with the pierce,
merge, relation, constrain, dimension-argument, info, convert-of-a-face and sketch-add
tests of `SketchEditLiveTests` and two face sketches of `ModellingLiveTests`, 17 of 17
live; unit tests 278 of 278; `check_repo` ok; no description changed. Made stricter:
none (duplicates are still dropped within one sketch; the regions check reads only when
the count exceeds the closed contours, and on a plane it kept the one region of a
hexagon crossed by a line, where SOLIDWORKS reads 0 closed contours). Local: (e) and (f) on
`sw2023`, `9e65c62`; in build `20261114-024455`. Upstream: not
yet decided.
(a) Cause: a blind cut from a plane inside the body leaves a planar face on that plane,
where it starts; S40's rule passed a cut with no floor only when every planar face lay at
the asked depth, so the start face at 0 mm made it a failure. Fix (`ExtrudeIntent`): for
a blind cut a face at 0 mm counts as no floor, once every face of the cut lies on the
asked side of the sketch plane (a cut gone the other way has its faces behind it); the
cut then passes on its volume with S40's line "no floor at 13 mm: the cut broke out …".
A floor at another depth is still refused, and a cut that ends inside shows its floor.
The second feature from a consumed sketch: `sketch`'s description now says "a used one
too". Before, on the code before the fix,
`A_blind_cut_from_a_plane_inside_the_body_that_leaves_it_passes_on_its_volume` failed
"no floor face at 13 mm along [0, 1, 0] (planar faces at 0 mm)". After: it passes (the
cut out through the top, a second cut from the same consumed sketch out through the
bottom, a 5 mm pocket from the same plane with its floor), with S40's test, the cut, mid
plane, oblique, buried-boss and box tests of `M0LiveTests` and the engraved text of
`ModellingLiveTests`, 8 of 8 live; `ContractTests.Tool_catalog_follows_the_conventions`
and `--check-catalog` ok (247.7 KB); unit tests 278 of 278; `check_repo` ok. Made
stricter: none (a check made looser, for blind cuts with a face on the sketch plane
only). (b) Probe, 2026-11-13: a boss along +X from offset planes parallel to Right on a
100 × 20 × 60 block, 17 cases, `normal`, `+x` and `reverse`: the profile sharing the top
face, a side face, an edge line or a corner point with the body, straddling or beside a
face's edge, on the body's ±X faces, clear of the body, `merge` false. None returned
nothing: each built and verified, or failed a check for its own reason (a profile inside
the body: "no faces"; a boss from outside ending inside the body: "no cap face", as S40
leaves a boss). The fault was not reproduced and its cause is not known, so the hint is
not changed. Decided 2026-11-13 by the run, not the owner: (b) stays open with no code
change, because a hint written for a cause no probe showed would miss as the one now
does; a repro needs the session's own part. Local: (a) on `sw2023`, `576a1c2` (which
records (b)'s probe too); (a) in build `20261114-024455`. Upstream: not yet decided.
(d) Cause: the delete checked only for children outside the list. A plane, the boss
sketched on it and the boss's mirror, all three named, had none, so the call went to
SOLIDWORKS without `swDelete_Children`, and SOLIDWORKS then deleted the parent alone (live:
the plane went, the boss and the mirror stayed), a `VERIFY_FAILED` that had changed the
model. A dry run that met dependents listed them and did not say the call would refuse. Fix
(`FeatureManagementService.DeletePlan`, `Dependents`): when a target is the parent of a
feature the list removes, every child being planned, the delete passes
`swDelete_Children`, which then removes no more than the plan; a kept absorbed sketch whose
parent is another target (the boss's sketch on the plane, without `deleteAbsorbed`) is a
dependent, as is a feature made from an absorbed sketch that goes (a second extrude from a
consumed sketch, a body of its own); the refusal is built before anything is removed, and
the dry run warns with it word for word ("The real call would refuse it and change
nothing: INVALID_ARGUMENT: …"). Decided 2026-11-13 by the run, not the owner: the option is
passed only when a target is the parent of a planned feature, not on every delete with no
outside dependents, because that is the case SOLIDWORKS got wrong and every other delete
keeps the call it had. Before, on the code before the fix,
`Feature_delete_of_a_plane_its_boss_and_the_boss_s_mirror_removes_all_three_or_nothing`
failed first on the dry run's missing warning ("Filter not matched in collection"), and
with that line left out, "VERIFY_FAILED: 'Boss-Extrude2', 'Mirror1' still exist after the
delete (removed: 'Plane1')";
`Feature_delete_of_a_sketch_another_feature_uses_refuses_before_removing_anything` failed
"Expected: ["Boss-Extrude2"], Actual: null" (the dry run listed no dependent).
`Feature_delete_of_a_feature_with_its_child_in_the_same_list_removes_both` (an extrude and
its fillet) passed before too and is kept as the guard on the option. After: the three
pass, with the eight other delete tests of `FeatureManagementLiveTests` (fillet, parent
refused, child's sketch, absorbed kept, equations listed and deleted, the name that picks up
equations, the user's documents refused), 11 of 11 live; unit tests 278 of 278;
`check_repo` ok; no description changed. Made stricter: a kept absorbed sketch on a plane
that goes and a feature made from a sketch that goes are now dependents, refused without
`deleteChildren` (before, both went to SOLIDWORKS unchecked); the
single-feature deletes of those tests are not refused. Local: (d) on `sw2023`, `fe1a1af`;
in build `20261114-024455`. Upstream: not yet decided.
(g) Cause: the start-face check compared the sweep's planar faces in the profile plane with
the area the profile sketch encloses, merged or not; a merged sweep has no start face where
its profile lies inside the existing body, so a profile partly buried warned "SOLIDWORKS may
have used only some of its contours". The same case, with a second contour clear of the
body, failed `VERIFY_FAILED` on the volume: the body count grew, so the sweep was taken as
unmerged and its volume compared with profile area x path length. Fix
(`AdvancedFeatureService.SweepIntent`, `AdvancedFeatureLogic.StartFace`, `InteriorPoints`,
`Topology.InsideSolid`): on a merged boss sweep whose start face is smaller, the profile's
region is sampled (a 16 x 16 grid, holes and a quarter cell along the contours left out),
the points off the start face are ray-cast against the solid bodies after the sweep (a ray
each way, an odd count of hits on one body both ways is inside), and when every one is inside,
the result's checks say "the start face is … mm², but the profile sketch encloses … mm²: the
rest lies inside the existing body" instead of the warning, and the volume is not compared.
A point outside the bodies, or on a face of one, keeps the warning ("; not all the rest lies
inside the existing body"), as do an unmerged sweep, a cut, and a start face larger than the
profile. Decided 2026-11-13 by the run, not the owner: a start face smaller than the profile
with no sampled point off it (a sliver between grid points) still warns, and a point on a
body's face counts as not inside, because the check can let a merged sweep off only on
points it has shown to be inside; and a buried profile also stops the volume comparison when
the body count grew, because part of that sweep merged, which the count alone did not see. A
sweep that really dropped a contour was not produced live: SOLIDWORKS 2023 swept both of two
disjoint circles, and crossing contours are refused before the call; the warning side is
shown by `Points_inside_a_body_are_told_from_points_outside_and_on_its_faces` (inside, outside
and on two faces of a block) and the offline `StartFace` test. Before, on the code before the
fix,
`Sweep_merged_with_part_of_its_profile_inside_the_body_does_not_warn_of_lost_contours` failed
on its first sweep (a circle r 5 half in a block) "Assert.DoesNotContain() Failure: Filter
matched in collection ["The sweep's start face is 39.27 mm², but the profi"···]", and the
same with a second circle clear of the block failed (probe) "VERIFY_FAILED: … the swept volume
is 4445.354 mm³ vs profile area 67.544 mm² x path length 60 mm = 4052.655 mm³". After: it
passes (the circle, a ring r 5 / r 2, and the two circles, each with no warning and its
volume), with the ray test and the eight other sweep tests of `AdvancedFeatureLiveTests`
(line, slot, spring, circular profile, cut, twist, refusals, profile off the helix start),
10 of 10 live; `AdvancedFeatureLogicTests` 26 of 26 (two new: `StartFace`, the ring's
interior points); unit tests 278 of 278; `check_repo` ok; no description changed. Made
stricter: none (the warning and the volume comparison are let off for merged boss sweeps
only, on points shown inside). Local: (g) on `sw2023`, `9a46c32`; in
build `20261114-024455`. Upstream: not yet decided.
Held in the scenario test of build `20261114-024455` (findings 2026-11-14, point 6): (a);
(d), the dry run's refusal word for word; (e); (f); (g). Those parts closed 2026-11-14 on
the owner's word; the item stays Open for (b) and (c).
(h) Added 2026-11-16, on build `20261112-091908` (findings 2026-11-13, "two printed
plates", point 3): `feature_pattern_linear` of a rib and its own linear pattern together
failed "SOLIDWORKS created no feature (the API returned nothing). (tried 2 senses of the
direction)"; with `direction2` on the same axis as `direction` it is refused. Four ribs at
uneven spacing along one axis took a pattern and a mirror about a new plane. Not probed:
whether a pattern of a pattern is refused by SOLIDWORKS itself, so the hint would name it.
Not yet decided.
Decided 2026-11-16 by the owner: (c) taken into the run of 2026-11-16, group 1, each edge
tried alone on a failure and the failing ones named; (b) left out of it, probed 2026-11-13
and not reproduced, taken up when met again. (h) in the same group, a probe first (`## Run
2026-11-16`).
**Done in the run of 2026-11-16: (h), not reproduced.** Probe, 2026-11-16, on `9cd5638`,
`FeatureLinearPattern5` called directly with the seed and its pattern on mark 4: on a block
with a boss and its linear pattern, and on an L bracket with a rib and its linear pattern,
SOLIDWORKS 2023 built a pattern of the seed and its pattern together (2 new instances, the
volume exact), and of the pattern alone (it brings its seed along: the same 2); geometry
pattern on, the same; a body on mark 256 patterned the whole body as a second body. The
tool built both too: the boss's `[seed, pattern]` 4/4 positions, the rib's 4/4 and 6/6. So
a pattern of a feature and its own pattern is not refused by SOLIDWORKS, and the hint "a
pattern cannot take its own pattern as a seed" would be false. "The API returned nothing
(tried 2 senses)" came back only where the rib's copies touch the ribs already there (2 mm
ribs at 0 and 4, patterned 2 mm): the rib alone at that spacing fails word for word the
same, so that cause is the rib's copies, not the pattern of a pattern. A copy off the walls
in the requested sense fails `VERIFY_FAILED` "only the opposite direction does", which is
true. Decided 2026-11-16 by the run, not the owner: (h) done as not reproduced, with no code
change and the hint not changed, because SOLIDWORKS builds the pattern asked for and the
tool already passes it on; a hint for the rib's touching copies would rest on one probed
spacing. Test kept, passing before and after (no fix):
`A_rib_and_its_own_pattern_take_a_second_pattern_for_uneven_spacing` (ribs at -12, -8, 0
and 4, 1800 mm³, 6/6 positions, no warning), with `Rib_5mm_fills_the_corner_of_an_L_bracket`,
2 of 2 live. Made stricter: none. Local: on `sw2023`, in the commit that records it; not
yet in a build. Upstream: not yet decided. The item stays Open for (b) and (c).
**Probed in the run of 2026-11-16: (c), not reproduced.** Probe, 2026-11-16, on `86e7042`,
on the plate of S52's test (113 × 10, 10 thick mid plane, quarter-round R7 ends into a face
30° off their tangent), each case on a fresh plate: `feature_fillet` over the top chain
(the top line and both rounds, by `at` on the line, `propagate` on) built at 0.5, 1, 1.5,
2 and 3 mm (ΔV -6.496, -25.993, -58.585, -104.37, -235.31 mm³; at 1 mm about (1 - π/4) ×
the chain's 121 mm), the back chain at 1 mm the same, the chain from a round with `propagate`
on the same, the line and both rounds named without `propagate` the same, the line and one
round -23.954, the face z = 5 at 1 mm -50.669; `feature_chamfer` 1 mm by the line and by a
round -60.666 each. So the five failures of the finding did not come back on this plate.
What did fail, `FEATURE_FAILED` "SOLIDWORKS created no feature (the API returned nothing)"
with the hint "A radius too large for the adjacent faces fails": a round alone with
`propagate` off, at 1, 0.5 and 0.2 mm alike, and both rounds together without the line.
Each such edge ends on the top line, tangent to it and not in the call: a fillet that stops
at a tangent joint fails at any radius, so there the hint misses as the finding says, but
the cause is the joint, not the radius, and a retry per edge would name the same edges the
call gave. Decided 2026-11-16 by the run, not the owner: (c) stays Open with no code change
and no test kept, because the plan's test builds and the retry per edge was decided for a
chain that fails as a whole and has edges that pass alone, which no probed case showed; a
hint for the tangent joint ("an edge ending tangent to one not in the call: turn
`propagate` on or add that edge") is a new choice for the owner. A repro needs the
session's own part. The item stays Open for (b) and (c).
(i) Sorted out of the entry of 2026-11-16 ("the same edit, a second round", point 1), on
build `20261116-124830`: `feature_chamfer {type:"equal"}` returns two dimensions
(`D1@...`, `D3@...`) that are independent once one is driven. An equation on D1 alone left
D3 at its old value when the variable changed, a 6 x 5 chamfer where 6 x 6 was meant; no
warning, `equation_set` ok. Found only by a hand-figured volume (+24 mm³). Workaround:
drive both. Proposed: the result names both as the chamfer's legs and says they are
separate dimensions, or `equation_set` warns when one leg of an equal chamfer is driven
alone. Local. Not decided.
(j) Sorted out of the entry of 2026-11-16 ("an edit to three printed parts", point 1), the
same build: `feature_chamfer` `angle_distance` 1 / 60° on two edges where a groove's side
meets a flat wall, both unflipped and then both `flip: true`: `VERIFY_FAILED` "no chamfer
face with legs 1/1.732051 or 0.57735/1 mm along edge E25 (found legs 1/1.085649 mm)", the
hint "A distance larger than the adjacent faces fails; use smaller distances or fewer
edges". The cause was the side: one edge needed the flip and the other did not, and on the
wrong side the 1.73 leg ran past the 1 mm deep side face, so the chamfer was cut short. The
hint pointed at the distances, and the error named only the edge that failed, not that the
other held. Workaround: `flipEdges: [0]` on the pair (S51's per-edge flip, Closed), which
held on four grooves, -16.0 mm³ each as figured. Proposed: when the found legs share the
requested distance and the other leg is short, the hint says the angle's side may be
swapped (`flip`, `flipEdges`), and the error gives each edge's result. Local. Not decided.
(k) **A result reported `ok` while wrong.** Sorted out of the same entry, point 2: the leg
check of that chamfer gave both faces of each edge the same plane, "edge E24: 1 mm along
F252 (plane [-0.866, 0, -0.5]), 1.732051 mm along F253 (plane [-0.866, 0, -0.5])", where
one of the two is a face square to the axis, normal ±Y. The volume matched to the mm³, so
the chamfer was right and the reported normals were not. Not met on a `distance_distance`
9.5 / 9.4 chamfer over a cylinder's and two planes' concave edges against one flat face
(findings 2026-11-16, "an edit to two printed parts", point 1: two faces per edge, each
with its own normal), so it may belong to `angle_distance` or to plane-plane edges.
Proposed: a probe of that case; each face's own normal read. Local. Not decided.
(l) Sorted out of the entry of 2026-11-16 ("an edit to four printed parts", point 6), the
same build: `sketch_add` polygon, the contour read `"closed"` with `"regions":0`, and the
cut from it worked (volume to the hand figure). (f) fixed an over-count on a face (closed
2026-11-14); this is an under-count, on a build with that fix. Proposed: a probe of the
region count for a polygon on a plane and on a face; when SOLIDWORKS gives 0 for a closed
contour, the regions counted from the closed contours. Local. Not decided.
(m) Sorted out of the entry of 2026-11-17 ("fillets and a trim cut on three parts of an
assembly", point 3), on build `20261117-012659`: `feature_extrude` of a boss whose end lands
coplanar with an existing face, so its cap merges into that face, failed `VERIFY_FAILED: ...
no cap face at 12.2 mm along [0, -1, 0]` and was rolled back, though the boss was right.
Worked round with `keepOnFailure: true` and `model_mass` before and after (+1 280.58, as by
hand less what was solid already); two calls lost. The boss's side of (a) (S40 let a cut
off). Proposed: when no cap face is found, accept a face of the merged body lying in the
cap's plane, or report the volume and say the cap merged. Local. Not decided.
(n) Sorted out of the entry of 2026-11-17 ("a part's hole positions driven by globals after
a restart", point 2), the same build: `feature_chamfer {type:"distance_distance",
distanceMm:2, distance2Mm:3.464}` on six convex edges, then the same with `flip:true`: both
`VERIFY_FAILED` with the identical text "no chamfer face with legs 2/3.464 mm along edge E23
(found legs 2/3.011938 mm)"; `keepOnFailure` showed the 3.464 leg on the 3 wide face both
times, so `flip` changed nothing. The values swapped, no flip, held (-2 081.668 against
-2 081.73 by hand). Bears on (j): there an `angle_distance` side was swapped per edge; here
`flip` on a `distance_distance` had no effect at all, and the hint again pointed at the
distances. Not reported `ok`. Proposed: a probe of `flip` on a `distance_distance` chamfer;
the hint names the swap when the found legs hold the asked ones the other way round. Local.
Not decided.
(o) Sorted out of the same entry, point 3: `sketch_offset {segments:[Line1], chain:true,
side:"inward"}` on a loop drawn by one `sketch_add` polyline `closed:true,
construction:true` (6 lines) was refused `INVALID_ARGUMENT: The segments form an open chain,
which has no inside`. All six segments without `chain` worked, the offset lines regular, as
wanted. Either `chain` does not follow construction segments or a closed polyline's closing
joint is not merged for it. Proposed: a probe of which, and `chain` following the closed
loop. Local. Not decided.
(p) Sorted out of the entry of 2026-11-17 ("a turned printed part with two swept internal
threads", point 3), the same build: (g) again, closed 2026-11-14. `feature_sweep`, merged,
the same profile and helix: at the end of the tree it said "the start face is 2.103 mm², but
the profile sketch encloses 2.113 mm²: the rest lies inside the existing body" ((g)'s
let-off); inserted before the rollback bar it warned "(SOLIDWORKS may have used only some of
its contours)" for the same geometry. The result was right both times. Proposed: a probe of
the check with the bar mid-tree (the bodies the ray test reads may be those after the bar).
Local. Not decided.
Met again 2026-11-17 ((l); findings 2026-11-17, "a printed part with a plate tilted 20°",
point 1), build `20261117-012659`: a closed 4-point polyline on a face tilted 20° from
vertical, with one converted construction edge in the sketch, read `"closedContours":1,
"regions":0`; the through-all cut from it was the hand figure exactly.
Met again 2026-11-17 ((i); findings 2026-11-17, "a flat printed plate with holes", point 1),
the same build: an equation on `D1` of an equal chamfer left `D3` at its old value at a
second set of variables, +11.272 mm³, `equation_set` `ok` with no warning; driving `D3` too
gave the figure. New: the workaround is on no `Usage` line, so a session reading only those
does not meet it.
Met again 2026-11-17 ((l); findings 2026-11-17, "three printed parts of a box and its lid",
point 1), the same build: two closed profiles on a planar face, each a 3-point arc of 270°
and a 2-segment polyline whose ends merged onto it, read `"closedContours":2,"regions":0`;
the boss and the cut from them were the hand figures.
Met again 2026-11-17 ((l), narrowed; findings 2026-11-17, "a printed bracket of one extruded
profile", point 1), the same build: on one planar face a circle Ø3.2 read `"regions":1`;
after the through cut from it, a concentric circle Ø6.5 on the same face, enclosing the new
hole's edge, read `"regions":0`, and the blind cut from it was the figure. So the under-count
is met when the region the contour closes holds an inner loop of the face: (f)'s rule counts
a region only when every edge lies on the sketch's own contour, and the hole's edge is a
model edge. Proposed by the session for (l): a model edge that is an inner loop of the face,
wholly inside the contour, does not disqualify the region.
Decided 2026-11-21 by the owner: (c), (i) and (l) taken into the run of 2026-11-21, group 4: (c) the tangent-joint hint, (i) the equal chamfer's legs named and warned of, (l) the session's rule for an inner loop; (j), (k), (m) to (p) not in it, for the next plan, (k) first (`## Run 2026-11-21`).
(l) done in the run of 2026-11-22, group 4, split out as S120 (Waiting).
(i) done in the run of 2026-11-22, group 4, split out as S121 (Waiting).
(c) done in the run of 2026-11-22, group 4, split out as S122 (Waiting).
Met again 2026-11-24 ((m); findings 2026-11-24, "a multi-body envelope part from a vendor
drawing", point 1), build `20261124-174916`, twice in one part: a boss whose stems end on a
leg's end face (`no cap face at 80 mm along [0, 1, 0]`) and a mid-plane boss whose two caps
met two members' inner faces (`no cap face at 142 mm ...; no cap face at -142 mm`), both
rolled back though right. Worked round with `keepOnFailure: true` and `body_list` (+26 138
and +1 817 600, as by hand): four calls lost, which (m)'s proposal would have saved.
(q) Sorted out of the same entry, point 3, the same build: a mid-plane boss of a plate whose
end edge met another body's edge along a line only (edge to edge, no face shared) failed
`FEATURE_FAILED: SOLIDWORKS created no feature (the API returned nothing)`, the hint naming
profile closure and depth. The cause was the line contact (non-manifold): extended 40 further
over the member it built at once (+1 725 000 as figured); the unused sketch had to be deleted
after. Not reported `ok`. Proposed by the session: the hint names edge-only contact with an
existing body as a cause. Local. Not decided.
Decided 2026-11-27 by the owner: (q) taken into the run of 2026-11-27, group 2, the hint naming edge-only contact; (k) taken into group 2 too, a probe first, each face's own normal read (an extra the owner chose); (b), (j), (m) to (p) not in it (`## Run 2026-11-27`).
(q) done in the run of 2026-11-27, group 2, split out as S163 (Waiting).
(k) done in the run of 2026-11-27, group 2, split out as S164 (Waiting).
Met again 2026-11-27 ((l); findings 2026-11-27, the scenario test of build
`20261127-085502`, point 9): `contours.regions` 0 for closed contours in two shapes S120's
rule (closed 2026-11-22) does not cover, the features right; moved to S161.
(r) done in the run of 2026-11-27, group 4, split out as S204 (Waiting).
Met again 2026-12-08 ((m); findings 2026-12-08, "eight small new parts", point 1), build
`20261130-090728`: a square tube extruded `normal` 155.628 to end on a second plate's underside
failed `VERIFY_FAILED` "no cap face" and was rolled back though right; kept by `keepOnFailure`,
its volume exact. Two calls lost.

(s) Sorted out of the entry of 2026-12-10 ("(later): a part's cuts rebuilt on an offset plane",
point 3), build `20261130-090728`: `feature_chamfer {type:"angle_distance", distanceMm:1.5,
angleDeg:45}` on two concave edges whose one adjacent face is 1.47 wide was refused
`VERIFY_FAILED` (found legs 1.307396/1.5) and rolled back; kept by `keepOnFailure`, it was the
same chamfer, face for face, that the tool had made in the part it was copied from. A chamfer
SOLIDWORKS clips at a neighbouring face is refused where it could stand with a warning.
Proposed by the session: a warning naming the clipped leg and the face ("leg clipped to 1.31 by
face Fx"), not a refusal. Local. Not decided.

(t) Sorted out of the entry of 2026-12-10 ("(evening): a printed part widened, a fin", point
2), the same build: `feature_chamfer` at 2 mm on concave edges failed `FEATURE_FAILED` "the API
returned nothing", hint "A distance larger than the adjacent faces fails": right (faces ran
1.786 and 0.418 past the edge, read by `edge_list {withFaces}` before), 1.5 held. Proposed by
the session: the hint names, per edge, the shortest edge of the faces beside it, so the
distance that fits is known without a second try. Local. Not decided.

(u) Sorted out of the entry of 2026-12-11 ("a printed bracket revised in place", point 1), the
same build: `feature_fillet {faces:[three planar faces], radiusMm:1}` ran past its 50 s limit
and failed after 71 s `FEATURE_FAILED` "the API returned nothing" with the generic radius hint;
two of those faces' edges sent as `edges` with `propagate:false` failed at once with the
tangent-joint hint ((c)'s), and the outer edges alone then took. The `faces` form gives no
diagnosis where the `edges` form does. Proposed by the session: the same tangency diagnosis for
`faces` when SOLIDWORKS returns nothing. Local. Not decided.

(v) Sorted out of the entry of 2026-12-11 ("a symmetric printed part of two side walls", point
14), the same build: `feature_fillet` R3, then R1.5, on a 5 mm concave edge where two faces
meet at about 55°, its foot on a vertex shared by three other edges, failed `FEATURE_FAILED`
"created no feature" both times, and again after rolling back before the chamfer that trims it;
the hint "A radius too large for the adjacent faces fails" was wrong at R1.5. Left sharp.
Proposed by the session: the result gives SOLIDWORKS' own error code for the refused fillet
(`GetErrorCode`), not a guess at the radius. Local. Not decided.

(w) Sorted out of the entry of 2026-12-16 ("a sheet-metal console", point 17), build
`20261214-135811`: `feature_split_line` on a sheet-metal part held, side faces included, but its
result named `alsoCreated: Sheet-Metal5`, which `feature_list` does not show, and the body was
renamed, unsaid. Proposed: what `feature_list` does not show left out, and the body's new name
given. Local, small. Not decided.

(x) Sorted out of the same entry, point 18, and of 2026-12-16 ("a turned and drilled tube",
point 6), the same build: `ref_plane {edit, flip}` refuses `kind`, though `kind` heads its
description; `feature_thread_cosmetic` rightly refuses a radial hole's outer rim on a cylinder
(a spline edge) without naming the hole's other end, at a flat face, which took. Proposed: both
hints. Local, small. Not decided.
Met again 2026-12-19 ((s); findings 2026-12-19, "an unattended run of four days", point 5),
builds up to `20261218-122110`: right chamfers refused and rolled back: equal legs on an edge
between a plane and a cylinder ("found legs 1.484021/1.5 mm") and 1.2 / 4.5 on a 1.5 sheet's end
("found legs 1.2/1.7 mm"); kept by `keepOnFailure`, the first lost the `name` asked for.

(y) Sorted out of the entry of 2026-12-19 ("an unattended run of four days", point 7), builds up
to `20261218-122110`: `feature_extrude` cut `through_all` with the direction left to auto, its
sketch on the plate's face, failed "created no feature"; blind with a direction given worked.
Bears on (b), a direction left to auto failing where the other built. Proposed: with auto, the
other direction tried before failing, or the hint naming the direction. Local. Not decided.

(z) Sorted out of the entry of 2026-12-28 ("a floor layout", point 3), build `20261225-081247`: a `feature_extrude` that failed left its sketch closed: the
`sketch_finish` with discard after it found no sketch open, and the sketch's points stayed in the model for the next one to snap to (S80).
Proposed: the failure says that the sketch is closed and still there, by name, and how to take it away. Local, small. Not decided.

(aa) Sorted out of the same entry, point 4: `config_table` with `$STATE@<first feature>` "suppressed" was refused, "reads 'unsuppressed'
instead of 'suppressed'", its hint an equation, a design table or a relation. The likelier cause: the second extrude had merged into the
first one's body and so depended on it; made again with `merge:false`, the same call passed. The refusal was right and kept nothing.
Proposed: the hint names a dependent feature. Local, small. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, (j), (n) to (p) and (t) to (x) in group 2, (m), (s) and (y) to (aa) in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 ((j); findings 2026-12-29, "a hinged mechanism of six swinging parts", point 7), build `20261225-081247`: `angle_distance` 1 /
20° on a bore's edge took the 1 along the end face and 0.364 along the bore, the reverse of a lead-in. Not refused here: the leg check named it, and
`flip:true` made it right. The side can not be known before the call.
Met again 2026-12-30 ((m); findings 2026-12-30, "thirteen bought parts drawn", point 2), build `20261225-081247`: a boss that ends inside other bodies
gives a false "no cap face".

(bb) Sorted out of the entry of 2026-12-29 ("a hinged mechanism of six swinging parts", point 13), build `20261225-081247`: the volume check of a cut
was 0.2 % off on a thin lens-shaped spot-face. The entry does not say whether the cut was refused. Proposed: a probe; a tolerance by the cut's own
size. Local. Not decided.

(cc) Sorted out of the entry of 2026-12-30 ("thirteen bought parts drawn", point 3), build `20261225-081247`: `feature_mirror {features}` fails on a
feature made with `merge:false`; `bodies` works. Proposed: the hint names `bodies` for it, as S65 (x) proposes for the patterns. Local, small. Not
decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, (cc) in group 2, (bb) in group 4. Decided 2026-12-30 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S65 - Missing options met while modelling - OPEN 2026-11-12

On build `20261112-091908`. (a) No body
mirror: `feature_mirror` of two extrudes made `merge:false` failed "the mirrored copy must
touch the body"; ~12 calls to build the other side (findings 2026-11-12, "two parts
changed mid-tree", point 1). (b) A sketch text's position is not in `sketch_info` and no
tool moves it ("a part's body raised", point 4). (c) An arc's centre cannot be named as a
reference where another point sits on it ("a part of extrudes", point 2). (d)
`view_screenshot` fits to reference axes too: a part 8% of the image ("a printed part's
tree deleted", point 6); proposed `hideAxes` as `hidePlanes`. (a) Decided 2026-11-13 by
the owner: a body mirror. (b) to (d) offered 2026-11-13 and not chosen; stay open. **Done in
the run of 2026-11-13: (a).** **Left open: (b) to (d)**, not chosen. (a) Cause: `feature_mirror`
mirrored features only (`InsertMirrorFeature2` with `mirrorBody` false); the copy of a feature
whose body stands alone touches no body, and SOLIDWORKS returns nothing. Fix
(`PartFeatureService.MirrorBodies`, new file `PartFeatureService.Mirror.cs`; `feature_mirror`
gains `bodies` and `merge`, `features` no longer required): the solid bodies, by id or name,
on mark 256 with the plane on mark 2, `InsertMirrorFeature2(true, false, merge, false, 0)`, a
`MirrorSolid` feature. merge off: verified one new solid body per seed, each the seed
reflected (volume, area, center of mass, 24 sampled vertices), and the volume grown by the
seeds' volume exactly. merge on: the volume grew by at most the seeds' volume (the overlap
reported), and each copy that joined a body has faces found at their reflections (planes,
cylinders, spheres; the faces on the plane join). `features` and `bodies` together, or
`merge` with `features`, are refused (`INVALID_ARGUMENT`); the feature mirror's failure hint
now names `bodies` for a body of its own. Probed: with merge on, SOLIDWORKS 2023 makes nothing
when any copy touches no body (a box on the plane and a cylinder off it, in one call), so
that call fails `FEATURE_FAILED` with the hint to mirror those with merge:false, and nothing
is left; the box alone joined its copy. Decided 2026-11-13 by the run, not the owner:
`bodies` is a list of ids or names (strings, as `features`), not `{id|name|at}` references,
because the tool list is at its byte budget (an `EntityRef` array's schema alone is ~400
bytes; with the trims below 7 bytes are left); `merge` defaults to false, because a copy of its
own is checked exactly and is what the finding wanted; a merge whose copy touches no body is
refused with the way out rather than split into two calls, because the smaller change keeps
the result as asked or nothing. The description and the `plane` and `features` texts of
`feature_mirror` were shortened to fit ("Mirror features or bodies about a plane. Verified:
copies are the seeds reflected; else rolled back."). Before, on the code before the fix,
`Mirror_of_two_unmerged_extrudes_as_bodies_adds_their_reflections` (the session's call: the
two extrudes as `features`) failed "feature_mirror: SOLIDWORKS created no feature (the API
returned nothing)". After: it passes (the same call refused with the hint, then the two
bodies mirrored: +4785.398 mm³, 5 bodies, box x -80..80), with the new
`Mirror_of_a_body_on_the_plane_with_merge_joins_it_to_its_copy` (the refused mixed merge
rolled back, the box joined, 5/6 faces, `merge` with `features` refused), the four other
mirror tests of `PartFeatureLiveTests` and
`Feature_delete_of_a_plane_its_boss_and_the_boss_s_mirror_removes_all_three_or_nothing`, and
`ContractTests.Tool_catalog_follows_the_conventions`, 8 of 8 live; unit tests 278 of 278;
`--check-catalog` ok; `check_repo` ok. Made stricter: none (the feature path is unchanged but
for its hint). Local: (a) on `sw2023`, `fd9bd83`; in build `20261114-024455`.
Upstream: not yet decided.
Held in the scenario test of build `20261114-024455` (findings 2026-11-14, point 6): (a).
That part closed 2026-11-14 on the owner's word; the item stays Open for (b) to (d).
Sorted 2026-11-16 from findings 2026-11-13, "two printed plates", on build `20261112-091908`.
(c) met again (point 4): a `vertical` relation between `{at}` on an arc centre and the
origin failed "'vertical' conflicts with existing relations or dimensions (the sketch
became no_solution)" where three concentric arcs from `sketch_offset` and three line ends
sat on that point; the same relation worked with one circle there. Likely resolved to an
offset arc's centre, which the offset relation holds, and the result does not say which
point it took. Workaround: `concentric` with the model's hole edge. (e) New (point 5): no
way to merge two segment ends drawn at the same coordinates: `{at}` twice is refused
"'merge' needs 2 different entities; some references name the same one", and a polyline
with a separate arc at its ends leaves them unmerged ("ManyOpen"). Workaround: the arc
drawn 0.2 to 0.5 off, then `coincident` on the two points, one call more a joint. Proposed
by the session: a segment's end named (`{name:'Line1', end:'start'}`), or `sketch_add`
merging ends that meet. Both not yet decided.
Decided 2026-11-16 by the owner: (e) `sketch_add` merges segment ends that meet, no new
reference form; (b) and (d) taken into the run of 2026-11-16, group 4, with (c) and (e):
(c) `resolved` names the point taken and warns of the others there (`## Run 2026-11-16`).
(f) Sorted out of the entry of 2026-11-16 ("an edit to four printed parts", point 1), on
build `20261116-124830`: `sketch_add` slot makes 2 lines and 2 arcs with no relations
(`sketch_info`: `"relations":0`), where SOLIDWORKS' own slot tool ties them. Two slots took
8 `tangent`, 4 `vertical` and 1 `equal` in `sketch_constrain` before they could be
dimensioned, and the first call, with 2 `vertical` short, left the sketch under-defined
(24.8 s). Missing: a slot with its tangencies and its centreline, so it is defined by its
two centres and a width. Proposed: `sketch_add` relates the slot's four segments as it
draws them (tangent at the four joints), and perhaps a centreline between the centres;
which form is a choice. Local. Not decided.
**Done in the run of 2026-11-16: (e).** **Left open: (b), (c), (d) and (f).** (e) Cause:
SOLIDWORKS merges an end drawn onto another end only within about 1e-5 mm (probed on 2023 SP3:
ends 1e-6 and 1e-5 mm apart merged, 1e-4 and 1e-3 mm not; a 3-point arc on a polyline's
exact ends, on a plane or a face, in one call or two, and a polyline drawn onto an arc's ends,
all merged). An arc from its centre and angles, whose ends are irrational (x 30 ± 4.330127),
on a polyline typed to 4 decimals stayed apart, and the whole sketch read "ManyOpen". Fix
(`SketchService.MergeEnds`, run by `sketch_add` after it draws): each end of a segment the
call drew is merged onto an end of another segment within 1e-4 mm drawn before it, in the call
or earlier, with `sgMERGEPOINTS` (as `sketch_relation_add` `merge`: one point, no relation),
and checked by the two ends reading one point within 1e-4 mm of where they were; a merge
SOLIDWORKS does not make is a warning, and the contour status reads them apart. Each is listed
in its entity's `merged` ("Arc1 start merged onto [34.33, 12.5] (Line1 start), 0.000027 mm
apart"), and the result's new `endsMerged` counts the call's merges, SOLIDWORKS' and the
server's. The `sketch_add` description: "relations SOLIDWORKS made, ends merged where they
meet" (was "relations and merges SOLIDWORKS made"). Before, on the code before the fix (the
merge pass off), `SketchEditLiveTests.Sketch_add_merges_an_arc_drawn_on_a_polyline_s_ends_into_one_closed_contour`
failed "contours invalid, 0 closed, 0 open, problem ManyOpen". After: it passes (1 closed
contour, 2 ends merged 0.000027 mm apart; the arc in a later call onto an older polyline, 2
closed; a 3-point arc on exact ends, SOLIDWORKS' 2 merges counted; 15 sketch points, 0
relations; an end on a line's middle, 0.001 mm and 0.2 mm off, not merged), with
`Sketch_add_lists_the_relations_and_merges_SOLIDWORKS_made`,
`Constrain_reads_a_relation_the_sketch_already_has_as_held_and_runs_the_next_steps`,
`Constrain_runs_twenty_steps_on_a_sketch_of_two_dozen_segments_within_its_limit_and_says_how_long`,
`Regions_count_the_sketchs_own_closed_regions_on_a_face_as_on_a_plane`,
`Construction_relation_and_delete_work_in_a_3D_sketch`,
`PartFeatureLiveTests.The_model_box_after_round_faces_is_the_body_s_extremes` (lines and arcs
from angles, extruded), `AdvancedFeatureLiveTests.Sweep_of_a_slot_along_a_line_is_exact_through_its_start_face`,
`M0LiveTests.Box_extrude_matches_the_oracle`,
`WeldmentLiveTests.Table_frame_from_a_3D_sketch_is_a_mitered_top_and_four_square_cut_legs`,
`BodySheetMetalLiveTests.Miter_flange_on_a_slanted_end_sketches_on_a_plane_normal_to_the_edge`
and `ContractTests.Tool_catalog_follows_the_conventions`, 12 of 12 live; unit tests 290 of
290; `--check-catalog` ok; `check_repo` ok. Made stricter: none (a merge is checked, and one
not made is said). Decided 2026-11-16 by the run, not the owner: the tolerance is 1e-4 mm, the
one the sketch tools check geometry to and `sketch_import` merges to, because an end moved by
less still reads where it was asked, and 1e-3 mm or more would join ends a caller drew apart
on purpose (the session's workaround drew them 0.2 mm off). Decided 2026-11-16 by the run, not
the owner: ends of construction geometry merge as solid ones, because a merge moves no end
beyond that tolerance and the flag does not change where the ends are. Decided 2026-11-16 by
the run, not the owner: only ends merge, an end that meets a segment's middle or a free point
does not, and two ends both drawn before the call are left as they are, because a merge there
would change geometry or a sketch the call did not draw. Decided 2026-11-16 by the run, not the
owner: the merge is `sgMERGEPOINTS` on the two points, not SOLIDWORKS' inference
(`AddToDB` off), because inference also snaps to model edges and adds relations (S80), and
the merge is one point with no relation, as the relation count and contour status read after
(verified: 0 relations, 1 closed contour). 3D sketches take the same pass; there it was not
probed, and a merge not made is warned. Local: (e) on `sw2023`, in the commit that records it
here; in build `20261116-205845`. Upstream: not yet decided.
**Done in the run of 2026-11-16: (c).** **Left open: (b), (d) and (f).** (c) Cause: `{at:[x,y]}`
on a sketch point takes the nearest of the sketch's points (`EntityResolver.SketchPointAt`, the
first of several at one place), and its label read "sketch point at [x, y]" whatever else sat
there; a relation that failed named no entity ("'vertical' conflicts with existing relations or
dimensions"). Probed on 2023 SP3: SOLIDWORKS merges a centre or an end drawn exactly on another
point (two circles on one centre, a line end on a centre: one point), so points stay apart at one
place only where a tool made them: `sketch_offset` gives each offset arc its own centre, and
three line ends drawn on the centre merged onto the last offset arc's. With the original arc
fixed, `vertical` from `{at}` on that centre to the origin failed "the sketch became over", as in
the finding; the point taken was the original arc's centre (Arc1), and with the original deleted
`sketch_relation_add` and `sketch_constrain` both moved the first offset arc (Arc2) of the two.
Fix (`EntityResolver.SeveralPointsAt`): where more than one sketch point lies within the
reference's tolerance, the label names the point taken by the segments it ends or centres and
counts the others ("sketch point at [20, 10] (Arc1 centre; 2 other points there)"), so
`resolved` names it, and a warning lists the others: "entities[0]: 3 sketch points lie within
0.01 mm of [20, 10]; took the nearest, Arc1 centre. Not taken: Arc2 centre; Arc3 centre, Line1
start, Line2 start, Line3 start. No reference picks one of those (a sketch point has no name, and
'at' takes the nearest): relate an arc's centre through its arc ('concentric'), or draw the points
apart." A relation's failures "conflicts with existing relations" and "the geometry doesn't
satisfy it" (`SketchEditService.AddRelation`, both tools) name their entities, as a dimension's
already did ("'vertical' on sketch point at [20, 10] (Arc1 centre; 2 other points there), origin
'Origin' conflicts …"). Which point is taken is unchanged; no description changed. Before, on the
code before the fix,
`SketchEditLiveTests.A_point_where_offset_arcs_centres_and_line_ends_sit_names_the_one_taken_and_warns_of_the_others`
failed "Assert.Matches() Failure: Pattern not found in value", value "'vertical' conflicts with
existing relations or di…". After: it passes (the conflict named, the label and warning in
`sketch_relation_add`, the same warning for a `sketch_constrain` step, a lone point unwarned),
with `Horizontal_relation_of_two_points_levels_the_circle_centers`,
`Merge_and_coincident_join_two_line_ends_into_one_point`, `Relation_misuse_and_conflicts_are_refused`,
`Constrain_follows_a_point_through_a_merge`, `Constrain_stops_at_a_failing_step_and_keeps_the_ones_before`,
`Dimension_and_relation_take_a_point_in_another_sketch_on_a_segment_of_the_same_name`,
`The_origin_takes_dimensions_and_relations`,
`Radial_horizontal_and_point_to_point_vertical_dimensions_drive_the_geometry`,
`Tangent_concentric_midpoint_symmetric_collinear_parallel_intersection_and_fix_hold`,
`Constrain_defines_a_rectangle_fully_in_one_call`,
`ReferenceLiveTests.A_reference_with_its_sketch_and_no_type_is_in_that_sketch` and
`ContractTests.Tool_catalog_follows_the_conventions`, 13 of 13 live; unit tests 290 of 290;
`--check-catalog` ok; `check_repo` ok. Made stricter: none (nothing refused that passed before; a
failed relation's message now names its entities). Decided 2026-11-16 by the run, not the owner:
"there" is within the reference's tolerance (`tolMm`, default 0.01 mm), not only the points at
one place, because those are the points the `at` could have meant. Decided 2026-11-16 by the run,
not the owner: no `{name, sketch}` is offered for the others, and the warning says none picks
them, because a sketch point has no name the server reads and `EntityRef` has no end or centre
qualifier; one would be repeated in every tool's schema, which is at its byte budget. Decided
2026-11-16 by the run, not the owner: the owner segment is named only where several points lie,
because finding it reads every segment of the sketch for each point reference, and a lone point's
position names it already. Decided 2026-11-16 by the run, not the owner: a relation's failure
names its entities, because a failed call returns its message only, not the warnings, and the
finding's call was a failure. Decided 2026-11-16 by the run, not the owner: `sketch_constrain`
holds the point as before (through the first segment with an end or centre at its place), not by
the point's own key, because in the probe that was the point the resolver took, and checking it
costs a segment walk per point on every step (S55). Local: (c) on `sw2023`, in the commit that
records it here; in build `20261116-205845`. Upstream: not yet decided.
**Done in the run of 2026-11-16: (b), the reading; the move stays open.** **Left open: (b)'s
move, (d) and (f).** (b) Cause: `sketch_info` lists a text as a segment (`SketchText1`, kind
`text`, as `GetSketchSegments` returns it), but read only its string: every text read at [0, 0]
with no height or angle, so a text moved also read unchanged in the edit tools' diffs. Probed on
2023 SP3: `ISketchText.GetCoordinates()` reads the point `InsertSketchText` was given, in sketch
coordinates on the Top plane (whose frame is not the model's); extruded, the outlines start
0.77 mm right of it and stand on it up to the height, round letters overshooting both by 0.26 mm,
so it is the left end of the baseline. Fix (`SketchEditService.ReadText`): a text's entry gains
`atMm` (that point, sketch mm [x, y] as the other entities), `heightMm` (its format's
`CharHeight`) and `angleDeg` (its format's `Escapement`); the point is also the text's place in
the before/after diff, so an edit that moved a text lists it in `changed`. No description
changed. The move: no tool moves sketch entities (the sketch tools trim, extend, offset, fillet,
chamfer, pattern, mirror, convert, set construction and delete), so none takes a text, and (b)
stays Open for it; `ISketchText.SetCoordinates(x, y, z)` exists, not probed. Before, on the code
before the fix (the fields added, not filled),
`SketchEditLiveTests.Info_gives_a_texts_position_height_and_angle_where_it_was_added` failed
"Assert.NotNull() Failure: Value is null" (`atMm`). After: it passes (a 10 mm "MCP 42" added at
[-30, -5] on the Top plane reads [-30, -5], 10 mm, 0°, open and finished; extruded, its box starts
at x -29.23 and spans sketch y -5.26 to 5.26), with `Info_lists_segments_contours_frame_and_dimensions`,
`Edit_reopens_a_finished_sketch_with_its_frame`,
`ModellingLiveTests.Sketch_text_at_its_height_engraves_the_top_face_with_a_cut`,
`Linear_pattern_of_a_circle_places_3_circles_20_apart`,
`Offset_rectangle_5_outward_is_110_by_70_and_inward_90_by_50`,
`Merge_and_coincident_join_two_line_ends_into_one_point` and
`Constrain_defines_a_rectangle_fully_in_one_call`, 8 of 8 live; unit tests 290 of 290;
`check_repo` ok. `docs/solidworks-api-notes.md` (WP9) gains the probe. Made stricter: none
(a reading; a text that moved now reads as changed, where it read unchanged at [0, 0]). Decided
2026-11-16 by the run, not the owner: the position, height and angle go on the text's own entry
in `segments`, not a list of their own, because `sketch_info` already lists the text there by
the name and kind other tools see, and a second list would give it twice. Decided 2026-11-16 by
the run, not the owner: the position is the point SOLIDWORKS keeps (`GetCoordinates`), the left
end of the baseline, in sketch mm as the other entities, not the outlines' box, because it is the
`at` that `sketch_add` was given and the one a move would take, and the box depends on the font.
Decided 2026-11-16 by the run, not the owner: the angle is read as SOLIDWORKS stores it, and only
0° was read live, because no tool sets another (`sketch_add` takes none). Decided 2026-11-16 by
the run, not the owner: no move tool or option in this run, because none exists to extend and a
new one costs description bytes in a tool list at its budget, which is the owner's choice. Local:
(b), the reading, on `sw2023`, in the commit that records it here; in build `20261116-205845`. Upstream:
not yet decided.
**Done in the run of 2026-11-16: (d).** **Left open: (b)'s move and (f).** (d) Cause: probed on 2023
SP3, no reference axis is in the fit. `ViewZoomtofit2` fits the part's box (`GetPartBox`), which takes
in every sketch whose feature is shown, even with the sketches toggle off (`hideSketches`), and
reference points; not a sketch hidden in the tree (absorbed by a feature), not planes or axes: an axis
of two planes 300 mm out, shown, left the fit as without it. An axis through coordinates (`ref_axis`
`two_points` with `points`) keeps its points in a 3D sketch, shown; that sketch held a 40 mm block at
0.5 % of the image with the axes toggle off, with the axis blanked, and with the sketches toggle off.
So the session's 8 % was a sketch, shown or toggled off, not the axis, and hiding axes changes no fit.
Fix (`ViewService.FitToWhatIsShown`): in a part whose box reaches past its visible bodies' box, the view
is fitted to a selection of what the image shows, `ViewZoomToSelection`, the selection cleared after
(the user's restored as before): per body the faces that reach its box's six extremes, the sketches
shown unless `hideSketches` or the toggle hides them, the planes shown unless `hidePlanes`, and the
reference points and coordinate systems shown; else `ViewZoomtofit2` as before. `view_screenshot`
gains `hideAxes` (default true): the axes toggle off for the image and back after, as `hidePlanes`.
Descriptions: the tool "… zoomed to fit, planes and axes hidden. The user's view, display, visibility,
selection and window are restored after. Use it to check shape and orientation."; `hideSketches` "Hide
sketches; in a part, also from the fit."; `zoomToFit`, `hidePlanes`, `maxSizePx`, `file` and `section`
shortened to pay for it (tools/list 253,588 bytes, 16 under the budget, 7 before).
`docs/solidworks-api-notes.md` (§13) gains the probe. Before, on the code before the fix (the fit
switched back to `ViewZoomtofit2`),
`VisualsLiveTests.Zoom_to_fit_takes_what_the_image_shows_and_axes_are_hidden` failed "with hideSketches
the block's share 0,0053, without the axis 0,2524"; its first form, `hideAxes` alone on an axis through
coordinates 300 mm out, failed "the block's share of the image with an axis 300 mm out: 0,0071, without
it 0,2524", and read 0.0054 with the axes hidden. After: it passes (the block 25.24 % of a 512 × 236
image alone; an axis through it hidden, drawn on 0.073 % of the image with `hideAxes:false`, the toggle
on again after and left off where the document had it off; a hole whose absorbed sketch holds a
centreline 150 mm out, 25.24 %; the axis through coordinates 300 mm out, its 3D sketch shown, 0.86 %,
with `hideSketches` 25.18 %), with `A_section_cuts_the_image_and_is_removed_afterwards`,
`M0LiveTests.Screenshot_returns_a_png_and_restores_display_settings`,
`SimulationLiveTests.Plots_of_kept_studies_show_the_results_range_in_an_image` and
`ContractTests.Tool_catalog_follows_the_conventions`, 5 of 5 live; unit tests 290 of 290;
`--check-catalog` ok; `check_repo` ok. Made stricter: none (`hideSketches` now leaves sketches out of a
part's fit as well as its image; where a part's box is its bodies' the fit is SOLIDWORKS' as before).
Decided 2026-11-16 by the run, not the owner: the fit carries the fix, in a part to what the image
shows, because the probe found toggled-off sketches in SOLIDWORKS' fit and no axis; a sketch shown stays
in it, as it is in the image, so an axis through coordinates still needs `hideSketches:true`, which its
text now says. Decided 2026-11-16 by the run, not the owner: `hideAxes` is added all the same, its text
saying only that it hides them, because axes are drawn in the image as planes are and it is the option
the owner chose; widening `hidePlanes` was not needed, the trims above paying for it. Decided 2026-11-16
by the run, not the owner: assemblies and drawings keep `ViewZoomtofit2`, because a component's sketches
in the fit were not probed and selecting its faces walks every body. Decided 2026-11-16 by the run, not
the owner: the fit by selection only where the part's box reaches past its bodies' (by 1e-6 m), because
elsewhere `ViewZoomtofit2` fits the same and the image stays as it was, and only the faces at each
body's box extremes are selected, because their boxes make the body's and a part of thousands of faces
would take a selection call each. Decided 2026-11-16 by the run, not the owner: the 3D sketch `ref_axis`
keeps for points given as coordinates stays shown, because hiding it changes the reference tools,
outside (d); for the next plan. Local: (d) on `sw2023`, in the commit that records it here; in build `20261116-205845`.
Upstream: not yet decided.
Held in the scenario test of build `20261116-205845` (findings 2026-11-16, points 2 to 5):
(b) the reading, a text at [12, −8] on the Right plane read `atMm` [12, −8], 6 mm, 0°, open
and after finish; (c) the point taken named and the others listed, in `sketch_relation_add`
and `sketch_constrain`, a lone point unwarned; (d) a plane and an axis 300 mm out left the
fit; (e) a 4-decimal polyline and an arc on its ends one closed contour, a later arc merged,
one 0.2 mm off not. Those parts closed 2026-11-16 by the run's rule (*Per group, the
check*: held, closed); the item stays Open for (b)'s move and (f). Two gaps met in the same
test are S87 ((e)) and S88 ((d)).
(g) Sorted out of the entry of 2026-11-17 ("one corner of a multi-edge fillet raised to its
own radius", point 1), on build `20261117-012659`: no way to change the edge set of an
existing fillet. Two edges of a ten-edge constant fillet taking a larger radius cost
`feature_delete` (dry run and real), `feature_rollback {before}`, `feature_fillet` on the
other eight, a new `feature_fillet` on the two, `feature_rollback {to:'end'}`: 6 calls where
an edit of the edges and a new fillet would be 2. Proposed by the session: `feature_fillet
{edit:"<name>", removeEdges, addEdges}` or a `feature_edges_set`. Local. Not decided.
(h) Sorted out of the entry of 2026-11-17 ("two assemblies re-linked after their parts were
moved into a subfolder", point 1), the same build: no call repoints an assembly's component
references to a new folder. Workaround that held: `doc_open {readOnly:true}` of the assembly
listed every missing path in `missingReferences`, then each moved part opened read-only
(one call each), then the assembly opened editable with no load warning and saved in place:
24 opens for 20 parts. Proposed by the session: `doc_relink {from, to}` or `doc_open
{searchFolders}`, two calls. Local. Not decided.
(i) Sorted out of the entry of 2026-11-17 ("an existing printed bracket's copy edited",
point 1), the same build: no change to an existing extrude's end condition. A base extruded
blind from a standard plane had to grow on both sides of a plane 22 from its sketch plane;
`feature_extrude` makes a new extrude only, and `dimension_set` reaches only its depth.
Workaround: the same consumed sketch extruded a second time, `direction:"reverse"`, its
depth driven by an equation: one more feature for one function. Proposed by the session: an
`edit` on `feature_extrude`, as `feature_chamfer` has, taking `end`, a second direction's
depth and a start offset. Local. Not decided.
(j) Sorted out of the same entry, point 2: a dimension's entities are not given.
`sketch_info` and `dimension_list` returned two 6 mm dimensions of one profile sketch (`D1`,
`D2`) with no word of which segments or points each measures; telling the web's thickness
from the flange's took a `dimension_set` probe and a hand-figured volume. Proposed by the
session: each dimension in `sketch_info` (and `dimension_list {sketch}`) names its kind and
the entities it measures (`Line6`-`Line8`, horizontal). Local. Not decided.
(k) Sorted out of the entry of 2026-11-18 ("a two-sheet A3 drawing of a 16-member weldment
part", point 2), on build `20261118-060615`: no tool sets a cut-list item's properties. The
cut-list table's DESCRIPTION column came empty for all 9 items, and nothing sets a cut-list
item's `Description`, so the table could not name its members; a note mapping item numbers
to member letters stood in. Proposed by the session: `model_cut_list` takes `set: [{item,
properties}]`, or `prop_set` takes a cut-list item. Local. Not decided.
(l) Sorted out of the entry of 2026-11-18 ("a custom sheet format made from the ISO one with
`vba_run`", point 4), the same build: no tool sets a mass unit. `$PRPSHEET:"Weight"`, the
part's `Weight` being `"SW-Mass@<part>"`, is evaluated in the drawing's mass unit, not the
part's: the part in kg read `10.49` in `prop_list`, the drawing's note `10489.13` after
`ForceRebuild3`, until the drawing's units were set custom with mass in kg by `vba_run`
(`swUnitSystem` 4, `swUnitsMassPropMass`). `doc_units_set` takes only the four systems.
Proposed by the session: a `massUnit` option on `doc_units_set`. Local. Not decided.
Met again 2026-11-25 ((f); findings 2026-11-25, "seven parts and two assemblies modelled
from a design doc", point 1), build `20261124-174916`: two slots by `{from, to, widthMm}`
came back as 2 lines and 2 arcs each with no relation; each took 4 `tangent`, 1 `equal` and
1 `horizontal` before its centres and width defined it, 20 steps a sketch, 19 to 33 s, on two
plates. Held once added.
(m) done in the run of 2026-11-27, group 10, split out as S320 (Waiting).
(n) done in the run of 2026-11-27, group 4, split out as S202 (Waiting).
(o) done in the run of 2026-11-27, group 10, split out as S324 (Waiting).
(p) done in the run of 2026-11-27, group 4, split out as S200 (Waiting).
(q) done in the run of 2026-11-27, group 4, split out as S201 (Waiting).
(r) done in the run of 2026-11-27, group 10, split out as S322 (Waiting).
(s) done in the run of 2026-11-27, group 11, split out as S333 (Waiting).
(s) Sorted out of the entry of 2026-11-26 ("two printed parts from a written plan", point
1), the same build: `config_table` takes a dimension, `$STATE`, `$PRP`, `$MATERIAL` and
`$CONFIGURATION` columns, but no global variable (SOLIDWORKS' `$VALUE@<name>@equations`). A
bore set per configuration (five values) could not be the global the plan named; the
dimension it drives was configured instead, holding the printed radius (D - 0.3)/2, not D.
Five configurations built and read back right. Proposed by the session: a global-variable
column, so the configured value is the size the plan names. Local. Not decided.
Decided 2026-11-27 by the owner: (m) to (s) taken into the run of 2026-11-27 in their cheapest form: (m) the hint naming `drw_sheet_setup {sheet}` (which makes a sheet current since `200e7a1`), group 5; (n) a model vertex or edge as a sketch dimension's entity, (p) `dimension_set` of the open sketch's dimension made instead of refused, no new option, (q) `sketch_fillet` `corners`, all or none, group 4; (o) a probe of a distance mate of 0, then allowed or the refusal naming `coincident`, (r) a line in `part_derive`'s description for the in-place route, no `into`, (s) a probe of a global-variable column in `config_table`, group 6. (b)'s move and (f) to (l) not in it (`## Run 2026-11-27`).
Met again 2026-12-03 ((i); findings 2026-12-03, "a subassembly inserted into a large
assembly", point 4), build `20261130-090728`: an extrude's start offset cannot be set back to the sketch
plane: `dimension_set` refused "the value must be > 0 mm (got 0)"; `vba_run` on
`ExtrudeFeatureData2.FromType = 0` and `ModifyDefinition` held, one call. Proposed by the
session: `startOffsetMm: 0` in an extrude edit meaning from the sketch plane, or
`dimension_set` turning 0 there into that.
(t) done in the run of 2026-11-27, group 4, split out as S207 (Waiting).
(u) done in the run of 2026-11-27, group 11, split out as S341 (Waiting).
(v) done in the run of 2026-11-27, group 10, split out as S323 (Waiting).
Decided 2026-12-05 by the owner: (t) taken into the run of 2026-11-27, group 4, a probe of a discard, then `sketch_finish {discard}`; (u) group 8, a probe, then `material_set {body}`; (v) a line in `weldment_member`'s description, on S151's step in group 6, no member edit (`## Run 2026-11-27`). (i)'s start offset of 0, met again 2026-12-03, not in it.
Met again 2026-12-08 and 12-11 (findings 2026-12-08, "an assembly copied to a new folder with
every part it uses", point 1: (h), the references of 24 copied files repointed by `vba_run`
`ReplaceReferencedDocument`, 33 references, each `True`, after `doc_pack` refused (S212); "a
small machined bracket (six features) and its A3 drawing", point 1: (f), a slot with no
relations, three `sketch_constrain` calls and 10 relations and dimensions to define it;
2026-12-11, "a revolved two-body placeholder", point 4: (u), one material on a two-body part of
aluminium and acrylic, the mass wrong for the second body), build `20261130-090728`.

(w) Sorted out of the entries of 2026-12-08 ("a one-lane printed part widened and its per-lane
features", point 1; "copied parts driven by new equations", point 1, part), build
`20261130-090728`: `feature_pattern_linear` cannot pattern both ways along one axis from a seed
in the middle (SOLIDWORKS' second direction along the same line with "pattern seed only", or a
symmetric pattern). Five lanes at -120..120 from a seed on the mid-plane took two patterns,
`+z` and `-z`, count 3 each, their counts driven as `("Lanes" - 1) / 2 + 1`, and a one-sided
seed a third feature, a mirror of both; by `vba_run` (`FeatureLinearPattern5`) one feature both
ways failed too (the same plane selected again with mark 2 deselected it). Proposed by the
sessions: a second direction that is the first reversed, seed only, or a `symmetric` flag.
Local. Not decided.

(x) Sorted out of the entries of 2026-12-08 ("a one-lane printed part whose lane is an outward
shell", points 1 and 2; "copied parts driven by new equations", point 1, part; "a printed
drum's hub rebuilt as a body apart", point 1), the same build: no pattern of bodies. A linear
pattern of a mid-plane extrude, its outward shell and a cut was refused `VERIFY_FAILED` "has no
faces", the hint naming spacing and direction, not the shell SOLIDWORKS does not pattern; a
circular pattern of a gusset whose body stood apart (`merge:false`, or joined later by
`body_combine`) failed twice "created no feature", the hint "Instances must land on the body".
Workarounds: `body_move {copies}` each way (its copy count no dimension, so a count global
cannot drive it), `vba_run` `FeatureLinearPattern5` with the body at mark 256 (five calls; its
count and spacing then dimensions), a sketch mirror and six bodies combined (about 10 calls for
1). Proposed by the sessions: `feature_pattern_linear` and `feature_pattern_circular` take
`bodies`, as `feature_mirror` does; meanwhile the hint names a body standing apart, or a shell,
as a cause, and a body pattern or a sketch mirror as the way. Local. Not decided.

(y) Sorted out of the entries of 2026-12-08 ("three printed multi-body and single-body parts",
point 5) and 2026-12-09 ("a printed part's internal galleries replaced", point 2), the same
build: no feature scope on `feature_extrude`. A boss meant to merge every body of a body
pattern whose count an equation drives: `body_combine` stores the bodies picked, so at a higher
count the new instance stayed a body of its own, no warning, seen only from `bodies:2`; by
`vba_run` `ExtrudeFeatureData2.FeatureScope = False` (all bodies) held at 2 to 5 instances. A
cut meant to trim one body of two cannot be made: a roof body and two `body_combine subtract`
instead, three features for one. Proposed: a scope input on `feature_extrude` (all bodies, or
the bodies named). Local. Not decided.

(z) Sorted out of the entry of 2026-12-08 ("three printed multi-body and single-body parts",
point 3), the same build: no tool changes a sketch's plane. By `vba_run`,
`Extension.ChangeSketchPlane` returned False or raised `Type mismatch` in every form tried;
workarounds: `body_move` of the seed body (its distance then driven by an equation), and for a
cut the sketch drawn again on the new plane (4 calls, every dimension's equation bound again).
Proposed: a probe of `ChangeSketchPlane`'s arguments on 2023, then `sketch_edit {plane}` or a
tool of its own. Local. Not decided.
A line for (i) 2026-12-08 (findings 2026-12-08, "three printed multi-body and single-body
parts", point 6): an extrude's start offset set by `vba_run` (`FromType = 3`,
`FromOffsetDistance`) took (`ModifyDefinition` True) but gave no dimension (`D2@` and up
Nothing), so no equation can drive it; mid-plane with a start offset was refused. An edit
taking a start offset would need its dimension too.
Met again 2026-12-15 to 12-18 (findings 2026-12-15, "a welded tube frame", points 5 to 7: (l),
the mass unit set by `vba_run` on every new part, (u) and (f); 2026-12-16, "a turned and drilled
tube", point 5, and 2026-12-18, "a frame's revision", point 11: (f), six and eight relations a
slot), builds `20261214-135811` and `20261217-164952`.
A line for (s) 2026-12-18: the same need through `equation_set` is S252.

(aa) Sorted out of the entry of 2026-12-15 ("a welded tube frame", point 6), build
`20261214-135811`: `weldment_member`'s ISO square tube offers 20x20x2, 30x30x2.6, 40x40x4 and
80x80x5, and no tool writes a custom profile, so a 40x40x2 tube cannot be a member; extruded
tube bodies give the exact volumes, and `model_cut_list` then refuses the part as no weldment.
No tool renames a body. Proposed: a profile written from a size, or a cut-list read of a
multibody part. Local, new options. Not decided.

(bb) Sorted out of the same entry, point 15: `asm_insert` takes a rotation as one axis and
angle, so a component turned twice needs the composed rotation worked by hand. Proposed: a
matrix input. Local. Not decided.

(cc) Sorted out of the entry of 2026-12-16 ("a probe of sketch text", point 1), build
`20261214-135811`: `sketch_add`'s text has no alignment (centre), and neither its result nor
`sketch_info` gives the text's size; the width was read by an extrude with `merge:false` and
`body_list`. Proposed: the text's box in both results, and an alignment. Local. Not decided.
Met again 2026-12-19 ((f); findings 2026-12-19, "an unattended run of four days", point 26),
builds up to `20261218-122110`: `sketch_add` slots with no tangent relations, six relations each
by hand.

(dd) Sorted out of the entry of 2026-12-19 ("an unattended run of four days", point 6), builds
up to `20261218-122110`: `feature_revolve` has no direction for a partial angle: 90° went the
wrong way, reported `ok`, and `angleDeg` 0 with `angle2Deg` 90 was refused; the centreline drawn
from its other end turned it. Proposed: a direction (or `reverse`) on `feature_revolve`, or the
second direction taken alone. Local. Not decided.

(ee) Sorted out of the same entry, point 26: no insert of one component at many placings, 23
calls for 23 placings of one part. Proposed: `asm_insert` taking a list of placings. Local. Not
decided.

(ff) Sorted out of the same entry, point 26: no `fix` for a whole sketch, every point fixed in
one call. Proposed: `sketch_constrain` fixing a sketch named whole. Local. Not decided.

Met again 2026-12-28 ((h); findings 2026-12-21, "where-used map", point 1, planned; 2026-12-22, "folders moved with their references", its
opening lines; 2026-12-23, "files moved across folders", point 3), builds `20261221-102904` and `20261222-182557`: files moved on disk, then
`ReplaceReferencedDocument` on the closed files by `vba_run`, 66 and 114 references, right each time, up to 507 files scanned before and
after. The reading half of it is S356.
Met again 2026-12-28 ((f); findings 2026-12-28, "a frame part and three sheet-metal parts", point 5; "a three-sheet drawing of a multibody
part", point 4), build `20261225-081247`: 5 to 13 `sketch_constrain` steps a slot; 40 steps in two calls for four slots.
Met again 2026-12-28 ((l); findings 2026-12-28, "a three-sheet drawing of a welded group", point 6; "a top assembly of 13 components", point
7), build `20261225-081247`: the mass unit by `vba_run`, `SetUserPreferenceInteger` 263 (unit system) to 4, then 259 (mass) to 3; with 263 at 5
(MMGS) the second returned False.

(gg) Sorted out of the entry of 2026-12-28 ("a floor layout", point 2), build `20261225-081247`: a closed `polyline` gets no horizontal or vertical
relations where a `rectangle` does, so four more `sketch_constrain` steps make it fully defined. Proposed: an option for them on
axis-parallel sides. Local. Not decided.

(hh) Sorted out of the entry of 2026-12-28 ("a four-sheet A3 drawing", point 9), the same build: no tool writes the flat face of a plain part
to DXF (`sheetmetal_export_flat` is for sheet metal). By `vba_run` `ExportToDWG2` of the selected face: False and no file with the
alignment passed as `Double()`, True with it in a `Variant` first and the views argument an empty `Variant`; 26 circles and 12 lines, all
as the model's. Proposed: a tool, or that option. Local. Not decided.

(ii) Sorted out of the entry of 2026-12-28 ("fixed components moved out of one subassembly", point 2), the same build: no tool moves
components from one subassembly to another, or up a level, with their mates kept; `asm_structure` forms from top-level components and
dissolves whole subassemblies only. Some 20 calls (inserts at the old placements, mates deleted and made again), and it held. Local. Not
decided.

(jj) Sorted out of the entry of 2026-12-28 ("a turning drum", point 6), the same build: `asm_component_set {configs:"all", flexible}` is
refused, `flexible` being for this configuration only, so it takes a call and a `config_activate` for each. The error is clear. Proposed:
`flexible` with `configs:"all"`. Local. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, (f), (l), (gg) and (jj) in group 4. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 ((gg); findings 2026-12-29, "a hinged mechanism of six swinging parts", point 10; "six swept hoses in one part", point 4), build
`20261225-081247`: `sketch_add`'s lines and polylines come without horizontal or vertical relations. New: a circle drawn on the origin gets no
coincident relation, a polygon does.
A line for (hh) 2026-12-30 (findings 2026-12-30, "some 130 shop drawings", point 7), build `20261225-081247`: `ExportToDWG2` of a plate's bottom face
comes mirrored whatever its flip flags.

(kk) Sorted out of the entry of 2026-12-29 ("a bent bracket, a catch box", point 7), build `20261225-081247`: a feature made with one configuration
active came in unsuppressed in the others, and the feature calls have no "this configuration only"; `config_table` with `$STATE@` for every feature in
every row cured it. Proposed: a `configs` option on the feature tools, or a usage line naming `config_table`. Local. Not decided.

(ll) Sorted out of the entries of 2026-12-29 ("a hinged mechanism of six swinging parts", point 12; "a bent bracket, a catch box", point 8), build
`20261225-081247`: `feature_hole` and `sheetmetal_bend` leave their own sketches undimensioned, so an edit, a constrain and a finish each;
`feature_hole`'s countersink for M4 takes 9.2 from the table with no input for another. S38 (closed) decided against a dimensioning option for the
hole. Proposed: that option for both, and the countersink's diameter. Local. Not decided.

(mm) Sorted out of the entry of 2026-12-29 ("a hinged mechanism of six swinging parts", point 8), build `20261225-081247`: `feature_chamfer {edit}`
can not change the type: a `distance_distance` one asked for `type:"equal"` is refused; two equal distances do it. Proposed: the refusal names that
way. Local, small. Not decided.

(nn) Sorted out of the entry of 2026-12-29 ("a bent bracket, a catch box", point 5), build `20261225-081247`: `asm_mate_add` refuses a limit distance
with a negative minimum. Way round: a datum plane behind the part, the limit counted from it. Proposed: the refusal names that way, or the server
makes the plane. Local. Not decided.

(oo) Sorted out of the entry of 2026-12-29 ("two read-only checks of an assembly with swinging parts", point 7), build `20261225-081247`:
`sketch_constrain` can not make a dimension of 0 (S324, closed, gave that to a mate). Proposed: a probe, or the hint naming the relation to use.
Local. Not decided.

(pp) Sorted out of the entries of 2026-12-29 ("a read-only check of a large assembly, and flat sheets", point 10) and 2026-12-30 ("sheet-metal parts
made and redrawn", point 16), build `20261225-081247`: no call reads a reference plane's normal (`vba_run` did), and `ref_plane` at an angle needed
`flip` about every other time, the normal in its result the first word of it. Proposed: the normal in `feature_info` of a plane, and a line on which
way an angle turns. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, (kk), (mm), (oo) and (pp) in group 2, (nn) in group 4. Decided 2026-12-30 in the
plan, not the owner: the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run
2026-12-28`). (ll) offered as a new option, not picked: stays Open.

### S79 - `doc_undo` undoes the step before an `equation_set`, reported `ok`, and is refused after a chamfer split by `flipEdges` - OPEN 2026-11-16

(a) Sorted out of the entry of 2026-11-16, point 9. On build `20261116-080311`: `doc_undo`
right after a `distance_distance` chamfer with `flipEdges:[1]` that moved an edge to a
chamfer of its own (S51, S75) failed `VERIFY_FAILED: Nothing changed: SOLIDWORKS had
nothing to undo, or the last step can't be undone. Hint: Check the model with
feature_list.`; both chamfers stayed. In the same part `doc_undo` of a cut made after it
worked, and of a plain `equal` chamfer in another part. Not reported `ok`; not tried on
the build before. Bears on S51 and S75 (Closed).

Proposed (a): the hint, after a chamfer call that split off a chamfer, names `feature_delete`
of both chamfers; or the chamfer call records the split so `doc_undo` removes both. Local.
Not decided.
Decided 2026-11-16 by the run, not the owner: (a) not in the run of 2026-11-16, because it
is not in group 2's files, is not reported `ok`, and is a hint only.

(b) **A result reported `ok` while wrong.** Sorted out of the entry of 2026-11-16 (the
scenario test of build `20261116-124830`), point 8. `doc_undo` (1 step) right after an
`equation_set` (a variable and an extrude's depth linked to it, no change to the geometry)
in a part whose last feature was a 10 × 10 × 5 boss returned `volumeDeltaMm3: -500`: the
boss was gone and the equation kept (a `dimension_set` on the depth was still refused
naming it). SOLIDWORKS undid the step before the server's last change, which is not an
undo step of its own. The result named no feature removed, though the description says
it "Returns the features removed or restored", and said nothing of the `equation_set`
left in place. Reported `ok`.

Proposed (b): `doc_undo` knows when the server's last change left no undo step (an
`equation_set`, and any other such call) and refuses with what it would undo instead, or
at least names the step it undid and the features it removed. Local. Not decided.
Decided 2026-11-16 by the run, not the owner: (b) stays Open, outside the run of
2026-11-16, marked as a result reported `ok` while wrong for the next plan to take first,
because `doc_undo` is in none of groups 4 and 5's files and the run's groups are set.
Decided 2026-11-21 by the owner: (b) taken into the run of 2026-11-21, group 2: `doc_undo` refuses after a change that left no undo step, naming it and the step it would undo; (a) stays Open (`## Run 2026-11-21`).
**Done in the run of 2026-11-21: (b), split out as S113 (Waiting).** **Left open: (a).**
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, (a) in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S80 - `sketch_add` relates what it draws to model edges and moves it off the coordinates given, with no warning - OPEN 2026-11-16

(a) Sorted out of the entries of 2026-11-16 ("an edit of two mirrored printed parts",
point 1; "a part edited by rollback", point 4), on build `20261116-124830`. A rectangle
drawn on a planar face with corners [[100, 40], [-95, 43]], its bottom on the face's
boundary edge, came back with `relations: ["coincident: a model entity, Line1 start",
"midpoint: Line3 end, a model edge"]`, 2.5 tall where 3 was drawn, and the sketch fully
defined with no dimension; the next `sketch_constrain` dimension was refused as
over-defining. Two rectangles with corners on body edges projected into the sketch plane
got "coincident: a model edge" and "midpoint: Line8 end, a model edge", and one moved: 10
wide drawn, 9 after, a corner pulled to a model edge's midpoint. The relations are listed,
as S56 (Closed) decided; nothing says the solved shape differs from the input, and the
tool's description says inference is off while the server draws. Reported `ok`.
Workaround: draw 1 mm clear of every model edge and place by dimensions, about 3 calls
more a sketch; held six times.
(b) The second entry, point 3: `sketch_add` of a 3-point arc whose centre fell exactly on
an existing corner merged the centre onto it (reported in `merged`), which made the arc's
radius equal to a plate thickness and left the radius dimension redundant. Workaround: the
mid point 0.02 off, so the centre lands near, then tangents and a radius. Bears on S65 (e),
which makes `sketch_add` merge ends that meet.

Proposed: (a) `sketch_add` compares each point it was given with where the solved sketch
has it, and warns, naming the relation, when one moved more than the sketch's tolerance;
(b) the description says a 3-point arc's centre is merged like its ends, or the centre is
not merged; weighed with S65 (e). Local. Not decided.
Met again 2026-11-17 (findings 2026-11-17, "a printed C-profile part, two bands off its
side face", point 1), build `20261117-012659`: a `rectangle` by corners on a planar face,
its two short sides on the face's boundary edges, came back with "coincident: a model edge,
Line1 start" and "coincident: a model entity, Line3 end" (a vertex), the corners as drawn;
the next `sketch_constrain` dimension from the origin to a corner was refused as
over-defining, nothing applied. Here the relations were what the part wanted (the band
follows the base's edges) and were kept: one length dimension then fully defined it, and it
held at a second set of variables; the same on a second band. New: the relations are
sometimes wanted. Proposed by the session for the fix: an option to keep or drop relations
to model geometry, the result naming them as now.
(c) Sorted out of the entry of 2026-11-18 ("a part's outline sketch redrawn and driven",
point 3), on build `20261118-060615`: a `sketch_add` `rectangle` drawn 8 x 8 came back with
`"equal: Line2, Line1"`, a square for good, so a width and a height from different variables
would later conflict. Listed in the result, so a read and not a fault; a closed `polyline`
with horizontal and vertical from `sketch_constrain` held. Proposed: weighed with (a), the
description saying a rectangle drawn square gets an `equal`, or no `equal` added. Local. Not
decided.
Decided 2026-11-21 by the owner: (a) and (c) taken into the run of 2026-11-21, group 7, warnings; (b) stays Open (`## Run 2026-11-21`).
Decided 2026-11-21 in the plan, not the owner: no option to keep or drop relations to model geometry in this run, because it is a new option the owner was not asked, and the warning shows either case.
(a) and (c) are done: moved to Waiting as S140, 2026-11-24 (the run of 2026-11-21, group 7).
(d) Sorted out of the entry of 2026-11-24 ("a multi-body envelope part from a vendor
drawing", point 2), on build `20261124-174916` (before S140's fix): a `rectangle {corners}`
on the Front plane, its corners on the projection of two model edges (a plate's outline over
existing members), failed `FEATURE_FAILED: SOLIDWORKS could not create the rectangle`, the
hint naming degenerate geometry, which it was not. The same four corners as a closed
`polyline` were drawn at once. Likely the inference of (a), here refusing outright rather
than moving the shape. Not reported `ok`. Proposed: a probe of whether the inference to the
projected edges makes the rectangle fail; then the hint names model edges under the corners
as a cause, or the rectangle is drawn as the polyline is. Local. Not decided.
Decided 2026-11-27 by the owner: (d) taken into the run of 2026-11-27, group 1, a probe first; the rectangle then drawn as the polyline is, or the hint naming model edges under its corners; (b) not in it (`## Run 2026-11-27`).
(d) is done: moved to Waiting as S160, 2026-11-27 (the run of 2026-11-27, group 1).
(a) and (c) closed 2026-11-27 as S140, (d) as S160: both held in the scenario test of build
`20261127-085502` (findings 2026-11-27, points 5 and 8). S80 stays Open for (b).
Met again 2026-12-15 and 12-16, with the warning of (a) (findings 2026-12-15, "a welded tube
frame", point 7; "a read-only check of a large assembly", point 14; 2026-12-16, "a sheet-metal
console", point 15), build `20261214-135811`: rectangles snapped to model edges, to an outer
rectangle's corners 2 mm off, to another unused sketch's line and to the origin's axis; the
relations deleted by hand before dimensioning. A construction centre `rectangle` sent with four
circles on its corners failed `VERIFY_FAILED` "4 lines created".
Met again 2026-12-28 (findings 2026-12-28, "a floor layout", point 1), build `20261225-081247`, twice: a rectangle drawn about 14 mm from another block's
edge ended flush with it, with a coincident relation; one nested 2 mm inside another merged with it. Reported `ok`; the entry does not say
whether (a)'s warning (S140, closed) was there. Workaround: a closed polyline and a shell, two features deleted first.
Met again 2026-12-30 (findings 2026-12-29, "a hinged mechanism of six swinging parts", point 10; "a panel of bought valves", point 3; "a shared bought
part redrawn", point 11; 2026-12-30, "sheet parts of a large assembly mended", point 3), build `20261225-081247`: with the warning of (a) where the
entry says so: a rectangle nested 1.2 inside another snapped onto its corners; an arc in a 3D sketch snapped its end onto another arc's centre 35 mm
off, and the sweep then refused two chains; a rectangle near model edges came out 1 to 1.4 off; relations to model vertices, edges and planes taken
unasked. Ways round: closed polylines, and in the 3D sketch lines first and arcs last. In the first, four circles overlapping in pairs also gave
contours `invalid`.

### S82 - `sketch_constrain` angular where two lines meet only virtually turns the shape inside out, reported `ok` - OPEN 2026-11-16

(a) **A result reported `ok` while wrong.** Sorted out of the entry of 2026-11-16 ("a part
edited by rollback", point 1), on build `20261116-124830`: S42 (Closed) again. An angular
dimension between a 3 mm line at 20° and a long horizontal line 55 above it, which meet
only virtually far away, `valueDeg` 60 meant as the other line's slope: the line flipped
to 120°, the trapezoid's corners collapsed onto the axis (126 wide became 6), reported
`ok` with "textAt lies in the supplementary angle, so the dimension is on the angle that
was 119.99°... then 60°" (S6's line) and "geometry measures 60°". The geometry did measure
60° on the dimension's own angle, so the check passed a shape turned inside out; only the
`changed` list (a line from 126 to 6 long) showed it, and S42's sign of a line turned by
more than 90° did not fire. Workaround: `sketch_finish`, then `dimension_set` of the same
dimension to 120, which flipped it back. Carried again in another entry of that day ("an
edit to four printed parts", point 7) in a session's own words, an angular dimension's
`textAt` turning a line to the supplementary angle, not seen there; likely the same.
(b) The same entry, point 2: angular 45 at a sketch point made the intersection of two
lines (a lead-in's virtual sharp), drawn at 135° between the rays: the tool took the angle
between the rays, mirrored three segments and said so in a warning (S42's warning, held).
The repair by `dimension_set` 135 after `sketch_finish` then left a perpendicular 3 mm
segment solved to the far side, so the closed profile crossed itself
(`contours.problem: "EntXEnt"`); `dimension_set` reported `ok`, volume 0, since no feature
used the sketch yet. Workaround: the sketch drawn again with the angle dimensioned first,
at the value between the rays as drawn (135), before any distance; held.

Proposed by the session: (a) a warning when a `changed` length drops by more than half, or
a refusal when `textAt` names one sector and the value moves the line into the other (S42
was decided a warning, not a refusal, by the owner); (b) `dimension_set` on a sketch
dimension reads the sketch's contours after and warns when one became invalid. Local. Not
decided.
Decided 2026-11-21 by the owner: (a) taken into the run of 2026-11-21, group 7, a warning as S42 was decided; (b) stays Open (`## Run 2026-11-21`).
(a) is done: moved to Waiting as S141, 2026-11-24 (the run of 2026-11-21, group 7).
(a) closed 2026-11-27 as S141: held in the scenario test of build `20261127-085502`
(findings 2026-11-27, point 6). S82 stays Open for (b).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, (b) in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S85 - `feature_delete`'s dry run lists as kept an absorbed sketch the real call removes - OPEN 2026-11-16

Sorted out of the entry of 2026-11-16 ("an edit to three printed parts", point 4), on build
`20261116-124830`. The dry run of a delete of a loft cut said `keptAbsorbed: ["...start
sketch", "...run sketch<2>"]`; the real call removed the `<2>` one and said so plainly:
"SOLIDWORKS also removed '...<2>' (absorbed by ...), which was not planned." The `<2>` is
the loft's reference to a sketch another feature owns. Not a wrong result, but the dry run
did not say what the call would do. Bears on S64 (d) and S54 (Closed parts and item).

Proposed: a probe of how SOLIDWORKS lists such a reference; the plan counts it as going
with the feature that holds it. Local. Not decided.
Met again 2026-11-17 (findings 2026-11-17, "an existing printed bracket's copy edited",
point 3), build `20261117-012659`, and its cause seen: `feature_extrude` of an already
consumed sketch returned `"consumedSketch":"<the profile sketch>"`, while `feature_list` then
showed the new feature's child as `<the profile sketch><3>`, a derived copy SOLIDWORKS makes
for a shared sketch. Deleting a first such extrude warned "SOLIDWORKS also removed '<the
profile sketch><2>' (absorbed by ...), which was not planned": the copy the server's own
extrude had made. Nothing was lost (the volume came back exactly). Proposed by the session:
the extrude result names the derived copy when the sketch was already consumed, and the
delete's dry run lists it as absorbed, not unplanned.
Met again 2026-12-24 (findings 2026-12-24, "scenario test of group 11", point 6), build
`20261224-200437`, on a structural member: the dry run lists its plane and profile sketch under
`keptAbsorbed`; the real delete of the same kind of member removed both, with two warnings "which
was not planned".
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S86 - `sketch_delete` removes a polygon's construction circle unasked, with its dimensions and relations - OPEN 2026-11-16

Sorted out of the entry of 2026-11-16 ("an edit to two printed parts", point 3), on build
`20261116-124830`. (a) `sketch_delete` of a polygon's six lines also removed its
construction circle, which carried the polygon's centre dimensions, its diameter and an
`equal` to the other polygon's circle: `"removed":["Arc1","Line1",...,"Line6"]` while the
checks said "6 segment(s) gone". The other polygon was left with no size (under-defined).
The result lists it; a warning that a segment not asked for went, with the dimensions and
relations that went with it, would have saved a `sketch_info`. (b) The new dimensions took
the freed names (`D1`, `D2`, `D3`), so the old equations on `D2` and `D3` bound to them
again; right here by luck of order. The entry does not say whether S54 (c)'s pick-up
warning came (S54, Closed).

Proposed: (a) a warning naming each segment removed that was not named, with the
dimensions and relations that went with it; (b) a probe that S54 (c)'s warning fires after
`sketch_delete` and a new dimension of a freed name. Local. Not decided.
Met again 2026-11-17 ((b); findings 2026-11-17, "a part's two plates cut back by
redrawing one sketch", point 2), build `20261117-012659`: a sketch redrawn reuses the
dimension names `D1@`, `D2@`... in the order the new dimensions are added, so an old name can
point at another size (`D5@<sketch>` was a 12.2 bound to a global before, a 20 after).
Deleting the equation before deleting the geometry held, with no rebuild error 51, and the new
binding went to the name `sketch_constrain` returned. Not said whether S54 (c)'s warning
fired; the order the session used avoided the case.
Decided 2026-11-21 by the owner: (a) taken into the run of 2026-11-21, group 7; (b) stays Open (`## Run 2026-11-21`).
(a) is done: moved to Waiting as S142, 2026-11-24 (the run of 2026-11-21, group 7).
(a) closed 2026-11-27 as S142: held in the scenario test of build `20261127-085502`
(findings 2026-11-27, point 7). S86 stays Open for (b).
Met again 2026-11-27 ((b), the other way; findings 2026-11-27, "a hole in a part's sketch
replaced by a slot", point 1), build `20261127-085502`: `sketch_delete` of an equation-driven circle
(its two position dimensions driven by equations, its diameter driving an `equal` to a
second circle) reported `"removed":["Arc1"]`, "relations 6 → 2", nothing of dimensions or
equations. The diameter went too, leaving the second circle with no size; the new dimensions
took the freed names (`D2` now that circle's diameter), and `equation_list` after
`sketch_finish` showed the two equations on the old `D2` and `D3` deleted with the circle, so
nothing bound to the new `D2`. Safe here; only `equation_list` told it. Proposed by the
session: `sketch_delete` lists the dimensions and equations that went with the segments.
Met again 2026-12-11 ((b), the other way; findings 2026-12-11, "a symmetric printed part of two
side walls", point 10; "a large assembly opened read-only to read component positions", point
4), build `20261130-090728`: `sketch_delete` of two lines whose dimensions had equations
removed the dimensions and their equations, its result saying only `relations 12 → 6` (and `28
→ 24`, a typed dimension to a deleted line gone too); found by `equation_list` and
`sketch_info`, set again by hand. The proposal stands: the result lists the dimensions and
equations it removed.
Met again 2026-12-13 ((b), the other way; findings 2026-12-13 (2), point 2), build
`20261130-090728`: three sides of a revolve's rectangle deleted dropped two dimensions of the
line kept (`D3`, `D4`, relations 8 to 2), not said in the result; found by `sketch_info`.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, (b) in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 ((b), the other way; findings 2026-12-29, "two read-only checks of an assembly with swinging parts", point 6), build
`20261225-081247`: `sketch_delete` of a segment dropped its dimension's equation with no warning; the part's second set of sizes showed it.

### S94 - `feature_helix` and `feature_sweep`: where a helix starts, and a profile off the start of a tapered helix, not in the descriptions - OPEN 2026-11-18

(a) Sorted out of the entry of 2026-11-17 ("a turned printed part with a flange and a swept
internal thread", point 2), on build `20261117-012659`: the same inputs as a helix built
earlier that day (a circle at the origin on a planar face with normal +Y, frame xAxis
[1,0,0], yAxis [0,0,-1]; `height_pitch`, `clockwise:true`, `startAngleDeg` 0): that one
started at +Z, this one at -X (`startMm` [-29.25, …, 0], `profilePlaneNormal` [0,0,1]). The
description says 0 is at Z for a top-like sketch. The part had no phase to keep, so the
profile went on the plane the result named and the volume matched. Read `startMm`, not the
description. Proposed by the session: find what sets the start (the circle's start point?)
and say it, or measure `startAngleDeg` from a stated axis whatever the circle.
(b) Sorted out of the entry of 2026-11-17 ("a turned printed part with two swept internal
threads", point 2), the same build: `feature_sweep` along a tapered `feature_helix` carries
the profile without tilting with the taper, so a profile placed above or below the helix's
start gives a thread whose depth is off by that height × tan(taper): about 0.03 mm deep
against the taper, 120 mm³ on one thread, for a profile 1 mm below; drawn with each point's
radius on the taper, it matched. Reported `ok` both ways, rightly: the geometry is
SOLIDWORKS'. Proposed by the session: one line in a description ("a profile off the start of
a tapered helix: draw its points on the taper").

Local, descriptions (the tool list is at its byte budget). Not decided.

### S96 - `sketch_constrain` does not check a relation to a model edge - OPEN 2026-11-18

Sorted out of the entry of 2026-11-17 ("three printed parts of a box and its lid", point 3),
on build `20261117-012659`. `sketch_constrain {relation:"concentric"}` between a sketch
circle and a model circular edge `{at, type:"edge"}` lying in the sketch's face: `checks`
"geometry not checked (model geometry, or a segment of a non-parallel sketch)", relation
added, `ok`. It was right (read after the cut by `face_list {surface:"cylinder", radiusMm}`),
but it is the check a session needs most for a relation to a model edge.

Proposed by the session: for a circular edge parallel to the sketch, the check reads the
edge's centre and radius against the sketch circle's centre. Local. Not decided.
Met again 2026-12-11 (findings 2026-12-11, "a symmetric printed part of two side walls", point
6), build `20261130-090728`: four `collinear` relations and one `coincident` to model edges or
a vertex came back "geometry not checked"; the sketches solved right (volumes to 0.001).
Harmless here.

### S99 - `sketch_import` of a DXF whose geometry is in a block, and an imported sketch `sketch_edit` refuses - OPEN 2026-11-18

(a) Sorted out of the entry of 2026-11-17 ("a weldment profile made from a vendor's DXF",
point 1), on build `20261117-012659`: an R12 DXF whose geometry sits in a BLOCK placed by one
INSERT (ENTITIES holds only the INSERT at 0,0, scale 1) failed `FEATURE_FAILED: The sketch
from '...' has no segments; it was removed. Hint: Check the drawing's layers and units.` The
hint points at layers and units; the cause is the block. Workaround: the block's 106 LINE and
8 ARC entities written flat into ENTITIES by a short script; the import then read 114
segments, and a 100 mm extrude of it 29 998.945 mm³ against 29 998.9 figured from the loops.
Proposed by the session: explode INSERTs on import, or say the drawing holds only block
references.
(b) The same entry, point 2: `sketch_edit` refused the imported sketch twice, `FEATURE_FAILED:
SOLIDWORKS did not open sketch '<name>' for editing. Hint: It may be suppressed, rolled back
or derived`; none of the three held (renamed by `feature_rename`, its test extrude deleted,
kept, not suppressed, `feature_list` showing it as `ProfileFeature` under the Front Plane).
So its 114 segments could not be fixed or dimensioned. Not probed whether the rename (a name
starting with a digit) or the import is the cause. Proposed: a probe of which.

Local. Not decided.

(c) Sorted out of the entries of 2026-12-16 ("a probe of sketch text", point 2; "a sheet-metal
console", point 16), build `20261214-135811`: `sketch_import` has no offset or placement, so a
script moved the DXF first; an extrude of an imported outline of 359 to 530 lines takes 50 to 57
s, past the 50 s limit once (`TIMEOUT`, completed, the next call `BUSY`). Proposed: an `atMm`,
and a line on the time. Local. Not decided.
Met again 2026-12-16 ((b); findings 2026-12-16, "a vinyl lettering part", point 1): `EditSketch`
by `vba_run` on an imported sketch left no active sketch, three tries, no error.

### S105 - No tool hides or shows reference geometry and sketches - OPEN 2026-11-21

Sorted out of the entry of 2026-11-18 ("a weldment frame of 16 members in one custom
profile", point 6), on build `20261118-060615`. At the end of a part the owner wanted every
reference plane, path sketch and structural member's profile sketch hidden; no tool does it
(`view_screenshot`'s `hidePlanes` and `hideSketches` hide them for the picture only, and
restore them), and `vba_run` was off. Left to the owner by hand: 5 planes, 5 path sketches,
9 profile sketches.

Proposed by the session: a `feature_visibility {features | kinds:["plane", "sketch",
"profile_sketch"], show}` that hides by name or by kind (a member's profile sketch a kind of
its own), each feature's visibility read back; or a `hide` option on `doc_save`. Local. Not
decided.
Met again 2026-12-15 and 12-16 (findings 2026-12-15, "a welded tube frame", point 6; 2026-12-16,
"a sheet-metal console", point 6; "a vinyl lettering part", point 2), build `20261214-135811`:
one sketch left shown drew a line through every parent up to the top assembly, hidden by
`vba_run` (`BlankSketch`); `model_review` does not name a sketch left shown; `ref_coordsys`
leaves its `3DSketch1` shown.
Decided 2026-12-18 by the owner: not in the run of 2026-11-27, an option offered for it and not
taken; stays Open.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 4. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S109 - `NOT_CONNECTED` after `asm_component_move` and `doc_rebuild` on a subassembly open beside its parent, SOLIDWORKS responding - OPEN 2026-11-21, parked: probed twice, not reproduced; S231 names the way out

Sorted out of the entry of 2026-11-18 ("a shared global variable changed in two parts",
point 6), on build `20261118-060615`. In an assembly's limit-mate configuration a component
was moved twice (13.2 s and 14.5 s), each followed by `doc_rebuild` (the second 6.7 s); the
next call, `asm_component_list`, failed `NOT_CONNECTED` "SOLIDWORKS is running (pid ...) but
can't be reached over COM". The process answered `Responding: True`, its window title naming
the subassembly as dirty. The user brought it back by hand; what it showed is not known. The
hint ("still starting", "different privileges") fits neither. Bears on S60 (b) (Closed part)
and S89 (the `NOT_CONNECTED` hint).

Proposed: a probe, the same moves and rebuilds on a subassembly open beside its parent,
`sw_status` and `dialog_list` when the connection goes; the hint names a modal dialog as a
cause where one may be up. Local. Not decided.
Decided 2026-11-21 by the owner: taken into the run of 2026-11-21, group 3, a probe; the hint names a modal dialog where one is up (`## Run 2026-11-21`).
Probed 2026-11-22 by the run, not reproduced. SOLIDWORKS 2023 SP3 started from its exe;
the live test `AssemblyLiveTests.Moves_and_rebuilds_in_a_limit_mate_configuration_of_a_subassembly_open_beside_its_parent_keep_the_connection`:
a subassembly of two 20 mm cubes, a configuration added and active, a limit distance mate in
it (20..72.5, then as in the finding its limits moved to 15..72.5 by
`dimension_tolerance_set` and its nominal set to 15), saved and left open; a parent holding
it and a third cube, with a coincident mate. After each call the session's attachment and
pid and the dialogs up were read: in the subassembly `asm_component_move` (2.2 s),
`doc_rebuild` (1.2 s), a second move (1.5 s), a forced rebuild (1.2 s),
`asm_component_list` (1.1 s); in the parent a move of its part (1.8 s), a rebuild (1.2 s),
a second move (1.5 s), a forced rebuild (1.1 s), `asm_component_list` through every level
(1.6 s), the subassembly's list again (1.3 s). Every call `ok`, attached throughout to the
same pid, no dialog after any. The finding's moves took 13 to 15 s each, so its assembly
was heavier or SOLIDWORKS short of memory (a 77 MB working set). A lead: the same entry's
SOLIDWORKS had been started by `sw_connect {launch:true}` on that build (its points 1 and
3), which ran it with `-Embedding`, out of the running object table (S89); once the server
let go of its reference, no attach could reach it again, which is the message seen. S89's
fix (`46920a1`) launches the exe and names such an instance in the hint. What made the
server let go (a disconnect error on the call after the rebuild) is not known. No server
change: no dialog was found for the hint to name. Met again: `sw_status` and `dialog_list`
read at once, and SOLIDWORKS' command line (`-Embedding` or not).
Decided 2026-11-22 by the run, not the owner: the probe's live test kept as the guard of the
sequence (as S81's), because it is the only live case of moves and rebuilds beside an open
parent and costs one test's time in the area.
Parked 2026-11-27 by the owner (the opening answer of the run of 2026-11-27): probed 2026-11-22 in the run of 2026-11-21 and not reproduced, its guard test kept, not met since; taken up when met again.
Met again 2026-12-08 to 12-11, in ten entries (findings 2026-12-08, "a printed disc part
edited", point 1; "three printed multi-body and single-body parts", point 1, three times;
2026-12-10, "a part copied and widened by equations", point 1, twice; "(later): a part's cuts
rebuilt", point 1; "(evening): a printed part widened", point 1; 2026-12-11, "a large assembly
opened read-only to read component positions", point 1; "a revolved two-body placeholder",
point 1; "a large assembly opened read-only to read the space", point 1; "one printed part
built and saved", point 1; "edge breaks on a printed bracket", point 1), build
`20261130-090728`, in a wider form than S109's case: a SOLIDWORKS this server had reached,
responding, its window titled, no dialog, left the running object table mid-session (an outside
`GetActiveObject` failed `MK_E_UNAVAILABLE`); the next call failed `NOT_CONNECTED` "Lost the
connection" or `INTERNAL` `0x800706B5` (S231), and only a restart of SOLIDWORKS brought it
back, unsaved work lost twice. It came on instances started by the user and by `launch`, with
one server process or two: on the first or second sketch call after a `sketch_start` (three
times), on a `doc_open` seconds after a launch, on a `body_list` after ten idle minutes, after
an idle wait for the user, about 90 s after a `doc_save`, within a minute after a `vba_run`
that walked a sketch's relations (twice, a suspect), and once at `asm_mate_add {flip:true}`
with an `InvalidCastException`. No subassembly move or rebuild came before most of them.
Proposed by the sessions: a probe of what makes a reached instance leave the table (an add-in,
the welcome pane, a sketch opened on a face, the relation walk); the hint naming this state and
the restart (S231).
Met again 2026-12-17 (findings 2026-12-17, "scenario test of S238", point 6), build
`20261217-164952`, with S238's held `CommandInProgress`: during a `face_list` over every face of
an assembly of 380 components, at 39 s, on an instance started by `sw_connect {launch:true}` with
no `-Embedding`, after seven edits of a copy; 2.0 GB private memory, 8 514 handles, 1.8 of 7.3 GB
free, no crash event, `uiBlocked` false, `dialog_list` not asked. The same call on a fresh SOLIDWORKS, with no edits before
it and after the same edits, kept the connection both times. The cause is not found; a probe has
to repeat the walk many times, with the flag held and not.
Met again 2026-12-15 (findings 2026-12-15, "a read-only check of a large assembly", points 1, 8
and 12), build `20261214-135811`, three times in one session: twice with another session's idle
server in `otherServerPids`, once with none, on a SOLIDWORKS this server had launched 10 min and
8 good calls before; responding, no dialog. `sw_connect` never brought it back, also after the
other server was ended; only a restart did.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 6. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Probed 2026-12-20 by the run, not reproduced (about 45 minutes of load). SOLIDWORKS 2023 SP3
started from its exe, no `-Embedding`, build `20261218-122110`'s server attached throughout. A
probe process (typed interop, its own STA thread) kept its own pointer and read every 20 s the
running object table (SOLIDWORKS' `!{clsid}` entry and its documents' file monikers), a fresh
`GetActiveObject` and the kept pointer (`GetProcessID`, `RevisionNumber`). Load, in order: a
client that attached and let go (`FinalReleaseComObject`); a client killed while it held
`CommandInProgress` true, watched past COM's rundown of its references (about 6 min); a client
killed in the middle of a walk; an assembly of 300 parts of 46 faces (13 800 faces) made and
walked face by face as `face_list` does (area, normal, box, surface, `GetPersistReference3`):
by the probe with S238's flag held, three times (86 to 91 s), by the server's own `face_list`
with a filter matching nothing six times (61 s each, flag held by the server), by the probe
without the flag over 100 to 110 components beside a server walk, two clients calling at once,
four times (125 to 152 s), and with the flag beside a server walk (227 s: the server's
"down to zero" release took the probe's count down mid-walk, S238's note); ten idle minutes,
then `body_list`; two walks with 3.6 GB held by other processes (SOLIDWORKS paged down to a
200 MB working set); `sketch_start` on a face, `sketch_add`, a discarding `sketch_finish`.
SOLIDWORKS' private memory rose from 0.2 to 1.7 GB, its handles stayed about 2 150, it
responded throughout; the entry stayed, `GetActiveObject` returned 0 and the kept pointer
answered after every step. What the records already say of the kept pointer: `SwSession`
keeps `_app` across calls and drops it only when, after a disconnect error, `_app` itself
fails a probe; "Lost the connection ... (it closed or crashed)" (met 2026-12-17 and
2026-12-19) is that case, and `0x800706B5`, not a disconnect error for `ComArgs.IsDisconnect`,
left `_app` kept and tried again on each call, failing every time (`sw_status` five times,
2026-12-11). So the server's own pointer was tried after the table lost it and never
answered: `RPC_S_UNKNOWN_IF` is SOLIDWORKS' side no longer knowing the interface, not a client
state, and no pointer kept or taken again (the table has none) can recover it. No server
change: nothing found for `sw_connect` to recover. Not tried: an add-in, the welcome pane, a
`vba_run` relation walk, `asm_mate_add {flip:true}`, sessions of hours.
Decided 2026-12-20 by the run, not the owner: S109 parked again, taken up when met with
something new to try (an add-in, the relation walk), and S231's wording is the way out (save
from SOLIDWORKS' window, restart it), because the probe found no cause and the records show
that the lost instance cannot be reached again from the server.
Met again 2026-12-28 (findings 2026-12-23, "files moved across folders", point 1, build `20261222-182557`; 2026-12-28, "a part opened read-only", points 1
and 3, build `20261225-081247`): once a SOLIDWORKS started by the user 27 minutes before, with a window, out of the table at the first call; once lost
after 30 minutes with no call, SOLIDWORKS responding, no dialog, and again within the hour on a fresh start, one read-only part open,
about 10 s after a `doc_open` that answered. New: a SOLIDWORKS started by `Start-Process` from the session's shell hung on its welcome
screen (over 3 min, 0.1 s of CPU in 45 s, no window title); started through `explorer.exe "<sldworks.exe>"` it was up in under 52 s.
Once each, so the cause is not proven.
A line 2026-12-28 (findings 2026-12-28, "a frame part and three sheet-metal parts", point 6), the same build: started through `explorer.exe`
after the day's second restart, the connection held for some 250 calls, a large assembly opened twice. A lead for the next probe: how
SOLIDWORKS was started.
Met again 2026-12-30 (findings 2026-12-30, "sheet-metal parts made and redrawn", point 1), build `20261225-081247`: about a minute after a save, a
forced rebuild and an `asm_interference` that all answered, every call gave `NOT_CONNECTED`, SOLIDWORKS' window alive; only ending the process and
starting it again helped.

### S149 - Calls that cost a long session: `feature_rename` one per call, `sw_status` and `doc_list` every document in full - OPEN 2026-11-27

Sorted out of the entry of 2026-11-25 ("a printed nozzle with a tilted slot"), point 5, the
paragraph its main agent added from the session's cost (50 min, 273 calls, 375k tokens for
three new parts, a mount edit and their mates), on build `20261124-174916`. (a) About 15
calls went on renaming sketches and features one per call: `feature_rename` has no batch
form. (b) `sw_status` and `doc_list` each returned 36 documents in full, the user's foreign
ones included, read several times for context beside an all-levels `asm_component_list` of
46 children: an estimated 60 to 80k tokens, where a filter (dirty only, owned only, one
assembly's documents) would have done. The server reported success throughout. The same
paragraph counts about 10 calls on equations set one per call as a missing batch:
`equation_set {equations}` takes one (S37, closed), and the entry before used it, so that
part is the session's, not the server's.

Proposed: (a) `feature_rename` taking a list of renames; (b) a filter on `doc_list` and a
short form of `sw_status`'s document list. Local. Not decided.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 6: (a) `feature_rename` takes `renames`, all or none; (b) `doc_list` takes a filter (owned, dirty) and `sw_status` lists the owned and dirty documents in full and counts the rest (`## Run 2026-11-27`).
Met again ((b), now as a timeout; findings 2026-12-03, "a check before an export", point 1;
"an envelope block placed and mated in a large assembly", point 4; "a STEP export of one
part", point 1; 2026-12-04, "a read-only check of SOLIDWORKS' state", point 1; "reading three
printed parts", point 2), build `20261130-090728`: with 80 to 90 documents open, nearly all the user's,
`sw_status` passed its 15 s limit in every one of those sessions, its own description saying
it never hangs: `TIMEOUT` with `attached:false`, or an answer carrying the same `TIMEOUT`
note, so it read as both; `recentOps` and `lateCompletions` listed earlier `sw_status` calls of
22 to 124 s, all succeeded. `doc_list` took 21 s and returned all 88 to check one document's
`dirty`. One session gave up on the server for the day. Proposed by the sessions, beside (b):
`sw_status` answers within its limit from what it can read (a lean form without the
documents' details), no stale `TIMEOUT` note on a call that answered, and `doc_list {doc}`
reading one document.
Met again 2026-12-10 to 12-12, eight times (findings 2026-12-10, "reads only on an open
assembly of some 75 documents", point 1; "a broken rebuild warning traced", point 6;
2026-12-11, "a large assembly opened read-only to read component positions", point 2;
2026-12-12, "one part placed and mated", point 1; "two cuts added", point 1; "two new printed
parts", point 2; "a vendor's STEP imported", point 2; "a split clamp bracket redrawn", point
4), build `20261130-090728`: (b) with 76 to 110 documents loaded `sw_status` ran past its 15 s
limit (twice in a row once), answering with a `TIMEOUT` note, and `doc_list` returned every
document in full (tens of KB) to find one. New: `asm_component_list {allLevels:true, limit:80}`
returned about 60 KB, most of it subassemblies' children not needed (a filter by name prefix or
by subassembly proposed); `doc_rebuild {force:true}` listed about 100 `leftDirtyForeign`
documents in full (about 5k characters) where a count would do.
Met again 2026-12-17 (findings 2026-12-17, "scenario test of S238", point 10), build
`20261217-164952`: (b) `sw_status` and `doc_list` about 60 000 characters each with about 184
documents loaded; since S238's fix both answer in 2.5 s, so the size is what is left.
Met again 2026-12-12 to 12-18, in nine entries (findings 2026-12-12, "a large assembly read for
clearances", point 7; "a two-part subassembly made", point 4; "a configuration of a profile
part", point 6; 2026-12-13, "a printed part's twelve features", point 3; 2026-12-16, "a
read-only check of a finished drum", point 2, a stale `TIMEOUT` note on a call that answered;
2026-12-17, "reads on a large assembly", point 1; "a printed bracket driven", point 4;
2026-12-18, "one status read", point 1; "a frame's revision", point 6), the last four on
`20261217-164952`: (b) 111 to 116 documents in full, 20 000 characters a call, to learn that
none or three were dirty; `doc_rebuild {force:true}` still lists about 100 `leftDirtyForeign` in
full.

(c) Sorted out of the entries of 2026-12-16 ("a sheet-metal console", point 11), 2026-12-17 ("a
printed bracket driven", point 4) and 2026-12-18 ("a frame's revision", point 6), builds
`20261214-135811` and `20261217-164952`: `asm_component_list` has no filter by name and no short
form, so 30 to 90 components with paths, rotations and boxes were read in full up to five times
in a job, to learn that all were constrained or to read one part's box; `asm_interference` gave
the same 27 known pairs in full two and three times. Proposed by the sessions: only components
not fully constrained, or by name; only dirty documents; pairs of one component with its
children. Local. Not decided.
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 23), builds
up to `20261218-122110`: no name filter or short form for `asm_component_list {allLevels}` (45
000 to 50 000 characters a call), `doc_list`, `doc_close`'s list of files closed (about 200
names), `asm_interference` with known pairs (136 of 178 rows one hidden component's); one
component's box took `edge_list` and 32 edges, where a box by child path would be one line.
(b) done 2026-12-20 in the run of 2026-11-27, group 6, split out as S276 (Waiting): `doc_list`
takes `filter` (owned, dirty), `sw_status` lists the server's and the unsaved documents and counts
the rest, and its own timeout answers with a note of what it skipped, not the `TIMEOUT` text. (c)
done the same day, split out as S277 (Waiting): `asm_component_list {name, unconstrained}`, and
`leftDirtyForeign` names five and counts all. (c)'s other proposals (`asm_interference` with known
pairs, `doc_close`'s list of files closed, a box by child path) not taken, left here. The item stays
Open for (a), in group 10.
(a) done 2026-12-24 in the run of 2026-11-27, group 10, split out as S321 (Waiting):
`feature_rename` takes `renames`, all or none. The item stays Open for (c)'s other proposals above.
Met again 2026-12-28 ((c); findings 2026-12-23, "a bought part's envelope redrawn", points 4 and 6, "imported parts given a second
configuration", points 2 and 3, build `20261222-182557`; 2026-12-28, "fixed components moved out", point 3, "a frame part and three sheet-metal
parts", point 7, "a top assembly of 13 components", point 2, "a bought part in a small assembly", point 2, build `20261225-081247`):
`asm_interference` on a large assembly 136 or 146 pairs in full, about 60 KB, where the question was whether the count and the volume had
changed; with several components named, 50 to 54 KB a call of `withOthers` not asked for, three times. One component named answers in a
few lines, with the rest as a count in `whole`, and was enough. `asm_component_list` of one subassembly: 45 to 94 rows of path, rotation
and box, 20 to 45 KB, to find one child's name. Proposed by the sessions: a summary of the interference (count, volume, pairs grouped by
top-level component), hidden bodies left out on request; a names-only list. Local. Not decided.

(d) Sorted out of the entry of 2026-12-28 ("a three-sheet drawing of a multibody part", point 5), build `20261225-081247`: `drw_info` gives every sheet
though one was asked about, some 6 KB a call on three sheets. Proposed: a sheet option. Local, small. Not decided.

(e) Sorted out of the entry of 2026-12-28 ("a turning drum", point 10), the same build: neither `doc_list` nor `sw_status` says which
documents have a window of their own and which are only loaded by an assembly (166 loaded, 1 with a window, read by `vba_run`,
`ModelDoc2.Visible`), and `doc_close` takes one document a call, so leaving only the main assembly open at a job's end is a call per
document. Proposed: a `window` field and filter in `doc_list`, `doc_close` taking a list. Local. Not decided.

(f) Sorted out of the same entry, point 8: `sw_status` listed 60 dirty documents, foreign ones, in full, some 18 KB, where only the busy
state was asked. S276 (closed) lists the unsaved ones in full by design; after a forced rebuild (S367) they are dozens. Proposed: the
user's unsaved ones as a count with the first names. Local, small. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, (d) in group 1, (c), (e) and (f) in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 ((c); findings 2026-12-29, "two large assemblies read for a baseline", point 6; "a hinged mechanism of six swinging parts", point
14; "mates re-made in an assembly with a turning part", points 5, 6; "two read-only checks of an assembly with swinging parts", point 8; "six swept
hoses in one part", point 6; "a shared bought part redrawn", point 4; "a bent bracket, a catch box", point 11; 2026-12-30, "thirteen bought parts
drawn", point 5; "a read-only check of an assembly of some 570", point 5; "some 130 shop drawings", point 14), build `20261225-081247`:
`asm_interference` with one component in most of the pairs returns all 75 in full, about 50 000 characters, and costs the whole assembly's detection
each time, 10 to 21 s, 13 calls for what one grouped by component would give. New: no way to leave out components, hidden bodies or pairs already
known (a scratch assembly of the parts that stay did it, the moving part alone named). `asm_component_list` 15 to 30 KB, about 40 000 tokens on the
largest, 39 s for one flag; wanted: a choice of fields, a depth limit.
Met again 2026-12-30 ((f); findings 2026-12-29, "a panel of bought valves", point 5; "six swept hoses in one part", point 7; 2026-12-30, "a read-only
check of an assembly of some 570", point 5), build `20261225-081247`: `sw_status`, and `doc_list` with `owned,dirty`, list every document of a large
assembly, 83 KB once, clean owned parts too.

(g) Sorted out of the entries of 2026-12-29 ("a hinged mechanism of six swinging parts", point 14; "a bent bracket, a catch box", point 11), build
`20261225-081247`: `asm_mate_add` and `asm_component_move` take one mate or move a call and repeat the components whole in each result, over about 40
mates in one job. Proposed: a list of mates and of moves in one call, a short row in the result. Local. Not decided.

(h) Sorted out of the entries of 2026-12-29 ("two read-only checks of an assembly with swinging parts", point 8; "a shared bought part redrawn", point
7) and 2026-12-30 ("sheet parts of a large assembly mended", point 4; "a read-only check of an assembly of some 570", point 5), build
`20261225-081247`: `asm_mate_list` has no filter by component, name or error, 25 KB to learn that no mate is in error or to read three. With `limit:1`
it still gives the whole's `inError`, the cheap check until then. Proposed: those filters. Local. Not decided.

(i) Sorted out of the entries of 2026-12-30 ("sheet-metal parts made and redrawn", point 7; "thirteen bought parts drawn", point 5; "a read-only check
of an assembly of some 570", point 5; "the same shop drawings checked", point 3), build `20261225-081247`: `model_review` lists each lightweight
component as an issue, some 200 lines; `asm_bom` returns its whole list, 63 to 80 KB, though a CSV path is given. Proposed: one line with a count; the
first rows with a path. Local, small. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, (i) in group 4. Decided 2026-12-30 in the plan, not the owner: the form its step
there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`). (g) and (h) offered as new
options, not picked: stay Open.

### S158 - A live test's preference check finds Double2 (STL deviation) changed by a test that sets no preference - OPEN 2026-11-27

Filed 2026-11-27 at the closing of the run of 2026-11-21, from its "Left for the end of the
run" line. S81's probe (2026-11-22, that run's group 3) saw once, in one variant (`doc_open`
then `doc_activate` of parts loaded only by an assembly), the live fixture's "System
preferences changed by this test: Double2: 0.000131 -> 1.085e-05"; cause not known. Seen
before by the run of 2026-11-13 (Integer230 and Double2 after a fresh start;
`closed_items.md`, *Not items*), decided then "an item if it is seen again": this is that
item. Proposed: a probe of which call or start sets it (Double2 is the STL export's
deviation). Local. Not decided.
Decided 2026-11-27 in the plan, not the owner: not in the run of 2026-11-27, because the
owner's scope for it is the items sorted 2026-11-27 and the extras offered, and this one
was not offered: the next plan.
Met again 2026-12-22 (findings 2026-12-22, "scenario test of group 8", point 22), build
`20261222-182557`: in an ordinary call, not a test: `model_export` to STEP, no STL option given,
warned "SOLIDWORKS system options changed during this call and are not back to the user's values:
Double 2 was 4.302048085334688E-05, now 4.391662965336484E-05".
Met again 2026-12-23 in S211's tests, and repeatable: the live test
`A_step_assembly_s_parts_are_the_server_s_when_imported_and_when_opened_again`, 3 of 3 first runs on a fresh SOLIDWORKS:
0.00013157894736842105 -> 1.2059409723568002E-05; it passes on the next run, the value already moved.
Met again 2026-12-23 in group 9's full live tests (build `20261223-223934`'s code): the same live test failed on Double2, the same two values, on each
first run on a fresh SOLIDWORKS (in its class in the morning, alone in the evening), and passed on the second run in one SOLIDWORKS process.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S159 - An equal chamfer's other leg: `dimension_set` on one does not warn, and the chamfer's edit path gives no legs line - OPEN 2026-11-27

Filed 2026-11-27 at the closing of the run of 2026-11-21, from its "Left for the end of the
run" line; outside S121's step (closed: the equal chamfer's legs named, and `equation_set`
on one leg alone warned of). `dimension_set` on one leg of an equal chamfer does not warn
that the other leg stays (S64 (i)'s case through another tool), and `feature_chamfer`'s edit
path gives no legs line. Proposed: `dimension_set` warns as `equation_set` does; the edit
path's result gives the legs as a new chamfer's does. Local, small. Not decided.
Decided 2026-11-27 in the plan, not the owner: not in the run of 2026-11-27, for the reason
S158 gives: the next plan.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S161 - `contours.regions` reads 0 for a closed contour crossed by a construction centreline, or one that runs past the face's edge - OPEN 2026-11-27

Sorted out of the entry of 2026-11-27 (the scenario test of build `20261127-085502`), point
9; S64 (l) again, in two shapes S120's rule (closed 2026-11-22: a model edge that is an
inner loop of the face no longer disqualifies the region, and the regions follow a later
`sketch_add`) does not cover. (a) A closed polyline with a construction centreline drawn
across it, on a plane with no model geometry: `closedContours` 1, `regions` 0 at `sketch_add`
and at `sketch_finish`, met twice (a six-sided outline and a trapezoid); the extrudes from
them exact (1 617 000 and 55 964.845). (b) Two closed four-sided profiles on a planar face
that run past the face's outer edge: `closedContours` 2, `regions` 0; the boss from them
exact (+7 183.229). The same sketches read the same on build `20261117-012659`: not a
regression. The count only is wrong; the features were right. Reported `ok`.

Proposed: a probe of what SOLIDWORKS gives for these sketches' regions (a construction
segment across the contour, a face edge the contour crosses); then the regions counted from
the closed contours where those make them 0, as S64 (l) proposed. Local. Not decided.
Decided 2026-11-27 by the run, not the owner: left out of the run, by the run's rule "a new
point needing the owner (a choice, a new option, a large change), a new Open item, not in
this run", because it needs a probe first and is in no file of group 1's: for the next plan.
Met again 2026-12-11 (findings 2026-12-11, "a symmetric printed part of two side walls", points
3 and 9), build `20261130-090728`: a `slot` drawn with its lower end past the face's edge gave
`regions: 0` for two closed contours; read with `sketch_info`'s arcs (no mid point, S226) the
slot looked wrong and was redrawn, which point 9 found was not needed.
Met again 2026-12-18 (findings 2026-12-18, "a frame's revision", point 12), build
`20261217-164952`: `sketch_finish` gave `regions: 0` beside three closed contours for a sketch
whose cut rebuilt right.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S162 - A large `sketch_add`'s result repeats each entity's check and merge line: 12.7k characters for 100 lines - OPEN 2026-11-27

Sorted out of the entry of 2026-11-27 (the scenario test of build `20261127-085502`), point
10: a wasteful pattern, small. The 100-line `sketch_add` of S101's proof returned 12.7k
characters, about 127 a line: each entity repeats `"checks":["1 line created"]` and its merge
line. Nothing in it was wrong.

Proposed by the session: for a large call, a summary (entities drawn, merges, warnings, the
contour) with per-entity rows only where something differs. A change to the result's shape,
the owner's choice. Local. Not decided.
Decided 2026-11-27 by the run, not the owner: left out of the run, by the run's rule "a new
point needing the owner (a choice, a new option, a large change), a new Open item, not in
this run", because the result's shape is the owner's choice: for the next plan.

### S168 - `feature_rename`'s result marks equation-driven dimensions `driven: true` with no `equation`, reported `ok` - OPEN 2026-11-29

Sorted out of the entry of 2026-11-29 (the scenario test of build `20261129-201751`), point
10; S95 again (closed 2026-11-22 for `dimension_list`), in another tool. A Hole Wizard
placement sketch whose two dimensions are driven by equations (`"HolePitchX" / 2`): renaming
the sketch, and then the hole, listed both as
`{"name":"D1@<sketch>","value":45,"driven":true}` with no `equation`, where `dimension_list`
of the same sketch gives them with `equation` and no `driven`. A caller reading the rename
result would take them for reference dimensions. Reported `ok` while wrong.

Proposed by the session: the rename result reads the dimensions as `dimension_list` does
(S95's fix). Local. Not decided.
Decided 2026-11-29 by the run, not the owner: filed Open, out of the run of 2026-11-27,
because the plan takes into a later group only new points in the group's own files, and
`feature_rename`'s result is not in group 2's (S149 (a) in group 6 touches its input only):
for the next plan.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S175 - Equations rebound by name to a remade pattern do not drive it, and `equation_set` reports `ok` - OPEN 2026-11-30

Sorted out of the entry of 2026-11-30 (the scenario test of build `20261130-090728`), point
12; bears on S54 (closed 2026-11-14: "a feature given that name later takes them over"). A part
whose linear pattern's two spacings are driven by globals (`"D3@<pattern>" = "PitchX"`,
`"D4@<pattern>" = "PitchZ"`, the seed's placement sketch by `"PitchX" / 2` and `"PitchZ" / 2`):
the pattern deleted (`feature_delete`, equations kept, "'Equations' now has rebuild error 51")
and made again by `feature_pattern_linear` under the same name, which warned "2 equation(s) ...
now bind by name to '<pattern>'", the volume equal to the original. Then ten globals in one
`equation_set` (the pitches 90/50 to 110/60): `ok`, the volume equal to the reference, only
"The rebuild reported problems"; `doc_rebuild`, plain and forced, gave error 51 on the
Equations folder each time; `dimension_list` showed the spacings at 90 and 50 with the
equations attached, and `face_list` put the holes at x 55 and -35, z 30 and -20 (the seed moved,
the instances did not follow) where ±55, ±30 were meant. Hole positions do not change the
volume, so no volume check could see it, and `equation_set` verified the globals it wrote, not
the dimensions that depend on them. Reported `ok` while wrong. Whether it was an early stage of
S92's state, met about 25 calls later in the same session (point 13), is not known: every other
equation still drove its dimension then.

Proposed by the session: after a pick-up the server reads each picked-up dimension against its
equation and warns where they differ (or where error 51 stays on the Equations folder), and
`equation_set` checks every equation-driven dimension, not only the rows it wrote. Local. Not
decided.
Decided 2026-11-30 by the run, not the owner: left out of the run, by the run's rule "a new
point needing the owner (a choice, a new option, a large change), a new Open item, not in this
run", because it is a larger change (a check across every equation-driven dimension): for the
next plan.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S179 - Rebuild faults told late or vaguely: error 51, a lost reference by its name, for sketch fillets that no longer fit - OPEN 2026-12-05

Sorted out of the entries of 2026-11-27 ("a tilted plate given an arc slot", points 1 and 2),
build `20261127-085502`, and 2026-12-03 ("a sloped printed cover part", point 2; "an existing hand-made
part edited", point 2), build `20261130-090728`. (a) and (c) moved to S303, (b) and (d) to S302.

Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 8, in two steps, (b) with (d) and (a) with (c). Decided 2026-12-05 in the plan, not the owner: (a) and (c) as `model_review`'s warning and the driven sketch's contour read, (b) `featureErrors` on every call whose rebuild reports problems, (d) warnings apart and the component's path, because these are the sessions' proposals and the smallest reads that tell it (`## Run 2026-11-27`).

(e) Sorted out of the entry of 2026-12-08 ("a printed stand redesigned", point 2), the same
build: a second set of globals failed a sketch with error 51 (`swSketchErrorExtRefFail`, a lost
external reference) where the cause was two R3 sketch fillets that no longer fitted (a slot's
top edge 4.4 wide against the 5.4 the rounds need); the sketch's one outside reference was
replaced first, to no change, before the slot was widened. The code's name sent the first fix
the wrong way (S198 bears on error 51 named for something else). Proposed by the session: on
error 51 after an `equation_set`, the result names the sketch's fillets whose radius the new
geometry does not allow, or says that 51 can come from a fillet that does not fit. Local. Not
decided.

(f) moved to S303.
Met again 2026-12-30 ((e); findings 2026-12-29, "a hinged mechanism of six swinging parts", point 9), build `20261225-081247`: `equation_set` that
left a chamfer unable to rebuild kept the value and named error 51 "ExtRefFail"; the cause was two chamfers wider than the wall, not a lost reference.

### S185 - External references: none listed with their status, none locked, and deletes blind to references from outside - OPEN 2026-12-05

Sorted out of the entries of 2026-12-03 ("an assembly with in-context virtual parts
re-mated", point 2; "two printed parts edited (Hole Wizard", point 2; "an assembly's lost mate
remade", points 1 and 3), build `20261130-090728`; bears on S154. (a) and (c) moved to S310.
(b) moved to S334.
(d) A mirror deleted and remade in a part broke a mate an open assembly held on a face of the
old instance (error 51, mate not satisfied at the parent's forced rebuild); neither result said
the deleted feature's faces might be referenced from outside. A later remake of the same kind
re-resolved with no error.

Proposed by the sessions: a lock and unlock of a part's external references; a delete in a part
an open assembly mates names those mates. Local. Not decided.
Decided 2026-12-05 by the owner: (a) and (c) taken into the run of 2026-11-27, group 8, (b) a probe there; (d) left out (`## Run 2026-11-27`). Decided 2026-12-05 in the plan, not the owner: the lock as `asm_component_set {lockExternalRefs}`, because external references are a part's context in an assembly and that tool already sets a component's state.
(a) and (c) done in the run of 2026-11-27, group 9, split out as S310 (Waiting).
(b) done in the run of 2026-11-27, group 11, split out as S334 (Waiting). Open for (d) alone, which the owner left out of the run.

### S188 - A call that outlives its caller: a cancelled launch still started SOLIDWORKS, an import past its limit stopped on a dialog and completed with no document listed - OPEN 2026-12-05

Sorted out of the entries of 2026-12-01 ("a vendor STEP assembly imported, one nested part
swapped", point 2) and 2026-12-03 ("an envelope block placed and mated in a large assembly",
point 1), build `20261130-090728`. (a) `sw_connect {launch:true}` was rejected by the user mid-call; the
next `sw_status` showed SOLIDWORKS started that second and `recentOps` "completed (after the
caller gave up)", `succeeded: true`. (b) `doc_open` of a 4.3 MB AP242 STEP written by another
CAD system went to the background after 120 s and failed `DIALOG_BLOCKING` on "The file being
read in is not a STEP AP203 or AP214 file. Do you want to continue ?" [Yes, No]; `dialog_respond
{handle, button:"Yes"}` a moment later `ENTITY_NOT_FOUND`, only "Progress..." left, the import
going on. `sw_status` then read `doc_open` completed after the caller gave up, 308 s,
`succeeded: true`, while `doc_list` showed no imported document and a 7.5 MB `.err` file was
left beside the STEP. The owner cancelled the import and deleted the file.

Proposed by the sessions: a line in `sw_connect`'s description, or a check that the caller is
still there before SOLIDWORKS is started; the AP242 question answered by the server or named
before the import starts; a late-completed import's document listed, or its absence said.
Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 6, in two steps. Decided 2026-12-05 in the plan, not the owner: (a) `sw_connect` starts nothing once its caller is gone; (b) the AP242 question answered Yes by `doc_open`'s own dialog rule and a late completion naming its document, because the call asked for that import and the question has one answer that continues it (`## Run 2026-11-27`).
(a) done 2026-12-20 in the run of 2026-11-27, group 6, split out as S280 (Waiting): a call whose
caller cancelled while it waited for SOLIDWORKS' machine-wide lock never runs, and `sw_connect`
starts no SOLIDWORKS for a caller that cancelled. Not covered: a cancel after the start, while
`sw_connect` waits up to 180 s for SOLIDWORKS' startup, leaves it running and `recentOps` reading
"completed (after the caller gave up)"; the entry's "started that second" may be that case.
Whether the server ends a SOLIDWORKS it started for a caller gone during its startup, or names it
in `recentOps`, is the owner's choice, not taken by the run. The item stays Open for (b), on its
step.
(b) done 2026-12-20 in the run of 2026-11-27, group 6, split out as S281 (Waiting): `doc_open` of
a STEP answers the reader's AP242 question Yes, and a `doc_open` its caller gave up on names in
`recentOps` the document it opened, or says none is open from it. The item stays Open for the
owner's point above, a cancel during `sw_connect`'s wait for SOLIDWORKS' startup.

### S192 - Appearances: none cleared, listed or applied from the library; `material_set` of the material a part has changes nothing - OPEN 2026-12-05

Sorted out of the entries of 2026-12-02 ("a vendor STEP assembly imported, one part cut",
point 8; "STEP-imported parts made to show their material's appearance", points 1 to 4) and
2026-12-03 ("a material's appearance lost with a STEP's colours", points 1, 2 and 4), build
`20261130-090728`. (a) After `material_set` on parts imported from STEP their colours stayed the STEP's
(render materials on the part, its imported features and bodies override the material's);
`appearance_set` only sets a colour. (b) Done by `vba_run` on 17 parts: one `color.p2m` on each
part and one on each imported feature, the legacy `MaterialPropertyValues` flag on every body;
cleared by `ModelDocExtension.RemoveMaterialProperty(2, Empty)`, `Body2.RemoveMaterialProperty(2,
Empty)` and `Feature.RemoveMaterialProperty2(2, Empty)`. Traps, 4 macros: `Body2.RemoveMaterialProperty2`
does not exist, `HasMaterialPropertyValues` read False while `GetRenderMaterialsCount2` still
read 1, `DeleteDisplayStateSpecificRenderMaterial` returned False. (c) The parts then all showed
one grey, not their materials' appearances: count 0 was no check, the part-level material
removed likely the material's own. (d) On such a part `material_set {name:"AISI 304"}`, the
material it had, read back the name and density and left the default colour, reported `ok`;
workaround `SetMaterialPropertyName2("Default","","")` then the material, count 1 (`polished
steel.p2m`). (e) No tool lists render materials: read by `GetRenderMaterials2` and, per
component, `GetMaterialPropertyValues2`. (f) A library appearance applied by `vba_run`
(`CreateRenderMaterial`, `AddEntity`, `AddDisplayStateSpecificRenderMaterial`): a part-level one
replaced the material's, body and face ones stacked over it; the save flag stayed clear, so
`SetSaveFlag` before `Save3`.

Proposed by the sessions: `appearance_set {clear:true}` on a part (part, bodies, features,
faces, every display state) or an assembly's component overrides, its result the render-material
count before and after; `appearance_set {appearance:"<p2m name or path>"}` beside `colorRgb`;
`appearance_list {doc}`; `material_set` reporting the render material it leaves, and
re-applying the same material when none is left or saying it changed nothing. Local, new
options. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 8, in two steps: (a) and (d) `appearance_set {clear}` and `material_set` applying the same material again; (e) and (f) a new tool `appearance_list` and `appearance_set {appearance}` (`## Run 2026-11-27`).

(g) Sorted out of the entry of 2026-12-12 ("a vendor's STEP imported", points 5 and 6), build
`20261130-090728`: no image on a face (a decal, or a texture appearance sized and placed);
`appearance_set` takes a colour and transparency only. By `vba_run` a decal could not be made
(`CreateDecal`'s object, late-bound, offers only its mask members, and the macro has no type
library to cast it to `RenderMaterial`); a texture render material could
(`CreateRenderMaterial` of `texture.p2m`, `TextureFilename`, `Width` and `Height` in metres,
`AddEntity(face)`), and `DeleteRenderMaterial` returned True and deleted nothing until
`RemoveAllEntities` ran first. A later script that picked a render material by index removed
the part's colour and wrapped the image round every face, caught only by the owner's view:
after `appearance_set` the colours are render materials too, which (e)'s list would show.
Proposed by the session: `appearance_set {textureFile, widthMm, heightMm}`, or a `decal` tool
in the server, where the cast is available. Local. Not decided.
Met again 2026-12-15 and 12-16 (findings 2026-12-15, "a welded tube frame", point 14; "a second
read-only check", points 2 and 17; 2026-12-16, "library finishes", points 1 and 4; "a probe of
sketch text", point 3; "a sheet-metal console", point 8), build `20261214-135811`: (e) colours
checked from screenshots, or from the `previous` field of an `appearance_set` that dirties the
part; `appearance_set` refuses an assembly's component, takes one target a call (42 calls for 38
bodies) and keeps a material's transparency (0.65) unless told. (f) the colour of a p2m set on
the appearance was not kept; the part's `MaterialPropertyValues` set after it recolours it and
keeps the finish, and `appearance_set` on a part that has a p2m does the same, worth saying in
its description; on a body `MaterialPropertyValues2` replaces the p2m. (g) a decal wanted again.
(a) and (d) done in the run of 2026-11-27, group 11, split out as S335 (Waiting): `appearance_set {clear:true}`, and `material_set` putting the material's
appearance back.
(e) and (f) done there too, split out as S340 (Waiting): `appearance_list`, and `appearance_set` with `appearance` and `targets`, an assembly's
components included. Left here: (g).

### S224 - `asm_replace` takes no placement: a replacing part whose origin or axes differ costs three calls an instance - OPEN 2026-12-12

Sorted out of the entries of 2026-12-08 ("two printed parts from a written plan", point 3; "a
printed stand redesigned", point 3; "a vendor part replaced a placeholder", point 2), build
`20261130-090728`. `asm_replace` keeps the old component's transform (by design); a new part
whose origin sits 3 or 8 mm off the old one's, or whose frame differs by a rotation, took
`asm_component_set {fixed:false}`, `asm_component_move {absolute}`, `asm_component_set
{fixed:true}` after each replace, met four times. The move's `rotatedDeg` reported the angle
relative to the old orientation (180 for an absolute -90 about Y over a Z 180), right but read
as if the input were ignored.

Proposed by the sessions: `originMm` and `rotation` on `asm_replace`, as `asm_insert` has.
Local. Not decided.

(b) Sorted out of the entries of 2026-12-15 ("a read-only check of a large assembly", point 11)
and 2026-12-16 ("library finishes", point 9; "a sheet-metal console", point 18), build
`20261214-135811`: `asm_component_move` refuses a fixed component, so each takes three calls
(float, move, fix), 21 for 7 components. Proposed: a `keepFixed` option. Local. Not decided.
Decided 2026-12-18 by the owner: not in the run of 2026-11-27, an option offered for it and not
taken; stays Open.
Met again 2026-12-28 ((b); findings 2026-12-28, "a top assembly of 13 components", point 8), build `20261225-081247`: a fixed component moved by float, move,
fix, three calls, held.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 4. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S232 - `constrained` reads "under" for a component held by distance mates - OPEN 2026-12-12, parked: probed, not reproduced; taken up when met again

Sorted out of the entries of 2026-12-10 ("(later): a part's cuts rebuilt", point 2, part;
"(later still): the assembly finished", point 2), build `20261130-090728`. A component mated
Top coincident, Right distance and Front distance read `constrained: "under"` in
`asm_mate_add`'s and `asm_component_move`'s results, where `model_review` reported nothing
floating and the same component with Front coincident read `fully`. The flag may count a
distance mate's flip as a freedom.

Proposed: a probe of what the flag reads for a distance mate; then the flag right, or the
result saying why. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

Probed 2026-12-22, 2023 SP3, not reproduced: a distance mate's flip is not counted, and the
reading was not stale. The planned test (Top coincident, Right and Front distance) reads
`fully` in `asm_mate_add`'s result, so it does not fail on the current code.
- 11 arrangements of a cube, to the assembly's planes and to a fixed component: one, two and
  three distances, three coincidents, `flip` left out, true and false, aligned, `a` and `b`
  swapped, turned 180° about X, a limit distance last. `GetConstrainedStatus` read 3 (fully)
  after the third mate, after `EditRebuild3`, after a forced rebuild, after the save, and
  reopened before and after a rebuild; the tree had no "(-)" and `GetRemainingDOFs` listed no
  freedom. A limit distance reads `fully` too, as a limit angle does (S62 (c)).
- What the entries' sessions had done before it: a coincident deleted and a distance made in
  its place, the component moved to the other side first, `asm_component_move` once held,
  `asm_replace` before, the part changed in its own document, the distance changed, a
  subassembly rigid and flexible, a mate in one configuration only, a mate replaced right
  after a reopen: `fully` each time.
- The same sequence on build `20261130-090728`, which the entries ran, aligned and
  anti-aligned: `fully`, so no later commit fixed it.
- `under` was read with three mates in one case, and rightly: mated to a component that
  itself floats. It read `fully` as soon as that one was held.
Not tried: the entries' own parts, and an instance about to lose its COM connection, as one
of the two entries' was. No code changed. When met again: `asm_mate_list` of the component
and of what it is mated to, and `asm_component_list` before and after `doc_rebuild
{force:true}`, tell whether a mate, a floating neighbour or a stale reading is behind it.
Decided 2026-12-22 by the run, not the owner: parked until met again, not closed, because two
sessions read it and their own parts were not tried; the same as S234 and S109.

### S234 - `feature_fillet` with `propagate:false` rounds a longer edge than the one picked - OPEN 2026-12-12, parked: probed, not reproduced; taken up when met again

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-11 ("edge breaks on
a printed bracket", point 2), build `20261130-090728`. A concave round made as an extruded boss
whose arc was tangent to a face exactly on that face's outer edge (radius = the wall's
thickness) checked exactly (+53.650). `feature_fillet` R1 on that outer edge then failed three
ways (`FEATURE_FAILED` "the API returned nothing" with the radius hint; once the tangent-joint
hint), and `feature_fillet {edges:[{at}], propagate:false}` on the collinear stretch alone came
back `ok` with -5.262 mm³ for a 5 mm R1 (about -1.07 expected): one R1 face over the whole 30
mm edge, its axis 0.084 off the flat top's tangent, `faceCountDelta: 1`. Caught only by the
hand figure. Workaround: the boss's radius one round smaller, so its tangent line meets the
R1's; then the R1 took the whole edge at once.

Proposed by the session: `feature_fillet {propagate:false}` says when SOLIDWORKS took a longer
edge than the one picked (the new face's extent against the edge's); `feature_extrude` or
`model_check` warns of a new face tangent to another along that face's boundary edge (a
zero-width strip a fillet cannot roll on). Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

Probed 2026-12-20 on 2023 SP3, build `20261220-121503`, three builds of the case as described,
each a concave cove boss R (= the plate's thickness) whose arc meets the plate's flat top
exactly on its outer edge, the cove/front edge collinear with a plain 5 mm stretch: (1) a plate
3 thick under a wall, cove R3 over 25 of its 30 mm; (2) the same 2 thick, cove R2; (3) a plate 35
long, wall and cove R3 in one profile over 30 mm, the plain stretch beyond the wall. In each, R1
with `propagate:false` on the 5 mm stretch alone came back -1.073 mm³, exactly (1 - π/4)·5: the
stretch picked and no more. The cove stretch alone rounded too (-4.157 over 25 mm, -4.858 over
30), where the finding's failed with the tangent-joint hint. Not reproduced: the finding's
part differs in a way its description does not give; no fix made. The step's warning (the new
face's extent along the edge against the edge picked) has no case that fails to test it on.
Decided 2026-12-20 by the run, not the owner: parked until met again, not closed, because the
finding's part rounded wrong and a session that meets it again can keep the part for a test;
the run's rule that a test not failing closes its point would drop a fault seen once, as S109
was parked for the same reason.

### S235 - No tool reads what the user has selected in SOLIDWORKS - OPEN 2026-12-12

Sorted out of the entry of 2026-12-11 ("a symmetric printed part", point 13), build
`20261130-090728`. The user asked "can you see the edges I picked?"; `vba_run` read them
(`SelectionManager.GetSelectedObjectType3`, `GetCurveParams2`, start and end in metres, the
locale's decimal comma in `Format`), a first try failing on an escaped `&`.

Proposed by the session: a `selection_list` tool giving each selected entity's type, id, pick
point and component. Local, a new tool. Not decided.
Decided 2026-12-18 by the owner: not in the run of 2026-11-27, an option offered for it and not
taken; stays Open.

### S245 - `view_screenshot` does not say how the view is turned, and has no zoom to a component, free angle or named view - OPEN 2026-12-18

Sorted out of the entries of 2026-12-13 (5), point 1 (build `20261130-090728`), 2026-12-15 ("a
welded tube frame", point 15), 2026-12-16 ("library finishes", point 4; "a sheet-metal console",
point 12) (build `20261214-135811`) and 2026-12-17 ("a printed bracket driven", point 5) (build
`20261217-164952`). `view:"current"` returns the picture with no orientation, so which model
axis runs up the screen was guessed wrong twice before a `vba_run` read it; details were cropped
from a whole-model picture or zoomed by `vba_run` (`ViewZoomToSelection`); no tool saves, lists
or shows a named view.

Proposed: the screen's up and right as model vectors in the result; a `zoomTo` a component or a
box. Local, new options. Not decided.
Decided 2026-12-18 by the owner: not in the run of 2026-11-27, an option offered for it and not
taken; stays Open.
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 25), builds
up to `20261218-122110`: no zoom to a component, no view direction, no list of components to
hide for one picture (about 35 calls for four pictures). Zoom to fit right after `asm_insert`
into a new assembly was cropped, `ok`, until a `doc_rebuild`; a section on an assembly of 122
components left a modal dialog, seen only when the next call failed `DIALOG_BLOCKING`.
Workaround: the assembly put into a new unsaved one, hidden and turned there.

### S246 - A sketch dimension's side cannot be given: from the origin it lands on the positive side, and a negative value is refused - OPEN 2026-12-18

Sorted out of the entries of 2026-12-15 ("a welded tube frame", point 7) and 2026-12-16 ("a
sheet-metal console", point 18), build `20261214-135811`. A square drawn on the + side and
dimensioned 20 from the origin landed at +20 where -20 was meant; drawn far off on the side
wanted, then dimensioned, it held. `dimension_set` refuses a negative value, so an edge cannot
cross the origin.

Proposed: a signed value, or a side option. Local, a new option. Not decided.
Decided 2026-12-18 in the plan, not the owner: not in the run of 2026-11-27, because it is a new
option and was not offered; the next plan.

### S256 - `dimension_set` of three dimensions of one sketch hung SOLIDWORKS - OPEN 2026-12-18, parked: probed, not reproduced; taken up when met again

Sorted out of the entry of 2026-12-15 ("a read-only check of a large assembly", point 9), build
`20261214-135811`. Width, height and offset of one rectangle in one call: `TIMEOUT` at 120 s,
SOLIDWORKS not responding with an idle CPU for about 3 minutes, `dialog_list` empty; killed. The
same values one a call took about 2 s each, and the same call had held on three sibling parts.
Met once.

Proposed: a probe: the batch on a rectangle driven from the origin, values that pass through a
state with no solution, repeated; not reproduced: parked. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

Probed 2026-12-23, 2023 SP3, not reproduced: 271 batches of width, height and offset on the
current code, in 22 arrangements, none past 2.4 s.
- What a batch does: `SetSystemValue3` per value, then one `EditRebuild3`; in the server's open
  sketch the values alone, which solve one by one. No code of the batch waits on a dialog.
- The offset from the origin to the near side, to the far side (a width grown past it crosses the
  origin) and as the slant distance to a corner, which has no solution while the height is
  larger; six orders of the three values, sizes 0.01 to 900 mm, up to 20 random batches a case. A
  length of 0 or below is refused before anything changes.
- A sketch on a plane, on a face and open; equations on the depth and the offset; a fillet; three
  configurations at once; a sheet-metal base with an edge flange; a cover made in context of the
  part. The part in its own window with an assembly of 200 copies open, and set from that assembly,
  with the part in a window and in none; minimized; `asm_interference`, `dimension_list` and
  `view_screenshot` before each batch; a second session listing the documents meanwhile, with a
  third server process attached.
- 238 `ok`, 4 refused for the 0 or negative length, 29 refused after the rebuild or the solve for
  values with no solution or a broken feature. SOLIDWORKS answered after each.
- The finding's commit (`3f7a705`): 41 batches held, up to 9.1 s. One more, set from an assembly of
  200 copies, was stopped at the probe's limit of 18 s: SOLIDWORKS used a full core, its window
  answered and no dialog was up, so not the finding's idle hang. The first batch took 4.1 s with
  20 copies and 9.1 s with 60, so probably slow, not hung; the current code takes 1.9 s with 200.
Seen on the way, not this item: in an open sketch a batch refused for `no_solution` can end in
"Restore incomplete" (the width kept another value, 8 of 13 refusals there; the message says so);
and a closed sketch with no solution for the values can come back `ok` with only the rebuild
warning 51.
Not tried: the finding's own parts, and a SOLIDWORKS that has already lost its COM connection, as
that session's had more than once (points 1, 8 and 12 of the entry). No code changed. When met
again, before the kill: every window of SOLIDWORKS (hidden too), the foreground window, the main
thread's wait reason and `sw_status`'s `otherServerPids`.
Decided 2026-12-23 by the run, not the owner: parked until met again, not closed, because it was
met once and the finding's own parts were not tried; the same as S232 and S234.

### S258 - No tool renders, or lists, adds or sets a light - OPEN 2026-12-18

Sorted out of the entries of 2026-12-16 ("a probe of sketch text", point 3; "a sheet-metal
console", point 7; "a vinyl lettering part", points 4 to 6 and 8), build `20261214-135811`. By
`vba_run`: `GetRayTraceRenderer(1)`, `RayTraceRendererOptions`, `RenderToFile`,
`CloseRayTraceRender`, 166 to 342 s a picture on 243 components; an orthographic view raises a
dialog and renders another framing, so `AddPerspective` first. Lights: `AddLightSource` type 2
took once, a second returned False; `LightSourcePropertyValues(i)` reads and writes an array;
the `InRender` calls take an index, not a name; a light's PhotoView power has no API; a spot
added changed nothing visible, the scene's own directional lights did.

Proposed: a `view_render` tool (`docs/DESIGN.md` names one) and a light tool. Local, two new
tools. Not decided.
Decided 2026-12-18 by the owner: not in the run of 2026-11-27, an option offered for it and not
taken; stays Open.
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 25), builds
up to `20261218-122110`: no way to dim a scene light, so an assembly lit for a render gives a
washed-out shot.

### S295 - Suppressing a STEP import's whole subassembly may open SOLIDWORKS' modal "Save Modified Documents" - OPEN 2026-12-22

Met once in S294's probe, 2023 SP3, by the raw `SetSuppression2` call on an import never saved, its parts in memory only: the
dialog blocked SOLIDWORKS until it was restarted. Whether `asm_component_set {suppressed:true}` meets it too is not known.
Proposed: a live probe through the tool; then the dialog answered without saving, or the suppress refused with the way (save
the import first). Local. Not decided. Left by the run of 2026-11-27, group 8.
Met again 2026-12-30 (findings 2026-12-29, "a shared bought part redrawn", point 3), build `20261225-081247`: suppressing a component whose children
waited for a rebuild opened the modal "Save Modified Documents", which blocked every later call until it was cancelled. So it comes in a working
assembly too, not a STEP import's only; the entry does not name the call.

### S296 - `doc_open` of an AP242 STEP hangs again in a long unattended run, S285's fix not reaching it - OPEN 2026-12-22

Met twice after S285's fix, in the full live test runs of 2026-12-21 (group 7's third round) and 2026-12-22 (group 8's),
2023 SP3: `ExportLiveTests.A_step_ap242_file_imports_with_the_reader_s_schema_question_answered_yes` did not
end (in the second `doc_open` still running after 521 s), and the 19 tests after it were refused as busy. Alone on a fresh SOLIDWORKS the
import works. In one rerun it worked with no "front" among `dialogsHandled`, which failed the test's last check only.
The runs were started detached, so the likely cause, not probed, is that Windows gives such a process no right to bring
SOLIDWORKS to the front, which is what S285's fix does; a server of a headless session would be in the same place.
Proposed: a probe from a detached process, the foreground read before and after; then another way to answer the reader, or the call
ended early with the reason. The test's check for "front" to allow an import that needed none. Local. Not decided. Left by the
run of 2026-11-27, group 8.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S308 - `doc_open {configuration}` just after closing the same file ended SOLIDWORKS once - OPEN 2026-12-23

Split out of S250, where it was told: met once 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 18), builds up to
`20261218-122110`: `doc_open` of a file in another configuration, right after `doc_close` of the same file, gave `NOT_CONNECTED` after 14.6 s,
SOLIDWORKS gone; after a restart the same call took 16 s. A crash loses the unsaved work of every open document. S250 takes away the reason for
that close and reopen on a read-only document (`config_activate` runs there now). A lead: S304's cause, COM objects of the closed document
still held and released later. Proposed: a probe of close and reopen in another configuration, objects held and released before it. Local. Not decided.
Decided 2026-12-23 by the run, not the owner: not taken into the run of 2026-11-27, because it was met once and S250 removes its usual way in: the next plan.

### S311 - `dimension_set` with values a sketch has no solution for: `ok` with only a rebuild warning on a closed sketch, "Restore incomplete" on an open one - OPEN 2026-12-23

Split out of S256's probe (2026-12-23, 2023 SP3, code of `da76b8f`), its record there. (a) Width, height and slant offset of a rectangle set in
one call to values with no solution: on a closed sketch the call can come back `ok` with only the rebuild warning 51, the values not
those of a solved sketch. (b) In an open sketch such a batch is refused `no_solution`, and in 8 of 13 refusals the restore did not bring all
back (the width kept another value); the message says "Restore incomplete". Proposed: (a) the sketch's own status read after the
rebuild (over-defined, no solution) and the call refused and put back, as in an open sketch; (b) the values put back in another order, or
by an undo, and read back. Local. Not decided.
Decided 2026-12-23 by the run, not the owner: not taken into the run of 2026-11-27, because it needs its own diagnosis and both cases are told, if
weakly: the next plan.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S318 - `asm_insert` into an unsaved assembly titled as the part's own file name fails and leaves the part open - OPEN 2026-12-24

Found by S218's step, on 2023 SP3. An assembly made by `doc_new` and not saved, its title the file name of the part without the extension:
`asm_insert` of that part is refused, "VERIFY_FAILED: Could not bring '<title>' back to the front", and the part's document stays open. Met
once, not probed further. No result `ok` while wrong. Local. Not decided.
Decided 2026-12-24 by the run, not the owner: filed Open, out of the run of 2026-11-27, for the next plan, because it is a rare name clash with a
way round (another title, or a save first).
Test to start from: that insert (fails now: `VERIFY_FAILED`, the part left open).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S350 - The edge flange's result does not say which face its length is measured to, nor that a square end dips on a sloped edge - OPEN 2026-12-24

Left by the run of 2026-11-27 from S151 (d) (closed for its descriptions): a flange of 25 asked
for can give 23.8 of wall over the sheet, as the length is measured to a virtual sharp, and the
result does not name that reference; a square-ended flange on a sloped edge dips by the sheet's
thickness times the slope into the face it stands on, unsaid. Both would be a line in
`sheetmetal_edge_flange`'s result, which costs no description. Local, small. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S351 - `config_table` refuses 0 for a mate's dimension, and `equation_set` drives a mate to 0 with no word where the side can't be read - OPEN 2026-12-24

Left by the run of 2026-11-27 from S324 (closed): `asm_mate_add` and `dimension_set` take 0 for a
mate's distance or angle since then, and warn where two points or edges leave the side unread.
`config_table` still refuses 0 for the same dimension, and `equation_set` drives a mate to 0 with
no such warning. Read in the code, not run. Local, small. Not decided.
Test to start from: an assembly's distance mate at 10, a `config_table` row giving it 0
(expected to fail now: refused); an equation giving 0 to a mate between two points
(expected to fail now: no warning).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S352 - A pattern whose last place was there already names too few of its faces as coinciding with what is there - OPEN 2026-12-25

Sorted out of the entry of 2026-12-25 ("scenario test of the release of S343 to S349"), build `20261225-081247`, point 1. A 6 x 6 x 4 boss patterned four times, 10 apart, the last place holding the
same boss already: "instance faces at the expected positions: 15/15 (...; 2 of them coincide with geometry already there)", where all five faces of place 4 were
there before. Reported `ok`; the rest of the line is right. Read in the code: the number is the faces not found among the pattern's own, and three of place 4's
are found there, most likely as they lie in planes they share with the copies that formed. S347's cause (a), in the line S217 made; both closed.

Proposed: count the coinciding faces over the places that formed nothing, whole, and the not-found ones of the rest. Local, small. Not decided.
Test to start from: that pattern (fails now: "2 of them"; expected 5).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S353 - The mass of an assembly with a part of no material is given at 1000 kg/m³ with no word, by `model_mass` and `asm_bom` - OPEN 2026-12-25

Sorted out of the entry of 2026-12-25 ("scenario test of the release of S343 to S349"), build `20261225-081247`, point 2. With one part in it that has no material, `model_mass` of the assembly gave
`massKg` 0.0087 at `densityKgM3` 1000 and `asm_bom` 0.008718, in the CSV that `model_export_all` writes too, with no word that no material is set. Reported `ok`.
`model_mass` of a part says it since S328 (b), `config_table` since S346, both closed.

Proposed: one line naming the parts with no material, in both tools. Local. Not decided.
Test to start from: an assembly of one part with no material (fails now: no word in either).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S354 - `doc_new` with a part file renamed to a template opens that file itself and says it created a part - OPEN 2026-12-25

Sorted out of the entry of 2026-12-25 ("scenario test of the release of S343 to S349"), build `20261225-081247`, point 3. `doc_new {template}` given a copy of a saved `.sldprt` renamed to `.prtdot`:
"Created part from ...", but the document has the template file's own path and title and reads `access: owned`, so `doc_save` in place would most likely write over
that file (not tried). The only sign is "Could not set the title", and with no `name` given there is none. A copy of SOLIDWORKS' own template in the same folder
gave a new document with no path. Reported `ok`.

Proposed by the session: a new document that has a path is refused, or warned of. Local. Not decided.
Test to start from: that call (fails now: `ok`, the document's path the template's).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S355 - Two lines that leave out which one: a circular pattern's "1 formed nothing", and a package's "2 model file(s): X, X" - OPEN 2026-12-25

Sorted out of the entry of 2026-12-25 ("scenario test of the release of S343 to S349"), build `20261225-081247`, points 4 and 5, both small. (a) `feature_pattern_circular` warns "1 formed nothing (off the
body, ...)" where the linear one names the place; it can be read as place 1. It is unnamed on purpose where the sense is not known (S326, S331, closed), but in
3 x 90° with only the middle place empty that is place 2 in either sense. (b) `model_export_all` of a part and an assembly of one name checks "2 model file(s): X,
X"; the extension would tell them apart, as the next line does.

Proposed: (a) "1 place formed nothing", and the place named where both senses give the same; (b) the names with their extension. Local, small. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S356 - No tool reads which files a file references or where it is used, nor whether the path stored is the one that loads - OPEN 2026-12-28

Sorted out of the entries of 2026-12-21 ("where-used map", points 1 and 2) and 2026-12-22 ("folders moved with their references", points 1 and 2), build
`20261221-102904`, and 2026-12-28 ("a top assembly of 13 components", point 6), build `20261225-081247`; bears on S65 (h) (the repointing) and S211 (closed). No tool lists a
file's references without opening it, nor where a part is used; one `vba_run` of `GetDocumentDependencies2` over 75 to 507 files did, 10 to 20 s a scan.
Three things such a list has to tell: (a) the path stored and the file that loads can differ: SOLIDWORKS takes a file at the same relative path beside the
referencing file before the stored absolute path, even when that one exists (9 of 513 references), so a move that only rewrites stored paths can change
what loads; (b) for a reference that resolves nowhere the search gives the stored path itself, so stored = loaded does not tell a found file from a missing
one, and a move can make an old missing reference bind to an unrelated file of the same name; (c) with a file of that name open from another folder,
`GetDocumentDependencies2` gives the open one's path, with no search too; the stored one was read from the file's own streams.

Proposed by the sessions: a read-only `doc_references` (or `doc_where_used`) giving per reference the path stored, the file that loads and whether it is
there, and flagging where they differ. S211's reading of the stored path is in the server already. Local, a new tool. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 4. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
A line 2026-12-30 (findings 2026-12-30, "sheet parts of a large assembly mended", point 6), build `20261225-081247`: after a component is replaced and
the assembly saved, twice, the old file's name still stands as text in the saved file, though no component uses it, so a text search for a file's
users names one that is none. The where-used read has to go by the references, not the text. A case for the reading: S404, an assembly that opens with
"file not found" and nothing in use missing.

### S357 - A cut that splits a body leaves loose bodies with no warning, only a count - OPEN 2026-12-28

Sorted out of the entry of 2026-12-23 ("a bought part's envelope redrawn", point 2), build `20261222-182557`. `feature_extrude {cut:true}` of a text sketch through a
label body 0.1 thick: `ok`, `bodyCountDelta: 5`, the closed counters of the digits left as loose bodies, with no word that the cut had split a body. Each
then took its own `appearance_set`. S7's kind, for a cut; S225 (closed) names the bodies a boss joins.

Proposed: a warning that names the bodies a cut made. Local, small. Not decided.
Test to start from: a ring cut through a thin plate (expected to fail now: `bodyCountDelta` 1, no warning).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S358 - `asm_insert` puts the new component in every configuration of the assembly and does not say so - OPEN 2026-12-28

Sorted out of the entry of 2026-12-23 ("imported parts given a second configuration", point 1), build `20261222-182557`. `asm_insert` into an assembly of two
configurations, the second active: `ok`, the new instance resolved in both, not said in the result. It was wanted in one only, and seen by the other
configuration's mass. S229 (closed) is the like for a new mate.

Proposed by the session: a line naming the configurations it stands in, or a `configs` argument as `asm_component_set` has. Local, small. Not decided.
Test to start from: an insert into an assembly of two configurations (expected to fail now: no word of the other).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S359 - `drw_dimension_add` in an assembly's view does not compare two straight edges, and refuses true arcs and lines on another part's edge - OPEN 2026-12-28

Sorted out of the entries of 2026-12-28 ("a floor layout", point 5; "a three-sheet drawing of a welded group", point 3), build `20261225-081247`; S20 (closed) made the
comparison. (a) Between two straight edges of an assembly's view: "not compared with the geometry: no expected horizontal value is
computed for a curve and a curve", on all 19 made; in a part's view the same kind is compared. All 19 were right. (b) In an assembly's side view, where a
sheet's edge lies on another part's: radial refused, "needs a circular edge seen face-on; edge E154 is a curve", and angular, "needs two straight edges",
on a true arc and two true lines. By `vba_run` (`SelectByID2` at the sheet position, `AddDimension2`) the same edges gave R40, R10 and 75°, right. In both
the edge reads as "a curve", so one cause is likely; not probed.

Proposed: a probe of how an edge of a component is read in a drawing view. Local. Not decided.
Test to start from: a drawing of an assembly of two blocks, `horizontal` between two edges (fails now by the entry: not compared).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S360 - A note's overlap warnings: one for every label meant to stand in a view, none for a dimension line across it, and a box read in the wrong place - OPEN 2026-12-28

Sorted out of the entries of 2026-12-28 ("a floor layout", point 7; "a three-sheet drawing of a multibody part", point 9), build `20261225-081247`. (a) `drw_note_add`
warns of an overlap with the view for every label meant to stand inside it, 40 or so in one job, so a real clash is found only in the PDF. (b) It does not
say that a dimension's extension line crosses the text, which happened twice. (c) Wrong: with `heightMm`, two notes at the top left and the right of a
sheet got one and the same `extentMm`, in the title block, and a warning that they overlap it and each other; the PDF shows both where `atMm` put them.
`drw_annotation_edit` move likewise warned from a box that still reached up to the note's old top.

Proposed: (a) the warning only for a note on model lines, dimensions or other notes; (b) dimension lines counted; (c) a probe: the box may be read
before SOLIDWORKS has laid the text out. Local. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S361 - Drawing options that are missing, each done by `vba_run` in the jobs of one day - OPEN 2026-12-28

Sorted out of the entries of 2026-12-28 ("a floor layout", point 8; "a four-sheet A3 drawing", points 2, 5 and 11; "drawings of two sheet-metal parts", points
2 and 4; "a three-sheet drawing of a welded group", points 4 and 5; "a three-sheet drawing of a multibody part", points 1, 2 and 10), build `20261225-081247`. In
brackets, the number of those five jobs that met it; S10 holds the precision and the title block.
(a) A named view of one's choice, with its configuration (1): `drw_views_standard` places a set and `drw_view_add` makes a flat pattern or an auxiliary
view. By `CreateDrawViewFromModelView3` with `ReferencedConfiguration` set while the part stood in another configuration, the view was right at first and
after `ForceRebuild3` showed the other configuration's holes, `ReferencedConfiguration` still naming the right one and `doc_rebuild` giving no error; seen
in the PDF only. Made with that configuration active in the part it held, and went on holding.
(b) Which bodies a view shows (2): `View.Bodies` set to an array, on 10 views; a body added to the part later is not in such a view until the list is set again.
(c) A view's angle on the sheet (4): `View.Angle`.
(d) A dimension's text before and after the value (3): `SetText`; a prefix takes away the dimension's own Ø or R, so it must hold it: `6x <MOD-DIAM>`, `4x R`.
(e) A dimension to the sharp corner where two outer faces meet (2): a sketch point in the view (`CreatePoint`, model metres from the model box's centre),
`AddDimension2` to it, then set to driven, as it comes as a driving one.
(f) A leader on a note (1), a horizontal broken leader on a dimension (1): `SetBrokenLeader2`, which returned False and worked.
(g) A general table, its text and rows (2): `InsertTableAnnotation2`.
(h) A sheet's rename (1) and delete (1): `SelectByID2` type SHEET, `DeleteSelection2`. After a delete the sheet left read 1:10 where it had been 1:5, the
view's own scale unchanged, and `drw_sheet_setup {scale}` put it back; which step changed it was not looked for.

Proposed: (a) to (d) first, as they came up most or can go wrong unseen; (a) with a check of the view's edges against its configuration. Local, new
options, so which of them is the owner's choice. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, (a) to (d) in group 4. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 ((a); findings 2026-12-30, "some 130 shop drawings", point 5), build `20261225-081247`: a view of a configuration that is not the
part's active one drew the active one's edges, its dimensions reading right; activating and rebuilding the configuration in the part first cured it. A
flat-pattern view came out folded once; the same run again cured it.
Met again 2026-12-30 ((d) and (g); findings 2026-12-30, "some 130 shop drawings", point 9), build `20261225-081247`: a dimension's prefix and a
general table.
A line 2026-12-30 (findings 2026-12-30, "some 130 shop drawings", point 1), build `20261225-081247`: as in (h), a sheet's scale that changes by
itself: one added at 1:20 read back right and stood at 1:10 after views were put on it by the API; `drw_sheet_setup {scale}` after the views holds.
Two jobs.

(i) Sorted out of the entry of 2026-12-30 ("some 130 shop drawings", point 9), build `20261225-081247`: several dimensions in one call: one sheet took
17 `drw_dimension_add` calls. Proposed: a list, as `sketch_constrain` takes. Local, a new option. Not decided.

Offered 2026-12-30 for the run of 2026-12-28 as a new option, (i) not picked: stays Open.

### S362 - `drw_table_add {kind:"hole"}` counts a row too many on a plate with a cornered opening, and removes the table - OPEN 2026-12-28

Sorted out of the entry of 2026-12-28 ("a four-sheet A3 drawing", point 1), build `20261225-081247`. A plate body with 26 round holes and one cornered opening, the origin
vertex and the face both given: "VERIFY_FAILED: The hole table doesn't match the holes: 27 row(s) for 26 hole(s); it was removed", its hint asking for what
was given. The part had other bodies and the view showed one of them. Which row is the 27th was not found; the opening is the likely one. Workaround: a
general table by `vba_run`, its values typed, so it does not follow the model.

Proposed: a probe; then the opening's row counted, or named in the message with the table kept. Local. Not decided.
Test to start from: a plate with two round holes and a rectangular opening (expected to fail now: `VERIFY_FAILED`, 3 rows for 2 holes).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S363 - A view that shows some bodies, or the flat pattern, is measured by the whole folded part: break lines beside the body, reported `ok` - OPEN 2026-12-28

**A result reported `ok` while wrong** ((a)). Sorted out of the entries of 2026-12-28 ("a four-sheet A3 drawing", points 3 and 4; "drawings of two sheet-metal
parts", point 3), build `20261225-081247`. (a) `drw_view_edit` kind break on a view whose bodies were limited (S361 (b)): `ok`, "break lines read back", but the two
zigzag lines are drawn at the whole part's middle, 60 mm beside the one body shown, off the sheet's edge in one view; seen in the PDF only. Workaround: the
view deleted, the body drawn whole. (b) In such a view `modelBoxMm` stays the whole part's while `boundsMm` follows the body, and `drw_view_edit` move
sets the centre of the whole box, so the body lands elsewhere. (c) A flat-pattern view's `modelBoxMm` is the folded part's, from `drw_view_add` on; after
the view was turned by `vba_run`, `drw_view_detail` read [83.2, 143.5, 293.3, 256.5] for a flat that spans [46.7, 137.2, 293.3, 262.8] and refused a
detail at the flat's left end as "off the part".

Proposed: the box taken from what the view shows (its visible edges, or its bodies). Local. Not decided.
Test to start from: a flat-pattern view of a part with one long flange, its `modelBoxMm` against the flat's size (expected to fail now: the folded size).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S364 - `drw_dimension_add`'s `ENTITY_AMBIGUOUS` where two bodies touch gives candidates that can not be told apart - OPEN 2026-12-28

Sorted out of the entry of 2026-12-28 ("a four-sheet A3 drawing", point 6), build `20261225-081247`. Seven times, where two bodies touch, the candidates carried the same
pick point and no body name, so which is which was a guess. Either gave the right value.

Proposed by the session: the body named in the candidate, and the one shown in the view preferred. Local, small. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S365 - `drw_annotation_add` weld reads back a fillet, all around, but the PDF shows no fillet triangle - OPEN 2026-12-28

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-28 ("a four-sheet A3 drawing", point 7), build `20261225-081247`. "fillet a2, arrow side, all
around" read back, but the PDF shows no fillet triangle, and the size's text is about twice the height of the sheet's other text. The symbol was deleted.

Proposed: a probe of what draws the triangle on 2023, the symbol looked at in an exported PDF, and the text height set to the sheet's. Local. Not
decided.
Test to start from: a fillet weld symbol on an edge, exported and looked at (fails now by the entry).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S366 - `drw_info` reads wrong figures for a sheet that is not current, every position doubled or the title block missing, with no warning - OPEN 2026-12-28

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-28 ("a four-sheet A3 drawing", point 12), build `20261225-081247`. On a sheet that is not
current: `titleBlockMm` missing, `formatBlocksMm` other figures, two notes more than the sheet has, or every position doubled (`drawableMm`
[40, 20, 820, 574] on an A3). Right again once the sheet is made current. The doubling looks like S47's (closed), the sheet's scale taken into the frame.

Proposed: each sheet read as the current one is, or those figures left out for the others and said so. Local. Not decided.
Test to start from: a drawing of two A3 sheets at 1:2, `drw_info` read with the second current, the first's `drawableMm` against its own figure when current
(expected to fail now).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 (findings 2026-12-30, "some 130 shop drawings", point 2), build `20261225-081247`: wrong drawable and title-block boxes for a
sheet of another scale that was not current.

### S367 - A forced rebuild of an assembly leaves dozens of the user's unchanged documents unsaved, and SOLIDWORKS asks to save each at the close - OPEN 2026-12-28

Sorted out of the entries of 2026-12-28 ("fixed components moved out", point 4; "a top assembly of 13 components", point 4; "a turning drum", point 7), build
`20261225-081247`. `doc_rebuild {force:true}` left 39 and about 60 of the user's documents dirty with no change to them, and `ForceRebuild3` by `vba_run` about a
hundred. The result names them (S170, S277, closed), and S187's probe found that a forced rebuild marks every document of the assembly; nothing says so
before the call. In one of the jobs the plain rebuild after it reported none.

Proposed: `doc_rebuild`'s text says that `force` on an assembly marks every document it loads unsaved, or `force` is warned of first where the user's
documents are loaded. Local. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 (findings 2026-12-29, "a shared bought part redrawn", point 8), build `20261225-081247`: after a parent's rebuild, subassemblies
saved a moment before read dirty again with nothing changed.

### S368 - A cut that crosses a bend at a slant breaks the flat pattern with no word from the cut - OPEN 2026-12-28

Sorted out of the entry of 2026-12-28 ("a frame part and three sheet-metal parts", point 1), build `20261225-081247`; left by S303 (closed the same day). `feature_extrude`
verified a cut that reached into two bends of a folded part; `sheetmetal_flatten` then failed, "the flat pattern has rebuild error Flat-Pattern1:
swSketchErrorExtRefFail; the part was set back". The cut's upright end crossed the bend at a slant; started just above the bend, its part through the bend
square, it flattened. The error names the flat pattern, not the cut or the bend.

Proposed by the session: a warning from the cut when it crosses a bend at an angle. Or, smaller, a cut that touches a bend's face names
`sheetmetal_flatten` as the check to run, and the flatten's failure names the features that cut a bend. Local. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S369 - `drw_dimension_add` looks for its edges in the model as it stands, folded and in its active configuration, not as the view shows it - OPEN 2026-12-28

Sorted out of the entries of 2026-12-28 ("drawings of two sheet-metal parts", point 1; "a three-sheet drawing of a welded group", point 4; "a three-sheet
drawing of a multibody part", points 3 and 10), build `20261225-081247`. (a) On a flat-pattern view a vertex of the flat was answered `ENTITY_NOT_FOUND`, and a bend
line can not be named at all; the dimensions of the flats and of their details, 24 in one job, all went through `vba_run`: `SelectByID2` at the sheet
position in metres, type `EDGE`, `VERTEX` or `EXTSKETCHSEGMENT` for a bend line, then `AddDimension2` (`AddVerticalDimension2` made nothing). (b) On a
view of a configuration that is not the part's active one: `ENTITY_NOT_FOUND`, or "drawn at the same place", for a slot's edges; with that configuration
active in the part it was right.

Proposed: an entity given by its place on the sheet, taken from the view's own edges, which covers both; until then the message names the cause.
Local. Not decided.
Test to start from: a dimension between two outer edges of a flat-pattern view (fails now by the entry: `ENTITY_NOT_FOUND`).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 ((a); findings 2026-12-30, "sheet-metal parts made and redrawn", point 13), build `20261225-081247`: with a way that needs no
`vba_run`: on a flat-pattern view `drw_dimension_add` refuses the flat's coordinates with `ENTITY_NOT_FOUND`, but takes the folded part's. The message
says nothing of it.
A line 2026-12-30 (findings 2026-12-30, "some 130 shop drawings", point 8), build `20261225-081247`: a part's edges in a view come in another order at
each opening, with several bodies or configurations and in an assembly's view, there in component space too: they have to be picked by place on the
sheet, not by number.

### S370 - `sheetmetal_export_flat` puts the bend lines on the outline's layer, and says there are none when they come out solid - OPEN 2026-12-28

**A result reported `ok` while wrong** ((b)). Sorted out of the entries of 2026-12-28 ("drawings of two sheet-metal parts", point 5; "a three-sheet drawing of a
welded group", point 4), build `20261225-081247`. (a) The bend lines go on layer 0 with the outline, and the result says so; a laser shop cuts what is on that layer.
They were moved to a layer of their own by a script after the export. (b) On a part whose bend lines came out solid it reported "no bend lines found"
while two were in the file. Read in the code: it looks for a BEND layer or dashed entities only (`SheetMetalService`).

Proposed: the bend lines written on a layer of their own (after the export, in the file, if SOLIDWORKS' option does not do it), and found by their places
in the flat pattern, not by their line type. Local. Not decided.
Test to start from: a part of one bend, `bendLines:true`, the bend line's layer read from the DXF (fails now by the entry: layer 0).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 (findings 2026-12-29, "two large assemblies read for a baseline", point 3; 2026-12-30, "sheet-metal parts made and redrawn",
point 12), build `20261225-081247`: "no bend lines found" on flats that have bends, from `model_export_all` too; both halves in one result, "bend
lines" among the contents and "no bend lines found" among the checks, the lines on layer 0 with the outline.

### S371 - `drw_view_delete` of a detail view leaves its circle and letter in the parent view, reported `ok` - OPEN 2026-12-28

**A result reported `ok` while wrong** ((a)). Sorted out of the entry of 2026-12-28 ("a three-sheet drawing of a welded group", points 1 and 2), build `20261225-081247`. (a)
"no longer listed", but the detail's circle and letter stayed in the parent view, and a new detail of the same letter stood beside the old one; seen in a
screenshot and the PDF only. By `vba_run`: `SelectByID2` type DETAILCIRCLE and `EditDelete` took the letter, and the circle's arc had to be deleted after
it as a SKETCHSEGMENT. (b) `drw_view_detail {scale:"3:1"}` on a parent at 1:2: right, but the view is then six times the circle's size and ran off the
sheet; the warning came after the view was made.

Proposed: (a) the delete takes the circle and its arc and reads that they are gone, and a section's cut line gets the same look; (b) the view's size
worked out before it is made, or a line in the tool's text. Local. Not decided.
Test to start from: a detail view made and deleted, the parent's detail circles counted (fails now by the entry: 1 left).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S372 - `asm_component_set {visible:true}` says a subassembly is shown while children of it stay hidden - OPEN 2026-12-28

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-28 ("a top assembly of 13 components", point 1), build `20261225-081247`. On a hidden
subassembly: "shown", `visible: true`, and `asm_component_list` the same, while 18 of its 59 children were still hidden one by one in the parent's display
state. The next `view_screenshot` showed none of the subassembly, its visible children included, until a rebuild and `GraphicsRedraw2`. Found by the
picture only. By `vba_run`: `GetChildren`, `IsHidden(False)`, `Visible = 1`, per configuration.

Proposed by the session: the count of children still hidden, in the result and in the listing, and an option to show them all; beside it, the view redrawn
after the change. Local. Not decided.
Test to start from: a subassembly of two parts, one hidden from the parent, the subassembly hidden and shown again (expected to fail now: no word of it).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S373 - `doc_save {mode:"copy"}` of a document the user had open is refused `NOT_OWNED`, though a copy leaves it unchanged - OPEN 2026-12-28

Sorted out of the entry of 2026-12-28 ("a bought part in a small assembly", point 1), build `20261225-081247`. The tool's own text says of a copy that "the document is
unchanged"; the hint's way, `allowEdit:true`, adopts a file that is not to be edited. Workaround: the file copied on disk, as it was not dirty, then
`doc_open`.

Proposed: `copy` allowed on a foreign document, to a path that is no file of the user's. Local, small. Not decided.
Test to start from: a copy of a foreign saved part (fails now by the entry: `NOT_OWNED`).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S374 - A limit angle mate moved off its lower limit can not be set back to it: "SOLIDWORKS rejected 40 deg" - OPEN 2026-12-28

Sorted out of the entry of 2026-12-28 ("a turning drum", point 1), build `20261225-081247`. A limit angle mate with its nominal at its own lower limit (40, limits 40 to 140)
could be made so, but once moved off it `dimension_set` answered "SOLIDWORKS rejected 40 deg ... as invalid"; by `vba_run` `SetSystemValue3` changed
nothing and raised no error. Rounding, by the look of it: with the limits at 39.99 and 140.01 (`ModifyDefinition`) every end pose was taken. A limit
distance at 0 and at 550 had no such fault.

Proposed by the session: `asm_mate_add` widens an angle's limits by a hair, or says so. Local. Not decided.
Test to start from: that mate, set to 90 and back to 40 (fails now by the entry).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
A line 2026-12-30 (findings 2026-12-29, "mates re-made in an assembly with a turning part", point 3), build `20261225-081247`: a distance set at
exactly a limit mate's end stuck at another value with no mate in error, and 1 mm inside worked, so the end is not an angle's alone. In the same
point: `dimension_set` can not take a distance mate across zero.

### S375 - A limit angle mate whose range starts at 0 can turn to the other side on a change of configuration, `inError` 0 and the review clean - OPEN 2026-12-28

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-28 ("a turning drum", point 2), build `20261225-081247`; S269 (closed) is the like in a sketch. A
limit angle from 0 between a part's face and a fixed plane solved to the other side when the configuration changed: `inError: 0`, `model_review` clean,
found by the component's box only. Workaround: a reference plane in the part tilted 40°, the range 40 to 140, clear of 0 and 180.

Proposed: `config_activate` names a component whose angle mate changed side; `asm_mate_add` warns of an angle range that touches 0 or 180. Local. Not
decided.
Test to start from: a hinged plate with a limit angle of 0 to 100, at 0 in one configuration and 90 in another, switched back and forth (not run).
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S376 - No tool drives a mate through its range, so a mechanism's motion can not be tested - OPEN 2026-12-28

Sorted out of the entry of 2026-12-28 ("a turning drum", points 3 to 5), build `20261225-081247`. (a) `asm_component_move` moved a mated component 100 mm against a coincident
mate, and lock mates to it then held the wrong relative place (its text says the mates pull it back at the next rebuild); `DragOperator` by `vba_run`, in
each mode, does not solve mates either. Neither is a test of motion. (b) From a parent, a flexible subassembly's limit distance could not be exercised:
members moved together by `Transform2` went back to the mate's nominal at the rebuild; a free rotation (a concentric mate, no angle) set the same way held.
(c) `constrained` reads `fully` for a component on a limit mate (S62 (c), closed, as SOLIDWORKS counts it), so a movable part and a fixed one read alike.

Proposed by the session: (a) a tool that drives a mate through its range and reports the boxes, the collisions and which components followed; (b) the
driving mate of a flexible child set from the parent; (c) a mark that a limit mate is among a component's mates. Local, (a) a new tool. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, (a) and (c) in group 4. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).
Met again 2026-12-30 (findings 2026-12-29, "a hinged mechanism of six swinging parts", points 1, 2, 4; "mates re-made in an assembly with a turning
part", point 4; "two read-only checks of an assembly with swinging parts", point 3; "two clamped hoses as sweeps", point 3; "a bent bracket, a catch
box", points 3, 4; "a read-only check of a large assembly, and flat sheets", point 9; 2026-12-30, "sheet-metal parts made and redrawn", point 3),
build `20261225-081247`: (a) and (b) in seven of the seventeen entries. A move of a part on a limit angle goes back to the mate's nominal at the next
rebuild (warned); `dimension_set` on that mate's dimension moves it, six mates in one call once. (b) No tool poses a child of a flexible subassembly:
a temporary mate in the parent, a rebuild and a delete, or a close without saving, for each pose; what `asm_mate_add` then reports is S381. An angle
to the parent's plane moves nothing where the hinge is tilted to that plane. **A way for (b) that held**, also after a restart: the subassembly open
and in the configuration the parent shows, `dimension_set` on its own limit mates moves the flexible instance in the parent at once; the parent is
saved, the subassembly closed with discard. The pose is carried into the parent's other configuration at that one's next rebuild, and the subassembly
stays open and posed after the parent is closed. On an assembly open read-only every pose is refused, so a read-only check can not read a mechanism's
other end without a copy. (c) `constrained` read `fully` again for a part a limit angle lets swing.

### S377 - `drw_center_marks` added 0 with its restart warning, and the same call again added all three - OPEN 2026-12-28

Sorted out of the entry of 2026-12-28 ("a three-sheet drawing of a multibody part", point 8), build `20261225-081247`; bears on S262 (closed), whose warning came as designed.
On a view with three holes face-on the call gave `added: 0` and the warning of a long session, which asks for a restart; the same call, one call later,
added all three, and no restart was needed.

Proposed: the server repeats once before it warns, or the hint says to repeat the call before the restart. Local, small. Not decided.
Decided 2026-12-28 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-28 in the plan, not the owner:
the form its step there gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S378 - `asm_bom` gives every configuration of a part the mass of its active configuration - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("two large assemblies read for a baseline", point 2) and 2026-12-30
("a read-only check of an assembly of some 570", point 2; "the same shop drawings checked", point 3), build `20261225-081247`. Three configurations of
one part all read 0.376 kg, their volumes 48 202, 92 242 and 123 098 mm³; two of a panel, 0.88 and 0.45 kg, both read 0.45, with `levels:"parts"`. No
warning. Read in the code: `BomProps` (`AssemblyService.Bom.cs`) keys its rows by file and configuration, but takes the mass from the file's document
as it stands (`MassProps()`); the material is read by configuration.

Proposed: the mass read for the configuration of the row, or left out and said so. Bears on S353, in the same method. Local. Not decided.
Test to start from: an assembly holding two configurations of one part of different volumes, `asm_bom {levels:"parts"}` (fails now by the entries: one
mass for both).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S379 - A STEP export made inside `vba_run` leaves numbers read with a decimal comma: a part opened after it shows one configuration's body in all - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-30 ("some 130 shop drawings", point 4; "the same shop drawings checked",
points 1, 2), build `20261225-081247`. S337's state (closed), by a way its cure does not reach. After a macro run by `vba_run` had exported STEPs, a
part with equations opened in that process showed one configuration's body in every configuration: 20 of them, all 400 long. A forced rebuild gave no
error, a save wrote it, and the file stayed wrong in a fresh process. `doc_open`, `config_activate` and `doc_rebuild` said nothing; `equation_list`
warned, and its cure did not mend a document already open. `config_table` and `equation_list` read right on such a part, only `model_info`'s box or a
volume showed it. A restart after such an export avoids it. Met beside it, in three jobs: after many exports a title block's `SW-Mass` prints 14
digits until SOLIDWORKS is restarted; whether that is the same state is not known.

Proposed: `vba_run` reads the number state after a run and puts it back as `model_export` does (S336), and `doc_open` of a part with equations checks
it first. Local. Not decided.
Test to start from: a raw STEP export in a run, then a saved part of two configurations whose length an equation drives, opened and each
configuration's box read (not run).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S380 - A fixed component moved in a subassembly's own file keeps its old place in a parent that holds the subassembly flexible - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("two read-only checks of an assembly with swinging parts", point 9)
and 2026-12-30 ("sheet-metal parts made and redrawn", points 2, 3), build `20261225-081247`. The old place stayed after a forced rebuild of the
parent, with no warning; the part's origin told. Way round: the subassembly set rigid, then `flexible:true` again, in each configuration of the
parent. That turn takes the poses of the subassembly's file and drops those the parent held, also with no warning. New fixed components put into the
same subassembly came in right with no turn. The milder form, met the day before: a flexible subassembly's child places stay stale in each parent
until that parent is rebuilt and saved. S233 (closed) is the like for a rigid one.

Proposed: a rebuild of the parent, or `asm_component_list`, compares a flexible subassembly's fixed children with their places in its own file and
names those that differ; `asm_component_set {flexible:true}` says that it takes the file's poses. Local. Not decided.
Test to start from: that case, two cubes in a subassembly held flexible, the fixed one moved in its own file (not run).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S381 - `asm_mate_add` onto a child of a flexible subassembly is misreported: refused and rolled back with the pose left, or accepted and not satisfied - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("a hinged mechanism of six swinging parts", point 18; "mates re-made
in an assembly with a turning part", points 1, 2; "a panel of bought valves", point 2; "two read-only checks of an assembly with swinging parts",
points 1, 2; "six swept hoses in one part", points 1 to 3; "a shared bought part redrawn", points 1, 2), build `20261225-081247`. S196 (closed) met
again on a build with its fix, whose rollback puts such a child back in its test. Met in six entries. (a) An angle or coincident mate onto a part two
or three levels down is refused as over-defined and "rolled back", yet the part stays at the new place, once said so ("Not back where it was"). The
part was free: with `keepOnFailure:true` the mate showed no error and `dimension_set` turned the part, in one job; in another nothing turned it three
levels down, and two innocent mates were named as the conflict. Against one plane of the top assembly it was refused, against the perpendicular one
accepted in a fresh open; after a refusal later mates failed too, until the file was opened again. (b) A distance mate "created and solved without
errors" showed warning 51, not satisfied. (c) An angle mate turned the whole subassembly until a forced rebuild: it warned, and every read in between
was false. (d) An angle mate between two children of one flexible subassembly fails with a bare "status 0", no cause given, twice. (e) A distance mate
landed on the same side with `flip` true and false. The sessions used (a) as a trial pose.

Proposed: the child's place read after a forced rebuild, both after a refusal and after a success; (d) the hint says that both parts belong to the
subassembly's own file. The pose itself is S376 (b). Local. Not decided.
Test to start from: a hinge two flexible levels down, an angle mate to it from the top assembly, its place read after the refusal (not run).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S382 - `dimension_set` on a mate reports the value set while nothing moved: the mate not satisfied, or the subassembly in another configuration than the parent shows - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("a panel of bought valves", point 1; "a bent bracket, a catch box",
point 2) and 2026-12-30 ("sheet-metal parts made and redrawn", point 3), build `20261225-081247`. (a) No error on a mate that stayed "not satisfied"
and moved nothing; only the rebuild and the part's origin told. (b) With `doc` a subassembly open under its parent, the value goes to the
configuration last active in the subassembly's own window, not the one the parent shows: `ok`, and the parent did not move; met twice.
`config_activate` on the subassembly first cures it.

Proposed: (a) the mate's own state read after the rebuild and named; (b) a warning when an open parent shows another configuration of the document
than the one set. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S383 - `dimension_set` that shortens a base flange leaves an edge flange on it at its old length, reported `ok` - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-29 ("a read-only check of a large assembly, and flat sheets", point 1),
build `20261225-081247`. S249's fault (closed) met on a build with its fix. The edge flange's profile did not follow the edge; the call and
`model_review` read clean, and only the box and the flat's size showed it, after a save. The entry does not say which build made the flange: S249 ties
the profile only of a flange made since, so an older one is not covered.

Proposed: `dimension_set` and `model_review` name an edge flange whose profile is not tied to its edge; first, whether a flange made by this build
follows. Local. Not decided.
Test to start from: S249's case, and the same with the profile's relations deleted.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S384 - A `sheetmetal_base_flange` made after the part's sheet-metal features were deleted reads the old bend radius the first time - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a hinged mechanism of six swinging parts", point 5; "a bent bracket, a catch box", point 9; "a read-only
check of a large assembly, and flat sheets", point 4) and 2026-12-30 ("sheet parts of a large assembly mended", point 2), build `20261225-081247`. Met
in four entries, on five parts or more: at another gauge (3 mm, R3, after features of R1.5) the call answers `VERIFY_FAILED` "reads bend radius 1.5
mm, not 3 mm" and rolls back; the same call again verifies.

Proposed: the server makes the flange once more itself where the radius read is the old one's, and says so. Local. Not decided.
Test to start from: a base flange R1.5 deleted, one of R3 made (fails now by the entries).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S385 - A refused `sheetmetal_base_flange` leaves the part's sheet thickness changed, unsaid - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-29 ("a bent bracket, a catch box", point 1), build `20261225-081247`. A
base flange of 3 mm failed in a part whose sheet bodies are 1.2 and was rolled back, but the part's sheet thickness stayed at 3, which broke the first
body. Setting that dimension back cured it. The rollback reported nothing.

Proposed: the rollback puts the sheet-metal folder's thickness and radius back and reads them. Local. Not decided.
Test to start from: that case, the first body's volume read after the refusal.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S386 - `sheetmetal_flatten` fails on a part with several flat patterns - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a bent bracket, a catch box", point 6; "a read-only check of a large assembly, and flat sheets", point 6),
build `20261225-081247`. On a part of several sheet bodies it fails its own check ("did not become unsuppressed"), on a read-only part too. Ways
round: each flat pattern unsuppressed alone, `body_list`, and back; or a STEP out, unfolded outside.

Proposed: a body named, or each flat pattern in turn with its own size in the result. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S387 - Bends made with one configuration active leave their bend sub-features suppressed in the others, so the flat there stays part folded - OPEN 2026-12-30

Sorted out of the entry of 2026-12-29 ("a read-only check of a large assembly, and flat sheets", point 2), build `20261225-081247`. The folded part
reads right. `sheetmetal_flatten` warns, `model_review` lists it as `info` only, and the call that made the bend said nothing the entry records. S283
(closed) names a new feature suppressed in another configuration, not its sub-features.

Proposed: S283's check takes in the bend sub-features; `model_review` makes it a warning. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S388 - `sheetmetal_bend` refuses a right second bend of a tab that already leaves the face, and a bend zone with tapered ends - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a bent bracket, a catch box", point 8; "a read-only check of a large assembly, and flat sheets", point 3),
build `20261225-081247`. The first is S247's kind (closed) on a build with its fix: `VERIFY_FAILED` though the geometry is right, kept by
`keepOnFailure` and checked by the box. The second is refused; the entry gives no message.

Proposed: a probe of both; the check reads the moved faces of that tab only. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S389 - `sheetmetal_flatten` does not flag a corner where two bends touch with no relief - OPEN 2026-12-30

Sorted out of the entry of 2026-12-29 ("a hinged mechanism of six swinging parts", point 16), build `20261225-081247`. The flat reads as clean.

Proposed: a warning naming the two bends where their zones meet in the flat with no cut between them. S368 is the like for a cut across a bend. Local.
Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S390 - `asm_interference` misses a small overlap, and faces that touch with `includeCoincident` - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-29 ("a hinged mechanism of six swinging parts", point 6), build
`20261225-081247`. It listed neither an overlap of 0.02 mm³ nor, with `includeCoincident`, faces 0 to 0.00002 apart. `model_measure` between the two
components showed both.

Proposed: a probe of the smallest overlap SOLIDWORKS lists; then the check line gives that limit. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S391 - `asm_interference` naming a top-level subassembly does not say that the pairs inside it are left out - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("two large assemblies read for a baseline", point 7; "a hinged
mechanism of six swinging parts", point 15), build `20261225-081247`. Five real overlaps inside a subassembly were found only in its own file. Naming
a nested component gives the note, an unfiltered run does too (S152, S268, closed). Read in the code: `AsmMath.InterferenceLine` names the
subassemblies with inner pairs only when no component is named.

Proposed: the same clause when a component named is a subassembly. Local. Not decided.
Test to start from: two overlapping cubes in a subassembly, that subassembly named in its parent (no word now, by the code).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S392 - `asm_interference` warns that lightweight components "may be skipped" and does not say whether any was - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a read-only check of a large assembly, and flat sheets", point 8) and 2026-12-30 ("sheet-metal parts made
and redrawn", point 6; "thirteen bought parts drawn", point 6; "a read-only check of an assembly of some 570", point 6; "a second read-only check of
the same large", point 1), build `20261225-081247`. Met in five entries, 256 components once, and in one configuration but not the other. A control
pose against a lightweight part did hit, and pairs with parts it calls lightweight are listed, so they seem to be read; `model_measure` refuses the
same component until it is resolved.

Proposed: a probe of whether a lightweight component is ever skipped; then the warning dropped, or the ones skipped named. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S393 - `asm_component_set {resolved:true}` on a subassembly answers "already as requested" while its children are lightweight - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-30 ("thirteen bought parts drawn", point 8), build `20261225-081247`. S372
is the like for `visible`. Read in the code: the answer looks at the component's own state.

Proposed: the children still lightweight counted and named, or resolved with it. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 4. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S394 - `asm_interference` warns of a volume that differs by 0.002 mm³ or less, both figures printed equal - OPEN 2026-12-30

Sorted out of the entry of 2026-12-29 ("two read-only checks of an assembly with swinging parts", point 5), build `20261225-081247`. "measures 3.05,
reports 3.05", 24 such warnings in two calls.

Proposed: a tolerance on that comparison. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S395 - A part of several configurations always reads as waiting for a rebuild, so `model_review` keeps saying so and `asm_interference` rebuilds at each call - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a read-only check of a large assembly, and flat sheets", point 5) and 2026-12-30 ("sheet-metal parts made
and redrawn", point 8; "thirteen bought parts drawn", point 7; "a read-only check of an assembly of some 570", point 7), build `20261225-081247`. S180
(closed) met again from a source its fix does not cover (it cured a flexible subassembly and derived parts). `model_review` says "needs a rebuild"
straight after a forced one with no error; `asm_interference` on an assembly holding a part of two bent configurations rebuilds first each time, 47 s
for 25, leaves the loaded parts dirty and goes on naming the same parts.

Proposed: a probe of what holds the flag on such a part; then a part whose flag a forced rebuild does not clear is not rebuilt for again. Local. Not
decided.
Test to start from: a sheet-metal part with two bend angles by configuration, in an assembly, `asm_interference` twice (not run).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S396 - Reads queued behind `asm_interference` are still dropped `BUSY` after 120 s, and a write later in the same batch then runs - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a read-only check of a large assembly, and flat sheets", point 7) and 2026-12-30 ("sheet-metal parts made
and redrawn", point 9; "sheet parts of a large assembly mended", point 5; "a second read-only check of the same large", point 3), build
`20261225-081247`. S278's wait held (20 s before) and is not enough: of fourteen `asm_interference` calls ten were dropped, elsewhere the fourth of
several at 40 s each, and a 13 s read behind two. A `config_activate` later in one batch still ran, so the batch lost its reads and changed the
configuration. No more than two at a time went through.

Proposed: a read waits while the calls ahead of it are reads that still make progress, or the `BUSY` text says to send them one by one; the write's
case first, as a later read then reads another configuration. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S397 - `asm_component_list` over every level runs past its 50 s limit on a large assembly, and the late result is lost - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("two large assemblies read for a baseline", point 5; "six swept hoses in one part", point 5; "a shared bought
part redrawn", point 6), build `20261225-081247`. 68 s on 440 components (44 s on 388), 58 s on an assembly nested two deep, both with
`unconstrained`; 82 s with a name filter over a nested subassembly. With the full path to one part it answers.

Proposed: a probe of what costs the time (the constrained state of each, by the first two); then that read last or paged, or a longer limit. Local.
Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S398 - `asm_component_list {name:"<subassembly>/"}` without `allLevels` returns 0 and does not say why - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("two large assemblies read for a baseline", point 4; "two clamped
hoses as sweeps", point 2), build `20261225-081247`. The parameter's text gives that form for a subassembly's children.

Proposed: a name with a `/` turns `allLevels` on, or a warning names it. Small. Local. Not decided.
Test to start from: that call on an assembly with one subassembly (0 now, by the entries).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S399 - `sw_status` goes on listing preference restores as pending after SOLIDWORKS died and was started again - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("two large assemblies read for a baseline", point 1; "mates re-made
in an assembly with a turning part", point 7) and 2026-12-30 ("sheet parts of a large assembly mended", point 1), build `20261225-081247`. Two
(Integer 75, original 203; Integer 230, original 0) after SOLIDWORKS was lost in a `model_export_all`, through two new processes and many exports; one
(230) after a process ended by hand. Read by `vba_run`, both stood at their originals. Read in the code: `PreferenceJournal` replays the files of dead
server processes at an attach, not this server's own.

Proposed: this server's own pending entries checked at an attach to a new SOLIDWORKS: put back where the value is still the one it set, else dropped.
Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S400 - SOLIDWORKS' private memory grows over documents opened and closed and does not fall - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("two large assemblies read for a baseline", points 1, 8; "a panel of bought valves", point 7; "a shared
bought part redrawn", point 12) and 2026-12-30 ("sheet-metal parts made and redrawn", point 17; "sheet parts of a large assembly mended", point 7),
build `20261225-081247`. 1688 to 2988 MB over some 20 small files one at a time, none left open; 213 to 4618 MB over about 25 opens and closes, 4241
with nothing open; 5.3 GB 25 minutes after a start; 5.2 GB with 0.5 GB free, where it had to be ended. S60 (e) has 6.5 GB with no document open.
Whether it is SOLIDWORKS' own or references the server still holds is not known. Perhaps the same, its memory not read: `model_export_all` on about
120 components lost SOLIDWORKS after 163 s and 43 files. Ending the process leaves the open assembly's lock files behind (166 and 44), to be deleted
by hand.

Proposed: a probe: the same opens and closes by the server and by a bare client, the private bytes after each; then the references let go at
`doc_close`, or a usage line on when to restart. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S401 - `doc_open` of a large assembly opened and closed once before in the same SOLIDWORKS ran 12 minutes and did not end - OPEN 2026-12-30

Sorted out of the entry of 2026-12-30 ("sheet parts of a large assembly mended", point 1), build `20261225-081247`. One core busy throughout; on a
fresh SOLIDWORKS the same call took 14 s. `sw_status` told it well. Once. S308 is near it (a file opened again just after its close).

Proposed: a probe with S308's: the second open of one assembly, what the server still holds of the first. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S402 - SOLIDWORKS died on `doc_close` of a part opened `readOnly`, right after `appearance_list` and `model_info` - OPEN 2026-12-30

Sorted out of the entry of 2026-12-30 ("a read-only check of an assembly of some 570", point 3), build `20261225-081247`. `NOT_CONNECTED`, nothing
dirty. Once, not repeated. S304's cause (closed) is a lead, as for S308: COM objects of the closed document still held.

Proposed: a probe of that sequence, repeated. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S403 - Documents the server's own calls opened or loaded are refused as the user's by `doc_close` - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a panel of bought valves", point 6; "a shared bought part redrawn", point 5) and 2026-12-30 ("a read-only
check of an assembly of some 570", point 1; "a second read-only check of the same large", point 2; "some 130 shop drawings", point 12), build
`20261225-081247`. (a) A read-only assembly closed after its rebuild left the subassemblies it had loaded open and dirty, 20 documents; `doc_close`,
with `discard` too, refused them `NOT_OWNED`, though `sw_status` named this server's document as their loader. SOLIDWORKS was restarted. In the next
check the same close took them along, dirty ones too; the difference was not found. S230 (Waiting) lets the server close what it loaded, with one
known gap: a read that marks a loaded part changed leaves it refused, which may be this. (b) `doc_activate` on a subassembly the server had loaded
gives it a window of its own: it stays open after its parent and `doc_close` refuses it, with `allowEdit` too; saved, it closed. (c) `doc_open
{readOnly:true}` of a file already loaded as a component reads foreign and dirty, and closes only after its parent. (d) `vba_run` calls parts its own
macro opened "the user's".

Proposed: (a) a probe of which read or rebuild leaves the refusal, then S230's gap closed; (b) a window this server's `doc_activate` gave counts as
the server's. Local. Not decided.
Test to start from: an assembly opened read-only with a subassembly, `doc_rebuild {force:true}` and `asm_interference`, closed, then `doc_close` of
what is left (not run).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S404 - `doc_open` warns "file not found" and does not name the file - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("two clamped hoses as sweeps", point 6) and 2026-12-30 ("sheet-metal parts made and redrawn", point 5; "a
read-only check of an assembly of some 570", point 7; "the same shop drawings checked", point 5), build `20261225-081247`. Met in four entries. In one
all components resolved, `model_review` was clean, and a rebuild and a save did not clear it; read by a script, every part and appearance in use was
on disk, the missing ones only history, and three of them put back at their old paths did not clear it either. In another it was gone at the next open
after a save. S356's tool would read the paths; this is the warning's own text.

Proposed: the warning names the stored references that resolve nowhere, read as S211 reads them, or says that none in use is missing. Local. Not
decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S405 - `asm_component_move` of a fixed component, floated and fixed again, moves it in the active configuration only and does not say so - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-30 ("sheet-metal parts made and redrawn", point 4), build
`20261225-081247`. The other configuration keeps the old place, and there is no `configs` choice. S358 is the same silence in `asm_insert`; S224 (b)
wants the move in one call (`keepFixed`), which has to say it too.

Proposed: a line naming the configurations where the component stands elsewhere. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 4. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S406 - A reference axis on a cylinder that two configurations place differently stands where the first one's is, in an assembly showing the second - OPEN 2026-12-30

Sorted out of the entry of 2026-12-30 ("sheet-metal parts made and redrawn", point 10), build `20261225-081247`. Right in the part's own file in each
configuration; 19.5 off in the assembly. The mate to it was refused, rightly; one to the hole's face held. Whether SOLIDWORKS or the server's reading
puts it there is not known.

Proposed: a probe of the axis read in the assembly for each configuration. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 5. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S407 - `sketch_constrain` coincident to `{name:"origin"}` in an edge flange's profile sketch takes the model's origin, not the sketch's - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-30 ("sheet-metal parts made and redrawn", point 11), build
`20261225-081247`. 1.5 off, and the profile moved. A vertical dimension from the origin put it back. S96 is near it: the check does not cover it.

Proposed: the result names which origin it took and, where the sketch's lies elsewhere, warns. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S408 - `sketch_constrain` in a 3D sketch: a fixed segment leaves its ends free, a point needs its type given, and a fixed profile still reads `under` - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a hinged mechanism of six swinging parts", point 11; "two clamped hoses as sweeps", point 1; "a bent
bracket, a catch box", point 10), build `20261225-081247`. (a) `fix` on a 3D line or arc leaves its free end points under-defined, so the ends are
fixed too; a profile of fixed 3D segments still read `under` after a `fix` on all of them. (b) `fix` on a spline tangent to fixed lines over-defines,
with only its through-points fixed the sketch reads under-defined. (c) A point given by `at` needs `type:"sketch_point"` (S228, closed, for a 2D
sketch). (d) Coincident of a line with a reference axis is `VERIFY_FAILED`, a sketch point with the axis works. (e) `ref_plane` through three points
leaves its 3D sketch's points free, to be fixed in a second step.

Proposed: `fix` on a 3D segment fixes its ends too; `ref_plane` fixes the points it draws; (c) and (d) by the hint. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S409 - A drawing's dimension goes over to another edge after the model changes, with no word - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-30 ("sheet-metal parts made and redrawn", point 14), build
`20261225-081247`. Round holes of a part became open slots: a dimension in its flat view went to the slot on the other side (20 read 281) and another
moved across the sheet. Only the picture showed it. Deleting it moved a neighbour (warned).

Proposed: `drw_info` or `doc_rebuild` of a drawing names the dimensions whose value or attachment changed since the last save. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S410 - `material_set` of another material replaces an appearance set over it, and says nothing of it - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("a shared bought part redrawn", point 9) and 2026-12-30 ("sheet-metal
parts made and redrawn", point 15), build `20261225-081247`. Met by three sessions: a powder coat became polished steel, a matte rubber glossy. Once
it warned of the color it kept, not of the appearance. S335 (closed) leaves a color set over the material and warns; a library appearance is not in
it. S192 is the appearances' item.

Proposed: a library appearance set by hand kept as a color is, or named in a warning with the call that sets it again. Local. Not decided.
Test to start from: a part with a library appearance by `appearance_set`, `material_set` of another material, `appearance_list` (fails now by the
entries).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S411 - `appearance_list` stops at 60 looks with no way on, and leaves out lightweight parts; `appearance_set {clear}` acts in the active configuration only - OPEN 2026-12-30

Sorted out of the entries of 2026-12-29 ("a bent bracket, a catch box", point 12) and 2026-12-30 ("thirteen bought parts drawn", point 4), build
`20261225-081247`. Each subassembly had to be opened by itself. The last is a known gap of S335 (closed), whose warning names the other
configurations.

Proposed: an offset, or a filter by component; `configs:"all"` for `clear`. Local. Not decided.

Offered 2026-12-30 for the run of 2026-12-28 as a new option, not picked: stays Open.

### S412 - `config_table` leaves out, unsaid, a column that differs and the values an equation drives in configurations that are not active - OPEN 2026-12-30

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-29 ("a shared bought part redrawn", point 10) and 2026-12-30 ("a
read-only check of an assembly of some 570", point 4), build `20261225-081247`. (a) It does not read equation-driven dimensions of configurations that
are not active; S263 (closed) was the 0 it once gave. (b) Without columns it left out a component's `$CONFIGURATION@` column that differs between
configurations; asked for by name it reads.

Proposed: (a) and (b) said in a warning naming what was left out, or read. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S413 - `asm_mate_add` concentric between two reference axes fails with status 0, though its hint allows axes - OPEN 2026-12-30

Sorted out of the entry of 2026-12-29 ("a hinged mechanism of six swinging parts", point 3), build `20261225-081247`. Between round faces it works.

Proposed: a probe; then coincident named in the hint, which is what two axes take in SOLIDWORKS, if it holds. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 4. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S414 - A component pattern outlives `deleteChildren` when the component it patterned is deleted - OPEN 2026-12-30

Sorted out of the entry of 2026-12-29 ("a hinged mechanism of six swinging parts", point 19), build `20261225-081247`. The entry does not say what the
result listed.

Proposed: the pattern counted among the children, or named as left. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 4. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S415 - `body_move` with a rotation reports another axis than the one asked for and ends `VERIFY_FAILED` though the body stands right - OPEN 2026-12-30

Sorted out of the entry of 2026-12-30 ("thirteen bought parts drawn", point 1), build `20261225-081247`. A right result refused.

Proposed: a probe of the check for a rotation about an axis that is not the model's. Local. Not decided.
Test to start from: a box turned 90° about each axis in turn (not run).

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S416 - `material_list` finds nothing for "Silicone" though "Silicon Rubber" is there - OPEN 2026-12-30

Sorted out of the entry of 2026-12-29 ("a panel of bought valves", point 4), build `20261225-081247`. S97 (closed) made an empty result name the
databases read.

Proposed: with no match, the nearest names given. Small. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 3. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S417 - No read tells whether a bend goes up or down as a flat-pattern view shows it - OPEN 2026-12-30

Sorted out of the entry of 2026-12-30 ("some 130 shop drawings", point 6), build `20261225-081247`. The view can show either face, so a bend is up or
down by the view and not by the part: on symmetric blanks fifteen sheets had it swapped with every size right.

Proposed: `drw_info`, or the flat view's own result, gives each bend line's direction as the view shows it. A new field. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S418 - `drw_annotation_list {view:<sheet>}` gives 0 for notes that belong to a view, and says nothing - OPEN 2026-12-30

Sorted out of the entry of 2026-12-30 ("some 130 shop drawings", point 3), build `20261225-081247`. Notes made by `InsertNote` in a macro after
dimensions belonged to a view, so an edit looking for them on the sheet found nothing. By `vba_run`, select and `DeleteSelection2` did not remove
sheet notes either; the sheet was made anew.

Proposed: with none on the sheet, the views that hold notes named. Small. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S419 - A reference with both `where` and `at` is refused as ambiguous, though `at` alone resolves - OPEN 2026-12-30

Sorted out of the entry of 2026-12-30 ("the same shop drawings checked", point 4), build `20261225-081247`. Met in `drw_dimension_add`, 52 matches.

Proposed: `at` picks the nearest among what `where` matches, or the refusal says to give one of the two. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 1. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

### S420 - `vba_run`: a missing `.swb` hangs SOLIDWORKS, and traps its text does not name - OPEN 2026-12-30

Sorted out of the entry of 2026-12-30 ("some 130 shop drawings", points 10, 11), build `20261225-081247`. Beside S214 (Waiting). (a) `RunMacro2` on a
`.swb` that is not there hangs SOLIDWORKS until it is ended, the call then reading `NOT_CONNECTED`. (b) `MathUtility.CreatePoint` gives the origin
whatever is passed, while the same code in a nested macro works; silhouette edges can not be used (their curve calls fail late bound); a variable
`mid`, or `p` beside a Sub `P`, fails as "probably a syntax error" with no line; `Line Input` reads a file with LF alone as one line, and the macro
then draws nothing and answers True; a file number left open by a failed run gives "55: File already open", cured by `FreeFile`; numbers print with
the system's decimal comma; `SetName2` does not rename a section view, `EditDelete` does not remove centre marks.

Proposed: (a) a script that names a macro file which is not there refused before the run; (b) a usage list in the docs `sw_help` gives, the tool's own
text being at its budget. Local. Not decided.

Decided 2026-12-30 by the owner: taken into the run of 2026-12-28, in group 2. Decided 2026-12-30 in the plan, not the owner: the form its step there
gives, because it is the smallest that makes the result true or gives what was missing (`## Run 2026-12-28`).

## Waiting

### S194 - `asm_interference` lists overlaps with a body hidden in its part and does not say it is hidden - BUILT 2026-12-20, proof: the first session that meets a body hidden in its part

Sorted out of the entries of 2026-12-03 ("a sloped printed cover part", point 5; "a printed
sloped cover edited", point 5), build `20261130-090728`. Two of 3 164 mm³ of overlaps, and in a
13-component assembly about 30 of 40 pairs, were with a body hidden in its part; nothing said
so. Telling the real pairs apart took `face_list {component, near, withinMm}` at the overlap's
centre (it named the body) and the part's `body_list` (`hidden: true`).

Proposed by the sessions: a `hidden` flag per pair. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 7: a `hidden` flag per pair (`## Run 2026-11-27`).
Met again 2026-12-09 and 12-10 (findings 2026-12-09, "a printed part's outline cut short",
point 1; 2026-12-10, "a subassembly raised on a new support", point 1), build
`20261130-090728`: overlaps of a hidden body listed with no word that it is hidden (3 pairs, 7
909.2 mm³; 21 of 27 pairs, up to 98 005 mm³ a pair), told apart by `face_list {component,
near}` or by `body_list` boxes mapped by hand. The other way (2026-12-09, "four subassemblies
placed", point 5): a nested component hidden by `asm_component_set {visible:false}` was left
out of the pairs, though it overlaps a visible part almost wholly, and the result does not say
hidden components were skipped.
Met again 2026-12-15 (findings 2026-12-15, "a read-only check of a large assembly", points 5 and
15), build `20261214-135811`, on hidden components: 67 pairs, and 36 of 121, all against
components the user had hidden on purpose, unmarked, filtered by hand from 40 000 characters.
The step's `hidden` covers a hidden component too.

Decided 2026-12-18 in the plan, not the owner: the step of the run of 2026-11-27, group 5, as
its step there says: `hidden` per pair, a hidden component marked as well as a hidden body, one
left out because hidden said, the check line counting them (`## Run 2026-11-27`).
Cause: SOLIDWORKS lists an overlap of a body hidden in its part like any other, and
`IInterference` does not say which body it came from; a component hidden in the assembly is
listed too (so is one hidden inside a subassembly, probed 2026-12-18), also with no word. A hidden
body or component is left out only when the session's own "ignore hidden bodies" option of
SOLIDWORKS' Interference Detection page is on, which the server read as it found it, so the same
call listed them in one session and left them out in another, unsaid.
Decided 2026-12-18 by the run, not the owner: the server sets `IgnoreHiddenBodies` off for the
check and restores it, and a check line says when the session had it on, because a result that
leaves out overlaps with something hidden by a setting the caller cannot see is not true, and
marked pairs let the caller filter them out.
Decided 2026-12-18 by the run, not the owner: which pairs hold a body hidden in its part is read
by running the detection a second time with the option on and taking the pairs it does not list
(same components, same volume to 1e-6) as hidden, and only when a component of a pair is a part
with a hidden solid body (`IPartDoc.GetBodies2` all against visible), because `IInterference`
names no body, the second run costs the detection's time again and an assembly with no hidden
body should not pay it, and a pair of a part with hidden bodies that overlaps a visible body
too reads `hidden` as long as the hidden one adds volume.
Decided 2026-12-18 by the run, not the owner: `hidden` is `true` or absent on a pair (`bool?`), and
the check line ends "; hidden: true on N (a body hidden in its part, or a component hidden in
the assembly)" over the pairs given (`rows` and `withOthers`), absent at 0, because absence
costs a result without hidden things no extra field, and a field costs the catalog nothing.
Decided 2026-12-18 by the run, not the owner: no description changed ("Returns each interfering
pair with its overlap volume mm³ and center"), because the catalog is at its byte budget and
the check line and the field name say it where it matters.
Fix: `asm_interference` (`AssemblyService.Interference`) sets `IgnoreHiddenBodies` false (restored
in the `finally` beside the other options), collects the pairs, runs the detection again with it
on when a pair's part has a hidden body, and gives each pair `Hidden` (new on `AsmInterference`)
when a component of it, or a subassembly above it (`HiddenInAssembly`, with `ParentOf`), is
hidden in the assembly, or the second run does not list it (`AsmMath.PairKey`, `SameVolume`,
new). `AsmMath.InterferenceLine` takes the count. `TestHooks.HideLastBodyRawAsync` and
`SetIgnoreHiddenBodiesRawAsync` (no tool hides a body or reads that option).
Test before: `AssemblyLiveTests.Interference_says_which_pairs_hold_a_body_hidden_in_its_part`
(a part of two bodies, the second hidden, a cube in it and a cube over the visible one),
failed: "s194P_370de9-1 / s194Q_370de9-1 lies in a body hidden in its part, no word of it:
{... "interferences":[{"components":["s194P_370de9-1","s194Q_370de9-1"],"volumeMm3":8000,
"centerMm":[40,0,0]},{... "volumeMm3":2000 ...}], "checks":["SOLIDWORKS listed 2 pair(s): 2
overlapping" ...]}". The component case (a cube hidden in the assembly, 3 pairs; the same hidden
in a subassembly) probed on the code before: every pair listed, none marked.
Tests after: those two (`Interference_says_which_pairs_hold_a_body_hidden_in_its_part`, which
also sets SOLIDWORKS' option on and reads the pair marked with the check line naming the
option; `Interference_says_which_pairs_hold_a_component_hidden_in_the_assembly`, a top-level
cube and one inside a subassembly) and the live tests that call `asm_interference`
(`AssemblyLiveTests` 11, `HardwareLiveTests` 1) 14/14; unit tests 384/384 (one new, on the check
line, `PairKey`, `SameVolume`); `check_repo` ok. Not run: `--check-catalog` and the catalog
test (no description changed).
Made stricter: a pair with a body hidden in its part or a component hidden in the assembly
says so, where it read like any other; an overlap left out because the session's "ignore
hidden bodies" was on is listed and marked, where it vanished unsaid.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.
Checked 2026-12-20 by the run's check (the scenario test of build `20261220-020103`, findings
2026-12-20, points 1 and 6): a component hidden at the top level and inside a subassembly
marked `hidden: true` (the top-level cube's two pairs, the check line counting 2; the nested
one's pair in a filtered call); the hidden body not reached (no tool hides one, `vba_run` off).
Decided 2026-12-20 by the run, not the owner: the proof moved to the first session that meets
a body hidden in its part, because no tool hides a body and the check could not bring the
item's own case on (as S89's and S118's proofs were moved); the live test
`Interference_says_which_pairs_hold_a_body_hidden_in_its_part` holds it meanwhile.
Checked 2026-12-28 by a working session (findings 2026-12-28, "fixed components moved out", point 3), build `20261225-081247`: 136 pairs, all with a hidden body on
one side. The entry does not say whether they carried `hidden: true`, so it is not the proof.

### S273 - S150 (a): a leftover `SLDWORKS.exe` of a closed SOLIDWORKS, windowless and out of the running object table, read as "may still be starting" - BUILT 2026-12-20, proof: the first session that meets a leftover SLDWORKS.exe out of the running object table

S150 (a), split out of S150 (which stays Open for (b)) in the run of 2026-11-27, group 6.
After the owner closed SOLIDWORKS (or its window, or `CloseMainWindow` was sent), the one
`SLDWORKS.exe` stayed: started hours before from its exe (no `-Embedding`), no main window, a
30 MB working set, `Responding: True`, out of the running object table. `sw_status` and
`sw_connect` gave `NOT_CONNECTED: ... it may still be starting, or it runs with different
privileges`, for 35 min and more (2026-11-25, 12-08, 12-11, 12-12), and sessions waited. An
empty `MainWindowTitle` is no sign alone: a fresh SOLIDWORKS read it empty for 170 s with its
top-level window already listed by `EnumWindows`.
Cause: `SessionNotes.Unreachable` looked at no process state but `-Embedding` (S89) and, since
S231, a marker of an instance reached before; any other process out of the table was "may
still be starting", whatever its age and window.
Decided 2026-12-20 by the run, not the owner: the rule reads a visible top-level window of the
process by `EnumWindows` (`IsWindowVisible`), not `MainWindowHandle` or its title, and the age
from its start time, 3 minutes or more; the working set is named in the message, not a
condition, because a fresh SOLIDWORKS shows its window (the splash first) within seconds while
its title stays empty for minutes, and a working set has no threshold the item settles.
Decided 2026-12-20 by the run, not the owner: the rule holds for the one `SLDWORKS.exe` only;
with two or more, or a start time that can't be read, the message stays as it was, because
which of two is the leftover is S150 (b)'s and an unread age is no evidence.
Decided 2026-12-20 by the run, not the owner: a windowless process that a server reached
before is named a leftover rather than S231's "left the table" (whose hint sends the user to
save from SOLIDWORKS' own window), because a windowless process has no window to save from;
this narrows S231's "the age and window rules stay theirs, for an instance never reached". The
`-Embedding` case (S89) keeps its own message, which already says to end a windowless one.
Decided 2026-12-20 by the run, not the owner: `SessionNotes.Lost` (a call that lost the
instance) is left as S231 made it, because the leftover is met on the calls after it, which go
through `Unreachable`, and a process whose window just closed may still be exiting.
Fix: `SwProcessLook(Pid, Started, HasVisibleWindow, WorkingSetBytes)` (new, in
`SessionNotes.cs`), read by `SessionNotes.Look(pid)` (`HasVisibleWindow` by `EnumWindows`,
`Process.WorkingSet64`). `SessionNotes.Unreachable` takes `only` and `now` (plain inputs, for
S189 to extend) and, after the `-Embedding` case and before the reached one, answers
`NOT_CONNECTED` "SOLIDWORKS is running (pid …) but can't be reached over COM: it is a leftover
of a closed SOLIDWORKS: no window, started 2026-11-25 14:40 (4 h ago), working set 30 MB. It
does not come back by waiting or by sw_connect.", hint "Ask the user to end SLDWORKS.exe (pid
…) and start SOLIDWORKS from its exe, then call sw_connect." (`SessionNotes.LeftoverAge` 3
min). `SwSession.Attach` passes `Look` of the one process. `docs/DESIGN.md` §3.3.
Test before: `SessionNoteTests`, the new cases with `only` and `now` added to `Unreachable`
but not read, 5 of 40 failed:
`A_windowless_SOLIDWORKS_hours_old_out_of_the_table_is_a_leftover_never_still_starting`
"Assert.Contains() Failure: Sub-string not found, String: "SOLIDWORKS is running (pid 5148) but
can't be reac"···, Not found: "leftover of a closed SOLIDWORKS"" (the "may still be starting"
text); `A_windowless_SOLIDWORKS_is_a_leftover_from_3_minutes_on` (180 s, 600 s);
`A_leftover_a_server_reached_before_has_no_window_to_save_from`;
`A_leftover_of_unread_working_set_is_named_without_it`. The 30 s case passed before as after
("may still be starting", the guard). Not made live: no outside client can take an instance out
of the running object table (S231).
Tests after: `SessionNoteTests` 40/40 (12 new: the 4 h and 30 s cases, 179/180/600 s, a
visible window, an unknown start, two processes, reached before, no working set, `-Embedding`,
a gone process has no window); unit tests 414/414; the live tests that call `Attach`,
`M0LiveTests` `Connect_reports_the_revision`,
`Connect_says_whether_it_found_the_same_SOLIDWORKS_process_as_before`,
`Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid`, 3/3; `check_repo` ok.
Probed: `SessionNotes.Look` of the running SOLIDWORKS read `HasVisibleWindow` true (263 MB),
of a shell with a hidden console false. Not run: `--check-catalog` and the catalog test (no
description changed).
Made stricter: none; a windowless process out of the table 3 minutes or more is named a
leftover where it read "may still be starting".
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.
Checked 2026-12-20 by the run's check (the scenario test of build `20261220-085932`, findings 2026-12-20, point 7): `sw_status` attached in the normal state, one SOLIDWORKS with its window; a leftover process out of the running object table not reached (not made).
Decided 2026-12-20 by the run, not the owner: the proof moved to the first session that meets a leftover `SLDWORKS.exe` out of the running object table, because the check could not bring the item's own case on (as S89's and S194's proofs were moved); its unit tests in the build, `SessionNoteTests` (the leftover cases: 4 h and 30 s, 179/180/600 s, reached before, two processes, an unknown start), hold it meanwhile.

### S278 - S177 (a) and (b): a read sent beside another call was dropped `BUSY` after 20 s, and the message's two times disagreed - BUILT 2026-12-20, proof: the first session that sends a read beside another call

S177 (a) and (b), split out of S177 (which stays Open for (c), on S151's step) in the run of
2026-11-27, group 6. Findings of 2026-11-27 to 2026-12-19 (S177's record, about thirty entries),
builds `20261127-085502` to `20261218-122110`: a call sent beside another, or queued by the client
while one ran, waited 20 s and was dropped `BUSY`, read-only ones too (six or seven `sketch_info`
in one turn, three `face_list`, `equation_list`, four reads of five once, about 30 in one run of
four days), each a retry. Once the message read "running for 3 s" against the 20 s waited.
Decided 2026-12-05 by the owner: a `ReadOnly` tool's call waits up to 120 s for its turn, a write
20 s, the `BUSY` message reading the blocker's time right (`## Run 2026-11-27`, group 6).
Cause: `StaDispatcher.InvokeAsync` gave every call the same queue wait, `MaxQueueWait`
(`SWMCP_QUEUE_WAIT_S`, 20 s), and its `BUSY` text named only the call running when the wait ran
out: one that started after this call was queued ran for less than the wait, as the calls ahead
of it took the rest.
Fix: `StaDispatcher.ReadOperations` (the tools whose attribute says `ReadOnly`, 30, set by
`ServerSetup` from `Toolsets.Catalog`) wait `ReadQueueWait`, 120 s, or `MaxQueueWait` if longer
(`QueueWaitFor`); every other call keeps `MaxQueueWait`; `RunOptions.QueueWait` sets one call's
wait. Each call keeps the calls ahead of it when queued (the one running and the queue, read
under a lock, let go once it starts); its `BUSY` message adds them when the one running started
after it was queued or more than one was ahead: "... because 'second' (running for 1 s) is still
in progress; the calls ahead of it when it was queued: 'first' (ran 1 s), 'second' (running),
'third' (still queued)." Behind the one call running it reads as before. README's and
`docs/DESIGN.md`'s `SWMCP_QUEUE_WAIT_S` rows and DESIGN's *Queue and timeouts* say so. No tool
description changed.
Decided 2026-12-20 by the run, not the owner: `sw_status` keeps the write's 20 s wait, not a
read's 120 s, because it answers in part while SOLIDWORKS is busy (S276, its own 15 s limit) and
would otherwise hold its answer up to 120 s behind a call that started under 2 s before it.
Decided 2026-12-20 by the run, not the owner: no new variable for the read wait; it is 120 s, or
`SWMCP_QUEUE_WAIT_S` when that is set longer, because the owner's choice names 120 s and a
setting raised for writes should not leave reads shorter.
Decided 2026-12-20 by the run, not the owner: `DispatcherTests`' two older checks of `Last` wait up
to 2 s for the STA thread to write it, because the call's result is handed back before `Last` is
written (an ordering in place before this change), and with the new tests run before them
`Exceptions_propagate_and_are_recorded` read "running" where "failed" was due.
Test before: `DispatcherTests.A_read_waits_for_its_turn_past_the_write_wait_and_a_write_is_dropped_at_20_s`
(the default waits, a 25 s blocker, a `face_list` and a `feature_fillet` queued behind it), the
properties added first with no effect, failed: "'face_list' could not start within 20 s because
'feature_extrude' (running for 20 s) is still in progress." (both `BUSY`).
`DispatcherTests.BUSY_names_the_calls_queued_ahead_when_the_one_running_started_after_it` (three
calls ahead, the first let go after 1 s, a 2 s wait) failed: "'mine' could not start within 2 s
because 'second' (running for 1 s) is still in progress." with no 'first' in it.
Tests after: the two, `DispatcherTests.A_read_waits_at_least_the_write_wait` and
`BUSY_behind_the_one_call_running_reads_as_before`, new; unit tests 478/478 (`DispatcherTests`
11); `ContractTests` 10/10 with `A_ReadOnly_tool_waits_120_s_for_its_turn_and_a_write_20_s` (the
server's session: as many read operations as `ReadOnly` tools, 120 s for five reads, 20 s for four
writes), the catalog test among them; live, 5/5: `M0LiveTests`
`Status_lists_the_server_s_and_the_unsaved_documents_and_counts_the_rest`,
`Status_gives_a_failed_call_s_error_code_not_its_text`,
`A_call_holds_CommandInProgress_for_its_length_and_gives_it_back`,
`A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`, `Box_extrude_matches_the_oracle`
(the first, third and fifth again, 3/3, after dropped calls were left out of the calls ahead);
`check_repo` ok.
Made stricter: none; a read waits longer, a write as before.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.
Checked 2026-12-20 by the run's check (the scenario test of build `20261220-085932`, findings 2026-12-20, points 7 and 8): none of the 123 calls was dropped `BUSY`; a read sent beside another call not reached (the check's client sends one call at a time).
Decided 2026-12-20 by the run, not the owner: the proof moved to the first session that sends a read beside another call, because the check's client sends one call at a time (as S89's and S194's proofs were moved); its unit tests in the build, `DispatcherTests.A_read_waits_for_its_turn_past_the_write_wait_and_a_write_is_dropped_at_20_s`, `BUSY_names_the_calls_queued_ahead_when_the_one_running_started_after_it`, `A_read_waits_at_least_the_write_wait` and `BUSY_behind_the_one_call_running_reads_as_before`, and `ContractTests.A_ReadOnly_tool_waits_120_s_for_its_turn_and_a_write_20_s`, hold it meanwhile.
Held 2026-12-30, in part: working sessions (findings 2026-12-29, "a read-only check of a large assembly, and flat sheets", point 7; 2026-12-30,
"sheet-metal parts made and redrawn", point 9; "sheet parts of a large assembly mended", point 5; "a second read-only check of the same large", point
3), build `20261225-081247`: reads sent beside `asm_interference` calls waited 120 s for their turn, not 20. That the wait is not enough there is
S396. Left: the `BUSY` message's times, which no entry gives.

### S236 - A call on a document loaded only as a component of an open assembly never completes, and `sw_status` reads it as running - BUILT 2026-12-20, proof: the first session that meets a call past its limit


Sorted out of the entry of 2026-12-11 ("a large assembly opened read-only to read component
positions", point 3), build `20261130-090728`; S188 (a call that outlives its caller) nearby.
With 1.6 GB free of 7.5, `feature_list {doc:<path of a part loaded only as a component>}` ran
past its 50 s limit; `sw_status` went on reading it as running (175 s, then 194 s) while
SOLIDWORKS' CPU time stood still and `dialog_list` showed none. It never completed; the
instance (this session's, nothing dirty) was restarted.

Proposed by the session: a path that names a document open only as a component is refused, or
opened read-only first; a running call whose SOLIDWORKS stays idle past its limit is reported
as hung by `sw_status`. Local. Not decided.
A line 2026-12-15 (findings 2026-12-15, "a read-only check of a large assembly", point 10),
build `20261214-135811`: `sw_status`'s `runningOperation` read 121, 124, 130 and 142 s across
several minutes of real time, as if the counter advanced only when polled.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 6. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

Probed 2026-12-20 on 2023 SP3 in the run of 2026-11-27, group 6: a part saved and closed, an
assembly holding it saved, closed and opened read-only, so the part is loaded only as its
component with no window; `feature_list {doc}` by the part's full path, its file name and its
handle each answered with its rows, under 20 s, the assembly still the active document (10.6 s for
the test). The first case no longer hangs since S238 (closed): not reproduced, the test kept as a
guard. An idle SOLIDWORKS used 0.03 s of CPU in 30 s (0.1 %).
Cause (the second case): the running call's seconds were already the clock's (now against its
start); what made the line of 2026-12-15 read 121 to 142 s over minutes is not found. Nothing read
SOLIDWORKS' CPU, so a call past its limit read "running" whether SOLIDWORKS worked on it or not.
Fix: `StaDispatcher` reads SOLIDWORKS' CPU time (`CpuProbe`, set by `SwSession`) once, at the limit
while the caller waits for it, else at the first read of `Current` past it; `OperationSnapshot`
gives the limit and that reading. `SessionNotes.Running` words `runningOperation` for `sw_status`
and `dialog_list`: `<tool> (<s> s, started HH:mm:ss)`, past the limit `; past its 50 s limit,
SOLIDWORKS used 0.03 s of CPU in the last 125 s: hung)`. Hung: no dialog up, 30 s or more since the
reading (`HungAfter`), and SOLIDWORKS' CPU under 0.5 % of that time (`IdleCpuShare`); `sw_status`'s
note then says the call is unlikely to complete, that calls stay `BUSY` behind it, and to ask the
user before ending SOLIDWORKS.
Decided 2026-12-20 by the run, not the owner: a `doc` naming a document loaded only as a component
is left as it is, neither activated nor refused, because the probe found the read answering by its
path, file name and handle with the active document kept; what hung in the finding's session (1.6
GB free of 7.5, before S238) is not made live, and the test guards the case.
Decided 2026-12-20 by the run, not the owner: hung is 30 s or more past the limit by the clock, no
dialog up, and SOLIDWORKS' CPU under 0.5 % of a core in that time, read at the limit and at the
poll, because an idle SOLIDWORKS uses 0.1 % and one that computes about a core; a SOLIDWORKS that
waits on paging also uses little CPU, which `sw_status`'s low-memory warning (S275) names beside it.
Decided 2026-12-20 by the run, not the owner: `runningOperation` gives the call's start as a local
clock time, because its seconds were read as moving only when polled; with the start beside them a
reader can check them against the clock.
Test before: unit `DispatcherTests.A_call_past_its_limit_has_SOLIDWORKS_CPU_read_at_the_limit_and_its_time_from_the_clock`,
`A_call_within_its_limit_has_no_CPU_read` and five `SessionNoteTests` on the rule (the finding's
case: 50 s limit, read at 175 s, 0.03 s of CPU since: hung) failed to build on the code before:
24 errors, "'StaDispatcher' does not contain a definition for 'CpuProbe'", "'OperationSnapshot'
does not contain a definition for 'LimitS'", "The type or namespace name 'CpuSample' could not be
found". Live `AssemblyLiveTests.A_read_on_a_part_loaded_only_as_a_component_answers_by_its_path`
passed on the code before (the probe above).
Tests after: unit tests 487/487; live 12/12: `M0LiveTests.Status_reads_a_call_past_its_limit_as_hung_when_SOLIDWORKS_idles_and_not_when_it_computes`
(new: `vba_run` with a 5 s limit waiting on a hidden 40 s ping reads `: hung)` with the note 33 s
past it, a 40 s loop reads its CPU and no hung; 83.5 s), the guard above, and `M0LiveTests`
`A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`,
`Status_gives_a_failed_call_s_error_code_not_its_text`,
`Status_gives_free_memory_and_the_SOLIDWORKS_working_set_and_private_bytes`,
`Status_gives_the_attached_process_and_lists_another_SLDWORKS_exe_beside_it`,
`Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid`,
`Status_names_the_commit_the_server_was_built_from`,
`Status_lists_the_server_s_and_the_unsaved_documents_and_counts_the_rest`,
`Dirty_reads_unsaved_changes_made_through_another_process`, `Connect_reports_the_revision`,
`A_call_holds_CommandInProgress_for_its_length_and_gives_it_back`; `check_repo` ok. Not run:
`--check-catalog` and the catalog test (no description changed);
`Launch_starts_a_SOLIDWORKS_that_any_later_process_reaches` (reads only `dialog_list`'s dialogs).
Made stricter: none; nothing is refused that was taken. `runningOperation` reads
`<tool> (<s> s, started HH:mm:ss…)` where it read `<tool> (<s> s)`.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.
Checked 2026-12-20 by the run's check (the scenario test of build `20261220-085932`, findings 2026-12-20, points 7 and 8): no call ran past its limit, and `sw_status` never ran beside another call (the check's client sends one call at a time), so `runningOperation` and the hung rule were not seen; the read by a component's path not in the check, its guard `AssemblyLiveTests.A_read_on_a_part_loaded_only_as_a_component_answers_by_its_path` passed in the group's live tests.
Decided 2026-12-20 by the run, not the owner: the proof moved to the first session that meets a call past its limit with a `sw_status` beside it, because the check's client sends one call at a time (as S89's and S194's proofs were moved); its unit tests in the build, `DispatcherTests.A_call_past_its_limit_has_SOLIDWORKS_CPU_read_at_the_limit_and_its_time_from_the_clock`, `A_call_within_its_limit_has_no_CPU_read` and the five `SessionNoteTests` on the hung rule, and the live `M0LiveTests.Status_reads_a_call_past_its_limit_as_hung_when_SOLIDWORKS_idles_and_not_when_it_computes`, hold it meanwhile.

### S240 - A `TIMEOUT` names a window that is no dialog: no title, texts "Title / Description / Button1 / Button2" - BUILT 2026-12-20, proof: the first session that meets a window with no title and no button

Sorted out of the entry of 2026-12-17 ("scenario test of S238"), point 8, build
`20261217-164952`. A `face_list` past its 50 s limit answered `TIMEOUT` with "Dialogs seen: '':
"Title / Description / Button1 / Button2" [buttons: ]" and the hint to check for a blocking
dialog. The window has no title, no button and placeholder texts; the call completed with
nothing answered, so it did not block. The text is built in `OperationContext.cs`.

Proposed: a window with no title and no button is left out of "Dialogs seen". Local. Not
decided.
Met again 2026-12-13 and 12-16 (findings 2026-12-13, "a printed part's twelve features", point
3; 2026-12-16, "a turned and drilled tube", point 3), builds `20261130-090728` and
`20261214-135811`: the same window in `sw_status`'s note, `dialog_list` right after listing
none, and once listed right after a launch.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 6. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Cause: `OperationContext.DescribeSeenDialogs` named every window the watchdog recorded, and the
watchdog records every visible top-level window of the SOLIDWORKS process that no rule answers. A
window with no title, no button and the texts "Title / Description / Button1 / Button2" is no dialog
(the call it came with completed with nothing answered), yet it was named in a `TIMEOUT`'s "Dialogs
seen" and in `sw_status`'s note of the call.
`sw_status` reads the same window by another road: `SwSession.ListDialogs` (`Dialogs.List`) fed its
`dialogs` rows and, through `dialogUp`, S236's hung rule, so the window also made `sw_status` and
`dialog_list` list a dialog and kept a call that hung from reading "hung"; the same list is the
"Visible:" text of the `DIALOG_BLOCKING` refusal.
Fix: `DialogInfo.IsPlaceholder` (blank title, no button) and `Dialogs.Named` drop such windows;
`DescribeSeenDialogs` (a `TIMEOUT`'s "Dialogs seen") and `SwSession.ListDialogs` (`sw_status`'s
`dialogs`, `dialog_list`, the hung rule's `dialogUp`, the refusal's "Visible:") use them. A window
with a title or a button is named as before; nothing is said when only such windows were seen.
Decided 2026-12-20 by the run, not the owner: the rule is in `SwSession.ListDialogs`, so `dialog_list`
drops the window too, because it is the one list `sw_status` and `dialog_list` share and the finding
reports the window in both; `Dialogs.List`, the watchdog, `BlockingDialogProbe` and `dialog_respond`
are left as they are (the window has no button to press, and a modal dialog is told by the main
window being disabled).
Test before: unit `SeenDialogsTests.A_window_with_no_title_and_no_button_is_left_out_beside_a_real_dialog`
failed: "Assert.DoesNotContain() Failure: Sub-string found ... Found: "Button1"", and
`Only_such_windows_seen_leave_no_Dialogs_seen_text` failed: "Expected: "" Actual: " Dialogs seen: '':
"Title / Description / Button1 "···".
Test before for the second road: `SeenDialogsTests.The_dialogs_sw_status_and_dialog_list_read_leave_out_such_a_window`
did not build on the code before: "'Dialogs' does not contain a definition for 'Named'", "'DialogInfo'
does not contain a definition for 'IsPlaceholder'".
Tests after: `SeenDialogsTests` 5/5 (with the two guards: a title with no button and a button with
no title are still named); unit tests 492/492 (`SessionNoteTests` and `DispatcherTests` among
them); `check_repo` ok; Core builds. Not run: live tests (the rule is in an interop-free function,
as the plan says offline; the window itself was not made live, so `SwSession.ListDialogs`'s use of it is read, not run), `--check-catalog` (no description changed).
Made stricter: none; a `TIMEOUT` names fewer windows, never one that has a title or a button.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.
Checked 2026-12-20 by the run's check (the scenario test of build `20261220-085932`, findings 2026-12-20, points 1 and 7): `dialog_list` empty with nothing up; the untitled window not reached (it did not come up).
Decided 2026-12-20 by the run, not the owner: the proof moved to the first session that meets a window with no title and no button, because the window cannot be brought up at will (as S89's and S194's proofs were moved); its unit tests in the build, `SeenDialogsTests` (5, with the two guards), hold it meanwhile.

### S280 - S188 (a): a cancelled `sw_connect {launch:true}` still started SOLIDWORKS, `recentOps` "completed (after the caller gave up)" - BUILT 2026-12-20, proof: the first session that cancels a call before its work runs

S188 (a), split out of S188 (which stays Open for (b), on its step) in the run of 2026-11-27,
group 6. Sorted out of the entry of 2026-12-01 ("a vendor STEP assembly imported, one nested
part swapped", point 2), build `20261130-090728`: `sw_connect {launch:true}` was rejected by the
user mid-call; the next `sw_status` showed SOLIDWORKS started that second and `recentOps`
"completed (after the caller gave up)", `succeeded: true`.
Decided 2026-12-05 in the plan, not the owner: `sw_connect` starts nothing once its caller is
gone (`## Run 2026-11-27`).
Cause: nothing acted on the call's cancellation before the start. The dispatcher marks a call
started, so a cancel no longer drops it from the queue, before it takes the machine-wide lock
`Local\solidworks-mcp-com`, which it waits for up to the queue wait while another server process
holds it; a cancel in that wait abandoned the call for its caller, and its work then ran,
`sw_connect`'s start of SOLIDWORKS with it. Inside the work `SwSession.Attach` went from its
checks to `Launch` with no look at the caller.
Fix: `OperationContext.CallerToken` (the request's token, set by `StaDispatcher.InvokeAsync`) and
`CallerGone`. The dispatcher, the lock taken, fails a call whose caller cancelled instead of
running its work ("Not run: its caller gave up while it waited for its turn.", `recentOps`
"failed (after the caller gave up)"). `SwSession.Attach` takes the caller's token, from
`sw_connect` and from every call (`RunAsync`, for `SWMCP_AUTO_LAUNCH`'s first attach), and right
before `Launch` throws "SOLIDWORKS was not started: the call's caller gave up before the start."
instead of starting it. `docs/DESIGN.md` *Cancellation*. No tool description changed.
Not covered: a cancel after the start, while `Launch` waits up to 180 s for SOLIDWORKS' startup,
leaves it running and `recentOps` reading as before; S188 records it, the owner's choice.
Decided 2026-12-20 by the run, not the owner: the dispatcher's check covers every call, not
`sw_connect` alone, because a call cancelled before its work ran would otherwise run for no one
whatever its tool (as `BUSY`'s "never runs later" already holds for a call dropped from the
queue), and the wait for the lock is the one window a cancel can fall in before `sw_connect`'s
start; it reads the caller's cancellation only, not a `TIMEOUT`, whose caller was told the call
may still complete.
Decided 2026-12-20 by the run, not the owner: tested offline through the dispatcher, not live,
because with SOLIDWORKS running `sw_connect {launch:true}` only attaches, and reaching the start
live means ending SOLIDWORKS and, on the code before, starting it by `sw_connect` (S89).
Test before: unit `DispatcherTests.A_call_whose_caller_gave_up_while_it_waited_for_the_lock_never_runs`
(the lock held by another thread, the call started, its token cancelled, the lock let go) failed:
"the work ran for a caller that was gone; recentOps read 'completed (after the caller gave up)'".
Tests after: it and `DispatcherTests.A_running_call_reads_that_its_caller_gave_up` (new:
`CallerGone` false while the caller waits, true once it cancelled, false with no token; its work
let go only once the caller's cancel was seen, after it read the result once in four runs);
`DispatcherTests` 15/15 four times; unit tests 494/494; live 7/7: `M0LiveTests`
`Connect_reports_the_revision`, `A_call_holds_CommandInProgress_for_its_length_and_gives_it_back`,
`Box_extrude_matches_the_oracle`, `Status_gives_a_failed_call_s_error_code_not_its_text`,
`A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`,
`Status_reads_a_call_past_its_limit_as_hung_when_SOLIDWORKS_idles_and_not_when_it_computes`,
`Status_lists_the_server_s_and_the_unsaved_documents_and_counts_the_rest`; `check_repo` ok. Not
run: `Launch_starts_a_SOLIDWORKS_that_any_later_process_reaches` (it ends SOLIDWORKS and starts
it by `sw_connect`), `--check-catalog` and the catalog test (no description changed).
Made stricter: a call whose caller cancelled while it waited for the lock is not run (was: run
with no one waiting for it).
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.
Checked 2026-12-20 by the run's check (the scenario test of build `20261220-085932`, findings 2026-12-20, points 1 and 7): every `recentOps` row read `completed` or `failed` with its code; a cancelled call not reached (the check's client cannot cancel a call).
Decided 2026-12-20 by the run, not the owner: the proof moved to the first session whose client cancels a call waiting for its turn, or a `sw_connect {launch:true}`, because the check's client cannot cancel (as S89's and S194's proofs were moved); its unit tests in the build, `DispatcherTests.A_call_whose_caller_gave_up_while_it_waited_for_the_lock_never_runs` and `A_running_call_reads_that_its_caller_gave_up`, hold it meanwhile.

### S288 - S284's metre warning counts angle properties in radians as metres, and `weldment_member` lists cut-list folder names in metres with no word - BUILT 2026-12-21, proof: the first session that meets S284's metre state

**Results worded wrong.** Sorted out of the entry of 2026-12-21 (the scenario test of group 7,
build `20261221-040058`), point 13. In S284's own state, met live (a SOLIDWORKS process about
7 min old): `model_cut_list`'s warning "12 name(s) or value(s) read in metres with 16 decimals
..." counts ANGLE1 and ANGLE2 ("0,7853981633974482", 45° in radians; "0,0000000000000069") as
metres; `weldment_member` (square tube 20 x 20 x 2, two members) listed its new cut-list folders
"TUBE, SQUARE 0,0200000000000000 X 0,0200000000000000 X 0,0020000000000000<1>" with no word, so
the first call that shows the state says nothing of it. Bears on S284 (closed 2026-12-21) and
S72 (closed).
Of group 7's kind (`MetreText.cs`, `WeldmentService.cs`). Local.
Decided 2026-12-21 by the run, not the owner: `MetreText` leaves angle properties out of the count (ANGLE1, ANGLE2, a value SOLIDWORKS gives in radians), and `weldment_member`'s result warns when its cut-list folder names read in metres, by the same rule and with the same way out, because a count that calls radians metres and a member result that lists metre names unsaid are results worded wrong. Test: `MetreTextTests` with ANGLE1 and ANGLE2 among the values (fails now: counted), and the folder names of the entry through the rule `weldment_member` calls (fails now: no warning); the state itself is not made live, as for S284.

Cause: `MetreText` took every cut-list property value for a candidate, and an angle property
(ANGLE1, ANGLE2) is a raw double in radians, 16 decimals ("0,7853981633974482" is 45 degrees);
`weldment_member` ran no check of the cut-list folders it lists in `alsoCreated`, whose names carry
the profile's dimensions and so read in metres in S284's state.
Fix: `MetreText.PropertyValues` leaves out the properties named ANGLE... (case blind) and
`CutListService` takes its values through it. `weldment_member` passes the names of
`alsoCreated` through `WeldmentSpec.CutListMetres` (S284's rule, the wording of `model_cut_list`'s
warning with "cut-list folder name(s)" and the same way out) and adds the result as a warning.
Test before: unit `MetreTextTests.Angle_properties_in_radians_are_not_counted_as_metres` failed:
"Assert.Null() Failure: Value is not null ... Actual: "3 name(s) or value(s) read in metres with
16 decim"" (with the rule's entry point stubbed to take every value); unit
`WeldmentSpecTests.Cut_list_folder_names_in_metres_are_warned_of_and_names_in_mm_are_not` failed:
"Assert.NotNull() Failure: Value is null" (the stub returned no warning).
Tests after: those two 2/2; unit tests 542/542; live `Square_tube_on_a_rectangle_makes_four_mitered_members_of_one_section`
(now also asserting no "in metres" warning in the normal state) and `Cut_list_groups_the_frames_members_by_length_with_their_properties`,
`Square_cut_members_are_as_long_as_their_segments_...`, `Each_member_gives_its_sections_extents_...` 4/4;
`Lines_in_two_directions_...`, `Table_frame_from_a_3D_sketch_...`, `A_one_size_profile_is_read_...`,
`Trim_cuts_the_posts_foot_back_...`, `Unknown_profiles_sizes_...` 5/5; `check_repo` ok. Not run:
`--check-catalog` and the catalog test (no description changed). The metre state itself is not
made live (a SOLIDWORKS process state), as for S284.
Made stricter: `Square_tube_on_a_rectangle_...` asserts that `weldment_member` warns of no metres
on mm names (was: no check of it).
Decided 2026-12-21 by the run, not the owner: an angle property is told by its name starting with
ANGLE, and `drw_table_add`'s cells, which carry no property name, are counted as before, because
the name is the only thing that tells radians from metres and a table cell has none.
Decided 2026-12-21 by the run, not the owner: the tool's description is not changed (a warning
costs no catalog bytes).
Local: on `sw2023`, in the commit that moves it here; in build `20261221-072222`. Upstream: not yet decided.
Checked 2026-12-21 by the run's check (the scenario test of build `20261221-072222`, findings 2026-12-21,
its second entry, point 3): in the normal state `weldment_member` (iso square tube 20 x 20 x 2,
two lines at a corner, miter) listed its cut-list folders "TUBE, SQUARE 20,00 X 20,00 X
2,00<1>" and "<2>" with no warning, and `model_cut_list {update:true}` read ANGLE1/ANGLE2
"45°"/"0°", LENGTH 210 and 110, no warning; the metre state, angles in radians, not reached
(it did not appear).
Decided 2026-12-21 by the run, not the owner: the proof moved to the first session that meets
S284's metre state, because that state is a SOLIDWORKS process's, not made on demand, and the
check could not bring the item's own case on (as S194's proof was moved); `MetreTextTests` and
`WeldmentSpecTests` hold it meanwhile.

### S230 - A `vba_run` that closed its own target returned `ENTITY_STALE`, its lines lost, and documents the server's own call had loaded could not be closed - BUILT 2026-12-23, proof: the first session with `vba_run` on whose run closes its target

Sorted out of the entry of 2026-12-09 ("four subassemblies placed", point 2), build
`20261130-090728`; bears on S187 (the access of documents the server did not open in this
session). `doc_close` refused `NOT_OWNED` documents an earlier session's server had opened in
the same SOLIDWORKS, none dirty (`sw_status` listed two parts `owned` and the top assembly and
the rest `foreign`). The user had agreed to close them; no tool closes a document on the user's
word. Workaround: `vba_run` `swApp.CloseAllDocuments(False)`, which closed them all, but the
call returned `ENTITY_STALE`, a success reported as an error, as the target document it had
bound was among those closed.

Proposed: a close of a document not owned on the user's word (an `allowEdit`-like flag, as
`doc_activate` has), and `vba_run` reporting success when its bound document went during the
run. Local. Not decided.
Met again 2026-12-15 and 12-16 (findings 2026-12-15, "a welded tube frame", point 12;
2026-12-16, "library finishes", point 2), build `20261214-135811`: 12 documents a closed
assembly had loaded stayed open, `foreign` and dirty, and `doc_close {discard:true}` refused
them; SOLIDWORKS was ended to clear them. A `vba_run` that closed the target ended
`ENTITY_STALE` and lost all its echo lines, though its work was done.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 17), builds
up to `20261218-122110`: a mirrored part opened read-only loaded its source as `foreign`, which
stayed open after the mirrored part closed and was refused `NOT_OWNED` until `doc_activate
{allowEdit:true}`, which made a backup. Wanted by the session: the server may close what its own
call loaded.

Cause: (1) `vba_run` read the features and the save flag of the document it was bound to after the run, whatever became of it; its
disconnected object ended the call before the lines were returned. (2) `doc_close` refused every `foreign` document, also one that only
a call of the server's had loaded and nobody else had open.
Probed 2026-12-23 on 2023 SP3: parts an assembly loaded close with it, dirty or not. Two kinds stay. A subassembly that got a window while
its parent was open (`doc_open {readOnly:true}` of it, the 12 documents' case) stays with its own parts, dirty from the opening or a
rebuild. The source of a derived or mirrored part stays too: SOLIDWORKS loads it only when it changed since the derived part was saved,
and opens it in a window of its own, behind, so by the window alone it read as the user's.
Fix, `vba_run`: when its document closed during the run it returns the lines and the result, `docClosed: true`, and a warning that names that
document, the others that closed (five at most, the user's called so), and that the session has no target now, when its target went; a
run that failed as well says it in the `VBA_ERROR` text. A file the run closed and opened again keeps its handle, its place as the target and the access it had:
owned, adopted, read-only or foreign; its undo count starts at none, and the next write does not call it changed outside the server.
Fix, `doc_close`: a foreign document that a call of the server's loaded is closed when it is in no window the server's calls did not open, no unsaved
change in it is anyone else's (S306's record), and no open assembly or drawing uses it. Dirty, it needs `discard:true`, and a copy goes to the backup
folder first; `save:true` is refused, as the file is the user's. The close of what used it names those left open ("still open and used
by none ... doc_close closes each"). Refused as before, saying which: a document in a window of the user's, or with changes not the server's. A server-loaded
subassembly that holds a part is no longer called the user's. `asm_replace` and `asm_component_set` (resolve, unsuppress, configuration)
now record what they load, as `doc_open`, `asm_insert` and `config_activate` did.
Tests before (live, new). `M0LiveTests`: `A_vba_run_that_closes_its_target_returns_its_lines_and_says_the_document_is_closed`,
`A_vba_run_that_closes_everything_names_what_it_closed_and_whose_it_was` and
`A_document_a_vba_run_closes_and_opens_again_keeps_its_handle_and_its_access` (owned, read-only, foreign): "An object used by this call no longer
exists (its document was closed or rebuilt)"; `A_vba_run_that_fails_after_closing_its_target_says_both`: `ENTITY_STALE` for `VBA_ERROR`.
`TopDownLiveTests`: `The_source_a_derived_part_loaded_is_the_server_s_to_close`,
`What_a_closed_assembly_of_the_server_s_leaves_open_and_dirty_is_the_server_s_to_close` and
`Parts_loaded_by_a_replacement_and_by_an_unsuppression_are_the_server_s_to_close`: "is the user's document; the server doesn't close it".
`A_document_the_server_loaded_is_not_closed_once_the_user_has_it_in_a_window_or_changed_it` (two cases, the refused sides) failed on the wording only.
Tests after: these 11/11; the live tests that run VBA, close a document, tell whose one is, replace or set a component, 31/31 (`AssemblyLiveTests` 22,
`M0LiveTests` 6, `TopDownLiveTests` 2, `FeatureManagementLiveTests` 1); unit tests 630/630 (two new); `ContractTests` 10/10; `check_repo` ok;
`--check-catalog` ok (165 tools, 247.7 KB).
Descriptions changed: `doc_close`. `docs/tools.md`, the guide, `docs/DESIGN.md` and `docs/solidworks-api-notes.md` say so.
Known gaps: what the server loaded is remembered for one server process, so a document an earlier one loaded stays `foreign` and is refused. A window SOLIDWORKS gave a derived part's source counts as the
server's also when the user has since looked at it there: nothing of theirs is unsaved then, and only the view goes. A document that a run opened for the
first time, or saved under a new name, closed and opened again, reads `foreign`. A document closed or opened by hand while a run waits on
a message box counts as the run's. A read (`asm_interference`) that marks a loaded part changed leaves it refused.
Left to the owner's choice, not built: a close of the user's own documents on their word, the first point above (documents an earlier server
process opened among them), by an `allowEdit`-like flag. Until then `doc_activate {allowEdit:true}`, then `doc_close`, closes one with nothing unsaved; it makes a
backup copy first.
Decided 2026-12-23 by the run, not the owner: a file closed and opened again by the server's own run keeps the access it had, unlike one opened again outside (S193:
the user's), because the server's call did both, and it gives no right the server did not have before the run.
Decided 2026-12-23 by the run, not the owner: `doc_close` names what is left open and does not close it unasked, because the call named one document.
Decided 2026-12-23 by the run, not the owner: a loaded document's unsaved changes are copied to the backup folder before a discard, as an adopted
one's are (S306), because some edits by hand do not move the update stamp.
Local: on `sw2023`, in the commit that moves it here; in build `20261223-223934`. Upstream: not yet decided.

Checked 2026-12-23 by the run's check (the scenario test of build `20261223-223934`, findings 2026-12-23, "scenario test of group 9", its opening lines): not reached, `vba_run` is off in the test's project.
A part a drawing's view had loaded was refused by `doc_close` there (point 2): not this item's rule failing, as no drawing tool records what it loads: S313.
Decided 2026-12-23 by the run, not the owner: the proof moved to the first session with `vba_run` on that meets the case, a run that closes its target,
because the check can't run one; its live tests hold it meanwhile.
A line 2026-12-30 (findings 2026-12-30, "a read-only check of an assembly of some 570", point 1; "a second read-only check of the same large", point
2), build `20261225-081247`: `doc_close` refused 20 documents a read-only assembly of the server's had loaded, and in the next check they closed with
it. Not this item's proof, and perhaps its known gap (a read that marks a loaded part changed): filed as S403 (a).

### S214 - `vba_run` leaves SOLIDWORKS in states later calls do not report: a macro engine hung for every later run and server, a feature left rolled back - BUILT 2026-12-23, proof: the first session with `vba_run` on whose run leaves a state behind

Sorted out of the entries of 2026-12-08 ("a second assembly copied to a new folder", point 1;
"a hung macro engine carried over", point 1; "three printed multi-body and single-body parts",
point 2), build `20261130-090728`. (a) A `vba_run` setting a fixed component's `Transform2`
returned `completed: true` with the component moved to the assembly origin, not to the point
given (reported success), and the next `vba_run` was refused "SOLIDWORKS' macro engine is not
running any macros right now ... an earlier macro is probably still suspended inside it", for
the rest of the session. (b) The hang belongs to the SOLIDWORKS process: a second server
attached to it later failed its first `vba_run` the same way, the other server's failed run in
`recentOps`, with no way to tell before; only a restart of SOLIDWORKS cleared it. (c) A run
whose `ModifyDefinition` returned False and that then failed (`13: Type mismatch`) left the
feature rolled back (an access left open); no later result said so, `model_mass` read +23
543.59 over the expected volume, `feature_info` showed `"rolledBack":true`, `model_review` only
`needs_rebuild`; `feature_rollback {to:"end"}` restored it.

Proposed by the sessions: `sw_status` reports the macro engine's state (the hint's own one-line
test), so a session plans round it before its first call; `vba_run` reports the rollback bar's
position after a run, or releases a selection access left open on an error; `model_review`
names a feature rolled back. Local. Not decided.

(d) Sorted out of the entries of 2026-12-15 ("a welded tube frame", point 5) and 2026-12-16
("library finishes", point 2; "a sheet-metal console", point 19), build `20261214-135811`: enum
names compile in a macro but read empty, so `SetUserPreferenceInteger` with them returned False,
set nothing and the run read completed; two trivial runs took 10 and 30 minutes; a macro that
opened, saved and closed several parts crashed SOLIDWORKS on the third until it cleared its
references before each close; a run that adds a render material leaves the document's dirty flag
false. Proposed: a warning when a script names an enum the macro has no type library for. Local.
Not decided.

(e) Sorted out of the entries of 2026-12-17 ("two bought-part placeholders", point 8; "a length
configuration", point 1), build `20261217-164952`: on a part open in its own window and loaded
by an open assembly that uses four of its configurations, a run added a configuration and set a
global in it (volume right), then `ShowConfiguration2` and `ForceRebuild3` raised `61704:
Internal application error`. After it `sw_status` gave the part `units: "-1"`, `equation_list`
"no equation manager", `config_activate` `RPC_E_SERVERFAULT` while `config_list` read the new
configuration active; the part was left unsaved. After a restart, with no assembly open, the
same run was clean. Lesson until probed: configurations are added to a part with no open
assembly using it. Proposed: after a run, the target read back (its units, its equation manager)
and a broken one named with the restart. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 13), builds
up to `20261218-122110`: a `vba_run` loop inserting components returned "macro engine is not
running any macros" after it had inserted one, at the origin, and said nothing of it. Also: a
macro that sets only units leaves the document not dirty, and `doc_close {save:true}` then
writes nothing (`SetSaveFlag`, then `doc_save`).

Probed 2026-12-23 on 2023 SP3. (d) as filed is not so: a macro reads every `swconst` name (all 7,890) and the 300 `swcommands` names tried as
their right values, `swUnitSystem` with `SetUserPreferenceInteger` included. Empty (0, no error) are the names of the add-ins' libraries (Simulation, Costing,
Motion, DimXpert) and misspelt ones. (e) has a cause and needs no assembly: an equation manager got before a configuration was added, used after it,
breaks the document at the next `AddConfiguration3` (61704, units -1, no equation manager), seen on the active document; other documents stay whole, and
closed without saving and opened again it is whole, so a restart is not the only way out. (b) made at will: `Stop` suspends a macro in the VBA editor;
with its server gone every later run, of any server, is refused as filed. The assignment of `Transform2` in (a) did not wedge the engine again.
Cause: after a run the server read the features and the save flag, nothing of the state it left; the refusal did not look at whether its own run had started.
Fix (c): after a run, failed or not, a rollback bar not at the end is named with the features below it and `feature_rollback {to:"end"}` (an
assembly: the user drags it), with `AccessSelections` as the likely cause when the script calls it, or as there before the run. `model_review`: `rolled_back`, a warning.
Fix (e): a document that then gives no units, equation manager or features is named broken: not to be saved over its file, the other unsaved documents to
save first, closed without saving and opened again, else a restart; and the held equation manager, when the script does both.
Fix (b): `sw_status` has `macroEngine`, on a server with `vba_run` on: a macro stopped in the VBA editor, read from the window's title, or the time of the
last refused run, kept in the data folder per SOLIDWORKS process, so every server tells it, until a run goes through. No macro and no COM call is made for it.
Fix (d): the `sw...` names a script reads and gives no value are checked by the macro itself before the code runs, and those empty there are named, with the
number where the installed interop assemblies give it, else as a likely misspelling. After a failed run, an enum type the macro does not have is named too.
Fix, the refusal after a component was inserted: it says whether this run had started, and that what it did before that stays; every failed run names
the features and the count of components it added.
Tests before (live, new, `M0LiveTests`): `A_vba_run_that_leaves_the_rollback_bar_in_the_tree_says_so_and_so_does_model_review`: "The collection did not contain any
matching items"; `A_vba_run_that_fails_with_a_selection_access_open_says_what_left_the_model_rolled_back`: "13: Type mismatch Output so far: True", no more.
The other five were written with the fix: `A_vba_run_that_breaks_its_document_says_so_and_closed_and_opened_again_it_is_whole`,
`A_vba_run_names_the_constants_it_reads_as_empty_and_no_others`, `Status_says_that_a_macro_is_stopped_in_SOLIDWORKS_to_a_second_server_too`,
`Status_keeps_what_the_last_refused_vba_run_found_until_one_goes_through`, `A_vba_run_that_fails_says_what_it_added_before`.
Tests after: these 7/7; the other live tests that run VBA or `model_review`, 28/28 (`M0LiveTests` 9, `AssemblyLiveTests` 7, `SketchEditLiveTests` 6,
`FeatureManagementLiveTests` 2, one each of `BodySheetMetalLiveTests`, `PartFeatureLiveTests`, `ReferenceLiveTests`, `TopDownLiveTests`); unit tests 656/656
(26 new, `VbaCodeTests`); `ContractTests` 10/10; `check_repo` ok; `--check-catalog` ok (165 tools, 247.7 KB). No tool description changed.
By unit test only: the refusal of a run that had itself started (the state was not made). The refusal's record written by a run, and the two
notes of `sw_status` after it, were seen live by hand, as they need the server that suspended the macro ended; the live test writes the record itself.
Known gaps: the editor's title is read in English only; elsewhere the record tells, after one refused run. The record stays after a reset by hand
until the next run. An undeclared variable that a call fills by reference reads as a name with no value and is named, as such. The bar is not looked at while
a sketch is edited, as the features after it then read rolled back.
Not done, left here: (a), a fixed component's `Transform2` set to the origin with `completed: true`; of (d), two trivial runs of 10 and 30 minutes, the
crash of a macro that closes several parts without clearing its references, and the save flag a run with a render material or only units leaves false.
Seen beside it, not fixed: `Dialogs.Press`, which `dialog_respond` uses, on a SOLIDWORKS task dialog, whose buttons have no control id: "Cancel" on "Save
all / Don't Save / Cancel" led to Save As, as if "Save all" was pressed (once); a click message to the button itself held.
Decided 2026-12-23 by the run, not the owner: no warning for a `swconst` or `swcommands` name, against the step as written, because the macro reads them right and
the warning would be false; the macro's own check decides, so a SOLIDWORKS where they do read empty is told all the same.
Decided 2026-12-23 by the run, not the owner: a broken document's way out is first to close it without saving and open it again, then the restart, because that
held live and costs less.
Local: on `sw2023`, in the commit that moves it here; in build `20261223-223934`. Upstream: not yet decided.

Checked 2026-12-23 by the run's check (the scenario test of build `20261223-223934`, findings 2026-12-23, "scenario test of group 9", its opening lines): not reached, `vba_run` is off in the test's project.
Decided 2026-12-23 by the run, not the owner: the proof moved to the first session with `vba_run` on that meets the case, a run that leaves a state behind,
because the check can't run one; its live tests hold it meanwhile.

### S309 - `dialog_respond` can press another button than the one asked for on a dialog whose buttons share a control id: "Cancel" acted as "Save all" - BUILT 2026-12-23, proof: the first session that meets SOLIDWORKS' question about unsaved documents

Seen once 2026-12-23 in S214's probes, 2023 SP3: a SOLIDWORKS task dialog, "Save all / Don't Save / Cancel", answered "Cancel" through `Dialogs.Press`,
went on to Save As as if "Save all" had been pressed. Read in the code: `Press` finds the button by its caption, then posts `WM_COMMAND` to the
dialog with the button's control id, and the buttons of such a dialog have none (0), so SOLIDWORKS can't tell which was meant; a click message to the
button's own window held. `dialog_respond` reports the caption asked for as `pressed`, right or not, and its `confirm` guard of answers that discard
work goes by that caption too. The dialogs a call answers by itself go the same way. It can save, or discard, against the user's word. Local.
Decided 2026-12-23 by the run, not the owner: taken into group 9, right after S214, default model, because it can write or lose the user's work
against their answer and the change is small.
Test to start from: that dialog made live by the server's own unsaved documents, answered "Cancel" (fails now: Save As follows).

Probed 2026-12-23 on 2023 SP3. The question comes when one unsaved document is closed, by its own window or with SOLIDWORKS: a task dialog titled "SOLIDWORKS",
its text not readable, "Save all / Don't Save / Cancel", every button's control id 0. By that id "Cancel" and "Don't Save" both went on to Save As, 0.46 to
0.72 s later; so did "ok" (IDOK), which the dialog takes as its default button. A click message posted to the button's own window was right for all three,
for "Cancel" and "Save all" with another program in front too. With two or more unsaved documents it is another dialog ("Save Modified Documents"), whose ids are its own, and the id is right.
The Modify box of a dimension has no OK of its own to read (a toolbar draws it), only a part of its number field with a caption: "ok" by id is right there.
Cause: `Dialogs.Press` posted `WM_COMMAND` with the button's control id, whatever that id was.
Fix: a button whose id is 0, or another button's of the dialog too (one without a caption included), is clicked through its own window, posted; one with an id of
its own goes by the id as before. "ok"/"cancel" without such a caption go by id only to a dialog that names no button to answer it, else refused with the
buttons named; so are a caption two buttons have, and buttons a dialog draws itself. `confirm` goes by the caption of the button chosen. The result has `next`,
the dialogs that came up after the answer (Save As), waited for 1 s, up to 3 s while SOLIDWORKS stays blocked with none shown.
The answers a call gives by itself go the same way; one refused now ends the call with `DIALOG_BLOCKING`, not at its time limit.
Tests before (live, new, `M0LiveTests`): `Cancel_on_the_question_about_unsaved_work_cancels_it` and
`Dont_save_on_the_question_about_unsaved_work_needs_confirm_and_closes_the_document`: both "Expected: "(none)" Actual: "Save As"".
Written with the fix: `An_ok_the_question_about_unsaved_work_does_not_have_is_refused_and_save_all_names_the_dialog_it_leads_to` (Save As cancelled, nothing written),
`A_box_that_names_no_button_is_still_answered_ok_by_its_rule` (the Modify box).
Tests after: these 4/4; the other live tests that answer a dialog or whose calls have a rule for one (whether it came up was not looked at), 7/7 (`M0LiveTests` 4: a message box, two VBA run-time errors, a macro stopped in the editor;
`SketchEditLiveTests` 3: two sketch exits with discard, the over-defining dimension), and `SimulationLiveTests` 1/1 (a study kept, its part closed); unit tests 678/678
(22 new, `DialogPressTests`); `ContractTests` 10/10; `check_repo` ok; `--check-catalog` ok (165 tools, 247.6 KB). Changed: the descriptions of `dialog_respond` and its `button`.
By unit test only: "No" on a text that can't be read, an id two buttons share, two buttons of one caption, a refused answer of a rule. Not run: the AP242 question's live test (S296), a plain Yes/No box.
Made stricter: "ok"/"cancel" on a dialog that names other buttons, such as "cancel" on Yes/No or on a lone OK, was sent by id and is now refused.
Known gap: "Yes" never asks for `confirm`, as before, though on a question to discard (a sketch left with discard asks one, its text not readable) it is the
answer that discards.
Decided 2026-12-23 by the run, not the owner: "No" on a dialog whose text can't be read (none, or one it draws itself, as a task dialog does) needs
`confirm:true`, the message saying so and sending the user to the dialog, because "No" on a question about saving discards and that question can't be told apart
there. A text that is read keeps the rule it had; "Cancel" and "OK" are free of it, and the answers of the server's own rules are not touched.
Decided 2026-12-23 by the run, not the owner: `WM_COMMAND` kept for a button with an id of its own, though the click was right on every dialog tried, because the
VBA error box and the add-ins' dialogs were not tried with it and hold as they are.
Decided 2026-12-23 by the run, not the owner: "ok"/"cancel" is refused too where a button of another caption has that id, because the result then never names
another button than the one asked for, and the refusal gives the caption to use.
Local: on `sw2023`, in the commit that moves it here; in build `20261223-223934`. Upstream: not yet decided.

Checked 2026-12-23 by the run's check (the scenario test of build `20261223-223934`, findings 2026-12-23, "scenario test of group 9", its opening lines and point 4): the "Save all" question did not come up. `dialog_respond {button:"cancel"}` closed a window that names no button (Repair
Sketch), by this item's rule for one.
Decided 2026-12-23 by the run, not the owner: the proof moved to the first session that meets that question, because the check could not bring it on; its live
tests hold it meanwhile.

### S317 - `doc_pack` of an assembly with a virtual part fails after it wrote the copies - BUILT 2026-12-24, proof: the first session that packs an assembly with a virtual part

Found by S212's probe. An assembly of a part and a virtual part, saved, packed to a new folder: `VERIFY_FAILED` "Pack and Go did
not write Copy of <part>^<assembly>.SLDPRT", the assembly and its other part copied. Pack and Go lists the virtual part's file
under SOLIDWORKS' temp folder among its names, but gives a status for the two others only: the part is inside the copied
assembly and gets no file. The server's check expects one for every name. No result `ok` while wrong. Bears on S176. Local.
Decided 2026-12-24 by the run, not the owner: filed Open, out of the run of 2026-11-27, for the next plan with S176, because
both are the check after the copy and S212's step takes only the check before it.
Decided 2026-12-24 by the run, not the owner, later that day: taken into group 10 with S176, one step, as that check is changed anyway.
Test to start from: that assembly, made virtual by `MakeVirtual2`, in Documents (fails now: `VERIFY_FAILED`).

Probed 2026-12-24 with S176, a virtual subassembly too: neither gets a file, and the part on disk inside the virtual subassembly
is copied as any other. The copy opened with the originals closed takes that part from the pack.
Cause: every name Pack and Go lists was expected on disk.
Fix: a virtual component (`part^assembly` in a `VC~~` folder, `StoredReferences.IsVirtual`) is no file of the pack: it is left out
of `files` and of the check for missing files, never called missing or left out, and a check line counts them. A file that only
has a `^` in its name is treated as any file.
Test before (live): `Pack_and_go_of_an_assembly_with_virtual_components_writes_no_file_for_them_and_takes_their_parts_along`:
"Pack and Go did not write Copy of pw_v_...^pw_top_....SLDPRT, Copy of pw_sub_...^pw_top_....SLDASM."
Tests after: that one 1/1, with and without a suffix, both copies opened with the originals closed, then the assembly opened again
with its virtual part suppressed and packed; the rest as under S176.
Made stricter: nothing.
Known gap: with the originals open nothing reads what a virtual subassembly's copy references, so the check line says "what a
virtual subassembly references was not checked".
Local: on `sw2023`, in the commit that moves it here; in build `20261224-080454`. Upstream: not yet decided.

Checked 2026-12-24 by the run's check (the scenario test of build `20261224-080454`, findings 2026-12-24, "scenario test of group 10", its opening lines), held in part: an assembly with a virtual subassembly was packed, no file expected for
it, and the copy loaded its parts from the pack. Not made there: a virtual part, as no tool of the check makes one (`vba_run` off; a STEP put in by `asm_insert`
gets a file of its own).
Decided 2026-12-24 by the run, not the owner: the proof moved to the first session that packs an assembly with a virtual part, because the check could not
make one; its live test holds it meanwhile.
