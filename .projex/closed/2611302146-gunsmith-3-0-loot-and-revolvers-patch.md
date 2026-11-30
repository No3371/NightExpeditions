# Patch: Gunsmith 3.0 Loot and Revolvers

> **Status:** Complete
> **Parent:** User
> **Author:** Claude Opus 5.5
> **Directive:** Check out Vanilla Overhaul - Gunsmith 3.0, NE/EF may need to catch up → patch
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2611302137-gunsmith-3-0-weapons-patch.md (EF sibling)

---

## Summary

Gunsmith Expansion 3.0.0 ships `gsx_ammo_45` (.45 AFP) and `gsx_ammo_12` (12 gauge); NE loot had neither → Hand Cannon, Bastion (.45), Slug Gun, Riot Gun, Stampede, vanilla shotgun (12) fed only by EF's 10mm fallback. Added both to loot. Gunsmith's `Guns.REVOLVERS` also lists hand cannon + gilded pistol; NE tagged only snub revolver. Docs name impulse weapons (tags from EF sibling patch).

---

## Changes

### Loot

**File:** `ExpeditionFramework/loot.json`
**Change Type:** Modified
**What Changed:**
- `ne_supplies`: `gsx_ammo_45` 10 | `gsx_ammo_12` 10, after `gsx_ammo_10_steel`.
- `ne_drop_enforcer_kit`: `gsx_ammo_45` 20 | `gsx_ammo_12` 20, after `gsx_ammo_10_steel`.
- All `when: mod(gunsmith_expansion)`.

**Why:** en.csv: .45 "Few shops still carry them" → rarer than reload ammo (30). Gated → no-mod tables unchanged.

### Revolvers

**File:** `ExpeditionFramework/rules.json`
**Change Type:** Modified
**What Changed:** `gsx_hand_cannon`, `gsx_gilded_pistol` → `tags: ["revolver"]` (cylinder reload sound).

### Sim, docs

**Files:** `sim.json` (Gunsmith loot case `must_roll` + `gsx_ammo_45`, `gsx_ammo_12`) | `docs/rules.md` § Gunsmith Expansion | `docs/non-lethal.md` § Making an item non-lethal from another pack | `README.md` (Gunsmith bullet)
**Change Type:** Modified
**What Changed:** New ammo in rules.md loot list; impulse weapons + Voltage Delimiter + older-EF caveat; revolvers; non-lethal.md names EF's `gunsmith.json`; README "less-lethal guns and stun weapons".

---

## Verification

**Method:** `ef-sim lint ../NightExpeditions --strict` | `ef-sim run ../NightExpeditions --runs 4000` (EF at `f20ef6b`)

**Result:**
```
lint night_expeditions: 0 error(s), 30 warning(s)   # all localization CSV (quotes/placeholders), pre-existing, no CSV touched
packing: 6 case(s), 0 failed
loot: 5 case(s), 0 failed
ef-sim night_expeditions: all checks passed
```

**Status:** PASS

Commit: `290c324` fix(gunsmith): .45 and 12 gauge loot and revolvers for Gunsmith 3.0

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611302137-gunsmith-3-0-weapons-patch.md | EF sibling; supplies impulse/blade tags | Cross-referenced |

---

## Notes

- Not added: `gsx_ammo_12_flechette` (AP), `gsx_ammo_10_subsonic` — chip-crafted, not a feed gap.
- `workshop/description*.bbcode` (5 languages) not updated; Gunsmith line there still names less-lethal guns only.
- Riot gun `soft_shells` comment still true: 3.0 has no non-lethal 12 gauge.
- Code commit trailer reads `Projex: 2611302146-gunsmith-3-0-loot-and-revolvers-patch` (type suffix included; EF sibling's omits it).
