# Trade deal: the counter comes with you (T3)

> **Status:** Complete
> **Completed:** 2026-12-02
> **Walkthrough:** 2611300304-trade-deal-walkthrough.md
> **Log:** 2611300304-trade-deal-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent, trades orchestration)
> **Parent:** 2611291852-trades-after-dark-imagine.md
> **Source:** 2611291852-trades-after-dark-imagine.md § T3 + orchestrator brief defaults (Q1, Q4, Q5, Q6, Q8; safety target)
> **Related Projex:** 2611291852-trades-after-dark-imagine.md (T3, Measuring a trade, Challenges) | 2611300305-trade-tools-keys-plan.md (T1: tool tags, trade sim kits + base rows) and 2611300304-trade-eye-first-three-plan.md + 2611300304-trade-eye-other-six-plan.md (T2: `val.trade_X`, trade eye, `game.start.X` twin rows), all execute before this one | EF 2611300256-game-start-reads-plan.md (E1 `game.start.ID` + E5 ef-sim `game` pins; its Notes propose `val.trade_<scenario id>`) | 2611291818-steady-nerve-plan.md (Ready, not executed: Deal stays outside Nerve) | 2611270440-ne-content-expansion-a-imagine.md (orders = its Jobs slot) | 2611302101-decisions-to-review-memo.md (user rulings 2026-12-02: 1a–1d; Revision Log)
> **Worktree:** Yes
> **Reviewed:** 2026-11-30 — 2611300320-trade-deal-review.md — Verdict: Revise

---

## Summary

A trader can sell their way past people. **Deal** (standoff action beside bribe): hand over one unit of trade stock they can afford; they pay at least its game value (`unitValue`), up to 150% for a trade's own goods, never more than their purse (the size of their drop); on a d20 at bribe's DC they leave friendly, else they fight. A night with a sale makes the area's people **regulars** (`memory`, written at night's end): from the **next** night, standoffs there greet you and Deal gets easier; a regular may place an **order** for one item (one `memory.$` text, one bonus payout), fillable from the next night. Regulars open a **night round** stop (a camp that buys your stock until its purse runs dry), also from the next night; the camp sits in the areas' event pools, so the map can forecast it. **Buy them out** (fence only): pay 40% of a group's street value, take their drop without a fight. One bot rule (`trader` bot), 12 new sim rows plus 1 Annex fence reference row, the safety target (floor and ceiling) carried and measured: fence rows judged against their own no-dealing row, Sump floor miss accepted (user rulings 1a, 1b).

**Scope:** NE only (`ExpeditionFramework/{rules,events,areas,kit}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/`). No EF change; ~~the trade-window half of Deal is deferred behind a scoped EF dependency~~ the trade window (Deal counter) is the next plan once this one merges, EF first, then NE (user ruling 1d; § Notes, EF dependency).
**Estimated Changes:** 11 files; 2 standoff choices, 1 event, 1 interaction, 11 values, 4 effects, 3 item tags, 22 item_stats ids, 28 text keys × 3 (20 dealing, 4 forecast card, 3 rumour, 1 closed camp), 1 bot, 1 kit (`ranch-meat`; `chem-dust` comes from T1), 13 rows (12 trader, 1 Annex fence reference), docs.

---

## Objective

### Problem / Gap / Need

T3 of the imagine doc: "They're not enemies. They're people who can't get to my shop." Today a standoff only costs (bribe credits, smokes, food as bait). Nothing pays a trader for carrying stock down, nothing remembers that you sold somewhere, and the fence's trade (knowing what goods are worth) never comes up at night.

### Success Criteria

