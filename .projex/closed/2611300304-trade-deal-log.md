# Execution Log: Trade deal (T3)

> **Status:** Complete
> **Started:** 20261130 07:23
> **Repo Root:** NightExpeditions (main checkout, on `master`)
> **Plan File:** .projex/2611300304-trade-deal-plan.md
> **Parent:** 2611300304-trade-deal-plan.md
> **Base Branch:** master (3337bc0)
> **Worktree Path:** NightExpeditions/.projexwt/2611300304-trade-deal

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611300304-trade-deal-plan.md

PASS  Plan is committed (031266c projex(review): trade deal plan, with its revision)
WARN  Working tree has 3 uncommitted change(s)

PRE-CHECK PASSED
```

WARN: the 3 changes are untracked files in the main checkout (two imagine docs, one workshop bbcode), none of them this
plan's; left alone per the brief.

## Steps

### 20261130 07:23 - Init: status, worktree, ef-sim
**Action:** worktree `projex/2611300304-trade-deal` from `master` 3337bc0 (`projex-worktree`). Plan status set to
`In Progress` inside the worktree (first branch commit), not on `master`: the orchestrator forbids edits in the NE main
checkout. ef-sim built from EF `main` 6c7fe76 exported by `git archive` into this plan's scratch folder
(`<S>/ef-src`, `dotnet build tools/EfSim -c Release`: 0 warnings, 0 errors), so no EF checkout is touched.
**Result:** worktree clean on the branch; `$sim` = `<S>/ef-src/tools/EfSim/bin/Release/.../ef-sim.dll`.
**Status:** Success

### 20261130 07:45 - Step 0: Preconditions and base capture
**Action:** V0 dependency check; A1–A3, A6 read from the worktree; base `run --runs 4000 --digest --tally`, `lint
--strict`, `matched.py`, ButcherHunt lint/digest (`--with` the worktree) into `<S>`.
**Result:**
- V0: NE `master` carries `Projex: 2611300305-trade-tools-keys` (292e697), `2611300304-trade-eye-first-three`
  (97cf973), `2611300304-trade-eye-other-six` (3337bc0), patrol `2611300231-patrol-areas` (bf11eac); and, not in the
  plan's assumptions, `2611300344-area-lockdown-content` (bcc4b75). EF `main` 6c7fe76 carries
  `2611300256-game-start-reads` (f144b15) and `2611300313-area-lockdowns`. ✓
- A1 ✓ kits `water` (bottled_water ×3), `chem-dust` (`chem` + dream_dust ×2), `ranch` (no meat), `fence` (heavy
  handmade pistol, 60 credits) exist; T3 defines only `ranch-meat`. A2 ✓ `val.trade_water_merchant`, `trade_chemist`,
  `trade_rancher`, `trade_fence`, `trade_apprentice` at `rules.json:145-153` (note: `trade_water_merchant` and
  `trade_chemist` also read their guide book). A3 ✓ rows 99–130 pin `"game": { "start.X": 1 }`. A6 ✓ no T1/T2 row uses
  the `random` bot; the random kits (`random0..2`) carry no `trade_stock` id (random2: `bottled_water`, `cup_noodle`,
  smokes, `green_injector` only).
- Kits carrying `trade_stock` today: `farm` (water_ration_small), `chem-dust` / `chem-guide` (dream_dust), `hm-dose` /
  `smg-dose` (caffeine_pill, fanta_pill, dream_dust, nightmare_dust). All played by named bots with no `deal` rule
  (careful, greedy, doser, doser_p), so Deal can be offered there, never pressed.
- **Re-anchor (drift since the plan):** rows now `0–130` (`N` = 131, the plan was written at 82 + T1/T2). New rows land at
  `131–142`; the Annex trader rows at `136–138` (`N+5..N+7`). Lockdown content added rows `112–120`, `EXCLUDED`
  entries `112–115`, tally `inquiry`, `run.kills_security` (`combat.json` on a lethal death of a `#security #human`;
  `events.json` finish-off actions), and `run_end` lock blocks in `ne_annex` / `ne_commissary` (`areas.json`). CSVs end at
  line 1313 (CRLF), the trade eye's other-six block last. docs/balance.md now ends with `## Lockdowns` (after `## The
  trade eye` / `### The other six trades`); testing.md rows table ends at `121–130`.
