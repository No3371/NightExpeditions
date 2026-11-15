# Customer Rumours: told intel slots + `Stories/main.zoh` + rumour lines

> **Status:** Complete
> **Log:** 2611152343-customer-rumours-log.md
> **Completed:** 2026-11-16
> **Walkthrough:** 2611152343-customer-rumours-walkthrough.md
> **Author:** Claude Fable 5.1 (planner)
> **Parent:** 2611152305-customer-rumours-proposal.md
> **Source:** 2611152305-customer-rumours-proposal.md (Complete (Accepted))
> **Related Projex:** 2611152314-told-intel-slots-and-board-plan.md (EF: `told`, `IntelBoard`; **Requires**) | 2611152314-zoh-verb-provider-plan.md (EF: `/ef.rumour`; **Requires**) | 2611152320-zoh-optional-consumers-and-verb-providers-plan.md (ZF: `uses:`, discovery by file; **Requires**) | 2611152320-zoh-customer-small-talk-plan.md (ZF: `smalltalk:`; **Requires**) | 2611152320-zoh-regular-customer-registry-plan.md (ZF; transitive) | 2611142212-intel-cap-plan.md (closed; `intel_max`, slot order, ef-sim conventions) | 2611140132-ef-ner-capability-boundaries-explore.md
> **Worktree:** No — dirty state is untracked `.projex/` docs only; `projex/sprint/2611122249-night-ledger` is a leftover of a closed sprint; 7 files; ef-sim is driven from the EF checkout by the relative pack path the README documents (a worktree path would differ from every recorded command). Override if a parallel NER execution starts.

---

## Summary

With ZoH Framework (ZF) installed, NER's map intel reaches the player through ordinary customers' small talk: a regular customer mentions one rumour at a random moment of the visit (arrival, after a finished deal, or at dismiss) and the card appears on the area's map card right then. NER stays **data-only**: `told: true` on all five intel slots, a `Stories/main.zoh` that `uses` EF's `/ef.rumour`, and one rumour line per (area, slot, pick) in `Localization/`. No C#, no manifest change, no ZF prerequisite. Without ZF (or an EF without the provider) the cards roll at the start of the day as they do now.

**Scope:** `ExpeditionFramework/areas.json` (5 slots), new `Stories/main.zoh`, `NightExpeditionsReborn.csproj` (install copies `Stories/`), `Localization/en.csv` + `zh.csv` (43 keys each), new `tools/rumour_keys.py` (key check), `README.md`. Nothing in `src/`, `manifest.xml`, `sim.json`.
**Estimated Changes:** 7 files (2 new): ~+5 lines JSON, ~30 lines ZoH, ~90 lines CSV, ~50 lines Python, ~25 README lines, 2 csproj lines.

---

## Objective

### Problem / Gap / Need
NER's intel cards appear by themselves at the day's roll. The user wants intel to come from customers, and with both frameworks linked, telling to be the **main** source. The framework plans give a data pack everything it needs: `told: true` (EF told slots), `/ef.rumour` (EF verb provider), `uses:` + discovery by `Stories/main.zoh` (ZF providers), `smalltalk:` + `@smalltalk_*` (ZF small talk). NER has to write the data exactly as those plans fix it.

### Success Criteria
- [ ] C1 Every slot of the `night_area` template (`word_security`, `word_black`, `word_lower`, `boss`, `rooms`) carries `told: true`; `ef-sim lint --strict` on the pack exits 0 with the same text as before.
- [ ] C2 `Stories/main.zoh` exists with header `uses: ["expedition_framework"];`, `smalltalk: { chance: 60, at: ["arrive", "done", "dismiss"] };`, `required_verbs: ["ps.entry", "ef.rumour"];`, a `@schedule` that exits, and the three entries `@smalltalk_arrive` / `@smalltalk_done` / `@smalltalk_dismiss`, each: `/ef.rumour key: "rumour_{area}_{slot}_{pick}";` → decline on `?` → moment lead-in → the rumour line.
- [ ] C3 `Localization/en.csv` and `zh.csv` hold a line for every key `rumour_{area}_{slot}_{pick}` over every told slot's pool of every area (40 keys: Sump 14, Annex 14, Foundry 12) plus `rumour_lead_arrive`, `rumour_lead_done`, `rumour_lead_dismiss`; en and zh key sets equal; `tools/rumour_keys.py` exits 0.
- [ ] C4 `dotnet build` installs `Stories/main.zoh` next to the other data (csproj `InstallMod` copies `Stories\*.zoh`).
- [ ] C5 `ef-sim run --digest` output identical before/after (told slots simulate as rolled; `sim.json` untouched).
- [ ] C6 README: rumours section (what, needs ZF + EF provider, no prerequisite, without ZF intel shows as before, `chance`, EF budget, how to add a key), Files table row for `Stories/main.zoh`, Testing mentions `tools/rumour_keys.py`.
- [ ] C7 In game (user): with ZF, told cards are absent at the day's roll and appear when a regular customer talks; without ZF they roll as before.
- [ ] C8 Source hygiene: no projex ids or labels in the shipped files; comments in the story name what they reject.

### Out of Scope
- Any C# (NER's `ModEntry` stays empty), manifest, `sim.json` rows, `tools/matched.py` pair list.
- `tell: false` / `/ef.tell` (reserve-then-show on a choice): a later pass once rumours play.
- Tuning `chance` beyond the first in-game read; per-area or per-slot text variants beyond one line per key.
- Framework behaviour (roll, moments, budget, key template rules): fixed by the four framework plans; a mismatch found here is reported there, not patched here.

---

## Context

### Current State
- `ExpeditionFramework/areas.json:146-171`: the `night_area` template's `intel` list, five slots in survival order (the comment at :137-145 explains order, pools and empty pools):

