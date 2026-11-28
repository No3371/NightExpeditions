# Patch: Peddler Prices

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** User
> **Directive:** User feedback: "Peddler's merchandise should gain a small discount for it to be desirable; they should also pay slightly less for player's goods."
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2611290516-cart-price-rates-patch.md (ExpeditionFramework, adds `asks_percent` / `pays_percent`)

---

## Summary

Peddler cart priced with EF's new cart fields. Normal: asks 85, pays 80. Wary (robbed and not refused, or black market ≤ -50): asks 100, pays 60. Before: asks 100, pays value + shop retail markup (Cozy 120, Normal 115, Hard/Challenge 100) → selling to him beat his own prices, and buy-then-sell-back paid until his purse ran dry.

Why 85/80 (not 85/85): 85/85 is break-even per round trip, so any bargain-screen deal (Final-stage, multiplies) or stacking line tips it into a small pump; a 5-point spread absorbs that. 15% off = clear reason to stop; 80% = still a usable outlet mid-night for cash and bag space. No `docs/balance.md` peddler numbers existed; ef-sim has no item values, so prices do not move sim rows.

## Changes

### Cart + counter info
**File:** `ExpeditionFramework/events.json` — Modified
- New `values`: `peddler_asks` = `run.peddler_wary ? 100 : 85`, `peddler_pays` = `run.peddler_wary ? 60 : 80` (lines 11-19).
- `peddler_cart`: `asks_percent: val.peddler_asks`, `pays_percent: val.peddler_pays` (lines 24-25). Evaluated at `new_cart`, after `run.peddler_wary` is set in `peddler.enter`.
- `counter` choice: `info` line `ne_event_peddler_counter_info` with both values (line 1053).

### Text
**Files:** `Localization/en.csv`, `Localization/ja.csv`, `Localization/zh.csv` — Modified (line 745 each)
- `ne_event_peddler_counter_info`: en "Sells at {0}% of value, pays {1}% for yours" | ja "売値は価値の{0}%、買取は{1}%" | zh "售价为价值的{0}%，收购价为{1}%".

### Rules
**File:** `docs/rules.md` — Modified
- New `## The peddler` (cart, prices, purse 100/240/320, wary terms, 30% leaves after first close), between Ship bays and Gunsmith Expansion.

## Verification

```
ef-sim run --runs 4000 --digest --tally   → ef-sim night_expeditions: all checks passed
tools/matched.py                          → gate: matched Foundry KO - Annex KO = +3.91 pp, bar +3.0: PASS
tools/rumour_keys.py                      → rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0
ef-sim lint (worktree vs master)          → lint night_expeditions: 0 error(s), 31 warning(s) both; output identical
dotnet build NightExpeditions.csproj -c Release → 0 warnings, 0 errors (scratch InstallDir)
```
ef-sim built from the EF worktree carrying the new fields.

**Status:** PASS (in-game unverified: game not launched)

## Notes

- Needs EF with `asks_percent`/`pays_percent`; an older EF warns "unknown key" and prices as before.
- In game: counter choice info reads "Sells at 85% of value, pays 80% for yours"; negotiation screen Market section shows "Discount -15%" on cart goods and "Discount -20%" on yours, no "Retail Markup"; wary peddler shows no line on his goods and -40% on yours.
