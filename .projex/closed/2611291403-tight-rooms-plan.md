# Tight rooms: cramped places hinted one room ahead

> **Status:** Complete
> **Completed:** 2026-12-02
> **Walkthrough:** 2611291403-tight-rooms-walkthrough.md
> **Log:** 2611291403-tight-rooms-log.md
> **Auto-Close:** Yes
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request (orchestrator brief: first consumer of EF room traits, "tight rooms" per M6 of 2611290350-melee-purpose-proposal.md with the user's six-point review applied). The proposal is still Draft; the user's review is the accepted direction for M6 only.
> **Related Projex:** 2611291403-room-traits-ahead-plan.md (ExpeditionFramework, upstream: `traits` effect, `next.*`/`room.*`, ef-sim `traits` pins) | 2611290350-melee-purpose-proposal.md (M6 source) | 2611291336-weights-x10-plan.md (lands first; weights ×10 in the same pack files) | 2611142022-night-set-pieces-proposal.md (set-piece vehicle M6 mentions; not used)
> **Worktree:** Yes

---

## Summary

Some rooms in the Sump, Annex Nine, the Foundry and the Commissary's stock aisles are **tight**: every enemy starts close, nobody can open distance, long guns and long blades lose to the walls, and a shot rings down the pipe. The pack decides each room's `tight` one room ahead with EF's `traits` effect and tells the player before they press on, through a line on "Push deeper" and a line in the log, so the player can weigh their kit (draw the knife, keep the pistol, or go home). The hint is honest about three times in four: `tight` is the truth, `heard_tight` is what the player hears.

**Scope:** NE repo only: `ExpeditionFramework/{rules,combat,kit,areas}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `docs/{melee,rules,balance,testing,commissary,extending}.md`, `README.md`.
**Estimated Changes:** 4 pack files (~2 shared effects, 2 values, ~12 edited actions/values, 4 area vars), 7 text keys × 3 locales, `sim.json` (1 rule in 8 bots (9 if `trader` exists), 1 new bot, ~9 rows, 2 tally names), 6 docs + README.

### The user's review, applied

| # | Review point | Where |
|---|---|---|
| 1 | Built on per-enemy distance: tight = every enemy starts close, nobody opens distance. Rush penalty and reach refund moot; only −1 for long (reach ≥ 6) weapons stays | Step 3 |
| 2 | Annex and Foundry same tight chance (15); Sump may differ (25). Gate +3.56 vs +3.0 bar | Step 1 vars; Step 7 gate |
| 3 | Long-gun test uses item sizes (`item.cells >= 6`) from the other agent's ef-sim kits; a cramped room makes a heavy load cost more | Step 3 (3e, 3h) |
| 4 | Watch stacking with plated enemies (`23ff5e5`); bot rule "tight → melee" | Step 6 rows + rule; Step 7 table |
| 5 | Hint is EF infra (traits), not a per-fight roll; optional intel raise of the chance | Steps 1-2; intel raise → Out of Scope (follow-up, design noted) |
| 6 | Commissary stock aisles may be tight | Step 4 |

---

## Objective

### Problem / Gap / Need

Melee has no room where it is the right tool (proposal M6). A per-fight tight roll would surprise the player after they committed; the point is to let them judge their kit beforehand, which needs the room decided one step ahead (EF `traits`).

### Success Criteria

- [ ] C1: Each floor, set piece and Commissary stock room has `tight` decided one room ahead at the area's chance (Sump 25, Annex 15, Foundry 15, Commissary stock 35, Commissary floor 0); the boss room never; a side passage's first room is decided as it is taken.
- [ ] C2: The player is told before moving: "Push deeper" shows `ne_action_press_tight_info` while `next.heard_tight`; the log says `{area}_ahead_tight` once per room when the room's business is done (room scene, or a won fight); arriving in a tight room says `ne_room_tight`; HUD shows `ne_status_tight` while in one.
- [ ] C3: Honesty: `heard_tight` is 1 for 75% of tight rooms and 10% of open ones.
- [ ] C4: In a tight room's fights: every enemy close from the start and after arrivals; `fall_back` and any distance-opening option not offered; `cover` not offered; `aim` caps at +3; guns with `item.cells >= 6` −2 to hit; an unsuppressed shot +2 alarm; melee weapons with `item.reach >= 6` −1 to hit; the load evasion cost doubled.
- [ ] C5: Bots: every combat bot but `shooter` swings a melee weapon in hand in a tight fight; new bot `wary` turns home on a heard tight room with no blade and a long gun.
- [ ] C6: Sim rows pin `tight` (Sump, Foundry, Commissary; with and without plated), all lint/run clean; matched Foundry-over-Annex KO gap ≥ +3.0 pp.
- [ ] C7: Lines in en, ja, zh; docs updated with rules, numbers and the stacking table.

### Out of Scope

- An intel card or rumour that raises tonight's tight chance (review 5, optional). Follow-up design: a told slot `ducts` per area on an empty-effect pool, and the area var `"tight": "15 + 30 * intel(ducts)"` (area `vars` are read at run start, where `intel()` works). Left out because a new slot shifts every intel roll and `intel_max` order, a second balance move on top of this one.
- Migrating `run.next_hot` / `run.next_mod` / `run.next_quiet` to traits.
- Set pieces for the Annex and Foundry (M6's other vehicle), M1-M5, M7-M12.

---

## Context

### Current State (NE `master` dda1c45, re-read after the other agent lands)

- **Room flow.** Every floor and set piece starts with `enter_room` (`rules.json:624-637`: resets `run.searches`, `run.branch_offer`, logs header + travel line); plain floors then `forecast_room` or `room_table`, `uncast late`, `floor_tail` (`rules.json:693-705`); set pieces (`areas.json:28-80`) call `enter_room` … `floor_tail` too; Commissary rooms call `enter_room` only (`areas.json:9-13`); `enter_final` (`rules.json:708-757`) is the boss room. `entrance` is `{ }` (`areas.json:4`), template `entrance: "entrance"` (`areas.json:121`).
- **Distance (today).** One flag `run.close`: set by `fight_now` from `arg.close` (`rules.json:214-222`), `start_swing` rush (`combat.json:49-56`), melee-style `charge` intent (`combat.json:108-109`, `:537`, behaviors `:579-586`), cleared by `fall_back` (`combat.json:328-340`) and `combat_end` (`:458`). Reads: `flee_dc`, `shot_mod`, `melee_mod`, `melee_reach`, `shot_hit` damage (`rules.json:74-91`, `combat.json:29`), HUD (`areas.json:236-237`), melee labels (`combat.json:257`, `:276`). **The other agent is replacing this with per-enemy distance ("each enemy close or far"), keeping `run.close` for old packs.**
- **Guns.** `shoot` (`combat.json:203-247`): alarm `item.suppressed ? 0 : 1` (`:215`), check mod `val.shot_mod` (`rules.json:85`). `aim` cap 5 (`combat.json:297-310`), `cover` (`:311-326`).
- **Melee.** check mod `melee_bonus + val.melee_mod + val.melee_reach` (`combat.json:266`); `melee_reach` refunds 1 rushing with reach ≥ 6 (`rules.json:91`).
- **Press on** `kit.json:45-65` (info: ground warning only). **Side passage** `kit.json:76-120`: `reroute` then `next_room` in one press.
- **Bots** (`sim.json:140+`): 9 bots; `careful` has the plated rule `target.plating > 0 → melee, gun_butt` (`sim.json:149`) before the general combat rule. 74 rows (0-73); appended Sump/Foundry/Commissary rows need no `matched.py` pair (`tools/matched.py` PAIRS, `FIRST_NEW = 42`).
- **Gate.** `tools/matched.py`: Foundry-over-Annex KO gap ≥ +3.0 pp; now +3.56 (`docs/balance.md:54`).
- **Stock aisles have no fights today** (`docs/commissary.md`: guards walk the floor rooms only).

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | Shared effects, values | `decide_ahead`, `tell_ahead`; `enter_room`, `floor_tail`, `fight_now`; `tight_chance`, `shot_mod`, `melee_reach`, load term |
| `ExpeditionFramework/combat.json` | Fight kit | `shoot` alarm, `aim`, `cover`, `fall_back`, distance openers, `combat_end` tell + tally |
| `ExpeditionFramework/kit.json` | Press on, side passage | Info line; decide after reroute |
| `ExpeditionFramework/areas.json` | Areas, rooms | `vars.tight`, entrance decide, Commissary `stock_rooms`, HUD part |
| `Localization/{en,ja,zh}.csv` | Text | 7 keys |
| `sim.json` | Sim | Bot rule, `wary` bot, rows, tally |
| `docs/*.md`, `README.md` | Docs | Rules, balance, testing |

### Dependencies

- **Requires (all merged first):** EF `2611291403-room-traits-ahead-plan.md` (`traits`, `next.*`, `room.*`, ef-sim row `traits`); the other agent's EF per-enemy distance, EF load-aware evasion (`player.*` load reads, ef-sim item sizes) and NE side of both; NE `2611291336-weights-x10-plan.md`; Commissary guard tweaks.
- **Blocks:** nothing planned.

### Constraints

- Pack data only; no C#.
- Annex and Foundry chances equal (review 2).
- Every new key in en, ja, zh (lint parity).
- Rationale comments in JSON name the rejected alternative (pack convention, e.g. `areas.json:5-8`).

### Assumptions (re-check in Step 0; each names what to grep)

- A1 per-enemy distance: some per-enemy close/far state, a way to set every enemy close at fight start, and a list of options/intents/effects that open distance. Grep: `git -C <repo-root> log --oneline -15`, then `rg -n "close|far" ExpeditionFramework/combat.json ExpeditionFramework/rules.json` and EF `docs/combat.md`. Step 3 is written in terms of "make all close" / "openers"; bind them to the real names.
- A2 load-aware evasion: one value (e.g. `val.load_*` or a `player.*` read) that is the evasion cost of the carried load. Grep `player\.` load reads in EF `docs/expressions.md`/`docs/items.md` and NE `rules.json`. If the cost is not one separable term, drop 3h and record it.
- A3 ef-sim gun kits carry `cells` props (SMG ≥ 6, handmade pistol < 6, shotgun ≥ 6). Grep `sim.json` kits for `"cells"`. If a kit lacks it, the long-gun test reads 0 and never fires: add the props (game values) in Step 6.
- A4 weights ×10 landed (`sump_plain` weight 60): no effect on this plan except line numbers.
- A5 Commissary guard tweaks may put guards in stock rooms; if not, Step 4's search rule is the only effect of a tight aisle.
- A6 Gate baseline after the other agent lands: re-measure base (`matched.py` on base output) before Step 7; the budget is base − 3.0.
- A7 Row count still 74 and bot names as listed; renumber the new rows if not.

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** every fight (dice stream shifts: `decide_ahead` draws dice each room), so every digest changes; side passages; Commissary.
- **Downstream:** `docs/balance.md` tables re-baselined; other packs reading NE traits (documented in `extending.md`).

---

## Implementation

### Overview

Step 0 binds assumptions. Steps 1-2 decide and tell; 3-4 make tight matter; 5 text; 6 sim; 7 balance; 8 docs. Commit per step.

### Step 0: Bind the in-flight work

**Objective:** Replace A1-A7 with facts before editing.
**Confidence:** High
**Depends on:** None

Read `git -C <repo-root> log --oneline -20` in NE and EF; for A1-A7 record the real names, lines and row count in the execution log. Re-read `combat.json`, `rules.json` 50-95 and 200-290, `kit.json` 40-120, `sim.json` bots. Run base: `dotnet run -c Release --project tools/EfSim -- run ../NightExpeditions --runs 4000 --digest --tally` (from EF, base binaries) → `base.txt` (UTF-8), then `python ../NightExpeditions/tools/matched.py ../NightExpeditions/sim.json base.txt` → record the base gap.

**Verification:** Execution log lists A1-A7 resolved; base gap recorded.
**If this fails:** A dependency missing → stop, mark plan Blocked.

---

### Step 1: Decide `tight` one room ahead

**Objective:** Every eligible room gets `tight` / `heard_tight` before the player can press on into it.
**Confidence:** High
**Depends on:** Step 0

**Files:** `rules.json`, `areas.json`, `kit.json`

**Changes:**

```jsonc
// rules.json values:
// The tight chance of the room ahead, in percent. The boss room is never tight: its fights are tuned as they are, and
// a lost boss fight's retreat would put a tight boss room ahead again. The Commissary's stock aisles (its first
// run.stock_rooms rooms) can be; its shop floor cannot.
"tight_chance": "run.commissary ? (run.depth + 1 <= run.stock_rooms ? run.tight : 0) : (run.depth + 1 >= run.rooms ? 0 : run.tight)",

// rules.json effects:
// Decides the next room's tight and what the player hears of it. heard_tight is right about three times in four on a
// tight room and wrong one time in ten on an open one: honest enough to act on, not a promise. A chance of 0 draws no
// dice, so the boss room and the shop floor roll nothing.
"decide_ahead": [ { "if": { "when": "val.tight_chance > 0", "then": [
  { "traits": { "set": {
    "tight": "dice(1, 100) <= val.tight_chance",
    "heard_tight": "next.tight ? dice(1, 100) <= 75 : dice(1, 100) <= 10"
  } } }
] } } ],
```

- `enter_room`: append `{ "set": { "var": "run.ahead_told", "value": 0 } }`, `{ "if": { "when": "room.tight", "then": [ { "say": { "text": "ne_room_tight", "tone": "bad" } } ] } }`, `{ "decide_ahead": {} }` (after the travel line, so the arrival line follows the room header).
- `areas.json` `entrance`: `{ "enter": [ { "decide_ahead": {} }, { "tell_ahead": {} } ] }` (decides room 1; `tell_ahead` from Step 2).
- `areas.json` vars: `ne_sump` `"tight": 25`; `ne_annex` `"tight": 15`; `ne_foundry` `"tight": 15`; `ne_commissary` `"tight": 35, "stock_rooms": 2` and layout count `"run.stock_rooms"` for `commissary_stock` (a constant count draws no dice). Template default: none (unset reads 0 → never tight in a third-party area extending `night_area` without `tight`).
- `kit.json` `side_passage`: between `reroute` and `next_room`, `{ "decide_ahead": {} }` — the reroute dropped the old room's traits; the first unmapped room is decided as you take it, with no hint (nobody has mapped it).

**Rationale:** `enter_room` is the one call every floor, set piece and Commissary room shares; deciding there (not at room end) means a fight, event or hazard in this room never changes what lies ahead. `when val.tight_chance > 0` keeps dice off rooms that can't be tight.

**Verification:** V1, V2; V5 (grep).
**If this fails:** Revert the step's three files.

---

### Step 2: Tell the player

**Objective:** Button line, log line, arrival line, HUD.
**Confidence:** High
**Depends on:** Step 1

**Files:** `kit.json`, `rules.json`, `combat.json`, `areas.json`

**Changes:**
- `kit.json` `press_on.info`: append `{ "when": "next.heard_tight", "text": "ne_action_press_tight_info", "tone": "bad" }`.
- `rules.json` effects:
  ```jsonc
  // The log line about the room ahead, once a room, when its business is done: in the room scene (floor_tail, the
  // Commissary rooms, the entrance) or after a won fight (combat_end). Not at enter_room: before the room's own
  // contents it would read as a line about this room.
  "tell_ahead": [ { "if": { "when": [ "next.heard_tight", "!run.ahead_told", { "scene": "room" } ], "then": [
    { "set": { "var": "run.ahead_told", "value": 1 } },
    { "add": { "var": "run.heard_ahead", "value": 1 } },
    { "say": { "text": "{area}_ahead_tight", "tone": "hint" } }
  ] } } ],
  ```
- Callers: end of `floor_tail`; end of `commissary_stock` and `commissary_floor` `enter`; `combat.json` `combat_end` won branch, after `ne_fight_won` and only when `!run.boss_fight` (`combat_end` sets scene `room` before its hooks, per EF run-flow "Ending a fight").
- `areas.json` HUD third row: `{ "when": "room.tight", "text": "ne_status_tight", "tone": "bad" }` after the range parts (shown in and out of fights: the player learns the room is cramped before a standoff turns).

**Verification:** V1, V2, V3 (`heard_ahead` tally non-zero), V5.
**If this fails:** Revert; Step 1 alone is silent but harmless.

---

### Step 3: What tight does in a fight

**Objective:** Review points 1, 3: close-only fights and the weapon penalties.
**Confidence:** Medium (binds to the other agent's distance names, A1/A2)
**Depends on:** Steps 0-1
**Verify-Projex:** Encouraged

**Files:** `rules.json`, `combat.json`

**Changes (names in `[]` bind in Step 0):**
- 3a Start close: in `fight_now` (and any other fight start found in Step 0 that is not the boss room or the already-close warren), when `room.tight`, set every enemy close via `[make all close]` regardless of `arg.close`.
- 3b Stay close: every enemy that joins mid-fight (`call_help`, `stranger_returns`, spawns) starts close when `room.tight` (`appeared` hook or the distance setter's own default; bind in Step 0).
- 3c No opening distance: `fall_back` `when` gains `&& !room.tight`; each other `[opener]` (player option, enemy intent, effect) gets the same gate; an enemy behavior that would pick an opener while tight falls back to its close-range weights.
- 3d Rush penalty and reach refund: no edit — nobody is far, so `melee_mod`'s rush term and `melee_reach`'s refund never fire (review 1).
- 3e Long blades: `melee_reach` → `"(run.rushing && item.reach >= 6 ? 1 : 0) - (room.tight && item.reach >= 6 ? 1 : 0)"` (or the per-enemy equivalent of the first term).
- 3f `cover` `when: "!room.tight"`; `aim` `when` `run.aim < (room.tight ? 3 : 5)`, success `min(room.tight ? 3 : 5, run.aim + (run.natural >= 15 ? 5 : 3))`.
- 3g Guns: `shot_mod` append `- (room.tight && item.cells >= 6 ? 2 : 0)` (pistols and other small guns unaffected); `shoot` alarm `"item.suppressed ? 0 : room.tight ? 2 : 1"`.
- 3h Load: the evasion cost of the carried load counts twice in a tight room (`[load term] * (room.tight ? 2 : 1)`); drop if A2 finds no separable term.
- 3i Tally (read only by ef-sim's tally, commented as `run.plated_shots` is): `combat.json` `combat_start` hook (kit `fighting`) `{ "if": { "when": "room.tight", "then": [ { "add": { "var": "run.tight_fights", "value": 1 } } ] } }`; `melee` `do` `{ "if": { "when": "room.tight", "then": [ { "add": { "var": "run.tight_swings", "value": 1 } } ] } }`.
- Comment above `shot_mod`/`melee_reach`: why cells ≥ 6 (no room to shoulder) and reach ≥ 6 (no room to swing), and why the rush term is left alone.

**Rationale:** Each rule hangs on `room.tight` read at the moment it matters, so no run var mirrors the trait. Pistols and knives are the tools this room rewards (proposal M6 "why it beats a gun").

**Verification:** V1, V2, V3 (`tight_fights` non-zero), V4 (pinned rows: no `fall_back`/`cover` pressed — see V4), V5.
**If this fails:** Revert the step; Steps 1-2 then hint at a room that plays as any other (not shippable alone — revert 1-2 too).

---

### Step 4: Commissary stock aisles

**Objective:** Review 6.
**Confidence:** Medium (A5)
**Depends on:** Steps 1, 3
**Do-Projex:** Encouraged

**Files:** `kit.json` (`search`), `docs/commissary.md`

**Changes:** Fights in a tight aisle (if guard tweaks bring any) follow Step 3 unchanged. Beside that, in a tight aisle a failed search knocks stock over: the existing failed-search alarm +1 becomes +2 when `room.tight && run.commissary` (find the failed-search alarm effect in `search`'s failure, add the term). Comment: why the aisles and not the shop floor (the floor is where the guards walk; a tight floor would stack with the guard round).

**Verification:** V1, V2 (Commissary rows), V5.
**If this fails:** Set `ne_commissary` `tight` to 0 and drop the search term.

---

### Step 5: Text in three locales

**Objective:** 7 keys × en/ja/zh.
**Confidence:** High
**Depends on:** Steps 1-4
**Do-Projex:** Encouraged

**Files:** `Localization/en.csv`, `ja.csv`, `zh.csv` (same key order, beside `ne_action_press_leave_info` and the area room lines)

| Key | en (draft; house style: terse, hardboiled) |
|---|---|
| `ne_action_press_tight_info` | Sounds cramped ahead: no room for a long gun |
| `ne_status_tight` | TIGHT QUARTERS |
| `ne_room_tight` | The walls close in. Whatever happens here happens at arm's length. |
| `ne_sump_ahead_tight` | Ahead the pipe narrows to a crawl. Your own breathing comes back at you. |
| `ne_annex_ahead_tight` | Past the next door the corridor turns into service ducts. Every sound comes back twice. |
| `ne_foundry_ahead_tight` | Between the next moulds there is barely room to turn around. |
| `ne_commissary_ahead_tight` | The next aisle is stacked to the ceiling, the gaps barely a shoulder wide. |

ja and zh: translate in the existing register of each file (see `ne_sump_ledge_echo`, `ne_status_close` rows). `ne_status_tight` follows `ne_status_cover`'s style (ja `狭所`, zh `狭窄空间`, or match the file's HUD wording).

**Verification:** V1 (lint parity: missing/extra keys, `{n}` placeholders).
**If this fails:** Fix the CSV rows lint names.

---

### Step 6: Sim

**Objective:** Bots act on tight and its hint; rows pin it; tally measures it.
**Confidence:** High
**Depends on:** Steps 1-5

**Files:** `sim.json`

**Changes:**
- Rule "tight → melee" in every bot with a combat rule except `shooter` (kept as the pure gun policy, as for plated enemies), right after the plated rule where there is one, else before the general combat rule: `{ "when": "val.scene.combat && room.tight && carried(#melee+in_hand) > 0", "pick": ["melee"] }`. (Gun-only kits keep shooting: a pistol is the right gun here, and fists are worse than either.)
- New bot `wary` = `careful` plus, before its `head_home` rule, `{ "when": "next.heard_tight && carried(#melee) == 0 && best_item(#firearm, item.cells, 0) >= 6 && player.hp * 10 < player.max_hp * 9", "pick": ["head_home"] }` — a scratched player with only a long gun turns back on a cramped room.
- If `trader` exists in `sim.json` (Deal merged; it lives on `projex/2611300304-trade-deal` until then): apply the same "tight → melee" rule to it, right after its plated rule. It is a combat bot (has the plated rule), so C5 covers it.
- Gun kits: add `cells` props if A3 found them missing (game values per kit's gun).
- `tally`: append `"tight_fights"`, `"tight_swings"`, `"heard_ahead"`.
- Rows appended at index 74 on (seeds 2044-2052; renumber per A7). Sump, Foundry and Commissary only, so `matched.py` needs no pair:

| Row | Area | Kit | Bot | Extra |
|---|---|---|---|---|
| 74 | ne_sump | smg | careful | `"traits": { "tight": 1 }` |
| 75 | ne_sump | handmade | careful | `"traits": { "tight": 1 }` |
| 76 | ne_sump | knife | careful | `"traits": { "tight": 1 }` |
| 77 | ne_foundry | smg-5med | careful | `"traits": { "tight": 1 }` |
| 78 | ne_foundry | knife | careful | `"traits": { "tight": 1 }` |
| 79 | ne_sump | smg | careful | `"traits": { "tight": 1 }`, `memory.start.ne_sim_foe: 1` (plated stacking) |
| 80 | ne_foundry | smg-5med | careful | same as 79 |
| 81 | ne_foundry | smg-5med | wary | none (hint read and acted on) |
| 82 | ne_commissary | smg | lifter | `"traits": { "tight": 1 }`; `memory.start.ne_commissary_test: 1` if the Commissary rows need it (copy rows 71-72's setup) |

All rows `"runs": 2000`. No `expect` changes; `expect.offered` keeps `fall_back`, `cover` (offered in open rooms).

**Verification:** V1, V2, V3, V4.
**If this fails:** Revert `sim.json`.

---

### Step 7: Balance and the gate

**Objective:** Review 2 and 4 measured and recorded.
**Confidence:** Medium
**Depends on:** Step 6

**Files:** `docs/balance.md`, `docs/testing.md`

**Actions:**
1. Full run (V2) → `run.txt`; `matched.py` (V6). Gate ≥ +3.0 pp.
2. If the gate fails: lower Annex and Foundry `tight` together (15 → 10), re-run. Fails again → stop, set plan Escalated with the numbers (do not unbalance the two areas).
3. `balance.md` new section "Tight rooms": chances, hint accuracy (75/10 → P(tight | heard) ≈ 71% Sump, 57% Annex/Foundry at 25/15), per-area clear/KO before/after for the baseline rows (table from base.txt vs run.txt), the pinned rows 74-82 (clear/KO, `tight_fights`, `heard_ahead`, `plated_shots`), the plated stacking comparison (79 vs 65/74, 80 vs 68/77), the new gap; note every digest changed (the decision draws dice each room).
4. `testing.md` rows table: rows 74-82 with seeds and purpose; EF requirement sentence (an EF with `traits`).

**Verification:** V6; judgment J1.
**If this fails:** See action 2.

---

### Step 8: Docs

**Objective:** Players' and modders' docs.
**Confidence:** High
**Depends on:** Steps 1-7
**Do-Projex:** Encouraged

**Files:** `docs/melee.md` (section "Tight rooms": rules list from Step 3, why), `docs/rules.md` (the room ahead: decided on arrival, the hint, its accuracy, boss room never, side passage), `docs/commissary.md` (stock aisles), `docs/extending.md` (trait names `tight`, `heard_tight` are shared: another pack can read `next.tight`/`room.tight`; an area extending `night_area` sets `vars.tight` to opt in), `README.md` (one bullet under "What makes a night": "Some rooms are tight, and you'll usually hear it before you go in.").

**Verification:** V5 (grep), J2.
**If this fails:** Docs only.

---

## Verification Plan

Commands from `<EF>` = the ExpeditionFramework checkout (built with the EF traits plan merged), NE at `../NightExpeditions` = `<work-root>`'s pack (point ef-sim at the NE worktree path). Write outputs as UTF-8 (PowerShell 5.1: `| Out-File -Encoding utf8`).

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1-C7 load | `dotnet run -c Release --project tools/EfSim -- lint <ne> --strict` | exit 0 | Missing keys/locales, trait read never set, bad JSON, unknown keys |
| V2 | C1-C6 play | `dotnet run -c Release --project tools/EfSim -- run <ne> --runs 4000 --digest --tally \| Out-File -Encoding utf8 run.txt` | exit 0; `rg "^(ERROR\|FAIL)" run.txt` no output | Runtime problems, unoffered `expect.offered` ids, broken pins |
| V3 | C2, C4, C5 | `rg "WARN tally: run\.(tight_fights\|tight_swings\|heard_ahead)\|bots\.wary\[" run.txt` | no output | Tight fights, tight swings (the bot rule) or hint lines never happen; a `wary` rule never picks |
| V4 | C4 | `rg -U "\"id\": \"(fall_back\|cover)\"[^}]{0,300}room\.tight" ExpeditionFramework/combat.json` (plus each opener bound in Step 0) | 2 matches (+1 per opener) | An opener or cover left offered in tight fights (an offer test can't isolate tight fights: pinned rows keep an open boss room, by design) |
| V5 | C1-C4, C7 | `rg -c "room\.tight\|next\.(tight\|heard_tight)" ExpeditionFramework/*.json` | ≥ 10 total across `rules`, `combat`, `kit`, `areas` | A rule left out |
| V6 | C6 | `python tools/matched.py sim.json run.txt` (NE root; or `../NightExpeditions/...` from EF) | exit 0 | KO gap below +3.0 pp |
| V7 | Locales | `rg -c "^ne_(action_press_tight_info\|status_tight\|room_tight\|(sump\|annex\|foundry\|commissary)_ahead_tight)," Localization/en.csv Localization/ja.csv Localization/zh.csv` | `7` per file | A locale left out |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1: plated stacking acceptable — rows 79/80 KO not wildly above 74/77 + 65/68's added harm; report numbers to the user, do not tune silently | C6, review 4 | No agreed threshold (Open Question Q3) |
| J2: lines read in house style in all three locales; the hint is clearly a hint, not a promise | C2, C7 | Prose |
| J3: one play in the game: press-on info line, log line, HUD part, a tight fight without fall back/cover | C2, C4 | Game UI not in ef-sim |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1, V2, V5 | pass |
| C2 | V3, V5, J2, J3 | pass |
| C3 | V5, Step 7 table (heard rate ≈ 75/10) | pass |
| C4 | V3, V4, V5, J3 | pass |
| C5 | V3 | pass |
| C6 | V2, V6, J1 | pass, gap ≥ +3.0 |
| C7 | V1, V7, J2 | pass |

---

## Rollback Plan

1. `projex-abandon` the ephemeral branch; `master` untouched.
2. If merged: revert the squash commit; EF traits stay (harmless unused).

---

## Revision Log

- **2026-12-02:** Step 6 + Estimated Changes: conditional step adds the "tight → melee" rule to the sim `trader` bot if present (Deal merges before this plan runs) — trigger: user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md), order of work item 4 "each plan also updates the sim `trader` bot".

## Notes

### Risks

- Gate fails (+3.56 leaves 0.56 pp): equal chances should move both areas alike, but the Foundry's deadlier fights may lose more to the long-gun penalty → Step 7 action 2.
- Plated + tight stacking punishes gun kits in early fights (plated 1 in 5 there) → rows 79/80, J1, Q3.
- Per-enemy distance names differ from assumptions → Step 0 binds; Step 3 confidence Medium.
- Hint noise annoys (a false alarm one room in ten) → accuracy is two numbers in `decide_ahead`; Q2.
- Dice stream shift changes every digest; reference tables for `matched.py` must be re-captured, not compared.

### Open Questions (defaults chosen; confirm with the user)

- Q1: Chances Sump 25 / Annex 15 / Foundry 15 / Commissary stock 35 — OK?
- Q2: Hint accuracy 75% on tight, 10% false alarm — OK, or more honest?
- Q3: Plated + tight stacking: what KO rise on rows 79/80 is acceptable before softening (e.g. exempt plated fights from the long-gun penalty)?
- Q4: Commissary tight aisle effect is only "failed search +1 more alarm" unless the guard tweaks bring fights there — wanted, or skip the Commissary?
- Q5: Intel raise of tonight's chance (review 5): follow-up plan, or fold in now?

### Split Decision

`No split — heuristic tripped (8 steps) but steps tightly coupled (rationale: the hint, the rules and the balance run only make sense together; the gate is measured on all of them at once). Cross-repo split already done (EF upstream plan).`
