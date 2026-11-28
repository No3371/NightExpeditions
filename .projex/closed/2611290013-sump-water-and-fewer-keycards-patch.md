# Patch: Sump water and food finds, fewer keycards

> **Status:** Complete
> **Author:** Claude Opus 5.5
> **Parent:** User
> **Directive:** "Reduce keycards loots a bit overall, with The Sump reduced the most. Add cheap food and ghostwater/basewater loots to The Sump. Add water filtration loots to The Sump."
> **Source Plan:** Direct
> **Result:** Partial Success (ghostwater not deliverable; see Notes)
> **Related Projex:** 2611150127-foundry-matched-rows-patch.md (precedent: `run.area_no` gate in tier tables)

---

## Summary

Keycard odds cut ~30% in every regular source (search finds, looter drop, enforcer kit) and ~67% in the Sump's deeper finds (plain Sump finds never had one). Two new tables `ne_sump_water` and `ne_sump_food` join `ne_tier0` (taking weight from junk/material/household so `ne_supplies` keeps 3/14) and, Sump-gated, `ne_tier1`. Integer weights forced ×3 scaling of `ne_tier1`, `ne_tier2`, `ne_drop_looter`, `ne_drop_enforcer_kit` so keycard entries can sit between old values. Boss drops (`ne_drop_riot`, `ne_drop_lockdown`, `ne_drop_foreman`, `ne_drop_crane`) untouched: one-off, ≤1 boss/night.

---

## Keycard Odds (per roll of the table)

| Source | Old | New |
|---|---|---|
| Sump plain find (`ne_tier0`) | 0 | 0 |
| Sump deeper find (`ne_tier1`, `run.area_no == 1`) | 1/15 (6.7%) | 1/46 (2.2%) |
| Annex find (`ne_tier1`) | 1/15 (6.7%) | 2/44 (4.5%) |
| Annex deeper find (`ne_tier2`) | 2/8 (25%) | 4/22 (18.2%) |
| Foundry find (`ne_tier2`) | 2/12 (16.7%) | 4/34 (11.8%) |
| `ne_drop_looter` | 1/7 (14.3%) | 2/20 (10%) |
| `ne_drop_enforcer_kit` `sec_keycard` | 2/14 (14.3%; GSX 2/16) | 4/40 (10%; GSX 4/46) |
| Boss drops (riot, lockdown, foreman, crane) | unchanged | unchanged |

Keycard source = game `accessCardTable` (contents serialized in Unity assets, not readable) + NE's direct `sec_keycard`.

---

## Changes

### Loot tables
**File:** `ExpeditionFramework/loot.json`
**Change Type:** Modified
**What Changed:**
- `ne_drop_looter`: weights ×3 (`ne_supplies` 6, `toolTable` 6, `t1moduleTable` 3, `packedFoodTable` 3), `accessCardTable` 2.
- `ne_drop_enforcer_kit`: weights ×3, `sec_keycard` 4 (GSX entries 3 each).
- New `ne_sump_water`: `water_ration_small` 4 | `water_ration` 2 | `water_tablet` 3 | `water_filter` 2 | `hydroreed_filter` 2 | `uv_filter` 1.
- New `ne_sump_food`: `cup_noodle` 3 | `cat_bar` 3 | `li_eat_snackbar` 2 | `processed_cheese` 2 | `packedFoodTable` 2 (game table folded in from `ne_tier0`).
- `ne_tier0` (total stays 14): `junkTable` 3→1, `materialTable` 3→2, `householdTable` 2→1, `packedFoodTable` 1→(moved into `ne_sump_food`), + `ne_sump_water` 3, + `ne_sump_food` 2. `ne_supplies` 3, `toolTable` 1, `medicalTable` 1 unchanged.
- `ne_tier1`: weights ×3; `accessCardTable` split into 2 (`run.area_no != 1`) and 1 (`run.area_no == 1`); + `ne_sump_water` 3 (`run.area_no == 1`). Sump `ne_supplies` share 9/46 (19.6%) vs Annex 9/44 (20.5%).
- `ne_tier2`: weights ×3 (Foundry-gated scrap 6, ingot 3, junk 3; `t2moduleTable` 3, `medicalTable` 6, `ne_arms` 9), `accessCardTable` 4.
- JSONC comments on the new tables, `ne_tier0` and `ne_tier1` give the rationale (empty bottles; supplies share; integer-weight scaling).

