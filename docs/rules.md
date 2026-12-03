# Core rules

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page lists exact check rolls, DCs, knockout penalties, and loot/audio mechanics across a night.

Rules of a night that no other page covers. Unless noted otherwise, checks roll a **d20** against the target DC.

## Setting out and coming home

- **Minimum kit:** Only a weapon is needed to set out — a blade, or a gun with ammo that fits it. Medicine is optional,
  like any other tool.
- **Load:** What is in your two hand slots and the size of your backpack add up in grid cells (a pistol 10, the SMG or
  shotgun 17, a combat knife 5; a satchel 18, the medium backpack 54, the large 72, a modular one with its pouches).
  Under 40 cells running, sneaking, hiding and heading home are 1 easier (5%); 80 to 99 they are 1 harder, 100 or more
  2 harder; a gun and a blade with a medium backpack costs nothing. It counts on fleeing a fight, sneaking past in a
  standoff, the patrol's and the Commissary guard's hides, talking past the Foundry's night watch, the Commissary bolt
  and heading home; never on a bribe,
  smokes, talking someone down or bait, and not on smoke, which covers any load. The HUD says when your load is light
  or heavy, and the buttons' odds include it.
- **Heading home:** A d20 check against DC 4 (plus half the alarm while the boss stands, plus 1 with six or more finds
  in the bag, plus or minus your load), so a quiet exit fails 15% of the time. On a failed exit, 40% of the time you spot them first and open in
  a standoff rather than a close fight; retrying `head_home` after being caught drops the DC to `min(home_dc, 2)`.
  Past a side passage heading home is not offered until the boss room is dealt with or the trappers are paid (see
  [Side passages](side-passages.md)).
- **Coming home hurt:** Returning while bleeding or at half health or less (where the health bar turns red) risks a
  minor wound unless a luck roll saves you.
