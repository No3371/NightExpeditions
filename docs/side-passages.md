# Side passages

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page reveals when a side passage is offered, how far it goes, who waits at the end, and the odds
> behind each of them.

Now and then something you do in a room turns up a way in nobody uses. Taking it seals the way back: the rest of the
night runs through a longer stretch of floors nobody has mapped, to a boss picked as you go in. It is meant to be a
rare challenge: at least one passage is offered on about **one night in eight** (measured below). The Sump, the Annex
and the Foundry all have side passages (`"branch": 1` in their `vars`, `ExpeditionFramework/areas.json`).

## What raises an offer

| Source | Chance | Can be a lure |
|---|---:|---|
| A successful search | 2% | Yes |
| A won fight (not the boss) | 3% | Yes |
| A spared enemy's tip | 25% of tips (a tip itself comes 30% of the time), so about 7.5% per spare | No |
| A helped stranger (medicine or food, check passed) | 25% | No |
| Blowing the Annex bulkhead with a charge | 50% | No |

- **Measured share:** with these rates, the baseline `ef-sim` rows (the 16 named-player gun-kit rows `3–9`, `12–19`,
  `22`) see at least one offer on **12.2%** of nights on average (10% to 14% per row at `--runs 4000`; 12.1% and 10% to
  15% at the default 2000 runs; tally `branch_offered`, see [Testing](testing.md) and [Balance](balance.md)). Nearly all of it comes from searches and won fights: a gun-kit night has
  about three successful searches and two won fights outside the boss room.
- **The earned sources** keep a higher rate because their own events are rare: the simulated players get a spared
  enemy's tip on about one night in a hundred, and the Annex bulkhead turns up on about one Annex night in fourteen, so even a player who always
  packs a charge for it gains at most about 3.5 percentage points of Annex nights with an offer.
- **Never offered:** in the boss room (also after a lost boss fight backs you out of it), after the boss room is
  cleared, or once a passage was taken that night.

## One room only

The offer is the **Take the side passage** button, under Push deeper. It lasts for the room it came up in: entering
any room, by Push deeper or otherwise, leaves it behind.

## Taking it

- **Confirm, always:** the one irreversible button in the pack asks every time. Items on the floor stay there.
- **The way back seals:** Pull out is not offered until the boss room is dealt with: its boss beaten, the boss found
  away and the room searched, or the trappers paid. A knock-out still ends the night, and a lost boss fight still backs
  you out of the boss room. With little health left and the boss still standing, Push deeper is the only way.
- **Length hidden:** the floors ahead are replaced by `max(2, floors left before the boss) + 1d2` plain floors, then a
  boss room. That is always one or two floors more than were left, and never fewer than three: 3 to 5 extra floors in
  the Sump, 3 to 6 in the Annex and the Foundry, depending on how far in you were. The HUD shows the room count without
  a total ("3/?") and the room header reads "ROOM 3 OF ?". The Push deeper button still turns into the last-room label
  on the last floor before the boss.

## Why it seals

A passage seals for one of two reasons, settled when the offer goes up, and the offer line says which:

- **An accident or protocol:** the place does it. The Sump's sluice gate drops and the water climbs the steps, the
  Annex's lockdown slams the bulkheads, a Foundry ladle tips and the pour fills the corridor behind you.
- **Trappers:** a crew keeps the passage open as a lure and shuts it on whoever walks in. Their offer line shows the
  same place plus one sign of people: a greased chain and a burning lantern in the Sump, a propping crate and boot
  prints in the Annex, copper left in view under swaying ladle chains in the Foundry.

Only a passage you notice yourself (a search, a won fight) can be a lure, in a percentage the area sets
(`branch_trappers` in its `vars`: 50 in all three areas, so half of them). One you were told of by someone you spared
or helped, or opened with your own charge, never is.

## Who waits at the end

| Cause | End of the passage |
|---|---|
| Trappers | Their leader, from the area's `branch_trappers` pool, who names a price before any fight (below) |
| Accident or protocol | 60%: one of the area's regulars grown big in a place nobody clears (`branch_elites` pool); otherwise the night's own boss, further down than the street said |

Each area has one of each (`ExpeditionFramework/enemies.json`, pools in `areas.json`). None is a named character, and
none is guarding anything: the leaders are there for your bag, the elites live there.

| Area | Kind | Boss | Health / defense / attack | Damage / armor | Weak point (tool) | What it does |
|---|---|---|---:|---|---|---|
| Sump | Trapper leader | Wrecker chief (ranged) | 22 / 11 / 4 | 1d8 / 1 | Cut the raft's mooring line (cutter, kept) | Loses 2 turns |
| Sump | Elite | Scav chief (ranged) | 20 / 10 / 4 | 1d6 / 0 | Throw him food (food, used up) | Loses 2 turns |
| Annex | Trapper leader | Looter ringleader (ranged) | 28 / 12 / 6 | 1d8 / 1 | Smoke under the fire detectors drops a shutter (smoke grenade, used up) | Loses 2 turns |
| Annex | Elite | Enforcer sergeant (melee) | 28 / 13 / 6 | 1d8 / 2; can make you bleed | Douse the overcharged baton (water, used up) | Loses 1 turn, hits weaker |
| Foundry | Trapper leader | Scrap boss (melee) | 28 / 13 / 5 | 1d8 / 2 | Lever the chest plate off (crowbar, kept) | Armor broken, loses 1 turn |
| Foundry | Elite | Heavy slag bot (ranged) | 30 / 13 / 5 | 2d4 / 2 | Drown its guide signal (scanner, kept) | Loses 2 turns |

