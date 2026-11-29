# Loot Tier 3: Deep Stock for Areas Above the Foundry

> **Status:** Draft
> **Author:** Claude Opus 5.5 (proposer)
> **Parent:** User
> **Related Projex:** closed: 2611140112-loot-and-progression-proposal.md (tier 3 behind a clear: rejected 2026-11-14) | 2611291852-trades-after-dark-imagine.md (T4 seams: trade-only finds; hooks left here, nothing duplicated) | 2611290350-melee-purpose-proposal.md (M4 clean kit, M8 blades as tools) | 2611270440-ne-content-expansion-a-imagine.md ("The Breakers" fourth area, payroll) | 2611270430-ne-content-expansion-b-imagine.md (place states that change drops) | 2611291759-margin-tiers-plan.md (changes the search's double-find band; measure after it) | EF: 2611261840-procedural-loot-pool-plan.md, 2611262142-loot-count-size-caliber-plan.md

---

## Summary

The game's own loot tops out at tier 2 (`t2moduleTable`; no vanilla table sits above it), and so does NE's: every search, boss room and side passage ends at `ne_tier2`. A tier 3 has to be **a new tier that feels better than tier 2**, and it is for **future areas above the Foundry**, not for the Foundry itself.

Two parts, independent but planned together:

1. **Smooth the existing curve and nerf it a little.** Today a find steps ×1.84 from the Sump to the Annex but only ×1.29 from the Annex to the Foundry, and an Annex deeper find (75) is worth more than a Foundry find (55) because the Foundry's table is padded with scrap. Weight edits to `ne_tier0`, `ne_tier1`, `ne_tier2` and `ne_arms`, plus two jackpots, give a ladder of **22 / 38 / 64 / 116** credits a find (about ×1.7 a step). A cleared night goes **467 / 1100 / 1319** → **444 / 886 / 1358**, with about **2400** for a tier-3 area. The in-night supply shares (ammo, bandages, cards, water, food) stay exact, so knockouts move by dice reshuffle only.
2. **`ne_tier3` with fitted guns as the premium.** A tier-3 find mixes sellable goods, usable kit and salvage with tier-2 stock, and about 1 find in 21 is a **gun with attachments already fitted**. The game prices a gun as its own value plus every fitted part's value, so a fitted SMG is worth 430 on average and up to 870 (×3.1 its 280). A tier-3 boss gives one well-fitted gun (mean 560). EF has no way to fit attachments to a dropped item yet. The game's own `PreBuiltItemHelper.FitGunMod(gun, modId)` does it, so the EF addition is one compiled `with` field: `fit`.

**Recommendation:** Ladder L1 plus Option B (mixed deep stock with rolled fitted guns), behind an area var so the Sump, the Annex and the Foundry never reach tier 3.

---

## History

- **The user's reason for the 2026-11-14 rejection** (stated 2026-11-29, from memory): "the game only has tier 2 and we need to come up with a new tier that feels better than tier 2". This is the reason this proposal answers.
- **The proposer's reading of the closed doc's Resolution:**
  - a permanent boost after a clear (`game.clears >= 1`) inflates the economy;
  - a boss already rewards well.
  - Its record also kept one gap: "the Foundry boss's `tier + 1` is capped at 2 for lack of a higher table".
- Both readings hold here:
  - there is no clear gate and no carry-over;
  - tier 3 is built from items the game never puts in a loot table (luxury goods, salvage, fitted guns), not from a bigger draw of tier-2 tables.

---

## Problem Statement

### Current State

All references are NE `ExpeditionFramework/*.json` as read on `master` on 2026-11-29.

**Area ladder** (`areas.json:315-423`). KO and clear figures are from `docs/balance.md`.

| Area | `area_no` | `loot_tier` | Floors | Jackpot (mean 75%) | Careful SMG KO / clear | Pushing SMG KO / clear |
|---|---:|---:|---:|---:|---|---|
| Sump | 1 | 0 | 4 | 200 (150) | 2.0 / 90.5 | 2.5 / 96.5 |
| Annex Nine | 2 | 1 | 5 | 600 (450) | 16.5 / 40.5 | 31.0 / 57.0 |
| Foundry | 3 | 2 | 5 | 1000 (750) | 21.0 / 35.0 | 40.0 / 46.0 |
| Commissary job | 4 | 0 (unused) | 5 | none | <1 | <1 |
| *Above the Foundry* | — | — | — | — | **nothing exists** | |

- The Commissary job rolls `ne_commissary_shelf` before any tier (`rules.json:150`).
- The only areas "above" the Foundry are the third-party example in `docs/extending.md` § A new destination (`my_docks`, `loot_tier: 2`) and "The Breakers" (deferred in 2611270440-ne-content-expansion-a-imagine.md).
- **Docs fix for the Plan:** that example uses `area_no: 4`, which the Commissary now holds. It should use `5` (and `loot_tier: 3` once tier 3 exists).

**Where a tier index is computed.** Every site clamps to 2:

| Site | Tier asked | Note |
|---|---|---|
| `find_loot` (`rules.json:146-163`) | `min(2, arg.tier + (deeper && d100 <= val.haul ? 1 : 0))` | `val.haul = max(0, depth - 1) * 25` (`rules.json:51`) |
| Boss jackpot (`combat.json:496`) | `run.loot_tier + 1`, 3 finds (4 after a side passage) | The Foundry asks for 3 and gets 2 |
| Door (`events.json:765, 781, 796`), slots (`:89`) | `loot_tier + 1` | Annex only |
| Peddler cart (`events.json:28-29`) | `loot_tier` ×2, `min(2, loot_tier + 1)` ×1 | EF clamps an index to the list |

**What a find is worth.** These are the game's base unit values (decompile item factories) and the vanilla `LootTable` assets with their weights. Enemy drops are not tiered.

| Table (where) | Credits a find | Step from the area below |
|---|---:|---:|
| `ne_tier0` (Sump) | 23.0 | — |
| `ne_tier1` (Sump deeper, boss) | 40.3 | |
| `ne_tier1` (Annex) | 42.4 | ×1.84 |
| `ne_tier2` (Annex deeper, boss) | **74.7** | |
| `ne_tier2` (Foundry, every find) | **54.9** | ×1.29 |
| `ne_arms` (inside tiers 1 and 2) | 96.4 (108 with Gunsmith) | |

- The Foundry's `ne_tier2` adds a Foundry-only slice: `scrap_metal` 10 (w60), `metal_ingot` 50 (w30) and `junkTable` 5 (w30). That slice is 120 of its 340 weight, and it is why the Foundry pays less a find than the Annex's deeper finds.
- The vanilla tables, mean worth a find:
  - `t2moduleTable` 90, `allModuleTable` 80, `accessCardTable` 75, `t1moduleTable` 70, `toolTable` 59;
  - `medicalTable` 35, `householdTable` 25, `makeshiftWeaponTable` 24, `materialTable` 21, `packedFoodTable` 20, `junkTable` 5.

**A cleared night.** The model assumes:
- 6 tiered room finds and 3 boss finds;
- the room bump at the floor-average haul (37.5% over 4 floors, 50% over 5);
- the jackpot at its 75% mean;
- "other credits" (tips, drops) from the careful ef-sim rows (4, 6, 8) less clear rate × jackpot mean.

| Area | Items | Jackpot | Other | **Total** | Step |
|---|---:|---:|---:|---:|---:|
| Sump | 297 | 150 | ~20 | **467** | — |
| Annex | 575 | 450 | ~75 | **1100** | ×2.35 |
| Foundry | 494 | 750 | ~75 | **1319** | ×1.20 |

Careful credits a run (ef-sim, 2000 runs, `--tally`) are Sump 154, Annex 258 and Foundry 338. `docs/balance.md` prices the drug kit at 760 credits, "about two Foundry nights".

### Gap

1. **No tier above 2 exists**, in the game or in NE. Any area above the Foundry must sit at `loot_tier: 2` and pay like the Foundry.
2. **The curve bends.** The night total steps ×2.35 and then ×1.20, and the find value steps ×1.84 and then ×1.29. The Annex is the outlier: its jackpot is 3× the Sump's, and its deeper finds outvalue the Foundry's.
3. **The Foundry's finds are padded.** 35% of its finds are scrap, ingots and junk (worth 5 to 50), so the Foundry finds less per find than the area below it.
4. **Nothing in any table is "premium".** The most valuable item a search can drop is a 280 SMG (1 in 290 of `ne_arms`). The game's high-value goods (luxuries at 100–500, salvage at 100–350) and its fitted guns never drop.

### Why Now

- The user has asked for it twice: "we don't have good loot table for areas above the Foundry", and "a new tier that feels better than tier 2 … for future areas. … existing rewards can be nerfed a bit, with the curve smoothed. … modded guns can be dropped as premium rewards".
- A future area (NE's own "The Breakers" or a neighbour's add-on) needs a table to point at before it is written. `docs/extending.md` currently tells authors to use `loot_tier: 2`.
- EF's `pool` filters and the count, size and caliber filters landed on 2026-11-26.

---

## Proposed Change

### Overview

| Part | What | Moves existing rows? |
|---|---|---|
| **L. Ladder** | Weight edits to `ne_tier0`, `ne_tier1`, `ne_tier2` and `ne_arms`; Annex and Foundry jackpots | Yes: loot dice reshuffle; credit tallies; in-night shares exact |
| **T. Tier 3** | `ne_tier3` and its slices; a `top_tier` area var; the boss's fitted gun | No: no existing area reaches it (digest-identical) |
| **F. Fitted guns** | NE tables `ne_fitted_guns`, `ne_fitted_guns_boss` and `ne_fit_*`; EF `with.fit` | No (tier 3 only) |

### L. The smoothed ladder

**Edits.** Every table keeps its total weight, so each in-night table keeps its exact share of finds.

| Table | Before | After |
|---|---|---|
| `ne_tier0` | `toolTable` 10, `materialTable` 20 | `toolTable` 6, `materialTable` 24 |
| `ne_tier1` | `toolTable` 60, `materialTable` 60, `t1moduleTable` 60, `makeshiftWeaponTable` 60 | 45, 75, 45, 75 |
| `ne_tier2` | `t2moduleTable` 30, `medicalTable` 60 | 20, 70 |
| `ne_tier2`, the Foundry slice (`when: run.area_no == 3`, 120 weight) | `scrap_metal` 60, `metal_ingot` 30, `junkTable` 30 | `scrap_metal` 20, `metal_ingot` 50, `system_module_overclock` 40, `common_electronic` 10 (`junkTable` removed) |
| `ne_arms` (290 weight) | `printed_gun` 60, `heavy_handmade_pistol` 40, `glock_receiver` 20, `smg` 10 | 85, 30, 15, removed |
| Jackpots (`areas.json` vars) | Sump 200, Annex 600, Foundry 1000 | 200, **400**, **950** |

These do not change:
- cards (`accessCardTable`), `ne_supplies`, `ne_sump_water`, `ne_sump_food`, `heavy_pistol_ammo_p` (60 of 290 in `ne_arms`), the Gunsmith entries;
- tips, `drop_credits`, `haul`, `find_credits`;
- the boss's tier ask, the peddler, slots and door.

**Worth a find, before and after:**

| Table (where) | Before | After | Change |
|---|---:|---:|---:|
| `ne_tier0` (Sump) | 23.0 | 21.9 | −5% |
| `ne_tier1` (Sump deeper, boss) | 40.3 | 36.5 | −9% |
| `ne_tier1` (Annex) | 42.4 | 38.5 | −9% |
| `ne_tier2` (Annex deeper, boss) | 74.7 | 65.9 | −12% |
| `ne_tier2` (Foundry) | 54.9 | 63.3 | +15% |
| `ne_tier3` (tier-3 area) | — | 116 (121 with Gunsmith) | new |
| `ne_arms` | 96.4 (108) | 81.2 (94.2) | −16% |

The steps between the areas' own finds:
- before: ×1.84, ×1.29;
- after: ×1.76 (Sump to Annex), ×1.64 (Annex to Foundry), ×1.83 (Foundry to a tier-3 area).

The Annex's deeper finds and the Foundry's finds are now within 4% of each other (65.9 and 63.3). The Plan can close the gap with the overclock weight.

**Why these levers.**
- Vanilla tables are inert stand-ins in ef-sim, and the bots read no item worth. Shifting weight between vanilla tables therefore changes worth without changing any in-night supply.
- The SMG leaves `ne_arms` because it comes back fitted in tier 3: it is the top gun, and it becomes deep stock.
- The Foundry slice stays "dead machinery", but at salvage prices rather than junk prices.

**A cleared night, before and after** (same model):

| Area | Before | After | Change | Step before | Step after |
|---|---:|---:|---:|---:|---:|
| Sump | 467 | 444 | −5% | — | — |
| Annex | 1100 | 886 | −19% | ×2.35 | ×2.00 |
| Foundry | 1319 | 1358 | +3% | ×1.20 | ×1.53 |
| Tier-3 area (model, below) | — | ~2410 | | | ×1.78 |

- Overall this is a nerf: the Annex, where mid-game nights are spent, loses about a fifth. The Sump loses 5%, and the Foundry gains 3% because its padding is gone.
- **The first step is still ×2.0.** The Sump jackpot is a quarter of a cleared Sump night. Reaching ×1.84 needs the Sump jackpot at 250 (variant L2: Sump 481). That is a buff, it moves the Sump side passage's bribe rule (see Balance), and it brings careful Sump credits (188 a run) level with the Annex's (198). L1 keeps the Sump at 200.
- **Variant L3 (items only, no jackpot change)** gives 444 / 1038 / 1397: steps ×2.34 and ×1.35. The bend is mostly the jackpots, so item edits alone cannot smooth it.

**What players feel.**

| | Sump | Annex | Foundry |
|---|---:|---:|---:|
| Careful credits a run, before → after | 154 → 154 | 258 → 198 | 338 → 325 |
| Careful runs to the 760 drug kit (credits only) | 4.9 → 4.9 | 2.9 → 3.8 | 2.2 → 2.3 |
| Items on a cleared night, before → after | 297 → 274 | 575 → 511 | 494 → 570 |

- `docs/balance.md`'s "about two Foundry nights" becomes "two to three".
- In credits, the Annex is now only +29% over the Sump on a careful run. Its edge is in items (×1.87) and in clearing. This is the main cost of L1, and it goes to the user (open question).

**Where the side content sits on the new curve.**
- **Commissary job.** About 107 credits of food careful, or about 197 for a full job with the guards' drops, at under 1% KO. It is paid in reputation. That is below a cleared Sump night (444), about a careful Sump run's credits, and untouched by L (its shelf branches before any tier).
- **Butcher Hunt.** About 300 credits a win plus about 620 of goods (its `docs/balance.md`), so about 920. That was 0.84× an Annex night; after L it is 1.04×, between the Annex (886) and the Foundry (1358). Nothing in it reads a tier, so nothing changes in its pack. Whether to trim it to stay under the Annex is a question for Butcher Hunt, not for this proposal.

### T. Tier 3, for areas above the Foundry

**Reaching it.** There is one new area var, `top_tier`, the highest table that area's finds can reach (default 2):
- `find_loot`: `from: ["ne_tier0", "ne_tier1", "ne_tier2", "ne_tier3"]`, `index: min(max(2, val.top_tier), arg.tier + bump)`. The bump term is kept exactly as written, so its `dice(1, 100)` is drawn as before;
- the Sump, the Annex and the Foundry have no `top_tier`, so they cap at 2 exactly as today and are digest-identical;
- a future area sets `loot_tier: 3, top_tier: 3, area_no: 5+`. Every find is tier 3, and its deeper bump has nothing above it.

**Its boss.** "One tier up" cannot rise above 3, so a tier-3 boss pays one well-fitted gun in place of one of its finds (`combat.json:496`):
- the count becomes `(run.branched ? 4 : 3) - (run.loot_tier >= 3 ? 1 : 0)`;
- then `if run.loot_tier >= 3: give_loot ne_fitted_guns_boss`. A false `if` draws no dice, so the other areas are identical.

**The peddler, the slots and the door** are unchanged. EF clamps the cart's index to its three-table list, so a tier-3 area's cart sells tier 2. Deep stock is found, never bought.

**Contents.** The goods, kit and salvage tables are kept from the first draft. The loose shotgun leaves the kit, because it now comes fitted.

```json
"ne_deep_goods":   [ skincare_cream 5, pheromone_perfume 10, neuroactive_perfume 15, bottled_water_premium 10,
                     box_tampon 25, blue_blood_bag 5, nudka 20, water_filter_adv 5, portable_water_purifier 5 ]  // 188
"ne_deep_kit":     [ revolver 15, stun_gun 10, stun_baton 10, combat_machete 15, silencer2 10, laser2 10,
                     match_barrel 10, mag_10mm_smg_box 10, armor_lining 10, large_purple_injector 5, black_injector 3,
                     gsx_crate_parts 10*, gsx_crate_weapon 10*, gsx_crate_collector 2* ]                      // 153 (182 with *)
"ne_deep_salvage": [ metal_ingot 30, common_electronic 20, advanced_flux_agent 10, rare_electronic 8,
                     system_module_overclock 10, furnace_module_blast 5, system_capped_neural_core 2 ]         // 120
"ne_tier3":        [ loot ne_deep_goods 25, loot ne_deep_kit 20, loot ne_deep_salvage 25, loot ne_fitted_guns 8,
                     table medicalTable 40, table t2moduleTable 20, table accessCardTable 10, loot ne_arms 20 ]  // 116 (121 with *)
* when: mod(gunsmith_expansion)
```

What each slice contributes:

| Slice | Share of finds | Worth | Share of the find's worth |
|---|---:|---:|---:|
| Goods | 15% | 188 | 24% |
| Kit | 12% | 153 | 16% |
| Salvage | 15% | 120 | 15% |
| Fitted guns | 4.8% (1 in 21) | 392 | 16% |
| Tier-2 stock (medical, t2 modules, cards, arms) | 54% | 35–90 | 29% |

A future area adds its own slice as an entry with `when: run.area_no == N` (the pattern the Foundry slice uses), and trades add theirs with `when: val.trade_X`. A `when`-false entry sits out of the roll, so one area's slice changes no other area's odds.

**A tier-3 cleared night (model, starting values for that area's own plan):**
- 6 room finds × 116 = 696;
- 2 boss finds × 116 + 1 well-fitted gun (559) = 791;
- jackpot 1100 at mean 825;
- about 100 in other credits;
- about **2410** in total, ×1.78 the Foundry.

**Game items NE doesn't drop yet.** Values are the game's base unit values.

| Goods | Value | Types | Who wants it |
|---|---:|---|---|
| `skincare_cream` | 500 | LUXURY_ITEM | Upper-level request (`StoreRequestList.UL_REQUEST`) |
| `water_filter_adv` | 350 | HOUSEHOLD, FILTER, LUXURY | Water merchant, farmer |
| `bottled_water_premium`, `portable_water_purifier` | 325 | LUXURY, WATER / WATER_PURIFICATION | Upper-level request (water); water merchant |
| `blue_blood_bag` | 250 | MEDICAL, LUXURY | Upper-level request; chemist |
| `pheromone_perfume`, `neuroactive_perfume` | 200, 150 | LUXURY_ITEM | Any shop |
| `box_tampon` | 100 | HOUSEHOLD, LUXURY | Upper-level request |
| `nudka` | 85 | ALCOHOL | Any shop |

| Kit | Value | Use |
|---|---:|---|
| `revolver` | 240 | NE `revolver` tag; the game marks it not moddable, so it stays loose |
| `stun_gun`, `stun_baton` | 250, 165 | NE `non_lethal` |
| `combat_machete` | 185 | EF melee d9 +1, the best blade |
| `large_purple_injector`, `black_injector` | 160, 350 | NE Immunivax, Synaprest |
| `silencer2`, `laser2`, `match_barrel`, `mag_10mm_smg_box`, `armor_lining` | 90, 100, 75, 85, 60 | Gunsmith stock; any fighter |
| `gsx_crate_*` | 180, 300, 1200 | Gunsmith Expansion crates |

| Salvage | Value | Game source |
|---|---:|---|
| `rare_electronic`, `advanced_flux_agent` | 350, 300 | Ship salvage; furnace upgrades |
| `system_capped_neural_core`, `furnace_module_blast`, `system_module_overclock` | 250, 150, 100 | `allModuleTable`; furnace |
| `metal_ingot`, `common_electronic` | 50, 33 | Foundry tier 2; `materialTable` |

**Excluded, with reasons (kept):**
- **Hypertech items** (2500–15000) and `system_uncapped_neural_core` (1500). They sit behind the 2500-credit Hypertech Smuggler referral, and one is worth more than a jackpot.
- **Ship bays** stay at 1 in 300 beside any find.
- **Story items:** `luxury_supply_crate`, `self_refilling_neuroactive_perfume`.
- **`crypto_module_*`** (lock ids), **contraband 3**, documents, the `Unused` directory, and `DropDirectory`'s legacy tables.
- **In-night usables** (smokes, grenades, ammo as ids, `xray_scanner`, `c4`), and the grenade launcher attachment `gl`. Tier 3 cannot move KO through the bots.
- **No peddler and no slot-machine tier 3.**

### F. Fitted guns, the premium

**How the game stores and prices attachments** (decompile):
- A moddable gun's factory builds a content window of `GameSlotInventory` slots (`GunModHelper.Enable{Stock,Rail,Barrel,Magazine,Underbarrel}Slot`, plus three `EnableSpecialSlot`). A mod is a child item in a slot.
- A slot accepts a mod when it has the slot's tag (`MOD_RAIL_TAG` and the like), the mod and the gun are owned (`IS_OWNED_TAG`, `MayModGun`), and nothing conflicts (`HasConflictingMod`: exclusive groups such as `internal_springs`).
- Some mods allow only certain guns (`AllowOnlyWeapon`):
  - stocks and grips: SMG and shotgun;
  - `barrel`, `bipod` and `gl`: SMG;
  - 10mm magazines: the Glock and the heavy handmade pistol;
  - SMG magazines: the SMG;
  - .22 magazines: the printed and handmade pistols;
  - `pistol_switch`: pistols.
- Adding or removing a mod runs `GunHelper.UpdateCurrentGunStats`. That sums each mod's stat percentages and flat bases into the `GUN_CURRENT_*` tags, the suppression level, and `GUN_SIZE_TAG = GetModifiedItemSize()` (the cells of the gun's modified shape, so a fitted gun can take more room; the Plan reads cells in game).
- **Value is additive.** `GetCurrentValue` = the gun's `unitValue` × (1 + condition: new +25%, excellent +12%, good 0, fair −12%) + `GetItemMiscValue`, which adds each child's own value unless the gun has `IGNORE_CHILD_VALUE`. A fitted gun sells for exactly its parts. Stats do not price it, except through clients' gun orders: requirements on `GUN_CURRENT_*`, and a premium of up to 50% of the gun's market price, which counts the children.
- **The game already makes fitted guns:** `PreBuiltItemHelper.FitGunMod(gun, modId)` makes the mod with `DirectoryMaster.Item`, owns the gun for the moment of the fit, calls `GraphUtils.TryAcceptAllOrDestroy(gun, mod, …)` and restores ownership. The upper-level merc seller uses it: a poor or fair SMG with `bipod` (30%) and `mag_10mm_smg_box` (20%).

**"Doubles or triples" holds**, at base prices with a full loadout using three specials:

| Base gun | Base | Full loadout | × base |
|---|---:|---|---:|
| `smg` | 280 | stock 40, rds 60, silencer2 90, mag_10mm_smg_box 85, laser2 100, match_barrel 75, grip_gel 70, ammo_display 70 | 870, ×3.1 |
| `glock_receiver` | 200 | rds 60, silencer2 90, mag_10mm_ext 50, laser2 100, three specials 215 | 715, ×3.6 |
| `shotgun` | 310 | stock 40, rds 60, silencer2 90, laser2 100, three specials 215 (no shotgun magazine exists) | 815, ×2.6 |
| `smg`, three common mods | 280 | rds 60, silencer 55, mag_10mm_smg_high 70 | 465, ×1.7 |

The premium is concentration, not value created: one find holds four to eight items' worth. A gunsmith can strip it for parts at the same total.

**The drop (NE content).**
- **Base guns:** `glock_receiver` w40, `smg` w35, `shotgun` w25.
  - The revolver is not moddable.
  - The printed and handmade pistols are left out: they are worth 40–120, so the ratio means little and the 2×–3× promise would mislead.
- **Loadout: rolled, slot by slot.** Each base gun has one `ne_fit_<slot>` table per slot, holding only mods that fit that gun:
  - stock: `stock` 40, `short_stock` 35;
  - rail: `rds` 60 (w2), `rds_makeshift` 25;
  - barrel: `silencer2` 90, `silencer` 55 (w2), `compensator` 50 (w2), plus `barrel` 60 on the SMG;
  - magazine: SMG `mag_10mm_smg_box` / `_high` / `mag_10mm_smg`; Glock `mag_10mm_ext` / `_high` / `mag_10mm`;
  - underbarrel: `laser2` 100, `laser` 50 (w2), plus `grip` and `bipod` on the SMG and `grip` on the shotgun;
  - special ×2: `match_barrel` 75, `grip_gel` 70, `ammo_display` 70, `trigger_group` 50 (w2), `internal_springs` 40 (w2).
- Each slot fills with a set chance:

| Band | Where | Slot chance | Condition | Mods (mean) | Mean worth | Range |
|---|---|---:|---|---:|---:|---|
| Fitted | `ne_fitted_guns`, 1 in 21 tier-3 finds | 40% | good | 2.4–2.8 | **392** (×1.4–1.65) | 200–805 |
| Well fitted | `ne_fitted_guns_boss`, one per tier-3 boss | 80% | excellent | 4.8–5.6 | **559** (×1.9–2.4) | 224–840 |

- **The cap holds by construction:**
  - vanilla attachments only, each 100 or less (no `gl` at 150);
  - explicit ids, no `pool`, so other mods' attachments cannot join;
  - no hypertech;
  - the top roll (SMG, every slot, excellent condition, two specials) is about 840, below the 1200 collector crate and below a tier-3 jackpot's mean.
- **Frequency:** about 0.4 fitted guns a cleared tier-3 night from searches, plus the boss's one. That is about 1.4 a cleared night, about 0.6 a careful run at a Foundry-like 40% clear.
- **Fixed loadouts (Option C) instead.** Named sets such as "the guard's SMG" (rds, silencer2, box mag: 515) give fixed worth and a line of flavour, but no variety.

**What EF needs (EF work).**

| Piece | What |
|---|---|
| `with.fit` | A list of attachments, each an item id (`"rds"`) or `{ "loot": "ne_fit_rail" }`, with an optional `"chance"` (percent or expression, e.g. `"40 + run.depth * 5"`). It is rolled when the `with` is worked out, in Core with EF's RNG, as `normalized_*_volume` is, so ef-sim sees the same ids. Merge: an outer `fit` replaces an inner one (one field, like `contents`) |
| Core | `ItemMods.Fit` (the rolled ids). Loader and schema validation: a list; entries are strings or `{loot|item, chance}`; the table must exist; chance from 0 to 100; unknown keys reported as for the other modifiers |
| Game host | In `ItemChanges.Apply`, after the fill and **before `condition` and `stolen`**: `SetEquipmentCondition` recomputes gun stats with the fitted mods, and stolen heat follows the value, which the mods raise. `Fit(gun, ids)`: skip and note once unless `gun.IsTag(GunHelper.ADV_GUN_TAG)`; for each id call `PreBuiltItemHelper.FitGunMod(gun, id)`; count the `WEAPON_MOD_TAG` children before and after to note a misfit once per gun, mod and reason (the game destroys a misfit with its own log line) |
| ef-sim | Log the fitted ids on the find line, and count them as rolled for `expect.loot` `must_roll` |
| Text | `ef_found_fitted` (below), used for a find with fitted mods |
| Docs | `docs/items.md` § Item modifiers: a `fit` row, with the misfit rule and the base-gun slot lists |
| Tests | Loader: list, object entries, chance as an expression, unknown table, wrong type, merge outer-wins. Roll: same seed gives the same fit; a chance of 0 gives none; 100 gives every slot. ef-sim: the log line and `must_roll`. In game: a DevTools "fitted gun samples" entry (like the liquid samples) spawns each base gun with a full fit and logs `GetCurrentValue` before and after, proving the additive price and that a ground drop accepts the fit |

- **No reflection.** `PreBuiltItemHelper.FitGunMod`, `GunHelper.ADV_GUN_TAG`, `GraphUtils.FindAllChildrenType` and `GameItem.IsTag` are public, compiled calls.
- **For the Plan to verify in game:**
  - that the mod `DirectoryMaster.Item` makes passes the slot's `IsItemOwned(mod)` check (the game's own merc seller relies on it);
  - that the slot's add callback plays a cocking sound at the drop, and whether that is acceptable;
  - whether a fitted mod needs the stolen mark when the gun gets one.

