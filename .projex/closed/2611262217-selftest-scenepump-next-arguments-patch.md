# Patch: self-test passes both of ScenePump.Next's arguments

> **Status:** Complete
> **Author:** Claude Opus 5.5 (patch-projex subagent)
> **Parent:** 2611262100-locals-only-rumours-execution-audit.md
> **Related Projex:** 2611262100-locals-only-rumours-execution-audit.md | 2611262029-customer-check-selftest-only-patch.md | 2611261916-customer-lists-and-smalltalk-filter-plan.md (ZohFramework)
> **Directive:** In-game run of the SELFTEST builds: "[Self-test] FAIL  --  simulated days: TargetParameterCountException: Number of parameters specified does not match the expected number." Find the cause and fix it on this branch with the release build's reflection unchanged from master; say whether it is a regression; add an offline check for drift between what the self-test reflects on and Zoh Framework.
> **Source Plan:** Direct (in-game report)
> **Result:** Success

---

## Summary

`ZohStory.Talk` steps a scene with `next.Invoke(pump, new object[] { null })`, written for `ScenePump.Next(ZohValue answer = null)`. Zoh Framework commit `b42740a` ("feat(scene): play /call fully and pause the scene for /sleep", 2026-11-24, merged to ZF master in `54465c6`) made it `Next(ZohValue answer = null, double sleptMs = 0)`. `MethodInfo.Invoke` fills in no optional parameter, so the one-element array throws `TargetParameterCountException` on the first talk of the first simulated day, which `CheckDays` reports as "simulated days".

**Not a regression of either branch.** The ZF customer-lists branch does not touch `ScenePump.Next` (same signature as ZF master), and no NE commit on this branch touches the call (it dates from `c5bfd03`, 2026-11-18, on NE master). NE master's self-test fails the same way against every ZF master since `54465c6`; it last matched at `b42740a`'s parent `adcbe09` (`Next(ZohValue answer = null)`). Checks 28/29 ran before the simulated days, so they passed.

Fix: pass both arguments, with the defaults (`null, 0d`). The member lookups (literals) are untouched, so the release DLL's reflection is the same as master's; only the argument array differs. Added `tools/zoh_members.py`, an offline check that reads `src/ZohStory.cs` and Zoh Framework's `src/` as text and fails on a missing type or member, a wrong member kind, an overloaded method, or an `Invoke`/`DynamicInvoke` argument count that differs from the declaration.

---

## Changes

### Self-test call

**File:** `src/ZohStory.cs`
**Change Type:** Modified
**What Changed:**
- `Talk`: `next.Invoke(pump, new object[] { null })` → `new object[] { null, 0d }`, with a comment saying why both are passed and pointing at the offline check.

**Why:** `Invoke` needs every parameter, optional ones included. Passing the two values a plain `Next()` gets keeps the behaviour; reading the arity at run time (`GetParameters`, `Type.Missing`) would add reflection to the release DLL, which the constraints rule out, so the arity is fixed in source and checked offline.

### Offline drift check

**File:** `tools/zoh_members.py`
**Change Type:** Created
**What Changed:**
- Parses Zoh Framework's `src/**/*.cs` (comments, literals and preprocessor lines removed; nested blocks collapsed) into types (`Namespace.Outer+Inner`) with their own fields, properties and methods (parameter lists).
- Parses every `Type.GetType("…, ZohFramework").Get{Method|Field|Property}("…")` in `src/ZohStory.cs` (`#if SELFTEST` lookups included), follows the variable it is stored in to each `.Invoke(target, null | new object[] {…} | new object[N])` and, for `(Delegate)x.Invoke(…)`, to each `.DynamicInvoke(…)` against the method's `Func<…>`/`Action<…>` return type.
- A method lookup that ZohStory tests for null and answers with `NotSupportedException` (`SmallTalkCustomers`) is a note when absent, not a problem.
- Exit 1 with problems listed; exit 2 when the folder has no `src/`. Default folder `../ZohFramework`, or the argument.

