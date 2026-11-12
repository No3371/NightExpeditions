# Audit: Night Ledger carried totals and boss "again" lines

> **Status:** Complete (Accept with Conditions)
> **Author:** Claude Sonnet 5.5 (audit step, sprint iteration 2)
> **Parent:** 2611122354-night-ledger-totals-patch.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 2
> **Audit Date:** 2026-11-13 | **Work Period:** 2026-11-12
> **Subject:** code commit `301e974` (plan 2611122348-night-ledger-totals-plan.md, patch 2611122354-night-ledger-totals-patch.md) at sprint HEAD `1dc3bce`
> **Related Projex:** 2611122348-night-ledger-totals-plan.md | 2611122354-night-ledger-totals-patch.md | 2611122249-night-ledger-sprint.md

---

## Audit Summary

**Claim:** `run_end` adds the four `run.ledger_*` counters into `memory.ledger_*` on every ending; `ledger_boss` gains four "again" cases (en + zh) reading the totals; two carried-memory rows appended to `sim.json`; README gets a Ledger section. Text and memory only, no balance change.

**Verdict:** Verified (three Low findings, no blocker)

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. Three of four "again" lines claim nights ("Night after night", "on other nights too", "as on nights before") but the threshold counts acts, so one earlier night can satisfy it. Low.
2. `rules.json` ledger comment still says counters are "read back only by these three lines"; `run_end` now reads them too. Low.
3. Row 24 mins for mercy, greed, debts (5) are weak against a one-counter `set` typo. Low.

**Gate environment note:** the framework working tree (`main` @ `06308ba` plus uncommitted edits) does not build EfSim: `KitBridge.cs(8,35): error CS0535: 'KitBridge' does not implement interface member 'IBridge.Reputation(string, double)'`. Gates below ran from a `git archive 06308ba` export in scratch (framework untouched). Anything that runs gates before that framework edit lands, including the proposed reputation settlement, needs the same workaround or the edit finished.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| C1: 4 `add`s in `run_end`, outside the outcome `cond`, after `ledger_log` | `kit.json` `night.on.run_end` lines 210-217 | ✓ | grep: the only `memory.` writes in the pack are those four |
| C2: 4 "again" cases, each directly above its per-run case | `rules.json` `ledger_boss` lines 253-261 | ✓ | order mixed, greed_again, greed, mercy_again, mercy, debts_again, debts, noise_again, noise |
| C3: 4 keys in en + zh | `en.csv`/`zh.csv` lines 849-852 | ✓ | lint compares locales, 0/0; Chinese written; en.csv and README pure ASCII (grep for non-ASCII empty) |
| C4: 25 rows, 24-25 new, 1-23 byte-identical | `git show 301e974 -- sim.json`: only `},`-comma change on row 23 plus two added rows | ✓ | row 23 gained a trailing comma, content unchanged |
| C5: lint strict 0/0 | fresh run: `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`, exit 0 | ✓ | |
| C6: sim 4000 passes | fresh run: `all checks passed`, exit 0, packing 6/0, loot 2/0 | ✓ | |
| C7: first 23 `^ne_` rows vs baseline | `cmp` of first 23 `^ne_` lines vs `ner-ledger-baseline-4000.txt`: identical; WARN set identical | ✓ | new rows: sump random 20.3% / annex smg-5med greedy 51.6% |
| C8: README section, Testing note, Differences bullet | README lines 24-52, 68-69, 112 | ✓ | accuracy checked below |
| C9: no randomness in added lines | diff read: no `dice(`, `chance`, `variants`, `random`, `roll` in added `ExpeditionFramework/` lines | ✓ | |
| "Rows prove carrying" | mutation runs below | ✓ | |

---

## Objective Verification

### Iteration objective (nav Current Position, piece 2 carried totals + piece 4 ledger README part)

**Evidence:** `301e974` diff, fresh gates, mutation runs.
- Actual: totals written at every ending (KO included, `run_end` runs outside the `cond`); boss intro reads earlier-nights memory only (write is after the boss), so tonight cannot satisfy the history clause by itself; sim rows carry; README documents counters, read sites and totals.
- Missing: nothing in scope. Rival (piece 3) and its README part are out of scope.
- Quality: High.

