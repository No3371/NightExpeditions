# Patch: Drop backward-compat content

> **Status:** Complete
> **Author:** Claude Opus 5.5 (Agent)
> **Parent:** User
> **Directive:** Remove content kept only for the mod's own earlier versions; none was ever released.
> **Source Plan:** Direct
> **Result:** Success
> **Commit:** 2a87ac9

---

## Summary

Expedition Framework is a hard prerequisite and registers `ef.rumour`, so the story now lists that verb in `required_verbs`. The fallback for a framework without the verb is gone, and so are the notes about older framework versions.

---

## Changes

### Story header

**File:** `ZohFramework/main.zoh`
**Change Type:** Modified
**What Changed:**
- `required_verbs: ["ps.entry", "ef.rumour"];`
- Removed the comment explaining why `/ef.rumour` was left out of `required_verbs`. The comment about the unused `arrive` moment stays because it describes a design option.

### Docs

**File:** `docs/rumours.md`
**Change Type:** Modified
**What Changed:**
- Removed the sentence about an older Zoh Framework that cannot read the `at` map.
- "Without Zoh Framework nothing changes" no longer mentions an Expedition Framework without `/ef.rumour`.

**File:** `workshop/description.bbcode`
**Change Type:** Modified
**What Changed:**
- "Zoh Framework (its latest version)" now reads "Zoh Framework".

---

## Verification

**Method:** EfSim lint and run from ../ExpeditionFramework, NE build to a scratch InstallDir, `python tools/rumour_keys.py`.

**Result:**
```
lint night_expeditions: 0 error(s), 31 warning(s)
ef-sim night_expeditions: all checks passed (--runs 4000)
NE build: 0 warnings, 0 errors
rumour keys: 40 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0
```

**Status:** PASS

---

## Notes

A re-grep of tracked files for compat wording found only story text ("legacy magnetic cards", "used to service it") and "latest" meaning the most recent rival meeting. Nothing else needed changing.
