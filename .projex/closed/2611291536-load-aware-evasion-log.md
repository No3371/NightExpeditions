# Execution Log: Load-aware evasion

> **Status:** Complete
> **Started:** 20261129 16:45
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611291536-load-aware-evasion-plan.md
> **Parent:** 2611291536-load-aware-evasion-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611291536-load-aware-evasion

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611291536-load-aware-evasion-plan.md

WARN  Plan is not committed to branch 'master' - commit the plan before proceeding
WARN  Working tree has 4 uncommitted change(s)

PRE-CHECK PASSED
```

Resolved: plan committed to `master` (`7022619`), status → In Progress (`d8dd486`). The other 3 are other work's untracked files (two `.projex` imagine docs, `workshop/description - 複製.bbcode`), left alone. Base `18e1cf9` + the two plan commits: the plan's anchors hold.

Upstream: EF `2611291536-carried-load-reads-plan.md` executed on EF branch `projex/2611291536-carried-load-reads` (Steps 1–7 complete, `278f482`). `$sim` = that worktree's `tools/EfSim/bin/Release/net8.0/ef-sim.dll`.

## Steps

### 20261129 16:45 - Step 1: Worktree, ef-sim, base outputs
**Action:** `projex-worktree.ps1 <repo-root> projex/2611291536-load-aware-evasion master` → `.projexwt/2611291536-load-aware-evasion`. `ef-sim` already built in the EF worktree (EF Step 7). `dotnet $sim run <repo-root> --runs 4000 --digest --tally` → scratch `ne-base.txt`; `dotnet $sim lint <repo-root>` → `ne-base-lint.txt`; `^ne_` lines → `ref-table.txt`, `^digest runs` lines → `ref-digest.txt`.
**Result:** run exit 0, `ef-sim night_expeditions: all checks passed`; `ref-table.txt` 74 lines, `ref-digest.txt` 74 lines; lint `night_expeditions: 0 error(s), 31 warning(s)`. 289 s.
**Status:** Success

### 20261129 16:52 - Step 2: The load values and the three DCs
**Action:** `ExpeditionFramework/rules.json` `values`: `load_cells` (`run.hands_cells + run.bag_space`) and `load` (`val.load_cells <= 0 ? 0 : val.load_cells < 40 ? -1 : val.load_cells < 80 ? 0 : val.load_cells < 100 ? 1 : 2`) with the plan's comments, after `heavy_bag`; `home_dc` comment "with a usual load" and `+ val.load`; `sneak_dc` `+ val.load`; comment line above `flee_dc` and `+ val.load`. `fall_back_dc` unchanged.
**Result:** V7 (rules.json part): 5 lines — `rules.json:61` load_cells, `:70` load, `:73` home_dc, `:81` sneak_dc, `:89` flee_dc. Lint of the worktree (with Steps 3–4 edits also present): `0 error(s), 31 warning(s)`.
**Status:** Success

### 20261129 16:55 - Step 3: Patrol hide, Commissary comment, tally line
**Action:** `ExpeditionFramework/events.json`: patrol `wait` DC → `(game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8) + val.load` with the plan's two-line comment; `commissary_watch` comment extended ("with a usual load", "Both carry the load's cost through sneak_dc and home_dc"). `ExpeditionFramework/kit.json` `kits.night.on.run_start`: `,` after `{ "ready_up": {} }` and the commented `{ "set": { "var": "run.load_cost", "value": "val.load" } }` — in the night kit, not inside the shared `ready_up` effect.
**Result:** diff exactly the plan's. V7 events.json line `events.json:660` (`: 8) + val.load"`). Lint `0 error(s), 31 warning(s)`. V5 (tally) runs at Step 7.
**Status:** Success

