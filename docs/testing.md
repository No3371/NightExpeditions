# Testing

From the `ExpeditionFramework` folder:

```bash
dotnet run -c Release --project tools/EfSim -- run ../NightExpeditions --runs 4000
```

`ef-sim` reads this pack's `sim.json`: the kits, the careful and greedy (boss-pushing) players, and which area, kit and
player combinations to play. It loads the pack through the real loader, fails on any missing text key, plays every
row, and checks that each listed option gets offered, plus the packing and Gunsmith loot cases. A kit item has no shape
or price, so each kit's combat knife carries the facts the game reports for it as props (5 cells, reach 5, breadth 1,
price 75, no other kinds or purposes) and swings the same d5 +1 as in the game. Use at least the
default 2000 runs: with few runs, a rare option can go unoffered by chance. The simulator rolls luck at 50%; in the
game it's usually 0 to 15%.

The rows seeded 2001 to 2016 test memory, reputation and the map cards, except that the Annex baton row starting with
Kade spared seeds 10006 instead of 2006: whether he goes down softly there is a coin flip per seed (about one seed in
four fails), and the roll that picks an enemy's attack moved 2006 onto a failing draw. The first 23 start every run with an empty save,
reputation 0, day 0 and no map cards, so nothing below changes the [balance table](balance.md).
The first eight carry or seed memory. Sump, carried from empty: the ledger totals grow. Annex, not carried, starting
every night with high totals: the boss's "again" lines come up. Annex in a row from no rival: an enforcer walks away,
Kade comes back, is beaten and sometimes wins or runs, and `memory.rival_soft` stays 0 (a knife-and-gun kit never puts
him down softly). Foundry in a row after you let Kade go once: `memory.rival_spared` stays 1 (a surrender would count
as a second spare). Annex in a row with a random player: the lower level's weekly gain lands (at least 1) and never
passes the budget of 200, security's and the black market's stay within it, the upper level gains nothing, and the
last area is the Annex; the row plays day 0, so its week never turns over. Then three Annex rows with `pack_baton`, a
fictional melee item tagged `non_lethal` but not `stun`, standing in for another pack's item (its facts, 6 cells,
reach 5, price 300, read as d6 +2): careful, Kade is beaten
at least once and `memory.rival_soft` ends at 1; greedy, a soft takedown books security gain (at least 1, at most
200); the finisher bot, which kills what it downs, keeps security's gain within the budget.
The next eight use the row keys `game`, `days`, `intel` and `expect`, or `memory.expect` (see the framework's [testing docs](../../ExpeditionFramework/docs/testing.md)). Two Annex rows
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
same way, so the two areas compare like for like (see [Foundry against the Annex](balance.md#foundry-against-the-annex)).

The pairing rule: each Foundry twin is its Annex row with the area, seed and `expect` changed. The 20 pairs, as
`runs[Annex]` and `runs[Foundry]`: 1/2, 5/42, 6/8, 7/9, 11/43, 15/44, 16/18, 17/19, 21/45, 24/46, 25/47, 27/48,
28/49, 29/50, 30/51, 31/52, 32/53, 35/54, 37/55, 38/56. `tools/matched.py` compares them from a `run --digest --tally`
output: it stops with an error if a pair differs beyond area, seed and `expect`, or an Annex row has no pair, then prints
each pair's gap and the matched means, and exits 1 if the matched knock-out gap is under 3 points. It is a script beside
the pack rather than a pack file, so the build never installs it; it needs Python 3, and its pair list names rows by
position, so a row added or moved in `sim.json` needs the list updated. From the `ExpeditionFramework` folder:

```bash
dotnet run -c Release --project tools/EfSim -- run ../NightExpeditions --runs 4000 --digest --tally > run.txt
python ../NightExpeditions/tools/matched.py ../NightExpeditions/sim.json run.txt
```

`python tools/rumour_keys.py` (from the pack folder) checks that every told intel card has its rumour line in all three
languages, that each moment has its five lead-ins, and that the story and the in-game self-test count the same five;
lint cannot, since the keys are built when the story runs. Its second line prints the small-talk setting it read from
the story header, such as `done_after_deal 30%, dismiss_after_deal 30%`.

In the game, the debug panel's Modding category has a test kit and an unlock for each locked area, when the Expedition
Framework was built with `-p:DevTools=true`.

## Self-tests in the game

> The self-test buttons are left out of ordinary builds. Build with `dotnet build NightExpeditions.csproj -c Release -p:SelfTests=true` to get them in the debug panel.

The debug panel (F9 > Modding) has two buttons of this mod's own. Both need a loaded save and the store, not a night
out. Results go to the F8 console and `Player.log`, one line per check: `[Self-test] PASS`, `FAIL` or `SKIP`, the
check's number from the table below, and what was checked; the last line counts them. A `SKIP` says why.

**Night Expeditions: run self-tests** checks the customer rumours without waiting for customers. It plays 250
simulated days in one go (the game stops for a few seconds): each day it marks the areas as not rolled, runs the
entries of the moments the story header names (`@smalltalk_done` and `@smalltalk_dismiss` for `done_after_deal` and
`dismiss_after_deal`, `@smalltalk_arrive` as well when `arrive` is in the map; the percents play no part, every talk is run) through Zoh Framework the way a visit does, until each in a row has nothing
to say, and reads the map cards that came up. It runs the entries directly, so it does not show that a customer
without a deal stays silent; that rule is Zoh Framework's and its own self-test covers it. To cover every case on any save it
sets the security, black market and lower level standings (0, 49, 50 either side), unlocks all three areas, then locks
the Annex and the Foundry, and at the end puts back the standings, the unlocks, the day's cards and the intel counters.
Its last check confirms the save reads as before; if that one fails, reload without saving. Use a test save all the
same: the test has never been run on a save that mattered, the cards it tells fire the game's event-started hook for
other mods, and a customer already at the counter keeps the talk they were given. Nothing the buttons do runs unless
they are pressed; the mod otherwise only keeps the log lines that name it (at most 200) for check 28.

**Night Expeditions: check today's roll** looks at the real day and changes nothing. Press it after a new day
starts and before the first customer talks: it logs each area's cards and passes if none of this pack's are up.

| Check | What the buttons do | Still by hand |
|---|---|---|
| 28 Story loads: 0 scenes, uses `expedition_framework`, verbs `ef.rumour` and `ef.tell`, small talk `done_after_deal 30%, dismiss_after_deal 30%` (or whatever the header's `at` map says), no warnings | Reads Zoh Framework's registry for the small talk, `uses` and verbs, checks that every moment in it has an entry and that moments and percents are the ones in the header of the installed `ZohFramework/main.zoh`, and says whether rumours need a deal; checks the load line and that no warning has named this mod since it was enabled. The load line is a `SKIP` when Zoh Framework registered the story before this mod was enabled | |
| 29 A new day: no cards at the roll, a talking customer gives a lead-in and one rumour, the card is on the map, later customers say nothing | Simulated days: the roll puts up nothing, each talk is one of the moment's five lead-ins and one line with text, the card that comes up is the area, slot and pick the line names, and nobody talks once the rumours are spent. Every line and lead-in has text in the current language. The second button checks the real day's roll | Watching one real customer say it, and the other language |
| 30 Every moment the header offers occurs, each with one lead-in and one rumour, and the lead-ins vary | Each offered moment's entry tells rumours over the simulated days, and every one of its five lead-ins is said at least once | That real visits reach each moment (after a deal, and on the way out after a deal with business left open), and that a customer you made no deal with says nothing; the visit side is Zoh Framework's |
| 31 Standing cards: Annex sweep at security -50 or less, peddler at black market 50 or more, Sump stranger at lower level 50 or more | Simulated days at 0, at 49 short of each, and at 50 for each faction alone: only that faction's card comes up, in its areas | |
| 32 With Zoh Framework disabled the cards roll as before | Only in a game started with Zoh Framework disabled: simulated days roll cards, with checks 31 and 34 on the rolled cards. With it enabled this is a `SKIP` | Disabling Zoh Framework, restarting, pressing the button again |
| 33 With only the Sump unlocked, rumours never name Annex Nine or the Foundry | Simulated days with the Annex and Foundry locked and every standing past 50 | |
| 34 Cards a day near the old count (Sump 2 at most, Annex and Foundry 3) | Never over the limit on any simulated day; at a standing of 0 the mean is within 0.35 of 1.25 (Sump) and 1.35 (Annex, Foundry) | |
| 35 The lines read well and the README and these docs are right | Nothing | All of it |

The simulated days stand in for customers, so the tests do not show how many eligible customers talk (the percents), that each
talks once a day, that none talks before a deal, or how a line looks in the dialogue box.
