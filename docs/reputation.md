# The city hears

At the end of every night, knocked out or not, what you did there can reach the city's factions and move your
reputation with them, the same reputation the game's own events, trades and perks use. Night Expeditions moves these:

| What you did that night | Faction | Amount |
|---|---|---|
| Spared, fed or helped someone (the Ledger's mercy) | Lower level | +0.25 each |
| Robbed a stranger, finished off people who gave up, or robbed or finished someone you knocked out | Lower level | -0.25 each |
| Paid a bribe or handed over smokes in a standoff | Black market | +0.25 each |
| Robbed the peddler | Black market | -1.0 (the game doubles black market losses) |
| Clear the Annex (beat the boss, or search the empty room when the boss is away) | Security | +0.5 |
| A loud night in the Annex (half the district heard you) | Security | -0.75 |
| In the Annex, knocked someone out and killed nobody | Security | +0.25 |
| Clear the Foundry (beat either boss, or search the empty room when the boss is away) | Upper level | +0.5 |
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

- The peddler, at black market 50 or more, greets you as a regular (dialogue only; it does not set the friendly
  quiet-room tip); at -50 or less keeps the cart half shut and is wary (halving the cart's budget). Neither ever refuses
  to trade; a robbery that night still wins over both.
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