| Slot | Pool | Dice | `when` | Text |
|---|---|---|---|---|
| `word_security` | `word_security` | `chance: 50` | `game.rep.security <= -50` | `ne_forecast_word_security_*` |
| `word_black` | `word_black` | `chance: 50` | `game.rep.black_market >= 50` | `ne_forecast_word_black_*` |
| `word_lower` | `word_lower` | `chance: 50` | `game.rep.lower_level >= 50` | `ne_forecast_word_lower_*` |
| `boss` | `bosses` | `chance: 50` | — | `ne_forecast_boss_title` + `{run.$pick}_rumor` |
| `rooms` | `events` | `counts: [35, 45, 20]` | — | `ne_forecast_{run.$pick}_*`, `good` list |

- Pools per area (`areas.json:241-271`): Sump `bosses` = `ne_enemy_pump_warden ne_enemy_brood_mother ne_enemy_sluice_boss`, `events` = `stranger locker patrol dark sunken barricade cooler tainted peddler`, `word_black` = `peddler`, `word_lower` = `stranger`, `word_security` = []. Annex `bosses` = `ne_enemy_lockdown ne_enemy_riot_captain ne_enemy_drone_swarm`, `events` = `stranger locker patrol dark door barricade cooler slots peddler`, `word_security` = `patrol`, `word_black` = `peddler`, `word_lower` = []. Foundry `bosses` = `ne_enemy_foreman ne_enemy_crane_operator ne_enemy_slag_leader`, `events` = `stranger locker patrol dark barricade cooler peddler vent`, `word_black` = `peddler`, others []. `intel_max` 2 (Sump) / 3.
- `Localization/en.csv` and `zh.csv`: 920 lines each, same key set, `# Section` comment lines, `key,text` (unquoted commas inside text are fine; quotes doubled inside `"…"`). Forecast text at :676-736 and :905-914; boss `_rumor` lines already in hearsay voice ("They say the Warden never goes near the old vents…").
- `NightExpeditionsReborn.csproj` `InstallMod`: copies dll + manifest, `Localization\*.csv`, `ExpeditionFramework\*.json`, `Textures\Items\*.png`. **No `Stories/`** — ZF discovers a consumer by `ModHelper.ModFileExists(id, "Stories/main.zoh")` in the installed mod folder, so without a copy step the story never reaches the game.
- `manifest.xml`: `<Prerequisites><Mod>expedition_framework</Mod></Prerequisites>`, `<Capabilities />`. Unchanged.
- Verification today: `ef-sim lint ../NightExpeditionsReborn --strict` (0/0, exit 0 on the current EfSim build) and `ef-sim run ../NightExpeditionsReborn --runs 4000` from the EF checkout; `tools/matched.py` on `--digest --tally`. Convention from 2611142212-intel-cap-plan.md: EfSim with `--no-build`; **never build NER's or EF's csproj during execution** (both install into the live `Mods/`); the user builds NER with the game closed for the in-game checks.
- Framework contracts this plan writes against (the plans win over the proposal's snippet):
  - ZF small talk: header `smalltalk: { chance: N, at: [...] };` (map literal; A1 of that plan — flat-key fallback `smalltalk_chance:` / `smalltalk_at:` only if maps fail there). Entries `@smalltalk_arrive|done|dismiss`, run as Live passes to the first line; `End` before any line (an `/exit`) → nothing injected, customer behaves as vanilla. Speaker = customer's name. Verbs after a line run when the player moves past it. `/ps.entry` returns the entry name. One talk per customer per day; shared roll `min(100, Σ chance)` across consumers.
  - ZF providers: `uses: ["expedition_framework"];` → EF's `RegisterStory` for NER with `ConsumerId = night_expeditions_reborn`. `required_verbs: "*"` strict; explicit list = each listed verb required. Any enabled mod with `Stories/main.zoh` is a consumer (no prerequisite).
  - EF told: `told: true` (Field.Flag); claimed pack's told slots skip the day's roll; `Tell` rolls the slot's own budget once a day (`chance` / `counts`), `when` at tell time, `intel_max` counts shown cards, one pool position at most once a day. ef-sim rolls told slots as today.
  - EF verb: `/ef.rumour key: "…" area: "…" slot: "…" tell: bool;` → filled key (string) or `null` = ZoH `?` when no candidate. `IntelRoller.CardKey` fills `{area}` (area id without pack prefix → `ne_sump`), `{slot}` (slot id), `{pick}` (pick id without pack prefix → `peddler`, `ne_enemy_pump_warden`). Default template `rumour_{pick}`.
- ZoH 0.20 (ZF README + vendored lexer): nothing is written `?` only (`nothing` is a plain name); `/if` needs a boolean, `is:` compares any value → `/if *x, is: ?, /exit;;`; `:: comment`; `/exit;` ends; `-> *var` captures a return; named params `name: value`; `${…}` interpolates in strings, `\$` escapes; CSV text is shown as written.

### Key Files

> Quick reference; per-step changes below.

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/areas.json` | intel slots | `"told": true` on 5 template slots; comment |
| `Stories/main.zoh` (new) | ZF consumer story | header + `@schedule` + 3 small-talk entries |
| `NightExpeditionsReborn.csproj` | install | copy `Stories\*.zoh` |
| `Localization/en.csv`, `zh.csv` | text | `# Customer rumours` section: 3 lead-ins + 40 rumour keys |
| `tools/rumour_keys.py` (new) | check | every told pool pick has its key in both csv files |
| `README.md` | docs | Files row, "Customer rumours" section, Testing line |

### Dependencies
- **Requires:** 2611152314-told-intel-slots-and-board-plan.md and 2611152314-zoh-verb-provider-plan.md merged in EF and EfSim rebuilt after them (lint knows `told`); 2611152320-zoh-optional-consumers-and-verb-providers-plan.md and 2611152320-zoh-customer-small-talk-plan.md (and its prerequisite 2611152320-zoh-regular-customer-registry-plan.md) merged in ZF. For C7 the user has both frameworks built and installed. This plan executes **last**.
- **Blocks:** nothing.

### Constraints
- Data-only: no edit under `src/`, no `manifest.xml` change, no prerequisite on `zoh_framework`.
- Baselines: `lint --strict` text and `run --digest` output identical before/after (told slots simulate as rolled; nothing else in the pack changes).
- No csproj build in execution (installs into the live game). EfSim always `--no-build` from the EF checkout.
- Story syntax exactly as the framework plans and ZF README write it; `required_verbs` lists verbs explicitly (never `"*"`, so a future EF without the provider degrades to a logged skipped line, not a load error — ZF rule).
- Source Hygiene: story comments (`::`) and csv section comments carry no projex ids/labels; rationale comments name the rejected alternative.

### Assumptions (verify early)
- A1 `{area}` fills as `ne_sump` / `ne_annex` / `ne_foundry` and `{pick}` as the bare pool id (`peddler`, `ne_enemy_pump_warden`): area ids are `pack:area`, pool ids `pack:id` (EF `PackLoader` qualifies with `pack + ":"`), `CardKey` strips through the first `:`. Verify before Step 3: `grep -n 'IndexOf(' <ef>/src/Core/ExpeditionRun.cs` shows `CardKey`'s `Bare`, and `<ef>/tests/Sim` `TestCardKey` is green. If `{area}` came out qualified, the key list changes shape → stop and re-derive the 40 keys from `tools/rumour_keys.py` (it computes them from the same rule; adjust its one `bare()` helper).
- A2 Braces in a ZoH string literal are plain text (only `${` starts interpolation; `{` is a token outside strings only). Verify: J1 (story loads without `invalid_syntax`). Fallback: drop `key:` and use EF's default `rumour_{pick}`, merging the five colliding lines (see Step 3 rationale) — the Related plan's A1-style note, not a NER code change.
- A3 A consumer story with no `scenes:` header registers with `0 scenes` and no warning (ZF `ScenePump.ReadScenes` with the key absent). Verify: J1 log line `Story mod night_expeditions_reborn: 0 scenes, uses: expedition_framework, C# verbs: ef.rumour, ef.tell`. Fallback: add `scenes: [];` to the header.
- A4 ~~`IntelBoard.Tell` picks among all of the pack's areas, including undiscovered ones~~ Superseded 2026-11-15: EF's told plan (2611152314-told-intel-slots-and-board-plan.md, Revision Log) now skips areas where `ExpeditionLocation.IsDiscovered()` is false, so rumours never name a locked area. J6 confirms it from NER's side.
- A5 `is: ?` compares a captured `null` return to nothing (ZF README: a verb's `null` is `nothing`; lexer: `?` is the Nothing token, as in `/jump ?, *entry;`). Verify: J2 — a customer who rolls a talk after the day's budget is spent says nothing (no raw key, no empty line).
- A6 The EfSim build used for V0/V2/V3 is built after the EF told plan (otherwise `told` is an unknown-key warning and `--strict` fails). Verify: `git -C <ef> log --oneline -20` lists both EF plan commits and `<ef>/tools/EfSim/bin/Release/net8.0/ef-sim.dll` is newer than them.

### Impact Analysis
- **Direct:** the 7 files above.
- **Adjacent:** `kit.json` schedules the `word_*` events only while the card shows — unchanged, since told cards use the same `ef_intel_{slot}_{i}` counters. `events.json` / room scheduling read `intel(id)` as before. `sim.json` rows with `"intel": true` (31-34 and their Foundry twins) see told slots rolled, so `expect` blocks hold.
- **Downstream:** with ZF present the whole intel layer becomes customer-driven (all five slots told): a day in which no eligible customer talks shows no NER cards. Intended (user: telling is the main source); `chance: 60` and J7 tune it. Other ZF consumers that add small talk share the 100% roll cap with NER's 60.

---

## Implementation

### Overview
Data first (slots), then the story + install copy, then the text with its check script, then README. Steps 1 and 3 are verifiable offline (lint/run/keys); the story is verified in game. Every key is derived mechanically from `areas.json` by `tools/rumour_keys.py`, so the list below and the check cannot drift.

### Step 1: `told: true` on the five template slots

**Objective:** C1.
**Confidence:** High
**Depends on:** None (A6 for the lint check)
**Do-Projex:** Encouraged

**Files:**
- `ExpeditionFramework/areas.json`

**Changes:** add `"told": true` to each of the five slot objects in `templates.night_area.intel` (:147-170), after `"pool"`/dice and before `"title"` or on the id line; and extend the slot-order comment (:137-145) with one sentence:

```json
// Before (one slot shown; same for the other four):
        {
          "id": "boss", "pool": "bosses", "chance": 50, "tone": "bad",
          "title": { "text": "ne_forecast_boss_title", "args": [ { "text": "{run.$pick}" } ] },
          "description": "{run.$pick}_rumor"
        },

// After:
        {
          "id": "boss", "pool": "bosses", "chance": 50, "tone": "bad", "told": true,
          "title": { "text": "ne_forecast_boss_title", "args": [ { "text": "{run.$pick}" } ] },
          "description": "{run.$pick}_rumor"
        },
```

Comment sentence to append to the block at :137-145: `Every slot is told: with ZoH Framework installed, Stories/main.zoh hands the cards out through customers' small talk instead of the day's roll (same budget, same intel_max, same counters); without it they roll as before. The city cards are told too: "security is sweeping the Annex" is exactly what a customer would pass on.`

Per-slot choice (all five **told**):

| Slot | Told | Why |
|---|---|---|
| `word_security` | yes | "Security is sweeping the Annex tonight, your name on their list" is street talk by nature (the slot is literally "word") |
| `word_black` | yes | "A peddler is asking after you" — gossip from the trade side |
| `word_lower` | yes | "Someone in the Sump knows your name" — word from the underlevel |
| `boss` | yes | its description key is already `_rumor`; "They say the Warden…" |
| `rooms` | yes | room tips are what the street says about a place (EF intel.md's own definition) |

None reads wrong as gossip: no slot is a forecast of weather/time or a mechanical schedule; every card is phrased as something heard. The empty pools (`word_security` in Sump/Foundry, `word_lower` in Annex/Foundry) stay empty: `TellCandidates` skips a poolless/empty slot before any dice, as the roll does today.

**Rationale:** the alternative — telling only `rooms` and `boss`, leaving the city cards rolled — would split one surface into two behaviours (some cards appear at dawn, some from customers) and contradicts "telling is the main source". Rejected.

**Verification:** V1 (count), V2 (lint identical, exit 0), V3 (run digest identical).

**If this fails:** `git checkout -- ExpeditionFramework/areas.json`.

---

### Step 2: `Stories/main.zoh` + csproj install copy

**Objective:** C2, C4.
**Confidence:** Medium (syntax fixed by the framework plans; first played in J1-J3)
**Depends on:** None
**Verify-Projex:** Encouraged (re-read the header and entry forms against the landed ZF README § Small talk and § Verb providers and EF `docs/zoh.md` before writing; those docs are the shipped contract)

**Files:**
- `Stories/main.zoh` (new)
- `NightExpeditionsReborn.csproj`

**Changes:**

```zoh
Night Expeditions Reborn
uses: ["expedition_framework"];
smalltalk: { chance: 60, at: ["arrive", "done", "dismiss"] };
required_verbs: ["ps.entry", "ef.rumour"];
===

:: Text arguments are keys into Localization/<language>.csv.
:: This story sends no customers of its own: ordinary customers carry the pack's intel as small talk.
/ps.entry; -> *entry;
/jump ?, *entry;

:: Nothing to queue; the label exists so the daily schedule run finds it.
@schedule
/exit;

:: One rumour per talk. /ef.rumour hands out one of this pack's told intel cards (the card shows on the map at
:: that moment) and returns its text key, or ? when nothing is left to tell today; then the entry ends before its
:: first line and the customer talks as usual. The key names area, slot and pick rather than the pick alone: a
:: peddler the street talks about (rooms) and a peddler asking after you (word_black) are different cards, and
:: the line has to say which destination it is about.
@smalltalk_arrive
/ef.rumour key: "rumour_{area}_{slot}_{pick}"; -> *rumour;
/if *rumour, is: ?, /exit;;
/converse "rumour_lead_arrive";
/converse *rumour;

@smalltalk_done
/ef.rumour key: "rumour_{area}_{slot}_{pick}"; -> *rumour;
/if *rumour, is: ?, /exit;;
/converse "rumour_lead_done";
/converse *rumour;

@smalltalk_dismiss
/ef.rumour key: "rumour_{area}_{slot}_{pick}"; -> *rumour;
/if *rumour, is: ?, /exit;;
/converse "rumour_lead_dismiss";
/converse *rumour;
```

Notes for the executor:
- `/ef.rumour` runs **before** the first line, so the card is told at the moment ZF probes the entry: at arrival for `arrive`, when business is done for `done` (lazy gate), at the Dismiss press for `dismiss`. A `?` return ends the entry with no line → ZF injects nothing (its "nothing to say" path).
- `ps.entry` is listed because the preamble calls it; `ef.tell` is not used, so not listed. No `"*"`: with an EF that lacks the provider, the story then loads and only the `/ef.rumour` line is skipped (logged), instead of failing the load.
- `scenes:` is omitted (A3); add `scenes: [];` only if J1 shows a warning.
- Three entries with the same body (not one shared label) because ZF arms each moment by its own label and the lead-in differs per moment; a `/jump` to a shared tail was considered and rejected as three lines saved against a less readable file.

```xml
<!-- NightExpeditionsReborn.csproj, InstallMod -->
<!-- Before: -->
      <Art Include="Textures\Items\*.png" />
    </ItemGroup>
    <Copy SourceFiles="$(TargetPath);manifest.xml" DestinationFolder="$(InstallDir)" />
<!-- After: -->
      <Art Include="Textures\Items\*.png" />
      <Stories Include="Stories\*.zoh" />
    </ItemGroup>
    <Copy SourceFiles="$(TargetPath);manifest.xml" DestinationFolder="$(InstallDir)" />
    <Copy SourceFiles="@(Stories)" DestinationFolder="$(InstallDir)Stories\" />
```

**Rationale:** `chance: 60` as the proposal says (telling is the main source; EF's budget caps the cards at what the roll would have shown, so a high chance cannot over-produce). All three moments so the same rumour can come at arrival, after a deal or on leaving (varied timing). The install copy is the one build-file change: without it ZF never sees the story (discovery is by the installed file).

**Verification:** V4 (story greps), V5 (csproj grep; manifest/src untouched), J1-J3.

**If this fails:** delete `Stories/main.zoh`; `git checkout -- NightExpeditionsReborn.csproj`.

---

### Step 3: Rumour text (en + zh) and `tools/rumour_keys.py`

**Objective:** C3.
**Confidence:** High (key list mechanical; wording is judgment)
**Depends on:** Step 1 (the script reads `told` from `areas.json`); A1

**Files:**
- `Localization/en.csv`
- `Localization/zh.csv`
- `tools/rumour_keys.py` (new)

**Changes:**

Key list — exactly these 43, appended as a new section at the end of both csv files (same order in both):

```
# Customer rumours: ZoH Framework small talk. One line per told card, key = rumour_<area>_<slot>_<pick>
rumour_lead_arrive
rumour_lead_done
rumour_lead_dismiss
rumour_ne_sump_word_black_peddler
rumour_ne_sump_word_lower_stranger
rumour_ne_sump_boss_ne_enemy_pump_warden
rumour_ne_sump_boss_ne_enemy_brood_mother
rumour_ne_sump_boss_ne_enemy_sluice_boss
rumour_ne_sump_rooms_stranger
rumour_ne_sump_rooms_locker
rumour_ne_sump_rooms_patrol
rumour_ne_sump_rooms_dark
rumour_ne_sump_rooms_sunken
rumour_ne_sump_rooms_barricade
rumour_ne_sump_rooms_cooler
rumour_ne_sump_rooms_tainted
rumour_ne_sump_rooms_peddler
rumour_ne_annex_word_security_patrol
rumour_ne_annex_word_black_peddler
rumour_ne_annex_boss_ne_enemy_lockdown
rumour_ne_annex_boss_ne_enemy_riot_captain
rumour_ne_annex_boss_ne_enemy_drone_swarm
rumour_ne_annex_rooms_stranger
rumour_ne_annex_rooms_locker
rumour_ne_annex_rooms_patrol
rumour_ne_annex_rooms_dark
rumour_ne_annex_rooms_door
rumour_ne_annex_rooms_barricade
rumour_ne_annex_rooms_cooler
rumour_ne_annex_rooms_slots
rumour_ne_annex_rooms_peddler
rumour_ne_foundry_word_black_peddler
rumour_ne_foundry_boss_ne_enemy_foreman
rumour_ne_foundry_boss_ne_enemy_crane_operator
rumour_ne_foundry_boss_ne_enemy_slag_leader
rumour_ne_foundry_rooms_stranger
rumour_ne_foundry_rooms_locker
rumour_ne_foundry_rooms_patrol
rumour_ne_foundry_rooms_dark
rumour_ne_foundry_rooms_barricade
rumour_ne_foundry_rooms_cooler
rumour_ne_foundry_rooms_peddler
rumour_ne_foundry_rooms_vent
```

Rules for every line:
- One csv line, no line break, ≤ 120 characters; no `"` and no `$` (the csv shows text as written; ZF shows the key when missing).
- Spoken by an ordinary customer: hearsay register ("Heard…", "They say…", "Word is…", "Somebody…"), present tense, second person where it addresses the player.
- Names the destination as the player knows it: **the Sump**, **Annex Nine** / **the Annex**, **the Foundry**. Bosses by display name (Pump Warden, Brood Mother, Sluice Boss, Lockdown Unit, Riot Captain, drone swarm, Foreman, Crane Operator, slag pack leader).
- Says what is there, never the mechanics: no DCs, alarm values, item names as "Helps:" — the card (title/desc/effect) carries those once the player opens the map.
- `good`-list picks (`locker`, `sunken`, `peddler`, `slots`, `cooler`, `stranger`) read as an opening; the rest as a warning; `word_*` lines carry the reputation flavour of their card (`…asking after you`, `…your name is on their list`, `…knows your name`).
- Lead-ins are generic (any customer, any day), one short sentence each, and read as a pivot into the rumour: arrive = before business; done = after a finished deal; dismiss = on the way out.
- zh: same keys, same order, translated in `zh.csv`'s existing voice (see its `ne_forecast_*` and `_rumor` lines); not a word-for-word carry of en.

Draft en lines (final wording at execution; keep the rules above):

```
rumour_lead_arrive,Before we get to business. You run the night routes. Heard something you might want.
rumour_lead_done,One more thing, since you deal straight.
rumour_lead_dismiss,Right, I'm off. One thing I heard, though.
rumour_ne_sump_word_black_peddler,Night traders know your boots pay. One of them is working the Sump tonight, asking after you.
rumour_ne_sump_word_lower_stranger,Word came up from the underlevel. Somebody in the Sump knows your name and wants a word.
rumour_ne_sump_boss_ne_enemy_pump_warden,Heard the Pump Warden is holding the bottom of the Sump tonight. Can't stand smoke, they say.
rumour_ne_sump_boss_ne_enemy_brood_mother,Heard the Brood Mother is in the Sump's last room tonight, and the brood is starving.
rumour_ne_sump_boss_ne_enemy_sluice_boss,Heard the Sluice Boss is holding the bottom of the Sump tonight. Drunk, and hates a bright light.
rumour_ne_sump_rooms_stranger,Somebody went into the Sump last night and never came out. Might still be breathing.
rumour_ne_sump_rooms_locker,Scavengers say there's a locker in the Sump that still has its lock on.
rumour_ne_sump_rooms_patrol,Someone is paying for guards in the Sump tonight. Expect lights in the dark.
rumour_ne_sump_rooms_dark,A breaker blew in the Sump. One wing is pitch black tonight.
rumour_ne_sump_rooms_sunken,A scav swears there's metal at the bottom of a flooded pit in the Sump.
rumour_ne_sump_rooms_barricade,Somebody barricaded a corridor in the Sump and is camped behind it.
rumour_ne_sump_rooms_cooler,A medic left a cooler behind in the Sump. Unlabeled vials, if you trust them.
rumour_ne_sump_rooms_tainted,The water in the Sump is glowing green again. Don't wade it without a plan.
rumour_ne_sump_rooms_peddler,A peddler has a cart set up in the Sump tonight, selling to anyone who gets that far.
rumour_ne_annex_word_security_patrol,Security is sweeping Annex Nine tonight, and your name is on their list.
rumour_ne_annex_word_black_peddler,Night traders know you pay. One of them is working the Annex tonight, asking after you.
rumour_ne_annex_boss_ne_enemy_lockdown,Heard the Lockdown Unit is holding the top of Annex Nine tonight. A seam on its back never sealed.
rumour_ne_annex_boss_ne_enemy_riot_captain,Heard the Riot Captain is holding the top of Annex Nine tonight, and he's out of cigarettes.
rumour_ne_annex_boss_ne_enemy_drone_swarm,Heard a drone swarm is nesting in the Annex's last room. Talks on an open channel, they say.
rumour_ne_annex_rooms_stranger,Somebody went into Annex Nine last night and never came out. Might still be breathing.
rumour_ne_annex_rooms_locker,Scavengers say there's a locker in the Annex that still has its lock on.
rumour_ne_annex_rooms_patrol,Someone is paying for guards in the Annex tonight. Expect lights in the dark.
rumour_ne_annex_rooms_dark,A breaker blew in Annex Nine. One wing is pitch black tonight.
rumour_ne_annex_rooms_door,The armory door in Annex Nine is still sealed, and it still runs on the old card system.
rumour_ne_annex_rooms_barricade,Somebody barricaded a corridor in the Annex and is camped behind it.
rumour_ne_annex_rooms_cooler,A medic left a cooler behind in the Annex. Unlabeled vials, if you trust them.
rumour_ne_annex_rooms_slots,The break-room slot machine in Annex Nine still works. Pays out in prizes, when it pays.
rumour_ne_annex_rooms_peddler,A peddler has a cart set up in the Annex tonight, selling to anyone who gets that far.
rumour_ne_foundry_word_black_peddler,Night traders know you pay. One of them is working the Foundry tonight, asking after you.
rumour_ne_foundry_boss_ne_enemy_foreman,Heard the Foreman is holding the Foundry floor tonight. That suit of his runs red hot.
rumour_ne_foundry_boss_ne_enemy_crane_operator,Heard the Crane Operator is up in the cab at the Foundry tonight. No air in there, they say.
rumour_ne_foundry_boss_ne_enemy_slag_leader,Heard the slag pack's leader is holding the Foundry's last room. Half starved and follows its nose.
rumour_ne_foundry_rooms_stranger,Somebody went into the Foundry last night and never came out. Might still be breathing.
rumour_ne_foundry_rooms_locker,Scavengers say there's a locker in the Foundry that still has its lock on.
rumour_ne_foundry_rooms_patrol,Someone is paying for guards in the Foundry tonight. Expect lights in the dark.
rumour_ne_foundry_rooms_dark,A breaker blew in the Foundry. One wing is pitch black tonight.
rumour_ne_foundry_rooms_barricade,Somebody barricaded a corridor in the Foundry and is camped behind it.
rumour_ne_foundry_rooms_cooler,A medic left a cooler behind in the Foundry. Unlabeled vials, if you trust them.
rumour_ne_foundry_rooms_peddler,A peddler has a cart set up in the Foundry tonight, selling to anyone who gets that far.
rumour_ne_foundry_rooms_vent,One of the old heat vents in the Foundry is blowing scalding air across the way through.
```

`tools/rumour_keys.py` (new; Python 3, stdlib only, beside `tools/matched.py`; never installed):

```python
"""Checks that every told intel card has its rumour line.

Reads ExpeditionFramework/areas.json (comments stripped), takes every intel slot with "told": true from the
template each area extends (or the area's own intel), and for every pick in that slot's pool of that area builds
rumour_<area>_<slot>_<pick>, the key template Stories/main.zoh passes to /ef.rumour. Those keys and the three
lead-ins must exist in Localization/en.csv and zh.csv. Lint cannot do this: the key is built from a template at
run time, like the ne_forecast_{run.$pick}_* keys. Exit 1 and list what is missing.

    python tools/rumour_keys.py            (from the pack folder)
"""
import json, re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
TEMPLATE = "rumour_{area}_{slot}_{pick}"
LEAD_INS = ["rumour_lead_arrive", "rumour_lead_done", "rumour_lead_dismiss"]


def load_json(path):
    text = re.sub(r"^\s*//.*$", "", path.read_text(encoding="utf-8"), flags=re.M)
    return json.loads(text)


def csv_keys(path):
    return {line.split(",", 1)[0] for line in path.read_text(encoding="utf-8").splitlines()
            if line and not line.startswith("#")}


def expected(areas):
    keys = set(LEAD_INS)
    for area_id, area in areas["areas"].items():
        intel = area.get("intel") or areas["templates"][area["extends"]]["intel"]
        for slot in intel:
            if not slot.get("told"):
                continue
            for pick in area["pools"].get(slot["pool"], []):
                keys.add(TEMPLATE.format(area=area_id, slot=slot["id"], pick=pick))
    return keys


def main():
    want = expected(load_json(ROOT / "ExpeditionFramework" / "areas.json"))
    missing = {}
    for lang in ("en", "zh"):
        have = csv_keys(ROOT / "Localization" / f"{lang}.csv")
        gone = sorted(want - have)
        if gone:
            missing[lang] = gone
    print(f"rumour keys: {len(want) - len(LEAD_INS)} cards + {len(LEAD_INS)} lead-ins, "
          f"missing: {sum(len(v) for v in missing.values())}")
    for lang, gone in missing.items():
        for key in gone:
            print(f"  {lang}: {key}")
    return 1 if missing else 0


if __name__ == "__main__":
    sys.exit(main())
```

(Comment lines in `areas.json` are whole-line `//`; the strip regex matches those only. The `{pick}` here is the pool entry as written, which is the bare id — A1 says EF strips the pack prefix to exactly that.)

**Rationale:** EF's default template `rumour_{pick}` cannot serve this pack: `peddler` sits in `word_black` **and** `events` (every area), `stranger` in `word_lower` and `events` (Sump), `patrol` in `word_security` and `events` (Annex) — one key would word two different cards — and a pick-only key cannot say which destination the card is on, which is the point of the line. `{area}_{slot}_{pick}` is collision-free by construction (slot ids are distinct per area, pool entries distinct per pool). Rejected: `{area}_{pick}` (still collides on the three shared picks); `{slot}_{pick}` with area-less text (24 keys, but "the lights are out somewhere" is a worse line). Cost: 40 lines × 2 languages, each mechanical from the card it words. The script is a tool, not a one-off command, because a future pool entry or new area needs the same check (same reason `tools/matched.py` lives there).

**Verification:** V6 (`rumour_keys.py` exit 0 and count line), V7 (en/zh key parity; line counts +44 each), V2 (lint still clean: csv parse), J8 (zh reads naturally).

**If this fails:** `git checkout -- Localization`; delete `tools/rumour_keys.py`.

---

### Step 4: README

**Objective:** C6.
**Confidence:** High
**Depends on:** Steps 1-3
**Do-Projex:** Encouraged

**Files:**
- `README.md`

**Changes:**
- Files table (:13-22): add rows `| \`Stories/main.zoh\` | The ZoH Framework story: ordinary customers pass on the pack's intel as small talk |` and (after the table) nothing else.
- New section after "## The city hears" (before "## Set pieces"):

```markdown
## Customer rumours

With [ZoH Framework](../ZohFramework/README.md) enabled, the map cards above come from people instead of appearing
on their own: a regular customer mentions one rumour during the visit, as the opening line, after a finished deal or
on the way out, and that card is on the area's map card from that moment. Every intel slot in `areas.json` is `told`,
so on a day nobody passes anything on, nothing shows. Each customer talks at most once a day, about 60% of the
eligible ones do (`chance` in `Stories/main.zoh`), and the framework hands out no more cards than the day's roll would
have: the slot's own odds are its daily budget and `intel_max` still caps the area.

Without ZoH Framework, or with an Expedition Framework that does not offer `/ef.rumour`, nothing changes: the cards
roll at the start of the day as described above. Neither framework is a prerequisite for this; ZoH Framework finds the
story by the file.

The lines are in `Localization/*.csv` under "Customer rumours", one per card: `rumour_<area>_<slot>_<pick>` (the
peddler the street talks about and the peddler asking after you are different cards), plus one lead-in per moment.
A new pool entry needs its line: `python tools/rumour_keys.py` lists what is missing.
```

- Testing (:226-299): after the `matched.py` paragraph add: "`python tools/rumour_keys.py` (from the pack folder) checks that every told intel card has its rumour line in both languages; lint cannot, since the key is built from a template."

**Verification:** V8 (greps), J9 (prose matches behaviour).

**If this fails:** `git checkout -- README.md`.

---

## Verification Plan

> Per-step verification confirms each change in isolation. This section confirms the changes work together end-to-end. Shell: Git Bash. `<ef>` = the ExpeditionFramework checkout (sibling folder), `<ner>` = this repo root; `Q` = scratch dir outside both repos. Prelude, run from `<ef>`: `N=../NightExpeditionsReborn; SIM="dotnet run -c Release --no-build --project tools/EfSim --"`. EfSim is never rebuilt here; NER's csproj is never built here (A6, Constraints).

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | baseline (before Step 1) | from `<ef>`: `git log --oneline -20 \| grep -c -i -E 'told\|rumour\|zoh'`; `$SIM lint $N --strict > $Q/before-lint.txt; echo $?`; `$SIM run $N --digest > $Q/before-run.txt; echo $?` | first ≥ `2` (EF plans merged); `0`, `0`; `before-lint.txt` ends `lint night_expeditions_reborn: 0 error(s), 0 warning(s)` | A6 (stale EfSim), dirty baseline |
| V1 | C1 / Step 1 | from `<ner>`: `grep -c '"told": true' ExpeditionFramework/areas.json; grep -c '"told"' ExpeditionFramework/areas.json; grep -c '"told": true' ExpeditionFramework/*.json` | `5`, `5`, only `areas.json:5` | slot missed; `told` leaking into another file |
| V2 | C1, C3 / Steps 1, 3 | from `<ef>`: `$SIM lint $N --strict > $Q/after-lint.txt; echo $?; cmp $Q/before-lint.txt $Q/after-lint.txt; echo $?` | `0`, `0` | `told` unknown to lint; csv parse error; any new warning |
| V3 | C5 / Step 1 | from `<ef>`: `$SIM run $N --digest > $Q/after-run.txt; echo $?; cmp $Q/before-run.txt $Q/after-run.txt; echo $?` | `0`, `0` | sim drift (told slots must simulate as rolled) |
| V4 | C2 / Step 2 | from `<ner>`: `grep -c '^uses: \["expedition_framework"\];$' Stories/main.zoh; grep -c '^smalltalk: { chance: 60, at: \["arrive", "done", "dismiss"\] };$' Stories/main.zoh; grep -c '^required_verbs: \["ps.entry", "ef.rumour"\];$' Stories/main.zoh; grep -c -E '^@smalltalk_(arrive\|done\|dismiss)$' Stories/main.zoh; grep -c '^/ef.rumour key: "rumour_{area}_{slot}_{pick}"; -> \*rumour;$' Stories/main.zoh; grep -c '^/if \*rumour, is: ?, /exit;;$' Stories/main.zoh; grep -c -E '^/converse "rumour_lead_(arrive\|done\|dismiss)";$' Stories/main.zoh; grep -c '^@schedule$' Stories/main.zoh; grep -c '"\*"' Stories/main.zoh; grep -c 'ef.tell' Stories/main.zoh` | `1`, `1`, `1`, `3`, `3`, `3`, `3`, `1`, `0`, `0` | header drift from the framework plans; a moment without its entry; strict `"*"` |
| V5 | C4, Constraints / Step 2 | from `<ner>`: `grep -c 'Stories\\\*\.zoh' NightExpeditionsReborn.csproj; grep -c '\$(InstallDir)Stories\\' NightExpeditionsReborn.csproj; git diff --quiet -- manifest.xml src sim.json; echo $?` | `1`, `1`, `0` | story not installed; data-only boundary crossed |
| V6 | C3 / Step 3 | from `<ner>`: `python tools/rumour_keys.py; echo $?` | first line `rumour keys: 40 cards + 3 lead-ins, missing: 0`, then `0` | a told pick without its line in en or zh; script not reading `told` |
| V7 | C3 / Step 3 | from `<ner>`: `diff <(grep -v '^#' Localization/en.csv \| cut -d, -f1 \| sort) <(grep -v '^#' Localization/zh.csv \| cut -d, -f1 \| sort) \| wc -l; grep -c '^rumour_' Localization/en.csv; grep -c '^rumour_' Localization/zh.csv; grep -c '^# Customer rumours' Localization/en.csv Localization/zh.csv; grep -E '^rumour_' Localization/en.csv \| awk -F, 'length($0) > 160 \|\| /"/ \|\| /\$/' \| wc -l` | `0`, `43`, `43`, `1` per file, `0` | en/zh out of step; a line breaking the csv rules |
| V8 | C6 / Step 4 | from `<ner>`: `grep -c '^## Customer rumours' README.md; grep -c 'Stories/main.zoh' README.md; grep -c 'rumour_keys.py' README.md; grep -c 'Without ZoH Framework' README.md` | `1`, ≥ `2`, ≥ `2`, `1` | section or claims missing |
| V9 | C8 | from `<ner>`: `git diff -U0 -- . ':!.projex' \| grep '^+' \| grep -v '^+++' \| grep -c -E '2611[0-9]{6}\|\.projex\|projex\|\bA[0-9]\b\|\bC[0-9]\b\|\bV[0-9]\b\|Step [0-9]'`; `git ls-files --others --exclude-standard -- Stories tools \| xargs grep -c -E '2611[0-9]{6}\|projex' \| grep -v ':0$' \| wc -l` | `0`, `0` | unshipped references in shipped files |
| V10 | scope | from `<ner>`: `{ git diff --name-only -- . ':!.projex'; git ls-files --others --exclude-standard -- . ':!.projex' ':!bin' ':!obj'; } \| sort \| tr '\n' ' '` | exactly `ExpeditionFramework/areas.json Localization/en.csv Localization/zh.csv NightExpeditionsReborn.csproj README.md Stories/main.zoh tools/rumour_keys.py ` (trailing space) | scope creep |

### Judgment Checks

User-run, in game 0.46, with EF and ZF built from the merged framework plans and NER installed by `dotnet build -c Release` (game closed). A day-32-style save with the Sump unlocked, or a fresh save plus the debug unlocks.

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 ZF log on load: `Story mod night_expeditions_reborn: 0 scenes, uses: expedition_framework, C# verbs: ef.rumour, ef.tell`, no `invalid_syntax` / `missing_required_verb` / "smalltalk" warning; `log state` shows NER at 60% at arrive/done/dismiss | C2, A2, A3 | needs the game's mod loader |
| J2 New day, map open: no NER cards. A regular customer talks (ZF log `small talk with … at <moment>`): lead-in line for that moment, then one rumour line (no raw key, no empty line); the matching card is now on the named area's map card, title/desc agree with the line. After the day's budget / `intel_max` is spent, further talkers say nothing (`nothing to say` in the log) | C7, A5 | game-side |
| J3 Over a few days all three moments observed: arrive (before the opening line), done (after a buyer's budget is spent / a seller's table is empty, before the goodbye), dismiss (on the Dismiss press, then the customer leaves) | C2 | timing is the game's |
| J4 `word_*` rumours only when standing is past the threshold (set rep by debug): the Annex sweep line at security ≤ -50, the peddler line at black market ≥ 50, the Sump stranger line at lower ≥ 50; never otherwise | C1 (`when` at tell time) | reputation state |
| J5 ZF disabled (Mods menu), same save, new day: NER cards appear at the roll exactly as before; no ZF line in the log; Mods menu lists only Expedition Framework under NER's dependencies | C7, no prerequisite | game-side |
| J6 Fresh save (only the Sump unlocked): rumours never name Annex Nine or the Foundry. If one does, EF's discovery filter is broken: report it against EF's told plan (its J6); NER unchanged | A4 | discovery state |
| J7 Cards per day over ~5 days vs. the pre-ZF count (Sump ≤ 2, Annex/Foundry ≤ 3 by `intel_max`): if far fewer, raise `chance` (one number in the header); if every eligible customer talks, lower it | tuning | statistical, taste |
| J8 zh lines read as the file's existing voice; en lines obey the rules in Step 3 (hearsay, destination named, no mechanics) | C3 | prose |
| J9 README section matches J1-J5 behaviour | C6 | prose |

### Acceptance Criteria Validation
| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V1, V2, J4 | 5 told slots; lint identical |
| C2 | V4, J1, J3 | story as specified; loads; all moments play |
| C3 | V6, V7, J8 | 43 keys in both languages |
| C4 | V5 | install copies the story |
| C5 | V3 | digest identical |
| C6 | V8, J9 | README |
| C7 | J2, J5 | told with ZF; rolled without |
| C8 | V9 | hygiene |

---

## Rollback Plan

Per-step rollback above. Whole plan:

1. `git checkout -- ExpeditionFramework/areas.json Localization/en.csv Localization/zh.csv NightExpeditionsReborn.csproj README.md`; delete `Stories/main.zoh`, `tools/rumour_keys.py`.
2. Nothing is deployed by execution; a user build after rollback removes nothing from `Mods/NightExpeditionsReborn/Stories/` (an unreferenced file ZF would still find) — delete that folder by hand if the rollback is kept.

---

## Notes

### Risks
- Framework plans change a form while executing (header map shape, `{pick}` stripping, entry names): V4/V6 are written against the plans as of now; the executor re-reads the landed ZF README § Small talk / § Verb providers and EF `docs/zoh.md` first (Step 2 Verify-Projex) and fixes the story + this plan's greps together.
- Fewer cards per day than before on quiet days (nobody eligible talks): accepted; `chance` is the one knob (J7). EF's budget means the top end cannot exceed today's roll.
- A4 (rumours about locked areas): fixed in EF's told plan (skips undiscovered areas); J6 confirms.
- Shared 100% roll cap: a second ZF consumer adding small talk dilutes NER's 60 (winner share = chance / Σ). Documented in README as "about 60%".
- `tools/rumour_keys.py` assumes whole-line `//` comments in `areas.json` (true today); an inline comment would break `json.loads` — the script then fails loudly, not silently.

### Split decision
`No split — single scope, within size budget` (one repo, one `.projex/`, 4 steps, data + one tool script).

### What the proposal got wrong (fixed here)
- `/if *line, is: nothing, /end;;` — ZoH 0.20 writes nothing as `?` only (`nothing` is a plain name) and the block ends with `/exit;` → `/if *rumour, is: ?, /exit;;`.
- "`rumour_<pick>` keys (EF's default key template)" — the default collides (`peddler`, `stranger`, `patrol` each sit in two slots) and cannot name the destination; this plan passes `key: "rumour_{area}_{slot}_{pick}"`.
- `required_verbs: ["ef.rumour"]` — the preamble calls `/ps.entry`, so an explicit list must include it.
- No mention of the csproj: `Stories/` is not installed today, and ZF finds consumers by the installed file.

### Open Questions
None.
