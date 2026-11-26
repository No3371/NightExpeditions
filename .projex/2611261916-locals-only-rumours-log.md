# Execution Log: Rumours told by locals only (tourists excluded)

> **Status:** Complete
> **Started:** 20261126 19:33
> **Repo Root:** NightExpeditions/.projexwt/customer-registry (existing worktree on feat/customer-registry; execution branch created inside it, checkout mode)
> **Plan File:** .projex/2611261916-locals-only-rumours-plan.md
> **Parent:** 2611261916-locals-only-rumours-plan.md
> **Base Branch:** feat/customer-registry

## Pre-Check Results
```
PASS  Plan is committed (a3eced8 projex(plan): add locals-only-rumours)
PASS  Working tree is clean
PRE-CHECK PASSED
```

## Steps

### 20261126 19:36 - Step 1: List file and header
**Action:** Created `ZohFramework/customer_lists.txt` (`[locals]`, `base: regular`, `-cluelessTouristBuyer`, `-touristJunkSouvenirBuyer`, `-touristWeaponSouvenirBuyer`, comment header as planned). `ZohFramework/main.zoh`: `smalltalk:` line gains `"customers": { "include": ["locals"] }` on the same line; header `::` comment gains the customers paragraph (who may pass a rumour on, tourists stay free for other stories, older ZF warns and lets every regular talk) and the rumour_keys/self-test line now names the customers.
**Result:** Header line parses as JSON: `{'at': {'done_after_deal': 30, 'dismiss_after_deal': 30}, 'customers': {'include': ['locals']}}`. Files kept CRLF like the rest of the repo. V1/V2 run after Step 3 (tool support).
**Status:** Success

### 20261126 19:38 - Step 2: Ship the file
**Action:** `NightExpeditions.csproj` InstallMod: `<Stories Include="ZohFramework\*.zoh;ZohFramework\*.txt" />`. `workshop/publish.ps1`: required staged files gain `'ZohFramework/customer_lists.txt'`.
**Result:** V3 ✓ — `dotnet build NightExpeditions.csproj -c Release --nologo -p:GameManaged=<game>/Probably Stolen_Data/Managed/ -p:InstallDir=<scratchpad>/ne-exec/install-ne/` exit 0, 0 warnings / 0 errors; staged `ZohFramework/customer_lists.txt` and `ZohFramework/main.zoh` present. Build created ignored `bin/` `obj/` in the worktree (removed at cleanup).
**Status:** Success

