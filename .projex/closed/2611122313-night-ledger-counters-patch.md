# Patch: night-ledger-counters

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch step, sprint iteration 1)
> **Parent:** 2611122306-night-ledger-counters-plan.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 1
> **Directive:** Execute the whole of 2611122306-night-ledger-counters-plan.md (plan-execution mode)
> **Source Plan:** 2611122306-night-ledger-counters-plan.md
> **Related Projex:** 2611122306-night-ledger-counters-plan.md | 2611122249-night-ledger-sprint.md
> **Result:** Success

---

## Summary

Added four per-run counters (`run.ledger_mercy`, `_greed`, `_noise`, `_debts`) raised at existing choices, three read-back effects (`ledger_boss`, `ledger_final`, `ledger_log`) with call sites at boss intro, boss win / boss-away search, and run end, and 19 `ne_ledger_*` keys in en + zh. Text and counters only; no roll, DC, loot or alarm value changed. All hunks applied exactly as the plan's diffs, via an exact-string replace script that asserted one match per anchor (two for the shared `stranger_fate` line) and preserved CRLF.

---

## Changes

### Counter writes

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/events.json`, `ExpeditionFramework/kit.json`
**Change Type:** Modified
**What Changed:**
- `rules.json` `effects.alarm`: also `add run.ledger_noise max(0, arg.n)`; `claimant` adds a debt.
- `events.json`: mercy at `surrender.spare`, `stranger.give`, `stranger.food`, `standoff.feed`, `standoff.hand_back`; greed at `surrender.finish`, `stranger.rob`, `peddler.rob`, `slots.pull10/25/50`; debts at `after_counter`, `standoff.bribe`, `standoff.smokes`, `peddler.food`, `peddler.smokes`, settled by `hand_back`.
- `kit.json` `night.search`: adds `val.heavy_bag` greed.

**Why:** The ledger records how the night was played at the choice itself.

### Read-back effects and call sites

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/events.json`, `ExpeditionFramework/kit.json`
**Change Type:** Modified
**What Changed:**
- `rules.json`: `boss_appears` calls `ledger_boss`; new effects `ledger_boss`, `ledger_final`, `ledger_log` (cases, first match wins, no `variants`).
- `combat.json` boss-win block and `events.json` `boss_away.search` call `ledger_final`; `kit.json` `run_end` calls `ledger_log` after the outcome `cond`.

**Why:** One definition per read-back place, called from every path into it.

### Localization

**Files:** `Localization/en.csv`, `Localization/zh.csv`
**Change Type:** Modified
**What Changed:** 19 `ne_ledger_*` rows + English header comment appended to each, CRLF kept, Chinese written in zh.

**Why:** Player-facing text for the three read-back effects.

---

## Verification

**Method:** Plan V1-V7 against this work-root; lint and 4000-run sim from the framework folder.

**Result:**
```
V1 lint --strict: lint night_expeditions_reborn: 0 error(s), 0 warning(s); exit 0
V3 writes: mercy 5, greed 7, noise 1, debts 7
V4 calls: ledger_boss 1, ledger_final 2, ledger_log 1
V4b counters read per effect: 4 / 4 / 4
V5 randomness in added lines: only the combat.json find_credits jackpot line (gained trailing comma)
V5b run.alarm lines: old one-line alarm effect removed, same set statement moved onto its own line
V6 keys: en 19, zh 19
V7 diff --stat: 6 files (combat, events, kit, rules json; en, zh csv)
V2 sim --runs 4000: ef-sim night_expeditions_reborn: all checks passed; exit 0
V2b diff of 23 ^ne_ balance rows vs baseline: identical (empty diff)
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611122306-night-ledger-counters-plan.md | Source plan | Marked executed, set Complete, moved to closed/ |
| 2611122249-night-ledger-sprint.md | Sprint nav | Not updated by this step (iteration bookkeeping belongs to the sprint step) |

---

## Notes

- Plan Acceptance table row C1 reads "6 / 7 / 1 / 7"; C1 and V3 say mercy 5. Five is correct (spare, give, food, feed, hand_back) and is what was verified.
- No deviation from the plan's edits.
