# Patch: night-reputation-reads-card-wording

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch subagent, orchestrated)
> **Parent:** 2611132308-night-reputation-reads-audit.md
> **Related Projex:** 2611132234-night-reputation-reads-plan.md
> **Directive:** Patch audit Minor findings 1 (sweep card promises a patrol that depth collision may drop) and 4 (README Differences bullet over-long). Findings 2 and 3 left alone (3 is a human design call).
> **Source Plan:** Direct
> **Result:** Success

---

## Summary

Sweep card help text now says a patrol is "likely" on the way, matching the peddler and stranger cards: `schedule pool/at` keeps an already-due depth, so the room can be dropped. README Differences bullet rewrapped to the file's width. Text only; no data or rules changed.

---

## Changes

### Sweep card help text

**File:** `Localization/en.csv`, `Localization/zh.csv`
**Change Type:** Modified
**What Changed:**
- `ne_forecast_word_security_help` en: "a patrol is on your way" → "a patrol is likely on your way"
- same key zh: "路上会碰到一支巡逻队" → "路上很可能会碰到一支巡逻队"

**Why:** card must not promise a room that may not be scheduled. Retry-at-another-depth rejected: needs rules change and sim re-baseline for a Minor nit.

### README Differences bullet

**File:** `README.md`
**Change Type:** Modified
**What Changed:**
- NER-nights-move-reputation bullet wrapped from one ~230-char line to three lines, text unchanged.

**Why:** matches the surrounding wrapped bullets.

---

## Verification

**Method:** strict lint on the worktree (en/zh parity included). Sim not re-run: only text values changed, no data file touched beyond text.

**Result:**
```
lint night_expeditions_reborn: 0 error(s), 0 warning(s)
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611132308-night-reputation-reads-audit.md | Parent | Findings 1 and 4 addressed (commit 9be7826); 2 and 3 remain open |

---

## Notes

- The code commit's `Projex:` trailer names this filename; the document was renamed to match it after the scaffold chose a different timestamp.
