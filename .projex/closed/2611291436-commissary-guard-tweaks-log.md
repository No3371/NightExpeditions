# Execution Log: Commissary guard tweaks

> **Status:** Complete
> **Started:** 20261129 15:00
> **Repo Root:** NightExpeditions (main checkout)
> **Plan File:** .projex/2611291436-commissary-guard-tweaks-plan.md
> **Parent:** 2611291436-commissary-guard-tweaks-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611291436-commissary-guard-tweaks

## Pre-Check Results

```
REPO_ROOT=<NightExpeditions>
BRANCH=master
PLAN_REL=.projex/2611291436-commissary-guard-tweaks-plan.md

WARN  Plan is not committed to branch 'master' — commit the plan before proceeding
WARN  Working tree has 4 uncommitted change(s)

PRE-CHECK PASSED
```

- Plan-not-committed: resolved, plan committed to `master` (`44575ee`, orchestrator-approved), status → In Progress (`a7fa205`).
- Uncommitted changes: 4 untracked files (two imagine docs, the plan itself, `workshop/description - 複製.bbcode`); left alone per caller rules. Worktree mode keeps base untouched.
- Base: NE `master` `576d1e4` + plan commits; EF `main` `cf18f42`.
- Bootstrap: none needed (no gitignored deps; ef-sim runs from the EF main checkout, NE builds use absolute `-p:` paths and scratch InstallDir).

## Steps

### 20261129 15:05 - Step 1: Room-2 guard and stockroom cover
**Action:** `ExpeditionFramework/areas.json` rooms comment rewritten as planned; `commissary_stock.enter` + `set run.commissary_cover 2` + `if run.depth >= 2 && dice(1, 100) <= 15 + 5 * run.alarm → event commissary_watch`; `commissary_floor.enter` + `set run.commissary_cover 0` before its unchanged `cond`. `ExpeditionFramework/events.json` `commissary_watch`: comment rewritten (stockroom source, cover, bolt not eased); `commissary_hide.info` → `cases` (`run.commissary_cover > 0` → `ne_commissary_watch_hide_info_stock`, else `ne_commissary_watch_hide_info`); `dc` → `val.sneak_dc - run.commissary_cover`. Text exactly as plan.
**Result:** V12 `areas.json:1`, `events.json:1` ✓. CRLF kept (`file`: CRLF only). Lint below (after Step 3).
**Status:** Success

### 20261129 15:08 - Step 2: Seen and fought costs
**Action:** `areas.json` `ne_commissary` cost comment replaced with plan's 8-line text; `run_end` + `set run.commissary_fought = run.fights > 0` before the `if`; security `value_x100: "run.commissary_fought ? -150 : -75"`, lower_level `value_x100: "run.commissary_fought ? -350 : -300"`, each `night_log` a `cases` (fight key first, `args ["run.$rep"]` on both). "Spotted means seen…" bullet kept.
**Result:** V11 count `2` ✓.
**Status:** Success

### 20261129 15:10 - Step 3: Text in en, ja, zh
**Action:** Script (scratch, CRLF-preserving) inserted `ne_commissary_watch_hide_info_stock` after `ne_commissary_watch_hide_info`, and `ne_commissary_rep_security_fight`, `ne_commissary_rep_lower_fight` after `ne_commissary_rep_lower`, text verbatim from plan, in all three CSVs. Self-executed (no do-projex: 3 lines × 3 files).
**Result:** New keys at lines 1180, 1189, 1190 in every file; 1208 → 1211 lines each, CRLF. V4: equal counts; same key per line (only line 1, the per-file `#` header comment, differs, as on base); placeholder sets equal except the two pre-existing `ne_enemy_knifer_miss_0` / `ne_enemy_slag_bot_miss_0` (identical on base); new ja/zh lines have no `,` after the key and no `"`; `{0}` on both fight lines in all three. V1 lint (worktree): `0 error(s), 31 warning(s)`; WARN set sorted-diff vs fresh base lint: empty; also identical to the planner's `base-lint.txt`.
**Status:** Success

### 20261129 15:11 - Step 4: Tally counter
**Action:** `sim.json` `tally` + `"commissary_fought"` after `"commissary_spotted"` (17 names).
**Result:** Tally header of the worktree run ends `commissary_spotted commissary_fought` ✓.
**Status:** Success

