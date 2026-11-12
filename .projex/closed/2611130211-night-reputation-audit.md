# Audit: Night Reputation execution

> **Status:** Complete
> **Author:** Claude Opus 5.5 (audit step, orchestrated, depth 1)
> **Parent:** 2611130143-night-reputation-log.md
> **Related Projex:** 2611130143-night-reputation-plan.md | 2611130143-night-reputation-log.md | 2611122348-night-reputation-proposal.md
> **Audit Date:** 2026-11-13 | **Work Period:** 2026-11-13 01:50–02:06
> **Subject:** branch `projex/2611130143-night-reputation` (`master..910ab58`, 6 commits, worktree `.projexwt/2611130143-night-reputation`)

---

## Audit Summary

**Claim:** Plan C1–C13 delivered; every gate green except C11 (±1 pt vs baseline: 9/27 rows > 1, max 1.9), attributed to RNG resequencing (seed-shifted master control: max 2.6).

**Verdict:** Verified (with one significant design-vs-intent defect inherited from the plan, and C11 failing as literally written for a reason that is the gate's, not the code's)

**Assessment:** Completeness: High | Correctness: Medium-High | Quality: High | Value: High

**Top Issues:**
1. Fading interest throttles **losses'** hear-chance too — contradicts the proposal ("Anti-farming (gains only; losses are never throttled)") and the code's own comment ("a loss is never cut"). Gaining in a faction this week lowers the chance a later loss with it is heard by up to 30 points. Small patch.
2. C11 not met as written; gate is statistically unattainable at 4000 runs once any draw resequences a row. Not a code defect; criterion needs restating at close.
3. README overclaims "a bad night always costs" — losses still pass a 10–90% hear roll. Small doc patch.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| Diff matches plan Steps 1–5 | `git diff master..910ab58` read hunk-by-hunk | ✓ | Text verbatim to plan; only deviation = peddler read placement (documented, correct — see below) |
| Lint 0/0 (C9) | Re-ran `ef-sim lint <worktree> --strict` (framework `bdf3b12`) | ✓ | `0 error(s), 0 warning(s)` |
| Sim all checks passed, deterministic (C10) | Re-ran `--runs 4000` → `audit-after.txt` | ✓ | Byte-identical to executor's `after.txt`; 28 rows; `all checks passed` |
| C11 drift = resequencing | Recomputed deltas from `baseline.txt`/`after.txt`/`repE.txt`; read ef-sim `PackRun` + `KitBridge` | ⚠ | Numbers reproduce (after: max 1.9, 9 rows; repE: max 2.6, 8 rows). Independently supported — see § C11 |
| V6/V7/V8 scratch sims pass | `repA`–`repD.txt` | ✓ | A/B/C `all checks passed`; D (negative control) `FAIL runs[0]: memory.rep_gain_lower should be 0, got 200` |
| Slag-leader → revolution path live (plan Risk 1) | Auditor probe: scratch copy adding `memory.rev_probe += run.rep_rev_boss` at `run_end`, Foundry greedy carried row, 2000 runs | ✓ | Negative control `rev_probe: 0` → `got 244`. `role.boss.rep_rev` reads the pack stat in `combat_end`; risk retired |
| Rows 1–27/bots/bridge/expect untouched (C8) | `sim.json` diff | ✓ | Only comma on row 27 + 3 added lines |
| 16 + 16 keys, en ASCII (C7) | CSV diff; non-ASCII grep on `en.csv`, `README.md` | ✓ | 0 non-ASCII; zh lines are real translations, `{0}` on all 8 `ne_rep_*` |
| README section/testing/differences (C13) | README read | ⚠ | Present and mostly accurate; one overclaim (finding S2) |

---

## Objective Verification

### C1–C5 settlement (rules.json `rep_settle`, kit.json `run_end`)
- Actual: one helper, five calls, 8 `reputation` effects all in `run_end`; chance/amount/cap/budget/ceiling/halving match C2/C3 term by term (J3 re-done: `74 + dice(1, 51)` → 75..125; `/` truncates toward 0 so negatives round toward 0; clamp ±150; budget `200 - spent`; ceiling `cur >= 100`). Both `dice` draws sit behind `arg.n != 0` (J1 ✓). Six memory names, each read and written (lint strict ✓). Mapping matches C5.
- Defect: fading term `min(30, arg.spent / 5)` is applied for any sign of `n` (finding S1).
- **Verification:** ⚠ Partial (S1)

