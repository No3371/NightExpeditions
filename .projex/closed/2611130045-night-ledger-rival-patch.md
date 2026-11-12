# Patch: night-ledger-rival

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (patch step)
> **Parent:** 2611130031-night-ledger-rival-plan.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 3
> **Directive:** Execute the whole plan 2611130031-night-ledger-rival-plan.md (Steps 1–6) in the sprint work-root.
> **Source Plan:** 2611130031-night-ledger-rival-plan.md [PATCHED]
> **Result:** Success
> **Related Projex:** 2611130031-night-ledger-rival-plan.md | 2611122249-night-ledger-sprint.md

---

## Summary

Kade, the recurring rival, added to the NER pack exactly per the plan's hunks (25% chance). First rogue enforcer to walk away (runs, spared, or standing at KO/flee/smoke-run) becomes Kade via `memory.rival_*`; later Annex/Foundry nights a room fight (room 2+) may be him once per night. Code commit 52539fa. All hunks anchored; no deviation in design.

---

## Changes

**Commit:** `52539fa feat(rival): add Kade, a recurring rogue enforcer rival` (9 files, +185 −13).

- `ExpeditionFramework/enemies.json` — Modified: `enforcer` tag on `ne_enemy_enforcer`; new `ne_enemy_rival` (tag `rival`, behavior `rival`, no `opening`, `on.defeated` → outcome 3).
- `ExpeditionFramework/combat.json` — Modified: `rival_beat_you` before both escape `end_fight`s (`smoke_run`, `flee`); behaviors `rival` / `rival_hurt`.
- `ExpeditionFramework/rules.json` — Modified: `run_off` rival/enforcer branches; `rival_outcome`, `rival_begin`, `rival_beat_you`, `room_fight` (gate with `dice(` last, 25%), `rival_shows`; `spare` hook; both `room_table` fight sites → `room_fight`.
- `ExpeditionFramework/kit.json` — Modified: `rival_beat_you` in `knocked_out`.
- `ExpeditionFramework/areas.json` — Modified: `rival_turf: 1` in `ne_annex`, `ne_foundry`.
- `Localization/en.csv`, `zh.csv` — Modified: header comment + 15 keys each (CRLF), Chinese written.
- `sim.json` — Modified: rows 26–27 appended; rows 1–25 untouched except row 25's trailing `} } },`.
- `README.md` — Modified: Files table (23 enemies), `## The rival`, Testing paragraph (four memory rows), Differences bullet.

---

## Verification

**Method:** ef-sim from the framework checkout (`main` @ `bdf3b12`, builds as is; framework untouched), output to scratchpad.

**Result:**
```
V1  lint --strict: 0 error(s), 0 warning(s)
V2  run --runs 4000: all checks passed; 0 FAIL; 27 ^ne_ rows
V2b first 23 ^ne_ rows: diff vs baseline empty (identical)
V2c rows 24-25: 20.3% 65.2% 34.8% / 51.6% 31.7% 68.3% (unchanged)
V2d WARN set: diff empty
new rows (4000): ne_annex careful 38.5% 14.8% 85.2% ; ne_foundry greedy 44.9% 37.9% 62.1%
default (2000) run: all checks passed; 0 FAIL (rows 26-27: 39.1/13.8/86.2, 43.9/39.8/60.3)
V3  writes: rival_beaten 1, fled 1, last 1, met 2, spared 1, won 1 (+4 ledger_* in kit.json)
V4b 1 / 2 / 1; V5 15 / 15 / 0; V6 1 '-' + 7 '+'; V7 1/1/1/1/1; V8 no output
V9 1 / 1 / 0; V10 2; combat 2, kit 1; V11 0 / 1; V12 9 files
```

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611130031-night-ledger-rival-plan.md | Source plan | Marked executed, [PATCHED], Status Complete, moved to closed |

---

## Notes

- V4 (as written) also matches the added stat line `"drop_chance": 90` (substring `chance`), besides the gated `room_fight` line. That stat is Kade's copied enforcer stat, not randomness code; the only added randomness-drawing line is the gated `dice(1, 100) <= 25`.
- V9 third check (awk block of `ne_enemy_rival`, `"opening"` count) = 0, pass.
- Working-tree JSON files are LF; CSV and README are CRLF, kept as found.
- Sprint nav not edited here (patch notes no `Nav` header); left for the sprint derive step.
