# Patch: Deeper Finds on a Squared Curve

> **Status:** Complete
> **Author:** Claude Opus 5.5 (subagent, depth 1)
> **Parent:** Orchestrator
> **Directive:** The chance a find rolls the next table up becomes 0.5 × (room ÷ total rooms)², replacing 50(d−1)/d (`val.deeper`, `rules.json`). Credits stay at 100(d−1)/(d+1). The HUD figure must show the real chance. Update the docs, re-run the sim and the matched gate; stop if the gate drops below +3.0.
> **Source Plan:** Direct (user ruling, 2611302101-decisions-to-review-memo.md § Rulings: "CHANCE = N^2 * 0.5", N = room / total rooms)
> **Result:** Success
> **Related Projex:** 2611300216-deeper-finds-curve-patch.md (the curve this replaces) | 2611291903-loot-tier-3-deep-stock-proposal.md (its numbers assume this curve; updated) | 2611302101-decisions-to-review-memo.md

---

## Summary

`val.deeper = 50 * min(depth, R)² / R²`, R = `val.route_rooms` (new): the night's route as laid out (Sump 5, Annex and Foundry 6 = floors + boss room; Commissary 5). Whole percents, rounded down (EF integer division), as the curve it replaces.

| Room | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---:|---:|---:|---:|---:|---:|
| Sump, old `50(d−1)/d` | 0 | 25 | 33 | 37 | 40 (boss) | |
| Sump, new | 2 | 8 | 18 | 32 | 50 (boss) | |
| Annex, old | 0 | 25 | 33 | 37 | 40 | 41 (boss) |
| Annex, new | 1 | 5 | 12 | 22 | 34 | 50 (boss) |

**Judgment call — side passages:** `run.rooms` past a passage counts the passage's hidden length. Using it (A) would drop the chance the moment a passage is taken (Sump room 3: 18% → 9–12%) and the HUD figure would leak the length the title deliberately hides ("Room 3/?"). Chosen (B): `route_rooms = run.branched ? run.floors + 1 : max(1, run.rooms)`, depth capped at R, so past the known route's end the chance holds at 50%. Rejected (C): known-route R uncapped (Sump floor 8 → 128%: every find the next area's, the outcome the previous curve change removed). Switching to A is a one-line change if the user prefers the literal reading.

**HUD (real chance):** the "Deeper finds N%" part now shows only where a find can go deeper: `val.deeper > 0 && run.loot_tier < 2 && !run.commissary`. Before, the Foundry (top table, `min(2, …)` cap) and the Commissary (own shelf table) showed a chance that never applied.

## Changes

### `ExpeditionFramework/rules.json`
**Change Type:** Modified
- `values.deeper` (line 100): new formula; comment gives both areas' figures and the rejected old curve.
- `values.route_rooms` (new, line 106): comment names the rejected `run.rooms` and why (drop on taking a passage, HUD leak).
- `find_loot` untouched: same `dice(1, 100)` draw, same `min(2, …)` cap. `haul` / `find_credits` untouched.

### `ExpeditionFramework/areas.json`
**Change Type:** Modified
- `night_area` HUD row 2 (line ~266): `when` adds `run.loot_tier < 2 && !run.commissary`; comment says why.

### Docs
**Change Type:** Modified
- `docs/rules.md` § What searches find: formula, per-room table for Sump and Annex, side-passage hold, where the HUD shows it; credits table split out (unchanged values); keycard all-finds odds recomputed (Sump 1 in 575 on floor 2, 1 in 144 on floor 4; Annex 1 in 19 on floor 2, 1 in 11 on floor 5).
- `docs/side-passages.md` § Inside: "Deeper pays more, a little" — credits as before; deeper chance holds at 50% from the known route's boss-room depth.
- `docs/balance.md`: § Deeper finds and credits by floor rewritten (curves, reasons, measured deeper finds a night, outcomes). Every other figure from a changed Sump/Annex row refreshed to the new 4000-run output (~270 figures: main table, side passages, Foundry vs Annex, consumables, plated, carried load, trade kits, trade eye, other trades, lockdowns, dealing); Foundry and Commissary rows are byte-identical and kept. Prose adjusted where the new numbers contradicted it (8 places, e.g. carried load "by about a point" → "not at all (8.7% both)"). Historical "went from X to Y" notes and 2000-run figures left as written.

## Sim (EF build in `tools/EfSim`, 4000 runs, `--digest --tally`; before = master 95316b8)

- **Deeper finds a night** (scratch-instrumented copies, before and after; their digests byte-identical to the pack's): 8 named-player Sump rows 1.19 → 0.83 (24.9% → 17.4% of deeper-eligible finds), 8 Annex rows 1.15 → 0.64 (26.5% → 14.5%). Side passage rows: 58 3.32 → 2.86, 59 3.00 → 2.15. Foundry, Commissary: 0 (no table above / own table).
- **Outcomes:** 85 of 144 digests changed (all Sump and Annex rows; Foundry and Commissary rows draw the same dice and are unchanged). Items a night ±0.21 at most. 18 rows moved >1 pp cleared or KO, 5 >2 pp, max 2.4 (row 59 KO 62.9 → 60.5; row 7 cleared 44.4 → 46.8; row 24 KO 31.1 → 33.3), both directions — noise-sized.
- **Credits a night:** curve unchanged; indirect moves only (row 7 267 → 275, row 59 332 → 348, others within 7).
- **Matched gate:** +3.20 → **+3.18** pp, bar +3.0: PASS.

## Verification

**Method / Result:**
```
ef-sim lint ../NightExpeditions --strict             0 error(s), 4 warning(s)  (the 4 pre-existing ja/zh placeholder warnings)
ef-sim run  ../NightExpeditions --runs 4000 ...      ef-sim night_expeditions: all checks passed
matched.py                                           gate: matched Foundry KO - Annex KO = +3.18 pp, bar +3.0: PASS
ef-sim lint ../ButcherHunt --strict --with NE        0 error(s), 0 warning(s)
ef-sim run  ../ButcherHunt --with NE --runs 4000     all checks passed; whole output byte-identical to before (25 digests)
```
**Status:** PASS

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611291903-loot-tier-3-deep-stock-proposal.md | Assumed this curve lands first | Related Projex entry; note on the ruled-curve bullet: shipped values round down (Annex/Foundry 1/5/12/22/34, floor avg 14.8% not 15.3%), measured deeper finds a night, re-take analytic figures in ef-sim before a plan |
| 2611300216-deeper-finds-curve-patch.md | Previous curve (closed) | None (point-in-time record) |

## Notes

- Rounded down, not to nearest: Annex floors 2, 3, 5 read 5 / 12 / 34 where the exact formula gives 5.6 / 12.5 / 34.7. Rounding to nearest (`(100 d² + R²) / (2 R²)`) would give 6 / 13 / 35 (the tier-3 proposal's figures); one-line change plus a sim re-run if wanted.
- Room 1 now has a small chance (Sump 2%, Annex 1%) where the old curve had 0: the formula's literal reading.
- balance.md figures not reproducible from this run and left as written: "Annex was shut on 92, 131 and 176 of the 300 nights" (rows 112–114; their digests changed, counts not in the output); "seven with weak kits … 16% to 61%" (could not map to rows); the Sump Deal target "at most 11.7 knocked out and at least 38.3 cleared" (read as a fixed design target).
