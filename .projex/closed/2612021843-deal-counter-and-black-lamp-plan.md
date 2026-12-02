# Deal opens a counter, the camp sells at one, and the black lamp calls sellers

> **Status:** Complete
> **Completed:** 2026-12-02
> **Walkthrough:** 2612021843-deal-counter-and-black-lamp-walkthrough.md
> **Log:** 2612021843-deal-counter-and-black-lamp-log.md
> **Auto-Close:** Yes
> **Author:** Claude Opus 5.5 (plan-projex subagent, trade-window orchestration)
> **Parent:** 2612021843-cart-buys-and-sim-sale-plan.md (ExpeditionFramework)
> **Source:** user ruling 1d and "Black lamp" (2611302101-decisions-to-review-memo.md § Rulings: "build the trade window"; "goes into the trade-window follow-up, as the fence's way to call sellers"); 2611291852-trades-after-dark-imagine.md T3; 2611300304-trade-deal-plan.md (closed; D2–D6 stand)
> **Related Projex:** 2611300304-trade-deal-plan.md (closed; Deal, regulars, orders, camp) | 2611300304-trade-deal-walkthrough.md | 2611300305-trade-tools-keys-plan.md (closed; the black lamp deferred here) | 2612021843-cart-buys-and-sim-sale-plan.md (EF; required) | 2611302101-decisions-to-review-memo.md (Modding root)
> **Worktree:** Yes

---

## Summary

