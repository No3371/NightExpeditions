# Balance

Percent of runs, from 4000 simulated runs per row (`--runs 4000`; the rows in `sim.json` default to 2000). Each simulated player
brings 8 to 16 rounds: SMG and shotgun 4 ammo items, handmade gun 3, at 4 rounds an item.

| Area and gun | Careful KO | Careful clear | Pushing KO | Pushing clear |
|---|---|---|---|---|
| Sump, SMG | 2 | 92.5 | 2.5 | 97 |
| Sump, handmade | 9 | 42 | 22.5 | 65 |
| Annex, SMG | 17 | 39 | 36 | 52.5 |
| Annex, shotgun | 14 | 45 | 28.5 | 60.5 |
| Annex, handmade | 22.5 | 4 | 51.5 | 5.5 |
| Foundry, SMG | 21.5 | 32.5 | 40.5 | 45 |
| Foundry, shotgun | 18.5 | 39 | 34.5 | 53 |

The melee model moved the rows that fight with the knife. Before it, the simulated combat knife was a d4 +1 (a kit
prop), weaker than the game's d6 +1; now both are d5 +1. The knife-only player in the Sump gains most: careful clears
18% (12% before), pushing 38% with 36% knocked out (25% and 43% before). At 4000 runs, rows with a gun move by under 3 points, and
the rows that never swing the knife (Sump SMG careful, Sump SMG without medicine careful) are unchanged. Those are the
numbers from when the model went in; with running harder when hurt and the raised first-strike and way-home chances
the knife-only player in the Sump now clears 16.5% careful, and pushing 38% with 41% knocked out.

Non-lethal takedowns leave these rows exactly as they were before them: the careful and pushing players carry a knife,
so they never punch or use a gun butt, and a lethal knife blow is never soft.

## Foundry against the Annex

Compare the two areas row by row, not by averaging each area's rows. The Annex has 20 rows, five of them with the
random player (about 78% knocked out) and seven with weak kits (handmade, knife, `pack_baton`; 16 to 59%); before the
Foundry twins the Foundry had 7 rows, one random and no weak kit, so its plain average (36.4% KO) sat below the Annex's
(39.1%) although it knocks out more players in every set-up both areas had. Over the 20 Annex rows and their 20 Foundry
twins, at 4000 runs per row:

| Matched rows | Annex KO | Foundry KO | Annex clear | Foundry clear |
|---|---|---|---|---|
| All 20 pairs | 42.5 | 46.5 | 23.0 | 20.0 |
| The 9 plain pairs (no memory, `days`, `intel` or `game`) | 35.8 | 40.8 | 25.2 | 21.9 |

The Foundry knocks out 4.0 points more and clears 3.0 points less. Per pair it knocks out more in all 20, by 0.5 (the
random row played over days) to 10.3 (handmade, careful), but the smallest gaps, about 0.5 to 1.5 points, are within sampling noise
(about 1.5 points per row at 2000 runs), so "all 20" is not 20 independent wins. The matched mean is the measure: it
was +3.65 at 2000 runs and +3.69 at 4000 with the melee model; before it, +3.9 to +4.1 across the committed seeds at
2000 and 4000 runs and two reseeds of every row. With running harder when hurt and the raised first-strike and
way-home chances it is +4.01 at 4000 runs.
