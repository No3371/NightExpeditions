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
| Sump, SMG | 2.5 | 84.5 | 3.5 | 94.5 |
| Sump, handmade | 9.5 | 56.5 | 17.5 | 74.0 |
| Annex, SMG | 18.5 | 34.0 | 33.5 | 52.5 |
| Annex, shotgun | 16.5 | 40.5 | 30.5 | 56.5 |
| Annex, handmade | 26.0 | 6.0 | 53.5 | 8.5 |
| Foundry, SMG | 25.5 | 27.5 | 42.0 | 41.0 |
| Foundry, shotgun | 24.0 | 32.5 | 36.0 | 47.5 |

These include [tight rooms](#tight-rooms), where the simulated players draw the knife (that section has the table
before them), and [guarding](#cover-and-guard) against heavy blows (that section has the careful player's rows before
it). The handmade rows include the [dual attack](#dual-attack) too: with the pistol and the knife in hand, the
simulated players swing and shoot in one press at anyone close (that section has their rows before it).

With the melee model (see [Melee weapons](melee.md)), the simulated combat knife swings d5 +1 (matching the game). A
knife-only player in the Sump clears 17.5% careful, and 37% pushing with 43% knocked out.
[Non-lethal takedowns](non-lethal.md) do not affect these rows: the careful and pushing kits carry a combat knife, so
they never punch or use a gun butt, and a lethal knife blow is never soft.

**Side passages, pushing** (rows `58–60`, the pushing player taking a [side passage](side-passages.md) offered in the
first room of every night): Sump SMG 12.0% knocked out, 83.9% cleared; Annex SMG 63.9% knocked out, 26.0% cleared;
Foundry SMG 77.7% knocked out, 15.2% cleared. Half of these passages are trappers' lures (tally `branch_trap` 0.49 to
0.51) and four in five end at a side-passage boss (`branch_new_boss` 0.79 to 0.81); the trappers are paid off on 5% of
Sump nights, 12% of Annex nights and 9% of Foundry nights (`branch_paid`; the pushing player pays only at half health
or less). Sealed in with no way out but the boss room, the deeper areas knock out far more than pushing on the known
route (33.5% and 42% above).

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

## Loot ladder

