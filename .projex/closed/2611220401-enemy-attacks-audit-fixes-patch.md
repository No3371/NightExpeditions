# Patch: Enemy Attacks Audit Fixes

> **Status:** Complete
> **Author:** Claude Opus 5.5 (patch-projex subagent of orchestrator)
> **Parent:** 2611220338-enemy-attacks-and-fight-sounds-audit.md
> **Related Projex:** 2611220215-enemy-attacks-and-fight-sounds-plan.md | 2611220215-enemy-attacks-and-fight-sounds-log.md
> **Directive:** Patch audit findings S1, S2, M1 and M2 of 2611220338-enemy-attacks-and-fight-sounds-audit.md (M3 stays a follow-up). Orchestrator: S2 is fixed, not accepted; M1's file deleted only if still the empty file from execution.
> **Source Plan:** Direct (audit findings on branch `projex/2611220215-enemy-attacks-and-fight-sounds`)
> **Result:** Success

---

## Summary

Fixed the double thud for enemies without `attacks` (S2) by having the enemy blow tell the `damaged` hook that its sound already played, instead of the hook guessing from `attack.has_hit`. Corrected the Fighting bullet in `docs/rules.md` (S1) and the matching sentence in `docs/extending.md`, documented the `runs[28]` reseed in `docs/testing.md` (M2), and deleted the stray empty file `C` from the main checkout root (M1). Code commit `b13eb84` on the execution branch.

---

## Changes

### S2: one thud per enemy blow

**File:** `ExpeditionFramework/rules.json` (effect `hurt`) — Modified
- New param `sounded` (default 0), passed into the damage's `hit` map as `hit.sounded`; a comment above `hurt` says who sets it and why.

**File:** `ExpeditionFramework/combat.json` (`enemy_attack`, success branch) — Modified
- `{ "hurt": "run.harm" }` → `{ "hurt": { "n": "run.harm", "sounded": 1 } }`.

**File:** `ExpeditionFramework/kit.json` (night kit `on.damaged`) — Modified
- Guard `!attack.has_hit` → `!hit.sounded`; comment rewritten to say the blow marks itself and why testing `!attack.has_hit` is rejected (an enemy without attacks plays the fallback thud in `enemy_hit_sound` and would sound twice).

**Why:** `attack.has_hit` says whether the attack has a hit text key, not whether a sound played. Every blow from `enemy_attack` already plays exactly one sound in `enemy_hit_sound` (own, tag, or fallback thud), so the hook should stay quiet for exactly those hurts. EF's `hit` map is the documented way to pass facts to the hooks a damage sets off (EF docs/run-flow.md § Damage and defeat: "Use it instead of a run variable set around the damage"); nested damage in a hook gets its own map, so `sounded` reads 0 there. The knockout-blow case the audit flagged stays audible: `enemy_hit_sound` runs before `hurt`, and the hook was already quiet at 0 hp. Other hurts (bleeding, traps, events' `hurt` calls, the hazard effect) keep `sounded` 0 and still thud. No dice added, so the RNG stream and sim results are unchanged.

### S1: line wording

**File:** `docs/rules.md` (§ Fighting, last bullet) — Modified
- "and the line and sound say which" → "and the sound says which. So does the line, except for a heavy blow or aimed shot that lands."

**File:** `docs/extending.md` (enemy attacks paragraph) — Modified
- "The line shown is the attack's `hit` or `miss` key" now adds that a heavy blow or aimed shot that lands, and a miss into cover, get NER's own line. Same imprecision as S1 (`enemy_attack` checks `arg.kind` and `player.in_cover` before `attack.has_hit`), fixed so no stale wording is left.

### M2: reseed documented

**File:** `docs/testing.md` (paragraph on the 2001-2016 rows) — Modified
- Names the Annex baton row starting with Kade spared as seeding 10006 instead of 2006, why (rival_soft is a per-seed coin flip, about one seed in four fails; the attack-pick roll moved 2006 onto a failing draw). This also closes the audit's Rule 6 gap for `sim.json` `runs[28]` `seed`.

### M1: stray file

**File:** `C` in the main checkout root (`NightExpeditions/C`, untracked) — Deleted
- Checked first: 0 bytes, dated 2026-11-22 02:44 (during execution), as the audit described. Plain `rm`; nothing staged in the main checkout.

---

## Verification

**Method:** The plan's deterministic suite (V1-V4, V5 adjusted, V10), EfSim from `../ExpeditionFramework` (feec827). Lint baseline = `git archive` of branch HEAD before the patch (5205a77).

**Result:**
```
V1 lint --strict  before: lint night_expeditions: 0 error(s), 31 warning(s)
                  after:  lint night_expeditions: 0 error(s), 31 warning(s); warning diff empty
V2 run --runs 2000: ef-sim night_expeditions: all checks passed (exit 0)
V3 run --runs 4000 --digest --tally + tools/matched.py: exit 0
V4 check_attacks.py: enemies 23 attacks 46 problems 0 (exit 0)
V5 kit.json: !hit.sounded 1; !attack.has_hit 1 (now only in the comment naming the rejected guard); debris_impact2 0
   combat.json: "sounded": 1 -> 1
V10 dotnet build -c Release, InstallDir = scratch: 0 errors, 0 warnings; ne-install/ExpeditionFramework/enemies.json exists
M1: main checkout git status no longer lists C
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611220338-enemy-attacks-and-fight-sounds-audit.md | Parent (findings patched) | Conditions S1, S2, M1 checked with a link to this patch; M2 noted; committed with this patch (orchestrator-approved) |
| 2611220215-enemy-attacks-and-fight-sounds-plan.md | Audited plan | None; its V5 grep `!attack.has_hit` still counts 1 but now matches a comment, the guard is `!hit.sounded` (recorded here) |

---

## Notes

- Follow-ups left open: M3 (make `runs[28]` and its Foundry twin `runs[49]` robust instead of seed-picked); J1 in-game listen by the human after merge.
- The audit's suggested alternative, guarding the fallback with `"when": "attack.has_hit"`, was not used: it would leave an enemy without attacks silent on the knockout blow.
- Environment: a context-mode hook replaces large reads/outputs, so edits on the large JSON files were done by a byte-level CRLF-preserving replace script in scratch; all six files remain CRLF throughout.
