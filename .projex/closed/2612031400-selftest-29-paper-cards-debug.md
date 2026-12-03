# Debug: NE self-test 29 fails on the news plan's paper cards

> **Author:** Claude Opus 5.5 (debug subagent)
> **Issue:** NE self-test 29 "the day's roll puts up no rumour cards (100 simulated days)" fails with 600 failures, all paper_city cards.
> **Status:** Complete (Resolved)
> **Fix Commit:** 57d99be (on the debug branch; squash-merged to master with this document)
> **Debug Log:** 2612031400-selftest-29-paper-cards-debug-log.md
> **Parent:** 2612031400-selftest-29-paper-cards-debug-log.md
> **Related Projex:** 2612021922-night-desk-first-news-walkthrough.md | 2612031400-area-title-early-lookup-debug.md (ExpeditionFramework, same test session)

---

## Symptom

- **Trigger:** NE self-test button in game, with Zoh Framework (user's session, day 97 save).
- **Expected:** with customers telling the rumours, the day's roll puts up none of the pack's rumour cards; paper cards only while a news story runs.
- **Actual:** `night_expeditions_ne_{sump,annex,foundry}_intel_paper_city_0` came up and were picked at the roll on all 100 simulated days; the real-day button passed ("cards up: none" on day 97).
- **Verify-signal:** in-game 29 PASS (user, after reinstall); offline proxy: trace, Release builds 0 warnings, ef-sim lint/run unchanged.

## Reproduction

```
[Night Expeditions]: [Self-test] FAIL  29  the day's roll puts up no rumour cards (100 simulated days): 600 failures, first: night_expeditions_ne_sump_intel_paper_city_0 came up at the roll | night_expeditions_ne_annex_intel_paper_city_0 came up at the roll | night_expeditions_ne_foundry_intel_paper_city_0 came up at the roll | the roll picked for night_expeditions_ne_sump_intel_paper_city_0 | the roll picked for night_expeditions_ne_annex_intel_paper_city_0
```

600 = 3 areas x 2 failure kinds x 100 days: paper_city every day, nothing else.

---

## Hypotheses

| # | Hypothesis | Verdict | Evidence |
|---|------------|---------|----------|
| 1 | The test predates paper cards | Confirmed | paper_* are the pack's only slots without `"told": true`; every earlier slot was told, so "the roll puts up nothing" held until the news plan |
| 2 | Paper cards misfire in simulated days | Denied | The save's day log has `+powerShortage@96` still running on day 97; paper_city's `when` includes `news(powerShortage)`; paper_sump/paper_annex (no story that day) never came up |
| 3 | The simulation leaves a story running | Denied | `RunDays` never moves the game day (`StartDay` only resets the roll); the story is the save's own |
| 4 | Paper cards roll with the day by design | Confirmed (= 1) | areas.json: "Not told: the paper already told the player" |

---

## Root Cause

The self-test's invariant was written when every NE intel slot was told: with Zoh Framework, no card of the pack should come from the day's roll. The news plan added paper_sump, paper_annex and paper_city as untold slots that the roll puts up while their story is in the game's paper. On day 97 powerShortage was running, so every re-roll of the day put paper_city up in each open area, and 29 counted each as a stray rumour card. The real-day button passed only because the save kept the day-97 roll made on 2026-11-29, before paper slots existed; a fresh roll on a news day would have failed it too.

## Fix

`NightPack.Card.Told` reads the card's slot's `told` flag. 29's simulated-day checks ("came up at the roll", "the roll picked for") and the real-day button report only told cards; the real-day log lines still list every card up, paper ones included. Comments and docs/self-tests.md row 29 say a paper card may come up while its story is in the game's paper. No pack data changed.

**Files touched:**
- `src/NightPack.cs` — `Card.Told`
- `src/SelfTest.cs` — `RunDays` and `CheckTodaysRoll` check told cards; comments
- `docs/self-tests.md` — row 29

**Regression guard:** self-test 29 (still fails on any told card at the roll).

---

## Adjacent Cases Checked

| Case | Result |
|------|--------|
| Real-day button on a news day | Pass (fixed in the same change) |
| Told card at the roll | Pass (still a failure) |
| paper_sump / paper_annex without their story | Pass (never came up) |
| Without Zoh Framework (32) | Pass (branch unchanged) |
| Caps (34) | Pass (unchanged) |
| ef-sim | Pass: `lint --strict` 0/0; `run --digest` identical to master (491 lines, all digests, "all checks passed"); +3.81 gate untouched (no data change) |

---

## Ruled Out

- **Paper cards misfiring:** they followed the save's running powerShortage exactly.
- **Simulation side effect:** the simulated days never move the game day or start a story.

---

## Open Items

| Type | Description |
|------|-------------|
| Eval | 29 doesn't check the positive side: that a paper card comes up only while one of its stories runs. Reading the game's news from the self-test (as EF's 28c does) would let it; not added here. |
| Verify | In-game 29 PASS needs the user's rerun after reinstall. |
