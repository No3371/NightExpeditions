# Audit: night-reputation-reads

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (audit subagent, orchestrated)
> **Parent:** 2611132234-night-reputation-reads-log.md
> **Related Projex:** 2611132234-night-reputation-reads-plan.md | 2611122348-night-reputation-proposal.md | 2611130143-night-reputation-plan.md

---

> **Audit Date:** 2026-11-13 | **Work Period:** 2026-11-13 23:45 – 2026-11-14 00:30
> **Subject:** branch `projex/2611132234-night-reputation-reads` (`master` @ `7eb60e6`..`bfb013c`), worktree `.projexwt/2611132234-night-reputation-reads`

## Audit Summary

**Claim:** Stage 3 reputation reads: stranger "I know you" (lower level ≥ 50) / keep-away (≤ −50); three daily map cards (security ≤ −50 sweep on Annex, black market ≥ 50 peddler, lower level ≥ 50 known stranger on Sump); all neutral at 0; sim output byte-identical; lint clean; docs + zh text.

**Verdict:** Verified

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: Medium-High (reads are unobservable in ef-sim by design)

**Top Issues:**
1. Card-scheduled rooms can be silently dropped (`schedule pool/at` keeps an already-due depth) while the card still promises them — Minor.
2. Forecast branches are only structurally probed (forced guards: no crash, rates shift); no probe asserts the scheduled event or alarm 2 — Minor.
3. At high lower-level standing the stranger can no longer earn `ledger_mercy` — design consequence, undocumented as such — Minor.

---

## Claims vs Evidence

Gates re-run by the auditor from the framework folder (`main` @ `bdf3b12`, status clean apart from an unrelated untracked-edit `.projex` doc) against the worktree.

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| Strict lint 0/0 | `lint … --strict` → `0 error(s), 0 warning(s)` | ✓ | Reproduced |
| 4000-run sim passes | exit 0, 0 `FAIL`, `all checks passed` | ✓ | Reproduced |
| Byte-identical to `master` baseline | SHA-256 of sim output (minus my `done` marker line) = `993b5e6e…f9cb` = `ner-baseline-9bf684d-4000.txt` | ✓ | Reproduced independently |
| Six probes PASS | `probe.py` against worktree, own work dir: stranger_high/high_rob/low/zero + forecast_forced/neutral all PASS | ✓ | Reproduced |
| Forecast branches execute | forecast_forced rates differ from forecast_neutral (e.g. Annex clear 6.0% vs 8.5%) | ✓ | Shows branches run; not what they do |
| 6 files per plan, edits = plan blocks | `git diff master..HEAD` read against plan Steps 2–5 | ✓ | areas/kit/events match plan text exactly |
| 16 keys en + zh | en.csv/zh.csv diff: 16 + 16 added lines, same keys/order, `{0}` kept in `known_room`/`known_boss` | ✓ | zh reads naturally; 九号附楼/集水坑 match existing area names |
| Framework untouched, `sim.json` unchanged | `git diff --stat` lists only the 8 expected files | ✓ | |
| No projex refs in source | grep of non-`.projex` diff for ids/step/finding/`:ln` → none | ✓ | |
| Defaults neutral at 0 | all new reads `when`-guarded at ±50; baseline byte-identical; stranger_zero probe PASS | ✓ | |

## Objective Verification

Success criteria SC1–SC9 vs worktree files.

