# Loot, Items & Progression Expansion — "The Haul Is The Save File"

> **Author:** Claude Sonnet 5.5 (imagination, lens: loot / items / progression)
> **Parent:** Orchestrator
> **Status:** Draft
> **Reviewed:** 2026-11-14 — 2611140052-loot-and-progression-expansion-imagine-review.md — Verdict: Revise
> **Seed:** "Let's do a new exploration run of content expansion for NightExpeditionsReborn" — lens: what you find and bring home, gear and tools, ties to the base game economy, unlocks across runs.
> **Type:** Extension
> **Related Projex:** 2611140052-loot-and-progression-expansion-imagine-review.md | 2611122348-night-reputation-proposal.md (sibling lens documents from the same orchestration: destinations, enemies/combat, events/NPCs/story, run-shape/modifiers)

---

## Essence

Night Expeditions' loot loop today: pick a tier table → roll → carry home → forget. Loot keeps nothing between runs. NER itself now does remember — Ledger totals (`memory.ledger_*`), rival Kade (`memory.rival_*`), reputation budget (`memory.rep_*`) — but none of it touches loot; areas still unlock by clears (`unlocked_by`). `run.*`, `val.haul`, alarm die at `run_end`.

Irreducible insight: **what you bring home should change the next expedition.** Two persistent channels carry it:
- **Material** — items and credits the base game persists; read next run via `carried()`, `best_item`, `#groups`, `item_stats`.
- **Numeric** — pack memory (`memory.NAME` ints, `memory.$NAME` text, saved per pack), plus reads of `game.day`, `game.clears[.AREA]`, `game.rep.FACTION`; the `reputation` effect writes faction standing. Room `when`, intel `when` and `hidden_when` can read memory/game.

Items stay the headline ("the haul is the save file" — keys, trophies, tools you can hold), with memory as the ledger behind them: what you turned in, collected, unlocked.

~~Original: "the framework has exactly one persistent channel — inventory and credits … never 'new meter'."~~ Superseded 2026-11-14: EF pack memory and `game.*` reads landed after authoring.

Must survive any expansion: data-only (JSON + CSV), no new C#; loot stays grounded in real game items; risk/reward stays the hook (heavy bag, alarm, wounds already tax greed).

---

## Vision

After expansion, a night run is a **shopping trip into a hostile market**, and what you bring home changes what you can attempt next. Three loops layer onto the existing one:

