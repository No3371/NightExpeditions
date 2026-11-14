# Sprint: Night Set Pieces

> **Status:** In Progress
> **Goal:** NER, with EF `main` @ `6f6b6b0`: (1) the Sump gets three set-piece floors (dry ledge, rising water, rat warren) on about one night in three, a surprise with no map hint, en + zh text, one pinned sim row per variant, Sump tally (fights, items, credits per night) within the proposal's bands and Sump cleared/knocked-out rows within ±3 pp (3–5 pp explained, >5 pp needs human sign-off); (2) the Foundry area-mean knocked-out rate ends ≥ the Annex area mean + 3 pp, without raising Foundry loot per night and without changing Annex runs; (3) every area shows at most floor(rooms/2) map cards a day via `intel_max` (Sump 2, Annex 3, Foundry 3), reputation cards first, then the boss rumour, then room tips; `lint --strict` 0/0 and every sim row passing.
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
- **Foundry difficulty** — Foundry area-mean knocked-out ≥ Annex area-mean + 3 pp (today 36.3 vs 38.8 over committed rows); Foundry items/credits per night not above today; Annex rows unchanged.
- **Intel cap** — `intel_max` 3 on the area template, 2 on `ne_sump` (rooms 5/6/6 → floor(rooms/2)), the formula noted beside `floors`; intel slot order: `word_*` cards, then `boss`, then `rooms`.
- A one-page sign-off sheet (proposal format) for every balance movement, for the human before close.

## Current Position

**As of 2026-11-14 (iteration 0):**

Sprint not started. Baseline: NER `0aa7964`, EF `6f6b6b0`; NER table byte-identical to the C-proof base. Area means (cleared / knocked out): Sump 52.4 / 24.2 (12 rows), Annex 23.7 / 38.8 (20 rows), Foundry 39.2 / 36.3 (7 rows).

## Iterations

| # | Objective | Result | Artifacts |
|---|-----------|--------|-----------|

## Open Questions

- [ ] Balance sign-off for any movement beyond the noise bands (human, at close).

## Revision Log

| Date | Iter | Summary |
|------|------|---------|
| 2026-11-14 | — | Sprint started |
