# Night Set Pieces: Balance Sign-Off

> **Status:** Complete (Signed Off)
> **Signed off:** Human, 2026-11-15 ("Sign off all")
> **Author:** Claude Sonnet 5.5
> **Sprint:** 2611142200-night-set-pieces-sprint.md — sign-off
> **Parent:** 2611142200-night-set-pieces-sprint.md
> **Related Projex:** 2611142022-night-set-pieces-proposal.md | 2611142229-intel-cap-areas-patch.md | 2611142322-fights-tally-patch.md | 2611150016-sump-set-pieces-patch.md | 2611150039-sump-set-pieces-audit-fixes-patch.md | 2611150127-foundry-matched-rows-patch.md | 2611150153-foundry-matched-rows-fixes-patch.md | 2611150141-foundry-matched-rows-patch-audit.md

---

One page for you to tick before the sprint closes. Format from the accepted proposal's "Sign-off format". Bands: a row moving up to 3 points (pp) is noise; 3 to 5 pp is flagged and explained; over 5 pp needs your sign-off. Nothing moved over 5 pp. One row sits in the 3 to 5 range.

All numbers are from the sim (2000 runs per row unless stated), at sprint tip `28e3ae7`. Nothing was run in the game (see the last section).

## The decisions

| # | What changed | Result | Band | You |
|---|---|---|---|---|
| 1 | Sump set pieces: about 1 night in 3 gets a dry ledge, rising water or rat warren | Area mean clears −0.38, knocked out (KO) +0.23. Fights −0.4%, items −0.7%, credits −1.7% | all inside | [x] sign off as measured |
| 2 | One Sump row in the 3 to 5 range: `runs[13]` handmade greedy | Cleared −3.8 (2000 runs), −1.7 (4000 runs). KO +2.5 / +2.7 | flagged, explained below | [x] accept the explanation |
| 3 | Foundry "lower KO than Annex" | No play change. Measured like for like: Foundry KO is +3.98 above Annex (bar +3.0) | passes | [x] accept the matched measure |
| 4 | Map cards capped per area (Sump 2, Annex 3, Foundry 3) | 4 intel rows moved, all inside ±3 | inside | [x] sign off as measured |
| 5 | Set-piece frequency felt right (about 1 in 3) and all three variants kept | Your earlier answers; measured about 0.32 of nights | n/a | [x] frequency  [x] variants kept |

Adjust instead: ______________________________

## 1. Sump set pieces (before → after)

"Before" is the table after the intel cap, with no set pieces. Source: `2611150016-sump-set-pieces-patch.md`, sign-off table.

**Area mean (12 existing rows, band ±1.5):** cleared 52.51 → 52.13 (−0.38), KO 24.31 → 24.54 (+0.23). Inside.

**Per night (tally, 12 existing rows):**

| Measure | Before | After | Change | Band |
|---|---|---|---|---|
| Fights | 2.468 | 2.458 | −0.4% | ±5% |
| Kills | 1.979 | 1.976 | −0.2% | information |
| Items found | 6.760 | 6.712 | −0.7% | never above +5% |
| Credits found | 109.958 | 108.058 | −1.7% | never above +5% |

**Each Sump row** (cleared, KO; change in brackets):

| Row | Cleared | KO | Band |
|---|---|---|---|
| `runs[0]` random | 20.9 → 20.2 (−0.7) | 64.7 → 64.6 (−0.1) | noise |
| `runs[3]` handmade careful | 42.4 → 41.7 (−0.7) | 5.8 → 6.7 (+0.9) | noise |
| `runs[4]` smg careful | 92.0 → 92.6 (+0.6) | 1.7 → 1.6 (−0.1) | noise |
| `runs[10]` knife careful | 11.2 → 12.4 (+1.2) | 11.4 → 11.7 (+0.3) | noise |
| `runs[12]` smg-nomed careful | 90.8 → 89.9 (−0.9) | 2.0 → 2.2 (+0.2) | noise |
| **`runs[13]` handmade greedy** | **64.9 → 61.1 (−3.8)** | 19.9 → 22.4 (+2.5) | **flagged, 3 to 5** |
| `runs[14]` smg greedy | 97.2 → 97.6 (+0.4) | 2.1 → 1.8 (−0.3) | noise |
| `runs[20]` knife greedy | 24.4 → 24.7 (+0.3) | 44.9 → 44.9 (0.0) | noise |
| `runs[22]` smg-nomed greedy | 94.7 → 94.4 (−0.3) | 2.9 → 2.9 (0.0) | noise |
| `runs[23]` random (memory) | 21.1 → 22.1 (+1.0) | 64.5 → 63.9 (−0.6) | noise |
| `runs[33]` random (intel) | 23.0 → 22.0 (−1.0) | 63.9 → 64.2 (+0.3) | noise |
| `runs[34]` handmade careful (intel) | 47.5 → 46.9 (−0.6) | 7.9 → 7.6 (−0.3) | noise |

