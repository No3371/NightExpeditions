# One keypad locker, code in the rumour

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** User
> **Source:** Direct request — playtest feedback: "One code can be used for multiple rooms, not desirable" / "Ideally, include codes in the rumour"
> **Related Projex:** 2611290041-keypad-lockers-plan.md (original feature), 2611290529-area-codes-and-told-line-args-plan.md (EF, required), 2611290529-provider-line-text-plan.md (Zoh, required by EF)
> **Worktree:** Yes
> **Auto-Close:** Yes
> **Log:** 2611290529-one-keypad-locker-code-in-the-rumour-log.md
> **Completed:** 2026-11-29
> **Walkthrough:** 2611290529-one-keypad-locker-code-in-the-rumour-walkthrough.md

---

## Summary

The keypad card now puts exactly one keypad locker on the way and that locker alone takes the code; other lockers that night are plain. The code is per area (EF `per_area`). With Zoh Framework the customer says the digits in the rumour (EF `told_args`) and the card only says the code came by word of mouth (`told_description`); without a teller the card still shows the digits.

**Scope:** NE `ExpeditionFramework/{events,kit,areas}.json`, `Localization/{en,ja,zh}.csv`, `tools/rumour_keys.py`, `sim.json`, docs `rules.md` `rumours.md` `extending.md` `testing.md`. Not `peddler_cart` (other agent).
**Estimated Changes:** ~12 files.

---

## Objective

### Problem / Gap / Need
- Today (closed plan 2611290041): on a keypad-card night *every* locker in the area gets the keypad (`locker.enter` / choice gated only on `intel(keypad) > 0`). Lockers that night: the card's scheduled one (≤1), a rooms-tip locker (≤1), any floor whose room roll is 5-7 (`room_table` → `event pool events`, any number), side-passage `schedule pool events` → one code opens several rooms' lockers.
- `code.locker` is pack-wide: two areas with the card on one day share digits.
- The rumour line says "it's on your map": a Zoh line can't carry args (see Zoh/EF plans).

### Success Criteria
- [x] `codes.locker` has `"per_area": true`.
- [x] kit.json picks the keypad floor (`run.keypad_at`): a random floor, moved to the next free floor (wrapping) when taken, then schedules the keypad pool there.
- [x] Locker keypad line + choice require `run.depth == run.keypad_at`; no other locker offers `keypad`.
- [x] Slot `keypad`: `told_args: ["code.$locker"]`, `told_description: "ne_forecast_keypad_desc_told"`; `description` keeps `{0}` digits for no-teller play.
- [x] en/ja/zh: three rumour lines carry `{0}`; new `ne_forecast_keypad_desc_told`; title/desc/help reworded for one locker; same keys, same order, same placeholders in all three.
- [x] `tools/rumour_keys.py` checks rumour-line placeholders: lines of a slot with `told_args` have exactly `{0}`…`{n-1}`, others none; passes.
- [x] sim: row 57 kept (Sump coder, pin per-area); new row 64 Foundry coder (`intel`, `codes.locker` 5308) appended; `ef-sim run --runs 4000 --digest --tally` all checks passed; rows other than 57/64 digest-identical to base.
- [x] `matched.py` PASS (≥ +3.0 pp); NE lint 31 warnings, none new.
- [x] Release build succeeds (scratch InstallDir).
- [x] Docs updated.

