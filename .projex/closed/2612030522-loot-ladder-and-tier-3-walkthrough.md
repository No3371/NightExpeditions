# Walkthrough: Loot Ladder and Tier 3 (dormant)

> **Execution Date:** 2026-12-03
> **Completed By:** Claude Opus 5.5 (execute-projex / close-projex subagent, loot orchestration; Step 6 by a do-projex sub-subagent)
> **Source Plan:** 2612030522-loot-ladder-and-tier-3-plan.md
> **Parent:** 2612030522-loot-ladder-and-tier-3-plan.md
> **Log:** 2612030522-loot-ladder-and-tier-3-log.md
> **Duration:** ~1 h 25 min (06:57–08:20 local; most of it four 4000-run sims, run two to four at a time on pack copies)
> **Result:** Success (one 2000-run check fails by luck on row 28; judged at 4000, where everything passes; human decision listed below)

---

## Summary

The ruled loot ladder (L1b) is in: every tier is a generic core (`ne_coreN`, nesting the core below) plus area slices (`ne_tierN` behind `run.area_no`); the Foundry's slice is salvage; `ne_arms` thinned its pistols; the Sump's deeper and boss finds carry water and food 22 / 14; jackpots Annex 450, Foundry 950. A dormant tier 3 (`ne_deep_goods`, `ne_deep_kit`, `ne_core3`, `ne_tier3`) sits behind `run.top_tier`, which no area sets: all 189 rows identical to the ladder step. A committed `tools/loot_worth.py` reproduces the proposal's before-figures and measured the after-figures and the cleared-night model; two tally counters (`finds_rolled`, `deeper_found`) are permanent. Gate **+4.22 → +3.81 pp** at 4000 runs (+4.07 → +3.98 at 2000), ButcherHunt identical, lint unchanged.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| Ladder (Part L, live) | Complete | Weights as planned; news entries (merged after the plan) carried as tier-table slices |
| Tier 3 (Part T, dormant) | Complete | One commit (Step 5), so it reverts on its own; docs keep every tier-3 statement in its own bullet/row |
| Measurement (worth tool + tallies) | Complete | C1 reproduced (±0.2); C7 night deltas inside every band |

---

## Execution Detail

### Step 0: Worktree, build, baseline
**Planned:** worktree, one EF build, 4000-run baseline, lint W0, BH baseline, ef0 copy, rowdiff.py.
**Actual:** as planned on master 12c9338 (news merged: 189 rows). ef-sim built once from a `git archive` of EF `main` 663241461545a18dcbb0889a3257671b3901c9a0 (dc9de33 + a projex doc commit) in the orchestrator's scratch folder, built in place (ef-sim finds the framework four levels above its binary). Added a 2000-run baseline.
**Deviation:** build location (scratch archive, not `<EF>`), per the orchestrator's pin instruction.
**Files Changed:** none in repo (log only).
**Verification:** V1 gate +4.22 (4000), +4.07 (2000); V2 lint 0 errors / 4 warnings (W0 = 4).

### Step 1: Worth tool
**Planned:** `tools/loot_worth.py`, stdlib, VALUES from decompiled factories, TABLE_MEANS = A1, worth/share/night/careful lines, `--check`.
**Actual:** as planned. The `when` evaluator also reads `val.news_*` (an ordinary night: false; `!val.news_*` true); `--check` (c) counts mass per gated entry.
**Deviation:** `val.news_*` support (the news merge put those conditions into `ne_supplies` and the tier tables).
**Files Changed:** `tools/loot_worth.py` created (256 lines).
**Verification:** V3: tier0 Sump 23.0, tier1 Sump 40.3 / Annex 42.4, tier2 Annex 74.9 / Foundry 55.1 (proposal 74.7 / 54.9, inside ±0.3), arms 96.4; night items 274 / 508 / 496 (inside ±3). C1 ✓; A1, A2 ✓.

