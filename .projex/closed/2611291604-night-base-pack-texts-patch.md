# Patch: night_base text keys name their pack

> **Status:** Complete
> **Author:** Claude Opus 5.5 (projex patch subagent)
> **Parent:** 2611291504-butcher-hunt-addon-plan.md
> **Directive:** Butcher Hunt add-on (contract gap): `templates.night_base` `texts`/`packing` keys unprefixed → add-on area extending `night_expeditions:night_base` gets `missing text butcher_hunt:ne_*` (18 lint errors). Fix in NE as small documented extension point; NE digests unchanged.
> **Source Plan:** Direct (consumer: 2611291504-butcher-hunt-addon-plan.md, ButcherHunt repo)
> **Related Projex:** 2611291504-addon-extension-points-plan.md | 2611291504-addon-extension-points-walkthrough.md
> **Result:** Success

---

## Summary

EF `extends` copies template fields into extending area; area compiles with its own pack (`PackLoader` area texts → `TextKey(key, d.Pack, …)`; `CompilePacking(p, d.Pack, …)`). Unprefixed `ne_*` in `night_base` → looked up in add-on pack → missing. Fix: write all 18 keys as `night_expeditions:ne_*`. NE's own areas resolve identical `(pack, key)` → behaviour, lint, digests unchanged. Documented in `docs/extending.md` § An area of your own.

---

## Changes

### night_base keys

**File:** `ExpeditionFramework/areas.json`
**Change Type:** Modified
**What Changed:**
- `templates.night_base.texts` (lines 135–151, values 136–150): 15 values `ne_*` → `night_expeditions:ne_*`
- `templates.night_base.packing` (152–159, refs 153–157): `no_backpack`, `card`, both `needs[].missing` → `night_expeditions:` prefix (4 refs, 3 distinct keys)
- Comment (133–134): why keys name their pack

**Why:** template fields are read in extending area's pack; prefixed keys resolve to NE from any pack.

### Add-on docs

**File:** `docs/extending.md`
**Change Type:** Modified
**What Changed:**
- § An area of your own, new bullet "Framework lines and packing" (after "Text"): `night_base` keys name NE in full; `extends` merges top-level only → own `texts`/`packing` replaces whole map, keys in own pack unless `night_expeditions:key`.

**Why:** extension point documented; warns add-on authors overriding one key that the whole map goes.

### Walkthrough follow-up

**File:** `.projex/closed/2611291504-addon-extension-points-walkthrough.md`
**Change Type:** Modified
**What Changed:** header `> **Follow-up:**` line → this patch.

---

## Verification

**Method:** EF `main` (`7e2fe9c`) `tools/EfSim` Release build; baselines on NE `master` `d8dd486` (worktree pre-edit + main checkout), then patched worktree.

**Result:**
```
NE run --runs 4000 --digest --tally: ef-sim night_expeditions: all checks passed
  output 38040 B, SHA256 B6922B86EB556EB4… — baseline (worktree), baseline (main checkout), patched: byte-identical (git diff --no-index exit 0)
NE lint: lint night_expeditions: 0 error(s), 31 warning(s) — byte-identical to baseline
tools/matched.py: gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS (exit 0)
tools/rumour_keys.py: missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0 (exit 0)
tools/zoh_members.py <ZohFramework>: 15 lookups … problems: 0 (exit 0)
NE Release build (GameManaged/ZohApi/ZohApi2, scratch InstallDir): 0 warnings, 0 errors; bin/obj + InstallDir removed
Add-on lint --strict --with NE:
  before: lint butcher_hunt: 18 error(s), 0 warning(s)  (all "missing text butcher_hunt:ne_*")
  after:  lint butcher_hunt: 0 error(s), 0 warning(s)
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611291504-addon-extension-points-walkthrough.md | Introduced `night_base` | Follow-up header line |
| 2611291504-butcher-hunt-addon-plan.md | Consumer (ButcherHunt repo) | None here — unblocked; its executor reports |

---

## Notes

- Other `night_base` fields (`player`, `luck`, `groups`, `hidden_when`, `ambience`, `packing.needs[].items` tags) lint clean in add-on → no further gap found.
- `extends` top-level merge: add-on overriding a single framework line must restate whole `texts` map with `night_expeditions:` keys.
