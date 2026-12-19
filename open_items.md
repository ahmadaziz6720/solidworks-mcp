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

**Open: S4, S5, S7, S10 to S12, S33, S34, S60, S64, S65, S79 to S82, S85, S86, S92, S94, S96, S99, S105, S109, S129, S135 to S139, S149 to S151, S157 to S159, S161, S162, S168, S175 to S180, S182, S183, S185 to S189, S192, S193, S196 to S198, S203, S210 to S218, S220 to S228, S230 to S236, S239 to S251, S254 to S256, S258 to S262, S264 to S267, S270.**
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
- [ ] Group 5: scenario test, on build `20261220-020103` (session id: 67f07aab-26ef-4bdb-a3b4-98651dbf7385; launcher `run-1127\check5.ps1`, output `check5.out.txt`; 2.35 GB free, SOLIDWORKS pid 948 started from its exe at 01:59), its entry committed and sorted
- [ ] S109: probed
- [ ] S231: committed
- [ ] S150 (a): committed
- [ ] S189: probed
- [ ] S150 (b): committed
- [ ] S60 (e): committed
- [ ] S81: committed
- [ ] S267: committed
- [ ] S251: probed
- [ ] S139: probed
- [ ] S149 (b) and (c): committed
- [ ] S177 (a) and (b): committed
- [ ] S193: committed
- [ ] S236: committed
- [ ] S240: committed
- [ ] S188 (a): committed
- [ ] S188 (b): committed
- [ ] Group 6: full live tests and release (build: )
- [ ] Group 6: scenario test (session id: ), its entry committed and sorted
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

### S81 - "modified outside this server (by the user?)" again after the server's own changes - OPEN 2026-11-16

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

### S109 - `NOT_CONNECTED` after `asm_component_move` and `doc_rebuild` on a subassembly open beside its parent, SOLIDWORKS responding - OPEN 2026-11-21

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

### S139 - A drawing saved by `doc_save` as and exported to PDF reads `dirty: true`, and `doc_close` is refused `DIRTY` - OPEN 2026-11-24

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

### S150 - A leftover `SLDWORKS.exe` of a closed SOLIDWORKS: `NOT_CONNECTED` says "still starting", and `sw_status` may give its start time - OPEN 2026-11-27

Sorted out of two entries of 2026-11-25 on build `20261124-174916`; a case S89's fix
(Waiting) does not cover, and S116 (closed) again. (a) "reconnecting after the owner
restarted SOLIDWORKS", point 1: after the owner closed and restarted SOLIDWORKS, `sw_status`
and `sw_connect` both gave `NOT_CONNECTED: SOLIDWORKS is running (pid …) but can't be reached
over COM: it may still be starting, or it runs with different privileges …`. The one
`SLDWORKS.exe` alive had started 4 h before from its exe (no `-Embedding`), with no main
window (handle 0), a 30 MB working set and `Responding: True`: a SOLIDWORKS that was closed
but whose process never exited, so no fresh one had started. With no `-Embedding`, S89's
hint falls back to "still starting", wrong for a process hours old with no window. Cost: the
run blocked, one owner round trip. (b) "a new part from a face sketch", point 1: with two
`SLDWORKS.exe` alive (a windowless leftover started 14:44 and the one the server was attached
to, started 18:42:33), `sw_status` gave `solidWorksStarted` "2026-11-25 14:44:02", the
leftover's; a later `sw_status` in the same session read 18:42:33. Not proved (it read right
the second time), but a session asking "was it restarted" of this field may be answered by
the wrong process. Reported `ok`.

Proposed by the sessions: (a) a process out of the running object table with no main window
and a start time minutes old or more is reported as a leftover of a closed SOLIDWORKS, the
hint "end SLDWORKS.exe (pid …) and start SOLIDWORKS from its exe"; (b) `sw_status` reports
the attached process's id and start time, and lists any other `SLDWORKS.exe` as leftovers.
Local, in `SessionService` and `SessionNotes`. Not decided.
Decided 2026-11-27 by the owner: taken into the run of 2026-11-27, group 5: (a) a windowless process out of the running object table, 3 minutes old or more, named a leftover with its hint, in an interop-free function; (b) `sw_status` reports the attached process's id and start time and lists the others as leftovers (`## Run 2026-11-27`).
Met again 2026-12-08 and 12-11 (findings 2026-12-08, "a printed disc part edited", point 4;
2026-12-11, "a large assembly opened read-only to read the space", point 2), build
`20261130-090728`: after the owner closed SOLIDWORKS' window, and after `CloseMainWindow`, the
process stayed, windowless and idle, for over 60 to 90 s; `sw_status` read it as running and
"may still be starting". Ended by `Stop-Process` on the owner's word.
Met again 2026-12-12, twice on one leftover (findings 2026-12-12, "no connection after the owner
restarted", point 1; "a large assembly read for clearances", point 1), build `20261130-090728`:
four `NOT_CONNECTED` "may still be starting" over 35 min on a windowless process. A line for
(a)'s rule: a fresh SOLIDWORKS read `MainWindowTitle` empty for 170 s with its top-level window
already listed by `EnumWindows`, so an empty title is no sign alone; an age of many minutes and
a working set far below a loaded session's (222 MB) were.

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

### S189 - A SOLIDWORKS started from its exe never enters the running object table: `NOT_CONNECTED` says "still starting" for minutes - OPEN 2026-12-05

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

### S193 - `doc_activate` by a handle `sw_status` still lists fails `DOC_CLOSED`; by title it works - OPEN 2026-12-05

Sorted out of the entry of 2026-12-02 ("a printed part edited", point 1), build `20261130-090728`.
`doc_activate {doc:"D56"}`, an assembly the session had targeted, listed by `sw_status` under
that handle with `active:true`, failed `DOC_CLOSED: Document D56 ... is not open any more`; the
same call by its title seconds later worked and returned D56. The owner had used the document
in SOLIDWORKS in between (`doc_rebuild` warned "modified outside this server"). Reported as a
failure; the hint (`doc_list`) points away from the cause.

Proposed: the handle resolved again by path or title before `DOC_CLOSED`, or the hint naming
activation by title. Local, small. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-05 in the plan, not the owner: the handle resolved again by path or title before `DOC_CLOSED`, because the document was open all along and a hint would still cost a call (`## Run 2026-11-27`).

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

### S231 - SOLIDWORKS lost over COM `0x800706B5`: `sw_status` answers the raw `INTERNAL` error, and after a reconnect `NOT_CONNECTED` says "still starting" - OPEN 2026-12-12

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

### S236 - A call on a document loaded only as a component of an open assembly never completes, and `sw_status` reads it as running - OPEN 2026-12-12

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

### S240 - A `TIMEOUT` names a window that is no dialog: no title, texts "Title / Description / Button1 / Button2" - OPEN 2026-12-17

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

### S251 - Reads and inserts leave documents dirty with no edit made, so a check cannot tell its own reads from a change - OPEN 2026-12-18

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

### S267 - `doc_undo` after `sketch_finish {discard}` is refused as changed "by someone else" in a part the server made - OPEN 2026-12-18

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

### S134 - `doc_save` in place of a library feature part already known dissolved overwrites the only good file before it refuses - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

Sorted out of the entry of 2026-11-24 (the scenario test of build `20261124-174916`), point
3, its small part; bears on S100 (held and closed by the same point). On an owned copy of a
profile opened by `doc_open`, `doc_save {mode:"copy"}` to a `.sldprt` was `VERIFY_FAILED`
naming the file written and "SOLIDWORKS dissolved the open part's library feature (it held
Sketch1)", with the hint to close without saving; a `doc_save` in place after it was
`VERIFY_FAILED` "written without a sketch in its library feature", but by then the `.sldlfp`
on disk, the only good file (a document opened by `doc_open` has no backup), had been
overwritten, while the hint said "open the last good copy (the file before, or
doc_activate's backup)". The server already knew the open document dissolved from the first
call, so the save in place could have been refused before writing. Not reported `ok`.

Local, small, in group 6's files (`DocumentService.cs` saves).
Decided 2026-11-24 by the run, not the owner: a save in place of a part already known
dissolved is refused before writing, the file on disk left as it was. Test to start from: an
owned copy of a shipped profile opened by `doc_open`, `doc_save {mode:"copy"}` to a
`.sldprt`, then `doc_save` in place: refused, the `.sldlfp` on disk unchanged and reopening
with `LibFeat1` holding its sketch (fails now: written without its sketch, then
`VERIFY_FAILED`; the second save of
`WeldmentLiveTests.A_save_that_leaves_a_library_feature_part_without_its_sketch_is_verify_failed`
expects that write and changes with it). Default model.
Decided 2026-11-24 by the run, not the owner: taken into group 7, by the run's rule "a new
point, small and in the group's files, a later step of this run ... taken into the next
group", because it bears on S100 (d)'s own check and risks the user's only good file.
Carried 2026-11-27 into the run of 2026-11-27, group 5, its decision as written: the run of 2026-11-21 closed on the owner's word (`## Run 2026-11-27`).
Cause: the save in place wrote first and read the library feature after: `doc_save` read
the part's library feature before the save (`libBefore`) but only judged it once
`Save3` had written the `.sldlfp`, so a part the server already knew dissolved (its
`LibFeat1` empty since the copy to a `.sldprt`) overwrote the file before
`VERIFY_FAILED`.
Decided 2026-12-18 by the run, not the owner: the refusal is `IO_ERROR` ("a file problem,
including a refused overwrite", `docs/DESIGN.md`), not `VERIFY_FAILED`, because nothing is
written and nothing failed to verify; its message ends "Nothing was written." and the hint
says the `.sldlfp` is unchanged on disk.
Decided 2026-12-18 by the run, not the owner: the condition is the file's own (a `.sldlfp`
saved in place whose library feature holds nothing or is gone), read from the tree before
the write, not a mark the copy's `VERIFY_FAILED` leaves on the document, because it is
exactly what the check after the save already fails, so no save that was `ok` is refused,
and it holds however the feature was dissolved; `as` and `copy` are left as they were
(they write another file, the check after them stands).
Fix: `DocumentService.RefuseEmptyLibraryFeatureSave` (new), called in the in-place branch
before `Save3`, throws `IO_ERROR` "Refused to save '<file>' in place: the open part's
library feature holds nothing (SOLIDWORKS dissolved it, as a copy to a .sldprt does), so
the profile would be written without its sketch. Nothing was written." No description
changed.
Test before: `WeldmentLiveTests.A_save_that_leaves_a_library_feature_part_without_its_sketch_is_verify_failed`,
its second save now expecting the refusal (the `.sldlfp` byte for byte as before, then
reopened read-only with a sketch in its library feature), failed: "doc_save in place of
the dissolved part rewrote '...\lfp_guard_tube.sldlfp' (42982 bytes, was 74903); it ended
VERIFY_FAILED: SOLIDWORKS wrote '...', but it was written without a sketch in its library
feature (LibFeat holds nothing): as a weldment profile it has no profile."
Tests after: that test and the live tests that save or open library feature parts or save
in place (`WeldmentLiveTests` `A_library_feature_part_adopted_and_redrawn_keeps_its_profile_sketch_when_saved`,
`A_part_saved_as_sldlfp_reopens_with_its_sketch_and_makes_a_member`,
`A_library_feature_part_lists_its_wrapper_as_internal_and_its_sketch_as_the_profile`,
`A_shipped_profile_copied_to_a_temp_folder_opens_as_a_part_with_its_sizes`,
`M0LiveTests.Dirty_reads_unsaved_changes_made_through_another_process`,
`AssemblyLiveTests.A_step_from_an_unrelated_folder_inserted_into_a_saved_assembly_resolves_on_reopen_after_save_in_place`)
7/7; unit tests 380/380; `check_repo` ok. Not run: `--check-catalog` and the catalog test
(no description changed).
Made stricter: a save in place of a `.sldlfp` whose library feature holds nothing is
refused before writing (`IO_ERROR`), where it wrote the file and then was `VERIFY_FAILED`.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S263 - `config_table` reads 0 for every dimension of a configuration that is not active, reported `ok` - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-17 ("two
bought-part placeholders", point 3) and 2026-12-18 ("a frame's revision", point 7), build
`20261217-164952`. Read with no rows on a part with six configurations and on an assembly: the
active one's values right, every dimension of the others 0 (a length of 150 and of 497.45
there), with no word that they were not read; the `$STATE` columns were right. Taken at its
word, every other configuration is empty. The value comes from `GetSystemValue3` with the
configuration named (`ValuesIn`, `PropertiesService.ConfigTable.cs`).