Steps 1–4 committed together as `fccc0a3` (plan: "do Steps 1–3 before the first lint, or commit 1–3 together"; Step 4 rides with them as the same behaviour change).

### 20261129 15:40 - Step 5: Run the gates and take the numbers
**Action:** From the EF main checkout (`main` `2d35a76`, code = `cf18f42`, see Deviations): `dotnet run -c Release --project tools/EfSim -- run <work-root> --runs 4000 --digest --tally > <scratch>/run.txt` (exit 0, 4m20s), same on `<repo-root>` (base, plan-only commits over `576d1e4`) → `base2.txt` (exit 0). Refs: `grep '^ne_' base2.txt | head -71`, `grep '^digest runs' base2.txt | head -71`; `python tools/matched.py sim.json run.txt ref-table2.txt ref-digest2.txt`. Also V5 `rumour_keys.py`, V9 `zoh_members.py <ZohFramework master>`, V8 NE builds (plain, `-p:SelfTests=true`, absolute `GameManaged`/`ZohApi`/`ZohApi2`, scratch `InstallDir`), V10.
**Result:**
- V2: `ef-sim night_expeditions: all checks passed`; `loot: 5 case(s), 0 failed`; `packing: 6 case(s), 0 failed`; tally header includes `commissary_fought`; sim WARN set (56 lines) sorted-identical to base.
- V3: `base2.txt` byte-identical to the planner's `base.txt` (`cmp` clean); `matched.py` → `existing table rows identical: 71/71`, `existing digest lines identical: 71/71`, `gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS`, exit 0. Digest diff limited to `runs[71]`–`[73]`.
- V5 `rumour_keys.py` exit 0 (`missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0`); V9 `zoh_members.py` exit 0 (`problems: 0`).
- V8: both builds exit 0, `0 個警告 0 個錯誤`.
- V10: EF `git status --porcelain -- src tools tests docs` empty; HEAD `2d35a76` (doc-only over `cf18f42`).
- Numbers (rows 71–72), identical to the plan's probe:

| Row | Cleared | KO | Extracted | Fights | Items | Drop credits | Spotted | Fought |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| lifter (71) base | 0.0% | 0.1% | 100.0% | 0.10 | 5.79 | 1.32 | 0.21 | — |
| lifter (71) new | 0.0% | 0.0% | 100.0% | 0.12 | 5.76 | 1.51 | 0.25 | 0.11 |
| greedy (72) base | 99.2% | 0.6% | 99.4% | 0.75 | 9.83 | 15.22 | 0.44 | — |
| greedy (72) new | 99.0% | 0.7% | 99.3% | 0.80 | 9.82 | 15.83 | 0.46 | 0.46 |
| row 73 new | 0.0% | 0.1% | 100.0% | 0.12 | 5.72 | 1.50 | 0.25 | 0.11 |

  Per run: lifter security −0.75 × 0.14 − 1.5 × 0.11 = −0.27, lower −3.0 × 0.14 − 3.5 × 0.11 = −0.805 → −0.81, food 5.76 × 18.5 = 107; greedy −0.69, −1.61, food 182. Stamps 0.16 / 0.27 a night. Perk step (20 pts): lower ~25 / ~12 jobs, security ~74 / ~29.
- Digests: `runs[71]` `ba24dac7…` → `81e53760…`; `runs[72]` `0e4db7de…` → `7c8e8dfd…`; `runs[73]` `84ec6468…` → `bde88aa2…`. Expected: the room-2 guard roll and the cover change the RNG stream and outcomes of every Commissary row; rows 0–70 never enter the Commissary.
**Status:** Success

