# Loot Tier 3: Deep Stock Above the Foundry

> **Status:** Draft
> **Author:** Claude Opus 5.5 (proposer)
> **Parent:** User
> **Related Projex:** closed: 2611140112-loot-and-progression-proposal.md (tier 3 behind a clear: rejected 2026-11-14; this proposal answers its reasons) | 2611291852-trades-after-dark-imagine.md (T4 seams: trade-only finds; hooks left here, nothing duplicated) | 2611290350-melee-purpose-proposal.md (M4 clean kit, M8 blades as tools) | 2611270440-ne-content-expansion-a-imagine.md ("The Breakers" fourth area, payroll) | 2611270430-ne-content-expansion-b-imagine.md (place states that change drops) | 2611291759-margin-tiers-plan.md (changes the search's double-find band; measure after it) | EF: 2611261840-procedural-loot-pool-plan.md, 2611262142-loot-count-size-caliber-plan.md (the `pool` filters Option D would use)

---

## Summary

Every search and every boss room ends at `ne_tier2`. That is the Foundry's own table, so nothing the Foundry gives can rise above it. The depth bump, the boss's "one tier up", and the side passage's four boss finds all clamp to `min(2, …)`. A Foundry find is worth about **55** credits at the game's values. That is less than an Annex deeper find (about **75**), because the Foundry's table is padded with scrap. As a result a cleared Foundry night pays only about **1.2×** a cleared Annex night, while the Annex pays **2.3×** the Sump.

**Recommendation: Option B+C, "mixed deep stock with a themed slice".**
- Add `ne_tier3` (target worth **105 to 120 a find**; the draft below comes to 118, or 124 with Gunsmith Expansion).
- It is made of three named sub-tables: sellable goods, usable kit, and a Foundry-only salvage slice. The game's module, card and medical tables and `ne_arms` round it out.
- It is reached only inside a night: by Foundry depth (the existing 25% per floor), by the Foundry boss, and by side-passage bosses.
- There is no gate on clears, which was the reason the 2611140112 proposal was rejected.
- A new cap rule, "never more than one tier above the area", leaves the Sump, the Annex and the Commissary draw-for-draw identical.
- A cleared Foundry night goes from about **1320** to about **1700** credits-equivalent, about **1.5×** the Annex. EF needs nothing.

---

## Problem Statement

### Current State

All references are NE `ExpeditionFramework/*.json` as read on `master` on 2026-11-29.

**Area ladder** (`areas.json:315-423`):

| Area | `area_no` | `loot_tier` | Floors | Jackpot (mean 75%) | Unlocked by | Careful SMG KO / clear | Pushing SMG KO / clear |
|---|---:|---:|---:|---:|---|---|---|
| Sump | 1 | 0 | 4 | 200 (150) | — | 2.0 / 90.5 | 2.5 / 96.5 |
| Annex Nine | 2 | 1 | 5 | 600 (450) | `ne_sump` | 16.5 / 40.5 | 31.0 / 57.0 |
| Foundry | 3 | 2 | 5 | 1000 (750) | `ne_annex` | 21.0 / 35.0 | 40.0 / 46.0 |
| Commissary job | 4 | 0 (unused) | 5 | none | booked | <1 | <1 |
| *Above the Foundry* | — | — | — | — | — | **nothing exists** | |

- KO and clear figures come from `docs/balance.md`. The Commissary job rolls its own `ne_commissary_shelf` before any tier (`rules.json:150`).
- Nothing in NE sits above the Foundry. The only areas "above" it are:
  - the third-party template in `docs/extending.md` § A new destination (`my_docks`, `unlocked_by: ne_foundry`, `loot_tier: 2`, because 2 is the top);
  - "The Breakers", deferred in 2611270440-ne-content-expansion-a-imagine.md.
- `docs/extending.md` uses `area_no: 4` in that example, which the Commissary now uses. That is a docs fix whatever is decided here.

**Where a tier index is computed.** Every site clamps to 2:

| Site | Tier asked | Foundry gets | Note |
|---|---|---|---|
| `find_loot` (`rules.json:146-163`) | `arg.tier + (deeper && d100 <= val.haul ? 1 : 0)`, then `min(2, …)` | 2 | `val.haul = max(0, depth - 1) * 25` (`rules.json:51`): 25/50/75/100% on floors 2–5 |
| Boss jackpot (`combat.json:496`) | `run.loot_tier + 1`, 3 finds (4 after a side passage) | **2** (asks for 3) | Sump and Annex bosses do get one tier up |
| Door: card, blow, wire (`events.json:765, 781, 796`) | `loot_tier + 1` with the deeper bump | Annex only, so tier 2 (the bump is clamped) | The door is in the Annex pool only |
| Slots win (`events.json:89`) | `min(loot_tier + index, 2)` | Annex only | |
| Peddler cart (`events.json:28-29`) | `loot_tier` ×2, `min(2, loot_tier + 1)` ×1 | 2 and 2 | `docs/rules.md`: "the Foundry's own in the Foundry" |
| Credits (`find_credits`, `rules.json:164-171`) | `amount * (100 + haul) / 100` | Scales with depth | **The Foundry's only depth gradient** |

**What each tier's find is worth.** The base value is the game's own unit value, taken from the decompile's item factories. The vanilla tables were read from the game's `LootTable` assets, with their weights. Enemy drops are not tiered and are left out.

| Table (area) | Credits a find | Make-up |
|---|---:|---|
| `ne_tier0` (Sump) | 23 | Supplies, water, food, junk, material |
| `ne_tier1` (Sump deeper / boss) | 40 | Material, tool, medical, makeshift, t1 modules, supplies, arms |
| `ne_tier1` (Annex) | 42 | The same plus keycards |
| `ne_tier2` (Annex deeper / boss) | **75** | t2 modules 90, cards 75, medical 35, `ne_arms` 96 |
| `ne_tier2` (Foundry, every find) | **55** | The same, plus `scrap_metal` 10 (w60), `metal_ingot` 50 (w30) and `junkTable` 5 (w30) for the Foundry only |

The vanilla tables, by mean worth a find:
- `t2moduleTable` 90 (performance, eco, fineness);
- `allModuleTable` 80;
- `t1moduleTable` 70;
- `accessCardTable` 75;
- `toolTable` 59;
- `medicalTable` 35;
- `householdTable` 25;
- `makeshiftWeaponTable` 24;
- `materialTable` 21;
- `packedFoodTable` 20;
- `junkTable` 5.

The game has no table above `t2moduleTable`.

**A night's take.** ef-sim at 2000 runs per row, run this session with `--tally`:

| Row | Found items a run | Credits found a run |
|---|---:|---:|
| Sump SMG careful (4) | 9.80 | 154 |
| Annex SMG careful (6) | 8.80 | 258 |
| Foundry SMG careful (8) | 9.27 | 339 |
| Annex SMG pushing (16) | 9.50 | 330 |
| Foundry SMG pushing (18) | 9.73 | 409 |
| Foundry delver, side passage (60) | 12.30 | 346 |

### Gap

1. **No item gradient in the Foundry.**
   - Floor 5 at haul 100% rolls the same table as floor 1. Depth pays only in credits.
   - The HUD's "Haul +X%" (`ne_status_haul`) therefore means items in the Sump and the Annex, but only credits in the Foundry.
2. **The Foundry boss breaks the boss rule.** It asks for tier 3, is clamped to 2, and pays its 3 (or 4) finds at an ordinary Foundry room's worth.
3. **The Foundry pays less per find than the Annex's deep finds** (55 against 75). Its finds are worth more than the Annex's only on average, because the Annex mixes in tier 1.
4. **The ladder is flat at the top.** A cleared night is worth about 470 in the Sump, 1100 in the Annex and 1320 in the Foundry (model below): ×2.3, then ×1.2. Meanwhile the Foundry knocks out 3.72 pp more than the Annex over the matched pairs, and its side passage knocks out 73.8%.
5. **No table exists for an area above the Foundry.** Any new area (NE's own or an add-on) has to sit at `loot_tier: 2` and pay like the Foundry.

### Why Now

- The user has asked for it: "we don't have good loot table for areas above the Foundry".
- **Prior rejection (2611140112, 2026-11-14).** It proposed `ne_tier3` opened by `game.clears >= 1`. It was rejected because a permanent boost after a clear inflates the economy, and because a boss already rewards well. Its record kept one narrow gap: "the Foundry boss's `tier + 1` is capped at 2 for lack of a higher table".
- This proposal keeps both of the user's points:
  - **no carry-over and no gate on clears.** Every night earns its deep stock by going deep;
  - the boss's "one tier up" is fixed rather than given an extra reward.
- EF's `pool` (procedural loot) and the count, size and caliber filters landed on 2026-11-26. Options C and D can use them.
- The trade imagination (2611291852-trades-after-dark-imagine.md, T4) wants the Foundry to hold "the best piece per trade". A tier-3 structure with named slices gives it a place to plug in.

---

## Proposed Change

### Overview

There are three parts, and every option below shares them:

1. **`ne_tier3`**, a new table in `loot.json`.
2. **Cap rule** in `find_loot`:
   - the index is `min(3, run.loot_tier + 1, arg.tier + bump)`, with `ne_tier3` appended to the `from` list;
   - so a find is never more than one tier above its area;
   - the Sump and the Annex give exactly what they give today. Their door, slots and boss finds already resolve to at most `loot_tier + 1`, and the bump's `dice(1, 100)` is drawn exactly as before (the `arg.deeper && …` term is kept as written). So their digests should be identical, which the Plan proves with `ref_digest`;
   - only the Foundry, and any area at `loot_tier` 2 or more, reaches tier 3.
3. **Peddler lists** gain `ne_tier3`, so that an area at `loot_tier: 3` stocks its own table. The Foundry's "+1" slot stays at 2: deep stock is found, not bought (as in 2611140112). The index becomes `run.loot_tier >= 3 ? 3 : min(2, run.loot_tier + 1)`.

Where tier 3 is then reached:

| Source | Today in the Foundry | With tier 3 |
|---|---|---|
| Room search, cache, locker or cooler find at depth d | tier 2 | Tier 3 with probability `haul` (25/50/75/100% on floors 2–5), or the damped variant |
| Boss jackpot | 3 × tier 2 | 3 × tier 3 |
| Side-passage boss (73.8% KO pushing) | 4 × tier 2 + 75–150% jackpot | 4 × tier 3 + 75–150% jackpot |
| Peddler, slots, door | 2 / Annex / Annex | Unchanged |
| An area at `loot_tier: 3` | — | Every find is tier 3; deeper finds stay at 3 (no tier 4) |

### Game items NE doesn't drop yet

Values are the game's base unit value. Types are the game's `GameItemType`. Sizes are drawn from each icon's grid shape, which the decompile does not hold. The Plan reads cells from EF's debug "Expeditions: log item catalogue".

**Sellable goods.** Every start can sell these. Four of them are on the game's upper-level request list (`StoreRequestList.UL_REQUEST`: `black_injector`, `blue_blood_bag`, `stun_gun`, `box_tampon`, `bottled_water_premium`, `skincare_cream`).

| id | Value | Types | Who else wants it |
|---|---:|---|---|
| `skincare_cream` | 500 | LUXURY_ITEM | Upper-level request |
| `water_filter_adv` | 350 | HOUSEHOLD, FILTER, WATER_PURIFICATION, LUXURY | Water merchant, farmer |
| `bottled_water_premium` | 325 | LUXURY, WATER | Upper-level request; water merchant |
| `portable_water_purifier` | 325 | HOUSEHOLD, WATER_PURIFICATION, LUXURY | Water merchant |
| `blue_blood_bag` | 250 | MEDICAL, LUXURY | Upper-level request; chemist |
| `pheromone_perfume` | 200 | LUXURY_ITEM | Any shop |
| `neuroactive_perfume` | 150 | LUXURY_ITEM | Any shop |
| `box_tampon` | 100 | HOUSEHOLD, LUXURY | Upper-level request |
| `nudka` | 85 | ALCOHOL, SUBSTANCE | Any shop (also 1 in 20 of `packedFoodTable`) |

**Usable kit.** Some of it is gunsmith stock; most is not.

| id | Value | Types | Use in NE / the game |
|---|---:|---|---|
| `shotgun` | 310 | FIREARM, MIDLINE | A sim kit's gun; never dropped today |
| `stun_gun` | 250 | WEAPON, MIDLINE | NE `non_lethal`; upper-level request |
| `revolver` | 240 | FIREARM, MIDLINE | NE `revolver` tag |
| `combat_machete` | 185 | MELEE | EF melee d9 +1, the best blade (melee-purpose proposal) |
| `stun_baton` | 165 | MELEE, contraband 1 | NE `non_lethal` blade-side option |
| `large_purple_injector` / `black_injector` | 160 / 350 | MEDICAL (black: LUXURY) | NE drugs Immunivax / Synaprest (`consumables.json`); black is an upper-level request |
| `silencer2`, `laser2`, `match_barrel`, `mag_10mm_smg_box` | 90 / 100 / 75 / 85 | Gun mods | Gunsmith (vanilla attachments) |
| `armor_lining` | 60 | Armor | Any fighter |
| `gsx_crate_parts`, `gsx_crate_weapon`, `gsx_crate_collector` | 180 / 300 / 1200 | Gunsmith crates | Opened at home on Gunsmith's own odds; collector feeds the Malorian pity counter |

**Salvage** (themed for the Foundry). The Foundry jackpot's own line promises "precision parts for dead machinery".

| id | Value | Game late-game source |
|---|---:|---|
| `rare_electronic` | 350 | Ship salvage (wreck states 1–2), refugee ship shop 0–3 |
| `advanced_flux_agent` | 300 | Furnace upgrade material |
| `system_capped_neural_core` | 250 | 1 in 100 of `allModuleTable` |
| `furnace_module_blast` | 150 | Furnace module |
| `system_module_overclock` | 100 | `allModuleTable` |
| `metal_ingot`, `common_electronic` | 50 / 33 | Today Foundry tier 2 / `materialTable` |

**Excluded, with reasons:**
- **Hypertech items** (`hypertech_electronic` 2500, `energy_credit_hyp` 2500, `turbo_booster_hypertech` 15000, `hypertech_bay` 10000, `mind_reprogrammer` 5000) and `system_uncapped_neural_core` 1500. They are gated by the 2500-credit Hypertech Smuggler referral (`NetworkUpgrade HYPERTECH_SMUGGLER`), are sold one per visit, and one of them is worth more than a jackpot.
- **Ship bays.** They stay at 1 in 300 beside any find (`ne_bays`).
- **`luxury_supply_crate` and `self_refilling_neuroactive_perfume`.** These are story items (`importantStoryItemIds`).
- **`crypto_module_*`.** These are lock ids (`LOCK_ID_COMMAND`, …).
- **Contraband 3, documents and the `Unused` directory** (`armor_titan*`, `safe`, organs).
- **`DropDirectory`'s Military, Valuable and Engineering tables** (legacy code). They name ids that no longer exist (`mp9_receiver`, `red_injector`, `equipement_module_*`).
- **In-run usables** (`packet_red_cigarette`, smoke or flashbang, ammo, `xray_scanner`, `c4`). They are kept out of the explicit ids, so tier 3 cannot lower knockouts through the bots' rules (see Balance).

### Approach Options

#### Option A: Pure valuables
- **Description:**
  - `ne_tier3` = `ne_deep_goods` (the goods table above, plus `rare_electronic` and `advanced_flux_agent`), diluted with `ne_tier2` itself to hit the worth.
  - Optionally add a `pool` entry `{ "categories": ["+LUXURY_ITEM"], "min_value": 100, "exclude": [story items] }`, so other mods' luxuries join.
- **Pros:**
  - Neutral to knockouts by construction: nothing in it is used during a night.
  - Every start benefits equally at the counter, and it fills upper-level requests.
  - Easy to tune: the worth is a weighted mean of fixed prices.
- **Cons:**
  - Deep stock is just money. Nothing in it changes how the next night plays.
  - The Foundry stays the "gunsmith's area" in kind (arms, modules).
  - A `pool` makes the worth depend on installed mods (1/√value weighting).
- **Effort:** Low (1 table, the cap edit, peddler lists, a loot case, docs).

#### Option B: Mixed kit and valuables
- **Description:**
  - `ne_tier3` = goods + kit (guns never dropped today, non-lethal weapons, machete, vanilla gun mods, armor lining, the two premium drugs, Gunsmith crates behind `mod(gunsmith_expansion)`);
  - plus `t2moduleTable`, `accessCardTable`, `medicalTable` and `ne_arms` for continuity with tier 2.
- **Pros:**
  - Finds you can use: the best blade and two non-lethal weapons serve the non-gunsmith and melee paths. The premium drugs are what `consumables.json` already prices at about two Foundry nights for a full kit.
  - The Gunsmith collector crate gets a second, rarer source.
- **Cons:**
  - Guns and kit sold back are part of the economy (worth counted at the base value, as everywhere above).
  - Bigger items (a shotgun is 17 cells) compete for the 12×9 ground window on a 4-find boss room.
  - The kit share must avoid in-run usables, or the KO rows move.
- **Effort:** Low–Medium.

#### Option C: Area-themed tier-3 tables
- **Description:** a shared core (A or B) plus a slice per area:
  - an entry with `when: run.area_no == N`, which is the pattern `ne_tier2` already uses for the Foundry's scrap;
  - the Foundry's slice is salvage (precision parts, flux, electronics, furnace and system modules);
  - an area above the Foundry adds its own slice by patch;
  - trade seams (T4 of 2611291852-trades-after-dark-imagine.md) join as sibling entries with `when: val.trade_X`.
- **Pros:**
  - Each place feels different, and no fork of `ne_tier3` is needed.
  - It is the documented patch surface (`docs/extending.md` § Adding to loot).
  - A `when`-false entry sits out of the roll (EF `docs/items.md`), so a slice for one area or trade changes nobody else's odds.
- **Cons:**
  - The worth must be tuned per area, since each slice moves its area's mean.
  - The Foundry is the only area with a slice today, so the "themed" part is one entry until another area exists.
- **Effort:** Low as structure (named sub-tables); Medium per new area.

#### Option D: Pool-driven deep stock
- **Description:** `ne_tier3` built from EF `pool` filters only, for example `+LUXURY_ITEM min_value 100`, `+GUN_MOD min_value 60`, `+MODULE min_value 100 max_value 400`, `+FIREARM min_value 200 max_cells 17`.
- **Pros:** zero id upkeep. Other mods' items (Gunsmith's guns and attachments, brewing mods) join without a patch.
- **Cons:**
  - The worth is unknowable at authoring time: it depends on installed mods, and pricier items are rarer by 1/√value.
  - ef-sim drops a stand-in name, so the `expect` loot case can only name the pool.
  - Gunsmith's own guns would bypass its crate odds.
  - The hypertech and story exclusions must be listed by hand, or a mod's 5000-credit item turns up.
- **Effort:** Low to write, High to keep balanced.

### Recommended Approach

**B+C: a mixed core with a Foundry salvage slice, in named sub-tables, and the full depth bump.** Draft weights (Plan tunes them):

```json
"ne_deep_goods":   [ skincare_cream 5, pheromone_perfume 10, neuroactive_perfume 15, bottled_water_premium 10,
                     box_tampon 25, blue_blood_bag 5, nudka 20, water_filter_adv 5, portable_water_purifier 5 ]   // 188 a find
"ne_deep_kit":     [ shotgun 10, revolver 15, stun_gun 10, stun_baton 10, combat_machete 15, silencer2 10, laser2 10,
                     match_barrel 10, mag_10mm_smg_box 10, armor_lining 10, large_purple_injector 5, black_injector 3,
                     gsx_crate_parts 10*, gsx_crate_weapon 10*, gsx_crate_collector 2* ]                       // 166 (191 with *)
"ne_deep_salvage": [ metal_ingot 30, common_electronic 20, advanced_flux_agent 10, rare_electronic 8,
                     system_module_overclock 10, furnace_module_blast 5, system_capped_neural_core 2 ]          // 120
"ne_tier3":        [ loot ne_deep_goods 30, loot ne_deep_kit 25, loot ne_deep_salvage 30 (when run.area_no == 3),
                     table medicalTable 20, table t2moduleTable 20, table accessCardTable 10, loot ne_arms 30 ]  // 118 (124 with *)
* when: mod(gunsmith_expansion)
```

Why this one:
- It closes all five gaps.
- It keeps the user's rule from 2026-11-14 (no clear gate, no carry-over).
- Sump, Annex and Commissary rows are untouched draw for draw.
- Every start gets something at the counter, and the non-lethal, melee and trade paths get kit.
- The slices are where trades and later areas plug in.
- Option A is the fallback if the user wants deep stock to be money only. Option D is better added later as one diluted entry than used as the base.

---

## Numbers

### Worth per find (game base value)

| Table | Worth a find | Against Foundry tier 2 |
|---|---:|---:|
| Foundry `ne_tier2` | 55 | 1.00 |
| Annex deeper `ne_tier2` | 75 | 1.36 |
| `ne_tier3` (draft) | 118 / 124 with Gunsmith | 2.15 |
| Target band | 105–120 | ~2× |

The ×2 band matches the ladder's other steps:
- tier 1 against tier 0 is ×1.7 (40 against 23);
- Annex tier 2 against tier 1 is ×1.8 (75 against 42).

### A cleared night, credits plus items

Model assumptions:
- 6 tiered room finds and 3 boss finds a cleared night;
- room bump at the floor-average haul: 37.5% over 4 Sump floors, 50% over 5;
- jackpot at its 75% mean;
- other credits = credits found a run minus clear rate × jackpot mean, from rows 4, 6 and 8;
- enemy drops left out.

| Area / variant | Jackpot | Other credits | Room finds | Boss finds | **Total** | Against the area below |
|---|---:|---:|---:|---:|---:|---:|
| Sump | 150 | ~20 | 177 | 121 | **~470** | — |
| Annex | 450 | ~75 | 351 | 224 | **~1100** | ×2.3 |
| Foundry today | 750 | ~75 | 330 | 165 | **~1320** | ×1.2 |
| Foundry, tier 3, full bump (recommended) | 750 | ~75 | 519 | 354 | **~1700** | ×1.54 (+29%) |
| Foundry, tier 3, bump at half haul | 750 | ~75 | 425 | 354 | ~1600 | ×1.46 |
| Foundry, tier 3, boss only | 750 | ~75 | 330 | 354 | ~1510 | ×1.37 |

- A side passage pays 4 boss finds at tier 3 (about 470) with a 75–150% jackpot, the top of the ladder at 73.8% KO.
- The item share of a cleared Foundry night goes from about 495 to about 870.
- Credits found per run do not change at all: no `find_credits` is touched.

### Risk against reward

"Deeper is deadlier but pays more" stays true at each step:
- **Floor by floor.** The chance of tier 3 rises 25% a floor, alongside the credit haul. The floors that pay it are the ones where fights grow (room roll `d20 + alarm/2`) and the walk home is longest.
- **Boss.** Tier 3 comes on top of the 1000 jackpot only for winning the area's hardest fight.
- **Side passage.** Four tier-3 finds, sealed in at 73.8% KO.
- **Stakes, not just pay:**
  - a knockout wipes every find (`lose_found`), so a tier-3 bag is at stake;
  - six finds or more add 1 to the home DC;
  - the trappers' toll takes half to three quarters of the night's finds, so it becomes a harder choice.
- **No safe source.** The peddler, slots and door never sell or give tier 3, and there is no clear gate.

---

## Interplay

### Where it applies
- **Foundry.** Floors 2–5 by haul, the boss and the side-passage boss. These are also the "press-on" rooms: pushing deeper is the only way to raise the tier-3 chance.
- **From the Annex: never.** The cap is `loot_tier + 1`, so the Annex's door, slots and deeper finds stop at tier 2 as today.
- **An area above the Foundry** (`loot_tier: 3`, `area_no >= 5`) rolls `ne_tier3` on every find, plus its own `when: run.area_no == N` slice. No tier 4 is proposed (open question).

### What a player needs to use it
Shares are of a Foundry tier-3 find (total weight 165).

- **About 18% are goods** (30/165), but they carry about 29% of the worth. They need only a counter: any start, including the five that cannot set out without buying a weapon. They fill the game's upper-level requests, and the water goods suit the water merchant and the farmer.
- **About 15% are kit** (25/165).
  - Fighters: shotgun, revolver.
  - Non-lethal and melee play: stun gun, stun baton, machete.
  - Gunsmiths: vanilla attachments and crates.
  - Anyone who carries drugs: Immunivax, Synaprest.
- **About 18% are salvage** (30/165, Foundry only). Machine builders use it: furnace and modules, the electronics behind the game's salvage and refurbishing loops.
- **About 49% are tier 2's own stock** (medical, t2 modules, cards, `ne_arms`), so a deep find can still be an ordinary one. If the user wants deep stock to feel more different, this is the share to cut.

### Other mods
- **Gunsmith Expansion.**
  - Its crates join `ne_deep_kit` behind `mod(gunsmith_expansion)`, opened on Gunsmith's own odds (parts 180, weapon 300, collector 1200).
  - The collector crate is 2 in 140 of the kit slice, about 1 in 460 tier-3 finds (roughly one per 75 cleared Foundry nights at about 6 deep finds a night). That is a second source beside the Foundry bosses' drops (w10).
  - Each collector opened without a Malorian raises Gunsmith's `malorian_misses` pity counter, so more collectors mean an earlier Malorian (5% + misses).
  - The `expect` loot case splits into `never_prefix: "gsx_"` without the mod and `must_roll` with it, as today.
- **Butcher Hunt.** It is unaffected: it runs on `night_base`, rolls `bh_scraps` and its own drop, and pays through `find_credits` with `deeper: 0`. Nothing reads a tier.
- **Commissary job.** It is unaffected: `find_loot` branches on `run.commissary` before any tier (`rules.json:150`). Rows 71–73 and 80–81 keep their digests.
- **Trades imagination (2611291852-trades-after-dark-imagine.md).**
  - Tier 3 authors no seam. It leaves three hooks:
    - named sub-tables a trade can patch;
    - sibling entries in `ne_tier3` or `ne_tier2` with `when: val.trade_X`;
    - the goods slice, which a fence's `with.stolen` variant could read (open question).
  - T4's "best piece per trade is in the Foundry" becomes a `ne_deep_salvage` sibling rather than a new table.

---

## What EF Needs

Nothing. These features all exist:
- `give_loot` `from` with an `index`, clamped to the list;
- loot entries with `loot`, `table` and `item`;
- `when`, including `mod(…)` and `run.*` reads;
- `with`;
- the trade cart's `{ "loot": [tables], "index": … }`;
- ef-sim `expect.loot` with `must_roll` and `never_prefix`.

There is no reflection, and no C#. One optional EF improvement is not required: ef-sim cannot price items, so there is no found-value tally. The NE-side tally below covers the need.

---

## Balance Strategy

- **What moves.**
  - Only Foundry rows: 34 of 82, namely `2, 8, 9, 18, 19, 26, 36, 42–56, 60, 62–64, 68–70, 75–79`. Their tier-3 rolls draw from a different nested table, so their dice reshuffle and their digests change.
  - Sump, Annex and Commissary rows must stay **digest-identical**, which `matched.py` checks with `ref_digest`. That is the proof the cap rule is neutral below the Foundry.
- **KO.**
  - Loot does not enter KO directly. The bots' rules read `player.hp`, `val.shots_left`, `run.depth` and `run.credits` (bribe at 200 or more), never item worth, and tier 3 adds no credits. So greed decisions move only through reshuffled dice.
  - The explicit ids leave out every in-run usable (smokes, grenades, ammo, scanner, C4, bandages as ids). Vanilla tables are inert stand-ins in ef-sim. If the user wants grenades or ammo in deep stock, they would lower Foundry KO and must be measured.
- **The `tools/matched.py` gate.**
  - It stands at +3.72 pp against a +3.0 bar, a 0.72 pp margin.
  - Rough estimate: reshuffle noise on the 20-pair mean at 4000 runs is about ±0.35 pp (about 1.5 pp a row over 20 rows). The per-enemy distance change moved the gap by +0.16.
  - The Plan reruns at 4000 runs per row. If the gap lands under 3.0, the cause is noise rather than mechanism. The response is to re-weight tier 3 (which reshuffles again) or to go back to the user. Never weaken Foundry fights for loot.
- **New measurement.**
  - Add `run.deep_found`: `find_loot` adds `run.given` when the resolved index is 3, the same pattern as `run.bays_found`, read only by ef-sim's tally. Add it to `sim.json` `tally`.
  - Expected: about 6 a cleared Foundry night (3 of the 6 room finds plus the 3 boss finds) and 0 on every non-Foundry row. It needs no new sim rows.
- **Loot `expect` cases** (`sim.json` `expect.loot`):
  1. `ne_foundry`, `["ne_tier3"]`, 2000 rolls, `must_roll` every explicit non-Gunsmith id, `never_prefix: "gsx_"`;
  2. the same with `"mods": ["gunsmith_expansion"]`, `must_roll` the three crates;
  3. `ne_annex`, `["ne_tier3"]`: the salvage slice never rolls (`metal_ingot` etc. absent from `must_roll`). If ef-sim has a `never_roll`, use it. Otherwise this check falls to `deep_found = 0`.
- **`docs/balance.md`.**
  - Re-measure the Foundry rows, the matched table and the gap line.
  - Add a "Deep stock" subsection with the worth-per-find table and the cleared-night model above.
- **Docs.**
  - `docs/rules.md` § What searches find: tier 3, the one-tier cap, and the Foundry boss. § The peddler: the cart never stocks it.
  - `docs/extending.md`: add the table row for `ne_tier3` and the slices. In the "A new destination" example use `area_no` 5 and `loot_tier: 3`.
  - README: a Differences bullet.
- **Ordering.** 2611291759-margin-tiers-plan.md changes the search's double-find band (`run.tier == 2`). Measure tier 3 after it lands, or rebase the numbers.

---

## Text Keys

None are required. The finds log through EF's "Found: …", and `ne_status_haul` already shows the depth chance, which tier 3 makes true for items in the Foundry.

Optional, only if the user wants deep stock named on screen. A status part shown in the Foundry while `val.haul > 0`:

| Key | en | ja | zh |
|---|---|---|---|
| `ne_status_deep` | `Deep stock {0}%` | `深部の品 {0}%` | `深层货 {0}%` |

---

## Impact Analysis

### Affected Areas
- `ExpeditionFramework/loot.json`: 4 tables (`ne_deep_goods`, `ne_deep_kit`, `ne_deep_salvage`, `ne_tier3`).
- `ExpeditionFramework/rules.json` `find_loot`: the `from` list, the index expression, and the `run.deep_found` add.
- `ExpeditionFramework/events.json` `peddler_cart`: two `loot` lists, and the +1 slot index (Foundry unchanged).
- Untouched: `combat.json` (the boss already asks for `loot_tier + 1`); `events.json` door and slots.
- `sim.json`: the tally name and three loot cases.
- Docs: `docs/balance.md`, `docs/rules.md`, `docs/extending.md`, README.

### Dependencies
- EF: none new.
- Gunsmith Expansion: optional, gated by `when` as today.
- Downstream: trade seams (T4), any area above the Foundry, "The Breakers".

### Risks

| Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|
| A misspelled item id rolls nothing (lint can't check) | Med | Low | Ids are copied from the decompile's `Add("id", …)`; the `must_roll` case; an in-game check via `debug_kit` or the item catalogue |
| Economy inflation (the 2026-11-14 concern) | Med | Med | No gate and no carry-over: earned per night by depth and the boss. Worth target ~2× tier 2, not more; peddler excluded; damped-bump fallback (~1600) |
| Matched gate dips under +3.0 by reshuffle | Low–Med | Med | Rerun at 4000; re-weight; never touch fights for it |
| Large items lost to the full ground window on a 4-find boss room | Low | Low | Read cells from the item catalogue; keep guns at a low weight; the drop logs "could not give" |
| A neighbor's add-on area at `loot_tier: 2` now gets tier 3 on its boss | Med | Low | Intended (same rule as the Foundry); note it in `docs/extending.md` |
| Tier-3 drugs make full dose kits cheaper to assemble | Low | Low | Synaprest at w3 in the kit slice, about 1 in 260 to 310 tier-3 finds |

### Breaking Changes
- None for saves.
- Patches that replace `find_loot`'s `give_loot` index must add `ne_tier3`, or they keep the old cap.
- Add-ons that `add` to `ne_tier2` expecting it to be the Foundry's top table still work.

---

## Open Questions

- [ ] **"Above the Foundry".** Is this (a) the Foundry's deep and boss finds, (b) a planned new area beyond it, or both? The recommendation covers both. If (b) is planned, say so: it changes whether a tier 4 or a stronger area slice is needed.
- [ ] **Depth bump into tier 3.** The full haul (floor 5 always tier 3; ~1700 a cleared night), half the haul (~1600), or boss and side passage only (~1510)?
- [ ] **Contents.** Goods + kit + salvage (B+C), or money only (A)? Are full guns (`shotgun`, `revolver`) welcome as finds?
- [ ] **In-run usables.** Keep grenades, ammo, scanner and C4 out of tier 3 (KO-neutral), or include them and accept that the Foundry rows move?
- [ ] **Stolen mark.** Should `ne_deep_goods` carry `with: { "stolen": true }` (the strongroom's goods belong to the board)? That would hurt non-fence resale and reward the fence trade (T3/T4 overlap). The default is no.
- [ ] **Peddler.** Keep tier 3 out of the Foundry cart (default), or let the +1 slot carry it?
- [ ] **The optional `ne_status_deep` line,** or let the existing haul line speak for it?

---

## Next Steps

If accepted:
1. `/plan-projex.md` from this proposal:
   - final weights against the 105–120 band;
   - the cap expression;
   - the peddler index;
   - the `deep_found` tally;
   - the loot cases and the docs list.
2. Execute: read cells from the in-game item catalogue; run ef-sim at 4000; check `matched.py` with `ref_digest` (non-Foundry rows identical; the gate at +3.0 or more); re-measure `docs/balance.md`.
3. In game: roll each new id once through `debug_kit` or a pinned Foundry boss.

---

## Appendix

### Research / References
- **NE.**
  - `ExpeditionFramework/loot.json`: `ne_tier0` `:660`, `ne_tier1` `:699`, `ne_tier2` `:746`.
  - `rules.json`: `find_loot` `:146-163`, `haul` `:51`.
  - `combat.json:496` (boss).
  - `events.json:28-29` (cart), `:89` (slots), `:765/781/796` (door).
  - `areas.json:315-423`.
  - `docs/balance.md`, `docs/rules.md` § What searches find and § The peddler, `docs/extending.md` § Adding to loot and § A new destination, `sim.json` `expect.loot`.
- **EF.** `docs/items.md` § Loot tables, § Loot pools and § Item modifiers.
- **Game decompile** (`Assembly-CSharp`).
  - Item factories: the `*ItemDirectory` classes' `Add("id", …)` and `unitValue` / `SetValue`.
  - `StoreRequestList.UL_REQUEST`.
  - `StoreClientListSupplier.HYPERTECH_SMUGGLER_STOCK` and `NetworkUpgradeList.CreateHypertechSmugglerReferral` (2500).
  - `SalvageSystemHelper.SalvageWreck`, `GetMinerOffload`, `GetSalvageOffload`.
  - `importantStoryItemIds`; `TableMaster` table names (no table above t2).
- **Vanilla table contents and weights.** The game's `LootTable` assets in `sharedassets1.assets`. They are length-prefixed id strings with float weights, read with a byte scan this session. For example, `t2moduleTable` holds `system_module_performance`, `system_module_eco` and `system_module_fineness` at 1/3 each; `accessCardTable` is ser 30%, med, eng and sec 20% each, cmd 10%.
- **Gunsmith Expansion 2.1.1** (Workshop decompile). Crate values: parts 180, ammo 105, weapon 300, collector 1200; `MALORIAN_BASE` 5 plus misses.
- **ef-sim.** 2000 runs per row with `--tally` from the current EF build, run this session. No repo files were written.

### Alternatives Considered
- **Gate tier 3 behind a clear (`game.clears`).** Rejected by the user on 2026-11-14 as permanent inflation; not revived.
- **Raise every area's tier by one.** Rejected in 2611140112: it moves the approved early economy.
- **`allModuleTable` as tier 3.** It is worth 80: below `t2moduleTable`'s 90 and far below the 105–120 band. It is at most one entry.
- **A tier 4 for areas above the Foundry.** Not proposed until such an area exists. The cap makes `min(3, …)` its natural ceiling.
- **Credits instead of items for deep finds** (`find_credits` on floors 4–5). It feeds the bots' bribe rule (`run.credits >= 200`), so it would move KO. It also does nothing for the boss rule.
