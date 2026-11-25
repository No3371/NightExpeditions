# Melee weapons

[All docs](README.md)

A melee weapon's damage die and hit bonus come from Expedition Framework's melee model: they are derived from what the
game reports about the weapon itself rather than a fixed list of item IDs, so melee weapons from other mods get numbers
too. When two melee weapons are in hand, the one with the higher die plus bonus swings.

With no melee weapon in hand, you fall back to **bare fists** (or a **gun butt** if holding a firearm): **d3 -1** to
hit, non-lethal (knocks people out without killing them).

## The rush refund

Rushing into close range costs **-2** to hit (`melee_mod`). Long weapons with a reach of 6 or more — the crowbar, stun
baton, and combat machete — get **+1** of that penalty back, so a long weapon is half as hurt by closing in rather than
immune.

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

| Weapon | Numbers | In Night Expeditions |
|---|---|---|
| Bare fists / gun butt | d3 -1 | Non-lethal |
| Glass shiv | d3 -1 | Slashes |
| Box cutter | d4 -2 | Slashes |
| Skinning knife | d4 +1 | Slashes |
| Kitchen knife | d5 +0 | Slashes |
| Combat knife | d5 +1 | Slashes |
| Lead pipe | d6 -1 | |
| Crowbar | d6 +0 | Rush refund |
| Hatchet | d8 +0 | Slashes |
| Tazer | d4 +1 | Stuns, non-lethal |
| Stun baton | d6 +1 | Stuns, non-lethal, rush refund |
| Meat cleaver | d6 +0 | Slashes |
| Combat machete | d9 +1 | Slashes, rush refund |
| Stun gun | d3 +1 | Stuns, non-lethal |

## For modders

- **Melee numbers:** Night Expeditions reads `val.expedition_framework.melee_sides` (damage die) and
  `val.expedition_framework.melee_bonus` (d20 hit bonus). Any pack can curate a weapon's numbers via `item_stats` — see
  [Extending and patching Night Expeditions](extending.md#items-no-patch-needed) and Expedition Framework's Items
  documentation (Melee numbers).
- **Rush refund:** Defined as `values.melee_reach` in `ExpeditionFramework/rules.json` (`+1` when rushing in with
  `item.reach >= 6`).
- **Tags:** Another mod's melee weapon tagged `non_lethal` knocks people out, `stun` adds the 50% stun chance (and
  also counts as soft), and the framework's `cut` tag plays the slash hit sounds. See
  [Extending and patching Night Expeditions](extending.md#items-no-patch-needed) for `item_stats` examples.
