# Trade tools are keys: what the shopkeepers carry opens rooms

> **Status:** Complete
> **Completed:** 2026-11-30
> **Walkthrough:** 2611300305-trade-tools-keys-walkthrough.md
> **Log:** 2611300305-trade-tools-keys-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** 2611291852-trades-after-dark-imagine.md
> **Source:** Orchestrator, T1 of 2611291852-trades-after-dark-imagine.md ("Trade tools are keys"). Also owns the trade sim kits and their base rows (orchestrator's sim split: T2 owns the `game.start.X` twin rows, T3 the Deal bot rule and its rows).
> **Related Projex:** 2611291852-trades-after-dark-imagine.md (T1, Measuring a trade) | T2 trade-eye and T3 Deal NE plans (authored in parallel; execute after this one, serialized: same files) | EF `game.start.ID` plan (T1 needs none of it) | 2611300231-patrol-areas-patch.md (landed on `master` as bf11eac; this plan's anchors are read on `master` a9d2ca3, after it) | 2611290350-melee-purpose-proposal.md (M8 "blades as tools", the pattern applied here)
> **Worktree:** Yes
> **Reviewed:** 2026-11-30 — 2611300320-trade-tools-keys-review.md — Verdict: Revise

---

## Summary

The game's non-gunsmith starts carry tools NE never reads. This plan makes nine of them keys, read from the bag only
(any player who buys the tool gets the same button): the chemist's `chem_scanner` and the water merchant's test strips
read the Sump's rot water and the cooler; the fence's dead `med_keycard` / `eng_keycard` (and `cmd_keycard`) open the
cooler's staff tray and the Foundry vent's panel; the rancher's and aquafarmer's `marking_pen` / `labeler_blue` make
the way home 1 easier; the rancher's `nutrifruit` becomes food; seeds are a gift for the stranger; a live `rat` is a
decoy in a standoff. Five new sim kits (`water`, `ranch`, `chem`, `fence`, `farm`) and 15 base rows measure them.

**Scope:** NE pack data only (`rules.json`, `events.json`, `kit.json`, 3 CSVs, `sim.json`) + docs. No EF, no C#.
**Estimated Changes:** 11 files (4 data, 3 locales, 4 docs); 7 new item tags, 2 widened; 5 new choices,
1 widened `uses`, 1 value; 19 text keys × 3; 5 kits, 15 rows, 2 bot rules widened in 2 bots (`careful`, `greedy`).
Executed with 6 kits and 17 rows: `chem-dust` and its 2 rows added (see the log's Deviations).
**Gate (probed in planning, see Appendix A):** rows `0–81` byte-identical (table, digest, tally); lint unchanged
(0 errors, 30 warnings); matched gate +3.27 pp PASS; ButcherHunt 25 digests identical.

### Settled decisions (ground truth over the imagine doc)

Every id below was checked in the game decompile (`ItemDirectory` `Add("id", ...)` registrations and
`NewGameData.HandleInitialItem`). Where the doc's table disagrees with what the item is, the plan follows the item:

| Doc row | Ground truth | Plan |
|---|---|---|
| `chem_scanner` → `#assay` for cooler; on `tainted` names the rot | `ChemScanner()`: targets `LIQUID_CONTAINER_TAG` / chemicals, finds no metal | ✓ `#assay`: cooler `test`, tainted `test_water`. Not `#scanner` (sunken pit is a metal scan) |
| Test strips, purification tablets → `tainted` clean; strip at `sunken` says if the dive makes you sick | Start gives `water_test_container` holding 10 `water_test_strip`, `water_tablet_container` holding 9 `water_tablet`. EF's carried list is recursive (`GetAllAfterhourOwnedItems` → `FindAllChildrenType`), so strips in the box count. `sunken` dive has no sickness (harm + bleed only) | ✓ strip → `#water_test`, tainted `test_water` (1 strip a try). ✗ strip at `sunken`: no sickness to predict. ✗ tablets: they purify a container of water; nothing at night drinks. Deferred to T4 (fill an empty bottle, purify it) |
| `med_keycard`, `eng_keycard`, `cmd_keycard`; eng card on the Foundry `door` and the vent valve | All three registered. `door` is in the Annex pool only; `vent` in the Foundry only | ✓ med card → cooler staff tray; eng card → vent panel; cmd card joins `#keycard` (Annex door), `#med_card`, `#eng_card` |
| `black_lamp`: shows a locker's owner mark | `BlackLampHelper`: a shop sign in the display case that calls thieves (`foodThief`, `pettyThief`, `thief`) to sell to the fence | ✗ deferred to T3 ("Buy them out"): a fence's signal to thieves is a dealing tool |
| `marking_pen`, `labeler_blue`: `head_home` −1 once a night | Both registered (`AnimalMarkHelper.CreateMarkingPen`, `CreateLabelerBlue`) | ✓ `#marker`: `home_dc` −1 on every try (one run ends at the first success, so "once" adds nothing); shown on `head_home`'s info |
| `serum_green`: a dose in bait knocks the animal out | `SerumGreen()`: livestock immunity serum (`liquid_livestock_immunity`), no sedative | ✗ dropped |
| Seeds, nutrient tablets: a gift worth more than food | `nutrifruit_seed`, `fillerweed_seed`; `coffee_bean` is type `SEED`; `nutrient_tablet` is plant food | ✓ `#seeds` = the two seeds + `coffee_bean`: stranger `seeds`, DC 8 (medicine's) vs food's 10. ✗ nutrient tablets |
| `kotton_fabric` binds a bleed; `coffee_bean` to a `patrol` | `KottonFabric()`: `MATERIAL` + `FILTER`, `WATER_FILTER` tag. Coffee bean is a seed | ✗ fabric: as `#medicine` it would also be picked by the stranger's `give` and the `heal` action. ✗ coffee for the patrol (now `#seeds`) |
| A live `rat`: sneak with advantage | `rat` registered; the rancher starts with six | ✓ `#decoy`: standoff `decoy`, sneak +5, rat consumed; not against all-machine groups |
| (implicit) rancher's food | Start gives 6 small `nutrifruit` (`CreateNutrifruitSmall` → id `nutrifruit`), not in `#food` | ✓ `nutrifruit` joins `#food` (feed, bait, stranger food) |

Sim kits follow "Measuring a trade" with three changes: no `unarmed` kit (packing needs a `#weapon`; T9 out of
scope), every kit carries the knife row's 3 bandages and medium backpack (54) so each differs from its twin only by
weapon and trade tools, and items that open nothing yet (tablets, serum, lamp, dream dust, fabric) are left out.

---

## Objective

### Problem / Gap / Need

Non-gunsmith starts set out with kit no room reads: two of the fence's three keycards, the chemist's scanner (not a
`#scanner`), the water merchant's strips, the rancher's food, pen and rats. No sim kit plays a trade, so nothing
measures one.

### Success Criteria

- [ ] C1 Tags: `rules.json` `item_tags` has `assay`, `water_test`, `med_card`, `eng_card`, `marker`, `seeds`, `decoy`
  as in Step 2; `keycard` gains `cmd_keycard`; `food` gains `nutrifruit`; `tool` lists the 12 new ids.
- [ ] C2 Rooms: cooler `test` takes `#assay`; new choices cooler `med_card`, tainted `test_water`, vent `eng_card`,
  stranger `seeds`, standoff `decoy`; `home_dc` subtracts `val.marked`; `head_home` shows the marked line; hints
  as Step 3.
- [ ] C3 Text: 19 keys in each of `en.csv`, `ja.csv`, `zh.csv`, placeholders identical across locales.
- [ ] C4 Gate: rows `0–81` of the run table, digest and tally byte-identical to base; `ef-sim ... all checks passed`;
  `matched.py` with base refs exit 0, `existing ... identical: 82/82` twice, gate PASS.
- [ ] C5 Sim: 5 kits, 15 rows `82–96`; `expect.offered` has `decoy`, `seeds`, `med_card`, `eng_card`, `test_water`
  (so each is offered by some row).
- [ ] C6 Lint: `0 error(s), 30 warning(s)`, sorted WARN lines identical to base.
- [ ] C7 Neighbours: ButcherHunt lint 0/0 and its digests identical with this NE vs base NE; `rumour_keys.py` exit 0.
- [ ] C8 Docs: `docs/rules.md` "Trade tools" section; `README.md` "Before you go" line; `docs/testing.md` rows
  `82–96` + kit note; `docs/balance.md` "Trade kits" section with the run's numbers.
- [ ] C9 Builds: NE plain and `-p:SelfTests=true` 0 errors; ZF ScanCheck `HARD FLAGS: 0`, `PENDING: 0`,
  `CAPABILITIES: none` on the plain build.

### Out of Scope

- `game.start.*`, `val.trade_X`, twin rows with `"game"` pins (T2); Deal, carts, regulars, the black lamp (T3);
  tablets, filling bottles, seams (T4); unarmed setting out (T9); perks (T8).
- Annex trade rows: an Annex row needs a `matched.py` pair, and a new pair moves the gate's mean. Sump and Foundry
  answer "survives like a gun / clears less"; Annex rows can come with T2 if wanted, as `EXCLUDED` entries.
- Margin tiers, `next.*` traits, advantage (Ready plans elsewhere, not executed): nothing here depends on them.
- Any EF change; any balance tuning of existing rooms.

---

## Context

### Current State (NE `master` a9d2ca3; line numbers there)

- `ExpeditionFramework/rules.json:3-23` `item_tags`: 13 tags + `tool`; `#keycard` is `sec_keycard` alone; `#food` has no
  `nutrifruit`. `:82` `home_dc` = `(run.cleared ? 4 : 4 + run.alarm / 2) + val.heavy_bag + val.load`.
- `ExpeditionFramework/events.json`: `take_stim` `:37-84` (the `tested` line `:41`); standoff `:194-294`
  (`smoke_slip` `:274-278`); stranger `:478-548` (`food` `:514-525`); vent `:1014-1056` (hint `:1016`, `valve`
  `:1038-1049`); cooler `:1057-1069` (hint `:1059`); tainted `:1078-1120` (`clean` `:1104-1111`). Pools (`areas.json`): tainted and
  sunken Sump only, door Annex only, vent Foundry only, cooler and stranger everywhere.
- `ExpeditionFramework/kit.json:230-233` `head_home`: no `info`.
- `sim.json`: 82 rows (`runs[0–81]`); careful bot rules `:203-206` (standoff) and `:212` (event pick list), greedy
  the same at `:288-291`, `:296` (positions shift once kits are added: anchor on the text, not the number).
- **ef-sim stand-in** (EF `tools/EfSim/KitBridge.cs`): `Items()` is the kit only; finds go to a ground/found list
  and are never carried; a game loot `table` rolls as an item named after the table (`accessCardTable`, never
  `med_keycard`). So `water_tablet` from `ne_sump_water` and keycards from `accessCardTable` can never show a new
  button in a row. No existing kit carries any new id (`random2` carries `sec_keycard`, `metal_scanner`,
  `bottled_water`, `cup_noodle`, ...; the dose kits `dream_dust`), which is why rows `0–81` cannot move.

### Probe (planning, scratch only)

`git archive` of NE `master` a9d2ca3 and EF `main` 4906d91 into scratch; ef-sim built from that EF; this plan's
exact edits applied to a copy; base and probe each run `--runs 4000 --digest --tally`. Results in Appendix A. Hash
recipe as V4: sha256 of the `ne_`-prefixed table lines joined by `\n`, then of the `digest runs[` lines, first 16 hex.

| | Table hash | Digest hash |
|---|---|---|
| Base (82 rows) | `e0b97f285e102b70` | `72e5885c5a534198` |
| Probe (97 rows) | `dd72fe1bf9a54ec8` | `7967535c7b9fff5b` |

The probe's run output differs from base only by the 15 new rows and by two run-time WARN lines that disappear
(`bots.careful[10]` and `bots.greedy[10]` "never picked": the `ranch` kit now feeds rats).

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | Tags, values | 7 tags, 2 widened, `tool` list, `val.marked`, `home_dc` |
| `ExpeditionFramework/events.json` | Rooms | `take_stim` text case; cooler, tainted, vent, stranger, standoff choices; 2 hints |
| `ExpeditionFramework/kit.json` | `head_home` | info line |
| `Localization/{en,ja,zh}.csv` | Text | 19 keys appended |
| `sim.json` | Sim | 5 kits, 2 bot rules × careful/greedy, 15 rows, 5 offered ids |
| `docs/rules.md`, `README.md`, `docs/testing.md`, `docs/balance.md` | Docs | see Step 7 |

### Dependencies

- **Requires:** patrol change on `master` (bf11eac, landed). Nothing else.
- **Blocks:** T2 (twin rows pin `game.start.X` on these kits/rows; its eye lines go into the same events), T3 (Deal in
  the same standoff, its rows beside these).

### Constraints

- Rows `0–81` must not move: identical table, digest and tally lines. Any difference is a bug in this change.
- New rows appended after `runs[81]` only, Sump/Foundry only (`matched.py` `PAIRS`/`FIRST_NEW` index by position and
  every Annex row needs a pair).
- Text: native en/ja/zh in NE's voice; values with leading/trailing spaces quoted (none here). Copy Step 4 verbatim:
  the probe hashes include it.
- No reflection, no C#; Source Hygiene in JSON comments (no projex ids, rationale names the rejected alternative).
- Builds pass an absolute scratch `-p:InstallDir` (the default installs into the game's `Mods`).

### Assumptions

- A1 In the game, `consume` on a `water_test_strip` inside its `water_test_container` destroys one strip: EF's
  `GameBridge.Consume` calls `GraphUtils.TryDestroyAll` on the strip `GameItem`s themselves, wherever they sit (read in
  planning); destroying an item inside a container is not played (J3). A strip the player already used by day
  (`IS_SPENT` tag) still reads as `water_test_strip` and still opens the choice: accepted, a spent strip is not told
  apart (T2 may refine with a filter if the eye cares).
- A2 The `kitchen_cleaver`'s game facts are not in any data: the `ranch` kit pins `sides: 6, bonus: 0` (EF's
  documented d6 +0) and estimates `cells 6, reach 5, breadth 2`; load stays 0 either way (6 + 54 is 40–79).
- A3 The `fence` kit's gun uses the decompile's `heavy_handmade_pistol` numbers (`InitGun(30, 30, 34, 30, 40, 40, 10)`:
  firepower 30, reliability 34, recoil 30, ergonomics 40, accuracy 40) at Good; the start's is Fair, which ef-sim
  does not model.
- A4 `nutrifruit` from `CreateNutrifruitSmall` keeps the id `nutrifruit` (decompile: `DirectoryMaster.Item("nutrifruit")`
  then sized), so the tag reaches it.
- A5 (added at execution, review) A dead `rat` (`HusbandryHelper.OnAnimalDead` sets only `ANIMAL_IS_DEAD_TAG`) keeps
  the id `rat` and still reads as `#decoy`; EF cannot filter it. Decided: the decoy text is written for a rat thrown
  wide, which holds live or dead (label, info, ok, fail in en/ja/zh); the dead rat works the same.

### Impact Analysis

- **Direct:** the files above.
- **Adjacent:** `#food` +`nutrifruit` reaches every food use (standoff `feed`/`bait`, stranger `food`, the hints for
  them); the Commissary shelf drops `nutrifruit`, so a Commissary find becomes food next night.
  `home_dc` also prices the Commissary bolt. `#tool` widens the HUD kit line.
- **Downstream:** T2/T3 plans anchor on these events and kits; ButcherHunt loads NE (checked, C7).

---

## Implementation

### Overview

Data edits in dependency order (tags → rooms → text → sim), then prove against the probe, then docs, tools, builds.
Every edit below is the probe's, verbatim.

### Step 1: Worktree, ef-sim, base outputs

**Objective:** Isolate; capture base.
**Confidence:** High
**Depends on:** None

**Files:** none (scratch `<S>`, the executor's own folder)

**Changes:** confirm `master` contains bf11eac (`git -C <repo-root> merge-base --is-ancestor bf11eac master`).
`projex-worktree.ps1 <repo-root> projex/2611300305-trade-tools-keys master` → `<work-root>`. Then (PowerShell;
archives go through files, since a pipe can mangle binary):

```powershell
git -C <EF repo> archive -o <S>/ef.tar main; mkdir <S>/ef; tar -xf <S>/ef.tar -C <S>/ef   # EF main, scratch copy
dotnet build -c Release <S>/ef/tools/EfSim
$sim = "<S>/ef/tools/EfSim/bin/Release/net8.0/ef-sim.dll"
git -C <repo-root> archive -o <S>/base.tar master; mkdir <S>/base; tar -xf <S>/base.tar -C <S>/base
dotnet $sim run <S>/base --runs 4000 --digest --tally | Set-Content -Encoding utf8 <S>/base.txt
dotnet $sim lint <S>/base | Set-Content -Encoding utf8 <S>/base-lint.txt
Select-String '^ne_' <S>/base.txt | % Line | Set-Content -Encoding utf8 <S>/base-table.txt
Select-String '^digest runs\[' <S>/base.txt | % Line | Set-Content -Encoding utf8 <S>/base-digest.txt
```

**Verification:** `base.txt` has `ef-sim night_expeditions: all checks passed`; lint `0 error(s), 30 warning(s)`; if
`master` is still a9d2ca3's content for the 7 files, V4 on `base.txt` prints `e0b97f285e102b70 72e5885c5a534198`.
**If this fails:** a different base hash means `master` moved: re-read the anchors below against it and use the new
base as the reference (V3/V5 still hold); the probe hashes then no longer apply (note it in the log).

---

### Step 2: `rules.json` tags and `home_dc`

**Objective:** C1, `val.marked`.
**Confidence:** High
**Depends on:** Step 1
**Do-Projex:** Encouraged

**Files:** `ExpeditionFramework/rules.json`

**Changes:**

```jsonc
// Before (:8-9):
    "keycard": ["sec_keycard"],
    "food": ["cup_noodle", ..., "small_morsel"],
// After:
    // The command card opens what every other card opens: the Annex door here, and the cooler and the vent below.
    "keycard": ["sec_keycard", "cmd_keycard"],
    // nutrifruit is the rancher's start food: it baits, feeds and is shared like any other.
    "food": ["cup_noodle", "cat_bar", "li_eat_snackbar", "processed_meat", "processed_cheese", "ribwich", "raw_meat", "small_raw_meat", "fat_meat", "meat_scrap", "morsel", "small_morsel", "nutrifruit"],
    // Trade tools: what the game's starts other than the gunsmith carry, read by the bag alone, so a player who buys one
    // gets the same door. assay tells the cooler's medicine from its poison and reads the Sump's rot water (the
    // chemist's scanner is not a #scanner: it finds no metal in a sunken pit); water_test reads the rot water too, one
    // strip a try. med_card opens the cooler's staff tray, eng_card the vent's maintenance panel. marker marks the
    // turns on the way in (home_dc). seeds are a gift a stranger can plant. decoy is a live animal let go in a standoff.
    "assay": ["chem_scanner"],
    "water_test": ["water_test_strip"],
    "med_card": ["med_keycard", "cmd_keycard"],
    "eng_card": ["eng_keycard", "cmd_keycard"],
    "marker": ["marking_pen", "labeler_blue"],
    "seeds": ["nutrifruit_seed", "fillerweed_seed", "coffee_bean"],
    "decoy": ["rat"],
```

`tool` list (`:21`), last line gains a comma and two lines:

```jsonc
      "small_bottled_water", "bottled_water", "large_bottled_water", "water_ration_small", "water_ration", "green_injector", "lottery_ticket",
      "cmd_keycard", "nutrifruit", "chem_scanner", "water_test_strip", "med_keycard", "eng_keycard", "marking_pen", "labeler_blue",
      "nutrifruit_seed", "fillerweed_seed", "coffee_bean", "rat"
    ]
```

`values`, before the comment `// The way home fails on a d20 under home_dc` (`:80`):

```jsonc
    // A marking pen or a labeler (#marker) marks the turns on the way in: 1 easier on the way out, every try of the night,
    // the Commissary bolt included. A choice to mark the way at the entrance was rejected: a marker carried is always
    // used, so the button would be pressed every night and only cost a click.
    "marked": "carried(#marker) > 0 ? 1 : 0",
```

and `:82` → `"home_dc": "(run.cleared ? 4 : 4 + run.alarm / 2) + val.heavy_bag + val.load - val.marked",`

**Rationale:** separate tags (not widening `#scanner`/`#keycard` for all) keep each tool to the rooms it fits: a chem
scanner in `#scanner` would also sweep the sunken pit for metal; an eng card in `#keycard` would open the Annex's
security door. `cmd_keycard` is the one card meant for everything.
**Verification:** V1, V6.
**If this fails:** revert the file in `<work-root>`.

---

### Step 3: `events.json` and `kit.json`

**Objective:** C2.
**Confidence:** High
**Depends on:** Step 2
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/events.json`, `ExpeditionFramework/kit.json`

**Changes** (indentation as in the file):

1. `take_stim` (`:41`), the `tested` line → a case so the card path gets its own line; `tested 1` keeps the same key
   and args (no digest move):

```jsonc
        // tested 1: a scanner read the vials; tested 2: a medical card opened the staff tray, whose doses are labelled.
        { "if": { "when": "arg.tested && run.natural <= 3", "then": [ { "say": { "cases": [
          { "when": "arg.tested == 2", "text": "ne_event_cooler_card_tested", "args": ["item.name"] },
          { "text": "ne_event_cooler_tested", "args": ["item.name"] } ], "tone": "good" } } ] } },
```

2. Standoff, after the `smoke_slip` choice (`:278`, before `hand_back`):

```jsonc
        // A live animal let go (#decoy, the rancher's rats): every head and nose follows it, so the sneak past is 5 easier
        // (25 in 100). Not against machines, which have no reason to look. The animal is gone either way.
        {
          "id": "decoy", "label": "ne_action_decoy", "info": [ { "icon": "item" }, { "text": "ne_action_decoy_info", "args": [ "item.name" ] } ], "group": "tactics",
          "when": "all_enemies(target.#human || target.#animal)",
          "uses": { "select": "#decoy", "each": false, "consume": 1 },
          "check": {
            "die": 20, "mod": "val.ergo + 5", "dc": "val.sneak_dc", "fail_at": 1, "pass_at": 21,
            "success": [ { "win_cue": {} }, { "say": { "text": "ne_decoy_ok", "args": ["item.name"], "tone": "good" } } ],
            "failure": [ { "fail_cue": {} }, { "say": { "text": "ne_decoy_fail", "args": ["item.name"], "tone": "bad" } }, { "fight_now": { "close": 1, "act": 1 } } ]
          }
        },
```

3. Stranger, after the `food` choice (`:525`, before `rob`):

```jsonc
        // Seeds (#seeds) are next month's food, not tonight's: DC 8 as medicine, where food is 10. Same tip and thanks.
        {
          "id": "seeds", "label": "ne_event_stranger_seeds", "info": [ { "icon": "item" }, { "text": "ne_event_stranger_seeds_info", "args": [ "item.name" ] } ], "group": "supplies",
          "when": "game.rep.lower_level > -50 && game.rep.lower_level < 50",
          "uses": { "select": "#seeds", "each": false, "consume": 1 },
          "do": [ { "set": { "var": "run.stranger_fate", "value": 1 } }, { "add": { "var": "run.ledger_mercy", "value": 1 } } ],
          "check": {
            "die": 20, "dc": 8,
            "success": [ { "win_cue": {} }, { "say": { "text": "ne_event_stranger_seeds_tip", "args": ["item.name"], "tone": "good" } }, { "set": { "var": "run.searches", "value": 3 } },
              { "branch_offer": { "percent": 25, "lure": 0 } } ],
            "failure": [ { "say": { "text": "ne_event_stranger_seeds_thanks", "args": ["item.name"] } }, { "find_credits": { "amount": "dice(1, run.tip)" } } ]
          }
        },
```

4. Vent hint (`:1016`): `"missing": "#cutter"` → `"missing": ["#cutter", "#eng_card"]`. After the `valve` choice (`:1049`, before `wait`):

```jsonc
        // An engineering card (#eng_card) opens the main's maintenance panel and shuts the feed from there: no check, no
        // noise, the same find as the wrenched valve.
        {
          "id": "eng_card", "label": "ne_event_vent_card",
          "info": [ { "icon": "item" }, { "text": "ne_event_vent_card_info", "args": [ "item.name" ] }, { "text": "ne_info_quiet", "tone": "good" } ], "group": "explore",
          "uses": { "select": "#eng_card", "each": false },
          "do": [
            { "say": { "text": "ne_event_vent_carded", "args": ["item.name"], "tone": "good" } },
            { "find_loot": {} }
          ]
        },
```

5. Cooler (`:1059-1065`): hint `"missing": "#scanner"` → `"missing": ["#scanner", "#assay", "#med_card"]`; `test`'s
   `"select": "#scanner"` → `"select": ["#scanner", "#assay"]`; after `test`:

```jsonc
        // A medical card (#med_card) opens the staff tray under the foam: labelled doses, read as a scanner reads them.
        {
          "id": "med_card", "label": "ne_event_cooler_card", "info": [ { "icon": "item" }, { "text": "ne_event_cooler_card_info", "args": [ "item.name" ] } ], "group": "supplies",
          "uses": { "select": "#med_card", "each": false },
          "do": [ { "say": { "text": "ne_event_cooler_carded", "args": ["item.name"] } }, { "take_stim": { "tested": 2 } }, { "cooler_again": {} } ]
        },
```

6. Tainted, after `clean` (`:1111`, before `back`); the hint stays `#water` (washing still helps a scanner carrier: +1 search):

```jsonc
        // Reading the water (#assay, #water_test) finds the shallow, least foul line across: no check, no harm, but no
        // free search either, which only washing gives. A scanner is tried first, so no strip is spent while it is carried.
        {
          "id": "test_water", "label": "ne_event_tainted_test", "info": [ { "icon": "item" }, { "text": "ne_event_tainted_test_info", "args": [ "item.name" ] } ], "group": "explore",
          "uses": { "select": ["#assay", "#water_test"], "each": false, "order": "item.#water_test" },
          "do": [
            { "say": { "text": "ne_event_tainted_tested", "args": ["item.name"], "tone": "good" } },
            { "if": { "when": "item.#water_test", "then": [ { "consume": 1 } ] } }
          ]
        },
```

7. `kit.json` `head_home` (`:231-232`), after `"label": "ne_action_home",`:
   `"info": [ { "when": "val.marked > 0", "text": "ne_action_home_marked", "tone": "good" } ],`

**Rationale:** new ids (not reused `card`/`test`) so `expect.offered` proves each new path is offered. Hints widen only
where a new tool does the hint's job (cooler, vent); text unchanged, so no existing log line moves. The card and
scanner paths are sure things like the scanner at `sunken`; the strip costs one strip; the decoy costs the rat.
**Verification:** V2, V6; text in Step 4 must exist before V3.
**If this fails:** revert both files.

---

### Step 4: Text (en, ja, zh)

**Objective:** C3.
**Confidence:** High
**Depends on:** Step 3
**Do-Projex:** Encouraged

**Files:** `Localization/en.csv`, `Localization/ja.csv`, `Localization/zh.csv` (UTF-8, no BOM, CRLF)

**Changes:** append at each file's end, CRLF, in this order (20 lines: header + 19 keys).

en:
```
# Trade tools: what the shopkeepers' own kit opens ({0} is the item)
ne_event_cooler_card,Card the staff tray
ne_event_cooler_card_info,Run {0} through the tray's lock
ne_event_cooler_carded,{0} clicks home. Under the foam a staff tray slides out, every vial labelled in a nurse's hand.
ne_event_cooler_card_tested,The tray {0} opened has the bad batches crossed out in red. You leave them and take a clean one.
ne_event_tainted_test,Read the water
ne_event_tainted_test_info,Test the mire with {0}
ne_event_tainted_tested,{0} gives you the line: the left edge runs shallow and the rot thins along it. You cross ankle-deep and dry off on the stone.
ne_event_vent_card,Shut it from the panel
ne_event_vent_card_info,Swipe {0} at the maintenance box
ne_event_vent_carded,The maintenance box takes {0} with a tired beep. Behind the wall the feed valve closes and the jet dies to a hiss—revealing a scorched pack in the corner beyond.
ne_event_stranger_seeds,Give them seed
ne_event_stranger_seeds_info,Hand over your {0}
ne_event_stranger_seeds_tip,They turn the {0} over in their palm like money. "Know what this is down here? Next month." They point you to a stash behind the pipes, and it's still there.
ne_event_stranger_seeds_thanks,They tuck the {0} inside their shirt, against the skin, and press a few warm credits into your hand.
ne_action_decoy,Let one loose
ne_action_decoy_info,Set your {0} running and slip past behind it
ne_decoy_ok,You set the {0} down. It bolts across the floor, every head and nose follows it, and you're past before anyone looks back.
ne_decoy_fail,The {0} freezes, then runs straight back to your boots. Every eye follows it—to you.
ne_action_home_marked,Your marks show the way out
```

ja:
```
# Trade tools: what the shopkeepers' own kit opens ({0} is the item)
ne_event_cooler_card,職員用トレイを開ける
ne_event_cooler_card_info,{0}をトレイの錠に通す
ne_event_cooler_carded,{0}を通すとカチリと鳴り、フォームの下から職員用のトレイが滑り出た。小瓶にはどれも看護師の手書きのラベルが貼ってある。
ne_event_cooler_card_tested,{0}で開けたトレイでは、危ないロットのラベルに赤で線が引いてある。それを避けて、まともな1本を取った。
ne_event_tainted_test,水を読む
ne_event_tainted_test_info,{0}で水を調べる
ne_event_tainted_tested,{0}が道筋を教えてくれた。左の縁は浅く、腐れも薄い。足首まで浸かって渡り、石の上で足を拭った。
ne_event_vent_card,保守盤から止める
ne_event_vent_card_info,保守盤に{0}を通す
ne_event_vent_carded,保守盤が疲れた電子音を立てて{0}を受け付けた。壁の向こうで給気弁が閉じ、噴流はシューという音にしぼんだ。その先の隅に、焦げたバックパックが落ちている。
ne_event_stranger_seeds,種を分ける
ne_event_stranger_seeds_info,{0}を手渡す
ne_event_stranger_seeds_tip,相手は{0}を金でも扱うように手のひらで転がした。「ここでこいつが何だかわかるか？来月の飯だ」――教えられた配管の裏を探ると、隠し物資はまだそこにあった。
ne_event_stranger_seeds_thanks,相手は{0}をシャツの内側、肌にじかに押し込むと、礼代わりにいくらかのクレジットを握らせてきた。
ne_action_decoy,放してやる
ne_action_decoy_info,{0}を走らせ、その陰を抜ける
ne_decoy_ok,{0}を床に放すと、一目散に駆けていった。連中の目も鼻もそれを追う。誰かが振り返る頃には、もう脇を抜けていた。
ne_decoy_fail,{0}は固まったかと思うと、まっすぐこちらの足元へ駆け戻ってきた。連中の目がそれを追い――こちらで止まった。
ne_action_home_marked,印が帰り道を教えてくれる
```

zh:
```
# Trade tools: what the shopkeepers' own kit opens ({0} is the item)
ne_event_cooler_card,刷开员工托盘
ne_event_cooler_card_info,用 {0} 刷开托盘的锁
ne_event_cooler_carded,{0} 咔哒一声刷过，泡沫垫下滑出一个员工托盘，每支药瓶上都贴着护士手写的标签。
ne_event_cooler_card_tested,{0} 打开的托盘里，坏批次的标签都被红笔划掉了。你避开它们，拿了一支能用的。
ne_event_tainted_test,检测水质
ne_event_tainted_test_info,用 {0} 测一测这片泥水
ne_event_tainted_tested,{0} 给你指了条路：左边沿水浅，腐水也淡。你蹚着没过脚踝的水走过去，在石头上擦干了脚。
ne_event_vent_card,从检修箱关掉
ne_event_vent_card_info,在检修箱上刷 {0}
ne_event_vent_carded,检修箱有气无力地嘀了一声，认下了 {0}。墙后的供气阀合上，喷流缩成一声嘶响；走过去一看，角落里还丢着个烧焦的背包。
ne_event_stranger_seeds,分点种子
ne_event_stranger_seeds_info,把 {0} 交给对方
ne_event_stranger_seeds_tip,对方把 {0} 捧在手心里翻看，像在数钱：“知道这玩意儿在底下是什么吗？是下个月的饭。”你照着指点去管道后头摸，藏的货果然还在。
ne_event_stranger_seeds_thanks,对方把 {0} 贴身塞进衬衫里，往你手里塞了点还带着体温的信用点。
ne_action_decoy,放它跑
ne_action_decoy_info,放开 {0}，趁乱溜过去
ne_decoy_ok,你把 {0} 往地上一放，它撒腿就跑，所有人的眼睛和鼻子都跟着它转。等有人回过头，你早已溜过去了。
ne_decoy_fail,{0} 愣了一下，接着直奔你的靴子跑了回来。所有人的目光跟着它——落到了你身上。
ne_action_home_marked,沿途的记号指着出路
```

**Rationale:** one appended block keeps parity checkable by line; NE's CSV takes the first comma as the separator, so
inner commas need no quoting (as existing lines).
**Verification:** V7.
**If this fails:** truncate the appended lines.

---

### Step 5: `sim.json`: kits, bots, rows, offered

**Objective:** C5.
**Confidence:** High
**Depends on:** Step 4

**Files:** `sim.json`

**Changes:**

1. `kits`, after `smg-large`:

```json
    "water": {
      "credits": 60,
      "bag_space": 54,
      "items": [
        { "id": "kitchen_knife", "tags": ["melee", "weapon", "in_hand"], "props": { "cells": 5, "reach": 5, "breadth": 1, "price": 45, "kinds": 1, "purposes": 1 } },
        { "id": "bandage_item", "count": 3 },
        { "id": "bottled_water", "count": 3 },
        { "id": "water_test_strip", "count": 10 }
      ]
    },
    "ranch": {
      "credits": 60,
      "bag_space": 54,
      "items": [
        { "id": "kitchen_cleaver", "tags": ["melee", "weapon", "in_hand"], "props": { "cells": 6, "reach": 5, "breadth": 2, "price": 60, "kinds": 1, "purposes": 1, "sides": 6, "bonus": 0 } },
        { "id": "bandage_item", "count": 3 },
        { "id": "nutrifruit", "count": 6 },
        { "id": "marking_pen" },
        { "id": "rat", "count": 2 }
      ]
    },
    "chem": {
      "credits": 60,
      "bag_space": 54,
      "items": [
        { "id": "kitchen_knife", "tags": ["melee", "weapon", "in_hand"], "props": { "cells": 5, "reach": 5, "breadth": 1, "price": 45, "kinds": 1, "purposes": 1 } },
        { "id": "bandage_item", "count": 3 },
        { "id": "chem_scanner" },
        { "id": "bottled_water", "count": 2 },
        { "id": "coffee_bean" }
      ]
    },
    "fence": {
      "credits": 60,
      "bag_space": 54,
      "items": [
        { "id": "heavy_handmade_pistol", "tags": ["firearm", "weapon", "in_hand"], "props": { "firepower": 30, "accuracy": 40, "recoil": 30, "ergonomics": 40, "reliability": 34, "capacity": 4, "cells": 10, "reach": 4, "breadth": 3 } },
        { "id": "heavy_pistol_ammo", "count": 2, "tags": ["ammo"], "props": { "kind": 0 } },
        { "id": "bandage_item", "count": 3 },
        { "id": "sec_keycard" },
        { "id": "med_keycard" },
        { "id": "eng_keycard" }
      ]
    },
    "farm": {
      "credits": 60,
      "bag_space": 54,
      "items": [
        { "id": "kitchen_knife", "tags": ["melee", "weapon", "in_hand"], "props": { "cells": 5, "reach": 5, "breadth": 1, "price": 45, "kinds": 1, "purposes": 1 } },
        { "id": "bandage_item", "count": 3 },
        { "id": "water_ration_small", "count": 2 },
        { "id": "nutrifruit_seed", "count": 2 },
        { "id": "fillerweed_seed", "count": 2 }
      ]
    }
```

   (`kitchen_knife` facts are EF's own sample/test values: d5 +0; see A2/A3 for the cleaver and the gun.)

2. Bots `careful` and `greedy` only (the rows' bots), two rules each, matched by text:
   - `"pick": ["smoke_slip", "sneak"]` → `"pick": ["smoke_slip", "decoy", "sneak"]`
   - event rule `"pick": ["card", "scan", "light", "cut", "pry", "food", "wire", "clean", "test", ...` →
     `"pick": ["card", "med_card", "eng_card", "scan", "light", "cut", "pry", "food", "seeds", "wire", "clean", "test_water", "test", ...`
     (rest of the list unchanged).

3. `runs`, after the last row (`smg-large` greedy, seed 3002), 15 rows `82–96`:

```json
    { "area": "ne_sump", "kit": "water", "bot": "careful", "runs": 2000, "seed": 999 },
    { "area": "ne_sump", "kit": "ranch", "bot": "careful", "runs": 2000, "seed": 999 },
    { "area": "ne_sump", "kit": "chem", "bot": "careful", "runs": 2000, "seed": 999 },
    { "area": "ne_sump", "kit": "fence", "bot": "careful", "runs": 2000, "seed": 999 },
    { "area": "ne_sump", "kit": "farm", "bot": "careful", "runs": 2000, "seed": 999 },
    { "area": "ne_sump", "kit": "water", "bot": "greedy", "runs": 2000, "seed": 998 },
    { "area": "ne_sump", "kit": "ranch", "bot": "greedy", "runs": 2000, "seed": 998 },
    { "area": "ne_sump", "kit": "chem", "bot": "greedy", "runs": 2000, "seed": 998 },
    { "area": "ne_sump", "kit": "fence", "bot": "greedy", "runs": 2000, "seed": 998 },
    { "area": "ne_sump", "kit": "farm", "bot": "greedy", "runs": 2000, "seed": 998 },
    { "area": "ne_foundry", "kit": "water", "bot": "careful", "runs": 2000, "seed": 1092 },
    { "area": "ne_foundry", "kit": "ranch", "bot": "careful", "runs": 2000, "seed": 1092 },
    { "area": "ne_foundry", "kit": "chem", "bot": "careful", "runs": 2000, "seed": 1092 },
    { "area": "ne_foundry", "kit": "fence", "bot": "careful", "runs": 2000, "seed": 1092 },
    { "area": "ne_foundry", "kit": "farm", "bot": "careful", "runs": 2000, "seed": 1092 }
```

   Seeds are the knife rows' (`runs[10]` 999, `[20]` 998, `[43]` 1092) and the handmade rows' (`[3]`, `[13]`, `[42]`):
   each trade row has a same-seed twin. T2 adds its `game.start.X` twins after these.

4. `expect.offered`: last line `"inject_immune", "inject_regen"` → `"inject_immune", "inject_regen",` plus a line
   `"decoy", "seeds", "med_card", "eng_card", "test_water"`.

**Rationale:** bot ids added to rules that no existing kit can reach change no existing decision (V3 proves it).
**Verification:** V3, V4, V5.
**If this fails:** revert `sim.json`.

---

### Step 6: Prove against the probe

**Objective:** C4, C5, C6, C7.
**Confidence:** High
**Depends on:** Step 5

**Files:** none (scratch)

**Changes:** run V3–V6, V8 from `<work-root>`.

**Verification:** V3 `all checks passed`; V5 `82/82` twice and gate PASS; V4 the probe hashes (if Step 1 matched the
base hashes); V6 lint identical; V8 ButcherHunt identical.
**If this fails:** any row `0–81` line differs → find which edit reaches an existing kit (only `random2` and the dose
kits carry tools) and fix that edit, never the rows. A new-row number differing from Appendix A with base hashes
equal → an edit differs from this plan: diff against the steps.

---

### Step 7: Docs

**Objective:** C8.
**Confidence:** High
**Depends on:** Step 6
**Do-Projex:** Encouraged

**Files:** `docs/rules.md`, `README.md`, `docs/testing.md`, `docs/balance.md`

**Changes:**

1. `docs/rules.md`: new `## Trade tools` before `## Gunsmith Expansion`: one sentence (the bag decides, any start that
   buys the tool gets it) and this table:

| Tool (`#tag`) | Items (start) | Where | What it does |
|---|---|---|---|
| `#assay` | `chem_scanner` (chemist) | Cooler; tainted water (Sump) | Tests the vials as a scanner does; reads the water: cross with no check, not used up |
| `#water_test` | `water_test_strip` (water merchant) | Tainted water | Cross with no check, one strip a try; a carried chem scanner is used first |
| `#med_card` | `med_keycard`, `cmd_keycard` (fence) | Cooler | Opens the staff tray: labelled doses, as a scanner's test |
| `#eng_card` | `eng_keycard`, `cmd_keycard` (fence) | Vent (Foundry) | Shuts the main from its panel: no check, silent, one find |
| `#keycard` | `sec_keycard`, now `cmd_keycard` | Door (Annex) | As before |
| `#marker` | `marking_pen`, `labeler_blue` (rancher, aquafarmer) | Heading home | Home DC 1 lower (5%), the Commissary bolt too; shown on the button |
| `#seeds` | `nutrifruit_seed`, `fillerweed_seed` (farmer), `coffee_bean` (chemist) | Stranger | A gift: DC 8 (food 10), same tip and thanks, counts as mercy |
| `#decoy` | `rat` (rancher) | Standoff, people or animals | Let it go: sneak 5 easier; the rat is gone |
| `#food` | now `nutrifruit` (rancher) | Feed, bait, stranger | As any food |

   Then: "Not keys (yet): water purification tablets, the black lamp, green serum, kotton fabric, nutrient tablets."

2. `README.md` "Before you go", after the "Medicine, a light, ..." bullet: one bullet: what your own trade stocks counts
   too (a chemist's scanner, a fence's keycards, a rancher's rats, a marking pen), link to `docs/rules.md#trade-tools`.
3. `docs/testing.md`: rows table gets `| 82–96 | 999, 998, 1092 | Trade kits ... |` (kits, seeds and twins as Step 5);
   a "Special row notes" bullet on the trade kits (kitchen knife facts, the cleaver's pinned `sides`, the fence gun's
   numbers, why no Annex rows, that only `careful`/`greedy` know the new ids).
4. `docs/balance.md`: `## Trade kits` after `## Carried load`: the Appendix A table (V3's actual numbers, at
   `--runs 4000`) beside each twin, and the reading: T1 alone leaves the knife-armed trades at knife level in the Sump
   (15–26% careful clear, about 15% knocked out, against handmade 47.4% / 9.1%); the rancher gains most (feeding rats,
   the decoy); the fence's 8 rounds and no blade keep it out of trouble (2.2% knocked out) and out of the boss room
   (13.0%); in the Foundry all five survive like the knife (21–24% knocked out) and clear under 8%. Say that the
   handmade-pistol target is judged on T1 + T2 + T3 together.

**Verification:** V9.
**If this fails:** docs only; fix in place.

---

### Step 8: Tools, builds, commit

**Objective:** C7, C9.
**Confidence:** High
**Depends on:** Step 7

**Files:** none new

**Changes:** V10, V11; then commit the 11 changed files by explicit path with `stage-n-commit` (worktree path),
message e.g. `feat(rooms): the shopkeepers' own kit opens rooms`, trailers `Projex: 2611300305-trade-tools-keys-plan.md`
and `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Remove `bin/`, `obj/` and scratch installs created in
the worktree.

**Verification:** V10, V11 exit 0; `git -C <work-root> status --porcelain` empty.
**If this fails:** fix the failing check; nothing to roll back in data.

---

## Verification Plan

`<S>` = the executor's scratch folder; `$sim` from Step 1; commands from `<work-root>` unless noted (PowerShell).

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1 | `git -C <work-root> grep -c -E '"(assay|water_test|med_card|eng_card|marker|seeds|decoy)": \[' -- ExpeditionFramework/rules.json`; `git -C <work-root> grep -n -e '"sec_keycard", "cmd_keycard"\]' -e '"small_morsel", "nutrifruit"\]' -e '"marked": "carried(#marker)' -e 'val.load - val.marked' -- ExpeditionFramework/rules.json` | `7`; 4 lines (keycard, food, marked, home_dc) | missing tag/value |
| V2 | C2 | `git -C <work-root> grep -c -E '"id": "(decoy|seeds|eng_card|med_card|test_water)"' -- ExpeditionFramework/events.json`; `git -C <work-root> grep -c -e '"select": \["#scanner", "#assay"\]' -e '"missing": \["#scanner", "#assay", "#med_card"\]' -e '"missing": \["#cutter", "#eng_card"\]' -e '"arg.tested == 2"' -- ExpeditionFramework/events.json`; `git -C <work-root> grep -c 'ne_action_home_marked' -- ExpeditionFramework/kit.json` | `5`; `4`; `1` | missing choice/hint |
| V3 | C4, C5 | `dotnet $sim run . --runs 4000 --digest --tally \| Set-Content -Encoding utf8 <S>/run.txt`; `Select-String 'ef-sim night_expeditions' <S>/run.txt` | `ef-sim night_expeditions: all checks passed` (no `FAIL`, so all 5 new offered ids were offered) | broken pack, unoffered path |
| V4 | C4 | `python -c "import hashlib,sys;o=open(sys.argv[1],encoding='utf-8').read().splitlines();t=[l for l in o if l.startswith('ne_')];d=[l for l in o if l.startswith('digest runs[')];print(len(t),len(d),hashlib.sha256('\n'.join(t).encode()).hexdigest()[:16],hashlib.sha256('\n'.join(d).encode()).hexdigest()[:16])" <S>/run.txt` | `97 97 dd72fe1bf9a54ec8 7967535c7b9fff5b` (only if Step 1 gave the base hashes) | edit differs from probe |
| V5 | C4 | `python tools/matched.py sim.json <S>/run.txt <S>/base-table.txt <S>/base-digest.txt` | exit 0; lines `existing table rows identical: 82/82`, `existing digest lines identical: 82/82`, `gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS` (+3.27 if base is a9d2ca3) | an existing row moved, gate |
| V5b | C4 | python: tally lines `runs[0]`–`runs[81]` of `<S>/run.txt` equal those of `<S>/base.txt` | equal | a run variable moved without a log line |
| V6 | C6 | `dotnet $sim lint . \| Set-Content -Encoding utf8 <S>/lint.txt`; compare sorted `WARN` lines with `<S>/base-lint.txt`; last line | identical; `lint night_expeditions: 0 error(s), 30 warning(s)` | bad tag/key |
| V7 | C3 | python over the 3 CSVs: each has base line count + 20; the last 20 lines have the same 19 keys in the same order; `{0}` count per key equal across locales; no duplicate keys | all true | parity, placeholders |
| V8 | C7 | `dotnet $sim lint <ButcherHunt> --with .`; `dotnet $sim run <ButcherHunt> --with . --digest` vs the same `--with <S>/base` | lint `0 error(s), 0 warning(s)`; both `all checks passed`; `digest` lines identical (25) | breaking the add-on |
| V9 | C8 | `git -C <work-root> grep -n "## Trade tools" -- docs/rules.md`; `git -C <work-root> grep -n "## Trade kits" -- docs/balance.md`; `git -C <work-root> grep -c "82–96" -- docs/testing.md`; `git -C <work-root> grep -c "trade-tools" -- README.md` | 1 line; 1 line; ≥1; ≥1 | docs missing |
| V10 | C7 | `python tools/rumour_keys.py` | exit 0, `missing: 0` | text drift |
| V11 | C9 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<G>/Probably Stolen_Data/Managed/ -p:ZohApi=<G>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<G>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<S>/ne-install/`; same with `-p:SelfTests=true -p:InstallDir=<S>/ne-install-st/`; `dotnet run --project <ZF>/tests/ScanCheck -- <S>/ne-install <G>/Probably Stolen_Data/Managed` | both builds exit 0; ScanCheck `HARD FLAGS: 0`, `PENDING: 0`, `CAPABILITIES: none` | build/scan break |

`<G>` = the game folder (absolute), `<ZF>` = the ZohFramework repo. No EF file changes, so EF `tests/Sim`, EF builds
and EF sample-pack digests are not re-run (nothing they read moved); ef-sim is EF `main` as built in Step 1.

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| J1 Text reads as NE's voice in each locale (terse, grounded, people not monsters); ja/zh natural, not translated word for word | C3 | quality of prose |
| J2 Comments: Source Hygiene (no projex ids/labels; each rationale names the rejected alternative) | C1, C2 | reading |
| J3 In game (optional, not this executor: no game launch): a chemist's scanner shows "Read the water" in the Sump's tainted room; a strip is spent from its box (A1); the `kitchen_cleaver` passes `packing.needs` (EF tags it `melee`, so it reads as `#weapon`; not yet played) | C2 | needs the game |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| C1 | V1, J2 | tags present |
| C2 | V2, V3, J2 | choices present and offered |
| C3 | V7, J1 | parity |
| C4 | V3, V4, V5, V5b | rows 0–81 identical, gate PASS |
| C5 | V3 | 97 rows, offered ids |
| C6 | V6 | lint unchanged |
| C7 | V8, V10 | neighbours unchanged |
| C8 | V9 | docs |
| C9 | V11 | builds, scan |

---

## Rollback Plan

1. Before close: `projex-abandon.ps1 <repo-root> master projex/2611300305-trade-tools-keys --worktree`.
2. After a squash merge: `git revert` the squash commit (data and docs only; no save data depends on it: no memory keys
   are written).

---

## Appendix A: probe numbers (`--runs 4000`, cleared / knocked out / extracted %)

| Row | Area | Kit | Bot | Cleared | KO | Extracted | Twin (same seed) |
|---|---|---|---|---:|---:|---:|---|
| 82 | Sump | water | careful | 15.6 | 15.7 | 84.3 | knife `[10]` 17.6 / 15.5 |
| 83 | Sump | ranch | careful | 25.7 | 14.9 | 85.2 | knife `[10]` |
| 84 | Sump | chem | careful | 16.3 | 16.2 | 83.8 | knife `[10]` |
| 85 | Sump | fence | careful | 13.0 | 2.2 | 97.8 | handmade `[3]` 47.4 / 9.1 |
| 86 | Sump | farm | careful | 16.3 | 15.2 | 84.8 | knife `[10]` |
| 87 | Sump | water | greedy | 35.1 | 43.2 | 56.8 | knife `[20]` 38.2 / 41.1 |
| 88 | Sump | ranch | greedy | 51.4 | 32.2 | 67.8 | knife `[20]` |
| 89 | Sump | chem | greedy | 34.2 | 44.1 | 56.0 | knife `[20]` |
| 90 | Sump | fence | greedy | 59.1 | 24.5 | 75.5 | handmade `[13]` 67.2 / 21.6 |
| 91 | Sump | farm | greedy | 33.5 | 45.2 | 54.8 | knife `[20]` |
| 92 | Foundry | water | careful | 4.8 | 23.3 | 76.7 | knife `[43]` 4.3 / 22.8 |
| 93 | Foundry | ranch | careful | 7.1 | 21.3 | 78.7 | knife `[43]` |
| 94 | Foundry | chem | careful | 4.4 | 24.4 | 75.7 | knife `[43]` |
| 95 | Foundry | fence | careful | 3.3 | 21.0 | 79.0 | handmade `[42]` 4.4 / 32.8 |
| 96 | Foundry | farm | careful | 4.2 | 23.1 | 76.9 | knife `[43]` |

Safety target (Sump careful ≈ handmade 47.5% clear, ≤ 9% KO; deeper: survive like a gun, clear less): after T1 no
trade kit exceeds its twin's ceiling, and none reaches the floor either; the knife trades sit at knife level. Reported,
not tuned here: the target is judged after T2 and T3.

---

## Notes

### Risks

- An edit reaching an existing kit (e.g. a tag added to an item `random2` carries) would move rows: V5/V5b catch it;
  fix the edit.
- `nutrifruit` as food reaches real saves (a Commissary find feeds rats next night): intended; documented.
- The rancher row gains most (+8 pp Sump careful clear over the knife), but not from the decoy alone: the review's
  isolation rows split it into the cleaver ≈ +4 (A2's estimated facts) and nutrifruit as food and the decoy ≈ +2–4
  each, overlapping. Within the ceiling; T2's rancher eye stacks on it, so T2 should report the rancher row first and
  not credit the decoy with the whole gain.

### Open Questions

- [ ] None blocking. For the user's information (details, not design): the black lamp moves to T3 and the tablets to
  T4 because of what the game's items are (Settled decisions); `unarmed` kit dropped with T9.

### Split verdict

No split — heuristic tripped (~760 lines, 8 steps) but steps tightly coupled (rationale: most of the length is
verbatim JSON and text so the probe hashes can be met; the gate proof needs every data edit together, and the docs
report that run).
