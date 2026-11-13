# Audit: NER reputation / week / intel sim rows + README fixes

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (audit step)
> **Parent:** 2611140220-ner-rep-week-intel-sim-rows-log.md
> **Related Projex:** 2611140220-ner-rep-week-intel-sim-rows-plan.md | 2611140220-ner-rep-week-intel-sim-rows-log.md | 2611140152-ef-ner-next-steps-proposal.md
> **Audit Date:** 2026-11-14 | **Subject:** commit `abbf223` (+ `41bc6ff` doc-only) on `projex/2611140220-ner-rep-week-intel-sim-rows`, base `b462688` | **ef-sim:** EF `main` @ `6b99edf`, tree clean

---

## Audit Summary

**Claim:** 6 new `sim.json` rows (seeds 2009–2014) turn NER's scratch-copy checks (rep bands, intel cards, week rollover, one-sign factions) into committed tests, bounds from pack rules; README status/testing text matches `sim.json`; 31 old rows unchanged.

**Verdict:** Verified (with conditions) — work is real, gates pass, bounds are rule-derived. Two of the six rows claim more than their assertions can detect (week rollover/budget reset).

**Assessment:** Completeness: High | Correctness: High | Quality: Medium | Value: Medium

**Top Issues:**
1. Row 2013 does not test what its label claims: removing the weekly-budget reset, or breaking the week divisor, still passes (mutation-verified).
2. Row 2013's `rep_gain_*: { max: 200 }` clauses are near-vacuous: only the last week's gain is observed; with the cap removed it still passes.
3. In-run band reads (rows 2009/2010 "runs the +50/-50 reads") are exercised only under the generic problem checks; no assertion would notice a changed read.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| 31 old rows print identically | Re-ran `run --runs 4000` from EF `6b99edf` vs exec `ner-base.txt`: first 31 `^ne_` lines identical; all non-`ne_` output identical | ✓ | independent run |
| 37 rows, `all checks passed` | my run: 37 `^ne_` lines, 0 `FAIL`, last line `ef-sim night_expeditions_reborn: all checks passed` | ✓ | |
| lint --strict 0/0 | `lint night_expeditions_reborn: 0 error(s), 0 warning(s)` | ✓ | |
| Bounds from pack rules, not output | read `areas.json` intel `when`/pools, `kit.json` settle, `rules.json` `rep_settle`; each bound traces to a rule | ✓ | log: all passed first run, nothing edited |
| Diff touches only `sim.json`, `README.md` (+ projex docs) | `git diff b462688..HEAD` excluding `.projex`: 2 files | ✓ | no NER content, no src |
| README matches `sim.json` | first 23 rows seed <2001, 8 rows 2001–2008, 6 new; row descriptions match data | ✓ | see README audit |
| Each new row would fail if its rule broke | mutation runs below | ⚠ | 4 of 6 rows sensitive; 2013 weak |

## Mutation Results (scratch copies of the worktree; only the 6 new rows, default 2000 runs; EF and worktree untouched)

| Mutation | Row expected to catch | Result |
|----------|-----------------------|--------|
| control (none) | — | pass ✓ |
| `word_black` when → always true | 2010, 2012 (`word_black: 0`) | FAIL runs[1], runs[3] ✓ |
| `word_security` when → always true | 2009 (`word_security: 0`) | FAIL runs[0] ✓ |
| `word_lower` when → always true | 2012 | FAIL runs[3] ✓ |
| `word_black` / `word_lower` when → never | 2009 (`min 1`), 2011 (`min 1`) | FAIL runs[0], runs[2] ✓ |
| `arg.cur >= 100 ? 0` ceiling removed | 2011 (`rep_gain_lower: 0`) | FAIL "should be 0, got 200" ✓ |
| upper-level gain made negative | 2014 (`rep_exact.upper_level min 1`) | FAIL "got 0" ✓ |
| `memory.rep_week` set deleted | 2013 (`rep_week min 1`) | FAIL "got 0" ✓ |
| weekly reset of the four `rep_gain_*` removed | 2013 | **pass** ✗ |
| week divisor `game.day / 7` → `/ 700` | 2013 | **pass** ✗ (rep_week 2 ≥ 1) |
| weekly budget `200 - spent` cap removed | 2013 `max 200` | **pass** ✗ (row 2005 / 2011 cover the cap, 2013 does not) |

---

## Objective Verification

