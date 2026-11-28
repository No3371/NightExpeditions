# Execution Log: Combat consumables for Night Expeditions

> **Status:** Complete
> **Started:** 20261127 02:33
> **Repo Root:** NightExpeditions/.projexwt/combat-consumables (checkout holding base `feat/combat-consumables`)
> **Plan File:** .projex/2611270222-combat-consumables-plan.md
> **Parent:** 2611270222-combat-consumables-plan.md
> **Base Branch:** feat/combat-consumables
> **Worktree Path:** NightExpeditions/.projexwt/combat-consumables/.projexwt/2611270222-combat-consumables

## Pre-Check Results
```
PASS  Plan is committed (091a66a projex(plan): add combat-consumables)
PASS  Working tree is clean
PRE-CHECK PASSED
```

Initialization: plan status → In Progress committed on base (e28752f). Worktree created by `projex-worktree` on branch `projex/2611270222-combat-consumables` from `feat/combat-consumables`. Bootstrap: none needed in the worktree (pure data pack; no NE build — `InstallMod` hazard). ef-sim bootstrapped outside the repo in Step 1. Task tracking: no task tool in this environment; task list kept in the executor's session state.

## Steps
### 20261127 02:37 - Step 1: Bootstrap pinned ef-sim and capture baseline
**Action:** EF `main` = `d3b87048084d27f637832f5b99a7a79bf9e5a32a` (same as plan time). `git archive` of that SHA extracted to session scratch `cc/ef-pin` (read-only on EF; no EF build, edit or worktree). `dotnet build -c Release cc/ef-pin/tools/EfSim` → 0 warnings, 0 errors. Captured: `base-lint.txt`, `base-2000.txt` (`run --digest --tally`, 108.6 s), `base-rk.txt`, `base-zm.txt`, `base-mods.txt` (Mods/NightExpeditions listing).
**Result:** V0 ✓ — lint last line `lint night_expeditions: 0 error(s), 31 warning(s)` (exit 0); `grep -c '^digest runs\['` → 57; run exit 0 with `ef-sim night_expeditions: all checks passed`; base-mods non-empty (test exit 0). rumour_keys: `40 cards + 15 lead-ins ..., missing: 0, never said: 0, story mismatches: 0`; zoh_members: `15 lookups ..., problems: 0`.
**Status:** Success
### 20261127 02:43 - Step 2: Digest-neutral shared edits and the new statuses
**Action:** `rules.json`: `player.hit_mod` added to `values.shot_mod` and `values.melee_mod`; `effects.hurt` gains `blow` param + Numb soak + Alert knockout save (`n` kept first; comment extended: scalar binding, no-dice rule, blow, why the save lives here, `run.ko_saves` tally-only); `start_bleeding` Clean guard; bleeding tick Immune every-other-tick skip (`run.bleed_rest`); 11 statuses appended (wired, numb, high, bad_trip, surge, crash, alert, clean, immune, mending with `run.mend_left` heal budget, choking) with comments. `combat.json`: 4 player crit sites → `run.natural + player.crit >= 20`; `enemy_attack` hurt passes `"blow": 1`; enemy crit untouched. `events.json`: tainted-water `wade` failure skips `sick` while Immune (`ne_immune_no_sick`). `en.csv`: appended `# Combat consumables` block header + 17 Step-2 keys (11 status names, numb_soak, alert_save, clean_no_bleed, immune_no_sick, mending_tick, mending_done). Edits applied with a byte-exact Python replacer (CRLF preserved) because the REPL's file reader is intercepted by a context hook on large files.
**Result:** V1 ✓ `run --digest --tally` exit 0, `diff base-2000.txt step2.txt` exit 0 (byte-identical). V1b ✓ lint 0 ERROR (65 warnings = 31 baseline + 17 jp + 17 zh "missing" for the new keys; expected until Step 4). V14 ✓ `4`/`2`/`1`/`2`. V15 ✓ `1` (`rules.json:106`, the `hurt` damage line). Self-verified (Verify-Projex Encouraged, not Required): diff reviewed, every edit reduces to the old form when the new stats read 0.
**Status:** Success

