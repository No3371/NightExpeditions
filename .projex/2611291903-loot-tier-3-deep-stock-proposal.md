# Loot Tier 3: Deep Stock for Areas Above the Foundry

> **Status:** Draft
> **Author:** Claude Opus 5.5 (proposer)
> **Parent:** User
> **Related Projex:** closed: 2611140112-loot-and-progression-proposal.md (tier 3 behind a clear: rejected 2026-11-14) | 2611291852-trades-after-dark-imagine.md (T4 seams: trade-only finds; hooks left here, nothing duplicated) | 2611290350-melee-purpose-proposal.md (M4 clean kit, M8 blades as tools) | 2611270440-ne-content-expansion-a-imagine.md ("The Breakers" fourth area, payroll) | 2611270430-ne-content-expansion-b-imagine.md (place states that change drops) | 2611291759-margin-tiers-plan.md (changes the search's double-find band; measure after it) | 2611300216-deeper-finds-curve-patch.md (deeper finds now on a curve, `val.deeper`; credits on `val.haul`'s own curve; bump re-ruled 2026-12-02 to `0.5 × (depth ÷ rooms)²`) | 2612021749-deeper-finds-squared-curve-patch.md (the ruled curve shipped 2026-12-02, rounded down: Annex and Foundry 1 / 5 / 12 / 22 / 34%; matched gate +3.18) | 2611302101-decisions-to-review-memo.md (user rulings 2026-12-02: L1b, nesting, Sump food, the curve) | EF: 2611261840-procedural-loot-pool-plan.md, 2611262142-loot-count-size-caliber-plan.md | 2612030522-loot-ladder-and-tier-3-walkthrough.md (Part L and Part T without fitted guns shipped 2026-12-03; Part F open)

---

## Summary

The game's own loot tops out at tier 2 (`t2moduleTable`; no vanilla table sits above it), and so does NE's: every search, boss room and side passage ends at `ne_tier2`. A tier 3 has to be **a new tier that feels better than tier 2**, and it is for **future areas above the Foundry**, not for the Foundry itself.

**The user's two rules (2026-11-29):**
- "Higher level loots should not straight exclude plain guns or lower tier items."
- "I want to keep each area's characteristics."

