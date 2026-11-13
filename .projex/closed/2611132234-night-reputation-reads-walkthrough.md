# Walkthrough: Night Reputation Reads (Stage 3)

> **Execution Date:** 2026-11-13 (23:45) to 2026-11-14 (00:35)
> **Completed By:** Claude Sonnet 5.5 (execute, audit, patch, close; orchestrated) | plan: Claude Opus 5.5
> **Source Plan:** 2611132234-night-reputation-reads-plan.md
> **Parent:** 2611132234-night-reputation-reads-log.md
> **Duration:** ~45 min execution (incl. 4000-run sim) + audit + one patch
> **Result:** Success

---

## Summary

The city's standing now reads back into two more places, each only past ±50, so every standing-0 balance row plays exactly as before. The stranger gets an "I know you" variant (lower level ≥ 50: a hint instead of begging) and a keep-away variant (≤ −50: only moving on). Three daily map cards schedule a room like the `rooms` card: security ≤ −50 → sweep on Annex Nine, black market ≥ 50 → peddler, lower level ≥ 50 → known stranger on the Sump. Strict lint 0/0; 4000-run sim byte-identical to the `master` @ `9bf684d` baseline; audit verdict Accept; one wording patch.

**Related Projex:** 2611122348-night-reputation-proposal.md (source, closed) | 2611130143-night-reputation-plan.md | 2611130143-night-reputation-walkthrough.md | 2611132308-night-reputation-reads-audit.md | 2611140035-night-reputation-reads-card-wording-patch.md

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| Stranger reads lower-level standing (≥ 50 hint, ≤ −50 keep-away, neutral between) | Complete | `events.json` `stranger`; probes stranger_high / high_rob / low / zero PASS |
| Three daily forecast cards (security, black market, lower level) that change the night | Complete | `areas.json` template slots + per-area pools; `kit.json` `run_start` applies them |
| Neutral at standing 0 | Complete | All reads `when`-guarded at ±50; sim output byte-identical to baseline |
| Text in English and Chinese | Complete | 16 keys per file |
| README documents the reads and the checks | Complete | The city hears, Testing, Differences |

---

## Execution Detail

> Derived from the execution log and git history (`master`..`projex/2611132234-night-reputation-reads`).

### Step 1: Worktree and baseline

**Planned:** Worktree from `master`; confirm baseline file. **Actual:** Plan status commit on `master` (`7eb60e6`), worktree + branch created. Baseline `ner-baseline-9bf684d-4000.txt`: 31 `ne_` rows, 0 FAIL, `all checks passed`. **Deviation:** None (base moved `60b8a27` → `7eb60e6`, status commit only; no source change).

### Step 2: Forecast cards (commit `3afc925`)

**Planned:** 3 intel slots, per-area pools, 3 guarded `run_start` blocks. **Actual:** applied from the planner's `trial\` outputs; diff reviewed against the plan text. **Deviation:** copied rather than hand-edited (byte-identical to the plan blocks; V5 checks it). Lint red until Step 4, as planned.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/areas.json` | Modified | Yes | +3 template intel slots (`word_security`, `word_black`, `word_lower`) + comment; 3 `word_*` pool lines per area |
| `ExpeditionFramework/kit.json` | Modified | Yes | 3 `if` blocks + comment in `run_start`, after the `rooms` schedule, before the recall line |

### Step 3: Stranger read (commit `05c4729`)