- Base run: 131 table rows, 131 digest lines, `packing: 6 case(s), 0 failed`, `loot: 5 case(s), 0 failed`; 410 s.
- Base lint `--strict`: `lint night_expeditions: 0 error(s), 30 warning(s)`, **exit 1** (strict fails on warnings; the
  plan's V2 "exit 0" cannot hold on this base, so V2/V7 compare against these 30 lines).
- Base matched: `matched pairs: 20, excluded Annex rows: 5`; `gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS`; exit 0.
- ButcherHunt (10445fe) base: `lint butcher_hunt: 0 error(s), 0 warning(s)` exit 0; run exit 0, 25 digest lines.
**Status:** Success

### 20261130 07:52 - Step 1: Stock tags, prices, values, effects
**Action:** `ExpeditionFramework/rules.json`: `item_tags` `trade_stock` (17 ids), `trade_meat`, `trade_drug` after
`lottery`; 22 `item_stats` entries (`stock_price`, `stock_code`) appended after `gsx_compact_smg` (none of the 22 ids
had an entry, so no merge); 11 `values` after `bribe`; `ledger_log` case `run.ledger_dealt >= 1` after the mercy case;
effects `deal_sold`, `deal_order`, `deal_clear_order`, `deal_remember` after `ledger_log`. All verbatim from the plan.
**Result:** V1 (rules part): grep count `5` ✓; `"stock_price"` count `22` ✓. Lint `--strict` against base: the only
new lines are 4 `ERROR missing text` (`ne_deal_ok`, `ne_deal_order_asked`, `ne_deal_order_done`,
`ne_ledger_log_dealt`), the text Step 5 adds; no warning for the new tags, stats, memory names or `set_text` paths (A5
holds at lint level).
**Status:** Success

### 20261130 07:56 - Step 2: Deal and Buy them out; regulars greeting
**Action:** `ExpeditionFramework/events.json` `standoff`: `enter` greeting after `"scene"`; choices `deal` and
`buy_out` after `bribe`, verbatim from the plan.
**Result:** lint `--strict` vs base: new lines are only `ERROR missing text` for the 13 keys Steps 1–2 name (Step 5
adds them); no filter, `uses.order`, `for_each`/`give_loot` or `when` problem reported (A4 at lint level). Deal and
Buy them out end the standoff the way a bribe does (no `stay`, success leaves the scene): nobody dies, so neither
reaches `run.kills_security` (`combat.json` on a lethal death; `events.json` finish-off actions) nor `run.kills`: the
Annex inquiry and the kill tally count only fights. A failed Deal or Buy them out is a `fight_now`, whose kills count
as any fight's.
**Status:** Success

### 20261130 08:00 - Step 3: The night round stop
**Action:** `events.json`: interaction `round_sell` after `move_on`; event `round_stop` after `peddler` (the last
event). `areas.json`: `"round_stop"` appended to `pools.events` of `ne_sump`, `ne_annex`, `ne_foundry` (Commissary's
empty pool unchanged).
**Result:** V3: events.json `5` (≥ 4) ✓, areas.json `3` ✓. Lint vs base: 20 `ERROR missing text` (all 20 keys of
Step 5 now referenced), nothing else new.
**Status:** Success

### 20261130 08:03 - Step 4: Remember the night; lower-level standing from dealing
**Action:** `ExpeditionFramework/kit.json` `run_end`: `{ "deal_remember": {} }` after the `memory.ledger_debts` add
(before the week reset); lower-level `rep_book` `n` gains `+ 25 * run.rep_dealt`, with its comment.
**Result:** V1 (kit part) `2` ✓. V1 memory review (`git grep memory.ne_regulars_ / memory.ne_order_`): writes only in
`deal_clear_order` (`rules.json:646-648`, sets 0) and `deal_remember` (`:654-661`); reads in `regulars_here`,
`order_here` and the standoff greeting. No same-night regulars write ✓. Lint vs base: unchanged apart from the 20
missing-text errors. Order in `run_end`: the area's own `run_end` (the lockdown blocks in `ne_annex` /
`ne_commissary`) and this kit's are separate lists; `deal_remember` reads only `run.deals`, `run.round_sales`,
`run.order_new`, never `run.kills_security`, and the lockdown blocks read no deal variable, so the two never count
each other.
**Status:** Success

