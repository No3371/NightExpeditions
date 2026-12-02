# Walkthrough: Trade deal: the counter comes with you (T3)

> **Execution Date:** 2026-11-30 (Steps 0–8, 9 partial, 10 ahead) and 2026-12-02 (Steps 8A, 8B, 9, 10, close)
> **Completed By:** Claude Opus 5.5 (execute-projex subagents, trades orchestration; resumed and closed by an orchestrator subagent)
> **Source Plan:** 2611300304-trade-deal-plan.md
> **Parent:** 2611300304-trade-deal-plan.md
> **Log:** 2611300304-trade-deal-log.md
> **Duration:** ~3 h on 2026-11-30 (Escalated at Step 8), ~35 min on 2026-12-02 after the user's rulings
> **Result:** Success

---

## Summary

A trader can now sell their way past people: **Deal** in a standoff (one stock unit at the game's value, 150% for a trade's own goods, d20 vs 6, 3 with regulars from an earlier night), **regulars** and **orders** remembered at night's end, the **night round** camp in the Sump, Annex and Foundry event pools (forecastable, closed to strangers), and the fence's **Buy them out**. 13 sim rows measure it; every ceiling holds under the user's revised target, the Sump floor miss is accepted by ruling, and only the `intel` rows moved (re-baselined by ruling; gate +3.27 → +3.20 pp, PASS). NE data, text, sim and docs only; no EF change.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| C1 Deal in human-only standoffs, one unit, d20 vs `val.deal_dc` | Complete | Steps 1–2; V8 deals 0.32–0.48/night |
| C2 own goods 150%, bag stock 100%, pocket goods only as own goods | Complete | Step 1 stats; J3 sale prices ≥ value |
| C3 regulars count nights (`run_end`), orders from a later night | Complete | Steps 1, 4; 131–141 `round_sales`/`orders_filled` 0.00 |
| C4 `round_stop` in 3 pools, forecastable, closed for strangers | Complete | Step 3, reworked 3c225ec, restored to pools in Step 8A (ruling 1c-1) |
| C5 Buy them out (fence) | Complete | Step 2; buyouts 0.30–0.50 |
| C6 ledger "dealt", lower-level +0.25/sale, buy-out black market +0.25 | Complete | Steps 1, 4, docs |
| C7 pre-existing rows unchanged except `intel` rows; gate PASS; lint identical | Complete | Steps 6–7 `131/131`; Step 8B moved rows ⊆ `intel` |
| C8 12 trader rows + Annex fence reference; offered; tallies; `EXCLUDED` | Complete | Steps 7, 8B; 9 `EXCLUDED` |
| C9 safety ceiling holds, floor reported | Complete | Step 8 Escalated → rulings 1a/1b → Step 8B `CEILING PASS` |
| C10 text en/ja/zh parity, bare values, rumour keys | Complete | Steps 5, 8A; 28 keys, delta 29 each |
| C11 docs | Complete | Step 9 (partial 2026-11-30, finished 2026-12-02) |
| C12 builds + ScanCheck | Complete | Step 10 |
| C13 ButcherHunt unchanged | Complete | V15 at Steps 6, 8B, 10 and on the trial merge |

---

## Execution Detail

> Derived from `git log master..projex/2611300304-trade-deal` and the execution log. Commits: 06dc762 (start), a07832d (0), 38f940a (1), 061dc5c (2), 362caf7 (3), 211242a (4), 3c225ec (3 rework), 3e44cfe (5), f9bd739 (6), 449658c (7), 8d0b95f (8, with Step 9's partial docs), b5ec213 + 87c9d06 (plan revised with the user's rulings), 507880d (8A), 12cb460 (8B), e1db050 (9), 9e90380 (complete).

