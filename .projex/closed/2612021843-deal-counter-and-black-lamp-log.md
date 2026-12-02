# Execution Log: Deal opens a counter, the camp sells at one, and the black lamp calls sellers

> **Status:** Complete
> **Started:** 20261202 19:42
> **Repo Root:** NightExpeditions (main checkout, `master`)
> **Plan File:** .projex/2612021843-deal-counter-and-black-lamp-plan.md
> **Parent:** 2612021843-deal-counter-and-black-lamp-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2612021843-deal-counter-and-black-lamp

## Pre-Check Results

```
PASS  Plan is committed (b4c4ffe projex(revise): deal-counter - EF dependency closed, Blocked to Ready)
WARN  Working tree has 4 uncommitted change(s)
PRE-CHECK PASSED
```

WARN: the 4 are untracked files of other work in the main checkout (two content-expansion imagine docs, the Substation imagine doc of a parallel orchestrator, a workshop description copy). Worktree mode leaves the main checkout untouched, so they stay as found.

Before execution: plan revised Blocked → Ready (b4c4ffe; EF parent plan closed as EF `main` `ab43f49`), then In Progress on `master` (cf2f4bb). No task tool in this environment; the plan's steps and gates are tracked in this log.

## Steps

### 20261202 19:47 - Step 0: Baselines
**Action:** `ef-sim` built from `git archive` of EF `main` `ab43f49` into the scratch folder (`dotnet build tools/EfSim -c Release`: 0 warnings, 0 errors), so no EF checkout is touched. At the untouched worktree: `run --digest --tally` → `base.txt`; `lint --strict` → `base-lint.txt`; ButcherHunt (`f9c8ae1`) `run --digest --with` the worktree → `base-bh.txt`; `tools/matched.py sim.json base.txt` → `base-matched.txt`.
**Result:**
- `base.txt` 499 lines (144 rows), exit 0. Lint: `lint night_expeditions: 0 error(s), 4 warning(s)` (the 4 known ja/zh placeholder warnings; `--strict` exits 1 on them, as before this plan). ButcherHunt: exit 0, 25 lines matching `digest`.
- Matched gate at the sim.json run count (2000): `gate: matched Foundry KO - Annex KO = +2.94 pp, bar +3.0: FAIL` (exit 1). Not a regression: the +3.18 of 2612021749-deeper-finds-squared-curve-patch.md (and the Deal walkthrough's +3.20) were measured at `--runs 4000`. Checked: the same tree under ef-sim built from EF `ab43f49^` and from EF `8925f11` (before EF's `lose_items` fix) gives a byte-identical `base.txt` and the same +2.94, so neither EF change moved NE. This plan's bar is the gate line unchanged at 2000 runs (V4) and at 4000 runs (measured in Step 7 beside the safety run).
**Status:** Success

### 20261202 19:59 - Step 1: Carts and the lamp's goods
**Action:** `events.json` `carts`: `deal_cart` (budget `run.deal_budget`, asks 150, pays 100, `buys` = `val.deal_own` at 150 then `#trade_stock`) and `lamp_cart` (asks `val.trade_fence ? 60 : 85`, `"buys": []`, 3 draws from `ne_lamp_goods0..2` by `run.loot_tier`) after `peddler_cart`, as the plan's block. `loot.json`: `ne_lamp_goods0..2` after `ne_tier2`, each `{ "loot": "ne_tierN", "with": { "stolen": 40 } }` (the nested-table-with-heat shape EF `docs/items.md` documents; one-line form as the file's other one-item tables), with a one-line comment.
**Result:** both files CRLF kept (85568 / 19105 bytes). `lint --strict`: the only new findings are `ERROR missing text night_expeditions:ne_deal_cart_name` and `…:ne_lamp_cart_name` (text comes in Step 5); no shape, filter or loot errors.
**Status:** Success

