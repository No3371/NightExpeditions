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
| Sump, SMG | 2.0 | 92.5 | 2.5 | 97.0 |
| Sump, handmade | 9.0 | 42.0 | 22.5 | 65.0 |
| Annex, SMG | 17.0 | 39.0 | 36.0 | 52.5 |
| Annex, shotgun | 14.0 | 45.0 | 28.5 | 60.5 |
| Annex, handmade | 22.5 | 4.0 | 51.5 | 5.5 |
| Foundry, SMG | 21.5 | 32.5 | 40.5 | 45.0 |
| Foundry, shotgun | 18.5 | 39.0 | 34.5 | 53.0 |

With the melee model (see [Melee weapons](melee.md)), the simulated combat knife swings d5 +1 (matching the game). A
knife-only player in the Sump clears 16.5% careful, and 38% pushing with 41% knocked out.
[Non-lethal takedowns](non-lethal.md) do not affect these rows: the careful and pushing kits carry a combat knife, so
they never punch or use a gun butt, and a lethal knife blow is never soft.

## Foundry against the Annex

Compare the two areas row by row rather than averaging an unbalanced mix. Both areas have 20 matched rows — including
five with the random player (about 78% knocked out in the Annex) and seven with weak kits (`handmade`, `knife`,
`pack_baton`; 16% to 59%). Over the 20 Annex rows and their 20 Foundry twins at 4000 runs per row:

| Matched rows | Annex KO (%) | Foundry KO (%) | Annex clear (%) | Foundry clear (%) |
|---|---:|---:|---:|---:|
| All 20 pairs | 42.5 | 46.5 | 23.0 | 20.0 |
| The 9 plain pairs (no memory, `days`, `intel`, or `game`) | 35.8 | 40.8 | 25.2 | 21.9 |

The Foundry knocks out **4.01 percentage points** more (+4.0 in the rounded table) and clears 3.0 points less, passing
the `+3.0 pp` Foundry-over-Annex KO gate enforced by `tools/matched.py` (see [Testing](testing.md#matched-annex-vs-foundry-check-toolsmatchedpy)).
Per pair it knocks out more in all 20 rows, by 0.5 (the random row played over days) to 10.3 (handmade, careful), though
the smallest gaps (0.5 to 1.5 points) sit within sampling noise (about 1.5 points per row at 2000 runs), so the matched
mean is the reliable measure.

## Combat consumables

Drugs and injectors (see [Drugs and injectors](consumables.md)) are measured by three `doser` rows, each run on the same
seed as a twin without them, so the only difference is the drugs. The `hm-dose` and `smg-dose` kits are `handmade` and
`smg-5med` plus 2 caffeine pills, 1 smelling salts, 1 fentanyl pill, 2 dream dust, 1 nightmare dust, 1 pure white,
1 black (Synaprest), 1 large purple (Immunivax) and 2 pink injectors. The `doser` bot is `careful` and `doser_p` is
`greedy` (pushing), each with seven drug rules put first. At 4000 runs per row:

| Row (twin) | Twin KO (%) | Doser KO (%) | Twin clear (%) | Doser clear (%) |
|---|---:|---:|---:|---:|
| Sump, handmade, careful (57 vs 3) | 8.1 | 3.7 | 42.1 | 51.7 |
| Foundry, SMG, careful (58 vs 8) | 22.3 | 15.1 | 32.2 | 41.3 |
| Foundry, SMG, pushing (59 vs 18) | 39.6 | 29.0 | 46.5 | 56.5 |

A full kit of drugs keeps 46% to 73% of the twin's knockouts (the target band is 40% to 95%): it helps a lot without
making a night safe. The first tuning pass found the Sump row too safe (2.0% against 8.1%); a painkiller now takes 1
off each enemy blow (was 2), the pink injector's mending heals 4 times (was 6), and the black injector heals 1d6 (was
2d6). No baseline row carries drugs, so every number above this section is unchanged by them.