**Verification:** ✓ Verified

---

## Code/Implementation Inspection

### `kit.json` `night.on.run_end`

**Claimed:** four adds, every ending. **Actual:** matches. The adds follow `ledger_log`, so the log reads tonight-only counters. Quality: High.

**Issues Found:** none.

### `rules.json` `ledger_boss`

**Actual:** conditions as planned. Each "again" case needs its per-run case plus the memory threshold (greed 6, mercy 2, debts 2, noise 24), so it only ever upgrades tonight's own line.

**Ranking review (player view):** sensible. Mixed stays on top with no "again" form, so a veteran who both spared and grabbed still gets the mixed line (README says so). Cross-counter cases are decided by tonight: a night with mercy 1 and old debts history shows plain mercy, not debts_again. That is the stated design ("tonight's own line"), not a defect. Mercy "again" fires on the third act at the earliest and stays true after.

**Issues Found:** the comment above `ledger_boss`'s parent block (see Source Hygiene) is stale. Low.

### `sim.json` rows 24-25

See Testing Validation.

---

## Testing Validation

**Execution:** lint 0/0 and sim 4000 `all checks passed`, fresh, from the 06308ba export. First 23 `^ne_` rows identical to baseline.

**Mutation check** (scratch copies of the pack, sim `--runs 600`, framework export unchanged):

| Mutant | Result |
|--------|--------|
| all four `add` → `set` of `run.ledger_*` | row 24 and row 25 both FAIL (e.g. noise got 6, wants 500 / 120) |
| only `memory.ledger_mercy` `add` → `set` | row 24 and row 25 both FAIL on mercy (got 0) |
| zero the four totals before the adds (reset each night) | row 24 and row 25 both FAIL |