### Objective 1: committed rows for rep bands, intel gates, week rollover, one-sign factions
**Evidence:** `sim.json` diff; mutation table.
- Rows 2009–2012 (intel gates, ceiling): ✓ genuine tests. Each gate is checked both ways across the rows (open → `min 1`, closed → `0`) and the closed side uses a non-empty pool (Annex `word_security` [patrol], all three `word_black` [peddler], Sump `word_lower` [stranger]), so a broken gate shows.
- Row 2011: `rep_gain_lower: 0` at lower 150 is a real ceiling check (cap removed → 200).
- Row 2014: `upper_level min 1` detects loss of upper gain; `revolution max 0` is a one-sided sanity (a gain would clamp to 20000 and fail; a no-op also passes — acceptable, rule says it only loses).
- Row 2013 (week rollover): ⚠ see findings 1–2.
**Verification:** ⚠ Partial for 2013, ✓ for the rest.

### Objective 2: README
**Evidence:** README diff vs `sim.json`, pack rules.
- Status line, "first 23 / first eight / last six" counts match (23 + 8 + 6 = 37). ✓
- Row descriptions 2001–2008 match the data (carry/start, `rival_*`, `pack_baton` careful/greedy/finisher expectations). ✓
- New-row prose matches data and pack rules (2009/2010 cards at ±80, 2011 no gain >100, 2012 neither card, 2013 day 6, 2014 upper gains / revolution loses). ✓ Over-claims: "the week turns over" and "every weekly budget stays within 200" (finding 1–2); "both run the standing reads past 50 either way" (finding 3).
- Removed stale text: "ef-sim rolls no map cards" and the scratch-copy descriptions for bands/cards, replaced by rows. Remaining scratch note (stranger at 80/-80/0) is correct per plan scope. ✓
- "see the framework's testing docs" → `docs/testing.md` exists and lists `game`, `days`, `intel`, `expect`. ✓
- Status "plays in the simulator and in the game": rests on the plan's assertion; the proposal itself still lists "intel `when` on `game.rep.*` in game" as pending in-game confirmation. Unverifiable here.
- Balance-table line now 190 chars, wraps differently from the README's ~120 col style (cosmetic).

---

## Source Hygiene

**Scope:** Diff only (`b462688..HEAD`, excluding `.projex`): `sim.json` (JSON, no comments), `README.md` (prose, out of scope). No source comments added → no rule 1–6 findings; no rationale gaps (data-only).
**Rationale promotion:** none needed — supported by diff (rationale lives in README rows text).
**Commit composition** (informational): 2 commits checked — `abbf223` typed subject `test(sim): …` ✓, `Projex:` trailer ✓, Co-Authored-By present; `41bc6ff` doc-only (exempt).
**Trailer survival on `master`:** 4/30 recent commits carry a `Projex:` trailer — many recent commits are projex-doc-only (exempt), so not conclusive; informational.

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
1. **Row 2013 does not test week rollover/budget reset** — `rep_week: {min:1}` is satisfied by any nonzero week after 2000 nights (`/700` divisor still gives 2); the `game.day: 6` start (meant to force a rollover on night 2) is never asserted; removing the reset of all four `rep_gain_*` still passes. README ("the week turns over … every weekly budget stays within 200") and plan rationale overstate. → Add a short days row with a rule-derived exact `rep_week` (e.g. `runs: 2`, `game.day: 6` → last night day 7 → `rep_week` 1) and a reset check (e.g. seed gains via `memory.start` `rep_gain_*` high, run into week 1, expect gain below the seed). Note `--runs` override makes exact values count-dependent: pin with a small `runs` or document.
2. **Row 2013 `rep_gain_* max 200` clauses are near-vacuous** — only the final week's gain is read; cap removal passes. The cap is genuinely tested by rows 2005 and 2011, so no coverage hole, but the clause adds nothing in a `days` row. → Drop or replace per 1.

### Minor
3. Rows 2009/2010: in-run band reads (patrol lax/hunting, DC 5/12, peddler friendly/cold) run only under global problem checks; nothing asserts they fire. README says only "run", honestly, but the old "talk-down and trading get offered" wording is gone. → Optional `expect.offered`-style row check or accept.
4. Row 2012 `careful` bot may never meet the stranger; README does not claim it does (plan rationale does). No action.
5. README status "in the game" unverified (see above); balance-table line over-long.
6. Boundary values (exactly ±50) not tested; ±80/150 only. Acceptable.

### Positive
- Bounds are rule-derived and survive `--runs 4000` (count-independent); no loosened expectation; log honest about deviations (subject shortened, log in step commit, single commit).
- Intel-gate rows (2009–2012) and 2011/2014 caught every relevant mutation.
- Old 31 rows and non-`ne_` output byte-identical; NER csproj not built; EF/NER base trees untouched (untracked idea docs only).

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:** Completeness High | Correctness High | Quality Medium | Value Medium

**Conditions:**
- [ ] Either strengthen row 2013 (finding 1) or soften README/plan wording to "rep_week advances" so docs match what is asserted.

**Sign-off:** Yes — merge is safe (gates pass, no content/balance change); finding 1 can be fix-forward by a small patch.
