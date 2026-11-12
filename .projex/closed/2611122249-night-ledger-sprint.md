# Sprint: Night Ledger

> **Status:** Complete (Goal Reached)
> **Goal:** NER has a Ledger of the Night: per-run counters (mercy, greed, noise, debts) set by player choices and quoted back by the boss intro, the final room and the closing night-log line; the counters carry across nights into `memory.*` totals that boss lines also read; and one cross-night feature, a rival who remembers earlier meetings through `memory.rival_*`. Verified by `ef-sim lint --strict` 0/0 (en + zh), `ef-sim run` passing with memory start/carry/expect rows that cover the ledger totals and the rival, and the base-area balance table rows within ±1 point of the pre-sprint baseline.
> **Base Branch:** master
> **Step:** standard
> **Strategy:** plan<opus>, patch<sonnet>!, audit<sonnet>, [patch<sonnet>] — derive<opus>
> **Sprint Branch:** projex/sprint/2611122249-night-ledger
> **Worktree Path:** NightExpeditionsReborn/.projexwt/2611122249-night-ledger
> **Parent:** User
> **Started:** 2026-11-12 22:49

## Vision

Done = a night in NER reads as a *telling*, and later nights remember it.

- **Per-run ledger:** a small fixed counter set (mercy | greed | noise | debts, names may be refined) lives in `run.*`, incremented by existing choices (sparing/fleeing vs killing, looting greedily, loud actions/alarm, peddler/haggle debts). Boss intro, final room mood and the closing `night_log` line pick lines by those counters. Source idea: `2611120214-room-events-npcs-narrative-imagine.md` § Ledger of the Night; ranking: `2611120240-content-expansion-synthesis-eval.md` (slice 1, "single ledger counter set is the shared substrate").
- **Carried ledger:** on returning home, the run's counters add into `memory.*` totals; boss/epitaph lines can read totals ("third time you've spared one of mine").
- **Rival:** one recurring enemy whose state (met / beaten / spared / beat you, counts) persists in `memory.rival_*` and changes its intro lines and behavior on later meetings.
- **Text:** every new player-facing string is a text key in both `Localization/en.csv` and `Localization/zh.csv` (lint compares locales).
- **Docs:** NER `README.md` describes the ledger and the rival (and any parity-relevant change in "Differences from the original").
- **Verification:** run from `ExpeditionFramework` against the worktree: `dotnet run -c Release --project tools/EfSim -- lint <work-root> --strict` → 0 errors 0 warnings; `... -- run <work-root> --runs 4000` → all checks pass; balance table rows (`^ne_` lines) within ±1 point of the pre-sprint baseline (or, if a deliberate change exceeds it, the sprint surfaces it as an Open Question rather than shipping silently). `sim.json` gains memory rows (`runs[n].memory` start/carry/expect) proving the totals and rival state carry across nights.
- **Constraints:** NER content only (JSON, CSV, `sim.json`, README). Framework (`ExpeditionFramework` repo) is out of the sprint branch: a framework gap that blocks the goal is recorded under Open Questions and escalated, never patched from here. Base-three-area parity is a house rule (synthesis eval § parity vs expansion): prefer content that leaves the balance table intact. Nothing can be checked in-game.

## Current Position

**As of 2026-11-13 (iteration 4): goal reached.**

Sprint branch @ `8056d38`, worktree clean. Iteration 3 succeeded (rival Kade; audit `2611130100-night-ledger-rival-audit.md`, fix patch `2611130107-night-ledger-rival-fixes-patch.md`). All three goal pieces and the README are in place. The derive re-checked every clause itself against framework `main` @ `bdf3b12` (only a `.projex` doc modified there):

- **Lint:** `ef-sim lint <work-root> --strict` → `0 error(s), 0 warning(s)` (en + zh). `Localization/en.csv` and `zh.csv` each hold 24 `ne_ledger_*` and 15 rival keys.
- **Sim:** `ef-sim run <work-root> --runs 4000` → `all checks passed`, exit 0 (packing 6/0 failed, loot 2/0 failed). The 12 WARN lines (`bots.*[n] never picked an option`) are the same set as in the baseline.
- **Balance:** the first 23 `^ne_` rows are byte-identical to `ner-ledger-baseline-4000.txt` (max delta 0). Rows 24-27 are the new memory rows.
- **Memory rows** (`sim.json` `runs[23..26]`; the framework fails the run on any `memory.expect` miss, framework README § ef-sim): 23 sump `carry`, `min` expects on all four `ledger_*` totals; 24 annex `start` with high totals, so the boss "again" lines come up; 25 annex `carry` from an empty save, expects on `rival_met`, `_fled`, `_spared` (max 1), `_beaten`, `_won`, `_last` 1-4; 26 foundry `start` (spared once) + `carry`, expects `rival_spared` exactly 1 plus the other counts. All pass at 4000.
- **Readback sites:** boss intro: `rules.json` `boss_appears` → `ledger_boss` (run counters, plus four "again" cases that read `memory.ledger_*`). Final room: `ledger_final`, called from `combat.json` (boss beaten) and `events.json` (`boss_away`). Night log: `kit.json` `run_end` → `ledger_log`, then adds each `run.ledger_*` into `memory.ledger_*`.
- **Rival:** `rules.json` `rival_begin`/`rival_outcome`/`rival_beat_you`/`room_fight`/`rival_shows` write and read `memory.rival_{met,fled,spared,beaten,won,last}`. `ne_enemy_rival` is in `enemies.json` and `rival_turf` is set on Annex and Foundry in `areas.json`. Every change is gated on `memory.rival_met > 0`.
- **README:** § Ledger of the Night (with § Across nights), § The rival, § Testing (describes the four memory rows), and both features are listed under § Differences from the original.

