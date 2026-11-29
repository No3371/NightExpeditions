# Audit: locals-only-rumours execution (+ customer-check-selftest-only patch)

> **Status:** Complete
> **Author:** Claude Opus 5.5 (audit-projex subagent)
> **Parent:** 2611261916-locals-only-rumours-log.md
> **Related Projex:** 2611261916-locals-only-rumours-plan.md | 2611261916-locals-only-rumours-log.md | 2611262029-customer-check-selftest-only-patch.md | 2611261916-customer-lists-and-smalltalk-filter-plan.md (ZohFramework) | 2611262111-locals-rumours-audit-minor-fixes-patch.md (fixes m1, m2)
> **Walkthrough:** 2611261916-locals-only-rumours-walkthrough.md (plan closed 2026-11-29; J1 still open, carried there)
> **Audit Date:** 2026-11-26 | **Auditor:** Claude Opus 5.5 | **Work Period:** 2026-11-26 19:33–20:40
> **Subject:** branch `projex/2611261916-locals-only-rumours` (head `fe41e06`) vs base `feat/customer-registry` (`b5bee69`), NE worktree `.projexwt/customer-registry`

---

## Audit Summary

**Claim:** NE ships list `locals` (= `regular` − `cluelessTouristBuyer`, `touristJunkSouvenirBuyer`, `touristWeaponSouvenirBuyer`) in `ZohFramework/customer_lists.txt`; story header `smalltalk` names `"customers": { "include": ["locals"] }`; build + publish ship the file; `rumour_keys.py` and self-test check 28 guard the exclusion; release DLL gains no reflection/capability; EF, pack JSON and Mrs. Halloran untouched.

