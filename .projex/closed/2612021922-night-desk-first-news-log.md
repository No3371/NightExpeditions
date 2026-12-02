# Execution Log: The Night Desk, first news

> **Status:** Complete
> **Started:** 20261203 05:24
> **Repo Root:** NightExpeditions (main checkout)
> **Plan File:** .projex/2612021922-night-desk-first-news-plan.md
> **Parent:** 2612021922-night-desk-first-news-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2612021922-night-desk-first-news

## Pre-Check Results

```
REPO_ROOT=<NightExpeditions>
BRANCH=master
PLAN_REL=.projex/2612021922-night-desk-first-news-plan.md
PASS  Plan is committed (38d0b1c feat(trade): Deal opens the buyers' counter and rolls on closing a sale)
WARN  Working tree has 3 uncommitted change(s)
PRE-CHECK PASSED
```

WARN: the three are untracked files other agents left in the main checkout (two imagine docs, a workshop description draft); not this plan's, left alone. Worktree mode keeps them out of the execution.

## Steps

### 20261203 05:07 - Step 0: Start, pinned ef-sim, baseline (V0)
**Action:** Plan status Ready → In Progress on master (b822bed). Worktree `projex/2612021922-night-desk-first-news` from b822bed. ef-sim pinned: `git archive` of EF main **dc9de33** into a scratch folder, `dotnet build -c Release tools/EfSim` there (0 warnings, 0 errors); that binary serves every run of this execution, the close included. Baseline: `git archive b822bed` of NE into scratch; lint --strict; `run --runs 4000 --digest --tally`; `run --digest --tally` (sim.json default 2000); ButcherHunt lint --strict and `run --runs 4000 --digest` with the base NE.
**Result:** Base has 175 rows (`runs[0..174]`, not the plan's 144): new rows append from 175. Lint: 0 errors, 4 warnings (exit 1 under --strict: the 4 warnings predate this plan; the bar is "equal to base"). Both runs end "all checks passed". Gate (matched.py): **+4.22 pp at 4000**, **+4.07 pp at 2000**, both PASS. ButcherHunt: lint 0/0; 29 digests recorded. Plan anchors re-resolved against b822bed: all named keys exist (`bait_dc` rules.json:151, `trade_gunsmith` :254, `rival_outcome` :538, `ledger_log` :665; intel slots areas.json:204–253; `commissary_spotted` set inline areas.json:380; stranger `give`/`food`/`seeds` events.json:648–680; `patrol_wait` :193; `patrol_foundry` :934; loot tables as planned; kit `night.on.run_start` :325, `run_end` :402, `memory.ne_sim_foe` reset :454).
**Status:** Success

### 20261203 05:40 - Step 1: Values and paper cards
**Action:** rules.json `values`: `news_water`, `news_dark`, `news_scrap`, `news_medicine`, `news_hunger`, `news_evidence`, `watch_pulled` after `trade_gunsmith`, with the planned comment. areas.json `night_area.intel`: `paper_sump` (pool `word_lower`), `paper_annex` (`word_security`), `paper_city` (`keypad`) first, as drafted; slot-order comment extended (paper first, borrowed pools, Sump crowding, not told); "Every slot is told" → "Every other slot is told"; keypad slot `"when": "!news(stationWideBlackout)"` with its comment. 14 `ne_paper_*` keys appended to en.csv under the planned header, the same English lines to ja.csv and zh.csv under the header plus "# English for the play test; translate before release". Sizes: rules.json 87362 → 88705, areas.json 37908 → 40779, en.csv 126918 → 128322, ja.csv 150997 → 152456, zh.csv 122641 → 124100 (all CRLF kept).
**Result:** V1 lint --strict: 0 errors, 4 warnings (= base). V2 (`run --runs 4000 --digest --tally` on a snapshot of the worktree): `diff` of every `runs[`/`digest` line against base.txt empty (exit 0); "all checks passed". A1 holds (intel `cases` lines with `news()` lint clean).
**Status:** Success

### 20261203 05:55 - Step 2: The night under the news
**Action:** events.json: `patrol_wait` hide DC `- (val.news_dark ? 2 : 0)`; stranger `give` DC `- 2 * val.news_medicine`, `food` DC `- 2 * val.news_hunger` (each with a one-line comment); new `give_water` choice after `seeds` as drafted. rules.json `bait_dc` `- (val.news_hunger ? 2 : 0)` with a comment. loot.json: `ne_supplies` bandage/topical/hemostatic entries split into `!val.news_medicine` (40/20/20) and `val.news_medicine` (20/10/10) twins, table comment; `ne_tier0` and `ne_tier1` second `ne_sump_water` 30 on `val.news_water`; `ne_tier2` `scrap_metal` 60 + `metal_ingot` 30 on `val.news_scrap`; `ne_tier1`/`ne_tier2` `ne_arms` 30 `with stolen 60` on `val.news_evidence`. areas.json: `looter_crew` encounter (two looters, `val.news_scrap && run.depth >= 2`), appended to `ne_foundry.pools.fights`. kit.json `night.on.run_start`: evidence alert (`max(run.alarm, 2)` + `ne_paper_evidence_start`) after the `word_security` `if`. 5 text keys appended (en; English in ja/zh). Sizes: events 88930 → 90521, rules 88705 → 88874, loot 19105 → 21021, areas 40779 → 41106, kit 30142 → 30666; CSVs +515 B each.
**Result:** V1: lint 0 errors, 4 warnings (= base). `grep -c "val.news_"`: areas 2, events 8, kit 2, loot 16, rules 2. V2 (4000 runs, snapshot): every row identical to base **except `runs[115]`** (digest and table line: KO 2.80 → 2.83, credits 211.75 → 217.73). Row 115 is the blackout lockdown row (Annex, `news:stationWideBlackout` pinned, `expect.locked` ≥ 200), the only pre-existing row with a news pin; there `val.news_dark` is 1 and is read only by the `patrol_wait` DC, so the move is the planned blackout effect, not an A2 leak. Its checks still pass ("all checks passed"); it is in matched.py's `EXCLUDED`, so the gate pairs are untouched. A2 holds: no row without a news pin moved.
**Status:** Success

### 20261203 06:10 - Step 3: Where the people went
**Action:** events.json `patrol_foundry`: comment appended above the event (the watch at the cordon, one search, tally note); `text.cases` gains `val.watch_pulled` → `ne_event_patrol_foundry_pulled` first; `enter` gains the `val.watch_pulled` `if` (`run.watch_pulled` 1, `run.searches` 1), the `#smoke` hint wrapped in `!val.watch_pulled`, the lax line's `when` → `game.rep.security >= 50 && !val.watch_pulled` (it is an `if`, not a `say` with `when`); `patrol_smoke` use gets `"when": "!val.watch_pulled"`; `watch_talk`, `watch_pay`, `refuse`, `comply` gain ` && !val.watch_pulled`; `{ "use": "move_on", "when": "val.watch_pulled" }` before the last `move_on`. Text `ne_event_patrol_foundry_pulled` appended (en; English in ja/zh). events.json 90521 → 91352.
**Result:** V1 lint 0 errors / 4 warnings. V3 (4000 runs vs the Step 2 run): moved digests exactly `runs[117]` and `runs[119]`, the two Foundry rows that store `lockdowns.ne_annex.investigation` (security 0 and black market 80; both > −50). Table lines moved only in those rows (117: KO 2.56 → 2.52, credits 296.17 → 293.93; 119: 2.51 → 2.55, 289.46 → 293.45: the empty post changes the night's dice, not a one-way shift). "all checks passed".
**Status:** Success

### 20261203 06:27 - Step 4: The night files its story
**Action:** areas.json `values.commissary_spotted` (with comment); `ne_commissary.on.run_end` sets `run.commissary_spotted` from `val.commissary_spotted`. rules.json: `rival_outcome` appends `run.rival_walked` (outcome 1 or 2); new effects `news_boss_down` and `night_story` after `ledger_log`, as drafted except as listed in Deviations. kit.json `night.on.run_end`: `{ "night_story": {} }` last, after the `memory.ne_sim_foe` reset. enemies.json: the nine area bosses get `on.defeated` → `news_boss_down` (`$boss`, `soft: hit.soft`); `ne_enemy_drone_swarm` already had `on.appeared`, so `defeated` joins that `on` object. 44 text keys appended (en; English in ja/zh); boss lines aligned with each boss's intro (see Deviations). Sizes: areas 41106 → 41350, rules 88874 → 94376, kit 30666 → 30818, enemies 43962 → 44879; en.csv 129014 → 133068 (ja, zh +4054 each).
**Result:** V1 lint 0 errors / 4 warnings (= base). V4/V5 (4000 runs vs the Step 3 run): every table line identical (no dice drawn by the stories); all 175 digests changed (published stories are hashed), as planned; "all checks passed", so no story with an empty body or out-of-range number (A3, A4 hold: text vars set in `on.defeated` survive to `run_end`, `news` takes `cases` lines and expression `days`/`duration`). Gate (matched.py, 4000): **+4.22 pp PASS**, equal to base. V7 early: ButcherHunt lint --strict 0/0, 4000-run digests identical to base.
**Status:** Success

### 20261203 06:46 - Step 5: Sim rows, tally, gate bookkeeping
**Action:** sim.json: `tally` += `news_story`, `watch_pulled`; `expect.offered` += `give_water`; 14 rows appended as `runs[175..188]` (B = 175): 175 Sump water, 176 Sump water-merchant `trader` with water news, 177 Sump hunger, 178 Sump medicine, 179 Annex medicine, 180 Annex evidence, 181 Foundry scrap, 182 Foundry power, 183 Sump blackout (bases rows 3, 6, 8; 176's twin is 131), 184–187 `intel` card rows (seeds 6101–6104, 200 runs, `expect` per the plan), 188 Sump `days` 300 nights with `memory.carry` and `memory.expect` on the three Sump boss flags. tools/matched.py `EXCLUDED` += 179, 180, 185 ("news pin: …"). sim.json 97987 → 100576, matched.py 9491 → 9769 (CRLF kept).
**Result:** V5: `run --runs 4000 --digest --tally` exit 0, "all checks passed" (packing 6/0 failed, loot 5/0 failed; `give_water` offered; every story body non-empty; 184–187 card expects; 188 boss flags at 1). Same at `sim.json`'s default 2000: exit 0, "all checks passed" (row 49's rival check included). V6 `tally_check.py`: OK (watch_pulled 0.12 in 117 and 119, 0 in every other Foundry row; news_story > 0 in the Annex `days` rows 35, 112–114; every row 0 ≤ news_story ≤ 6). Rows 0–174 against the Step 4 run: outcome and tally lines identical (2 new tally columns aside). Against base: outcome and tally lines differ only in 115 (Step 2) and 117, 119 (Step 3), at 4000 and at 2000. **Gate: +4.22 pp at 4000 (PASS), +4.07 pp at 2000 (PASS)**, 20 pairs, 15 excluded Annex rows; both equal to base.
**Status:** Success

### 20261203 06:51 - Step 6: Docs
**Action:** New `docs/news.md` (spoiler note; the paper's map cards and their areas; what each story does to the night; the night's story: order, ids `night_expeditions:ID`, importance, run length, the angle, first-kill boss flags, the reopening; where the people went; other packs; save keys; testing rows). `docs/README.md` index line. `docs/lockdowns.md`: the inquiry's two stories, the blackout's paper card / dead keypads / easier hide, new § Where the people went, `watch_pulled` in § Testing it. `docs/reputation.md` § Standing map cards: the paper's cards come first, a Sump paper card can push a city card out. `docs/ledger.md`: four places read the night back, the paper's angle added. `docs/extending.md` § Every intel pool: which pool shows which paper card, effects keyed to `run.area_no` 1–4, the night kit's stories everywhere. `docs/testing.md`: rows `175–188`, tally names `news_story`, `watch_pulled`. `docs/balance.md`: § Lockdowns cordon numbers updated (117: 32.7 / 24.8 → 32.8 / 23.5), new § The paper (staged gate table, neutrality, row 115, the watch, twin-row table and reading). All CRLF.
**Result:** V8: CRLF on all three CSVs, sim.json, matched.py, the JSON and the docs (no BOM, as before); `tools/rumour_keys.py` exit 0; new keys en = ja = zh = 64; hygiene grep (`[0-9]{10}-[a-z]|projex|D<n>|N1–5|OQ<n>` over `ExpeditionFramework/*.json`) 0, base 0; `news.md` linked from README. Final lint: lint night_expeditions: 0 error(s), 4 warning(s); lint butcher_hunt: 0 error(s), 0 warning(s).
**Status:** Success

### 20261203 06:55 - Post-execution: verification, review, status
**Action:** Full verification against the acceptance table; quality review of every step's diff; worktree checked clean (all sim runs used scratch snapshots, nothing untracked was created in the worktree); plan and log set Complete, plan header gains `Log:`.
**Result:** C1 174/175 (row 115, see Deviations) | C2 ✓ (117, 119 only; Step 4 table identical) | C3 ✓ (rows 184–187 expects) | C4 partial by design of the rows (see Data Gathered) | C5 ✓ (no empty story, row 188 flags) | C6 ✓ (tally_check OK) | C7 ✓ (gate +4.22 at 4000 / +4.07 at 2000 = base; BH lint 0/0, digests identical) | C8 ✓ (lint 0 errors / 4 warnings = base; CRLF; rumour_keys exit 0; parity 64/64/64) | C9 ✓. Spec: EF `docs/game.md` § News re-read: ids `PACK:id`, `days` 1–30, `duration` 1–7, `importance` 1–10, body required; every story here stays inside those ranges (`duration` `val.lockdown_days` 1–3, reopening `days` ≤ 4 in play). Open questions: all seven defaults applied (orchestrator accepted). In-game checks for the human: a live story's paper card shows first on its areas; the next morning's paper holds the night's story with its angle; the inquiry's two stories land on the right mornings; the voice of the headlines and cards.
**Status:** Success

## Deviations

- Step 1: `watch_pulled` names the Annex with its pack, `lockdown(night_expeditions:ne_annex, investigation)`, as `word_cordon` does, not the plan's bare `ne_annex`: a value read from another pack's area resolves ids there. Same result in NE.
- Step 1: two existing comments made true again rather than left stale: "a city card is never dropped" → "never dropped by another city card" (the paper card can push one out on the Sump, said in the new paragraph), "Every slot is told" → "Every other slot is told".
- Step 2: C1 ("every pre-existing row identical after Steps 1–2") holds for 174 of 175 rows. `runs[115]` pins `news:stationWideBlackout` (the plan's Current State missed it: "news reads 0 in every old row"), so the blackout's hide-DC effect reaches it by design. Accepted, not reverted: the change is the effect the plan asks for, attributable to one read, in a gate-excluded row whose own checks pass. In play the Annex is shut in a blackout, so the effect matters on the Sump and the Foundry.
- Step 4: `news_boss_down` takes `soft` as a param, passed `hit.soft` by each boss's hook, instead of reading `hit.soft` inside the shared effect: `arg.` inside a shared effect names only its params (rules.json `deal_sold_item` comment), and passing the hit's flag in is the safe form of the same read.
- Step 4: `annex_reopens` `days` reads `lockdown(night_expeditions:ne_annex, investigation)` (pack-qualified, as Step 1).
- Step 4: boss lines adjusted to agree with each boss's own intro (the plan asked for it): brood mother "nest under the second stair" → "rat nest in the Sump's last chamber"; sluice boss "the man ... sluice gates" → "the crew ... the floodgate" (his crew holds it); Lockdown Unit "inner doors" → "armory bulkhead"; Riot Captain "ran the Annex's looter crews ... his own barricade" → "held the Annex armory long after his unit left ... found at his post" (the intro is a lone holdout); drone swarm "drones in the ducts" → "sentry drones in the ceiling racks", headline "HUMMING IN ANNEX CEILINGS STOPS"; pump warden body names "the main intake turbine". Others as drafted.

## Issues Encountered

## Data Gathered

| Run | Gate (4000) | Gate (2000) | Notes |
|---|---|---|---|
| Base b822bed | +4.22 PASS | +4.07 PASS | 175 rows, lint 0/4 |
| After Step 4 | +4.22 PASS | — | 175 rows; table lines = Step 3 run |
| After Step 5 (final sim state) | +4.22 PASS | +4.07 PASS | 189 rows; "all checks passed" at both |

Twin rows at 4000 (cleared / knocked out %, mean found items, credits found; tally `news_story` is the mean case number filed, not a rate):

| Row | Twin | Twin | Row | Reading |
|---|---|---|---|---|
| 175 Sump water | 3 | 58.8 / 8.4, 8.38, 100.1 | 56.4 / 9.3, 8.33, 96.9 | water finds double; digests differ |
| 176 Sump water merchant, water news | 131 | 17.1 / 17.2, 4.74, deals 0.41 | 17.0 / 16.8, 4.82, deals 0.43 | `give_water` offered |
| 177 Sump hunger | 3 | identical digest | | the careful handmade player never baits or gives food: nothing to move |
| 178 Sump medicine | 3 | same table line | digest differs | the bandage weights change which item a find is, not how many |
| 179 Annex medicine | 6 | same table line | digest differs | as 178 |
| 180 Annex evidence | 6 | 36.0 / 18.0, 217.7 | 29.0 / 20.6, 196.4 | alarm 2 from the start; hot arms |
| 181 Foundry scrap | 8 | 27.9 / 25.5, 8.15, 265.4 | 25.8 / 24.4, 8.08, 262.0 | looter crews, metal finds double |
| 182 Foundry power | 8 | identical digest | | at security 0 the Foundry watch offers no hide; the hide DC is read only by a hunting patrol (≤ −50) or the Annex's patrol |
| 183 Sump blackout | 3 | identical digest | | as 182 (the Sump's patrol hides only when hunting) |


## User Interventions