**Why `runs[13]` moved (audit-confirmed explanation):** at 4000 runs it is cleared 63.6 → 61.9 (−1.7), KO 20.1 → 22.8 (+2.7), so about half of the 2000-run drop is sampling noise (2σ is about 3.0 pp). The rest is real: the weakest gun with the pushing bot meets the rat warren's sure fight before the boss. KO stays inside ±3 at both run counts but is close to the limit. If you want it flatter, the warren can be trimmed later (fewer searches, or a standoff); nothing was tuned.

**The three pinned set-piece rows** (compared with `runs[3]`: 42.4 cleared, 5.8 KO, 8.01 finds):

| Pinned row | Cleared | KO | Fights | Finds | Credits | Cap |
|---|---|---|---|---|---|---|
| Dry ledge `runs[39]` | 53.4 | 7.2 (+1.4) | 2.14 | 7.88 (−0.13) | 116.3 | KO +3: ok |
| Rising water `runs[40]` | 54.8 | 7.8 (+2.0) | 2.15 | 7.16 (−0.85) | 116.4 | KO +3: ok |
| Rat warren `runs[41]` | 25.2 | 5.0 (−0.8) | 2.95 | 8.64 (+0.63) | 73.5 | KO +5, finds +1.5: ok |

**How often you will see one:** about 1 night in 3 (probe 0.32 on unpinned rows). With map cards in play, a forecast takes the room first, so 0.22 to 0.25 (`runs[33]` 0.22, `runs[34]` 0.25). The README says "a little less than one night in three". Never on floor 1; on the last floor before the boss the dry ledge is a plain rest.

**README "Balance against the original", Sump rows** (careful KO, careful clear, pushing KO, pushing clear):

| Row | Old | New |
|---|---|---|
| Sump, SMG | 2, 92.5, 2.5, 97 | 1.5, 92.5, 2, 97.5 |
| Sump, handmade | 6.5, 42.5, 20, 63.5 | 7.5, 42, 23, 62 |

Verdict line now: handmade "clears more often than the original (42 and 62 against 36 and 58), with about the same knock-outs".

## 2. Foundry: measurement fix, no play change

Your decision (sprint nav, 2026-11-15): "Fix the measurement". Foundry data and play are untouched. 15 Foundry twin rows were added so every one of the 20 Annex row configs has a Foundry partner.

| | Annex | Foundry | Gap | Bar |
|---|---|---|---|---|
| Before: area means over the old unequal row mixes (Annex 20 rows, Foundry 7) | KO 39.02 | KO 36.29 | −2.7 | Foundry ≥ Annex + 3 |
| After, 20 matched pairs, 2000 runs | KO 39.02 | KO 43.00 | **+3.98** | +3.0: pass |
| After, 20 matched pairs, 4000 runs | KO 39.07 | KO 42.95 | **+3.88** | +3.0: pass |
| Audit reseeds (whole set reseeded, 2000 runs) | | | +4.08 / +4.06 | pass |

Cleared in the matched set: Annex 23.58 → Foundry 20.48 (−3.11) at 2000 runs. No pair favours the Annex.