### C6 reads
- Peddler/patrol/talk-down each behind `game.rep.X >= 50` / `<= -50` or a ternary defaulting to old DC 8 (J2 ✓). ef-sim builds a fresh `KitBridge` (hence fresh reputation copy) per run (`PackRun` loop), so committed rows stay at standing 0 even on carried rows → reads cannot fire in the balance table.
- Peddler placement deviation verified correct: plan's literal anchor would sit before the `run.peddler_wary` reset and make the cold branch dead.
- **Verification:** ✓ (minor UX notes M1, M2)

### C11 balance drift
- Expected SD of a cleared/KO/extracted difference between two independent 4000-run estimates: ~0.7 (p=0.1) to ~1.1 pts (p=0.5). 81 cells → an expected max ≈ 2–2.5 pts from noise alone. Observed max 1.9, mean 0.6 = same as the unchanged-master reseed control (max 2.6, mean 0.6).
- Since `run_end` draws are guarded and occur after play, and reads are inert at 0 (above), each row's later runs just see a shifted stream — statistically equivalent to a reseed.
- **Verification:** ✗ as literally written | ✓ in intent (no play change). Plan/gate defect, not code.

---

## Code/Implementation Inspection

### rules.json `rep_settle`
**Claimed:** C2/C3 math. **Actual:** matches. Quality: High.
**Issues:** fading applies to losses (S1) — Significant. Comment line "the balance table is compared within a point" encodes the unattainable ±1 expectation — Low.

### kit.json `run_end`
**Actual:** week reset, five faction blocks, `rep_last_area` last. Upper has gain branch only, revolution loss-only with `spent: 0` — asymmetry is uncommented (M3). Quality: High.

### events.json reads + flags
**Actual:** as planned. Regular line sets `run.peddler_friendly`, so the pre-existing 30% friend branch (next room quiet + its own line) fires on the same visit — two greetings in a row (M1). Regular line says "They open the cart wide" but the cart budget only changes for wary (M2).

### areas / enemies / combat
**Actual:** as planned; `run.rep_rev_boss` inside `run.boss_fight` `then` ✓; probe proves it reads 1 for the slag leader.

**Undocumented:** none found beyond the log's Deviations.

---

## Testing Validation

**Execution:** lint + 4000-run sim re-run by auditor, pass, deterministic. Scratch outputs A–D consistent with claims; D is a genuine negative control.
**Missing:** no committed or scratch check that a loss is heard/applied (no expect on loss paths; stand-in reputation is per-run and unexpectable from `sim.json`). No check of the talk-down **success** path ending the standoff (only "offered" + run passes).
**Quality Issues:** none beyond C11's gate design.

---

## Documentation Audit

**Completeness:** README section, Testing paragraph, Differences bullet — Complete.
**Accuracy:** Partial — "losses are never cut by either, so a bad night always costs" overclaims (hear roll applies to losses; S1 makes fading apply too). Black-market loss doubling is a game-side claim carried from the proposal; not verifiable here.

---

## Source Hygiene

**Scope:** Diff only (`master..910ab58`, excluding `**/.projex/**`)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| — | — | No rule 1–5 violations (no projex IDs, labels, line numbers, step banners, bare reassurance) | — |

**Rule 6 gaps:**
- `kit.json` → `run_end` upper/revolution blocks — one-branch-only + `"spent": 0` for revolution; a maintainer adding a revolution gain source gets it silently dropped and unbudgeted — Low.
- `events.json` → `surrender.finish` / `stranger.rob` `run.rep_robbed` adds — why not reuse `run.ledger_greed` (greed also counts slot pulls and heavy bags) is only in the commit body/plan — Low.

**Rule 6 vacuity:** none. `rep_settle` comment names the rejected per-kill settle; peddler comment names the reset hazard.

**Factual mismatch in rationale comment:** `rules.json` → `rep_settle` comment "a loss is never cut, or consequences stop being real" vs fading applied to losses (S1).

**Rationale promotion:** no walkthrough yet (close pending). README § The city hears carries the mapping and settle rule; rep_robbed separation reason unpromoted (Low).

**Commit composition** (informational): 6 commits. 5 step commits `projex: step N - …` (allowed for ephemeral), each with body + `Projex: 2611130143-night-reputation` trailer [5/5]; `910ab58` doc-only (`.projex/` only) — exempt.
**Violations:** None.

