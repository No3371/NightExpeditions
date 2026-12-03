# Drugs and injectors

[All docs](README.md)

Nine drugs and injectors from the shop can be used on a night. Each use spends one item. The buttons sit with the
heal button (nightmare dust sits with the fight tactics), and only show while the item is carried and the dose can do
something. The drug buttons are squares showing the item, as in the bag, with how many you carry in the corner when it is more than one; the dust's button is in the tactics row. What a dose does is in the button's hover tooltip, under its name. The actions are in `ExpeditionFramework/consumables.json`; the effects they give are statuses in
`rules.json`.

Night Expeditions adds no new place to find any of them: you bring what you bought. Bandages, hemostatic bandages and
salve are medicine, so they stay on the heal button (see [Core rules](rules.md)).

## How long things last

A **turn** is one round of a fight (it counts down after the enemies act). A **room** counts down each time you move
on. An effect with both ends when either runs out, so a fight effect never carries into the next fight. Most doses
refuse a second dose while the first is still working, so the same drug never stacks with itself.

**Free** doses take no time: in a fight you still get your action, and the enemies don't get a free round. Doses that
heal or clean you out take your action, like the heal button.

## The doses

| Item (game id) | Tag | Where | Time | Effect | Lasts | Limits |
|---|---|---|---|---|---|---|
| Caffeine pill (`caffeine_pill`) | `stimulant` | Anywhere | Free | **Wired:** +1 to hit (shots and swings), +1 to searches | 3 turns / 2 rooms | Not while wired |
| Fentanyl pill (`fanta_pill`) | `painkiller` | Anywhere | Free | **Numb:** each enemy blow does 1 less damage (never below 1); -1 to hit | 4 turns / 1 room | Not while numb |
| Dream dust (`dream_dust`) | `dream_dust` | Anywhere | Free | Roll d6: **1** a bad trip; **2** nothing; **3–4** heal 1d4; **5–6** **High:** +2 to hit, +1 defense | High: 3 turns / 1 room | Once a room; not while high or on a bad trip |
| Nightmare dust (`nightmare_dust`) | `nightmare_dust` | Fights, at your target | Your action | d20 against 6 (11 against a boss); a natural 1–3 always fails. Hit: the target **chokes** (-3 to its attacks) and loses its next move. A natural 1–3 blows back: you get a bad trip. Any other miss does nothing | Choking: 3 of its turns | People and animals only; machines don't breathe |
| Pure white injector (`pure_white_injector`) | `adrenal` | Anywhere | Free | Washes out numb, high and a bad trip, then **Surging:** +3 to hit, crits on a natural 18–20, +1 defense. When the surge ends: **Crashing:** -2 to hit, -1 defense, -2 to searches | Surge: 3 turns / 1 room. Crash: 4 turns / 2 rooms | Not while surging, crashing, or with a crash still to come |
| Smelling salts (`smelling_salt`) | `smelling_salts` | Fights | Free | Clears shakes, a crash and a bad trip. **Alert:** the next hit, bleeding tick or trap that would knock you out leaves you on 1 health instead, and the alert is used up | Alert: until you move on | Once a night |
| Black injector, Synaprest (`black_injector`) | `cleanser` | Anywhere | Your action | Stops bleeding; clears sickness, shakes, a crash, numb and a bad trip; heals you to full. **Clean:** a new wound doesn't bleed, a bad trip doesn't take hold, and a crash doesn't come | Clean: 3 rooms | Once a room; only while one of those is on you, or you are hurt |
| Large purple injector, Immunivax (`large_purple_injector`) | `immune_booster` | Anywhere | Your action | Cures sickness; heals 3d6+3. **Immune:** tainted water can't make you sick, and bleeding hurts only every other time | Immune: the rest of the night | Not while immune |
| Pink injector (`pink_injector`) | `regen_injector` | Anywhere | Your action | Heals 2d4. **Mending:** after each action that takes time, heals 1 while you are hurt, up to 8 times; -1 to searches while it lasts | Mending: 8 heals, or 3 rooms | Not while mending |

"Anywhere" means rooms, standoffs and fights. The HUD shows each effect by name while it lasts (WIRED, NUMB, HIGH,
BAD TRIP, SURGING, CRASHING, ALERT, CLEAN, IMMUNE, MENDING).

**Bad trip:** -2 to hit and -2 defense for 3 turns / 1 room. It comes from dream dust (a 1) or nightmare dust blowing
back, and Clean stops it.

## What the healing shots are worth

The three healing injectors cost far more than a bandage in the game, so each heals far more than one. A bandage
(8 credits) heals 1d6+2, about 5.5, on a 30-health bar.

| Shot | Game price | Heals | Next to a bandage |
|---|---:|---|---|
| Bandage | 8 | 1d6+2 now; stops bleeding | 1 |
| Pink injector | 50 | 2d4 now, then up to 8 more, 1 per timed action while hurt | about 2.5 bandages of healing, spread out |
| Immunivax | 160 | 3d6+3 now; cures sickness; Immune for the night | about 2.5 bandages at once, plus a night's guard against sickness and bleeding |
| Synaprest | 350 | Back to full; stops bleeding; clears every bad effect; Clean for 3 rooms | up to five bandages at once, with the bleeding stopped and the next crash or bad trip blocked |

Health caps at 30, so none of them can heal its full price in bandages. Each is clearly stronger than the one below it
instead, and each keeps its own job: the pink is the slow mender to take early and walk off, Immunivax is the guard
for a night of tainted water and deep cuts, and Synaprest is the emergency shot that pulls you back from the edge.
Synaprest works once a room, so two of them can't refill your health twice in the same boss fight, and it takes your
action, so the enemies get their round while you inject.

## The rules behind them

- **To hit.** The drugs' to-hit change (`player.hit_mod`) is added to every shot (`values.shot_mod`) and every swing
  (`values.melee_mod`). Several free doses can be taken in one turn: the white stim, then a caffeine pill and dream
  dust, reach +6 at best (the white stim washes out a high taken before it).
- **Crits.** Your shots and swings crit when the natural d20 plus `player.crit` reaches 20. Only the white stim's surge
  raises it (+2). Enemy crits are unchanged.
- **Numb** dulls an enemy's blows only. Bleeding, traps and falls hurt as before.
- **The knockout save.** Every hurt Night Expeditions deals to you goes through one shared step (`effects.hurt`), and
  that is where Alert works: any hit that would take your last health, a bleeding tick or a trap included, leaves you
  on 1 instead, once.
- **The crash** comes when the surge is gone: it is checked at the start of each of your fight turns, when a fight
  ends, and when you move on. If you are Clean by then, the crash doesn't come.
- **Immunivax and the pure white.** In the game, some Immunivax shots are expired or counterfeit and a pure white can be
  a fake. Night Expeditions can't tell them apart, so every copy works as a genuine one.

## Making another pack's item a dose

Each kind of dose is a tag, so another pack can give it to its own item with `item_tags` (see
[Extending](extending.md#making-another-packs-drug-work)).