**Planned:** text `cases`, gated hint, `hear_out`, `when` on `give`/`food`/`rob`. **Actual:** as planned (copied from `trial\`). **Deviation:** none beyond the copy method.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | Known / away / default intro cases; hint in a standing guard; new `hear_out`; `when` on `give`, `food`, `rob` |

### Step 4: Text (commit `9794a30`)

16 appended lines each in `Localization/en.csv` and `Localization/zh.csv` after `ne_talk_down_fail`; pure additions, CRLF/encoding untouched. Chinese written; both `{0}` keys keep their argument.

### Step 5: README (commit `d8c9397`)

`README.md`: stranger bullet, card paragraph and three bullets in § The city hears; Testing sentences for the scratch checks; Differences bullet. **Deviation:** commit subject is `docs(night): …` with `Projex:` trailer (touches a file outside `.projex/`), not `projex: step 5 - …`.

### Step 6: Gates (commit `bfb013c`, status)

V1–V8 and J1–J3 all passed (see Success Criteria Verification). Plan and log set `Complete`.

### Post-execution: audit and patch

Audit `2611132308-night-reputation-reads-audit.md`: verdict Accept; gates reproduced independently; 4 Minor findings. Patch `2611140035-night-reputation-reads-card-wording-patch.md` (commit `9be7826`): sweep card help text says a patrol is "likely" (en + zh), README Differences bullet rewrapped (findings 1 and 4). Findings 2 and 3 left (see Recommendations).

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611132234-night-reputation-reads` (before this close commit).

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `.projex/closed/2611132234-night-reputation-reads-walkthrough.md` | This record | n/a | Yes (close) |
| `.projex/closed/2611132308-night-reputation-reads-audit.md` | Audit | ~180 | Post-plan |
| `.projex/closed/2611140035-night-reputation-reads-card-wording-patch.md` | Patch doc | 65 | Post-plan |
| `.projex/closed/2611132234-night-reputation-reads-log.md` | Execution log | 72 | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/areas.json` | 3 intel slots, 3 pools per area | +25 −3 | Yes |
| `ExpeditionFramework/events.json` | Stranger read, `hear_out` | +29 −2 | Yes |
| `ExpeditionFramework/kit.json` | 3 forecast blocks in `run_start` | +12 | Yes |
| `Localization/en.csv` | 16 keys (one reworded by the patch) | +16 | Yes |
| `Localization/zh.csv` | 16 keys (one reworded by the patch) | +16 | Yes |
| `README.md` | Reads, testing, differences | +25 −3 (net of patch rewrap) | Yes |
| `.projex/2611132234-night-reputation-reads-plan.md` | Status Complete, links | n/a | Yes |

### Files Deleted
None.

### Planned But Not Changed
| File | Planned Change | Why Not Done |
|------|----------------|--------------|
| `ExpeditionFramework/sim.json` | Untouched by design | Rows cannot seed reputation; unchanged keeps byte-identity |

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| SC1 stranger ≥ 50 | probe stranger_high / high_rob; audit diff read | Pass | `hear_out` offered, `give`/`food` hidden, `rob` kept |
| SC2 stranger ≤ −50 | probe stranger_low | Pass | only `move_on` |
| SC3 stranger neutral | probe stranger_zero | Pass | unchanged scene |
| SC4 intel slots and pools | diff read, V5 byte-compare to `trial\` | Pass | slots after `boss`/`rooms`, chance 50 |
| SC5 `run_start` application | diff read; probe forecast_forced | Pass | alarm set directly to 2; `schedule pool/at` |
| SC6 16 keys en + zh | V6: 16, 16; lint parity | Pass | |
| SC7 lint / sim / byte-identity | V1, V2, V3 (reproduced by audit) | Pass | lint 0/0; 0 FAIL, `all checks passed`; SHA-256 identical to baseline; `sim.json` unchanged |
| SC8 six probes | V4 (reproduced by audit) | Pass | six PASS |
| SC9 README | V8, J2 | Pass | thresholds ±50, alarm 2, 50%, Sump/Annex/every area match data |

**Overall:** 9/9 passed. After the patch only text values changed; strict lint re-run 0/0 by the patch. Post-merge lint and 4000-run sim on `master` are reported in the close hand-back.

---

## Deviations from Plan

- **Executor copied the planner's `trial\` outputs** instead of hand-editing. Impact: none (V5 byte-identical). Recommendation: none.
- **Step 5 commit subject** is a conventional `docs(night):` rather than `projex: step 5`. Impact: none.
- **Base moved** `60b8a27` → `7eb60e6` (status commit). Impact: none.
- **`Verify-Projex: Encouraged` steps** self-verified, no sub-subagents.

---

## Issues Encountered

None during execution. Audit Minor findings: 1 and 4 patched; 2 and 3 open (below).

---

## Key Insights

**Rationale promoted:** README § The city hears and the data-file comments carry the load-bearing rationale (rejected `schedule intel` overwrites the `rooms` pick; rejected `alarm` effect adds ledger noise; empty per-area pools never pick; why keep-away removes choices). None needed beyond.

### Lessons Learned

1. **Intel is invisible to ef-sim**
   - Context: `ExpeditionRun.Intel` comes from the game; the sim passes none.
   - Insight: cards cannot move a sim row, so byte-identity is expected and not evidence the cards work; only structural probes are possible.
   - Application: keep forecast logic simple and guard-only; verify in game.
2. **Sim rows cannot seed reputation** (only top-level `bridge.game` can)
   - Insight: read branches are checked on scratch copies, never in committed rows.

### Pattern Discoveries

1. **Standing-gated `when` on choices and text `cases`** draw no dice, so a read at ±50 stays byte-neutral at 0.
2. **`schedule pool` + `at`** keeps a depth the `rooms` card already filled; `schedule intel` would overwrite it.

### Gotchas / Pitfalls

1. **A card can promise a room a depth collision drops.** Avoidance: say "likely" in the card text (done in the patch).
2. **High lower level** removes `give`/`food`, so the stranger can no longer grant `ledger_mercy` there.

---

## Recommendations

### Immediate Follow-ups
- [ ] Human design call (audit finding 3): `hear_out` costs nothing and grants no mercy; keep (plan A4) or add a small `ledger_mercy`.
- [ ] Optional (audit finding 2): a probe asserting `forecast_forced` schedules the room / sets alarm 2.

### Future Considerations
- Cards for the opposite sides (security high, black market low, lower level low); a faction-specific keep-away variant.
- In-game check of the intel `when` on `game.rep.*` (README of the framework confirms it; ef-sim cannot).

### Plan Improvements
- State up front that intel effects are unobservable in ef-sim and list the structural probes as the ceiling.

---

## Related Projex Updates

| Document | Update Needed |
|----------|---------------|
| 2611132234-night-reputation-reads-plan.md | Complete; walkthrough and log linked; moved to `closed/` |
| 2611132234-night-reputation-reads-log.md | Moved to `closed/` |
| 2611132308-night-reputation-reads-audit.md | Moved to `closed/` |
| 2611122348-night-reputation-proposal.md | Related Projex gains this walkthrough |

---

## Appendix

### References
- Commits on the ephemeral branch: `3afc925`, `05c4729`, `9794a30`, `d8c9397`, `bfb013c`, `9be7826`, `6fb9123`.
- Baseline: `ner-baseline-9bf684d-4000.txt` (scratchpad); framework `main` @ `bdf3b12`, read-only.