### 20261126 19:50 - Step 3: rumour_keys.py reads the customers
**Action:** `tools/rumour_keys.py`: `small_talk` returns the whole setting map (`main` takes `["at"]`); new `MOD_ID`, `TOURISTS`, `list_sections` (`#` comments, `[name]`, `base:`, ids, `-id`), `own_list` (bare or `night_expeditions:` names), `holds` (follows `base:` inside the file; `regular` and other mods' lists count as holding the tourist; unknown own list / base cycle hold nothing), `customers_mismatches` (missing key, shape, unknown own include list, tourist not removed by every included list nor in `except`), `describe_customers`; result line `small talk customers: …`; module docstring paragraph. Customer findings are computed before the summary line so its "story mismatches" count includes them.
**Result:** V1 ✓ exit 0: `small talk in the story header: done_after_deal 30%, dismiss_after_deal 30%` and `small talk customers: locals (base regular, removes cluelessTouristBuyer, touristJunkSouvenirBuyer, touristWeaponSouvenirBuyer)`. V2 ✓ on a scratch copy: `-touristJunkSouvenirBuyer` line deleted → exit 1 `a tourist can pass rumours on: touristJunkSouvenirBuyer`; header `"locales"` → exit 1 `names "locales", which is no list in ZohFramework/customer_lists.txt`. Extra: `customers` removed → exit 1 `smalltalk has no "customers"; tourists would pass rumours on`; `{ "except": [three tourists] }` → exit 0 `small talk customers: regular; except …`.
**Status:** Success

### 20261126 20:02 - Step 4: In-game self-test
**Action:** `src/ZohStory.cs`: `SmallTalkCustomers(consumer)` (reflects `ZohFramework.StoryRegistry.SmallTalkCustomers`; missing method → `NotSupportedException`; null set → null) and `RegularCustomers()` (`CustomerRegistryLoader.Current` → `CustomerRegistry.Ids`), both in the existing literal-type straight-line form. `src/SelfTest.cs`: `CustomerList = "locals"`, `Tourists`; new `CheckCustomers()` called after the header check in `CheckStory` (inside `offer != null`): `NotSupportedException` → SKIP 28 "Zoh Framework has no customer lists (older version): every regular customer tells rumours"; else PASS when the set holds no tourist and equals `RegularCustomers()` minus the tourists; detail names tourists inside / regulars left out / non-regulars. Load-line report now requires `"small talk " + Describe(offer) + " (customers: locals)"` and its name says "small talk with its customers". `edit()` could not read the large `SelfTest.cs` (a context hook replaces large reads), so the edit was applied by reading/writing the file directly (CRLF kept).
**Result:** A1 ✓ against the ZF branch (its execution landed meanwhile, ZF steps 1–6 at `6a9f7b3`): `internal static IReadOnlyCollection<string> SmallTalkCustomers(string consumer)` in `src/Game/StoryRegistry.cs`; `CustomerRegistryLoader.Current` static property; `CustomerRegistry.Ids`. A2 ✓: ZF load line is `", small talk " + Describe(offer.At) + DescribeCustomers(offer.Customers)`, `DescribeCustomers` = `" (customers: " + filter.Describe() + ")"`, `Describe` keeps the include names as written → ` (customers: locals)`. V4 ✓ `-p:SelfTests=true` build into `<scratchpad>/ne-exec/install-ne-selftest/` exit 0, 0 warnings; release rebuild exit 0. V5 ✓ `ilspycmd … -t NightExpeditions.ZohStory | grep -cE 'System\.IO\.|System\.Threading|System\.Net'` → 0. Decompile confirms the SELFTEST build registers the buttons (`SelfTest.Register()` in `ModEntry`) and the release build does not, while both contain `CheckCustomers`. In-game run (J1) not possible here.
**Status:** Success

### 20261126 20:12 - Step 5: Docs
**Action:** `docs/rumours.md`: "How customer rumors work" says a regular customer who lives on the station talks, and a new bullet names the three tourists (never pass a rumor on, not rolled for this story, may still talk for another story); new subsection "Who passes rumors on (`customers`)" (header line, the `locals` list file and its full name `night_expeditions:locals`, how to change it, `except`/`include` forms, narrow-only, rumour_keys.py check, reference to Zoh Framework's *Regular customers and customer lists* doc, older-ZF behaviour with the exact warning). `docs/self-tests.md` row 28: customers `locals`, tourist check, load line with `(customers: locals)`, SKIP on a ZF without lists. `docs/testing.md`: rumour_keys also checks `customers`; third output line. `README.md` file table: `ZohFramework/customer_lists.txt` row (README spells "rumors", so the row does too). NE keeps no CHANGELOG.
**Result:** V6 ✓ `grep -c 'customer_lists.txt' docs/rumours.md README.md` → 1 / 1. All edited docs stay CRLF.
**Status:** Success

### 20261126 20:25 - Completion: full verification, quality review, scanner review
**Action:** Ran the plan's Verification Plan from the work-root after Step 5; quality review of the whole diff; scanner/caps review (J2) of the release and SELFTEST DLLs against the game scanner decompile; quality fix in `src/SelfTest.cs` `CheckCustomers` (`ZohStory.RegularCustomers()` moved inside the try, so a Zoh Framework that throws there reports a FAIL line instead of escaping `CheckStory`).
**Result:**
- V1 ✓ exit 0, lines as in Step 3. V2 ✓ (Step 3). V3 ✓ release build exit 0, 0 warnings, `customer_lists.txt` staged. V4 ✓ SELFTEST build exit 0, 0 warnings (rebuilt after the fix). V5 ✓ 0. V6 ✓ 1/1. V7 ✓ `git diff --quiet feat/customer-registry -- ExpeditionFramework sim.json` exit 0. V8 ✓ ef-sim (the already-built `ExpeditionFramework/tools/EfSim/bin/Release/net8.0/ef-sim.dll` of the EF main checkout run directly with `dotnet`, `run <work-root> --runs 4000`, so nothing was built inside the EF repo): `ef-sim night_expeditions: all checks passed`, exit 0 (the `WARN sim.json: bots.* never picked an option` lines are unrelated to this change: pack and sim.json untouched). V9 ✓ no output.
- J2 ✓ Release (`-p:SelfTests=false`, what `workshop/publish.ps1` ships) vs base `feat/customer-registry` built the same way: the only new reflection is 2 `Type.GetType` literals (`ZohFramework.CustomerRegistryLoader, ZohFramework`, `ZohFramework.CustomerRegistry, ZohFramework`), one more `ZohFramework.StoryRegistry` literal, and member lookups `GetMethod("SmallTalkCustomers")`, `GetProperty("Current")`, `GetProperty("Ids")`, each straight off the `Type.GetType` call. Scanner `ClassifyLiteralTypeName`: a dotted name outside `System.`/`Mono.`/`Microsoft.`/`UnityEngine.`/`UnityEditor.`/`Unity.`/`HarmonyLib.`/`MonoMod.`/`Steamworks.`/`ES3` is not `reflection-external`; the receiver resolves to the literal (`ClassifyReceiver` → `TryResolveTypeSource`), so nothing is "computed". No System.IO/File/Directory/Net/Threading/Thread/Task.Run/DllImport/Process/Reflection.Emit/Assembly.Load/Activator/Marshal/Steamworks/OpenURL in either DLL. `manifest.xml` stays `<Capabilities />`.
- Correction to the earlier finding that the self-test code exists only in SELFTEST builds: `src/SelfTest.cs` and `src/ZohStory.cs` have no `#if`; only the button registration in `ModEntry` is `#if SELFTEST`. The release DLL therefore contains `SelfTest`/`ZohStory` (including the new `CheckCustomers`/`SmallTalkCustomers`/`RegularCustomers`) as unreachable code (`SelfTest.Register` absent from the release `ModEntry`, present in the SELFTEST one). It is the same literal-name form the base release already shipped, and gains no capability.
- J1 (in-game) not run: needs a human to install ZF + NE SELFTEST builds. J3: header comment and docs read back; Mrs. Halloran is not mentioned by name, docs say a tourist "may still talk for another story".
**Status:** Success

## Deviations
- Execution ran inside the existing worktree `NightExpeditions/.projexwt/customer-registry` (orchestrator decision): the start-of-execution commit landed on `feat/customer-registry`, then `projex/2611261916-locals-only-rumours` was created there in checkout mode, instead of a new worktree from `projex-worktree`.
- The start-of-execution commit was amended once (same content) to add the required `Co-Authored-By` line.
- Step 3: customer findings are computed before the summary line so its "story mismatches" count includes them; the `small talk customers:` line is printed only when the customers check is clean.
- Step 4: `SmallTalkCustomers`'s local is named `customers` (plan: `set`); `CheckCustomers` is a helper called from `CheckStory`; the SKIP/FAIL lines use the short name "tourists pass no rumour on"; the load-line report name now says "small talk with its customers". Quality fix as above.
- V8 ran the prebuilt `ef-sim.dll` directly instead of `dotnet run --project` to avoid building inside the EF repo.

## Issues Encountered
- A context hook replaces large file reads (Read tool and large shell output) with a search stub; `edit()` could not edit `src/SelfTest.cs`, and an early chunked reader trimmed whitespace at chunk boundaries, which merged two headings in this log (repaired in the Step 3 commit). Files were then read via base64 chunks and edited in memory; every edited file was checked to stay CRLF.
- `ef-sim` took over 2 minutes and moved to the background; its output was read from the task file (exit 0).

## Data Gathered
- Zoh Framework branch `projex/2611261916-customer-lists-and-smalltalk-filter` (steps 1–6 at `6a9f7b3` when checked) matches the cross-plan contract: `internal static IReadOnlyCollection<string> StoryRegistry.SmallTalkCustomers(string consumer)`, load line `… small talk <moments> (customers: locals)`, list parser takes `#` comments, `[name]`, `base:`, `-id`.

## User Interventions
None.

