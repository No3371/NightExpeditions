# Balance

Percent of runs, from 4000 simulated runs per row (`--runs 4000`; the rows in `sim.json` default to 2000). Each simulated player
in the table brings 12 to 16 rounds: SMG and shotgun 4 ammo items, handmade gun 3, at 4 rounds an item.

| Area and gun | Careful KO | Careful clear | Pushing KO | Pushing clear |
|---|---|---|---|---|
| Sump, SMG | 2 | 92.5 | 2.5 | 97 |
| Sump, handmade | 9 | 42 | 22.5 | 65 |
| Annex, SMG | 17 | 39 | 36 | 52.5 |
| Annex, shotgun | 14 | 45 | 28.5 | 60.5 |
| Annex, handmade | 22.5 | 4 | 51.5 | 5.5 |
| Foundry, SMG | 21.5 | 32.5 | 40.5 | 45 |
| Foundry, shotgun | 18.5 | 39 | 34.5 | 53 |

With the melee model, the simulated combat knife swings d5 +1 (matching the game). A knife-only player in the Sump clears
16.5% careful, and 38% pushing with 41% knocked out. Non-lethal takedowns do not affect these rows: the careful and
pushing players carry a knife, so they never punch or use a gun butt, and a lethal knife blow is never soft.

## Foundry against the Annex

Compare the two areas row by row, not by averaging an unbalanced mix of rows. Both areas have 20 matched rows —
including five with the random player (about 78% knocked out in the Annex) and seven with weak kits (handmade, knife,
`pack_baton`; 16 to 59%). Over the 20 Annex rows and their 20 Foundry twins, at 4000 runs per row:

| Matched rows | Annex KO | Foundry KO | Annex clear | Foundry clear |
|---|---|---|---|---|
| All 20 pairs | 42.5 | 46.5 | 23.0 | 20.0 |
| The 9 plain pairs (no memory, `days`, `intel` or `game`) | 35.8 | 40.8 | 25.2 | 21.9 |

The Foundry knocks out 4.01 points more (+4.0 in the rounded table) and clears 3.0 points less. Per pair it knocks out
more in all 20, by 0.5 (the random row played over days) to 10.3 (handmade, careful), though the smallest gaps (0.5 to
1.5 points) sit within sampling noise (about 1.5 points per row at 2000 runs), so the matched mean is the reliable
measure.
