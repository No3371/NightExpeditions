# Execution Log: Keypad lockers

> **Status:** Complete
> **Started:** 20261129 01:25
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611290041-keypad-lockers-plan.md
> **Parent:** 2611290041-keypad-lockers-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611290041-keypad-lockers

## Pre-Check Results

```
PASS  Plan is committed (9d0b2ca projex: add plan - keypad-lockers)
WARN  Working tree has 3 uncommitted change(s)
PRE-CHECK PASSED
```

WARN: main checkout's untracked files belong to other sessions (2 imagine docs, a workshop bbcode copy); worktree mode leaves them alone. Plan status → In Progress committed on master as `620a2a9`; worktree cut from it. Master moved since plan commit: `fe69674` (Sump loot: water rations out) + revise docs; baselines below are taken on this master.

## Steps

### 20261129 01:30 - Step 0: Gate and baselines
**Action:** EF gate: `git -C $EFROOT rev-parse --abbrev-ref HEAD` | `git grep -c 'Effects\["code_entry"\]' main -- src/Core/Builtins.cs` | `test -f docs/codes.md`. Read EF `docs/codes.md` (A1). ef-sim: EF main (`e003ba3`) exported with `git archive` into the session scratchpad (`$SCRATCH/ef`) and built there; `sim()` = `dotnet $SCRATCH/ef/tools/EfSim/bin/Release/net8.0/ef-sim.dll`. Then `sim run . --runs 4000 --digest --tally > before.txt`, `sim lint . > lint-before.txt`, `python tools/matched.py sim.json before.txt`.
**Result:** ✓ EF HEAD `main` at `e003ba3` (feat(codes): add day codes and a code_entry keypad); count `1`; `docs/codes.md` exists. A1 confirmed by docs: `tries` is an expression; `wrong` runs only when tries remain; backing away ends an event unless `cancel` stays; first read of the day picks a code. ✓ Baseline run exit 0, 57 digest lines (rows 0–56), 20 WARN lines (`bots.*[i] never picked`). ✓ Lint exit 0: `lint night_expeditions: 0 error(s), 31 warning(s)`. matched.py exit 0: `gate: matched Foundry KO - Annex KO = +3.53 pp, bar +3.0: PASS`; matched set (20 pairs) Annex cleared 22.61 KO 43.20 | Foundry cleared 19.71 KO 46.73.
**Status:** Success

### 20261129 01:31 - Step 1: Pack content
**Action:** `events.json`: root `codes.locker` (4 digits) first key with comment; `locker.enter` gains `if intel(keypad) > 0` → `run.keypad_wrong = 0` + `ne_event_locker_keypad_seen` hint; new first choice `keypad` (`when: intel(keypad) > 0 && run.keypad_wrong < 2`, `code_entry` on `code.locker`, `tries: 2 - run.keypad_wrong`, success/wrong/failure/cancel exactly as plan). `areas.json`: slot-order comment adds "then the keypad card"; template intel slot `keypad` appended last (pool `keypad`, chance 25, told, tone good, desc arg `code.$locker`); `"keypad": ["locker"]` on ne_sump / ne_annex / ne_foundry pool lines. `kit.json` `run_start`: keypad schedule line after `word_lower`, before the recall. Verified by self (verify-projex Encouraged, not Required).
**Result:** Lint after Step 1 (text not yet added): `10 error(s), 31 warning(s)`; the 10 errors are exactly `missing text night_expeditions:<the 10 new ne_* keys>`; WARN set identical to baseline → `codes` in included `events.json` loads (A2 ✓), `intel(keypad)` in choice `when` accepted (A4 ✓), no `code_entry` lint notes. V8: `git grep -E 'code\.\$?locker' -- ExpeditionFramework` → 2 lines (areas.json:185 desc arg, events.json:455 `code`) ✓.
**Status:** Success

### 20261129 01:32 - Step 2: Text
**Action:** Scratch script (session scratchpad, not in repo) inserted the 10 `ne_*` keys right after `ne_forecast_locker_help` (line 683) and appended the 3 `rumour_ne_<area>_keypad_locker` lines at the end of `en.csv` / `jp.csv` / `zh.csv`, text verbatim from the plan table, unquoted, CRLF + UTF-8 (no BOM) kept as the files had.
**Result:** `git diff --stat`: +13 lines per file, no other change. V4: lint exit 0, `lint night_expeditions: 0 error(s), 31 warning(s)`; WARN diff vs baseline empty (exit 0); `grep -c ' 0 error(s)'` = 1 ✓. V5: `rumour_keys.py` exit 0 — `rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0` ✓. V6: `True {984}`, exit 0; baseline `git show master:Localization/en.csv | wc -l` = 971 → 971 + 13 = 984 ✓.
**Status:** Success

