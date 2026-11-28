# Execution Log: branch-bosses

> **Status:** Complete
> **Started:** 20261129 (session)
> **Repo Root:** NightExpeditions (main checkout)
> **Plan File:** .projex/2611290020-branch-bosses-plan.md
> **Parent:** 2611290020-branch-bosses-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611290020-branch-bosses

## Pre-Check Results

```
PASS  Plan is committed (3d00d5b feat(passages): side passages that seal you in to a hidden boss)
WARN  Working tree has 3 uncommitted change(s)
PRE-CHECK PASSED
```

WARN: 3 untracked files on the main checkout unrelated to this plan (two `ne-content-expansion` imagine docs, a workshop bbcode copy); left alone. Worktree mode, so base checkout untouched.

## Steps

### [20261129] - Init
**Action:** `projex-worktree` → branch `projex/2611290020-branch-bosses` from `master` `3d00d5b`. Plan status Ready → In Progress, committed in the worktree (not on base: orchestrator rule, no commits on the main checkout).
**Result:** Worktree created. Re-check: `sim.json` delver rows are indices 58 / 59 / 60 (row 57 is `coder`, keypad); `tools/matched.py` EXCLUDED = {59}; branch pools empty in all three areas; `branch_toll` event present (`events.json`), `{role.boss}_paid` in `rules.json`. Current State matches the plan apart from the row indices.
**Status:** Success

### [20261129] - Step 1: Texts
**Action:** Extracted the three `en.csv` / `jp.csv` / `zh.csv` code blocks from the plan verbatim (script, no retyping) and appended them to `Localization/{en,jp,zh}.csv` with the files' CRLF endings (files have no BOM; all end in CRLF). Checked none of the 72 keys existed already.
**Result:** 72 lines appended per language (1014 → 1086 lines). Key columns identical across the three files. V1 prints `[15, 15, 15, 9, 9, 9]`, exit 0.
**Status:** Success

### [20261129] - Step 2: Enemy definitions
**Action:** `ExpeditionFramework/enemies.json`: added `ne_enemy_wrecker_chief` + `ne_enemy_scav_chief` after `ne_enemy_sluice_boss`, `ne_enemy_ringleader` + `ne_enemy_sergeant` after `ne_enemy_drone_swarm`, `ne_enemy_scrap_boss` + `ne_enemy_heavy_slag_bot` after `ne_enemy_slag_leader`, in the neighbours' expanded multi-line format. Numbers, tags, behaviours, attacks, drops and weak points per the plan's table (leaders own hit/miss keys; elites copy the regular's two attacks whole, heavy slag bot incl. `sound` and its comment; heavy slag bot weak point copies the drone swarm's `ne_weak_scan_kept` say + `weak_hit { lost: 2 }`). Each has a JSONC comment saying what it is, which pool reaches it, and why no `_rumor`; the sergeant's names the rejected `enforcer` tag and its cost.
**Result:** 29 enemies now (was 23). ef-sim built from EF `9ff6527` (`git archive` snapshot in the session scratchpad; stale `bin/obj` from an earlier run removed first; snapshot file list = `git ls-tree 9ff6527` exactly). V2 `ef-sim lint <work-root>`: exit 0, `0 error(s), 34 warning(s)`. Base has 31 locale warnings; the 3 new are `ne_enemy_{wrecker_chief,ringleader,scrap_boss}_toll is wrapped in quotes, which the game removes` — the same warning every `rumour_*` speech line already gets, i.e. the case Step 1's rationale names (en `_toll` written exactly like the rumour lines, so the loader treats both alike). Kept as planned; see Issues.
**Status:** Success

### [20261129] - Step 3: Pools and the trappers switch
**Action:** `ExpeditionFramework/areas.json`: `ne_sump` pools `branch_trappers: [ne_enemy_wrecker_chief]`, `branch_elites: [ne_enemy_scav_chief]`; `ne_annex` `[ne_enemy_ringleader]` / `[ne_enemy_sergeant]`; `ne_foundry` `[ne_enemy_scrap_boss]` / `[ne_enemy_heavy_slag_bot]`. `"branch_trappers": 50` added to the three areas' `vars`, with the plan's comment above the Sump `vars`. The Sump pool comment's last sentence ("No area sets branch_trappers in vars yet ...") was now false; dropped, its warning moved into the new vars comment ("Needs a leader in pools.branch_trappers, or a lure would promise a crew that is not there"). `bosses` pools untouched.
**Result:** V2 lint: exit 0, `0 error(s), 34 warning(s)`, output identical to after Step 2. V3/V4 need Step 4's bot rules and `expect.offered` (an offered id the bot has no rule for is what branch-routes kept out), so they run in Step 4.
**Status:** Success

