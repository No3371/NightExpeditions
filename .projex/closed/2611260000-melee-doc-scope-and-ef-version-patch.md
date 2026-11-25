# Patch: Melee doc scope and EF version

> **Status:** Complete
> **Author:** Claude Opus 5.5 (Patch)
> **Parent:** Orchestrator
> **Directive:** Accepted review fixes after NE moved to EF's melee model: non-circular `melee_reach` comment, melee doc keeps only NE's additions, README states the EF version needed, check what a missing cross-pack value does.
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2611251512-ne-uses-ef-melee-model-plan.md | 2611251512-ne-uses-ef-melee-model-walkthrough.md | 2611251632-ne-uses-ef-melee-model-audit.md | EF repo: 2611260001-value-name-checks-and-five-seven-patch.md

---

## Summary

Comments and docs only; no rule or number changed. Code commit `1ac366d136bdc139d7ed1f7b9023861703125f60`.

---

## Changes

### rush refund comment

**File:** `ExpeditionFramework/rules.json`
**Change Type:** Modified
**What Changed:**
- Comment above `melee_reach` (was 3 lines, named the old "NER" and justified the rule by itself) → 2 lines: rushing costs 2 to hit (`melee_mod`), reach >= 6 (crowbar, stun baton, machete) gets 1 back, so a long weapon is half as hurt, not immune.
- JSON value byte-identical; CRLF kept.

### melee doc

**File:** `docs/melee.md`
**Change Type:** Modified
**What Changed:**
- Dropped: the framework's formula table, price-step / purposes prose, curated `item_stats` rules, hatchet / stun gun curation (all EF's; EF Items doc § Melee numbers has them).
- Plain-text pointer: "see Expedition Framework's Items documentation (Melee numbers)" (no relative link into the sibling repo).
- Kept / restructured: how NE's action reads `melee_sides` / `melee_bonus` and picks between two weapons in hand | `melee_reach` rush refund | stun weapons + NE's `non_lethal` tag | hit sounds | weapon table reduced to Weapon / Numbers / In Night Expeditions (slashes, stuns, non-lethal, rush refund).

### pointers

**Files:** `docs/extending.md`, `README.md`
**Change Type:** Modified
**What Changed:**
- `docs/extending.md`: `sides` / `bonus` pointer now names EF's Items documentation (Melee numbers) instead of `melee.md`, which no longer carries them.
- `README.md`: Install step 1 → "Expedition Framework 1.0.0 or later"; docs table row for `melee.md` describes the new content.

**Why:** EF `manifest.xml` ModVersion is 1.0.0 and was not bumped for the melee model (last manifest change `b60a69b` predates melee commit `f08d943`). Requirement stated as the current version; an EF build labelled 1.0.0 from before the melee model lacks `melee_sides`.

---

## Verification

**Method:** ef-sim (built from EF `tools/EfSim`) before vs after, outputs compared byte-for-byte.

**Result:**
```
lint ../NightExpeditions          SAME  (lint night_expeditions: 0 error(s), 31 warning(s))
run  ../NightExpeditions          SAME  (ef-sim night_expeditions: all checks passed)
```

**Status:** PASS

---

## Missing cross-pack value (A.4)

NE copy with `val.expedition_framework.melee_sides` renamed to a value EF lacks, run through `ef-sim lint`. Resolution: `PackLoader.NamedValue` → `Problem`. `PackRegistry` logs each problem and refuses the pack: "Expedition pack night_expeditions has problems, so its areas were not added."

Message before EF patch (one per read site, 3 sites):
```
night_expeditions/ExpeditionFramework/combat.json.kits.fighting.interactions[2].check.success[0].swing_hit.sides: no value named expedition_framework.melee_sidez
```
Load error: yes. Clarity: weak. Reads like an own value named with a dot, and does not say whether the pack is missing or only the value. Handed to EF (2611260001-value-name-checks-and-five-seven-patch.md), which now gives `val.expedition_framework.melee_sides: pack expedition_framework has no value melee_sides`.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611251512-ne-uses-ef-melee-model-plan.md | Work this follows up | None (closed; record kept) |
| 2611260001-value-name-checks-and-five-seven-patch.md (EF) | Sibling patch; takes the A.4 finding | Cross-referenced |