### 20261129 01:34 - Step 3: Self-test means
**Action:** `src/SelfTest.cs`: comment above `Caps`/`Means` extended with the keypad card term; `Means` → Sump 1.39, Annex 1.58, Foundry 1.58 (`Caps` unchanged). Arithmetic re-checked: Sump P(boss+tips < 2) = 0.175 + 0.4 = 0.575 → 1.25 + 0.25 × 0.575 = 1.394; Annex/Foundry P(< 3) = 0.9 → 1.35 + 0.225 = 1.575. V7 build: `dotnet build NightExpeditions.csproj -c Release --nologo -p:SelfTests=true -p:GameManaged=<game>\Probably Stolen_Data\Managed\ -p:InstallDir=$SCRATCH\install-ne\ --artifacts-path $SCRATCH\ne-art`.
**Result:** Build exit 0, `0 個警告 / 0 個錯誤` (0 warnings / 0 errors); `NightExpeditions.dll` + pack copied into `$SCRATCH/install-ne/` only; the dll contains the self-test string "expected about" (SELFTEST compiled in). `Mods/NightExpeditions/NightExpeditions.dll` mtime unchanged (2026-11-27). Worktree `git status --ignored` shows only `M src/SelfTest.cs` (bin/obj went to scratch via `--artifacts-path`). `grep -c` of the new `Means` line = 1 ✓.
**Status:** Success

### 20261129 01:45 - Step 4: Sim coverage
**Action:** A5 re-checked: `careful[13]` = `{ "when": "val.scene.event", "pick": ["spare", "search"] }`, no `delver` bot on this master. Scratch script edited `sim.json` textually (formatting kept): bot `coder` = `careful` copy with `{ "when": "val.scene.event", "pick": ["keypad"] }` at index 13; row appended as `runs[57]` (N = 57; seed 2040 unused before) exactly as plan; `"keypad"` appended to `expect.offered`. Script asserted coder = careful ± the one rule. Ran `sim run . --runs 4000 --digest --tally > after.txt`, `matched.py`, V3, V9.
**Result:** V1 exit 0; `grep -cE 'never offered|unfilled'` = 0 ✓ (row 57 `expect intel.keypad ≥ 1` passed). V2 matched.py exit 0: `gate: matched Foundry KO - Annex KO = +3.49 pp, bar +3.0: PASS` (was +3.53); matched set Annex cleared 22.90 KO 43.13 | Foundry cleared 19.92 KO 46.62. V3: `bots.coder[13]` WARN count 0 ✓ (new WARNs only `coder[3,4,8,9,15,17,21] never picked` — expected per plan). V9: `changed rows without intel: []`, exit 0 ✓; intel rows whose digests moved: 31, 32, 33, 34, 52, 53 (expected). Row 57 tally: fights 2.52, kills 2.86, found_items 9.75, credits 155.49.
**Status:** Success

### 20261129 01:55 - Step 5: Docs
**Action:** `rules.md`: new `## Keypad lockers` before `## Ship bays` (card odds, same code city-wide, new next day, reload rerolls, Zoh tells it; locker on the way; 2 wrong codes per locker across openings, +1 alarm each, right = silent, 3 finds, 10% claimed; dead keypad leaves other ways; nothing repeats the code). `README.md` Core rules row + "keypad lockers". `rumours.md`: bullet — keypad line can't say digits, the card carries them. `extending.md`: pools row `keypad`; "A new destination" example pools gain `"keypad": []`; Key details bullet "Every intel pool" (four pools, load error text, `rumour_<area>_keypad_<pick>`). `testing.md`: intro note (ef-sim needs EF with codes), rows row `57` / `2040`, Special row note for `coder`. `self-tests.md` check 34 → 1.39 / 1.58. `balance.md`: matched means after (Annex KO 43.13, Foundry KO 46.62, Annex clr 22.90, Foundry clr 19.92) rounded differ from the "All 20 pairs" row (was 43.0 / 46.5 / 22.5 / 19.5, already off the pre-change baseline 43.2 / 46.7 / 22.6 / 19.7) → row updated to 43.1 / 46.6 / 22.9 / 19.9; plain-pairs row unchanged (35.8 / 40.3 / 25.3 / 22.0 matches); headline prose 3.53 → 3.49 pp, clears "2.9" → "3.0" points less. Per-pair claims re-checked against matched.py: still 18 of 20, 0.5 to 10.2, exceptions -0.2 / -1.8 — unchanged.
**Result:** V10: keypad counts rules 4, README 1, rumours 1, extending 5, testing 6 (each ≥ 1) ✓; `grep -c '1.39 (Sump)' docs/self-tests.md` = 1 ✓. Anchor `rules.md#keypad-lockers` resolves to `## Keypad lockers`. J3 (self-read): rules section names everything a player needs; extending load note names the error text and the fix.
**Status:** Success