### 20261202 20:00 - Step 2: Deal opens the counter
**Action:** `events.json` `standoff`: `enter` starts with `set run.deal_passed 0`; Deal choice replaced by the plan's block (comment rewritten, `info` = purse and DC with no item icon, `when` adds `!run.deal_passed`, select's price clause `val.deal_unit <= val.deal_purse`, `do` = `deal_open`; no `check`, no `consume`). `rules.json`: value `deal_pay` and effect `deal_sold` (with its comment) removed, effects `deal_open`, `deal_sold_item`, `deal_closed` added before `deal_order` exactly as the plan's code. `kit.json` `run_end` lower-level `rep_book` `n`: `25 * run.rep_dealt` → `run.rep_dealt / 4`; comment extended with the trade-scale rationale and the rejected flat amount. Before removing, `git grep` for `deal_sold`/`deal_pay`/`rep_dealt` outside `.projex`: only the Deal choice, `rules.json` and the camp's `round_sell` (`rep_dealt` +1, rewritten in Step 3).
**Result:** CRLF kept (events 85267, rules 77187, kit 25220 bytes). `lint --strict`: new findings only `missing text` for `ne_deal_cart_name`, `ne_deal_open`, `ne_deal_passed`, `ne_lamp_cart_name` (Step 5): `check`, `credits`, `fight_now`, `end_event` inside `on_close` and `arg.price`/`item.stock_code` in `on_sold` load. Diff reviewed: only the intended lines. The sim's Deal sale needs `value_stat` (Step 6), so V9 waits for Step 7.
**Status:** Success

### 20261202 20:01 - Step 3: The camp sells at the counter
**Action:** `events.json`: `round_sell` replaced by the plan's block (`deal_cart` with `run.deal_budget = run.round_purse`, `on_sold` adds `arg.price` to `run.deal_paid`, `on_close` `round_closed`, `stay`, `turn: false`; `when` adds `val.deal_stock > 0 && !run.round_idle`; no `uses`). `round_stop.enter` open branch: `set run.round_idle 0` after `run.round_done`. `rules.json`: effect `round_closed` (the plan's code) after `deal_closed`.
**Result:** CRLF kept (events 84626, rules 78242 bytes). `lint --strict`: no new finding beyond Step 2's four `missing text` errors (Step 5). Diff reviewed: only `round_sell`, the one `round_stop` line and the new effect.
**Status:** Success

### 20261202 20:02 - Step 4: The black lamp
**Action:** `rules.json`: value `lamp_chance` = `clamp(40 + game.rep.black_market / 2, 5, 95)` after `round_open`, with the plan's comment; effect `lamp_closed` (cash paid line from `after_counter`'s shape when `run.trade_cash < 0`, then `say ne_lamp_gone`; no peddler flags) after `round_closed`. `kit.json` `kits.night.interactions`: `lamp` after `search` as the plan's block. `events.json`: event `lamp_sellers` after `round_stop` as the plan's block. Declared with no area list entry, like `straggler` and `cooler2` (started only by `event`; EF `rooms-events.md` § Starting an event picks a named event by its `when`, which `lamp_sellers` lacks), so the weight-0 fallback the plan allowed for was not needed.
**Result:** CRLF kept (rules 78831, kit 26107, events 85251 bytes). `lint --strict`: new findings only `missing text` for the seven lamp keys (Step 5); no unknown effect, value or event.
**Status:** Success

