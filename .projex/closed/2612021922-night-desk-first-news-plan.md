# The Night Desk, first news: paper cards, the night's story, the lockdown in the paper, day 7

> **Status:** Complete
> **Completed:** 2026-12-03
> **Walkthrough:** 2612021922-night-desk-first-news-walkthrough.md
> **Log:** 2612021922-night-desk-first-news-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent, news orchestration)
> **Parent:** 2611300248-night-desk-news-links-imagine.md
> **Source:** 2611300248-night-desk-news-links-imagine.md (N1, N2, N3, N5; Questions Q1–Q9 answered 2026-12-02) | 2611302101-decisions-to-review-memo.md § Rulings → "Order of work (approved)", item 5
> **Related Projex:** 2611300344-area-lockdown-content-plan.md (closed; the inquiry and blackout locks this builds on) | 2611300313-area-lockdowns-* (EF, closed; `lockdowns`, `lockdown()`) | 2612021843-deal-counter-and-black-lamp-plan.md (lands first; same files; closed: 2612021843-deal-counter-and-black-lamp-walkthrough.md) | 2611270440-ne-content-expansion-a-imagine.md (Night Conditions) | 2611122249-night-ledger-sprint.md (closed; the ledger the angles read)
> **Worktree:** Yes
> **Runs after:** approved order items 1–4 (Deal, small fixes, trade window, combat/dice queue). Re-resolve every anchor and sim row index against the base at execution; the base digests are taken then (V0).

---

## Summary

Make the game's newspaper and Night Expeditions' nights talk both ways, English text only, no framework work:

- **N1 + N5 (news → night):** three map cards (`paper_sump`, `paper_annex`, `paper_city`), first in the intel order, show while one of seven live game stories runs; each story changes tonight's run through one `val.news_*` value (finds, DCs, an encounter, the alarm). Day 7's `evidenceLockerBreakIn` puts the Annex on alert with hot finds.
- **N2 (night → news):** the night kit's `run_end` files at most one story per night through EF's `news` effect, by fixed priority; ledger counts pick the angle sentence. Boss stories print on a boss's first kill only.
- **N3 (lockdown in the paper):** the inquiry files its sealing story (as long as the lock) and a reopening story for the day the Annex opens; while the inquiry runs, the Foundry's night watch is pulled to the cordon.

**Scope:** NE only — `ExpeditionFramework/{areas,rules,events,loot,kit,enemies}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/*.md`. No C#, no EF or ZF change.
**Estimated Changes:** ~16 files; 3 intel slots, 8 values, 2 effects, 1 encounter, ~12 loot entries, 1 event choice, 9 boss hooks, ~63 text keys (en, English placeholders in ja/zh), ~14 sim rows, 2 tally names, 1 new doc.

---

## Objective

### Problem / Gap / Need

NE uses none of the news surface EF already ships (`news(ID)` read, `news` effect; EF `docs/game.md` § News). The paper and the night share nothing but the blackout lock (`areas.json` `ne_annex.lockdowns.blackout`). The user approved N1 + N2 + N3 + N5 as one plan, English first for a play test (imagine § Ranked, Feeds into).

### Decisions (ruled or defaulted; defaults reopen in Open Questions)

