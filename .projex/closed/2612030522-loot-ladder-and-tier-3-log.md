# Execution Log: Loot Ladder and Tier 3 (dormant)

> **Status:** Complete
> **Started:** 20261203 07:14
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2612030522-loot-ladder-and-tier-3-plan.md
> **Parent:** 2612030522-loot-ladder-and-tier-3-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2612030522-loot-ladder-and-tier-3

## Pre-Check Results
```
PASS  Plan is committed (2192501 projex: add plan - loot-ladder-and-tier-3)
WARN  Working tree has 3 uncommitted change(s)
PRE-CHECK PASSED
```
WARN: the 3 changes are untracked files not from this execution (two NE content-expansion imagine docs, a workshop description draft). Left alone; worktree mode never touches the base checkout.

## Steps

### 20261203 07:14 - Step 0: Worktree, build, baseline
**Action:** Plan status → In Progress on master (6ac6f91). Worktree `projex/2612030522-loot-ladder-and-tier-3` from master 12c9338 (news merged). ef-sim pinned: `git archive` of EF `main` at 663241461545a18dcbb0889a3257671b3901c9a0 (dc9de33 dual hand items + a projex doc commit) into the scratch folder, `dotnet build -c Release` there (ef-sim finds the framework four levels above its binary, so it builds in place, not with `-o`). That binary serves every run of this execution. Ran: `efsim run <work-root> --runs 4000 --digest --tally > base.txt`; `efsim run <work-root> --digest --tally > base2000.txt` (sim.json default 2000); `efsim lint <work-root> --strict`; `efsim run ButcherHunt --with <work-root> --runs 4000 > bh_base.txt`; copied loot.json/areas.json to `ef0/`; saved `rowdiff.py` (scratch).
**Result:**
- Base: 189 rows (0–188; the news merge added 175–188), "all checks passed"; `loot: 5 case(s), 0 failed`.
- V1 (4000): `gate: matched Foundry KO - Annex KO = +4.22 pp, bar +3.0: PASS` (matched set Annex KO 43.45, Foundry KO 47.67). G0 = +4.22.
- V2: lint 0 errors, 4 warnings (the ja/zh placeholder warnings). W0 = 4. (`--strict` exits 1 on warnings; that is the baseline.)
- BH baseline exit 0.
- 2000-run baseline: see Step 0 addendum below when it lands.
**Status:** Success