1. **Intent loop (before):** you pack for a *job*, not just "weapon + ammo". Forecast intel cards (already exist: boss rumor, rooms) plus a new **Commission** (a quest-shaped loot target: "bring home 2 keycards", "a bag of scrap metal for the Foundry buyer") turn random hauls into goals.
2. **Haul loop (during):** loot comes in *categories with a use*, not generic stuff — **Keys** (open sealed rooms), **Intel** (reveal the final room's boss/hazard), **Salvage** (sells higher at home, heavier), **Rigs** (consumable one-run buffs), **Trophies** (boss proof, never useful in-run, valuable at home). The search verb gets sharper: a scanner finds hidden caches, a crowbar opens crates, a flashlight cuts dark-room penalties — mostly already true; the expansion makes tool *absence* a visible lost opportunity ("you see a sealed locker, you have nothing to pry it").
3. **Return loop (after):** the base game becomes the sink. Salvage/trophy/part items feed existing crafting/gun-building (printed_gun, glock_receiver, Gunsmith crates already in tables), sell to the shop at credits, or gate the **next area's real entrance** — not by clear-count but by what you've *turned in* (a memory counter set when a key item is spent or delivered). ~~"Foundry only opens if you hold a `sec_keycard`"~~ — the map's `hidden_when`/`unlocked_by` read memory and game values, not the inventory.

The feel: a player returns home with a bag of mismatched things and a **plan**: "that keycard opens the Annex Vault; the c4 is for the Foundry boss weak point; trophies get sold for a better gun."

---

## Possibility Space

### Dimensions
- **What persists:** items (free) | credits (free) | pack memory counters/text (`memory.*`) | game reads (`game.day`, `game.clears`, `game.rep`) | faction reputation (write via `reputation`). Not persistable: items themselves outside the inventory (no data-only stash)
- **When it matters:** pre-run (packing/needs) | in-run (uses/selects) | post-run (economy)
- **Scale of power:** single-run consumable → multi-run tool → permanent unlock
- **Source:** random table | boss drop | event reward | commission | trade
- **Risk coupling:** greed-vs-weight (`heavy_bag`), greed-vs-alarm, greed-vs-wounds (`game.wounds` already lowers max HP: `30 - wounds*2`)

### Directions Explored

#### D1. Key Items & Sealed Rooms (gating by possession)
New room tag `vault`/`sealed` appears in `layout` via `{ "tag": "sealed", "count": "..." }` guarded by `when`. Door interactions use `uses: { "select": "#keycard" }` (group exists: `sec_keycard`, drops in `ne_drop_enforcer_kit`). Keycards already have one sink: the `door` event's `card` choice (15% revoked; `ne_hint_keycard` when missing). ~~"nothing consumes it"~~ — corrected 2026-11-14. Sealed rooms add a **second sink**, so the choice becomes "swipe it at the door, spend it on the vault, or bring it home". Locked rooms pay `find_loot { count: 3, tier: loot_tier+1 }` (same as boss reward).
Extension: `ne_keycard_foundry` etc. are not creatable (no item defs) → use *quantity* and *source* to differentiate: Annex keycards drop from Riot Captain; Foundry vaults need 2.

#### D2. Commissions (declarative run goals)
A pre-run **intel card** (existing `intel` mechanism: `id`, `pool`, `chance`, `title`, `description`) offering e.g. "A buyer wants meds" → on `run_end`, `carried(#medicine) >= 3` or `lose_items { select: ... }` converts the haul to credits at a premium (`credits` effect; `trade` carts can do the same). Because `intel(slot)` is readable all run, the room layout can *bias* toward matching sources (medicalTable rooms when the commission is medical). Commissions are **cast with `cast`/`as` roles** like the boss rumor, so UI text reuses `role.*` machinery.
Why it's alive: it makes the existing forecast cards *about loot*, not just threat, and gives each expedition an authored objective beyond "survive + clear".

#### D3. Rigs: crafted-on-site one-run buffs
In rooms with a tag `workbench` (a quiet room variant): spend two junk items (`#junk` — new item_group of junkTable/materialTable stuff) to apply a status: **Reinforced vest** (`status armor` n rooms), **Quiet boots** (+`sneak_dc` mod), **Extended mag** (`item_stats` `capacity_bonus` is already reported for attached parts — a temp `loaded`/capacity prop for the run: "A run's item props … last until the run ends"). Uses existing `for_items`, `consume`, `status`, `set`. No new item definitions needed.
Edge: stacking. Cap with `once` per workbench and one rig slot (`run.rig`).

#### D4. Trophies & the Fence (boss proof → home economy)
Boss drops already pay `jackpot * (49..150)%` credits. Add a **guaranteed trophy-ish item per boss** from existing item pools (e.g. weird `t2moduleTable` items, `xray_scanner`, `green_injector`), flagged via a new item_group `#trophy`. Then the *peddler* (already a cart with `budget: tip*4`) gets a **Fence** variant that buys `#trophy` at 2× — via `trade`/`new_cart` (budget is cash the buyer has, so buying power naturally caps). Turns bosses into resource conversion, not just a credit roll.

#### D5. Tier Re-tuning: the Loot Ladder
Right now `ne_tier0/1/2` and `loot_tier` (0,1,2) are the only knob; `deeper` (haul % = `(depth-1)*25`) bumps tiers late in a run. Add **tier 3 "Vault"** (`ne_tier3`: `t2moduleTable` heavy, `ne_arms` heavy, rare Gunsmith crates) reachable only through sealed rooms / bosses, **not** via `deeper` (keep `min(2, …)` cap, add `min(3, …)` only inside vault/boss calls). Keeps normal deep runs bounded while giving vaults real weight.

#### D6. Weighted Perks from Your Tools (tool tiers)
Today tools (`#tool`: flashlight, crowbar, wire_cutter, scanner…) are binary. Give them **grades** via `item_stats` (e.g. `crowbar`: `pry_bonus: 2`; `screwdriver`: `pry_bonus: -1`, `metal_scanner`: `search_bonus: 2`, `xray_scanner`: `search_bonus: 4, reveals_boss: 1`). Searches use `best_item` already (`best_item` function exists): `search_mod = best_item(#scanner, search_bonus)`. Upgrade path = hunt a better tool, an actual progression curve without a character sheet.

### Directions Noted but Not Explored
- **Persistent stash / safehouse:** an item stash is still impossible in data (memory holds numbers and text, not items; needs C#). A *counted* stash — memory tallies redeemed for a fixed loot roll later — is data-only.
- **Reputation with factions:** ~~needs C#~~ built data-only in NER (2611122348-night-reputation-proposal.md, stages 1–3). Now a hook, not a gap: fence/peddler prices and commission offers can read `game.rep.*`.
- **Weapon-attachment-as-loot:** depends on the game's gun-building UI; Gunsmith crates already cover this indirectly.
- **Durability / wear:** equipment breaks mid-run; would need item prop writes (supported: run-scoped only, so not lasting) — defer.

---

## Texture & Detail

### A night in the Annex, with the expansion
You read the forecast: *Boss rumor: Riot Captain. Commission: "A courier needs a keycard — 400cr."* You pack the handmade pistol, a crowbar and the satchel. Room 2 is a locked office, door reads `needs: keycard`. Your pack has none. You move on, hint line: *"You noted the lock."* Room 4 an Enforcer drops `ne_drop_enforcer_kit` → keycard. You decide: save it for the commission (+400cr at home) or open the office now (3-item vault roll, tier+1) and hope. Alarm sits at 6. You open the office; a Looter was camping inside. This is a decision rich in *information* rather than a number going up.

### The Fence
Home after a Foundry clear: the peddler room's variant "Fence" (after the boss, replacing a normal room only when `run.trophy > 0`): *"Lid's got brass tags on it. I'll give you 600 for the whole lot."* The sell button is `trade` with a cart `fence_cart` (`budget: run.tip*6`, stock empty, accepted items `#trophy`). Selling a trophy takes it out of your pack; keeping it is a "I could slot this into a gun build at home" gamble.

### Workbench rig scene
`room_table` pick fires a `workbench` quiet room: *"A vise bolted to a table, scrap piled under it."* Buttons: *Weld a plate (2 junk) → +2 armor for 3 rooms*, *Pad the boots (1 cloth) → -3 sneak DC*, *Skip*. 2–3 lines, same style as `locker`.

### Item flavour passes
New `item_groups`: `trophy`, `junk`, `salvage`, `commission_med`, `commission_tool`, `commission_ammo`. Loot tables ne_drop_* gain 1 line each in the right category so commissions are always *satisfiable* (guard: every commission category has >=3 sources in the current area's tier).

### Gunsmith link (already in repo)
The `mod(gunsmith_expansion)` guard shows the cross-mod pattern works. Generalise: a "Collector" boss reward (already `gsx_crate_collector` in Foundry) becomes the Commission payoff: *"The Collector wants a Gunsmith crate."* — Same `when: mod()` guard so it silently vanishes without Gunsmith.

---

## Challenges & Tensions

### The persistence ceiling
~~No persistent counters except `clears` … progression is material, not numeric.~~ Superseded 2026-11-14: pack memory makes permanent unlocks data-only. The tension moves: with counters cheap, the risk is meter creep (every system adding a number). Keep **items as tokens** the visible face; use memory only to record what tokens did (turned in, collected, unlocked). The ceiling that remains: items can't be stored outside the inventory, and ef-sim can't seed reputation per row or roll intel, so memory-driven loot needs probe-style checks.

### Item inflation
Adding categories raises the chance a run is "loot-rich" with nothing to spend on. The base game economy sinks must match (shop prices, crafting). The owner has since played several expeditions and is satisfied with the overall feel (2026-11-13), so changes should protect today's balance rows. Imagination assumes the existing sim's balance holds and only flags where to check: credits per clear (jackpot is 200/600/1000 vs the original's 300/1000/1500 — the author deliberately lowered it, so don't re-inflate through trophies).

### Commissions vs randomness
A commission the loot table can't satisfy is frustration, not fun. Needs the guard above and a **fallback payoff** ("buyer stands you up, you keep the goods"). Interesting tension: does a failed commission cost anything? Option: no; the cost is the *opportunity* (you shaped the run for it).

### Gating by possession vs the "needs: weapon" rule
Reborn lowered the bar to "any weapon" deliberately (README: "Only a weapon is needed to set out"). Key-gated rooms must be **optional side rooms**, never on the critical path to the boss, else you recreate the old friction.

### Boundary: where loot ends and combat/events begin
Boss drops and event outcomes belong to siblings. This doc proposes the *item layer* (groups, tables, stats) and *hooks* (commission, fence, workbench) while leaving encounter/event content to siblings; where D1/D3 need a room, propose the interaction only.

### Open Unknowns
- Which base-game items exist beyond those already referenced (item ids are only verifiable in-game; lint can't check them — EF `docs/items.md` § Item ids). Any new item_group entry must be checked against the game's item list.
- ~~Does `item_stats` accept arbitrary numeric props?~~ Resolved: `best_item(#tag, item.prop, default)` is documented; names nothing set read 0 (EF `docs/expressions.md`).
- Can `trade` accept a cart with empty `stock` and only a buy side? README: `trade`, `new_cart`, `take_cart` exist; peddler README note says buy/haggle branches were removed from the original — behaviour of a pure-buy counter needs a simulator check.
- Whether home-side crafting accepts salvage items at all (game-side data not in this repo).
- Whether a `workbench` room tag is a layout feature or needs a room def + `when` filter (rooms support `text/enter/interactions`; tag layout slot exists, so likely fine).

---

## Connections

### Feeds Into
- A **Proposal** to add `item_groups` (`trophy`, `junk`, `salvage`) plus tier 3 table + vault tag — the cheapest, most self-contained slice, no new gameplay logic.
- A **Plan** for Commissions v1 (3 types, intel-card driven) once the `trade`/`lose_items` pure-buy behaviour is confirmed.
- ~~A Proposal for a small C# extension (persistent stash counter or "tithe" balance)~~ — counters and the tithe are data-only now (`memory.*`); C# only for a true item stash.
- Cross-lens: destinations (new areas inherit `loot_tier`, tier 3), enemies (boss-specific trophy drops), events (Fence, workbench scene), run-shape (a "greed modifier" run that raises `val.haul` growth).

### Hooks Into What Exists Now
- **Reputation:** fence/peddler terms from `game.rep.black_market`; commissions offered by faction standing; turning in trophies/keycards could settle reputation through the existing `rep_settle` path.
- **Ledger:** greed/mercy totals (`memory.ledger_*`) can colour who offers commissions and at what price.
- **Non-lethal takedowns:** `strip` takes a downed person's gear — a natural salvage source.
- **Forecast cards:** stage 3 proved intel cards can schedule rooms (`schedule pool/at`); commissions and vault rumours fit that pattern.
- **Testing limits:** ef-sim doesn't roll intel and can't seed reputation per row; memory carry works in `sim.json` `runs[n].memory`.

### Draws From
- `ExpeditionFramework/loot.json` (tier tables, `deeper` bump), `rules.json` (`haul`, `find_loot`, `find_credits`, item_groups), `areas.json` (`unlocked_by`, intel, `jackpot`, `tip`), `events.json` (peddler cart, locker/pry/cut pattern, door `card`), `kit.json` (`run_end`, reputation settle)
- EF docs: `docs/items.md` (item ids, loot tables, trading), `docs/memory.md`, `docs/intel.md`, `docs/expressions.md` (`best_item`, `carried`, `game.*`), `docs/game.md`

---

## Seeds for Further Imagination

- **The Tithe:** a persistent "standing" counter (`memory.tithe`) earned by returning trophies; spends on starting kit tiers. Data-only now (~~C#-side~~).
- **Salvage Contracts:** weekly-like rotating commissions seeded from `game.day` (e.g. `game.day % 7`), remembered in `memory.$contract`.
- **Inheritance:** when a run is lost, record what was lost (`memory.lost_value`, `memory.$lost_area`); the next run there gets a recoverable cache that rolls loot scaled to it. The items themselves can't be kept — the cache re-rolls from a table.
- **Tool Lineage:** a handful of hand-made `item_stats` tiers for crowbar/flashlight so the tools you already find mean more.
- **Loot Taxonomy Audit:** an `eval` of whether current tables already imply categories the player never feels.

---

## Revision Log

- **2026-11-14:** Rewrote Essence and Possibility Space "What persists" around two channels (items + pack memory/`game.*`); superseded the persistence-ceiling challenge, the "needs C#" notes on reputation/tithe/counters, and map gating by possession; corrected D1 (keycards already spent by the `door` event's `card` choice); resolved the `item_stats`/`best_item` unknown; updated playtest status; added § Hooks Into What Exists Now; pointed Draws From at EF `docs/`. — trigger: 2611140052-loot-and-progression-expansion-imagine-review.md (Verdict: Revise); EF pack memory (`90d3fcd`), `game.rep` (`06308ba`, `bdf3b12`); NER reputation `7938963`/`4c10a24`; `ExpeditionFramework/events.json` door event `card` choice.
