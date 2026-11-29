# Execution Log: Per-enemy distance

> **Status:** Complete
> **Started:** 20261129 17:55
> **Repo Root:** NightExpeditions (main checkout)
> **Plan File:** .projex/2611291649-per-enemy-distance-plan.md
> **Parent:** 2611291649-per-enemy-distance-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611291649-per-enemy-distance

## Pre-Check Results

First run (before the plan was committed):

```
WARN  Plan is not committed to branch 'master' — commit the plan before proceeding
WARN  Working tree has 5 uncommitted change(s)
PRE-CHECK PASSED
```

Plan committed to `master` together with the planner's edit of `2611290350-melee-purpose-proposal.md` (its Related Projex line) as ab8076a `projex: add plan - per-enemy-distance`, then re-run:

```
PASS  Plan is committed (ab8076a projex: add plan - per-enemy-distance)
WARN  Working tree has 3 uncommitted change(s)
PRE-CHECK PASSED
```

The 3 remaining changes are untracked files of other work (two `.projex` imagine docs, `workshop/description - 複製.bbcode`), left alone per the rules. Status `In Progress` committed on `master` as e94c02a; worktree created from it.

## Context refresh

`master` moved since planning: b4de421 → 7fe10aa (other work, d8d5a96 "shared knock-out cue, knock-out cost, night-end wound" and its patch doc). It touches `combat.json` (+4 comment/case lines inside `defeated` around `:432-447`, shifting the plan's `combat.json` line numbers from `combat_end` on by +4), `kit.json` and `docs/extending.md` (new "Ending the night", `win_cue`, "Sounds and lines", "A boss knocked out cold" paragraphs). None of the plan's edit sites changed content; the `run.close` list on `master` is the plan's list. The new `own_down_soft` case is carried by no NE enemy, and base sim hashes are unchanged (below), so the probe's target hashes still apply.

## Steps

### [20261129 17:58] - Step 1: Worktree, ef-sim, base outputs
**Action:** `projex-worktree.sh <repo-root> projex/2611291649-per-enemy-distance` (from `master` e94c02a). ef-sim built from a `git archive` export of the EF partner branch `projex/2611291649-enemy-distance` (2d86c0f, executed and complete) into scratch, so the EF worktree stays independent: `dotnet build -c Release tools/EfSim` there (0 warnings, 0 errors). `ef-sim run <NE master checkout> --runs 4000 --digest --tally` → scratch `base.txt`; `ef-sim lint` → `base-lint.txt`.
**Result:** `ef-sim night_expeditions: all checks passed`; lint `0 error(s), 31 warning(s)`. V4 recipe on base: `ad1da216af7df6b7 20d9216fdefeabe0` — the plan's base hashes (EF alias idle for NE content, A1 holds on the base side).
**Status:** Success

### [20261129 18:05] - Step 2: `combat.json`
**Action:** The plan's eight edits, with its two comments: `shot_hit` heavy +2 on `target.close`; `start_swing` `run.rushing = !target.close`, rush sets `target.close`; `enemy_attack` far melee-style test and write on `self.close`; `melee` / `gun_butt` labels on `target.close` (2×); `fall_back` `when: any_enemy(target.close)`, success `for_each` sets every enemy's `close` to 0; `combat_end` reset line deleted; `charge` sets `self.close`; behaviors `melee` / `melee_boss` `!self.close` (2×) and `self.close` (4×). Line numbers from `combat_end` on are +4 against the plan (d8d5a96, see Context refresh).
**Result:** V1 (combat part): `git grep "run\.close"` in `combat.json` empty. V2: combat.json **16** matching lines (plan: 16). Diffed against the planner's probe copy (`p4probe/ne-mod/ExpeditionFramework/combat.json`, which has exactly the plan's edits on b4de421, without comments): the only differences are the two new comment blocks and d8d5a96's own 4 lines — the semantic edits match the probe one for one. CRLF kept (649 lines, no LF-only line).
**Status:** Success