**Why:** the self-test is the only place these lookups run, and only in the game; the check moves that failure to before a build.

### Docs

**Files:** `docs/testing.md`, `README.md`, `docs/README.md`
**Change Type:** Modified
**What Changed:** `docs/testing.md` gains a "Zoh Framework member check" section; the two doc tables list `zoh_members.py` beside `matched.py` and `rumour_keys.py`.

---

## Verification

**Method:** `git grep` of `ScenePump.Next` on ZF master, the ZF branch and `b42740a`'s parent; NE master's `ZohStory.cs` read at `master`. Builds into the scratchpad (`-p:GameManaged=<game>/Probably Stolen_Data/Managed/`, `-p:InstallDir=<scratchpad>/ne-sleptms/install-{master,release,selftest}/`, `--no-incremental`; master from `git archive master`); `ilspycmd` decompile; grep of `Type.GetType("…")` / `Get…("…")` literals. `zoh_members.py` run against the ZF branch, ZF master, `b42740a` and its parent, and a ZF copy with deliberate drift.

**Result:**
```
ScenePump.Next   ZF adcbe09 (b42740a parent): Next(ZohValue answer = null)
                 ZF b42740a / master / branch: Next(ZohValue answer = null, double sleptMs = 0)
release / SELFTEST / master-release builds      exit 0, no warnings
reflection literals release vs master            identical sequence (24 / 24); SELFTEST adds the 5 customer lookups of the earlier patch only
counts master/release/SELFTEST                   Type.GetType 12/12/15 | .Invoke( 3/3/4 | DynamicInvoke 1/1/1 | BindingFlags 13/13/16
                                                 GetParameters|Type.Missing 0/0/0 | System.IO|Threading|Net|DllImport|Process|Activator|Emit 0/0/0
decompiled call  master:  next.Invoke(obj, new object[1])
                 release: next.Invoke(obj, new object[2] { null, 0.0 })   (SELFTEST the same)

zoh_members.py
  fixed ZohStory vs ZF branch        15 lookups, problems: 0                                   exit 0
  fixed ZohStory vs ZF master        problems: 0, note: StoryRegistry.SmallTalkCustomers absent (the self-test skips it)   exit 0
  branch ZohStory (before fix) vs ZF branch / ZF master:
      ZohFramework.ScenePump.Next: Invoke passes 1 argument, Next(ZohValue answer = null, double sleptMs = 0) takes 2   exit 1
  NE master ZohStory vs ZF adcbe09   12 lookups, problems: 0                                   exit 0
  NE master ZohStory vs ZF b42740a / ZF master   same Next problem                              exit 1
  fixed ZohStory vs drifted ZF copy (TalkPump + bool param returning Func<string, ScenePump>, SceneStep.Text renamed, SmallTalkOffers overload):
      StoryRegistry.SmallTalkOffers: 2 overloads make GetMethod ambiguous
      StoryRegistry.TalkPump: DynamicInvoke passes 0 arguments, the delegate it returns takes 1
      StoryRegistry.TalkPump: Invoke passes 2 arguments, TalkPump(string consumer, string entry, bool afterDeal = false) takes 3
      SceneStep.Text: no such member                                                            exit 1
tools/rumour_keys.py                 missing: 0, never said: 0, story mismatches: 0
```

**Status:** PASS (offline). The in-game simulated days need a human run of the new SELFTEST build.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611262100-locals-only-rumours-execution-audit.md | Parent | none; the failure is outside the audited change |
| 2611262029-customer-check-selftest-only-patch.md | Set the release-reflection baseline | none; baseline re-verified above |

---

## Notes

- `zoh_members.py` compares counts, not argument types; a parameter whose type changes at the same arity is not caught.
- `SceneStep.Kind` is compared with the strings `"End"` and `"Line"`; the check does not read enum members.
- Build output (`bin/`, `obj/`) removed from the worktree; builds and decompiles kept under the scratchpad `ne-sleptms/`.