- **Getting knocked out:** Wipes all loot found during the night (`lose_found`), inflicts a **major wound**, and rolls
  to lose each kit item at 10% per grid cell it takes up, up to 90%. Kit set down on the ground counts as carried
  (Expedition Framework's `lose_items` covers it), so dropping gear before a fight does not keep it safe.
- **Boss identity:** No line at the start of a night names the boss. Before setting out, the boss is known only from a
  rumor (the area's map card or a customer who passes it on; see [Customer rumors](rumours.md)). During a run, sparing
  someone, hearing out a friendly stranger or buying the Sump's pump crew a smoke right before the final room can also
  name who is waiting.
- **Boss jackpot:** 200 credits in the Sump, 450 in the Annex, and 950 in the Foundry, rolled between 50% and 100% of
  that figure, with three finds. Past a side passage it rolls between 75% and 150% of the figure, with four finds.

## Fighting

- **Distance:** each enemy is close or at range on its own, shown at the end of its line. Brawlers close in by
  themselves, spending a turn; shooters stay where they are; someone who joins mid-fight arrives at range. When you're
  jumped or a swarm boils out, everyone starts close. A swing at an enemy at range rushes that one (see **Melee
  rushing**). *Break back to range* backs you off from everyone close, a d20 check against 9 plus each brawler on you.
  A gun with firepower above 70 hits a close enemy for 2 more and one at range at 1 less to hit.
- **First strikes:** Enemies in a room can spot you first and attack before you act: 15% chance, plus 2% per point of
  alarm.
- **Running away:** A d20 check whose DC rises by 1 at half health or less (red health bar) and by 2 at a quarter health
  or less (5% per step). The odds shown on the button already include this penalty. Your load moves it too (see
  **Load** above), twice over in a tight room. It is 2 harder while anyone is close.
- **Cover:** *Duck into cover* is a d20 check against 6. For two enemy turns it gives +4 defense and +1 to your shots
  against shots, and against anything from an enemy at range. Against a blow from an enemy close to you it gives
  nothing: you defend as if standing in the open. The button's hover says so, and the log warns when a brawler reaches you
  behind cover.
- **Guard:** with a melee weapon in hand while someone close is about to strike you (not shoot), *Guard* takes the
  turn and rolls a d20 against the
  weapon's length: **6** with a reach of 6 or more (crowbar, stun baton, combat machete) outside a tight room, **9**
  with reach 5 (combat or kitchen knife, lead pipe, meat cleaver) or a long weapon in a tight room, **13** with anything
  shorter or a d3 weapon. It steps you out of cover whether it holds or not. If it holds, every blow from a close enemy
  in the coming enemy turn rolls against your defense +4 (+5 with a second melee weapon in hand). A blow the guard
  turned, one that would have landed without it, leaves that enemy **opened up**: +3 to your next swing at it, through
  its next turn. Guns and fists can't guard, and a shot is never a blow. See [Melee weapons](melee.md#guard).
- **Two weapons (dual attack):** with two weapons in hand, one button rolls both. *Fire both* (two loaded guns, any distance): the
  stronger gun shoots, then the other, each at **-3** (a gun fired one-handed). *Strike with both* (two melee weapons,
  the focused enemy close): two swings, both at full odds. *Strike and shoot* (a melee weapon and a loaded gun, the
  focused enemy close): the swing at full odds, then the shot at -3. A gun with a reach of 6 or more (the SMG, the
  shotgun) never pairs: it keeps *Fire*. Any melee weapon pairs. The button shows both weapons' odds. Each shot spends
  its round, raises its own alarm and may wear its gun; aim steadies one shot (the first of *Fire both*, the shot of
  *Strike and shoot*); one press leaves you exposed once. The second roll goes at the first one's target, or, if that
  one dropped, at the next enemy standing, which the focus moves to (a blade only if that one is close); with nobody
  there it finds no one and a gun spends no round. An enemy your guard opened is +3 to both swings. With a far enemy
  focused, the swing buttons rush as before (*Strike*). See [Melee weapons](melee.md#two-weapons).
- **Tight rooms:** everyone is close, there is no backing off or cover (*Guard* is still offered), aim stops at +3, a long gun rolls two dice and
  keeps the worse (see [Margins](#margins)), a long blade is -1 to hit, and an unsuppressed shot is 2 alarm (see
  [Melee weapons](melee.md#tight-rooms) and [The room ahead](#the-room-ahead)).
- **Melee rushing:** Rushing in costs 2 to hit, or 1 with a long weapon; it closes on that enemy only (see
  [Melee weapons](melee.md)).
- **Plated enemies:** One regular in each area turns rounds: the Sump's snapping turtle, the Annex's riot frame and the
  Foundry's slag scraper. A shot loses their plating (8, 8 and 9) as well as any armor, so most land for 1 to 3; a melee
  blow loses nothing. They hit weakly and carry little. See [Melee weapons](melee.md#plated-enemies).
- **Non-lethal guns and soft rounds:** Soft rounds strip armor first and halve what remains, and `non_lethal` guns
  accept only non-lethal ammo unless also tagged `soft_shells` (as Gunsmith Expansion's riot gun is before conversion).
  See [Non-lethal takedowns](non-lethal.md).
- **Weapon wear:** Each shot has a 5% chance to drop the gun one condition step (e.g., good to fair), never below poor.
  Stats and value drop with condition, as in the base game.
- **Enemy weapons and lines:** Each enemy fights with its own weapons. A heavy blow prefers a `heavy` attack, an aimed
  shot a `single_shot` gun, and the sound reflects which fired. The combat line also uses the attack's own hit/miss
  text, except that a heavy blow or aimed shot that lands uses Night Expeditions' dedicated line, a shot that misses you
  in cover uses the cover-miss line, and a blow your guard turns has its own line (see
  [Extending](extending.md#adding-an-enemy-or-a-fight)).

## The room ahead

Each room's **tight** is settled one room ahead: on arrival in a room (or at the entrance, for the first one) the next
room is decided, so nothing you do where you stand changes it. The chance is 25% a room in the Sump, 15% in Annex Nine
and the Foundry, and 35% for each of the Commissary's two stock aisles; the boss room and the Commissary's shop floor
are never tight.

What you hear is a separate roll: a tight room is heard 75 times in 100, an open one 10. A warning is right about 71%
of the time in the Sump and 57% in the Annex and the Foundry; no warning is not a promise either. You hear it in two
places: the *Push deeper* button says it sounds cramped ahead, and once the room's business is done (its scene, or a
fight won) the log has a line about the way ahead. Arriving in a tight room says so, and the HUD shows **TIGHT
QUARTERS** while you are in one.

A [side passage](side-passages.md) leads into rooms nobody has mapped: the first is decided as you take it, with no
warning, and the rest as usual.

## Nerve

Buttons show the totals to reach, not a percentage: *Make a run for it* reads like "d20(+2) / 11", a d20 plus your
modifier and the total that gets you away. Rolls with [margins](#margins) add their numbers at either end.

The tactics buttons (*Steel yourself*, *Guard*, …) sit side by side in a row, and the supplies buttons (the drugs,
*Patch up*, *Reload*, …) are squares showing the item each uses, as in the bag, with the count of a stack in the
corner. Everything they say, the numbers and costs included, is in their hover tooltip: an info icon beside a tactics
button marks one, and a square's tooltip opens with what the button does. Explore, attack and move buttons keep their numbers, costs and warnings beside them, and a longer
description, where there is one, is in the hover.

You start each night with **1 Nerve**, shown beside the alarm. ***Steel yourself*** spends it before a roll, in a quiet
room, an event, a standoff or a fight, and takes no time: in a fight the enemies do not act, and bleeding does not tick.
You are then **STEELED** (the status row says so) until your next risky roll, which is made with two dice: either one
reaching the number is enough. While you are steeled those buttons read "2d20˄(+2) / 11" (2d20↑ in Japanese and Chinese), and the log shows both
dice and the one kept. The status waits through any other action, room or fight; only one of these rolls spends it:

- **Getting away:** *Make a run for it*, *Break back to range*, *Ghost past* in a standoff, the Commissary guard's *Get
  behind the pallets* and *Make for the door*, the patrol's *Melt into the dark*, and *Pull out* (heading home).
- **Getting in or through:** the locker (*Jimmy the door*, *Shear the hasp*, *Work the tumblers*, *Wrench it open*),
  the barricade (*Wedge it apart*, *Put your shoulder into it*), the bulkhead's *Jump the relays*, the vent (*Time
  the pulses and sprint*, *Wrench the valve shut*), *Feel your way blind*, *Hold your breath and dive* and *Slog through
  the mire*.
- **Looking:** *Rummage around* (searching a room) and *Size up the boss*.

Never on attacks (aiming is their own way to prepare), on aiming, taking cover or guarding, on talk (bribes, *Pass a smoke*,
talking someone down, bait), on the stranger, on the slot machine, or on a hazard that hits you without a button.
**Nerve never applies to Deal, Buy them out or selling.**

With one point a night, the decision is which roll gets it. Two dice keep-the-better turn 50% into 75%, 20% into 36%
and 90% into 99%. Luck works on each die.

***Have a smoke*** (a pack of smokes, in a quiet room, once a night) gives +1 Nerve: smoked first it takes you to 2,
smoked after steadying it gives back the point you spent.

## Margins

Some rolls care how far you beat or missed the number. Their buttons add the margin's total to the line, last in green
when clean ("d20 / 11 / 16") or first in red when bad ("3 / d20 / 11"), and the log adds the tier to the roll
("[by 5: clean]", "[short 8: badly]"):

| Roll | Clean | Badly |
|---|---|---|
| *Draw a bead* | by 11 (a natural 15 or more): +5 aim instead of +3 | |
| *Rummage around* | a total of 16 or more: two finds instead of one | |
| A hazard stretch (no button) | by 5: you find something on the way through | |
| *Feel your way blind* | | short by 8 (a natural 2 or less): the cut also bleeds |
| *Hold your breath and dive* | | short by 8 (a natural 3 or less; only a 1 with a light): the cut also bleeds |
| *Make a run for it* | by 5: away without raising the alarm (a plain escape raises it 2) | |
| *Ghost past* | by 5: nobody so much as turns (a line of its own) | |
| *Get behind the pallets* | by 5: alarm -3 instead of -2 | |
| *Work the tumblers* | by 5: the owner never finds out (no owner check) | |
| *Wrench it open* | | short by 5: the usual hurt, and +2 alarm |

The first five were there before as tests of the natural die (a natural 15 on aim, 16 on a search, and so on), which
the button could not show and no modifier moved. At no modifier the ranges are the same numbers; now a light, a
sickness, a stim or a trade's eye moves them like the rest of the roll. Natural 1s and 20s keep their own rules: a
natural 1 is still a search blunder and a bleeding hazard, crits still need a natural 20 (less with a crit bonus), and
a gun still jams on its lowest faces.

[Nerve](#nerve)'s two dice help here too: at a DC of 10 with no modifier, a clean roll (by 5) goes from 30% to 51% and
a 2 or less from 10% to 1%. Luck works on each die.

**Long guns in tight rooms** roll two dice and keep the worse ("2d20˅ / 11"; the HUD shows **LONG GUN: two
dice, keep the worse**): at an even shot that is 25% where a flat -2 would leave 40%. The kept die also decides jams
and crits, so a long gun in there jams more and crits less. A pistol rolls one die, as anywhere.

## Ammo

- Each ammo item holds 4 rounds for any gun, and reloading takes only as many rounds as fit. A partly used item stays in
  the bag and is drawn from first. Topping up keeps already-loaded rounds; only switching ammo type dumps them.
- The status line's "Spare mags" counts all carried ammo items.
- Each base-game non-revolver pistol has its own shot sound (printed gun and Glock receiver: 9mm; handmade pistol:
  lighter crack; heavy handmade pistol: .45), the SMG and Gunsmith's compact SMG fire a burst, and revolvers and other
  guns keep the game's default sound. Suppressed guns play silenced single-shot or silenced burst sounds instead (see
  [Extending](extending.md#items-no-patch-needed) for tags). Any gun with no playable sound falls back to the pistol
  sound.

## Failed and successful tries

- **Buzz (`fail.ogg`):** Plays when a try fails — locks, searches, bribes or talking someone down, sneaking past,
  running, combat tactics, event choices, or slot pulls. Missed attacks keep their own miss sound, and failures that
  hurt you keep only the impact thud.
- **Chime (`success.ogg`):** Plays when a try pays off — those same tries and event choices, slot wins, double finds on
  a search, and boss jackpots. Not played for normal attack hits or near-certain tries (aiming, heading home, or prying
  a locker or barricade).

## What searches find

- Each area rolls its own table (`ne_tier0` in the Sump, `ne_tier1` in the Annex, `ne_tier2` in the Foundry). A
  search can turn up a deeper find from the next table up, at `50 × (room ÷ rooms)²` percent, where rooms is the
  night's route: 5 in the Sump (four floors and the boss room), 6 in the Annex. Little on the first floors and most near
  the end: in the Sump 2% in the first room, then 8%, 18%, 32% on the last floor and 50% in the boss room; in the Annex
  1%, 5%, 12%, 22%, 34% and 50% (whole percents, rounded down). Never more than half, so most finds stay the area's own.
  Past a [side passage](side-passages.md) the chance follows the same route and holds at 50% beyond its end; it never
  counts the passage's hidden length. The status line shows the room's chance ("Deeper finds 18%") wherever a find can
  go deeper: not in the Foundry, whose table is the top one, nor on the [Commissary job](commissary.md), whose shelves
  roll their own table. Credits found are worth more the deeper you are, on a curve of their own (see **Credits**
  below).

| Room | 1 | 2 | 3 | 4 | 5 | 6 |
|---|---:|---:|---:|---:|---:|---:|
| Deeper find, Sump (%) | 2 | 8 | 18 | 32 | 50 (boss room) | |
| Deeper find, Annex (%) | 1 | 5 | 12 | 22 | 34 | 50 (boss room) |

- **Credits:** a stranger's thanks and what enemies drop pay `100 × (floor − 1) / (floor + 1)` percent more: 33% on
  the second floor, 50% on the third, 60% on the fourth, 66% on the fifth, flattening toward but never reaching double
  (81% on the tenth). The boss jackpot is an exact figure, outside the curve.

| Floor | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Credits bonus (%) | 0 | 33 | 50 | 60 | 66 | 71 | 75 | 77 | 80 | 81 |

- **Keycards** (the game's access card table): none in a plain Sump find, 1 in 46 of the Sump's deeper finds, 1 in 22
  Annex finds, 2 in 11 of the Annex's deeper finds, and 2 in 17 Foundry finds. Those deeper-find odds hold per deeper
  find; how many finds are deeper depends on the room (above), so over all the finds of a floor the Sump turns up 1 in
  575 on the second floor and 1 in 144 on the fourth, and the Annex 1 in 19 on the second and 1 in 11 on the fifth.
  Looters drop one 1 time in 10, an enforcer's kit about 1 in 10 (sec keycard), and the Annex and Foundry bosses' drops
  keep their own odds.
- **The Sump's water and food:** 3 in 14 Sump finds are water: bottles of ghostwater, a quarter to nine tenths full,
  now and then one of basewater, four tenths to full (each bottle its own amount), or purification supplies (tablets, water filters, hydroreed filters and the odd UV filter). 2 in 14 are cheap food
  (cup noodles, snack bars, processed cheese, or a pick from the game's packed food). The Sump's deeper finds and its
  boss's finds carry both: water 1 in 26 and food 1 in 40.
- **Shared stock and an area's own:** each table is a core any area may draw plus the area's own goods. A tier's core
  holds the core below it, so plain tools, materials, bandages and ammo turn up at every tier, and a deeper find is the
  next tier's core with the home area's own goods, never another area's. The Foundry's own goods are its dead
  machinery at salvage prices: scrap, ingots, an overclock module, common electronics and a blast-furnace module.
- **Tier 3:** a table above the Foundry's (`ne_tier3`: luxury goods and top kit the game never puts in a loot table,
  plain guns, and the Foundry tier's core) waits for a deeper area. No area reaches it yet; an area with `top_tier: 3`
  does, and then its finds are tier 3, its boss's included. The peddler, the slots and the black lamp never reach it.

## Keypad lockers

- **The card:** on 25% of days, each area may show the map card "A keypad on an old locker" with today's 4-digit code.
  Each area has its own code, new the next day, so a code for one area or day opens nothing elsewhere; reloading a day
  you didn't save rolls it again, together with the day's other cards. With Zoh Framework the customer who tells you
  about the card says the code, and the card then only says it came by word of mouth: the conversation is the one place
  to get it. Without Zoh Framework (or with one too old to word the line), the card shows the digits.
- **That night:** the area puts one locker on the way, on a random floor, moving on to the next floor when something
  else is already due there. That locker, the first one met on that floor, is the only one with a keypad beside the
  padlock: one code opens one locker. Every other locker is a plain one.
- **Punch in the code:** the right code opens the locker silently with 3 finds (one more than the tools), and someone
  claims it 10% of the time. Each wrong code adds 1 alarm. A locker takes 2 wrong codes in all: backing away and coming
  back keeps the count, and after the second the keypad is dead. Prying, cutting, picking and forcing still work.
- **Write it down:** nothing inside shows the code again or fills it in. Note it from the card before you go in.

## Ship bays

- About 1 find in 300 also turns up a ship bay — a Storage Bay or a Machine Bay, at even odds. Any find counts, from a
  room search to the boss's hoard, except enemy drops. The peddler never sells one.
- At roughly six finds per night, that averages one bay in about 50 nights (about 1 in 35 with an SMG in the Sump, or 1
  in 100 with a knife in the Annex).
- A bay is a container and will not fit inside a bag; carry it home in a hand.

## The peddler

- **The cart:** two finds from the area's table, one from the table above (the Foundry's own in the Foundry), a
  bandage, and one tool (flashlight, smoke or flashbang grenade, crowbar, wire cutter or metal scanner). What you sell
  him joins the cart.
- **His prices:** he sells at 85% of an item's value and pays 80% for yours (84% to a fence, who knows what her goods
  are worth; see [Trades](#trades)). The negotiation screen shows each as a
  "Discount" line, beside the game's own lines (an addiction, a perfume) and before any bargain. Your shop's retail
  markup does not apply to him. Paying less than he asks means nothing can be bought and sold back for a profit.
- **His purse:** 100 credits in the Sump, 240 in the Annex and 320 in the Foundry. What you spend with him he can spend
  back.
- **Wary:** robbed earlier in the run (when he doesn't refuse to trade outright, half the time) or at black market
  standing -50 or below, he sells at full price, pays 60%, and his purse is halved.
- **Leaving:** after the first time you close the counter, he packs up 30% of the time.
- **Never tier 3:** his cart stops at the Foundry's table, wherever he stands.

## Dealing

A trader can sell their way past people. Deal and the night round's camp open the game's own trade window on a
buyers' counter: it buys only what is listed below, at the prices below, up to the buyers' purse, and sells nothing.
The counter shows each price and greys out what they won't take.

- **Who buys (Deal):** a standoff whose people are all human, with no boss, no Kade, nobody come to claim what you
  took, and not the Commissary's guards (they are on shift, and the food is the job).
- **What sells:** trade stock (`#trade_stock`): small and large bottled water, water rations, cat bars, Li-Eat bars,
  processed meat and cheese, ribwiches, raw, small raw and fat meat, meat scraps, caffeine and fanta pills, dream and
  nightmare dust. A plain bottle of water and cup noodles are not stock: they are in a usual night kit, so listing them
  would put Deal before nearly every player. They sell only as a trade's own goods (below). Smokes stay the standoff's
  own action; medicine and injectors are not stock.
- **Price:** the game's own value for the item (a bottle counts its water, priced full), at 100%. A trade's own goods
  fetch 150%: the water merchant's water (every `#water`, plain bottles included), the apprentice's food (every
  `#food`, cup noodles included), the rancher's meat (raw, small raw, fat meat and scraps), the chemist's drugs (the
  pills and dusts). One premium in every area.
- **Purse:** twice what the group would drop (a lookout 8, a scav 20, an Annex looter 60, a welder 100). It is the
  counter's budget: the counter refuses an item worth more than what is left of it, so a sale never pays less than an
  item's price. Deal is offered only when at least one unit you carry fits the purse at its counter price, so dear meat
  (raw meat, 159) sells only to a group that can pay for it.
- **Deal:** the press opens the buyers' counter, with no roll yet; the button's hover shows their purse and the roll's DC. Put
  down what you choose and close it. Closing a sale rolls d20 against 6, bribe's odds (3 with regulars, below): on a
  success the sale stands as one Deal, however many units it took, and they go; on a failure they keep what you put
  down, take back the credits they paid, and it is a fight. What you hand over is what is at stake. Closing with nothing
  sold rolls nothing: the standoff goes on, without Deal for the rest of it. Deal pays where a bribe costs, takes bag
  space where a bribe takes credits, and leaves someone who remembers, so it is never likelier than a bribe on a first
  meeting.
- **Regulars:** a night with a sale in an area (a Deal or the night round) makes that area's people regulars, counted
  at the night's end (`memory.ne_regulars_<area>`), so they know you from the **next** night: a standoff there opens
  with their greeting and Deal is DC 3. Nothing a sale does tonight eases tonight.
- **Orders:** regulars may ask for one item: the first Deal with regulars that stands, with no order open, places an
  order for the first item it sold, written down at the night's end (so it can't be asked and filled the same night).
  A Deal that stands on a later night with that item among its sales pays 20 credits more and clears it; the greeting
  names it. Orders are settled once per Deal, after its roll, so a failed Deal fills and places none. One order per area, kept
  in `memory.ne_order_<area>` (the item's `stock_code`) and `memory.$ne_order_<area>` (its name), `<area>` being
  `sump`, `annex` or `foundry`.
- **The night round:** once an area has regulars from an earlier night, their camp is one of that area's room events,
  as long as you carry stock and have not met it tonight: squatters on the Sump's island, families in the Annex's cell
  block, the strikers' kitchen in the Foundry. Selling opens the same buyers' counter, their purse (twice the area's
  tip: 50, 120, 160) its budget, with no roll: they are regulars. What they pay comes off the purse, and the counter
  opens again while the purse and your stock last; closing it with nothing sold closes the camp for the night. The
  camp's sales count for regulars and standing but fill no order (an order is the standoff's). The camp is in the forecast's room cards
  and the customers' rumours like any room event, whoever is asking, so a card can name it for a player its people
  don't know: met without regulars there, without stock, or after tonight's round, the camp watches you pass and buys
  nothing. The card's help line says who it buys from.
- **Buy them out (the fence):** pay 40% of a group's street value (a drop being worth about twice its credits; at
  least 5), when you carry that much; d20 against 6. On a success you pay and take what each of them carries (their
  drop roll), with no fight; on a failure nothing is paid and it is a fight. It counts as paying people off, as a
  bribe does: the black market hears of it.
- **Standing and the ledger:** each sale (a Deal that stood, a camp counter that sold) raises the lower level by what
  the counter paid, on the game's trade scale: +0.25 per 100 credits (a 200-credit Deal is +0.5), through the night's
  usual settle ([The city hears](reputation.md)); a failed Deal books nothing. Buy them out is +0.25 to the black
  market. The night log says you
  sold below ([Ledger](ledger.md)).
- **Other odds:** Deal and Buy them out are buttons of their own; talking down, smokes, bribes and the peddler's
  prices are unchanged.
- **No kill:** a Deal that stands or a buy-out that goes through ends the standoff with nobody hurt, so it never counts toward the
  Precinct's [inquiry](lockdowns.md) in Annex Nine; a failed one is a fight like any other. An area shut by an inquiry
  keeps its regulars and its order for when it opens again.

## Patrols

Each area has its own patrol among its room events. Only the Annex's is hostile by default.

- **Annex Nine (`patrol`):** a hired patrol. Smoke slips you past (alarm -4); hiding is a DC 8 check (12 when security
  is hunting you, 5 when it looks away, plus or minus your load) that lowers the alarm by 4 and, one time in five,
  leaves a straggler you can drop from behind. A failed hide is a fight with one of the area's regular fights. Keep
  moving costs nothing.
- **The Sump (`patrol_sump`):** the night pump crew, city workers doing the gates. Let them by and they pass with a
  word or a grumble. Hand over a pack of smokes and they tell you what waits in the next room (as a friendly stranger
  does), or who holds the last one when the next room is the boss's. Shaking them down (DC 10) is the only thing that
  turns them: it counts as robbing someone for the lower level and the ledger's greed, raises the alarm by 2, and pays
  2d(tip) credits (2 to 50), or on a failed roll the shouting brings one of the area's regular fights.
- **The Foundry (`patrol_foundry`):** the works' night watch has seen you and asks you to leave.
  - **Walk out:** the night ends at once with what you carry: the same `extracted` outcome as heading home, but with
    no home check, since the watch sees you to the gate. As with heading home, the night counts as a clear (for
    `game.clears` and the Foundry's upper-level standing) only if the boss was already dealt with, and it is not
    offered past a side passage until the boss room is dealt with or the trappers are paid.
  - **Talk your way past:** DC 10 plus or minus your load (7 at security 50 or more). Pass and you stay; fail and the
    alarm rises by 1 and the watchman will not hear it again from you, leaving the other choices.
  - **Pay him off:** the area's tip, 80 credits, when you carry that much: no roll, and it counts as a bribe (black
    market standing, the ledger's debts).
  - **Stand your ground:** the alarm rises by 2 and a foundryman fights you.
  - **Smoke:** slips you off as from the Annex patrol (alarm -4).
- **When security hunts you** (standing -50 or less), the Sump and the Foundry get the Annex's hunting patrol in place
  of the crew or the watch: the same smoke, the DC 12 hide, and keep moving.

## Trade tools

The game's starts other than the gunsmith carry tools of their trade, and some of them open rooms. Only the bag
decides: any start that buys the tool gets the same button.

| Tool (`#tag`) | Items (start) | Where | What it does |
|---|---|---|---|
| `#assay` | `chem_scanner` (chemist) | Cooler; tainted water (Sump) | Tests the vials as a scanner does; reads the water: cross with no check, not used up |
| `#water_test` | `water_test_strip` (water merchant) | Tainted water | Cross with no check, one strip a try; a carried chem scanner is used first |
| `#med_card` | `med_keycard`, `cmd_keycard` (fence) | Cooler | Opens the staff tray: labelled doses, as a scanner's test |
| `#eng_card` | `eng_keycard`, `cmd_keycard` (fence) | Vent (Foundry) | Shuts the main from its panel: no check, silent, one find |
| `#keycard` | `sec_keycard`, now `cmd_keycard` | Door (Annex) | As before |
| `#marker` | `marking_pen`, `labeler_blue` (rancher, aquafarmer) | Heading home | Home DC 1 lower (5%), the Commissary bolt too; shown on the button |
| `#seeds` | `nutrifruit_seed`, `fillerweed_seed` (farmer), `coffee_bean` (chemist) | Stranger | A gift: DC 8 (food 10; each 2 less for an apprentice), same tip and thanks, counts as mercy |
| `#decoy` | `rat` (rancher) | Standoff, people or animals | Throw it wide: sneak 5 easier; the rat is gone. A dead rat works the same: the game keeps its id, so the text is written for a thrown rat, live or not |
| `#food` | now `nutrifruit` (rancher) | Feed, bait, stranger | As any food |
| — | `black_lamp` (fence) | Any room but the Commissary's, once a night | Lit: alarm +1; 40% + black market / 2 (5–95%) calls sellers with three stolen goods from the night's tier (heat 40) at 60% of value to the fence, 85% to anyone else. They buy nothing |

Not keys (yet): water purification tablets, green serum, kotton fabric, nutrient tablets. A used test
strip (spent by day) still counts as a strip.

## Trades

Your trade is what you know, not what you carry. You have a trade when the save began as that start, when you own the
trade's network upgrade (the one that start is given, which any save can buy), or when you carry the trade's guide
book tonight.

| Trade | Start | Network upgrade | Guide book |
|---|---|---|---|
| Water merchant | `water_merchant` | Water trader | `water_guide` |
| Chemist | `chemist` | Retired chemist | `chemistry_guide` |
| Rancher | `rancher` | Retired rancher | none |
| Aquafarmer | `aquafarmer` | Aquaculture | none |
| Hydroponic farmer | `hydroponic_farmer` | Retired farmer | `hydroponic_guide` |
| Gunsmith | `gunsmith` | Retired gunsmith | none |
| Fence, apprentice, rock bottom | their start | none | none |

A mod's own start is no trade unless a pack says so ([Extending](extending.md#trades)). Every trade reads the room: a
line on entering where the room touches their work, and an edge in the same room (the gunsmith's is the line alone).

| Trade | Where | What you see | What it changes |
|---|---|---|---|
| Water merchant | Tainted water | Rot that burns but only sickens by the mouth | A failed wade still hurts; you are never sick from it |
| Water merchant | Sunken pit | Still water, no pull | A failed dive still hurts; it never opens a bleed |
| Water merchant | Vent (Foundry) | Water, not smoke, and a drip line | A failed dash is the halved scald, with no bottle spent |
| Water merchant | Rising water (Sump) | A headgate about to go | The flood is the area's plain hazard, not 1 harder |
| Chemist | Tainted water | Solvent rot that gets in by the mouth | A failed wade still hurts; you are never sick from it |
| Chemist | Cooler | Which ampoules are cut | A stim never goes wrong: a 1–3 is a clean dose, as with a scanner (the button's hover says so) |
| Chemist | Standoff | Among ordinary people, half the time one is in withdrawal | **Offer a dose:** a dream dust or a painkiller, no roll; they let you by. Counts as paid (debts, black market) |
| Rancher | A room's animals | You hear them first | An all-animal group you meet in a room never strikes first. A room ambush (the room roll's 1) and the rat warren still jump you |
| Rancher | Standoff with animals | They are feeding, not hunting | Sneak and throwing a rat wide are 3 easier |
| Aquafarmer | Sunken pit | Still water and silt, like a tank's bottom | The dive is 3 easier |
| Aquafarmer | A room's snapper | It bites only when cornered | A snapper you meet in a room never strikes first; sneak and throwing a rat wide are 3 easier |
| Hydroponic farmer | Vent (Foundry) | She smelled it a room back | The dash is 2 easier |
| Hydroponic farmer | The Foundry's hazard | Hot metal and rot, smelled coming | The hazard roll is 2 easier (the Foundry only) |
| Hydroponic farmer | Tainted water | Nothing grows in it | A line only (a water merchant or chemist says theirs instead) |
| Fence | Locker | Whose mark it is: a drop, not a home | Its owner turns up half as often |
| Fence | Peddler | He sees her eye for stock | He pays her 84% instead of 80% (still under the 85% he asks); not when he is wary |
| Apprentice | Stranger | What they want before they say it | Medicine, food and seeds are each 2 easier (6, 8, 6) |
| Apprentice | Standoff with deserters | (no line) | Talking them down is 2 easier (5); still only at security 50 or more |
| Rock bottom | A room's Sump people | They take you for one of theirs | An all-human group you meet in a Sump room never strikes first |
| Gunsmith | Standoff with guns | How many carry, which guns are neglected | Nothing: information only |

Nobody in withdrawal among a boss's group, enforcers, Kade, or the Commissary's guards: each is there for a reason a
dose does not answer, and Kade's meetings carry over from night to night. Smokes still work on them. No trade spares a
boss's group the first strike, and a room ambush (the room roll's 1) still jumps every trade. Rock bottom is a stranger
outside the Sump. Each row reads its trade's value, from `trade_water_merchant` to `trade_aquafarmer` and
`trade_gunsmith`, never the start itself ([Extending](extending.md#trades)).

## Gunsmith Expansion

With Gunsmith Expansion installed, its loot joins the tables in `ExpeditionFramework/loot.json`: reload and steel ammo
in supplies and scavenger/enforcer drops, .45 AFP and 12 gauge rounds in supplies and enforcer drops, ammo/parts/weapon
crates in drops and the arms table, and a rare collector crate from Foundry bosses. Crates open at home using
Gunsmith's own odds. Its less-lethal pistol and riot gun also integrate with [Non-lethal takedowns](non-lethal.md)
(and become live guns after conversion), as do its Improvised Stun Prod, Shock Baton and Pulse Pistol (the Prod and
the Pulse Pistol turn lethal with a Voltage Delimiter fitted; their tags come from Expedition Framework's own Gunsmith
file, so an older Expedition Framework fights them as plain melee). The hand cannon and gilded pistol reload as
revolvers. Without Gunsmith
Expansion, none of these entries roll.