| # | Decision | Rejected alternative and why |
|---|---|---|
| D1 | **Paper cards borrow existing pools to pick their areas:** `paper_sump` → `word_lower` (non-empty only in the Sump), `paper_annex` → `word_security` (only the Annex), `paper_city` → `keypad` (all three). The picked id is never read | A new `paper` pool: `PackLoader` makes a slot naming a pool the area lacks a load problem (`must name one of this area's pools`), so every other pack's area extending `night_area` would stop loading — the reason `word_cordon` borrows `word_black` today. Pool entries with `when`: EF has none (`IntelRoller.RollDay` picks positions only) |
| D2 | **Foundry-only stories ride `paper_city`** (shows on every open area, text names the Foundry): no pool is non-empty in the Foundry alone (OQ1) | Per-area `intel` overrides: no deep merge (EF `packs.md` § Templates), so each area would restate all seven slots |
| D3 | **Paper slots are not `told`, `chance` 100, first in `night_area.intel`** (Q5): the paper already told the player; shows with or without Zoh Framework | Told: a customer would have to repeat the paper |
| D4 | **Run effects read named values `val.news_*` (`rules.json` `values`), each holding the area test**, as `val.trade_*` do; map `when`s read `news()` directly (`run.area_no` is 0 on the map) | Run vars set in `run_start`: one more place to keep in step; values are lazy and patchable |
| D5 | **One effect per story class, picked for legibility and zero gate risk** (all behind `val.news_*`): water finds ×2 + water gift (Sump); dark: patrol hide −2, keypads dead in a blackout; scrap: material ×2 + a looter crew (Foundry); medicine: bandages ×½ + medicine gift −2 (Sump, Annex); hunger: bait and food gift −2 (Sump, Commissary); evidence: alarm ≥ 2 + hot arms finds (Annex) | The imagine's fuller list (pump crew nod, cold-box, Commissary staff ×2, door readers): later, after the play test says which stories matter |
| D6 | **The night's story lives in the night kit's `run_end`, last** (after `rep_book`, so the angle reads the settled standing); conditions recomputed there because the area hooks (inquiry, Commissary) run after the kit (EF `run-flow.md`: kits, then the area). `commissary_spotted` becomes a value shared by both | Calling it from each area's `run_end`: the Sump and Foundry have none, and four call sites |
| D7 | **Priority (first holds, one story; Q3):** 1 Annex officers dead (`annex_dead`, imp. 7, as long as the lock) · 2 seen on the Commissary job (`commissary_raid`, 6) · 3 a boss's first kill (`boss_down`, 5) · 4 Commissary job unseen with stock taken (`commissary_short`, 4) · 5 Kade walked away again (`kade`, 4) · 6 knocked out (`found_alive`, 3) · else nothing | Every clear printing: ruled out (Q3) |
| D8 | **Angle = one sentence chosen by `cond`, no `variants`** (no dice): close call (security ≤ −50 with officers dead; Q4) · nobody killed, someone left alive · noise ≥ 12 · greed ≥ 3 · noise ≤ 3 (not knocked out) · plain | Variants: would draw from the run's stream and move outcomes in `days` rows |
| D9 | **Boss first kill is literal (Q3):** `memory.ne_news_boss_<boss>` is set at the boss's first defeat, filed or not; the nine area bosses only | Flag when printed: a first kill on an officers-dead night would print later; reopen as OQ3 |
| D10 | **The inquiry files two stories:** sealing (for the lock's days) and `annex_reopens` queued for the reopening morning; the reopening is the precinct's, not tonight's story, so it may share a morning with another NE story (OQ4) | No reopening: N3 asks for it |
| D11 | **The inquiry gets no paper card** (OQ5): the shut Annex card and the cordon card already say it; a third card on the Sump (`intel_max` 2) would drop a city card | A `paper_city` case on `lockdown()` |
| D12 | **English first (Q9); ja/zh get the English lines as placeholders** in a marked section, so `lint --strict` stays at its baseline (OQ2) | Leaving ja/zh without the keys: +~126 lint warnings, `--strict` fails |

### Success Criteria

- [x] C1 (174 of 175 rows; row 115 pins the blackout and moved by design, see log) Steps 1–2 leave every pre-existing sim row's digest and table line byte-identical to the base (news reads 0 in every old row).
- [x] C2 Step 3 changes only the Foundry rows that store an Annex inquiry; Step 4 changes digests only (published stories), never a table line.
- [x] C3 The three paper cards show only where and when ruled: water/hunger/medicine on the Sump, evidence/medicine on the Annex, blackout/power/scrap on every open area; the keypad card never shows in a blackout.
- [x] C4 (water, evidence, scrap, medicine move their twins; hunger, power and blackout twins play their base rows exactly: these players never reach those reads, see log) Each of the seven stories changes its run as D5 says (twin rows differ from their base rows only in the expected direction; `give_water` offered).
- [x] C5 A night files at most one story by D7's order, the inquiry also queues `annex_reopens`; every story renders (`ef-sim run` fails a run whose story body is empty); a boss's flag is set after its first defeat.
- [x] C6 The Foundry's night watch is absent (`run.watch_pulled` > 0) only while the Annex inquiry runs and security > −50.
- [x] C7 Gate `matched.py` ≥ +3.0 pp and equal to the base's; ButcherHunt lint clean and digests identical.
- [x] C8 `lint --strict` errors 0, warnings equal to the base's; all three CSVs and `sim.json` stay CRLF UTF-8; `rumour_keys.py` exit 0.
- [x] C9 Docs: `docs/news.md` new and linked; lockdowns, reputation, ledger, extending, testing, balance updated; no unshipped references in sources.

### Out of Scope

- N4 (customers, ZF `/ps.news_active`), N6 serials, N7–N11; any EF infra (I1–I5); price events (Q1 allows them; none here).
- ja/zh translation (after the play test; Q9). Side-passage bosses' stories (OQ6). Shutting the Sump by news (Q6 allows; no driver here).
- ButcherHunt filing its own story (Q8; BH repo).
- Installing or building into the game's mod folders (the user installs).

---

## Context

### Current State (base 2026-12-02, master `ba7088b`; line numbers orientation only)

- **Intel:** `areas.json` `templates.night_area.intel` (~197–245): `word_security`, `word_black`, `word_lower`, `word_cordon` (borrows `word_black`), `boss`, `rooms`, `keypad`; all `told`. Pools: Sump `word_lower: ["stranger"]`, Annex `word_security: ["patrol"]`, all three `keypad: ["locker"]`, Commissary all empty with `intel_max: 0`. `IntelRoller.RollDay` (EF `src/Core/ExpeditionRun.cs`): a slot whose `when` fails draws no dice; a firing slot draws `roll(100)` then one pool roll; `intel_max` keeps earlier slots first.
- **Keypad:** met only when `intel(keypad) > 0` (`events.json` `locker.enter`; scheduled by `kit.json` `night.on.run_start`).
- **news in NE:** only `news(stationWideBlackout)` on `ne_annex.lockdowns.blackout.when`.
- **Run hooks:** `kit.json` `kits.night.on.run_start` (~268–316; `word_security` sets `run.alarm` 2 directly, no ledger noise) and `run_end` (~338–388: KO cost, `ledger_log`, memory totals, `deal_remember`, `rep_book` ×5, sim resets). Area `run_end`: `ne_annex` (inquiry lock) and `ne_commissary` (spotted costs, inquiry), both after the kit.
- **Counts:** `run.kills_security` (`combat.json` defeated hook, security humans killed outright), `run.kills_human`, `run.subdued`, `run.found_items`, `run.ledger_noise/greed`, `run.commissary` (area var), `run.caught`, `run.commissary_seen`, `run.outcome_knocked_out`, `run.rival_seen`; `memory.rival_met`, `rival_outcome` (`rules.json` ~490; outcome 1 fled, 2 spared).
- **Bosses:** `enemies.json` `ne_enemy_pump_warden`, `brood_mother`, `sluice_boss` (Sump), `lockdown`, `riot_captain`, `drone_swarm` (Annex), `foreman`, `crane_operator`, `slag_leader` (Foundry); none has `on`; `ne_enemy_rival` has `on.defeated` reading `hit.soft`. No per-boss memory exists.
- **Values:** `rules.json` `values` (`bait_dc: "10 + run.alarm / 2"`, `trade_*`); `areas.json` `values.lockdown_days`.
- **Sim:** 144 rows at base (`runs[0..143]`), `tally` list at the end, rows 112–120 lockdowns; `matched.py` `EXCLUDED` covers every unpaired Annex row; gate +3.18 pp.
- **Text:** `en.csv` 1342 lines CRLF; `key,text`, bare values, commas unquoted, `{0}` args; ja/zh same keys.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | values, shared effects | 7 `news_*` values, `watch_pulled`; `bait_dc`; effects `night_story`, `news_boss_down`; `rival_outcome` sets `run.rival_walked` |
| `ExpeditionFramework/areas.json` | intel, pools, encounters, values | 3 paper slots; keypad `when`; `looter_crew`; `commissary_spotted` value |
| `ExpeditionFramework/events.json` | stranger, patrols | `give_water`; gift DCs; `patrol_wait` DC; `patrol_foundry` pulled |
| `ExpeditionFramework/loot.json` | find tables | gated water, scrap, evidence, bandage entries |
| `ExpeditionFramework/kit.json` | run hooks | evidence start; `night_story` call |
| `ExpeditionFramework/enemies.json` | 9 bosses | `on.defeated` → `news_boss_down` |
| `Localization/{en,ja,zh}.csv` | text | new section (~63 keys) |
| `sim.json`, `tools/matched.py` | sim | ~14 rows, 2 tally names, `expect.offered`, `EXCLUDED` |
| `docs/news.md` (new), `docs/{README,lockdowns,reputation,ledger,extending,testing,balance}.md` | docs | as Step 6 |

### Dependencies

- **Requires:** approved order items 1–4 merged (Deal 2612021843-deal-counter-and-black-lamp-plan.md, small fixes, trade window, combat/dice queue); this plan's files overlap all of them.
- **Blocks:** N4 (ZF customers read `news(night_expeditions:ID)` of the ids filed here); BH's own story (Q8).

### Constraints

- No reflection; no C#; EF read only (an EF plan runs in parallel there).
- Gate: every news read 0 in old rows; no dice added on old paths (D8).
- Source hygiene (SKILL.md): JSON comments carry rationale, never projex ids or labels (no "N1", "D5", filenames).
- CRLF UTF-8 for CSVs and `sim.json`: edit by exact-match replacement or append; check size and `file` before/after; never write back a file read through a stub (context-mode hook).
- Commit per step (execute-projex convention), trailer `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

### Assumptions (verify early)

- A1 Intel `title`/`description` accept a `cases` line read on the map with `news()` (`LineOf` in `PackLoader`; EF `text.md` § Lines). Verify with lint after Step 1.
- A2 A loot entry or encounter whose `when` fails is left out before the weighted roll, so a gated addition draws the same number (existing `run.area_no` gates rely on it). V2 proves it.
- A3 `set_text` with `line` works inside an enemy's `on.defeated` and the text var survives to `run_end`; `hit.soft` reads there (rival precedent).
- A4 `news` `headline`/`body` take a `cases` line and text-var args; `duration`/`days` take expressions (EF `game.md` § News).
- A5 `lockdown(ne_annex, investigation)` reads in a Foundry run and in a rules.json shared effect (EF `areas.md` § Lockdowns: "anywhere an expression does").
- A7 Area `vars` (`run.area_no`) are set before the kit's `run_start`, so `val.news_evidence` reads there.
- A6 `ef-sim` `game.news:ID` pins reach `news()` in intel `when` and in `val.` (EF `testing.md` § bridge; row 115 precedent).

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** other packs' areas extending `night_area` (get paper cards where their `word_lower`/`word_security`/`keypad` pools are non-empty, and NE's night story via the `night` kit); ButcherHunt (uses NE `fighting`/`consumables` kits, not `night`: no stories; digests must stay identical).
- **Downstream:** N4 reads these ids; the reputation doc's "a city card is never dropped" stops being strictly true on the Sump (paper first, Q5).

---

## Implementation

### Overview

Steps 1–3 are content behind reads that are 0 in every old row, proven neutral by digests. Step 4 files stories: digests move, table lines don't. Step 5 adds the rows that exercise each story; Step 6 writes docs. Text for each step lands with its step (lint needs the keys). Shell: Git Bash from the worktree root; `ef-sim` runs from `../ExpeditionFramework` (resolve the EF folder beside the main checkout if the worktree sits elsewhere: `EF=<Modding>/ExpeditionFramework`). Scratch: `SCR` = a folder outside the repo.

**Text rule for every step:** add each new key to `en.csv` in a new section appended at the end, headed `# The paper: map cards while a story runs, the night's story in tomorrow's paper (headline, then body; {0} is the angle sentence or a count)`; append the same lines, English text, to `ja.csv` and `zh.csv` under the same header plus `# English for the play test; translate before release`. Bare values, no edge spaces, CRLF.

---

### Step 1: Values and paper cards

**Objective:** the news reads and the three cards; no run change.
**Confidence:** High
**Depends on:** None

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/areas.json`, `Localization/*.csv`

**Changes:**

`rules.json` `values`, after `"trade_gunsmith": …` (comment in NE style):

```jsonc
// The game's news, read by tonight's run (docs/news.md). Each value carries its area test, so content reads only these
// and an add-on widens a story by patching one value. Map cards read news() directly: run.area_no is 0 on the map.
// Every one is 0 in a sim row without a news: pin, which keeps the balance rows as they were.
"news_water": "run.area_no == 1 && (news(water_treatment_breakdown) || news(scheduled_treatment_maintenance))",
"news_dark": "news(stationWideBlackout) || (run.area_no == 3 && (news(powerShortage) || news(powerPlantMaintenance)))",
"news_scrap": "run.area_no == 3 && news(construction_project)",
"news_medicine": "(run.area_no == 1 || run.area_no == 2) && (news(medicalSuppliesShortage) || news(oxymoreWave))",
"news_hunger": "(run.area_no == 1 || run.area_no == 4) && news(badNutrifruitHarvest)",
"news_evidence": "run.area_no == 2 && news(evidenceLockerBreakIn)",
// The Foundry's night watch is at the Annex cordon while the Precinct's inquiry runs; a hunting patrol (security
// -50 or less) is not the watch and still comes.
"watch_pulled": "lockdown(ne_annex, investigation) > 0 && game.rep.security > -50",
```

`areas.json` `night_area.intel`: insert before the `word_security` slot, and extend the slot-order comment above the list with: "The paper's cards come first of all: the only cards with a cause the player can check in the game's own newspaper, absent on most days. They borrow pools to pick their areas, as word_cordon does: word_lower is non-empty only in the Sump, word_security only in the Annex, keypad in all three; their pick is never read. Not told: the paper already told the player."

```jsonc
{
  "id": "paper_sump", "pool": "word_lower", "tone": "mixed",
  "when": "news(water_treatment_breakdown) || news(scheduled_treatment_maintenance) || news(badNutrifruitHarvest) || news(medicalSuppliesShortage) || news(oxymoreWave)",
  "title": { "cases": [
    { "when": "news(water_treatment_breakdown) || news(scheduled_treatment_maintenance)", "text": "ne_paper_water_title" },
    { "when": "news(badNutrifruitHarvest)", "text": "ne_paper_hunger_title" },
    { "text": "ne_paper_medicine_title" } ] },
  "description": { "cases": [
    { "when": "news(water_treatment_breakdown) || news(scheduled_treatment_maintenance)", "text": "ne_paper_water_desc" },
    { "when": "news(badNutrifruitHarvest)", "text": "ne_paper_hunger_desc" },
    { "text": "ne_paper_medicine_desc" } ] }
},
{
  "id": "paper_annex", "pool": "word_security", "tone": "mixed",
  "when": "news(evidenceLockerBreakIn) || news(medicalSuppliesShortage) || news(oxymoreWave)",
  "title": { "cases": [ { "when": "news(evidenceLockerBreakIn)", "text": "ne_paper_evidence_title" }, { "text": "ne_paper_medicine_title" } ] },
  "description": { "cases": [ { "when": "news(evidenceLockerBreakIn)", "text": "ne_paper_evidence_desc" }, { "text": "ne_paper_medicine_desc" } ] }
},
{
  "id": "paper_city", "pool": "keypad", "tone": "mixed",
  "when": "news(stationWideBlackout) || news(powerShortage) || news(powerPlantMaintenance) || news(construction_project)",
  "title": { "cases": [
    { "when": "news(stationWideBlackout)", "text": "ne_paper_blackout_title" },
    { "when": "news(powerShortage) || news(powerPlantMaintenance)", "text": "ne_paper_power_title" },
    { "text": "ne_paper_scrap_title" } ] },
  "description": { "cases": [
    { "when": "news(stationWideBlackout)", "text": "ne_paper_blackout_desc" },
    { "when": "news(powerShortage) || news(powerPlantMaintenance)", "text": "ne_paper_power_desc" },
    { "text": "ne_paper_scrap_desc" } ] }
},
```

Keypad slot: `"id": "keypad", "pool": "keypad", "chance": 25, "tone": "good", "told": true,` → append `"when": "!news(stationWideBlackout)",` and add to its comment: "No card in a station-wide blackout: the keypads are dead, so there is no code to pass on (the paper card says so)."

Text (en; placeholders in ja/zh):

```
ne_paper_water_title,The paper: treatment plant down
ne_paper_water_desc,Plant's down. Everyone with a jug is in the Sump tonight, and any clean bottle down there is worth carrying.
ne_paper_hunger_title,The paper: nutrifruit harvest failed
ne_paper_hunger_desc,People are hungry enough to come down here for it. Food you carry goes further with anyone you meet.
ne_paper_medicine_title,The paper: no dressings in the city
ne_paper_medicine_desc,Clinics are out of bandages, and so are the rooms below. Anyone down here will take medicine gladly.
ne_paper_evidence_title,The paper: Precinct evidence locker broken into
ne_paper_evidence_desc,The Precinct lost something last night and is looking hard. Annex Nine starts on alert, and some of what's in there is hot.
ne_paper_blackout_title,The paper: station-wide blackout
ne_paper_blackout_desc,No lights below either. Keypads are dead, and patrols can't see much better than you can.
ne_paper_power_title,The paper: power rationed
ne_paper_power_desc,The Foundry's banked and dark tonight. Its watch is working blind.
ne_paper_scrap_title,The paper: builders buying metal
ne_paper_scrap_desc,Builders are paying for scrap, so everyone's cutting it in the Foundry tonight: more metal, more crews.
```

**Rationale:** D1–D3. Slots first per Q5; `chance` default 100.
**Verification:** V1, V2 (all old rows identical: the slots' `when` is false in every old row, the keypad `when` true).
**If this fails:** a digest change means A2/A1 is wrong for slots: revert the step's commit and stop; report which rows moved.

---

### Step 2: The night under the news (N1, N5)

**Objective:** each story changes its run (D5); old rows untouched.
**Confidence:** Medium (A2 across loot and encounters)
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:** `events.json`, `rules.json`, `loot.json`, `areas.json`, `kit.json`, CSVs

**Changes:**

1. **Dark** — `events.json` `patrol_wait.check.dc`: `"(game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8) + val.load"` → `"(game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8) + val.load - (val.news_dark ? 2 : 0)"`; comment: "In the dark (a blackout, or the Foundry on rationed power) the patrol sees no better than you: 2 easier."
2. **Medicine** — `stranger.give.check.dc` `"8 - 2 * val.trade_apprentice"` → `"8 - 2 * val.trade_apprentice - 2 * val.news_medicine"`. `loot.json` `ne_supplies`: each of `bandage_item` (40), `topical_bandage_item` (20), `hemostatic_bandage_item` (20) gets `"when": "!val.news_medicine"`, and a twin entry right after it at half weight (20, 10, 10) with `"when": "val.news_medicine"`. Comment on the table: "A medical shortage halves the dressings down here too (Sump and Annex, val.news_medicine); the twin entries keep the old weights exact on every other night."
3. **Hunger** — `rules.json` `"bait_dc": "10 + run.alarm / 2"` → `"10 + run.alarm / 2 - (val.news_hunger ? 2 : 0)"`; `stranger.food.check.dc` `"10 - 2 * val.trade_apprentice"` → `"10 - 2 * val.trade_apprentice - 2 * val.news_hunger"`.
4. **Water** — new stranger choice after `seeds` (same shape; DC as medicine):

```jsonc
// While the treatment plant is down (val.news_water: the Sump), water is the gift that counts: DC 8 as medicine.
{
  "id": "give_water", "label": "ne_event_stranger_water", "info": [ { "icon": "item" }, { "text": "ne_event_stranger_water_info", "args": [ "item.name" ] } ], "group": "supplies",
  "when": "val.news_water && game.rep.lower_level > -50 && game.rep.lower_level < 50",
  "uses": { "select": "#water", "each": false, "consume": 1 },
  "do": [ { "set": { "var": "run.stranger_fate", "value": 1 } }, { "add": { "var": "run.ledger_mercy", "value": 1 } } ],
  "check": {
    "die": 20, "dc": "8 - 2 * val.trade_apprentice",
    "success": [ { "win_cue": {} }, { "say": { "text": "ne_event_stranger_water_tip", "args": ["item.name"], "tone": "good" } }, { "set": { "var": "run.searches", "value": 3 } },
      { "branch_offer": { "percent": 25, "lure": 0 } } ],
    "failure": [ { "say": { "text": "ne_event_stranger_water_thanks", "args": ["item.name"] } }, { "find_credits": { "amount": "dice(1, run.tip)" } } ]
  }
},
```

   `loot.json` `ne_tier0` after `{ "loot": "ne_sump_water", "weight": 30 }` and `ne_tier1` after its `ne_sump_water` entry: `{ "loot": "ne_sump_water", "weight": 30, "when": "val.news_water" }` (comment: "Plant down: the Sump's water finds double").
5. **Scrap** — `ne_tier2` after `metal_ingot`: `{ "item": "scrap_metal", "weight": 60, "when": "val.news_scrap" }`, `{ "item": "metal_ingot", "weight": 30, "when": "val.news_scrap" }`. `areas.json` `encounters` after `slag_scraper`: `"looter_crew": { "weight": 20, "enemies": ["ne_enemy_looter", "ne_enemy_looter"], "when": "val.news_scrap && run.depth >= 2" }` with comment "Builders buying scrap: a crew cutting metal in the Foundry. Only on those days, so the Foundry's pool weights are as before on every other night."; append `"looter_crew"` to `ne_foundry.pools.fights`.
6. **Evidence (day 7)** — `kit.json` `night.on.run_start`, after the `word_security` `if`:

```jsonc
// The day after the Precinct's evidence locker was broken into (the game's day-7 news), Annex Nine is on alert: the
// alarm starts at 2, set directly as the sweep does so the city's alert adds no ledger noise. max keeps a sweep's 2.
{ "if": { "when": "val.news_evidence", "then": [
  { "set": { "var": "run.alarm", "value": "max(run.alarm, 2)" } },
  { "say": { "text": "ne_paper_evidence_start", "tone": "bad" } }
] } },
```

   `loot.json` `ne_tier1` and `ne_tier2`: `{ "loot": "ne_arms", "weight": 30, "with": { "stolen": 60 }, "when": "val.news_evidence" }` (comment: "What walked out of the evidence locker: arms carrying the Precinct's heat, 60").
7. **Text:**

```
ne_paper_evidence_start,Lamps on every landing. The Precinct is turning the Annex over for whatever walked out of its locker.
ne_event_stranger_water,Share your water
ne_event_stranger_water_info,Hand over your {0}
ne_event_stranger_water_tip,They drink half the {0} in one go and keep the rest close. "They want a week's pay for a jug up there." They show you a way through that only the thirsty use.
ne_event_stranger_water_thanks,They hug the {0} to their chest and press a few warm credits into your hand.
```

**Rationale:** D4/D5; every new path is behind a `val.news_*` (0 in old rows); the keypad's death is the Step 1 slot `when` (no card, no keypad met).
**Verification:** V1, V2; `grep -c "val.news_" ExpeditionFramework/*.json` shows the reads.
**If this fails:** V2 names the moved rows; the usual culprit is a gated entry that still draws (A2) — move that story to a run-var gate on the room instead, or drop it from the step; never accept moved old digests here.

---

### Step 3: Where the people went (N3 mechanic)

**Objective:** while the Annex inquiry runs, the Foundry's watch post is empty.
**Confidence:** High
**Depends on:** Step 1 (`val.watch_pulled`)

**Files:** `events.json` (`patrol_foundry`), CSVs

**Changes:**

- `text.cases`: prepend `{ "when": "val.watch_pulled", "text": "ne_event_patrol_foundry_pulled" }`.
- `enter`: prepend `{ "if": { "when": "val.watch_pulled", "then": [ { "set": { "var": "run.watch_pulled", "value": 1 } }, { "set": { "var": "run.searches", "value": 1 } } ] } }`; wrap the `#smoke` hint in `{ "if": { "when": "!val.watch_pulled", "then": [ … ] } }`; the lax `say`'s `when` → `"game.rep.security >= 50 && !val.watch_pulled"`.
- `choices`: `{ "use": "patrol_smoke" }` → `{ "use": "patrol_smoke", "when": "!val.watch_pulled" }`; append ` && !val.watch_pulled` to the `when` of `watch_talk`, `watch_pay`, `refuse`, `comply`; insert `{ "use": "move_on", "when": "val.watch_pulled" }` before the last `move_on`.
- Comment above the event: "While the Precinct's inquiry keeps Annex Nine shut, the watch is at the cordon (val.watch_pulled): the post is empty, its locker unwatched (one search). The closure names where the people went, so a shut Annex makes the Foundry easier rather than only the map smaller. run.watch_pulled is for ef-sim's tally."
- Text: `ne_event_patrol_foundry_pulled,The watch post on the gantry is empty: a mug gone cold, a radio left on the cordon channel. Annex Nine has every lamp the Precinct could borrow.`

**Rationale:** imagine direction 3 ("a closure names where the people went"); reads the lock, never the area alone, so old rows without a stored lock are untouched.
**Verification:** V1, V3.
**If this fails:** revert the step's commit; Steps 1–2 stand alone.

---

### Step 4: The night files its story (N2, N3 stories)

**Objective:** at most one story a night (D7), angle by ledger (D8), inquiry sealing + reopening (D10), boss first kills (D9).
**Confidence:** Medium (A3, A4)
**Depends on:** Steps 1–3
**Verify-Projex:** Encouraged

**Files:** `rules.json`, `areas.json`, `kit.json`, `enemies.json`, CSVs

**Changes:**

1. `areas.json` `values`: add `"commissary_spotted": "run.fights > 0 || run.caught || run.commissary_seen"` (comment: "Seen on the Commissary job: read by the job's own costs and by the night's story, which runs before them in the night kit"); `ne_commissary.on.run_end`'s `{ "set": { "var": "run.commissary_spotted", "value": "run.fights > 0 || run.caught || run.commissary_seen" } }` → `"value": "val.commissary_spotted"`.
2. `rules.json` `rival_outcome.do`: append `{ "set": { "var": "run.rival_walked", "value": "arg.outcome == 1 || arg.outcome == 2" } }` (comment: "Tonight's meeting ended with him walking (ran, or let go): the night's story reads it").
3. `rules.json` `effects`, after `ledger_log`:

```jsonc
// A boss's first defeat in this save (docs/news.md): the story is written now, while the boss is known, and filed at
// run end if nothing outranks it. The flag is set on the first defeat whether or not the story is filed: boss stories
// are first kills only. A soft takedown still counts (a boss always goes down the kill branch) and gives the angle.
"news_boss_down": {
  "params": { "$boss": "" },
  "do": [ { "if": { "when": "!memory.ne_news_boss_{arg.$boss}", "then": [
    { "set": { "var": "memory.ne_news_boss_{arg.$boss}", "value": 1 } },
    { "set": { "var": "run.news_boss", "value": 1 } },
    { "set": { "var": "run.news_boss_soft", "value": "hit.soft" } },
    { "set_text": { "var": "run.$news_boss_head", "line": "ne_news_boss_{arg.$boss}" } },
    { "set_text": { "var": "run.$news_boss_lead", "line": "ne_news_boss_{arg.$boss}_body" } }
  ] } } ]
},
// The night in tomorrow's paper: the first case that holds files one story, so a night prints at most one and an
// ordinary night prints none. The kit calls it last, before the area's own run_end, so the inquiry and the Commissary
// costs are read from their inputs (kills_security, val.commissary_spotted), not from what those hooks set. The angle
// is a cond on tonight's counts, never variants: a variant would draw from the run's dice. run.news_story is for
// ef-sim's tally: the case filed.
"night_story": [
  { "set_text": { "var": "run.$news_angle", "line": { "cases": [
    { "when": "run.kills_security > 0 && game.rep.security <= -50", "text": "ne_news_angle_close" },
    { "when": "run.news_boss_soft || (run.kills_human == 0 && run.subdued > 0)", "text": "ne_news_angle_alive" },
    { "when": "run.ledger_noise >= 12", "text": "ne_news_angle_loud" },
    { "when": "run.ledger_greed >= 3", "text": "ne_news_angle_stripped" },
    { "when": "run.ledger_noise <= 3 && !run.outcome_knocked_out", "text": "ne_news_angle_quiet" },
    { "text": "ne_news_angle_plain" } ] } } },
  { "cond": [
    // The inquiry's two stories: sealed for as long as the lock (val.lockdown_days), and the reopening queued for the
    // morning after it ends. A lock already running keeps the later end (EF), so the reopening reads it too.
    { "when": "run.area_no == 2 && run.kills_security > 0", "do": [
      { "set": { "var": "run.news_story", "value": 1 } },
      { "news": { "id": "annex_dead", "importance": 7, "duration": "val.lockdown_days",
        "headline": { "cases": [ { "when": "run.kills_security >= 2", "text": "ne_news_annex_dead_many", "args": ["run.kills_security"] }, { "text": "ne_news_annex_dead" } ] },
        "body": { "text": "ne_news_annex_dead_body", "args": ["run.$news_angle"] } } },
      { "news": { "id": "annex_reopens", "importance": 3, "days": "max(lockdown(ne_annex, investigation) - 1, val.lockdown_days) + 1",
        "headline": "ne_news_annex_reopens", "body": "ne_news_annex_reopens_body" } } ] },
    { "when": "run.commissary && val.commissary_spotted", "do": [
      { "set": { "var": "run.news_story", "value": 2 } },
      { "news": { "id": "commissary_raid", "importance": 6, "duration": 2,
        "headline": { "cases": [ { "when": "run.kills_security > 0", "text": "ne_news_commissary_guard" }, { "text": "ne_news_commissary_raid" } ] },
        "body": { "text": "ne_news_commissary_raid_body", "args": ["run.$news_angle"] } } } ] },
    { "when": "run.news_boss", "do": [
      { "set": { "var": "run.news_story", "value": 3 } },
      { "news": { "id": "boss_down", "importance": 5, "duration": 2,
        "headline": { "text": "ne_news_head", "args": ["run.$news_boss_head"] },
        "body": { "text": "ne_news_boss_body", "args": ["run.$news_boss_lead", "run.$news_angle"] } } } ] },
    { "when": "run.commissary && run.found_items > 0", "do": [
      { "set": { "var": "run.news_story", "value": 4 } },
      { "news": { "id": "commissary_short", "importance": 4, "headline": "ne_news_commissary_short", "body": "ne_news_commissary_short_body" } } ] },
    // Kade walked away on a night after the one he was born (rival_met counts that night too).
    { "when": "run.rival_walked && memory.rival_met >= 2", "do": [
      { "set": { "var": "run.news_story", "value": 5 } },
      { "news": { "id": "kade", "importance": 4, "headline": "ne_news_kade", "body": "ne_news_kade_body" } } ] },
    { "when": "run.outcome_knocked_out", "do": [
      { "set": { "var": "run.news_story", "value": 6 } },
      { "news": { "id": "found_alive", "importance": 3, "body": "ne_news_found_body", "headline": { "cases": [
        { "when": "run.area_no == 1", "text": "ne_news_found_sump" }, { "when": "run.area_no == 2", "text": "ne_news_found_annex" },
        { "when": "run.area_no == 3", "text": "ne_news_found_foundry" }, { "when": "run.area_no == 4", "text": "ne_news_found_commissary" },
        { "text": "ne_news_found" } ] } } } ] }
  ] }
]
```

4. `kit.json` `night.on.run_end`: append after the `memory.ne_sim_foe` `set`: `{ "night_story": {} }` with comment "Last: the night's story reads the settled standing (the close-call angle) and the night's final counts."
5. `enemies.json`: in each of the nine area bosses, after its `"name": "ne_enemy_<boss>",` line, add `"on": { "defeated": [ { "news_boss_down": { "$boss": "<boss>" } } ] },` with `<boss>` ∈ `pump_warden`, `brood_mother`, `sluice_boss`, `lockdown`, `riot_captain`, `drone_swarm`, `foreman`, `crane_operator`, `slag_leader`.
6. **Text** (en drafts; align each boss line with that boss's own `ne_enemy_<boss>_intro`/`_rumor` facts before committing; the voice is wire copy: short, passive where the Precinct hides, the player only "a man"):

```
ne_news_head,{0}
ne_news_boss_body,{0} {1}
ne_news_angle_close,Officers questioned a shopkeeper from the lower market about ammunition sales. He was not detained.
ne_news_angle_alive,Those found were alive and bound, and declined to describe who did it.
ne_news_angle_loud,Residents report gunfire for the better part of an hour.
ne_news_angle_stripped,The place had been stripped to the pipework.
ne_news_angle_quiet,No one heard anything. A maintenance crew found the scene at shift change.
ne_news_angle_plain,The Precinct asks anyone with information to come forward.
ne_news_annex_dead,OFFICER DEAD IN ANNEX NINE
ne_news_annex_dead_many,{0} OFFICERS DEAD IN ANNEX NINE
ne_news_annex_dead_body,Precinct seals the sector pending inquiry. No arrests. A spokesman declined to say what the officers were guarding. {0}
ne_news_annex_reopens,ANNEX NINE REOPENS
ne_news_annex_reopens_body,The Precinct has lifted its cordon on Annex Nine. Its inquiry names no suspect.
ne_news_commissary_raid,COMMISSARY STORES RAIDED; STAFF DESCRIBE A MAN
ne_news_commissary_guard,COMMISSARY GUARD KILLED IN STORES RAID
ne_news_commissary_raid_body,Night staff at the Commissary stores interrupted a thief. Management puts the loss at several cases. {0}
ne_news_commissary_short,STOCK COUNT SHORT AT COMMISSARY
ne_news_commissary_short_body,Management blames rats. Staff asked what kind of rat takes tinned meat by the case were told to return to work.
ne_news_kade,ROGUE ENFORCER STILL AT LARGE
ne_news_kade_body,A former enforcer the Precinct no longer claims was seen again on the lower levels. Officers say he is not their concern. Residents disagree.
ne_news_found_sump,MAN FOUND IN SUMP OUTFLOW, ALIVE
ne_news_found_annex,MAN FOUND OUTSIDE ANNEX NINE, ALIVE
ne_news_found_foundry,MAN FOUND BELOW THE FOUNDRY, ALIVE
ne_news_found_commissary,MAN FOUND BEHIND THE COMMISSARY STORES, ALIVE
ne_news_found,MAN FOUND ON THE LOWER LEVELS, ALIVE
ne_news_found_body,He had no papers and no explanation. A clinic released him this morning.
ne_news_boss_pump_warden,PUMP HALL RUNNING UNATTENDED
ne_news_boss_pump_warden_body,Lower-level residents say the man known as the Warden has not been seen since last night. Water pressure is normal. The utility has no record of employing him.
ne_news_boss_brood_mother,SUMP NEST CLEARED
ne_news_boss_brood_mother_body,Maintenance crews report the nest under the second stair is gone, and whatever kept it. Nobody has claimed the work order.
ne_news_boss_sluice_boss,SLUICE TOLLS GO UNCOLLECTED
ne_news_boss_sluice_boss_body,The man who charged residents to pass the sluice gates did not collect today. The gates stand open.
ne_news_boss_lockdown,ANNEX SECURITY UNIT FOUND WRECKED
ne_news_boss_lockdown_body,The automated unit at Annex Nine's inner doors was found in pieces. The Precinct says it was decommissioned years ago and will not say who kept it running.
ne_news_boss_riot_captain,RIOT CAPTAIN DOWN IN ANNEX NINE
ne_news_boss_riot_captain_body,The man who ran the Annex's looter crews was found on his own barricade. The Precinct calls it a dispute among criminals.
ne_news_boss_drone_swarm,HUMMING IN ANNEX VENTS STOPS
ne_news_boss_drone_swarm_body,Residents above Annex Nine report the drones in the ducts have gone quiet. The Precinct has no record of any drones.
ne_news_boss_foreman,FOUNDRY NIGHT FOREMAN STOOD DOWN
ne_news_boss_foreman_body,The night foreman of the old works did not come up at shift change. The upper-level firm that owns the site describes him as a contractor.
ne_news_boss_crane_operator,FOUNDRY CRANE SILENT
ne_news_boss_crane_operator_body,The crane over the casting floor has not moved since last night. Its operator could not be reached.
ne_news_boss_slag_leader,SLAG HOUND PACK SCATTERED
ne_news_boss_slag_leader_body,The pack that ran the Foundry's lower yards broke up after losing its leader. Revolution organisers in the area declined to comment.
```

**Rationale:** D6–D10. Story ids are `night_expeditions:<id>` to `news()` (N4 reads them). `news` and `set_text` draw no dice, so outcomes (table lines) stay; digests move because `--digest` hashes published stories.
**Verification:** V1, V4, V5.
**If this fails:** a moved table line means a dice draw crept in (a `variants`, a `chance` condition): find it and remove it; an `ef-sim run` failure names an empty body (a text var unset: A3) — fall back to nine `cases` on a numeric `run.news_boss` (1–9 passed as an `n` param) for headline and lead.

---

### Step 5: Sim rows, tally, gate bookkeeping

**Objective:** rows that exercise every story; gate stays computed over the same pairs.
**Confidence:** High
**Depends on:** Steps 1–4
**Do-Projex:** Encouraged

**Files:** `sim.json`, `tools/matched.py`

**Changes:**

- `tally`: append `"news_story", "watch_pulled"`.
- Top-level `expect.offered`: add `"give_water"` (create the list if absent).
- Append rows at the end of `runs` (indices from the base count B; record them in the commit body and `docs/testing.md`). Bases: Sump `handmade/careful/999`, Annex `smg-5med/careful/1030`, Foundry `smg-5med/careful/1092` (rows 3, 6, 8 at base):

| # | Row (all `"runs": 2000` unless said) | Checks |
|---|---|---|
| B+0 | Sump base + `"game": { "news:water_treatment_breakdown": 1 }` | water ×2 (tally `found_items` vs row 3) |
| B+1 | Sump `kit "water", bot "trader", seed 999`, `"game": { "start.water_merchant": 1, "news:water_treatment_breakdown": 1 }` | `give_water` offered |
| B+2 | Sump base + `news:badNutrifruitHarvest` | bait/food DC |
| B+3 | Sump base + `news:medicalSuppliesShortage` | bandages ×½ |
| B+4 | Annex base + `news:medicalSuppliesShortage` | Annex medicine (EXCLUDED) |
| B+5 | Annex base + `news:evidenceLockerBreakIn` | alarm 2, hot finds (EXCLUDED) |
| B+6 | Foundry base + `news:construction_project` | `looter_crew`, scrap ×2 |
| B+7 | Foundry base + `news:powerShortage` | patrol DC −2 |
| B+8 | Sump base + `news:stationWideBlackout` | patrol DC −2 |
| B+9 | Sump base, `"runs": 200, "seed": 6101, "intel": true`, `news:water_treatment_breakdown`, `"expect": { "intel.paper_sump": { "min": 200 }, "intel.paper_annex": 0, "intel.paper_city": 0 }` | card where/when |
| B+10 | Annex base, `"runs": 200, "seed": 6102, "intel": true`, `news:evidenceLockerBreakIn`, `"expect": { "intel.paper_annex": { "min": 200 }, "intel.paper_sump": 0, "intel.paper_city": 0 }` | (EXCLUDED) |
| B+11 | Foundry base, `"runs": 200, "seed": 6103, "intel": true`, `news:construction_project`, `"expect": { "intel.paper_city": { "min": 200 }, "intel.paper_sump": 0, "intel.paper_annex": 0 }` | |
| B+12 | Sump base, `"runs": 200, "seed": 6104, "intel": true`, `news:stationWideBlackout`, `"expect": { "intel.paper_city": { "min": 200 }, "intel.keypad": 0 }` | keypad dead |
| B+13 | Sump base, `"runs": 300, "seed": 6105, "days": true`, `"memory": { "carry": true, "expect": { "ne_news_boss_pump_warden": 1, "ne_news_boss_brood_mother": 1, "ne_news_boss_sluice_boss": 1 } }` | boss flags set once (D9) |

- `matched.py` `EXCLUDED`: add B+4, B+5, B+10 with reason `"news pin: …"` (one line each, as existing entries).

**Rationale:** twins as the trade rows (one variable each); rows appended so old indices and digests stay put.
**Verification:** V5, V6, V4 (gate).
**If this fails:** an `expect` failing on B+9–B+12 points at Step 1's `when` or pool choice; on B+13, at Step 4's flag (a boss the 300 nights never killed: raise `runs` before suspecting the code).

---

### Step 6: Docs

**Objective:** the shipped record (Source Hygiene rule 1: rationale lives in docs, not projex).
**Confidence:** High
**Depends on:** Steps 1–5
**Do-Projex:** Encouraged

**Files and changes:**

- `docs/news.md` (new; spoiler note as the others): the paper cards (which story, which area, first in the order, not told); what each story does to the night (D5 table with values); the night's story (priority table, ids as `night_expeditions:ID`, importance, duration, angles; one a night; boss first kill; reopening); the watch at the cordon; save keys (`memory.ne_news_boss_<boss>`); English-only text for now; testing rows. `docs/README.md` index line.
- `docs/lockdowns.md`: § The inquiry → the paper's two stories; new § "Where the people went" (the watch); § The blackout → the paper card and dead keypads.
- `docs/reputation.md` § Standing map cards: the paper's cards come before the city's; "a city card is never dropped" → on the Sump a paper card can push one out.
- `docs/ledger.md` § Where the ledger is read back: fourth place, the paper's angle.
- `docs/extending.md`: an area extending `night_area` shows the paper cards where its `word_lower` / `word_security` / `keypad` pools are non-empty, and its nights file NE's stories through the `night` kit (KO, Kade).
- `docs/testing.md`: the new rows and tally names; `docs/balance.md`: neutrality of Steps 1–2, the Step 3 rows, the Step 4 digest re-baseline (count), the twin rows' numbers, the gate.

**Verification:** V8.
**If this fails:** docs only; fix in place.

---

## Verification Plan

Run from the worktree root (`W`) in Git Bash; `EF` = the ExpeditionFramework folder; `SCR` = a scratch folder outside both repos; `SIM="dotnet run -c Release --project tools/EfSim --"` run inside `EF`. Save every run with `> file` (UTF-8 in Git Bash; if the tool writes UTF-16, use PowerShell `| Set-Content -Encoding utf8` as `docs/testing.md` does).

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | baseline | `mkdir -p "$SCR/base/NightExpeditions" && git -C "$W" archive <base> | tar -x -C "$SCR/base/NightExpeditions" && (cd "$EF" && $SIM lint "$SCR/base/NightExpeditions" --strict > "$SCR/base_lint.txt"; $SIM run "$SCR/base/NightExpeditions" --runs 4000 --digest --tally > "$SCR/base.txt"; $SIM run ../ButcherHunt --with "$SCR/base/NightExpeditions" --runs 4000 --digest > "$SCR/bh_base.txt")` | files written; base gate via `python tools/matched.py sim.json "$SCR/base.txt"` from the base copy, exit 0 | — |
| V1 | C8, every step | `(cd "$EF" && $SIM lint "$W" --strict) | tail -3` | `0 error(s)` and the same warning count as `base_lint.txt` | missing keys, bad pools, bad values |
| V2 | C1 (Steps 1–2) | `(cd "$EF" && $SIM run "$W" --runs 4000 --digest --tally > "$SCR/sN.txt") && diff <(grep -E "^(ne_|digest )" "$SCR/base.txt") <(grep -E "^(ne_|digest )" "$SCR/sN.txt")` | empty diff, exit 0 | a news-gated change reaching old rows |
| V3 | C2, C6 (Step 3) | same run, then `diff … | grep -E "^[<>] digest runs\[" | sed -E 's/.*runs\[([0-9]+)\].*/\1/' | sort -un` | exactly the indices of Foundry rows with `lockdowns.ne_annex` (117, 119 at base) | the watch leaking past the lock |
| V4 | C2, C7 (Step 4, 5) | `python tools/matched.py sim.json "$SCR/sN.txt" "$SCR/base.txt"` | exit 0; existing table rows identical (the Step 3 rows excepted: compare against an after-Step-3 run as ref for Step 4); gate ≥ +3.0 and equal to base | dice drawn by stories; gate drift |
| V5 | C4, C5 | `(cd "$EF" && $SIM run "$W" --runs 4000 --digest --tally > "$SCR/s5.txt"; echo exit=$?) && grep -c "all checks passed" "$SCR/s5.txt"` | `exit=0`, count 1 | empty story body, failed `expect`/`offered` |
| V6 | C5, C6 | `python "$SCR/tally_check.py" sim.json "$SCR/s5.txt"` (script below) | prints `OK`, exit 0 | stories never filed; watch pulled without a lock |
| V7 | C7 | `(cd "$EF" && $SIM lint ../ButcherHunt --strict --with "$W" && $SIM run ../ButcherHunt --with "$W" --runs 4000 --digest > "$SCR/bh.txt") && diff <(grep "^digest" "$SCR/bh_base.txt") <(grep "^digest" "$SCR/bh.txt")` | lint 0/0, empty diff | NE kit changes reaching BH |
| V8 | C8, C9 | `file Localization/*.csv sim.json; python tools/rumour_keys.py; for f in en ja zh; do grep -c "^ne_paper_\|^ne_news_" Localization/$f.csv; done; grep -nE "[0-9]{10}-[a-z]|projex|\bD[0-9]+\b|\bN[1-5]\b" ExpeditionFramework/*.json | wc -l; grep -c "news.md" docs/README.md` | CRLF on all four; rumour exit 0; three equal counts (en = ja = zh); hygiene count equal to base's; ≥1 | encoding damage, parity, unshipped refs, missing index |

`$SCR/tally_check.py`:

```python
import json, sys
sim = json.load(open(sys.argv[1], encoding="utf-8"))["runs"]
out = open(sys.argv[2], encoding="utf-8").read().splitlines()
cut = out.index("tally: mean of run.NAME at run end"); names = out[cut + 1].split()[5:]
t = {int(l.split()[0][5:-1]): dict(zip(names, map(float, l.split()[-len(names):]))) for l in out[cut + 2:] if l.startswith("runs[")}
lock = [i for i, r in enumerate(sim) if r["area"] == "ne_foundry" and "ne_annex" in r.get("lockdowns", {}) and r.get("game", {}).get("rep.security", 0) > -50]
plain = [i for i, r in enumerate(sim) if r["area"] == "ne_foundry" and "lockdowns" not in r]
inq = [i for i, r in enumerate(sim) if r["area"] == "ne_annex" and r.get("days")]
assert lock and all(t[i]["watch_pulled"] > 0 for i in lock), lock
assert all(t[i]["watch_pulled"] == 0 for i in plain), plain
assert inq and all(t[i]["news_story"] > 0 for i in inq), inq
assert all(0 <= t[i]["news_story"] <= 6 for i in t)
print("OK")
```

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| Play test (the user installs): a day with a live story shows its paper card first on the right areas; the next morning's paper holds the night's story with its angle; the inquiry's two stories land on the right mornings | C3, C5 | needs the game, its news roll and its newspaper; ef-sim has no paper |
| Voice: headlines and cards read as wire copy, the player never named, the boss lines agree with each boss's own intro/rumour | C5, C9 | taste |
| Twin rows move the expected way (water/scrap finds up, bandage finds down, Annex evidence alarm) | C4 | ef-sim prints rates and means, not item names per table; read `found_items`/KO deltas against base rows |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V2 | empty diff after Steps 1, 2 |
| C2 | V3, V4 | only lock rows move (Step 3); table identical (Step 4) |
| C3 | V5 (B+9–B+12 expects) | all pass |
| C4 | V5 (offered), judgment | pass; deltas as D5 |
| C5 | V5, V6, B+13 | pass, `OK` |
| C6 | V6 | `OK` |
| C7 | V4, V7 | gate ≥ +3.0 = base; BH identical |
| C8 | V1, V8 | 0 errors, base warnings; CRLF; parity |
| C9 | V8, judgment | links present; hygiene count unchanged |

---

## Rollback Plan

1. Before close: `projex-abandon` the ephemeral branch with `--worktree` (nothing reaches master).
2. After a squash close: `git revert` the squash commit; the save keeps only `memory.ne_news_boss_*` flags and published stories, both harmless without the code (stories run out in ≤ 7 days).

---

## Notes

### Split decision

**No split — heuristic tripped but steps tightly coupled** (rationale: the user ruled one plan for N1 + N2 + N3 + N5; every step shares the `val.news_*` values, the text section and the sim baseline, and the digest proof needs them in order). Single scope (NE `.projex`), single repo.

### Risks

- **Sump card crowding:** `intel_max` 2; a paper card first can drop a city card (`word_black`/`word_lower`/`word_cordon`) or both room tips on a story day. Ruled (Q5); docs say so; kit only schedules a card's event while it shows, so nothing lies.
- **Third-party `night_area` areas** with non-empty `word_lower`/`word_security` show Sump/Annex paper text. Mitigation: extending.md; none known (ButcherHunt builds on `night_base`).
- **KO story frequency:** priority 6 on every knocked-out night may make "MAN FOUND" a weekly line. Play test decides; easy to drop a case.
- **Baked language:** stories keep the language they were filed in (EF); ja/zh players get English stories and cards until translation.
- **Other mods on the paper** ("Station Events", "Better Newspapers") may fire the vanilla ids more often or re-lay the paper: more life, nothing to do; never assume a story arrived.
- **Commissary and `news_hunger`:** the Commissary has no stranger; only standoff bait reads it there.

### Open Questions (defaults apply; the plan executes on them unless the user overrides)

- [ ] OQ1 **Foundry-only cards** (power rationing, builders): default ride `paper_city` on every open area, naming the Foundry. Alternatives: a new required pool (breaks other packs extending `night_area`) or an EF slot field (EF plan, content-driven).
- [ ] OQ2 **ja/zh during the play test:** default English placeholders in ja/zh (lint stays at baseline). Alternative: leave the keys out and accept ~126 lint warnings.
- [ ] OQ3 **Boss flag timing:** default literal first kill (flag on the first defeat, filed or not). Alternative: flag when printed.
- [ ] OQ4 **Reopening story** may share a morning with that night's own story: default allowed (it is the Precinct's notice, not a night story).
- [ ] OQ5 **No paper card for the inquiry:** default none (shut card + cordon card already say it).
- [ ] OQ6 **Side-passage bosses** (trappers, elites): default no story in this plan.
- [ ] OQ7 **Close-call angle** wording and trigger (security ≤ −50 and officers dead): default in, as drafted.
