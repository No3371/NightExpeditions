# Patch: NE button rows and tooltip lines

> **Status:** Complete
> **Author:** Claude Opus 5.5 (subagent, depth 1)
> **Parent:** 2612031556-group-row-layout-patch.md
> **Directive:** Adopt EF's new UI features in Night Expeditions: (1) `"group_layout": { "tactics": "row", "supplies": "row" }` on the area template; (2) in the list groups (explore, attack, move), move long descriptions from `info` to `tip`, keeping the threshold/odds line, costs, warnings and short essentials on the row. Declare EF 1.2.0. Lint strict clean; NE and BH digests byte-identical. Docs that describe buttons' lines.
> **Source Plan:** Direct (orchestrated; user decisions 2026-12-03, trigger: "Steel option is so full of text")
> **Related Projex:** 2612031556-group-row-layout-patch.md (EF `group_layout`) | 2612031527-action-tip-tooltip-patch.md (EF `tip`) | 2612031500-action-info-hover-tooltip-eval.md (what must stay visible)
> **Result:** Success

---

## Summary

`night_base` (areas.json) now sets `group_layout` tactics + supplies → row; the 4 NE areas (via `night_area`) and any pack on `night_base` (BH's hunt areas) inherit it. In those rows every text line, odds included, is in the hover tooltip (EF behaviour; no data change needed for them, so *Steel yourself*'s two lines are now hover-only). In the list groups, 4 pure-description lines move `info` → `tip`; every threshold/odds line, cost, count, item name and warning stays. Text keys unchanged → no translation work. NE now states EF 1.2.0 in README and docs.

Scope guard: met (decisions made by user; one approach; data + docs only).

---

## Changes

### Template
**File:** `ExpeditionFramework/areas.json` — Modified: `templates.night_base` += `"group_layout": { "tactics": "row", "supplies": "row" }` (:147) with a 3-line comment (:144-146) on why the other groups stay lists.

### List-group descriptions → tip
**File:** `ExpeditionFramework/events.json` — Modified, keys unchanged:
- `surrender.spare` (:438): `info` → `tip`
- `straggler.take` (:516): `info` → `tip` (args kept)
- `boss_away.search` (:547): `info` → `tip`
- `boss_away.wait` (:558): `ne_boss_away_wait_info` → `tip`; `ne_boss_away_wait_alarm` (bad) stays in `info`

**Rule used:** a line moves when it is pure description (no cost, count, odds, item name, risk or bad tone) and runs about 38+ English chars, i.e. wraps past one line in the info column beside a list's widest label (panel 500 px). Shorter descriptions stay: one line costs no height, and a tip adds an info icon for little gain.

| Button (group) | Stays on row | Moves to tip |
|---|---|---|
| *Let them walk* `surrender.spare` (explore) | — | "Take their tribute and spare their life" |
| *Drop them quietly* `straggler.take` (attack) | — | "Put {0} down from behind without a sound" |
| *Clean it out and ghost* `boss_away.search` (explore) | — | "Grab what's loose before the boss gets back" |
| *Lay an ambush* `boss_away.wait` (attack) | "Alarm +2" (bad) | "Wait in the dark for the owner to walk in" |
| *Strip their gear* `subdued.strip` (explore) | "Rolling a helpless mark—when they wake…" (bad: warning) | — |
| *Make for the door* `commissary_watch.bolt` (move) | "Leave now with what you carry. If he's quicker, you'll have to face him." (ends the night + fight risk) | — |
| *Walk out* `patrol_foundry.comply` (move) | "Leave the Foundry now with what you carry…" (ends the night) | — |
| *Light the black lamp* (explore) | "Seen by sellers, and by others: {0}% someone comes" (risk %) | — |
| *Take the side passage* (explore) | "No pulling out until the back room is settled" (bad) + floor-items warning | — |
| *Push deeper* (explore) | floor-items warning, "Sounds cramped ahead" (bad) | — |
| *Pull out* (move) | "Your marks show the way out" (marked) | — |
| *Fire* (attack) | item icon, "{gun} {round}", ammo bar | — |
| *Strike* / fists (attack) | icon, "with {0}", "Open after your block: +3" | — |
| *Fire both* / *Strike with both* / *Strike and shoot* (attack) | icons, short "Two shots, each one-handed"-type line (explains the two odds lines), both odds, opened +3 | — |
| *Get the drop on them* (attack) | "Catch them cold before they react" (good tone, 33) | — |
| *Put them down* (attack) | "Loud" (bad) | — |
| *Shake them down* / *Stand your ground* (attack) | bad-tone risk lines | — |
| *Smoke and bail* (move) | icon, "Pop {0} and break for the exit" (names the item spent) | — |
| Locker / door / barricade / vent / dark / sunken / tainted (explore) | "with {0}", tries left, Silent / Noisy / Deafening, "Loud, and liable to hurt", short lines (≤32 + item name) | — |
| *Rummage around*, slots (explore) | searches / spins left, voucher line | — |
| *Let them lie*, *Frisk the body*, *Hear what they've got*, *Time the pulses…*, *Let them by* | short (≤34) one-liners | — |

