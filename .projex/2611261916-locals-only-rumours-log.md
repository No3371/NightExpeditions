# Execution Log: Rumours told by locals only (tourists excluded)

> **Status:** In Progress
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

