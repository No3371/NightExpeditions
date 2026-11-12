# Sprint: Night Ledger

> **Status:** In Progress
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

**As of 2026-11-12 (iteration 0):**

Not started. NER `master` @ `1aa988e` (first commit: pack on the action-row layout). No `memory.*`, `game.day` or `game.clears` use anywhere in NER. Framework `main` @ `0c9360b` has pack memory (`memory.NAME`, `memory.$NAME`, cross-pack `memory.PACK.NAME` read-only), `game.day`/`game.clears`, intel `when`, ef-sim memory rows, and action rows with `info`.

## Iterations

| # | Objective | Result | Artifacts |
|---|-----------|--------|-----------|

## Open Questions

- [ ] (none yet)

## Revision Log

| Date | Iter | Summary |
|------|------|---------|
| 2026-11-12 | — | Sprint started |