### [20261129 18:10] - Step 3: `rules.json`
**Action:** `flee_dc` `(any_enemy(target.close) ? 2 : 0)` with `+ val.flee_hurt + val.load` kept last, and the plan's comment; `fall_back_dc` `9 + count_enemies(target.#melee_style && target.close)` with its comment; `shot_mod` heavy −1 on `!target.close`; `melee_mod` `(!target.close || run.rushing ? 2 : 0)`; `fight_now` `{ "if": { "when": "arg.close", "then": [ { "close_all": {} } ] } }` in place of the `run.close` write; new shared effect `close_all` (`for_each` sets `target.close` 1) with its comment, before `describe_foes`; boss-heard `run.close` reset deleted.
**Result:** V1 (rules part) empty. V2: rules.json **6** (plan: 6). Diff against the probe copy's `rules.json`: comments only. CRLF kept (879 lines).
**Status:** Success

### [20261129 18:15] - Step 4: `areas.json` and text
**Action:** Sump warren `run.close` write → `{ "close_all": {} }`; HUD status row's two `run.close` parts (`ne_status_close` / `ne_status_far`) deleted; HUD `enemies.line` gains arg `{5}` = `{ "if": "target.close", "then": { "text": "ne_status_close" }, "else": { "text": "ne_status_far" } }`. CSVs, lines 10/11/23 in all three: `ne_status_far` en `  at range` / ja `  遠距離` / zh `  远距离`; `ne_status_close` en `  close` / ja `  近距離` / zh `  近距离`; `ne_status_enemy` `{0} {1} {2}/{3}{4}{5}`.
**Result:** V1 `git grep "run\.close" -- ExpeditionFramework`: no output (C1). V2: combat 16, rules 6, areas 2 (plan: 16/6/2). V5: 1213 lines each (base 1213); keys at 10/11/23 as planned; line 23 `{0}`–`{5}` in each; lines 10/11 start `key,␣␣`. V6: 1 line (`areas.json:287`); count of `ne_status_close|ne_status_far` lines in areas.json 1. `areas.json` and all three CSVs byte-identical (modulo CR) to the probe copy. No other file reads these keys. CRLF kept.
**Status:** Success

### [20261129 18:20] - Step 5: Prove against the probe
**Action:** `dotnet <scratch ef-sim> run <work-root> --runs 4000 --digest --tally` → scratch `run.txt`; `lint <work-root>` → `lint.txt`; `python tools/matched.py sim.json run.txt`; V3, V4, V7.
**Result:**
- V3: `ef-sim night_expeditions: all checks passed`; matched.py exit 0, `gate: matched Foundry KO - Annex KO = +3.72 pp, bar +3.0: PASS` (matched set: Annex cleared 23.94 KO 42.71 | Foundry cleared 20.83 KO 46.43; plain configs gap KO +5.16).
- V4: `4ca3c0d143fcea0d 73967d575b3ce83d` — the probe's hashes. Table, digest and tally lines byte-identical to the planner's probe `mod.txt`. A1 holds: the EF alias build gives the probe's numbers.
- V7: 31 WARN lines identical to base; `lint night_expeditions: 0 error(s), 31 warning(s)`.
- Against base: 82/82 digests differ; 79 table rows differ; largest moves row 52 (Foundry smg-5med careful) cleared 39.0 → 37.2 and row 15 (Annex handmade greedy) KO 54.2 → 52.2, i.e. ≤ 2.0 pp. "Never picked" notes 56 → 54.
**Status:** Success

