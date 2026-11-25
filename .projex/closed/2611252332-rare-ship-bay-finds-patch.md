# Patch: Rare Ship Bay Finds

> **Status:** Complete
> **Author:** Claude Opus 5.5
> **Parent:** User
> **Directive:** "I want very rarely NE rewards Storage Bay and Machine Bay." Target ~1 bay (either kind) per ~50 nights for a typical player.
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** none

---

## Summary

Every `find_loot` roll (search, stash, event find, slot win, boss hoard; not enemy drops) now has a 1-in-300 extra roll on new table `ne_bays` (`storage_bay` | `machine_bay`, 1:1). Measured: 0.0197 bays/night over the 20 balance rows (rows 3–22, careful + pushing, all kits/areas) at 4000 runs → 1 per 50.9 nights. Code commit `0dfa2f27a64cbc1b17077d9155784dd3fefe5ccb`.

---

## Ids and Carry Channel

- Ids verified in game decomp `ShipSystemDirectory.InitDirectory`: `storage_bay` (10×10 inner grid, value 300) | `machine_bay` (6×8 inner grid, value 300). Both `SYSTEM_TAG` + `STORAGE`, registered in `DirectoryMaster` (game's own `NewGameData`/`DebugPanel` spawn them via `DirectoryMaster.Item`) → EF `ItemIds.Known` accepts them.
- Outer shape: sprite rect ÷ `UISettings.gridSize` (24 px; calibrated on crowbar 96×16 → 4×1). `storage_bay` 48×48 → ≤2×2; `machine_bay0` 64×64 → ≤2×2. Fits the night ground (`GameGridInventory(12, 9)`), so EF's `PutOnGround` works as for any item.
- Bag: no. `ContainerHelper.InitContainerItem` tags bays `CONTAINER_TAG`; backpacks use the same init, which refuses `CONTAINER_TAG` items unless nestable.
- Hand: yes. Night pocket slots (`afterhourPocketSlotInvLeft/Right`, and EF's `HandsWindow` slots) are `GameSlotInventory` with `AllowOnlyOwnedItems` only, no size/tag filter; game brings hand items home.
- → No special channel needed: ground loot + carry in hand, same as any find. Docs tell the player to keep a hand free.

## Design Choice

- Rolled beside the find, not as a tier-table entry: loot weights are `int` (`LootEntry.Weight`); ~1/120 per tier-2 roll would need rescaling every other entry ×13. Tier tables also stock the peddler cart (`peddler_cart`), which would then sell bays.
- Flat per find, not tier-2-only: finds/night are similar across areas (Sump 4–8, Annex 3–7, Foundry 6–7 for armed players), while tier-2 rolls are 0 in the Sump and ~6.5/night in the Foundry (tier-2-only would give Foundry 1 per ~19 nights, Sump never).
- `run.bays_found += run.given` → ef-sim tally column; same pattern as `run.fights`.

---

## Changes

### Loot table
**File:** `ExpeditionFramework/loot.json` — Modified
- New table `ne_bays` after `ne_tier2`: `storage_bay` w1, `machine_bay` w1.

### Find rule
**File:** `ExpeditionFramework/rules.json` — Modified
- `effects.find_loot`: after the tier `give_loot`, `if dice(1, 300) == 1` → `give_loot ne_bays` + `add run.bays_found run.given`. Comment states rate and rejected tier-table alternative.

### Sim
**File:** `sim.json` — Modified
- `tally` += `bays_found`.
- `expect.loot` += case `ne_foundry` / `ne_bays` / 200 rolls / seed 7 / `must_roll` both ids.
- `runs[28]` seed 10006 → 20006; `runs[49]` seed 2023 → 20023 (see Verification).

### Docs
- `docs/rules.md`: new § Ship bays (1 in 300 finds, not enemy drops, peddler never sells, ~1 per 50 nights, range 35–100, carry in hand).
- `docs/testing.md`: bay loot case; five tally counters incl. `bays_found`; seeds 20006 / 20023 (Foundry twins now 2020–2022 and 2024–2030).
- `docs/extending.md`: `ne_bays` row in loot table list.
- `README.md`: "Before you go" bullet (keep a hand free); docs index row for rules.md names ship bays.

---

## Verification

**Method:** ef-sim from ExpeditionFramework (`tools/EfSim`, Release) — lint, default run with `--digest --tally`, `--runs 4000` + `tools/matched.py`; rate from a scratch copy with `bays_found` scaled ×1000 for tally precision. Game not run.

**Result:**
```
lint --strict (with/without --mod gunsmith_expansion): 0 errors, 31 warnings — identical WARN list to HEAD (zh.csv placeholders)
run (default counts): packing: 6 case(s), 0 failed | loot: 3 case(s), 0 failed | all checks passed
run --runs 4000: all checks passed
matched.py: Annex clr 22.83 KO 42.88 | Foundry clr 19.85 KO 46.86 | gap KO +3.98, bar +3.0: PASS
  (HEAD: 22.70 / 43.00 | 19.86 / 47.05 | +4.05)
bays/night, rows 3-22 @4000: 0.0197 → 1 per 50.9 nights
  Sump 1 per 42 | Annex 1 per 67 | Foundry 1 per 48
  row range: 0.0095 (annex knife careful, 1/105) .. 0.0285 (sump smg greedy, 1/35)
expected from instrumented finds/night (5.87 avg) / 300 = 0.0196 ✓
```

**What shifted (cause: extra dice draw per find → every later draw moves):**
- All 57 digest lines differ.
- Table cells: max |Δ| 3.6 pp at 2000 runs, 2.2 pp at 4000 — sampling noise.
- Checks failing before reseed: `runs[28]` and `runs[49]` `memory.rival_beaten ≥ 1` / `memory.rival_soft = 1` (got 0). Both are per-seed coin flips at HEAD too: of 16 seed/row combos tried at HEAD, 8 fail (after this change, 5 of 24). Reseeded to 20006 / 20023 (Kade beaten 3 and 1 times); precedent: d221e22 reseeded 2006 → 10006 for the same reason.
- No other `expect` number changed.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| — | none | — |

---

## Notes

- `docs/balance.md` untouched: its numbers already differ from HEAD's sim (e.g. Sump handmade careful KO 9 vs 7.3 at 4000; matched gap +4.01 vs +4.05), so the drift predates this patch; this patch moves cells by noise only.
- `runs[28]` / `runs[49]` Kade-beaten check stays seed-fragile (a third to a half of seeds fail); any future change to draw order may need another reseed.
- In-game unverified: bay spawn on the night ground, hand carry home, KO loss (`per_cell` on a ≤4-cell bay → ≤40%).
- `workshop/description.bbcode` not changed (feature blurb, no loot details beyond Gunsmith).
