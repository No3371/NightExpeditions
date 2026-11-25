# Melee weapons

A melee weapon's damage die and hit bonus are Expedition Framework's melee model: they come from what the game reports
about the weapon itself, not from a list of item ids, so a melee weapon from any other mod gets numbers too, and any
pack can curate one weapon's numbers in `item_stats`. For the formulas, the curated weapons and how to change a
weapon's numbers, see Expedition Framework's Items documentation (Melee numbers).

Night Expeditions' melee action reads those numbers as `val.expedition_framework.melee_sides`, the die a hit rolls, and
`val.expedition_framework.melee_bonus`, added to the d20 that decides whether the swing lands. When two melee weapons
are in hand, the one with the higher die plus bonus swings.

## The rush refund

Night Expeditions adds one rule of its own, the value `melee_reach` in `rules.json`:

| Value | Formula | Meaning |
|---|---|---|
| `melee_reach` | +1 when rushing in with a reach of 6 or more | Rushing in costs 2 to hit; a long weapon gets 1 of it back |

Rushing in costs 2 to hit (`melee_mod`). The crowbar, stun baton and combat machete have reach 6 or more, so they get 1
of it back: a long weapon is half as hurt by closing in, not immune.

## Stun weapons

The tazer, stun baton and stun gun carry the framework's `stun` tag, and Night Expeditions gives them its own
`non_lethal` tag too. Their hits can stun, and a person they bring down is out cold, not dead. Any pack's melee weapon
tagged `non_lethal` knocks people out the same way (see [Non-lethal takedowns](non-lethal.md)).

## Sounds

A blow that lands sounds like the weapon. A cutting one (the framework's `cut` tag: knives, machete, cleaver, hatchet,
box cutter, glass shiv) slashes, with one of two slashes picked each hit, as an enemy's cut does. Every other hit, fists
and a gun butt included, is a punch. A miss is a whoosh, and the swing itself makes no sound, so the game's own weapon
sounds don't play. Another mod's weapon with the `cut` tag slashes too.

## The game's weapons

How the game's melee weapons play in Night Expeditions. Numbers are the framework's die and hit bonus.

| Weapon | Numbers | In Night Expeditions |
|---|---|---|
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
