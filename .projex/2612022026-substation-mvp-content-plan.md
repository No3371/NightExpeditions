# Substation MVP content: the area, the rig, the warned inspection (NE)

> **Status:** Ready
> **Author:** Claude Opus 5.5 (plan-projex subagent, substation sub-chain)
> **Parent:** 2612021925-substation-charger-stash-imagine.md
> **Source:** Orchestrator brief (computed workflow task; no human request relayed). Plans phasing step 1 (MVP) of the imagine on its Open Question defaults; phase 2/3 are follow-ups.
> **Related Projex:** 2612022001-item-stores-plan.md (ExpeditionFramework, upstream: stores, store_* effects, stored(), ef-sim stores; revised 2026-12-02) | 2612022027-item-stores-plan-redteam.md (ExpeditionFramework, red team of the upstream plans; its NE-facing findings folded in here 2026-12-02) | 2612022001-charge-modifier-plan.md (ExpeditionFramework, E6; phase 2 only, not relied on; revised 2026-12-02: game cell ids) | 2612021902-substation-charger-stash-ground-truth-explore.md (ExpeditionFramework, game facts) | 2611291403-tight-rooms-plan.md, 2611291818-steady-nerve-plan.md, 2611291759-margin-tiers-plan.md, 2611291839-cover-and-guard-plan.md, 2611291839-dual-attack-plan.md, 2612021843-deal-counter-and-black-lamp-plan.md, 2612021922-night-desk-first-news-plan.md (NE queue; all land first, see Dependencies) | 2611302101-decisions-to-review-memo.md (Modding/.projex; queue order § 6g and "Order of work (approved)")
> **Worktree:** Yes

---

## Summary

Adds **the Substation** (`ne_substation`): a fifth Night Expeditions destination, unlocked by one Sump clear, four fixed rooms (yard, hall, gallery, vault). In the vault the player can splice a bought **recharger** into the company's feed (2 wire, 1 common electronic, a cutter held) and get a **rig**: an EF store of 4 cells, upgradable to 8 then 12, that charges real battery cells at 6 a day; any cells still in the recharger go into the rack when the work starts. Building and each upgrade take several **rounds of work** in the vault: each round a d20, a fail an electric shock; between rounds the company's sweep may come (hide, or bolt to lead it off and come back); finished rounds are kept across nights. The company inspects a live tap every 14 to 20 days; a map card warns 3 days ahead; pulling the tap before the day saves everything, missing it loses everything: the cells, the rig and its upgrades. A knockout here pulls the inspection to 2 days out. Once the rig exists, a cable tunnel from the yard skips to the vault.

**Scope:** NE repo only: new `ExpeditionFramework/substation.json`; one appended area in `ExpeditionFramework/areas.json`; one branch in `rules.json` `find_loot`; `main.json` include and debug; `Localization/{en,ja,zh}.csv`; `sim.json`; `tools/matched.py` (information block only); docs (`docs/substation.md` new, `docs/README.md`, `README.md`, `docs/testing.md`, `docs/balance.md`, `docs/extending.md`).
**Estimated Changes:** 1 new data file (~450 lines JSON), 1 new doc, ~12 edited files.

---

## Objective

### Problem

The imagine (2612021925-substation-charger-stash-imagine.md) designs a place to keep and charge cells between nights. EF will offer the store machinery (2612022001-item-stores-plan.md), but NE has no area, no rig, no risk loop and no sim coverage for it.

### Success Criteria