**Trailer survival on `master`:** 1/4 (whole history: `e816a7b` carries it; `117723c`, `e7fad77` doc-only projex starts; `1aa988e` initial import predates convention) — OK.

---

## Gap Analysis

### Promised But Not Delivered
| Promise | Status | Impact |
|---------|--------|--------|
| C11 ±1 pt | Missing as written (gate unattainable) | Low |
| Proposal: losses never throttled | Partial (S1) | Medium |

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| Fading throttles loss hear-chance | Medium | Anti-farming intent; players |
| Double peddler greeting at BM ≥ 50 | Low | UX text |

### Unhandled Edge Cases
- Week reset only on a settle: `rep_week` only updated at `run_end`, fine since budgets are only read there.
- Mixed night (mercy + robbing) nets per faction before the hear roll — by design (C5).

---

## Quality Assessment

**Completeness:** High — every planned hunk present; docs and text complete.
**Correctness:** Medium-High — formulas exact to spec; S1 is spec-faithful but contradicts the stated intent in proposal, code comment and README.
**Code Quality:** High — compact helper, guarded draws, hazard comments. Tech debt: Low.
**Value:** High — real faction consequences with neutral-at-0 balance; slag-leader path proven live.

---

## Open Findings

- Risks: the game's own `reputation` scaling (difficulty rates, BM loss ×2, perks) is untestable here — Low likelihood of breakage, already documented.
- Future: stage 3 reads can reuse `run.area_no`, turf flags, `memory.rep_*`.

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
- **S1 — Fading interest throttles losses.** `rep_settle` chance subtracts `min(30, arg.spent / 5)` regardless of sign, so gains booked this week make a loss with that faction less likely to be heard (up to −30 pts). Contradicts proposal § Anti-farming ("gains only; losses are never throttled") and the helper's own comment. Plan C2 is ambiguous; code follows its literal text. → **Small code patch:** fading term `(arg.n > 0 ? min(30, arg.spent / 5) : 0)` (draw count unchanged → no extra resequencing); update the comment/README sentence to say fading applies to gains.
- **S2 — README overclaim.** § The city hears: "losses are never cut by either, so a bad night always costs" — losses still pass the 10–90% hear roll. → **Small doc patch:** "…so a bad night that is heard always costs" (and state fading is gains-only after S1).

### Minor (Nice to Fix)
- **C11 gate** — unattainable as written; evidence shows drift ≡ reseed noise and no play change. → **Not a code patch:** restate at close as "within the reseed noise floor (max |Δ| ≤ control's max)" and record as met-in-intent; optionally reword `rep_settle` comment "compared within a point" → "compared against a reseeded control".
- **M1 — Double greeting.** At BM ≥ 50 the regular line sets `run.peddler_friendly`, enabling the existing 30% friend branch on the same visit (two greetings). → Small patch (optional): move the two rep `if`s after the `cond` but keep them before `new_cart`, or leave (gives the tip mechanic as "terms").
- **M2 — "open the cart wide" vs mechanics.** Friendly changes no cart budget. → Text tweak or accept.
- **M3 — Rule 6 gaps** (revolution/upper one-branch asymmetry; `rep_robbed` vs `ledger_greed`). → Small comment patch.

### Positive
- Executor caught a real plan bug (peddler read placement would have made the cold branch dead) and fixed it with a hazard comment.
- Negative control on V8 and a reseed control for V5 — evidence beyond the plan.
- Determinism and all numbers reproduce exactly.

---

## Recommendations

**Immediate:** patch S1 + S2 (and optionally M1/M3) before close; re-run lint + 4000-run sim (expect `all checks passed`; table drift again within noise).
**Future:** a sim-side way to expect reputation deltas (framework feature request, not this pack) so loss paths can be checked.
**Process:** balance gates comparing two independent sims should use a reseed control or a tolerance derived from √(2p(1−p)/n), not a fixed ±1.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:** Completeness High | Correctness Medium-High | Quality High | Value High

**Conditions:**
- [x] S1 patched (fading gains-only) or explicitly accepted by the human as intended — patch `2611130250-night-reputation-audit-fixes-patch.md`
- [x] S2 README wording fixed — same patch
- [x] C11 recorded at close as met-in-intent against the reseed noise floor — `2611130143-night-reputation-walkthrough.md`

**Sign-off:** Yes, conditional — implementation is faithful, verified and deterministic; the one behavioural defect is a one-expression fix.