So every tier is split into two parts:
- a **generic core** (`ne_coreN`: the game's tables, `ne_supplies`, `ne_arms`, modules, cards, medical, plain guns), which holds the core of the tier below at a smaller share;
- the **area's themed slices**, gated by `run.area_no`, which never ride up into another area's finds.

Plain guns stay at every tier.

Two parts, independent but planned together:

1. **Smooth the existing curve, nest the generic cores, and nerf a little.**
   - Today a find steps ×1.84 from the Sump to the Annex but only ×1.29 from the Annex to the Foundry. An Annex deeper find (75) is worth more than a Foundry find (55), because the Foundry's slice is mostly scrap and junk.
   - Tiers 1 and 2 cut lower generic stock off. Tier 1 has no junk or household goods. Tier 2 has no tier-1 tables and no supplies.
   - After the edits, each core holds the core below it: the core-0 share in a tier-1 find is 18–19%; the core-1 share in a tier-2 find is 18.5% (Annex) and 12% (Foundry); the core-2 share in a tier-3 find is 55%.
   - The themed slices keep exactly today's shares:
     - Sump water and food: 35.7% of a Sump find;
     - Sump water in the Sump's deeper finds: 6.5% (now water and food at the same 6.5%: user ruling 2026-12-02);
     - the Annex's extra keycards;
     - the Foundry's slice: 35.3%.
   - None of them reaches another area.
   - Weight edits, plus two jackpots, give a ladder of **22 / 39 / 65 / 121** credits a find (×1.76 / ×1.69 / ×1.85).
   - ~~A cleared night goes **467 / 1100 / 1319** → **445 / 887 / 1375**, with about **2450** for a tier-3 area. With the Annex jackpot at 450 instead of 400, the Annex is 924.~~ (Superseded 2026-12-02: old deeper curve.) On the ruled deeper-finds curve (`0.5 × (depth ÷ rooms)²`), a cleared night goes **444 / 1033 / 1319** → **425 / 867 / 1375** with the chosen Annex jackpot 450 (L1b), steps ×2.04 / ×1.59, and about **2450** for a tier-3 area. Analytic, same model; pending sim confirmation.
   - In-night shares (supplies, arms, cards, Sump water) stay as they are in every tier-0 and tier-1 table. The new in-night items are supplies in tier 2 (Annex 3.9%, Foundry 2.5%), carried up by the generic core, and Sump food in the Sump's deeper and boss finds (2.5%, user ruling 2026-12-02). Both are one mechanism step, measured against the gate.
2. **`ne_tier3` with fitted guns as the premium.**
   - A tier-3 find mixes sellable goods, usable kit and plain guns with tier 2's generic core, plus the tier-3 area's own themed slice (a template the area's author fills).
   - About 1 find in 24 is a **gun with attachments already fitted**. That is an addition, never a replacement: plain Glocks, SMGs and shotguns also drop.
   - The game prices a gun as its own value plus every fitted part's value, so a fitted SMG is worth 430 on average and up to 870 (×3.1 its 280). A tier-3 boss gives one well-fitted gun (mean 560).
   - EF has no way to fit attachments to a dropped item yet. The game's own `PreBuiltItemHelper.FitGunMod(gun, modId)` does it, so the EF addition is one compiled `with` field: `fit`.

**Recommendation:** ladder ~~L1 (Annex jackpot 400; L1b at 450 is listed beside it)~~ **L1b (Annex jackpot 450: user ruling 2026-12-02)** plus Option B (mixed deep stock with rolled fitted guns). Tier 3 sits behind an area var, so the Sump, the Annex and the Foundry never reach it.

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

- **What is area-themed today.** These are the `run.area_no` gates, plus the one table only one area rolls:

| Table | Entry | Gate | Whose feel |
|---|---|---|---|
| `ne_tier0` | `ne_sump_water` 30, `ne_sump_food` 20 (50 of 140: 35.7%) | none; only the Sump rolls tier 0 as its own table | **The Sump:** water, filters, cheap food |
| `ne_tier1` | `ne_sump_water` 30 (6.5%) | `run.area_no == 1` | The Sump's deeper and boss finds |
| `ne_tier1` | `accessCardTable` 20 against 10 (4.5% against 2.2%) | `!= 1` / `== 1` | **The Annex:** twice the Sump's keycards, for its card doors |
| `ne_tier2` | `scrap_metal` 60, `metal_ingot` 30, `junkTable` 30 (120 of 340: 35.3%) | `run.area_no == 3` | **The Foundry:** "dead machinery" |

Everything else (the vanilla tables, `ne_supplies`, `ne_arms`, modules, cards' base share, medical) is generic, and every area draws it.

- The vanilla tables, mean worth a find:
  - `t2moduleTable` 90, `allModuleTable` 80, `accessCardTable` 75, `t1moduleTable` 70, `toolTable` 59;
  - `medicalTable` 35, `householdTable` 25, `makeshiftWeaponTable` 24, `materialTable` 21, `packedFoodTable` 20, `junkTable` 5.

**A cleared night.** The model assumes:
- 6 tiered room finds and 3 boss finds;
- the room bump at the floor-average haul (37.5% over 4 floors, 50% over 5); since 2611300216-deeper-finds-curve-patch.md the bump is `val.deeper`, `50 × (depth − 1) / depth`, whose floor average is 23.75% over 4 floors and 27% over 5, so this model's item and night figures (here and in Part L) need re-deriving before a plan (superseded 2026-12-02, next bullet);
- **the ruled curve (user ruling 2026-12-02):** the bump becomes `0.5 × (depth ÷ rooms)²`, rooms = floors + the final room (Sump 5, Annex and Foundry 6): Sump 2 / 8 / 18 / 32%, Annex and Foundry 1 / 6 / 13 / 22 / 35% on floors 1 to 5. The final room's 50% never applies (boss finds use `deeper: 0`, `combat.json:502`). Floor average: **15.0%** (Sump), **15.3%** (Annex, Foundry). Re-derived figures follow the table. *Shipped 2026-12-02 (2612021749-deeper-finds-squared-curve-patch.md) in whole percents rounded down: Annex and Foundry 1 / 5 / 12 / 22 / 34%, floor average 14.8% for the Annex (Sump unchanged at 15.0%); measured deeper finds a night on the named-player rows: Sump 0.83, Annex 0.64. The Annex re-derivation below runs under 1 credit a night high from that; re-take it in ef-sim before a plan;*
- the jackpot at its 75% mean;
- "other credits" (tips, drops) from the careful ef-sim rows (4, 6, 8) less clear rate × jackpot mean.

| Area | Items | Jackpot | Other | **Total** | Step |
|---|---:|---:|---:|---:|---:|
| Sump | 297 | 150 | ~20 | **467** | — |
| Annex | 575 | 450 | ~75 | **1100** | ×2.35 |
| Foundry | 494 | 750 | ~75 | **1319** | ×1.20 |

**Re-derived on the ruled curve** (analytic, same model; pending sim confirmation): Sump items 297 → 274, night **444**; Annex items 575 → 508, night **1033**; Foundry unchanged at **1319** (tier 2 has nothing above it). Steps ×2.32 / ×1.28. Credits (`val.haul`, `100 × (depth − 1) / (depth + 1)`) stay as shipped, so "Other" stands.

Careful credits a run (ef-sim, 2000 runs, `--tally`) are Sump 154, Annex 258 and Foundry 338. `docs/balance.md` prices the drug kit at 760 credits, "about two Foundry nights".

### Gap

1. **No tier above 2 exists**, in the game or in NE. Any area above the Foundry must sit at `loot_tier: 2` and pay like the Foundry.
2. **The curve bends.** The night total steps ×2.35 and then ×1.20 (×2.32 / ×1.28 on the ruled curve), and the find value steps ×1.84 and then ×1.29. The Annex is the outlier: its jackpot is 3× the Sump's, and its deeper finds outvalue the Foundry's.
3. **The Foundry's finds are padded.** 35% of its finds are scrap, ingots and junk (worth 5 to 50), so the Foundry finds less per find than the area below it.
4. **Nothing in any table is "premium".** The most valuable item a search can drop is a 280 SMG (1 in 290 of `ne_arms`). The game's high-value goods (luxuries at 100–500, salvage at 100–350) and its fitted guns never drop.
5. **Higher tiers cut lower generic stock off** (the table above), against the user's principle. A tier-2 find can never be a plain tool, material or bandage. Nesting whole tiers would fix that but break the second rule: the Sump's water and food would ride into the Annex. So the generic part and the themed part must be split.

### Why Now

- The user has asked for it four times:
  - "we don't have good loot table for areas above the Foundry";
  - "a new tier that feels better than tier 2 … for future areas. … existing rewards can be nerfed a bit, with the curve smoothed. … modded guns can be dropped as premium rewards";
  - "Higher level loots should not straight exclude plain guns or lower tier items";
  - "Are we mixing loots from different areas? I want to keep each area's characteristics".
- A future area (NE's own "The Breakers" or a neighbour's add-on) needs a table to point at before it is written. `docs/extending.md` currently tells authors to use `loot_tier: 2`.
- EF's `pool` filters and the count, size and caliber filters landed on 2026-11-26.

---

## Proposed Change

### Overview

| Part | What | Moves existing rows? |
|---|---|---|
| **L. Ladder** | Each tier split into a generic core (`ne_coreN`, nesting the core below) and area-gated themed slices; weight edits; Annex and Foundry jackpots | Yes: loot dice reshuffle; credit tallies; tier-0 and tier-1 in-night shares as today; supplies new in tier 2 |
| **T. Tier 3** | `ne_tier3` and its slices; a `top_tier` area var; the boss's fitted gun | No: no existing area reaches it (digest-identical) |
| **F. Fitted guns** | NE tables `ne_fitted_guns`, `ne_fitted_guns_boss` and `ne_fit_*`; EF `with.fit` | No (tier 3 only) |

### L. The smoothed ladder

**The rule: a generic core, nested, under area slices.** Each tier N becomes two tables:
- **`ne_coreN`, the generic core.** It holds what every area may draw: the game's tables, `ne_supplies`, `ne_arms`, modules, the base share of cards, medical and plain guns. It also holds one `{ "loot": "ne_core<N-1>" }` entry, so lower generic stock arrives at a smaller share. The chain runs down core to core, and never through a tier table.
- **`ne_tierN`, what `find_loot` rolls.** It is `{ "loot": "ne_coreN" }` plus the themed slices, each gated by `when: run.area_no == …`, as the Foundry slice is today.

Another area's themed slice can never ride up: the cores hold no slice, and the slices sit only in the tier tables.

**The same area's deeper finds keep their own slice.** A deeper find rolls the next tier's table in the area the player is in, so that tier's gates read the current `run.area_no`:
- the Sump's deeper finds roll `ne_tier1` in area 1, so the `== 1` Sump water fires and the Annex's `!= 1` extra cards do not (as today);
- the Annex's deeper finds roll `ne_tier2` in area 2, so the `== 3` Foundry slice stays out (as today);
- a tier-3 area's finds get its own `== N` slice.

**Edits:**

| Table | Before | After |
|---|---|---|
| `ne_core0` (new, 90) | — | `junkTable` 10, `materialTable` 24, `householdTable` 10, `toolTable` 6, `medicalTable` 10, `ne_supplies` 30 (today's generic part of `ne_tier0`, with `toolTable` 10 → 6 and `materialTable` 20 → 24) |
| `ne_tier0` (140) | the same entries in one table | `loot ne_core0` 90; **Sump slice:** `ne_sump_water` 30, `ne_sump_food` 20, `when: run.area_no == 1` |
| `ne_core1` (new, 521) | — | `materialTable` 71, `toolTable` 45, `medicalTable` 60, `makeshiftWeaponTable` 60, `t1moduleTable` 60, `accessCardTable` 12, `ne_supplies` 76, `ne_arms` 37, **`loot ne_core0` 100** |
| `ne_tier1` (Annex 440 → 533, Sump 460 → 557) | material, tool, medical, makeshift, t1 modules 60 each; cards 20 / Sump 10; Sump water 30; `ne_supplies` 90; `ne_arms` 30 | `loot ne_core1` 521; **Annex card slice:** `accessCardTable` 12, `when: run.area_no != 1` (the existing gate); **Sump slice:** ~~`ne_sump_water` 36~~ `ne_sump_water` 22, `ne_sump_food` 14 (food added, user ruling 2026-12-02; 3:2 as in tier 0, so the slice and table totals hold; default the Plan may retune), `when: run.area_no == 1` |
| `ne_core2` (new, 270) | — | `t2moduleTable` 19, `accessCardTable` 48, `medicalTable` 46, `ne_arms` 107, **`loot ne_core1` 50** |
| `ne_tier2` (Annex 220 → 270, Foundry 340 → 417) | `t2moduleTable` 30, cards 40, `medicalTable` 60, `ne_arms` 90; Foundry slice `scrap_metal` 60, `metal_ingot` 30, `junkTable` 30 | `loot ne_core2` 270; **Foundry slice** (`== 3`, 147): `scrap_metal` 22, `metal_ingot` 50, `system_module_overclock` 45, `common_electronic` 20, `furnace_module_blast` 10 |
| `ne_arms` (290) | `printed_gun` 60, `heavy_handmade_pistol` 40, `glock_receiver` 20, `smg` 10 | 85, 25, 10, **`smg` 10 (kept)**. Every plain gun stays; only the mid-priced pistols thin out |
| Jackpots (`areas.json` vars) | Sump 200, Annex 600, Foundry 1000 | 200, ~~**400**~~ **450** (L1b, user ruling 2026-12-02), **950** |

These do not change:
- `ne_supplies`, `ne_sump_water` and `ne_sump_food` themselves, `heavy_pistol_ammo_p` (60 of 290 in `ne_arms`), `combat_knife`, the Gunsmith entries;
- tips, `drop_credits`, `haul`, `find_credits`;
- the boss's tier ask, the peddler, slots and door.

**Each area's characteristics, before and after** (share of that area's finds):

| Area, find | What makes it feel like that place | Before | After |
|---|---|---:|---:|
| Sump, home (tier 0) | Water, filters, cheap food (`ne_sump_water`, `ne_sump_food`) | 35.7% | 35.7% |
| Sump, deeper and boss (tier 1) | Water; after: water and food (user ruling 2026-12-02) | 6.5% | 6.5%: water 3.9, food 2.5 |
| Annex, home (tier 1) | Keycards for its card doors, twice the Sump's (2.2%) | 4.5% | 4.5% |
| Annex, deeper and boss (tier 2) | Keycards | 18.2% | 18.2% |
| Foundry (tier 2) | "Dead machinery" slice | 35.3%: scrap 17.6, ingots 8.8, junk 8.8 | 35.3%: scrap 5.3, ingots 12.0, overclock modules 10.8, electronics 4.8, furnace modules 2.4 |
| Any area | Another area's slice | 0 | 0 |

- Every slice keeps its share.
- The Foundry's slice is deliberately repriced, from junk prices to salvage prices, so it is no longer worth less than the Annex's deeper finds. Its junk falls from 8.8% to 0.3%, which now arrives only through the generic core.
- The earlier draft's leak (Sump water 3.9% and food 2.6% in Annex finds) is gone.

**Lower generic stock, after.** This is the nested core's share of a tier's finds; the last column follows it down to core 0.

| Table | Holds | Share of finds | Of which core 0 |
|---|---|---:|---:|
| `ne_tier1` (Sump, Annex) | `ne_core0` | 18.0%, 18.8% | — |
| `ne_tier2` (Annex) | `ne_core1` | 18.5% | 3.6% |
| `ne_tier2` (Foundry) | `ne_core1` | 12.0% | 2.3% |
| `ne_tier3` | `ne_core2` | 54.7% | 1.9% |

Tier 3's share is the largest because its own stock averages about 2.6× tier 2's worth. About half the finds have to be lower stock to keep a find near ×1.8.

**In-night shares** (effective, through nesting):

| Share | `ne_tier1` Sump / Annex | `ne_tier2` Annex / Foundry |
|---|---|---|
| `ne_supplies` (ammo, bandages) | 0.196 / 0.205 → 0.196 / 0.205 | 0 / 0 → **0.039 / 0.025 (new)** |
| `ne_arms` | 0.065 / 0.068 → 0.066 / 0.069 | 0.409 / 0.265 → 0.409 / 0.265 |
| `heavy_pistol_ammo_p` | 0.025 / 0.026 → 0.025 / 0.026 | 0.085 / 0.055 → 0.087 / 0.056 |
| Cards | 0.022 / 0.045 → 0.022 / 0.045 | 0.182 / 0.118 → 0.182 / 0.118 |
| Sump water | 0.065 / 0 → ~~0.065~~ 0.039 / 0 | 0 → 0 |
| Food (`#food`, used by events) | 0 → **0.025 (new, Sump only)** / 0 | 0 → 0 |

- **New in-night shares: supplies in tier 2, and Sump food in the Sump's deeper and boss finds (2.5%, user ruling 2026-12-02; the Annex gets none).** Supplies: about 1 in 26 of the Annex's deeper finds and 1 in 40 of the Foundry's finds become ammo or bandages. It is generic stock riding up, as the first rule asks.
- That should lower KO a little in both areas, and more in the Foundry, where every find is tier 2.
- It is measured as its own step (see Balance). The dial is the `loot ne_core1` weight in `ne_core2`: at 25 instead of 50 the new supplies halve, and `t2moduleTable` is retuned to hold the worth.
- The core also brings junk and household goods (vanilla, inert in ef-sim) into tier 1 at 2% each.

**Worth a find, before and after:**

| Table (where) | Before | After | Change |
|---|---:|---:|---:|
| `ne_tier0` (Sump) | 23.0 | 21.9 | −5% |
| `ne_tier1` (Sump deeper, boss) | 40.3 | 36.7 (re-run with the food split pending) | −9% |
| `ne_tier1` (Annex) | 42.4 | 38.6 | −9% |
| `ne_tier2` (Annex deeper, boss) | 74.7 | 66.0 | −12% |
| `ne_tier2` (Foundry) | 54.9 | 65.2 | +19% |
| `ne_tier3` (tier-3 area) | — | 120.8 (126.7 with Gunsmith) | new |
| `ne_arms` | 96.4 (108) | 84.7 (97.4) | −12% |

The steps between the areas' own finds:
- before: ×1.84, ×1.29;
- after: ×1.76 (Sump to Annex), ×1.69 (Annex to Foundry), ×1.85 (Foundry to a tier-3 area).

The Annex's deeper finds and the Foundry's finds are now within 1% of each other (66.0 and 65.2).

**Why these levers.**
- Vanilla tables are inert stand-ins in ef-sim, and the bots read no item worth. Shifting weight between vanilla tables therefore changes worth without changing any in-night supply.
- `ne_arms` keeps every gun. Its worth comes down by thinning the 160 and 200 pistols toward the 40 printed gun, while the SMG stays at 10.
- The Foundry slice stays "dead machinery", but at salvage prices rather than junk prices.

**A cleared night, before and after** (same model; old curve, superseded 2026-12-02 and kept for the record; the re-derived table follows):

| Area | Before | L1 (Annex 400) | L1b (Annex 450) | Step before | Steps L1 | Steps L1b |
|---|---:|---:|---:|---:|---:|---:|
| Sump | 467 | 445 (−5%) | 445 (−5%) | — | — | — |
| Annex | 1100 | 887 (−20%) | 924 (−16%) | ×2.35 | ×2.00 | ×2.08 |
| Foundry | 1319 | 1375 (+4%) | 1375 (+4%) | ×1.20 | ×1.55 | ×1.49 |
| Tier-3 area (model, below) | — | ~2450 | ~2450 | | ×1.78 | ×1.78 |

**Re-derived on the ruled curve** (`0.5 × (depth ÷ rooms)²`, floor averages 15.0% / 15.3%; analytic, pending sim confirmation):

| Area | Before | L1 (Annex 400) | **L1b (Annex 450, chosen)** | Step before | Steps L1 | Steps L1b |
|---|---:|---:|---:|---:|---:|---:|
| Sump | 444 | 425 (−4%) | 425 (−4%) | — | — | — |
| Annex | 1033 | 830 (−20%) | 867 (−16%) | ×2.32 | ×1.95 | ×2.04 |
| Foundry | 1319 | 1375 (+4%) | 1375 (+4%) | ×1.28 | ×1.66 | ×1.59 |
| Tier-3 area | — | ~2450 | ~2450 | | ×1.78 | ×1.78 |

- Items: Sump 6 × (21.9 + 0.150 × 14.8) + 3 × 36.7 = 255; Annex 6 × (38.6 + 0.153 × 27.4) + 3 × 66.0 = 455. The Foundry and a tier-3 area have nothing above their tier, so the curve leaves them as they were.
- Sump tier-1 worth awaits the food re-run: ±1 a find moves the Sump night by about 4.
- The curve cuts the Sump and the Annex nights (−20 and −57 against the old L1b), so the percentages hold; the first step eases (×2.08 → ×2.04, L1b) and the second rises (×1.49 → ×1.59).

- Overall this is a nerf: the Annex, where mid-game nights are spent, loses a sixth to a fifth. The Sump loses 5% (4% on the ruled curve), and the Foundry gains 4% because its padding is gone.
- **L1b (Annex jackpot 450)** is the softer Annex nerf. It keeps careful Annex credits at 213 a run, against 198, at the cost of a ×2.08 first step and a ×1.49 second (×2.04 / ×1.59 on the ruled curve). Both are listed for the user. The coordinator recommended L1b to the user. **The user chose L1b (2026-12-02).**
- **The first step stays near ×2.0.** The Sump jackpot is a quarter of a cleared Sump night. Reaching ×1.84 needs the Sump jackpot at 250 (variant L2: Sump 482; on the ruled curve Sump 462, first step ×1.88 against L1b's 867). That is a buff, it moves the Sump side passage's bribe rule (see Balance), and it brings careful Sump credits (188 a run) level with the Annex's.
- **Variant L3 (items only, no jackpot change)** leaves the first step at about ×2.3 and the second at about ×1.35 (ruled curve: ×2.31, ×1.44). The bend is mostly the jackpots, so item edits alone cannot smooth it.

**What players feel.**

| | Sump | Annex L1 / L1b | Foundry |
|---|---:|---:|---:|
| Careful credits a run, before → after | 154 → 154 | 258 → 198 / 213 | 338 → 325 |
| Careful runs to the 760 drug kit (credits only) | 4.9 → 4.9 | 2.9 → 3.8 / 3.6 | 2.2 → 2.3 |
| Items on a cleared night, before → after | ~~297 → 275~~ 274 → 255 (ruled curve) | ~~575 → 512~~ 508 → 455 | 494 → 588 |

- `docs/balance.md`'s "about two Foundry nights" becomes "two to three".
- In credits, the Annex leads the Sump by +29% (L1) or +38% (L1b) on a careful run. Its edge is in items (×1.86; ×1.78 on the ruled curve) and in clearing. This is the main cost of the Annex nerf, and it goes to the user (open question).

**Where the side content sits on the new curve.**
- **Commissary job.** About 107 credits of food careful, or about 197 for a full job with the guards' drops, at under 1% KO. It is paid in reputation. That is below a cleared Sump night (445; 425 on the ruled curve), about a careful Sump run's credits, and untouched by L (its shelf branches before any tier).
- **Butcher Hunt.** About 300 credits a win plus about 620 of goods (its `docs/balance.md`), so about 920. That was 0.84× an Annex night. After L it is 1.04× (L1) or 1.00× (L1b), between the Annex (887 or 924) and the Foundry (1375). On the ruled curve: 0.89× before, 1.11× (L1) or 1.06× (L1b) after (Annex 830 or 867), so it sits above the chosen Annex night. Nothing in it reads a tier, so nothing changes in its pack. Whether to trim it to stay under the Annex is a question for Butcher Hunt, not for this proposal.

### T. Tier 3, for areas above the Foundry

**Reaching it.** There is one new area var, `top_tier`, the highest table that area's finds can reach (default 2):
- `find_loot`: `from: ["ne_tier0", "ne_tier1", "ne_tier2", "ne_tier3"]`, `index: min(max(2, val.top_tier), arg.tier + bump)`. The bump term is kept exactly as written, so its `dice(1, 100)` is drawn as before (it now reads `val.deeper`, not `val.haul`: 2611300216-deeper-finds-curve-patch.md; the cap change is independent of the curve, including the 2026-12-02 ruling's `0.5 × (depth ÷ rooms)²`);
- the Sump, the Annex and the Foundry have no `top_tier`, so they cap at 2 exactly as today and are digest-identical;
- a future area sets `loot_tier: 3, top_tier: 3, area_no: 5+`. Every find is tier 3, and its deeper bump has nothing above it.

**Its boss.** "One tier up" cannot rise above 3, so a tier-3 boss pays one well-fitted gun in place of one of its finds (`combat.json:496`):
- the count becomes `(run.branched ? 4 : 3) - (run.loot_tier >= 3 ? 1 : 0)`;
- then `if run.loot_tier >= 3: give_loot ne_fitted_guns_boss`. A false `if` draws no dice, so the other areas are identical.

**The peddler, the slots and the door** are unchanged. EF clamps the cart's index to its three-table list, so a tier-3 area's cart sells tier 2. Deep stock is found, never bought.

**Contents.** Tier 3 uses the same split as the other tiers.
- **`ne_core3`, shared by every tier-3 area:**
  - the deep goods and kit (kept from the first draft);
  - the fitted guns;
  - plain Glock, SMG and shotgun entries at 3 each (the loose shotgun moves out of the kit slice to here);
  - `loot ne_core2`, tier 2's generic core with tiers 1 and 0 inside it. No Sump water and no Foundry salvage.
- **The area's themed slice, a template its author fills:**
  - `ne_deep_<area>` at weight 25, `when: run.area_no == N`.
  - `ne_deep_salvage` below is a worked example for a machine-themed area (the "Breakers" fit).
  - A slice worth about 120 a find keeps a tier-3 find at about 121. Without a slice the core alone is also about 121, so an area can ship before its slice is written.

```json
"ne_deep_goods":   [ skincare_cream 5, pheromone_perfume 10, neuroactive_perfume 15, bottled_water_premium 10,
                     box_tampon 25, blue_blood_bag 5, nudka 20, water_filter_adv 5, portable_water_purifier 5 ]  // 188
"ne_deep_kit":     [ revolver 15, stun_gun 10, stun_baton 10, combat_machete 15, silencer2 10, laser2 10,
                     match_barrel 10, mag_10mm_smg_box 10, armor_lining 10, large_purple_injector 5, black_injector 3,
                     gsx_crate_parts 10*, gsx_crate_weapon 10*, gsx_crate_collector 2* ]                      // 153 (182 with *)
"ne_core3":        [ loot ne_deep_goods 25, loot ne_deep_kit 20, loot ne_fitted_guns 8,
                     item glock_receiver 3, item smg 3, item shotgun 3, loot ne_core2 105 ]       // 120.9 (167)
"ne_tier3":        [ loot ne_core3 167,
                     loot ne_deep_<area> 25 (when run.area_no == N) ]                               // 120.8 (126.7 with *)
"ne_deep_salvage": [ metal_ingot 30, common_electronic 20, advanced_flux_agent 10, rare_electronic 8,    // example slice
                     system_module_overclock 10, furnace_module_blast 5, system_capped_neural_core 2 ]         // 120
* when: mod(gunsmith_expansion)
```

What each part contributes (192 weight with the example slice; `ne_core2` there is worth 66.0):

| Part | Share of finds | Worth | Share of the find's worth |
|---|---:|---:|---:|
| Goods (core) | 13.0% | 188 | 20% |
| Kit (core) | 10.4% | 153 | 13% |
| Fitted guns (core) | 4.2% (1 in 24) | 392 | 14% |
| Plain guns, direct (core) | 4.7% | 263 | 10% |
| Lower generic stock (`ne_core2`, and through it cores 1 and 0) | 54.7% | 66.0 | 30% |
| **The area's own slice** (example: salvage) | 13.0% | 120 | 13% |

Plain guns in all, including those through the nested `ne_arms`: an SMG is 2.3% of tier-3 finds, a Glock 2.3%, a shotgun 1.6%, and the printed and handmade pistols about 11% between them.

A second tier-3 area adds its own `== N` slice beside the first, and trades add theirs with `when: val.trade_X`. A `when`-false entry sits out of the roll, so one area's slice changes no other area's odds and never reaches another area's finds.

**A tier-3 cleared night (model, starting values for that area's own plan):**
- 6 room finds × 120.8 = 725;
- 2 boss finds × 120.8 + 1 well-fitted gun (559) = 801;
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

**L variants** (all use the nested tiers; **L1b chosen**, user ruling 2026-12-02). Nights and steps re-derived on the ruled deeper curve (analytic, pending sim); the 2026-11-29 figures are struck through:

| Variant | Jackpots (Sump / Annex / Foundry) | Cleared nights | Steps | Careful runs to 760 |
|---|---|---|---|---|
| L1 (default) | 200 / 400 / 950 | ~~445 / 887 / 1375~~ 425 / 830 / 1375 | ~~×2.00, ×1.55~~ ×1.95, ×1.66 | 4.9 / 3.8 / 2.3 |
| **L1b** (the coordinator's recommendation; **chosen by the user 2026-12-02**) | 200 / 450 / 950 | ~~445 / 924 / 1375~~ 425 / 867 / 1375 | ~~×2.08, ×1.49~~ ×2.04, ×1.59 | 4.9 / 3.6 / 2.3 |
| L2 | 250 / 400 / 950 | ~~482 / 887 / 1375~~ 462 / 830 / 1375 | ~~×1.84, ×1.55~~ ×1.79, ×1.66 | 4.0 / 3.8 / 2.3 |
| L3 | 200 / 600 / 1000 (unchanged) | ~~445 / 1037 / 1413~~ 425 / 980 / 1413 | ~~×2.33, ×1.36~~ ×2.31, ×1.44 | 4.9 / 2.9 / 2.2 |

- L1 and L1b differ only in the Annex jackpot.
- L1b is the gentler nerf: the Annex loses 16% instead of 20%, and keeps +38% careful credits over the Sump instead of +29%. Its second step dips just under ×1.5 (×1.59 on the ruled curve).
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
- **Rejected:** "Higher level loots should not straight exclude plain guns or lower tier items". Tier 3 is mixed, with the generic cores below nested in it.

#### Option E (optional, probably out): Foundry depth and boss reach tier 3
- **Description:** the first draft's path: the Foundry's deeper finds (25% a floor when written; then `val.deeper`, ~~25% to 40% over floors 2 to 5~~; by the 2026-12-02 ruling `0.5 × (depth ÷ rooms)²`, 1 / 6 / 13 / 22 / 35% over floors 1 to 5) and its boss roll tier 3.
- **Why it is probably out:**
  - a future area needs a reason to exist, and tier 3 in the Foundry takes that reason away;
  - it also brings tier 3 into the 20-pair matched gate (+3.72 against +3.0), since the Foundry's rows reshuffle and its KO would need re-measuring.
- If the user wants a Foundry gradient later, it fits behind `top_tier: 3` on the Foundry alone.

### Recommended Approach

~~**L1 (or L1b) + B.**~~ **L1b + B** (L1b chosen by the user 2026-12-02; B vs C still open).
- L nests each generic core in the one above and keeps every area's themed slices in that area, as the user's two rules ask. It nerfs a little overall (Annex −20% or −16%, Sump −5%, Foundry +4%) and smooths both curves:
  - per find, ×1.84 / ×1.29 becomes ×1.76 / ×1.69 / ×1.85;
  - per cleared night, ×2.35 / ×1.20 becomes ×2.00 / ×1.55 (L1) or ×2.08 / ×1.49 (L1b); on the ruled deeper curve ×2.32 / ×1.28 becomes ×2.04 / ×1.59 (L1b).
- ~~The choice between L1 and L1b is the user's.~~ The user chose L1b (2026-12-02). L1 smooths more; L1b nerfs the Annex less.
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
- **The area's own slice** (13%; the salvage example suits machine builders: furnace, modules, the salvage and refurbishing loops). This is what makes a tier-3 find feel like that place.
- **Plain guns** (4.7% direct, plus those in the nested `ne_arms`): fighters and gunsmiths, as in every tier.
- **Fitted guns** (1 in 24, plus the boss's): sold whole at the summed price by any start, stripped by a gunsmith, or handed in for a client's gun order, where the current stats and the premium of up to 50% of market price count. They are contraband (gun factories `InitContrabandItem`), so a non-fence start carries the usual search risk home.
- **Lower generic stock** (55%): tier 2's generic core, with cores 1 and 0 inside it. A deep find can still be plain, down to a bandage or a tool. It is never another area's water, food or salvage.

### Other mods
- **Gunsmith Expansion.**
  - Its crates stay in `ne_deep_kit` and `ne_arms` behind `mod(gunsmith_expansion)`. The collector crate is 2 in 130 of the kit slice, about 1 in 620 tier-3 finds, beside the Foundry bosses' existing drops. Each collector opened without a Malorian raises its pity counter.
  - Fitted guns use vanilla ids only, so its own guns, attachments and caliber kits never join the premium: the cap holds with it installed.
  - Its benches and pickers see fitted mods as ordinary slot children, because `FitGunMod` uses the game's own slots.
  - `expect.loot` splits into `never_prefix: "gsx_"` without it and `must_roll` with it, as today.
- **Butcher Hunt.** Unaffected in its pack. On the new curve it pays ~~about 1.04× (L1) or 1.00× (L1b) an Annex night, up from 0.84×~~ about 1.06× the chosen L1b Annex night (1.11× L1), up from 0.89× (ruled deeper curve, analytic).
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
   - The jackpot is paid before `branch_out`, so the side passage's bribes see it. At the minimum roll (50%), Annex 400 pays 200 (450, chosen: 225) and Foundry 950 pays 475; with the 60 starting credits a bot can always bribe after any Annex or Foundry boss, before and after the change.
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
4. **The core split and nesting: a mechanism change.**
   - This step adds the `ne_core0`, `ne_core1` and `ne_core2` tables, the `loot ne_core0` entry in `ne_core1` and the `loot ne_core1` entry in `ne_core2`, the tier tables rebuilt as core plus gated slices, the retuned weights and totals, and the Foundry slice at 147.
   - The tier-0 and tier-1 in-night shares stay as they are (arms moves 0.065 / 0.068 → 0.066 / 0.069). Sump water and food stay in the Sump.
   - The one new share is **supplies in tier 2: Annex 3.9%, Foundry 2.5%.** Plus, since the 2026-12-02 ruling, Sump food in the Sump's tier-1 finds (2.5%), measured in this step.
   - Expected: KO falls a little in the Annex and a little more in the Foundry. The Foundry gets supplies on every find, the Annex only on deeper and boss finds, so the matched gap can shrink.
   - **The gate:** `tools/matched.py` stands at +3.72 against +3.0. Rerun at 4000 runs after step 3 and after step 4, so the nesting's own effect is visible. If step 4 lands under 3.0:
     - first halve the nested share in `ne_core2` (50 → 25) and retune `t2moduleTable` to hold the worth;
     - then go back to the user.
     - Never weaken fights for loot, and never drop the lower stock again.

**Measurement.**
- `run.deep_found` (`find_loot` adds `run.given` when the resolved index is 3, like `run.bays_found`) goes in `sim.json` `tally`. It is 0 on every row today.
- The future area's rows will read about 8 a cleared night.

**Loot `expect` cases** (`sim.json` `expect.loot`):
1. `["ne_tier3"]`, 2000 rolls: `must_roll` every explicit non-Gunsmith id and the fitted ids (needs the ef-sim log), with `never_prefix: "gsx_"`;
2. the same with `"mods": ["gunsmith_expansion"]`: `must_roll` the three crates;
3. `ne_foundry`, `["ne_tier2"]`: `must_roll` `system_module_overclock`, `common_electronic`, `furnace_module_blast`, and `bandage_item` (generic stock through the cores), proving the nesting reaches down;
4. **Each area keeps its own slices.** Use `never_roll` if ef-sim has it, otherwise the digest and tally checks:
   - `ne_annex`, `["ne_tier1", "ne_tier2"]`: no Sump water or food ids (`small_bottled_water`, `water_tablet`, `cup_noodle`, `cat_bar`, …) and no Foundry slice ids;
   - `ne_foundry`, `["ne_tier2"]`: no Sump water or food ids;
   - `ne_sump`, `["ne_tier1"]`: `must_roll` `small_bottled_water` and `cup_noodle` (the Sump's own deeper slice; food added 2026-12-02).

**Docs.**
- `docs/balance.md`:
  - re-measure every row;
  - a "Loot ladder" subsection with the worth table and the night model;
  - "two Foundry nights" for the kit becomes "two to three".
- `docs/rules.md` § What searches find: the new weights, tier 3 and `top_tier`, the tier-3 boss's gun. § The peddler: it never stocks tier 3.
- `docs/extending.md`:
  - table rows for `ne_core0`–`ne_core3`, `ne_tier3`, its slice template and `top_tier`;
  - § Adding to loot: the core-and-slice rule. Generic items go in `ne_coreN` and reach every area and the tiers above. An area's own items go in `ne_tierN` behind `when: run.area_no == N` and stay in that area;
  - the "A new destination" example with `area_no: 5`, `loot_tier: 3` and `top_tier: 3`.
- README: a Differences bullet.

**Ordering.** 2611291759-margin-tiers-plan.md changes the search's double-find band (`run.tier == 2`). Measure L after it lands, or rebase the numbers. The ruled deeper-finds curve (order of work item 2) also lands first: it moves every Sump and Annex row, so re-take the gate base and the Foundry-over-Annex margin after it, and confirm this proposal's analytic night figures in ef-sim then.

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
  - `ne_tier0`, `ne_tier1` and `ne_tier2` rebuilt as core plus gated slices; weights in the Foundry slice and `ne_arms`;
  - new tables `ne_core0`, `ne_core1`, `ne_core2`, `ne_core3`, `ne_deep_goods`, `ne_deep_kit`, `ne_deep_salvage`, `ne_fitted_guns`, `ne_fitted_guns_boss`, the `ne_fit_*` tables and `ne_tier3`.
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
| Annex players feel the −20% | Med | Med | It is the outlier being fixed; the loss is mostly the jackpot; L1b (Annex 450: night ~~924~~ 867 on the ruled curve, −16%) is the dial, and the user chose it |
| Careful Annex credits a run (198, or 213 in L1b) sit close to the Sump's (154) | Med | Med | The items gap stays ×1.86 (×1.78 on the ruled curve); open question |
| The matched gate dips under +3.0 by reshuffle | Low–Med | Med | Rerun at 4000; re-weight; never touch fights |
| The nesting's new supplies in tier 2 lower Foundry KO more than the Annex's and shrink the gap | Med | Med | Measured as its own step; halve the nested share first; the lower stock stays |
| A patch or add-on puts a themed item in a core table, and it leaks into other areas | Low | Med | `docs/extending.md` states the rule: area items go in an `ne_tierN` entry gated by `run.area_no`, generic items in `ne_coreN`; the `never_roll` cases catch NE's own |
| A misspelled id rolls nothing | Med | Low | Ids copied from the decompile's `Add("id", …)`; `must_roll`; the DevTools samples |
| A fitted mod doesn't fit its gun | Low | Low | Per-gun slot tables built from `AllowOnlyWeapon`; the game destroys a misfit and EF notes it; the samples check every table |
| Fitted guns inflate the economy | Low | Med | Additive price (no value created); vanilla mods only, each 100 or less; top roll ~840; 1 in 24 tier-3 finds plus one a boss; tier-3 areas only |
| A fitted gun is too large for the ground window | Low | Low | Read cells in game (`GUN_SIZE_TAG`); EF logs "could not give" |
| `FitGunMod`'s cocking sound plays at the drop | Med | Low | Accept it, or fit before the item is placed (the Plan checks the order in `GiveItem`) |

### Breaking Changes
- None for saves.
- Patches that replace `find_loot`'s `give_loot` must add `ne_tier3` and the `top_tier` index, or their areas stay capped at 2.
- Add-ons that `add` to `ne_tier0`, `ne_tier1`, `ne_tier2` or `ne_arms` keep working.
  - Their entries' shares fall a little where the totals rose (`ne_tier1` 440 → 533 Annex and 460 → 557 Sump, `ne_tier2` 220 → 270, the Foundry's 340 → 417).
  - An entry added to a tier table stays at that tier: it acts like an ungated slice, so it reaches every area at that tier but not the tiers above.
  - To ride up, an entry goes in `ne_coreN`.
- An add-on area at `loot_tier: 2` keeps today's behaviour. It reaches tier 3 only by setting `top_tier: 3`.

---

## Open Questions

- [x] **The Annex jackpot: L1 (400) or L1b (450).** **Answered 2026-12-02: L1b, 450** (user ruling, decisions interview 2026-12-02, 2611302101-decisions-to-review-memo.md). Ruled-curve figures: Annex night 867 (−16%), steps ×2.04 / ×1.59. Original question: L1: Annex night 887 (−20%), steps ×2.00 / ×1.55, 3.8 careful runs to 760. L1b, the coordinator's recommendation: 924 (−16%), ×2.08 / ×1.49, 3.6 runs. L2's Sump 250 remains an add-on for a ×1.84 first step; it is a small buff and moves the Sump side passage.
- [ ] **Credits against items.** A careful Annex run earns 198 (L1) or 213 (L1b) credits against the Sump's 154, and the Annex's lead is in items. Is that acceptable, or should the tip or the drops carry some of the Annex's edge? Either would move KO through the bribe rule.
- [x] **The nested shares.** **Answered 2026-12-02: accepted as proposed** ("mixed lower-tier stock as proposed"). Core 0 is 18–19% of a tier-1 find, core 1 is 18.5% (Annex) and 12% (Foundry) of a tier-2 find, and core 2 is 55% of a tier-3 find. Are those the "smaller share" the principle means? Tier 3's share is near half because its own stock is worth about 2.6× tier 2's.
- [x] **The Annex's character.** **Answered 2026-12-02: yes, as its own proposal later** (an Annex-only item theme); not in this proposal's plan. Its only themed entry today is the extra keycards (4.5% against the Sump's 2.2%). Should the Annex get a slice of its own (offices, security lockers) the way the Sump and the Foundry have? That would be a separate content proposal.
- [x] **Answered 2026-12-02: add food** → `ne_tier1` Sump slice = water 22 + food 14 (Part L; default split). **The Sump's deeper finds** draw Sump water (6.5%) but not Sump food, as today. Keep it so, or add food to the Sump's tier-1 slice?
- [ ] **Fitted guns: rolled (B) or fixed named sets (C)**, and the bands: 40% / good for finds, 80% / excellent for the boss?
- [ ] **Stolen mark.** Should deep goods or fitted guns carry `with.stolen`? That rewards the fence trade and hurts other starts' resale. The default is no.
- [ ] **The tier-3 boss.** Is one well-fitted gun in place of one find, with a jackpot of about 1100, the right starting point for the first tier-3 area?
- [ ] **EF `fit`.** The name, the `chance` form and the misfit rule. These are for EF's owner to confirm before the Plan.
- [ ] **The Foundry.** Confirm that Option E is out: no tier-3 reach for the Foundry's depth or boss.

---

## Next Steps

If accepted (order of work item 6, after the ruled deeper curve lands at item 2):

First: re-run the worth scripts with the Sump food split, and confirm the ruled-curve night figures in ef-sim (they are analytic here).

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

- **2026-12-02:** Recorded the user's loot decisions and re-derived the night model for the new deeper-finds curve — trigger: user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md), "Bigger loot" and "deeper finds".
  - Decided: Annex jackpot 450 (L1b); nested shares accepted; Annex-only item theme = own proposal later; Sump food in the Sump's deeper and boss finds (`ne_tier1` Sump slice water 36 → water 22 + food 14, slice share 6.5% kept; new in-night food 2.5%, Sump only; `expect.loot` case adds `cup_noodle`). Open Questions 1, 3, 4, 5 checked off; the rest stay open.
  - Deeper curve: bump `0.5 × (depth ÷ rooms)²` (rooms = floors + final room, `areas.json`: Sump 5, Annex and Foundry 6); floor averages 15.0% / 15.3%; credits stay `100(d−1)/(d+1)`. Re-derived analytically (pending sim): before 444 / 1033 / 1319, L1b 425 / 867 / 1375, steps ×2.04 / ×1.59; L1, L2, L3, items, Butcher ratio and the drug-kit text updated. Old figures struck through, not deleted. Per-find worth and the tier-3 model are unaffected (no tier above theirs). Summary, Current State, Gap, Part L, Part T, Options, Option E (old "25% to 40%"), Recommended Approach, Interplay, Balance (ordering, bribe floor, step 4), Risks, Open Questions, Next Steps touched.
- **2026-11-30:** Noted 2611300216-deeper-finds-curve-patch.md. The deeper-find bump now reads `val.deeper` (`50 × (depth − 1) / depth`: 25 / 33 / 37 / 40% on floors 2–5, under 50% at any depth) and credits read `val.haul` on a curve of their own (`100 × (depth − 1) / (depth + 1)`). Part T stays compatible: the `top_tier` index keeps the bump term and its draw as they are, and only the `min(2, …)` cap changes. The cleared-night model (Current State, Part L) assumed the old floor averages (37.5% / 50%); it is marked for re-deriving and not re-run here.
- **2026-11-29:** Revised on the user's correction. History now records the user's reason for the 2026-11-14 rejection (the game tops out at tier 2; tier 3 must feel better than tier 2) beside the proposer's reading. Scope moved to future areas only: the Foundry's depth and boss bump became Option E (probably out), and a `top_tier` area var gates tier 3. Added Part L, the smoothed and slightly nerfed ladder: weight edits to `ne_tier0`, `ne_tier1`, `ne_tier2` and `ne_arms`, Annex and Foundry jackpots, before and after numbers, credits a run and the kit's cost, the side content on the curve, and the bribe-rule and gate checks. Added Part F, fitted guns as the premium: the decompile's slot, value and `FitGunMod` findings; the bands; the cap; EF `with.fit` with its tests; the `ef_found_fitted` key. Options and the recommendation were rewritten (L1 + B). The open questions were rewritten, dropping "above the Foundry", the depth bump, in-night usables, the peddler and `ne_status_deep`, which the user has answered or which no longer apply. Kept: the goods, kit and salvage tables (the loose shotgun is now fitted), the trade hooks, and the exclusions.
- **2026-11-29:** Revised on the user's principle: "Higher level loots should not straight exclude plain guns or lower tier items".
  - Every tier now nests the one below (`loot ne_tier0` in `ne_tier1`, `loot ne_tier1` in `ne_tier2`, `loot ne_tier2` in `ne_tier3`). Current State records what tiers 1 and 2 cut off today (Gap 5).
  - Direct weights were retuned to hold the curve: 21.9 / 37.8 / 65.1–65.9 / 120.7 a find. The shares are reported: lower stock 18% / 18.5% (Foundry 12%) / 55%; in-night shares within half a point; new shares from nesting listed.
  - The nesting is added to the Balance Strategy as its own measured step 4.
  - The SMG stays in `ne_arms` (only the mid-priced pistols thin out). Tier 3 adds plain Glock, SMG and shotgun entries, and fitted guns are now 1 in 24 tier-3 finds.
  - The night, credit and kit numbers were re-run for L1 (Annex 400) and L1b (Annex 450, the coordinator's recommendation), now listed side by side.
  - Option D is marked rejected. The open questions on the SMG and on pure or mixed tier 3 are removed as answered. A question on the nested shares is added.
- **2026-11-29:** Revised on the user's question "Are we mixing loots from different areas? I want to keep each area's characteristics". The previous revision nested whole tiers, which carried the Sump's water (3.9%) and food (2.6%) into Annex finds.
  - Every tier is now a generic core (`ne_core0`–`ne_core3`, each nesting the core below) plus that area's themed slices in `ne_tierN`, gated by `run.area_no`.
  - Added the map of today's area gates, and a before-and-after table of each area's characteristics. Every slice keeps its share: Sump 35.7% and 6.5% deeper, Annex keycards 4.5%, Foundry 35.3% (repriced to salvage). No slice reaches another area.
  - Explained how the same area's deeper finds keep their own slice through the existing gates.
  - Tier 3 is now `ne_core3` (goods, kit, fitted guns, plain guns, `ne_core2`) plus an area slice template (`ne_deep_<area>`, with salvage as the example).
  - Re-ran the numbers: 21.9 / 38.6 / 65.2–66.0 / 120.8 a find; nights 445 / 887 (L1) or 924 (L1b) / 1375 / about 2450; careful runs to 760 unchanged at 4.9 / 3.8 or 3.6 / 2.3.
  - The new-in-night list shrinks to supplies in tier 2 (Annex 3.9%, Foundry 2.5%). Water and food no longer leak.
  - Added slice-keeping `expect.loot` cases, the core-and-slice rule for `docs/extending.md`, a leak risk, and two open questions (an Annex slice of its own; food in the Sump's deeper finds).
