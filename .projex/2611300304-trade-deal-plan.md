# Trade deal: the counter comes with you (T3)

> **Status:** Ready
> **Author:** Claude Opus 5.5 (plan-projex subagent, trades orchestration)
> **Parent:** 2611291852-trades-after-dark-imagine.md
> **Source:** 2611291852-trades-after-dark-imagine.md § T3 + orchestrator brief defaults (Q1, Q4, Q5, Q6, Q8; safety target)
> **Related Projex:** 2611291852-trades-after-dark-imagine.md (T3, Measuring a trade, Challenges) | 2611300305-trade-tools-keys-plan.md (T1: tool tags, trade sim kits + base rows) and 2611300304-trade-eye-first-three-plan.md + 2611300304-trade-eye-other-six-plan.md (T2: `val.trade_X`, trade eye, `game.start.X` twin rows), all execute before this one | EF 2611300256-game-start-reads-plan.md (E1 `game.start.ID` + E5 ef-sim `game` pins; its Notes propose `val.trade_<scenario id>`) | 2611291818-steady-nerve-plan.md (Ready, not executed: Deal stays outside Nerve) | 2611270440-ne-content-expansion-a-imagine.md (orders = its Jobs slot)
> **Worktree:** Yes

---

## Summary

A trader can sell their way past people. **Deal** (standoff action beside bribe): hand over one unit of trade stock, they pay a price capped by a purse the size of their drop; on a d20 at bribe's DC they leave friendly, else they fight. A sale makes the area's people **regulars** (`memory`): later standoffs there greet you and Deal gets easier; a regular may place an **order** (one `memory.$` text, one bonus payout). Regulars open a **night round** stop (a camp that buys your stock until its purse runs dry). **Buy them out** (fence only): pay 40% of a group's street value, take their drop without a fight. One bot rule (`trader` bot), 12 new sim rows, the safety target (floor and ceiling) carried and measured.

**Scope:** NE only (`ExpeditionFramework/{rules,events,areas,kit}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/`). No EF change; the trade-window half of Deal is deferred behind a scoped EF dependency (§ Notes, EF dependency).
**Estimated Changes:** 11 files; 2 standoff choices, 1 event, 1 interaction, ~13 values, 5 effects, 3 item tags, 22 item_stats lines, 20 text keys × 3, 1 bot, 1 kit, 12 rows, docs.

---

## Objective

### Problem / Gap / Need

T3 of the imagine doc: "They're not enemies. They're people who can't get to my shop." Today a standoff only costs (bribe credits, smokes, food as bait). Nothing pays a trader for carrying stock down, nothing remembers that you sold somewhere, and the fence's trade (knowing what goods are worth) never comes up at night.

### Success Criteria

