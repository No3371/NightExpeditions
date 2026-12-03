# The Commissary job

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page reveals when the food thief asks you along, how the night is booked, the job's rooms,
> guards and loot, and what being seen costs.

The game's food thief (`foodThief`) sells stolen food and says they hit the Commissary. Now and then, after a deal, they
ask you along on the next job. Say yes and they name a night; on that night only, **The Commissary stores** is on the
night map. It is a short job: five rooms, mostly shelves, with the night staff walking the shop floor and, now and then, the
back of the stockroom. Everything you
take is stolen goods, and being seen costs you with the precinct and, more, with the lower levels.

The offer needs **Zoh Framework** (it is a choice in the thief's small talk). Without it, or with an Expedition Framework
that cannot book the night (`/ef.remember`), the thief never asks and the job never shows.

## The offer

The thief asks at the goodbye after a deal, or when you send them away after one: the same moments that carry
[customer rumors](rumours.md) (`done_after_deal` and `dismiss_after_deal`, 30% each in the story header). When the
thief talks there, one talk in six stays an ordinary rumor, so about **one deal visit in four** brings the offer
(30% × 5/6). They do not ask:

- a player who started with the **Maimed** perk: no night area shows for Maimed, so the job could never be taken (they
  say nothing, and the talk passes on its rumor instead);
- while a job is booked and its night has not passed;
- within 4 days of a refusal;
- while your lower-level standing is below 0 (the lower levels' word is how the thief picks a partner).

The Maimed check needs a Zoh Framework with `/ps.perk`. With an older one the story still loads: the check is skipped
(the log shows `unknown_verb: No driver registered for /ps.perk; the call is skipped` each time the thief gets that
far) and the thief asks a Maimed player as before, for a job that never shows on the map.

No other customer ever offers. The thief is a vanilla customer the game sends on its own schedule, so the offer can be
rare; the story's `/rand 1, 7` roll and the moment percents are the knobs.

You answer in the conversation:

- **"I'm in."** The thief names a night 1 to 3 days ahead: "Tomorrow night" for the next day, otherwise the weekday
  (the game's calendar starts on a Sunday at day 0). That night the job is on the map. A job not taken lapses: the
  area is on the map on the booked night only.
- **"Not me."** "Suit yourself." No offer for 4 days.

A talk that brings the offer passes on no rumor.

## The night

| Room | Count | What is there |
|---|---|---|
| Stockroom (`commissary_stock`) | Rooms 1 and 2 | Shelves: two searches; from room 2, now and then a guard checking the back; 35% each is a [tight](melee.md#tight-rooms) aisle |
| Shop floor (`commissary_floor`) | Rooms 3, 4 and 5 | Shelves (two searches) and the night staff's round |

Each room's text is one of three. There is no boss, no map card and no side passage, and you can head home from any
room.

**The guard's round.** In the second stockroom a guard checks the back with a chance of `15 + 5 × alarm` percent (15%
at alarm 0); the first stockroom is always quiet. Entering a shop floor room, a guard comes down your aisle with a chance of
`25 + 20 × (room − 3) + 5 × alarm` percent: 25% in room 3, 45% in room 4, 65% in room 5 at alarm 0, and 5 points more
per point of alarm. He is a tired night guard, and you choose:

| Choice | Check | Success | Failure |
|---|---|---|---|
| Get behind the pallets (`commissary_hide`) | d20 + your gun's handling (as when sneaking) vs. the sneak DC, 2 lower in the stockroom (the stock is stacked high), plus your [load](rules.md#setting-out-and-coming-home) | He passes; alarm -2 (-3 on a clean hide, by 5: see [Margins](rules.md#margins)) | Found: alarm +2, then a standoff with the guards |
| Make for the door (`commissary_bolt`) | d20 vs. the head-home DC (your load counts) | Out the service door: you get home with what you carry | Found: a standoff with the guards |

**The alarm.** At alarm 6 or more, a shop floor room opens with whistles and torches: the guards are waiting, and it is
a standoff at once. Failed searches raise the alarm by 1. A search that rolls a natural 1 knocks over a tower of tins:
the room's searches are gone and the alarm rises by 3, but no fight starts on the spot. The noise makes the next guard
likelier, and at 6 they are waiting.

**Tight aisles.** Each stockroom is tight 35 times in a hundred, decided one room ahead like any [tight room](rules.md#the-room-ahead):
the stock is stacked to the ceiling and the gaps are a shoulder wide. A failed search there knocks stock over: alarm +2
instead of +1. A fight in a tight aisle (a guard who finds you checking the back) plays by the tight-room rules. The shop
floor is never tight: it is where the guards walk, and a tight floor would stack on their round.

**Standoffs** are the usual Night Expeditions ones: a bribe, smokes, sneaking past, or a fight. The guards are people,
not monsters: sneaking past is always on offer, and a bribe is whenever you carry the price (60 credits a guard, 120
for two). Being found still counts as seen, however it ends.

**The guards** (`ne_enemy_commissary_guard`): 10 health, defense 10, attack +2 and a baton for 1d6, no armor, bribe 60;
`drop_chance` 50 and `drop_credits` 8, with items from his own table (below). In room 5 two of them can come together.

Searches use DC 9; a total of 16 or more finds two things ([Margins](rules.md#margins)). Nobody bleeds in the Commissary's stockroom: the job has no
body finds.

## The loot

Every search find comes from the shelf table, and every guard drop from his own. Each item is **stolen** with heat
**25**, the heat the food thief's own goods carry.

| Table | Item | Weight | Commissary price |
|---|---|---:|---:|
| `ne_commissary_shelf` | Processed milk (`processed_milk`) | 80 | 16 |
| | Processed juice (`processed_juice`) | 80 | 14 |
| | Nutrifruit (`nutrifruit`) | 80 | 12 |
| | Galaxy Blend (`galaxy_blend`) | 60 | 25 |
| | Processed meat (`processed_meat`) | 40 | 25 |
| | Water ration (`water_ration`) | 20 | 30 |
| | Food stamp (`food_stamp`, a genuine 40-credit stamp) | 10 | 40 |
| `ne_drop_commissary_guard` | Processed meat | 20 | 25 |
| | Bandage (`bandage_item`) | 10 | 8 |

One find in 37 is a food stamp: about one stamp every 4 to 6 nights on the job. A found stamp is redeemed at the
Commissary like any other. Measured credits and finds per night are in [Balance](balance.md#the-commissary-job).

## Being seen

A Commissary night counts as **seen** if you fought (any fight), were caught heading home, or were found by a guard or
the alarm (even if you then bribed or slipped away). A seen night costs, once each:

| Faction | Seen | Fought | Night log |
|---|---:|---:|---|
| Security | -0.75 | -1.5 | Seen: The Commissary filed a report with the precinct, and your description is in it. Fought: The Commissary filed a report with the precinct: you laid hands on their night staff, and your description is in it. |
| Lower level | -3 | -3.5 | Seen: Word got round the lower levels: someone was seen robbing the Commissary, the food they queue for. Fought: Word got round the lower levels: someone robbed the Commissary, the food they queue for, and fought the night staff to do it. |

A night with any fight (an ambush, a failed sneak or bribe) books the fought cost instead of the seen cost, not on top
of it. Both are booked outright: they do not wait on the chance a faction hears, and they sit outside the ledger's
nightly ±1.5 cap (see [The city hears](reputation.md)). The game's difficulty multipliers then apply. -0.75 security
is a loud Annex night; -1.5 with a fight is the most the ledger lets any other night cost a faction. -3 and -3.5 lower
level sit inside the game's own one-off changes (-1 to -5), about 1800 and 2100 credits of lower-level trade. The
fight weighs most with security, the precinct the guards answer to; the lower levels resent the theft of their food
more than the brawl. The game's perks step every 20 points, so a step takes 27 seen or 14 fought jobs at security, and
7 seen or 6 fought jobs at lower level. A night nobody sees costs nothing extra. The rest of the night (mercy, robbing a stranger) still settles through the ledger as anywhere.

**A guard killed opens the precinct's inquiry.** Kill a Commissary guard (outright, or finish one who gave up or was
put down soft) and the precinct shuts the stores for 2 days after the night: 1 at security 50 or more, 3 at -50 or
less. The night log says so. The stores show on the map only on a booked night, so you see it only if the thief books a
night inside it: the card is greyed with the reason and the job lapses with the day. The thief's story can't see the
inquiry, so it may still offer such a night. A guard knocked out and left breathing opens nothing. See
[Lockdowns](lockdowns.md).

## Save keys

| Key | Holder | What it is |
|---|---|---|
| `memory:night_expeditions:commissary_day` | Expedition Framework (`memory.commissary_day`) | The booked night's day. The area's `when` reads it; the job's start sets it back to 0 when it is that night |
| `memory:night_expeditions:ne_commissary_test` | Expedition Framework (`memory.ne_commissary_test`) | The debug panel's switch (below); 0 in play |
| `memory:night_expeditions:lockdown.ne_commissary` | Expedition Framework (kept by the framework) | The precinct's inquiry on the stores, as `investigation:LAST_DAY`; absent when none was ever opened ([Lockdowns](lockdowns.md#save-keys)) |
| `commissary_day` | Zoh Framework story variable | The story's own copy of the booked day, for the one-open-job rule |
| `commissary_ask_from` | Zoh Framework story variable | The first day the thief asks again after a refusal |

## Testing it

- **`ef-sim`:** rows `71–73` (see [Testing](testing.md)): a careful and a pushing player, and a booking row that checks
  the job shows on its night only.
- **In-game self-test build** (`-p:SelfTests=true`): the **send the food thief tomorrow** button in Night Expeditions' debug
  window queues the thief for the next day (see [In-game self-tests](self-tests.md)). To see the offer more often, raise
  `done_after_deal` / `dismiss_after_deal` in the installed `ZohFramework/main.zoh`. On a run started with the Maimed
  perk the thief should never ask: each talk after a deal is a rumor or nothing. Zoh Framework's own self-test check 25
  compares `/ps.perk` with the game's perk test.
- **DevTools build of Expedition Framework:** the `debug_memory` button **put the Commissary job on the night map** in
  Night Expeditions' debug window sets `memory.ne_commissary_test` to 1, which puts the job on the map whatever the day;
  the job's start sets it back to 0, so each press gives one job (see [In-game tools](testing.md#in-game-tools)).
