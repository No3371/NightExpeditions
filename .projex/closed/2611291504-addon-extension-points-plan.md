# Add-on extension points: no-escape fights, night_base, ready_up

> **Status:** Complete
> **Author:** Claude Opus 5.5 (projex plan subagent, Butcher Hunt planner)
> **Parent:** 2611291440-butcher-blocker-reads-and-end-plan.md
> **Source:** Direct request (Butcher Hunt add-on re-scope: "gaps in NE's contract … fix in NE as a small, documented extension point")
> **Related Projex:** 2611291504-butcher-hunt-addon-plan.md (ButcherHunt repo; consumer, blocked by this) | 2611291504-addon-pack-text-and-sim-with-plan.md (EF repo; cross-pack key templates and `ef-sim --with`, cited in docs here) | 2611291436-commissary-guard-tweaks-plan.md, 2611291403-tight-rooms-plan.md (concurrent NE work: rebase, keep theirs)
> **Worktree:** Yes
> **Log:** 2611291504-addon-extension-points-log.md
> **Completed:** 2026-11-29
> **Walkthrough:** 2611291504-addon-extension-points-walkthrough.md

---

## Summary

The Butcher Hunt add-on builds its own 3-room area and fights with NE's `fighting` and `consumables` kits, without
NE's `night` kit (its press-on, head-home, boss jackpot and `{area}_*` keys are `night_area`'s). Three things it needs
are inside NE with no way in: (1) a fight the player can't run from — `flee` and `smoke_run` have no `when`; (2) the
Night Expeditions look of an area (player stats, luck, button groups, framework texts, packing) without `night_area`'s
rooms — today only `night_area` carries it; (3) NE's start-of-night readying (draw a weapon, the hands hint, load the
guns in hand) — inline in the `night` kit's `run_start`. This plan adds `run.no_escape`, a `night_base` template that
`night_area` now extends, and a shared `ready_up` effect the `night` kit now calls, and documents them in
`docs/extending.md`. NE's own nights are unchanged: digests and lint identical.

**Scope:** NE repo: `ExpeditionFramework/{combat,areas,kit,rules}.json`, `docs/extending.md`. No C#, no text keys.
**Estimated Changes:** 4 data files (~40 lines moved, 2 `when`s added), 1 doc.

---

## Objective

### Problem / Gap / Need

Evidence (NE `master` at `a7fa205`):
- `combat.json` `kits.fighting.interactions`: `flee` (check, no `when`) and `smoke_run` (uses `#smoke`, no `when`) are always offered in combat. An area can't hide a kit's action (EF `docs/areas.md` has no such field; `use` replaces keys only for actions it places itself).
- `areas.json` `templates.night_area`: `hidden_when`, `ambience`, `player`, `luck`, `groups`, `texts`, `packing` sit beside `entrance`, `kits`, `layout`, `intel_max`, `intel`. Extending `night_area` drags in its `floor`/`final` rooms, intel slots, five pools and `{area}_*` keys (`extending.md` § A new destination).
- `kit.json` `kits.night.on.run_start` lines 260–277: the `equip` (when no weapon in hand), `ne_hands_hint`, and `for_items` gun-loading block. Without it an add-on's guns start with whatever the game had loaded.

### Success Criteria

- [x] SC1 `flee` and `smoke_run` are offered only while `run.no_escape` is 0; NE never sets it.
- [x] SC2 `templates.night_base` holds `hidden_when`, `ambience`, `player`, `luck`, `groups`, `texts`, `packing` (values unchanged); `night_area` is `"extends": "night_base"` plus the rest, unchanged.
- [x] SC3 `effects.ready_up` (in `kit.json`) holds the readying block verbatim; `night` kit `run_start` calls `{ "ready_up": {} }` in its place.
- [x] SC4 NE digests and lint unchanged: `ef-sim run . --runs 4000 --digest --tally` digest lines byte-identical to the pre-change baseline; `lint` output identical; `matched.py` PASS; `rumour_keys.py`, `zoh_members.py` pass.
- [x] SC5 `docs/extending.md` gains "An area of your own" (kits to list, `night_base`, `ready_up`, `run.no_escape`, usable shared effects, text and checking with EF 1.2.0), and its stale cross-pack text claims are corrected.
- [x] SC6 Release build succeeds (`dotnet build -c Release` with scratch `InstallDir`).

### Out of Scope