### Step 2: Instrument find_loot
**Planned:** tier draw into `run.find_tier`, two counters, tally +2 after `dual_seconds`.
**Actual:** as planned; the tally names were appended after `watch_pulled` (now last; 40 → 42 names).
**Files Changed:** `ExpeditionFramework/rules.json` (find_loot), `sim.json` (tally).
**Verification:** V4 189/189 table and digest identical; V5 Foundry/Commissary `deeper_found` 0.00, Sump named mean 0.81, Annex 0.63. C2 ✓.

### Step 3: Jackpots
**Actual:** Annex 600 → 450, Foundry 1000 → 950.
**Files Changed:** `ExpeditionFramework/areas.json` (two vars lines).
**Verification:** V6 table lines moved only on rows 1, 35, 37 (random) and 59, 60 (delver side passages); no Sump/Commissary line. V7 gate +4.18. C3 ✓.

### Step 4: The ladder
**Planned:** `ne_arms` reweight; cores and tiers as specified; `expect.loot` Sump case rewritten, `ne_core2` case added.
**Actual:** as planned, plus the news slices: Sump water twin 30 (`ne_tier0`) / 22 (`ne_tier1`) on `val.news_water`; Foundry scrap/ingot twins 22 / 50 on `val.news_scrap`; `ne_arms` stolen 60 weight 37 on `val.news_evidence` in `ne_tier1` and `ne_tier2`.
**Deviation:** news slices (merged after the plan). Each keeps its old meaning: water and metal still double, evidence arms double the core's arms in tier 1 and keep the evidence night's share in tier 2 (0.120 → 0.121).
**Files Changed:** `ExpeditionFramework/loot.json` (`ne_arms` weights; :698–765 the six core/tier tables), `sim.json` (`expect.loot`).
**Verification:** V8 worth 21.9 / 36.6 / 38.7 / 66.2 / 65.4 / 84.7, shares in band; V9 `check slices: ok`; V10 gate **+3.81**; V11 no Commissary line; V12 careful night Sump −4.1%, Annex −15.8%, Foundry +4.1%, steps ×2.04 / ×1.59; J2 mean |ΔKO| 0.59 pp, four rows beyond 2.5 pp (79, 113, 167, 187; max 3.3), both directions. C4–C7 ✓.

### Step 5: Tier 3, dormant
**Actual:** as planned. A3: `bottled_water_premium` is no liquid container (sealed luxury item), so no `with`.
**Files Changed:** `loot.json` (4 tables after `ne_tier2`), `rules.json` (cap `min(max(2, run.top_tier), …)`, `ne_tier3` in `from`, comment), `areas.json` (HUD condition + comment), `sim.json` (two loot cases).
**Verification:** V13 189/189 identical to Step 4; `loot: 8 case(s), 0 failed`; V15 `ne_tier3` 107.4 (band 100–115), check ok; V16 lint 0 / 4, ButcherHunt `cmp` identical. C8, C9 ✓ (V14 at 2000: see Issues).

