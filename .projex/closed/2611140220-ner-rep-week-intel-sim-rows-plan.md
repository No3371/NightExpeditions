# NER: Reputation, Week and Intel Sim Rows + README Fixes

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan step)
> **Parent:** 2611140152-ef-ner-next-steps-proposal.md
> **Completed:** 2026-11-14
> **Walkthrough:** 2611140220-ner-rep-week-intel-sim-rows-walkthrough.md
> **Log:** 2611140220-ner-rep-week-intel-sim-rows-log.md
> **Source:** 2611140152-ef-ner-next-steps-proposal.md (Track A "NER follow-up" + Track F, NER part). Order "verify first" confirmed by the human 2026-11-14.
> **Related Projex:** 2611140220-ef-sim-reach-and-item-guard-plan.md (EF `.projex/`, **Requires** — merged into EF `main` first) | 2611140132-ef-ner-capability-boundaries-explore.md | 2611132234-night-reputation-reads-walkthrough.md (scratch-copy checks this turns into rows)
> **Worktree:** Yes

---

## Summary

Turns NER's hand-run scratch-copy checks (reputation bands, map/intel cards, week rollover, one-sign factions) into committed `sim.json` rows using the ef-sim row keys `game`, `days`, `intel`, `expect` from 2611140220-ef-sim-reach-and-item-guard-plan.md, and fixes stale README lines. Pure data + docs; no NER `.json` content, no balance change.

**Scope:** NER `sim.json` (6 appended rows), `README.md` (status line, testing section, balance-table note).
**Estimated Changes:** 2 files.

---

## Objective

### Problem / Gap / Need

- Every committed row plays at rep 0, day 0, no intel → rep-band reads (≥50 / middle / ≤−50), the `word_*` intel cards, the week rollover and budget reset (`kit.json` settle) never run in a committed test.
- README: "It has not been played in the game." (false now); "The last six rows of `sim.json` use memory" (8 rows from seed 2001 on); 7th/8th rows undescribed; describes scratch copies that become rows here.

### Success Criteria

- [ ] SC1 The 31 existing table rows print identically before/after (`--runs 4000`, ef-sim from EF `main` after the EF merge).
- [ ] SC2 `ef-sim run` ends `ef-sim night_expeditions_reborn: all checks passed` (exact pack id as printed by baseline) with 37 table rows.
- [ ] SC3 `ef-sim lint --strict` on NER: 0 problems, 0 warnings.
- [ ] SC4 Each new row's expectations hold as written (no loosening); a failing one stops execution and is reported.
- [ ] SC5 README: status line, row count/descriptions, and testing text match `sim.json`.

### Out of Scope

- Any NER content (`ExpeditionFramework/*.json`, `Localization/`) or `src/` change; NER csproj build (installs into game).
- The stranger's scene-specific bot checks at 80/−80/0 (stay scratch-copy; need a scene-named copy).
- Track C refactor, D, E.

---

## Context

### Current State

- `sim.json`: bridge `game { luck: 50, roll_luck: "coin" }`; 31 rows; rows from seed 2001 (8) use memory; row seed 2005 (Annex, random) expects `rep_week: 0` (stays — rows without `days` still play day 0).
- Intel slots (shared by all three areas, `areas.json`): `boss` (pool `bosses`, chance 50), `rooms` (pool `events`, counts [35,45,20]), `word_security` (when `game.rep.security <= -50`), `word_black` (when `game.rep.black_market >= 50`), `word_lower` (when `game.rep.lower_level >= 50`). Pools: Sump `word_security` [] / `word_black` [peddler] / `word_lower` [stranger]; Annex [patrol] / [peddler] / []; Foundry [] / [peddler] / [].
- Settle (`kit.json`): week = `game.day / 7`; new week zeroes `memory.rep_gain_*`; `rep_settle` per faction; upper level applies only `rep_out > 0`, revolution only `rep_out < 0`; Annex has `turf_security`, Foundry `turf_upper`, Sump `turf_lower`. README: no lower-level gain is booked above 100.
- ef-sim after EF plan: row `game` overlay, `days` (day +1/night from row/bridge `day`, rep carries), `intel` (own random), row `expect` `rep.F` / `rep_exact.F` (end of last night) and `intel.SLOT` (nights with a pick).
- NER `master` @ `eba08d5` or later; untracked `.projex` files from other steps; active branch `projex/sprint/2611122249-night-ledger` → worktree mode.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `sim.json` | run matrix | +6 rows (seeds 2009–2014) |
| `README.md` | pack docs | status line; Testing section rewrite of row paragraph; balance note |

