# Night Reputation Reads: Stranger and Forecast (Stage 3)

> **Status:** Complete
> **Author:** Claude Opus 5.5 (projex plan subagent, orchestrated)
> **Parent:** 2611122348-night-reputation-proposal.md
> **Source:** 2611122348-night-reputation-proposal.md (Complete (Accepted); § Reads, § Recommendation stage 3) + human decisions for stage 3 (2026-11-13, via orchestrator)
> **Related Projex:** 2611130143-night-reputation-plan.md (closed, stages 1+2) | 2611130143-night-reputation-walkthrough.md | 2611131903-non-lethal-takedowns-walkthrough.md
> **Worktree:** Yes (base checkout has untracked `.projex/` idea docs; stale `projex/sprint/2611122249-night-ledger` branch exists; previous NER executions used `.projexwt/`)
> **Completed:** 2026-11-14
> **Walkthrough:** 2611132234-night-reputation-reads-walkthrough.md
> **Log:** 2611132234-night-reputation-reads-log.md

---

## Summary

The city's standing reads back into two more places, each only past ±50, so every balance row (standing 0) plays exactly as today. **Stranger:** lower level ≥ 50 → an "I know you" stranger who tells you what is ahead (`hear_out`) instead of begging; ≤ −50 → the stranger slips away, only `move_on` left. **Forecast:** three new daily map intel cards that schedule a room, like the `rooms` card: security ≤ −50 → sweep on Annex Nine (alarm starts at 2, a patrol scheduled); black market ≥ 50 → a peddler scheduled (every area); lower level ≥ 50 → a known stranger scheduled (Sump). Upper level and revolution: no card. Pure pack data; no framework change; `sim.json` untouched.

**Planner trial (pre-verified):** the exact edits below were applied to a scratch copy of `master` @ `9bf684d`: strict lint 0/0; 4000-run sim output **byte-identical** to the `master` baseline (same SHA-256); all six scratch probes PASS, and the stranger probes FAIL on unchanged `master` (negative control).

**Scope:** NER pack data (`ExpeditionFramework/areas.json`, `kit.json`, `events.json`), `Localization/en.csv` + `zh.csv`, `README.md`. Framework read-only.
**Estimated Changes:** 6 files: areas.json (3 intel slots + 1 comment, 3 pool lines), kit.json (3 `if` blocks + comment in `run_start`), events.json (stranger event: text cases, gated hint, 1 new choice, 3 `when`s, comment), en.csv/zh.csv (16 keys each), README.md (3 places).

---

## Objective

### Problem / Gap / Need
Stages 1+2 (`7938963`) settle nights into reputation and let the peddler, patrol and enforcer standoff read it. The proposal's stage 3 reads (stranger, forecast) were deferred. The human chose (2026-11-13): stranger "I know you" hint at high lower level and keep-away at low; forecast cards that change the night (like `rooms`), for security, black market and lower level only; every read neutral at 0.

