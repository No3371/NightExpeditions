# Patch: night-ledger-rival-fixes

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch step, sprint iteration 3 fix round)
> **Parent:** 2611130100-night-ledger-rival-audit.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 3
> **Directive:** fix findings F1-F5 of 2611130100-night-ledger-rival-audit.md
> **Source Plan:** Direct (audit findings)
> **Result:** Success
> **Related Projex:** 2611130100-night-ledger-rival-audit.md | 2611130031-night-ledger-rival-plan.md | 2611130045-night-ledger-rival-patch.md

---

## Summary

Code commit `8a6e3f5`. F1 | F2 | F4 | F5 fixed; F3 accepted. Surrendering Kade now moves `rival_spared`, so rows 26-27 fail on it. Kade eligible from room 3 (was 2), about one night in four (was three).

---

## Changes

**`ExpeditionFramework/rules.json`**
- `spare`: new `if self.#rival → rival_outcome 2` after the enforcer branch (F1).
- `room_fight`: `run.depth >= 3` (F5). Comment: "third room on", "one night in four".

**`ExpeditionFramework/enemies.json`**
- `ne_enemy_rival` comment: not tagged `enforcer` on purpose; with the tag his walk-aways would run `rival_begin` and `spare` would treat him as plain (F5).

**`sim.json`**
- Row 26: `rival_fled` min 5 → 55, `rival_won` 2 → 15. Row 27: `rival_fled` 5 → 55, `rival_won` 2 → 25 (F2).

**`README.md`**
- Testing: rows 24-27 described exactly (Sump carries; Annex row 25 does not carry; row 26 carry from no rival; row 27 carry from one spare, `rival_spared` must stay 1); no "never gives up again" overclaim (F1/F4).
- Rival section: `rival_met` also counts bribe / sneak / smokes / bait meetings with no ending (F4); "third room", "one night in four" (F5).

---

## Verification

**Gates (work-root):** lint `--strict` 0/0 | 4000 `all checks passed`, 0 FAIL | first 23 `^ne_` rows identical to `ner-ledger-baseline-4000.txt` | rows 24-25 unchanged (20.3% / 51.6%) | WARN set identical (12 lines) | default 2000 `all checks passed`. New rows 4000: 26 annex careful 38.9/14.1/85.9, 27 foundry greedy 45.2/36.6/63.4.

**Measured Kade counts** (depth 3, rows 26 / 27): 2000 runs met 552 / 538, fled 72 / 72, won 26 / 37; 4000 runs met 1105 / 1110, fled 141 / 148, won 41 / 77. met 552 of 2000 = 28% of nights, so "about one night in four".

**Mutants** (scratch copies, rows 26-27 only, final mins; deleted afterwards):

| Mutant | 2000 | 4000 |
|--------|------|------|
| Kade `behavior` → `person_melee` | FAIL spared (28 / 21) and fled (40 / 46) | FAIL spared (51 / 41) |
| same mutant without the `spare` fix | FAIL fled only | PASS (fled 80 / 95) — the F1 fix is what catches it at 4000 |
| no KO `rival_beat_you` | FAIL won 5 < 15, 15 < 25 | FAIL row 26 won 9 < 15 |
| no escape (flee, smoke) `rival_beat_you` | FAIL row 27 won 22 < 25 | PASS (won 32 / 42) |
| unmutated | pass | pass |

**Status:** PASS

---

## Deviations

- F2: audit expected no-escape-hooks won ≈ 10; with depth 3 and the new RNG stream row 26 won is 26 base / 21 no-escape, so the escape hooks are not separable on row 26. Row 27 min 25 catches them at 2000 only. Row 27 `rival_won` min raised too (not asked) to bind the KO hook there. Mins fit the default 2000 runs; at 4000 they still pass with margin but bind less.
- F3 accepted: `rival_last` is a single final value (1-4) after the run; min/max 1-4 already there and no cheap expect can tell "stuck at 1" from a real ending. Static trace stands.
- F5 depth change shifted rows 26-27 numbers as expected (met 660 → 552 at 2000).

---

## Impact on Related Projex

| Document | Update Made |
|----------|-------------|
| 2611130100-night-ledger-rival-audit.md | Conditions updated with fix status |
