# In-game self-tests

For development and QA. See [Testing](testing.md) for offline `ef-sim` testing and `tools/` checks.

> The self-test buttons are left out of ordinary builds. Build with
> `dotnet build NightExpeditions.csproj -c Release -p:SelfTests=true` to get them in the debug panel.

The debug panel (F9 > Modding) has two buttons of this mod's own. Both need a loaded save and the store, not a night
out. Results go to the F8 console and `Player.log`, one line per check: `[Self-test] PASS`, `FAIL` or `SKIP`, the
check number logged by `src/SelfTest.cs` (listed below), and what was checked; the last line counts them. A `SKIP` says
why.

**Night Expeditions: run self-tests** checks the customer rumours without waiting for customers. It plays 250 simulated
days in one go with Zoh Framework enabled (220 with it disabled; the game pauses briefly): each day it marks the areas
as not rolled, runs the entries of the moments the story header names (`@smalltalk_done` and `@smalltalk_dismiss` for
`done_after_deal` and `dismiss_after_deal`, `@smalltalk_arrive` as well when `arrive` is in the map; the percents play
no part, every talk is run) through Zoh Framework the way a visit does, until each in a row has nothing to say, and
reads the map cards that came up. It runs the entries directly, so it does not show that a customer without a deal stays
silent; that rule is Zoh Framework's and its own self-test covers it. To cover every case on any save it sets the
security, black market and lower level standings (0, 49, 50 either side), unlocks all three areas, then locks the Annex
and the Foundry, and at the end puts back the standings, the unlocks, the day's cards and the intel counters. Its last
check confirms the save reads as before; if that one fails, reload without saving. Use a test save all the same: the
cards it tells fire the game's event-started hook for other mods, and a customer already at the counter keeps the talk
they were given. Nothing the buttons do runs unless they are pressed; in `-p:SelfTests=true` builds only, the mod
buffers log lines that name it (at most 200) for check 28.

**Night Expeditions: check today's roll** looks at the real day and changes nothing. Press it after a new day starts
and before the first customer talks: it logs each area's cards and passes if none of this pack's are up.

| Check | What the buttons do | Still by hand |
|---|---|---|
| 28 Story loads: 0 scenes, uses `expedition_framework`, verbs `ef.rumour` and `ef.tell`, small talk `done_after_deal 30%, dismiss_after_deal 30%` (or whatever the header's `at` map says), no warnings | Reads Zoh Framework's registry for the small talk, `uses` and verbs, checks that every moment in it has an entry and that moments and percents are the ones in the header of the installed `ZohFramework/main.zoh`, and says whether rumours need a deal; checks the load line and that no warning has named this mod since it was enabled. The load line is a `SKIP` when Zoh Framework registered the story before this mod was enabled | |
| 29 A new day: no cards at the roll, a talking customer gives a lead-in and one rumour, the card is on the map, later customers say nothing | Simulated days: the roll puts up nothing, each talk is one of the moment's five lead-ins and one line with text, the card that comes up is the area, slot and pick the line names, and nobody talks once the rumours are spent. Every line and lead-in has text in the current language. The second button checks the real day's roll | Watching one real customer say it, and checking the other two languages |
| 30 Every moment the header offers occurs, each with one lead-in and one rumour, and the lead-ins vary | Each offered moment's entry tells rumours over the simulated days, and every one of its five lead-ins is said at least once | That real visits reach each moment (after a deal, and on the way out after a deal with business left open), and that a customer you made no deal with says nothing; the visit side is Zoh Framework's |
| 31 Standing cards: Annex sweep at security -50 or less, peddler at black market 50 or more, Sump stranger at lower level 50 or more | Simulated days at 0, at 49 short of each, and at 50 for each faction alone: only that faction's card comes up, in its areas | |
| 32 With Zoh Framework disabled the cards roll with the day | Only in a game started with Zoh Framework disabled: simulated days roll cards, with checks 31 and 34 on the rolled cards. With it enabled this is a `SKIP` | Disabling Zoh Framework, restarting, pressing the button again |
| 33 With only the Sump unlocked, rumours never name Annex Nine or the Foundry | Simulated days with the Annex and Foundry locked and every standing past 50 | |
| 34 Cards a day stay low (Sump 2 at most, Annex and Foundry 3) | Never over the limit on any simulated day; at a standing of 0 the mean is within 0.35 of 1.25 (Sump) and 1.35 (Annex, Foundry) | |
| 35 The lines read well and the README and these docs are right | Nothing | All of it |

The simulated days stand in for customers, so the tests do not show how many eligible customers talk (the percents), that
each talks once a day, that none talks before a deal, or how a line looks in the dialogue box.