### Dependencies

- **Requires:** 2611140220-ef-sim-reach-and-item-guard-plan.md closed and merged into EF `main` (check: `git -C <ef-root> log main --oneline -5` shows its commit; `grep -c '"days"' <ef-root>/tools/EfSim/SimConfig.cs` ≥ 1).
- **Blocks:** Track C NER refactor acceptance (identical table incl. these rows).

### Constraints

- ef-sim runs from EF `main` checkout (`<ef-root>`, sibling folder `../ExpeditionFramework`), pointed at the NER worktree. Don't edit EF.
- Never stage NER's untracked `.projex` files or anything outside `sim.json`, `README.md`.
- No `dotnet build` of NER.
- Expectations come from design rules (stated per row), never from observed output. If one fails: stop, report the observed value.
- Hook blocks `--amend`, branch deletion, `stash drop`. Trailer `Co-Authored-By: Claude <executing model> <noreply@anthropic.com>`.

### Assumptions

- A-1 `rep_settle` books no lower-level gain when `cur` > 100 (README line "no gain is ever booked above 100"). Verify by reading `rep_settle` (shared effect in `kit.json`/`main.json`) before Step 1; if false, drop R3's `rep_gain_lower: 0` and report.
- A-2 Foundry greedy `smg-5med` clears at least once in 2000 nights (README balance table shows non-zero pushing clear for Foundry). R6's upper-level `min: 1` relies on it.

### Impact Analysis

- **Direct:** `sim.json`, `README.md`.
- **Adjacent:** global `expect.offered` (new rows can only add offers); `--runs` override applies to new rows (expectations are count-independent).
- **Downstream:** Track C "identical table" gate gains 6 rows.

---

## Implementation

### Step 0: Worktree + Baseline

1. Confirm EF dependency (see Dependencies).
2. `{projex-scripts}/projex-worktree.ps1 <repo-root> projex/2611140220-ner-rep-week-intel-sim-rows master` → `<work-root>` (`.projexwt/2611140220-ner-rep-week-intel-sim-rows`).
3. From `<ef-root>`: `dotnet run -c Release --project tools/EfSim -- run <work-root> --runs 4000 > <scratch>/ner-base.txt` — must end `all checks passed` and have 31 `^ne_` lines. Else stop (EF merge changed NER output → EF plan SC1 broken; report).

### Step 1: Rows (sim.json)

**Objective:** Committed rows for rep bands, intel gates, week rollover, one-sign factions.
**Confidence:** Medium (bounds per design; A-1, A-2)
**Depends on:** Step 0

**Files:** `sim.json`

**Changes:** append after the seed-2008 row (add its trailing comma):

