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

**Open: S4, S5, S7, S10 to S12, S33, S34, S60, S64, S65, S79, S80, S82, S85, S86, S92, S94, S96, S99, S105, S109, S149, S158, S159, S161, S162, S168, S175, S179, S185, S188, S192, S224, S232, S234, S235, S245, S246, S256, S258, S295, S296, S308, S311, S318.**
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
`closed_items.md`, its leftovers filed as S158 and S159. A run is planned, `## Run
2026-11-27` below: 42 points of 31 items in six groups, each its own build and scenario
test, what was left of group 7 first; on 2026-12-05 the items sorted that day were added to
it, 35 steps of 27 items in groups 4 to 6 and two new groups 7 and 8. Regrouped 2026-12-18:
94 steps in groups 5 to 11, by importance.

## Run 2026-11-27

The run takes 42 points of 31 open items in six groups, 42 steps each done by one subagent,
each group its own build and its own scenario test: what was left of the run of 2026-11-21
(its group 7: S101, fixed in the tree and not committed, S123, S124, S125, S134 and S135;
closed 2026-11-27 on the owner's word, its section in `closed_items.md`), the items sorted
2026-11-27 (S143 to S157 and the new parts S64 (q), S65 (m) to (s), S80 (d)), and the
owner's extras (S64 (k), S111, S115, S129, S136 to S139). Group 1's check is also the proof
of S140 to S142 (Waiting, committed in the run of 2026-11-21 and never built). Phase 2
(`backlog:run`) goes unattended after the opening answer below, across as many sessions as
it needs, from the first step not ticked under *Where the run stands*.

Added 2026-12-05, after group 3's check was sorted, on the owner's second opening answer
(below): the items sorted 2026-12-05 from 32 working sessions' entries (S177 to S199 and the
new parts S60 (e), S64 (r), S65 (t) to (v) and S151 (d)), 27 items in 35 new
steps and three clauses on S151's step: the small ones into groups 4 to 6 by their files
(S190 and S199, reported `ok` while wrong, first in group 4), the rest into two new groups,
7 (assembly solves, mates and measures) and 8 (rebuild faults, references, saving and
appearances), each its own build and scenario test as groups 1 to 6. The run's rules below
hold for them unchanged; new options are paid for by trimming (the catalog read
`CATALOG: 165 tools, tools/list 247.6 KB`, `CATALOG: ok`, on build `20261130-090728`,
2026-12-05), a new tool (S182's `feature_reorder`, S192's `appearance_list`) bringing its
own 1536 bytes.

Regrouped 2026-12-18, before group 4's check, on the owner's third answer (below): the items
sorted 2026-12-12, 12-17 and 12-18 (S208 to S263, S118, and S81 and S109, parked until met again
and met again since) join the run, 50 new steps, and the 94 steps not started
stand in seven groups, 5 to 11, by importance: first what is reported `ok` while wrong or can
lose work (5 to 7), then what costs a session most (8 and 9), then hints and new tools (10 and
11). Within a group the first steps weigh most, so a run cut short leaves the least. The run's
rules below hold unchanged; each group is its own build and scenario test. Left out: the new
options the owner did not take (S105, S224, S235, S245, S246, S258).

Added 2026-12-19, after group 5's release and before its scenario test, on the owner's fourth
answer (below): S252, whose group 5 fix failed in a working session on build `20261218-122110`
(`configs:"this"` refused though written), and S269 (`config_activate`, the same file) become
two steps of group 5, as the run's rule for a fix of a group not holding has it: group 5 is
then built again, its area's live tests in full, and its scenario test runs once, on the new
build; the 13 items in Waiting that name `20261218-122110` have their proof moved to it. S270
(`sheetmetal_bend`) joins group 7, after S247, which changes the same file. 3 new steps and one
release; the run's rules hold unchanged, the grants as they stand.

### How it runs

- **Unattended.** After the opening answer nothing is asked. A decision met mid-run is
  the run's: the option that keeps the server's checks honest and its results true, the
  smaller change when two are equal, written into its item as "Decided <date> by the run,
  not the owner: ..., because ..." and listed in the report. Plugin questions later in the
  run (`clockify`'s offer after a commit, `git-workflow`'s push notes) are not asked; each
  is named in one line of the report. No timer is kept by the run (no `clockify` config in
  this repo).
- **Never stop on one item.** A fix that does not hold after a fair try, or a probe that
  finds no way, stays Open with what was tried written into it, its partial code in a
  stash named for it (`git stash push -m run-1127-<S> -- <files>`), and the run goes on.
  SOLIDWORKS hung or gone: end it and start it again (granted). A permission prompt or a
  dialog nobody answers is the one thing it cannot pass: it writes where it stood below,
  and stops.
- **One SOLIDWORKS, so serial** (`serial: true`): one item at a time, in the main tree on
  `sw2023`, and never a live test beside the scenario session. **One fresh subagent per
  step**, the main session thin: it hands the step over, reads the ten-line report and the
  diff, and commits. The release and the check of each group are handed to subagents too
  (as session 3 of the run of 2026-11-21 did): a Sonnet subagent for the release, a Sonnet
  subagent that frees memory, restarts SOLIDWORKS, starts the check detached, watches it to
  its `EXIT` and resumes it, one report at the end; the sort of the check's entry to a
  subagent on the default model, with the decisions per point. Models as each step names:
  the default model for a fix or a probe that needs diagnosis, Sonnet for a step whose fix
  is written out here; the run moves a step up or down by its reading, with a line in the
  report.
- **The owner moves to a new session after each group's sort** (their rule of 2026-11-22),
  not mid-group: the session that sorted a group's check hands over, the next group starts
  in a new session from the first step not ticked.
- **The step rules and launchers** are kept outside the session's scratchpad, in
  `%LOCALAPPDATA%\solidworks-mcp\livetest\run-1127\`: the first session copies
  `run-1121\brief-rules.md` there as the brief every item's subagent reads, its run named
  2026-11-27 and its stash prefix `run-1127-`, and writes `check<n>.ps1` there per group.
- **Per step**, as `CONTRIBUTING.md` (*Tests*) and the owner's rules give it: first the
  live test that shows the fault, run on the current code (a test that does not fail
  closes the point instead, the test kept when worth keeping); then the fix; then that test
  and the live tests that call the changed code (`--filter-method`, about 18 s each, never
  the whole area); unit tests offline; `python tools/check_repo.py`; a description changed
  means `--check-catalog` and `ContractTests.Tool_catalog_follows_the_conventions`. **The
  tool list is at its byte budget**: build `20261124-174916` reads `CATALOG: 165 tools,
  tools/list 247.6 KB` against `CatalogCheck.AverageToolBudget` 1536 bytes a tool (247.5 KB
  for 165), so any new option or line is paid for by trimming another description, as S51,
  S59 and S65 (a) did; a field in a result costs none of it, and a new tool brings its own
  1536 bytes. A probe step is a live probe first, its result written into the item; the
  fix follows when it shows the cause, else the point stays Open with the probe recorded.
  Where the fault cannot be made live (a SOLIDWORKS state, a process left over), the rule
  goes into an interop-free function with a unit test, as S72's did.
- **A subagent's brief**: its step as written here and its item; read `CLAUDE.md`,
  `CONTRIBUTING.md`, the parts of `docs/solidworks-api-notes.md` it needs, and this
  section; never switch branches, touch `.claude/worktrees/*`, commit, push, tag or reset;
  a stash only by name and file. SOLIDWORKS 2023 (`C:\Program Files\SOLIDWORKS
  Corp\SOLIDWORKS\SLDWORKS.exe`) started from its exe if not running, never by `sw_connect
  launch` (S89); live tests as `$env:SWMCP_LIVE_TESTS=1; dotnet test --project
  tests/SolidWorksMcp.LiveTests --filter-method "<Class>.<Method>"`. Then the item: the
  point moved to the end of Waiting with its cause, fix, the test before (its message), the
  tests after with counts, "Made stricter: …", its "Decided … by the run" lines, and
  "Local: on `sw2023`, in the commit that moves it here; not yet in a build. Upstream: not
  yet decided."; for a lettered item only the point done, split out with a new S-number
  (`board.py --next-code`) as the run of 2026-11-21 did, the item staying Open for the
  rest; the `**Open: …**` line from `board.py --open-line` and `board.py --check` clean.
  `findings.md` is not the subagent's. Report, ten lines: the outcome, the failing test
  before, the tests after with counts, every file changed, its decisions, a proposed commit
  subject and body. Nothing that names where a finding came from (`findings.md`'s top).
- **Commits**: one per step, its fix and its note, as `git-workflow:pr` gives a commit on
  `sw2023`: as the owner, no trailer. Pushed at the group's release; no PR upstream (each
  upstream line stays "not yet decided").
- **Per group, the release**: the area's live tests in full once, on what is to be built
  (the owner's global `CLAUDE.md`), class by class with SOLIDWORKS restarted between and
  `dotnet build-server shutdown` before (about 2.5 to 2.9 GB free before each start, no
  "low on memory" dialog), the runner `%LOCALAPPDATA%\solidworks-mcp\livetest\runall.ps1`
  (`-MinFreeMB 400`, as group 4 of the last run, to keep the requeues down); a flake rerun
  alone after a restart and named. It took 41 to 195 min a group in the last run.
  `docs/tools.md` regenerated when a description changed; then `CLAUDE.md`'s *Build,
  release and run*, steps 1 to 5: push `sw2023`, publish from a clean tree at the pushed
  commit, `--check-catalog`, register `solidworks-mcp` (scope local) on the new exe in
  every project `~/.claude.json` lists with it (at planning `claude_solidworks`,
  `Upwork/Project/clove sorter` with its `SWMCP_VBA=on` kept, and this repo, all on
  `0.1.0-20261124-174916`), tag `build-<stamp>` pushed alone and read back, the release
  page with no files and "Scenario test: not run yet". The points of the group move to
  Waiting naming the build, status `BUILT <date>, proof: the scenario test of build
  <stamp>`.
- **Per group, the check**, written whole so the run works nothing out mid-way. Before it:
  `dotnet build-server shutdown`, free memory read (about 2.7 GB free with SOLIDWORKS
  started is enough; under 2 GB, SOLIDWORKS restarted first), SOLIDWORKS started from
  `C:\Program Files\SOLIDWORKS Corp\SOLIDWORKS\SLDWORKS.exe`, never by the server's
  `launch`. A session id made first (`[guid]::NewGuid()`) and written on the group's check
  line, committed. A launcher `check<n>.ps1` in `run-1127\`, run from the owner's test
  project (`~\Data\Project\claude_solidworks`) so it loads the build just registered
  there: `claude -p "Uji skenario build …-<stamp> (<S-items>), menurut
  reports/uji-skenario.md. Tanpa nanya apa-apa." --session-id <uuid> --permission-mode
  auto --allowedTools mcp__solidworks-mcp --add-dir "<this repo>"`, its output to
  `check<n>.out.txt` and an `EXIT <code>` line at its end; started detached by
  `Start-Process` with its path quoted (`-File "\"<path>\""`: unquoted, the space in the
  user folder killed it at once), never as a background task of the running session; the
  pid and the transcript read about 25 s after the start. Watched by a background `Bash`
  until-loop of the watching subagent (the launcher's `EXIT` line, `tasklist` on the pid,
  the transcript's mtime past 30 minutes, `sleep 60`; the transcript
  `~/.claude/projects/C--Users-Ahmad-Aziz-Data-Project-claude-solidworks/<uuid>.jsonl`),
  one notification at the end (a Haiku watcher on `Monitor` handed back at once twice in the
  last run). It took 6 to 13 minutes in the last run. Stopped with no `findings.md` entry,
  or the transcript unwritten for 30 minutes with the process still there (stopped first):
  resumed at once, unasked, by the same launcher with `claude -p --resume <uuid>` and the
  same flags, up to three times, then Blocked with what was seen. A usage limit in the
  output: the watcher waits past the reset time it names, then resumes. A SOLIDWORKS the
  stopped session started by `sw_connect launch` is closed and started from its exe (S89).
  It starts with `sw_status` reading the new version (step 6's short check). Its
  `findings.md` entry is committed here unasked and sorted (`backlog:sort`), the release
  page's notes updated (step 7). What it finds goes four ways: **held**, the point to
  `closed_items.md`, `CLOSED <date>`; **a fix of this group not holding**, back under
  `## Open`, fixed and its group built and checked again before the next group; **a new
  point, small and in the group's files**, a later step of this run, a new S-number,
  taken into the next group; **a new point needing the owner** (a choice, a new option, a
  large change), a new Open item, not in this run. A point the check could not reach (no
  case the scenario project makes) keeps its Waiting status, its proof moved to the first
  session that meets it, as S89 and S118 were. The next group starts only after the check
  is sorted.
- **Group 4's check runs on build `20261217-164952`**, the one registered since 2026-12-17 in
  the three projects, which holds every commit of group 4 (`3f7a705` is its ancestor). Decided
  2026-12-18 in the plan, not the owner, because a check of `20261214-135811` would test a build
  no session runs. It names a part inside a subassembly in `asm_interference` as well as the
  subassembly (S190, S210 (e)). S237's proof is not in it: `claude_solidworks` registers no
  `SWMCP_VBA`.
- **The check's brief** is the items' failure cases from their records, not the fixes: the
  scenario project's `reports/uji-skenario.md` reads the S-items named in the sentence.

### Items

Order: group 1 first, as S101's change is in the tree and S140 to S142 wait on a build;
then the groups that hold a result reported `ok` while wrong (S156 and S64 (k) in group 2;
S145, S148 (a) and S152 in group 3; S136 in group 5); then by files. Each step's test to
start from is to fail on the code at planning (`4e942ec`, the S101 diff aside, and no server
change since build `20261124-174916` beyond S140 to S142); one that does not fail closes its
point. Decided 2026-11-27 by the owner for the new options: the cheapest form, each paid
for by trimming (S65 (o) and (p) by loosening a refusal, not a new option; S65 (m) by its
hint, `drw_sheet_setup {sheet}` having made a sheet current since `200e7a1`; S65 (r) by a
line in `part_derive`'s description, not an `into`).

- **Group 1, `sketch_add` and its results** (`SketchService.cs`, `SketchRelations.cs`,
  `SketchEditService.cs`):
  - **S101** (default model): the change in the tree (`SketchService.cs`,
    `SketchRelations.cs`: the sketch's segment names, point count and point owners read once
    a call and kept up as each entity draws; a limit of the default or 0.5 s a segment,
    the longer) and its test
    `SketchEditLiveTests.Sketch_add_of_a_hundred_lines_finishes_within_its_limit` (100
    lines in one call, a closed contour, under 30 s). Run the test with the two `src` files
    stashed by name (fails: past 30 s or `TIMEOUT`), then with them (the diff's own note:
    17 s, from 165 s), and the `sketch_add` tests that call the changed code (S56's merges,
    S80 (a)'s drift, S65 (e)'s merge pass, S140's). The probe's result (where the time
    went: 150 of 165 s in the per-entity reads) into the item, which moves to Waiting. Not:
    a batch path.
  - **S123** (Sonnet), as written in the run of 2026-11-21: `sketch_finish`'s `dimensions`
    names each dimension once, and `sketch_edit` and `sketch_finish` count segments alike.
    Test: S93's case of point 6, `D3@Sketch1` once and the two counts equal (fails now:
    twice, 7 and 5).
  - **S155**, a probe (default model): centre-form arcs drawn end to end at the same
    coordinates; whether their computed ends differ from the given ones by more than the
    merge tolerance (1e-4 mm, S65 (e)) or the merge pass passes centre-form arcs over;
    then they merge as lines do. Test: a slot of two lines and two centre-form arcs end to
    end at exact coordinates, one call, one closed contour (fails now: `ManyOpen`). Not
    found: Open with the probe recorded.
  - **S144**, a probe (default model): whether a centre rectangle leaves a sketch point at
    its centre; then `{at: <centre>}` and `{type:"sketch_point", at: <centre>}` resolve to
    it (a point there taken before the diagonals through it), and the rectangle's result
    names it. Test: a centre rectangle, a horizontal dimension from the origin to its
    centre (fails now: `ENTITY_AMBIGUOUS` on the diagonals, `ENTITY_NOT_FOUND` as a sketch
    point). S140's wording ("a centre rectangle's own centre point") kept true.
  - **S80 (d)**, a probe (default model): a `rectangle {corners}` on the Front plane whose
    corners lie on the projection of two model edges; whether the inference to those edges
    makes it fail; then the rectangle is drawn as the polyline is (its four lines and
    their horizontal and vertical relations), or the hint names model edges under its
    corners. Test: the finding's case, a plate's outline over two members (fails now:
    `FEATURE_FAILED`, the hint of degenerate geometry).
- **Group 2, features and patterns** (`FeatureManagementService.cs` `dimension_set`,
  `PartFeatureService.cs` patterns, `FeatureService.cs` and `FeatureService.Fillets.cs`):
  - **S156** (default model): `dimension_set` of a pattern's count checks what
    `feature_pattern_linear` checks (each instance's faces formed) and warns, naming the
    instances that formed nothing and the direction's flip as the way, and when a count
    raised leaves the volume unchanged (a warning, as the owner decided S42). Test: a 1 x 2
    pattern of a through hole made with direction 1 unused, its direction-1 count set 1 to
    2 where SOLIDWORKS' default sense runs off the body (fails now: `ok`, `volumeDeltaMm3:
    0`, no warning).
  - **S125** (Sonnet), as written in the run of 2026-11-21: the volume per instance not
    averaged over an instance that formed nothing, or that instance named; shares S156's
    instance check where it can. Test: point 2's second case of its entry (fails now: "200
    mm³ (3 instance(s))").
  - **S124** (default model), as written in the run of 2026-11-21: a constant fillet that
    consumes a face of its edge, or whose radius exceeds a blended face's width, warns
    naming that face (a warning, no new option). Test: R20 on a 10 x 10 section's edge
    (fails now: none).
  - **S146** (Sonnet): each row of a linear pattern's dimensions, in
    `feature_pattern_linear`'s result and `dimension_list {feature}`, carries its role and
    direction (`count1`, `spacing1`, `count2`, `spacing2`), a field in the result. Test: a 2
    x 3 pattern, each row's role matching its value (fails now: no role).
  - **S64 (q)** (Sonnet): an extrude's `FEATURE_FAILED` merging into an existing body names
    contact along an edge only (non-manifold) as a cause beside profile closure and depth.
    Test: a mid-plane boss whose plate edge meets another body's edge along a line (fails
    now: the hint names closure and depth only).
  - **S64 (k)**, a probe (default model): the leg check of an `angle_distance` chamfer on
    plane-plane edges gives both faces of an edge the same plane; each face's own normal
    read. Test: the finding's groove, `angle_distance` 1 / 60° with `flipEdges` on two
    edges, the leg line naming two different normals (fails now: one plane for both).
- **Group 3, measure and assemblies** (`MeasureService.cs`, `AssemblyService.cs`,
  `AssemblyService.Structure.cs`, `FeatureManagementService.cs` `dimension_list`,
  `DocumentService.cs` `doc_rebuild`):
  - **S145** (default model): `model_measure` of two cylindrical or conical faces computes
    `parallel` from their axes (and the axes' distance), or leaves the field out where it
    did not compute it. Test: two parallel holes Ø5.5 and Ø5.2, in a part and in an
    assembly (fails now: `parallel: false`).
  - **S152** (Sonnet): `asm_interference` with a component named that sits inside a
    subassembly says that pairs inside that subassembly are not checked from the parent,
    naming it and the way (run it in the subassembly). Test: a subassembly of two touching
    parts in an assembly, one of them named (fails now: "0 touching", no word).
  - **S148 (a)** (default model): `asm_component_list` and `asm_interference` on a parent
    warn when a subassembly's own document is open and dirty, or its child count differs
    from the one the parent reads, naming it and the way (`doc_save` it, `doc_rebuild
    {force}` the parent). Test: three components inserted unsaved in an open subassembly,
    the parent listed (fails now: the old children, no word).
  - **S148 (b)** (Sonnet): `doc_rebuild {force:true}` names the documents it left dirty,
    owned and foreign apart. Test: a parent with an owned and a foreign component, forced
    rebuild (fails now: nothing named).
  - **S153 (a)**, a probe (default model): when SOLIDWORKS' Measure gives nothing for a
    curve and a face, whether the curve crosses the face can be read (the curve against the
    face's surface); then distance 0 and the crossing point are reported. Test: a sketch
    spline crossing a cylindrical face (fails now: `NOT_SUPPORTED`). Not found: Open with
    the probe recorded.
  - **S153 (b)** (Sonnet): a body taken as a `model_measure` entity (by name or id), the
    distance the minimum over its faces with that face named; the `at`-for-body hint no
    longer points at a form the tool refuses. Test: a point and a body (fails now: refused
    twice).
  - **S111** (Sonnet): `asm_mate_list` gives a limit mate's limits beside its distance
    (`MinimumDistance` and `MaximumDistance`, an angle mate's `MinimumAngle` and
    `MaximumAngle`, which S110's refusal already reads). Test: a limit distance mate 5 to
    20 (fails now: no limits).
  - **S115** (Sonnet): `dimension_list` on an assembly lists the components' dimensions by
    the names `dimension_set` takes there, beside the assembly's own, capped as the tool
    caps rows with the rest counted; no new option. Test: an assembly whose component's
    dimension `dimension_set` sets (fails now: none listed).
  - **S165** (default model), filed 2026-11-29 from group 2's scenario test: a direction of
    count 1 set to the requested sense when the pattern is made, or the sense said unproven
    and the warning's way naming a count of 2 or more. Test: a pattern made with direction
    `-x` count 1 on a block whose +x side is off the body, its result's sense against
    SOLIDWORKS' own (fails now: `directionModel [-1, 0, 0]` reported, the count raised to 2
    forms at +x).
  - **S166** (default model), filed 2026-11-29 from group 2's scenario test: `dimension_set`'s
    warning names a spacing the batch set, the flip line only when the flipped sense puts the
    instances on the body. Test: a 2 x 3 pattern, its spacing 1 set so the column runs off
    the body in both senses (fails now: the flip line).
  - **S167** (Sonnet), filed 2026-11-29 from group 2's scenario test: the area ratio over the
    instances that formed, and the not-found line naming the empty place. Test: the entry's
    point 4 and 5 case (fails now: "x 3 seed copies").
- **Group 4, sketch reads and relations** (`SketchEditService.cs`, `SketchRelations.cs`,
  `SketchService.cs` `sketch_info`, `sketch_constrain`, `sketch_fillet`; added 2026-12-05,
  `AssemblyMath.cs` and `AssemblyService.cs` `asm_interference` for S190,
  `PropertiesService.cs` `equation_set` for S199):
  - **S190** (Sonnet), added 2026-12-05 and first, reported `ok` while wrong:
    `asm_interference`'s `components` filter matches a named component's descendants
    (`<name>/` as a prefix, in `AsmMath.Involves`), and the check line counts the pairs
    so matched. Test: a subassembly whose child overlaps a part of the parent, the
    subassembly named (fails now: `count: 0`, "0 of the N involve <sub>-1"); with several
    names, a child of a named subassembly against another named part counted too.
  - **S199** (default model), added 2026-12-05, reported `ok` while wrong: `equation_set`'s
    `volumeDeltaMm3` is the model's volume after the call less the volume read before it,
    whatever made the change; first find why it read 0 (likely a delta over the features
    the call drove, not the model). Test: an `equation_set` whose rebuild adds a body (the
    finding's case, a weldment member refilling a lost path segment from a new line, or the
    simplest case that adds a body), its delta equal to the two `model` volumes' difference
    (fails now: 0).
  - **S143**, a probe (default model): the finding's 8-line profile (3 lines fixed, 2
    horizontal, 1 vertical, a midpoint to the origin, 3 lengths); which read gives "under"
    (the sketch's solve status against its points' and segments' own) and whether the two
    refused dimensions were redundant to the fixed lines; then the status read right, or
    the refusal naming what already defines the entity. Test: that case (fails now: under,
    then both refused as over-defining).
  - **S147**, a probe (default model): what a dimension `D1` of value 0 that no call made
    is (an offset's or a converted entity's own parameter, a hidden dimension); then the
    results say what it is or leave it out. Test: a `horizontal` between two circle centres
    and dimensions to a converted line (fails now: `D1` 0 in `sketch_info` and the
    extrude's dimensions).
  - **S154** (default model): `sketch_info` names relations whose external reference is
    lost (dangling) and does not read such a sketch fully defined; `sketch_finish`'s
    warning says "dangling relation" where SOLIDWORKS knows it. Test: `collinear` to a
    base feature's edge, the base outline changed under it (fails now: `fully`, nothing).
  - **S65 (p)** (default model): `dimension_set` of a dimension of the open sketch is made
    (the sketch solved and the value read back) instead of refused; no new option. Test: an
    open sketch's `D1` 10 set to 12, its line 12 (fails now: refused for the open sketch).
  - **S65 (q)** (Sonnet): `sketch_fillet` takes `corners: [{at, radiusMm}, ...]` beside one
    corner, each checked as one is now, all or none. Test: four corners of a rectangle in
    one call (fails now: one corner a call).
  - **S65 (n)** (default model): a sketch dimension takes a model vertex or edge as an
    entity, as SOLIDWORKS does, its value read back. Test: a horizontal dimension from a
    sketch circle's centre to a model vertex (fails now: refused "needs sketch_segment or
    sketch_point or origin").
  - **S173** (default model), filed 2026-11-30 from group 3's scenario test: `model_measure`'s
    `crossingsMm` gives every point where the curve meets the face, both walls for a line
    through a hole. Test: the level line at y 10 from x -30 to -10 across the Ø5.5 hole at
    x -20, both crossings expected (fails now: [-17.25, 10, 0] only).
  - **S174** (Sonnet), filed 2026-11-30 from group 3's scenario test: `model_measure`'s
    refusal of a name that resolved to a feature names `{type:'body', name}` when a body of
    that name exists; no new option. Test: `b: {name:'Box'}` where the body and the feature
    that made it are both named Box (fails now: refused "resolved to feature 'Box' ...", no
    word of `type:'body'`).
  - **S195** (Sonnet), added 2026-12-05: `sketch_finish` of a sketch SOLIDWORKS dropped on
    exit (no segments) reads back whether the sketch feature still exists and says it is
    gone. Test: `sketch_start`, `sketch_finish` with nothing drawn (fails now:
    `"segments":0` and nothing more; the next `feature_delete` of that name
    `ENTITY_NOT_FOUND`).
  - **S64 (r)** (Sonnet), added 2026-12-05: `sketch_constrain`'s refusal of a linear
    dimension between two parallel lines at distance 0 (collinear) names that and says to
    draw the line off first. Test: a line made `parallel` to a construction line it lies
    on, a 4.5 dimension between them (fails now: "Check that the entities can carry this
    dimension").
  - **S181** (default model), added 2026-12-05: S42's mirrored-shape warning measures a
    segment's move against the geometry read just before the dimension (after the earlier
    steps solved), and leaves out a segment the dimension itself places (an arc owning the
    dimensioned centre point). Test: the finding's case (2), an arc whose centre is freed
    and then dimensioned from the origin, every corner right (fails now: "'Arc2' moved 7.44
    mm for a value that changed by 2.837 mm ... mirrored shape"); S42's own test still
    warning on a real mirror.
  - **S184 (a)** (default model), added 2026-12-05: `sketch_info` lists each relation with
    the entities it holds (from `RelationManager.GetRelations` and each relation's
    `GetEntities`), the model edges and external entities named, the hidden reference
    curves of converted entities and model-edge relations counted apart, an id per
    relation for (b); a field in the result. Test: a coincident from a line's end to a
    model edge (fails now: `"coincident":1` only).
  - **S184 (b)** (default model), added 2026-12-05: `sketch_delete` takes a relation (its
    id from `sketch_info`) or a dimension of the open sketch by name, deleting that one
    alone, read back; paid for by trimming. Test: that coincident deleted, the
    over-defining dimension then made (fails now: no way; `SketchConstraintsDelAll` takes
    a second relation).
  - **S65 (t)**, a probe (default model), added 2026-12-05: how SOLIDWORKS 2023 leaves a
    sketch discarding its changes (the UI's "Exit Sketch, discard changes"; the API's
    `InsertSketch`/`EditSketch` forms, an undo to the sketch's entry); then
    `sketch_finish {discard:true}`, the features after it as before, paid for by
    trimming. Test: a sketch edited, finished with `discard`, the volume unchanged (fails
    now: no option; `doc_undo` reopens the sketch). Not found: Open with the probe
    recorded.

Groups 5 to 8 of 2026-12-05 were regrouped 2026-12-18, on the owner's third answer, none of them
started: the groups below, most important first, hold their 44 steps and the steps added that
day. An item's older line that names group 5, 6, 7 or 8 means the groups of 2026-12-05; *Where
the run stands* is the order.

- **Group 5, results reported `ok` while wrong: assemblies and configurations**
  (`AssemblyService.cs`, `AssemblyMath.cs`, `PropertiesService.ConfigTable.cs`,
  `PropertiesService.cs` `equation_set`, `ReviewService.cs`, `DocumentService.cs` saves):
  - **S134** (default model), as written in the run of 2026-11-21: a save in place of a
    library feature part already known dissolved is refused before writing. Test: an owned
    copy of a shipped profile, `doc_save {mode:"copy"}` to a `.sldprt`, then `doc_save` in
    place: refused, the `.sldlfp` unchanged and reopening with its sketch (fails now:
    overwritten, then `VERIFY_FAILED`).
  - **S263** (a probe, default model), added 2026-12-18: why `GetSystemValue3` with a
    configuration named gives 0 where that configuration is not active (`ValuesIn`): never
    rebuilt since the open, or the call's form; then the value read right, if need be by
    activating each configuration and putting the active one back, or the cell left empty with
    a warning that it was not read. Never a 0 that was not read. Test: a part with three
    configurations of one length (100, 150, 400), saved, closed and opened again,
    `config_table` with no rows (fails now: 0 for the two not active).
  - **S209** (default model), added 2026-12-18: `asm_interference` rebuilds what is pending in
    the assembly and its components before it detects, as a forced rebuild does, and says so;
    on a document it may not rebuild, the result carries a warning that the geometry may be
    older than its parts. Test: an assembly whose part was grown into its neighbour by
    `dimension_set` through the part's own document, then `asm_interference` (fails now: the
    pairs of before); the `includeCoincident` case of a component just moved and fixed.
  - **S208, S210 (a), (c) and (e)** (default model), added 2026-12-18: with several names the
    check line says "among" them and counts apart the pairs that involve only one of the
    names, so a clash with the rest is never read as none; `listed`, `overlapping` and
    `touching` are given for what the filter kept, the whole assembly's beside them; a nested
    name is matched as SOLIDWORKS lists it ((e): first the test, as S190's fix may hold it
    already); unfiltered, the check line says that pairs inside each subassembly are not
    included ((a)); a target that is open but not active is activated first, and one loaded
    only as a component is refused naming `doc_open` ((c)). No new option. Test: two parts
    named, each overlapping a third (fails now: "0 of the N involve", `count: 0`, no word).
  - **S194** (Sonnet): each `asm_interference` pair says when one of its bodies is hidden
    in its part (`hidden: true` per pair) and the check line counts them. Test: a part with
    a hidden body overlapping another component (fails now: the pair listed, no word).
    Added 2026-12-18: a component hidden in the assembly is marked as well as a body hidden in
    its part (36 of 121 pairs, met again 2026-12-15); one left out because it is hidden is
    said.
  - **S219** (default model), added 2026-12-18: `asm_mate_list` and `model_review` report a
    mate whose entity has no component as in error ("its component is gone"), `inError`
    counting it; (b) `asm_component_list` right after an open with a pending rebuild marks
    `constrained` as read before it. Test: a subassembly swapped on disk for a copy that lacks
    a child mated from outside (fails now: `inError` 0, review clean).
  - **S257** (Sonnet), added 2026-12-18: `model_review` lists the references missing on disk
    at any level, as `doc_open` does, as errors. Test: an assembly whose subassembly's part
    file was renamed away (fails now: 0 errors, 0 warnings).
  - **S252** (default model), added 2026-12-18: `equation_set` takes `configs: this | all`
    (default `all`, what it does now) through `SetEquationAndConfigurationOption`, reads the
    value back in every configuration it wrote, and names them; with `all` on a document with
    more than one configuration whose values differed before, it warns which were overwritten.
    Paid for by trimming. Test: a global 150 in one configuration and 400 in another, set to
    200 with `this` (fails now: no option, both overwritten, no word).
  - **S253** (default model), added 2026-12-18: `asm_component_set` takes the same `configs`
    for `configuration` and `suppressed`, as `feature_suppress_set` has, and with `this` names
    the assembly's configurations left as they were. Paid for by trimming. Test: an assembly
    of two configurations, a component's configuration set (fails now: the other keeps the old
    one, no word).
  - **S229** (default model), added 2026-12-18: `asm_mate_add` takes the same `configs`: with
    `this` the mate is suppressed in the others; the result names the configurations it is
    active in. Paid for by trimming. Test: a mate added in one of two configurations (fails
    now: active in both, no word).
  - **S191** (default model): `distance` and `angle` mates with `flip` not given keep the
    side the component is on: when the solve lands on the far side (S83's check), the mate
    is made again flipped, once, and the result says so; `flip` given is taken as given; no
    new option. Test: a subassembly inserted at its exact place, a distance mate to where it
    is (fails now: moved to the mirror side, warned).
    Added 2026-12-18: met in eight more entries, the costliest of a job's mates. A rule seen
    on build `20261217-164952`, to test first: without `flip` the component lands on the
    positive side of the second plane's normal as the result prints it; where it holds, the
    side is known before the solve and the second mate is not needed. The warning's "before"
    is the component's place at the call, not a deleted mate's.
  - **S118** (a probe, default model), added 2026-12-18: the rows `equation_list` did not
    judge on 2026-12-09 (a row over a dimension, over a name with no row, a single row); then
    the sign widened to those it can judge with no false alarm, by unit tests, else the
    warning not given and the item says which rows stay unjudged. The widened sign was seen
    right live on 2026-12-13. Test: the interop-free rule on those rows.
  - **S252 again** (a probe, default model), added 2026-12-19, its fix of 52f46eb failed in a
    working session: the failing case first, a part of two configurations, the second just made
    by `config_add` and active, a global driving a dimension, `equation_set {configs:"this"}` to
    `0mm` and to `18mm` (fails now: `FEATURE_FAILED` "SOLIDWORKS rejected the equation ... though
    the equation is valid", the value written in the active configuration and not rolled back,
    the hint naming a restart). The probe finds which check judges the write rejected (the
    read-back over an `IEquationMgr` taken before the configuration was made or shown, the
    option read in a configuration just added, a value of 0) and makes it read right. In every
    case: a refusal after a write puts the value back, or the result says it was written,
    never an error over a changed model; the restart hint only where S92's state shows (an
    equation known good refused too). Files: `PropertiesService.cs` (`equation_set`,
    `RowsBefore`, `EquationRowBefore`). Tests after: that case, and
    `ConfigurationLiveTests.Equation_set_writes_the_active_configuration_only_with_this_and_names_what_all_overwrites`
    still passing. Not found: the refusal made true (rolled back, no restart in its hint), the
    item Open with the probe recorded.
  - **S269** (Sonnet), added 2026-12-19: `config_activate`'s result gives the model's volume
    after the switch (`volumeMm3`, read as `config_table` reads it) and its change from the
    configuration left (`volumeChangeMm3`), so a switch that changes the model unasked can be
    seen; fields in the result, no description change unless paid for by trimming. Test: a
    part of two configurations of different volumes, `config_activate` to each, the fields
    equal to `model_mass`'s volume and to the difference (fails now: no field). Files:
    `PropertiesService.cs` (`ConfigActivateAsync`), its result type. Not: a warning of its own
    (the owner chose the field alone, 2026-12-19).
- **Group 6, the connection, false alarms and the cost of a session** (`SwContext.cs`,
  `DocumentRegistry.cs`, `SessionService.cs`, `SessionNotes.cs`, `Com/StaDispatcher.cs`,
  `Com/OperationContext.cs`, `DocumentService.cs` `doc_list`):
  - **S109** (a probe, default model), added 2026-12-18: what makes a reached SOLIDWORKS leave
    the running object table (unsaved work lost each time): the server's own pointer kept and
    tried after the table lost it (whether the process still answers through it), then a walk
    of every face of a large assembly repeated with S238's flag held and not, a second server
    process attached, and ten idle minutes. Found: the pointer kept alive or the table entered
    again, so `sw_connect` recovers it. Not found: S109 parked again with the probe recorded,
    S231's wording the way out. Half a day at most.
  - **S231** (default model), added 2026-12-18: `0x800706B5` and `0x800706BA` answer
    `NOT_CONNECTED`, the hint saying that SOLIDWORKS left the running object table while it
    runs, that a reconnect does not recover it, and that the user saves from its window and
    restarts it; "it closed or crashed" only when the process is gone; `sw_status` keeps
    answering with that note. In an interop-free rule with unit tests (fails now: the raw
    `INTERNAL`, "still starting").
  - **S150 (a)** (default model): `NOT_CONNECTED` where the one `SLDWORKS.exe` is out of the
    running object table, has no main window and started 3 minutes or more before names it
    a leftover of a closed SOLIDWORKS ("end SLDWORKS.exe (pid …) and start SOLIDWORKS from
    its exe"), in an interop-free function with a unit test (not made live). Test: the
    rule's cases, a 4 h old windowless process and a 30 s old one (fails now: "still
    starting" for both).
    Added 2026-12-18: an empty `MainWindowTitle` is no sign alone (a fresh SOLIDWORKS read it
    empty for 170 s): the rule also asks for no visible top-level window by `EnumWindows`, and
    names the working set.
  - **S189**, a probe (default model), added 2026-12-05, right after S150 (a), in the same
    function: whether SOLIDWORKS 2023 started from its exe enters the running object table
    late or never (the server's own `GetActiveObject` tried over time); then
    `NOT_CONNECTED` where the process has a main window, no `-Embedding` and started 3
    minutes or more before says "not in the running object table: restart SOLIDWORKS"
    instead of "still starting", in the interop-free rule with a unit test. Test: the
    rule's cases, a windowed process 8 min old not in the table and one 30 s old (fails
    now: "still starting" for both). Bears on S89 (Waiting): its proof stays as it is.
    Added 2026-12-18: met 55 minutes after a start from the shell (2026-12-15), an unattended
    run stopped by the wording: the message says that the user has to save, close and restart
    SOLIDWORKS, and that waiting does not help.
  - **S150 (b)** (Sonnet): `sw_status` reports the attached process's id and start time,
    from the process the server is attached to, and lists any other `SLDWORKS.exe` as
    leftovers. Test: `sw_status`'s pid equal to the attached one's (fails now: no pid; the
    start time of the first process found).
  - **S60 (e)** (Sonnet), added 2026-12-05: `sw_status` reports free physical memory and
    the attached SOLIDWORKS' working set and private bytes (fields), and warns when free
    memory is under 1 GB or the working set under half the private bytes (paging), naming
    a restart. Test: the fields present and matching the process's own counters (fails
    now: none). S60 stays parked for (a).
  - **S81** (default model), added 2026-12-18: the lead first: the stamp is recorded after a
    write only, so a read tool that moves it (`asm_interference`, `view_screenshot`) makes the
    next write warn of the user. After every call, reads too, a document that was clean at the
    bind gets the stamp it now has (`StampSeen`), `ServerWritesStamp` and `doc_undo`'s limit
    left as they are; the same for `config_activate` and `vba_run`. Test: `asm_interference`
    on an assembly of two parts, then `doc_save` (to fail now with "was modified outside this
    server"; where it does not, the same after `view_screenshot`, `config_activate` and a
    forced rebuild, the stamp logged after each); a change made through the API outside the
    server still warns.
  - **S267** (default model), filed 2026-12-18 from group 4's scenario test: `sketch_finish
    {discard}` records the stamp it leaves as the server's, and `doc_undo`'s refusal after it says
    the undo stack ends at the discard. Test: a part the server made, its sketch edited and
    discarded, then `doc_undo` (fails now: `NOT_OWNED`, "someone else").
  - **S251** (a probe, default model), added 2026-12-18: which call sets the save flag:
    `asm_interference`, `model_measure`, `view_screenshot`, `edge_list`, the open of an
    assembly with a pending rebuild, `asm_insert` and `asm_component_set` of a part in another
    configuration; then `doc_list`, `sw_status` and `doc_close` say that a document is dirty
    from the server's reads or from its opening only. The flag itself is not cleared: a wrong
    clear would lose a user's edit. Test: an assembly saved, `asm_interference`, `doc_list`
    (fails now: `dirty: true`, no word).
  - **S139**, a probe (default model): which call leaves a drawing dirty after a save (the
    save as, the PDF export, the drawing's rebuild touching its part's cut list); then that
    call says so, or leaves the flag as it found it. Test: a drawing saved as, then exported
    to PDF, `doc_list` reading it clean (fails now: `dirty: true`).
    Added 2026-12-18: after S251, with its result: a drawing is its third case.
  - **S149 (b)** (default model): `doc_list` takes a filter (owned, dirty), and `sw_status`
    lists the owned and the dirty documents in full and counts the rest ("31 more open;
    doc_list lists them"). Test: 36 documents open, `sw_status` listing only the owned
    and dirty ones (fails now: all in full).
    Added 2026-12-18: the most met cost (nine entries, 20 000 characters a call). With it S149
    (c), in the same form: `asm_component_list` takes the filter of a name prefix and of
    components not fully constrained, and `doc_rebuild`'s `leftDirtyForeign` is a count with
    the first five names; no stale `TIMEOUT` note on a call that answered. Paid for by
    trimming.
  - **S177 (a) and (b)** (default model), added 2026-12-05: a call whose tool is marked
    `ReadOnly` (30 tools) waits up to 120 s for its turn; a write still 20 s
    (`MaxQueueWait`, `SWMCP_QUEUE_WAIT_S`), as the state may change behind it; the BUSY
    message reads the blocker's time right, naming the calls queued ahead when the one
    running started after this call was queued ("running for 3 s" against 20 s waited).
    Tests: offline, on `StaDispatcher` with a 25 s blocker, a read queued behind it starts
    and a write is BUSY at 20 s (fails now: both BUSY), and the message's times with two
    calls queued ahead.
  - **S193** (default model), added 2026-12-05: `doc_activate` by a handle whose document
    pointer went stale resolves the handle again by its path or title before
    `DOC_CLOSED`, and returns that handle. Test: a targeted document closed and opened again
    outside the server (by the test through the API), then `doc_activate` by the old handle
    (fails now: `DOC_CLOSED`, while by title it works).
  - **S236** (default model), added 2026-12-18: a `doc` path that names a document loaded only
    as a component of an open assembly is taken as `doc_activate` takes it, or refused naming
    `doc_open {readOnly}`; a running call whose SOLIDWORKS used no CPU past its limit is
    reported as hung by `sw_status`, its time from the clock, not from the polls. Test:
    `feature_list {doc:<a component's path>}` (first whether it still hangs since S238); the
    hung rule by unit test.
  - **S240** (Sonnet), added 2026-12-18: a window with no title and no button is left out of
    "Dialogs seen" and of `sw_status`'s note (`OperationContext.DescribeSeenDialogs`). Test:
    offline, such a window beside a real dialog (fails now: both named).
  - **S188 (a)** (default model), added 2026-12-05: `sw_connect {launch:true}` checks that
    its caller is still there (the call's cancellation) before it starts SOLIDWORKS, and
    starts nothing when it is not. Test: offline where the launch is behind an interface,
    else live with the token cancelled before the start (fails now: SOLIDWORKS started,
    `recentOps` "completed (after the caller gave up)").
  - **S188 (b)** (default model), added 2026-12-05: `doc_open` of a STEP answers SOLIDWORKS'
    "not a STEP AP203 or AP214 file. Do you want to continue ?" Yes by its own dialog rule
    (the call asked for that import), and a `doc_open` completed after its caller gave up
    names in `recentOps` the document it opened, or says none is open. Test: a STEP AP242
    file where SOLIDWORKS 2023 can write one (else the dialog rule by unit test), opened
    with no dialog (fails now: `DIALOG_BLOCKING`).
  - **S271** (default model), added 2026-12-20 from group 5's check, a point reported `ok`
    while wrong in `equation_set`'s files, taken into the next group by the run's rule: as its
    item's "Decided" line says, the dimensions the written rows drive read back after the
    write, one that differs from its row an error with the write rolled back. Test: the
    item's case (fails now: `ok`, the model unchanged).
  - **S272** (Sonnet), added 2026-12-20 from group 5's check, of the configs work of S253
    and S229: `feature_suppress_set {configs:"all"}` names the configurations whose state it
    changed besides the active one, as S253's result does. Test: a mate suppressed in one of
    two configurations, unsuppressed with `all` (fails now: `previous` only, no word).
  - **S279** (Sonnet), added 2026-12-20 from S177's step, in `StaDispatcher.cs`: a call's record
    written before its task completes, as its item's "Decided" line says. Test: the item's.
  - **S275 again (2)** (default model), added 2026-12-20, its fix of group 6 not holding on build
    `20261220-085932`: as its item's "Decided" line of that day says, the paging warning rests
    on a sign of paging. Test: the item's failure case as a unit test of the rule (a trimmed
    working set with memory free gives no warning), then the M0 status tests.
  - **S282** (Sonnet), added 2026-12-20 from group 6's check: its three wordings, (a) to (c), as its
    item's "Decided" line says. Tests: each message's text, live where the case is cheap.
- **Group 7, results reported `ok` while wrong: parts, sheet metal and drawings**
  (`SheetMetalService*.cs`, `FeatureService.Fillets.cs`, `CircularPatternSense.cs`,
  `SketchEditService.cs`, `DrawingService*.cs`):
  - **S248** (default model), added 2026-12-18: `sheetmetal_flatten` measures the flat in its
    own plane (the flat face's outline along its longest edge and across it) and gives the
    sheet's thickness; the DXF export's check uses the same. Test: a 1.2 plate of 200 x 100 on
    a plane at 30 deg, flattened (fails now: the axis-aligned box and a false thickness).
  - **S260** (default model), added 2026-12-18: `feature_fillet` fails and rolls back, naming
    the bodies, when an edge asked for has no round (the code 13 among its warnings, or no new
    face beside that edge), as `feature_chamfer` does; (b) no "0 mm wide" warning on a disc's
    rim. Test: one edge on each of two bodies in one call (fails now: `ok`, one body rounded);
    a plain disc's rim (fails now: the warning).
  - **S234** (default model), added 2026-12-18: with `propagate:false`, the new face's extent
    along the edge against the edge picked: longer by more than the radius, a warning naming
    both lengths. Test: the finding's case, a 5 mm stretch collinear with a 30 mm edge past a
    tangent boss (fails now: `ok`, 30 mm rounded).
  - **S249** (a probe, default model), added 2026-12-18: whether the profile's ends can be
    related to the edge's when the flange is made (collinear or coincident to the edge's
    vertices in `sheetmetal_edge_flange`'s sketch), so a wider base takes the flange with it;
    then it is made so for a flange of the whole edge, and the result says whether it follows.
    Test: a flange on a 100 edge, the base made 140 (fails now: the flange 100 long, `ok`).
    Not found: the result warns that the profile keeps its length, and the item stays Open
    with the probe recorded.
  - **S247** (default model), added 2026-12-18: the growth read on the new faces of the flange
    or the bent leg (their reach along the sheet's normal from the edge or the bend line), not
    on the part's box, in `sheetmetal_edge_flange`, `sheetmetal_bend` and
    `sheetmetal_miter_flange`; the bend's hint names `flip`; "Rollback incomplete" only for a
    feature still in the tree. Test: a pan's second pair of flanges, and a second bend back
    toward the first leg (fail now: `VERIFY_FAILED`, the geometry right).
  - **S270** (default model), added 2026-12-19, reported `ok` while wrong, after S247 in the
    same file: `sheetmetal_bend` draws its bend line with `AddToDB` on (no inference, so no
    relation to an origin or vertex the line was not on, as `DrawingService` draws a section
    line), and reads the line's ends back after the solve and the feature, warning naming the
    end and the distance when one moved more than the merge tolerance (S140's check); a clause
    in the description on the side it folds to (the material side, not the sketch normal: read
    live first), paid for by trimming. Test: a bend line starting 0.26 mm from the part's
    origin (fails now: its start on the origin, `ok`, the fold 0.26 mm off), and one ending
    0.5 mm from a vertex (fails now: snapped, the fold off). Files:
    `SheetMetalService.Bend.cs`, `SheetMetalTools.cs`.
  - **S198** (default model): `sheetmetal_edge_flange` kept by `keepOnFailure` reads the
    feature's rebuild state and the body check before it reports, and warns of each; no
    refusal of edges meeting at a corner. Test: four edges meeting at corners (fails now:
    the volume only, while the feature carries error 51 and the body six faults).
    Added 2026-12-18: met again three times, once `ok` with no `keepOnFailure`: the body check
    runs after every flange call, kept or not.
  - **S228** (default model), added 2026-12-18: (a) an `{at}` in a point dimension
    (`vertical`, `horizontal`) that finds no point within its tolerance is refused, naming the
    nearest point and segment, not given to the segment; (b) a bare `{at}` in an open sketch
    resolves to a sketch point first; (c) the hint names two points 0 apart in that direction.
    Test: the finding's `[0,43.5]` beside a point at `[1,43.5]` (fails now: `ok` on the
    slanted line).
  - **S223** (Sonnet), added 2026-12-18: the check line of `feature_pattern_circular` names
    the side of the first copy in model terms (its centroid's direction from the axis) in
    every form. Test: the same rib pattern with and without `reverse`, two different lines
    (fails now: the same words).
  - **S222** (default model), added 2026-12-18: the clearance check takes a dimension's lines
    and arrows with its text (`GetLineAtIndex`, `GetArrowHeadAtIndex` of the display
    dimension's data, probed first). Test: a chain dimension whose line runs into the title
    block, its text outside (fails now: "clear of ... the title block").
  - **S136**, a probe (default model): whether SOLIDWORKS lists a section line's letters as
    annotations of the parent view, or gives their place another way (the section line's
    ends), so the overlap check counts them; then they are counted and warned of (or moved).
    Test: a vertical cut drawn after a hole table whose letter falls on the table (fails
    now: "no overlaps"). Not found: Open with the probe recorded.
  - **S239** (Sonnet), added 2026-12-18: holes that have a mark are skipped and counted
    (`alreadyMarked`), so a second call adds 0 and says why. Test: the call twice on a view of
    four holes (fails now: 8 marks).
  - **S262** (Sonnet), added 2026-12-18: 0 marks added on a view with circular edges seen
    face-on and no mark there: a warning that names the long session's state and the restart.
    Not made live on purpose (30 drawings): the rule by unit test. Right after S239, whose
    count it reads.
  - **S135** (default model), as written in the run of 2026-11-21: a table with no `atMm`
    is placed by the views' free-space search, clear of the title block, or warned with an
    `atMm` hint. Test: a hole table with no `atMm` below a 1:2 plan (fails now: over the
    title block).
  - **S283** (default model), added 2026-12-20 from group 6's check: the feature tools name the
    configurations a new feature comes in suppressed in, as its item's "Decided" line says. Test: the
    item's (fails now: `ok`, no word).
  - **S284** (a probe, default model), added 2026-12-20 from group 6's check: which property the
    cut-list cells read and what gives the metres; then the cells in the document's units, or a
    warning, as its item says.
  - **S285** (a probe, default model), added 2026-12-20 from group 6's live tests: S281's AP242 import
    that hung once, as its item's "Decided" line says.
  - **S286** (Sonnet), added 2026-12-20 from group 6's second check: `doc_activate`'s note and
    `doc_close`'s refusal worded as S282 (a)'s, as its item's "Decided" line says. Test: the item's.
  - **S262 again (2)** (default model), added 2026-12-21, its fix of group 7 not holding on build
    `20261221-040058`: the warning fired on a view whose every hole was marked, as `FaceOnCircles`
    counts a countersunk hole's two concentric circles (and a through hole's far circle) per edge,
    not per centre. As its item's "Decided" line of that day says: circles counted per centre,
    the warning only where a centre carries no mark. Test: `CenterMarkRuleTests` with a countersunk
    hole's two circles on one marked centre (fails now: the warning), then the `drw_center_marks`
    live tests with a countersunk hole's view.
  - **S287** (default model), added 2026-12-21 from group 7's check: `sheetmetal_edge_flange`'s
    check names the profile's length dimension as `dimension_list` reads it, as its item's
    "Decided" line says. Test: the item's.
  - **S288** (Sonnet), added 2026-12-21 from group 7's check: S284's metre rule leaves angle
    properties out, and `weldment_member` warns of metre folder names by the same rule, as its
    item's "Decided" line says. Test: the item's.
  - **S289** (default model), added 2026-12-21 from group 7's check: the outside reopen of a
    server-made part detected the same whatever the first call, as its item's "Decided" line says.
    Test: the item's.
  - **S290** (Sonnet), added 2026-12-21 from group 7's check: two hints, `feature_fillet`'s S260
    refusal and `sheetmetal_bend`'s line too near the sheet's edge, as its item's "Decided" line
    says. Test: the item's.
  - **S262 again (3)** (default model), added 2026-12-21, its second fix not holding on build
    `20261221-072222`: in a top view (up −Z) no mark was matched to any centre, while a front view
    (up +Y) held. As its item's "Decided" line of that day says: the mark's centre mapped to the
    sheet through the view's own orientation, or matched in the view's plane on both sides alike.
    Test: the `drw_center_marks` live tests on a top view (up −Z), a front view and a right view,
    every hole marked (fails now on the top view: the warning), and one hole unmarked warned.
  - **S291** (Sonnet), added 2026-12-21 from group 7's second check: `sheetmetal_bend`'s check
    line compares the expected reach it names, or leaves the figure out, as its item's "Decided"
    line says. Test: the item's.
- **Group 8, assembly mates, measures and moves** (`AssemblyService*.cs`, `MeasureService.cs`,
  `InspectService.cs` `face_list`, `EntityResolver.cs`):
  - **S265** (default model), filed 2026-12-18 from group 4's scenario test, reported `ok` while
    wrong: `model_measure` of a plane and a body counts a face that crosses or touches the plane
    as 0, and a face that gives no distance is measured otherwise, never skipped. Test: a 100 × 20
    × 60 block centred on the origin against the Right plane (fails now: 50).
  - **S266** (default model), filed 2026-12-18 from group 4's scenario test, reported `ok` while
    wrong: `model_measure` of a sketch arc against a cylindrical face gives the least distance
    over the arc's own span as `distanceMm`. Test: the entry's two arcs, 4.178 and 3.25 (fails
    now: 4 both).
  - **S197 (a)** (Sonnet): `model_measure` of two parallel planar faces gives their normal
    distance beside `parallel: true`, in a part and between components. Test: two
    components' facing parallel faces (fails now: `angleDeg: 0, parallel: true`, no
    distance).
  - **S197 (b)** (default model): a component taken as a `model_measure` entity (the least
    distance over its bodies, the face named, as S172 does for a part's body) and a
    component's body by its name (`{type:"body", component, name}`); no new option. Test:
    two components (fails now: refused "resolved to component").
    Added 2026-12-18: with it S203, the same reference: `{type:"body", name, component}` taken
    as that component's body, not as its feature.
  - **S196** (default model): on an over-defined `asm_mate_add`, the hint lists the other
    mates that went into error and says a conflict among existing mates is likely when none
    of them touches the new mate's components; a failed mate's rollback puts the component
    back where it was read before the call, or says it did not. Test: two existing mates
    that disagree, then a new mate on another component (fails now: the hint blames both
    sides being fixed; the component left moved after "Rolled back").
  - **S183** (default model): `asm_mate_add`, `asm_component_move` and `doc_rebuild` read
    every component's transform before and after (and the volume of parts with in-context
    features), and name each one the call did not name whose placement or volume changed,
    with a warning when one moved by more than 1 mm or 1 % of its box. Test: a mate that
    moves a frame whose in-context features another part references (fails now: `moved:
    [<frame>]` only); a part edit that moves a mated component.
  - **S178** (default model): every point a result gives for a component names its frame
    (`asm_mate_add`'s `pickMm` as the assembly's, labelled), and `face_list
    {where:{component, near}}` reads `near` in the component's coordinates, as `at` with
    `component` does (the server's instructions, rule 4). Test: a component turned in the
    assembly, `face_list` by a part-coordinate point (fails now: no face found).
  - **S220** (Sonnet), added 2026-12-18: a subassembly named in `face_list`, `edge_list` or
    `vertex_list` matches its descendants' faces, read as S190's fix reads names (`AsmMath`),
    and a name that matches nothing warns. Test: a subassembly of two parts, its lowest plane
    face asked (fails now: `total: 0`).
  - **S255** (Sonnet), added 2026-12-18: `asm_component_list`'s `mates` counts mates that name
    a descendant too, apart (`matesToChildren`); each entity of `asm_mate_list` carries its
    point, its frame named as S178 gives it. Test: a subassembly mated by its parts' faces
    (fails now: `mates: 0`).
  - **S232** (a probe, default model), added 2026-12-18: what `constrained` reads for a
    component held by distance mates; then the flag right (`fully` where no freedom is left),
    or the result saying that a distance mate's flip is counted. Test: three planes, one
    coincident and two distances (fails now: `under`). Not found: Open with the probe
    recorded.
  - **S233** (a probe, default model), added 2026-12-18: a part inserted into an open
    subassembly, saved, the parent force-rebuilt: which step makes the parent's component tree
    read the new child (the parent's own reload, `ReloadOrReplace` of the component, a close
    and a reopen); then the warning names the step that works, or the tool does it. Test: that
    case (fails now: 11 children against 12 after what the warning asks).
  - **S210 (b) and (d)** (default model), added 2026-12-18: (b) a probe of touching pairs
    across a subassembly's boundary, then they are listed or the check line says they are not;
    (d) each overlap's box in the result, beside its volume. Test: a part resting on a
    subassembly's child (b); two cubes overlapping by a known box (d) (fails now: no box).
  - **S254** (default model), added 2026-12-18: a symmetric mate of planes refused is tried
    once with the other alignment; the hint names alignment, and that two faces of one
    component are not taken. Test: two components' planes facing opposite ways about an
    assembly plane (fails now: `FEATURE_FAILED`, status 0).
  - **S243** (default model), added 2026-12-18: `{component, type:"axis", at}` on a
    cylindrical or conical face resolves to its axis for a mate and a measure; no new option.
    Test: a concentric-free distance mate from a plane to a hole's axis (fails now: refused).
  - **S259** (a probe, default model), added 2026-12-18: a part replaced by one modelled anew
    with the same holes: whether a failed mate can be re-pointed to the face at the same place
    (`EditMate` or a new mate and the old one deleted); then `asm_replace` does it and names
    each mate, or warns how many are in error and that only a copy of the old part keeps them.
    Test: a plate on two concentric mates and a coincident one, replaced (fails now: all in
    error 51).
  - **S244** (default model), added 2026-12-18: the check of `asm_structure {kind:"form"}`
    follows the components by their persistent ids, not their names; a form that fails is
    dissolved, its leftover named when that fails. Test: the finding's case, four mated parts
    and a fifth, with `saveTo` (fails now: `VERIFY_FAILED`, the virtual subassembly left).
  - **S186 (a) and (b)** (default model): `asm_insert {like: <component>}` places the new
    component at that component's transform (the replace of a part inside a virtual
    subassembly, with `asm_component_set {suppressed:true}` of the old one); paid for by
    trimming. (b) a probe of resolving a suppressed virtual component (`SetSuppression2`
    returned 2): resolved, or the refusal saying it is virtual. Test: a STEP import's
    nested part suppressed and a new one inserted `like` it, origin within 0.001 mm (fails
    now: no option).
  - **S292** (Sonnet), added 2026-12-21 by the sort of group 7's third check (`SheetMetalService.Bend.cs`,
    outside the group's files, as group 7 is done): `sheetmetal_bend`'s check line measures the
    reach on the moving side only, above the face, and names the window as it is, as its item's
    "Decided" line says. Test: the item's.
- **Group 9, rebuild faults, references, saving and deletes** (`ReviewService.cs`,
  `DocumentService.cs`, `OpenService.cs`, `PackService.cs`, `FeatureManagementService.cs`,
  `PropertiesService.cs`, `AutomationService.cs`):
  - **S297** (default model, a probe then a fix), added 2026-12-22 by the sort of group 8's check,
    first in the group, reported `ok` while wrong: `doc_open` of a STEP cuts decimals off on a
    system with a decimal comma (radius 2.75 read as 2). First the test that fails; then whether the
    separator can be set for the import only, inside the SOLIDWORKS process or by its own import
    options, never by changing the user's Windows regional settings, not even for a moment. Not
    found: a warning on every STEP import where the decimal separator is not a point, saying the
    numbers may be cut and how to import right, or the import held against the file's own numbers.
    S5's surfaces read again with it. Test: a part with a hole of radius 2.75 exported by
    `model_export` and opened by `doc_open`, volume and radius read (fails now: radius 2).
  - **S180**, a probe (default model): what `model_review`'s `needs_rebuild` reads on an
    assembly right after a forced rebuild with no errors (a part's dirty flag, the load
    warning, a flag the rebuild leaves); then cleared by the rebuild, or the warning naming
    what needs it. Test: `doc_rebuild {force:true}` then `model_review` (fails now:
    `needs_rebuild`). Not found: Open with the probe recorded.
  - **S179 (b) and (d)** (Sonnet): every call whose rebuild reports problems lists
    `featureErrors` (where it now says "The rebuild reported problems; feature_list shows
    features with errors"); `doc_rebuild` lists warnings apart from errors and names a
    fault inside a subassembly by its component's path. Test: a value set back after a
    break, the call's `featureErrors` (fails now: the generic line); an in-context part's
    warning in a subassembly (fails now: under `errors`, named by the subassembly).
  - **S179 (a) and (c)** (default model): `model_review` warns of a sketch used by a feature
    whose contour is no longer one closed loop (S120's contour read) and of an offset or
    converted loop that gained segments; a driven sketch that fails says whether its contour
    is still a closed loop. Test: the finding's zero offset of a face's loop, a cut before
    it notching the face (fails now: 0 errors, 0 warnings).
    Added 2026-12-18: with them S179 (f): `model_review` of a sheet-metal part says whether
    its flat pattern has an error, or that it did not look.
  - **S215** (default model), added 2026-12-18: absorbed sketches the first pass leaves are
    deleted in a second pass of the same call, with the equations on them when
    `deleteEquations` is given; equations left are listed (`keptEquations`); a delete whose
    check fails puts back what it deleted, or says what is gone; no `'?'` in a message. Test:
    a through cut whose parent is a boss deleted with it, both with driven sketches (fails
    now: the sketch and its equations left).
  - **S304** (default model, a probe then a fix), added 2026-12-22 by the run from S215's probes: `doc_undo` in a call
    after a `feature_delete` of dimensions that equations drive ends SOLIDWORKS. First what differs from the undo within
    the call, which holds; then the cause gone, or `doc_undo` refuses that step with the reason. Test: the item's (fails
    now: the connection lost).
  - **S187 (a) and (b)** (default model): the documents a server import made (`doc_open` of
    a STEP assembly, `asm_insert` of a STEP) are the server's own, saved by `doc_save` and
    edited with no `allowEdit`, and stay so when opened again from the files it wrote.
    Test: a STEP assembly imported and saved as, its components on disk (fails now: the
    top file only, each component warned `foreign`).
  - **S187 (f)** (default model), added 2026-12-20 from group 5's check, after (a) and (b),
    the same ownership rule: a file the server wrote as a copy is its own when loaded later,
    and a document adopted by `allowEdit` may be closed with `discard`, as the item's
    "Decided" line says. Test: the item's case (fails now: `foreign`, then `NOT_OWNED`).
  - **S187 (c) to (e)** (default model): `doc_save {all:true}` (parts, then assemblies
    bottom-up, read-only ones listed as skipped, what stays dirty read back) and
    `{references:true}` (the target and what it references); `doc_close` says of each
    document it took with it whether it was saved; paid for by trimming. Test: an assembly
    with dirty owned parts saved `all`, none dirty after (fails now: no option).
    Added 2026-12-18: `all` leaves out a document opened read-only and one the server did not
    open itself, listed as skipped: a forced rebuild lists read-only parts from other folders
    as dirty with access `owned` (2026-12-16), and a save of everything would write them.
  - **S307** (Sonnet), added 2026-12-23 by the run from S306: a file the server wrote and someone changed since is backed up before
    `overwrite:true` goes over it, and refused by `asm_insert` of a STEP. Test: the item's (fails now: no backup).
  - **S211** (default model), added 2026-12-18: `asm_insert`, `doc_open` and `model_review`
    warn when a component's loaded path differs from the one its assembly stores, naming both.
    Test: two parts of one file name in two folders, one open, an assembly of the other opened
    (fails now: no word).
  - **S250** (default model), added 2026-12-18: `config_activate` and `sheetmetal_flatten` are
    made on a document this server opened read-only; the flatten is folded back before the
    call returns; a document the user has open stays refused. Test: both on an owned read-only
    part, its file unchanged (fails now: `NOT_OWNED`).
  - **S137** (Sonnet): `doc_close` of a part an open drawing or assembly uses names those
    documents ("the drawing <name> uses it; close it first, or close the part with it") and
    says whether the discard took. Test: an owned part and its drawing open, `doc_close
    {discard:true}` on the part (fails now: `VERIFY_FAILED` with a dialog's hint).
    Added 2026-12-18: met again on parts an open assembly loads: the same wording.
  - **S138** (Sonnet): `doc_activate {allowEdit:true}` on a document opened read-only warns
    that `allowEdit` does not apply, with S98's reopen hint. Test: that call (fails now:
    "Active and targeted.", nothing more).
  - **S230** (default model), added 2026-12-18: a `vba_run` whose bound document went during
    the run returns its echo lines and says the document is closed, not `ENTITY_STALE`;
    documents this server's own closed assembly had loaded are its own to close. A close of
    the user's documents is not in it: the owner's choice. Test: a run that closes its target
    (fails now: `ENTITY_STALE`, the lines lost).
  - **S214** (default model), added 2026-12-18: after a run the server reads the target back:
    the rollback bar not at the end is named ((c)), a document that gives no units or equation
    manager is named broken with the restart ((e)); a macro engine that answers nothing is
    told by `sw_status` after a failed run ((b)); a script that uses an `sw...` enum name is
    warned that it reads empty ((d)). Test: a run that leaves the bar mid-tree (fails now: no
    word); the enum rule by unit test.
  - **S309** (default model), added 2026-12-23 by the run from S214's probes: a button is pressed by its own window where the dialog's
    buttons share a control id, for `dialog_respond` and the answers a call gives by itself; `pressed` only what was pressed. Test: the
    item's (fails now: "Cancel" goes on to Save As).
  - **S227, S242 and S216** (default model), added 2026-12-18: one step, the same refusal text
    and warning: a refusal names a dependent row that stands above the variable it reads,
    `sqr` for `sqrt`, and the bare form for a decimal with `deg`; a refused batch is tried row
    by row before it is rolled back, and the rows that hold apart are named; no bare-number
    warning for a count, a factor, a function's argument or an angle, and one warning a call
    for the same text. Tests: `sqrt(2)`, `5.5deg`, `Lanes = 5`, two rows that hold one by one
    (fail now: the syntax hint, the warnings).
  - **S185 (a) and (c)** (default model): `sketch_info` and `feature_info` name a feature's
    external references (component, entity, in context, out of context or broken, from
    `ListExternalFileReferences2` through the typed interop), `model_review` names a broken
    one by the feature that holds it; `feature_delete`'s dry run names parts of the open
    assembly with references into what it deletes. Test: a part sketch related to another
    component's sketch point (fails now: `fully`, nothing named). (d) out of this run.
  - **S256** (a probe, default model), added 2026-12-18: three dimensions of one rectangle in
    one `dimension_set`, through values that cross the origin or have no solution, twenty
    times; found: the order or a solve per value that holds. Not reproduced: parked, the probe
    recorded.
  - **S241** (default model), added 2026-12-18: the reads `doc_open` makes counted with many
    documents loaded; then `OwnedLoaderOf`, `OpenService` and `TopDownService` matched through
    S238's `OpenIndex`. Test: the count of path reads with 60 parts loaded, as S238's test
    does (fails now: it grows with the pairs).
  - **S298** (default model), added 2026-12-22 by the sort of group 8's check, as the three after it
    (`AssemblyService.Structure.cs`, outside the group's files, as group 8 is done):
    `asm_structure {kind:"form", saveTo}` isolated first: whether it writes a moved part's own
    unsaved changes to its file; then the file left as it was, or each file written named with a
    warning; `moved` gives names usable from the top. Test: the item's.
  - **S299** (Sonnet), added 2026-12-22 (`MeasureService.cs`): `model_measure` of a plane against a
    body names the parallel face on a tie. Test: a plane 10 mm off a block's end face (fails now: a
    side face, no `normalDistanceMm`).
  - **S300** (Sonnet), added 2026-12-22 (`AssemblyService.cs`): `asm_mate_list` counts rows marked as
    a warning too, or apart, and a lock mate's entities give no `pickMm` of [0, 0, 0]. Test: the
    item's two.
  - **S301** (Sonnet), added 2026-12-22 (`AssemblyMath.cs`): the stale subassembly warning says "the
    user's: ask them ..." only of a document the server may not change. Test: the text for an owned
    and a foreign assembly, by unit test (fails now: the clause in both).
- **Group 10, hints, noise and descriptions** (`PackService.cs`, `PartFeatureService*.cs`,
  `SketchEditService.cs`, `DrawingService.cs`, `InspectService.cs`, `BodyService.cs`, the
  tools' descriptions):
  - **S312** (default model), added 2026-12-23 by the sort of group 9's check, as the three after it,
    first in the group, reported `ok` while wrong (`FeatureManagementService.cs`):
    `feature_rollback` names the features that fail when the bar moves forward, by the reading
    `featureErrors` uses (S302). Test: a notch cut in with the bar before a through cut on a
    converted loop, then `{to:"end"}` (fails now: `ok`, no warning, the cut in error 51).
  - **S313** (default model), added 2026-12-23 (`DrawingService.cs`, `DrawingService.Production.cs`):
    what a drawing's view loads is recorded as an assembly's load is (S306, S230), for every tool
    that makes a view that loads a model. Test: `drw_views_standard` of a closed part file the
    server wrote, then `doc_open` and `doc_close` of it (fails now: `foreign`, `NOT_OWNED`).
  - **S314** (default model), added 2026-12-23 (`SketchService.cs`): `sketch_finish` of a used
    sketch whose profile was left open says that the feature needs it closed, and the ways; a
    discard after it no longer blames `doc_undo`. Test: a line of a boss's profile deleted, then
    `sketch_finish` and `{discard:true}` (fails now: "Check dialog_list"; "re-opened by doc_undo").
  - **S315** (Sonnet), added 2026-12-23 (`FeatureManagementService.cs`, `AssemblyService.Structure.cs`,
    `TopDownService.cs`, `SketchRelations.cs`): four small wordings, the four relations all named
    "edge E2" probed first, as that one may be a wrong id. Test: the item's four (fails now: the
    generic hint, the virtual name, four equal lines, "edge E2" four times).
  - **S264** (default model), filed 2026-12-18 from group 4's scenario test: the over-defining
    refusal and `sketch_info` name the free end points when no segment is under-defined, and the
    refusal names a model edge by its `edge_list` id as `sketch_info` does. Test: a U of three
    fixed lines, a horizontal dimension on the bottom line (fails now: no sentence on what is
    under); a coincident to a model edge, then an over-defining dimension (fails now: "a model
    entity").
  - **S212** (default model), added 2026-12-18: `doc_pack` goes on when a reference was
    already missing before the copy, named in its result; no new option. Test: an assembly
    with one part's file renamed away (fails now: refused).
  - **S176 and S317** (default model), added 2026-12-24 by the run after S212's step: the check after
    the copy (`PackService.cs`) reads each copy's own file (`StoredReferences.Read`), not the document
    loaded under its name, and expects no file for a virtual part. S212's own call ends in S176's
    false `VERIFY_FAILED` without it. The case of 2026-12-20 (copies identical to the originals with
    a `suffix`) is probed: its refusal was true, and its hint has to say that the copies are not usable. Test: each
    item's.
  - **S218** (default model), added 2026-12-18: a probe first: the unsaved assembly or the
    file not loaded; then the insert works, or the hint names `doc_save {mode:"as"}`. Test:
    `asm_insert` of a closed part into an assembly just made (fails now: the hint blames the
    file).
  - **S225** (Sonnet), added 2026-12-18: a boss that lowers the body count by more than its
    own body names the bodies it joined. Test: a tube on a flange body that lies on a floor
    body (fails now: `bodyCountDelta: -1` alone).
  - **S226** (default model), added 2026-12-18: `sketch_info` lists free sketch points and an
    arc's mid point; `sketch_delete` names the points it leaves and the dimensions that went.
    Test: the finding's virtual sharp (fails now: `under`, nothing named).
  - **S319** (default model), added 2026-12-24 by the run from S226's step: a centre-form arc over 180°
    in a 3D sketch is drawn as asked or said; `underDefined` leaves out a 3D arc's own inner point.
    Test: the item's two.
  - **S217** (default model), added 2026-12-18: a pattern's or mirror's area line says that
    copies coincide with geometry already there where the volume per instance matches the
    seed's, not that they overlap. Test: the finding's two-lane case (fails now: "instances
    overlap, merge or are clipped").
  - **S221** (default model), added 2026-12-18: with an explicit scale `drw_views_standard`
    lays the views in the sheet's free area, or its warning names each view to move and where.
    Test: 1:1 on A3 of the finding's size (fails now: views off the sheet).
  - **S213** (Sonnet), added 2026-12-18: `asm_component_move`'s refusal of a flexible
    subassembly's child says that no tool moves it and names a mate in the parent as the way,
    in place of "Move '...' instead"; moving it is not in this run (an option the owner did
    not take). Test: that call (fails now: the wrong way named).
  - **S261** (Sonnet), added 2026-12-18: `model_info` says that no material is set beside its
    mass. Test: a new cube (fails now: the mass alone).
  - **S157** (Sonnet): (a) `part_derive {kind:"insert"}` lists the new bodies' ids, as
    `feature_mirror` and `body_delete` do; (b) a `body_delete` feature named `-1` is renamed
    by the server to a readable default (`Body-Delete<n>`), no new option; (c) the folders a
    Mirror Part feature carries (`Solid Bodies`, `Surface Bodies`, `Planes`, their end tags)
    left out of `feature_delete`'s "not planned" list. Tests: each (fails now: no ids; `-1`;
    ten warnings).
    Added 2026-12-18: (b) covers every tool that names a feature `-1` or `-2` (`body_move
    {copies}` too).
  - **S65 (m)** (Sonnet): the refusal of a drawing tool for a view on another sheet names
    `drw_sheet_setup {sheet}` as the way to make it current (the hint in
    `DrawingService.cs` says "switch sheets in SOLIDWORKS"). Test: `drw_annotation_list
    {view}` on a view of Sheet1 with Sheet2 current (fails now: the hint names no tool).
  - **S316** (Sonnet), added 2026-12-24 from S313's step, one subagent with S65 (m): the refusal of
    a flat-pattern view of a part that is not open names `doc_open`. Test: the item's.
  - **S129**, a probe (default model): where the API puts an auxiliary view's arrow for the
    edge the call picks, whether the pick point decides it, and whether it can be moved
    next to the edge or its place read and warned of when it lies on another view. Test: an
    auxiliary view square to an edge at 24.23° in a 1:2 plan (fails now: arrow about 90 mm
    off). SOLIDWORKS' own and not movable: Open with the probe recorded.
  - **S149 (a)** (Sonnet): `feature_rename` takes `renames: [{name, to}, ...]` beside one,
    all or none. Test: three renames in one call (fails now: one a call).
  - **S151** (Sonnet): a clause each in the descriptions of `sketch_convert` (a face's
    edges converted as construction to dimension from them), `part_derive` (mirror: the
    part stays linked to its source) and `ref_plane` (a negative offset is stored as a flip
    with a positive value), paid for by trimming. Verified by `--check-catalog` and the
    contract test, not by a live test. Added 2026-12-05 to the same step: **S151 (d)**, a
    clause in `feature_delete`'s description (it deletes an assembly component, its dry run
    listing the component's mates, `deleteChildren` removing them) and in `face_list`'s
    (`normal` is the filter for a planar face, not `parallelTo`); **S65 (v)**, a line in
    `weldment_member`'s description that a member's lost segment is refilled by a new line
    in its path sketch, no member edit; **S177 (c)**, the cost of `asm_mate_list` and of
    `edge_list` on a component of a large assembly in their descriptions.
    Added 2026-12-18: with it S151 (e), a clause in `sheetmetal_edge_flange`'s description:
    the length runs from the base's inner face. S177 (c)'s costs read again first: since S238
    `asm_mate_list` takes 1.4 s, so the clause is for `face_list` and `vertex_list` with no
    component.
  - **S65 (o)**, a probe (default model): whether SOLIDWORKS takes a distance mate of 0;
    then 0 allowed, or the refusal says to use `coincident` and that a variable reaching 0
    needs it. Test: `asm_mate_add {type:"distance", distanceMm:0}` (fails now: refused by
    the schema with no word of coincident).
    Added 2026-12-18: and 0 on an angle mate's dimension in `dimension_set`, refused the same
    way.
  - **S65 (r)** (Sonnet): one line in `part_derive`'s description that a part keeps its
    file when mirrored in place by `part_derive {kind:"insert"}`, `feature_mirror
    {bodies}` and `body_delete` (S157 makes that route's results whole), paid for by
    trimming; no `into`. Verified by `--check-catalog` and the contract test.
- **Group 11, new tools and appearances** (a new `feature_reorder` and `appearance_list`,
  `PropertiesService.cs`, `AssemblyService.cs` virtual components):
  - **S325** (default model), added 2026-12-24 by the sort of group 10's check, as the four after it,
    first in the group, reported `ok` while wrong (`AssemblyService.Structure.cs`): `asm_structure`
    names the mates that fail after the move, by the reading `featureErrors` uses (S302, S312), and
    `asm_component_set {flexible:true}` as the way out only if a probe confirms it; `dissolve` and
    `doc_open` looked at for the same silence. Test: two plates each on a distance mate to a fixed
    block, formed into a subassembly (fails now: `ok`, no warning, both mates in error 51).
  - **S323** again (default model), added 2026-12-24: the fix did not hold because its sentence came
    from one session's case. The step probes, at most 20 minutes, when SOLIDWORKS does refill a
    member's lost segment (the original finding's member: several groups or segments; the
    selection's empty slot; the three tries that failed are in the item), and
    `weldment_member`'s description then says what is true, or the sentence goes. Test: the item's.
    Decided 2026-12-24 by the run, not the owner: no "Group 10 again" round for S323; its fix goes
    first into group 11 after S325, and group 11's release and check prove it, because it is one
    sentence of a description, no behaviour, and a round of its own would run the full live tests
    (3 h 37 min on the owner's machine) twice in a row on the same code.
  - **S326** (default model), added 2026-12-24 (`PartFeatureService.cs`): a pattern whose copies
    overlap calls no place that added material empty, and gives no volume per instance that is two
    places' together. Test: a boss 10 wide, three at 5 mm (fails now: "place 2 formed nothing",
    "500 mm³ (1 of 2 instance(s))").
  - **S327** (default model), added 2026-12-24 (`AssemblyMath.cs`, `AssemblyService.cs`): a probe of
    where the sign of a reference plane's normal comes from, and which other results have it; then
    a mate's side is told along the plane's own normal. Test: a distance mate to the top and to the
    front plane (fails now: [0, -1, 0] and [0, 0, -1]).
  - **S328** (Sonnet), added 2026-12-24 (`PackService.cs`, `MeasureService.cs`, the sketch tools'
    `contours`, `FeatureManagementService.cs`): four small faults, (d) probed first. Test: the
    item's four (fails now: the empty folder, no warning, `openContours: 0`, ten folders kept).
  - **S329** (default model), added 2026-12-24 by the run, met in S326 (`PartFeatureService.cs`): the sense of a
    pattern whose copies overlap and run off the edge is proven by where material changed when
    no face tells it. Test: a cut 10 wide, five at 5 mm past the block's edge (fails now: refused,
    "only the opposite direction does").
  - **S330** (default model), added 2026-12-24 by the run, met in S328 (`MeasureService.cs`,
    `PropertiesService.cs`): what `model_mass {body}` leaves behind that makes `material_set` fail on
    a part with no material, probed, then mended. Test: a cube, `model_mass` of its body, then
    `material_set` (fails now: "reads '(none)'").
  - **S331** (Sonnet), added 2026-12-24 by the run, met in S329 (`PartFeatureService.cs` and its parts):
    a place `GridSample` leaves out is not counted as formed. Test: a 10 x 2 grid with one copy on
    the block (fails now: "5 of 19 instance(s)").
  - **S332** (Sonnet), added 2026-12-24 by the run, met in S330 (`InspectService.cs`,
    `MeasureService.cs` and the other readers of a document's mass): the mass is the whole
    document's whatever body is selected. Test: a part of two bodies, one selected, `model_info`
    (fails now: 0.004 kg for 0.005).
  - **S182**, a probe (default model): why `ReorderFeature` returned `False` (its arguments,
    `swMoveLocation_e`, the feature's references to later faces); then a new tool
    `feature_reorder {feature, before|after}`, its refusal naming why SOLIDWORKS refuses.
    Test: a cut moved before a mirror so the mirror takes it (fails now: no tool). Not
    found: Open with the probe recorded.
  - **S65 (s)**, a probe (default model): the header SOLIDWORKS' design table takes for a
    global variable (`<name>@equations` or `$VALUE@<name>@equations`); then `config_table`
    takes a global-variable column, each configuration's value read back. Test: five
    configurations of a bore global (fails now: refused). Not found: Open with the probe
    recorded.
    Added 2026-12-18: after S252: a global set per configuration by `equation_set` may be
    enough; the probe is still made, and where it finds no way S252's route is the answer.
  - **S185 (b)**, a probe (default model): `LockAllExternalReferences` and its unlock on a
    part in its assembly's context (`False` from `vba_run`); then `asm_component_set
    {lockExternalRefs}`, read back, paid for by trimming. Not found: Open with the probe
    recorded.
  - **S186 (c)** (Sonnet): `asm_component_set {saveAs: <path>}` saves a virtual component
    to its own file (`SaveVirtualComponent`), the component renamed and its mates kept, read
    back; paid for by trimming. Test: a virtual part saved, a forced rebuild clean (fails
    now: no option).
  - **S192 (a) and (d)** (default model): `appearance_set {clear:true}` on a part (part,
    bodies, features, faces, every display state) or a component's overrides, its result
    the render-material count before and after; `material_set` of the material a part has
    applies it again when its appearance is gone, or says it changed nothing; paid for by
    trimming. Test: a STEP part with imported colours, `material_set`, then `clear` (fails
    now: the STEP's colours stay; the same material changes nothing, `ok`).
  - **S336** (default model), added 2026-12-24 by the run, met in S335 (`ExportService`, S92's and S72's state):
    after one STEP export SOLIDWORKS refuses every equation and applies materials at 1 kg/m³ until a
    restart. Probed at most 40 minutes, then cured after the export, or warned of in its result.
    Test: the item's (fails now: the next part refuses both, the export says nothing).
  - **S337** (default model), added 2026-12-24 by the run, out of S336 (`PropertiesService`, `DocumentService`, `NumberReading`):
    `equation_set`, `equation_list`, `material_set` and the older STEP import put the state back when they meet
    it, and do their work once more. Test: the item's, after a raw STEP export (fails now: all four).
  - **S338 and S339** (Sonnet), added 2026-12-24 by the run, out of S337 (`ExportService`, `PropertiesService`): the
    state is put back before an IGES, text STL or AMF export; `configs:'this'` in a part of one
    configuration is written. Tests: the items'.
  - **S192 (e) and (f)** (default model): a new tool `appearance_list {doc}` (render
    materials of the part, bodies, features, faces, and per component) and
    `appearance_set {appearance: <p2m name or path>}` beside `colorRgb`, the save flag set
    so `doc_save` writes it. Test: a library appearance applied and listed (fails now: no
    tool, no option).
    Added 2026-12-18: `appearance_set` takes a list of targets in one call, and its
    description says that a colour set on a part with a library appearance keeps the finish
    (both met 2026-12-16); a p2m's own colour is set by the part's `MaterialPropertyValues`
    after it.
  - **S65 (u)**, a probe (default model): `IBody2.SetMaterialPropertyName2` through the
    typed interop (438 from `vba_run`'s late binding); then `material_set {body}` (id or
    name), read back per body, the cut list's MATERIAL with it, paid for by trimming. Not
    found: Open with the probe recorded.
- **For the owner**: nothing to prepare.
- **Out of this run**: S4, S5, S7, S12 (wait on upstream); S10, S11, S33, S34 (parked,
  taken up when a job needs them); S60 (a) (parked, taken up when met again);
  S64 (b) (left out on the owner's word, 2026-11-16); S64 (j), (m) to (p), S65 (b)'s move
  and (f) to (l), S79 (a), S80 (b), S82 (b), S85, S86 (b), S92 (c), S94, S96, S99, S105
  (not in the owner's scope for this run: the next plan); S158 and S159 (the run of
  2026-11-21's leftovers, filed at its closing: the next plan); S161 and S162 (filed
  2026-11-27 from group 1's scenario test: the next plan, S162 the owner's choice of a
  result's shape); S168 (filed 2026-11-29 from group 2's scenario test: the next plan);
  S175 and S176 (filed 2026-11-30 from group 3's scenario test: the next plan); S185 (d) (left out on the owner's word, 2026-12-05); S65 (i)'s start offset of 0, met again 2026-12-03 (not in the owner's scope for this run); S89 (closed 2026-12-12).
  Added 2026-12-18: S105, S224, S235, S245, S246 and S258 (new options or tools, offered that
  day and not taken, or not offered: S246, a signed dimension; they stay Open); S192 (g), S64
  (s) to (x), S65 (w) to (cc), S99 (c) and S179 (e) (new parts of older items, the next plan).

### Lessons

- A step's live tests run in the foreground, `dotnet build-server shutdown` first: Claude
  Code ends a subagent's background task at about 0.7 GB free, and a live test ended
  mid-way leaves its part open and dirty, which the next fixture refuses ("Save or close
  it first") and `doc_close` refuses as `NOT_OWNED`; only a SOLIDWORKS restart clears it
  (S111, 2026-11-29).
- A stop of a live run: `Stop-Process` on the launcher takes its `dotnet test` and test host
  with it, but a SOLIDWORKS the launcher started seconds before keeps running, its parent gone,
  and is stopped apart; list `SLDWORKS.exe` again after the launcher is gone. Proposed: the
  launcher writes the pids of the SOLIDWORKS it starts beside `group<n>.pid`, or a stop script
  ends the tree (findings 2026-12-11, "the group 4 live test run stopped", point 1).
- A session in another project that only wants to know whether a live run is on reads the
  process list, not `sw_status`: one attached to the run's SOLIDWORKS seconds before a passed
  test was logged as failed with an empty exit code (not proven the cause; the same entry, point
  2).
- A step's live tests: build once, then run them with `--no-build` in calls that end under
  about 180 s (5 or 6 tests each). A longer call was moved to the background and ended there
  for low memory, costing a SOLIDWORKS restart and the whole batch again: S191 took 77 min
  against a group median of about 15 (2026-12-18).
- A probe of a call that hangs: each hanging call, the test before included, gets a limit of
  20 s or less (a longer one's teardown queues behind the hung call and moves the call to the
  background); at the hang, log every window (hidden too), the foreground window, the iconic
  state and the main thread's wait reason; an import that sleeps with no dialog is tried in
  the foreground first. S285 took 34 min against a group median of about 8.5, 12 of them in
  hangs and four restarts (2026-12-21).
- SOLIDWORKS' private memory grows over a session of live tests: at 12.4 GB, after about 50 min,
  it hung in `doc_rebuild` and crashed. It is restarted between steps, and within a step after
  about 30 min of tests, no document but test ones open. After a call that passed 180 s and went
  to the background, the next batch waits for it: started beside it, 7 fixtures failed. S196 took
  38 min against a group median of about 17 (2026-12-22).
- A detached runner of live tests is started through `Win32_Process.Create` with `powershell.exe`,
  never `pwsh`: by name it is not found (rc 9), by full path its `Get-CimInstance` fails, free memory
  reads -1 and the memory guard is off. The first guard line of the log is read for a real figure.
- A full live test run leaves two classes to run again alone, each on a fresh SOLIDWORKS: Export when
  the AP242 import hangs (S296, the 19 tests behind it refused as busy), and M0's test of 36 documents,
  which passes the guard's 4.5 GB and 7 GB: `-MaxSwGB 14` with about 3 GB free gave its result
  (2026-12-22). On 2026-12-23 it did not, twice, with 3.5 GB free (SOLIDWORKS at 6.5 GB, 0.3 GB left): the
  same test with 16 documents, changed in a detached worktree and not committed, gave the result in 20 s.
- A group's scenario test does its equation items first, before any import or drawing, with one plain
  global in an empty part as its first call: a SOLIDWORKS in S92's state is then met in a minute and
  restarted by the run, not after the test, whose equation items went untested (2026-12-23).

- A probe that gives an odd number or color is repeated in a SOLIDWORKS just restarted before it is
  worked round: cured there, it is the process's state and is filed, not mended. No step exports a STEP in
  a probe or a test unless the export is what is tested (S336); a colored STEP is kept in
  `tests/SolidWorksMcp.LiveTests/Data/`. S335 took 39 min against a group median of about 18.5, some 20 of
  them in 18 probe runs (2026-12-24).

### Opening answer

2026-11-27, the owner, in one `AskUserQuestion` call:

- Grants: **"Semua (Recommended)"**: "Sama dengan run lalu: push sw2023 tiap grup, tag
  build-<stamp>, halaman release tanpa file, registrasi exe baru di claude_solidworks,
  clove sorter (SWMCP_VBA=on tetap) dan solidworks-mcp, uji skenario headless (claude -p
  dari claude_solidworks) beserta stop/resume-nya, commit entry-nya tanpa nanya, restart
  SOLIDWORKS kalau hang. Plus: Run 2026-11-21 ditutup (sisanya dicatat jadi item,
  bagiannya pindah ke closed_items.md). Tanpa PR upstream."
- Groups: **"6 grup, 34 poin (Recommended)"**: the six groups above (the extras then put
  eight more points into groups 2, 3 and 5, as the extras' options named).
- New options: **"Bentuk termurah (Recommended)"**: "Opsi baru: S65 (q) sketch_fillet
  corners[], S149 (a) feature_rename renames[], S149 (b) filter doc_list + sw_status hanya
  dokumen milik/dirty plus hitungan, S153 (b) body sebagai entitas measure, S65 (n)
  vertex/edge model sebagai entitas dimensi, S65 (s) kolom global variable (probe dulu).
  Tanpa opsi baru: S65 (o)(p) dengan melonggarkan penolakan; S65 (m) cukup hint
  (drw_sheet_setup {sheet} sudah bisa pindah sheet sejak M8); S65 (r) satu baris
  deskripsi, bukan `into` (S157 merapikan rute 3 panggilan)."
- Extras, all four: close S52, park S81 and S109; S137, S138, S139 into group 5; S64 (k)
  into group 2, S111 and S115 into group 3; the drawing probes S129 and S136 into group 5.

2026-12-05, the owner, in a second `AskUserQuestion` call, on adding the items sorted that
day to this run (the grants above named in its first question as holding for the new
groups too):

- Placing: **"Grup 4–6 + 2 grup baru (Recommended)"**: "S190 dan S199 (reported ok padahal
  salah) jadi langkah pertama grup 4. Poin kecil lain masuk grup 4–6 sesuai file. Grup 7
  (assembly: S194, S197, S196, S183) dan grup 8 (rebuild: S180, S179, S198) ditambah.
  Sekitar 21 poin; biayanya 2 build tambahan, kira-kira 4 jam live test plus 15 menit uji
  skenario per build, tanpa ditunggui."
- New options, all four: **"Sketch: S184 + S65 (t)"** (group 4), **"Simpan: S187 + S186
  (c)"** (group 8), **"Mate: S191 + S178"** (group 7), **"Tampilan: S192 (a)(d) + S65
  (u)"** (group 8), each in its cheapest form as the option said.
- Extras, all four: **S182 `feature_reorder`**, **S185 external references** ((a), (c),
  (b) a probe; (d) out), **S186 (a)(b) virtual nested** (group 7), **S192 (e)(f)
  appearance** (group 8).
- S177: **"Read tunggu 120 s (Recommended)"**: "Tool ReadOnly (30 tool) mengantre sampai
  120 s; write tetap 20 s karena keadaan bisa berubah di belakangnya. Pesan BUSY menyebut
  waktu blocker dengan benar. Biaya asm_mate_list dan edge_list pada komponen assembly
  besar disebut di deskripsinya."

2026-12-18, the owner, in a third `AskUserQuestion` call, on sorting the findings and putting
the run in order of importance ("sort finding trus susun ulang ke dalam run yang sedang aktif
dengan urutan prioritas paling penting yang dikerjain pertama"):

- Scope: **"Temuan 8-18 Des (Recommended)"**: "S118, S208-S236, S239-S241, item baru dari sort
  ini, plus S81 dan S109 dibuka lagi karena sering ketemu. Perkiraan 40-50 langkah tambahan.
  Sisa lama yang dulu ditunda tetap untuk rencana berikutnya." Its question named the grants
  as holding: "Izin run yang lama (push, tag, rilis, registrasi, uji skenario headless,
  restart SOLIDWORKS) tetap berlaku untuk grup baru."
- New options, one of four: **"Per konfigurasi (Recommended)"**: "equation_set,
  asm_component_set dan asm_mate_add bisa diarahkan ke satu konfigurasi atau semua. Sekarang
  butuh vba_run atau panggilan berulang." Not taken: placement in an assembly (S224), views
  and selection (S105, S235, S245), render and lights (S258).
- Commits: **"Commit dan push semua (Recommended)"**: "Tiga commit terpisah: entri sesi lain,
  hasil sort, lalu rencana run yang disusun ulang. Semuanya di-push ke origin/sw2023."

2026-12-19, the owner, in a fourth `AskUserQuestion` call, on adding S252, S269 and S270 (taken
into the run that day) to the run in progress; its first question named the grants as holding:
"Izin run yang lama (push, tag, release page, registrasi di tiga proyek, uji skenario headless
dan stop/resume-nya, restart SOLIDWORKS) tetap berlaku."

- S252 and S269: **"Grup 5 dibangun ulang (Recommended)"**: "Sesuai aturan run: perbaikan grup
  yang tidak bertahan diperbaiki dan grupnya dibangun lagi sebelum grup berikutnya. S252 lalu
  S269 jadi dua langkah di grup 5, lalu live test area penuh (~2 jam, tanpa ditunggui), build
  baru, dan uji skenario grup 5 sekali di build itu."
- S269: **"Volume di hasil (Recommended)"**: "hasil `config_activate` memberi `volumeMm3`
  sesudah pindah dan selisihnya dari konfigurasi yang ditinggalkan, seperti `config_table`."
- S270: **"Tanpa snap + cek (Recommended)"**: "Garis bend digambar dengan `AddToDB` menyala
  (tanpa inference), lalu ujungnya dibaca balik sesudah solve dan diperingatkan bila bergeser
  (cek S140) sebagai pengaman. Satu klausa di deskripsi soal sisi lipatan, dibayar dengan
  merapikan deskripsi lain." Into group 7, after S247.

### Where the run stands

- [x] Phase 1: the opening question asked and answered (2026-11-27)
- [x] S101: committed (0274bca)
- [x] S123: committed (36936e0)
- [x] S155: probed (68e6358)
- [x] S144: probed (323c69d)
- [x] S80 (d): probed (S160, ab67bdc)
- [x] Group 1: full live tests and release (build: 20261127-085502, tag build-20261127-085502, pushed)
- [x] Group 1: scenario test with S140 to S142's proof (session id: 69f65c04-85ed-4a72-88e2-1100f3d684b1; all eight held, closed; S161, S162 filed), its entry committed and sorted
- [x] S156: committed (889429e)
- [x] S125: committed (fe3de5e)
- [x] S124: committed (4ed7fd4)
- [x] S146: committed (0b4df4d)
- [x] S64 (q): committed (S163, ffccaea)
- [x] S64 (k): probed (S164, d617e5a)
- [x] Group 2: full live tests and release (build: 20261129-201751, tag build-20261129-201751 at f89653a, pushed, registered in the three projects, release page with no files; release subagent Sonnet 68k tokens, 1.5 min, 19 calls; live tests on d617e5a, stopped 2026-11-28 17:52 on the owner's word, mid-AssemblyLiveTests: done SketchEdit 89/89, PartFeature 58/58, FeatureManagement 42/42, AdvancedFeature 30/30, BodySheetMetal 52/52, Reference 47/47, Modelling 11/11, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5), Molding 4/4, Properties 26/27 (S72), per `livetest\logs\summary.txt` after `GROUP2-1127 START`; to run: AssemblyLiveTests whole (three memory-guard stops before the stop, about 0.4 to 1.5 GB free), then DrawingLiveTests, ExportLiveTests, M0LiveTests, TopDownLiveTests, RecognitionLiveTests, AssemblyStructureLiveTests, ConfigurationLiveTests, HardwareLiveTests, VisualsLiveTests, SimulationLiveTests, SimulationExtrasLiveTests, TemplateLiveTests, by `run-1127\group2.ps1` with its class list cut to those; then flakes, release; the commits from 889429e on not pushed yet). **Blocked 2026-11-29 17:18**: resumed by `run-1127\group2b-launch.ps1` (that class list, pid 8488), the guard stopped AssemblyLiveTests after 16 s, 0 tests done (free 313 MB, SOLIDWORKS at 1.1 GB): about 700 MB free before SOLIDWORKS started, against the 2.5 to 2.9 GB this step needs, the rest held by the owner's open apps (Chrome 2.4 GB, VS Code 1.8 GB, the Claude desktop app 2 GB, private). Stopped by the run, SOLIDWORKS ended, before every test went down as GUARD-STOPPED. **Resumed 2026-11-29 17:22** by `group2b-launch.ps1` again, pid 21180, 1.1 to 1.5 GB free before (VS Code closed), from AssemblyLiveTests; `END 0` at 19:24. **Live tests done on d617e5a** (no `src` or `tests` change since): Assembly 65/65 (one guard stop at the start, then one by one), Drawing 65/65, Export 21/21, M0 25/25, TopDown 4/4, Recognition 1/1, AssemblyStructure 2/2, Configuration 6/6, Hardware 3/3, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3 (all three guard-stopped at about 1.1 GB free, rerun alone after a restart 20:08 to 20:16 and passed; no flake), Template skipped 1 (as in group 1); no tool description changed, so `docs/tools.md` stands. Next: the release
- [x] Group 2: scenario test (session id: aa149ced-f247-453d-b8da-b0df47c7bbc8; launcher `run-1127\check2.ps1`, output `check2.out.txt`; 1.7 GB free, SOLIDWORKS pid 13168 from its exe; all six held, closed; S165 to S167 into group 3, S168 filed; check session about 10 min (20:19 to 20:30), 121 calls), its entry committed and sorted
- [x] S145: committed (60a0de0; default model, 200k tokens, 11.5 min, 94 calls)
- [x] S152: committed (77e8ad7; Sonnet, 96k tokens, 6 min, 33 calls)
- [x] S148 (a): committed (S169, f580689; default model, 137k tokens, 14 min, 59 calls)
- [x] S148 (b): committed (S170, S148 closed, 85320b4; Sonnet, 131k tokens, 7 min, 51 calls)
- [x] S153 (a): probed (S171, fixed, 9ad7c73; default model, 144k tokens, 10.5 min, 56 calls)
- [x] S153 (b): committed (S172, S153 closed, 93039a3; model_measure's description changed; Sonnet, 156k tokens, 9 min, 52 calls)
- [x] S111: committed (88dc9c9; Sonnet, 131k tokens, 16.5 min, 73 calls; its live run as a background task was ended for low memory, its test part left open and dirty, SOLIDWORKS restarted by the run)
- [x] S115: committed (04d2a63; Sonnet, 119k tokens, 9 min, 47 calls)
- [x] S165: committed (5a2f9fe; default model, 138k tokens, 11.5 min, 50 calls)
- [x] S166: committed (6f0b2a8; default model, 123k tokens, 13 min, 41 calls)
- [x] S167: committed (a743b98; Sonnet, 228k tokens, 26 min, 88 calls over two rounds; the second made its numbers culture-invariant, "2,485" read in the host's locale)
- [x] Group 3: full live tests and release (build: 20261130-090728, tag build-20261130-090728 at e614682, pushed, registered in the three projects, release page with no files; release subagent Sonnet 75k tokens, 2 min, 16 calls; live tests on a743b98 started 2026-11-29 23:03 by `run-1127\group3-launch.ps1`, pid 13604, 1.46 GB free before, every class as group 2's list, output `group3.out.txt` with an `END` line, per class in `livetest\logs\summary.txt` after `GROUP3-1127 START`; the commits from 60a0de0 on not pushed yet; the session's watcher ended by Claude Code for low memory at about 23:20, the run going on detached). **Live tests done on a743b98**, `END 0` 2026-11-30 02:57: SketchEdit 89/89, PartFeature 61/61, FeatureManagement 42/42, AdvancedFeature 30/30, BodySheetMetal 52/52, Reference 50/50, Modelling 11/11, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5, as in groups 1 and 2), Molding 4/4, Properties 26/27 (S72, as in group 2), Assembly 71/72 (one guard stop after 24 tests, the rest one by one; the failure `An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`, SOLIDWORKS refusing every equation until restarted, as in group 1, rerun alone after a restart 09:06 and passed: a flake), Drawing 65/65, Export 21/21, M0 25/25, TopDown 4/4, Recognition 1/1, AssemblyStructure 2/2, Configuration 6/6, Hardware 3/3, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3, Template skipped 1; `docs/tools.md` regenerated in 93039a3 (S172). Next: the release
- [x] Group 3: scenario test (session id: aa782178-5dbd-49f8-be0b-02e044752a7c; launcher `run-1127\check3.ps1`, output `check3.out.txt`; 1.0 GB free with SOLIDWORKS restarted from its exe at 09:12, the rest held by the owner's apps; check session about 14 min (09:10 to 09:24), 158 calls, entry 10a755c; all eleven held, closed; S173 and S174 into group 4, S175 and S176 filed; S92 met mid-check, SOLIDWORKS restarted after; sort subagent default model 175k tokens, 4 min, 40 calls), its entry committed and sorted
- [x] S190: committed (ceefc0a; Sonnet, 83k tokens, 8 min, 28 calls)
- [x] S199: committed (the fault was `sketch_finish`'s: it now reports the body its rebuild added; 358201c; default model, 162k tokens, 11 min, 124 calls)
- [x] S143: probed (both reads true; the refusal now names what defines the entities; 9b5eb19; default model, 176k tokens, 13 min, 99 calls)
- [x] S147: probed (a converted face's hidden offset of 0, now named `convert_offset`; default model, 157k tokens, 11.5 min, 93 calls; e761cb0)
- [x] S154: committed (the earlier subagent, cut off by a usage limit on 2026-12-09, left a right fix and a test that failed either way; finished by a fresh one on 2026-12-11: the edge made really gone, an arc for the side; default model, 130k tokens, 14 min, 61 calls; c694994)
- [x] S65 (p): committed (S200; dimension_set's description changed; default model, 170k tokens, 11.5 min, 82 calls; 86f562b)
- [x] S65 (q): committed (S201; sketch_fillet's description and six other sketch tools' trimmed, `docs/tools.md` regenerated; its test before ran on a stub that took `corners` and ignored it; Sonnet, 134k tokens, 8.5 min, 57 calls; 470b3c3)
- [x] S65 (n): committed (S202; sketch_dimension_add's description changed, `docs/tools.md` regenerated; its run saw S144's live test `A_centre_rectangle_s_centre_point_is_named_and_dimensioned_to` fail on 470b3c3 too, "'entities[1]': 2 segments pass through [46.05, -66]: Line5, Line6", the step below added for it; default model, 206k tokens, 13 min, 103 calls; d16984c)
- [x] S144's live test failing on 470b3c3, added 2026-12-11 by the run: probed (not reproduced: after a SOLIDWORKS restart it passed alone on d16984c twice, 16.4 s and 11.7 s, so a flake from SOLIDWORKS' state; nothing changed. `--filter-method` needs `*.<Class>.<Method>`, the class alone runs zero tests; default model, 57k tokens, 1.5 min, 10 calls; b375946)
- [x] S173: committed (an arc's crossings off the arc fixed with it, same cause; default model, 126k tokens, 10.5 min, 52 calls; f0cfae2)
- [x] S174: committed (the hint in the resolver, so every body parameter gets it; its assembly case filed Open as S203, not in this run; Sonnet, 113k tokens, 6 min, 32 calls; 7617dcf)
- [x] S195: committed (Sonnet, 94k tokens, 6 min, 35 calls; ba4f099)
- [x] S64 (r): committed (S204; Sonnet, 117k tokens, 10.5 min, 49 calls; f38e07d)
- [x] S181: committed (its first half needed no change, the check already read the geometry just before the dimension; default model, 144k tokens, 8.5 min, 49 calls; eacdad2)
- [x] S184 (a): committed (S205; ids a hash of each relation's type, entities and dimension; default model, 192k tokens, 15 min, 92 calls; eea8b90)
- [x] S184 (b): committed (S206, S184 closed; sketch_delete's description changed, three others trimmed, `docs/tools.md` regenerated; default model, 217k tokens, 16 min, 97 calls; 6bd9c67)
- [x] S65 (t): probed (S207, found: `RunCommand(swCommands_Skg_Cancel)`, its Yes/No prompt answered by a dialog rule for that call only; sketch_finish's description changed, three others trimmed, `docs/tools.md` regenerated; `dialog_list` reads a task dialog's text empty, to go into findings.md at the group's check; default model, 262k tokens, 21.5 min, 153 calls; 2b2598a)
- [x] Group 4: full live tests and release (build: `20261214-135811`, 2026-12-14, on `3f7a705`, which adds S237; the full live tests not finished, on the owner's word: "gausah jalankan test"; the partial run below stopped at `M0LiveTests` on 2026-12-11, its failures (FaceEdit 1, Properties 1, Assembly 1, Export 12) not read; live tests on 2b2598a started 2026-12-11 07:11 by `run-1127\group4-launch.ps1`, pid 1252, 2.1 GB free before, every class as group 3's list, output `group4.out.txt` with an `END` line, per class in `livetest\logs\summary.txt` after `GROUP4-1127 START`; the commits from ceefc0a on not pushed yet)
- [x] Group 4: scenario test, on build `20261217-164952` (session id: ee3ad8fb-c43f-4872-aff2-38f7417f9806; check session 03:00 to 03:07, 153 calls, entry 3f66d1c; sixteen held, closed (S143 for its case); S264 to S267 new, into groups 10, 8, 8 and 6; release page of build 20261214-135811 updated; sort subagent default model 163k tokens, 4 min, 29 calls; launcher `run-1127\check4.ps1`, output `check4.out.txt`; 3.3 GB free before SOLIDWORKS started from its exe at 2026-12-18, pid 15288; started 02:58 by `Start-Process`, launcher pid 3148, which died with its session at 02:59, 15 s in, no `EXIT` line; resumed 02:59 by `-Resume`, started through `Win32_Process.Create` so it sits outside the starting tool's process tree, launcher pid 14868), its entry committed and sorted
- [x] S134: committed (refused before writing as `IO_ERROR`; default model, 115k tokens, 6 min, 45 calls; 931b9a7)
- [x] S263: probed (found: a dimension driven by a global set per configuration has no value of its own there, `GetSystemValue3` 0; such a cell now empty and warned of, never activated; one SOLIDWORKS restart, it refused every equation; default model, 168k tokens, 12.5 min, 61 calls; 30a0107)
- [x] S209: committed (the fault shows only with a mate on the grown face; the move-and-fix case not reproduced, no test kept; a plain rebuild first, forced only if something still waits; default model, 207k tokens, 18 min, 93 calls; 32681d5)
- [x] S208, S210 (a), (c) and (e): committed (S268 for S210's three; (e) already held through S190, (c)'s not-active case not reproduced; default model, 189k tokens, 15 min, 68 calls; 1c6da75)
- [x] S194: committed (SOLIDWORKS' ignore-hidden-bodies option set off for the check and restored; Sonnet, 175k tokens, 13.5 min, 80 calls; b0ff6c2)
- [x] S219: committed (both points; one SOLIDWORKS restart, a batch hung on `asm_insert` after a test failed mid-way; default model, 210k tokens, 22.5 min, 122 calls; 72119e5)
- [x] S257: committed (a component whose file is gone reads suppressed below the top level, so its file check never ran; Sonnet, 95k tokens, 4 min, 36 calls; 0826a01)
- [x] S252: committed (the first subagent stopped mid-probe by the 5-hour usage limit, its hook stashed as `run-1127-S252` in 9c30aa6; a fresh one applied it, found the cause, removed the hook and dropped the stash: assigning `Equation(i)` writes every configuration, `SetEquationAndConfigurationOption(i, text, 1, null)` the active one; equation_set's description changed, `docs/tools.md` regenerated; default model, 175k tokens, 17 min, 66 calls; 52f46eb)
- Added 2026-12-18 on the owner's word ("lo stop di grup 5 sampe build dan bisa kepake"): this session stops once group 5's release is registered in the three projects; group 5's scenario test and what follows go to the next session
- [x] S253: committed (default `this`, what it did, now warning of the configurations that differ; asm_component_set's description changed, asm_component_move's trimmed, `docs/tools.md` regenerated, catalog 253 603 of 253 604 bytes; default model, 164k tokens, 14.5 min, 68 calls; 3f81dbf)
- [x] S229: committed (default `all`, what it did; the assembly template's 'Default' suppresses new mates, now warned of; asm_mate_add's description changed, its own text trimmed, `docs/tools.md` regenerated; default model, 189k tokens, 22 min, 86 calls; it watched its live test by a background `Monitor`, against the brief's foreground rule, with no harm; 6eea4c3)
- [x] S191: committed (`flip` left out now keeps the side: a crossed mate made again flipped, once, and said; the side rule of the item held live; an older test given `flip: false` for its precondition; asm_mate_add's description changed and trimmed, `docs/tools.md` regenerated; default model, 211k tokens, 77 min, 103 calls, most of it one 11-test batch moved to the background and ended for low memory, rerun after a SOLIDWORKS restart; lesson written; e74935b)
- [x] S118: probed (found: the sign judged only rows of two or more non-zero globals; each row now evaluated from the rows' own definitions, a dimension with no row read from the model, one judged row enough; rows with a function or chained power left unjudged, looser than before; no description changed; default model, 205k tokens, 16 min, 89 calls; acbd547)
- [x] Group 5: full live tests and release (build: `20261218-122110`, tag build-20261218-122110 at 458c538, pushed, registered in the three projects (only `command` changed, clove sorter's `SWMCP_VBA=on` and `SWMCP_VBA_PROMPT=off` kept, read back against `run-1127\claude.json.bak-before-20261218-122110`), `CATALOG: 165 tools, tools/list 247.7 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet"; the 13 items in Waiting name the build; release subagent Sonnet 66k tokens, 2 min, 15 calls; live tests on acbd547 started 2026-12-18 10:27 by `run-1127\group5-launch.ps1` (it builds the live tests first, output `group5.build.txt`), pid 14156, 1.36 GB free before, every class as group 4's list, output `group5.out.txt` with an `END` line, per class in `livetest\logs\summary.txt` after `GROUP5-1127 START`; watched by `watch.py` (ended once by Claude Code for low memory and started again); the commits from 931b9a7 on not pushed yet). **Live tests done on acbd547**, `END 0` 2026-12-18 12:19, 1 h 52 min, no guard stop: SketchEdit 102/102, PartFeature 61/61, FeatureManagement 42/42, AdvancedFeature 30/30, BodySheetMetal 52/52, Reference 52/52, Modelling 11/11, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5, as in groups 1 to 3), Molding 4/4, Properties 27/28 (the machine's custom material library, as in groups 2 and 3), Assembly 82/83 (`An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`, rerun alone after a restart 12:20 and passed: a flake, as in group 3), Drawing 65/65, Export 21/21, M0 27/27, TopDown 4/4, Recognition 1/1, AssemblyStructure 2/2, Configuration 9/9, Hardware 3/3, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3, Template skipped 1; `docs/tools.md` regenerated in each step that changed a description. Next: the release
- Added 2026-12-19 on the owner's fourth answer: S252 failed on build `20261218-122110` in a working session; it and S269 are fixed and group 5 built again before its scenario test
- [x] S252 again: probed (found: `SetEquationAndConfigurationOption` returns the row's index, -1 when refused, and any return but 0 was read as a refusal, so every row past the first was refused over a value written; the first fix's test had its global at row 0; default model, 139k tokens, 11 min, 61 calls; 7226fb9)
- [x] S269: committed (absent fields for a model with no volume, a change of 0 when already active; Sonnet, 106k tokens, 6 min, 46 calls; dcb5431)
- Added 2026-12-20 on the owner's word ("lanjut terus ke grup berikutnya jangan berenti atas alasan apapun, lanjut terus, lo bisa restart SW dan server kalau diperlukan, gw izinkan"): the run goes on from group to group in this session, no hand-over after a group's sort (the rule of 2026-11-22 set aside for this run); SOLIDWORKS and the server restarted as needed
- [x] Group 5 again: full live tests and release (build: `20261220-020103`, tag build-20261220-020103 at 061a072, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, read back against `run-1127\claude.json.bak-before-20261220-020103`), `CATALOG: 165 tools, tools/list 247.7 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet", build 20261218-122110's page saying it was superseded), the Waiting items naming `20261218-122110` moved to it (the 12 of group 5, S252 and S269; release subagent Sonnet, 73k tokens, 2 min, 11 calls); live tests on dcb5431 started 2026-12-19 23:59 by `run-1127\group5b-launch.ps1` through `Win32_Process.Create`, pid 3140, 1.69 GB free before, every class as group 5's list, output `group5b.out.txt` with an `END` line, build `group5b.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP5B-1127 START`; watched by `watch.py` (ended twice by Claude Code for low memory, then waited on in the foreground); the commits from 2d8aec1 on not pushed yet. **Live tests done on dcb5431**, `END 0` 2026-12-20 01:59, 2 h, one guard stop (PartFeature after 41 tests, the rest one by one): SketchEdit 102/102, PartFeature 61/61, FeatureManagement 42/42, AdvancedFeature 30/30, BodySheetMetal 52/52, Reference 52/52, Modelling 11/11, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5, as before), Molding 4/4, Properties 27/28 (the machine's custom material library, as before), Assembly 82/83 (`An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`, rerun alone after a restart 02:01 and passed: a flake, as in group 5's first run), Drawing 65/65, Export 21/21, M0 27/27, TopDown 4/4, Recognition 1/1, AssemblyStructure 2/2, Configuration 11/11, Hardware 3/3, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3, Template skipped 1; no tool description changed since build `20261218-122110`. Next: the release
- [x] Group 5: scenario test, on build `20261220-020103` (session id: 67f07aab-26ef-4bdb-a3b4-98651dbf7385; launcher `run-1127\check5.ps1`, output `check5.out.txt`; 2.35 GB free, SOLIDWORKS pid 948 started from its exe at 01:59; started 02:03 through `Win32_Process.Create`, launcher pid 4408, `EXIT 0` 02:12, 191 calls, entry 21957dc; thirteen held, closed; S194 checked, its hidden body not reached, kept Waiting for the first session that meets one; S271 and S272 new, into group 6, S187 (f) into group 9, S251 met again; the check left a scratch part open, adopted and changed (S187 (f)'s case), SOLIDWORKS restarted from its exe at 02:13 under the grant; sort subagent default model 150k tokens, 3.5 min, 31 calls), its entry committed and sorted
- [x] S109: probed (not reproduced: about 45 min of load, the table and a kept pointer read every 20 s, no loss; parked again, S231's wording the way out; the "down to zero" release of `CommandInProgress` cutting another client's flag is S238's note, not filed again; default model, 171k tokens, 47.5 min, 92 calls; fed0646)
- [x] S231: committed (`0x800706B5` counted as a disconnect; an interop-free `SessionNotes.Lost` and a marker per reached pid and start time, so a reconnected server names the state too; not made live; default model, 157k tokens, 7 min, 70 calls; 627f5f1)
- [x] S150 (a): committed (S273; the one process only, a visible window by `EnumWindows` and an age of 3 min the conditions, the working set named; a windowless process reached before is a leftover, narrowing S231's line; not made live; default model, 132k tokens, 4.5 min, 55 calls; e2e6e92)
- [x] S189: probed (not reproduced: in the table 5 to 15 s after a start from its exe or the shell, 963 logged starts none late; the message fixed anyway, one wording with S231's for one state (`OutOfTable`), one 3-minute limit; default model, 131k tokens, 9.5 min, 48 calls; 834ce9e)
- [x] S150 (b): committed (S274, S150 closed; pid and start read after the attach, `otherSolidWorks` listing the rest; the wrong-start case held by unit tests only, the live test's stand-in process listed first anyway; Sonnet, 157k tokens, 6.5 min, 67 calls; d585322)
- [x] S60 (e): committed (S275; fields in MB, the warning in `warnings`, the plan's thresholds as written; the warning not made live; Sonnet, 115k tokens, 4 min, 30 calls; a5a24bb)
- [x] S81: committed (the three reads named did not move the stamp here, `vba_run` did; a read now records, as seen only, the stamp of documents clean at its bind; the plan's test kept as a guard; default model, 199k tokens, 12.5 min, 95 calls; 835e8f9)
- [x] S267: committed (the discard's stamp was already the server's; the fault was `doc_undo`'s refusal, now `NOT_SUPPORTED` naming the discard by an `EndsAt` in the undo record; default model, 148k tokens, 7 min, 59 calls; 8382e98)
- [x] S251: probed (found: `asm_interference`'s `Done()` sets the save flag, the stamp unchanged, and an assembly with a missing component opens dirty; the other reads set nothing, the pending-rebuild open and another configuration's insert not reproduced; the flag kept and named as `dirtyOnlyFrom`, `SwContext.FlagSetBy` left for S139; the subagent cut by the 5-hour usage limit and resumed by `SendMessage` after its reset; default model, the resumed half 234k tokens, 8.5 min, 46 calls; e1a7300)
- [x] S139: probed (found: a drawing with a detail view is marked changed by every export, its stamp unchanged; a cut-list table marks its part; the weldment rebuild case not reproduced; an owned drawing clean before the export saved again in place, any other's flag named; one SOLIDWORKS restart for S92's state; default model, 198k tokens, 20 min, 99 calls; c231b54)
- [x] S149 (b) and (c): committed (S276 and S277, S149 Open for (a); seven descriptions changed and trimmed, catalog 247.6 KB, `docs/tools.md` regenerated; (c)'s other proposals left in S149; default model, 288k tokens, 20 min, 123 calls; 38f8480)
- [x] S177 (a) and (b): committed (S278, S177 Open for (c); `sw_status` kept at 20 s; no new variable; the dispatcher hands back a result before it writes `Last`, the two older unit checks made to wait for it, filed as S279 into this group; default model, 170k tokens, 13.5 min, 96 calls; 44b9b9d)
- [x] S193: committed (the handle found again by its path, in `Prune` too; made stricter: an owned or adopted document reopened outside is foreign, unless S62 (d); how the reported case went stale still unknown; default model, 177k tokens, 16 min, 83 calls; bdd821f)
- [x] S236: committed (the component-path half not reproduced since S238, its test kept as a guard; hung = 30 s past the limit, no dialog, under 0.5 % CPU, read once at the limit; default model, 206k tokens, 12.5 min, 82 calls; 5d22035)
- [x] S240: committed (the filter in `DescribeSeenDialogs` and, sent back once for `sw_status`'s note, in `SwSession.ListDialogs`, so `dialog_list` and S236's hung rule drop the window too; not made live; Sonnet, 89k and 108k tokens over two rounds, 2.5 and 4.5 min, 34 and 50 calls; dddda49)
- [x] S188 (a): committed (S280; the dispatcher marked a call started before the cross-process lock, so a call cancelled there still ran: every call cancelled before its work now runs nothing, and `Attach` checks the caller before `Launch`; a cancel during `Launch`'s own 180 s wait left to the owner in S188; offline; default model, 165k tokens, 14 min, 64 calls; 1e588ed)
- [x] S188 (b): committed (S281, S188 Open for the owner's point; SOLIDWORKS 2023 writes no AP242, the test's file an AP214 export given AP242's schema; `outcome` in `recentOps` for a call its caller gave up on, `doc_open` only; default model, 209k tokens, 15 min, 92 calls; 0693902)
- [x] S271: committed (`CheckDriven` follows the rows that use a written row; made stricter: a driven dimension that already disagreed before the call fails the write too; S175's case not tested, S175 stays Open; one SOLIDWORKS restart for S92's state; default model, 167k tokens, 10.5 min, 58 calls; 5e0ad68)
- [x] S272: committed (a `changedIn` field and a warning; each target read per configuration before and after with `all`; Sonnet, 103k tokens, 5 min, 38 calls; 5c28a59)
- [x] S279: committed (`WorkItem.Complete()` after the record; the cleanup after the answer, out of a call's duration; S278's waits dropped where the record now comes first; Sonnet, 91k tokens, 8 min, 30 calls; d3e2c39)
- [x] Group 6: full live tests and release (build: `20261220-085932`, tag build-20261220-085932 at 0059f68, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, read back against `run-1127\claude.json.bak-before-20261220-085932`), `CATALOG: 165 tools, tools/list 247.6 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet"; the 20 items of the group in Waiting name the build; release subagent Sonnet, 64k tokens, 2 min, 9 calls); live tests on d3e2c39 started 2026-12-20 06:54 by `run-1127\group6-launch.ps1` through `Win32_Process.Create`, pid 18204, 2.40 GB free before, every class as group 5's list, output `group6.out.txt` with an `END` line, build `group6.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP6-1127 START`; watched by `watch.py` (ended once by Claude Code for low memory and started again); the commits from fed0646 on not pushed yet. **Live tests done on d3e2c39**, `END 0` 2026-12-20 08:56, 2 h: SketchEdit 103/103, PartFeature 61/61, FeatureManagement 43/43, AdvancedFeature 30/30, BodySheetMetal 52/52, Reference 52/52, Modelling 11/11, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5, as before), Molding 4/4, Properties 28/29 (the machine's custom material library, as before), Assembly 88/89 (`An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`, rerun alone after a restart 08:58 and passed: a flake, as before), Drawing 66/66, Export 22/22, M0 31/32 (`Status_lists_the_server_s_and_the_unsaved_documents_and_counts_the_rest`, S276's 36-document test, stopped by the memory guard, rerun alone after a restart 08:57 and passed), TopDown 4/4, Recognition 1/1, AssemblyStructure 2/2, Configuration 12/12, Hardware 3/3, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3, Template skipped 1; `docs/tools.md` regenerated in S149 (b)'s step. Next: the release
- [x] Group 6: scenario test, on build `20261220-085932` (session id: 9379e6e1-fd91-4735-814f-bae0ec34d82e; launcher `run-1127\check6.ps1`, output `check6.out.txt`; started 09:01, launcher pid 9088, stopped 8 s in by the 5-hour usage limit (`EXIT 1`), resumed 09:21 by `-Resume` after its reset, launcher pid 7976; 3,02 GB free, SOLIDWORKS pid 17268 started from its exe at 08.58; `EXIT 0` 09:30, 123 calls, entry 82bc5e8; twelve held, closed (S279 on its own test); S231, S273, S189, S280, S278, S236 and S240 not reached, kept Waiting for the first session that meets their state; S275 did not hold (its paging warning fires on a healthy SOLIDWORKS), back to Open; S282 new, into group 6 again; S283 and S284 new, into group 7; S176 met again; sort subagent default model 163k tokens, 5 min, 36 calls), its entry committed and sorted
- Added 2026-12-20 by the sort of group 6's check: S275's fix did not hold on build `20261220-085932`; it is fixed again and group 6 built and checked again before group 7, as the run's rule has it. S282, three wordings of this group's items found by the same check, goes into that round, since a build is made anyway (decided by the run, not the owner)
- [x] S275 again (2): committed (the warning only under 1 GB free, the trimmed share named inside it; the page-fault rate not read honestly (soft faults counted, hard ones need ETW); default model, 106k tokens, 6 min, 50 calls; 33e34ac)
- [x] S282: committed (a `ReopenedOutsideFrom` field never cleared, so the refusal says why each time; the export's reason for any drawing it may not save; documents the server loaded counted apart in `moreOpen`'s note; Sonnet, 155k tokens, 9 min, 85 calls; 404017c)
- [x] Group 6 again (2): full live tests and release (build: `20261220-121503`, tag build-20261220-121503 at 7ce400b, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, read back against `run-1127\claude.json.bak-before-20261220-121503`), `CATALOG: 165 tools, tools/list 247.6 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet"; S275 and S282 in Waiting name the build; release subagent Sonnet); live tests on 404017c started 2026-12-20 09:53 by `run-1127\group6b-launch.ps1` through `Win32_Process.Create`, pid 4244, 3.22 GB free before, every class as group 6's list, output `group6b.out.txt` with an `END` line, build `group6b.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP6B-1127 START`; watched by `watch.py` (ended twice by Claude Code for low memory, started again each time). **Live tests done on 404017c**, `END 0` 2026-12-20 12:09, 2 h 16 min: every class as in the run on d3e2c39 (FaceEdit 5/6 for S5, Properties 28/29 for the custom material library, Assembly 88/89 the flake, rerun alone after a restart 12:13 and passed; M0 31/32, S276's 36-document test stopped by the memory guard, rerun alone 12:12 and passed), but Export 2/22: S281's AP242 import hung `doc_open` 300 s on "Parsing file, pass 1" and the 19 tests after it failed behind the call; the class rerun alone after a restart 12:10 to 12:12 passed 22/22; filed as S285, a probe in group 7. Next: the release
- [x] Group 6 again (2): scenario test, on build `20261220-121503` (session id: 38acc7e9-212a-46ff-912d-ae2e3eace1cb; launcher `run-1127\check6b.ps1`, output `check6b.out.txt`; 2,84 GB free, SOLIDWORKS pid 14956 started from its exe at 12.13; started 12:16, launcher pid 3156, `EXIT 0` 12:21, 42 calls, entry 18cc427; S275 and S282 held, closed; S286 new (two more messages calling a reopened part the user's), into group 7; sort subagent default model), its entry committed and sorted
- Added 2026-12-20 on the owner's word ("stop sebelum mulai grup 7"): the run stops here, before group 7's first step; the next session goes on from it. Stopped 2026-12-20 12:30 with group 6 done: its second build `20261220-121503` checked, S275 and S282 closed; next step S248
- [x] S248: committed (the blank measured along its largest face's longest edge and across it by `GetExtremePoint`, the DXF along its longest solid line, as SOLIDWORKS writes a tilted blank turned; a thickness not the sheet's now a warning; sheetmetal_flatten's description changed, shorter, `docs/tools.md` regenerated; default model, 191k tokens, 11 min, 79 calls; a702291)
- [x] S260: committed (an edge asked for still in place after the fillet fails the call and rolls it back, naming each edge left and its body, warning 13 alone too; a face bounded by the edge alone measured across its rim; no description changed; default model, 171k tokens, 9.5 min, 74 calls; b83683c)
- [x] S234: probed (not reproduced: three builds of the finding's cove boss each rounded the 5 mm stretch alone, -1.073 mm³ exact; parked until met again, decided by the run; no code changed; default model, 133k tokens, 4 min, 60 calls; d71a15a)
- [x] S249: probed (found: the profile was four lines with no relations; its base line's ends now coincident with the edge's vertices, the sides perpendicular, the far side parallel, its length dimensioned, and the result says the flange follows the edge, or warns where the sketch is not fully defined or SOLIDWORKS draws the profile; no description changed; default model, 179k tokens, 8.5 min, 88 calls; 0297ce1)
- [x] S247: committed (the three growth checks read the faces on surfaces the part lacked before (`SurfaceKey`), the smallest reach off the sheet face per edge, the bend's off the face's plane at the bend line; the edge flange's edges resolved again per API variant (`ENTITY_STALE` after a rollback); the bend's hint names `flip:true` and `fixedAtMm`; a rollback leaves folders and system nodes out of "Rollback incomplete"; sheetmetal_edge_flange's and sheetmetal_miter_flange's descriptions reworded, shorter, `docs/tools.md` regenerated; one SOLIDWORKS restart for S92's state; default model, 241k tokens, 17.5 min, 123 calls; 468a3d8)
- Added 2026-12-20 on the owner's word ("pindah sesi pas subagent yang sekarang beres"): this session stops after S247; the next session goes on from S270. Group 7's commits from a702291 on not pushed yet (pushed at its release)
- [x] S270: committed (drawn with `AddToDB` on, its ends read back after the bend, a warning per end moved; the snap reach follows the zoom (0.5 mm snapped on a 500 x 300 plate, not on 50 x 30); it folds out of the line's face, away from the material; sheetmetal_bend's description changed, 5 bytes shorter, `docs/tools.md` regenerated; default model, 152k tokens, 11 min, 94 calls; 311b5d6)
- [x] S198: committed (warning 51 was already reported (S84 (b)); the body's Check3 faults counted before and after every edge flange, a rise warned of, a kept flange's error naming its rebuild state and faults (not made live: no input keeps a flange whose checks fail); edge flange only; no description changed; default model, 126k tokens, 8.5 min, 45 calls; 36845fa)
- [x] S228: committed (all three points; (a) only a near miss refused, an `{at}` on a segment still takes it; (b) a bare 2D point already took the sketch point, the finding's was a model point, now the sketch point there first; (c) a hint only; no description changed; one SOLIDWORKS restart for S92's state; default model, 173k tokens, 14 min, 63 calls; 3b10e31)
- [x] S223: committed (a rib's faces are planes through the axis, so both senses tied and the line read the same; a tie now broken by the seed faces' points turned onto the result faces, and every named sense ends with the first copy's direction from the axis; no description changed; Sonnet, 137k tokens, 7 min, 53 calls; f9bc82d)
- [x] S222: committed (`GetLineAtIndex3` and `GetArrowHeadAtIndex` give the lines and arrows in sheet metres; checked where they run against the frame only (edge, border, title block), views and annotations still against the text; a horizontal dimension for the test, the tool making no chain; no description changed; default model, 139k tokens, 13 min, 54 calls; 74c7400)
- [x] S136: probed (found: a cut line's letters are no view's annotations; `IDrSection.GetTextInfo` gives each letter's upper left corner in sheet metres, `GetTextFormat` its height; they now join the parent view's placed annotations, warned of, not moved (no setter); a turned letter not probed; no description changed; default model, 178k tokens, 17 min, 67 calls; caa71dd)
- [x] S239: committed (a new view brings its holes' marks and `AutoInsertCenterMarks2` marks them again, so even the first call doubled them; a new mark where one was is deleted after the call and counted `alreadyMarked`; the old center-mark test passed only by the doubling, now removes the view's own mark first; no description changed; Sonnet, 129k tokens, 7.5 min, 59 calls; 58cbc7e)
- [x] S262: committed (an interop-free `CenterMarkRule`: 0 added and more face-on circles than marks on the view warns of the long session's state and the restart, hedged; read only for views that got no mark, never for an assembly view; seen once live with the insert skipped by a switch since removed; no description changed; Sonnet, 113k tokens, 7 min, 60 calls; c7f5364)
- [x] S135: committed (a table made with no `atMm` stays where made when free, else moves to S128's first free spot, read back, or stays warned with the `atMm` hint; revision and cut-list tables alike; drw_table_add's description changed and trimmed, `docs/tools.md` regenerated by the main session; default model, 152k tokens, 10.5 min, 39 calls; 0707c41)
- [x] S283: committed (the default template's first configuration suppresses new features; `FeatureVerifier.Result` reads the main feature in each other configuration and warns naming those, `feature_suppress_set {configs:'all'}` the way; left suppressed; no description changed; default model, 107k tokens, 7 min, 39 calls; d82e5ca)
- [x] S284: probed (found: the metres are SOLIDWORKS' own, a process state as S72's: the scenario's part, opened read-only, kept metres in its folder names and TOTAL LENGTH, a fresh SOLIDWORKS gives mm, `model_cut_list {update:true}` puts mm back; an interop-free `MetreText` rule, the table and `model_cut_list` warning, the cells returned as read; no description changed; test parts left in `Documents\solidworks-mcp\s284`; default model, 152k tokens, 7.5 min, 68 calls; e36710a)
- [x] S285: probed (found: SOLIDWORKS 2023's STEP reader holds its AP242 question back while SOLIDWORKS is behind another window, every time, a fresh SOLIDWORKS too: no dialog, so nothing to answer; the watchdog now brings it to the front until a question is answered, for a STEP whose schema is neither AP203's nor AP214's (`StepSchema`); not tested while the owner works in another program; no description changed; default model, 220k tokens, 34 min, 115 calls, past twice the median, lesson written; bfa6dbe)
- [x] S286: committed (`OwnerWording` gains the reopened part's note and refusal, from `ReopenedOutsideFrom`; `doc_close`'s hint names adopting then closing for a reopened document only; that close not probed; no description changed; Sonnet, 95k tokens, 4 min, 41 calls; 6348a0f)
- [x] Group 7: full live tests and release (build: `20261221-040058`, tag build-20261221-040058 at 0645af3, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, read back against `run-1127\claude.json.bak-before-20261221-040058`), `CATALOG: 165 tools, tools/list 247.6 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet"; the 17 items of the group in Waiting name the build; release subagent Sonnet, 64k tokens, 1.5 min, 10 calls; live tests on 6348a0f started 2026-12-21 01:24 by `run-1127\group7-launch.ps1` through `Win32_Process.Create`, pid 15632, 1.86 GB free before, every class as group 6's list, output `group7.out.txt` with an `END` line, build `group7.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP7-1127 START`; watched by `watch.py` (ended once by Claude Code for low memory and started again); the commits from a702291 on not pushed yet. **Live tests done on 6348a0f**, `END 0` 2026-12-21 03:53, 2 h 29 min: SketchEdit 106/106, PartFeature 62/62, FeatureManagement 43/43, AdvancedFeature 30/30, BodySheetMetal 60/60, Reference 52/52, Modelling 13/13, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5, as before), Molding 4/4, Properties 28/29 (the machine's custom material library, as before), Assembly 88/89 (`An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`, rerun alone after a restart and passed: the flake, as before), Drawing 70/70, Export 22/22 (S285's AP242 import held), M0 31/32 (S276's 36-document test stopped by the memory guard, rerun alone and passed), TopDown 4/4, Recognition 1/1, AssemblyStructure 2/2, Configuration 13/13, Hardware 3/3, Visuals 3/3, Simulation 17/17, SimulationExtras 1/3 (two guard-stopped at about 0.4 GB free, each rerun alone after a restart and passed, the nonlinear one in 3 min), Template skipped 1; reruns in `group7.rerun.txt`; `docs/tools.md` regenerated in S270's and S135's steps. Next: the release)
- [x] Group 7: scenario test, on build `20261221-040058` (session id: 00027b37-c9cb-498d-a179-20723914e7f3; launcher `run-1127\check7.ps1`, output `check7.out.txt`; 2.53 GB free, SOLIDWORKS pid 18052 started from its exe at 04.02; started 04:03 through `Win32_Process.Create`, launcher pid 11668, `EXIT 0` 04:13, 160 calls, entry 9507016; sixteen held, closed (S284 in its own state, met live); S262 did not hold (a false warning on marked countersunk holes), back to Open; S287 to S290 new, into group 7 again; the check opened a blank tab in the owner's Notepad window for S285 and left it; watcher ended once by Claude Code for low memory and started again; sort subagent default model 138k tokens, 4.5 min, 44 calls), its entry committed and sorted
- Added 2026-12-21 by the sort of group 7's check: S262's fix did not hold on build `20261221-040058`; it is fixed again and group 7 built and checked again before group 8, as the run's rule has it. S287, S288, S289 and S290, small points of this group found by the same check, go into that round, since a build is made anyway (decided by the run, not the owner)
- [x] S262 again (2): committed (circles grouped by centre; a mark's centre read from `ICenterMark.GetPosition`, as the annotation's position lies a radius off, which a first try's matching missed on every hole; a mark whose centre cannot be read covers a centre left; no description changed; default model, 159k tokens, 12.5 min, 72 calls; c8b6274)
- [x] S287: committed (SOLIDWORKS moves the drawn profile into a sketch of its own when the flange is made; the lengths now read after it from the sketches under the flange, none named and a warning where their count differs from the edges'; no description changed; default model, 111k tokens, 7 min, 34 calls; 48fd3d8)
- [x] S288: committed (ANGLE* properties left out of `model_cut_list`'s count by name; a drawing table's cells carry no name, so a 45° angle cell may still count, written into the item; `weldment_member` warns of metre folder names through the same rule, by unit test only; no description changed; Sonnet, 100k tokens, 5 min, 46 calls; 7b503da)
- [x] S289: committed (`doc_activate` binds nothing, so no `Prune` ran, and `Track` gave the old owned entry the live object found by title; `Track` now rebuilds an entry whose own object is disconnected, as `Prune` does; no description changed; default model, 100k tokens, 6.5 min, 31 calls; ac77c67)
- [x] S290: committed (the fillet's refusal now says to round each body's edges in a call of its own; probed: a bend fails when the side that stays is the thin strip (0.26 to 2 mm on a 2 mm sheet of radius 1), not the moving one, so the hint names the stay side's reach under radius plus twice the thickness and points to `fixedAtMm`; no description changed; Sonnet, 125k tokens, 8.5 min, 62 calls; 98eb963)
- [x] Group 7 again (2): full live tests and release (build: `20261221-072222`, tag build-20261221-072222 at 29251cc, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, read back against `run-1127\claude.json.bak-before-20261221-072222`), `CATALOG: 165 tools, tools/list 247.6 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet", build 20261221-040058's page saying it was superseded; S262 and S287 to S290 in Waiting name the build; release subagent Sonnet, 64k tokens, 1.5 min, 11 calls; live tests on 98eb963 started 2026-12-21 05:01 by `run-1127\group7b-launch.ps1` through `Win32_Process.Create`, pid 2168, 2.06 GB free before, every class as group 7's list, output `group7b.out.txt` with an `END` line, build `group7b.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP7B-1127 START`; watched by `watch.py` (ended once by Claude Code for low memory and started again); the commits from c8b6274 on not pushed yet. **Live tests done on d504efe** (no `src` or `tests` change since 98eb963), `END 0` 2026-12-21 07:19, 2 h 18 min: SketchEdit 106/106, PartFeature 62/62, FeatureManagement 43/43, AdvancedFeature 30/30, BodySheetMetal 61/61, Reference 52/52, Modelling 13/13, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5, as before), Molding 4/4, Properties 28/29 (the machine's custom material library, as before), Assembly 88/89 (one guard stop, the rest one by one; the flake `An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`, rerun alone after a restart and passed), Drawing 71/71, Export 22/22, M0 32/33 (S276's 36-document test stopped by the memory guard, rerun alone and passed), TopDown 4/4, Recognition 1/1, AssemblyStructure 2/2, Configuration 13/13, Hardware 3/3, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3, Template skipped 1; reruns in `group7b.rerun.txt`; no tool description changed since build `20261221-040058`. Next: the release)
- [x] Group 7 again (2): scenario test, on build `20261221-072222` (session id: 7107539b-31f9-4cfb-8a83-9c425bd9b757; launcher `run-1127\check7b.ps1`, output `check7b.out.txt`; 2.83 GB free, SOLIDWORKS pid 9016 started from its exe at 07.23; started 07:24 through `Win32_Process.Create`, launcher pid 6084, `EXIT 0` 07:30, 86 calls, entry 17aa225; S287, S289 and S290 held, closed; S288 checked in the normal state only, kept Waiting; S262 did not hold again (no mark matched in a top view), back to Open; S291 new, into group 7's third round; sort subagent default model 121k tokens, 3.5 min, 31 calls)
- Added 2026-12-21 by the sort of group 7's second check: S262's second fix did not hold on build `20261221-072222` (a top view); it is fixed a third time and group 7 built and checked again before group 8. S291, a small point of this group found by the same check, goes into that round (decided by the run, not the owner)
- [x] S262 again (3): committed (probed: `ICenterMark.GetPosition` is the hole's centre in the view's own axes from the view's centre, unscaled, so a mark stands at `IView.Position + scale × (x, y)`; equal to model coordinates only in a front view of a part centred on its origin, why round 2 held there alone; tested in front, top and right views at 1:1 and 1:2; the probe also found S239 (closed) adding second marks at 1:2, the annotation positions drifting past its tolerance, fixed here by matching on the same centres; no description changed; default model, 188k tokens, 17 min, 77 calls; 98a6f79)
- [x] S291: committed (the check already held the reach to a window of the moving side's reach x sin(angle), plus or minus r + 2t; the line now names the expected figure and the allowance; no description changed; Sonnet, 95k tokens, 5 min, 33 calls; 99e8574)
- [x] Group 7 again (3): full live tests and release (build: `20261221-102904`, tag build-20261221-102904 at 1a7c9fd, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, read back against `run-1127\claude.json.bak-before-20261221-102904`), `CATALOG: 165 tools, tools/list 247.6 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet", build 20261221-072222's page saying it was superseded; S262 and S291 in Waiting name the build; release subagent Sonnet, 62k tokens, 1.3 min, 11 calls; live tests on 99e8574 started 2026-12-21 07:58 by `run-1127\group7c-launch.ps1` through `Win32_Process.Create`, pid 16444, 2.19 GB free before, every class as group 7's list, output `group7c.out.txt` with an `END` line, build `group7c.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP7C-1127 START`; watched by `watch.py` (ended once by Claude Code for low memory and started again); the commits from 98a6f79 on not pushed yet. **Live tests done on 72d02ab** (no `src` or `tests` change since 99e8574), `END 0` 2026-12-21 10:14, 2 h 16 min: SketchEdit 106/106, PartFeature 62/62, FeatureManagement 43/43, AdvancedFeature 30/30, BodySheetMetal 62/62, Reference 52/52, Modelling 13/13, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5, as before), Molding 4/4, Properties 28/29 (the machine's material library, as before), Assembly 88/89 (a guard stop, then one by one, the flake rerun alone after a restart and passed), Drawing 72/72, M0 32/33 (S276's test guard-stopped, rerun alone and passed), TopDown 4/4, Recognition 1/1, AssemblyStructure 2/2, Configuration 13/13, Hardware 3/3, Visuals 3/3, Simulation 17/17, Template skipped 1; Export 2/22 and SimulationExtras 0/3 were the environment's, not the diff's (center marks and a bend line only): one AP242 import hung on "Parsing file, pass 1" with 0.2 GB private before and the other 19 queued behind it, and the Simulation tests met SOLIDWORKS' "continue to load SOLIDWORKS Simulation?" question after a forced restart; both classes rerun alone on a fresh SOLIDWORKS by `run-1127\group7c-rerun.ps1` (detached, `END 0` 10:25): Export 22/22, SimulationExtras 3/3 (a guard stop, then one by one); reruns in `group7c.rerun.txt` and after `GROUP7C-RERUN-1127 START` in `summary.txt`; no tool description changed since build `20261221-072222`. Next: the release)
- [x] Group 7 again (3): scenario test, on build `20261221-102904` (session id: 936617ae-e7e0-492e-8340-6257be1369ca; launcher `run-1127\check7c.ps1`, output `check7c.out.txt`; 2.10 GB free, SOLIDWORKS pid 6400 started from its exe at 10.30; started 10:30 through `Win32_Process.Create`, launcher pid 11960, `EXIT 0` 10:35, 50 calls, 0 errors, entry 728fb34; S262 and S291 held, closed; S239 checked; S292 new, into group 8; group 7 done), its entry committed and sorted
- Added 2026-12-21 by the sort of group 7's third check: S262 and S291 held on build `20261221-102904`, so group 7 is done. S292, a small point of S291's kind found by the same check, goes into group 8, before its live tests (decided by the run, not the owner)
- For the report, from group 7 (2026-12-21): group 7's first check (session 00027b37) opened a blank tab in the owner's Notepad window and left it there; test files left on disk, none in the repo: `Documents\solidworks-mcp\s284` (S284's subagent), `Documents\solidworks-mcp\uji-072222` and `uji-102904` (the second and third checks' saved parts); the third check's sort subagent cost 129k tokens, 3 min, 30 calls; group 7 took three builds (040058, 072222, 102904), S262 three fixes (the circles counted per centre, then the marks read in the view's own axes)
- [x] S265: committed (the least over the faces now from `IModelDoc2.ClosestDistance`, 0 where they cross or touch, Measure read once on the nearest face; the same fault held for an axis, a line and a point; no description changed; default model, 175k tokens, 10 min, 29 calls; a4ea29a)
- [x] S266: committed (Measure gives the center distance only for an arc on a plane square to a full cylinder's axis; a curve against a face now read by `ClosestDistance`, or sampled over its span; `ClosestDistance` reads center to center for coplanar circles and parallel cylinders, which S265's fix had taken (a pin's body 3 for 5.083), corrected here; no description changed; default model, 192k tokens, 17 min, 36 calls; 6e8d84d)
- [x] S197 (a): committed (S293; faces on two planes already read right; two on one plane had no `normalDistanceMm`, two touching no distance either, now filled from the planes and `ClosestDistance`; no description changed; Sonnet, 144k tokens, 9 min, 33 calls; 876a6d8)
- [x] S197 (b) and S203: committed (a component stands for its bodies, a subassembly for its parts', read whole body to whole body by `ClosestDistance`; a shared volume reads 0 with a warning that they interfere; `{type:"body", component, name}` is that component's body; not tested live: the 20 s pair budget, a lightweight part in a subassembly, surface bodies; model_measure's description changed, paid for in itself, `docs/tools.md` regenerated; default model, 281k tokens, 26 min, 58 calls; 360774d)
- [x] S196: committed (the hint names the mates the call put in error and tells a conflict among existing mates from one with the new mate; the rollback puts back every component at every level, rebuilds, and names one its other mates hold elsewhere; an accepted mate that puts an existing one in error now warns; about 8 other live tests that add mates left to the group's run; `PlacementMap`, `Placements` and `AsmMath.Moved` ready for S183; SOLIDWORKS crashed once at 12.4 GB, lesson written; no description changed; default model, 235k tokens, 38 min, 60 calls; e2e47b2)
- [x] S183: committed (a `changes` list with places, turn, volume and box, at most 20; the warning past 1 mm or 1 % for what the call did not name, and for every reshaped part; placements by `GetXform`, about 1.5 s for 300 components; (d) in part: the turn listed, not warned of; not covered: other tools' rebuilds, a lightweight part's shape; no description changed; default model, 241k tokens, 29 min, 43 calls; 0346833)
- [x] S178: committed (`near` with `component` read in the component's coordinates by the three lists and by `where` queries, results of an assembly say `frame: "assembly"`, a miss names the frame and gives the point converted; a listing's `pickMm` stays the assembly's; the label in `PointFrame`, the conversion in `TopoQuery.ToAssembly`; the server's instructions and the filter's `near` changed and trimmed, `docs/tools.md` unaffected; default model, 225k tokens, 12 min, 39 calls; a255a3f)
- [x] S220: committed (a named component stands for itself and what is below it in the three lists and `where` queries, `extreme` over all, `near` in the subassembly's own coordinates, a warning when it leaves nothing to search; `asm_mate_add` takes the found face's part first; an unknown name stays `ENTITY_NOT_FOUND`, `at` with a subassembly not widened; no description changed; Sonnet, 151k tokens, 11.5 min, 28 calls; 6c8ffd3)
- [x] S255: committed (`matesToChildren` beside `mates`; `pickMm` on each mate entity, renamed from `pointMm`, a plane's or axis' only where it lies on it; `frame` once per result, `asm_mate_add`'s and `asm_replace`'s too; `asm_mate_list` of 66 mates 4.2 s to 6.8 s, under the double allowed; no description changed; Sonnet, 172k tokens, 32 min, 46 calls; 334cc17)
- [x] S232: probed (not reproduced: `fully` in 11 arrangements, in the entries' own sequence and on their build; a distance mate's flip is not counted; parked until met again, decided by the run; no code changed; default model, 179k tokens, 11 min, 28 calls; f87b610)
- Added 2026-12-22 on the owner's word ("pindah sesi"): this session stops at S233, whose subagent the usage limit cut off; S183, S178, S220, S255 and S232 were done in it. The next session goes on from S233, SOLIDWORKS restarted first: it holds four test documents of S233's probe (`s233*`, in the temp folder, two of them dirty) and 5.5 GB private; none is the owner's. Group 8's commits from a4ea29a on are not pushed yet (pushed at its release). Two entries of other sessions in `findings.md` (2026-12-21 and 2026-12-22, folders moved with their references) are neither committed nor sorted: not the run's, left as they are. `run-1127\tick.py` and `run-1127\next.py`, run from the repo, tick a step and start the next one (`next.py` writes the date 2026-12-22: change it)
- [x] S233: committed (the fault not reproduced in about 26 arrangements over two sessions, its cause unknown; the stale warning now also names closing and reopening the parent, which cleared it on 2026-12-19; no false warning for a suppressed instance; the stash run-1127-S233 no longer needed, left; no tool description changed; default model, second subagent 167k tokens, 28 min, 41 calls; 6022abc)
- [x] S210 (b) and (d): committed ((d) each overlapping pair has its box from the overlap body's extremes, the frame named once, a pair that only touches its center alone; (b) not reproduced, touching pairs across a subassembly's boundary are listed, a guard test kept; the item moved whole; no tool description changed; default model, 176k tokens, 15.5 min, 28 calls; f0d22c1)
- [x] S254: committed (not the alignment: CreateMate makes no symmetric mate of a reference plane in any; made on faces, changed to the planes, solved from where the parts stood; closest tries the other alignment once and says so, a given one never swapped; two entities of one component taken; a component with no planar face still refused; the other live tests that add mates left to the group's run; asm_mate_add's description changed, paid for in itself, docs/tools.md updated; default model, 253k tokens, 31 min, 61 calls; f2f6f33)
- [x] S243: committed (SOLIDWORKS' temporary axis, picked by a point on the wall and read back; in the part's own document where two axes lie on one line, given a window for that moment when it has none; asm_mate_add and model_measure only; a face not round refused, naming the wall and the reference axis by name; limit mates of an axis by AddMate5; made stricter: a distance mate of a line or axis and a plane is checked and keeps its side; not covered by a test: a part inside a subassembly, a cut made in the assembly; the other live tests that add mates left to the group's run; both descriptions changed, paid for in themselves, docs/tools.md updated; default model, 337k tokens, 33 min, 79 calls; 1ac1e5d)
- [x] S259: probed (a lost mate can be re-pointed, by ModifyDefinition or EditMate4; asm_replace takes each to the one face of the same kind at the same place, reads it back and names it in matesRepointed, the rest in a warning with the reason; seven mate types, on flat, round, conical and spherical faces; two traps held by tests: an axis the other way swaps the alignment, other configurations' values and suppression are set again; not tested: cone and sphere faces, limits by configuration, the suppressing of a mate that would move a component; asm_replace's description changed, paid for in itself, docs/tools.md updated; default model, 255k tokens, 41 min, 70 calls; fba3936)
- [x] S244: committed (not by persistent ids, which end with the move: found by file, place and configuration, a virtual part by its name before the ^; moved gives the names they have now; a form that fails is dissolved and read back, a file written is named and left; a saveTo that exists refused first; dissolve had the same slips, fixed with it; made stricter: dissolve fails when a component is not at the top level; known gap: a dissolve that fails its check is not rolled back; no description changed; default model, 207k tokens, 16 min, 32 calls; 1c404a5)
- [x] S186 (a) and (b): committed as S294 ((a) asm_insert {like} takes a component's place in the top assembly, nested or suppressed too, refused with originMm or rotation; (b) an import's parts are not virtual but in memory with no file: SOLIDWORKS drops one with its last instance suppressed, so the suppress warns and the resolve is refused naming the file; a truly virtual part resolves; S186 stays Open for (c); S295 filed, a lead written into S5; asm_insert's description changed, paid for in itself, docs/tools.md updated; default model, 253k tokens, 19 min, 51 calls; 631b106)
- [x] S292: committed (the reach taken on the side the bend lifts, the sheet's thickness not counted, a bend the other way off the sheet's other face; the line reads "between a and b mm"; S291's test names the window as the line does; no description changed; Sonnet, 102k tokens, 6 min, 18 calls; 8b23018)
- [x] Group 8: full live tests and release (build: `20261222-182557`, tag build-20261222-182557 at 0a273a5, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, read back against `run-1127\claude.json.bak-before-20261222-182557`), `CATALOG: 165 tools, tools/list 247.6 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet"; the 18 items of the group in Waiting name the build; published from a detached worktree, as `findings.md` holds other sessions' entries; release subagent Sonnet, 92k tokens, 1.5 min, 12 calls): live tests on 8b23018 started 2026-12-22 15:39 by `run-1127\group8-launch.ps1` through `Win32_Process.Create` (by `powershell.exe`: under `pwsh` the runner reads its free memory as -1 and its guard is off, so a first start was stopped after 2 min), pid 1744, 3.1 GB free before, the 25 classes of group 7's list with the ones group 8 changed first (Assembly, AssemblyStructure, Reference, BodySheetMetal, Hardware, TopDown), output `group8.out.txt` with an `EXIT` line, build `group8.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP8-1127 START`; watched by the plugin's `watch.py` (ended twice by Claude Code for low memory and started again); **Live tests done on 8b23018**, `EXIT 0` 2026-12-22 18:17, 2 h 37 min: Assembly 120/121 (a guard stop, then one by one; the flake `An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`, rerun alone and passed), AssemblyStructure 6/6, Reference 57/57, BodySheetMetal 63/63, Hardware 3/3, TopDown 5/5, SketchEdit 106/106, PartFeature 62/62, FeatureManagement 43/43, AdvancedFeature 30/30, Modelling 13/13, SurfaceShape 8/8, Weldment 18/18, FaceEdit 5/6 (S5, as before), Molding 4/4, Properties 28/29 (the machine's material library, as before), Drawing 72/72, Export 2/22 (the AP242 import hung, the rest queued behind it, as in group 7's third round, so not the group's; S296; rerun alone 21/22, the AP242 test then alone 1/1), M0 32/33 (its 36-document test past the guard's 4.5 GB, as before; alone with a limit of 14 GB 1/1), Recognition 1/1, Configuration 13/13, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3, Template skipped; reruns by `run-1127\group8-rerun.ps1`
- [x] Group 8: scenario test, on build `20261222-182557` (session id: 5e4259af-8625-4f1a-93c6-2571458f421e; launcher `run-1127\check8.ps1` (`-Resume` to resume), output `check8.out.txt`, pid in `check8.pid`; 3.2 GB free, SOLIDWORKS pid 20040 started from its exe, check started 18:27, pid 19476, `EXIT 0` 18:35, about 8 min, 211 calls, 7 errors (all refusals tested), entry b0c9881; all 18 held, closed; S297 to S301 new, into group 9; group 8 done), its entry committed and sorted; then the owner moves to a new session (their word, 2026-12-22)
- Added 2026-12-22 by the sort of group 8's check: the 18 items held on build `20261222-182557`, so group 8 is done. Five new items go into group 9 (decided by the run, not the owner): S297 (`doc_open` of a STEP cuts decimals off, reported `ok`) as its first step, because it gives wrong sizes with no word and `OpenService.cs` is that group's file; S298 (`asm_structure` form writing a part's unsaved changes, `moved`'s names), S299 (`model_measure`'s face on a tie), S300 (`asm_mate_list`'s error count and a lock mate's point) and S301 (a warning's "the user's") at its end, before its live tests, because they are small and a build is made anyway. The owner moves to a new session here (their word, 2026-12-22); the next step is S297 Handed over with nothing running: no runner, no subagent; SOLIDWORKS open, last used by the scenario test, so restarted before S297's probe. `sw2023` pushed with this commit; only the two entries of other sessions in `findings.md` stay uncommitted, for the owner's yes. The stash `run-1127-S233` is no longer needed (S233 is in 6022abc), left for the owner to drop. Sort subagent 143k tokens, 1.9 min, 16 calls.
- [x] S297: committed (the older STEP translator, which doc_open forced by turning 3D Interconnect off, stops reading a number at its decimal point; a part's STEP now goes through 3D Interconnect, unlinked, and reads exactly; one with an assembly structure or another schema keeps the older one and warns, as 3D Interconnect puts every component at the origin; S5's shelled tray is a solid now, S5 stays Open for assembly STEPs and AP242; the comma as the cause inferred, no system with a point tried; AP242's test left to the group's run; S187's step reads the places of an assembly STEP put in by asm_insert, lost in a raw call; no tool description changed; default model, 304k tokens, 21.5 min, 66 calls; f21bba8)
- [x] S180: probed (reproduced: the flag is NeedsRebuild2 and true, set by a part derived from another, which one forced rebuild leaves waiting, a chain's last part with its old volume; doc_rebuild of an assembly still waiting makes one plain pass more, and it and model_review name what waits, a base outside the assembly apart; asm_interference no longer rebuilds for a flexible subassembly's own flag; that the sessions' assemblies held derived parts is inferred; no tool description changed; default model, 247k tokens, 34.5 min, 56 calls; 792f435)
- [x] S179 (b) and (d): committed (S302: equation_set and dimension_set list every fault in featureErrors when the rebuild reports problems; doc_rebuild lists warnings in featureWarnings, apart from errors; it and model_review name a component's fault by its path and the feature in its document; gaps: a part placed many times lists its features once, a component in a configuration not shown is not looked into, the mate case of 2026-12-10 without a test; doc_rebuild's description changed, shorter; Sonnet, 181k tokens, 21.5 min, 51 calls; e00656f)
- [x] S179 (a), (c) and (f): committed (S303: model_review warns of a converted or offset loop that gained segments and of a profile an extrude or revolve needs closed that no longer is; a failed sketch or extrude says whether its contour closes or crosses itself, as error 51 is given for both; a folded part's flat pattern reads not checked, nothing is flattened for it; 51 sketches reviewed in 965 ms, was 920; gaps in the item: one gained segment alone, a regular loop that still closes, sweep and loft profiles, an assembly's sheet-metal parts; model_review's description changed, docs/tools.md regenerated, S302's with it; S179 stays Open for (e); default model, 116k tokens, 40 min, 72 calls; 1e5c726)
- [x] S215: committed (absorbed sketches and children the first pass leaves go in a second one with their equations, both one undo step; a call that leaves a feature asked for is undone and says so; names read from the tree, so no '?' on a sheet-metal part; keptEquations lists what stays; gaps: the fillet with error 51 not reproduced, keptEquations and an undo that fails without a test; S304 filed: a later doc_undo after a delete of driven dimensions crashes SOLIDWORKS, HEAD too; no tool description changed; default model, 294k tokens, 31.5 min, 64 calls; 3df7f0b)
- [x] S304: probed (the server's own fault: dimension objects it had looked up before a delete, an equation's or feature_info's, released after it, made the undo bring back freed memory, the user's Ctrl+Z too; feature_delete releases them right before it deletes; no refusal, no warning; S215's put-back covered by the same; gap: the server's other deletes, the rollback of a failed feature among them, do not release first; no tool description changed; default model, 250k tokens, 20.5 min, 49 calls; 01b0b89)
- [x] S187 (a) and (b): committed (S305: SOLIDWORKS lists an import's parts only once a component is asked for its document, so they read foreign; doc_open claims them, by the document and not its path, and leaves foreign what was open or on disk before; doc_save writes those not on disk yet; two faults that wrote over a user's file fixed: a save over a file put at an import's path since, and asm_insert of a part's STEP over an existing <step>.SLDPRT, both refused now; asm_insert of an assembly STEP, which never worked, refused with the reason, S5's line corrected; gap: after a server restart the parts of a reopened assembly are foreign again; M0's test of 36 documents left to the group's run; no tool description changed; default model, 345k tokens, 31 min, 64 calls; 7adb0fb)
- [x] S187 (f): committed (S306: a part with no window that the server's assembly loads is the server's when the server owned or wrote its file and the file is as it left it; doc_close {discard} closes an adopted document the user has no window of when all its unsaved changes are the server's, a copy to the backup folder first, else refused with the reason; S62 (d)'s claim asks the file's state too; gaps: a property or colour set by hand over the server's unsaved change is only in the copy, after a server restart such a discard is refused; S307 filed; doc_close's and doc_activate's descriptions and the guide changed, docs/tools.md updated; default model, 272k tokens, 28 min, 49 calls; 47810e1)
- [x] S187 (c) to (e): committed (S187 whole: doc_save {all} saves every unsaved document the server owns and {references} the target and what it references, parts first, then assemblies from the innermost, then drawings, the flags read once at the end; foreign, read-only, never saved and adopted ones skipped and listed with why; a failed save named, the rest go on; doc_close counts what closed along as saved, unchanged or not saved; doc_save's and doc_close's descriptions changed, doc_new, doc_list, doc_activate and doc_pack trimmed to pay, docs/tools.md updated; default model, 314k tokens, 29.5 min, 66 calls; 14760af)
- [x] S307: committed (overwrite:true backs up a file changed since the server wrote it, and asm_insert refuses it as a STEP's part; a save by the server marks again the files it wrote before and rewrites, so its own overwrites make no needless backup; gap: a change by another program during a server save counts as the server's; doc_save's, doc_pack's, model_export's and model_export_all's descriptions changed, docs/tools.md and README.md updated; Sonnet, 152k tokens, 11.5 min, 30 calls; 80ec065)
- [x] S211: committed (doc_open, asm_insert and model_review name a component whose loaded file is not the one its assembly would load with nothing else open, at every level, with the way out; the stored path is read from the assembly file's own stream, undocumented, as no API gives it with a same-named document open, an unreadable file told by model_review; a moved or copied project gives no warning; 34 to 63 ms of a 3.8 s doc_open of 66 components; gaps: asm_replace, a drawing, an assembly already open; S158 repeatable now, noted there, the next plan's; no tool description changed; default model, 293k tokens, 36 min, 74 calls; c17628f)
- [x] S250: committed (config_activate and sheetmetal_flatten run on a document the server opened read-only: a configuration stays switched and the result says so, a flatten is measured with its bend lines and folded back before the call returns, the flat's figures apart from the folded part's; their save flags named as theirs, so doc_close tells of no lost changes; the user's own document stays refused; S308 filed, the crash of a reopen in another configuration, the next plan's; config_activate's, sheetmetal_flatten's and sheetmetal_export_flat's descriptions changed, docs/tools.md updated; default model, 320k tokens, 28.5 min, 56 calls; 3383ac8)
- [x] S137: committed (with S138, one subagent and one commit, both small and in one file, moved together by the run: CloseDoc of a part an open drawing or assembly uses only took its window and save flag, so doc_close refuses it before saving or discarding, INVALID_ARGUMENT, and names the documents that use it; the dialog hint only with a dialog up; gap: a lightweight component and a derived part's base not probed; no tool description changed; Sonnet, 192k tokens for both, 29 min, 55 calls; 33f7150)
- [x] S138: committed (with S137, in its commit: doc_activate {allowEdit} on a document opened readOnly warns that it does not apply, with S98's way back; doc_open {readOnly} of a document already open says in each case that it was not applied and whose it is)
- [x] S230: committed (a vba_run whose document closed during the run returns its lines and result with docClosed, what closed and that the session has no target; a file the run closed and reopened keeps its handle and access; doc_close closes a document a call of the server's loaded and SOLIDWORKS left open, a derived part's source or a subassembly given a window, unless the user has it in a window or changed it, a dirty one with a copy kept, and names what stays open; gaps: forgotten at a server restart, a close by hand while a run waits counts as the run's; a close of the user's own documents left to the owner; doc_close's description changed, docs/tools.md updated; default model, 340k tokens, 27.5 min, 63 calls; 62800a7)
- [x] S214: committed (after a run the document is read back: a rollback bar left in the tree is named, by model_review too, and a document that gives no units or equation manager is named broken, a close without saving and a reopen before the restart; sw_status has macroEngine, a macro suspended in the engine told to every server, no macro run for it; the plan's premise on enum names was false, a macro reads swconst's and swcommands' right, so only names the macro finds empty are warned of, with the number; a failed or refused run says what it had added; five of the seven live tests not run on the old code; S309 filed; no tool description changed; default model, 303k tokens, 36.5 min, 83 calls; 4918c4c)
- [x] S309: committed (a task dialog's buttons all have the control id 0, so Cancel and Don't Save sent by id acted as Save all; such a button, or one that shares its id, is clicked through its own window, the others as before; an answer that can't be told is refused with the buttons named, confirm goes by the caption really pressed, No needs it too where the text can't be read, next names the dialog that follows; a rule's refused answer ends the call with DIALOG_BLOCKING; gap: Yes never asks for confirm; two of the four live tests not run on the old code, the AP242 question left to the group's run; dialog_respond's descriptions changed, docs/tools.md updated; default model, 216k tokens and 16.5 min to its first report, 49 calls; ca9458b)
- [x] S227, S242 and S216: committed (a refused batch of a part is put back, tried row by row for at most 20 s and put back again: the rows that hold, their order and those refused alone named; sqrt, a decimal with deg and rad get the form SOLIDWORKS takes, never S92's hint; a row above that reads the variable is named, though its refusal was not reproduced; the bare-number warning once a call and only for what stands for a length, a whole number alone on a new global no longer; a rollback checks faces and centre of mass too; S92's hint held by unit test only; equation_set's description changed, docs/tools.md updated; default model, 307k tokens, 29 min, 61 calls; 988f0c8)
- [x] S185 (a) and (c): committed (S310: sketch_info and feature_info list a feature's external references with their status, model_review warns of a lost one by the feature that holds it, also where SOLIDWORKS reads no error, feature_delete names dry and real the features of other parts that refer to what goes; asm_part_new had the status names wrong, fixed; 60 components: 3 to 8 ms with none, 300 ms for a dry run with five, was 85; gaps: a face or edge is only named so, a non-English UI names no component, a closed assembly not looked at; a lead for (b) written into S185, UpdateExternalFileReferences locks and unlocks; three descriptions changed, docs/tools.md updated; default model, 323k tokens, 42.5 min, 82 calls; da76b8f)
- [x] S256: probed (not reproduced: 271 batches of three dimensions in 22 arrangements, none past 2.4 s, and 41 on the finding's commit, one there stopped at 18 s with SOLIDWORKS busy, not idle; parked until met again, decided by the run; S311 filed, values with no solution, the next plan's; no code changed; default model, 235k tokens, 24.5 min, 47 calls; 3587538)
- [x] S241: committed (doc_open and body_save matched the documents after them with those before pair by pair, two paths a pair; they match through OpenIndex now, and the components of the server's assemblies are read once a step for all documents tracked in it: with 64 documents loaded a small doc_open 4615 to 141 path reads, 1.6 to 1.9 s to 1.1 to 1.35 s, body_save 5085 to 279, doc_close unchanged at 0.8 s; whose a document is stays decided as before; S230's and S211's helpers read in the code, not counted; no tool description changed; default model, 295k tokens, 35 min, 56 calls; b9071a3)
- [x] S298: committed ((a) true and wider: SaveVirtualComponent wrote every component inside marked unsaved, the user's too, and an import's part over another file at its path; the subassembly is saved by its document's SaveAs3, its own file only, what stays unsaved named in checks, an import's part with no file yet written and named in a warning, refused before the move where another file stands at its path; (b) moved gives the names usable from the top; gap: with an unsaved part inside the new subassembly is marked unsaved right after its save; a part opened read-only not tried; no tool description changed; default model, 242k tokens, 21 min, 47 calls; 2f41910)
- [x] S299: committed with S300 and S301 in one commit (they share files; of faces equally near a plane the parallel one is named, with its normal distance, the distance unchanged; the same preference on a component's path, where no test fails without it; Sonnet, one subagent for the three, 198k tokens, 14.5 min, 53 calls; 542abe3)
- [x] S300: committed with S299 (inWarning counts the mates whose error is marked a warning, beside inError, which keeps its meaning; a whole component of a lock mate gives no pickMm; no tool description changed)
- [x] S301: committed with S299 (the user is asked to rebuild only a foreign assembly, in asm_component_list and in asm_interference's warning too; unit test)
- [x] Group 9: full live tests and release (build: `20261223-223934`, tag build-20261223-223934 at 54d5a60, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, read back against `claude.json.bak-before-20261223-223934`), `CATALOG: 165 tools, tools/list 247.7 KB`, `CATALOG: ok`, release page with no files and "Scenario test: not run yet"; the 26 items of the group in Waiting name the build; published from a detached worktree, as `findings.md` holds other sessions' entries; release subagent Sonnet, 94k tokens, 2 min, 15 calls): live tests on 542abe3 started 2026-12-23 07:39 by `run-1127\group9-launch.ps1` through `Win32_Process.Create`, pid 15600, 2.7 GB free once SOLIDWORKS was started again, the 25 classes of group 8's list with the ones group 9 changed first, output `group9.out.txt` with an `EXIT` line, build `group9.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP9-1127 START`; watched by the plugin's `watch.py`; **stopped 09:29 on the owner's word** (they had to go), 6 of 25 classes done on 542abe3: Assembly 157/159 (`An_assembly_adopted_...` and `A_step_assembly_s_parts_...`, S158's, both to be run again alone), AssemblyStructure 8/8 as counted (its run says 9/9), TopDown 15/15, FeatureManagement 49/49, Properties 33/34 (the custom-material test, failed in group 8 too), SketchEdit 111/111; to go on: `run-1127\group9b-launch.ps1` started the same way (started 2026-12-23 21:13 on 928237b, no `src` or `tests` change since 542abe3, after a restart of the machine, pid 2784, 2.9 GB free, limit 180 min, watched), the 19 classes left from BodySheetMetal, output `group9b.out.txt`, `GROUP9B-1127` in the summary; then the reruns alone (those two, Export's AP242 test if it hangs, M0's 36-document test with `-MaxSwGB 14`), then the release; **Live tests done on 928237b** (`src` and `tests` as 542abe3), `EXIT 0` 2026-12-23 22:31, 1 h 18 min for the 19: BodySheetMetal 68/68, Configuration 17/17, Reference 58/58, M0 all but two (a guard stop, then one by one), Export 26/26 (the AP242 import did not hang), PartFeature 62/62, AdvancedFeature 30/30, Modelling 13/13, Hardware 3/3, SurfaceShape 8/8, Weldment 18/18, FaceEdit 6/6, Molding 4/4, Drawing 72/72, Recognition 1/1, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3, Template skipped; reruns alone (`group9b-rerun.ps1`): the adoption flake passed; M0's free-memory test, which had not reached the SOLIDWORKS just started, passed; `A_step_assembly_s_parts_...` failed again on Double2 alone (S158: SOLIDWORKS' own, on a fresh start), then passed on the second run in one SOLIDWORKS; M0's 36-document test stopped twice by the guard for free memory (251 to 334 MB left, SOLIDWORKS at 6.5 GB, 3.5 GB free before), so not run whole in this group: the same test with 16 documents, in a detached worktree, passed 1/1
- [x] Group 9: scenario test, on build `20261223-223934` (session id: bf764c10-d302-4c26-ab12-d38e639be4ec; launcher `check9.ps1` in `run-1127` (`-Resume` to resume), output `check9.out.txt`, pid in `check9.pid`; 2.9 GB free, SOLIDWORKS pid 5164 started from its exe, check started 2026-12-23 22:42, pid 15424, `EXIT 0` 22:59, 280 calls, 11 errors; S92's state met in it, so S227, S242 and S216 untested: SOLIDWORKS restarted (no document open), pid 7376, and the same session resumed 23:00 by `check9b.ps1` for those, S215 and S304 with equations, S302's error case and what sets S92 off, pid 5820, output `check9b.out.txt`, `EXIT 0` 23:04; 369 calls in all, 14 errors, entry 035c724; 22 held, closed; S303 in part, S230, S214 and S309 not reached, in Waiting; S92's trigger not found; S312 to S315 new, into group 10; release page updated; sort subagent default model), its entry committed and sorted
- Added 2026-12-23 by the sort of group 9's check: of the 26 items on build `20261223-223934`, 22 held and are closed (S297, S180, S302, S215, S304, S305, S306, S187, S307, S211, S250, S137, S138, S227, S242, S216, S310, S241, S298 to S301); S303 held in part and stays in Waiting (a flat pattern that does not build was not made); S230 and S214 (`vba_run` off in the test's project) and S309 (its question did not come up) were not reached and stay in Waiting, each proof moved to the first session that meets its case; so group 9 is done. Four new items go into group 10, before S264 (decided by the run, not the owner): S312 (`feature_rollback` to the end says nothing of a feature that fails, reported `ok`) as its first step, because a result reported `ok` while wrong comes first; S313 (a drawing's view load reads `foreign`), S306's kind; S314 (`sketch_finish` of a profile left open, its hint and a wrong "doc_undo"); S315 (four small wordings, one maybe a wrong edge id). S92, S5 and S158 get a line. The next step is S312
- [x] S312: committed (featureErrors lists the active features with a fault after every move of the bar, a new one warned of by name, one that read the same before told as that; no forced rebuild after the move; gap: a cause suppressed with the bar back leaves the feature failing until doc_rebuild force, not said; no tool description changed; default model, 164k tokens, 11 min, 33 calls; e1f0720)
- [x] S313: committed (drw_views_standard, the only drawing tool that loads a model, records what its first view loads; a part or assembly an owned drawing shows is owned when the server wrote its file and it is unchanged since, any other stays foreign with loadedBy; what a drawing's write leaves unsaved in such a model is the server's; the user's side tested; S316 filed, the flat-pattern view of a part not open, into this group with S65 (m); no tool description changed; default model, 255k tokens, 28.5 min, 56 calls; 7809a3b)
- [x] S314: committed (the refusal names the feature, the open contour, its loose ends with points and the two ways out; SOLIDWORKS' Repair Sketch window is closed by the call; how the sketch was opened is kept until it has closed, so the discard and volumeDeltaMm3 after a refusal are right; 17 cases probed; gap: the tools that close the open sketch themselves still say only "did not close"; no tool description changed; default model, 234k tokens, 15 min, 46 calls; f020f8f)
- [x] S315: committed ((d) was a wrong id, one persistent reference for all four edges of another component, which resolves to nothing: such an edge gets no id now, the part's own keep theirs; (a) the hint follows the contour, (b) the saved name without the type, (c) equal references once with a count, an unsaved assembly by its title; gap: sketch_info, feature_info and model_review still give an unsaved assembly as empty; no tool description changed; Sonnet, 206k tokens, 11.5 min, 57 calls; 7e9ad02)
- [x] S264: committed (the over-defining refusal and sketch_info's new underDefined, at most 20, name the under-defined segments, then the points on none of those; the refusal names model geometry by sketch_info's own function and ids; a part of S226 (a) done with it, noted there; no tool description changed; default model, 159k tokens, 7.7 min, 25 calls; 2adab6e)
- [x] S212: committed (a file missing on disk before the copy, at any level, is named in missingReferences and a warning and no longer refuses the pack; one that is there and left out is refused as before; the dependencies are searched for as Pack and Go does, so a suppressed part of a moved project is found; the entry's own call, with no prefix, still ends in S176, so S176 and S317 come next; doc_pack's description changed, docs/tools.md updated; default model, 176k tokens, 12.5 min, 30 calls; c6bc2ba)
- [x] S176 and S317: committed (the check after the copy reads each copy's own file beside SOLIDWORKS' answer, which names an open original of the same name; the true refusal of 2026-12-20 was a pack into the Windows temp folder, where Pack and Go repoints nothing: refused now before a file is written; the hint of a true failure says the copies are not usable; virtual components are no files of the pack; copied parts built on another file checked too; gap: a file of before 2015 under the same names; no tool description changed; default model, 219k tokens, 19 min, 39 calls; e85a3c8)
- [x] S218: committed (reproduced: SOLIDWORKS adds nothing when the part has a reference made in the context of an assembly named as the new, unsaved assembly's title; the part goes in under a temporary title, put back after, a verified line says so; gap: a part refused for another reason is tried twice; S318 filed, an assembly titled as the part itself, the next plan's; no tool description changed; default model, 207k tokens, 13 min, 47 calls; 79e1892)
- [x] S225: committed (a feature that must add material and leaves fewer solid bodies warns which bodies it joined, by their names before it, and which is there now, in the result every feature tool shares; the chain through a face did not reproduce in ten layouts, so the test's tube reaches both bodies; no tool description changed; Sonnet, 128k tokens, 8 min, 32 calls; 406f4bd)
- [x] S226: committed (sketch_info gives freePoints, each point on no segment with what holds it, defined or not, and an arc's midMm, in a 3D sketch too; sketch_delete warns of a point it leaves, with the call that removes it, and names the dimensions that went; the shapes' own points told apart by type or relation; S319 filed, a 3D arc of 270 degrees drawn as 90, into this group, next; sketch_info's description changed, shorter, docs/tools.md updated; default model, 248k tokens, 24 min, 58 calls; 2178530)
- [x] S319: committed ((a) real and reported ok: in a 3D sketch every centre-form arc over 180 degrees came out as 360 less its sweep, as CreateArc turns about start x end there; drawn as asked now, and each centre-form arc's sweep checked by its mid point and given, the wrong way round refused; (b) underDefined leaves out every point a shape brings; S225's new test fails 2 of 3 runs on the order of its names, to be fixed with S217; no tool description changed; default model, 215k tokens, 22 min, 43 calls; 9ae5e53)
- [x] S217: committed (where the area or a position is off, the linear and circular patterns and the feature mirror look for each of the seed's own faces on the body at every copy; all whole: a check says they coincide with geometry already there, else both warnings as before; faces rather than the plan's volume per instance, as the item's own right mirror would not match by volume; a copy flush against a wall still warns; S225's names in tree order now, its test 4/4; no tool description changed; default model, 236k tokens, 21 min, 32 calls; 66312b8)
- [x] S221: committed (reproduced at the finding's 1:1.169642 with a 120 x 90 x 60 block; at an explicit scale the grid stays where it lies free, else front, top and right move together, aligned, and the iso view goes to the nearest free place; a view with none is named with the scale and the spot that has room; with no scale the layout is as before; no tool description changed; default model, 210k tokens, 14 min, 32 calls; 0798b4f)
- [x] S213: committed with S261 in one commit (a flexible subassembly's child is refused with a mate in the parent as the way, checked live to move it; a rigid one's child as before; Sonnet, one subagent for the two, 106k tokens, 5.5 min, 27 calls; a835042)
- [x] S261: committed with S213 (beside a part's mass model_info says that no material is set and the density assumed, or names the bodies without one; a material named and not applied reads as none, as in model_mass; no tool description changed)
- [x] S157: committed (part_derive insert lists the bodies it added in newBodies, at most 20; a feature SOLIDWORKS names -1 or -2 is renamed Body-Delete<n> or Body-Move/Copy<n> in the verifier every feature tool goes through, before the bodies' names are read, mold_split's copy too, a caller's name still wins; absorbed folders not warned, still in removed; no tool description changed; Sonnet, 175k tokens, 10.5 min, 35 calls; a9223bd)
- [x] S65 (m): committed with S316 in one commit (S320: the refusal of a view on another sheet names drw_sheet_setup {sheet}, checked live to make it current; the only such hint; no tool description changed; Sonnet, one subagent for the two, 114k tokens, 4 min, 19 calls; d0fe6b9)
- [x] S316: committed with S65 (m) (the refusal of a flat-pattern view of a part that is not open says so and names doc_open; nothing is opened by the tool)
- [x] S129: probed (SOLIDWORKS puts the arrow on the line through the parent view's centre, square to the edge, whatever the pick or the view's place, and no call moves it; so built: the result gives its place and its distance from the edge, and the overlap checks and free spots count view arrows, so one on another view is warned of; no tool description changed; default model, 221k tokens, 15.5 min, 44 calls; af1e16e)
- [x] S149 (a): committed (S321: feature_rename takes renames, a list of {name, to}, at most 100, checked whole before the first change, all or none, names may swap through temporary ones; a row per rename in the result; paid for by trimming seven other descriptions, only feature_rollback's 'with every feature's rolled-back state' dropped; gap: the put-back when SOLIDWORKS refuses a name has no live test; docs/tools.md updated; Sonnet, 132k tokens, 7 min, 23 calls; 577ec8c)
- [x] S151, S151 (d) and (e), S65 (v), S177 (c): committed (S65 (v) as S323, S177 whole; a clause each on sketch_convert, part_derive, ref_plane, feature_delete, face_list, weldment_member, sheetmetal_edge_flange, and the cost of face_list, edge_list and vertex_list without a component on a large assembly; paid for by 'default: the target.' on 34 doc texts; catalog 247.0 KB; left: the reference face in the flange's result; docs/tools.md updated; Sonnet, one subagent with S65 (r), 181k tokens, 5.5 min, 36 calls; 0633059)
- [x] S65 (o): probed (SOLIDWORKS takes 0 on both mates; so built, S324: asm_mate_add takes distanceMm 0, made at 0.1 mm, its side read, then set to 0, as made at 0 SOLIDWORKS drops the flip; dimension_set takes 0 on a distance or angle mate's dimension; a mate of points or edges at 0 is warned of; gaps: config_table still refuses 0 for a mate, equation_set gives no such warning, a mate that can only be made at 0 has no live test; docs/tools.md updated; default model, 275k tokens, 27 min, 57 calls; 7957bcc)
- [x] S65 (r): committed with S151 (S322: part_derive's description gives the route in place: insert, feature_mirror {bodies}, body_delete)
- [x] Group 10: full live tests and release (build: `20261224-080454`, tag build-20261224-080454 at e223b96, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, backup `claude.json.bak-before-20261224-080454`), `CATALOG: ok`, 165 tools, release page with no files and "Scenario test: not run yet"; the 26 items of the group in Waiting name the build; release subagent Sonnet, 79k tokens, 1.7 min, 13 calls; published from the detached worktree `.claude/worktrees/run-1127-m0`, clean, kept from group 9's release): live tests on 7957bcc started 2026-12-24 04.22 by `run-1127\group10-launch.ps1` through `Win32_Process.Create`, pid 14924, 1.8 GB free with SOLIDWORKS still up, 25 classes, the ones this group changed first, output `group10.out.txt` with an `EXIT` line, build `group10.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP10-1127 START`; limit 360 min; watched by the plugin's `watch.py`; **Live tests done**, `EXIT 0` 07:59, 3 h 37 min: Assembly 166/168 (one by one after a guard stop at 4.7 GB), AssemblyStructure 8/8, TopDown 19/19, FeatureManagement 53/53, Properties 34/35 (the machine's custom material library, as before), SketchEdit 122/122, BodySheetMetal 69/69, PartFeature 66/66 (after a guard stop), Drawing 84/84, Export 24/24, Configuration 15/15, Reference 58/58, M0 47 and the 36-document test stopped for memory, AdvancedFeature 30/30, Modelling 13/13, Hardware 3/3, SurfaceShape 8/8, Weldment 18/18, FaceEdit 6/6, Molding 4/4, Recognition 1/1, Visuals 3/3, Simulation 17/17, SimulationExtras 3/3, Template skipped; run again: the adoption flake passed; `A_step_assembly_s_parts_...` failed on Double2 alone on each fresh start and passed on the second run in one SOLIDWORKS (S158); the 36-document test with 16 documents, in the detached worktree, 1/1
- [x] Group 10: scenario test, on build `20261224-080454` (session id: 76c0e90a-8876-41d9-a8df-7e8209ca8c43; launcher `check10.ps1` in `run-1127` (`-Resume` to resume), output `check10.out.txt`; 3.3 GB free, SOLIDWORKS pid 15092 started from its exe, check started 2026-12-24 08.06, pid 11372, `EXIT 0` 08:15, 303 calls, 18 errors (14 of them refusals under test), entry 9858321; 24 held, closed; S317 in part, in Waiting; S323 not held, into group 11; new S325 to S328 into group 11; release page updated; sort subagent default model), its entry committed and sorted
- Added 2026-12-24 by the sort of group 10's check: of the 26 items on build `20261224-080454`, 24 held and are closed (S312 to S315, S264, S212, S176, S218, S225, S226, S319, S217, S221, S213, S261, S157, S320, S316, S129, S321, S324, S151, S322, S177); S317 held in part and stays in Waiting (a virtual part was not made), its proof moved to the first session that packs an assembly with one; S323 did not hold (a new line in a member's path sketch refilled no lost segment, three tries) and is back in Open; so group 10 is done. Five steps go into group 11, before S182 (decided by the run, not the owner): S325 (`asm_structure` form says nothing of the mates it breaks, reported `ok`) first, because a result reported `ok` while wrong comes first; S323 again; S326 (a pattern's check lines beside a right overlap warning); S327 (a mate's side told along a normal opposite to the plane's); S328 (four small faults). S92 gets a line. The next step is S325
- Handed over 2026-12-24 after group 10's sort (the owner's rule: a new session per group). In the `run-1127` folder for group 11: `step-brief-g11.md`, the brief every step's subagent reads first; `tick.py`, `step.sh` and `newitem.py`, the commit cycle; `group10.ps1` with `group10-launch.ps1`, `register10.py`, `mark10.py`, `notes-20261224-080454.md` and `check10.ps1`, the models for its live tests, release and check. `findings.md` holds five entries of other sessions (2026-12-21 to 12-23), uncommitted, for the owner's word: every commit stages around them (`git-workflow`'s `hunks.py`), and the release is published from the detached worktree. For the report: S151's leftover, the reference face in the edge flange's result, and S324's gaps (`config_table` refuses 0 for a mate, `equation_set` gives no warning for points and edges) are in no open item yet.
- [x] S325: committed (featureErrors lists the mates in error after a form or a dissolve; warnings tell those the move broke, those so before it and those gone, matched by what they are, as SOLIDWORKS makes them anew; asm_component_set {flexible:true} named as the way out, confirmed live; dissolve broke none but deleted the mates to the subassembly's own planes unsaid, named now; doc_open left as it is; gap: only mates are read, not the assembly's own features; no tool description changed; default model, 254k tokens, 18.5 min, 38 calls; e02ce7e)
- [x] S323 again: committed (18 cases: a member holds its path by the segments' ids and a new line refills the slot only with the lost id, which sketch_add's never gets in the same session, and after a reopen only where the lost line was the last drawn; weldment_member's description now says to delete the member and make it again, checked live, docs/tools.md updated; default model, 166k tokens, 10 min, 34 calls; ae120ff)
- [x] S326: committed (a place with a face missing is looked at on the body, against copies of the bodies from before the pattern: empty only where it changed nothing, so the volume per instance is a mean over the places that changed material, or not given where that can't be read; the same in dimension_set, worse there, and the circular pattern, and a fill whose holes overlap gives their volume together; gap: dimension_set knows no state before the pattern and errs to silence; three of the four new live tests not run on the old code, the probe showed their cases; S329 filed, into this group after S328; no tool description changed; default model, 227k tokens, 22 min, 44 calls; 674a286)
- [x] S327: committed (the normal was worked out from the plane's displayed corners, which turn about its opposite in all 22 planes read; its frame gives the sense now, mended where it is read, so an angle mate's side, the direction and mirror plane asm_pattern names and a symmetric mate's first alignment are right too; flip and the components' places unchanged; an angle mate of a plane and a face reads 180° less the old figure; one test changed, as a symmetric mate needs no second try now; gap: a plane-to-face angle and asm_pattern's directionRef on a plane have no live test; no tool description changed; default model, 203k tokens, 13.5 min, 38 calls; 94f5b7a)
- [x] S328: committed ((a) a refused doc_pack removes the folders it made, one that was there stays; (b) model_mass says no material is set by model_info's own check, for a body too; (c) an open chain counts as open, and closed ones beside it as closed, in every contours result, 'open' or 'mixed' for 'invalid', while the features go by the old count for a profile; (d) the real delete removes the ten folders, so the dry run lists them under removed; one test of S64 (f) changed with (c); S330 filed, met before the fix too, into this group after S329; no tool description changed; Sonnet, 197k tokens, 21 min, 47 calls; 8c29ee2)
- [x] S329: committed (a linear pattern whose copies leave no face of their own was refused before its sense was looked at, and a grid toward -x ran the wrong way reported ok, -500 of -9500: each sense's copies are laid on the body now by S326's test and the one that covers what changed is the one that ran; where both fit, the flag decides along a model axis, and along a reference the other way is tried; gaps: over 2000 faces it goes by faces alone, two seeds that fit both ways along a reference stay refused, a 10 x 6 grid toward -x -z takes 22 s; the wall case not run on the old code; S331 filed, into this group after S330; no tool description changed; default model, 219k tokens, 29.5 min, 46 calls; d6432c6)
- [x] S330: committed (IMassProperty2.SelectedItems left the body selected, and with a body selected SetMaterialPropertyName2 gives the material to that body, so the refused call had changed the model; model_mass {body} leaves nothing selected now, and every write of a part's material, and the mass it is checked by, suspends the selection and gives it back; model_mass {body} answers USER_BUSY in a command, as model_measure does; S332 filed, other reads of a document's mass count only a selected body, ok while wrong, into this group after S331; no tool description changed; default model, 191k tokens, 18.5 min, 51 calls; ad5e635)
- [x] S331: committed (every place of a linear or circular pattern, up to 2500, is looked at for what formed nothing, dimension_set's too, not the sample that tells the sense; past the point limits the line gives no volume per instance and says how many were looked at, unit-tested only; a 20 x 10 grid of holes 4.5 s as before, of overlapping cuts 4.4 to 2.3 s; gap: over 600 new faces nothing is looked at and the volume is still given per instance, beside 'instance positions not checked'; no tool description changed; Sonnet, 170k tokens, 18 min, 37 calls; d9c0e8e)
- [x] S332: committed (CreateMassProperty2 counts only a selected body, and in an assembly only a selected component, model_mass 0.008 kg for 0.016 there, ok with no warning; one helper, SwExt.MassProps, suspends the selection for every read of a document's mass: model_info, model_mass, material_set, the configuration tables, model_compare, model_cost, the BOM, dimension_set, hardware_part, the simulation's gravity and part_derive; the readers beside model_info, model_mass, material_set and the tables not tested live with something selected; no tool description changed; Sonnet, 138k tokens, 10.5 min, 32 calls; 395b1b3)
- [x] S182: probed and built (swMoveLocation_e is before 2, after 3, and the call then works; refused when the feature or its sketch has a feature it would pass as a parent, the likely cause of the finding's False, not proven; its answer proves nothing, so the new tool feature_reorder {feature, before|after} reads the tree back, moves a breaking or misplaced move back and names the parent or child in the way; only a body mirror takes a cut moved before it; parts only, refused with the rollback bar not at the end; doc_undo's description names a reorder; 166 tools, 247.9 KB, docs/tools.md, README, CHANGELOG, DESIGN and the skill updated; default model, 235k tokens, 17.5 min, 53 calls; 799b627)
- [x] S65 (s): probed and built (S333: config_table makes no design table, so S252's SetEquationAndConfigurationOption per configuration is the direct route; the column is the global's bare name, the design table's header an alias; each value and the dimensions it drives checked per configuration and read back without activating, by GetConfigurationParams; a global set by an expression, an expression in a cell and a wrong unit refused with the way; gaps: a document not in mm and a global linked to an equations file not tested live; config_table's description changed, paid for by its own text, docs/tools.md, CHANGELOG and the skill updated; default model, 237k tokens, 13.5 min, 46 calls; e0a6e2b)
- [x] S185 (b): probed and built (S334: the lock calls return nothing, which a macro reads as False, and do nothing on an assembly's document, so the finding's lock may have held, not proven; asm_component_set {lockExternalRefs} locks or unlocks through the part's own document, saved or virtual, in all its configurations, each reference's status read back; locked, the shape stays through a forced rebuild, unlocked it follows again; refused with a reason: no or only broken references, a subassembly, a part not owned; gap: a locked part made on a face still moves with it by its in-place mate, not said; asm_component_set's description changed, paid for by its own text, docs/tools.md, DESIGN and CHANGELOG updated; default model, 265k tokens, 19 min, 51 calls; ee1e7f2)
- [x] S186 (c): committed (S186 whole: asm_component_set {saveAs} saves a virtual part by SaveVirtualComponent and a virtual subassembly by S298's SaveAs3, every instance with it and named, places and mates read back; the only change of its call, a file at the path refused; gaps: a failure after the save, a lightweight component and an open sketch not tested, mates in a subassembly's own document not compared; asm_component_set's description changed, asm_insert, asm_component_move, asm_component_list and asm_structure trimmed to pay, docs/tools.md, DESIGN and CHANGELOG updated; Sonnet, 182k tokens, 11.5 min, 44 calls; c0929aa)
- [x] S192 (a) and (d): committed (S335: appearance_set {clear:true} removes what is set over the material's appearance on a part, a body, a face or an assembly's component, in every display state, and puts the material's own back from its library file, judged by what the part shows; material_set does so when it is gone or in the old material's color, or says unchanged, and warns of colors set over it, which stay; gaps: the active configuration only, the others named, a material without an appearance file and a component with colored faces not tested; S336 filed, a STEP export spoils the process, the next step; appearance_set's and material_set's descriptions changed, docs/tools.md, DESIGN and CHANGELOG updated; default model, 39.5 min, 102 calls; ae636ef)
- [x] S336: committed (cured: only a STEP export of those tried brings the state on, the process's C locale at the decimal comma; model_export and model_export_all read it by an appearance file and put it back by loading and unloading the Toolbox Library add-in, 0.5 s, or the Toolbox configuration one, and say so, or warn; the refusal's hint names a model_export to .step as a way out; it is also what S5 and S297 met; gaps: IGES import, AP242 and a system with a decimal point not tried, the failed cure held by unit tests only; S337 filed, the next step; no tool description changed, DESIGN and API notes updated; default model, 276k tokens, 28.8 min, 69 calls; 7b51936)
- [x] S337: committed (one cure a call where the tool's own reading shows the state, then the work once more: equation_set, equation_list, config_table with a global, material_set, and before an older STEP import; a warning or a check says so; not cured, today's refusal stays; S5 may close after the check, its assembly STEP comes in solid; S92 (c) stays Open for causes other than an export; gaps: config_table's $MATERIAL and a material whose density is not checked have no sign, a body's own material and an assembly's equations not tried in the state; S338 and S339 filed, the next step; no tool description changed, DESIGN and API notes updated; default model, 328k tokens, 37.7 min, 94 calls; b10463f)
- [x] S338 and S339: committed (S338: before an IGES, a 3MF or a text STL model_export reads the state and puts it back, 3MF taken in as it was written with commas too, AMF and PLY are no format of the tool; not cured, the file stays with a warning; S339: with one configuration 'this' is written as for all by equation_set, its rollback and config_table's global; gaps: sheetmetal_export_flat's DXF not read in the state, model_export_all covered by the shared code only; no tool description changed, API notes updated; Sonnet, 189k tokens, 21.8 min, 49 calls; 29fec58)
- [x] S192 (e) and (f): committed (S340: new tool appearance_list, the 167th, a row per look with what it is on, a part's or an assembly's; appearance_set takes a library appearance by name or path, several targets, an assembly's components, sets the save flag, and a color alone keeps the finish on a body or face too; S192 stays Open for (g); gaps: clear takes one target, a component's body or face can't be targeted from the assembly, a component in a subassembly, a lightweight one, a .p2m by full path and a display state per configuration not tested; appearance_set's description changed, 249.5 KB, docs/tools.md, README, DESIGN, SKILL and CHANGELOG updated; default model, 286k tokens, 24.6 min, 74 calls; 89f19a1)
- [x] S65 (u): committed (S341: material_set {bodies} by S330's way, the part's call with the body selected, read back per body, name "" gives the part's back, the cut list's MATERIAL follows; IBody2 has no such call and its SetMaterialProperty applies nothing; S342, met on the way and mended for all callers: a selection list resumed with none suspended brought an old one back and could crash SOLIDWORKS, in released builds too; S65 stays Open; gaps: a hidden body by id only, the BOM, model_cost and config_table's $MATERIAL know the part's material only; material_set's description changed, 250.2 KB, docs/tools.md, DESIGN, SKILL and CHANGELOG updated; default model, 334k tokens, 38.7 min, 80 calls; b6efbe3)
- [x] Group 11: full live tests and release (build: `20261224-200437`, tag build-20261224-200437 at ea411f4, pushed, registered in the three projects (only `command` changed, clove sorter's env kept, backup `claude.json.bak-before-20261224-200437`), `CATALOG: ok`, 167 tools, release page with no files and "Scenario test: not run yet"; the 21 items of the group in Waiting name the build; done by the main session, every script of it being ready; published from the detached worktree `.claude/worktrees/run-1127-m0`, clean): live tests on b6efbe3 started 2026-12-24 15.31 by `run-1127\group11-launch.ps1` through `Win32_Process.Create`, pid 8908, 1.8 GB free with SOLIDWORKS still up, 25 classes, the ones this group changed first, output `group11.out.txt` with an `EXIT` line, build `group11.build.txt`, per class in `livetest\logs\summary.txt` after `GROUP11-1127 START`; limit 420 min; watched by the plugin's `watch.py`; **Live tests done**, `EXIT 0` 19:52, 4 h 21 min: Properties 44/45 (the machine's custom material library, as before), Visuals 10/10, AssemblyStructure 14/14, Assembly 169/171 (one by one after a guard stop), FeatureManagement 58/58, PartFeature 74/74, Configuration 19/19, Weldment 20/20, TopDown 23/23, Reference 58/58, SketchEdit 123/123, BodySheetMetal 69/69, Drawing 84/84, M0 47 and the 36-document test stopped for memory, AdvancedFeature 30/30, Modelling 14/14, Hardware 3/3, SurfaceShape 8/8, FaceEdit 6/6, Molding 4/4, Recognition 1/1, Simulation 17/17, SimulationExtras 3/3, Template skipped; Export stopped at 3 of 36 by the AP242 import's hang (S296); run again (`group11-rerun.ps1`): Export 35/35, the AP242 import alone 1/1, `Opening_saving_and_closing_...` alone 1/1, `A_step_assembly_s_parts_...` failed on Double2 alone on each fresh start and passed on the second run in one SOLIDWORKS (S158), the 36-document test with 16 documents, in the detached worktree, 1/1
- [ ] Group 11: scenario test, on build `20261224-200437` (session id: 468bb02c-b478-46e1-95dd-5e142cbf785b; launcher `check11.ps1` in `run-1127` (`-Resume` to resume), output `check11.out.txt`; started 2026-12-24), its entry committed and sorted
- [ ] The report

## Open

### S4 - `drw_dimension_add` keeps wrong values: a supplement reported as a match, an angle for `vertical` - OPEN 2026-11-09, parked: waits on upstream

Upstream: issue #5.

**Upstream: issue #5, open.**

### S5 - `doc_open` STEP imports surfaces with 3D Interconnect forced off, reported `ok` - OPEN 2026-11-09, parked: waits on upstream

Upstream: issue #2. Usage until fixed: import by File > Open and `doc_activate`, or check
`solidBodies` after `doc_open`. Still so in builds `…-204719`, `…-215810` and `…-230924`:
a STEP round trip gave 16 surface bodies and no solid. Again in `…-235702`,
`…-010708`, `…-014952`, `…-024431`, `…-034022`, `…-064352`, `…-091645`, `…-115800`,
`…-134233`, `…-144220`, `20261111-140208` and `20261112-091908` (export `solids: 1`,
import 16 surface bodies). The usage line misses one case: a STEP that comes in as an
assembly reads `solidBodies: 0` on a good solid (S61 b); read `model_mass` there until the
build with S61 (b), which counts them through the components.
Again in `20261114-024455` (findings 2026-11-14, point 5): a STEP that `model_export`
wrote from an assembly of three 20 mm cubes and a turned cylinder brought the cubes in as
solids where they were and the cylinder as 3 surface bodies (S52); `model_export` of that
assembly had reported `solids: 2`, two distinct parts of four components.
Again in `20261116-050908` (findings 2026-11-16, point 5): the shelled tray's STEP, 16
surface bodies.
Met again 2026-11-16 (findings 2026-11-16, build `20261116-080311`, point 10): the
shelled tray's STEP, 16 surface bodies, as before.
Met again 2026-11-16 (findings 2026-11-16, build `20261116-124830`, point 9): the
shelled tray's STEP, 16 surface bodies, as before.
Met again 2026-11-16 (findings 2026-11-16, build `20261116-205845`, point 7): the same, 16
surface bodies.
Met again 2026-11-17 (findings 2026-11-17, build `20261117-012659`, point 8): the same, 16
surface bodies.
Probed 2026-11-16 by the run (S52): the STEP of a 20 mm cube and a shaft r 5 × 30 turned
45° about [1, 1, 0] brings the shaft in at the identity, its turn lost, as 3 surface
bodies: the side exact (942.478 mm²), each cap a plane bounded by two spline curves from
(0, ·, -5) to (6, ·, 5), 89.816 mm² against a Ø10 disc's 78.540.
Met again 2026-11-18 (findings 2026-11-18, the scenario test of build `20261118-060615`,
point 4): the shelled tray's STEP, 16 surface bodies, as before.
Met again 2026-11-21 (findings 2026-11-21, the scenario test of build `20261121-175345`,
point 2): the shelled tray's STEP, 16 surface bodies, as before.
Met again 2026-11-21 (findings 2026-11-21, the scenario test of build `20261121-205309`,
point 7): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-11-22 (findings 2026-11-22, the scenario test of build `20261122-002030`,
point 7): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-11-22 (findings 2026-11-22, the scenario test of build `20261122-030022`,
point 7): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-11-22 (findings 2026-11-22, the scenario test of build `20261122-142805`,
point 11): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-11-22 (findings 2026-11-22, the scenario test of build `20261122-194424`,
point 13): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-11-24 (findings 2026-11-24, the scenario test of build `20261124-174916`,
point 15): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-11-27 (findings 2026-11-27, the scenario test of build `20261127-085502`,
point 11): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-11-29 (findings 2026-11-29, the scenario test of build `20261129-201751`,
point 12): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-11-30 (findings 2026-11-30, the scenario test of build `20261130-090728`,
point 15): a STEP export opened by `doc_open`, 16 surface bodies, as before.
Met again 2026-12-03 (findings 2026-12-03, "a multibody part's one body removed", point 1),
build `20261130-090728`: `doc_open {path:<a STEP>, readOnly:true}` of a vendor part, 12 surface bodies
and no solid, reported with the counts and the warning that `readOnly` applies to SOLIDWORKS
files only; the same STEP by File > Open gave one solid of the expected volume.
Met again 2026-12-17 (findings 2026-12-17, "scenario test of S238", point 11), build
`20261217-164952`: 16 surface bodies, as before.

Lead 2026-12-22 (S294's probe, 2023 SP3), a likely cause, not proven: this system's decimal comma. A STEP whose file held
the right numbers (6.999999999999999, directions of 0.64) came in with its placements cut to whole numbers (6) and its
turns lost. Next: the same `doc_open` with the process or the system set to a decimal point, solids and turns read.
Added 2026-12-22 (findings 2026-12-22, "scenario test of group 8", point 17), build `20261222-182557`: the same cut met in
a part's own geometry, a radius 2.75 in the file read as 2, the bodies all solids: S297, first in group 9 of the run of
2026-11-27; this item's surfaces are read again with its probe.
Read again 2026-12-22 with S297's probe and fix: a part's STEP now comes in as solids. The shelled tray's STEP, 16 surface bodies
till now, gives one solid, 64 faces, 174 346.977 mm³; a test holds the case, `ExportLiveTests.A_step_of_a_shelled_tray_imports_as_one_solid`
(before: "0 solid and 9 surface bodies"). The cause of both items was one: the older translator cuts each number at its decimal point.
Left here: a STEP with an assembly structure, the turned cylinder's case, still 3 surface bodies with its turn lost, now with a warning that says
so. 3D Interconnect brings that cylinder in as a solid, but puts every component at the origin. Possible next, not tried: the parts through 3D
Interconnect and their places set from the file's own transformations. An AP242 STEP is left here too (S296).
Read through the tool 2026-12-23: `asm_insert` of an assembly STEP never gave wrong places as `ok`; it failed every time, with a reason that
was not the cause ("has no bodies: nothing usable came in"), and left the import's documents open and a file beside the STEP. It is now refused
first, naming the lost places and the way round (S305). Seen on the way, 2026-12-22: an IGES of a part, which `doc_open` imports by the older route, was refused by SOLIDWORKS with a modal
"Unable to read IGES file. File was truncated or contains invalid data." (the raw call with the server's options; IGES not looked into).
Added 2026-12-23 (findings 2026-12-23, "scenario test of group 9", point 14), build `20261223-223934`: the older translator does not always cut the decimals. The same assembly
STEP came in as two solids and two surfaces, the volume short by one part, in one SOLIDWORKS process, and right in the next (three solids, the hole
at radius 2.75 and 10.5, 5.25, the volume the sum to 0.001), the warning given both times. The first process was in S92's state, which refuses
every equation; the second was not. A lead, not a cause: both may be one state of the process, not the decimal separator alone. Next, when S92's
state is met: such a STEP opened in it, and again after a restart.
A lead 2026-12-24 (S336): after a STEP export the process reads numbers in text only up to the decimal point, which may be the state of the process meant above.
Tried 2026-12-24 (S336, now under Waiting), with a part's STEP: exact before an export, cut after it, exact again once the state was put back. So the older translator is right in a
process no STEP export has spoiled, or one put right. Next: `doc_open` reads the state before an import by the older translator and puts it back, its warning then only where that failed.
Built 2026-12-24 (S337, now under Waiting): it does; the turned cylinder's assembly STEP comes in as solids, its place and turn right, no warning. The IGES refused above fits an IGES written in the state, whose decimals are commas (S337).

**Upstream: issue #2, open.**

### S7 - `dimension_set` accepts a change that splits the body - OPEN 2026-11-09, parked: waits on upstream

Upstream: issue #4. Usage:
read `bodies` in the result after each `dimension_set`. A model driven by global variables
changes through `equation_set`, whose result has no `bodies`: read `model_mass` after it
until the build with S37 (b), then `model.bodies` in its result.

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

### S92 - SOLIDWORKS' state that refuses every equation (S58 (b)) again: hints that blame the expression, `equation_list` wrong, a restart not told - OPEN 2026-11-18

Sorted out of four entries of 2026-11-17 ("an edit to three parts and their assembly",
points 1 to 3; "a strip and its children deleted", point 1; "a part's hole positions driven
by globals after a restart", point 1; "a turned printed part with two swept internal
threads", point 1), on build `20261117-012659`, which has S58 (b)'s message (Closed). Where
that message fired ("SOLIDWORKS rejected the equation ... though the equation is valid ...
restart") it was right; a restart (a new process) cleared the state each time. Five
sessions met it on one day. What is new:
(a) In that state other refusals blame the expression. `equation_set` of three globals that
already existed failed `VERIFY_FAILED` "SOLIDWORKS kept the previous equation "<var>"= 100mm
and did not take 73.5mm (a value the dimension can't have, such as 0?)", hint "Check the
expression (units, quoted names, existing variables)"; a dimension equation a sketch already
had failed `VERIFY_FAILED: ... the equation evaluates to 0`, rolled back. Not reported `ok`.
(b) **A result reported `ok` while wrong.** `equation_list` in that state, before any write,
read every global set to a number truncated (`= 60.4mm` as 60, 3.4 as 3, 2.5 as 2,
`59.614mm` as 59) and `0` for every row defined from others, with no warning; after a
restart the same model read right.
(c) What brings it on is not known. Met at a session's first write on a new empty part, and
after some 80 calls in a part where a `feature_delete {deleteAbsorbed, deleteEquations}` of
a sweep, a `feature_rollback`, a new sketch inserted and renamed to the deleted one's name
had gone before (equations on that sketch's dimensions refused, a plain `30.47039mm` too,
while `"Above" = 4mm` on an existing variable was taken). One entry names a long session of
many `equation_set` and `feature_delete {deleteEquations}` across parts.
(d) The restart. No tool exits SOLIDWORKS: it was `Stop-Process` from the shell, every
document saved first. `CloseMainWindow` with nothing dirty closed the window and left the
process running, most likely held by the COM references of the `solidworks-mcp` processes
`sw_status.otherServerPids` listed. Once the user said SOLIDWORKS had been restarted when it
had not: its start time, read outside the server, was 44 min before the first refusal. After
a real restart `sw_connect {launch:true}` said "a new one (before: pid …)" (S60 (c), held).
Not restarted in one session (sixteen documents open): the dimension was left a plain value.

Proposed by the sessions: (a) the `VERIFY_FAILED` path tries one plain equation on a scratch
part, or names the restart, before blaming the expression; (b) `equation_list` and
`equation_set` warn when a global set to a number reads back another value, which shows the
state before the first write too; (d) `sw_status` gives SOLIDWORKS' process start time beside
its pid and the refusal names it, so "restarted?" is read, not asked; an exit tool that
refuses with a dirty document open; the hint may say that closing the window can leave the
process alive under another server's references. Local. Not decided.
Met again 2026-11-18 ((b) and (c); findings 2026-11-18: "an edit to a printed plate", point
1; "a part's outline sketch redrawn and driven", point 1; "a shared global variable changed
in two parts", points 1, 3 and 4), build `20261118-060615`, six times in three sessions.
(b): `equation_list` read every global truncated (`60.4mm` as 60, `0.5mm` as 0) and every
derived row 0, reported `ok`, at a session's start before any write (`sw_status.otherServerPids`
listing a second server process), and mid-session, where it was read only after an
`equation_set` was refused (about 6 calls and a restart lost; taken as the sign, the restart
would have come before any write). A restart cleared it each time (`sw_connect
{launch:true}`: "a new one (before: pid ...)", S60 (c) held). Each session asked for (b)'s
warning. (c), a lead: in the third session the state followed, four times, a step that
loaded an assembly holding the part: opened read-only by the server and closed; opened by
the user in SOLIDWORKS' own window; opened editable by the server, a mate dimension set,
`asm_interference` run, closed with `discard`. The next `equation_list` read wrong at once,
the geometry unchanged (`body_list` the same volume). Not proved. Proposed by the session: a
live test, a part with a global of `60.4mm` read, an assembly holding it opened and closed,
read again; and until fixed, a usage line: edit the parts first and open the assembly last.
Decided 2026-11-21 by the owner: (c) a probe first, (a) and (b) taken into the run of 2026-11-21, group 2, (d) taken into the run of 2026-11-21, group 3 (`## Run 2026-11-21`).
Decided 2026-11-21 in the plan, not the owner: (a) names the restart from (b)'s sign, read from the document's own globals, with no plain equation tried on a scratch part, because that would make and close a document in the user's session at every refusal; (d) has no tool that exits SOLIDWORKS, because ending it is the owner's call and the opening question had no room for it.
Probed 2026-11-21 by the run ((c)): **not reproduced.** On build `20261121-205309`, in a
SOLIDWORKS 2023 SP3 process about 10 min old, no other server process, through the
server's own tools: a part (a 100 × 60 × 20 boss) with `"g" = 60.4mm`, `"k" = 2.5mm`,
`"h" = "g" / 2` and `D1@Boss-Extrude1 = "k" * 8`, saved; `equation_list` read 60.4, 2.5,
30.2, 20. Then, the part open throughout, each step followed by `equation_list` on it: an
assembly made of it (two instances, one fixed, a distance mate of 10 between their top
planes), saved and closed; that assembly opened read-only and closed; opened editable,
the mate's `D1@Distance1` set to 12.5, `asm_interference` (one pair, 31500 mm³), closed
with `discard`. Again with the part closed: the assembly opened read-only and closed (the
part went with it), opened editable, the mate set to 7.5, `asm_interference` (52500 mm³),
closed with `discard`, the part reopened. Every read gave 60.4, 2.5, 30.2, 20, and an
`equation_set` of `"m" = 1.5mm` after held. So loading an assembly that holds the part
does not bring the state on by itself, in the server's calls; the user's open in
SOLIDWORKS' own window (the lead's case (i)) and a long session were not tried.
A lead the probe adds, not proved: every wrong read in the entries is the number cut at
its decimal point (`73.5mm` as 73, not 74; `59.614mm` as 59; `0.5mm` as 0), and the
refusals in that state hit numbers with a decimal point (`73.5mm`, `30.47039mm`,
`59.614mm`, `0.5mm`) while `"Above" = 4mm` was taken, as an expression parser would that
had switched to the Windows decimal separator, here a comma. Against it: plain `6mm` and
`60mm` globals were refused too (S58 (b), and two entries of 2026-11-17). In the good
state `"q" = 60,4mm` is refused (`FEATURE_FAILED`, the syntax hint). A broadcast
`WM_SETTINGCHANGE` "intl" (settings unchanged) sent to the running SOLIDWORKS did not
bring the state on (the part read right after, and `"m" = 1.5mm` held). The test that
would settle it, for the next session that meets the state: `equation_set "q" = 60,4mm`
on a scratch part; taken there, the cause is the separator. No server-side way round
found: (c) stays Open, and (a) and (b) go on with unit tests, with no live case of the
state.
**Done in the run of 2026-11-21: (a) and (b), split out as S112 (Waiting).** **Done in the
run of 2026-11-21, group 3: (d), split out as S116 (Waiting).** **Left open: (c).**
Met again 2026-11-22 (findings 2026-11-22, the scenario test of build `20261122-030022`,
point 6), and (c)'s separator test run: **the separator lead fails.** In the state, on a
new part, `"q" = 60,4mm` was refused `FEATURE_FAILED` with the syntax hint and `"m" = 6mm`
with the restart message, so neither the comma form nor a whole number is taken: not a
decimal separator switch. What ran before in that SOLIDWORKS process (about 4 min old at
the session's first call, no equation read or written before the bad read, so when the
state came on is not known): a part with two extrudes, `dimension_set`, `feature_rename`,
`feature_suppress_set` and `doc_undo`; a two-part assembly opened read-only, a mate
suppressed and the suppress undone, a component's dimension set and set back, closed
discarded; a part opened read-only, force rebuild, STEP export and the STEP imported; a
drawing with a plan and two sections, discarded; a second assembly read-only,
`asm_interference`; a second server process of an older build alive throughout. As in the
lead of 2026-11-18, an assembly holding a part had been loaded and a component dimension
set before the bad read. Point 5's case (whole-number globals, every derived row read 0
with no warning) is S118. The run's own group 3 release met the state once too: in the full
`AssemblyLiveTests` run an equation `adoptW` = 12 was refused with S112's message, after
earlier tests in the same SOLIDWORKS, and passed rerun alone after a restart.
Met again 2026-11-25 (findings 2026-11-25, "reading two parts the owner had edited by
hand", point 1), build `20261124-174916`, SOLIDWORKS about 2 h old, no write made: in two
parts every global with a negative constant read 0 (`-30.578mm`, `-16.284mm`, `-6mm`,
`-66mm`), every positive one right (`50deg`, `30mm`, `46mm`), and every derived row only its
literal part (`"X" + 10mm` read 10, `-"Y" - 9mm` read 0), as if each variable on a right-hand
side were 0 and a negative result clamped to 0; `dimension_list` in the same minute read
every driven dimension right. S112's warning fired (on the negatives); a session checking a
positive global alone would have missed the state. New for (c): the state reads negatives as
0, not only decimals cut at the point.
A line for (c) 2026-11-25 (findings 2026-11-25, "a new part from a face sketch", point 2):
on SOLIDWORKS freshly restarted (18:42) the state was not there: negative globals read right
(`-103.5`, `-36`), and `equation_set` of seven globals, three negative, on a new part read
back right.
Met again 2026-11-25 (findings 2026-11-25, "a swept shell part with mirrored tabs", point 1),
the same build, in that same process about 1 h 50 later: `equation_set` of three positive
globals on a new empty part refused with the restart message, again after its first feature;
`equation_list` of an existing part read its negative globals 0 and every dimension row 0,
with S112's warning (right). New: three rebuilds of that part (an outline sketch edited, a
cut added) did not apply the zeros, its thickness stayed 6 and every volume matched the hand
figure (+38 764.1, -190.852): in the state the reads are wrong and the writes refused, while
the stored values hold through rebuilds. For (c): in both entries of the day the state was
met about two hours into the process, after sketch edits, mates and saves, no restart
between. Workaround: no equations, every size typed.
Met again 2026-11-30 (findings 2026-11-30, the scenario test of build `20261130-090728`, point
13), mid-session: about 25 calls after point 12 (the globals set back fine, then a read-only
part rebuilt, a STEP exported and imported, a drawing with two sections, the same part
reopened, a pattern deleted and made again), rewriting two pattern equations failed
`VERIFY_FAILED` with the state's message (13 rows read 0, restart), a plain two-global change
likewise, and `"T" = 15mm` on a new part `FEATURE_FAILED` with the restart hint: the messages
were right. A second server process was in `otherServerPids` throughout; not restarted (the
owner's call). Whether point 12 (S175, equations rebound to a remade pattern not driving it)
was an early stage of the state is not known: every other equation still drove its dimension
then.
Met again 2026-12-01 (findings 2026-12-01, "a vendor STEP assembly imported, one nested
part swapped", point 6), build `20261130-090728`: `equation_set` on a new part, its first equation a
global set to a number, refused `FEATURE_FAILED ... though the equation is valid`, after two
earlier parts in the same process had taken 26 equations; the third part of a process about
1 h old, after an import of 33 components and a `vba_run` save. Sizes typed instead.
Met again 2026-12-04 (findings 2026-12-04, "reading three printed parts against their
models", point 1), the same build, before any write: `equation_list` on a part opened
read-only, the session's first equation call, warned that globals read rounded (`103.278mm` as
103, `43.85mm` as 43) and all 24 derived rows read 0; the warning was right. The process had
started about 02:23 the same night, so the state came within hours of a start with no
`equation_set` in that session.
A line for (c) 2026-12-04 (findings 2026-12-04, "shortening a frame's legs", point 3): after
`sw_connect {launch:true}` with no process running, the first `equation_list` on two parts
read globals and derived rows right, and `equation_set` and `dimension_set` held for the
session.
Met again 2026-12-08 to 12-11, eight times (findings 2026-12-08, "a body taken out", point 5;
2026-12-09, "edits to a part and its linked mirror", point 1; "two driven parts
re-parameterised (a length decoupled", point 1; "two driven parts re-parameterised by three
equations", point 1; "a printed part's sketch arc replaced", point 1; 2026-12-10, "a printed
tray shortened", point 1; "a printed U-shaped part", point 1; 2026-12-11, "a symmetric printed
part", point 1), build `20261130-090728`: caught by the warning before a write each time but
one, SOLIDWORKS restarted by `sw_connect {launch:true}`, every equation right after. New:
mid-session, after some 25 writes that held and right after sketch edits (`sketch_delete`,
`sketch_add`, `sketch_constrain`, `sketch_finish`), the next `equation_set` was refused naming
the state, the geometry the edit rebuilt still right ("a printed part's sketch arc replaced");
on the first write of a new empty part in a process an hour old that had served assembly
rebuilds and three `equation_set` on another part that held ("a printed U-shaped part"); in a
process about 4 h old ("a body taken out"). In one entry a first part's whole-number globals
gave no warning while its derived rows read 0 (S118, failed).
A line for (c) 2026-12-08 (findings 2026-12-08, "printed parts edited across a two-stand
assembly", point 4): after a fresh launch, equations read right for about 2.5 h with six parts
edited first and three assemblies opened last, two forced rebuilds and three interference runs,
as the usage notes advise.
Met again 2026-12-13 (findings 2026-12-13 (3), point 1), build `20261130-090728`: the process
about 3 h old, caught by `equation_list`'s warning on two parts before any write; after a
restart by `sw_connect {launch:true}` every equation read right and two batches a part held.
Met again 2026-12-23 (findings 2026-12-23, "scenario test of group 9", points 1 and 13), build `20261223-223934`, in a SOLIDWORKS process started minutes before: every
`equation_set` refused with the restart hint, a plain global (`"W"` = 60mm) in a new empty part too, no equation tried in that process
before. What ran before it: two STEP imports (a part's through 3D Interconnect, an assembly's through the older translator), read-only opens
with `config_activate` and `sheetmetal_flatten`, a drawing. In a second process, equations first, the same plain global was taken, and again after
each of those calls: none of them sets the state in a fresh process. What the entry did not know: both processes were started the same way by the
run's restart script, minutes before, with no document opened and nothing done in the first but a read of the revision and the close of the
Welcome window. So the state came either with that start or from the calls before point 1.
Met the same day in group 9's full live tests, in a process started 07:40:09: `An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`
failed on `"adoptW"` = 12 with the restart hint within 4 min of the start, and passed alone after a restart. For (c): the state can be there
minutes after a start.
A line for (c) 2026-12-24 (findings 2026-12-24, "scenario test of group 10", its opening lines), build `20261224-080454`: the state did not come up in a SOLIDWORKS started
minutes before. One plain global in a new empty part was the first equation, taken, and the equations after it held.
A lead 2026-12-24 (S335's probes, 2023 SP3): one `model_export` to STEP brings this state on, in a SOLIDWORKS just started where equations had held: S336.
Whether the cases above had an export before them is not known.
Known 2026-12-24 (S336, now under Waiting): a cause of (c) is proven. The STEP translator leaves the process's number locale at the user's decimal comma; loading an add-in of SOLIDWORKS' own puts it back
with no restart, and `model_export` now does so after each STEP. Not explained by it: the entries with no export known before them (a user's own export in SOLIDWORKS' window leaves the state too).
Built 2026-12-24 (S337, now under Waiting): `equation_set`, `equation_list`, `config_table` and `material_set` put that state back themselves when they meet it; a session that still gets the restart met another cause.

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

### S159 - An equal chamfer's other leg: `dimension_set` on one does not warn, and the chamfer's edit path gives no legs line - OPEN 2026-11-27

Filed 2026-11-27 at the closing of the run of 2026-11-21, from its "Left for the end of the
run" line; outside S121's step (closed: the equal chamfer's legs named, and `equation_set`
on one leg alone warned of). `dimension_set` on one leg of an equal chamfer does not warn
that the other leg stays (S64 (i)'s case through another tool), and `feature_chamfer`'s edit
path gives no legs line. Proposed: `dimension_set` warns as `equation_set` does; the edit
path's result gives the legs as a new chamfer's does. Local, small. Not decided.
Decided 2026-11-27 in the plan, not the owner: not in the run of 2026-11-27, for the reason
S158 gives: the next plan.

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

### S318 - `asm_insert` into an unsaved assembly titled as the part's own file name fails and leaves the part open - OPEN 2026-12-24

Found by S218's step, on 2023 SP3. An assembly made by `doc_new` and not saved, its title the file name of the part without the extension:
`asm_insert` of that part is refused, "VERIFY_FAILED: Could not bring '<title>' back to the front", and the part's document stays open. Met
once, not probed further. No result `ok` while wrong. Local. Not decided.
Decided 2026-12-24 by the run, not the owner: filed Open, out of the run of 2026-11-27, for the next plan, because it is a rare name clash with a
way round (another title, or a save first).
Test to start from: that insert (fails now: `VERIFY_FAILED`, the part left open).

## Waiting

### S237 - `vba_run` asks the user before every call, with no way for the owner to turn the prompt off - BUILT 2026-12-14, proof: the next build's short check, a `vba_run` with no prompt

**Missing option.** The owner asked on 2026-12-14 why every `vba_run` must be approved by hand. The tool carries `[McpMeta("anthropic/requiresUserInteraction", true)]` (upstream's, since `12dda7a`), and Claude Code then prompts on every call, even with `mcp__solidworks-mcp` allowed and in auto or bypass mode (`docs/mcp-sdk-notes.md`). `SWMCP_VBA=on` enables the tool but leaves the prompt. Local.
Decided 2026-12-14 by the owner: an environment variable that drops the mark, its default the prompt as upstream has it, rather than removing the mark from `sw2023`.
Fix: `SwOptions.VbaPrompt` (new, default true), false with `SWMCP_VBA_PROMPT=off` (`0`, `false`, `off`). `ServerSetup.Configure` takes the options as an optional parameter and, with the prompt off, removes `anthropic/requiresUserInteraction` from the listed tools' `_meta` once they are collected (only `vba_run` carries it). `ServerSetup.RequiresUserInteraction` names the key, used by the attribute too. README and `docs/DESIGN.md` (§3.14 and the annotations line) name the variable.
Test before: `ContractTests.Vba_run_asks_the_user_unless_SWMCP_VBA_PROMPT_is_off`, with the removal disabled, failed for `prompt: False`: "Assert.Equal() Failure: Values differ, Expected: False".
Tests after: that test 2/2 (the mark kept with the prompt on, gone with it off, on no other tool either way); `ContractTests` 9/9; unit tests 380/380; `--check-catalog` ok (165 tools, 247.6 KB); `check_repo` ok. Through the debug exe over stdio (`tools/mcp_client.py`, `SWMCP_VBA=on`): `vba_run`'s `_meta` `{'anthropic/requiresUserInteraction': True}` with the variable unset and with `on`, `{}` with `off`.
Made stricter: none; with the variable unset the catalog is as before.
Local: on `sw2023`, in the commit that moves it here; in build `20261214-135811`. Upstream: not yet decided.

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

### S231 - SOLIDWORKS lost over COM `0x800706B5`: `sw_status` answers the raw `INTERNAL` error, and after a reconnect `NOT_CONNECTED` says "still starting" - BUILT 2026-12-20, proof: the first session that meets SOLIDWORKS lost over COM

Sorted out of the entries of 2026-12-10 ("a part copied and widened by equations", point 1 (c);
"(evening): a printed part widened", point 1) and 2026-12-11 ("a large assembly opened
read-only to read component positions", point 1; "a large assembly opened read-only to read the
space", points 1 and 3; "edge breaks on a printed bracket", point 1), build `20261130-090728`;
the losses themselves are S109's (met again there), S189 and S150 nearby. When a SOLIDWORKS
this server had reached left the running object table mid-session, calls failed `INTERNAL:
COMException: The interface is unknown. (0x800706B5)` (`RPC_S_UNKNOWN_IF`, the COM proxy lost),
`sw_status` and `sw_connect` included: `sw_status` returned the raw error instead of its data
with a `NOT_CONNECTED` note, five times. After the client reconnected the server,
`NOT_CONNECTED: SOLIDWORKS is running (pid ...) but can't be reached over COM: it may still be
starting, or it runs with different privileges`, wrong on both counts: it had been reached
minutes before, at the same level. Sessions spent calls on `sw_connect` and a server reconnect
that cannot recover it; only a restart of SOLIDWORKS did, the owner asked first, since no
document's state can be read.

Proposed by the sessions: `0x800706B5` (and `0x800706BA`) answered as `NOT_CONNECTED`, or a
code of its own, whose hint says SOLIDWORKS left the running object table while running and
must be saved from its window and restarted, a client reconnect not recovering it; `sw_status`
keeps answering, with that note. Local. Not decided.
Met again 2026-12-17 (findings 2026-12-17, "scenario test of S238", point 6), build
`20261217-164952`: the call that lost it said "it closed or crashed" of a process that ran on and
responded, and `sw_status` answered with its data and the note "it may still be starting".
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 6. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 19), builds
up to `20261218-122110`: the server lost COM to the SOLIDWORKS it had launched 23 minutes
before, between two calls, the process alive and responding; every `sw_connect` returned
`NOT_CONNECTED`, its hint blaming another session; only ending the process and launching again
brought it back.
Cause: `ComArgs.IsDisconnect` did not count `0x800706B5` (`RPC_S_UNKNOWN_IF`), so the failing
probe of the application object (`SwSession.IsAlive`) threw it out of `Attach` on every call,
`sw_status` and `sw_connect` included, as a raw `INTERNAL`, and `_app` was kept and tried
again each time. `0x800706BA` was counted, and a failed probe always read "it closed or
crashed", the process not looked at. Once detached, `Attach` found the instance out of the
table, and `SessionNotes.Unreachable` had only "it may still be starting" for it, though this
server, or an earlier one, had reached that same process (S109's probe of 2026-12-20: no
pointer reaches it again).
Decided 2026-12-20 by the run, not the owner: the server records each instance it reaches, a
marker `reached\<pid>-<start time, UTC ticks>` in its data folder (the markers of processes
no longer running deleted at the next attach), so that a new server process after a client
reconnect names the state too, because the item's own case is the reconnect and nothing else
tells a server that a process out of the table was reached before; the age and window rules
of S150 (a) and S189 stay theirs, for an instance never reached.
Decided 2026-12-20 by the run, not the owner: a lost call whose process runs on and is still
in the table (`GetActiveObject` gives the same pid) says that the next call attaches again,
because the restart wording would be untrue there and `Attach` does take it again.
Fix: `0x800706B5` added to `ComArgs.IsDisconnect`. `SessionNotes.Lost(hresult, pid,
processRuns, inTable)` (new, interop-free, plain inputs for S150 (a) and S189 to extend):
"Lost the connection to SOLIDWORKS (pid …): it closed or crashed." only when the process is
gone (`SessionNotes.Runs`: the same pid and start time); out of the table `NOT_CONNECTED`
"SOLIDWORKS (pid …) still runs but has left the COM running object table that this server
reached it through (it stopped answering this server's calls, 0x800706B5 RPC_S_UNKNOWN_IF): no
call reaches it again, and neither sw_connect nor reconnecting the server recovers it.", hint
"Stop calling tools that need SOLIDWORKS. Ask the user to save their work from SOLIDWORKS' own
window, close it (end SLDWORKS.exe if it won't close) and start it again from its exe, then
call sw_connect." `SessionNotes.Unreachable` takes `reachedPid` and gives the same wording ("a
server process had reached it") after the `-Embedding` case and before "may still be
starting". `SwSession` uses them in `RunAsync`'s disconnect catch and in `Attach`
(`ReachedBefore`: this process's last attach or the marker; `InTable`), and writes the marker
on attach (`SessionNotes.MarkReached`, `WasReached`). `sw_status` already catches
`NOT_CONNECTED`, so it answers with its data and that note. `docs/DESIGN.md` §3.3.
Test before: `SessionNoteTests`, the rule first written as the code behaved (`Lost` always
"closed or crashed", `Unreachable` ignoring the instance reached, no marker), 8 of 28 failed:
`Both_HRESULTs_of_a_lost_SOLIDWORKS_are_disconnects(0x800706B5)` "Assert.True() Failure" (the
raw `INTERNAL`); `A_lost_SOLIDWORKS_that_runs_on_out_of_the_table_is_named_with_the_restart`,
both HRESULTs, "Sub-string not found, String: "Lost the connection to SOLIDWORKS (it closed or
cr"···"; `Unreachable_SOLIDWORKS_a_server_reached_before_left_the_table_never_still_starting`
and its case with another server running, "String: "SOLIDWORKS is running (pid 5148) but can't
be reac"···, Not found: "left the COM running object table"" (the "may still be starting"
text); the in-table case, `Runs` and the marker. Not made live: no outside client can take an
instance out of the running object table (`IRunningObjectTable.Revoke` needs SOLIDWORKS' own
cookie), and S109's probe could not bring the state on.
Tests after: `SessionNoteTests` 28/28 (10 new); unit tests 402/402; the live tests that call
the changed code, `M0LiveTests` `Connect_reports_the_revision`,
`Connect_says_whether_it_found_the_same_SOLIDWORKS_process_as_before`,
`Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid`,
`A_call_holds_CommandInProgress_for_its_length_and_gives_it_back`,
`Status_gives_a_failed_call_s_error_code_not_its_text`,
`An_edge_id_listed_before_a_cut_split_it_is_refused_stale`,
`Launch_starts_a_SOLIDWORKS_that_any_later_process_reaches` (SOLIDWORKS killed and launched:
the killed instance's marker deleted, the new one's written) and
`A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`, 8/8; `check_repo` ok. Not run:
`--check-catalog` and the catalog test (no description changed).
Made stricter: `0x800706B5` is a disconnect, so the places that swallow a COM error unless it
is one (`catch when (!ComArgs.IsDisconnect(..))`) let it through to the lost-connection
answer; "it closed or crashed" is said only of a process that is gone.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.
Checked 2026-12-20 by the run's check (the scenario test of build `20261220-085932`, findings 2026-12-20, point 7): `sw_status` attached in the normal state, its data in every answer, `solidWorksPid` and `solidWorksStarted` the attached SOLIDWORKS's; SOLIDWORKS lost over COM not reached (SOLIDWORKS out of the running object table not made: no outside client takes an instance out of it).
Decided 2026-12-20 by the run, not the owner: the proof moved to the first session that meets SOLIDWORKS lost over COM, because the check could not bring the item's own case on (as S89's and S194's proofs were moved); its unit tests in the build, `SessionNoteTests` (the `Lost` and `Unreachable` cases of `0x800706B5` and of an instance reached before), hold it meanwhile.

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

### S189 - A SOLIDWORKS started from its exe never enters the running object table: `NOT_CONNECTED` says "still starting" for minutes - BUILT 2026-12-20, proof: the first session that meets a windowed SOLIDWORKS out of the running object table past its start-up

Sorted out of the entries of 2026-12-02 ("reading two printed parts' joint", point 1; "a
vendor STEP assembly imported, one part cut", point 6), build `20261130-090728`; bears on S89 (Waiting),
S109 and S150. (1) `sw_status`, then `sw_connect` three times over about 8 minutes:
`NOT_CONNECTED: SOLIDWORKS is running (pid …) but can't be reached over COM: it may still be
starting, or it runs with different privileges …`. SOLIDWORKS had been started by the user from
its exe (parent the shell, no `-Embedding`), its main window titled, `Responding: True`, not
elevated; one server process, started 1.5 min after it. An outside client's
`GetActiveObject('SldWorks.Application')` failed `MK_E_UNAVAILABLE`: the instance never
entered the table. Workaround: closed by the user, `sw_connect {launch:true}` started it and
attached at once; 5 calls and two round trips lost. Not S89's case (no `-Embedding`), not
S150's (a window, not a leftover). (2) A SOLIDWORKS started by another session's server (its
parent, no `-Embedding`, so by S89's launch) could not be reached either; the note named that
process and said not to end it, which held; on the owner's word both were stopped, SOLIDWORKS
started from its exe, and `sw_connect` attached at once. So a SOLIDWORKS from its exe is not
always reachable by a later process, which S89's fix promises.

Proposed by the session: past 3 minutes with a main window and no `-Embedding`, the server
tries the table itself and the hint says "not in the running object table: restart
SOLIDWORKS", not "still starting". A probe of when SOLIDWORKS 2023 registers, or does not,
first. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 5, a probe first, beside S150 (a) in the same rule (`## Run 2026-11-27`).
Met again 2026-12-08 (findings 2026-12-08, "copied parts driven by new equations", point 4),
build `20261130-090728`: `NOT_CONNECTED` at the session's start on a SOLIDWORKS the user
started from its exe, an assembly open: `Process.Responding` false and no CPU over 5 s, while
the hint said "it may still be starting"; it was hung, and gone minutes later. A tell for the
hint: a process not responding with no CPU is hung, not starting.
A line 2026-12-12 (findings 2026-12-12, "a large assembly read for clearances", point 2), build
`20261130-090728`: a SOLIDWORKS started from its exe by a script entered the table within about
3 minutes.
Met again 2026-12-15 (findings 2026-12-15, "an unattended CAD run", point 1), build
`20261214-135811`: started by the user from the shell, a window titled and responding, not
elevated, and 55 minutes later still `NOT_CONNECTED` "may still be starting"; an unattended run
stopped on it as blocked. The message should say that the user has to save, close and restart
it.
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 19), builds
up to `20261218-122110`: the server lost COM to the SOLIDWORKS it had launched 23 minutes
before, between two calls, the process alive and responding; every `sw_connect` returned
`NOT_CONNECTED`, its hint blaming another session; only ending the process and launching again
brought it back.
Probed 2026-12-20 (the run of 2026-11-27, group 6), the server's own call
(`CLSIDFromProgID` + `GetActiveObject`, then `GetProcessID`) every 3 s beside the process's age,
visible window, title, responding and working set: a SOLIDWORKS 2023 started from its exe
(`Start-Process`) was out of the table (`0x800401E3 MK_E_UNAVAILABLE`) at 1 and 4 s and in it
from 7 s on, held for 150 s; one started from the shell (parent `explorer.exe`, no
`-Embedding`) was in it from 5 s, and the registered server's `sw_connect` attached at once. The
title read empty throughout, the window visible from the first second. The test helper's 963
recorded starts from the exe reached the table in 5 s (929), 10 s (33) and 15 s (1, at 822 MB
free), never later, none failed. So neither late nor never was reproduced: the cases of
2026-12-02 and 2026-12-15 (8 and 55 minutes, a window, responding) were not a start; why those
instances stayed out is not known (S109 for one that leaves the table; an elevated instance or
client reads another table).
Cause: `SessionNotes.Unreachable` had no rule for a process with a window: any one out of the
table, never reached, read "it may still be starting" and "Wait until SOLIDWORKS has finished
starting and retry", at any age.
Decided 2026-12-20 by the run, not the owner: the windowed rule keeps S150 (a)'s 3 minutes,
one constant (`SessionNotes.StartupAge`, was `LeftoverAge`), because no start of the 963 took
over 15 s, twelve times under it.
Decided 2026-12-20 by the run, not the owner: one wording for one state: a windowed instance out
of the table past its start-up and one that left it after a server reached it (S231) share the
tail "no call reaches it, waiting does not help, and neither sw_connect nor reconnecting the
server recovers it." and S231's hint; only the lead says which, and S231's "no call reaches it
again" now reads so, because the way out is the same restart and neither comes back by
waiting. A windowed instance reached before keeps S231's lead (its rule is read first); a
windowless one stays S150 (a)'s leftover.
Decided 2026-12-20 by the run, not the owner: the message names another privilege level ("unless
it runs 'as administrator' and this server does not, or the other way round") rather than the
rule reading the process's elevation, because an elevated process's token can't be read from
the user's level and the restart from its exe cures both. Like S150 (a), it holds for the one
`SLDWORKS.exe` with a start time read, and with another server process running too (the only
case another server holds, `-Embedding`, is read first).
Fix: `SessionNotes.Unreachable` reads the one process past `StartupAge` once; windowless, S150
(a)'s leftover; reached before, S231's; with a window, `NOT_CONNECTED` "SOLIDWORKS (pid …) runs
with its window, started 2026-11-25 18:32 (8 min ago), but is not in the COM running object
table that this server reaches it through, where a SOLIDWORKS started from its exe registers
within seconds (unless it runs 'as administrator' and this server does not, or the other way
round): no call reaches it, waiting does not help, and neither sw_connect nor reconnecting the
server recovers it.", hint "Stop calling tools that need SOLIDWORKS. Ask the user to save their
work from SOLIDWORKS' own window, close it (end SLDWORKS.exe if it won't close) and start it
again from its exe, then call sw_connect." (`OutOfTable`, shared with `LeftTheTable`).
`SwSession.Attach` already passes `Look` of the one process (S150 a). `docs/DESIGN.md` §3.3.
Test before: `SessionNoteTests`, the new cases on the code as it was, 5 of 50 failed:
`A_windowed_SOLIDWORKS_8_min_old_out_of_the_table_needs_a_restart_never_still_starting`
"Assert.Contains() Failure: Sub-string not found, String: "SOLIDWORKS is running (pid 5148) but
can't be reac"···, Not found: "started 2026-11-25 18:32 (8 min ago)"" (the "may still be
starting" text); `A_windowed_SOLIDWORKS_out_of_the_table_needs_a_restart_from_3_minutes_on`
(180 s, 55 min); `..._with_another_server_running_still_needs_the_restart` and
`A_windowed_SOLIDWORKS_a_server_reached_before_keeps_the_left_the_table_wording`, "Not found:
"waiting does not help"". The 30 s, 179 s, unknown-start, two-process and "as administrator"
cases passed before as after (the guards). Not made live: no outside client can keep a
windowed instance out of the table (S231).
Tests after: `SessionNoteTests` 50/50 (10 new); unit tests 424/424; the live tests that call
`Attach`, `M0LiveTests` `Connect_reports_the_revision`,
`Connect_says_whether_it_found_the_same_SOLIDWORKS_process_as_before`,
`Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid`, 3/3; `check_repo` ok.
Not run: `--check-catalog` and the catalog test (no description changed).
Made stricter: none; a windowed SOLIDWORKS out of the table 3 minutes or more after its start
is told to be restarted where it read "may still be starting", and S231's message adds that
waiting does not help.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.
Checked 2026-12-20 by the run's check (the scenario test of build `20261220-085932`, findings 2026-12-20, point 7): `sw_status` attached in the normal state to a SOLIDWORKS started from its exe; one out of the running object table past its start-up not reached (not made: the probe of 2026-12-20 found every start in the table within 15 s).
Decided 2026-12-20 by the run, not the owner: the proof moved to the first session that meets a windowed SOLIDWORKS out of the running object table 3 minutes or more after its start, because the check could not bring the item's own case on (as S89's and S194's proofs were moved); its unit tests in the build, `SessionNoteTests` (the windowed cases: 8 min, 180 s, 55 min, another server running, reached before, and the guards), hold it meanwhile.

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

### S303 - S179 (a), (c) and (f): a sketch gone open under a clean `model_review`, a crossed outline read as a lost reference, a flat pattern that does not build unsaid - BUILT 2026-12-22, proof: the first session that meets a flat pattern that does not build

S179 (a), (c) and (f), split out of S179 (which stays Open for (e)) in the run of 2026-11-27, group 9. Sorted out of the entries of
2026-11-27 ("a tilted plate given an arc slot", point 1), build `20261127-085502`, 2026-12-03 ("a sloped printed cover part", point 2),
build `20261130-090728`, and 2026-12-15 ("a welded tube frame", point 9), build `20261214-135811`. (a) A hole sketch held a zero
offset of a face's outer loop; a cut inserted before it notched that face. At the nominal values the part rebuilt and
`model_review` read 0 errors, 0 warnings, while `sketch_info` showed the offset loop with 8 more segments along the notch and
`contours.problem: "ManyOpen"` with `constrained: "fully"`; the first `equation_set` of other variables gave error 51 on that
feature, and it stayed after every value was set back and a forced rebuild. Workaround: the offset deleted, the holes dimensioned
from the origin, about 5 calls. (c) An `equation_set` that made a side wall's outline cross itself gave error 51
`swSketchErrorExtRefFail` on its sketch, which holds collinear relations to model edges, so it read as a lost reference; the outline
folding was the cause, one value back rebuilt clean. (f) A cut reaching into a bend broke the part's flat pattern
(`swSketchErrorExtRefFail`) after `model_review` had passed; only a flatten showed it.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27. Decided 2026-12-05 in the plan, not the owner: (a) and (c) as
`model_review`'s warning and the driven sketch's contour read; (f) added 2026-12-18 (`## Run 2026-11-27`).

Cause, probed 2026-12-22: (a) a converted loop follows the face's outline, and what a notch adds comes in as regular lines even
where the loop is construction. An extrude on such a sketch fails at once with error 51; a hole's placement sketch does not, which is
the finding's 0 errors. (c) 51 is what SOLIDWORKS gives an extrude whose sketch fails its contour check for any reason: the sketch
itself reads no error and no dangling relation. (f) Folded, SOLIDWORKS does not build the flat pattern and reads no error of it;
after a failed flattening the error stays, as a warning, until the next rebuild.
Fix: (a) `model_review` checks each sketch's contour (1 to 2 ms) and reads further only where it fails and a feature uses the
sketch: `sketch_gained_segments` (warning) names the segments a converted or offset loop gained, the feature and the way out;
`sketch_contour` (warning) a profile an extrude or revolve needs closed and that no longer is, before the rebuild that fails it.
(c) A fault of a sketch, or of an extrude or revolve on one, carries `contour` in `featureErrors`, `errors` and `featureWarnings`,
and in the messages of `dimension_set`, `equation_set` and `model_review`: "its sketch 'Sketch2' closes but crosses or touches itself
(EntUnspecBad); no relation of it has lost its reference". (f) `flat_pattern`: an info that it was not checked while the part is
folded, the error where one is read; a flattened part's `checked` says that it builds. Nothing is flattened for it.
Tests before (live, new): `SketchEditLiveTests.Review_warns_of_a_converted_loop_that_gained_segments`: "0 errors, 0 warnings: ";
`Review_warns_of_a_profile_left_open_before_the_rebuild_fails_its_feature`: no `sketch_contour` among the issues;
`A_profile_that_crosses_itself_is_told_apart_from_a_lost_reference`: "dimension_set: The new value(s) break features: Boss-Extrude2:
swSketchErrorExtRefFail. The previous values were restored."; `BodySheetMetalLiveTests.Review_says_whether_the_flat_pattern_builds_or_that_it_did_not_look`:
no `flat_pattern`, only "FlatPattern is suppressed". The other two new tests have no run on the old code that counts: the sound
side stopped there on a mistake in the test itself, since corrected, and the repaired cut was written after the fix.
Tests after: these four, a cut that failed by its gained segments and is repaired as the warning says, and the sound side
(`Review_does_not_warn_of_a_contour_its_feature_uses_as_it_is`: two thin walls, one on the regular side of a loop otherwise
construction, a cut on one side of an open line, a selected contour, nested loops, hole points, a sweep path, an unused sketch: 0
warnings), 6/6; the live tests that call `model_review`, `doc_rebuild`, `dimension_set`, `equation_set` or `sheetmetal_flatten`,
46/46 (`FeatureManagementLiveTests` 9, `PropertiesLiveTests`, `ReferenceLiveTests`, `PartFeatureLiveTests`, `SketchEditLiveTests`,
`BodySheetMetalLiveTests` and `ExportLiveTests` 12, `TopDownLiveTests` 6, `AssemblyLiveTests` 18, `M0LiveTests` 1). After them one
line of `ReviewService` changed (a component's fault carries `contour` too, no test of its own); the six and the component test
of `TopDownLiveTests` were run again, 7/7. `ContractTests` 10/10; unit tests 583/583 (11 new, `SketchLoopsTests`); `check_repo` ok;
`--check-catalog` ok (165 tools, 247.6 KB; `model_review`'s description names both, 27 characters longer). `docs/tools.md` regenerated: that and
`doc_rebuild`'s of S302. `docs/solidworks-api-notes.md` gains the contour check, the loop and the flat pattern.
`model_review`'s time on a part of 51 sketches (108 features), five calls after the first: 916 to 928 ms before, 964 to 967 ms after.
Made stricter: none.
Known gaps: a loop left regular that gained segments still closes and follows the face, so it is not told; one gained segment alone
(an arc over a corner) is not told; sweep and loft profiles and sheet-metal base sketches are read for gained segments only; an error
51 later on the finding's hole was not reproduced (a depth change left it free of errors); an assembly's review does not say
that its sheet-metal parts' flat patterns were not looked at.
Decided 2026-12-22 by the run, not the owner: segments count as gained only in a loop that is construction otherwise, two or more, by
their numbers (later than the loop's and two apart, where a loop's own are consecutive), because a side the user set back to
regular must give no warning; when in doubt nothing is told.
Decided 2026-12-22 by the run, not the owner: `sketch_contour` looks at extrudes and revolves that are no thin wall and use no
selected contour, and only while the feature reads no error, because every other use may be open by design and a failed one tells it.
Decided 2026-12-22 by the run, not the owner: the folded part's flat pattern gives an info, not a warning, and is not
flattened to look, because every folded part would warn and a flattening changes the part.
Local: on `sw2023`, in the commit that moves it here; in build `20261223-223934`. Upstream: not yet decided.

Held 2026-12-23: the scenario test of build `20261223-223934` (findings 2026-12-23, "scenario test of group 9", points 3 and 5), in part: (a) a through cut on a loop that
a notch gave four segments more: `sketch_gained_segments` named the four lines, the error carried `contour`, and making them construction
as it says gave the volume worked out; (c) `dimension_set` refused with "its sketch ... closes but crosses or touches itself (EntXEnt); no relation of it has
lost its reference"; (f) the folded part's info and the flattened one's "builds". Not made there: a profile left open, as SOLIDWORKS keeps such a sketch open
(point 4: S314), and a flat pattern that does not build (a cut across the bend still flattened); the live tests of both passed in group 9's full run.
Decided 2026-12-23 by the run, not the owner: the proof moved to the first session that meets a flat pattern that does not build, because the check could
not make one.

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

### S325 - `asm_structure {kind:"form"}` reports `ok` with no warning while distance mates to outside the pair break - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-24 ("scenario test of group 10"), build `20261224-080454`, point 1. Two components, each held by
a distance mate to something outside the pair, parallel planes both times; `asm_mate_list` `inError` 0 before. `asm_structure {kind:"form"}` returned
"2 component(s) moved", "part quantities unchanged" and no warning. After it both distance mates read error 51 "mate not satisfied", `inWarning` 2, and the
new subassembly `constrained: "over"`: it is rigid, so two parallel distances to it over-define it though they agree. Met twice: mates to the assembly's own
plane with `saveTo` (an angle mate there stayed good), and mates to a face of a fixed part with a virtual subassembly. `doc_rebuild {force:true}` and
`model_review` name them. In the first case `asm_component_set {flexible:true}` took `constrained` back to "under". `doc_open` of a packed copy of the second
assembly said nothing of the two mates either. Bears on S302 and S312 (the reading), S244 and S298 (other faults of the same call), all closed. Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, as its first step, default model, because it is a result reported `ok` while wrong, which
the run's order puts first: the result names the mates that fail after the move, by the reading `featureErrors` uses (S302, S312). It names
`asm_component_set {flexible:true}` as the way out only if the step's probe confirms it, the mates good after it. The step also checks the other kind,
`dissolve`, for the same silence, and whether `doc_open` should name a mate in error.
Test to start from: an assembly with a fixed block and two plates, each held by a distance mate to the block's top (40 and 70 mm), then
`asm_structure {kind:"form"}` of the two plates (fails now: `ok`, no warning, both mates in error 51).

Probed 2026-12-24, 2023 SP3, the item's block and plates, held to the block's face and to the assembly's own plane: after the form both
mates read 51, as warnings, under new names and ids. With `asm_component_set {flexible:true}` both read 0, also after a forced rebuild, the
plates in place; dissolved again, from rigid or flexible, both read 0 too. So `dissolve` broke no mate in any case tried, but it is silent
in another way: SOLIDWORKS deletes the mates to the subassembly's own planes, those inside it and those of the assembly, and the result
said nothing (four mates went, a component that read fully constrained read under).
Cause: `StructureAsync` checked components and quantities and read no mate after the move.
Fix: the mates are read before and after, the assembly's and those in the subassembly's own document, and matched by type, value,
components and place, as SOLIDWORKS names them anew. `featureErrors` lists those with an error or warning after it, by S302's reading, and
the warnings say which the move put in error, which had the same before the call, and which are gone. Where a new one holds a part of the
new rigid subassembly, the warning names `asm_component_set {component:'<sub>', flexible:true}`. The assembly is rebuilt first when it
needs it, so an old fault is not called new, with SOLIDWORKS' own error box off as in the other writes.
Tests before (live, new, `AssemblyStructureLiveTests`): `A_form_names_the_mates_it_breaks_and_the_way_that_mends_them`: "warnings: ; mates in
error: Distance5, Distance6"; `A_mate_in_error_before_the_move_is_told_apart_from_one_the_move_broke`: "The collection did not contain any
matching items", no warning; `A_dissolve_names_the_mates_to_the_subassembly_s_own_planes_that_go_with_it`: "The collection was empty", the two
mates gone.
Tests after: these 3/3, the first with the way out taken (no mate in error) and dissolved again with nothing told; every other live test that
forms or dissolves 9/9 (`AssemblyStructureLiveTests` 8, `AssemblyLiveTests` 1); unit tests 759/759 (one new: the match); `check_repo` ok;
`--check-catalog` ok (165 tools, 247.0 KB, no description changed). `docs/solidworks-api-notes.md` says what becomes of the mates.
Made stricter: nothing is refused that was not before.
Known gaps: only mates are read, not the assembly's own features (a cut, a plane on a moved part's face). A subassembly dissolved in
another configuration than the one its document shows has its inner mates' errors read from that one. No dissolve that puts a
mate in error was found, so that wording has no live test.
Decided 2026-12-24 by the run, not the owner: the mates `dissolve` takes away are named too, because the step was to check it for the same
silence and a mate gone unsaid is worse than one in error.
Decided 2026-12-24 by the run, not the owner: the mates are named and the subassembly left rigid, not made flexible by the call, because that
changes how the assembly solves and frees parts fixed inside it (seen in the probe: a plate fixed there moved 5 mm to its mate).
Decided 2026-12-24 by the run, not the owner: `doc_open` does not name a mate in error, though it could (SOLIDWORKS gives the codes right
after the open), because opening breaks nothing and its result says nothing of the model's rebuild state, for a part's features either;
the call that breaks the mates names them now, and `asm_mate_list` and `model_review` read them in an opened file.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S323 - S65 (v): `weldment_member` did not say how a lost segment is refilled - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

S65 (v), split out of S65 (which stays Open) in the run of 2026-11-27, group 10.
(v) Sorted out of the entry of 2026-12-03 ("a weldment frame's member with a lost path
segment", point 2), the same build: no tool edits an existing structural member's segments
(`weldment_member` only creates). A member whose path line had been deleted (warning 51)
took a line added to the same path sketch into its empty slot at the next rebuild, warning
gone; reading the member by `vba_run` (`GetDefinition`, `Groups`, `Segments`) worked, while
`.Standard` and `.Type` of `StructuralMemberFeatureData` raised 438. Proposed: a member edit
(segments added or removed), or a line in `weldment_member`'s description that a lost segment
is refilled by a new line in its sketch. Local. Not decided.
Decided 2026-12-05 by the owner: (v) a line in `weldment_member`'s description, no member edit.
Cause: no tool edits a member, and the description did not say what SOLIDWORKS does with a new line
in the path sketch (met once, at the next rebuild).
Fix, text only: "A member can't be edited; a new line in its path sketch refills a lost segment."
Paid for with S151's trim.
Tests after: `--check-catalog` ok (165 tools, 247.0 KB, was 247.6 KB); `ContractTests.Tool_catalog_follows_the_conventions` 1/1; unit tests 757/757; `check_repo` ok.
`docs/tools.md` regenerated. No live test: text only.
Made stricter: none.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-080454`. Upstream: not yet decided.

Failed 2026-12-24: the scenario test of build `20261224-080454` (findings 2026-12-24, "scenario test of group 10", point 2): the sentence the fix added, "a new line in its path sketch refills a
lost segment", was not true in three tries on two layouts; warning 51 and one body fewer after the loss, as it should be. (1) An L of two lines, one member
feature: a line drawn at the lost one's end point in a second edit, 150 long, read after `sketch_finish` only. (2) The same L, the new line 200 long as the lost
one, read after `doc_rebuild` and after `{force:true}`. (3) Two separate parallel lines: the lost one drawn again at its place in the same edit, then a third line
added in another, a forced rebuild after each. No body came back and warning 51 stayed. A caller who follows the sentence is left with a member short of a
body; the way that works is not known.
Decided 2026-12-24 by the run, not the owner: taken into group 11, after S325, default model, because the fix did not hold as its sentence came from one session's
case: the step probes, at most 20 minutes, when SOLIDWORKS does refill a member's lost segment, and the description then says what is true, or the sentence goes.
Test to start from: the L of (2) (fails now: no body back, warning 51); then the original finding's kind of member, several groups or segments.

Probed 2026-12-24, 2023 SP3, 18 cases (an L, two parallel lines, four lines in two groups, a closed rectangle, a 3D L), each read after the edit and after
a forced rebuild: a member holds its path by the segments' ids (`ISketchSegment.GetID`, the first number), and a new line refills the empty slot when,
and only when, it gets the lost line's id. It need not lie where the lost one did (one on from the same corner, 150 long for 200, gave its body),
but must still make a path with the others: one drawn apart from the rectangle took the slot and gave no body, warning 51 kept.
- A line drawn with `AddToDB` on, as `sketch_add` draws, gets the next id never used while the part stays open: no refill (L, 3D L, two groups,
  rectangle). That is why the three tries failed.
- After the part is saved, closed and opened again the count starts after the highest id left: a new line refills the slot when the lost line was the
  last drawn (L, 3D L, two parallel lines, two groups, rectangle), at the next forced rebuild, warning 51 gone. The rectangle's third line of four or the L's
  first lost: no refill. The original finding fits this if its part had been opened again after the loss; that is not recorded.
- A line drawn with `AddToDB` off takes the lowest free id, so it refilled in the same session (the L's second line, the rectangle's third and fourth). The
  L's first line, id 0, was not refilled.
- With the slot empty, reading the member's group (`AccessSelections`, `Groups`, `Segments`) raises 0x80010108 and the bodies then read 0.
- The member deleted (`feature_delete`) and made again on the same sketch, the lost line redrawn: both bodies back, no warning.
Cause: the sentence was one session's case, and `sketch_add` draws the other way.
Fix, text only, `weldment_member`'s description: "A member can't be edited: if it lost a path line, delete it and make it again." in the sentence's place, one
byte shorter. `docs/tools.md` regenerated; `docs/solidworks-api-notes.md` says when SOLIDWORKS refills.
Test before: the L of try (2), as a probe on the code before the change: 1 body and warning 51 after the forced rebuild.
Tests after: a new live test, `WeldmentLiveTests.A_member_that_lost_a_path_line_stays_short_of_it_until_it_is_deleted_and_made_again`, 1/1 (12 s; it passes
on the code before too, as only words changed); unit tests 759/759; `ContractTests.Tool_catalog_follows_the_conventions` 1/1; `--check-catalog` ok
(165 tools, 247.0 KB); `check_repo` ok.
Made stricter: nothing.
Known gap: a member deleted takes what depends on it (a trim, an end cap) with it or is refused for it; `feature_delete` lists those.
Decided 2026-12-24 by the run, not the owner: the description gives the way that does not hang on ids, not the refill, because the refill needs the lost line to be
the last drawn and the part closed and opened again, which a caller cannot see from a result.
Decided 2026-12-24 by the run, not the owner: `sketch_add` goes on drawing with `AddToDB` on, because off would let SOLIDWORKS snap ends and add
relations of its own to every sketch.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S326 - Beside a right overlap warning a pattern's check lines are wrong: a place that added material "formed nothing", two places' volume given as one's - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Sorted out of the entry of 2026-12-24 ("scenario test of group 10"), build `20261224-080454`, point 3. A pattern whose copies really overlap (a seed 10 wide, 3 x 5 mm)
warned of it rightly (1.107 x, 3 of 10 faces not found), but the lines beside it said "place 2 formed nothing and is left out" and "volume change per instance
500 mm³ (1 of 2 instance(s))". Place 2 had added 250 mm³ and so had place 3; 500 is the two together, and by chance the seed's own volume, so that line reads
as a clean instance. Bears on S217 (the warning itself), S125 and S167 (the instances that formed nothing), all closed. Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, after S323, default model, because a check line that calls a copy missing when it is
there sends the caller to the wrong fault: a place is said to have formed nothing only where it added nothing, and the volume per instance is over the places
that added material, or is not given where the copies overlap.
Test to start from: a plate with a boss 10 x 10 x 5, `feature_pattern_linear` of it, three at 5 mm along the plate (fails now: "place 2 formed nothing", "500 mm³
(1 of 2 instance(s))"; 250 and 250 were added).

Probed 2026-12-24, 2023 SP3, on the code before: a face two copies share belongs to the seed, so that pattern lists one face of its own (the last end), and
place 2, its end faces inside the seed and place 3, lists none. The same two lines were wrong for a blind and a through cut 3 x 5, a boss
stacked up, a 3 x 3 grid ("300 mm³ (5 of 8 ...)", all 8 had added) and a boss that fills the gap between two walls ("0 of 1 instance(s)").
Of the others that share the lines or give one like them:
- `dimension_set` on a pattern (S156) said the same and worse: a spacing set from 20 to 5 read "instance(s) (2, 1), (3, 1) formed nothing" and
  "Direction 1 runs off the body", with the advice to delete the pattern and make it again.
- `feature_pattern_circular` never left out a copy that formed nothing: a pocket four round, two copies off the block, read "-166.667 mm³ (3
  instance(s))" for -500 by one.
- `feature_pattern_fill` with a hole: Ø8 holes 6 apart read "49 hole(s) of Ø8 mm, 1461.756 mm³ each"; a whole one is 1005.3.
- `feature_pattern_curve`, a fill of features and `feature_mirror` give no such line; a mirror's overlap warning was right.
Cause: a place was called empty when none of the faces its shift moves was there, which is as true of a copy hidden by its neighbours or a wall as of one off
the body.
Fix: a place with a face missing is looked at on the body (`ChangedNothing`): it changed material where a point of the seed's own faces, at that place, lies on
the body now, lay on no face before the pattern (the bodies are copied before it) and lies on no earlier copy. Only a place without
such a point is said to have formed nothing and is left out of the volume per instance, so a copy that falls wholly in what earlier ones cut is left
out as well, and so is one off the body in a grid's other rows, which was counted before. Where that can't be read (a body of over 2000 faces, a seed of
over 200, or a place on the body whose seed shares a face with it) no place is named and the line gives the volume over all instances, none per instance.
`dimension_set` and the circular pattern use the same; the circular one says how many formed nothing, and which only when its sense is known. A
fill whose holes overlap gives their volume together. The overlap and not-found warnings stay.
Test before (live, new in `PartFeatureLiveTests`): `Linear_pattern_of_copies_that_overlap_calls_no_place_that_changed_material_empty`: "volume change per
instance 500 mm³ (1 of 2 instance(s); place 2 formed nothing and is left out)"; now "250 mm³ (2 instance(s))". The cases of
`Dimension_set_of_a_pattern_spacing_to_copies_that_overlap_does_not_call_them_empty`, `Circular_pattern_volume_per_instance_leaves_out_a_copy_that_formed_nothing`
and `ModellingLiveTests.A_fill_whose_holes_overlap_gives_no_volume_per_hole` were seen failing in the probe, with the texts above.
Tests after: these 4/4; with every other linear, circular, mirror, curve and fill test, S125's, S156's, S166's, S167's and S217's among them, a rib's
pattern of its own pattern and a boss's mirror deleted, 37/37 live; unit tests 759/759; the LiveTests project offline 123/123 (the volume line's wording added
to S167's); `check_repo` ok. No tool description changed.
Made stricter: nothing.
Known gaps: `dimension_set` knows no state before the pattern, so a place that falls on what is there already, or off the edge beside copies that
overlap, is not named there (a count raised that changes no volume is still warned of). The volume per instance is a mean: copies that overlap in
a grid add unequal parts.
Met beside it, not fixed here (S329): `feature_pattern_linear` of a cut 10 wide, five at 5 mm in +x, running off the block's edge, is refused and rolled
back ("along the requested direction the pattern produced nothing usable; only the opposite direction does"), though the copies on the block cut
500 mm³: the sense is proven by the pattern's own faces, and there it has none.
Decided 2026-12-24 by the run, not the owner: the volume per instance is kept where copies overlap, over the places that changed material, not dropped, because it is
true as a mean and the overlap warning stands beside it; it is dropped only where the places can't be told, and for a fill's holes, as a hole
wholly inside others leaves no face to count.
Decided 2026-12-24 by the run, not the owner: `dimension_set` errs toward silence, because its warning sends the caller to delete a pattern that is right.
Decided 2026-12-24 by the run, not the owner: the circular pattern's area and not-found warnings still count every copy, because S217's test of a copy lost in a bigger hole
rests on them; only its volume line leaves out the empty ones.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S327 - The side of a distance mate is told along a normal opposite to the reference plane's own - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Sorted out of the entry of 2026-12-24 ("scenario test of group 10"), build `20261224-080454`, point 8, small. The side is told along [0, 0, -1] for the front plane and
[0, -1, 0] for the top, against the server's own rule 2 (front +Z, top +Y). The vector is given, so the sentence is right, but a caller who goes by the rule
reads the side the wrong way round. Bears on S324 and S191 (closed). Local.
Read in the code: `AsmMateIntent.Side` and `SideAtZero` (`AssemblyMath.cs`) print the direction the server resolved for the plane; where its sign comes from
was not traced.
The point's second half stands as it is: a component lying on the top plane, given a distance of 30 and no `flip`, went to y -30. It had no side to keep, and
the result says where it went.
Decided 2026-12-24 by the run, not the owner: taken into group 11, after S326, default model, because one server should not give a plane's normal two ways:
the step probes where the sign comes from and whether other results that name a plane's normal have it; then the side is told along the plane's own normal,
the component's place unchanged.
Test to start from: a block in a new assembly, `asm_mate_add {type:"distance", distanceMm:30}` of its lower face to the top plane, and the same of a side face to
the front plane (fails now: "normal [0, -1, 0]" and "[0, 0, -1]"; expected [0, 1, 0] and [0, 0, 1], the sign of the distance with it).

Probed 2026-12-24, 2023 SP3: every reference plane's normal read from its displayed corners (`CornerPoints`, in order) is opposite to its frame's own
(`IRefPlane.Transform`, row 3): the front, top and right planes, planes offset from each on either side, and two of three points, 11 in a part and 11 in an
assembly. The frame's is the one rule 2 states and `ref_plane` reports.
Cause: `FeatureGeo` (`AssemblyService.cs`), which reads a plane given to a mate or a component pattern, took the normal from the corners. Read in the code: all else that reads
a plane's normal (`ref_plane`, the part patterns, the body tools, a simulation's plane) takes the frame's. With the same wrong normal were an angle mate's side
line, the direction and the mirror plane `asm_pattern` names, and the alignment a symmetric mate of a plane and a face tries first (S254: "the
server's normal of a reference plane can point the other way than the mate's").
Fix: the corners still place the plane, the frame gives the sense (`AsmMath.PlaneNormal`), so all of those are told along the plane's own normal, the sign of the
distance with it. The side kept (S191) and the side at 0 (S324) compare signs before and after, which turn together: no component goes elsewhere
and `flip` means what it did. A symmetric mate of a plane and a face now holds at the first alignment tried; the second try stays, but no live test
reaches it any more. An angle mate between a plane and a face tells the same turn from the plane's own normal, so its angle reads 180° less the one told before.
Test before: `AssemblyLiveTests.A_distance_mate_s_side_is_told_along_the_reference_plane_s_own_normal` (new; a cube's face 30 mm from the top plane, above and
below it, the front, the right, a flipped `ref_plane` offset, a tilted plane, and the top plane of a component turned 90° about z; then a mirror about the top)
failed on all seven: "top, 30 along [0, 1, 0]: a (...) at -30 mm along the normal of b (plane 'Top Plane') [0, -1, 0]", the front "[0, 0, -1]".
Tests after: it passes, every cube where it was inserted; 20 other live tests of mates, mirrors and patterns, S191's, S324's and S254's among them, 20/20, after
`Symmetric_mate_takes_the_planes_of_two_components_whichever_way_they_face` was changed to expect no second try; unit tests 760/760 (one new);
`check_repo` ok; `--check-catalog` ok (165 tools, 247.0 KB), no description changed; `docs/solidworks-api-notes.md` has the probe.
Made stricter: nothing.
Decided 2026-12-24 by the run, not the owner: the normal is mended where it is read, not where the side is told, because the same reading gives the angle's side, the
pattern's direction, the mirror's plane and the symmetric alignment, and mended in the sentence alone these would still go against rule 2.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S328 - Small faults beside right results: `doc_pack`'s empty folder, `model_mass` with no material, an open chain counted 0 open, folders listed as kept - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Sorted out of the entry of 2026-12-24 ("scenario test of group 10"), build `20261224-080454`, points 4 to 7. (a) Point 4: `doc_pack` into the Windows temp folder is refused,
"No file was written", which is true, but the target folder it made is left behind, empty (S176, closed). (b) Point 5: `model_mass` of a part with no material
gives `massKg` at `densityKgM3` 1000 with no warning; the words S261 (closed) added are in `model_info` only. (c) Point 6: for an open chain of lines
`sketch_add`, `sketch_delete`, `sketch_info` and `sketch_finish` give `contours` `status: "invalid"`, `openContours: 0`, `problem: "WrongOpen"`, where
`sketch_finish`'s refusal (S314, closed) says "1 open contour" of the same sketch. (d) Point 7: `feature_delete {dryRun}` of an inserted part's feature lists
its own ten folders (`Surface Bodies1`, `Planes1___EndTag___` ...) under `keptAbsorbed`; the real delete of a Mirror Part's feature removed the same ten (S157,
closed), that of the inserted one was not run. Bears on S85 (Open, the same list wrong of a sketch). Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, after S327, Sonnet, one step, because they are small and a build is made anyway: (a) a folder
the call made is removed when it refuses, one that was there stays; (b) `model_mass` says what `model_info` says; (c) `openContours` counts the open chain, as
the refusal does; (d) probed first, whether the real delete of an inserted part's feature removes the folders, as a Mirror Part's did: if so they are not
listed as kept.
Test to start from: (a) `doc_pack` of an assembly of one part into a new folder under the temp folder (fails now: the folder is there, empty); (b) `model_mass` of
a new cube (fails now: no warning); (c) three sides of a rectangle, `sketch_info` (fails now: `openContours: 0`); (d) `part_derive {kind:"insert"}` of a cube into
a new part, then `feature_delete {dryRun:true}` of its feature (fails now: ten folders under `keptAbsorbed`).
Probed 2026-12-24, 2023 SP3 (d): the real delete of an inserted part's feature removes all ten folders its dry run listed under `keptAbsorbed`, `deleteAbsorbed`
not given, so none of them was kept.
Cause: (a) `doc_pack` makes the target folder while it checks the path, before any refusal. (b) `model_mass` had its own read of the material, which said only
S30's case. (c) SOLIDWORKS' feature check counts nothing for a sketch it rejects, and the contour read took its figures; `sketch_finish`'s refusal (S314) counts
the sketch's contours. (d) The delete plan listed a feature's own folders as absorbed sketches that stay.
Fix: (a) `PackService` notes which folders were not there before and removes them, when empty, if the call fails; a folder that was there is not touched
(`PathPolicy.ForWrite` takes `create: false` to check a path without making its folder). (b) `model_mass` uses `model_info`'s own check
(`InspectService.CheckMaterial`), for the document and for a `body` that has no material of its own nor the part's. (c) `SketchContourState.Count`, which the
refusal uses, gives `closedContours` and `openContours` wherever an open contour is there, so such a sketch reads "open" or "mixed", not "invalid"; a sketch that
only crosses itself reads as before. (d) The plan takes a feature's folders as going with it: the dry run lists them under `removed`, as the real call does.
Test before (all four new, each failed): `A_refused_pack_leaves_no_folder_it_made_and_touches_none_that_was_there` "the folder the call made is still there:
(...)\s328_made"; `Model_mass_says_that_no_material_is_set_as_model_info_does` "Not found: \"No material is set: the mass assumes a density of (...)\"" in an empty
collection; `An_open_chain_is_counted_as_one_open_contour_by_every_sketch_read` "Expected: \"open, 0 closed, 1 open\", Actual: \"invalid, 0 closed, 0 open\"";
`A_dry_run_of_an_inserted_part_s_delete_lists_as_kept_only_what_the_delete_leaves` the ten folders under kept, "kept:" empty after the real delete.
Tests after: the four pass; live, `doc_pack` 9/9, mass and material 7/7, sketch contours 17/17 in one run (all but S64 f, below) and 15/15 after the gate and that
test were set right, `feature_delete` and the weldment member 22/22; unit tests 760/760; `check_repo` ok; no description changed.
`Regions_count_the_sketchs_own_closed_regions_on_a_face_as_on_a_plane` (S64 f) expected `closedContours` 0 of a hexagon with a line across it, and now expects
"mixed", 1 and 1, as the refusal would count it.
Made stricter: nothing. What a feature takes as a profile is unchanged: extrude, revolve, loft, planar surface and base flange go by the feature check's own count
(`ContourStatus.ProfileContours`, not sent), so a rectangle beside a loose line is refused as before.
Met and left alone (S330), on the code before this fix too: after `model_mass {body}` of a part with no material, `material_set` on that part fails, "SOLIDWORKS did not
apply 'AISI 1020' (...) the material of 'Default' reads '(none)'"; it holds after `model_mass` of the whole part, `body_list` or `model_info`. The test of (b)
sets the material on a second part.
Decided 2026-12-24 by the run, not the owner: `closedContours` counts beside an open contour too, because the refusal's "1 open contour beside 1 closed" is that
count and a count of 0 closed beside a closed rectangle is not true; and the features keep going by the check's count, because nothing asked for a sketch they
refused to be tried.
Decided 2026-12-24 by the run, not the owner: the folders are listed under the dry run's `removed`, not only dropped from `keptAbsorbed`, because a dry run lists
what the delete removes.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S329 - `feature_pattern_linear` refuses a cut's pattern whose copies overlap and run off the edge, though the copies on the block cut - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Met in the run of 2026-11-27, group 11, beside S326. A cut 10 wide in a block, `feature_pattern_linear` of it, five at 5 mm in +x towards the block's edge and past it:
refused and rolled back, "along the requested direction the pattern produced nothing usable; only the opposite direction does", though by geometry the copies on
the block cut 500 mm³. The same before S326's fix.
Read in the code, not probed: the sense is proven by the pattern's own faces, and there it has none, as the copies hide each other's and the last ones are off
the body. Bears on S326 (`ChangedNothing`, which tells a hidden copy from an empty one) and S125. Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, after S328, default model, because it is a right call refused, in the group's files, and the
means to tell it stands since S326: the sense is proven by where material changed when no face tells it, and a pattern that forms nothing the asked way
stays refused.
Test to start from: the block and the cut above (fails now: refused; expected 500 mm³ removed, the places that formed nothing named).

Worked out by hand for a block 100 long (x -50 to 50), the cut x 30 to 40, 10 wide and 5 deep: place 2 (35 to 45) and place 3 (40 to 50) remove 250 mm³ each,
place 4 (45 to 55) finds its part of the block cut away already, place 5 (50 to 60) is off it: 500 mm³, as the item says, by two copies.
Probed 2026-12-24, 2023 SP3: such a pattern has no faces at all, as every face its copies leave is the seed's, grown. So it was refused before its sense was
looked at ("was created but has no faces, so it changed no geometry", not true), made the other way, found reversed, and refused with the item's text.
The same was refused, or worse, for:
- cuts that join up from edge to edge: ten 10 wide at 10 mm, one groove over the block (-4500), toward +x, toward -x or along an edge; a whole top face by a grid.
- a boss run into a wall of its own section (the item's layout: 500 by places 2 and 3). A boss past the block's edge was right: its last copy hangs over, with an end face.
- a grid, reported `ok` while wrong: two such grooves toward -x from the right edge, 10 x 2, removed 500 mm³ of 9500. SOLIDWORKS' own sense put every copy but the
  second row's first off the block, and that one's side walls lie where each other copy of its row would have its own, which passed for the sense asked.
Cause: the sense was proven by the pattern's own faces only, and a pattern without any was taken to have changed nothing.
Fix: `feature_pattern_linear` no longer asks for faces, only for a changed volume or face count. Where the faces leave the sense open, each sense's copies are laid
on the body with S326's test (a point of the seed's faces there now, on no face before, on no earlier copy), and the sense that covers what changed is the
one that ran (`MaterialTraces`, `SenseByMaterial`). A direction whose copies changed nothing is tried the other way, as S41 made it; a face the direction does
not move proves its sense no more. The places that formed nothing are named as S326 names them, and a check says "no instance left a face of its own: the
direction's sense is told by where material changed". The warnings that the faces were not found and that the copies merge stay, as they are true.
Two seeds a multiple of the spacing apart can cover the same material both ways (cuts at 0 and 40, four at 10 mm: seen to pass the wrong way, 1500 for 3000,
in the first form of this fix). Then the flag tells it along a model axis, as SOLIDWORKS runs a standard plane's normal + (S165); along a reference the other
way is tried, and when that one is proven the wrong one the first is made again.
Test before (live, new in `PartFeatureLiveTests`): `Linear_pattern_of_overlapping_cuts_that_run_off_the_edge_is_made_the_requested_way`: "along the requested
direction the pattern produced nothing usable; only the opposite direction does. Rolled back: deleted LPattern2."; now -500, "-250 mm³ (2 of 4 instance(s); places
4, 5 formed nothing and are left out)", and the same toward -x. `Linear_pattern_grid_whose_rows_run_off_the_edge_runs_the_requested_way`: "Expected: -9500, Actual:
-500". `Linear_pattern_whose_copies_join_from_edge_to_edge_or_wall_to_wall_is_made_and_the_wrong_way_refused` failed on a text it no longer checks; its groove was
seen refused in the probe, its two seeds go wrong in the fix's first form, and its wall was not run on the code before.
Tests after: these 3/3; with every other linear, circular and mirror test, S125's, S156's, S166's, S167's, S41's, S217's and S326's among them, the curve and fill
patterns, a rib's pattern of its own pattern and a boss's mirror deleted, 39/39 live; unit tests 760/760; the LiveTests project offline 124/124, with the new
`FeatureManagementLogicTests.A_patterns_sense_told_by_material_is_the_one_asked_unless_another_covers_clearly_more`; `check_repo` ok. No tool description changed.
Made stricter: a grid's direction is not proven by a face it does not move, where the bodies could be read; a pattern that forms nothing the asked way is refused as
before, one with no faces now with "changed neither volume nor faces".
Known gaps: where the bodies can't be read (over 2000 faces, a seed of over 200 or with none of its own) the sense is told by faces alone, as before. Two seeds that
fit both ways along a reference, with no sign given, stay refused, the message saying so. A pattern made twice over takes longer: 10 x 6 toward -x and -z, 22 s.
Met beside it, not fixed here (S331): along a direction of more than 8 places only some are looked at (`GridSample`), and those not looked at count as formed, so the
volume per instance is wrong when they formed nothing: one copy of a 10 x 2 grid on the block read "-100 mm³ (5 of 19 instance(s) ...)" for its 500.
Decided 2026-12-24 by the run, not the owner: the grid that ran the wrong way is mended here too, because it is the same missing proof, and it was reported `ok`.
Decided 2026-12-24 by the run, not the owner: where the material fits both senses the flag decides along a model axis, and nothing is guessed along a reference,
because a pattern run the wrong way and reported `ok` is worse than one refused.
Decided 2026-12-24 by the run, not the owner: the circular pattern and the mirror still ask for faces, because no case of theirs was met (a half groove mirrored
to a whole one has faces and passes).
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S330 - `material_set` fails on a part with no material once `model_mass {body}` has read one of its bodies - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Met in the run of 2026-11-27, group 11, beside S328, and on the code before it too. After `model_mass {body}` of a part with no material, `material_set` on that
part fails: "SOLIDWORKS did not apply 'AISI 1020' (...) the material of 'Default' reads '(none)'". It holds after `model_mass` of the whole part, `body_list`
or `model_info`. A right call refused because of a read made before it. Cause not known: what the body's reading leaves behind, or what the others put
right. Bears on S328 (b) and S192 (d) (the same tool, Open). Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, after S329, default model, because a read that makes the next write fail misleads the caller
and the files are this group's: the step probes what the body's reading leaves, then mends the read, or the write where the read can't be.
Test to start from: a new cube, `model_mass` of its body, then `material_set` "AISI 1020" (fails now with the message above).

Probed 2026-12-24, 2023 SP3. `IMassProperty2.SelectedItems`, by which `model_mass` is restricted to a body, selects that body in the document and leaves it
selected (it takes the place of what the user had selected). With a body selected `SetMaterialPropertyName2` gives the material to the body, by "" and by the
configuration's name alike: the part reads none, the body 'AISI 1020', the density 7900. So the call called refused had changed the model. A body the user
selected in the window does the same; a face, an edge, a feature or a plane does not. A new mass object or releasing the old one does not help; an empty
selection or a rebuild does. `AddBodies` (the older `IMassProperty`), the body's own mass and its material name select nothing.
Of the other reads, `model_mass` of the whole part, `body_list`, `model_measure` and `model_check` with a body leave nothing; `model_mass` of a body twice, or of
two bodies in turn, is as once.
Fix, both ends: `model_mass {body}` runs with the selection handling `model_measure` has (`WithSelection`), so nothing stays selected; and every write of a part's
material (`material_set`, its rollback, a configuration table's) suspends the selection for the call (`SetMaterialName`), so the part gets it whatever the
user has selected, and their selection is back after it. The mass those two tools check the density by is read the same way: with a body selected it counted
that body alone (0.0316 kg for 0.9796 in the new test). The check that the material reads back is as it was, so a set SOLIDWORKS refused is still told.
Test before (live, new in `PropertiesLiveTests`): `Material_set_applies_after_every_read_of_a_body` "model_mass {body}: SOLIDWORKS did not apply 'AISI 1020' from
'SOLIDWORKS Materials': the material of 'Default' reads '(none)'. | model_mass {body} twice: (the same)", the other four reads right.
`Material_set_goes_to_the_part_with_a_body_selected` (two bodies, one selected as the user would), with the read mended and the write not: the same message.
Tests after: these 2/2, the second also setting an unknown name under a selected body, which sets nothing on part or body; with the other mass, material,
configuration table and material library tests 19/19 live; unit tests 760/760; `check_repo` ok. S328's test sets the material on the part it read again, not on a
second one. No tool description changed. The byte order mark at the head of `PropertiesLiveTests.cs` is gone.
Made stricter: `model_mass {body}` answers USER_BUSY while the user is in a SOLIDWORKS command, as `model_measure` does, because its selection would land there.
Known gap: a body that got the material by a refused call of an older build keeps it as its own, and nothing says so; the part's next `material_set` leaves it.
The custom library's simulation test, known to fail on this machine by itself, was not run.
Met beside it, not fixed here (S332): the other reads of a document's mass count only the body the user has selected.
Decided 2026-12-24 by the run, not the owner: the write is mended as well as the read, because a body selected by the user gave the same false refusal and changed
the model under it.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S331 - A pattern of more than 8 places along a direction counts the places it did not look at as formed, so its volume per instance is wrong - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Met in the run of 2026-11-27, group 11, beside S329. Along a direction of more than 8 places only some are looked at (`GridSample`), and those not looked at count as
formed. One copy of a 10 x 2 grid on the block, the others off it, read "-100 mm³ (5 of 19 instance(s) ...)" for the 500 that one removed. Bears on S125,
S167 (closed) and S326 (the places that formed nothing), and on `dimension_set`'s check of an existing pattern, which takes the same places. Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, after S330, Sonnet, because it is S326's fault in a longer pattern and the files are open: where
a place looked at formed nothing and others were not looked at, the rest are looked at too as far as the point limits allow, else the line gives the
volume over all instances and none per instance, saying how many were looked at. No sampled place is called formed unseen.
Test to start from: a grid 10 x 2 of a cut in a block, one copy of the 19 on it (fails now: "5 of 19 instance(s)"; expected 1 of 19, or no volume per instance).

Cause: a pattern's places were looked at for what formed nothing by the sample that tells its sense (`GridSample`, `Sample`: the first four, the middle and the
last three of a direction of more than 8), and linear patterns only where a sampled face was missing. The rest counted as formed.
Fix: `EmptyInstances` (`feature_pattern_linear`, `dimension_set` on a pattern) and the circular pattern look at every place, up to 2500; the sense and the
position and area lines keep their sample. The faces missing are found without a COM call, so a healthy pattern does no more work in SOLIDWORKS, and a copy
is compared with an earlier one's seed faces only inside their box. Where the point limits don't reach every copy with a face missing (more than 30000 / 12
per seed face, at least 64 always), or past 2500 places (then the sample), the line gives "volume change X mm³ over N instance(s), none given per instance:
only K of them were looked at", with the empty places found.
Test before (live, new in `PartFeatureLiveTests`):
`Linear_pattern_of_more_than_8_places_counts_no_place_it_did_not_look_at_as_formed`: the grid, "volume change per instance -100 mm³ (5 of 19 instance(s)
...)"; now "-500 mm³ (1 of 19 instance(s); places (2, 1), ...)". Its second case, a row of ten whose place 5 is put in a deeper pocket by `dimension_set`, had
no warning (seen with the grid's assert off); now "instance(s) (5, 1) formed nothing".
`Circular_pattern_of_more_than_8_copies_counts_no_copy_it_did_not_look_at_as_formed`: "-39.273 mm³ (11 instance(s))"; now "-48 mm³ (9 of 11 instance(s); 2
formed nothing and are left out)".
Tests after: these 2/2; with every other linear, circular, mirror, curve and fill test, S125's, S156's, S166's, S167's, S41's, S217's, S326's and S329's
among them, `dimension_set`'s of a pattern, a rib's pattern of its own pattern and a boss's mirror deleted, 41/41 live; unit tests 760/760; the LiveTests
project offline 124/124 (the new line's wording added to S167's); `check_repo` ok. No tool description changed.
Timed, 2023 SP3, a 20 x 10 grid: of holes, 4.5 s before and after; of cuts that overlap along a row, 4.4 s before, 2.3 s after (the box).
Made stricter: nothing.
Known gaps: a pattern of over 600 new faces has no position checked and no place looked at, as before (the check line says "instance positions not checked"),
and its volume per instance is still over all. The area and not-found lines of a large pattern stay over the sample. The "only K of them were looked at"
wording is proven by a unit test of the line only: no live case reaches the limits.
Decided 2026-12-24 by the run, not the owner: every place is looked at, not only where a sampled one formed nothing, because a row whose sampled places all
formed can have an empty one among the rest, and the looking costs nothing in SOLIDWORKS where every face is found.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S332 - A document's mass counts only the body the user has selected: `model_info` gives it as the part's, `model_mass` refuses - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Met in the run of 2026-11-27, group 11, beside S330, probed on 2023 SP3. With one solid body of several selected in the window, `CreateMassProperty2` counts that
body alone (a face, an edge, a feature, a plane or all the bodies selected: the whole part). A part of 1000 and 4000 mm³, the second selected: `model_info`
gives volume 5000 and mass 0.004 kg for 0.005, with no warning, a result `ok` while wrong; `model_mass` is refused, "The mass properties report 4000 mm³, but the
solid bodies hold 5000 mm³". Read in the code, not run: `model_compare`, `model_cost`, the BOM's mass, `hardware_part`, `part_derive` and the
simulation's mass read it the same way. The object made while the selection is suspended counts the whole document, read after the resume too: S330 did so for
`material_set` and the configuration tables (`PropertiesService.MassProps`). Bears on S330 (Waiting). Local.
Decided 2026-12-24 by the run, not the owner: filed for group 11, after S331, Sonnet, because `model_info` is `ok` while wrong and the fix is known: one shared
helper that makes the object with the selection suspended, used wherever the whole document's mass is read, `model_mass {body}` left as it is.
Test to start from: a part of two bodies, one selected (`TestHooks.SelectionAsync`), `model_info` and `model_mass` (fails now: mass 0.004 for 0.005; refused).

Met and fixed 2026-12-24. Cause: `CreateMassProperty2` counts only a selected body, and in an assembly only a selected component (the same fault, `model_mass`
of two instances of a part with one selected gave 0.008 kg for 0.016, `ok` with no warning). Fix: one helper, `SwExt.MassProps` (`Com/SwExt.cs`, S330's moved
there), makes the object with the selection suspended and resumes it, in kg and m. Changed to it, every read of a document's mass: `model_info`, `model_mass` of
the whole part or assembly, `material_set` and the configuration tables (as before), `model_compare`, `model_cost`, the BOM's mass, `dimension_set`'s assembly
volume (`FeatureManagementService.MassVolume`), `hardware_part`, the simulation's gravity mass (both places), `part_derive`'s file volume.
No change needed: the readers of one body's own mass (`IBody2.GetMassProperties`: `Snapshot`, `model_info`'s and `body_list`'s bodies, weldment, top-down), which
do not look at the selection; `model_mass {body}` (`SelectedItems` and `AddBodies`, inside `WithSelection`) as S330 left it, a second suspension there being
why it keeps its own call.
Test before (live, new): `PropertiesLiveTests.The_parts_mass_counts_every_body_with_one_selected` "model_info: mass 0,004 kg for 0,124 | model_mass: The mass
properties report 4000 mm³, but the solid bodies hold 124000 mm³ (visible) / 124000 mm³ (all)."; `AssemblyLiveTests.The_assemblys_mass_counts_every_component_with_one_selected`
"Expected: 0,016 Actual: 0,008". Tests after: these 2/2, the selection the same after the read; 24/24 more live tests of the mass, cost, compare, BOM, hardware,
table, material, derive and gravity paths; unit tests 760/760; `check_repo` and `--check-catalog` ok. No tool description changed. The test hook that selects a
body also selects a component.
Not tested live with something selected: the readers other than `model_info`, `model_mass`, `material_set` and the tables, which share the helper.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S182 - No tool moves a feature in the tree - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Sorted out of the entry of 2026-11-29 ("two leftovers of a mirrored end tab", point 1), build
`20261127-085502`. A cut appended after a part's one mirror had to go before it, so the mirror would take
it. `vba_run` with `swDoc.Extension.ReorderFeature("<cut>", "<mirror>", 1)` returned `False`,
and with locations `0` and `2` too; the feature list read back unchanged. The cut's sketch sat
on the end face and converted two edges of a feature before the mirror. Workaround: a second
mirror of the cut alone, 1 call, both copies verified; the proper route (delete, roll back,
redraw) about 8 calls.

Proposed by the session: `feature_reorder {feature, before|after}` that reports why SOLIDWORKS
refuses (a reference to a later face the likely cause). Local, a new tool. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 8: a probe of `ReorderFeature`, then a new tool `feature_reorder {feature, before|after}` (`## Run 2026-11-27`).

Probed 2026-12-24 on 2023 SP3. Cause of the `False`: `swMoveLocation_e` is to the end 1, before 2, after 3, to the top 4, into a folder 5; 0 is none and 1
takes no target, so only the session's `2` asked for the move, and that one works: a cut before a body mirror, `True`, the volume 239500 to 239000 mm³, with no
selection and no rebuild call. Two edges converted from a feature before the mirror do not stop it. It is refused when the feature or its sketch has a feature it
would pass as a parent: a sketch on a face the mirror made has the mirror as parent (`GetParents`), the likely state of that part (not proven, the part was not
at hand). The answer itself proves nothing: `False` for a move that was made and took the edge off a fillet (error 51), `True` for a cut that landed after the
folder of its target. A move leaves no undo step, in an undo object either. A cut before a mirror of features is not taken by it, only by a body mirror.
In `docs/solidworks-api-notes.md`.
Fix: a new tool `feature_reorder {feature, before|after}` (`FeatureManagementService.ReorderAsync`, the order's rules in `FeatureOrder.cs`). The order is read
back from the tree; the result gives the feature's place now and before, the one after it, the target's folder when it went into it, the volume change and the
rebuild errors (S312's reading). A refusal names the parent or child in the way and the sketch it goes through, the tree as it was. A move that breaks a feature,
or lands elsewhere, is moved back by the reverse move, checked by the tree and the errors. Already there: `unchanged`. Refused with the reason: a folder, an
absorbed sketch (its owner named), a standard plane, the origin, an open sketch, a rollback bar not at the end, an assembly or a drawing. `doc_undo` refuses after
a move, as after a rename.
Test before (new in `FeatureManagementLiveTests`): no tool, "'FeatureManagementService' does not contain a definition for 'ReorderAsync'" (CS1061).
Tests after: `Reorder_of_a_cut_before_a_body_mirror_makes_the_mirror_take_it`, `Reorder_that_a_parent_or_child_stands_in_the_way_of_is_refused_naming_it`,
`Reorder_that_breaks_a_feature_is_moved_back`, `Reorder_goes_into_the_target_s_folder_and_refuses_what_has_no_place_in_the_history`, `Reorder_takes_parts_only`,
5/5 live, with the 7 of `feature_rollback` 12/12; `FeatureOrderTests` 8/8, unit tests 768/768; `ContractTests` 10/10; `check_repo` and `--check-catalog` ok (166
tools, 247.9 KB). `docs/tools.md`, README, CHANGELOG, `docs/DESIGN.md` and the skill have the tool; `doc_undo`'s description names a reorder.
Known gaps: the move back from a wrong place shares its code with the one after a broken feature, but no live case reached it: the one seen has the feature
in its place already, which the tool now leaves alone. With several configurations the errors and the volume are read in the active one, and a warning says so.
Decided 2026-12-24 by the run, not the owner: parts only, as `feature_rollback`, because an assembly's order is of components and mates, which have other calls.
Decided 2026-12-24 by the run, not the owner: a move that breaks a feature is moved back, not told, because `dimension_set` sets back too; a new warning is told.
Decided 2026-12-24 by the run, not the owner: refused with the rollback bar not at the end, because SOLIDWORKS makes the move but builds nothing below the bar,
so a broken feature there would go untold.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S333 - S65 (s): `config_table` takes no column for a global variable - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

S65 (s), split out of S65 (which stays Open) in the run of 2026-11-27, group 11. A bore set per configuration (five values) could not be the global the plan
named; the dimension it drives was configured instead, holding a derived radius and not the plan's D. Beside S252 (closed), the same need through `equation_set`.

Probed 2026-12-24 on 2023 SP3 (a bore's diameter driven by a global `D`, three configurations made from the first). `config_table` makes no design table: it
writes each cell through the API with its configuration active. For a global that is S252's `SetEquationAndConfigurationOption(i, text, 1, null)`: 6, 8 and 12 mm
each held, the bore and the volume with them, the first configuration keeping its 10. The design table's header is `$VALUE@D@Equations`:
`IConfigurationManager.GetConfigurationParams` lists it with `'=6mm` for a configuration that is not active, after a reopen too, the document left clean; a row
that is one for all is not listed. `SetConfigurationParams` takes that header only (`D` and `D@equations` return false) and only a bare number (`7` becomes
`"D" = 7`, `7mm` returns false), so it is not used to write. In `docs/solidworks-api-notes.md`.
Cause: `config_table` read every column without a `$` as a dimension.
Fix: a column named by the global (`D`; the design table's `$VALUE@D@equations` and `D@equations` are taken too) in `PropertiesService.ConfigTable.cs`. A number is
written in the unit the global has (mm, deg, or none), text is one number with its unit (`"0.5in"`). After each configuration's rebuild the globals are checked as
`equation_set` checks them: the value, and every dimension driven through other equations (S271); then every value is read again per configuration with the first
one active again. A failure undoes the call, a global that was one equation for all made one again. Read without rows, a global whose value differs is a column,
each configuration's value without activating it; an expression is shown as its text. `doc_undo` refuses after a table that set a global, as after `equation_set`.
Refused before anything changes, each with its reason: a name that is no dimension and no global (the globals listed); a global worked out from an expression
(set the one it uses); an expression in a cell (names `equation_set {configs:'this'}`); a unit of the other kind, or text without a unit for a length; a form
SOLIDWORKS does not take (`5.5deg`, S242); a number for a global without a unit in a document not in mm.
Test before (live, new): `ConfigurationLiveTests.A_table_sets_a_global_variable_per_configuration_and_the_bore_it_drives_follows` (10, 12, 16, 20.5 and 25 mm)
"SolidWorksMcp.Core.SwException : No dimension named 'D'."
Tests after: that test, each bore and volume right, the first configuration active; `A_table_of_globals_reads_back_without_activating_and_refuses_what_a_cell_cannot_hold`,
`A_table_whose_global_gives_a_dimension_a_value_it_cannot_have_is_undone` and `An_assembly_table_sets_a_global_variable_per_configuration`, 4/4; with the other
live tests that call `config_table` or `equation_set` in `ConfigurationLiveTests` and `ContractTests.Tool_catalog_follows_the_conventions` 19/19; unit tests
768/768; `check_repo` and `--check-catalog` ok (166 tools, 247.9 KB). `config_table`'s description names the column, paid for by trimming its own;
`docs/tools.md` regenerated, CHANGELOG and the skill name it.
Not tested live: a document not in mm, a refusal by SOLIDWORKS of the write itself, a global linked to an equations file, `doc_undo` after such a table.
Made stricter: a column without `@` or `$` that is no global is refused as "No dimension or global variable named ...", the document's globals named.
Decided 2026-12-24 by the run, not the owner: the column is the global's bare name, as `equation_set`'s `lhs`, because the tool makes no design table and a
dimension's name always has an `@`; the design table's header is an alias.
Decided 2026-12-24 by the run, not the owner: an expression in a cell is refused, not written, because the table's check is a number per configuration and
`equation_set` already sets and checks an expression in one configuration.
Decided 2026-12-24 by the run, not the owner: a number for a global without a unit is refused in a document not in mm, because it would be read there in the
document's unit while the tool promises mm.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S334 - S185 (b): no tool locks or unlocks a component's external references - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

S185 (b), split out of S185 (which stays Open for (d)) in the run of 2026-11-27, group 11. Sorted out of the entry of 2026-12-03 ("an assembly with in-context
virtual parts re-mated", point 2), build `20261130-090728`. No tool listed a component's external references with their status (S310 lists a feature's and a
sketch's), or locked them: `vba_run` `ModelDoc2.LockAllExternalReferences()` returned `False` on the virtual part, on the assembly and after `ActivateDoc3` of
the part. The user locked them by hand, after which the same move left the part unchanged (S183 (a)).

Probed 2026-12-24 on 2023 SP3. `LockAllExternalReferences` and `UnlockAllExternalReferences` on the part's document, `UpdateExternalFileReferences` with 2 and 3
on its extension and on `IComponent2`: each locks and unlocks every reference of the part (status 3 to 1 and back), the part saved or virtual, in a window or
not, active or not, in a subassembly too, whatever configuration option is given and in all its configurations. On the assembly's document or extension, or a
subassembly's, they do nothing, without an error. A broken reference stays broken; one whose component is suppressed or deleted locks too.
Why `False`: the calls return nothing, and a macro reads the empty result as `False`. On the assembly nothing happened; on the part the lock most likely held,
its status never read. That second half is inferred from the probe, not seen in the session it was found in.
Fix: `asm_component_set {lockExternalRefs: true|false}` (`AssemblyService.References.cs`). It locks or unlocks through the part's document and reads every
reference back: `externalReferences` lists each with its status, held by the component named, `changed` gives the count before and after ("4 external
reference(s): 4 in context → 4 external reference(s): 4 locked"), and a warning names the part's own document as changed and not saved (not for a virtual part, kept in the assembly's
file). Already so: nothing is called or changed. Some broken: the rest is locked, the features that hold the broken ones named in a warning.
Refused, with what the same call had changed put back: a part with no external reference, or with only broken ones; a suppressed or lightweight part, unless
the same call loads it; a subassembly (its parts are named one by one); with `configs:'all'`, as the lock is for all of the part's configurations anyway; a sketch open in the
part; a part the server does not own or opened read-only (`NOT_OWNED`, the hint names `doc_activate {allowEdit:true}`). A virtual part goes by the assembly it stands in.
Test before (live, new, `TopDownLiveTests`): `A_part_with_its_external_references_locked_keeps_its_shape_and_unlocked_follows_again`, a cover made on a box's
side, saved and virtual: "SolidWorksMcp.Core.SwException : Nothing to set."; the same for the other two new ones.
Tests after: that test (the box from 12 to 16 high, a forced rebuild, the locked cover stays 12; unlocked it follows to 20; one `doc_undo` in the assembly takes a
lock back), `Locking_reaches_every_instance_at_any_level_and_lasts_with_the_file` and `A_lock_is_refused_for_what_holds_no_reference_and_for_a_part_that_is_not_the_server_s`,
4/4; S310's two on the statuses and the delete 2/2; the `AssemblyLiveTests` that call `asm_component_set` for each of its other options, and the one on a
component's dimension set through the assembly, 6/6; `ContractTests.Tool_catalog_follows_the_conventions`; unit tests 769/769 (one new); `check_repo` and
`--check-catalog` ok (166 tools, 247.9 KB). `asm_component_set`'s description names the option, paid for by trimming its own; `docs/tools.md` regenerated,
`docs/solidworks-api-notes.md`, DESIGN and CHANGELOG name it.
Known gaps: locked, the shape stays, but a part made on a face still moves with that face, as its place is held by the assembly's own in-place mate; the result
does not say so. Not tested live through the tool: a derived part (its link to the base locks by the same call, probed), a lightweight part, a virtual part in
a subassembly of the user's, a lock put back because a later change of the same call failed.
Decided 2026-12-24 by the run, not the owner: a part with no external reference is refused, for an unlock too, because the caller believes it follows something.
Decided 2026-12-24 by the run, not the owner: a subassembly is refused, not walked through, because SOLIDWORKS' own call does nothing on it and each part is a
file of its own, with its own owner.
Decided 2026-12-24 by the run, not the owner: `NOT_OWNED` for a part the server only loaded with the assembly from a file it did not write, because the lock is
kept in that file.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S186 - No tool saves a virtual component to a file of its own - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Sorted out of the entries of 2026-12-01 ("a vendor STEP assembly imported, one nested part
swapped", points 1 and 5) and 2026-12-03 ("an assembly edited: components deleted", point 7),
build `20261130-090728`. (a) `asm_replace` on a part inside a STEP import's subassembly was refused
`INVALID_ARGUMENT: '<sub>-1/<part>-1' is inside subassembly '<sub>-1'. Hint: Replace it inside
that subassembly, or replace the subassembly.`; the subassembly is virtual, with no document to
open. Workaround, 2 calls, both held: `asm_component_set {suppressed:true}`, then `asm_insert`
at the old part's `originMm` with its rotation as axis and angle, read back within 0.001 mm.
(b) That part asked back to resolved, to save it: `VERIFY_FAILED ... SetSuppression2 returned
2`; it stays suppressed with no file. (c) No tool saves a virtual part to its own file;
`vba_run` `Component2.SaveVirtualComponent(<path>)` did, one call, the component renamed, its
mates kept, a forced rebuild clean.

Proposed by the sessions: a replace of a nested component in place, or an `asm_insert` option
taking another component's transform; a save of a virtual component, as an option of
`asm_component_set` or `doc_save`. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27: (a) and (b) in group 7, `asm_insert {like}` and a probe of resolving a suppressed virtual component; (c) in group 8 (`## Run 2026-11-27`). Decided 2026-12-05 in the plan, not the owner: (c) as `asm_component_set {saveAs}`, because the call acts on one component and `doc_save` acts on documents a virtual component does not have.
(a) and (b) done in the run of 2026-11-27, group 8, split out as S294 (Waiting): an import's parts, theirs, are not virtual but in
memory with no file; a truly virtual part does resolve after a suppress. (c) stays.

(c) done in the run of 2026-11-27, group 11. Probed by the live tests on 2023 SP3: `SaveVirtualComponent` of a virtual part turns every instance of
it into the new file's component (not virtual, named after the file), mates unchanged, and writes neither the assembly's file nor a part outside it.
Fix: `asm_component_set {saveAs: <path>}` (`AssemblyService.SaveAs.cs`). A part is saved by `SaveVirtualComponent`, a subassembly by its document's
`SaveAs3` (S298's way: its own file and the virtual components in it, no other part's). A path without an extension gets `.sldprt` or `.sldasm`.
Read back: the file there, the same number of instances at their places, none virtual, the mates the same (a warning if not). `changed` lists old → new
names of every instance, `savedTo` the file; the new file is the server's; a warning says the assembly is changed and not saved.
Refused before anything changes: a component that is not virtual, a file already at the path, the other extension, a suppressed or lightweight
component, any other change or `configs:'all'` in the same call, a sketch open in it, a virtual component inside a subassembly that is not the
server's or is read-only (`NOT_OWNED`). A failure after the file was written is reported with the file left and the way back (close without saving).
Test before (live, new, `AssemblyStructureLiveTests.A_virtual_part_is_saved_to_a_file_of_its_own_with_its_instances_and_mates`):
"SolidWorksMcp.Core.SwException : Nothing to set."
Tests after: that test (two instances, two mates, the assembly's file and another part's unchanged, a forced rebuild clean, saved and opened again),
`A_virtual_subassembly_and_a_part_inside_one_are_saved_to_files_of_their_own` (a part inside a virtual subassembly, the subassembly with an unsaved
part in it left unwritten, a part inside a saved subassembly of the server's) and `Saving_a_component_out_is_refused_before_anything_changes`, 3/3;
of the code shared, S298's forms saved to a file 4/4 and S334's refusals 1/1; unit tests 769/769; `ContractTests.Tool_catalog_follows_the_conventions`;
`check_repo` and `--check-catalog` ok (166 tools, 247.9 KB). `asm_component_set` has the new option, paid for by trimming `asm_insert`,
`asm_component_move` and `asm_structure`; `asm_component_list` loses one word; `docs/tools.md` regenerated, DESIGN, CHANGELOG and the API notes name it.
Known gaps: not tested: a failure after the save, a lightweight component, a sketch open in the part, an import's part with no file inside the
subassembly saved; mates in a subassembly's own document are not compared.
Decided 2026-12-24 by the run, not the owner: saveAs is the only change of its call, because a save cannot be taken back with the other changes.
Decided 2026-12-24 by the run, not the owner: a path with a file at it is refused, with no overwrite option, the smaller change.
Decided 2026-12-24 by the run, not the owner: every instance goes to the new file and is named, because SOLIDWORKS saves the one document they share.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S335 - S192 (a) and (d): no tool takes away the appearances set over a material's, and `material_set` of the material a part has leaves its appearance gone, reported `ok` - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

S192 (a) and (d), split out of S192 (which stays Open for (e), (f) and (g)) in the run of 2026-11-27, group 11. Sorted out of the entries named there, build
`20261130-090728`: the colors a STEP brings stay over the material's appearance and `appearance_set` only sets a color; after a macro had removed them all,
the material's own was gone too, and `material_set` of the same material left the default color, `ok`.

Probed 2026-12-24 on 2023 SP3 (more in `docs/solidworks-api-notes.md`): a STEP's colors are render materials on the bodies and faces. Removing the part's
takes the material's own, in every configuration, and the same material set again brings its appearance back in the default color, so neither the count nor the
name proves anything. A different material set over one keeps the old one's color (copper shown as steel). In an assembly a component's color is the
assembly's; written through the component's body or face it changes the part.
Fix: `appearance_set {clear:true}` (`PropertiesService.Appearance.cs`) removes what is set over the material's in all display states, on a part, a body or a
face, or a component of an assembly, and puts the material's own back from its library file. It answers `appearancesBefore`, `appearancesAfter`, `removed`,
`materialAppearance` and `shows`, and fails (`VERIFY_FAILED`) when something stays or the part does not show the material's colors. `material_set` puts the
material's appearance back when it is gone or in the previous material's color, says `unchanged: true` when nothing changed, returns `appearance` and
`colorRgb`, and warns of colors set over it, which stay.
For S192 (e) and (f): `RenderMaterials.Read` lists each render material once with its file, colors and entities, `RenderMaterials.Apply` puts a .p2m on the
document or a body, `P2mFile` reads the file.
Tests before (live, new, `VisualsLiveTests`): `Material_set_puts_a_lost_appearance_back_and_says_when_nothing_changed`, with the new step switched off: "its
appearance gone, the same material set: the block shows [153, 158, 180] for [144, 144, 136]"; `Clear_gives_a_step_part_its_material_s_appearance`, the same
way, stopped at the missing warning ("Assert.Contains() Failure: Filter not matched in collection"); there was no `clear` to call.
Tests after: those two, `Clear_takes_every_kind_in_every_display_state_and_keeps_a_body_s_material` (also a part with no material) and
`Clear_takes_a_component_s_color_and_leaves_its_part`, with the material and color tests of `PropertiesLiveTests`, 10/10 on the final code;
`ExportLiveTests.Clear_after_a_step_export_still_gives_the_material_s_colors` 1/1; other callers of the changed code 8/8, and
`Foreign_documents_can_be_read_but_not_changed` (extended); unit tests 772/772 (3 new); `ContractTests` 10/10; `check_repo` and `--check-catalog` ok
(166 tools, 247.9 KB). The descriptions of `appearance_set` and `material_set` changed, paid for by their own text; `docs/tools.md` regenerated,
DESIGN, CHANGELOG and the API notes updated.
Made stricter: `material_set` of another material no longer leaves the previous one's color on the part.
Known gaps: only the active configuration is cleared, the others named in a warning; `material_set` for a configuration that is not active does not look at
the appearance. Not tested: a material without an appearance file (one made by `material_add`), a component with colors on its faces, one inside a
subassembly. The STEP in the test is a file kept with the tests, exported once by the server, since an export spoils the process (S336).
Decided 2026-12-24 by the run, not the owner: the material's appearance is put back from its library file, because taking the material off and setting it again
empties the other configurations' materials.
Decided 2026-12-24 by the run, not the owner: `clear` also takes one body or face, and in an assembly refuses to run without a component, because clearing a
whole assembly was not asked for.
Decided 2026-12-24 by the run, not the owner: `material_set` leaves a color the user set over the material and warns, because removing it is what `clear` is for.
Decided 2026-12-24 by the run, not the owner: where SOLIDWORKS reads the appearance file's decimals cut (S336), its numbers are written from the file and a
check says so, because the part would show black.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S336 - After one STEP export SOLIDWORKS refuses every equation and applies every database material at 1 kg/m³ until it is restarted - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Found by the probes of S335 in the run of 2026-11-27, group 11, on 2023 SP3 with a system set to a decimal comma. In a SOLIDWORKS just started, a
new part took `"W" = 60mm`, `5.5mm` and AISI 1020 at 7900 kg/m³. After one `model_export` to STEP, AP203 there, AP214 next in the same
process, a new part's `material_set` was refused (S72's message, 1 kg/m³) and both equations too (S92's message). Appearance files are read cut at the
decimal point as well: colors, reflectivity and roughness of 0, so a material shows black. An IGES export, an STL export and a STEP import did not
spoil the appearance files; equations and materials were not tried after those. Toggling the separator option, another export and a rebuild did not
cure it; a restart did.
Inferred, not proven: the STEP translator leaves the process's number locale at the user's decimal comma, so text with a decimal point is read up to the
point. It fits S297 and S5 (the older STEP import cutting its numbers) and is one way into S92's state. Whether every case of S92 had an export before it is
not known. Next: read the C runtime's locale in the process before and after an export; try to put it back after `model_export`; until then, a warning in the
result of a STEP export that equations and materials need a restart. Seen on the way: tests that export a STEP leave the state to the tests after them.
Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, as the next step, default model, before S192 (e) and (f), because an export reported `ok` spoils
every equation and material after it, the state S92 and S72 met again and again with no cause known. The step probes at most 40 minutes: which exports (and
imports) bring it on, and whether a call puts it back in the running process without a restart and without changing the user's settings; then the cure after
the export, or, where none is found, a warning in the export's result that says what is spoiled and names the restart. No setting of Windows is changed.
Test to start from: in a SOLIDWORKS just started, a new part with `"W" = 5.5mm` and AISI 1020, a STEP export, then the same on another new part (fails now: both
refused; no word in the export's result).

Probed 2026-12-24, 2023 SP3, by raw API calls on six fresh processes (all in `docs/solidworks-api-notes.md`). Cause, observed: the C runtime's locale in the SOLIDWORKS
process, read from outside and nothing written there, has the decimal point `.` in a fresh one and `,` after a STEP export (AP203 and AP214). No other export
or import tried brings it on; IGES import not tried (S5: it can hang on a dialog), nor AP242. Loading an add-in puts it back at once: Toolbox Library 0.5 s, Toolbox configuration 3 s,
Simulation 7 s; equations, the material and the appearance file then read right, no restart. **It is also what S297 and S5 met**: the older STEP translator
read a 40.5 × 20.5 × 10.5 block right in a fresh process, as 40 × 20 × 10 after a STEP export, and right again after the cure, twice.
Fix: after a STEP export `model_export` and `model_export_all` read the state (`NumberReading.IsCut`: SOLIDWORKS reads one of its own appearance files into an object put on nothing; no
document made or marked changed), and where it is there load and unload the Toolbox Library add-in, or the Toolbox configuration one when the user has the first loaded, and
read again. A check in the result says so. Not put back, or not readable on a system whose separator is not a point: a warning that names what is
spoiled and the restart (`NumberReadingText`). With numbers read right, as on a system with a decimal point, nothing is loaded and nothing said; such a
system was not tried. The equation refusal's hint names a STEP export made outside the server as a way into the state, and a `model_export` to .step as the way out.
Test before (live, new): `ExportLiveTests.A_step_export_leaves_equations_and_materials_as_they_were`, 203 and 214, both: "SOLIDWORKS rejected the equation "W" = 5.5mm, though the
equation is valid: a global variable set to a number. SOLIDWORKS can come to refuse every equation, in a new part too, until it is restarted."
Tests after, live: that test 2/2, twice; `ExportLiveTests.A_state_left_by_the_user_s_own_step_export_is_put_back_by_the_next_one` (new: a raw export, the refusal, the cure, and
again with the user's Toolbox Library loaded, which stays loaded) 1/1, twice; other `ExportLiveTests` 7/7; `AssemblyLiveTests` that export a STEP 7/7 (two now assert the state after an
assembly's export and after `model_export_all`), `VisualsLiveTests`, `RecognitionLiveTests` and `FaceEditLiveTests` on an imported STEP all passed. One failed first on Double2, with S158's
values, also alone on a fresh SOLIDWORKS, and passed on the second run there, as S158 records. Unit tests 781/781 (9 new cases); `ContractTests` 10/10; `check_repo`, `--check-catalog` ok (166 tools,
247.9 KB, no description changed).
Changed in tests: S335's appearance test and S297's and S5's import tests now bring the state on by a raw export, as `model_export` no longer leaves it.
Known gaps: a STEP export made in SOLIDWORKS' own window or by `vba_run` still leaves the state until the next `model_export` to STEP; `sheetmetal_export_flat` not probed; a SOLIDWORKS without
Toolbox gets the warning; the failed cure's warning is held by unit tests only.
Decided 2026-12-24 by the run, not the owner: an add-in of SOLIDWORKS' own is loaded for half a second in the user's session, because it is the only call found that holds every time and it leaves
no setting, document or add-in changed; an add-in the user has loaded is never unloaded.
Decided 2026-12-24 by the run, not the owner: `model_export_all` puts the state back after each STEP, not once at the end, because the documents it opens in between would be read in the state.
Decided 2026-12-24 by the run, not the owner: the C runtime's locale is read from outside in the probe only, never by the server, which uses SOLIDWORKS' API.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S337 - The state that cuts numbers at the decimal point is put back after a `model_export` only: an equation, a material or an older STEP import that meets it still fails or reads wrong - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Sorted out of S336's probe in the run of 2026-11-27, group 11. S336 puts the state back after the server's own STEP export. Left by a STEP export in SOLIDWORKS' window or by
`vba_run`, or by a cause not known (S92 (c)), it is met by `equation_set`, `equation_list` (wrong values, a warning), `material_set` (1 kg/m³, refused) and `doc_open` of a STEP
by the older translator (S5, S297: 40.5 read as 40), which still name a restart, though half a second's cure is known. Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, after S336, default model, because the cure is there and S92 is the state sessions met most often: where one of
these tools meets the sign of the state (its own reading, as today, no reading added to a call that goes well), it runs `NumberReading.PutBack` once and does its work once
more, and says so in the result; still there, today's refusal or warning stays. `doc_open` of a STEP or IGES by the older translator reads the state before the import.
Test to start from: a raw STEP export (`TestHooks.StepExportRawAsync`), then `equation_set` of `"W" = 5.5mm`, `equation_list` of a part with `60.4mm`, `material_set` AISI 1020 and the
older import of a 40.5 mm block, each in the state (fails now: refused, 60, refused, 40).

Probed 2026-12-24, 2023 SP3 (in `docs/solidworks-api-notes.md`). In the state `60.4mm` reads 60 and a row from others 0; put back, the same rows read right at once, with no
rebuild, the document not marked changed and its update stamp the same, so a call that only reads can cure too. A rebuild in the state, forced too, left the model as it was.
With no document open nothing found reads the state. An IGES, Parasolid or ACIS file is read right in it.
Fix: a call gets one cure (`NumberCure`; `NumberReading.PutBackFor`), run only where its own reading of before shows the sign.
- `equation_set`: a misread row found before the first write, a refused row or a failed check. The reading is put back, what was written is undone (in that order: in the
  state the old texts are refused too), and the call is done once more. A warning says so.
- `config_table` with a global: the same, the call undone first; a check says so. `dimension_set` and `equation_delete` write no equation and judge no value: unchanged.
- `equation_list`: the rows are read once more; a warning says so. `material_set`: a density that does not match, the material set again; a check says so.
- `doc_open` of a STEP by the older translator reads the state before the import. With no document open it puts the reading back unread, only on a system whose separator is
  not a point, and reads it by the import. The warning of cut numbers now comes only where they are not known to read right; the message says what was put back.
Not cured, today's refusal or warning stays; the refusal's hint no longer names a `model_export`, but says that the state was looked for first.
A call that goes well reads nothing more; one that fails reads one appearance file. The older import reads one more, or loads the add-in (0.5 s) with no document open.
Test before (live, new, `ExportLiveTests`, the state brought on by a raw STEP export before each call): `Equation_set_puts_the_number_reading_back_and_takes_the_equation`: "SOLIDWORKS rejected the
equation "W" = 5.5mm, though the equation is valid"; `Equation_list_puts_…`: 60 and 0 for 60.4 and 30.2; `Material_set_puts_…`: "the mass properties give 1 kg/m³, the database 7900 kg/m³";
`Config_table_puts_…`: "In 'Short' SOLIDWORKS rejected the equation "g" = 5.5mm"; `The_older_step_import_puts_the_number_reading_back_first`, with a document open and with none: 8000 mm³,
40 x 10 x 20 for 40.5 x 10.5 x 20.5; `A_wrong_equation_keeps_its_own_hint_in_the_state_and_out_of_it`: the state still there after the refusal.
Tests after, live: these 7/7, with `Where_the_number_reading_can_not_be_put_back_the_restart_is_named_as_before` (new: no add-in to load, every tool as before) 1/1; an assembly's STEP with a turned
shaft 1/1; the tests that call the changed code 73/73 (Properties, Configuration, Export, Assembly, Visuals, FeatureManagement and others), of which
`A_step_assembly_s_parts_are_the_server_s_when_imported_and_when_opened_again` failed twice on Double2 (S158) and then passed. Unit tests 788/788 (7 new cases); `ContractTests` 10/10; `check_repo`,
`--check-catalog` ok (166 tools, 247.9 KB, no description changed).
Changed in tests: S336's test of the user's own export no longer expects the refusal, which is now cured; the assembly test of S52 and S5, which held a shaft of 3 surface bodies with its turn lost
and the warning, now holds a solid with its turn and no warning, and has a new name.
Known gaps: `config_table` with `$MATERIAL`, and `material_set` where the density is not checked (another configuration, no solid), apply 1 kg/m³ in the state with no sign; a body's own material
in the state, an assembly's equations and a system with a decimal point were not tried; a state with another cause is refused as before.
Met on the way, not fixed here: in the state SOLIDWORKS writes IGES, a text STL and AMF with decimal commas (raw exports), files other programs refuse, so a `model_export` of these after the user's own
STEP export is likely wrong too. `equation_set {configs:'this'}` in a part of one configuration is refused by SOLIDWORKS (-1) in a good process, and the message blames this state.
Decided 2026-12-24 by the run, not the owner: `doc_open` does it for the older STEP translator only, not for IGES as the decision above says, because an IGES was read right in the state.
Decided 2026-12-24 by the run, not the owner: `material_set` sets the material again without taking the first one back, because the same set writes over it, and clearing a part's material can take it from
its other configurations too (S335).
Decided 2026-12-24 by the run, not the owner: a warning for the equation tools and a check for `material_set` and `config_table`, because only the latter two have checks for the call as a whole.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S338 - In the state a STEP export outside the server leaves, an IGES, a text STL, a 3MF or an AMF is written with decimal commas - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Met by S337's probe in the run of 2026-11-27, group 11, by raw exports: in the state of S336, brought on by a STEP export in SOLIDWORKS' window or by a macro, SOLIDWORKS writes these
files with a comma for the decimal point, which other programs refuse or read wrong (S5's refused IGES fits one). `model_export` and `model_export_all` most likely report such a file
`ok`: not tried through the tools. Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, one step with S339, Sonnet, because the cure is there (`NumberReading`) and the file would be reported `ok`: the state
is read before an export of a kind that writes numbers as text, and put back, said in a check.
Test to start from: a raw STEP export, then `model_export` of a 40.5 mm block to IGES, text STL and AMF; the file's numbers hold no decimal comma (expected to fail now: they do).

Probed 2026-12-24, 2023 SP3, the state brought on by a raw STEP export, each file read (in `docs/solidworks-api-notes.md`). With commas: IGES,
a text STL, AMF and **3MF** (not named above: `<x>-20,25</x>`-like numbers in the model XML), from `model_export` too. With points: x_t, SAT, a
drawing's DXF and PDF. AMF and PLY are no `model_export` format; VRML was not exported (it can hang). A raw PLY export raised RPC_E_SERVERFAULT
once, not looked into, as no tool writes PLY.
Cause: S336's: SOLIDWORKS writes numbers with the C runtime's decimal point, and `ExportFileCheck` reads the header and, of a text STL, only the
vertices it can parse, so the file was reported `ok`.
Fix: before an IGES, a 3MF or a text STL `ExportService.ExportDoc` (so `model_export_all` and the release package too) runs `NumberReading.BeforeWrite`:
S336's reading of one appearance file and, only where it is cut, the add-in loaded and unloaded. A check in the result says so; where it stays, a
warning says that the file holds decimal commas and names the restart. Numbers read right: nothing loaded, nothing said.
Test before (live, new): `ExportLiveTests.An_export_that_writes_numbers_as_text_puts_the_number_reading_back_first`: "Assert.Contains() Failure:
Sub-string not found", the IGES of a 40.5 x 10.5 x 20.5 block holding no "20.25,".
Tests after, live: that test 1/1 (IGES, text STL, 3MF, each in the state and again in a good process, and with no add-in to load); the batch below.
Unit tests 791/791 (3 new cases); `ContractTests` 10/10; `check_repo`, `--check-catalog` ok (166 tools, 247.9 KB, no description changed).
Made stricter: `model_export` no longer writes such a file without a word.
Known gaps: `sheetmetal_export_flat`'s DXF was not read in the state (a drawing's DXF holds points); `model_export_all` and the release package are
covered by sharing `ExportDoc`, with no test of their own in the state.
Decided 2026-12-24 by the run, not the owner: 3MF is taken in, because it was written with commas and `model_export` writes it.
Decided 2026-12-24 by the run, not the owner: where the reading can't be put back the file is kept with a warning, not refused, because S336's
STEP does the same and the file is what was asked for in the state SOLIDWORKS is in.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S339 - `equation_set {configs:'this'}` in a part of one configuration is refused, and the message blames SOLIDWORKS' state - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Met by S337's step in the run of 2026-11-27, group 11: in a good process SOLIDWORKS refuses the add (-1) for a valid equation, and the refusal says that SOLIDWORKS can come to refuse
every equation until it is restarted. Local.
Decided 2026-12-24 by the run, not the owner: taken into group 11, one step with S338, Sonnet, because it sends a session to a restart that cures nothing: with one configuration 'this' is
written as for all, which is the same thing there; with more it stays as it is.
Test to start from: a new part, `equation_set` of `"W" = 5.5mm` with `configs:'this'` (fails now: refused, the restart named).

Probed 2026-12-24 by the live test: in a part of one configuration a **new** equation with `configs:'this'` was taken (`Add2` takes no
configuration); **changing** an existing one was refused, so the test to start from above passed at its first call and failed at its second.
Cause: `SetEquationAndConfigurationOption(i, text, swThisConfiguration)` returns -1 where the part has one configuration. `config_table`'s global
column made the same call and was refused too. `equation_delete` sets no configuration option.
Fix: with one configuration `equation_set` takes 'this' as 'all', and `config_table` assigns the equation; the rollback of a failed `equation_set`
does the same. `configurations` in the result names the one configuration. With several nothing changes.
Test before (live, new): `PropertiesLiveTests.Configs_this_in_a_part_of_one_configuration_writes_as_all_does`: "SOLIDWORKS rejected the equation
"W" = 6.5mm, though the equation is valid: a global variable set to a number. SOLIDWORKS can come to refuse every equation …"; with `equation_set`
fixed, its `config_table` part: "In 'Default' SOLIDWORKS rejected the equation "W" = 7.5mm …".
Tests after, live: that test 1/1; the batch: 72 names (77 cases), all passed: `ExportLiveTests` without the AP242 one, `ConfigurationLiveTests`' and
`PropertiesLiveTests`' equation and table tests, and `AssemblyLiveTests` that set equations or export.
Decided 2026-12-24 by the run, not the owner: the refusal's hint stays as it is, because numbers read right do not show that SOLIDWORKS takes
equations: a state with another cause (S92) is refused the same way, and the restart is then what helps.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S340 - S192 (e) and (f): no tool lists the appearances of a part or an assembly, none sets one from SOLIDWORKS' library, and `appearance_set` takes one target a call - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

S192 (e) and (f), split out of S192 (which stays Open for (g)) in the run of 2026-11-27, group 11. Sorted out of the entries named there: colors
checked from screenshots; 42 calls for 38 bodies; a component refused; a library appearance only by `vba_run`, its own color not kept and the save flag
left clear.

Probed 2026-12-24 on 2023 SP3, the face case again after a restart (in `docs/solidworks-api-notes.md`): one render material takes several bodies, faces
or components, and keeps a color and transparency set before it is added. The save flag stays clear after it. SOLIDWORKS' own color call keeps the
finish on the part and on a component and replaces it on a body; on a face that shares a library appearance with other faces, that face or another
of them drops off the list. A new configuration shares the part's one display state, so a look set in either shows in both.
Fix: `appearance_set {appearance}` (`PropertiesService.AppearanceSet.cs`, `RenderMaterials.Apply`): a library appearance by its name, the end of its
path or a full .p2m path, with `colorRgb` in that color; a name not found lists the closest, one that two files have lists both. `targets` takes several
bodies and faces, or an assembly's components (`target` too), in one call, a query among them; each is read back and its previous look returned. The save
flag is set, after a `clear` too. A color alone keeps a library finish, on a body, face or component as on the part. New tool `appearance_list {doc,
limit}`: a row per look (name, color, transparency) with what it is on, faces counted per body; in an assembly what is set on its components, and what
each part shows by itself with the components that use it. At most 60 looks and `limit` (40) names a row, what is left out counted and said; it says
when other display states or configurations can differ and which components are lightweight. It changes nothing and does not mark the document changed.
Test before: there was no tool and no option to call. With the new steps switched off, `VisualsLiveTests`:
`Library_appearances_go_on_several_bodies_in_one_call_are_listed_and_saved`: "the part does not read changed after a library appearance";
`A_color_keeps_the_finish_of_a_library_appearance`, with SOLIDWORKS' own color call: the list lacks the face just colored ("color [200,0,0] 0: body
'Boss-Extrude3', body 'Boss-Extrude4' | polished steel [9,9,9] 0: the part | satin finish aluminum [229,234,237] 0: a face of 'Boss-Extrude2', …").
Tests after, live: those two (the first saves, closes and opens the part three times) and `Components_take_appearances_and_are_listed_with_their_parts_own`
3/3; S335's four and `Foreign_documents_can_be_read_but_not_changed` (extended: listed, not marked changed) 5/5; the color and validation tests of
`PropertiesLiveTests`, `Material_set_goes_to_the_part_with_a_body_selected` and `ExportLiveTests.Clear_after_a_step_export_still_gives_the_material_s_colors`
(extended: a library appearance in S336's state) 4/4; `ContractTests` 10/10. Unit tests 804/804 (13 new cases); `check_repo` and `--check-catalog` ok
(167 tools, 249.5 KB). `docs/tools.md` regenerated; README, DESIGN, CHANGELOG, SKILL and the API notes updated.
Made stricter: `appearance_set` on the part warns when bodies, features or faces have appearances that hide it.
Known gaps: `clear` takes one target; a component's body or face can't be targeted from the assembly; a feature is listed, not set. Not tested:
a component inside a subassembly, a lightweight one, a .p2m by its full path, parts with a display state per configuration.
Decided 2026-12-24 by the run, not the owner: a color alone keeps the finish on a body or face too, where SOLIDWORKS replaces it, because a shared
face's appearance is lost otherwise and one rule is easier to state; `appearance:"color"` with `colorRgb` gives a plain color.
Decided 2026-12-24 by the run, not the owner: components take a color or an appearance, because the same call does it and the refusal had been met.
Decided 2026-12-24 by the run, not the owner: `clear` with `targets` is refused, because its result describes one target.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S341 - S65 (u): no tool gives a body of a multibody part a material of its own, so its mass is wrong and is left to the owner by hand - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

S65 (u), split out of S65 (which stays Open) in the run of 2026-11-27, group 11. Sorted out of the entry of 2026-12-03 ("a subassembly inserted into a large
assembly", point 3), met again 2026-12-11 (aluminium and acrylic in one part, the second body's mass wrong) and 2026-12-15. `material_set` set the part's only; `vba_run`
with `IBody2.SetMaterialPropertyName2`, `SetMaterialPropertyName` and `GetMaterialPropertyName2` raised 438 on a body.

Probed 2026-12-24 on 2023 SP3 (in `docs/solidworks-api-notes.md`). `IBody2` has none of those names, hence the 438. It has `SetMaterialProperty`, which answers "no
error" and applies nothing, after a rebuild too. The way S330 met works: with the body selected, the part's `SetMaterialPropertyName2` gives it to that body, in
the configuration named alone, and an empty name takes it off. A body's material reads in the active configuration only.
Fix: `material_set {bodies}` (`PropertiesService.BodyMaterial.cs`), one solid body or several, by id, name, point or query; `name:""` gives them the part's again. A
configuration that is not active is shown for the call and the first one put back. Verified per body: the name, the density from the body's own mass (S337's cure
once where it reads 1 kg/m³), the appearance (S335's rule: put right from the library file where it has the part's color); the part's material and the other bodies'
unchanged. A failure puts every body back. The result lists the bodies with their previous material, mass, density and appearance, `partMaterial` and the part's
mass, and says whether the cut list's MATERIAL follows (it does, at once: an item of two members splits). `material_set` without `bodies` warns of the bodies that
keep a material of their own. `model_review` no longer reports a missing material when each body has one.
Test before: there was no option to call.
Tests after, live, new: `PropertiesLiveTests.Material_set_gives_one_body_its_own_and_takes_it_back` (three bodies, brass in steel, the mass per body and of the part to
1e-6, saved, closed and opened again), `Material_set_on_a_body_is_refused_with_nothing_changed`, `Material_set_on_a_body_goes_to_the_configuration_named_alone`,
`Material_set_on_a_colored_and_on_a_hidden_body`, `WeldmentLiveTests.A_member_s_own_material_shows_in_its_cut_list_row` and
`ExportLiveTests.Material_set_on_a_body_puts_the_number_reading_back_too` 6/6 (the tests of the changed code: S342). Unit tests 804/804; `ContractTests` 10/10;
`check_repo` and `--check-catalog` ok (167 tools, 250.2 KB).
The description of `material_set` changed, within the budget; `docs/tools.md` regenerated; DESIGN, CHANGELOG, SKILL and the API notes updated.
Known gaps: a hidden body is not found by its name, only by its id; the BOM and `model_cost` read the part's material only; `config_table`'s `$MATERIAL` sets the part's
only; other configurations can show the body's new appearance (a shared display state; a check says so). `doc_undo` does not take the call back and says so.
After a call that takes a material off, or sets one in another configuration, the user's selection is gone (the rebuild drops it).
Decided 2026-12-24 by the run, not the owner: the option is `bodies`, a list, not `body`, because several bodies of one material are the common case and one name is enough.
Decided 2026-12-24 by the run, not the owner: the way back is an empty `name` with `bodies`, because SOLIDWORKS' own call takes it so and it needs no new option.
Decided 2026-12-24 by the run, not the owner: a color set on the body gives way to the material's appearance, with a warning, because SOLIDWORKS replaces it itself.
Decided 2026-12-24 by the run, not the owner: the call counts as no undo step, because each body is a step of its own and the appearance is none.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.

### S342 - A selection the user has cleared comes back after a read of the mass, and SOLIDWORKS can crash - BUILT 2026-12-24, proof: the scenario test of build 20261224-200437

Met in the run of 2026-11-27, group 11, in S341's first live test, which ended SOLIDWORKS (access violation in `slduiu.dll`), as it did again when repeated in a
SOLIDWORKS just restarted. With nothing selected `SuspendSelectionList` sets nothing aside and returns 0; `ResumeSelectionList` then brings back the list of the suspension before
it. So: something selected, a mass read, the selection cleared by the user or by a rebuild, a mass read again, and the old selection is back; clearing it, or an
appearance added after a rebuild, ended SOLIDWORKS with whatever was not saved. The pair was in `SwExt.MassProps` (S332) and `SetMaterialName` (S330), new in this group and in no build
yet, and in older code in builds in use: the screenshot, an image export, `model_measure` and `model_mass {body}` in a document not the server's, a round
face's axis in an assembly.
Fix: one helper, `SwExt.SuspendSelection`, true when something was set aside; every one of these resumes only then.
Test before (live, new): `PropertiesLiveTests.A_selection_the_user_cleared_does_not_come_back` ended SOLIDWORKS: "SOLIDWORKS is running (pid …) but can't be reached over COM",
the process gone. A raw probe showed the step: pick, suspend (1), resume, clear, suspend (0), resume: one entity selected; the clear after it crashed.
Tests after, live: that test (`model_info`, `model_mass`, `material_set` for the part and a body, `view_screenshot`: the selection kept while it is there, gone once cleared) 1/1; 32/32 more of the material,
mass, appearance, cut list, configuration, screenshot, image export, measure, round-face axis, hardware, gravity and review paths. The custom library's simulation test, known to fail on this machine by itself,
failed as before, on the library file's text.
No tool description changed.
Not tested live: the image export, a document of the user's own, and the face's axis with something selected; they share the helper.
Decided 2026-12-24 by the run, not the owner: mended with S341, all callers at once, because S341 could not run safely without it and a crash can cost the user unsaved work.
Local: on `sw2023`, in the commit that moves it here; in build `20261224-200437`. Upstream: not yet decided.