**NE content.**
- `loot.json`: `ne_deep_goods`, `ne_deep_kit`, `ne_deep_salvage`, `ne_fitted_guns`, `ne_fitted_guns_boss`, the `ne_fit_<gun>_<slot>` tables and `ne_tier3`.
- A gun entry reads, for example:
  `{ "item": "smg", "with": { "condition": "good", "fit": [ { "loot": "ne_fit_smg_stock", "chance": 40 }, … ] } }`.

### Approach Options

**L variants** (choose one): L1 (recommended), the ladder above, jackpots 200 / 400 / 950. L2, the same with the Sump jackpot at 250, which gives a ×1.84 first step and moves the Sump side passage's bribe rule. L3, items only, which leaves steps of ×2.34 and ×1.35.

#### Option A: Tier 3 as money only
- **Description:** `ne_tier3` = goods + salvage + tier-2 stock, with no fitted guns and no kit.
- **Pros:** no EF work; neutral to KO; every start benefits at the counter.
- **Cons:** "better" only in price; the user's premium idea is not used; nothing in it changes the next night.
- **Effort:** Low.

#### Option B: Mixed deep stock with rolled fitted guns (recommended)
- **Description:** T and F as above.
- **Pros:**
  - each find can be something tier 2 never gives;
  - the premium is a gun that is new every time, and is worth 2×–3× when it rolls well;
  - every play style gets something: goods for any start, kit for non-lethal and melee play, salvage for builders, guns for fighters and gunsmiths;
  - the boss's "one tier up" has a meaning above tier 3.
