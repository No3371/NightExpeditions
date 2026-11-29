# Patch: Plated Regulars, Weak to Melee

> **Status:** Complete
> **Author:** Claude Opus 5.5 (patch-projex, worktree mode)
> **Parent:** Orchestrator
> **Directive:** "add enemies that is weak to melee but otherwise sturdy, and is nor very harming" — one per area where it fits; guns poor, melee good, weak blows, modest rewards and weight; en/ja/zh text whose look line hints the weakness; sim row showing melee beats guns; matched gate, rumour_keys, lint 31.
> **Source Plan:** Direct (builds on M9 of 2611290350-melee-purpose-proposal.md)
> **Related Projex:** 2611290350-melee-purpose-proposal.md | closed: 2611251512-ne-uses-ef-melee-model-plan.md
> **Result:** Success

---

## Summary

One plated regular per area: Sump snapping turtle (animal), Annex riot frame (machine), Foundry slag scraper (machine). Humans left out: NE's people get wants and ways out (surrender, bribe, knockout); a shot-proof person would need that whole kit, a shell or a riot shield does not. New enemy stat `plating`: off a shot's damage with armor, never off a blow; AP rounds ignore it; `armor_broken` strips it. No Expedition Framework (EF) change: NE computes its own damage (`shot_hit` / `swing_hit`, `armor: "ignore"`), and EF stats are free-form, so the stat is pure pack data.

Low harm: attack +0/+0/+2, d2, no bleed, no credits, 40-50% drop of scrap or meat. Weight 1 against 2 for every regular fight (re-weighted from the default 1). Named sim bots now swing at plated foes; a `shooter` bot keeps shooting for the comparison rows.

---

## Changes

### Enemies, drops, encounters

**Files:** `ExpeditionFramework/enemies.json`, `loot.json`, `areas.json` — Modified
- 3 enemies `ne_enemy_snapper` (hp 8, def 8, plating 8), `ne_enemy_riot_frame` (hp 10, def 9, plating 8), `ne_enemy_slag_scraper` (hp 10, def 9, plating 9); all `melee_style`, behavior `melee`, armor 0, bleeds 0, bribe 0, drop_credits 0; `on.appeared` counts `run.plated_met` (tally only).
- Drop tables `ne_drop_snapper` (raw meat), `ne_drop_frame` (scrap, materials), `ne_drop_scraper` (scrap, ingot, materials); no modules.
- Encounters `snapper`, `riot_frame`, `slag_scraper` (weight 1, `when: run.area_no == N`), added to each `fights` pool; 16 regular encounters get `weight: 2`. Share: 1 in 5 on floor 1, 1 in 9/11/15 at full depth.
- HUD enemy line: `else` branch shows `ne_status_plating` when no armor shows.

**Why:** "Modest weight" with integer weights needs the regulars doubled. `area_no` in `when` only matters to the sim pin.

### Damage and pin

**Files:** `rules.json`, `combat.json`, `kit.json` — Modified
- `values.plating = target.armor_broken ? 0 : target.plating`; `shot_hit` subtracts `val.armor + val.plating` unless AP; glance line `ne_shot_hit_glance` after the crit case.
- `shoot` counts `run.plated_shots` (tally only).
- `muster_room` effect replaces the 3 room-roll musters (`hot_room`, ambush, fight): `memory.ne_sim_foe` pins the plated encounter; `run_end` resets it.

**Why:** a separate stat over armor-raised-and-refunded keeps the HUD armor figure and `weak_hit`'s `armor_broken` meaning what they did.

### Text

**Files:** `Localization/en.csv`, `ja.csv`, `zh.csv` — Modified (+26 lines each, same lines, same placeholders)
- 8 keys per enemy (name, `_look`, `_hit_0/1`, `_miss_0/1`, `_down_0/1`), `ne_status_plating`, `ne_shot_hit_glance`. Each `_look` names the weakness (shell turns a round / neck soft; shield sparks / cabling bare behind it; slag crust chips / hoses in reach of a blade).

### Sim

