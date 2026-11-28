# Patch: Sump finds bottles of ghostwater and basewater

> **Status:** Complete
> **Author:** Claude Opus 5.5
> **Parent:** 2611290046-sump-no-water-rations-patch.md
> **Directive:** User, relayed: "No water ration. We've built infra for spawning wines, so we can build infra for spawning liquid containers." → the Sump drops bottles of ghostwater and basewater through EF's new `with.liquid`.
> **Source Plan:** Direct
> **Result:** Success (on branch; not merged)
> **Branch:** `projex/2611290042-sump-bottled-water` (from NE `master` @bb633af)
> **Depends on:** Expedition Framework's unmerged loot chain, ending in `projex/2611290037-loot-liquid-fill` (EF patch 2611290041-loot-liquid-fill-patch.md, which adds `with.liquid`). **Merge this branch only once that chain ships**: on today's EF `main`, a loot entry's `with` is an unknown key.
> **Related Projex:** 2611290013-sump-water-and-fewer-keycards-patch.md | 2611290046-sump-no-water-rations-patch.md

---

## Summary

`ne_sump_water` gains three bottle entries, each filled by `with: { "liquid": … }` (the game makes bottles empty). Ghostwater dominates (the Sump's grade); basewater 1 in 6 bottles. Water share back to 3/14 of plain Sump finds (`junkTable` 2→1) and 3/46 of Sump deeper finds, as in 2611290013, so `ne_supplies` holds 3/14 and 9/46.

## Weights

| Table | Entries |
|---|---|
| `ne_sump_water` (total 14) | `small_bottled_water` + ghostwater 3 · `bottled_water` + ghostwater 2 · `bottled_water` + basewater 1 · `water_tablet` 3 · `water_filter` 2 · `hydroreed_filter` 2 · `uv_filter` 1 |
| `ne_tier0` (total 14) | `junkTable` 1 · `materialTable` 2 · `householdTable` 1 · `toolTable` 1 · `medicalTable` 1 · `ne_supplies` 3 · `ne_sump_water` 3 · `ne_sump_food` 2 |
| `ne_tier1`, Sump (total 46) | others ×3 · `accessCardTable` 1 · `ne_sump_water` 3 · `ne_supplies` 9 |

Per plain Sump find: ghostwater bottle 3/14 × 5/14 ≈ 7.7%, basewater bottle ≈ 1.5%.

Bottle sizes (game): `small_bottled_water` 450 ml, `bottled_water` 750 ml. Value ≈ container base (4 | 5) + water (ghostwater 27/L, basewater 40/L) → ~16, ~25, ~35 credits.

---

## Changes

- `ExpeditionFramework/loot.json`: bottle entries with `with.liquid`; `ne_tier0` `junkTable` 1, `ne_sump_water` 3; `ne_tier1` Sump `ne_sump_water` 3; comments (bottles not rations, 1 in 46).
- `sim.json` `expect.loot[3]`: `must_roll` adds `small_bottled_water with liquid=ghostwater`, `bottled_water with liquid=ghostwater`, `bottled_water with liquid=basewater` (ef-sim names drops with their modifiers).
- `docs/rules.md` § What searches find: water bottles + supplies 3 in 14, keycards 1 in 46.
- `docs/extending.md`: `ne_sump_*` row names `with.liquid`.
- `docs/balance.md`: Sump handmade row and knife sentence (same as at c905e22: the table layout matches that commit's 3/2/1 water entries).

---

## Verification

**Method:** ef-sim built from EF worktree `projex/2611290037-loot-liquid-fill` @9b0a9f9. Baseline = NE `master` @bb633af on the same ef-sim.
- `lint --strict` / `--mod gunsmith_expansion`: 0 errors, 31 warnings (pre-existing csv quotes). The `with.liquid` entries load without problems.
- `run --runs 4000 --digest --tally`: exit 0, `packing: 6 case(s), 0 failed`, `loot: 4 case(s), 0 failed`, all checks passed. All three bottle names rolled.
- `tools/matched.py`: +3.53 pp, PASS. Only the 15 Sump rows differ from master; largest move 2.4 pp (runs[34] clear 49.0 → 46.6).

**Status:** PASS (in-game fill not verified)

---

## Notes

- To check in game, once both branches are built into a test install (not done here): a Sump search turns up bottles showing the ghostwater (96–98%) or basewater (98–99%) purity label, part of a stack with each its own purity on a water test strip; the bottle's price follows its water; a customer who refuses ghostwater says so; the game log has no `Loot "with": liquid skipped` line for the bottle ids.
- Lint can't see game item ids; `small_bottled_water` and `bottled_water` are the game's (FoodItemDirectory, `WaterHelper.InitLiquidContainerItem` 450 / 750 ml).
