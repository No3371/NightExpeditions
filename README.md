# Night Expeditions Reborn

Night Expeditions rebuilt as data on the [Expedition Framework](../ExpeditionFramework/README.md). Everything that makes
it Night Expeditions is in `ExpeditionFramework/*.json` and `Localization/`. `src/` holds an IMod class, there because the game
lists a mod only if it ships a DLL with one, and the debug panel's self-tests (see Testing). `dotnet build -c Release` builds it and installs the mod.

Status: 0.1.0. The content loads and plays in the simulator and in the game.

The original Night Expeditions mod is separate and unchanged. Both add the same three destinations, so enable only one.

## Files

| File | Contents |
|---|---|
| `ExpeditionFramework/main.json` | Lists the other files and the debug panel's test kit |
| `rules.json` | Item groups, item stats, shared values (the melee model among them) and effects, statuses |
| `kit.json` | What you can always do: press on, search, heal, reload, head home |
| `combat.json` | Fighting: attacks, enemy intents and behaviors |
| `enemies.json` | The 23 enemies, including each boss's weak point and the rival |
| `loot.json` | Loot tables |
| `events.json` | Room events and the peddler |
| `areas.json` | Rooms, encounters, the shared area template, and the Sump, Annex and Foundry |
| `Stories/main.zoh` | The ZoH Framework story: ordinary customers pass on the pack's intel as small talk |

## Ledger of the Night

Each night keeps four counts of how you played it. They only choose which lines you read: no roll, DC, loot count or
alarm value reads them, so they leave the balance table below as it was.

| Count | Goes up when you |
|---|---|
| Mercy (`run.ledger_mercy`) | spare someone who surrendered, give the stranger something or share food with them, feed animals in a standoff, or hand back what someone came to claim, or leave someone you knocked out where they fell |
| Greed (`run.ledger_greed`) | finish someone who surrendered, take the gear of or finish someone you knocked out, rob the stranger or the peddler, pay for a slot pull (the free ticket doesn't count), or search on with six or more finds already in the bag |
| Noise (`run.ledger_noise`) | raise the alarm, by every point raised. It never goes down, even when the alarm does |
| Debts (`run.ledger_debts`) | pay a bribe or offer smokes in a standoff, or have someone come for what you took. Handing it back settles one |

Three places read the night back, each taking the first case that holds:

- **Boss intro:** one line after the boss's own. Mercy and 3 or more greed together, then greed (3 or more), mercy,
  debts, and noise (8 or more, unless the boss already heard you coming). A night with none of these adds no line.
- **Final room:** when the boss is beaten, or when you search the room the boss left. The same order, with noise at 12
  or more, then a quiet night (noise 3 or less), then an even one.
- **Night log:** a line after the night's own, in the same order as the final room. A knocked-out night already
  says what was lost, so its ledger line only says how you played (never "quiet").

### Across nights

At the end of every night, knocked-out nights included, the four counts add into totals kept in your save
(`memory.ledger_mercy`, `memory.ledger_greed`, `memory.ledger_noise`, `memory.ledger_debts`). They only grow, and a new
game starts from none. The boss intro reads them: when tonight's greed, mercy, debts or noise line would play and earlier
nights already add up to twice that line's threshold (greed 6, mercy 2, debts 2, noise 24), the boss intro gives an
"again" line in its place, such as "This isn't the first time you've let someone walk away, or the second." Your third
act of mercy is the earliest it can come. Mixed nights keep their own line.

## The rival

The first rogue enforcer who walks away from you becomes Kade, and from then on he remembers you. Walking away means he
runs (on his own, or when he sees someone beside him drop), you let him go after he gives up, or he is still standing
when you are knocked out or get away from the fight. An enforcer you kill before then is simply dead, and the next one
gets the chance. Until Kade exists, a night plays exactly as it would without him.

On later nights in the Annex and the Foundry, each room fight from the third room on has a 25% chance to be Kade in
place of whoever was there, at most once a night: about one night in four there. His first line says how your last
meeting ended (he ran, you let him go, you put him down, or he got the better of you), and the first time he comes back
he gives his name. He fights like any rogue enforcer, with two differences: he is never caught off guard, so an ambush
gets no free turn on him, and he never gives up. Hurt, he runs or shouts for help instead. When you put him down he
lives, and he comes back another night. If the hit that put him down was non-lethal, his next line notes you
didn't kill him.

Your save keeps him in `memory.rival_met` (the nights you met him), `memory.rival_fled`, `memory.rival_spared`,
`memory.rival_beaten` and `memory.rival_won` (how those meetings ended), `memory.rival_last` (the latest ending) and
`memory.rival_soft` (1 when the latest time you put him down was a non-lethal hit, otherwise 0). A
meeting you got past by bribing, sneaking, throwing smokes or baiting him still counts in `rival_met` but records no
ending, so `rival_met` can be more than the endings added up. A new game has no Kade. He adds nothing to the Ledger of the Night beyond what any fight does: letting him go is mercy
like any other spare, and running from him makes the same noise as running from anyone.

## Melee weapons

A melee weapon's damage die and hit bonus come from what the game reports about the weapon itself (the framework's
weapon facts: `cells`, `reach`, `price`, `purposes`), not from a list of item ids, so a melee weapon from any other mod
gets numbers too. The model is four `values` in `rules.json`:

