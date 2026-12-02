# Execution Log: Dual attack, as ruled

> **Status:** Complete
> **Started:** 20261203 03:37
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2612030254-dual-attack-ruled-plan.md
> **Parent:** 2612030254-dual-attack-ruled-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2612030254-dual-attack-ruled

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2612030254-dual-attack-ruled-plan.md

PASS  Plan is committed (e652a9f projex(revise): dual-attack-ruled ready, EF dual hands closed)
WARN  Working tree has 3 uncommitted change(s)
PRE-CHECK PASSED
```

WARN: 3 untracked files on master not from this execution (two `ne-content-expansion` imagine docs, `workshop/description - 複製.bbcode`); left alone. Worktree mode keeps base untouched.

Before execution: plan revised `Blocked` → `Ready` (e652a9f, EF dual-hand-items closed dc9de33; Q1-Q5 defaults accepted by the orchestrator). Start commit 47699d9.

## Execution Log

### 20261203 03:38 - Step 0: Worktree, ef-sim, M0, assumptions
**Action:** `projex-worktree` → `.projexwt/2612030254-dual-attack-ruled` (branch `projex/2612030254-dual-attack-ruled` from 47699d9). ef-sim built from EF `main` dc9de33 via `git archive` into scratch (`tools/EfSim`, Release, 0 warnings). M0 = `run --runs 4000 --digest --tally` → `m0.txt`; also sim.json default (2000) → `m0_2k.txt`. `lint --strict` → `lint0.txt`. ButcherHunt `run --with <work-root> --runs 4000 --digest` → `bh0.txt`. `careful`'s rule list → `careful-pre.txt` (3175 chars). `rowdiff.py` written as the plan gives it. (No `--checks` flag exists in this ef-sim: checks run by default.)
**Result:**
- V0: `matched.py` on m0 (4000): `gate: matched Foundry KO - Annex KO = +4.48 pp, bar +3.0: PASS`; on m0_2k (2000): +4.55 pp PASS. Both `all checks passed`; BH `all checks passed`.
- Lint: `0 error(s), 4 warning(s)` (the known ja/zh `ne_enemy_knifer_miss_0` / `ne_enemy_slag_bot_miss_0` placeholder warnings).
- Census: 27 kits, 15 bots, 167 rows, 36 tally names; pick lists 14 / 1 / 13 / 14 as planned; capable kits `handmade, random1, random2, hm-dose, light`; capable rows 31, the plan's list exactly.
- A1 ✓ EF docs: `uses.with` never the item itself (actions.md), `bind` item/with and `item_sound` (effects.md), `odds` piece with `"item": "with"` (actions.md). A2: `with` takes `each`/`where`/`order` (actions.md table); lint at Step 2 is the proof. A3 ✓ (NE `after_hit` tests `target.hp > 0`). A5 ✓ (`Scope.With` keeps `args` and `Paired`, ExpeditionRun.cs:113). A7 ✓ (EF walkthrough: `SameItem` ignores text handles but filters by reference, so two kit entries with id `gun` pair with each other, never with themselves). A9 ✓ (`opened` set at combat.json:144 in enemy_attack, read in `melee_mod` and info only).
- **A4 ✗ (in part).** `target.focused` reads fine, but EF moves the focus only in `EnsureFocus`, called from `BuildOptions` (ExpeditionRun.cs ~1295) and `Engage`: inside a press's `after`, the focus still points at the defeated enemy, which `any_enemy` / `for_each` skip (active enemies only). The plan's re-aim branch would never fire. Handling: Step 2 (deviation below).
- A6, A8: proven by M2 / M4.
**Status:** Success

### 20261203 03:51 - Step 1: Shared effects out of `shoot` and `melee`
**Action:** Scripted exact-match move (`step1.py`, CRLF kept): `shoot.do`'s 6 entries (with their comments) → `effects.shot_prep`; `shoot.check.failure`'s cond → `effects.shot_miss`; `melee.check.success`'s `swing_hit` with its non_lethal comment → `effects.blade_hit`; inserted after `swing_miss`. `shoot.do` = `[ { "shot_prep": {} } ]`, failure = `[ { "shot_miss": {} } ]`, melee success = `[ { "blade_hit": {} } ]`. combat.json 42659 → 43196 bytes.
**Result:** Diff reviewed: moved lines identical apart from a 2-space dedent; one new comment line pair on `shot_miss` (the plan gave none). Lint: `0 error(s), 4 warning(s)`, identical to lint0.
**Verification (V1, V2; self):** M1 (4000) → `m1.txt`: `cmp` byte-identical to m0.txt (table, digest, tally, checks). `matched.py … m1.txt m0.txt m0.txt`: `existing table rows identical: 167/167`, `existing digest lines identical: 167/167`, exit 0. rowdiff `none`: moved 0. C3 ✓.
**Status:** Success

### 20261203 04:04 - Step 2: Value, dual effects, three buttons
**Action:** rules.json: `dual_shot_pen` "3" with its comment after `melee_reach` (87038 → 87362 bytes). combat.json: effects `gun_sound`, `dual_second`, `dual_roll` after `blade_hit`; actions `dual_shoot`, `dual_swing`, `dual_mixed` in the fighting kit after `melee` (43196 → 51905 bytes). Scripted exact-match inserts, CRLF kept. SHOT / SWING / BLADE_ORDER written out in full.
**Deviations:**
1. **Re-aim (A4).** EF moves the focus only when it next lists the buttons (`EnsureFocus`), so inside a press's `after` the plan's `any_enemy(target.focused && …)` finds nobody (the focused enemy has fallen; `any_enemy` / `for_each` walk active enemies only). The plan's fallback (L2 shape: no re-aim) would drop the accepted Q5 default. Instead `dual_second`'s middle branch does the focus move itself: `for_each` over standing enemies, stopped after the first by `run.dual_aimed` (`where` is read per enemy, Builtins.cs `for_each`), `{ "focus": {} }` on it (the same enemy `EnsureFocus` picks: `enemies.FirstOrDefault(e => e.Active)`), then the roll if `arg.gun || target.close`, else "finds no one". Same outcome as the plan's design; pack data only. Comment names the rejected `target.focused` test.
2. **`run.tight_swings` on the dual swings.** `dual_swing` and `dual_mixed` count a press in a tight room, as `melee` does; without it the tally's "swings in tight rooms" would drop for every bot that now swings two-handed there. Tally only (not table or digest).
3. `dual_shoot`'s `uses` comment keeps the plan's first sentence only.
**Result:** V1: lint `0 error(s), 4 warning(s)`, identical to lint0 (after Step 3's text; A2 holds: `with` takes `each` and `where` reading `with.reach` / `with.loaded`). V3: `combat.json:9`, `rules.json:1`. Probe (scratch copy with Steps 4-5 applied, `--runs 200`): `duals` 2.2-7.3 per run on the capable named rows, `dual_seconds/duals` 0.79-0.93, 0.00 on N rows and non-capable rows; a scratch-only `dual_reaims` counter shows the re-aim branch firing (0.04-0.16 per run on the D rows).
**Status:** Success

### 20261203 04:04 - Step 3: Text
**Action:** Appended the plan's 8 keys to `Localization/{en,ja,zh}.csv` in the same order, CRLF (each file ended in CRLF before). en 126563 → 126918, ja 150628 → 150997, zh 122293 → 122641 bytes; 1395 lines each.
**Result:** V4: `ne_action_dual_*` / `ne_dual_*` at lines 1388-1395 in all three files. V1: lint `0 error(s), 4 warning(s)` = lint0. ja/zh drafts as written in the plan (orchestrator accepted Q4); J1 (native read) stays a human check.
**Status:** Success

### 20261203 04:08 - M2 (after Steps 2-3)
**Action:** M2 (4000) from a scratch snapshot of the worktree at Step 3's commit (`snap-m2`; runs from snapshots let later steps proceed while a run goes) → `m2.txt`.
**Result:** V5a: `rowdiff … m0.txt m2.txt random` → moved 13 `[0, 1, 2, 23, 27, 33, 35, 37, 38, 48, 54, 55, 56]`, outside 'random': `[]`, exit 0 (A6 ✓: an offered button no bot presses rolls nothing). Gate (`matched.py` with the snapshot's sim.json): **+4.45 pp PASS**. `all checks passed`. Top KO moves (pp): row 23 random 66.1 → 60.4 (−5.7); 33 random 65.3 → 60.0 (−5.3); 0 random 65.4 → 61.6 (−3.8); 35 random 78.0 → 75.9 (−2.1); 54 random 78.4 → 76.3 (−2.1). Mean over the 13: −1.92.
**Status:** Success

### 20261203 04:08 - Step 4: Bots press the dual
**Action:** `step4.py`: exact-string replacements in sim.json, counts asserted before any write: combat ×14, `lifter` ×1, plated ×13, tight ×14 (42 edits in 15 bots, `trader` included). 91765 → 92773 bytes. M3 (4000) and M3 at sim.json's default (2000) from snapshot `snap-m3`.
**Result:**
- V5b: `rowdiff … m0.txt m3.txt capable` → moved 31, exactly the plan's list `[0, 1, 2, 3, 5, 13, 15, 23, 27, 33, 34, 35, 37, 38, 39, 40, 41, 42, 44, 48, 54, 55, 56, 61, 74, 75, 76, 120, 128, 148, 156]`; outside 'capable': `[]`; the other 136 rows byte-identical (table and digest).
- V6 gate: **+4.22 pp PASS at 4000** (judged); **+4.07 pp PASS at 2000**. `all checks passed` at both. No ladder rung needed.
- Top KO moves (pp, 4000): row 23 random 66.1 → 60.4 (−5.7); 33 random 65.3 → 60.0 (−5.3); 13 handmade greedy 21.3 → 16.7 (−4.6); 0 random 65.4 → 61.6 (−3.8); 3 handmade careful 11.4 → 8.4 (−3.0) (128, its gunsmith twin, the same). Mean over the 31 moved rows: −1.78.
**Status:** Success

### 20261203 04:08 - Step 5: Kits, rows, tally, info bot
**Action:** `step5.py` (CRLF-aware: the worktree's sim.json is CRLF under `core.autocrlf`, LF in the index; the plan's "sim.json LF" holds for the index only): kits `dual-hm` (handmade's gun, 3 ammo, 3 bandages, a second identical `gun` entry in place of the knife: 2 in-hand entries, within EF's entry-count two-hand rule) and `dual-knife` (knife kit plus a second `combat_knife`) after `ranch-meat`; bot `careful_nodual` after `careful_noguard` = `careful-pre.txt` verbatim (asserted no `dual_`); 8 rows appended, each built from its twin row (area, seed, runs asserted) with kit/bot swapped; tally += `duals`, `dual_seconds`; `expect.offered` += `dual_shoot`, `dual_swing`, `dual_mixed`. 92773 → 97987 bytes; 29 kits, 16 bots, 175 rows, 38 tally names. M4 (4000) and M4 (2000) from snapshot `snap-m4` (= the worktree's sim.json, `cmp` same). ButcherHunt `--with snap-m4 --runs 4000` → `bh1.txt`.
**Result:**
- V5c: `rowdiff … m3.txt m4.txt none` → `rows compared 167, moved 0`, exit 0.
- V6: gate **+4.22 pp PASS (4000)**, **+4.07 pp PASS (2000)**: the same as M3.
- V7: `all checks passed` (4000 and 2000; no FAIL lines).
- V8: `duals` > 0 in 167-172 and in all 18 named-bot rows of a capable kit (1.28-3.69 a night); 0.00 in 173-174 and all 136 non-capable rows; `dual_seconds / duals` in 167-172: 0.797, 0.801, 0.908, 0.874, 0.878, 0.932 (all in [0.60, 1.00]). Random rows 0.51-0.65 duals a night.
- V9: rows 173 / 174 = M0 rows 3 / 42: table last 4 fields `4000 50.2% 11.4% 88.6%` / `4000 4.1% 34.7% 65.3%` identical, digest hashes identical too.
- V11 (C10): ButcherHunt `all checks passed`; only its 2 `random` rows (hunt and ambush, `gun+melee+weak`) changed; the named rows' bots name no dual id (its own plan's job).
- D rows vs twins (cleared / KO %, credits found, duals a night): Sump careful handmade 58.8/8.4 → two pistols 41.4/3.6 (100 → 80 cr, 3.55); Sump greedy 72.8/16.7 → 59.6/25.8 (121 → 108, 3.72); Foundry careful 5.4/33.5 → 5.0/21.7 (72 → 73, 3.68); Sump careful knife 17.5/16.0 → two knives 49.5/10.8 (24 → 75, 5.49); Sump greedy 36.5/41.9 → 79.2/14.2 (51 → 122, 6.90); Foundry careful 4.1/23.6 → 7.5/22.6 (17 → 42, 4.58).
**Status:** Success

### 20261203 04:30 - Step 6: Docs
**Action:** Exact-match edits, CRLF kept (sizes before → after: rules.md 34688 → 35852+, melee.md 8216 → 9813, extending.md 37831 → 38739, testing.md 36980 → 39224, balance.md 64420 → 69602).
- `rules.md` § Fighting: **Two weapons (dual attack)** bullet after Guard: the three buttons, who pairs (no gun of reach 6+, any melee weapon), shot -3 / swings free, both odds on the button, close-only swings, rounds/alarm/wear per gun, aim on one shot, exposed once, the second roll's target, opened +3 to both swings.
- `melee.md`: intro line points at *Strike with both*; § Guard: opened counts for both swings; new § Two weapons (both swing shapes, close only, the blade leads the mixed pair, re-aim, opened +3 to both, two blades guard +5).
- `extending.md`: "Where the numbers live" rows for `effects.shot_prep` / `shot_miss` / `blade_hit` and `values.dual_shot_pen`; a paragraph: `interactions.shoot.do` is now a one-call list, patch `effects.shot_prep` instead; the dual ids for another pack's bots.
- `testing.md`: EF requirement sentence (two hands, `bind` item/with, `item_sound`, `odds`); rows table `167–174` (after `163–166`); special-row note **Dual attack** (bot pick lists, which rows a weapon rule can move: the 31, `careful_nodual` floor, `expect.offered`); tally thirty-six → thirty-eight with `duals` / `dual_seconds`.
- `balance.md`: new § Dual attack (staged gate table, gate +4.48 → +4.22 at 4000 / +4.55 → +4.07 at 2000, D/N rows against twins, one bullet per shape, second-roll share, ButcherHunt note). Refreshed current tables and figures that quote moved rows: the opening table (Sump and Annex handmade) plus a pointer sentence; § Foundry against the Annex (20-pair and 9-pair table, +4.22, per-pair count 16 of 20, a line on the dual move); § Combat consumables row 61; § Carried load rows 74-76 with their twins and the per-step and "light helps" figures; § Trade kits / trade eye / other six trades twin cells, "beside them" line and the handmade floor (58.8 / 8.4); § Lockdowns handmade (14% / 13%) and random (2%) inquiry shares; § Tight rooms "every room tight" row 148; § Dealing ceiling (58.8 + 10, 8.4 − 3.0; same rows hold); § Nerve a "Since the dual attack" note (3 → 156 93% kept). Records of earlier changes (Patrols, Per-enemy distance, Tight rooms base/now, Nerve tables, Cover and guard runs) kept as records.
**Result:** V10: `dual` in every one of the five docs (docs/melee.md:1, docs/rules.md:1, docs/balance.md:13, docs/testing.md:10, docs/extending.md:3). No session labels in docs (grep).
**Status:** Success

### 20261203 04:32 - Completion
**Action:** Full verification re-read against C1-C10; quality review of the combat.json, rules.json, csv, sim.json and docs diffs; cleanup.
**Result:**
| Criterion | Evidence | Result |
|---|---|---|
| C1 offers | V3 (9 + 1 definitions); V8 (duals > 0 exactly on capable kits, 0 on the 136 others and on SMG/shotgun kits) | ✓ (J2 in game: human) |
| C2 rolls | dual_roll's SHOT mod `val.shot_mod - val.dual_shot_pen`, SWING = melee's; shot_prep per gun; aim cleared as planned; V8 second-roll ratio 0.80-0.93; re-aim branch fires (scratch probe) | ✓ (deviation 1: focus moved by the press) |
| C3 refactor neutral | M1 `cmp` = M0, 167/167 table and digest | ✓ |
| C4 two odds lines | two `odds` pieces per button, lint clean | ✓ (J2 look: human) |
| C5 text | V4 lines 1388-1395 ×3, lint 0 errors / 4 warnings = Step 0 | ✓ (J1 native read: human) |
| C6 isolation | V5a 13 random rows; V5b exactly the 31; V5c 0 moved | ✓ |
| C7 gate | M3 and M4 +4.22 PASS at 4000 (+4.07 at 2000); no ladder rung | ✓ |
| C8 rows and tally | 8 rows, V7 all checks passed, V8, V9 identical | ✓ |
| C9 docs | V10 | ✓ |
| C10 ButcherHunt | V11 all checks passed | ✓ |
Quality review: no dead code; comments present tense, rejected alternatives named (`target.focused` test, adv on dual shots, gun leading), no projex ids. Worktree clean apart from this commit; scratch snapshots and ef-sim build live in the session scratchpad, outside the repo. Not installed into the game.
**Status:** Complete
