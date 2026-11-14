# Sprint: Night Set Pieces

> **Status:** Complete (Goal Reached)
> **Goal:** NER, with EF `main` @ `6f6b6b0`: (1) the Sump gets three set-piece floors (dry ledge, rising water, rat warren) on about one night in three, a surprise with no map hint, en + zh text, one pinned sim row per variant, Sump tally (fights, items, credits per night) within the proposal's bands and Sump cleared/knocked-out rows within ±3 pp (3–5 pp explained, >5 pp needs human sign-off); (2) Foundry knocked-out rate clearly above the Annex, measured like for like: over the row configs both areas share (same bot, kit and flags), the mean Foundry KO ≥ the mean Annex KO + 3 pp, with Foundry and Annex play unchanged (measurement fix, human decision 2026-11-15); (3) every area shows at most floor(rooms/2) map cards a day via `intel_max` (Sump 2, Annex 3, Foundry 3), reputation cards first, then the boss rumour, then room tips; `lint --strict` 0/0 and every sim row passing.
> **Base Branch:** master
> **Step:** standard
> **Strategy:** plan<opus>, patch<sonnet>!, audit<sonnet>, [patch<sonnet>]
> **Sprint Branch:** projex/sprint/2611142200-night-set-pieces
> **Worktree Path:** NightExpeditionsReborn/.projexwt/2611142200-night-set-pieces
> **Parent:** 2611142022-night-set-pieces-proposal.md
> **Started:** 2026-11-14 22:00

## Vision

Done when all three parts hold at the sprint branch tip, measured with EF `tools/EfSim` (`lint --strict`, `run --runs 4000`, `--digest`, `--tally`) against the pre-sprint baseline at NER `0aa7964`:

- **Sump set pieces** — per the accepted proposal `2611142022-night-set-pieces-proposal.md` (§ Sump variants, balance target, sign-off format), with the human's answers: ~1 in 3 nights, surprise, keep all three variants. Annex and Foundry digest lines identical in the iteration that lands this (proves isolation).
- **Foundry difficulty** — measured like for like (human, 2026-11-15: "Fix the measurement"): Foundry gets sim rows for every Annex config it lacks, so both areas cover the same bot/kit/flag set; matched-set mean Foundry KO ≥ matched-set mean Annex KO + 3 pp. No play change: every existing row and digest line byte-identical.
- **Intel cap** — `intel_max` 3 on the area template, 2 on `ne_sump` (rooms 5/6/6 → floor(rooms/2)), the formula noted beside `floors`; intel slot order: `word_*` cards, then `boss`, then `rooms`.
- A one-page sign-off sheet (proposal format) for every balance movement, for the human before close.

## Current Position

**As of 2026-11-15 (iteration 4):**

Parts 1 and 3 and the measurement foundation are built and audited at tip `6403ad7`: intel cap (iteration 1), `run.fights` + `tally` (2), Sump set pieces (3, audit Accept with fixes, every Sump band passes, `runs[13]` 3-5 pp row explained). Only part 2 (Foundry difficulty) and the sign-off sheet remain. Foundry is untouched so far: `ExpeditionFramework/areas.json` `ne_foundry` still has its original vars, pools and encounters; Foundry-only enemies are referenced only by Foundry encounters/bosses/drop tables.

Reverified from the iteration-3 gate run (`it3/fix` `NER-run.txt`, `NER-tally.txt`, `NER-run4000.txt`, recomputed, not copied): area means cleared / KO over committed rows, 2000 runs: Annex 23.59 / 39.02 (20 rows), Foundry 39.23 / 36.29 (7 rows), Sump 50.6 / 21.0 (15 rows incl. 3 pinned). At 4000 runs: Annex 23.42 / 39.07, Foundry 38.64 / 36.37. Gap -2.7 pp; the bar needs Foundry area-mean KO >= Annex + 3 = 42.0 (2000) / 42.1 (4000), about +5.8 pp. Foundry tally reference (7 rows, per night, from `2611142322-fights-tally-patch.md`): fights 2.959, kills 2.951, found_items 8.627, credits_found 453.8. Foundry rows: `runs[2, 8, 9, 18, 19, 26, 36]`; `runs[26]` and `runs[36]` carry memory/rep `expect` blocks that must keep passing.

