# Memo: turn NE's hidden percent rolls into visible checks

> **Status:** Draft
> **Author:** Claude Fable 5.2 (plan-projex subagent)
> **Parent:** 2611291759-margin-tiers-plan.md
> **Source Type:** Deferred
> **Origin:** Out of Scope of 2611291759-margin-tiers-plan.md; the user asked for a memo (orchestrator relay, 2026-11-29)
> **Related Projex:** 2611291759-margin-tiers-plan.md (closed: 2611291759-margin-tiers-walkthrough.md) | 2611291818-steady-nerve-plan.md (closed: 2611291818-steady-nerve-walkthrough.md) | 2611291759-check-tiers-advantage-plan.md (ExpeditionFramework)

---

## Source

Deferred objective: convert NE's hidden `dice(1, 100)` rolls (about 35: loot, tips, offers) into visible checks, starting with `head_home`'s failure roll `run.seen_first = dice(1, 100) <= 40` ("you spot them first": a standoff instead of being caught).

User, on the whole topic: "The dice roll feels like a description, not a mechanic."

Second deferred item, from the same decision round: the area's hidden luck rule (`night_base` `"luck": { "value": "game.luck", "low": 5, "high": 16 }`) stays as a rule, and is no longer hidden: the user asked for luck to be shown "it happened" style, so the EF tiers plan adds `luck.show` (a log line per reroll with both dice: "Luck: the die showed 3, rolled again: 14") and the Nerve plan's Step 0b turns it on. Folding luck into Nerve stays optional, not a planned follow-up.

---

## Context

- Survey at planning time (NE `master` e94c02a): 41 d20 `check` nodes, 6 `roll` effects, about 35 hidden `dice(1, 100)` percent rolls, about 35 other `dice()` calls (damage, amounts).
- Why deferred: each conversion removes or moves a die draw, so every digest changes and each is its own balance change against the Foundry-over-Annex gate (+3.0 pp bar, +3.56 measured before the distance and tight-rooms plans).
- The idea sketched for `head_home`: use the margin of the failed roll instead of a second hidden roll (short by 1 → you spot them first; worse → caught). With home DC 4 that is 1 failing natural in 3 (33%) against today's 40%, and the share falls as alarm raises the DC. Not measured.
- EF tiers (`strong` / `bad`, `run.margin`) are the tool once 2611291759-check-tiers-advantage-plan.md lands.
- The luck rule was the one invisible reroll on d20 checks; once `luck.show` lands it is visible after the fact, still not in the number on the button; the sim pins `game.luck` to 50, the game has 0 to 15. Nothing was researched about folding it into Nerve.

---

## Related Projex

- 2611291759-margin-tiers-plan.md (lists this as Out of Scope)
- 2611291818-steady-nerve-plan.md (Nerve; the luck follow-up)