### 20261129 16:58 - Step 4: HUD and text
**Action:** `ExpeditionFramework/areas.json` `night_area.hud`: two lines after `ne_status_kit`, before the separator — `val.load < 0` → `ne_status_load_light` (`good`), `val.load > 0` → `ne_status_load_heavy` (`bad`), each with arg `val.load_cells`. `Localization/{en,ja,zh}.csv`: the plan's two lines inserted after line 20 (`ne_status_kit`), byte-preserving (CRLF, no BOM, as the files are) via a scratch Python script.
**Result:** V6: each CSV 1213 lines; per-line key and `{n}` comparison shows 3 mismatches, all pre-existing on master (line 1 is each file's own `#` header comment; `ne_enemy_knifer_miss_0` and `ne_enemy_slag_bot_miss_0` have `{0}` in ja/zh but not en) — none from the new lines. New ja/zh lines: no ASCII `,` after the key. Native reading of ja/zh is J2 (user). Lint `0 error(s), 31 warning(s)` (keys resolve).
**Status:** Success

### 20261129 17:05 - Step 5: sim kits, rows, tally
**Action:** `sim.json` edited by a scratch Python script working line by line (CRLF and layout kept): `"bag_space": 54,` after `"credits"` in all 12 kits; each of the 10 `gun` items gets `"cells": 10, "reach": 4, "breadth": 3` (firepower 20/40: `handmade`, `random0–2`, `hm-dose`) or `"cells": 17, "reach": 7, "breadth": 3` (65/85: `smg`, `smg-5med`, `smg-nomed`, `shotgun`, `smg-dose`); new kits after `smg-dose` — `light` (handmade items, 18), `heavy` (shotgun items, 72), `laden` (shotgun items, 102), `smg-large` (smg items, 72), credits 60; rows 74–81 appended as the plan lists; `tally` += `"load_cost"`. Twins checked before editing: rows 3, 42, 44, 9, 19, 71, 72 are the plan's area/kit/bot/seed (999, 1092, 1091, 1092, 1091, 3001, 3002).
**Result:** diff +72/−12 (12 bag_space, 10 gun lines, 40 kit lines, 8 rows, tally, one comma). V4: every kit has `bag_space`; 14 `gun` items (10 old + 4 new), cells all in {10, 17}; `len(runs) == 82`; `tally[-1] == "load_cost"` (18 names). Computed loads: every old kit 59–76 cells → 0 (`knife` 59, `pack_baton` 60, `random0` 64, handmade-class 69, smg/shotgun-class 76); `light` 33 → −1, `heavy` 94 → +1, `laden` 124 → +2, `smg-large` 94 → +1. V2, V3, V5 at Step 7.
**Status:** Success

### 20261129 17:35 - Step 6: Docs
**Action:** Ran V2 (full sim, see Step 7) first, from HEAD `2c63f2f` (Step 5 commit), for the balance numbers. Then: `docs/rules.md` **Load:** bullet after **Minimum kit:**, **Heading home** "plus or minus your load", **Running away** "Your load moves it too (see **Load** above)." `docs/balance.md`: kit-note sentence, placed after the kit list rather than right after the "…plus bandages:" line (that line ends in a colon that opens the list); new final `## Carried load` section — tiers, the twin design, a table of rows 74–79 with twins, a Commissary table (80, 81: spotted, fought, security / run, lower / run, with twins 71, 72), bullets: per-step cost, light helps a weak gun most (32.7 → 29.2), heavy is a cost not a wall (laden greedy 35.6 vs 32.4), Commissary seen more (0.25 → 0.31, 0.46 → 0.52), sim doesn't model what fits in a small bag, neutrality (74/74). `docs/testing.md`: gun size facts + `bag_space` 54 sentence; older-`ef-sim` sentence after the weights sentence; rows-table row `74–81`; tally "seventeen" → "eighteen" and `load_cost` appended (the list's "and two for the Commissary" became ", two for … , and `load_cost` …" so the list still reads). `docs/commissary.md` hide "plus your load", bolt "(your load counts)". `docs/reputation.md` patrol "moves each by -1 to +2". `docs/extending.md` "Where the numbers live" first row. `README.md` § Before you go "Pack light to run light." bullet. CRLF kept everywhere.
**Result:** V9: `load` counts README 3, balance 5, commissary 2, extending 12, reputation 1, rules 7, testing 7 (each ≥ 1); `docs/balance.md:179:## Carried load`; no `seventeen` in testing.md. No stale row counts elsewhere (grep `74 rows|0–73|74/74|73 rows`: only the new section). 7 files +69/−12.
**Status:** Success

