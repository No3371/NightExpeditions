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

Every kit also carries a medium backpack (54 cells), so with its gun and knife in hand it plays a usual load, which
costs nothing (see [Core rules](rules.md#setting-out-and-coming-home)).

| Area and gun | Careful KO (%) | Careful clear (%) | Pushing KO (%) | Pushing clear (%) |
|---|---:|---:|---:|---:|
| Sump, SMG | 2.0 | 90.0 | 2.5 | 97.0 |
| Sump, handmade | 7.5 | 47.5 | 21.0 | 67.0 |
| Annex, SMG | 16.5 | 41.5 | 31.5 | 56.5 |
| Annex, shotgun | 14.5 | 46.0 | 28.0 | 62.5 |
| Annex, handmade | 24.5 | 5.5 | 54.0 | 7.0 |
| Foundry, SMG | 20.5 | 34.0 | 39.0 | 47.0 |
| Foundry, shotgun | 19.0 | 39.5 | 32.5 | 55.5 |

With the melee model (see [Melee weapons](melee.md)), the simulated combat knife swings d5 +1 (matching the game). A
knife-only player in the Sump clears 17% careful, and 38% pushing with 42% knocked out.
[Non-lethal takedowns](non-lethal.md) do not affect these rows: the careful and pushing kits carry a combat knife, so
they never punch or use a gun butt, and a lethal knife blow is never soft.

**Side passages, pushing** (rows `58–60`, the pushing player taking a [side passage](side-passages.md) offered in the
first room of every night): Sump SMG 8.0% knocked out, 90.5% cleared; Annex SMG 61.0% knocked out, 29.2% cleared;
Foundry SMG 73.9% knocked out, 19.3% cleared. Half of these passages are trappers' lures (tally `branch_trap` 0.50 to
0.51) and four in five end at a side-passage boss (`branch_new_boss` 0.80); the trappers are paid off on 2% of
Sump nights, 12% of Annex nights and 9% of Foundry nights (`branch_paid`; the pushing player pays only at half health
or less). Sealed in with no way out but the boss room, the deeper areas knock out far more than pushing on the known
route (31.5% and 39% above).

**How often a side passage is offered:** at least one offer goes up on **12.2%** of nights, the mean of tally
`branch_offered` over the 16 named-player gun-kit rows `3–9`, `12–19` and `22` (11% to 14% per row; 12.2% at the default
2000 runs too). The named players never take one, so these rows stay a like-for-like balance table.

## Foundry against the Annex

Compare the two areas row by row rather than averaging an unbalanced mix. Both areas have 20 matched rows — including
five with the random player (about 78% knocked out in the Annex) and seven with weak kits (`handmade`, `knife`,
`pack_baton`; 17% to 60%). The pinned side passage row `59` is left out (`EXCLUDED` in `tools/matched.py`). Over the 20 Annex rows and their 20 Foundry twins at 4000 runs per row:

| Matched rows | Annex KO (%) | Foundry KO (%) | Annex clear (%) | Foundry clear (%) |
|---|---:|---:|---:|---:|
| All 20 pairs | 42.8 | 46.4 | 24.1 | 20.9 |
| The 9 plain pairs (no memory, `days`, `intel`, or `game`) | 35.8 | 40.5 | 26.9 | 22.7 |

The Foundry knocks out **3.56 percentage points** more (+3.6 in the rounded table) and clears 3.2 points less, passing
the `+3.0 pp` Foundry-over-Annex KO gate enforced by `tools/matched.py` (see [Testing](testing.md#matched-annex-vs-foundry-check-toolsmatchedpy)).
Per pair it knocks out more in 19 of the 20 rows, by 0.3 (random, `[memory,days,game]`) to 8.0 (handmade, careful). The one
exception, `pack_baton` with the finisher (61.5 against 60.4), and the smallest gaps sit within sampling noise (about 1.5 points per row at 2000 runs), so the matched mean is the reliable measure.

## Combat consumables

Drugs and injectors (see [Drugs and injectors](consumables.md)) are measured by three `doser` rows, each run on the same
seed as a twin without them, so the only difference is the drugs. The `hm-dose` and `smg-dose` kits are `handmade` and
`smg-5med` plus 2 caffeine pills, 1 smelling salts, 1 fentanyl pill, 2 dream dust, 1 nightmare dust, 1 pure white,
1 black (Synaprest), 1 large purple (Immunivax) and 2 pink injectors. The `doser` bot is `careful` and `doser_p` is
`greedy` (pushing), each with seven drug rules put first. They save Synaprest for 35% health or less, take Immunivax
when bleeding or at half health or less, and the pink injector at 65% or less. At 4000 runs per row:

| Row (twin) | Twin KO (%) | Doser KO (%) | Twin clear (%) | Doser clear (%) |
|---|---:|---:|---:|---:|
| Sump, handmade, careful (61 vs 3) | 7.6 | 0.4 | 47.7 | 63.8 |
| Foundry, SMG, careful (62 vs 8) | 20.6 | 4.6 | 34.0 | 62.5 |
| Foundry, SMG, pushing (63 vs 18) | 38.9 | 11.3 | 46.9 | 80.0 |

The band goal (a full kit keeps 15% to 95% of the twin's knockouts) is for the two Foundry rows, where the price of a
dose is worth paying. It was 40% to 95% until the healing shots were made to match their prices; it was lowered rather
than weakening the drugs, because a full kit costs about two Foundry nights' finds and should feel like it. The Sump row is a deliberate extreme, not a target: drugs cost far more than a Sump night pays,
so nobody carries a full kit there, and the drugs are not tuned to it.

The Foundry rows now keep 22% (careful) and 29% (pushing), inside the band. The healing shots were made to match their
game prices (see [What the healing shots are worth](consumables.md#what-the-healing-shots-are-worth)): before, the
three of them healed about 19 health between them, less than four bandages, at 76 times a bandage's price. Now the
full kit heals far more, and it costs about 760 credits, roughly two Foundry nights' finds (330 credits a night for
the careful twin). Synaprest's heal to full is enough on its own to take the careful row to the band's edge: with only
that change, and the other two shots as before, it keeps 39%. Keeping the old 40% floor would have taken the healing
shots back down near their old strength, so the floor moved instead. Below 15% a full kit would make a Foundry night
close to safe; that is the line to watch if a shot gets stronger.

Before this pass, with the weaker shots (pink 1d4 then 4 mending heals, Immunivax 1d4, Synaprest 1d6), the same rows
kept 30%, 67% and 72% (Sump 2.5%, Foundry careful 15.1%, Foundry pushing 29.1%). No baseline row carries drugs, so
every number above this section is unchanged by them.

## Plated enemies

Each area has one [plated enemy](melee.md#plated-enemies) that rounds glance off: the Sump's snapping turtle, the
Annex's riot frame and the Foundry's slag scraper. The named players close in on them with the knife (a rule before
their shoot rule; see [Testing](testing.md#special-row-notes)), as someone who reads the "shot-proof" mark would.

**What they changed above.** They can turn up in every area, so every row moved when they came in, for three reasons:

- The fight pools were re-weighted (2 for each regular fight, 1 for the plated one; 20 and 10 since weights went to
  Expedition Framework's default of 10, which kept every odd and every run), so every night draws its fights
  differently.
- A plated enemy takes the place of about one fight in 5 on the first floor and one in 9 to 15 deeper, and it hits
  weakly. Gun rows meet 0.2 to 0.45 of them a night (tally `plated_met`), and with the knife on them they keep the
  rounds a harder fight would have used. Every gun row outside the Sump's SMG rows clears more, by 0.3 to 6.1 points
  (Sump handmade careful 41.6% to 47.7%), and most knock out less, by up to 3.8 (Annex SMG pushing 35.1% to 31.3%).
  The Annex and Foundry handmade rows knock out up to 1.7 points more, and the Sump's SMG rows, near 90% cleared
  already, moved within 1.6 points. The dosers clear 5.5 to 7.3 points more, and the side-passage rows in the Annex
  and Foundry knock out 4.4 and 2.8 points less.
- Knife and baton rows meet fewer of them (0.12 to 0.18 a night, on shorter nights) and fight them as they fight
  anyone, so they moved within 2.2 points; the random rows within 1.6.

The Foundry-over-Annex gap went from +3.88 to +3.56 points: the Foundry's fights are the deadlier, so swapping one for
a plated enemy relieves it more. The scraper hits a little harder than the other two (+2 to hit, against their +0) to
keep the gate (+3.20 at the default 2000 runs).

**Gun against blade.** Rows `65–70` pin every room fight to the area's plated enemy (`memory.ne_sim_foe`; the boss and
events are as usual). On one seed per area, the same gun kit is played by `shooter`, which shoots them, and by `careful`,
which takes the knife to them; a knife-only kit is the third row. At 4000 runs per row:

| Row | Area, kit, player | KO (%) | Clear (%) | Plated met a night | Rounds spent on them | Credits found |
|---|---|---:|---:|---:|---:|---:|
| `65` | Sump, SMG, shoots them | 2.3 | 57.6 | 1.65 | 6.45 | 95 |
| `66` | Sump, SMG, knife on them | 1.3 | 82.7 | 1.45 | 0 | 127 |
| `67` | Sump, knife only | 16.4 | 20.6 | 0.73 | 0 | 22 |
| `68` | Foundry, SMG, shoots them | 9.0 | 15.4 | 1.89 | 10.76 | 142 |
| `69` | Foundry, SMG, knife on them | 10.0 | 40.0 | 1.85 | 0 | 315 |
| `70` | Foundry, knife only | 20.3 | 8.2 | 0.95 | 0 | 23 |

Shooting them costs about 4 rounds a turtle and 6 a scraper, against the kit's 16: the shooter goes home dry, and
clears 25 points less than the same kit with the blade out. With the blade on them, the SMG player clears 83% of
these Sump nights and 40% of these Foundry nights, close to or above the area's ordinary nights (90% and 34%, rows `4`
and `8`), and knocks out less than on ordinary nights (1.3% against 1.9%, 10.0% against 20.6%): a plated enemy costs
time, not health. The Foundry's knife-on-them row knocks out a little more than its shooter twin only because it goes
deeper. A knife-only kit still clears far less than a gun kit, because the boss and the events' fights are as usual;
its knockouts on these nights are no higher than on its ordinary ones (16.4% against 16.0% in the Sump, 20.3% against
23.5% in the Foundry, rows `10` and `43`).

Per hit, an SMG shot (2d6 +3) does about 2.6 to the turtle and the frame and 2.0 to the scraper, and a handmade
pistol 1; a combat knife does its full d5 (3 on average). They carry little: 40% to 50% drop an item, never a module
or credits.

## The Commissary job

[The Commissary job](commissary.md) is measured by two rows with the `smg` kit: `lifter` (`runs[71]`), careful for
this job (hide from the guard, both searches, home after the third room or once seen; the guard can now come in room
2), and `greedy` (`runs[72]`), which pushes all five rooms. At 4000 runs per row (tally means per run; "spotted" is
`run.commissary_spotted`, "fought" is `run.commissary_fought`):

| Row | Cleared | KO | Extracted | Fights | Items | Food credits / run | Credits (drops) | Spotted | Fought | Security / run | Lower / run |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| lifter (71) | 0.0% | 0.0% | 100% | 0.12 | 5.76 | 107 | 1.51 | 0.25 | 0.11 | -0.27 | -0.81 |
| greedy (72) | 99.0% | 0.7% | 99.3% | 0.80 | 9.82 | 182 | 15.83 | 0.46 | 0.46 | -0.69 | -1.61 |

- **Credits:** a shelf find is worth 18.5 credits on average at Commissary prices (6860 / 370, the table's weighted
  price), before the stolen markdown; food credits / run is items × 18.5. So a careful job brings about **107
  credits** of food, and a full one about **182** plus the guards' drops (16 credits). A food stamp (40) is 1 find in
  37: about 0.16 stamps a night careful, 0.27 pushing.
- **Reputation:** per run it is (spotted − fought) × the seen cost (-0.75 security, -3 lower level) plus fought × the
  fought cost (-1.5, -3.5): a fight replaces the seen cost, it does not add to it. Both are booked outright (see
  [The city hears](reputation.md)), before the game's difficulty multipliers. Careful, about one job in four is seen
  and one in nine has a fight (a failed sneak with no bribe money); pushing, close to one in two is seen, and every
  seen night is a fight, because `greedy` ambushes every guard it meets. The game's perks step every 20 points: at
  lower level that is 7 seen or 6 fought jobs (about 25 careful jobs, 12 pushing), at security 27 seen or 14 fought
  (about 74 careful, 29 pushing), so a careless thief notices, but a few bad nights do not lock anything: the ±50
  standing gates are far off. -0.75 security is a loud Annex night and -1.5 the ledger's nightly cap, the most any
  other night costs a faction; -3 and -3.5 lower level are about 1800 and 2100 credits of lower-level trade (the game
  counts that trade at 0.66), inside the game's own one-off changes (-1 to -5). The room-2 guard adds few sightings
  (spotted rose by 0.04 careful and 0.02 pushing); most of the cost comes from the fight rule.
- **Danger:** the job is short and the guards are weak (`hp 10`, 1d6, `bribe 60`): knockouts stay under 1%. Its cost
  is the reputation and the alarm, not health.
- **Neutrality:** the job's shared edits (`find_loot`, `search`) only branch on `run.commissary`, so every row above
  this section, and every digest of rows 0–70, is unchanged ([Testing](testing.md), `matched.py`: 71/71 rows and
  digests identical); rows 71–73 moved with the room-2 guard.

## Carried load

What the player carries moves every get-away check by one step (5%) per tier: −1 under 40 cells, 0 from 40 to 79, +1
from 80 to 99, +2 at 100 or more (see [Core rules](rules.md#setting-out-and-coming-home)). Every kit above plays the
free band (a gun and a blade with a medium backpack, 69 to 76 cells). Rows 74–81 change only the load: each reuses its
twin's seed and items with another backpack (`light`: handmade kit, satchel 18, 33 cells; `heavy`: shotgun kit, large
backpack 72, 94; `laden`: shotgun kit, modular backpack with two first-aid pouches 102, 124; `smg-large`: SMG kit,
large backpack, 94). At 4000 runs per row:

| Row | Load | Cleared | KO | Extracted | Twin | Twin cleared / KO / extracted |
|---|---:|---:|---:|---:|---|---|
| Sump, light, careful (74) | −1 | 48.1% | 7.4% | 92.6% | 3 | 47.7 / 7.6 / 92.4 |
| Foundry, light, careful (75) | −1 | 4.6% | 29.2% | 70.8% | 42 | 4.3 / 32.7 / 67.4 |
| Foundry, light, greedy (76) | −1 | 7.4% | 53.7% | 46.3% | 44 | 6.4 / 56.5 / 43.5 |
| Foundry, heavy, careful (77) | +1 | 39.5% | 19.4% | 80.6% | 9 | 39.5 / 19.1 / 80.9 |
| Foundry, heavy, greedy (78) | +1 | 55.6% | 34.9% | 65.1% | 19 | 55.6 / 32.4 / 67.6 |
| Foundry, laden, greedy (79) | +2 | 56.9% | 35.6% | 64.4% | 19 | 55.6 / 32.4 / 67.6 |

| Commissary row | Load | Cleared | KO | Extracted | Spotted | Fought | Security / run | Lower / run | Twin spotted / fought / security / lower |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| smg-large, lifter (80) | +1 | 0.0% | 0.0% | 100% | 0.31 | 0.14 | -0.34 | -1.00 | 71: 0.25 / 0.11 / -0.27 / -0.81 |
| smg-large, greedy (81) | +1 | 99.1% | 0.6% | 99.4% | 0.52 | 0.52 | -0.78 | -1.82 | 72: 0.46 / 0.46 / -0.69 / -1.61 |

- **Per step:** where getting away is often tried (the Foundry with a weak gun, or pushing), a step moves knockouts
  by 2.5 to 3.5 pp; where it rarely is (Sump careful, Foundry shotgun careful), by under half a point. Clears barely
  move (under 1.5 pp), since a clear is won by fighting, not by running.
- **Light helps a weak gun most:** the handmade kit in the Foundry, careful, goes from 32.7% to 29.2% knocked out
  with a satchel. The sim does not model what fits in a small bag: the light kit carries the handmade kit's ammo and
  bandages, so in the game a satchel also means fewer finds carried home.
- **Heavy is a cost, not a wall:** the heaviest kit, two steps, pushing the Foundry, is knocked out 35.6% of the time
  against 32.4% with a medium backpack, and clears as often (56.9% against 55.6%). Smoke, bribes and talk ignore the
  load, so a heavy kit always keeps a way out.
- **The Commissary:** with a large backpack the job is seen more (spotted 0.25 → 0.31 careful, 0.46 → 0.52 pushing),
  since the guard's hide and the bolt carry the load, and so costs a little more reputation (security and lower level
  per run worked out from spotted and fought as in [The Commissary job](#the-commissary-job)).
- **Neutrality:** every existing kit plays the free band, so rows 0–73 and their digests are unchanged
  ([Testing](testing.md), `matched.py`: 74/74 rows and digests identical).
