# In-game self-tests

[All docs](README.md)

For development and QA. See [Testing](testing.md) for offline `ef-sim` testing and `tools/` checks.

## How to run

1. Close the game, then build with self-tests enabled:
   ```powershell
   dotnet build NightExpeditions.csproj -c Release -p:SelfTests=true
   ```
   The buttons go in through Expedition Framework's api, so the build reads the installed framework's
   `ExpeditionFramework.Api.dll` (`Mods\ExpeditionFramework\`); pass `-p:EfApi=<path>` for another. It needs a framework
   with debug windows (`AddDebugAction`).
2. Launch the game and load a **test save** in the store (not on a night out).
3. Open the debug panel (`F9 > Modding Panel`), press **Night Expeditions...** and use one of the buttons in its window
   (with a framework built without debug windows, they are in the Modding panel itself, as **Night Expeditions: run
   self-tests** and so on):
   - **run self-tests** — simulates 250 days in one pass with Zoh Framework enabled (220 with it
     disabled; expect a brief pause), exercising every moment in the story header's `at` map across standing thresholds
     (`0`, `49`, `50` on either side) and area lock states, then restores standings, unlocks, cards, and intel counters.
     Its final check verifies the save reads back identically (if that fails, reload without saving). Use a test save
     regardless: simulated rumors still fire event-started hooks for other mods, and a customer already at the counter
     keeps any talk triggered.
   - **check today's roll** — read-only check on the real day. Press after a new day starts and
     before the first customer talks; passes if none of Night Expeditions' cards appeared on the roll.
   - **send the food thief tomorrow** — not a check: it queues the vanilla food thief (`foodThief`)
     in the game's own future-customer queue for the next day (pressed in the morning, the day after), so the
     [Commissary job](commissary.md) offer can be tried by hand. A second press while the thief is still queued only
     says so. To put the job itself on the night map, use the `debug_memory` button **put the Commissary job on the night map** in the same window
     instead (a DevTools build of Expedition Framework; see [In-game tools](testing.md#in-game-tools)).
4. Read results in the `F8` console or Unity's `Player.log` (`%USERPROFILE%\AppData\LocalLow\Questing Goose Studio\Probably Stolen\Player.log`).
   Each line prints `[Self-test] PASS`, `FAIL`, or `SKIP`, the check number, and a summary; a final line totals them.

> [!WARNING]
> **Release safety:** Always rebuild with plain `dotnet build -c Release` when finished so the `-p:SelfTests=true` DLL
> (which adds debug-panel buttons and buffers up to 200 matching log lines for check 28) is not left installed in
> `Mods/NightExpeditions`.

## Check list

Nothing runs unless a button is pressed. Because simulated days invoke story entries directly (`@smalltalk_*`) rather
than waiting on real shop visits, they do not test visit percentages, once-per-day limits, no-deal silence (covered by
Zoh Framework's own self-test), or dialogue-box formatting. Simulated talks have no customer, so they never reach the
food thief's [Commissary job](commissary.md) offer, which is tested by hand: a simulated talk that reached the
offer's choice would answer it with nothing, take the yes branch and book a real night in the save.

| Check | Goal | Automated by buttons | Still by hand |
|---|---|---|---|
| **28** | Story loads cleanly (`0` scenes, `uses` `expedition_framework`, verbs `ef.rumour`, `ef.tell` & `ef.remember`, `at` map matches header, customers `locals`, no warnings) | Inspects Zoh Framework's registry against installed `ZohFramework/main.zoh`, verifies entries exist for each moment, checks that the three tourists are outside the story's customers and every other regular customer is inside, and scans buffered logs for load line (with `(customers: locals)`) and warnings. (`SKIP` on load line if Zoh registered the story before this mod was enabled. With a Zoh Framework without customer lists: `SKIP` on the tourist check, the load line is checked without `(customers: locals)`, and `SKIP` on the warning check when its only warning is the unknown `customers` key.) | — |
| **29** | Clean day roll + valid rumor delivery (lead-in + 1 rumor → matching map card, silent once spent) | Simulated days verify the initial roll puts up no told card (a paper card may come up while its story is in the game's paper), valid lead-in and localized rumor line, exact area/slot/pick card match, and silence once spent. Second button checks the real day's roll. | Watching one real customer speak; checking the other two languages |
| **30** | Every offered moment fires with lead-in variety | Each moment in the header's `at` map delivers rumors and hits all five of its lead-ins at least once across simulated days. | Confirming real visits reach each moment and no-deal customers stay silent (Zoh Framework's side) |
| **31** | Standing cards gate at ±50 (Annex sweep <= -50, peddler >= 50, Sump stranger >= 50) | Simulated days at `0`, `49` short, and `50` per faction confirm each card appears only past threshold and only in its areas. | — |
| **32** | Cards roll automatically when Zoh Framework is disabled | Runs only when Zoh Framework is disabled (`SKIP` when enabled), verifying checks 31 and 34 on rolled cards. | Disabling Zoh Framework, restarting, and pressing the button again |
| **33** | Locked areas never leak into rumors | Simulated days with Annex and Foundry locked and all standings past 50 confirm only Sump cards appear. | — |
| **34** | Daily card counts stay within caps and expected means | Never exceeds `intel_max` (Sump 2, Annex/Foundry 3); at standing 0, mean stays within ±0.35 of 1.39 (Sump) and 1.58 (Annex/Foundry). | — |
| **35** | Prose quality and doc accuracy | — | Manual review of lines, README, and docs |