- [x] C1 Deal offered in a standoff whose people are all human (no boss, no rival, no claimant, not the Commissary) when the player carries a stock unit with `stock_price > 0` and `stock_price ≤ purse`; one unit consumed on press (the dearest that fits); d20 vs `val.deal_dc` (6; 3 with regulars from an earlier night); success pays `min(purse, unit price)` (≥ the unit's game value) and ends the standoff; failure starts the fight.
- [x] C2 Own goods (T2's `val.trade_X` for the matching trade) price at 150% of game value; bag-only stock at 100%. Bottled water, cup noodles and nutrifruit sell only as own goods (water merchant, apprentice).
- [x] C3 Regulars count nights, not sales: a night with a sale in an area adds 1 to `memory.ne_regulars_<area>` at `run_end`. Nothing a sale does tonight eases Deal, greets, places a fillable order or opens the round tonight. From a later night: regulars line (with the open order's item), DC 3, and a sale with regulars places an order for that item (committed at `run_end`); selling that same item (by `stock_code`) on a later night pays `val.order_bonus` and clears it.
- [x] C4 `round_stop` event joins the Sump, Annex and Foundry event pools, possible only with regulars from an earlier night in that area and stock carried; `sell` repeats until stock or the purse (`run.tip * 2`) runs out. `round_sales` is 0 in every single-night row. Forecastable (user ruling 1c-1): rooms card `ne_forecast_round_stop_*` and rumours `rumour_<area>_rooms_round_stop` in en/ja/zh; a camp met without regulars or stock, or after tonight's round (a forecast schedules it past its `when`), buys nothing (`ne_round_closed`).
- [x] C5 Buy them out offered only with `val.trade_fence`, buyers as C1, and credits ≥ `val.buyout_price`; d20 DC 6; success pays and gives each enemy's drop roll; failure fights.
- [x] C6 Ledger line "dealt"; lower-level standing +0.25 per sale through the existing `rep_book`; Buy them out also books black market +0.25 (`run.rep_paid`, as a bribe does), documented.
- [x] C7 Gate: every row that existed before this plan keeps byte-identical `ne_` table lines and digest lines (matched.py reference check `N/N` both), **except the `intel` rows after Step 8A** (`"intel": true`: the camp's pool entry moves the rooms slot's roll; re-baselined, user ruling 1c-1); matched gate PASS (≥ +3.0 pp) ~~with the same value as base~~ (the same value through Step 7; after Step 8A pairs (31, 52) and (32, 53) are `intel` rows, so the value is re-recorded); lint error/warning lines identical to base.
- [x] C8 12 new rows run with bot `trader` (plus the Annex fence reference row, bot `careful`, Step 8B); `deal`, `buy_out`, `sell` in `expect.offered`; tallies `deals`, `deal_credits`, `buyouts` non-zero where expected (V8), `round_sales` non-zero in the carry row and 0 in the 11 single-night rows; 3 Annex rows in `matched.py` `EXCLUDED` (4 with the reference row).
- [x] C9 Safety ceiling (including the Sump KO lower bound; fence rows: KO only, against the fence kit's own no-dealing row, clear% free, user ruling 1a and follow-up 2026-12-02) holds for every new row (§ Safety target); floor results reported against the brief's target; ~~a floor miss is flagged to the orchestrator as an open result for the user~~ the Sump floor miss is accepted, T4 carries the reward side (user ruling 1b).
- [x] C10 Text en/ja/zh: equal line-count delta in all three CSVs, the same ~~20~~ 28 new keys in each (Step 5's 20 + Step 8A's 8), identical placeholders, values bare: wrapped in quotes only for edge spaces, never for commas (EF lint warns on wrapping quotes the game removes; user ruling 1c-2 as reversed 2026-12-02); `rumour_keys.py` exit 0.
- [x] C11 Docs: rules.md § Dealing (no Nerve line, user ruling 1c-3), reputation.md, ledger.md, lockdowns.md, balance.md § Trade nights: dealing (numbers, target, rulings 1a/1b), testing.md rows + `trader` note + `EXCLUDED` + re-baselined `intel` rows.
- [x] C12 Release builds (plain, `-p:SelfTests=true`) exit 0; ZF ScanCheck on each install: `HARD FLAGS 0`, `PENDING 0`, `CAPABILITIES none`.
- [x] C13 ButcherHunt (`--with` this pack): `lint --strict` output and `run --digest` digest lines identical to base.

### Out of Scope

- **Deal's trade window** (selling more at the game's counters, at game prices). Needs EF `carts.X.buys` (§ Notes, EF dependency); follow-up NE plan after that EF plan. **Planned as the very next work** (user ruling 1d): EF `carts.X.buys` + ef-sim sale, then NE deal carts, with the black lamp as the fence's call for sellers.
- Commissary back door as a stop: the Commissary is a theft job with fixed rooms and an empty event pool; Deal is also off there (`!run.commissary`). Follow-up if wanted.
- Smokes as stock (the `smokes` action already spends them), medical items, injectors.
- Map/forecast lines for regulars or orders; ~~rumour lines~~ (the camp's forecast card and rumour lines are in scope since 2026-12-02, user ruling 1c-1; regulars and orders still get none); ZF day-side orders.
- T2's trade eye, T4 seams, T7 hire a hand, T9 unarmed setting out, perks (Q2, Q7 out of scope).
- Margin tiers, `next.*` traits, steady-nerve (Ready plans, not executed; not depended on).

---

## Context

### Current State (master `bf11eac`, patrol change landed)

- **Standoff** (`events.json` `standoff`, `scene: standoff`): ambush, sneak, bribe (`val.bribe`, DC 6, failure `fight_now`), feed, smokes (DC 6), talk_down, bait, smoke_slip, hand_back. No `enter`. Started by the `standoff` effect (`rules.json`), which runs `{ "event": "standoff" }` after the caller mustered enemies.
- **Peddler** (`events.json`): `peddler_cart` (`asks_percent 85`, `pays_percent 80`, budget `run.tip * 4`), choice `counter` → `{ "trade": { "cart", "on_close": [ after_counter ] } }, { "stay": {} }`.
- **Enemies** (`enemies.json` stats): `drop_credits` (stranger 6, lookout 4, scav 10, knifer 15, looter 30, enforcer 40, welder 50, commissary guard 8); tags `human`, `boss`, `rival`, `enforcer`, `animal`, `cart`; `drops` loot table per enemy.
- **Item tags** (`rules.json`): `#water` = small_bottled_water, bottled_water, large_bottled_water, water_ration_small, water_ration; `#food` = cup_noodle, cat_bar, li_eat_snackbar, processed_meat, processed_cheese, ribwich, raw_meat, small_raw_meat, fat_meat, meat_scrap, morsel, small_morsel. NE drugs (`consumables.json`): caffeine_pill, smelling_salt, fanta_pill, dream_dust, nightmare_dust, pure_white_injector, black_injector, large_purple_injector, pink_injector.
- **Ledger / reputation**: `ledger_log` (`rules.json`) first-match `night_log` cases; `rep_book` lower level `n: "25 * run.ledger_mercy - 25 * run.rep_robbed"` and black market `n: "25 * run.rep_paid - …"` (`kit.json` `run_end`); `rep_settle` draws only when `n != 0`.
- **Memory** (EF `docs/memory.md` § When it is saved): "A write goes into the save straight away", and `ef-sim` keeps one store per run, so a `memory.` write is readable later the same night. Anything meant to count earlier nights only must be written at `run_end` (which runs on every ending, knock-outs included).
- **Game values** (`unitValue` in the decompile's item factories; re-checked raw_meat 159, ribwich 150, cup_noodle 20, water_ration 30, dream_dust 18, nutrifruit 12, bottles 5/4/9 with `InitLiquidContainerItem` capacity 750/450/2000). A liquid container adds `current volume / 100` (`LiquidContainerHelper.GetLiquidContainerValue`), so a full plain bottle is worth container + capacity/100. The peddler pays 80% of value; the player's own shop sells at value + retail markup.

| Item | unitValue | Item | unitValue | Item | unitValue |
|---|---:|---|---:|---|---:|
| small_bottled_water (full) | 4 + 4 = 8 | processed_meat | 25 | meat_scrap | 12 |
| bottled_water (full) | 5 + 7 = 12 | processed_cheese | 20 | morsel | 30 |
| large_bottled_water (full) | 9 + 20 = 29 | ribwich | 150 | small_morsel | 15 |
| water_ration_small | 15 | raw_meat | 159 | caffeine_pill | 10 |
| water_ration | 30 | small_raw_meat | 65 | fanta_pill | 12 |
| cup_noodle | 20 | fat_meat | 40 | dream_dust | 18 |
| cat_bar | 15 | li_eat_snackbar | 17 | nightmare_dust | 36 |
| nutrifruit (T1 adds it to `#food`) | 12 | | | | |

- **T1 kits** (2611300305-trade-tools-keys-plan.md Step 7): `water` (kitchen knife, 3 bandages, `bottled_water ×3`, strips), `chem` (knife, bandages, `chem_scanner`, `bottled_water ×2`, `coffee_bean`; **no drug**), `ranch` (cleaver, `nutrifruit ×6`, pen, `rat ×2`), `fence` (heavy handmade pistol, 2 ammo, 3 keycards, 60 credits), `farm` (`water_ration_small ×2`, seeds). Orchestrator decision: T1 also adds `chem-dust` (`chem` + `dream_dust ×2`) with base rows; T3 reuses it. No T1/T2 row uses the `random` bot.
- **Sim** (`sim.json`): 82 rows on master (`runs[0..81]`, 2000 runs each, run at `--runs 4000`); named bots pick by choice id; `random` bot presses any offered option. Baseline seeds: Sump careful 999, Annex 1030, Foundry 1092. Kit `random2` (random bot, 13 rows) carries `bottled_water ×2`, `cup_noodle ×2`, `packet_red_cigarette ×2`, `green_injector ×2`; `hm-dose`/`smg-dose` (doser bots) carry all nine NE drugs. Bridge: `trade.opens true`, `lose_cash_up_to 29`.
- **matched.py**: every Annex row must be in `PAIRS` or `EXCLUDED` (else exit 2); `PAIRS` means feed the gate; ref table/digest arguments check a byte-identical prefix.

### Open Unknown verified: cart from a standoff, cart filter by tag

| Question | Verdict | Evidence |
|---|---|---|
| Can a cart open from a standoff? | **Yes** | `trade` is a generic effect (`ExpeditionFramework/src/Core/Builtins.cs` `RegisterTrade`); `ExpeditionRun.OpenTrade` only needs a stocked cart (`new_cart`) and `Bridge.OpenTrade`; no scene check. A choice with `stay` keeps the standoff open (`FinishAction`: `!stayInEvent` gates `EndEvent`); `on_close` runs from `FinishTrade` after the counters close and can `end_event` (`EndEvent` clears enemies, scene → room) or `fight_now`. |
| Can a cart filter what it buys by tag? | **No** | `src/Game/TradeCounter.cs` `CreateClient`: `created.clientBuyingTagList.Add("ALL_TYPE")`, unconditional; `CartDef`/`docs/items.md` § Trading have no buy filter. `pays_percent` is one number for every item and is clamped ≤ `asks_percent` (`ExpeditionRun.NewCart`). The game supports a filter: `StoreClient.IsClientBuyingThisItem` (decompile) checks `clientBuyingTagList` (game type tags), public `clientBuyingIdList` (item ids) and the public `willAcceptItem` setter. |
| Can the sim measure a window sale? | **No** | `tools/EfSim/KitBridge.cs`: `OpenTrade` returns `bridge.trade.opens`; `CloseTrade` returns `Bought` empty and `CashChange = -random(0..lose_cash_up_to)`. `run.trade_cash > 0` never happens in `ef-sim`, so a Deal decided in `on_close` would never succeed in a row. |

Consequence → **handshake design**: Deal sells one unit with ordinary effects (`uses`, `consume`, `credits`, `check`), which the sim plays exactly; the window becomes an optional in-game extra after EF grows `buys`.

### Gate facts the design rests on (verified)

- **Found items are never carried in the sim**: `KitBridge.GiveItem` puts every given item on `ground`/`found`; `carried()` reads `Items()` = kit items only. Only kit contents can show a new button in existing rows.
- **A `when`-false pool event leaves draws identical**: `PackLoader.DefPool.Pick` filters by `When` before summing weights. **Room roll only** (found in execution, log Step 3 rework; revised 2026-12-02): the intel `rooms` slot picks from `pools.events` by position with no `when` (EF `IntelRoller.RollDay`, `src/Core/ExpeditionRun.cs`), so a new pool entry moves every forecast roll and every `intel` row; and `{ "event": { "scheduled": … } }` starts a forecast-scheduled event without its `when` (EF `src/Core/Builtins.cs` `event`).
- **Named bots ignore unknown buttons**: a rule picks only listed ids; an offered `deal` changes nothing for a bot without a `deal` rule. The `random` bot would press it → bag-tier stock must exclude every id the random kits carry (bottled_water, cup_noodle, packet_red_cigarette, green_injector).
- **Regulars only come from a sale**, which only the `trader` bot makes → greeting, orders and `round_stop`'s sales stay off in every other row (a forecast camp in an `intel` row meets the closed branch, Step 8A), including T1/T2 trade rows (some carry `#trade_stock`: `farm`'s rations, `chem-dust`'s dust; Deal is offered there, never pressed) and memory-carry rows.
- **`run_end` additions are inert without a sale**: `deal_remember` writes only when `run.deals + run.round_sales > 0` or `run.order_new > 0`, so no existing row writes new memory (the digest hashes memory).
- **ButcherHunt** extends NE's `night_base` and kits; it has no standoff and its kits hold no stock, so it can't reach Deal; it does run NE's `run_end`, which V15 covers.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | tags, stats, values, effects, ledger | `trade_stock`/`trade_meat`/`trade_drug` tags; `stock_price` + `stock_code` stats; `deal_*` values; `deal_sold`, `deal_order`, `deal_clear_order`, `deal_remember` effects; ledger case |
| `ExpeditionFramework/events.json` | standoff, interactions, events | standoff `enter` greeting; `deal`, `buy_out` choices; `round_sell` interaction; `round_stop` event |
| `ExpeditionFramework/areas.json` | area pools, intel | `round_stop` in Sump, Annex, Foundry `events` and the `rooms` slot's `good` |
| `ExpeditionFramework/kit.json` | `run_end` | lower-level `rep_book` adds `25 * run.rep_dealt`; `deal_remember` commits regulars and orders |
| `Localization/{en,ja,zh}.csv` | text | 28 keys each (20 dealing, 4 forecast card, 3 rumour, 1 closed camp) |
| `sim.json` | sim | `ranch-meat` kit, `trader` bot, 12 trader rows + 1 Annex fence reference row, tally names, `expect.offered` |
| `tools/matched.py` | gate | 4 Annex rows in `EXCLUDED` |
| `docs/{rules,reputation,ledger,lockdowns,balance,testing}.md` | docs | Dealing rules, numbers, rows |

### Dependencies

- **Requires:** (1) NE T1 plan closed on `master` (trade kits `water`, `chem-dust`, `ranch`, `fence` in `sim.json`). Execution order fixed by the orchestrator: T1, T2 phase 1, T2 phase 2, then this plan. (2) NE T2 plan closed on `master` with `val.trade_water_merchant`, `val.trade_apprentice`, `val.trade_rancher`, `val.trade_chemist`, `val.trade_fence` (names `val.trade_<scenario id>`, as EF 2611300256-game-start-reads-plan.md's Notes propose) — T2 is two plans: 2611300304-trade-eye-first-three-plan.md (water merchant, rancher, chemist) and 2611300304-trade-eye-other-six-plan.md (`fence`, `apprentice`, …); both must be closed. T1 is 2611300305-trade-tools-keys-plan.md (kit names per A1). (3) EF 2611300256-game-start-reads-plan.md closed on EF `main` (E1 `game.start.ID`, E5 `"game": { "start.X": 1 }` row pins) and an `ef-sim` built from it. (4) Patrol change on NE `master` (`bf11eac`, landed).
- **Blocks:** follow-up "Deal counter" NE plan (after the EF `carts.buys` plan); T5 commissions (orders are its seed).

### Constraints

- No reflection; NE data only. Serialize with other NE plans on the same files (T1, T2 before; lockdown NE content after or non-overlapping).
- Q6: Deal is a new standoff action; talk/trade odds unchanged; Nerve/Steel never applies to `deal`, `buy_out` or `sell` (keep them out of steady-nerve's list when that plan runs). User ruling 1c-3: the shipped docs don't mention Nerve (none ships); the steady-nerve plan's docs state it.
- Q1: trade identity read only through `val.trade_X`; access through the bag.
- Text: en/ja/zh native, terse, "people, not monsters"; placeholders identical; values bare, quoted only for edge spaces (commas stay bare: EF lint warns on wrapping quotes the game removes; user ruling 1c-2 as reversed).
- Source hygiene: comments name the rejected alternative and its consequence; no projex ids, step numbers or row-index-free claims in source.

### Assumptions (verify in Step 0)

- A1 T1 kits as in Context § T1 kits: `chem-dust` (T1's, with `dream_dust ×2`) exists; `water` carries `bottled_water ×3`; `fence` a gun and 60 credits; `ranch` no meat. Step 0 confirms against `sim.json`; if a name differs, substitute in Step 7 and record. T3 never defines `chem-dust` (a duplicate `kits` key).
- A2 T2 value names as in Dependencies (2). If T2 used other names, substitute everywhere `val.trade_*` appears below.
- A3 E5 row pin key is `"game": { "start.<scenario id>": 1 }` and makes `game.start.<id>` read 1 in that row.
- A4 `val.*` expressions that read `item.` evaluate with the option's item in scope (as `info` args already do) and inside `uses.order`.
- A5 `set_text` accepts the text path `item.name` and `run.$deal_item`.
- A6 No T1/T2 row uses the `random` bot (true of the T1/T2 plans as written); if one does at execution, its digest moves under this plan — explain it in the log rather than redesign.
- A7 `run_end` effects can read `run.area_no`, `run.$` text and write `memory.` (NE's `run_end` already writes `memory.rep_last_area` from `run.area_no`).

### Impact Analysis

- **Direct:** standoff choice list (2 new, hidden unless conditions hold), 1 new event in 3 pools (and the rooms forecast slot, Step 8A), rep_book expression, ledger cases.
- **Adjacent:** `bait`/`feed` (also food): unchanged; Deal sells, bait throws. `hand_back` (claimant): Deal off while a claimant stands. Rival: Deal off. Talk_down: unchanged.
- **Downstream:** T5 commissions can read `memory.ne_order_*`; steady-nerve must leave the three new ids out of its list; the Deal counter follow-up (the next plan, user ruling 1d) adds a `trade` after a successful Deal, and the black lamp as the fence's call for sellers.

---

## Implementation

### Overview

Data first (tags, prices, values, effects), then the standoff, then the round stop, then ledger/rep, text, a gate proof on the unchanged rows, then sim rows and the safety evaluation, then docs and builds. Steps 1–5 change nothing a pre-existing row plays (a Deal button may be offered to a careful row carrying stock, never pressed; offered options are not digested); Step 6 proves it before any new row exists. **Revised 2026-12-02:** Steps 0–8 ran (Step 8 Escalated on fence rows 135 and 138); the user rulings (Revision Log) add Step 8A (the camp into the event pools, forecastable; moves only the `intel` rows, by ruling) and Step 8B (re-baseline, Annex fence reference row, safety re-read), then Step 9 (finish docs) and Step 10 (re-run builds and checks).

### Safety target (decided default, carried here)

Measured at `--runs 4000` on the same seeds, against rows read from the same run (balance.md's table is older than the current rows):

| Bound | Rule | Reference rows (by label) |
|---|---|---|
| **Ceiling (pass/fail)** | Each new row: KO% ≥ KO% of that area's SMG careful row, and clear% ≤ its clear% (a trader is never safer than an SMG) | Sump `smg` careful (`runs[4]`), Annex `smg-5med` careful (`runs[6]`), Foundry `smg-5med` careful (`runs[8]`) |
| **Ceiling, Sump extra** | Sump new rows: clear% ≤ handmade careful clear% + 10.0 **and** KO% ≥ handmade careful KO% − 3.0 (brief: "near the handmade pistol", not merely "less safe than an SMG") | Sump `handmade` careful (`runs[3]`) |
| **Ceiling, fence rows** (2026-12-02, user ruling 1a) | Rows with the `fence` kit (Buy them out; Deal never offered there): KO% ≥ KO% of the same kit's no-dealing careful row (same area, seed and `start.fence` pin), in place of the SMG KO bound and the Sump KO lower bound. ~~The clear% bounds stay.~~ KO only: clear% is free (user follow-up 2026-12-02: "fence checked on knockouts only"). Buy them out must not make the fence safer than the fence without it | Sump `runs[126]`, Foundry `runs[127]`, Annex: reference row `N+12` (Step 8B) |
| **Floor (target)** | Sump: KO% ≤ handmade careful KO% + 3.0 and clear% ≥ handmade careful clear% − 10.0 (brief: "near 47.5% / 8%"). Annex/Foundry: KO% ≤ SMG careful KO% + 10.0 ("survive like a gun, clear less"). Sump miss accepted (user ruling 1b) | as above |

Tuning when a **ceiling** fails, in this order, re-running after each: `val.deal_dc` 6 → 7 → 8; regulars DC 3 → 5; cap Deals at 2 a night (`run.deals < 2` in `deal`'s `when`). A **floor** is not tuned for: Deal stays at bribe's DC or harder. The imagine doc (§ Challenges) says Deal "must not be a fifth button with the same odds. Its difference: it *pays* instead of costing, takes bag space instead of credits, and leaves someone who remembers"; DC 6 rests on those three differences (it pays at least game value, it spends carried stock, it leaves regulars), so making it likelier than a bribe as well is ruled out. ~~**A floor miss is an open result, not a deferral:** T3 is the last stage the human asked for and the brief judges the target on the cumulative T1–T3 result, so the execution log flags the miss with the numbers and the executor reports it to the orchestrator for the user's decision (accept, retarget, or ask for T4/T7); the plan still closes.~~ **Superseded 2026-12-02 (user ruling 1b):** the Sump floor miss (Step 8: 18–27% cleared, 15–17% KO against handmade 47.4 / 9.1) is accepted; T4 (seams) carries the reward side. Floor results are still reported (log, balance.md), not flagged.

### Step 0: Preconditions and base capture

**Objective:** confirm dependencies; capture base outputs for the gate proof.
**Confidence:** High
**Depends on:** None

**Files:** none (scratch `<S>` = this plan's own scratch folder).

**Changes:**
1. `git -C <repo-root> log --oneline -30 master` shows the T1 and T2 closes (`Projex:` trailers naming their plans) and `bf11eac`; EF `main` log shows the 2611300256-game-start-reads close.
2. Create the worktree: `projex-worktree <repo-root> projex/2611300304-trade-deal master` → `<work-root>`.
3. Build `ef-sim` from EF `main` (`dotnet build tools/EfSim -c Release` in EF) → `$sim` = its `ef-sim.dll`.
4. Record A1–A3, A6: `git -C <work-root> grep -n "val.trade_\|\"trade_" -- ExpeditionFramework/rules.json`; list `sim.json` kit names and rows from T1/T2 (`"game": { "start.` rows), row count `N`, the random-bot rows' kits.
5. Base: `dotnet $sim run <work-root> --runs 4000 --digest --tally | Set-Content -Encoding utf8 <S>/base-run.txt`; `dotnet $sim lint <work-root> --strict | Set-Content -Encoding utf8 <S>/base-lint.txt`; `python tools/matched.py sim.json <S>/base-run.txt` → record the gate value.
6. ButcherHunt base (`<BH>` = `<repo-root>/../ButcherHunt`): `dotnet $sim lint <BH> --with <work-root> --strict | Set-Content -Encoding utf8 <S>/base-bh-lint.txt`; `dotnet $sim run <BH> --with <work-root> --digest | Set-Content -Encoding utf8 <S>/base-bh-run.txt`.

**Rationale:** the gate proof (Step 6) compares against this base, which already includes T1/T2 rows.
**Verification:** V0
**If this fails:** any dependency missing → stop, status Blocked, name the missing close.

---

### Step 1: Stock tags, prices, values, effects

**Objective:** the data every later step reads.
**Confidence:** High (shapes exist in NE); Medium on A4/A5.
**Depends on:** Step 0

**Files:** `ExpeditionFramework/rules.json`

**Changes:**

`item_tags` — add after `"lottery"`:

```json
    // Trade stock: what people below buy from a trader who carries it down (the Deal standoff action, the night
    // round's camp; rules.md § Dealing). Leaves out the pocket goods a usual night kit already holds (a bottle of
    // water, cup noodles): listing them would put Deal on every player with the usual bottle, the random-player
    // balance rows included, and move them. Those sell only as a trade's own goods (val.deal_own). Smokes stay the
    // standoff's smokes action; medicine and injectors are not stock.
    "trade_stock": [
      "small_bottled_water", "large_bottled_water", "water_ration_small", "water_ration",
      "cat_bar", "li_eat_snackbar", "processed_meat", "processed_cheese", "ribwich",
      "raw_meat", "small_raw_meat", "fat_meat", "meat_scrap",
      "caffeine_pill", "fanta_pill", "dream_dust", "nightmare_dust"
    ],
    "trade_meat": ["raw_meat", "small_raw_meat", "fat_meat", "meat_scrap"],
    "trade_drug": ["caffeine_pill", "fanta_pill", "dream_dust", "nightmare_dust"],
```

`item_stats` — add one `stock_price` and one `stock_code` per id (merge into an existing entry if the id already has one):

```json
    // stock_price: what one unit is worth to people below, in credits: the game's own value for the item (unitValue;
    // a plain bottle also counts its water, full). EF reads a game price only for weapons (items.md, What the game
    // reports), so the pack copies the value here. Pricing below it would make a Deal hand over a 159-credit raw meat
    // for 16, a bribe that costs stock. stock_code: a number per item, so an order is for the item, not its kind.
    "small_bottled_water": { "stock_price": 8, "stock_code": 1 }, "bottled_water": { "stock_price": 12, "stock_code": 2 }, "large_bottled_water": { "stock_price": 29, "stock_code": 3 },
    "water_ration_small": { "stock_price": 15, "stock_code": 4 }, "water_ration": { "stock_price": 30, "stock_code": 5 },
    "cup_noodle": { "stock_price": 20, "stock_code": 6 }, "cat_bar": { "stock_price": 15, "stock_code": 7 }, "li_eat_snackbar": { "stock_price": 17, "stock_code": 8 },
    "processed_meat": { "stock_price": 25, "stock_code": 9 }, "processed_cheese": { "stock_price": 20, "stock_code": 10 }, "ribwich": { "stock_price": 150, "stock_code": 11 },
    "raw_meat": { "stock_price": 159, "stock_code": 12 }, "small_raw_meat": { "stock_price": 65, "stock_code": 13 }, "fat_meat": { "stock_price": 40, "stock_code": 14 }, "meat_scrap": { "stock_price": 12, "stock_code": 15 },
    "morsel": { "stock_price": 30, "stock_code": 16 }, "small_morsel": { "stock_price": 15, "stock_code": 17 }, "nutrifruit": { "stock_price": 12, "stock_code": 18 },
    "caffeine_pill": { "stock_price": 10, "stock_code": 19 }, "fanta_pill": { "stock_price": 12, "stock_code": 20 }, "dream_dust": { "stock_price": 18, "stock_code": 21 }, "nightmare_dust": { "stock_price": 36, "stock_code": 22 },
```

(22 ids: the 17 of `trade_stock`, plus bottled_water, cup_noodle, morsel, small_morsel and nutrifruit, which sell only as a trade's own goods. An `#food`/`#water` id with no `stock_price` (another pack's) is kept off the counter by the select filters' `stock_price > 0` guard. Prices are Context § Game values; D5 records the choices.)

`values` — add after `"bribe"`:

```json
    // Who buys: a group of people (no boss, no rival, nobody come to claim what you took) outside the Commissary,
    // where the guards are on shift and the food is the job.
    "deal_buyers": "count_enemies() > 0 && all_enemies(target.#human) && !any_enemy(target.#boss) && !any_enemy(target.#rival) && !run.claimant && !run.commissary",
    // Their purse: twice what they would drop, so a lookout has 8, a scav 20, an Annex looter 60, a welder 100.
    "deal_purse": "sum_enemies(target.drop_credits) * 2",
    // A trade's own goods fetch 150% of their value: people pay for water the water merchant tested, the apprentice's
    // shelf, the rancher's meat, the chemist's cook. One premium in every area (no area demand table): the purse cap
    // already sets what each area can pay. Read through val.trade_X only.
    "deal_own": "(val.trade_water_merchant && item.#water) || (val.trade_apprentice && item.#food) || (val.trade_rancher && item.#trade_meat) || (val.trade_chemist && item.#trade_drug)",
    "deal_unit": "item.stock_price * (val.deal_own ? 150 : 100) / 100",
    "deal_pay": "min(val.deal_purse, val.deal_unit)",
    "deal_stock": "carried(#trade_stock) + (val.trade_water_merchant ? carried(#water) : 0) + (val.trade_apprentice ? carried(#food) : 0)",
    // Regulars and orders read memory, which only run_end writes (deal_remember): a sale tonight counts from the next
    // night. Writing memory at the sale instead would make every later Deal that night DC 3, easier than a bribe.
    "regulars_here": "run.area_no == 1 ? memory.ne_regulars_sump : run.area_no == 2 ? memory.ne_regulars_annex : run.area_no == 3 ? memory.ne_regulars_foundry : 0",
    "order_here": "run.area_no == 1 ? memory.ne_order_sump : run.area_no == 2 ? memory.ne_order_annex : run.area_no == 3 ? memory.ne_order_foundry : 0",
    // Bribe's DC: Deal pays where a bribe costs, so it must not also be likelier. Regulars from an earlier night: 3.
    "deal_dc": "val.regulars_here > 0 ? 3 : 6",
    "order_bonus": "20",
    // The fence pays 40% of a group's street value, a drop being worth about twice its drop_credits.
    "buyout_price": "max(5, sum_enemies(target.drop_credits) * 2 * 40 / 100)",
```

`effects` — add after `ledger_log`:

```json
    // A Deal that went through: run.deal_paid, run.deal_code and run.$deal_item are set by the choice before the unit
    // is handed over.
    "deal_sold": [
      { "credits": "run.deal_paid" },
      { "add": { "var": "run.deals", "value": 1 } },
      { "add": { "var": "run.deal_credits", "value": "run.deal_paid" } },
      { "add": { "var": "run.rep_dealt", "value": 1 } },
      { "add": { "var": "run.ledger_dealt", "value": 1 } },
      { "say": { "text": "ne_deal_ok", "args": ["run.$deal_item", "run.deal_paid"], "tone": "good" } },
      { "deal_order": {} }
    ],
    // An order is for one item (stock_code), placed by regulars from an earlier night. Filling it clears memory at
    // once, so a second unit tonight can't fill it again. A new order waits in run.order_new until run_end, so it
    // can't be asked and filled on the same night.
    "deal_order": [ { "cond": [
      { "when": "val.order_here > 0 && val.order_here == run.deal_code", "do": [
        { "credits": "val.order_bonus" },
        { "add": { "var": "run.deal_credits", "value": "val.order_bonus" } },
        { "add": { "var": "run.orders_filled", "value": 1 } },
        { "say": { "text": "ne_deal_order_done", "args": ["run.$deal_item", "val.order_bonus"], "tone": "good" } },
        { "deal_clear_order": {} }
      ] },
      { "when": "val.order_here == 0 && val.regulars_here > 0 && run.order_new == 0", "do": [
        { "set": { "var": "run.order_new", "value": "run.deal_code" } },
        { "set_text": { "var": "run.$order_new", "value": "run.$deal_item" } },
        { "say": { "text": "ne_deal_order_asked", "args": ["run.$deal_item"] } }
      ] }
    ] } ],
    // Memory names are fixed, so each area writes its own.
    "deal_clear_order": [ { "cond": [
      { "when": "run.area_no == 1", "do": [ { "set": { "var": "memory.ne_order_sump", "value": 0 } } ] },
      { "when": "run.area_no == 2", "do": [ { "set": { "var": "memory.ne_order_annex", "value": 0 } } ] },
      { "when": "run.area_no == 3", "do": [ { "set": { "var": "memory.ne_order_foundry", "value": 0 } } ] }
    ] } ],
    // run_end: a night with a sale here adds one to the area's regulars, and a placed order is written down. Both
    // are skipped on a night without a sale, so no other night writes these names.
    "deal_remember": [
      { "if": { "when": "run.deals + run.round_sales > 0", "then": [ { "cond": [
        { "when": "run.area_no == 1", "do": [ { "add": { "var": "memory.ne_regulars_sump", "value": 1 } } ] },
        { "when": "run.area_no == 2", "do": [ { "add": { "var": "memory.ne_regulars_annex", "value": 1 } } ] },
        { "when": "run.area_no == 3", "do": [ { "add": { "var": "memory.ne_regulars_foundry", "value": 1 } } ] }
      ] } ] } },
      { "if": { "when": "run.order_new > 0", "then": [ { "cond": [
        { "when": "run.area_no == 1", "do": [ { "set": { "var": "memory.ne_order_sump", "value": "run.order_new" } }, { "set_text": { "var": "memory.$ne_order_sump", "value": "run.$order_new" } } ] },
        { "when": "run.area_no == 2", "do": [ { "set": { "var": "memory.ne_order_annex", "value": "run.order_new" } }, { "set_text": { "var": "memory.$ne_order_annex", "value": "run.$order_new" } } ] },
        { "when": "run.area_no == 3", "do": [ { "set": { "var": "memory.ne_order_foundry", "value": "run.order_new" } }, { "set_text": { "var": "memory.$ne_order_foundry", "value": "run.$order_new" } } ] }
      ] } ] } }
    ],
```

`ledger_log` — insert after the `run.ledger_mercy >= 1` case:

```json
        { "when": "run.ledger_dealt >= 1", "text": "ne_ledger_log_dealt" },
```

**Rationale:** a handshake sale is plain effects the sim plays exactly (Context § verified unknowns). Prices are the game's `unitValue`, so a sale never pays less than the item is worth (D5). Purse from `drop_credits` keeps Deal no richer than robbing them. Memory is written only at `run_end`, so regulars, orders and the round are earlier-night effects (C3, C4); the run vars it reads (`run.deals`, `run.round_sales`, `run.order_new`) are 0 on every night without a sale, so no existing row writes a new memory name.
**Verification:** V1, V2 (after Step 5 text), V6
**If this fails:** revert `rules.json` to base (`git -C <work-root> checkout -- ExpeditionFramework/rules.json`).

---

### Step 2: Deal and Buy them out in the standoff; regulars greeting

**Objective:** the two standoff actions and the line regulars open with.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/events.json`

**Changes:**

`standoff` — add `enter` after `"scene": "standoff",`:

```json
      // Regulars (a night with a sale here, before tonight) know you, and say what they asked for. The count is
      // written at night's end, so the line starts the night after a first sale and never on a night that dealt nothing.
      "enter": [ { "if": { "when": "val.regulars_here > 0 && val.deal_buyers && val.deal_stock > 0", "then": [
        { "say": { "cases": [
          { "when": "run.area_no == 1 && memory.ne_order_sump > 0", "text": "ne_deal_regular_order", "args": ["memory.$ne_order_sump"] },
          { "when": "run.area_no == 2 && memory.ne_order_annex > 0", "text": "ne_deal_regular_order", "args": ["memory.$ne_order_annex"] },
          { "when": "run.area_no == 3 && memory.ne_order_foundry > 0", "text": "ne_deal_regular_order", "args": ["memory.$ne_order_foundry"] },
          { "text": "ne_deal_regular" }
        ], "tone": "good" } }
      ] } } ],
```

`standoff.choices` — insert after `bribe`:

```json
        // Deal: sell one unit of stock to the people in front of you. The unit is handed over on the press, as a bribe's
        // credits are; on bribe's DC they pay and go, else they want the rest and it is a fight. Nerve never steadies it
        // (talk and trade stay as they are).
        {
          "id": "deal", "label": "ne_action_deal", "group": "tactics",
          "info": [ { "icon": "item" }, { "text": "ne_action_deal_info", "args": [ "item.name", "val.deal_pay" ] } ],
          "when": "val.deal_buyers && val.deal_purse > 0",
          "uses": {
            // Only what they can afford at its value; the dearest of those, so one unit fetches the most it can.
            "select": { "all": [
              { "any": [ "#trade_stock", { "all": [ "#water", { "when": "val.trade_water_merchant" } ] }, { "all": [ "#food", { "when": "val.trade_apprentice" } ] } ] },
              { "when": "item.stock_price > 0 && item.stock_price <= val.deal_purse" }
            ] },
            "each": false, "order": "-val.deal_unit"
          },
          "do": [
            { "set": { "var": "run.deal_paid", "value": "val.deal_pay" } },
            { "set": { "var": "run.deal_code", "value": "item.stock_code" } },
            { "set_text": { "var": "run.$deal_item", "value": "item.name" } },
            { "consume": 1 }
          ],
          "check": {
            "die": 20, "dc": "val.deal_dc",
            "success": [ { "win_cue": {} }, { "deal_sold": {} } ],
            "failure": [ { "fail_cue": {} }, { "say": { "text": "ne_deal_fail", "args": ["run.$deal_item"], "tone": "bad" } }, { "fight_now": {} } ]
          }
        },
        // Buy them out (the fence): she pays for what they carry and they walk off lighter. Paid on success only: she
        // buys goods, she doesn't tip. It counts as paying people off (run.rep_paid), so the black market hears of it
        // as it does of a bribe.
        {
          "id": "buy_out", "label": "ne_action_buy_out", "group": "tactics",
          "info": [ { "text": "ne_action_buy_out_info", "args": [ "val.buyout_price" ] } ],
          "when": "val.trade_fence && val.deal_buyers && run.credits >= val.buyout_price",
          "check": {
            "die": 20, "dc": 6,
            "success": [ { "win_cue": {} },
              { "set": { "var": "run.buyout_paid", "value": "val.buyout_price" } },
              { "credits": "-run.buyout_paid" },
              { "for_each": { "do": [ { "give_loot": { "drops_of": "target" } } ] } },
              { "add": { "var": "run.buyouts", "value": 1 } },
              { "add": { "var": "run.rep_paid", "value": 1 } },
              { "say": { "text": "ne_buy_out_ok", "args": ["run.buyout_paid"], "tone": "good" } }
            ],
            "failure": [ { "fail_cue": {} }, { "say": { "text": "ne_buy_out_fail", "tone": "bad" } }, { "fight_now": {} } ]
          }
        },
```

**Rationale:** `uses.consume` 0 + explicit `consume` after the reads, so the unit's price, code and name are read before a last unit disappears. Bribe's DC: the imagine doc (§ Challenges) says Deal "must not be a fifth button with the same odds" and names its difference as paying instead of costing, bag space instead of credits, and someone who remembers; DC 6 rests on those three, so it is not also likelier. The `stock_price ≤ purse` guard makes every sale pay at least the unit's game value (D5), which is what keeps the "pays" difference real. Buy them out's `run.rep_paid` is the bribe's black-market booking (L4 in C6 and the docs).
**Verification:** V2, V3, V6
**If this fails:** revert `events.json`.

---

### Step 3: The night round stop

**Objective:** a camp that buys your stock, once regulars exist in the area.
**Confidence:** High
**Depends on:** Step 2

**Files:** `ExpeditionFramework/events.json`, `ExpeditionFramework/areas.json`

**Changes:**

`events.json` `interactions` — add after `move_on`:

```json
    // One sale at the night round's camp: repeats until the stock or the camp's purse runs out.
    "round_sell": {
      "id": "sell", "label": "ne_round_sell", "group": "supplies",
      "info": [ { "icon": "item" }, { "text": "ne_round_sell_info", "args": [ "item.name", "min(run.round_purse, val.deal_unit)" ] } ],
      "when": "run.round_purse > 0",
      "uses": {
        "select": { "all": [
          { "any": [ "#trade_stock", { "all": [ "#water", { "when": "val.trade_water_merchant" } ] }, { "all": [ "#food", { "when": "val.trade_apprentice" } ] } ] },
          { "when": "item.stock_price > 0 && item.stock_price <= run.round_purse" }
        ] },
        "each": false, "order": "-val.deal_unit"
      },
      "do": [
        { "set": { "var": "run.deal_paid", "value": "min(run.round_purse, val.deal_unit)" } },
        { "set_text": { "var": "run.$deal_item", "value": "item.name" } },
        { "consume": 1 },
        { "credits": "run.deal_paid" },
        { "add": { "var": "run.round_purse", "value": "-run.deal_paid" } },
        { "add": { "var": "run.round_sales", "value": 1 } },
        { "add": { "var": "run.deal_credits", "value": "run.deal_paid" } },
        { "add": { "var": "run.rep_dealt", "value": 1 } },
        { "add": { "var": "run.ledger_dealt", "value": 1 } },
        { "say": { "text": "ne_round_sold", "args": ["run.$deal_item", "run.deal_paid"], "tone": "good" } },
        { "cond": [
          { "when": "run.round_purse > 0", "do": [ { "stay": {} } ] },
          { "do": [ { "say": "ne_round_dry" } ] }
        ] }
      ]
    },
```

`events.json` `events` — add after `peddler`:

```json
    // The night round: people who can't come up to the shop wait for the trader who sold to them before. Possible only
    // with regulars in this area from an earlier night (run_end writes them) and stock carried, so a save that never
    // dealt here never meets it, the night of a first sale doesn't either, and the area's other events keep their odds.
    "round_stop": {
      "when": "val.regulars_here > 0 && val.deal_stock > 0 && !run.round_done",
      "enter": [
        { "set": { "var": "run.round_done", "value": 1 } },
        { "set": { "var": "run.round_purse", "value": "run.tip * 2" } },
        { "say": { "cases": [
          { "when": "run.area_no == 2", "text": "ne_round_intro_annex" },
          { "when": "run.area_no == 3", "text": "ne_round_intro_foundry" },
          { "text": "ne_round_intro_sump" }
        ] } }
      ],
      "choices": [ { "use": "round_sell" }, { "use": "move_on" } ]
    }
```

`areas.json` — append `"round_stop"` to `pools.events` of `ne_sump`, `ne_annex`, `ne_foundry` (Commissary unchanged).

**Rationale:** a stop instead of a find (imagine doc § T3 night rounds); `stay` per sale as the peddler's food trade does. Purse `run.tip * 2`: Sump 50, Annex 120, Foundry 160 — a bag of stock sells, not a warehouse. The `stock_price ≤ run.round_purse` guard ends the round when the purse can't pay a unit's value, instead of a last sale at a loss. A round sale doesn't fill orders (an order is the standoff's). **Revised 2026-12-02:** execution moved the camp out of the pools into a `room_table` `cond` (3c225ec; log § Deviations), since the forecast's rooms slot reads `pools.events`; user ruling 1c-1 restores the pool entry as written here, forecastable. Step 8A undoes the `cond` and adds the card, the rumours and the closed branch.
**Verification:** V2, V3, V6
**If this fails:** revert both files.

---

### Step 4: Remember the night; lower-level standing from dealing

**Objective:** regulars and orders are committed at night's end; sales count toward the lower level through the existing weekly budget and settle.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/kit.json`

**Changes:**

`run_end` — insert after the `memory.ledger_debts` add (before the week reset):

```json
          // Regulars and orders count from the next night: written here, not at the sale (rules.json deal_remember).
          { "deal_remember": {} },
```

Lower-level `rep_book`:

```json
// Before:
          { "rep_book": { "$faction": "lower_level", "$short": "lower", "n": "25 * run.ledger_mercy - 25 * run.rep_robbed", "home": "run.turf_lower ? 15 : 0" } },
// After:
          // A sale below (Deal, the night round) counts as a kindness to the lower level, like a mercy.
          { "rep_book": { "$faction": "lower_level", "$short": "lower", "n": "25 * run.ledger_mercy - 25 * run.rep_robbed + 25 * run.rep_dealt", "home": "run.turf_lower ? 15 : 0" } },
```

**Rationale:** `run_end` runs on every ending, knock-outs included, so a sale on a night that ends in a knock-out still makes regulars (the sale happened, as the ledger's comment says of mercy and robbing). `deal_remember` writes nothing while `run.deals`, `run.round_sales` and `run.order_new` are 0, and `n` is unchanged while `run.rep_dealt` is 0, so every existing row (NE and ButcherHunt) keeps its memory and `rep_settle` draws.
**Verification:** V6
**If this fails:** revert `kit.json`.

---

### Step 5: Text en / ja / zh

**Objective:** 20 keys per locale.
**Confidence:** High
**Depends on:** Steps 1–3

**Files:** `Localization/en.csv`, `Localization/ja.csv`, `Localization/zh.csv` (append one block at the end of each, same order)

**Changes (en; ja/zh native equivalents, same placeholders; revised 2026-12-02: values bare as executed, ledger line "that night" as the other `ne_ledger_log_*` lines):**

```csv
ne_action_deal,Deal
ne_action_deal_info,{0}, for {1} credits
ne_deal_ok,They take the {0} and pay {1}. Nobody reaches for anything.
ne_deal_fail,They take the {0} and want the rest.
ne_deal_regular,They know your face. They sit back down before you've opened the bag.
ne_deal_regular_order,They know your face. First thing they ask: did you bring {0}?
ne_deal_order_asked,Bring {0} next time, they say. They'll pay for it.
ne_deal_order_done,{0}, as they asked. They add {1} for remembering.
ne_action_buy_out,Buy them out
ne_action_buy_out_info,{0} credits for what they carry
ne_buy_out_ok,You count out {0}. They empty their pockets and go.
ne_buy_out_fail,They'd rather take it off you.
ne_round_intro_sump,Smoke from the squatters' island. Someone waves: the trader, back again.
ne_round_intro_annex,In the cell block, families who never left. They've been waiting for you.
ne_round_intro_foundry,The strikers' kitchen, behind the slag heap. They kept a seat for you.
ne_round_sell,Sell
ne_round_sell_info,{0}, for {1} credits
ne_round_sold,{0} for {1}.
ne_round_dry,Nobody has anything left to pay with.
ne_ledger_log_dealt,You sold below that night. Some of them will remember the price.
```

(20 keys: exactly the keys Steps 1–3 name. V4 recounts.)

**Rationale:** voice matches `ne_bribe_ok`/`ne_trade_done`; ~~quoted values contain commas~~ values with commas stay bare (user ruling 1c-2, reversed 2026-12-02: EF's write-text-bare rule; lint `--strict` warns `wrapped in quotes, which the game removes`; `ne_ledger_log_greed` already writes commas bare).
**Verification:** V4, V5
**If this fails:** revert the three CSVs.

---

### Step 6: Gate proof on the unchanged rows

**Objective:** prove no pre-existing row moved before any new row exists.
**Confidence:** High
**Depends on:** Steps 1–5

**Files:** none

**Changes:** run `ef-sim` (V6) and lint (V7) on `<work-root>`; matched.py with the base as reference (V6).

**Rationale:** Context § Gate facts predicts identity; this measures it (imagine doc § Draws and digests: "Expected is not measured").
**Verification:** V6, V7
**If this fails:** find the moved row by digest diff; the cause is a kit carrying a bag-tier id (A6) or an unguarded read; fix the guard, never re-baseline.

---

### Step 7: Sim — `trader` bot, kit, rows, tallies

**Objective:** measure Deal, Buy them out and the round.
**Confidence:** Medium (row content depends on A1)
**Depends on:** Step 6

**Files:** `sim.json`, `tools/matched.py`

**Changes:**

1. Kit `ranch-meat`: T1's `ranch` kit items plus `{ "id": "fat_meat", "count": 2 }, { "id": "meat_scrap", "count": 2 }` (the rancher's meat, which T1's kit does not carry; cuts a purse can pay for at value, D5: raw meat at 159 would need a group dropping 80 credits and the row would mostly measure Deal's absence). The chem rows use T1's `chem-dust` (T1's `chem` + `dream_dust ×2`, orchestrator decision); this plan does not define it.
2. Bot `trader`: a copy of `careful` with two rules more — `{ "when": "val.scene.standoff", "pick": ["deal", "buy_out"] }` right after careful's `val.scene.standoff && val.loaded == 0` reload rule, and `{ "when": "val.scene.event", "pick": ["sell"] }` right before careful's first `val.scene.event` rule (`spare`, `search`).
3. Rows, appended after the last row (`N` = row count from Step 0), all `"bot": "trader"`, `"runs": 2000`:

```json
    { "area": "ne_sump", "kit": "water", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.water_merchant": 1 } },
    { "area": "ne_sump", "kit": "chem-dust", "bot": "trader", "runs": 2000, "seed": 999 },
    { "area": "ne_sump", "kit": "chem-dust", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.chemist": 1 } },
    { "area": "ne_sump", "kit": "ranch-meat", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.rancher": 1 } },
    { "area": "ne_sump", "kit": "fence", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.fence": 1 } },
    { "area": "ne_annex", "kit": "water", "bot": "trader", "runs": 2000, "seed": 1030, "game": { "start.water_merchant": 1 } },
    { "area": "ne_annex", "kit": "chem-dust", "bot": "trader", "runs": 2000, "seed": 1030, "game": { "start.chemist": 1 } },
    { "area": "ne_annex", "kit": "fence", "bot": "trader", "runs": 2000, "seed": 1030, "game": { "start.fence": 1 } },
    { "area": "ne_foundry", "kit": "water", "bot": "trader", "runs": 2000, "seed": 1092, "game": { "start.water_merchant": 1 } },
    { "area": "ne_foundry", "kit": "chem-dust", "bot": "trader", "runs": 2000, "seed": 1092, "game": { "start.chemist": 1 } },
    { "area": "ne_foundry", "kit": "fence", "bot": "trader", "runs": 2000, "seed": 1092, "game": { "start.fence": 1 } },
    { "area": "ne_sump", "kit": "water", "bot": "trader", "runs": 2000, "seed": 3101, "game": { "start.water_merchant": 1 },
      "memory": { "carry": true, "expect": { "ne_regulars_sump": { "min": 1 } } } }
```

4. `tally`: append `"deals", "deal_credits", "buyouts", "round_sales", "orders_filled"`.
5. `expect.offered`: append `"deal", "buy_out", "sell"`.
6. `tools/matched.py` `EXCLUDED`: add the three Annex rows' indices (`N+5`, `N+6`, `N+7`) with reason `"trade row (dealing): own information block, not a gate row"`; if T1 added a trade-row information list, append these 12 rows there too.

**Rationale:** separate bot keeps T1/T2 rows (careful, same kits) as the "without Deal" twins on the same seeds; the carry row is the only one where regulars, orders and the round can happen, since they start the night after a sale; the 11 single-night rows start with empty memory and must show `round_sales` 0 (V8, the proof that a sale doesn't ease its own night).
**Verification:** V8, V9, V10
**If this fails:** revert `sim.json` and `tools/matched.py`.

---

### Step 8: Safety evaluation and tuning

**Objective:** apply § Safety target; tune only for the ceiling.
**Confidence:** Medium (outcome unknown)
**Depends on:** Step 7

**Files:** `ExpeditionFramework/rules.json` (`deal_dc`, only if tuning), `ExpeditionFramework/events.json` (`deal` `when`, only for the per-night cap)

**Changes:** read cleared% / KO% of the 12 new rows and the reference rows (`runs[3]`, `[4]`, `[6]`, `[8]`, plus T1's same-kit careful rows (`chem-dust` included) and the knife careful rows `[10]`, `[11]`) from `<S>/run.txt`, with each new row's `deals`, `deal_credits` per run, `buyouts` and `round_sales`; write the table into the execution log; if any ceiling fails (Sump KO lower bound included), apply the next tuning knob and re-run V6–V11 and V15. If a Sump row is below the KO lower bound (far safer than handmade), the same knobs apply: it means Deal is too easy.

**Rationale:** brief: trade nights need a ceiling as well as a floor; ~~the floor is the cumulative T1–T3 target, so its result goes to the user rather than to later ideas~~ the floor is reported, and the Sump miss is accepted with T4 carrying the reward side (user ruling 1b).
**Verification:** V11, judgment J1
**If this fails:** after all three knobs and a ceiling still fails → status Escalated with the table (a design question: Deal too strong at any DC). A floor miss is not a failure of this step and is not tuned for: ~~the log flags it as an open result with the table, and the executor's report to the orchestrator names it for the user (T3 is the last stage asked for; the target is judged on T1–T3 together)~~ the log records it with the table (Sump miss accepted, user ruling 1b).
**Executed 2026-11-30:** Escalated: fence rows 135 (Sump KO 3.0 < 6.1) and 138 (Annex KO 15.5 < SMG 16.4); the ladder acts on Deal only and the fence kit offers no Deal, so it was not applied. Resolved by user ruling 1a (fence rows against the fence kit's own no-dealing row, § Safety target); Step 8B re-reads every row.

---

### Step 8A: The camp joins the event pools, forecastable (added 2026-12-02)

**Objective:** user ruling 1c-1: `round_stop` in `pools.events` of the Sump, Annex and Foundry, with a forecast card and rumour lines in en/ja/zh; undo the room-roll `cond` (3c225ec).
**Confidence:** High on the data (rooms slot, `schedule`, `event` `scheduled` read in EF source); Medium on the forecast text.
**Depends on:** Step 8

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/events.json`, `ExpeditionFramework/areas.json`, `Localization/{en,ja,zh}.csv`

**Changes:**

1. `rules.json` `room_table`: the `run.total <= 7` branch back to its base form, 3c225ec's comment removed:

```json
          { "when": "run.total <= 7", "do": [ { "event": { "pool": "events" } } ] },
```

   Keep value `round_open` (3c225ec): `round_stop.when` stays `val.round_open` and item 3 reads it. Drop the `events.json` comment line "Started by the room roll (room_table, rules.json), not from pools.events."
2. `areas.json`: append `"round_stop"` to `pools.events` of `ne_sump`, `ne_annex`, `ne_foundry` (as Step 3; Commissary unchanged) and to the template's `rooms` slot `good` list. The room roll draws as before on nights without regulars (`DefPool.Pick` filters by `when`); the forecast slot doesn't (Context § Gate facts), so every `intel` row moves: by ruling, re-baselined in Step 8B.
3. `events.json` `round_stop` `enter`: the rooms card schedules its pick and a scheduled event starts without its `when`, so a forecast camp can meet a player with no regulars here, no stock, or tonight's round done. It buys nothing then (purse stays 0, so `sell` is not offered):

```json
      "enter": [ { "cond": [
        { "when": "val.round_open", "do": [
          { "set": { "var": "run.round_done", "value": 1 } },
          { "set": { "var": "run.round_purse", "value": "run.tip * 2" } },
          { "say": { "cases": [
            { "when": "run.area_no == 2", "text": "ne_round_intro_annex" },
            { "when": "run.area_no == 3", "text": "ne_round_intro_foundry" },
            { "text": "ne_round_intro_sump" }
          ] } }
        ] },
        // A camp the map forecast can be met by anyone: the rooms card names it whatever the player's regulars, and a
        // scheduled event starts without its when. Its people buy only from a trader they know who carries stock, once
        // a night; opening the purse here would let a first night sell at the round.
        { "do": [ { "say": "ne_round_closed" } ] }
      ] } ],
```

4. Text: 8 keys appended to each locale's Dealing block, same order; ja/zh native, no placeholders (the rooms slot has no `told_args`), values bare. en:

```csv
ne_round_closed,The camp watches you pass. Nothing changes hands tonight.
ne_forecast_round_stop_name,a night-round camp
ne_forecast_round_stop_title,A camp is waiting for its trader
ne_forecast_round_stop_desc,People who can't get up to the shops are cooking by a fire, with credits put by for a trader they know.
ne_forecast_round_stop_help,Bring: stock to sell. They buy only from a trader who has sold to them here before
rumour_ne_sump_rooms_round_stop,The squatters on the Sump island have a fire going tonight. Waiting on their trader, they said.
rumour_ne_annex_rooms_round_stop,The families still living in Annex Nine's cell block are waiting up for someone tonight. A trader, I heard.
rumour_ne_foundry_rooms_round_stop,The strikers' kitchen behind the Foundry slag heap is open tonight. They're keeping a seat for somebody who sells.
```

**Rationale:** user ruling 1c-1 (forecastable, overriding the room-roll deviation). The closed branch keeps C3/C4 ("regulars from an earlier night") true for a forecast camp: without it a stranger would be greeted as "the trader, back again" and could sell. The card's help line says who the camp buys from, so a card the player can't use still reads true.
**Verification:** V2, V3, V4, V5, J4
**If this fails:** `git -C <work-root> checkout HEAD -- ExpeditionFramework Localization`.

---

### Step 8B: Re-baseline, Annex fence reference row, safety re-read (added 2026-12-02)

**Objective:** measure the reworked pack; take the moved `intel` rows as the new base (ruling 1c-1); judge fence rows against their own no-dealing row (ruling 1a); record the floor (ruling 1b).
**Confidence:** Medium (the gate value moves with pairs (31, 52), (32, 53))
**Depends on:** Step 8A

**Files:** `sim.json`, `tools/matched.py`; `ExpeditionFramework/rules.json` / `events.json` only if a Deal row fails a ceiling (Step 8's ladder)

**Changes:**

1. `sim.json`: append the Annex fence reference row, the no-dealing twin of row `N+7` (Sump and Foundry have theirs: `runs[126]`, `runs[127]`); `tools/matched.py` `EXCLUDED` + `N+12` (reason `"trade row (dealing): fence reference, own information block"`):

```json
    { "area": "ne_annex", "kit": "fence", "bot": "careful", "runs": 2000, "seed": 1030, "game": { "start.fence": 1 } }
```

2. V6 → `<S>/run-8b.txt`, then V16: rows that moved against `<S>/base-run.txt` (Step 0) and `<S>/run-s7.txt` (Step 7) are only the `intel` rows (Step 0: 31–34, 52–53, 57, 64, 115, 117–120) and the carry row `N+11` (its camp now comes from the pool); `N..N+10` identical to Step 7. Log the moved rows and the new gate value. `run-8b.txt` is the base for everything after (Step 10).
3. V11 under the revised § Safety target on `run-8b.txt`: fence rows `N+4`, `N+7`, `N+10` against `runs[126]`, `N+12`, `runs[127]`; every other row as before. Table into the log (Step 8's columns), floor results included (Sump miss accepted, ruling 1b).
4. List the docs that quote a moved number for Step 9: `git -C <work-root> grep -n -e "+3.27" -e "intel" -- docs`.

**Rationale:** rulings 1a, 1b, 1c-1. Only the forecast slot reads the pool without `when`, so only `intel` rows (and the carry row, the one row with regulars) can move; anything else moving is a bug, not a re-baseline.
**Verification:** V6, V8, V10, V11, V15, V16, J1
**If this fails:** a non-`intel` row moved → find it by digest diff, fix the guard, never re-baseline it. Gate below +3.0 → status Escalated with the pair numbers (a forecast change, not Deal; nothing to tune here). A Deal row fails a ceiling → Step 8's ladder; a fence row fails its twin bound → Escalated with the table.

---

### Step 9: Docs

**Objective:** shipped docs carry the rules and the numbers.
**Confidence:** High
**Depends on:** Step 8B

**Files:** `docs/rules.md`, `docs/reputation.md`, `docs/ledger.md`, `docs/lockdowns.md`, `docs/balance.md`, `docs/testing.md`

**Changes:**
- `rules.md`: new `## Dealing` after `## The peddler`: who buys (`deal_buyers`), what sells (bag stock vs own goods, the pocket-goods rule and why), price (the game's value, own goods 150%) and purse (a unit sells only if they can pay its value), DC 6/3, failure, regulars (counted at night's end, so from the next night), orders (for one item, placed by regulars, fillable from the next night), Buy them out (and its black-market booking), the night round (in the event pools, forecast by the rooms card; a camp met without regulars or stock buys nothing); one premium in every area (D6); ~~Nerve never applies~~ (dropped 2026-12-02, user ruling 1c-3: no Nerve ships; the steady-nerve plan's docs state it).
- `reputation.md`: table rows "Sold below (Deal, the night round) | Lower level | +0.25 each" and "Bought them out (fence) | Black market | +0.25 each (`run.rep_paid`, as a bribe)".
- `ledger.md`: row "Dealt (`run.ledger_dealt`) | a Deal or a sale at the night round".
- `balance.md`: `## Trade nights: dealing` — Step 8's table, the target (floor/ceiling) and which bounds hold, tallies; prices are the game's `unitValue` (D5), Buy them out's black-market booking; ~~a floor miss named as an open result~~ the Sump floor miss named and accepted, T4 carrying the reward side (ruling 1b); fence rows judged on KO only against their no-dealing row, clear% free (ruling 1a, follow-up 2026-12-02); the gate value after Step 8B.
- `testing.md`: rows table line for `N..N+11` and `N+12` (Annex fence reference); § Special row notes `trader` (copy of `careful` + 2 rules; rules that never fire print `WARN … bots.trader[i] never picked an option`; only the two new rules must fire); matched `EXCLUDED` list; the `intel` rows re-baselined by the camp's pool entry (Step 8B).

**Status 2026-12-02:** done 2026-11-30 (log Step 9 partial): rules.md, reputation.md, ledger.md, lockdowns.md, testing.md. **Left:** balance.md; rules.md's round-stop text (written as one room event in ten, never forecast → in the event pools, forecast by the rooms card, the closed camp); testing.md row `N+12`, `EXCLUDED` 9 entries, the moved `intel` rows; any doc quoting the old gate value or `intel`-row numbers (Step 8B.4).

**Verification:** V12
**If this fails:** revert docs.

---

### Step 10: Builds and full checks

**Objective:** release builds, ScanCheck, tools.
**Confidence:** High
**Depends on:** Step 9

**Files:** none

**Changes:** run 2026-11-30 ahead of the review (log); re-run after Steps 8A–9, which change data and text: V5, V13, V14, V15 (ButcherHunt against Step 0's base; it takes no NE intel or pools, so expected identical).

**Verification:** V5, V13, V14, V15
**If this fails:** data-only change, so a build failure is environmental; record and fix paths.

---

## Verification Plan

`<S>` = this plan's scratch folder; `$sim` = `ef-sim.dll` from EF `main` with E1/E5; `<G>` = game folder; commands from the EF folder unless noted (pipe with `Set-Content -Encoding utf8`).

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | `git -C <repo-root> log --format=%B -40 master \| Select-String "Projex:"` and EF `git -C <ef> log --format=%B -40 main \| Select-String "2611300256"` | T1 and T2 plan trailers present on NE; E1 close present on EF | missing dependency |
| V1 | C1–C3 | `git -C <work-root> grep -c -e '"trade_stock"' -e '"deal_buyers"' -e '"deal_sold"' -e '"deal_remember"' -e '"ne_ledger_log_dealt"' -- ExpeditionFramework/rules.json` → `5`; `git -C <work-root> grep -c -e '"deal_remember"' -e '25 \* run.rep_dealt' -- ExpeditionFramework/kit.json` → `2`; `(git -C <work-root> grep -o '"stock_price"' -- ExpeditionFramework/rules.json).Count` → `22`; no `memory.ne_regulars_` / `memory.ne_order_` write outside `deal_remember` and `deal_clear_order` (`git grep -n` reviewed) | as stated | missed data; a same-night memory write |
| V2 | C1–C5 | `dotnet $sim lint <work-root> --strict` | `0 error(s)`; warning lines as base (base `--strict` exits 1 on its 30 warnings, log Step 0) | bad refs, unknown tags, memory read-not-written |
| V3 | C1, C4, C5 | `git -C <work-root> grep -c -e '"id": "deal"' -e '"id": "buy_out"' -e '"round_sell"' -e '"round_stop"' -- ExpeditionFramework/events.json`; `git -C <work-root> grep -c '"round_stop"' -- ExpeditionFramework/areas.json` | events.json ≥ 4; areas.json ~~`3`~~ `4` after Step 8A (3 pools + the rooms slot's `good`) | missing choice or pool |
| V4 | C10 | python: line-count delta vs base equal in en/ja/zh (20, plus the same section comment line if one is added; +8 after Step 8A); the same 20 (28) new keys in all three; `{n}` sets equal per key; no value wrapped in quotes unless it has edge spaces | all true | parity, placeholders, trimmed spaces |
| V5 | C10 | `python tools/rumour_keys.py` (NE folder) | exit 0 | rumour/text drift |
| V6 | C7 | `dotnet $sim run <work-root> --runs 4000 --digest --tally \| Set-Content -Encoding utf8 <S>/run.txt`; `python <work-root>/tools/matched.py <work-root>/sim.json <S>/run.txt <S>/base-run.txt <S>/base-run.txt` | `all checks passed`; `existing table rows identical: N/N`; `existing digest lines identical: N/N`; gate line equals base's value, `PASS`; exit 0 (through Step 7; after Step 8A, V16) | any pre-existing row moving |
| V7 | C7 | sorted `WARN`/`ERROR` lines of `dotnet $sim lint <work-root> --strict` vs `<S>/base-lint.txt` | identical; same final count line | new warnings |
| V8 | C8 | V6 re-run after Step 7; python over `<S>/run.txt` tally block: `deals` > 0 in the water/chem-dust/ranch-meat rows, `buyouts` > 0 in fence rows, `round_sales` > 0 in the carry row, **`round_sales` = 0 and `orders_filled` = 0 in the 11 single-night rows**; `orders_filled` > 0 in the carry row (its kit sells one item, so an order placed one night is filled on a later one) | all true; matched exit 0, prefix `N/N` both | dead Deal / Buy out / round; regulars counting the night they were made |
| V9 | C8 | `Select-String -Path <S>/run.txt -Pattern "never picked" \| Select-String -Pattern "bots\.trader\[(10\|15)\]"` (careful's index 9 is the standoff reload, so `deal` lands at 10 and `sell` at 15) | no line for the two new rules | bot rule never fires |
| V10 | C8 | python: `EXCLUDED` in `tools/matched.py` contains `N+5, N+6, N+7` (and `N+12` after Step 8B); matched prints `excluded Annex rows:` count = base + 3 (+ 4 after Step 8B) | true | unpaired Annex row (exit 2) |
| V11 | C9 | python over `<S>/run.txt`: for each new row, KO ≥ area SMG careful KO and clear ≤ its clear; Sump rows clear ≤ `runs[3]` clear + 10 and KO ≥ `runs[3]` KO − 3.0; fence rows (`N+4`, `N+7`, `N+10`): only KO ≥ their no-dealing row's (`runs[126]`, `N+12`, `runs[127]`), in place of both KO bounds, no clear bound (user ruling 1a; follow-up 2026-12-02) | all true | trader safer than an SMG, or far safer than "near handmade" |
| V12 | C11 | `git -C <work-root> grep -n -e "## Dealing" -- docs/rules.md`; `git -C <work-root> grep -n "## Trade nights: dealing" -- docs/balance.md`; `git -C <work-root> grep -c -e "ledger_dealt" -- docs/ledger.md`; `git -C <work-root> grep -c -e "trader" -- docs/testing.md` | heading; heading; ≥1; ≥2 | docs missing |
| V13 | C12 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<G>/Probably Stolen_Data/Managed/ -p:ZohApi=<G>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<G>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<S>/ne-install/`; same with `-p:SelfTests=true -p:InstallDir=<S>/ne-install-st/` | both exit 0 | build break |
| V14 | C12 | `dotnet run --project <Zoh>/tests/ScanCheck -- <S>/ne-install <G>/Probably Stolen_Data/Managed` and the same for `ne-install-st` | `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none` each | capability flags |
| V15 | C13 | `dotnet $sim lint <BH> --with <work-root> --strict` vs `<S>/base-bh-lint.txt`; `dotnet $sim run <BH> --with <work-root> --digest` digest lines vs `<S>/base-bh-run.txt` (after Step 6 and again after Step 8) | lint output identical; every digest line identical | NE data (kits, `run_end`) moving ButcherHunt |
| V16 | C4, C7 | after Step 8A: script over `<S>/run-8b.txt` vs `<S>/base-run.txt` and `<S>/run-s7.txt`, table and digest lines by row; `python tools/matched.py sim.json <S>/run-8b.txt` (no reference arguments) | differing rows ⊆ `intel` rows (Step 0 list) + carry row `N+11`; `N..N+10` identical to run-s7; gate `PASS` (≥ +3.0 pp), value recorded; every `expect` passes (`intel.rooms` included) | the pool entry moving non-`intel` rows; gate loss |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 Floor report: Sump trader rows against the brief's "near handmade 47.5% / 8%" and Annex/Foundry "survive like a gun"; each gap named with its numbers ~~and flagged to the orchestrator as an open result for the user (later ideas such as T4/T7 may be named as options, not as the owner)~~; the Sump miss recorded as accepted, T4 carrying the reward side (user ruling 1b) | C9 | a target to argue about, not a gate |
| J2 ja/zh text reads native and in NE's voice | C10 | language quality |
| J3 Deal does not read as bribe-with-extra-steps: run log of a few trader runs shows sales paying at least the unit's value, stock leaving the bag, no greeting or DC 3 on the night of a first sale, greetings and item orders on the carry row's later nights | C1–C3 | design feel |
| J4 Forecast card and camp rumours read native in en/ja/zh, in NE's voice, and stay true for a player the camp turns away (Step 8A) | C4, C10 | language, honesty |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1, V2, V3, V8 | Deal offered and resolving |
| C2 | V1, V8, J3 | own goods at 150% in pinned rows |
| C3 | V1, V2, V8 (carry row `expect`; single-night `round_sales` 0), J3 | regulars ≥ 1 from earlier nights, item orders written at `run_end` |
| C4 | V3, V8, V16, J4 | `round_sales` > 0 in the carry row, 0 elsewhere; camp in the pools with card and rumours |
| C5 | V3, V8 | `buyouts` > 0 |
| C6 | V1, V12 | ledger case and rep term present; black-market booking documented |
| C7 | V6, V7, V16 | `N/N` both through Step 7; after Step 8A only `intel` rows move, gate PASS; same lint |
| C8 | V8, V9, V10 | rows, rules, exclusions |
| C9 | V11, J1 | ceiling (with Sump KO lower bound; fence rows against their twin) holds; floor reported, Sump miss accepted |
| C10 | V4, V5, J2, J4 | parity, voice, bare values |
| C11 | V12 | docs present |
| C12 | V13, V14 | builds clean |
| C13 | V15 | ButcherHunt unchanged |

---

## Rollback Plan

1. `projex-abandon <repo-root> master projex/2611300304-trade-deal --worktree` (nothing reaches `master` before close).
2. If already closed: `git -C <repo-root> revert <squash commit>`; memory names (`ne_regulars_*`, `ne_order_*`) left in saves read harmlessly once nothing reads them.

---

## Notes

### Decisions taken under the brief's defaults (the user may overturn)

- **D1 Handshake first, window later.** The doc's Deal "opens the trade window"; verified that a cart opens from a standoff but cannot filter what it buys, and that `ef-sim` cannot model a window sale. Deal therefore sells by plain effects (measurable), and the counter becomes a follow-up behind EF `carts.buys`. **Revised 2026-12-02 (user ruling 1d):** the window gets built as the very next work after this plan merges: the Deal counter (EF `carts.X.buys` + an ef-sim sale, then NE deal carts), with the black lamp as the fence's way to call sellers. The handshake stays as Deal's measurable core.
- **D2 Pocket goods.** `bottled_water` and `cup_noodle` sell only as own goods (water merchant, apprentice). Listing them as bag stock would put Deal in the 13 random-player rows (kit `random2`) and move them. Rejected alternatives: gating on a stock count (random2 holds 6 sellables), on sim-only props (dishonest), or reading trade only (breaks "access is carried"). Confirmed by the user 2026-12-02.
- **D3 Safety target** as § Safety target: ceiling enforced (with a Sump KO lower bound, handmade KO − 3.0), floor measured; Deal never easier than a bribe, on the night of a sale included (regulars count from the next night). ~~A floor miss is an open result flagged to the user, not deferred to T4/T7.~~ Confirmed 2026-12-02, with: fence rows judged on KO only against the fence kit's own no-dealing row, clear% free (ruling 1a: the kit sits under both KO bounds without dealing, and Buy them out raises its KO; KO only per the follow-up 2026-12-02); the Sump floor miss accepted, T4 carrying the reward side (ruling 1b).
- **D4** Commissary excluded from Deal and the round (theft job; guards on shift). Confirmed 2026-12-02.
- **D5 Prices are the game's value.** `stock_price` = the item's `unitValue` (a plain bottle with its water, full), so Deal never pays less than what it hands over. Settled with it:
  1. *High-value meat stays stock* (raw_meat 159, ribwich 150, small_raw_meat 65, morsel 30): value is value. With the `stock_price ≤ purse` guard it sells only to a group that can pay (raw meat needs about 80 in drops), so a trader with only dear meat mostly sees no Deal rather than a sale at a loss. The `ranch-meat` row carries `fat_meat` and `meat_scrap`, cuts a purse can meet.
  2. *Order: the dearest unit the purse can pay for* (`order: "-val.deal_unit"` after the guard). Rejected: cheapest first (a lookout would get the cheap unit and a welder too, wasting the purse); `each: true` (a button per item crowds the standoff and the bot would need a pick per id).
  3. *The premium*: bag stock at 100% of value, own goods at 150%. Against the shop: the peddler pays 80% and the player's own shop sells at value plus markup, so a Deal at 100% is a fair sale and the 150% is the trade's edge. The pump is bounded by the purse (2× drops, 8–100 a standoff), one unit per standoff, the round's purse (`run.tip * 2`, once a night), and bribe's odds of a fight; Step 8 reports `deal_credits` per row so the take is sized, not assumed.
  Water bottles are priced full; EF reads no fill level, so a half-empty bottle sells as full (small: at most 7 credits). D5 confirmed 2026-12-02 (own goods at value + 50%, the same in every area).
- **D6 One premium in every area.** The doc's T3 sketches area demand ("water and food in the Sump at 150%; drugs and smokes in the Annex; meat anywhere"). Not implemented: the own-goods premium already ties price to the trade, purses (2× drops) already make the Foundry pay more than the Sump, and an area factor would need its own rows per trade × area to measure. Smokes stay the standoff's `smokes` action. Recorded for the follow-up "Deal counter" plan, where `pays_percent` per cart can carry it. Confirmed 2026-12-02.

### EF dependency (for the follow-up "Deal counter", not for this plan)

**2026-12-02 (user ruling 1d): planned as the very next work** once this plan merges: the EF plan below, then the NE deal-carts plan. E1/E5 and the EF area lockdowns have landed on EF `main` (6c7fe76).

Separate EF plan, serialized after E1/E5 and the EF area-lockdown work:
- `carts.X.buys`: an item filter of ids and pack `#tags` (item_tags/item_stats; lint error on `when`/`not` and engine tags, which cannot be resolved to ids). Loader resolves to an id list on `CartDef`.
- `src/Game/TradeCounter.cs` `CreateClient`: with `buys`, fill `StoreClient.clientBuyingIdList` (public) and do not add `ALL_TYPE`; without it, unchanged. Alternative if full filters are wanted: the public `willAcceptItem` setter with a delegate that matches the filter against the item's EF view — compiled, no reflection.
- `tools/EfSim/KitBridge.cs` `CloseTrade`: no cash lost when the request's stock is empty (a player cannot buy from an empty cart); otherwise unchanged, so existing digests stay.
- Docs `items.md` § Trading, CHANGELOG, a `tests/Sim` case.
- NE follow-up then: `deal_cart_<area>` carts (`buys` = the Deal filter's ids, `pays_percent` = `asks_percent` = 150 for own goods / 100, `budget` = remaining purse, `stock` empty) opened by a `trade` after `deal_sold`.
- Black lamp (ruling 2026-12-02), in the NE follow-up: the fence's way to call sellers. T1 deferred it to T3 (2611300305-trade-tools-keys-plan.md: the game's `BlackLampHelper`, a display-case sign that calls thieves `foodThief`, `pettyThief`, `thief` to sell to the fence).

### Risks

- A4/A5 (item-scoped `val.*`, `set_text` from `item.name`): lint (V2) and the run log catch it; fallback: inline the expressions in the choice.
- T1 kits differ from A1 (e.g. `chem-dust` absent at execution): Step 0 stops on a missing kit; T3 does not define it (duplicate `kits` key).
- The round stop ~~exists only on a later night, so only the carry row can meet it~~ buys only on a later night, so only the carry row can sell at it (a forecast camp can come up closed in any `intel` row, Step 8A); V8 requires `round_sales` > 0 there and 0 in the other 11 rows. If the carry row's chain rarely deals twice in the Sump, `round_sales` may be small; it must still be > 0.
- The bottle prices assume `LIQUID_CONTAINER_CURRENT` is in ml (`GetLiquidContainerValue` divides by 100); if the game's unit differs, the water prices are off by the water's share (at most 20 on the large bottle). J3's run log shows the in-game sale price only after the Deal counter exists; until then the figure is a derivation.
- `give_loot drops_of` for enemies whose table is empty gives nothing; Buy them out still pays — acceptable, matches a spared enemy.
- Forecast camp on days it can't buy (Step 8A): the rooms slot picks uniformly by position, so about one rooms card in nine or ten names the camp whatever the player's regulars, and most players meet it closed. The card's help line says who it buys from. Default confirmed by the user 2026-12-02 (§ Open Questions).

### Open Questions

- [x] ~~None blocking. D1–D6 are recorded defaults for the user to confirm or overturn; D1 (no trade window in T3) is the largest departure from the doc's T3 and the orchestrator names it to the user. D5.1 (dear meat stays stock, sold only to a purse that can pay its value) answers the review's meat question.~~ Resolved 2026-12-02: D2–D6 confirmed; D1 holds for T3 and the window is the next plan (ruling 1d); safety rulings 1a/1b.
- [x] ~~Forecast camp for a player it won't buy from (Step 8A default: shown like any rooms card, met closed). Alternative: a forecast camp buys from anyone carrying stock (changes C3/C4: a round sale on a first night). Not blocking; the default stands unless the user overturns it.~~ Resolved 2026-12-02 (user follow-up): default confirmed. A forecast camp in an area without regulars is there, makes no sale.
- [x] Fence ceiling (resolved 2026-12-02, user follow-up): fence rows bounded on KO only, against their own no-dealing row; clear% free (§ Safety target, C9, V11, D3).

### Split verdict

`No split — heuristic tripped (10 steps) but steps tightly coupled (rationale: one data surface, the gate proof must sit between data and rows, and the safety tuning reads the rows it just added).`

---

## Revision Log

### 2026-11-30 — review 2611300320-trade-deal-review.md (Verdict: Revise) + orchestrator addendum

- **M1 regulars from earlier nights only.** Memory is readable as soon as it is written (EF `docs/memory.md`; ef-sim keeps one store per run), so the sale-time `deal_regular`/`deal_set_order` writes made a same-night Deal DC 3. Regulars and new orders are now written only by `deal_remember` in `kit.json` `run_end`; filling an order clears memory at once (that only lowers). `stock_kind`, `deal_set_order` and `deal_regular` removed; `deal_clear_order` and `deal_remember` added. C3/C4, Summary, Step 1–4 comments, Gate facts, Step 7 rationale and Risks reworded; V8 adds `round_sales` = 0 and `orders_filled` = 0 in the 11 single-night rows.
- **M2 chem stock.** T1's `chem` carries no drug (re-checked in 2611300305-trade-tools-keys-plan.md Step 7). Orchestrator decision: T1 defines `chem-dust` (`chem` + `dream_dust ×2`); the 4 trader chem rows use it and this plan does not define it. A1 corrected; Context lists T1's kits.
- **M3 prices from the game.** `stock_price` = decompile `unitValue` (re-checked raw_meat 159, ribwich 150, cup_noodle 20, water_ration 30, dream_dust 18, nutrifruit 12, bottle containers 5/4/9 plus their water via `GetLiquidContainerValue`); the table is in Context § Game values. Filters require `item.stock_price > 0 && item.stock_price <= purse` (`deal`: `val.deal_purse`; `round_sell`: `run.round_purse`), so a sale pays at least value. `nutrifruit` priced (T1 adds it to `#food`). `ranch-meat` now carries `fat_meat ×2`, `meat_scrap ×2`. D5 records meat as stock, the ordering, and the premium against the shop.
- **M4 ButcherHunt.** Step 0 captures a `<BH>` lint/digest base with `--with <work-root>`; V15 and C13 compare.
- **L1** D6: one premium in every area; area demand deferred to the Deal counter follow-up.
- **L2** Quote fixed ("same odds"); the DC 6 rationale rests on paying, bag space and memory.
- **L3** Sump KO lower bound (handmade KO − 3.0) added to the ceiling and V11. A floor miss is flagged to the orchestrator for the user, not deferred to T4/T7 (Safety target, Step 8, J1, D3).
- **L4** Buy them out's black market +0.25 (`run.rep_paid`) is in C6, the choice comment, reputation.md and balance.md.
- **L5** Orders match by item (`stock_code` per id), not by kind.
- **L6** C10/V4: equal line-count deltas across locales.
- Estimated changes updated (11 values, 4 effects, 22 item_stats ids, 1 kit). Execution order recorded: T1, T2 phase 1, T2 phase 2, then this plan.

### 2026-12-02 — user rulings, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md § Rulings)

- **1a fence ceiling:** fence rows judged against the fence kit's own no-dealing row (KO bound), in place of the SMG KO bound and the Sump KO lower bound; clear bounds stay. The Annex has no such row, so Step 8B adds `N+12` (careful, fence start, seed 1030, `EXCLUDED`). § Safety target, Summary, C8, C9, V10, V11, D3, Step 8 (executed note).
- **1b floor:** Sump floor miss accepted; T4 carries the reward side. "Open result flagged to the user" struck in § Safety target, C9, D3, Step 8, J1, Step 9 (balance.md).
- **1c-1 forecastable camp:** `round_stop` back in `pools.events` (Step 3 as written) with a forecast card and rumour lines in en/ja/zh; 3c225ec's room-roll `cond` undone; `intel` rows re-baselined. New Step 8A (rework, with a closed branch: EF starts a forecast-scheduled event without its `when`) and Step 8B (re-baseline, re-measure). Gate fact on `when`-false pools corrected (room roll only). Summary, C4, C7, C10, Out of Scope, Key Files, Impact, Overview, V3, V4, V6, V16 (new), J4 (new), Acceptance, Risks.
- **1c-2 (reversed in the same interview):** comma values stay bare. Constraints text rule, C10, Step 5 en block (now as executed, ledger line "that night") and rationale, V4.
- **1c-3:** "Nerve never applies" dropped from Step 9's rules.md text; Constraints Q6 points to the steady-nerve plan.
- **1d:** trade window is the next plan (EF `carts.X.buys` + ef-sim sale, then NE deal carts), with the black lamp as the fence's call for sellers. Scope line, Out of Scope, Impact, D1, § EF dependency.
- **D2–D6 confirmed.** Open Questions resolved; one new non-blocking question (forecast camp for a player it won't buy from).
- Status Escalated → In Progress: resume at Step 8A. Step 9 split into done / left; Step 10 re-runs after 8A–9. Related Projex + the memo.

### 2026-12-02 (second pass) — user follow-ups after the decisions interview (2611302101-decisions-to-review-memo.md § Rulings, "Revision follow-ups")

- **Forecast camp:** Step 8A default confirmed ("camp forecast without regulars: the camp is there, no sale"). Risks, Open Questions.
- **Fence ceiling:** KO only against the own no-dealing row; clear% free ("fence checked on knockouts only"); 1a's "clear bounds stay" superseded. § Safety target, C9, Step 9 (balance.md), V11, D3, Open Questions.