### 20261129 15:50 - Step 6: Docs
**Action:** `docs/commissary.md`: intro (stockroom back), rooms table (room-2 guard), guard's round (room 2 `15 + 5 × alarm`, room 1 quiet), hide row (sneak DC 2 lower in the stockroom), alarm ("the next guard"), Being seen → Seen | Fought columns (−0.75/−1.5, −3/−3.5) with both log lines each, "fought replaces seen" sentence, scale paragraph per Design § Cost table (loud Annex night; ledger cap; −1 to −5; ~1800/~2100 credits; 27/14 and 7/6 jobs per perk step). `docs/balance.md` § The Commissary job: table adds `Food credits / run` and `Fought`, rows 71–72 from Step 5; lifter note (guard from room 2); Credits (107 / 182, drops 16, stamps 0.16 / 0.27); Reputation (formula, shares one in four / one in nine careful, every seen night fought pushing, perk steps 25/12 lower and 74/29 security, anchors, room-2 guard's small share of the rise); Neutrality (rows 0–70, rows 71–73 moved). `docs/reputation.md` rows 22–23 split + "higher amount instead" sentence. `docs/testing.md` "seventeen", `commissary_fought` entry, lifter note "from room 2". Self-verified (verify-projex marked Encouraged; a deterministic J3 script replaces the cross-read it was meant to guard).
**Result:**
- J3 (script over `run.txt` and `balance.md`): every cell of rows 71–72 equals the run value / formula → `J3 PASS`; prose figures (107, 182, 16, 0.16, 0.27, 25, 12, 74, 29) match the script's raw values.
- V6: no output (grep exit 1). A first draft of the balance.md last Reputation sentence quoted the old amounts and tripped V6; reworded to avoid citing them.
- V7: `areas.json:5`, `balance.md:1`, `testing.md:1`, `sim.json:1`; `15 + 5`: `areas.json:1`, `commissary.md:1` — all ≥ 1.
- Repo-wide grep (outside `.projex`) for old amounts / "shop floor only" claims: none left; README / docs/README rows carry no numbers.
- All four docs keep CRLF.
- J1: ja/zh lines are the plan's text verbatim; read natively, same register and faction names as neighbours (保安局 / 下層区画, 安保部门 / 下层区), full-width punctuation, `（{0}）`.
**Status:** Success

## Deviations

- EF `main` is `2d35a76`, not `cf18f42`: one commit adding `.projex/2611291440-butcher-blocker-reads-and-end-plan.md` only (`git diff --stat cf18f42 HEAD` = that file). EF code, tools and tests equal `cf18f42`; V10 holds in substance. Not this execution's commit; left alone.
- Step commit subject: `stage-n-commit`'s lint rejects `projex: steps 1-4 - …` (`type-boundary`); used `projex: step 1 - …` with the body naming Steps 1 to 4.
- No task-list tool in this environment (no TaskCreate); the log and plan step order served as the checklist.

### 20261129 15:55 - Completion
**Action:** Full verification re-checked against the plan's suite; quality review of the full diff; cleanup.
**Result:**
- Criteria: C1 ✓ (V12, V2, V3) | C2 ✓ (V12, V1; in-game info line is J2, needs the game) | C3 ✓ (V11, V2: fought 0.11 ≤ spotted 0.25, 0.46 ≤ 0.46; in-game log lines are J2) | C4 ✓ (V4, V1, J1) | C5 ✓ (V2, V3 71/71 + 71/71) | C6 ✓ (V7, J3) | C7 ✓ (V6, V7) | C8 ✓ (V1 31 warnings, V5, V8, V9, V10).
- Docs-only commit after the lint/sim runs (Step 6) touches no file the linter or sim reads, so V1–V3 stand.
- Quality review: diff matches the plan text; `run.commissary_cover` reset on the floor so a floor watch after a stockroom never inherits the −2; `val.sneak_dc` / `val.home_dc` / `rules.json` untouched (pieces 3–4 bind to them); names stable: `run.commissary_cover`, `run.commissary_fought`, `run.commissary_spotted`, keys `ne_commissary_watch_hide_info_stock`, `ne_commissary_rep_security_fight`, `ne_commissary_rep_lower_fight`.
- Cleanup: removed worktree `bin/`, `obj/` (from V8 builds) and scratch `ne-install/`, `ne-install-st/`; `git status --porcelain --ignored` empty. Scratch sim outputs (`run.txt`, `base2.txt`, refs) kept outside the repo for close.
- Not run here: J2 (in-game check of the fight log lines and the stockroom hide info; ef-sim stubs NightLog and does not render info) — for the user after install.
**Status:** Success

## Issues Encountered

- None blocking. V6 caught a historical-comparison sentence in the first balance.md draft; reworded (Step 6).

## Data Gathered

## User Interventions
