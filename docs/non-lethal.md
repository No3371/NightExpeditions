# Non-lethal takedowns

A hit is soft when it comes from a gun or a round tagged `non_lethal`, a melee weapon tagged `non_lethal`
or `stun` (tazer, stun baton, stun gun), or bare fists and a gun butt. A soft round takes armor off first and then
halves what is left, and may stun. A person who is not a boss and not Kade, brought to 0 health by a soft hit, is out
cold, not dead: they give no kill and drop nothing yet. Animals and machines are never knocked out (only `stun` weapons
can stun them, and 0 health still kills them); a human boss put down softly gets its own line, while any boss still
counts as a kill and drops its loot.

After a won fight, you choose what to do with everyone you knocked out (after the surrender choice, when both
happened):

| Choice | Ledger | City | Kade | Comes back | Loot |
|---|---|---|---|---|---|
| Take their gear | Greed +1 | Lower level -0.25 | An enforcer walks away: he can become Kade | Yes, like someone who ran (not the peddler) | Yes |
| Leave them be | Mercy +1 | Lower level +0.25 | An enforcer walks away: he can become Kade | No | None |
| Finish it | Greed +1, alarm +2 | Lower level -0.25 | Counts as a kill | No | Yes |

Each choice counts once for the whole group. Leaving the fight any other way (losing, fleeing, running with smoke, being
knocked out) counts nothing: no mercy, no kill. In the Annex, a night with at least one person left alive that way and
nobody killed adds +0.25 to security once at the end of the night. Enforcers rarely carry 10mm non-lethal rounds.

## Making an item non-lethal from another pack

Combat never names an item. Add `{"item_stats": {"my_taser": {"tags": ["non_lethal"]}}}` in that pack's own data
(an item the game doesn't type as a melee weapon also needs `melee`; its die and bonus come from its facts, see
[Melee weapons](melee.md)), and its hits knock people out: no change to Night Expeditions or the framework. Night Expeditions does
the same for `tazer`, `stun_baton` and `stun_gun`; Gunsmith Expansion's `gsx_ll_pistol` and `gsx_riot_gun` already work
this way. A gun tagged `non_lethal` loads only rounds tagged `non_lethal`; add `soft_shells` as well for a gun that
should load any round of its caliber and fire it soft, as the riot gun does.
