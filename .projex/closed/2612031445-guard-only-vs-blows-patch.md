# Patch: offer Guard only against a coming blow

> **Status:** Complete
> **Author:** Claude Opus 5.5 (subagent, depth 1)
> **Parent:** Orchestrator
> **Directive:** Offer *Guard* only when a close enemy's next move is a blow Guard can turn; never for a coming shot (DEAD-EYE SHOT) or other non-blow intents. User report (in-game, 2026-12-03): "I saw Guard button when the enemy is going to do DEAD-EYE-SHOT."
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2612031439-enemy-fn-coming-attack-patch.md (ExpeditionFramework, the read this uses) | 2611291839-cover-and-guard-walkthrough.md (Guard's origin)

---

## Summary

Guard's gate was `any_enemy(target.close)`: offered against any close enemy, whatever it was about to do. Guard only adds to `enemy_attack`'s DC against a close blow (`guard_vs` ← `close_blow` ← `melee_blow`), so vs `take_aim` / `aimed_shot` (`#single_shot` / `projectile`), a ranged `attack`, or a turn with no attack it did nothing. New value `coming_blow` = `melee_blow` read before the enemies' turn, per enemy, through EF's new enemy-function attack read (`attack.*` inside `any_enemy` = that enemy's coming attack; `attack.any`). Gate → `any_enemy(target.close && val.coming_blow)`.

---

## Changes

### Pack

**File:** `ExpeditionFramework/rules.json` — Modified (values, after `close_blow`, :226-230)
- `coming_blow`: `attack.any && !(projectile|beam|spray|thrown) && (target.#melee_style || blunt|cut|pierce|natural)`. `target` not `self` (inside `any_enemy` self is the player). `attack.any` stops a melee-style enemy's stagger/brace/flee/surrender/reload/call-help turn counting as a blow via the tag fallback.

**File:** `ExpeditionFramework/combat.json` — Modified (action `guard`, :499-502)
- `when`: `any_enemy(target.close)` → `any_enemy(target.close && val.coming_blow)`; comment updated.

### Docs

- `docs/melee.md` § Guard: offered while someone close is about to strike (not a shot, not a turn without an attack); For modders lists `coming_blow`.
- `docs/rules.md` § Fighting, Guard bullet: "while someone close is about to strike you (not shoot)".
- `docs/extending.md` (enemy_attack contract paragraph): Guard offered only while a close enemy's coming attack is a blow (`coming_blow`); an enemy without `attacks` never offers it.
- `docs/balance.md` § Cover and guard: new **Guard only against a coming blow** paragraph (rows moved, tally, gate).

---

## Edge Cases (decided)

| Case | Offered? | Why |
|---|---|---|
| Close enemy, DEAD-EYE SHOT (`aimed_shot`) or `take_aim` | No | kept/picked attack is `#single_shot` `projectile` |
| Close enemy, plain `attack` (no telegraph), melee attack | Yes | picked attack is `blunt`/`cut`/`pierce`/`natural` |
| Close enemy, plain `attack` with a gun (scav, looter, boss rifle) | No | `projectile` |
| Close `heavy` from a melee enemy | Yes | `#heavy` melee attack |
| Close `heavy` from a gun (Lockdown slug) | No | `projectile` |
| Mixed: one close enemy about to strike, another about to shoot | Yes | `any_enemy`: any close coming blow |
| BH Butcher `bh_two_blows` | Yes | `attack: true` → cleaver (`cut` `heavy`) |
| Welder / Scrap boss lance (`burn` only, `melee_style`) | Yes | tag fallback, with `attack.any` = 1 |
| Staggered, surprised, braced, reloading, fleeing, surrendering, calling help, charging | No | intent makes no attack (`attack.any` 0); charging enemy is not close anyway |
| Enemy of another pack without `attacks` | No (was: whenever close) | its intents never carry an attack; EF lint already warns such an enemy |
| Guarding a shot scaled by weapon surface | Not done | user: not now |

---

## Verification

**Method:** ef-sim from ExpeditionFramework 23697bc + the EF patch (code = ae356da), built in session scratch. Base snapshot = `git archive` of NE b5ddf5f (snap0); after = snap0 + this patch's six files (snap1). `lint --strict` both; `run <snap> --runs 4000 --digest --tally --checks` both; `tools/matched.py` both; ButcherHunt ce50425 (`git archive`) `run . --with <snap> --digest` both. Nothing built into or copied to the game's Mods folder.

**Result:**
```
lint --strict           snap0 0 error(s), 0 warning(s)   snap1 0 error(s), 0 warning(s)
run 4000 --checks       snap0 all checks passed (108 WARN)   snap1 all checks passed (108 WARN, identical)
digests changed         13 of 189: runs[0,1,2,23,27,33,35,37,38,48,54,55,56], every random-player row; no named row moved
matched.py at 4000      before +3.81 pp PASS (Annex KO 43.67 | Foundry KO 47.49)
                        after  +4.26 pp PASS (Annex KO 43.39 | Foundry KO 47.65)
random rows, guards/night  Annex 0.53-0.56 -> 0.25-0.28; Sump 0.59-0.65 -> 0.45-0.49; Foundry 0.53-0.56 -> 0.42-0.45; blocks within +-0.02
ButcherHunt             all checks passed both; 29 of 29 digests unchanged
```

Random rows' KO moves (4000): Sump 61.8→60.8, 60.9→62.3, 59.5→60.9; Annex 77.9→75.2, 77.5→77.4, 77.6→77.6, 78.0→75.7, 77.3→76.7; Foundry 76.9→77.1, 76.1→78.1, 76.9→78.1, 76.1→76.8, 77.6→76.7.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2612031439-enemy-fn-coming-attack-patch.md (EF) | Supplies `attack.*` inside `any_enemy` and `attack.any` | None (its own record) |
| 2611291839-cover-and-guard-walkthrough.md | Introduced Guard with gate `any_enemy(target.close)` | None: closed record; current rule now in melee.md / balance.md |

---

## Notes

- Commit: b8e04c5 `fix(combat): offer Guard only against a coming blow`.
- **Needs the EF build with ae356da.** On an older EF, NE's `coming_blow` names an unknown path (`attack.any`) and the pack reports a load problem. Install EF and NE together.
- Not checked in game (the game was running; nothing installed): the button should disappear on a DEAD-EYE SHOT turn and on a staggered turn, and show on a close melee enemy's plain attack.
- Scratch outputs (not in any repo): `orch/guard-gate/` m0.txt, m1.txt, mt0.txt, mt1.txt, bh0.txt, bh1.txt, delta.txt, tally.txt, lint0.txt, lint1.txt.
