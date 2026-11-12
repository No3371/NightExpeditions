# Execution Log: Night Reputation

> **Status:** Complete
> **Started:** 20261113 01:50
> **Repo Root:** NightExpeditionsReborn (base checkout)
> **Plan File:** .projex/2611130143-night-reputation-plan.md
> **Parent:** 2611130143-night-reputation-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditionsReborn/.projexwt/2611130143-night-reputation

## Pre-Check Results
```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditionsReborn
BRANCH=master
PLAN_REL=.projex/2611130143-night-reputation-plan.md

WARN  Plan is not committed to branch 'master' - commit the plan before proceeding
WARN  Working tree has 8 uncommitted change(s)

PRE-CHECK PASSED
```
- Plan-not-committed warning resolved: plan Status → `In Progress`, committed on `master` as `117723c` (`projex: start execution of night-reputation`).
- Dirty-tree warning: 7 other untracked `.projex/` idea/proposal docs in base checkout; left alone (worktree mode, orchestrator direction).

## Steps

### 20261113 01:50 - Setup: worktree, bootstrap, baseline
**Action:** `projex-worktree.ps1 <repo-root> projex/2611130143-night-reputation` → worktree at `.projexwt/2611130143-night-reputation` from `117723c`. Bootstrap: none needed (pack is JSON/CSV; NER csproj must not be built). Baseline: `ef-sim run <repo-root> --runs 4000` from framework `bdf3b12`, base checkout content = `e816a7b` (only `.projex/` differs), output → scratch `baseline.txt` (background).
**Result:** Worktree created on branch `projex/2611130143-night-reputation`. Baseline: see Data Gathered.
**Status:** Success

### 20261113 01:53 - Step 1: Flags the settlement reads
**Action:** Self-executed (scripted exact-string replacements, CRLF kept). `areas.json`: `area_no` 1/2/3 + `turf_lower` (Sump) | `turf_security` (Annex) | `turf_upper` (Foundry) appended to each `vars`. `enemies.json`: `ne_enemy_slag_leader.stats` gets `"rep_rev": 1` after `bribe` with the planned one-line comment. `combat.json`: `combat_end` won branch, inside `run.boss_fight` `then`, `run.rep_rev_boss = role.boss.rep_rev` right after `run.cleared = 1`. `events.json`: `run.rep_robbed` +1 in surrender `finish` (after ledger_greed add) and stranger `rob`; `run.rep_peddler = 1` as the peddler `enter`'s first entry.
**Result:** `git diff --stat`: 4 files, +9/−4. V1 lint `--strict` → `0 error(s), 0 warning(s)`, exit 0. Judgment: `rep_rev_boss` set is inside the `run.boss_fight` `then` list (diff context shows it between `run.cleared` and `run.searches` sets).
**Status:** Success

