# Execution Log: branch-routes

> **Status:** Complete
> **Started:** 20261129 01:51
> **Repo Root:** NightExpeditions (main checkout, on `master`)
> **Plan File:** .projex/2611290001-branch-routes-plan.md
> **Parent:** 2611290001-branch-routes-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611290001-branch-routes

## Pre-Check Results

```
BRANCH=master
PLAN_REL=.projex/2611290001-branch-routes-plan.md

PASS  Plan is committed (de8d670 projex(revise): side passages offered on about one night in eight)
WARN  Working tree has 3 uncommitted change(s)

PRE-CHECK PASSED
```

WARN: 3 untracked files in the main checkout (two imagine docs, one workshop bbcode), unrelated; worktree mode leaves them alone.

## Steps

### 20261129 01:51 - Setup: worktree, ef-sim, baseline
**Action:** `projex-worktree` → branch `projex/2611290001-branch-routes` at `de8d670`. ef-sim built from a `git archive main` export of the Expedition Framework repo (`9ff6527`) into the session scratch folder (nothing written in the EF checkout). V3 on that export. Baseline on the untouched worktree: `ef-sim lint`, `ef-sim run --runs 2000 --digest --tally`, `tools/matched.py`, `tools/rumour_keys.py`.
**Result:** V3 `True`, `True` (`reroute` and `found_held` present). Baseline lint: 0 errors, 31 warnings (locale quote / placeholder warnings, pre-existing). Baseline run: exit 0, no FAIL at 2000 runs/row (rows 0–56; keypad-lockers row not on `master`). `matched.py`: 20 pairs, 0 excluded, gate `+3.41 pp` PASS (margin 0.41 pp, thinner than the plan's +4.0). `rumour_keys.py`: missing 0, never said 0, mismatches 0. A7 holds.
**Status:** Success

### 20261129 01:55 - Step 1: Texts
**Action:** Appended the plan's 30 lines per language to `Localization/en.csv`, `jp.csv`, `zh.csv` in plan order (script read the three code blocks straight from the plan; CRLF in the working copy, LF in the index via `core.autocrlf`).
**Result:** V1 → `971 30`, exit 0 (keys line-parallel across the three files; 1001 lines each). A6: only `ne_branch_boss_unknown` (en) has an extra ASCII comma, unquoted like 296 existing lines (e.g. `ne_event_door_intro`).
**Status:** Success

### 20261129 02:00 - Step 2: rules.json — offer plumbing, headers, status
**Action:** `ExpeditionFramework/rules.json`: values `branch_open`, `branch_toll` after `home_dc`; second `floor_tail` entry (+1 search while branched); effects `branch_offer`, `branch_bought`, `branch_out` after `floor_tail`; `enter_room` offer/lure reset + branched header case; `enter_floor` sim pin; `enter_final` `run.at_final = 1` + new first `cond` case (toll); `spare` tip first case (25%, `lure: 0`); status `cornered`; `boss_appears` rumour guard + `ne_branch_boss_unknown`. Text as written in the plan.
**Result:** V2 at this point: 1 error `no event named night_expeditions:branch_toll` (event comes in Step 4) and 1 new warning `memory.ne_sim_branch is read but never written` (write comes in Step 3) — both expected per plan's Step 2 fallback note; no other new problems (A1/A2 settle at Step 3/4 lint and V4). `intel(boss)` is an existing expression (`kit.json` run_start).
**Status:** Success (intermediate lint error expected until Step 4)

### 20261129 02:08 - Step 3: kit.json + areas.json — the action, no escape, the buff, HUD
**Action:** `kit.json` (kit `night`): `press_on.when` → `!run.cleared && !run.branch_paid` with comment; new interaction `side_passage` right after `press_on` (group `explore`, always-confirm, take line by cause, `branch_len`, cast by cause, recast onto `boss`, `reroute`, `next_room`); `head_home.when` gate; search success `branch_offer` percent 2 (with a one-line comment); hook `appeared` → `cornered` on `self` while branched; `run_end` writes `memory.ne_sim_branch = 0`. `areas.json`: `"branch": 1` in the three areas' vars; empty `branch_trappers` / `branch_elites` pools in each (full comment on `ne_sump`, short pointer on the other two); HUD title case `ne_panel_title_branched`; Sump layout comment sentence.
**Result:** Lint: 0 new warnings (the `memory.ne_sim_branch` warning is gone; 31 = baseline), 1 error = `branch_toll` event still missing (Step 4). `reroute`, `status` with `"to": "self"` in the `appeared` hook (A1) and the empty pools are accepted by lint.
**Status:** Success (lint error expected until Step 4)

### 20261129 02:15 - Step 4: combat.json + events.json — sources and rewards
**Action:** `combat.json` `combat_end` won branch: searches `max(run.searches, run.branched ? 2 : 1)`; `branch_offer` percent 3 when `!run.boss_fight` (after the `ne_fight_won` variants die); boss jackpot `find_loot` count `run.branched ? 4 : 3`, credits `... / 100 * (run.branched ? 3 : 2) / 2` (comment amended), `branch_out` after `ledger_final`. `events.json`: `door.blow` → `branch_offer` 50 / `lure: 0`; `stranger.give` and `.food` success → `branch_offer` 25 / `lure: 0`; `boss_away.search` → searches `run.branched ? 3 : 2` + `branch_out`; new event `branch_toll` after `boss_away` as in the plan (comment carries the plan's rounding note).
**Result:** V2 lint: 0 errors, 31 warnings (= baseline; all locale quote / placeholder). The `credits` effect with a negative expression string is the existing bribe idiom (`events.json` standoff bribe).
**Status:** Success

### 20261129 02:20 - Between Steps 4 and 5: rebase onto updated `master`
**Action:** `master` moved to `0ddf045` (keypad-lockers squash-closed: touches areas/events/kit JSON, the three CSVs, docs, `sim.json` row 57 `coder`). Rebased the execution branch onto it in the worktree. Conflicts: the three CSVs (both appended at the end) resolved as master's lines first, then this plan's 30, same order in all three; `areas.json` pool lines (master added `"keypad": ["locker"]`) resolved as master's line plus this plan's pools. `kit.json` auto-merged.
**Result:** Branch replays as `48918c8` (start), `227ea0d` (Step 1), `7acf685` (Step 2), `cc4b404` (Step 3), `d08d496` (Step 4) on `0ddf045`. V1 after resolve: `984 30`, exit 0 (keys line-parallel; 1014 lines each). Lint: 0 errors, 31 warnings. Row count now 58 (0–57), so this plan's rows are **58, 59, 60** (Annex row 59). Master baseline (export of `0ddf045`, 2000 runs): exit 0, gate `+3.33 pp` PASS.
**Status:** Success

### 20261129 02:40 - Step 5: Sim, matched check, docs, re-measure
**Action:** `sim.json`: bot `delver` (copy of `greedy`, `{ "pick": ["side_passage"] }` inserted before `{ "pick": ["search"] }`, rule index 22); rows 58–60 (seeds 2031–2033, `memory.start.ne_sim_branch: 1`); tally + `branched`, `branch_offered`, `branch_new_boss`, `branch_trap`, `branch_paid`; `expect.offered` + `side_passage`. `tools/matched.py`: `EXCLUDED = {59: ...}` (comment folded into the reason). Docs: new `docs/side-passages.md`; `README.md` index row; `rules.md` heading home + jackpot; `set-pieces.md` precedence bullet; `extending.md` optional side-passage bullet; `testing.md` EF requirement, rows 58–60, `delver` and pin notes, ten tally variables, `EXCLUDED` row 59; `balance.md` re-measured at `--runs 4000` (both tables, knife sentence, matched gap / per-pair sentence, weak-kit range) + side-passage rows line + offer-share line. NE Release build with `GameManaged` / `ZohApi` / `InstallDir=<scratch>` overrides.
**Result:**
- V4 (`run --runs 2000 --digest --tally`): exit 0, 0 FAIL, `side_passage` offered. New WARNs vs master: `bots.delver[3,4,8,9,14,16,20] never picked` (copied greedy rules; greedy warns on the same except 14 `strip`), `bots.coder[20] never picked` (dice noise in keypad's row), `tally: run.branch_new_boss / branch_trap / branch_paid was 0 in every run` (expected: empty pools, no trappers).
- V5: rows 58/59/60 `branched` = `[1.0, 1.0, 1.0]`, exit 0.
- V6: `matched pairs: 20, excluded Annex rows: 1`; gate `+4.35 pp` PASS (2000 runs), `+4.24 pp` PASS (4000 runs); exit 0.
- V7: literal check fails (7 `WARN … delver[i] never picked` lines); intent holds: `delver[22]` (`side_passage`) is not among them, the rule fired. See Deviations.
- V8: `True`, `6`. V9: `True`, `2`. V10: `3`, `True`, `True`.
- V11 (2000 runs, the plan's check): `16 0.123 0.15`, exit 0 (per row 0.10–0.15). At 4000 runs: mean 0.121, 0.09–0.14. In band with the planned starting rates; no tuning needed. Final per-source rates: search 2%, won non-boss fight 3%, spare tip 25% of the 30% tip, stranger give/food success 25%, door blow 50%.
- Rows 58–60 at 4000 runs (KO / cleared): Sump SMG 11.1 / 89.1; Annex SMG 78.0 / 22.9; Foundry SMG 81.8 / 19.1 (greedy on the known route: Annex SMG 34.5 / 53.0, Foundry SMG 42.0 / 43.0). Tally `credits_found` 260 / 308 / 348 (2000 runs).
- `lint --strict`: exit 1 with 0 errors, 31 warnings, same as `master` (pre-existing locale warnings).
- `rumour_keys.py`: 43 cards, missing 0, never said 0, mismatches 0. `matched.py` exit 0.
- NE Release build: succeeded, 0 warnings, 0 errors; output in the scratch folder; `Mods/NightExpeditions` untouched (its `kit.json` dated Nov 26, no `side_passage`).
**Status:** Success

### 20261129 02:50 - Completion: criteria, quality review, cleanup
**Action:** Checked C1–C11 against the evidence above; reviewed the full `master..projex/2611290001-branch-routes` diff (19 files) for Source Hygiene (no projex IDs or plan labels in JSON / Python / docs); removed the worktree's `bin/` and `obj/` from the NE Release build. ef-sim was built from an export of EF `main` in the session scratch folder; nothing was written into the EF checkout or `Mods/`.
**Result:** C1 ✓ (sources wired at 2/3/25/25/50; lure only on search / won fight; lint + V4) | C2 ✓ (`enter_room` reset) | C3 ✓ (V3, V4, V5 1.00) | C4 ✓ (V9; V4 no dead-end FAIL) | C5 ✓ (V9, texts resolve in V4) | C6 ✓ (lint + V4) | C7 ✓ (V1 `984 30` on rebased tree) | C8 ✓ (V4, V5, V6; V7 on intent, see Deviations) | C9 ✓ (V8 `True`, `6`) | C10 ✓ static (V10 `3 True True`; runs once trappers exist) | C11 ✓ (V11 0.123, max 0.15). Worktree clean (`status --ignored` empty). Judgment checks (lure/accident prose, in-game night, feel of rates) are the user's.
**Status:** Success

## Deviations

- Plan status `In Progress` committed on the execution branch, not on `master`: the orchestrator forbids commits on the main checkout.
- Rebased onto `master` `0ddf045` mid-execution (keypad-lockers landed); rows are 58–60, `EXCLUDED` key 59, as the plan instructs when that row lands first. Docs and this log use the real indices.
- V7 "no output" cannot hold for a copied bot run on three rows: copied `greedy` rules that never fire there warn too (keypad's `coder` carries the same note in `testing.md`). Accepted on intent (the `side_passage` rule, index 22, fired: V5 1.00 on all three rows); `testing.md` names index 22 as the one that must fire.
- `balance.md` table kept its 0.5-rounding convention; matched-set numbers to 0.1 as before.
- `side-passages.md` says "the simulated players" get a spared enemy's tip about one night in a hundred (a bot measurement, not a game rule).

## Issues Encountered

- Pinned side passages in the Annex and Foundry knock the pushing bot out on ~78–82% of nights (plan Risks: death spiral by design). Not a pass/fail item; flagged for the balance judgment check.

## Data Gathered

- Offer share (tally `branch_offered`, rows 3–9, 12–19, 22): 2000 runs mean 0.123 (0.10–0.15); 4000 runs mean 0.121 (0.09–0.14).
- Matched KO gap: base `de8d670` +3.41; master `0ddf045` +3.33; branch +4.35 (2000) / +4.24 (4000).

## User Interventions
