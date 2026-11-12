# Audit: night-ledger audit fixes (re-audit)

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (re-audit step, sprint iteration 1)
> **Parent:** 2611122322-night-ledger-audit-fixes-patch.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 1
> **Related Projex:** 2611122319-night-ledger-counters-audit.md | 2611122322-night-ledger-audit-fixes-patch.md | 2611122306-night-ledger-counters-plan.md | 2611122249-night-ledger-sprint.md

> **Audit Date:** 2026-11-12 | **Auditor:** Claude Sonnet 5.5
> **Subject:** fix commit `b9586b7` (5 files) vs findings F1–F6 of 2611122319-night-ledger-counters-audit.md, plus the iteration objective (plan 2611122306-night-ledger-counters-plan.md)

---

## Audit Summary

**Claim:** F1–F6 resolved in en + zh; text and counter removals only; gates unchanged.

**Verdict:** Verified.

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:** none blocking; two Low notes (see Findings).

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|---|---|---|---|
| F1 greed text covers all greed sources | `git show b9586b7 -- Localization`; en/zh `ne_ledger_boss_greed`, `_final_greed`, `_boss_mixed`, `_log_greed`, `_log_mixed` | ✓ | No remaining "bag" / "carry" / `包` / `拿尽` wording. New text ("reached for more than you needed/your share"; `伸手拿得比需要的多`) fits slot pulls, robbing, finishing and searching. `_final_greed` "You took what you could, and you are still looking for more" is looser but not wrong for any source |
| F2 fair barter no longer debts | `events.json` `after_counter`, `peddler.food`, `peddler.smokes`: `ledger_debts` add removed | ✓ | Remaining debt sources, grep `ledger_debts`: `bribe`, standoff `smokes`, claimant add (`events.json`), one add in `rules.json` (the claimant/owner effect before `standoff`), settle in `hand_back`. All favour or owed-money cases |
| F3 knock-out log line | `rules.json` `ledger_log` first case `run.outcome_knocked_out` → `ne_ledger_log_down`; key in en + zh | ✓ | `run.outcome_knocked_out` is the same flag `run_end` branches on in `kit.json` |
| F4 greed pronoun ambiguity | en/zh `ne_ledger_boss_greed` rewritten, no `它`/"It" | ✓ | `{0}` is now the sole subject of the second sentence; reads clean |
| F5 noise scale mismatch | zh `ne_ledger_log_noise` `半个城区` vs en "Half the district" | ✓ | `ne_ledger_final_noise` ("within a block") unchanged and same in both locales |
| F6 comments | `rules.json` `effects` → `alarm`; `kit.json` `search` | ✓ | See Source Hygiene |
| 20 keys en = zh | `grep -c '^ne_ledger'` | ✓ | 20/20 (19 + `ne_ledger_log_down`); both files 847 lines |
| No new randomness | diff of `ExpeditionFramework/*` | ✓ | only removals, one new case, two comments; no `dice(`/`roll`/`random` added |

---

## Objective Verification

### Iteration objective: per-run ledger set by choices, quoted by boss intro, final room, closing log

**Evidence:** `rules.json` (`ledger_boss`, `ledger_final`, `ledger_log`, `effects.alarm`), `events.json`, `kit.json`, `en.csv`, `zh.csv`.
**Findings:** Wiring unchanged by the fix; call sites and reach as traced in the first audit remain valid (fix touched only data values, one case, comments). Counter meanings now match their lines, which settles the precondition the first audit set for sprint piece 2 (carried totals mirroring these counters).
**Verification:** ✓ Verified.

---

## Regression Gates (fresh runs, work-root @ `1e9ced6`)

- Lint `--strict`: `0 error(s), 0 warning(s)` ✓ (includes zh vs en key parity)
- Sim 4000 runs: `all checks passed` ✓
- `^ne_` rows: 23 rows, byte-identical to `ner-ledger-baseline-4000.txt` ✓ (as expected: no RNG consumed, and removed debt adds / text have no balance effect)
- WARN lines: 12 in the fresh run, `diff` against baseline WARN lines empty ✓ (the same pre-existing set; fixer had not compared them)

---

## Knock-out log case judgment (deliberate deviation: first case in `ledger_log`)

**Placement.** Audit F3 suggested after the debts/mercy cases so character lines win. Fixer put it first, so a knock-out beats mercy, debts, noise and greed/mixed lines.

**Judgment: reads right; accept.**
- Player sequence on a knock-out is: `ne_night_knocked_out` ("knocked out in {area}") → `ne_night_kit_lost` → ledger line. `ne_ledger_log_down` ("You did not walk out of that night, and what you carried did not either.") follows directly and states the same event in the ledger's register. It matches `run_end`: knock-out runs `lose_found`, wound major, `lose_items`.
- Any other first-order choice reads worse: a mercy/debts/noise line right after kit loss ("Someone walked away better off for meeting you.") is not wrong but is tonally odd in the same block, and the prior state already excluded `_log_quiet` for knock-outs. One consistent knock-out line is simpler than per-counter exceptions.
- Cost: a merciful or loud night that ends in a knock-out loses its mercy/noise line. Acceptable; the night's last word being the knock-out is the story, and the boss/final lines (which are not affected) already quoted the counters earlier when the boss was reached.
- Wording nit (Low): "did not either" is slightly absolute — `lose_items` has `per_cell 10, max 90`, so some kit may remain. Reads as narration, not a stat claim.

---

## Source Hygiene

**Scope:** Diff only (`git show b9586b7 -- . ':(exclude,glob)**/.projex/**'`)

| Rule | Location (symbol) | Quote | Severity |
|---|---|---|---|
| — | none | present-tense, no projex ids, no `file:ln`, no plan shape | OK |

**Rule 6 gaps:** none.
**Rule 6 vacuity:** `kit.json` → `search` action comment — "Searching with a heavy bag counts toward the night's greed (val.heavy_bag adds to run.ledger_greed)." states what, names no rejected alternative or trap. Low; the site is self-explanatory (what, not why) so no reader is misled. `rules.json` → `effects.alarm` comment names the trap (lowering alarm would refund noise) ✓.
**Rationale promotion:** none needed for code; counter meanings live in the plan, README piece is sprint piece 4.
**Commit composition:** 1 code commit — typed subject `fix(ledger)` ✓ | type matches diff ✓ | `Projex: 2611122322-night-ledger-audit-fixes-patch` ✓ (1/1). Informational.
**Trailer survival on branch:** 2/9 recent commits carry code trailers (branch holds only doc/sprint commits otherwise, exempt); channel alive.

---

## Findings

### Critical: none
### Significant: none
### Minor
- **N1** (Low) `kit.json` `search` comment is a what-comment; optional rationale ("counted here so a heavy-bag search reads as greed, like pulls and robbing"). No action required.
- **N2** (Low) `ne_ledger_log_down` "did not either" slightly absolute; leave.

### Positive
- All six findings resolved with text and deletions only; gates byte-identical.
- The fixer's zh text is idiomatic and parallels en.

---

## Final Verdict

**Status:** Accept

- Completeness: High | Correctness: High | Quality: High | Value: High

**Sign-off:** Yes — F1–F6 verified resolved in en + zh, no regressions, iteration objective met; sprint may proceed.