**Caveat, read before ticking:** the five random-bot pairs alone average only about +2.0 KO at 4000 runs (+2.3 at 2000), below the bar taken by themselves. The gate passes because the Annex's own mix is mostly weak-kit and SMG or shotgun rows, where the gap is +3 to +6. The smallest pair gaps (about 0.1 to 1) are inside single-row noise, so "all 20 favour the Foundry" is not 20 independent wins. The margin over the bar is about 0.9 pp. "Matched" depends on the Annex's mix, which is what your decision asked for. The README now says this.

[x] Accept the matched measure as the Foundry answer   Instead make the Foundry harder: not chosen

## 3. Intel cap (before → after)

Rule: at most floor(rooms/2) map cards a day: Sump 2, Annex 3, Foundry 3. Order kept: reputation cards, then the boss rumour, then room tips. The cap cuts tips first.

Probe (`2611142212-intel-cap-plan.md` expected table; patch V7 matched it): cards over the cap, uncapped → capped, per night: Sump 0.11 → 0 (low-rep row) and 0.44 → 0 (high-rep row); Annex 0.16 → 0; Foundry 0.05 → 0. The cap never drops a reputation card.

Only the 4 `intel: true` rows moved (`2611142229-intel-cap-areas-patch.md`):

| Row | Cleared | KO |
|---|---|---|
| `runs[31]` Annex smg-5med careful | 42.8 → 41.5 (−1.3) | 12.6 → 14.3 (+1.7) |
| `runs[32]` Annex smg-5med careful | 44.1 → 43.2 (−0.9) | 13.6 → 15.6 (+2.0) |
| `runs[33]` Sump random | 21.3 → 23.0 (+1.7) | 63.3 → 63.9 (+0.6) |
| `runs[34]` Sump handmade careful | 47.3 → 47.5 (+0.2) | 7.6 → 7.9 (+0.3) |

Area means: Sump cleared +0.16, KO +0.07; Annex −0.11, +0.18; Foundry 0.00 (no intel rows). All inside ±3 and ±1.5.

[x] Sign off as measured

## 4. What did not move

- **Foundry:** the 7 original rows and their digest lines are byte-identical in every iteration, and the original Foundry area mean stays 39.23 cleared / 36.29 KO. Play is unchanged. The 15 new Foundry rows are appended, not changes.
- **Annex:** from iteration 2 on (tally, set pieces, Foundry rows) the Annex table rows and digest lines are byte-identical (all 42 old rows of the table are identical in iteration 4). The one earlier exception is the intel cap's two Annex intel rows above (`runs[31]`, `runs[32]`), moved on purpose.
- Fights tally counter and `tally` key: table and digest byte-identical (iteration 2). Pack data outside `sim.json` and README untouched in iteration 4. `lint --strict`: 0 errors, 0 warnings.

## Not verified

- **Nothing was run in the game.** Every number above is from the sim (EF `tools/EfSim` bots), not play. Set-piece text (en and zh), pacing, and whether a rat warren feels fair are untested by a person. The sprint's "in-game play of a few Sump nights" step is still open.
- Gaps in the record: the sprint goal names baseline NER `0aa7964`, while the iteration 1 patch compares to NER `fc05603` content; I did not reconcile them. No pre-sprint to now Sump table exists in one place; the Sump row table above is after the intel cap, with `runs[33]` and `runs[34]` pre-sprint values shown in section 3. The 4000-run sim was not re-run after the six Foundry expects were added (the 2000-run output is byte-identical).

## Sources

`.projex/closed/`: `2611142229-intel-cap-areas-patch.md`, `2611142212-intel-cap-plan.md` (probe table), `2611150016-sump-set-pieces-patch.md` (Sump tables, probe, pinned rows), `2611150039-sump-set-pieces-audit-fixes-patch.md` (README rows), `2611150127-foundry-matched-rows-patch.md` (matched tables, 2000 and 4000), `2611150153-foundry-matched-rows-fixes-patch.md`. `.projex/`: `2611150141-foundry-matched-rows-patch-audit.md` (reseeds, random-bot +2.0, margin), `2611142200-night-set-pieces-sprint.md` (iteration table, decision quote, 36.29 and 39.02). Derived here, not recorded as such: the random-bot 2000-run +2.3 (mean of 2.5, 2.2, 3.8, 0.2, 2.6 from the matched 2000 table).
