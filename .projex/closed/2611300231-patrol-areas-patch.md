# Patch: Sump and Foundry patrols not hostile by default

> **Status:** Complete
> **Author:** Claude Opus 5.5 (agent)
> **Parent:** User
> **Directive:** "For Sump and Foundry, regular patrols should not be hostile by default; the foundry one ask you to leave"
> **Source Plan:** Direct
> **Result:** Success
> **Related Projex:** 2611300216-deeper-finds-curve-patch.md (landed first; rebased onto it, sims re-run on its numbers)

---

## Summary

One `patrol` event sat in the Sump, Annex and Foundry pools. Hostile everywhere the same way: choices smoke (alarm -4),
hide (`wait`, DC `(sec<=-50 ? 12 : sec>=50 ? 5 : 8) + val.load`; pass alarm -4 + 20% straggler; fail → `muster pool
fights` + `fight_now`, i.e. a Sump patrol "found" you and rats/scavs fought you), keep moving (free). Rep: -50 hunting
line + DC 12, +50 lax line + DC 5.

Now (separate event ids, cleaner than area-keyed `when` because forecast/rumour keys are `{run.$pick}`-keyed):
- **Annex `patrol`:** unchanged behaviour; its smoke/hide moved into shared interactions `patrol_smoke`/`patrol_wait`
  (Annex digests identical prove it).
- **Sump `patrol_sump`:** night pump crew (city workers on the gates, lower-level turf). `let_pass` (3 grumble/warn
  lines, no cost) | `crew_smokes` (1 `#smokes` → next-room tip via `schedule`, boss name before the final room) |
  `shake_down` (DC 10; greed + `rep_robbed`; pass: alarm +2, 2d(tip) credits; fail: alarm +2, area fight). Security
  <= -50: hired hunting patrol instead (Annex scene: smoke, DC 12 hide, keep moving) with a Sump hunting line.
- **Foundry `patrol_foundry`:** works' night watch asks you out. `comply` → `{ "leave": "extracted" }` (no home check;
  gated like `head_home`: `!run.branched || run.cleared || run.branch_paid`) | `watch_talk` (DC 10/7 at sec>=50, +load;
  fail: alarm +1, once per patrol, `stay`) | `watch_pay` (`run.tip` = 80 cr, no roll; debts + `rep_paid`) | `refuse`
  (alarm +2, one `ne_enemy_welder`, `fight_now`) | shared smoke. Security <= -50: hunting patrol, no asking.

**Leave rule:** walking out ends the run now with outcome `extracted`, keeping everything carried — the same outcome as
EF's/NE's heading home, minus its `home_dc` check (escorted to the gate). Counts as a clear only if `run.cleared` (boss
already dealt with), as heading home. Not offered past a side passage until heading home would be.

---

## Changes

### Events
**File:** `ExpeditionFramework/events.json` — Modified
- `interactions`: + `patrol_smoke`, `patrol_wait` (moved verbatim from `patrol`).
- `patrol`: choices → `use` the two interactions + `move_on`.
- + `patrol_sump`, `patrol_foundry` (above), with rationale comments (rejected: Annex guard on every Sump night; a hide
  for a watch that has already seen you).

### Pools, cards
**File:** `ExpeditionFramework/areas.json` — Modified
- `ne_sump` events `patrol` → `patrol_sump`; `ne_foundry` events `patrol` → `patrol_foundry`; Annex untouched.
- rooms intel `good` + `patrol_sump` (a harmless crew card reads good).

### Text (en / ja / zh, same keys and placeholders)
**Files:** `Localization/en.csv`, `ja.csv`, `zh.csv` — Modified
- + 31 event keys after `ne_event_patrol_lax`; + 8 `ne_forecast_patrol_{sump,foundry}_{name,title,desc,help}`.
- `rumour_ne_sump_rooms_patrol` → `rumour_ne_sump_rooms_patrol_sump`; `rumour_ne_foundry_rooms_patrol` →
  `rumour_ne_foundry_rooms_patrol_foundry` (new lines). Values bare (game splits at first comma, strips one wrapping
  quote pair); none has edge spaces.

### Sim
**File:** `sim.json` — Modified
- Each of 8 bots: tools list + `crew_smokes`, `watch_talk`, `watch_pay`; >60%-hp risky list + `refuse`; fallback list
  + `let_pass`, `comply`. `expect.offered` + the 7 new ids.

### Docs
- `docs/rules.md`: new `## Patrols`; load bullet adds the watch's talk; boss-identity bullet adds the crew's smoke.
- `docs/reputation.md`: robbed row + crew; paid row + watch; patrol gate bullet per area.
- `docs/ledger.md`: greed + crew shake-down; debts + paying the watch.
- `docs/side-passages.md`: crew tips read the new route.
- `docs/balance.md`: new `## Patrols` (what moved, why); refreshed Sump/Foundry numbers in the headline table, knife
  line, side passages, Foundry vs Annex, combat consumables, plated, carried load.

---

## Verification

**Method:** ef-sim lint/run (4000 runs, `--digest --tally`) before (master `95dc532` via `git archive`) and after;
`matched.py`; `rumour_keys.py`; ButcherHunt lint/run `--with` the worktree; release build + ZF ScanCheck.

**Result:**
```
lint night_expeditions: 0 error(s), 30 warning(s)   (before 31; the removed one is the old wrapped rumour_ne_sump_rooms_patrol)
ef-sim night_expeditions: all checks passed          (offered: all 7 new ids)
digests changed 56 of 82: ne_sump, ne_foundry only; all Annex/Commissary digests identical
gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS   (before +3.65)
rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0
lint butcher_hunt: 0 error(s), 0 warning(s); ef-sim butcher_hunt: all checks passed; 25 digests identical before/after
ScanCheck: HARD FLAGS: 0 / PENDING: 0 / CAPABILITIES: none
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611300216-deeper-finds-curve-patch.md | Landed first on master | None; its balance.md numbers refreshed for Sump/Foundry rows |

---

## Notes

- Max row move 2.4 pp; Foundry random rows KO -2.1 to -2.4 (random bot walks out). Gate margin now +0.27 pp over bar.
- Sump security <= -50 hunting variant has no sim row (only Annex/Foundry rows set security -80); covered by lint.
- `ne_event_patrol_hunting` (Annex "cellblock" line) stays Annex-only; Sump/Foundry get their own hunting lines.
