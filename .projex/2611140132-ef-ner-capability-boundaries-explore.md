# EF + NER: Capability Boundaries

> **Status:** Complete (Done)
> **Author:** Claude Opus 5.5 (explore step)
> **Type:** Domain
> **Parent:** Orchestrator
> **Related Projex:** 2611140152-ef-ner-next-steps-proposal.md (follow-up proposal) | 2611140112-loot-and-progression-proposal.md (closed, Rejected) | 2611131842-non-lethal-takedowns-proposal.md | 2611122348-night-reputation-proposal.md | 2611132234-night-reputation-reads-plan.md | 2611122249-night-ledger-sprint.md | EF: 2611120227-persistence-game-integration-expansion-explore.md | 2611120227-runtime-hooks-expr-expansion-explore.md | 2611120229-ui-presentation-expansion-explore.md | 2611120231-authoring-tooling-sim-testing-expansion-explore.md | 2611120231-pack-schema-loader-expansion-explore.md

---

## Summary

EF is a mature, data-first, **linear-night** engine. A pack can express almost any branching *scene* inside one run (rooms, events, fights, checks, items, trade), plus cross-night state as **ints and text** (`memory.*`), six game factions, day/clears/luck/wounds reads and the night log. Its hard edges are not breadth but **expressiveness and observability**:

1. **Authoring language edges** — shared effects take numbers only and return nothing; no event/room-scoped vars; no damage context into hooks; 11 fixed hooks; statuses don't stack; `extends` is shallow. NER pays for these with 89 `run.*` globals, number-encoded enums, a 5× duplicated reputation block and a 3× copied ledger chain.
2. **Run shape** — layout fixed at run start, one line of rooms, rewards land only on the ground, intel cards are text-only and per-area.
3. **Testing edges** — ef-sim rolls no intel, `bridge` (rep, day) is file-wide not per row, bots can't read memory, item ids can't be linted. NER's reputation reads, map cards and week rollover are therefore verified only on uncommitted scratch copies.
4. **Game ceiling** — the game has no weather, clock, needs, XP or player bleeding. It *does* have much EF leaves unread: police heat (`secData`), faction perks and thresholds, item value/stolen/contraband/durability, home stash, station events (crackdown/blackout), addictions, store requests, an afterhour numeric modifier channel, and a dumpable item-id registry.

NER uses EF near its ceiling for state and presentation (ledger, rival, reputation reads, takedowns) and well under its ceiling for content variety: 3 areas × 1 linear shape (entrance → N `floor` → `final`), 3 rooms total, 23 enemies, 19 events. Balance is tight and documented; the human wants it kept.

**Guiding Questions:**
1. What can EF express today — data, C#, tooling — and where does it stop?
2. What does NER do with it, and where did it hit EF's edges (workarounds, scratch-copy tests, deferred ideas)?
3. Which boundaries are EF's own (fixable) vs. the game's (decomp ceiling) vs. tooling (ef-sim / lint)?
4. What directions are open for a follow-up proposal, given the human's recorded taste?

**Scope:** In: EF `docs/`, `src/`, `tools/EfSim`; NER data, text, `sim.json`, README; prior projex in both repos; the game's decompiled assembly. Out: proposing changes (next step); building NER's csproj; editing the stale imagine/eval docs.

---

## Context

**Why Now:** Human asked for a map of what EF and NER can and can't do, as the base for an addition/improvement/refinement proposal.

**Current State:** EF docs split into `docs/` (2026-11-14, `05f6eb4`). NER at 0.1.0 + ledger, rival, reputation (stages 1–3), non-lethal takedowns (`eba08d5`). README line 7 still says "It has not been played in the game", but the human has played several expeditions (orchestrator facts) — README is stale on that line.

**Stakeholders:** Human (pack author + player) | proposal step that follows.

**Human taste on record:** protect today's balance | no permanent loot boost after clears (economy inflation) | stranger at high lower-level standing gives only a hint | no detection by localized item names.

---

## Investigation Targets