- **SC1 (≥ 50):** `events.json` `stranger` text case `known_intro`; `give`/`food` gated `> -50 && < 50` (hidden); `hear_out` gated `>= 50`; `rob` gated `> -50` (kept); food hint wrapped in `-50 < x < 50` guard. `hear_out` copies the spare tip pattern (boss named at `run.depth + 1 >= run.rooms`, else `schedule pool events at run.depth + 1` + `then` say with `ne_forecast_{run.$scheduled}_name`). ✓ (probe stranger_high / high_rob).
- **SC2 (≤ −50):** `away_intro`; only `move_on` remains; hint suppressed. ✓ (probe stranger_low).
- **SC3:** default intro, hint, `give`/`food`/`rob`, no `hear_out`. ✓ (stranger_zero).
- **SC4:** `areas.json` template slots `word_security`/`word_black`/`word_lower` after `boss`/`rooms`, chance 50, tones and `when`s as specified; per-area pools as specified (Sump `["peddler"]`/`["stranger"]`, Annex `["patrol"]`/`["peddler"]`, Foundry `["peddler"]`). ✓
- **SC5:** `kit.json` `run_start` blocks after the `rooms` schedule, before the recall `if`; sweep sets `run.alarm` 2 directly (not the `alarm` effect). ✓
- **SC6–SC9:** ✓ as above; README § city hears (stranger bullet, three card bullets), § Testing, Differences bullet updated.

Human decisions: stranger high → hint instead of begging ✓; stranger low → no give/food/rob ✓; cards change the night (alarm + scheduled room) ✓; Security, Black Market, Lower level only ✓; neutral at 0 ✓.

## Code/Implementation Inspection

### areas.json / kit.json / events.json
**Claimed:** as plan. **Actual:** identical to plan text — Quality: High.

**Issues Found:**
- Card-scheduled room can vanish. `schedule { pool, at }` schedules only if nothing is due at `at`; a `rooms` pick (or an earlier `word_*` pick on the same depth) wins, the card's event is not scheduled, yet the card showed it and (sweep) the alarm start line still fires. Collision odds are small (`dice(1, rooms - 1)`, 50% cards) and the plan/README disclose "only where the street's own room card left space". Card help text says "is likely"/"is on your way" for black/lower but the sweep help text says "a patrol is on your way" without hedge — Severity: Low.
- Sweep with `rooms` card also naming a patrol: harmless.

**Undocumented:** none. Executor copied the planner's `trial\` outputs; V5 byte-compare covers that.

**Metrics:** Readability High; Tech debt None/Low.

## Testing Validation

**Coverage:** stranger read: 4 cases incl. rob offered at high standing, via scene-scoped bot; forecast: forced-guard run + neutral run. Committed `sim.json` rows cannot seed reputation (SimConfig accepts no `game` per row), so reads are scratch-only — consistent with stages 1+2.
**Execution:** all pass, reproduced.
**Missing:** no assertion that `forecast_forced` actually schedules the patrol/peddler/stranger or sets alarm 2 (only that results differ from neutral); no probe for `hear_out` boss branch (`run.depth + 1 >= run.rooms`) or the `then` say text; no probe that the card slot rolls in the game (impossible in ef-sim — intel is never passed).
**Quality Issues:** the "never picked" WARN mechanism is indirect but works (negative control on unchanged master per plan).

## Documentation Audit

**Completeness:** Complete (README stranger read, cards, testing, differences). **Accuracy:** Yes — thresholds ±50, alarm 2, 50%, Sump/Annex/every-area, hide DC 12 match data. **Quality:** High. Nit: the Differences bullet is one long unwrapped line, the rest of the README wraps at ~120.

## Source Hygiene

**Scope:** Diff only (`master..bfb013c`, `.projex/**` excluded)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| — | none found | — | — |

New comments (`areas.json` template intel, `kit.json` `night` `run_start`, `events.json` `stranger`) name no projex doc/label, no line numbers, present tense; they carry rationale (rejected `schedule intel` overwrites `rooms`; rejected `alarm` effect adds ledger noise; empty pools never pick; why keep-away removes choices).

**Rule 6 gaps:** none — the non-obvious choices (rooms-pick preservation, direct alarm set, empty per-area pools, choice removal) all have comments.
**Rule 6 vacuity:** none.
**Rationale promotion:** README documents behavior; the comments carry the code rationale. Supported by diff.

