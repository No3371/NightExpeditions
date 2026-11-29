# Execution Log: Add-on extension points: no-escape fights, night_base, ready_up

> **Status:** Complete
> **Started:** 20261129 15:17
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611291504-addon-extension-points-plan.md
> **Parent:** 2611291504-addon-extension-points-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611291504-addon-extension-points

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611291504-addon-extension-points-plan.md

PASS  Plan is committed (289b9eb projex: add plan - addon-extension-points)
WARN  Working tree has 3 uncommitted change(s)
PRE-CHECK PASSED
```

WARN resolved as expected: the 3 changes are untracked files left alone by instruction (`.projex/2611270430-ne-content-expansion-b-imagine.md`, `.projex/2611270440-ne-content-expansion-a-imagine.md`, `workshop/description - 複製.bbcode`).

## Steps

### 20261129 15:17 - Init: status, branch, worktree
**Action:** Plan status Ready → In Progress, committed on `master` (`bf7f3c4`, Co-Authored-By trailer added by amend right after the commit, before anything else moved master). `projex-worktree` → branch `projex/2611291504-addon-extension-points` at `bf7f3c4`.
**Result:** Base `bf7f3c4` = `master` with weights ×10 (`576d1e4`) and commissary-guard-tweaks (`26d7bb5`) landed; load-aware evasion and per-enemy distance not landed yet (`run.close` still in `combat.json`/`areas.json` hud). No deps to bootstrap (data pack + csproj built only in Step V6).
**Status:** Success

### 20261129 15:23 - Step 0: Worktree, rebase, baselines
**Action:** EfSim rebuilt Release in the EF `main` checkout (`dotnet build -c Release tools/EfSim/EfSim.csproj`; EF `main` at `dbda6bd`, code = `4d6f164`; the old bin predated `4d6f164`). From `<work-root>` on base `bf7f3c4`: `dotnet run -c Release --no-build --project <EF>/tools/EfSim -- run . --runs 4000 --digest --tally` → scratch `ne-x-base-run.txt`; `… -- lint .` → scratch `ne-x-base-lint.txt`. No rebase needed: worktree was branched from current `master`.
**Result:** run exit 0, 284 lines, 74 `digest runs[` lines, `ef-sim night_expeditions: all checks passed`. lint exit 0, `lint night_expeditions: 0 error(s), 31 warning(s)` (pre-existing: quote-wrapped rumour lines, ja/zh miss_0 placeholders). V0: both files > 0. Scratch files live outside the repo (session scratchpad).
**Status:** Success

### 20261129 15:25 - Step 1: run.no_escape
**Action:** `ExpeditionFramework/combat.json` `kits.fighting.interactions`: `"when": "!run.no_escape"` added to `smoke_run` (after `group`/`in`, with the rationale comment: another pack's area sets it, NE never does; var not status because a status can't take a kit's action away and a var switches around one fight) and to `flee` (same position).
**Result:** `git diff --stat`: combat.json +5. `lint .` output byte-identical to baseline (`diff` empty). Sim digest check (V1/V2) deferred to one full run after Step 3 — each run is ~4.5 min and steps 1–3 are independent; a digest change would be bisected per step.
**Status:** Success

### 20261129 15:29 - Step 2: night_base
**Action:** `ExpeditionFramework/areas.json` `templates`: new `night_base` (plan's comment, then `hidden_when`, `ambience`, `player`, `groups`, `luck`, `texts`, `packing`) inserted before `night_area`; `night_area` now starts `"extends": "night_base"` then `entrance`, `kits`, `layout`, `intel_max` (+ comment), `intel` (+ comments), `hud`. Moved by a byte-level line cut/paste (Python, CRLF kept), not retyped; the only changed moved line is `packing`'s closing `},` → `}` (now the template's last key).
**Result:** diff +20/-13; diff `-`/`+` pairs show the seven keys' lines unchanged. `lint .` byte-identical to baseline. No pack in `Modding/` patches `templates.night_area` keys (grep empty), so nothing else targets the moved keys. Digest check with Step 3 (see Step 1 note).
**Status:** Success

### 20261129 15:31 - Step 3: ready_up
**Action:** `ExpeditionFramework/kit.json`: new top-level `"effects"` section before `"interactions"` with the plan's comment and `"ready_up": [ … ]` holding the three `kits.night.on.run_start` entries (the `carried(#weapon+in_hand) == 0 → equip` if, the `ne_hands_hint` say, the `for_items` load block), cut by byte-level line move (CRLF kept) and dedented 4 spaces to sit at effect depth; in `run_start` they are replaced at the same (last) position by `{ "ready_up": {} }`. `kit.json` holds `effects` fine (no `rules.json` fallback needed).
**Result:** diff +27/-18; a sorted `-`/`+` line comparison shows the moved lines identical apart from indentation. `lint .` byte-identical to baseline.
Combined digest check for Steps 1–3 (V1/V2/V4): `run . --runs 4000 --digest --tally` → scratch `ne-x-new-run.txt`: exit 0, `ef-sim night_expeditions: all checks passed`, 74 `digest runs[` lines, `diff` against baseline digests empty, and the whole output file `cmp`-identical to the baseline. `python tools/matched.py sim.json ne-x-new-run.txt`: exit 0, `matched pairs: 20 … gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS`.
Functional check for SC1 (beyond the plan): scratch copy of the pack (session scratchpad, deleted after), sim.json cut to one Sump row (300 runs) with `expect.offered: ["flee","shoot"]`: control run passes; with `"no_escape": 1` added to `ne_sump` `vars` it fails with `FAIL never offered: flee`. So the `when` hides `flee` while `run.no_escape` is 1.
**Status:** Success

### 20261129 15:32 - Step 4: docs/extending.md
**Action:** "Which way in" row `Add a place of your own … | Your own area on the night_base template. [Below](#an-area-of-your-own)`. New `## An area of your own` after "A new destination" (before "## Text"): example area on `night_expeditions:night_base`; kits (`fighting`, `consumables`, your own; not `night`); `night_expeditions:ready_up` from `run_start`, `use` of `night_expeditions:heal`/`reload`; `run.no_escape`; shared effects `find_credits` (`amount`, `deeper: 0`), `fight_now`, `alarm`, `hurt`, `start_bleeding`, `val.night_expeditions.NAME`; `run.boss_fight`/`{area}_jackpot`/`run.jackpot` vs paying in the `fight`'s `won`; keep `game.maimed` in an own `hidden_when`; text keys in own `Localization` with EF 1.2.0 (`<id>_down_0`/`_1`, `<id>_look`, `my_mod:` hit/miss); `--with` lint and run commands. Corrections: § Adding an enemy (EF 1.2.0 parenthetical after `"my_mod:my_smuggler_hit"`), § A new destination `{area}_*` keys (EF 1.2.0 looks them up in your pack's Localization), § Checking it (`--with` replaces the `--mod` claim, command switched to `--with ../NightExpeditions`).
**Result:** V7 counts: `^## An area of your own` 1, `night_base` 6, `ready_up` 1, `run.no_escape` 1, `--with` 4. Each claim checked against the data: `find_credits` params `amount`/`deeper` (rules.json), `fight_now` (rules.json), `{self}_down` with 2 variants and `{target}_look` (combat.json, rules.json `describe_foes`), boss win path (combat.json `combat_end`), `won` on `fight` (EF docs/combat.md), default HUD without `hud` (EF docs/areas.md § HUD), include-level `requires` (EF docs/packs.md § Include). No other NE doc mentions `night_area` (grep), so nothing else is stale.
**Status:** Success

