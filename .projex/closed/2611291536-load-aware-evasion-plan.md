# Load-aware evasion: what you carry makes running and hiding harder

> **Status:** Complete
> **Completed:** 2026-11-29
> **Walkthrough:** 2611291536-load-aware-evasion-walkthrough.md
> **Log:** 2611291536-load-aware-evasion-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request (orchestrator piece 3 of 4: weights x10 → Commissary guard tweaks → **load-aware evasion** → per-enemy distance). User: "We should factor in total hand slot item sizes and backpack sides for combat evasio"
> **Related Projex:** 2611291536-carried-load-reads-plan.md (ExpeditionFramework, upstream: required) | 2611291436-commissary-guard-tweaks-plan.md (piece 2, closed) | 2611291403-tight-rooms-plan.md (binds later to `val.load`; not changed here) | 2611291504-addon-extension-points-plan.md (landed `18e1cf9`: `ready_up`, `night_base`, `run.no_escape`; sim byte-neutral) | 2611290350-melee-purpose-proposal.md (piece 4 source: keeps `val.load` in every check below)
> **Worktree:** Yes

---

## Summary

One NE value, `val.load`, turns what the player carries (EF's `run.hands_cells + run.bag_space`, as `val.load_cells`)
into DC steps: under 40 cells −1, 40–79 0, 80–99 +1, 100+ +2. It goes into every get-away check — `flee_dc`,
`sneak_dc` (so the standoff sneak and the Commissary hide), `home_dc` (head home and the Commissary bolt) and the
patrol's hide — and nowhere a bribe, a gift or talk decides. A gun and a blade with a medium backpack is the load the
balance rows already play and costs nothing, so every existing row and digest stays byte-identical; eight new rows
measure a light and a heavy kit. A HUD line names a light or heavy load.

**Scope:** NE repo only: `ExpeditionFramework/{rules,events,kit,areas}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `docs/{rules,balance,testing,commissary,reputation,extending}.md`, `README.md`.
**Estimated Changes:** 15 files; 2 new values, 4 DC edits, 1 tally line, 2 HUD lines, 2 text keys × 3, 4 kits + 8 rows.

### Settled decisions

| Decision | Choice | Why |
|---|---|---|
| What counts | Hands' cells + the backpack's size (capacity), not its fill | User: "total hand slot item sizes and backpack sizes". Fill (loot) already costs on the way home (`heavy_bag`); counting it twice would make looting cost twice |
| Cost shape | Steps of 1 DC (5 pp on the button): −1 / 0 / +1 / +2 at <40 / 40–79 / 80–99 / 100+ cells | NE's `flee_hurt` pattern: odds move only when the load reads light or heavy. Cap +2 = a quarter-health flee penalty: heavy is a cost, not a wall |
| Zero point | The balance kits' gun + knife + medium backpack (54) = 69–76 cells → 0 | Keeps the tuned balance table true and every existing digest identical |
| Light bonus | −1 | "Travelling light is a real choice" needs a payoff, not only a penalty; a satchel (18) holds little, which the game prices by itself |
| Old EF | 0 cells → no cost | An EF without the reads answers 0 for both; without this guard everyone would read "light" |
| Checks with the load | `flee`, standoff `sneak`, `commissary_hide`, `commissary_bolt`, `head_home`, patrol `wait` | Each is getting away from people by moving or hiding |
| Checks without | `bribe`, `smokes`, `talk_down`, `feed`, `bait`; `smoke_run`, `smoke_slip` (no check); `fall_back`; enemy attack rolls vs `player.defense`; hazards (`vent` `dash`, `wade`, `dive`, `hazard`), locks, searches | Paying, giving and talking don't care about your legs. A smoke cloud covers any load: the heavy player's way out, so guns plus a full bag are never hopeless. `fall_back` steps back inside a fight, not out of it; distance is piece 4's. Dodging blows read as "evasion" is out (brief defines evasion as getting away; noted as ambiguity). Hazards are obstacles, not pursuers |
| Names | `val.load_cells`, `val.load` (DC steps), tally `run.load_cost` | Stable for `2611291403-tight-rooms-plan.md` ("one value that is the evasion cost of the carried load") and piece 4 |

---

## Objective

### Problem / Gap / Need

Escaping costs the same with a pistol and a satchel as with two long guns and a large pack. The user wants the hand
slots' sizes and the backpack's size to count for combat evasion.

### Success Criteria

- [ ] C1 `values.load_cells` = `run.hands_cells + run.bag_space`; `values.load` = `val.load_cells <= 0 ? 0 : val.load_cells < 40 ? -1 : val.load_cells < 80 ? 0 : val.load_cells < 100 ? 1 : 2`.
- [ ] C2 `+ val.load` ends `flee_dc`, `sneak_dc`, `home_dc` and the patrol `wait` DC; no other check reads `val.load` (`commissary_hide`/`commissary_bolt` inherit through `sneak_dc`/`home_dc`).
- [ ] C3 HUD: `ne_status_load_light` when `val.load < 0`, `ne_status_load_heavy` when `val.load > 0`, each with `val.load_cells`; the two keys in en/ja/zh, native text, identical `{0}`.
- [ ] C4 `sim.json`: every existing kit gets `bag_space: 54` and its gun the game's `cells`/`reach`/`breadth` (pistol-class 10/4/3, SMG and shotgun 17/7/3); new kits `light` (handmade, 18), `heavy` (shotgun, 72), `laden` (shotgun, 102), `smg-large` (smg, 72); rows 74–81 appended; tally `load_cost`.
- [ ] C5 Rows 0–73: table and digest lines byte-identical to base (same `ef-sim`); `matched.py` with refs: 74/74 and 74/74, gate +3.56 PASS. `load_cost` tally 0.00 on rows 0–73, −1.00 on 74–76, 1.00 on 77, 78, 80, 81, 2.00 on 79.
- [ ] C6 Rows 74–81 at `--runs 4000` match the probe (Appendix A) exactly.
- [ ] C7 Docs: rules.md (load bullet, heading home, running away), balance.md (kit note + "Carried load" section), testing.md (rows table, kit note, tally, EF requirement), commissary.md, reputation.md, extending.md, README.
- [ ] C8 Lint warnings identical to base (31); `rumour_keys.py`, `zoh_members.py` pass; builds pass plain and `-p:SelfTests=true`.

### Out of Scope

- EF reads and ef-sim stand-ins (`2611291536-carried-load-reads-plan.md`).
- Per-enemy distance and `fall_back` (piece 4); tight rooms (`2611291403-tight-rooms-plan.md`).
- Load on dodging blows, hazards, searches; bag fill; a snapshot of the load.
- Workshop description text; Matched Annex rows (new rows are Sump/Foundry/Commissary only, as rows 61–70).

---

## Context

### Current State

- `rules.json` `values` (`:50-92`): `heavy_bag` `:56` (`run.found_items >= 6 ? 1 : 0`), `home_dc` `:59` (`(run.cleared ? 4 : 4 + run.alarm / 2) + val.heavy_bag`), `sneak_dc` `:67` (`10 + run.alarm / 2 + count_enemies() - 1 + (run.hunted ? 2 : 0)`), `flee_hurt` `:73`, `flee_dc` `:74` (`8 + count_enemies() + (run.boss_fight ? 3 : 0) + (run.close ? 2 : 0) + val.flee_hurt`), `fall_back_dc` `:75`.
- Readers: `combat.json` `flee` `:384-397` (`val.flee_dc`), `fall_back` `:328-340`; `events.json` `commissary_hide` `:149-153` (`val.sneak_dc - run.commissary_cover`), `commissary_bolt` `:154-157` (`val.home_dc`), standoff `sneak` `:171-177` (`val.sneak_dc`), patrol `wait` `:655-672` (`game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8`); `kit.json` `head_home` `:208` (`run.caught ? min(val.home_dc, 2) : val.home_dc`).
- Audit of every `"dc"` in the pack (planning grep): the rest are enemy attack rolls (`combat.json:113`), shots/blows (`:239`, `:266`, `:290`), aim/cover (`:303`, `:316`), boss read/flashbang (`:189`, `:352`), consumables (`consumables.json:136`), bribe/smokes/talk_down/bait (`events.json:188,205,218,228`), stranger give/food/rob (`:473,486,497`), locks (`:569-618`, `:824`, `:841`), dark/sunken/vent/tainted/slots (`:695-1019`), search (`kit.json:130`), hazard (`rules.json:537`).
- HUD (`night_area.hud`, `areas.json:228`): gun, supplies, kit (`:277`), then a separator (`:278`). Add-on areas on `night_base` have no HUD; their fights still use NE's kits, so the load counts there too.
- `kit.json` `effects.ready_up` `:7-27` (draw a weapon if none in hand, `ne_hands_hint`, load guns); `kits.night.on.run_start` `:244-287` ends with `{ "ready_up": {} }` (`:286`). `combat.json` `flee`/`smoke_run` are hidden by `run.no_escape` (add-ons only).
- `sim.json`: 12 kits (`:3-139`), no backpack and no gun `cells`; 74 rows (`runs[0–73]`); `tally` `:530` (17 names).
- EF reads (upstream plan): `run.hands_cells` (hand slots, modified size), `run.bag_space` (backpack capacity, pouches included). Game sizes: pistol-class 10, SMG/shotgun 17, combat knife 5; satchel 18, small 36, medium 54, large 72, large military 77, modular large 70 + pouches (first-aid pouch 16).

### Probe (planning, scratch only)

`ef-sim` from EF `main` (`dbda6bd`) on a scratch copy of NE `master` (`26d7bb5`; `18e1cf9` has landed since, with byte-identical sim output per its walkthrough) with a constant `val.load` of −1, 0, +1,
+2 added to the four DCs, 4000 runs. L0 digests = base (17/17). Per DC step, knockouts move about 1.5–3.5 pp in the hard
rows and clears barely move; the Commissary's sightings move 5–6 pp. Full table: Appendix A. Because the new rows reuse
their twin's seed and kit items and only the load differs, the real rows replay these probes exactly.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | values | + `load_cells`, `load`; `+ val.load` in 3 DCs |
| `ExpeditionFramework/events.json` | patrol, Commissary | patrol `wait` DC + load; Commissary comment |
| `ExpeditionFramework/kit.json` | night kit | `run.load_cost` for the tally |
| `ExpeditionFramework/areas.json` | HUD | 2 lines |
| `Localization/{en,ja,zh}.csv` | text | 2 keys each |
| `sim.json` | sim | kit sizes, 4 kits, 8 rows, tally |
| `docs/*.md`, `README.md` | docs | load rules and numbers |

### Dependencies

- **Requires:** EF `2611291536-carried-load-reads-plan.md` executed (its branch's `ef-sim` for every sim step here; merged to EF `main` before NE closes). NE `master` `18e1cf9`+ (planning base; anchors re-checked).
- **Blocks:** piece 4 (per-enemy distance) and `2611291403-tight-rooms-plan.md` (3h: `val.load * (room.tight ? 2 : 1)`).

### Constraints

- Text in en/ja/zh, native, same placeholders; ja/zh with no ASCII `,` after the key (piece-2 convention).
- Release order Zoh → EF → NE: NE needs EF ≥ the carried-load-reads squash commit for the load to count in game and for `sim.json` (`bag_space` is an unknown key to an older `ef-sim`). In game on an older EF the load reads 0 cells: no cost, no HUD line.
- Leave untracked `.projex` files and `workshop/description - 複製.bbcode` alone. Stage explicit paths.

### Assumptions

- A1 The EF branch's `ef-sim` gives NE base the same rows 0–73 as EF `main`'s (EF V2 proves this for EF's own packs; V3 here re-proves it for NE by comparing against the base run made with the same binary).
- A2 Nothing in NE reads a gun's `cells`/`reach`/`breadth` (planning grep: only melee actions and `equip`'s non-firearm order read size facts), so adding them to sim guns changes nothing (V3 catches otherwise).
- A3 `ne_status_kit` is line 20 of each CSV (planning: yes), so inserting after it keeps the three files aligned.

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** add-ons that patch `values.sneak_dc`/`home_dc`/`flee_dc` replace the load term with their text (extending.md notes it); `val.night_expeditions.load` is readable by add-ons.
- **Downstream:** tight rooms (doubles `val.load`), piece 4 (rewrites `flee_dc`'s `run.close` term; must keep `+ val.load`).

---

## Implementation

### Overview

Values and DCs, then the patrol and the tally line, HUD and text, sim kits and rows, docs; then prove rows 0–73 unchanged
and rows 74–81 at the probe's numbers.

### Step 1: Worktree, ef-sim, base outputs

**Objective:** Isolate; base with the new `ef-sim`.
**Confidence:** High
**Depends on:** EF plan Step 4 done in `<ef-work>`

**Files:** none (scratch `<S>`)

**Changes:** `projex-worktree.ps1 <repo-root> projex/2611291536-load-aware-evasion master` → `<work-root>`. Then:

```powershell
dotnet build -c Release "<ef-work>/tools/EfSim"
$sim = "<ef-work>/tools/EfSim/bin/Release/net8.0/ef-sim.dll"
dotnet $sim run "<repo-root>" --runs 4000 --digest --tally *> "<S>/base.txt"     # NE master, untouched
dotnet $sim lint "<repo-root>" *> "<S>/base-lint.txt"
Select-String '^ne_' "<S>/base.txt" | % Line | Set-Content "<S>/ref-table.txt"
Select-String '^digest runs' "<S>/base.txt" | % Line | Set-Content "<S>/ref-digest.txt"
```

**Verification:** `base.txt` has `all checks passed`; `ref-table.txt` and `ref-digest.txt` 74 lines each; base lint 31 warnings.
**If this fails:** EF step not done → finish it first.

---

### Step 2: The load values and the three DCs

**Objective:** C1, C2 (rules.json part).
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/rules.json`

**Changes:**

```jsonc
// Before (values):
    "heavy_bag": "run.found_items >= 6 ? 1 : 0",
    // The way home fails on a d20 under home_dc: 4 on a quiet or cleared night, three rolls in twenty. At 3 an early
    // exit fails one time in ten, which makes turning back with a full bag after a few rooms close to free.
    "home_dc": "(run.cleared ? 4 : 4 + run.alarm / 2) + val.heavy_bag",
// After:
    "heavy_bag": "run.found_items >= 6 ? 1 : 0",
    // What you carry, in grid cells: whatever is in the two hand slots (attachments count) plus the backpack's size,
    // however full it is. A pistol is 10, the SMG and the shotgun 17, a combat knife 5; a satchel 18, the medium backpack
    // 54, the large 72. The bag counts by size, not by what is in it: its bulk is the same empty or full, and a full one
    // already costs on the way home (heavy_bag), so counting its contents too would make every find cost twice.
    "load_cells": "run.hands_cells + run.bag_space",
    // The load's cost on getting away: added to flee_dc, sneak_dc (the standoff sneak, the Commissary hide), home_dc
    // (heading home, the Commissary bolt) and the patrol's hide. Under 40 cells -1, 40 to 79 nothing, 80 to 99 +1, 100
    // or more +2. A gun and a blade with a medium backpack (69 to 76) is the load the balance rows play and costs
    // nothing; a pistol, a knife and a satchel (33) travel light; a long gun with a large backpack (94) pays 1, two long
    // guns with it, or a modular pack with pouches, 2. Steps rather than a slope, as for flee_hurt, so a few cells never
    // move the odds. Not on bribes, smokes, talk or bait: paying and talking don't care what you carry. Not on smoke:
    // the cloud covers any load, which keeps the heaviest kit a way out. 0 cells is an Expedition Framework without
    // run.hands_cells and run.bag_space: no cost either way, where -1 would call everyone light.
    "load": "val.load_cells <= 0 ? 0 : val.load_cells < 40 ? -1 : val.load_cells < 80 ? 0 : val.load_cells < 100 ? 1 : 2",
    // The way home fails on a d20 under home_dc: 4 on a quiet or cleared night with a usual load, three rolls in twenty.
    // At 3 an early exit fails one time in ten, which makes turning back with a full bag after a few rooms close to free.
    "home_dc": "(run.cleared ? 4 : 4 + run.alarm / 2) + val.heavy_bag + val.load",

// Before:
    "sneak_dc": "10 + run.alarm / 2 + count_enemies() - 1 + (run.hunted ? 2 : 0)",
// After:
    "sneak_dc": "10 + run.alarm / 2 + count_enemies() - 1 + (run.hunted ? 2 : 0) + val.load",

// Before:
    // Running is harder hurt: 1 at half health or less, where the health bar turns red, and 2 at a quarter or less.
    // Two steps of 5% each rather than a slope on every point lost, so a scratch costs nothing and the odds on the
    // button drop only once the bar already reads as trouble.
    "flee_hurt": "player.hp * 4 <= player.max_hp ? 2 : player.hp * 2 <= player.max_hp ? 1 : 0",
    "flee_dc": "8 + count_enemies() + (run.boss_fight ? 3 : 0) + (run.close ? 2 : 0) + val.flee_hurt",
// After (comment line added above flee_dc):
    // ...flee_hurt comment and value unchanged...
    // A heavy load slows the run, a light one speeds it (val.load).
    "flee_dc": "8 + count_enemies() + (run.boss_fight ? 3 : 0) + (run.close ? 2 : 0) + val.flee_hurt + val.load",
```

`fall_back_dc` unchanged.

**Rationale:** one value, four readers: tight rooms and piece 4 bind to `val.load`; a patch replacing a DC keeps the rest.
**Verification:** V7, V8.
**If this fails:** revert the file.

---

### Step 3: Patrol hide, Commissary comment, tally line

**Objective:** C2 (events part), C5 (tally).
**Confidence:** High
**Depends on:** Step 2

**Files:** `ExpeditionFramework/events.json`, `ExpeditionFramework/kit.json`

**Changes:**

```jsonc
// events.json, patrol "wait" — Before:
          // Security's standing moves the hide DC: 12 when they are looking for you, 5 when they look away, 8 otherwise.
          "check": {
            "die": 20, "dc": "game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8",
// After:
          // Security's standing moves the hide DC: 12 when they are looking for you, 5 when they look away, 8 otherwise;
          // what you carry moves it by val.load, as for every other hide.
          "check": {
            "die": 20, "dc": "(game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8) + val.load",

// events.json, commissary_watch comment — Before:
    // In the stockroom the hide is 2 easier (run.commissary_cover). The bolt is not eased there: it already succeeds
    // about 17 times in 20 and ends the job, so an easier bolt would only make quitting easier, not evading.
// After:
    // In the stockroom the hide is 2 easier (run.commissary_cover). The bolt is not eased there: it already succeeds
    // about 17 times in 20 with a usual load and ends the job, so an easier bolt would only make quitting easier, not
    // evading. Both carry the load's cost through sneak_dc and home_dc (val.load, rules.json).
```

`kit.json` `kits.night.on.run_start`: after its last entry `{ "ready_up": {} }` (`:286`), adding a `,` after it (in the night kit, not inside the shared `ready_up` effect that add-ons call):

```jsonc
          // ef-sim's tally only (load_cost): the load's cost as the night starts, once a weapon is drawn and the guns are
          // loaded. Nothing in play reads it.
          { "set": { "var": "run.load_cost", "value": "val.load" } }
```

**Rationale:** the patrol `wait` is the pack's other hide; the tally line is the deterministic proof that each row plays its intended load (precedent: `run.fights`, `run.ko_saves`).
**Verification:** V7, V5.
**If this fails:** revert the two files.

---

### Step 4: HUD and text

**Objective:** C3.
**Confidence:** High
**Depends on:** Step 2

**Files:** `ExpeditionFramework/areas.json`, `Localization/en.csv`, `Localization/ja.csv`, `Localization/zh.csv`

**Changes:** `areas.json`, after the `ne_status_kit` line (`{ "when": "carried(#tool) > 0", … "tone": "dim" } ] },`) and before `{ "separator": true }`:

```json
          { "when": "val.load < 0", "parts": [ { "text": "ne_status_load_light", "args": ["val.load_cells"], "tone": "good" } ] },
          { "when": "val.load > 0", "parts": [ { "text": "ne_status_load_heavy", "args": ["val.load_cells"], "tone": "bad" } ] },
```

Each CSV, two lines inserted after line 20 (`ne_status_kit,…`):

```
en: ne_status_load_light,Travelling light: {0} cells in hand and on your back. Running, hiding and slipping home come easier.
en: ne_status_load_heavy,Weighed down: {0} cells in hand and on your back. Running, hiding and slipping home come harder.
ja: ne_status_load_light,身軽だ：手と背中で{0}マス。逃げるのも隠れるのも、こっそり帰るのも楽になる。
ja: ne_status_load_heavy,荷が重い：手と背中で{0}マス。逃げるのも隠れるのも、こっそり帰るのも難しくなる。
zh: ne_status_load_light,轻装上阵：手上和背上共 {0} 格。逃跑、躲藏和悄悄回家都更容易。
zh: ne_status_load_heavy,负重累累：手上和背上共 {0} 格。逃跑、躲藏和悄悄回家都更难。
```

(The `en:`/`ja:`/`zh:` prefixes name the file; they are not written.)

**Rationale:** the buttons already show the odds with the load in; the line says why, and the cell count teaches the scale. No line at a usual load, so the HUD only speaks when it matters.
**Verification:** V6; J2.
**If this fails:** revert the four files.

---

### Step 5: sim kits, rows, tally

**Objective:** C4.
**Confidence:** High
**Depends on:** Steps 2–3

**Files:** `sim.json`

**Changes:**
- Every kit in `kits` (`handmade`, `smg`, `smg-5med`, `smg-nomed`, `shotgun`, `knife`, `random0`, `random1`, `random2`, `pack_baton`, `hm-dose`, `smg-dose`): `"bag_space": 54,` after `"credits": …,`.
- Every `"id": "gun"` item: append to `props` — firepower 20 or 40 (`handmade`, `random0–2`, `hm-dose`): `"cells": 10, "reach": 4, "breadth": 3`; firepower 65 or 85 (`smg`, `smg-5med`, `smg-nomed`, `shotgun`, `smg-dose`): `"cells": 17, "reach": 7, "breadth": 3`.
- New kits after `smg-dose` (items copied from the named kit, gun props as above):

```json
    "light": { "credits": 60, "bag_space": 18, "items": [ …the four handmade items… ] },
    "heavy": { "credits": 60, "bag_space": 72, "items": [ …the four shotgun items… ] },
    "laden": { "credits": 60, "bag_space": 102, "items": [ …the four shotgun items… ] },
    "smg-large": { "credits": 60, "bag_space": 72, "items": [ …the four smg items… ] }
```

  (`light` 10 + 5 + 18 = 33 cells → −1, a satchel; `heavy` 17 + 5 + 72 = 94 → +1, a large backpack; `laden` 22 + 102 = 124 → +2, a modular large backpack, 70, with two first-aid pouches, 16 each; `smg-large` 94 → +1.)
- Rows appended after `runs[73]`:

```json
    { "area": "ne_sump", "kit": "light", "bot": "careful", "runs": 2000, "seed": 999 },
    { "area": "ne_foundry", "kit": "light", "bot": "careful", "runs": 2000, "seed": 1092 },
    { "area": "ne_foundry", "kit": "light", "bot": "greedy", "runs": 2000, "seed": 1091 },
    { "area": "ne_foundry", "kit": "heavy", "bot": "careful", "runs": 2000, "seed": 1092 },
    { "area": "ne_foundry", "kit": "heavy", "bot": "greedy", "runs": 2000, "seed": 1091 },
    { "area": "ne_foundry", "kit": "laden", "bot": "greedy", "runs": 2000, "seed": 1091 },
    { "area": "ne_commissary", "kit": "smg-large", "bot": "lifter", "runs": 2000, "seed": 3001 },
    { "area": "ne_commissary", "kit": "smg-large", "bot": "greedy", "runs": 2000, "seed": 3002 }
```

  Twins (same seed, same items, only the load differs): 74↔3, 75↔42, 76↔44, 77↔9, 78↔19, 79↔19, 80↔71, 81↔72.
- `tally`: append `"load_cost"`.

**Rationale:** 54 + a gun and a blade lands every existing kit in the free band, so rows 0–73 replay unchanged; sizes are the game's (EF plan § Game ground truth). No Annex rows: `matched.py` covers every Annex row and needs no change (rows 61–70 precedent).
**Verification:** V2–V5.
**If this fails:** revert `sim.json`.

---

### Step 6: Docs

**Objective:** C7.
**Confidence:** High
**Depends on:** Steps 2–5 (numbers from V2)

**Files:** `docs/rules.md`, `docs/balance.md`, `docs/testing.md`, `docs/commissary.md`, `docs/reputation.md`, `docs/extending.md`, `README.md`

**Changes:**
- `rules.md` § Setting out and coming home: new first-level bullet after **Minimum kit:** — `- **Load:** What is in your two hand slots and the size of your backpack add up in grid cells (a pistol 10, the SMG or shotgun 17, a combat knife 5; a satchel 18, the medium backpack 54, the large 72, a modular one with its pouches). Under 40 cells running, sneaking, hiding and heading home are 1 easier (5%); 80 to 99 they are 1 harder, 100 or more 2 harder; a gun and a blade with a medium backpack costs nothing. It counts on fleeing a fight, sneaking past in a standoff, the patrol's and the Commissary guard's hides, the Commissary bolt and heading home; never on a bribe, smokes, talking someone down or bait, and not on smoke, which covers any load. The HUD says when your load is light or heavy, and the buttons' odds include it.` **Heading home:** "(plus half the alarm while the boss stands, plus 1 with six or more finds in the bag)" → "(plus half the alarm while the boss stands, plus 1 with six or more finds in the bag, plus or minus your load)". § Fighting **Running away:** append "Your load moves it too (see **Load** above)."
- `balance.md`: intro, after "Each simulated kit carries 12 to 16 rounds (4 rounds per ammo item) plus bandages:" add sentence "Every kit also carries a medium backpack (54 cells), so with its gun and knife in hand it plays a usual load, which costs nothing (see [Core rules](rules.md#setting-out-and-coming-home))." New final section `## Carried load` with the V2 table (row, twin, cleared, KO, extracted; Commissary rows: spotted, fought, security / run, lower / run) and bullets: what the tiers cost per step (KO ±1.5–3.5 pp, clears flat), light helps a weak gun in the Foundry most (handmade careful 32.7 → 29.2), the heaviest kit stays playable (laden greedy 35.6 vs 32.4), the Commissary heavy row is seen more (0.25 → 0.31 careful), and the sim does not model what fits in a small bag (the light kit carries the handmade kit's ammo and bandages); neutrality: rows 0–73 and their digests unchanged (`matched.py` 74/74).
- `testing.md`: intro paragraph — after "…swings the same d5 +1 as in the game." add "Each gun carries the game's size facts too (a pistol-class gun 10 cells, reach 4, breadth 3; the SMG and shotgun 17, 7, 3) and every kit a medium backpack (`bag_space` 54), so `run.hands_cells` and `run.bag_space` read what a usual kit would." and after the weights sentence add "`bag_space` needs an Expedition Framework that has `run.hands_cells` and `run.bag_space`; an older `ef-sim` rejects the key." Rows table: new row `| \`74–81\` | \`999\`, \`1092\`, \`1091\`, \`3001\`, \`3002\` | [Carried load](balance.md#carried-load): kits \`light\` (handmade, satchel 18: −1), \`heavy\` (shotgun, large backpack 72: +1), \`laden\` (shotgun, modular backpack with two pouches 102: +2) and \`smg-large\` (smg, 72: +1), each on its twin's seed (74↔3, 75↔42, 76↔44, 77↔9, 78–79↔19, 80↔71, 81↔72), so only the load differs. Tally \`load_cost\` shows each row's cost. Sump, Foundry and Commissary only, so \`matched.py\` needs no new pair. |`. Tally bullet: "seventeen" → "eighteen", and append "and `load_cost` (the load's cost as the night starts; 0 on every row before 74)".
- `commissary.md` table: hide check "vs. the sneak DC, 2 lower in the stockroom (the stock is stacked high)" → "… (the stock is stacked high), plus your [load](rules.md#setting-out-and-coming-home)"; bolt "d20 vs. the head-home DC" → "d20 vs. the head-home DC (your load counts)".
- `reputation.md` patrol bullet: append "Your [load](rules.md#setting-out-and-coming-home) moves each by -1 to +2."
- `extending.md` "Where the numbers live" table, first row: "`sneak_dc`, `home_dc`, `flee_dc`, `bribe`, `bait_dc`, the rush refund `melee_reach`" → "`sneak_dc`, `home_dc`, `flee_dc`, `bribe`, `bait_dc`, the rush refund `melee_reach`, the load's cells and cost `load_cells` and `load` (a patch replacing `sneak_dc`, `home_dc` or `flee_dc` drops `+ val.load` unless it writes it back)".
- `README.md` § Before you go, after the "Getting carried out costs you." bullet: `- Pack light to run light. What is in your hands and the size of your backpack weigh on running, hiding and getting home: a pistol and a satchel slip away more easily, two long guns and a big pack don't. A smoke grenade covers any load.`

**Verification:** V9.
**If this fails:** text only.

---

### Step 7: Prove, build, commit

**Objective:** C5, C6, C8.
**Confidence:** High
**Depends on:** Steps 2–6

**Changes:** `dotnet $sim run <work-root> --runs 4000 --digest --tally *> <S>/run.txt`; lint; V1–V12. Commit via `stage-n-commit.ps1 <work-root> "feat(evasion): carried load moves flee, sneak, hide and home DCs" <15 files> "--trailer Projex: 2611291536-load-aware-evasion-plan.md"` with the Co-Authored-By line.

**Verification:** V1–V12.
**If this fails:** per row; a moved row 0–73 means a kit lands outside 40–79 cells or a gun prop is read — fix the kit, never the tiers.

---

## Verification Plan

`$sim` = `<ef-work>/tools/EfSim/bin/Release/net8.0/ef-sim.dll`; `<S>` scratch; commands in `<work-root>` (PowerShell).

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C8 | `dotnet $sim lint <work-root> *> <S>/lint.txt`; compare sorted `WARN` lines with `<S>/base-lint.txt` | `0 error(s)`; same 31 warnings | bad refs, missing keys |
| V2 | C4 C6 | `dotnet $sim run <work-root> --runs 4000 --digest --tally *> <S>/run.txt` | contains `ef-sim night_expeditions: all checks passed`; rows 74–81 equal Appendix A (cleared/KO/extracted; Commissary spotted/fought) | wrong tier, wrong kit, broken read |
| V3 | C5 | `python tools/matched.py sim.json <S>/run.txt <S>/ref-table.txt <S>/ref-digest.txt` | exit 0; `existing table rows identical: 74/74`; `existing digest lines identical: 74/74`; `gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS` | any existing row moved |
| V4 | C4 | `python -c` over `sim.json`: every kit has `bag_space`; every `gun` item has `cells` ∈ {10, 17}; `len(runs) == 82`; `tally[-1] == "load_cost"` | all true | missed kit/gun |
| V5 | C5 | tally block of `<S>/run.txt`, column `load_cost` | `0.00` rows 0–73; `-1.00` rows 74–76; `1.00` rows 77, 78, 80, 81; `2.00` row 79 | a kit off its band |
| V6 | C3 | python over the 3 CSVs: 1213 lines each; same key per line number; same `{n}` set per line; the 2 new ja/zh lines have no `,` after the key | all true | misaligned or broken text |
| V7 | C1 C2 | `git -C <work-root> grep -n -e '"load_cells": "run.hands_cells + run.bag_space"' -e 'val.load_cells < 100 ? 1 : 2"' -e 'val.flee_hurt + val.load"' -e '(run.hunted ? 2 : 0) + val.load"' -e 'val.heavy_bag + val.load"' -e ': 8) + val.load"' -- ExpeditionFramework` | 6 lines (rules.json 5, events.json 1) | wrong formula, missed DC |
| V8 | C2 | `git -C <work-root> grep -nE 'val\.load([^_]\|$)' -- ExpeditionFramework` | exactly: rules.json `home_dc`, `sneak_dc`, `flee_dc`; events.json patrol `wait`; kit.json `run.load_cost`; areas.json 2 HUD `when`s (7 lines) — none in `combat.json` or on bribe/smokes/talk_down/bait/fall_back | load leaking into a social or fight check |
| V9 | C7 | `git -C <work-root> grep -c -e "load" -- docs/rules.md docs/balance.md docs/testing.md docs/commissary.md docs/reputation.md docs/extending.md README.md`; `git -C <work-root> grep -n "## Carried load" -- docs/balance.md`; `git -C <work-root> grep -n "seventeen" -- docs/testing.md` | each count ≥ 1; heading present; no `seventeen` | docs not updated |
| V10 | C8 | `python tools/rumour_keys.py`; `python tools/zoh_members.py <Zoh master checkout>` | exit 0 both | text/story drift |
| V11 | C8 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<G>/Probably Stolen_Data/Managed/ -p:ZohApi=<G>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<G>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<S>/ne-install/`; same with `-p:SelfTests=true -p:InstallDir=<S>/ne-install-st/` | both exit 0 | build break (no C# change) |
| V12 | Old-EF fallback | `ef-sim lint <work-root>` with an `ef-sim` built from EF `main` before the carried-load-reads merge (e.g. `git archive` of that commit into `<S>`) | `0 error(s)`, same 31 warnings | the pack failing to load on an older EF |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 In game: pistol + knife, satchel → HUD light line (33), flee/sneak/home odds 5% better than with a medium pack; SMG + knife, large pack → heavy line (94), 5% worse; medium pack → no line | C1–C3, EF J1 | needs the running game |
| J2 ja/zh lines read natively | C3 | language judgment |
| J3 The trade-off feels like a choice (light helps, heavy costs, never hopeless) | Objective | play feel |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V7 | formulas present |
| C2 | V7, V8 | four DCs, nothing else |
| C3 | V6, J1, J2 | HUD + text |
| C4 | V4 | kits, rows, tally |
| C5 | V3, V5 | 74/74 identical; tiers right |
| C6 | V2 | probe numbers |
| C7 | V9 | docs |
| C8 | V1, V10, V11, V12 | lint, tools, builds, fallback |

---

## Rollback Plan

1. Before close: `projex-abandon.ps1 <repo-root> master projex/2611291536-load-aware-evasion --worktree`.
2. After close: `git revert` the squash commit (NE first, then the EF partner if it must go too).

---

## Appendix A: probe numbers the new rows must reproduce (`--runs 4000`)

| Row | Kit, bot | Load | Cleared | KO | Extracted | Twin | Twin cleared / KO / extracted |
|---|---|---:|---:|---:|---:|---|---|
| 74 | Sump light careful | −1 | 48.1% | 7.4% | 92.6% | 3 | 47.7 / 7.6 / 92.4 |
| 75 | Foundry light careful | −1 | 4.6% | 29.2% | 70.8% | 42 | 4.3 / 32.7 / 67.4 |
| 76 | Foundry light greedy | −1 | 7.4% | 53.7% | 46.3% | 44 | 6.4 / 56.5 / 43.5 |
| 77 | Foundry heavy careful | +1 | 39.5% | 19.4% | 80.6% | 9 | 39.5 / 19.1 / 80.9 |
| 78 | Foundry heavy greedy | +1 | 55.6% | 34.9% | 65.1% | 19 | 55.6 / 32.4 / 67.6 |
| 79 | Foundry laden greedy | +2 | 56.9% | 35.6% | 64.4% | 19 | 55.6 / 32.4 / 67.6 |
| 80 | Commissary smg-large lifter | +1 | 0.0% | 0.0% | 100.0% | 71 | 0.0 / 0.0 / 100.0 |
| 81 | Commissary smg-large greedy | +1 | 99.1% | 0.6% | 99.4% | 72 | 99.0 / 0.7 / 99.3 |

Commissary tally (spotted / fought): 80 0.31 / 0.14 (twin 0.25 / 0.11); 81 0.52 / 0.52 (twin 0.46 / 0.46).

Sensitivity across the four probed costs (KO %, −1 / 0 / +1 / +2): Annex SMG greedy 29.6 / 31.3 / 33.5 / 36.7; Annex
handmade greedy 48.5 / 54.2 / 57.4 / 60.9; Foundry SMG greedy 35.5 / 38.9 / 40.2 / 42.5; Foundry shotgun greedy 29.2 /
32.4 / 34.9 / 35.6; Sump SMG careful 1.8 / 1.9 / 2.2 / 2.6. Clears move under 1.5 pp everywhere.

If a row differs from this table, the row does not play the probed load (V5 tells which) or the EF read differs from a
constant (a weapon drawn or lost mid-night); investigate before changing numbers.

---

## Notes

### Risks

- **Live reads can be gamed** (drop the bag or gun to the ground before a check). Accepted: dropping the bag means leaving its contents; the cost is small (1–2 steps). Revisit if players report it.
- **Sprite-derived weapon sizes** (10/17): from the atlas probe (EF plan). If J1 shows other numbers, update the kit props, the comments and docs; tiers stay (they're about bag size bands).
- **Concurrent edits:** `2611291504-addon-extension-points` landed during planning (anchors updated). Tight rooms edits `rules.json` values: if it lands first, rebase and keep both terms.
- **Release:** NE before EF → in game, no cost (fallback), but `ef-sim` on the old EF rejects `sim.json`. Release order Zoh → EF → NE covers it.

### Open Questions

- [ ] none (ambiguities recorded in the report: "backpack sides" read as backpack sizes, "evasion" as getting away rather than dodging blows)
