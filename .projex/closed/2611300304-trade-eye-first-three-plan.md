# The trade eye, phase 1: `val.trade_X` for nine trades; water merchant, chemist, rancher read the room

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** 2611291852-trades-after-dark-imagine.md
> **Source:** Orchestrator (Track A, T2) from 2611291852-trades-after-dark-imagine.md § T2, Measuring a trade, Open Unknowns; defaults Q1, Q5, Q8
> **Related Projex:** 2611291852-trades-after-dark-imagine.md (parent) | 2611300304-trade-eye-other-six-plan.md (phase 2; Requires this) | 2611300256-game-start-reads-plan.md (ExpeditionFramework: E1 `game.start.ID`, E3 `game.save.networkUpgrade.KEY`, E5 pins; Requires) | 2611300305-trade-tools-keys-plan.md (T1: tags, trade sim kits incl. `chem-dust`, base rows; Requires) | 2611300320-trade-eye-review.md (review; revised per it) | 2611300304-trade-deal-plan.md (T3 Deal; executes after, reads `val.trade_X`) | 2611291759-margin-tiers-plan.md, 2611291403-tight-rooms-plan.md, ExpeditionFramework 2611291403-room-traits-ahead-plan.md (Ready, not executed: not depended on; plug-in points in Notes)
> **Worktree:** Yes
> **Completed:** 2026-11-30
> **Walkthrough:** 2611300304-trade-eye-first-three-walkthrough.md
> **Log:** 2611300304-trade-eye-first-three-log.md
> **Reviewed:** 2026-11-30 — 2611300320-trade-eye-review.md — Verdict: Revise (M1: no chemist kit carries a dose; add `chem-dust` + rows)

---

## Summary

A trade becomes one named value per vanilla start, `val.trade_<scenario id>` in `rules.json`, built from the start (E1), the trade's own network upgrade (E3) and, where the game has one, a carried guide book. Content reads only those values. Phase 1 gives three trades a *Read the room*: an extra line on entry where the room touches their work, and a small edge in the same room.

