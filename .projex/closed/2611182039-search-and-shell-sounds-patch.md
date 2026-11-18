# Patch: Search And Shell Sounds

> **Status:** Complete
> **Author:** Claude Fable 5.2
> **Parent:** User
> **Directive:** Go ahead with the proposed audio work (dice sound in EF, `sound` options), applied to the `sfx/index.txt` entries they unlock.
> **Source Plan:** Direct
> **Result:** Partial Success — lints and sims; not yet heard in game
> **Related Projex:** `2611182009-area-audio-from-sfx-index-patch.md` | `2611182035-dice-sound-and-sound-lists-patch.md` (EF repo — the `sound` list form used here)

---

## Summary

Two index entries the new `sound` list form covers. Dice entry is done in Expedition Framework (EF) itself, nothing here.

---

## Changes

### Search

**File:** `ExpeditionFramework/kit.json` — `search` action
- `"sound": "debris"` removed; first effect in `do` = `sound` list: `search_drawer` | `search_metal`, one picked per search

### Shell drop

**File:** `ExpeditionFramework/combat.json` — shoot action `do`
- After the shot: `shell_drop`, `delay` 0.7 s, volume + pitch ranges
- `item.capacity >= 8` → `repeat` 3, `gap` 0.13 s. Same burst test the reload sound uses

### Files on disk (untracked)

`Sounds/search_drawer.ogg` ← `freesound_community-searching-through-desk-drawer-88854.mp3` | `Sounds/search_metal.ogg` ← `oxidvideos-searching-in-metal-pile-552327.mp3` | `Sounds/shell_drop.ogg` ← `soundsforstory-ring-drop-263966.mp3`. Plain `libvorbis -q:a 4` conversions.

`sfx/index.txt` (untracked): `[DONE]` lines added for dice, search, shell drop.

---

## Verification

**Method:** `ef-sim lint --strict` | `ef-sim run` (EF at `873f4ae`)

**Result:**
```
lint night_expeditions_reborn: 0 error(s), 4 warning(s)     # locale placeholders, older
ef-sim night_expeditions_reborn: 3 check(s) failed          # expect.packing[2], [4], [5], older
```

Same 3 packing failures as on the commit before the audio work; no new failure.

**Status:** PASS for load. Playback NOT verified.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| `2611182009-area-audio-from-sfx-index-patch.md` | Earlier audio patch; listed these two as blocked | none (point-in-time record) |

---

## Notes

- Needs EF `873f4ae` or later installed: older EF reports the `sound` object form as a problem (`needs "value"`) and the pack would not load.
- Search drawer clip is 5.6 s — may run past the result text. Trim by ear.
- Shell drop also plays on a misfire/jam, since it sits in `do` before the check.
- Suppressed guns drop brass at the same volume.