| Value | Formula | Meaning |
|---|---|---|
| `melee_sides` | `(cells + 2 * reach + 2) / 3`, kept between 3 and 12 | The damage die. Bigger is better; reach, the long side, counts twice |
| `melee_bonus` | `1 - purposes - makeshift + melee_price`, kept between -2 and 2 | To hit. A weapon that is only a weapon hits best |
| `melee_price` | -1 under 32 credits, +1 from 256, else 0 | A small step per factor of eight in price, since price is not all performance |
| `melee_reach` | +1 when rushing in with a reach of 6 or more | Rushing in costs 2 to hit; a long weapon gets 1 of it back |

`purposes` counts the game's other main uses: a crowbar is also a tool, a kitchen knife also a household good, a box
cutter both. `makeshift` is a tag NER gives the glass shiv and the lead pipe, the game's makeshift junk weapons; the game
reports that grade under no tag or fact. Contraband (stun baton) and the stun gun's midline grade cost nothing. Stun
weapons keep the framework's `stuns` and NER's `non_lethal` tag.

Curated numbers go in any pack's `item_stats`:

- `ne_sides` above 0 replaces the model: the weapon swings `ne_sides` with `ne_bonus` (0 when not given) as they are.
- `ne_sides_adj` and `ne_bonus_adj` add to whichever numbers the weapon has.

The model never reads `sides` or `bonus`: the framework's `main.json` gives every melee weapon `sides`, so having one
says nothing about whether anyone chose it. A bonus can't switch itself on either, because a prop nobody set reads 0,
which is also a real bonus; so `ne_sides` switches both. When two melee weapons are in hand, the one with the higher die
plus bonus swings, as before.

| Weapon | Cells, reach | Price | Other uses | NER | Framework's table |
|---|---|---|---|---|---|
| Glass shiv | 3, 3 | 8 | makeshift | d3 -1 | d3 +0 |
| Box cutter | 4, 4 | 28 | tool, household | d4 -2 | d3 +0 |
| Skinning knife | 4, 4 | 100 | | d4 +1 | d4 +1 |
| Kitchen knife | 5, 5 | 45 | household | d5 +0 | d4 +0 |
| Combat knife | 5, 5 | 75 | | d5 +1 | d6 +1 |
| Lead pipe | 6, 5 | 15 | makeshift | d6 -1 | d6 -1 |
| Crowbar | 6, 6 | 75 | tool | d6 +0, reach | d6 +0 |
| Hatchet | 6, 4 | 55 | tool | d8 +0 (`ne_sides_adj` 3) | d8 +0 |
| Tazer | 6, 3 | 100 | | d4 +1, stuns | d3 +0, stuns |
| Stun baton | 6, 6 | 165 | | d6 +1, stuns, reach | d4 +1, stuns |
| Meat cleaver | 8, 5 | 65 | household | d6 +0 | d6 +0 |
| Combat machete | 9, 9 | 185 | | d9 +1, reach | d8 +1 |
| Stun gun | 10, 4 | 250 | | d3 +1, stuns (`ne_sides` 3, `ne_bonus` 1) | d3 +1, stuns |

The hatchet's head is weight its outline doesn't show, so it gets 3 more sides back to its d8. The stun gun's bulk is
its battery and grip, not a striking edge, so it keeps its d3. The cells and reach above were measured in the game with
the debug panel's "Expeditions: log melee weapon facts".

## Non-lethal takedowns