**File:** `sim.json` — Modified
- Rule `val.scene.combat && target.plating > 0 → melee, gun_butt` before the shoot rule of every named bot; new bot `shooter` (careful without it).
- Rows 65-70: Sump `smg` shooter / careful, `knife` careful (seed 2042); Foundry `smg-5med` shooter / careful, `knife` careful (seed 2043); `memory.ne_sim_foe: 1`. Sump and Foundry only, so `matched.py` needs no pair.
- Tally `plated_met`, `plated_shots`.

### Docs

**Files:** `README.md`, `docs/balance.md`, `docs/melee.md`, `docs/rules.md`, `docs/extending.md`, `docs/testing.md` — Modified
- balance.md: every baseline number re-measured; new § Plated enemies (why each row moved, the gun-against-blade table).
- melee.md § Plated enemies (stats table); rules.md Fighting bullet; extending.md `plating` and the weight 2 convention; testing.md rows 65-70, bot notes, pin, shifted rule indices (`coder[14]`, `delver[14]`/`[15]`/`[25]`).

---

## Verification

**Method:** `ef-sim lint`, `ef-sim run --runs 4000 --digest --tally` and default 2000, `tools/matched.py`, `tools/rumour_keys.py`, from EF main `37d492d` (git-archived build in scratch). After rebasing onto NE master `3cb4594` (debug-memory side passage, which needs EF's `debug_memory`), all re-run on EF main `d5b5bb2`: same lint line, exit 0 at 2000 and 4000, all 71 digests identical to the pre-rebase run.

**Result:**
```
lint night_expeditions: 0 error(s), 31 warning(s)          (warning set identical to master)
run --runs 4000: exit 0, no FAIL; run (2000): exit 0, no FAIL
matched 4000: Annex KO 42.84 | Foundry KO 46.40 | gap +3.56 pp, bar +3.0: PASS   (master +3.88)
matched 2000: gap +3.20 pp: PASS
rumour keys: 43 cards + 15 lead-ins, missing 0, placeholder mismatches 0
```

Pinned rows (4000 runs):

| Row | Area, kit, bot | KO % | Clear % | Plated met/night | Rounds at them |
|---|---|---:|---:|---:|---:|
| 65 | Sump smg shooter | 2.3 | 57.6 | 1.65 | 6.45 |
| 66 | Sump smg careful | 1.3 | 82.7 | 1.45 | 0 |
| 67 | Sump knife careful | 16.4 | 20.6 | 0.73 | 0 |
| 68 | Foundry smg-5med shooter | 9.0 | 15.4 | 1.89 | 10.76 |
| 69 | Foundry smg-5med careful | 10.0 | 40.0 | 1.85 | 0 |
| 70 | Foundry knife careful | 20.3 | 8.2 | 0.95 | 0 |

Digests: all 65 existing rows change (the enemies appear in all three areas and the pool re-weighting redraws every fight); moves explained in `docs/balance.md` § Plated enemies.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611290350-melee-purpose-proposal.md | M9 (shield-bearer, heat suit) | Related Projex link added; M9 marked partially executed (non-human variant), human shield-bearer and heat suit left open |

---

## Notes

- Tuning path: plating 6/7/8 first (SMG still beat the knife per hit on the turtle) → 8/8/9; hp 12 → 10 and blows d3 → d2 for low harm; first sim with bots shooting plated foes dropped Sump handmade pushing clear 64.7 → 52.3, so the named bots were taught to close in and `shooter` kept for comparison. Scraper attack 1 → 2 lifted the 2000-run gate from +2.99 (FAIL) to +3.20.
- A 4000-run interim failed `runs[49]` Kade-soft expectations (seed-fragile, as when 0dfa2f2 reseeded); passes with the final numbers at 2000 and 4000.
- `ef-sim run` "never picked" WARNs (not lint) shift by one index in every named bot; new rare non-firers: `finisher[22]`, `doser[28]`, `doser_p[28]` (fallback rules); `shooter[i]` warns as copies do.
- Follow-up options: plated foes in side-passage pools; a `feed`/bait interaction for the turtle.
