# Patch: NER run.soft → hit.soft

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch)
> **Parent:** 2611141641-damage-hit-context-walkthrough.md
> **Related Projex:** 2611141406-damage-hit-context-plan.md (EF; § Notes follow-up) | 2611141641-damage-hit-context-walkthrough.md (EF; parent) | 2611140500-authoring-language-text-params-hit-context-proposal.md (EF; Track C) | 2611131903-non-lethal-takedowns-plan.md (origin of `run.soft`)
> **Directive:** "Do it" — run the NER `run.soft` → `hit.soft` follow-up after EF `main` @ `35ddf51` (damage hit context).
> **Source Plan:** Direct (follow-up noted in the EF hit-context plan § Notes)
> **Result:** Success

---

## Summary

NER's soft-hit flag moves from the leaky global `run.soft` (set before, reset after `damage`) to the scoped `hit.soft` carried on `land_hit`'s `damage`. Hooks fired inside that damage read it; anything else sees 0. `run.soft` no longer exists in the pack. Behavior unchanged: lint, plain run and determinism digest are byte-identical to baseline; a mutation on the kit's soft branch moves the digest.

---

## Changes

### NER pack

**Files:** `ExpeditionFramework/combat.json`, `ExpeditionFramework/enemies.json` (commit `2004460`)
**Change Type:** Modified
**What Changed:**
- `combat.json` `land_hit`: both `set run.soft` lines dropped; `damage` gains `"hit": { "soft": "arg.soft" }`; comment restated in present tense.
- `combat.json` kit `defeated` hook: soft branch and the `ne_down_soft_boss` case read `hit.soft`; comment updated.
- `enemies.json` Kade `defeated`: `memory.rival_soft` ← `hit.soft`; comment updated.
- `grep run.soft` over the pack (`ExpeditionFramework/`, README): 0. README never mentioned it.

**Why:** `run.soft` was a global toggled around one effect; any defeat path inside that window or a missed reset would see a stale flag. `hit.soft` is scoped to that one damage.

---

## Verification

**Method:** From EF `tools/EfSim` (`main` @ `35ddf51`), sequentially, against NER working tree; outputs in the session scratchpad `c2-proof/ner-hit/`. NER csproj never built.

**Result:**
```
NER lint --strict : 0 error(s), 0 warning(s); byte-identical to c-proof/base/NER-lint.txt
NER run (plain)   : byte-identical to c-proof/base/NER-run.txt
NER run --digest  : 39 digest lines identical to c-proof/digest2/NER-digest-base.txt; non-digest lines == plain run
Mutation          : `!hit.soft` in kit soft branch (scratch copy) -> digest differs on 39 rows
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611141641-damage-hit-context-walkthrough.md (EF) | Parent; named this follow-up | None (EF read-only here; closed) |
| 2611140500-authoring-language-text-params-hit-context-proposal.md (EF) | Track C proposal | Progress line + Related Projex updated in EF `main` |

---

## Notes

- Patch doc timestamp `2611142001` matches the code commit's `Projex:` trailer (`new-projex` stamped `2611142002`; renamed to keep the link).
- The first `land_hit` comment line is longer than its neighbours; wording kept as proved.
- Event-scoped vars (C3) remain parked.