### 20261129 15:33 - Post-execution verification
**Action:** Full suite on the final tree (data final at Step 3; Step 4 is docs only, which no check reads).
**Result:**
- V0 ✓ baselines `ne-x-base-run.txt` (284 lines), `ne-x-base-lint.txt` (32 lines), on base `bf7f3c4`.
- V1 ✓ exit 0, `ef-sim night_expeditions: all checks passed`.
- V2 ✓ `digest runs[` lines identical (74/74); whole run output byte-identical.
- V3 ✓ lint byte-identical: `lint night_expeditions: 0 error(s), 31 warning(s)` before and after.
- V4 ✓ `matched.py` exit 0, gate +3.56 pp PASS.
- V5 ✓ `rumour_keys.py` exit 0 (`missing: 0 … placeholder mismatches: 0`); `zoh_members.py <Modding>/ZohFramework` exit 0 (`problems: 0`).
- V6 ✓ `dotnet build NightExpeditions.csproj -c Release` with `GameManaged`/`ZohApi`/`ZohApi2` absolute and scratch `InstallDir`: `0 個警告 0 個錯誤`.
- V7 ✓ counts 1/6/1/1/4. V8 ✓ combat.json 2, areas.json 1+1, kit.json 1+1. V9 ✓ `diff --name-only master...HEAD`: the 4 Key Files + this log.
- J1 ✓ re-read "An area of your own" as an add-on author: example, kits, readying, no-escape, effects, rewards, hidden_when, HUD, text, requires, checking; all claims traced to data or EF docs (Step 4).
- `master` still at `bf7f3c4` (no rebase needed). Cleanup: worktree `bin/`, `obj/` and scratch `ne-x-install` removed; `git status --short --ignored` empty. Scratch `ne-x-*.txt` logs remain in the session scratchpad (outside the repo).
**Status:** Success

## Deviations

- Digest check (V1/V2) run once after Steps 1–3 instead of per step: each run is ~4.5 min and the three data steps are independent; the combined result was byte-identical, so no bisect was needed. Lint (V3) ran after each step.
- § Checking it: the `--mod night_expeditions` command line was replaced by the `--with ../NightExpeditions` one (plan said "add the `--with` command"); the prose still explains `--mod`. One command block reads clearer than two alternatives.
- New section adds three points the plan didn't list, all facts an author of an `night_base` area hits: no HUD on `night_base` (EF default shows), include-level `"requires": ["night_expeditions"]`, NE as prerequisite.
- Step 4's log entry was committed in the Step 3 commit (`0bcdb0e`, log written for both before the commit); the docs change went in its own commit `8793e78`.
- EfSim rebuilt in the EF `main` checkout before baselines (its bin predated EF `4d6f164`); baseline and new runs used the same build.

## Issues Encountered

- A first EfSim build to a scratch `-o` folder can't run: `ef-sim` finds the framework five folders above its dll (`framework not found`). Built in place in EF `main` instead; scratch build removed.

## Data Gathered

- SC1 functional check: with `run.no_escape` at 1 (Sump `vars`, scratch copy), ef-sim reports `FAIL never offered: flee` over 300 runs; control passes.

## User Interventions

(none)