- Any Butcher Hunt content; any EF change (EF plan above); NE version bump (release step: NE 1.2.0, first release with these points); README status line.

---

## Context

### Current State

As in Evidence. Kits run in the area's list order; hooks: kits → area → room → encounter → enemy (EF `docs/run-flow.md` § Hooks). Shared effects run inline and add no log lines of their own, so moving effects into one changes no digest. Templates can extend templates and `extends` merges top-level keys only (EF `docs/packs.md` § Templates). `night_area`'s keys moved to `night_base` are disjoint from the ones it keeps, so the merged area is the same.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/combat.json` | `fighting` kit | `"when": "!run.no_escape"` on `flee` and `smoke_run` |
| `ExpeditionFramework/areas.json` | `night_area` template | split into `night_base` + `night_area` |
| `ExpeditionFramework/kit.json` | `night` kit | readying block → `effects.ready_up`; run_start calls it |
| `docs/extending.md` | add-on guide | new section; corrections |

### Dependencies

- **Requires:** rebase onto `master` after 2611291436-commissary-guard-tweaks (and whatever of load-aware evasion / per-enemy distance has landed). If per-enemy distance replaced `run.close` in `combat.json`/`rules.json`, the moved text is still moved verbatim from the landed version.
- **Blocks:** 2611291504-butcher-hunt-addon-plan.md.
- Docs cite EF 1.2.0 features (cross-pack key templates, `ef-sim --with`) from 2611291504-addon-pack-text-and-sim-with-plan.md; NE's data doesn't need them.

### Constraints

- NE digests unchanged; NE lint no new warnings; keep the other agent's work (rebase, don't revert); ×10 weights (none touched). Stage explicit paths; leave untracked `.projex` files and `workshop/description - 複製.bbcode` alone. JSON comments explain rejected alternatives (source hygiene: no projex ids).

### Assumptions

- A1 A `when` on a kit interaction that holds draws no random number and adds no log line (EF evaluates `when` per offer). Verified by V2.
- A2 EF template chains (`night_area` extends `night_base`) compile identically to the flat template. Verified by V2/V3.

### Impact Analysis

- **Direct:** three data files, one doc. **Adjacent:** areas extending `night_area` (Sump, Annex, Foundry, Commissary) inherit through one more level. **Downstream:** add-ons (Butcher Hunt).

---

## Implementation

### Step 0: Worktree, rebase, baselines

**Confidence:** High. **Depends on:** None. In `<work-root>`, with EF built (`dotnet build -c Release tools/EfSim` in the EF checkout):

```powershell
$ef = '<EF repo>'   # EF checkout containing tools/EfSim
dotnet run -c Release --no-build --project "$ef/tools/EfSim" -- run . --runs 4000 --digest --tally | Set-Content -Encoding utf8 "<scratch>\ne-x-base-run.txt"
dotnet run -c Release --no-build --project "$ef/tools/EfSim" -- lint . | Set-Content -Encoding utf8 "<scratch>\ne-x-base-lint.txt"
```

**Verification:** V0. **If this fails:** report the pre-existing failure, change nothing.

### Step 1: run.no_escape

**Confidence:** High. **Depends on:** Step 0. **Do-Projex:** Encouraged

`combat.json`, in `kits.fighting.interactions`:

```jsonc
// smoke_run — Before:
          "group": "move", "in": "combat",
          "uses": { "select": "#smoke", "each": false, "consume": 1 },
// After:
          "group": "move", "in": "combat",
          // run.no_escape: a fight nobody runs from (another pack's area sets it, as the Butcher Hunt does for its one fight).
          // NE never sets it. A var rather than a status so an area can switch it on and off around one fight.
          "when": "!run.no_escape",
          "uses": { "select": "#smoke", "each": false, "consume": 1 },

// flee — Before:
          "id": "flee",
          "label": "ne_action_flee",
          "group": "move", "in": "combat",
// After:
          "id": "flee",
          "label": "ne_action_flee",
          "group": "move", "in": "combat",
          "when": "!run.no_escape",
