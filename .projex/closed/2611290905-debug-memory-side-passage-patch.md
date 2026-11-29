# Patch: debug panel button that arms a side passage

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** User
> **Directive:** Add `"debug_memory": { "ne_sim_branch": 1 }` (EF's new field) next to `debug_kit`, with a clear button label; update the "for ef-sim only" comments in rules.json / kit.json, `docs/side-passages.md` and `docs/testing.md`.
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2611290905-debug-memory-field-patch.md (ExpeditionFramework, the field)

---

## Summary

`memory.ne_sim_branch` at 1 → first room of the night (`run.depth == 1`, past the entrance) offers a side passage (`enter_floor`); `run_end` writes it back to 0. Only ef-sim rows 58–60 could set it. EF's `debug_memory` now gives a DevTools build a button for it, so a tester forces a passage in game. Label used (the bare `set ne_sim_branch` name says nothing about its effect):

`Expeditions: offer a side passage in the next night's first room (night_expeditions)`

---

## Changes

### Pack data
**File:** `ExpeditionFramework/main.json` — Modified: `debug_memory.ne_sim_branch = { "value": 1, "label": "offer a side passage in the next night's first room" }` after `debug_kit`, with a comment (one press arms one night).

**File:** `ExpeditionFramework/rules.json` — Modified: `enter_floor` comment: test pin, seeded by ef-sim's pinned rows and by the DevTools button; `run_end` resets it.

**File:** `ExpeditionFramework/kit.json` — Modified: `run_end` comment: pin serves ef-sim and the DevTools button; this write keeps a press to one night.

No logic change: same `when`, same write.

### Docs
**File:** `docs/side-passages.md` — Modified: Testing section opens with the in-game recipe (build EF with `-p:DevTools=true`, `F9 > Modding`, button, next night's first room, reset after the night).

**File:** `docs/testing.md` — Modified: side passage pin bullet (no longer "ef-sim only"); In-game tools lists the test kit and the new button with its log line, the three areas, lure caveat, no-save case.

---

## Verification

**Method:** NE lint and ef-sim run with the EF worktree's loader; baseline = EF `main` + NE `master` (before both changes). matched.py, rumour_keys.py, NE Release build to scratch InstallDir.

**Result:**
```
lint night_expeditions: 0 error(s), 31 warning(s)    (base: same 31, identical list)
ef-sim run --runs 4000 --digest --tally: whole output identical to base (249 lines), 65 digest lines identical
matched.py: excluded runs[59] ...; gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS (exit 0)
rumour_keys.py: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0 (exit 0)
dotnet build NightExpeditions.csproj -c Release ... → 0 warnings, 0 errors; installed main.json carries debug_memory
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611290905-debug-memory-field-patch.md | EF field this uses | none needed |

---

## Notes

- Needs an EF build with `debug_memory` support: an older EF reports `unknown section "debug_memory"` as a problem and the pack adds no areas. Ship NE after the EF release that has the field.
- Pressing the button mid-night after room 1 does nothing that night (`run_end` resets it); press between nights.
- Not exercised in game (no launch per directive).