### Target: EF authoring surface (packs, sections, ids, templates, patches)
**Rationale:** The vocabulary a pack has; defines "can express".
**Status:** Done
**Findings:**
- 20 sections (`docs/packs.md` table): areas, rooms, events, encounters, enemies, intents, behaviors, statuses, kits, loot, carts, item_groups, item_stats, values, effects, interactions, templates, include, debug_kit, patch. Unknown section = problem.
- Ids pack-scoped (`pack:id`); framework's own = `expedition_framework:*`. Cross-pack use of any definition, text key, template, effect.
- `include` with `requires: [mod]` and `mod(id)` in expressions → soft compat with other mods, decided at load. EF itself ships `gunsmith.json` this way.
- `patch` (replace | remove | set | add on dotted paths; `pack:kind.*` wildcard). Atomic per pack: a pack whose patches break anything loses all patches. → Other packs can extend NER without NER changes (README's `non_lethal` tag recipe is the example).
- **Limits:** `extends` replaces whole keys — "there is no deep merge" (`docs/packs.md:163`). Shared-effect params are numbers only — "Parameters are numbers" (`docs/packs.md:140`); no return value. Patch paths are not list-aware beyond `add`/`remove` match. Values are expressions only (no tables / lookups).

---

### Target: EF run engine (flow, scenes, layout, hooks, events, scheduling)
**Rationale:** Shape of one night; what structures a run can take.
**Status:** Done
**Findings:**
- Run = `vars` → `player` → layout picked once → `run_start` → entrance/first room (`docs/run-flow.md`). Layout slots: room | tag | from | pool, with `count` (expr, rolled once) and `unique`. Room `when` checked at layout build only.
- Linear: `next_room`, `retreat` (depth −1), `leave` (any outcome name). No branching paths, no `insert_room`/`enter_room`, no room re-roll mid-run. Clear = left after `cleared` or `run.cleared > 0`.
- Scenes: `room`, `combat`, event scenes (custom names), `over`. Actions filtered by scene, `once` (per room), `targets`, `uses`, `when`.
- Events: started by effects (id|tag|from|pool|scheduled). `stay`, `end_event`. One open event at a time; no queue — a second event replaces the first.
- Scheduling: one event per future depth; `schedule` with `intel` places today's picks at random depths.
- **Hooks fixed at 11** (`src/Core/ExpeditionRun.cs:188-189`): run_start, room_enter, combat_start, turn_start, turn_end, combat_end, damaged, defeated, knocked_out, after_action, run_end. No room_exit, status_expired, item_found, event_start/end, ally_defeated. Data can `emit` custom hooks but only C# can declare them (`AddHook`).
- Run vars: global per run; engine-kept vars read-only. No event- or room-scoped vars.

---

### Target: EF combat model
**Rationale:** Most of NER's play time is fights.
**Status:** Done
**Findings:**
- Encounters (tag/weight/when) → enemies (stats exprs, behavior, opening, drops, texts, interactions, on). Engine reads only hp, max_hp, armor; all else is pack meaning.
- Intents (label, tell, do, next, interruptible) + weighted behaviors (nested). Statuses: turns | rooms | stats | forced intent | interactions | on. Re-applying resets length; **no stacks, no on_apply/on_expire**.
- `muster`/`engage` (standoffs), `spawn` (combat only, else `else`), `remove` (last enemy removed = win), `defeat`, `focus`, `pick_enemy`, `for_each`, roles (`cast` persists a person through the run), lists.
- `damage` decision interceptable only in C#; **no damage type/source context reaches `defeated`/`damaged` data hooks** beyond self/target. NER's soft-hit flag (`run.soft`) exists because of this.
- No allies/companions; no revive/become; enemies don't persist across runs except via memory-driven re-casting (NER's Kade).

---