```

**Verification:** V2, V3. **If this fails:** revert the two lines.

### Step 2: night_base

**Confidence:** High. **Depends on:** Step 0. **Do-Projex:** Encouraged

`areas.json` `templates`: insert before `night_area`

```jsonc
    // What makes an area look and play like a Night Expeditions night, without night_area's rooms, intel and pools: the
    // player, luck, button groups, NE's framework lines and what to pack. night_area builds on it; another pack's own
    // area can too (docs/extending.md). Kept out of night_area itself because extending that drags in its floor and final
    // rooms, five pools and {area}_* keys.
    "night_base": {
      "hidden_when": "game.maimed",
      "ambience": "dumping_ground",
      "player": { … moved verbatim … },
      "groups": [ … moved verbatim … ],
      "luck": { … moved verbatim … },
      "texts": { … moved verbatim … },
      "packing": { … moved verbatim … }
    },
```

and `night_area` keeps `"extends": "night_base"` then `entrance`, `kits`, `layout`, `intel_max` (+ its comment), `intel` (+ comments) and anything else it has, with the seven keys (and their comments) removed. Move by cut/paste of the existing text, not retyping.

**Verification:** V2, V3. **If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/areas.json`.

### Step 3: ready_up

**Confidence:** High. **Depends on:** Step 0. **Do-Projex:** Encouraged

`kit.json`: add a top-level `"effects"` section (before `"interactions"`) holding

```jsonc
  "effects": {
    // Getting ready at the start of a night: draw a weapon if nothing is in hand, the hands hint, and load the guns in
    // hand from carried ammo. The night kit's run_start calls it; another pack's area calls night_expeditions:ready_up
    // from its own run_start (docs/extending.md) so its guns start loaded as NE's do. A copy there would drift.
    "ready_up": [
      // the three entries moved verbatim from kits.night.on.run_start: the `if carried(#weapon+in_hand) == 0 → equip`,
      // the `ne_hands_hint` say, and the `for_items` load block
    ]
  },
```

and in `kits.night.on.run_start` replace those three entries with `{ "ready_up": {} }` at the same position. (If `kit.json` can't hold `effects`, because EF sections are per file anyway, it can; else put it in `rules.json` `effects` after `win_cue`.)

**Verification:** V2, V3. **If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/kit.json`.

### Step 4: docs/extending.md

**Confidence:** High. **Depends on:** Steps 1–3. **Do-Projex:** Encouraged

- "Which way in" table: add row `| Add a place of your own with its own rooms, fought NE's way | Your own area on the \`night_base\` template. [Below](#an-area-of-your-own) |`.
- New section `## An area of your own` after "A new destination":
  - The area: `"extends": "night_expeditions:night_base"` (player, luck, groups, NE's framework lines, packing); set `title`, `layout`, your rooms; `kits`: `["night_expeditions:fighting", "night_expeditions:consumables", "my_mod:my_kit"]` — not `night_expeditions:night`, whose press-on, head-home, searches, boss jackpot and `{area}_*` keys belong to `night_area`. An area that sets its own `hidden_when` should keep `game.maimed` in it.
  - Your kit's `run_start` calls `{ "night_expeditions:ready_up": {} }` to draw a weapon and load guns as NE does; `{ "use": "night_expeditions:heal" }` and `night_expeditions:reload` place NE's heal and reload buttons.
  - `run.no_escape` at 1 takes `flee` and `smoke_run` out of a fight; set it back to 0 after.
  - Shared effects usable by full name: `night_expeditions:find_credits` (`amount`, `deeper: 0` for an exact figure), `night_expeditions:fight_now`, `night_expeditions:alarm`, `night_expeditions:hurt`, `night_expeditions:start_bleeding`; NE values as `val.night_expeditions.NAME` (`search_mod`, `flee_dc`, …). A fight NE's `fighting` kit treats as a boss fight (`run.boss_fight`) pays `night_area`'s jackpot through `{area}_jackpot` and `run.jackpot`; an area of your own leaves it 0 and pays its own winner in the `fight`'s `won`.
  - Text, with Expedition Framework 1.2.0 or later: your enemy's keys live in your own `Localization` — name, `<id>_down_0`/`_1` (NE's fall line), `<id>_look`, and its attacks' `hit`/`miss` written `my_mod:key`. Older frameworks look these up in NE and show the key.
  - Checking: `ef-sim lint ../MyMod --strict --with ../NightExpeditions` and `ef-sim run ../MyMod --with ../NightExpeditions` (EF 1.2.0).
