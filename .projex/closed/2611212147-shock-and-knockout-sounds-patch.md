# Patch: Shock and knockout sounds from the right sources

> **Status:** Complete
> **Author:** Claude Opus 5.5
> **Parent:** User
> **Directive:** Fix the sfx index mismatch: `shock.ogg` was cut from the knockout source; give each note its intended sound.
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** none

---

## Summary

`sfx/index.txt` had the kalsstockmedia filename under the 635911 URL (⅓-health hit) and no filename on the 283846 URL (knockout). User fixed the index and downloaded the 635911 file. `Sounds/shock.ogg` (8.112 s) = kalsstockmedia 283846, the knockout sound, so the ⅓-health hit played the knockout sting and knockout played only stock `debris_impact`. Rebuilt `shock.ogg` from 635911; old cut becomes `knocked_out.ogg`, played on knockout.

---

## Changes

### Audio (gitignored: `Sounds/`, `sfx/`)

**Files:** `Sounds/shock.ogg` | `Sounds/knocked_out.ogg` | `sfx/index.txt`
**Change Type:** Modified | Created | Modified
**What Changed:**
- `Sounds/shock.ogg` → renamed to `Sounds/knocked_out.ogg` (unchanged audio, 8.112 s, kalsstockmedia 283846).
- New `Sounds/shock.ogg` ← `sfx/universfield-horror-shock-effect-635911.mp3`: `ffmpeg -ar 48000 -ac 2 -c:a libvorbis -q:a 4`, 2.403 s.
- `sfx/index.txt`: `[DONE]` line added under the knockout (283846) entry.

**Why:** each sound now matches its index note.

### Wiring

**File:** `ExpeditionFramework/kit.json`
**Change Type:** Modified
**What Changed:**
- `knocked_out` hook: `night_expeditions:knocked_out` after `debris_impact`, channel `knocked_out`, volume 0.45 (same level as `shock`). Framework holds back a second sound in the same press, so it lands just after the debris hit.

### Credits

**File:** `CREDITS.md`
**Change Type:** Modified
**What Changed:**
- `shock.ogg` row: author kalsstockmedia → universfield (URL 635911 was already right).
- New `knocked_out.ogg` row: kalsstockmedia, 283846.

---

## Verification

**Method:** ffprobe durations | JSONC parse of `kit.json` (comments + trailing commas stripped, `JSON.parse`).

**Result:**
```
Sounds/shock.ogg 2.403271
Sounds/knocked_out.ogg 8.112000
ok kit.json
```

**Status:** PASS (not played in game: game was running, so no build/install; `Mods/NightExpeditions/Sounds` still has the old `shock.ogg` until the next build).

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| none | — | — |

---

## Notes

- Commit holds only this patch's hunk of `kit.json`; the user's uncommitted `night_expeditions_reborn:` → `night_expeditions:` hunks and the staged csproj rename stay as they were.
- Working-tree refs already say `night_expeditions:`; in HEAD the other refs still say `night_expeditions_reborn:` until the rename lands.
