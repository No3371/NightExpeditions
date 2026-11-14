# EF + NER: Next Steps (Verify First, Then Simplify, Then Grow)

> **Status:** In Progress
> **Author:** Claude Opus 5.5 (propose step)
> **Parent:** 2611140132-ef-ner-capability-boundaries-explore.md
> **Related Projex:** 2611140132-ef-ner-capability-boundaries-explore.md (parent) | D → 2611142022-night-set-pieces-proposal.md (Draft) | Plans: 2611140220-ef-sim-reach-and-item-guard-plan.md (EF; A1–A4, B1, F-EF) → 2611140220-ner-rep-week-intel-sim-rows-plan.md (NER; rows + F-NER) | 2611140220-ner-rep-week-intel-sim-rows-walkthrough.md (A, B1, F done) | 2611140112-loot-and-progression-proposal.md (closed, Rejected — collision guard) | 2611132234-night-reputation-reads-walkthrough.md (deferred sim/rep items) | 2611131842-non-lethal-takedowns-proposal.md | 2611122348-night-reputation-proposal.md | EF: 2611120231-authoring-tooling-sim-testing-expansion-explore.md | 2611120227-runtime-hooks-expr-expansion-explore.md | 2611120227-persistence-game-integration-expansion-explore.md
> **Progress:** Tracks A (ef-sim reach), B1 (item-id guard) and F (doc fixes) done 2026-11-14, with NER rows 2009-2016 (see 2611140220-ner-rep-week-intel-sim-rows-walkthrough.md). Remaining: C, D, E (and B2/B3). Stays In Progress.

---

## Summary

Five tracks, ordered so each protects the next: **(A) ef-sim reach** — per-row game state, days and reputation that carry across nights, intel rolled in sim; **(B) item-id safety** — a confirmed defect: a misspelled id gives a blank "unknown" item; **(C) authoring language** — text params for shared effects and hit context in hooks, which delete NER's biggest workarounds; **(D) run-shape variety** in NER; **(E) night consequences** from unused game state (heat, station events).

**Recommendation — do first:** Track A (EF tooling) plus Track B's runtime guard and the doc fixes as one small patch alongside it. Neither moves balance, and both turn NER's hand-checked rep/intel/week features into committed regression rows. That is the safety net every later track needs, because the human wants today's balance kept. Then C1 (text params, refactor NER's 5× reputation block, proven by an identical sim table). D and E wait for the human's taste calls (§ Open Questions).

Not proposed: anything that turns clears or memory into more or better items or credits over time (rejected loot boost).

---

## Problem Statement

### Current State

(From the parent exploration; items marked ✓ were re-verified this step against source.)

- **ef-sim can't reproduce the conditions NER's newest features run under:**
  - Rows accept only `area | kit | bot | runs | seed | memory` (`tools/EfSim/SimConfig.cs:126`) ✓. `bridge.game` is file-wide (`SimConfig.cs:103,174`) ✓, so every row plays at the same rep and day.
  - A fresh `KitBridge` is built every night (`tools/EfSim/PackRun.cs:168`) ✓, so reputation changes reset between nights even in `carry` rows, and `game.day` never advances. NER's committed rep row therefore expects `rep_week: 0` (`sim.json`) ✓: the week rollover and budget reset (`kit.json` settle block) never run in a committed test.
  - `ExpeditionRun` is built without its `intel` argument (`PackRun.cs:169`) ✓, though the constructor takes one (`src/Core/ExpeditionRun.cs:262`) and the roller (`IntelRoller.Roll`, `ExpeditionRun.cs:1223`) lives in Core, which ef-sim already compiles ✓. So `intel()` reads 0 in sim, and NER's 5 intel slots (3 rep cards, boss and rooms forecasts) are never exercised.
