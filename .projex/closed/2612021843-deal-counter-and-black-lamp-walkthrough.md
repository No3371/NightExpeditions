# Walkthrough: Deal opens a counter, the camp sells at one, and the black lamp calls sellers

> **Execution Date:** 2026-12-02
> **Completed By:** Claude Opus 5.5 (execute/close subagent, trade-window orchestration)
> **Source Plan:** 2612021843-deal-counter-and-black-lamp-plan.md
> **Parent:** 2612021843-deal-counter-and-black-lamp-plan.md
> **Log:** 2612021843-deal-counter-and-black-lamp-log.md
> **Duration:** ~50 min (19:42–20:33 +0800), sim runs most of it
> **Result:** Success (J1–J4 in-game checks open for the user)

---

## Summary

Deal now opens the buyers' counter (`deal_cart`: a trade's own goods at 150%, other stock at 100%, the purse as budget) and rolls bribe's DC when a sale closes: a pass books one Deal, a failure leaves the goods with them, takes back what they paid and fights, an empty close rolls nothing and removes Deal for the standoff. The night round's camp sells through the same counter with no roll; lower-level standing from dealing is now 25 hundredths per 100 credits the counter paid. The fence's black lamp is a once-a-night room action (alarm +1, 40% + black market / 2 to call sellers with three stolen goods at 60%/85%). Rows 0–130 and 143 stay byte-identical, the matched gate is unchanged (+3.18 at 4000 runs), the ceiling holds without tuning, ButcherHunt digests are identical. One plan bug fixed in scope: the sale price had to be passed into the shared effect as a parameter.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| C1 Deal = counter, then check | Complete | V1, V9, V12; J1 open |
| C2 `arg.price` and order code per item; `deal_order` once on a pass | Complete | via `deal_sold_item` param `price` (deviation 1); row 142 `orders_filled` 0.21 |
| C3 Camp at the counter | Complete | row 142 `round_sales` 0.04 sessions; J2 open |
| C4 Black lamp; rules.md table | Complete | `lamp_calls` 0.39–0.41; J3 open |
| C5 Text en/ja/zh, CRLF | Complete | V2; J4 open |
| C6 Sim: value_stat, identical rows, 3 lamp rows, gate, BH | Complete | V3–V6 |
| C7 Safety ceiling | Complete | V10 `CEILING PASS`, no ladder step |
| C8 Builds, ScanCheck, lint | Complete | V1, V7, V8 |
| C9 Docs | Complete | V11 |
| C10 Standing by value | Complete | V6, V13 |

---

## Execution Detail

Worktree mode: `NightExpeditions/.projexwt/2612021843-deal-counter-and-black-lamp`, branch `projex/2612021843-deal-counter-and-black-lamp` from `master` `cf2f4bb`. Before execution: revise Blocked → Ready (`b4c4ffe`), In Progress (`cf2f4bb`). `ef-sim` built from `git archive` of EF `main` `ab43f49` in scratch (no EF checkout touched).

### Step 0: Baselines
**Planned:** base sim, lint, BH, matched outputs. **Actual:** as planned (`322557d`, log only). Gate at sim.json's 2000 runs read `+2.94 pp, bar +3.0: FAIL`; the +3.18 quoted for master is a 4000-run figure. Checked with ef-sim from EF `ab43f49^` and `8925f11`: identical output, so no EF change moved NE. **Deviation:** gate compared at both run counts (2000 per V4, 4000 in Step 7).

### Step 1: Carts and the lamp's goods (`659d86b`)
**Actual:** `deal_cart`, `lamp_cart` after `peddler_cart` as the plan; `ne_lamp_goods0..2` = `{ "loot": "ne_tierN", "with": { "stolen": 40 } }` after `ne_tier2`. **Deviation:** none. **Verification:** lint: only missing-text errors.

| File | Change | Planned? | Details |
|---|---|---|---|
| `ExpeditionFramework/events.json` | Modified | Yes | +34–54: two carts |
| `ExpeditionFramework/loot.json` | Modified | Yes | +801–804: three tables + comment |

### Step 2: Deal opens the counter (`a883152`)
**Actual:** `standoff.enter` resets `run.deal_passed`; Deal choice → info purse/DC, `!run.deal_passed`, select by `val.deal_unit <= val.deal_purse`, `do: deal_open`; `rules.json` `deal_pay` and `deal_sold` removed, `deal_open`, `deal_sold_item`, `deal_closed` added; `kit.json` `rep_book` `run.rep_dealt / 4` with rationale. **Deviation:** `deal_sold_item` shape changed in Step 6 (deviation 1).