### [20261129 18:45] - Step 6: Docs
**Action:**
- rules.md § Fighting: new first bullet **Distance** (plan wording); **Running away** + "It is 2 harder while anyone is close."; **Melee rushing** "…; it closes on that enemy only (see Melee weapons)". Checked "firepower above 70" against `values.heavy_gun` (`item.firepower > 70`).
- melee.md § The rush refund: first sentence as planned, paragraph re-wrapped.
- extending.md: distance paragraph after the `plating` paragraph (plan wording); `fall_back_dc` added to the values row; the `shot_mod`/`melee_mod` patch paragraph names "their `target.close` terms (the heavy gun's range and the rush)".
- balance.md: new `## Per-enemy distance` before `## Carried load` (rule, summary: every digest changed, ≤ 2.0 pp, largest moves rows 15/52/13, knife rows −1.4 to +0.7, gate +3.56 → +3.72, why little moves; base/now table for rows 3–9, 13–19). Refreshed from scratch `run.txt` (tallies from its tally block, matched figures from `matched.py`): intro table (0.5 rounding: Sump SMG 2.0/90.5/2.5/96.5, Sump handmade 8.0/47.5/22.5/66.0, Annex SMG 16.5/40.5/31.0/57.0, Annex shotgun 14.0/45.5/27.5/61.5, Annex handmade 24.5/5.5/52.0/7.5, Foundry SMG 21.0/35.0/40.0/46.0, Foundry shotgun 18.0/40.0/33.5/55.0); knife-only Sump 16% careful, 38% pushing with 41% KO; side passages (8.6/89.9, 61.6/29.1, 73.8/18.6; `branch_trap` 0.50; `branch_paid` 2/12/10%; known-route pushing 31% and 40%); offer rate 12.2% (11% to 15% per row; about 12% at 2000 runs — measured: mean 0.1225 on a default 2000-run tally); Foundry vs Annex (weak kits 16% to 61%; all pairs 42.7/46.4/23.9/20.8; plain 35.4/40.5/26.7/22.7; +3.72, clears 3.1 less; per pair 0.2 `[memory,game]` to 8.9 SMG pushing; the one exception now random `[memory]` 78.5 vs 78.3); combat consumables table (8.1/0.3/47.4/63.8; 21.0/4.5/35.2/62.4; 40.1/11.8/45.8/80.2; keeps 21% and 29%; careful twin 340 credits a night); plated gun-vs-blade table and prose (rows 65–70 new KO/clear/met/rounds/credits; "24 to 25 points less"; ordinary 90% and 35%; 1.3 vs 2.0, 9.5 vs 21.0; the knife-on-them row now knocks out as often as its shooter twin, prose changed from "a little more"; knife-only 16.3 vs 15.7, 20.5 vs 23.1); Commissary table (lifter drops 1.53; greedy 99.1/0.6/99.4, items 9.81, food 181, drops 15.93, spotted/fought 0.45/0.45, security −0.68, lower −1.58) and bullets (181 credits; perks 13 and 29 pushing jobs); carried-load tables (rows 74–81 and their twins), per-step / light / heavy / Commissary bullets reworded to the new numbers, Neutrality bullet as the plan says.
**Result:** V8: `## Per-enemy distance` at balance.md:179; extending.md `close_all|target.close` 3 lines; `at range` rules.md 4, melee.md 1; `+3.72` at balance.md:191. CRLF kept in all four. No figure outside balance.md quotes the moved numbers (`git grep` for the old headline values over `docs`/README: none). Left as they were, as records of earlier changes rather than current figures: the plated section's "What they changed above" deltas and its +3.88 → +3.56 / +3.20 gate history, the consumables "before this pass" and Synaprest-only figures, the Commissary "room-2 guard adds few sightings" deltas and its Neutrality bullet.
**Status:** Success

### [20261129 18:55] - Step 7: Tools, builds
**Action:** V9 `python tools/rumour_keys.py`; `python tools/zoh_members.py <Zoh main checkout, on master>`. V10 `dotnet build NightExpeditions.csproj -c Release` with absolute `GameManaged`/`ZohApi`/`ZohApi2` and scratch `InstallDir`, then again with `-p:SelfTests=true` (scratch `ne-install-st/`). Removed the build's `bin/` and `obj/` from the worktree afterwards.
**Result:** rumour_keys exit 0; zoh_members exit 0 (`15 lookups ..., 69 types read, problems: 0`). Plain build 0 warnings 0 errors; SelfTests build 0 warnings 0 errors. Worktree clean of untracked and ignored files.
**Status:** Success