- **Sizes:** each is about the size of its area's night bosses; `cornered` (below) puts +1 attack and +1 defense on
  top. A leader is no tougher than an elite: what sets him apart is the deal.
- **Elites** fight with their regular's weapon and the regular's hit and miss lines (the scav's zip guns, the
  enforcer's arc-baton, the slag bot's nozzle) and drop from the regular's table. The sergeant is not an enforcer to
  the rest of the pack: walking away from him does not make him [Kade](rival.md), and beating him does not count as
  beating an enforcer.
- **Weak points** work as on any boss: read the boss first (`read_boss`), then use the tool once.
- **Empty pools:** a pool with nobody in it gives the night's own boss (an extension pack can add to either, see
  [Extending](extending.md)).
- **A boss rumor:** with the night's own boss at the end, a boss map card means what it always does. A side-passage
  boss is nobody the street spoke of: the card was about the known way in, which you left, so the "rumor was wrong" line
  is not said, and a night that set out with a boss card says instead that this is not who it meant. No map card or
  customer names anyone from the two pools.

## The trappers' price

On first entering the boss room of a trapped passage no fight starts. The leader names a price, and the room offers:

- **Pay what they ask:** 30% of the area's jackpot figure (60 credits in the Sump, 135 in the Annex, 285 in the
  Foundry), when you have it. It books a debt in the [ledger](ledger.md) and counts as paid toward black-market standing,
  like a bribe.
- **Let them pick through your finds:** half to three quarters of the items found tonight that you still hold, rolled
  when the leader speaks and rounded up; the button's hover says how many of how many ("2 of the 3"), and they choose which.
  Credits and your own kit stay with you. It books a debt in the ledger. Offered when you hold at least one find.
- **Keep it all and fight:** the normal boss fight, with the side-passage jackpot behind it.

Paying either price opens the way home for certain, but it is not a clear: no jackpot, no search of the room, nothing
booked for the area, and Push deeper is gone (there is nothing past this room). The offer comes once: after a lost
fight's retreat the room is entered again as for any boss.

## Inside

- **Cornered:** everyone you meet past a side passage is sealed in with you: +1 attack, +1 defense.
- **More to find:** a won fight leaves two searches, not one, and every room that has anything to search has one
  search more (the boss found away and searched: three instead of two).
- **Deeper pays more, a little:** the credit bonus keeps growing past the known route's last floor, but slowly: on the
  eighth floor credits pay 77% more, against 66% on the fifth. The chance of a deeper find follows the known route and
  holds at its top, 50%, from the room its boss would have been in (the fifth in the Sump, the sixth in the Annex) to
  the passage's end, whatever the passage's length (see [What searches find](rules.md#what-searches-find)). What a
  passage pays more comes mostly from its extra searches and its bigger jackpot.
- **The jackpot:** the boss room pays 75% to 150% of the area's figure instead of 50% to 100%, and four finds instead of
  three.

## What carries over

- **Map-card rooms** keep their depth and turn up on the new floors when you reach it.
- **Tips** from someone spared, a friendly stranger or the Sump's pump crew read the new route: a room tip lands on the next floor of the
  passage, and the boss tip comes only on its true last floor and names whoever is actually waiting. A boss tip heard
  before taking the passage named the night's boss and may go stale.
- **Carried-over rooms:** a blown door's crowd, the peddler's quiet stretch, a late arrival and free searches land on
  the first floor of the passage.
- **Sump set piece:** a side passage taken before the set-piece floor replaces it with the rest of the way, so that
  night has none (see [Set pieces](set-pieces.md)).

## Testing

To see a side passage in the game, build the Expedition Framework with `-p:DevTools=true` and, with a save loaded,
press `offer a side passage in the next night's first room` in Night Expeditions' window of the debug panel
(`F9 > Modding Panel > Night Expeditions...`). It sets `memory.ne_sim_branch` to 1 (the framework's `debug_memory` field, in `main.json`), so the first
room past the entrance on the next night offers the passage; that night's end sets it back to 0, so press it again for another night.
See [Testing: in-game tools](testing.md#in-game-tools).

`ef-sim` pins a side passage the same way (the first room of every night offers it) for the bot
`delver`, a copy of the pushing player that always takes it; see [Testing](testing.md). Pushing through a passage in
the Annex or the Foundry knocks that player out on about two nights in three to three in four, against a third to two
fifths on the known route; it pays the trappers off on about one Annex or Foundry night in ten ([Balance](balance.md)).