**Verdict:** Verified

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. Docs tell modders to add `-<id>` lines / drop tourist lines, but `SelfTest.CheckCustomers` asserts equality with regular − hard-coded `Tourists`, so following that advice fails check 28 (Minor). **[FIXED — 2611262111-locals-rumours-audit-minor-fixes-patch.md]**
2. `rumour_keys.py` `customers_mismatches` is stricter than ZF: a bare regular id in `include`, or a list name in `except`, is reported wrong although ZF accepts it (Minor, conservative). **[FIXED — 2611262111-locals-rumours-audit-minor-fixes-patch.md]**
3. In-game run (J1) still outstanding: needs a human install of ZF + NE SELFTEST builds (condition).

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|---|---|---|---|
| C1 `[locals]` = `base: regular` − exactly 3 tourists | `ZohFramework/customer_lists.txt`; ZF `Data/regular_customers.txt` (117 ids, all 3 present); game decompile `StoreClientList.CreateCluelessTouristBuyer` / `CreateTouristJunkSouvenirBuyer` / `CreateTouristWeaponSouvenirBuyer` set those identifiers | ✓ | Scratch run of ZF branch `CustomerLists.Build`+`Resolve` on the real files (.NET core and game Mono): `regular 117 eligible 114 equals regular-minus-tourists: True`, chain `regular`, 3 removed, 0 absent, no problems |
| C2 header line + comment | `ZohFramework/main.zoh` | ✓ | Parsed by ZF branch `StoryHeaderInfo.Read`: no warnings, load-line suffix ` (customers: locals)`. Parsed by ZF master: `at` intact, one warning `smalltalk: unknown key "customers"; only "at" is read` (matches docs + `SelfTest.UnknownCustomersKey`) |
| C3 build stages file, publish requires it | `NightExpeditions.csproj` `Stories` item; `workshop/publish.ps1` required list | ✓ | Independent release build (git-archive copy → scratch InstallDir): `ZohFramework/customer_lists.txt` staged, byte-identical |
| C4 rumour_keys.py | ran on worktree: exit 0, third line `small talk customers: locals (base regular, removes …)` | ✓ | Negatives (scratch copies): dropped tourist line → 1; `locales` → 1; missing list file → 1; `except` only two tourists → 1; tourist turned into add line → 1; `night_expeditions:locals` → 0. Stricter than ZF on bare ids (Finding m2) |
| C5 self-test check 28 | `SelfTest.CheckCustomers`, `ZohStory.SmallTalkCustomers` / `RegularCustomers` (SELFTEST only) | ⚠ | Compiles (SELFTEST build 0 warnings); logic reviewed against ZF `StoryRegistry.SmallTalkCustomers` and resolve timing (`ModEntry.OnEnable` / `OnModAssetsLoaded` resolve right after register). In-game J1 not run |
| C6 ef-sim passes, pack untouched | `git diff --quiet feat/customer-registry HEAD -- ExpeditionFramework sim.json` exit 0; re-ran prebuilt `ef-sim.dll run <scratch copy> --runs 4000` exit 0 | ✓ | See Testing Validation for adequacy |
| C7 docs | `docs/rumours.md`, `docs/self-tests.md`, `docs/testing.md`, `README.md` | ✓ | Anchor `testing.md#customer-rumor-key-check-toolsrumour_keyspy` resolves; ZF doc title "Regular customers and customer lists" matches |
| Release DLL gains no reflection (patch) | ilspycmd of master / branch release / branch SELFTEST builds | ✓ | Reflection literal tallies release == master (12 `Type.GetType`, same members). Only new release content: string consts `CustomerList`, `UnknownCustomersKey`, `Tourists`, local `customerLists` |
| No capability | ZF `tests/ScanCheck` (game's own scanner, offline) on all three installs | ✓ | master / release / SELFTEST: `HARD FLAGS: 0`, `CAPABILITIES: none` |
| Mrs. Halloran untouched | MrsHalloran repo: no NE-related change; header `smalltalk: { "at": { "done_after_deal": 10 } };` (no filter) | ✓ | ZF `SmallTalk.For` keeps filter-less offers for every customer → tourists still reach her |
| EF untouched | NE diff touches no EF repo; EF main checkout clean on `main` | ✓ | — |

---

## Objective Verification

### Locals list correctness
**Evidence:** regular registry parse (117 unique, no removals), game decompile grep.
- Game ids containing "tourist": `cluelessTouristBuyer`, `touristJunkSouvenirBuyer`, `touristWeaponSouvenirBuyer`, `foodieTourist`, `foodieTouristReturning`. The last two are not regular customers → ZF never reaches them (filter narrows only); excluding them is unnecessary.
- The three removed are the cruise-ship visitors (`eventSourceId = "cruiseShipDocked"` path) and `upperLevelPool`'s clueless tourist. `upperLowerVisitor` / `upperLowerVisitorLuxury` are `FACTION_UPPER_LEVEL` visitors from the upper levels, not tourists; kept, as the human named exactly three.
**Verification:** ✓ Verified

### Header on old and new ZF
**Evidence:** scratch netstandard2.1 checker compiled against git-archive copies of ZF `master` and the ZF execution branch `src/Core` + vendor runtime, run through ZF's `tests/MonoHost` in `core` and `mono` modes.
- New ZF: `smalltalk null? False`, `at: done_after_deal 30%, dismiss_after_deal 30%`, `(customers: locals)`, no warnings.
- ZF master (= published): same `at`, one `unknown key "customers"` warning, small talk stays on → every regular incl. tourists talks (as docs state).
- ZF builds before `3dcc56f` (2026-11-25) ignore unknown smalltalk keys silently; self-test still copes (no warning → warning line PASS; tourist check SKIP).
**Verification:** ✓ Verified

### Shipping
**Evidence:** release build install tree; `publish.ps1` builds with `-p:SelfTests=false` into `content/` then checks required files.
**Verification:** ✓ Verified

### Self-test (check 28)
**Evidence:** SELFTEST decompile contains `SelfTest.Register`, `CheckCustomers`, `SmallTalkCustomers`, `RegularCustomers` (7 hits); release has 0.
- Older-ZF path: tourist SKIP, load line checked without suffix, warning line SKIP only when every warning is the unknown-key one.
- New-ZF path: PASS needs set ∩ tourists = ∅ and set = live regular − tourists.
**Verification:** ⚠ Partial — J1 (in-game) outstanding by design.

---

## Code/Implementation Inspection

### `tools/rumour_keys.py`
**Actual:** `list_sections`, `own_list`, `holds`, `customers_mismatches`, `describe_customers`; summary count includes customer findings. `holds` checks removes before adds and follows `base:` with cycle guard — matches ZF `CustomerLists.Resolve` (adds then removes, so remove wins; unknown/cyclic base starts empty). Quality: High.
**Issues:** bare regular id in `include` reported as "no list" although ZF `CustomerLists.Entry` accepts ids; `except` naming a list (not an id) never counts as removing a tourist. Both fail safe (false failure, never false pass) — Low.

### `src/SelfTest.cs` / `src/ZohStory.cs`
**Actual:** lookups and `CheckCustomers` under `#if SELFTEST` with a rationale comment naming the rejected alternative; `customerLists` defaults true. Quality: High.
**Issues:** equality expectation hard-codes the three tourists; diverges from the "how to change it" doc advice — Low (Finding m1).
**Undocumented:** none beyond log Deviations.

### `NightExpeditions.csproj`, `workshop/publish.ps1`
**Actual:** `ZohFramework\*.txt` added to `Stories`; required-file list gains `ZohFramework/customer_lists.txt`. The wildcard would also ship a future `ZohFramework/regular_customers.txt` — correct for ZF's loader (`CustomerRegistryLoader.ModFile`). Quality: High.

---

## Testing Validation

**Execution (this audit):** rumour_keys.py 0 + 7 negative variants ✓ | release / master / SELFTEST builds 0 warnings ✓ | ScanCheck ×3 ✓ | ilspycmd tallies ✓ | ZF header+list resolution on .NET + Mono, old + new ZF ✓ | ef-sim 4000 runs exit 0 ✓.

**ef-sim adequacy:** adequate. Prebuilt `ExpeditionFramework/tools/EfSim/bin/Release/net8.0/ef-sim.dll` (2026-11-26 06:31) is newer than the last EF `main` commit touching `tools/EfSim`, `src/Core` or `api` (`4bb6017`, 2026-11-26 00:03); EF main checkout clean → equivalent to `dotnet run --project`. EfSim sources do not reference `ZohFramework`/`main.zoh`, and V7 shows `ExpeditionFramework/` + `sim.json` unchanged, so ef-sim's verdict is invariant under this change; it is a regression formality, V7 is the real guard.

**Missing:** J1 in-game (needs human). No automated test exercises `SelfTest.CheckCustomers` outside the game (consistent with repo practice).

---

## Documentation Audit

**Accuracy:** Yes — exact old-ZF warning text verified; "a list only narrows" matches `CustomerLists.Resolve` (`IntersectWith(regular.Ids)`); "a customer left out keeps their one talk of the day for other stories" matches `SmallTalk.For`.
**Gaps:** `docs/rumours.md` "Who passes rumors on" change advice omits that check 28 then fails (m1). `README.md` "self-tests compile only with `-p:SelfTests=true`" is true of the buttons only; pre-existing, noted in the patch doc.

---

## Source Hygiene

**Scope:** Diff only (`feat/customer-registry..fe41e06`, `.projex/` excluded)

| Rule | Location (symbol) | Quote | Severity |
|---|---|---|---|
| 1–5 | — | no projex ids, labels, `file:ln`, step banners or bare reassurance in added lines (grep + read) | — |

**Rule 6 gaps:** none — `#if SELFTEST` in `ZohStory` names the rejected alternative; `customerLists` default and `UnknownCustomersKey` are explained; `CheckCustomers` says why the expected set is live registry − tourists rather than a count.
**Rule 6 vacuity:** none found.
**Rationale promotion:** no walkthrough yet (close pending). Load-bearing rationale (why a named list, older-ZF behaviour) is in `docs/rumours.md` and the `main.zoh` header comment — supported by diff.

**Commit composition** (informational): 9 commits checked — code commits carry `Projex:` trailer 7/7 (`b785875`, `e90cc2a`, `355032e`, `f0ab51f`, `a26f719`, `6c8787b`, `7a09373`); doc-only `4200c97`, `fe41e06` exempt; patch commit `7a09373` typed `fix(selftest)` ✓; all carry `Co-Authored-By: Claude Opus 5.5`. Step 4 fix commit `6c8787b` lands after the "complete" commit (recorded in log Completion) — informational.
**Violations:** None.
**Trailer survival on `feat/customer-registry`:** 6/30 — OK (only projex-driven code commits carry it).

---

## Gap Analysis

### Promised But Not Delivered
| Promise | Status | Impact |
|---|---|---|
| J1 in-game check 28 PASS + ZF dumps | Pending human | Medium (only live proof of the filter in game) |

### Undocumented Issues
| Issue | Severity | Affects |
|---|---|---|
| Doc's change advice vs check-28 equality (m1) — fixed | Low | modders editing `[locals]` |
| rumour_keys stricter than ZF (m2) — fixed | Low | header authors using ids / except lists |

### Unhandled Edge Cases
- Another mod adds a regular customer: expected set follows the live registry → PASS (handled).
- A future ZF build that resolves offers lazily: `SmallTalkCustomers` returns empty → check 28 FAILs loudly, not silently (acceptable).

---

## Open Findings

- **Impact on Mrs. Halloran:** her files are untouched and filter-less; for tourists NE's offer now drops out of the roll (`SmallTalk.For`), so a tourist's daily turn is never taken by NE and her tourist-gossip rate can rise slightly. Designed ZF behaviour and matches the human's "tourists may still gossip about her".
- **Pre-existing:** release DLL carries master's self-test reflection into ZF (`ZohStory`, `SelfTest`) as unreachable code; scanner reports no capability either way. Patch doc's recommendation (compile all self-test code out of release) stays open, outside this scope.

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
- None.

### Minor (Nice to Fix)
- **m1 Change advice vs check 28** — `docs/rumours.md` § "Who passes rumors on" says add `-<id>` / delete tourist lines; `SelfTest.CheckCustomers` compares with live regular − `SelfTest.Tourists`, so either edit FAILs check 28 ("regular customers left out" / "tourists inside"). Tourist ids live in three places (`customer_lists.txt`, `rumour_keys.TOURISTS`, `SelfTest.Tourists`). → add one doc sentence that `SelfTest.Tourists` / `rumour_keys.TOURISTS` change with the list, or accept. **[FIXED]** `docs/rumours.md` change bullet now names all three places and says check 28 expects exactly regular − those (2611262111-locals-rumours-audit-minor-fixes-patch.md).
- **m2 rumour_keys stricter than ZF** — `customers_mismatches` rejects a bare regular id in `include` and ignores list names in `except`. Fails safe. → accept, or let a bare name that is a known id pass. **[FIXED]** bare non-list names read as ids (labelled `(customer id)` in the third line), `except` entries resolved through own lists; other mods' lists stay unknown (include: holds, except: removes none) (2611262111-locals-rumours-audit-minor-fixes-patch.md).
- **m3 README self-test wording** (pre-existing) → handled by the patch doc's open recommendation.

### Positive
- Follow-up patch moved the new reflection out of the shipped DLL: release reflection set identical to master, verified by decompile and by the game's scanner.
- Older-ZF path of check 28 degrades to SKIP precisely (only the unknown-key warning is set aside).
- `rumour_keys.py` mirrors ZF list semantics (remove-wins, base chain, cycles) and fails safe.

---

## Recommendations

**Immediate:** human J1: install ZF + NE SELFTEST builds, run check 28, confirm "log regular-customer registry" shows `night_expeditions:locals <- regular` (+0 −3) and "log state" `customers: locals (114 of 117 regular)`.
**Future:** ~~m1 doc sentence~~ (done); compile self-test code out of release (patch doc).
**Process:** none.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Conditions:**
- [ ] J1 in-game run by a human (ZF branch + NE SELFTEST build).
- [ ] Land after (or together with) the ZF customer-lists execution; with the published ZF the header only warns and tourists still talk.

**Sign-off:** Yes — every deterministic claim reproduced independently; no capability or shipped-reflection change; EF and Mrs. Halloran untouched.

### Audit reproduction (scratch only)
Builds from `git archive` copies into `<scratchpad>/ne-audit/` (`-p:GameManaged=<game>/Probably Stolen_Data/Managed/`, `-p:InstallDir=<scratchpad>/ne-audit/inst-{rel,master,st}/`); ZF `tests/ScanCheck` + `tests/MonoHost` built from a ZF archive copy in scratch; nothing built inside any repo.
