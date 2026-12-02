# Patch: CSV vanishing quotes

> **Status:** Complete
> **Author:** Claude Opus 5.5 (subagent, depth 1)
> **Parent:** Orchestrator
> **Directive:** Strip the quotes that only vanish from NE `Localization/en.csv` lines; inner `""` → `"`. Keep triple-quoted visible-dialogue lines and edge-space lines. Check ja.csv/zh.csv for the same pattern.
> **Source Plan:** Direct (user ruling, 2611302101-decisions-to-review-memo.md § Rulings: vanishing quotes go)
> **Result:** Success
> **Related Projex:** 2611302101-decisions-to-review-memo.md

---

## Summary

Game and `ef-sim` both trim a CSV value, then strip one pair of surrounding quotes and turn `""` into `"` inside them (EF `docs/text.md` § The CSV files: "write text bare"). 31 en.csv values were wrapped in quotes that did nothing but vanish. Removed them; displayed text unchanged byte for byte. Prior finding (31 lines) re-verified: 26 customer rumour lines + 5 narration lines with a doubled-quote shout inside.

---

## Changes

### English text

**File:** `Localization/en.csv`
**Change Type:** Modified
**What Changed:**
- 26 rumour lines unwrapped (lint warned on these): `rumour_lead_arrive_2|3`, `rumour_lead_done_2|3|4`, `rumour_lead_dismiss_1|4`, `rumour_ne_sump_*` (8), `rumour_ne_annex_*` (8), `rumour_ne_foundry_*` (3) — lines 1008–1064
- 5 narration lines unwrapped, inner `""` → `"` (lint did not warn: its check skips values containing `""`): `ne_annex_branch_take` (1081), `ne_annex_branch_trap` (1090), `ne_enemy_ringleader_paid` (1116), `ne_commissary_intro` (1224), `ne_commissary_watch_found` (1237). The two commissary lines end in a spoken quote (`..."""`), so their outer quotes vanished too
- Kept: 5 triple-quoted dialogue lines (`ne_event_stranger_known_room|boss`, `ne_enemy_wrecker_chief_toll`, `ne_enemy_ringleader_toll`, `ne_enemy_scrap_boss_toll`) and 10 edge-space HUD pieces
- CRLF kept; 123607 → 123535 bytes; 31 lines changed

**Why:** User ruling: the vanishing quotes go. Bare text is the documented form; lint warns on the wrapped form.

### ja.csv / zh.csv

No change. Neither has a vanishing-quote line: only the same 10 edge-space lines are quoted.

---

## Verification

**Method:** Scripted parse of every value with the game's rule (trim → strip one quote pair, `""`→`"` → `\n`) before (`HEAD`) and after; `ef-sim lint` NE and BH; `tools/rumour_keys.py`; `tools/zoh_members.py`.

**Result:**
```
keys equal True 1307 values equal True crlf-only True
lint night_expeditions: 0 error(s), 4 warning(s)      (was 30: the 26 quote warnings gone)
lint butcher_hunt: 0 error(s), 0 warning(s)           (--strict --with ../NightExpeditions)
rumour keys: 49 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0
zoh members: 15 lookups ... problems: 0
```
Text-only change: no sim row reads CSV text, so digests are not affected.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611302101-decisions-to-review-memo.md | Ruling source (outside this repo, read only) | None |

---

## Notes

- The 4 remaining lint warnings predate this patch and are out of scope: `ja.csv`/`zh.csv` `ne_enemy_knifer_miss_0` and `ne_enemy_slag_bot_miss_0` carry `{0}` where en.csv has none.
- Lint's vanishing-quote check skips any value containing `""`, so a narration line with an inner shout wrapped in quotes that vanish goes unreported (the 5 above). An EF lint refinement could catch it; not done here.
