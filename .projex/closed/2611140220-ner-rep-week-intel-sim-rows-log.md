# Execution Log: ner-rep-week-intel-sim-rows

> **Status:** Complete
> **Started:** 20261114 02:30
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditionsReborn
> **Plan File:** .projex/2611140220-ner-rep-week-intel-sim-rows-plan.md
> **Parent:** 2611140220-ner-rep-week-intel-sim-rows-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditionsReborn/.projexwt/2611140220-ner-rep-week-intel-sim-rows

## Pre-Check Results
```
PASS  Plan is committed (ef6f3b4 projex(plan): add ner-rep-week-intel-sim-rows)
WARN  Working tree has 5 uncommitted change(s)
PRE-CHECK PASSED
```
The 5 changes are untracked idea docs under `.projex/` (`2611120214-*-imagine.md`, `2611120240-content-expansion-synthesis-eval.md`); left untracked, never staged. Plan status set to `In Progress` on `master` (b462688).

## Steps

### [20261114 02:35] - Step 0: Worktree + Baseline
**Action:** EF `main` @ `6b99edf` (clean tree; `feat(ef-sim): row days, intel and expect keys, item id guard`); `SimConfig.cs` has the `days` key. `projex-worktree.ps1` created the worktree on `projex/2611140220-ner-rep-week-intel-sim-rows`. A-1 read: `rep_settle` in `ExpeditionFramework/rules.json` sets `run.rep_out` to 0 for a gain when `arg.cur >= 100` — holds, R3's `rep_gain_lower: 0` kept. Baseline from the EF folder: `dotnet run -c Release --project tools/EfSim -- run <work-root> --runs 4000`.
**Result:** exit 0, last line `ef-sim night_expeditions_reborn: all checks passed`, 31 `^ne_` rows, 20 `WARN` lines. `^ne_` rows byte-identical to the pre-EF-change baseline taken before the EF merge. ~2m40s per run.
**Status:** Success

### [20261114 02:50] - Step 1: Rows (sim.json)
**Action:** Appended the six rows (seeds 2009–2014) verbatim from the plan after the seed-2008 row, trailing comma added. File is CRLF; edit kept it.
**Result:** `lint --strict`: `0 error(s), 0 warning(s)`. `run --runs 4000`: exit 0, last line `all checks passed`, 37 `^ne_` rows, no `FAIL` line. First 31 `^ne_` rows diff-identical to baseline; all non-`ne_` output (20 WARN lines, packing, loot) also identical. No expectation loosened or edited. A-2 holds (the Foundry row's `rep_exact.upper_level: { min: 1 }` passed).
**Status:** Success

### [20261114 02:55] - Step 2: README
**Action:** Replaced the "last six rows" paragraphs through "The rows before these..." with the plan's text (CRLF preserved); status line; balance-table first line. Re-read rows 2006–2008 and bots `careful`/`greedy`/`finisher` in `sim.json`: the plan text matches the data (careful → `rival_beaten` ≥ 1 and `rival_soft` 1; greedy → `rep_gain_security` 1..200; finisher → ≤ 200).
**Result:** V4 `grep -c "has not been played in the game\|The last six rows" README.md` → `0`. Judgment check: row count (first 23 empty, 8 memory rows, last 6 new) matches 31 + 6 = 37 and the seed order in `sim.json`.
**Status:** Success

## Completion

- Step commit: `abbf223` on `projex/2611140220-ner-rep-week-intel-sim-rows` (sim.json, README.md, this log). Subject shortened to `test(sim): rows for reputation bands, map cards and week rollover` (72-char lint; deviation from the plan's subject).
- Gates: V1 pass (`all checks passed`), V2 pass (31 identical, 37 total), V3 pass (0/0), V4 pass (0). SC1-SC5 met.
- Spec compliance: no linked spec beyond the plan; every SC met, nothing deferred.
- Quality review: diff touches only `sim.json` (+22/-1, trailing comma) and `README.md`; no NER content or `src/` change; NER csproj never built; EF untouched (`git status` clean); untracked idea docs in base `.projex/` untouched.
- Cleanup: nothing untracked in the worktree; run outputs are in the session scratchpad only.
- Close not run: merge into `master` waits for the user; close precondition `git -C <repo-root> status --porcelain -- sim.json README.md` is empty on base now.

## Deviations
- Commit trailer `Projex:` uses `2611140220-ner-rep-week-intel-sim-rows` (filename minus `-plan.md`), per execute-projex § Commit Message Convention; the plan wrote the full `-plan.md` filename.
- The step commit also carries this log (workflow requires log and changes committed atomically); the plan listed only `sim.json` and `README.md`.
- Plan Step 3 describes one commit; steps 1 and 2 land in that single commit because the README text depends on the rows passing.

## Issues Encountered
- First README replacement script failed with `ValueError: substring not found`: the README is CRLF although `grep -c $'\r'` printed 0 under Git Bash. Nothing was written; re-ran with CRLF-aware matching.

## Data Gathered
- All six new rows passed on the first run with the bounds as written; no observed value had to be reported.
- Run artifacts (baseline, after, lint) live in the session scratchpad, not in the repo.

## User Interventions
None.
