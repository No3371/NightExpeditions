# Patch: Take water rations out of the Sump's finds

> **Status:** Complete
> **Author:** Claude Opus 5.5
> **Parent:** 2611290013-sump-water-and-fewer-keycards-patch.md
> **Directive:** User, relayed: "No water ration." → remove `water_ration_small` / `water_ration` from the Sump tables now (data-only, loads on today's EF), reweight so ammo and bandage odds hold.
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2611290013-sump-water-and-fewer-keycards-patch.md (added the rations) | 2611290042 bottled-water branch (`projex/2611290042-sump-bottled-water`, re-adds water as ghostwater/basewater bottles once EF's loot chain ships)

---

## Summary

`ne_sump_water` now holds purification supplies only. With its water gone, its share of Sump finds drops 3→2 in `ne_tier0` (point back to `junkTable` 1→2, total stays 14) and 3→2 in `ne_tier1`'s Sump entry (total 46→45). `ne_supplies` holds at 3/14 of plain Sump finds and 9/45 (20.0%) of deeper Sump finds (Annex 9/44). Keycards in Sump deeper finds: 1/46 → 1/45.

## Weights now

| Table | Entries |
|---|---|
| `ne_sump_water` (total 8) | `water_tablet` 3 · `water_filter` 2 · `hydroreed_filter` 2 · `uv_filter` 1 |
| `ne_sump_food` (total 12) | unchanged: `cup_noodle` 3 · `cat_bar` 3 · `li_eat_snackbar` 2 · `processed_cheese` 2 · `packedFoodTable` 2 |
| `ne_tier0` (total 14) | `junkTable` 2 · `materialTable` 2 · `householdTable` 1 · `toolTable` 1 · `medicalTable` 1 · `ne_supplies` 3 · `ne_sump_water` 2 · `ne_sump_food` 2 |
| `ne_tier1`, Sump (total 45) | others ×3 as before · `accessCardTable` 1 · `ne_sump_water` 2 · `ne_supplies` 9 |

---

## Changes

- `ExpeditionFramework/loot.json`: rations removed from `ne_sump_water`; weights above; comments updated (no water in the table; 1 in 45).
- `sim.json` `expect.loot[3]`: `must_roll` drops the two ration ids.
- `docs/rules.md` § What searches find: 2 in 14 purification supplies, 1 in 45 keycards in Sump deeper finds.
- `docs/extending.md`: `ne_sump_*` row wording.
- `docs/balance.md`: Sump handmade row and Sump knife sentence from the new run.

`rules.json`'s `water` item tag keeps the ration ids: it matches what a player carries (bring water from home), not loot.

---

## Verification

**Method:** EF `main` @4fd74de ef-sim (Release). Baseline = `git archive` of NE HEAD (6140a77, which carries c905e22) vs working tree.
- `lint --strict` / `--mod gunsmith_expansion`: 0 errors, 31 warnings, same pre-existing csv quote warnings.
- `run --runs 4000 --digest --tally`: exit 0, `packing: 6 case(s), 0 failed`, `loot: 4 case(s), 0 failed`, all checks passed. No `expect` row moved, none needed fixing.
- `tools/matched.py`: +3.53 pp, PASS; all Annex and Foundry rows identical to baseline (only Sump tables changed).
- Sump rows: largest move 2.4 pp (runs[34] handmade careful, intel row, clear 46.6 → 49.0); runs[13] handmade pushing KO 22.1 → 24.2, clear 65.2 → 63.9; SMG rows within 0.3.

**Status:** PASS

---

## Notes

- The ghostwater/basewater bottles live on `projex/2611290042-sump-bottled-water`. That branch needs EF's unmerged loot chain (pools → count/size/caliber → item modifiers → `projex/2611290037-loot-liquid-fill`, which adds `with.liquid`) and merges only once that chain ships.