### Init and Step 0: Preconditions and base capture
**Planned:** worktree from `master`, ef-sim from EF `main`, record A1–A3/A6, base run/lint/matched/ButcherHunt.
**Actual:** worktree from `master` 3337bc0; ef-sim built from an exported EF `main` 6c7fe76 (no EF checkout touched). V0 ✓ (T1, T2 ×2, patrol closes; also area-lockdown content, not in the plan's assumptions). A1–A3, A6 ✓. `N` re-anchored to 131 (plan written at 82 + T1/T2). Base: 131 rows, gate +3.27 PASS, lint `0 error(s), 30 warning(s)` (strict exits 1 on base), ButcherHunt 25 digests.
**Deviation:** plan status commit made on the branch, not `master` (orchestrator rule: no edits in the NE main checkout).
**Files:** none (log only).

### Step 1: Stock tags, prices, values, effects
**Planned / Actual:** as planned. `rules.json`: `item_tags` `trade_stock` (17 ids), `trade_meat`, `trade_drug` (lines ~32–44); 22 `item_stats` entries `stock_price`/`stock_code` (~77–88); 11 values after `bribe` (~138–161, `round_open` added later); `ledger_log` case `run.ledger_dealt` (~612); effects `deal_sold`, `deal_order`, `deal_clear_order`, `deal_remember` (~619–667).
**Verification:** V1 grep `5`, `stock_price` ×22; lint only the expected missing-text errors (filled by Step 5).

### Step 2: Deal and Buy them out in the standoff; regulars greeting
**Actual:** `events.json` standoff `enter` greeting, choices `deal` and `buy_out` after `bribe` (~146–175 interaction block, ~233–242, ~274–320). As planned. Neither kills, so neither feeds `run.kills_security` or the Annex inquiry.

### Step 3: The night round stop (and its rework)
**Planned:** `round_sell` interaction, `round_stop` event, appended to three `pools.events`.
**Actual:** written as planned (362caf7), then reworked (3c225ec): `rumour_keys.py` showed the told `rooms` intel slot picks from `pools.events` by position with no `when` (EF `IntelRoller.RollDay`), so a pool entry moves every `intel` row and needs forecast text. The camp moved to a 1-in-10 room-roll `cond` behind new value `round_open`. **Undone in Step 8A** by user ruling 1c-1.

### Step 4: Remember the night; lower-level standing
**Actual:** `kit.json` `run_end`: `{ "deal_remember": {} }`; lower-level `rep_book` `n` + `25 * run.rep_dealt`. Memory writes only in `deal_remember` and `deal_clear_order` (V1 review).

### Step 5: Text en / ja / zh
**Actual:** section line + 20 keys per CSV (lines 1314–1334). **Deviations:** values written bare (EF lint warns on wrapping quotes; later confirmed by ruling 1c-2); `ne_ledger_log_dealt` says "that night" like its siblings. V4/V5 ✓.

### Step 6: Gate proof on the unchanged rows
**Actual:** run output byte-identical to base (131/131 table and digest), gate +3.27 PASS, lint identical, ButcherHunt identical.

### Step 7: Sim — trader bot, kit, rows, tallies
**Actual:** `sim.json`: kit `ranch-meat`; bot `trader` (careful + `deal`/`buy_out` at `[10]`, `sell` at `[15]`); rows 131–142; 5 tallies; 3 `expect.offered` ids. `matched.py` `EXCLUDED` + 136–138. V6 131/131, V8–V10 ✓.

### Step 8: Safety evaluation — Escalated
**Actual:** all Deal rows passed the ceiling; fence rows 135 (Sump KO 3.0 < 6.1) and 138 (Annex KO 15.5 < SMG 16.4) failed. Attribution runs (4 seeds × 8000) showed the fence kit sits under both bounds without dealing and Buy them out raises its KO. The tuning ladder acts on Deal only (never offered to the fence kit), so it was not applied. Status Escalated; Sump floor miss reported.
**Resolution:** user rulings 2026-12-02 (plan Revision Log): fence rows judged on KO only against the fence kit's own no-dealing row; Sump floor miss accepted; camp into the pools, forecastable; trade window as the next plan.

### Step 8A: The camp joins the event pools, forecastable (added by revision)
**Planned:** undo 3c225ec's room-roll `cond`; `round_stop` into 3 pools and the rooms slot's `good`; closed branch in `enter`; 8 text keys.
**Actual:** as planned, plus one addition: the closed branch also sets `run.round_purse` to 0. A round left early by `move_on` keeps its unspent purse and `round_sell` is offered while it is above 0, so a forecast camp met afterwards would have bought. ja/zh written in the pack's established place names and help-line forms.
**Files:** `rules.json` `room_table` (back to base form), `events.json` `round_stop` (~1488–1514), `areas.json` lines 231, 408, 453, 476, `Localization/*.csv` +8 lines each.
**Verification:** lint 31/31 identical; V3 `5` / `4`; V4 PASS (29 lines, 28 keys); V5 49 cards, `missing: 0`.

### Step 8B: Re-baseline, Annex fence reference row, safety re-read (added by revision)
**Actual:** `sim.json` row 143 (Annex `fence` careful, `start.fence`, seed 1030); `matched.py` `EXCLUDED` + 143. Full run: moved rows vs base exactly `31–34, 52, 53, 57, 64, 117–120` (all `intel`; 115 unmoved), vs Step 7 the same plus carry row 142; 131–141 identical. Gate +3.20 PASS. `CEILING PASS` (fence rows vs 126 / 143 / 127). ButcherHunt identical.

### Step 9: Docs
**Actual:** 2026-11-30: `rules.md` § Dealing, `reputation.md`, `ledger.md`, `lockdowns.md`, `testing.md`. 2026-12-02: `balance.md` § Trade nights: dealing (new, at the end), § Foundry against the Annex (gate 3.20, table, note on the `intel` pairs), § Lockdowns (cordon rows' new numbers, gate note); `rules.md` night-round bullet (pools, forecast, closed camp); `testing.md` row 143, forecast-camp note, "Nine Annex rows". No Nerve line (ruling 1c-3).

### Step 10: Builds and full checks
**Actual:** Release plain and SelfTests 0 warnings / 0 errors (DLL 53248 / 55296) into scratch install folders; ScanCheck `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none` each. Extra: a trial merge with `master` (which gained 290c324, gunsmith 3.0 loot) ran byte-identical to the branch's run, lint and ButcherHunt identical.

---

## Complete Change Log

> **Derived from:** `git diff --stat master...projex/2611300304-trade-deal` (17 files, +1153 / −95 including projex docs).

### Files Created
None outside `.projex/` (the execution log 2611300304-trade-deal-log.md and this walkthrough).

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|---|---|---|---|
| `ExpeditionFramework/rules.json` | tags, 22 item stats, 12 values (`round_open` included), ledger case, 4 effects | +99 / −1 | Yes |
| `ExpeditionFramework/events.json` | `round_sell`, standoff greeting, `deal`, `buy_out`, `round_stop` with closed branch | +114 | Yes |
| `ExpeditionFramework/areas.json` | `round_stop` in 3 `pools.events` + rooms slot `good` | 4 lines | Yes |
| `ExpeditionFramework/kit.json` | `deal_remember` in `run_end`; `rep_dealt` in lower-level `rep_book` | +4 / −1 | Yes |
| `Localization/{en,ja,zh}.csv` | section line + 28 keys each | +29 each | Yes |
| `sim.json` | kit `ranch-meat`, bot `trader`, rows 131–143, 5 tallies, 3 offered ids | +61 / −3 | Yes |
| `tools/matched.py` | `EXCLUDED` 136, 137, 138, 143 | +4 | Yes |
| `docs/rules.md` | § Dealing | +51 | Yes |
| `docs/balance.md` | § Trade nights: dealing; gate value; cordon rows | +61 / −4 | Yes |
| `docs/testing.md` | rows 131–143, `trader` note, forecast-camp note, `EXCLUDED` | +23 / −5 | Yes |
| `docs/ledger.md`, `docs/reputation.md`, `docs/lockdowns.md` | dealt count, standing rows, no-kill sentence | small | Yes |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 | V1–V3, V8 | Pass | rules grep `5`; events `5`; deals 0.32–0.48/night |
| C2 | V1, V8, J3 | Pass | sale prices: water ~18 (12 × 150%), dust 18, chemist ~23, meat scraps 18 |
| C3 | V1, V8 | Pass | carry row `expect ne_regulars_sump ≥ 1` passed; 131–141 round/orders 0.00 |
| C4 | V3, V8, V16, J4 | Pass | areas.json `4`; carry row round_sales 0.13; 49 rumour cards |
| C5 | V3, V8 | Pass | buyouts 0.45 / 0.50 / 0.30 |
| C6 | V1, V12 | Pass | kit.json grep `2`; ledger/reputation docs |
| C7 | V6, V7, V16 | Pass | 131/131 through Step 7; Step 8B moved ⊆ `intel`; gate +3.20 PASS; lint 31/31 |
| C8 | V8–V10 | Pass | `trader[10]`, `[15]` fire; `excluded Annex rows: 9` |
| C9 | V11, J1 | Pass | `CEILING PASS`; Sump floor miss 17.6–27.0 / 15.3–16.9 vs 47.4 / 9.1, accepted (ruling 1b) |
| C10 | V4, V5, J2, J4 | Pass | V4 PASS; `missing: 0` |
| C11 | V12 | Pass | headings present; `ledger_dealt` 1; `trader` 5 |
| C12 | V13, V14 | Pass | 0/0 builds; ScanCheck 0 / 0 / none |
| C13 | V15 | Pass | BH lint identical, 25/25 digests |

Safety table (Step 8B, 4000 runs, cleared / KO): 131 18.0/16.2, 132 18.1/16.2, 133 18.4/16.9, 134 27.0/15.3, 135 25.4/3.0 (twin 126 13.1/2.2), 136 6.1/18.3, 137 6.0/17.9, 138 6.0/15.5 (twin 143 2.4/12.9), 139 5.7/23.6, 140 5.6/23.4, 141 5.8/21.5 (twin 127 3.2/20.4), 142 17.6/16.2.

**Overall:** 13/13 criteria passed.

---

## Deviations from Plan

1. **Status commit on the branch** — orchestrator forbade edits in the NE main checkout. No content impact.
2. **Room-roll camp (Step 3 rework), later undone** — forced by the intel slot reading the pool without `when`; escalated implicitly through Step 8; the user chose the pools + forecast (ruling 1c-1), done in Step 8A. Lesson below.
3. **Bare CSV values / "that night"** — EF lint and the pack's own siblings; confirmed by ruling 1c-2.
4. **Lint `--strict` exits 1 on base** — V2/V7 compare the 31-line set instead of the exit code.
5. **Tuning ladder not applied** — inert on the fence rows; superseded by ruling 1a.
6. **Closed camp empties the purse** (Step 8A) — closes a sale path the plan's text missed; changes play only when a closed camp follows an open one the same night.
7. **Trial-merge integration check** (Step 10) — not planned; `master` gained a source commit after the branch was cut. Identical output.

---

## Issues Encountered

- **Fence rows under the ceiling (Step 8)** — Severity High (blocked completion). The bound measured the fence kit, not Buy them out. Resolved by user ruling 1a (KO only, against the kit's own no-dealing row; Annex reference row 143 added). ~2 days of wall time waiting on the decisions interview.
- **Pool entry moves forecasts (Step 3)** — Severity Medium. Found by `rumour_keys.py`, not by the plan's gate facts. Resolved first by a workaround, then by ruling (re-baseline the `intel` rows).
- **Context-mode stubs** — large file reads and shell outputs were replaced by search stubs; all edits were made by exact-match scripted replacement with byte counts checked.

---

## Key Insights

**Rationale promoted:** `docs/balance.md` § Trade nights: dealing (why fence rows are judged against their own no-dealing row; why the Sump floor miss stands; why `intel` rows moved), `docs/rules.md` § Dealing (closed camp), `docs/testing.md` (forecast camp on `intel` rows). The purse-reset rationale is in the `round_stop` comment.

### Lessons Learned
1. **A pool is read by more than the room roll.** Context: Step 3. Insight: `DefPool.Pick` filters by `when`, but the forecast's `rooms` slot picks by position over the whole pool and a scheduled event starts without its `when`. Application: any new `pools.events` entry needs forecast text, moves every `intel` row, and needs a closed path for players its `when` excludes.
2. **A safety bound must measure the change, not the kit.** Context: Step 8. Insight: the fence kit sat under the SMG/handmade KO bounds with no dealing; a twin-row bound isolates what the feature adds. Application: plan ceilings per kit family with a no-feature twin on the same seed.
3. **"Stays 0" claims need the leftover-state case.** Context: Step 8A. Insight: per-night vars such as `run.round_purse` keep values from an earlier visit; a guard that assumes 0 needs an explicit reset.

### Gotchas / Pitfalls
- `ef-sim lint --strict` exits 1 on any warning; compare line sets.
- A trial `git merge-tree --write-tree` + `git archive` gives a read-only integration check without touching the base checkout.

---

## Recommendations

### Immediate Follow-ups
- [ ] The trade window ("Deal counter", user ruling 1d): EF `carts.X.buys` + an ef-sim sale, then NE deal carts and the black lamp (plan § EF dependency).
- [ ] Delete branch `projex/2611300304-trade-deal` by hand if the close script's `branch -D` was blocked by the local hook.

### Future Considerations
- Sump trader floor (accepted miss): the reward side of a trader's night (more to find and sell) rather than an easier Deal.
- Area demand per trade (D6) belongs to the Deal counter's per-cart `pays_percent`.

### Plan Improvements
- Gate facts should list every reader of a pool (room roll, forecast slot, scheduled events) before claiming a `when`-false entry is inert.
- Safety targets for kits that already sit outside a bound should name a twin reference from the start.

---

## Related Projex Updates

| Document | Update Needed |
|---|---|
| 2611300304-trade-deal-plan.md | Complete; Walkthrough + Log links; moved to `closed/` |
| 2611300304-trade-deal-log.md | Complete; moved to `closed/` |
| 2611300320-trade-deal-review.md | Resolved by this execution; moved to `closed/` |
| 2611291852-trades-after-dark-imagine.md | Still open (T4+); stays active. Its Related Projex line changed on `master` after the branch was cut, so the link to this walkthrough is added on `master` in a doc-only commit right after the squash (editing it on the branch conflicted in a trial merge) |
| 2611302101-decisions-to-review-memo.md | Not in this repo; other rulings still pending there; untouched |