No Open Questions came up: no balance deviation and no framework gap. Next step is finalize.

## Closing Assessment

**2026-11-13, finalize:** goal reached in 3 work iterations plus a verifying derive. Per-iteration audits (each with a fix round) checked every step, and derive 4 re-verified all clauses with fresh evidence, so no separate sprint-scope audit was run.

- **Per-run ledger:** `run.ledger_{mercy,greed,noise,debts}` are raised at choice sites and read back by the boss intro (`ledger_boss`), the final room (`ledger_final`) and the night log (`ledger_log`), in en + zh.
- **Carried totals:** `run_end` adds the counters into `memory.ledger_*`, and four boss "again" lines read the earlier nights.
- **Rival:** Kade, a rogue enforcer who walked away, is kept in `memory.rival_*`. He returns on later Annex/Foundry nights at 25% per room from room 3, once a night, never surrenders, and has history lines for how the last meeting ended.
- **Gates:** lint `--strict` 0/0. 4000-run all checks pass. The 23 base `^ne_` rows are byte-identical to the pre-sprint baseline. Memory rows 24-27 cover the totals and the rival.
- **Not verified in-game.** Follow-up: the reputation settlement (`2611122348-night-reputation-proposal.md`) builds on these counters, and Kade is its natural `security` hook.

## Iterations

| # | Objective | Result | Artifacts |
|---|-----------|--------|-----------|
| 1 | Per-run ledger: `run.ledger_{mercy,greed,noise,debts}` raised at choice sites, read back by boss intro, final room and night log (en + zh) | Success | 2611122306-night-ledger-counters-plan.md, 2611122313-night-ledger-counters-patch.md, 2611122319-night-ledger-counters-audit.md, 2611122322-night-ledger-audit-fixes-patch.md, 2611122334-night-ledger-audit-fixes-audit.md |
| 2 | Carried totals: `run_end` adds `run.ledger_*` into `memory.ledger_*`; four boss "again" lines read earlier nights; sim memory rows 24-25; README "Ledger of the Night" | Success | 2611122348-night-ledger-totals-plan.md, 2611122354-night-ledger-totals-patch.md, 2611130004-night-ledger-totals-audit.md, 2611130007-night-ledger-audit-polish-patch.md (Low findings only; orchestrator reviewed the fix diff in place of a re-audit) |
| 3 | Rival: Kade, a rogue enforcer who walked away, kept in `memory.rival_*`; returns on later Annex/Foundry nights (25% per room from room 3, once a night), never surrenders, history lines by last ending; sim rows 26-27; README | Success | 2611130031-night-ledger-rival-plan.md, 2611130045-night-ledger-rival-patch.md, 2611130100-night-ledger-rival-audit.md, 2611130107-night-ledger-rival-fixes-patch.md (Significant finding F1 fixed and proven by mutant; orchestrator reviewed in place of a re-audit) |
| 4 | Whole-goal check (derive) | Goal reached | derive evidence in Current Position |

## Open Questions

- [ ] (none yet)

## Revision Log

| Date | Iter | Summary |
|------|------|---------|
| 2026-11-12 | — | Sprint started |
| 2026-11-12 | 1 | Derive: nothing built yet; quote sites are pack-owned (`enter_final`, final-room lines, `run_end`). Chose per-run ledger counters (`run.ledger_*`) quoted at the three sites, with text only and no balance effect, as the first objective. Memory totals, rival and README follow |
| 2026-11-12 | 2 | Derive: the per-run ledger is done and verified (piece 1). Next objective is carried totals: `run_end` adds the night's counters into `memory.ledger_*`, boss intro cases read the totals (en + zh), carried `sim.json` memory rows are appended after the existing rows, and the README gets a ledger section. The rival follows |
| 2026-11-13 | 3 | Derive: carried totals done and verified (piece 2, rows 23-24, README § Across nights). Only the rival is left. Next objective: one recurring rival whose meetings are written to `memory.rival_*`, whose intro lines and one behavior change on later meetings depend on them, with every change gated on memory so first-night balance holds. Rival `sim.json` memory rows go after row 24, plus a README rival section (en + zh). The whole-goal check comes after |
| 2026-11-13 | 4 | Derive: goal reached. Fresh evidence: lint --strict 0/0 (en + zh); sim 4000 all checks passed, with memory rows 23-26 (ledger totals carry/start, rival carry/start) passing; first 23 `^ne_` rows identical to baseline; WARN set unchanged; all three readback sites, the memory totals, `memory.rival_*` and the README sections are present. Hand to finalize |
| 2026-11-13 | close | Finalize: goal reached; nav closed; squash-closed to master |