**Metric caveat (decided 2026-11-15: fix the measurement).** The area means are over unequal row mixes. Annex has 20 rows incl. 5 random-bot rows (~76 KO) and 4 weak-kit greedy rows (handmade, knife, baton, finisher; 47-51 KO); Foundry has 7 rows, 1 random, no weak kits. On matched configs Foundry KO is already above Annex: random 78.6 vs 76.0 (+2.6), smg-5med careful 17.9 vs 15.0 (+2.9), smg-5med greedy 36.5 vs 30.9 (+5.6), shotgun careful 16.7 vs 13.8 (+2.9), shotgun greedy 31.2 vs 25.3 (+5.9). The README also records Foundry matching the original (19/37 smg, 17/31 shotgun). So the human's "Foundry is lower" reads the area means, not like-for-like play. The human chose the measurement fix over making the Foundry harder: no Foundry data change; the comparison moves to a matched row set.

### Iteration 4 objective

Measurement only, no play change. Add Foundry sim rows (appended, committed seeds like the existing rows) for every Annex row config the Foundry lacks — same bot, kit, flags (`intel`, `days`, pins, rep/memory set-ups only where they mean the same in the Foundry) — so the Foundry and Annex row sets match config for config. Then report the matched-set comparison: mean KO and cleared over the matched pairs at 2000 and 4000 runs, and the per-config gaps.

Bands / gates:

| Check | Bar |
|---|---|
| Existing rows | all 42 table rows and digest lines byte-identical to the iteration-3 fix run (`it3/fix`); appended rows only |
| Pack data | no edit outside `sim.json` and README (plus `.projex`) |
| Matched-set Foundry KO | ≥ matched-set Annex KO + 3.0 pp at 2000 and at 4000 runs; if not met, stop and report — the remedy is a human decision, not tuning |
| New rows | pass (any `expect` they carry holds); `lint --strict` 0/0; `all checks passed` |
| Annex configs with no Foundry meaning | listed with the reason, excluded from the pairing, not faked |
| README | testing section names the new rows; "Balance against the original" and the area comparison state the matched-set numbers and why area means over unequal mixes mislead |

How it's measured: a pairing table (Annex row ↔ Foundry row) in the plan and the patch doc, computed by a script from `run --digest --tally` output; tally (fights/items/credits per night) reported for the new rows as information.

### Closing assessment (2026-11-15)

Goal reached. (1) Sump set pieces built: about 0.32 of nights (0.22-0.25 with map cards), Sump area mean -0.38 cleared / +0.23 KO, tally within ±2%, loot down; one 3-5 pp row (`runs[13]`) explained. (2) Foundry: human chose to fix the measurement; matched Foundry KO is +3.98 / +3.88 over the Annex (bar +3.0), no play change. (3) Intel cap: Sump 2, Annex 3, Foundry 3, word cards first. lint --strict 0/0, every row passing. Human signed off every item. Not verified in game. Per-iteration audits covered each slice, so no sprint-scope audit was run.

## Iterations

