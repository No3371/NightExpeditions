# Execution Log: NE uses EF melee model

> **Status:** Complete
> **Started:** 20261125 16:02
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611251512-ne-uses-ef-melee-model-plan.md
> **Parent:** 2611251512-ne-uses-ef-melee-model-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611251512-ne-uses-ef-melee-model

## Pre-Check Results
WARN  Plan is not committed to branch 'master' — commit the plan before proceeding (resolved: committed 4dd8025, orchestrator-approved)
WARN  Working tree has 8 uncommitted change(s) (untracked drafts; left untouched)
PRE-CHECK PASSED

## Steps

### [20261125 16:02] - Step 1: Worktree, pins, baseline (no edits)
**Action:** Plan committed to master (4dd8025), status In Progress (2a42ca7 = NE_BASE). Worktree created from master. Pins: NE_BASE=2a42ca7a332406007dce00ebedd9e6b22fb99938 (extracted via git archive to scratch ne-base). ef-before = scratch ef-base (executor's pristine copy; diff -rq against git archive of EF adaf14baf79023c7ca9c3b77922f92fe342e79bc showed only bin/obj differences), built ef-sim. ef-after = git archive of EF branch projex/2611251512-melee-model-in-ef head d39093b157344953bf47bb3969e48e0bf48fe086 into scratch, built with dotnet build -c Release tools/EfSim (no game, no install). Both EF sides share base adaf14b. Main checkout status saved (7 untracked lines). Baseline: lint, run 2000, run 4000 (--digest --tally), matched.py x2, 14-weapon probe (mkprobe.py from plan).
**Result:** All exit 0. lint "0 error(s), 31 warning(s)" (32 lines). run-2000 197 lines sha256 prefix aca716f64d94; run-4000 197 lines; probe 188 lines sha256 prefix 48089fb40881; matched 43 lines each. Hashes equal the planner dry run (which was pinned to older EF 3cbf917, so the concurrent combat patch did not move NE's numbers).
**Status:** Success

### [20261125 16:04] - Step 2: rules.json and the reads
**Action:** Edited ExpeditionFramework/rules.json (dropped melee_price, melee_sides, melee_bonus, their comments; dropped ne_sides/ne_bonus on stun_gun, makeshift on glass_shard_shiv and pipe_weapon, ne_sides_adj on hatchet; dropped the makeshift/ne_* comment sentences; reworded comment above melee_reach), combat.json (3 reads) and kit.json (1 line, 2 reads) to val.expedition_framework.melee_sides / melee_bonus. Edits done with a python script preserving CRLF.
**Result:** V1 no matches. V2 matches only in docs (Step 3). V3 combat.json:3, kit.json:1 (7 reads in total counting matches; all were val.melee_sides/bonus per git diff). V11 non_lethal count 3 = 3. Lint with ef-after: 0 error(s), 31 warning(s). melee_mod, melee_reach untouched.
**Status:** Success


### [20261125 16:06] - Step 3: Docs
**Action:** docs/melee.md: names the framework's melee model and the val.expedition_framework reads, keeps melee_reach as NE's own one-row table, drops the melee_price/makeshift rows and the "model never reads sides or bonus" paragraph (now sides/bonus/sides_adj/bonus_adj), weapon table keeps numbers and drops the Framework's table column and the ne_* annotations, closing sentence names the framework's curation. docs/extending.md: item_stats example and bullet use sides/bonus/sides_adj/bonus_adj, makeshift bullet deleted, patch table row names melee_reach only plus a new row for expedition_framework:values.melee_sides and melee_bonus. README.md: melee.md row and the rules.json row reworded (melee_reach is the only melee value left there).
**Result:** V2 clean (the only 'makeshift' hits are prose in melee.md and an unrelated loot table). V9 clean (no changelog words in added lines). Diff names: README.md, docs/extending.md, docs/melee.md.
**Status:** Success (see Deviations: the patch table lives in docs/extending.md, not docs/rules.md)


### [20261125 16:13] - Step 4: After-run and identity
**Action:** ef-after = git archive of EF branch head d39093b157344953bf47bb3969e48e0bf48fe086 (base adaf14baf79023c7ca9c3b77922f92fe342e79bc) built in scratch (the EF worktree was never touched). After = ef-after ef-sim on this worktree (commit 180272c tree); lint, run 2000, run 4000, matched.py x2, probe via a worktree copy with the probe sim.json. Control: scratch copy of ef-after with hatchet sides_adj 3 -> 2, rebuilt, probe run.
**Result:** All exit codes 0. V4 lint output and exit identical (0 error(s), 31 warning(s)). V5 run-2000 and run-4000 byte-identical (cmp; sha256 prefixes aca716f64d94 and 7c1791f36ab5; 'all checks passed' count 1). V6 matched.py output identical for both (diff). V7 probe byte-identical to baseline (sha256 prefix 48089fb40881; all 56 rows, digests, tally). V8 control probe differs from baseline in 12 rows (as in the dry run). V10 changed files: rules.json, combat.json, kit.json, README.md, docs/extending.md, docs/melee.md, plus this log. sim.json not touched. V11 non_lethal 3 = 3. V12 main checkout status identical to before (only the plan and status commits on master, 4dd8025 and 2a42ca7). V13 clean. No NE number changed. Scratch trees removed; result files kept in scratch (ne-before, ne-after).
**Status:** Success

## Deviations
- docs/rules.md not edited: the patch table the plan names there is in docs/extending.md (section Where the numbers live); the row there was changed instead, and the existing rush-rule line in rules.md stays as is. README.md was edited (two rows) as the plan allowed.
- Both ef-before (ef-base) and ef-after share EF base adaf14b (which includes the concurrent spawn/cast combat patch); the plan's dry run was pinned to older EF 3cbf917 and gave the same hashes for 2000 runs and the probe.
- The first docs commit attempt was rolled back by the commit linter (body-missing) and redone with a body; no content change.

## Issues Encountered
- A tool hook replaced large command output with a search stub; worked around by printing less per call.
- The sandbox refused an rm -rf of a scratch dir once; the control copy used a fresh name instead.

## Data Gathered
- EF SHAs: before = adaf14baf79023c7ca9c3b77922f92fe342e79bc (ef-base, verified identical to git archive apart from bin/obj); after = d39093b157344953bf47bb3969e48e0bf48fe086.
- NE_BASE = 2a42ca7a332406007dce00ebedd9e6b22fb99938.

