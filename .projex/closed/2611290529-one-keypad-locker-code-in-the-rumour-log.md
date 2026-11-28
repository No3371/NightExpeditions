# Execution Log: One keypad locker, code in the rumour

> **Status:** Complete
> **Started:** 20261129 06:45
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611290529-one-keypad-locker-code-in-the-rumour-plan.md
> **Parent:** 2611290529-one-keypad-locker-code-in-the-rumour-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611290529-one-keypad-locker-code-in-the-rumour

## Pre-Check Results
```
PASS  Plan is committed (64e29f8 projex(plan): add one-keypad-locker-code-in-the-rumour)
PRE-CHECK PASSED
```

## Baseline (NE master d9ac033, ef-sim built from the EF execution branch; NE master has no per_area, so behaviour = EF main)
- `ef-sim lint` → `lint night_expeditions: 0 error(s), 31 warning(s)`
- `ef-sim run --runs 4000 --digest --tally` → `ef-sim night_expeditions: all checks passed`

## Steps

### 20261129 06:55 - Step 1: Pack content
**Action:** events.json `codes.locker` + `"per_area": true`; locker `enter` sets `run.keypad_here = run.depth == run.keypad_at && run.keypad_met == 0` (inside the `intel(keypad) > 0` guard), and only then marks `run.keypad_met`, resets `run.keypad_wrong`, says the keypad line; `keypad` choice `when` adds `run.keypad_here > 0`. kit.json: `run.keypad_at = dice(1, run.rooms - 1)`, `repeat run.rooms - 2` moving to the next floor (wrapping) while `scheduled(run.keypad_at)`, then `schedule pool keypad at run.keypad_at`. areas.json slot `keypad` + `told_args: ["code.$locker"]`, `told_description: "ne_forecast_keypad_desc_told"`; comments rewritten.
**Result:** lint → `1 error(s), 31 warning(s)`: only `ERROR missing text night_expeditions:ne_forecast_keypad_desc_told` (until Step 2).
**Status:** Success

### 20261129 07:00 - Step 2: Text
**Action:** en/ja/zh: `ne_forecast_keypad_title/desc/help` reworded for one locker; `ne_forecast_keypad_desc_told` added after desc (no digits); the three `rumour_*_keypad_locker` lines end with `{0}` and no longer say "it's on your map".
**Result:** lint → `0 error(s), 31 warning(s)`, warning lines identical to baseline (diff empty).
**Status:** Success

### 20261129 07:05 - Step 3: rumour_keys.py placeholder check
**Action:** `expected()` returns key → told_args count (lead-ins 0); `csv_lines()` replaces `csv_keys()`; `placeholder_mismatches()` requires exactly `{0}`..`{n-1}`; result line reports `placeholder mismatches: N (M lines take told_args)`; exit 1 on any. Docstring paragraph.
**Result:** `rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0 (3 lines take told_args)`, exit 0. Negative check: dropping `{0}` from ja `rumour_ne_annex_keypad_locker` → `ja: rumour_ne_annex_keypad_locker has placeholders none, its slot's told_args give [0]`, exit 1 (restored).
**Status:** Success

### 20261129 07:40 - Step 4: Sim rows
**Action:** sim.json: appended `runs[64]` Foundry `smg-5med` coder (`intel`, `codes.locker` 5308, seed 2041, `expect intel.keypad ≥ 1`). Row 57 unchanged (ef-sim pins per-area codes for the row's area).
**Result:** `ef-sim run --runs 4000 --digest --tally` → `ef-sim night_expeditions: all checks passed`; WARN lines identical to base (48). Digests changed for exactly the `intel: true` rows 31, 32, 33, 34, 52, 53, 57 (+ new 64); all 56 other rows byte-identical. `matched.py` → `gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS` (base +3.91); per pair still 19 of 20 higher, 0.9 to 9.8.
**Status:** Success

### 20261129 07:45 - Step 5: Docs
**Action:** `docs/rules.md` § Keypad lockers (per-area code; customer says it; card hint; one locker per night, next free floor); `docs/rumours.md` (line says the digits, card leaves them out, older Zoh fallback); `docs/extending.md` (`keypad` pool row; custom area line must hold `{0}`, own code); `docs/testing.md` (row 57 note, new row 64, coder note); `docs/balance.md` gap 3.91 → 3.88.
**Result:** J1 prose reviewed. Final lint → `lint night_expeditions: 0 error(s), 31 warning(s)`, warning set = base. `rumour_keys.py` exit 0. NE Release build (`-p:GameManaged=… -p:InstallDir=<scratch>/ne/`) → `0 個警告`, `0 個錯誤`.
**Status:** Success

## Deviations
- V2 expected rows other than 57/64 digest-identical; in fact every `intel: true` row (31-34, 52-53) changed too. Cause: those rows roll the keypad card on some nights, and on those nights the keypad locker now moves to the next free floor (before: no locker when the dice floor was taken) and other lockers no longer show the keypad. No non-intel row changed. Matched gate still passes (+3.88).
- V6 (`grep -c run.keypad_at events.json` = 2) is 1: the choice reads `run.keypad_here` (see Step 1 deviation).
- `docs/balance.md` updated (matched gap figure) — not in plan Key Files.
- Step 1: added a once-per-night guard (`run.keypad_met`, `run.keypad_here`) beyond the plan's `run.depth == run.keypad_at` gate, so no second locker on the same floor (a room roll's locker beside the scheduled one) can also take the code. The choice reads `run.keypad_here` instead of re-testing the depth.
- Dependency "EF plan merged": ef-sim is built from the EF execution branch (complete, verified), not EF main; the three repos close together once NE verifies.

## Issues Encountered

## User Interventions