```json
    { "area": "ne_annex", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 2009, "intel": true,
      "game": { "rep.security": 80, "rep.black_market": 80 },
      "expect": { "intel.word_security": 0, "intel.word_black": { "min": 1 }, "intel.boss": { "min": 1 }, "intel.rooms": { "min": 1 } } },
    { "area": "ne_annex", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 2010, "intel": true,
      "game": { "rep.security": -80, "rep.black_market": -80 },
      "expect": { "intel.word_security": { "min": 1 }, "intel.word_black": 0 } },
    { "area": "ne_sump", "kit": ["random0", "random1", "random2"], "bot": "random", "runs": 2000, "seed": 2011, "intel": true,
      "game": { "rep.lower_level": 150 },
      "memory": { "carry": true, "expect": { "rep_gain_lower": 0 } },
      "expect": { "intel.word_lower": { "min": 1 } } },
    { "area": "ne_sump", "kit": "handmade", "bot": "careful", "runs": 2000, "seed": 2012, "intel": true,
      "game": { "rep.lower_level": -80 },
      "expect": { "intel.word_lower": 0, "intel.word_black": 0 } },
    { "area": "ne_annex", "kit": ["random0", "random1", "random2"], "bot": "random", "runs": 2000, "seed": 2013, "days": true,
      "game": { "day": 6 },
      "memory": { "carry": true,
                  "expect": { "rep_week": { "min": 1 }, "rep_gain_lower": { "max": 200 }, "rep_gain_security": { "max": 200 }, "rep_gain_black": { "max": 200 }, "rep_gain_upper": 0 } },
      "expect": { "rep_exact.upper_level": 0 } },
    { "area": "ne_foundry", "kit": "smg-5med", "bot": "greedy", "runs": 2000, "seed": 2014, "days": true,
      "memory": { "carry": true, "expect": { "rep_gain_upper": { "max": 200 } } },
      "expect": { "rep_exact.upper_level": { "min": 1 }, "rep_exact.revolution": { "max": 0 } } }
```

**Rationale (per row, design rule → expectation):**
- 2009 Annex security/black +80: `word_security` when false → 0 nights; `word_black` when true, pool [peddler], chance 50 → ≥1; `boss` chance 50, `rooms` counts → ≥1. Also runs the +50 band reads (patrol lax, peddler friendly, DC 5) under the global problem checks.
- 2010 Annex −80: mirror; runs the −50 band reads (patrol hunting, DC 12, peddler cold).
- 2011 Sump lower 150 carried: `word_lower` open, pool [stranger] → ≥1; no gain booked above 100 → `rep_gain_lower` stays 0 (A-1). No `days`: each night starts at 150.
- 2012 Sump lower −80: `word_lower` and `word_black` (bridge black_market 0) gates closed → 0; runs the stranger's away read.
- 2013 week rollover: day 6 → second night is week 1 → `rep_week ≥ 1`; budgets reset weekly and stay ≤ 200; Annex has no upper turf and no clear-for-upper → `rep_gain_upper` 0 and upper rep unchanged (0).
- 2014 Foundry carried: upper level only gains (only `rep_out > 0` branch) and Foundry clears give it → `≥ 1` hundredth (A-2); revolution only loses → `≤ 0`.

**Verification:** V1, V2, V3.
**If this fails:** `git -C <work-root> checkout -- sim.json`. A single failing expectation: do not edit the bound; record observed value, stop, report.

### Step 2: README

**Objective:** Accurate status + testing docs.
**Confidence:** High
**Depends on:** Step 1 passing

**Files:** `README.md`

**Changes:**

1. Line 7 — Before: `Status: 0.1.0. The content loads and plays in the simulator. It has not been played in the game.` After: `Status: 0.1.0. The content loads and plays in the simulator and in the game.`
2. Testing section: replace from "The last six rows of `sim.json` use memory." through "The rows before these start every run with an empty save, so the rival never changes the balance table below." with:

```markdown
The rows from seed 2001 on test memory, reputation and the map cards. The first 23 start every run with an empty save,
reputation 0, day 0 and no map cards, so nothing below changes the balance table.

The first eight carry or seed memory. Sump, carried from empty: the ledger totals grow. Annex, not carried, starting
every night with high totals: the boss's "again" lines come up. Annex in a row from no rival: an enforcer walks away,
Kade comes back, is beaten and sometimes wins or runs, and `memory.rival_soft` stays 0 (a knife-and-gun kit never puts
him down softly). Foundry in a row after you let Kade go once: `memory.rival_spared` stays 1 (a surrender would count
as a second spare). Annex in a row with a random player: the lower level's weekly gain lands (at least 1) and never
passes the budget of 200, security's and the black market's stay within it, the upper level gains nothing, and the
last area is the Annex; the row plays day 0, so its week never turns over. Then three Annex rows with `pack_baton`, a
fictional melee item tagged `non_lethal` with no `stuns`, standing in for another pack's item: careful, Kade is beaten
at least once and `memory.rival_soft` ends at 1; greedy, a soft takedown books security gain (at least 1, at most
200); the finisher bot, which kills what it downs, keeps security's gain within the budget.

The last six use the row keys `game`, `days`, `intel` and `expect` (see the framework's testing docs). Two Annex rows
set security and the black market to 80 and to -80 and roll the map cards: at 80 the black market's card shows and
security's never does, at -80 the other way round, and the boss and rooms forecasts show at least once; both run the
standing reads past 50 either way. A carried Sump row at lower-level 150 shows the lower level's card and never books a
gain (none above 100); a Sump row at -80 shows neither the lower level's nor the black market's card. An Annex row
plays nights in a row from day 6: the week turns over (`memory.rep_week` at least 1), every weekly budget stays within
200, and the upper level never moves. A Foundry row plays nights in a row: the upper level only gains and the
revolution only loses.

The stranger's reads at 80, -80 and 0 are still checked by hand on a scratch copy with a bot whose first rules act
only in the stranger's scene (the copy gives that event its own scene name).
```