### 20261202 20:04 - Step 5: Text (en, ja, zh)
**Action:** scratch `text.py` (byte-level, CRLF split/join): the 5 changed keys (`ne_action_deal_info`, `ne_deal_ok`, `ne_deal_fail`, `ne_round_sell_info`, `ne_round_sold`) replaced in place, the 11 new keys appended after `ne_round_closed`, in en (the plan's table verbatim), ja (plain narrative, as the neighbouring `ne_deal_*` lines: e.g. `ne_deal_ok` 連中は品物を{0}個受け取り、{1}クレジットを払った。…, the lamp 黒いランプ) and zh (as `ne_deal_ok`: 他们收下你的 {0} 件货，付了 {1} 信用点。…, the lamp 黑灯).
**Result:** V2 ✓ (scratch `keys.py`: each of the 16 keys exactly once per file, `{n}` sets equal across en/ja/zh); `file`: all three still UTF-8 with CRLF; `git diff --numstat Localization`: 16 / 5 per file (≤ 25). V1 ✓: `lint --strict` output byte-identical to `base-lint.txt` (0 errors, the 4 known warnings).
**Status:** Success

### 20261202 20:16 - Step 6: Sim
**Action:** `sim.json` (CRLF kept): `bridge.trade.value_stat: "stock_price"`; kit `fence-lamp` (the `fence` kit + `{ "id": "black_lamp", "count": 2 }`) after `fence`; `bots.trader`: `{ "pick": ["lamp"] }` before its `{ "pick": ["search"] }` (inserted at that position only in the trader list, by scratch `trader.py`), event rule `"pick": ["sell", "lamp_browse"]`; rows 144–146 (Sump/Annex/Foundry `fence-lamp` `trader`, seeds 999/1030/1092, `start.fence`); tally + `deal_units`, `lamp_calls`; `expect.offered` + `lamp`, `lamp_browse`. `tools/matched.py` `EXCLUDED` + 145.
First full run: `deal_credits` read 0.00 on every Deal row while `deal_units` counted the sales. Cause: `deal_sold_item` is a shared effect, and inside one `arg.` names only its own params (EF `docs/packs.md` § effects), so the trade's `arg.price` read 0 there. Fix in `rules.json`: `deal_sold_item` takes `"params": { "price": 0 }` and `deal_open`'s `on_sold` calls it with `{ "price": "arg.price" }`; comment states why. (The camp's `on_sold` adds `arg.price` inline and was unaffected.) Lint after the fix: byte-identical to base.
**Result (second run, 2000 runs, `new.txt`):** exit 0, `ef-sim night_expeditions: all checks passed` (`expect.offered` incl. `lamp`, `lamp_browse`). V3 ✓ (scratch `byrow.py`): table and digest lines of rows 0–130 and 143 byte-identical to base; moved: 131–134, 136, 137, 139, 140, 142 (the stock-carrying traders); fence traders 135, 138, 141 unmoved (no stock, no Deal); rows 144–146 present (147 table rows, 147 digests). V4: gate line `+2.94 pp` identical to base's. V5: `rumour_keys.py` output identical to base. V6: ButcherHunt `--with` the worktree: `cmp` with `base-bh.txt` identical (run before the fix, which touches only NE's Deal sale; re-run in Step 7). Trader bot `never picked` warnings identical to base (indices 3, 4, 9, 19, 23; the new `lamp` rule is picked).
**Status:** Success

### 20261202 20:31 - Step 7: Measure, tune, document
**Action:** (1) `run --runs 4000 --digest --tally` on the worktree (`new4k.txt`) and on `master` (`base4k.txt`), ButcherHunt re-run `--with` the final tree. (2) V10 by scratch `ceiling.py` on `new4k.txt`. (3) Docs: `docs/rules.md` § Dealing (intro: the buyers' counter; Purse as the counter's budget and Deal offered only when a unit fits at its counter price; Deal: counter on the press, roll on closing a sale, failure keeps the goods and takes back the credits, empty close rolls nothing and Deal is gone for the standoff; Orders once per Deal that stands; the camp's counter, no roll, empty close shuts the camp; standing by the counter's credits, +0.25 per 100; No kill "a Deal that stands"), § Trade tools (`black_lamp` row; "the black lamp" out of "Not keys (yet)"); `docs/balance.md` § Trade nights: dealing rewritten (rows 131–146 table with units and lamp calls, what Deal is worth, the carried row and the new `round_sales` meaning, the lamp, ceiling with six fence rows, floor, rows that existed before and both gate readings); `docs/testing.md` (rows 131–142 counter/`value_stat` note and tallies, new row 144–146, `trader` bot's three added rules and five ids, seven dealing tallies, ten `EXCLUDED` Annex rows); `docs/reputation.md` Sold below row and `docs/ledger.md` Dealt row as the plan's text. (4) V7 builds and V8 ScanCheck, install folders in scratch; `bin/`/`obj/` removed from the worktree after.
**Result:**
- 4000 runs: V3 ✓ again (rows 0–130 and 143 table and digest lines identical to `base4k.txt`; moved only 131–134, 136, 137, 139, 140, 142). Gate: `+3.18 pp, bar +3.0: PASS` on both (unchanged). ButcherHunt `cmp` identical to `base-bh.txt` (V6 ✓ on the final rules).
- V10 `CEILING PASS`, no ladder step: Deal rows KO vs SMG careful — Sump 15.0–16.4 vs 1.8, Annex 16.5/17.2 vs 15.5, Foundry 23.0/22.4 vs 21.1, cleared all below; Sump Deal rows cleared 16.7–27.9 ≤ 58.3, KO ≥ 5.7; fence rows 135/138/141/144/145/146 KO 3.1/15.0/21.5/2.8/15.2/23.1 vs no-dealing 2.4/13.0/20.4; lamp rows vs fence trader rows KO −0.3/+0.2/+1.6 (bar −1.0).
- V9 ✓ (4000 runs): Deals 0.16–0.46 and `deal_units` ≥ `deals` on every stock trader row (Annex water 0.38 Deals, 1.13 units); row 142 `round_sales` 0.04, `orders_filled` 0.21; `lamp_calls` 0.39/0.41/0.41; `all checks passed`. Credits a night: Sump 4.2–7.6, Annex ~20, Foundry ~15 (6–12 before). Sump chemist Deals 0.41 → 0.16 (N2: her dust at 150% no longer fits a scav's purse).
- V11 ✓ (`counter`/`black_lamp` hits: balance 5, rules 11, testing 9; "Not keys (yet)" line has no black lamp). V12 ✓ (no output). V13 ✓ (`kit.json` reads `run.rep_dealt / 4`, no `25 * run.rep_dealt`; the two `rep_dealt` adds, `deal_closed` success and `round_closed`, read `run.deal_paid`).
- V7 ✓ Release plain and `-p:SelfTests=true`: 0 warnings, 0 errors; the install's `events.json` equals the worktree's. V8 ✓ ScanCheck each: `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`.
**Status:** Success

## Deviations

- Step 5: values written bare, including those with commas. The plan said to quote values with a comma "as the file does"; the file doesn't (e.g. `ne_action_deal_info,{0}, for {1} credits`), and EF `docs/text.md` § The CSV files: only the first comma splits, quotes only keep edge spaces, and lint warns on quotes that just vanish. No effect on outcome.

## Issues Encountered

- Step 6: the plan's `deal_sold_item` read the trade's `arg.price` inside a shared effect, where `arg.` is the effect's own params, so every Deal booked 0 credits (and would have taken back 0 and booked 0 standing). Found by the first sim run; fixed in scope by passing the price as a parameter (Step 6 entry). The plan's own code had the bug; nothing else in it depends on the shape.

## Data Gathered

4000 runs per row, cleared / KO %, then Deals, units, credits, buy-outs, lamp calls a night (the table in docs/balance.md § Trade nights: dealing): 131 17.6/15.9 0.42 0.42 7.60; 132 17.4/15.7 0.40 0.40 7.21; 133 17.2/16.2 0.16 0.16 4.23; 134 27.9/15.0 0.41 0.41 7.37; 135 25.4/3.1 buy-outs 0.44; 136 5.9/16.5 0.38 1.13 20.34; 137 6.5/17.2 0.37 0.74 20.05; 138 6.5/15.0 buy-outs 0.51; 139 5.4/23.0 0.28 0.83 14.91; 140 5.1/22.4 0.28 0.55 14.88; 141 5.8/21.5 buy-outs 0.30; 142 16.7/16.4 0.46 0.55 14.11 (camp 0.04, orders 0.21); 144 24.8/2.8 buy-outs 0.47 lamp 0.39; 145 5.9/15.2 0.51 lamp 0.41; 146 5.6/23.1 0.29 lamp 0.41. Before (base4k): 131–142 credits 7.63, 7.20, 9.30, 7.38, –, 8.64, 12.41, –, 5.75, 9.13, –, 15.08; row 142 camp 0.13 (units).

## User Interventions

None during execution. Close: the orchestrator, acting for the user's "orchestrate it" (approved backlog order, item 1 finished; this plan is the trade-window follow-up), asked for execution then close with squash; recorded as `Auto-Close: Yes` in the plan header.

## Open for the user (judgment checks)

J1–J4 of the plan need the game: J1 the Deal counter (purse, DC, "Buyers", +50% bottles, a knife greyed out, the roll on close, pass/fail/empty paths, B2 and B5 in game), J2 the camp's counter, J3 the fence's black lamp (60%, three goods, 85% for a non-fence), J4 the ja/zh read-through. Sim prices at `stock_price`; the game's counter value may differ for damaged or stolen stock (B4).