| # | Objective | Result | Artifacts |
|---|-----------|--------|-----------|
| 1 | Intel cap: `intel_max` 3 (template) / 2 (Sump), slots reordered city cards → boss → rooms | Success (audit Accept; only the 4 `intel: true` rows moved, all <0.2 pp; new reference area means in the patch doc) | 2611142212-intel-cap-plan.md, 2611142229-intel-cap-areas-patch.md, 2611142250-intel-cap-areas-audit.md |
| 2 | `run.fights` counter (one site: `combat_start`) + sim.json `tally`; post-cap tally baseline | Success (audit Accept; table and digest byte-identical to iteration 1; baseline in the patch doc) | 2611142311-fights-tally-plan.md, 2611142322-fights-tally-patch.md, 2611142335-fights-tally-audit.md |
| 3 | Sump set pieces: `set_at` + `layout` + `set_pieces` pool (6:1:1:1), dry ledge / rising water / rat warren, shared `forecast_room`/`hot_room`/`floor_tail`, `next_mod`, en + zh, 3 pinned rows | Success (audit Accept with fixes; fixes applied. Annex/Foundry rows + digest identical; Sump area mean -0.38 cleared / +0.23 KO; tally fights -0.4%, items -0.7%, credits -1.7%; `runs[13]` cleared -3.8 at 2000 runs (-1.7 at 4000), KO +2.5/+2.7, explained; set piece ~0.32 of nights, ~0.22-0.25 with map tips) | 2611142358-sump-set-pieces-plan.md, 2611150016-sump-set-pieces-patch.md, 2611150028-sump-set-pieces-audit.md, 2611150039-sump-set-pieces-audit-fixes-patch.md |
| 4 | Foundry vs Annex like for like (human: "Fix the measurement"): 15 Foundry twin rows so all 20 Annex configs pair; `tools/matched.py`; README pairing + noise caveat; 6 Foundry twins carry their Annex expects | Success (audit Accept with fixes; fixes applied. No play change: 42 old rows + digests byte-identical. Matched Foundry KO − Annex KO +3.98 (2000) / +3.88 (4000), bar +3.0; reseeds +4.08 / +4.06; no pair favours the Annex; random-bot pairs alone ≈ +2.0) | 2611150100-foundry-matched-rows-plan.md, 2611150127-foundry-matched-rows-patch.md, 2611150141-foundry-matched-rows-patch-audit.md, 2611150153-foundry-matched-rows-fixes-patch.md |

## Open Questions

- [x] Balance sign-off: human signed off all items on 2611150158-night-set-pieces-signoff-eval.md (2026-11-15, "Sign off all").
- [x] Foundry KO metric: human chose the measurement fix (2026-11-15) — matched row set, no Foundry play change.

## Revision Log

| Date | Iter | Summary |
|------|------|---------|
| 2026-11-14 | — | Sprint started |
| 2026-11-14 | 1 | Derive: position rechecked against the pack (no cap, counter, tally or set pieces yet); objective = intel cap alone, ahead of Sump work so later bands use the post-cap reference |
| 2026-11-14 | 2 | Derive: iteration 1 landed (cap, audit Accept); position rewritten with post-cap means; objective = `run.fights` counter + `tally` key + post-cap tally baseline, table/digest unchanged, ahead of the Sump set pieces so their bands have a reference |
| 2026-11-14 | 3 | Derive: iterations 1-2 landed (cap, fights tally, both audit Accept); position refreshed with both reference docs; objective = Sump set pieces slice (layout, pool, 3 rooms, shared forecast/tail factor-out, `next_mod`, en + zh, 3 pinned rows, README), Annex/Foundry digest lines identical |
| 2026-11-15 | 3 | Absorb: Sump set pieces landed (plan, patch, audit Accept with fixes, fix patch); every band passes, `runs[13]` 3-5 pp row explained for the sign-off sheet; next = Foundry difficulty |
| 2026-11-15 | 4 | Derive: iteration 3 landed (Sump set pieces, audit Accept with fixes); position refreshed against the it3 gate run (Annex 39.02 / Foundry 36.29 KO recomputed, Foundry tally reference); objective = Foundry difficulty slice, Foundry-only data levers with the lever map, loot and isolation bands; row-mix caveat added to Current Position and Open Questions |
| 2026-11-15 | 4 | Revise: human chose "Fix the measurement"; goal part 2 now a matched-set comparison (Foundry KO ≥ Annex + 3 pp over shared configs); iteration 4 objective = append matched Foundry sim rows, no play change |
| 2026-11-15 | 4 | Absorb: matched comparison landed (plan, patch, audit Accept with fixes, fix patch); goal parts 1–3 met; next = sign-off sheet, then close |
| 2026-11-15 | — | Close: human signed off all items; Status Complete (Goal Reached); squash-merged to master |
