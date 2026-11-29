# Patch: Deeper Finds and Credits on Flattening Curves

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** User
> **Directive:** User: "deeper finds should not be linear". `haul = max(0, depth - 1) * 25` drove both the table bump (100% from floor 5: every Sump find an Annex find) and the credit bonus (no top: +200% on floor 9). Want a diminishing curve, ceiling well below 100% for the bump; decide credits; HUD figure must be the real bump chance.
> **Source Plan:** Direct
> **Related Projex:** 2611291903-loot-tier-3-deep-stock-proposal.md (bump term now reads `val.deeper`; noted there)
> **Result:** Success

---

## Summary

One linear value split into two curves, both expressible in EF's whole-number expressions (`*`, `/` drops remainder, `max`; no EF change):

- `val.deeper = 50 * max(0, run.depth - 1) / max(1, run.depth)` — chance a find rolls the next table up. Ceiling 50, never reached: most finds stay the area's own at any depth. Floor 2 keeps today's 25%.
- `val.haul = 100 * max(0, run.depth - 1) / (run.depth + 1)` — credit bonus. Own, steeper curve (credits change no area's character), ceiling +100% never reached; near the old 25-a-floor on the known route.

| Floor | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Bump, old (%) | 0 | 25 | 50 | 75 | 100 | 100 | 100 | 100 | 100 | 100 |
| Bump, `val.deeper` (%) | 0 | 25 | 33 | 37 | 40 | 41 | 42 | 43 | 44 | 45 |
| Credits, old (%) | 0 | 25 | 50 | 75 | 100 | 125 | 150 | 175 | 200 | 225 |
| Credits, `val.haul` (%) | 0 | 33 | 50 | 60 | 66 | 71 | 75 | 77 | 80 | 81 |

Rejected: `60 × (f − 1) / (f + 1)` (floor 2 drops to 20%, reaches 50% at floor 11); same curve for credits (floor 5 +40% against +66%: a bigger credit cut on the known route, not measured, for no character gain); `min(100, 25 × (f − 1))` for credits (still linear on the known route).

HUD shows `val.deeper` as "Deeper finds N%" (`ne_status_deeper`, replaces `ne_status_haul` "Haul +N%", which no longer means one number).

## Changes (changelog)

NE has no CHANGELOG; this is its entry.

- **Changed:** a search's chance of a deeper find (the next table up) now flattens with depth: 25% on floor 2, 33% on 3, 37% on 4, 40% on 5, never half. It used to climb 25% a floor to 100% on floor 5.
- **Changed:** credits found deeper (tips, drops) pay 33% more on floor 2, 50% on 3, 60% on 4, 66% on 5, never double; they used to climb 25% a floor with no top. The boss jackpot is unchanged.
- **Changed:** the status line shows "Deeper finds N%", the floor's real deeper-find chance, instead of "Haul +N%".

### `ExpeditionFramework/rules.json`
**Change Type:** Modified
- `values`: new `deeper`; `haul` redefined; rationale comments name the rejected straight 25-a-floor.
- `find_loot` index: `val.haul` → `val.deeper`. Same `dice(1, 100)` draw, same `min(2, …)` cap. `find_credits` unchanged (reads `val.haul`).

### `ExpeditionFramework/areas.json`
**Change Type:** Modified
- `night_area` HUD row: `val.deeper > 0`, `ne_status_deeper`, arg `val.deeper`.

### `Localization/{en,ja,zh}.csv`
**Change Type:** Modified
- Line 508: `ne_status_haul` → `ne_status_deeper`: "Deeper finds {0}%" | "奥の掘り出し物 {0}%" | "深处好货 {0}%". No leading/trailing spaces, so no quoting.

### Docs
**Change Type:** Modified
- `docs/rules.md` § What searches find: both curves, floor 1–10 table, HUD wording; keycard odds kept per deeper find with an all-finds-on-floor-N note (Sump 1 in 184 on floor 2, 1 in 124 on floor 4; Annex 1 in 13 on floor 2, 1 in 10 on floor 5).
- `docs/side-passages.md` § Inside: "Deeper pays more, a little" with the floor 8 vs floor 5 figures.
- `docs/balance.md`: new § Deeper finds and credits by floor (curves, deeper finds a night by floor, credits a night, outcomes); every table and figure that moved re-run at 4000 runs (main table, side passages, matched set, drugs, plated, Commissary drops, carried load).

## Sim (EF `main` 8eb357c, 4000 runs, `--digest --tally`, before = master 5f7f74e)

- **Deeper finds a night** (scratch copy with per-floor counters; its digests and table byte-identical to the pack's): Sump rows 1.83 → 1.10 (41% → 25% of finds), Annex rows 1.93 → 1.06 (48% → 26%). Per floor measured = formula (Sump f2/f3/f4/final 25/50/75/100 → 25/33/37/40; Annex f5 100 → 40, final 100 → 41). Side passage rows 58/59: 6.53 → 3.37, 6.02 → 3.01. Foundry: no table above, unchanged.
- **Credits a night:** known route −2% to −6% (Sump SMG careful 155 → 152, Annex SMG careful 256 → 243, Foundry SMG careful 338 → 325); side passages −6% to −10% (Annex 369 → 332). Commissary guard drops 15.9 → 13.5.
- **Outcomes:** all 82 digests changed; max move 2.0 pp (row 30 KO 60.7 → 62.7), within two-sample noise; items a night ±0.15 at most.
- **Matched gate:** +3.72 → +3.65 pp, bar +3.0: PASS.

## Verification

**Method / Result:**
- `ef-sim lint NE --strict`: 0 errors, 31 warnings, same lines as before.
- `ef-sim run NE --runs 4000 --digest --tally`: `all checks passed`; `matched.py`: `gate: matched Foundry KO - Annex KO = +3.65 pp, bar +3.0: PASS`.
- `tools/rumour_keys.py`: 43 cards + 15 lead-ins, missing 0, mismatches 0.
- ButcherHunt: does not use `haul` (its credits pass `deeper: 0`; its areas extend `night_base`, the HUD is `night_area`'s). `lint --strict --with NE`: 0 errors, 0 warnings; `run --with NE --runs 4000 --digest --tally`: output byte-identical before/after.
- Release build (absolute `GameManaged`/`ZohApi`/`ZohApi2`, scratch `InstallDir`): 0 warnings, 0 errors. ZohFramework `tests/ScanCheck`: HARD FLAGS 0, PENDING 0, CAPABILITIES none.

**Status:** PASS

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611291903-loot-tier-3-deep-stock-proposal.md | Uses the bump term and `min(2, …)` cap | Related Projex + Revision Log; cleared-night model marked for re-deriving (floor-average bump now 23.75% / 27%, was 37.5% / 50%); Part T and Option E notes. `top_tier` index stays compatible |

## Notes

- Integer division: values print as floored (66 on floor 5, not 67).
- The tier-3 proposal's night totals (467 / 1100 / 1319 etc.) assumed the old curve; re-derive before planning it.
