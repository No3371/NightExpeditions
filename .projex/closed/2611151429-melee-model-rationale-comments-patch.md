# Patch: melee-model-rationale-comments

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch subagent)
> **Parent:** 2611151422-melee-model-execution-audit.md
> **Directive:** Fix audit finding 1 (Minor, rule 6): add rationale for the `max(1, ...)` floor in `melee_sides` and the `reach >= 6` threshold in `melee_reach`.
> **Source Plan:** Direct (finding 1 of the audit; the melee-model plan is already complete)
> **Result:** Success

---

## Summary

`ExpeditionFramework/rules.json` had no comment for two choices in the melee model. Two short comment blocks now say why. No expression changed.

---

## Changes

**File:** `ExpeditionFramework/rules.json`
**Change Type:** Modified (4 comment lines added)
**What Changed:**
- Above `melee_sides`: the model already stays in 3..12, so the outer `max(1, ...)` only guards a curated `ne_sides` pushed down by a negative `ne_sides_adj`, so the die never reaches 0.
- Above `melee_reach`: 6 is the long-weapon line (crowbar, stun baton, combat machete); rushing costs 2 to hit and such a weapon refunds 1 of it.

**Why:** Rule 6 (non-obvious choice needs a rationale). Wording checked against README `## Melee weapons` (lines 84-87, 112-117), which states the 3..12 clamp, the 6-or-more reach rule and the 2-minus-1 rush cost.

---

## Verification

**Method:** `lint --strict` and a 2000-run `run --digest --tally` through EfSim (`--no-build`), output hashed against the execution run.

**Result:**
```
lint night_expeditions_reborn: 0 error(s), 0 warning(s)   (exit 0)
sha256 run-2000.txt (after patch)  8c9959f80e012da1...
sha256 run-2000.txt (execution)    8c9959f80e012da1...
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611151422-melee-model-execution-audit.md | Parent audit | Committed alongside; findings 2 and 3 remain open, out of scope |

---

## Notes

- The README reach-threshold line names no reason for 1 (not 2) refunded beyond "a long weapon gets 1 of it back"; the audit judged that adequate, so the README is untouched.