### 20261129 02:05 - Step 6: Full suite
**Action:** V1–V11 rerun on the finished worktree (HEAD `3c12939`) with the same pinned ef-sim; NE rebuilt from clean scratch dirs for V7.
**Result:**
- V1 ✓ `sim run` exit 0; `never offered|unfilled` = 0; `after6.txt` byte-identical to Step 4's `after.txt` (docs-only change since).
- V2 ✓ matched.py exit 0, `gate: matched Foundry KO - Annex KO = +3.49 pp, bar +3.0: PASS`.
- V3 ✓ `bots.coder[13]` WARN count 0.
- V4 ✓ lint exit 0, `lint night_expeditions: 0 error(s), 31 warning(s)`; WARN diff vs baseline empty.
- V5 ✓ `rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0`, exit 0.
- V6 ✓ `True {984}` = 971 + 13.
- V7 ✓ build exit 0, 0 errors, into `$SCRATCH/install-ne/`; new `Means` line count 1.
- V8 ✓ 2.
- V9 ✓ `changed rows without intel: []`.
- V10 ✓ rules 4 | README 1 | rumours 1 | extending 5 | testing 6; self-tests `1.39 (Sump)` 1.
- V11 ✓ no projex refs / step labels / projex IDs in added source lines.
- `Mods/NightExpeditions/NightExpeditions.dll` mtime still 2026-11-27 (never installed into `Mods/`); game never launched; nothing pushed.
- Cleanup: scratch build outputs removed (`install-ne`, `ne-art`, EF snapshot `ef/`, helper scripts); only text outputs (`before.txt`, `after*.txt`, `lint-*.txt`, `matched-*.txt`) remain in the session scratchpad. Worktree `git status --short --ignored` empty.
- Spec compliance (C1–C7): all deterministic checks met. Open for the user: J1 (in game), J2 (jp/zh reading), J3 (prose).
- Quality review: keypad `when` short-circuits on `intel(keypad) > 0`, so `run.keypad_wrong` is read only after `enter` set it; success ends the event like the other locker wins; wrong keeps the keypad open (EF); failure and cancel `stay` so pry/cut/pick/force remain. No issues found.
**Status:** Success

## Deviations

- Step 0 / all sim calls: plan's `sim()` runs `dotnet run --project $EFROOT/tools/EfSim`, which writes `bin/obj` inside the EF checkout (shared with other sessions). Instead EF main `e003ba3` is snapshotted via `git archive` (read-only on EF) into the scratchpad and ef-sim built there; ef-sim finds the framework five dirs above its dll, so `--artifacts-path` alone fails (`ERROR framework not found`). Same EF code, pinned; nothing written to the EF repo. Outcome unaffected.
- Step 3 / V7: NE build also takes `--artifacts-path $SCRATCH\ne-art` so `bin/obj` don't land in the worktree (plan only redirected `InstallDir`). Same compile.
- Step 5 / `balance.md`: besides the "All 20 pairs" row (plan), the headline sentence's two numbers that quote the same measurement (3.53 pp, 2.9 points) were updated to the new matched.py figures, else the page contradicts its own table. Within scope (plan: "balance.md matched table re-checked").

## Issues Encountered

- ef-sim built with `--artifacts-path` outside EF → `ERROR framework not found at <scratch>` (it resolves the framework five dirs above its dll). Resolved by building inside a `git archive` snapshot of EF `e003ba3` in the scratchpad.

## Data Gathered

Matched pairs that moved (intel rows; A = Annex, F = Foundry, clr / KO %):

| Pair | Before A clr / KO, F clr / KO | After |
|---|---|---|
| runs[31] / runs[52] | 39.7 / 17.2, 35.0 / 22.4 | 43.2 / 15.9, 37.1 / 20.8 |
| runs[32] / runs[53] | 42.0 / 16.7, 36.3 / 22.5 | 44.3 / 16.5, 38.4 / 21.9 |

Matched set: KO gap +3.53 → +3.49 pp (gate bar +3.0, PASS). Sump intel rows 33, 34 digests moved (tallies within ±0.07 fights). New row 57 (`coder`, Sump, smg): found_items 9.75 mean.

## User Interventions
