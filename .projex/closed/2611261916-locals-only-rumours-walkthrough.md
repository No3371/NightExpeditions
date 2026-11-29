# Walkthrough: Rumours told by locals only (tourists excluded)

> **Execution Date:** 2026-11-26
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; close by close-projex subagent)
> **Source Plan:** 2611261916-locals-only-rumours-plan.md
> **Parent:** 2611261916-locals-only-rumours-plan.md
> **Log:** 2611261916-locals-only-rumours-log.md
> **Audit:** 2611262100-locals-only-rumours-execution-audit.md (Verified, Accept with Conditions)
> **Related Projex:** 2611261916-customer-lists-and-smalltalk-filter-plan.md (ZohFramework, upstream; walkthrough 2611261916-customer-lists-and-smalltalk-filter-walkthrough.md) | 2611262029-customer-check-selftest-only-patch.md | 2611262111-locals-rumours-audit-minor-fixes-patch.md | 2611262217-selftest-scenepump-next-arguments-patch.md
> **Duration:** ~45 min execution (commits 19:35–20:16 +0800), follow-up patches to 22:19; landed on `master` 23:20 as merge `8c16b14`
> **Result:** Success (in-game J1 not yet run)

---

## Summary

NE ships customer list `locals` (= `regular` − `cluelessTouristBuyer`, `touristJunkSouvenirBuyer`, `touristWeaponSouvenirBuyer`) in `ZohFramework/customer_lists.txt`; story header `smalltalk` names `"customers": { "include": ["locals"] }`. With a Zoh Framework that has customer lists, tourists are never rolled for NE's rumours; every other regular still is. Build + publish ship the file; `tools/rumour_keys.py` and self-test check 28 guard the exclusion. Three follow-up patches on the same branch: customer lookups SELFTEST-only, audit minor fixes, `ScenePump.Next` argument fix + `tools/zoh_members.py`. All deterministic checks pass; J1 (in-game check 28) **not yet run** — the user is about to install self-test builds.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| C1 `[locals]` list = `base: regular` − 3 tourists | Complete | `ZohFramework/customer_lists.txt` |
| C2 header `customers: { include: [locals] }` + comment | Complete | `ZohFramework/main.zoh` |
| C3 build stages file, publish requires it | Complete | csproj `Stories` glob, `workshop/publish.ps1` |
| C4 `rumour_keys.py` reports customers, exits 1 on wrong list | Complete | negatives V2 + audit extras |
| C5 self-test check 28 tourist check | Complete (code) | compiles, logic audited; in-game run (J1) pending human |
| C6 ef-sim passes, pack JSON untouched | Complete | V7, V8 |
| C7 docs describe who passes rumours on | Complete | `docs/rumours.md` + 3 more |

---

## Execution Detail