- **Cons:** needs EF `with.fit`; fitted guns are contraband and large; worth varies by roll (the band above bounds it).
- **Effort:** Medium: NE tables, plus a small EF feature with tests.

#### Option C: Mixed deep stock with fixed named loadouts
- **Description:** as B, but `ne_fitted_guns` holds 6–8 named sets (fixed `fit` id lists, no chance).
- **Pros:** fixed worth a set; easy `must_roll`; room for flavour names (an area's slice can carry its own set).
- **Cons:** the same gun every time; the sets must be checked by hand against `AllowOnlyWeapon`. It still needs `with.fit`, the id-list form only.
- **Effort:** Medium.

#### Option D: Pure deep stock, fewer finds
- **Description:** `ne_tier3` without the tier-2 stock: goods, kit, salvage and fitted guns only, about 190 a find (×2.9 tier 2). The tier-3 area gives fewer finds a night (for example 4 room finds) to keep the night near ×1.7.
- **Pros:** every tier-3 find feels like tier 3; this is the strongest reading of "feels better than tier 2".
- **Cons:** a per-find step of ×2.9 breaks the per-find curve; fewer finds also means fewer `ne_supplies` and arms, so that area's KO must be tuned for it.
- **Effort:** Medium, part of the future area's plan.

#### Option E (optional, probably out): Foundry depth and boss reach tier 3
- **Description:** the first draft's path: the Foundry's deeper finds (25% a floor) and its boss roll tier 3.
- **Why it is probably out:**
  - a future area needs a reason to exist, and tier 3 in the Foundry takes that reason away;
  - it also brings tier 3 into the 20-pair matched gate (+3.72 against +3.0), since the Foundry's rows reshuffle and its KO would need re-measuring.
- If the user wants a Foundry gradient later, it fits behind `top_tier: 3` on the Foundry alone.

### Recommended Approach

**L1 + B.**
- L1 nerfs the curve a little overall (Annex −19%, Sump −5%, Foundry +3%) and smooths both curves:
  - per find, ×1.84 / ×1.29 becomes about ×1.7 a step;
  - per cleared night, ×2.35 / ×1.20 becomes ×2.0 / ×1.53.
- B gives tier 3 content that tier 2 cannot give, with the user's premium. Its cost is one EF field that calls the game's own helper.
- T keeps every existing area digest-identical, so L can be measured on its own.
- A is the fallback if EF work must wait. C is a later variant for an area's own named sets. D is a question for the future area's design.

---

## Interplay

### Where it applies
- **Only areas with `top_tier: 3`**: future areas, `area_no` 5 and up. Every find is tier 3, and the boss gives a well-fitted gun in place of one find.
- **The Sump, the Annex and the Foundry: never.** They get L only.
- **The Commissary:** no change from L or T (its shelf branches first).

### What a player needs to use it
- **Goods** (15% of finds, 24% of the worth): a counter, so any start, including the five that cannot set out without buying a weapon. Four fill upper-level requests, and the water goods suit the water merchant and the farmer.
- **Kit** (12%): non-lethal and melee play (stun gun, baton, machete), anyone carrying drugs (Immunivax, Synaprest), gunsmiths (attachments, crates).
- **Salvage** (15%): machine builders (furnace, modules, the salvage and refurbishing loops).
- **Fitted guns** (1 in 21, plus the boss's): sold whole at the summed price by any start, stripped by a gunsmith, or handed in for a client's gun order, where the current stats and the premium of up to 50% of market price count. They are contraband (gun factories `InitContrabandItem`), so a non-fence start carries the usual search risk home.
- **Tier-2 stock** (54%): ordinary finds, so a deep find can still be plain.

### Other mods
- **Gunsmith Expansion.**
  - Its crates stay in `ne_deep_kit` and `ne_arms` behind `mod(gunsmith_expansion)`. The collector crate is 2 in 130 of the kit slice, about 1 in 550 tier-3 finds, beside the Foundry bosses' existing drops. Each collector opened without a Malorian raises its pity counter.
  - Fitted guns use vanilla ids only, so its own guns, attachments and caliber kits never join the premium: the cap holds with it installed.
  - Its benches and pickers see fitted mods as ordinary slot children, because `FitGunMod` uses the game's own slots.
  - `expect.loot` splits into `never_prefix: "gsx_"` without it and `must_roll` with it, as today.
- **Butcher Hunt.** Unaffected in its pack. On the new curve it pays about 1.04× an Annex night, up from 0.84×.
- **Trades (2611291852-trades-after-dark-imagine.md).** Tier 3 authors no seam. It leaves the hooks:
  - named slices a trade can patch;
  - sibling entries with `when: val.trade_X`;
  - the goods slice, which a fence's `with.stolen` variant could read;
  - a trade's own fixed loadout (Option C form) as a fitted-gun entry.

  T4's "best piece per trade" goes in the future area's slice. It no longer goes in the Foundry, because the Foundry gets no tier 3.

---

## Balance Strategy

The Plan lands this in three measured steps:

1. **T + F first: digest-identical.**
   - The `top_tier` index, `ne_tier3` and its tables, the boss's `if` and EF `fit` change no existing row: no area has `top_tier`, a false `if` draws no dice, and the index expression keeps the bump's draw.
   - `matched.py` with `ref_digest` must show all 82 rows identical.
2. **L's jackpots: KO-identical.**
   - The bots' bribe rule is `standoff && (hp low || shots_left <= 3) && run.credits >= 200`. It reads credits, never items.
   - The jackpot is paid before `branch_out`, so the side passage's bribes see it. At the minimum roll (50%), Annex 400 pays 200 and Foundry 950 pays 475; with the 60 starting credits a bot can always bribe after any Annex or Foundry boss, before and after the change.
   - So KO, clear rate and every non-credit tally must stay identical. Only `credits_found` moves.
   - L2's Sump jackpot (min 100 → 125) does cross the 200 line in the Sump side passage. If chosen, it is measured as a mechanism change.
3. **L's loot weights: dice reshuffle.**
   - Every row that searches the Sump, the Annex or the Foundry moves: all but the Commissary rows (71–73, 80–81).
   - Each in-night share stays exact (`ne_supplies` 0.214 / 0.196 / 0.205; `ne_arms` 0.065 / 0.068 / 0.409 / 0.265; cards; water; food; `heavy_pistol_ammo_p` 60/290). So KO moves by noise only, about ±0.35 pp on the 20-pair mean at 4000 runs.
   - Check first: if any bot equips a found gun, moving `ne_arms` weight off the SMG and Glock is a mechanism change for that row. The Plan greps `sim.json` for a pick on a firearm.
   - **The gate:** `tools/matched.py` stands at +3.72 against +3.0. Rerun at 4000 runs; if it lands under 3.0, re-weight (which reshuffles again) or go back to the user. Never weaken fights for loot.

**Measurement.**
- `run.deep_found` (`find_loot` adds `run.given` when the resolved index is 3, like `run.bays_found`) goes in `sim.json` `tally`. It is 0 on every row today.
- The future area's rows will read about 8 a cleared night.

**Loot `expect` cases** (`sim.json` `expect.loot`):
1. `["ne_tier3"]`, 2000 rolls: `must_roll` every explicit non-Gunsmith id and the fitted ids (needs the ef-sim log), with `never_prefix: "gsx_"`;
2. the same with `"mods": ["gunsmith_expansion"]`: `must_roll` the three crates;
3. `ne_foundry`, `["ne_tier2"]`: `must_roll` `system_module_overclock` and `common_electronic`;
4. `ne_annex`, `["ne_tier2"]`: the Foundry slice never rolls (`never_roll` if ef-sim has it, otherwise left to the digest check).

**Docs.**
- `docs/balance.md`:
  - re-measure every row;
  - a "Loot ladder" subsection with the worth table and the night model;
  - "two Foundry nights" for the kit becomes "two to three".
- `docs/rules.md` § What searches find: the new weights, tier 3 and `top_tier`, the tier-3 boss's gun. § The peddler: it never stocks tier 3.
- `docs/extending.md`:
  - a table row for `ne_tier3`, its slices and `top_tier`;
  - the "A new destination" example with `area_no: 5`, `loot_tier: 3` and `top_tier: 3`.
- README: a Differences bullet.

**Ordering.** 2611291759-margin-tiers-plan.md changes the search's double-find band (`run.tier == 2`). Measure L after it lands, or rebase the numbers.

---

## Text Keys

**EF** (`Localization/*.csv`, beside `ef_found`):

| Key | en | ja | zh |
|---|---|---|---|
| `ef_found_fitted` | `Found: {0}, fitted with {1}` | `入手：{0}(装着：{1})` | `搜出：{0}(已装：{1})` |

`{1}` is the fitted mods' names joined by the list separator the language uses (`, ` / `、` / `、`).

**NE:** none required. A future area brings its own `{area}_jackpot` line. The first draft's optional `ne_status_deep` is dropped, because the Foundry gets no tier 3.

---

## Impact Analysis

### Affected Areas
- **NE `loot.json`:**
  - weights in `ne_tier0`, `ne_tier1`, `ne_tier2` (and its Foundry slice) and `ne_arms`;
  - new tables `ne_deep_goods`, `ne_deep_kit`, `ne_deep_salvage`, `ne_fitted_guns`, `ne_fitted_guns_boss`, the `ne_fit_*` tables and `ne_tier3`.
- **NE `rules.json`** `find_loot`: the `from` list, the `top_tier` index, the `run.deep_found` add.
- **NE `combat.json:496`**: the boss's count and the tier-3 `if`.
- **NE `areas.json`**: the Annex and Foundry `jackpot`.
- **NE `sim.json`**: the tally and the loot cases.
- **NE docs**: `docs/balance.md`, `docs/rules.md`, `docs/extending.md`, README.
- **EF:** `ItemMods`, the loader and schema, `ItemChanges`, ef-sim's find log and `must_roll`, `Localization/*.csv`, `docs/items.md`, DevTools samples, tests.

### Dependencies
- EF `with.fit` (B and C only).
- Gunsmith Expansion: optional, gated by `when` as today.
- Downstream: the first area with `top_tier: 3` ("The Breakers" or an add-on), and trade seams (T4).

### Risks

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| Annex players feel the −19% | Med | Med | It is the outlier being fixed; the loss is mostly the jackpot; L2 or a milder Annex jackpot (450: night 924, step ×2.08) are dials |
| Careful Annex credits a run (198) sit close to the Sump's (154) | Med | Med | The items gap stays ×1.87; open question |
| The matched gate dips under +3.0 by reshuffle | Low–Med | Med | Rerun at 4000; re-weight; never touch fights |
| A misspelled id rolls nothing | Med | Low | Ids copied from the decompile's `Add("id", …)`; `must_roll`; the DevTools samples |
| A fitted mod doesn't fit its gun | Low | Low | Per-gun slot tables built from `AllowOnlyWeapon`; the game destroys a misfit and EF notes it; the samples check every table |
| Fitted guns inflate the economy | Low | Med | Additive price (no value created); vanilla mods only, each 100 or less; top roll ~840; 1 in 21 tier-3 finds plus one a boss; tier-3 areas only |
| A fitted gun is too large for the ground window | Low | Low | Read cells in game (`GUN_SIZE_TAG`); EF logs "could not give" |
| `FitGunMod`'s cocking sound plays at the drop | Med | Low | Accept it, or fit before the item is placed (the Plan checks the order in `GiveItem`) |

### Breaking Changes
- None for saves.
- Patches that replace `find_loot`'s `give_loot` must add `ne_tier3` and the `top_tier` index, or their areas stay capped at 2.
- Add-ons that `add` to `ne_tier1`, `ne_tier2` or `ne_arms` keep working, but their entries' shares rise slightly where NE weights moved (the totals are kept, so they don't).
- An add-on area at `loot_tier: 2` keeps today's behaviour. It reaches tier 3 only by setting `top_tier: 3`.

---

## Open Questions

- [ ] **The Annex nerf.** Is L1's −19% Annex night (jackpot 600 → 400) the "bit" the user means? The alternatives are a milder 450 (step ×2.08), or L2's Sump 250 for a ×1.84 first step (a small buff that moves the Sump side passage).
- [ ] **Credits against items.** After L1 a careful Annex run earns 198 credits against the Sump's 154, and the Annex's lead is in items. Is that acceptable, or should the tip or the drops carry some of the Annex's edge? Either would move KO through the bribe rule.
- [ ] **The SMG leaving `ne_arms`.** Should the 1-in-290 loose SMG become a tier-3 fitted-gun base only?
- [ ] **Fitted guns: rolled (B) or fixed named sets (C)**, and the bands: 40% / good for finds, 80% / excellent for the boss?
- [ ] **Pure or mixed tier 3.** Is a 54% share of tier-2 stock in a tier-3 find "better than tier 2" enough, or should the future area use Option D (pure, about 190 a find, fewer finds)?
- [ ] **Stolen mark.** Should deep goods or fitted guns carry `with.stolen`? That rewards the fence trade and hurts other starts' resale. The default is no.
- [ ] **The tier-3 boss.** Is one well-fitted gun in place of one find, with a jackpot of about 1100, the right starting point for the first tier-3 area?
- [ ] **EF `fit`.** The name, the `chance` form and the misfit rule. These are for EF's owner to confirm before the Plan.
- [ ] **The Foundry.** Confirm that Option E is out: no tier-3 reach for the Foundry's depth or boss.

---

## Next Steps

If accepted:
1. EF: `/plan-projex.md` for `with.fit` (Core, loader, game host, ef-sim, text, docs, tests, DevTools samples). It can land before or beside NE's plan.
2. NE: `/plan-projex.md` in the three steps of the Balance Strategy (T + F digest-identical; jackpots KO-identical; weights by reshuffle, against the gate), with the docs list.
3. In game: the fitted-gun samples (value adds up, ground drops accept fits, cells); one roll of each new id through `debug_kit`.

---

## Appendix

### Research / References
- **NE.**
  - `loot.json`: `ne_tier0` `:660`, `ne_tier1` `:699`, `ne_tier2` `:746`, `ne_arms`, `ne_supplies`.
  - `rules.json`: `find_loot` `:146-163`, `haul` `:51`, `find_credits` `:164-171`.
  - `combat.json:494-503` (boss finds, jackpot, `branch_out`).
  - `events.json:28-29` (cart), `:89` (slots), `:181` (bribe), `:765/781/796` (door).
  - `areas.json:354/391/414` (vars).
  - `sim.json` bots' bribe rule (`run.credits >= 200`), `tally`, `expect.loot`.
  - `docs/balance.md` (KO table, the Commissary job, the 760 kit), `docs/extending.md` § A new destination.
- **EF.** `docs/items.md` § Item modifiers (`condition`, `stolen`, `min_age`, volume and contents: no attachments); `src/Core/ItemMods.cs`; `src/Game/ItemChanges.cs` (`Apply` order); `src/Game/GameBridge.cs:76` (`GiveItem`); `Localization/*.csv` (`ef_found`).
- **Game decompile** (`Assembly-CSharp`).
  - `GunModHelper`: the `Enable*Slot` methods, `MayModGun`, `HasConflictingMod`, `RegisterExclusiveGroup`, `AllowOnlyWeapon`, and the `ALLOW_GUN_*` lists.
  - `GunHelper.UpdateCurrentGunStats`, `InitGun(…, moddable: false)` on the revolver.
  - `GameItem.GetCurrentValue`, `GetItemMiscValue`, `GetCurrentChildValue`, `ComposeStagedValue`, `GetModifiedItemSize`.
  - `ItemConditionList.CreateEquipementCondition*` (+25 / +12 / 0 / −12).
  - `PreBuiltItemHelper.FitGunMod` and its merc-seller caller.
  - The gun-order rewards (`GetMarketPrice`, `GetBestPremium` 50%).
  - Item factories (`Add("id", …)`, `SetValue`), `StoreRequestList.UL_REQUEST`, the Hypertech Smuggler referral (2500).
- **Vanilla table weights**: the `LootTable` assets in `sharedassets1.assets`.
- **Gunsmith Expansion 2.1.1** (Workshop decompile): crate values; `GunHelper.UpdateCurrentGunStats` after its caliber conversion (+75 value).
- **Numbers.** Worth per find, the shares and the night model come from scratch scripts over a copy of `loot.json` with the edits above. The fitted-gun means come from slot-by-slot expected values at the chances above. No repo files were written for them.

### Alternatives Considered
- **Gate tier 3 behind a clear.** Rejected 2026-11-14; not revived.
- **Foundry depth and boss into tier 3** (the first draft). It is now Option E, probably out.
- **Raise every area's tier by one.** Rejected in 2611140112.
- **`allModuleTable` as tier 3.** It is worth 80, below tier 2's best table.
- **Credits instead of items for deep finds.** They feed the bribe rule and move KO.
- **A stat-based premium for fitted guns** (a price bonus for good stats). The game prices parts additively; inventing a multiplier would make NE's guns worth more than the game's own.
- **A `pool` of attachments** (`+WEAPON_MOD`). It lets other mods' attachments and prices in, and breaks the cap.

---

## Revision Log

- **2026-11-29:** Revised on the user's correction. History now records the user's reason for the 2026-11-14 rejection (the game tops out at tier 2; tier 3 must feel better than tier 2) beside the proposer's reading. Scope moved to future areas only: the Foundry's depth and boss bump became Option E (probably out), and a `top_tier` area var gates tier 3. Added Part L, the smoothed and slightly nerfed ladder: weight edits to `ne_tier0`, `ne_tier1`, `ne_tier2` and `ne_arms`, Annex and Foundry jackpots, before and after numbers, credits a run and the kit's cost, the side content on the curve, and the bribe-rule and gate checks. Added Part F, fitted guns as the premium: the decompile's slot, value and `FitGunMod` findings; the bands; the cap; EF `with.fit` with its tests; the `ef_found_fitted` key. Options and the recommendation were rewritten (L1 + B). The open questions were rewritten, dropping "above the Foundry", the depth bump, in-night usables, the peddler and `ne_status_deep`, which the user has answered or which no longer apply. Kept: the goods, kit and salvage tables (the loose shotgun is now fitted), the trade hooks, and the exclusions.