So the rows do prove carrying: they fail for a `set` and for a reset each night. Complementary: a mutant that drops the adds entirely is caught by row 24 only (row 25's min equals its start, so it passes untouched). Row 25 is the `set`/reset trap; row 24 is the missing-`add` trap.

**Missing:** no check that all four "again" keys actually play in row 25 (ef-sim exposes no text-seen coverage). The plan says all four fire; by construction (start totals at 5x thresholds, greedy bot, tonight's per-run case holding) they do whenever the per-run case holds, but it is unobserved.

**Quality Issues:** row 24 mins mercy/greed/debts = 5 are weak. A one-counter `set` typo passes if the last night's count happens to be ≥ 5 (observed 0 in the mutant, so unlikely but not impossible). Low.

---

## Documentation Audit

**Completeness:** Complete for this iteration. **Accuracy:** matches JSON. **Examples work:** yes.

README "Ledger of the Night" checked line by line against the JSON:
- Counter table: mercy = `surrender.spare`, `stranger.give`, `stranger.food`, `standoff.feed`, `standoff.hand_back` ✓; greed = `surrender.finish`, `stranger.rob`, `peddler.rob`, paid `slots.pull10/25/50` (free ticket not counted), `search` with `val.heavy_bag` ✓; noise = `effects.alarm` adds `max(0, arg.n)`, never refunded ✓; debts = `standoff.bribe`, `standoff.smokes`, `claimant`, hand_back settles one (`max(0, debts - 1)`) ✓.
- Read-back order and thresholds: boss intro mixed (mercy ≥ 1 and greed ≥ 3), greed ≥ 3, mercy ≥ 1, debts ≥ 1, noise ≥ 8 and alarm < 8 ✓; final room and night log "same order, noise 12 or more, quiet ≤ 3, even" ✓ (final: mixed, greed, mercy, debts, noise ≥ 12, quiet, even; log adds the KO case first and `!run.outcome_knocked_out` on quiet) ✓.
- Across nights: all four adds, KO included ✓; "only grow" ✓ (counters never negative; `max(0, …)` on noise and debts); "a new game starts from none" ✓ (framework README § Memory: every save has its own); thresholds greed 6, mercy 2, debts 2, noise 24 ✓; "third act of mercy is the earliest" ✓; "Mixed nights keep their own line" ✓; quoted mercy line is verbatim ✓.
- Testing note and Differences bullet ✓.

Minor wording: "Noise (8 or more, unless the boss already heard you coming)" ✓ matches `run.alarm < 8`.

---

## Source Hygiene

**Scope:** Diff only (`git show 301e974 -- . ':(exclude,glob)**/.projex/**'`).

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| 3 (present tense, accuracy) | `rules.json` comment above `ledger_boss` (the "The night's ledger." block, unchanged line) | "read back only by these three lines" | Low |

The line predates this commit but became false with it: the counters are now also read by `run_end` in `kit.json` to feed the totals. The added lines in the same block are accurate.

**Rule 6 gaps:** none. The `kit.json` comment names the rejected alternative (skipping knocked-out nights wipes the worst ones); the `rules.json` comment names the rejected ranking (an "again" case first lets one old counter drown out tonight).
**Rule 6 vacuity:** none.
**Rules 1, 2, 4, 5:** no projex ID, filename, line number, step label or banner in any added comment.

**Rationale promotion:** README "Across nights" and Differences bullet carry the totals rationale; the patch doc's Rationale promoted line is supported by the diff.

**Commit composition** (informational): 1 landed code commit checked: typed subject (`feat(ledger):`, matches diff) 1/1 | `Projex:` trailer 1/1 (`2611122354-night-ledger-totals-patch`). Doc-only commits exempt.
**Violations:** None.

**Trailer survival on `master`:** 0/2 commits (`1aa988e`, `e7fad77`), both pre-convention (initial import and sprint start). Not a dead channel: sprint commits carry the trailer 4/4 where required. Re-check after the sprint lands.

---

## Gap Analysis

### Promised But Not Delivered
None.

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| "again" lines claim nights, thresholds count acts | Low | en/zh player text |
| Stale "read back only by these three lines" comment | Low | `rules.json` |
| Row 24 mins weak (5) for three counters | Low | `sim.json` |
| zh greed_again "只剩 {0} 还没拿下" reads as taking the boss itself | Low | zh text |
| Framework working tree does not build EfSim | Info (outside this repo) | gates for the next iteration |

### Unhandled Edge Cases
- One earlier night with 2 debts, or 6 greed (heavy-bag searches add per search, three paid slot pulls plus a rob and a finish), satisfies the history clause. The "again" lines then say "on other nights" / "night after night". Impact: slightly wrong claim on the second night.
- Mercy total counts feeding animals, helping the stranger and handing back, but the mercy_again line says "let someone walk away". Same looseness the per-run mercy line already has (iteration 1, accepted); not new.

---

## Quality Assessment

### Completeness: High
**Strengths:** every success criterion met and re-run. **Gaps:** none in scope.

### Correctness: High
**Works:** write timing (boss reads earlier nights only): Yes. KO nights counted: Yes. Ranking: Yes. Carry rows fail on `set`/reset: Yes.
**Bugs:** none.

### Code Quality: High
**Positive:** minimal diff, rationale comments, no balance touch. **Tech Debt:** none.

### Value Delivered: High
**Intended:** later nights remember earlier ones in boss lines. **Actual:** achieved, text only. **Impact:** User: Positive.

---

## Player and Author Review of the Four "again" Lines

Counts never appear in any line, so no number goes stale on later nights. Reading each as a player:

- **greed_again** en "Night after night you reach for more than you need, and tonight was no different. {0} is all that's left to take." Reads well. Claim risk: "Night after night" can follow a single greedy earlier night (see Edge Cases). zh "一夜又一夜…现在只剩 {0} 还没拿下" is natural but "拿下" (take down / capture) on a boss that may be an animal or machine reads as conquest, where en says "left to take" (loot). Fix: zh "只剩 {0} 身上的东西还没拿" or "{0} 是你唯一还没得手的".
- **mercy_again** en "This isn't the first time you've let someone walk away, or the second. None of it counts for anything with {0}." Good rhythm, true from the third act on, no staleness. zh "这已经不是你第一次、也不是第二次放人走了。可这些在 {0} 面前一文不值。" natural.
- **debts_again** en "You've made deals on other nights too, and not all of them are settled. None of them buy you anything with {0}." Good. "other nights" plural can follow one earlier night with two debts; "not all of them are settled" is accurate since memory holds each night's end-of-night debts net of hand-backs. zh natural.
- **noise_again** en "You were loud earlier tonight, as on nights before. This place has learned the sound of you, and {0} is already facing the door." Good, matches the per-run noise line's callback. 24 noise can come from one earlier loud night, so "nights before" is occasionally plural for one. zh "又闹出了动静，就像之前那些夜晚一样" natural.

Ranking against tonight's lines: sensible, see Code Inspection.

---

## Impact Analysis (reputation settlement, context only)

Nothing here blocks the separately proposed settlement. Things it should know:
- Totals are lifetime sums, never decremented, per save and per pack. A settlement that spends or resets them (`set`/negative `add`) would also silence the "again" lines; choose deliberately, or settle from `run.ledger_*` in `run_end` and leave memory alone.
- Order inside `run_end`: a settlement placed after the four adds sees totals including tonight; the boss line saw earlier nights only. Placed before, it matches the boss line.
- Counters are conduct-wide, not per area or faction: no data says who was wronged. A per-faction rep would need new per-faction counters; a global rep can use these as they are.
- Noise totals accrue ~6 per night on average (row 24 probe) and across all areas; scale any noise-based thresholds accordingly.
- Framework: `reputation` effect and `game.rep.*` exist at `06308ba`, but the framework working tree has uncommitted edits that leave EfSim unbuildable (`IBridge.Reputation` not implemented by `KitBridge`). That must land or be reverted before the next iteration's gates can run against the working tree.

---

## Findings

### Critical (Must Address)
None.

### Significant (Should Address)
None.

### Minor (Nice to Fix)
- **"Again" lines overclaim plural nights** — `Localization/en.csv` and `Localization/zh.csv` lines 849 (greed), 851 (debts), 852 (noise) → soften to history of acts: greed "You've reached for more than you need before, and tonight was no different."; debts "You've made deals before too, and not all of them are settled."; noise "You were loud earlier tonight, as you have been before." and matching zh (一夜又一夜 → 以前你也总是…; 别的夜里 → 以前; 之前那些夜晚 → 以前). Or raise thresholds so one night cannot reach them (not recommended: changes tuning).
- **Stale comment** — `ExpeditionFramework/rules.json` ledger comment block (lines 242-245) "read back only by these three lines" → "read back by these three lines and added into the carried totals by run_end".
- **Row 24 mins weak** — `sim.json` row 24 (`ne_sump` random bot, seed 2001) `ledger_mercy`/`ledger_greed`/`ledger_debts` min 5 → raise to about 20 (probe: mercy 17, greed 19, debts 67 at 300 runs; 2000 runs give ~100+), keeping ≥ 150-run safety.
- **zh greed_again wording** — `Localization/zh.csv` line 849: "现在只剩 {0} 还没拿下" → "{0} 身上的东西，是你今晚还没拿到的。" (or similar loot-framed phrasing).
- **Unobserved firing** — all four "again" lines firing in row 25 is by construction, not output. Accept, or have the framework expose text-seen coverage later.

### Positive
- Mutation-tested carry rows catch `set`, a one-counter `set`, and a per-night reset.
- Existing 23 rows byte-identical; balance untouched.
- README matches the JSON exactly, including iteration 1's counters and thresholds.

---

## Recommendations

**Immediate:** none required before iteration 3.
**Future:** fold the Minor fixes into the next patch when convenient (text only, no gate impact beyond lint zh/en parity).
**Process:** the framework working tree should build before sprint gates are run against it; note the export-of-HEAD workaround in the sprint facts.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:**
- Completeness: High
- Correctness: High
- Quality: High
- Value: High

**Conditions** (non-blocking, may ride with the next patch):
- [x] Soften the three plural-night claims (or accept them as is) — done, 2611130007-night-ledger-audit-polish-patch.md
- [x] Fix the stale `rules.json` comment — done, same patch
- [x] Tighten row 24 mins — done (5 → 20), same patch; zh greed wording also fixed; unobserved-firing finding accepted as is

**Sign-off:** Yes — all success criteria hold under fresh gates; findings are Low text and test-strength polish.