3. "## Balance against the original" first line — Before: `Percent of runs, from 4000 simulated runs per row.` After: `Percent of runs, from 4000 simulated runs per row (`--runs 4000`; the rows in `sim.json` default to 2000).`

Executor: before writing paragraph 2, re-read rows 2006–2008 in `sim.json` and the bots `careful`/`greedy`/`finisher` in `sim.json`; if a description above doesn't match them, correct the sentence to match the data (data wins) and note it in the log.

**Verification:** V4, judgment check.
**If this fails:** `git -C <work-root> checkout -- README.md`.

### Step 3: Commit

```powershell
{projex-scripts}\stage-n-commit.ps1 <work-root> "test(sim): rows for reputation bands, map cards and the week turning over" "--trailer Projex: 2611140220-ner-rep-week-intel-sim-rows-plan.md" "--trailer Co-Authored-By: Claude <model> <noreply@anthropic.com>" sim.json README.md
```

Close: before merging into `master`, `git -C <repo-root> status --porcelain -- sim.json README.md` must be empty; else stop and report. Remove nothing but this worktree; leave `projex/sprint/2611122249-night-ledger` alone. Hook may block branch deletion → leave branch, report.

---

## Verification Plan

Commands from `<ef-root>` (EF `main`) in Git Bash; `EFSIM` = `dotnet run -c Release --project tools/EfSim --`; `<wt>` = NER `<work-root>`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | SC2, SC4 | `$EFSIM run <wt> --runs 4000 > <scratch>/ner-after.txt; tail -n 1 <scratch>/ner-after.txt` | exit 0; last line `ef-sim night_expeditions_reborn: all checks passed` (pack id as in baseline) | failing expectation, problems |
| V2 | SC1 | `diff <(grep '^ne_' <scratch>/ner-base.txt) <(grep '^ne_' <scratch>/ner-after.txt \| head -n 31)` ; `grep -c '^ne_' <scratch>/ner-after.txt` | diff exit 0; `37` | balance drift, rows missing |
| V3 | SC3 | `$EFSIM lint <wt> --strict` | exit 0, 0 problems, 0 warnings | sim/pack lint regressions |
| V4 | SC5 | `grep -c "has not been played in the game\|The last six rows" <wt>/README.md` | `0` | stale README |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| README row paragraphs match `sim.json` rows and bots | SC5 | prose vs data |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 | V2 | 31 identical lines |
| SC2 | V1, V2 | passed, 37 rows |
| SC3 | V3 | 0/0 |
| SC4 | V1 | no FAIL lines |
| SC5 | V4 + judgment | no stale text |

---

## Rollback Plan

1. Before close: `{projex-scripts}/projex-abandon.ps1 <repo-root> master projex/2611140220-ner-rep-week-intel-sim-rows --worktree`.
2. After merge: `git -C <repo-root> revert <sha>`.

---

## Notes

### Risks

- A-1 or A-2 fails → report observed values; human/coordinator decides the bound.
- Run time: 37 rows × 4000 runs; run in background if needed.

### Open Questions

- (none)