**Tactics and supplies (rows, no data change):** all their lines go to the hover by EF's row rule, including costs and warnings the list rule would have kept visible: *Steel yourself* (Nerve cost), standoff *Buy your way through* / *Buy them out* / *Deal* (credits, DC), toll *Pay* / *Let them pick* (bad), *Reload* (ammo count + bad "Unloads … rounds; 1–3 lost" warning), drugs (counts, "Once a night/room"), *Guard* (+def, dice), *Duck into cover*. The info icon marks each. User-decided (2026-12-03); listed here so it can be revisited.

### Docs
- `README.md` § Install: requires **Expedition Framework 1.2.0 or later** (was a feature-list version description).
- `docs/rules.md` § Nerve: new paragraph — tactics/supplies are rows with all text in the hover (info icon); explore/attack/move keep numbers, costs, warnings beside them, longer description in the hover. Cover, Deal, Chemist-cooler "the button says/shows" → "the button's hover".
- `docs/melee.md` § Guard: "dice on the button" → "dice in the button's hover".
- `docs/side-passages.md`: toll "the button says how many" → "the button's hover says".
- `docs/consumables.md` intro: dose buttons are rows; count and effect in the hover.
- `docs/extending.md` § An area of your own: new **Rows of buttons** bullet (`night_base` sets `group_layout`, EF 1.2.0; put must-see costs/warnings in explore/attack/move, or set the area's own `group_layout`, which replaces the whole object).
- `docs/testing.md`: `group_layout` and `tip` need EF 1.2.0; an older ef-sim warns unknown key → `lint --strict` fails.

Commit: `5386979 feat(ui): tactics and supplies as button rows, long notes in tips`.

---

## Verification

**Method:** offline only (game may be running; nothing built into or copied to `Mods/`). EF `05ac272` (`git archive`) → scratch; ef-sim built there (`dotnet build tools/EfSim -c Release`, 0 warnings). Base NE = `git archive 80eab91` → scratch; after = NE working tree. BH working tree (`ce50425`) run with each NE.

**Result:**
```
lint night_expeditions --strict            base: 0 error(s), 0 warning(s) | after: same, byte-identical
lint butcher_hunt --strict --with NE       base: 0 error(s), 0 warning(s) | after: same, byte-identical
lint butcher_hunt (no NE)                  0 error(s), 0 warning(s)
run NE --runs 4000 --digest --tally        681 lines, 189 digest lines; cmp base vs after: identical; "all checks passed"
run BH --with NE --runs 4000 --digest --tally   91 lines, 29 digest lines; cmp base vs after: identical; "all checks passed"
```

**Status:** PASS (offline). In-game look pending (user installs EF 1.2.0 build + NE): tactics/supplies rows wrap, hover shows lines in tones, info icon on the 4 list buttons with tips.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2612031556-group-row-layout-patch.md (EF) | Feature adopted; Parent | None (closed record, other repo) |
| 2612031527-action-tip-tooltip-patch.md (EF) | Feature adopted | None (closed record, other repo) |
| 2612031500-action-info-hover-tooltip-eval.md (EF) | Its "first move: `steady`" is done by the tactics row instead of a `tip` | None (other repo) |

---

## Notes

- **EF version:** EF `manifest.xml` still says `<ModVersion>1.1.0</ModVersion>`; `tip` and `group_layout` are under CHANGELOG "Unreleased". NE now requires 1.2.0 in README/docs, so EF must ship as 1.2.0 (manifest bump + CHANGELOG heading) before NE is released. Not changed here (EF repo out of scope).
- **Where NE states the dependency:** the game manifest's `<Prerequisites><Mod>expedition_framework</Mod>` takes an ID only (no version), so the version lives in README + docs. Workshop descriptions (en/jp/tw/zh) say "Requires Expedition Framework" with no version; left unchanged (Workshop subscribers always get the current EF; a version there would need four translations).
- **Older EF:** `group_layout` and `tip` are unknown keys there: warnings, every group a list, and the 4 moved lines vanish (their actions still offered).
- **BH:** its hunt areas extend `night_base`, so NE's fighting/consumables tactics and supplies are rows there too; BH's own buttons are explore/attack/move (unchanged). BH README asks for "Night Expeditions 1.2.0" while NE's manifest is 1.1.2 and NE README's status line says 1.0.1 — pre-existing, not touched.