- [ ] C1 `ne_substation` loads clean (`lint --strict` at the baseline warning count), is unlocked by one Sump clear, plays yard → hall → gallery → vault and clears on pressing on from the vault.
- [ ] C2 The vault offers `splice`, one press per round of work (first round only with recharger, `val.rig_wire` wire, `val.rig_boards` common electronic, a `#cutter` carried; later rounds on the frame with a `#cutter`). The first round racks any cells inside the recharger (`store_put` with `nested: true`), consumes the recharger and parts and leaves a frame (`memory.ne_rig` 3). Each round is a d20 vs `val.splice_dc`: success `memory.ne_rig_work` +1; failure an electric shock (1d`val.shock_die`, alarm +1); natural 1 an arc flash (1d`val.arc_die` + `val.arc_add`, alarm +2, one round undone). At `val.rig_rounds` the rig goes live at 4 cells. After an unfinished round the sweep may come (`val.work_sweep`% + `val.work_sweep_alarm` per alarm point, at most `val.work_sweeps` a night): hide, bolt (lead it off, come back by pressing on) or smoke. Finished rounds stay in memory across a bolt, a lost fight, a knockout and later nights.
- [ ] C3 A rig (4 cells; 8 and 12 after upgrades, C11) accepts only `#power_cell` items (and, by EF default, no cell found this run), charges at the store's `charge_per_day` (6, a whole number) a day up to max, and can be loaded (loose cells only), collected, opened, pulled dark, spliced back after the inspection day, and dismantled (recharger back once the rack is empty).
- [ ] C4 Inspection: live → day set to today + `val.inspect_min` + d`val.inspect_die`; a map card and a vault line warn `val.inspect_warn` days ahead; a live rig on or after the day is emptied at the next Substation run start with a night-log line and a seizure count; a knockout here pulls the day to at most today + `val.ko_inspect` and never touches the rack. A seizure takes everything: the cells, the rig (no recharger back), its upgrades and any work under way (user, Q-P2).
- [ ] C5 Once the rig exists (live, dark or a frame), the yard offers the tunnel straight to the vault.
- [ ] C6 Map cards: rig status (count, charge, dark), warning (days left), seized; never more than `intel_max` 2; once an inspection is due, no card shows the rack as still charging (the status card's `when` excludes it).
- [ ] C7 All 144 existing rows (indices as they stand after the NE queue lands) keep identical table and digest lines; matched gate Foundry over Annex ≥ +3.0 pp and unchanged.
- [ ] C8 New sim rows: twins of Sump rows, short route, charge, neglect (seizure), KO pull-in, season, build with bolts, upgrades; KO bounds met (careful full route ≤ 8%, greedy ≤ 15%, short route ≤ 3%, build night ≤ 10%); `matched.py` prints a Substation twin block that never changes its exit code.
- [ ] C9 Text: every `ne_substation_*` key in en, with English placeholders in ja and zh under the news-plan header (en = ja = zh counts); CRLF kept.
- [ ] C10 Docs describe the area, the rig, the work rounds, the upgrades, the inspection, the rows and the tuning knobs, and that removing the mod loses racked items (EF's DevTools "return store rig to the shop" gives them back, S12; user-accepted, Q13).
- [ ] C11 Upgrades (only with EF S14 merged, Step 0 1c): `rig_upgrade` in the vault, the splice's round shape (to 8: `val.up2_rounds` rounds vs `val.up2_dc` and `val.up2_*` parts; to 12: `val.up3_*`); on the last round the store grows to [4,2], then [4,3] and `memory.ne_rig_tier` rises; a seizure or dismantle sets it back to [4,1]. Without S14, Step 3b is skipped and the rack stays at 4 (logged as a follow-up).

### Out of Scope

Phase 2/3 of the imagine, each a follow-up: power-news days (blackout, shortage, maintenance pulling the inspection 3 days in); paper stories; Dr. Jackson rumours; the `eng_keycard` gate; salvage cells (E6 `with.charge`, 2612022001-charge-modifier-plan.md; under EF's found default they can't be racked the night they are found: Q-E1); Deal content with copper crews (the generic Deal works unchanged); a HUD row for the rig; Precinct patrol and lockdown reasons for the Substation; a company intel card; heavier splice, a rack past 12, evidence locker, rival. A new enemy for the vault sweep (the MVP sends the maintenance drone; a company watchman is phase 2, Q-P9). ja/zh translations (placeholders only). Any EF change. The self-test (`src/SelfTest.cs`) Caps/Means for the new area.

---

## Context

### Current State

- Four areas on `night_area` (`areas.json`): `ne_sump` (`area_no` 1), `ne_annex` (2, `unlocked_by: ne_sump`), `ne_foundry` (3), `ne_commissary` (4: own rooms, own layout, `intel_max 0`, empty pools, shared edits branch on `run.commissary`; rows 0-70 stayed identical when it landed). The Commissary is this plan's model.
- `extends` replaces top-level keys whole (no deep merge). Sections merge across included files (NE already defines `effects` in rules.json and kit.json, `loot` in events.json and loot.json).
- `rules.json` `find_loot` (~line 264) already branches `{ "when": "run.commissary", "do": [ { "give_loot": "ne_commissary_shelf" } ] }` before the tier roll.
- `item_tags` has `cutter: [wire_cutter, screwdriver]`; no cell or analyser tag exists.
- `kit.json` night run_start says `{area}_intro`, casts the boss from `pools.bosses`, schedules intel, `ready_up`; run_end branches on `run.outcome_knocked_out` (knockout_cost), then the ledger, `rep_book` per turf var, `memory.rep_last_area = run.area_no`.
- EF intel: an area's own `intel` list replaces the template's; every slot's `pool` must name one of the area's pools (PackLoader.cs:2093). `intel(id)` of an absent slot reads 0 and `schedule {intel}` of an absent slot is a no-op (Expr.cs:526, Builtins CompileSchedule), so shared code that reads template slots is safe in an area with its own list.
- `src/NightPack.cs` (self-test) and `tools/rumour_keys.py` read **areas.json only**: the area entry goes there so both see it; the area has no told slots, so rumour_keys needs no new keys; SelfTest Caps/Means list only Sump/Annex/Foundry (cap test skips other areas).
- ef-sim: each row rolls intel only for its own area from its own random; a new area moves no existing row. 144 rows today (0-143); the NE queue appends more before this plan runs.
- `tools/matched.py`: PAIRS, EXCLUDED Annex rows, EYE_TWINS info block, `FIRST_NEW = 42`, `GATE_PP 3.0`; table lines must start `ne_`; every Annex row covered exactly once. A non-Annex row needs nothing.
- Bots read `run.*` and `val.offered.ID`, not memory. `careful`'s event pick list already holds `cut` and `wire`, ends with `first_except: ["counter"]`.
- In-room rounds with interrupts are existing EF (checked 2026-12-02 for the user's multi-round build; no new surface): a room action without `once` is offered again after each press (EF `docs/run-flow.md` § The player's turn); an effect starts an event mid-room (`event`); `retreat` steps the depth back so pressing on enters the same room again (EF `docs/effects.md`); run vars count a night's rounds and pack memory keeps progress across nights. NE's patrol choices are shared pieces to reuse: `patrol_wait` (d20 hide vs 8 + `val.load`; fail → `muster` + `fight_now`) and `patrol_smoke` (`events.json`). Room traits (EF d0f53c0, `next.NAME`/`room.NAME`) and the peddler's `stay` were checked and are not needed. The shared `hurt` (rules.json) is NE's one damage path (painkiller, smelling-salts save); player hp is `max(10, 30 - game.wounds * 2)` (areas.json).

### EF surface relied on (checklist for the red-team and for Step 0)

From 2612022001-item-stores-plan.md as revised 2026-12-02 after its red team (2612022027-item-stores-plan-redteam.md; the EF plan's Revision Log and § Notes → For the NE consumer). D-numbers are the EF plan's Decisions. Step 0 re-checks each line against the merged EF; any mismatch stops execution (revise this plan).

| # | Surface | Used by |
|---|---|---|
| S1 | Pack section `stores: { NAME: { title, size: [w,h] (each 1..8), accepts: item filter (required), found: true/false (optional, default false), charge_per_day: whole number 0..1000 (optional, default 0) } }`, not patchable; `charge_per_day` is a literal checked at load (an expression or `val.` is a load problem, D4); one rate for every unsettled day | `rig` declaration (`charge_per_day: 6`, no `found` key) |
| S2 | `store_open { store, on_close }`: modal Storing state, done button; ef-sim runs `on_close` at once with `run.store_in`/`store_out` 0 | `rig_open` |
| S3 | `store_put { store, items, count, order: carried \| emptiest \| fullest, nested }` (runs only); loose items only (bag, hands, ground) unless `nested: true`, which also takes items inside other carried items: a container's contents, a device's battery slot (D19); refuses items found this run unless the store says `found: true` (D20) and items that wouldn't decode (D21) | `rig_load` (loose), `splice` (`nested: true`) |
| S4 | `store_take { store, items, count, order: stored \| emptiest \| fullest }`, filter on stored views (which carry the pack's current `item_tags`/`item_stats`, D18); `count` a value, absent = all that fit; a taken item goes to the bag, else the ground; an entry with nowhere to go, or that can't be rebuilt, stays stored (D9) | `rig_collect`, `dismantle` |
| S5 | `store_power { store, on }` and `store_empty { store }` act wherever the scope has memory. A store has no clock: a seizure is content's to apply, before any store access (EF Notes, red-team F5); the area's `on.run_start` fires before the first room on every route (EF `docs/run-flow.md` § Hooks) | splice, pull tap, splice back, seizure |
| S6 | `run.store_in`, `run.store_out` (count moves, not net change: a cell dragged in and back out counts 1 and 1), `run.store_lost` | close line, verb lines, seizure log; nothing pays per move |
| S7 | `stored(NAME[, count \| space \| charge \| max_charge \| full \| powered])` on the map and in runs; until a run applies a due seizure it still reads the full rack, so map reads are gated on NE's inspection memory | cards, vault lines, bots via run vars |
| S8 | Engine refusals (D7: not owned, MACHINE, CONTAINER/BACKPACK, character items, >32 nodes, saved features; D19 nested unless asked; D20 found this run unless `found: true`; D21 wouldn't decode), each a log line, the item stays carried; charging rule (D6: disposable, converter, hypertech never charge; breeder at store rate) | `accepts` list stays plain |
| S9 | Capacity counted in grid cells; moves not copies; unreadable lines kept and cleared by `store_empty`; a record past `MaxRecordChars` refuses further puts (D22, far above 12 cells) | capacity 4 = [4,1]; 8 and 12 through S14 |
| S10 | E8 (D16): consuming a **machine-type** container (the recharger) first drops its children on the ground, else the bag, in both `Consume` branches; other containers are consumed with their contents as before; game only (ef-sim has no nesting) | safety net behind the splice's nested put |
| S11 | ef-sim: kit props `charge`/`max_charge`/`charges`/`size` (kit props over `item_stats`); row key `stores: { NAME: [ {id,count,charge,max_charge,size,tags,props} ] }`, seeded before the row's first night and dated that day; `expect` keys `stored.NAME` / `stored.NAME.FIELD`, read after the row's last night; a seed reaches later nights only with `memory.carry: true`; projection needs `days: true`; no nesting (`nested` inert); the sim's found list is honoured; ids are not checked (a wrong id passes the sim) | sim rows |
| S12 | Store memory `store.NAME` kept by EF; DevTools build: "return store NAME to the shop"; no undo copy of a record (EF Open Question 8) | docs, play test |
| S13 | Gate (red-team F17): NE executes only after the item-stores plan closes **and** the user's in-game J1, J2, J3, J5 (self-tests 38g window session, 38h machine spill) pass on a SelfTests build, recorded in that plan's walkthrough | Step 0 |
| S14 | **Folded into the item-stores plan as its D23 (2026-12-02)** (user answer 2026-12-02: rack 4 → 8 → 12; *was: no EF plan covers this*). A store's size per save: `store_resize { store, size?: [w, h] }` (own pack; each side a number or an expression read when it runs; omitted = the declared size; settles first; acts in runs and on the map) grows or resets the grid; a shrink below what the store holds changes nothing (one warning), so reset after `store_empty` or once `stored(rig) == 0`; `store_empty` keeps the size. The record keeps the size, so the window, the verbs' capacity, `stored(NAME, space)` and `stored(NAME, cells|width|height)` follow it; sim rows seed it (`"stores": { "rig": { "size": [4, 2], "items": [...] } }`) and expect `stored.rig.cells`. This plan's placeholder names are EF's. Ships with S1–S12, so S13's gate covers it; absent at Step 0 (cut before execution) → Step 3b skipped, not a stop | Step 3b; seizure and dismantle resets |

Not relied on: E6 `with.charge` (charge-modifier plan), `item.charge` on carried items (D14 says stored views only), a night hook (D-note: seizure is lazy, see Step 4), `found: true` (no MVP source gives a cell in the Substation), E8 as the primary path for the recharger's cells (the splice's nested put is; E8 only catches what didn't fit), cross-pack writes.

EF defaults awaiting a user ruling that this plan follows (not settled; Open Questions Q-E1 to Q-E4): `accepts` required and found-this-run cells refused (EF Open Question 7) | seizure applied by content at run start, no store-side `lost_when` (EF Open Question 5) | cross-pack `stored(PACK:NAME)` reads kept (EF Open Question 2) | no record undo (EF Open Question 8).

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/substation.json` (new) | Substation data | item_tags, values, stores, loot, rooms, events, effects |
| `ExpeditionFramework/areas.json` | Areas | append `ne_substation` after `ne_foundry` |
| `ExpeditionFramework/rules.json` | Shared effects | `find_loot`: one `run.substation` branch |
| `ExpeditionFramework/main.json` | Pack root | include `substation.json`; debug_kit items; debug_memory button |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | Text | new appended section (CRLF) |
| `sim.json` | Sim matrix | kits, bots, rows, tally, expect |
| `tools/matched.py` | Gate script | `SUB_TWINS` information block |
| `docs/substation.md` (new), `docs/README.md`, `README.md`, `docs/testing.md`, `docs/balance.md`, `docs/extending.md` | Docs | area page; index; rows; balance; `area_no` 5 |

### Dependencies

- **Requires (merged first):** EF 2612022001-item-stores-plan.md (S1-S12) closed, plus its gate S13: the user's in-game J1, J2, J3, J5 (38g, 38h) recorded as passed in its walkthrough (the deterministic suite can't see the window-session and spill defects the red team found). NE queue in memo § 6g / approved order, all of which edit areas.json, rules.json, sim.json, text, docs and matched.py rows: 2611291403-tight-rooms-plan.md, 2611291818-steady-nerve-plan.md, 2611291759-margin-tiers-plan.md, 2611291839-cover-and-guard-plan.md, 2611291839-dual-attack-plan.md (Escalated; re-plan first), 2612021843-deal-counter-and-black-lamp-plan.md (In Progress). 2612021922-night-desk-first-news-plan.md (Ready) touches the same files; run this plan after it too, unless the user orders otherwise (its ja/zh placeholder header is reused here).
- **Required for Step 3b only:** S14, per-save store size, now part of the item-stores plan (its D23; *was: no plan covered it*), so it arrives with S1–S12. Absent at execution (cut from that plan) → Step 3b skipped, the rack fixed at 4, the follow-up logged.
- **Not required:** 2612022001-charge-modifier-plan.md (phase 2).
- **Blocks:** imagine phase 2 (news days, salvage cells, Jackson, keycard gate).

### File-level overlaps with queued plans

| File | Queued plans touching it | This plan's hunk |
|---|---|---|
| areas.json | tight-rooms, steady-nerve, margin-tiers, cover-and-guard, news | one appended area entry; if tight-rooms landed, the entry sets no `tight` (reads 0, never tight) |
| rules.json | all of the queue | one `cond` branch in `find_loot` |
| kit.json | tight-rooms, steady-nerve, margin-tiers, deal-counter, news | none |
| sim.json | all | appended kits, bots, rows, tally names, expect ids |
| en/ja/zh | most | new section at end |
| matched.py | rows from the queue (renumbering) | new info block only |
| docs/balance.md, testing.md, extending.md, README.md | most | new section / rows / paragraph |

tight-rooms adds a `traits` decide in `enter_room` (dice each room, every digest changes when it lands); Substation rooms call `enter_room` like Commissary rooms do and inherit whatever it does then. Baselines are taken at Step 0 on the master this plan starts from, never from today's numbers.

### Constraints

- Shared edits branch on `run.substation` (1 only in this area, 0 elsewhere) and roll no dice when false: existing rows' streams stay identical.
- No reflection anywhere; this plan is data-only (no C#).
- Item ids are not checked by EF or ef-sim (silent when wrong; the sim mints any id): every id comes from the ground-truth explore (`recharger`, `wire`, `scrap_metal`, `common_electronic`, `rare_electronic`, `power_analyser`, `energy_credit`, `energy_credit_ext`, `energy_credit_breeder`) and is re-checked in J2.
- Tunable numbers live in `substation.json` `values` / area `vars`; no literal in effects. One exception: the charge rate lives only in `stores.rig.charge_per_day` (EF reads a whole number there, not `val.`), its one home; docs and text name it from there.
- csv: CRLF, UTF-8, English placeholders in ja/zh (news plan D12 precedent) so `lint --strict` stays at baseline.
- Read big files in slices; edit by exact-match replacement; check file size before and after each edit; keep line endings.
- No in-game testing during execution: J checks are the user's play test.

### Assumptions

- A1 EF lands S1-S13 as written in its revised plan (Step 0 checks; mismatch → revise).
- A2 Every plain cell (`energy_credit`, `_ext`, `_breeder`) is 1×1, so [4,1] holds 4, [4,2] 8 and [4,3] 12 (user answer: 4, upgradable to 8 and 12). If `_ext` is larger, it takes more space; no plan change.
- A3 The recharger can be carried in a hand (MACHINE + CONTAINER: no backpack takes it; item-stores plan NE note). If not, the build can't be carried in: Open Question Q-P1. User 2026-12-02: in hand; play-test it (J3).
- A4 `wire` stacks, so `consume { count: val.rig_wire }` takes two from one stack. If not, use `for_items` with `limit` (Step 3 fallback).
- A5 Intel pool pick ids are free names (not checked against cards beyond the area's pools).
- A6 Area `on.run_start` / `on.run_end` hooks run beside the night kit's (the Commissary relies on this today).
- A7 `energy_credit_counterfeit` (`UnusedDirectory`, max 30) is left out of `accepts` (Q5 default). *Superseded reason (2026-12-02): "the game never sells it".* The game's drop tables still give it (EF item-stores § Verified: `DropTableDirectory` 208, 266), so a player can own one; `rig_load` leaves it carried and the window refuses it. Q5 carries the choice.
- A8 EF's defaults awaiting the user (§ EF surface: `accepts` required, found refused, content-applied seizure, cross-pack reads kept, no undo) still stand at execution. A different ruling → Step 0 stops and this plan is revised.
- A9 `retreat` run from the sweep event's `bolt` choice ends the event and leaves the player one depth back, so pressing on enters the vault again with its `enter` effects (EF `docs/effects.md`, `docs/run-flow.md`). If the event stays open, bolt adds `{ "end_event": true }`; if `retreat` misbehaves on the tunnel's rerouted layout, bolt there ends the night (`leave`) with the finished rounds kept.
- A10 A room action without `once` is offered again after each press in the same room (EF run-flow § The player's turn): a round of work is one press.

### Impact Analysis

- **Direct:** new area and its data.
- **Adjacent:** `find_loot` (one dead branch elsewhere); `memory.rep_last_area` becomes 5 after a Substation night, which breaks a same-area repeat streak for rep halving (intended: a different place); Deal `regulars_here`/`order_here` read 0 at `area_no` 5 (no regulars here in MVP).
- **Rulings touched:** knockout always takes ground gear (EF `83cfc8c`): racked cells sit outside the knockout (user-confirmed 2026-12-02: the stash isn't on the ground), `lose_found` and the shop's repo and contraband checks (EF D20); a knockout here costs the inspection pull-in (C4), never the rack or finished work rounds. Found cells stay inside the loss rules (EF default, Q-E1).
- **Downstream:** another pack can read `stored(night_expeditions:rig)` and `memory.night_expeditions.ne_rig` (documented in extending.md as readable, not a stable API yet; only while EF keeps cross-pack reads, Q-E3). Such a read sees the full rack until a Substation run applies a due seizure; a reader gates on `memory.night_expeditions.ne_inspect_day` as NE's cards do.

---

## Implementation

### Step 0: Preconditions and baselines

**Objective:** Prove the dependencies are in and freeze the reference output.
**Confidence:** High
**Depends on:** None
**Files:** none edited; outputs to the worktree's ignored scratch (`.projex/tmp/` or the session scratch).

**Changes:**
1. Confirm EF master contains the item-stores plan (its CHANGELOG "Added: stores") and grep `docs/effects.md`, `docs/expressions.md`, `docs/testing.md` in EF for S1-S11 names (`store_open`, `store_put`, `store_take`, `store_power`, `store_empty`, `stored(`, `charge_per_day`, `nested`, `found`, `stored.NAME` expect keys, `"stores"` row key) and rules (`charge_per_day` a whole number, `accepts` required, put loose-only by default, found refused by default, E8 machine-only). Any missing or renamed → stop, mark this plan Blocked, note the diff.
1a. Confirm the S13 gate: the item-stores walkthrough records the user's J1, J2, J3, J5 (38g, 38h) as passed. Not recorded → Blocked.
1b. Read the item-stores plan's Open Questions 2, 5, 7, 8 (and the decisions memo) for user rulings. Any ruling that differs from the default this plan follows (A8) → stop and revise this plan first.
1c. Check S14 (a store's size per save, item-stores D23) in EF docs and changelog. Present → Step 3b runs (use EF's names for the placeholders). Absent → Step 3b is skipped (not Blocked), the rack stays [4,1], and the execution log records the follow-up for the user.
2. Confirm NE master holds the queue (git log for each queued plan's close or merge commit); dual-attack may be re-planned or dropped: follow the memo.
3. Build EF and run the baseline from the EF folder: `dotnet run -c Release --project tools/EfSim -- run <NE-worktree> --runs 4000 --digest --tally` → `base.txt` (UTF-8). Record the row count N (first new row index = N), the warning count of `lint --strict`, and the matched gate value (`python tools/matched.py sim.json base.txt`).
4. Note the Sump twins: rows with `area: ne_sump` and kits/bots handmade+careful, smg+careful, handmade+greedy (today rows 3 and 13 are among them; take indices from the post-queue file).

**Rationale:** The queue renumbers and re-baselines; numbers in this plan are relative to Step 0.
**Verification:** V1 (baseline exit 0).
**If this fails:** EF surface missing → Blocked. Baseline not exit 0 → the queue left master red; stop and report.

### Step 1: substation.json skeleton, tags, values, store, salvage, find_loot branch

**Objective:** Land the data that changes nothing yet, and prove it.
**Confidence:** High
**Depends on:** Step 0
**Files:** `ExpeditionFramework/substation.json` (new, CRLF like its siblings), `ExpeditionFramework/main.json`, `ExpeditionFramework/rules.json`
**Do-Projex:** Encouraged

**Changes:**

main.json include gains `"substation.json"` after `"areas.json"`.

substation.json (header comment: what the Substation is, why its own file: isolation from the queue's areas.json hunks):

```json
{
  "item_tags": {
    // Cells the rig takes. Disposable, converter and hypertech cells are left out: EF never charges them (item-stores D6),
    // and a rack slot holding a cell that never fills is a trap. The counterfeit (max 30, still in the game's drop tables) is left out: the tap is the company's, not a fence's.
    "power_cell": ["energy_credit", "energy_credit_ext", "energy_credit_breeder"],
    "analyser": ["power_analyser"]
  },
  "values": {
    "rig_wire": 2, "rig_boards": 1, "splice_dc": 10, "splice_analyser": 2,
    "inspect_min": 14, "inspect_die": 7, "inspect_warn": 3, "ko_inspect": 2,
    "sub_sweep": 25, "sub_crew": 30, "sub_hum": 2, "fence_dc": 8,
    // Rounds of work (user 2026-12-02: the build takes several rounds; a fail is an electric shock; the sweep may come between rounds).
    "rig_rounds": 3, "shock_die": 4, "arc_die": 6, "arc_add": 2,
    "work_sweep": 15, "work_sweep_alarm": 5, "work_sweeps": 2, "sweep_hide_dc": 9, "bolt_dc": 10,
    // Upgrades, proposed costs the user may overturn (Q-P7): tier 2 = 8 cells, tier 3 = 12 (Step 3b, needs EF S14).
    "up2_wire": 2, "up2_boards": 1, "up2_scrap": 2, "up2_rounds": 2, "up2_dc": 10,
    "up3_wire": 3, "up3_rare": 1, "up3_scrap": 2, "up3_rounds": 3, "up3_dc": 12,
    // Days left before the inspection, for cards and the vault line. Map-safe: reads memory and game only.
    "inspect_left": "memory.ne_inspect_day - game.day",
    // A live rig's inspection day has come and no run has applied the seizure yet. Cards and run_start share it.
    "inspect_due": "memory.ne_rig == 1 && memory.ne_inspect_day > 0 && game.day >= memory.ne_inspect_day"
  },
  "stores": {
    // The rate's one home: EF reads a whole number here, never val. (a reader-scoped rate would let the card and the rack disagree).
    // No "found": a cell found tonight is refused, EF's default (user call pending).
    // Starts at 4 (user 2026-12-02: "upgradable? 4, 8, 12"); Step 3b grows it to [4,2] and [4,3] through EF S14.
    "rig": { "title": "ne_substation_rig_title", "size": [4, 1], "accepts": "#power_cell", "charge_per_day": 6 }
  },
  "loot": {
    // Hall salvage: what a dead substation sheds. ~23 credits a find against the Sump's tier 0.
    "ne_substation_salvage": { "items": [
      { "item": "wire", "weight": 50 }, { "item": "scrap_metal", "weight": 40 },
      { "item": "common_electronic", "weight": 25 }, { "item": "rare_electronic", "weight": 2 }
    ] }
  }
}
```

(Loot entry shape copied from `ne_commissary_shelf` in loot.json; weights on the ×10 scale if the weights-x10 change applies to loot — match the neighbours at execution.)

rules.json `find_loot`, after the Commissary branch:

```json
        { "when": "run.commissary", "do": [ { "give_loot": "ne_commissary_shelf" } ] },
        // The Substation's hall sheds wire and boards, not shop stock; no tiers, no bays.
        { "when": "run.substation", "do": [ { "give_loot": "ne_substation_salvage" } ] },
```

**Rationale:** The store and tags are inert until an effect or read touches them; the branch is false everywhere today and rolls nothing.
**Verification:** V2 (lint), V3 (all existing rows identical).
**If this fails:** lint problem on `stores` → S1 mismatch, back to Step 0 outcome. Digest moved → the branch rolls dice; put it after the tier roll's own `when` instead.

### Step 2: The area and its rooms

**Objective:** A playable four-room area with its own dangers, no rig yet.
**Confidence:** Medium (danger numbers need sim tuning, Step 7)
**Depends on:** Step 1
**Files:** `ExpeditionFramework/areas.json`, `ExpeditionFramework/substation.json`

**Changes:**

areas.json, appended after `ne_foundry` (comment: Commissary-style own rooms; `area_no` 5; why after the Sump: the Sump's crews talk about the hum; outside the matched PAIRS):

```json
    "ne_substation": {
      "extends": "night_area",
      "title": "ne_substation_title",
      "unlocked_by": "ne_sump",
      "layout": [ { "room": "substation_yard" }, { "room": "substation_hall" }, { "room": "substation_gallery" }, { "room": "substation_vault" } ],
      "intel_max": 2,
      "intel": [ /* Step 5 */ ],
      "vars": { "floors": 4, "hazard_dc": 10, "hazard_die": 4, "search_dc": 9, "loot_tier": 0, "tip": 25, "jackpot": 200, "area_no": 5, "substation": 1 },
      "pools": { "fights": ["drone", "scav"], "bosses": [], "events": [], "sub_status": ["status"], "sub_warn": ["warn"], "sub_seized": ["seized"] },
      "on": { "run_start": [ /* Step 4 */ ], "run_end": [ /* Step 4 */ ] }
    }
```

No turf var: a Substation night books no faction (rep follow-up). No `branch`: no side passages. No `lockdowns` (follow-up). Copy any further pool or var the night kit reads unconditionally from `ne_commissary` (e.g. empty template intel pools are not needed since the area has its own intel list).

substation.json `rooms` (each starts with `enter_room` and a `say` with variants, as the Commissary rooms do):

- `substation_yard`: `event: substation_fence` unless the tunnel is taken (Step 4). 
- `substation_hall`: `run.searches` 2; on enter, `{ "hazard": {} }` (the arc: d20 + light + sick vs `run.hazard_dc`; existing shared effect). Searches find via `find_loot` → salvage.
- `substation_gallery`: `run.searches` 1; `if dice(1,100) <= val.sub_crew` → `event: substation_crew`.
- `substation_vault`: `run.searches` 1; Step 3's interactions; on first visit sets `memory.ne_sub_found` 1 with a night_log line.

substation.json `events`:

- `substation_fence`: choices `cut` (uses `#cutter`, each false; d20 vs `val.fence_dc`; fail: alarm 1, `stay`), `climb` (d20 + `val.light` vs `val.fence_dc + 2`; fail: hurt 1d4, natural 1 bleeds), `back` (leave extracted with nothing). After a passing cut or climb, `if dice(1,100) <= val.sub_sweep + 5 * run.alarm` → drone sweep: say line, `muster { enemy: ne_enemy_drone }`, `standoff {}`.
- `substation_crew`: copper crew stripping cable; choices `hide` (d20 vs `val.sneak_dc - val.sub_hum`: the hum covers you; the Commissary's `commissary_watch` pattern, no edit to `sneak_dc`), `smokes` (uses `#smokes` consume 1: they let you pass), `move_on` (`muster { pool: fights }` with `scav`, `standoff`). Fail hide → muster + `fight_now { describe: 1 }`.

Choice ids reuse words `careful` already picks (`cut`, `smokes`) where the meaning matches.

**Rationale:** Commissary isolation; no shared-effect edits beyond Step 1; hum as a local DC keeps `sneak_dc` untouched for the queue's plans.
**Verification:** V2, V3, V4 (new rows run, no FAIL).
**If this fails:** a night-kit read of a missing pool → copy that pool from `ne_commissary` as empty.

### Step 3: The rig in the vault

**Objective:** Build, use, pull, restore and dismantle the rig.
**Confidence:** Medium
**Depends on:** Step 2
**Files:** `ExpeditionFramework/substation.json`
**Verify-Projex:** Encouraged

**Changes:** Memory keys (pack memory): `ne_sub_found` (0/1), `ne_rig` (0 none, 1 live, 2 dark, 3 frame: built in part, not live), `ne_rig_work` (finished rounds of the job under way), `ne_rig_tier` (0 none; 1, 2, 3 = 4, 8, 12 cells), `ne_inspect_day`, `ne_rig_seizures` (count). `store.rig` is EF's.

Effects (substation.json `effects`):

- `rig_new_inspection`: `set memory.ne_inspect_day = game.day + val.inspect_min + dice(1, val.inspect_die)`.
- `rig_round { dc }`, one round of work (the caller has checked the job): check d20, mod `carried(#analyser) > 0 ? val.splice_analyser : 0`, dc `arg.dc`. Success: `add memory.ne_rig_work 1`, say (round n of the job's rounds). Failure, an electric shock: `set run.harm dice(1, val.shock_die)`, say, `hurt run.harm` (the shared one: painkiller and smelling salts apply), `alarm 1`, `add run.sub_shocks 1`. Natural 1, an arc flash, instead: `run.harm = dice(1, val.arc_die) + val.arc_add`, say, hurt, `alarm 2`, `memory.ne_rig_work = max(0, memory.ne_rig_work - 1)` (a burnt joint to redo). The caller then checks completion.
- `sweep_roll`: `if run.sub_sweeps < val.work_sweeps && dice(1, 100) <= val.work_sweep + val.work_sweep_alarm * run.alarm` → `add run.sub_sweeps 1`, `event: substation_sweep`. Called only after an unfinished round, only in the vault: no existing row's stream moves.
- Event `substation_sweep`: the company's maintenance drone on its round (`ne_enemy_drone`, a machine: no inquiry). Intro line, then choices: `hide` (check d20 vs `val.sweep_hide_dc + val.load`, as `patrol_wait`; success: it passes, alarm −2, back to work; failure: `muster { enemy: ne_enemy_drone }`, `fight_now { describe: 1 }`), `bolt` (lead it off: check d20 vs `val.bolt_dc`; success: say, `retreat` (A9), `add run.sub_bolts 1`: pressing on brings the player back into the vault and the work; failure: it corners you: muster + `fight_now`), `{ "use": "patrol_smoke" }` (NE's shared smoke choice). Progress is memory, so a bolt, a lost fight, a knockout or heading home keeps every finished round.

`substation_vault` interactions (room actions, group `explore` unless noted; each with `info` lines):

| id | when | does |
|---|---|---|
| `splice` | *Superseded 2026-12-02 (user: several rounds of work, a fail is a shock):* one `once` roll, parts consumed on success, a natural 1 burning a wire. Now: `(memory.ne_rig == 0 && carried(recharger) > 0 && carried(wire) >= val.rig_wire && carried(common_electronic) >= val.rig_boards || memory.ne_rig == 3) && carried(#cutter) > 0`; not `once` (a press is a round, A10) | First round (`memory.ne_rig == 0`): `store_put { store: rig, items: "#power_cell", nested: true }` (racks the cells still inside the recharger; `nested` also reaches loose cells and any in a carried device's battery slot: Q-P6; a full recharger holds 8, the rack 4, so the rest stay out), then `consume 1` (recharger, `uses { select: "recharger", each: false }`; EF's E8 drops what the rack had no room for on the ground, game only), `pick_item { select: "wire", do: [ { consume: { count: val.rig_wire } } ] }`, same for `common_electronic`, `memory.ne_rig 3`, `ne_rig_work 0`, say (frame laid, `run.store_in` cells racked). Every round: `rig_round { dc: val.splice_dc }`. Done (`memory.ne_rig_work >= val.rig_rounds`): `store_power { store: rig, on: 1 }`, `memory.ne_rig 1`, `ne_rig_tier 1`, `ne_rig_work 0`, `rig_new_inspection`, `set run.sub_built 1`, night_log, say. Not done: `sweep_roll` |
| (hint) | `memory.ne_rig == 0` and splice not offered | vault `enter` says `ne_substation_vault_needs` (lists the four needs) |
| `rig_open` | `memory.ne_rig > 0` | `store_open { store: rig, on_close: [ say ne_substation_rig_closed with run.store_in, run.store_out, stored(rig), stored(rig, charge) ] }`; `turn: false`. The line says cells moved in and out (moves, not net: S6); nothing is paid per move |
| `rig_load` | `memory.ne_rig > 0 && carried(#power_cell) > 0 && stored(rig, space) > 0`; once | `store_put { store: rig, items: "#power_cell", order: emptiest }` (loose cells only; a cell found tonight or in a device stays carried); say with `run.store_in`, a 0 case ("the rig takes none of these") |
| `rig_collect` | `memory.ne_rig > 0 && stored(rig, full) > 0`; once | `store_take { store: rig, order: fullest, count: "stored(rig, full)" }`; say with `run.store_out`; the text says cells the bag can't hold land on the floor (left there, lost at leave) |
| `pull_tap` | `memory.ne_rig == 1` | `store_power { on: 0 }`, `memory.ne_rig 2`, say (cells kept, no charge until spliced back) |
| `splice_back` | `memory.ne_rig == 2 && game.day > memory.ne_inspect_day` | `store_power { on: 1 }`, `memory.ne_rig 1`, `rig_new_inspection`, say. No check: the splice is already made |
| `dismantle` | `memory.ne_rig > 0`; `confirm` | `store_take { store: rig }` (all that fit), then `if stored(rig) == 0`: `give_item: recharger`, `memory.ne_rig 0`, `ne_inspect_day 0`, `ne_rig_tier 0`, `ne_rig_work 0`, the store back to [4,1] (S14, if merged; upgrade parts are not returned), night_log; else say `ne_substation_dismantle_stuck` and the rig stays (EF keeps an entry it couldn't place or rebuild, S4: dismantling then would strand it) |

Vault `enter` also says the frame line when `memory.ne_rig == 3` (rounds done of `val.rig_rounds`), the upgrade line when an upgrade is under way, the rig line when `memory.ne_rig` is 1 or 2 (count, charge, max, live/dark) and, when live and `val.inspect_left <= val.inspect_warn`, the warning line (tone bad).

**Rationale:** Quick verbs (load/collect) serve bots and impatient players; the window (open) is the full control. Splice back waits for the day to pass so pulling is a real cost (no charge for some days). Rounds (user 2026-12-02) use only what EF has (Current State: repeatable room action, `event`, `retreat`, memory): no EF change. Parts are committed on the first round, so a half-built frame is a stake in the bay, not kit a knockout can take; finished rounds in memory survive a bolt, a lost fight, a knockout and heading home (Q-P10).
**Verification:** V2, V4, V5 (rig rows), V6 (expect.offered includes every new id).
**If this fails:** `nested` absent or refused (S3) → stop and revise (the recharger's cells would be left to E8's floor drop alone). A4 false (wire doesn't stack) → `for_items { select: wire, limit: val.rig_wire, do: [ { consume: 1 } ] }`. A9 false → bolt per A9's fallback. `count` refuses an expression (S4) → `count: 12` for collect with `order: fullest` replaced by a full-only `items` filter if EF offers one; else revise.

### Step 3b: Rack upgrades (4 → 8 → 12)

**Objective:** Grow the rack by rounds of work, as the user asked ("upgradable? 4, 8, 12").
**Confidence:** Medium (needs EF S14)
**Depends on:** Step 3; EF S14 (Step 0 1c)
**Files:** `ExpeditionFramework/substation.json`

**Changes:** One vault action, `rig_upgrade` (group `explore`, not `once`), offered when `(memory.ne_rig == 1 || memory.ne_rig == 2) && memory.ne_rig_tier < 3 && carried(#cutter) > 0` and either work is under way (`memory.ne_rig_work > 0`) or the next tier's parts are carried (tier 2: `val.up2_wire` wire, `val.up2_boards` common electronic, `val.up2_scrap` scrap metal; tier 3: `val.up3_wire` wire, `val.up3_rare` rare electronic, `val.up3_scrap` scrap metal). Label and info name the tier and the parts.

- First round (`memory.ne_rig_work == 0`): consume the tier's parts (`pick_item … consume`, A4), say.
- Every round: `rig_round { dc: memory.ne_rig_tier == 1 ? val.up2_dc : val.up3_dc }`.
- Done (`memory.ne_rig_work >=` `val.up2_rounds` or `val.up3_rounds`): S14's resize to `[4, memory.ne_rig_tier + 1]`, `add memory.ne_rig_tier 1`, `ne_rig_work 0`, `add run.sub_upgraded 1`, night_log, say (the new size). Not done: `sweep_roll`.

`memory.ne_rig_work` serves the splice and the upgrades: the splice's job ends at `ne_rig` 1, before any upgrade is offered, so they never overlap. The rack stays usable (open, load, collect, pull) while an upgrade is under way; the inspection day doesn't move. Seizure and dismantle reset the tier and the size (Step 3 dismantle row, Step 4).

**Rationale:** The splice's round shape keeps one helper (`rig_round`), one text family and one sim pattern. Proposed costs (Q-P7) price the added slots against what they earn and what a seizure takes.
**Verification:** V2, V4, V5 (N+10, N+11), V6.
**If this fails:** S14 absent at Step 0 → skip this step: keep [4,1], leave `rig_upgrade`, its text and rows N+10/N+11 out, log the follow-up. S14 present under other names → use them (this plan's are placeholders).

### Step 4: Inspection lifecycle and the tunnel

**Objective:** The warned inspection, the lazy seizure, the knockout pull-in, the short route.
**Confidence:** Medium
**Depends on:** Step 3
**Files:** `ExpeditionFramework/areas.json` (the area's `on`), `ExpeditionFramework/substation.json`
**Verify-Projex:** Encouraged

**Changes:**

`ne_substation.on.run_start`:

```json
[
  // The company comes on the day whether or not you do; EF has no night hook and a store has no clock, so the seizure lands at the next visit.
  // Here, not in a room: run_start fires before the first room on both routes (full and tunnel), so no store verb or window reaches a due rack first.
  { "if": { "when": "val.inspect_due", "then": [
    { "store_empty": { "store": "rig" } },
    { "set": { "var": "memory.ne_rig", "value": 0 } },
    { "set": { "var": "memory.ne_inspect_day", "value": 0 } },
    // "Everything" (user 2026-12-02): the upgrades and any work under way go with the rig. store_resize is EF's name (item-stores D23); leave it out when S14 is absent.
    { "set": { "var": "memory.ne_rig_tier", "value": 0 } },
    { "set": { "var": "memory.ne_rig_work", "value": 0 } },
    { "store_resize": { "store": "rig", "size": [4, 1] } },
    { "add": { "var": "memory.ne_rig_seizures", "value": 1 } },
    { "set": { "var": "run.sub_seized", "value": 1 } },
    { "night_log": { "text": "ne_substation_seized_log", "args": ["run.store_lost"], "color": "9c3738" } }
  ] } },
  { "set": { "var": "run.sub_warned", "value": "memory.ne_rig == 1 && val.inspect_left <= val.inspect_warn" } },
  { "set": { "var": "run.sub_rig", "value": "memory.ne_rig" } }
]
```

The rig itself is not given back, nor its upgrades (user 2026-12-02, Q-P2: "Everything"): the company cuts out the tap, the rack and the work. A frame (`ne_rig` 3) has no tap yet and is never inspected (`val.inspect_due` reads `ne_rig == 1`). `run.sub_rig` / `run.sub_warned` exist for bots (they can't read memory).

`ne_substation.on.run_end`:

```json
[
  // Going down here leaves blood on the company's floor; they come early.
  { "if": { "when": "run.outcome_knocked_out && memory.ne_rig == 1", "then": [
    { "set": { "var": "memory.ne_inspect_day", "value": "min(memory.ne_inspect_day, game.day + val.ko_inspect)" } },
    { "add": { "var": "run.sub_ko_pull", "value": 1 } },
    { "night_log": { "text": "ne_substation_ko_pull_log", "args": ["val.ko_inspect"], "color": "9c3738" } }
  ] } }
]
```

(`run.outcome_knocked_out` is the read kit.json's run_end uses; confirm it is set before area hooks at execution, else use the night kit's `knocked_out` hook path: add a `run.substation` branch there, a shared edit, noted in docs.)

Yard tunnel, a `substation_yard` interaction: `tunnel`, group `move`, when `memory.ne_rig > 0`, does `{ "reroute": { "layout": [ { "room": "substation_vault" } ] } }`, `{ "next_room": true }`. The yard `enter` starts `substation_fence` only when `memory.ne_rig == 0`; with a rig (live or dark) the yard is quiet and offers `tunnel` beside `press_on` (pressing on still walks the full route). `run.sub_tunnel` 1 when taken (tally).

**Rationale:** Lazy seizure per the item-stores plan's NE note (red-team F5: apply before any access, in the area's `on.run_start`); `game.day >= day` means a run on the day itself is too late, so the warning window is days D-3..D-1. The tunnel makes tending cheap (risk under 2%) once built, which is the imagine's Q9 default.
**Verification:** V5 (neglect row expects seizure; KO-pull tally), V4.
**If this fails:** `store_empty` refuses at run_start (S5) → move the block to the yard's `enter`: the yard is the first room on both routes and the tunnel is taken from it, so the block still runs before any store access; say so in docs.

### Step 5: Map cards

**Objective:** The rig's state on the map: status, warning, seized.
**Confidence:** Medium (A5)
**Depends on:** Step 4
**Files:** `ExpeditionFramework/areas.json` (the area's `intel`)

**Changes:** Three slots, chance 100, `intel_max` 2 (seized and warning are exclusive with each other by their `when`s; status always fits beside one):

| id | pool | when (map: memory, game, stored) | tone | description args |
|---|---|---|---|---|
| `sub_seized` | `sub_seized` | `val.inspect_due` | bad | `stored(rig)` (the cells being lost; read only under this gate) |
| `sub_warn` | `sub_warn` | `memory.ne_rig == 1 && val.inspect_left >= 0 && val.inspect_left <= val.inspect_warn && game.day < memory.ne_inspect_day` | bad | `val.inspect_left` |
| `sub_status` | `sub_status` | `(memory.ne_rig == 1 || memory.ne_rig == 2) && val.inspect_due == 0` (no card for a frame: the vault line shows its rounds) | good / mixed when dark (two text cases) | `stored(rig)`, `stored(rig, charge)`, `stored(rig, max_charge)`, `stored(rig, full)` |

Order: seized, warn, status (earlier kept first). Seized shows the cells as "gone" before the lazy seizure applies (the item-stores note). The imagine's "card after a Sump clear" (Q10) is the area's own unlocked map entry; no extra card.

**Rationale:** Cards read only memory, game and `stored()` (map-safe). Until a run applies a due seizure, `stored()` still reads the full rack (S7): every `stored()` read on a card sits behind NE's inspection memory, so the status card never shows a seized rack as charging (red-team F5).
**Verification:** V2 (no warning on `when` reading run.*), V5 (row `expect.intel.sub_warn` / `sub_seized` on day-pinned rows).
**If this fails:** A5 false (pick ids checked) → name picks after existing card text keys as the loader asks.

### Step 6: Text

**Objective:** English lines; ja/zh placeholders.
**Confidence:** High
**Depends on:** Steps 2-5 (key list final)
**Files:** `Localization/en.csv`, `ja.csv`, `zh.csv`
**Do-Projex:** Encouraged

**Changes:** Append a section `# Substation` (en) with every `ne_substation_*` key (~75): title, intro (`ne_substation_intro`, from `{area}_intro`), room lines (3 variants each), fence (labels, infos, results, sweep), crew (labels, infos, results), vault (needs hint, splice label/info, frame laid (with cells racked), round done (n of m), shock, arc flash, rig live, frame line, upgrade label/info/parts/round/done per tier and the upgrade-under-way line, sweep (intro, hide, bolt, smoke: labels, infos, results; bolt's come-back line), rig line live/dark, warning, open/closed (moved in/out wording), load/collect/pull/back/dismantle labels and results, load's none-taken case, collect's floor warning, dismantle's stuck line), logs (found, built, seized, KO pull, dismantled), cards (3 titles, 4 descriptions), store title. Tone per imagine: hum, company men, copper crews. ja/zh: the same English lines under the same header plus `# English for the play test; translate before release`. CRLF, UTF-8, comma-safe quoting as in the file.

**Verification:** V2 (no missing keys), V7 (counts equal), V8 (CRLF).
**If this fails:** lint reports a missing key → add it; never shorten args.

### Step 7: Sim coverage and the twin block

**Objective:** Rows that prove the loop and bound the danger; matched info block.
**Confidence:** Medium
**Depends on:** Steps 1-6
**Files:** `sim.json`, `tools/matched.py`
**Verify-Projex:** Encouraged

**Changes:**

Kits: `rigger` = `smg` + recharger in hand (tags `["in_hand"]`, props `cells 8, size 8`) + `wire` ×2 + `common_electronic` + `wire_cutter` + `energy_credit` ×2 (props `charge 0, max_charge 100, size 1`); `rigger-hm` the same on `handmade`. `rigger_up` = `rigger` without the recharger, plus `wire` ×3, `scrap_metal` ×2, `rare_electronic` (either tier's parts). Cells by game id only (ef-sim mints any id, S11); kit props carry `max_charge`, so the sim needs no NE `item_stats` entry. ef-sim has no nesting: the splice's nested put racks the kit's two loose cells there (in game also the recharger's own).

Bots: `tender` = `careful` with, before `{ "pick": ["search"] }`: `{ "when": "run.sub_warned", "pick": ["pull_tap"] }`, `{ "pick": ["splice", "rig_upgrade", "splice_back", "rig_collect", "rig_load", "tunnel"] }` (`splice` and `rig_upgrade` aren't `once`: the bot presses them each decision until the job is done); `tender_lax` the same without the pull rule. Event list gets `climb`, `hide` (`hide` answers the sweep too). `tender_bolt` = `tender` with `bolt` before `hide` (proves bolt and resume). Rows that start with a live rig also set `ne_rig_tier 1`.

Rows (appended at N from Step 0; seeds 3000+ to stay clear of the queue's):

| # | area | kit | bot | runs | setup | expect / purpose |
|---|---|---|---|---|---|---|
| N | ne_substation | handmade | careful | 4000 | — | twin of the Sump handmade+careful row; KO ≤ 8% |
| N+1 | ne_substation | smg | careful | 4000 | — | twin of Sump smg+careful |
| N+2 | ne_substation | handmade | greedy | 4000 | — | twin of Sump handmade+greedy; KO ≤ 15% |
| N+3 | ne_substation | rigger | tender | 2000 | — | builds over rounds: tally `sub_built` > 0, `sub_shocks` > 0; KO ≤ 10%; offered splice |
| N+4 | ne_substation | rigger | tender | 2000 | memory.start `ne_sub_found 1, ne_rig 1, ne_inspect_day 999` | short route: tally `sub_tunnel` ≈ 1; KO ≤ 3% |
| N+5 | ne_substation | rigger | careful | 1 per day, `days: true`, `memory.carry: true`, 10 runs | memory.start rig live, inspect 999; `stores.rig: [ {id: energy_credit, charge: 0, max_charge: 100, size: 1} ]` | `expect: { "stored.rig.charge": { "min": X, "max": X } }`, X = min(100, 6 × days elapsed) (6 = `charge_per_day`; compute from the row's day span) |
| N+6 | ne_substation | rigger | tender_lax | 1 | memory.start rig live, `ne_inspect_day 1`, game day ≥ 1; `stores.rig` two cells | `expect: { "stored.rig": { "max": 0 } }`; `memory.expect ne_rig_seizures 1, ne_rig 0` (the seed is dated the row's day and emptied by run_start the same night) |
| N+7 | ne_substation | rigger | tender | 40, `days: true`, carry | memory.start `ne_sub_found 1, ne_rig 1`, `ne_inspect_day` = the row's first day + 10; `stores.rig` two empty cells | season: the tender pulls in the warning and splices back after: `ne_rig_seizures` 0; `expect.intel.sub_warn` nights > 0 |
| N+8 | ne_substation | rigger | tender_lax | 40, days, carry | as N+7 | `ne_rig_seizures` ≥ 1 (tally `sub_seized` > 0): the lax keeper loses the rack |
| N+9 | ne_substation | rigger | tender_bolt | 2000 | — | build with bolts: tally `sub_built` > 0, `sub_bolts` > 0, `sub_sweeps` > 0; KO ≤ 10% |
| N+10 | ne_substation | rigger_up | tender | 2000 | memory.start rig live, `ne_rig_tier 1`, inspect 999 | upgrade to 8 (Step 3b, only with S14): tally `sub_upgraded` > 0 |
| N+11 | ne_substation | rigger_up | tender | 2000 | memory.start rig live, `ne_rig_tier 2`, inspect 999 | upgrade to 12 (only with S14): tally `sub_upgraded` > 0 |

Tally names added: `sub_built` (set 1 when the rig goes live), `sub_tunnel`, `sub_seized`, `sub_ko_pull`, `sub_shocks`, `sub_sweeps`, `sub_bolts`, `sub_upgraded`.
`expect.offered` adds: `splice`, `rig_upgrade` (only with S14), `bolt`, `rig_open`, `rig_load`, `rig_collect`, `pull_tap`, `splice_back`, `dismantle`, `tunnel`, `climb`, `hide` (`dismantle` and `rig_open` are offered whenever a rig exists, picked by no bot: offered is enough). `expect.loot` adds a `ne_substation_salvage` case on the existing pattern.

matched.py: a `SUB_TWINS` list `[(sump_row, sub_row), …]` (indices from Step 0) printed as an information block after EYE_TWINS (KO and clear per pair, delta), never read by the exit code; a comment says why (the Substation is outside the gate, imagine Q2). Indices are constants like PAIRS; `docs/testing.md` lists them.

**Rationale:** Twins locate the Substation's danger against its unlocker; rig rows test the loop deterministically; KO bounds come from the imagine's targets (careful ~5%, pushing ~10%, short < 2%) with margin; the build night's ≤ 10% is new (shocks and sweeps, Q-P4).
**Verification:** V3, V4, V5, V6, V9.
**If this fails:** KO over bound → tune in this order: `sub_sweep`, `sub_crew`, hall `hazard_dc`, `fence_dc`; on the build rows `shock_die`, `work_sweep`, `sweep_hide_dc`, `bolt_dc` (values only); re-run; record final numbers in docs/balance.md.

### Step 8: Debug hooks

**Objective:** In-game shortcuts for the play test.
**Confidence:** High
**Depends on:** Step 3
**Files:** `ExpeditionFramework/main.json`
**Do-Projex:** Encouraged

**Changes:** `debug_kit` adds recharger, wire ×5, common_electronic, scrap_metal ×2, rare_electronic, energy_credit (the build and both upgrades; existing entry style). The dev button that returns stashed items (user, Q13) is EF's DevTools "return store rig to the shop" (S12); NE adds none. `debug_memory` adds a `ne_sub_found` button (skip the scout) and an `ne_inspect_day` preset to tomorrow + 1 for the warning (existing button style).
**Verification:** V2.
**If this fails:** drop the preset; keep the kit.

### Step 9: Docs

**Objective:** The area documented like the Commissary.
**Confidence:** High
**Depends on:** Steps 1-8
**Files:** `docs/substation.md` (new), `docs/README.md`, `README.md`, `docs/testing.md`, `docs/balance.md`, `docs/extending.md`
**Do-Projex:** Encouraged

**Changes:** substation.md on commissary.md's outline: getting there, rooms, the rig (build rounds, shocks, the sweep, upgrades, verbs, capacity, rate, which cells), mod removal (racked items lost; EF's DevTools return button), the inspection (dates, warning, pull, splice back, knockout), the tunnel, cards, memory keys, tuning values table, what is not there yet (phase 2 list). docs/README.md index line; README.md "Where you can go" bullet. testing.md: rows N..N+11 table lines, SUB_TWINS paragraph, play test J list. balance.md: Substation section (twin KO numbers, salvage value, rig economy: 4 / 8 / 12 cells × 6 = 24 / 48 / 72 charge ≈ credits a day; build ≈ 215 credits (~9 days of a full 4-cell rack); upgrades ≈ 85 (to 8, ~4 days of the added slots) and ≈ 420 (to 12, ~18 days), all lost to a seizure; build-night knockouts; inspection every 14-20 days) and the neutrality statement (no existing row moved). extending.md: `area_no` 5 taken; `stored(night_expeditions:rig)` readable.
**Verification:** V10.

### Step 10: Final gate

**Objective:** One full run proving C7-C9.
**Confidence:** High
**Depends on:** Steps 1-9
**Files:** none
**Changes:** run V1-V10 in order; record numbers in the execution log.
**Verification:** all V rows.

---

## Verification Plan

Commands from the EF checkout (`<EF>`), NE worktree at `<NE>`. PowerShell 5.1: write outputs with `| Set-Content -Encoding utf8`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|---|---|---|---|---|
| V1 | Step 0 | `dotnet run -c Release --project tools/EfSim -- run <NE> --runs 4000 --digest --tally | Set-Content -Encoding utf8 base.txt; python <NE>/tools/matched.py <NE>/sim.json base.txt` | exit 0; gate ≥ +3.0 | red master |
| V2 | C1, C9 | `dotnet run -c Release --project tools/EfSim -- lint <NE> --strict` | exit 0; warning count = Step 0's | load problems, missing keys, run.* on map |
| V3 | C7 | same run as V1 → `run.txt`; `python <NE>/tools/matched.py <NE>/sim.json run.txt base.txt base.txt` | exit 0 (gate met, every existing row's table and digest line identical) | stream moved by a shared edit |
| V4 | C1, C2, C5 | the `run` of V3 | no `FAIL` line; rows N..N+11 present (N+10, N+11 only with S14) | stuck runs, missing text, no-pick decisions |
| V5 | C2, C3, C4, C6, C8, C11 | the `run` of V3 | rows N+5, N+6 expects pass; N+3 tally `sub_built` > 0; N+4 KO ≤ 3%; N ≤ 8%; N+2 ≤ 15%; N+7 `ne_rig_seizures` 0; N+8 seizures ≥ 1; N+3 and N+9 KO ≤ 10%, N+9 `sub_bolts` and `sub_built` > 0; N+10, N+11 `sub_upgraded` > 0 (with S14) | broken loop, danger off target |
| V6 | C2-C5 | the `run` of V3 | `expect.offered` passes (no "never offered" FAIL) | dead verbs |
| V7 | C9 | `rg -c "^ne_substation_" Localization/en.csv Localization/ja.csv Localization/zh.csv` | three equal counts | locale left out |
| V8 | C9 | `file Localization/*.csv ExpeditionFramework/substation.json ExpeditionFramework/areas.json tools/matched.py` | "CRLF line terminators" on each | line endings |
| V9 | C8 | `python <NE>/tools/matched.py <NE>/sim.json run.txt` | prints the SUB_TWINS block; a scratch copy of matched.py with `SUB_TWINS = []` gives the same exit code on the same inputs | info block gating |
| V10 | C10 | `rg -c "ne_substation|Substation" docs/substation.md docs/README.md README.md docs/testing.md docs/balance.md docs/extending.md` | each ≥ 1 | docs missing |
| V11 | rumour/self-test tools | `python tools/rumour_keys.py` | exit 0 (no told slot added) | areas.json read break |

### Judgment Checks (user's play test; no in-game testing during execution)

- J1 Unlock after a Sump clear; map entry shows; four rooms in order; fence cut / climb / sweep reads right.
- J2 Item ids: debug kit gives a real recharger, wire, common electronic, energy credit; the hall salvage gives real items (EF can't check ids).
- J3 The recharger is carried in a hand into the run (A3; the user: play-test it); the first splice round racks the cells inside it (nested put), then consumes it and the parts; with more cells than the 4 slots, the rest land on the floor (EF E8); note whether a cell in a carried device's battery slot was taken (Q-P6). Rounds: a fail shocks (health down, alarm up); the sweep comes now and then; hide works; bolt steps out and pressing on returns to the work; head home mid-build and the next night resumes at the same round. Note how the shock and sweep numbers feel (Q-P8, Q-P9).
- J4 Rig window: drag cells in, close; next day charge risen by 6 per day; take one out; it sells at about charge + base. Open and press done without moving anything: the rack is unchanged next visit (EF's 38g, seen in NE's rack). `rig_load` leaves a counterfeit and a cell in a device carried.
- J5 Debug memory to a warning day: card and vault line say it; pull the tap; after the day, splice back; skip it once → seized card (and no status card) on the map, then the log line at the next visit.
- J6 Knockout in the Substation with a live rig → next morning's card warns within 2 days.
- J7 Tunnel shows once built and lands in the vault.
- J8 Player.log free of exceptions; `lint` in game log clean.
- J9 (with S14) Upgrade to 8, then 12: the window shows 4 × 2, then 4 × 3; force a seizure (debug memory): the next rig starts at 4 again.
- These checks follow EF's own gate (S13); a lost rack in any of them is reported against EF first (EF keeps no undo copy, S12).

### Acceptance

| Criterion | Suite / Check |
|---|---|
| C1 | V2, V4, J1 |
| C2 | V4, V6, J3 |
| C3 | V5 (N+5), V6, J4 |
| C4 | V5 (N+6, N+7, N+8), J5, J6 |
| C5 | V5 (N+4), J7 |
| C6 | V2, V5 (intel expects), J5 |
| C7 | V3 |
| C8 | V5, V9 |
| C9 | V2, V7, V8 |
| C10 | V10 |
| C11 | V5 (N+10, N+11), V6, J9 |

---

## Rollback

Unmerged: drop the worktree branch. Merged: revert the squash commit; no other file depends on the area. A player's save keeps `store.rig` memory text that nothing reads (EF keeps unreadable data; the DevTools build's "return store rig to the shop" button gives the cells back): say so in the revert's changelog line.

---

## Revision Log

- **2026-12-02:** Relied-on EF surface re-checked against the revised 2612022001-item-stores-plan.md and 2612022001-charge-modifier-plan.md (their Revision Logs and § Notes → For the NE consumer) and the NE-facing findings of 2612022027-item-stores-plan-redteam.md — trigger: that red team (verdict Fix Issues) and the two in-place EF revisions it caused. Core (area, rig as an EF store, warned lazy inspection, tunnel, rows) unchanged; status stays Ready. Changed:
  - **F3 — rate:** `charge_per_day` is the literal `6` (EF D4: whole number 0..1000, an expression is a load problem); `val.rig_rate` removed; C3, S1, Step 1, Constraints, Q3, N+5 updated.
  - **F4 — ids:** NE already used the `energy_credit` family (no `battery`) ✓; A7 reason superseded (the counterfeit is still in the game's drop tables); Q5 note; sim cells by game id, kit props carry `max_charge` (S11, Step 7).
  - **F5 — seizure:** already in the area's `on.run_start` ✓ (now cited: fires before the first room on both routes); new `val.inspect_due` shared by run_start and cards; `sub_status` card gated off once an inspection is due, `sub_seized` reads `stored()` only under the gate (C6, Step 4, Step 5, J5, Impact downstream note).
  - **F7 + F2/F9 — nested put and E8:** splice now does `store_power`, then `store_put { items: "#power_cell", nested: true }`, then consumes the recharger; E8 (machine-type containers only, both `Consume` branches) is the floor-drop safety net (C2, S3, S10, Step 3, J3, Q-P6, R5). `rig_load` stays loose-only (EF default).
  - **F14 — loss rules (user call):** follows EF defaults: `accepts` required (already present), no `found` key (found-this-run cells refused); carried as Q-E1; knockout ruling line under Impact; Out of Scope note on salvage cells.
  - **F15 — moves:** `run.store_in`/`store_out` count moves; close/verb lines word it so, nothing pays per move (S6, Step 3, Notes); collect's floor warning.
  - **F17 — gate:** S13 and Dependencies: NE executes only after item-stores closes and the user's in-game J1/J2/J3/J5 (38g, 38h) pass; Step 0 1a checks it.
  - **S4/D9 follow-on:** `dismantle` completes only when the rack is empty (an entry EF keeps would otherwise be stranded).
  - **EF Open Questions followed, not settled:** A8 and Q-E1 to Q-E4 (EF Open Questions 7, 5, 2, 8); Step 0 1b stops on a differing ruling; R6.
  - S-table re-headed to the revised EF plan; S1, S3–S12 reworded; S13 added; R1 marked as having happened; Step 6 key count ~49 (new lines: racked count, none-taken, floor warning, dismantle stuck).
- **2026-12-02 (user answers):** Applied the user's answers on the Substation — trigger: user answers 2026-12-02 relayed by the orchestrator (quoted: rack "upgradable? 4, 8, 12"; inspection "Everything"; build "Roll, but a fail is a electric shock … multi rounds in a single room … patrol may appear and require the player to hide or bolt"; rate 6, placement and knockout as defaults; recharger in hand, play-tested; mod removal accepted with a dev button). Core (area, rig as an EF store, warned lazy inspection, tunnel) unchanged; status stays Ready. Changed:
  - **Rack 4 → 8 → 12:** store declared [4,1]; new Step 3b (`rig_upgrade`, proposed costs Q-P7); C3, C11, A2, Q4, Step 9 economy, J9. Needs **S14, a store's size per save, which no EF plan covers**: Step 3b runs only if it is merged (Step 0 1c), else the rack stays at 4 (R7).
  - **Rounds of work:** `splice` is now one press per round (row marked superseded in place): parts on the first round, frame state `ne_rig` 3, `ne_rig_work` in memory, `rig_round` (a fail is a shock 1d4; natural 1 an arc flash 1d6+2, a round undone), `sweep_roll` and event `substation_sweep` (hide, bolt via `retreat`, smoke). Checked: existing EF serves it (repeatable room actions, `event`, `retreat`, memory; room traits and the peddler's `stay` not needed): Current State bullet, A9, A10. C2, C5, Steps 1 (values), 3, 6, 7 (kit `rigger_up`, bot `tender_bolt`, rows N+9–N+11, tallies, build KO ≤ 10%), 8, V4, V5, J3, R8, Q8, Q-P8–Q-P10.
  - **Seizure takes everything:** run_start also clears `ne_rig_tier`, `ne_rig_work` and the size (S14); C4, Step 4, Q-P2, dismantle row. A frame is never inspected.
  - **Knockout:** the rack and finished rounds are safe (Impact, C4, Q7). **Rate 6, placement:** defaults confirmed (Q2, Q3). **Recharger in hand:** A3, Q-P1, J3. **Mod removal:** C10, Step 8, Step 9, Q13 (EF's DevTools return, S12).
- **2026-12-02 (S14 planned):** S14 now has a home — trigger: 2612022001-item-stores-plan.md (ExpeditionFramework) revised 2026-12-02: its Open Question 9 resolved, size per save folded in as D23. S14 row, Dependencies, Step 0 1c, the Step 4 comment and R7 reworded. EF's names match this plan's placeholders (`store_resize`, `size: [w, h]`, expression sides allowed); extras Step 3b and Step 7 may use: `size` omitted = the declared size, `stored(rig, cells|width|height)`, a sim seed `{ size, items }` (rows N+10/N+11 can start at [4, 2]/[4, 3]). No step, criterion or status change.

## Notes

### Second pass (challenge)

- Shared edits: only `find_loot` + main.json. Everything else is in substation.json or the new area entry → the queue's conflicts are append-only.
- The fence `back` choice ending the night empty is a soft fail; a bot never picks it (careful's list doesn't hold `back` before `cut`). Kept for players without a cutter or the nerve.
- A lazy seizure lets a player who never returns keep "seized" cells in memory forever: harmless (NE's cards read them only behind `val.inspect_due`; another pack's ungated `stored(night_expeditions:rig)` would still count them until the next Substation run).
- `dismantle` waits for an empty rack: an entry EF keeps (no room, can't rebuild) would otherwise sit in a store no verb reaches until the next splice.
- `store_in`/`store_out` count moves; NE pays nothing per move, so drag loops gain nothing.
- `splice_back` with no check is generous; the cost is the dark days. The imagine's "heavier splice" is phase 3.
- No turf → no rep at all from Substation nights: deliberate for MVP; the imagine's Deal-with-crews (phase 2) brings the lower level in.
- Rounds roll dice only in the vault (`rig_round`, `sweep_roll`), never in shared effects: no existing stream moves. The sweep rolls only after an unfinished round, so finishing the job ends the night's interruptions.

### Risks

- R1 EF surface drifts. *Happened once:* the red team changed S1 (rate a number, `accepts` required, `found`), S3 (`nested`, found refusal), S8, S10 (E8 machine-only, `List` branch) and added S13; folded in 2026-12-02. Further drift: Step 0 checklist; revise this plan rather than adapt mid-execution.
- R2 The queue moves `enter_room` or `hazard` semantics (tight-rooms, steady-nerve); Substation rooms inherit them. Mitigation: V4/V5 after landing; tune values only.
- R3 KO bounds unreachable without changing shared enemies. Mitigation: area-local knobs first; else widen bounds as an Open Question for the user.
- R4 A3 false (no hand slot takes the recharger). Mitigation: Q-P1; the build then needs a different carry path, a design change.
- R5 The splice's `nested: true` put reaches cells in carried devices (S3): a lamp's cell could go into the rack. Mitigation: Q-P6, J3; narrow the filter if EF offers a holder filter.
- R6 A user ruling on EF Open Questions 2, 5, 7 or 8 lands differently from the default followed here (A8). Mitigation: Step 0 1b stops; revise.
- R7 S14 (a store's size per save): *was* without an EF plan; folded into the item-stores plan as D23 (2026-12-02, orchestrator decision), so it lands with S1–S12. Residual: cut from that plan before it executes → Step 3b skipped, the rack fixed at 4, follow-up logged.
- R8 Shocks and sweeps on a build night add knockouts the imagine's targets didn't price. Mitigation: N+3/N+9 bound (≤ 10%); tune `shock_die`, `work_sweep`, `sweep_hide_dc`, `bolt_dc` first.

### Size and split

~650 lines, ~75 KB, 12 steps (Step 0 to 10, plus 3b; grown by the 2026-12-02 answers). No split — heuristic tripped (over 500 lines, over 5 steps) but the steps are tightly coupled (Step 3b is the one step that could stand alone; kept here because it shares `rig_round`, the text family and the sim pattern, and it is skippable when S14 is absent) (one area; each step builds on the previous file state; one gate run at the end). Single scope (NE).

### Validation

Every step names files and changes; every criterion maps to suite IDs or J checks; suite rows have commands and binary results; order and dependencies stated; scope NE only. Open Questions below carry planned defaults; none blocks execution except through EF's gate (S13) and a differing EF ruling (A8); S14 gates Step 3b only.

### Open Questions (defaults planned; the user decides, nobody was asked)

From the imagine (defaults as planned):
- Q2 Place: after the Sump, outside matched PAIRS. (planned) **Answered 2026-12-02: the default.**
- Q3 Rate 6 a day (`stores.rig.charge_per_day`, a whole number: EF refuses an expression). (planned) **Answered 2026-12-02: 6.**
- Q4 Capacity: *superseded:* 8 cells ([4,2]). **Answered 2026-12-02: 4, upgradable to 8 then 12** ("upgradable? 4, 8, 12"): [4,1] → [4,2] → [4,3], Step 3b, needs EF S14; upgrade costs proposed (Q-P7).
- Q5 Which cells: plain, extended, breeder; not disposable/converter/hypertech/counterfeit (`item_tags.power_cell`). (planned) The counterfeit (max 30) still comes from the game's drop tables and would charge: adding it is a one-word change if the user wants it.
- Q6 Tap ignores blackouts (EF lazy charge). (planned; news is phase 2)
- Q7 Risk is a warned inspection (14 + d7, warn 3, KO pull 2). (planned) **Answered in part 2026-12-02:** a missed inspection takes everything (Q-P2); a knockout never takes the rack ("the stash isn't on the ground"); the KO pull-in keeps its default.
- Q8 Build: recharger + 2 wire + 1 common electronic, cutter held. (planned) **Answered 2026-12-02:** "Roll, but a fail is a electric shock", and installing or upgrading takes several rounds of work in the vault, with a patrol between rounds to hide from or bolt from (lead it off, come back): Steps 3, 3b; numbers Q-P8 to Q-P10.
- Q9 Short route once built. (planned)
- Q10 Card after a Sump clear = the area's own map entry. (planned)
- Q11 No standing cost. (planned)
- Q12 Salvage cells only with E6. (out of MVP)
- Q13 Mod removal: accept, document the DevTools button. (planned, docs) **Answered 2026-12-02: accepted; documented, with EF's DevTools return button (S12).**
- Q14 English first. (planned)
- Q15 Infra in EF. (planned)
- Q1 and others of the imagine not listed are unchanged by this plan. The user (2026-12-02): every question not answered here keeps its default.

Raised by this plan:
- Q-P1 If no hand slot takes the recharger in play (A3), how does the player carry it in? (no default; J3 decides) **Answered 2026-12-02: in hand; play-test it (accepted as is).**
- Q-P2 Does a seizure take only the cells, or should the rig need rebuilding (planned: rig gone, `ne_rig` 0, recharger not returned)? **Answered 2026-12-02: "Everything": the cells and the rig; with upgrades now in, the upgrades and any work under way too (Step 4).**
- Q-P3 Should Substation nights move any faction (planned: none in MVP)?
- Q-P4 KO bounds (careful ≤ 8%, greedy ≤ 15%, short ≤ 3%, build night ≤ 10%: new with the rounds) acceptable?
- Q-P5 `splice_back` free of a check (planned) or the full splice roll again?
- Q-P6 The splice racks the recharger's cells with `store_put { nested: true }` (planned, EF's NE note), which also takes `#power_cell` cells from a carried device's battery slot. Alternatives: loose-only put and let EF's E8 drop the recharger's cells on the floor; or a narrower filter if EF grows one (content-driven: only if J3 shows it matters).
- Q-P7 Upgrade costs (proposed; the user may overturn): to 8: 2 wire + 1 common electronic + 2 scrap metal (~85 credits), 2 rounds at DC 10; to 12: 3 wire + 1 rare electronic + 2 scrap metal (~420), 3 rounds at DC 12; a cutter held for both. At 6 a day the added slots repay in ~4 and ~18 days of full use; a seizure takes both.
- Q-P8 Shock numbers (proposed): a failed round 1d4 (player hp 30 unwounded), alarm +1; a natural 1 an arc flash, 1d6 + 2, alarm +2, one round undone. The build: 3 rounds at DC 10 (55%; 65% with an analyser): ~5.5 presses, ~7 health expected.
- Q-P9 The sweep (proposed): the maintenance drone (`ne_enemy_drone`); 15% after an unfinished round + 5% per alarm point, at most 2 a night; hide DC 9 + load, bolt DC 10, smoke as at the Annex. A company night watchman (a new NE enemy, phase 2) would fit "patrol" better; a Precinct patrol would bring the inquiry (out of scope).
- Q-P10 Progress (proposed): parts committed on the first round; finished rounds kept in memory across bolts, lost fights, knockouts and nights; a frame is never inspected (no tap yet) and can be dismantled for the recharger. Alternative: progress only within a night (a broken-off build starts over).

Carried from EF (defaults awaiting the user's ruling there; this plan follows them and does not settle them):
- Q-E1 EF item-stores Open Question 7 (D20): `accepts` required (NE writes `#power_cell`); cells found this run refused unless the store says `found: true` (NE writes no `found`). MVP: nothing in the Substation gives a cell, so nothing changes now; phase 2 salvage cells would go home or be lost the night found. If the user rules found cells accepted, NE may add `found: true` (no MVP change needed).
- Q-E2 EF Open Question 5: seizure applied by content at the next run's start (NE: area `on.run_start`, cards gated). If EF gains a store-side lazy `lost_when`, the run_start block and the card gates move to it (revise).
- Q-E3 EF Open Question 2: cross-pack `stored(PACK:NAME)` reads. If cut, extending.md drops the line about other packs reading the rack.
- Q-E4 EF Open Question 8: no undo copy of a record. A rack lost in the play test is reported to EF (J8 note).
