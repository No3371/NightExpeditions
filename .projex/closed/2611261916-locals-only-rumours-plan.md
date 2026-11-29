# Rumours told by locals only (tourists excluded)

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request (orchestrator brief + course correction: filter lives in Zoh Framework)
> **Related Projex:** 2611261916-customer-lists-and-smalltalk-filter-plan.md (ZohFramework, upstream: customer lists, `smalltalk.customers`, `StoryRegistry.SmallTalkCustomers`)
> **Worktree:** Yes
> **Log:** 2611261916-locals-only-rumours-log.md
> **Completed:** 2026-11-29
> **Walkthrough:** 2611261916-locals-only-rumours-walkthrough.md

---

## Summary

Night Expeditions ships the customer list `locals` (= `regular` minus `cluelessTouristBuyer`, `touristJunkSouvenirBuyer`, `touristWeaponSouvenirBuyer`) in `ZohFramework/customer_lists.txt` and its story header says `"customers": { "include": ["locals"] }`. With a Zoh Framework that has customer lists, tourists are never rolled for NE's rumours (their daily small-talk turn stays free, e.g. for Mrs. Halloran's gossip); every other regular customer still passes rumours on. The rumour key tool and the in-game self-test check the exclusion.

**Scope:** NightExpeditions repo only: `ZohFramework/`, `NightExpeditions.csproj`, `workshop/publish.ps1`, `tools/rumour_keys.py`, `src/ZohStory.cs`, `src/SelfTest.cs`, docs.
**Estimated Changes:** 1 new data file, 7 edited files, 4 docs.

### Settled decisions (NE side)

| # | Decision | Why |
|---|---|---|
| N1 | Use a named list `locals` (`base: regular` + three `-id` lines), not `except` in the header. | The user's framing ("NE defines a list that inherits from regular customers but scratches off tourists"); the list is reusable and shows in ZF's dump with its base chain. |
| N2 | Header `customers` stays on the one `smalltalk:` line. | `tools/rumour_keys.py` reads that line as JSON and `src/SelfTest.cs` `HeaderAt` matches it by regex; both keep working. |
| N3 | No EF change; `/ef.rumour` and the entries are untouched. | The excluded customer never runs the entry. |
| N4 | Old Zoh Framework (no lists): one `smalltalk: unknown key "customers"` warning at load, tourists tell rumours as before; documented, not worked around. | ZF plan D9; a script-side id check is impossible (the entry cannot tell which customer speaks). |
| N5 | Self-test reads ZF's resolved set via `ZohFramework.StoryRegistry.SmallTalkCustomers` and `ZohFramework.CustomerRegistryLoader.Current.Ids`, in the existing `ZohStory` reflection form (literal type names, straight-line lookups); missing member → SKIP naming an older Zoh Framework. | Same access `ZohStory` already has (`SmallTalkOffers`, `uses`, `TalkPump`); no new capability. |

---

## Objective

### Problem / Gap / Need
Tourists (passing visitors) currently pass on NE's night-route rumours. They should not; every other regular still should; Mrs. Halloran's gossip (another story) must keep every regular, tourists included.

### Success Criteria
- [ ] C1 `ZohFramework/customer_lists.txt` defines `[locals]` with `base: regular` and removes exactly the three tourist ids.
- [ ] C2 `ZohFramework/main.zoh` header: `smalltalk: { "at": { "done_after_deal": 30, "dismiss_after_deal": 30 }, "customers": { "include": ["locals"] } };` with an updated header comment.
- [ ] C3 The build stages `ZohFramework/customer_lists.txt`; `workshop/publish.ps1` requires it.
- [ ] C4 `tools/rumour_keys.py` exits 0 on the pack and reports the customers; it exits 1 when the header names an unknown own list or a tourist is not excluded.
- [ ] C5 In-game self-test check 28 reports: the three tourists are outside the story's customers, and every other regular is inside (SKIP on a Zoh Framework without lists).
- [ ] C6 ef-sim over the pack still passes; pack JSON untouched.
- [ ] C7 Docs describe who passes rumours on.

