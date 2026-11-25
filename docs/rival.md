# The rival

[All docs](README.md)

> [!NOTE]
> **Spoilers:** This page reveals the identity, stats, encounter rules, and save memory keys for the recurring rival.

## How he appears

The first rogue enforcer who walks away from you becomes **Kade**, and from then on he remembers you. Walking away
means any of the following:

- He runs (on his own, or after seeing someone beside him drop).
- You let him go after he surrenders.
- You knock him out non-lethally and either take his gear or leave him be (see [Non-lethal takedowns](non-lethal.md)).
- He is still standing when you are knocked out or escape the fight.

An enforcer you kill before then is simply dead, and the next enforcer gets the chance. Until Kade exists, nights play
exactly as they would without him.

On later nights in Annex Nine and the Foundry, each room fight from the third room onward has a **25% chance** to be
Kade in place of whoever was rolled — at most once per night (roughly one night in four in those areas). His opening
line reflects how your last meeting ended, and on his first return he gives his name.

## Stats and combat

Kade fights like a rogue enforcer, but hits harder, takes more punishment, and never lets his guard down:

| Stat / behavior | Rogue enforcer | Kade |
|---|---|---|
| Health | 16 | 22 |
| Defense | 11 | 12 |
| Armor | 1 | 1 |
| Attack | +4 to hit, 1d6 | +5 to hit, 1d8 |
| Opening intent | Surprised (ambushable) | None (never caught off guard; ambush gets no free turn) |
| When hurt (<= 40% HP) | May surrender, flee, or call for help | Never surrenders; flees or calls for help instead |
| When defeated | Dies (or knocked out if soft) | Always survives and returns another night |

If the blow that puts Kade down is non-lethal, his next return line notes that you didn't kill him. He adds nothing to
the [Ledger of the Night](ledger.md) beyond what any fight does: once he is Kade he can never be spared, and running
from him makes the same noise as running from anyone.

## Save memory

A new game starts with no Kade. Your save tracks him under Night Expeditions' memory:

| Key | Meaning |
|---|---|
| `memory.rival_met` | Total nights you have met him (includes meetings bypassed via bribe, sneak, smokes, or bait, so it can exceed the sum of recorded endings) |
| `memory.rival_fled` | Times he fled |
| `memory.rival_spared` | Times you let him go (at most 1, from the first meeting) |
| `memory.rival_beaten` | Times you put him down |
| `memory.rival_won` | Times he beat you or you fled while he was standing |
| `memory.rival_last` | Latest ending code: `1` he fled, `2` you spared/subdued him, `3` you put him down, `4` he beat you (or you fled) |
| `memory.rival_soft` | `1` if the latest time you put him down was a non-lethal hit, otherwise `0` |
