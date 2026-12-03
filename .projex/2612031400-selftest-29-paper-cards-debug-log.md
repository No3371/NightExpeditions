# Debug Log: selftest-29-paper-cards

> **Repo Root:** NightExpeditions
> **Worktree Root:** .projexwt/2612031400-selftest-29-paper-cards
> **Base Branch:** master
> **Debug Branch:** projex/debug/2612031400-selftest-29-paper-cards
> **Parent:** Orchestrator
> **Started:** 2026-12-03 14:00
> **Status:** Complete (Resolved)
> **Auto-Close:** Yes (orchestrator directive: fixes merge to the base branch per the debug spec, sim/lint gates holding)

## Symptom
SYMPTOM:        NE self-test 29 "the day's roll puts up no rumour cards (100 simulated days)" fails with 600 failures, all intel_paper cards.
TRIGGER:        Self-test button in game (user's session 2026-12-03).
EXPECTED:       The day's roll puts up no rumour cards; paper cards appear only while a game news story runs.
ACTUAL:         night_expeditions_ne_{sump,annex,foundry}_intel_paper_city_0 come up at the roll and are picked by the roll on simulated days. The real-day variant passed (no cards on day 97).
ERROR/EVIDENCE: Player.log:
```
[Night Expeditions]: [Self-test] FAIL  29  the day's roll puts up no rumour cards (100 simulated days): 600 failures, first: night_expeditions_ne_sump_intel_paper_city_0 came up at the roll | night_expeditions_ne_annex_intel_paper_city_0 came up at the roll | night_expeditions_ne_foundry_intel_paper_city_0 came up at the roll | the roll picked for night_expeditions_ne_sump_intel_paper_city_0 | the roll picked for night_expeditions_ne_annex_intel_paper_city_0
```

## Verify-Signal
Primary: in-game self-test 29 prints PASS for the 100-simulated-day case (orchestrator/user, after reinstall).
Offline proxy: settled in Attempt 0 (code trace of the simulated roll against the paper cards' show condition; Release build to scratch; sim digests identical; gate +3.81 at 4000 runs).

## Seed Hypotheses
1. The test predates paper cards: it treats every rumour-list card as a rumour card, while paper cards are news cards that legitimately roll while a news story runs.
2. Paper cards misfire: their show condition (news story running) is not checked on the simulated-day path (or not at all), so they roll every day.
3. The simulated days leave a news story "running" (e.g. a news flag set by the simulation or never cleared), so the condition is met in sim but not on the real day.
4. Paper cards share the intel-list roll budget with rumours and are rolled through the same lists by design of the news plan (borrowed lists), so the test's invariant is wrong for those lists.

## Attempts

### Attempt 0 — Reproduction

Game running, so no rerun here; reproduction is Player.log plus a trace of the test, the pack data and the user's save (save_13.es3, day 97, plain JSON).

```
[Night Expeditions]: [Self-test] FAIL  29  the day's roll puts up no rumour cards (100 simulated days): 600 failures, first: night_expeditions_ne_sump_intel_paper_city_0 came up at the roll | ...annex_intel_paper_city_0 ... | ...foundry_intel_paper_city_0 ... | the roll picked for ...sump_intel_paper_city_0 | ...
[Night Expeditions]: [Self-test] day 97, ne_sump: rolled today, cards up: none   (and ne_annex, ne_foundry the same)
[Night Expeditions]: [Self-test] PASS  29  the real day's roll put up no rumour cards
```

Trace:
- 600 = 3 areas x paper_city x 2 failure kinds (came up, picked) x 100 days: paper_city came up in every area on every simulated day, and no other card did.
- `RunDays` does not move the game's day: `NightPack.StartDay` resets each area's `ef_intel_day` to never-rolled and takes the pack's cards off, so every simulated day re-rolls the real day 97 with the installed pack data.
- save_13.es3 day log: `+powerShortage@96`, then day 97 `powerShortage|+lottery_draw@97|...`: powerShortage runs on day 97. paper_city's `when` is `news(stationWideBlackout) || news(powerShortage) || news(powerPlantMaintenance) || news(construction_project)`, so the paper card belongs on day 97's roll. No paper_sump/paper_annex story ran, and those never came up: the cards follow their news.
- paper_* slots (areas.json night_area template, NE 12c9338) are the pack's only slots without `"told": true` ("Not told: the paper already told the player"). Every slot before them was told, so "with Zoh Framework the roll puts up nothing" held for the whole pack until then.
- The real-day check passed only because the save's day-97 roll is the one stored on 2026-11-29 (`rolled today`), made with the NE install of that day, before paper slots existed; loading the save doesn't re-roll.

**Verdicts:** H1 (test predates paper cards) Confirmed. H2 (paper cards misfire) Denied — they came up exactly while their story runs. H3 (simulation leaves a story running) Denied — the story is the save's own powerShortage. H4 Confirmed as a restatement of H1: paper cards are rolled with the day by design.

**Verify-signal (offline proxy) settled:** (a) code trace: 29's roll checks look only at told slots' cards, and the real-day check the same, so on day 97 (powerShortage) paper_city may come up while every told card still may not; (b) Release build of NightExpeditions into scratch exits 0, 0 warnings; (c) pack data untouched (`git diff --stat` shows only src/SelfTest.cs, src/NightPack.cs and docs), so sim digests and the +3.81 gate cannot move. Primary: in-game 29 PASS (user, after reinstall).


### Attempt 1 — 29's roll checks look at told cards only

**Hypothesis:** 29 fails because it treats the pack's untold paper cards as rumour cards; with only told cards checked, the simulated and real-day roll checks pass while paper cards still roll with their story.
**Instrumentation:** none (game running; Attempt 0's trace settles it).
**Change:** src/NightPack.cs: `Card.Told` (its slot's `"told"`), with a summary saying paper slots aren't told. src/SelfTest.cs: `RunDays` fails "came up at the roll" / "the roll picked for" only for told cards; `CheckTodaysRoll` reports on told cards and still logs every card up (paper included); both comments say a paper card may come up while its story is in the game's paper. docs/self-tests.md row 29 says the same. Pack data untouched.
**Verify-signal result:** Pass (proxy) — on day 97 (powerShortage running) the only cards that came up were paper_city; they are untold, so the 600 failures drop to 0, while a told card coming up still fails. Primary (in-game 29 PASS) pending the user's rerun.
**Regression check:** Pass — Release builds into scratch (plain; SelfTests) exit 0, 0 warnings, 0 errors; ef-sim (EF main 23697bc) `lint --strict` on the worktree: 0 error(s), 0 warning(s); `run --digest` on the worktree and on master: diff empty (491 lines, every digest identical; ef-sim night_expeditions: all checks passed). Gate +3.81 at 4000 runs: pack data and sim.json unchanged, so the 4000-run output cannot move (not rerun).
**Outcome:** Kept-as-candidate.

### Note — log restored

The Attempt 1 and finalize commits (eed7d73, 6f1c301; on master in ff6a4a6) wrote a 300-byte tool stub over this log (a context-mode read of the file returned a stub, which was then edited and written back). This version is rebuilt from the session's own copies of the header, Attempt 0, Attempt 1 and the adjacent cases; nothing in them changed.

## Adjacent Cases
| Case | Result | Notes |
|------|--------|-------|
| Real-day button on a day a paper story runs | Pass (fixed too) | `CheckTodaysRoll` would have failed on a fresh roll with paper_city up; now reports told cards only and logs all |
| A told card at the roll (the case 29 guards) | Pass | Still fails: `card.Told` true for every non-paper slot |
| paper_sump / paper_annex with no story | Pass | Never came up in the 100 simulated days (no water, hunger, medicine or evidence story on day 97) |
| Without Zoh Framework (32) | Pass | `told == false` branch unchanged |
| Caps check 34 | Pass | Unchanged; passed in the user's run with paper cards rolling |
