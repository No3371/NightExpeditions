# Deal opens a counter, the camp sells at one, and the black lamp calls sellers

> **Status:** Draft (ready to execute on the defaults below once the user answers Q1–Q4, or accepts them; blocked on 2612021843-cart-buys-and-sim-sale-plan.md closing in EF)
> **Author:** Claude Opus 5.5 (plan-projex subagent, trade-window orchestration)
> **Parent:** 2612021843-cart-buys-and-sim-sale-plan.md (ExpeditionFramework)
> **Source:** user ruling 1d and "Black lamp" (2611302101-decisions-to-review-memo.md § Rulings: "build the trade window"; "goes into the trade-window follow-up, as the fence's way to call sellers"); 2611291852-trades-after-dark-imagine.md T3; 2611300304-trade-deal-plan.md (closed; D2–D6 stand)
> **Related Projex:** 2611300304-trade-deal-plan.md (closed; Deal, regulars, orders, camp) | 2611300304-trade-deal-walkthrough.md | 2611300305-trade-tools-keys-plan.md (closed; the black lamp deferred here) | 2612021843-cart-buys-and-sim-sale-plan.md (EF; required) | 2611302101-decisions-to-review-memo.md (Modding root)
> **Worktree:** Yes

---

## Summary

Deal stops being a one-click sale of one unit. The check stays where it is (bribe's DC, regulars' lower DC, "never easier than a bribe"); on success the buyers open a **counter** — a cart that buys only Deal's goods (a trade's own goods at 150%, other stock at 100%), with their purse as its budget — and the player sells what they choose. Each item sold fills or places orders as a sold unit did; closing with a sale ends the standoff as a Deal did, closing with none leaves the standoff open without Deal. The night round's camp sells through the same counter. The fence's (anyone's) **black lamp** gets a use: lit once a night in a room, it raises the alarm by one and, on a roll that standing with the black market improves, calls sellers who open a counter of stolen goods at the fence's price and buy nothing from you.

**Scope:** NE only — `ExpeditionFramework/events.json`, `rules.json`, `kit.json`, `loot.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/{rules,balance,testing,reputation,ledger}.md`. No C#.
**Estimated Changes:** ~14 files; 2 carts, 1 loot table family (3), 1 event, 1 kit interaction, ~6 effects, ~3 values, ~12 text keys × 3 languages, 3 sim rows, 1 sim kit.

---

## Objective

### Problem / Gap / Need

The user ruled (1d) that Deal opens a real trade window as the next plan after Deal, and that the black lamp belongs to this work as the fence's way to call sellers. EF's cart buys (the parent plan) supply the counter: `buys` lines, `on_sold`, `run.trade_sold`, and a sale in ef-sim priced by `bridge.trade.value_stat`.

### Decisions (defaults; Q1–Q4 ask the user about N1, N5, N6, N7)

| # | Decision | Rejected alternative and why |
|---|---|---|
| N1 | **Deal = check, then counter.** On the press, Deal's DC is rolled as today. Success: the counter opens with the purse as budget. Failure: they grab the dearest unit Deal would have sold (the unit the select picks) and fight — the old Deal's loss on failure, so a failed Deal still costs as a failed bribe does | Counter first, check after (H): the player would sell, then roll, and a failure after a sale needs the sale undone or kept (a free sale before a fight). No check at all: Deal becomes a safe way out of any human standoff, easier than a bribe (Deal plan's ceiling) |
| N2 | **Deal is offered only when a unit can sell at its counter price:** the select's `when` becomes `val.deal_unit <= val.deal_purse` (was `item.stock_price <= val.deal_purse`, with pay capped at the purse). The counter refuses an item worth more than the budget left, so the old cap has no counter equivalent | Keeping the old `when`: an own-goods unit priced 150% above the purse would pass the check and open a counter that can't buy it |
| N3 | **One cart for Deal and the camp** (`deal_cart`): `buys` = own goods (`val.deal_own`) at 150, then `#trade_stock` at the cart's 100; `asks_percent` 150 (no line pays above it); no stock; budget `run.deal_budget`, set before each `new_cart`. Own goods follow Deal D2–D4: water and food only for the water merchant and apprentice (as `val.deal_own` already reads), one premium everywhere | Separate carts per trade: the same lines four times; a cart per place: same goods, same prices |
| N4 | **Closing:** a counter that sold anything ends the standoff (`end_event`) and books one Deal (`run.deals`, standing, ledger), its units in `run.deal_units` and its credits in `run.deal_credits`. One that sold nothing leaves the standoff open with Deal gone for this standoff (`run.deal_passed`); the other choices remain. Credits come from the counter itself (the game pays at the counter; the sim adds them), so no `credits` effect | Ending the standoff on an empty counter: Deal would be a free escape with a check no harder than a bribe's and no cost |
| N5 | **Standing counts per Deal (per counter that sold), not per unit:** `run.rep_dealt` +1 per Deal and per camp sale session; `ledger_dealt` likewise | Per unit: a sack of water would buy lower-level standing by the bottle |
| N6 | **The camp sells at the counter too:** `round_sell` opens `deal_cart` with the camp's purse; closing takes what was spent off the purse; a counter that sold nothing closes the camp for the night (`run.round_idle`) | Keeping the camp one-click: two ways to sell the same goods to the same people |
| N7 | **The black lamp (default; Q2):** a room action for anyone carrying `black_lamp` (the trade-tool rule: only the bag decides), once a night, not in the Commissary. Lighting it: alarm +1; then a roll, `clamp(40 + game.rep.black_market / 2, 5, 95)` %, calls sellers (event `lamp_sellers`): a cart of stolen goods from the night's tier (3, `stolen 40`) asking 60% of value from the fence (`val.trade_fence`), 85% from anyone else, buying nothing (`buys: []`). On a miss, nobody comes (the alarm stands) | The locker-owner reading of the T1 imagine (a hidden roll made known): the user's ruling names calling sellers. A seller who also buys: Deal and the camp are the selling side; the lamp is the fence's buying side, as in the shop |

### Success Criteria

- [ ] C1 Deal: check as today; success opens `deal_cart` (budget = the purse) and the standoff stays open while it does; on close, a sale ends the standoff and books Deal (N4, N5), no sale removes Deal from this standoff; failure loses the dearest unit and fights (N1). Offered only when a unit fits the purse at its price (N2).
- [ ] C2 Each item sold sets `run.deal_code`/`$deal_item` from it and runs `deal_order` (orders filled and placed as before).
- [ ] C3 Camp: `round_sell` opens the counter with the camp's purse; spending lowers it; an empty sale closes the camp for the night (N6).
- [ ] C4 Black lamp as N7; `docs/rules.md` moves it from "Not keys (yet)" to the trade tools table.
- [ ] C5 Text: every new or changed key in en, ja and zh (CRLF kept).
- [ ] C6 Sim: `bridge.trade.value_stat: "stock_price"`; rows 0–130 and 143 byte-identical (table and digest lines) to base; trader rows 131–142 re-measured; 3 lamp rows appended; matched gate unchanged; BH `--with NE` digest identical.
- [ ] C7 Safety: the Deal plan's ceiling holds on every trader row and lamp row (§ Verification V10), using the Deal plan's tuning ladder if not.
- [ ] C8 Builds (Release, SelfTests) 0 errors; ZF ScanCheck clean; `lint --strict` adds no warning.
- [ ] C9 Docs: rules.md § Dealing and § Trade tools, balance.md § Trade nights: dealing, testing.md rows, reputation.md, ledger.md.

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

### Key Files

| File | Change Summary |
|---|---|
| `ExpeditionFramework/events.json` | `deal_cart`, `lamp_cart`; Deal choice; `round_sell`; `round_stop` reset; `lamp_sellers` event |
| `ExpeditionFramework/rules.json` | effects `deal_open`, `deal_sold_item`, `deal_closed`, `round_closed`, `lamp_closed`; `deal_sold` and value `deal_pay` removed; value `lamp_chance` |
| `ExpeditionFramework/kit.json` | night interaction `lamp` |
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

- B1 A check branch can `consume` the choice's `uses` item (the item stays in scope through the check). Verify in Step 2 with lint and a sim row; if not, consume in `do` and give it back on success with `give_item` — record which.
- B2 In a standoff, `trade` + `stay` keeps the standoff open while the counter is up, and `end_event` from `on_close` ends it as a choice would (ExpeditionRun: a choice ends the event unless `stay`; `end_event` → `EndEvent`). J1 confirms in game.
- B3 `game.rep.black_market` reads 0 in sim rows with no `game` pin, so lamp rows roll 40%.
- B4 The game's counter value for stock equals `stock_price` for undamaged stock; condition and stolen heat may lower it in game (the sim reads `stock_price`). J1 notes any gap.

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

**Objective:** C1, C2.
**Confidence:** Medium (B1, B2)
**Depends on:** Step 1
**Files:** `events.json` (`standoff`), `rules.json` (values, effects)

`standoff.enter`: prepend `{ "set": { "var": "run.deal_passed", "value": 0 } }` (a new standoff offers Deal again).

Deal choice — before → after (comment rewritten; `uses.select` first clause unchanged):

```json
        // Deal: on bribe's DC the people in front of you open their purse and you sell them what you choose, at a
        // counter that takes only stock (a trade's own goods at 150%). On a failure they grab the dearest unit and it
        // is a fight, as a failed bribe keeps the credits. The check comes first: a counter before it would let a
        // sale stand before a fight. Nerve never steadies it.
        {
          "id": "deal", "label": "ne_action_deal", "group": "tactics",
          "info": [ { "text": "ne_action_deal_info", "args": [ "val.deal_purse" ] } ],
          "when": "val.deal_buyers && val.deal_purse > 0 && !run.deal_passed",
          "uses": {
            // Offered only when one unit fits the purse at what the counter would pay for it; the dearest is the one
            // they grab on a failure.
            "select": { "all": [
              { "any": [ "#trade_stock", { "all": [ "#water", { "when": "val.trade_water_merchant" } ] }, { "all": [ "#food", { "when": "val.trade_apprentice" } ] } ] },
              { "when": "item.stock_price > 0 && val.deal_unit <= val.deal_purse" }
            ] },
            "each": false, "order": "-val.deal_unit"
          },
          "do": [ { "set_text": { "var": "run.$deal_item", "value": "item.name" } } ],
          "check": {
            "die": 20, "dc": "val.deal_dc",
            "success": [ { "win_cue": {} }, { "deal_open": {} } ],
            "failure": [ { "fail_cue": {} }, { "consume": 1 }, { "say": { "text": "ne_deal_fail", "args": ["run.$deal_item"], "tone": "bad" } }, { "fight_now": {} } ]
          }
        },
```

`rules.json`: remove value `deal_pay` and effect `deal_sold` (grep for other users first; V12). Add effects before `deal_order`:

```json
    // A Deal that passed its check: the buyers' counter, their purse its budget. The standoff stays open while it is up.
    "deal_open": [
      { "set": { "var": "run.deal_budget", "value": "val.deal_purse" } },
      { "new_cart": "deal_cart" },
      { "say": { "text": "ne_deal_open", "args": ["run.deal_budget"] } },
      { "trade": { "cart": "deal_cart", "on_sold": [ { "deal_sold_item": {} } ], "on_close": [ { "deal_closed": {} } ] } },
      { "stay": {} }
    ],
    // Each item they bought: orders read its code, as a sold unit's.
    "deal_sold_item": [
      { "set": { "var": "run.deal_code", "value": "item.stock_code" } },
      { "set_text": { "var": "run.$deal_item", "value": "item.name" } },
      { "deal_order": {} }
    ],
    // Closing Deal's counter. A sale is one Deal however many units it took (standing and the ledger count Deals, so a
    // sack of bottles buys no more standing than one); the counter already paid. No sale: the standoff goes on
    // without Deal, which would otherwise be a free way out on a passed check.
    "deal_closed": [ { "cond": [
      { "when": "run.trade_sold > 0", "do": [
        { "add": { "var": "run.deals", "value": 1 } },
        { "add": { "var": "run.deal_units", "value": "run.trade_sold" } },
        { "add": { "var": "run.deal_credits", "value": "run.trade_cash" } },
        { "add": { "var": "run.rep_dealt", "value": 1 } },
        { "add": { "var": "run.ledger_dealt", "value": 1 } },
        { "say": { "text": "ne_deal_ok", "args": ["run.trade_sold", "run.trade_cash"], "tone": "good" } },
        { "end_event": {} }
      ] },
      { "do": [
        { "set": { "var": "run.deal_passed", "value": 1 } },
        { "say": { "text": "ne_deal_passed", "tone": "bad" } }
      ] }
    ] } ],
```

`deal_order` is unchanged (it reads `run.deal_code` and `run.$deal_item`; its credits for a filled order still go through `credits`). Comments that say "sold unit" in `deal_order`/`deal_remember` stay true.

**Rationale:** N1, N2, N4, N5.
**Verification:** V1, V9, V12; J1.
**If this fails:** B1 false → consume in `do` + `give_item` back in `deal_open` (record); B2 false → stop, report (needs EF).

---

### Step 3: The camp sells at the counter

**Objective:** C3.
**Confidence:** High
**Depends on:** Step 2
**Files:** `events.json` (`round_sell`, `round_stop`), `rules.json`

`round_stop.enter` open branch: add `{ "set": { "var": "run.round_idle", "value": 0 } }`.

`round_sell` → after:

```json
    // The night round's camp: Deal's counter with the camp's purse. A counter that sold nothing closes the camp for
    // the night, as an empty sale at the standoff takes Deal away.
    "round_sell": {
      "id": "sell", "label": "ne_round_sell", "group": "supplies",
      "info": [ { "text": "ne_round_sell_info", "args": [ "run.round_purse" ] } ],
      "when": "run.round_purse > 0 && val.deal_stock > 0 && !run.round_idle",
      "turn": false,
      "do": [
        { "set": { "var": "run.deal_budget", "value": "run.round_purse" } },
        { "new_cart": "deal_cart" },
        { "trade": { "cart": "deal_cart", "on_close": [ { "round_closed": {} } ] } },
        { "stay": {} }
      ]
    },
```

`rules.json` effect:

```json
    // Closing the camp's counter: what they spent leaves the purse. One sale session is one sale for standing and the
    // ledger; the camp places and fills no order (as before).
    "round_closed": [ { "cond": [
      { "when": "run.trade_sold > 0", "do": [
        { "add": { "var": "run.round_purse", "value": "-min(run.round_purse, run.trade_cash)" } },
        { "add": { "var": "run.round_sales", "value": 1 } },
        { "add": { "var": "run.deal_units", "value": "run.trade_sold" } },
        { "add": { "var": "run.deal_credits", "value": "run.trade_cash" } },
        { "add": { "var": "run.rep_dealt", "value": 1 } },
        { "add": { "var": "run.ledger_dealt", "value": 1 } },
        { "say": { "text": "ne_round_sold", "args": ["run.trade_sold", "run.trade_cash"], "tone": "good" } },
        { "if": { "when": "run.round_purse <= 0", "then": [ { "say": "ne_round_dry" } ] } }
      ] },
      { "do": [ { "set": { "var": "run.round_idle", "value": 1 } } ] }
    ] } ],
```

**Rationale:** N6. `round_sales` now counts sessions, not units (tally reading changes; noted in balance.md).
**Verification:** V1, V9 (row 142 sells at the camp).
**If this fails:** revert to the one-click camp (N6 is Q3).

---

### Step 4: The black lamp

**Objective:** C4.
**Confidence:** Medium (design is Q2's default)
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
| `ne_action_deal_info` | `Their purse: {0} credits` | changed |
| `ne_deal_open` | `They loosen up and count what they have: {0} credits. Show them what you've got.` | new |
| `ne_deal_ok` | `They take {0} of your goods and pay {1}. Nobody reaches for anything.` | changed (args: units, credits) |
| `ne_deal_passed` | `You close the bag. Nobody's buying now, and nobody's leaving either.` | new |
| `ne_deal_fail` | unchanged text (`They take the {0} and want the rest.`) | — |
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
   - `docs/rules.md` § Dealing: Deal = check, then the buyers' counter (purse, prices, what they take, closing with or without a sale, the failure's lost unit); the camp's counter; standing per Deal. § Trade tools: row `| #— | `black_lamp` (fence) | Any room, once a night | Alarm +1; 40% + black market / 2 (5–95) calls sellers: three stolen goods from the night's tier at 60% (the fence) or 85% |`; remove "the black lamp" from "Not keys (yet)".
   - `docs/balance.md` § Trade nights: dealing: new table (rows 131–146: cleared/KO, Deals, units, credits, buy-outs, lamp calls), the ceiling paragraph with the new numbers, and that `round_sales` now counts camp sessions.
   - `docs/testing.md`: rows 131–143 description (Deal opens the counter; `value_stat`), rows 144–146 (lamp), tally names.
   - `docs/reputation.md` line "Sold below": "+0.25 each Deal or camp sale (a counter that sold, however many units)".
   - `docs/ledger.md` Dealt row: "a Deal in a standoff or a sale at the night round's camp (one per counter that sold)".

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

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 In game (user installs): a water merchant Deal — check passes, the counter opens titled "Buyers" with the purse as budget; bottles show +50%, other stock at value, a knife greyed out; sell two, close: standoff ends, "2 of your goods for N", credits up by N, an order placed or filled; again with nothing sold: standoff stays, Deal gone; a failed Deal loses one bottle and fights | C1 C2, B1 B2 B4 | the game's counter UI |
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

---

## Rollback Plan

Ephemeral branch; abandon with `projex-abandon --worktree`. After close: `git revert` the squash commit (Deal returns to the one-click sale; EF's `buys` stays harmless).

---

## Notes

### Risks

- **Credits per Deal rise** (every affordable unit instead of one): the purse (twice the drops' credits) still caps them; balance.md reports the new figure. If the ceiling holds, money is not a safety bound; if the user finds it too rich, halve the purse for the counter (one value).
- **Lamp farming:** once a night, three goods, at 60% of value with heat 40; resold at home through the fence's own shop this is a small margin. Q2 lets the user set price, count and heat.
- **Sim vs game value** (B4): the sim prices at `stock_price`; the game's counter at the item's negotiated value. J1 notes the gap.
- **`round_sales` meaning changes** (sessions, not units): balance.md says so; `deal_units` carries units.

### Split decision

`No split — heuristic tripped (~8 steps; > 400 lines) but one scene family on one cart: Deal, the camp and the lamp share the carts, text and one sim re-measure; splitting the lamp out would cost a second baseline and safety run for three rows.` The lamp (Step 4 and its rows) can be dropped without touching the rest if Q2 is undecided at execution.

### Open Questions (for the user)

- [ ] **Q1 Deal's flow (N1):** check first, then the counter; a failure loses the dearest unit and fights. Alternative: counter first, check after (a failure keeps what was sold? or takes it back?). Default: check first.
- [ ] **Q2 What the black lamp does at night (N7):** default — any carrier, once a night, alarm +1, 40% + black market / 2 (5–95) calls sellers with three stolen goods of the night's tier at 60% for the fence (85% for others), heat 40, buying nothing. Alternatives: fence only; the lamp count raises the chance (as the shop's lamp); sellers who also buy; the imagine's owner-mark reading instead.
- [ ] **Q3 The camp (N6):** the counter too (default), or keep the one-click sale.
- [ ] **Q4 Standing per Deal (N5):** +0.25 lower-level per counter that sold (default), or per unit.
