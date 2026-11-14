# Foundry Matched Rows: Foundry twins of every Annex sim row (measurement only) [PATCHED]

> **Status:** Complete
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 4
> **Author:** Claude Opus 5.5 (plan)
> **Source:** Direct request, via sprint derive + revise (iteration 4 objective, revised at `c506bac`); human decision 2026-11-15 "Fix the measurement"
> **Parent:** 2611142200-night-set-pieces-sprint.md
> **Related Projex:** 2611142200-night-set-pieces-sprint.md (§ Current Position, § Iteration 4 objective) | 2611150016-sump-set-pieces-patch.md + 2611150039-sump-set-pieces-audit-fixes-patch.md (iteration-3 gate run = the `it3/fix` reference) | 2611142322-fights-tally-patch.md (Foundry tally reference) | 2611142358-sump-set-pieces-plan.md (previous iteration's plan shape) | 2611150127-foundry-matched-rows-patch.md (executed in full; code commit d26a0c3)
> **Worktree:** Yes — the sprint worktree itself (`<work-root>`); executor works in place, creates no new worktree or branch
> **Executor:** patch-projex, plan-execution mode, on `projex/sprint/2611142200-night-set-pieces`

---

## Summary

Append 15 Foundry rows to `sim.json`, one twin for every Annex row config the Foundry lacks (same kit, bot, runs, memory start/carry, `days`, `intel`, `game`; only area and seed differ; no `expect`). Every one of the 20 Annex rows then has exactly one Foundry partner; no Annex row is excluded. A pinned script (`matched.py`) computes matched-set means and per-pair gaps from `run --digest --tally` output. README: testing section names the rows; new "Foundry against the Annex" subsection states the matched numbers and why area means over unequal row mixes mislead. No play change.

**Dry run (planner, exact final files, EF `main` @ `a985df6`, `--no-build`): gate met at both run counts.** Matched Foundry KO − Annex KO = **+3.98 pp** (2000 runs) and **+3.88 pp** (4000 runs), bar +3.0. All 42 existing table rows and 42 digest lines byte-identical to `it3/fix`; the 4000-run table's first 42 rows identical to `it3/fix/NER-run4000.txt`; WARN lines identical; `all checks passed`; `lint --strict` 0/0. Margin over the bar is ~0.9 pp — real but not wide (see § Risks).

**Scope:** `sim.json` (15 appended rows; the old last row only gains a trailing comma), `README.md` (testing section + one subsection). Nothing else in the pack.
**Estimated Changes:** 2 files; +23/−1 lines `sim.json`, +24/−2 lines `README.md`.

---

## Objective

### Problem / Gap / Need

The sprint goal part 2 asks the Foundry's KO to sit ≥ 3 pp above the Annex. Area means over committed rows say the opposite (Annex 39.02 / Foundry 36.29 KO at 2000 runs) only because the row mixes differ: Annex 20 rows incl. 5 random-bot rows (~76 KO) and 7 weak-kit rows; Foundry 7 rows, 1 random, no weak kit. The human chose to fix the measurement: give the Foundry a twin of every Annex config and compare pair by pair.

### Pairing (the settled table)

Config identity = the row dict minus `area`, `seed`, `expect`, and `memory.expect`. `matched.py` asserts this identity for every pair (exit 2 otherwise).

| Annex row | Config (Annex seed) | Foundry partner | Status | Why it means the same in the Foundry |
|---|---|---|---|---|
| `runs[1]` | random, random kit (1029) | `runs[2]` (1091) | exists | plain |
| `runs[5]` | handmade, careful (1030) | `runs[42]` (1092) | **added** | plain |
| `runs[6]` | smg-5med, careful (1030) | `runs[8]` (1092) | exists | plain |
| `runs[7]` | shotgun, careful (1030) | `runs[9]` (1092) | exists | plain |
| `runs[11]` | knife, careful (1030) | `runs[43]` (1092) | **added** | plain |
| `runs[15]` | handmade, greedy (1029) | `runs[44]` (1091) | **added** | plain |
| `runs[16]` | smg-5med, greedy (1029) | `runs[18]` (1091) | exists | plain |
| `runs[17]` | shotgun, greedy (1029) | `runs[19]` (1091) | exists | plain |
| `runs[21]` | knife, greedy (1029) | `runs[45]` (1091) | **added** | plain |
| `runs[24]` | smg-5med greedy, memory.start ledger 10/30/120/10, no carry (2002) | `runs[46]` (2020) | **added** | `memory.ledger_*` is pack-wide (`kit.json` run_end adds, `rules.json` boss lines read); text only |
| `runs[25]` | smg-5med careful, carry (2003) | `runs[47]` (2021) | **added** | rival: both areas have `rival_turf: 1` (`areas.json` vars); Kade's 25% room-fight chance (`rules.json` `room_fight`) applies in both. Foundry's `runs[26]` is greedy with a rival start, so not this config |
| `runs[27]` | random, carry (2005) | `runs[48]` (2022) | **added** | carry = rival memory + rep settle, both pack-wide; rep settle runs at run_end (`rules.json` `rep_settle` comment) |
| `runs[28]` | pack_baton careful, start rival met1/spared1/last2, carry (2006) | `runs[49]` (2023) | **added** | rival turf in both; same start |
| `runs[29]` | pack_baton greedy, carry (2007) | `runs[50]` (2024) | **added** | as `runs[27]` |
| `runs[30]` | pack_baton finisher, carry (2008) | `runs[51]` (2025) | **added** | as `runs[27]` |
| `runs[31]` | smg-5med careful, intel, security 80 / black 80 (2009) | `runs[52]` (2026) | **added** | reputation is city-wide; Foundry reads it in the same events (patrol, peddler, enforcer bribe in `events.json`); `word_black` → `peddler` in both areas |
| `runs[32]` | smg-5med careful, intel, security −80 / black −80 (2010) | `runs[53]` (2027) | **added** | same inputs; **difference by design:** the Annex's `word_security` pool is `["patrol"]`, the Foundry's is `[]`, so at −80 the Annex can get a scheduled hunting patrol the Foundry cannot. Kept: it is how each area answers the same player state, not a different set-up |
| `runs[35]` | random, `days`, day 6, carry (2013) | `runs[54]` (2028) | **added** | `days` is area-neutral (Foundry `runs[36]` already uses it); turf differs (Annex security, Foundry upper), which is area design |
| `runs[37]` | random, day 14, start rep_week 0 / rep_gain_upper 150, carry (2015) | `runs[55]` (2029) | **added** | `game.day` read only in `kit.json` run_end week roll; start values feed post-play settle only |
| `runs[38]` | random, start rep_gain_lower 150 / security 150, carry (2016) | `runs[56]` (2030) | **added** | as `runs[37]` |

**Excluded Annex rows: none.** Checked candidates: rival turf (both areas have it), rep/memory set-ups (pack-wide memory keys; settle is post-play), pinned events (only Sump rows pin, via `ne_sim_set_piece`), `days`/`intel` rows (flags are area-neutral; `runs[32]`'s card difference is the area's own design, noted above).

**Foundry-only rows, outside the matched set:** `runs[26]` (smg-5med greedy, rival start, carry) and `runs[36]` (smg-5med greedy, `days`). No Annex twin is added: the human's instruction is Foundry rows only.

**Not ported: `expect` blocks.** Their Annex twins already test memory, rep and map cards; several keys mean something else in the Foundry (`rep_last_area` 2 vs 3, `rep_gain_security` vs the Foundry's turf `upper`, `intel.word_security` with an empty pool), and thresholds fitted to this dry run would be weak tests. `expect` does not change play.

**Seeds:** plain rows follow the Foundry convention (careful 1092, greedy 1091); memory/flag rows get fresh 2020–2030 (next after 2019).

### Success Criteria

1. `sim.json` at the code commit equals the planned file (`<scratch>/sprint/it4/plan-dryrun/pack/sim.json`) modulo CRLF: 57 rows, rows 0–41 unchanged.
2. `README.md` equals the planned file modulo CRLF.
3. `git diff --name-only` of the code commit: exactly `README.md`, `sim.json`.
4. `lint --strict` → `0 error(s), 0 warning(s)`; 2000-run and 4000-run sims exit 0 with `all checks passed`.
5. All 42 existing table rows and digest lines byte-identical to `it3/fix` (2000 runs); first 42 table rows identical to `it3/fix/NER-run4000.txt` (4000 runs).
6. Matched Foundry KO ≥ Annex KO + 3.0 pp at 2000 and 4000 runs (`matched.py` exit 0, `gate: … PASS`). Expected +3.98 / +3.88.
7. Executor's sim outputs and `matched.py` outputs byte-identical to the dry run (sha256 in § Expected Results).
8. Patch doc carries the pairing table, both matched outputs and the new rows' tally (information).

### Out of Scope

- Any Foundry or Annex play/data change (areas, encounters, enemies, loot, text). If the gate fails, stop and report — remedy is a human decision.
- Annex twins of Foundry-only rows `runs[26]`, `runs[36]`.
- `expect` blocks on the new rows; the sign-off sheet (sprint close); EF changes; NER `master`.

---

## Context

### Placeholders: the executor fills each before running anything

| Placeholder | Value |
|---|---|
| `<work-root>` | Sprint worktree `NightExpeditionsReborn/.projexwt/2611142200-night-set-pieces` (absolute path from the handoff) |
| `<ef>` | EF repo (`ExpeditionFramework`), `main` @ `a985df6`, EfSim built (Release) |
| `<scratch>` | Orchestration scratchpad root from the handoff (the folder holding `sprint/`). Evidence → `<scratch>/sprint/it4/`; planner dry run `<scratch>/sprint/it4/plan-dryrun/` (read only; do not edit); reference `<scratch>/sprint/it3/fix/` |
| `{projex-scripts}` | Folder holding the projex `SKILL.md` |

### Current State (verified at sprint tip `c506bac`)

- `sim.json`: 42 rows (`runs[0..41]`), all with explicit seeds; last row `runs[41]` = Sump handmade careful seed 2019 pin 3, no trailing comma. Annex rows: 1, 5, 6, 7, 11, 15, 16, 17, 21, 24, 25, 27, 28, 29, 30, 31, 32, 35, 37, 38 (20). Foundry rows: 2, 8, 9, 18, 19, 26, 36 (7).
- Files are LF in the index, CRLF in the worktree (`core.autocrlf=true`); the planned files under `plan-dryrun/pack/` are CRLF on every line (317 / 302 lines, checked), matching the worktree form.
- `areas.json`: Annex vars `rival_turf: 1, area_no: 2, turf_security: 1`; Foundry `rival_turf: 1, area_no: 3, turf_upper: 1`; pools `word_security` Annex `["patrol"]`, Foundry `[]`; `word_black` both `["peddler"]`.
- README `## Testing` describes rows by seed ranges and "The last three rows" (Sump pins); `## Balance against the original` has the 4000-run table, no area comparison.
- `it3/fix`: `NER-run.txt` (2000 table, no digest), `NER-digest.txt` (42 digest lines), `NER-run4000.txt` (4000 table, no digest), all exit 0.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `sim.json` | EfSim rows | +15 Foundry rows appended after `runs[41]` |
| `README.md` | Pack docs | Testing: seed-range wording + new-rows paragraph; Balance: "Foundry against the Annex" subsection |
| `<scratch>/sprint/it4/plan-dryrun/matched.py` | Matched-set script (not in the pack) | none; run as is (verbatim copy in § Appendix) |

### Dependencies

- **Requires:** EF `a985df6` with EfSim built at `<ef>/tools/EfSim/bin/Release/`; `<scratch>/sprint/it3/fix/` reference files; Python 3 on PATH (`python`, 3.11 in the dry run).
- **Blocks:** sprint close (sign-off sheet uses these numbers).

### Constraints

- EfSim only: `dotnet run -c Release --no-build --project tools/EfSim -- …` from `<ef>`. **Never build any csproj.** Sim invocations strictly one at a time (2000 runs ≈ 4 min, 4000 runs ≈ 8 min with 57 rows).
- Appended rows only; no edit outside `sim.json`, `README.md`, `.projex/`.
- Commits via `stage-n-commit.sh` from Git Bash (the `.ps1` does nothing under Bash). No `--amend`, no branch deletion, no `stash drop`; never bypass the hook. Commit messages: no bare labels like "C1"/"V6".
- Do not touch NER `master` or the main checkout's untracked files.

### Assumptions

- EfSim output does not contain the pack path (checked: no `plan-dryrun` string in either dry-run output), so worktree and scratch-copy runs are byte-comparable. V5/V8 confirm.
- The EfSim binary is the one the dry run used (EF `a985df6`, game-UI-only change after `6f6b6b0`, no Core change). If V1 shows another EF commit, stop.

### Impact Analysis

- **Direct:** `sim.json`, `README.md`.
- **Adjacent:** sim run time grows ~36%; WARN "never picked" lines unchanged (checked).
- **Downstream:** sign-off sheet and sprint close cite the matched numbers; any later Foundry/Annex change must keep pairs config-identical (`matched.py` exit 2 catches drift).

---

## Implementation

### Overview

Copy the two planned files into the worktree with CRLF, prove they match, run the gates and `matched.py`, compare with the dry run, commit, write the patch doc.

### Step 1: Apply the planned files

**Objective:** worktree `sim.json` and `README.md` = planned files.
**Confidence:** High
**Depends on:** None
**Do-Projex:** Encouraged

**Files:** `sim.json`, `README.md`

Git Bash:

```bash
W="<work-root>"; P="<scratch>/sprint/it4/plan-dryrun"
git -C "$W" rev-parse --short HEAD          # expect c506bac (or a later .projex-only commit)
git -C "$W" diff --quiet c506bac -- sim.json README.md && echo base-ok
for f in sim.json README.md; do cp "$P/pack/$f" "$W/$f"; done
git -C "$W" diff --stat -- sim.json README.md
```

Expected: `base-ok`; diff stat `README.md | 26` and `sim.json | 24`, `2 files changed, 47 insertions(+), 3 deletions(-)`. The planned files are CRLF throughout (they came from `git archive` under `core.autocrlf=true`), the same form as the worktree, so a plain copy is byte-exact; do not convert line endings.

**Changes:** `sim.json`, before (last row, line 271):

```json
    { "area": "ne_sump", "kit": "handmade", "bot": "careful", "runs": 2000, "seed": 2019, "memory": { "start": { "ne_sim_set_piece": 3 } } }
  ],
```

After:

```json
    { "area": "ne_sump", "kit": "handmade", "bot": "careful", "runs": 2000, "seed": 2019, "memory": { "start": { "ne_sim_set_piece": 3 } } },
    { "area": "ne_foundry", "kit": "handmade", "bot": "careful", "runs": 2000, "seed": 1092 },
    { "area": "ne_foundry", "kit": "knife", "bot": "careful", "runs": 2000, "seed": 1092 },
    { "area": "ne_foundry", "kit": "handmade", "bot": "greedy", "runs": 2000, "seed": 1091 },
    { "area": "ne_foundry", "kit": "knife", "bot": "greedy", "runs": 2000, "seed": 1091 },
    { "area": "ne_foundry", "kit": "smg-5med", "bot": "greedy", "runs": 2000, "seed": 2020,
      "memory": { "start": { "ledger_mercy": 10, "ledger_greed": 30, "ledger_noise": 120, "ledger_debts": 10 } } },
    { "area": "ne_foundry", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 2021, "memory": { "carry": true } },
    { "area": "ne_foundry", "kit": ["random0", "random1", "random2"], "bot": "random", "runs": 2000, "seed": 2022, "memory": { "carry": true } },
    { "area": "ne_foundry", "kit": "pack_baton", "bot": "careful", "runs": 2000, "seed": 2023,
      "memory": { "start": { "rival_met": 1, "rival_spared": 1, "rival_last": 2 }, "carry": true } },
    { "area": "ne_foundry", "kit": "pack_baton", "bot": "greedy", "runs": 2000, "seed": 2024, "memory": { "carry": true } },
    { "area": "ne_foundry", "kit": "pack_baton", "bot": "finisher", "runs": 2000, "seed": 2025, "memory": { "carry": true } },
    { "area": "ne_foundry", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 2026, "intel": true,
      "game": { "rep.security": 80, "rep.black_market": 80 } },
    { "area": "ne_foundry", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 2027, "intel": true,
      "game": { "rep.security": -80, "rep.black_market": -80 } },
    { "area": "ne_foundry", "kit": ["random0", "random1", "random2"], "bot": "random", "runs": 2000, "seed": 2028, "days": true,
      "game": { "day": 6 }, "memory": { "carry": true } },
    { "area": "ne_foundry", "kit": ["random0", "random1", "random2"], "bot": "random", "runs": 2000, "seed": 2029,
      "game": { "day": 14 }, "memory": { "start": { "rep_week": 0, "rep_gain_upper": 150 }, "carry": true } },
    { "area": "ne_foundry", "kit": ["random0", "random1", "random2"], "bot": "random", "runs": 2000, "seed": 2030,
      "memory": { "start": { "rep_gain_lower": 150, "rep_gain_security": 150 }, "carry": true } }
  ],
```

`README.md` (`## Testing`), before → after:

```text
-The rows from seed 2001 on test memory, reputation and the map cards. The first 23 start every run with an empty save,
+The rows seeded 2001 to 2016 test memory, reputation and the map cards. The first 23 start every run with an empty save,

-The last three rows pin one Sump set piece each on every night (dry ledge, rising water, rat warren; handmade kit,
+The rows seeded 2017 to 2019 pin one Sump set piece each on every night (dry ledge, rising water, rat warren; handmade kit,
 ...(three unchanged lines)...
+The last 15 rows are Foundry twins of the Annex rows the Foundry had no row of its own for: the handmade and knife kits
+with both players, then one twin of each Annex row seeded 2002 to 2016, with the same kit, player, memory start and
+carry, `days`, `intel` and `game`. Only the area and the seed differ (1092 careful and 1091 pushing for the plain rows,
+2020 to 2030 for the rest), and they check nothing of their own: the Annex rows already check memory, reputation and
+the map cards. With them every Annex row has a Foundry row set up the same way, so the two areas compare like for like
+(see Foundry against the Annex below).
```

`README.md`, appended at the end of `## Balance against the original` (after the non-lethal paragraph, before `## Differences from the original`):

```markdown
### Foundry against the Annex

Compare the two areas row by row, not by averaging each area's rows. The Annex has 20 rows, five of them with the
random player (about 76% knocked out) and seven with weak kits (handmade, knife, `pack_baton`; 11 to 51%); before the
Foundry twins the Foundry had 7 rows, one random and no weak kit, so its plain average (36.4% KO) sat below the Annex's
(39.1%) although it knocks out more players in every set-up both areas had. Over the 20 Annex rows and their 20 Foundry
twins, at 4000 runs per row:

| Matched rows | Annex KO | Foundry KO | Annex clear | Foundry clear |
|---|---|---|---|---|
| All 20 pairs | 39.1 | 43.0 | 23.4 | 20.3 |
| The 9 plain pairs (no memory, `days`, `intel` or `game`) | 32.0 | 37.0 | 25.5 | 22.1 |

The Foundry knocks out 3.9 points more and clears 3.1 points less. Per pair it knocks out more in all 20, by 0.1 (the
day-14 random row) to 8.6 (handmade, careful).
```

Full unified diff: `<scratch>/sprint/it4/plan-dryrun/planned.diff`.

**Rationale:** whole-file copy of a dry-run-verified file is byte-exact and avoids anchor drift; both are CRLF like the worktree, so `git diff` shows only the real lines. README numbers come from the 4000-run matched output (the section's stated run count).

**Verification:** V2, V3, V4.

**If this fails:** `git -C "<work-root>" checkout -- sim.json README.md`; if `base-ok` was missing, stop: the files moved since `c506bac`, the plan is stale.

---

### Step 2: Gates and matched comparison

**Objective:** lint, both sims, `matched.py` at both run counts, byte comparison with the dry run.
**Confidence:** High
**Depends on:** Step 1
**Verify-Projex:** Encouraged

Git Bash, strictly sequential (each sim waits for the previous):

```bash
cd "<ef>"
W="<work-root>"; O="<scratch>/sprint/it4"; P="$O/plan-dryrun"; R="<scratch>/sprint/it3/fix"
win() { cygpath -w "$1"; }
mkdir -p "$O"
dotnet run -c Release --no-build --project tools/EfSim -- lint "$W" --strict > "$O/NER-lint.txt" 2>&1; echo "lint exit $?"
dotnet run -c Release --no-build --project tools/EfSim -- run "$W" --digest --tally > "$O/NER-run2000.txt" 2>&1; echo "run2000 exit $?"
dotnet run -c Release --no-build --project tools/EfSim -- run "$W" --runs 4000 --digest --tally > "$O/NER-run4000.txt" 2>&1; echo "run4000 exit $?"
python "$(win "$P/matched.py")" "$(win "$W/sim.json")" "$(win "$O/NER-run2000.txt")" "$(win "$R/NER-run.txt")" "$(win "$R/NER-digest.txt")" > "$O/matched2000.txt"; echo "matched2000 exit $?"
python "$(win "$P/matched.py")" "$(win "$W/sim.json")" "$(win "$O/NER-run4000.txt")" "$(win "$R/NER-run4000.txt")" > "$O/matched4000.txt"; echo "matched4000 exit $?"
for f in NER-run2000.txt NER-run4000.txt matched2000.txt matched4000.txt; do cmp "$O/$f" "$P/$f" && echo "$f identical"; done
```

Note: `lint` takes the pack folder before `--strict` (`lint --strict <pack>` is a usage error, exit 2). Note `<ef>` on the `cd` line: the `dotnet run` paths are relative to it.

**Verification:** V1, V5–V9.

**If this fails:** gate FAIL (`matched… exit 1` with `gate: … FAIL`) → stop, record numbers, report to the orchestrator; do not tune. Byte mismatch with the dry run → stop and report the first differing line (`cmp` output) — likely a different EfSim binary or a file not equal to the planned one. `exit 2` from `matched.py` → its `ERROR` line names the broken pair/count.

---

### Step 3: Commit + patch document

**Objective:** land the code commit on the sprint branch; record evidence.
**Confidence:** High
**Depends on:** Step 2 all green

Write the commit message to `<scratch>/sprint/it4/msg1.txt`:

```text
test(sim): add Foundry twins of the Annex rows

Fifteen appended Foundry rows give every Annex row a Foundry row with the
same kit, player, memory start and carry, days, intel and game, so the two
areas compare like for like. Existing rows, seeds and digest lines are
unchanged and no area data moves. The README names the rows and adds a
matched comparison: over 20 pairs at 4000 runs the Foundry knocks out 3.9
points more than the Annex.
```

```bash
{projex-scripts}/stage-n-commit.sh "<work-root>" - "--message-file <scratch>/sprint/it4/msg1.txt" "--trailer Projex: {patch-doc-stem}" "--trailer Co-Authored-By: Claude <model> <noreply@anthropic.com>" sim.json README.md
```

(Use the executing model's own attribution line from its system reminder.) Then write the patch doc `{yymmddhhmm}-foundry-matched-rows-patch.md` in `<work-root>/.projex/` per patch-projex: Parent `2611150100-foundry-matched-rows-plan.md`, the `> **Sprint:**` stamp, the pairing table (copy § Pairing), `matched2000.txt` and `matched4000.txt` verbatim, gate lines, evidence paths under `<scratch>/sprint/it4/`; commit it separately with `stage-n-commit.sh` (message body required). Mark this plan `Complete` per patch-projex.

**Verification:** V10.

**If this fails:** lint note from the commit hook → fix the message text, never bypass. After a bad commit: `git -C "<work-root>" revert --no-edit <code-commit>` (no amend).

---

## Verification Plan

### Deterministic Suite

Git Bash. `W=<work-root>`, `O=<scratch>/sprint/it4`, `P=$O/plan-dryrun`.

| ID | Covers | Command | Expected | Catches |
|---|---|---|---|---|
| V1 | Assumption (EF) | `git -C "<ef>" log -1 --format=%h; git -C "<ef>" status --porcelain -- src tools` | `a985df6`, empty (untracked `.projex` files elsewhere in EF are not ours; ignore) | Wrong/stale EfSim |
| V2 | Crit 1–2 | `for f in sim.json README.md; do cmp "$W/$f" "$P/pack/$f" && echo "$f ok"; done` | `sim.json ok`, `README.md ok` | Hand edits, partial copy, EOL conversion |
| V3 | Crit 3 | `git -C "$W" diff --name-only HEAD~1 HEAD` (after the code commit) | `README.md`, `sim.json` only | Stray files |
| V4 | Crit 1 | `git -C "$W" show c506bac:sim.json \| sed 's/$/\r/' \| head -n 270 \| cmp - <(head -n 270 "$W/sim.json") && echo rows-0-40-unchanged` | `rows-0-40-unchanged` (line 271 = `runs[41]` + comma) | Edited existing rows |
| V5 | Crit 4 | `cat "$O/NER-lint.txt"`; `grep -c "all checks passed" "$O/NER-run2000.txt" "$O/NER-run4000.txt"` | `0 error(s), 0 warning(s)`; `1` each; all three exits 0 | Broken rows |
| V6 | Crit 5 | `head -2 "$O/matched2000.txt"; head -1 "$O/matched4000.txt"` | `existing table rows identical: 42/42`, `existing digest lines identical: 42/42`; `existing table rows identical: 42/42` | Play change, reseeding |
| V7 | Crit 6 | `grep '^gate' "$O/matched2000.txt" "$O/matched4000.txt"` | `+3.98 pp … PASS` and `+3.88 pp … PASS` | Gate miss |
| V8 | Crit 7 | `cd "$O"; sha256sum NER-run2000.txt NER-run4000.txt matched2000.txt matched4000.txt` | hashes in § Expected Results | Non-reproducible run |
| V9 | Crit 4 | `diff <(grep '^WARN' "<scratch>/sprint/it3/fix/NER-run.txt") <(grep '^WARN' "$O/NER-run2000.txt") && echo warn-same` | `warn-same` | Silent sim behaviour drift |
| V10 | Crit 8 | `grep -c 'gate: matched' <work-root>/.projex/*-foundry-matched-rows-patch.md` | ≥ 2 | Patch doc missing numbers |

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| README new text reads correctly in context (seed ranges, subsection placement) | Crit 2 | Prose quality; V2 only proves equality with the planned text |
| Pairing rationale holds (no faked pair) | § Pairing | Design reading of area semantics; `matched.py` only proves config identity |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| 1 | V2, V4 | planned `sim.json`, rows 0–40 untouched |
| 2 | V2 | planned README |
| 3 | V3 | two files |
| 4 | V5, V9 | lint 0/0, both sims pass, WARN same |
| 5 | V6 | 42/42 ×3 |
| 6 | V7 | PASS at both counts |
| 7 | V8 | hashes match |
| 8 | V10 | patch doc has both gate lines |

---

## Expected Results (planner dry run; executor must reproduce exactly, V8)

Dry run: `git archive c506bac` → `<scratch>/sprint/it4/plan-dryrun/pack/`, planned edits applied there, EF `a985df6`, `--no-build`.

sha256 (dry-run files, `<scratch>/sprint/it4/plan-dryrun/`):

```text
1e5e8ba9f3f3dc882fc85e28a47139629e571ac41b727a51e5450e0d5179539d  NER-run2000.txt
23f32e43b6649b7f3cc7ed74c33d5364d431f567a2ee5d0fe9065749f47c187d  NER-run4000.txt
4b8b72acc430d53269a6bb0ea492b99335bdf3491dd231f6d6ed7b12724e429f  matched2000.txt
4859924cf1bbd4f2fbd856d765e14e52467e7e2faac1c3ed1873c9bcfaa244b7  matched4000.txt
93e4894c613456f423ee180af43596990814a7839d72c6b101bd9618551e7314  matched.py
d13b8546f19f338cb04a6ac9def26f28e4c49418640e0b27f47cc2814e43efbe  pack/sim.json (CRLF)
6f0d14d2fe34ebec8dbb453b018049f53dc0d3f0a975191bc4305cb5bc83dd4c  pack/README.md (CRLF)
```

Matched set (Foundry − Annex):

| Runs/row | Annex clr | Annex KO | Foundry clr | Foundry KO | Δ clr | Δ KO | Gate (≥ +3.0) |
|---|---|---|---|---|---|---|---|
| 2000 | 23.58 | 39.02 | 20.48 | 43.00 | −3.11 | **+3.98** | PASS |
| 4000 | 23.42 | 39.07 | 20.33 | 42.95 | −3.09 | **+3.88** | PASS |
| 2000, 9 plain pairs (info) | 25.97 | 31.96 | 22.57 | 37.08 | −3.40 | +5.12 | — |
| 4000, 9 plain pairs (info) | 25.54 | 32.01 | 22.11 | 36.99 | −3.43 | +4.98 | — |

Annex matched means equal the Annex area means (all 20 Annex rows are paired), cross-checking the nav's 39.02 / 39.07.

Per pair, KO gap (2000 / 4000): `1↔2` +2.5/+2.5 · `5↔42` +10.6/+8.6 · `6↔8` +3.0/+4.3 · `7↔9` +2.9/+2.7 · `11↔43` +7.5/+6.1 · `15↔44` +2.7/+3.8 · `16↔18` +6.3/+6.0 · `17↔19` +5.9/+5.5 · `21↔45` +4.7/+5.3 · `24↔46` +4.8/+4.4 · `25↔47` +4.7/+5.1 · `27↔48` +2.2/+2.2 · `28↔49` +3.5/+4.2 · `29↔50` +1.9/+2.0 · `30↔51` +1.6/+2.0 · `31↔52` +4.4/+3.7 · `32↔53` +3.7/+4.1 · `35↔54` +3.8/+3.2 · `37↔55` +0.2/+0.1 · `38↔56` +2.6/+1.9. All 20 positive at both counts. Full lines: `matched2000.txt`, `matched4000.txt`.

Tally of new rows, 2000 runs (fights / kills / found_items / credits_found, information): `42` 1.98/1.66/5.37/70.42 · `43` 1.13/0.21/2.88/13.66 · `44` 2.33/1.80/5.91/86.65 · `45` 1.28/0.41/3.59/20.46 · `46` 3.22/3.47/10.06/555.29 · `47` 2.85/3.15/9.15/398.41 · `48` 2.12/0.24/1.67/20.69 · `49` 1.27/0.23/3.44/18.48 · `50` 1.48/0.46/4.23/47.60 · `51` 1.48/0.68/4.37/47.00 · `52` 2.85/3.46/8.86/429.68 · `53` 2.73/3.15/8.95/454.24 · `54` 2.12/0.22/1.67/23.38 · `55` 2.10/0.24/1.68/24.37 · `56` 2.21/0.24/1.68/20.75.

Other: `lint --strict` 0/0; both sims exit 0, `all checks passed`; WARN lines identical to `it3/fix` (20 "never picked" lines); `matched.py` reruns byte-identical (checked twice at each count).

---

## Rollback Plan

1. Before commit: `git -C "<work-root>" checkout -- sim.json README.md`.
2. After commit: `git -C "<work-root>" revert --no-edit <code-commit>` (no amend; the hook blocks it). Report to the orchestrator.

---

## Notes

### Risks

- **Thin margin:** +3.98 / +3.88 vs bar 3.0 (≈0.9 pp). Same-config seed spread is up to ~2 pp per row (proposal § Why ±3 pp), but the mean over 20 pairs is far tighter; both run counts agree. Any future Foundry/Annex change can cross the bar — rerun `matched.py`.
- **Pair `runs[32]↔[53]`:** the Annex gets a security card the Foundry cannot (empty pool). Dropping the pair would change the 4000-run gap to +3.87 (19 pairs); it does not decide the gate.
- **Pair `runs[37]↔[55]`** is near-identical (+0.1): day-14 budget row, random bot, as expected for an ~77% KO config.
- **EfSim binary drift:** byte checks (V8) catch it; stop rather than accept new numbers.

### Split Decision

No split — single scope (pack `sim.json` + README), 3 steps, well under the size budget.

### Open Questions

- [x] Exclusions: none (§ Pairing).
- [x] `expect` on new rows: none (§ Pairing).

---

## Appendix: `matched.py` (verbatim; sha256 `93e4894c…7314`)

```python
# Usage: python matched.py <sim.json> <run --digest --tally output> [<ref table output> [<ref digest lines>]]
# Matched-set comparison of the Foundry against the Annex: every Annex row is paired with one Foundry row of the same
# config (kit, bot, runs, memory start/carry, days, intel, game; only area, seed and expect blocks may differ), or
# listed in EXCLUDED with a reason. Prints per-pair cleared/KO and gaps (Foundry - Annex), the matched-set means, the
# plain-config subset (information) and the appended rows' tally (information).
# With ref files: checks the first len(ref) table rows (and digest lines) are byte-identical to the reference.
# Exit 0: gate met and refs identical | 1: KO gap < 3.0 pp or a ref line differs | 2: structural error.
import json
import sys

PAIRS = [  # (Annex row, Foundry row)
    (1, 2), (5, 42), (6, 8), (7, 9), (11, 43), (15, 44), (16, 18), (17, 19), (21, 45),
    (24, 46), (25, 47), (27, 48), (28, 49), (29, 50), (30, 51), (31, 52), (32, 53), (35, 54), (37, 55), (38, 56),
]
EXCLUDED = {}  # Annex row -> reason; none: every Annex set-up means the same in the Foundry
GATE_PP = 3.0
FIRST_NEW = 42  # rows from here on are the appended Foundry rows
SAME_EXCEPT = ("area", "seed", "expect")


def die(msg):
    print("ERROR " + msg)
    sys.exit(2)


def config(row):
    c = {k: v for k, v in row.items() if k not in SAME_EXCEPT}
    if "memory" in c:
        c["memory"] = {k: v for k, v in c["memory"].items() if k != "expect"}
        if not c["memory"]:
            del c["memory"]
    return c


def plain(row):
    return not any(k in row for k in ("memory", "days", "intel", "game"))


def label(row):
    kit = row["kit"] if isinstance(row["kit"], str) else "+".join(row["kit"])
    flags = [k for k in ("memory", "days", "intel", "game") if k in row]
    return f"{kit} {row['bot']}" + (" [" + ",".join(flags) + "]" if flags else "")


args = sys.argv[1:]
if len(args) not in (2, 3, 4):
    die("usage: matched.py <sim.json> <output> [<ref table> [<ref digest>]]")
sim = json.load(open(args[0], encoding="utf-8"))["runs"]
out = open(args[1], encoding="utf-8").read().splitlines()

tally_head = "tally: mean of run.NAME at run end"
if tally_head not in out:
    die("no tally block (run with --digest --tally)")
cut = out.index(tally_head)
table = [l for l in out[:cut] if l.startswith("ne_")]
digest = [l for l in out[:cut] if l.startswith("digest runs[")]
if len(table) != len(sim) or len(digest) != len(sim):
    die(f"rows: sim.json {len(sim)}, table {len(table)}, digest {len(digest)}")
names = out[cut + 1].split()[5:]
tally = {}
for l in out[cut + 2:]:
    if l.startswith("runs["):
        f = l.split()
        tally[int(f[0][5:-1])] = dict(zip(names, f[-len(names):]))

rows = []
for i, (l, r) in enumerate(zip(table, sim)):
    f = l.split()
    if f[0] != r["area"] or not digest[i].startswith(f"digest runs[{i}] {r['area']} "):
        die(f"runs[{i}] area mismatch")
    rows.append({"n": int(f[-4]), "clr": float(f[-3].rstrip("%")), "ko": float(f[-2].rstrip("%"))})

annex = [i for i, r in enumerate(sim) if r["area"] == "ne_annex"]
paired = [a for a, _ in PAIRS]
if sorted(paired + list(EXCLUDED)) != annex:
    die(f"Annex rows not covered exactly once: annex {annex}, paired {sorted(paired)}, excluded {sorted(EXCLUDED)}")
if len({f for _, f in PAIRS}) != len(PAIRS):
    die("a Foundry row is paired twice")
for a, f in PAIRS:
    if sim[f]["area"] != "ne_foundry":
        die(f"runs[{f}] is not a Foundry row")
    if config(sim[a]) != config(sim[f]):
        die(f"runs[{a}] and runs[{f}] differ beyond area/seed/expect")

ret = 0
if len(args) >= 3:
    ref_t = [l for l in open(args[2], encoding="utf-8").read().splitlines() if l.startswith("ne_")]
    ref_d = [] if len(args) == 3 else [l for l in open(args[3], encoding="utf-8").read().splitlines() if l.startswith("digest runs[")]
    same_t = sum(a == b for a, b in zip(ref_t, table))
    print(f"existing table rows identical: {same_t}/{len(ref_t)}")
    if ref_d:
        same_d = sum(a == b for a, b in zip(ref_d, digest))
        print(f"existing digest lines identical: {same_d}/{len(ref_d)}")
    else:
        same_d = 0
    if same_t != len(ref_t) or same_d != len(ref_d):
        ret = 1
    print()

runs = sorted({rows[i]["n"] for p in PAIRS for i in p})
print(f"matched pairs: {len(PAIRS)}, excluded Annex rows: {len(EXCLUDED)}, runs per row: {','.join(map(str, runs))}")
print(f"{'annex':9}{'foundry':9}{'config':52}{'A clr':>7}{'A KO':>7}{'F clr':>7}{'F KO':>7}{'d clr':>8}{'d KO':>7}")
for a, f in PAIRS:
    A, F = rows[a], rows[f]
    print(f"{'runs[' + str(a) + ']':9}{'runs[' + str(f) + ']':9}{label(sim[a]):52}"
          f"{A['clr']:7.1f}{A['ko']:7.1f}{F['clr']:7.1f}{F['ko']:7.1f}{F['clr'] - A['clr']:+8.1f}{F['ko'] - A['ko']:+7.1f}")
for a, why in sorted(EXCLUDED.items()):
    print(f"excluded runs[{a}] {label(sim[a])}: {why}")


def means(pairs, name):
    n = len(pairs)
    ac = sum(rows[a]["clr"] for a, _ in pairs) / n
    ak = sum(rows[a]["ko"] for a, _ in pairs) / n
    fc = sum(rows[f]["clr"] for _, f in pairs) / n
    fk = sum(rows[f]["ko"] for _, f in pairs) / n
    print(f"{name} ({n} pairs): Annex cleared {ac:.2f} KO {ak:.2f} | Foundry cleared {fc:.2f} KO {fk:.2f}"
          f" | gap cleared {fc - ac:+.2f} KO {fk - ak:+.2f}")
    return fk - ak


print()
gap = means(PAIRS, "matched set")
means([p for p in PAIRS if plain(sim[p[0]])], "plain configs (information)")
ok = round(gap, 2) >= GATE_PP
print(f"gate: matched Foundry KO - Annex KO = {gap:+.2f} pp, bar +{GATE_PP:.1f}: {'PASS' if ok else 'FAIL'}")
if not ok:
    ret = max(ret, 1)

new = [f for _, f in PAIRS if f >= FIRST_NEW]
if new and all(f in tally for f in new):
    print()
    print("tally of appended Foundry rows (information): " + " ".join(names))
    for f in new:
        print(f"runs[{f}] {label(sim[f]):52}" + " ".join(f"{tally[f][k]:>{max(len(k), 8)}}" for k in names))
sys.exit(ret)
```
