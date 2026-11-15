# Execution Log: melee-model

> **Status:** Complete
> **Started:** 20261115 14:00
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditionsReborn
> **Plan File:** .projex/2611151326-melee-model-plan.md
> **Parent:** 2611151326-melee-model-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditionsReborn/.projexwt/2611151326-melee-model

## Pre-Check Results
PASS  Plan is committed (0117223 projex(plan): add melee-model)
WARN  Working tree has 5 uncommitted change(s)  (the 5 untracked idea docs, left alone)
PRE-CHECK PASSED

## Steps

### [20261115 14:00] - Step 0: Worktree and preflight
**Action:** Plan status set to In Progress and committed on master (8b06225). Worktree created on `projex/2611151326-melee-model` from master at `.projexwt/2611151326-melee-model`. Checked master HEAD (0117223 plan-add commit, a `.projex`-only commit after 09b1600), `git diff --quiet 09b1600 -- ExpeditionFramework sim.json README.md tools`, EF HEAD/status, saved main status to the scratch exec folder.
**Result:** `base-ok`; EF HEAD `492d5cc`, `git status --porcelain` empty; main status before = the 5 untracked `.projex/2611120214-*` / `2611120240-*` docs. No bootstrap needed (JSON/Markdown data pack; no deps).
**Status:** Success

### [20261115 14:10] - Step 1: Model values, curated items, melee and equip wiring
**Action:** Copied `rules.json`, `combat.json`, `kit.json` from `<dryrun>/new/NightExpeditionsReborn/` into the worktree; `git diff --stat`; sha256 check; `lint --strict` via EfSim (`--no-build`).
**Result:** stat `combat.json 6`, `kit.json 2`, `rules.json 15`, 3 files, 17 insertions, 6 deletions (as planned). Hashes: rules `19986206…e5c6`, combat `2fe67f17…91d5`, kit `52c8a76b…c738` all equal the plan. `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`, exit 0. Done by the executor directly (no do-projex).
**Status:** Success

### [20261115 14:15] - Step 2: Sim kits carry measured facts
**Action:** Copied `sim.json` from the dry run; stat and sha256.
**Result:** `sim.json | 18`, 9 insertions, 9 deletions; sha256 `b45bbb9b…1ccb` equals plan. Deviation (message only): the plan's `Projex:` trailer value `2611151326-melee-model-plan.md` is rejected by commit-msg-lint (`trailer-format`: must be the filename minus `-{type}.md`), so all code commits use `Projex: 2611151326-melee-model`; `Co-Authored-By` names Claude Sonnet 5.5 per the handoff (plan said Opus 5.5).
**Status:** Success

### [20261115 14:20] - Step 3: README design section and measured numbers
**Action:** Copied `README.md` from the dry run; stat, sha256, read the new `## Melee weapons` section against the formulas in `rules.json` (J1).
**Result:** `README.md | 94` (77 insertions, 17 deletions); sha256 `47004337…21e6` equals plan. J1: the four values, `ne_*` rules, tie rule, 13-weapon table and the curated reasons match `rules.json` formulas and the plan's fit table.
**Status:** Success

### [20261115 14:50] - Step 4: Gates, comparison with the dry run, sign-off sheet
**Action:** Ran V1-V11 on the committed worktree, sims strictly one at a time, EfSim `--no-build` from EF `492d5cc`. Evidence in the scratch `melee/exec/` folder (`run-2000.txt`, `run-4000.txt`, `matched-*.txt`, `probe.txt`, `probe2.txt`).
**Result:**
- V1 5 file hashes equal plan. V2 `git diff --name-only 09b1600..HEAD -- . ':(exclude).projex'` = exactly the 5 files. V3 lint 0/0, exit 0.
- V4 2000 runs: exit 0, `all checks passed`, sha256 `8c9959f8…49f8` = dry run. V5 4000 runs: exit 0, `all checks passed`, sha256 `a23b3e97…40cf` = dry run.
- V6 `gate: … +3.65 pp, bar +3.0: PASS`, sha256 `922e47ff…973e` = dry run. V7 `+3.69 pp … PASS`, sha256 `bd622254…2316` = dry run.
- V8 identical rows `[4, 12, 28, 29, 30, 49, 50, 51]` at both counts; rows moving > 3.0 pp: `[10, 13, 20]` (2000), `[10, 20]` (4000), as planned.
- V9 probe sha256 `a29488d7…0b20` = dry run. V10 probe2 sha256 `3bb016f6…f0e5` = dry run. Probe copies deleted afterwards.
- V11 main `git status --porcelain` equals the saved before-list (5 `??` idea docs), no output from diff. Worktree clean.
- No number differs from § Expected Results, so the sheet below carries the planned numbers as measured.
**Status:** Success

