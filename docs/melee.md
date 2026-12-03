# Melee weapons

[All docs](README.md)

A melee weapon's damage die and hit bonus come from Expedition Framework's melee model: they are derived from what the
game reports about the weapon itself rather than a fixed list of item IDs, so melee weapons from other mods get numbers
too. When two melee weapons are in hand, the one with the higher die plus bonus swings, and *Strike with both* swings
the two (see [Two weapons](#two-weapons)).

With no melee weapon in hand, you fall back to **bare fists** (or a **gun butt** if holding a firearm): **d3 -1** to
hit, non-lethal (knocks people out without killing them).

## The rush refund

Swinging at an enemy at range rushes it: you close on that enemy only, at **-2** to hit (`melee_mod`). Long weapons
with a reach of 6 or more — the crowbar, stun baton, and combat machete — get **+1** of that penalty back, so a long
weapon is half as hurt by closing in rather than immune.

## Plated enemies

Each area has one regular that rounds glance off and a blade does not:

| Enemy | Area | Health | Defense | Plating | Its blows | Drops |
|---|---|---:|---:|---:|---|---|
| Snapping turtle | Sump | 8 | 8 | 8 | +0, d2 | 40%: raw meat |
| Riot frame | Annex | 10 | 9 | 8 | +0, d2 | 50%: scrap |
| Slag scraper | Foundry | 10 | 9 | 9 | +2, d2 | 50%: scrap, an ingot |

None has armor or bleeds you (only a natural 20 does), none carries credits, and none is a person: no bribe, surrender
or knockout. A shot loses the plating as well as any armor, at least 1 getting through, so an SMG hit (2d6 +3) does
about 2.6 to the turtle and the frame and 2.0 to the scraper, and a handmade pistol 1; an armor-piercing round ignores
plating. A combat knife (d5) loses nothing. The turtle is a fight in 5 on a night's first floor and about 1 in 9 once
the deeper fights open up; the frame 1 in 11 and the scraper 1 in 15 at depth. The status line marks them
"shot-proof", and a landed shot says it glanced. See [Balance](balance.md#plated-enemies) for what they cost a gun.

## Tight rooms

Some rooms are cramped: a pipe narrowing to a crawl, service ducts, the gaps between moulds, a stockroom aisle stacked to
the ceiling. Whether the room ahead is tight is settled before you get there, and you usually hear it first (see
[Core rules](rules.md#the-room-ahead)). In a tight room's fights:

- **Everyone is close,** from the start and whoever joins later. Nobody is rushed, so the rush penalty and refund never
  come into it.
- **No backing off and no cover:** *Break back to range* and *Duck into cover* are not offered. Aim builds to +3 at most,
  not +5. *Guard* is offered, and a long weapon guards at 9 here rather than 6 (see [Guard](#guard)).
- **Long guns are awkward:** a gun with a reach of 6 or more (the SMG, the shotgun) rolls **two dice and keeps the
  worse** (at an even shot, 25% instead of 50%; the HUD says so, and the kept die also decides jams and crits); a
  pistol is unaffected (see [Margins](rules.md#margins)). An unsuppressed shot is **2** alarm, not 1: it rings down the pipe.
- **Long blades are awkward:** a melee weapon with a reach of 6 or more (the crowbar, stun baton, and combat machete)
  is **-1** to hit. A knife is unaffected.
- **Running pays the load twice:** your load's step on fleeing counts double (a heavy kit +2 or +4, a light one -2).

So a tight room rewards the pistol and the knife, and the warning before it is the time to draw one, or to turn back.
Fists and a gun butt play as anywhere. See [Balance](balance.md#tight-rooms) for what it costs each kit.

## Guard

Cover stops shots, not blows: against a blow from an enemy close to you, cover gives nothing. The melee weapon's
answer is **Guard**, a tactics action offered while you hold a melee weapon and someone close is about to strike you
(their coming move is a blow: not a shot, and not a turn without an attack), tight rooms included.
It takes the turn, steps you out of cover, and rolls a d20 against a DC set by the weapon's length (dice in the
button's hover; no Nerve edge and no clean or bad margins, as with cover):

| Length | Guard DC | The game's weapons |
|---|---:|---|
| Reach 6 or more, outside a tight room | 6 | Crowbar, stun baton, combat machete |
| Reach 5, or a long weapon in a tight room | 9 | Combat knife, kitchen knife, lead pipe, meat cleaver |
| Shorter, or a d3 weapon | 13 | Glass shiv, box cutter, skinning knife, hatchet, tazer, stun gun |

When it holds, every blow from a close enemy during the coming enemy turn rolls against your defense **+4** (+5 with a
second melee weapon in hand). A blow the guard turned, one that would have landed without it, misses with its own line
and a block sound and leaves that enemy **opened up** through its next turn: your next swing at it is **+3** to hit,
shown on the swing's button. A shot is never a blow, so a guard does nothing against a gun, and fists or a gun butt
can't guard. With two melee weapons in hand, the guard uses the one with the easiest DC. An enemy it opened is +3 to
both swings of a two-weapon press, the blade's swing of *Strike and shoot* included.

Guard is an action rather than a passive chance to parry: every gun kit carries a knife, so a passive parry would change
every fight with nothing to decide. An enemy's heavy blow is telegraphed on its line, so the answer belongs on your turn,
as cover answers an aimed shot. See [Balance](balance.md#cover-and-guard) for what it changed.

## Two weapons

With a second weapon in hand, one press attacks with both, at the focused enemy while it is close:

- **Strike with both** (two melee weapons): the weapon with the higher die plus bonus swings, then the other. Both
  swings roll at full odds: a swing beside another is not aimed, so it costs nothing.
- **Strike and shoot** (a melee weapon and a loaded gun of reach under 6): the swing at full odds, then the shot at
  **-3**, the gun fired one-handed. The blade goes first: it reaches only someone close and the gun anyone, so if the
  blow drops the enemy, the shot still finds the next one.

Both buttons show each weapon's odds, are offered only while the focused enemy is close (at range, *Strike* rushes as
before; there is no two-handed rush), leave you exposed once per press, and play each weapon's own hit and miss.
When the first roll drops its enemy, the second goes at the next enemy standing, the one the focus moves to: a blade
only if that one is close, a gun at any distance; with nobody in reach the second weapon finds no one. A guard's
opening (+3) counts for both swings; two melee weapons in hand also guard at +5 rather than +4 ([Guard](#guard)).
Any melee weapon pairs, long or short; only a long gun (reach 6 or more) never does. See
[Core rules](rules.md#fighting) for *Fire both* and [Balance](balance.md#dual-attack) for what each pair is worth.

## Stun weapons

The tazer, stun baton, and stun gun carry the framework's `stun` tag and Night Expeditions' `non_lethal` tag. Their
hits have a 50% chance to stun, and a person they bring to 0 health is knocked out cold rather than killed (see
[Non-lethal takedowns](non-lethal.md)).

## Sounds

A blow that lands sounds like the weapon. A cutting weapon (knives, machete, cleaver, hatchet, box cutter, glass shiv)
slashes, with one of two slashes picked each hit, as an enemy's cut does. Every other hit — fists and a gun butt
included — is a punch. A miss is a whoosh, and the swing itself makes no sound so the game's own weapon sounds don't
play.

## The game's weapons

How the game's melee weapons play in Night Expeditions. Numbers are the framework's damage die and hit bonus (added to
the d20 attack roll).

| Weapon | Numbers | Guard DC | In Night Expeditions |
|---|---|---:|---|
| Bare fists / gun butt | d3 -1 | – | Non-lethal |
| Glass shiv | d3 -1 | 13 | Slashes |
| Box cutter | d4 -2 | 13 | Slashes |
| Skinning knife | d4 +1 | 13 | Slashes |
| Kitchen knife | d5 +0 | 9 | Slashes |
| Combat knife | d5 +1 | 9 | Slashes |
| Lead pipe | d6 -1 | 9 | |
| Crowbar | d6 +0 | 6 | Rush refund; -1 in tight rooms |
| Hatchet | d8 +0 | 13 | Slashes |
| Tazer | d4 +1 | 13 | Stuns, non-lethal |
| Stun baton | d6 +1 | 6 | Stuns, non-lethal, rush refund; -1 in tight rooms |
| Meat cleaver | d6 +0 | 9 | Slashes |
| Combat machete | d9 +1 | 6 | Slashes, rush refund; -1 in tight rooms |
| Stun gun | d3 +1 | 13 | Stuns, non-lethal |

## For modders

- **Melee numbers:** Night Expeditions reads `val.expedition_framework.melee_sides` (damage die) and
  `val.expedition_framework.melee_bonus` (d20 hit bonus). Any pack can curate a weapon's numbers via `item_stats` — see
  [Extending and patching Night Expeditions](extending.md#items-no-patch-needed) and Expedition Framework's Items
  documentation (Melee numbers).
- **Rush refund and tight rooms:** Defined as `values.melee_reach` in `ExpeditionFramework/rules.json` (`+1` when
  rushing in with `item.reach >= 6`, `-1` with the same reach in a tight room, `room.tight`). The long-gun term is in
  `values.shot_mod` (`-2` with `item.reach >= 6` in a tight room).
- **Guard:** `values.guard_dc` (the DC by `item.reach`, `room.tight` and the melee die), `values.guard_def` (4, +1 with
  two melee weapons in hand) and `values.melee_mod`'s `+3` against `target.opened`, in `ExpeditionFramework/rules.json`.
  The blow side (`melee_blow`, `coming_blow`, `cover_blow`, `guard_vs`, `blocked`) is in
  [Extending and patching Night Expeditions](extending.md#adding-an-enemy-or-a-fight).
- **Tags:** Another mod's melee weapon tagged `non_lethal` knocks people out, `stun` adds the 50% stun chance (and
  also counts as soft), and the framework's `cut` tag plays the slash hit sounds. See
  [Extending and patching Night Expeditions](extending.md#items-no-patch-needed) for `item_stats` examples.
