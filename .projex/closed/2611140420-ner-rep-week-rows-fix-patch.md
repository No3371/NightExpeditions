# Patch: ner-rep-week-rows-fix

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch step)
> **Parent:** 2611140329-ner-rep-week-intel-sim-rows-audit.md
> **Related Projex:** 2611140329-ner-rep-week-intel-sim-rows-audit.md | 2611140220-ner-rep-week-intel-sim-rows-plan.md | 2611140220-ner-rep-week-intel-sim-rows-log.md
> **Directive:** Fix audit Significant 1 + 2 (row 2013 doesn't test week rollover, budget reset or 200 cap) with real tests; prove each bites by mutation.
> **Source Plan:** Direct (audit condition)
> **Result:** Success

---

## Summary

Audit finding: row 2013 (seed 2013, `days`, day 6) passed with the weekly reset removed, the week divisor `/7` → `/700`, or the `200 - spent` cap removed. Fix: two appended rows (seeds 2015, 2016) test those three rules; row 2013 loses its vacuous `max 200` clauses; README describes exactly what is asserted. No NER content touched.

Design call: an exact `rep_week` in a `days` row depends on the run count (`--runs` overrides every row; day 6 + 2 runs → 1, + 4000 runs → 572). So the week test is a **non-days** row on a fixed `game.day: 14`: week = 14/7 = 2 on every night, result identical at any `--runs`. The audit's short-`days` suggestion was dropped for that reason.

## Changes

**File:** `sim.json` | **Change Type:** Modified
- Row 2013: `expect` cut to `rep_week min 1` + `rep_gain_upper 0`; the four `rep_gain_* max 200` clauses removed (only the last week's gain was observed; cap now tested by 2016).
- Row 2015 (new, Annex, random, `game.day 14`, `memory.start { rep_week: 0, rep_gain_upper: 150 }`, carry): expects `rep_week` exactly 2, `rep_gain_upper` exactly 0. Rule basis: `kit.json` week reset sets `memory.rep_week = game.day / 7` and zeroes all four `rep_gain_*` when they differ; Annex is not upper turf (upper settle `n` needs `run.turf_upper`), so nothing refills upper's budget.
- Row 2016 (new, Annex, random, day 0, `memory.start { rep_gain_lower: 150, rep_gain_security: 150 }`, carry): expects `rep_week` 0, lower and security each in 150..200. Rule basis: week 0 = 0/7 so no reset; gains only add (min 150); `rules.json` `rep_settle` cuts a gain to `max(0, 200 - spent)` (max 200).
- Appended after existing rows: no other row's seed moved.

**File:** `README.md` | **Change Type:** Modified
- "last six" → "last eight" (23 + 8 + 8 = 39 rows).
- Row 2013 text: "the week counter moves on (`memory.rep_week` at least 1; not which week)", the "every weekly budget stays within 200" claim removed.
- New text for 2015/2016 matching their assertions exactly.
- One-line Minor fix (audit 3): "both run the standing reads past 50 either way" → "the in-run standing reads past 50 are played but not asserted".

## Verification

Run from EF `main` @ `6b99edf` (ef-sim only). Mutants are scratch copies in the scratchpad (`audit\mut\P1..P5`), default 2000 runs; worktree untouched.

| Mutation | Caught by | Result |
|---|---|---|
| weekly reset of the four `rep_gain_*` removed | row 2015 (`runs[37]`) | `rep_gain_upper should be 0, got 150` |
| week divisor `/7` → `/700` (both places) | row 2015 | `rep_week should be 2, got 0`; `rep_gain_upper should be 0, got 150` |
| `200 - spent` cap removed (`rules.json`) | row 2016 (`runs[38]`) plus 2005/2007/2008/(27,29,30) | `rep_gain_lower ... got 321`, `rep_gain_security ... got 1679` |
| upper reset alone removed | row 2015 | `rep_gain_upper should be 0, got 150` |
| `memory.rep_week` set deleted | rows 2013 (`runs[35]`) and 2015 | `rep_week should be at least 1, got 0` / `should be 2, got 0` |

Gates:
- `lint --strict`: 0 error(s), 0 warning(s).
- `run --runs 4000`: 39 `^ne_` rows, 0 FAIL, `ef-sim night_expeditions_reborn: all checks passed`.
- First 31 `^ne_` lines byte-identical to `ex\ner-before.txt` (pre-change baseline).
- NER csproj not built.

**Status:** PASS

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611140329-ner-rep-week-intel-sim-rows-audit.md | Parent audit | Condition (strengthen 2013 or soften wording) met; not edited (close handles it) |
| 2611140220-ner-rep-week-intel-sim-rows-plan.md | Source plan | none; its "week rollover" rationale is now backed by rows 2015/2016 |

## Notes

- Audit Minor 3 (in-run band reads unasserted): README wording corrected only; a real assertion left alone per directive.
- Row 2013 stays as a multi-week `days` smoke (week counter advances, upper never moves); exact week and reset live in 2015.