- [ ] C1 Deal offered in a standoff whose people are all human (no boss, no rival, no claimant, not the Commissary) when the player carries sellable stock and their purse is > 0; one unit consumed on press; d20 vs `val.deal_dc` (6, 3 with regulars); success pays `min(purse, unit price)` and ends the standoff; failure starts the fight.
- [ ] C2 Own goods (T2's `val.trade_X` for the matching trade) sell at 150%; bag-only stock at 100%. Bottled water and cup noodles sell only as own goods (water merchant, apprentice).
- [ ] C3 A sale adds 1 to `memory.ne_regulars_<area>`; a later standoff there with stock opens with a regulars line (and the open order's item); a second sale onward places an order; selling the ordered kind pays `val.order_bonus` and clears it.
- [ ] C4 `round_stop` event joins the Sump, Annex and Foundry event pools, possible only with regulars in that area and stock carried; `sell` repeats until stock or the purse (`run.tip * 2`) runs out.
- [ ] C5 Buy them out offered only with `val.trade_fence`, buyers as C1, and credits ≥ `val.buyout_price`; d20 DC 6; success pays and gives each enemy's drop roll; failure fights.
- [ ] C6 Ledger line "dealt"; lower-level standing +0.25 per sale through the existing `rep_book`.
- [ ] C7 Gate: every row that existed before this plan keeps byte-identical `ne_` table lines and digest lines (matched.py reference check `N/N` both); matched gate PASS (≥ +3.0 pp) with the same value as base; lint error/warning lines identical to base.
- [ ] C8 12 new rows run with bot `trader`; `deal`, `buy_out`, `sell` in `expect.offered`; tallies `deals`, `deal_credits`, `buyouts`, `round_sales` non-zero; 3 Annex rows in `matched.py` `EXCLUDED`.
- [ ] C9 Safety ceiling holds for every new row (§ Safety target); floor results reported against the brief's target, gaps named.
- [ ] C10 Text en/ja/zh: same line count delta (+20) in all three, identical placeholders, values with edge spaces quoted; `rumour_keys.py` exit 0.
- [ ] C11 Docs: rules.md § Dealing, reputation.md, ledger.md, balance.md § Trade nights: dealing (numbers, target), testing.md rows + `trader` note + `EXCLUDED`.
- [ ] C12 Release builds (plain, `-p:SelfTests=true`) exit 0; ZF ScanCheck on each install: `HARD FLAGS 0`, `PENDING 0`, `CAPABILITIES none`.

### Out of Scope

- **Deal's trade window** (selling more at the game's counters, at game prices). Needs EF `carts.X.buys` (§ Notes, EF dependency); follow-up NE plan after that EF plan.
- Commissary back door as a stop: the Commissary is a theft job with fixed rooms and an empty event pool; Deal is also off there (`!run.commissary`). Follow-up if wanted.
- Smokes as stock (the `smokes` action already spends them), medical items, injectors.
- Map/forecast lines for regulars or orders; rumour lines; ZF day-side orders.
- T2's trade eye, T4 seams, T7 hire a hand, T9 unarmed setting out, perks (Q2, Q7 out of scope).
- Margin tiers, `next.*` traits, steady-nerve (Ready plans, not executed; not depended on).

---

## Context

### Current State (master `bf11eac`, patrol change landed)

- **Standoff** (`events.json` `standoff`, `scene: standoff`): ambush, sneak, bribe (`val.bribe`, DC 6, failure `fight_now`), feed, smokes (DC 6), talk_down, bait, smoke_slip, hand_back. No `enter`. Started by the `standoff` effect (`rules.json`), which runs `{ "event": "standoff" }` after the caller mustered enemies.
- **Peddler** (`events.json`): `peddler_cart` (`asks_percent 85`, `pays_percent 80`, budget `run.tip * 4`), choice `counter` → `{ "trade": { "cart", "on_close": [ after_counter ] } }, { "stay": {} }`.
- **Enemies** (`enemies.json` stats): `drop_credits` (stranger 6, lookout 4, scav 10, knifer 15, looter 30, enforcer 40, welder 50, commissary guard 8); tags `human`, `boss`, `rival`, `enforcer`, `animal`, `cart`; `drops` loot table per enemy.
- **Item tags** (`rules.json`): `#water` = small_bottled_water, bottled_water, large_bottled_water, water_ration_small, water_ration; `#food` = cup_noodle, cat_bar, li_eat_snackbar, processed_meat, processed_cheese, ribwich, raw_meat, small_raw_meat, fat_meat, meat_scrap, morsel, small_morsel. NE drugs (`consumables.json`): caffeine_pill, smelling_salt, fanta_pill, dream_dust, nightmare_dust, pure_white_injector, black_injector, large_purple_injector, pink_injector.
- **Ledger / reputation**: `ledger_log` (`rules.json`) first-match `night_log` cases; `rep_book` lower level `n: "25 * run.ledger_mercy - 25 * run.rep_robbed"` (`kit.json` `run_end`); `rep_settle` draws only when `n != 0`.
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
- **A `when`-false pool event leaves draws identical**: `PackLoader.DefPool.Pick` filters by `When` before summing weights.
- **Named bots ignore unknown buttons**: a rule picks only listed ids; an offered `deal` changes nothing for a bot without a `deal` rule. The `random` bot would press it → bag-tier stock must exclude every id the random kits carry (bottled_water, cup_noodle, packet_red_cigarette, green_injector).
- **Regulars only come from a sale**, which only the `trader` bot makes → greeting, orders and `round_stop` stay off in every other row, including T1/T2 trade rows and memory-carry rows.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | tags, stats, values, effects, ledger | `trade_stock`/`trade_meat`/`trade_drug` tags; `stock_price` stats; `deal_*` values; `deal_sold`, `deal_order`, `deal_set_order`, `deal_regular` effects; ledger case |
| `ExpeditionFramework/events.json` | standoff, interactions, events | standoff `enter` greeting; `deal`, `buy_out` choices; `round_sell` interaction; `round_stop` event |
| `ExpeditionFramework/areas.json` | area pools | `round_stop` in Sump, Annex, Foundry `events` |
| `ExpeditionFramework/kit.json` | `run_end` | lower-level `rep_book` adds `25 * run.rep_dealt` |
| `Localization/{en,ja,zh}.csv` | text | 20 keys each |
| `sim.json` | sim | `ranch-meat` kit, `trader` bot, 12 rows, tally names, `expect.offered` |
| `tools/matched.py` | gate | 3 Annex rows in `EXCLUDED` |
| `docs/{rules,reputation,ledger,balance,testing}.md` | docs | Dealing rules, numbers, rows |

### Dependencies

- **Requires:** (1) NE T1 plan closed on `master` (trade kits `water`, `chem`, `ranch`, `fence` in `sim.json`, names per T1). (2) NE T2 plan closed on `master` with `val.trade_water_merchant`, `val.trade_apprentice`, `val.trade_rancher`, `val.trade_chemist`, `val.trade_fence` (names `val.trade_<scenario id>`, as EF 2611300256-game-start-reads-plan.md's Notes propose) — T2 is two plans: 2611300304-trade-eye-first-three-plan.md (water merchant, rancher, chemist) and 2611300304-trade-eye-other-six-plan.md (`fence`, `apprentice`, …); both must be closed. T1 is 2611300305-trade-tools-keys-plan.md (kit names per A1). (3) EF 2611300256-game-start-reads-plan.md closed on EF `main` (E1 `game.start.ID`, E5 `"game": { "start.X": 1 }` row pins) and an `ef-sim` built from it. (4) Patrol change on NE `master` (`bf11eac`, landed).
- **Blocks:** follow-up "Deal counter" NE plan (after the EF `carts.buys` plan); T5 commissions (orders are its seed).

### Constraints

- No reflection; NE data only. Serialize with other NE plans on the same files (T1, T2 before; lockdown NE content after or non-overlapping).
- Q6: Deal is a new standoff action; talk/trade odds unchanged; Nerve/Steel never applies to `deal`, `buy_out` or `sell` (keep them out of steady-nerve's list when that plan runs).
- Q1: trade identity read only through `val.trade_X`; access through the bag.
- Text: en/ja/zh native, terse, "people, not monsters"; placeholders identical; quote values with edge spaces.
- Source hygiene: comments name the rejected alternative and its consequence; no projex ids, step numbers or row-index-free claims in source.

### Assumptions (verify in Step 0)

- A1 T1 kit names are `water`, `chem`, `ranch`, `fence`; `chem` carries `dream_dust`; `water` carries `bottled_water`; `fence` carries a gun and credits ≥ 60; `ranch` carries no meat. If names/contents differ, substitute in Step 7 and record.
- A2 T2 value names as in Dependencies (2). If T2 used other names, substitute everywhere `val.trade_*` appears below.
- A3 E5 row pin key is `"game": { "start.<scenario id>": 1 }` and makes `game.start.<id>` read 1 in that row.
- A4 `val.*` expressions that read `item.` evaluate with the option's item in scope (as `info` args already do) and inside `uses.order`.
- A5 `set_text` accepts the text path `item.name` and `run.$deal_item`.
- A6 No T1/T2 row uses the `random` bot with a kit carrying `#trade_stock`; if one does, its digest moves under this plan — explain it in the log rather than redesign.

### Impact Analysis

- **Direct:** standoff choice list (2 new, hidden unless conditions hold), 1 new event in 3 pools, rep_book expression, ledger cases.
- **Adjacent:** `bait`/`feed` (also food): unchanged; Deal sells, bait throws. `hand_back` (claimant): Deal off while a claimant stands. Rival: Deal off. Talk_down: unchanged.
- **Downstream:** T5 commissions can read `memory.ne_order_*`; steady-nerve must leave the three new ids out of its list; the Deal counter follow-up adds a `trade` after a successful Deal.

---

## Implementation

### Overview

Data first (tags, prices, values, effects), then the standoff, then the round stop, then ledger/rep, text, a gate proof on the unchanged rows, then sim rows and the safety evaluation, then docs and builds. Steps 1–5 add nothing any pre-existing row can see; Step 6 proves it before any new row exists.

### Safety target (decided default, carried here)

Measured at `--runs 4000` on the same seeds, against rows read from the same run (balance.md's table is older than the current rows):

| Bound | Rule | Reference rows (by label) |
|---|---|---|
| **Ceiling (pass/fail)** | Each new row: KO% ≥ KO% of that area's SMG careful row, and clear% ≤ its clear% (a trader is never safer than an SMG) | Sump `smg` careful (`runs[4]`), Annex `smg-5med` careful (`runs[6]`), Foundry `smg-5med` careful (`runs[8]`) |
| **Ceiling, Sump extra** | Sump new rows: clear% ≤ handmade careful clear% + 10.0 | Sump `handmade` careful (`runs[3]`) |
| **Floor (target, reported)** | Sump: KO% ≤ handmade careful KO% + 3.0 and clear% ≥ handmade careful clear% − 10.0 (brief: "near 47.5% / 8%"). Annex/Foundry: KO% ≤ SMG careful KO% + 10.0 ("survive like a gun, clear less") | as above |

Tuning when a **ceiling** fails, in this order, re-running after each: `val.deal_dc` 6 → 7 → 8; regulars DC 3 → 5; cap Deals at 2 a night (`run.deals < 2` in `deal`'s `when`). A **floor** miss is reported, not tuned: Deal stays at bribe's DC or harder (an easier Deal than a bribe would be "a fifth button with better odds", imagine doc § Challenges); the gap is the cumulative work of T4/T7.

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

`item_stats` — add one `stock_price` line per id (merge into an existing entry if the id already has one):

```json
    // stock_price: what one unit fetches from people below at 100%, in credits (Deal, the night round). The game
    // reports a price only for weapons (EF items.md, What the game reports), so the pack names its own.
    "small_bottled_water": { "stock_price": 6 }, "bottled_water": { "stock_price": 10 }, "large_bottled_water": { "stock_price": 18 },
    "water_ration_small": { "stock_price": 6 }, "water_ration": { "stock_price": 10 },
    "cup_noodle": { "stock_price": 6 }, "cat_bar": { "stock_price": 6 }, "li_eat_snackbar": { "stock_price": 6 },
    "processed_meat": { "stock_price": 12 }, "processed_cheese": { "stock_price": 12 }, "ribwich": { "stock_price": 10 },
    "raw_meat": { "stock_price": 16 }, "small_raw_meat": { "stock_price": 8 }, "fat_meat": { "stock_price": 12 }, "meat_scrap": { "stock_price": 5 },
    "morsel": { "stock_price": 4 }, "small_morsel": { "stock_price": 2 },
    "caffeine_pill": { "stock_price": 15 }, "fanta_pill": { "stock_price": 15 }, "dream_dust": { "stock_price": 25 }, "nightmare_dust": { "stock_price": 25 },
```

(22 ids: the 17 of `trade_stock`, bottled_water, cup_noodle, morsel, small_morsel; `#food`'s morsels sell as the apprentice's own goods.)

`values` — add after `"bribe"`:

```json
    // Who buys: a group of people (no boss, no rival, nobody come to claim what you took) outside the Commissary,
    // where the guards are on shift and the food is the job.
    "deal_buyers": "count_enemies() > 0 && all_enemies(target.#human) && !any_enemy(target.#boss) && !any_enemy(target.#rival) && !run.claimant && !run.commissary",
    // Their purse: twice what they would drop, so a scav pays up to 20 and an Annex looter up to 60.
    "deal_purse": "sum_enemies(target.drop_credits) * 2",
    // A trade's own goods fetch 150%: people pay for water the water merchant tested, the apprentice's shelf, the
    // rancher's meat, the chemist's cook. Read through val.trade_X only.
    "deal_own": "(val.trade_water_merchant && item.#water) || (val.trade_apprentice && item.#food) || (val.trade_rancher && item.#trade_meat) || (val.trade_chemist && item.#trade_drug)",
    "deal_unit": "item.stock_price * (val.deal_own ? 150 : 100) / 100",
    "deal_pay": "min(val.deal_purse, val.deal_unit)",
    "deal_stock": "carried(#trade_stock) + (val.trade_water_merchant ? carried(#water) : 0) + (val.trade_apprentice ? carried(#food) : 0)",
    "regulars_here": "run.area_no == 1 ? memory.ne_regulars_sump : run.area_no == 2 ? memory.ne_regulars_annex : run.area_no == 3 ? memory.ne_regulars_foundry : 0",
    "order_here": "run.area_no == 1 ? memory.ne_order_sump : run.area_no == 2 ? memory.ne_order_annex : run.area_no == 3 ? memory.ne_order_foundry : 0",
    // Bribe's DC: Deal pays where a bribe costs, so it must not also be likelier. Regulars know you: 3.
    "deal_dc": "val.regulars_here > 0 ? 3 : 6",
    // What an order asks for: 1 water, 2 food, 3 meat, 4 drugs. Meat first, since raw meat is also #food.
    "stock_kind": "item.#trade_meat ? 3 : item.#water ? 1 : item.#food ? 2 : 4",
    "order_bonus": "20",
    // The fence pays 40% of a group's street value, a drop being worth about twice its drop_credits.
    "buyout_price": "max(5, sum_enemies(target.drop_credits) * 2 * 40 / 100)",
```

`effects` — add after `ledger_log`:

```json
    // A Deal that went through: run.deal_paid, run.deal_kind and run.$deal_item are set by the choice before the unit
    // is handed over. The order is settled before the regulars count goes up, so a first sale never places one.
    "deal_sold": [
      { "credits": "run.deal_paid" },
      { "add": { "var": "run.deals", "value": 1 } },
      { "add": { "var": "run.deal_credits", "value": "run.deal_paid" } },
      { "add": { "var": "run.rep_dealt", "value": 1 } },
      { "add": { "var": "run.ledger_dealt", "value": 1 } },
      { "say": { "text": "ne_deal_ok", "args": ["run.$deal_item", "run.deal_paid"], "tone": "good" } },
      { "deal_order": {} },
      { "deal_regular": {} }
    ],
    "deal_order": [ { "cond": [
      { "when": "val.order_here > 0 && val.order_here == run.deal_kind", "do": [
        { "credits": "val.order_bonus" },
        { "add": { "var": "run.deal_credits", "value": "val.order_bonus" } },
        { "say": { "text": "ne_deal_order_done", "args": ["run.$deal_item", "val.order_bonus"], "tone": "good" } },
        { "deal_set_order": { "kind": 0 } }
      ] },
      { "when": "val.order_here == 0 && val.regulars_here > 0", "do": [
        { "deal_set_order": { "kind": "run.deal_kind" } },
        { "say": { "text": "ne_deal_order_asked", "args": ["run.$deal_item"] } }
      ] }
    ] } ],
    // Memory names are fixed, so each area writes its own.
    "deal_set_order": {
      "params": { "kind": 0 },
      "do": [ { "cond": [
        { "when": "run.area_no == 1", "do": [ { "set": { "var": "memory.ne_order_sump", "value": "arg.kind" } }, { "set_text": { "var": "memory.$ne_order_sump", "value": "run.$deal_item" } } ] },
        { "when": "run.area_no == 2", "do": [ { "set": { "var": "memory.ne_order_annex", "value": "arg.kind" } }, { "set_text": { "var": "memory.$ne_order_annex", "value": "run.$deal_item" } } ] },
        { "when": "run.area_no == 3", "do": [ { "set": { "var": "memory.ne_order_foundry", "value": "arg.kind" } }, { "set_text": { "var": "memory.$ne_order_foundry", "value": "run.$deal_item" } } ] }
      ] } ]
    },
    "deal_regular": [ { "cond": [
      { "when": "run.area_no == 1", "do": [ { "add": { "var": "memory.ne_regulars_sump", "value": 1 } } ] },
      { "when": "run.area_no == 2", "do": [ { "add": { "var": "memory.ne_regulars_annex", "value": 1 } } ] },
      { "when": "run.area_no == 3", "do": [ { "add": { "var": "memory.ne_regulars_foundry", "value": 1 } } ] }
    ] } ],
```

`ledger_log` — insert after the `run.ledger_mercy >= 1` case:

```json
        { "when": "run.ledger_dealt >= 1", "text": "ne_ledger_log_dealt" },
```

**Rationale:** a handshake sale is plain effects the sim plays exactly (Context § verified unknowns). Flat per-unit prices because the game reports prices only for weapons. Purse from `drop_credits` keeps Deal no richer than robbing them.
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
      // Regulars (a Deal went through here before) know you, and say what they asked for. Only a sale writes the
      // regulars count, so a night without one never shows this line.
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
            "select": { "any": [ "#trade_stock", { "all": [ "#water", { "when": "val.trade_water_merchant" } ] }, { "all": [ "#food", { "when": "val.trade_apprentice" } ] } ] },
            "each": false, "order": "-val.deal_unit"
          },
          "do": [
            { "set": { "var": "run.deal_paid", "value": "val.deal_pay" } },
            { "set": { "var": "run.deal_kind", "value": "val.stock_kind" } },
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
        // buys goods, she doesn't tip.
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

**Rationale:** `uses.consume` 0 + explicit `consume` after the reads, so the unit's price and name are read before a last unit disappears. Bribe's DC keeps Deal from being a safer bribe; its difference is that it pays, costs bag space and leaves regulars (imagine doc § Challenges).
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
        "select": { "any": [ "#trade_stock", { "all": [ "#water", { "when": "val.trade_water_merchant" } ] }, { "all": [ "#food", { "when": "val.trade_apprentice" } ] } ] },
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
    // with regulars in this area (a Deal went through here) and stock carried, so a night that never dealt never meets
    // it and the area's other events keep their odds.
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

**Rationale:** a stop instead of a find (imagine doc § T3 night rounds); `stay` per sale as the peddler's food trade does. Purse `run.tip * 2`: Sump 50, Annex 120, Foundry 160 — a bag of stock sells, not a warehouse.
**Verification:** V2, V3, V6
**If this fails:** revert both files.

---

### Step 4: Lower-level standing from dealing

**Objective:** sales count toward the lower level, through the existing weekly budget and settle.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/kit.json`

**Changes:**

```json
// Before:
          { "rep_book": { "$faction": "lower_level", "$short": "lower", "n": "25 * run.ledger_mercy - 25 * run.rep_robbed", "home": "run.turf_lower ? 15 : 0" } },
// After:
          // A sale below (Deal, the night round) counts as a kindness to the lower level, like a mercy.
          { "rep_book": { "$faction": "lower_level", "$short": "lower", "n": "25 * run.ledger_mercy - 25 * run.rep_robbed + 25 * run.rep_dealt", "home": "run.turf_lower ? 15 : 0" } },
```

**Rationale:** `n` is unchanged while `run.rep_dealt` is 0, so `rep_settle` draws as before in every existing row.
**Verification:** V6
**If this fails:** revert `kit.json`.

---

### Step 5: Text en / ja / zh

**Objective:** 20 keys per locale.
**Confidence:** High
**Depends on:** Steps 1–3

**Files:** `Localization/en.csv`, `Localization/ja.csv`, `Localization/zh.csv` (append one block at the end of each, same order)

**Changes (en; ja/zh native equivalents, same placeholders):**

```csv
ne_action_deal,Deal
ne_action_deal_info,"{0}, for {1} credits"
ne_deal_ok,They take the {0} and pay {1}. Nobody reaches for anything.
ne_deal_fail,They take the {0} and want the rest.
ne_deal_regular,They know your face. They sit back down before you've opened the bag.
ne_deal_regular_order,They know your face. First thing they ask: did you bring {0}?
ne_deal_order_asked,"Bring {0} next time, they say. They'll pay for it."
ne_deal_order_done,"{0}, as they asked. They add {1} for remembering."
ne_action_buy_out,Buy them out
ne_action_buy_out_info,{0} credits for what they carry
ne_buy_out_ok,You count out {0}. They empty their pockets and go.
ne_buy_out_fail,They'd rather take it off you.
ne_round_intro_sump,"Smoke from the squatters' island. Someone waves: the trader, back again."
ne_round_intro_annex,"In the cell block, families who never left. They've been waiting for you."
ne_round_intro_foundry,"The strikers' kitchen, behind the slag heap. They kept a seat for you."
ne_round_sell,Sell
ne_round_sell_info,"{0}, for {1} credits"
ne_round_sold,{0} for {1}.
ne_round_dry,Nobody has anything left to pay with.
ne_ledger_log_dealt,You sold below tonight. Some of them will remember the price.
```

(20 keys: exactly the keys Steps 1–3 name. V4 recounts.)

**Rationale:** voice matches `ne_bribe_ok`/`ne_trade_done`; quoted values contain commas.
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

1. Kit `ranch-meat`: T1's `ranch` kit items plus `{ "id": "raw_meat", "count": 3 }` (the rancher's meat, which T1's kit does not carry).
2. Bot `trader`: a copy of `careful` with two rules more — `{ "when": "val.scene.standoff", "pick": ["deal", "buy_out"] }` right after careful's `val.scene.standoff && val.loaded == 0` reload rule, and `{ "when": "val.scene.event", "pick": ["sell"] }` right before careful's first `val.scene.event` rule (`spare`, `search`).
3. Rows, appended after the last row (`N` = row count from Step 0), all `"bot": "trader"`, `"runs": 2000`:

```json
    { "area": "ne_sump", "kit": "water", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.water_merchant": 1 } },
    { "area": "ne_sump", "kit": "chem", "bot": "trader", "runs": 2000, "seed": 999 },
    { "area": "ne_sump", "kit": "chem", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.chemist": 1 } },
    { "area": "ne_sump", "kit": "ranch-meat", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.rancher": 1 } },
    { "area": "ne_sump", "kit": "fence", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.fence": 1 } },
    { "area": "ne_annex", "kit": "water", "bot": "trader", "runs": 2000, "seed": 1030, "game": { "start.water_merchant": 1 } },
    { "area": "ne_annex", "kit": "chem", "bot": "trader", "runs": 2000, "seed": 1030, "game": { "start.chemist": 1 } },
    { "area": "ne_annex", "kit": "fence", "bot": "trader", "runs": 2000, "seed": 1030, "game": { "start.fence": 1 } },
    { "area": "ne_foundry", "kit": "water", "bot": "trader", "runs": 2000, "seed": 1092, "game": { "start.water_merchant": 1 } },
    { "area": "ne_foundry", "kit": "chem", "bot": "trader", "runs": 2000, "seed": 1092, "game": { "start.chemist": 1 } },
    { "area": "ne_foundry", "kit": "fence", "bot": "trader", "runs": 2000, "seed": 1092, "game": { "start.fence": 1 } },
    { "area": "ne_sump", "kit": "water", "bot": "trader", "runs": 2000, "seed": 3101, "game": { "start.water_merchant": 1 },
      "memory": { "carry": true, "expect": { "ne_regulars_sump": { "min": 1 } } } }
```

4. `tally`: append `"deals", "deal_credits", "buyouts", "round_sales"`.
5. `expect.offered`: append `"deal", "buy_out", "sell"`.
6. `tools/matched.py` `EXCLUDED`: add the three Annex rows' indices (`N+5`, `N+6`, `N+7`) with reason `"trade row (dealing): own information block, not a gate row"`; if T1 added a trade-row information list, append these 12 rows there too.

**Rationale:** separate bot keeps T1/T2 rows (careful, same kits) as the "without Deal" twins on the same seeds; the carry row is the one where regulars, orders and the round build up night over night.
**Verification:** V8, V9, V10
**If this fails:** revert `sim.json` and `tools/matched.py`.

---

### Step 8: Safety evaluation and tuning

**Objective:** apply § Safety target; tune only for the ceiling.
**Confidence:** Medium (outcome unknown)
**Depends on:** Step 7

**Files:** `ExpeditionFramework/rules.json` (`deal_dc`, only if tuning), `ExpeditionFramework/events.json` (`deal` `when`, only for the per-night cap)

**Changes:** read cleared% / KO% of the 12 new rows and the reference rows (`runs[3]`, `[4]`, `[6]`, `[8]`, plus T1's same-kit careful rows and the knife careful rows `[10]`, `[11]`) from `<S>/run.txt`; write the table into the execution log; if any ceiling fails, apply the next tuning knob and re-run V6–V10.

**Rationale:** brief: trade nights need a ceiling as well as a floor; the floor is the cumulative target.
**Verification:** V11, judgment J1
**If this fails:** after all three knobs and a ceiling still fails → status Escalated with the table (a design question: Deal too strong at any DC).

---

### Step 9: Docs

**Objective:** shipped docs carry the rules and the numbers.
**Confidence:** High
**Depends on:** Step 8

**Files:** `docs/rules.md`, `docs/reputation.md`, `docs/ledger.md`, `docs/balance.md`, `docs/testing.md`

**Changes:**
- `rules.md`: new `## Dealing` after `## The peddler`: who buys (`deal_buyers`), what sells (bag stock vs own goods, the pocket-goods rule and why), price and purse, DC 6/3, failure, regulars, orders, Buy them out, the night round; Nerve never applies.
- `reputation.md`: table row "Sold below (Deal, the night round) | Lower level | +0.25 each".
- `ledger.md`: row "Dealt (`run.ledger_dealt`) | a Deal or a sale at the night round".
- `balance.md`: `## Trade nights: dealing` — Step 8's table, the target (floor/ceiling) and which bounds hold, tallies.
- `testing.md`: rows table line for `N..N+11`; § Special row notes `trader` (copy of `careful` + 2 rules; rules that never fire print `WARN … bots.trader[i] never picked an option`; only the two new rules must fire); matched `EXCLUDED` list.

**Verification:** V12
**If this fails:** revert docs.

---

### Step 10: Builds and full checks

**Objective:** release builds, ScanCheck, tools.
**Confidence:** High
**Depends on:** Step 9

**Files:** none

**Verification:** V5, V13, V14
**If this fails:** data-only change, so a build failure is environmental; record and fix paths.

---

## Verification Plan

`<S>` = this plan's scratch folder; `$sim` = `ef-sim.dll` from EF `main` with E1/E5; `<G>` = game folder; commands from the EF folder unless noted (pipe with `Set-Content -Encoding utf8`).

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | `git -C <repo-root> log --format=%B -40 master \| Select-String "Projex:"` and EF `git -C <ef> log --format=%B -40 main \| Select-String "2611300256"` | T1 and T2 plan trailers present on NE; E1 close present on EF | missing dependency |
| V1 | C1–C3 | `git -C <work-root> grep -c -e '"trade_stock"' -e '"deal_buyers"' -e '"deal_sold"' -e '"deal_regular"' -e '"ne_ledger_log_dealt"' -- ExpeditionFramework/rules.json` | `5` | missed data |
| V2 | C1–C5 | `dotnet $sim lint <work-root> --strict` | exit 0; `0 error(s)` | bad refs, unknown tags, memory read-not-written |
| V3 | C1, C4, C5 | `git -C <work-root> grep -c -e '"id": "deal"' -e '"id": "buy_out"' -e '"round_sell"' -e '"round_stop"' -- ExpeditionFramework/events.json`; `git -C <work-root> grep -c '"round_stop"' -- ExpeditionFramework/areas.json` | events.json ≥ 4; areas.json `3` | missing choice or pool |
| V4 | C10 | python: line counts of en/ja/zh each = base + 20; every new key in all three; `{n}` sets equal per key; values with edge spaces quoted | all true | parity, placeholders, trimmed spaces |
| V5 | C10 | `python tools/rumour_keys.py` (NE folder) | exit 0 | rumour/text drift |
| V6 | C7 | `dotnet $sim run <work-root> --runs 4000 --digest --tally \| Set-Content -Encoding utf8 <S>/run.txt`; `python <work-root>/tools/matched.py <work-root>/sim.json <S>/run.txt <S>/base-run.txt <S>/base-run.txt` | `all checks passed`; `existing table rows identical: N/N`; `existing digest lines identical: N/N`; gate line equals base's value, `PASS`; exit 0 | any pre-existing row moving |
| V7 | C7 | sorted `WARN`/`ERROR` lines of `dotnet $sim lint <work-root> --strict` vs `<S>/base-lint.txt` | identical; same final count line | new warnings |
| V8 | C8 | V6 re-run after Step 7; python over `<S>/run.txt` tally block: `deals` > 0 in the water/chem/ranch rows, `buyouts` > 0 in fence rows, `round_sales` > 0 in the carry row | all true; matched exit 0, prefix `N/N` both | dead Deal / Buy out / round |
| V9 | C8 | `Select-String -Path <S>/run.txt -Pattern "never picked" \| Select-String -Pattern "bots\.trader\[(10\|15)\]"` (careful's index 9 is the standoff reload, so `deal` lands at 10 and `sell` at 15) | no line for the two new rules | bot rule never fires |
| V10 | C8 | python: `EXCLUDED` in `tools/matched.py` contains `N+5, N+6, N+7`; matched prints `excluded Annex rows:` count = base + 3 | true | unpaired Annex row (exit 2) |
| V11 | C9 | python over `<S>/run.txt`: for each new row, KO ≥ area SMG careful KO and clear ≤ its clear; Sump rows clear ≤ `runs[3]` clear + 10 | all true | trader safer than an SMG |
| V12 | C11 | `git -C <work-root> grep -n -e "## Dealing" -- docs/rules.md`; `git -C <work-root> grep -n "## Trade nights: dealing" -- docs/balance.md`; `git -C <work-root> grep -c -e "ledger_dealt" -- docs/ledger.md`; `git -C <work-root> grep -c -e "trader" -- docs/testing.md` | heading; heading; ≥1; ≥2 | docs missing |
| V13 | C12 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<G>/Probably Stolen_Data/Managed/ -p:ZohApi=<G>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<G>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<S>/ne-install/`; same with `-p:SelfTests=true -p:InstallDir=<S>/ne-install-st/` | both exit 0 | build break |
| V14 | C12 | `dotnet run --project <Zoh>/tests/ScanCheck -- <S>/ne-install <G>/Probably Stolen_Data/Managed` and the same for `ne-install-st` | `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none` each | capability flags |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 Floor report: Sump trader rows against the brief's "near handmade 47.5% / 8%" and Annex/Foundry "survive like a gun"; each gap named with which later idea (T4, T7) would close it | C9 | a target to argue about, not a gate |
| J2 ja/zh text reads native and in NE's voice | C10 | language quality |
| J3 Deal does not read as bribe-with-extra-steps: run log of a few trader runs shows sales paying, stock leaving the bag, greetings and orders on the carry row | C1–C3 | design feel |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1, V2, V3, V8 | Deal offered and resolving |
| C2 | V1, V8, J3 | own goods at 150% in pinned rows |
| C3 | V2, V8 (carry row `expect`), J3 | regulars ≥ 1, orders written |
| C4 | V3, V8 | `round_sales` > 0 |
| C5 | V3, V8 | `buyouts` > 0 |
| C6 | V1, V12 | ledger case and rep term present |
| C7 | V6, V7 | `N/N` both, same gate, same lint |
| C8 | V8, V9, V10 | rows, rules, exclusions |
| C9 | V11, J1 | ceiling holds; floor reported |
| C10 | V4, V5, J2 | parity, voice |
| C11 | V12 | docs present |
| C12 | V13, V14 | builds clean |

---

## Rollback Plan

1. `projex-abandon <repo-root> master projex/2611300304-trade-deal --worktree` (nothing reaches `master` before close).
2. If already closed: `git -C <repo-root> revert <squash commit>`; memory names (`ne_regulars_*`, `ne_order_*`) left in saves read harmlessly once nothing reads them.

---

## Notes

### Decisions taken under the brief's defaults (the user may overturn)

- **D1 Handshake first, window later.** The doc's Deal "opens the trade window"; verified that a cart opens from a standoff but cannot filter what it buys, and that `ef-sim` cannot model a window sale. Deal therefore sells by plain effects (measurable), and the counter becomes a follow-up behind EF `carts.buys`.
- **D2 Pocket goods.** `bottled_water` and `cup_noodle` sell only as own goods (water merchant, apprentice). Listing them as bag stock would put Deal in the 13 random-player rows (kit `random2`) and move them. Rejected alternatives: gating on a stock count (random2 holds 6 sellables), on sim-only props (dishonest), or reading trade only (breaks "access is carried").
- **D3 Safety target** as § Safety target: ceiling enforced, floor reported; Deal never easier than a bribe.
- **D4** Commissary excluded from Deal and the round (theft job; guards on shift).

### EF dependency (for the follow-up "Deal counter", not for this plan)

Separate EF plan, serialized after E1/E5 and the EF area-lockdown work:
- `carts.X.buys`: an item filter of ids and pack `#tags` (item_tags/item_stats; lint error on `when`/`not` and engine tags, which cannot be resolved to ids). Loader resolves to an id list on `CartDef`.
- `src/Game/TradeCounter.cs` `CreateClient`: with `buys`, fill `StoreClient.clientBuyingIdList` (public) and do not add `ALL_TYPE`; without it, unchanged. Alternative if full filters are wanted: the public `willAcceptItem` setter with a delegate that matches the filter against the item's EF view — compiled, no reflection.
- `tools/EfSim/KitBridge.cs` `CloseTrade`: no cash lost when the request's stock is empty (a player cannot buy from an empty cart); otherwise unchanged, so existing digests stay.
- Docs `items.md` § Trading, CHANGELOG, a `tests/Sim` case.
- NE follow-up then: `deal_cart_<area>` carts (`buys` = the Deal filter's ids, `pays_percent` = `asks_percent` = 150 for own goods / 100, `budget` = remaining purse, `stock` empty) opened by a `trade` after `deal_sold`.

### Risks

- A4/A5 (item-scoped `val.*`, `set_text` from `item.name`): lint (V2) and the run log catch it; fallback: inline the expressions in the choice.
- T1 kits differ from A1: Step 7 substitutes; a `chem` kit without drugs means the chemist rows Deal nothing (V8 catches `deals` = 0).
- The round stop with 2000 runs may be rare outside the carry row; V8 checks only the carry row for `round_sales`.
- `give_loot drops_of` for enemies whose table is empty gives nothing; Buy them out still pays — acceptable, matches a spared enemy.

### Open Questions

- [ ] None blocking. D1–D4 are recorded defaults for the user to confirm or overturn.

### Split verdict

`No split — heuristic tripped (10 steps) but steps tightly coupled (rationale: one data surface, the gate proof must sit between data and rows, and the safety tuning reads the rows it just added).`
