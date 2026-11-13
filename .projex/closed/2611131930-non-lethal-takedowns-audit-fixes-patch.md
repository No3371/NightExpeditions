# Patch: Non-Lethal Takedowns Audit Fixes

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch subagent)
> **Parent:** 2611131920-non-lethal-takedowns-audit.md
> **Related Projex:** 2611131903-non-lethal-takedowns-plan.md | 2611131903-non-lethal-takedowns-log.md
> **Directive:** Fix the three minor findings of the non-lethal-takedowns audit.
> **Source Plan:** Direct (audit findings; plan 2611131903-non-lethal-takedowns-plan.md already executed)
> **Result:** Success

---

## Summary

Audit minors: (1) committed sim never fired `strip` / `finish_off`; (2) `ne_down_soft_boss` claimed "out cold" though a boss still dies and drops; (3) log said balance moved <= 1.1, measured 1.2. All three fixed. Commit `2ebcc34`.

---

## Changes

### sim.json

**Change Type:** Modified
- New bot `finisher`: copy of `greedy` with the `strip` rule replaced by `finish_off`.
- Two rows appended after existing rows (so earlier rows keep seed and stream): `ne_annex` / `pack_baton` / `greedy` seed 2007 (expects `rep_gain_security` 1..200, exercises `strip` and the security term); `ne_annex` / `pack_baton` / `finisher` seed 2008 (`finish_off`, `rep_gain_security` <= 200).

**Why:** `pack_baton` is the only kit that softly downs humans, so only it reaches the `subdued` event. Greedy's existing `strip` rule had no such kit.

### Localization/en.csv, Localization/zh.csv

**Change Type:** Modified
- `ne_down_soft_boss`: en "goes down and stays down, out cold. Whatever..." → "goes down and doesn't get up. Whatever..."; zh drops "昏死过去".

**Why:** Boss and Kade take the lethal path (combat.json `run.soft && self.#human && self.#boss` case); the line must not imply survival. README already says so.

### .projex/2611131903-non-lethal-takedowns-log.md

**Change Type:** Modified
- Two balance figures "1.1" → "1.2" (measured max on random rows).

---

## Verification

**Method:** strict lint; 4000-run sim (`ner-patch-4000.txt` in scratchpad); compared `^ne_` rows to `ner-nonlethal-4000.txt`.

**Result:**
```
lint: 0 error(s), 0 warning(s)
sim: exit 0, "all checks passed", no FAIL
first 29 ne_ rows: identical to pre-patch run
new rows: annex pack_baton greedy 4000 cleared 11.2% KO 50.1% extracted 49.9%; finisher 10.7% / 51.0% / 49.1%
warnings: 13 -> 20; greedy[14] (strip) and finisher[14] (finish_off) no longer warn, i.e. both fire
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611131920-non-lethal-takedowns-audit.md | Parent | none (frozen record) |
| 2611131903-non-lethal-takedowns-log.md | Execution log | balance figure 1.1 → 1.2 |

---

## Notes

- Warning count rose because `finisher` duplicates greedy's already-dead rules (indices 3, 4, 8, 9, 16, 20) plus 12 and 21 that are dead only for it; the `bots` section carries them as copies. Trim if the noise matters.
- The loss/flee clear and soft-boss paths stay unasserted by sim (audit's "Missing", not among the three findings).