### 20261130 08:20 - Step 3 (rework): the round stop leaves pools.events
**Action:** `tools/rumour_keys.py` (run with Step 5's text) failed: `missing rumour_ne_{sump,annex,foundry}_rooms_round_stop`
in en/ja/zh. Cause: the areas' told intel slot `rooms` (`areas.json:227`) takes its pool from `pools.events`, so a new
entry there becomes a forecast card and a customer rumour (keys `ne_forecast_round_stop_*`, `rumour_<area>_rooms_round_stop`).
Read EF `IntelRoller.RollDay` (`src/Core/ExpeditionRun.cs:1636-1662`): the slot picks by position,
`open[roll(open.Count) - 1]` over the whole pool, with no event `when` filter, so one more entry would also move every
forecast roll and every `intel` row's digest (31–34, 52–53, 57, 64, 115, 117–120), breaking C7; the plan's gate fact
("a `when`-false pool event leaves draws identical") holds for `PackLoader.DefPool.Pick` only, not for intel. Fix:
`areas.json` restored to `master` (`git checkout master -- ExpeditionFramework/areas.json`); new value `round_open`
(= the old `round_stop` `when`), `round_stop.when` = `val.round_open`; the room roll (`room_table`, `rules.json`, the
`run.total <= 7` branch) becomes a `cond`: `val.round_open && dice(1, 10) == 1` → `{ "event": "round_stop" }`, else
the pool event as before. EF `&&` short-circuits (`src/Core/Expr.cs:352`, C# `&&`), so the die is drawn only while
regulars exist: every night without regulars draws what it drew before. 1 in 10 of room events stands in for the
pool's weight (default 10 against about nine others).
**Result:** `rumour_keys.py`: `missing: 0`, exit 0 (46 cards, as base). Lint identical to base (after Step 5). V3 now:
events.json `5` ✓; areas.json `0` (was planned `3`; see Deviations).
**Status:** Success

### 20261130 08:25 - Step 5: Text en / ja / zh
**Action:** one block appended to `Localization/{en,ja,zh}.csv` (CRLF, no BOM, as the files): a section line
`# Dealing: selling stock below, in a standoff and at the night round ({0} is the item, {1} credits)` and the 20 keys in
the plan's order, lines 1314–1334. en from the plan, written without wrapping quotes and with "that night" in the ledger
line (Deviations). ja / zh written natively against the pack's own words: ja `連中` / `こちら` (as the standoff lines),
`クレジット` with no space (`ne_bribe_ok`), `下層区画` (`ne_rep_up_lower`), `あの夜は…` (`ne_ledger_log_*`); zh
`信用点` with spaces round the number (`ne_bribe_ok`), `下层区` (`ne_rep_up_lower`), `那一夜…` (`ne_ledger_log_*`), `家伙`
for weapons (`ne_bribe_fail`). Labels: ja `商売を持ちかける` / `持ち物ごと買い取る` / `売る`; zh `做笔买卖` / `盘下他们的货` / `卖`.
**Result:** V4 PASS (delta 21 lines in each: 20 keys + the section line; the same 20 keys; `{n}` sets equal; no edge
spaces). V5 `rumour_keys.py` exit 0, `missing: 0`. Lint `--strict`: line set identical to base (0 errors, 30 warnings).
**Status:** Success

### 20261130 08:45 - Step 6: Gate proof on the unchanged rows
**Action:** V6 `run --runs 4000 --digest --tally` → `<S>/run-s6.txt`; `matched.py sim.json run-s6 base-run base-run`;
V7 lint; V15 ButcherHunt lint and digests `--with` the worktree.
**Result:**
- V6: `existing table rows identical: 131/131`, `existing digest lines identical: 131/131`, `gate: matched Foundry KO -
  Annex KO = +3.27 pp, bar +3.0: PASS` (base's value), exit 0. The whole output file (table, tallies, digests, packing,
  loot) is byte-identical to `base-run.txt` (`Compare-Object` count 0): the new `item_stats` on carried items
  (`bottled_water`, `nutrifruit`, the doser kits' drugs, `farm`'s rations), Deal offered to careful/doser rows that
  carry stock, and the room roll's `cond` change nothing played or digested.
- V7: lint line set identical to base (0 errors, 30 warnings).
- V15: ButcherHunt lint identical (`0 error(s), 0 warning(s)`, exit 0); 25/25 digest lines identical.
**Status:** Success

### 20261130 09:05 - Step 7: Sim — `trader` bot, kit, rows, tallies
**Action:** `sim.json`: kit `ranch-meat` (= `ranch` + `fat_meat` ×2, `meat_scrap` ×2) after `chem-guide`; bot `trader`
after `lifter` (careful's 26 rules + `deal`/`buy_out` at `[10]` + `sell` at `[15]`; checked by script: rules 0–9,
11–14, 16–27 equal careful's); the plan's 12 rows appended as `runs[131..142]`; tally + `deals`, `deal_credits`,
`buyouts`, `round_sales`, `orders_filled`; `expect.offered` + `deal`, `buy_out`, `sell`. `tools/matched.py`
`EXCLUDED` + `136`, `137`, `138` (the Annex trader rows, re-anchored from the plan's `N+5..N+7` with `N` = 131). No
trade-row information list exists in `matched.py` (T1 added none), so nothing else there.
**Result:** run exit 0 (every `expect` passed, `memory.expect ne_regulars_sump ≥ 1` included; `packing: 6 case(s), 0
failed`, `loot: 5 case(s), 0 failed`); lint identical to base.
- V6 re-run: `existing table rows identical: 131/131`, `existing digest lines identical: 131/131`, gate `+3.27 pp`
  PASS, exit 0.
- V8 ✓: `deals` 0.32–0.48 a night in the water / chem-dust / ranch-meat rows; `buyouts` 0.30–0.50 in the fence rows;
  carry row 142 `round_sales` 0.13, `orders_filled` 0.21; rows 131–141 `round_sales` 0.00 and `orders_filled` 0.00.
- V9 ✓: `never picked` for `bots.trader[3]`, `[4]`, `[9]`, `[19]`, `[23]` only (the same copied rules careful never
  fires); `[10]` and `[15]` fire.
- V10 ✓: `matched pairs: 20, excluded Annex rows: 8` (base 5 + 3).
**Status:** Success

### 20261130 09:40 - Step 8: Safety evaluation — ceiling fails on the fence rows; Escalated
**Action:** read `<S>/run-s7.txt` (4000 runs a row) with a script applying § Safety target (V11); then, for the
failing rows, a scratch copy of the pack (`<S>/reseed-pack`, sim.json rows replaced) on seeds 1030, 5101, 5102, 5103
at 8000 runs, to tell the fence kit's own numbers from Buy them out's.
**Result (cleared / KO %, 4000 runs; deals, buyouts, round sales and credits are per night):**

| Row | Cleared / KO | Deals | Credits from dealing | Buyouts | Ceiling | Floor |
|---|---:|---:|---:|---:|---|---|
| 131 Sump water merchant | 18.0 / 16.2 | 0.43 | 7.67 | — | ok | miss |
| 132 Sump chem-dust, no trade | 18.1 / 16.2 | 0.40 | 7.16 | — | ok | miss |
| 133 Sump chemist (chem-dust) | 18.4 / 16.9 | 0.41 | 9.26 | — | ok | miss |
| 134 Sump rancher (ranch-meat) | 27.0 / 15.3 | 0.41 | 7.38 | — | ok | miss |
| 135 Sump fence | 25.4 / 3.0 | — | — | 0.45 | **FAIL** (Sump KO lower bound: 3.0 < 9.1 − 3.0 = 6.1) | miss |
| 136 Annex water merchant | 6.1 / 18.3 | 0.48 | 8.69 | — | ok | met |
| 137 Annex chemist | 6.0 / 17.9 | 0.46 | 12.38 | — | ok | met |
| 138 Annex fence | 6.0 / 15.5 | — | — | 0.50 | **FAIL** (KO 15.5 < SMG 16.4) | met |
| 139 Foundry water merchant | 5.7 / 23.6 | 0.32 | 5.75 | — | ok | met |
| 140 Foundry chemist | 5.6 / 23.4 | 0.34 | 9.13 | — | ok | met |
| 141 Foundry fence | 5.8 / 21.5 | — | — | 0.30 | ok | met |
| 142 Sump water merchant, carried | 18.1 / 17.3 | 0.45 (+0.13 round sales, 0.21 orders filled) | 14.46 | — | ok | miss |

Beside them (same run): Sump knife `[10]` 17.6 / 15.5, handmade `[3]` 47.4 / 9.1, SMG `[4]` 89.7 / 2.1; Annex knife
`[11]` 5.2 / 17.3, handmade `[5]` 5.0 / 24.2, SMG `smg-5med` `[6]` 39.9 / 16.4; Foundry knife `[43]` 4.3 / 22.8,
handmade `[42]` 4.4 / 32.8, SMG `smg-5med` `[8]` 35.0 / 21.1. Same-kit careful twins (no Deal): Sump water `[99]` 16.1 /
16.0, chem-dust `[97]` 16.3 / 16.2 and chemist `[108]` 17.4 / 15.5, rancher `[100]` 26.9 / 15.1 (plain `ranch` kit),
fence `[126]` 13.1 / 2.2; Foundry water `[105]` 4.8 / 23.3, chemist `[109]` 5.4 / 23.7, fence `[127]` 3.2 / 20.4.
Inquiry (tally `inquiry`) in the Annex trader rows: water 0.00, chemist 0.00, fence 0.07.

Sale prices (deal_credits / deals): water merchant 17.8 (bottled water 12 × 150% = 18), chem-dust with no trade 17.9
(dream dust 18 at 100%), chemist 22.6 (27 capped by scav purses of 20, still ≥ the dust's 18), rancher 18.0 (meat
scraps 12 × 150%; fat meat at 60 rarely meets a purse), carry row (14.46 − 0.21 × 20) / 0.58 sales = 17.7: every sale
at or above the unit's value (J3, read from the tallies; ef-sim has no run log). No greeting, DC 3, order or round on
a single night: rows 131–141 `round_sales` and `orders_filled` 0.00.

Attribution (8000 runs, seeds 1030 / 5101 / 5102 / 5103, mean):

| Config | Cleared / KO |
|---|---:|
| Annex `fence` careful, no trade | 2.6 / 12.8 |
| Annex `fence` careful, fence start (T2 eye) | 2.6 / 12.8 |
| Annex `fence` trader, fence start (Buy them out) | 6.2 / 15.7 (buyouts 0.49–0.50) |
| Annex `smg-5med` careful | 40.8 / 16.1 |
| Sump `fence` careful, fence start | 13.0 / 2.2 |
| Sump `fence` trader, fence start | 24.5 / 2.9 (buyouts 0.44–0.45) |
| Sump `smg` careful | 90.9 / 1.9 |
| Sump `handmade` careful | 47.8 / 8.3 |

- The fence kit is below both bounds **without** dealing: Annex KO 12.8 against the SMG's 16.1, Sump KO 2.2 against
  the handmade lower bound (8.3 − 3.0 = 5.3). Buy them out moves it toward the target, not away: Annex KO +2.9 and
  clear +3.6, Sump KO +0.7 and clear +11.5 (the drop rolls bring rounds, so the two-round fence goes deeper). The
  low KO is the kit going home early on two rounds (balance.md § The other six trades says the same of row 127),
  not a fence safer than a gun: the Annex fence clears 6% against the SMG's 41%.
- **Tuning ladder:** not applied. All three knobs (`val.deal_dc` 6 → 7 → 8, regulars DC 3 → 5, two Deals a night)
  act on Deal only, and Deal is never offered in the fence rows: the `fence` kit carries no `#trade_stock`, `#water`
  or `#food` item and its start is neither water merchant nor apprentice (`deals` 0.00 in 135, 138, 141). Buy them
  out's DC 6 is outside the ladder. Every Deal row already passes the ceiling, so the knobs would only lower Deal
  rows further below the floor while leaving both failures exactly where they are.
- Per Step 8 ("after all three knobs and a ceiling still fails → status Escalated with the table") and the
  orchestrator's rule (stop and report, no new design): **Escalated**. Options for the orchestrator / user (not
  chosen here): accept the fence rows as T2 accepted row 127 (the kit's own low KO, which Buy them out raises); judge
  the fence rows against the fence's no-deal twin instead of the SMG / handmade bounds; or tune Buy them out
  (its DC or price), which the plan's ladder does not cover.
- **Floor (J1, open result for the user):** missed in the Sump by every Deal row: 18–27% cleared with 15–17% KO
  against the handmade pistol's 47.4 / 9.1 (cleared short by 20–29 pp, KO over by 6–8 pp; the floor allows 37.4 /
  12.1). Deal adds about +1 to +2 pp cleared and 0 to +1 pp KO over the same kit without it (e.g. water 16.1 / 16.0 →
  18.0 / 16.2) and pays 6–12 credits a night. Annex and Foundry meet the floor (KO within SMG + 10: ≤ 26.4 / ≤ 31.1)
  while clearing 6% or less. The trades (T1–T3 together) give a trader their rooms and a little money, not the
  handmade pistol's night; the remaining gap is a weapon gap (knife rows sit at the knife's 17.6 / 15.5).
**Status:** Partial (ceiling fails on rows 135 and 138; ladder inert on them; Escalated)

### 20261130 09:55 - Step 9 (partial): docs, except balance.md
**Action:** written while the gate ran, committed now so the worktree is clean: `docs/rules.md` `## Dealing` after
`## The peddler` (who buys, stock and the pocket-goods rule, price and own-goods premium, purse, Deal DC 6/3, regulars
from the next night, orders with their memory names, the night round started by the room roll and never forecast,
Buy them out and its black-market booking, standing and ledger, other odds unchanged, no kill / inquiry);
`docs/reputation.md` two table rows; `docs/ledger.md` the Dealt count and its night-log priority (4, debts and below
renumbered); `docs/lockdowns.md` one sentence (a Deal or buy-out kills nobody, so opens no inquiry); `docs/testing.md`
rows `131–142`, the `trader` note, the five tally counters (twenty-six), `EXCLUDED` now eight rows.
**Not done:** `docs/balance.md` `## Trade nights: dealing` (Step 8's table, which bounds hold): it waits on the
ruling. Plan text "Nerve never applies" is not in rules.md: no Nerve exists in the shipped pack (steady-nerve is an
unexecuted plan), so the doc says only that the other standoff odds are unchanged.
**Result:** V12 partial: `## Dealing` in rules.md ✓; `ledger_dealt` in ledger.md ✓; `trader` in testing.md ✓ (≥ 2);
balance.md heading pending.
**Status:** Partial

### 20261130 10:00 - Step 10 checks, run ahead for the review
**Action / Result:** (data-only change; these do not depend on the ruling)
- V13 NE Release plain → `<S>/ne-install` 0 warnings 0 errors, DLL 53248; `-p:SelfTests=true` → `<S>/ne-install-st` 0/0,
  DLL 55296 (clean `obj`/`bin` before it; worktree `bin`/`obj` removed after).
- V14 ZF ScanCheck, each install: `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`.
- EF (unchanged, `main` 6c7fe76, from the scratch export): `tests/Sim` `All checks passed`; Release plain / SelfTests
  / DevTools 0 errors, ScanCheck each `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`; `samples/SampleArea` lint
  `0 error(s), 0 warning(s)`, run exit 0, 4 digest lines.
- V5 `rumour_keys.py` exit 0; V7 lint identical to base; V15 ButcherHunt re-run on the final tree (after Step 7's
  `sim.json`): lint identical (`0 error(s), 0 warning(s)`), 25/25 digest lines identical to base.
**Status:** Success

### 20261202 16:47 - Resume: precheck, re-anchor (2026-12-02)
**Action:** resumed by an orchestrator subagent after the user's rulings (plan Revision Log, 2026-12-02 entries).
`execute-precheck.sh` on the worktree plan: `PASS Plan is committed (87c9d06 …)`, `PASS Working tree is clean`,
`PRE-CHECK PASSED`, `BRANCH=projex/2611300304-trade-deal`. Scratch `<S>` moved to a new session folder; Step 0's base
files (`base-run.txt`, `base-lint.txt`, `base-bh-*.txt`) and `run-s7.txt` copied there unchanged. `$sim` = the same
`ef-sim.dll` built from EF `main` 6c7fe76 (Init), so every comparison uses the tool the base was taken with.
**Result:** drift since Step 0: NE `master` 3337bc0 → 171092f, one source commit (290c324 gunsmith 3.0 loot and
revolvers: `loot.json`, `rules.json` `item_stats` two revolver tags, `sim.json` one loot-check `must_roll` line,
docs), every other commit `.projex/` only; its loot entries roll only with `mod(gunsmith_expansion)`, so no sim row
plays them. EF `main` 6c7fe76 → 8925f11 (gunsmith patch: `gunsmith.json`, `ItemReader.cs`). No step depends on
either; the close integrates 290c324 (checked there).
**Status:** Success

### 20261202 16:47 - Step 8A: The camp joins the event pools, forecastable
**Action:** `rules.json` `room_table`: the `run.total <= 7` branch back to its base form (3c225ec's `cond` and comment
removed; value `round_open` kept). `events.json`: the "Started by the room roll" comment line dropped; `round_stop`
`enter` wrapped in a `cond`: `val.round_open` → the round as before; else the closed branch, which says
`ne_round_closed` and also sets `run.round_purse` to 0 (not in the plan: see Deviations). `areas.json`: `"round_stop"`
appended to `pools.events` of `ne_sump`, `ne_annex`, `ne_foundry` and to the template's `rooms` slot `good`.
`Localization/{en,ja,zh}.csv`: the plan's 8 keys after `ne_ledger_log_dealt`, same order, values bare. ja / zh
written against the pack's own words: ja `集水層` / `第9別館` / `旧鋳造所`, `監房棟`, `スラグの山`, `スト中の連中の炊き出し場`
(as `ne_round_intro_*`), help line `有効な品：` (as `ne_forecast_peddler_help`); zh `集水坑` / `九号附楼` / `铸造厂`,
`牢房区`, `渣堆`, `罢工工人的伙房`, `卖货人` (as `ne_round_intro_sump`'s `卖货的`), help line `建议携带：`.
**Result:**
- V2 / V7: lint `--strict` `0 error(s), 30 warning(s)`, line set identical to `base-lint.txt` (31/31).
- V3: events.json `5` (≥ 4) ✓; areas.json `4` ✓ (3 pools + the rooms slot's `good`).
- V4 PASS: line delta 29 in en / ja / zh (Step 5's 21 + 8), the same 28 new keys, `{n}` sets equal, no edge spaces.
- V5 `rumour_keys.py`: `49 cards` (base 46 + the camp in three areas), `missing: 0`, `placeholder mismatches: 0`, exit 0.
- `git diff 3337bc0 -- ExpeditionFramework/rules.json` no longer touches `room_table`.
- J4: card and rumours stay true for a player the camp turns away (the help line names who it buys from); ja / zh
  read in the pack's voice.
**Status:** Success

### 20261202 16:58 - Step 8B: Re-baseline, Annex fence reference row, safety re-read
**Action:** `sim.json`: the Annex fence reference row appended as `runs[143]` (`N+12`; `ne_annex`, `fence`, `careful`,
2000, seed 1030, `start.fence`). `tools/matched.py` `EXCLUDED` + `143` ("trade row (dealing): fence reference, own
information block"). V6 → `<S>/run-8b.txt` (`run --runs 4000 --digest --tally`, 478 s, exit 0); V16 by script against
`base-run.txt` (Step 0) and `run-s7.txt` (Step 7); `matched.py sim.json run-8b.txt`; V11 under the revised
§ Safety target; V15 ButcherHunt (run beside it); 8B.4 docs grep.
**Result:**
- Run: exit 0, every `expect` passed (`memory.expect ne_regulars_sump ≥ 1` and `intel.rooms` included), `packing: 6
  case(s), 0 failed`, `loot: 5 case(s), 0 failed`; 144 table rows, 144 digest lines. WARN / check lines identical to
  Step 7 (63/63).
- V16 ✓: against base, rows that moved (table and digest) are `31–34, 52, 53, 57, 64, 117–120`, all `intel` rows
  (`115` is `intel` too and did not move); against Step 7 the same plus the carry row `142`; `131–141` identical to
  Step 7. No non-`intel` row moved. Moved rows (cleared / KO, Step 7 → 8B): 31 44.4/15.0 → 45.2/15.0, 32 45.7/16.5 →
  46.2/15.9, 33 21.7/64.2 → 22.5/63.8, 34 53.9/10.2 → 54.6/10.1, 52 37.7/21.1 → 38.9/18.7, 53 41.5/19.9 → 41.3/20.4, 57
  90.4/2.2 → 92.0/1.7, 64 39.6/20.7 → 41.3/19.8, 117 36.2/21.5 → 37.4/21.4, 118 40.5/20.7 → 42.0/21.0, 119 39.0/19.3 →
  38.0/20.4, 120 39.9/8.8 → 39.6/8.6, 142 18.1/17.3 → 17.6/16.2.
- matched: `matched pairs: 20, excluded Annex rows: 9` (base 5 + 4) (V10 ✓); `matched set (20 pairs): Annex cleared
  23.93 KO 42.76 | Foundry cleared 20.69 KO 45.96 | gap cleared -3.24 KO +3.20`; `gate: matched Foundry KO - Annex KO =
  +3.20 pp, bar +3.0: PASS` (was +3.27: pairs (31, 52) gap +3.7, (32, 53) +4.5); plain pairs unchanged (+4.67); exit 0.
  `run-8b.txt` is the base from here on.
- V8 ✓: `deals` 0.32–0.48 in the Deal rows, `buyouts` 0.30–0.50 in the fence rows; carry row 142 `round_sales` 0.13,
  `orders_filled` 0.20; 131–141 `round_sales` and `orders_filled` 0.00. V9 ✓ `bots.trader[10]`, `[15]` fire (never
  picked: `[3]`, `[4]`, `[9]`, `[19]`, `[23]`, as Step 7).
- V11 ✓ `CEILING PASS` (cleared / KO; Deal rows as Step 7 apart from 142):

| Row | Cleared / KO | Deals | Credits from dealing | Buyouts | Ceiling | Floor |
|---|---:|---:|---:|---:|---|---|
| 131 Sump water merchant | 18.0 / 16.2 | 0.43 | 7.67 | — | ok | miss (accepted) |
| 132 Sump chem-dust, no trade | 18.1 / 16.2 | 0.40 | 7.16 | — | ok | miss (accepted) |
| 133 Sump chemist | 18.4 / 16.9 | 0.41 | 9.26 | — | ok | miss (accepted) |
| 134 Sump rancher (ranch-meat) | 27.0 / 15.3 | 0.41 | 7.38 | — | ok | miss (accepted) |
| 135 Sump fence | 25.4 / 3.0 | — | — | 0.45 | ok (KO ≥ `[126]` 2.2) | — |
| 136 Annex water merchant | 6.1 / 18.3 | 0.48 | 8.69 | — | ok | met |
| 137 Annex chemist | 6.0 / 17.9 | 0.46 | 12.38 | — | ok | met |
| 138 Annex fence | 6.0 / 15.5 | — | — | 0.50 | ok (KO ≥ `[143]` 12.9) | — |
| 139 Foundry water merchant | 5.7 / 23.6 | 0.32 | 5.75 | — | ok | met |
| 140 Foundry chemist | 5.6 / 23.4 | 0.34 | 9.13 | — | ok | met |
| 141 Foundry fence | 5.8 / 21.5 | — | — | 0.30 | ok (KO ≥ `[127]` 20.4) | — |
| 142 Sump water merchant, carried | 17.6 / 16.2 | 0.44 (+0.13 round, 0.20 orders filled) | 14.25 | — | ok | miss (accepted) |

  Fence twins: Sump `[126]` 13.1 / 2.2, Annex `[143]` 2.4 / 12.9 (the 8000-run attribution's 2.6 / 12.8), Foundry
  `[127]` 3.2 / 20.4. Buy them out raises KO in every area (+0.8, +2.6, +1.1) and clear (+12.3, +3.6, +2.6). SMG
  references unchanged (Sump `[4]` 89.7 / 2.1, Annex `[6]` 39.9 / 16.4, Foundry `[8]` 35.0 / 21.1; handmade `[3]` 47.4
  / 9.1). Tuning ladder not needed. Floor (J1): Sump Deal rows 17.6–27.0 cleared / 15.3–16.9 KO against 47.4 / 9.1, a
  miss accepted by user ruling 1b (T4 carries the reward side); Annex and Foundry Deal rows meet it.
- V15 ✓: ButcherHunt lint `0 error(s), 0 warning(s)` identical; 25/25 digest lines identical to base.
- 8B.4: docs quoting a moved number: `docs/balance.md` (the matched gate +3.27 in § the matched table and its lead-in;
  the lockdown section's "+3.27 pp"); `docs/testing.md` rows table (rows 31–38, 57, 117–120 are named, no numbers).
**Status:** Success

### 20261202 17:01 - Step 9: Docs (rest)
**Action:** finished what the 2026-11-30 partial pass left. `docs/balance.md`: new `## Trade nights: dealing` at the
end (Step 8B's table with each row's no-dealing twin, what Deal is worth, the carried row, Buy them out and its
black-market booking, the ceiling and which bounds hold, fence rows on knocked out only against their own no-dealing
row with clear free, the floor with the Sump miss named and accepted, no tuning, the `intel` rows and the gate
+3.27 → +3.20); § Foundry against the Annex: `All 20 pairs` row (46.1 → 46.0 Foundry KO, 20.6 → 20.7 Foundry clear),
"3.27 percentage points" → "3.20" (+3.2 rounded) and a two-line note on the moved `intel` pairs; § Lockdowns: the
cordon card's rows 117 / 118 to the new numbers, and the neutrality line's "+3.27" marked as before the camp.
`docs/rules.md` § Dealing, the night-round bullet: one of the area's room events (not "one in ten"), in the forecast's
room cards and the rumours, the closed camp for a player it doesn't know, the card's help line. `docs/testing.md`: row
`143` in the rows table; `142`'s line now says "sales at the night round's camp"; a special-row note on the camp in the
forecast (`intel` rows can draw it, met closed; which rows moved, the gate); `EXCLUDED` "Nine Annex rows",
`136–138` and `143`. No Nerve line anywhere (ruling 1c-3). Prose written without projex labels (no T-numbers).
**Result:** V12 ✓: `## Dealing` rules.md:152; `## Trade nights: dealing` balance.md:503; `ledger_dealt` in ledger.md
1; `trader` in testing.md 5; no "nerve" in rules.md. Every `#trade-nights-dealing` link now resolves. Old numbers of
moved rows searched across `docs` / `README.md`: only the cordon line quoted one (fixed); balance.md's Patrols
"+3.65 to +3.27" and the shotgun line about row 52 are history of earlier changes, left as written.
**Status:** Success

### 20261202 17:11 - Step 10: Builds and full checks (re-run after 8A–9)
**Action:** V13 / V14 on the final tree (`InstallDir` in `<S>`, never the game's Mods folder; `bin` / `obj` removed
before each build and after); V5, V7 and V15 already run on this data (Steps 8A, 8B; Step 9 changed docs only). Then an
integration check the plan does not ask for: `git merge-tree --write-tree master projex/2611300304-trade-deal` (clean,
tree 7df63be) exported to `<S>/merged` with `git archive`, and V6 / V7 / V15 run on it, because `master` gained a
source commit (290c324) after the branch was cut.
**Result:**
- V13 ✓ NE Release plain → `<S>/ne-install` `0 個警告 0 個錯誤` (0 warnings, 0 errors), DLL 53248; `-p:SelfTests=true` →
  `<S>/ne-install-st` 0 / 0, DLL 55296 (both as 2026-11-30).
- V14 ✓ ZF ScanCheck, each install: `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none`, exit 0.
- V5 ✓ (Step 8A, `missing: 0`, exit 0), V7 ✓ (31/31 lint lines), V15 ✓ (Step 8B: BH lint identical, 25/25 digests).
- Merged tree: run output byte-identical to `run-8b.txt` (`cmp`: same; 144 rows and digests, `packing` / `loot` 0
  failed, gate +3.20 PASS); lint 31/31 lines identical to base; ButcherHunt lint identical, 25/25 digests identical.
  290c324's loot entries roll only with Gunsmith installed, so the close changes no number above.
- Worktree after: `git status --porcelain --ignored=matching` empty.
**Status:** Success

### 20261202 17:11 - Complete: criteria and review
**Action:** full verification read back against C1–C13; spec compliance against the plan (Revision Log rulings 1a,
1b, 1c-1..3, 1d, D2–D6) and the rulings memo; quality review of the whole branch diff (`3337bc0..` the branch);
source-hygiene grep of every added comment in `ExpeditionFramework`, `sim.json`, `tools`, `Localization` (no projex
ids, step numbers, plan labels or line numbers: none found).
**Result:** C1–C6 ✓ (V1–V3, V8, Step 1–4 entries); C7 ✓ (Step 6–7 `131/131` both; after 8A only `intel` rows moved,
re-baselined, gate +3.20 PASS, lint identical); C8 ✓ (V8–V10, 9 `EXCLUDED`); C9 ✓ (`CEILING PASS` under the revised
target; floor reported, Sump miss accepted); C10 ✓ (V4 28 keys, delta 29 each, V5); C11 ✓ (V12); C12 ✓ (V13, V14);
C13 ✓ (V15). Ruling 1d (trade window) is the next plan, out of this one's scope. Quality: one gap found and fixed in
Step 8A (closed camp empties the purse). Cleanup: worktree clean; scratch builds and the merged export live only in
`<S>`.
**Status:** Success

## Deviations

- **Plan status commit on the branch, not on `master`** (execute-projex Initialize step 1): orchestrator rule "do not
  edit files in the NE main checkout". Impact: none on content; the status change reaches `master` with the close.
- **`round_stop` is not in `pools.events`** (Step 3, C4, V3 areas.json count): the room roll starts it one time in ten
  while `val.round_open` holds. WHY: the told intel slot `rooms` picks from `pools.events` by position without `when`,
  so a pool entry would move every intel row and need forecast and rumour text the plan puts out of scope. Impact:
  same reach (Sump, Annex, Foundry room events, never the Commissary), no forecast card for the camp; areas.json
  unchanged.
- **en values not wrapped in quotes** (Step 5): EF lint (`--strict`) warns that the game removes wrapping quotes
  (`WARN en.csv: <key> is wrapped in quotes, which the game removes`), and the pack already writes commas unquoted
  (`ne_ledger_log_greed`); quotes are kept only for edge spaces. The 7 quoted plan values are written bare; same text in
  game, lint identical to base.
- **`ne_ledger_log_dealt` en: "that night"** instead of the plan's "tonight": every other `ne_ledger_log_*` line is
  read back later in the night log and says "that night" (`ne_ledger_log_debts`, `_greed`, `_mercy`).
- **Lint `--strict` exits 1 on base** (30 warnings): V2's "exit 0" cannot hold; V2/V7 compare the line set (identical).
- **Tuning ladder not applied** (Step 8): its three knobs act on Deal alone and Deal is never offered in the two
  failing fence rows (no stock in the `fence` kit), so they cannot move them; applying them would only lower the
  Deal rows. Attribution runs on a scratch copy of the pack (4 seeds × 8000) were added to show the failures are
  the fence kit's own (they exist without dealing; Buy them out narrows them).
- **Stopped at Step 8, Escalated** (plan Step 8 rule; orchestrator rule): balance.md's section and the Complete
  status wait on the ruling. Docs other than balance.md and the Step 10 checks were done so the review sees the whole
  change.
- **"Nerve never applies" left out of rules.md**: no Nerve in the shipped pack (later confirmed by user ruling 1c-3).
- **rules.md text for round stop**: says "one room event in ten" (the rework), not "joins the event pools".
- **Room-roll camp undone** (Step 8A, user ruling 1c-1): the Step 3 rework above is reverted; `round_stop` is in
  `pools.events` as Step 3 first wrote it, forecast by the rooms card.
- **Integration check on a trial merge** (Step 10): not in the plan; run because `master` gained 290c324 after
  the branch was cut. Byte-identical run output, so nothing changed.
- **Closed camp empties the purse** (Step 8A): the plan's closed branch only says `ne_round_closed` and relies on the
  purse being 0. A round left early (`move_on`) keeps its unspent `run.round_purse`, and `round_sell` is offered while
  it is above 0, so a forecast camp met after that would buy. The closed branch sets it to 0 first. Changes play only
  where a closed camp is met after an open one the same night.

## Issues Encountered

## Data Gathered

## User Interventions

### 20261202 - Between Steps 8 and 8A: user rulings on the escalation
**Context:** execution stopped Escalated at Step 8 (fence rows 135 and 138 under the ceiling); the orchestrator took
the open points to the user (decisions interview 2026-12-02, 2611302101-decisions-to-review-memo.md § Rulings).
**User Direction:** 1a fence rows judged on KO only against the fence kit's own no-dealing row, clear% free (with
the follow-up "fence checked on knockouts only"); 1b Sump floor miss accepted, T4 carries the reward side; 1c-1 the
camp goes into the event pools and is forecastable (card and rumours in en/ja/zh), `intel` rows re-baselined; 1c-2
comma values stay bare; 1c-3 no Nerve line in the docs; 1d the trade window is the next plan; D2–D6 confirmed;
forecast camp without regulars: "the camp is there, no sale".
**Action:** plan revised on the branch (b5ec213, 87c9d06): Steps 8A and 8B added, Step 9 split, Step 10 re-run.
**Result:** status back to In Progress; execution resumed at Step 8A.
**Impact on Plan:** new Steps 8A, 8B; Step 3's room-roll deviation undone; `intel` rows re-baselined by ruling.
