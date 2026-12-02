# Execution Log: Steady nerve

> **Status:** Complete
> **Started:** 20261202 23:12
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611291818-steady-nerve-plan.md
> **Parent:** 2611291818-steady-nerve-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611291818-steady-nerve

## Pre-Check Results
```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611291818-steady-nerve-plan.md

PASS  Plan is committed (8218fb0 projex(revise): steady nerve - luck default, Deal excluded)
WARN  Working tree has 3 uncommitted change(s)

PRE-CHECK PASSED
```
WARN: the 3 uncommitted changes are untracked files on master that are not this execution's (2 projex imagine docs and a workshop description draft). Left alone; worktree mode keeps master's working tree untouched.

## Steps

### 20261202 23:24 - Step 0: Bind and reference run
**Action:** Built `ef-sim` from `git archive` of EF `main` 1730fb9 (421da50 check tiers/advantage/dice odds/luck lines, plus a docs-only commit) into the scratch folder (`dotnet build tools/EfSim -c Release`: 0 warnings, 0 errors); no EF checkout touched. On the untouched worktree: `run --runs 4000 --digest --tally` → `base-run.txt` (603 s), split into `ref-table.txt` (156 `ne_` lines) and `ref-digest.txt` (156 digest lines); `run --digest --tally` (sim.json's 2000) → `base2000.txt`; `tools/matched.py` on each; ButcherHunt (f9c8ae1) `run . --with <worktree> --digest` → `base-bh.txt` (25 digests); `lint` → `base-lint.txt`. Re-read `kit.json` (night kit, `run_start`, `search`, `head_home`), `rules.json` (values, effects, statuses), `areas.json` (`night_base`, `night_area` HUD, area `vars`), `sim.json` (kits, bots, rows), EF `docs/actions.md`, `run-flow.md`, `rooms-events.md`, `packs.md`, `testing.md`.
**Result:**
- G0 (4000 runs/row): **+3.65 pp PASS** (Annex KO 43.47, Foundry KO 47.13); sim.json default 2000: **+3.81 pp PASS**. Both match the post-tight-rooms figures; G0 ≥ +3.2, so no stop.
- W0: `lint`: 0 errors, 4 warnings (master's `ne_enemy_knifer_miss_0` / `ne_enemy_slag_bot_miss_0` placeholder warnings in ja/zh).
- Base run: 0 ERROR/FAIL lines; 68 WARN lines (bot rules never picked, as on master), kept in scratch for comparison.
- A1: EF has `adv` (docs/effects.md:106), `--checks` and `random_never` (PackRun.cs, SimConfig.cs, docs/testing.md). Luck lines on by default: CHANGELOG ("said in the log by default"), `ExpeditionRun.cs` (`area.Luck.Show`), EF tests (`ef_luck_good` lines). ef-sim has no per-run log dump (`--runs 1` prints only the table), so the plan's `rg -c "Luck:"` on a log cannot be run; the default is confirmed from source and tests instead.
- A2: 42 button-level `die` checks with a `dc` (plan counted 41; Deal's `buy_out` and the standoff `decoy`, stranger `seeds`, patrol `shake_down`, `watch_talk` are among the non-eligible). All 21 eligible ids exist with a button-level check: combat.json `read_boss`, `fall_back`, `flee`; events.json patrol `wait` (`interactions.patrol_wait`), `commissary_hide`, `commissary_bolt`, standoff `sneak`, locker `pry` `cut` `pick` `force`, `feel`, `dive`, door `wire`, barricade `pry` `shove`, vent `dash` `valve`, `wade`; kit.json `search`, `head_home`. None has `adv` (`shoot` has none either).
- A3: none of the 21 has an `after`: each gets a new one.
- A4: EF actions.md / run-flow.md: `do`, then `check`, then `after`; `after` runs whatever the check started.
- A5: run-flow.md step 4: only a choice of the open event closes it; a kit action pressed in an event or standoff does not. Step 6: `after_action` fires only for an action that takes a turn, so `"turn": false` skips it in and out of fights.
- A6: 156 rows (0-155). Twin indexes still the planned configs: 3 Sump handmade careful (seed 999), 6 Annex smg-5med careful (1030), 8 Foundry smg-5med careful (1092), 16 Annex smg-5med greedy (1029), 18 Foundry smg-5med greedy (1091). Named bots: careful, shooter, coder, greedy, delver, finisher, doser, doser_p, lifter, trader, wary (`wary` added by tight rooms). **11** `first_except` rules: ten `{ "when": "val.scene.event", "first_except": ["counter"] }` (one per bot but lifter) and lifter's final `{ "first_except": [] }`. A bot whose rules pick nothing is a run problem, not a fallback (PackRun.cs), so only these 11 rules can see a new option. New rows will be 156-161.
- A7: **does not hold.** EF packs.md: an area's key replaces the template's whole value (no deep merge), and every NE area sets its own `vars`, so `vars.nerve` on a template would be lost. Plan's fallback taken: `run.nerve` set in the night kit's `run_start`. Also: the HUD rows and the night kit live in `night_area`, not `night_base`; Step 1's HUD parts go there.
- `#smokes` and the sim kit with 2 `packet_red_cigarette` (the all-items kit at sim.json:104) as planned; `smg-5med` carries none.
**Status:** Success

### 20261202 23:36 - Step 0b: Dice on the buttons
**Action:** `areas.json` `night_base`: `"odds": "dice"` after `luck`, with a comment (display only, need said as the d20 number). Change 2 checked: the plan's three `{n}%` texts — `ne_event_peddler_haggle` is no longer referenced by any pack file (orphan key), `ne_status_haul` no longer exists (its successor `ne_status_deeper` is a HUD line), `ne_event_peddler_counter_info` is prices; `ne_action_lamp_info` / `ne_lamp_browse_info` are a `dice(1, 100)` chance and a price. No `die` check's label or info names `percent`, so no text change. Change 3 superseded (luck line is EF's default, already in Step 0's reference). Change 4: no override. Change 5: ButcherHunt's two areas extend `night_expeditions:night_base` (`hunt.json`); no `{n}%` text in its pack. Proof run on a snapshot copy of the worktree (scratch `snap0b`, so later steps could be prepared meanwhile): `run --runs 4000 --digest --tally` → `odds-run.txt` (616 s); ButcherHunt `run . --with snap0b --digest` → `odds-bh.txt`.
**Result:** V9: `git diff --no-index --stat base-run.txt odds-run.txt` empty (exit 0): table, digests and tally byte-identical; same for `base-bh.txt` / `odds-bh.txt`. Lint: 0 errors, 4 warnings (= W0); EF's dice-area `percent` warning does not fire. `Luck:` count on a one-run log not runnable (no log dump in ef-sim, Step 0 A1).
**Status:** Success

### 20261202 23:37 - Step 1: Nerve, Steel yourself, Have a smoke
**Action:** `rules.json`: status `steadied` (`ne_status_steadied`, stat `steadied` 1, no length) after the old `steady` status; value `steady` (`player.steadied ? 1 : 0`) at the end of `values`; effect `unsteady` (if `player.steadied`: `clear_status` and `run.steadied_used` +1) at the end of `effects`. `kit.json` night kit: `steady` (tactics; room, event, standoff, combat; `"turn": false`; `when run.nerve > 0 && !player.steadied`; two info lines; -1 Nerve, status, `run.steadies` +1, `ne_steady_ok`) and `calm` (supplies; room scene by default; `!run.calms`; one `#smokes`; `run.calms` +1, Nerve +1, `ne_calm_ok`), both before `heal`; `run_start` first sets `run.nerve` 1. `areas.json` `night_area` HUD: `ne_status_nerve` (always) after the alarm part; `ne_status_steadied` (`when player.steadied`, good) after `ne_status_steady`. Comments name the rejected alternatives (a length, a turn's cost, a twin per button, an area var). Sizes: rules.json 82506 → 83864, kit.json 27251 → 29647, areas.json 37190 → 37468; CRLF kept (CR count = line count in each).
**Result:** `lint`: 9 errors, all `missing text` for the 9 Step 3 keys, plus the 4 W0 warnings: the pack loads. Status persistence confirmed in EF source: a status is dropped only when a set `rooms` or `turns` counts down to 0 (`ExpeditionRun.cs`), else only by `clear_status`; no fallback to a run variable needed.
**Status:** Success

### 20261202 23:38 - Step 2: The edge on 21 checks
**Action:** Scripted edit (scratch `edge.py`: a position-tracking JSON-with-comments parser finds each of the 21 actions by file, id and owner path, then inserts text; CRLF kept): each check's `die` line gains `"adv": "val.steady"`, and `"after": [ { "unsteady": {} } ]` follows the `check` object (none had an `after`, Step 0 A3). Both `pry` actions (locker, barricade) included; the patrol `wait` is the shared `interactions.patrol_wait` (the vent and boss-away `wait` choices have no die check and are untouched). Rule comments above `flee` (combat.json: the 21 by group, why attacks, aim and cover are not on it) and above the standoff's `bribe` (events.json: talk, trade, Deal, the stranger and slots keep one die). No button text changed. Self-executed (no do-projex: one scripted pass).
**Result:** V2: `rg -c '"adv": "val.steady"'` combat.json 3, events.json 16, kit.json 2 (21); `rg -c '"unsteady": \{\}'` the same (21). Sizes: combat.json 37949 → 38785, events.json 85251 → 86648, kit.json 29647 → 29777; CR count = line count in each. Diff reviewed: every hunk is the key pair, nothing else moved. Lint: the same 9 Step 3 missing-text errors + W0's 4 warnings; the pack loads.
**Status:** Success

### 20261202 23:39 - Step 3: Text
**Action:** Appended a `# Nerve: Steel yourself and Have a smoke` comment line and the 9 keys to `Localization/en.csv`, `ja.csv`, `zh.csv` (scratch files appended with `cat`, CRLF, no quoting: the CSV reads the rest of the line after the key, commas included, as other lines do). en / ja / zh exactly as the plan's table (ja / zh are drafts for the user).
**Result:** Same line numbers in all three (1362-1370; 1361 the comment); 1370 lines and 1370 CRs per file. V1 `lint`: **0 errors**, 4 warnings (= W0); parity clean. V3: `tools/rumour_keys.py` exit 0 (missing 0, never said 0, mismatches 0); `tools/zoh_members.py` exit 0 with the Zoh Framework folder passed explicitly (problems: 0; from a worktree the default `../ZohFramework` resolves inside `.projexwt`).
**Status:** Success

### 20261202 23:42 - Step 4: Sim players, rows, identity guards
**Action:** `sim.json` by script (scratch `sim4.py`, CRLF kept, result re-parsed as JSON): top-level `"random_never": ["steady", "calm"]` after `version`; every `first_except` list gains `"steady", "calm"` — **11** lists (the ten `["counter"]` event rules of careful, shooter, coder, greedy, delver, finisher, doser, doser_p, trader, wary, and lifter's final `[]`); bots `steadier` (the plan's 4 rules, then careful's 27) and `steadier_p` (the 4, then greedy's 27) after `wary`; kit `smg-smokes` (smg-5med plus 2 `packet_red_cigarette`) after `smg-5med`; rows 156-161 appended: 156 Sump handmade steadier (seed 999, twin of 3), 157 Annex smg-5med steadier (1030, twin of 6), 158 Foundry smg-5med steadier (1092, twin of 8), 159 Annex smg-5med steadier_p (1029, twin of 16), 160 Foundry smg-5med steadier_p (1091, twin of 18), 161 Foundry smg-smokes steadier (1092); `tally` + `steadies`, `steadied_used`, `calms`; `expect.offered` + `steady`, `calm`. No named bot's `pick` lists name either id except the two new bots'. 75761 → 83928 bytes; 978 lines, 978 CRs.
**Result:** Smoke `run --runs 20 --tally`: loads and plays every row; the only FAIL lines are memory `expect` floors a 20-run sample cannot reach (as on master at 20 runs). Tally at 20 runs: `steadies` 0.55-1.20 and `steadied_used` 0.20-0.85 in rows 156-161, 0.00 in rows 151-155; `calms` 1.00 in row 161 only. `steadier_p[0]` (calm) never picks: expected, no steadier_p row carries smokes. `matched.py` needs Step 5 (rows 157 and 159 are Annex rows outside its pairs). Full runs in Step 5.
**Status:** Success

### 20261202 23:54 - Step 5: Identity and measurement
**Action:** `tools/matched.py`: rows 157 and 159 (the Annex steadier rows) in `EXCLUDED` with their reason; `INFO_PAIRS = [(157, 158), (159, 160)]` printed after the trade eye twins as "steadier gap (information)" with a header and a "steadier set (information)" mean line, never touching the exit code (comment names the rejected gate pair); the usage header lists the block. **Fix found while running V4:** with `--checks` the tally parser also read the checks block's `runs[i]` lines as tally rows and the appended-rows tally print died (`KeyError`, exit 1); the parser now stops at `checks:`. On a snapshot copy of the branch (scratch `snap5`): `run --runs 4000 --digest --tally --checks` → `new-run.txt` (658 s); `run --digest --tally` (2000) → `new2000.txt`; ButcherHunt `run . --with snap5 --digest` → `new-bh.txt`. Band read by a scratch script (`band.py`: KO ratios, tallies, `--checks` lines).
**Result:**
- V4 (4000): `matched.py sim.json new-run.txt ref-table.txt ref-digest.txt` → existing table rows identical **156/156**, digest lines identical **156/156**, gate **+3.65 pp PASS = G0**, exit 0; 0 ERROR/FAIL lines. At 2000 against `base2000.txt`: 156/156 and 156/156, gate **+3.81 pp PASS** (= base), exit 0.
- Tally: `steadies` / `steadied_used` non-zero only in rows 156-161, `calms` only in 161 (1.00). New WARN lines are only `bots.steadier[...]` / `bots.steadier_p[...]` never-picked rules: copies of careful/greedy rules those bots leave unpicked too (`steadier[7]`, `[8]`, `[14]`, `[22]`, `[26]` = careful's `[3]`, `[4]`, `[10]`, `[18]`, `[22]`), `[20]` (an event rule these rows never reach), and as expected `steadier_p[0]` (calm: no smokes in its rows) and `steadier_p[3]` (the event rule needs a second point). No `random_never` warning.
- V5: the block prints, 2 pairs: careful Annex 35.5 / 16.5 vs Foundry 30.0 / 20.5 (clr / KO), KO gap +4.0; greedy 54.7 / 29.0 vs 45.2 / 35.7, +6.7; set +5.35 (2000: +4.2, +8.7, +6.45). Above +3.0: nothing to report.
- V6: `git diff --no-index --stat base-bh.txt new-bh.txt` empty: ButcherHunt's 25 digests identical.
- V8: `steadied_used` ≤ `steadies` in every steadier row; `steadies` − `steadied_used` 0.24-0.42 (< 1.0): unspent edges are nights that ended before an eligible roll.
- Band (4000, steadier KO as a share of its twin's): 156/3 84.2% (8.0 vs 9.5), 157/6 87.3% (16.5 vs 18.9), 158/8 87.6% (20.5 vs 23.4), 159/16 88.7% (29.0 vs 32.7), 160/18 91.5% (35.7 vs 39.0); smokes row 161 vs 158 94.1% (19.3 vs 20.5, not below 70%). All inside 70%-97%: **keep as planned**, no lever pulled. Steadies 0.49-0.80 a night, used 0.25-0.51; smokes row 1.35 / 0.93.
- `--checks` (twin → steadier pass%): flee 43.5 → 56.7 (Sump careful), 44.1 → 58.0, 46.0 → 64.4, 43.5 → 54.0, 42.4 → 53.5; head_home 81-85 → 82-87; search +0.6 to +1.7; sneak and read_boss within a few points either way (few rolls, other dice). The bot spends its point when hurt, so flee carries most of it.
**Status:** Success

### 20261203 00:00 - Step 6: Docs
**Action:** `docs/rules.md`: new § Nerve after § The room ahead (dice on the buttons; the pool, *Steel yourself* free and its STEELED status; the 21 by group with their button names; what never takes it, with the sentence "Nerve never applies to Deal, Buy them out or selling."; one point a night makes the choice of roll the decision; two-dice numbers; luck per die; *Have a smoke*); § Fighting's "The percentage shown on the button already includes this penalty" → "The odds shown on the button already include this penalty" (buttons show dice since Step 0b). `docs/balance.md`: new § Nerve at the end (neutrality: rows 0-155 and digests unchanged at 4000 and 2000, gate +3.65 / +3.81, ButcherHunt unchanged; the bots; twin table at 4000 with KO kept and steadies/used a night; band verdict; `--checks` table for `flee`, `sneak`, `head_home`, `search`; steadier gap). `docs/testing.md`: EF requirement sentence (check tiers and advantage: `adv`, `"odds": "dice"`, `random_never`; luck lines in every digest by EF default; `--checks` block and `matched.py`); rows `156–161` table entry; `steadier` / `steadier_p` bullet with the identity guards (all 11 `first_except` lists named, `trader` and `wary` included); tally count thirty-one → thirty-four with the three names; `EXCLUDED` now twelve with `157`, `159`; steadier gap bullet; positional-coupling list. `docs/extending.md`: "Nerve (optional)" bullet under An area of your own (the fighting kit's checks take the edge, buttons live in the `night` kit, `run.nerve` from `run_start`, `night_expeditions:steadied`, `"adv": "val.night_expeditions.steady"` with `night_expeditions:unsteady`, `random_never` for add-on random rows). `README.md`: one "What makes a night" bullet. All CRLF kept (CR count = line count).
**Result:** V7: `rg -c Nerve` rules.md 4, balance.md 3, testing.md 7, extending.md 4, README.md 1; `rg -n "Nerve never applies" docs/rules.md` 1 hit (line 106, in § Nerve). New anchors `rules.md#nerve` / `balance.md#nerve` have their headings. UI names checked against en.csv. V9 builds (NE csproj, `-p:InstallDir=<scratch>\install\`, and `-p:GameManaged=<game>\Probably Stolen_Data\Managed\` since the csproj's relative game path does not resolve from a worktree): plain and `-p:SelfTests=true`, both 0 warnings 0 errors (also `--no-incremental`); `bin/`, `obj/` removed from the worktree after. Sizes: 31234 docs/rules.md 55334 docs/balance.md 34470 docs/testing.md 36038 docs/extending.md 10966 README.md 168042 total.
**Status:** Success

### 20261203 00:01 - Post-execution: full verification and review
**Action:** Re-checked the suite against the committed branch; reviewed the full branch diff (pack files, `sim.json`, `matched.py`, docs) for comment hygiene (no projex names, labels or line numbers in pack or tool comments; rationale comments name the rejected alternative: a status length, a turn's cost, a twin button per check, an area var, a gate pair) and for drift. Cleanup: `bin/`, `obj/` removed from the worktree; the snapshot copies, ef-sim build and run outputs stay in the scratch folder outside both repos.
**Result:** V1 lint 0 errors, 4 warnings (= W0). V2 21 / 21 (combat 3, events 16, kit 2). V3 both scripts pass. V4 156/156 table lines and digests identical at 4000 and at 2000, gate +3.65 / +3.81 = reference, exit 0. V5 steadier gap block, 2 pairs. V6 ButcherHunt identical. V7 present, the Deal sentence once in § Nerve. V8 holds. V9 (Step 0b) display byte-identical; builds pass. Band inside 70%-97% for every pair, no tuning. Judgment checks for the human: the ja / zh lines (drafts), and in the game whether *Steel yourself* reads as a choice, the STEELED status and "N+ on either of 2d20" on the steadied buttons, and the dice odds on every die button.
**Status:** Success

## Deviations
- **`run.nerve` set in the night kit's `run_start`, not `vars.nerve` on `night_base`** (A7, the plan's own fallback): an area's `vars` replace a template's whole `vars` (EF packs.md), and every NE area sets its own. Same value (1) every night.
- **HUD parts in `night_area`**, where NE's HUD rows live; `night_base` has none.
- **11 `first_except` lists, not 9 or 10**: the `wary` bot (tight rooms) carries one too; all get `"steady", "calm"`.
- **`matched.py` tally parser stops at the `--checks` block** (not in the plan): the plan's V4 command (`--checks` output into `matched.py`) crashed on the appended-rows tally print, since the checks block also prints `runs[i]` lines. One-line fix in the same file Step 5 edits.
- **Rows 157 and 159 added to `EXCLUDED`**: `matched.py` requires every Annex row to be paired or excluded; the plan's "no matched.py pair" needs the exclusion entries.
- **`rules.md` § Fighting wording** ("percentage shown on the button" → "odds shown on the button"): not listed in Step 6, but Step 0b made the buttons show dice, so the old sentence was wrong.
- **`extending.md` names the real cross-pack forms**: `val.night_expeditions.steady` (EF's `val.PACK.NAME`) and `run.nerve` from `run_start` instead of the plan's `"night_expeditions:…"` value name and `vars.nerve`.

## Issues Encountered
- Context-mode hook stubs large reads and large shell output: files read in slices, shell output redirected to scratch files, edits by exact-match replacement or position-tracking scripts with sizes and CR counts checked after each.
- The `$` shell refused a command carrying literal CR characters; CSV lines were appended from scratch files with `cat`.
- ef-sim has no per-run log dump, so the plan's `Luck:` line count could not run (Step 0 A1).
- `matched.py` crashed on `--checks` output (Step 5; fixed).
- NE's csproj game path is relative to the main checkout; worktree builds pass `GameManaged` explicitly.

## Data Gathered
- Gate (matched Foundry-over-Annex KO): base +3.65 (4000) / +3.81 (2000) → branch +3.65 / +3.81: identical (156/156 table lines and digests at both run counts).
- Steadier gap (information): +4.0 careful, +6.7 greedy, set +5.35 (4000).
- Band and `--checks`: Step 5.

## User Interventions
None.
