# Execution Log: Cover and guard

> **Status:** Complete
> **Started:** 20261203 01:44
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611291839-cover-and-guard-plan.md
> **Parent:** 2611291839-cover-and-guard-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611291839-cover-and-guard

## Pre-Check Results

```
PASS  Plan is committed (913bc13 projex(revise): cover and guard - guard odds 75/60/40)
WARN  Working tree has 3 uncommitted change(s)
```

WARN: the three are untracked files another session owns (two content-expansion imagine docs, a workshop description draft); left alone, and the worktree keeps them out of this execution. Status commit on master: 183ebbf.

## Steps

### 20261203 01:45 - Step 0: Worktree, base, M0
**Action:** `projex-worktree` → `<work-root>` = `NightExpeditions/.projexwt/2611291839-cover-and-guard` (branch `projex/2611291839-cover-and-guard` off master 183ebbf). `ef-sim` rebuilt from a `git archive` of EF `main` efb4d8d into the scratch folder (`dotnet build tools/EfSim -c Release`: 0 warnings, 0 errors); no EF checkout touched. Base snapshot `snap0` = `git archive` of NE 183ebbf (= e101f57 plus the plan's status line). Started in the background on snap0: `lint` → `base-lint.txt`; `run --runs 4000 --digest --tally --checks` → `m0.txt`; `run --digest --tally` (sim.json's 2000) → `m0-2000.txt`; ButcherHunt (f9c8ae1) `run . --with snap0 --digest` → `base-bh.txt`. Assumptions read at the sites:
- A1 ✓ `enemy_attack` close-in branch reads `self.close` (combat.json `enemy_attack`).
- A2 ✓ EF `check` sets `run.natural` and `run.total` (natural + mod) before outcomes (EF `src/Core/Builtins.cs`, check builtin; `docs/effects.md` § die).
- A3 ✓ `attack.#TAG` is the attack of the intent being done (EF `docs/expressions.md`); 0 outside one, so an attack-less enemy falls back on `self.#melee_style`.
- A4 ✓ NE `brace` intent gives `braced` `to: "self"` from the enemy's `do`. Enemy status stats read as `target.STAT` (EF `docs/expressions.md`: "Statuses' stats are included").
- A5 ✓ the bots already read `val.intent_ends.heavy`.
- A6 drift: 163 rows (last: 163 `shooter` tight Foundry). **12** bots carry the cover rule, not 8: `careful shooter coder greedy delver finisher doser doser_p trader wary steadier steadier_p` (`trader` from Deal, `wary` from tight rooms, `steadier`/`steadier_p` from steady-nerve: all careful-family copies). `lifter` has no cover rule. The new rows append as 164-167.
- A7 ✓ `room.tight` exists (tight rooms closed).
- A8 ✓ EF `ExpeditionRun` sorts `uses` with `OrderBy` (ascending).
- A9 reaches (closed melee-model plan's measured facts table): shiv 3, box cutter 4, skinning knife 4, kitchen knife 5, combat knife 5, pipe 5, crowbar 6, hatchet 4, tazer 3, stun baton 6, cleaver 5, machete 9, stun gun 4 (d3). Guard DC by `val.guard_dc`: crowbar / stun baton / machete 6; kitchen knife / combat knife / pipe / cleaver 9; shiv / box cutter / skinning knife / hatchet / tazer / stun gun 13.
- Base lint (snap0): `0 error(s), 4 warning(s)` (two `zh.csv` placeholder notes and two others, all pre-existing).
**Result:** Worktree and tools ready. M0 runs in the background; its numbers are logged under Step 3 beside M1 when they finish.
**Status:** Success

### 20261203 01:50 - Step 1: Values and statuses (with Step 6's text)
**Action:** Scripted exact-match edit (scratch `rep.py`: anchor count checked before writing, CRLF kept). `rules.json` values after `melee_reach`: `melee_blow`, `close_blow`, `cover_blow` (4), `guard_def` (4, +1 with a second blade), `guard_dc` (6 / 9 / 13 by reach, a tight room drops a bar to 9), `guard_vs`, `blocked`, each with the plan's comment. `melee_mod` gains `+ (target.opened ? 3 : 0)` with a comment (the counter makes a guard a melee job rather than a second cover; it pays on a swing, never a shot). Statuses after `exposed`: `guarding` (turns 1), `opened` (turns 2). `room.tight` exists, so the tight-room term stays. Size 84418 → 87038. Step 6's CSV rows written now (10 keys appended to en, ja, zh in the plan's order and text, CRLF kept: 1377 → 1387 lines each) so the new statuses' names resolve and every commit lints clean.
**Result:** V1: `lint --strict` `0 error(s), 4 warning(s)`, identical to base-lint (diff empty). V8: the 10 keys at lines 1378-1387 in all three files.
**Status:** Success

### 20261203 01:52 - Step 2: `enemy_attack` reads cover and guard; the pinned line
**Action:** Scripted exact-match edit of `combat.json` (5 anchors, CRLF kept, 39540 → 40529): close-in branch of `enemy_attack` and the `charge` intent each gain the `ne_cover_pinned` line when `player.in_cover`; the check's dc becomes `player.defense - val.cover_blow + val.guard_vs` with the plan's comment above it; failure: `val.blocked` → `ne_guard_block` (self, `run.$guard_weapon`, tone good) first, the cover miss line only when `!val.close_blow`, the block sound on `val.blocked || (player.in_cover && !val.close_blow)`, then `val.blocked` gives the attacker `opened` and adds `run.blocks` (commented: tally only).
**Result:** V1 `lint --strict` `0 error(s), 4 warning(s)`, same as base. V3: dc line 1 match; `ne_cover_pinned` 2 sites; `val.blocked` 3 reads (line, sound, opened). Self-verified the outcome logic: `blocked` sits in `failure` only, needs `guard_vs > 0` (guarding and a close blow), a natural above 1, and a total that met the unguarded dc, so a natural 20 (auto-pass) never counts; a guard clears cover, so `cover_blow` is 0 whenever `guard_vs` is not.
**Status:** Success

### 20261203 01:53 - Step 3: Cover's info; M1 launched
**Action:** `combat.json` `cover` gains `"info": [ { "text": "ne_action_cover_info" } ]` (40529 → 40588). Step 6's text was already in (Step 1). Snapshot `snap1` = snap0 with the worktree's `ExpeditionFramework/`, `Localization/` and `sim.json` copied over (`diff -r -q` clean); M1 (`run snap1 --runs 4000 --digest --tally --checks` → `m1.txt`) started in the background. Its line is logged with M0's once both finish.
**Result:** V1 `lint --strict` same as base (`0 error(s), 4 warning(s)`).
**Status:** Success

### 20261203 01:54 - Step 4: The Guard action, the opened info, HUD
**Action:** Scripted exact-match edit. `combat.json` (40588 → 42659): `guard` action after `cover` as in the plan (tactics, `when: any_enemy(target.close)`, `uses` best `#melee #in_hand` ordered by `val.guard_dc`, `do` clears cover and counts `run.guards`, check d20 vs `val.guard_dc`; pass: win cue, `run.guard_def`, `run.$guard_weapon`, `guarding`, `ne_guard_up`; fail: fail cue, `ne_guard_fail`), comments name the rejected alternatives (a guard that always held; Nerve/tiers on a preparation roll) and that `run.guards` is tally-only; `melee` info gains `{ "when": "target.opened", "text": "ne_info_opened", "tone": "good" }`; `combat_start` and `combat_end` each clear `guarding` beside the cover and exposed clears. `areas.json` (37821 → 37908): HUD third row `player.guarding` → `ne_status_guard` after the cover part.
**Result:** V1 `lint --strict` same as base. V3: `"id": "guard"` 1 match in combat.json; `"guarding"` and `"opened"` statuses in rules.json.
**Status:** Success

### 20261203 01:56 - Step 5: Bots, rows, tally (runs launched)
**Action:** `sim.json` (84050 → 91765, CRLF kept). (a) The cover rule's condition in **12** bots (every bot that had it; plan said 8, then 9 with `trader`: `wary`, `steadier`, `steadier_p` are careful copies added since) becomes `val.scene.combat && val.intent_ends.aimed_shot > 0 && player.in_cover == 0 && val.coin` (scripted, 12 anchors). Snapshot `snap2` → M2 started. (b) Scripted (scratch `step5b.py`): guard rule `{ "when": "val.scene.combat && val.intent_ends.heavy > 0 && player.guarding == 0 && val.coin", "pick": ["guard"] }` right after the cover rule in 11 bots (all with the rule but `shooter`): careful, coder, greedy, delver, finisher, doser, doser_p, trader, wary, steadier, steadier_p. Info bots appended: `careful_oldcover` (careful with the old heavy + aimed cover rule, no guard rule) and `careful_noguard` (careful with the new cover rule, no guard rule). Rows 164-167 appended: Foundry `smg-5med` seed 1092 and Sump `knife` seed 999, each with both info bots. `tally` += `guards`, `blocks`; `expect.offered` += `guard` (after `cover`). `tools/matched.py` unchanged (no Annex rows). Snapshot `snap3`.
**Result:** `lint --strict` same as base. Probe `run snap3 --runs 200 --digest --tally`: guards / blocks per night fire in every blade row (e.g. Foundry smg careful 0.73 / 0.17, Sump knife careful 0.60 / 0.09, Annex knife careful 0.29 / 0.03) and are 0.00 / 0.00 in the two info-bot pairs; the 15 FAIL lines at 200 runs are memory floors sized for long chains (rival, ledger, locked) and `never offered: antitoxin`, all sample-size; judged at 4000. M3 (`run snap3 --runs 4000 --digest --tally --checks` → `m3.txt`) started.
**Status:** Verifying (M2, M3 pending)

### 20261203 02:10 - Step 3 and Step 5 measurements: M0-M3
**Action:** All four 4000-run measurements (`run <snap> --runs 4000 --digest --tally --checks`) finished; `python tools/matched.py sim.json <run>` from each snapshot; per-row moves by scratch `delta.py` (KO and cleared, by row index). M0 also at sim.json's 2000 (`m0-2000.txt`) and ButcherHunt on snap0 (`base-bh.txt`).
**Result:**

M0 gate +3.75 pp; base (snap0); all checks passed, 84 WARN; at 2000 +3.92 pp, with the known row-49 FAIL (`memory.rival_beaten` / `rival_soft` floors at 2000, luck); ButcherHunt `all checks passed` (25 digests)
M1 gate +4.11 pp; largest KO moves runs[36] Foundry smg-5med greedy: 42.1 → 45.9, runs[42] Foundry handmade careful: 33.7 → 37.1, runs[53] Foundry smg-5med careful: 22.8 → 25.8 (mean ΔKO +0.73, sd 1.02, against M0)
M2 gate +3.34 pp; largest KO moves runs[20] Sump knife greedy: 42.2 → 36.7, runs[88] Sump ranch greedy: 33.9 → 29.3, runs[89] Sump chem greedy: 44.0 → 40.0 (mean ΔKO −0.98, sd 1.47, against M0; −1.71 against M1)
M3 gate +4.48 pp; largest KO moves runs[79] Foundry laden greedy: 40.4 → 44.9, runs[90] Sump fence greedy: 27.3 → 23.7, runs[160] Foundry smg-5med steadier_p: 34.8 → 38.2 (mean ΔKO +0.73, sd 1.20, against M0; +1.71 against M2)

- M3 at 4000: `all checks passed`, 0 ERROR/FAIL, 101 WARN (84 before): the +17 are the two info bots' copied rules that never fire (8 each) and `bots.wary[6]` (the guard rule in a bot whose only row, 154, carries no blade); the rest are the same never-picked rules shifted one index by the inserted guard rule. Each of the other 10 bots' guard rule fires.
- **Gate at 4000: +4.48 pp, PASS.** No ladder rung applied (C7, J3: cover stays at no help against close blows, guard DCs 6 / 9 / 13, guard +4).
- Info rows: runs[163] (`careful_oldcover`, Foundry smg) 28.0% cleared / 25.5% KO equals M1's runs[8] exactly; runs[164] (`careful_noguard`) 33.6% / 21.9% equals M2's runs[8]; runs[165] / [166] (Sump knife) 17.3 / 16.3 and 21.9 / 14.4 equal M1's and M2's runs[10]. M3's runs[8] (careful, guards) 27.9 / 25.5, runs[10] 17.5 / 16.0. So, for the careful player: the cover nerf alone (M0 → M1) cost 2.2 pp cleared and 1.6 pp KO on the Foundry SMG row; taking cover only against aimed shots (M2) more than won that back (+3.4 cleared, −2.0 KO against M0); and the bots' guard rule (guard on a coin against a telegraphed heavy blow) costs about what the old cover habit did (M3 ≈ M1). A turn spent guarding is a turn not shooting, and the knife's guard fails 40%; the gate rises because the Annex rows lose more to it than the Foundry rows. Reported as a design note, not tuned (the plan binds the gate only).
- V7 tally (M3): `guards` / `blocks` are 0.00 / 0.00 in exactly the rows with no blade in hand (`fence`, `fence-lamp`, `smg-noblade` kits) or a bot without the rule (`shooter`, `lifter`, the four info rows); above 0 in every other row (e.g. runs[8] 0.78 / 0.13, runs[10] 0.66 / 0.10, runs[11] Annex knife 0.30 / 0.05; random rows ~0.64 / 0.08). Mean over rows 0.58 guards and 0.09 blocks a night.
- Row numbering: the plan's A6 renumber — the appended rows are `runs[163]`-`runs[166]` (0-based, as testing.md numbers them); the Step 5 entry's "164-167" counted from 1.
**Status:** Success

### 20261203 02:17 - Independent verification of Step 2 (verify-projex, depth 2, Opus)
**Action:** A verify-projex sub-subagent checked Step 2 against the plan, given only plan, step, worktree and branch.
**Result:** **Verified.** Diff of a4110ec matches the five sites in plan order; `lint --strict` 0 errors / 4 warnings on an archive of a4110ec and on the worktree; V3 counts 1 / 2 / 3; logic checked against EF `docs/effects.md` § Check (`blocked` only on a miss, never on a natural 20; `cover_blow` and `guard_vs` never together; `guarding` adds no defence itself); reran `matched.py` on M0 / M1 (+3.75 / +4.11, as logged); ButcherHunt on the Step 2 snapshot passes. Not testable in the sim: which log line and sound show (J2, in game). Its note on run conditions: the step was already committed when it ran, and Step 7's docs were being edited in the worktree meanwhile (Step 2's lines unchanged since).
**Status:** Success

### 20261203 02:17 - Final runs at sim.json's 2000, ButcherHunt
**Action:** `run snap3 --digest --tally --checks` (2000) → `m3-2000.txt`; `matched.py`; ButcherHunt (f9c8ae1) `run . --with snap3 --digest` → `final-bh.txt`.
**Result:** 2000: gate **+4.55 pp PASS**, `all checks passed` (row 49's rival floor held on this dice stream), 101 WARN. ButcherHunt: `all checks passed` (V2, C9); 18 of 25 digests changed: its gun rows lose (e.g. `bh_hunt` gun hunter 41.8% → 34.1% cleared, KO 25.5% → 31.4%; `bh_ambush` gun 60.6% → 52.7% cleared), its melee rows are unchanged; the Butcher's blows now ignore cover. Re-measure is the ButcherHunt plan's. Correction to the measurements entry: the gate rises because the Foundry rows lose more to the change than the Annex rows (Foundry KO 46.60 → 48.10, Annex 42.85 → 43.63 over the 20 pairs), not the other way round.
**Status:** Success

### 20261203 02:18 - Step 7: Docs (all but the balance refresh)
**Action:** Scripted exact-match edits (CRLF kept). `rules.md` § Fighting: new **Cover** and **Guard** bullets after *Running away*; tight-rooms bullet notes *Guard* is still offered; the enemy-lines bullet says a shot that misses into cover uses the cover-miss line and a turned blow its own line; § Nerve "on aiming, taking cover or guarding". `melee.md`: tight-rooms bullet (guard offered, a long weapon at 9 there); new `## Guard` before § Stun weapons (rule, DC bands with the game's weapons, why an action); the game's weapons table gains a `Guard DC` column (from A9's reaches); For modders gains a **Guard** bullet. `extending.md`: the lines sentence, "(with cover and a guard, below)" in the `enemy_attack` contract, and a new paragraph (which attacks are blows, `close_blow`, `cover_blow`, `guard_vs`, `blocked`, `opened` in `melee_mod` for packs replacing it, own-roll intents keep cover's flat +4, tag thrown and shot attacks). `testing.md`: rows `163–166`, a **Cover and guard** special-row note (the 12 bots' cover rule, the 11 guard rules, `wary`'s unfired rule, the two info bots), tally thirty-four → thirty-six with `guards` and `blocks`. `balance.md`: new `## Cover and guard` at the end (four-run table, gate +3.75 → +4.48 at 4000 / +3.92 → +4.55 at 2000, the info-row table, the reading, the tally, ButcherHunt).
**Result:** Docs written; balance.md's existing tables are refreshed next (delegated).
**Status:** Success

### 20261203 02:28 - Step 7 (part 2): balance.md refreshed from the final run
**Action:** Parsed `m3.txt` (table, tally, `--checks`), `m3-matched.txt`, `m3-2000.txt` and, for comparison, `m0.txt` / `m0-2000.txt` into scratch `balance-refresh/rows.json` (`parse.py`); every figure checked against M0 to tell the ones the margin-tiers refresh had made current (refreshed) from older records (kept). 149 exact-match replacements in `docs/balance.md` (`apply.py`: every anchor checked to occur once, and above `## Cover and guard`, before any write; CRLF kept). Size 63221 → 64420 bytes, 803 lines, 803 CRLF; § Cover and guard byte-identical; 57 hunks, 197 / 187 lines.
**Result:**
- Refreshed, by section: headline table (0.5 rounding), the knife-only line (17.5 / 36.5 / 42), a pointer from the headline to § Cover and guard; side passages (rows 58–60, `branch_trap` 0.50, paid 5 / 12 / 9%, "34% and 41.5% above"), offer rate 11.7% (11–13% per row); Foundry against the Annex (both tables, +4.48 / +4.5 rounded, clears 3.7 less, random rows about 78%, weak kits 16–62%, 17 of 20 pairs, the three exceptions now all random rows; `pack_baton` pushing is +0.3); Combat consumables (table, keep 29% and 36%, 265 credits a night); Plated gun against blade (table and prose: 21 to 24 points, 79% / 36% against 84% / 28%, the comparisons with rows 4, 8, 10, 43); Commissary job (row 72, 182 food credits); Carried load (both tables, per-step bullet rewritten: 3 to 5 pp a step, about 2 in the Sump careful and the Foundry shotgun careful, clears 3.1 pp lower for two steps; light and heavy bullets; spotted 0.54 pushing); Trade kits (table, twins, bullets, the target's "50% cleared, about 11%"); Trade eye (table, "Beside them", matching rows 110 / 111, "now +1.1 and +0.8", Chemist bullet rewritten: dust is within noise in both areas now, with the earlier +2.1 / -0.2 kept as a record; band bullet rewritten); Other six trades (table, row 130, hydroponic +0.7 / -0.1, rock bottom's "0.1 at most" kept as a record with today's -1.2 beside it, band bullet rewritten); Lockdowns (`inquiry` table, 0.26, cordon card 32.7 / 24.8 against 35.2 / 24.8); Trade nights: dealing (table, water 16.2 / 15.9 → 17.1 / 17.2, 14.40 credits, buy-outs 0.30 to 0.53 and their moves, lamp moves, ceiling, fence bounds, floor rewritten to the new figures); Tight rooms (the every-room-tight table and its bullets, pinned warnings 2.1–3.2, `tight_fights` 0.02 or less in the Commissary).
- Kept as records, as the margin-tiers refresh kept them: Deeper finds, Patrols, the "+3.27 ... then" intel sentence, consumables' "two to three nights" rationale, "keeps 39%" and "Before this pass", Plated "What they changed above", Commissary neutrality, all of Per-enemy distance, load neutrality, the 8000-run reruns and isolation runs, Lockdowns' 92 / 131 / 176 and neutrality, dealing's "from 0.41", "0.13" and "Rows that existed before", Tight rooms' gate history, Base / Now table, its prose and the side-passage and rows-65/68 records, the Commissary "0.25 → 0.27". § Nerve's tables and figures and all of § Margins kept as records (as instructed); § Nerve gains one closing paragraph naming them the run before cover and guard and giving today's figures: KO kept 80% to 92% (smoke row 81%), inside the 70–97% band; steadier gap +6.80 (+5.5 / +8.1) against +4.48.
- Unchanged by the run, left as written: tally-based lines whose values held (`branch_new_boss` 0.79–0.80, `tight_fights` 0.33–0.45 of 2.6–3.2 fights, unpinned warnings 0.53–1.0, the Commissary lifter rows, Lockdowns' one in four / one in eight / one in two).
- Findings the doc now states (caused by this plan: the cover change raised the Foundry SMG careful row's KO 23.9 → 25.5 and the Sump SMG careful row's 1.8 → 2.6, while the knife-armed trade rows barely moved): the dealing ceiling now holds for 5 of 9 Deal rows (Annex 136 / 137 are 1.1 / 1.9 under row 6, within noise; Foundry 139 / 140 are 3.1 / 4.0 under row 8, beyond the noise of two 4000-run rows); the Foundry trade-eye twins sit 2.7–4.1 under row 8 and the hydroponic Foundry twin 3.2 under; the fence's Sump twin (1.5%) now knocks out less than the Sump SMG row (2.6%), as its base row does; the Foundry fence trader (141) knocks out 0.6 under its no-dealing row (Buy them out ceiling: 5 of 6 hold, within noise), while every black-lamp row now holds its bar. The doc keeps "kept for a ceiling that fails" as written; whether any of this calls for tuning is the user's call.
**Status:** Success

### 20261203 02:28 - Step 7 (part 2) Complete
**Sub-steps:** 1 / 1 (balance.md's existing tables; the other docs and § Cover and guard are the coordinator's entry above)
**Status:** Success
**Notes:** No tuning applied. § Margins untouched; § Nerve only appended to. Findings above for the coordinator.


### 20261203 02:38 - Independent verification of Step 5 (verify-projex, depth 2, Opus)
**Action:** A verify-projex sub-subagent checked Step 5 against the plan, given only plan, step, worktree and branch.
**Result:** **Verified.** `sim.json` valid JSON, CRLF throughout; all 12 cover-rule bots carry the new condition, 11 the exact guard rule right after it (`shooter` none, `lifter` neither); `careful_noguard` = careful minus the guard rule and `careful_oldcover` = that plus the old condition (scripted equality); `runs[163..166]` equal `runs[8]` / `runs[10]` but for the bot; tally and `expect.offered` as planned; `matched.py` on M0-M3 +3.75 / +4.11 / +3.34 / +4.48; its own rerun of the committed pack at 4000 is byte-identical to `m3.txt`; V7 as logged (142 rows above 0, lowest runs[72] 0.07 / 0.01; 25 rows 0.00 / 0.00, all unable to guard). Flags, not defects: `wary`'s guard rule can never fire (harmless WARN; kept so every careful copy plays the same rule); the guard roll passed 65.6% (runs[8]) and 66.2% (runs[10]) against the knife's 60% at DC 9. Checked here: `--checks` shows cover at DC 6 passing 84.5% on runs[9] against 75% on the die, so the excess is the sim's area luck (50, rerolling low faces; 0-15% in the game), not a stronger weapon.
**Status:** Success

### 20261203 02:39 - Final verification and quality review
**Action:** V1 `lint --strict`: `0 error(s), 4 warning(s)` (= base). V3: dc line 1, `"id": "guard"` 1, `"guarding"`/`"opened"` 2. V4: 4 `^M[0-3] ` lines in this log. V5 / V6: M3 `all checks passed`, gate +4.48 PASS (4000); +4.55 PASS at 2000. V7 as above. V8: the 10 keys at lines 1378-1387 in en, ja, zh. V9: `Guard` in rules.md 2, melee.md 7, balance.md 1, testing.md 2, extending.md 0 → fixed: the cover-and-guard paragraph names the player's *Guard* and links melee.md § Guard (now 1). V2 / C9: ButcherHunt `all checks passed`. Reviewed the whole branch diff for comment hygiene: pack comments name no projex documents, labels or line numbers; each rationale comment names its rejected alternative (cover taking 2 more, a guard that always held, Nerve and tiers on a preparation roll, a second cover rather than a melee job). Spec compliance: C1-C9 met (C5's J1 native read and C2-C4's J2 in-game check go to the human). Cleanup: nothing untracked in the worktree; snapshots, ef-sim build and run outputs stay in the scratch folder outside every repo.
**Status:** Success