A hit is soft when it comes from a gun or a round tagged `non_lethal`, a melee weapon tagged `non_lethal` or with the
`stuns` stat (tazer, stun baton, stun gun), or bare fists and a gun butt. A soft round takes armor off first and then
halves what is left, and may stun. A person who is not a boss and not Kade, brought to 0 health by a soft hit, is out
cold, not dead: they give no kill and drop nothing yet. Animals and machines are still only stunned, and a boss put down
softly gets its own line but otherwise goes down as before (it counts as a kill and drops its loot).

After a won fight, you choose what to do with everyone you knocked out (after the surrender choice, when both
happened):

| Choice | Ledger | City | Kade | Comes back | Loot |
|---|---|---|---|---|---|
| Take their gear | Greed +1 | Lower level -0.25 | An enforcer walks away: he can become Kade | Yes, like someone who ran | Yes |
| Leave them be | Mercy +1 | Nothing | An enforcer walks away: he can become Kade | No | None |
| Finish it | Greed +1, alarm +2 | Lower level -0.25 | Counts as a kill | No | Yes |

Each choice counts once for the whole group. Leaving the fight any other way (losing, fleeing, running with smoke, being
knocked out) counts nothing: no mercy, no kill. In the Annex, a night with at least one person left alive that way and
nobody killed adds +0.25 to security once at the end of the night. Enforcers rarely carry 10mm non-lethal rounds.

### Making an item non-lethal from another pack

Combat never names an item. Add `{"item_stats": {"my_taser": {"tags": ["non_lethal"]}}}` in that pack's own data
(an item the game doesn't type as a melee weapon also needs `melee`; its die and bonus come from its facts, see Melee
weapons), and its hits knock people out: no change to NER or the framework. NER does
the same for `tazer`, `stun_baton` and `stun_gun`; Gunsmith Expansion's `gsx_ll_pistol` and `gsx_riot_gun` already work
this way.

## The city hears

At the end of every night, knocked out or not, what you did there can reach the city's factions and move your
reputation with them, the same reputation the game's own events, trades and perks use. NER moves these:

| What you did that night | Faction | Amount |
|---|---|---|
| Spared, fed or helped someone (the Ledger's mercy) | Lower level | +0.25 each |
| Robbed a stranger, finished off people who gave up, or robbed or finished someone you knocked out | Lower level | -0.25 each |
| Paid a bribe or handed over smokes in a standoff | Black market | +0.25 each |
| Robbed the peddler | Black market | -1.0 (the game doubles black market losses) |
| Beat the Annex boss | Security | +0.5 |
| A loud night in the Annex (half the district heard you) | Security | -0.75 |
| In the Annex, knocked someone out and killed nobody | Security | +0.25 |
| Beat the Foundry boss, whichever it is | Upper level | +0.5 |
| Beat the slag leader, the workers' boss, in the Foundry | Revolution | -0.5 |

Each faction settles at most once a night, and only if it hears: a rolled chance of 40%, plus 5% per point of the
night's noise up to +30%, plus 15% on its own turf (the Sump for the lower level, the Annex for security, the Foundry
for the upper level and the revolution) or 20% for the black market when you met the peddler that night, minus up to
30% as a faction loses interest in this week's gains (gains only), halved for a gain when you were in the same area the night
before, and never below 10% or above 90%. A night nobody hears changes nothing and logs nothing. Heard, the amount is
rolled between 75% and 125% of the table and capped at 1.5 points per faction per night. Gains also have a weekly
budget of 2.0 points per faction (the week is the game's day / 7) and stop at a standing of 100; losses are never cut by
either, so a bad night that is heard always costs. The amounts sit on the trade scale (a 200-credit sale is +0.5), well under the
game's own events. Each change logs its own night log line saying who heard.

The city's standing also colors four scenes, each only past 50 either way:

- The peddler, at black market 50 or more, greets you as a regular (and is friendly); at -50 or less keeps the cart
  half shut (and is wary). Neither ever refuses to trade; a robbery that night still wins over both.
- A patrol, at security -50 or less, is calling your name and the hide check is 12; at 50 or more they look away and
  it is 5; otherwise it stays 8.
- In a standoff against rogue enforcers only, at security 50 or more, you can talk them down: a d20 check against 7
  that sends them off like a bribe, without paying, or starts the fight.
- A stranger, at lower level 50 or more, knows you and doesn't beg: you can hear them out for what is in the next
  room (or who holds the last one), and robbing them is still offered. At -50 or less they slip away before you
  reach them, and only moving on is left.

Three factions also put a card on the map, rolled with the day's other cards at 50% a day, so a change in standing
shows on the next day's map:

- Security at -50 or less, on Annex Nine: a sweep. The alarm starts at 2 and a patrol waits at a random room on the
  way (with the hunting patrol's hide check of 12).
- Black market at 50 or more, on every area: a peddler waits at a random room on the way.
- Lower level at 50 or more, on the Sump: a stranger who knows you waits at a random room on the way.

A card's room only goes where the street's own room card left space, and like any forecast room it can be picked
over first. The upper level and the revolution have no card.

The map shows at most half an area's rooms in cards a day, rounded down: two in the Sump, three in the Annex and the
Foundry (`intel_max` in `areas.json`). When more come up, the city's cards stay first, then the boss rumour, then room
tips, so a city card still shows on its 50% days and a crowded day loses a room tip first. At a standing of 0 only the
Sump ever has more, on about one day in ten (the boss rumour and two room tips); that day it shows one tip.

At a standing of 0 nothing here changes a night. Your save keeps the weekly budget in `memory.rep_week`,
`memory.rep_gain_lower`, `memory.rep_gain_black`, `memory.rep_gain_security`, `memory.rep_gain_upper` and
`memory.rep_gain_revolution` (gains this week, in hundredths; the revolution's stays 0, since no night pleases it), and
the last night's area in `memory.rep_last_area` (1 Sump, 2 Annex, 3 Foundry).

## Customer rumours

With [ZoH Framework](../ZohFramework/README.md) enabled, the map cards above come from people instead of appearing
on their own: a regular customer you have traded with mentions one rumour, after the finished deal or, when you send
them away with business still open, on the way out, and that card is on the area's map card from that moment. A
customer you make no deal with says nothing. Every intel slot in `areas.json` is `told`,
so on a day nobody passes anything on, nothing shows. Each customer talks at most once a day, about 60 in 100 of the
eligible ones you trade with do, and the framework hands out no more cards than the day's roll would have: the slot's
own odds are its daily budget and `intel_max` still caps the area. A day with little trade shows fewer cards.

When customers talk, and how often, is the `at` map in the header of `Stories/main.zoh`:

```zoh
smalltalk: { "at": { "done_after_deal": 60, "dismiss_after_deal": 60 } };
```

Each name is a moment of the visit and its number is the percent chance that a customer who reaches that moment passes
a rumour on there. `done_after_deal` runs `@smalltalk_done` at the customer's goodbye and `dismiss_after_deal` runs
`@smalltalk_dismiss` when you send the customer away, each only if a deal was made with that customer during the
visit. A visit with a deal ends through one or the other, so with both at 60 about 60 in 100 such customers talk.

- To make rumours rarer or more common at one moment, change its number (1 to 100). 0, or leaving the name out, turns
  that moment off.
- To let rumours come at any time, name the plain moments instead, for example
  `{ "arrive": 20, "done": 60, "dismiss": 60 }`. Customers then also open the visit with a rumour, before any
  business, and pass one on when sent away without a deal, so more of the day's rumours get told. The five names are
  `arrive`, `done`, `dismiss`, `done_after_deal` and `dismiss_after_deal`; `done` beside `done_after_deal` makes the
  second pointless and ZoH Framework warns about it.

Editing the map is all it takes: `@smalltalk_arrive` and its five lead-ins stay in place, unused while `arrive` is not
in the map, and `tools/rumour_keys.py` and the in-game self-test read the map. The map needs a ZoH Framework that reads
this shape; an older one does not, and this story's small talk is then off.

Without ZoH Framework, or with an Expedition Framework that does not offer `/ef.rumour`, nothing changes: the cards
roll at the start of the day as described above. ZoH Framework is not a prerequisite of this mod; it finds the story by
the file.

The lines are in `Localization/*.csv` under "Customer rumours", one per card: `rumour_<area>_<slot>_<pick>` (the
peddler the street talks about and the peddler asking after you are different cards). Before the rumour the customer
says a lead-in, one of five per moment picked at random: `rumour_lead_<moment>_1` to `_5`, with `arrive`, `done` or
`dismiss` for the moment. A new pool entry needs its line: `python tools/rumour_keys.py` lists what is missing. Another
lead-in needs its line in both languages, the `/rand 1, 6;` of all three entries in `Stories/main.zoh` raised, and the
count in `tools/rumour_keys.py` and `src/SelfTest.cs`; the script fails when they disagree.

## Set pieces

About one night in three, one floor of the Sump is a set piece in place of the usual roll: the second, third or fourth
floor, never the first, and at most one a night. A dry ledge takes 2 off the alarm and gives one search, but the next
floor's roll gets +2, since the water carries sound ahead of you (on the last floor before the boss it is a plain rest,
as the boss room never rolls). Rising water is the area's hazard, 1 harder, with a
search if you clear it by 5. A rat warren is a fight that skips the standoff (rats, or rats and a scav from the third
room on), then two searches of their hoard. The map never hints at them. A forecast room scheduled at that depth still
takes the room (so does the crowd a blown door brings, which the Sump never has), and that night has no set piece; with
map cards in play that is a little less than one night in three that gets one. A late
arrival or the peddler's quiet stretch waits for the next plain floor. Set pieces are in `areas.json` (`ne_sump` layout and `set_pieces` pool);
the Annex and the Foundry have none yet.

## Testing

From the `ExpeditionFramework` folder:

```bash
dotnet run -c Release --project tools/EfSim -- run ../NightExpeditionsReborn --runs 4000
```

`ef-sim` reads this pack's `sim.json`: the kits, the careful and greedy (boss-pushing) players, and which area, kit and
player combinations to play. It loads the pack through the real loader, fails on any missing text key, plays every
row, and checks that each listed option gets offered, plus the packing and Gunsmith loot cases. A kit item has no shape
or price, so each kit's combat knife carries the facts the game reports for it as props (5 cells, reach 5, breadth 1,
price 75, no other kinds or purposes) and swings the same d5 +1 as in the game. Use at least the
default 2000 runs: with few runs, a rare option can go unoffered by chance. The simulator rolls luck at 50%; in the
game it's usually 0 to 15%.

The rows seeded 2001 to 2016 test memory, reputation and the map cards. The first 23 start every run with an empty save,
reputation 0, day 0 and no map cards, so nothing below changes the balance table.
The first eight carry or seed memory. Sump, carried from empty: the ledger totals grow. Annex, not carried, starting
every night with high totals: the boss's "again" lines come up. Annex in a row from no rival: an enforcer walks away,
Kade comes back, is beaten and sometimes wins or runs, and `memory.rival_soft` stays 0 (a knife-and-gun kit never puts
him down softly). Foundry in a row after you let Kade go once: `memory.rival_spared` stays 1 (a surrender would count
as a second spare). Annex in a row with a random player: the lower level's weekly gain lands (at least 1) and never
passes the budget of 200, security's and the black market's stay within it, the upper level gains nothing, and the
last area is the Annex; the row plays day 0, so its week never turns over. Then three Annex rows with `pack_baton`, a
fictional melee item tagged `non_lethal` with no `stuns`, standing in for another pack's item (its facts, 6 cells,
reach 5, price 300, read as d6 +2): careful, Kade is beaten
at least once and `memory.rival_soft` ends at 1; greedy, a soft takedown books security gain (at least 1, at most
200); the finisher bot, which kills what it downs, keeps security's gain within the budget.
The next eight use the row keys `game`, `days`, `intel` and `expect` (see the framework's testing docs). Two Annex rows
set security and the black market to 80 and to -80 and roll the map cards: at 80 the black market's card shows and
security's never does, at -80 the other way round, and the boss and rooms forecasts show at least once; the in-run
standing reads past 50 are played but not asserted. A carried Sump row at lower-level 150 shows the lower level's card and never books a
gain (none above 100); a Sump row at -80 shows neither the lower level's nor the black market's card. An Annex row
plays nights in a row from day 6: the week counter moves on (`memory.rep_week` at least 1; not which week) and the
upper level never moves. A Foundry row plays nights in a row: the upper level only gains and the revolution only loses.
Two Annex rows pin the weekly budget. At day 14 with `memory.rep_week` seeded 0 and `memory.rep_gain_upper` seeded 150,
the first night starts week 2 and clears every budget: `memory.rep_week` ends at exactly 2 and the upper level's budget
at exactly 0 (the Annex gives it nothing to gain). That row stays on day 14, so its result doesn't depend on the run
count. With the day unchanged, security's and the lower level's budgets seeded at 150 never drop and never pass 200,
and the week stays 0.
The stranger's reads at 80, -80 and 0 are still checked by hand on a scratch copy with a bot whose first rules act
only in the stranger's scene (the copy gives that event its own scene name).
`run --tally` adds a table of four counters per row, averaged at the end of each run (sim.json `tally`): `fights`, every
fight entered, the boss's included (a standoff slipped or talked out of is not one); `kills`; `found_items`, items found;
`credits_found`. They are run variables, which `--digest` leaves out, so adding a counter changes neither the table nor
the digest lines.
The rows seeded 2017 to 2019 pin one Sump set piece each on every night (dry ledge, rising water, rat warren; handmade kit,
careful player), by starting the save with `memory.ne_sim_set_piece` at 1, 2 or 3. That memory key exists for ef-sim
only; in the game it is 0 and the set pieces come up at their normal odds. Every night's end (`run_end`) writes the key
as 0, so a save carries one extra number under this pack's memory.
The last 15 rows are Foundry twins of the Annex rows the Foundry had no row of its own for: the handmade and knife kits
with both players, then one twin of each Annex row seeded 2002 to 2016, with the same kit, player, memory start and
carry, `days`, `intel` and `game`. Only the area, the seed and the `expect` blocks differ (1092 careful and 1091
pushing for the plain rows, 2020 to 2030 for the rest). Six twins carry their Annex row's `expect` unchanged, because
it holds in the Foundry too: `runs[46]`, `[47]`, `[49]`, `[51]`, `[52]` and `[56]`. The other five (`runs[48]`, `[50]`,
`[53]`, `[54]`, `[55]`) check nothing: their Annex `expect` asserts Annex turf (its last area, which level gains, its
`word_security` patrol), and the Foundry answers differently. With them every Annex row has a Foundry row set up the
same way, so the two areas compare like for like (see Foundry against the Annex below).

The pairing rule: each Foundry twin is its Annex row with the area, seed and `expect` changed. The 20 pairs, as
`runs[Annex]` and `runs[Foundry]`: 1/2, 5/42, 6/8, 7/9, 11/43, 15/44, 16/18, 17/19, 21/45, 24/46, 25/47, 27/48,
28/49, 29/50, 30/51, 31/52, 32/53, 35/54, 37/55, 38/56. `tools/matched.py` compares them from a `run --digest --tally`
output: it stops with an error if a pair differs beyond area, seed and `expect`, or an Annex row has no pair, then prints
each pair's gap and the matched means, and exits 1 if the matched knock-out gap is under 3 points. It is a script beside
the pack rather than a pack file, so the build never installs it; it needs Python 3, and its pair list names rows by
position, so a row added or moved in `sim.json` needs the list updated. From the `ExpeditionFramework` folder:

```bash
dotnet run -c Release --project tools/EfSim -- run ../NightExpeditionsReborn --runs 4000 --digest --tally > run.txt
python ../NightExpeditionsReborn/tools/matched.py ../NightExpeditionsReborn/sim.json run.txt
```

`python tools/rumour_keys.py` (from the pack folder) checks that every told intel card has its rumour line in both
languages, that each moment has its five lead-ins, and that the story and the in-game self-test count the same five;
lint cannot, since the keys are built when the story runs. Its second line prints the small-talk setting it read from
the story header, such as `done_after_deal 60%, dismiss_after_deal 60%`.

In the game, the debug panel's Modding category has a test kit and an unlock for each locked area.

### Self-tests in the game

> The self-test buttons are left out of ordinary builds. Build with `dotnet build NightExpeditionsReborn.csproj -c Release -p:SelfTests=true` to get them in the debug panel.

The debug panel (F9 > Modding) has two buttons of this mod's own. Both need a loaded save and the store, not a night
out. Results go to the F8 console and `Player.log`, one line per check: `[Self-test] PASS`, `FAIL` or `SKIP`, the
check's number from the table below, and what was checked; the last line counts them. A `SKIP` says why.

**Night Expeditions Reborn: run self-tests** checks the customer rumours without waiting for customers. It plays 250
simulated days in one go (the game stops for a few seconds): each day it marks the areas as not rolled, runs the
entries of the moments the story header names (`@smalltalk_done` and `@smalltalk_dismiss` for `done_after_deal` and
`dismiss_after_deal`, `@smalltalk_arrive` as well when `arrive` is in the map; the percents play no part, every talk is run) through ZoH Framework the way a visit does, until each in a row has nothing
to say, and reads the map cards that came up. It runs the entries directly, so it does not show that a customer
without a deal stays silent; that rule is ZoH Framework's and its own self-test covers it. To cover every case on any save it
sets the security, black market and lower level standings (0, 49, 50 either side), unlocks all three areas, then locks
the Annex and the Foundry, and at the end puts back the standings, the unlocks, the day's cards and the intel counters.
Its last check confirms the save reads as before; if that one fails, reload without saving. Use a test save all the
same: the test has never been run on a save that mattered, the cards it tells fire the game's event-started hook for
other mods, and a customer already at the counter keeps the talk they were given. Nothing the buttons do runs unless
they are pressed; the mod otherwise only keeps the log lines that name it (at most 200) for check 28.

**Night Expeditions Reborn: check today's roll** looks at the real day and changes nothing. Press it after a new day
starts and before the first customer talks: it logs each area's cards and passes if none of this pack's are up.

| Check | What the buttons do | Still by hand |
|---|---|---|
| 28 Story loads: 0 scenes, uses `expedition_framework`, verbs `ef.rumour` and `ef.tell`, small talk `done_after_deal 60%, dismiss_after_deal 60%` (or whatever the header's `at` map says), no warnings | Reads ZoH Framework's registry for the small talk, `uses` and verbs, checks that every moment in it has an entry and that moments and percents are the ones in the header of the installed `Stories/main.zoh`, and says whether rumours need a deal; checks the load line and that no warning has named this mod since it was enabled. The load line is a `SKIP` when ZoH Framework registered the story before this mod was enabled | |
| 29 A new day: no cards at the roll, a talking customer gives a lead-in and one rumour, the card is on the map, later customers say nothing | Simulated days: the roll puts up nothing, each talk is one of the moment's five lead-ins and one line with text, the card that comes up is the area, slot and pick the line names, and nobody talks once the rumours are spent. Every line and lead-in has text in the current language. The second button checks the real day's roll | Watching one real customer say it, and the other language |
| 30 Every moment the header offers occurs, each with one lead-in and one rumour, and the lead-ins vary | Each offered moment's entry tells rumours over the simulated days, and every one of its five lead-ins is said at least once | That real visits reach each moment (after a deal, and on the way out after a deal with business left open), and that a customer you made no deal with says nothing; the visit side is ZoH Framework's |
| 31 Standing cards: Annex sweep at security -50 or less, peddler at black market 50 or more, Sump stranger at lower level 50 or more | Simulated days at 0, at 49 short of each, and at 50 for each faction alone: only that faction's card comes up, in its areas | |
| 32 With ZoH Framework disabled the cards roll as before | Only in a game started with ZoH Framework disabled: simulated days roll cards, with checks 31 and 34 on the rolled cards. With it enabled this is a `SKIP` | Disabling ZoH Framework, restarting, pressing the button again |
| 33 With only the Sump unlocked, rumours never name Annex Nine or the Foundry | Simulated days with the Annex and Foundry locked and every standing past 50 | |
| 34 Cards a day near the old count (Sump 2 at most, Annex and Foundry 3) | Never over the limit on any simulated day; at a standing of 0 the mean is within 0.35 of 1.25 (Sump) and 1.35 (Annex, Foundry) | |
| 35 The lines read well and this README is right | Nothing | All of it |

The simulated days stand in for customers, so the tests do not show how many eligible customers talk (the percents), that each
talks once a day, that none talks before a deal, or how a line looks in the dialogue box.

## Balance against the original

Percent of runs, from 4000 simulated runs per row (`--runs 4000`; the rows in `sim.json` default to 2000). The original's numbers are from its README. Each simulated player
brings 8 to 16 rounds: SMG and shotgun 4 ammo items, handmade gun 3, at 4 rounds an item.

| Area and gun | Careful KO | Careful clear | Pushing KO | Pushing clear | Original (same order) |
|---|---|---|---|---|---|
| Sump, SMG | 1.5 | 92.5 | 2 | 97.5 | 2, 91, 3, 96 |
| Sump, handmade | 7 | 43 | 20.5 | 64 | 9, 36, 23, 58 |
| Annex, SMG | 14.5 | 39 | 31.5 | 53 | 14, 40, 30, 54 |
| Annex, shotgun | 14.5 | 46.5 | 25 | 60.5 | 13, 44, 25, 62 |
| Annex, handmade | 19 | 4 | 46 | 5.5 | 21, 2, 49, 3 |
| Foundry, SMG | 18.5 | 33.5 | 37.5 | 45 | 19, 32, 35, 47 |
| Foundry, shotgun | 17.5 | 39 | 31 | 55 | 17, 39, 30, 56 |

The Sump with a handmade gun clears more often than the original (43 and 64 against 36 and 58), with about the same
knock-outs. Other rows are within a few points.

The melee model moved the rows that fight with the knife. Before it, the simulated combat knife was a d4 +1 (a kit
prop), weaker than the game's d6 +1; now both are d5 +1. The knife-only player in the Sump gains most: careful clears
18% (12% before), pushing 38% with 36% knocked out (25% and 43% before). At 4000 runs, rows with a gun move by under 3 points, and
the rows that never swing the knife (Sump SMG careful, Sump SMG without medicine careful) are unchanged.

Non-lethal takedowns leave these rows exactly as they were before them: the careful and pushing players carry a knife,
so they never punch or use a gun butt, and a lethal knife blow is never soft.

### Foundry against the Annex

Compare the two areas row by row, not by averaging each area's rows. The Annex has 20 rows, five of them with the
random player (about 76% knocked out) and seven with weak kits (handmade, knife, `pack_baton`; 12 to 51%); before the
Foundry twins the Foundry had 7 rows, one random and no weak kit, so its plain average (36.4% KO) sat below the Annex's
(39.1%) although it knocks out more players in every set-up both areas had. Over the 20 Annex rows and their 20 Foundry
twins, at 4000 runs per row:

| Matched rows | Annex KO | Foundry KO | Annex clear | Foundry clear |
|---|---|---|---|---|
| All 20 pairs | 39.2 | 42.9 | 23.4 | 20.4 |
| The 9 plain pairs (no memory, `days`, `intel` or `game`) | 32.3 | 37.0 | 25.8 | 22.2 |

The Foundry knocks out 3.7 points more and clears 3.0 points less. Per pair it knocks out more in all 20, by 0.3 (the
carried random row) to 8.2 (handmade, careful), but the smallest gaps, about 0.3 to 1 point, are within sampling noise
(about 1.5 points per row at 2000 runs), so "all 20" is not 20 independent wins. The matched mean is the measure: it
was +3.65 at 2000 runs and +3.69 at 4000 with the melee model; before it, +3.9 to +4.1 across the committed seeds at
2000 and 4000 runs and two reseeds of every row.

## Differences from the original

- The peddler's unreachable buy and haggle branches are gone.
- The arms loot table's weights are doubled to whole numbers. The odds are the same.
- The status line's "spare mags" counts all ammo carried.
- Each ammo item is worth 4 rounds in any gun, and a reload takes as many rounds as fit (the original: one item
  refilled any gun). A partly used item stays in the bag and is drawn from first. Topping up keeps the rounds already
  loaded; only changing ammo type dumps them.
- Getting knocked out loses each carried piece with 10% per grid cell it takes up, up to 90% (the original: 50% each).
- A shot from a gun with no playable sound always falls back to the pistol sound.
- Only a weapon is needed to set out: a blade, or a gun with ammo that fits it. Medicine is optional, like any other
  tool (the original: a gun, ammo and medicine, all in a backpack).
- Enemies in a room can spot you first and attack before you act: 10%, plus 2% per point of alarm. In the original
  every fight room opened with a standoff, so the player almost always struck first.
- Coming home at half health or less risks a minor wound (the original: a third). The health bar turns red at the same point.
- The boss jackpot is lower (Sump 200, Annex 600, Foundry 1000; the original: 300, 1000, 1500) and is rolled between
  50% and 150% of that, instead of always paying it in full.
- A gun tagged `non_lethal` fires soft rounds whatever it is loaded with. With Gunsmith Expansion installed, that is its
  less-lethal pistol and riot gun, even after the conversion kit, which data can't see.
- With Gunsmith Expansion installed, its loot joins the tables in `loot.json`: reload and steel ammo in supplies and
  scavenger and enforcer drops, its ammo, parts and weapon crates in drops and the arms table, and a rare collector crate
  from the Foundry bosses. Crates open at home with Gunsmith's own odds. Without Gunsmith these entries never roll.
- A soft round takes armor off first and then halves what is left (the original halved first, then took armor).
- Melee weapons' damage and to-hit come from their size, reach, price and other uses as the game reports them (see
  Melee weapons), and rushing in with a long weapon costs 1 to hit instead of 2.
- A person (not a boss, not Kade) knocked out by a non-lethal hit is down, not dead, and you choose what to do with them
  afterwards; see "Non-lethal takedowns". Fists and a gun butt knock people out. Enforcers rarely carry 10mm non-lethal
  rounds.
- The Ledger of the Night is new. It only adds lines; nothing that decides a fight, a search or loot reads it.
- The rival, Kade, is new. Until a rogue enforcer walks away from you nothing changes; after that he can take the
  place of a room fight in the Annex or the Foundry.
- NER nights move the player's faction reputation (the original had none), as in "The city hears", and a standing
  past 50 either way changes a few scenes and map cards. Every balance row above plays at a standing of 0, where
  nothing that decides a night reads it.