## Deviations
- Commit trailer: plan text says `Projex: 2611151326-melee-model-plan.md`; commit-msg-lint rejects it (`trailer-format`), so code commits use `Projex: 2611151326-melee-model`. Message co-author line is Claude Sonnet 5.5 (handoff) instead of Opus 5.5 (plan text).
- Step 1-3 commits also carry the log entry (spec: log and step in one atomic commit); the plan showed code-only paths.
- No do-projex or verify-projex sub-subagents: the steps are hash-checked file copies, verified by sha256 and the V-suite directly.
- None otherwise; no dry-run output differs.

## Issues Encountered
- The 4000-run sim and one compare run exceeded the foreground timeout and were moved to background; each finished exit 0, results as above.

## Sign-off Sheet (measured; copy for the human)

Bands: up to 3 pp noise; 3-5 pp flagged and explained; over 5 pp needs sign-off. Sim numbers, 2000 runs unless stated; nothing run in the game.

| # | What changes | Result | Band | You |
|---|---|---|---|---|
| 1 | Melee die from size + reach, bonus from purity + price (§ Fit per weapon) | 6/13 exact (2 curated), 4 off by one number, tazer, box cutter, stun baton more | design | [ ] sign off the formulas |
| 2 | Curated: hatchet +3 sides (d8), stun gun d3 +1 | as today | design | [ ] keep both |
| 3 | Stun baton d4 +1 -> d6 +1 (stuns, contraband, 165 credits); tazer d3 +0 -> d4 +1 | no sim row carries them | design | [ ] accept  [ ] curate baton back to d4 (`ne_sides 4, ne_bonus 1`) |
| 4 | Reach >= 6 gives back 1 of the 2-point rush penalty (crowbar, stun baton, machete) | no committed row carries one; probe crowbar 24.6 vs 23.0 clear | design | [ ] accept  [ ] drop it |
| 5 | Combat knife: game d6 +1 -> d5 +1 (weaker); sim d4 +1 -> d5 +1 (sim now matches game) | game d6 knife in the sim would give Sump knife careful clear 24.7 vs 18.0 with the model | design | [ ] accept |
| 6 | Sump knife-only rows | careful clear +5.6 (4000: +5.9); greedy clear +14.3 / KO -9.9 (4000: +13.2 / -7.0) | > 5, needs you | [ ] accept as measured |
| 7 | `runs[13]` Sump handmade greedy | clear +3.1 at 2000, +2.1 at 4000; KO -2.0 / -2.3 | flagged (3-5) at 2000 only | [ ] accept |
| 8 | Every other row | <= 3.0 pp; 8 rows byte-identical | inside | [ ] sign off |
| 9 | Foundry vs Annex matched KO gap | +3.98 -> +3.65 (4000: +3.88 -> +3.69), bar +3.0 | passes | [ ] accept |

Proposed bands going forward (re-measure on any later melee change): Sump knife careful clear 15-21, KO 9-13; Sump knife greedy clear 35-42, KO 32-40; all other rows +-3 of this table; never-swing and `pack_baton` rows byte-identical; matched gap >= +3.0.

Adjust instead: ______________________________

Plan-measured values confirmed by this execution: sim output hashes identical to the dry run, so every number in the sheet is the dry run's number.

## Cleanup
Probe copies removed. Nothing untracked in the worktree (status clean). No servers or background processes left.

## User Interventions
None.
