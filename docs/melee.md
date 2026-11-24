# Melee weapons

A melee weapon's damage die and hit bonus come from what the game reports about the weapon itself (the framework's
weapon facts: `cells`, `reach`, `price`, `purposes`), not from a list of item ids, so a melee weapon from any other mod
gets numbers too. The model is four `values` in `rules.json`:

| Value | Formula | Meaning |
|---|---|---|
| `melee_sides` | `(cells + 2 * reach + 2) / 3`, kept between 3 and 12 | The damage die. Bigger is better; reach, the long side, counts twice |
| `melee_bonus` | `1 - purposes - makeshift + melee_price`, kept between -2 and 2 | To hit. A weapon that is only a weapon hits best |
| `melee_price` | -1 under 32 credits, +1 from 256, else 0 | A small step per factor of eight in price, since price is not all performance |
| `melee_reach` | +1 when rushing in with a reach of 6 or more | Rushing in costs 2 to hit; a long weapon gets 1 of it back |

`purposes` counts the game's other main uses: a crowbar is also a tool, a kitchen knife also a household good, a box
cutter both. `makeshift` is a tag Night Expeditions gives the glass shiv and the lead pipe, the game's makeshift junk weapons; the game
reports that grade under no tag or fact. Contraband (stun baton) and the stun gun's midline grade cost nothing. Stun
weapons carry the framework's `stun` tag and Night Expeditions' `non_lethal` tag.

A blow that lands sounds like the weapon. A cutting one (the framework's `cut` tag: knives, machete, cleaver, hatchet,
box cutter, glass shiv) slashes, with one of two slashes picked each hit, as an enemy's cut does. Every other hit, fists
and a gun butt included, is a punch. A miss is a whoosh, and the swing itself makes no sound, so the game's own weapon
sounds don't play. Another mod's weapon with the `cut` tag slashes too.

Curated numbers go in any pack's `item_stats`:

- `ne_sides` above 0 replaces the model: the weapon swings `ne_sides` with `ne_bonus` (0 when not given) as they are.
- `ne_sides_adj` and `ne_bonus_adj` add to whichever numbers the weapon has.

The model never reads `sides` or `bonus`: the framework's `main.json` gives every melee weapon `sides`, so having one
says nothing about whether anyone chose it. A bonus can't switch itself on either, because a prop nobody set reads 0,
which is also a real bonus; so `ne_sides` switches both. When two melee weapons are in hand, the one with the higher die
plus bonus swings, as before.

| Weapon | Cells, reach | Price | Other uses | This mod | Framework's table |
|---|---|---|---|---|---|
| Glass shiv | 3, 3 | 8 | makeshift | d3 -1 | d3 +0 |
| Box cutter | 4, 4 | 28 | tool, household | d4 -2 | d3 +0 |
| Skinning knife | 4, 4 | 100 | | d4 +1 | d4 +1 |
| Kitchen knife | 5, 5 | 45 | household | d5 +0 | d4 +0 |
| Combat knife | 5, 5 | 75 | | d5 +1 | d6 +1 |
| Lead pipe | 6, 5 | 15 | makeshift | d6 -1 | d6 -1 |
| Crowbar | 6, 6 | 75 | tool | d6 +0, reach | d6 +0 |
| Hatchet | 6, 4 | 55 | tool | d8 +0 (`ne_sides_adj` 3) | d8 +0 |
| Tazer | 6, 3 | 100 | | d4 +1, stun | d3 +0, stun |
| Stun baton | 6, 6 | 165 | | d6 +1, stun, reach | d4 +1, stun |
| Meat cleaver | 8, 5 | 65 | household | d6 +0 | d6 +0 |
| Combat machete | 9, 9 | 185 | | d9 +1, reach | d8 +1 |
| Stun gun | 10, 4 | 250 | | d3 +1, stun (`ne_sides` 3, `ne_bonus` 1) | d3 +1, stun |

The hatchet's head is weight its outline doesn't show, so it gets 3 more sides back to its d8. The stun gun's bulk is
its battery and grip, not a striking edge, so it keeps its d3. The cells and reach above were measured in the game with
the debug panel's "Expeditions: log melee weapon facts".