- **Item ids:**
  - `GiveItem` → `ItemSpawner.Spawn(id)` → `DirectoryMaster.Item(id)` ✓. For an unknown id the game logs `"Could not find GameItem identifier '…' when attempting to create GameItem! Creating dummy GameItem instead..."` and returns `ItemDirectory.CreateEmptyItem(identifier)`: a `GameItemElement` with the `"unknown"` sprite (decomp ✓, code read; not yet seen in play).
  - EF's `if (item == null)` guard (`src/Game/GameBridge.cs:69`) never fires, so the player gets a blank item on the ground. `docs/items.md` says a misspelled id "gives or matches nothing" — wrong for giving. `src/Game/TradeCounter.cs:197` spawns cart stock the same way.
  - A registry exists: `DirectoryMaster.Has<GameItem>(id)`, `GetIdentifierList<GameItem>()`, `PreBuiltItemHelper.preBuiltItems` ✓. EF uses none of them ✓.
- **Authoring language:**
  - Shared-effect args are compiled as `Dictionary<string, int>` (`src/Core/PackLoader.cs:479-505`) ✓. The docs say "Parameters are numbers" (`docs/packs.md:140`) ✓.
  - The `reputation` effect's `faction` is a literal, so NER's settle runs one ~8-line block per faction, five times (`ExpeditionFramework/kit.json`, settle section) ✓. A comment there admits that an opposite-sign source "needs its own block, or it is dropped" ✓.
  - Damage hooks get only victim and source (`ExpeditionRun.cs:391,456,461`) ✓. NER wraps `damage` in `run.soft` set/clear (`combat.json` `land_hit`) ✓.
- **Docs drift:** NER README line 7, "It has not been played in the game", is false now. The README says "last six rows" use memory; there are 8 ✓.
- **In-flight EF work:** uncommitted changes in EF (`tools/EfSim/Lint.cs`: CSV quote lint; `docs/examples/Showcase/Localization/en.csv`; a deleted EF `.projex` eval). Track A/B plans must not collide with or sweep up that work.

### Gap / Need / Opportunity

- The human protects today's balance, yet the features most likely to drift (rep reads, rep budgets, week rollover, map cards) have no repeatable test. Every refactor or addition after this point is blind there.
- A typo in any of NER's loot tables or `give_item` ids would silently put junk in the player's bag, and the docs tell authors otherwise.
- NER's largest workarounds trace to two EF limits (number-only params, no hit context). Lifting them shrinks NER without changing what happens in play.
- Content variety (one run shape per area) is the ceiling the player feels most. It is safe to grow only once A exists.

### Why Now?

The exploration just mapped the edges. NER's feature run (ledger → rival → reputation → takedowns) is complete. The loot direction is closed. This is the natural point to consolidate before the next feature.

---

## Proposed Change

### Overview

| Track | Repo | Balance risk | Size | Deletes / enables |
|---|---|---|---|---|
| A. ef-sim reach | EF (+ NER `sim.json` rows) | none (tooling) | S–M | Commits NER's scratch-copy checks; unblocks safe C/D/E |
| B. Item-id safety | EF | none | S | Fixes blank-item defect; corrects docs |
| C. Authoring language | EF, then NER refactor | none if sim table identical | M | 5× rep block → 1; `run.soft`; enum-int plumbing |
| D. Run-shape variety | NER (EF optional) | yes — needs sim rows | M–L | Varied nights per area |
| E. Night consequences | EF reads + NER | yes — needs sim rows | M | Heat / station-event pressure |
| F. Doc fixes | NER README, EF `docs/items.md` | none | XS | Accurate records |

### Track details