**Commit composition** (informational): 5 commits — landing-type check: `docs(night): …` has body and `Projex:` trailer; step commits `projex: step N …` carry the trailer and are ephemeral (squash expected); status commit `projex: complete …` is doc-only. `Co-Authored-By: Claude Sonnet 5.5` present on the docs commit.
**Violations:** None.

**Trailer survival on `master`:** 3/30 of recent commits carry `Projex:` — every code-landing commit in the window (`b05fb2c`, `7938963`, `e816a7b`) does; the others are projex doc commits. OK, except `bcb8fc3` (a fix commit, pre-existing, informational / fix-forward).

## Gap Analysis

### Promised But Not Delivered
None.

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| Card event silently not scheduled on depth collision | Low | forecast truthfulness |
| High lower-level: no `give`/`food` → no `ledger_mercy`/`stranger_fate` from the stranger, so the faction cannot be reinforced there; `hear_out` is a free hint with no cost | Low (design) | reputation loop |
| Forecast effects not asserted by a probe | Low | test confidence |

### Unhandled Edge Cases
- Stranger already scheduled next depth when `hear_out` is chosen: handled (`$scheduled` reflects what is due, message stays true).
- Both a `rooms` card and a `word_lower` card naming a stranger: two strangers possible at distinct depths; accepted (plan A6).
- Standing −50 stranger arriving from a `rooms` card ("Helps: medicine…" moot): accepted per plan A6.

## Quality Assessment

### Completeness: High
**Strengths:** every SC met; human decisions honored; both languages. **Gaps:** probes thin on forecast effects.
### Correctness: High
**Works:** guards, gating, neutrality at 0, byte-identity: Yes. **Bugs:** none found.
### Code Quality: High
**Positive:** minimal, guarded, commented with real rationale. **Concerns:** none. **Tech Debt:** None.
### Value Delivered: Medium-High
**Intended:** reads that change nights without touching balance. **Actual:** achieved; effect is only observable in game (not testable in this environment).

## Open Findings

- Changes: none beyond the plan. Execution copied planner `trial\` files (disclosed in log Deviations) — verified byte-identical by V5 and by my own diff read.
- Risk: in-game behavior of intel `when` on `game.rep.*` rests on framework README § map reads (confirmed in README, not exercised).
- Future: a card for the opposite sides (security high, black market low, lower low) is a data-only addition; stranger keep-away could grow a faction-specific variant.

## Stakeholder Impact

| Stakeholder | Promised | Reality | Impact |
|-------------|----------|---------|--------|
| Player at standing 0 | no change | byte-identical sim | Neutral |
| Player at ±50 | scenes and cards change the night | as designed | Positive |
| Maintainer | documented, lintable | README + comments | Positive |

## Findings

### Critical (Must Address)
None.

### Significant (Should Address)
None.

### Minor (Nice to Fix)
- **Card promise can be dropped on depth collision** (`kit.json` `run_start`) → optionally soften sweep help text to "likely", or retry at another depth; README already discloses.
- **Forecast probe asserts nothing about effects** (`probe.py` `forecast_forced`) → optionally assert alarm 2 / a scheduled event via a scratch bot or recall line; low value.
- **`hear_out` has no cost and the known stranger grants no mercy** → note as intentional (plan A4) or give a small ledger_mercy; human call.
- **README Differences bullet is a single over-long line** → rewrap.

### Positive
- Independent byte-identity of the 4000-run output vs baseline; lint and probes reproduced.
- Rationale comments name rejected alternatives; no hygiene findings; zh text natural and consistent with area names.

---

## Recommendations

**Immediate:** none required; close as is. A patch for the README rewrap is optional.
**Future:** consider opposite-side cards; consider asserting forecast effects.
**Process:** none.

## Final Verdict

**Status:** Accept

**Overall Assessment:** Completeness High | Correctness High | Quality High | Value Medium-High

**Conditions:**
- [ ] None

**Sign-off:** Yes — all gates reproduced independently, diff matches the plan and human decisions, no defects beyond minor nits.
