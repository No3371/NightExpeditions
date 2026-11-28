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
| Sump, SMG | 2.0 | 92.0 | 2.0 | 97.0 |
| Sump, handmade | 8.0 | 42.0 | 24.0 | 64.0 |
| Annex, SMG | 16.5 | 39.0 | 35.5 | 52.5 |
| Annex, shotgun | 14.5 | 46.0 | 29.0 | 60.0 |
| Annex, handmade | 22.5 | 4.0 | 53.5 | 5.5 |
| Foundry, SMG | 21.0 | 32.5 | 40.5 | 45.5 |
| Foundry, shotgun | 20.0 | 38.5 | 32.5 | 54.5 |

With the melee model (see [Melee weapons](melee.md)), the simulated combat knife swings d5 +1 (matching the game). A
knife-only player in the Sump clears 18% careful, and 38% pushing with 41.5% knocked out.
[Non-lethal takedowns](non-lethal.md) do not affect these rows: the careful and pushing kits carry a combat knife, so
they never punch or use a gun butt, and a lethal knife blow is never soft.

## Foundry against the Annex

Compare the two areas row by row rather than averaging an unbalanced mix. Both areas have 20 matched rows — including
five with the random player (about 78% knocked out in the Annex) and seven with weak kits (`handmade`, `knife`,
`pack_baton`; 16% to 61%). Over the 20 Annex rows and their 20 Foundry twins at 4000 runs per row:

| Matched rows | Annex KO (%) | Foundry KO (%) | Annex clear (%) | Foundry clear (%) |
|---|---:|---:|---:|---:|
| All 20 pairs | 43.0 | 46.5 | 22.5 | 19.5 |
| The 9 plain pairs (no memory, `days`, `intel`, or `game`) | 35.8 | 40.3 | 25.3 | 22.0 |

The Foundry knocks out **3.53 percentage points** more (+3.5 in the rounded table) and clears 2.9 points less, passing
the `+3.0 pp` Foundry-over-Annex KO gate enforced by `tools/matched.py` (see [Testing](testing.md#matched-annex-vs-foundry-check-toolsmatchedpy)).
Per pair it knocks out more in 18 of the 20 rows, by 0.5 (the plain random row) to 10.2 (handmade, careful). The two
exceptions, `pack_baton` pushing (-0.2) and the random row with memory and `game` (-1.8), and the smallest gaps sit within
sampling noise (about 1.5 points per row at 2000 runs), so the matched mean is the reliable measure.