**A. ef-sim reach (EF `tools/EfSim`)**
- A1 Per-row `game`: a row-level `game` object overlays `bridge.game` (e.g. `"game": { "rep.lower_level": 60, "day": 13 }`). Lets one file test rep bands ±50 and stages 1–3.
- A2 Carry-row world: in `carry` rows, keep reputation changes across nights and advance `game.day` by 1 per night (opt-in key, e.g. `"days": true`, so independent-sample rows stay independent). This runs the week rollover and the weekly gain budget.
- A3 Intel in sim: roll each night's intel with the Core `IntelRoller` against the row's memory and game scope, and pass it to `ExpeditionRun`. Optionally pin picks per row (`"intel": { "word_lower": ["…"] }`). Add intel ids to the `expect.offered` coverage.
- A4 Reputation expectations: `expect` on the end-of-row `rep.FACTION` (min/max). This was requested in the reputation walkthrough.
- NER follow-up: commit rows for rep stage 1/2/3 reads, the week rollover, the map/intel cards, and opposite-sign rep. Fix README row docs.

**B. Item-id safety (EF `src/Game`)**
- B1 Runtime guard: before spawning, check `DirectoryMaster.Has<GameItem>(id) || PreBuiltItemHelper.preBuiltItems.ContainsKey(id)`. If neither holds, give nothing and report it once per id (log + debug panel problem). Apply this in `GameBridge.GiveItem` and `TradeCounter` cart stock.
- B2 Load-time check (in game): after packs load, check every literal item id (loot, `give_item`, `item_stats`, `item_groups`, filters) against the registry and list unknown ones as warnings. Needs the registry populated before EF compiles packs — a plan must confirm the order.
- B3 (optional) Lint catalog: a dev command dumps the id list to a file; `ef-sim lint --items <file>` checks ids offline. Ids from other mods make this advisory only.

**C. Authoring language (EF Core, then NER)**
- C1 Text params for shared effects: a param declared as text (e.g. `"params": { "faction": "lower_level" }` with a string default) is substituted at compile time into the body's literal fields. The body is compiled per call site, as `use` does for actions. NER's settle becomes one `rep_book` shared effect called 5×, and the dropped-sign trap disappears.
- C2 Hit context: `damage` takes an optional `tags` list. `damaged`, `defeated` and `knocked_out` hooks read `hit.TAG` (1/0). NER drops `run.soft`.
- C3 (later) Event-scoped vars `event.*`, cleared when an event starts. This replaces the peddler's 7-var reset. Larger engine change; only if C1/C2 land cleanly.
- NER refactor acceptance: `ef-sim run --runs 2000` at committed seeds gives a **byte-identical result table**, before and after. RNG use must not change; if a refactor can't keep it identical, it gets a table diff within noise and human sign-off.

**D. Run-shape variety (NER first)**
- EF layout already supports `pool`/`tag`/`from` slots with `count`/`unique`. NER uses 3 rooms total. NER-only step: 2–3 floor variants per area (e.g. a quiet stretch, a lock-up, a crowded hall), placed by pool slots. Same budget of fights, so balance moves little; sim rows prove it.
- EF step (only if wanted after that): `insert_room` / branching (runtime R-items in the EF explore). Heavier; defer.

**E. Night consequences (game state EF leaves unread)**
- E1 Read-only first: `game.station.crackdown|blackout` (`storeEventManager.IsEventActive`) and maybe `game.heat` (`PlayerStore.secData` evidence level). NER can then react: patrols thicker during a crackdown, a darker room during a blackout. Pure risk/flavor, no reward.
- E2 Writing heat (loud nights raise evidence) — write safety unverified; needs an in-game spike first.
- Collides with nothing rejected, but changes how nights feel, so it is the human's call.