### 20261203 07:14 - Step 1: Worth tool
**Action:** Wrote `tools/loot_worth.py` (stdlib only, LF). VALUES read from the game's item factories in an `ilspycmd -p` decompile of Assembly-CSharp (each `Add("<id>", …)` factory's `unitValue`/`SetValue`); TABLE_MEANS = assumption A1's list. Outputs `worth`/`share`/`night`/`careful` lines and `--check` as specified. Check (c) counts mass per gated entry (entry-level), so a Foundry-gated entry reached at another area is caught wherever it sits.
**Result:** V3 `python tools/loot_worth.py <S>/ef0` exit 0:
```
worth ne_tier0 area=1 23.0
worth ne_tier1 area=1 40.3
worth ne_tier1 area=2 42.4
worth ne_tier2 area=2 74.9
worth ne_tier2 area=3 55.1
worth ne_arms area=0 96.4
share ne_tier0 area=1 supplies=0.214 arms=0.000 cards=0.000 sump_water=0.214 sump_food=0.143 core_below=0.000
share ne_tier1 area=1 supplies=0.196 arms=0.065 cards=0.022 sump_water=0.065 sump_food=0.000 core_below=0.000
share ne_tier1 area=2 supplies=0.205 arms=0.068 cards=0.045 sump_water=0.000 sump_food=0.000 core_below=0.000
share ne_tier2 area=2 supplies=0.000 arms=0.409 cards=0.182 sump_water=0.000 sump_food=0.000 core_below=0.000
share ne_tier2 area=3 supplies=0.000 arms=0.265 cards=0.118 sump_water=0.000 sump_food=0.000 core_below=0.000
night ne_sump deeper_avg=15.0 items=274 jackpot_mean=150
night ne_annex deeper_avg=14.8 items=508 jackpot_mean=450
night ne_foundry deeper_avg=14.8 items=496 jackpot_mean=750
```
Against the proposal: tier0@1 23.0 ✓, tier1@1 40.3 ✓, tier1@2 42.4 ✓, tier2@2 74.9 (74.7, +0.2 ✓), tier2@3 55.1 (54.9, +0.2 ✓), arms 96.4 ✓; night items Sump 274 ✓, Annex 508 ✓ (507 ±3), Foundry 496 ✓ (494 ±3). C1 met. A1 holds (the tool reproduces every before-figure with A1's means). `--check` on ef0: `check slices: ok`. A2: every Step 4/5 id has a game factory (`system_module_overclock` 100, `common_electronic` 33, `furnace_module_blast` 150, `shotgun` 310, the 9 deep goods and 11 deep kit ids).
With `--run base.txt --sim sim.json`: careful Sump row 4 credits 138.3 clear 83.6 other 12.9 night 437; Annex row 6 217.7 / 36.0 / 55.7 / 1014; Foundry row 8 265.4 / 27.9 / 56.1 / 1302.
**Status:** Success

### 20261203 07:36 - Step 2: Instrument find_loot (digest-identical)
**Action:** `rules.json` `find_loot`: the tier draw moved into `set run.find_tier` (same expression, same point), `give_loot` indexes `run.find_tier`, then `add run.finds_rolled` / `run.deeper_found` with the plan's comment. `sim.json` `tally`: appended `finds_rolled`, `deeper_found` after `watch_pulled` (the news merge made `watch_pulled` the last name; 40 → 42 names). Ran `efsim run <work-root> --runs 4000 --digest --tally > s2.txt`.
**Result:** V4: `existing table rows identical: 189/189`, `existing digest lines identical: 189/189`, gate +4.22 PASS, all checks passed (no tally WARN). V5: Foundry and Commissary rows `deeper_found` 0.00; Sump named rows (3, 4, 10, 12, 13, 14, 20, 22) 0.63–0.89, mean 0.81; Annex named rows (5, 6, 7, 11, 15, 16, 17, 21) 0.43–0.78, mean 0.63; `finds_rolled` 3.1–5.2 on named rows; side passage rows 58 / 59: 2.77 / 2.01. C2 met.
**Status:** Success

### 20261203 07:37 - Step 3: Jackpots
**Action:** `areas.json` vars: `ne_annex` `"jackpot": 600` → `450`, `ne_foundry` `1000` → `950`; Sump stays 200. To save wall time the 4000-run sim ran on a scratch copy of the pack carrying Step 2 + Step 3 (started while s2 ran); after applying the same edit here, `cmp` showed loot.json, rules.json, areas.json and sim.json identical to that copy, so `s3.txt` is this step's run.
**Result:** V6 (`rowdiff.py s2 s3`): 102 digest lines moved (every Annex/Foundry row); 5 table lines moved: rows 1, 35, 37 (Annex, bot `random`) and 59, 60 (bot `delver`, the side passage rows that pay or meet the toll); no Sump or Commissary line. V7: gate **+4.18** PASS (4000), all checks passed. C3 met.
**Status:** Success

### 20261203 07:46 - Step 4: The ladder
**Action:** A2 verified for `system_module_overclock`, `common_electronic`, `furnace_module_blast` (Step 1). `loot.json`: `ne_arms` printed_gun 60 → 85, heavy_handmade_pistol 40 → 25, glock_receiver 20 → 10 (total 290 kept); `ne_tier0..2` and their comments replaced by `ne_core0`, `ne_tier0`, `ne_core1`, `ne_tier1`, `ne_core2`, `ne_tier2` as in the plan, **plus the news entries the plan predates** (see Deviations): `val.news_water` Sump water twins (30 in `ne_tier0`, 22 in `ne_tier1`: the water still doubles), `val.news_scrap` scrap/ingot twins in `ne_tier2` (22 / 50: the metal still doubles), `val.news_evidence` stolen-60 `ne_arms` 37 in `ne_tier1` and `ne_tier2`. `sim.json` `expect.loot`: the Sump case now rolls `["ne_sump_water", "ne_sump_food"]` (same 11 ids), and the `ne_core2` case is appended. Same pack-copy procedure as Step 3: `s4.txt` ran on a scratch copy; `cmp` showed the four files identical to this worktree after the same script ran here.
**Result:**
V8 (`loot_worth.py <work-root>/ExpeditionFramework`):
```
worth ne_tier0 area=1 21.9
worth ne_tier1 area=1 36.6
worth ne_tier1 area=2 38.7
worth ne_tier2 area=2 66.2
worth ne_tier2 area=3 65.4
worth ne_arms area=0 84.7
worth ne_core0 area=0 23.2
worth ne_core1 area=0 37.8
worth ne_core2 area=0 66.2
share ne_tier0 area=1 supplies=0.214 arms=0.000 cards=0.000 sump_water=0.214 sump_food=0.143 core_below=0.000
share ne_tier1 area=1 supplies=0.196 arms=0.066 cards=0.022 sump_water=0.039 sump_food=0.025 core_below=0.180
share ne_tier1 area=2 supplies=0.205 arms=0.069 cards=0.045 sump_water=0.000 sump_food=0.000 core_below=0.188
share ne_tier2 area=2 supplies=0.039 arms=0.409 cards=0.182 sump_water=0.000 sump_food=0.000 core_below=0.185
share ne_tier2 area=3 supplies=0.025 arms=0.265 cards=0.118 sump_water=0.000 sump_food=0.000 core_below=0.120
night ne_sump deeper_avg=15.0 items=254 jackpot_mean=150
night ne_annex deeper_avg=14.8 items=455 jackpot_mean=337
night ne_foundry deeper_avg=14.8 items=588 jackpot_mean=712
check slices: ok
EXIT 0
```
Against the targets: tier0@1 21.9 ✓; tier1@2 38.7 (38.6 ✓); tier2@2 66.2 (66.0 ✓); tier2@3 65.4 (65.2 ✓); arms 84.7 ✓; tier1@1 36.6 (36.7 ±1.0 ✓). Shares vs V3: tier0@1 unchanged; tier1@1 supplies 0.196 / arms 0.066 / cards 0.022 and tier1@2 0.205 / 0.069 / 0.045, each within ±0.002 ✓; tier1@1 sump water + food 0.039 + 0.025 = 0.064 (0.065 ±0.002 ✓), food 0.025 ≥ 0.020 ✓; sump_* 0.000 at tier1@2 and tier2 ✓; tier2 supplies Annex 0.039 ✓, Foundry 0.025 ✓.
V9: `check slices: ok`, exit 0 (C5).
V10 (4000): gate **+3.81** PASS (from +4.18), all checks passed, `loot: 6 case(s), 0 failed` (`junkTable` rolled at 2000; no rolls raise needed). C6 met.
V11 (`rowdiff.py s3 s4`): 181 table and 181 digest lines moved, none `ne_commissary` (A5 ✓).
V12 (careful rows 4 / 6 / 8, same-tool baseline on base.txt → s4.txt): Sump night 437 → 419 (**−4.1%**, band −4 ±2 ✓); Annex 1014 → 854 (**−15.8%**, band −16 ±3 ✓); Foundry 1302 → 1355 (**+4.1%**, band +4 ±2.5 ✓). Steps after: Annex ÷ Sump ×2.04 (2.04 ±0.12 ✓), Foundry ÷ Annex ×1.59 (1.59 ±0.12 ✓). Items model Sump 274 → 254, Annex 508 → 455, Foundry 496 → 588; jackpot means 150 / 337 / 712; careful credits Sump 138.3 → 141.8, Annex 217.7 → 177.0, Foundry 265.4 → 250.8. C7 met.
J2 (s3 → s4 per row): mean |ΔKO| 0.59 pp, mean ΔKO +0.05, mean Δclear −0.14. Four rows beyond 2.5 pp: 79 Foundry `laden` greedy (clear +2.7, KO −3.3), 113 Annex lockdown `smg-5med` careful [memory, days] (clear −2.8), 167 Sump `dual-hm` careful (clear −2.7), 187 Sump handmade careful [intel, game] (clear −2.6). In ef-sim finds go to the ground pile only (no load, no use), so these are dice-stream reshuffles; about 4 of 181 rows beyond 2.25 two-sample standard errors is the expected count, and both directions occur.
**Status:** Success

### 20261203 07:48 - Step 5: Tier 3, dormant
**Action:** A2: all 9 deep goods ids, 11 deep kit ids and `shotgun` have game factories (Step 1). A3: `bottled_water_premium` is no liquid container at all (its factory sets no `InitLiquidContainerItem`; a sealed luxury item, sprite `water_bottle_full_premium`), so it needs no `with.liquid`; kept as planned. `loot.json`: `ne_deep_goods`, `ne_deep_kit`, `ne_core3`, `ne_tier3` after `ne_tier2`, with the plan's comment. `rules.json` `find_loot`: cap `min(max(2, run.top_tier), …)`, `ne_tier3` in `from`, the `run.top_tier` comment above the `set`. `areas.json` HUD row: `run.loot_tier < max(2, run.top_tier)` and its comment. `sim.json` `expect.loot`: the `ne_tier3` case (24 must_roll ids, 4000 rolls) and the `ne_deep_kit` Gunsmith case. All of tier 3 is this one commit, so it reverts on its own. Pack-copy procedure as Steps 3–4; `cmp` identical.
**Result:** V13: `existing table rows identical: 189/189`, `existing digest lines identical: 189/189` against s4; gate +3.81 PASS; `loot: 8 case(s), 0 failed`; all checks passed (4000). V15: `check slices: ok`; `worth ne_tier3 area=6 107.4` (band 100–115 ✓), `ne_core3` 107.4. V16: lint 0 errors, 4 warnings (= W0); ButcherHunt `--with` 4000 runs `cmp` identical to bh_base.txt (A4 ✓). C8, C9 met (V14 at 2000 runs: see Step 6 entry).
**Status:** Success

### 20261203 08:13 - Objective 6, Step 6.1: balance.md refreshed, Loot ladder section
**Action:** `docs/balance.md` (CRLF kept; 73422 → 79070 bytes; exact-match edits, each anchor checked once before writing). Every figure was read from `s5.txt` (final pack, 4000 runs/row) against `base.txt`; 181 of 189 table lines moved (identical: 71, 72, 73, 76, 80, 81, 116, 155). Staged "before → now" records of earlier changes (Deeper finds, Patrols, Per-enemy distance, Tight rooms' base/now table, Nerve's twin table, Margins, Cover and guard runs, Dual attack and Paper staging tables) kept as history, as the squared-curve refresh did.
- New `## Loot ladder` after `## Deeper finds and credits by floor`: what changed (cores and slices, Foundry salvage slice, `ne_arms`, Sump water/food 22/14, jackpots 450/950, tolls 135/285); worth a find before → now (tool on `ef0` and branch: 23.0→21.9, 40.3→36.6, 42.4→38.7, 74.9→66.2, 55.1→65.4, arms 96.4→84.7); steps ×1.84→×1.77, ×1.30→×1.69; shares (water 1 in 26, food 1 in 40, keycards unchanged, tier-2 supplies 3.9%/2.5%); cleared-night model with formula and table (437→419 −4.1%, 1014→854 −15.8%, 1302→1355 +4.1%; steps ×2.04/×1.59, before ×2.32/×1.28); careful credits 138→142, 218→177, 265→251; deeper finds a night from `finds_rolled`/`deeper_found` (Sump 4.73/0.82 17.3%, Annex 4.29/0.62 14.5%, rows 58/59); outcomes (jackpot-only rows 1, 35, 37, 59, 60; ladder row moves, rows 79/113/167/187; gate +4.22 → +4.18 → **+3.81**); tier 3 in its own paragraph (107.4, `top_tier: 3`, fitted guns later).
- Refreshed: main KO table (14 cells) and knife-only line; side passages 58–60 (KO/clear, `branch_trap` 0.49–0.51, `branch_new_boss` 0.79–0.81); `branch_offered` 11.8% (10–13% per row; 2000-run mean still about 12%, final2000.txt 0.116); Foundry against the Annex (table 43.7/47.5/22.2/18.7 and 36.9/42.0/24.5/20.1; **3.81**; per-pair range +0.3 to +8.4, random exceptions 0.7–1.9; weak kits 17–62%; new sentence "+4.22 to **+3.81** (+4.07 to +3.98 at 2000)", the 2000 gate from `tools/matched.py` on final2000.txt); Combat consumables (doser table, 28%/37% kept, 251 credits a night, "about three Foundry nights" still holds: 760/251 = 3.0); Plated enemies (rows 65–70 table and prose); Carried load (rows 74–79 and twins, prose); Trade kits (82–98 and twins, prose); The trade eye (99–111 table, start-twin pairs, beside-them line, bullets); The other six trades (121–130, bullets); Lockdowns (inquiry tallies, 1/(1+0.25×2), cordon card rows 117/118 32.0/24.5 vs 35.4/25.3); Trade nights: dealing (131–146 table and every bullet; the floor's thresholds re-derived from row 3, 56.5−10 / 9.6+3, which still sat on the pre-dual-attack row); Tight rooms' every-room-tight table (147–154) and bullets (`heard_ahead` unpinned 0.52–1.0); Nerve: new "Since the loot ladder" paragraph (77%–91% kept, smoke 84%, steadier gap +6.35 vs gate +3.81); Dual attack rows 167–174 table and bullets (173/174 "played ... when they came in"); The paper rows 175–183 table (177/182/183 digests still equal their base rows) and the Water/Evidence/Builders bullets.
**Result:** V17's balance checks: `rg -n "^## Loot ladder" docs/balance.md` → 101; the final gate +3.81 appears twice in § Foundry against the Annex. Not refreshed, no source in the run output: Lockdowns' "shut on 92, 131 and 176 of the 300 nights" (rows 112–114; ef-sim prints no lock count), kept as written. Cover and guard's tally line and Margins' `--checks` table belong to their staged runs (s5 has no `--checks`), kept.
**Finding (out of scope, for the coordinator):** `final2000.txt` (final pack at sim.json's default 2000 runs) ends `ef-sim night_expeditions: 2 check(s) failed`: `FAIL runs[28]: memory.rival_beaten should be at least 1, got 0` and `FAIL runs[28]: memory.rival_soft should be 1, got 0` (row 28: Annex `pack_baton` careful, carried memory, seed 20006). `base2000.txt` passes; `s5.txt` (4000) passes; `loot: 8 case(s), 0 failed` at 2000. So V14 ("all checks passed" at 2000) fails: the ladder's dice reshuffle took row 28's rare soft Kade win out of its 2000-run window. Not touched here (sim.json/content is outside Step 6).
**Status:** Success

### 20261203 08:14 - Objective 6, Step 6.2: rules, side passages, extending, testing (and news)
**Action:** Exact-match edits, CRLF kept, sizes checked before/after.
- `docs/rules.md` (35866 → 36812): jackpots "200 … 450 in the Annex, and 950 in the Foundry"; § What searches find: the Sump's deeper and boss finds carry water and food (1 in 26, 1 in 40, tool shares); new bullet "Shared stock and an area's own" (cores nest the core below, slices stay home, the Foundry's salvage slice); new bullet "Tier 3" (own bullet: `ne_tier3`, `top_tier: 3`, its boss's finds included; peddler, slots and black lamp never reach it); § The peddler: new bullet "Never tier 3". Keycard odds kept: the tool's `cards` shares are unchanged (0.022 / 0.045 / 0.182 / 0.118), so the per-floor figures hold.
- `docs/side-passages.md` (10941 → 10941): toll "60 … 135 in the Annex, 285 in the Foundry". The § Testing knock-out and toll prose still holds on rows 58–60.
- `docs/extending.md` (39217 → 41723): § Adding to loot table: rows `ne_core0`–`ne_core2`, `ne_core3` (own row), `ne_tier0`–`ne_tier2` (core + slices), `ne_tier3` (own row), `ne_deep_goods`/`ne_deep_kit` (own row); `ne_sump_*` "rolled in the Sump only, from `ne_tier0` and `ne_tier1`"; new "Core or slice" paragraph (generic → `ne_coreN`, own → `ne_tierN` behind `run.area_no == N`, an ungated tier-table entry reaches that tier only, news entries are slices, `--check`). § Changing what is there: new `top_tier` row (own row). § A new destination: the example's `"area_no": 4` → `6` (4 is the Commissary's); new `area_no` bullet (1–4 used, 5 once the Substation lands); new "Tier 3 (optional)" bullet with `"loot_tier": 3, "top_tier": 3`, jackpot near 1100, `ne_deep_<area>` patch `add`, the `ne_deep_salvage` example and the `find_loot` patch rule.
- `docs/testing.md` (40550 → 43577): tally "thirty-eight" → "forty-two" (42 names in sim.json), `finds_rolled`/`deeper_found` described (tally-only, 0 in Foundry and Commissary rows); new `expect.loot` paragraph (area vars never apply, `run.area_no` reads 0, gated slices go to `loot_worth.py --check`) and a separate tier-3 loot-case paragraph; new `## Loot worth tool (\`tools/loot_worth.py\`)` section (usage, outputs, `--check`, exit codes, value sources) with tier 3 in its own bullet.
- `docs/news.md` (8281 → 8335): two figures the ladder made wrong: the water story's twin is "weight 30 in `ne_tier0`, 22 in `ne_tier1`" (was "weight 30" in both), the evidence twin "weight 37" (was 30).
**Result:** V17 (from the work root): `rg -n "450 in the Annex, and 950" docs/rules.md` → 36; `rg -n "135 in the Annex, 285" docs/side-passages.md` → 102; `rg -c "ne_core0|top_tier" docs/extending.md` → 5; `rg -n "^## Loot ladder" docs/balance.md` → 101; `rg -n "finds_rolled" docs/testing.md` → 214, 217; § Foundry against the Annex carries **3.81** (lines 12 and 21 of the section). V18: no hits (rg exit 1). Every tier-3 statement sits in its own bullet, paragraph or table row.
**Deviations:** `docs/news.md` is outside the plan's file list (edited for the two stale weights, as the executor directed). The plan's new-destination example (`"loot_tier": 3, "top_tier": 3, "jackpot": 1100, "area_no": 6` in the JSON) became a separate "Tier 3 (optional)" bullet beside a tier-2 example with `area_no` 6, so dropping tier 3 from the docs stays a matter of deleting lines.
**Status:** Success

### 20261203 08:14 - Objective 6 Complete
**Sub-steps:** 2 / 2
**Status:** Success (docs); one out-of-scope failure found
**Notes:** Commits f48259e (balance.md) and d555de4 (rules, side-passages, extending, testing, news). V17 and V18 pass (Step 6.2 entry). Needs the coordinator: V14 fails at sim.json's default 2000 runs on the final pack (`final2000.txt`: `FAIL runs[28]: memory.rival_beaten should be at least 1, got 0`, `memory.rival_soft should be 1, got 0`; base2000 passes, the 4000-run s5 passes), so `ef-sim run` at its default does not end "all checks passed"; Step 6 did not touch sim.json. The 2000-run gate on the same file is +3.98 PASS. Unsourced and kept: balance.md Lockdowns' "shut on 92, 131 and 176 of the 300 nights" (ef-sim prints no lock count). Deviations: docs/news.md edited (two stale weights); the tier-3 destination example is a separate bullet, not the JSON example.


### 20261203 08:17 - Completion: full verification
**Action:** Re-ran V17/V18 from the work root; reviewed the branch diff (rules.json, areas.json, news.md, loot.json, sim.json); spot-checked balance.md's main KO table and § Loot ladder against s5.txt and the worth tool; checked J3 (each new loot comment names the alternative it rejects: nesting whole tier tables, diluting `ne_supplies`, scrap- and junk-priced padding, a bigger draw of tier-2 tables).
**Result:**
- Gate at 4000 runs (the judged figure): base +4.22 → Step 3 +4.18 → Step 4 **+3.81** → Step 5 +3.81 (identical rows). PASS.
- Gate at sim.json's default 2000: base +4.07 → final **+3.98**. PASS.
- V14 at 2000 (`final2000.txt`): `loot: 8 case(s), 0 failed`, `packing: 6 case(s), 0 failed`, but `FAIL runs[28]: memory.rival_beaten should be at least 1, got 0` and `FAIL runs[28]: memory.rival_soft should be 1, got 0` (Annex `pack_baton` careful, carried memory, seed 20006). Row 28 is the Annex twin of row 49, whose identical check the orchestrator noted can fail at 2000 by luck. Judged at 4000 per the orchestrator's ruling: s5.txt (and s4.txt) end "all checks passed". Not changed here: raising the runs of rows 28/49 or loosening the check is a sim.json decision outside this plan (left for the human).
- V17, V18 pass; J1 spot checks match s5.txt (main KO table to the 0.5 rounding; Loot ladder figures equal the tool output and V12); J3 ok.
- Cleanup: nothing started outside scratch; the worktree is clean (`git status --porcelain --ignored=matching` empty). Scratch (pinned ef-sim build, run files) stays in the orchestrator scratch folder.
**Status:** Success

## Deviations
- **Base moved (news merge 12c9338):** 189 rows (0–188) instead of 175; "175/175" checks read 189/189; tally 40 → 42 names (the plan's "thirty-eight → forty"; testing.md had stayed at "thirty-eight" through the news merge), appended after `watch_pulled`, not `dual_seconds`.
- **News entries carried through the ladder:** the plan's replacement tables predate the `val.news_*` entries. Kept as tier-table slices with the same meaning: Sump water twin (30 in `ne_tier0`, 22 in `ne_tier1`: still doubles), Foundry scrap/ingot twins (22 / 50: still double), evidence-locker `ne_arms` stolen 60 at weight 37 in `ne_tier1` and `ne_tier2` (37 doubles the core's arms in tier 1, as 30 did before; in tier 2 it keeps the evidence night's share, 30/250 = 0.120 before, 37/307 = 0.121 now). `docs/news.md` updated to match.
- **Worth tool reads `val.news_*`:** the plan's `when` evaluator listed only `run.area_no` and `mod(...)`; news conditions read as an ordinary night (`val.news_x` false, `!val.news_x` true). The before-figures reproduce (C1).
- **ef-sim pin:** built from a `git archive` of EF main 6632414 in scratch (in place, since ef-sim finds the framework relative to its binary), not from `<EF>`.
- **Parallel sims on pack copies:** s3/s4/s5 ran on scratch copies of the pack carrying the cumulative edits while the previous step's run was still going; each copy's four content files were `cmp`-identical to the worktree after the same edit landed here.
- **Docs:** `docs/news.md` edited (outside the plan's list); the tier-3 destination example is its own bullet, beside a tier-2 JSON example whose `area_no` went 4 → 6 (4 is the Commissary's).

## Issues Encountered
- A whole-file `file().text()` read of the new 11 KB `tools/loot_worth.py` returned a context-mode stub and was written back over the file once; rebuilt at once from the in-memory source before any commit (the committed file is the full tool).
- Multi-line arguments to `python -c`/script argv were mangled by the Windows shell; edits moved to a file-based exact-match replace script.
- V14 at 2000 fails on row 28 (above); 4000 passes.

## Data Gathered
See Steps 1–5. Key: worth before → after (tier0 Sump 23.0 → 21.9, tier1 Sump 40.3 → 36.6, tier1 Annex 42.4 → 38.7, tier2 Annex 74.9 → 66.2, tier2 Foundry 55.1 → 65.4, arms 96.4 → 84.7, tier3 107.4); careful cleared night 437 → 419 / 1014 → 854 / 1302 → 1355; gate +4.22 → +3.81 (4000), +4.07 → +3.98 (2000).

## User Interventions
None.
