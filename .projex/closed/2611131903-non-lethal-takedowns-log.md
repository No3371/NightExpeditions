# Execution Log: Non-Lethal Takedowns

> **Status:** Complete
> **Started:** 20261113 19:00
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditionsReborn
> **Plan File:** .projex/2611131903-non-lethal-takedowns-plan.md
> **Parent:** 2611131903-non-lethal-takedowns-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditionsReborn/.projexwt/2611131903-non-lethal-takedowns

## Pre-Check Results
```
WARN  Plan is not committed to branch 'master' — commit the plan before proceeding
WARN  Working tree has 8 uncommitted change(s)
PRE-CHECK PASSED
```
Plan was committed on master with its status set to In Progress (7a34a14). The 8 uncommitted changes are the untracked `.projex/` idea docs and the proposal; left alone.

## Steps

### [20261113 19:05] - Step 1: Baseline
**Action:** Reused the planner's baseline `ner-baseline-bcb8fc3-4000.txt` (scratchpad). Created worktree `.projexwt/2611131903-non-lethal-takedowns` on branch `projex/2611131903-non-lethal-takedowns` from master @ 7a34a14 (only the plan status differs from bcb8fc3).
**Result:** Baseline has 28 `^ne_` rows, case-sensitive `FAIL` count 0 (the 2 case-insensitive hits are "0 failed" lines), last line `ef-sim night_expeditions_reborn: all checks passed`. No dependencies to bootstrap (pure JSON/CSV pack; gates run from the framework folder).
**Status:** Success

### [20261113 19:10] - Step 2: Soft flag through hits, and the soft-round retune
**Action:** Edited `combat.json`: `land_hit` now takes `soft` and sets `run.soft` only around its `damage`; `shot_hit` applies armor before halving, passes `item.round_soft`; `swing_hit` takes `soft`; `melee` passes `item.#non_lethal || item.stuns`, `gun_butt` passes 1. Comments written as present-tense rationale.
**Result:** V4 exit 0 (armor line before halving); V5 = 5.
**Status:** Success

### [20261113 19:11] - Step 3: Defeated branch and subdued list in fight hooks
**Action:** `combat.json` kit `fighting.on`: `subdued` list cleared in `combat_start` and the loss branch of `combat_end`; `defeated` branches soft-human-non-boss-non-rival to `list_add subdued` with `ne_down_soft` line, else kill path with `run.kills_human` and boss soft line; win branch of `combat_end` now `cond` surrender-event / `subdued_check`.
**Result:** V9 combat count 2 / 1.
**Status:** Success

### [20261113 19:12] - Step 4: Shared effects, item tags, Kade
**Action:** `rules.json`: `item_stats` tags for `tazer`, `stun_baton`, `stun_gun`; effects `subdued_check`, `subdued_strip`, `subdued_leave`; `rival_shows` soft case; `rival_outcome` comment sentence. `enemies.json`: Kade `defeated` sets `memory.rival_soft`.
**Result:** V3b = 3.
**Status:** Success

### [20261113 19:13] - Step 5: The subdued event and the surrender chain
**Action:** `events.json`: `surrender.spare` / `finish` call `subdued_check` after clearing; `finish` counts `run.kills_human`; new `subdued` event with `strip`, `leave_be`, `finish_off`.
**Result:** V9 events counts 3 / 2. Commit of steps 2-5 follows.
**Status:** Success

### [20261113 19:14] - Step 6: Security clean-work term and enforcer loot
**Action:** `kit.json` security `rep_settle` `n` gains `+ (run.subdued > 0 && run.kills_human == 0 ? 25 : 0)` with a comment line; `loot.json` `ne_drop_enforcer_kit` gains `heavy_pistol_ammo_nl` weight 1.
**Result:** V6 = 1 and 1. A1: not re-verified against the game decompile (lint does not check loot ids); relied on the orchestrator-accepted assumption.
**Status:** Success

### [20261113 19:15] - Step 7: Text (en + zh)
**Action:** Inserted 12 keys after `ne_surrender_tip_boss` and 1 after `ne_rival_again_fled` in both CSVs via a script that preserves each file's CRLF endings.
**Result:** V7: 13 and 13. Strict lint `0 error(s), 0 warning(s)` (V1) with steps 2-8 applied.
**Status:** Success

### [20261113 19:16] - Step 8: ef-sim coverage
**Action:** `sim.json`: `pack_baton` kit, `leave_be` after careful's `spare` rule, `strip` after greedy's, `rival_soft: 0` on row 2003, appended row seed 2006 (29th row), offered ids `strip`, `leave_be`, `finish_off`.
**Result:** Included in the 4000-run sim below. The pack_baton row cleared 6.1%, KO 13.0%, and met `rival_beaten >= 1` and `rival_soft == 1` (A5 not triggered; item `sides` unchanged).
**Status:** Success

