# Patch: Customer check compiled into self-test builds only

> **Status:** Complete
> **Author:** Claude Opus 5.5 (patch subagent)
> **Parent:** 2611261916-locals-only-rumours-log.md
> **Related Projex:** 2611261916-locals-only-rumours-plan.md | 2611261916-locals-only-rumours-log.md
> **Directive:** Release DLL (what `workshop/publish.ps1` ships) must gain no new reflection into Zoh Framework from the tourist check; check 28's "no warning" line should skip, not fail, on a Zoh Framework without customer lists.
> **Source Plan:** Direct (follow-up to 2611261916-locals-only-rumours-log.md scanner findings)
> **Result:** Success

---

## Summary

Execution added `ZohStory.SmallTalkCustomers` / `ZohStory.RegularCustomers` (reflection: `StoryRegistry.SmallTalkCustomers`, `CustomerRegistryLoader.Current`, `CustomerRegistry.Ids`) and `SelfTest.CheckCustomers`. `SelfTest.cs`/`ZohStory.cs` have no `#if`, so release carried them as unreachable code. Now under `#if SELFTEST` → release reflection set == master release. Older-ZF path of check 28 made consistent: tourist check SKIP (as before), load line checked without `(customers: locals)`, warning line SKIP when its only warning is ZF's `unknown key "customers"`.

---

## Changes

### Customer lookups

**File:** `src/ZohStory.cs` — Modified
- `SmallTalkCustomers` + `RegularCustomers` wrapped in `#if SELFTEST` with rationale comment (rejected alternative: compiled into every build → shipped DLL gains customer-registry reflection it never runs).

### Check 28

**File:** `src/SelfTest.cs` — Modified
- `CheckCustomers` under `#if SELFTEST`, now `bool`: false only on `NotSupportedException` (ZF without customer lists); call site `customerLists = CheckCustomers();` under `#if SELFTEST`; local `customerLists` defaults true (release: self-test never runs; registration already `#if SELFTEST`).
- Load line: expects `" (customers: locals)"` only when `customerLists`.
- Warning line: new const `UnknownCustomersKey`; when `!customerLists` that warning is set aside; if it was the only one → `Skip`, other warnings still FAIL.
- `Tourists` / `CustomerList` left unconditional (plain strings, no warnings in release).

### Docs

**File:** `docs/self-tests.md` — Modified: row 28 parenthetical states the older-ZF behaviour (tourist SKIP, load line without suffix, warning SKIP).

---

## Verification

**Method:** builds into scratchpad (`-p:GameManaged=<game>/Probably Stolen_Data/Managed/`, `-p:InstallDir=<scratchpad>/nepatch/install-*/`), `--no-incremental`; master release from `git archive master` into scratchpad; `ilspycmd` decompile; grep of `Type.GetType(...)` and `Get{Method|Property|Field|...}("...")` literals.

**Result:**
```
release build (-c Release)        exit 0, 0 warnings
SELFTEST build (-p:SelfTests=true) exit 0, 0 warnings
reflection literals release minus master: []   master minus release: []   (24 / 24)
reflection literals SELFTEST minus master: GetMethod("SmallTalkCustomers") | GetProperty("Current") | GetProperty("Ids")
  | Type.GetType("ZohFramework.CustomerRegistry, ZohFramework") | Type.GetType("ZohFramework.CustomerRegistryLoader, ZohFramework")
counts master/release/SELFTEST: ZohFramework. 12/12/15 | Type.GetType 12/12/15 | .Invoke( 3/3/4 | BindingFlags 13/13/16
CheckCustomers 0/0/2 | SmallTalkCustomers 0/0/3 | RegularCustomers 0/0/2 | SelfTest.Register 0/0/1
System.IO|Threading|Net|DllImport|Process|Activator|Reflection.Emit: 0/0/0
```
Release also gains the plain string `unknown key "customers"` (`UnknownCustomersKey`, not a lookup). In-game run of the older-ZF path not possible here (needs a human install).

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611261916-locals-only-rumours-log.md | Parent (scanner finding, older-ZF note) | none — log stays a record; this patch answers its findings |
| 2611261916-locals-only-rumours-plan.md | Plan of the execution | none |

---

## Notes

- Recommendation (not done): the clean fix is compiling all self-test code out of release builds (`SelfTest.cs`, `ZohStory.cs`, `LoadLog.cs` under `SELFTEST` or a csproj `Compile Remove` when `SelfTests` != true). Release then carries none of the pre-existing master self-test reflection into Zoh Framework either. Left out: touches reflection already shipped on master.
- `README.md` already says the self-tests "compile only with `-p:SelfTests=true`" — true of the buttons only until the recommendation lands.
- Build output (`bin/`, `obj/`) removed from the worktree; scratch kept under the scratchpad `nepatch/`.