### 20261129 17:50 - Step 7: Prove, build
**Action:** V2 `dotnet $sim run <work-root> --runs 4000 --digest --tally` at `2c63f2f` (Step 5; Steps 6 changed only docs — `git diff --stat 2c63f2f..HEAD`: `.projex` log, README, 6 docs). Then `master` had moved (`25ded71` fix(areas): name night_base text keys with their pack — `areas.json` template texts + `docs/extending.md`; `4cb0d91` its patch doc): merged `master` into the branch (`git merge --no-edit master` → `7fdd60e`, auto-merged, no conflicts) and re-ran everything on the merged HEAD, plus a fresh base run on the moved `master` (`4cb0d91`).
**Result:**
- V1 lint: `0 error(s), 31 warning(s)`; sorted WARN lines identical to base (0 differences), before and after the merge.
- V2 run: `ef-sim night_expeditions: all checks passed` (packing 6 cases / loot 5 cases, 0 failed). Rows 74–81 equal Appendix A exactly — 74 48.1 / 7.4 / 92.6; 75 4.6 / 29.2 / 70.8; 76 7.4 / 53.7 / 46.3; 77 39.5 / 19.4 / 80.6; 78 55.6 / 34.9 / 65.1; 79 56.9 / 35.6 / 64.4; 80 0.0 / 0.0 / 100.0; 81 99.1 / 0.6 / 99.4; Commissary spotted / fought 80 0.31 / 0.14, 81 0.52 / 0.52.
- V3 `matched.py`: `existing table rows identical: 74/74`, `existing digest lines identical: 74/74`, `gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS`, exit 0 (before and after the merge).
- Merge re-check: base run on moved `master` byte-identical to the first base (SHA-256), branch run after the merge byte-identical to the first branch run — the night_base text fix is sim-neutral and doesn't touch the load.
- V4: see Step 5 (all true).
- V5 tally `load_cost`: `0.00` on every row 0–73; `-1.00` rows 74–76; `1.00` rows 77, 78, 80, 81; `2.00` row 79.
- V6: see Step 4.
- V7: 6 lines (rules.json 5, events.json 1).
- V8: the 7 expected code lines (rules.json `home_dc` :73, `sneak_dc` :81, `flee_dc` :89; events.json patrol `wait` :660; kit.json `run.load_cost` :289; areas.json HUD `when`s :280, :281) plus 3 comment lines the plan itself writes (rules.json :88 above `flee_dc`, events.json :146 Commissary comment, :658 patrol comment). None in `combat.json` / `consumables.json`, none on bribe / smokes / talk_down / bait / fall_back.
- V9: see Step 6.
- V10: `rumour_keys.py` exit 0 (missing 0, never said 0, mismatches 0); `zoh_members.py <Zoh master>` exit 0 (problems 0).
- V11: `NightExpeditions.csproj` Release plain and `-p:SelfTests=true`: `0 個錯誤`, exit 0 both (scratch `InstallDir`), after the merge.
- V12: `ef-sim` built from a `git archive` of EF `main` `7e2fe9c` (no carried-load reads) in scratch: `lint night_expeditions: 0 error(s), 31 warning(s)`, same 31 warnings — the pack loads on an older EF (`run.hands_cells` / `run.bag_space` read 0 there: no cost, no HUD line).
- Spec compliance (C1–C8): all met. J1 (in-game numbers), J2 (ja/zh read natively), J3 (play feel) are the user's.
- Quality review: diff vs `master` is the plan's 15 files; comments are present tense, name rejected alternatives (fill vs size, a slope vs steps, −1 at 0 cells), no projex references.
- Digests: no existing digest line changed (74/74); 8 new lines for rows 74–81 (see Data Gathered).
**Status:** Success

### 20261129 17:55 - Completion: cleanup
**Action:** Removed the ignored build output in this worktree (`bin/`, `obj/`) and, now that the sims are done, in the EF worktree (logged there). Scratch files (sim outputs, the old-EF `ef-sim` build, scripts) are outside both repos.
**Result:** `git status --short --ignored` empty in both worktrees.
**Status:** Success

## Deviations

- Per-step commits instead of the plan's single Step 7 commit (execute-projex commits each step with its log entry); the plan's subject `feat(evasion): carried load moves flee, sneak, hide and home DCs` is left for the squash close.
- `balance.md` kit-note sentence placed after the kit list, not between the "…plus bandages:" line and its list.
- `testing.md` tally list: "and two for the Commissary job" → ", two for the Commissary job …, and `load_cost` …" so the appended item reads as part of the list.
- `master` moved mid-execution (`25ded71`, `4cb0d91`): merged into the branch (`7fdd60e`) and every check re-run; results unchanged.
- V8 shows 10 lines, not 7: the 3 extra are comment lines the plan's own text contains.

## Issues Encountered

## Data Gathered

New digest lines (`--runs 4000`, ef-sim from EF branch `projex/2611291536-carried-load-reads`):

```
digest runs[74] ne_sump light careful 59019062fb7cc79c4b9c23fb356b86636462ffe2699c9d03ac57bf4f58b9995d
digest runs[75] ne_foundry light careful caebb01b71e207b636fb3e41fe024ef0b79ca4bb4581521c56328dd9bd751805
digest runs[76] ne_foundry light greedy 63d0af741672e95e249ef66bb34f6cacb3e6ff424e8540eaee1f35ba5b24d68c
digest runs[77] ne_foundry heavy careful a3a86e0e3e4613bfbd5a9cb1bcdaf9476540b0ec58d23d9133bee550c8c583e9
digest runs[78] ne_foundry heavy greedy f025f91093aa94567ed93e43aec2adc945d61f6d1a6bef48b87e546a0222367f
digest runs[79] ne_foundry laden greedy 2a26cf3c9e54dab7b1f7e856af3aa741011991571d14f95595318ac6e4836bf3
digest runs[80] ne_commissary smg-large lifter 94df52df0bd8a7bc49b467619b468052efd4c59f49c41f36d2a41196fba1f099
digest runs[81] ne_commissary smg-large greedy 950b09f82183a7aa00e8a98aac0b5ba83084d451c5e5637b8bdceb676927b5fb
```

Commissary rows, extra tally: 80 fights 0.15, items 5.78, credits 1.85 (twin 71: 0.12, 5.76, 1.51); 81 fights 0.95, items 9.98, credits 18.59 (twin 72: 0.80, 9.82, 15.83). Security / lower per run from spotted and fought: 80 -0.34 / -1.00; 81 -0.78 / -1.82.

Release requirement: NE needs EF ≥ the squash of `2611291536-carried-load-reads` for the load to count in game and for `sim.json` (`bag_space`) to parse in `ef-sim`; on an older EF the pack still loads and the load costs nothing (V12).

## User Interventions