**Why:** directive. Sump keycards came only via deeper finds (haul bump, `find_loot` tier+1, peddler's tier+1 slot) → all route through `ne_tier1`, so the gate there is the Sump lever. Sump fights/bosses' drops carry no keycards.

### Item ids (all verified in decompiled game source, item directories)
- Water rations: `water_ration` (30 cr, pours 750 ml basewater via `WaterHelper.AddBaseWater`), `water_ration_small` (15 cr, 375 ml). Both already in NE's `water` item tag.
- Filtration: `water_tablet` (6 cr, chlorine), `water_filter` (25 cr, durability 400), `hydroreed_filter` (20 cr, durability 200), `uv_filter` (150 cr, reusable). Skipped as not cheap: `water_filter_adv` (350), `portable_water_purifier` (325). Skipped `water_tablet_container` (spawns empty, 1 cr).
- Food (all in NE's `food` item tag, so they work in feed/share events): `cup_noodle` 20, `cat_bar` 15, `li_eat_snackbar` 17, `processed_cheese` 20.

### Sim cases
**File:** `sim.json`
**Change Type:** Modified
**What Changed:** + `expect.loot[3]`: `ne_sump` / `ne_tier0`, 2000 rolls, seed 7, `must_roll` all 6 water ids + 4 food ids.
**Why:** guards the new ids' reachability. Area-gated cases dropped: see Notes.

### Docs
**Files:** `docs/rules.md` (+ § What searches find: keycard, water, food odds), `docs/extending.md` (table list + `ne_sump_*`, `when` gate note), `docs/balance.md` (all figures from the new 4000-run sim).

---

## Verification

**Method:** ef-sim from `ExpeditionFramework` @1eebcb8 (Release). Baseline = `git archive` copy of NE @dd2fcbf in scratch; new = working tree (committed as c905e22).
- `lint --strict` and `lint --strict --mod gunsmith_expansion`: 0 errors, 31 warnings, identical to HEAD (pre-existing quoted rumour lead-ins in `*.csv`; `--strict` exit 1 both before and after).
- `run --runs 4000 --digest --tally`: exit 0. `packing: 6 case(s), 0 failed`, `loot: 4 case(s), 0 failed`. No `expect` row failed, so no `sim.json` row needed fixing.
- `tools/matched.py`: baseline gate +4.04 pp → new +3.53 pp (bar +3.0): PASS.

**Result:**
```
loot: 4 case(s), 0 failed
gate: matched Foundry KO - Annex KO = +3.53 pp, bar +3.0: PASS
```

Row movement (base → new, clear/KO): all within ±2.9 pp, mostly ≤1.5 (sampling noise ~1 pp at 4000). Largest: runs[31] Annex smg-5med [intel,game] clear 42.6→39.7; runs[41] Sump warren pin clear 23.9→26.5; runs[19] Foundry shotgun greedy KO 35.0→32.7; runs[37] Annex random [memory,game] KO 77.8→80.2 (its twin runs[55] went down, so matched pair 37/55 reads -1.8). No consistent direction per area → judged RNG-stream drift from changed weights, not a balance shift.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611150127-foundry-matched-rows-patch.md | Precedent for `run.area_no` gates in `ne_tier2` | None needed |

---

## Notes

- **Ghostwater: not added.** Ghostwater and basewater are water purity grades (`WaterFeatureHelper`: basewater 98–99%, ghostwater 96–98%), not items. Bottles (`bottled_water`, `small_bottled_water`, `large_bottled_water`, `water_jug`) spawn empty from the item directory; the game fills them with ghostwater only in scripted spawns. EF on main has no loot modifier to fill a container with a grade, so a ghostwater find needs an EF feature (cf. EF memo 2611270311-pool-liquid-filters-memo.md and the unmerged loot-item-modifiers `volume` work). Basewater is delivered through the water rations.
- **ef-sim loot cases can't test area gates.** `PackRun` builds an `ExpeditionRun` for `expect.loot` without calling `Begin()`, so area vars (`run.area_no`) read 0. A Sump `ne_tier1` `must_roll` case failed for that reason, and Annex/Foundry `never_prefix "water_"` cases would pass vacuously; both were dropped. In real runs `Begin()` sets area vars, as the shipped Foundry gate relies on. Possible EF follow-up: call `Begin()` (or seed area vars) in loot cases.
- `balance.md` figures were already ~1 pp off the HEAD baseline before this patch (e.g. Sump handmade careful KO doc 9.0 vs base 8.1); all were refreshed from the new run.
- Peddler's cart stocks from tier tables too, so in the Sump it now sells water/filters and fewer keycards.