| File | Change | Planned? | Details |
|---|---|---|---|
| `ExpeditionFramework/events.json` | Modified | Yes | standoff `enter` (~281); Deal choice (~287–298) |
| `ExpeditionFramework/rules.json` | Modified | Yes | −value `deal_pay` (158); effects block (~631–703) |
| `ExpeditionFramework/kit.json` | Modified | Yes | `run_end` `rep_book` + comment (385–389) |

### Step 3: The camp sells at the counter (`b713f2c`)
**Actual:** `round_sell` → counter (`run.deal_budget = run.round_purse`, inline `arg.price`, `round_closed`, `turn: false`); `round_stop` resets `run.round_idle`; `round_closed` effect. **Deviation:** none.

| File | Change | Planned? | Details |
|---|---|---|---|
| `ExpeditionFramework/events.json` | Modified | Yes | `round_sell` (167–179); `round_stop` (+1497) |
| `ExpeditionFramework/rules.json` | Modified | Yes | `round_closed` |

### Step 4: The black lamp (`302760c`)
**Actual:** value `lamp_chance`; effect `lamp_closed` (cash-paid line, `ne_lamp_gone`); `kit.json` interaction `lamp` after `search`; event `lamp_sellers` after `round_stop`, declared without an area list entry like `straggler`/`cooler2` (the plan's weight-0 fallback not needed). **Deviation:** none.

| File | Change | Planned? | Details |
|---|---|---|---|
| `ExpeditionFramework/rules.json` | Modified | Yes | +169–171 `lamp_chance`; `lamp_closed` |
| `ExpeditionFramework/kit.json` | Modified | Yes | +216–231 `lamp` |
| `ExpeditionFramework/events.json` | Modified | Yes | +1515–1529 `lamp_sellers` |

### Step 5: Text (`4fe0de2`)
**Actual:** 5 changed keys in place, 11 new after `ne_round_closed`, en/ja/zh, by a byte-level CRLF script. **Deviation:** values bare even with commas (deviation 2). **Verification:** V2 ✓; lint byte-identical to base.

| File | Change | Planned? | Details |
|---|---|---|---|
| `Localization/en.csv`, `ja.csv`, `zh.csv` | Modified | Yes | 1316–1318, 1331–1332 changed; +1336–1346 new (16 / 5 each) |

### Step 6: Sim (`5fed414`)
**Actual:** `value_stat`, kit `fence-lamp`, trader `lamp` rule (before its `search`) and `sell`/`lamp_browse`, rows 144–146, tallies `deal_units`, `lamp_calls`, offered `lamp`, `lamp_browse`; `matched.py` `EXCLUDED` 145. First run: `deal_credits` 0.00 on every Deal row → fixed `deal_sold_item` (deviation 1). **Verification:** V3 ✓, V4 gate unchanged, V5 identical, V6 identical, `all checks passed`.

| File | Change | Planned? | Details |
|---|---|---|---|
| `sim.json` | Modified | Yes | kit (+235–247), trader rules (565, 575), bridge (583), rows (797–800), tally (802), offered (814) |
| `tools/matched.py` | Modified | Yes | +26 |
| `ExpeditionFramework/rules.json` | Modified | No (fix) | `deal_sold_item` params; `on_sold` passes `arg.price` |

### Step 7: Measure, tune, document (`5f5ef0a`)
**Actual:** 4000-run runs of branch and master; V10 `CEILING PASS` (no ladder step); docs per C9 (rules.md § Dealing/§ Trade tools, balance.md § Trade nights: dealing rewritten with rows 131–146, testing.md rows/bot/tallies/EXCLUDED count, reputation.md, ledger.md); Release and SelfTests builds 0/0, ScanCheck clean; `bin/`, `obj/` removed. **Deviation:** none.

| File | Change | Planned? | Details |
|---|---|---|---|
| `docs/rules.md` | Modified | Yes | § Dealing 163–218; lamp row 265; Not keys 267 |
| `docs/balance.md` | Modified | Yes | § Trade nights: dealing 500–end |
| `docs/testing.md` | Modified | Yes | 51, +53, 110–113, 144–148, 157, 160–161 |
| `docs/reputation.md`, `docs/ledger.md` | Modified | Yes | Sold below row 15; Dealt row 18 |

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2612021843-deal-counter-and-black-lamp` — 16 files, +418 / −141.

### Files Created
| File | Purpose | Lines | In Plan? |
|---|---|---|---|
| `.projex/2612021843-deal-counter-and-black-lamp-log.md` | execution log | 91 | Yes (workflow) |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|---|---|---|---|
| `ExpeditionFramework/events.json` | carts, Deal choice, standoff enter, `round_sell`, `round_stop`, `lamp_sellers` | +62 / −39 | Yes |
| `ExpeditionFramework/rules.json` | −`deal_pay`, −`deal_sold`; +`lamp_chance`, `deal_open`, `deal_sold_item`, `deal_closed`, `round_closed`, `lamp_closed` | +77 / −10 | Yes |
| `ExpeditionFramework/kit.json` | `lamp` interaction; `rep_book` term | +21 / −2 | Yes |
| `ExpeditionFramework/loot.json` | `ne_lamp_goods0..2` | +4 | Yes |
| `Localization/{en,ja,zh}.csv` | 5 changed, 11 new keys each | +16 / −5 each | Yes |
| `sim.json` | value_stat, kit, bot, rows, tally, offered | +22 / −5 | Yes |
| `tools/matched.py` | `EXCLUDED` 145 | +1 | Yes |
| `docs/rules.md`, `balance.md`, `testing.md`, `reputation.md`, `ledger.md` | as C9 | see Step 7 | Yes |
| `.projex/2612021843-deal-counter-and-black-lamp-plan.md` | status, Log, Auto-Close | +3 / −1 | Yes (workflow) |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 | V1 lint, V9 tallies, V12 grep | Pass (J1 open) | lint = base; Deals 0.16–0.46 a night on every stock trader row; V12 no output |
| C2 | V9 row 142, sim credits | Pass (J1 open) | `orders_filled` 0.21; `deal_credits` > 0 after the param fix (e.g. 136: 20.34) |
| C3 | V9 row 142 | Pass (J2 open) | `round_sales` 0.04 (counters that sold) |
| C4 | V1, V9, V11 | Pass (J3 open) | `lamp_calls` 0.39/0.41/0.41; offered `lamp`, `lamp_browse`; rules.md row, Not keys line clean |
| C5 | V2 | Pass (J4 open) | 16 keys × 3 once each, `{n}` equal, CRLF kept, 16/5 per file |
| C6 | V3–V6 | Pass | rows 0–130, 143 identical (2000 and 4000 runs); 144–146 present; gate `+2.94` (2000) and `+3.18 PASS` (4000) both = base; rumour keys identical; ButcherHunt `cmp` identical |
| C7 | V10 | Pass | `CEILING PASS`: Deal KO ≥ SMG (Annex 16.5/17.2 vs 15.5, Foundry 23.0/22.4 vs 21.1); fence rows ≥ no-dealing; lamp rows −0.3/+0.2/+1.6 vs bar −1.0 |
| C8 | V1, V7, V8 | Pass | lint 0 errors, same 4 warnings; builds 0 warnings / 0 errors; ScanCheck `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none` ×2 |
| C9 | V11 | Pass | counter/black_lamp hits rules 11, balance 5, testing 9 |
| C10 | V13, V6 | Pass | `run.rep_dealt / 4`; both `rep_dealt` adds read `run.deal_paid`; BH identical |

**Overall:** 10/10 deterministic criteria pass; J1–J4 (in game) left to the user.

---

## Deviations from Plan

### Deviation 1: sale price passed into `deal_sold_item`
- **Planned:** `deal_sold_item` as a param-less shared effect reading `arg.price`.
- **Actual:** `"deal_sold_item": { "params": { "price": 0 }, "do": [...] }`, called `{ "deal_sold_item": { "price": "arg.price" } }` from `on_sold`.
- **Reason:** inside a shared effect `arg.` names only its own params (EF `docs/packs.md` § effects): the plan's form read 0, so every Deal booked 0 credits, took back 0 and booked no standing.
- **Impact:** none on design; numbers now as planned. **Recommendation:** none (fixed).

### Deviation 2: CSV values bare
- **Planned:** quote values containing commas "as the file does".
- **Actual:** bare: the file doesn't quote commas and EF `docs/text.md` splits on the first comma only (lint warns on quotes that just vanish). **Impact:** none.

### Deviation 3: gate read at two run counts
- **Planned:** V4 "exit 0; gate line equals base".
- **Actual:** at 2000 runs the base gate is +2.94 (FAIL, exit 1) and unchanged; at 4000 runs +3.18 PASS on both. **Impact:** none: this plan moves no gate row.

---

## Issues Encountered

### Issue 1: zero credits on every Deal
- **Description:** first sim run: `deal_units` counted sales, `deal_credits` 0.00. **Severity:** High (would have shipped Deals paying nothing back on failure and no standing). **Resolution:** deviation 1. **Time Impact:** one extra 4-minute run. **Prevention:** when a trade hook calls a shared effect, pass `arg.price` explicitly.

### Issue 2: "+3.18" vs "+2.94"
- **Description:** the gate quoted for master is the 4000-run figure; sim.json rows run 2000. **Severity:** Low. **Resolution:** checked against two older EF builds (identical output), measured both counts. **Prevention:** quote the run count with a gate figure.

---

## Key Insights

**Rationale promoted:** docs/rules.md § Dealing (counter-first stake, empty close, orders once per Deal), docs/balance.md § Trade nights: dealing (largest-stake measure, chemist's lower Deal rate, `round_sales` meaning), code comments on `deal_sold_item` (param rationale), `kit.json` `rep_book` (trade scale vs flat).

### Lessons Learned
1. **Framework args do not cross shared-effect calls.** Context: `on_sold` → `deal_sold_item`. Insight: `arg.` is per-effect scope. Application: inline the read or pass it as a param; lint does not catch it, the sim's tally does.
2. **Tally a sum, not just a count.** `deal_units` alone looked healthy; `deal_credits` exposed the bug.

### Gotchas / Pitfalls
1. **`sim.json` is CRLF though `file` reports "JSON text data"**: byte-level edits must match `\r\n`.
2. **Context-mode stubs** replace large shell output; read through scratch files in slices.

### Technical Insights
- Counter-first Deal shrinks Sump chemist Deals (0.41 → 0.16 a night): N2's rule (a unit must fit the purse at its 150% price) bars the dear dust from a scav's purse.
- Deeper purses now take 2–3 units a Deal: Annex ~20, Foundry ~15 credits a night (6–12 before).

---

## Recommendations

### Immediate Follow-ups
- [ ] J1–J4 in game (user installs): Deal pass/fail/empty paths incl. the take-back (B2, B5), camp purse, the lamp at 60%/85%, ja/zh read-through.
- [ ] Watch the risks the plan names: one cheap unit as a cheap escape stake (a floor is one `when` in `deal_closed`), lamp farming.

### Plan Improvements
- Plans that route a framework arg into a shared effect should show the param form.
- Quote gate figures with their run count.

---

## Related Projex Updates

| Document | Update Needed |
|---|---|
| 2612021843-deal-counter-and-black-lamp-plan.md | Complete; Walkthrough, Log linked; moved to closed/ |
| 2612021843-deal-counter-and-black-lamp-log.md | Complete; moved to closed/ |
| 2611291852-trades-after-dark-imagine.md | still Draft (other T items open): "Plans from this doc" gains this plan and walkthrough |
| 2612021922-night-desk-first-news-plan.md | dependent plan: Related link notes this one closed |
| 2612021843-cart-buys-and-sim-sale-plan.md (EF) | none (closed before this) |

---

## Appendix

### Commits on the branch
```
322557d projex: step 0 - baselines
659d86b projex: step 1 - deal and lamp carts, lamp goods tables
a883152 projex: step 2 - Deal opens the buyers' counter, rolls on closing a sale
b713f2c projex: step 3 - the night round's camp sells at the counter
302760c projex: step 4 - the black lamp calls sellers
4fe0de2 projex: step 5 - Deal, camp and lamp text in en, ja and zh
5fed414 projex: step 6 - sim rows for the counter and the lamp
5f5ef0a projex: step 7 - measure the counter and the lamp, update the docs
81585e3 projex: complete deal-counter-and-black-lamp
```

### References
- EF `ab43f49` (cart buys, `on_sold`, sim sale) — 2612021843-cart-buys-and-sim-sale-walkthrough.md
- 2611300304-trade-deal-walkthrough.md (Deal's ceiling and ladder)
