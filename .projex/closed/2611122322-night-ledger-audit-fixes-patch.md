# Patch: night-ledger-audit-fixes

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (fix-patch step, sprint iteration 1)
> **Parent:** 2611122319-night-ledger-counters-audit.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 1
> **Related Projex:** 2611122319-night-ledger-counters-audit.md | 2611122313-night-ledger-counters-patch.md | 2611122249-night-ledger-sprint.md
> **Directive:** Fix findings F1–F6 of the counters audit (decisions fixed by the caller)
> **Source Plan:** Direct
> **Result:** Success

---

## Summary

Counter meanings now match their trigger sources. Greed lines fit pulls, robbing, finishing and heavy-bag searching; fair peddler barters no longer raise `ledger_debts`; a knocked-out night has its own log line. Text and counter removals only — no RNG, no roll/DC/loot change.

---

## Changes

### Localization (`Localization/en.csv`, `Localization/zh.csv`) — F1, F3, F4, F5

**Change Type:** Modified
- F1: reworded `ne_ledger_boss_greed`, `_boss_mixed`, `_final_greed`, `_log_mixed`, `_log_greed` in en + zh to "reached for more than needed / your share" wording, no heavy-bag imagery. `_final_mixed` left as is (already source-neutral: "everything you took on the way").
- F3: new key `ne_ledger_log_down` (en + zh), after `_log_even`.
- F4: zh `ne_ledger_boss_greed` rewritten without the ambiguous `它` (subject is now the player's reach, `{0}` sees it).
- F5: zh `ne_ledger_log_noise` now `半个城区` to match en "Half the district". `_final_noise` already matched on "a block".

### `ExpeditionFramework/events.json` — F2

**Change Type:** Modified
- Removed `ledger_debts` add from `after_counter`, `peddler.food`, `peddler.smokes`. Standoff bribe/smokes, claimant and hand_back settle untouched.

### `ExpeditionFramework/rules.json` — F3, F6

**Change Type:** Modified
- `ledger_log`: `{ "when": "run.outcome_knocked_out", "text": "ne_ledger_log_down" }` placed first, so it precedes the mixed/greed/even/fallback cases (per directive). Deviation from audit wording: audit suggested after debts/mercy; a knock-out now wins over mercy/debts/noise too. The `!run.outcome_knocked_out` guard on `_log_quiet` is now redundant but harmless.
- F6: one-line comment above `effects.alarm` (noise clamped non-negative, lowering alarm never refunds it).

### `ExpeditionFramework/kit.json` — F6

**Change Type:** Modified
- One-line comment above the `search` choice (heavy-bag searching counts toward greed). Both files already carry `//` comments in this style, so F6 applied.

---

## Verification

**Method:** `lint --strict` on the work-root; `run --runs 4000`; `^ne_` rows vs `ner-ledger-baseline-4000.txt`.

**Result:**
```
lint night_expeditions_reborn: 0 error(s), 0 warning(s)
ef-sim night_expeditions_reborn: all checks passed (4000 runs; packing 6/0 failed, loot 2/0 failed)
23 ^ne_ rows: identical to ner-ledger-baseline-4000.txt (diff empty)
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611122319-night-ledger-counters-audit.md | Parent audit | Conditions ticked, resolution line per finding added |

---

## Notes

Commit `b9586b7` carries the code. Piece 2 (carried totals) can now mirror the counters without inheriting the F1/F2 misfires.