### [20261129 19:10] - Step 6 verification (verify-projex, independent)
**Action:** A verify-projex sub-subagent (depth 3, same model) checked Step 6 against the plan only, with scratch `run.txt`, `base.txt`, `matched.txt` as data; it ran while Step 7 went ahead (Step 6 was already committed, so it verified the committed docs diff).
**Result:** Verdict **Patch**. Every plan wording requirement met; J3: every balance.md figure parsed and matched against `run.txt` / `matched.txt` / `base.txt` with no mismatch (intro table, knife-only, side passages, offer rate, Foundry vs Annex, consumables, plated table and prose, Commissary table and bullets, distance section and table, carried-load tables and bullets); CRLF kept. The one fix: balance.md said a ≤ 2.0 pp move was "inside the run-to-run noise of about 1.5 points", which contradicts itself — two 4000-run samples differ by about 2 points from noise. Nits: "1 to 3 pp" beside a 3.1 example; extending.md patch paragraph re-wrapped to a 137-character line. Flagged out of scope: `docs/side-passages.md` still quotes the offer rate as "10% to 14% per row at `--runs 4000`; 12.1% and 10% to 15% at 2000" (already disagreed with balance.md on `master`; not in the plan's files); the Commissary Neutrality bullet's present-tense "is unchanged" now reads wrong.
**Action (patch):** balance.md: "within the noise of comparing two 4000-run samples (about 2 points a row)"; carried-load per-step bullet "about 1 to 3 pp" and its noise sentence "Two 4000-run rows differ by about 2 pp from noise alone"; Commissary Neutrality bullet "the job left every row above this section, and every digest of rows 0–70, unchanged" (a record of the job, true as stated); re-wrapped the edited paragraphs to the file's width. extending.md: patch paragraph re-wrapped. Figures unchanged. side-passages.md left alone (out of plan scope; reported).
**Status:** Success (round 1 Patch applied; no figure changed, so no second round)

### [20261129 19:15] - Completion
**Action:** Criteria against evidence: C1 (V1 empty), C2 (V2 16/6/2), C3 (V5, V6; J1 in-game and J2 language left to the user), C4 (V3 all checks passed + gate +3.72 PASS, V4 probe hashes), C5 (V7 31 identical), C6 (V8 + J3 by the independent verifier), C7 (V9, V10) — met. Spec compliance against the parent proposal's Option C core and the EF partner's names (`close`, `run.close` alias, `close_all` binding for tight-rooms): met; no `run.close` left in NE. Binding names from piece 3 untouched (`val.load_cells`, `val.load` still last in `flee_dc`, tally `run.load_cost`). Quality review of the branch diff: comments carry their rejected alternatives and no projex references. Cleanup: worktree `bin/`/`obj/` removed after the builds; scratch (ef-sim export, outputs, install folders) stays in the session scratchpad.
**Result:** Plan and log `Complete`.
**Status:** Success

## Deviations

- **Commits per step, not one at Step 7.** As execute-projex requires; same end tree as the plan's single commit.
- **Trailer form.** `Projex: 2611291649-per-enemy-distance` (stem), not the plan's `…-plan.md`.
- **ef-sim source.** Built from a `git archive` export of the EF partner branch in scratch rather than in the EF worktree, so the EF worktree can be cleaned on its own (orchestrator's tip). Same code.
- **`master` moved** (b4de421 → 7fe10aa, other work; see Context refresh): line numbers in `combat.json` shifted; no content drift at any edit site; numbers equal the probe's.
- **balance.md beyond the plan's list:** the Commissary Neutrality bullet reworded to past/record sense (verifier finding), and historical deltas kept as records (Step 6).

## Issues Encountered

- Verifier ran after Step 6's commit (it was started in the background to overlap Step 7); its patch went in as an extra Step 6 commit.

## Data Gathered

- Sim (`--runs 4000`): hashes `4ca3c0d143fcea0d 73967d575b3ce83d` (base `ad1da216af7df6b7 20d9216fdefeabe0`); 82/82 digests changed, 79 table rows; max |Δ| 2.0 pp; matched gate +3.56 → +3.72 PASS; plain gap +4.69 → +5.16; lint 31; never-picked notes 56 → 54.
- Out of scope, for a later pass: `docs/side-passages.md` offer-rate figures disagree with balance.md (already on `master`).

## User Interventions