### Out of Scope
- Any Zoh Framework / Expedition Framework / MrsHalloran file.
- Player-facing workshop description (optional human call).

---

## Context

### Current State
- `ZohFramework/main.zoh` header: `smalltalk: { "at": { "done_after_deal": 30, "dismiss_after_deal": 30 } };`, `uses: ["expedition_framework"]`, `required_verbs: ["ps.entry", "ef.rumour"]`; `::` comment block explains the `at` map and says rumour_keys.py and the self-test read it.
- `NightExpeditions.csproj` InstallMod copies `ZohFramework\*.zoh` only (`<Stories Include="ZohFramework\*.zoh" />`).
- `workshop/publish.ps1`: required staged files `'NightExpeditions.dll', 'manifest.xml', 'ExpeditionFramework/main.json', 'ZohFramework/main.zoh', 'Localization/en.csv'`; runs ef-sim and `python tools/rumour_keys.py`.
- `tools/rumour_keys.py` `small_talk(story)`: `json.loads` of the `smalltalk:` line, returns its `at`; `main()` prints `small talk in the story header: …`.
- `src/ZohStory.cs`: reflection into ZF (`SmallTalkOffer`, `Uses`, `Verbs`, `Talk`), each throwing when ZF is missing or changed.
- `src/SelfTest.cs` `CheckStory` (check 28): offer exists, `at` map equals header, uses/verbs, load line contains `"small talk " + Describe(offer)`, no warnings naming the mod.
- Mod id `night_expeditions` (`src/ModEntry.cs`), so ZF's full list name is `night_expeditions:locals`.
- The three ids are in ZF's `Data/regular_customers.txt` (StoreClientList section) and built by `StoreClientList.CreateCluelessTouristBuyer` / `CreateTouristJunkSouvenirBuyer` / `CreateTouristWeaponSouvenirBuyer` (game decompile).

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ZohFramework/customer_lists.txt` | new list file | `[locals]` |
| `ZohFramework/main.zoh` | story header | `customers` + comment |
| `NightExpeditions.csproj` | install target | copy `ZohFramework\*.txt` |
| `workshop/publish.ps1` | publish check | require the list file |
| `tools/rumour_keys.py` | offline check | read/check customers |
| `src/ZohStory.cs` | ZF reflection | `SmallTalkCustomers`, `RegularCustomers` |
| `src/SelfTest.cs` | check 28 | tourist exclusion |
| `docs/rumours.md`, `docs/self-tests.md`, `docs/testing.md`, `README.md` | docs | who talks; checks; file table |

### Dependencies
- **Requires:** 2611261916-customer-lists-and-smalltalk-filter-plan.md executed for the in-game effect and check C5 (offline steps do not need it).
- **Blocks:** nothing.

### Constraints
- Build only with `-p:InstallDir=<scratch>/…` and `-p:GameManaged=<game>/Probably Stolen_Data/Managed/` (relative default does not resolve from the worktree). Never touch the game's Mods folder.
- No new capability in `NightExpeditions.dll`; reflection only in `ZohStory`'s existing form.
- Leave untracked `art-reference/`, `workshop/screenshots/` alone.

### Assumptions
- A1 ZF exposes exactly `internal static IReadOnlyCollection<string> StoryRegistry.SmallTalkCustomers(string consumer)` (ZF plan D11) and `CustomerRegistryLoader.Current` (static property) with `Ids` (existing). Verify against the ZF branch before Step 4.
- A2 ZF's load line appends ` (customers: locals)` after the moments, so the existing load-line check stays valid.

### Impact Analysis
- **Direct:** files above.
- **Adjacent:** ZF logs `customer lists: night_expeditions:locals …` problems if the list is wrong; check 28's "no warning naming this mod" catches those.
- **Downstream:** none (ef-sim reads `ExpeditionFramework/*.json` and `sim.json` only).

---

## Implementation

### Step 1: List file and header

**Objective:** ship `locals` and point the story at it.
**Confidence:** High
**Depends on:** None
**Do-Projex:** Encouraged

**Files:** `ZohFramework/customer_lists.txt` (new), `ZohFramework/main.zoh`

**Changes:**

```text
# Customer lists of Night Expeditions, read by Zoh Framework. The story header's smalltalk "customers" names "locals".
# locals: the regular customers who live on the station. Tourists are passing through and have no word of the night
# routes, so they pass no rumour on; Zoh Framework then never rolls them for this story, and their talk of the day
# stays free for other stories.
[locals]
base: regular
-cluelessTouristBuyer
-touristJunkSouvenirBuyer
-touristWeaponSouvenirBuyer
```

```zoh
// Before:
smalltalk: { "at": { "done_after_deal": 30, "dismiss_after_deal": 30 } };
// After:
smalltalk: { "at": { "done_after_deal": 30, "dismiss_after_deal": 30 }, "customers": { "include": ["locals"] } };
```

Header `::` comment: add a paragraph — "customers" says who may pass a rumour on: `locals`, this mod's list in `ZohFramework/customer_lists.txt` (the regular customers without the three tourists). Zoh Framework leaves a tourist out of this story's roll, so the tourist may still talk for another story. A Zoh Framework without customer lists warns about the key and lets every regular talk. Keep the existing line that rumour_keys.py and the self-test read the header; extend it to the customers.

**Rationale:** N1, N2.

**Verification:** V1, V2.

**If this fails:** delete the new file, restore the header line.

---

### Step 2: Ship the file

**Objective:** stage `customer_lists.txt` with the mod.
**Confidence:** High
**Depends on:** Step 1
**Do-Projex:** Encouraged

**Files:** `NightExpeditions.csproj`, `workshop/publish.ps1`

**Changes:**

```xml
<!-- Before -->
<Stories Include="ZohFramework*.zoh" />
<!-- After -->
<Stories Include="ZohFramework*.zoh;ZohFramework*.txt" />
```

```powershell
# Before
foreach ($required in 'NightExpeditions.dll', 'manifest.xml', 'ExpeditionFramework/main.json', 'ZohFramework/main.zoh', 'Localization/en.csv') {
# After
foreach ($required in 'NightExpeditions.dll', 'manifest.xml', 'ExpeditionFramework/main.json', 'ZohFramework/main.zoh', 'ZohFramework/customer_lists.txt', 'Localization/en.csv') {
```

**Verification:** V3.

**If this fails:** revert both.

---

### Step 3: rumour_keys.py reads the customers

**Objective:** offline check of the filter and list.
**Confidence:** High
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:** `tools/rumour_keys.py`

**Changes:**
- `small_talk(story)` returns the whole setting map (callers take `["at"]`) or a new `customers(setting)` helper reads `setting.get("customers")`.
- New `TOURISTS = ["cluelessTouristBuyer", "touristJunkSouvenirBuyer", "touristWeaponSouvenirBuyer"]` and `list_sections(text)` parsing `ZohFramework/customer_lists.txt` (comments, `[name]`, `base:`, ids, `-id`; enough to read own lists).
- Checks appended to `wrong`: `customers` missing (the pack relies on it) → `ZohFramework/main.zoh: smalltalk has no "customers"; tourists would pass rumours on`; not a map / keys other than `include`/`except` / non-string entries → shape message; a bare include name that is not `regular`, not a section, and not `mod:list` → `… names "x", which is no list in ZohFramework/customer_lists.txt`; each tourist must be removed by an included own list (following `base:` within the file) or named in `except` → else `… a tourist can pass rumours on: <id>`.
- Print `small talk customers: locals (base regular, removes cluelessTouristBuyer, touristJunkSouvenirBuyer, touristWeaponSouvenirBuyer)` after the existing small-talk line; update the module docstring (one paragraph).

**Rationale:** the tool already guards the header; the tourist rule is content, so it belongs in NE's check, not in ZF.

**Verification:** V1, V2.

**If this fails:** revert the script.

---

### Step 4: In-game self-test

**Objective:** check 28 proves the exclusion on the running Zoh Framework.
**Confidence:** Medium (depends on ZF member names, A1)
**Depends on:** ZF plan executed; Step 1

**Files:** `src/ZohStory.cs`, `src/SelfTest.cs`

**Changes:**
- `ZohStory`:
  ```csharp
  /// <summary>The regular customers the consumer's small talk may reach, null when it offers none. Throws NotSupportedException on a Zoh Framework without customer lists.</summary>
  public static List<string> SmallTalkCustomers(string consumer)
  {
      MethodInfo get = Type.GetType("ZohFramework.StoryRegistry, ZohFramework", true).GetMethod("SmallTalkCustomers", Any);
      if (get == null) throw new NotSupportedException("this Zoh Framework has no customer lists");
      object set = get.Invoke(null, new object[] { consumer });
      return set == null ? null : Strings(set);
  }
  /// <summary>Zoh Framework's regular-customer list.</summary>
  public static List<string> RegularCustomers()
  {
      object current = Type.GetType("ZohFramework.CustomerRegistryLoader, ZohFramework", true).GetProperty("Current", Any).GetValue(null);
      return Strings(Type.GetType("ZohFramework.CustomerRegistry, ZohFramework", true).GetProperty("Ids", Any).GetValue(current));
  }
  ```
- `SelfTest.cs`: `private static readonly string[] Tourists = { "cluelessTouristBuyer", "touristJunkSouvenirBuyer", "touristWeaponSouvenirBuyer" };`; in `CheckStory` after the header check: `NotSupportedException` → `Skip("28", "tourists pass no rumour on", "Zoh Framework has no customer lists (older version): every regular customer tells rumours")`; else `Report("28", $"tourists pass no rumour on ({string.Join(", ", Tourists)} are outside the story's {n} customers) and every other regular customer may", …)` — pass when the set is non-null, holds no tourist, and equals `RegularCustomers()` minus the tourists; detail names the difference. Also extend the load-line report to require `" (customers: locals)"`.

**Rationale:** N5; equality with regular−tourists proves "every other regular still can".

**Verification:** V4, V5; J1.

**If this fails:** revert both files (self-test only).

---

### Step 5: Docs

**Objective:** current behaviour.
**Confidence:** High
**Depends on:** Steps 1–4
**Do-Projex:** Encouraged

**Files and changes:**
- `docs/rumours.md`: "How customer rumors work": tourists (the three ids) never pass a rumor on; other regulars do; a tourist may still talk for other stories. New subsection "Who passes rumors on (`customers`)": the header key, the `locals` list file, how to change it (add/remove `-id` lines; `include`/`except`), link to Zoh Framework's customer-list docs by name, and the older-Zoh-Framework behaviour (N4).
- `docs/self-tests.md` row 28: add "tourists outside the story's customers, every other regular inside (SKIP on a Zoh Framework without customer lists)".
- `docs/testing.md` rumour_keys section: it also checks the `customers` filter and the tourist exclusion.
- `README.md` file table: row `ZohFramework/customer_lists.txt` — "The customers who pass rumours on: regulars without tourists".

**Verification:** V6.

**If this fails:** revert docs.

---

## Verification Plan

Shell: bash from `<work-root>`. `GAME` = the game folder, `SCRATCH` = a folder under the session scratchpad, `GM="$GAME/Probably Stolen_Data/Managed/"`, `EFROOT` = the Expedition Framework repo-root checkout.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1, C2, C4 | `python tools/rumour_keys.py` | exit 0; stdout has `small talk customers: locals` and `small talk in the story header: done_after_deal 30%, dismiss_after_deal 30%` | broken header/list, lost at map |
| V2 | C4 | copy `tools/ ZohFramework/ ExpeditionFramework/ Localization/ src/SelfTest.cs` to `$SCRATCH/ne-neg/` (same layout), delete the `-touristJunkSouvenirBuyer` line there, run `python "$SCRATCH/ne-neg/tools/rumour_keys.py"`; then restore it and change `"locals"` to `"locales"` in the copy's header and run again | exit 1 both times, output names `touristJunkSouvenirBuyer` / `locales` | checks that pass when wrong |
| V3 | C3 | `dotnet build NightExpeditions.csproj -c Release --nologo "-p:GameManaged=$GM" "-p:InstallDir=$SCRATCH/install-ne/" && test -f "$SCRATCH/install-ne/ZohFramework/customer_lists.txt"` | exit 0 | file not shipped |
| V4 | C5 | V3 with `-p:SelfTests=true` and `InstallDir=$SCRATCH/install-ne-selftest/` | exit 0 | self-test compile errors |
| V5 | C5 | `ilspycmd "$SCRATCH/install-ne/NightExpeditions.dll" -t NightExpeditions.ZohStory | grep -cE 'System\.IO\.|System\.Threading|System\.Net'` | `0` | new capability |
| V6 | C7 | `grep -c 'customer_lists.txt' docs/rumours.md README.md` | each ≥ 1 | missing docs |
| V7 | C6 | `git diff --quiet feat/customer-registry -- ExpeditionFramework sim.json` | exit 0 | pack touched |
| V8 | C6 | `dotnet run -c Release --project "$EFROOT/tools/EfSim" -- run . --runs 4000` (as `workshop/publish.ps1`) | exit 0 | sim regression |
| V9 | hygiene | `git diff feat/customer-registry -- src tools | grep -nE '^\+.*(projex|[Ss]tep [0-9]|[0-9]{10}-)'` | no output | projex refs in code |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 In-game (human installs ZF + NE SELFTEST builds): check 28 PASS incl. the tourist line; ZF's "log regular-customer registry" shows `night_expeditions:locals <- regular` with 3 removed; "log state" shows `customers: locals (114 of 117 regular)` | C1, C2, C5 | needs the running game; agents may not install into Mods |
| J2 Scanner/caps review of `NightExpeditions.dll` (ilspycmd vs scratchpad `scanner.cs`/`caps.cs`): reflection only in `ZohStory`'s existing literal form, nothing new | C5 | rule application is a review |
| J3 Header comment and docs read clearly; Halloran's gossip unaffected is stated correctly | C2, C7 | prose |

### Acceptance Criteria Validation
| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1, V2, J1 | pass |
| C2 | V1, J1 | pass |
| C3 | V3 | pass |
| C4 | V1, V2 | pass |
| C5 | V4, V5, J1, J2 | pass |
| C6 | V7, V8 | pass |
| C7 | V6, J3 | pass |

---

## Rollback Plan

1. Abandon the execution branch (`projex-abandon --worktree`); `feat/customer-registry` keeps only this plan.
2. With the header unchanged no tourist filter exists; nothing else depends on this change.

---

## Notes

### Risks
- **Older Zoh Framework** at players: tourists still tell rumours, one warning per load (N4). Documented.
- **ZF member names** (A1) drift before execution: Step 4 SKIP path hides a rename as "older version". Mitigation: execute after the ZF plan and verify the names from its branch first.
- Check 28's "no warning naming this mod" fails on an older ZF (unknown key warning). Accepted: the self-test is run against a matching ZF.

### Split decision
No split — single scope (NE), 5 steps, under 500 lines.

### Open Questions
- [ ] None blocking. Human call (optional): mention "tourists don't pass rumours on" in `workshop/description.bbcode`.