### 20261113 01:56 - Step 2: rep_settle helper and the five faction blocks
**Action:** Self-executed. `rules.json`: plan's comment block + `rep_settle` (params `n`, `home`, `spent`, `cur`) inserted after `ledger_log`, before the `spare` comment. `kit.json` `run_end`: after the `memory.ledger_debts` add (comma added), plan's comment, week-reset `if`, five `rep_settle` calls with their `reputation` branches (lower ±, black ±, security ±, upper +, revolution −), then `memory.rep_last_area = run.area_no`. Text copied verbatim from the plan; CRLF kept. Self-verified (Verify-Projex was Encouraged, not Required).
**Result:** +75/−1 over 2 files. V1 lint `--strict` → 8 errors, all `missing text ne_rep_*` (keys land in Step 4; expressions, params, faction names and memory read/write all pass). V4: `"reputation":` count 8, all in `kit.json`; memory names `rep_week`, `rep_gain_lower|black|security|upper`, `rep_last_area` (plus `memory.rep_gain_` prefix inside the plan's own `memory.rep_gain_<faction>` comment — prose, not a name). J1: only two new `dice(` calls, both in `rep_settle` inside `arg.n != 0`. J3: chance `40 + min(30, noise*5) + home - min(30, spent/5)`, halved for gain on same `area_no` before `clamp(…,10,90)`; amount `clamp(n*(74+dice(1,51))/100, -150, 150)`; gain → `cur >= 100 ? 0 : min(out, max(0, 200 - spent))`; loss uncut — matches C2/C3.
**Status:** Success

### 20261113 01:58 - Step 3: Reads — peddler, patrol, talk-down
**Action:** Self-executed, `events.json` only. Peddler `enter`: plan's comment + two `if`s (`game.rep.black_market >= 50 && !run.peddler_robbed` → `peddler_friendly = 1` + `ne_event_peddler_regular`; `<= -50` → `peddler_wary = 1` + `ne_event_peddler_cold`), placed after the six `run.peddler_*` resets and immediately before the existing `cond` (see Deviations). Patrol `enter` → list of hint + two `if` lines (`ne_event_patrol_hunting` at `<= -50`, `ne_event_patrol_lax` at `>= 50`); `wait.check.dc` → `"game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8"` with a one-line comment carrying the plan's parenthetical. Standoff: plan's comment + `talk_down` choice (when `game.rep.security >= 50 && all_enemies(target.#enforcer)`, check d20 dc 7, success say | failure say + `fight_now`) between `smokes` and `bait`.
**Result:** +32/−2. V1 lint `--strict` → 16 errors, all `missing text` for this plan's 16 keys (Step 4); no parse/expression/tone errors. J2: every hunk sits behind a `game.rep.X >= 50` / `<= -50` guard, or (patrol DC) a ternary whose default is the old constant 8 → identical at standing 0.
**Status:** Success

### 20261113 02:00 - Step 4: Text (en + zh)
**Action:** Self-executed. Appended the plan's section (`# Reputation: …` header + 16 keys in plan order) to `en.csv` with the plan's English wording unchanged, and the same header + 16 keys to `zh.csv` with written Chinese; CRLF kept. zh terms aligned with existing lines: peddler's cart `手推车` (as `ne_event_peddler_intro`), Foundry `铸造厂`, Annex `附楼` (as `ne_annex_title` 九号附楼), security `安保部门`, underlevel `下层区`; amount shown as full-width `（{0}）`.
**Result:** +17/+17 lines. V2: 16 keys in `en.csv`, 16 in `zh.csv`; 0 non-ASCII lines in `en.csv`; all 8 `ne_rep_*` zh lines carry `{0}`. V1 lint `--strict` → `0 error(s), 0 warning(s)` (zh ↔ en parity included). J4: each zh line is a translation of its en line, same placeholder.
**Status:** Success

### 20261113 02:04 - Step 5: sim.json row 28, README, gates
**Action:** `sim.json` (LF file, kept LF): comma after row 27, row 28 appended verbatim from the plan (Annex, random kit, random bot, seed 2005, carried memory, rep expects). `README.md`: new `## The city hears` after `## The rival` (mapping table, settle rule in player terms, three reads with thresholds, memory names, neutral at 0); `## Testing` "last four rows" → "last five rows" + a paragraph for the fifth memory row and the scratch-copy checks; `## Differences` bullet. Gates run from framework `bdf3b12` with `--no-build` (EfSim already built by the baseline run).
**Result:**
- V1 lint `--strict` → `0 error(s), 0 warning(s)`, exit 0.
- V3 `run <work-root> --runs 4000` → exit 0, 28 `^ne_` rows, `all checks passed` (row 28 memory expects hold; same 12 pre-existing bot WARN lines as baseline). Re-run once: output byte-identical (`cmp`) → deterministic.
- V5 → **over the ±1 gate**: 9 of 27 rows have a delta > 1 point, max 1.9 (row 20 cleared −1.9; row 14 cleared +1.8; rows 9/20 KO ±1.6). Mean |delta| 0.6. Noise-floor control (not in plan): `master @ e816a7b` copy with every row seed +100000, 4000 runs, vs the baseline → max 2.6, mean 0.6, 8 rows > 1. Same magnitude as the change's drift, so the drift is RNG resequencing, not a play change (J1/J2 hold). Per plan Notes § Table drift: reported, content not retuned.
- V6 (scratch A, security/black market +80, rows 1–3, offered `talk_down`/`counter`/`wait`) → exit 0, all checks passed.
- V7 (scratch B, both −80, offered `counter`/`wait`) → exit 0, all checks passed.
- V8 (scratch C, `rep.lower_level` 150, carried Sump row, expect `rep_gain_lower` 0) → exit 0, passed. Negative control (not in plan, scratch D = C at standing 0) → `FAIL runs[0]: memory.rep_gain_lower should be 0, got 200`: the ceiling is what makes V8 pass, and the weekly budget caps at 200.
- V9 `git diff master -- sim.json` → only row 27's last line (comma) and 3 added lines.
- V10: `^## The city hears$` 1, `rep_gain_security` 1, `reputation` 4 matches; 0 non-ASCII lines.
**Status:** Partial — every gate passes except C11's ±1 table bound (see Issues Encountered).

### 20261113 02:06 - Completion
**Action:** Spec compliance C1–C13 against the delivered diff; quality review of every hunk; scratch copies A–E removed from the scratchpad (outputs kept there, uncommitted); worktree `git status` clean.
**Result:** C1–C10, C12, C13 met (evidence in Steps 1–5). C11 partially met: ±1 bound exceeded by RNG resequencing within the measured noise floor (Issues Encountered); deferred to audit, not retuned per plan Notes § Table drift. Quality review: no dead code, names match plan, comments present-tense with hazards/rejected alternatives and no projex labels; the peddler same-visit friendly-line overlap is noted. Plan and log Status → Complete; `> **Log:**` added to plan header.
**Status:** Success

## Deviations
- Step 3 peddler reads: plan text places them "after the `run.rep_peddler` set from Step 1 and before the existing `cond`". The `enter` list resets `run.peddler_wary` to 0 between those two points, so placing the reads directly after `rep_peddler` would make the cold branch's `peddler_wary = 1` dead. Placed after the resets and immediately before the `cond` (satisfies both of the plan's anchors' intent); one sentence added to the code comment naming the hazard.

- README `## Testing`: changed the existing "The last four rows" to "The last five rows" (required by the new row; plan named only an added paragraph).
- README table: upper level +0.5 is listed for any Foundry boss (as the code and C5 do: `run.turf_upper && run.cleared`), so the slag leader moves both upper level (+) and revolution (−).
- Two controls beyond the plan (seed-shifted master run, standing-0 copy of V8) to judge V5 and V8; scratch only.

## Issues Encountered
- C11 (±1 point vs baseline) not met as written: 9/27 rows exceed it, max 1.9. A reseeded run of unchanged master differs from the baseline by up to 2.6 (8 rows > 1), so a 4000-run row's sampling noise exceeds the ±1 bound by itself; the gate is tighter than the sim's resolution once any `run_end` draw reshuffles a row's stream. No content retuned. Audit should judge C11 against the noise floor.
- Plan V4's `Select-String 'memory\.rep_[a-z_]+'` also matches `memory.rep_gain_` inside the plan-supplied `run_end` comment (`memory.rep_gain_<faction>`), giving 7 strings instead of 6; the six real names are exactly the planned ones.
- Behaviour note (as planned, not a defect found by gates): at black market ≥ 50 the regular's line sets `run.peddler_friendly = 1`, so the existing friendly `cond` branch can fire on the same visit (30%) and add its own line.

## Data Gathered

### Baseline (master `e816a7b`, framework `bdf3b12`, `--runs 4000`)
Exit 0, 27 `^ne_` rows, `ef-sim night_expeditions_reborn: all checks passed`; 12 pre-existing `WARN sim.json: bots.careful|greedy[n] never picked an option` lines; packing 6/0 failed, loot 2/0 failed. Kept in scratchpad `baseline.txt` (not committed). Rows (cleared / knocked out / extracted) recorded for the V5 compare at Step 5.

### V5 per-row deltas (after − baseline, cleared / KO / extracted, points)
1 −0.8/+1.1/−1.2 | 2 −0.2/+1.2/−1.2 | 3 −0.7/−0.8/+0.7 | 4 +1.4/−0.6/+0.5 | 5 +0.2/−0.1/+0.1 | 6 +0.8/+0.4/−0.4 | 7 −0.7/−0.2/+0.2 | 8 −0.2/+0.5/−0.6 | 9 +1.2/−1.6/+1.6 | 10 −0.2/−0.1/+0.1 | 11 −0.4/+0.5/−0.6 | 12 +0.2/−0.1/+0.1 | 13 +0.2/0/0 | 14 +1.8/−0.6/+0.5 | 15 −0.2/+0.5/−0.5 | 16 −0.3/+0.4/−0.4 | 17 −0.6/+1.0/−1.1 | 18 −1.4/+0.7/−0.7 | 19 +0.9/−0.9/+0.9 | 20 −1.9/+1.6/−1.5 | 21 −0.8/+1.1/−1.2 | 22 +0.8/−0.1/0 | 23 +0.6/−0.2/+0.2 | 24 −0.3/+0.5/−0.4 | 25 +0.2/0/0 | 26 −0.8/+0.4/−0.4 | 27 +0.7/0/0. Row 28 (new): 8.2/76.1/23.9.
Noise floor (master reseeded +100000 vs baseline): max 2.6, mean 0.6, 8 rows > 1.

## User Interventions
