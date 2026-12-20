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

**Open: S4, S5, S7, S10 to S12, S33, S34, S60, S64, S65, S79, S80, S82, S85, S86, S92, S94, S96, S99, S105, S109, S129, S135 to S138, S149, S151, S157 to S159, S161, S162, S168, S175 to S180, S182, S183, S185 to S188, S192, S196 to S198, S203, S210 to S218, S220 to S228, S230, S232 to S235, S239, S241 to S250, S254 to S256, S258 to S262, S264 to S266, S270.**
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
- **Group 9, rebuild faults, references, saving and deletes** (`ReviewService.cs`,
  `DocumentService.cs`, `OpenService.cs`, `PackService.cs`, `FeatureManagementService.cs`,
  `PropertiesService.cs`, `AutomationService.cs`):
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
- **Group 10, hints, noise and descriptions** (`PackService.cs`, `PartFeatureService*.cs`,
  `SketchEditService.cs`, `DrawingService.cs`, `InspectService.cs`, `BodyService.cs`, the
  tools' descriptions):
  - **S264** (default model), filed 2026-12-18 from group 4's scenario test: the over-defining
    refusal and `sketch_info` name the free end points when no segment is under-defined, and the
    refusal names a model edge by its `edge_list` id as `sketch_info` does. Test: a U of three
    fixed lines, a horizontal dimension on the bottom line (fails now: no sentence on what is
    under); a coincident to a model edge, then an over-defining dimension (fails now: "a model
    entity").
  - **S212** (default model), added 2026-12-18: `doc_pack` goes on when a reference was
    already missing before the copy, named in its result; no new option. Test: an assembly
    with one part's file renamed away (fails now: refused).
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
- [ ] Group 6: scenario test, on build `20261220-085932` (session id: 9379e6e1-fd91-4735-814f-bae0ec34d82e; launcher `run-1127\check6.ps1`, output `check6.out.txt`; started 09:01, launcher pid 9088, stopped 8 s in by the 5-hour usage limit (`EXIT 1`), resumed 09:21 by `-Resume` after its reset, launcher pid 7976; 3,02 GB free, SOLIDWORKS pid 17268 started from its exe at 08.58), its entry committed and sorted
- [ ] S248: committed
- [ ] S260: committed
- [ ] S234: committed
- [ ] S249: probed
- [ ] S247: committed
- [ ] S270: committed
- [ ] S198: committed
- [ ] S228: committed
- [ ] S223: committed
- [ ] S222: committed
- [ ] S136: probed
- [ ] S239: committed
- [ ] S262: committed
- [ ] S135: committed
- [ ] Group 7: full live tests and release (build: )
- [ ] Group 7: scenario test (session id: ), its entry committed and sorted
- [ ] S265: committed
- [ ] S266: committed
- [ ] S197 (a): committed
- [ ] S197 (b) and S203: committed
- [ ] S196: committed
- [ ] S183: committed
- [ ] S178: committed
- [ ] S220: committed
- [ ] S255: committed
- [ ] S232: probed
- [ ] S233: probed
- [ ] S210 (b) and (d): committed
- [ ] S254: committed
- [ ] S243: committed
- [ ] S259: probed
- [ ] S244: committed
- [ ] S186 (a) and (b): committed
- [ ] Group 8: full live tests and release (build: )
- [ ] Group 8: scenario test (session id: ), its entry committed and sorted
- [ ] S180: probed
- [ ] S179 (b) and (d): committed
- [ ] S179 (a), (c) and (f): committed
- [ ] S215: committed
- [ ] S187 (a) and (b): committed
- [ ] S187 (f): committed
- [ ] S187 (c) to (e): committed
- [ ] S211: committed
- [ ] S250: committed
- [ ] S137: committed
- [ ] S138: committed
- [ ] S230: committed
- [ ] S214: committed
- [ ] S227, S242 and S216: committed
- [ ] S185 (a) and (c): committed
- [ ] S256: probed
- [ ] S241: committed
- [ ] Group 9: full live tests and release (build: )
- [ ] Group 9: scenario test (session id: ), its entry committed and sorted
- [ ] S264: committed
- [ ] S212: committed
- [ ] S218: committed
- [ ] S225: committed
- [ ] S226: committed
- [ ] S217: committed
- [ ] S221: committed
- [ ] S213: committed
- [ ] S261: committed
- [ ] S157: committed
- [ ] S65 (m): committed
- [ ] S129: probed
- [ ] S149 (a): committed
- [ ] S151, S151 (d) and (e), S65 (v), S177 (c): committed
- [ ] S65 (o): probed
- [ ] S65 (r): committed
- [ ] Group 10: full live tests and release (build: )
- [ ] Group 10: scenario test (session id: ), its entry committed and sorted
- [ ] S182: probed
- [ ] S65 (s): probed
- [ ] S185 (b): probed
- [ ] S186 (c): committed
- [ ] S192 (a) and (d): committed
- [ ] S192 (e) and (f): committed
- [ ] S65 (u): probed
- [ ] Group 11: full live tests and release (build: )
- [ ] Group 11: scenario test (session id: ), its entry committed and sorted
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
(m) Sorted out of the entry of 2026-11-24 ("a multi-body envelope part from a vendor
drawing", point 5), on build `20261124-174916`: no tool makes another drawing sheet current.
`drw_annotation_list {view}` on a view of another sheet was refused "View ... is on sheet
'Sheet1', not on the current sheet 'Sheet2'. Hint: ... switch sheets in SOLIDWORKS."; worked
round with `vba_run` (`ActivateSheet`), one call. Proposed by the session: a `sheet`
argument on the drawing tools, or `drw_sheet_setup {activate}`. Local. Not decided.
(n) done in the run of 2026-11-27, group 4, split out as S202 (Waiting).
(o) Sorted out of the same entry, point 4: `asm_mate_add {type:"distance"}` takes only a gap
above 0, so a plane offset driven by a variable now at 0 is made `coincident` and must be
replaced when the variable changes. Proposed by the session: a distance of 0 allowed, or the
schema's hint says to use coincident. Local, small. Not decided.
(p) done in the run of 2026-11-27, group 4, split out as S200 (Waiting).
(q) done in the run of 2026-11-27, group 4, split out as S201 (Waiting).
(r) Sorted out of the entry of 2026-11-26 ("a left part remade in place as the mirror of the
right one", point 1), the same build: `part_derive {kind:"mirror"}` writes a new file only.
A part whose file an assembly already holds (its fixed base) had to keep its name and path,
so the mirror was made in place in 3 calls: `part_derive {kind:"insert"}` of the other part,
`feature_mirror {bodies}` about the Front plane, `body_delete` of the inserted body; each
held (volumes, reflected vertices). What the route's results lack is S157. Proposed by the
session: `part_derive mirror` with `into: <the target document>` doing those three, or a
line in its description that the in-place route exists. Local. Not decided.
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
(u) Sorted out of the entry of 2026-12-03 ("a subassembly inserted into a large assembly",
point 3), the same build: no material per body in a multibody part. `material_set` sets the
part's only; `vba_run` `IBody2.SetMaterialPropertyName2(cfg, "SOLIDWORKS Materials",
"5052-H32")`, `SetMaterialPropertyName` and `GetMaterialPropertyName2` raise 438 "Object
doesn't support this property or method" on a body from `GetBodies2` and from a face's
`GetBody` alike. Left to the owner by hand. Proposed by the session: `material_set {body}`
(id or name), read back per body, the cut list's MATERIAL with it. Local. Not decided.
(v) Sorted out of the entry of 2026-12-03 ("a weldment frame's member with a lost path
segment", point 2), the same build: no tool edits an existing structural member's segments
(`weldment_member` only creates). A member whose path line had been deleted (warning 51)
took a line added to the same path sketch into its empty slot at the next rebuild, warning
gone; reading the member by `vba_run` (`GetDefinition`, `Groups`, `Segments`) worked, while
`.Standard` and `.Type` of `StructuralMemberFeatureData` raised 438. Proposed: a member edit
(segments added or removed), or a line in `weldment_member`'s description that a lost segment
is refilled by a new line in its sketch. Local. Not decided.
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
A line for (o) 2026-12-17 (findings 2026-12-17, "two small printed parts", point 2), build
`20261217-164952`: `dimension_set` refuses 0 on an angle mate's dimension too ("must be in (0,
360] degrees"), the whole batch of six with it; 0.01 took. Whether SOLIDWORKS takes 0 there was
not tried.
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

### S129 - An auxiliary view's arrow and letter are drawn about 90 mm from the edge it was made from - OPEN 2026-11-22

Sorted out of the entry of 2026-11-22 (the scenario test of build `20261122-194424`), point
8. The auxiliary view of S1's proof (point 5 (b)), square to a straight floor edge at 24.23°
in a 1:2 plan: its arrow and letter were drawn at about [178, 101], inside the section
view's area, about 90 mm from that edge in the plan; the view's label sat at y ≈ 35, 7 mm
under the view. Nothing in the result said so. In the SOLIDWORKS UI the arrow comes up next
to the selected edge. May be SOLIDWORKS' own placement rather than the server's.

Proposed: a probe first: where the API puts the arrow for the edge the call picks, whether
the pick point decides it, and whether the arrow can be moved next to the edge, or its
position read and warned of when it lies on another view. Local, in the drawing code. Not
decided.
Decided 2026-11-22 by the run, not the owner: left out of the run, by the run's rule "a new
point needing the owner (a choice, a large change), a new Open item, not in this run",
because it needs a probe first and may be SOLIDWORKS' own: for the next plan.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 5: a probe first (an extra the owner chose) (`## Run 2026-11-27`).

### S135 - A hole table with no `atMm` is placed over the title block: the free-space search does not place tables - OPEN 2026-11-24

Sorted out of the entry of 2026-11-24 (the scenario test of build `20261124-174916`), point
10; bears on S128 (held and closed by point 7 of the same entry). `drw_table_add
{kind:"hole"}` on the top plan of a 1:2 drawing with no `atMm` (the description: "default
below the view") went to [150.8, 45.0, 295.6, 118.8], over the title block, with an overlap
warning. The free-space search S128 gave the views does not place tables. Warned, so nothing
hidden; small.

Local, small, in group 6's files (`DrawingService.Tables.cs`, `DrawingService.Placement.cs`).
Decided 2026-11-24 by the run, not the owner: a table with no `atMm` is placed by the same
free-space search, clear of the title block (and of the views, the border and the other
tables), or, where no spot is free, warned with a hint (`atMm`). Test to start from: point
10's case, a hole table with no `atMm` under a plan whose space below reaches the title
block: placed clear of it, or the hint (fails now: over the title block, only the overlap
warned). Default model.
Decided 2026-11-24 by the run, not the owner: taken into group 7, by the run's rule "a new
point, small and in the group's files, a later step of this run ... taken into the next
group", because it extends S128's placement to tables, in the drawing files group 6 changed,
needing no choice of the owner's.
Carried 2026-11-27 into the run of 2026-11-27, group 5, its decision as written: the run of 2026-11-21 closed on the owner's word (`## Run 2026-11-27`).

### S136 - A section's cut line letters overlap a table and another section's label, the result saying "no overlaps", reported `ok` - OPEN 2026-11-24

Sorted out of the entry of 2026-11-24 (the scenario test of build `20261124-174916`), point
11; S14 again (closed: its overlap checks left a section line's letters in the parent view
uncovered) and S106 (closed: the overlap checks count tables). The vertical cut of S130's
proof (point 8), drawn after a hole table, put its lower letter on the table's header row
and its upper letter on another section's label (in the PDF), while its result said "no
overlaps with other views or their annotations". Reported `ok` while wrong.

Proposed: a probe first: whether SOLIDWORKS lists a section line's letters as annotations of
the parent view, or gives their place another way (the section line's ends), so the check
can count them and warn, or the letters be moved. Local, in the drawing code. Not decided.
Decided 2026-11-24 by the run, not the owner: left out of the run, by the run's rule "a new
point needing the owner (a choice, a large change), a new Open item, not in this run",
because it needs a probe first, as S129: for the next plan.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 5: a probe first, the letters then counted by the overlap check and warned of (an extra the owner chose) (`## Run 2026-11-27`).

### S137 - `doc_close` of a part an open drawing uses is `VERIFY_FAILED` with a hint of a dialog, not of the drawing - OPEN 2026-11-24

Sorted out of the entry of 2026-11-24 (the scenario test of build `20261124-174916`), point
12. `doc_close {discard:true}` on an owned part whose drawing was still open:
`VERIFY_FAILED` "... is still open after CloseDoc. Hint: A dialog may have interrupted the
close; check dialog_list." No dialog was up; the open drawing held the part. `doc_list` then
showed the part `dirty: false`, its changes gone, and closing the drawing later said
"SOLIDWORKS also closed: <part>". Not reported `ok`; the hint misses the cause, and nothing
said the changes were discarded though the part stayed open.

Proposed: the error names the open documents that use the part ("the drawing <name> uses it;
close it first, or close the part with it") and says whether the discard took. Local, in
`DocumentService.cs`. Not decided.
Decided 2026-11-24 by the run, not the owner: not taken into this run, because it is a
behaviour group 6 did not change, found beside its proof, and group 7 is the owner's extras:
for the next plan.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 5: the error names the documents that use the part and says whether the discard took (an extra the owner chose) (`## Run 2026-11-27`).
Met again 2026-12-15 and 12-16 (findings 2026-12-15, "a welded tube frame", point 12;
2026-12-16, "fixes to sheet-metal parts", point 3), build `20261214-135811`: the same on a part
an open assembly loads, "still open after CloseDoc" with a dialog's hint and no dialog.
Met again 2026-12-18 (findings 2026-12-18, the scenario test of group 4, point 7), build
`20261217-164952`: `doc_close` of a subassembly and of a part that an open top assembly loads,
`VERIFY_FAILED` "still open after CloseDoc" with the dialog hint and no dialog up; closing the
top assembly closed both.
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 14), builds
up to `20261218-122110`: the same shape with an assembly: `doc_close {save:true}` on a part an
open assembly uses, `VERIFY_FAILED` "still open after CloseDoc" with a dialog hint; saved, and
only still loaded.

### S138 - `doc_activate {allowEdit:true}` on a document opened read-only does not say that `allowEdit` did not apply - OPEN 2026-11-24

Sorted out of the entry of 2026-11-24 (the scenario test of build `20261124-174916`), point
13; bears on S98 (closed: a read-only document's way back to editing is `doc_close` and
`doc_open` without `readOnly`). `doc_activate {allowEdit:true}` on a document opened
`readOnly:true`: "Active and targeted.", `access` still `readOnly`; nothing said `allowEdit`
did not apply, or how to edit it. Small; the access read right.

Proposed: a warning that `allowEdit` does not apply to a document opened read-only, with
S98's reopen hint. Local, small, in `DocumentService.cs`. Not decided.
Decided 2026-11-24 by the run, not the owner: not taken into this run, because it is a
behaviour group 6 did not change, found beside its proof, and group 7 is the owner's extras:
for the next plan.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 5: a warning with S98's reopen hint (an extra the owner chose) (`## Run 2026-11-27`).
Met again 2026-12-15 in another form (findings 2026-12-15, "a welded tube frame", point 12),
build `20261214-135811`: `doc_open {readOnly:true}` of subassemblies a top assembly had loaded
gave one "owned, readOnly was not applied" and two `foreign`.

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

### S151 - Things a tool's description does not say: a face converted for dimensions, a mirror part's link, an offset plane's sign - OPEN 2026-11-27

Sorted out of two entries of 2026-11-25 on build `20261124-174916`; none a fault, each a line
a session needed. (a) "a new part from a face sketch", point 3: `sketch_convert` of a whole
angled face, to dimension from its edges, makes the converted lines real geometry, so the
sketch had 3 closed contours and a cut would have removed the face's outline; one more call,
`sketch_construction_set`, made it 2. (b) "two plain plates with a hole cut each", point 2:
`part_derive {kind:"mirror"}` makes a part of one `Mirror part` feature that stays linked to
the source file (a change of the source reaches it); its checks name volume and box only.
(c) The same entry, point 3: `ref_plane {kind:"offset", base: front, offsetMm: -92}` reports
its dimension as `D1@<plane>: 92` with the plane at Z -92, the sign in the flip, so a later
`dimension_set` of 92 reads as the same plane.

Proposed: a clause each in the descriptions of `sketch_convert` (convert a face's edges as
construction to dimension from them), `part_derive` (mirror: linked to the source) and
`ref_plane` (a negative offset is stored as a flip with a positive value), or usage lines.
Usage. Not decided.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 6: a clause each in the three descriptions, paid for by trimming (`## Run 2026-11-27`).
(d) Sorted out of the entries of 2026-12-03 ("an assembly edited: components deleted",
point 4; "a subassembly inserted into a large assembly", point 2), on build `20261130-090728`: no
description says that `feature_delete` deletes an assembly component (its dry run lists the
component's mates as dependents, `deleteChildren` removes them; it worked), and `face_list`
`where.parallelTo` on planar faces returned nothing where `surface:"plane"` alone found both
faces with normal ±z: `normal` is the filter for a planar face. Proposed: a clause each in
the two descriptions, paid for by trimming. Usage. Not decided.
Decided 2026-12-05 by the owner: (d) taken into the run of 2026-11-27, group 6, on S151's own step: a clause in `feature_delete`'s and in `face_list`'s descriptions (`## Run 2026-11-27`).

(e) Sorted out of the entries of 2026-12-15 ("a welded tube frame", point 9; "a read-only check
of a large assembly", point 17; "a second read-only check", point 10), build `20261214-135811`:
`sheetmetal_edge_flange`'s length runs from the base's inner face (20 gives 21.2 on 1.2 sheet,
23.8 gives 25), which its result does not say; a square-ended flange on a sloped edge dips t x
sin(slope) under the base's lower edge. Proposed: a clause in its description, and the reference
face in its result. Usage. Not decided.
Met again 2026-12-19 ((d); findings 2026-12-19, "an unattended run of four days", point 24),
builds up to `20261218-122110`: `face_list` with `parallelTo` beside `normal` gave 0 where
`normal` alone gave 14 or 33, no warning.

### S157 - Results met on the in-place mirror route: an insert names no body, a body delete is named `-1`, a mirror part's delete warns of its folders - OPEN 2026-11-27

Sorted out of the entry of 2026-11-26 ("a left part remade in place as the mirror of the
right one"), points 2 to 4, on build `20261124-174916`; the route is S65 (r). (a)
`part_derive {kind:"insert"}` names the new feature but gives no body id, and
`feature_mirror {bodies:[<that feature's name>]}` was refused `ENTITY_NOT_FOUND: No body
named '<feature>'`, the body being `<feature>-<other feature>`: one call lost each time until
`body_list` was read. (b) `body_delete` names its `DeleteBody` feature `-1`, seen twice;
`feature_rename` of `-1` worked. (c) `feature_delete` of a `MirrorStock` feature (Mirror
Part) warned ten times "SOLIDWORKS also removed 'Surface Bodies1' (absorbed by ...), which
was not planned" for the folders that feature carries (`Solid Bodies1`, `Planes1`, their
`___EndTag___` entries); nothing wrong was removed. None reported `ok` while wrong.

Proposed by the session: (a) the insert's result lists the new bodies' ids, as
`feature_mirror` and `body_delete` do; (b) a readable default name ("Body-Delete1") or a
`name` input; (c) those folder types left out of the "not planned" list. Local, small. Not
decided.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 5: (a) the insert lists its bodies' ids, (b) a `-1` delete feature renamed to a readable default, no new option, (c) a Mirror Part's folders left out of the "not planned" list (`## Run 2026-11-27`).
Met again 2026-12-08 ((b); findings 2026-12-08, "a multibody drum part lengthened", point 1; "a
one-lane printed part whose lane is an outward shell", point 3), build `20261130-090728`,
before group 5's build: `body_delete {mode:"keep_only"}` named its feature `-1`, and `body_move
{copies}` named its two `MoveCopyBody` features `-1` and `-2`, a second tool of the kind;
`feature_rename` worked.
Met again 2026-12-17 and 12-18 ((b); findings 2026-12-17, "a printed bracket driven", point 3;
2026-12-18, "a frame's revision", point 4), build `20261217-164952`: `body_delete` named its
feature `-1` again.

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

### S176 - `doc_pack` reports `VERIFY_FAILED` for copies that are right - OPEN 2026-11-30

Sorted out of the entry of 2026-11-30 (the scenario test of build `20261130-090728`), point
14; bears on S18 (closed 2026-11-12, whose (1) was copies of a read-only source still
referencing the originals). An assembly mated by hand in SOLIDWORKS (two parts in its folder),
opened editable, packed to a new folder: `VERIFY_FAILED` "Some copies still reference other
files: <asm> → <original folder>\<part> (twice) ... The copies were written". With the original
closed, the copied assembly opened and loaded both parts from the copy folder
(`asm_component_list` paths, `doc_list`), 2 mates without error, the same volume. A failure
reported for a pack that worked; the session's guess: the check reads the references while the
originals are still open.

Proposed by the sort: a probe first (the copies' references read with the originals open and
closed); then the check reads what the copies hold on disk. Local. Not decided.
Decided 2026-11-30 by the run, not the owner: filed Open, out of the run of 2026-11-27, because
the plan takes into a later group only new points in the checked group's own files, and
`doc_pack` is not in group 3's (`DocumentService.cs` there for `doc_rebuild` only): for the
next plan.

### S177 - Calls sent while another runs are dropped `BUSY` after 20 s, read-only ones too - OPEN 2026-12-05

Sorted out of the entries of 2026-11-27 ("a printed part redrawn in place", point 2),
2026-12-02 ("a vendor STEP assembly imported, one part cut", point 5), 2026-12-03 ("a
multibody part's broken feature", point 4; "a sloped printed cover part", point 1; "a printed
sloped cover edited", point 3; "an edit to a part in an open assembly", point 1; "a STEP
export of one part", point 2; "two mirrored printed brackets", points 3 and 5), on builds
`20261127-085502` and `20261130-090728`. A call sent beside another, or queued by the client while one runs, waits
20 s and is refused "BUSY: '<tool>' could not start within 20 s because '<tool>' (running for N
s) is still in progress ... The request was dropped and will not run." Met with read-only
calls (six or seven `sketch_info` in one turn, three `face_list`, `body_list` beside
`equation_list`) and behind slow ones: `asm_mate_list` on 16 components 21 s,
`asm_component_list` on 83 components past 20 s, two `feature_fillet` of about 25 s each, and
`edge_list {where:{ofFace}}` on a component of a 47-component assembly, `TIMEOUT` at 50 s and
done at 108 s (`model_measure` gave the face's area and perimeter in 4 s). The server says so
plainly and nothing is left half done; each costs a retry, and sessions now send one call at a
time. Once the message's two times disagreed: "running for 3 s" against the 20 s waited.

Proposed by the sessions: a read-only call waits for the one running instead of being
dropped, or reads wait longer; the message reads the blocker's time right; the cost of
`asm_mate_list` and of `edge_list` on a component of a large assembly said in their
descriptions. Local. Not decided.
Decided 2026-12-05 by the owner: (a) and (b) taken into the run of 2026-11-27, group 6: a `ReadOnly` tool's call waits up to 120 s for its turn, a write 20 s, the BUSY message reading the blocker's time right; (c) the two costs in the descriptions, on S151's step (`## Run 2026-11-27`).
Met again 2026-12-08 to 12-12, in fourteen entries (findings 2026-12-08, "an assembly copied to
a new folder", point 2; "a hung macro engine", point 3; "two subassemblies of a top assembly
swapped", point 4; "a printed stand redesigned", point 1; "a vendor part replaced a
placeholder", point 1; 2026-12-09, "four subassemblies placed", point 3; 2026-12-10, "a
subassembly raised", point 3; 2026-12-11, "an edge break on a printed part", point 1; "a
subassembly inserted into a large assembly", point 2; "two parts inserted and mated", point 2;
"two placeholder parts", point 2; "a printed bracket revised", point 2; 2026-12-12, "two cuts
added", points 1 and 4; "two new printed parts", points 2 and 4), build `20261130-090728`: (a)
a read sent beside another call dropped `BUSY` after 20 s, once a restart-state `equation_list`
not retried; with about 100 documents loaded every call takes 15 to 30 s, so any pair costs a
retry. (c) The costly calls: `asm_mate_list` on 56 mates past its 50 s limit (completed at
55-57 s, its result lost; a `vba_run` walk took seconds); `face_list` without a component on an
assembly of ~106 components, 165.7 s; `face_list` with a wide `near` on an 18-body weldment
part, over 2 minutes; `face_list` with a broad filter on a 440-face imported body, 30.5 s;
`vertex_list` in an assembly of ~20 components, 30 to 60 s. Proposed by the sessions, beside
(c): `vertex_list` takes a `component` filter; the descriptions say that a broad filter on a
large body or assembly walks every face.
Met again 2026-12-17 (findings 2026-12-17, "scenario test of S238", points 5 and 10), build
`20261217-164952`, which has S238's fix: (a) eight calls in one message, a read dropped `BUSY`
behind an `asm_interference` of 11 s; (c) `face_list` with no component on an assembly of 380
components `TIMEOUT` twice, done at 99 and 102 s; `asm_mate_list` (1.4 s) and `face_list` with
`near` (5.1 s) are no longer costly there.
Met again 2026-12-12 to 12-16, in eleven entries (findings 2026-12-12, "a large assembly read
for clearances", point 3; "a configuration of a profile part", point 4; "a printed part of 12
features", point 5; 2026-12-13, "(3)", point 3; "(4)", point 1; "(5)", point 3; 2026-12-15, "a
welded tube frame", point 2; 2026-12-16, "a sheet-metal console", point 21; "a read-only check
of a finished drum", point 3; "fixes to sheet-metal parts", point 5; "a second read-only check",
point 2), builds `20261130-090728` and `20261214-135811`, before S238's fix: (a) reads sent
together dropped `BUSY`, four of five once. (c) `vertex_list {where:{ofFace}}` on 144 components
never finished, one core busy past 600 s, the process killed; `edge_list {where:{ofFace}}` on
one component's face past 87 s.
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 22), builds
up to `20261218-122110`: calls sent beside a slow one dropped `BUSY`, about 30 in all; several
quick `asm_component_set` calls in one message ran in order, none dropped.
(a) and (b) done 2026-12-20 in the run of 2026-11-27, group 6, split out as S278 (Waiting): a
`ReadOnly` tool's call waits up to 120 s for its turn, a write 20 s, `sw_status` 20 s; the `BUSY`
message names the calls that were ahead of it when the one running started after it was queued.
The item stays Open for (c), the costs in the descriptions, on S151's step.

### S178 - A component's point is read in its own frame by some tools and in the assembly's by others, and results do not say which - OPEN 2026-12-05

Sorted out of the entries of 2026-11-27 ("a printed part redrawn in place", point 5), build
`20261127-085502`, and 2026-12-02 ("reading two printed parts' joint", point 2), build `20261130-090728`.
`asm_mate_add {b:{component, at}}` takes `at` in the component's coordinates (the server's
instructions) and gives `pickMm` in the assembly's, unlabelled: on a turned component
[-126.046, -94.187, -61.6] in, [-117.734, -97.640, 61.4] out. `model_measure {a:{type:"face",
at, component}}` reads `at` in the part's coordinates while `face_list {where:{component,
near}}` reads `near` in the assembly's: the part-coordinate point found no face in
`face_list`, and the measure was right (`ok`, parallel, 0.0003) only because the face it took
ran the part's whole length; on a short face the same input would have measured the wrong face
or none. Not reported `ok` while wrong here.

Proposed by the sessions: one frame for a component's point across the tools, or every result
naming the frame of each point it gives. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 7: every point a result gives for a component names its frame, and `face_list`'s `near` with `component` is read in the component's coordinates, as `at` is (`## Run 2026-11-27`).
Met again 2026-12-10 (findings 2026-12-10, "(later still): the assembly finished after a
restart", point 3), build `20261130-090728`: `face_list {component}` gives `pickMm` in assembly
coordinates while `asm_mate_add`'s `at` takes the part's; a pick of a turned part's face by
`at` from such a point failed `ENTITY_NOT_FOUND` "(in <component>'s coordinates)" until the id
was used.

### S179 - Rebuild faults told late or vaguely: a sketch gone open under a clean `model_review`, later calls naming no feature, a warning filed as a subassembly's error - OPEN 2026-12-05

Sorted out of the entries of 2026-11-27 ("a tilted plate given an arc slot", points 1 and 2),
build `20261127-085502`, and 2026-12-03 ("a sloped printed cover part", point 2; "an existing hand-made
part edited", point 2), build `20261130-090728`. (a) A hole sketch held a zero offset of a face's outer
loop; a cut inserted before it notched that face. At the nominal values the part rebuilt and
`model_review` read 0 errors, 0 warnings, while `sketch_info` showed the offset loop with 8 more
segments along the notch and `contours.problem: "ManyOpen"` with `constrained: "fully"`; the
first `equation_set` of other variables gave error 51 on that feature, and it stayed after
every value was set back and a forced rebuild. Workaround: the offset deleted, the holes
dimensioned from the origin, about 5 calls. (b) The call that broke it listed `featureErrors`;
the call that set the values back said only "The rebuild reported problems; feature_list shows
features with errors". (c) An `equation_set` that made a side wall's outline cross itself gave
error 51 `swSketchErrorExtRefFail` on its sketch, which holds collinear relations to model
edges, so it read as a lost reference; the outline folding was the cause, one value back
rebuilt clean. (d) `doc_rebuild {force:true}` of an assembly listed under `errors`
`{"feature":"<subassembly>-1","type":"Reference","code":51,...,"warning":true}`: a warning
among errors, named by the subassembly; `model_review` of the subassembly named the in-context
part inside it, two calls where one would do.

Proposed by the sessions: (a) `model_review` warns of a sketch whose contour is not closed while
a feature uses it, and of an offset or converted loop that gained segments; (b) `featureErrors`
on every call whose rebuild has errors; (c) a driven sketch that fails says whether its contour
is still a valid loop; (d) the component's path inside the subassembly, and warnings listed
apart from errors. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 8, in two steps, (b) with (d) and (a) with (c). Decided 2026-12-05 in the plan, not the owner: (a) and (c) as `model_review`'s warning and the driven sketch's contour read, (b) `featureErrors` on every call whose rebuild reports problems, (d) warnings apart and the component's path, because these are the sessions' proposals and the smallest reads that tell it (`## Run 2026-11-27`).
Met again 2026-12-10 ((d); findings 2026-12-10, "a broken rebuild warning traced in a nested
assembly", point 2), build `20261130-090728`: `model_review` of the middle assembly named the
warning's `where` as the subassembly component ("Reference: swSketchErrorExtRefFail"), its own
angle mate unnamed; `doc_rebuild {force:true}` then named the mate group and the angle mate
("mate not satisfied").

(e) Sorted out of the entry of 2026-12-08 ("a printed stand redesigned", point 2), the same
build: a second set of globals failed a sketch with error 51 (`swSketchErrorExtRefFail`, a lost
external reference) where the cause was two R3 sketch fillets that no longer fitted (a slot's
top edge 4.4 wide against the 5.4 the rounds need); the sketch's one outside reference was
replaced first, to no change, before the slot was widened. The code's name sent the first fix
the wrong way (S198 bears on error 51 named for something else). Proposed by the session: on
error 51 after an `equation_set`, the result names the sketch's fillets whose radius the new
geometry does not allow, or says that 51 can come from a fillet that does not fit. Local. Not
decided.

(f) Sorted out of the entry of 2026-12-15 ("a welded tube frame", point 9), build
`20261214-135811`: a cut reaching into a bend broke the part's flat pattern
(`swSketchErrorExtRefFail`) after `model_review` had passed; only a flatten showed it. Proposed:
`model_review` of a sheet-metal part says whether its flat pattern builds, or that it did not
look. Local. Not decided.

### S180 - `model_review` reads `needs_rebuild` right after a forced rebuild that returned no errors - OPEN 2026-12-05

Sorted out of the entries of 2026-11-29 ("two leftovers of a mirrored end tab", point 2),
build `20261127-085502`, and 2026-12-02 ("a printed part edited", point 2), build `20261130-090728`. `model_review`
on an assembly called right after `doc_rebuild {force:true}` that returned `errors: []`,
`rebuilt: true`, no call between, warned `needs_rebuild` ("the model needs a rebuild"); met
twice in one session, once after a second plain rebuild too, which left a part dirty
(`leftDirtyOwned`). The save that followed went through and the file reads clean. Either the
flag reads a part's dirty state, or the load warning's "needs a rebuild", as the assembly's, or
the rebuild does not clear it; a session may loop on rebuilds chasing it.

Proposed: a probe of what the flag reads; then cleared by a forced rebuild, or the warning
naming what needs the rebuild. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 8, a probe first (`## Run 2026-11-27`).
Met again 2026-12-08 to 12-12, eight times (findings 2026-12-08, "a printed drum's hub
rebuilt", point 3; "printed parts edited across a two-stand assembly", point 1; 2026-12-09, "an
owner-made part edited", point 2; 2026-12-10, "a subassembly raised", point 4; "a broken
rebuild warning traced", point 5; "(evening): a printed part widened", point 3; 2026-12-11, "a
subassembly inserted into a large assembly", point 1; 2026-12-12, "a split clamp bracket
redrawn", point 4), build `20261130-090728`. A lead, three times: a plain `doc_rebuild` (0.2 to
0.8 s) after the forced one cleared the flag, where a second `model_review` alone did not; the
forced rebuild had left documents dirty (`leftDirty*`), and an inserted subassembly that reads
"needs a rebuild" when opened alone may be the source.
Met again 2026-12-12 and 12-15 (findings 2026-12-12, "a configuration of a profile part", point
5; 2026-12-15, "a welded tube frame", point 4), builds `20261130-090728` and `20261214-135811`:
on a top assembly the flag stayed after two `doc_rebuild` and only a save cleared it.

### S182 - No tool moves a feature in the tree - OPEN 2026-12-05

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

### S183 - An assembly solve moves or reshapes what the call did not name, and the results do not say - OPEN 2026-12-05

Sorted out of the entries of 2026-11-29 ("a tab's arc ear widened", point 2), build `20261127-085502`,
and 2026-12-02 ("a printed part edited", point 3), 2026-12-03 ("an assembly with in-context
virtual parts re-mated", point 1; "an assembly edited: components deleted", point 3), build
`20261130-090728`. (a) An `asm_mate_add` that moved a frame whose in-context features other virtual parts
reference reported `moved: [<frame>]` only; two of those parts changed shape on the solve
(+34 781.7 mm³, four members each 21.74 longer; +9 007.8 mm³, 59.43 tall where it was 37.69),
`model_review` with no error. Found by `body_list` and by the owner. (b) A part edit moved a
mated face 6 mm; the mate solved by moving the component, `inError: 0`, `fully`, `model_review`
clean; only `asm_component_list`'s `originMm` showed it. (c) `asm_component_move
{absolute:true}` of a floating subassembly read back within 0.001 mm; the next forced
`doc_rebuild`, clean, put it back where a failed mate had left it, twice; `fixed:true` after
the move held. (d) A second `concentric` paired crosswise (an `at` on a component placed with
its Z reversed is in the part's frame) solved `ok`, "axes coincide", with the other component
turned 180° about the first hole's axis, 120 off in Z; only the result's `box` showed it.

Proposed by the sessions: the results of `asm_mate_add`, `asm_component_move` and `doc_rebuild`
name every component whose placement, volume or box changed in that solve, in-context parts
above all, and warn when one moved by more than a share of its size. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-05 in the plan, not the owner: every component's transform read before and after, and the volume of parts with in-context features, a warning past 1 mm or 1 % of the box, because transforms are cheap to read for every component and volumes only matter where in-context features reshape a part (`## Run 2026-11-27`).

### S185 - External references: none listed with their status, none locked, and deletes blind to references from outside - OPEN 2026-12-05

Sorted out of the entries of 2026-12-03 ("an assembly with in-context virtual parts
re-mated", point 2; "two printed parts edited (Hole Wizard", point 2; "an assembly's lost mate
remade", points 1 and 3), build `20261130-090728`; bears on S154. (a) A part sketch related to a sketch
point of another component read `fully` with nothing of the external entity; `model_review`
gave `swFeatureErrorUnknown` on the part and `swSketchErrorExtRefFail` on the assembly's
`MateGroup`; only `vba_run` `Feature.ListExternalFileReferences2` named it (`SketchEntity of
<component><1>`, status 4). (b) No tool lists a component's external references with their
status, or locks them: `vba_run` `ModelDoc2.LockAllExternalReferences()` returned `False` on
the virtual part, on the assembly and after `ActivateDoc3` of the part;
`ListExternalFileReferences2` with nine Variants gave "13: Type mismatch";
`ListExternalFileReferencesCount` worked. The owner locked them by hand, after which the same
move left the part unchanged (S183 (a)). (c) `feature_delete {dryRun:true}` on components
listed their mates and in-context holders, not a part elsewhere in the assembly holding an
in-context reference into one of them; the delete left that part's sketch reference broken.
(d) A mirror deleted and remade in a part broke a mate an open assembly held on a face of the
old instance (error 51, mate not satisfied at the parent's forced rebuild); neither result said
the deleted feature's faces might be referenced from outside. A later remake of the same kind
re-resolved with no error.

Proposed by the sessions: `sketch_info` and `feature_info` name a feature's external
references (component, entity, in context, out of context or broken), and `model_review` lists
a broken one by the feature that holds it; a lock and unlock of a part's external references;
the dry run names parts with references into what it deletes; a delete in a part an open
assembly mates names those mates. Local. Not decided.
Decided 2026-12-05 by the owner: (a) and (c) taken into the run of 2026-11-27, group 8, (b) a probe there; (d) left out (`## Run 2026-11-27`). Decided 2026-12-05 in the plan, not the owner: the lock as `asm_component_set {lockExternalRefs}`, because external references are a part's context in an assembly and that tool already sets a component's state.

### S186 - Virtual components: none replaced inside a virtual subassembly, a suppressed one not resolved, none saved to a file of its own - OPEN 2026-12-05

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

### S187 - Saving what an import or a rebuild left: the import's own documents `foreign`, no save with references or of every dirty document, a close that says nothing of saving - OPEN 2026-12-05

Sorted out of the entries of 2026-12-01 ("a vendor STEP assembly imported, one nested part
swapped", point 5), 2026-12-02 ("a vendor STEP assembly imported, one part cut", points 3 and
4), 2026-12-03 ("an in-context part's sketch redrawn", point 1; "a check before an export",
point 10), build `20261130-090728`; bears on S27 and S170 (closed). (a) `doc_save {mode:"as"}` of a
STEP-imported assembly saved the top file only and warned per component "which is not on disk
(its document is not the server's to save)": the 21 documents the import made are listed
`foreign`. By tools about 42 calls (`doc_activate {allowEdit}` and `doc_save` each); one
`vba_run` `Save3(5, ...)` (silent, save referenced) wrote all 21. (b) Parts so written, opened
again, read `access: "foreign"`, each needing `doc_activate {allowEdit:true}` and a backup
before `material_set`: 17 calls. (c) `doc_close {save:true}` of that assembly closed six
subassemblies it loaded, dirty and `foreign` just before, with "SOLIDWORKS also closed: ..." and
no word whether they were saved. (d) Asked to save everything open: 37 dirty documents, most
`foreign` and dirty from an assembly rebuild only, about 74 calls by tools; one `vba_run` over
`GetDocuments`, parts then assemblies, `Save3(1, ...)` where `GetSaveFlag` and not read-only:
36 saved, the read-only one skipped. (e) A forced rebuild of an assembly, or a saved part placed
in a new assembly, leaves the parts under it dirty (S170's `leftDirtyOwned`, right), so parts
saved before their assemblies were built are left dirty; saved bottom-up after the last forced
rebuild.

Proposed by the sessions: the documents a server import made counted as the server's own;
`doc_save {references:true}` and `doc_save {all:true}` (parts, then assemblies bottom-up,
read-only ones listed as skipped, what stays dirty read back); `doc_close` saying of each
document it took with it whether it was saved. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 8, in two steps: (a) and (b) the documents a server import made counted as its own; (c) to (e) `doc_save {all}` and `{references}`, and `doc_close` saying what it saved (`## Run 2026-11-27`).
Met again 2026-12-08 and 12-09, six times (findings 2026-12-08, "an assembly copied to a new
folder", point 6; "a multibody drum part lengthened", point 3; "a hung macro engine", point 4;
"a hole in a weldment part's plate", point 2; "printed parts edited across a two-stand
assembly", point 3; 2026-12-09, "two driven parts re-parameterised by three equations", point
3), build `20261130-090728`: (d) saved with references by `vba_run` `Save3(1+4)`; (c)
`doc_close {save:true}` returned `"dirty": true` and no word of a save for parts that were
written (file times), twice; (e) a forced rebuild left 80 documents dirty, most of them vendor
parts, and left owned parts saved just before dirty again (10 more `doc_save` calls, each
warning "Re-activated …").
Met again 2026-12-16 ((e); findings 2026-12-16, "a sheet-metal console", point 19; "a turned and
drilled tube", point 9), build `20261214-135811`: a forced rebuild left 37 documents dirty,
foreign ones too, and listed read-only parts from other folders as dirty with access `owned`. A
save of every dirty document ((d)) would have written those: `all` has to leave out what was
opened read-only and what the server did not open by itself.
(f) Sorted out of the entry of 2026-12-20 (the scenario test of group 5, build
`20261220-020103`), point 3; bears on S62 (d) (closed: a path the server owned comes back
owned; a path it wrote as a copy is not counted) and on S230. A part file written by
`doc_save {mode:"copy"}`, never open under that path, then inserted into an assembly the
server made: `doc_open` of it said "already open in SOLIDWORKS (the user's document)",
`access: foreign`, `dimension_set` `NOT_OWNED`. After `doc_activate {allowEdit:true}` (a
backup made) and one `dimension_set`, `doc_close {discard:true}` was refused `NOT_OWNED`
"belongs to the user", so the part could not be closed without saving: the check's scratch
part stayed open in SOLIDWORKS, adopted and changed, to the end of its session. Not reported
`ok`.
Decided 2026-12-20 by the run, not the owner: a file the server itself wrote (a save as or a
copy) is the server's when it is loaded later, and a document adopted by `allowEdit` may be
closed with `discard` by the server that adopted it, because the server's own file holds
nothing of the user's, and the user's word that `allowEdit` stands for covers dropping the
changes the server made under it. Test to start from: a part saved by `doc_save
{mode:"copy"}`, inserted into an assembly the server made, then `doc_open` of it (fails now:
`foreign`); and a document adopted by `allowEdit`, changed, `doc_close {discard:true}` (fails
now: `NOT_OWNED`).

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

### S196 - `asm_mate_add` over-defined: the hint blames the new mate's sides when existing mates conflict, and a failed mate's rollback leaves the component moved - OPEN 2026-12-05

Sorted out of the entry of 2026-12-03 ("an assembly edited: components deleted", points 1 and
2), build `20261130-090728`. (a) A `concentric`, then a plain `parallel` of two planes, to a floating
subassembly in a parent of about 25 mates: `REBUILD_ERROR` "SOLIDWORKS reported an over-defined
assembly", hint "Nothing can move to satisfy it: both sides are fixed or already constrained".
The cause was elsewhere: two existing mates on other components (an in-place mate of a virtual
part and a coincident to a bracket) disagreed by 21.74 mm. A forced `doc_rebuild` read clean
until a new mate made SOLIDWORKS solve the whole set; then 8 to 10 mates with no part in the new
one went to error 51. Found by suppressing one of the pair and reading which components moved.
(b) The failed concentric's rollback said "Rolled back: deleted Concentric3" and left the
subassembly moved 21.74 mm (origin z 37.587 to 59.326), with no word of it; a failed distance
mate in the same session said "moved back". Reported as failed, rightly.

Proposed by the session: on over-defined, the hint lists the other mates that went into error
and says a conflict among existing mates is likely when none of them touches the new mate's
components; the rollback puts the component back, or says it did not. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-05 in the plan, not the owner: the hint lists the other mates in error, and the rollback restores the component's place read before the call or says it did not, because a failed distance mate already moves back and the concentric should not differ (`## Run 2026-11-27`).
Met again 2026-12-09 and 12-10 (findings 2026-12-09, "four subassemblies placed", point 4;
2026-12-10, "a broken rebuild warning traced", point 3), build `20261130-090728`. A distance
mate from a Z-up subassembly's Front plane, horizontal in that placement and parallel to a
coincident already holding it, failed over-defined with the hint "Nothing can move ... both
sides are fixed or already constrained"; the plane across was its Top; rolled back cleanly. A
new case: an `angle` mate between a plane of a part inside a flexible subassembly and a parent
plane failed over-defined with the same hint, no existing mate conflicting; with the
subassembly made rigid and a forced rebuild it held and drove the tilt at 30°, 40° and 50°.
Proposed by the session: the hint names a flexible subassembly among the mate's components.

### S197 - `model_measure` between two components: no distance for parallel planes, no component or component's body taken - OPEN 2026-12-05

Sorted out of the entries of 2026-12-03 ("an assembly edited: components deleted", point 5)
and 2026-12-04 ("shortening a frame's legs", point 2), build `20261130-090728`; bears on S145 and S172
(closed). (a) Two parallel planar faces of two components: `angleDeg: 0, parallel: true` and no
distance; the normal distance was expected. (b) Two components: refused "'a' resolved to
component …, but this parameter needs face or edge or … body"; `{type:"body", component,
id:"B1"}` refused as an unknown id (no tool gives a component's body ids in an assembly).
Workaround, 3 calls: `face_list {component, near, withinMm}` for the faces facing each other,
then face to face.

Proposed by the sessions: the normal distance of parallel planes; a component taken as an
entity (the least distance over its bodies), or a component's body by its name. Local. Not
decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 7, in two steps. Decided 2026-12-05 in the plan, not the owner: (a) the normal distance of parallel planes; (b) a component as an entity and a component's body by name, no new option, because S172 already does the same for a part's body (`## Run 2026-11-27`).
Met again 2026-12-08 (findings 2026-12-08, "an assembly of 18 parts placed by transforms",
point 4), build `20261130-090728`: `model_measure` with two components (`type:"component"`)
refused; clearances worked from `asm_component_list`'s boxes.
Met again 2026-12-12 to 12-17 (findings 2026-12-12, "a two-part subassembly made", point 2; "a
second upright placed", point 4; 2026-12-15, "a read-only check of a large assembly", point 7;
"a second read-only check", points 3 and 15; 2026-12-17, "two small printed parts", point 3),
builds `20261130-090728`, `20261214-135811` and `20261217-164952`: (a) parallel faces with no
distance; in one case `normalDistanceMm` was given beside the nearest points' distance, the
useful pair. (b) no least distance between two components.

### S198 - `sheetmetal_edge_flange` on edges that meet at a corner, kept by `keepOnFailure`, reports only the volume while the feature carries error 51 and the body six faults - OPEN 2026-12-05

Sorted out of the entry of 2026-12-03 ("a check before an export", point 9), build `20261130-090728`.
A four-edge `sheetmetal_edge_flange` kept with `keepOnFailure` carried rebuild warning 51
(`swSketchErrorExtRefFail`), and `model_review` found 6 geometry faults in the body; the call had
reported only the volume. Remade as two flanges of two opposite edges each: no warning, no fault
(+544 085 mm³ against 2 × 455.2 × 498.8 × 1.2 = 544 920).

Proposed by the session: the tool reads the feature's rebuild state and the body check before it
reports, and refuses edges meeting at a corner until it handles them. Local. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-05 in the plan, not the owner: the feature's rebuild state and the body check read and warned of, no refusal of corner edges, because a warning keeps a case SOLIDWORKS may build and a refusal would need its own proof (`## Run 2026-11-27`).
Met again 2026-12-15 and 12-16 (findings 2026-12-15, "a welded tube frame", point 8; "a second
read-only check", point 9; 2026-12-16, "a turned and drilled tube", point 8), build
`20261214-135811`, once reported `ok` without `keepOnFailure`: flanges on adjacent edges in one
call (corners at 90 and 105 deg) gave warning 51 and 6 geometry faults that only `model_check`
or `model_review` found; one edge a call, or opposite edges, built clean, and
`sheetmetal_miter_flange` on the same chain was clean.
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 3), builds up
to `20261218-122110`: `sheetmetal_edge_flange` on three or four edges in one call returned `ok`
with warning 51 only and left 6 geometry faults; the parallel pair in one call and the rest in
another came out clean.

### S203 - `model_measure {type:'body', name, component}` in an assembly is refused as a feature of the component, not as a body in an assembly - OPEN 2026-12-11

Split out of S174 (its "Met again" paragraph, findings 2026-12-03, "a printed sloped cover edited",
point 4), build `20261130-090728`: `model_measure {a:{type:"body", name:"<body>", component}}` in an
assembly refused "'a' resolved to feature '<body>' ... but this parameter needs body" with
`type:"body"` given, the body named after the feature that made it. With `component` the
resolver's name path (`EntityResolver.ByName` -> `InComponent`) takes the name for the component's
feature whatever the type, and `BodyByName` never sees a component. A body is measured in a part
only (S172: "In an assembly, measure faces of its components"), so the call is refused either way;
the refusal names the wrong cause, and S174's hint stays off a reference with a `type` or a
`component`. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S210 - `asm_interference` gives no overlap's box, and whether it lists touching across a subassembly's boundary is not known - OPEN 2026-12-12

Sorted out of the entries of 2026-12-08 ("an assembly of 18 parts placed by transforms", point
2; "a hole in a weldment part's plate widened", point 3) and 2026-12-11 ("a symmetric printed
part", point 8; "a large assembly opened read-only to read component positions", point 6),
build `20261130-090728`; near S152 (closed: a component inside a subassembly named, now warned
of) and S190.
(a) done in the run of 2026-11-27, group 5, split out as S268 (Waiting).
(b) With `includeCoincident`, two new parts were listed touching each other but not touching
parts inside a subassembly they rest on (a coincident mate on those faces); whether touching
pairs across a subassembly's boundary are listed at all is not known.
(c) done in the run of 2026-11-27, group 5, split out as S268 (Waiting).
(d) No box of an overlap: what of one part stands through a plate took three `vba_run` calls
(`GetBox` per component and per face, mapped by `Transform2` by hand), the interference bodies
of `GetInterferences` not reachable late-bound.

Proposed by the sessions: (b) a probe of touching across a subassembly's boundary; (d) each
overlap's box in the result, beside the volume it already cross-checks. Local. Not decided.
(e) done in the run of 2026-11-27, group 5, split out as S268 (Waiting). Its entry also noted
that the same pair was listed once as an overlap and once as a 0 mm3 contact.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5 ((a), (c) and (e);
(b) and (d) group 8). Decided 2026-12-18 in the plan, not the owner: the fix as its step there
says, because it is the smallest change that makes the result true or names the way (`## Run
2026-11-27`).

### S211 - A component loaded from a same-named document of another folder, and no result says so - OPEN 2026-12-12

Sorted out of the entries of 2026-12-08 ("an assembly of 18 parts placed by transforms", point
3; "a hung macro engine carried over", point 2; "a second assembly copied to a new folder",
point 2), 2026-12-09 ("four subassemblies placed", point 6) and 2026-12-10 ("a broken rebuild
warning traced", point 1), build `20261130-090728`. SOLIDWORKS takes an open document for a
reference of the same file name, whatever its folder. `asm_insert` of a subassembly one of
whose parts shares a file name with a part loaded from another folder took the loaded one, its
result silent (`asm_component_list {allLevels}` showed the other path); a copy's references
resolved the same way after `doc_save {mode:"copy"}` and `asm_replace`; `doc_open {readOnly}`
would have done it with documents another server had left open. In a nested assembly the wrong
file broke a mate: `doc_open` reported one unrelated missing reference, `model_review` gave
only "mate not satisfied" (error 51) and `swSketchErrorExtRefFail` on the subassembly; found by
the component's `path` in `asm_component_list` and its box (149 long where the part is 37),
fixed by a copy under a unique name and `asm_replace`. In `vba_run`, `GetDocumentDependencies2`
lists the open document's path, not the stored one.

Proposed by the sessions: `asm_insert`, `doc_open` and `model_review` warn when a component's
loaded path differs from the path stored in its assembly, or when two loaded documents of one
file name come from different folders. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 11), builds
up to `20261218-122110`: a worse case: a subassembly inserted while a sibling just deleted was
still loaded took three same-named parts from the sibling's folder, no warning; closed and
reopened, the paths were right.

### S212 - `doc_pack` refuses an assembly whose reference was already missing before the copy - OPEN 2026-12-12

Sorted out of the entry of 2026-12-08 ("an assembly copied to a new folder with every part it
uses", point 1), build `20261130-090728`; bears on S176 (`doc_pack` `VERIFY_FAILED` for right
copies) and S65 (h) (no repoint of references). `doc_pack {flatten:false,
includeDrawings:false}` on an assembly whose one vendor part references a file already missing
on disk (`doc_open` reported it in `missingReferences`): refused `INVALID_ARGUMENT` "Pack and
Go would leave out <a vendor library part>, so the copies would still reference them", with no
way to tell the tool the reference was missing before. Workaround: the 24 files copied by the
shell, every document closed, one `vba_run` of `GetDocumentDependencies2` and
`ReplaceReferencedDocument` over the copies (33 references repointed, each `True`), checked by
the loaded paths after `doc_open` of the copy. `doc_pack` on the assembly opened read-only was
refused, as its description says (a close and a reopen).

Proposed by the session: an option to leave a reference already missing as it is, named in the
result. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 10. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S213 - `asm_component_move` refuses a child of a flexible subassembly, which no tool moves in the parent - OPEN 2026-12-12

Sorted out of the entry of 2026-12-08 ("an assembly copied to a new folder with every part it
uses", point 4), build `20261130-090728`. A part grew; a child of a flexible subassembly with
no axial mate stayed where it was in the top assembly while its neighbours followed.
`asm_component_move` on it: refused "'…' is inside subassembly '…', which moves as one. Hint:
Move '…' instead.", which a flexible subassembly does not. Left as found.

Proposed by the session: moving a child of a flexible subassembly in its parent. Local. Not
decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 10. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S214 - `vba_run` leaves SOLIDWORKS in states later calls do not report: a macro engine hung for every later run and server, a feature left rolled back - OPEN 2026-12-12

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

### S215 - `feature_delete` leaves absorbed sketches and their equations that its dry run listed as going, and a failed verify leaves the features deleted - OPEN 2026-12-12

Sorted out of the entries of 2026-12-08 ("a multibody drum part lengthened", point 2; "a
printed disc part edited", point 2; "a body taken out of a multi-body printed part", point 1),
build `20261130-090728`; S85 the other way round (the real call removing more than the dry run
said), and S64 (d) (closed 2026-11-14: a failure that changed the model) met again in another
form. `feature_delete {deleteAbsorbed:true, deleteEquations:true}`: the dry run listed every
absorbed sketch as going; the real call warned "'<sketch>' (absorbed by <cut>) was expected to
go but is still in the model", for through-all or up-to-surface cuts whose parents included
another deleted feature (the boss they cut, a cut their end face was on), and its `equations`
list was silent on the five equations left on two such sketches. Once (the disc) the call
failed `VERIFY_FAILED` "... still exist after the delete" with the two features deleted and not
restored and an equation on one of them left in spite of `deleteEquations`; there the dry run
had listed the sketches as `keptAbsorbed`. A fillet whose edges were on the deleted cuts, not
in the dry run, was left with error 51 (said plainly). Workaround each time: a second
`feature_delete` and `equation_delete`, 2 calls.

Proposed by the sessions: absorbed sketches the call cannot remove are deleted in a second
pass, or the call refused before anything is deleted; `deleteEquations` applies to what was
removed when the verify of the rest fails, and equations left are listed (`keptEquations`); the
dry run lists a feature that will lose its references, as it lists children. Local. Not
decided.
Met again 2026-12-13 to 12-18, four times (findings 2026-12-13, "a printed part's twelve
features", point 2; 2026-12-15, "a read-only check of a large assembly", point 13; 2026-12-16,
"a sheet-metal console", point 14; 2026-12-18, "a frame's revision", point 3), builds
`20261130-090728`, `20261214-135811` and `20261217-164952`: the sketches and their equations
(10, and 2) left, warned of, a second call each. On a sheet-metal part's Sheet-Metal feature,
base-flange plane and Flat-Pattern `VERIFY_FAILED` "'?' still exist" on 4 of 4 parts though
every named feature was gone: the '?' names nothing.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 8), builds up
to `20261218-122110`: `feature_delete` on a copied sheet part's features said "'?' still exist"
though they were gone, and left the absorbed sketches with equations that gave error 51; a
second call with `deleteEquations:true` cleared them. A cut's delete also took the part's
Sheet-Metal feature, warned.

### S216 - `equation_set`'s bare-number warning fires on counts and factors, once per row - OPEN 2026-12-12

Sorted out of the entries of 2026-12-08 ("a multibody drum part lengthened", point 4; "a
one-lane printed part widened", point 4; "a printed drum's hub rebuilt", point 4; "a body taken
out", point 2) and 2026-12-09 ("two driven parts re-parameterised by three equations", point 2;
"a printed part's lane features cut", point 3), build `20261130-090728`. "Bare number(s) 5 in
'5' are in the document's units; write units … unless they are counts or factors" fired on a
count global (`Lanes = 5`) at each change, on a count expression (`("Lanes" - 1) / 2 + 1`), on
divisors and a function's argument (`"PCD" / 2 / sqr(2)`, four times for four rows), and on the
`1` in `sqr(1 + s ^ 2)` and `(1 - x / y)`, five times. The warning exempts counts and factors
in its own words. Noise; the results were right.

Proposed by the sessions: no warning for a number that divides, multiplies, adds to a unitless
term or is a function's argument, or for a whole number set to a global with no unit; one
warning per call for the same text. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S217 - A pattern's or mirror's area line warns of overlap where the copies coincide with geometry already there by design - OPEN 2026-12-12

Sorted out of the entries of 2026-12-08 ("a one-lane printed part widened", point 2) and
2026-12-10 ("(later): a part's cuts rebuilt", point 4), build `20261130-090728`; S84 and S119
(closed 2026-11-22) and S167 (closed 2026-11-30) in other forms. `feature_pattern_linear` of
two cuts and two bosses warned "The new faces' area is 0.479 x 2 seed copies: instances
overlap, merge or are clipped." though every instance's faces matched the seed's area for area
and the volume per instance matched to 0.06 mm³; `feature_mirror` of those patterns warned the
same at 0.554 and "8 of 70 instance faces were not found where expected", where the mirrored
cuts and bosses fell on existing geometry by design and the volume added was exact. A mirror of
four cuts warned 0.923 with volume, face count and a second set agreeing. Reported `ok` with
the warnings; the results were right.

Proposed by the session: a copy that coincides with geometry already there named as such, not
as a possible fault (the volume per instance against the seed's tells them apart). Local. Not
decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 10. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S218 - `asm_insert` into a new assembly not yet saved fails, the hint blaming the file - OPEN 2026-12-12

Sorted out of the entry of 2026-12-08 ("an assembly of 18 parts placed by transforms", point
1), build `20261130-090728`. `asm_insert` of a saved part (not open) into an assembly just made
by `doc_new` and never saved: "FEATURE_FAILED: asm_insert: SOLIDWORKS did not insert
'….SLDPRT'. Hint: Check that the file opens in SOLIDWORKS (doc_open) and is not this assembly's
parent." After `doc_save {mode:"as"}` of the assembly the same call and 17 more worked; into a
second unsaved assembly an assembly already open went at once. Which of the two (the unsaved
assembly, the file not yet loaded) is the cause was not probed. One call lost.

Proposed by the session: a probe of which; then the hint names a save of the new assembly
first, or the server loads the file or saves the assembly itself. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 10. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S220 - A subassembly's name as `face_list`'s component filter matches none of its children's faces, unsaid - OPEN 2026-12-12

Sorted out of the entries of 2026-12-08 ("two subassemblies of a top assembly swapped", point
3), 2026-12-09 ("four subassemblies placed", point 3, part) and 2026-12-12 ("two new printed
parts", point 4, part), build `20261130-090728`; S190's case (Waiting: a named subassembly in
`asm_interference` matching its children) in another tool. `face_list
{where:{component:"<sub>-1", extreme:"-y", surface:"plane"}}` returned `faces: [], total: 0`
with no hint; with `"<sub>-1/<part>-1"`, or with `near`, it found the face. Met three times.

Proposed: a named subassembly matches its descendants' faces, as S190's fix reads names, or a
hint names the nested form. Local, small. Not decided.
Met again 2026-12-12 and 12-15 (findings 2026-12-12, "a second upright placed", point 1;
2026-12-15, "a welded tube frame", point 17), builds `20261130-090728` and `20261214-135811`:
`total: 0` for subassemblies of 14 and 29 components; read as "nothing there", it would have
passed a clearance.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 24), builds
up to `20261218-122110`: `face_list` with a subassembly as `component` gave 0 faces and no hint;
seven walls took twelve calls.

### S221 - `drw_views_standard` with an explicit scale lays the views at default places that run off the sheet - OPEN 2026-12-12

Sorted out of the entry of 2026-12-08 ("a small machined bracket (six features) and its A3
drawing", point 3), build `20261130-090728`. `drw_views_standard {scale:"1:1"}` on an A3 sheet
placed the front and right views partly off the sheet, with a warning ("runs off the sheet ...
they fit at 1:1.169642 or less"), so not a false `ok`; four `drw_view_edit move` calls laid
them out by hand at 1:1, each move's overlap check clean.

Proposed by the session: with an explicit scale, the views laid out from the sheet's drawable
area and the title block's box, or the warning saying which views to move where. Local. Not
decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 10. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S222 - A dimension's clearance check reads its text box only: a dimension line into the title block passes as clear - OPEN 2026-12-12

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-08 ("a small
machined bracket (six features) and its A3 drawing", point 6), build `20261130-090728`; bears
on S136 (a "no overlaps" result that missed an overlap). A horizontal chain dimension placed 8
mm below the title block's top edge, its text left of the block, had its dimension line and
arrow end inside the block's left edge; `drw_dimension_add` and `drw_annotation_edit move` both
reported it "clear of ... the title block". Found by the owner on the sheet; the PDF the
session read had passed it. Fixed by moving the view up 8 and the text above the block.

Proposed by the session: the clearance check takes the extent of the dimension's lines and
arrows, not only its text. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S223 - `feature_pattern_circular`'s check reads the same for both senses - OPEN 2026-12-12

**A result reported `ok` while misleading.** Sorted out of the entry of 2026-12-08 ("two
printed parts from a written plan", point 1), build `20261130-090728`. A rib seeded at 12
o'clock, `count:3`, `equalSpacing:false`, `totalAngleDeg:60`, about a cylindrical face along Y:
the copies went to the +X side, where the plan wanted -X, and the check read "instance faces at
the expected positions: 6/6 (3 x 60° about [0, 1, 0])". Made again with `reverse:true`, the
copies went to -X and the check read the same words. Only `face_list {near}` on the wanted side
told them apart. In another entry of the same day ("a printed disc part edited", point 3) the
line read "counter-clockwise: the instances at +114° from the seed" without `reverse`, so the
sense is named in some forms and not in this one.

Proposed by the session: the check names the side of the first copy in model terms (its
centroid's direction from the axis, or the signed angle about the axis's world direction).
Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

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

### S225 - A boss with `merge` on joins bodies beyond the one it touches, the result giving only the body count - OPEN 2026-12-12

Sorted out of the entry of 2026-12-08 ("a printed drum's hub rebuilt as a body apart", point
2), build `20261130-090728`. A tube extruded from a flange's top face, the flange a body of its
own lying on a floor of the main body: `bodyCountDelta: -1`, the tube, the flange and the main
body now one. Seen from that number alone; reported right. Workaround: the tube and every later
hub feature made `merge:false`, joined at the end by `body_combine`.

Proposed by the session: when `merge:true` lowers the body count by more than the feature's own
body, the result names the bodies it joined. Local, small. Not decided.
Met again 2026-12-15 and 12-16 (findings 2026-12-15, "a second read-only check", point 12;
2026-12-16, "a sheet-metal console", point 5), build `20261214-135811`: a head merged the plate
its stem stood on, and a chain of touching bodies became one, `bodyCountDelta` the only sign.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 10. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S226 - `sketch_info` lists no free sketch point and no arc's mid point, and `sketch_delete` leaves a virtual sharp's point unsaid - OPEN 2026-12-12

Sorted out of the entries of 2026-12-09 ("two printed parts of a fixed pair re-mounted", point
1) and 2026-12-11 ("a symmetric printed part", points 3 and 9, part), build `20261130-090728`;
S205 (Waiting) lists relations, not points. (a) In a fully defined sketch a dimension had been
placed to the virtual sharp of a line and an arc; `sketch_delete` of that line and two arcs,
then the dimension deleted, left the sharp's point as a free sketch point. The sketch read
`under` from then on, and `sketch_info` lists segments only, so nothing named the point; found
by `vba_run` (`GetSketchPoints2`), removed by `sketch_delete {at, type:"sketch_point"}`. Cost 4
calls. (b) `sketch_info` gives an arc its start, end and centre only, no mid point or sweep, so
whether a slot's end arc bulged out or in could not be told; the slot was redrawn, which turned
out not to be needed.

Proposed by the sessions: `sketch_info` lists free points and an arc's mid point;
`sketch_delete` names the points it leaves orphaned. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 10. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S227 - `equation_set` refuses rows that hold apart or in another order, its hint blaming the expression or S92's state - OPEN 2026-12-12

Sorted out of the entries of 2026-12-09 ("a bolt hole moved by a new global", point 1) and
2026-12-10 ("(night): a printed part's holes and a cut resized", point 1), build
`20261130-090728`; bears on S92 (a) (a hint that blames the expression), not on its state: the
globals read right before and after. (1) A new global `<gap>` = 8mm and an existing global
rewritten to read it, in one call: held. Then `<gap>` = 9mm alone: `VERIFY_FAILED` "SOLIDWORKS
kept the previous equation "<gap>" = 8mm and did not take 9mm (a value the dimension can't
have, such as 0?)", the hint on the expression. With the dependent row restated in the same
call it was taken, and set back. The row reading `<gap>` stood above it in the list (the new
global appended below). (2) Two rows, one redefining a rectangle's offset and one a new
equation on its length, together a valid rectangle: `FEATURE_FAILED: SOLIDWORKS rejected the
equation ... Rolled back`, the hint naming syntax and a restart; the same rows one per call,
the length first, held. Neither reported `ok`.

Proposed by the sessions: a refusal names a dependent row that stands above the variable it
reads, and the workaround (restate it in the same call); a refused batch is tried row by row
before it is rolled back, or the hint says the rows may hold apart. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S228 - `sketch_constrain`'s point references: an `{at}` meant as a point taken as a segment for a point dimension, a bare `{at}` refused naming face, edge or vertex, a dimension between points 0 apart failing unexplained - OPEN 2026-12-12

Sorted out of the entries of 2026-12-10 ("a printed U-shaped part", point 2), 2026-12-11 ("a
symmetric printed part", point 11) and 2026-12-12 ("two new printed parts", point 1), build
`20261130-090728`. (a) **Reported `ok` while wrong**: a vertical dimension from
`{name:"origin"}` to `{at:[0,43.5]}` (the point was at `[1,43.5]`, the session's slip) came
back "value reads back 43 mm" with the warning "no segment exactly at [0, 43.5]; used Line1,
0.05705 mm away": the dimension went to the slanted line as a perpendicular distance and the
point solved to 43.065; the "geometry measures" check every other step carried was missing. +2
calls. (b) A point given as `{at:[0,0]}`, as the `entities` description reads ("sketch points
{at:[x,y]}"), was refused "'at' needs a 'type' (face, edge or vertex) here"; with
`type:"sketch_point"` it worked. The hint does not name `sketch_point`. (c) A horizontal
dimension between the origin and a point straight above it, `valueMm` 20.36, failed "SOLIDWORKS
created no horizontal dimension ... Check that the entities can carry this dimension": the two
points stood 0 apart horizontally when it was made. Worked round by dimensioning the adjacent
line.

Proposed by the sessions: (a) when an `{at}` meant for a point dimension (`vertical`,
`horizontal`) resolves to a segment, refuse, or name the segment and what it will measure in
the check; (b) a bare `{at}` in an open sketch resolves to a sketch point, or the description
and the hint name `type:"sketch_point"`; (c) the hint names a zero current distance, or the
point is nudged first. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S230 - Documents an earlier server process opened cannot be closed on the user's word, and a `vba_run` that closes its own target returns `ENTITY_STALE` - OPEN 2026-12-12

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

### S232 - `constrained` reads "under" for a component held by distance mates - OPEN 2026-12-12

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

### S233 - A parent keeps reading a stale subassembly after the save and the forced rebuild its warning asks for - OPEN 2026-12-12

Sorted out of the entry of 2026-12-10 ("(late): a part inserted into an open subassembly",
point 1), build `20261130-090728`, which has S169's fix (S148 (a), closed 2026-11-30: the
warning). A part inserted by `asm_insert` into a subassembly open in its own window, saved in
place (verified); the parent given `doc_rebuild {force:true}` (no errors, `leftDirtyOwned`
naming the subassembly again). `asm_component_list` and `asm_interference` on the parent read
11 children against 12, with the warning "doc_save it, then doc_rebuild {force:true} this
assembly, and read again"; doing exactly that, twice, and once a save with no rebuild after it,
gave the same count. Each forced rebuild left the subassembly dirty again. `view_screenshot`
showed the new part in place: the graphics had it, the API's component tree did not.
`asm_interference` on the new part failed `ENTITY_NOT_FOUND`, and the parent's run did not
check it. No call reported success wrongly.

Proposed by the session: when the counts still differ after the save and the rebuild, the
warning gives a step that works, or the tool does it (the parent closed and reopened, or the
subassembly component reloaded, `ReloadOrReplace`). Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 12), builds
up to `20261218-122110`: `asm_interference` called a subassembly stale after a save and a forced
rebuild; only a close and reopen cleared it.

### S234 - `feature_fillet` with `propagate:false` rounds a longer edge than the one picked - OPEN 2026-12-12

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

### S235 - No tool reads what the user has selected in SOLIDWORKS - OPEN 2026-12-12

Sorted out of the entry of 2026-12-11 ("a symmetric printed part", point 13), build
`20261130-090728`. The user asked "can you see the edges I picked?"; `vba_run` read them
(`SelectionManager.GetSelectedObjectType3`, `GetCurveParams2`, start and end in metres, the
locale's decimal comma in `Format`), a first try failing on an escaped `&`.

Proposed by the session: a `selection_list` tool giving each selected entity's type, id, pick
point and component. Local, a new tool. Not decided.
Decided 2026-12-18 by the owner: not in the run of 2026-11-27, an option offered for it and not
taken; stays Open.

### S239 - `drw_center_marks` adds a second mark on holes that already have one, reported `ok` - OPEN 2026-12-17

Sorted out of the entry of 2026-12-17 ("scenario test of S238"), point 7, build
`20261217-164952`. On a view whose ten holes already had their center marks, inserted with the
view, the call added 10 more: `before` 10, `after` 20, `added` 10, no warning. Reported `ok`
while the drawing holds two marks on each hole.

Proposed: holes already marked are skipped and counted, or the call warns when a view had marks
before it. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S241 - `doc_open` takes 5 to 6 s for a small file while many documents are loaded - OPEN 2026-12-17

Sorted out of the entry of 2026-12-17 ("scenario test of S238"), point 4, build
`20261217-164952`. With about 184 documents loaded, `doc_open` of a small part or a two-part
assembly took 5.2 to 6.4 s, where the other calls on that part took 0.4 to 1.3 s and a STEP
import 1.9 s. S238 (closed) left `OwnedLoaderOf` (`DocumentRegistry.cs`), `OpenService` and
`TopDownService` comparing new documents with the open ones pair by pair; that this is the cause
is not measured.

Proposed: those three matched through S238's `OpenIndex`, after a count of the reads `doc_open`
makes. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S242 - `equation_set` refuses `sqrt` and a decimal with `deg` with a hint on syntax, and warns for the form it needs - OPEN 2026-12-18

Sorted out of the entries of 2026-12-12 ("a printed part of 12 features with arcs", points 1 and
2) and 2026-12-13 ("a printed part's twelve features", point 1), build `20261130-090728`. A
global with `sqrt(...)`: `FEATURE_FAILED` "Check the syntax", where SOLIDWORKS' function is
`sqr()`; four calls. A global with `sin(5.5deg)`: "SOLIDWORKS kept the previous equation", while
`sin(5.5)` took, with the warning "Bare number(s) 5.5 ... write units (60mm, 30deg)", the form
just refused. A dimension's equation `"<angle>" + 5.5deg` was refused and took the batch of 13
down, `+ 3deg` and `+ 11deg` taken: a decimal followed by `deg` fails, a whole number passes.
Bears on S216 (the bare-number warning) and S227 (a hint that blames the expression).

Proposed: the hint names `sqr` when the expression holds `sqrt`, and the bare form when it holds
a decimal with `deg`; no bare-number warning for an angle's decimal. Local, small. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S243 - A cylindrical face's axis cannot be a mate entity: `type:"axis"` with `at` is refused - OPEN 2026-12-18

Sorted out of the entry of 2026-12-12 ("a printed part of 12 features with arcs", point 4),
build `20261130-090728`. `asm_mate_add` with `{component, type:"axis", at:[...]}` on a hole's
face: "'at' works for face, edge, vertex and sketch_point; use 'name' for axis". A reference
axis per hole was added to the part, four calls.

Proposed: `type:"axis"` with `at` on a cylinder or a cone resolves to its axis. Local. Not
decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S244 - `asm_structure {kind:"form"}` fails its check and leaves the parts in an unsaved virtual subassembly - OPEN 2026-12-18

Sorted out of the entry of 2026-12-13 (4), point 4, build `20261130-090728`. `form` of four
top-level parts with mates among them and to a fifth, with `saveTo`: `VERIFY_FAILED: Not in the
subassembly afterwards: <the four>`, while the assembly then held a virtual subassembly with the
four as its children, and no file at `saveTo`. Nothing was rolled back. `asm_structure
{kind:"dissolve"}` put them back under new instance numbers, mates kept. The check likely looks
the parts up by the names the form renumbers.

Proposed: the check follows the components, not their names; a form that fails is dissolved, or
its leftover named. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 10), builds
up to `20261218-122110`: `asm_structure` form with several instances of one part,
`VERIFY_FAILED` though right; the instances had been renumbered.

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

### S247 - Right edge flanges and bends are refused: their checks read the whole part's box - OPEN 2026-12-18

Sorted out of the entries of 2026-12-15 ("a welded tube frame", point 8) and 2026-12-16 ("a
sheet-metal console", point 2; "a turned and drilled tube", point 7; "fixes to sheet-metal
parts", point 1), build `20261214-135811`. `sheetmetal_edge_flange` whose flange lies inside the
part's existing box: `VERIFY_FAILED` "the model grew 0 mm along the sheet normal, expected about
20 mm", every time, the flange right to 0.15 mm3; every such call needed `keepOnFailure` and a
volume read. `sheetmetal_bend` refused a second bend back toward the first leg ("reaches
0.310938 mm ..., expected about 285.261678") and a 105 deg fold inward, both right to 0.001,
with "Rollback incomplete: 1 new feature(s) remain" where `feature_list` showed none, and a hint
naming "the other fixed side" where `flip` was the fix. Three times a valid edge gave
`ENTITY_STALE` first. The check is in `SheetMetalService.cs`, `SheetMetalService.Bend.cs` and
`SheetMetalService.Miter.cs`.

Proposed: the growth measured on the new flange's or leg's own faces, not the part's box. Local.
Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 1), builds up
to `20261218-122110`: 7 of 9 right flanges in one part, the second of two symmetric bends and a
U's second flange answered `VERIFY_FAILED` ("the model grew 0 mm", "reaches 0 mm farther off the
face, expected about 17.06"), each kept by `keepOnFailure:true` and checked against a hand
figure; once "Rollback incomplete: 1 new feature(s) remain" with none in the tree.

### S248 - `sheetmetal_flatten` gives a tilted flat's size and thickness from the axis-aligned box, reported `ok` - OPEN 2026-12-18

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-15 ("a welded tube
frame", point 10) and 2026-12-16 ("a sheet-metal console", point 1; "a read-only check of a
finished drum", point 1; "a second read-only check", point 2), build `20261214-135811`. A sheet
of 1.2 mm on a tilted plane: `flatSizeMm` 586.99 x 142.92 and `thicknessMm` 48.2 for a blank of
586.99 x 150.11; on others a "thickness" of 8.5, 16 and 125 beside `sheet.thicknessMm` 1.2. A
check line says only that the flat may lie skew. Three parts could not be read for their blank.

Proposed: the size measured in the flat's own plane, the thickness the sheet's. Local. Not
decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 4), builds up
to `20261218-122110`: a tilted base plate's flat read with a thickness of 14 to 125.

### S249 - An edge flange's profile is not tied to its edge: a wider base leaves it at its old length, reported `ok` - OPEN 2026-12-18

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-15 ("a read-only
check of a large assembly", point 16) and 2026-12-16 ("a turned and drilled tube", point 8;
"fixes to sheet-metal parts", point 2), build `20261214-135811`. `sheetmetal_edge_flange`'s
profile sketches carry no relations: a base made wider per configuration left the flanges at
their old length, the rebuild clean, the volume 73 514.7 against about 92 242; another width
change failed them (error 51). Workaround: a dimension on each flange sketch's end, set per
configuration. A base's segments deleted and drawn again broke the flanges on them, and no tool
re-points one.

Proposed: a probe of relating the profile's ends to the edge's as the flange is made, so it
follows; else the result says it does not follow. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 4), builds up
to `20261218-122110`: a flange's profile not tied to its edge, so a sheet part could not take a
second set of sizes.

### S250 - Reads that SOLIDWORKS makes by a change are refused on a read-only document: `config_activate`, `sheetmetal_flatten` - OPEN 2026-12-18

Sorted out of the entries of 2026-12-15 ("a welded tube frame", point 10; "a read-only check of
a large assembly", point 3; "a second read-only check", point 1) and 2026-12-16 ("library
finishes", point 5; "a read-only check of a finished drum", point 4), build `20261214-135811`.
Both refuse a document opened read-only (`NOT_OWNED`): reading another configuration of a large
assembly took a close and a reopen, minutes each; a flatten check of 11 parts opened each one
editable and closed it discarding, or worked on renamed copies.

Proposed: both allowed on a document this server opened read-only, the configuration or the fold
put back for a flatten, since nothing is saved there. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 9. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 18), builds
up to `20261218-122110`: `config_activate` and `sheetmetal_flatten` refused on a read-only
document. Also: `doc_open {configuration}` of another configuration just after closing the same
file crashed SOLIDWORKS once (`NOT_CONNECTED` after 14.6 s); after a restart the same call took
16 s.

### S254 - `asm_mate_add {type:"symmetric"}` fails on planes facing opposite ways and on two faces of one component, the hint naming neither - OPEN 2026-12-18

Sorted out of the entries of 2026-12-15 ("a welded tube frame", point 17) (build
`20261214-135811`) and 2026-12-17 ("two bought-part placeholders", point 2) (build
`20261217-164952`). Two components' planes with anti-aligned normals about an assembly plane:
`FEATURE_FAILED` "SOLIDWORKS created no symmetric mate ... (it reported an unknown error (status
0))", the hint naming only the entity forms. Two faces of one component are refused. Worked
round by a distance mate and two coincident ones.

Proposed: the other alignment tried once; the hint names alignment and the one-component case.
Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S255 - `asm_component_list`'s `mates` leaves out mates to a subassembly's children, and `asm_mate_list` gives faces with no position - OPEN 2026-12-18

**A result reported `ok` while misleading.** Sorted out of the entries of 2026-12-15 ("a welded
tube frame", point 17) and 2026-12-16 ("library finishes", point 8), build `20261214-135811`.
`mates` read 0 where four mates hold a subassembly by its parts, and 2 where 3 hold it; a check
took the figure for an error in a document. `asm_mate_list` gives face ids with no position,
each needing a `model_measure`.

Proposed: the count takes mates that name a descendant; each entity of `asm_mate_list` carries
its point. Local, small. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S256 - `dimension_set` of three dimensions of one sketch hung SOLIDWORKS - OPEN 2026-12-18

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

### S259 - `asm_replace` with `reattachMates` left all 12 mates in error for a part with the same holes on the same origin - OPEN 2026-12-18

Sorted out of the entry of 2026-12-16 ("a sheet-metal console", point 3), build
`20261214-135811`. All 12 came back in error 51, a forced rebuild did not repair them; deleted
and made again, 13 calls. A copy of the old part under a new name keeps every mate (60 of 60,
and 9 and 90 of 90: findings 2026-12-16, "fixes to sheet-metal parts", point 6; 2026-12-18, "a
frame's revision", point 11), so the likely cause is that the mates follow the faces' own ids,
which a part modelled anew does not have; not probed.

Proposed: a probe of re-pointing a mate to the face at the same place; else a warning before the
replace that the mates of a part not copied from the old one will fail. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 8. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S260 - `feature_fillet` on edges of several bodies rounds one body and reports success - OPEN 2026-12-18

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-16 ("a sheet-metal
console", point 4), build `20261214-135811`. One body rounded, `error 13
(swFeatureErrorFilletNoEdge)` among the warnings and a third of the volume; `feature_chamfer` in
the same case is refused and rolled back. One feature a body holds. (b) On every rim of a plain
disc it warns "0 mm wide ... the round reaching 6 mm into it", wrongly (S124's warning, closed).

Proposed: refused as the chamfer is, naming the bodies, when an edge asked for has no round; (b)
the width of a disc's face read across it. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S261 - `model_info` gives a mass with no material set and does not say so - OPEN 2026-12-18

**A result reported `ok` while misleading.** Sorted out of the entry of 2026-12-16 ("a
sheet-metal console", point 20), build `20261214-135811`: the mass at density 1000 with no
warning beside it. Near S30 (closed).

Proposed: `model_info` says that no material is set beside the mass. Local, small. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 10. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S262 - `drw_center_marks` adds 0 marks after many drawings in one SOLIDWORKS session, until a restart - OPEN 2026-12-18

Sorted out of the entry of 2026-12-17 ("center marks that stop in a long SOLIDWORKS session",
points 1 to 5), on the core of build `20261217-164952`. After about 18 drawing tests and 12
repeats in one session the call added 0 on a plain hole seen face-on, with its hint and no
error, and every call after it too; notes, tables and balloons went on. Not from S238's change:
the same with the flag never set. A restart cures it. Bears on S92 and S109, states a long
session falls into.

Proposed: 0 marks on a view that shows a circular edge face-on warns and names the restart.
Local, small. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 7. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

### S264 - The over-defining refusal names no free end point when no segment is under-defined, and a model edge only as "a model entity" - OPEN 2026-12-18

Sorted out of the entry of 2026-12-18 (the scenario test of group 4, build `20261217-164952`),
points 2 and 5; a case S143's and S205's tests never had (both held there and closed). (2) Three
lines of a U each `fix`, a horizontal dimension on the bottom line: the refusal named what
defines the line ("fix: Line2; fix: Line1; fix: Line3"), the sketch read `under`, and the
refusal gave no sentence on what is under: what was free were the top ends of the two fixed side
lines, end points and no segment (a vertical 30 on one of them was then taken). S143's question,
which of the two reads to believe, stays open when what is free is an end point. (5) The
over-defining refusal names a model edge "a model entity" ("coincident: a model entity, Line1
end") where `sketch_info` of the same relation names it "edge E2". Not reported `ok`: refusals
that say too little. Bears on S143 and S205 (closed). Local.
Decided 2026-12-18 by the run, not the owner: a new item, as a case S143's and S205's tests
never had; taken into the run of 2026-11-27, first in group 10, default model, test first: the
refusal and `sketch_info` name the free end points when no segment is under-defined, and the
refusal names a model edge by its `edge_list` id as `sketch_info` does. Test to start from: the
U of point 2 (fails now: no sentence on what is under) and point 5's coincident to a model edge
(fails now: "a model entity").

### S265 - `model_measure` of a plane and a body skips the faces that give no distance, so a plane through the body reads 50, reported `ok` - OPEN 2026-12-18

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-18 (the scenario test
of group 4, build `20261217-164952`), point 3. `model_measure {a:{name:'right'}, b:{type:'body',
name}}` on a 100 × 20 × 60 block centred on the origin read `distanceMm` 50, `nearestFace` an
end face, `parallel: true`, reported `ok`. The Right plane cuts the body through its middle: the
distance is 0. The plane against a face perpendicular to it gives an angle and no distance, so
the least over the faces kept only the two parallel end faces. Bears on S172 (closed: a body's
least distance taken over its faces). Local.
Decided 2026-12-18 by the run, not the owner: taken into the run of 2026-11-27, first in group
8, default model, test first, because it is a result reported `ok` while wrong in S172's code
(`MeasureService.cs`), which the run's order puts first: the body's least distance counts a face
that crosses or touches the plane as 0, and a face that gives no distance is measured otherwise,
never skipped. Test to start from: the 100 × 20 × 60 block centred on the origin against the
Right plane, 0 expected (fails now: 50).

### S266 - `model_measure` of a sketch arc and a cylindrical face gives the centre-to-axis distance as `distanceMm`, reported `ok` - OPEN 2026-12-18

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-18 (the scenario test
of group 4, build `20261217-164952`), point 4. `model_measure` of a sketch arc against a hole's
cylindrical face read the arc's centre-to-axis distance as `distanceMm`, with `arcOption:
"minimum"`, reported `ok`: an arc of r 4 centred 4 mm from a Ø5.5 hole's axis, spanning ±60° on
the far side, gave 4 (its nearest points, the arc's ends, are 8·cos 30° − 2.75 = 4.178 from the
wall); an arc of r 10 whose middle passes 6 mm from the axis gave 4 as well (true 3.25),
`distanceMm` equal to `centerDistanceMm` both times. No crossings were reported off the arc
(S173's arc case held). Bears on S173 (closed). Local.
Decided 2026-12-18 by the run, not the owner: taken into the run of 2026-11-27, group 8, second
after S265, default model, test first, because it is a result reported `ok` while wrong in the
same code: `distanceMm` is the least distance over the arc's own span. Test to start from: the
entry's two arcs, 4.178 and 3.25 expected (fails now: 4 both).

### S270 - `sheetmetal_bend` moves its bend line's ends onto a nearby origin or vertex with a relation, reported `ok` - OPEN 2026-12-19

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-19 ("an unattended
run of four days", point 2), builds up to `20261218-122110`; S140's fault (closed: `sketch_add`
warns of a point the solve moved) through another tool, and S80 (b)'s merge. `sheetmetal_bend`
moved its line's start onto the part's origin, 0.26 mm away, with a coincident relation, and
reported `ok`: three bends 0.26 mm off. It also snapped to a vertex 0.4 to 0.6 mm away, the fold
then up to 1 mm off under a generic `VERIFY_FAILED`. Workaround: a blank vertex exactly on the
bend line, or the line redrawn in the bend's sketch with its ends fixed. The side it folds to
follows the material, not the sketch normal, which the description does not say.

Proposed: the bend line's ends compared with where the solved sketch has them and a warning
naming the relation when one moved (S140's check), or no relation to an origin or vertex the
line was not on; a clause in the description on the side it folds to. Local. Not decided.
Decided 2026-12-19 by the owner: taken into the run of 2026-11-27; its group and step are the
plan's, as items added to a run in progress (`backlog:plan`), not yet written.
Decided 2026-12-19 by the owner (the run's fourth answer): both, the bend line drawn with
`AddToDB` on so nothing snaps, and its ends read back with a warning (S140's check) as a
guard; the description's clause on the fold side paid for by trimming. Group 7, after S247
(`## Run 2026-11-27`).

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

### S231 - SOLIDWORKS lost over COM `0x800706B5`: `sw_status` answers the raw `INTERNAL` error, and after a reconnect `NOT_CONNECTED` says "still starting" - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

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

### S273 - S150 (a): a leftover `SLDWORKS.exe` of a closed SOLIDWORKS, windowless and out of the running object table, read as "may still be starting" - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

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

### S189 - A SOLIDWORKS started from its exe never enters the running object table: `NOT_CONNECTED` says "still starting" for minutes - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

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

### S274 - S150 (b): `sw_status` gave the start time of the first `SLDWORKS.exe` found beside the attached pid, and named no other - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

S150 (b), split out of S150 (closed with it: its last point) in the run of 2026-11-27, group 6.
Finding of 2026-11-25, build `20261124-174916`: with two `SLDWORKS.exe` alive (a windowless
leftover started 14:44 and the one the server was attached to, started 18:42:33), `sw_status`
gave `solidWorksStarted` "14:44:02", the leftover's; a later one in the same session read
18:42:33. Reported `ok`; a session asking "was it restarted" of the field could be answered by
the wrong process. Proposed by the sessions: report the attached process's id and start time and
list any other `SLDWORKS.exe` as leftovers.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 6 (`## Run 2026-11-27`).
Cause: `SessionService.StatusAsync` read the start time once at its start, from
`SwSession.ProcessId`, which is the attached pid only after an attach and otherwise the first
`SLDWORKS.exe` found; when that very call did the attach (the first `sw_status` of a server
process, or after a detach), the pid was read after it and the start time before, so the two
could belong to different processes. No other `SLDWORKS.exe` was named anywhere.
Decided 2026-12-20 by the run, not the owner: pid and start time are read again at every answer,
after the attach the call made, from `SwSession.AttachedProcessId` (new), and sorted by
`SessionNotes.Report` (new, interop-free) into the attached process and the others, because the
attached one is the only one the server can speak for.
Decided 2026-12-20 by the run, not the owner: with none attached and two or more `SLDWORKS.exe`
running, `solidWorksPid` and `solidWorksStarted` are left out and all are listed, because naming
the first found as "the" process is the fault; with one running and none attached it is named as
before.
Decided 2026-12-20 by the run, not the owner: the others are `otherSolidWorks` (pid, start,
`window`: a visible top-level window by `EnumWindows`), not "leftovers" in the field name, because
a second SOLIDWORKS of the owner's is as likely; the note says one with no window is a leftover of
a closed SOLIDWORKS. S273's rule (the one `SLDWORKS.exe` out of the table) is left as it is; with
two it still says "may still be starting".
Decided 2026-12-20 by the run, not the owner: no tool description changed (fields of the result
and a note), because the catalog is at its byte budget.
Fix: `StatusResult.OtherSolidWorks` (`OtherSolidWorksRow`, new), left out when empty;
`SessionService.StatusAsync` builds each answer from `SessionNotes.Report(SessionNotes.
SolidWorksProcesses(), session.AttachedProcessId)` and adds `OthersNote` to the note ("1 other
SLDWORKS.exe run (otherSolidWorks): solidWorksPid is the one attached; one with no window is a
leftover of a closed SOLIDWORKS."). `docs/DESIGN.md` §3.3.
Test before: `SessionNoteTests` (5 new, on `Report` first written as the code behaved: the first
process found, no others), 4 of 55 failed, e.g. `Status_reports_the_attached_process_and_its_start_not_the_first_one_found`
"Assert.Equal() Failure: Values differ, Expected: 9200, Actual: 4100". Live, with a harmless
process named `SLDWORKS.exe` standing for the leftover (a copy of `ping.exe`; a second SOLIDWORKS
needs a licence seat), `M0LiveTests.Status_gives_the_attached_process_and_lists_another_SLDWORKS_exe_beside_it`
failed: "Assert.Single() Failure: The collection was empty" (nothing listed). Its pid and start
asserts passed on the old code: the process list came in creation order, the real SOLIDWORKS
first, so the wrong start time needs the leftover older than the attached one, which a unit test
holds (`[Leftover, Attached]`) and a live one could not make without restarting SOLIDWORKS.
Tests after: `SessionNoteTests` 55/55 (5 new); unit tests 429/429; live, 9/9:
`M0LiveTests` `Status_gives_the_attached_process_and_lists_another_SLDWORKS_exe_beside_it` (the
attached session and a new session whose first call is `sw_status`: same pid, same start, the
dummy listed with no window, the note, the field in the JSON), `Connect_reports_the_revision`,
`Connect_says_whether_it_found_the_same_SOLIDWORKS_process_as_before`,
`Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid`,
`Status_gives_a_failed_call_s_error_code_not_its_text`,
`A_call_holds_CommandInProgress_for_its_length_and_gives_it_back`,
`A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`,
`Dirty_reads_unsaved_changes_made_through_another_process` and
`DrawingLiveTests.A_drawing_shows_no_open_sketch_before_or_after_a_section`; `check_repo` ok. Not
run: `--check-catalog` and the catalog test (no description changed).
Made stricter: none; `sw_status` names no process as the one when none is attached and several
run, and lists the others, where it named the first found.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S275 - S60 (e): `sw_status` named nothing of memory while a paged-out SOLIDWORKS made every call take 20 to 90 s - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

S60 (e), split out of S60 (which stays Open, parked, for (a)) in the run of 2026-11-27, group 6.
Findings of 2026-12-03 and 2026-12-11, build `20261130-090728`: with about 850 MB (then 972 MB)
of physical memory free and SOLIDWORKS' working set at 400 MB (then 92 MB) against 1.3 GB of
private bytes (paging), `sw_status` ran 65 to 90 s, every other call came back `BUSY`,
`doc_list` `TIMEOUT`, six tools ran past their limit; nothing the server returned named memory.
After a restart the same calls took 1 to 5 s. Proposed by the sessions: `sw_status` reports free
physical memory and SOLIDWORKS' working set against its private bytes.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 5 (moved to group 6);
`sw_status` reports free memory, the working set and private bytes, warning when SOLIDWORKS pages.
Cause: no field of `sw_status` read memory.
Fix: `StatusResult.FreeMemoryMb`, `SolidWorksWorkingSetMb` and `SolidWorksPrivateMb`, read at each
answer (the `Partial` answers too, so a busy or blocked SOLIDWORKS still shows them) from
`SessionNotes.FreePhysicalBytes()` (`GlobalMemoryStatusEx`) and the attached process's own
`WorkingSet64` / `PrivateMemorySize64`, which `SwProcessLook` now carries (`PrivateBytes`) and
`SessionNotes.Report` hands back as `Attached`. The rule is the interop-free
`SessionNotes.MemoryWarning(free, workingSet, private)`: free memory under 1 GB (1024 MB), or a
working set under half the private bytes, gives one entry in `warnings` ("Low memory: …; ask the
user to save their work and restart SOLIDWORKS, with fewer or smaller documents open."); a counter
not read never warns on its own. `docs/DESIGN.md` §3.3.
Decided 2026-12-20 by the run, not the owner: the fields are in MB (`…Mb`, bytes >> 20) and the
warning is in `warnings`, not the note, because the note already carries the other-process text
and a warning is what a caller checks for.
Decided 2026-12-20 by the run, not the owner: the plan's two thresholds as written, with no
minimum size for the paging rule, so a SOLIDWORKS still loading (working set under half of its
private bytes) may warn once; the smaller change, and a warning that goes with the next call.
Decided 2026-12-20 by the run, not the owner: no tool description changed (fields of the result),
because the catalog is at its byte budget.
Test before: `M0LiveTests.Status_gives_free_memory_and_the_SOLIDWORKS_working_set_and_private_bytes`
(fields added first as unset) failed: "Assert.NotNull() Failure: Value of type 'Nullable<long>'
does not have a value". The counters themselves are SOLIDWORKS' own; the test reads the process's
`WorkingSet64` and `PrivateMemorySize64` before and after the call and holds the reading between
them (10 % and 8 MB of slack, they move), the free memory between 1 MB and the machine's total.
Tests after: unit tests 442/442 (`SessionNoteTests`: the rule's thresholds at each side, 9 cases
and 3 more for the text, the unread counters, the counters read of a real process and `Report`
carrying the attached look); live, 8/8: the new test and `M0LiveTests`
`Status_gives_the_attached_process_and_lists_another_SLDWORKS_exe_beside_it`,
`Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid`,
`Status_names_the_commit_the_server_was_built_from`,
`Status_gives_a_failed_call_s_error_code_not_its_text`,
`A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`,
`Connect_says_whether_it_found_the_same_SOLIDWORKS_process_as_before`,
`Connect_reports_the_revision`; `check_repo` ok. Not run: `--check-catalog` and the catalog test
(no description changed). The warning itself was not made live (it needs a machine short of
memory); the unit test holds its rule.
Made stricter: none; `sw_status` now says when the machine or SOLIDWORKS is short of memory, where
it said nothing.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S81 - "modified outside this server (by the user?)" again after the server's own changes - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

Sorted out of the entries of 2026-11-16 ("an edit of two mirrored printed parts", point 2;
"layout sketches added to an existing part", point 4), on build `20261116-124830`, which
has S57's fix: S57 (Closed) again. (1) `equation_set` and `doc_save` on an assembly warned
"'...SLDASM' was modified outside this server since its last change (by the user?)" on
every call after `doc_activate {allowEdit:true}`, when the only changes were the server's
own: its parts edited and saved earlier in the session, and the assembly dirty from their
rebuild when it was adopted. (2) `feature_delete {deleteEquations:true}`, which held (a
sketch and its 9 equations removed in one call, no rebuild error), warned the same of a
part the user had only been viewing, with no hint of what changed. The owner was not
working in SOLIDWORKS either time. A false alarm that, read literally, stops a session from
saving under the rule never to save while the owner works. Bears on S60 (what a session
cannot tell about the process it runs on).

Proposed: a probe of the stamp the warning compares in the two cases (an assembly adopted
by `doc_activate allowEdit` after its parts' rebuild moved its stamp; a document only
viewed in SOLIDWORKS); the stamp taken at adoption, or the warning saying what changed.
Local. Not decided.
Met again 2026-11-17 (findings 2026-11-17, "an edit to three parts and their assembly",
point 6; "fillets and a trim cut on three parts of an assembly", point 1), build
`20261117-012659`: `doc_save` of an assembly warned "'…' was modified outside this server
since its last change (by the user?)" after this server had saved two (then three) of its
parts and nothing else had touched it; the assembly was dirty only from their rebuild. As
case (1) above, twice more.
Met again 2026-11-18 (findings 2026-11-18, "a two-sheet A3 drawing of a 16-member weldment
part", point 3), build `20261118-060615`: a part saved (`dirty:false`), then
`drw_views_standard` of it warned that it "is open with unsaved changes", and a later
`doc_save` of the part warned "was modified outside this server since its last change (by
the user?)". New: a drawing made from the part, its views on a weldment configuration
(`Default<As Welded>`); not known whether the user edited the part meanwhile or the views
dirtied it. Not probed.
Decided 2026-11-21 by the owner: taken into the run of 2026-11-21, group 3, a probe of the stamp in case (1) first (`## Run 2026-11-21`).
Probed 2026-11-22 on 2023 SP3, case (1), not reproduced: the stamp is taken at adoption already
(`doc_activate` sets it after `ActivateDoc3`, upstream's code), and the assembly's update stamp
(`GetUpdateStamp`, read after every call) did not move when its parts changed or were saved, in
six variants: two 20 mm cubes in the user's assembly (opened outside the server), with and
without a coincident mate that moves one when the other grows; the parts in windows of their
own (the server's) or loaded only by the assembly, adopted by `doc_open` + `doc_activate` or by
`doc_activate {allowEdit:true}` on the listed part; the assembly adopted before or after the
parts' `dimension_set` and `doc_save`; 0 or 3 s idle between calls. Each time the stamp stood
still (106 or 107) until the assembly's own `equation_set` (+1 each), the assembly never read
dirty from its parts, and no call warned. So the cause is not what the plan named: something in
the sessions moved the assembly's stamp between calls (it read dirty "from their rebuild" there,
never here), what is not known: in-context references, features or a configuration the probe's
assembly lacks, a lightweight or large-assembly load, or the owner's SOLIDWORKS options. No fix;
case (2) and the drawing of 2026-11-18 not probed, their cause not shown to be the same. Kept as
a guard: `AssemblyLiveTests.An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`
(passes, 1/1; its message lists the stamp after each call). Next: when it is met again, the
session runs `sw_status` and `doc_list` (dirty) before and after the call that warns, and names
what the assembly holds (mates to changed faces, in-context parts, configurations).
Decided 2026-11-22 by the run, not the owner: the probe's test kept, though it does not fail,
because it guards the path case (1) names and its message gives the stamps a repro will need.
Parked 2026-11-27 by the owner (the opening answer of the run of 2026-11-27): probed 2026-11-22 in the run of 2026-11-21 and not reproduced, its guard test kept, not met since; taken up when met again.
Met again 2026-12-03 (findings 2026-12-03, "an envelope block placed and mated in a large
assembly", point 3; "two mirrored printed brackets built as native parts", points 1 and 4),
build `20261130-090728`: `doc_save` in place of an assembly adopted by `doc_activate {allowEdit:true}`
(loaded earlier as a child of another assembly, `dirty:false`, the server's two inserts and
six mates the only changes) warned "'….SLDASM' was modified outside this server since its
last change (by the user?)", and again on a second save after only `dimension_set` of two
mate distances; in the other entry the owner may have saved by hand in the hour before, not
known. The `sw_status` and `doc_list` reads before and after that the item asks for were not
taken.
Met again 2026-12-08 to 12-12, eighteen times in eighteen entries (findings 2026-12-08, "an
assembly copied to a new folder", point 5; "a second assembly copied", point 3; "copied parts
driven by new equations", point 3; "a printed drum's hub rebuilt", point 3; "printed parts
edited across a two-stand assembly", point 2; 2026-12-09, "two printed parts of a fixed pair",
point 3; "a printed part's outline cut short", point 2; "a printed part's clearance changed",
point 1; "a printed part's lane features cut", point 4; 2026-12-10, "a subassembly raised",
point 2; 2026-12-11, "a subassembly inserted into a large assembly", point 1; "two parts
inserted and mated", point 1; "two placeholder parts", point 1; 2026-12-12, "an edit to a
printed part", point 1; "one part placed and mated", point 2; "two cuts added", point 4; "two
new printed parts", point 4; "a split clamp bracket redrawn", point 4), build
`20261130-090728`: the warning after the server's own changes only, the owner not working in
SOLIDWORKS. New: on a `doc_save` of an assembly after `asm_insert`, `asm_mate_add`,
`asm_interference` and `model_review` with no rebuild between, so a forced rebuild is not
needed for it ("two placeholder parts"); `doc_open` of an assembly whose part this server had
just saved returned `dirty:true` at once, and the save with no other change warned ("an edit to
a printed part"); right after the server's own `doc_save` of the same part ("two cuts added");
after the server's own `vba_run` calls (three entries of 2026-12-08); after only a turn of the
view by the owner, the volume the last the server saw ("a printed part's clearance changed").
Reported as a warning each time; nothing was lost.
Met again 2026-12-17 (findings 2026-12-17, "scenario test of S238", point 9), build
`20261217-164952`: `doc_save {mode:"copy"}` of an assembly opened read-only, after reads only; it
read `dirty: true` from its opening, one referenced file missing.
Met again 2026-12-12 to 12-18, in twelve entries (findings 2026-12-12, "a two-part subassembly
made", point 5; "a configuration of a profile part", point 2; "a printed part of 12 features",
point 6; 2026-12-13, "a printed part's twelve features", point 4; "(3)", point 5; "(4)", point
3; 2026-12-15, "a welded tube frame", point 13; "a second read-only check", points 7 and 14;
2026-12-16, "a sheet-metal console", point 13, in eight of its thirteen jobs; 2026-12-17, "a
length configuration", point 1; "a printed bracket driven", point 2, about ten times;
2026-12-18, "a frame's revision", points 5 and 10, about fourteen times), builds
`20261130-090728`, `20261214-135811` and `20261217-164952`. The pattern the last two name: the
warning comes on the write after this server's own `asm_interference`, `view_screenshot`,
`config_activate` or `vba_run`.
A lead 2026-12-18, read in the code by the sort, not run: the update stamp is put on record
after a write only (`SwContext.AfterWrite` and `AfterFailedWrite` return at once when the call's
access is not `Write`, `SwContext.cs`), and `asm_interference` and `view_screenshot` are read
tools. A read that moves the document's stamp leaves the old one on record, so the next write
reads the server's own change as the user's. S251 (reads that leave a document dirty) is the
same calls. The probe of 2026-11-22 ran no read tool between its writes, which fits its not
reproducing.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 6. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-18 and 12-19 (findings 2026-12-18, "a second configuration of a printed
bracket", point 3, build `20261218-122110`; findings 2026-12-19, "an unattended run of four
days", point 15, builds up to `20261218-122110`): "modified outside this server" on
`config_activate` after the server's own `asm_interference`, `model_review` and
`view_screenshot`, and on `doc_save` after `asm_interference`; about ten times in the second,
after `asm_insert`, on the first `asm_component_set` after `doc_open`, on `config_activate` and
on `doc_save`.
Probed 2026-12-20 on 2023 SP3 in the run of 2026-11-27, group 6, the lead first: the plan's
reads did not move the stamp here. A server-made assembly of two overlapping 20 mm cubes, saved,
then `asm_interference`, `view_screenshot`, `config_activate` (there and back) and a forced
`doc_rebuild`, a `doc_save` after each: stamp 106 through the reads, 107 in the second
configuration and 106 again in the first (the stamp reads per configuration), no warning. The
user's assembly (opened outside the server, parts loaded only by it, a mate) adopted by
`doc_activate {allowEdit}`: `asm_interference`, `view_screenshot`, `model_review`,
`asm_component_list`, `asm_component_set`, a `doc_save` after each, stamp 107 throughout, no
warning (`asm_interference` left it dirty, not stamped: S251). The server's `doc_open` of it, its
first `asm_component_set` at once, then a part changed and saved in its own window: the
assembly's stamp stood still until `asm_interference` rebuilt it (107 to 108, put on record by
S209's rebuild), no warning. What did move the stamp in a read is `vba_run`, which is a read
call: a macro of the server's that set a dimension left 108 against 106 on record.
Cause: the stamp was put on record after a write only (`SwContext.AfterWrite` and
`AfterFailedWrite` returned at once for a read), so what a read call changed (a `vba_run`, and
any read that moves the stamp in the sessions' cases not reproduced here) read on the next write
as the user's.
Fix: `SwContext.Bind` reads, for a read call too, whether the bound document's stamp is the one on
record (`StampSeen`, a record required: a document never on record stays so) and which other
documents' are; after the call, failed or not, those clean at the bind get the stamp they now
have as `StampSeen` only (`SeeSelf`), `StampAfterLastOp`, `ServerWritesStamp` and doc_undo's
count left to the writes. `RunOptions.Unrecorded` (new) keeps a read off the record: the test hook
that changes a dimension as the user (`TestHooks.SetDimensionRawAsync {asUser}`) uses it.
`config_activate` is a write and was on record already. `docs/DESIGN.md` §3.7.
Decided 2026-12-20 by the run, not the owner: the record after a read takes a document only when
its stamp was on record and unchanged at the bind, and the other open documents likewise, because
a change made before the read is the user's and must still warn; a read leaves doc_undo's count
as it was, as the plan says.
Decided 2026-12-20 by the run, not the owner: `RunOptions.Unrecorded` for the user's change in the
tests, because a test hook bound as a read would otherwise be taken in as the server's and the
"still warns" checks would lose their meaning.
Decided 2026-12-20 by the run, not the owner: the item moved to Waiting whole, the plan's
`asm_interference`, `view_screenshot` and `config_activate` cases not reproduced, because the fix
covers any read that moves the stamp, the sessions met the warning about ten times a session, and
the scenario test of the group 6 build is where a session's assembly meets it; met again there,
it comes back to Open with the stamps (`sw_status`, `doc_list` before and after the call).
Test before: `FeatureManagementLiveTests.A_write_after_the_servers_own_vba_run_and_reads_does_not_read_as_the_users_change`
failed: "'fm_s81_vba_…' was modified outside this server since its last change (by the user?).
|| extruded: 106 (seen 106); vba_run set 30: 108 (seen 106); doc_rebuild: 108 (seen 108)".
`AssemblyLiveTests.A_save_after_the_servers_own_reads_and_configuration_switch_does_not_read_as_the_users_change`
(the plan's test: the four calls, a `doc_save` after each, the stamps in its message) passed
before as after, kept as the guard.
Tests after: live, 19/19: the two above, both ending with a change outside the server read by
the server's reads before its next write, which still warns;
`FeatureManagementLiveTests.The_servers_own_failed_kept_and_rolled_back_changes_do_not_read_as_the_users`,
`AssemblyLiveTests` `A_change_through_a_document_an_assembly_loads_does_not_read_as_the_users`,
`An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`,
`Interference_after_a_part_grew_in_its_own_document_rebuilds_first_or_says_it_did_not`,
`Undo_in_an_assembly_names_a_mate_unsuppressed_and_refuses_after_a_components_dimension`; the six
`FeatureManagementLiveTests.Undo_*`; `M0LiveTests.Vba_captures_output_errors_and_syntax_failures`,
`Foreign_documents_are_read_only`; `PropertiesLiveTests.Foreign_documents_can_be_read_but_not_changed`;
`ExportLiveTests` `A_read_only_open_is_reported`, `A_read_only_document_that_got_dirty_closes_without_discard`;
`FeatureManagementLiveTests.Dimension_list_gives_the_equation_of_a_dimension_it_drives_and_marks_only_a_reference_dimension_driven`;
unit tests 442/442; `check_repo` ok. Not run: `--check-catalog` and the catalog
test (no description changed).
Made stricter: none; a read call's own change to a document on record is the server's, where the
next write warned of it as the user's. The save flag is not touched (S251).
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S267 - `doc_undo` after `sketch_finish {discard}` is refused as changed "by someone else" in a part the server made - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

Sorted out of the entry of 2026-12-18 (the scenario test of group 4, build `20261217-164952`),
point 6. `doc_undo` after `sketch_finish {discard}` in a part the server created: `NOT_OWNED`
"... since it was opened or last changed by someone else", for a document nobody else touched.
The refusal itself is the decided one (S207, closed: after a discard the server keeps no step of
its own to undo); its code and text are not what happened: the discard's command moves the
document's stamp outside the server's own writes, so the next call reads it as changed by
another. Not reported `ok`. Bears on S207 and S81. Local.
Decided 2026-12-18 by the run, not the owner: taken into the run of 2026-11-27, group 6,
directly after S81, default model, test first, because it is S81's stamp in a case S207's test
never had: the discard records the stamp it leaves as the server's, and `doc_undo`'s refusal
after it says the undo stack ends at the discard. Test to start from: a part the server made,
its sketch edited and discarded, then `doc_undo` (fails now: `NOT_OWNED`, "someone else").
Probed 2026-12-20 on 2023 SP3 in the run of 2026-11-27, group 6, by the step's test: the stamp the
discard leaves was on record already (110, seen 110: `sketch_finish` is a write, and `AfterWrite`
put it there); the refusal was the fault, `doc_undo`'s "no change by this server ... since it was
opened or last changed by someone else", which it gave for any count of 0.
Cause: the discard set `doc_undo`'s count to 0 and cleared its record (S207), the state `doc_undo`
reads as a change by someone else; nothing said the server's own discard ended the undo stack.
Fix: the record of the server's steps (`UndoLedger`) keeps the change that ended SOLIDWORKS' undo
stack (`EndsAt`, set by `EndAt`, cleared with the record by a change of someone else's);
`sketch_finish {discard}` sets it (`SwContext.UndoEndsAt`, applied in `AfterWrite`, the count 0).
`doc_undo` then refuses `NOT_SUPPORTED`, "SOLIDWORKS' undo stack in '…' ends at this server's
sketch_finish {discard}, its last change: it keeps no undo step for it or before it", and, with
the server's steps after the discard, `steps` past them `INVALID_ARGUMENT` naming the discard; an
undo of those steps works as before.
Decided 2026-12-20 by the run, not the owner: the refusal `NOT_SUPPORTED`, because it is the code
`doc_undo`'s description gives for a change that leaves no undo step, which the discard is, and
`NOT_OWNED` said the document was someone else's; the description unchanged.
Decided 2026-12-20 by the run, not the owner: the stamp part of the plan's fix needed no code (the
test read it on record), so the step is the refusal only.
Test before: `SketchEditLiveTests.Undo_after_a_discard_says_the_undo_stack_ends_there_and_the_discard_is_the_servers`
(a 40 x 30 x 10 boss, its sketch edited, a circle added, `sketch_finish {discard}`, then
`doc_undo`; after it a new sketch and boss, `doc_undo {steps:20}` refused naming the discard, and
`doc_undo` taking the boss back) failed: "NOT_OWNED: No change by this server is on record in
'discard_undo_…' since it was opened or last changed by someone else, so there is nothing of the
server's to undo. … || stamp after the discard 110 (seen 110)".
Tests after: live, 12/12: the one above;
`SketchEditLiveTests.Finishing_with_discard_leaves_an_edited_sketch_and_the_model_as_they_were_and_removes_a_new_one`
(its `doc_undo` after the discard now expects `NOT_SUPPORTED`); the six
`FeatureManagementLiveTests.Undo_*`; `The_servers_own_failed_kept_and_rolled_back_changes_do_not_read_as_the_users`,
`A_write_after_the_servers_own_vba_run_and_reads_does_not_read_as_the_users_change`;
`AssemblyLiveTests.Undo_in_an_assembly_names_a_mate_unsuppressed_and_refuses_after_a_components_dimension`;
`DrawingLiveTests.Undo_in_a_drawing_is_refused_and_takes_nothing_back`. Unit tests 443/443 (one
new, `UndoLedgerTests.A_discard_ends_the_stack_through_later_steps_until_someone_else_changes_the_document`);
`check_repo` ok. Not run: `--check-catalog` and the catalog test (no description changed).
Made stricter: none; `doc_undo` after a discard refuses as before, with `NOT_SUPPORTED` for
`NOT_OWNED` and a text that says what happened.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S251 - Reads and inserts leave documents dirty with no edit made, so a check cannot tell its own reads from a change - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

Sorted out of the entries of 2026-12-15 ("a welded tube frame", point 12; "a read-only check of
a large assembly", points 6 and 18; "a second read-only check", points 4 and 8), 2026-12-16
("library finishes", point 6; "a second read-only check of the same subassembly", point 1)
(build `20261214-135811`) and 2026-12-17 ("two bought-part placeholders", point 5; "a length
configuration", point 2) (build `20261217-164952`); bears on S81, S139 and S60 (a). Documents
read `dirty:true` after `asm_interference`, `model_measure`, `view_screenshot` or `edge_list`
only; `doc_open` of a large assembly returned it dirty at once, and its close said "unsaved
changes discarded"; `asm_insert` or `asm_component_set` of a part in another configuration left
the part dirty, so each later insert warned "has unsaved changes".

Proposed: a probe of which call sets the flag; then a read gives it back as it found it, or the
result and `doc_close` say that only reads or the opening set it. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 6. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-18 (findings 2026-12-18, the scenario test of group 4, point 7), build
`20261217-164952`: an assembly just saved by the server, and one opened read-only, each read
`dirty:true` after `asm_interference` calls only.
Met again 2026-12-19 (findings 2026-12-19, "an unattended run of four days", point 16), builds
up to `20261218-122110`: documents dirty after reads alone; `doc_close` refused `DIRTY` right
after a clean save with only reads between; `doc_rebuild {force:true}` on 420 components left
about 190 referenced documents dirty and listed each, twice (some 25 000 characters), while the
save wrote the top file alone (read by file times).
Met again 2026-12-20 (findings 2026-12-20, the scenario test of group 5, point 5), build
`20261220-020103`: the two-hinge-part assembly opened read-only read `dirty: true` at close
after one `asm_interference` (no `rebuilt` in its result).
Probed 2026-12-20 on 2023 SP3 in the run of 2026-11-27, group 6: the save flag and update stamp of
each document after each call, the documents saved again between. Two 20 mm cubes and their
assembly, the parts open in their own windows, then loaded only by the assembly with a mate:
`asm_interference` set the assembly's flag every time, its stamp unchanged (or moved by its own
rebuild after a part changed); `model_measure`, `view_screenshot`, `edge_list`,
`asm_component_list`, on the assembly and on a part, set none, nor with lightweight components.
Step by step through the interference detection manager: getting it, its options read, set to the
same or other values and restored, `GetInterferenceCount`, `GetInterferences` left the flag clear;
its `Done` set it, the stamp unchanged. `doc_open` (and `readOnly`) of an assembly whose component
file is missing: dirty at once, the stamp moved by the open. Not reproduced: the open of an assembly
waiting for a rebuild (a part changed and saved while it was closed: clean), and `asm_insert` or
`asm_component_set` of a part in another configuration leaving the part dirty (the assembly only,
which those writes change).
Cause: SOLIDWORKS sets the flag when an interference check ends (`Done`, which the check needs) and
on the opening of an assembly with a missing component file; the API clears it only by a save, and
nothing the server returned said where it came from.
Fix: the document's record holds what set the flag with no change (`Entry.FlagOnlyFrom`, the call
and the stamp it left, rules in `SaveFlag`, interop-free): a read call that finds the flag clear and
leaves it set with the stamp unchanged records itself (`SwContext.NoteFlag`), a later read keeps the
record while it held; `doc_open` records its opening (`SwContext.FlagSetBy`, which S139 can call for
a drawing's save as or export). A write of the server's, done or failed, drops it, as does a read
that moved the stamp; `vba_run` never records (`RunOptions.MayEdit`, new). While the document stays
dirty and its stamp reads so, `doc_list`, `sw_status` and every document result give
`dirtyOnlyFrom` ("this server's asm_interference (a read)", "this server's doc_open (it read changed
as soon as it opened)"), and `doc_close` adds "Its save flag was set only by …, with no change on
record since." to its `DIRTY` refusal and to its message after a close without save. The flag is not
touched. `docs/DESIGN.md` §3.7.
Decided 2026-12-20 by the run, not the owner: the flag named, not cleared, and `doc_close`'s `DIRTY`
refusal kept, because the plan says so (a wrong clear loses an edit) and the name with "no change on
record since" says only what the server saw.
Decided 2026-12-20 by the run, not the owner: a read that moved the stamp (a rebuild inside it) is not
named, because the rebuilt model is a change a save keeps; `asm_interference`'s `checks` already say
when its rebuild left the assembly unsaved.
Decided 2026-12-20 by the run, not the owner: only the bound document is watched, not every open one,
because no read here set another document's flag and a read of each document's flag on every call
costs a COM call per open document (S238).
Decided 2026-12-20 by the run, not the owner: the item moved to Waiting whole, the plan's other cases
not reproduced, because the record covers any read that sets the flag with no change and the
scenario test of the group 6 build is where a session's assembly meets them; met again there (a
document dirty after a read with no `dirtyOnlyFrom`, or a part left dirty by an insert), it comes
back to Open with `doc_list` before and after the call. `doc_rebuild {force:true}` listing about 190
documents twice is S149 (c)'s.
Test before: `AssemblyLiveTests.A_save_flag_set_only_by_asm_interference_or_by_the_opening_is_named_until_a_change`
(two cubes loaded only by their assembly, a distance mate, saved; `asm_interference`, then `doc_list`,
`sw_status`, `doc_close`; a second check; the server's `asm_component_set` and a change outside the
server drop the name; the assembly opened read-only with a component file missing, then closed)
failed: "doc_list: dirty True, dirtyOnlyFrom ''".
Tests after: live, 18/18: the one above; `AssemblyLiveTests`
`A_save_after_the_servers_own_reads_and_configuration_switch_does_not_read_as_the_users_change`,
`A_change_through_a_document_an_assembly_loads_does_not_read_as_the_users`,
`An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`,
`Interference_after_a_part_grew_in_its_own_document_rebuilds_first_or_says_it_did_not`,
`Interference_of_two_overlapping_cubes_is_4000_mm3_and_none_when_they_only_touch`,
`Undo_in_an_assembly_names_a_mate_unsuppressed_and_refuses_after_a_components_dimension`;
`FeatureManagementLiveTests.A_write_after_the_servers_own_vba_run_and_reads_does_not_read_as_the_users_change`,
`The_servers_own_failed_kept_and_rolled_back_changes_do_not_read_as_the_users`; `ExportLiveTests`
`A_read_only_open_is_reported`, `A_read_only_document_that_got_dirty_closes_without_discard`,
`A_file_that_is_already_open_is_not_reopened_and_keeps_its_access`,
`A_saved_part_reopens_as_owned_target_with_its_geometry`; `M0LiveTests`
`Vba_captures_output_errors_and_syntax_failures`, `Foreign_documents_are_read_only`,
`Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid`;
`PropertiesLiveTests.Foreign_documents_can_be_read_but_not_changed`;
`SketchEditLiveTests.Undo_after_a_discard_says_the_undo_stack_ends_there_and_the_discard_is_the_servers`.
Unit tests 447/447 (four new, `SaveFlagTests`); `check_repo` ok. Not run: `--check-catalog` and the
catalog test (no description changed).
Made stricter: none; a result field and a sentence in `doc_close`'s text, the flag and the refusal as
they were.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S139 - A drawing saved by `doc_save` as and exported to PDF reads `dirty: true`, and `doc_close` is refused `DIRTY` - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

Sorted out of the entry of 2026-11-24 (the scenario test of build `20261124-174916`), point
14. A drawing saved by `doc_save {mode:"as"}` and then exported to PDF read `dirty: true`,
and `doc_close` was refused `DIRTY`, with no change made in between. Which call set the flag
(the save as, the export) is not known. Not S60 (a), the other way round (there
`dirty:false` over unsaved work). Small.

Proposed: a probe first: which call sets a drawing's flag after a save; then the call that
sets it says so, or leaves the flag as it found it. Local. Not decided.
Decided 2026-11-24 by the run, not the owner: not taken into this run, because it is a
behaviour group 6 did not change, found beside its proof, and group 7 is the owner's extras:
for the next plan.
Met again 2026-11-24 (findings 2026-11-24, "a multi-body envelope part from a vendor
drawing", point 6), build `20261124-174916`, on a part: `doc_close {save:false}` of a
weldment part saved in place earlier was refused `DIRTY` after its drawing had been opened,
rebuilt, saved and closed, the part not edited since its save; closed with `save: true`.
Likely the drawing's rebuild updating the cut list. New: a part a drawing uses, not only the
drawing, reads dirty after calls that edited nothing in it.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 5: a probe first of which call sets the flag (an extra the owner chose) (`## Run 2026-11-27`).
Probed 2026-12-20 on 2023 SP3 in the run of 2026-11-27, group 6: the save flag and update stamp of
every open document after each call. A one-sheet drawing of four standard views: `doc_save` as,
`doc_list`, `drw_info`, `model_export` to PDF (the drawing active or not) and to PNG left it clean.
A 1:2 front view with a section, a detail and a hole table, saved as: the PDF export set the flag,
the stamp unchanged; the same with a second sheet, and on the drawing opened from its file. One
drawing per element: only the detail view's. Step by step: any `SaveAs3` as a copy (PDF with or
without export data, PDF of the current sheet, DXF) set it; `GetExportFileData`, `SetSheets`, a
redraw and `ActivateSheet` did not; `Save3` cleared it each time. A drawing's stamp stayed as it was
with views added (it moved with a sheet added). `doc_rebuild` of a drawing sets its flag (a write
that reports its rebuild). The part: a weldment drawing opened from its file, rebuilt, force-rebuilt,
saved, exported and closed left its part clean (not reproduced); `drw_table_add {kind:"cut_list"}`
set the part's flag, its stamp unchanged.
Cause: SOLIDWORKS marks a drawing with a detail view changed on every export, and a weldment part
changed when a cut-list table of it is inserted, with nothing in either to save. S251's record named
the export (`dirtyOnlyFrom` "this server's model_export (a read)"), but the drawing stayed dirty, and
in a drawing the stamp that record holds by does not move with an edit; the part's flag had no word.
Fix: `model_export` (and `model_export_all`, the same path) saves a drawing again in place when the
export set its flag, if it was clean before, the server owns it and may save it (not opened
read-only, its file on disk), with the check "saved again in place: …"; a failed save warns. Any
other drawing keeps the flag, named by S251's record, whose text in a drawing adds "a drawing's
edits leave its update stamp as it was, so one since is not ruled out" (`SaveFlag.Read(call,
drawing)`). `drw_table_add` cut_list names the part's flag when the part was clean before and its
stamp did not move (`SwContext.FlagSetBy`, `SaveFlag.CutListTable`), with a check line.
`docs/DESIGN.md` §3.7.
Decided 2026-12-20 by the run, not the owner: an owned drawing clean before the export is saved
again in place, the flag left as found, because it was clean when the call began, so the save writes
only what the server's own save wrote and what the export marked, and no edit of the user's is lost
or taken in; the user's drawings, adopted ones and ones opened read-only are not saved (a read call
does not write the user's file), their flag named.
Decided 2026-12-20 by the run, not the owner: in a drawing the name says an edit since is not ruled
out, because a drawing's edits (a view) leave its update stamp as it was, and "no change on record
since" alone would say more than the server can see.
Decided 2026-12-20 by the run, not the owner: `doc_rebuild` of a drawing setting its flag is left as
it is, because it is a write that reports its rebuild; the part read dirty after its drawing's
rebuild (met 2026-11-24) was not reproduced: met again, it comes back to Open with `doc_list`
before and after each call.
Test before: `DrawingLiveTests.An_export_leaves_a_saved_drawing_clean_and_a_flag_it_cannot_clear_is_named`
(a block with a hole, a 1:2 front view and a 2:1 detail, saved as, exported to PDF, `doc_list`,
`doc_close`; the drawing opened read-only and exported, its flag named, its file not written; a
weldment frame's cut-list table, the part named) failed: "doc_list after the export: dirty True,
dirtyOnlyFrom 'this server's model_export (a read)'".
Tests after: live, 24/24: the one above; `DrawingLiveTests`
`Standard_views_have_the_block_proportions_without_overlaps_and_export_to_pdf`,
`Cut_list_table_lists_a_frames_members_and_weld_symbols_read_back`; `ExportLiveTests`
`Images_pdf_and_edrawings_are_written`, `Drawing_formats_need_a_drawing`;
`AssemblyLiveTests.Release_package_writes_a_step_per_model_the_drawing_pdf_the_flat_dxf_and_the_bom`;
S251's 18 (its item), `An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`
on a rerun after a SOLIDWORKS restart (its first run met S92's refused equation). Unit tests
448/448 (one new, `SaveFlagTests`); `check_repo` ok. Not run: `--check-catalog` and the catalog test
(no description changed).
Made stricter: none; a check line in `model_export` and `drw_table_add` results, a save in place of
an owned drawing the export marked changed, and a longer name in a drawing.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S276 - S149 (b): `sw_status` and `doc_list` gave every loaded document in full, 20 000 to 60 000 characters a call, and `sw_status` answered with a `TIMEOUT` note - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

S149 (b), split out of S149 (which stays Open for (a), group 10) in the run of 2026-11-27, group 6.
Findings of 2026-11-25 to 2026-12-18 (S149's record, about twenty entries), builds
`20261124-174916` to `20261217-164952`: with 36 to 190 documents loaded, nearly all the user's,
`sw_status` and `doc_list` returned each one in full, 20 000 to 60 000 characters a call, read
several times a job to learn that none or three were unsaved, or to find one document. Before
S238's fix `sw_status` also ran past its 15 s limit and answered with the `TIMEOUT` error text as
its `note`, `attached:true` and its fields beside it, so it read as both an answer and a timeout
(2026-12-03, 2026-12-16). Proposed by the sessions: a filter on `doc_list`, a short form of
`sw_status`, no stale `TIMEOUT` note on a call that answered.
Decided 2026-11-27 by the owner: `doc_list` takes a filter (owned, dirty) and `sw_status` lists the
owned and dirty documents in full and counts the rest (`## Run 2026-11-27`, group 6).
Cause: `SessionService.StatusAsync` and `DocumentService.ListAsync` built the full row (`DocInfo`:
title, path, type, flag, units, configuration, ...) of every open document; `sw_status`'s catch of
its own `TIMEOUT` put that error's text in `note`.
Fix: `DocumentService.Infos` reads each document's access and save flag and builds the full row
only for the ones a filter keeps. `doc_list {filter}`: `owned` (not foreign: owned, adopted,
readOnly), `dirty`, or `owned,dirty` (either), with `total` (every open document) when filtered and
`INVALID_ARGUMENT` for another word. `sw_status` lists the owned-or-dirty ones, each with the fields
it had (`dirtyOnlyFrom` and the rest), counts the others in `moreOpen` and says so in `note` ("31
more open (the user's, saved): doc_list lists them."). When its read of the documents runs past
15 s its note reads "Document details skipped: reading them ran past sw_status's limit, and this
answer did not wait for them (recentOps shows when that read ends)." in place of the `TIMEOUT` text;
`BUSY`, `NOT_CONNECTED` and `DIALOG_BLOCKING` keep theirs. The rules are the interop-free `ListTrim`
(`DocFilter`, `Keeps`, `MoreOpenNote`, `StatusSkipped`). `docs/DESIGN.md` §3.3; `docs/tools.md`
regenerated.
Decided 2026-12-20 by the run, not the owner: `owned` keeps every document that is not the user's
(owned, adopted, readOnly), not the `owned` access alone, because an adopted document is the one a
session works on and a readOnly one is one it opened; the references loaded with them stay foreign
and are counted.
Decided 2026-12-20 by the run, not the owner: the active and the target document are not listed for
being so when they are the user's and saved (`activeDocument` and `targetDocument` name them),
because the plan lists the owned and dirty ones only.
Decided 2026-12-20 by the run, not the owner: "no stale `TIMEOUT` note on a call that answered"
read as `sw_status`'s own `TIMEOUT` caught into its answer, because the entries of 2026-12-03 and
2026-12-16 describe an answer with its fields and that note, and no other path puts a `TIMEOUT` text
into a result (`recentOps` keeps a failed call's code; `TIMEOUT` is never a call's own error). The
rule has a unit test; a 15 s timeout of `sw_status` was not made live.
Decided 2026-12-20 by the run, not the owner: no `doc_list {doc}` reading one document (proposed
2026-12-03), because `filter: dirty` answers the case met (one document's flag) and the catalog is
at its byte budget.
Decided 2026-12-20 by the run, not the owner: paid for by trimming, with S277, in the tools these
two touch or beside them: `sw_status`'s description (recentOps' clause shortened; "Never hangs" now
"Answers while SOLIDWORKS is busy", as its 15 s limit was met), `doc_list`'s access words,
`doc_close`'s "(discard only for documents this server created)" (its `discard` says it),
`doc_open`'s list of load warnings, `model_review`'s "Read-only." (the annotation says it),
`asm_component_list`'s suppression values, and the assembly tools' `doc`, "default: the target"
(was "the target document"). `CATALOG: 165 tools, tools/list 247.6 KB`, ok (247.7 before).
Test before: `M0LiveTests.Status_lists_the_server_s_and_the_unsaved_documents_and_counts_the_rest`
(two parts of the server's, one unsaved, and 34 of the user's made through the API, one marked
changed: 36 open; `sw_status`, then `doc_list` with each filter and a wrong one), the parameter and
fields added first with no effect, failed: "sw_status listed 36 of 36 documents: [D1, D10, ...,
D9], the server's and the unsaved: [D1, D2, D3]". `ListTrimTests.Status_that_ran_past_its_limit_says_what_it_skipped_not_TIMEOUT`,
on `StatusSkipped` first written as the code behaved, failed: "TIMEOUT: 'sw_status' has been
running for 15 s and exceeded its 15 s limit. Hint: ...".
Tests after: unit tests 474/474 (`ListTrimTests` 26, new); `ContractTests` 9/9, the catalog test
among them; live, 18/18 with S277's: the new test, `M0LiveTests`
`Dirty_reads_unsaved_changes_made_through_another_process`, `Foreign_documents_are_read_only`,
`Status_gives_the_attached_process_and_lists_another_SLDWORKS_exe_beside_it`,
`Status_gives_free_memory_and_the_SOLIDWORKS_working_set_and_private_bytes`,
`A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`,
`Status_gives_the_start_time_of_the_SOLIDWORKS_process_beside_its_pid`, `AssemblyLiveTests`
`A_save_flag_set_only_by_asm_interference_or_by_the_opening_is_named_until_a_change`,
`A_call_reads_each_loaded_document_a_fixed_number_of_times`, `DrawingLiveTests`
`An_export_leaves_a_saved_drawing_clean_and_a_flag_it_cannot_clear_is_named`,
`A_drawing_shows_no_open_sketch_before_or_after_a_section`; `--check-catalog` ok; `check_repo` ok.
Made stricter: `doc_list` refuses a filter word it does not know (`INVALID_ARGUMENT`); none else.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S277 - S149 (c): `asm_component_list` had no filter, and `doc_rebuild`'s `leftDirtyForeign` named about 100 of the user's documents - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

S149 (c), split out of S149 (which stays Open for (a), group 10) in the run of 2026-11-27, group 6.
Findings of 2026-12-12 to 2026-12-19 (S149's record), builds `20261130-090728` to
`20261218-122110`: `asm_component_list {allLevels}` returned 45 000 to 60 000 characters a call, 30
to 90 components with paths, rotations and boxes read in full up to five times a job, to learn that
all were constrained or to read one part's box; `doc_rebuild {force:true}` named about 100 (once
190) `leftDirtyForeign` documents in full, about 5 000 characters. Proposed by the sessions: only
the components not fully constrained, or by name; a count.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 6, with (b) and in its form:
`asm_component_list` takes the filter of a name prefix and of components not fully constrained,
`leftDirtyForeign` is a count with the first five names (`## Run 2026-11-27`).
Cause: `AssemblyService.ComponentListAsync` paged every component of the levels it read;
`FeatureManagementService.RebuildAsync`, and `asm_interference`'s rebuild (S209), named every
foreign document the rebuild left unsaved.
Fix: `asm_component_list {name, unconstrained}`: `name` keeps the components whose name starts with
it (case ignored; with `allLevels`, `sub-1/` keeps a subassembly's children), `unconstrained` those
not fully constrained (kept unless `fixed` or `constrained` "fully", both read as the row reads them,
S77's tree mark for a flexible subassembly's child included: `AssemblyService.ConstrainedState`, now
shared by the row). The filter runs on the name and that state before a row's box and placement are
read; `matched` counts what it kept, `truncated` pages over it, `total` stays every component.
`leftDirtyForeign` names the first five and `leftDirtyForeignCount` counts them all, in
`doc_rebuild` and `asm_interference` alike; `leftDirtyOwned` stays whole (the server's to save).
Rules in `ListTrim` (`KeepsComponent`, `First`). `docs/DESIGN.md` §3.3; `docs/tools.md` regenerated.
Decided 2026-12-20 by the run, not the owner: `asm_interference`'s `leftDirtyForeign` trimmed too,
because it is the same list from the same forced rebuild and costs the same.
Decided 2026-12-20 by the run, not the owner: "not fully constrained" keeps under, over,
no_solution, invalid, unknown and unread, and leaves out fixed and "fully", because SOLIDWORKS reads
a fixed component "fully" and an over-defined or unsolved one is what such a check looks for.
Decided 2026-12-20 by the run, not the owner: S149 (c)'s other proposals (`asm_interference` with
known pairs or one component's pairs with its children, `doc_close`'s list of files closed, a box
by child path) not taken, left in S149's record, because the plan's step names the two above and
each would be a new option paid for by the catalog.
Paid for by trimming: with S276 (its "Decided" line on the trims).
Test before: `AssemblyLiveTests.Component_list_keeps_a_name_prefix_and_the_components_not_fully_constrained`
(two cubes, each inserted twice, one of each fixed; by name prefix, case ignored, by
`unconstrained`, both, and a page of one), the parameters and `matched` added first with no
effect, failed: "name 's149cA_35894f': [s149cA_35894f-1, s149cA_35894f-2, s149cB_35894f-1,
s149cB_35894f-2], matched  of 4".
`AssemblyLiveTests.A_forced_rebuild_names_five_of_the_user_s_documents_it_left_unsaved_and_counts_them_all`
(seven copies of a cube opened as the user's, added to an assembly, a forced rebuild) failed:
"leftDirtyForeign 7 names [s149r0_5fcf00.sldprt (D5), ..., s149r6_5fcf00.sldprt (D11)],
leftDirtyForeignCount ".
Tests after: the two, and `AssemblyLiveTests`
`A_forced_rebuild_names_the_documents_it_left_unsaved_owned_and_foreign_apart`,
`Insert_puts_the_origin_at_originMm_not_the_box_center_and_reports_the_auto_fix`,
`A_child_of_a_flexible_subassembly_reads_as_able_to_move`,
`A_flexible_subassembly_s_box_covers_its_children_as_they_are_placed`,
`Interference_after_a_part_grew_in_its_own_document_rebuilds_first_or_says_it_did_not`, passed
(18/18 live with S276's); unit tests 474/474 (`ListTrimTests`); `--check-catalog` ok; `check_repo`
ok.
Made stricter: none; `leftDirtyForeign` names five where it named all, the count beside it.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S278 - S177 (a) and (b): a read sent beside another call was dropped `BUSY` after 20 s, and the message's two times disagreed - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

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

### S193 - `doc_activate` by a handle `sw_status` still lists fails `DOC_CLOSED`; by title it works - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

Sorted out of the entry of 2026-12-02 ("a printed part edited", point 1), build `20261130-090728`.
`doc_activate {doc:"D56"}`, an assembly the session had targeted, listed by `sw_status` under
that handle with `active:true`, failed `DOC_CLOSED: Document D56 ... is not open any more`; the
same call by its title seconds later worked and returned D56. The owner had used the document
in SOLIDWORKS in between (`doc_rebuild` warned "modified outside this server"). Reported as a
failure; the hint (`doc_list`) points away from the cause.

Proposed: the handle resolved again by path or title before `DOC_CLOSED`, or the hint naming
activation by title. Local, small. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-05 in the plan, not the owner: the handle resolved again by path or title before `DOC_CLOSED`, because the document was open all along and a hint would still cost a call (`## Run 2026-11-27`).
Probed 2026-12-20 on 2023 SP3 in the run of 2026-11-27, group 6: an owned part saved, closed with
`CloseDoc` and opened again with `OpenDoc6` through the API, no call of the server's between. The
registry's object for it read its title and path while open; once closed, and still once the file
was open again, every read of it threw `RPC_E_DISCONNECTED`; the new object was another one, with
the same path. `doc_activate` by the handle: `DOC_CLOSED`. How the object went stale in the case
met is not known (`sw_status` before it rebinds by path); a close and an opening again after the
last call that pruned is the case made live.
Cause: `doc_activate` prunes nothing, and `DocLocator.Find` took a handle only to the object on
record, compared by reference or by the path read through that object, which a closed document no
longer answers. Every other call rebinds the entry by its path first (`DocumentRegistry.Prune`), and
kept its class: an owned document closed and opened again by the user came back owned.
Fix: `DocLocator.Find`, a handle whose object is not open: the registry pruned, then the handle
looked up again, so it is found by its path, or an unsaved document's title, and kept.
`DocumentRegistry.Prune`: an entry not held by reference whose own object is disconnected
(`ComArgs.IsDisconnect`) and whose path is open again keeps its handle, the rest rebuilt as `Track`
builds one for a document first seen (`Seen`, shared): foreign, unless S62 (d) claims it (a part
an owned assembly loaded, invisible, from a file the server owned); `ReopenedFrom` keeps the access
it had when that differs, and `doc_activate` warns once ("D1 ('…') was closed and opened again
outside this server, so it is foreign now, no longer owned."), or a write's `NOT_OWNED` says it
(nothing when `doc_activate {allowEdit}` adopts it back to what it was). An object found by path
but not disconnected is the same document: its entry stays as it was.
`docs/DESIGN.md` §3.7.
Decided 2026-12-20 by the run, not the owner: a document found again by its path keeps its handle
and has its record rebuilt as for a document first seen (foreign; owned only by S62 (d)'s rule,
whose record says why), adopted ones too, because a document closed and opened again outside the
server is the user's opening: the server neither made it nor was let edit it, and its undo, sketch
and stamp records belong to the closed one.
Decided 2026-12-20 by the run, not the owner: the rule sits in `Prune`, which every call that binds
a document runs, as well as in the handle lookup, because otherwise the same reopened document would
come back owned or foreign by whether a `doc_list` came before the `doc_activate`.
Test before: `M0LiveTests.A_handle_whose_document_was_closed_and_opened_again_outside_is_found_by_its_path_as_the_user_s`
(an owned block saved, closed and opened again through the API, `doc_activate` by the handle, a
write, by title; then adopted, closed and opened again, `doc_list`, `doc_activate`) failed:
"Document D1 ('reopen.SLDPRT') is not open any more." (`DOC_CLOSED` in `doc_activate`).
Tests after: live, 22/22: the one above; `M0LiveTests` `Foreign_documents_are_read_only`,
`Status_lists_the_server_s_and_the_unsaved_documents_and_counts_the_rest`,
`Dirty_reads_unsaved_changes_made_through_another_process`,
`Dirty_owned_documents_need_save_or_discard`,
`Save_copy_writes_a_fresh_file_and_refuses_overwrites`; `AssemblyLiveTests`
`A_part_the_server_owned_comes_back_owned_when_its_owned_assembly_loads_it`,
`Activating_a_part_an_assembly_loaded_leaves_the_rebuild_preference_as_it_was`,
`An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`,
`A_call_reads_each_loaded_document_a_fixed_number_of_times`,
`A_save_flag_set_only_by_asm_interference_or_by_the_opening_is_named_until_a_change`,
`A_forced_rebuild_names_the_documents_it_left_unsaved_owned_and_foreign_apart`,
`A_forced_rebuild_names_five_of_the_user_s_documents_it_left_unsaved_and_counts_them_all`,
`Interference_after_a_part_grew_in_its_own_document_rebuilds_first_or_says_it_did_not`,
`A_step_inserted_after_a_part_is_written_by_the_assemblys_save_and_resolves_on_reopen`;
`ExportLiveTests` `A_saved_part_reopens_as_owned_target_with_its_geometry`,
`A_file_that_is_already_open_is_not_reopened_and_keeps_its_access`;
`ReferenceLiveTests.Body_list_of_a_closed_document_is_DOC_CLOSED`;
`DrawingLiveTests.Closing_a_drawing_names_what_solidworks_closed_with_it`;
`ConfigurationLiveTests.A_table_read_after_reopening_gives_each_configuration_its_own_length`;
`WeldmentLiveTests.A_library_feature_part_adopted_and_redrawn_keeps_its_profile_sketch_when_saved`;
`SimulationLiveTests.Simulation_refuses_to_change_the_users_documents`; after the note's last
change the first, `Foreign_documents_are_read_only` and S62 (d)'s again, 3/3. Unit tests 478/478;
`check_repo` ok. Not run: `--check-catalog` and the catalog test (no description changed).
Made stricter: an owned or adopted document closed and opened again outside the server between two
calls is foreign now (was: kept its class), so a write to it is refused `NOT_OWNED` until
`doc_activate {allowEdit:true}`.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S236 - A call on a document loaded only as a component of an open assembly never completes, and `sw_status` reads it as running - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932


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

### S240 - A `TIMEOUT` names a window that is no dialog: no title, texts "Title / Description / Button1 / Button2" - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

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

### S280 - S188 (a): a cancelled `sw_connect {launch:true}` still started SOLIDWORKS, `recentOps` "completed (after the caller gave up)" - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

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

### S281 - S188 (b): `doc_open` of an AP242 STEP stopped on the reader's "not a STEP AP203 or AP214 file" question, and completed after its caller gave up with no document named - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

S188 (b), split out of S188 (which stays Open for the owner's point, a cancel during
`sw_connect`'s wait for SOLIDWORKS' startup) in the run of 2026-11-27, group 6. Sorted out of the
entry of 2026-12-03 ("an envelope block placed and mated in a large assembly", point 1), build
`20261130-090728`: `doc_open` of a 4.3 MB AP242 STEP written by another CAD system went to the
background after 120 s and failed `DIALOG_BLOCKING` on "The file being read in is not a STEP AP203
or AP214 file. Do you want to continue ?" [Yes, No]; `dialog_respond {handle, button:"Yes"}` a
moment later `ENTITY_NOT_FOUND`, only "Progress..." left, the import going on. `sw_status` then
read `doc_open` completed after the caller gave up, 308 s, `succeeded: true`, while `doc_list`
showed no imported document and a 7.5 MB `.err` file was left beside the STEP.
Decided 2026-12-05 in the plan, not the owner: the AP242 question answered Yes by `doc_open`'s own
dialog rule and a late completion naming its document, because the call asked for that import and
the question has one answer that continues it (`## Run 2026-11-27`).
Probe 2026-12-20, 2023 SP3: `model_export {stepAp:242}` is refused (SOLIDWORKS wrote AP203); an
AP214 export given AP242's schema name (`AP242_MANAGED_MODEL_BASED_3D_ENGINEERING_MIM_LF`) makes
`LoadFile4` show the question, title "SOLIDWORKS", beside "Progress..." ("Parsing file, pass 1");
Yes imports one solid of the right volume (an untitled "Creating model" window meanwhile), No ends
the import with no document. The late `doc_open` read only "completed (after the caller gave up)".
Cause: no dialog rule of `doc_open` covered the question, so the dispatcher answered the caller
`DIALOG_BLOCKING` after 2.5 s and left the import waiting; and a call's record kept its status and
error only, so a late completion could not say what it left.
Fix: `DialogRules.StepSchemaContinueYes` (title `^SOLIDWORKS$`, text "not a STEP AP203 or AP214
file", Yes), in `doc_open`'s rules for a STEP only, as S207's `DiscardSketchYes` is for
`sketch_finish {discard}` only; the result's `dialogsHandled` names it. `OperationContext.Outcome`,
set by a tool's work, goes into `recentOps` and `lateCompletions` (`outcome`) for a call its caller
gave up on; `doc_open` sets it from `OpenOutcome.Describe` (interop-free): "opened D4 'x' (part); it
is the target", "no document is open from it: D4 'x' was no longer open when it ended" (read from
SOLIDWORKS' open documents as the call ends), or for a failed call "no document is open from it" or
the documents it left open. `docs/DESIGN.md` (timeouts), `docs/solidworks-api-notes.md` (STEP
import). No tool description changed.
Decided 2026-12-20 by the run, not the owner: the test's AP242 file is an AP214 export given
AP242's schema name, because SOLIDWORKS 2023 here writes AP203 when AP242 is asked and the reader
asks of the schema name it reads.
Decided 2026-12-20 by the run, not the owner: the outcome is recorded for a call its caller gave up
on only, and set by `doc_open` only, because a caller that read the result has it, `recentOps`
keeps its ten rows short, and the other tools' late completions were not part of the step.
Decided 2026-12-20 by the run, not the owner: no rule for the import's progress windows, because
the test's import passed with them up; a large import whose progress window keeps SOLIDWORKS'
window disabled past 2.5 s after the question was not probed, and would still answer
`DIALOG_BLOCKING` naming "Progress...".
Test before: live `ExportLiveTests.A_step_ap242_file_imports_with_the_reader_s_schema_question_answered_yes`
failed: "DIALOG_BLOCKING: 'doc_open' is waiting on a SOLIDWORKS dialog: … 'SOLIDWORKS': "Warning:
The file being read in is not a STEP AP203 or AP214 file. Do you want to continue ?" [buttons: Yes,
No]; … 'Progress...': "Parsing file, pass 1" [buttons: ]".
Tests after: it (one solid, 120000 mm³, `dialogsHandled` naming the rule); new unit
`DispatcherTests.A_call_its_caller_gave_up_on_names_what_it_left_and_one_read_in_time_does_not`,
`DispatcherTests.Doc_open_s_outcome_names_the_document_or_says_none_is_open`,
`DialogRuleTests.The_step_reader_s_question_of_an_ap242_file_is_answered_yes_and_nothing_else_is`;
unit tests 497/497, `DispatcherTests` 17/17 four times; live 11/11: `ExportLiveTests`
`An_exported_step_imports_back_as_one_solid_of_the_same_volume`,
`A_saved_part_reopens_as_owned_target_with_its_geometry`,
`A_file_that_is_already_open_is_not_reopened_and_keeps_its_access`,
`An_exported_stl_imports_back_with_a_body`,
`Open_refuses_missing_files_unknown_types_and_unknown_configurations`, `A_read_only_open_is_reported`,
`M0LiveTests` `A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`,
`Status_gives_a_failed_call_s_error_code_not_its_text`,
`Status_reads_a_call_past_its_limit_as_hung_when_SOLIDWORKS_idles_and_not_when_it_computes`,
`Connect_reports_the_revision`; `check_repo` ok. Not run: `--check-catalog` and the catalog test
(no description changed).
Made stricter: `doc_open` of a STEP continues past the reader's AP242 question (was: held on it,
`DIALOG_BLOCKING`); a `doc_open` its caller gave up on names what it left (was: "completed" only).
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S271 - `equation_set` of a global is `ok` while SOLIDWORKS refuses the value another equation then gives a dimension: the model unchanged - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-20 (the scenario test
of group 5, build `20261220-020103`), point 2. In a part of two configurations, `"L" = 0mm` with
`configs:"this"` while the global `"O"` was 0 made the depth row `"L" + "O"` read 0: `ok`,
`volumeDeltaMm3` 0, the extrude still 18 deep (`dimension_list` 18 beside the equation),
`doc_rebuild {force}` `errors: []`, `model_review` clean; the same with `configs:"all"` (`"L" =
-2mm`, the depth row 0, the extrude still 27). In a part of one configuration too: `"g" = 0mm`
under `"half" = "g" / 2` and the depth `= "half"`: `ok`, the volume unchanged, every row over it
read 0 while the dimension stayed 25 (and `"u" = <depth> + 1mm` read 26). The same 0 set on the
dimension's row itself was `VERIFY_FAILED` and rolled back, as it should be. The equations and
the model disagree, and nothing says so.

Of group 5's kind (`equation_set`, S252's and S118's code), taken into group 6 of the run of
2026-11-27. Near S175 (equations rebound by name to a remade pattern do not drive it,
`equation_set` `ok`), and apart from it: there the equations no longer drive their dimensions;
here they drive, and SOLIDWORKS refuses in silence the value they give a dimension. Local.
Decided 2026-12-20 by the run, not the owner: after a write, the dimensions the written rows
drive are read back, and one whose value differs from its row's is an error with the write
rolled back, as a refused write is, because a result `ok` over a model that did not change is
what the group fixes.
Cause: `equation_set`'s tier B (`VerifyEquation`) read back the rows it wrote, and a dimension
only on a row it wrote. A global's value reached a dimension through another row, which
SOLIDWORKS evaluated to the refused value while the dimension kept its old one, and no check
looked there.
Fix: `PropertiesService.CheckDriven`, run in `SetEquations`' `Verify` for each written row: the
rows that use it, directly or through further rows (by their quoted names), are followed; each
dimension row among them that the call did not write itself, with a value and a dimension found
(in a part also by its name without the document's suffix), is read against its dimension in
the document's units as `VerifyEquation` does. One that differs is a problem of the written
row: "<row> evaluates to 0, but <dimension> is 18 mm after the rebuild: SOLIDWORKS did not take
the value it gives (one the dimension can't have, such as 0?)", so the forced-rebuild retry,
the rollback (`RestoreEquations`, configs `this` and `all` alike) and `VERIFY_FAILED` follow as
for a row of its own. Rows that agree add the check "<n> dimension(s) it drives through other
equations read back". No tool description changed.
Not covered: a row that no longer evaluates after the write is not judged (as before); only
the active configuration is read. Bears on S175: there the pattern's spacings read 90 and 50
under rows of 110 and 60, which this check would now name and roll back; not tested here, so
S175 stays Open.
Test before: live `ConfigurationLiveTests.Equation_set_of_a_global_that_gives_a_dimension_a_value_SOLIDWORKS_refuses_fails_and_is_rolled_back`
(the item's case: two configurations, the second active, `"O"` 0, `"L"` 18, the depth
`"L" + "O"`, `"L" = 0mm` with `this`) and
`PropertiesLiveTests.A_global_that_gives_a_dimension_through_another_equation_a_value_it_refuses_fails_and_is_rolled_back`
(one configuration, `"g" = 0mm` under `"half"` and the depth, `"u"` over the depth; and a batch)
both failed: "Assert.Throws() Failure: No exception was thrown, Expected:
typeof(SolidWorksMcp.Core.SwException)". (A first run met S92's state, every equation refused;
SOLIDWORKS restarted.)
Tests after: both pass (`VERIFY_FAILED` naming the depth, rolled back, `"L"` 18 in both
configurations, the volume and every row as before; a value the depth takes still goes
through); live 24/24 of the tests that call `equation_set`: `ConfigurationLiveTests` 3 (S252's
two and S263's), `PropertiesLiveTests` 11, `FeatureManagementLiveTests` 6, `PartFeatureLiveTests`
`An_equal_chamfer_names_its_two_legs_and_an_equation_on_one_warns_of_the_other`,
`AssemblyLiveTests` `Dimension_set_on_a_mate_angle_an_equation_drives_names_the_equation_and_its_variable`
and `An_assembly_adopted_after_the_server_saved_its_parts_does_not_read_as_changed_by_the_user`,
`SketchEditLiveTests` `Finishing_an_edited_sketch_whose_rebuild_adds_a_body_gives_the_change`;
unit tests 497/497; `check_repo` ok. Not run: `--check-catalog` and the catalog test (no
description changed).
Made stricter: `equation_set` fails `VERIFY_FAILED` and rolls back when a dimension its rows
drive through other equations does not take the value they give (was: `ok`, the model
unchanged); a dimension that already disagreed with its row before the call fails it too.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet
decided.

### S272 - `feature_suppress_set {configs:"all"}` gives the active configuration's `previous` only, and no word of the other configurations it changed - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932


**A result reported `ok` while misleading.** Sorted out of the entry of 2026-12-20 (the scenario
test of group 5, build `20261220-020103`), point 4. `feature_suppress_set {features:[<mate>],
suppressed:false, configs:"all"}`, the way out S229's warning names, gave only `previous: false`
(the active configuration's state) and no word that it unsuppressed the mate in the other
configuration, which it did (read active there after `config_activate`). The result reads as if
nothing changed.

Of group 5's kind: the configurations work of S253 (`asm_component_set {configuration}` names the
configurations it changed besides the active one) and S229 (a mate's configurations), both closed
2026-12-20. Local.
Decided 2026-12-20 by the run, not the owner: its result names, as S253's does, the
configurations whose state it changed besides the active one, a field or a warning in the
result, no description changed unless paid for by trimming, because a change made in other
configurations that reads as none is what group 5 fixed for components and mates.
Test to start from: a mate suppressed in one of two configurations and active in the other,
`feature_suppress_set {suppressed:false, configs:"all"}` from the configuration where it is
active (fails now: `previous: false` only, the other configuration not named).
Cause: with `configs:"all"`, `SuppressAsync` set the state through `IFeature.SetSuppression2` for every
configuration and verified each (`InState`), but its result's `features` read the active configuration
only (`previous`, `suppressed`), and nothing compared the other configurations before and after.
Fix: with `all` in a document of more than one configuration, the state of each target in each
configuration is read before and after (`IsSuppressed2`, one name at a time), and the configurations
besides the active one where a target differs are named in the new `changedIn` field and in a warning
("Also unsuppressed in 'Second' (configs 'all'); 'previous' is the active configuration's state
only."). Nothing named when no other configuration changed, with `this`, or in one configuration. No
tool description changed (the field is in the result only; the catalog is unchanged).
Test before: `AssemblyLiveTests.Suppress_with_configs_all_names_the_other_configurations_it_changed`
(two cubes, a coincident mate added with `this`: active in the first configuration, suppressed in
'Second'; `feature_suppress_set {suppressed:false, configs:"all"}` from the first), run with the
new read disabled, failed: "Assert.Equal() Failure: Collections differ, Expected: ["Second"],
Actual: null".
Tests after: that test (`all` unsuppress: `previous` false, `changedIn` ['Second'] and the warning; the
same again: none; `all` suppress: 'Second' named; `this`: none) 1/1;
`FeatureManagementLiveTests` `Suppress_and_unsuppress_round_trip_with_previous_states` and
`Suppress_refuses_system_features_and_unknown_configs` 2/2;
`AssemblyLiveTests.A_mate_added_in_one_of_two_configurations_is_suppressed_in_the_other_and_named` (calls
`all`) 1/1; unit tests 497/497; `check_repo` ok. Not run: `--check-catalog` and the catalog test (no
description changed).
Made stricter: `feature_suppress_set` with `configs:"all"` names the configurations besides the active
one whose state it changed, where it read `previous` of the active one only with no word of the rest.
Decided 2026-12-20 by the run, not the owner: both a field (`changedIn`) and a warning, because the
warning is what a caller reads, and it says `previous` is the active configuration's alone; the field is
the same names for a program. A configuration where the state did not change is not named.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet decided.

### S279 - The dispatcher hands back a call's result before it records the call as done, so `recentOps` may read a finished call as running - BUILT 2026-12-20, proof: the scenario test of build 20261220-085932

**A result reported wrong for a moment.** Met by the run of 2026-11-27 on 2026-12-20, in S177's
step (S278): with new dispatcher tests run first, `DispatcherTests.Exceptions_propagate_and_are_recorded`
read the last operation's status "running" for a call that had already failed. `StaDispatcher`
completed the caller's task before it wrote the operation's record (`Last`), so a caller that
reads the record at once (the next call's `sw_status`, `recentOps`) could see a finished call as
still running. Of group 6's kind (`Com/StaDispatcher.cs`). Local.
Decided 2026-12-20 by the run, not the owner: the record of a call is written before its task is
completed, so what the caller reads afterwards is always settled, because a status that lags the
result is a status reported wrong.
Cause: `WorkItem<T>.Execute` and `Fail` completed the caller's `TaskCompletionSource` at once, and the
STA thread wrote `_last` and `_recent` afterwards, after the GC pass, `OperationEnded` and the release
of the cross-process lock.
Fix: `Execute` and `Fail` keep the outcome and mark the item finished (so a timed-out caller still
finds it finished, and the late-completion callback runs as before); the new `WorkItem.Complete()`
gives it to the caller's task. The dispatcher writes `_last` and `_recent`, then calls `Complete()`
(in a `finally`), and only then does the cleanup (GC, `OperationEnded`, the lock's release), so the
caller does not wait for the cleanup, as it did not before. A call's recorded duration no longer
includes that cleanup. New `internal Action? BeforeRecord` on `StaDispatcher`, a test hook run just
before the record is written. No tool description changed.
Test before: `DispatcherTests.A_call_s_record_is_written_before_its_caller_gets_the_answer` (a call
that fails, `BeforeRecord` delaying the write 300 ms, `Last` and `Recent` read in the `finally` of the
caller's await, no wait), with the order as it was, failed: "Assert.Equal() Failure: Strings differ,
Expected: "failed", Actual: "running"".
Tests after: that test 1/1; `DispatcherTests` 18/18, five runs in a row; unit tests 498/498;
`check_repo` ok; live, M0: `Status_gives_a_failed_call_s_error_code_not_its_text`,
`A_modal_dialog_returns_DIALOG_BLOCKING_and_can_be_answered`,
`Status_reads_a_call_past_its_limit_as_hung_when_SOLIDWORKS_idles_and_not_when_it_computes`,
`A_call_holds_CommandInProgress_for_its_length_and_gives_it_back`, `Connect_reports_the_revision` 5/5. The
S278, S236, S280 and S281 dispatcher tests pass in the same runs. Not run: `--check-catalog` and
the catalog test (no description changed).
Made stricter: `DispatcherTests.Runs_work_on_an_sta_thread_and_returns_the_result`,
`Exceptions_propagate_and_are_recorded` and `A_call_its_caller_gave_up_on_names_what_it_left_and_one_read_in_time_does_not`
no longer wait for the record (`Settled`, up to 2 s): they read `Last` and `Recent` at once, as a
caller does. `Settled` stays for the two checks of a call whose caller gave up (cancelled or timed
out), whose exception does not wait for the record.
Local: on `sw2023`, in build `20261220-085932`. Upstream: not yet decided.
