# Execution Log: Area lockdown content

> **Status:** Complete
> **Started:** 20261130 05:16
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611300344-area-lockdown-content-plan.md
> **Parent:** 2611300344-area-lockdown-content-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611300344-area-lockdown-content

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611300344-area-lockdown-content-plan.md

PASS  Plan is committed (5c5941e projex(review): area lockdown content plan, with its revision)
WARN  Working tree has 3 uncommitted change(s)

PRE-CHECK PASSED
```

WARN: the 3 changes in the main checkout are other work's untracked files (two imagine docs, a workshop bbcode); left alone. Execution runs in the worktree, so the main checkout is never touched.

## Steps

### 20261130 05:16 - Initialize
**Action:** `projex-worktree` → branch `projex/2611300344-area-lockdown-content` at `master` 97cf973 (= `M0`). Plan status `Ready` → `In Progress` committed as the branch's first commit, not on `master` (see Deviations). ef-sim: `git archive 6c7fe76` of EF `main` to scratch, `dotnet build -c Release tools/EfSim` → 0 warnings, 0 errors. No task tool in this environment: the plan's step list serves as the task list.
**Result:** worktree ready; nothing to bootstrap (data pack; builds go to scratch `InstallDir`).
**Status:** Success

### 20261130 05:30 - Step 0: Preconditions and baselines
**Action:** EF `git log main`: `6c7fe76 feat(core): area lockdowns with a reason on the card` (after `f144b15` game-start reads). Read EF `docs/areas.md` § Lockdowns, `docs/expressions.md` (`lockdown(`), `docs/testing.md` § Lockdowns. Base outputs from the untouched worktree with ef-sim (EF 6c7fe76): `run --runs 4000 --digest --tally` → `base-run.txt` (5 m 55 s); `lint --strict` → `base-lint.txt`; ButcherHunt `run --with <W> --digest` → `base-bh.txt` (scratch `<S>`).
**Result:** A1 holds, names unchanged: area `lockdowns: { ID: { title, description, when? } }`; effect `{ "lockdown": { "reason", "days"[, "area"] } }` (days 1–30 or an expression; no `area` → the run's area); read `lockdown(AREA[, REASON])`, `PACK:AREA` for another pack; sim row `lockdowns` (preset), `expect.locked`, `shown`; locked nights still played, roll no intel; a row evaluates locks only when it expects `locked`, rolls intel or has `after`; a row whose nights write a lock gains `lockdown.AREA` in memory, so its digest moves. `M0` = 97cf973; `B` = 112 rows; base-run `ef-sim night_expeditions: all checks passed`, 112 digest lines; base-lint `0 error(s), 30 warning(s)` (`K` = 30; lint exits 1 under `--strict` because of warnings, as before); base-bh `ef-sim butcher_hunt: all checks passed`, 25 digests.
**Status:** Success

### 20261130 05:45 - Step 1: Who counts — tags and `run.kills_security`
**Action:** Scripted exact-text edits (scratch `step1.py`, asserts each anchor matches once): `security` tag on `ne_enemy_commissary_guard`, `ne_enemy_riot_frame`, `ne_enemy_enforcer`, `ne_enemy_lockdown`, `ne_enemy_sergeant` (sergeant's own block); guard comment extended; tag comment above `ne_enemy_riot_frame` (wrapped ≤ 120). `combat.json` `defeated` else branch: `run.kills_security += self.#security && self.#human && !hit.soft` with its comment. `events.json` `surrender.finish` and `subdued.finish_off` loops: `run.kills_security += target.#security && target.#human` (comment on the first). Verified on a files-only snapshot of the worktree (`<S>/snap1`): `run --runs 4000 --digest --tally`, `lint --strict`.
**Result:** `ef-sim night_expeditions: all checks passed`; 112/112 digests identical to base (sump 42, annex 21, foundry 44, commissary 5); table block byte-identical (`cmp`); lint `0 error(s), 30 warning(s)`. Working files are CRLF in this checkout (autocrlf), the edit helper keeps each file's endings; `git diff --stat`: combat +6, enemies +16/−6, events +3.
**Status:** Success

### 20261130 06:05 - Step 2: The inquiry and the blackout on the map
**Action:** `step2.py`: `areas.json` top-level `values.lockdown_days` (between `templates` and `areas`, with its comment); `ne_annex` `lockdowns` (`investigation`, `blackout` with `when: news(stationWideBlackout)`) and `on.run_end` (`run.kills_security > 0` → `run.inquiry` 1, `lockdown investigation val.lockdown_days`, night log `ne_night_lockdown_investigation`); `ne_commissary` `lockdowns.investigation` and the same `if` appended to its `run_end`. CSVs: header + 7 keys inserted before `# Customer rumours:` in en/ja/zh. Applied to snapshot `<S>/snap2` first, then to the worktree; `cmp` worktree files = snapshot files. Run on snapshot: `run --runs 4000 --digest --tally`, `lint --strict`.
**Result:** lint `0 error(s), 30 warning(s)`, sorted WARN lines identical to base (no "nothing shuts" warning). Output up to and including `ef-sim night_expeditions: all checks passed` identical to base (every table row and check line). Digests: Sump 42/42 and Foundry 44/44 identical; Annex 19 moved, 2 identical (rows 28 `pack_baton careful`, 29 `pack_baton greedy`: non-lethal nights kill no security); Commissary 5/5 moved. Expected: a night that kills Precinct people writes `lockdown.ne_annex`/`lockdown.ne_commissary` into memory and a night-log line (EF testing.md § Lockdowns); row 30 `pack_baton finisher` moves (finishing subdued counts). V4 later isolates the cause.
Text, ja/zh revised from the plan's drafts for nativeness (same meaning): ja desc 書類の上では…保安局の「持ち物」→「管轄」; zh uses the pack's 安保部门 (as `ne_rep_*_security`, `ne_commissary_rep_security`) where the draft had bare 安保 that read as 安/保管 (「归安保管」): title 安保调查 → 安保立案调查, desc 在账面上仍归安保部门管辖 / 手续走完之前, Commissary desc 报告写完之前…安保部门的人, night logs 如今归安保部门处理了 / 天亮前安保部门的人就会到仓库来.
**Status:** Success

### 20261130 06:15 - Step 3: The cordon card on the other areas
**Action:** `step3.py`: `night_area` template slot `word_cordon` (pool `word_black`, chance 50, good, told, `when: lockdown(night_expeditions:ne_annex, investigation) > 0 && game.rep.black_market < 50`) after `word_lower`, with its comment; the three template comment edits (cordon adds a card; stands down on a black-market day; borrows `word_black`'s pool), rewrapped. `kit.json`: `intel(word_cordon) > 0` → schedule from `word_black` after the `word_black` line; the city-cards comment's first sentence reworded as planned and the block rewrapped (≤ 120). CSVs: title/desc/help after `ne_night_lockdown_commissary` (help copied from each language's `ne_forecast_word_black_help`), three rumour lines after their anchors. Snapshot `<S>/snap3` first, worktree `cmp`-identical. Checks: `run --runs 4000 --digest --tally` and `lint --strict` on the snapshot; `tools/rumour_keys.py`; scratch `v9.py`.
**Result:** lint `0 error(s), 30 warning(s)`, WARN lines identical to base (template read with the `PACK:AREA` name compiles in every extending area: A2 holds). Output through `all checks passed` identical to base; digests identical to Step 2's (Sump 42/42 and Foundry 44/44 identical to base: the slot's `when` is false in every existing row and draws nothing). `rumour_keys: 46 cards + 15 lead-ins, missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0`, exit 0. V9 PASS: 1304 lines each, 13 keys once each at the same line in all three (996–1005, 1024, 1039, 1053), header identical, no edge spaces, quotes or placeholders, cordon help = black-market help in each language.
Text: zh cordon desc 被安保部门把守着 (draft 被安保把着), foundry rumour 今晚要把摊车推去铸造厂 (draft 把车推到…, the pack's foundry line says 推车); sump rumour 门口站着安保的人. ja as drafted.
**Status:** Success

### 20261130 06:35 - Step 4: Sim rows, tally, gate tooling
**Action:** `step4.py`: `tally` gains `inquiry` (last); 9 rows appended as planned at `runs[112..120]` (`N` = 112); `tools/matched.py` `EXCLUDED` rewritten as a multi-line dict keeping row 59 and adding 112–115 with the planned reason. Snapshot `<S>/snap4` (`cmp` = worktree). Checks: new rows alone (scratch copy keeping `runs[112:]`) at own counts and at `--runs 4000`; V10 (scratch copy with rows 112–114 `locked: -1`); full `run --runs 4000 --digest --tally` on the snapshot; `matched.py sim.json <S>/s4-run.txt <S>/base-run.txt`; V4 no-lock copy (`nolock.py` removes the two `run_end` `if` blocks); V5 ButcherHunt `--with`; V6 lint; V11 (`v11.py`).
**Result:**
- New rows: no row FAIL at own counts nor at 4000 (the coverage "never offered" FAILs of the reduced copy are the missing other rows, not these).
- V10: locked 92 < 131 < 176 of 300 (security 80 / 0 / -80), each > 0 (probe: 85 / 137 / 167; mins 50 / 90 / 110 hold with margin).
- Full run: `ef-sim night_expeditions: all checks passed`. Digests i < 112: Sump 42/42, Foundry 44/44 identical; Annex 19 moved (2 identical: rows 28, 29), Commissary 5/5 moved — identical to Step 2's set.
- `matched.py`: `existing table rows identical: 112/112`, `matched pairs: 20, excluded Annex rows: 5`, `gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS`, exit 0.
- V4: no-lock copy, digests 112/112 identical to base (Sump 42, Annex 21, Foundry 44, Commissary 5): every digest move is the lock writes (memory `lockdown.*` + night-log line).
- V5: ButcherHunt output `cmp`-identical to base (25 digests, `all checks passed`).
- V6: `0 error(s), 30 warning(s)`, sorted WARN lines identical to base.
- V11: `inquiry` 0.00 on all 90 Sump/Foundry rows; > 0 on rows 112–114 (0.26 / 0.25 / 0.26) and on baseline Annex smg/shotgun (0.31–0.34); `pack_baton` careful 0.00, greedy 0.00, **finisher 0.02** (plan bound ≤ 0.01 on "the 3 pack_baton rows"; see Deviations).
**Status:** Success

### 20261130 06:50 - Step 5: Docs
**Action:** New `docs/lockdowns.md` (Who the Precinct counts | The inquiry, with the standing table and the night-10 worked line | The blackout | The cordon card | What a shut area does | Save keys | Testing it). Edits: `docs/README.md` and `README.md` doc tables (Lockdowns row); `README.md` Install item 1 (EF with area lockdowns) and the Annex bullet ("Kill the Precinct's people there and it is taped off for a few days."); `docs/reputation.md` (cordon bullet in § Standing map cards, inquiry length by standing); `docs/commissary.md` (§ Being seen paragraph "A guard killed opens the precinct's inquiry", § Save keys row `memory:night_expeditions:lockdown.ne_commissary`); `docs/non-lethal.md` (soft takedowns open none, finishing does, machines none); `docs/extending.md` (pools table: cordon borrows `word_black`; `security` tag paragraph with the `lockdown(night_expeditions:ne_annex, investigation)` read; "Every intel pool" bullet: other packs' areas can show the cordon card from their `word_black`); `docs/testing.md` (EF requirement sentence after the `bag_space` line, rows `112–120` table line, tally list `inquiry` and twenty-one counters, matched § five excluded rows); `docs/balance.md` new `## Lockdowns` (inquiry share per row from the 4000-run tally, frequency, V10 numbers, cordon twin 117/118, neutrality).
**Result:** V12: `lockdown|inquiry` count ≥ 1 in each of the 9 files (lockdowns 26, README 1, ../README 2, reputation 4, commissary 4, non-lethal 3, extending 6, testing 6, balance 9). Choice label checked against en.csv (`ne_surrender_finish` = "Put them down" for both finish choices); save key form from EF `docs/memory.md` (`lockdown.AREA`, AREA without the pack, `REASON:LAST_DAY` entries). Anchors used (`#the-cordon-card`, `#the-inquiry`, `#save-keys`, `#lockdowns`, `#standing-map-cards`) exist.
**Status:** Success

### 20261130 07:05 - Step 6: Full suite
**Action:** `git rev-parse master` = 97cf973 = `M0`: master did not move, no re-baseline (`M1` not taken; `B` = 112, `K` = 30 stand). Final pack files `diff -r`/`cmp` identical to `<S>/snap4`, on which V1–V11 ran (Step 4). V1 own counts: `run --digest --tally` (no `--runs`). V13: NE `dotnet build -c Release` with absolute `-p:GameManaged`, `-p:ZohApi`, `-p:ZohApi2`, `-p:InstallDir=<S>/ne-install/`, and `-p:SelfTests=true` to `<S>/ne-install-st/`; ZF ScanCheck built in scratch from `ZohFramework/tests/ScanCheck` (absolute `-p:GameManaged`) on both. Extra (brief's standing checks; EF unchanged by this plan): EF `tests/Sim` and EF release builds plain / `SelfTests` / `DevTools` from the 6c7fe76 export into scratch, ScanCheck on each; EF sample pack lint. `tools/zoh_members.py <ZF>`. Source-hygiene grep over added JSON/tool lines (projex ids, labels, line numbers, step banners).
**Result:**
- V1: `--runs 4000` and own counts both `ef-sim night_expeditions: all checks passed`.
- V2 `matched.py`: 112/112 table rows identical, gate +3.27 pp PASS, exit 0. V3: Sump/Foundry digests identical; moves only Annex (19) / Commissary (5). V4: no-lock copy 112/112 identical. V5: ButcherHunt identical. V6: 0 errors, 30 warnings identical. V7: `rumour_keys` missing 0 / never said 0 / mismatches 0, exit 0; `zoh_members` problems 0, exit 0. V8: 5; combat 1, events 2, areas 2; areas 5; kit 1; combat 1; events 2. V9 PASS. V10 92 < 131 < 176. V11 as Step 4. V12 ≥ 1 each.
- V13: NE plain and SelfTests build 0 warnings 0 errors (DLL 53248 / 55296 bytes); ScanCheck each `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`, exit 0. Nothing installed into the game's `Mods` folder (its NE `areas.json` still dated Nov 29). Worktree `bin/`, `obj/` removed.
- EF `tests/Sim`: `All checks passed`. EF plain/SelfTests/DevTools builds 0/0; ScanCheck each 0 / 0 / none. `SampleArea` lint 0/0.
- Hygiene grep: no hits.
- No docs numbers changed: no extra commit.
**Status:** Success

### 20261130 - Close: J1 text review (close-projex, orchestrator's request)
**Action:** Read the 10 keys, header and 3 rumour lines in en/ja/zh against the pack's terms (保安局/執行官/第9別館/耐爆扉/闇商人/荷台/売店; 安保部门/执法者/九号附楼/防爆门/夜市小贩/配给站). Placeholders: none in any new line (all three). Two edits:
- en `ne_lockdown_investigation_desc`: "… one of its old officers dead on the floor. Officers on the blast doors …" → "… Uniforms on the blast doors …" (the word twice in two sentences).
- zh `ne_lockdown_investigation_desc`: 在账面上 → 名义上 (账面 is book-keeping, "on the books" of accounts; 名义上 is the idiom for "on paper").
ja unchanged: plain-form narration, street speech in the rumours, terms as the pack's.
**Result:** 2 lines changed, same key, line and meaning; checks re-run on the final files (walkthrough).
**Status:** Success

## Deviations

- Start-execution status change committed on the ephemeral branch, not on `master`: the orchestrator forbids editing the NE main checkout (a dirty main checkout blocks closes). It reaches `master` with the squash.
- Checks ran on files-only snapshots of the worktree in scratch (`<S>/snap1`…`snap4`, each `cmp`-identical to the worktree's pack files after the step), not on the worktree itself, so a 6-minute sim run never raced the next step's edits. Step 1's snapshot reproduced base exactly, so the copy is faithful.
- Step commit subjects use the workflow's `projex: step N - …` form instead of the plan's conventional subjects; the landing subject is composed at close.
- V11 bound "≤ 0.01 on the 3 Annex `pack_baton` rows": row 30 (`pack_baton finisher`) reads 0.02. The finisher bot puts down the people it knocked out, which the plan's own rule counts (N2: "finished after … being subdued"); careful and greedy `pack_baton` (the non-lethal rows) read 0.00. The bound was written for non-lethal play; behaviour is as designed, nothing changed.
- ja/zh text: native rewording of some drafts (Steps 2, 3 entries); meaning, keys and order as planned.

## Issues Encountered

- Working files are CRLF here (autocrlf) though `grep` showed none; the first edit script failed its anchor asserts on that and touched nothing. The scratch helper reads with LF and writes back each file's own endings.
- Two step commit subjects were over 72 characters; lint rolled them back, reworded.

## Data Gathered

**Lockdown rules as shipped:** tag `security` on `ne_enemy_enforcer`, `ne_enemy_sergeant`, `ne_enemy_commissary_guard`, `ne_enemy_riot_frame`, `ne_enemy_lockdown`. Counter `run.kills_security`: lethal deaths of tagged people (`#security && #human`): killed outright (`!hit.soft`), or finished after surrender or subdual. Annex `run_end` and Commissary `run_end`: `run.kills_security > 0` → lockdown `investigation`, `val.lockdown_days` = 2 (1 at security ≥ 50, 3 at ≤ -50), night log line. Annex `blackout` live while `news(stationWideBlackout)`. Cordon card `word_cordon` (Sump, Foundry; pool `word_black`, 50%) while `lockdown(night_expeditions:ne_annex, investigation) > 0 && game.rep.black_market < 50`.

**Inquiry share per night (tally `inquiry`, 4000 runs):** Annex careful / greedy: handmade 0.13 / 0.13, `smg-5med` 0.31 / 0.32, shotgun 0.32 / 0.32, knife 0.01 / 0.01, `pack_baton` 0.00 / 0.00, finisher 0.02, random 0.01, delver 0.43. Commissary `smg` lifter 0.11, greedy 0.45; `smg-large` 0.14 / 0.51. Sump/Foundry 0.00 (90 rows). Annex open share for one who takes it whenever open: smg careful ~ 1/(1 + 0.31 × 2) = 62%, handmade ~ 79%.

**Lock length by standing (rows 112–114, 300 nights, own count):** locked 92 / 131 / 176 at security 80 / 0 / -80.

**Cordon twin (rows 117 / 118, Foundry `smg-5med` careful, intel, 4000):** 36.2 / 21.5 vs 40.5 / 20.7 cleared / KO: on its days the card displaces a room tip (intel_max 3).

## User Interventions
