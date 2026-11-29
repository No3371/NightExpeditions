# Loot Tier 3: Deep Stock for Areas Above the Foundry

> **Status:** Draft
> **Author:** Claude Opus 5.5 (proposer)
> **Parent:** User
> **Related Projex:** closed: 2611140112-loot-and-progression-proposal.md (tier 3 behind a clear: rejected 2026-11-14) | 2611291852-trades-after-dark-imagine.md (T4 seams: trade-only finds; hooks left here, nothing duplicated) | 2611290350-melee-purpose-proposal.md (M4 clean kit, M8 blades as tools) | 2611270440-ne-content-expansion-a-imagine.md ("The Breakers" fourth area, payroll) | 2611270430-ne-content-expansion-b-imagine.md (place states that change drops) | 2611291759-margin-tiers-plan.md (changes the search's double-find band; measure after it) | EF: 2611261840-procedural-loot-pool-plan.md, 2611262142-loot-count-size-caliber-plan.md

---

## Summary

The game's own loot tops out at tier 2 (`t2moduleTable`; no vanilla table sits above it), and so does NE's: every search, boss room and side passage ends at `ne_tier2`. A tier 3 has to be **a new tier that feels better than tier 2**, and it is for **future areas above the Foundry**, not for the Foundry itself.

**The user's principle (2026-11-29):** "Higher level loots should not straight exclude plain guns or lower tier items." Every tier holds the tier below it as a nested entry, at a smaller share, with its own premium on top. Plain guns stay at every tier.

Two parts, independent but planned together:

1. **Smooth the existing curve, nest the tiers, and nerf a little.**
   - Today a find steps ×1.84 from the Sump to the Annex but only ×1.29 from the Annex to the Foundry. An Annex deeper find (75) is worth more than a Foundry find (55) because the Foundry's table is padded with scrap.
   - Tiers 1 and 2 cut lower stock off. Tier 1 has no junk, household goods or food. Tier 2 has no tier-1 tables and no supplies.
   - After the edits, `ne_tier1` holds `ne_tier0` (18% of its finds), `ne_tier2` holds `ne_tier1` (18.5% in the Annex, 12% in the Foundry), and `ne_tier3` holds `ne_tier2` (55%).
   - Weight edits, plus two jackpots, give a ladder of **22 / 38 / 65 / 121** credits a find (×1.73 / ×1.73 / ×1.83).
   - A cleared night goes **467 / 1100 / 1319** → **444 / 884 / 1374**, with about **2450** for a tier-3 area. With the Annex jackpot at 450 instead of 400, the Annex is 921.
   - Shares of in-night items (supplies, arms, cards, Sump water) that a table already had stay within half a point. Nesting adds small new shares: food and water in tier 1, and supplies at 2–4% in tier 2. That is the one mechanism change, measured against the gate.
2. **`ne_tier3` with fitted guns as the premium.**
   - A tier-3 find mixes sellable goods, usable kit, salvage and plain guns with the whole tier-2 table.
   - About 1 find in 24 is a **gun with attachments already fitted**. That is an addition, never a replacement: plain Glocks, SMGs and shotguns also drop.
   - The game prices a gun as its own value plus every fitted part's value, so a fitted SMG is worth 430 on average and up to 870 (×3.1 its 280). A tier-3 boss gives one well-fitted gun (mean 560).
   - EF has no way to fit attachments to a dropped item yet. The game's own `PreBuiltItemHelper.FitGunMod(gun, modId)` does it, so the EF addition is one compiled `with` field: `fit`.

**Recommendation:** ladder L1 (Annex jackpot 400; L1b at 450 is listed beside it) plus Option B (mixed deep stock with rolled fitted guns). Tier 3 sits behind an area var, so the Sump, the Annex and the Foundry never reach it.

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
- **What each tier keeps from below** (`loot.json:660-780`):

| Tier | Keeps from the tier below | Cuts off |
|---|---|---|
| `ne_tier1` | `materialTable`, `toolTable`, `medicalTable`, `ne_supplies`; `ne_sump_water` in the Sump only | `junkTable`, `householdTable`, `ne_sump_food`; water outside the Sump |
| `ne_tier2` | `medicalTable`, `accessCardTable`, `ne_arms`; `junkTable` in the Foundry | `materialTable`, `toolTable`, `makeshiftWeaponTable`, `t1moduleTable`, **`ne_supplies`**, water, food |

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
5. **Higher tiers cut lower stock off** (the table above), against the user's principle. A tier-2 find can never be a plain tool, material or bandage, and a tier-1 find can never be food.

### Why Now

- The user has asked for it three times: "we don't have good loot table for areas above the Foundry"; "a new tier that feels better than tier 2 … for future areas. … existing rewards can be nerfed a bit, with the curve smoothed. … modded guns can be dropped as premium rewards"; and "Higher level loots should not straight exclude plain guns or lower tier items".
- A future area (NE's own "The Breakers" or a neighbour's add-on) needs a table to point at before it is written. `docs/extending.md` currently tells authors to use `loot_tier: 2`.
- EF's `pool` filters and the count, size and caliber filters landed on 2026-11-26.

---

## Proposed Change

### Overview

| Part | What | Moves existing rows? |
|---|---|---|
| **L. Ladder** | Each tier nests the one below; weight edits to `ne_tier0`, `ne_tier1`, `ne_tier2` and `ne_arms`; Annex and Foundry jackpots | Yes: loot dice reshuffle; credit tallies; existing in-night shares within half a point, plus small new ones from nesting |
| **T. Tier 3** | `ne_tier3` and its slices; a `top_tier` area var; the boss's fitted gun | No: no existing area reaches it (digest-identical) |
| **F. Fitted guns** | NE tables `ne_fitted_guns`, `ne_fitted_guns_boss` and `ne_fit_*`; EF `with.fit` | No (tier 3 only) |

### L. The smoothed ladder

**The rule: a tier holds the tier below it.** Each table gets one `{ "loot": "<the tier below>" }` entry, so the lower stock arrives with its own odds and its own area gates. The chain runs down: a tier-2 find can be a tier-1 find, which can be a tier-0 find. The tier's own stock is the premium on top. Direct weights are then retuned to keep each table's worth on the curve and its existing in-night shares where they were.

**Edits:**

| Table | Before | After |
|---|---|---|
| `ne_tier0` (140) | `toolTable` 10, `materialTable` 20 | `toolTable` 6, `materialTable` 24 |
| `ne_tier1` (Annex 440, Sump 460 → 540, 543) | `materialTable` 60, `toolTable` 60, `medicalTable` 60, `makeshiftWeaponTable` 60, `t1moduleTable` 60, cards 20 (Sump 10), Sump water 30, `ne_supplies` 90, `ne_arms` 30 | 75, 45, 60, 60, 60, cards 24 (Sump 12), Sump water 15, `ne_supplies` 89, `ne_arms` 37, **`loot ne_tier0` 100** |
| `ne_tier2` (Annex 220 → 270) | `t2moduleTable` 30, cards 40, `medicalTable` 60, `ne_arms` 90 | 19, 47, 47, 107, **`loot ne_tier1` 50** |
| `ne_tier2`, the Foundry slice (`when: run.area_no == 3`; 120 of 340 → 147 of 417) | `scrap_metal` 60, `metal_ingot` 30, `junkTable` 30 | `scrap_metal` 22, `metal_ingot` 50, `system_module_overclock` 45, `common_electronic` 20, `furnace_module_blast` 10. `junkTable` moves out of the slice: junk still reaches the Foundry through the nested tiers |
| `ne_arms` (290) | `printed_gun` 60, `heavy_handmade_pistol` 40, `glock_receiver` 20, `smg` 10 | 85, 25, 10, **`smg` 10 (kept)**. Every plain gun stays; only the mid-priced pistols thin out |
| Jackpots (`areas.json` vars) | Sump 200, Annex 600, Foundry 1000 | 200, **400** (L1b: **450**), **950** |

These do not change:
- `ne_supplies`, `ne_sump_water` and `ne_sump_food` themselves, `heavy_pistol_ammo_p` (60 of 290 in `ne_arms`), `combat_knife`, the Gunsmith entries;
- tips, `drop_credits`, `haul`, `find_credits`;
- the boss's tier ask, the peddler, slots and door.

**Lower-stock shares, after.** "Lower stock" is the nested entry's share of finds. The second column follows it all the way down.

| Table | Holds | Share of finds | Of which tier 0 |
|---|---|---:|---:|
| `ne_tier1` (Sump, Annex) | `ne_tier0` | 18.1%, 18.2% | 18% |
| `ne_tier2` (Annex) | `ne_tier1` | 18.5% | 3.4% |
| `ne_tier2` (Foundry) | `ne_tier1` | 12.0% | 2.2% |
| `ne_tier3` | `ne_tier2` | 54.7% | 1.9% |

Tier 3's share is the largest because its own stock averages about 2.6× tier 2's worth. About half the finds have to be lower stock to keep a find near ×1.8.

**In-night shares** (effective, through nesting):

| Share | `ne_tier1` Sump / Annex | `ne_tier2` Annex / Foundry |
|---|---|---|
| `ne_supplies` (ammo, bandages) | 0.196 / 0.205 → 0.200 / 0.201 | 0 / 0 → **0.037 / 0.024 (new)** |
| `ne_arms` | 0.065 / 0.068 → 0.067 / 0.067 | 0.409 / 0.265 → 0.409 / 0.265 |
| `heavy_pistol_ammo_p` | 0.025 / 0.026 → 0.026 / 0.026 | 0.085 / 0.055 → 0.087 / 0.056 |
| Cards | 0.022 / 0.045 → 0.022 / 0.044 | 0.182 / 0.118 → 0.182 / 0.118 |
| Sump water | 0.065 / 0 → 0.066 / **0.039 (new)** | 0 → 0.007 / 0.005 (new) |
| Food (`#food`, used by events) | 0 → **0.026 / 0.026 (new)** | 0 → 0.005 / 0.003 (new) |

- Nesting cannot keep a share that a lower tier carries at exactly 0 in the tier above, so the new shares are the cost of the principle.
- The largest is supplies in tier 2: about 1 in 27 of the Annex's deeper finds and 1 in 42 of the Foundry's finds become ammo or bandages. That should lower KO a little in both, and more in the Foundry, where every find is tier 2.
- It is measured as its own step (see Balance). The dial is the `loot ne_tier1` weight in `ne_tier2`: at 25 instead of 50 the new supplies halve, and `t2moduleTable` is retuned to hold the worth.

**Worth a find, before and after:**

| Table (where) | Before | After | Change |
|---|---:|---:|---:|
| `ne_tier0` (Sump) | 23.0 | 21.9 | −5% |
| `ne_tier1` (Sump deeper, boss) | 40.3 | 36.5 | −9% |
| `ne_tier1` (Annex) | 42.4 | 37.8 | −11% |
| `ne_tier2` (Annex deeper, boss) | 74.7 | 65.9 | −12% |
| `ne_tier2` (Foundry) | 54.9 | 65.1 | +19% |
| `ne_tier3` (tier-3 area) | — | 120.7 (126.7 with Gunsmith) | new |
| `ne_arms` | 96.4 (108) | 84.7 (97.4) | −12% |

The steps between the areas' own finds:
- before: ×1.84, ×1.29;
- after: ×1.73 (Sump to Annex), ×1.72 (Annex to Foundry), ×1.85 (Foundry to a tier-3 area).

The Annex's deeper finds and the Foundry's finds are now within 1% of each other (65.9 and 65.1).

**Why these levers.**
- Vanilla tables are inert stand-ins in ef-sim, and the bots read no item worth. Shifting weight between vanilla tables therefore changes worth without changing any in-night supply.
- `ne_arms` keeps every gun. Its worth comes down by thinning the 160 and 200 pistols toward the 40 printed gun, while the SMG stays at 10.
- The Foundry slice stays "dead machinery", but at salvage prices rather than junk prices.

**A cleared night, before and after** (same model):

| Area | Before | L1 (Annex 400) | L1b (Annex 450) | Step before | Steps L1 | Steps L1b |
|---|---:|---:|---:|---:|---:|---:|
| Sump | 467 | 444 (−5%) | 444 (−5%) | — | — | — |
| Annex | 1100 | 884 (−20%) | 921 (−16%) | ×2.35 | ×1.99 | ×2.08 |
| Foundry | 1319 | 1374 (+4%) | 1374 (+4%) | ×1.20 | ×1.55 | ×1.49 |
| Tier-3 area (model, below) | — | ~2450 | ~2450 | | ×1.78 | ×1.78 |

- Overall this is a nerf: the Annex, where mid-game nights are spent, loses a sixth to a fifth. The Sump loses 5%, and the Foundry gains 4% because its padding is gone.
- **L1b (Annex jackpot 450)** is the softer Annex nerf. It keeps careful Annex credits at 213 a run, against 198, at the cost of a ×2.08 first step and a ×1.49 second. Both are listed for the user. The coordinator recommended L1b to the user.
- **The first step stays near ×2.0.** The Sump jackpot is a quarter of a cleared Sump night. Reaching ×1.84 needs the Sump jackpot at 250 (variant L2: Sump 481). That is a buff, it moves the Sump side passage's bribe rule (see Balance), and it brings careful Sump credits (188 a run) level with the Annex's.
- **Variant L3 (items only, no jackpot change)** leaves the first step at about ×2.3 and the second at about ×1.35. The bend is mostly the jackpots, so item edits alone cannot smooth it.

**What players feel.**

| | Sump | Annex L1 / L1b | Foundry |
|---|---:|---:|---:|
| Careful credits a run, before → after | 154 → 154 | 258 → 198 / 213 | 338 → 325 |
| Careful runs to the 760 drug kit (credits only) | 4.9 → 4.9 | 2.9 → 3.8 / 3.6 | 2.2 → 2.3 |
| Items on a cleared night, before → after | 297 → 274 | 575 → 509 | 494 → 586 |

- `docs/balance.md`'s "about two Foundry nights" becomes "two to three".
- In credits, the Annex leads the Sump by +29% (L1) or +38% (L1b) on a careful run. Its edge is in items (×1.86) and in clearing. This is the main cost of the Annex nerf, and it goes to the user (open question).

**Where the side content sits on the new curve.**
- **Commissary job.** About 107 credits of food careful, or about 197 for a full job with the guards' drops, at under 1% KO. It is paid in reputation. That is below a cleared Sump night (444), about a careful Sump run's credits, and untouched by L (its shelf branches before any tier).
- **Butcher Hunt.** About 300 credits a win plus about 620 of goods (its `docs/balance.md`), so about 920. That was 0.84× an Annex night. After L it is 1.04× (L1) or 1.00× (L1b), between the Annex (884 or 921) and the Foundry (1374). Nothing in it reads a tier, so nothing changes in its pack. Whether to trim it to stay under the Annex is a question for Butcher Hunt, not for this proposal.

### T. Tier 3, for areas above the Foundry

**Reaching it.** There is one new area var, `top_tier`, the highest table that area's finds can reach (default 2):
- `find_loot`: `from: ["ne_tier0", "ne_tier1", "ne_tier2", "ne_tier3"]`, `index: min(max(2, val.top_tier), arg.tier + bump)`. The bump term is kept exactly as written, so its `dice(1, 100)` is drawn as before;
- the Sump, the Annex and the Foundry have no `top_tier`, so they cap at 2 exactly as today and are digest-identical;
- a future area sets `loot_tier: 3, top_tier: 3, area_no: 5+`. Every find is tier 3, and its deeper bump has nothing above it.

**Its boss.** "One tier up" cannot rise above 3, so a tier-3 boss pays one well-fitted gun in place of one of its finds (`combat.json:496`):
- the count becomes `(run.branched ? 4 : 3) - (run.loot_tier >= 3 ? 1 : 0)`;
- then `if run.loot_tier >= 3: give_loot ne_fitted_guns_boss`. A false `if` draws no dice, so the other areas are identical.

**The peddler, the slots and the door** are unchanged. EF clamps the cart's index to its three-table list, so a tier-3 area's cart sells tier 2. Deep stock is found, never bought.

**Contents.** The goods, kit and salvage tables are kept from the first draft.
- Plain guns are their own direct entries in `ne_tier3`: Glock, SMG and shotgun at 3 each. Through the nested `ne_tier2`, its `ne_arms` adds all of NE's plain guns.
- So the loose shotgun moves from the kit slice to those entries.
- The whole tier-2 table, and through it tiers 1 and 0, is the lower stock.

```json
"ne_deep_goods":   [ skincare_cream 5, pheromone_perfume 10, neuroactive_perfume 15, bottled_water_premium 10,
                     box_tampon 25, blue_blood_bag 5, nudka 20, water_filter_adv 5, portable_water_purifier 5 ]  // 188
"ne_deep_kit":     [ revolver 15, stun_gun 10, stun_baton 10, combat_machete 15, silencer2 10, laser2 10,
                     match_barrel 10, mag_10mm_smg_box 10, armor_lining 10, large_purple_injector 5, black_injector 3,
                     gsx_crate_parts 10*, gsx_crate_weapon 10*, gsx_crate_collector 2* ]                      // 153 (182 with *)
"ne_deep_salvage": [ metal_ingot 30, common_electronic 20, advanced_flux_agent 10, rare_electronic 8,
                     system_module_overclock 10, furnace_module_blast 5, system_capped_neural_core 2 ]         // 120
"ne_tier3":        [ loot ne_deep_goods 25, loot ne_deep_kit 20, loot ne_deep_salvage 25, loot ne_fitted_guns 8,
                     item glock_receiver 3, item smg 3, item shotgun 3, loot ne_tier2 105 ]       // 120.7 (126.7 with *)
* when: mod(gunsmith_expansion)
```

What each slice contributes (192 weight; a tier-3 area's `area_no` keeps the Foundry slice of `ne_tier2` out, so `ne_tier2` there is worth 65.9):

| Slice | Share of finds | Worth | Share of the find's worth |
|---|---:|---:|---:|
| Goods | 13.0% | 188 | 20% |
| Kit | 10.4% | 153 | 13% |
| Salvage | 13.0% | 120 | 13% |
| Fitted guns | 4.2% (1 in 24) | 392 | 14% |
| Plain guns (direct) | 4.7% | 263 | 10% |
| Lower stock (`ne_tier2`, and through it tiers 1 and 0) | 54.7% | 65.9 | 30% |

Plain guns in all, including those through the nested `ne_arms`: an SMG is 2.3% of tier-3 finds, a Glock 2.3%, a shotgun 1.6%, and the printed and handmade pistols about 11% between them.

A future area adds its own slice as an entry with `when: run.area_no == N` (the pattern the Foundry slice uses), and trades add theirs with `when: val.trade_X`. A `when`-false entry sits out of the roll, so one area's slice changes no other area's odds.

**A tier-3 cleared night (model, starting values for that area's own plan):**
- 6 room finds × 120.7 = 724;
- 2 boss finds × 120.7 + 1 well-fitted gun (559) = 800;
- jackpot 1100 at mean 825;
- about 100 in other credits;
- about **2450** in total, ×1.78 the Foundry.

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
| Fitted | `ne_fitted_guns`, 1 in 24 tier-3 finds | 40% | good | 2.4–2.8 | **392** (×1.4–1.65) | 200–805 |
| Well fitted | `ne_fitted_guns_boss`, one per tier-3 boss | 80% | excellent | 4.8–5.6 | **559** (×1.9–2.4) | 224–840 |

- **The cap holds by construction:**
  - vanilla attachments only, each 100 or less (no `gl` at 150);
  - explicit ids, no `pool`, so other mods' attachments cannot join;
  - no hypertech;
  - the top roll (SMG, every slot, excellent condition, two specials) is about 840, below the 1200 collector crate and below a tier-3 jackpot's mean.
- **Frequency:** about 0.3 fitted guns a cleared tier-3 night from searches, plus the boss's one. That is about 1.3 a cleared night, about 0.5 a careful run at a Foundry-like 40% clear. Plain guns stay more common than fitted ones: plain Glocks, SMGs and shotguns come to about 0.5 a cleared night (6.2% of finds, direct and nested), before counting the cheaper pistols.
- **An addition, never a replacement.** Every plain gun keeps its place: `ne_arms` keeps the SMG at every tier, and `ne_tier3` adds plain Glocks, SMGs and shotguns beside the fitted ones.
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

**L variants** (choose one; all use the nested tiers):

| Variant | Jackpots (Sump / Annex / Foundry) | Cleared nights | Steps | Careful runs to 760 |
|---|---|---|---|---|
| L1 (default) | 200 / 400 / 950 | 444 / 884 / 1374 | ×1.99, ×1.55 | 4.9 / 3.8 / 2.3 |
| **L1b** (the coordinator's recommendation to the user) | 200 / 450 / 950 | 444 / 921 / 1374 | ×2.08, ×1.49 | 4.9 / 3.6 / 2.3 |
| L2 | 250 / 400 / 950 | 481 / 884 / 1374 | ×1.84, ×1.55 | 4.0 / 3.8 / 2.3 |
| L3 | 200 / 600 / 1000 (unchanged) | 444 / 1034 / 1411 | ×2.33, ×1.36 | 4.9 / 2.9 / 2.2 |

- L1 and L1b differ only in the Annex jackpot.
- L1b is the gentler nerf: the Annex loses 16% instead of 20%, and keeps +38% careful credits over the Sump instead of +29%. Its second step dips just under ×1.5.
- Both keep the bribe invariant: Annex 450 pays at least 225.
- L2 moves the Sump side passage's bribe rule.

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

#### Option D: Pure deep stock, fewer finds (rejected by the user, 2026-11-29)
- **Description:** `ne_tier3` without lower stock: goods, kit, salvage and fitted guns only, about 190 a find.
- **Rejected:** "Higher level loots should not straight exclude plain guns or lower tier items". Tier 3 is mixed, with the tiers below nested in it.

#### Option E (optional, probably out): Foundry depth and boss reach tier 3
- **Description:** the first draft's path: the Foundry's deeper finds (25% a floor) and its boss roll tier 3.
- **Why it is probably out:**
  - a future area needs a reason to exist, and tier 3 in the Foundry takes that reason away;
  - it also brings tier 3 into the 20-pair matched gate (+3.72 against +3.0), since the Foundry's rows reshuffle and its KO would need re-measuring.
- If the user wants a Foundry gradient later, it fits behind `top_tier: 3` on the Foundry alone.

### Recommended Approach

**L1 (or L1b) + B.**
- L nests every tier in the one above, as the user's principle asks. It nerfs a little overall (Annex −20% or −16%, Sump −5%, Foundry +4%) and smooths both curves:
  - per find, ×1.84 / ×1.29 becomes ×1.73 / ×1.72 / ×1.85;
  - per cleared night, ×2.35 / ×1.20 becomes ×1.99 / ×1.55 (L1) or ×2.08 / ×1.49 (L1b).
- The choice between L1 and L1b is the user's. L1 smooths more; L1b nerfs the Annex less.
- B gives tier 3 content that tier 2 cannot give, with the user's premium on top of plain guns and lower stock. Its cost is one EF field that calls the game's own helper.
- T keeps every existing area digest-identical, so L can be measured on its own.
- A is the fallback if EF work must wait. C is a later variant for an area's own named sets.

---

## Interplay

### Where it applies
- **Only areas with `top_tier: 3`**: future areas, `area_no` 5 and up. Every find is tier 3, and the boss gives a well-fitted gun in place of one find.
- **The Sump, the Annex and the Foundry: never.** They get L only.
- **The Commissary:** no change from L or T (its shelf branches first).

### What a player needs to use it
- **Goods** (13% of finds, 20% of the worth): a counter, so any start, including the five that cannot set out without buying a weapon. Four fill upper-level requests, and the water goods suit the water merchant and the farmer.
- **Kit** (10%): non-lethal and melee play (stun gun, baton, machete), anyone carrying drugs (Immunivax, Synaprest), gunsmiths (attachments, crates).
- **Salvage** (13%): machine builders (furnace, modules, the salvage and refurbishing loops).
- **Plain guns** (4.7% direct, plus those in the nested `ne_arms`): fighters and gunsmiths, as in every tier.
- **Fitted guns** (1 in 24, plus the boss's): sold whole at the summed price by any start, stripped by a gunsmith, or handed in for a client's gun order, where the current stats and the premium of up to 50% of market price count. They are contraband (gun factories `InitContrabandItem`), so a non-fence start carries the usual search risk home.
- **Lower stock** (55%): the whole tier-2 table, with tiers 1 and 0 inside it. A deep find can still be plain, down to a bandage or a cup noodle.

### Other mods
- **Gunsmith Expansion.**
  - Its crates stay in `ne_deep_kit` and `ne_arms` behind `mod(gunsmith_expansion)`. The collector crate is 2 in 130 of the kit slice, about 1 in 620 tier-3 finds, beside the Foundry bosses' existing drops. Each collector opened without a Malorian raises its pity counter.
  - Fitted guns use vanilla ids only, so its own guns, attachments and caliber kits never join the premium: the cap holds with it installed.
  - Its benches and pickers see fitted mods as ordinary slot children, because `FitGunMod` uses the game's own slots.
  - `expect.loot` splits into `never_prefix: "gsx_"` without it and `must_roll` with it, as today.
- **Butcher Hunt.** Unaffected in its pack. On the new curve it pays about 1.04× (L1) or 1.00× (L1b) an Annex night, up from 0.84×.
- **Trades (2611291852-trades-after-dark-imagine.md).** Tier 3 authors no seam. It leaves the hooks:
  - named slices a trade can patch;
  - sibling entries with `when: val.trade_X`;
  - the goods slice, which a fence's `with.stolen` variant could read;
  - a trade's own fixed loadout (Option C form) as a fitted-gun entry.

  T4's "best piece per trade" goes in the future area's slice. It no longer goes in the Foundry, because the Foundry gets no tier 3.

---

## Balance Strategy

The Plan lands this in four measured steps:

1. **T + F first: digest-identical.**
   - The `top_tier` index, `ne_tier3` and its tables, the boss's `if` and EF `fit` change no existing row: no area has `top_tier`, a false `if` draws no dice, and the index expression keeps the bump's draw.
   - `matched.py` with `ref_digest` must show all 82 rows identical.
2. **L's jackpots: KO-identical.**
   - The bots' bribe rule is `standoff && (hp low || shots_left <= 3) && run.credits >= 200`. It reads credits, never items.
   - The jackpot is paid before `branch_out`, so the side passage's bribes see it. At the minimum roll (50%), Annex 400 pays 200 and Foundry 950 pays 475; with the 60 starting credits a bot can always bribe after any Annex or Foundry boss, before and after the change.
   - So KO, clear rate and every non-credit tally must stay identical. Only `credits_found` moves.
   - L2's Sump jackpot (min 100 → 125) does cross the 200 line in the Sump side passage. If chosen, it is measured as a mechanism change.
3. **L's weights without the nesting: dice reshuffle.**
   - These are the edits that leave every in-night share exact:
     - the vanilla-table shifts inside each table, at the old totals;
     - the Foundry slice's new items, scaled to its old 120 weight;
     - `ne_arms` (pistols thinned, SMG kept, 290 total).
   - The worth lands between today's and the final ladder's.
   - Every row that searches the Sump, the Annex or the Foundry moves: all but the Commissary rows (71–73, 80–81). KO moves by noise only, about ±0.35 pp on the 20-pair mean at 4000 runs.
   - Check first: if any bot equips a found gun, thinning the 160 and 200 pistols is a mechanism change for that row. The Plan greps `sim.json` for a pick on a firearm.
4. **The nesting: a mechanism change.**
   - The `loot ne_tier0` entry in `ne_tier1`, the `loot ne_tier1` entry in `ne_tier2`, the retuned direct weights and totals, and the Foundry slice at 147.
   - Existing in-night shares stay within half a point. The new shares are small but real:
     - supplies in tier 2 (Annex 3.7%, Foundry 2.4%);
     - food in tier 1 (2.6%) and in tier 2 (0.3–0.5%);
     - water in the Annex (3.9% of tier 1).
   - Expected: KO falls a little in the Annex and a little more in the Foundry. The Foundry gets supplies on every find, the Annex only on deeper and boss finds, so the matched gap can shrink.
   - **The gate:** `tools/matched.py` stands at +3.72 against +3.0. Rerun at 4000 runs after step 3 and after step 4, so the nesting's own effect is visible. If step 4 lands under 3.0:
     - first halve the nested share in `ne_tier2` (50 → 25) and retune `t2moduleTable` to hold the worth;
     - then go back to the user.
     - Never weaken fights for loot, and never drop the lower stock again.

**Measurement.**
- `run.deep_found` (`find_loot` adds `run.given` when the resolved index is 3, like `run.bays_found`) goes in `sim.json` `tally`. It is 0 on every row today.
- The future area's rows will read about 8 a cleared night.

**Loot `expect` cases** (`sim.json` `expect.loot`):
1. `["ne_tier3"]`, 2000 rolls: `must_roll` every explicit non-Gunsmith id and the fitted ids (needs the ef-sim log), with `never_prefix: "gsx_"`;
2. the same with `"mods": ["gunsmith_expansion"]`: `must_roll` the three crates;
3. `ne_foundry`, `["ne_tier2"]`: `must_roll` `system_module_overclock`, `common_electronic`, `furnace_module_blast`, and one tier-1 and one tier-0 id (for example `bandage_item` and `cup_noodle`), proving the nesting reaches down;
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
| Annex players feel the −20% | Med | Med | It is the outlier being fixed; the loss is mostly the jackpot; L1b (Annex 450: night 921, −16%) is the dial |
| Careful Annex credits a run (198, or 213 in L1b) sit close to the Sump's (154) | Med | Med | The items gap stays ×1.86; open question |
| The matched gate dips under +3.0 by reshuffle | Low–Med | Med | Rerun at 4000; re-weight; never touch fights |
| The nesting's new supplies in tier 2 lower Foundry KO more than the Annex's and shrink the gap | Med | Med | Measured as its own step; halve the nested share first; the lower stock stays |
| A misspelled id rolls nothing | Med | Low | Ids copied from the decompile's `Add("id", …)`; `must_roll`; the DevTools samples |
| A fitted mod doesn't fit its gun | Low | Low | Per-gun slot tables built from `AllowOnlyWeapon`; the game destroys a misfit and EF notes it; the samples check every table |
| Fitted guns inflate the economy | Low | Med | Additive price (no value created); vanilla mods only, each 100 or less; top roll ~840; 1 in 24 tier-3 finds plus one a boss; tier-3 areas only |
| A fitted gun is too large for the ground window | Low | Low | Read cells in game (`GUN_SIZE_TAG`); EF logs "could not give" |
| `FitGunMod`'s cocking sound plays at the drop | Med | Low | Accept it, or fit before the item is placed (the Plan checks the order in `GiveItem`) |

### Breaking Changes
- None for saves.
- Patches that replace `find_loot`'s `give_loot` must add `ne_tier3` and the `top_tier` index, or their areas stay capped at 2.
- Add-ons that `add` to `ne_tier1`, `ne_tier2` or `ne_arms` keep working, but their entries' shares fall a little where the nesting raised the totals (`ne_tier1` 440 → 540, `ne_tier2` 220 → 270, the Foundry's 340 → 417). An entry added to `ne_tier0` or `ne_tier1` now also reaches the tiers above it.
- An add-on area at `loot_tier: 2` keeps today's behaviour. It reaches tier 3 only by setting `top_tier: 3`.

---

## Open Questions

- [ ] **The Annex jackpot: L1 (400) or L1b (450).** L1: Annex night 884 (−20%), steps ×1.99 / ×1.55, 3.8 careful runs to 760. L1b, the coordinator's recommendation: 921 (−16%), ×2.08 / ×1.49, 3.6 runs. L2's Sump 250 remains an add-on for a ×1.84 first step; it is a small buff and moves the Sump side passage.
- [ ] **Credits against items.** A careful Annex run earns 198 (L1) or 213 (L1b) credits against the Sump's 154, and the Annex's lead is in items. Is that acceptable, or should the tip or the drops carry some of the Annex's edge? Either would move KO through the bribe rule.
- [ ] **The nested shares.** Tier 1 holds tier 0 at 18%, tier 2 holds tier 1 at 18.5% (Annex) and 12% (Foundry), and tier 3 holds tier 2 at 55%. Are those the "smaller share" the principle means? Tier 3's share is near half because its own stock is worth about 2.6× tier 2's.
- [ ] **Fitted guns: rolled (B) or fixed named sets (C)**, and the bands: 40% / good for finds, 80% / excellent for the boss?
- [ ] **Stolen mark.** Should deep goods or fitted guns carry `with.stolen`? That rewards the fence trade and hurts other starts' resale. The default is no.
- [ ] **The tier-3 boss.** Is one well-fitted gun in place of one find, with a jackpot of about 1100, the right starting point for the first tier-3 area?
- [ ] **EF `fit`.** The name, the `chance` form and the misfit rule. These are for EF's owner to confirm before the Plan.
- [ ] **The Foundry.** Confirm that Option E is out: no tier-3 reach for the Foundry's depth or boss.

---

## Next Steps

If accepted:
1. EF: `/plan-projex.md` for `with.fit` (Core, loader, game host, ef-sim, text, docs, tests, DevTools samples). It can land before or beside NE's plan.
2. NE: `/plan-projex.md` in the four steps of the Balance Strategy, with the docs list:
   - T + F, digest-identical;
   - jackpots, KO-identical;
   - weights, by reshuffle;
   - nesting, a measured mechanism change against the gate.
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
- **The SMG leaves `ne_arms` and returns only fitted** (the second draft). Rejected by the user on 2026-11-29: plain guns stay at every tier, and fitted guns are an addition.
- **Pure tier 3 (Option D).** Rejected by the user on 2026-11-29: higher tiers keep the lower ones.

---

## Revision Log

- **2026-11-29:** Revised on the user's correction. History now records the user's reason for the 2026-11-14 rejection (the game tops out at tier 2; tier 3 must feel better than tier 2) beside the proposer's reading. Scope moved to future areas only: the Foundry's depth and boss bump became Option E (probably out), and a `top_tier` area var gates tier 3. Added Part L, the smoothed and slightly nerfed ladder: weight edits to `ne_tier0`, `ne_tier1`, `ne_tier2` and `ne_arms`, Annex and Foundry jackpots, before and after numbers, credits a run and the kit's cost, the side content on the curve, and the bribe-rule and gate checks. Added Part F, fitted guns as the premium: the decompile's slot, value and `FitGunMod` findings; the bands; the cap; EF `with.fit` with its tests; the `ef_found_fitted` key. Options and the recommendation were rewritten (L1 + B). The open questions were rewritten, dropping "above the Foundry", the depth bump, in-night usables, the peddler and `ne_status_deep`, which the user has answered or which no longer apply. Kept: the goods, kit and salvage tables (the loose shotgun is now fitted), the trade hooks, and the exclusions.
- **2026-11-29:** Revised on the user's principle: "Higher level loots should not straight exclude plain guns or lower tier items".
  - Every tier now nests the one below (`loot ne_tier0` in `ne_tier1`, `loot ne_tier1` in `ne_tier2`, `loot ne_tier2` in `ne_tier3`). Current State records what tiers 1 and 2 cut off today (Gap 5).
  - Direct weights were retuned to hold the curve: 21.9 / 37.8 / 65.1–65.9 / 120.7 a find. The shares are reported: lower stock 18% / 18.5% (Foundry 12%) / 55%; in-night shares within half a point; new shares from nesting listed.
  - The nesting is added to the Balance Strategy as its own measured step 4.
  - The SMG stays in `ne_arms` (only the mid-priced pistols thin out). Tier 3 adds plain Glock, SMG and shotgun entries, and fitted guns are now 1 in 24 tier-3 finds.
  - The night, credit and kit numbers were re-run for L1 (Annex 400) and L1b (Annex 450, the coordinator's recommendation), now listed side by side.
  - Option D is marked rejected. The open questions on the SMG and on pure or mixed tier 3 are removed as answered. A question on the nested shares is added.