Every search table is a generic core plus the area's own goods (see [What searches find](rules.md#what-searches-find)
and [Adding to loot](extending.md#adding-to-loot)): `ne_coreN` holds what any area may draw and nests the core below it,
so a higher tier never cuts plain stock off, and `ne_tierN` adds the area's slices behind `run.area_no`. With it the
Foundry's slice went to salvage prices (scrap and ingots, an overclock module, common electronics, a blast-furnace
module), `ne_arms` thinned its pistols (printed gun 60 → 85, heavy handmade pistol 40 → 25, Glock receiver 20 → 10, the
SMG kept), the Sump's deeper and boss finds carry its water and food (22 to 14), and the boss jackpots went to 450 in
the Annex (from 600) and 950 in the Foundry (from 1000), so the trappers' toll is 135 and 285. Figures from
`tools/loot_worth.py` ([Testing](testing.md#loot-worth-tool-toolsloot_worthpy)) on the tables before (the pack at the
paper's merge) and now, and from 4000 runs per row.

**Worth a find** (credits, the game's base unit values over the table's expected draw):

| Table, area | Before | Now |
|---|---:|---:|
| `ne_tier0`, Sump | 23.0 | 21.9 |
| `ne_tier1`, Sump (deeper and boss finds) | 40.3 | 36.6 |
| `ne_tier1`, Annex | 42.4 | 38.7 |
| `ne_tier2`, Annex (deeper and boss finds) | 74.9 | 66.2 |
| `ne_tier2`, Foundry | 55.1 | 65.4 |
| `ne_arms` (any area) | 96.4 | 84.7 |

A home find is worth 1.77 times as much in the Annex as in the Sump (1.84 before) and 1.69 times as much in the Foundry
as in the Annex (1.30 before): a Foundry find no longer sits under an Annex deeper find, which it did while a third of it was
scrap and junk.

**What a find is** (share of a table's draws, now): tier 0 is unchanged; the Sump's deeper finds are water 1 in 26 and
food 1 in 40 (0.039 and 0.025); keycards stay 1 in 46 of Sump deeper finds, 1 in 22 of Annex finds, 2 in 11 of Annex
deeper finds and 2 in 17 of Foundry finds; ammo and bandages (`ne_supplies`) are new at tier 2, 3.9% of Annex deeper
finds and 2.5% of Foundry finds. Tier-1 finds gain about 2% each of junk and household goods through the nested core.
`loot_worth.py --check` confirms no area's slice reaches another area.

**A cleared night** (the model: 6 room finds rolling deeper at the floor-average `val.deeper`, 3 boss finds a table up,
the jackpot at its mean of 75%, and other credits = the careful row's `credits_found` less its clear rate × the
jackpot mean; careful rows `4` Sump `smg`, `6` Annex and `8` Foundry `smg-5med`):

| Area | Items, before / now | Jackpot mean, before / now | Other, before / now | Night, before | Night, now | Change |
|---|---:|---:|---:|---:|---:|---:|
| Sump | 274 / 254 | 150 / 150 | 12.9 / 14.8 | 437 | 419 | −4.1% |
| Annex Nine | 508 / 455 | 450 / 337 | 55.7 / 62.5 | 1014 | 854 | −15.8% |
| Foundry | 496 / 588 | 750 / 712 | 56.1 / 55.0 | 1302 | 1355 | +4.1% |

A cleared night steps ×2.04 from the Sump to the Annex and ×1.59 from the Annex to the Foundry (×2.32 and ×1.28
before). The careful rows' credits found a night (tally `credits_found`) went 138 → 142 in the Sump,
218 → 177 in the Annex and 265 → 251 in the Foundry.

**Deeper finds a night** (tallies `finds_rolled` and `deeper_found`, mean over the 8 Sump and the 8 Annex named-player
rows among `0–22`): the Sump rolls 4.73 a night and finds 0.82 deeper (17.3%), the Annex 4.29 and 0.62 (14.5%). The
side passage rows roll more and, deep in their tail, find more: `58` (Sump) 2.79 of 9.43, `59` (Annex) 1.94 of 8.05.
The Foundry's table is the top one and the Commissary's shelves roll their own, so both stay at 0.

**Outcomes:** the jackpots alone moved table lines only where credits reach a choice: the random player's Annex rows
`1`, `35` and `37`, and the side passage rows `59` and `60`, which pay or meet the toll. The tables moved almost every
row, by dice alone: in the sim a find goes to the ground pile and never reaches a player's hands, so new weights only
reshuffle the night's draws. Rows moved by 0.59 points knocked out on average, either way (mean move +0.05; cleared −0.14); four moved by
more than 2.5 (Foundry `laden` pushing `79`, cleared +2.7 and knocked out −3.3; the Annex lockdown row `113`, the Sump
two-pistol row `167` and the Sump `[intel,game]` handmade row `187`, cleared −2.6 to −2.8), in both directions, about
the count two 4000-run samples give. The Commissary rows are unchanged. The Foundry-over-Annex gap went from +4.22 to
+4.18 with the jackpots and to **+3.81** with the tables ([below](#foundry-against-the-annex)). In the game the
new stock reaches the player: Annex deeper finds and Foundry finds bring ammo and bandages now and then.

**Tier 3** (`ne_tier3`, deep goods and deep kit over a nested `ne_core2`) is worth 107.4 a find. No area reaches it yet:
an area does with `top_tier: 3` ([A new destination](extending.md#a-new-destination)). The fitted guns it is to carry
come with a later change.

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
five with the random player (about 78% knocked out in the Annex) and seven with weak kits (`handmade`, `knife`,
`pack_baton`; 17% to 62%). The pinned side passage row `59` is left out (`EXCLUDED` in `tools/matched.py`). Over the 20 Annex rows and their 20 Foundry twins at 4000 runs per row:

| Matched rows | Annex KO (%) | Foundry KO (%) | Annex clear (%) | Foundry clear (%) |
|---|---:|---:|---:|---:|
| All 20 pairs | 43.7 | 47.5 | 22.2 | 18.7 |
| The 9 plain pairs (no memory, `days`, `intel`, or `game`) | 36.9 | 42.0 | 24.5 | 20.1 |

The Foundry knocks out **3.81 percentage points** more (+3.8 in the rounded table) and clears 3.5 points less, passing
the `+3.0 pp` Foundry-over-Annex KO gate enforced by `tools/matched.py` (see [Testing](testing.md#matched-annex-vs-foundry-check-toolsmatchedpy)).
Per pair it knocks out more in 16 of the 20 rows, by 0.3 (random, `[memory]`) to 8.4 (`smg-5med` pushing). The
four exceptions are four of the five random-player rows (0.7 to 1.9 less), where the random player sometimes walks out when the Foundry's night watch asks it to (see
[Patrols](#patrols)). They and the smallest gaps sit within sampling noise (about 1.5 points per row at 2000 runs), so the matched mean is the reliable measure.
The gap was +3.27 before the night round's camp joined the event pools ([Trade nights: dealing](#trade-nights-dealing)):
the two `intel` pairs (`31/52`, `32/53`) draw other forecast cards since, and their gaps were +3.1 and +3.8 then.
The [dual attack](#dual-attack) took it from +4.48 to +4.22 (+4.55 to +4.07 at `sim.json`'s 2000), most of it the
handmade careful pair (+9.1 → +6.9) and the random-player pairs. The [loot ladder](#loot-ladder) took it from +4.22 to
**+3.81** (+4.07 to +3.98 at `sim.json`'s 2000): +4.18 with the new jackpots alone, the rest the new tables' reshuffled
dice.

## Combat consumables

Drugs and injectors (see [Drugs and injectors](consumables.md)) are measured by three `doser` rows, each run on the same
seed as a twin without them, so the only difference is the drugs. The `hm-dose` and `smg-dose` kits are `handmade` and
`smg-5med` plus 2 caffeine pills, 1 smelling salts, 1 fentanyl pill, 2 dream dust, 1 nightmare dust, 1 pure white,
1 black (Synaprest), 1 large purple (Immunivax) and 2 pink injectors. The `doser` bot is `careful` and `doser_p` is
`greedy` (pushing), each with seven drug rules put first. They save Synaprest for 35% health or less, take Immunivax
when bleeding or at half health or less, and the pink injector at 65% or less. At 4000 runs per row:

| Row (twin) | Twin KO (%) | Doser KO (%) | Twin clear (%) | Doser clear (%) |
|---|---:|---:|---:|---:|
| Sump, handmade, careful (61 vs 3) | 9.6 | 0.7 | 56.5 | 81.0 |
| Foundry, SMG, careful (62 vs 8) | 25.6 | 7.2 | 27.5 | 59.8 |
| Foundry, SMG, pushing (63 vs 18) | 41.8 | 15.4 | 40.8 | 74.3 |

The band goal (a full kit keeps 15% to 95% of the twin's knockouts) is for the two Foundry rows, where the price of a
dose is worth paying. It was 40% to 95% until the healing shots were made to match their prices; it was lowered rather
than weakening the drugs, because a full kit costs two to three Foundry nights' finds and should feel like it. The Sump row is a deliberate extreme, not a target: drugs cost far more than a Sump night pays,
so nobody carries a full kit there, and the drugs are not tuned to it.

The Foundry rows now keep 28% (careful) and 37% (pushing), inside the band. The healing shots were made to match their
game prices (see [What the healing shots are worth](consumables.md#what-the-healing-shots-are-worth)): before, the
three of them healed about 19 health between them, less than four bandages, at 76 times a bandage's price. Now the
full kit heals far more, and it costs about 760 credits, close to three Foundry nights' finds (251 credits a night for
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
| `65` | Sump, SMG, shoots them | 1.6 | 53.7 | 1.68 | 7.04 | 89 |
| `66` | Sump, SMG, knife on them | 1.9 | 79.8 | 1.40 | 0 | 119 |
| `67` | Sump, knife only | 17.4 | 19.0 | 0.74 | 0 | 18 |
| `68` | Foundry, SMG, shoots them | 8.0 | 13.5 | 1.90 | 11.38 | 120 |
| `69` | Foundry, SMG, knife on them | 10.8 | 37.3 | 1.80 | 0 | 269 |
| `70` | Foundry, knife only | 18.6 | 8.0 | 0.94 | 0 | 22 |

Shooting them costs about 4 rounds a turtle and 6 a scraper, against the kit's 16: the shooter goes home dry, and
clears 24 to 26 points less than the same kit with the blade out. With the blade on them, the SMG player clears 80% of
these Sump nights and 37% of these Foundry nights, close to or above the area's ordinary nights (85% and 28%, rows `4`
and `8`), and knocks out less than on ordinary nights (1.9% against 2.5%, 10.8% against 25.6%): a plated enemy costs
time, not health. The Foundry's knife-on-them row knocks out a little more than its shooter twin (10.8% against 8.0%)
because it goes deeper. A knife-only kit still clears far less than a gun kit, because the boss and the events' fights
are as usual; its knockouts on these nights are close to those of its ordinary ones (17.4% against 15.5% in the Sump,
18.6% against 21.5% in the Foundry, rows `10` and `43`).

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
| lifter (71) | 0.0% | 0.0% | 100% | 0.13 | 5.78 | 107 | 1.71 | 0.27 | 0.12 | -0.29 | -0.87 |
| greedy (72) | 98.9% | 0.8% | 99.2% | 0.89 | 9.85 | 182 | 14.62 | 0.48 | 0.48 | -0.72 | -1.68 |

- **Credits:** a shelf find is worth 18.5 credits on average at Commissary prices (6860 / 370, the table's weighted
  price), before the stolen markdown; food credits / run is items × 18.5. So a careful job brings about **107
  credits** of food, and a full one about **182** plus the guards' drops (15 credits). A food stamp (40) is 1 find in
  37: about 0.16 stamps a night careful, 0.27 pushing.
- **Reputation:** per run it is (spotted − fought) × the seen cost (-0.75 security, -3 lower level) plus fought × the
  fought cost (-1.5, -3.5): a fight replaces the seen cost, it does not add to it. Both are booked outright (see
  [The city hears](reputation.md)), before the game's difficulty multipliers. Careful, about one job in four is seen
  and one in eight has a fight (a failed sneak with no bribe money); pushing, close to one in two is seen, and every
  seen night is a fight, because `greedy` ambushes every guard it meets. The game's perks step every 20 points: at
  lower level that is 7 seen or 6 fought jobs (about 23 careful jobs, 12 pushing), at security 27 seen or 14 fought
  (about 69 careful, 28 pushing), so a careless thief notices, but a few bad nights do not lock anything: the ±50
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
| Sump, light, careful (74) | −1 | 58.2% | 8.3% | 91.7% | 3 | 56.5 / 9.6 / 90.4 |
| Foundry, light, careful (75) | −1 | 6.0% | 30.7% | 69.3% | 42 | 5.4 / 34.3 / 65.7 |
| Foundry, light, greedy (76) | −1 | 8.6% | 52.3% | 47.7% | 44 | 8.9 / 56.4 / 43.6 |
| Foundry, heavy, careful (77) | +1 | 31.4% | 26.1% | 73.9% | 9 | 32.7 / 24.1 / 75.9 |
| Foundry, heavy, greedy (78) | +1 | 48.2% | 38.5% | 61.5% | 19 | 47.3 / 36.1 / 63.9 |
| Foundry, laden, greedy (79) | +2 | 47.8% | 41.6% | 58.4% | 19 | 47.3 / 36.1 / 63.9 |

| Commissary row | Load | Cleared | KO | Extracted | Spotted | Fought | Security / run | Lower / run | Twin spotted / fought / security / lower |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| smg-large, lifter (80) | +1 | 0.0% | 0.1% | 99.9% | 0.33 | 0.16 | -0.37 | -1.07 | 71: 0.27 / 0.12 / -0.29 / -0.87 |
| smg-large, greedy (81) | +1 | 98.4% | 1.3% | 98.7% | 0.54 | 0.54 | -0.81 | -1.89 | 72: 0.48 / 0.48 / -0.72 / -1.68 |

- **Per step:** where getting away is often tried (the Foundry with a weak gun, or pushing), a step moves knockouts
  by about 2 to 4 pp (Foundry handmade pushing 56.4% → 52.3% one step lighter; Foundry shotgun pushing 36.1% →
  38.5% one step heavier, 41.6% two); in the Sump careful and the Foundry shotgun careful, by 1 to 2 points (9.6% →
  8.3% lighter, 24.1% → 26.1% heavier). Clears move less (a point or two for one step, 0.5 pp for two), since a clear
  is won by fighting, not by running. Two 4000-run rows differ by about 2 pp from noise alone, so single rows (the Sump
  careful −1.3 for one step, the Foundry shotgun careful +2.0) read as direction, not size.
- **Light helps a weak gun most:** the handmade kit in the Foundry goes from 56.4% to 52.3% knocked out pushing with a
  satchel (34.3% to 30.7% careful). The sim does not model what fits in a small bag: the light kit carries the
  handmade kit's ammo and bandages, so in the game a satchel also means fewer finds carried home.
- **Heavy is a cost, not a wall:** the heaviest kit, two steps, pushing the Foundry, is knocked out 41.6% of the time
  against 36.1% with a medium backpack, and clears about as often (47.8% against 47.3%). Smoke, bribes and talk ignore the
  load, so a heavy kit always keeps a way out.
- **The Commissary:** with a large backpack the job is seen more (spotted 0.27 → 0.33 careful, 0.48 → 0.54 pushing),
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
| Sump, water, careful (82) | 15.3 | 16.5 | 83.5 | 10: 17.6 / 15.5 | 3: 56.5 / 9.6 |
| Sump, ranch, careful (83) | 25.7 | 15.1 | 84.9 | 10 | 3 |
| Sump, chem, careful (84) | 16.3 | 16.2 | 83.8 | 10 | 3 |
| Sump, fence, careful (85) | 13.9 | 1.7 | 98.3 | 10 | 3 |
| Sump, farm, careful (86) | 16.8 | 16.9 | 83.2 | 10 | 3 |
| Sump, chem-dust, careful (97) | 16.3 | 16.2 | 83.8 | 10 | 3 |
| Sump, water, greedy (87) | 32.7 | 44.0 | 56.1 | 20: 37.0 / 42.8 | 13: 74.0 / 17.3 |
| Sump, ranch, greedy (88) | 48.9 | 34.8 | 65.2 | 20 | 13 |
| Sump, chem, greedy (89) | 32.9 | 44.4 | 55.6 | 20 | 13 |
| Sump, fence, greedy (90) | 58.6 | 25.1 | 75.0 | 20 | 13 |
| Sump, farm, greedy (91) | 31.5 | 45.4 | 54.7 | 20 | 13 |
| Foundry, water, careful (92) | 4.3 | 23.1 | 76.9 | 43: 4.0 / 21.5 | 42: 5.4 / 34.3 |
| Foundry, ranch, careful (93) | 6.7 | 22.6 | 77.4 | 43 | 42 |
| Foundry, chem, careful (94) | 4.4 | 21.9 | 78.2 | 43 | 42 |
| Foundry, fence, careful (95) | 3.2 | 19.3 | 80.7 | 43 | 42 |
| Foundry, farm, careful (96) | 4.4 | 21.9 | 78.2 | 43 | 42 |
| Foundry, chem-dust, careful (98) | 4.4 | 21.9 | 78.2 | 43 | 42 |

- **The tools alone leave a knife a knife:** in the Sump the knife-armed trades clear 15.3% to 25.7% careful with
  about 16% knocked out, against the handmade pistol's 56.5% / 9.6%. The keys open rooms (a quiet vent, a labelled
  vial, a gift for a stranger) but do not win fights.
- **The rancher gains most** (25.7% careful clear against the knife's 17.6%), and not from one tool: the cleaver
  (its facts estimated, see [Testing](testing.md)) gives about +4 pp alone, and nutrifruit as food and the rats as
  decoys about +2 to 4 each, overlapping (Sump careful isolation runs, seed 999).
- **The fence stays out of trouble:** 2 rounds and no blade keep it out of fights it cannot finish (1.7% knocked out
  careful) and out of the boss room (13.9% cleared).
- **The Foundry:** all five survive like the knife (19% to 23% knocked out careful) and clear under 7%.
- **Dream dust:** the `careful` player never takes a dose, so `chem-dust` plays exactly as `chem` (rows 97 and 98 equal
  84 and 94: the same outcomes and tallies; only the digests differ). It is the base for rows that read the dose.
- **The target:** a trade kit in the Sump, played careful, should land near the handmade pistol (50% cleared, about
  11% knocked out), and deeper survive like a gun but clear less. After the tools alone no trade kit reaches its
  handmade twin's ceiling, nor that floor; the target is judged once the trade's eye and dealing are in too.

## The trade eye

Rows 99–111 play the [trades](rules.md#trades) that read the room. Each twin is a [trade kit](#trade-kits) row on the
same seed with the trade's start pinned (`"game": { "start.chemist": 1 }`), so only the trade differs. Row 110 is the
`chem-guide` kit (`chem-dust` plus a chemistry guide, no start) and row 111 the `ranch` Sump careful row with the
rancher's network upgrade in place of the start: each matches its start twin exactly (16.7 / 16.4 and 25.6 / 14.8), so
the book and the upgrade make the same trade as the start. At 4000 runs per row (cleared / knocked out, %):

| Twin (base) | Base | Twin | Difference |
|---|---:|---:|---:|
| Sump, water merchant, careful (99, base 82) | 15.3 / 16.5 | 16.2 / 15.8 | +0.9 / -0.7 |
| Sump, rancher, careful (100, base 83) | 25.7 / 15.1 | 25.6 / 14.8 | -0.1 / -0.3 |
| Sump, chemist, careful (101, base 84) | 16.3 / 16.2 | 16.0 / 15.8 | -0.3 / -0.4 |
| Sump, chemist with dust, careful (108, base 97) | 16.3 / 16.2 | 16.7 / 16.4 | +0.4 / +0.2 |
| Sump, water merchant, greedy (102, base 87) | 32.7 / 44.0 | 32.1 / 44.3 | -0.6 / +0.3 |
| Sump, rancher, greedy (103, base 88) | 48.9 / 34.8 | 50.0 / 33.4 | +1.1 / -1.4 |
| Sump, chemist, greedy (104, base 89) | 32.9 / 44.4 | 32.1 / 45.9 | -0.8 / +1.5 |
| Foundry, water merchant, careful (105, base 92) | 4.3 / 23.1 | 4.3 / 23.1 | 0.0 / 0.0 |
| Foundry, rancher, careful (106, base 93) | 6.7 / 22.6 | 7.3 / 20.9 | +0.6 / -1.7 |
| Foundry, chemist, careful (107, base 94) | 4.4 / 21.9 | 4.6 / 22.8 | +0.2 / +0.9 |
| Foundry, chemist with dust, careful (109, base 98) | 4.4 / 21.9 | 4.9 / 22.2 | +0.5 / +0.3 |

Beside them: Sump careful knife (`runs[10]`) 17.6 / 15.5, handmade (`runs[3]`) 56.5 / 9.6, SMG (`runs[4]`) 84.7 / 2.5;
Foundry careful `smg-5med` (`runs[8]`) 27.5 / 25.6, handmade (`runs[42]`) 5.4 / 34.3, knife (`runs[43]`) 4.0 / 21.5.

- **Small, and never a cost:** a twin plays its seed's first runs as its base row does, then the first edge changes a
  draw and every later run is on other dice, so each pair differs by about a point either way from that alone. The
  rows where the twin was knocked out more in an earlier run (water merchant and rancher greedy, +0.8 and +1.1; now +0.3 and -1.4, and the chemist greedy +1.5) were run again on three to
  nine more seeds at 8000 runs: the twin's KO comes out at or under its base (rancher greedy 33.3 against 33.6, water
  merchant careful 15.72 against 15.70).
- **Chemist:** the eye alone is worth little to the `careful` and `greedy` players: the `chem` kit's scanner already
  tests the cooler's vials (the bots press `test` before `stim`), and they wash with the kit's water before they wade.
  Dream dust in the bag adds little either: 0.25 doses given a night in the Sump (+0.4 pp cleared, +0.2 pp knocked
  out; the run before cover and guard read +2.1 / -0.2) and 0.16 in the Foundry (+0.5 pp cleared, +0.3 pp knocked
  out), both within noise.
- **Rancher:** the bots feed animals before anything else and `ranch` carries 6 nutrifruit, so the sneak bonus is seldom
  rolled; the rows mostly measure the first strike that never comes (about 1 eye line a night in the Sump).
- **Water merchant:** the bots wash with his bottles before they wade, and the hazards he reads hurt rather than kill,
  so his edges barely show.
- **The band:** every Sump twin stays under the area's SMG ceiling (knocked out at least 14.8%, against 2.5%). The
  Foundry twins clear under 8%, against the SMG's 27.5%, and knock out 20.9% to 23.1%, under its 25.6% as their base
  rows (21.9% to 23.1%) already are: tight rooms, and then cover that no longer helps against a close blow, cost a gun
  more than a knife and raised the SMG row's knockouts ([Tight rooms](#tight-rooms), [Cover and guard](#cover-and-guard)),
  so the twins now sit 2.5 to 4.7 points under it, more than the noise of two 4000-run rows. The floor is far off: the
  Sump careful twins clear 16% to 26% with 15% to 16% knocked out, against the handmade pistol's 56.5 / 9.6. The trade eye gives a trade its rooms, not its night; dealing and the trades' finds come next.

### The other six trades

Rows 121–130 play the other six the same way (`trade_aquafarmer`, `trade_hydroponic_farmer`, `trade_fence`,
`trade_apprentice`, `trade_rock_bottom`, `trade_gunsmith`): twins of a base row on its seed with the start pinned. Row 130 is the
knife Sump careful row with the aquafarmer's network upgrade (Aquaculture) in place of the start and matches its start
twin (121) exactly, 17.4 / 16.5. At 4000 runs per row (cleared / knocked out, %):

| Twin (base) | Base | Twin | Difference |
|---|---:|---:|---:|
| Sump, aquafarmer, knife careful (121, base 10) | 17.6 / 15.5 | 17.4 / 16.5 | -0.2 / +1.0 |
| Sump, apprentice, knife careful (122, base 10) | 17.6 / 15.5 | 17.6 / 15.5 | 0.0 / 0.0 |
| Sump, rock bottom, knife careful (123, base 10) | 17.6 / 15.5 | 18.2 / 16.7 | +0.6 / +1.2 |
| Sump, hydroponic farmer, careful (124, base 86) | 16.8 / 16.9 | 16.8 / 16.9 | 0.0 / 0.0 |
| Foundry, hydroponic farmer, careful (125, base 96) | 4.4 / 21.9 | 3.6 / 23.5 | -0.8 / +1.6 |
| Sump, fence, careful (126, base 85) | 13.9 / 1.7 | 14.1 / 1.7 | +0.2 / 0.0 |
| Foundry, fence, careful (127, base 95) | 3.2 / 19.3 | 3.2 / 19.3 | 0.0 / 0.0 |
| Sump, gunsmith, handmade careful (128, base 3) | 56.5 / 9.6 | 56.5 / 9.6 | 0.0 / 0.0 |
| Foundry, gunsmith, `smg-5med` careful (129, base 8) | 27.5 / 25.6 | 27.5 / 25.6 | 0.0 / 0.0 |

- **Gunsmith:** the count of guns is a line and nothing else, so both twins play as their base rows exactly.
- **Apprentice:** the `knife` kit carries no food or seeds and no bot gives medicine, and no row meets deserters at
  security 50 or more, so the 2 easier gifts and talk are never rolled; only the line shows (0.06 a night).
- **Hydroponic farmer:** in the Sump she has only the tainted-water line, so the Sump twin is its base; in the Foundry
  the vent and the hazard bonus (0.70 eye lines a night) leave the row within noise (-0.8 cleared, +1.6 knocked out).
- **Aquafarmer and rock bottom:** the twins knocked out a little more than their base in an earlier run were run again on seeds
  5101–5103 at 8000 runs: knife base 15.50, aquafarmer 15.27, rock bottom 15.70 (within one standard error, about 0.3).
  Seed divergence, not an edge that hurts. Rock bottom's edge (Sump crews never strike first) moved its row by 0.1 at
  most in the run before cover and guard; here its twin knocks out 1.2 more than its base (the aquafarmer's 1.0 more), within the
  noise of two 4000-run rows.
- **The band:** every Sump twin but the fence's knocks out at least 9.6% (SMG careful `runs[4]` 2.5%), and every one
  clears under 84.7%; the fence's Sump twin (126, 1.7%) knocks out as little as its base row (85) does with no trade,
  for the reason below. Every Foundry twin clears under 27.5% (`runs[8]`), but only the gunsmith's (129, which plays as
  `runs[8]` itself) knocks out as much as that row's 25.6%: the hydroponic farmer's (125, 23.5%) sits near its base row
  (96, 21.9%), 2.1 points under, as the knife trades' Foundry twins above do, and the fence's Foundry twin is the lowest
  (127, 19.3%). Accepted for the fence: its Foundry base row (95) is already at 19.3% with no trade; on seeds 5101–5103
  at 8000 runs (before cover and guard) the base and twin were 20.2% and 20.1%, so the fence's eye moves the Foundry KO
  by about 0.1 pp; and the fence clears 3% against the SMG's 28%: its low KO comes from going home early on two rounds,
  not from being safer than a gun, which is what the ceiling guards. Odds of three quarters instead of half for the
  locker's owner were tried and moved the Foundry twin only to 20.6%, inside noise, so the owner stays half as likely.
  The floor is still far off: the Sump careful twins clear 14% to 18% (the gunsmith's handmade row aside) against the
  handmade pistol's 56.5 / 9.6.

Rows 0–98 and their digests are unchanged by the trade eye, and so are the lockdown rows 112–120.

## Lockdowns

A [Precinct inquiry](lockdowns.md) starts on a night that kills one of the Precinct's people in Annex Nine or the
Commissary. Tally `inquiry` is the share of nights that started one, at 4000 runs per row:

| Row | Careful | Pushing |
|---|---:|---:|
| Annex, handmade (5, 15) | 12% | 14% |
| Annex, `smg-5med` (6, 16) | 25% | 26% |
| Annex, shotgun (7, 17) | 26% | 27% |
| Annex, knife (11, 21) | 0% | 2% |
| Annex, `pack_baton` (28, 29) | 0% | 0% |
| Annex, `pack_baton` finisher (30) | 2% | |
| Annex, random bot (1) | 2% | |
| Commissary, `smg` (71, 72) | 12% | 48% |
| Commissary, `smg-large` (80, 81) | 16% | 53% |

- **How often the Annex is shut:** an armed careful player who kills shuts it on about one Annex night in four, and
  each inquiry holds it 2 days at standing 0; one who takes the Annex whenever it is open gets it about 2 days in 3
  (1 / (1 + 0.25 × 2)), a handmade player about 4 in 5. Non-lethal play never starts one (0 of 8000 `pack_baton`
  careful and pushing nights); a finisher who puts down the people he knocked out does, now and then.
- **By standing:** rows 112–114 play 300 Annex nights in a row with `smg-5med` careful and the lock carried, from
  security 80, 0 and -80. At their own count the Annex was shut on 92, 131 and 176 of the 300 nights, so a good name
  shortens the cost and a bad one lengthens it. Standing drifts down over the rows (loud nights cost security), so the
  80 row spends its later nights near the middle.
- **The Commissary:** a pushing job ambushes every guard it meets, so about one in two starts an inquiry; careful, about
  one in eight. The lock shows only when the thief books a night inside it.
- **The cordon card:** rows 117 and 118 are the Foundry with `intel` on one seed, with and without a stored Annex
  inquiry: 32.0 / 24.5 against 35.4 / 25.3 (cleared / knocked out, %; 32.7 / 24.8 before the Foundry's watch went to
  the cordon, [below](#the-paper)). The card is a city card, so on its days it comes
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
| Sump, water merchant (131) | 17.5 / 17.0 | 0.43 | 0.43 | 7.79 | | | 99: 16.2 / 15.8 |
| Sump, `chem-dust`, no trade (132) | 17.4 / 15.9 | 0.42 | 0.42 | 7.61 | | | 97: 16.3 / 16.2 |
| Sump, chemist (133) | 17.6 / 16.9 | 0.15 | 0.15 | 4.14 | | | 108: 16.7 / 16.4 |
| Sump, rancher, `ranch-meat` (134) | 25.9 / 15.0 | 0.41 | 0.41 | 7.33 | | | 100: 25.6 / 14.8 (`ranch`) |
| Sump, fence (135) | 25.5 / 2.2 | | | | 0.45 | | 126: 14.1 / 1.7 |
| Annex, water merchant (136) | 6.1 / 16.6 | 0.37 | 1.12 | 20.07 | | | |
| Annex, chemist (137) | 5.7 / 16.6 | 0.38 | 0.75 | 20.22 | | | |
| Annex, fence (138) | 6.8 / 14.1 | | | | 0.51 | | 143: 2.8 / 12.5 |
| Foundry, water merchant (139) | 4.4 / 24.2 | 0.27 | 0.80 | 14.47 | | | 105: 4.3 / 23.1 |
| Foundry, chemist (140) | 4.4 / 21.9 | 0.27 | 0.54 | 14.64 | | | 109: 4.9 / 22.2 |
| Foundry, fence (141) | 6.3 / 20.2 | | | | 0.30 | | 127: 3.2 / 19.3 |
| Sump, water merchant, carried (142) | 16.5 / 17.0 | 0.46 | 0.55 | 14.21 | | | |
| Sump, fence, black lamp (144) | 23.1 / 1.9 | | | | 0.45 | 0.40 | 135: 25.5 / 2.2 (no lamp) |
| Annex, fence, black lamp (145) | 6.3 / 15.7 | | | | 0.50 | 0.40 | 138: 6.8 / 14.1 (no lamp) |
| Foundry, fence, black lamp (146) | 5.3 / 20.4 | | | | 0.31 | 0.41 | 141: 6.3 / 20.2 (no lamp) |

- **What Deal is worth:** a Deal every two or three nights. In the Sump a scav's purse of 20 takes one unit at a time
  (4 to 8 credits a night); deeper, the Annex's and the Foundry's purses take two or three units a Deal, 14 to 20
  credits a night, against 6 to 12 when Deal sold one unit. The chemist in the Sump deals less (0.15 a night, from
  0.41): her dust at 150% (about 40) no longer fits a scav's purse, and Deal is offered only when a unit fits at its
  counter price, where the one-unit Deal capped the pay at the purse. Against the same kit without it, Deal moves
  cleared and knocked out by under 2 points either way (water 16.2 / 15.8 → 17.5 / 17.0).
- **The carried row (142):** the water merchant in the Sump with memory kept from night to night, the one row where
  regulars, orders and the camp's sales happen: 0.05 camp sales a night and 0.21 orders filled, 14.21 credits a night
  from dealing in all. `round_sales` counts counters that sold at the camp, not units (`deal_units` counts units, the
  camp's and the Deals'); it read 0.13 a night when the camp sold one unit a press. Rows 131–141 sell nothing at the
  camp and fill no order (both 0.00): a sale eases nothing on its own night.
- **Buy them out (fence rows):** 0.30 to 0.51 a night, each booking +0.25 to the black market (`run.rep_paid`, as a
  bribe does). Against the fence with no dealing it raises knocked out in the Sump, the Annex and the Foundry (+0.5,
  +1.6, +0.9) and cleared (+11.4, +4.0, +3.1): the drop rolls bring rounds, so the two-round fence goes deeper.
- **The black lamp (rows 144–146):** lit once a night (alarm +1), it calls sellers 0.40 to 0.41 times a night, the 40%
  of a black-market standing of 0. Against the same fence trader without lamps, knocked out moves −0.3, +1.6 and +0.2
  and cleared −2.4, −0.5 and −1.0: the alarm costs a little, the sellers' goods are a purchase (the sim's stand-in
  spends up to 29 credits), not a safety gain.
- **The ceiling** (a trader is never safer than a gun): each Deal row knocks out at least its area's SMG careful row
  (Sump 4: 84.7 / 2.5, Annex 6: 34.0 / 18.6, Foundry 8: 27.5 / 25.6) and clears no more; a Sump Deal row also clears at
  most the handmade careful row's 56.5 + 10 and knocks out at least its 9.6 − 3.0 (50.2 and 11.4 before the [dual attack](#dual-attack); the same rows hold). Five of the nine hold. The Annex
  water merchant and chemist (136, 137) both knock out 16.6%, 2.0 under the Annex SMG row, about the noise of two
  4000-run rows; the Foundry's (139, 140) knock out 24.2% and 21.9%, 1.4 and 3.7 under the Foundry SMG row, the
  chemist's more than that noise: tight rooms, and then cover that no longer helps against a close blow, raised that row's
  knockouts by costing the gun, not a trader's knife ([Tight rooms](#tight-rooms), [Cover and guard](#cover-and-guard)). The fence rows are judged on knocked out only, against the fence kit's own
  no-dealing row (126, 143, 127): the fence sits under the SMG and handmade bounds before any dealing (its two rounds
  send it home early: 1.7% knocked out in the Sump, 12.5% in the Annex), so those bounds would measure the kit, not
  Buy them out. Buy them out must not make the fence safer than the fence without it; how much more it clears is left free. All
  six hold (lamp rows included); the Foundry fence trader (141), under its no-dealing row in an earlier run, knocks out
  20.2% against its 19.3%. Every lamp row knocks out at least its fence trader row less 1.0. When dealing came in no tuning was
  needed (Deal's DC, the regulars' DC and a cap of two Deals a night are kept for a ceiling that fails).
- **The floor** (the target: a Sump trader near the handmade pistol, at most 12.6 knocked out and at least 46.5
  cleared; deeper, knocked out within the SMG's + 10): Annex and Foundry Deal rows meet it (16.6 at most against 28.6,
  24.2 against 35.6) while clearing about 5%. The Sump misses it: 16.5% to 25.9% cleared with 15.0% to 17.0% knocked
  out, about the knife's 17.6 / 15.5. The trades give a trader rooms and some money, not the handmade pistol's night;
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
long gun is 2 harder to hit with (two dice, keep the worse, since [Margins](#margins)) and a long blade 1, an
unsuppressed shot is 2 alarm, and running pays the load twice.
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
shotgun in one fight in six to eight (tally `tight_fights` 0.33 to 0.45 of 2.6 to 3.2 fights a night), and clears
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
| Sump, SMG, careful (147) | 65.5% | 3.4% | 2.32 | 1.66 | 6.46 | 2.66 | 0.24 | 4: 84.7 / 2.5 |
| Sump, handmade, careful (148) | 55.6% | 9.7% | 2.33 | 1.69 | 6.47 | 2.71 | 0.24 | 3: 56.5 / 9.6 |
| Sump, knife, careful (149) | 17.9% | 16.1% | 1.71 | 1.09 | 3.60 | 2.29 | 0.14 | 10: 17.6 / 15.5 |
| Foundry, SMG, careful (150) | 11.8% | 34.1% | 1.60 | 1.47 | 8.88 | 2.44 | 0.21 | 8: 27.5 / 25.6 |
| Foundry, knife, careful (151) | 4.6% | 22.4% | 1.31 | 1.05 | 3.84 | 2.15 | 0.14 | 43: 4.0 / 21.5 |
| Sump, SMG, careful, plated (152) | 75.8% | 2.1% | 2.47 | 1.70 | 6.45 | 2.75 | 1.40 | 66: 79.8 / 1.9 |
| Foundry, SMG, careful, plated (153) | 33.6% | 16.8% | 2.45 | 2.05 | 9.93 | 3.21 | 1.73 | 69: 37.3 / 10.8 |
| Foundry, SMG no blade, `wary` (154) | 26.2% | 14.0% | 2.43 | 0.26 | 0.00 | 0.82 | 0.28 | — |
| Commissary, SMG, lifter (155) | 0.0% | 0.1% | 0.15 | 0.01 | 0.07 | 1.49 | 0.00 | 71: 0.0 / 0.0 |

- **A knife's night:** with every room tight the knife rows play as they do anyway (Sump 17.9 / 16.1 against 17.6 /
  15.5; Foundry 4.6 / 22.4 against 4.0 / 21.5): the rules that cost a gun cost a knife nothing.
- **A long gun's night:** the SMG careful player who swings a knife in every fight loses the most in the Foundry
  (cleared 27.5 → 11.8, knocked out 25.6 → 34.1). In the game a player warned of a tight room can keep the pistol,
  draw a better blade, or turn back; one tight room in six or seven is what a real night has.
- **Plated and tight together:** the plated enemies hit weakly, so a night of tight rooms full of them (152, 153) is
  far milder than a night of tight rooms full of the area's other fights (147, 150), and close to plated rooms alone
  (66, 69): Sump knocked out 2.1 against 1.9, Foundry 16.8 against 10.8. A blade is the answer to both, so they don't
  stack against the same player. Rows 65 and 68 (`shooter`, no tight rule) knock out 2.1 and 9.4 (base 2.4 and 9.1).
- **The warning:** pinned rows hear about 2.1 to 3.2 warnings a night (75% of the decided rooms); row 154's `wary`
  player, with a long gun and no blade, turns home on a warning once a little hurt. Unpinned rows hear 0.52 to 1.0 a
  night (`heard_ahead`; the side-passage rows 58–60, which run deeper, up to 1.3).
- **The Commissary:** about one aisle in three is tight, and the player hears 0.65 warnings a night (row 71). A fight in an aisle is
  rare (`tight_fights` 0.02 or less): it takes a guard finding you in the second stockroom. A tight aisle's failed search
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
| Sump handmade careful (3 → 156) | 53.0 / 10.1 | 51.1 / 7.9 | 78% | 0.48 / 0.25 |
| Annex SMG careful (6 → 157) | 37.5 / 17.4 | 35.1 / 16.7 | 96% | 0.68 / 0.42 |
| Foundry SMG careful (8 → 158) | 30.2 / 23.9 | 28.9 / 21.0 | 88% | 0.72 / 0.48 |
| Annex SMG pushing (16 → 159) | 53.4 / 32.5 | 56.8 / 27.7 | 85% | 0.77 / 0.44 |
| Foundry SMG pushing (18 → 160) | 44.9 / 38.4 | 45.8 / 34.8 | 91% | 0.80 / 0.50 |
| Foundry SMG careful with 2 smokes (158 → 161) | 28.9 / 21.0 | 35.9 / 17.9 | 85% | 1.33 / 0.93 |

The steadier rows keep 78% to 96% of their twins' knockouts: one point a night takes away about one knockout in eight
for a player who keeps it for the way out. That is inside the band set for it (70% to 97%: felt, but not a third of the
knockouts gone), so the pool stays at 1 and every one of the 21 checks stays on the list. The smoke row keeps 85% of the
Foundry steadier row's knockouts: this bot spends the second point on an event's entry roll (`steadied_used` 0.93 a
night), which helps clears (+7.0) more than survival (−3.1 knocked out). The steadies the bot never uses (0.2 to 0.4 a night) are nights
that ended before an eligible roll.

Where the point goes (`--checks`, pass % twin → steadier):

| Twin pair | `flee` | `sneak` | `head_home` | `search` |
|---|---:|---:|---:|---:|
| 3 → 156 | 41.3 → 56.4 | 37.4 → 45.2 | 83.6 → 85.5 | 72.7 → 73.6 |
| 6 → 157 | 42.6 → 59.6 | 40.6 → 50.0 | 82.6 → 83.3 | 61.5 → 63.7 |
| 8 → 158 | 44.2 → 62.9 | 39.6 → 41.3 | 81.2 → 82.7 | 73.4 → 74.7 |
| 16 → 159 | 42.7 → 53.4 | 48.2 → 49.1 | 84.6 → 87.1 | 61.9 → 63.2 |
| 18 → 160 | 42.7 → 52.8 | 49.8 → 50.9 | 84.9 → 86.5 | 73.2 → 74.6 |

Running from a fight carries most of it: a hurt bot steadies and its next roll is usually *Make a run for it*. `sneak`
is rolled 100 to 340 times a row and moves by 1 to 9 points (few rolls, other dice). `head_home` gains 0.7 to 2.5 points: at DC 4
it passes 85% of the time anyway, and the bot steadies only when hurt. A hurt bot whose next eligible roll is a search
spends the point there (`search` up 1 to 2 points), a limit of the bot rather than of the rule.

**Steadier gap (information, `matched.py`):** with Nerve in use the Foundry stays harder than the Annex: +4.3 KO
points careful (157 / 158) and +7.1 pushing (159 / 160), +5.70 together, against the gate's +3.75 on the rows that never
steady.

**Since [cover and guard](#cover-and-guard):** the tables and figures above are from the run before it. In the final
run the steadier rows keep 80% to 92% of their twins' knockouts (the smoke row 81%), still inside the band, and the
steadier gap is +6.80 (+5.5 careful, +8.1 pushing) against the gate's +4.48.

**Since the [dual attack](#dual-attack):** the handmade pair (3 → 156) reads 58.8 / 8.4 → 57.5 / 7.8 (93% of the
knockouts kept, inside the band); the SMG rows and the steadier gap (+6.80) are unchanged, against the gate's +4.22.

**Since the [loot ladder](#loot-ladder):** the steadier rows keep 77% to 91% of their twins' knockouts (handmade 3 → 156
56.5 / 9.6 → 59.6 / 7.4, 77%; the smoke row 84%), still inside the band, and the steadier gap is +6.35 (+5.8 careful,
+6.9 pushing) against the gate's +3.81.

## Margins

[Margins](rules.md#margins) turned five natural-die bands into clean and bad tiers, added five new ones, and gave a long
gun two dice (keep the worse) in a tight room. One run feeds this section (`--runs 4000 --digest --tally --checks`,
163 rows), against the same run on the code before it.

**Gate:** matched Foundry-over-Annex KO **+3.65 → +3.75** points at 4000 runs per row (+3.81 → +3.92 at `sim.json`'s
2000); all 20 pairs: Annex KO 42.85, Foundry 46.60, cleared 22.87 and 19.58. Every digest changed (the log names the
tier on each such roll).

**What moved:**

- **Bands into tiers** (*Draw a bead*, *Rummage around*, the hazard, *Feel your way blind*, *Hold your breath and
  dive*): at no modifier these are the old bands exactly. A probe with each threshold shifted by its own modifier
  reproduced all 162 table lines of the run before; with the real thresholds a light, a sickness, a stim or a trade's
  eye moves them, and that alone moved rows by 1.2 points at most (mean -0.03).
- **The new tiers** pay in alarm or a skipped owner check, never in health. Over all 162 earlier rows knockouts moved
  -0.22 points on average (sd 0.79). The largest moves are the random player's (Sump -2.9, Annex -2.7, Foundry -2.4,
  rows 23, 37, 2): it presses *Make a run for it* far more than the named players and breaks clean a quarter of the
  time. For scale, a run that changes no rule and only reshuffles every night's dice moves rows by sd 0.87, max 2.8.
- ***Ghost past*** was to lower the alarm by 1 on a clean pass as well. That cut the random player's knockouts by up to
  3.7 points, outside the reshuffle's spread, so the clean pass keeps only its line (gate +3.48 with it, +3.75
  without).
- **Long guns in tight rooms:** the named players swing a blade there, so only `shooter` and the random player reach
  the rule (on its own it left 159 of 162 rows unchanged, 0.9 points at most). Row 162 (every room tight, SMG,
  `shooter`, no blade): against the flat -2 it had before, shots hit 59.2% → 51.5%, cleared 17.3 → 14.4, KO 24.8 →
  26.4.
- **Nerve:** the steadier rows keep 78% to 96% of their twin's knockouts (inside the 70% to 97% band); steadier gap
  +5.70.

**Pass, clean and badly** (`--checks`, % of rolls as pass / clean or pass / badly; the named players' rows by area,
pinned tight rows left out; the random player for the two checks only it presses):

| Check | Sump | Annex Nine | Foundry | Commissary |
|---|---|---|---|---|
| `search` (clean: 2 finds) | 73.1 / 28.2 | 61.9 / 28.2 | 73.3 / 28.3 | 67.4 / 28.1 |
| `flee` (clean: no alarm) | 36.0 / 7.8 | 42.2 / 14.0 | 42.8 / 14.4 | (64 rolls) |
| `sneak` (clean: own line) | 60.0 / 31.8 | 57.3 / 29.1 | 57.6 / 29.6 | 48.0 / 21.9 |
| `commissary_hide` (clean: alarm -3) | | | | 69.8 / 41.6 |
| `pick` (clean: no owner) | 50.8 / 23.3 | 51.6 / 22.7 | 50.8 / 22.3 | |
| `feel` (badly: bleeds) | 62.2 / 6.3 | 62.5 / 6.3 | 62.0 / 6.0 | |
| `dive` (badly: bleeds) | 56.2 / 9.0 | | | |
| `aim`, random player (clean: +5) | 90.6 / 33.6 | 90.6 / 34.1 | 90.8 / 33.7 | |
| `force`, random player (badly: +2 alarm) | 77.3 / 7.9 | 77.6 / 5.8 | 79.2 / 5.7 | |
| `shoot`, row 162 (two dice in every room) | | | 51.5 | |

A search's 28% clean is the old natural-16 band: 25% on the die, 28% once the simulated luck (50) rerolls half the low
faces. The named players carry no light, so their margins move only with stims, sickness and the like.

## Cover and guard

[Cover](rules.md#fighting) now stops shots, not blows: against a blow from an enemy close to you it gives nothing. A
melee weapon in hand can [guard](melee.md#guard) instead (a d20 against 6, 9 or 13 by the weapon's length; +4 against
close blows for the coming enemy turn; a turned blow opens the attacker to +3). The simulated players changed with it:
every named player with a cover rule takes cover only against an aimed shot, and every one but `shooter` guards
against a telegraphed heavy blow, on the same coin flip. Four runs at 4000 per row split what moved why:

| Run | Gate (points) | Mean KO move (points) | Largest KO moves |
|---|---:|---:|---|
| Before (margins) | +3.75 | | |
| Cover nerfed, players unchanged | +4.11 | +0.73 | Foundry SMG pushing (36) 42.1 → 45.9; Foundry handmade careful (42) 33.7 → 37.1 |
| Players cover only against aimed shots | +3.34 | −0.98 | Sump knife pushing (20) 42.2 → 36.7; Sump ranch pushing (88) 33.9 → 29.3 |
| Players guard against heavy blows (final) | **+4.48** | +0.73 | Foundry laden pushing (79) 40.4 → 44.9; Sump fence pushing (90) 27.3 → 23.7; Foundry SMG `steadier_p` (160) 34.8 → 38.2 |

Mean moves are against the run before the change (each of the 163 earlier rows; sd 1.20 for the final run). **Gate:**
matched Foundry-over-Annex KO **+3.75 → +4.48** points at 4000 runs per row (+3.92 → +4.55 at `sim.json`'s 2000); all
20 pairs: Annex KO 43.63, Foundry 48.10, cleared 21.96 and 18.26. Every digest changed.

Rows `163–166` replay the careful player's two reference rows with each half of the change (% cleared / knocked out):

| Careful player | Foundry SMG (8) | Sump knife (10) |
|---|---:|---:|
| Before | 30.2 / 23.9 | 19.0 / 15.2 |
| Cover nerfed, cover still taken against heavy blows, no guard (`careful_oldcover`, 163 / 165) | 28.0 / 25.5 | 17.3 / 16.3 |
| Cover only against aimed shots, no guard (`careful_noguard`, 164 / 166) | 33.6 / 21.9 | 21.9 / 14.4 |
| Final: also guards against heavy blows | 27.9 / 25.5 | 17.5 / 16.0 |

Taking cover against a brute's heavy blow now wastes the turn, and the simulated players that stop doing it clear more
and fall less than before the change. Guarding on a coin flip against every heavy blow gives most of that back: a turn
spent guarding is not spent shooting, and the combat knife every kit carries guards at 9 (60%), so its guard fails two
times in five. The final careful player plays almost exactly as the one who still takes cover against heavy blows. The
gate rises because the Annex's knife-and-gun rows lose less to it than the Foundry's. A player who picks the moment, or
guards with a long weapon (at 6), does better than these rows.

Tally (4000 runs): `guards` / `blocks` a night 0.78 / 0.13 on the Foundry SMG careful row, 0.66 / 0.10 on the Sump
knife careful row, 0.30 / 0.05 on the Annex knife careful row, 0.58 / 0.09 averaged over every row; 0 in rows whose kit
has no blade (`fence`, `fence-lamp`, `smg-noblade`) or whose player has no guard rule (`shooter`, `lifter`,
`163–166`). ButcherHunt's checks all pass; 18 of its 25 digests changed, and its gun rows lose most (the Butcher's
blows ignore cover now): its re-measure belongs to that pack.

**Guard only against a coming blow.** *Guard* was offered whenever anyone was close, so also against a close enemy
about to shoot (a DEAD-EYE SHOT) or with no attack coming (staggered, bracing, fleeing), where it turns nothing. It is
now offered only while a close enemy's coming attack is a blow (`values.coming_blow`). The named players guard only
against a heavy blow, which is always a blow, so every named row plays as before, table line and digest byte for byte;
only the 13 random-player rows move (it presses what it is offered), guarding about half as often in the Annex
(`guards` 0.54–0.56 → 0.25–0.28 a night), a quarter less in the Sump and the Foundry, with `blocks` within ±0.02.
Gate at 4000 runs per row: **+3.81 → +4.26** points (Annex KO 43.67 → 43.39, Foundry 47.49 → 47.65), moved only by the
random pairs. All checks pass; ButcherHunt's 29 digests are unchanged.

## Dual attack

[Two weapons](melee.md#two-weapons) in hand give one press with both: *Fire both* (two short guns, each shot -3),
*Strike with both* (two blades, both swings at full odds) and *Strike and shoot* (the blade, then a shot at -3). Every
named simulated player presses one first whenever it is offered ([Testing](testing.md)); `careful_nodual` is `careful`
without them, the floor. Only a short gun and a blade, two short guns or two blades pair, so of rows `0–166` only the
handmade family (`handmade`, `hm-dose`, `light`, `random1`, `random2`) and the random player can change: 31 rows.
Every SMG and shotgun kit (reach 7) and every one-weapon kit plays as before, table line and digest byte for byte.
Staged at 4000 runs per row:

| Run | Gate (points) | Rows moved | Largest KO moves (points) |
|---|---:|---:|---|
| Before | +4.48 | | |
| `shoot` and `melee` split into shared pieces, no new button | +4.48 | 0 | |
| The three buttons, pressed only by the random player | +4.45 | 13 | Sump random (23, 33, 0): 66.1 → 60.4, 65.3 → 60.0, 65.4 → 61.6 |
| Named players press them first (final) | **+4.22** | 31 | Sump handmade pushing (13) 21.3 → 16.7; Sump handmade careful (3) 11.4 → 8.4 |
| Rows `167–174` appended | +4.22 | 0 | |

Mean KO move over the 31 rows −1.78 points. **Gate:** matched Foundry-over-Annex KO **+4.48 → +4.22** points at 4000
runs per row (+4.55 → +4.07 at `sim.json`'s 2000); all 20 pairs: Annex KO 43.45, Foundry 47.67, cleared 22.19 and
18.55. ButcherHunt's checks all pass; only its two random-player rows moved (its named players name no dual id yet).

Rows `167–174` against their twins on the same seed (cleared / knocked out %, credits found a night; dual presses and
second rolls a night):

| Row | Twin | Twin | Row | Duals / second rolls |
|---|---|---:|---:|---:|
| Sump, two pistols, careful (167) | pistol and knife (3) | 56.5 / 9.6, 98 | 38.7 / 3.6, 77 | 3.57 / 2.83 |
| Sump, two pistols, pushing (168) | pistol and knife (13) | 74.0 / 17.3, 122 | 59.8 / 24.7, 108 | 3.70 / 2.96 |
| Foundry, two pistols, careful (169) | pistol and knife (42) | 5.4 / 34.3, 68 | 4.3 / 21.7, 72 | 3.68 / 3.34 |
| Sump, two knives, careful (170) | one knife (10) | 17.6 / 15.5, 23 | 48.3 / 10.3, 73 | 5.48 / 4.82 |
| Sump, two knives, pushing (171) | one knife (20) | 37.0 / 42.8, 52 | 78.6 / 14.9, 121 | 6.86 / 6.05 |
| Foundry, two knives, careful (172) | one knife (43) | 4.0 / 21.5, 17 | 7.1 / 23.7, 41 | 4.59 / 4.29 |
| Sump, pistol and knife, no dual (173) | with dual (3) | 56.5 / 9.6, 98 | 50.8 / 11.3, 90 | 0 |
| Foundry, pistol and knife, no dual (174) | with dual (42) | 5.4 / 34.3, 68 | 4.5 / 36.3, 57 | 0 |

- **Pistol and knife (*Strike and shoot*):** the handmade player gets the most from it in the Sump: careful, 5.7 points
  more cleared and 1.7 fewer knocked out than the same player who never presses it (3 against 173), and 0.9 / 2.0 in
  the Foundry (42 against 174). A close turn that was one shot is now a swing at full odds and a shot at -3. When they
  came in, rows 173 and 174 played rows 3 and 42 as they were before the dual attack, digit for digit: an offered button nobody presses
  rolls nothing.
- **Two pistols (*Fire both*):** against the pistol-and-knife twin, the pair clears less (Sump careful 56.5 → 38.7,
  pushing 74.0 → 59.8): two rounds a press out of the kit's twelve, both at -3, empty it in half the presses, and a
  dry pair has no blade to fall back on. The careful player's head-home rule counts rounds left (`val.shots_left`), so it
  leaves sooner and is knocked out less (9.6 → 3.6 in the Sump, 34.3 → 21.7 in the Foundry); the pushing one fights on
  and is knocked out more (17.3 → 24.7).
- **Two knives (*Strike with both*):** the largest move: a second free swing doubles a knife's turn. Sump careful 17.6 /
  15.5 → 48.3 / 10.3 and pushing 37.0 / 42.8 → 78.6 / 14.9, past the pistol and knife pushing (74.0 / 17.3); the
  Foundry careful row gains little (4.0 / 21.5 → 7.1 / 23.7). Both swings at full odds is the ruled shape, so a pair of
  blades is now the Sump's strongest cheap kit; if that needs answering, the swing side is where to look (a heavy tag
  was ruled out for now).
- **Second rolls:** 79% to 93% of dual presses roll their second weapon (`dual_seconds / duals` 0.79 to 0.93 in
  `167–172`); the rest dropped the last enemy with the first roll, or left only someone at range for a blade.

## The paper

[The paper](news.md): the game's news on the map, in tonight's run, and the night's story in tomorrow's paper. Staged at
4000 runs per row:

| Run | Gate (points) | Rows moved (table line) | Digests moved |
|---|---:|---|---|
| Before | +4.22 | | |
| The `news_*` values and the paper's cards | +4.22 | none | none |
| What a story does to the night | +4.22 | `115` | `115` |
| The Foundry's watch at the cordon | +4.22 | `117`, `119` | `117`, `119` |
| The night's story filed | +4.22 | none | all 175 (the digest hashes published stories) |
| Rows `175–188` appended (final) | **+4.22** | none | none |

**Gate:** matched Foundry-over-Annex KO **+4.22** points at 4000 runs per row, as before (+4.07 at `sim.json`'s 2000, as
before); all 20 pairs unchanged, since no paired row pins a news story or stores an Annex inquiry. ButcherHunt's
digests are identical (it uses the fighting and consumables kits, not the night kit).

- **Neutrality:** every effect reads a `news_*` value that is 0 without a `news:` pin, and every gated loot entry or
  encounter is left out before the weighted roll, so rows without a pin play as before, digest for digest. Row `115`
  (Annex Nine in a blackout, the one existing row with a pin) moved: the Annex patrol's hide is 2 easier in the dark,
  35.2 / 18.6 → 36.2 / 18.6 (cleared / knocked out, %). In play the Annex is shut in a blackout, so the effect matters
  on the other two areas, where only a hunting watch offers the hide.
- **The watch at the cordon:** rows `117` and `119` (the Foundry with a stored Annex inquiry) meet the empty post on
  12% of nights (tally `watch_pulled` 0.12): 32.7 / 24.8 → 32.8 / 23.5 and 31.8 / 24.5 → 33.0 / 24.0.
- **The night's story** draws no dice: its angle is a `cond` on the night's counts, never `variants`, so every table
  line stayed and only the digests moved.

Rows `175–183` against their base row on the same seed (cleared / knocked out %, mean finds a night, credits found):

| Story | Row | Base | Base | Row |
|---|---|---|---:|---:|
| Water, Sump | 175 | 3 | 56.5 / 9.6, 8.28, 98 | 57.6 / 9.8, 8.27, 100 |
| Water, Sump, the water merchant | 176 | 131 | 17.5 / 17.0, deals 0.43 | 17.5 / 16.7, deals 0.42 |
| Hunger, Sump | 177 | 3 | 56.5 / 9.6 | the same, digest too |
| Medicine, Sump | 178 | 3 | 56.5 / 9.6 | the same; digest differs |
| Medicine, Annex Nine | 179 | 6 | 34.0 / 18.6 | the same; digest differs |
| Evidence, Annex Nine | 180 | 6 | 34.0 / 18.6, 177 | 27.7 / 20.4, 163 |
| Builders, Foundry | 181 | 8 | 27.5 / 25.6, 8.10, 251 | 24.3 / 25.9, 7.98, 248 |
| Power, Foundry | 182 | 8 | 27.5 / 25.6 | the same, digest too |
| Blackout, Sump | 183 | 3 | 56.5 / 9.6 | the same, digest too |

- **Water** gives the Sump more water and less of everything else a find could have been, so the careful handmade
  player's night barely moves (56.5 / 9.6 → 57.6 / 9.8, within noise). The water merchant offers the stranger water (`give_water`).
- **Evidence** is the one story that bites: the alarm at 2 from the first room costs the careful `smg-5med` player 6
  points of clears and 1.8 more knocked out in Annex Nine (`180`).
- **Builders** bring the looter crew from the second floor; the Foundry's knockouts barely move (25.6 → 25.9), and it
  clears 3.2 points less.
- **Medicine** changes which item a supplies find is (fewer bandages), not how many finds there are, so the table line
  holds while the digest moves.
- **Hunger, power and the blackout** change nothing for these players: the careful handmade player carries no food to
  give or lure with, and at security 0 the Sump's and the Foundry's watch offer no hide. They are reached by other
  players and standings (a hunting watch at -50 or less, the trades' food kits).