### Out of Scope
- `peddler_cart`, prices.
- The 10% "picked over" forecast rule (still applies to the keypad locker, as to any card's room).

---

## Context

### Current State
- events.json l.3-5 `codes.locker {digits:4}`; `locker` event l.486-527: enter `if intel(keypad) > 0` → reset `run.keypad_wrong`, say `ne_event_locker_keypad_seen`; choice `keypad` `when: "intel(keypad) > 0 && run.keypad_wrong < 2"` with `code_entry code.locker`.
- kit.json l.235-237: `if intel(keypad) > 0` → `schedule pool keypad at dice(1, run.rooms - 1)` (no-op when that depth is taken).
- areas.json l.180-187 slot `keypad` (last; template `night_area`), pools `"keypad": ["locker"]` ×3.
- CSV keys l.684-693 + rumour lines l.982-984 in en/ja/zh.
- rumour_keys.py builds `rumour_<area>_<slot>_<pick>` keys per told slot; no placeholder check.
- sim.json 64 rows; row 57 coder; matched.py pairs Annex rows (appending a Foundry row is safe).

### Key Files
| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/events.json` | codes, locker | `per_area`; keypad gated on `run.keypad_at` |
| `ExpeditionFramework/kit.json` | run_start | free-floor scan, `run.keypad_at` |
| `ExpeditionFramework/areas.json` | intel slot | `told_args`, `told_description`, comment |
| `Localization/{en,ja,zh}.csv` | text | reworded + 1 new key |
| `tools/rumour_keys.py` | check | placeholder parity |
| `sim.json` | sim rows | + Foundry coder row |
| `docs/rules.md`, `docs/rumours.md`, `docs/extending.md`, `docs/testing.md` | docs | describe |

### Dependencies
- **Requires:** EF plan merged (ef-sim built from EF main with `per_area`/`told_args`).
- **Blocks:** none.

### Constraints
- Edits inside `intel(keypad) > 0` guards only → no-intel rows' digests unchanged.
- Same dice draw for the keypad floor as today (one `dice(1, run.rooms - 1)`).

### Assumptions
- `repeat.count` takes an expression; `scheduled(d)` works in `if.when`.
- ef-sim rolls told slots as told and does not render lines; `told_args` doesn't affect sim.

### Impact Analysis
- **Direct:** files above. **Adjacent:** set pieces (a scheduled room takes the floor, as before). **Downstream:** players' saves: code memory keys change (`code.locker@area`) → today's code re-rolls once after update.

---

## Implementation

### Step 1: Pack content
**Confidence:** High. **Depends on:** EF merged.
**Files:** `ExpeditionFramework/events.json`, `kit.json`, `areas.json`
**Changes:**
```jsonc
// events.json
"codes": { "locker": { "digits": 4, "per_area": true } },
// locker.enter / choice
{ "if": { "when": "intel(keypad) > 0 && run.depth == run.keypad_at", ... } }
"when": "intel(keypad) > 0 && run.depth == run.keypad_at && run.keypad_wrong < 2",
// kit.json run_start (replaces the one-line keypad schedule)
{ "if": { "when": "intel(keypad) > 0", "then": [
  { "set": { "var": "run.keypad_at", "value": "dice(1, run.rooms - 1)" } },
  { "repeat": { "count": "run.rooms - 2", "do": [
    { "if": { "when": "scheduled(run.keypad_at)", "then": [
      { "set": { "var": "run.keypad_at", "value": "run.keypad_at >= run.rooms - 1 ? 1 : run.keypad_at + 1" } } ] } } ] } },
  { "schedule": { "pool": "keypad", "at": "run.keypad_at" } }
] } },
// areas.json slot keypad: + "told_args": ["code.$locker"], "told_description": "ne_forecast_keypad_desc_told"
```
Comments rewritten (why one locker; why scan; why description keeps digits).
**Verification:** V1 (lint shows only the new key missing until Step 2).

### Step 2: Text
**Files:** `Localization/en.csv`, `ja.csv`, `zh.csv`
**Changes:** reword `ne_forecast_keypad_title/desc/help`; add `ne_forecast_keypad_desc_told` after desc; rumour lines l.982-984 end with the code `{0}`.
**Verification:** V1, V3.

### Step 3: rumour_keys.py placeholder check
**Files:** `tools/rumour_keys.py`
**Changes:** read `told_args` length per told slot; for each built key in each CSV: placeholders `re.findall(r"\{(\d+)\}")` must equal `{0..n-1}`; report mismatches; docstring + result line.
**Verification:** V3.

### Step 4: Sim rows
**Files:** `sim.json`
**Changes:** append `{ "area": "ne_foundry", "kit": "smg-5med", "bot": "coder", "runs": 2000, "seed": 2041, "intel": true, "codes": { "locker": 5308 }, "code_entry": { "right": 2, "wrong": 1, "cancel": 1 }, "expect": { "intel.keypad": { "min": 1 } } }`.
**Verification:** V2, V4.

### Step 5: Docs
**Files:** `docs/rules.md` § Keypad lockers, `docs/rumours.md` l.19, `docs/extending.md` l.182 + l.311-313, `docs/testing.md` row table + coder note.
**Verification:** J1.

---

## Verification Plan

### Deterministic Suite
| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | S1-2 | ef-sim `lint <wt>` | `0 error(s), 31 warning(s)`, warning set = base | content errors |
| V2 | S1,S4 | ef-sim `run <wt> --runs 4000 --digest --tally` | all checks passed; digests of rows ≠57,64 equal base run | regressions |
| V3 | S2-3 | `python tools/rumour_keys.py` | exit 0 | missing keys / placeholder drift |
| V4 | S4 | `python tools/matched.py sim.json run.txt` | PASS, gap ≥ 3.0 | balance gate |
| V5 | all | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=… -p:ZohApi=… -p:InstallDir=<scratch>/ne/` | 0 errors | build |
| V6 | S1 | `grep -c "run.keypad_at" ExpeditionFramework/events.json` | 2 | keypad gate missing |

### Judgment Checks
| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 docs/text voice (en/ja/zh terse, grounded) | S2,S5 | prose |
| J2 in game: customer says digits; card hint; only one locker has keypad | all | game (user) |

## Rollback Plan
Abandon worktree branch.

## Notes
### Risks
- Free-floor scan when every floor is taken: schedule no-ops; keypad then only if the event at `run.keypad_at` is a locker.
### Open Questions
- [x] none
