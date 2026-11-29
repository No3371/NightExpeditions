# Patch: enemy_attack as the add-on contract for a two-blow intent

> **Status:** Complete
> **Author:** Claude Opus 5.5 (projex subagent)
> **Parent:** 2611291504-butcher-hunt-addon-walkthrough.md
> **Related Projex:** 2611291816-butcher-retune-patch.md (ButcherHunt, consumer: the Butcher's two blows) | 2611291643-ne-knockout-extension-points-patch.md (prior add-on extension points) | 2611291649-per-enemy-distance-plan.md (in flight; touches the same doc, other sections)
> **Directive:** Butcher retune round 2, part A: "sometimes double melee". Find whether EF/NE support a two-attack turn; if not, add the smallest documented extension point in NE, landed first.
> **Source Plan:** Direct
> **Result:** Success

---

## Summary

Two-attack turn needs no new code. EF: a pack defines its own intents and behaviors, an intent's `do` runs any effect, an effect list stops once the run is over (`Builtins.Sequence` checks `Run.Over`), and a behavior entry may nest another pack's behavior. NE: `enemy_attack` (`ExpeditionFramework/combat.json`) is the whole attack roll (to-hit, damage, hit/miss line and sound, bleeding, knock-out) and already resolves by full name from another pack. Gap: contract only. `docs/extending.md` listed the shared effects add-ons may call and `enemy_attack` was not among them, so an add-on calling it relied on an NE internal. Smallest extension point = document it: what one call does, `kind` values, closing-in behavior, knock-out stop, and nesting `melee_boss` beside an own intent. Docs only; no source, no digest change.

Rejected: an NE `two_blows` intent or a `count` param on `enemy_attack`. NE never uses either, and both change `combat.json`, which the in-flight per-enemy-distance plan rewrites at `enemy_attack` (`:108-109`).

---

## Changes

### Add-on contract

**File:** `docs/extending.md`
**Change Type:** Modified
**What Changed:**
- § Adding an enemy or a fight (after the attacks paragraph, `:185-213`): new paragraph + JSON example. An own intent calls `{ "night_expeditions:enemy_attack": {} }` once per blow; one call = d20 + `attack` vs player defense (cover included), `dice_count`d`dice_sides` (×2 on natural 20), attack's `hit`/`miss` line and sound, bleed chance when `bleeds`, knock-out. `kind` 0 plain | 1 heavy (+2 hit, ×2 damage, bleeds more often) | 2 aimed (+5 hit, +2 damage). A far `melee_style` enemy spends the call closing in. Nothing after a knock-out runs, so a second blow needs no guard. Example nests `night_expeditions:melee_boss` (weight 800) beside the own intent (200, `when: run.close`); `interruptible` lets NE's hits of 3+ stagger it; `night_expeditions:staggered` breaks any move.
- § An area of your own → **Shared effects** bullet (`:404-409`): `night_expeditions:enemy_attack` added, "from an intent of your own", linked to the paragraph above.

**Why:** ButcherHunt's Butcher needs two cleaver blows in one turn that stay NE's roll (so NE retunes reach him). Documenting makes the call a promise NE keeps rather than an internal an add-on leans on.

---

## Verification

**Method:** NE checks on the same base before and after (base `81e9a07`, content unchanged since `d8d5a96`; EF `main` `e95b366`, ef-sim built from it, code `77d84fd`). Consumer checked separately: ButcherHunt lint `--strict --with` NE 0/0 and its 14 rows pass with the intent calling `night_expeditions:enemy_attack` twice (2611291816-butcher-retune-patch.md).

**Result:**
```
ef-sim run ../NightExpeditions --runs 4000 --digest --tally: run exit 0, output byte-identical to the baseline (308 lines, all digest and tally lines)
ef-sim lint ../NightExpeditions: lint night_expeditions: 0 error(s), 31 warning(s), byte-identical to the baseline
matched.py: gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS
rumour_keys.py: exit 0
zoh_members.py ../ZohFramework: 15 lookups ..., problems: 0, exit 0
dotnet build NightExpeditions.csproj -c Release (scratch InstallDir): 0 warnings, 0 errors (scratch install removed)
```

**Status:** PASS

Commit: `305585f` `docs(addon): enemy_attack as the contract for an add-on's own intents`.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|---|---|---|
| 2611291816-butcher-retune-patch.md | Consumer (ButcherHunt) | Cross-referenced; it records this commit as the contract its two blows use |
| 2611291649-per-enemy-distance-plan.md | In-flight NE work on `run.close`, `enemy_attack`, `extending.md` | None (not touched). Its C6 doc pass may want the example's `when: "run.close"` moved to its per-enemy read; EF's `run.close` alias keeps the example working for a lone enemy meanwhile |

---

## Notes

- The example's `"when": "run.close"` mirrors `melee_boss` today. Per-enemy distance retires `run.close` in NE and EF keeps it as an alias (any enemy close); whoever lands distance should update this example with `melee_boss`.
- The paragraph's closing-in sentence is worded distance-free ("not on the player yet"), so it stays true after distance lands.
