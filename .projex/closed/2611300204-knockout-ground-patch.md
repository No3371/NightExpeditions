# Patch: Knock-out Loss Covers the Ground

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** Orchestrator
> **Directive:** User, on "NE's item loss skips the ground, so you don't lose it there": "patch". Putting things on the ground must not make them safe from a knock-out's item loss.
> **Source Plan:** Direct
> **Related Projex:** Expedition Framework 2611300204-lose-items-ground-patch.md (the fix itself)
> **Result:** Success

---

## Summary

The loophole was in Expedition Framework's `lose_items`, which NE's `knockout_cost` calls (`per_cell 10, max 90`). It skipped the ground. The ground window stays open after a knock-out until the player leaves, so kit set down before a fight came through the loss and could be picked up and carried home. EF now has `lose_items` take the player's own things on the ground as well (found loot there stays `lose_found`'s), so NE's knock-out picks this up with no data change. ButcherHunt's full knock-out (`val.bh_full_knockout`) calls `knockout_cost` and picks it up too. Its default light knock-out has no `lose_items` by design.

## Changes (changelog)

NE has no CHANGELOG; this is its entry.

- **Changed:** a knock-out's kit loss (10% per cell, up to 90%) now also rolls the player's own things set down on the ground, so dropping gear before a fight no longer keeps it safe. Found loot is unchanged: it is all lost, as before. Needs Expedition Framework with `lose_items` covering the ground.
- Docs: `docs/rules.md` (Getting knocked out), `docs/extending.md` (`knockout_cost`), and the `knockout_cost` comment in `ExpeditionFramework/kit.json`. Comment only; the effects are unchanged.

## Verification

- ef-sim (EF with the fix) lint --strict: 0 errors, 31 warnings, same lines as before; run --digest: 82 digests, byte-identical to master on EF main. In ef-sim the ground holds only found items, so `lose_items` rolls nothing new.
- `tools/rumour_keys.py`: 43 cards + 15 lead-ins, missing 0, mismatches 0.
- Release build: 0 warnings, 0 errors; ScanCheck HARD FLAGS 0, PENDING 0, CAPABILITIES none.