### Target: EF items, loot, trade (game-item boundary)
**Rationale:** Items are the game's; where EF can read/write them bounds rewards and gear-driven design.
**Status:** Done
**Findings:**
- Read: carried items only (bag + 2 hand slots + ground count). Weapons per item; others per stack. Tags: weapon, firearm|melee, in_hand, has_rounds, ammo (+kind), group tags, `item_stats` tags. Gun stats (firepower, accuracy, recoil, ergonomics, reliability, suppressed, capacity). Plus `item.name`, `item.id`. Everything else must be authored in `item_stats` (whole numbers).
- **Not read** (game has it, per decomp — see Game ceiling): value/price, stolen, contraband, durability, home stash.
- Write: `give_item`, `give_loot` (pack tables, nested, `table` = game's own tables), **always onto the ground window** (`src/Game/GameBridge.cs:65-75`). `credits`, `lose_items` (flat or per-cell), `lose_found`, `take_back`, `clear_ground`, `equip`, `consume`, `reload` (rounds model). Run-written item props (`item.loaded`) last only the run.
- Trade: carts (budget, stocked from loot), game's own counters UI driven by a synthetic LOWER_LEVEL client (`src/Game/TradeCounter.cs`); `take_cart` for robbery. Cart doesn't persist between nights; no faction per trader.
- **Item ids unchecked**: lint/sim can't verify (`docs/items.md` "Item ids"). Per decomp (subagent finding, not verified in game): an unknown id makes `DirectoryMaster.Item` return a dummy empty item rather than null, so EF's null guard at `GameBridge.cs:69` never fires and the player may get a blank item rather than nothing — contradicts docs' "gives nothing". A registry exists (`DirectoryMaster.GetIdentifierList<GameItem>()`, `Has<GameItem>(id)`, `PreBuiltItemHelper.preBuiltItems`) that a dump tool or runtime guard could use.

---

### Target: EF persistence and the map (memory, game reads, reputation, intel, unlock)
**Rationale:** Cross-night systems (ledger, rival, reputation) live here.
**Status:** Done
**Findings:**
- `memory.NAME` (int) / `memory.$NAME` (text), per pack (keyed by manifest ID), stored via `ModHelper.SetModDataInt/SetModData` under the framework's mod id (`GameBridge.cs:271-274`); written immediately. Cross-pack read-only `memory.PACK.NAME`. Names fixed in data (no computed names, no arrays/maps). **Holds no items** (✓ prior finding).
- `game.*`: day, luck, roll_luck, wounds, maimed, clears, clears.AREA (same pack only, EF's own `ef_clears` counter), rep.F / rep_exact.F for 6 factions (hard-coded list). `ef_best_depth` counter is written (`ExpeditionLocation.cs:14`) but never readable.
- `reputation` effect through game's own code (perk/difficulty scaling; lower_level adds wild favor). Integer or hundredths.
- Map: area visible iff `unlocked_by` cleared (single area id) and not `hidden_when`. `hidden_when`/intel `when` read memory + game; `run.` = 0; **no inventory reads on the map** (✓ prior finding).
- Intel: per-area slots picking ids from an area pool, rolled once/day; card `effect` is text only. Run reads via `intel(id)`, `schedule {intel}`, `spawn/cast {intel}`. No pack-wide (cross-area) intel. Game's numeric afterhour modifier channel (`AfterhourEffect.modifierKey/Value`) unused (`IntelCards.cs` has no "modifier").

---

### Target: EF text, HUD, UI presentation
**Rationale:** What a pack can show the player.
**Status:** Done
**Findings:**
- Lines: key, args, variants, tone (7 fixed tones), cases, key templates (`{run.$pick}` etc., unlintable). Arg kinds incl. bars, item lists, role/list names, scheduled lists.
- HUD: custom rows/parts with `when`, `each_item`; enemy line + intent row. Actions: groups, info panel (lines, icons, bars, odds), confirm. Scrollable actions window exists.
- Labels/HUD drawn "without rolling" (dice = 1, first variant).
- **Limits:** tone can't be computed (NER repeats a HUD row 3× to switch tone, `areas.json:106-108`); no pack tones; no submenus; locked options can't be shown with a reason; art/ambience fixed per area; only game sound ids (game's `ModHelper.PlaySound(modId,key)` for pack sounds unused); no plural helper.

---

### Target: EF C# extension API
**Rationale:** Escape hatch; what data can't do, C# may.
**Status:** Done
**Findings:**
- `IExpeditionExtension.RegisterExpeditions`: AddEffect, AddCondition, AddHook, On(hook), Intercept(decision). Decisions: damage, heal, check, chance, status, loot, intent (+ custom via `run.Decide`). Full IRun (Flow, Combat, Inventory, Trade, Game, Reputation, Intel).
- C# can do everything built-ins do; memory only via data-compiled specs.
- NER ships no C# (`src/ModEntry.cs` empty IMod). Human's pattern so far: framework features land in EF, NER stays pure data. → Gaps NER feels are proposals for EF data features, not NER C#.

---

### Target: ef-sim and lint (tooling boundary)
**Rationale:** NER's balance and regressions are checked here; gaps force scratch-copy tests.
**Status:** Done
**Findings:**
- Run this session: `lint --strict` → 0 errors, 0 warnings (~2.6 s). `run --runs 2000` → all checks passed (~84 s); packing 6/6, loot 2/2, 64 `expect.offered` ids all offered. 20 WARN: bot rules never picked (flashbang, standoff reload, feed/smokes, final-room `wait`, `first_except counter`) → those options are offered but unplayed in balance rows.
- Verified limits:
  - **No intel in ef-sim** — no "intel" anywhere in `tools/EfSim/*.cs` ✓. `intel()` reads 0; NER's 3 rep cards + boss/rooms forecasts never exercised.
  - **`bridge` is top-level only** (`tools/EfSim/SimConfig.cs:103,174`) ✓ → rows can't seed rep or day. Every committed row plays at rep 0, day 0 → the ±50 reads, week rollover and budget reset (`kit.json:235-241`) are never run by committed tests.
  - Bots can't read `memory.` (`docs/testing.md`).
  - No game item list → item ids unchecked ✓.
  - No expectation on reputation deltas (requested in 2611130143-night-reputation-walkthrough.md).
- README drift: says "last six rows" are memory rows; there are 8 (baton greedy/finisher undocumented). Suggests `--runs 4000`, committed default 2000.

---

### Target: Game ceiling (GameBridge + decomp)
**Rationale:** Separates "EF hasn't exposed it" from "the game has no such thing".
**Status:** Done
**Findings:** (decomp line refs from subagent; safety = read-safe unless noted)
- **Game lacks** (true ceiling): weather | time of day / night length (a night is one outing) | player hunger/thirst/fatigue | player XP/skills | player bleeding/limb injuries | a general quest system.
- **Game has, EF doesn't expose:**
  - Police heat: `PlayerStore.secData` (crime types/amounts, evidence level, case officer, bribe tracker). Read safe; write risky (no helper found).
  - Faction depth: `StoreReputation.IsPerkUnlocked`, perk thresholds at ±20/40/60/80/100 per faction (e.g. security −100 = immediate arrest), faction strength/influence, `wildFavor` currency. Tourist/church faction constants exist but look dormant.
  - Station state: crackdown / blackout / power-shortage events (`storeEventManager.IsEventActive`), lockdown; game already blocks afterhours during crackdown.
  - Store/economy: rent, loan, garbage, power, vandalized, difficulty id; perks, starting scenario, network upgrades, appraiser rank, story flags.
  - Health extras: wound stability/freshness, addictions (nicotine/alcohol/narcotics/gambling), sentinel disease, liquid luck; luck is a writable int; no wound-heal API (nightly only).
  - Items: value/base price, stolen tag, contraband, durability (`DurabilityHelper`), home stash (`EmporiumEntry.GetAllOwnedItems(false)`), move-to-inventory.
  - Afterhour system: numeric event modifiers, visits/counters for *any* location (incl. vanilla), leave warning, `ReturnFromAfterhour`.
  - ModHelper extras: pack sounds, options toggles/sliders, network upgrades, paper documents (readable books), cross-mod messaging, loot table editing.
  - Store requests (`StoreRequest`: item, credit and reputation reward, faction, duration) — readable; injection plausible but generated daily (guess).
- **Item id registry** exists (see Items target).

---

### Target: NER content inventory
**Rationale:** What NER uses; size and shape of content.
**Status:** Done
**Findings:**

| Kind | Count | Notes |
|---|---|---|
| Areas | 3 | sump → annex → foundry (`unlocked_by` chain), all `extends: night_area` |
| Rooms | 3 | `entrance`, `floor`, `final`; variety comes from effects inside `enter_floor`/`enter_final` |
| Encounters | 16 | Sump 4, Annex 5, Foundry 7; depth-gated with `when: run.depth >= N` |
| Enemies | 23 | 9 bosses (3/area, cast from `bosses` pool at start), Kade, 3 NPCs, 10 foes |
| Events | 19 | standoff, surrender, subdued, stranger, peddler, patrol, slots, cooler/cooler2, … |
| Loot tables | 26 | supplies, arms, 20 drop tables, tier0–2, peddler kit; 1 cart |
| Shared effects / values | 56 / 20 | rules 41, combat 9, events 6 |
| Statuses / intents / behaviors | 8 / 12 / 10 | |
| Intel slots | 5 | boss, rooms, word_security, word_black, word_lower |
| Text | 913 lines | en + zh |

- Layout: `entrance` → `floor` × `run.floors` (Sump 4, Annex 5, Foundry 5) → `final` (boss, + guard at alarm ≥ 8). Every night in an area has the same shape; variety is per-room rolls.
- Balance (2000-run table, matches README within noise): Sump easy with SMG (~92% careful clear), Annex/Foundry 35–60%; handmade gun and knife in Annex ~5% clear.

---

### Target: NER systems and their EF workarounds
**Rationale:** Where NER bent around EF edges — the strongest signal of real gaps.
**Status:** Done
**Findings:** (ranked by gap strength; refs from subagent survey, spot-checked)
1. **Numbers-only shared-effect params, no return value.** Enums as ints: `rival_outcome` 1–4 (`rules.json:227-237`), `rival_shows` 8-case chain on `memory.rival_last` (`rules.json:266-275`), `enemy_attack` kind 0/1/2, `claimant` kind, `rep_last_area` 1/2/3. Return via global: `rep_settle` → `run.rep_out`. Globals as params: `run.dmg`, `run.harm`, `run.stun`.
2. **No damage context in hooks.** `run.soft` set/cleared around `damage` so `defeated` can tell a takedown from a kill (`combat.json:18-28`).
3. **Reputation settle block ×5** (`kit.json:242-280`, ~40 lines): per-faction `rep_settle` + sign branches; hand-rolled week (`game.day / 7 != memory.rep_week`), ±25% spread (`74 + dice(1, 51)`), clamps. Comment at `kit.json:269-271` admits an opposite-sign change "needs its own block, or it is dropped".
4. **No scoped vars.** 89 distinct `run.*` names; peddler resets 7 `run.peddler_*` on entry (`events.json:887-899`); `enter_room` resets 3.
5. **Intel can't be filtered per area** except via empty pools (`areas.json:81-84` comment, pools at 160/172/184); slots and schedule guards triplicated; manual random-depth scheduling because "schedule with intel would overwrite a rooms pick" (`kit.json:162-166`).
6. **Reputation bands hard-coded** — 17 inline `game.rep.X >= 50 / <= -50` reads in events.json, 3 in areas.json (NER could use `values`; partly NER under-use).
7. **Ledger priority chain ×3** (`rules.json:324-358`): no reusable case list.
8. Smaller: no event queue (subdued waits on surrender); `cooler2` exists only to chain a repeat; tone-switch HUD rows duplicated; role existence tested by `role.X.max_hp > 0`; Kade kept off `enforcer` tag to dodge hooks (tags as hook routing); boss weak-point interaction inlined 8× and 23 enemies without `extends` (NER under-using EF `use`/templates — not an EF gap).

---

### Target: Prior projex (ideas considered, rejected, deferred)
**Rationale:** Avoid re-proposing rejected directions; find deferred ones.
**Status:** Done
**Findings:**
- **Rejected:** permanent loot/haul boost after clears, deep-stock tier3, boss first-defeat bounties, peddler deep stock, commissions/keycard rooms, items carried in memory (2611140112-loot-and-progression-proposal.md); per-kill reputation, NER-own faction meters, tourist/church factions (2611122348-night-reputation-proposal.md); name-based non-lethal detection, ledger-only takedowns ("mercy auto-farmed by picking a tazer"), per-takedown rep, KO'd foes rejoining (2611131842-non-lethal-takedowns-proposal.md). Raising every area's tier: "shifts the early economy the human approved".
- **Deferred / open (NER):** opposite-side rep cards (security high, black market low, lower level low) and faction keep-away variant; `hear_out` cost/mercy design call unanswered; in-game check of intel `when` on `game.rep.*` and rep scaling; sim expectation on rep deltas; Foundry rep mapping reversible "if a spare/parley path exists later"; no sim row for loss/flee clears or soft-boss path; fists/gun-butt bot; comeback line for stripped person; "route Kade kill/rep hooks through `rival_outcome`".
- **Open (EF explores, unbuilt):** runtime R1–R12 (data interceptors, status lifecycle/stacks, more hooks, insert_room, relative timers, revive/become, `%`/`abs`/`rand`, JSON-declared hooks, per-fight cooldowns, damage types, companions); schema E3 deep extends, E4 typed params, E5 weighted pools, E7 slot `when`, E11 loot counts, E12 `unlocked_by` list/condition, E13 framework version; persistence E2 rest (`best_depth`, cash), E4 save migration, E5 wound heal / give into bag, E7 item value, E8 trader faction / persistent cart, E10 pack-wide intel; UI P-2…P-14; tooling C coverage report, E failure replay, G balance golden file, H item-id catalog, I in-game debug, K JSON schema.
- **Stale seeds** (NER imagine/eval, 2611120214-*, 2611120240-*): new destinations (Reservoir, Cold Store, Archive…), Tonight Cards / run conditions, new foe roles (Sapper, Spotter, Medic…), two-phase bosses, boss parley, companions, found stories, ~15 events. Their "needs C#" / "nothing persists" premises are now false for many; trophy/Fence carry-over collides with the loot rejection.

---

### Target (revisit): Rejected-direction collision check
**Rationale:** Added in revisit — the proposal must not route around the loot rejection by another name.
**Status:** Done
**Findings:** Anything that converts clears/memory into *more or better items or credits over time* reads as the rejected loot boost (boss bounties, tier unlocks, trophy fences). Directions that change *which* outcomes happen or *what the player sees/knows* (scenes, reads, foes, tests, authoring ergonomics) don't collide. Directions that add *risk/cost* (heat, crackdown, wound pressure) also don't collide but touch balance and need sim rows.

---

## Patterns & History

**Patterns Found:**
- **Data-first, C# as peer:** every built-in is written against the public API; NER proves a large pack needs zero C#. Gaps become pressure on EF's data vocabulary.
- **Globals as plumbing:** run vars stand in for params, returns, scopes, damage context and enums — the single most repeated workaround.
- **Linear sameness:** areas differ by numbers and tables, not shape; every night is entrance → floors → boss.
- **Verification by scratch copy:** whenever a feature reads game state ef-sim can't vary per row (rep, day, intel), NER verified it once by hand and committed nothing repeatable.
- **Read-only window on the game:** EF reads ~10 game facts and writes items/credits/wounds/rep/night log. The game holds much more (heat, perks, item value, station events) that EF hasn't surfaced.

**Evolution:** EF: initial → Phase 1 hardening → ef-sim (lint/sim/bots/bridge) → pack memory (+cross-pack, map reads) → reputation/game reads → action-row UI → docs split. NER: 0.1.0 parity port → ledger → rival → reputation (settle, then reads) → non-lethal takedowns → loot proposal rejected. Each NER feature arrived with EF features it needed; EF growth has been NER-driven.

---

## Findings

### Discoveries
1. **Shared-effect typing is the top authoring gap:** number-only params + no return → enum ints, `run.rep_out`, 5× rep block, 3× ledger chain.
2. **Hooks lack context:** no damage type/source in `defeated`; 11 fixed hooks; no event/room scopes.
3. **ef-sim can't vary game state per row and never rolls intel** — NER's newest features (rep reads, map cards, week rollover) have no committed regression test.
4. **Item-id typos may give a blank item, not nothing** (decomp: dummy item from `DirectoryMaster.Item`; EF null guard ineffective). Docs claim "gives nothing". Needs in-game confirmation; registry for linting exists.
5. **Run shape is the content ceiling NER feels most:** fixed linear layout, one room shape per area, no mid-run insert, no branching.
6. **Game has unused systems** that fit "night consequences" without loot inflation: police heat/evidence, faction perk thresholds, station crackdown/blackout events, item stolen/contraband/value, wound detail, afterhour numeric modifiers.
7. **Hard ceiling:** no weather, clock, needs, XP, player bleeding in the game — any such feature must be pack-simulated in memory.
8. **Stale docs:** NER README line 7 ("not played in the game") and memory-row count; EF items doc on bad ids.

### Mental Model
Three layers, each with its own boundary:
- **Game** (fixed): items, credits, wounds, factions, night log, afterhour locations; plus unexposed heat/perks/station/item-value systems.
- **EF** (changeable): bridge reads a narrow slice of the game; engine runs a linear scene machine with int/text state; data vocabulary is broad but weakly typed and context-poor; ef-sim mirrors the engine but not the map or per-row game state.
- **NER** (content): sits at EF's ceiling for state/presentation, below it for content shape; balance is calibrated against the original mod and protected by the human.

### Implications
- Refinement candidates are mostly **EF data-language and tooling** changes that delete NER workarounds without moving balance (typed/enum params + returns, damage context, scoped vars, intel filters, per-row bridge, intel in sim, item-id catalog/guard).
- Addition candidates for NER that respect taste lie in **shape and consequence**, not reward: varied run shapes, new scenes/foes, consequences via heat/station events/faction perks, opposite-side rep cards — each needs sim rows to prove balance untouched.
- Any reward-increasing persistence is pre-rejected.

---

## Answers

**1. What can EF express and where does it stop?**
Expresses: any branching scene inside a linear run; fights with intents/statuses/roles; game items via tags/stats; loot and trade; int/text memory across nights; six factions, day, clears, luck, wounds; daily per-area text intel; custom HUD; cross-pack patching and soft compat. Stops at: typed params/returns, hook context, scoped vars, status lifecycle, mid-run layout change, non-ground rewards, item value/stash/heat reads, computed tones, pack audio, numeric intel effects.

**2. What does NER do and where did it hit edges?**
Ledger, rival, reputation settle + reads, takedowns, 3 areas, 23 enemies, 19 events, all data. Edges hit: workarounds 1–8 in "NER systems" target; tests via uncommitted scratch copies for rep/intel/day.

**3. Whose boundary?**
- EF-own: typed params, hooks/context, scopes, layout, intel filtering and effects, `best_depth`, unexposed game reads, give-into-bag, item-id guard.
- Tooling: intel in sim, per-row bridge, memory in bots, rep-delta expectations, item catalog, bot coverage of rare options.
- Game ceiling: weather, clock, needs, XP, player bleeding, quest system.

**4. Open directions (for the proposal; not chosen here):**
Refinement (EF authoring ergonomics that shrink NER) | testing reach (per-row bridge, intel in sim, committed scratch checks) | item-id safety | run-shape variety | consequence systems from unused game state | opposite-side rep cards and other deferred NER items | new content seeds re-checked against today's capabilities. Not open: loot/haul boosts from clears or memory.

---

## Open Questions

- [ ] Does a misspelled item id give a blank item or nothing in the game? (decomp says dummy item; unverified in play)
- [ ] Does intel `when` on `game.rep.*` behave in the game as in scratch tests? (deferred in reputation-reads walkthrough)
- [ ] Is writing `secData` (police heat) or reading station events safe from a mod mid-night? (subagent guess: read safe, write risky)
- [ ] Human design call pending: `hear_out` cost/mercy.
- [ ] Does the human want NER to stay pure data (no C#)? Observed pattern, not a recorded decision.

---

## Appendix

**Sources:** EF `docs/*.md` (all pages read); EF `src/Core/ExpeditionRun.cs`, `src/Game/GameBridge.cs`, `tools/EfSim/SimConfig.cs` (spot-checked); NER README, `ExpeditionFramework/*.json`, `sim.json` (via subagent survey + spot checks); EF and NER `.projex/` (via subagent); game decomp (via subagent); ef-sim lint + run (2000 runs) executed this session.
**Limitations:** Decomp findings (game-has list, item-id dummy behavior, safety guesses) come from a subagent's search and are not verified in game. NER file:line refs are from a subagent survey; a few spot-checked. No in-game play by this step.
