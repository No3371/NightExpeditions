# Patch: Sump bottles hold a random amount of water

> **Status:** Complete
> **Author:** Claude Opus 5.5
> **Parent:** User
> **Directive:** User, relayed: `ne_sump_water` bottles use `liquid` alone, so every found bottle is full; give each a random amount via EF's new `normalized_min_volume` / `normalized_max_volume` — ghostwater 0.25–0.9, basewater 0.4–1.0.
> **Source Plan:** Direct (follows 2611290053-sump-bottled-water-patch.md)
> **Result:** Success
> **Related Projex:** 2611290053-sump-bottled-water-patch.md | ExpeditionFramework 2611290354-loot-volume-range-patch.md (provides the modifiers)
> **Branch:** `projex/2611290410-sump-bottle-fill-range` off `master` (`d0a14eb`), worktree mode

---

## Summary

Each Sump bottle now rolls its own fill with the run's dice, of its named grade. **Ranges are first guesses**, not tuned: ghostwater bottles 0.25–0.9 of full (the Sump's own murky stock, rarely full), basewater bottles 0.4–1.0 (cleaner, rarer, fuller). Revisit after play.

## Changes

**File:** `ExpeditionFramework/loot.json` — Modified
- `ne_sump_water`: `small_bottled_water` (w3) and `bottled_water` (w2) ghostwater entries gain `"normalized_min_volume": 0.25, "normalized_max_volume": 0.9`; `bottled_water` (w1) basewater gains `0.4` / `1.0`. Table comment notes per-bottle amounts.

**File:** `sim.json` — Modified
- `ne_sump` / `ne_tier0` loot case: the three bottle `must_roll` names now carry the range (`… with normalized_min_volume=0.25 normalized_max_volume=0.9 liquid=ghostwater`, basewater `… normalized_min_volume=0.4 normalized_max_volume=1 liquid=basewater`).

**Files:** `docs/testing.md`, `docs/rules.md`, `docs/extending.md` — Modified
- testing: ef-sim needs an EF with `with`, `liquid` and the normalized range. rules: Sump water line states each bottle's range. extending: `ne_sump_water` row mentions the range.

## Verification

ef-sim built from EF worktree `projex/2611290354-loot-volume-range` (rebased onto EF `main` `5feccfb`):

```
ef-sim run <NE> --runs 4000 --digest --tally → loot: 4 case(s), 0 failed
                                               ef-sim night_expeditions: all checks passed
tools/matched.py sim.json run.txt            → gate: matched Foundry KO - Annex KO = +3.91 pp, bar +3.0: PASS
tools/rumour_keys.py                         → rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0
ef-sim lint <NE> --strict                    → 0 error(s), 31 warning(s) — all locale .csv warnings, none from this patch
```

**Status:** PASS

## Notes

- Needs an EF with the normalized range. An older EF warns of unknown keys, fills bottles full, and fails the `must_roll` names.
- A ranged bottle drop draws one extra run die, so Sump-loot runs' digests shift vs. before; the matched gate still passes.
- Game-side fill not checked in game (no launch per directive).