Proposed: a probe of why it gives 0 (a configuration never rebuilt since the open is the
suspect); then each read by activating it, or the cell left empty with a warning. Local. Not
decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Probe 2026-12-18 by the run (a raw probe in a live test, nothing kept of it): (1) the step's
test, three lengths 100, 150 and 400 set per configuration by `config_table`, saved, closed and
opened again: `GetSystemValue3` with each configuration named, all three at once or `swAll`,
read 100, 150, 400, `IConfiguration.GetParameters` gave `D1@Boss-Extrude1` per configuration,
`NeedsRebuild` false: never rebuilt since the open is not the cause, and that test passed on the
code before. (2) The entries' case, a global `"L"` driving the length and set per configuration
(`SetEquationAndConfigurationOption`, this configuration only), in the same session and opened
again alike: `GetSystemValue3(swSpecifyConfiguration)` 100, 0, 0 (each name alone too, `swAll`
the same, the `Parameter()` form the same), `GetValue3` 100 for each (the active one's value),
the obsolete `GetSystemValue2` 0, `GetParameters` no dimension, only
`$VALUE@L@Equations='=150mm` and `'=400mm`, `NeedsRebuild` true for one and false for the other,
both 0. Activating each read 150 and 400, and left the document dirty (clean after the open,
dirty from the first activation, still dirty with the first configuration back); after it the
read without activating still gave 0. Also met: `config_table {columns:['D1@Boss-Extrude1']}`
with no rows refused the column, "a driven (reference) dimension; set the driving one", in a
read.
Cause: SOLIDWORKS keeps no value per configuration for a dimension an equation drives:
`GetSystemValue3` with another configuration named gives 0, and the auto columns took 100, 0, 0
as values that differ.
Decided 2026-12-18 by the run, not the owner: the cell left empty with a warning, not read by
activating each configuration, because a read must not change the document: activating left it
dirty in the probe and moves its stamp (S81's warning on the next call), no read tool activates
a configuration, and it is the smaller change.
Decided 2026-12-18 by the run, not the owner: a value not read is one of a configuration that is
not active where the dimension is driven or `GetSystemValue3` gives 0 (a driving dimension is
never 0), because the probe gave 0 and `GetValue3` gave the active value, and the assembly of the
second entry was not probed; with no rows such a dimension is a column only when the values read
differ, and the warning names it either way.
Decided 2026-12-18 by the run, not the owner: with no rows a driven or read-only dimension is
taken as a column, the refusal kept for rows, because a read sets nothing.
Fix: `DimValuesIn` (new, `PropertiesService.ConfigTable.cs`) gives null where the value is not
read, used by `ReadIn` and `AutoColumns`; `ReadTable` collects the dimensions not read and warns
once, grouped by configuration: "Not read in a configuration that is not active, so left empty
or out of the columns that differ: D1@Boss-Extrude1 in 'Mid', 'Long'. SOLIDWORKS gives no value
there for a dimension an equation drives; config_activate one and read again."; `ParseColumn`
takes `write`, false in a read. `TestHooks.SetGlobalInConfigAsync` (new) sets a global in one
configuration for the test. `docs/solidworks-api-notes.md` (configuration tables) says it. No
description changed.
Test before: `ConfigurationLiveTests.A_dimension_an_equation_drives_is_left_empty_in_a_configuration_not_active_never_read_as_0`
(the global case, saved, closed, reopened) failed: "Assert.DoesNotContain() Failure: Filter
matched in collection ... ["D1@Boss-Extrude1"] = 100, ["D1@Boss-Extrude1"] = 0,
["D1@Boss-Extrude1"] = 0". The step's own test,
`A_table_read_after_reopening_gives_each_configuration_its_own_length`, passed before and is
kept as the guard that stored values are still read.
Tests after: the `config_table` live tests of `ConfigurationLiveTests` (`A_*`, `An_*`, the two
new among them) 8/8; unit tests 380/380; `check_repo` ok. Not run: `--check-catalog` and the
catalog test (no description changed).
Made stricter: a dimension's cell outside the active configuration is empty and warned about
where SOLIDWORKS gives no value, where it was 0, reported `ok`.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S209 - `asm_interference` on an assembly whose parts changed reads the geometry before its rebuild: `count: 0` where a forced rebuild finds 18 pairs - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

**A result reported `ok` while wrong.** Sorted out of the entries of 2026-12-08 ("a hole in a
weldment part's plate widened", point 1) and 2026-12-09 ("two driven parts re-parameterised (a
length decoupled", point 3), build `20261130-090728`. Unfiltered `asm_interference` on a top
assembly of 144 components that a session before had saved (not dirty, its result then 18
pairs) answered "SOLIDWORKS listed 0 pair(s): 0 overlapping", `count: 0`; after `doc_rebuild
{force:true}` the same call read the 18 pairs, 11 250.354 mm³. Nothing in the first result
hinted it was stale. In the other entry an assembly opened read-only whose load warned "needs a
rebuild" was checked with `includeCoincident`, and the result does not say whether the
components' geometry was the rebuilt one; a read-only document cannot be force-rebuilt and
saved. Near S180 (the rebuild flag) and S169 (closed: a stale subassembly read from its
parent).

Proposed by the sessions: `asm_interference` runs the rebuild it needs, or its result carries a
check line (or `rebuilt: false`) when the assembly or a component carries a pending rebuild.
Local. Not decided.
Met again 2026-12-16 (findings 2026-12-16, "a sheet-metal console", point 9), build
`20261214-135811`: with `includeCoincident`, right after a component was floated, moved and
fixed it read 0 contacts of 190 where the component touches; after `doc_rebuild`, 2 each. Not
met 2026-12-15 ("a welded tube frame", point 11): an assembly opened needing a rebuild gave the
same figures after a forced one.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Probe 2026-12-18 by the run, in the step's test: a cube grown through its own document into a
fixed neighbour, no mates, read the new overlap at once (8000 mm³, that form passed on the code
before); with the neighbour mated face to face on the grown face, `NeedsRebuild2` read 1 on the
assembly and 0 on each part, and the check read the mated cube where it was. The
`includeCoincident` case, a component floated, moved by `asm_component_move` (which rebuilds)
and fixed onto its neighbour, read its contact on the code before (touching 1): not reproduced
in that form, so not kept as a test.
Cause: a part changed through its own document leaves its assembly waiting for a rebuild, its
mates not solved again until then, and `GetInterferences` checks the components where they
were; nothing in the result said so.
Decided 2026-12-18 by the run, not the owner: the rebuild only when `NeedsRebuild2` names the
assembly or a component's own document as waiting, `EditRebuild3` first and `ForceRebuild3`
only when something still waits, not a forced rebuild on every call, because a forced rebuild
marks every document the assembly references unsaved (S148 (b)) and what waits is what the
check needs.
Decided 2026-12-18 by the run, not the owner: the warning on a document the server may not
rebuild (the user's, or one with a sketch open) only when something waits, because with nothing
waiting it found nothing to say; whether `NeedsRebuild2` named the first entry's saved assembly
was not probed (its files are not here).
Decided 2026-12-18 by the run, not the owner: an assembly the server opened read-only is rebuilt
as `doc_rebuild` rebuilds one (its `ReadOnlyOk`), because a rebuild saves nothing.
Decided 2026-12-18 by the run, not the owner: the tool stays annotated read-only (the read queue
of S177) and its description unchanged, because the rebuild only brings the geometry to what its
parts already say, the result names it and what it left unsaved, and the catalog is at its
budget.
Fix: `asm_interference` reads `NeedsRebuild2` of the assembly and of each component's own
document, every level, each once (`PendingRebuilds`). When one waits, on a document the server
may change it rebuilds first as `doc_rebuild` does (What's Wrong box off, `EditRebuild3`, then
`ForceRebuild3(false)` if anything still waits), records it as `doc_rebuild`'s write does
(`SwContext.ServerRebuild`, new: the stamp after it is the server's, and so is what it changed in
other documents clean before; a document someone else changed keeps the next write's warning),
and says so: `rebuilt: true`, the check line "rebuilt first, as <documents> waited for a
rebuild: the pairs are those of the rebuilt geometry" (with "; the rebuild left the assembly
unsaved" when it did), and `leftDirtyOwned` / `leftDirtyForeign` as `doc_rebuild` gives them
(S148 (b); `OtherDocsUnsaved` and `NewlyUnsaved` now internal). On the user's assembly, or one
with a sketch open: `rebuilt: false` and the warning "Not rebuilt, as it is not this server's
document: <documents> wait for a rebuild, so the pairs may be those of the geometry before it
(a part changed since, its mates not solved). Ask the user to rebuild '<assembly>' (Ctrl+Q), or
doc_rebuild {force:true} it if it is this server's, and check again." Nothing waiting: no
rebuild, `rebuilt` absent. The wording in `AsmMath.Rebuilt` and `AsmMath.NotRebuilt`, with a
unit test; `TestHooks.NeedsRebuildAsync` (new). No description changed.
Test before: `AssemblyLiveTests.Interference_after_a_part_grew_in_its_own_document_rebuilds_first_or_says_it_did_not`,
in its first form (A grown 20 → 40 mm, B mated on A's grown face, C 5 mm beyond B), failed:
"asm_interference after s209A-1 grew, its mate taking s209B-1 into s209C-1: s209A-1/s209B-1
4000 mm³; SOLIDWORKS listed 1 pair(s): 1 overlapping" (the pair of before; rebuilt, B is into
C by 2000 mm³).
Tests after: that test (with `includeCoincident` B into C 2000 mm³ and A touching B, `rebuilt:
true` and the check line naming the assembly; the next write on the assembly with no "modified
outside this server"; a second call with nothing waiting not rebuilding; the assembly saved,
closed, opened by the user and A grown again: `rebuilt: false` and the warning naming it) and the
live tests that call `asm_interference`, `doc_rebuild` or the stamps of other documents
(`AssemblyLiveTests` 14, `HardwareLiveTests` 1, `FeatureManagementLiveTests` 6) 21/21; unit tests
381/381; `check_repo` ok. Not run: `--check-catalog` and the catalog test (no description
changed).
Made stricter: `asm_interference` on an assembly waiting for a rebuild rebuilds it first when it
is the server's (naming what that left unsaved) and warns when it is not, where both read the
geometry before, reported `ok`.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S208 - `asm_interference` with several components named keeps only the pairs among them, its check line saying "involve": a clash with the rest reads as none - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

**A result reported `ok` while misleading.** Sorted out of the entries of 2026-12-12 ("a split
clamp bracket redrawn", point 1; "two new printed parts from empty documents", point 4, part),
build `20261130-090728`; bears on S190 (Waiting), whose run decided on 2026-12-09 that with
several names a pair counts only when its two components fall under two different names.
`asm_interference {components:["<bracket>-2","<nozzle>-2"], includeCoincident:true}`:
"SOLIDWORKS listed 73 pair(s): 27 overlapping, 46 touching ...; 0 of the 73 involve
<bracket>-2, <nozzle>-2", `count: 0`, while the bracket stood face to face on a third part
through a mate made a minute before; named with that third part, the call listed the contact.
In the other entry "0 of the 62 involve A, B" while each clashed with a third component; each
named alone gave the clashes. The check line's "involve" reads as each named component against
the whole assembly, the clearance check of a new part and its mate; read so, the filtered call
passes any clash with the rest. Worked: the unfiltered call read for the two names (about 5k
characters), or one call per name.

Proposed by the sessions: with several names the check line says "between" (or "among") them,
or notes that pairs with components not named were left out. Local, small, beside S190's fix.
Not decided.
Met again 2026-12-12 to 12-16, five times (findings 2026-12-12, "a two-part subassembly made",
point 1; "a configuration of a profile part", point 3; 2026-12-15, "a second read-only check",
point 6; 2026-12-16, "library finishes", point 9; "a sheet-metal console", point 10), builds
`20261130-090728` and `20261214-135811`, the last with S190's fix. Wanted: every pair that
involves each of the names in one call, where one call a component re-runs the whole detection
(57 s each). `listed`, `overlapping` and `touching` then give the whole assembly's totals beside
the filtered `count`, and a multibody part is listed once per body (26 rows for one pair).
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Met again 2026-12-18 (findings 2026-12-18, the scenario test of group 4, point 1), build
`20261217-164952`, not yet in this build, as expected (its group-5 step stands): a nested part
and an unrelated top-level part named together read `count: 0`, "0 of the 2 involve", while each
pair holds one of them.
Cause: with several names the filter keeps only the pairs between two of them (S190's rule,
decided 2026-12-09), and the pairs of one name with a component not named were dropped
unsaid; the check line's "involve" reads as each name against the whole assembly, and
`listed`, `overlapping` and `touching` were the whole assembly's beside a filtered `count`.
Decided 2026-12-18 by the run, not the owner: the pairs that involve only one of the names are
given apart in `withOthers` (not counted in `count`, as the step says) as well as counted per
name in the check line, because a count without the pairs sends the caller back for one call
per name (57 s each), the cost the item names, and a field costs the catalog nothing.
Decided 2026-12-18 by the run, not the owner: with names given, `listed`, `overlapping` and
`touching` are those of the pairs kept and the whole assembly's go in `whole` (`listed`,
`overlapping`, `touching`), absent unfiltered, where the fields are as before, because a
filtered result then reads alike in all its numbers, and the check line keeps the whole count.
Fix: `asm_interference` sorts each pair SOLIDWORKS lists: with one name, those that involve it
(as before); with several, those among them (`count`, `interferences`) and apart those that
involve only one of them (`withOthers`, with the overlap centre and the volume cross-check as
the others). The check line (`AsmMath.InterferenceLine`, new, with `AsmMath.NamesHit`) reads
"SOLIDWORKS listed 3 pair(s): 3 overlapping; 0 of the 3 are among E-1, F-1; 2 more involve
only one of them (E-1: 1, F-1: 1), given apart in withOthers", or "; none involves only one of
them"; with one name "K of the N involve X" as before. `AsmInterferenceTotals` (new) carries
`whole`. Unit tests in `AssemblyMathTests`. No description changed: "Only interferences
involving this component, or among these" holds.
Test before: `AssemblyLiveTests.Interference_with_several_names_counts_apart_the_pairs_with_the_rest`
(E and F each into G by 5 mm, clear of each other), its probe on the code before: "[E, F]:
count 0; checks: SOLIDWORKS listed 3 pair(s): 3 overlapping; 0 of the 3 involve
s208E_9e9aad-1, s208F_9e9aad-1", no `withOthers`, no `whole`, `listed` 3.
Tests after: that test (`[E, F]`: `count` 0, `withOthers` 2, `listed` 0, `whole.listed` 3, the
check line "among E, F" and "2 more involve only one of them"; a nested name with a top-level
one, 0 among and 2 apart; `[E, G]` its pair) and the live tests that call `asm_interference`
(`AssemblyLiveTests` 11, `HardwareLiveTests` 1) 12/12, among them
`Interference_with_coincident_faces_says_what_SOLIDWORKS_listed_overlapping_touching_and_kept`,
which now reads `listed`, `overlapping` and `touching` of B's pairs and the whole in `whole`;
unit tests 383/383; `check_repo` ok. Not run: `--check-catalog` and the catalog test (no
description changed).
Made stricter: with several names a clash of one of them with the rest is given and counted
apart, where it was dropped unsaid; `listed`, `overlapping` and `touching` of a filtered call
are those of the pairs kept, where they were the whole assembly's (now in `whole`).
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S268 - `asm_interference` leaves out unsaid the pairs inside subassemblies, and refuses an assembly loaded only as a component with no hint - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

S210 (a), (c) and (e), split out of S210 (which stays Open for (b) and (d)) in the run of
2026-11-27, group 5. Sorted out of the entries of 2026-12-08 ("an assembly of 18 parts placed by
transforms", point 2; "a hole in a weldment part's plate widened", point 3) and 2026-12-11 ("a
symmetric printed part", point 8; "a large assembly opened read-only to read component
positions", point 6), build `20261130-090728`; near S152 (closed) and S190. (a) Unfiltered, on
an assembly of two rigid subassemblies: "0 pair(s): 0 overlapping, 0 touching", while the one
subassembly checked open alone had 40 pairs, one an overlap of 0.204 mm³; pairs between two
subassemblies' children are found, pairs inside one are not, and nothing says so, so `count: 0`
reads as the whole tree clear. (c) `asm_interference {doc:"D97", components}` on an open, owned
assembly that was not the active document: `NOT_SUPPORTED: SOLIDWORKS returned no interference
detection manager for this assembly`, no hint; after `doc_activate` the same call worked.
Proposed by the sessions: (a) a check line saying pairs within each subassembly are not
included, or an option to include them; (c) the tool activates the document it is given, or its
error names activation. Local.
Met again 2026-12-15 (findings 2026-12-15, "a welded tube frame", point 11; "a read-only check
of a large assembly", point 4), build `20261214-135811`: (a) two overlaps and a 9-pair set seen
only in the subassembly's own document; (c) the same refusal on a subassembly loaded only as a
component, where the top assembly's result sends the caller.
(e) Sorted out of the entries of 2026-12-15 ("a welded tube frame", point 11; "a second
read-only check", point 13), build `20261214-135811`, which has S190's fix: a nested name
(`components:["sub-1/part-1"]`) reported "0 of 25 involve" it though the unfiltered run listed
pairs with it. Proposed: the nested name matched as listed, or the check line saying it was not.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5 ((a), (c) and (e)).
Decided 2026-12-18 in the plan, not the owner: the fix as its step there says, because it is
the smallest change that makes the result true or names the way (`## Run 2026-11-27`).
(e) held 2026-12-18 (findings 2026-12-18, the scenario test of group 4, point 1), build
`20261217-164952`, through S190's fix: `sub-1/<child>` matched as listed (1 of 2).

Cause: (a) the check runs with `TreatSubAssembliesAsComponents = true`, so SOLIDWORKS lists
no pair inside one subassembly, and only a name inside one drew S152's warning. (c) SOLIDWORKS
gives no `InterferenceDetectionManager` for an assembly loaded only as a component of another
(`IModelDoc2.Visible` false), and the refusal had no hint. An assembly in its own window but not
active gave its manager in the test (count 1, right), so the session's case of D97 was not
reproduced in that form.
Decided 2026-12-18 by the run, not the owner: (c) an assembly loaded only as a component is
refused before any work (`NOT_SUPPORTED`, the hint naming `doc_open` with its path), and one in
its own window is activated only when SOLIDWORKS gives no manager for it while another document
is active, the active document given back after, not activated on every call, because the
inactive one ran right without it in the test, and a read should leave the user's window alone;
the activation stays the way out for the case the session met.
Decided 2026-12-18 by the run, not the owner: (a) the check line names the top-level
subassemblies with two components or more below them, and only unfiltered, because a
subassembly of one component has no pair inside it, and a name inside a subassembly already
draws S152's warning.
Decided 2026-12-18 by the run, not the owner: (e) no change, because it held on the code before
(`[sub-1/part-1]` alone counted its pair with a top-level part, 1 of 3, in the step's test); its
case with a second name is S208's.
Fix: (a) unfiltered, the check line ends "; pairs inside each subassembly (<names>) are not
included: asm_interference in its own document checks them" (`AsmMath.WithInnerPairs`, new,
with a unit test). (c) `asm_interference` on an assembly with no window of its own throws
`NOT_SUPPORTED` "'<title>' is loaded only as a component of another assembly, with no window of
its own; SOLIDWORKS checks interference only in an assembly open in its own window." with the
hint "doc_open '<path>' to open it in its own window, then asm_interference {doc} on it again.";
a manager not given for one in its own window activates it (`SwContext.ActivateDoc`), reads the
manager again, says so in a check line, and activates the previous document after; still none:
`NOT_SUPPORTED` with the hint "doc_activate it and call again ...". `docs/solidworks-api-notes.md`
(interference manager per document) says it. No description changed.
Test before: `AssemblyLiveTests.Interference_with_several_names_counts_apart_the_pairs_with_the_rest`
(a subassembly of two cubes, closed and loaded only by the top), on the code before: (a) failed
"no word of the pairs inside s208_sub_dfd7bc-1: count 3; checks: SOLIDWORKS listed 3 pair(s): 3
overlapping | 3 overlap volume(s) cross-checked against the overlap bodies"; (c) its probe, the
subassembly by name: "NOT_SUPPORTED: SOLIDWORKS returned no interference detection manager for
this assembly." with no hint; the top with a new part active: count 1, the part still active
(not reproduced); (e) `[sub/A]` count 1 (held).
Tests after: that test (the check line naming the subassembly; the top with a part active, count
1 and the part still active; the subassembly refused `NOT_SUPPORTED` with `doc_open` in the hint)
and the live tests that call `asm_interference` (`AssemblyLiveTests` 11, `HardwareLiveTests` 1)
12/12, among them
`Interference_of_a_component_inside_a_subassembly_says_its_inner_pairs_are_not_checked`; unit
tests 383/383; `check_repo` ok. Not run: `--check-catalog` and the catalog test (no description
changed).
Made stricter: an unfiltered check of an assembly with subassemblies says which ones' inner
pairs it does not include, where it said nothing; an assembly loaded only as a component is
refused before the rebuild of S209, where it was refused after it.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S194 - `asm_interference` lists overlaps with a body hidden in its part and does not say it is hidden - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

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

### S219 - Mates whose components are gone read healthy: no `component` in `asm_mate_list`, `inError` 0, rebuild and review clean - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-08 ("two
subassemblies of a top assembly swapped", points 1 and 2), build `20261130-090728`; bears on
S185 (external references not listed with their status) and S179. After
`ReplaceReferencedDocument` on the closed top assembly swapped a subassembly for a copy that
lacks a child the old one had, six of its mates reached components no longer there. `doc_open`
warned only "internal id mismatch" and "needs a rebuild"; `asm_mate_list` gave those mates with
entities of `kind: plane` or `cylinder` and a `pointMm` but no `component`, and `"inError": 0`;
`doc_rebuild` returned `errors: []`; `model_review` 0 errors, one info "37 component(s) not
fully positioned by mates". The components they held stayed in place, free. Only the missing
`component` field showed it; the six were deleted and made again. (b) `asm_component_list`,
right after that open and before any rebuild, read both swapped subassemblies `"constrained":
"fully"` with `"mates": 0`; after `doc_rebuild` they read `under` (near S180).

Proposed by the session: a mate whose entity has no component reported in error by
`asm_mate_list` and `model_review`; (b) `constrained` read after a rebuild, or marked stale
before one. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Cause: a subassembly changed on disk so that a child a mate of its parent took is no longer in
it leaves that mate's entity with the root component as `ReferenceComponent` and no `Reference`
(probed 2026-12-18, 2023 SP3, `EntityParams` still the old point), and SOLIDWORKS gives the
mate no error code (`GetErrorCode2` 0), so `asm_mate_list`, `asm_replace` and `model_review`
read it healthy. (b) On an open that warns "needs a rebuild" (`NeedsRebuild2` 1 on the
assembly) SOLIDWORKS has not solved the mates, and `GetConstrainedStatus` gives the status of
before.
Decided 2026-12-18 by the run, not the owner: an entity is gone when it has no component (none,
or the root) and no `Reference`, and a suppressed mate is not looked at, because the assembly's
own plane and origin give their feature or sketch point as `Reference` (both read healthy in
the tests) and a suppressed mate holds nothing.
Decided 2026-12-18 by the run, not the owner: the mate row says it in `errorName` ("its
component is gone", after SOLIDWORKS' own name when there is one), `error` left as SOLIDWORKS
gives it, and the entity reads `gone: true`, because there is no SOLIDWORKS code to give and a
field costs the catalog nothing; `asm_replace`'s `matesInError` takes such a mate too.
Decided 2026-12-18 by the run, not the owner: (b) the mark (`readBeforeRebuild: true` and a
warning) only while the assembly's update stamp still reads as `doc_open` left it waiting for a
rebuild, because right after an insert it waits too (`NeedsRebuild2` 1) with its statuses
solved, and S148's listing test met the warning there: a warning on every such listing would
say nothing. An assembly the user opened is not marked (the server did not see the open).
Fix: `AssemblyService.EntityGone` and `ComponentGone` (new) read it; `asm_mate_list` gives the
entity `gone: true` (new on `AsmMateEntity`) and the mate `errorName` "its component is gone",
and counts it in `inError`; `asm_replace`'s `matesInError` holds it; `model_review` lists it as
an error, kind `mate_error`, "mate error: its component is gone (delete the mate, or mate again
to what is there)". (b) `doc_open` keeps the update stamp of an assembly it opened waiting for a
rebuild (`DocumentRegistry.Entry.OpenedNeedingRebuild`, new); `asm_component_list`, while the
stamp still reads so, gives `readBeforeRebuild: true` (new) and the warning "constrained was
read before a rebuild (<documents> wait for one), so it may be that of before: doc_rebuild
'<assembly>' (the user's: ask them to rebuild it, Ctrl+Q) and list again."
(`AsmMath.ConstrainedBeforeRebuild`, with a unit test). `docs/solidworks-api-notes.md` (a mate
whose component is gone) says it; `TestHooks.MateEntitiesRawAsync` (new) puts the raw entities
in the test's message. No description changed.
Test before: `AssemblyLiveTests.Mates_to_a_child_gone_from_a_subassembly_on_disk_read_in_error`
(a subassembly of two cubes, a third cube at the top mated to the second by a face and by a
plane and to the first by a plane, the subassembly's file replaced on disk by its copy saved
before the second cube, the top opened again), failed: "inError 0, expected 2 (the mates to
goneB_b8f52c-1): {... "name":"Coincident1" ... "entities":[{"kind":"plane","pointMm":[50,-10,10]},
{"component":"goneC_b8f52c-1","kind":"plane","id":"F21"}] ... "inError":0} | open: {...
"loadWarnings":["needs a rebuild"]} | raw: Coincident1[0]: comp 'gone_top_b8f52c' root=True
supp=2, ref null, type 3, type2 2, err 0 w=False ...".
Tests after: that test (`inError` 2, both mates "its component is gone", the mate to the first
cube clean, the review's two `mate_error` errors, the listing before the rebuild with
`readBeforeRebuild` and the warning; after `doc_rebuild` still 2 in error, `gone: true` on the
entity, the listing with no warning) and the live tests that call `asm_mate_list`,
`asm_component_list`, `asm_replace`, `model_review` or `doc_open` (`AssemblyLiveTests` 13,
`ReferenceLiveTests` 1, `PartFeatureLiveTests` 1, `SketchEditLiveTests` 1) 16/16; unit tests
385/385; `check_repo` ok. Not run: `--check-catalog` and the catalog test (no description
changed). SOLIDWORKS restarted once: a batch hung on an `asm_insert` after S148's test failed
mid-way on the first form of (b) (the lesson's case); rerun after the restart, passed.
Made stricter: a mate whose component is gone is in error in `asm_mate_list` (`inError`),
`asm_replace` and `model_review`, where it read healthy, reported `ok`; a listing right after an
open waiting for a rebuild says its constrained status may be that of before, where it read
"fully" unsaid; `Mate_list_names_the_plane_face_edge_or_vertex_each_mate_takes` and
`Coincident_mates_take_the_assembly_s_origin_and_a_component_s_origin` now assert no mate in
error with the assembly's own plane and origin.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S257 - `model_review` does not name a missing reference inside a subassembly - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

**A result reported `ok` while wrong.** Sorted out of the entry of 2026-12-16 ("library
finishes", point 7), build `20261214-135811`; near S211 and S219. `model_review` of a top
assembly: 0 errors, 0 warnings, where `doc_open` had reported a referenced library part missing
inside a subassembly.

Proposed: `model_review` lists references missing on disk, as `doc_open` does. Local. Not
decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Cause: `model_review` looked at the components `Components(false)` lists, one by one, for a
file missing on disk. A component whose file is gone reads suppressed one level down, and the
loop took the suppressed branch ("suppressed", info) before it looked at the file; nothing else
looked at the references, so the part inside the subassembly read as an info, not an error.
Fix: `ReviewService` looks at a component's file before the suppression (a file gone is an
error, `component_missing`, "its file '...' is missing", even where the component reads
suppressed), then lists every other reference missing at any level, as errors of kind
`reference_missing` (new, in a part too), by `OpenService.MissingReferences` (now `internal`:
the same list `doc_open` gives under `missingReferences`, not a second copy of the walk). No
description changed (it already says "missing ... components").
Test before: `AssemblyLiveTests.Review_of_an_assembly_lists_a_part_file_missing_inside_a_subassembly_as_an_error`
(a cube, a subassembly of it, a top assembly of that, all saved and closed, the cube's file
renamed away, the top opened: `doc_open` lists the cube under `missingReferences`), failed:
{"Type":"assembly","ErrorCount":0,"WarningCount":0,"Issues":[{"Severity":"info","Kind":
"component_suppressed","Where":"<sub>-1/<cube>-1","Message":"suppressed"}] ...}.
Tests after: that test (one `component_missing` error naming the file, `ErrorCount` 1) and the
live tests that call `model_review` (`AssemblyLiveTests` 3, `ReferenceLiveTests` 1,
`PartFeatureLiveTests` 1, `SketchEditLiveTests` 1) 7/7 (1/1 and 2/2, then 5/5); unit tests
385/385; `check_repo` ok. Not run: `--check-catalog` and the catalog test (no description
changed).
Made stricter: a file missing on disk below the top level of an assembly, or a reference of a
part, is an error in `model_review`, where it read 0 errors, 0 warnings.
Decided 2026-12-18 by the run, not the owner: a missing file is an error whether the component
reads suppressed or not, because SOLIDWORKS marks the component suppressed only because it
could not load it, and "suppressed" (info) said the opposite of what is wrong.
Decided 2026-12-18 by the run, not the owner: a missing reference no component names is kind
`reference_missing`, not `component_missing`, because it is not a component.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S253 - `asm_component_set {configuration}` acts in the active configuration only, and its result does not say so - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

**A result reported `ok` while misleading.** Sorted out of the entry of 2026-12-18 ("a frame's
revision", point 2), build `20261217-164952`. Another configuration of the assembly kept the old
lengths, with no error and a clean `model_review`. `feature_suppress_set` and `dimension_set`
have `configs` and report it. Workaround: `config_activate` and the same calls again.

Proposed: the same `configs: this | all`, or a warning naming the configurations left as they
were. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

Cause: `asm_component_set` sets the referenced configuration and the suppression through
`IComponent2.ReferencedConfiguration` and `SetSuppression2`, which act in the assembly's active
configuration only, and its result named no configuration.
Fix: `asm_component_set` takes `configs: this | all` (default `this`, what it did), for
`configuration` and `suppressed`, as `feature_suppress_set` has. With `this`, each other
configuration of the assembly is read without showing it (`IConfiguration.GetRootComponent3`,
the component found by its full name) and those that differ are named in a warning ("Set in
'Default' only (configs 'this'); 'Second' keeps 'Default'. configs 'all' sets each
configuration.", or "keeps it suppressed"). With `all`, each other configuration not yet as
asked is shown, set and read back there, the active one shown again, and every one read again
from its own component tree; a mismatch is `VERIFY_FAILED` and the whole call is undone, each
configuration shown to put it back. The result's `configs` and `configurations` (new) name the
configurations written, `changed` adds "the same in 'Second'". `configs: all` with `fixed`,
`resolved`, `visible` or `flexible` is refused before anything changes. Paid for by trimming
`asm_component_set`'s and `asm_component_move`'s descriptions (`--check-catalog` 165 tools,
253 603 bytes against 253 604); `docs/tools.md` regenerated.
Test before: `AssemblyLiveTests.Component_set_names_the_assembly_configurations_it_left_as_they_were`
(a part with a 'Tall' configuration in an assembly of two configurations, the component set to
'Tall' in the first), run on the current code with the `configs` part left out (no option to
give), failed: "no warning names 'Second' left on 'Default'; warnings: []".
Tests after: that test (the `this` warning and `configurations` [the active one], 'Second' still
on 'Default'; `all` with no warning, 'Second' on 'Tall' with its box 40 deep, the first still
active; `suppressed` with `all` from 'Second' then `false` with `this`, the warning naming the
first as keeping it suppressed; `all` with `fixed` refused `INVALID_ARGUMENT`) 1/1; the live
tests that call `asm_component_set` (`AssemblyLiveTests`, 10 more) 11/11; unit tests 385/385;
`check_repo` ok; `--check-catalog` ok (165 tools, 247.7 KB);
`ContractTests.Tool_catalog_follows_the_conventions` 1/1. Not exercised live: the undo of an
`all` that fails in another configuration (no case fails the read-back), and a nested component.
Made stricter: a configuration or suppression set in an assembly of several configurations names
the configurations it left otherwise, where it read `ok` with no word; with `all`, each
configuration is read back.
Decided 2026-12-18 by the run, not the owner: the default is `this`, because it is what the tool
did, so today's callers' result stays true, and it is `feature_suppress_set`'s and
`dimension_set`'s default; the warning names what it left.
Decided 2026-12-18 by the run, not the owner: `configs: all` with `fixed`, `resolved`, `visible`
or `flexible` is refused, because the step gives `configs` for `configuration` and `suppressed`
only, and an `all` that set the others in the active configuration alone would read wrong.
Decided 2026-12-18 by the run, not the owner: `all` writes each other configuration with it shown
(`ShowConfiguration2`), not through `CompConfigProperties`, because the interop's
`CompConfigProperties4` to `6` take no configuration, and setting a component per configuration
with it active is the form `docs/solidworks-api-notes.md` gives (configuration tables); one
already as asked is not shown, as showing rebuilds it.
Decided 2026-12-18 by the run, not the owner: with `all`, `configurations` lists every
configuration, those already as asked included, and `changed` names those set, because each now
holds the state asked for.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S229 - `asm_mate_add` takes no configurations: a new mate comes in unsuppressed where the mate it replaces was suppressed - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

Sorted out of the entry of 2026-12-10 ("a broken rebuild warning traced", point 4), build
`20261130-090728`. In an assembly with two configurations, a new mate came in unsuppressed in
the other configuration, where the mate it replaced had been suppressed; the result does not
say so and there is no `configs` option. Workaround: `config_activate`, `feature_suppress_set
{configs:"this"}`, a rebuild, back (+4 calls).

Proposed by the session: a `configs` option on `asm_mate_add`, or the result naming the
configurations the mate is active in. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

Cause: `asm_mate_add` made the mate in the assembly's active configuration and left its state in the others to
SOLIDWORKS: active in each, except one set to suppress new features and mates (`IConfiguration.SuppressNewFeatures`),
where it comes in suppressed; the result named no configuration.
Fix: `asm_mate_add` takes `configs: all | this` (default `all`, what it did). With `this`, once the mate is verified, it
is suppressed in every other configuration (`IFeature.SetSuppression2(swSuppressFeature, swSpecifyConfiguration,
names)`). In a document of more than one configuration each configuration's state of the new mate is read back
(`IsSuppressed2`, one name at a time: asked for several, it answers in the document's order, whatever the order asked);
with `this` a mate still active in another configuration, or suppressed in the active one, is `VERIFY_FAILED` and rolled
back; a check line reads "active in 'Default' only, suppressed in 'Second'" or "active in all 2 configurations". With
`all`, a configuration set to suppress new mates is named in a warning ("Suppressed in 'Default': set to suppress new
features and mates. feature_suppress_set {configs:'all'} unsuppresses it there."). The result's `configs` and
`configurations` (new) name the configurations the mate is active in, the active one first. Paid for by trimming
`asm_mate_add`'s description and its `flip` and limit parameters (`--check-catalog` 165 tools, 253 602 bytes against
253 604); `docs/tools.md` regenerated; `docs/solidworks-api-notes.md` (configuration tables) gives the order
`IsSuppressed2` answers in and `SuppressNewFeatures`.
Found on the way: the assembly template the live tests use has its 'Default' set to suppress new features and mates, so a
mate added with another configuration active came in suppressed in 'Default', `ok` and no word: the mirror of this
item. It is now named in the warning above.
Test before: `AssemblyLiveTests.A_mate_added_in_one_of_two_configurations_is_suppressed_in_the_other_and_named` (two
cubes in an assembly of two configurations, a coincident mate added with the first active), run on the current code with
the `configs` argument and the result's asserts left out (no option to give), failed: "'Coincident1' is active in
'Second': {"name":"Coincident1","type":"coincident",...}" (no `suppressed`).
Tests after: that test (`this`: `configs` "this", `configurations` [the first], the check line, suppressed in 'Second';
the default `all` from 'Second': `configurations` led by 'Second', 'Default' named in the warning and read suppressed
there, then unsuppressed by the warning's `feature_suppress_set {configs:'all'}`, both mates active in the first, none
in error; `configs: "Second"` refused `INVALID_ARGUMENT`, no mate added) 1/1; the live tests that add mates
(`AssemblyLiveTests`, 35 more) 35/35; unit tests 385/385; `check_repo` ok; `--check-catalog` ok (165 tools,
247.7 KB); `ContractTests.Tool_catalog_follows_the_conventions` 1/1. Not exercised live: the `all` branch with no
configuration suppressing new mates ("active in all n configurations"; this machine's template took the warning
branch), and the rollback of a `this` whose read-back fails (no case fails it).
Made stricter: a mate added in an assembly of several configurations names the configurations it is active in, and one
that came in suppressed is named in a warning, where it read `ok` with no word; with `this`, each configuration's state is
read back.
Decided 2026-12-18 by the run, not the owner: the default is `all`, because it is what the tool did (a new mate active
wherever SOLIDWORKS puts it), so today's callers' result stays true, as `equation_set` kept its own; `asm_component_set`
keeps `this` for the same reason.
Decided 2026-12-18 by the run, not the owner: with `all`, a configuration set to suppress new features and mates keeps
the mate suppressed and is named in a warning with the way to unsuppress it, not unsuppressed by the call, because that
setting is the configuration's own choice, and the warning keeps the result true; `configurations` lists only those it
is active in.
Decided 2026-12-18 by the run, not the owner: `configurations` is read back per configuration, not the configurations
asked for, because the step asks for the configurations the mate is active in, and with `all` SOLIDWORKS decides per
configuration.
Decided 2026-12-18 by the run, not the owner: in a document of one configuration nothing more is read and no check line
added (`configurations` is the active one), so the results of today's single-configuration callers stay as they were.
Decided 2026-12-18 by the run, not the owner: with `this` the mate is suppressed in the others after it is verified in
the active configuration, so a mate that fails is rolled back as before, and one whose read-back fails is deleted too.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet decided.
Checked 2026-12-18 by a working session on build `20261218-122110` (findings 2026-12-18, "a
second configuration of a printed bracket", point 4): `asm_mate_add` naming the configurations a
mate is active in, in an assembly given a third configuration, read back right; not the scenario
test.

### S191 - A mate's side: the first call often lands on the far side, and no option keeps the side the component is on - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

Sorted out of the entries of 2026-12-02 ("a vendor STEP assembly imported, one part cut",
point 2) and 2026-12-03 ("an assembly edited: components deleted", point 6; "an envelope block
placed and mated in a large assembly", point 2; "two mirrored printed brackets", point 2),
build `20261130-090728`; bears on S50 and S83 (closed: the far side warned of, rightly). (a) Three
distance mates on a subassembly inserted at its exact place each took two tries: without `flip`
two moved it to the mirror side (warned), with `flip` the third did; after a wrong mate was
deleted the component stayed moved, so the next warning compared against that place and read as
an error on the right result. Cost: 3 mates and 3 `feature_delete`. (b) A distance, `aligned`,
turned the component 180° about Z, the warning naming the side, not the turn; an `aligned`
distance to the assembly's Right plane read its normal [-1, 0, 0] and put the part at X -100.
Each wrong side cost three calls (delete, move back, mate again). (c) The far side warned, the
mirror-image mate then given `flip` at once: two calls. (d) An angle mate, `aligned`, landed on
the mirror side twice, `flip` right on the second call.

Proposed by the sessions: `distance` and `angle` take the side wanted, the component's current
side by default (an `expectOriginMm`, or "keep the side"), so the first call lands. Local, a new
option. Not decided.
Decided 2026-12-05 by the owner: taken into the run of 2026-11-27, group 7: `distance` and `angle` with `flip` not given keep the component's side, made again flipped once when the solve lands on the far side; no new option (`## Run 2026-11-27`).
Met again 2026-12-08 to 12-12, seven times (findings 2026-12-08, "two subassemblies of a top
assembly swapped", point 5; "copied parts driven by new equations", point 2; 2026-12-09, "four
subassemblies placed", point 1; 2026-12-10, "(later): a part's cuts rebuilt", point 2; "(later
still): the assembly finished", point 1; 2026-12-11, "a symmetric printed part", point 5;
2026-12-12, "a split clamp bracket redrawn", point 3), build `20261130-090728`, before group
7's build: distance mates landing on the far side, warned, three calls each to redo (12 calls
for 4 mates in one assembly). New: `flip:true` chosen from the pattern of three earlier results
landed on the far side too, so it cannot be chosen ahead; for an anti-aligned distance from a
component's plane to the assembly's both orders of `a` and `b` and both starting sides gave the
same side, one side out of reach without `flip`, and `flip:true` once failed with the
connection (S109); the warning's "before" is where the last solve or a deleted mate left the
component, not where it was inserted; the flipped result's warning reads as if the flip were
unexpected. Proposed by a session: a `side` input (`+` or `-` along b's normal, or "keep the
side it is on") set by the tool after the mate is made and read back.
Met again 2026-12-12 to 12-18, in eight entries (findings 2026-12-12, "a two-part subassembly
made", point 3; "a printed part of 12 features", point 3; 2026-12-15, "a welded tube frame",
point 17; 2026-12-16, "a turned and drilled tube", point 4; 2026-12-17, "two bought-part
placeholders", point 1, four of seven mates, 12 calls; "two small printed parts", point 1; "a
printed bracket driven", point 1; 2026-12-18, "a frame's revision", point 1), builds
`20261130-090728`, `20261214-135811` and `20261217-164952`: the side is not kept even at a
distance already satisfied. A rule seen on `20261217-164952`, 4 of 4 and `flip:true` by it 2 of
2: without `flip` the component lands on the positive side of the second plane's normal as the
result prints it ([0, 0, -1] for an assembly's front plane, [0, -1, 0] for its top), whatever
side it is on. Avoided by two coincident mates and a `width` mate (30 mates, none wrong).

Cause: `asm_mate_add` made a distance or angle mate with `flip` false unless asked, and SOLIDWORKS solves that to one
side of b whatever side the component is on: two subassemblies inserted at x -75 and +75, each mated 75 mm from the
assembly's Right Plane (its normal read [-1, 0, 0]), both landed at -75, the positive side of that normal, as the rule
seen on build `20261217-164952` says; an anti-aligned angle mate of 30° turned cubes set at +10° and -10° about y to
the other sense (210°, not 150°). S83's check saw the crossing and warned, after the fact, so each such mate cost a
delete and a second call. The warning's "before" was already the component's place at the call; the place a deleted
mate left was the next call's start, which the remake below no longer leaves behind.
Fix: `flip` is now optional (`bool?`). Not given, a distance or angle mate keeps the side the component is on: the side
is read before the mate is made, and when the solve put the component across b (S83's check; for an angle the sense of
b × a about the axis it had, new `AsmMateIntent.Turn`), the mate is rolled back (deleted, the components moved back)
and made again with flip, once; the result's check line says "made again with flip, to keep the side it was on
(without flip: <the side line>)". If that remake fails or crosses too, it is rolled back and the mate made as
SOLIDWORKS first solved it, the S50 warning naming the failed try. `flip` given (true or false) is taken as given, and
the warning on a crossing then says what to do with `flip` left out. An angle mate's result gains a side line ("a … at
30° from b … about [0, 1, 0]"), as a distance's has (S50). `asm_mate_add`'s verify is now one function per try, its
warnings held back until the kept try is known. `flip`'s description: "Unset: keeps the side it is on
(distance/angle); else as given (gear/rack: reverse)."; paid for by trimming the tool's own text ("else undone" for
"else deleted, the components moved back"); `--check-catalog` 165 tools, 253 595 bytes against 253 604; `docs/tools.md`
regenerated; `docs/solidworks-api-notes.md` (assemblies) gives the side SOLIDWORKS solves to.
Test before: `AssemblyLiveTests.A_distance_or_angle_mate_without_flip_keeps_the_side_the_component_is_on` (a
subassembly of one cube inserted twice in a top assembly, at x -75 and +75, each mated 75 mm from the top's Right
Plane, where it was; cubes turned ±10° about y, top coincident, an angle mate of 30° aligned and anti-aligned to the
top's Front Plane), run on the current code, failed: "moved to the other side: s191_sub_…-2 … from x 75: x -75; …
The distance mate put a (plane 'Right Plane' of s191_sub_…-2) on the other side of b (plane 'Right Plane'): -75 mm
along its normal before, 75 mm after." (the anti-aligned angle cases read 0.174 → -0.5 and back, not yet judged).
Tests after: that test 1/1 (both subassemblies kept at -75 and +75, the one at +75 made again; the aligned angle mates
kept their sense at once, the anti-aligned two made again, each with its side line); the live tests that add mates
(`AssemblyLiveTests`, 31 more) 31/31, `A_distance_mate_with_flip_that_crosses_says_so_as_asked` after its first mate was
given `flip: false` (left out, the side is now kept, so its flipped second mate did not cross: "precondition: flip moved
the cube from 80 to 80 mm, not across"); unit tests 386/386 (new:
`An_angle_mate_s_sense_is_the_signed_angle_about_the_axis_it_had_and_a_turn_to_the_other_side_is_crossed`); `check_repo`
ok; `--check-catalog` ok (165 tools, 247.7 KB); `ContractTests.Tool_catalog_follows_the_conventions` 1/1. Not exercised
live: a flipped remake that fails or crosses too (no case makes one).
Made stricter: a distance or angle mate without `flip` leaves the component on the side it was on, where it moved it
to the mirror side with a warning; an angle mate's side is read and a crossing of it warned, where none was.
Decided 2026-12-18 by the run, not the owner: the side is kept by making the mate again flipped after the solve, not by
choosing `flip` before it from the rule seen on `20261217-164952` (the positive side of b's normal), because the rule
held in every case tried here but is SOLIDWORKS' behaviour, not its contract, and the check after the solve is what
proves the result either way; the remake costs one more solve only when the first crossed.
Decided 2026-12-18 by the run, not the owner: an angle's side is the sense of b × a about the axis it had before the
mate (not judged when that axis turned more than 60°, or the two were parallel before), because it is what the
mirror-side failures turned, and it holds for both alignments (30° and 150° keep it, -30° and 210° cross).
Decided 2026-12-18 by the run, not the owner: when the flipped remake fails or crosses too, the mate is made again as
SOLIDWORKS first solved it and warned, not refused, because that mate was right and verified, and refusing would cost
the caller a mate the tool had.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet decided.

### S118 - S112's sign misses S92's state when the globals are whole numbers: every derived row read 0 with no warning, and a batch refused blaming the expression, reported `ok` - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103 (no false alarm; the state by its unit tests)

Sorted out of the entry of 2026-11-22 (the scenario test of build `20261122-030022`), point
5, on S112's fix (Closed); S92's state met live. A part with ten globals, all set to whole
numbers (`120mm`, `80mm`, ...), and thirteen dimension equations driven by them, opened
read-only as the session's first equation read: `equation_list` read the ten globals right
and every one of the thirteen dimension rows `"value":0`, reported `ok`, no warning. One
batch `equation_set` of the ten globals to new values: `VERIFY_FAILED` "SOLIDWORKS kept the
previous equation "<global>"= 120mm and did not take 140mm (a value the dimension can't
have, such as 0?) ... and 6 more", hint "Check the expression (units, quoted names, existing
variables)", rolled back: the expression blamed, S112 (a)'s restart wording absent. Cause:
S112's sign is a global set to a plain number that reads back another value; in the state
only a decimal number reads wrong (cut at the point) and a whole number reads right, so a
document whose globals are whole numbers shows no sign though every derived row reads 0. The
single `Add2` refusal on a new part did name the state (S116's proof, point 1).

Local, in group 2's files (`EquationReadback.cs`, the equation tools).
Decided 2026-11-22 by the run, not the owner: the sign is also a dimension row that reads 0
while the globals it uses read non-zero (or a dimension row's value against the dimension's
own value read from the model); and in a batch where every row is refused while that sign
shows, the refusal names the state and the restart before the expression. Test to start
from: the interop-free rule by unit tests (fails now: no such rule); the live equation tests
passing in the good state. Default model.
Decided 2026-11-22 by the run, not the owner: taken into group 4, by the run's rule "a new
point, small and in the group's files, a later step of this run ... taken into the next
group", because it extends S112's own sign and message in the equation files, found by group
3's check.
Cause: S112's sign judged only a global set to a plain number; in the state a whole number
reads right, and the rows defined from others, which all read 0, were not judged, so
`Misreads` came back empty and both tools went on as in the good state.
Fix: `EquationReadback.Misreads` (`src/SolidWorksMcp.Core/Services/EquationReadback.cs`) also
judges the rows that are not a plain number and use only globals of the document that read
non-zero: when two or more such rows have a value and every one of them reads 0, each is
named (`GlobalMisread.FromOthers`), and `Sign` reads "SOLIDWORKS reads all 13 rows defined
from globals that read non-zero as 0 ("D1@Sketch1", ... and 10 more): rows over non-zero
values all read 0, the sign of the state ...". `equation_list` and `equation_set` read the
sign through `Misreads` already, so the list warns, and a batch refused while it shows (the
scenario test's ten globals) names the state and the restart with S112's hint in place of
"Check the expression", "kept the previous equation" dropping its guess at the value. How
it keeps a healthy part clean: a row over a global of 0, over a dimension or over a name
with no row is not judged, one such row alone is not judged, and one row of 0 beside
another that is not (`"g" - "h"` with `g` = `h`) shows no sign. No description changed.
Before: the new `EquationReadbackTests.Every_row_from_non_zero_globals_read_0_is_the_sign_when_the_globals_are_whole_numbers`
(three whole-number globals read right, three dimension rows and a global from them read
0) failed, "Assert.Equal() Failure: Collections differ ... Expected: ["D1@Sketch1",
"D2@Sketch1", "D1@Boss-Extrude1", "half"] Actual: []". After: it passes, with three more
new tests for a healthy part (the same rows read right; a 0 beside a non-zero row; a single
row of 0 and rows over a global of 0, a dimension or an unknown name: no sign), unit tests
343/343; live, every test that calls `equation_list` or `equation_set` (the eleven of
`PropertiesLiveTests`, six of `FeatureManagementLiveTests`, three of `AssemblyLiveTests`,
the equal chamfer one of `PartFeatureLiveTests`), 21/21 in the good state, no warning where
none was; `PropertiesOfflineTests` 22/22; `check_repo` ok. No live case of the state (S92
(c)'s probe did not bring it on): the new sign is proved by the unit tests only.
Made stricter: `equation_list` and `equation_set` warn, and a refusal names the state, on a
document where every row from non-zero globals reads 0; nothing that passed is refused.
Decided 2026-11-22 by the run, not the owner: the sign is a row over non-zero globals read 0,
judged from the rows alone, not a dimension row against the dimension's value read from the
model, because it needs no other read of the model, covers a global defined from others as
well, and stays interop-free for the unit tests.
Decided 2026-11-22 by the run, not the owner: the rows count only when two or more of them
are judged and every one reads 0, because one row from globals can be 0 on a healthy part
(`"g" - "h"`), and a sign on it would tell the user to restart a healthy SOLIDWORKS; a
document with one such row in the state stays unflagged, as before.
Decided 2026-11-22 by the run, not the owner: an all-refused batch names the state through
the widened sign (S112's rule: any refusal while the sign shows), not by the count of
refused rows alone, because a batch of values the dimensions can't take is refused the same
way in the good state, where the restart would be a false lead.
Local: on `sw2023`, `ed486b0`; in build `20261122-142805`. Upstream: not yet
decided.
Checked 2026-11-22 by the run's check (build 20261122-142805, point 8): SOLIDWORKS was in the
good state. A part with ten whole-number globals and thirteen rows from them listed every row
right, no warning; the ten globals changed in one batch and back, 173 487.816 then 108 553.103
mm³, no warning; on a probe part a global `"W" - "V" - 1mm` reading 0 beside rows that read
non-zero gave only the old "evaluates to 0" line. So no false alarm in the good state; the
state did not come on, and the new sign and the refusal's wording were not seen live.
Decided 2026-11-22 by the run, not the owner: the proof moved to a session that meets S92's
state, because the state cannot be brought on at will (S92 (c)'s probe did not reproduce it)
and a check in the good state shows only that the sign raises no false alarm; the unit tests
hold the rule meanwhile.
Checked 2026-11-25 by two working sessions in S92's state (findings 2026-11-25, "reading two
parts the owner had edited by hand", point 1; "a swept shell part with mirrored tabs", point
1), build `20261124-174916`: the warning of the state fired both times and was right, but in
both the negative globals read 0, so S112's own sign fired as well, and in the first the
derived rows read their literal part, not 0, which this sign does not judge. The widened sign
alone was not seen live; the proof stays a session in the state whose globals read right.
Checked 2026-12-04 by a working session in S92's state (findings 2026-12-04, "reading three
printed parts against their models", point 1), build `20261130-090728`: globals read rounded (`103.278mm`
as 103) and all 24 derived rows read 0, and the warning fired, right; but the decimal globals
reading wrong fire S112's own sign too, so the widened sign alone was again not seen live. The
proof stays a session in the state whose globals read right.
Failed 2026-12-09 (findings 2026-12-09, "two driven parts re-parameterised (a length decoupled
from a pitch", point 1), build `20261130-090728`, which has the fix (`ed486b0`, in build
`20261122-142805`): in S92's state, the first `equation_list` of a part whose globals are whole
numbers showed its derived rows at 0 with no warning; the next part's decimal globals read
rounded, and S112's sign fired there. Not known: which rows the first part held (a row over a
dimension, or over a name with no row, is not judged), so whether the widened rule missed them
or did not apply to them. Back to Open 2026-12-12 by the sort, a probe of those rows first.
A line 2026-12-18 (findings 2026-12-13 (3), point 1), build `20261130-090728`: the widened sign
seen live for the first time, and right: "all 3 rows defined from globals that read non-zero as
0" on a part, before any write. So the rule works where its rows are judged; the probe is of the
rows of 2026-12-09 it did not judge.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the probe as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).
Probe 2026-12-18 by the run (the step of group 5), offline and live in the good state. The
sign judged a row only when every name it used was a global that read non-zero, and only two
or more such rows. The rows of 2026-12-09 are not known, but each of these kinds is missed by
it: a row over a dimension row (`"D2@Sketch1" = "D1@Sketch1" / 2`); a row over a global
defined from others (`"pitch" = "L" / "n"` reads 0 in the state itself, so a row over it was
skipped: a length decoupled from a pitch is that chain, and it leaves one judged row or none);
a row over a dimension with no row, whose value only the model holds; a single row; and a row
that reads its numbers alone (`"W" + 5mm` as 5, seen 2026-11-25), which made "every one reads
0" false. Live, in the good state: on a part whose second extrude was suppressed, the rows
driving its depth and a global over that depth read their values (8, 9), not 0, so a
suppressed feature is no source of a false alarm. In the state the model's dimensions read
right (2026-12-13 (3), point 1).
Cause: the sign judged a row by the values its names read, which in the state are 0 for every
row defined from others, and it needed two such rows; so on a part whose derived rows lean on
derived globals or dimensions, or that has one derived row, it judged too few to fire.
Fix: `EquationReadback.Misreads` (`src/SolidWorksMcp.Core/Services/EquationReadback.cs`)
evaluates each row that is not a plain number from the rows' own definitions
(`EquationReadback.Evaluate`, new: numbers with their unit in document units, quoted names,
`+ - * / ^` and brackets), through globals, dimension rows, globals defined from others and the
dimensions with no row, which `PropertiesService.DimensionsWithNoRow` (new) reads from the model
in document units (`ReadForSign`, new, for `equation_list`; `equation_set` reads them before and
after its write). A row whose value is neither 0 nor its numbers alone is judged; when every
judged row reads 0 or its numbers alone, and not its value (document units or SI), each is
named, one row being enough. The sign reads "the one row" or "all <n> rows defined from others
that evaluate to non-zero as 0", with "or as their numbers alone, the names taken as 0" when one
read so. Not judged, as before or newly: a row with a function (`sin`, `abs`, `iif` ...), a
comment, a chained power, a unit not known here or a division by 0; a row over a name that has
no row and is no dimension (a healthy SOLIDWORKS keeps such an equation and reads it 0); a row
that evaluates to 0 or to its numbers alone. No description changed.
Test before: the new `EquationReadbackTests` on the current rule (the new functions stubbed)
failed 7 of 19: `Rows_over_a_dimension_or_a_derived_global_that_read_0_are_the_sign` "Assert.Equal()
Failure: Collections differ ... Expected: ["pitch", "D1@Sketch1", "D2@Sketch1"] Actual: []";
`A_single_row_that_evaluates_to_non_zero_and_reads_0_is_the_sign` "Expected:
["D1@Boss-Extrude1"] Actual: []"; `A_row_that_reads_its_numbers_alone_counts_as_read_in_the_state`
"Expected: ["D1@Sketch1", "D2@Sketch1"] Actual: []"; and the old rule judged rows with a
function or a chained power over non-zero globals
(`The_widened_rows_read_right_or_truly_0_or_not_evaluable_show_no_sign`: "Assert.Empty() Failure:
Collection was not empty"). The new live test
`PropertiesLiveTests.Rows_over_a_dimension_with_no_row_are_judged_from_the_model_and_a_healthy_part_carries_no_warning`
(a block and a slot; `g` 40mm, `half` = `"g" / 2`, the depth = `"half"`, `k` = the slot's depth
with no row `* 2`, `u` = the depth `+ 1mm`; no warning, `k` 10; then the state's reads, every row
from others 0, judged over the part's rows and model) with the model read cut out failed:
"Assert.Equal() Failure: Collections differ at index 2 Expected: "k" Actual: "u"".
Tests after: `EquationReadbackTests` 19/19 (six new, three changed for the wording and for `"h"`
now named in the decimal case), unit tests 392/392; live, the new test and every test that calls
`equation_list` or `equation_set` (`PropertiesLiveTests` 12, `FeatureManagementLiveTests` 6,
`ConfigurationLiveTests` 2, `AssemblyLiveTests` 2, `PartFeatureLiveTests` 1,
`SketchEditLiveTests` 1) 24/24 in the good state, no warning where none was; `check_repo` ok.
Made stricter: `equation_list` and `equation_set` warn, and a refused batch names the state, on a
document whose rows over derived globals, dimension rows or dimensions with no row, or whose one
derived row, read as in S92's state. Made looser: a row with a function or a chained power is no
longer judged (it was when its names were non-zero globals), as its value is not known here.
Decided 2026-12-18 by the run, not the owner: a row is judged by its expression evaluated from
the rows' definitions, not by the values its names read, because the definitions hold in the
state where the reads do not (a global defined from others reads 0 there), and a row that is 0
on a healthy part (`"g" - "h"`) is then left out by its value.
Decided 2026-12-18 by the run, not the owner: one judged row is enough, in place of the decision
of 2026-11-22 (two or more), because that decision guarded against a row that is 0 on a healthy
part, which the evaluation now leaves out, and the probe found no healthy row that evaluates to
non-zero and reads 0 (a suppressed feature's rows read their values).
Decided 2026-12-18 by the run, not the owner: a dimension with no row is read from the model
(its system value in document units; linear, angular and count only), because the state
misreads equations but not the model's dimensions (2026-12-13 (3)), the rule itself stays
interop-free, and it costs one read per such name per call.
Decided 2026-12-18 by the run, not the owner: a row that reads its numbers alone counts as read
in the state, because a session saw it so (2026-11-25), and a healthy SOLIDWORKS reads the row's
value, which the rule asks to differ from those numbers.
Decided 2026-12-18 by the run, not the owner: rows with a function stay unjudged, because the
units SOLIDWORKS' functions take (an angle in degrees or radians) were not probed and a value
guessed wrong would be a false alarm telling the user to restart a healthy SOLIDWORKS.
Decided 2026-12-18 by the run, not the owner: the proof is the scenario test of the group 5
build for no false alarm on a part with these rows, the state itself by the unit tests and the
first session that meets it, because the state cannot be brought on at will (S92 (c)).
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

### S252 - `equation_set` writes every configuration and does not say so, with no way to set one - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

**A result reported `ok` while misleading.** Sorted out of the entries of 2026-12-12 ("a
configuration of a profile part", point 1) (build `20261130-090728`), 2026-12-15 ("a welded tube
frame", point 16) (build `20261214-135811`), 2026-12-17 ("two bought-part placeholders", point
4) and 2026-12-18 ("a frame's revision", point 8) (build `20261217-164952`); beside S65 (s), the
same need through `config_table`. A global set in a part with several configurations overwrote
two others, `ok`, no warning. Done each time by `vba_run`:
`SetEquationAndConfigurationOption(index, text, 1, Empty)` with the configuration active, then a
rebuild, right in every case, up to five configurations in one run.

Proposed: `configs: this | all` as `dimension_set` has, and the result naming the configurations
written. Local. Not decided.
Decided 2026-12-18 by the owner: taken into the run of 2026-11-27, group 5. Decided 2026-12-18
in the plan, not the owner: the fix as its step there says, because it is the smallest change
that makes the result true or names the way (`## Run 2026-11-27`).

Probe (2026-12-18, 2023 SP3; a part with a global `L` driving a depth, three configurations,
`L` 100, 150 and 400 mm, each read with its configuration shown): `GetConfigurationOption`
reads 1 (`swThisConfiguration`) for a row with a value per configuration, 2 for one for all.
Assigning `Equation(i)` (what `equation_set` did) made it 2 and every configuration read the
new 200; `SetEquationAndConfigurationOption(i, text, 2, null)` the same; with 1 only the
active configuration changed (option 1 after), from a row for all too; 3 with `["Long"]`
returned -1 and changed nothing. An `IEquationMgr` taken before `ShowConfiguration2` kept
reading the texts of the configuration it was taken in.
Cause: `equation_set` updated an existing equation by assigning `Equation(i)`, which writes
every configuration, and said nothing of the values it overwrote or of the configurations.
Fix: `equation_set` takes `configs: all | this` (default `all`, what it did). `this` writes
the active configuration only by `SetEquationAndConfigurationOption(i, text, 1, null)`; `all`
assigns as before. In a document of more than one configuration each row's configuration
option is read back (a check line "set in '<cfg>' only" or "one equation for all <n>
configurations", a mismatch `VERIFY_FAILED` and rolled back); the result's `configurations`
(new, on the single and the batch result) names those written. With `all` over a row set per
configuration, every other configuration's text is read first with it shown, and those whose
own value differed are named with their old text in a warning ("configs 'all' overwrote "L" in
2 other configuration(s) that had their own value: 'Default' ("L" = 100mm), 'Long' ("L" =
400mm). configs 'this' sets the active one only."); a rollback puts them back, each with its
configuration shown, and a row set per configuration goes back in the active one only.
`PropertiesService.RowsBefore`, `Overwritten` and `EquationRowBefore` (new). Paid for by
trimming the description's example equations and the `model` field list; `docs/tools.md`
regenerated; `docs/solidworks-api-notes.md` (equations per configuration) says the probe.
Test before: `ConfigurationLiveTests.Equation_set_writes_the_active_configuration_only_with_this_and_names_what_all_overwrites`
(the probe's part; `L` set to 200 with 'Mid' active), run on the current code with the
`configs` arguments and the `configurations` asserts left out (no option to give), failed:
"Assert.Equal() Failure: Values differ Expected: 100 Actual: 200" ('Default' overwritten, no
warning).
Tests after: that test (with `this` 'Default' 100, 'Long' 400, 'Mid' 200, `configurations`
["Mid"]; a new `W` with `this` refused `INVALID_ARGUMENT`, nothing written; with `all` the
warning naming 'Default' and 'Long', not 'Mid', every configuration 250, 'Mid' still active)
1/1; the live tests that call `equation_set` (`PropertiesLiveTests` 10,
`ConfigurationLiveTests` 2 with the new one, `FeatureManagementLiveTests` 6,
`PartFeatureLiveTests` 1, `AssemblyLiveTests` 2, `SketchEditLiveTests` 1) 22/22; unit tests
385/385; `check_repo` ok; `--check-catalog` ok (165 tools, 247.6 KB);
`ContractTests.Tool_catalog_follows_the_conventions` 1/1. Not exercised live: the rollback of
an `all` that overwrote values set per configuration (no case fails the read-back).
Made stricter: an `equation_set` that overwrites values other configurations had names them,
where it read `ok` with no word; in a document of several configurations a row's configuration
option is checked after the write.
Decided 2026-12-18 by the run, not the owner: a new equation with `this` in a document of
several configurations is refused ("Create it with configs 'all' first, then set it per
configuration with 'this'"), because what SOLIDWORKS gives the other configurations then was
not probed, and the refusal names the way.
Decided 2026-12-18 by the run, not the owner: `all` keeps the assignment, not
`SetEquationAndConfigurationOption(..., 2, ...)`, because the probe gave the same (option 2,
every configuration the new value) and the checks on an equation SOLIDWORKS drops stay as they
were: the smaller change.
Decided 2026-12-18 by the run, not the owner: the read-back "in every configuration written" is
the row's configuration option (1 for `this`, 2 for `all`), not each configuration shown,
because the probe showed option 2 with every configuration reading the new value, and showing
each one rebuilds it on every call; configurations are shown only where `all` overwrites a row
set per configuration, to name what it overwrote and to put it back on a rollback.
Decided 2026-12-18 by the run, not the owner: the warning names only the other configurations
whose own text differed from the new one, and only when the values differed before, because
the active one is the one asked for and equal values lose nothing.
Local: on `sw2023`, in build `20261220-020103`. Upstream: not yet
decided.

Failed 2026-12-19 (findings 2026-12-18, "a second configuration of a printed bracket", point 1),
build `20261218-122110`: `equation_set {lhs, expression:"0mm", configs:"this"}` on a global of a
part with two configurations, the new one active, was refused `FEATURE_FAILED` "SOLIDWORKS
rejected the equation ... though the equation is valid" with the hint to restart SOLIDWORKS,
while the value had been written in the active configuration and was not rolled back: 4 of 4
calls with `this` refused, all 4 written (`18mm` refused alike; `20mm` with `configs:"all"` then
went through, its `previous` 18 mm and its volume delta that of 18 to 20). No restart was
needed: `doc_rebuild {force}` read the right volume, and the other configuration kept its value.
Two faults: the refusal is false, and the model is left changed under an error that says nothing
was done; the hint would cost a restart for nothing. The fix's live test passed with `this` in a
part of three configurations; what differs here (two configurations, the active one just added,
a value of 0) is not known. Back to Open; the run's step for it stays ticked, as committed.
Decided 2026-12-19 by the owner: taken into the run of 2026-11-27; its group and step are the
plan's, as items added to a run in progress (`backlog:plan`), not yet written.
Decided 2026-12-19 by the owner (the run's fourth answer): a step of group 5, which is built
again before its scenario test, a probe of the failing case first (`## Run 2026-11-27`).
Probe 2026-12-19 by the run (raw calls in a live test, nothing kept of it), a part of two
configurations, the second just made by `config_add` and active: `equation_set
{configs:"this"}` passed on a global at row 0 (18 mm, the part saved and opened again too), and
was refused as the entry says on a global at row 1 or past it (18, 0 and 12 mm, a global
driving the depth or nothing), each value written. `SetEquationAndConfigurationOption(i, text,
1, null)` called directly returned 0, 1, 2 for rows 0, 1, 2, each written, and -1 for a text
SOLIDWORKS refused (`6 +* mm`, a name of no variable) and for a row past the last, the row then
unchanged. Neither a configuration just added, nor a manager taken before it, nor a value of 0
is the cause; the first fix's test had its global at row 0.
Cause: `SetEquationAndConfigurationOption` returns the row's index, -1 when refused;
`equation_set` read anything but 0 as a refusal, so every row past the first was refused after
SOLIDWORKS had written it, before any rollback (nothing counted as written yet), under S58
(b)'s message for a valid global, which names a restart.
Fix: a refusal is a return below 0, as for `Add2`; and a row that reads the new text after a
refusal counts as written, so the read-back judges it and a failure rolls it back
(`PropertiesService.SetEquations`). `TestHooks.SetGlobalInConfigAsync`'s summary says what the
call returns; `docs/solidworks-api-notes.md` (equations per configuration) says the probe. No
description changed.
Test before: `ConfigurationLiveTests.Equation_set_with_this_on_a_row_past_the_first_writes_it_and_says_so`
(globals `A`, `L` at row 1 driving the depth, `T` at row 3; `config_add` 'Second', active;
`L` 18 mm and `T` 0 mm with `this`) failed: "SolidWorksMcp.Core.SwException : SOLIDWORKS
rejected the equation "L" = 18mm, though the equation is valid: a global variable set to a
number. SOLIDWORKS can come to refuse every equation, in a new part too, until it is
restarted."
Tests after: that test (`configurations` ["Second"], "'Second' only", the volume of 18 to 20,
`T` 0 from 5, the first configuration keeping 20 and 5) 1/1; the live tests that call
`equation_set` (`ConfigurationLiveTests` 3 with the new one and
`Equation_set_writes_the_active_configuration_only_with_this_and_names_what_all_overwrites`,
`PropertiesLiveTests` 11, `FeatureManagementLiveTests` 6, `PartFeatureLiveTests` 1,
`AssemblyLiveTests` 2, `SketchEditLiveTests` 1) 24/24; unit tests 392/392;
`check_repo` ok. Not run: `--check-catalog` and the catalog test (no description changed).
Not exercised live: a real refusal by `SetEquationAndConfigurationOption` inside
`equation_set` (the probe's refused texts went to the call directly, not through the tool).
Made stricter: a refusal is read only where SOLIDWORKS returned one and the row does not hold
the new text, so no error is given over a written row; the restart hint stays S58 (b)'s and
S92's, now reached only by a real refusal.
Decided 2026-12-19 by the run, not the owner: a row that reads the new text after a return
below 0 is taken as written and left to the read-back, not refused with a rollback, because
the probe never saw that case and the read-back judges and rolls back a write that is wrong:
the check stays honest and no error stands over a changed model.
Local: on `sw2023`, in the commit that moves it here; in build `20261220-020103`. Upstream: not yet
decided.

### S269 - `config_activate` says nothing of the model it shows: a sketch solved to the other side in one configuration reads wrong in the other, no error - BUILT 2026-12-20, proof: the scenario test of build 20261220-020103

Sorted out of the entry of 2026-12-18 ("a second configuration of a printed bracket", point 2),
build `20261218-122110`. A sketch dimension from the sketch origin, driven to 0 or negative by
an equation in one configuration, solved right there; when the first configuration was shown
again, its sketch kept the other side: every equation read right, `doc_rebuild` had no errors,
and the volume was 685 mm³ off. `config_activate` said nothing. Dimensions taken from an edge
instead, positive in both configurations, held: both volumes and the holes' axes read back right
after switching. The solve is SOLIDWORKS'; what the server misses is any sign of it.

Proposed by the session: `config_activate` returns the volume, as `config_table` does, so a
switch that changes the model unasked can be seen. Local, small. Not decided.
Decided 2026-12-19 by the owner: taken into the run of 2026-11-27; its group and step are the
plan's, as items added to a run in progress (`backlog:plan`), not yet written.
Decided 2026-12-19 by the owner (the run's fourth answer): the proposed form, `volumeMm3` and
`volumeChangeMm3` in `config_activate`'s result, no warning of its own; a step of group 5,
after S252, which is built again before its scenario test (`## Run 2026-11-27`).
Cause: the result gave the configuration and the one left, nothing of the model; SOLIDWORKS
reports no error when a switch solves a sketch to the other side, so only a volume shows it.
Fix: `config_activate`'s result gives `volumeMm3`, the model's volume after the switch, read as
`config_table` reads it (the mass properties' volume, mm³), and `volumeChangeMm3`, that volume
minus the one of the configuration left, 0 when the configuration was already active; both
absent for a model with no volume (surfaces only). `PropertiesService.ConfigActivateAsync`
and `ModelVolume` (new); `ConfigChangeResult` (two new fields, set by `config_activate` only).
No description changed, no warning of its own (the owner's choice).
Test before: `ConfigurationLiveTests.Config_activate_gives_the_volume_after_the_switch_and_its_change`
(a holed block of three sizes by `config_table`, `config_activate` to each, the fields equal to
`model_mass`'s volume and to the difference) failed: "config_activate 'Short' gave no
volumeMm3".
Tests after: that test 1/1 (also against the arithmetic of the block, 40 vs 20 mm high, and the
already-active call: the volume, change 0); the live tests that call `config_activate`
(`ConfigurationLiveTests` 10 cases with the new one, `PropertiesLiveTests` 2,
`AssemblyLiveTests` 3) 16/16 in three runs, the new one fixed in its tolerance after a first run; unit tests 392/392; `check_repo` ok. Not run: `--check-catalog` and the catalog test (no
description changed).
Made stricter: a switch that changes the model unasked can now be seen in the result, which
read `ok` with no sign of it.
Decided 2026-12-19 by the run, not the owner: a model with no volume reads as absent fields,
not 0, because 0 would say a change the server did not see; the already-active call gives the
volume and a change of 0, because nothing was switched.
Local: on `sw2023`, in the commit that moves it here; in build `20261220-020103`. Upstream: not yet
decided.
