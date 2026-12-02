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
| Sump, SMG | 1.5 | 85.5 | 3.0 | 95.5 |
| Sump, handmade | 9.5 | 53.5 | 20.0 | 69.0 |
| Annex, SMG | 19.0 | 36.5 | 32.5 | 53.0 |
| Annex, shotgun | 16.0 | 39.0 | 28.5 | 59.0 |
| Annex, handmade | 26.5 | 5.0 | 53.5 | 8.0 |
| Foundry, SMG | 23.5 | 29.5 | 39.0 | 44.0 |
| Foundry, shotgun | 22.0 | 35.0 | 34.5 | 50.0 |

These include [tight rooms](#tight-rooms), where the simulated players draw the knife (that section has the table
before them).

With the melee model (see [Melee weapons](melee.md)), the simulated combat knife swings d5 +1 (matching the game). A
knife-only player in the Sump clears 19% careful, and 38% pushing with 42% knocked out.
[Non-lethal takedowns](non-lethal.md) do not affect these rows: the careful and pushing kits carry a combat knife, so
they never punch or use a gun butt, and a lethal knife blow is never soft.

**Side passages, pushing** (rows `58–60`, the pushing player taking a [side passage](side-passages.md) offered in the
first room of every night): Sump SMG 9.8% knocked out, 85.8% cleared; Annex SMG 64.5% knocked out, 25.8% cleared;
Foundry SMG 78.1% knocked out, 15.2% cleared. Half of these passages are trappers' lures (tally `branch_trap` 0.50)
and four in five end at a side-passage boss (`branch_new_boss` 0.80); the trappers are paid off on 5% of Sump
nights, 12% of Annex nights and 9% of Foundry nights (`branch_paid`; the pushing player pays only at half health
or less). Sealed in with no way out but the boss room, the deeper areas knock out far more than pushing on the known
route (32% and 39% above).

**How often a side passage is offered:** at least one offer goes up on **11.8%** of nights, the mean of tally
`branch_offered` over the 16 named-player gun-kit rows `3–9`, `12–19` and `22` (10% to 13% per row; about 12% at the
default 2000 runs too). The named players never take one, so these rows stay a like-for-like balance table.

## Deeper finds and credits by floor