**F. Doc fixes** — NER README line 7 (played in game now), memory-row count 6 → 8, runs 4000 vs committed 2000. EF `docs/items.md` "Item ids": state the blank-item behaviour (or the new guard's behaviour once B1 lands).

### Approach Options

#### Option A: Verify first (A + B1 + F, then C)
- **Description:** Land the sim reach and item guard, commit NER's missing regression rows, then do the language work with an identical-table proof.
- **Pros:** Zero balance risk up front. Turns every hand check into a repeatable one. Makes C's "identical table" acceptance and any D/E balance claims checkable. Fixes a real defect early.
- **Cons:** Nothing new visible in play for the first step.
- **Effort:** S–M (A1/A2/A4 are config + bridge plumbing; A3 reuses Core `IntelRoller`; B1 is ~10 lines + report).

#### Option B: Language first (C, then A)
- **Description:** Lift text params and hit context now; refactor NER.
- **Pros:** Biggest cleanup of NER data; makes future NER features cheaper.
- **Cons:** The refactor touches the rep settle, whose week/budget paths no committed row runs → regression risk lands exactly where tests are blind.
- **Effort:** M.

#### Option C: Content first (D)
- **Description:** Add floor variants and new scenes now.
- **Pros:** What the player feels soonest.
- **Cons:** Moves balance the human approved, with no rep/intel rows to catch side effects. The human said they are satisfied with the feel, so there is no urgency.
- **Effort:** M–L.

#### Option D: Consequences first (E)
- **Description:** Expose heat/station state and build NER reactions.
- **Pros:** Fresh, on-theme pressure, no loot inflation.
- **Cons:** Game write safety unknown; changes feel; needs human taste call; same test-blindness as C.
- **Effort:** M + in-game spike.

### Recommended Approach

**Option A.** Sequence:
1. EF plan: A1–A4 + B1 (+ B2 if the load order allows), and the EF items doc fix.
2. NER patch: new sim rows using A, README fixes.
3. EF plan: C1 (+ C2), then an NER refactor plan gated on the identical sim table.
4. Revisit D/E with the human's answers to the open questions.

Reason: the human's main constraint is "protect today's balance". A is the only track that makes that constraint checkable for rep/day/intel paths, and it costs no balance. B1 is a real defect with a tiny fix. C is next because it is balance-neutral by construction once A exists to prove it.

---

## Impact Analysis

### Affected Areas
- EF `tools/EfSim` (`SimConfig.cs` row keys + expect, `PackRun.cs` per-night bridge/day/intel, `KitBridge.cs` reputation carry): Track A.
- EF `src/Game/GameBridge.cs`, `TradeCounter.cs`, maybe `PackRegistry.cs`/load path: Track B.
- EF `src/Core/PackLoader.cs` (shared-effect compile), `ExpeditionRun.cs` (damage → hook context), `docs/packs.md`, `docs/effects.md`, `docs/testing.md`, `docs/items.md`: Tracks B/C/F.
- NER `sim.json`, `README.md`; later `ExpeditionFramework/kit.json`, `combat.json`, `rules.json` (C refactor); later `areas.json`/`events.json` (D/E).

### Dependencies
- A → C refactor acceptance (identical table incl. new rep/intel rows) → D/E balance claims.
- B2 depends on whether the game populates `DirectoryMaster` before EF loads packs (unverified).
- E2 depends on an in-game spike confirming `secData` writes are safe.
- NER depends on EF changes landing first; NER stays pure data (observed pattern — see Open Questions).

### Risks
| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| A2 changes existing carry-row results (rep now persists) | Med | Low | Make day/rep carry opt-in per row; existing rows unchanged |
| A3 intel picks shift RNG for existing rows | Med | Med | Roll intel from its own seeded `Random`, not the run's; existing tables stay identical |
| B1 hides the dummy item but an id exists only in another mod not loaded | Low | Low | Give nothing + report it — strictly better than a blank item |
| B2 registry empty at pack load | Med | Low | Fall back to B1 runtime-only; plan verifies order |
| C1 per-call-site compile grows load time | Low | Low | Only text-param effects compile per site; NER has ~5 call sites |
| C refactor shifts RNG use → table not identical | Med | Med | Keep effect order; if unavoidable, table diff within noise + human sign-off |
| Collision with uncommitted EF `Lint.cs` work | Med | Low | Plans start after that work is committed or explicitly carried; don't stage it |
| D/E drift "satisfied" feel | Med | High | Human gate; sim rows per change; tables compared with README's |

### Breaking Changes
- None for existing packs. All new sim keys are optional. Text params are a new param kind (number params unchanged). B1 changes the runtime behaviour of a bad id from "blank item" to "nothing + report", which matches what the docs already promise.

---

## Open Questions

- [x] **Order:** → "verify first" accepted by the human (2026-11-14): A + B1 + F, then C1. accept "verify first" (A + B1 + F), with C1 next? Or does the human want something visible in play sooner (D floor variants)?
- [x] **Bad item id:** → give nothing + report (proposed default; human said "continue" without objecting, 2026-11-14). on an unknown id, give nothing + log/report (proposed), or keep giving the blank item so the mistake shows in play?
- [ ] **Balance proof for refactors:** is "byte-identical 2000-run table at committed seeds" the bar for C's NER refactor, with a noise-band diff + sign-off as the fallback?
- [ ] **Run-shape variety (D):** any appetite for varied nights within an area, given the human is satisfied with the current feel? If yes, NER-only floor variants first?
- [ ] **Night consequences (E):** should NER react to station crackdown/blackout or police heat at all? Read-only first? (Writing heat needs an in-game spike.)
- [ ] **NER stays pure data?** Observed pattern (framework features land in EF), not a recorded decision. This proposal assumes yes.
- [x] Carried: the `hear_out` cost/mercy design call → human kept hint only, no mercy (2026-11-13) (2611132234-night-reputation-reads-walkthrough.md).
- [ ] In-game confirmations still pending: blank item on a bad id (code read, not played); intel `when` on `game.rep.*` in game.

---

## Next Steps

If accepted:
1. `/plan-projex.md` in EF `.projex/`: ef-sim reach (A1–A4) + item-id guard (B1, B2 if feasible) + `docs/items.md`/`docs/testing.md` updates. Acceptance: every existing NER/Showcase sim table unchanged; new keys documented.
2. `/patch-projex.md` in NER: new rep/intel/week rows, README fixes (F).
3. `/plan-projex.md` in EF: C1 text params (+ C2 hit tags); then NER refactor plan gated on the identical table.
4. Reopen D/E as their own proposals once the human answers the open questions.

---

## Appendix

### Research / References
- Re-verified this step: `tools/EfSim/SimConfig.cs:103,126,174` | `tools/EfSim/PackRun.cs:163-169` | `src/Core/ExpeditionRun.cs:186-190,262,1223-1262` | `src/Core/PackLoader.cs:479-512` | `src/Game/GameBridge.cs:65-75` | `docs/packs.md:140` | `docs/items.md` "Item ids" | decomp `ItemSpawner.Spawn`, `DirectoryMaster.Item`, `ItemDirectory.CreateEmptyItem`, `DirectoryMaster.Has<T>` / `GetIdentifierList<T>` | NER `sim.json` (31 rows, 8 memory rows, rep row expects `rep_week: 0`) | NER `kit.json` settle block | NER `combat.json` `land_hit`.
- Not re-verified (from parent, subagent-sourced): game-ceiling list, `secData`/station-event safety, NER workaround line refs beyond those above.

### Alternatives Considered
- **Reward-side progression** (boss bounties, tier unlocks, trophy fences, items in memory): rejected — same as the rejected loot boost (2611140112-loot-and-progression-proposal.md).
- **Item-name detection** for any feature: rejected earlier (localized names).
- **NER C# to work around EF limits:** rejected for now — it breaks the observed "NER stays data, EF grows" pattern and duplicates engine logic outside ef-sim's reach.
- **JSON-declared hooks / status stacks / companions first** (EF runtime explore R-items): bigger engine changes with no current NER workaround pressing on them; revisit after C.
- **Lint-only item catalog (B3) instead of the runtime guard:** weaker. Other mods' ids make it advisory, and it doesn't stop the blank item in play.
