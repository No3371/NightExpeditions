# Patch: night-ledger-totals

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch step)
> **Parent:** 2611122348-night-ledger-totals-plan.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 2
> **Directive:** Execute the whole plan 2611122348-night-ledger-totals-plan.md
> **Source Plan:** 2611122348-night-ledger-totals-plan.md
> **Result:** Success

---

## Summary

`run_end` adds the four `run.ledger_*` counters into own-pack `memory.ledger_*` totals on every ending. `ledger_boss` gains four "again" cases reading those totals (en + zh). Two memory rows appended to `sim.json`. README gains a Ledger of the Night section. Code commit: 301e974. Hunks applied exactly as planned; no deviation.

---

## Changes

**File:** `ExpeditionFramework/kit.json` — Modified. 4 `add`s into `memory.ledger_*` + comment after `ledger_log` in `night.on.run_end`, outside the outcome `cond`.
**File:** `ExpeditionFramework/rules.json` — Modified. Comment on totals; 4 `ne_ledger_boss_*_again` cases, each directly above its per-run case.
**File:** `Localization/en.csv`, `Localization/zh.csv` — Modified. Header + 4 keys each (24 `ne_ledger_*` per locale). New lines CRLF.
**File:** `sim.json` — Modified. Rows 24 (`ne_sump` random carry, seed 2001) and 25 (`ne_annex smg-5med greedy` high start, seed 2002) appended; rows 1-23 untouched.
**File:** `README.md` — Modified. `## Ledger of the Night` (+ `### Across nights`), Testing note, Differences bullet.

**Why:** Sprint piece 2 (carried totals) and the ledger part of piece 4 (README).

---

## Verification

Framework @ `06308ba` (`main`), gates run against the work-root.

```
V1  lint --strict: lint night_expeditions_reborn: 0 error(s), 0 warning(s); exit 0
V2  run --runs 4000: ef-sim night_expeditions_reborn: all checks passed (packing 6/0, loot 2/0); no "memory." lines
V2b first 23 ^ne_ rows vs baseline: diff empty (identical); WARN set identical
V2c ^ne_ rows: 25
    new rows: ne_sump random0+random1+random2 random 4000 20.3% 65.2% 34.8% | ne_annex smg-5med greedy 4000 51.6% 31.7% 68.3%
V3  4 memory writes, all kit.json
V4  4 / 4 / 0     V4b order as planned
V5  24 / 24 / 4 / 4 / 0
V6  1 '-' line (old last row), 7 '+' lines
V7  1 / 1 / 1 / 1   V8 no output   V9 no output
V10 6 files changed
```

**Judgment checks:** "again" lines and README prose applied verbatim from the plan; not re-reviewed beyond that.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611122348-night-ledger-totals-plan.md | Source plan | Status Complete, `[PATCHED]` steps, moved to closed/ |
| 2611122249-night-ledger-sprint.md | Sprint nav | Not touched (sprint step absorbs) |

---

## Notes

- Framework working tree showed one modified `.projex/` doc (unrelated); framework code clean at `06308ba`, A3 no longer applies.
- `stage-n-commit` lint rejected the first long subject (81 chars); shortened.