- Corrections: § Checking it: replace "Lint loads only the framework and your pack. `--mod night_expeditions` enables files … checking your own definitions (not your patches against Night Expeditions)." with "Lint with `--with ../NightExpeditions` (Expedition Framework 1.2.0) to load Night Expeditions beside your pack, so references to its ids, kits and text are checked; `--mod night_expeditions` only counts it as installed, without loading it." and add the `--with` command. § Adding an enemy: after "qualify yours as `"my_mod:my_smuggler_hit"`" add "(Expedition Framework 1.2.0 or later looks such a key up in your pack; older versions show the key)". § A new destination, "Required `{area}_*` localization keys": "…construct keys from the area ID" → "…construct keys from the area ID; with Expedition Framework 1.2.0 or later they are looked up in your pack's `Localization`".

**Verification:** V7. **If this fails:** `git -C <work-root> checkout -- docs/extending.md`.

---

## Verification Plan

PowerShell from `<work-root>`; `$ef` = EF checkout with built `tools/EfSim`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | `(Get-Item "<scratch>\ne-x-base-*.txt").Length` | 2 files > 0 | missing baseline |
| V1 | SC4 | `dotnet run -c Release --no-build --project "$ef/tools/EfSim" -- run . --runs 4000 --digest --tally \| Set-Content -Encoding utf8 "<scratch>\ne-x-new-run.txt"`; `$LASTEXITCODE` | exit 0; contains `ef-sim night_expeditions: all checks passed` | broken load or checks |
| V2 | SC1–SC4 | `Compare-Object (Get-Content "<scratch>\ne-x-base-run.txt" \| Select-String '^digest runs\[') (Get-Content "<scratch>\ne-x-new-run.txt" \| Select-String '^digest runs\[')` | no output | any behavior change |
| V3 | SC4 | `lint . \| Set-Content -Encoding utf8 "<scratch>\ne-x-new-lint.txt"`; `Compare-Object (Get-Content base-lint) (Get-Content new-lint)` | no output | new warnings/errors |
| V4 | SC4 | `python tools/matched.py sim.json "<scratch>\ne-x-new-run.txt"`; `$LASTEXITCODE` | exit 0, `PASS` | matched gate |
| V5 | SC4 | `python tools/rumour_keys.py; $LASTEXITCODE`; `python tools/zoh_members.py ../../../ZohFramework; $LASTEXITCODE` | exit 0 both | key/member checks |
| V6 | SC6 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged="<game>\Probably Stolen_Data\Managed\\" -p:InstallDir="<scratch>\ne-x-install\\"` | exit 0, `0 Error(s)` | build |
| V7 | SC5 | `Select-String docs/extending.md -Pattern '^## An area of your own','night_base','ready_up','run.no_escape','--with'` | each ≥ 1 | docs missing |
| V8 | SC1–3 | `Select-String ExpeditionFramework/combat.json -Pattern '"when": "!run.no_escape"'` (2 matches); `Select-String ExpeditionFramework/areas.json -Pattern '"night_base": \{','"extends": "night_base"'` (≥1 each); `Select-String ExpeditionFramework/kit.json -Pattern '"ready_up": \[','\{ "ready_up": \{\} \}'` (1 each) | counts as stated | step not done |
| V9 | scope | `git -C <work-root> diff --name-only master...HEAD` | only the 4 Key Files (+ `rules.json` if Step 3 fell back) and this plan's log | scope creep |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 extending.md reads correctly to an add-on author | SC5 | prose |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 | V8, V2 | `when` present; NE unchanged |
| SC2 | V8, V2, V3 | template split; same behavior |
| SC3 | V8, V2 | effect present; same behavior |
| SC4 | V1–V5 | all identical/passing |
| SC5 | V7, J1 | section present |
| SC6 | V6 | builds |

---

## Rollback Plan

1. `projex-abandon … --worktree` before close. 2. After close: revert the squash commit; the Butcher Hunt then fails to load (`no template night_expeditions:night_base`) — revert or hold it first.

## Notes

### Risks

- The other agent's NE plans edit `combat.json`/`rules.json`/`areas.json` (guards, evasion, distance, tight rooms). Rebase before close; re-run V1–V5 after rebase; baseline V0 must be taken on the rebased base.

### Rejected alternatives

- A status (`cornered`-style) to block escape: statuses can't remove kit actions; only a `when` can.
- The add-on copying NE's player block, framework texts and readying block: drifts on NE's next tuning; the brief forbids copying NE rules.
- Extending `night_area` from the add-on: pulls in 5 floors, a boss room, intel and side passages that don't fit a 3-room hunt.

### Split decision

No split — single NE scope, 5 steps, small.

### Open Questions

(none)
