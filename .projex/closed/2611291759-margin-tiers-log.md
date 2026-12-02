# Execution Log: Margin tiers

> **Status:** Complete
> **Started:** 20261203 00:06
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611291759-margin-tiers-plan.md
> **Parent:** 2611291759-margin-tiers-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611291759-margin-tiers

## Pre-Check Results
```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611291759-margin-tiers-plan.md

PASS  Plan is committed (f7fb8b1 feat(night): Nerve, steel yourself before a risky roll)
WARN  Working tree has 3 uncommitted change(s)

PRE-CHECK PASSED
```
WARN: the 3 uncommitted changes are untracked files on master that are not this execution's (2 projex imagine docs and a workshop description draft). Left alone; worktree mode keeps master's working tree untouched. Status commit on master: 2c92b4d.

## Steps

### 20261203 00:28 - Step 0: Bind and reference run
**Action:** Built `ef-sim` from `git archive` of EF `main` efb4d8d into the scratch folder (`dotnet build tools/EfSim -c Release`: 0 warnings, 0 errors; EF commits since 1730fb9 are projex docs only); no EF checkout touched. Reference on a `git archive` of NE master f7fb8b1 (scratch `snap0`): `lint` → `base-lint.txt`; `run --runs 4000 --digest --tally --checks` → `base-run.txt` (13.5 min), split into `ref-table.txt` (162 `ne_` lines) and `ref-digest.txt` (162 digest lines); `run --digest --tally` (sim.json's 2000) → `base2000.txt`; ButcherHunt (f9c8ae1) `run . --with snap0 --digest` → `base-bh.txt` (25 digests); `tools/matched.py` on both runs. Read the sites (combat.json `shoot`, `aim`, `flee`; kit.json `search`; rules.json `hazard`, values, statuses; events.json `commissary_hide`, standoff `sneak`, locker `pick` / `force`, `feel`, `dive`; areas.json HUD), EF docs/effects.md § Tiers and advantage, actions.md (`percent_strong`), areas.md § Luck, and sim.json (kits, bots, rows).
**Result:**
- G0 (4000 runs/row): **+3.65 pp PASS** (Annex KO 43.47, Foundry KO 47.13); sim.json default 2000: **+3.81 pp PASS**. Both match the steady-nerve close. G0 ≥ +3.2: no stop.
- W0: `lint` 0 errors, 4 warnings (master's `ne_enemy_knifer_miss_0` / `ne_enemy_slag_bot_miss_0` placeholder warnings in ja/zh). Base run: 0 ERROR/FAIL lines, 83 WARN lines (never-picked bot rules, as on master).
- A1 holds: EF has `strong` / `bad` (threshold or `{ by, do }`), `adv`, `run.tier`, `run.margin` (effects.md), `percent_strong` / `percent_bad` (actions.md), `--checks`. Pass or fail is decided first; a tier only splits it.
- A2 holds with drift: 28 `run.natural` lines; the 5 band checks read as planned except: `aim`'s cap is now `min(room.tight ? 3 : 5, …)` (tight rooms); `dive`'s mod adds `val.eye_dive` (aquafarmer +3) and its bleed also needs `!val.trade_water_merchant` (Deal); `hazard`'s mod adds `val.eye_smell` in the Foundry. `search_dc` is 8-10 in every area and nothing raises it: `16 - run.search_dc` stays ≥ 6, no `max()`. The bandage's `roll` bands (rules.json, `run.natural >= 15` / `<= 3`) stay (Out of Scope) and match V2's first alternative.
- A3: tight rooms landed. Trait read `room.tight`; the long-gun term in `shot_mod` is `- (room.tight && item.reach >= 6 ? 2 : 0)` (reach, not cells as the plan wrote). No en text states the −2 (`ne_action_press_tight_info` says "no room for a long gun"; `ne_status_tight` "TIGHT QUARTERS").
- A4 (rows whose mods can move a tier): kit with a flashlight: rows 0, 1, 2, 23, 27, 33, 35, 37, 38, 48, 54, 55, 56; aquafarmer (`eye_dive`): 121, 130; hydroponic farmer (Foundry `eye_smell`): 124, 125; doser bots (wired / crash: `search_mod`): 61-63. **But** `search_mod` / `sick_mod` statuses are also gained in the run by any row: `shaky` (events.json), `sick` (tainted water), `wired` / `crash` (found stims), `mending` (regen injector). So C2's row list cannot be fixed from the kits alone; see Step 1.
- A5 holds: `find_loot` `count` takes an expression (search already uses one); `locker_owner` is an effect with a percent; `alarm` takes negatives (`commissary_hide` already does `alarm -2`) and expressions (`shoot`).
- A6: 162 rows (0-161), `trader` and `wary` bots present. Tight-pinned rows (`"traits": { "tight": 1 }`) all use bot `careful` or `lifter`; none pins `shooter` with a long gun: Step 3 appends one.
**Status:** Success

### 20261203 00:41 - Step 1: Bands become tiers
**Action:** Scripted exact-match edit (scratch `rep.py`: every anchor checked once before any write, CRLF kept): combat.json `aim` gains `"strong": 11` and reads `run.tier == 2 ? 5 : 3` (the tight-room cap kept); kit.json `search` gains `"strong": "16 - run.search_dc"` and `find_loot` `count` reads `run.tier == 2 ? 2 : 1`; rules.json `hazard` gains `"strong": 5` and `run.searches` reads `run.tier == 2 ? 1 : 0`; events.json `feel` and `dive` gain `"bad": 8` and their bleed reads `run.tier == -2 && player.hp > 0` (dive keeps `&& !val.trade_water_merchant`). One comment per site: the tier replaces a test of `run.natural` (which the button cannot show / modifiers never move), threshold = the old band at no modifier. `search`'s and `hazard`'s natural-1 cases untouched. Sizes: combat.json 38785 → 39024, kit.json 29777 → 30142, rules.json 83864 → 84098, events.json 86648 → 87180; CR count = line count in each. Run on a snapshot copy (scratch `snap1`): `run --runs 4000 --digest --tally --checks` → `s1-run.txt`.
**Result:**
- V1 `lint`: 0 errors, 4 warnings (= W0).
- V2: one match left, rules.json's bandage `roll` band (`run.natural >= 15`, Out of Scope: no DC); no band test left in the five checks.
- V3 as written does not hold: `s1-run.txt` against `ref-table.txt`: 22/162 table lines identical, 140 moved, max |ΔKO| 1.20 pp (rows 0, 23, 33, 56: random-kit rows that carry a flashlight; every other row < 1.0 pp). Cause: `search_mod` / `sick_mod` statuses (`shaky`, `sick`, `wired` / `crash`, `mending`) are gained during the run in any row (Step 0 A4), so no row is guaranteed a zero modifier on every roll over 4000 nights, and one diverging roll changes the rest of that night's dice.
- Replacement proof (identity of the thresholds): a probe snapshot (scratch `snapP`, never committed) with each threshold shifted by its check's own modifier, so the tier reads exactly the old natural band (`search` `"16 - run.search_dc + val.search_mod"`, `hazard` `"5 + <its mod>"`, `dive` `"9 - (<its mod>)"`; `aim` and `feel` have no mod and are unchanged) → `probe-run.txt`: **162/162 table lines identical** to the reference. So the engine reads the tiers exactly as the old bands, and every Step 1 move comes from a modifier moving a tier, which is the change's purpose. Thresholds kept as planned.
- Gate after Step 1 (information): +3.76 pp PASS.
**Status:** Success

### 20261203 01:06 - Step 2: Five new tiers, text
**Action:** Scripted exact-match edit (`rep.py`, CRLF kept). combat.json `flee`: `strong` `{ by 5, do: win_cue, ne_flee_clean, rival_beat_you, end_fight }` (no alarm). events.json: standoff `sneak` `strong` `{ by 5, do: win_cue, ne_sneak_clean }`; `commissary_hide` `"strong": 5`, pass line as `cases` (`ne_commissary_watch_clean` on tier 2), `alarm` `run.tier == 2 ? -3 : -2`; locker `pick` `"strong": 5`, open line as `cases` (`ne_event_locker_open_clean`), `locker_owner 15` wrapped in `if run.tier != 2`; locker `force` `bad` `{ by 5, do: harm die first, ne_event_locker_hurt_loud, alarm 2, hurt }`. Each site has a rationale comment (alarm or risk rather than health or loot; why no bad tier on flee / sneak). 5 keys appended to en / ja / zh.csv under `# Margins: clean and bad rolls` (CRLF), text as the plan's table. Measured on snapshots (4000 runs, `--checks`): the full step (`snap2` → `s2-run.txt`), back-out ladder rungs 1, 1-2 and 1-3 (`snapR1`-`snapR3`), and a **noise control** (`snapN`: master plus one harmless `dice(1, 2)` draw in the night kit's `run_start`, which reshuffles every night's dice and changes no rule). Per-row KO deltas against `ref-table.txt` by scratch `sum.py` / `delta.py`.
**Result:**
- V1 `lint`: 0 errors, 4 warnings (= W0). V4: 5 keys in each of en, ja, zh.
- Gate (V5, 4000): full step **+3.48 pp PASS**; rung 1 +3.75; rungs 1-2 +3.55; rungs 1-3 +3.48; noise control +3.99 (so the gate itself moves about ±0.3 with the dice alone).
- Per-row band (|ΔKO| vs reference, 162 rows):

  | Variant | mean ΔKO | sd | max | rows > 2.0 pp |
  |---|---:|---:|---:|---|
  | noise control (no rule change) | -0.01 | 0.87 | 2.8 | 5: 20, 33, 38, 150, 160 |
  | Step 1 only | -0.03 | 0.34 | 1.2 | 0 |
  | full Step 2 | -0.25 | 0.87 | 3.7 | 6: 1 (-2.2), 2 (-3.7), 21 (+2.5), 23 (-3.4), 55 (-2.6), 60 (-2.2) |
  | rung 1 (sneak: no alarm -1) | -0.21 | 0.79 | 2.9 | 3: 2 (-2.4), 23 (-2.9), 37 (-2.7) |
  | rungs 1-2 (also no clean flee) | -0.05 | 0.63 | 2.1 | 1: 60 (-2.1) |
  | rungs 1-3 (also no bad force) | -0.04 | 0.66 | 2.1 | 2: 33 (+2.1), 60 (-2.1) |

- Reading: the plan's 2.0 pp band is below the noise floor of a change that reshuffles the dice: with no rule changed, 5 rows pass it (max 2.8). Taken literally the ladder would remove every new tier and still not reach it. Only the full step's rows 2 and 23 (the random player, Foundry and Sump; -3.7, -3.4) sit clearly outside the control's spread; all are knockouts down, and the random player presses *Make a run for it* and *Ghost past* far more than the named players.
- **Ladder: rung 1 taken** (standoff `sneak`'s strong keeps its line, drops `alarm -1`; the comment says why). With it no row sits outside the noise control's spread except row 23 at -2.9 against the control's 2.8 (the random player again), and the gate is +3.75. Rung 2 (no clean flee) would bring the max to 2.1 but drops the clean-break feature; left for the user (see Deviations).
- `--checks` and the final per-area numbers: Step 4's final run.
**Status:** Success

### 20261203 01:20 - Step 3: Long guns in tight rooms roll twice
**Action:** `rep.py` (CRLF kept). rules.json values: `long_gun_tight` = `room.tight && item.reach >= 6 ? 1 : 0` before `shot_mod`; `shot_mod` loses `- (room.tight && item.reach >= 6 ? 2 : 0)`; the comment above now gives the rejected flat −2 (25% against 40% at an even shot; the log shows both dice) and that jams and crits read the kept die. combat.json `shoot` check: `"adv": "-val.long_gun_tight"`. areas.json HUD (after `ne_status_tight`): `ne_status_tight_long` when `room.tight && best_item(#firearm+in_hand, item.reach, 0) >= 6`. `ne_status_tight_long` appended to en / ja / zh.csv. sim.json: row 162 appended (Foundry, `smg-5med`, `shooter`, seed 2043, `"traits": { "tight": 1 }`; no earlier row pinned `shooter`, Step 0 A6). Measured: Step 2 + Step 3 on `snap3` → `s3-run.txt`; the final branch (rung 1 included) on `snapF` → `final-run.txt` (4000) and `final2000.txt`; row 162 alone under the flat −2 (`snapT2`) and under two dice (`snapT3`).
**Result:**
- V1 `lint`: 0 errors, 4 warnings (= W0). V6: `"adv": "-val.long_gun_tight"` once on `shoot` (the other `adv` lines are Nerve's `val.steady`); `reach >= 6 ? 2` / `cells >= 6 ? 2` in rules.json: 0. sim.json parses; 979 lines, 979 CRs.
- Step 3 alone (`s2-run.txt` → `s3-run.txt`): 159/162 table lines identical, max |ΔKO| 0.9 pp (the named players swing a blade in tight rooms; only `shooter` and random rows reach the rule). Gate +3.48 → +3.48.
- Row 162 (every room tight, long gun, no blade rule): flat −2 → two dice: `shoot` pass 59.2% → 51.5% (n 39757 → 41100), cleared 17.3% → 14.4%, KO 24.8% → 26.4%. Hits less and clears less than under −2, as expected; the drop is 7.7 points against −2 (the plan's "about 20" is against no penalty).
- Gate on the final branch (V5): **+3.75 pp PASS at 4000**; **+3.92 pp PASS at 2000**. Per-row vs reference at 4000: mean −0.22, sd 0.79, max 2.9; rows > 2.0 pp: 2 (−2.4), 23 (−2.9), 37 (−2.7), all random-player rows (as rung 1 alone).
**Status:** Success

### 20261203 01:23 - Step 4 (part 1): Docs and final run
**Action:** Final run on the branch as committed after Step 3 (scratch `snapF`): `run --runs 4000 --digest --tally --checks` → `final-run.txt`, `run --digest --tally --checks` (2000) → `final2000.txt`, ButcherHunt (f9c8ae1) `run . --with snapF --digest` → `final-bh.txt`; `matched.py` on both; per-area `--checks` aggregation (scratch `checks.py` / `checksR.py`); steadier band (steady-nerve's `band.py`). Docs (`rep.py`, CRLF kept): `rules.md` new § Margins after § Nerve (tier table by button, clean / badly on the button and in the log, the five old bands, natural 1s and 20s unchanged, Nerve's two dice on tiers, long guns in tight rooms) and § Fighting's tight-room bullet; `melee.md` § Tight rooms long-gun bullet; `balance.md` new § Margins (gate, what moved, the ghost-past rung, row 162, Nerve band, `--checks` table by area) and § Tight rooms' intro sentence; `testing.md` EF sentence (`strong` / `bad`, `run.tier`, `adv` on `shoot`, `--checks` columns) and row `162`; `extending.md` Margins bullet under An area of your own, and the patch paragraph (the long-gun rule now lives in `values.long_gun_tight` and `shoot`'s `adv`). Beyond the plan's list, the two docs that quoted the old bands: `commissary.md` (hide's clean -3; "a total of 16" for two finds) and `set-pieces.md` (rising water's find is a clean roll, modifiers counted). V9: `tools/rumour_keys.py`, `tools/zoh_members.py <ZohFramework>`, NE build plain and `-p:SelfTests=true --no-incremental` (`InstallDir` and `GameManaged` passed: scratch install folder, game Managed folder); `bin/`, `obj/` removed after.
**Result:**
- V5 final: gate **+3.75 pp PASS (4000)**, **+3.92 pp PASS (2000)**; `matched.py` exit 0 both. 4000: 0 ERROR/FAIL lines, 84 WARN (83 + `bots.wary[16] never picked an option`: a copied careful rule in row 154's `wary` bot that this dice stream never reaches; the bot list is unchanged). Per-row (4000): mean ΔKO -0.22, sd 0.79, max 2.9; > 2.0 pp: rows 2, 23, 37 (random player). At 2000: sd 1.08, max 4.5 (8 rows > 2.0, two-sample noise at half the runs is larger).
- **2000-run FAIL, row 49** (Foundry `pack_baton` careful, rival memory carry): `memory.rival_beaten should be at least 1, got 0` and `memory.rival_soft should be 1, got 0` (`ef-sim` exits 1 at the default run count; 4000 passes). Investigated with the row alone and its expect floors raised so the sim prints the counts: over a 2000-night chain the rival is met ~300 times and beaten **1** time on master, 1 under the noise control, 1 with the full Step 2, **0** on the final branch (1 at 4000; master 2). A one-in-300 event's floor of 1 at 2000 nights is a coin toss on any dice reshuffle; not caused by a rule (the clean flee runs the same `rival_beat_you` as a pass). Not changed here (a test floor; the user's call).
- V8 ButcherHunt: 25 table lines identical; 2 of 25 digests changed (rows 6 and 17, the random player), 0 FAIL.
- Steadier band (Nerve): 78.2% to 96.0% of the twin's KO (inside 70%-97%); steadier gap +5.70.
- `--checks` (named players, by area): search clean 28.1-28.3%; flee clean 7.8% Sump, 14.0-14.4% Annex / Foundry; sneak clean 29-32%; pick clean 22-23%; feel badly 6.0-6.3%; dive badly 9.0% (Sump); commissary hide clean 41.6%; random player aim clean 34%, force badly 5.7-7.9%; row 162 shoot 51.5%.
- V7: `rg -n clean docs/rules.md docs/balance.md` and `rg -n -- --checks docs/testing.md docs/balance.md` hit in each; anchors `rules.md#margins` / `balance.md#margins` have their headings.
- V9: rumour keys missing 0 / never said 0 / mismatches 0; zoh members problems 0; both builds 0 warnings 0 errors.
**Status:** Success

### 20261203 01:36 - Objective 4, Step 4 (part 2): balance.md refreshed from the final run
**Action:** Parsed `final-run.txt` (table, tally, `--checks`), `final-matched.txt` and `final2000.txt` into scratch `balance-refresh/rows.json` (`parse.py`), and checked every figure against `base-run.txt` to tell which ones were current at base and which were older records. 72 exact-match replacements in `docs/balance.md` (`apply.py`: each anchor checked to occur once before any write; CRLF kept). Size 58871 → 59945 bytes, 752 lines, 752 CRs. § Margins and the first sentence of § Tight rooms are untouched (no diff hunk there).
**Result:**
- Refreshed, by section: headline table (rounded to 0.5; the knife-only line was already right at 19 / 38 / 42); side passages (rows 58–60, `branch_trap` 0.49, `branch_new_boss` 0.79–0.80, paid 4 / 12 / 10%, "32.5% and 38.5% above"); offer rate 11.9% (10–13% per row; about 12% at 2000); Foundry against the Annex (matched and plain tables, +3.75, clears 3.3 less, 16 of 20 pairs, the four exceptions now `pack_baton` pushing and three random rows, weak kits 15–62%); Combat consumables (table, "keep 28% and 35%", 278 credits a night, "close to three Foundry nights' finds"); Plated gun against blade (table and prose: 26 to 30 points, 83% / 40% against 86% / 30%, the Foundry knife row now knocks out a little more than its shooter twin); Commissary job (table, 183 food credits, 15 in drops, one fight in eight, 23 / 12 and 69 / 28 jobs); Carried load (both tables with current twins; per-step bullet rewritten to the new sizes: 2.5 to 4 pp a step, about a point in the Sump careful and the Foundry shotgun careful); Trade kits (table, twins, bullets, the target "53% cleared, about 10% knocked out"); Trade eye (table, "Beside them", the matched start twins, "now +0.6 and -1.2", Chemist bullet rewritten: dust pays in the Sump (+2.1 / -0.2), not in the Foundry (-0.1 / +1.0); band bullet rewritten); Other six trades (table, 130 = 121, apprentice 0.06, hydroponic Foundry twin now -0.3 / +0.4 so "clear more, knock out less" rewritten as within noise, rock bottom no longer "clears the most", band bullet rewritten); Lockdowns (`inquiry` table, one Annex night in four, about 2 days in 3 at 0.27, Commissary careful one in eight, cordon card 33.9 / 22.4 against 36.6 / 22.9); Trade nights: dealing (table, 15 to 21 credits, Deal moves rows under 2 points either way, carried row, buy-outs, lamp, ceiling and floor rewritten to the new figures); Tight rooms (`tight_fights` range, the every-room-tight table and its bullets, warnings 2.2–3.3 pinned and 0.53–1.0 unpinned, `tight_fights` 0.01 or less in the Commissary); Nerve (twin-pair table, kept 78% to 96%, smoke row 85% and +7.0 cleared, `--checks` table, `sneak` and `head_home` sentences, steadier gap +4.3 / +7.1 / +5.70 against +3.75).
- Kept as records (each states the change that landed, against the code of its day): Deeper finds (Before / Now and outcomes), Patrols, the "+3.27 before the night round's camp ... their gaps are now +3.1 and +3.8" sentence (refreshing "now" would credit the camp with today's +5.7 / +5.3), the consumables band rationale ("about two Foundry nights' finds") and "Before this pass", Plated "What they changed above", Commissary room-2 guard and neutrality, the whole Per-enemy distance section (its Base / Now table is that change's record), load neutrality, 8000-run reruns and isolation runs in the trade sections, Lockdowns neutrality, dealing's "from 0.41", "6 to 12", "0.13" and "Rows that existed before", Tight rooms' gate history, Base / Now table, side passages "8.3 → 9.8", "Rows 65 and 68 ... (base 2.4 and 9.1)" and the Commissary "0.25 → 0.27", and Nerve's first paragraph (its neutrality at +3.65).
- Not sourceable from the inputs, left as written: Lockdowns "shut on 92, 131 and 176 of the 300 nights" (rows 112–114's own count is not in the run output) and "0 of 8000 `pack_baton` nights" (the tally reads 0.00 at two decimals, consistent but not proof).
- Findings the doc now states (all already true on master's base run, not caused by this plan; tight rooms raised the Foundry SMG careful row to 23.9% knocked out): the dealing ceiling holds for 7 of 9 Deal rows (Foundry 139 and 140 knock out 0.8 and 1.3 under row 8); the Foundry lamp row 146 is 1.1 under its fence trader row (the bar is 1.0); the Foundry trade-eye twins and the hydroponic and fence twins knock out less than row 8. All within the noise of two 4000-run rows; the doc says so and keeps "kept for a ceiling that fails" as written. Whether any of these calls for tuning is the user's call.
**Status:** Success

### 20261203 01:38 - Objective 4 (part 2) Complete
**Sub-steps:** 1 / 1 (the rest of `docs/balance.md`; part 1, the other docs, § Margins, the final run and ButcherHunt, is the coordinator's entry above)
**Status:** Success
**Notes:** Commit 04d2c2d. Open for the coordinator / user: the stale-on-master ceiling misses the doc now states (dealing 7 of 9, Foundry lamp row 1.1 under, Foundry trade twins under the SMG row); the "+3.1 and +3.8 now" sentence in § Foundry against the Annex and the consumables rationale "about two Foundry nights' finds" kept as records; Lockdowns' "92, 131 and 176 of 300 nights" not re-measured.

### 20261203 01:40 - Post-execution: full verification and review
**Action:** Reviewed the subagent's balance.md refresh (04d2c2d): headline table spot-checked against `final-run.txt` (rows 3, 6, 8, 16, 18 match at 0.5 rounding), the gate section (42.9 / 46.6, +3.75), CRLF kept (752 lines, 752 CRs), § Margins untouched. Fixed its two flagged phrasings: Foundry against the Annex's intel-pair gaps now read as a record ("were +3.1 and +3.8 then"), and the consumables rationale says "two to three Foundry nights' finds", matching the refreshed figure beside it. Reviewed the whole branch diff (pack files, sim.json, locale lines, docs) for comment hygiene: no projex names, labels or line numbers in pack comments; each rationale comment names the rejected alternative (a test of `run.natural`, health instead of alarm, loot instead of risk, the flat −2, the sneak's alarm −1). Cleanup: `bin/`, `obj/` removed from the worktree; snapshots, ef-sim build and run outputs stay in the scratch folder outside every repo.
**Result:** V1 lint 0 errors, 4 warnings (= W0). V2 one match, the bandage roll (Out of Scope). V3 replaced by the probe (162/162). V4 5 keys × 3 locales (+ `ne_status_tight_long`). V5 gate +3.75 (4000) / +3.92 (2000), PASS; per-row band judged against the noise control, rung 1 taken. V6 `adv` on `shoot` once, flat term gone. V7 docs present. V8 ButcherHunt tables identical, 2 random-player digests changed. V9 tools and builds pass. Open for the user: rung 2 (clean flee) and the row-49 2000-run expect floor (Step 4 part 1). Judgment checks for the human: ja / zh lines (drafts from the plan's table, and `ne_status_tight_long`); in the game, "15+ clean" beside "4+ on d20" on *Draw a bead* and the search button, the clean / badly lines on the locker buttons, *Make a run for it*'s clean range while steeled, and the LONG GUN status and "on both of 2d20" on a long gun's shot in a tight room.
**Status:** Success

## Deviations
- **C2 proved by a probe, not by unmoved rows** (Step 1): in-run statuses reach every row's modifier, so no row is guaranteed unmoved; a probe with modifier-shifted thresholds reproduced all 162 reference table lines.
- **C5's 2.0 pp per-row band judged against a measured noise control** (Step 2): a rule-free dice reshuffle already moves 5 rows past 2.0 pp (max 2.8). Ladder rung 1 taken (sneak's clean pass lowers no alarm); rungs 2-4 not taken. Needs the user's ruling: keep as is, or take rung 2 (no clean flee) for a max of 2.1.

- **Five tiers, one without its alarm** (Step 2): ladder rung 1 taken (above).
- **`long_gun_tight` reads `item.reach`**, as the term it replaces did (the plan wrote `cells`).
- **HUD line for the long-gun rule** (`ne_status_tight_long`): no existing text stated the −2, so the key is shown as a HUD status beside TIGHT QUARTERS; en reads "LONG GUN: two dice, keep the worse" (the plan's sentence with the status row's capitalised lead, as STEELED: and AIM +).
- **Row 162 appended** (no tight-pinned `shooter` row existed).
- **Docs beyond the plan's list:** `commissary.md` and `set-pieces.md` quoted the old natural bands; `extending.md`'s patch paragraph named the removed `shot_mod` term.
- **balance.md refresh by a do-projex subagent** (Step 4 part 2), with figures that describe earlier changes kept as records (listed in its entry).

## Issues Encountered
- **2000-run expect floor, row 49** (rival beaten at least once in 2000 carried nights): fails on the final branch (0, met ~300 times) and passes at 4000; master gets 1. Reported, not changed.
- **Log overwritten by a context-mode stub (Step 1 commit ec85343):** the Step 1 entry was added by reading the log back through a tool read that the context-mode hook replaced with a `ctx_search` stub, and the stub was written over the file and committed. Restored from the Step 0 commit (958a454) plus the Step 1 entry, by a Python insert that refuses a stub source. From here the log is edited only by scratch Python scripts (`logins.py`, `rep.py`) that read the file from disk.

## Data Gathered
- Gate (matched Foundry-over-Annex KO): reference +3.65 (4000) / +3.81 (2000) → Step 1 +3.76 → Step 2 full +3.48, rung 1 +3.75, rungs 1-2 +3.55, rungs 1-3 +3.48 → final +3.75 (4000) / +3.92 (2000). Noise control +3.99.
- Per-row noise floor (no rule change, dice reshuffled, 4000 runs): sd 0.87 pp, max 2.8, 5 of 162 rows > 2.0.
- Row 162 (tight shooter): shoot 59.2% → 51.5% vs flat −2; cleared 17.3 → 14.4; KO 24.8 → 26.4.
- `--checks` and steadier band: Step 4 part 1 and docs/balance.md § Margins.

## User Interventions

### 20261203 00:58 - Between Steps 1 and 2: the log had been overwritten
**Context:** Step 2's measurement runs were in progress.
**User Direction:** "What happened there in 2611291759-margin-tiers-log.md" / "I mean, the file seems to be overwritten with a ctx call".
**Action:** Confirmed: the Step 1 commit (ec85343) held a `ctx_search` stub in place of the log. Rebuilt the log from 958a454 plus the Step 1 entry; committed the fix (log only); switched every later log edit to disk-reading Python scripts.
**Result:** Log restored (Step 0 and Step 1 entries); no pack or doc file was affected (the other Step 1 files were written by `rep.py`, which reads from disk).
**Impact on Plan:** None.
