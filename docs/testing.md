# Testing

From the `ExpeditionFramework` folder:

```bash
dotnet run -c Release --project tools/EfSim -- run ../NightExpeditions --runs 4000
```

`ef-sim` reads this pack's `sim.json`: the kits, the careful and greedy (boss-pushing) players, and which area, kit and
player combinations to play. It loads the pack through the real loader, fails on any missing text key, plays every
row, and checks that each listed option gets offered, plus the packing, Gunsmith loot and ship bay loot cases. A kit
item has no shape or price, so each kit's combat knife carries the facts the game reports for it as props (5 cells,
reach 5, breadth 1, price 75, no other kinds or purposes) and swings the same d5 +1 as in the game. Use at least the
default 2000 runs: with few runs, a rare option can go unoffered by chance. The simulator rolls luck at 50%; in the
game it's usually 0 to 15%.

The rows seeded 2001 to 2016 (plus 20006 for the Annex baton row starting with Kade spared) test memory, reputation and
the map cards. The first 23 rows start every run with an empty save, reputation 0, day 0 and no map cards, feeding the
[balance table](balance.md).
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
The next eight use the row keys `game`, `days`, `intel` and `expect`, or `memory.expect` (see Expedition Framework's testing docs). Two Annex rows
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
The stranger's reads at 80, -80 and 0 are checked manually on a scratch copy with a bot whose first rules act
only in the stranger's scene (the copy gives that event its own scene name).
`run --tally` adds a table of five counters per row, averaged at the end of each run (sim.json `tally`): `fights`, every
fight entered, the boss's included (a standoff slipped or talked out of is not one); `kills`; `found_items`, items found;
`credits_found`; `bays_found`, [ship bays](rules.md#ship-bays) found. They are run variables, which `--digest` leaves
out, so adding a counter changes neither the table nor the digest lines.
The rows seeded 2017 to 2019 pin one Sump set piece each on every night (dry ledge, rising water, rat warren; handmade kit,
careful player), by starting the save with `memory.ne_sim_set_piece` at 1, 2 or 3. That memory key exists for ef-sim
only; in the game it is 0 and the set pieces come up at their normal odds. Every night's end (`run_end`) writes the key
as 0, so a save carries one extra number under this pack's memory.
The last 15 rows are Foundry twins of the remaining Annex rows: the handmade and knife kits
with both players, then one twin of each Annex row seeded 2002 to 2016, with the same kit, player, memory start and
carry, `days`, `intel` and `game`. Only the area, the seed and the `expect` blocks differ (1092 careful and 1091
pushing for the plain rows, 20023 for the baton row starting with Kade spared, 2020 to 2022 and 2024 to 2030 for the
rest). Six twins carry their Annex row's `expect` unchanged, because it holds in the Foundry too: `runs[46]`, `[47]`,
`[49]`, `[51]`, `[52]` and `[56]`. The other five (`runs[48]`, `[50]`, `[53]`, `[54]`, `[55]`) check nothing: their
Annex `expect` asserts Annex turf (its last area, which level gains, its `word_security` patrol), and the Foundry
answers differently. With them every Annex row has a Foundry row set up the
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

In the game, the debug panel's Modding category has a test kit and an unlock for each locked area when Expedition
Framework is built with `-p:DevTools=true`. For the `-p:SelfTests=true` in-game rumour checks, see
[In-game self-tests](self-tests.md).
