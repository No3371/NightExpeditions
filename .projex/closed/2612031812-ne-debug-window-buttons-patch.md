# Patch: NE Debug Window Buttons

> **Status:** Complete
> **Author:** Claude Opus 5.5 (subagent, depth 1)
> **Parent:** 2612031810-per-mod-debug-windows-patch.md
> **Directive:** NE's own self-test buttons ("Night Expeditions: run self-tests", "check today's roll", "send the food thief tomorrow") join NE's per-mod debug window through EF's public api, no reflection between mods; docs naming button paths updated.
> **Source Plan:** Direct (NE half of 2612031810-per-mod-debug-windows-patch.md, ExpeditionFramework repo)
> **Result:** Success
> **Related Projex:** 2612031810-per-mod-debug-windows-patch.md

---

## Summary

SelfTests build only: `ModEntry` (now `partial`) also implements `ExpeditionFramework.Api.IExpeditionExtension`; EF calls `RegisterExpeditions` while loading packs → `SelfTest.Register(registrar)` adds the three buttons with `AddDebugAction` (short labels). EF puts them first in the `Night Expeditions...` window (DevTools/SelfTests EF builds) or flat as `Night Expeditions: <button>` (plain EF builds). Framework older than `AddDebugAction` → `MissingMethodException` caught → `SelfTest.RegisterInPanel()` adds the old flat buttons. `OnEnable` no longer registers buttons itself. Ordinary NE builds: no api reference, no interface, unchanged.

---

## Changes

- `NightExpeditions.csproj`: `EfApi` property (default `..\..\Mods\ExpeditionFramework\ExpeditionFramework.Api.dll`); `ExpeditionFramework.Api` reference with `Private=false` only when `SelfTests=true` (not shipped; game resolves it from EF, a prerequisite); `CheckEfApi` error target.
- `src/ModEntry.cs`: `partial`; `SelfTest.Register()` dropped from `OnEnable`; `#if SELFTEST` partial implementing `IExpeditionExtension` with the old-framework fallback.
- `src/SelfTest.cs`: button constants are short labels + `PanelPrefix`; `Register(IExpeditionRegistrar)` (`#if SELFTEST`) and `RegisterInPanel()`; header comment and check 32's hint name the window.
- Docs: `docs/self-tests.md` (build needs the new framework's api, `-p:EfApi`; window path; short names), `docs/testing.md` § In-game tools, `docs/commissary.md`, `docs/side-passages.md`, `docs/lockdowns.md`: button paths.

---

## Verification

**Method:** `dotnet build` to scratch (`OutDir`/`InstallDir` in scratch): plain; SelfTests with `-p:EfApi=<scratch EF build>/ExpeditionFramework.Api.dll`; SelfTests against the installed (old) api, expected to fail. `grep -c ExpeditionFramework.Api` on the dlls.

**Result:**
```
plain: exit 0 | st (new api): exit 0 | st (installed old api): exit 1, CS1061 'IExpeditionRegistrar' has no 'AddDebugAction' (expected)
NightExpeditions.dll references ExpeditionFramework.Api: plain 0, SelfTests 1; api dll not copied to output
```

**Status:** PASS (compile). In-game not run.

---

## Notes

- Order for the installer: install the new EF first; a SelfTests NE build then compiles against `Mods/ExpeditionFramework/ExpeditionFramework.Api.dll` (or pass `-p:EfApi`).