A search's find comes from the next table up (a deeper find) at `val.deeper` percent, and credits found pay
`val.haul` percent more (see [What searches find](rules.md#what-searches-find)). The deeper-find chance is
`50 × (room ÷ rooms)²`, rooms being the night's route (5 in the Sump, 6 in the Annex): little on the first floors,
most near the end, half in the boss room. It replaces `50 × (f − 1) / f`, which gave 25% on the second floor already and
flattened from there. Credits keep their curve.

| Room | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---:|---:|---:|---:|---:|---:|
| Sump, was `50 × (f − 1) / f` (%) | 0 | 25 | 33 | 37 | 40 (boss room) | |
| Sump, `50 × (room ÷ 5)²` (%) | 2 | 8 | 18 | 32 | 50 (boss room) | |
| Annex, was `50 × (f − 1) / f` (%) | 0 | 25 | 33 | 37 | 40 | 41 (boss room) |
| Annex, `50 × (room ÷ 6)²` (%) | 1 | 5 | 12 | 22 | 34 | 50 (boss room) |

| Floor | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Credits bonus, `100 × (f − 1) / (f + 1)` (%) | 0 | 33 | 50 | 60 | 66 | 71 | 75 | 77 | 80 | 81 |

- **Why the square:** a deeper find is a reward for going all the way. The first floors barely feel it, and the last
  floor and the boss room carry most of it, so leaving early gives up more than it did when the second floor already
  paid 25%.
- **Why half at the end:** a deeper find is the next area's stock, so its ceiling decides how much of an area's
  character survives depth. Half, even in the boss room, keeps most finds the area's own.
- **Why the route, not the rooms ahead:** past a side passage `run.rooms` counts the passage's hidden length. Dividing by
  it would drop the chance the moment a passage is taken, and the status line's figure would give away the length the
  title hides, so the chance follows the known route (`val.route_rooms`) and holds at 50% past its end.
- **Why credits get their own curve:** money changes no area's character, so credits can climb further (toward double)
  while the table bump stays at half or under. The boss jackpot is an exact figure, outside the curve.

**Deeper finds a night** (tally of a scratch-instrumented copy whose digests are identical to the pack's; mean over the
8 Sump and the 8 Annex named-player rows among `0–22`, 4000 runs per row). The Foundry's table is the top one and the
Commissary's shelves roll their own, so neither ever finds deeper:

| Area | Rolls a night | Before | Now | Share before | Share now |
|---|---:|---:|---:|---:|---:|
| Sump (4 floors) | 4.8 | 1.19 | 0.83 | 24.9% | 17.4% |
| Annex (5 floors) | 4.4 | 1.15 | 0.64 | 26.5% | 14.5% |

The side passage rows lose less, since their long tail sits at 50%: `58` (Sump) 3.32 → 2.86 a night, `59` (Annex)
3.00 → 2.15.

**Outcomes** barely move. Every Sump and Annex digest changed (85 of 144 rows); the Foundry and Commissary rows draw the
same dice and are unchanged. Items a night moved by 0.21 at most. 18 rows moved by more than 1 point cleared or knocked
out and 5 by more than 2, the largest the Annex side passage row (`59`, knocked out 62.9% → 60.5%, cleared 28.9% →
30.8%), the Annex shotgun careful row (`7`, cleared 44.4% → 46.8%) and the Annex SMG pushing twin (`24`, knocked out
31.1% → 33.3%), in both directions and of the size two 4000-run samples differ by. Credits a night move only through
what players do with their finds (row `7` 267 → 275, row `59` 332 → 348, every other credits row above within 7).
The Foundry-over-Annex gap went from +3.20 to **+3.18** points (gate passes).

## Patrols

The Sump's and the Foundry's patrols are no longer hostile by default (see [Patrols](rules.md#patrols)); the Annex's
is unchanged. Before, all three areas met the same hired patrol and the named players always hid from it (DC 8 plus
the load): a pass took 4 off the alarm and now and then left a straggler, a failure was a fight with one of the area's
regular fights. Now:

- **Sump:** the named players let the pump crew by, or hand over smokes for the next room's tip when they carry some.
  No hide and no fight: the crew costs neither health nor alarm, and no longer takes 4 off it either.
- **Foundry:** the named players talk first (DC 10 plus the load), pay the 80-credit toll if that fails and they carry
  it, then stand their ground (a fight with one foundryman) above 60% health, and walk out otherwise. The random
  player picks among all of them, walking out included.
- **`sim.json`:** the new choices join the named players' event rules (`crew_smokes`, `watch_talk` and `watch_pay`
  with the tools; `refuse` with the risky picks above 60% health; `let_pass` and `comply` last) and the `offered`
  list, so each is checked as offered. Only these two patrols offer them, so no other scene plays differently.

Only Sump and Foundry rows moved (56 of 82 digests; every Annex and Commissary row and digest, and every Butcher Hunt
row, is identical). The patrol is one of eight or nine room events in an area's pool, so the rows moved within the
noise of two 4000-run samples: none by more than 2.4 points cleared or knocked out. Over the 22 Sump rows cleared went
57.2% → 57.4% and knocked out 16.6% → 16.6%; over the 34 Foundry rows 27.4% → 27.1% and 39.3% → 39.1%. The largest
moves are three Foundry random-player rows (`2`, `54`, `56`: knocked out 2.1 to 2.4 points less), where the random
player sometimes walks out when asked; a pinned Sump set-piece row (`40`, cleared 57.9% → 60.2%); and the Foundry
`pack_baton` finisher row (`51`, knocked out 61.5% → 59.3%). The Foundry-over-Annex gap went from +3.65 to **+3.27**
points (gate passes): the Foundry's patrol used to open a fight with one of the area's regular fights on a failed
hide, deep-floor ones included; now it opens one only on a refusal, against a single foundryman, and some nights it
ends early.

## Foundry against the Annex

Compare the two areas row by row rather than averaging an unbalanced mix. Both areas have 20 matched rows — including
five with the random player (about 77% knocked out in the Annex) and seven with weak kits (`handmade`, `knife`,
`pack_baton`; 16% to 61%). The pinned side passage row `59` is left out (`EXCLUDED` in `tools/matched.py`). Over the 20 Annex rows and their 20 Foundry twins at 4000 runs per row:

| Matched rows | Annex KO (%) | Foundry KO (%) | Annex clear (%) | Foundry clear (%) |
|---|---:|---:|---:|---:|
| All 20 pairs | 42.8 | 46.0 | 23.9 | 20.7 |
| The 9 plain pairs (no memory, `days`, `intel`, or `game`) | 35.5 | 40.3 | 26.6 | 22.9 |

The Foundry knocks out **3.18 percentage points** more (+3.2 in the rounded table) and clears 3.2 points less, passing
the `+3.0 pp` Foundry-over-Annex KO gate enforced by `tools/matched.py` (see [Testing](testing.md#matched-annex-vs-foundry-check-toolsmatchedpy)).
Per pair it knocks out more in 15 of the 20 rows, by 1.1 (random, `[memory]`) to 8.6 (handmade, careful). The five
exceptions are `pack_baton` with `finisher` (59.3 against 62.2) and four of the five random-player rows (level to 1.2
less), where the random player sometimes walks out when the Foundry's night watch asks it to (see
[Patrols](#patrols)). They and the smallest gaps sit within sampling noise (about 1.5 points per row at 2000 runs), so the matched mean is the reliable measure.
The gap was +3.27 before the night round's camp joined the event pools ([Trade nights: dealing](#trade-nights-dealing)):
the two `intel` pairs (`31/52`, `32/53`) draw other forecast cards since, and their gaps are now +3.1 and +3.8.

## Combat consumables

Drugs and injectors (see [Drugs and injectors](consumables.md)) are measured by three `doser` rows, each run on the same
seed as a twin without them, so the only difference is the drugs. The `hm-dose` and `smg-dose` kits are `handmade` and
`smg-5med` plus 2 caffeine pills, 1 smelling salts, 1 fentanyl pill, 2 dream dust, 1 nightmare dust, 1 pure white,
1 black (Synaprest), 1 large purple (Immunivax) and 2 pink injectors. The `doser` bot is `careful` and `doser_p` is
`greedy` (pushing), each with seven drug rules put first. They save Synaprest for 35% health or less, take Immunivax
when bleeding or at half health or less, and the pink injector at 65% or less. At 4000 runs per row:

| Row (twin) | Twin KO (%) | Doser KO (%) | Twin clear (%) | Doser clear (%) |
|---|---:|---:|---:|---:|
| Sump, handmade, careful (61 vs 3) | 8.7 | 0.6 | 48.3 | 63.3 |
| Foundry, SMG, careful (62 vs 8) | 21.1 | 4.5 | 35.0 | 62.0 |
| Foundry, SMG, pushing (63 vs 18) | 39.1 | 12.6 | 46.9 | 79.0 |

The band goal (a full kit keeps 15% to 95% of the twin's knockouts) is for the two Foundry rows, where the price of a
dose is worth paying. It was 40% to 95% until the healing shots were made to match their prices; it was lowered rather
than weakening the drugs, because a full kit costs about two Foundry nights' finds and should feel like it. The Sump row is a deliberate extreme, not a target: drugs cost far more than a Sump night pays,
so nobody carries a full kit there, and the drugs are not tuned to it.

The Foundry rows now keep 21% (careful) and 32% (pushing), inside the band. The healing shots were made to match their
game prices (see [What the healing shots are worth](consumables.md#what-the-healing-shots-are-worth)): before, the
three of them healed about 19 health between them, less than four bandages, at 76 times a bandage's price. Now the
full kit heals far more, and it costs about 760 credits, roughly two Foundry nights' finds (323 credits a night for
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
| `65` | Sump, SMG, shoots them | 2.4 | 58.5 | 1.62 | 6.38 | 94 |
| `66` | Sump, SMG, knife on them | 1.5 | 84.0 | 1.44 | 0 | 127 |
| `67` | Sump, knife only | 16.4 | 21.2 | 0.76 | 0 | 21 |
| `68` | Foundry, SMG, shoots them | 9.1 | 14.6 | 1.92 | 10.93 | 131 |
| `69` | Foundry, SMG, knife on them | 10.1 | 39.6 | 1.85 | 0 | 297 |
| `70` | Foundry, knife only | 19.4 | 8.1 | 0.93 | 0 | 21 |

Shooting them costs about 4 rounds a turtle and 6 a scraper, against the kit's 16: the shooter goes home dry, and
clears 25 to 25.5 points less than the same kit with the blade out. With the blade on them, the SMG player clears 84% of
these Sump nights and 40% of these Foundry nights, close to or above the area's ordinary nights (91% and 35%, rows `4`
and `8`), and knocks out less than on ordinary nights (1.5% against 1.8%, 10.1% against 21.1%): a plated enemy costs
time, not health. The Foundry's knife-on-them row knocks out about as often as its shooter twin although it goes deeper. A
knife-only kit still clears far less than a gun kit, because the boss and the events' fights are as usual; its
knockouts on these nights are about those of its ordinary ones (16.4% against 15.9% in the Sump, 19.4% against 22.8%
in the Foundry, rows `10` and `43`).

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
| lifter (71) | 0.0% | 0.0% | 100% | 0.12 | 5.76 | 107 | 1.53 | 0.25 | 0.11 | -0.27 | -0.81 |
| greedy (72) | 99.1% | 0.6% | 99.4% | 0.80 | 9.81 | 181 | 13.47 | 0.45 | 0.45 | -0.68 | -1.58 |

- **Credits:** a shelf find is worth 18.5 credits on average at Commissary prices (6860 / 370, the table's weighted
  price), before the stolen markdown; food credits / run is items × 18.5. So a careful job brings about **107
  credits** of food, and a full one about **181** plus the guards' drops (13 credits). A food stamp (40) is 1 find in
  37: about 0.16 stamps a night careful, 0.27 pushing.
- **Reputation:** per run it is (spotted − fought) × the seen cost (-0.75 security, -3 lower level) plus fought × the
  fought cost (-1.5, -3.5): a fight replaces the seen cost, it does not add to it. Both are booked outright (see
  [The city hears](reputation.md)), before the game's difficulty multipliers. Careful, about one job in four is seen
  and one in nine has a fight (a failed sneak with no bribe money); pushing, close to one in two is seen, and every
  seen night is a fight, because `greedy` ambushes every guard it meets. The game's perks step every 20 points: at
  lower level that is 7 seen or 6 fought jobs (about 25 careful jobs, 13 pushing), at security 27 seen or 14 fought
  (about 74 careful, 29 pushing), so a careless thief notices, but a few bad nights do not lock anything: the ±50
  standing gates are far off. -0.75 security is a loud Annex night and -1.5 the ledger's nightly cap, the most any
  other night costs a faction; -3 and -3.5 lower level are about 1800 and 2100 credits of lower-level trade (the game
  counts that trade at 0.66), inside the game's own one-off changes (-1 to -5). The room-2 guard adds few sightings
  (spotted rose by 0.04 careful and 0.02 pushing); most of the cost comes from the fight rule.
- **Danger:** the job is short and the guards are weak (`hp 10`, 1d6, `bribe 60`): knockouts stay under 1%. Its cost
  is the reputation and the alarm, not health.
- **Neutrality:** the job's shared edits (`find_loot`, `search`) only branch on `run.commissary`, so the job left
  every row above this section, and every digest of rows 0–70, unchanged ([Testing](testing.md), `matched.py`: 71/71
  rows and digests identical); rows 71–73 moved with the room-2 guard.

## Per-enemy distance

Each enemy is close or at range on its own, where one flag used to cover the whole fight: a rush closes on the enemy
it is aimed at, a brawler closes on its own, and someone who joins mid-fight arrives at range (see
[Core rules](rules.md#fighting)). Running away is 2 harder while anyone is close, and *Break back to range* counts only
the brawlers that are on you.

Every row's digest changed, because any fight in which enemies differ in distance re-rolls the rest of that night, but
the rows barely moved: no row by more than 2.0 points cleared or knocked out, within the noise of comparing two
4000-run samples (about 2 points a row). The largest moves are the Annex handmade pushing row (`15`, knocked out
54.2% → 52.2%), the Foundry SMG careful `[intel,game]` row (`52`, cleared 39.0% → 37.2%) and the Sump handmade pushing
row (`13`, knocked out 21.1% → 22.6%); the knife rows (`10`, `11`, `20`, `21`, `43`, `45`, `67`, `70`) moved −1.4
to +0.7 knocked out. The Foundry-over-Annex gap went from +3.56 to **+3.72** points (gate passes). So little moves
because the simulated players shoot first and swing only when dry, never fall back, and most fights are one enemy or
open with everyone close (an ambush): distance splits only when a brawler charges while another enemy stays back, or
someone joins. A player who rushes the shooter and leaves the brute at range plays a fight the sim does not.

| Row | Base cleared / KO (%) | Now cleared / KO (%) |
|---|---|---|
| Sump, handmade, careful (3) | 47.7 / 7.6 | 47.4 / 8.1 |
| Sump, SMG, careful (4) | 90.1 / 1.9 | 90.3 / 2.0 |
| Annex, handmade, careful (5) | 5.5 / 24.7 | 5.4 / 24.6 |
| Annex, SMG, careful (6) | 41.4 / 16.3 | 40.3 / 16.6 |
| Annex, shotgun, careful (7) | 46.2 / 14.4 | 45.5 / 14.1 |
| Foundry, SMG, careful (8) | 34.0 / 20.6 | 35.2 / 21.0 |
| Foundry, shotgun, careful (9) | 39.5 / 19.1 | 39.8 / 18.0 |
| Sump, handmade, pushing (13) | 67.1 / 21.1 | 66.1 / 22.6 |
| Sump, SMG, pushing (14) | 96.8 / 2.7 | 96.7 / 2.7 |
| Annex, handmade, pushing (15) | 7.1 / 54.2 | 7.6 / 52.2 |
| Annex, SMG, pushing (16) | 56.4 / 31.3 | 56.9 / 31.2 |
| Annex, shotgun, pushing (17) | 62.3 / 28.0 | 61.7 / 27.7 |
| Foundry, SMG, pushing (18) | 46.9 / 38.9 | 45.8 / 40.1 |
| Foundry, shotgun, pushing (19) | 55.6 / 32.4 | 54.8 / 33.5 |

## Carried load

What the player carries moves every get-away check by one step (5%) per tier: −1 under 40 cells, 0 from 40 to 79, +1
from 80 to 99, +2 at 100 or more (see [Core rules](rules.md#setting-out-and-coming-home)). Every kit above plays the
free band (a gun and a blade with a medium backpack, 69 to 76 cells). Rows 74–81 change only the load: each reuses its
twin's seed and items with another backpack (`light`: handmade kit, satchel 18, 33 cells; `heavy`: shotgun kit, large
backpack 72, 94; `laden`: shotgun kit, modular backpack with two first-aid pouches 102, 124; `smg-large`: SMG kit,
large backpack, 94). At 4000 runs per row:

| Row | Load | Cleared | KO | Extracted | Twin | Twin cleared / KO / extracted |
|---|---:|---:|---:|---:|---|---|
| Sump, light, careful (74) | −1 | 48.0% | 8.7% | 91.3% | 3 | 48.3 / 8.7 / 91.3 |
| Foundry, light, careful (75) | −1 | 4.3% | 29.8% | 70.2% | 42 | 4.4 / 32.8 / 67.2 |
| Foundry, light, greedy (76) | −1 | 6.2% | 52.9% | 47.1% | 44 | 6.4 / 57.1 / 42.9 |
| Foundry, heavy, careful (77) | +1 | 39.4% | 20.4% | 79.6% | 9 | 39.8 / 17.9 / 82.1 |
| Foundry, heavy, greedy (78) | +1 | 55.5% | 34.6% | 65.4% | 19 | 55.4 / 33.7 / 66.3 |
| Foundry, laden, greedy (79) | +2 | 55.3% | 37.1% | 62.9% | 19 | 55.4 / 33.7 / 66.3 |

| Commissary row | Load | Cleared | KO | Extracted | Spotted | Fought | Security / run | Lower / run | Twin spotted / fought / security / lower |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| smg-large, lifter (80) | +1 | 0.0% | 0.0% | 100% | 0.32 | 0.14 | -0.35 | -1.03 | 71: 0.25 / 0.11 / -0.27 / -0.81 |
| smg-large, greedy (81) | +1 | 99.0% | 0.7% | 99.3% | 0.52 | 0.52 | -0.78 | -1.82 | 72: 0.45 / 0.45 / -0.68 / -1.58 |

- **Per step:** where getting away is often tried (the Foundry with a weak gun, or pushing), a step moves knockouts
  by about 1 to 4 pp (Foundry handmade pushing 57.1% → 52.9% one step lighter; Foundry shotgun pushing 33.7% →
  34.6% one step heavier, 37.1% two); in the Sump careful, not at all (8.7% both). Clears barely move (under 2 pp),
  since a clear is won by fighting, not by running. Two 4000-run rows differ by about 2 pp from noise alone, so single
  rows (the Foundry shotgun careful +2.5 for one step, the handmade careful −3.0) read as direction, not size.
- **Light helps a weak gun most:** the handmade kit in the Foundry goes from 57.1% to 52.9% knocked out pushing with a
  satchel (32.8% to 29.8% careful). The sim does not model what fits in a small bag: the light kit carries the
  handmade kit's ammo and bandages, so in the game a satchel also means fewer finds carried home.
- **Heavy is a cost, not a wall:** the heaviest kit, two steps, pushing the Foundry, is knocked out 37.1% of the time
  against 33.7% with a medium backpack, and clears as often (55.3% against 55.4%). Smoke, bribes and talk ignore the
  load, so a heavy kit always keeps a way out.
- **The Commissary:** with a large backpack the job is seen more (spotted 0.25 → 0.32 careful, 0.45 → 0.52 pushing),
  since the guard's hide and the bolt carry the load, and so costs a little more reputation (security and lower level
  per run worked out from spotted and fought as in [The Commissary job](#the-commissary-job)).
- **Neutrality:** every existing kit plays the free band, so the load changed none of rows 0–73 or their digests when
  it came in ([Testing](testing.md), `matched.py`: 74/74 rows and digests identical). The rows' numbers here are the
  current run's; distance moved them by up to 2.0 pp ([Per-enemy distance](#per-enemy-distance)).

## Trade kits

Rows 82–98 play the game's other starts with their [trade tools](rules.md#trade-tools) (kits and their facts in
[Testing](testing.md)): `water` (kitchen knife, 3 bottled water, 10 test strips), `ranch` (kitchen cleaver, 6
nutrifruit, a marking pen, 2 rats), `chem` (kitchen knife, chem scanner, 2 bottled water, a coffee bean), `fence`
(heavy handmade pistol with 2 rounds, the security, medical and engineering cards), `farm` (kitchen knife, 2 small
water rations, 2 of each seed) and `chem-dust` (`chem` plus 2 dream dust). Each also carries 3 bandages and a medium
backpack, and shares its seed with a knife row and a handmade row. At 4000 runs per row (cleared / knocked out /
extracted, %):

| Row | Cleared | KO | Extracted | Knife twin | Handmade twin |
|---|---:|---:|---:|---|---|
| Sump, water, careful (82) | 16.0 | 15.7 | 84.3 | 10: 18.4 / 15.9 | 3: 48.3 / 8.7 |
| Sump, ranch, careful (83) | 25.2 | 15.8 | 84.3 | 10 | 3 |
| Sump, chem, careful (84) | 14.5 | 15.3 | 84.7 | 10 | 3 |
| Sump, fence, careful (85) | 13.6 | 2.4 | 97.6 | 10 | 3 |
| Sump, farm, careful (86) | 15.9 | 15.7 | 84.3 | 10 | 3 |
| Sump, chem-dust, careful (97) | 14.5 | 15.3 | 84.7 | 10 | 3 |
| Sump, water, greedy (87) | 33.9 | 44.4 | 55.6 | 20: 37.7 / 41.0 | 13: 65.4 / 22.9 |
| Sump, ranch, greedy (88) | 49.8 | 33.3 | 66.7 | 20 | 13 |
| Sump, chem, greedy (89) | 35.2 | 43.2 | 56.8 | 20 | 13 |
| Sump, fence, greedy (90) | 59.7 | 24.2 | 75.8 | 20 | 13 |
| Sump, farm, greedy (91) | 33.4 | 44.8 | 55.3 | 20 | 13 |
| Foundry, water, careful (92) | 4.8 | 23.3 | 76.7 | 43: 4.3 / 22.8 | 42: 4.4 / 32.8 |
| Foundry, ranch, careful (93) | 7.1 | 21.3 | 78.7 | 43 | 42 |
| Foundry, chem, careful (94) | 4.4 | 24.4 | 75.7 | 43 | 42 |
| Foundry, fence, careful (95) | 3.3 | 21.0 | 79.0 | 43 | 42 |
| Foundry, farm, careful (96) | 4.2 | 23.1 | 76.9 | 43 | 42 |
| Foundry, chem-dust, careful (98) | 4.4 | 24.4 | 75.7 | 43 | 42 |

- **The tools alone leave a knife a knife:** in the Sump the knife-armed trades clear 14.5% to 25.2% careful with
  about 15% knocked out, against the handmade pistol's 48.3% / 8.7%. The keys open rooms (a quiet vent, a labelled
  vial, a gift for a stranger) but do not win fights.
- **The rancher gains most** (25.2% careful clear against the knife's 18.4%), and not from one tool: the cleaver
  (its facts estimated, see [Testing](testing.md)) gives about +4 pp alone, and nutrifruit as food and the rats as
  decoys about +2 to 4 each, overlapping (Sump careful isolation runs, seed 999).
- **The fence stays out of trouble:** 2 rounds and no blade keep it out of fights it cannot finish (2.4% knocked out
  careful) and out of the boss room (13.6% cleared).
- **The Foundry:** all five survive like the knife (21% to 24% knocked out careful) and clear under 8%.
- **Dream dust:** the `careful` player never takes a dose, so `chem-dust` plays exactly as `chem` (rows 97 and 98 equal
  84 and 94: the same outcomes and tallies; only the digests differ). It is the base for rows that read the dose.
- **The target:** a trade kit in the Sump, played careful, should land near the handmade pistol (47.5% cleared, about
  8% knocked out), and deeper survive like a gun but clear less. After the tools alone no trade kit reaches its
  handmade twin's ceiling, nor that floor; the target is judged once the trade's eye and dealing are in too.

## The trade eye

Rows 99–111 play the [trades](rules.md#trades) that read the room. Each twin is a [trade kit](#trade-kits) row on the
same seed with the trade's start pinned (`"game": { "start.chemist": 1 }`), so only the trade differs. Row 110 is the
`chem-guide` kit (`chem-dust` plus a chemistry guide, no start) and row 111 the `ranch` Sump careful row with the
rancher's network upgrade in place of the start: each matches its start twin exactly (18.3 / 16.3 and 27.9 / 15.0), so
the book and the upgrade make the same trade as the start. At 4000 runs per row (cleared / knocked out, %):

| Twin (base) | Base | Twin | Difference |
|---|---:|---:|---:|
| Sump, water merchant, careful (99, base 82) | 16.0 / 15.7 | 15.7 / 15.8 | -0.3 / +0.1 |
| Sump, rancher, careful (100, base 83) | 25.2 / 15.8 | 27.9 / 15.0 | +2.7 / -0.8 |
| Sump, chemist, careful (101, base 84) | 14.5 / 15.3 | 16.4 / 15.3 | +1.9 / 0.0 |
| Sump, chemist with dust, careful (108, base 97) | 14.5 / 15.3 | 18.3 / 16.3 | +3.8 / +1.0 |
| Sump, water merchant, greedy (102, base 87) | 33.9 / 44.4 | 33.4 / 44.1 | -0.5 / -0.3 |
| Sump, rancher, greedy (103, base 88) | 49.8 / 33.3 | 50.2 / 33.4 | +0.4 / +0.1 |
| Sump, chemist, greedy (104, base 89) | 35.2 / 43.2 | 34.9 / 43.1 | -0.3 / -0.1 |
| Foundry, water merchant, careful (105, base 92) | 4.8 / 23.3 | 4.8 / 23.3 | 0.0 / 0.0 |
| Foundry, rancher, careful (106, base 93) | 7.1 / 21.3 | 7.4 / 21.4 | +0.3 / +0.1 |
| Foundry, chemist, careful (107, base 94) | 4.4 / 24.4 | 4.7 / 23.1 | +0.3 / -1.3 |
| Foundry, chemist with dust, careful (109, base 98) | 4.4 / 24.4 | 5.4 / 23.7 | +1.0 / -0.7 |

Beside them: Sump careful knife (`runs[10]`) 18.4 / 15.9, handmade (`runs[3]`) 48.3 / 8.7, SMG (`runs[4]`) 90.8 / 1.8;
Foundry careful `smg-5med` (`runs[8]`) 35.0 / 21.1, handmade (`runs[42]`) 4.4 / 32.8, knife (`runs[43]`) 4.3 / 22.8.

- **Small, and never a cost:** a twin plays its seed's first runs as its base row does, then the first edge changes a
  draw and every later run is on other dice, so each pair differs by about a point either way from that alone. The
  rows where the twin was knocked out more in an earlier run (water merchant and rancher greedy, +0.8 and +1.1; now -0.3 and +0.1) were run again on three to
  nine more seeds at 8000 runs: the twin's KO comes out at or under its base (rancher greedy 33.3 against 33.6, water
  merchant careful 15.72 against 15.70).
- **Chemist:** the eye alone is worth little to the `careful` and `greedy` players: the `chem` kit's scanner already
  tests the cooler's vials (the bots press `test` before `stim`), and they wash with the kit's water before they wade.
  Dream dust in the bag is what pays: 0.25 doses given a night in the Sump, 0.17 in the Foundry, +3.8 and +1.0 pp cleared
  and +1.0 and -0.7 pp knocked out.
- **Rancher:** the bots feed animals before anything else and `ranch` carries 6 nutrifruit, so the sneak bonus is seldom
  rolled; the rows mostly measure the first strike that never comes (about 1 eye line a night in the Sump).
- **Water merchant:** the bots wash with his bottles before they wade, and the hazards he reads hurt rather than kill,
  so his edges barely show.
- **The band:** every twin stays under its area's SMG ceiling (Sump twins knocked out at least 15.0%, against 1.8%;
  Foundry twins at least 21.4%, against 21.1%, and cleared under 8%, against 35.0%), so nothing is held back. The floor
  is far off: the Sump careful twins clear 16% to 28% with 15% to 16% knocked out, against the handmade pistol's 48.3 /
  8.7. The trade eye gives a trade its rooms, not its night; dealing and the trades' finds come next.

### The other six trades

Rows 121–130 play the other six the same way (`trade_aquafarmer`, `trade_hydroponic_farmer`, `trade_fence`,
`trade_apprentice`, `trade_rock_bottom`, `trade_gunsmith`): twins of a base row on its seed with the start pinned. Row 130 is the
knife Sump careful row with the aquafarmer's network upgrade (Aquaculture) in place of the start and matches its start
twin (121) exactly, 18.6 / 16.2. At 4000 runs per row (cleared / knocked out, %):

| Twin (base) | Base | Twin | Difference |
|---|---:|---:|---:|
| Sump, aquafarmer, knife careful (121, base 10) | 18.4 / 15.9 | 18.6 / 16.2 | +0.2 / +0.3 |
| Sump, apprentice, knife careful (122, base 10) | 18.4 / 15.9 | 18.4 / 15.9 | 0.0 / 0.0 |
| Sump, rock bottom, knife careful (123, base 10) | 18.4 / 15.9 | 19.2 / 15.4 | +0.8 / -0.5 |
| Sump, hydroponic farmer, careful (124, base 86) | 15.9 / 15.7 | 15.9 / 15.7 | 0.0 / 0.0 |
| Foundry, hydroponic farmer, careful (125, base 96) | 4.2 / 23.1 | 4.4 / 22.8 | +0.2 / -0.3 |
| Sump, fence, careful (126, base 85) | 13.6 / 2.4 | 13.5 / 2.4 | -0.1 / 0.0 |
| Foundry, fence, careful (127, base 95) | 3.3 / 21.0 | 3.2 / 20.4 | -0.1 / -0.6 |
| Sump, gunsmith, handmade careful (128, base 3) | 48.3 / 8.7 | 48.3 / 8.7 | 0.0 / 0.0 |
| Foundry, gunsmith, `smg-5med` careful (129, base 8) | 35.0 / 21.1 | 35.0 / 21.1 | 0.0 / 0.0 |

- **Gunsmith:** the count of guns is a line and nothing else, so both twins play as their base rows exactly.
- **Apprentice:** the `knife` kit carries no food or seeds and no bot gives medicine, and no row meets deserters at
  security 50 or more, so the 2 easier gifts and talk are never rolled; only the line shows (0.05 a night).
- **Hydroponic farmer:** in the Sump she has only the tainted-water line, so the Sump twin is its base; in the Foundry
  the vent and the hazard bonus clear a little more and knock out a little less.
- **Aquafarmer and rock bottom:** the twins knocked out a little more than their base in an earlier run were run again on seeds
  5101–5103 at 8000 runs: knife base 15.50, aquafarmer 15.27, rock bottom 15.70 (within one standard error, about 0.3).
  Seed divergence, not an edge that hurts. Rock bottom clears the most of the six (+0.8): Sump crews never strike first.
- **The band:** every Sump twin knocks out at least 2.4% (SMG careful `runs[4]` 1.8%) and clears under 90.8%; every
  Foundry twin clears under 35.0% (`runs[8]`), and all but one knock out at least 21.1%. The exception is the fence's
  Foundry twin (127, 20.4%). Accepted: the fence's Foundry base row (95) is already at 21.0% with no trade; on seeds
  5101–5103 at 8000 runs the base and twin are 20.2% and 20.1%, so the fence's eye moves the Foundry KO by about 0.1
  pp; and the fence clears 3% against the SMG's 35%: its low KO comes from going home early on two rounds, not from
  being safer than a gun, which is what the ceiling guards. Odds of three quarters instead of half for the locker's
  owner were tried and moved the Foundry twin only to 20.6%, inside noise, so the owner stays half as likely. The floor
  is still far off: the Sump careful twins clear 13% to 19% (the gunsmith's handmade row aside) against the handmade
  pistol's 48.3 / 8.7.

Rows 0–98 and their digests are unchanged by the trade eye, and so are the lockdown rows 112–120.

## Lockdowns

A [Precinct inquiry](lockdowns.md) starts on a night that kills one of the Precinct's people in Annex Nine or the
Commissary. Tally `inquiry` is the share of nights that started one, at 4000 runs per row:

| Row | Careful | Pushing |
|---|---:|---:|
| Annex, handmade (5, 15) | 13% | 13% |
| Annex, `smg-5med` (6, 16) | 32% | 32% |
| Annex, shotgun (7, 17) | 30% | 31% |
| Annex, knife (11, 21) | 1% | 1% |
| Annex, `pack_baton` (28, 29) | 0% | 0% |
| Annex, `pack_baton` finisher (30) | 2% | |
| Annex, random bot (1) | 2% | |
| Commissary, `smg` (71, 72) | 11% | 45% |
| Commissary, `smg-large` (80, 81) | 14% | 51% |

- **How often the Annex is shut:** an armed careful player who kills shuts it on about one Annex night in three, and
  each inquiry holds it 2 days at standing 0; one who takes the Annex whenever it is open gets it about 3 days in 5
  (1 / (1 + 0.32 × 2)), a handmade player about 4 in 5. Non-lethal play never starts one (0 of 8000 `pack_baton`
  careful and pushing nights); a finisher who puts down the people he knocked out does, now and then.
- **By standing:** rows 112–114 play 300 Annex nights in a row with `smg-5med` careful and the lock carried, from
  security 80, 0 and -80. At their own count the Annex was shut on 92, 131 and 176 of the 300 nights, so a good name
  shortens the cost and a bad one lengthens it. Standing drifts down over the rows (loud nights cost security), so the
  80 row spends its later nights near the middle.
- **The Commissary:** a pushing job ambushes every guard it meets, so about one in two starts an inquiry; careful, about
  one in nine. The lock shows only when the thief books a night inside it.
- **The cordon card:** rows 117 and 118 are the Foundry with `intel` on one seed, with and without a stored Annex
  inquiry: 37.4 / 21.4 against 42.0 / 21.0 (cleared / knocked out, %). The card is a city card, so on its days it comes
  before the room tips and, three cards being the most, pushes one out; its peddler doesn't make up for the lost tip.
  Information only: the card shows only while an inquiry runs.
- **Neutrality:** the inquiry is written at the end of a night and draws no dice, and no existing row reads a lock in
  play, so every table row above is unchanged and the matched gate held at +3.27 pp (+3.20 since the night round's
  camp, [below](#trade-nights-dealing), moved the `intel` rows; +3.18 since the deeper-find change). Sump and Foundry digests are
  unchanged; Annex and Commissary rows whose nights kill the Precinct's people move, because their memory gains
  `lockdown.ne_annex` or `lockdown.ne_commissary` and their night log the inquiry's line. With those two writes taken
  out, every digest of rows 0–111 is identical.

## Trade nights: dealing

Rows 131–142 play [Dealing](rules.md#dealing) with the `trader` bot (`careful` plus Deal or Buy them out in a
standoff, Sell at the night round's camp, and the black lamp when carried); row 143 is the Annex fence with no dealing,
the reference for row 138; rows 144–146 are the fence trader rows with the fence start's two black lamps. Deal and the
camp open the buyers' counter: ef-sim prices each item at its `stock_price` (`bridge.trade.value_stat`), a trade's own
goods at 150%, and sells every unit the counter takes, dearest first, while the purse covers it. A real player may put
down less; the sim measures the largest stake. A failed Deal keeps the goods with the buyers and takes back what they
paid. At 4000 runs per row (cleared / knocked out, %; Deals, units sold, credits from dealing, buy-outs and lamp calls
per night):

| Row | Cleared / KO | Deals | Units | Credits | Buy-outs | Lamp calls | Same kit, no dealing |
|---|---:|---:|---:|---:|---:|---:|---|
| Sump, water merchant (131) | 17.6 / 15.9 | 0.42 | 0.42 | 7.60 | | | 99: 15.7 / 15.8 |
| Sump, `chem-dust`, no trade (132) | 17.4 / 15.7 | 0.40 | 0.40 | 7.21 | | | 97: 14.5 / 15.3 |
| Sump, chemist (133) | 17.2 / 16.2 | 0.16 | 0.16 | 4.23 | | | 108: 18.3 / 16.3 |
| Sump, rancher, `ranch-meat` (134) | 27.9 / 15.0 | 0.41 | 0.41 | 7.37 | | | 100: 27.9 / 15.0 (`ranch`) |
| Sump, fence (135) | 25.4 / 3.1 | | | | 0.44 | | 126: 13.5 / 2.4 |
| Annex, water merchant (136) | 5.9 / 16.5 | 0.38 | 1.13 | 20.34 | | | |
| Annex, chemist (137) | 6.5 / 17.2 | 0.37 | 0.74 | 20.05 | | | |
| Annex, fence (138) | 6.5 / 15.0 | | | | 0.51 | | 143: 2.3 / 13.0 |
| Foundry, water merchant (139) | 5.4 / 23.0 | 0.28 | 0.83 | 14.91 | | | 105: 4.8 / 23.3 |
| Foundry, chemist (140) | 5.1 / 22.4 | 0.28 | 0.55 | 14.88 | | | 109: 5.4 / 23.7 |
| Foundry, fence (141) | 5.8 / 21.5 | | | | 0.30 | | 127: 3.2 / 20.4 |
| Sump, water merchant, carried (142) | 16.7 / 16.4 | 0.46 | 0.55 | 14.11 | | | |
| Sump, fence, black lamp (144) | 24.8 / 2.8 | | | | 0.47 | 0.39 | 135: 25.4 / 3.1 (no lamp) |
| Annex, fence, black lamp (145) | 5.9 / 15.2 | | | | 0.51 | 0.41 | 138: 6.5 / 15.0 (no lamp) |
| Foundry, fence, black lamp (146) | 5.6 / 23.1 | | | | 0.29 | 0.41 | 141: 5.8 / 21.5 (no lamp) |

- **What Deal is worth:** a Deal every two or three nights. In the Sump a scav's purse of 20 takes one unit at a time
  (4 to 8 credits a night); deeper, the Annex's and the Foundry's purses take two or three units a Deal, 15 to 20
  credits a night, against 6 to 12 when Deal sold one unit. The chemist in the Sump deals less (0.16 a night, from
  0.41): her dust at 150% (about 40) no longer fits a scav's purse, and Deal is offered only when a unit fits at its
  counter price, where the one-unit Deal capped the pay at the purse. Against the same kit without it, Deal adds 0 to 3
  points cleared and up to 0.5 knocked out (water 15.7 / 15.8 → 17.6 / 15.9).
- **The carried row (142):** the water merchant in the Sump with memory kept from night to night, the one row where
  regulars, orders and the camp's sales happen: 0.04 camp sales a night and 0.21 orders filled, 14.11 credits a night
  from dealing in all. `round_sales` counts counters that sold at the camp, not units (`deal_units` counts units, the
  camp's and the Deals'); it read 0.13 a night when the camp sold one unit a press. Rows 131–141 sell nothing at the
  camp and fill no order (both 0.00): a sale eases nothing on its own night.
- **Buy them out (fence rows):** 0.30 to 0.51 a night, each booking +0.25 to the black market (`run.rep_paid`, as a
  bribe does). Against the fence with no dealing it raises knocked out (Sump +0.7, Annex +2.0, Foundry +1.1) and
  cleared (+11.9, +4.2, +2.6): the drop rolls bring rounds, so the two-round fence goes deeper.
- **The black lamp (rows 144–146):** lit once a night (alarm +1), it calls sellers 0.39 to 0.41 times a night, the 40%
  of a black-market standing of 0. Against the same fence trader without lamps, knocked out moves −0.3, +0.2 and +1.6
  and cleared −0.6, −0.6 and −0.2: the alarm costs a little, the sellers' goods are a purchase (the sim's stand-in
  spends up to 29 credits), not a safety gain.
- **The ceiling** (a trader is never safer than a gun): each Deal row knocks out at least its area's SMG careful row
  (Sump 4: 90.8 / 1.8, Annex 6: 40.4 / 15.5, Foundry 8: 35.0 / 21.1) and clears no more; a Sump Deal row also clears at
  most the handmade careful row's 48.3 + 10 and knocks out at least its 8.7 − 3.0. All nine hold. The fence rows are
  judged on knocked out only, against the fence kit's own no-dealing row (126, 143, 127): the fence sits under the SMG
  and handmade bounds before any dealing (its two rounds send it home early: 2.4% knocked out in the Sump, 13.0% in the
  Annex), so those bounds would measure the kit, not Buy them out. Buy them out must not make the fence safer than the
  fence without it, and it does not; how much more it clears is left free. All six hold (lamp rows included), and each
  lamp row knocks out at least its fence trader row less 1.0. No tuning was needed (Deal's DC, the regulars' DC and a
  cap of two Deals a night are kept for a ceiling that fails).
- **The floor** (the target: a Sump trader near the handmade pistol, at most 11.7 knocked out and at least 38.3
  cleared; deeper, knocked out within the SMG's + 10): Annex and Foundry Deal rows meet it (17.2 at most against 25.5,
  23.0 against 31.1) while clearing about 6%. The Sump misses it: 16.7% to 27.9% cleared with 15.0% to 16.4% knocked
  out, about the knife's 18.4 / 15.9. The trades give a trader rooms and some money, not the handmade pistol's night;
  the gap is a weapon gap. Accepted as it stands: closing it is left to what a trader's night can earn, not to an
  easier Deal, which stays at a bribe's odds.
- **Rows that existed before:** the counter moves only the rows that deal with stock (131–134, 136, 137, 139, 140,
  142); rows 0–130 and 143 and the fence trader rows 135, 138 and 141 are byte for byte the same, and so is every
  ButcherHunt digest. The matched gate stays +3.18 pp at 4000 runs (+2.94 at `sim.json`'s 2000).
  When dealing came in, the camp joined the Sump, Annex and Foundry event pools, and the forecast's rooms card picks
  from that pool by position, so rows 31–34, 52, 53, 57, 64 and 117–120 drew other cards; a row with no sale never has
  regulars, so a forecast camp there is met closed.

## Tight rooms

Some rooms are [tight](melee.md#tight-rooms): everyone is close, nobody backs off or takes cover, aim stops at +3, a
long gun is 2 harder to hit with and a long blade 1, an unsuppressed shot is 2 alarm, and running pays the load twice.
The pack decides each room's `tight` one room ahead (Expedition Framework's room traits) at the area's chance, and
`heard_tight`, what the player is told, 75 times in 100 when it is tight and 10 when it is not:

| Area | Tight | Told when tight | Told when open | A warning is right |
|---|---:|---:|---:|---:|
| Sump | 25% | 75% | 10% | 71% |
| Annex Nine, the Foundry | 15% | 75% | 10% | 57% |
| Commissary stock aisles | 35% | 75% | 10% | 80% |

The boss room and the Commissary's shop floor are never tight. The Annex and the Foundry share one chance so the
Foundry-over-Annex gap holds: it went from +3.18 to **+3.65** points at 4000 runs per row (gate passes; +2.94 to +3.81 at
`sim.json`'s 2000). Every digest changed: the decision draws dice in each room.

The simulated players (all but `shooter`) swing a blade in hand whenever the room is tight, as they do at a plated
enemy, and a gun-only kit keeps shooting. That is what the table shows: a gun kit with a knife gives up its SMG or
shotgun in one fight in six to eight (tally `tight_fights` 0.33 to 0.46 of 2.5 to 3.2 fights a night), and clears
drop by up to 8 points, most with the shotgun, while knockouts move by up to 4.3. The handmade pistol, which tight rooms leave
alone, clears more in the Sump (48.3% → 53.4% careful), and the knife rows barely move (within ±2). A player who keeps
shooting a pistol, or turns back on the warning, does better than these rows. At 4000 runs per row:

| Row | Base cleared / KO (%) | Now cleared / KO (%) |
|---|---|---|
| Sump, handmade, careful (3) | 48.3 / 8.7 | 53.4 / 9.5 |
| Sump, SMG, careful (4) | 90.8 / 1.8 | 85.5 / 1.5 |
| Annex, handmade, careful (5) | 4.8 / 24.2 | 5.2 / 26.5 |
| Annex, SMG, careful (6) | 40.4 / 15.5 | 36.7 / 18.9 |
| Annex, shotgun, careful (7) | 46.8 / 14.1 | 38.9 / 16.2 |
| Foundry, SMG, careful (8) | 35.0 / 21.1 | 29.7 / 23.4 |
| Foundry, shotgun, careful (9) | 39.8 / 17.9 | 35.1 / 22.2 |
| Sump, knife, careful (10) | 18.4 / 15.9 | 18.8 / 15.6 |
| Sump, handmade, pushing (13) | 65.4 / 22.9 | 69.1 / 20.2 |
| Sump, SMG, pushing (14) | 96.4 / 2.7 | 95.3 / 3.1 |
| Annex, handmade, pushing (15) | 7.2 / 53.3 | 8.2 / 53.5 |
| Annex, SMG, pushing (16) | 55.0 / 32.4 | 53.1 / 32.7 |
| Annex, shotgun, pushing (17) | 62.7 / 26.8 | 59.2 / 28.4 |
| Foundry, SMG, pushing (18) | 46.9 / 39.1 | 43.9 / 39.0 |
| Foundry, shotgun, pushing (19) | 55.4 / 33.7 | 50.0 / 34.5 |
| Sump, knife, pushing (20) | 37.7 / 41.0 | 38.0 / 42.1 |

Side passages run deeper through rooms the pack decides, tight ones among them: rows 58–60 knock out 1.5 to 4.4 points
more than before (Sump 8.3 → 9.8, Annex 60.5 → 64.5, Foundry 73.7 → 78.1).

**Every room tight** (rows 147–155 pin `tight` to 1, so every room the pack decides is tight; the boss room stays open):

| Row | Cleared | KO | Fights | Tight fights | Tight swings | Heard ahead | Plated met | Compare |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| Sump, SMG, careful (147) | 70.0% | 2.6% | 2.40 | 1.70 | 6.67 | 2.74 | 0.25 | 4: 85.5 / 1.5 |
| Sump, handmade, careful (148) | 58.3% | 10.4% | 2.40 | 1.72 | 6.69 | 2.72 | 0.23 | 3: 53.4 / 9.5 |
| Sump, knife, careful (149) | 17.6% | 15.3% | 1.73 | 1.08 | 3.72 | 2.29 | 0.13 | 10: 18.8 / 15.6 |
| Foundry, SMG, careful (150) | 11.9% | 34.1% | 1.66 | 1.52 | 9.59 | 2.53 | 0.23 | 8: 29.7 / 23.4 |
| Foundry, knife, careful (151) | 4.5% | 22.7% | 1.32 | 1.06 | 4.14 | 2.15 | 0.13 | 43: 4.3 / 22.7 |
| Sump, SMG, careful, plated (152) | 80.2% | 1.6% | 2.54 | 1.73 | 6.68 | 2.75 | 1.41 | 66: 81.9 / 1.7 |
| Foundry, SMG, careful, plated (153) | 40.7% | 14.6% | 2.55 | 2.08 | 10.28 | 3.23 | 1.77 | 69: 39.2 / 10.6 |
| Foundry, SMG no blade, `wary` (154) | 24.0% | 17.2% | 2.47 | 0.25 | 0.00 | 0.80 | 0.30 | — |
| Commissary, SMG, lifter (155) | 0.0% | 0.1% | 0.15 | 0.01 | 0.07 | 1.49 | 0.00 | 71: 0.0 / 0.0 |

- **A knife's night:** with every room tight the knife rows play as they do anyway (Sump 17.6 / 15.3 against 18.8 /
  15.6; Foundry 4.5 / 22.7 against 4.3 / 22.7): the rules that cost a gun cost a knife nothing.
- **A long gun's night:** the SMG careful player who swings a knife in every fight loses the most in the Foundry
  (cleared 29.7 → 11.9, knocked out 23.4 → 34.1). In the game a player warned of a tight room can keep the pistol,
  draw a better blade, or turn back; one tight room in six or seven is what a real night has.
- **Plated and tight together:** the plated enemies hit weakly, so a night of tight rooms full of them (152, 153) is
  far milder than a night of tight rooms full of the area's other fights (147, 150), and close to plated rooms alone
  (66, 69): Sump knocked out 1.6 against 1.7, Foundry 14.6 against 10.6. A blade is the answer to both, so they don't
  stack against the same player. Rows 65 and 68 (`shooter`, no tight rule) knock out 2.1 and 9.4 (base 2.4 and 9.1).
- **The warning:** pinned rows hear about 2.2 to 3.2 warnings a night (75% of the decided rooms); row 154's `wary`
  player, with a long gun and no blade, turns home on a warning once a little hurt. Unpinned rows hear 0.55 to 1.0 a
  night (`heard_ahead`).
- **The Commissary:** about one aisle in three is tight, and the player hears 0.65 warnings a night (row 71). A fight in an aisle is
  rare (`tight_fights` 0.01): it takes a guard finding you in the second stockroom. A tight aisle's failed search
  (alarm +2) brings the guards a little sooner: spotted 0.25 → 0.27 a night careful (row 71) and 0.45 → 0.49 pushing
  (72), fought 0.11 → 0.13 and 0.45 → 0.49; cleared and knocked out move 0.1 points at most.

## Nerve

[Nerve](rules.md#nerve) is one point a night (two with a smoke) that makes the next get-away, entry or search roll the
better of two d20s. The named simulated players never press *Steel yourself* or *Have a smoke*, so every row above, and
the gate, plays as before: rows `0–155` keep their table lines and digests byte for byte at 4000 runs and at
`sim.json`'s 2000, and the gate stays **+3.65** points at 4000 (+3.81 at 2000). ButcherHunt's 25 digests are unchanged.
The cost of that neutrality: a player who steadies has an easier night than the table shows, by the amounts below.

Rows `156–161` measure it. The `steadier` bot is `careful` (`steadier_p`: `greedy`) with four rules first: a smoke in
any quiet room, then *Steel yourself* at half health or less (fights included), in a standoff with 3 shots or fewer, or in
an event only with a second point. Each plays on its twin's seed; the first steadied roll draws a second die, so the two
rows part from there.

| Twin pair (4000 runs) | Twin clear / KO | Steadier clear / KO | KO kept | Steadies / used a night |
|---|---:|---:|---:|---:|
| Sump handmade careful (3 → 156) | 53.4 / 9.5 | 51.2 / 8.0 | 84% | 0.49 / 0.25 |
| Annex SMG careful (6 → 157) | 36.7 / 18.9 | 35.5 / 16.5 | 87% | 0.67 / 0.42 |
| Foundry SMG careful (8 → 158) | 29.7 / 23.4 | 30.0 / 20.5 | 88% | 0.72 / 0.48 |
| Annex SMG pushing (16 → 159) | 53.1 / 32.7 | 54.7 / 29.0 | 89% | 0.80 / 0.45 |
| Foundry SMG pushing (18 → 160) | 43.9 / 39.0 | 45.2 / 35.7 | 92% | 0.79 / 0.51 |
| Foundry SMG careful with 2 smokes (158 → 161) | 30.0 / 20.5 | 35.0 / 19.3 | 94% | 1.35 / 0.93 |

The steadier rows keep 84% to 92% of their twins' knockouts: one point a night takes away about one knockout in eight
for a player who keeps it for the way out. That is inside the band set for it (70% to 97%: felt, but not a third of the
knockouts gone), so the pool stays at 1 and every one of the 21 checks stays on the list. The smoke row keeps 94% of the
Foundry steadier row's knockouts: this bot spends the second point on an event's entry roll (`steadied_used` 0.93 a
night), which helps clears (+5.0) more than survival. The steadies the bot never uses (0.2 to 0.4 a night) are nights
that ended before an eligible roll.

Where the point goes (`--checks`, pass % twin → steadier):

| Twin pair | `flee` | `sneak` | `head_home` | `search` |
|---|---:|---:|---:|---:|
| 3 → 156 | 43.5 → 56.7 | 38.1 → 55.1 | 83.4 → 85.4 | 72.8 → 73.4 |
| 6 → 157 | 44.1 → 58.0 | 48.6 → 41.5 | 82.4 → 83.2 | 62.0 → 63.6 |
| 8 → 158 | 46.0 → 64.4 | 38.3 → 37.2 | 81.4 → 82.4 | 72.8 → 74.5 |
| 16 → 159 | 43.5 → 54.0 | 50.5 → 49.2 | 84.7 → 86.9 | 62.3 → 63.1 |
| 18 → 160 | 42.4 → 53.5 | 46.6 → 52.5 | 83.7 → 85.5 | 73.0 → 74.3 |

Running from a fight carries most of it: a hurt bot steadies and its next roll is usually *Make a run for it*. `sneak`
is rolled 100 to 350 times a row and moves both ways (few rolls, other dice). `head_home` gains 1 to 2 points: at DC 4
it passes 85% of the time anyway, and the bot steadies only when hurt. A hurt bot whose next eligible roll is a search
spends the point there (`search` up 1 to 2 points), a limit of the bot rather than of the rule.

**Steadier gap (information, `matched.py`):** with Nerve in use the Foundry stays harder than the Annex: +4.0 KO
points careful (157 / 158) and +6.7 pushing (159 / 160), +5.35 together, against the gate's +3.65 on the rows that never
steady.
