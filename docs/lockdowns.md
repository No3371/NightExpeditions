# Lockdowns

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page reveals who the Precinct counts, what shuts Annex Nine and the Commissary stores and for how
> long, the card that shows on the other areas meanwhile, and the save keys.

An area can be shut for a few days because of what happened there. Its card stays on the night map, greyed, with the
game's own "Unavailable", the reason and the days left; you can't choose it. Night Expeditions shuts two places this
way: **Annex Nine**, after a Precinct inquiry or while the station's power is out, and **the Commissary stores**, after
an inquiry. The lock itself is Expedition Framework's (`lockdowns`, see its changelog); Night Expeditions says who
counts, where, and for how long.

## Who the Precinct counts

Five enemies carry the `security` tag, the Precinct's people and machines: the rogue enforcer, the enforcer sergeant,
the Commissary guard, the riot frame and the Lockdown Unit. Only its **people** open an inquiry, and only when one dies:

- killed outright in a fight;
- finished after giving up (**Put them down** after a surrender);
- finished after being knocked out (**Put them down** in the choice after a won fight, see [Non-lethal takedowns](non-lethal.md)).

A soft takedown that leaves someone breathing opens nothing, and neither does a human boss put down softly (the
sergeant, out cold), though that still counts as a kill elsewhere ([Non-lethal takedowns](non-lethal.md)). Wrecking the
riot frame or the Lockdown Unit opens nothing: scrap files no report, and counting it would shut the Annex after every
clear the Unit guards, however quietly it was won. Drones, the drone swarm, the Riot Captain, looters and
[Kade](rival.md) are not the Precinct's. An enforcer killed in the Foundry starts nothing: the Foundry is the upper
level's turf, not the Precinct's. A [Deal or a buy-out](rules.md#dealing) that goes through kills nobody, so it
opens nothing; one that fails is a fight, and its deaths count as any fight's.

## The inquiry

A night in **Annex Nine** or **the Commissary stores** that kills at least one of the Precinct's people shuts that area.
The night log says so ("What you left on the floor of Annex Nine is Precinct business. They'll have the doors taped off
by morning."). The map card reads **Precinct inquiry**.

How long follows your security standing at the end of that night, after the night's own settle (so a loud night that
costs you standing can lengthen its own inquiry):

| Security standing | Days shut after the night |
|---|---:|
| 50 or more | 1 |
| Between | 2 |
| -50 or less | 3 |

Killed on night 10 at standing 0: shut nights 10 to 12, the card on day 11 says 2 days left, open again on day 13. The
night under way is never stopped; the lock holds from the next map. More deaths the same night don't lengthen it, and a
second inquiry while one runs keeps the later end of the two rather than adding them up. The value is
`val.lockdown_days` in `ExpeditionFramework/areas.json`.

At the Commissary the guards are the Precinct's people too. The stores show on the map only on a booked night, so the
inquiry shows only if the food thief books a night inside it: that night's card is greyed with the reason and the job
lapses with the day. The thief's story can't see the inquiry, so it may still offer such a night
([The Commissary job](commissary.md)).

The paper carries the Annex's inquiry: the next morning's story (**OFFICER DEAD IN ANNEX NINE**, or the count when
there were more) runs for as long as the inquiry, and **ANNEX NINE REOPENS** is in the paper the morning the Annex opens
again. A Commissary night that kills a guard files the Commissary's own story instead ([The paper](news.md#the-nights-story)).

## The blackout

While the game's station-wide blackout runs (the `stationWideBlackout` news), Annex Nine's blast doors are down: the
card reads **Blast doors down**, "today only" each day it runs, and the Annex opens again when the power comes back.
Nothing you do starts or ends it. It is the only news that shuts an area: the Precinct's own martial law and patrol
drives never run in an unmodded game, and the crackdown already keeps your shop door shut. The paper's city card says
so on the areas still open, the keypad card stays off (the keypads are dead), and hiding from a patrol is 2 easier
([The paper](news.md)).

## The cordon card

While Annex Nine's inquiry runs, the Sump and the Foundry may show a card of their own, **Annex Nine is taped off**:
the cart-runners who sold in the Annex work elsewhere, so a friendly peddler is likely on your way. It is rolled with the
[standing cards](reputation.md#standing-map-cards) at 50% a day and its peddler waits at a random room on the way, as
the black-market card's does. It stands down on a day the black-market card applies (black market 50 or more), so a
night has one peddler at most and an area at most two city cards. With Zoh Framework installed, customers pass it on
instead ([Customer rumors](rumours.md)). The Annex itself never shows it: a shut area has no cards. Like any city card
it comes before the boss rumor and room tips, so on a crowded day it pushes out a room tip.

## Where the people went

While Annex Nine's inquiry runs, the Foundry's night watch is at the cordon. The watch post is empty ("a radio left on
the cordon channel"): no talk, no payment, no smoke, no being walked to the gate; you search its locker once and move
on. A watch hunting you (security -50 or less) is not the night watch and still comes. A shut Annex makes the Foundry a
little easier rather than only the map smaller. The value is `val.watch_pulled` in `ExpeditionFramework/rules.json`.

## What a shut area does

- Its card is greyed and lists each reason with its days left; you can't choose it or travel there.
- No cards are rolled or told for it: a card for a place you can't enter says nothing useful.
- A booked Commissary night inside an inquiry lapses with the day, shown greyed on the map.
- The way home: The Butcher Hunt's ambush still follows your other trips, and the Annex night that started the inquiry
  (the night was already under way).
- A day the game shuts your shop door (the crackdown) still counts down an inquiry.
- Before the Foundry opens, an Annex inquiry leaves only the Sump.

## Save keys

| Key | Holder | What it is |
|---|---|---|
| `memory:night_expeditions:lockdown.ne_annex` | Expedition Framework (kept by the framework) | The Annex's locks, as `REASON:LAST_DAY` entries (`investigation`) |
| `memory:night_expeditions:lockdown.ne_commissary` | Expedition Framework (kept by the framework) | The stores' inquiry, the same way |

They are saved with the day, as all of Night Expeditions' memory is: a night quit before sleeping loses the inquiry it
started. The blackout itself is not saved: it is read from the game's news each day. Removing Night Expeditions
leaves these two texts behind, and nothing reads them.

## Testing it

- **`ef-sim`:** rows `112–120` (see [Testing](testing.md)): the inquiry's length by standing (`112–114`), the blackout
  (`115`), a booked Commissary night inside an inquiry (`116`), and the cordon card shown, withheld on a black-market
  day, and beside the stranger's card (`117–120`). Tally `inquiry` is the share of nights that started one
  ([Balance](balance.md#lockdowns)). Tally `watch_pulled` is above 0 only in `117` and `119`, the Foundry rows with a
  stored inquiry.
- **DevTools build of Expedition Framework:** Night Expeditions' window of the debug panel has "lock down AREA (REASON) 2 days" and
  "lift lockdowns on AREA" buttons for Annex Nine and the Commissary stores. A blackout stored by the button reads like an inquiry,
  with days left; "today only" shows only while the game's own blackout runs.