### Step 6: Docs
**Actual (do-projex sub-subagent, then reviewed):** `balance.md` new § Loot ladder and every row-derived figure refreshed from the final run (181 of 189 rows moved; history notes kept); `rules.md` jackpots, shared stock and slices, Sump water and food, tier-3 bullet, peddler never tier 3; `side-passages.md` tolls 135 / 285; `extending.md` loot table rows, core-or-slice paragraph, `top_tier` row, destination `area_no` and a separate tier-3 bullet; `testing.md` forty-two tallies, `expect.loot` limit, § Loot worth tool; `news.md` two weights.
**Deviation:** `docs/news.md` (outside the plan's list; its water and evidence weights went stale); the tier-3 destination values live in their own bullet instead of the JSON example (removable); the example's `area_no` 4 → 6 (4 is the Commissary).
**Verification:** V17, V18 pass; J1 spot checks (main KO table, § Loot ladder) match the final run; J3 ok. C10 ✓.

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2612030522-loot-ladder-and-tier-3`

### Files Created
| File | Purpose | Lines | In Plan? |
|---|---|---|---|
| `tools/loot_worth.py` | Worth a find, shares, night model, careful rows, slice check | 256 | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|---|---|---|---|
| `ExpeditionFramework/loot.json` | `ne_arms` weights; `ne_core0..2` + `ne_tier0..2` rebuilt (with news slices); tier-3 tables | 93, 101, 109, 698–765 | Yes |
| `ExpeditionFramework/rules.json` | `find_loot`: `run.find_tier`, `top_tier` cap, `ne_tier3`, two counters | 333–340 | Yes |
| `ExpeditionFramework/areas.json` | HUD deeper condition; jackpots 450 / 950 | 313–314, 492, 535 | Yes |
| `sim.json` | Tally +2; `expect.loot` Sump case rewritten, 3 cases added | 1095, 1127–1134 | Yes |
| `docs/balance.md` | § Loot ladder; figures refreshed | 21–47, 101–166, 198–981 (scattered) | Yes |
| `docs/rules.md` | Jackpots; What searches find; peddler | 36, 222–230, 269 | Yes |
| `docs/side-passages.md` | Tolls | 102 | Yes |
| `docs/extending.md` | Loot tables, core-or-slice, `top_tier`, destination | 116–133, 322, 395, 431–440 | Yes |
| `docs/testing.md` | Tally count, `expect.loot` note, § Loot worth tool | 42–49, 184, 213–217, 261–289 | Yes |
| `docs/news.md` | Water and evidence weights | 48, 53 | No (stale after the ladder) |

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 worth tool reproduces before-figures (±0.3) | V3 | Pass | 23.0 / 40.3 / 42.4 / 74.9 / 55.1 / 96.4 |
| C2 counters, digest-identical | V4, V5 | Pass | 189/189 + 189/189; Foundry/Commissary 0.00 |
| C3 jackpots, moves only where credits decide | V6 | Pass | table moves rows 1, 35, 37, 59, 60 only |
| C4 ladder worth and shares | V8 | Pass | all inside ±0.3 / ±0.002 (tier1 Sump 36.6 inside ±1.0) |
| C5 no slice leaks | V9, V15 | Pass | `check slices: ok` |
| C6 gate ≥ +3.0 at 4000 after every sim step | V1, V7, V10, V13 | Pass | +4.22, +4.18, +3.81, +3.81 (2000: +4.07 → +3.98) |
| C7 cleared-night model in band | V12 | Pass | −4.1% / −15.8% / +4.1%; ×2.04 / ×1.59 |
| C8 tier 3 present, dormant, rollable | V13, V14, V15 | Pass (4000) | 189/189 identical; `loot: 8 case(s), 0 failed`; 107.4 |
| C9 lint, run, ButcherHunt | V2, V16 | Pass at 4000 | lint 0/4; BH identical; 2000-run `ef-sim run` fails row 28 (Issues) |
| C10 docs | V17, J1 | Pass | all V17 hits; spot checks match |

**Overall:** 10/10 at the judged 4000 runs; the default 2000-run `ef-sim run` is not clean (row 28).

---

## Deviations from Plan

1. **Base moved (news merge):** 189 rows, 42 tally names; the plan's 175/38/40 figures read accordingly. Impact: none on outcomes.
2. **News slices carried through the ladder:** see Step 4. Impact: news nights keep their meaning; `news.md` updated. Recommendation: the next loot rebuild should treat `val.news_*` entries as slices from the start.
3. **Worth tool reads `val.news_*` as an ordinary night.** Impact: none on figures (twins keep old weights exact).
4. **Pinned ef-sim built from a scratch archive of EF main 6632414.** Impact: none; one binary for every run.
5. **Sims on pack copies in parallel:** each copy's content files `cmp`-identical to the worktree after the step landed. Impact: ~45 min saved.
6. **Docs layout:** `news.md` edited; tier-3 destination bullet separate; example `area_no` 4 → 6.

---

## Issues Encountered

1. **Row 28 fails at 2000 runs** (`FAIL runs[28]: memory.rival_beaten should be at least 1, got 0`, `memory.rival_soft should be 1, got 0`): Annex `pack_baton` careful with carried memory; the ladder's dice reshuffle took its rare soft Kade win out of the 2000-run window. Base 2000 passes; final 4000 passes. Severity: Low (luck check; the orchestrator's ruling judges at 4000). Not changed: a sim.json decision for the human (raise rows 28 and 49 to 4000 runs together, which keeps their matched pair valid, or loosen the check).
2. **Context-mode stub overwrote the new tool once** (an 11 KB whole-file read returned a stub and was written back); rebuilt from the in-memory source before any commit. Prevention: never write back from a whole-file read.
3. **Windows argv mangles multi-line arguments** to `python -c`; moved to file-based replace scripts.

---

## Key Insights

**Rationale promoted:** `docs/balance.md` § Loot ladder (why cores nest and slices stay home, the salvage slice's reason, measured night model); `docs/extending.md` core-or-slice rule; `loot.json` comments name the rejected alternatives.

### Lessons Learned
1. **Pack copies parallelize sims** — Context: each 4000-run sim takes ~15 min, ~22 min with four at once. Insight: a cumulative-edit copy of the pack can run the next step while the current one finishes; `cmp` of the content files proves equivalence. Application: any multi-step measured plan.
2. **Late merges add slices to rebuilt tables** — Context: news landed after the plan. Insight: a table rebuild must diff the target tables at execution time, not trust the plan's "before". Application: re-read the exact blocks being replaced.

### Gotchas / Pitfalls
1. **ef-sim locates the framework from its binary** — building with `-o` elsewhere fails with "framework not found"; build in place.
2. **`expect.loot` ignores area vars** — gated slices can't be tested there; `loot_worth.py --check` covers them.

---

## Recommendations

### Immediate Follow-ups
- [x] Human: decide row 28/49's 2000-run luck check (raise both to 4000 runs, or loosen `rival_beaten`/`rival_soft`). → Both raised to 4000 runs via 2612030856-sim-lint-tidy-patch.md.
- [ ] Human: tier 3 ships dormant (no fitted guns) — keep, or revert the Step 5 content (`ne_deep_goods`, `ne_deep_kit`, `ne_core3`, `ne_tier3`, the `top_tier` cap and `ne_tier3` in `find_loot`, the HUD `max(2, run.top_tier)`, the two loot cases, and the tier-3 bullets/rows in rules.md, extending.md, testing.md, balance.md).
- [ ] In game only: Annex deeper and Foundry finds now carry ammo and bandages; tier-1 finds gain some junk and household goods; jackpots and tolls lower.

### Future Considerations
- Fitted-guns NE plan (Part F) after EF `with.fit`.
- EF: `expect.loot` applying the case area's `vars`.

---

## Related Projex Updates

| Document | Update Needed |
|---|---|
| 2612030522-loot-ladder-and-tier-3-plan.md | Complete; walkthrough + log linked; moved to closed |
| 2611291903-loot-tier-3-deep-stock-proposal.md | Stays active (Part F open); Related Projex links this walkthrough |
| 2612022026-substation-mvp-content-plan.md | Lands second: rebase its `find_loot` branch on the new `run.find_tier` lines (untracked/other-session doc; not edited here) |

---

## Appendix

### Commits (ephemeral branch)
- 2a15f53 projex: step 0 - worktree, pinned ef-sim, baseline
- 967acc0 projex: step 1 - loot worth tool
- f9b43f2 projex: step 2 - deeper-find tally counters
- bd95257 projex: step 3 - jackpots 450 and 950
- 6c87f27 projex: step 4 - loot ladder: cores, slices, Foundry salvage
- 1eb1eaf projex: step 5 - tier 3 tables, dormant behind top_tier
- f48259e projex(do): obj 6 step 1 - balance.md loot ladder and refresh
- d555de4 projex(do): obj 6 step 2 - rules, passages, extending, testing, news
- 78afe78 projex(do): obj 6 complete
- dd6b2ef projex: complete loot-ladder-and-tier-3
