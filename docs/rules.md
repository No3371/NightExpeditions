# Other rules

Rules of a night that no other page covers.

## Setting out and coming home

- Only a weapon is needed to set out: a blade, or a gun with ammo that fits it. Medicine is optional, like any other
  tool.
- Heading home is checked against 4 (plus half the alarm while the boss stands, plus 1 with six or more finds in the
  bag), so a quiet exit is cut off or meets someone 15% of the time.
- Coming home bleeding or at half health or less risks a minor wound. The health bar turns red at half health.
- Getting knocked out loses each carried piece with 10% per grid cell it takes up, up to 90%.
- No line at the start of a night names the boss. Before you set out, the boss is known only from a rumour: the area's
  map card, or the customer who passes it on. During a run, sparing someone or hearing out a friendly stranger right
  before the final room can also name who is waiting.
- The boss jackpot is 200 in the Sump, 600 in the Annex and 1000 in the Foundry, rolled between 50% and 100% of that.

## Fighting

- Enemies in a room can spot you first and attack before you act: 15%, plus 2% per point of alarm.
- Running from a fight is harder when you are hurt: the check is 1 higher at half health or less (where the health bar
  turns red) and 2 higher at a quarter or less, 5% a step. The odds on the button include it.
- Rushing in costs 2 to hit, or 1 with a long weapon (see [Melee weapons](melee.md)).
- A soft round takes armor off first and then halves what is left (see [Non-lethal takedowns](non-lethal.md)).
- A gun tagged `non_lethal` loads only non-lethal rounds. With Gunsmith Expansion installed, that is its less-lethal
  pistol, which takes the game's non-lethal 10mm. Its riot gun is the exception: no rubber 12 gauge exists, so it
  loads any 12 gauge and fires it soft (tag `soft_shells`). After the conversion kit both are live guns and take any
  rounds.
- Each shot has a 5% chance to wear the gun one condition step (good to fair, say), never below poor. Its stats and
  value drop with it, as in the game.
- Each enemy fights with its own weapons. A heavy blow uses its heaviest one when it has one, an aimed shot its
  single-shot gun, and the sound says which. So does the line, except for a heavy blow or aimed shot that lands.

## Ammo

- Each ammo item is worth 4 rounds in any gun, and a reload takes as many rounds as fit. A partly used item stays in
  the bag and is drawn from first. Topping up keeps the rounds already loaded; only changing ammo type dumps them.
- The status line's "spare mags" counts all ammo carried.
- Each of the game's non-revolver pistols has its own shot: the printed gun and the Glock receiver a 9mm, the handmade
  pistol a lighter crack, the heavy handmade pistol a .45. The SMG and Gunsmith's compact SMG fire a burst. The revolver
  and other guns, Gunsmith's pistols among them, keep the game's sound.
- A suppressed gun is heard as a quiet, silenced shot instead, or a silenced burst from either SMG.
- A shot from a gun with no playable sound always falls back to the pistol sound.

## Failed and successful tries

- A failed try plays a short buzz: a lock, a search, a bribe or talking someone down, sneaking past, running, a tactic
  in a fight, an event choice, a slot pull. A missed attack keeps its own miss sound, and a failure that hurts you
  keeps just the impact thud.
- A try that pays off plays a chime: the same tries and event choices, a slot win, a double find on a search, a boss
  jackpot. Not for a hit, and not for tries that almost never fail: aiming, heading home, prying a locker or barricade.

## Ship bays

- About 1 find in 300 also turns up a ship bay: a Storage Bay or a Machine Bay, at even odds. Any find counts, from a
  search to the boss's hoard, except what an enemy drops. The peddler never sells one.
- At about six finds a night, that is one bay in about 50 nights. A player who finds more sees one sooner: about one
  in 35 nights with an SMG in the Sump, one in 100 with a knife in the Annex.
- A bay is a container, so it won't go in a bag. Carry it home in a hand.

## Gunsmith Expansion

With Gunsmith Expansion installed, its loot joins the tables in `loot.json`: reload and steel ammo in supplies and
scavenger and enforcer drops, its ammo, parts and weapon crates in drops and the arms table, and a rare collector crate
from the Foundry bosses. Crates open at home with Gunsmith's own odds. Without Gunsmith these entries never roll.
