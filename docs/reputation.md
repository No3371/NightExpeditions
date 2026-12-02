# The city hears

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page details faction reputation formulas, thresholds, standing-gated encounters, and save memory keys.

At the end of every night, knocked out or not, what you did there can reach the city's factions and move your
reputation with them — the same reputation the game's own events, trades, and perks use. Night Expeditions moves these:

| What you did that night | Faction | Amount |
|---|---|---|
| Spared, fed, or helped someone (the [Ledger](ledger.md)'s mercy) | Lower level | +0.25 each |
| Robbed a stranger or shook down the Sump's pump crew, finished off people who gave up, or robbed or finished someone you knocked out | Lower level | -0.25 each |
| Sold below ([Dealing](rules.md#dealing): a Deal in a standoff that stood, a sale at the night round's camp) | Lower level | +0.25 per 100 credits the counter paid, once per Deal or camp sale (a 200-credit Deal is +0.5, the trade scale below); a failed Deal books nothing |
| Paid a bribe, handed over smokes or offered a dose (a [chemist](rules.md#trades)) in a standoff, or paid off the Foundry's night watch | Black market | +0.25 each |
| Bought them out (the fence; [Dealing](rules.md#dealing)): counted as paying them off, as a bribe (`run.rep_paid`) | Black market | +0.25 each |
| Robbed the peddler | Black market | -1.0 (the game doubles black market losses) |
| Clear the Annex (beat the boss, or search the empty room when the boss is away) | Security | +0.5 |
| A loud night in the Annex (noise 12 or more; see [Ledger](ledger.md)) | Security | -0.75 |
| In the Annex, knocked someone out and killed nobody (see [Non-lethal takedowns](non-lethal.md)) | Security | +0.25 |
| Clear the Foundry (beat any of the three bosses, or search the empty room when the boss is away) | Upper level | +0.5 |
| Beat the Slag Hound pack leader in the Foundry | Revolution | -0.5 |
| Seen on the [Commissary job](commissary.md) (a fight, caught going home, found by a guard, or the alarm) | Security | -0.75, or -1.5 with a fight |
| Seen on the [Commissary job](commissary.md) (a fight, caught going home, found by a guard, or the alarm) | Lower level | -3, or -3.5 with a fight |

Being seen on the Commissary job is booked outright: it does not wait on the chance a faction hears below, and it sits
outside the ledger's ±1.5 nightly cap, so it lands in full (before the game's difficulty multipliers) on top of
whatever else the night settles. A night with a fight books the higher amount instead of the lower, not on top of it.

## How factions settle

Each faction settles at most once a night, and only if it hears. A night nobody hears changes nothing and logs nothing;
each change that lands logs its own night log line saying who heard.

### Chance a faction hears

| Term | Modifier | Applies to |
|---|---|---|
| Base chance | 40% | All factions |
| Night's noise | +5% per point, up to +30% | All factions |
| Own turf | +15% (Sump → lower level; Annex → security; Foundry → upper level and revolution) | Turf factions |
| Met the peddler that night | +20% | Black market |
| Weekly fading interest | -1% per 0.05 gained this week, up to -30% | Gains only |
| Same area as the previous night | Halved (applied after the terms above) | Gains only |

The final chance is always clamped between **10%** and **90%**.

### Variance and caps

- **Roll variance:** Once heard, the amount rolls between 75% and 125% of the table value.
- **Per-night cap:** Capped at ±1.5 points per faction per night.
- **Weekly gain budget:** Gains are limited to 2.0 points per faction per week (where the week is `game.day / 7`) and stop once standing reaches 100.
- **Losses are never cut:** Fading interest, same-area halving, the weekly budget, and the 100 ceiling never reduce losses — a bad night that is heard always costs.
- **Trade scale:** Amounts sit on the game's trade scale (a 200-credit sale is +0.5), well under the game's own events.

## Standing-gated scenes

The city's standing colors four scenes, each only past 50 either way:

- **The peddler:** At black market 50 or more, greets you as a regular (dialogue only; it does not set the friendly
  quiet-room tip); at -50 or less, keeps the cart half shut and is wary (halving the cart's budget). Neither ever refuses
  to trade; a robbery that night still wins over both.
- **A patrol:** In Annex Nine, at security -50 or less, is calling your name and the hide check is DC 12; at 50 or more
  they look away and it is DC 5; otherwise it stays DC 8. Your [load](rules.md#setting-out-and-coming-home) moves each
  by -1 to +2. In the Sump and the Foundry, security at -50 or less sends that hunting patrol (DC 12) in place of the
  pump crew or the night watch; at 50 or more the Foundry's watch is easier to talk round (DC 7 instead of 10). See
  [Patrols](rules.md#patrols).
- **Rogue enforcers:** In a standoff against rogue enforcers only, at security 50 or more, you can talk them down — a
  d20 check against DC 7 (5 for an apprentice) that sends them off like a bribe, without paying, or starts the fight.
- **A stranger:** At lower level 50 or more, knows you and doesn't beg: you can hear them out for what is in the next
  room (or who holds the last one), and robbing them is still offered. At -50 or less they slip away before you reach
  them, and only moving on is left.

## Standing map cards

Three factions also put a card on the map, rolled with the day's other cards at 50% a day (or passed on by customers
with Zoh Framework; see [Customer rumors](rumours.md)), so a change in standing shows on the next day's map:

- **Security at -50 or less (Annex Nine):** A sweep. The alarm starts at 2 and a patrol waits at a random room on the
  way (with the hunting patrol's hide check of DC 12).
- **Black market at 50 or more (every area):** A peddler waits at a random room on the way.
- **Lower level at 50 or more (The Sump):** A stranger who knows you waits at a random room on the way.
- **Annex Nine under a Precinct inquiry (The Sump, the Foundry):** not a standing card, but rolled with them at 50%:
  the cart-runners who sold in the Annex work elsewhere, so a peddler waits at a random room on the way. It stands
  down on a day the black-market card applies, so a night has one peddler at most
  ([Lockdowns](lockdowns.md#the-cordon-card)).

How long an inquiry keeps an area shut follows security standing: 2 days, 1 at 50 or more, 3 at -50 or less
([Lockdowns](lockdowns.md#the-inquiry)).

A card's room only goes where the street's own room card left space, and like any forecast room it can be picked over
first. The upper level and the revolution have no card.

The map shows at most half an area's rooms in cards a day, rounded down: two in the Sump, three in the Annex and the
Foundry (`intel_max` in `areas.json`). When more come up, the city's cards stay first, then the boss rumor, then room
tips, so a city card still shows on its 50% days and a crowded day loses a room tip first. Only
[the paper's cards](news.md#the-papers-map-cards) come before the city's: on the Sump, two cards a day, a paper card can
push a city card out. At a standing of 0 only the
Sump ever has more, on about one day in ten (the boss rumor and two room tips); that day it shows one tip.

## Save memory

At a standing of 0 nothing here changes a night. Your save keeps the weekly budget in `memory.rep_week`,
`memory.rep_gain_lower`, `memory.rep_gain_black`, `memory.rep_gain_security`, `memory.rep_gain_upper`, and
`memory.rep_gain_revolution` (gains this week, in hundredths; the revolution's stays 0, since no night pleases it), and
the last night's area in `memory.rep_last_area` (`1` Sump, `2` Annex, `3` Foundry).
