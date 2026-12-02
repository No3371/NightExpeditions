# Execution Log: Tight rooms

> **Status:** Complete
> **Started:** 20261202 13:11
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611291403-tight-rooms-plan.md
> **Parent:** 2611291403-tight-rooms-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611291403-tight-rooms

## Pre-Check Results
```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611291403-tight-rooms-plan.md

PASS  Plan is committed (f556b89 projex(revise): tight rooms - trader bot step)
WARN  Working tree has 5 uncommitted change(s)

PRE-CHECK PASSED
```
WARN: the 5 uncommitted changes are untracked files another agent left on master (4 projex docs, among them the Substation imagine and plan, and a workshop description draft). Not this execution's; left alone. Worktree mode keeps master's working tree untouched.

## Steps

### 20261202 13:25 - Step 0: Bind the in-flight work
**Action:** Read NE `git log` (master 38d0b1c) and EF `git log` (main d0f53c0); re-read `combat.json`, `rules.json` values and fight effects, `kit.json` press_on / side_passage / search / kit hooks, `areas.json`, `sim.json` kits, bots and rows, EF `docs/combat.md` Distance, `docs/rooms-events.md` Rooms ahead, `docs/items.md` sizes. Built EF ef-sim (Release, main d0f53c0, traits included) and ran base on the untouched worktree: `ef-sim run <wt> --runs 4000 --digest --tally` → scratch base4000.txt (510 s) and `ef-sim run <wt> --digest --tally` (sim.json's 2000) → base2000.txt (253 s); `tools/matched.py` on each.
**Result:**
- A1 per-enemy distance: merged (NE 0c07537 "per-enemy distance, run.close retired"; EF 39bd828). Per-enemy stat `close` (0 far, >0 close), every enemy arrives far unless set. Make-all-close = `close_all` (rules.json effect, `for_each` set `target.close` 1), called by `fight_now` when `arg.close`. Fight starts: `fight_now` (every non-boss fight, the boss's own plain fight too), `enter_final`'s alarm≥8 `engage` (boss room, never tight), `sump_warren`'s `engage` (already `close_all`). Joiners: `call_for_help` `spawn`, `stranger_returns`/`bring_back` `muster ... add` — all arrive far. The night kit already has an `appeared` hook (kit.json, `on.appeared`: cornered past a side passage), which fires for every enemy that enters, `self` = the enemy. Openers: the player's `fall_back` is the only thing that sets `close` to 0; no enemy intent or effect opens distance (`charge` and `enemy_attack` only close). Melee-style behaviors read `self.close` (charge when far).
- A2 load: merged (EF 77d84fd carried-load reads; NE `val.load_cells`, `val.load` -1/0/1/2). `val.load` is one separable term, added to `flee_dc` (the fight's evasion), `sneak_dc`, `home_dc`, and two hides. 3h binds to `flee_dc`'s `+ val.load` (C4: the load cost in tight fights).
- A3 gun sizes: every sim gun carries `cells`, `reach`, `breadth` (game facts: pistol-class 10 cells reach 4; SMG and shotgun 17 cells reach 7). **Drift:** `cells` is the grid-cell count, so `item.cells >= 6` is true of every gun, pistols included. The plan's stated intent (pistols unaffected; "SMG >= 6, handmade pistol < 6, shotgun >= 6") matches `reach` (longer side of the box), not `cells`. Bound the long-gun test to `item.reach >= 6` (same threshold and same read as long blades). Recorded in Deviations.
- A4 weights x10: landed (576d1e4; `sump_plain` weight 60).
- A5 Commissary guards: guards walk floor rooms; from the second stockroom a guard checks the back (`commissary_watch` event: hide, failure musters a guard and fights). So a tight aisle can host a fight; Step 3 rules apply unchanged.
- A6 base gate: 4000 runs/row **+3.18 pp PASS** (Annex KO 42.78, Foundry KO 45.96); sim.json default 2000 **+2.94 pp FAIL** (already under the bar on master). Budget at 4000: 0.18 pp.
- A7 rows: **147** (0-146), not 74; bots `careful, shooter, coder, greedy, delver, finisher, doser, doser_p, lifter, trader` (+ built-in `random`). New rows renumber to 147-155; seeds 2044-2052 unused. Plated rows are now 65-70 (shooter/careful/knife in the Sump 65-67, Foundry 68-70); stacking comparisons become 152 vs 66/147 and 153 vs 69/150. `lifter` has a combat rule but no plated rule. No sim kit carries a long gun without a blade, so the `wary` rule could never fire on any existing kit: Step 6 adds kit `smg-noblade` (smg-5med without the knife) for the `wary` row.
- EF ef-sim built clean; base runs: 0 ERROR/FAIL lines. Base WARN lines kept in scratch for comparison.
**Status:** Success

### 20261202 13:27 - Step 1: Decide `tight` one room ahead
**Action:** `rules.json`: value `tight_chance` (before `branch_open`); effect `decide_ahead` (after `enter_room`); `enter_room` appends `run.ahead_told` reset, the `ne_room_tight` arrival line when `room.tight`, and `decide_ahead`, after the travel line. `areas.json`: `entrance` gets `enter: [decide_ahead]` (its `tell_ahead` comes in Step 2); vars `tight` Sump 25, Annex 15, Foundry 15, Commissary 35 with `stock_rooms` 2, and the Commissary layout's stock count reads `run.stock_rooms`. `kit.json` `side_passage`: `decide_ahead` between `reroute` and `next_room`. Comments name the rejected alternatives (deciding at the room's end; a tight boss room; a tight shop floor).
**Result:**  3 files changed, 37 insertions(+), 8 deletions(-). `ef-sim lint --strict`: 1 error `missing text night_expeditions:ne_room_tight` (key lands in Step 5, expected) and the 4 placeholder warnings master already has (`ne_enemy_knifer_miss_0`, `ne_enemy_slag_bot_miss_0` in ja/zh; master's own `lint --strict` exits 1 on them too). Smoke `ef-sim run --runs 20 --tally`: loads and plays every row; only FAIL lines are the missing key and memory `expect` floors a 20-run sample can't reach. Full runs (V2) wait for Step 6/7, after the text lands.
**Status:** Success

### 20261202 13:28 - Step 2: Tell the player
**Action:** `kit.json` `press_on.info`: `{ when: next.heard_tight, text: ne_action_press_tight_info, tone: bad }`. `rules.json`: effect `tell_ahead` (after `decide_ahead`, as planned: `next.heard_tight`, `!run.ahead_told`, scene `room`; sets `run.ahead_told`, adds `run.heard_ahead`, says `{area}_ahead_tight` as a hint); called at the end of `floor_tail`. `areas.json`: `entrance` enter is now `[decide_ahead, tell_ahead]`; `tell_ahead` closes `commissary_stock` and `commissary_floor` enter; HUD third row gets `{ when: room.tight, text: ne_status_tight, tone: bad }` right after the round counter (the plan's "after the range parts": the range part moved to the enemy line with per-enemy distance, so the round counter is the first part left). `combat.json` `combat_end` won branch: `tell_ahead` after `ne_fight_won`, only when `!run.boss_fight`.
**Result:** Lint: 3 errors, all missing-text for the Step 5 keys (`ne_action_press_tight_info`, `ne_room_tight`, `ne_status_tight`), plus master's 4 warnings. Smoke run (20/row): missing text at run time for `ne_{sump,annex,foundry,commissary}_ahead_tight`, `ne_room_tight`, `ne_status_tight`, `ne_action_press_tight_info` — so the hint fires in all four areas, the arrival line and HUD part show; nothing else new (other FAILs are small-sample `expect` floors and never-offered ids).
**Status:** Success

### 20261202 13:30 - Step 3: What tight does in a fight
**Action:**
- 3a/3b bound to the night kit's `appeared` hook (kit.json): `{ if room.tight: set self.close 1 }`. Every enemy that enters while the room is tight is close: the fight's own enemies (mustered before `fight_now`, a standoff's included) and joiners (`call_for_help` spawn, `stranger_returns`, `bring_back`). One hook instead of edits to `fight_now` plus each joiner (deviation in form, same outcome as planned; comment names the rejected per-start `close_all`).
- 3c `fall_back` `when`: `any_enemy(target.close) && !room.tight`. No other opener exists (Step 0, A1), so nothing else needed a gate; melee behaviors already pick close-range intents when `self.close`.
- 3d no edit (as planned).
- 3e `melee_reach`: `(run.rushing && item.reach >= 6 ? 1 : 0) - (room.tight && item.reach >= 6 ? 1 : 0)`.
- 3f `cover` gets `when: !room.tight`; `aim` `when` `run.aim < (room.tight ? 3 : 5)`, success `min(room.tight ? 3 : 5, ...)`.
- 3g `shot_mod` appends `- (room.tight && item.reach >= 6 ? 2 : 0)` (**reach, not cells** — Step 0, A3); `shoot` alarm `item.suppressed ? 0 : room.tight ? 2 : 1`.
- 3h `flee_dc`: `+ val.load * (room.tight ? 2 : 1)` (the fight's evasion only; `sneak_dc`/`home_dc` unchanged, comment says why).
- 3i tally vars: `run.tight_fights` in `combat_start`, `run.tight_swings` in `melee` `do`.
- Rationale comments above `shot_mod` (reach 6+, why not cells), `melee_reach` (reach 6+, rush term left alone), cover, aim, fall_back, alarm.
**Result:** Lint: only the 3 Step 5 missing-text errors + master's 4 warnings. Smoke run (20/row): plays every row; no new FAIL kinds. V4 as written (`[^}]{0,300}`) finds 1 (cover): `fall_back`'s long rationale comment puts its `when` ~360 chars after the id; with `{0,700}` both `cover` and `fall_back` match (2, as expected: no further opener). Behavioural proof (tight fights counted, melee swung, no fall_back/cover in tight rooms) comes with the pinned rows in Step 6.
**Status:** Success

### 20261202 13:31 - Step 4: Commissary stock aisles
**Action:** `kit.json` `search` failure, plain branch: `alarm` is `room.tight && run.commissary ? 2 : 1`, comment says why the aisles and not the floor. `docs/commissary.md`: room table notes 35% tight aisles; new "Tight aisles" paragraph (chance, decided one room ahead, failed search +2, fights in an aisle play by the tight rules, floor never tight). Links point at the `melee.md#tight-rooms` and `rules.md#the-room-ahead` sections Step 8 writes.
**Result:** Lint: lint night_expeditions: 3 error(s), 4 warning(s) (the 3 Step 5 keys only). A5 held: guards reach a stock aisle only through `commissary_watch` (room 2+), so the search term is the aisle's everyday effect.
**Status:** Success

### 20261202 13:32 - Step 5: Text in three locales
**Action:** Inserted 7 keys in `Localization/en.csv`, `ja.csv`, `zh.csv` at the same key order in each: `ne_status_tight` after `ne_status_cover`; `ne_room_tight` after `ne_room_header`; `ne_{sump,annex,foundry,commissary}_ahead_tight` after each area's `_intro`; `ne_action_press_tight_info` after `ne_action_press_leave_info`. en: the plan's drafts verbatim (written bare, no quotes, per the CSV rule; the Commissary line's comma is fine bare). ja/zh: translated in each file's register (ja `狭所`, zh `狭窄空间` for the HUD, matching `ne_status_cover`'s short form).
**Result:** V7: 7 per file (en, ja, zh). Same line numbers in all three (13, 92, 440, 472, 591, 892, 1231). Lint: **0 errors**, master's 4 placeholder warnings only.
**Status:** Success

### 20261202 13:42 - Step 6: Sim
**Action:** `sim.json` (scripted edit, CRLF kept): the rule `{ when: val.scene.combat && room.tight && carried(#melee+in_hand) > 0, pick: [melee] }` right after the plated rule in `careful`, `coder`, `greedy`, `delver`, `finisher`, `doser`, `doser_p`, `trader` (8; `trader` exists, Deal merged), and before `lifter`'s combat rule (no plated rule there; `"target": "weakest"` kept as its own combat rule has). `shooter` untouched. New bot `wary` = `careful` plus `{ when: next.heard_tight && carried(#melee) == 0 && best_item(#firearm, item.reach, 0) >= 6 && player.hp * 10 < player.max_hp * 9, pick: [head_home] }` before its `head_home` rule (**reach** for the long-gun test, Step 0 A3). New kit `smg-noblade` (smg-5med without the combat knife; deviation, Step 0 A7: no sim kit had a long gun and no blade, so the `wary` rule could never fire). Tally appends `tight_fights`, `tight_swings`, `heard_ahead`. Rows 147-155 (seeds 2044-2052, all 2000 runs): 147 Sump smg careful tight; 148 Sump handmade careful tight; 149 Sump knife careful tight; 150 Foundry smg-5med careful tight; 151 Foundry knife careful tight; 152 Sump smg careful tight + `ne_sim_foe`; 153 Foundry smg-5med careful tight + `ne_sim_foe`; 154 Foundry `smg-noblade` `wary`; 155 Commissary smg lifter tight (row 71 has no extra setup, so none copied). No `expect` changes.
**Result:** Full runs on the branch: `--runs 4000 --digest --tally` (534 s) and sim.json's 2000 (277 s). V2: exit 0, no ERROR/FAIL line in either. V3: no `WARN tally` for `tight_fights`, `tight_swings`, `heard_ahead`. `bots.wary[...] never picked` warns for 3, 4, 8, 10, 11, 17, 18, 22 — copies of `careful` rules that `careful` itself leaves unpicked (3, 4) or that one blade-less row never reaches (8 is the tight→melee rule: `smg-noblade` has no blade; 10, 11, 17, 18, 22 standoff/event rules). The new rule, `wary[25]`, picks (not in the list). Every other bot's tight→melee rule picks (no `careful[8]`, `coder[8]`, `greedy[8]`, `delver[8]`, `finisher[8]`, `doser[15]`, `doser_p[15]`, `lifter[1]`, `trader[8]` warning); the rest of the WARN diff against base is the +1 index shift. Pinned rows at 4000: `tight_fights` 1.06-2.08 per night, `tight_swings` 3.7-10.3, `heard_ahead` 2.2-3.2; the `wary` row 154 hears 0.80 a night and turns home on it. Gate measured in Step 7.
**Status:** Success

### 20261202 13:45 - Step 7: Balance and the gate
**Action:** `tools/matched.py sim.json run4000.txt` and `... run2000.txt` (V6); per-row compare script (scratch) on base vs branch at 4000. `docs/balance.md`: new section "Tight rooms" (chances and hint accuracy table with P(tight | heard) 71% Sump, 57% Annex/Foundry, 80% Commissary; gate move; 16-row base→now table; side-passage rows; every-room-tight table for rows 147-155 with tallies and compare rows; plated stacking; the warning; the Commissary). Headline table at the top, the knife line, the side-passage rows 58-60 and the branch-offered share re-measured (they all move with the dice stream), with a pointer to the new section. `docs/testing.md`: EF room-traits requirement sentence; rows 147-155 entry; tally count 28→31 (the page said twenty-six, stale since the deal counters) and the three new tallies.
**Result:**
- V6 gate at **4000 runs/row: +3.65 pp PASS** (base +3.18; Annex KO 42.78 → 43.47, Foundry 45.96 → 47.13). At sim.json's **2000: +3.81 pp PASS** (base +2.94 FAIL). No tuning needed (Step 7 action 2 not triggered).
- Per-row (4000): gun kits with a knife lose clears (the bots swing the knife in tight fights): Sump SMG careful 90.8 → 85.5, Annex shotgun careful 46.8 → 38.9, Foundry SMG careful 35.0 → 29.7; KO moves +4.3 at most (Foundry shotgun careful 17.9 → 22.2). Handmade (pistol, unaffected) clears more in the Sump (48.3 → 53.4 careful). Knife rows within ±2.
- J1 plated stacking: 152 (Sump tight+plated) KO 1.6 vs 66 (plated) 1.7 / 147 (tight) 2.6; 153 (Foundry tight+plated) KO 14.6 vs 69 (plated) 10.6 / 150 (tight) 34.1. Stacking is milder than tight alone (plated enemies hit weakly; a blade answers both). Reported, not tuned (plan Q3).
- C3: heard rates match the formula (pinned rows hear 2.2-3.2 warnings a night: 75% of decided rooms).
- Every digest changed (0 of 147 identical), as the plan expected: the decision draws dice each room.
**Status:** Success

### 20261202 13:48 - Step 8: Docs
**Action:** `docs/melee.md`: section "Tight rooms" (every rule from Step 3 with numbers and the why), the three long weapons' table rows note -1 in tight rooms, "For modders" names `melee_reach`'s and `shot_mod`'s tight terms. `docs/rules.md`: Fighting gets a "Tight rooms" bullet and running's load-twice note; new section "The room ahead" (decided on arrival, chances, boss room and shop floor never, hint 75/10 and how right a warning is, where it is heard, HUD, side passage). `docs/extending.md`: `vars.tight` in the where-the-numbers-live table plus `values.tight_chance`; patch note for `shot_mod`/`melee_reach`/`flee_dc`'s `room.tight` terms; "Tight rooms (optional)" bullet for areas extending `night_area` (`vars.tight`, `{area}_ahead_tight`, shared trait names `tight`/`heard_tight` readable as `room.`/`next.`). `README.md`: the "What makes a night" bullet. (`docs/commissary.md` was Step 4.) UI names checked against en.csv (*Push deeper*, *Break back to range*, *Duck into cover*).
**Result:** V5: `room.tight|next.(tight|heard_tight)` 17 across the four pack files (combat 7, rules 6, kit 3, areas 1; ≥ 10). Every new anchor (`melee.md#tight-rooms`, `rules.md#the-room-ahead`, `balance.md#tight-rooms`) has its heading. Cross-pack check (not in the plan, Impact Analysis "other packs"): ButcherHunt `lint --strict --with <this branch>` 0 errors 0 warnings; its 25 digests at 4000 runs are identical with master NE and with this branch, "all checks passed".
**Status:** Success

### 20261202 13:49 - Post-execution: full verification and review
**Action:** Re-ran nothing in the pack after Step 6's full runs (Steps 7-8 touched docs only). Extra behavioural check in a scratch copy of the pack (not committed, deleted after): instrumented `start_swing` (count rushes in tight rooms) and `combat_start` (count tight fights opening with any enemy far), rows 147/150/152 at 1000 runs. Reviewed the full branch diff for comment hygiene (no projex names, labels or line numbers in pack comments; rationale comments name the rejected alternative).
**Result:** `rush_tight` 0.00 and `far_tight` 0.00 in every run (tallies warned "0 in every run", the expected outcome) while `tight_fights` 1.52-1.71 and `tight_swings` 6.5-9.8 a night: every enemy is close in a tight room, joiners included, and no swing there is a rush. Verification suite: V1 lint 0 errors (master's 4 placeholder warnings remain; master's own `lint --strict` exits 1 on them, not this plan's); V2 exit 0, no ERROR/FAIL at 4000 and 2000; V3 tallies non-zero, `wary`'s new rule picks (copied-rule warnings explained in Step 6); V4 2 with the window widened to 700 (1 as written, see Step 3); V5 17; V6 +3.65 pp at 4000 PASS (+3.81 at 2000); V7 7/7/7. J1 reported (Step 7). J2/J3 are the human's: lines in ja/zh and an in-game play.
**Status:** Success

## Deviations
- **Long-gun test bound to `item.reach >= 6`, not `item.cells >= 6`** (`shot_mod`, `wary` rule). `cells` is the grid-cell count (pistol 10, SMG/shotgun 17), so the planned test would have hit every gun; the plan's intent (pistols unaffected; SMG ≥ 6, pistol < 6, shotgun ≥ 6) matches `reach` (pistol 4, SMG/shotgun 7). Within scope.
- **3a/3b via the night kit's `appeared` hook** rather than edits to `fight_now` and each joiner: one place covers every arrival; same outcome, proved by the instrumented run.
- **3c**: `fall_back` is the only opener; no enemy intent opens distance, so nothing else was gated.
- **3h** bound to `flee_dc` only (the fight's evasion, C4); `sneak_dc`, `home_dc` and the hides unchanged.
- **Rows renumbered** 74-82 → 147-155 (A7: 147 rows on master); stacking compares 152 vs 66/147 and 153 vs 69/150.
- **New kit `smg-noblade`** for the `wary` row: no existing kit had a long gun without a blade, so the `wary` rule could never fire.
- **`lifter`'s tight rule carries `"target": "weakest"`**, as its own combat rule does.
- **HUD part placed after the round counter**: the range part the plan named moved into the enemy line with per-enemy distance.
- **Docs beyond the plan's list**: `balance.md`'s headline table, knife line, side-passage rows and branch-offered share re-measured (the dice stream moved them); `testing.md`'s tally count corrected (26 → 31; it was already stale at 28).

## Issues Encountered
- Context-mode hook stubs large reads; files were read in slices and edited by exact-match scripts (sizes logged per edit).
- Lint/smoke between Steps 1-4 failed only on the text keys Step 5 adds (expected by the plan's step order).

## Data Gathered
- Gate (matched Foundry-over-Annex KO): base +3.18 (4000) / +2.94 (2000) → branch +3.65 (4000) / +3.81 (2000).
- See Step 7 and `docs/balance.md` § Tight rooms for per-row tables.

## User Interventions
None.