### 20261127 02:49 - Step 3: consumables.json, wiring, English text
**Action:** New `ExpeditionFramework/consumables.json` (CRLF like its siblings): 9 dose `item_tags` + `tool` list; shared effects `crash_check` and `dose_bad_trip`; kit `consumables` with the nine actions per the plan table (take_stimulant, take_painkiller, snort_dream, inject_adrenal, crack_salts, throw_nightmare, inject_cleanser, inject_immune, inject_regen) and `on` hooks `turn_start` (guarded `self.#player`), `room_enter`, `combat_end` → `crash_check`. Comments carry the design notes (free vs turn-taking, no stacking, once-a-room dust, once-a-night salts, white stim clears drugs, every Immunivax genuine, machines don't choke, tally-only vars). `main.json`: include `consumables.json`; nine items appended to `debug_kit`. `areas.json`: template `kits` adds `consumables`; 10 HUD status parts after `player.steady`. `en.csv`: 35 more keys appended (9 labels + 9 infos + 17 dose lines) under the Step-2 block.
**Result:** V1 ✓ run exit 0, `diff base-2000.txt step3.txt` exit 0 (byte-identical; no baseline row carries the items, debug kit unused by the sim). V1b ✓ lint 0 errors; 135 warnings = 31 baseline + 52 jp + 52 zh "missing (en.csv has it)" — no other new warning. V16 ✓ `1`/`1`/`1`. Self-verified.
**Status:** Success

### 20261127 02:51 - Step 4: Japanese and Chinese text
**Action:** Appended to `jp.csv` and `zh.csv` the same block as `en.csv` (same header comment, same 52 keys, same order, same `{n}` placeholders), in each file's register (`（x{1}）` full-width parens, `体力が {0} 回復した` / `你恢复了 {0} 点生命` patterns from neighbouring heal lines). HUD names 2–4 CJK chars. No quoted entries.
**Result:** V2 ✓ lint exit 0, `diff base-lint.txt lint4.txt` exit 0 (back to `0 error(s), 31 warning(s)`, identical). V17 ✓ `ne_dose_regen` on the same line in all three (`1` distinct line number); all three CSVs 1024 lines. Self-verified.
**Status:** Success

### 20261127 02:57 - Step 5: Sim kits, bots and rows
**Action:** `sim.json` edited by a line-based Python script (no reformat; CRLF kept): kits `hm-dose` (= `handmade` items + DOSES) and `smg-dose` (= `smg-5med` items + DOSES); bots `doser` (7 DRUG rules + verbatim copy of `careful`, 32 rules) and `doser_p` (7 DRUG rules + copy of `greedy`, 32 rules); runs 57 (`ne_sump` hm-dose doser 999), 58 (`ne_foundry` smg-dose doser 1092), 59 (`ne_foundry` smg-dose doser_p 1091); 9 ids appended to `expect.offered`; tally gains `surges`, `crashes`, `ko_saves`. One missing comma between the new kits fixed in place before validation.
**Result:** V3 ✓ run exit 0, `all checks passed` count 1 (no ERROR/FAIL; only `never picked` WARNs on the copied careful/greedy rules, the same rules that never fire for careful/greedy). V4 ✓ `existing table rows identical: 57/57`, `existing digest lines identical: 57/57`, gate `+4.02 pp, bar +3.0: PASS`, exit 0. V5 ✓ `0`. V6 ✓ exit 0 — tally rows 57/58/59: surges 0.53/0.78/0.93, crashes 0.41/0.35/0.45, ko_saves 0.03/0.13/0.19. V13 ✓ `9`. Preview of Step 6 band at 2000: KO 57 2.3% vs twin 3 8.6% (ratio 0.27, below 0.40), 58 13.3% vs 8 22.1% (0.60), 59 23.8% vs 18 38.7% (0.62) → row 57 too strong, to tune in Step 6.
**Status:** Success

### 20261127 03:15 - Step 6: Balance at 4000 runs and tuning
**Action:** V7 on the Step-5 tree: `run --runs 4000 --digest --tally` (285 s). Band failed on row 57 only. To pick values without burning tuning rounds on full 5-minute runs, ran 8 scratch trials on a copy of the pack outside the repo with `sim.json` reduced to rows 3, 8, 18, 57, 58, 59 (reduced run reproduces the full run's rows exactly: 57 = 2.0% KO in both). Applied tuning round 1 to the tree (trial E): `rules.json` `numb` stat `numb: 2` → `1`; `consumables.json` `inject_regen` `run.mend_left` 6 → 4; `inject_cleanser` heal `dice(2, 6)` → `dice(1, 6)`. Surge left at +3 (see Deviations). Added `docs/balance.md` § Combat consumables (rows vs twins at 4000, the DOSES kit, the tuning, baseline rows carry no drugs); normalized its line endings to CRLF.
**Result:** Before tuning, 4000 runs: KO 57 2.0% vs 3 8.1% (0.247 ✗), 58 12.8% vs 8 22.3% (0.574), 59 24.2% vs 18 39.6% (0.611); gate +3.98 PASS. After round 1 — V7 ✓ `[(57, 3.7, 3, 8.1, 0.457), (58, 15.1, 8, 22.3, 0.677), (59, 29.0, 18, 39.6, 0.732)]` band PASS; `matched.py` on r4000: `gate: matched Foundry KO - Annex KO = +3.98 pp, bar +3.0: PASS`, exit 0. V4 re-run at 2000 ✓ `existing table rows identical: 57/57`, `existing digest lines identical: 57/57`, gate +4.02 PASS. V3 ✓ (all checks passed), V5 ✓ 0, V6 ✓ (surges 0.58/0.78/0.94, crashes 0.43/0.34/0.43, ko_saves 0.05/0.17/0.25). One tuning round used of three.
**Status:** Success

### 20261127 03:24 - Step 7: Docs and player text
**Action:** New `docs/consumables.md` (spoiler mechanics page, `[All docs](README.md)`): timing rules (turns, rooms, free vs action), a table per item (game id, tag, where, time, exact effect, duration, limits) with the tuned numbers, bad trip, the hit / crit / Numb / knockout-save / crash rules, every Immunivax and pure white counts as genuine, bandages/salve stay medicine, no new place to find the items, and a pointer to the tag table. `docs/README.md` and `README.md` Documentation tables: `Drugs and injectors` row. `README.md` Files table: `ExpeditionFramework/consumables.json` row; "What makes a night": **Drugs help, at a price.** bullet. `workshop/description.bbcode`: one `[*]` bullet in "What makes a night" (no version change). `docs/testing.md`: row `57–59` and tally list five → eight with the three new names explained (tally-only). `docs/extending.md`: new § "Making another pack's drug work" (nine tags, buttons, effects; give `tool`, not `medicine`), two "Where the numbers live" rows (drug statuses in `rules.json`, `kits.consumables` in `consumables.json`), and the note that patches replacing `values.shot_mod` / `values.melee_mod` / `effects.hurt` must keep `player.hit_mod`, `blow`, Numb and Alert.
**Result:** V10 ✓ no jargon in added en/README/Workshop lines (grep exit 1). V9 ✓ rumour_keys and zoh_members diffs exit 0. V11 ✓ 16 tracked changed files + `docs/consumables.md` (new, committed here) = the 17 Key Files, nothing else. V12: `test ! -e <wt>/../../Mods` exit 0; Mods/NightExpeditions listing diff exit 0 (nothing installed). EF checkout `git status --porcelain` is NOT empty (` M workshop/description.bbcode` modified 03:20:37, plus untracked `.projex/2611270226-combat-consumable-gaps-plan.md`, `2611270305-item-state-via-save-load-memo.md`, `2611270311-pool-liquid-filters-memo.md`): these belong to the other orchestrator working in EF; this execution only ran read-only `git rev-parse` / `log` / `archive` / `status` / `diff` there, and the EF diff holds none of this execution's text. J1/J4 (self): player text plain, present-tense, house tone; comments carry no projex ids and name the rejected alternatives. J2: jp/zh read faithful and short (agent reading; a native check is still worthwhile). J3 (in-game) left for the user.
**Status:** Success

## Deviations
- Scratch path: ef-sim pin and outputs under the session scratch subfolder `cc/` (`cc/ef-pin`, `cc/base-*.txt`) instead of `<s>/ef-pin`, to keep clear of other sessions' files in the shared scratch dir. No effect on results.
- Step 6 tuning order: plan says lower Surge first, then Numb, then Mending. Scratch trials showed Surge is not what makes row 57 too safe (trial A: Surge 3→2 left 57 at 0.247), while Numb + healing are (trial E passes with Surge kept at +3). Applied E: Numb 1, Mending 4 heals, cleanser 1d6 — all inside the plan's allowed ranges; keeps the white stim's "strong stim" design. Scratch trials ran on a copy outside the repo; only one tuning round touched the tree.

- en/jp/zh block header reads `# Combat consumables: drugs and injectors from the shop. HUD names, then what happens when they act` rather than the bare `# Combat consumables` (comment line only; same in all three files).
- README "What makes a night" bullet adds "a choking cloud" to the plan's example wording so nightmare dust is covered.

## Issues Encountered
- The REPL's file reader (`file().text()`, `edit()`) is replaced by a context-mode hook on large files (returns a stub). All edits went through byte-exact Python replacers/appenders in the session scratch dir that fail on 0 or >1 matches and keep CRLF. No file was damaged (plan file checked after the one `edit()` call: 49903 bytes, 1-line diff).
- EF checkout is not clean (other orchestrator's `workshop/description.bbcode` edit and three untracked `.projex/` files). Not caused here; only read-only git commands ran against EF. EF `main` still `d3b8704` at completion, so the pinned results stand.

## Data Gathered

Step 6 scratch tuning trials (reduced pack, 4000 runs, KO% doser vs twin, ratio; band 0.40–0.95):
- untuned: 57 2.0/8.1 0.247 | 58 12.8/22.3 0.574 | 59 24.2/39.6 0.611 ✗
- A Surge hit 3→2: 0.247 | 0.552 | 0.657 ✗
- B A + Numb 2→1: 0.284 | 0.623 | 0.664 ✗
- C B + Mending 6→4: 0.333 | 0.601 | 0.715 ✗
- D C + cleanser 2d6→1d6: 0.469 | 0.677 | 0.765 ✓
- E Numb 1, Mending 4, cleanser 1d6 (Surge 3): 0.457 | 0.677 | 0.732 ✓ ← applied
- F Mending 4, cleanser 1d6: 0.333 | 0.668 | 0.720 ✗
- G cleanser 1d6 only: 0.272 | 0.628 | 0.699 ✗
- H Surge 2, Mending 4, cleanser 1d6: 0.383 | 0.704 | 0.750 ✗

### 20261127 03:30 - Post-Plan: Completion checks
**Action:** Full suite on the final tree (V8): lint diff vs baseline exit 0 (V2); run --digest --tally exit 0, all checks passed (V3); matched.py 57/57 table + 57/57 digest identical, gate +4.02 PASS (V4); V5 0; V6 ok; V7 (post-tuning, 4000 runs) band PASS 0.457/0.677/0.732, gate +3.98 PASS; V9 identical; V10 no jargon; V11 17 Key Files exactly; V12 nothing installed; V13 9; V14 4/2/1/2; V15 1; V16 1/1/1; V17 aligned (1024 lines each). Spec compliance vs plan: SC1–SC8 met (SC8 caveat: EF status not empty, other orchestrator's). Quality review: confirmed `intent` defaults to `who: target` in EF `Builtins.cs` (A6). Cleanup: deleted the scratch tuning copies (`cc/tune*`); kept `cc/ef-pin` and the `cc/*.txt` captures (outside the repo) so V3/V4 can be re-run before close if EF `main` moves. Worktree has no untracked files.
**Result:** Plan and log → Complete.

## User Interventions
None.