### Success Criteria
- [ ] SC1: Stranger at `game.rep.lower_level >= 50`: intro `ne_event_stranger_known_intro`; `give` and `food` not offered; new choice `hear_out` offered (next room's event named and scheduled at `run.depth + 1`, or the boss named when the next room is the last); `rob` still offered; food hint not shown.
- [ ] SC2: Stranger at `game.rep.lower_level <= -50`: intro `ne_event_stranger_away_intro`; `give`, `food`, `rob`, `hear_out` not offered (only `move_on`); food hint not shown.
- [ ] SC3: Stranger between −50 and 50 (exclusive): unchanged scene (old intro, hint, `give`/`food`/`rob`/`move_on`; no `hear_out`).
- [ ] SC4: Template intel gains slots `word_security` (`when` `game.rep.security <= -50`, tone bad), `word_black` (`game.rep.black_market >= 50`, good), `word_lower` (`game.rep.lower_level >= 50`, good), each `chance` 50, appended after `boss` and `rooms`. Pools: Sump `word_security: []`, `word_black: ["peddler"]`, `word_lower: ["stranger"]`; Annex `["patrol"]`, `["peddler"]`, `[]`; Foundry `[]`, `["peddler"]`, `[]`.
- [ ] SC5: `run_start`, after the `rooms` schedule and before the recall line: `intel(word_security) > 0` → `run.alarm` set to 2 (not via the `alarm` effect), line `ne_forecast_word_security_start`, schedule pool `word_security` at `dice(1, run.rooms - 1)`; `intel(word_black) > 0` / `intel(word_lower) > 0` → schedule their pool the same way. `schedule` with `pool` + `at` (never `intel`), so a depth the `rooms` card filled is kept.
- [ ] SC6: 16 new keys in both `en.csv` and `zh.csv` (Chinese written), appended at the end.
- [ ] SC7: Strict lint 0 errors 0 warnings; 4000-run sim exit 0, `all checks passed`, output byte-identical to the `master` @ `9bf684d` baseline; `sim.json` unchanged.
- [ ] SC8: Scratch probes (`probe.py`, 6 cases) all PASS.
- [ ] SC9: README § The city hears documents the stranger read and the three cards; § Testing documents the stage-3 scratch checks; Differences bullet mentions scenes and map cards.

### Out of Scope
- Framework changes (none needed; a blocking gap → stop and report).
- Cards on the other side of each faction (security high, black market low, lower level low) and any upper level / revolution card (human: none for those two).
- Committed `sim.json` rows for reads: rows cannot seed reputation (see Context § Framework facts); reads are checked on scratch copies only.
- Changing stages 1+2 settlement or reads; building NER's csproj; in-game testing; closing/merging the branch.

---

## Context

### Current State
Verified against `master` @ `9bf684d`, framework `main` @ `bdf3b12`:

- `areas.json` template `night_area.intel` = `boss` (pool `bosses`, chance 50) and `rooms` (pool `events`, counts `[35, 45, 20]`, `good` list) (L68–81). Each area sets its own `pools` (`fights`, `bosses`, `events`; L140–166) and `vars` incl. `turf_lower` (Sump), `turf_security` (Annex), `turf_upper` (Foundry).
- `kit.json` `night.on.run_start` (L143–): boss rumor from `intel(boss)`, then `{ "schedule": { "intel": "rooms", "depths": "run.rooms - 1" } }` (L161), then `if run.scheduled > 0` → `ne_forecast_recall` listing every scheduled event's `ne_forecast_{id}_name` (L162–164).
- `rules.json` `enter_floor` (L517–535): a scheduled depth plays its event (10% "picked over" instead). `spare` (L391–410) gives a 30% tip: boss name if `run.depth + 1 == run.rooms`, else `schedule pool events at run.depth + 1` + `ne_surrender_tip_room`.
- `events.json` `stranger` (L356–402): intro, `enter` food hint, choices `give` (medicine, DC 8), `food` (DC 10), `rob` (DC 9; greed, `rep_robbed`), `move_on`. Choice ids `food` and `rob` also exist in other events; `give` does not.
- Stage-2 reads (`events.json`): standoff `talk_down` (`when` security ≥ 50, L177–185), patrol hunting/lax lines and DC ternary (L486–502), peddler regular/cold (L875–881). `kit.json` `run_end` settlement via `rep_settle`.
- `alarm` effect (`rules.json` L58–61) raises `run.alarm` **and** `run.ledger_noise`; security loses −0.75 on Annex nights with `run.ledger_noise >= 12` (`kit.json` L249).

### Framework facts (re-verified in source; two prior findings corrected)
1. **Intel in a run:** `ExpeditionRun.Intel` is passed in by the game (`ExpeditionLocation`); ef-sim's `PackRun` passes none, so `intel(slot)` is **always 0 in ef-sim** and `schedule {intel}` does nothing there. The cards cannot change any sim row.
2. **Intel roll** (`IntelRoller.Roll`, `ExpeditionRun.cs` ~L1231): slots roll in declared order; a slot whose `when` fails rolls no dice; a slot whose pool is empty picks nothing (card never shows). `when` is checked against the map scope: `game.` and `memory.` read, `run.` reads 0, the area is not readable. Rolled once a day → a standing change shows on the next day's map.
3. **Intel loader** (`PackLoader.CompileIntel`): a slot's `pool` must name one of **its area's** pools, else a load Problem. `extends` merges shallowly (`PackLoader.Extend`: "Keys it sets replace the template's"), so a per-area `intel` list would have to repeat `boss` and `rooms`. Hence: all slots in the template, and each area declares every `word_*` pool, empty where the card does not belong.
4. **`schedule`** (`Builtins.CompileSchedule`): with `intel`, picks go to random open depths ignoring what is already due (would overwrite a `rooms` pick); with `pool` + `at`, it schedules only if nothing is due at `at`, and always sets `run.$scheduled` to what is due.
5. **Event scene:** an event plays in scene `event` unless it declares `scene`; there is no `val.scene.stranger` by default (the probe adds one to its scratch copy).
6. **Correction to prior facts:** `sim.json` rows accept only `area`, `kit`, `bot`, `runs`, `seed`, `memory` (`tools/EfSim/SimConfig.cs` `Only(row, …)`). Reputation can only be seeded through the top-level `bridge.game`, which applies to every row; so read branches are checked on scratch copies, never in committed rows (same as stages 1+2).
7. **Determinism:** the sim is deterministic; nothing added here draws dice at standing 0 or in ef-sim (choice `when`s, text `cases`, `if` guards and intel guards draw nothing), so the 4000-run output stays byte-identical (planner trial confirmed).

### Key Files

> Paths relative to the target repo (the worktree once created).

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/areas.json` | Map cards, area pools | 3 template intel slots; 3 `word_*` pools per area |
| `ExpeditionFramework/kit.json` | `run_start` | Apply the three cards after the `rooms` schedule |
| `ExpeditionFramework/events.json` | Stranger event | Text cases, gated hint, `hear_out`, `when` on `give`/`food`/`rob` |
| `Localization/en.csv`, `zh.csv` | Text | 16 keys each, appended |
| `README.md` | Docs | The city hears, Testing, Differences |

### Dependencies
- **Requires:** stages 1+2 (`7938963`) and `master` @ `9bf684d` (present); framework `bdf3b12` (present, read-only).
- **Blocks:** nothing recorded.

### Constraints
- Never edit the framework (`../ExpeditionFramework`). Never build NER's csproj.
- Every player-facing string in `en.csv` and `zh.csv`; files are UTF-8 (no BOM), CRLF line endings, `key,text` with the value being everything after the first comma (unquoted; inner `"` and `,` are literal, as in existing lines). Keep CRLF on appended lines.
- Do not touch `sim.json` (any row change breaks byte-identity and is not needed).
- NER JSON allows `//` comments; keep the 2-space indent and one-line effect objects where neighbours use them.
- Commits via `stage-n-commit.ps1` from PowerShell; subject ≤ 72 chars; code commits need a body; trailer `Co-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>`. The user's git hook blocks `--amend`, branch deletion, `stash drop`: never retry or bypass. Untracked idea docs in the base `.projex/` stay untracked.
- Source hygiene (SKILL.md): comments name no projex doc, step, assumption or line number.

### Assumptions
- A1: One card per faction, on the side the human's idea seeds name: security **low** (sweep), black market **high** (peddler), lower level **high** (known stranger, pairs with the stranger read). The opposite sides get no card. *(Design choice; human may extend later.)*
- A2: Each card `chance` 50 per day. Sweep only on Annex Nine (security turf), known stranger only on the Sump (lower-level turf), peddler card on all three areas (the black market has no turf; each area's card speaks for that area).
- A3: "Harder" sweep = alarm starts at 2 (more rooms roll toward fights, more spotted-first, boss heard sooner) + a scheduled patrol, which at security ≤ −50 already has the stage-2 hide DC 12 and "hunting" line. The alarm is set directly so the city's sweep is not the player's noise (no ledger noise, no security-loss feedback).
- A4: The known stranger's hint is always given (no roll), mirroring the spare tip's content; `rob` stays offered; `hear_out` counts no mercy and sets no `run.stranger_fate` (the returning-stranger line says "patched me up", which would be false).
- A5: Keep-away removes `give`/`food`/`rob` for that scene — the one read that removes choices. This deliberately departs from stage-2 assumption "standing never locks content", per the human's stage-3 decision.
- A6: A `rooms` card that names a stranger can come true as a keep-away stranger at ≤ −50 (its "Helps: medicine…" line is then moot). Accepted.

### Impact Analysis
- **Direct:** files above.
- **Adjacent:** `ne_forecast_recall` now also lists card-scheduled rooms (intended: it reads all scheduled events). `enter_floor`'s 10% "picked over" applies to card rooms too. A second peddler visit in one night was already possible (`rooms` + room table); its flags (`run.peddler_robbed` persists) handle it.
- **Downstream:** none in ef-sim (byte-identical). In game: intel slot RNG for the new slots draws from the game's random only when a `when` holds, after `boss`/`rooms` have rolled.

---

## Implementation

### Overview
Add the three intel slots and pools (data only), apply them at `run_start` with guarded `schedule pool/at`, rework the stranger event with standing-gated text and choices, add text, document, then run gates. Probe and reference scripts live in the orchestration session scratchpad (`<scratchpad>` below = the session scratchpad the orchestrator names; folder `ner-s3-probe\`):
- `probe.py` — 6 scratch ef-sim probes (copies the pack; never edits it).
- `trial_apply.py` — the planner's reference application of Steps 2–4 to a scratch copy; `trial\` is its output from `master` @ `9bf684d`.
- Baseline: `<scratchpad>\ner-baseline-9bf684d-4000.txt` (31 `ne_` rows, 0 FAIL, `all checks passed`).

If `<scratchpad>\ner-s3-probe\` is missing, the executor recreates `trial\` by rerunning `trial_apply.py` against the base checkout (still `9bf684d`); if the scripts are gone too, apply the steps as written and skip V5 (record it in the log).

Commit after each of Steps 2, 3, 4, 5 (execute-projex conventions).

---

### Step 1: Worktree and baseline

**Objective:** Isolated branch; confirm the baseline.
**Confidence:** High
**Depends on:** None
**Do-Projex:** Encouraged

**Files:** none

**Changes:** execute-projex creates the `.projexwt/` worktree (`<wt>`) from `master` @ `9bf684d`. Check the baseline file exists with 31 lines starting `ne_`, no `FAIL`, last line `ef-sim night_expeditions_reborn: all checks passed`. If missing, from `../ExpeditionFramework` before any edit:

```powershell
dotnet run -c Release --project tools/EfSim -- run "<wt>" --runs 4000 *> "<scratchpad>\ner-baseline-9bf684d-4000.txt"
```
(several minutes; background.)

**Rationale:** V3 compares against it byte-for-byte.
**Verification:** counts above.
**If this fails:** rerun; do not edit content without a baseline.

---

### Step 2: Forecast cards (areas.json, kit.json)

**Objective:** SC4, SC5.
**Confidence:** High (trial-verified)
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/areas.json`, `ExpeditionFramework/kit.json`

**Changes — areas.json, template intel (end of the `rooms` slot):**

```jsonc
// Before:
          "good": ["locker", "sunken", "peddler", "slots", "cooler", "stranger"]
        }
      ],

// After:
          "good": ["locker", "sunken", "peddler", "slots", "cooler", "stranger"]
        },
        // The city's standing, past 50 either way, adds a card of its own. The event a card schedules sits in the area's
        // pool of the same name, left empty in areas the card does not belong to: an intel slot must name one of its
        // area's pools, and an empty pool never picks, so the card never shows there. A slot whose when fails rolls no
        // dice, and these come after boss and rooms, so neither of those rolls differently.
        {
          "id": "word_security", "pool": "word_security", "chance": 50, "tone": "bad", "when": "game.rep.security <= -50",
          "title": "ne_forecast_word_security_title", "description": "ne_forecast_word_security_desc", "effect": "ne_forecast_word_security_help"
        },
        {
          "id": "word_black", "pool": "word_black", "chance": 50, "tone": "good", "when": "game.rep.black_market >= 50",
          "title": "ne_forecast_word_black_title", "description": "ne_forecast_word_black_desc", "effect": "ne_forecast_word_black_help"
        },
        {
          "id": "word_lower", "pool": "word_lower", "chance": 50, "tone": "good", "when": "game.rep.lower_level >= 50",
          "title": "ne_forecast_word_lower_title", "description": "ne_forecast_word_lower_desc", "effect": "ne_forecast_word_lower_help"
        }
      ],
```

**Changes — areas.json, each area's `pools` (add a comma after `events` and one line):**

```jsonc
// ne_sump, after its "events": [ ... "peddler"]
        "events": ["stranger", "locker", "patrol", "dark", "sunken", "barricade", "cooler", "tainted", "peddler"],
        "word_security": [], "word_black": ["peddler"], "word_lower": ["stranger"]
// ne_annex
        "events": ["stranger", "locker", "patrol", "dark", "door", "barricade", "cooler", "slots", "peddler"],
        "word_security": ["patrol"], "word_black": ["peddler"], "word_lower": []
// ne_foundry
        "events": ["stranger", "locker", "patrol", "dark", "barricade", "cooler", "peddler", "vent"],
        "word_security": [], "word_black": ["peddler"], "word_lower": []
```

**Changes — kit.json `night.on.run_start`, right after the `rooms` schedule line (before the `run.scheduled > 0` recall `if`):**

```jsonc
// Before:
          { "schedule": { "intel": "rooms", "depths": "run.rooms - 1" } },
          { "if": { "when": "run.scheduled > 0", "then": [

// After:
          { "schedule": { "intel": "rooms", "depths": "run.rooms - 1" } },
          // The city's own cards (areas.json word_* slots) show only past a standing of 50 either way, and ef-sim rolls no
          // intel, so no balance row reaches these. Each card's event goes at a random depth only when nothing is due
          // there: schedule with intel would overwrite a rooms pick and make that card lie. The sweep sets run.alarm
          // directly; the alarm effect would also add ledger noise, so the city's own sweep would count toward the
          // security loss for a loud night.
          { "if": { "when": "intel(word_security) > 0", "then": [
            { "set": { "var": "run.alarm", "value": 2 } },
            { "say": { "text": "ne_forecast_word_security_start", "tone": "bad" } },
            { "schedule": { "pool": "word_security", "at": "dice(1, run.rooms - 1)" } }
          ] } },
          { "if": { "when": "intel(word_black) > 0", "then": [ { "schedule": { "pool": "word_black", "at": "dice(1, run.rooms - 1)" } } ] } },
          { "if": { "when": "intel(word_lower) > 0", "then": [ { "schedule": { "pool": "word_lower", "at": "dice(1, run.rooms - 1)" } } ] } },
          { "if": { "when": "run.scheduled > 0", "then": [
```

The guard strings must stay exactly `"intel(word_security) > 0"`, `"intel(word_black) > 0"`, `"intel(word_lower) > 0"` (once each) and the recall anchor `{ "if": { "when": "run.scheduled > 0", "then": [` must stay unique: `probe.py` patches them.

**Rationale:** Template slots + per-area pools avoid repeating `boss`/`rooms` in three areas (shallow `extends`). `schedule pool/at` keeps `rooms` truthful. Lint fails until Step 4 adds the keys (missing text) — commit Steps 2–4 together if the executor prefers a green lint per commit.
**Verification:** V5 (areas.json, kit.json), V7; full V1 after Step 4.
**If this fails:** `git -C <wt> checkout -- ExpeditionFramework/areas.json ExpeditionFramework/kit.json`.

---

### Step 3: Stranger read (events.json)

**Objective:** SC1–SC3.
**Confidence:** High (trial-verified)
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/events.json`

**Changes — head of the event through the start of `give`:**

```jsonc
// Before:
    "stranger": {
      "text": "ne_event_stranger_intro",
      "enter": [ { "hint": { "missing": "#food", "text": "ne_hint_food" } } ],
      "choices": [
        {
          "id": "give",

// After:
    // The lower level's standing, past 50 either way, changes who you meet. At 50 or more they know you: no begging,
    // they tell you what is ahead (the way someone you spared does) and robbing them is still your call. At -50 or less
    // they slip away before you reach them and only moving on is offered; this is the one read that takes choices
    // away, where the peddler and the patrol only change terms. Between the two the scene is unchanged.
    "stranger": {
      "text": { "cases": [
        { "when": "game.rep.lower_level >= 50", "text": "ne_event_stranger_known_intro" },
        { "when": "game.rep.lower_level <= -50", "text": "ne_event_stranger_away_intro" },
        { "text": "ne_event_stranger_intro" }
      ] },
      "enter": [
        { "if": { "when": "game.rep.lower_level > -50 && game.rep.lower_level < 50", "then": [ { "hint": { "missing": "#food", "text": "ne_hint_food" } } ] } }
      ],
      "choices": [
        {
          "id": "hear_out", "label": "ne_event_stranger_hear", "info": [ { "text": "ne_event_stranger_hear_info" } ], "group": "explore",
          "when": "game.rep.lower_level >= 50",
          "do": [ { "cond": [
            { "when": "run.depth + 1 >= run.rooms", "do": [ { "say": { "text": "ne_event_stranger_known_boss", "args": ["role.boss.name"], "tone": "hint" } } ] },
            { "do": [
              { "schedule": { "pool": "events", "at": "run.depth + 1", "then": [
                { "say": { "text": "ne_event_stranger_known_room", "args": [ { "text": "ne_forecast_{run.$scheduled}_name" } ], "tone": "hint" } }
              ] } }
            ] }
          ] } ]
        },
        {
          "id": "give",
```

**Changes — one `when` line after the first line of each existing choice:**

```jsonc
// give (after its "id": "give", "label": ... "group": "supplies", line):
          "when": "game.rep.lower_level > -50 && game.rep.lower_level < 50",
// food (after its "id": "food", ... "group": "supplies", line):
          "when": "game.rep.lower_level > -50 && game.rep.lower_level < 50",
// rob (after its "id": "rob", "label": "ne_event_stranger_rob", "group": "attack", line):
          "when": "game.rep.lower_level > -50",
```

Everything else in the event (checks, `move_on`) is unchanged.

**Rationale:** Text `cases` and choice `when` draw no dice, so standing 0 is byte-identical. The hint reuses the spare tip's shape and the existing `ne_forecast_{id}_name` keys (all `events` pool ids have one). `>= run.rooms` (not `==`) is defensive; strangers only appear on floor depths.
**Verification:** V5 (events.json), V4 stranger cases.
**If this fails:** `git -C <wt> checkout -- ExpeditionFramework/events.json`.

---

### Step 4: Text (en + zh)

**Objective:** SC6.
**Confidence:** High
**Depends on:** Steps 2, 3
**Do-Projex:** Encouraged

**Files:** `Localization/en.csv`, `Localization/zh.csv`

**Changes:** append these 16 lines, in this order, at the end of each file (after `ne_talk_down_fail`), CRLF, no new `#` header (the existing `# Reputation: …` section covers them).

`en.csv`:
```
ne_forecast_word_security_title,Security is sweeping the Annex tonight
ne_forecast_word_security_desc,Your name is on their list. They are walking the halls in pairs, lights up.
ne_forecast_word_security_help,Tonight: the alarm starts at 2, and a patrol is on your way
ne_forecast_word_security_start,Security lights sweep the corridors. They are already looking for you.
ne_forecast_word_black_title,A peddler is asking after you
ne_forecast_word_black_desc,The night traders know you pay. One of them is working this place tonight.
ne_forecast_word_black_help,Tonight: a peddler is likely on your way
ne_forecast_word_lower_title,Someone in the Sump knows your name
ne_forecast_word_lower_desc,Word came up from the underlevel: a friend will be waiting with something to tell you.
ne_forecast_word_lower_help,Tonight: a stranger who knows you is likely on your way
ne_event_stranger_known_intro,A figure by a dead lantern looks up and grins. "I know you. You look out for people down here. Listen a second."
ne_event_stranger_away_intro,A figure by a dead lantern sees you coming and slips off into the dark. Word about you got down here first.
ne_event_stranger_hear,Hear them out
ne_event_stranger_hear_info,They know what is ahead
ne_event_stranger_known_room,"Next room over, there's {0}. Thought you should know."
ne_event_stranger_known_boss,"The last room's held by {0}. Go careful."
```

`zh.csv`:
```
ne_forecast_word_security_title,安保今晚在清查九号附楼
ne_forecast_word_security_desc,你的名字在他们的名单上。他们两人一组，打着手电在走廊里巡查。
ne_forecast_word_security_help,今晚：警戒从 2 开始，路上会碰到一支巡逻队
ne_forecast_word_security_start,安保的手电光扫过走廊。他们已经在找你了。
ne_forecast_word_black_title,有小贩在打听你
ne_forecast_word_black_desc,夜市的贩子们知道你付钱爽快。今晚他们中有人在这里做生意。
ne_forecast_word_black_help,今晚：路上很可能会遇到小贩
ne_forecast_word_lower_title,集水坑里有人知道你的名字
ne_forecast_word_lower_desc,下层区传上来消息：有个朋友会在里面等你，有话要告诉你。
ne_forecast_word_lower_help,今晚：路上很可能会遇到一个认识你的陌生人
ne_event_stranger_known_intro,一个身影坐在熄灭的提灯旁，抬头看见你，咧嘴一笑。“我认得你。你在下面照应过我们的人。听我说两句。”
ne_event_stranger_away_intro,一个身影坐在熄灭的提灯旁，看见你走近，便悄悄溜进了黑暗里。关于你的消息比你先传到了这里。
ne_event_stranger_hear,听对方说
ne_event_stranger_hear_info,对方知道前面有什么
ne_event_stranger_known_room,“隔壁房间有 {0}。觉得你该知道。”
ne_event_stranger_known_boss,“守在最后一个房间的是 {0}。小心点。”
```

**Rationale:** Voice matches existing forecast/stranger/rep lines ("Helps:" → "Tonight:" since these cards state what changes); zh terms reuse 九号附楼, 集水坑, 下层区, 警戒, 小贩, 夜市 from existing keys.
**Verification:** V1 (zh/en parity), V5, V6.
**If this fails:** `git -C <wt> checkout -- Localization/en.csv Localization/zh.csv`.

---

### Step 5: README

**Objective:** SC9.
**Confidence:** High
**Depends on:** Steps 2–4
**Do-Projex:** Encouraged

**Files:** `README.md`

**Changes:**
1. § The city hears: `The city's standing also colors three scenes, each only past 50 either way:` → `… colors four scenes …`; append a fourth bullet after the standoff bullet:
   ```
   - A stranger, at lower level 50 or more, knows you and doesn't beg: you can hear them out for what is in the next
     room (or who holds the last one), and robbing them is still offered. At -50 or less they slip away before you
     reach them, and only moving on is left.
   ```
   Then, before `At a standing of 0 nothing here changes a night.`, add:
   ```
   Three factions also put a card on the map, rolled with the day's other cards at 50% a day, so a change in standing
   shows on the next day's map:

   - Security at -50 or less, on Annex Nine: a sweep. The alarm starts at 2 and a patrol waits at a random room on the
     way (with the hunting patrol's hide check of 12).
   - Black market at 50 or more, on every area: a peddler waits at a random room on the way.
   - Lower level at 50 or more, on the Sump: a stranger who knows you waits at a random room on the way.

   A card's room only goes where the street's own room card left space, and like any forecast room it can be picked
   over first. The upper level and the revolution have no card.
   ```
2. § Testing, after the sentence ending `(no gain is ever booked above 100).`, add:
   ```
   The stranger's reads are checked the same way at 80, -80 and 0, with a bot whose first rules act only in the
   stranger's scene (the scratch copy gives that event its own scene name). `ef-sim` rolls no map cards, so the cards
   are checked on a scratch copy whose `intel(word_…) > 0` guards are forced true: the alarm starts at 2 and each
   area's `word_*` pools get scheduled; with the guards left alone nothing is.
   ```
3. § Differences, last bullet: `… as in "The city hears".` → `… as in "The city hears", and a standing past 50 either way changes a few scenes and map cards.` (keep the following sentence).

**Rationale:** Rationale promotion: README is the shipped home for the mapping and the neutral-at-0 rule.
**Verification:** V8, J2.
**If this fails:** `git -C <wt> checkout -- README.md`.

---

### Step 6: Gates

**Objective:** SC7, SC8 and the deterministic suite.
**Confidence:** High
**Depends on:** Steps 2–5
**Verify-Projex:** Encouraged

**Files:** none (outputs to `<scratchpad>`)

**Changes:** Run V1–V8 below. V2 runs several minutes: background it.

**Rationale:** Byte-identity (V3) is the neutral-at-0 proof for every committed row; probes (V4) prove each non-zero branch.
**Verification:** V1–V8.
**If this fails:** V3 differs → a new dice draw or offered option reached standing 0; diff the outputs, find the row, fix the guard (do not accept as noise). V4 case fails → read `<scratchpad>\ner-s3-probe\work\<case>.txt`.

---

## Verification Plan

PowerShell. `<fw>` = `../ExpeditionFramework` (absolute: the framework checkout beside the repo); `<wt>` = worktree path; `<sp>` = `<scratchpad>`. Run `dotnet` commands from `<fw>`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | SC6, SC7, all steps | `dotnet run -c Release --project tools/EfSim -- lint "<wt>" --strict` | last line `lint night_expeditions_reborn: 0 error(s), 0 warning(s)` | bad JSON/refs, intel pool not in an area, missing/zh-unmatched key |
| V2 | SC7 | block V2 | exit `0`; `FAIL` count `0`; last line `ef-sim night_expeditions_reborn: all checks passed` | runtime text errors, stuck runs, scene with no options |
| V3 | SC3, SC7 | block V3 | `True` | any read not neutral at 0 (new draw or option at standing 0) |
| V4 | SC1, SC2, SC3, SC5, SC8 | block V4 | six `PASS` lines; exit `0` | missing/extra stranger choices at ±80/0; cards not scheduling, alarm not 2, or acting when guards hold |
| V5 | SC1–SC6 | block V5 | five `True` | drift from the trial-verified reference edits |
| V6 | SC6 | block V6 | `16`, `16` | key missing in one language |
| V7 | Constraints | block V7 | `bdf3b12`; empty; `0`; exit `0` | framework touched; projex refs in source; `sim.json` changed |
| V8 | SC9 | block V8 | each count ≥ `1` | README sections missing |

V2 (background):
```powershell
dotnet run -c Release --project tools/EfSim -- run "<wt>" --runs 4000 *> "<sp>\ner-s3-4000.txt"; $LASTEXITCODE
(Select-String -Path "<sp>\ner-s3-4000.txt" -Pattern '^FAIL').Count
Get-Content "<sp>\ner-s3-4000.txt" -Tail 1
```

V3:
```powershell
(Get-FileHash "<sp>\ner-baseline-9bf684d-4000.txt").Hash -eq (Get-FileHash "<sp>\ner-s3-4000.txt").Hash
```

V4 (≈ 5 min):
```powershell
python -I "<sp>\ner-s3-probe\probe.py" "<wt>" "<fw>" "<sp>\ner-s3-probe\work"; $LASTEXITCODE
```
Cases: `stranger_high` (80: rule `[give, food]` never picked, `[hear_out]` picked), `stranger_high_rob` (80: `[rob]` picked), `stranger_low` (−80: `[give, food, rob, hear_out]` never, `[move_on]` picked), `stranger_zero` (0: `[hear_out]` never, `[give, food, rob]` picked), `forecast_forced` (guards forced: `memory.probe_alarm` 2; `probe_sched` Annex 1–2, Sump 1–2, Foundry 1), `forecast_neutral` (guards untouched: both 0 in all three areas).

V5 (reference compare; `trial` = `trial_apply.py` output from `9bf684d`):
```powershell
foreach ($f in 'ExpeditionFramework\areas.json','ExpeditionFramework\kit.json','ExpeditionFramework\events.json','Localization\en.csv','Localization\zh.csv') {
  (Get-FileHash "<wt>\$f").Hash -eq (Get-FileHash "<sp>\ner-s3-probe\trial\$f").Hash }
```

V6:
```powershell
$keys = 'ne_forecast_word_(security|black|lower)_(title|desc|help)|ne_forecast_word_security_start|ne_event_stranger_(known_intro|away_intro|hear|hear_info|known_room|known_boss)'
(Select-String -Path "<wt>\Localization\en.csv" -Pattern "^($keys),").Count
(Select-String -Path "<wt>\Localization\zh.csv" -Pattern "^($keys),").Count
```

V7:
```powershell
git -C "<fw>" rev-parse --short HEAD
git -C "<fw>" status --porcelain -- src tools ExpeditionFramework
(git -C "<wt>" diff master -- ExpeditionFramework | Select-String '^\+.*(\d{10}-|projex|Step \d|\bA\d+\b|\bSC\d+\b)').Count
git -C "<wt>" diff --quiet master -- sim.json; $LASTEXITCODE
```

V8:
```powershell
foreach ($p in 'colors four scenes','knows you and doesn''t beg','put a card on the map','intel\(word_','map cards') {
  (Select-String -Path "<wt>\README.md" -Pattern $p).Count }
```

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1: zh lines read naturally and keep `{0}` | SC6 | Language quality |
| J2: README additions match the data (thresholds, areas, 50%, alarm 2, keep-away removes all three choices) | SC9 | Prose accuracy |
| J3: Card text and in-run lines fit NER's voice and don't promise more than the code does ("likely" for scheduled rooms) | SC4–SC6 | Tone |

### Acceptance Criteria Validation
| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 | V4 (`stranger_high`, `stranger_high_rob`), V5 | PASS; matches reference |
| SC2 | V4 (`stranger_low`), V5 | PASS |
| SC3 | V3, V4 (`stranger_zero`) | identical sim; PASS |
| SC4 | V1, V5 | lint clean; matches reference |
| SC5 | V4 (`forecast_forced`, `forecast_neutral`), V5 | PASS |
| SC6 | V1, V6, J1 | parity; 16/16 |
| SC7 | V1, V2, V3, V7 | clean; identical; `sim.json` unchanged |
| SC8 | V4 | six PASS |
| SC9 | V8, J2 | counts ≥ 1; prose accurate |

---

## Rollback Plan

1. Abandon the projex worktree branch (`projex-abandon.ps1 … --worktree`); nothing lands on `master` in this chain.
2. If only some steps are bad, `git revert` their commits on the branch (no `--amend`, no branch deletion).

---

## Notes

### Risks
- In-game only: the intel slot `when` reads `game.rep.*` from the map scope (framework README says `game.` reads there); untested in game, like all reputation work. Mitigation: none possible here; noted for the in-game playtest.
- Two forecast picks can target the same depth (`rooms` and a card, or two cards); the later card then does nothing that night ("likely" in the text covers it).
- Card chance 50 on three areas for black market ≥ 50 can show up to three peddler cards on one day's map (one per area). Accepted: each speaks for its own area.
- Map-only behaviour (card shows/hides by area via empty pools) is not exercised by ef-sim; V1 (lint) validates pool references, V5 the exact pool lists.

### Split decision
No split — heuristic tripped (6 steps, ~520 lines / 35 KB) but steps are tightly coupled: Steps 2–4 must land together for lint to pass, and every gate needs the whole change. Single scope (NER pack).

### Open Questions
- [x] None blocking. A1/A2 (which side of each faction gets a card; 50% chance; card placement) are design choices made here and surfaced to the human by the orchestrator; changing them later is a data edit in `areas.json` + text.