- **Water merchant:** `tainted`, `sunken`, `vent`, the Sump's rising water. Never gets the worst of water: no sickness from a failed wade, no bleed from a failed dive, a wet collar on the vent without spending water, the flood at plain hazard DC.
- **Chemist:** `cooler` never poisons; `tainted` no sickness; in a standoff with ordinary people (not a boss, an enforcer, Kade, or the Commissary's guards), half the time one of them is in withdrawal and a dose (dream dust or painkiller) sends them off with no roll (`dose`, new standoff choice).
- **Rancher:** never jumped by an all-animal group met in a room (a room-table ambush still jumps); against ordinary animals, *sneak* and T1's *decoy* +3, with a line saying why.

Every new effect sits behind a `val.trade_X` that reads 0 in every existing sim row, so existing rows and digests stay identical (the gate's headroom is about +0.27 pp). New twin rows (`"game": { "start.X": 1 }`) measure each trade against T1's base rows on the same seed.

**Scope:** NE only: `ExpeditionFramework/{rules,events,areas}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/{rules,balance,testing,extending,reputation,ledger}.md`, `README.md`.
**Estimated Changes:** 13 files; 12 values, 2 shared effects, 1 standoff choice, ~12 `if`/`cond` branches, 16 text keys × 3, ~10 sim rows, 1 kit, 2 tally names.

---

## Objective

### Problem / Gap / Need

NE cannot tell trades apart: nothing reads the start (imagine doc § What EF can read), so a water merchant and a gunsmith see the same rooms. T2 is the piece that makes a trade *feel* different: knowledge that comes with the start. It also fixes the shared vocabulary (`val.trade_X`) that T3 (Deal), T4 (seams) and T5 (commissions) read.

### Success Criteria

- [x] C1 `rules.json` `values` has nine `trade_*` values (ids below), each 0/1, built only from `game.start.ID`, `game.save.networkUpgrade.KEY` (where the trade has one) and `carried(<guide>)` (where the game has one). No content outside `rules.json` reads `game.start.` or `game.save.networkUpgrade.`
- [x] C2 Water merchant edges (tainted, sunken, vent, sump_flood) and lines, behind `val.trade_water_merchant` / `val.eye_tainted`.
- [x] C3 Chemist edges (cooler, cooler2, tainted, standoff withdrawal + `dose`) and lines, behind `val.trade_chemist`.
- [x] C4 Rancher edges (meet_fight, standoff sneak) and lines, behind `val.trade_rancher`.
- [x] C5 16 text keys in en, ja, zh at identical line numbers, placeholders identical; lint 0 errors, warnings = W0 (base).
- [x] C6 Identity: every pre-existing `sim.json` row's table line and digest byte-identical to base; matched gate value = G0 (base) and PASS; ButcherHunt (`--with` NE) lint and digests identical; EF sample packs identical.
- [x] C7 Twin rows: tally `eye_reads` > 0 in every new row and 0 in every pre-existing row; `dose` offered (`expect.offered`); `doses_given` > 0 in the `chem-dust` twins (Sump and Foundry) and the guide row, 0 everywhere else (the plain `chem` twins carry no dose); guide row and upgrade row have the same table line (cleared, KO) as the start-pinned twin on the same kit and seed.
- [x] C8 Numbers reported (docs/balance.md): each twin vs its T1 base row, the knife row and handmade/SMG Sump careful; band verdict per Step 7 recorded.
- [x] C9 Docs: rules, balance, testing, extending, reputation, ledger, README describe it; README states the EF version needed.
- [x] C10 Release builds NE plain and `-p:SelfTests=true` 0 errors; EF builds unaffected (plain, `-p:SelfTests=true`, `-p:DevTools=true`); ZF ScanCheck on each NE build `HARD FLAGS 0`, `PENDING 0`, `CAPABILITIES none`; `rumour_keys.py`, `zoh_members.py` exit 0.

### Out of Scope

- The six other trades' edges (aquafarmer, hydroponic farmer, fence, apprentice, rock bottom, gunsmith): 2611300304-trade-eye-other-six-plan.md. Their values are defined here (C1) so T3 can read them.
- Margin tiers (`bad` tier), `adv`, `next.*` traits: Ready plans, not executed; not used. Plug-in points in Notes.
- T1 tool tags and trade kits, T3 Deal, T4 seams ("which bottle finds are basewater" is a find-side read: T4), T5, T6 nerve, T8 perks (Q7), T9 unarmed setting out (Q2).
- Any EF change. Any Annex sim row (keeps `matched.py` coverage unchanged).

---

## Context

### Current State (NE `master` a9d2ca3, patrol change bf11eac landed; re-read at Step 0)

- **Reads:** EF `GameValues.Get` returns 0 for any unknown `game.` name (EF `src/Game/GameBridge.cs`), so `game.start.X` reads 0 on an EF without E1, silently. ef-sim already passes any row `game` name through (`tools/EfSim/SimConfig.cs` checks only factions and save reads); E5 adds strict start checks.
- **Events touched** (`events.json`): `tainted` (wade fails → `dice(1, 8)` hurt, then `sick` unless `player.immune`); `sunken` (dive fails → `dice(1, 4)`, bleed on natural ≤ 3); `vent` (dash fails → `dice(1, 6)`, halved by consuming a `#water` item); `cooler`/`cooler2` → `take_stim` (`tested` turns naturals 1–3 into 5); `standoff` choices (`ambush`, `sneak` `mod: val.ergo`, `bribe`, `feed`, `smokes`, `talk_down`, `bait`, `smoke_slip`, `hand_back`).
- **Shared effects** (`rules.json`): `standoff` (starts the event, `describe_foes`, prompt, animal food hint); `meet_fight` (first strike `dice(1, 100) <= 15 + run.alarm * 2`, else standoff). Callers muster first, so `all_enemies` sees the group.
- **Areas** (`areas.json`): `sump_flood` calls `hazard` with `harder: 1`. `run.area_no`: Sump 1, Annex 2, Foundry 3, Commissary 4.
- **Sim:** 82 rows; explicit seeds (Sump careful 999, Foundry careful 1092, greedy 998/1091); 9 bots, 8 with `{ "when": "val.scene.standoff", "pick": ["feed", "smokes"] }`; `matched.py` requires every Annex row paired or excluded and compares the first N table/digest lines to reference files. Gate after patrols: +3.27 pp (bar +3.0), lint 0 errors 30 warnings (2611300231-patrol-areas-patch.md).
- **T1 (2611300305-trade-tools-keys-plan.md, executes first):** adds tags, choices (cooler `med_card` with `take_stim { tested: 2 }`, tainted `test_water`, vent `eng_card`, standoff `decoy` with `"mod": "val.ergo + 5"`, stranger `seeds`), kits `water`, `ranch`, `chem`, `fence`, `farm`, plus `chem-dust` (T1's `chem` + `dream_dust` ×2, base rows Sump careful 999 and Foundry careful 1092; orchestrator decision), and base rows without game pins. T1's `chem` itself carries no dose, deliberately. Step 0 reads the real names and row indices.

### Verified against the decompile (`all.cs`, game 0.46)

| Unknown / fact this plan relies on | Finding | Where |
|---|---|---|
| Scenario ids (Q8) | `apprentice`, `water_merchant`, `fence`, `rock_bottom`, `hydroponic_farmer`, `gunsmith`, `chemist` (`StartType.DRUG_DEALER`), `rancher`, `aquafarmer` (`CreatePending`, playable); `junker` and the rest `comingSoon` | `StartingScenario.Vanilla()` ~l.90981–90999 |
| How the id resolves | `ResolveId(startType, startScenarioId)`: the scenario id if set, else the vanilla scenario of that `StartType`; `MODDED` with no id → `""` | ~l.90910 |
| Network upgrade `state` values | `IsUnlocked()` ⇔ `state == 2`; `Unlock()` sets 2; buyable upgrades are created at `state = 1` | `NetworkUpgrade` ~l.94888–94925 |
| Trade upgrades are buyable mid-save | `WATER_TRADER` 300, `RETIRED_RANCHER` 750, `RETIRED_CHEMIST` 1000, all `state = 1`; each start sets its own to 2 | ~l.96359–96390; `HandleInitialItem` ~l.96709–96962 |
| Guide books exist and are start kit | `water_guide` (water merchant), `chemistry_guide` (chemist), `hydroponic_guide` (farmer); none for rancher, aquafarmer, fence, apprentice, rock bottom, gunsmith | `HandleInitialItem` |
| Mod-registered start | resolves to its own scenario id: reads 0 for every `game.start.<vanilla>`, so counts as no trade unless an add-on patches `val.trade_X` | `ResolveId` |

E1/E3 shape is per 2611300256-game-start-reads-plan.md: `game.start.ID` 1/0; `game.save.networkUpgrade.KEY` reads **1/0 owned** (not raw `state`), keys `WATER_TRADER`, `RETIRED_CHEMIST`, `RETIRED_RANCHER`, `RETIRED_FARMER`, `AQUACULTURE`, `RETIRED_GUNSMITH`; a row's `start.*` pin replaces the bridge's.

Verified in EF/NE source: the `random` bot picks among offered options only (`PackRun.Wander`), so a hidden choice draws nothing; `&&`/`||` stop early, so a dice term after a 0 trade term is never drawn; `if`/`cond` with a false `when` logs and draws nothing.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | values, `standoff`, `meet_fight` | 9 `trade_*` + 3 `eye_*` values; 2 shared effects; hooks in `standoff` and `meet_fight` |
| `ExpeditionFramework/events.json` | events | lines/edges in `tainted`, `sunken`, `vent`, `cooler`, `cooler2`, `take_stim`; `sneak` mod; new `dose` choice |
| `ExpeditionFramework/areas.json` | Sump set pieces | `sump_flood` line + harder |
| `Localization/{en,ja,zh}.csv` | text | 15 keys appended, same lines |
| `sim.json` | sim | bots +`dose`; kit `chem-guide`; tally; twin rows; `expect.offered` |
| `tools/matched.py` | gate tool | information block for twins (exit code untouched) |
| `docs/*.md`, `README.md` | docs | as Step 8 |

### Dependencies

- **Requires:** EF `2611300256-game-start-reads-plan.md` squash-closed on EF `main` (E1 + E5; E3 if it shipped) and an ef-sim built from that `main`. 2611300305-trade-tools-keys-plan.md squash-closed on NE `master`, with `chem-dust` and its two base rows. Patrol change on `master` (done: bf11eac).
- **Blocks:** 2611300304-trade-eye-other-six-plan.md; then 2611300304-trade-deal-plan.md (T3; order phase 1 → phase 2 → T3), which reads `val.trade_X` and reuses `chem-dust`.

### Constraints

- No reflection; no C#. Every `game.` read is EF's compiled table.
- Identity gate: no pre-existing row or digest may move. Each new term sits after a trade term that is 0 in those rows, or replaces a constant with an expression that equals it there.
- Text: en/ja/zh native, terse, second person, "people, not monsters"; placeholders identical; quote any value with leading/trailing spaces.
- Source hygiene: JSON comments state present behavior and rationale; no projex names, no plan labels.
- New sim rows appended at the end; Sump and Foundry only.

### Assumptions (check in Step 0)

- A1 E1 landed with the id list above; lint warns nothing for the nine ids. E3 landed (else Step 1 drops the upgrade terms and Step 6 drops the upgrade row).
- A2 T1's kits for the three trades exist (`water`, `ranch`, `chem`, `chem-dust`) and none carries `water_guide`, `chemistry_guide`, `hydroponic_guide` (else that kit's base rows would read the trade as 1 and move). `chem` carries no `#dream_dust`/`#painkiller`; `chem-dust` carries 2 `dream_dust`. If T1 instead put the dust in `chem` and has no `chem-dust`, use `chem` wherever `chem-dust` is named below and say so in the log.
- A3 T1 kept `tainted`/`sunken`/`vent`/`cooler` choice and effect ids (`wade`, `dive`, `dash`, `stim`, `take_stim`, `decoy`); edits below anchor on ids and effect shapes, not line numbers.
- A4 Shared-effect params accept expressions (`"comeback": "arg.comeback"`, `"tier": "min(…)"` are precedents).
- A5 A guide book can be carried at night (`carried()` counts it in the bag). Not played in game; self-test by hand (docs/self-tests.md) if wanted.

### Impact Analysis

- **Direct:** the files above.
- **Adjacent:** T1's new choices in the same events (kept); bots' shared standoff rule (one id added); `docs/balance.md` tables (new section only).
- **Downstream:** T3 reads `val.trade_X` for its premium; phase 2 extends `eye_unjumped`, `eye_sneak`, `trade_eye_standoff`, `trade_eye_unjumped`; add-ons may patch `values.trade_X` (`docs/extending.md`).

---

## Implementation

### Overview

Values first, then one trade per step (water merchant, chemist, rancher), then text, sim, identity + measurement, docs. Commit per step on the ephemeral branch.

### Step 0: Bind and reference run

**Objective:** base for C5–C8; A1–A3.
**Confidence:** High
**Depends on:** None

1. Worktree `projex/2611300304-trade-eye-first-three` from latest `master` (`projex-worktree`); record `<work-root>`.
2. ef-sim from EF `main` with E1 (git archive export to scratch or the EF checkout; record SHA). `lint <work-root>` → `base-lint.txt` (W0 = warning count, sorted WARN lines); `run <work-root> --runs 4000 --digest --tally` → `base-run.txt`; `matched.py sim.json base-run.txt` → G0. Same for ButcherHunt `--with <work-root>` and EF samples (Showcase, Starter, SampleArea).
3. E3 present? `rg -n "networkUpgrade" <EF>/docs/game.md` non-empty → E3 = yes.
4. Record from `sim.json`: T1's kit names for water merchant / chemist / rancher, and the indices, areas, bot, seed, runs of every T1 base row using them (Sump and Foundry). Confirm A2: `rg -n "water_guide|chemistry_guide|hydroponic_guide" sim.json` empty; kit `chem-dust` exists with `dream_dust` count 2 and has base rows Sump careful 999 and Foundry careful 1092; `chem` has no dose item. Confirm T1's `decoy` choice has `"mod": "val.ergo + 5"`.
5. Write `ref-table.txt` / `ref-digest.txt` = the `ne_` and `digest runs[` lines of `base-run.txt`.

Scratch only in `.../scratchpad/trades-lockdown/ne-trade-eye/`.
**Verification:** V0. **If this fails:** E1 not on EF `main` or T1 not on NE `master` → status Blocked, stop.

### Step 1: Trade values

**Objective:** C1.
**Confidence:** High
**Depends on:** Step 0

**Files:** `ExpeditionFramework/rules.json` (`values`, appended after `melee_reach`)

```jsonc
// Before: "melee_reach": "run.rushing && item.reach >= 6 ? 1 : 0"
// After (add a comma, then):
    // A trade is what the save started as, the trade's network upgrade (the one that start is given, bought later by
    // anyone), or the trade's guide book carried tonight; the game itself counts a regular customer of a trade by start
    // or upgrade. Content reads only these values, never game.start or the upgrade, so an add-on can widen a trade by
    // patching one value (night_expeditions:values.trade_X) instead of every event. Named by the game's scenario id,
    // which a mod's own start uses too: a modded start reads 0 for all nine unless a pack patches one of these. Fence,
    // apprentice and rock bottom have no upgrade and no book; rancher, aquafarmer and gunsmith have no book.
    "trade_water_merchant": "game.start.water_merchant || game.save.networkUpgrade.WATER_TRADER || carried(water_guide) > 0",
    "trade_chemist": "game.start.chemist || game.save.networkUpgrade.RETIRED_CHEMIST || carried(chemistry_guide) > 0",
    "trade_rancher": "game.start.rancher || game.save.networkUpgrade.RETIRED_RANCHER",
    "trade_aquafarmer": "game.start.aquafarmer || game.save.networkUpgrade.AQUACULTURE",
    "trade_hydroponic_farmer": "game.start.hydroponic_farmer || game.save.networkUpgrade.RETIRED_FARMER || carried(hydroponic_guide) > 0",
    "trade_fence": "game.start.fence",
    "trade_apprentice": "game.start.apprentice",
    "trade_rock_bottom": "game.start.rock_bottom",
    "trade_gunsmith": "game.start.gunsmith || game.save.networkUpgrade.RETIRED_GUNSMITH",
    // What a trade knows, where two rooms read the same knowledge. eye_tainted: the rot gets in by the mouth, so a
    // failed wade burns but does not sicken. eye_unjumped: a group that never gets the first strike (meet_fight); a
    // boss is never in it. eye_sneak: the standoff sneak's bonus against ordinary animals. +3 rather than a second die:
    // the check's odds on the button show it, and it is the size of one die's edge near DC 10.
    "eye_tainted": "val.trade_water_merchant || val.trade_chemist",
    "eye_unjumped": "val.trade_rancher && !any_enemy(target.#boss) && all_enemies(target.#animal)",
    "eye_sneak": "val.trade_rancher && !any_enemy(target.#boss) && all_enemies(target.#animal) ? 3 : 0"
```

E3 absent (Step 0.3 = no): drop every `|| game.save.networkUpgrade.…` term and the comment's upgrade clause; note it in the log.

**Rationale:** one definition per trade (Q1 wide). Scenario ids (Q8) match E1 and modded starts. All nine defined now so T3 and phase 2 need no edit here.
**Verification:** V1, V2. **If this fails:** lint problem on a save key → E3 key list differs; use only listed keys.

### Step 2: Water merchant

**Objective:** C2.
**Confidence:** High
**Depends on:** Step 1

**Files:** `events.json` (`tainted`, `sunken`, `vent`), `areas.json` (`sump_flood`)

Every eye line is `{ "say": { "text": K, "tone": "hint" } }` followed by `{ "add": { "var": "run.eye_reads", "value": 1 } }`; written below as `EYE(K)`.

1. `tainted.enter`, appended after the `ne_hint_water` hint:
   `{ "if": { "when": "val.trade_water_merchant", "then": [ EYE(ne_eye_water_tainted) ] } }`
   `{ "if": { "when": "val.trade_chemist && !val.trade_water_merchant", "then": [ EYE(ne_eye_chem_tainted) ] } }` (chemist line; Step 3 owns its text)
2. `tainted` `wade` failure, inside the existing `cond`:
   ```jsonc
   // Before: [ { "when": "player.immune", ... }, { "do": [ sick status, ne_event_tainted_sick ] } ]
   // After:  [ { "when": "player.immune", ... },
   //           { "when": "val.eye_tainted", "do": [ { "say": { "text": "ne_eye_tainted_safe", "tone": "good" } } ] },
   //           { "do": [ sick status, ne_event_tainted_sick ] } ]
   ```
3. `sunken.enter`, appended: `{ "if": { "when": "val.trade_water_merchant", "then": [ EYE(ne_eye_water_sunken) ] } }`. `dive` failure: `"when": "run.natural <= 3 && player.hp > 0"` → `"when": "run.natural <= 3 && player.hp > 0 && !val.trade_water_merchant"`.
4. `vent.enter`, appended: `{ "if": { "when": "val.trade_water_merchant", "then": [ EYE(ne_eye_water_vent) ] } }`. `dash` failure: wrap the existing `pick_item` in a `cond`:
   ```jsonc
   { "cond": [
     { "when": "val.trade_water_merchant", "do": [
       { "set": { "var": "run.harm", "value": "(run.harm + 1) / 2" } },
       { "say": { "text": "ne_eye_water_vent_dash", "args": ["run.harm"], "tone": "bad" } }
     ] },
     { "do": [ /* the existing pick_item, unchanged */ ] }
   ] }
   ```
   (before `{ "hurt": "run.harm" }`, which stays).
5. `areas.json` `sump_flood`, inside the last `cond` branch: before the `hazard`, `{ "if": { "when": "val.trade_water_merchant", "then": [ EYE(ne_eye_water_flood) ] } }`; `{ "hazard": { "harder": 1 } }` → `{ "hazard": { "harder": "val.trade_water_merchant ? 0 : 1" } }`. Comment line above: the water merchant hears a headgate before it goes, so the flood is a plain hazard for him.

**Rationale:** "the bad tier is gone" without margin tiers = the consequence on top of the hurt (sickness, bleed) is removed, the hurt stays; the vent's water use is free for him; the flood is the area's usual hazard. Each edge is hazard hurt, not combat.
**Verification:** V1, V3, V6. **If this fails:** revert the step's commit.

### Step 3: Chemist

**Objective:** C3.
**Confidence:** Medium (withdrawal chance is a tuning number: Step 7)
**Depends on:** Step 1

**Files:** `events.json` (`take_stim`, `cooler`, `cooler2`, `standoff`), `rules.json` (`standoff`, new `trade_eye_standoff`)

1. `take_stim.params`: `{ "tested": 0, "second": 0 }` → `{ "tested": 0, "second": 0, "knows": 0 }`. `run.stim` value: `arg.tested && run.natural <= 3 ? 5 : run.natural` → `(arg.tested || arg.knows) && run.natural <= 3 ? 5 : run.natural`. After the existing `tested` line's `if`, add `{ "if": { "when": "!arg.tested && arg.knows && run.natural <= 3", "then": [ { "say": { "text": "ne_eye_chem_cooler_sorted", "tone": "good" } } ] } }`.
2. `cooler.enter`, appended: `{ "if": { "when": "val.trade_chemist", "then": [ EYE(ne_eye_chem_cooler) ] } }`. `cooler` `stim`: `{ "take_stim": {} }` → `{ "take_stim": { "knows": "val.trade_chemist" } }`. `cooler` `test`: `{ "take_stim": { "tested": 1, "knows": "val.trade_chemist" } }`. `cooler2` `stim`: `{ "take_stim": { "second": 1, "knows": "val.trade_chemist" } }`. T1's `med_card` (`tested: 2`) is left as it is: `tested` already covers it.
   Info lines (UI only, not logged): on `cooler` `stim` and `cooler2` `stim`, the existing gamble line gets `"when": "!val.trade_chemist"` (`ne_event_cooler_stim_info`; `ne_event_cooler_stim2_info` keeps its `"tone": "bad"`), and each gains `{ "text": "ne_eye_chem_stim_info", "tone": "good", "when": "val.trade_chemist" }`: for a chemist the bad outcomes are gone, so "pray" / "double the crash" would mislead.
3. `rules.json` `standoff`: after `{ "set": { "var": "run.standoff_over", "value": 0 } }` add `{ "if": { "when": "val.trade_chemist", "then": [ { "set": { "var": "run.withdrawal", "value": 0 } } ] } }`; inside the `!run.standoff_over` branch, after the animal food hint `if`, add `{ "trade_eye_standoff": {} }`.
4. `rules.json` effects, new after `standoff`:
   ```jsonc
   // What a trade reads in the people or animals in front of it, after they are described. The chemist: among ordinary
   // people half the time one is hours past a dose, and a dose given sends them all off (dose, events.json). Not a
   // boss, an enforcer or Kade (#rival), who are there for a reason a dose does not answer, and whose meetings feed the
   // rival memory: a dose ending one would skip rival_outcome. Not the Commissary's guards (run.commissary): on duty,
   // on a job whose point is not being seen, where a guard taking dust from the intruder is not the people below. The
   // dice are drawn only for a chemist facing such a group, so nobody else's roll moves. Half, not every time: a
   // chemist with a pocket of dust would otherwise walk past every person below.
   "trade_eye_standoff": [
     { "if": { "when": "val.trade_chemist", "then": [
       { "set": { "var": "run.withdrawal", "value": "!run.commissary && !any_enemy(target.#boss || target.#enforcer || target.#rival) && all_enemies(target.#human) && dice(1, 100) <= 50" } },
       { "if": { "when": "run.withdrawal", "then": [ EYE(ne_eye_chem_withdrawal) ] } }
     ] } },
     { "if": { "when": "val.trade_rancher && val.eye_sneak > 0", "then": [ EYE(ne_eye_ranch_animals) ] } }
   ]
   ```
   (the second `if` is Step 4's; write both now.)
5. `events.json` `standoff.choices`, after `smokes`:
   ```jsonc
   {
     "id": "dose", "label": "ne_action_dose", "info": [ { "icon": "item" }, { "text": "ne_action_dose_info", "args": [ "item.name" ] } ], "group": "tactics",
     "when": "run.withdrawal",
     "uses": { "select": ["#dream_dust", "#painkiller"], "each": false, "consume": 1 },
     "do": [
       { "add": { "var": "run.ledger_debts", "value": 1 } },
       { "add": { "var": "run.rep_paid", "value": 1 } },
       { "add": { "var": "run.doses_given", "value": 1 } },
       { "say": { "text": "ne_dose_given", "args": ["item.name"], "tone": "good" } }
     ]
   },
   ```
   Comment above: a dose to someone in withdrawal is a payment, counted as smokes are (debts, paid standing); no roll, because the chemist chose the one who wants it.

**Rationale:** the doc's "the cooler never poisons" and "a dose is a sure bribe". `knows` is a separate param so the scanner line (`item.name`) never prints without an item. The withdrawal state exists only for a chemist: for anyone else it is never rolled (identity). Kade and the Commissary guards are left out on purpose (comment above; orchestrator decision on the review's open question). Smokes still reach both, so the chemist loses nothing a gunsmith has.
**Verification:** V1, V3, V4, V6. **If this fails:** revert the step's commit.

### Step 4: Rancher

**Objective:** C4.
**Confidence:** Medium (removes first strikes: measured in Step 7)
**Depends on:** Step 3 (shares `trade_eye_standoff`)

**Files:** `rules.json` (`meet_fight`, new `trade_eye_unjumped`), `events.json` (`standoff` `sneak`)

1. `meet_fight` `cond`, new first branch:
   ```jsonc
   { "when": "val.eye_unjumped", "do": [ { "trade_eye_unjumped": {} }, { "standoff": { "comeback": "arg.comeback" } } ] },
   ```
   Comment: a group met in a room that a trade reads before it reads you never strikes first; checked before the dice, so for everyone else the first-strike roll is drawn exactly as before. A room-table ambush (a natural 1) and the warren set piece do not come through here and still open on their terms.
2. New effect after `meet_fight`: `"trade_eye_unjumped": [ { "if": { "when": "val.trade_rancher", "then": [ EYE(ne_eye_ranch_heard) ] } } ]` (phase 2 adds its trades' lines here).
3. `standoff` `sneak` check: `"mod": "val.ergo"` → `"mod": "val.ergo + val.eye_sneak"`. T1's `decoy` check: `"mod": "val.ergo + 5"` → `"mod": "val.ergo + 5 + val.eye_sneak"` (a rat let go is also a sneak past; the rancher knows where the pack will look).
4. The rancher's standoff line is already in `trade_eye_standoff` (Step 3).

**Rationale:** "never jumped by an animal" as the doc says, for the groups you meet (`meet_fight`), measured by the twin rows; the fallback is in Step 7. The sneak bonus stands in for "`bait` with advantage": in NE `bait` is the human-group trick and `feed` already never fails, so the rancher's knowledge goes where an animal standoff has a roll. The careful and greedy bots `feed` first and `ranch` carries 6 nutrifruit, so the twins mostly measure `eye_unjumped`; Step 8's balance text says so.
**Verification:** V1, V3, V6. **If this fails:** revert the step's commit.

### Step 5: Text

Do-Projex: Encouraged

**Objective:** C5.
**Confidence:** High (ja/zh are drafts; the user reviews)
**Depends on:** Steps 2–4

**Files:** `Localization/{en,ja,zh}.csv` — append a `# Trade eye` comment line and the 16 keys in this order at the end of each file, same line numbers in all three.

| Key | en | ja | zh |
|---|---|---|---|
| `ne_eye_water_tainted` | `Rustwater under a solvent sheen. You know the kind: it burns the skin, but if none of it gets in your mouth it won't make you sick.` | `錆水の上に溶剤の膜。この手の水は知っている。肌は焼けるが、口に入れさえしなければ腹は壊さない。` | `锈水上浮着一层溶剂膜。这种水你见得多了：沾上皮肤会烧，可只要别进嘴，就不会闹肚子。` |
| `ne_eye_chem_tainted` | `Solvent rot. You've cooked with worse: it gets in by the mouth, not the skin. Keep your mouth shut and it only burns.` | `溶剤の腐れだ。もっとひどいもので調合したこともある。入ってくるのは口からで、肌からじゃない。口を閉じていれば焼けるだけで済む。` | `溶剂腐水。你配药时碰过更糟的：它从嘴里进去，不是从皮肤。闭紧嘴，就只是烧一烧。` |
| `ne_eye_tainted_safe` | `You keep your mouth shut the whole way. It burns, and that is all it does.` | `最後まで口は固く閉じていた。焼けるように痛むが、それだけだ。` | `你一路紧闭着嘴。火辣辣地疼，但也仅此而已。` |
| `ne_eye_water_sunken` | `Still water, cold, no pull to it. You know how to come up out of a pit like this without opening yourself on the edge.` | `流れのない、冷たく淀んだ水だ。こういう穴から縁で体を切らずに上がる方法は心得ている。` | `水冷而死寂，没有暗流。从这种坑里上来时怎么不被坑沿划伤，你心里有数。` |
| `ne_eye_water_vent` | `That's water, not smoke: a cooling main venting clean. It scalds, it doesn't poison, and the drip line under it will soak a collar.` | `煙ではなく水だ。冷却管がきれいな蒸気を吐いている。火傷はしても毒はない。下の水滴の筋で襟を濡らせる。` | `那不是烟，是水汽：冷却总管在排干净的蒸汽。会烫伤，但没毒；底下那道滴水线能把衣领浸湿。` |
| `ne_eye_water_vent_dash` | `You soak your collar in the drip line and go. The steam still catches you: {0} health.` | `水滴の筋で襟を濡らしてから飛び込んだ。それでも蒸気に焼かれ、体力 {0} を失った。` | `你在滴水线下浸透衣领才冲过去。蒸汽还是燎到了你，折损了 {0} 点生命。` |
| `ne_eye_water_flood` | `You know the sound a headgate makes before it goes. You're on the high side of the bore before the water comes.` | `水門が抜ける前の音を知っている。水が来る前に、もう水路の高い側にいた。` | `闸门崩开前的声响你听得出来。水还没到，你已经站到了渠道高的那一侧。` |
| `ne_eye_chem_cooler` | `Half these ampoules are cut. Against the light you can see which: the clean ones are clear to the neck.` | `このアンプルの半分は混ぜ物入りだ。光に透かせば分かる。まともなものは首まで澄んでいる。` | `这些安瓿有一半掺了东西。对着光就看得出来：干净的一直清到瓶颈。` |
| `ne_eye_chem_cooler_sorted` | `You hold each one to the light and leave the cloudy ones in the foam.` | `一本ずつ光にかざし、濁ったものは緩衝材に残した。` | `你把药瓶一支支举到光下，浑浊的都留在了泡沫托里。` |
| `ne_eye_chem_stim_info` | `Hold them to the light and take a clean one` | `光にかざして、まともな一本を選ぶ` | `对着光挑一支干净的` |
| `ne_eye_chem_withdrawal` | `One of them keeps wiping his nose and can't keep his hands still. Hours past his last dose. He'd take one over a fight.` | `一人がしきりに鼻を拭い、手の震えが止まらない。最後に打ってから何時間も経っている。喧嘩より一服を選ぶだろう。` | `其中一个人不停擦鼻子，手抖个不停。离上一剂已经好几个钟头了。比起动手，他更想要一剂。` |
| `ne_action_dose` | `Offer a dose` | `一服を差し出す` | `递上一剂` |
| `ne_action_dose_info` | `{0}: the shaking one takes it, and they let you by` | `{0}：震えている男が受け取り、通してくれる` | `{0}：手抖的那个会收下，放你过去` |
| `ne_dose_given` | `You hold out the {0}. He takes it without a word; the others look at him, then at you, and step back.` | `{0}を差し出す。男は無言で受け取り、仲間は男を見て、こちらを見て、道を空けた。` | `你递出 {0}。他一声不吭地接过，其他人看看他，又看看你，退开了。` |
| `ne_eye_ranch_heard` | `You hear them before they hear you: claws on concrete, the sound a pack makes when it's feeding.` | `向こうが気づく前に聞こえた。コンクリートを掻く爪の音、群れが食事をしているときの音だ。` | `它们还没察觉，你先听见了：爪子刮着水泥，是兽群在进食的动静。` |
| `ne_eye_ranch_animals` | `You know animals. These are feeding, not hunting: keep low and downwind and they won't look up.` | `動物のことは分かる。こいつらは狩りではなく食事中だ。身を低くして風下を行けば顔も上げない。` | `你懂牲口。它们在进食，不是在捕猎：压低身子、走下风处，它们连头都不会抬。` |

Values containing commas are written as the files already write them (key, comma, rest of line); none has leading or trailing spaces.
**Verification:** V1, V5. **If this fails:** fix forward.

### Step 6: Sim rows, bots, tally

**Objective:** C7, and the guards behind C6.
**Confidence:** High
**Depends on:** Step 5

**Files:** `sim.json`, `tools/matched.py`

1. Bots: each of the 8 rules `{ "when": "val.scene.standoff", "pick": ["feed", "smokes"] }` → `["feed", "dose", "smokes"]` (a sure exit before a 75% one). No `first_except` change: `dose` is never offered where those rules matter for old rows.
2. `tally` += `"eye_reads", "doses_given"`. `expect.offered` += `"dose"`.
3. Kit `chem-guide`: T1's `chem-dust` kit's items plus `{ "id": "chemistry_guide" }`, same `credits` and `bag_space`. (T1 owns `chem-dust`; this plan does not define it. T3 reuses it.)
4. Rows appended at the end, in this order:
   - For every T1 base row (Sump or Foundry) whose kit is `water`, `ranch`, `chem` or `chem-dust`: a twin with the same `area`, `kit`, `bot`, `runs`, `seed` and `"game": { "start.water_merchant": 1 }` / `{ "start.rancher": 1 }` / `{ "start.chemist": 1 }` respectively. The plain `chem` twins measure the eye without a dose; the `chem-dust` twins (Sump careful 999, Foundry careful 1092) measure it with one.
   - If T1 has no Sump careful row for a kit, add base + twin pair yourself on seed 999 (`careful`), and say so in the log.
   - Guide row: `chem-guide`, the `chem-dust` Sump careful twin's area/bot/runs/seed, no `game`.
   - Upgrade row (E3 = yes only): the rancher Sump careful twin's kit/area/bot/runs/seed with `"game": { "save.networkUpgrade.RETIRED_RANCHER": 1 }` instead of the start pin.
5. `tools/matched.py`: `EYE_TWINS = [(base, twin), …]` (indices from 4), printed after the gate line as `trade eye twins (information)` with base clr/KO, twin clr/KO and the difference; never changes the exit code. If T1 already added an information-pairs mechanism, append the pairs there instead. No `PAIRS`/`EXCLUDED` change (no Annex row).

**Rationale:** twins on the base row's seed isolate the start; the guide and upgrade rows prove the other two inputs reach the same value.
**Verification:** V1, V4. **If this fails:** `sim.json` error (exit 2) → fix the key.

### Step 7: Identity and measurement

Verify-Projex: Encouraged

**Objective:** C6, C7, C8.
**Confidence:** High for identity, Medium for the band
**Depends on:** Step 6

1. `run <work-root> --runs 4000 --digest --tally` → `new-run.txt`; `matched.py sim.json new-run.txt ref-table.txt ref-digest.txt` → all reference rows identical, gate = G0, PASS. ButcherHunt and EF samples identical to base.
2. Read the twin table. Ceiling and floor (T2 adds to T1's, T3 adds after: the target is the cumulative one). Ceiling per area: Sump twins against SMG Sump careful (`runs[4]`), Foundry twins against `smg-5med` Foundry careful (`runs[8]`); "row 4" below means the area's ceiling row. Floor: handmade Sump careful (`runs[3]`).

| Measured | Action |
|---|---|
| Every twin KO ≥ its area's SMG careful KO and twin clear ≤ that row's clear | Keep |
| Rancher twin KO below row 4 | `eye_unjumped` → first strike at half chance instead of none: drop the new `meet_fight` branch, make the dice term `dice(1, 100) <= (15 + run.alarm * 2) / (val.trade_rancher && !any_enemy(target.#boss) && all_enemies(target.#animal) ? 2 : 1)` and move the `ne_eye_ranch_heard` line into the standoff hook; rerun once |
| Chemist twin KO below row 4 | Withdrawal 50 → 30; rerun once |
| Water merchant twin KO below row 4 | Keep (hazard hurt only); report: it means T1's kit, not T2, is carrying the night |
| Any twin above its base row's KO | Bug: an edge that hurts. Find it with `--runs 1` logs |
| Any twin clear above its area's SMG careful row with KO at or above it | Keep; report (a trade that clears more but survives no better than a gun is a T3/T4 question, not T2's) |
| Twins still far from handmade Sump careful (clear, KO) | Keep; report the gap (T3 and T4 follow) |
| Anything else | Keep; report |

3. Record the numbers for Step 8.

**If identity fails:** find the first differing digest row; rerun it `--runs 1` before/after; diff the logs. Something is drawn, logged or offered without a trade. No "noise". A row may not move.
**Verification:** V4, V6, V7, V8, V9.

### Step 8: Docs

Do-Projex: Encouraged

**Objective:** C9, C10.
**Confidence:** High
**Depends on:** Step 7

**Files and changes:**
- `docs/rules.md`: new `## Trades` after `## The peddler`: what a trade is (start, upgrade, book; which trades have which), and the table of what the three trades see and what it changes (the rancher: "never struck first by an animal group you meet in a room; a room ambush still jumps you"; the chemist: who never takes a dose and why); "the other six read their trade too" placeholder sentence only if phase 2 has not landed (present tense: list only what exists).
- `docs/balance.md`: new `## The trade eye`: twin table (base, twin, difference) with handmade, SMG and knife Sump careful and `smg-5med` Foundry careful beside it; the `chem` vs `chem-dust` twins (eye without and with a dose); a note that the bots `feed` first, so the rancher twin mostly measures the first strike, not the sneak; the band verdict; "rows 0–N and their digests unchanged".
- `docs/testing.md`: rows table entry for the new rows (seeds, what each proves), `chem-guide`, tally `eye_reads`/`doses_given`, `EYE_TWINS`.
- `docs/extending.md`: new `## Trades`: `val.night_expeditions.trade_X` to read; `{ "target": "night_expeditions:values.trade_chemist", "replace": "…" }` to widen; a modded start sets its own; `eye_*` values and the two shared effects as the hook points.
- `docs/reputation.md` and `docs/ledger.md`: `dose` counts as paid (`rep_paid`) and a debt, as smokes do.
- `README.md`: one feature line; install line: an Expedition Framework with `game.start` (see its changelog) or later.

Then release builds and checks (V9–V11), one commit.
**Verification:** V10, V11. **If this fails:** fix forward.

---

## Verification Plan

### Deterministic Suite

`$sim` = ef-sim from EF `main` with E1 (Step 0); `<S>` = scratch folder; run from the EF checkout unless noted; UTF-8 outputs.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | Step 0's commands | files written; W0, G0, E3 flag, T1 rows recorded; `matched.py` exit 0 | no reference |
| V1 | C1–C5 | `$sim lint <work-root>` → `<S>/lint.txt`; diff sorted `WARN` lines with `base-lint.txt` | `0 error(s)`; WARN lines identical | syntax, keys, parity, bad reads |
| V2 | C1 | `git -C <work-root> grep -n -e "game\.start\." -e "networkUpgrade" -- ExpeditionFramework` | hits only in `rules.json` `trade_*` lines (9 / 6 with E3) | a read outside the values |
| V3 | C2–C4 | `git -C <work-root> grep -c -e "val\.trade_" -e "val\.eye_" -- ExpeditionFramework/events.json ExpeditionFramework/rules.json ExpeditionFramework/areas.json` | events.json ≥ 11, rules.json ≥ 6, areas.json 2 | an edge missing |
| V4 | C6, C7 | `$sim run <work-root> --runs 4000 --digest --tally` → `<S>/new-run.txt`; `python <work-root>/tools/matched.py <work-root>/sim.json <S>/new-run.txt <S>/ref-table.txt <S>/ref-digest.txt` | `all checks passed` (offered includes `dose`); `existing table rows identical: N/N`, `existing digest lines identical: N/N`; gate = G0 PASS; exit 0 | an old row moving |
| V5 | C5 | python over the 3 CSVs: equal line counts; the 16 keys on the same line numbers in all three; `{0}` sets equal per key; no value with leading/trailing space unquoted | all true | parity, placeholders |
| V6 | C7 | tally block of `new-run.txt`: `eye_reads` per row | 0 for rows `0..N-1`; > 0 for every new row; `doses_given` > 0 in both `chem-dust` twins and the guide row, 0 in every other row (plain `chem` twins included) | an edge firing for nobody or everybody; a dose without stock |
| V7 | C7 | table lines of the guide row and the `chem-dust` Sump careful twin; the upgrade row and the rancher Sump careful twin | cleared, KO and runs identical per pair | a value input not wired |
| V8 | C6 | ButcherHunt: `$sim lint ../ButcherHunt --with <work-root>`; `$sim run ../ButcherHunt --with <work-root> --digest` vs base; EF samples `lint --strict` + `run --digest` vs base | byte-identical | add-on or sample moved |
| V9 | C8 | `matched.py` output has `trade eye twins (information)` with one line per twin | present | info block missing |
| V10 | C9 | `git -C <work-root> grep -n "## Trades" -- docs/rules.md docs/extending.md`; `git -C <work-root> grep -n "## The trade eye" -- docs/balance.md`; `git -C <work-root> grep -n "game.start" -- README.md`; `git -C <work-root> grep -c "dose" -- docs/reputation.md docs/ledger.md docs/testing.md` | each found; counts ≥ 1 | missing docs |
| V11 | C10 | EF `dotnet run -c Release --project tests/Sim` (no EF change; the brief's per-step check); `python tools/rumour_keys.py`; `python tools/zoh_members.py <ZF checkout>` (NE root); `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<G>/Probably Stolen_Data/Managed/ -p:ZohApi=<G>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<G>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<S>/ne-install/` and with `-p:SelfTests=true -p:InstallDir=<S>/ne-install-st/`; EF `dotnet build -c Release` plain / `-p:SelfTests=true` / `-p:DevTools=true` with scratch `-p:InstallDir`; `dotnet run --project ZohFramework/tests/ScanCheck -- <install> <G>/Probably Stolen_Data/Managed` per install | `tests/Sim` all checks passed; exit 0; 0 errors; `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none` | packaging, capability |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| Lines read as NE: terse, second person, people not monsters; ja/zh native | C5 | voice |
| Band verdict (Step 7 table) applied as written | C8 | a reading of numbers against a stated rule |
| In-game: a chemist save shows the cooler line and `dose`; a gunsmith save shows none | C3 | needs the game; by-hand only, not required to close |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1, V2 | values load; reads only in values |
| C2–C4 | V1, V3, V6 | edges present and firing only in twin rows |
| C5 | V1, V5, judgment | parity, voice |
| C6 | V4, V8 | identity |
| C7 | V4, V6, V7 | twins fire; inputs wired |
| C8 | V9, judgment | numbers and verdict |
| C9 | V10 | docs |
| C10 | V11 | builds, ScanCheck, tools |

---

## Rollback Plan

1. `projex-abandon` the ephemeral branch with `--worktree`; nothing reaches `master`.
2. After a merge: `git revert` the squash commit. T3 or phase 2 executed on top must be reverted first (they read `val.trade_X`).

---

## Notes

### Plug-in points for Ready plans (do not execute them)

- **Margin tiers** (2611291759-margin-tiers-plan.md): when it lands, the water merchant's tainted/sunken edges become "the `bad` tier is gone" on the wade and dive; `val.eye_tainted` and the `!val.trade_water_merchant` bleed guard are where it plugs in.
- **`adv`** (EF check-tiers-advantage): `val.eye_sneak` (+3) becomes `adv` on the sneak; the rancher fallback (half first strikes) becomes `adv` on the first-strike roll.
- **`next.*`** (EF room-traits-ahead, NE tight-rooms): not used by phase 1; phase 2's farmer "a room ahead" plugs in there.

### Split verdict

`Split recommended — 2 child plans`: this plan (values + three trades, Q5 phase 1) and 2611300304-trade-eye-other-six-plan.md (six trades). This plan's own heuristic trips (9 steps) but its steps are coupled: one value set, one identity run, one twin table.

### Risks

- T1 changes the same events: anchors are ids and effect shapes (A3); Step 0 re-reads.
- The chemist line can fire in a standoff `stranger_returns` closes: harmless (no `dose` without the event open).
- `carried(<guide>)` in a map-time `when` (T5 later) may read 0: T5 should read `game.start`-only terms there or verify.
- The gate's headroom is ~0.27 pp: identity, not tolerance, is the rule.

### Decisions taken on defaults (user may overturn)

- Q1 wide (start, upgrade, book); Q5 order; Q8 scenario ids for value names (`trade_water_merchant`, not `trade_water`).
- "Never jumped by an animal" kept as the doc says, for groups met in a room, with a measured fallback.
- Rancher's "bait with advantage" → sneak and `decoy` +3 vs ordinary animals (NE's `bait` is for people; `feed` never fails). Orchestrator decision: `decoy` included.
- Chemist withdrawal at 50% of ordinary human groups, excluding bosses, enforcers, Kade and the Commissary's guards (orchestrator decision); dose = dream dust or painkiller.
- Dose stock: T1 owns `chem-dust` (orchestrator decision); this plan twins it and builds `chem-guide` on it.

### Open Questions

- [ ] none

---

## Revision Log

- **2026-11-30 — 2611300320-trade-eye-review.md (Revise) + orchestrator decisions.**
  - M1: no T1 chemist kit carried a dose, so `dose` could never be offered. T1 now adds `chem-dust` (`chem` + `dream_dust` ×2; base rows Sump careful 999, Foundry careful 1092). This plan twins those rows with `start.chemist`, builds `chem-guide` on `chem-dust`, compares the guide row with the `chem-dust` Sump twin (V7), and keeps the plain `chem` twins. Step 0 confirms the kit. C7 and V6 now expect `doses_given` only in `chem-dust` rows. A2, Current State, Dependencies updated; T1 named by filename (2611300305-trade-tools-keys-plan.md).
  - L1: the withdrawal read leaves out Kade (`#rival`) and the Commissary guards (`run.commissary`), and the comment says why.
  - L2: the rancher's edge is worded as "a group you meet" in the `meet_fight` comment, the Summary and the `docs/rules.md` instruction. A room-table ambush still jumps.
  - L3: the cooler/cooler2 `stim` gamble info lines are hidden for a chemist, and `ne_eye_chem_stim_info` is added (16 keys).
  - L4: `val.eye_sneak` is added to T1's `decoy` mod. Balance docs note that the bots `feed` first.
  - L5: Step 7 gets a ceiling per area (`runs[4]` Sump, `runs[8]` Foundry), a "clears more, KO fine" row and an "anything else" row.
  - L6: EF `tests/Sim` added to V11.
  - L7: `ne_dose_ok` renamed to `ne_dose_given`.
  - Blocks: phase 2, then T3 (order phase 1 → phase 2 → T3).
