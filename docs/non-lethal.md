# Non-lethal takedowns

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page details non-lethal mechanics, post-fight choices, and how they feed the Ledger, faction reputation, and the rival.

A hit is soft when it comes from a gun or a round tagged `non_lethal`, a melee weapon tagged `non_lethal` or `stun`
(tazer, stun baton, stun gun), or bare fists and a gun butt (see [Melee weapons](melee.md)). A soft round takes armor
off first, halves what is left (minimum 1), and has a 50% chance to stun.

A human enemy who is not a boss and not Kade, brought to 0 health by a soft hit, is knocked out cold rather than killed:
they give no kill and drop nothing yet. Animals and machines are never knocked out: `stun` melee weapons and soft rounds
can still stun them (50% chance), but 0 health always kills them. A human boss put down softly gets its own line, while
any boss still counts as a kill and drops its loot.

## After a won fight

You choose what to do with everyone you knocked out (after the surrender choice, when both happened):

| Choice | [Ledger](ledger.md) | [City](reputation.md) | [Kade](rival.md) | Comes back | Loot |
|---|---|---|---|---|---|
| **Take their gear** | Greed +1 | Lower level -0.25 | An enforcer walks away: he can become Kade | Yes, like someone who ran (not the peddler) | Yes |
| **Leave them be** | Mercy +1 | Lower level +0.25 | An enforcer walks away: he can become Kade | No | None |
| **Finish it** | Greed +1, alarm +2 | Lower level -0.25 | Counts as a kill | No | Yes |

Each choice counts once for the whole group. Leaving the fight any other way (losing, fleeing, running with smoke, or
being knocked out) counts nothing: no mercy and no kill.

In the Annex, a night with at least one person knocked out and left alive — and no humans killed — adds **+0.25** to
Security standing once at the end of the night (see [The city hears](reputation.md)). Drones, machines, animals, and
[Kade](rival.md) (who always gets back up) do not count as human kills for this check. Enforcers rarely carry 10mm
non-lethal rounds.

A knocked-out enforcer, sergeant or Commissary guard opens no Precinct inquiry; finishing one does, as killing one
outright does. A human boss put down softly is out cold and opens none either, though it counts as a kill. Wrecking
the riot frame or the Lockdown Unit opens none, so a night with no one killed never starts one (see
[Lockdowns](lockdowns.md)).

## Making an item non-lethal from another pack

Combat reads tags rather than item IDs. Add `"non_lethal"` to your item's `item_stats` tags (along with `"melee"` if
the game does not already classify it as a melee weapon), or add `"soft_shells"` to a `non_lethal` gun that should load
any round of its caliber and fire it soft (as Gunsmith Expansion's `gsx_riot_gun` does). Night Expeditions uses this
same mechanism for `tazer`, `stun_baton`, and `stun_gun`, and Expedition Framework's `gunsmith.json` for Gunsmith
Expansion's less-lethal guns and impulse weapons. See
[Extending and patching Night Expeditions](extending.md#items-no-patch-needed) for full `item_stats` examples.