### [20261113 19:40] - Step 9: Gates and balance
**Action:** V1 strict lint (framework folder) then V2 4000-run sim (output `ner-nonlethal-4000.txt` in the scratchpad). V3-V9 greps. Compared the `^ne_` rows against the baseline.
**Result:** V1 `0 error(s), 0 warning(s)`. V2 exit 0, case-sensitive `FAIL` count 0, last line `ef-sim night_expeditions_reborn: all checks passed`. V3 first grep no output, second 3; V4 0; V5 5; V6 1 and 1; V7 13/13; V9 combat 2, events 3; events 2, combat 1. Balance (J1): all 21 careful/greedy cells and the knife rows are bit-identical to the baseline (those kits carry a lethal knife, never use fists, and the sim never carries looted rounds); only the 'random' rows moved, at most 1.2 points (Sump random clear 66.1 to 65.0, KO 20.1 to 20.9), within the noise of the reseeded dice. Drift <= 3 points everywhere: accepted. The sim.json warnings: `bots.greedy[14]` (the `strip` rule) is never picked in the committed rows because no greedy kit softly downs a human; the baseline already warned on other never-picked rules, and the rule indices shifted by one with the inserted rules.
Extra check (scratch copy in the scratchpad, not committed): rows with `pack_baton` and a greedy bot (`strip`), a finisher bot (`finish_off`) and careful in the Foundry, 1500 runs each: exit 0, no FAIL, `strip[14]` and `finish_off` rules picked (no warning on index 14), so all three subdued choices run without runtime errors.
**Status:** Success

### [20261113 19:50] - Step 10: README
**Action:** `README.md`: new `## Non-lethal takedowns` section (what is soft, choices table, pack opt-in example), ledger table rows, rival `memory.rival_soft` and save keys, city-hears row text and a new Annex +0.25 security row, testing "last six rows", differences bullets, balance table refreshed from the step 9 run (the first, original-seed rows per cell, rounded to the nearest 0.5) plus a sentence on why rows are unchanged.
**Result:** V8: `non_lethal` 4 (>= 3), `rival_soft` 3 (>= 2). The previous README table cells already differed from the baseline run by up to ~2 points (e.g. Annex SMG careful clear 41 vs 39.4); the table now matches the measured numbers.
**Status:** Success

## Post-Execution Review

- **Spec compliance (J3):** `defeated` hook: soft human non-boss non-rival goes to `subdued`, no kill/drop (SC1); boss soft gets `ne_down_soft_boss` via a case gated on `self.#boss` and otherwise kills/drops and counts `kills_human` (SC7, A2); `kills_human` excludes Kade (`!self.#rival`). `strip` = greed+1, rep_robbed+1, drop, `fled` unless cart, enforcer `rival_begin 2`, `run.subdued`+1 each (SC4); `leave_be` = mercy+1, enforcer `rival_begin 2`, `run.subdued`+1; `finish_off` = greed+1, rep_robbed+1, alarm 2, kills+1, kills_human+1, drop each. Lists cleared on `combat_start` and the loss branch; a KO never reaches `combat_end` (SC5). Security term in `n` only (SC9). `ne_drop_enforcer_kit` has the NL rounds at weight 1 (SC10). No logic file names an NL item id (V3) (SC11).
- **Quality:** comments are present tense with rationale, no projex ids or step labels in source. Nothing dead introduced.
- **A1:** `heavy_pistol_ammo_nl` was not re-verified against the game decompile; the orchestrator accepted it and lint does not check loot item ids.
- **Cleanup:** no processes left running; the scratch copy lives only in the session scratchpad; the worktree has no untracked files.

## Deviations
- Step 1 baseline was not rerun: the planner's file was reused as the plan allows. The base checkout holds the plan's status commit on top of `bcb8fc3`, which changes no pack data.
- Plan said commit after "Steps 1, 2-5, 6-7, 8, 10"; steps 8 (sim.json) and 10 (README) share commits with their log updates, and the Step 1 commit has no content of its own beyond the plan status commit on master.

## Issues Encountered
- Bash tool output for large results is intercepted by a context hook in this environment; large reads were done through the Read tool and scripts instead. No project impact.

## Data Gathered
- Balance: `ner-nonlethal-4000.txt` versus `ner-baseline-bcb8fc3-4000.txt`: all careful/greedy rows identical; random rows within 1.2 points.

## User Interventions
None.