Deal stops being a one-click sale of one unit. Pressing Deal opens the buyers' **counter** at once — a cart that buys only Deal's goods (a trade's own goods at 150%, other stock at 100%), with their purse as its budget — and the player puts down what they choose. Closing a sale rolls Deal's check as it stands (bribe's DC, regulars' lower DC, "never easier than a bribe"): on a pass the sale stands as one Deal and the standoff ends; on a failure they keep what was put down, take back what the counter paid, and fight. Closing with nothing sold rolls nothing and leaves the standoff open without Deal. Orders are filled or placed once per Deal that stands; lower-level standing grows with the Deal's value on the game's trade scale (+0.25 per 100 credits). The night round's camp sells through the same counter (no roll). The fence's (anyone's) **black lamp** gets a use: lit once a night in a room, it raises the alarm by one and, on a roll that standing with the black market improves, calls sellers who open a counter of stolen goods at the fence's price and buy nothing from you.

**Scope:** NE only — `ExpeditionFramework/events.json`, `rules.json`, `kit.json`, `loot.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/{rules,balance,testing,reputation,ledger}.md`. No C#.
**Estimated Changes:** ~14 files; 2 carts, 1 loot table family (3), 1 event, 1 kit interaction, ~6 effects, ~3 values, ~12 text keys × 3 languages, 3 sim rows, 1 sim kit.

---

## Objective

### Problem / Gap / Need

The user ruled (1d) that Deal opens a real trade window as the next plan after Deal, and that the black lamp belongs to this work as the fence's way to call sellers. EF's cart buys (the parent plan) supply the counter: `buys` lines, `on_sold`, `run.trade_sold`, and a sale in ef-sim priced by `bridge.trade.value_stat`.

### Decisions (the user's answers of 2026-12-02 applied: Q1 → N1, N4, N8; Q2 → N7; Q3 → N6; Q4 → N5)

| # | Decision | Rejected alternative and why |
|---|---|---|
| N1 | **Deal = counter, then check (user, Q1).** The press opens the buyers' counter at once (`deal_cart`, the purse its budget; no roll yet) and the player puts down what they choose. Closing a sale rolls Deal's DC (`val.deal_dc` as before, shown on the button). Pass: the sale stands (the counter paid) and the standoff ends (N4). Failure: they keep what was put down and take back what the counter paid (`credits: -run.deal_paid`, the sum of `arg.price`), then fight. Closing with nothing sold rolls nothing (N4). The user: "If you hand over something, shouldn't that be the one that gets grabbed?" | Check first, then counter (this plan's first default, superseded 2026-12-02): a failure grabbed the dearest unit the select picked, not what the player chose to hand over. Paying only on a passed roll (a cart that pays 0, credits added after): the counter would show no prices and its budget would not bound the sale; taking back on failure keeps the game's own prices and budget, with no EF change. No check at all: Deal becomes a safe way out of any human standoff, easier than a bribe (Deal plan's ceiling) |
| N2 | **Deal is offered only when a unit can sell at its counter price:** the select's `when` becomes `val.deal_unit <= val.deal_purse` (was `item.stock_price <= val.deal_purse`, with pay capped at the purse). The select only gates the button now: nothing reads or consumes its item (N1). The counter refuses an item worth more than the budget left, so the old cap has no counter equivalent | Keeping the old `when`: an own-goods unit priced 150% above the purse would open a counter that can't buy it. Dropping `uses`: `carried()` counts by tag, not by price, so the button could show with nothing the purse covers |
| N3 | **One cart for Deal and the camp** (`deal_cart`): `buys` = own goods (`val.deal_own`) at 150, then `#trade_stock` at the cart's 100; `asks_percent` 150 (no line pays above it); no stock; budget `run.deal_budget`, set before each `new_cart`. Own goods follow Deal D2–D4: water and food only for the water merchant and apprentice (as `val.deal_own` already reads), one premium everywhere | Separate carts per trade: the same lines four times; a cart per place: same goods, same prices |
| N4 | **Closing:** a counter that sold anything rolls (N1). Pass: `end_event`, one Deal booked (`run.deals`, standing per N5, ledger), its units in `run.deal_units` and its credits (`run.deal_paid`) in `run.deal_credits`, orders once (N8). Failure: nothing booked; the take-back and the fight. A counter that sold nothing rolls nothing and leaves the standoff open with Deal gone for this standoff (`run.deal_passed`); the other choices remain. Credits come from the counter itself (the game pays at the counter; the sim adds them), so the only `credits` effect is the failure's take-back | Ending the standoff on an empty counter, or rolling on one: a free escape attempt with nothing handed over |
| N5 | **Standing scales with the Deal's value, as the store's (user, Q4):** once per Deal that stood and per camp sale, `run.rep_dealt` adds the credits the counter paid (`run.deal_paid`); `kit.json` lower-level `rep_book` reads `run.rep_dealt / 4` (hundredths: 25 per 100 credits, the trade scale's "a 200-credit sale is +0.5"; division drops the remainder) in place of `25 * run.rep_dealt`. A failed Deal books none; an order's bonus is not a counter sale and counts none. `ledger_dealt` stays +1 per Deal and per camp sale | A flat +0.25 per counter that sold (this plan's first default, superseded 2026-12-02): a 5-credit Deal would weigh as much as a 300-credit one. Per unit: a sack of water would buy standing by the bottle |
| N6 | **The camp sells at the counter too (user, Q3):** `round_sell` opens `deal_cart` with the camp's purse, with no roll (the one-click camp had none: regulars); closing takes what was paid off the purse; a counter that sold nothing closes the camp for the night (`run.round_idle`) | Keeping the camp one-click: two ways to sell the same goods to the same people |
| N7 | **The black lamp (user, Q2: this design as written):** a room action for anyone carrying `black_lamp` (the trade-tool rule: only the bag decides), once a night, not in the Commissary. Lighting it: alarm +1; then a roll, `clamp(40 + game.rep.black_market / 2, 5, 95)` %, calls sellers (event `lamp_sellers`): a cart of stolen goods from the night's tier (3, `stolen 40`) asking 60% of value from the fence (`val.trade_fence`), 85% from anyone else, buying nothing (`buys: []`). On a miss, nobody comes (the alarm stands) | The locker-owner reading of the T1 imagine (a hidden roll made known): the user's ruling names calling sellers. A seller who also buys: Deal and the camp are the selling side; the lamp is the fence's buying side, as in the shop |
| N8 | **Orders run once per Deal, on a passed roll:** `on_sold` only records — `run.deal_paid` += `arg.price`; `run.deal_code`/`$deal_item` from the first item sold, or from a later one that fills tonight's order (`val.order_here`) — and `deal_order` runs once in the pass branch: it fills the order if any sold unit matched, else places one for the first sold | `deal_order` per item in `on_sold` (this plan's first default): `on_sold` runs before `on_close`'s roll, so a failed Deal would still fill orders and pay their bonus, and one counter could fill an order and place another |

### Success Criteria

- [ ] C1 Deal: the press opens `deal_cart` (budget = the purse; no roll) and the standoff stays open while it is up; closing a sale rolls `val.deal_dc`: a pass ends the standoff and books one Deal (N4, N5), a failure takes back what the counter paid and fights, the goods staying with the buyers (N1); closing with nothing sold rolls nothing and removes Deal from this standoff. Offered only when a unit fits the purse at its price (N2); the button shows the purse and the DC.
- [ ] C2 Each item sold adds `arg.price` to `run.deal_paid` and records the order code (N8); `deal_order` runs once on a passed roll (orders filled and placed as before).
- [ ] C3 Camp: `round_sell` opens the counter with the camp's purse; spending lowers it; an empty sale closes the camp for the night (N6).
- [ ] C4 Black lamp as N7; `docs/rules.md` moves it from "Not keys (yet)" to the trade tools table.
- [ ] C5 Text: every new or changed key in en, ja and zh (CRLF kept).
- [ ] C6 Sim: `bridge.trade.value_stat: "stock_price"`; rows 0–130 and 143 byte-identical (table and digest lines) to base; trader rows 131–142 re-measured; 3 lamp rows appended; matched gate unchanged; BH `--with NE` digest identical.
- [ ] C7 Safety: the Deal plan's ceiling holds on every trader row and lamp row (§ Verification V10), using the Deal plan's tuning ladder if not.
- [ ] C8 Builds (Release, SelfTests) 0 errors; ZF ScanCheck clean; `lint --strict` adds no warning.
- [ ] C9 Docs: rules.md § Dealing and § Trade tools, balance.md § Trade nights: dealing, testing.md rows, reputation.md, ledger.md.
- [ ] C10 Standing (N5): lower-level `rep_book` reads `run.rep_dealt / 4`, `run.rep_dealt` the credits of Deals that stood and of camp sales; a failed Deal books none; BH `--with NE` digest identical (V6).

### Out of Scope

- EF changes (parent plan). Per-area demand (Deal D6). Selling to the lamp's sellers. A lamp in any loot table (the lamp comes from home). Workshop description text (the user's).

---

## Context

### Current State (NE `main` `ba7088b`; Deal merged `d4bd34b`)

- **Deal** (`events.json` `standoff` choice `deal`): `uses.select` = stock (`#trade_stock`, water for the water merchant, food for the apprentice) whose `item.stock_price <= val.deal_purse`, dearest by `val.deal_unit`; `do` sets `run.deal_paid` (`val.deal_pay = min(purse, unit)`), `run.deal_code`, `$deal_item` and consumes the unit; check `val.deal_dc` → `deal_sold` (credits, `deals`, `deal_credits`, `rep_dealt`, `ledger_dealt`, `ne_deal_ok`, `deal_order`) or `ne_deal_fail` + `fight_now`.
- **Camp** (`round_stop`, `round_sell`): purse `run.tip * 2`; one unit per press at `min(purse, unit)`, `stay` while the purse lasts.
- **Values** (`rules.json` 150–169): `deal_buyers`, `deal_purse`, `deal_own`, `deal_unit`, `deal_pay`, `deal_stock`, `regulars_here`, `order_here`, `deal_dc`, `round_open`.
- **Peddler** (`peddler_cart`, `after_counter`): the existing cart and counter pattern this plan copies (`trade` + `stay`, `"turn": false`).
- **Black lamp:** `black_lamp` appears nowhere in NE data; the fence start carries two (imagine T1 table); `docs/rules.md` lists it under "Not keys (yet)". The sim's `fence` kit carries none.
- **Sim:** 144 rows; trader rows 131–142, fence reference 143; bridge `"trade": { "opens": true, "lose_cash_up_to": 29, "cart": ["cart_goods"] }`; the `trader` bot picks `deal`/`buy_out` in standoffs, `sell` in events, never `counter` (`first_except`).

### After the parent plan (EF)

`buys` lines (first taking line prices), `"buys": []` = buys nothing; `trade.on_sold` per sold item (`item.`, `arg.price`) before `on_close`; `run.trade_sold`; ef-sim sells the kit's units the lines take, dearest first within the budget, priced `value_stat` × percent, and adds the credits; a cart with stock draws the usual purchase stand-in.

**Counter-first Deal (Q1) on this API**, checked against the EF plan: `on_sold` runs once per sale with `arg.price` before `on_close` (EF D6, C3; `FinishTrade` in its Step 1), so the counter's total is known when `on_close` rolls; `check`, `credits` (negative takes, if the player has enough), `fight_now` and `end_event` are effects (EF `docs/effects.md`), so `on_close` can roll, take back and fight; ef-sim's sale adds each price to the kit's credits (EF D8), so a sim failure takes back credits the sale really paid. **EF change needed: none.** Not offered by EF and not needed: holding payment until the roll (the take-back reaches the same end with the game's own prices and budget). Game-side timing (the standoff still open and fightable when `on_close` runs) is B2, confirmed by J1.

### Dependencies

- **Requires:** 2612021843-cart-buys-and-sim-sale-plan.md closed on EF `main` (Step 0). Met: EF closed it 2026-12-02, squashed into EF `main` as `ab43f49` (2612021843-cart-buys-and-sim-sale-walkthrough.md).
- **Blocks:** none.

### Key Files

| File | Change Summary |
|---|---|
| `ExpeditionFramework/events.json` | `deal_cart`, `lamp_cart`; Deal choice; `round_sell`; `round_stop` reset; `lamp_sellers` event |
| `ExpeditionFramework/rules.json` | effects `deal_open`, `deal_sold_item`, `deal_closed`, `round_closed`, `lamp_closed`; `deal_sold` and value `deal_pay` removed; value `lamp_chance` |
| `ExpeditionFramework/kit.json` | night interaction `lamp`; `run_end` lower-level `rep_book` term `run.rep_dealt / 4` |
| `ExpeditionFramework/loot.json` | `ne_lamp_goods0..2` |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | new and changed lines |
| `sim.json`, `tools/matched.py` | value_stat, kit, bot, rows, tally, offered; Annex lamp row excluded |
| `docs/*.md` | as C9 |

### Constraints

- Project rules: no reflection (no C# here); content-driven growth (nothing beyond what these scenes use).
- Deal plan D2–D6 stand (user ruling): own goods only for water and noodles (food), price = `unitValue` (`stock_price`), own goods 150%, one premium everywhere, regulars from the next night.
- Localization files are CRLF UTF-8: edit by exact-line replacement or append, never rewrite from a read stub; check sizes and `file` before and after.
- JSON files keep their comments and LF/CRLF as found.

### Assumptions

- B1 Superseded 2026-12-02 (N1, counter first): was "a check branch can `consume` the choice's `uses` item"; the choice now consumes nothing, the counter takes the goods.
- B2 In a standoff, `trade` + `stay` keeps the standoff open while the counter is up, and `on_close` (run in the choice's scope, EF `FinishTrade`) can `check`, `end_event` and `fight_now` on the standoff as the choice's own check could (ExpeditionRun: a choice ends the event unless `stay`; `end_event` → `EndEvent`). J1 confirms in game.
- B3 `game.rep.black_market` reads 0 in sim rows with no `game` pin, so lamp rows roll 40%.
- B4 The game's counter value for stock equals `stock_price` for undamaged stock; condition and stolen heat may lower it in game (the sim reads `stock_price`). J1 notes any gap.
- B5 What the counter paid is still in hand when `on_close` rolls (`deal_cart` has no stock, so nothing is bought in between), so `credits: -run.deal_paid` takes back exactly the sum of `arg.price` (`credits` takes only if the player has enough). Items bought back before closing are not in `on_sold` (EF D6, net), so they are neither booked nor taken back. J1 confirms.

---

## Implementation

### Step 0: Baselines

**Objective:** pre-change sim, lint and BH outputs.
**Confidence:** High
**Depends on:** EF plan closed on EF `main`
Do-Projex: Encouraged

From EF (`<EF>` main, after the parent plan closed): `dotnet build -c Release tools/EfSim`; `$sim` = `dotnet run -c Release --no-build --project <EF>/tools/EfSim --`. At NE base (before any edit):

```powershell
$sim run <NE> --digest --tally > <S>/base.txt
$sim lint <NE> --strict > <S>/base-lint.txt
$sim run <BH> --digest --with <NE> > <S>/base-bh.txt
python tools/matched.py sim.json <S>/base.txt > <S>/base-matched.txt
```

**Verification:** files non-empty; `base-matched.txt` exit 0; record the gate line.
**If this fails:** stop; report the EF/NE state.

---

### Step 1: Carts and the lamp's goods

**Objective:** C1, C3, C4 data.
**Confidence:** High
**Depends on:** Step 0
**Files:** `events.json` (`carts`), `loot.json`

`events.json` `carts`, after `peddler_cart`:

```json
    // Deal's counter, in a standoff and at the night round's camp: they buy a trade's own goods at 150% and other
    // stock at its value, nothing else, up to their purse (run.deal_budget, set before each new_cart). They sell
    // nothing; asks_percent 150 is there so no line pays above what they would ask.
    "deal_cart": {
      "name": "ne_deal_cart_name",
      "budget": "run.deal_budget",
      "asks_percent": 150,
      "pays_percent": 100,
      "buys": [
        { "items": { "when": "val.deal_own" }, "pays_percent": 150 },
        { "items": "#trade_stock" }
      ]
    },
    // Sellers the black lamp calls: stolen goods from the night's tier, the fence's price below anyone else's. They
    // buy nothing ("buys": []): the lamp is the buying side of the fence's trade.
    "lamp_cart": {
      "name": "ne_lamp_cart_name",
      "asks_percent": "val.trade_fence ? 60 : 85",
      "buys": [],
      "stock": [ { "loot": ["ne_lamp_goods0", "ne_lamp_goods1", "ne_lamp_goods2"], "index": "run.loot_tier", "count": 3 } ]
    }
```

`loot.json`, after `ne_tier2` (one table per tier; `stolen 40` as EF's documented heat example):

```json
    "ne_lamp_goods0": { "items": [ { "loot": "ne_tier0", "with": { "stolen": 40 } } ] },
    "ne_lamp_goods1": { "items": [ { "loot": "ne_tier1", "with": { "stolen": 40 } } ] },
    "ne_lamp_goods2": { "items": [ { "loot": "ne_tier2", "with": { "stolen": 40 } } ] },
```

Match the file's existing table shape (`"items"` vs a weighted list) at execution; the content is "one draw from the tier, stolen 40".

**Rationale:** N3, N7. `val.deal_own` already encodes Deal D2 (own goods per trade). Every `val.deal_own` item that isn't `#trade_stock` (water, food) is caught by line 1; line 2 takes the rest of the stock.
**Verification:** V1.
**If this fails:** fix shapes per lint.

---

### Step 2: Deal opens the counter

**Objective:** C1, C2, C10.
**Confidence:** Medium (B2, B5)
**Depends on:** Step 1
**Files:** `events.json` (`standoff`), `rules.json` (values, effects), `kit.json` (`run_end`)

`standoff.enter`: prepend `{ "set": { "var": "run.deal_passed", "value": 0 } }` (a new standoff offers Deal again).

Deal choice — before → after (comment rewritten; the check moves to `deal_closed`; `uses.select` first clause unchanged):

```json
        // Deal: the people in front of you open their purse at a counter that takes only stock (a trade's own goods at
        // 150%). What goes on it is handed over: closing a sale rolls bribe's DC, and on a failure they keep the goods,
        // take back what they paid, and it is a fight. Rolling before the counter would make a failure grab a unit the
        // player never put down. Nerve never steadies it.
        {
          "id": "deal", "label": "ne_action_deal", "group": "tactics",
          "info": [ { "text": "ne_action_deal_info", "args": [ "val.deal_purse", "val.deal_dc" ] } ],
          "when": "val.deal_buyers && val.deal_purse > 0 && !run.deal_passed",
          "uses": {
            // Offered only when one unit fits the purse at what the counter would pay for it. Nothing reads or takes the
            // item: the counter is where goods change hands.
            "select": { "all": [
              { "any": [ "#trade_stock", { "all": [ "#water", { "when": "val.trade_water_merchant" } ] }, { "all": [ "#food", { "when": "val.trade_apprentice" } ] } ] },
              { "when": "item.stock_price > 0 && val.deal_unit <= val.deal_purse" }
            ] },
            "each": false, "order": "-val.deal_unit"
          },
          "do": [ { "deal_open": {} } ]
        },
```

`rules.json`: remove value `deal_pay` and effect `deal_sold` (grep for other users first; V12). Add effects before `deal_order`:

```json
    // Deal's counter, no roll yet: the buyers' purse its budget. The standoff stays open while it is up.
    "deal_open": [
      { "set": { "var": "run.deal_budget", "value": "val.deal_purse" } },
      { "set": { "var": "run.deal_paid", "value": 0 } },
      { "set": { "var": "run.deal_code", "value": 0 } },
      { "new_cart": "deal_cart" },
      { "say": { "text": "ne_deal_open", "args": ["run.deal_budget"] } },
      { "trade": { "cart": "deal_cart", "on_sold": [ { "deal_sold_item": {} } ], "on_close": [ { "deal_closed": {} } ] } },
      { "stay": {} }
    ],
    // Each item they bought: what it fetched, and the code orders read (the first sold, unless a later one fills
    // tonight's order). Orders run once, on a passed roll (deal_closed): running them here, before the roll, would pay an
    // order's bonus on a Deal that ends in a fight.
    "deal_sold_item": [
      { "add": { "var": "run.deal_paid", "value": "arg.price" } },
      { "if": { "when": "run.deal_code == 0 || (val.order_here > 0 && item.stock_code == val.order_here)", "then": [
        { "set": { "var": "run.deal_code", "value": "item.stock_code" } },
        { "set_text": { "var": "run.$deal_item", "value": "item.name" } }
      ] } }
    ],
    // Closing Deal's counter. What was put down is handed over, so a sale rolls: a pass stands as one Deal however many
    // units it took (the counter already paid; standing grows with what it paid); a failure keeps the goods with them,
    // takes back what they paid, and it is a fight. No sale rolls nothing and the standoff goes on without Deal: a roll
    // on an empty counter would be a free escape attempt.
    "deal_closed": [ { "cond": [
      { "when": "run.trade_sold > 0", "do": [ { "check": {
        "die": 20, "dc": "val.deal_dc",
        "success": [
          { "win_cue": {} },
          { "add": { "var": "run.deals", "value": 1 } },
          { "add": { "var": "run.deal_units", "value": "run.trade_sold" } },
          { "add": { "var": "run.deal_credits", "value": "run.deal_paid" } },
          { "add": { "var": "run.rep_dealt", "value": "run.deal_paid" } },
          { "add": { "var": "run.ledger_dealt", "value": 1 } },
          { "say": { "text": "ne_deal_ok", "args": ["run.trade_sold", "run.deal_paid"], "tone": "good" } },
          { "deal_order": {} },
          { "end_event": {} }
        ],
        "failure": [
          { "fail_cue": {} },
          { "credits": "-run.deal_paid" },
          { "say": { "text": "ne_deal_fail", "args": ["run.trade_sold", "run.deal_paid"], "tone": "bad" } },
          { "fight_now": {} }
        ]
      } } ] },
      { "do": [
        { "set": { "var": "run.deal_passed", "value": 1 } },
        { "say": { "text": "ne_deal_passed", "tone": "bad" } }
      ] }
    ] } ],
```

`deal_order` is unchanged (it reads `run.deal_code` and `run.$deal_item`; its credits for a filled order still go through `credits`); it now runs once per Deal, on a passed roll (N8). Comments that say "sold unit" in `deal_order`/`deal_remember` stay true.

`kit.json` `run_end`, lower-level `rep_book` `n` (N5): `25 * run.rep_dealt` → `run.rep_dealt / 4`; its comment gains: dealing's standing sits on the game's trade scale, 25 hundredths per 100 credits the counter paid (a 200-credit sale is +0.5), from each Deal that stood and each camp sale; a flat amount per sale would weigh a 5-credit Deal as a 300-credit one.

**Rationale:** N1, N2, N4, N5, N8.
**Verification:** V1, V9, V12, V13; J1.
**If this fails:** B2 or B5 false in game (`on_close` can't roll, take back, fight or end the standoff) → stop, report (needs EF).

---

### Step 3: The camp sells at the counter

**Objective:** C3.
**Confidence:** High
**Depends on:** Step 2
**Files:** `events.json` (`round_sell`, `round_stop`), `rules.json`

`round_stop.enter` open branch: add `{ "set": { "var": "run.round_idle", "value": 0 } }`.

`round_sell` → after:

```json
    // The night round's camp: Deal's counter with the camp's purse, and no roll (regulars; the one-click camp had none).
    // A counter that sold nothing closes the camp for the night, as an empty sale at the standoff takes Deal away.
    "round_sell": {
      "id": "sell", "label": "ne_round_sell", "group": "supplies",
      "info": [ { "text": "ne_round_sell_info", "args": [ "run.round_purse" ] } ],
      "when": "run.round_purse > 0 && val.deal_stock > 0 && !run.round_idle",
      "turn": false,
      "do": [
        { "set": { "var": "run.deal_budget", "value": "run.round_purse" } },
        { "set": { "var": "run.deal_paid", "value": 0 } },
        { "new_cart": "deal_cart" },
        { "trade": { "cart": "deal_cart", "on_sold": [ { "add": { "var": "run.deal_paid", "value": "arg.price" } } ], "on_close": [ { "round_closed": {} } ] } },
        { "stay": {} }
      ]
    },
```

`rules.json` effect:

```json
    // Closing the camp's counter: what they paid leaves the purse. One sale session is one sale for the ledger, and
    // standing grows with what they paid, as a Deal's; the camp places and fills no order (as before).
    "round_closed": [ { "cond": [
      { "when": "run.trade_sold > 0", "do": [
        { "add": { "var": "run.round_purse", "value": "-min(run.round_purse, run.deal_paid)" } },
        { "add": { "var": "run.round_sales", "value": 1 } },
        { "add": { "var": "run.deal_units", "value": "run.trade_sold" } },
        { "add": { "var": "run.deal_credits", "value": "run.deal_paid" } },
        { "add": { "var": "run.rep_dealt", "value": "run.deal_paid" } },
        { "add": { "var": "run.ledger_dealt", "value": 1 } },
        { "say": { "text": "ne_round_sold", "args": ["run.trade_sold", "run.deal_paid"], "tone": "good" } },
        { "if": { "when": "run.round_purse <= 0", "then": [ { "say": "ne_round_dry" } ] } }
      ] },
      { "do": [ { "set": { "var": "run.round_idle", "value": 1 } } ] }
    ] } ],
```

**Rationale:** N6. `round_sales` now counts sessions, not units (tally reading changes; noted in balance.md).
**Verification:** V1, V9 (row 142 sells at the camp).
**If this fails:** stop and report; the one-click camp is no fallback without the user (Q3 chose the counter).

---

### Step 4: The black lamp

**Objective:** C4.
**Confidence:** Medium (design kept by the user, Q2; numbers untested)
**Depends on:** Step 1
**Files:** `kit.json`, `rules.json`, `events.json`

`rules.json` value: `"lamp_chance": "clamp(40 + game.rep.black_market / 2, 5, 95)"` (comment: the shop's lamp calls thieves at lamps × base + black market / 2, capped at 95; one lamp at night calls sellers, not thieves, so the base is a flat 40).

`kit.json` `kits.night.interactions`, after `search`:

```json
        // The black lamp: lit in a room once a night, a sign to anyone selling stolen goods. The light is seen (alarm
        // +1) whether or not anyone answers. Anyone carrying one can light it; the fence gets the better price.
        {
          "id": "lamp",
          "label": "ne_action_lamp", "info": [ { "text": "ne_action_lamp_info", "args": [ "val.lamp_chance" ] } ],
          "group": "explore",
          "when": "carried(black_lamp) > 0 && !run.lamp_lit && !run.commissary",
          "do": [
            { "set": { "var": "run.lamp_lit", "value": 1 } },
            { "alarm": 1 },
            { "cond": [
              { "when": "dice(1, 100) <= val.lamp_chance", "do": [ { "add": { "var": "run.lamp_calls", "value": 1 } }, { "event": "lamp_sellers" } ] },
              { "do": [ { "say": "ne_lamp_nobody" } ] }
            ] }
          ]
        },
```

`events.json` `events`, after `round_stop`:

```json
    // Sellers the black lamp called (kit.json lamp): their goods at the counter, once.
    "lamp_sellers": {
      "text": "ne_lamp_sellers_intro",
      "enter": [ { "new_cart": "lamp_cart" } ],
      "choices": [
        {
          "id": "lamp_browse", "label": "ne_lamp_browse", "group": "supplies",
          "info": [ { "text": "ne_lamp_browse_info", "args": [ "val.trade_fence ? 60 : 85" ] } ],
          "once": true, "turn": false,
          "do": [ { "trade": { "cart": "lamp_cart", "on_close": [ { "lamp_closed": {} } ] } }, { "stay": {} } ]
        },
        { "use": "move_on" }
      ]
    }
```

`rules.json` effect `lamp_closed`: `after_counter`'s cash lines (`ne_trade_paid` / nothing) then `say ne_lamp_gone`; no peddler flags.

`lamp_sellers` is not in any area's `events` list or the rooms forecast: it is only started by the lamp. If `event` refuses an event not in the area's list, add it with weight 0 / a `when` of `0` as the existing non-pool events (`straggler`, `cooler2`) are declared — copy their declaration.

**Rationale:** N7.
**Verification:** V1, V9 (lamp rows offer `lamp` and `lamp_browse`; `lamp_calls` ≈ 0.4); J3.
**If this fails:** drop Step 4 (Deal/camp stand alone); report.

---

### Step 5: Text (en, ja, zh)

**Objective:** C5.
**Confidence:** High
**Depends on:** Steps 2–4
**Files:** `Localization/en.csv`, `ja.csv`, `zh.csv` (CRLF, UTF-8; replace changed lines in place, append new ones after `ne_round_closed`)

| Key | en | Status |
|---|---|---|
| `ne_action_deal_info` | `Their purse: {0} credits. When you close a sale: DC {1}` | changed (args: purse, DC) |
| `ne_deal_open` | `They loosen up and count what they have: {0} credits. Show them what you've got.` | new |
| `ne_deal_ok` | `They take {0} of your goods and pay {1}. Nobody reaches for anything.` | changed (args: units, credits) |
| `ne_deal_passed` | `You close the bag. Nobody's buying now, and nobody's leaving either.` | new |
| `ne_deal_fail` | `They keep the {0} you put down, take back their {1} credits, and want the rest.` | changed (args: units, credits) |
| `ne_deal_cart_name` | `Buyers` | new |
| `ne_round_sell_info` | `They have {0} credits between them` | changed |
| `ne_round_sold` | `{0} of your goods for {1}.` | changed (args: units, credits) |
| `ne_action_lamp` | `Light the black lamp` | new |
| `ne_action_lamp_info` | `Seen by sellers, and by others: {0}% someone comes` | new |
| `ne_lamp_nobody` | `The lamp burns a while. Nobody comes but the echo.` | new |
| `ne_lamp_sellers_intro` | `Two shapes at the edge of the black light, bundles under their arms. They saw the lamp.` | new |
| `ne_lamp_browse` | `See what they brought` | new |
| `ne_lamp_browse_info` | `Asking {0}% of value` | new |
| `ne_lamp_cart_name` | `Lamp sellers` | new |
| `ne_lamp_gone` | `They melt back into the dark.` | new |

ja and zh: translate in the register of the neighbouring `ne_deal_*` / `ne_trade_*` lines (ja plain narrative, zh as `ne_deal_ok`), keeping `{0}`/`{1}`; changed lines replaced in place. Values bare unless they contain a comma (then quoted, as the file does).

**Verification:** V2, V1.
**If this fails:** fix keys/encoding; `git diff --stat` must show only the intended lines (no whole-file CRLF churn).

---

### Step 6: Sim

**Objective:** C6 inputs.
**Confidence:** High
**Depends on:** Steps 1–5
**Files:** `sim.json`, `tools/matched.py`

- `bridge.trade`: add `"value_stat": "stock_price"`.
- `kits`: `"fence-lamp"` = the `fence` kit plus `{ "id": "black_lamp", "count": 2 }` (the fence start's two).
- `bots.trader`: before `{ "pick": ["search"] }` insert `{ "pick": ["lamp"] }`; the event `sell` rule becomes `"pick": ["sell", "lamp_browse"]`. Neither is offered without a lamp, so other trader rows keep their choices.
- Deal needs no bot change: the bot's `deal` press opens the counter; ef-sim's sale (EF D8) sells every unit the lines take, dearest first, within the purse; then `on_close` rolls. The sim so measures the largest stake (a real player may put down less) and never closes a Deal counter empty (the select guarantees a unit at `val.deal_unit`, which is the sim's own price, `stock_price` × the line's percent); the empty-counter branch is J1's.
- `runs` append (144–146): `{ "area": "ne_sump", "kit": "fence-lamp", "bot": "trader", "runs": 2000, "seed": 999, "game": { "start.fence": 1 } }`, the same with `ne_annex` / seed 1030 and `ne_foundry` / seed 1092 (the fence trader rows 135, 138, 141 are their no-lamp references).
- `tally` append `"deal_units", "lamp_calls"`; `expect.offered` append `"lamp", "lamp_browse"`.
- `tools/matched.py` `EXCLUDED`: `145: "trade row (black lamp): own information block, not a gate row"`.

**Verification:** V3, V4.
**If this fails:** fix the row shapes per ef-sim's message.

---

### Step 7: Measure, tune, document

**Objective:** C7, C9.
**Confidence:** Medium (numbers unknown until run)
**Depends on:** Step 6

1. `$sim run <NE> --digest --tally > <S>/new.txt`; V3–V6.
2. Safety (V10) at `--runs 4000` for rows 131–146 and their references (4, 6, 8, 126, 127, 143, the handmade careful Sump row): if a Deal row breaks the ceiling, step the Deal plan's ladder — `deal_dc` 6 → 7 → 8, then regulars' DC 3 → 5, then a cap of 2 Deals a night (`run.deals < 2` in the Deal `when`) — re-running after each; report the step reached. A lamp row must not knock out less than its fence trader row (135/138/141) by more than 1.0 point (the lamp only adds alarm).
3. Docs:
   - `docs/rules.md` § Dealing: Deal = the buyers' counter at once (purse, prices, what they take); closing a sale rolls bribe's DC (shown on the button): a pass stands as one Deal, a failure keeps the goods with them, takes back the credits and fights; closing with nothing sold rolls nothing and Deal is gone for the standoff; the camp's counter (no roll); standing by the sale's value. § Trade tools: row `| #— | `black_lamp` (fence) | Any room, once a night | Alarm +1; 40% + black market / 2 (5–95) calls sellers: three stolen goods from the night's tier at 60% (the fence) or 85% |`; remove "the black lamp" from "Not keys (yet)".
   - `docs/balance.md` § Trade nights: dealing: new table (rows 131–146: cleared/KO, Deals, units, credits, buy-outs, lamp calls), the ceiling paragraph with the new numbers, that `round_sales` now counts camp sessions, and the Deal's failure (goods kept, credits taken back).
   - `docs/testing.md`: rows 131–143 description (Deal opens the counter; `value_stat`), rows 144–146 (lamp), tally names.
   - `docs/reputation.md` row "Sold below" → `| Sold below ([Dealing](rules.md#dealing): a Deal in a standoff that stood, a sale at the night round's camp) | Lower level | +0.25 per 100 credits the counter paid, once per Deal or camp sale (a 200-credit Deal is +0.5, the trade scale below); a failed Deal books nothing |`.
   - `docs/ledger.md` Dealt row: "a Deal in a standoff that stood (a failed one is no sale) or a sale at the night round's camp (one per counter that sold)".

**Verification:** V10, V11.
**If this fails:** ladder exhausted → stop, report numbers (user decision).

---

## Verification Plan

`<S>` = this execution's scratch subfolder; `$sim` as Step 0; `<G>` game root. Commands from the NE work root.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1–C5 C8 | `$sim lint <NE> --strict > <S>/new-lint.txt`; compare the count line with `base-lint.txt` | 0 errors; warnings ≤ base | shape, unknown effect/value/key, missing text |
| V2 | C5 | python (scratch `<S>/keys.py`): for each key in the Step 5 table, exactly one line in each of en/ja/zh; `{n}` placeholders equal across the three; `file Localization/*.csv` still "with CRLF line terminators"; `git diff --numstat Localization` ≤ 25 lines per file | all hold | missing translation, whole-file churn |
| V3 | C6 | python `<S>/byrow.py <S>/base.txt <S>/new.txt`: table (`ne_`) and `digest runs[i]` lines identical for every i in 0–130 and 143; rows 144–146 present | identical; 3 new rows | a change leaking outside trader rows (e.g. a bot rule or the lamp offered without a lamp) |
| V4 | C6 | `python tools/matched.py sim.json <S>/new.txt` | exit 0; gate line equals `base-matched.txt`'s | Annex coverage (row 145), gate drift |
| V5 | C6 | `python tools/rumour_keys.py` | as base | rumour key drift |
| V6 | C6 | `$sim run <BH> --digest --with <NE> > <S>/new-bh.txt`; `cmp` with base | identical | NE change reaching BH |
| V7 | C8 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged="<G>/Probably Stolen_Data/Managed/" -p:ZohApi=… -p:ZohApi2=… -p:InstallDir="<S>/ne-install/"` and the SelfTests variant (as the Deal plan's build rows) | 0 errors | packaging/content copy |
| V8 | C8 | ZF ScanCheck on `<S>/ne-install/` (as the Deal plan) | HARD FLAGS 0, PENDING 0 | — |
| V9 | C1–C4 | from `<S>/new.txt` tally: rows 131–134, 136, 137, 139, 140, 142: `deals` > 0 and `deal_units` ≥ `deals`; row 142 `round_sales` > 0 and `orders_filled` > 0; rows 144–146 `lamp_calls` in 0.3–0.5; `expect.offered` passes (`lamp`, `lamp_browse` seen) | all hold | counter not opening, sale not booked, lamp dead |
| V10 | C7 | python `<S>/ceiling.py` on a 4000-run output: each Deal row KO ≥ its area's SMG careful row KO and cleared ≤ it; Sump Deal rows cleared ≤ handmade careful + 10 and KO ≥ its − 3.0; fence rows (135, 138, 141, 144–146) KO ≥ their no-dealing row (126, 143, 127) − 0.0; lamp rows KO ≥ fence trader row − 1.0 | all hold (after the ladder) | a trader safer than a gun |
| V11 | C9 | `git grep -c -e "counter" -e "black_lamp" -- docs/rules.md docs/balance.md docs/testing.md`; `git grep -n "Not keys (yet)" docs/rules.md` shows no `black lamp` | ≥ 1 each; lamp gone from "Not keys" | stale docs |
| V12 | C1 | `git grep -n -e "deal_sold\"" -e "deal_pay\"" -e "val.deal_pay" -- ExpeditionFramework docs` | no output | dangling references |
| V13 | C10 | `git grep -n -e "rep_dealt" -- ExpeditionFramework/kit.json ExpeditionFramework/rules.json ExpeditionFramework/events.json` | kit.json shows `run.rep_dealt / 4` and no `25 * run.rep_dealt`; every `rep_dealt` add reads `run.deal_paid` (in `deal_closed` success and `round_closed`) | flat standing left behind; standing booked on a failed Deal |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 In game (user installs): a water merchant Deal — the button shows the purse and the DC; the counter opens titled "Buyers" with the purse as budget; bottles show +50%, other stock at value, a knife greyed out; sell two, close: the roll is logged; on a pass the standoff ends, "2 of your goods for N", credits up by N, an order placed or filled; on a failure the two bottles stay gone, credits drop back by N, a fight; again with nothing sold: no roll, the standoff stays, Deal gone | C1 C2, B2 B4 B5 | the game's counter UI |
| J2 In game: the camp's counter on a regulars night; the purse falls by what they spent; an empty close closes the camp | C3 | same |
| J3 In game, fence start with her lamps: "Light the black lamp" in a room, once; alarm +1; sellers' counter at 60%, three goods, nothing of yours taken; non-fence with a lamp sees 85% | C4 | same |
| J4 Text read-through in ja/zh (tone matches neighbours) | C5 | language judgment |

### Acceptance Criteria Validation

| Criterion | Check IDs |
|-----------|-----------|
| C1 | V1, V9, V12, J1 |
| C2 | V9 (orders_filled on 142), J1 |
| C3 | V9, J2 |
| C4 | V1, V9, J3 |
| C5 | V2, J4 |
| C6 | V3, V4, V5, V6 |
| C7 | V10 |
| C8 | V1, V7, V8 |
| C9 | V11 |
| C10 | V6, V13 |

---

## Rollback Plan

Ephemeral branch; abandon with `projex-abandon --worktree`. After close: `git revert` the squash commit (Deal returns to the one-click sale; EF's `buys` stays harmless).

---

## Revision Log

- **2026-12-02:** Applied the user's answers to Q1–Q4. Q1: N1 superseded, Deal opens the counter on the press and rolls on closing a sale (failure: goods kept, credits taken back, fight; empty counter: no roll); orders moved to the passed roll (new N8); N2, N4, C1, C2 rewritten; B1 superseded, B2 widened, B5 added; Step 2 and Step 3 code; text rows `ne_action_deal_info`, `ne_deal_fail`; Step 6 sim note; J1; risk "the player picks the stake". Q4: N5 rewritten, standing scales with the counter's credits (`rep_book` term `run.rep_dealt / 4`), new C10 and V13, reputation.md and ledger.md planned rows. Q2, Q3: N7, N6 kept as written. EF feasibility checked against 2612021843-cart-buys-and-sim-sale-plan.md (D6, D8, `FinishTrade`): no EF change needed (§ After the parent plan). Status Draft → Blocked (finalized; Ready when the EF plan closes) — trigger: user answers 2026-12-02 relayed by the orchestrator ("If you hand over something, shouldn't that be the one that gets grabbed?"; Q4 "match the store").

- **2026-12-02:** Status Blocked → Ready; § Dependencies marks the EF requirement met — trigger: 2612021843-cart-buys-and-sim-sale-plan.md closed, squashed into EF `main` as `ab43f49` (EF `.projex/closed/` holds its plan, log and walkthrough).

---

## Notes

### Risks

- **Credits per Deal rise** (every affordable unit instead of one): the purse (twice the drops' credits) still caps them; balance.md reports the new figure. If the ceiling holds, money is not a safety bound; if the user finds it too rich, halve the purse for the counter (one value).
- **The player picks the stake** (N1): one cheap unit on the counter buys the same roll as a full sale, and a failure then costs only that unit. The escape odds are the old Deal's (same DC); only the loss on failure is now the player's choice, which is the user's ruling. The sim sells every unit that fits, so it measures the largest stake, not this probe. If play shows Deal used as a cheap escape: a floor (a sale under N credits closes as an empty counter, no roll) is one `when` in `deal_closed`, a user call not taken here.
- **Standing from a big Deal** (N5): a full purse is the night's largest lower-level gain from dealing (+0.25 per 100 credits); the ±1.5 nightly cap and the 2.0 weekly budget bound it. balance.md's `deal_credits` per row shows what a Deal row books.
- **Lamp farming:** once a night, three goods, at 60% of value with heat 40; resold at home through the fence's own shop this is a small margin. The user kept these numbers (Q2); price, count and heat are one value each if play says otherwise.
- **Sim vs game value** (B4): the sim prices at `stock_price`; the game's counter at the item's negotiated value. J1 notes the gap.
- **`round_sales` meaning changes** (sessions, not units): balance.md says so; `deal_units` carries units.

### Split decision

`No split — heuristic tripped (~8 steps; > 400 lines) but one scene family on one cart: Deal, the camp and the lamp share the carts, text and one sim re-measure; splitting the lamp out would cost a second baseline and safety run for three rows.` The lamp (Step 4 and its rows) can still be dropped without touching the rest (Step 4's If this fails).

### Open Questions (for the user)

- [x] **Q1 Deal's flow (N1):** answered 2026-12-02: counter first, then the roll on closing; a failure keeps what was put down, unpaid (credits taken back), and fights; an empty counter rolls nothing (N1, N4, N8).
- [x] **Q2 What the black lamp does at night (N7):** answered 2026-12-02: the default design, as written.
- [x] **Q3 The camp (N6):** answered 2026-12-02: the counter too.
- [x] **Q4 Standing (N5):** answered 2026-12-02: match the store, scaled by the Deal's value on the trade scale (+0.25 per 100 credits), once per Deal, not a flat +0.25.