### [20261129] - Step 4: Sim, docs and re-measure
**Action:** `sim.json`: bot `delver` gets the two toll rules (pay or hand over at half health or less, else fight) before its first `val.scene.event` rule (now rule indices 13, 14; `side_passage` moves 22 → 24); `expect.offered` + `toll_pay`, `toll_hand`, `toll_fight`. Ran V3 (`--runs 2000 --digest --tally`) and a `--runs 4000` re-measure, both with ef-sim from EF `9ff6527`. Docs: `side-passages.md` (lure share 50, "Who waits at the end" table of the six with numbers, weak point/tool/effect, sizes, elites, sergeant not an enforcer; stale "no area sets branch_trappers yet" bullet replaced; measured share and Testing line re-measured), `extending.md` (two pool-table rows, a bullet for the two pools' keys with the `pools.branch_elites` patch line), `balance.md` (re-measured at 4000), `README.md` 23 → 29 enemies, and `testing.md` (see Deviations).
**Result:**
- V3: exit 0, no `FAIL`, no missing text; toll ids offered (no unmet `expect.offered`). Row indices confirmed from digest lines: `runs[57]` coder, `runs[58..60]` delver Sump / Annex / Foundry.
- V4 (rows 58–60, 2000 runs): `branch_new_boss [0.81, 0.78, 0.81]`, `branch_trap [0.51, 0.49, 0.5]`, `branch_paid [0.02, 0.11, 0.09]`, exit 0.
- V5: `tools/matched.py sim.json run.txt` exit 0 (`matched pairs: 20, excluded Annex rows: 1`, gate `+3.83 pp` at 2000, `+3.91 pp` at 4000, bar +3.0: PASS); `tools/rumour_keys.py` exit 0 (`43 cards + 15 lead-ins ..., missing: 0, never said: 0, story mismatches: 0`).
- V6: `2`, `True`.
- V7: `WARN.*delver` is not empty, but never was: master prints `bots.delver[3,4,8,9,14,16,20]` (prior branch-routes run), this branch the same rules shifted by two (`[3,4,8,9,16,18,22]`). No warning for `delver[13]`, `[14]` (toll rules) or `[24]` (`side_passage`): every new rule fires. See Deviations.
- 4000 runs (rows 58–60, KO / cleared): Sump 7.4 / 90.7 (was 11.1 / 89.1), Annex 65.4 / 25.9 (was 78.0 / 22.9), Foundry 76.7 / 16.6 (was 81.8 / 19.1); `branch_new_boss` 0.81 / 0.79 / 0.80, `branch_trap` 0.50 / 0.49 / 0.49, `branch_paid` 0.02 / 0.11 / 0.09. Offer share over the 16 baseline gun-kit rows 12.4% (10–14%; 12.25% at 2000). Every baseline row's numbers moved by sampling noise (largest 2.5 pp; the lure die now drawn on each noticed offer shifts every row's dice stream), so the balance table, knife line, weak-kit range and matched section were re-written from the 4000 run (matched: Annex KO 43.1 / Foundry 47.0, plain 36.0 / 40.9, Foundry more in 19 of 20 pairs, the exception `pack_baton` pushing even at 60.4).
- NE Release build from the worktree (`-p:GameManaged`, `-p:ZohApi`, `-p:InstallDir=<scratch>`): 0 warnings, 0 errors; installed into scratch only, nothing under `Mods/` newer than the run.
**Status:** Success

### [20261129] - Completion: full verification and review
**Action:** Re-ran nothing new (V1–V7, lint, matched, rumour keys, Release build all on the final content; only a doc wording change follows). Spec check against C1–C5; quality review of the diff `master..projex/2611290020-branch-bosses`.
**Result:**
- C1 ✓ six enemies tagged `boss`, `read_boss` + `weak_point` (V2 lint clean, V3 fights run). C2 ✓ pools filled, `bosses` pools untouched, `branch_trappers: 50` ×3; `rumour_keys.py` unchanged result. C3 ✓ V1. C4 ✓ V3, V4 (rows 58–60), V5, V7 (on intent). C5 ✓ V6.
- Review finding: the plan's "numbers sit inside each area's existing boss range" is not exact — heavy slag bot hp 30 (Foundry bosses 22–28), scrap boss / heavy slag bot defense 13 (Foundry bosses 14), and 1d8 damage on the Sump pair (Sump bosses 1d6 / 2d3). Numbers kept as planned; the `side-passages.md` "Sizes" bullet says "about the size of its area's night bosses" instead of claiming the range.
- Observation, not acted on: in rows 59/60 `branch_paid` (≈0.11 / 0.09) exceeds the share that is neither KO nor clear (8.7% / 6.7%), so about 2% of deeper nights pay and are still knocked out or counted cleared — likely the ordinary walk-home risk at the half health the bot pays at. Branch-routes behaviour, not this plan's.
- Cleanup: worktree `bin/` and `obj/` (Release build output) removed; scratch installs and sim outputs are in the session scratchpad, outside the repo.
**Status:** Success

## Deviations

- Row indices: plan cites pinned rows 57–59; on current master they are 58 / 59 / 60. V4 run with `runs[58..60]`, docs say `58–60`.
- Plan status In Progress committed on the ephemeral branch, not on base (orchestrator hard rule: never commit on the main checkout).
- V4 run on `runs[58]`, `runs[59]`, `runs[60]` instead of the plan's `57–59` (row 57 is the keypad `coder` row); `balance.md` already said `58–60`.
- V7 expected "no output"; on master the same command already prints seven `delver` warnings for copied `greedy` rules that never fire in the pinned rows (documented in `testing.md`). Checked the intent instead: no warning for the three rules that must fire (toll rules 13, 14; `side_passage` 24).
- `docs/testing.md` edited though not in the plan's file list: its `delver` entry ("one rule more", "only `bots.delver[22]` has to fire") and tally note ("the last three read 0 ... while the pools are empty") became false with this plan.
- `docs/side-passages.md`: besides the plan's section, the lure sentence now names the share (50) and the Testing paragraph's "about four nights in five" was re-measured (two in three to three in four, paid off on about one deeper night in ten).

## Issues Encountered

- en `_toll` quotes: lint says the game strips a value's wrapping quotes, so in English the three leaders' demands show without quote marks while jp 「」 / zh “” keep theirs. That is how every `rumour_*` speech line already reads; the plan's rule was to match those byte for byte, which they do. Showing the marks would need `"""text"""` (lint's hint), for the rumour lines too — left for the user.

## Data Gathered

## User Interventions
