# Balance

[All docs](README.md)

Numbers below are percentages across 4000 simulated runs per row (`--runs 4000`; `sim.json` defaults to 2000; see
[Testing](testing.md)).

Each simulated kit carries 12 to 16 rounds (4 rounds per ammo item) plus bandages:

- **Handmade:** 3 ammo items (12 rounds), 3 bandages
- **SMG (Sump):** 4 ammo items (16 rounds), 4 bandages
- **SMG (`smg-5med`, Annex & Foundry):** 4 ammo items (16 rounds), 5 bandages
- **Shotgun:** 4 ammo items (16 rounds), 5 bandages
- **Knife-only:** 3 bandages

| Area and gun | Careful KO (%) | Careful clear (%) | Pushing KO (%) | Pushing clear (%) |
|---|---:|---:|---:|---:|
| Sump, SMG | 2.0 | 91.5 | 2.5 | 96.5 |
| Sump, handmade | 7.5 | 44.0 | 23.0 | 63.5 |
| Annex, SMG | 16.0 | 37.5 | 34.5 | 53.0 |
| Annex, shotgun | 15.5 | 44.0 | 29.5 | 59.0 |
| Annex, handmade | 22.5 | 3.5 | 51.5 | 5.5 |
| Foundry, SMG | 23.0 | 31.0 | 42.0 | 43.0 |
| Foundry, shotgun | 19.0 | 40.0 | 33.0 | 54.5 |

With the melee model (see [Melee weapons](melee.md)), the simulated combat knife swings d5 +1 (matching the game). A
knife-only player in the Sump clears 17% careful, and 38% pushing with 41% knocked out.
[Non-lethal takedowns](non-lethal.md) do not affect these rows: the careful and pushing kits carry a combat knife, so
they never punch or use a gun butt, and a lethal knife blow is never soft.

**Side passages, pushing** (rows `58–60`, the pushing player taking a [side passage](side-passages.md) offered in the
first room of every night): Sump SMG 11.1% knocked out, 89.1% cleared; Annex SMG 78.0% knocked out, 22.9% cleared;
Foundry SMG 81.8% knocked out, 19.1% cleared. Sealed in with no way out but the boss room, the deeper areas knock out
far more than pushing on the known route (34.5% and 42% above).

**How often a side passage is offered:** at least one offer goes up on **12.1%** of nights, the mean of tally
`branch_offered` over the 16 named-player gun-kit rows `3–9`, `12–19` and `22` (9% to 14% per row; 12.3% at the default
2000 runs). The named players never take one, so these rows stay a like-for-like balance table.

## Foundry against the Annex

Compare the two areas row by row rather than averaging an unbalanced mix. Both areas have 20 matched rows — including
five with the random player (about 78% knocked out in the Annex) and seven with weak kits (`handmade`, `knife`,
`pack_baton`; 17% to 62%). The pinned side passage row `59` is left out (`EXCLUDED` in `tools/matched.py`). Over the 20 Annex rows and their 20 Foundry twins at 4000 runs per row:

| Matched rows | Annex KO (%) | Foundry KO (%) | Annex clear (%) | Foundry clear (%) |
|---|---:|---:|---:|---:|
| All 20 pairs | 43.0 | 47.2 | 22.6 | 19.9 |
| The 9 plain pairs (no memory, `days`, `intel`, or `game`) | 35.6 | 41.1 | 24.9 | 21.7 |

The Foundry knocks out **4.24 percentage points** more (+4.2 in the rounded table) and clears 2.7 points less, passing
the `+3.0 pp` Foundry-over-Annex KO gate enforced by `tools/matched.py` (see [Testing](testing.md#matched-annex-vs-foundry-check-toolsmatchedpy)).
Per pair it knocks out more in 19 of the 20 rows, by 0.3 (`pack_baton` pushing) to 10.4 (handmade, careful). The one
exception, `pack_baton` finisher (-0.2), and the smallest gaps sit within sampling noise (about 1.5 points per row at 2000 runs), so the matched mean is the reliable measure.
