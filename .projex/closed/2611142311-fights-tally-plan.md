# Fights Tally: `run.fights` counter, sim.json `tally`, post-cap tally baseline

> **Status:** Complete
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 2
> **Author:** Claude Opus 5.5 (plan)
> **Source:** Direct request, via sprint derive (iteration 2 objective)
> **Parent:** 2611142200-night-set-pieces-sprint.md
> **Related Projex:** 2611142022-night-set-pieces-proposal.md (sprint's accepted proposal, § tally) | 2611142229-intel-cap-areas-patch.md (iteration-1 reference table + digest) | EF `2611142108-sim-tally-and-intel-cap-plan.md` (added `--tally`, EF `6f6b6b0`)
> **Worktree:** Yes — the sprint worktree itself (`<work-root>`); executor works in place, creates no new worktree or branch
> **Executor:** patch-projex, plan-execution mode, on `projex/sprint/2611142200-night-set-pieces`
> Partial Execution: [PATCHED] fully executed via 2611142322-fights-tally-patch.md (code commit 8cb349f)

---

## Summary

Count fights per night and turn on ef-sim's tally, then record the post-cap tally as the reference that later set-piece and Foundry iterations measure against. One `add` to `run.fights` in the `fighting` kit's `on.combat_start` hook (`combat.json`), one top-level `tally` key in `sim.json`, one README paragraph. Run vars are outside the digest, so the 39-row table and all 39 digest lines stay byte-identical to iteration 1.

**Scope:** `ExpeditionFramework/combat.json` (1 hook line + 4 comment lines), `sim.json` (1 line), `README.md` (1 paragraph). Nothing else.
**Estimated Changes:** 3 files, 6 + 1 + 4 added lines, 0 removed.

**Dry run (planner, scratch copy of this exact edit, EF `6f6b6b0` `--no-build`):** lint 0/0; `run --digest --tally` exit 0, all checks passed; table and 39 digest lines byte-identical to iteration 1 (`cmp` vs `sprint/it1/` files and vs the iteration-1 patch doc's fenced blocks); tally non-zero in every column and every row, no `WARN tally` line. Site probe: `run.fights` (hook) equals a counter at the pack's two `engage` sites on every run of every row (`WARN tally: run.fp_diff was 0 in every run`). Evidence: `<scratch>/sprint/it2/plan-dryrun/`.

---

## Objective

### Problem / Gap / Need

The set-piece bands (fights, items, credits per night, ±5%; finds never above +5%) and the Foundry "loot not raised" rule are checkable only against a per-night tally. EF `6f6b6b0` ships `run --tally`, but NER has no `tally` key and nothing counts fights. `run.kills`, `run.found_items` (engine-kept) and `run.credits_found` already exist.

### Counting site decision (derive named `fight_now`, `room_fight`, boss `engage`)

Verified against the pack:

- **Every fight starts with EF `engage`**, which emits `combat_start` exactly once (EF `src/Core/ExpeditionRun.cs` `Engage`, `docs/run-flow.md` § Fights). The pack has exactly two `engage` calls: inside the `fight_now` effect (`rules.json:144-152`, engage `:148`) and the boss's direct engage at alarm ≥ 8 (`rules.json:575`). Every other fight goes through `fight_now`: standoff choices (`events.json:130,138,153,170,183,200`), events (`:307,322,350,421,540,725,734,971`), room ambush nat 1 (`rules.json:501`), `meet_fight` jumped (`:214`), `stranger_returns` (`:187`), boss default (`:593`), search blunder (`kit.json:86`), caught heading home (`kit.json:135`). No `fight` builtin, no other `engage`.
- **`room_fight` (`rules.json:257`, called `:485`, `:523`) is not a fight start.** It leads to `meet_fight` → either `fight_now` (counted there → +2 if `room_fight` also counted) or a `standoff`, which may end with no fight (sneak, bribe, feed, smokes, talk down, smoke slip). Counting it would double-count jumped/failed standoffs and count escapes. Dry-run probe: per-night `room_fight` 1.36 / 1.68 / 1.86 vs fights 2.47 / 2.48 / 2.96 (Sump / Annex / Foundry) — different quantities.
- **Chosen site: one `add` in `on.combat_start`** of the `fighting` kit (`combat.json:340-351`; both `night_area` kits are `["night", "fighting"]`, `areas.json:36`). One emit per engage → no double count; covers both engage sites and any future one. Probe proves equality with a counter at the two engage sites (V8).
- `fights` therefore means **fights entered**, boss included; a standoff left without combat is not a fight. The proposal's rough "floor ≈ 0.35 fights" used fight-room odds; bands are relative (±5%) and later iterations compare against this same definition, so the semantics are consistent.

### Success Criteria

- [ ] C1 — `combat.json`: `{ "add": { "var": "run.fights", "value": 1 } }` is the first effect of the `fighting` kit's `on.combat_start`, with the 4-line rationale comment above it; it is the only write of `run.fights` in the pack
- [ ] C2 — `sim.json` top level has `"tally": ["fights", "kills", "found_items", "credits_found"]` (between `runs` and `expect`)
- [ ] C3 — README paragraph on `run --tally` and the `fights` definition, after the stranger's-reads paragraph
- [ ] C4 — `lint --strict`: exactly `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`, exit 0
- [ ] C5 — default `run --digest --tally` (no `--runs`): exit 0; table part byte-identical to iteration-1 `NER-run.txt`; 39 digest lines byte-identical to iteration-1 `NER-digest.txt`; both identical to the fenced blocks in `2611142229-intel-cap-areas-patch.md`
- [ ] C6 — tally: `fights` > 0 on all 39 rows (so in all three areas); no `WARN tally` line; table equal to the planner's dry run
- [ ] C7 — site probe: `fights` == `fp` on every row and `WARN tally: run.fp_diff was 0 in every run`
- [ ] C8 — diff `de1f020..HEAD` outside `.projex/`: exactly `ExpeditionFramework/combat.json`, `README.md`, `sim.json`
- [ ] C9 — patch doc records the baseline: per-row tally (39 rows) and per-area means

### Out of Scope

- `rules.json`, `events.json`, `kit.json`, `areas.json` (no counting site there; see decision above)
- New tally names beyond the four; any balance change; Sump set pieces, Foundry difficulty, sign-off sheet (later iterations)
- Localization (no new strings), `src/`, any csproj
- Sprint nav — absorb's job
- NER `master`, the 5 untracked idea docs in the main checkout's `.projex/`

---

## Context

### Placeholders — executor must fill each before running anything

| Name | Meaning |
|---|---|
| `<work-root>` | Sprint worktree: `NightExpeditionsReborn/.projexwt/2611142200-night-set-pieces` (absolute path from the handoff) |
| `<repo-root>` | NER main checkout (on `master`) |
| `<ef>` | EF repo, `main` @ `6f6b6b0`, EfSim built (Release) after that commit |
| `<scratch>` | Orchestration scratchpad root from the handoff; evidence → `<scratch>/sprint/it2/`; planner dry run in `<scratch>/sprint/it2/plan-dryrun/` (leave it); iteration-1 reference in `<scratch>/sprint/it1/` |
| `{projex-scripts}` | Directory holding the projex `SKILL.md` |
| `{patch-doc-stem}` | Patch doc filename without `.md`, from `new-projex` |

### Current State

- `combat.json:340-351` `kits.fighting.on.combat_start`: resets `run.aim`, `run.boss_read`, `run.weak_used`, `run.claimant`, clears cover/exposed, clears `surrendered`/`subdued`, says `ne_round`. No counter.
- `sim.json`: top-level `version`, `kits`, `bots`, `bridge`, `runs` (39 rows, `:193-269`), `expect` (`:270`). No `tally`. CRLF in the working tree (`core.autocrlf=true`, `i/lf w/crlf`); same for `combat.json`, `README.md`.
- EF digest (`tools/EfSim/RunDigest.cs`): hashes outcome, run-log lines, night-log lines, memory, reputation, credits, items, ground pile; header comment: "Left out on purpose: run vars (run.*)". `--tally` reads `run.Get` after each run (pure read, no dice; `PackRun.cs` `Play`), prints after digest lines; `WARN tally: run.NAME was 0 in every run` only when every row's mean is exactly 0 (`TallyLines`). `tally` is an allowed sim.json key (`SimConfig.cs`).
- `run.fights` is unused today (the `fights` in `areas.json` is an encounter pool name, a different namespace).

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/combat.json` | `fighting` kit hooks | `add run.fights 1` first in `on.combat_start` + rationale comment |
| `sim.json` | ef-sim config | `tally` key |
| `README.md` | Design record; § testing text | One paragraph on `--tally` and `fights` |

### Dependencies

- **Requires:** EF `6f6b6b0` built at `<ef>/tools/EfSim/bin/Release/net8.0/ef-sim.dll` (present, 2026-11-14 21:56); iteration-1 evidence `<scratch>/sprint/it1/NER-run.txt`, `NER-digest.txt`
- **Blocks:** Sump set pieces (bands read this baseline); Foundry difficulty (loot-not-raised read from this baseline)

### Constraints

- EfSim only: `dotnet run -c Release --no-build --project tools/EfSim -- …` from `<ef>`. **Never build any csproj.**
- Sim invocations strictly sequential.
- Don't touch NER `master` or the main checkout's untracked idea docs.
- Git hook blocks `--amend`, branch deletion, `stash drop`.
- Comments obey SKILL.md § Source Hygiene; JSONC full-line `//` comments only. `sim.json` is plain JSON — no comments there.
- Keep CRLF in the working tree; no mixed endings.

### Assumptions

- A1 — EF `<ef>` HEAD `6f6b6b0`, clean (V9 first).
- A2 — Comments and README prose have no effect on sim output → executor output equals the dry run byte-for-byte (V4–V6).
- A3 — No fight starts while a fight is already on (all `fight_now` callers run in `room`/`standoff`/event scenes; mid-fight arrivals use `spawn`/`cast`, `combat.json:107-121`). If one did, it would still be a real new `engage` and count once — V8 equality holds either way.

### Impact Analysis

- **Direct:** 3 files above.
- **Adjacent:** other `combat_start` hook effects unchanged and order-independent of a var add; bots read no `run.fights`.
- **Downstream:** game play unchanged (var never read by play); later iterations gain the tally reference.

---

## Implementation

### Overview

Apply the three edits (exact text below; a script that applies them is pinned at `<scratch>/sprint/it2/plan-dryrun/apply.py`), gate with EfSim, rerun the site probe, commit, write the patch doc with the baseline. The full planned files are at `<scratch>/sprint/it2/plan-dryrun/planned/` — after Steps 1–3 the working files must match them (V1).

### Step 1: Counter in `combat.json`

**Objective:** C1.
**Confidence:** High (dry-run).
**Depends on:** None.
**Do-Projex:** Encouraged

**Files:** `ExpeditionFramework/combat.json`

```jsonc
// Before (combat.json:340-342):
      "on": {
        "combat_start": [
          { "set": { "var": "run.aim", "value": 0 } },

// After:
      "on": {
        "combat_start": [
          // run.fights counts every fight the player enters, the boss's included, once as it starts; only ef-sim's tally
          // (sim.json) reads it. Counting in room_fight instead would miss fights started elsewhere (a search blunder,
          // getting caught heading home, a failed sneak) and count a standoff the player slips out of; combat_start fires
          // once per fight.
          { "add": { "var": "run.fights", "value": 1 } },
          { "set": { "var": "run.aim", "value": 0 } },
```

**Rationale:** single chokepoint for every `engage`; see § Counting site decision.

**Verification:** V1, V1b; J1.

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/combat.json`.

---

### Step 2: `tally` key in `sim.json`

**Objective:** C2.
**Confidence:** High.
**Depends on:** None.
**Do-Projex:** Encouraged

**Files:** `sim.json`

```json
// Before (sim.json:269-270):
  ],
  "expect": {

// After:
  ],
  "tally": ["fights", "kills", "found_items", "credits_found"],
  "expect": {
```

**Rationale:** names fixed by the derive objective and the proposal; order = how later sign-off tables read (fights, then loot).

**Verification:** V1, V6.

**If this fails:** `git -C <work-root> checkout -- sim.json`.

---

### Step 3: README paragraph

**Objective:** C3.
**Confidence:** High.
**Depends on:** None.
**Do-Projex:** Encouraged

**Files:** `README.md` — insert after line 203 (`only in the stranger's scene (the copy gives that event its own scene name).`), before the blank line and "In the game, the debug panel…":

```markdown
`run --tally` adds a table of four counters per row, averaged at the end of each run (sim.json `tally`): `fights`, every
fight entered, the boss's included (a standoff slipped or talked out of is not one); `kills`; `found_items`, items found;
`credits_found`. They are run variables, which `--digest` leaves out, so adding a counter changes neither the table nor
the digest lines.
```

**Rationale:** README is the pack's testing/design record; the `fights` definition must be findable without the projex docs.

**Verification:** V1; J2.

**If this fails:** `git -C <work-root> checkout -- README.md`.

Shortcut for Steps 1–3 (Git Bash, Windows Python needs Windows paths; reads and rewrites the files in place, keeps CRLF, asserts each anchor occurs once):

```bash
P="<scratch>/sprint/it2/plan-dryrun"; W="<work-root>"
python "$(cygpath -w "$P/apply.py")" "$(cygpath -w "$W")" "$(cygpath -w "$W")" --readme
```

---

### Step 4: Gates, baseline, site probe

**Objective:** C4–C7 evidence + baseline.
**Confidence:** High (all commands dry-run; ~3 min per sim run).
**Depends on:** Steps 1–3.
**Verify-Projex:** Encouraged

Git Bash, sequential, V9 first:

```bash
cd "<ef>"
SIM="dotnet run -c Release --no-build --project tools/EfSim --"
W="<work-root>"; O="<scratch>/sprint/it2"; P="$O/plan-dryrun"; R="<scratch>/sprint/it1"
win() { cygpath -w "$1"; }
git log -1 --format=%h; git status --porcelain                                                   # V9
$SIM lint "$W" --strict > "$O/NER-lint.txt"; echo "lint exit $?" | tee "$O/gates.exit"          # V2
$SIM run "$W" --digest --tally > "$O/NER-run-digest-tally.txt"; echo "run exit $?" | tee -a "$O/gates.exit"   # V3
X="$O/NER-run-digest-tally.txt"
sed '/^tally: mean of run.NAME at run end$/,$d' "$X" | grep -av '^digest ' > "$O/NER-run.txt"
grep -a '^digest ' "$X" > "$O/NER-digest.txt"
sed -n '/^tally: mean of run.NAME at run end$/,$p' "$X" > "$O/NER-tally.txt"
python "$(win "$P/tmeans.py")" "$(win "$X")" > "$O/NER-tally-means.txt"
# Site probe (V8): planned pack copy + counters at the two engage sites, room_fight count, run_end equality flag
rm -rf "$O/probe-pack"; mkdir -p "$O/probe-pack"
cp -r "$W/ExpeditionFramework" "$W/Localization" "$W/Textures" "$W/manifest.xml" "$W/sim.json" "$O/probe-pack/"
python "$(win "$P/probe.py")" "$(win "$O/probe-pack")"
$SIM run "$O/probe-pack" --tally > "$O/probe.txt"; echo "probe exit $?" | tee -a "$O/gates.exit"
python "$(win "$P/tmeans.py")" "$(win "$O/probe.txt")" > "$O/probe-means.txt"
```

`probe.py` (pinned in `plan-dryrun/`): adds `run.fp` +1 as the first effect of `fight_now` and just before the boss's `engage`; `run.rf` +1 at the start of `room_fight`; `run.fp_diff = run.fights != run.fp` first in `kit.json` `run_end`; tally → `fights, fp, fp_diff, rf, kills, found_items, credits_found`. Asserts every anchor once and that the copied `tally` is the planned one (so it fails if Step 2 is wrong). `tmeans.py`: per-area plain mean of each tally column over that area's rows.

**Expected baseline (dry run, `plan-dryrun/dryrun-tally-means.txt`, must match exactly):**

```
area        rows        fights         kills   found_items credits_found
ne_sump       12         2.468         1.979         6.760       109.958
ne_annex      20         2.481         1.668         5.584       164.273
ne_foundry     7         2.959         2.951         8.627       453.801
```

Per-row table: `plan-dryrun/dryrun-tally.txt` (header + 39 rows, no WARN). Lowest `fights` row: `runs[11]` Annex knife careful 1.24.

**Verification:** V2–V9.

**If this fails:** lint warning/error → compare files to `planned/` (V1). Any table or digest byte differs → STOP, report (contradicts "run vars outside the digest"; do not adjust data). Tally/means differ from dry run while V4/V5 pass → report the numbers, do not tune. V8 mismatch → STOP, report the rows (a fight path outside the two engage sites, or a double count).

---

### Step 5: Commit + patch document

**Objective:** C8, C9.
**Confidence:** High.
**Depends on:** Steps 1–4 green.

```bash
{projex-scripts}/stage-n-commit.sh <work-root> "feat(sim): count fights per night and tally them in ef-sim" "--trailer Projex: {patch-doc-stem}" ExpeditionFramework/combat.json sim.json README.md
```

Patch doc in `.projex/`, stamped `> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 2`, Parent this plan, must contain:

1. **Tally baseline (post-cap reference):** per-area means (`NER-tally-means.txt`) and the full per-row tally (`NER-tally.txt`, header + 39 rows) in fenced blocks; state the `fights` definition (fights entered, boss included, standoffs left without combat not counted) and that means are plain means over each area's rows (Sump 12, Annex 20, Foundry 7), matching the cleared/KO area-mean convention.
2. Gate lines: lint line; `run` exit and `all checks passed`; V4/V5/V5b results (table + digest identical to iteration 1 — no need to repeat the 39-row table or digest; cite `2611142229-intel-cap-areas-patch.md` as still current).
3. Site probe: per-area means from `probe-means.txt` and the `WARN tally: run.fp_diff was 0 in every run` line.
4. Evidence paths under `<scratch>/sprint/it2/`.

Commit the patch doc on the sprint branch (`projex(patch): …`). Mark this plan `[PATCHED]`, Status `Complete`, move to `closed/` per patch-projex. Do not edit the sprint nav.

**Verification:** V10, V11, V12.

**If this fails:** `stage-n-commit` rolls back its own index; fix the lint note and rerun.

---

## Verification Plan

### Deterministic Suite

Git Bash. `O=<scratch>/sprint/it2`, `P=$O/plan-dryrun`, `R=<scratch>/sprint/it1`, `W=<work-root>`, `win() { cygpath -w "$1"; }`.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1–C3 | `for f in ExpeditionFramework/combat.json sim.json README.md; do diff --strip-trailing-cr "$W/$f" "$P/planned/$f" && echo "$f ok"; done` | three `ok` lines, no diff output | Drift from planned text/placement |
| V1b | C1 | `grep -rn 'run\.fights' "$W/ExpeditionFramework" \| grep -c '"add"'`; then for each of the 3 files `echo "$(tr -cd '\r' < "$W/$f" \| wc -c) $(wc -l < "$W/$f")"` (`grep -c $'\r'` is unreliable here) | `1`; each file's two numbers equal (sim.json 292 292, README.md 262 262, combat.json 564 564) | Second write site; mixed line endings |
| V2 | C4 | `cat "$O/NER-lint.txt"`; `gates.exit` line 1 | exactly `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`; `lint exit 0` | Parse error, malformed `tally`, new warnings |
| V3 | C5 | `grep -c '^ef-sim night_expeditions_reborn: all checks passed$' "$O/NER-run-digest-tally.txt"`; `gates.exit` line 2 | `1`; `run exit 0` | Any row/check failing |
| V4 | C5 | `cmp "$O/NER-run.txt" "$R/NER-run.txt"` | exit 0 | Table or non-table text moved |
| V5 | C5 | `cmp "$O/NER-digest.txt" "$R/NER-digest.txt" && wc -l < "$O/NER-digest.txt"` | exit 0; `39` | Counter leaking into observable run state |
| V5b | C5 | `python "$(win "$P/refcheck.py")" "$(win "$W/.projex/closed/2611142229-intel-cap-areas-patch.md")" "$(win "$O/NER-run.txt")" "$(win "$O/NER-digest.txt")"` | exit 0; both lines `identical` | Mismatch with the patch-doc reference itself |
| V6 | C6 | `cmp "$O/NER-tally.txt" "$P/dryrun-tally.txt"; cmp "$O/NER-tally-means.txt" "$P/dryrun-tally-means.txt"; grep -c 'WARN tally' "$O/NER-tally.txt"`; `awk '/^runs\[/ && $6+0 <= 0' "$O/NER-tally.txt" \| wc -l` | exit 0, exit 0, `0`, `0` | Missing/zero counter, typo'd name, executor ≠ plan |
| V7 | C6 | `grep -c '^runs\[' "$O/NER-tally.txt"` | `39` | Rows missing from tally |
| V8 | C7 | `grep -c '^WARN tally: run.fp_diff was 0 in every run$' "$O/probe.txt"`; `awk '/^runs\[/ && $6 != $7' "$O/probe.txt" \| wc -l`; `cmp "$O/probe-means.txt" "$P/dryrun-probe-means.txt"`; `gates.exit` line 3 | `1`; `0`; exit 0; `probe exit 0` | Double count or a fight path the hook misses |
| V9 | A1 | `git -C "<ef>" log -1 --format=%h; git -C "<ef>" status --porcelain` | `6f6b6b0`, empty | Wrong/stale EF |
| V10 | C8 | `git -C "$W" diff --name-only de1f020..HEAD -- . ':!.projex'` | exactly `ExpeditionFramework/combat.json`, `README.md`, `sim.json` | Scope creep |
| V11 | Constraints | `git -C "<repo-root>" log -1 --format=%h master; git -C "<repo-root>" status --porcelain` | `fc05603`; only the 5 `?? .projex/26111202…` idea docs | Touching base or idea docs |
| V12 | Cleanup | `git -C "$W" status --porcelain` | empty | Uncommitted or stray files in the worktree |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 — combat.json comment meets Source Hygiene (present tense, names the rejected `room_fight` site and its consequence, no projex refs) | C1 | Wording judgment; V1 pins the planned text, written to the rules |
| J2 — README paragraph accurate and in voice | C3 | Prose quality; facts covered by V4–V8 |
| J3 — Patch doc baseline complete and readable for later band checks | C9 | Document content; numbers themselves pinned by V6 |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1, V1b, J1 | one hook line, one write site |
| C2 | V1, V6 | tally key read by `--tally` |
| C3 | V1, J2 | paragraph present |
| C4 | V2 | 0/0 |
| C5 | V3, V4, V5, V5b | table + 39 digest lines identical |
| C6 | V6, V7 | non-zero fights in all rows/areas, no WARN |
| C7 | V8 | fights == engage-site count everywhere |
| C8 | V10 | 3 files |
| C9 | Step 5 doc, J3 | baseline recorded |

---

## Rollback Plan

1. Before commit: `git -C <work-root> checkout -- ExpeditionFramework/combat.json sim.json README.md`.
2. After commit: `git -C <work-root> revert <commit>` on the sprint branch (no amend). Scratch evidence is disposable; leave `plan-dryrun/`.

---

## Notes

### Risks

- Executor counts at `room_fight` as the derive text literally listed → double count; mitigated by § Counting site decision, V1b, V8.
- Sims run in parallel or without `--no-build` → builds/locks; mitigated by the one sequential script.
- `fights` here is "fights entered", not the proposal's rough "fight rooms"; later bands must compare like with like — they read this baseline.

### Open Questions

- [x] Counting site — resolved: `on.combat_start` hook (one emit per `engage`), proven equal to the two engage sites by the probe.
