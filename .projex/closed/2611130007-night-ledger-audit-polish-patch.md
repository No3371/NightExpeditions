# Patch: night-ledger-audit-polish

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (fix-patch step)
> **Parent:** 2611130004-night-ledger-totals-audit.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 2
> **Directive:** Fix findings 1-4 of 2611130004-night-ledger-totals-audit.md (finding 5 accepted as is)
> **Source Plan:** Direct
> **Result:** Success

---

## Summary

Four Low audit findings fixed in code commit `b9589b7`: plural-night claims in three "again" lines, stale `rules.json` comment, weak row 24 mins, zh greed wording. Text, comment and test-strength only; no balance change.

---

## Changes

### "again" lines (en + zh)

**Files:** `Localization/en.csv`, `Localization/zh.csv` (lines 849, 851, 852)
**Change Type:** Modified
**What Changed:**
- greed en: "Night after night you reach for more than you need" → "You've reached for more than you need before"
- debts en: "on other nights too" → "before too"; noise en: "as on nights before" → "as you have been before"
- zh: 一夜又一夜… → 以前你就总是…; 别的夜里 → 以前; 之前那些夜晚 → 以前
- zh greed second sentence loot-framed: "现在只剩 {0} 还没拿下" → "{0} 身上的东西，是你今晚还没拿到的"

**Why:** Thresholds count acts, so one earlier night satisfies them; "before" is always true. "拿下" read as taking the boss itself.

### Comment

**File:** `ExpeditionFramework/rules.json` (ledger comment above `ledger_boss`)
**What Changed:** "read back only by these three lines" → "read back by the three lines below (and by run_end, which adds them into the carried totals)".
**Why:** `run_end` reads the counters too.

### Row 24 mins

**File:** `sim.json` (row 24, `ne_sump` random bot, seed 2001)
**What Changed:** `ledger_mercy`, `ledger_greed`, `ledger_debts` min 5 → 20. Noise min 500 unchanged.
**Why:** A one-counter `set` typo could pass at 5. Audit probe: mercy 17 / greed 19 / debts 67 at 300 runs, so 20 is far below the 2000-run totals (~100+); the row is seed-deterministic and passes at both run counts.

---

## Verification

**Method:** Gates run from a clean export of framework `main` (`bdf3b12`; framework checkout had another session's uncommitted edits), export deleted afterwards.

**Result:**
```
lint --strict: 0 error(s), 0 warning(s)
run (default, 2000/row): ef-sim night_expeditions_reborn: all checks passed
run --runs 4000: all checks passed (both memory rows included)
first 23 ^ne_ rows vs ner-ledger-baseline-4000.txt: identical (diff empty)
WARN set vs baseline: identical (12 bots.careful/greedy "never picked an option")
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611130004-night-ledger-totals-audit.md | Parent audit | Conditions ticked; finding 5 noted accepted |

---

## Notes

- ef-sim prints pass/fail for memory mins, not observed values; margin rests on the audit probe plus pass at 2000 and 4000.
- Framework `main` moved from `0c9360b` to `bdf3b12` since the sprint facts were recorded; gates were run against `bdf3b12`.