Base: `feat/customer-registry` (`b5bee69`, = plan commit `a3eced8` + start commit on `master`'s `22b4814`). Execution ran in checkout mode inside the pre-existing worktree `.projexwt/customer-registry` (orchestrator decision). Branch `projex/2611261916-locals-only-rumours` landed on `master` by plain merge `8c16b14` (parents `22b4814`, `90ffc3f`), not by a close script.

### Step 1: List file and header — `b785875`

**Planned:** new `customer_lists.txt` `[locals]`, header `customers` key on the one `smalltalk:` line, header comment.
**Actual:** as planned; CRLF kept. Header parses as JSON with `at` + `customers`.
**Deviation:** None.
**Files:** `ZohFramework/customer_lists.txt` (Created, +9) | `ZohFramework/main.zoh` (Modified).
**Verification:** V1/V2 after Step 3.

### Step 2: Ship the file — `e90cc2a`

**Planned:** csproj `Stories` includes `*.txt`; publish requires the file.
**Actual:** `<Stories Include="ZohFramework\*.zoh;ZohFramework\*.txt" />`; `workshop/publish.ps1` required list + `'ZohFramework/customer_lists.txt'`.
**Deviation:** None.
**Verification:** V3 release build exit 0, 0 warnings; file staged.

### Step 3: `rumour_keys.py` reads the customers — `355032e`

**Planned:** read `customers`, follow `base:`, report, fail on unknown list / tourist not excluded.
**Actual:** `small_talk` returns whole map; `list_sections`, `own_list`, `holds`, `customers_mismatches`, `describe_customers`; third output line `small talk customers: …`.
**Deviation:** customer findings computed before summary line (count includes them); customers line printed only when clean.
**Verification:** V1 exit 0; V2 both negatives exit 1 naming `touristJunkSouvenirBuyer` / `locales`; extra: missing `customers` → 1, `except` form → 0.

### Step 4: In-game self-test — `f0ab51f`, `6c8787b`

**Planned:** `ZohStory.SmallTalkCustomers` / `RegularCustomers` via literal-type reflection; check 28 asserts set = regular − tourists, SKIP on older ZF; load line `(customers: locals)`.
**Actual:** as planned, `CheckCustomers()` helper called from `CheckStory`. Post-completion quality fix `6c8787b`: `RegularCustomers()` moved inside the try so a throwing ZF reports FAIL.
**Deviation:** local named `customers` (plan `set`); helper split; short SKIP/FAIL wording.
**Verification:** A1/A2 member names checked against ZF branch `6a9f7b3`; V4 SELFTEST build 0 warnings; V5 0 IO/Threading/Net refs. J1 not run.

### Step 5: Docs — `a26f719`

**Actual:** `docs/rumours.md` (tourist bullet, "Who passes rumors on (`customers`)" subsection), `docs/self-tests.md` row 28, `docs/testing.md` third output line, `README.md` file-table row.
**Verification:** V6 1/1.

### Completion + follow-ups

- `4200c97` complete: V1–V9 ✓, J2 scanner/caps review ✓, J3 ✓.
- `7a09373` (+ doc `fe41e06`, patch 2611262029-customer-check-selftest-only-patch.md): customer lookups compile into SELFTEST builds only; release reflection set == master; older-ZF path SKIPs warning line + reads load line without suffix.
- `4973a8c` audit: Verified; m1, m2 Minor.
- `54923a7` (+ `db58148`, patch 2611262111-locals-rumours-audit-minor-fixes-patch.md): m1 doc names all three tourist-list places; m2 `rumour_keys.py` reads bare names as ids and resolves `except` lists as ZF does.
- `a959fdb` (+ `90ffc3f`, patch 2611262217-selftest-scenepump-next-arguments-patch.md): `ScenePump.Next` invoked with both args (was `TargetParameterCountException`); new `tools/zoh_members.py` offline reflection-member check.

---

## Complete Change Log

> **Derived from:** `git diff --stat feat/customer-registry..projex/2611261916-locals-only-rumours` — 19 files, +1165 / −23.

### Files Created
| File | Purpose | Lines | In Plan? |
|---|---|---|---|
| `ZohFramework/customer_lists.txt` | `[locals]` list | 9 | Yes |
| `tools/zoh_members.py` | offline check of `ZohStory` reflection vs ZF source | 328 | No (scenepump patch) |

### Files Modified
| File | Changes | In Plan? |
|---|---|---|
| `ZohFramework/main.zoh` | header `customers` + comment (+9/−) | Yes |
| `NightExpeditions.csproj` | `Stories` glob adds `*.txt` | Yes |
| `workshop/publish.ps1` | required staged file | Yes |
| `tools/rumour_keys.py` | customers check (+120) | Yes (+ m2 patch) |
| `src/SelfTest.cs` | `CheckCustomers`, load-line suffix, SELFTEST-only lookups (+83) | Yes (+ 2 patches) |
| `src/ZohStory.cs` | `SmallTalkCustomers`, `RegularCustomers`, `ScenePump.Next` args (+33) | Yes (+ 2 patches) |
| `docs/rumours.md` | who passes rumours on (+45) | Yes (+ m1 patch) |
| `docs/self-tests.md` | row 28 | Yes |
| `docs/testing.md` | rumour_keys output, zoh_members.py (+26) | Yes (+ scenepump patch) |
| `README.md` | file table rows | Yes (+ scenepump patch) |
| `docs/README.md` | index row | No (scenepump patch) |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 | V1, V2; audit ZF `CustomerLists.Build`+`Resolve` on real files | Pass | `regular 117 eligible 114 equals regular-minus-tourists: True` (audit) |
| C2 | V1; audit parse by ZF branch and ZF master | Pass | branch: no warnings, ` (customers: locals)`; master: one `unknown key "customers"` warning |
| C3 | V3; audit git-archive release build | Pass | `ZohFramework/customer_lists.txt` staged, byte-identical |
| C4 | V1, V2 + audit negatives | Pass | exit 0 on pack; dropped tourist / `locales` / missing file / partial `except` → exit 1 |
| C5 | V4, V5, J2; **J1 pending** | Pass (deterministic) / J1 not run | SELFTEST build 0 warnings; ScanCheck `HARD FLAGS: 0`, `CAPABILITIES: none` on master/release/SELFTEST |
| C6 | V7, V8 | Pass | `git diff --quiet` exit 0; `ef-sim night_expeditions: all checks passed` |
| C7 | V6, J3 | Pass | `customer_lists.txt` 1/1 in `docs/rumours.md` / `README.md` |

**Overall:** 7/7 deterministic criteria pass. Open: **J1** — in-game run of self-test check 28 (ZF + NE SELFTEST builds installed by the human): expect check 28 PASS incl. tourist line, ZF "log regular-customer registry" `night_expeditions:locals <- regular` (+0 −3), "log state" `customers: locals (114 of 117 regular)`. Not yet run; the user is about to install self-test builds.

---

## Deviations from Plan

1. **Worktree:** plan said `Worktree: Yes` (new worktree); execution used pre-existing `.projexwt/customer-registry` in checkout mode, start commit landed on `feat/customer-registry` (orchestrator).
2. **Landing:** branch merged into `master` by plain merge `8c16b14` before this close, not via `projex-*-close`; recorded base `feat/customer-registry` is itself contained in `master`. Close = docs only + removal of worktree `.projexwt/customer-registry`; branches `projex/2611261916-locals-only-rumours` (`90ffc3f`) and `feat/customer-registry` (`b5bee69`) left for the user to delete (a git-safety hook blocks agent branch deletion).
3. **V8:** prebuilt `ef-sim.dll` run directly instead of `dotnet run --project` (no build inside EF repo).
4. **Start commit amended once** (same content) to add `Co-Authored-By`.
5. Step-level naming/helper deviations listed under Steps 3–4.

---

## Issues Encountered

1. **Context hook replaces large reads** — `edit()` could not edit `src/SelfTest.cs`; a chunked reader trimmed whitespace and merged two log headings (repaired in `355032e`). Resolution: base64 chunked reads, in-memory edits, CRLF checked. Low.
2. **Release DLL carried new reflection** — found after completion; fixed by 2611262029-customer-check-selftest-only-patch.md. Low.
3. **`ScenePump.Next` arity** — `MethodInfo.Invoke` fills no optional arg → `TargetParameterCountException` in simulated days; fixed by 2611262217-selftest-scenepump-next-arguments-patch.md, guarded by `tools/zoh_members.py`. Medium (self-test only).
4. **Close precheck** — `close-precheck.sh` returns `ERROR=execution log from plan is missing or inaccessible` (path handling); close checks done manually (below).

---

## Key Insights

**Rationale promoted:** `docs/rumours.md` (who passes rumours on, three places listing tourists, older-ZF behaviour); `docs/testing.md` (rumour_keys customers check, zoh_members.py).

### Lessons Learned
1. **Cross-repo reflection drifts silently** — NE reaches ZF internals by literal names; an arity change broke only at runtime. `tools/zoh_members.py` now checks offline; run it after any ZF change.
2. **Self-test code is in the release DLL** — `SelfTest`/`ZohStory` have no `#if`; only registration is gated. New reflection must be `#if SELFTEST` itself.

### Gotchas / Pitfalls
- Tourist ids live in three places (`customer_lists.txt`, `rumour_keys.TOURISTS`, `SelfTest.Tourists`); change together or check 28 fails.
- Older published ZF warns `smalltalk: unknown key "customers"` and lets tourists talk; ship NE with/after the ZF customer-lists build.

---

## Recommendations

### Immediate Follow-ups
- [ ] J1: install ZF + NE SELFTEST builds, run check 28, read the registry dump and "log state" (pending human).
- [ ] Release order: ZF with customer lists first (audit condition 2 — ZF side now on Zoh `master` via `b990010`).

### Future Considerations
- Compile all self-test code out of the release DLL (open recommendation of 2611262029-customer-check-selftest-only-patch.md).
- Optional: `workshop/description.bbcode` line "tourists don't pass rumours on" (human call).

---

## Related Projex Updates

| Document | Update |
|---|---|
| 2611261916-locals-only-rumours-plan.md | Complete; Walkthrough + Log linked; → `closed/` |
| 2611261916-locals-only-rumours-log.md | Complete; → `closed/` |
| 2611262100-locals-only-rumours-execution-audit.md | Complete; → `closed/` (resolved by this close; J1 condition carried here) |
| 3 patch docs | born closed, already in `closed/` |
| 2611261916-customer-lists-and-smalltalk-filter-plan.md (ZohFramework) | closed in its own repo the same day |

---

## Appendix

### Close checks (manual; precheck script unusable)
- `git merge-base --is-ancestor projex/2611261916-locals-only-rumours master` ✓; `git log master..projex/2611261916-locals-only-rumours` empty.
- `git log master..feat/customer-registry` empty (base branch fully in `master`).
- Worktree `.projexwt/customer-registry`: `git status --porcelain --ignored=matching` empty.
- Plan/log/audit identical on branch and `master`.

### References
Step commits `b785875` `e90cc2a` `355032e` `f0ab51f` `a26f719` `4200c97` `6c8787b`; patches `7a09373` `54923a7` `a959fdb`; audit `4973a8c`; merge `8c16b14`.
