# Keypad lockers

> **Status:** Complete
> **Author:** Claude Opus 5.5 (planning subagent)
> **Parent:** 2611290021-code-entry-keypad-plan.md
> **Source:** Direct request (relayed by orchestrator): events may ask for a numpad code shown earlier (rumour card or earlier room); the player must record or remember it; EF never shows it again or fills it in. NE example: a keypad locker whose code comes from a rumour card
> **Related Projex:** 2611290021-code-entry-keypad-plan.md (Expedition Framework repo; this plan Requires it) | 2611290001-branch-routes-plan.md, 2611290020-branch-bosses-plan.md (same files, see Risks) | 2611261916-locals-only-rumours-plan.md (told cards, `rumour_keys.py`)
> **Worktree:** Yes
> **Log:** 2611290041-keypad-lockers-log.md
> **Completed:** 2026-11-29
> **Walkthrough:** 2611290041-keypad-lockers-walkthrough.md

---

## Summary

Small NE use of EF's day codes + `code_entry`. A new map card, **"Keypads on the lockers"**, shows today's 4-digit code (`code.$locker`) on 25% of days per area (told by customers when Zoh Framework is in). That night the area puts a locker on the way, and every locker in that area carries a keypad: **"Punch in the code"** opens EF's keypad. Right code → quiet open, 3 finds. Two wrong codes per locker (across openings) → keypad dead, +1 alarm per wrong code; pry/cut/pick/force stay. Nothing in the run repeats the code.

**Scope:** NE content (`ExpeditionFramework/events.json`, `areas.json`, `kit.json`), `Localization/*.csv`, `sim.json`, `src/SelfTest.cs` (two constants + comment), `docs/`. No EF changes, no Zoh story edit.
**Estimated Changes:** 3 JSON content files, `sim.json`, 3 CSVs (+13 lines each), 1 C# constant line + comment, 7 doc files.

### Design decisions

| Question | Decision |
|---|---|
| Code source | Map card only (template intel slot `keypad`). A note in an earlier room is out of scope: it would read the code (a dice draw) in every run that meets it, shifting the balance rows |
| Which code | One pack code `codes.locker` (4 digits): same in all three areas on a day, new next day. Card text arg `code.$locker` (zero-padded) |
| When a locker has a keypad | Only while `intel(keypad) > 0` (this area's card is up today). Without the card a keypad would be a 1-in-10000 guess; and rows that roll no intel never see it, so their digests stay byte-identical |
| Slot position | Last in `night_area.intel`: `intel_max` drops it first; its roll comes after the others, so their picks don't change |
| Locker on the way | `run_start`: `schedule` from pool `keypad` (`["locker"]`) at `dice(1, run.rooms - 1)`, like the city cards (only when nothing is due there) |
| Tries | `"tries": "2 - run.keypad_wrong"`; `wrong`/`failure` add 1; `run.keypad_wrong` resets per locker on `enter`. Cancel keeps the count: backing away buys no fresh tries |
| Outcomes | success: `win_cue`, line, `find_loot` 3, `locker_owner` 10 (quiet like `cut`; one more find than the tools: the code was carried in from the map) · wrong: line, alarm 1 · failure: `fail_cue`, line, alarm 1, `stay` · cancel: `stay` |
| Told line | `rumour_<area>_keypad_locker` ×3: a Zoh line can't fill in the code (EF Out of Scope), so the line points at the map; the card carries the digits |
| Sim | New bot `coder` (copy of `careful` + `keypad` rule), one Sump row with `intel`, pinned `codes`, `code_entry` weights. Existing bots never press `keypad` |

---

## Objective

### Problem / Gap / Need

NE has no puzzle the player solves with information brought from the map. EF (2611290021-code-entry-keypad-plan.md) adds day codes readable on the map and in the run, and a keypad prompt; NE needs a small, self-contained use that leaves the balance table alone.

### Success Criteria

- [ ] C1 — Pack declares `codes.locker` (4 digits); template intel slot `keypad` (pool `keypad`, chance 25, told, tone good, description arg `code.$locker`) is last; all three areas have `"keypad": ["locker"]`.
- [ ] C2 — `run_start` schedules the keypad card's locker when `intel(keypad) > 0`; `locker` shows the keypad line and offers `keypad` only then, and only while `run.keypad_wrong < 2`.
- [ ] C3 — `keypad` opens `code_entry` on `code.locker` with tries `2 - run.keypad_wrong` and the outcomes in Design decisions; `code.locker` / `code.$locker` appear nowhere else in the pack (code never repeated).
- [ ] C4 — 13 new keys in `en.csv`, `jp.csv`, `zh.csv`; the three files keep identical key order and line count; lint warnings unchanged from baseline; `tools/rumour_keys.py` passes.
- [ ] C5 — `ef-sim run` (EF build with code entry) exits 0 with `keypad` in `expect.offered`, new row expecting `intel.keypad ≥ 1`, and `bots.coder[13]` used; every pre-existing row without `"intel": true` keeps its digest line byte-identical; `tools/matched.py` exits 0.
- [ ] C6 — `src/SelfTest.cs` `Means` = Sump 1.39, Annex/Foundry 1.58 with an updated comment; NE builds (`-p:SelfTests=true`) into a scratch `InstallDir`.
- [ ] C7 — Docs: `rules.md` "Keypad lockers", `README.md` index, `rumours.md`, `extending.md` (pool row, example, load note), `testing.md` (row + `coder`), `self-tests.md` (check 34 means); `balance.md` matched table re-checked.

### Out of Scope

- EF code (framework feature is the parent plan) · in-game testing (user) · publishing/release notes/manifest
- Code from a note/body in an earlier room · per-area codes · codes carried across nights · NE overrides of EF's `ef_code_*` window texts
- Changing existing locker choices or the `rooms` card's locker tip

---

## Context

### Current State

- `locker` event (`events.json:433-509`): `enter` sets `run.lock_tries` + `#pry` hint; choices `pry` / `cut` / `pick` / `force` (+ `move_on`); every success = `find_loot` 2 + `locker_owner` N. In `events` pools of all three areas (`areas.json:263,284,305`).
- Intel lives on the `night_area` template (`areas.json:155-180`): `word_security`, `word_black`, `word_lower` (standing-gated), `boss`, `rooms`; all `told`. Comment `areas.json:138-142`: slot order = survival order under `intel_max` (Sump 2, others 3). Pools `word_*` sit empty in areas they don't belong to (`areas.json:264,285,306`).
- `run_start` (`kit.json:147-194`): schedules `rooms` picks (`:160`), then city cards with `schedule { pool, at: dice(1, run.rooms - 1) }` behind `intel(...) > 0` (`:166-172`), then `ne_forecast_recall` lists scheduled events by `ne_forecast_{run.$pick}_name` (`:173-175`; `locker` → "an uncracked locker").
- ef-sim (EF `tools/EfSim/PackRun.cs`): `RollIntel` uses its own `intelRandom` and only rolls picks (never renders card text); only rows with `"intel": true` roll it (6 rows: `sim.json:241,244,247,251,290,293`). Named bots press only listed ids; `careful` reaches `pick` (always offered in `locker`) before its `first_except` rule. `random` bot presses any offered option. The digest hashes log lines + end memory.
- `sim.json`: plain JSON; 57 rows (0–56); `careful` rule `[13]` = `{ "when": "val.scene.event", "pick": ["spare", "search"] }` (`sim.json:119`); `expect.offered` `:305`. `tools/matched.py`: every Annex row paired/excluded; Sump rows free.
- `tools/rumour_keys.py`: every told slot × pool pick of each area needs `rumour_<area>_<slot>_<pick>` in en/zh/jp; generic, no edit needed.
- `src/SelfTest.cs:50-53`: check 34 compares daily card means at standing 0 to `Means` (Sump 1.25, Annex/Foundry 1.35, tolerance 0.35). Keypad card adds 0.25 × room left under the cap: Sump 0.575 → 1.39, Annex/Foundry 0.9 → 1.575 → 1.58 (rolled and told alike: the count is `min(cap, total)`).
- Lint baseline (master, current EF): `lint night_expeditions: 0 error(s), 31 warning(s)` (quote-wrapped rumour lines, jp/zh placeholder notes); `--strict` fails, so the suite diffs WARN lines instead.
- CSVs: line-parallel, 971 lines each; values unquoted with commas are fine (lint warns on quote-wrapped values). `ne_forecast_locker_help` = line 683 in all three; rumour section is last.
- How NE runs ef-sim: `workshop/publish.ps1` uses `../ExpeditionFramework/tools/EfSim` (EF main checkout beside NE) with `run <pack> --runs 4000`. From an NE worktree the same project is passed by absolute path (`$EFROOT`).

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/events.json` | events | top-level `codes.locker`; `locker` keypad line + `keypad` choice |
| `ExpeditionFramework/areas.json` | template intel, pools | slot `keypad` (last); `"keypad": ["locker"]` ×3; order comment |
| `ExpeditionFramework/kit.json` | `run_start` | schedule the card's locker |
| `Localization/en.csv`, `jp.csv`, `zh.csv` | text | 10 keys after line 683, 3 rumour lines at end |
| `sim.json` | ef-sim | bot `coder`, one row, `keypad` offered |
| `src/SelfTest.cs` | in-game self-test | `Means` + comment |
| `docs/rules.md`, `README.md`, `rumours.md`, `extending.md`, `testing.md`, `self-tests.md`, `balance.md` | docs | see Step 6 |

### Dependencies

- **Requires:** 2611290021-code-entry-keypad-plan.md executed and squash-merged into EF `main` (the EF checkout beside NE): `codes` section, `code.NAME` / `code.$NAME`, `code_entry` (fields `code`, `tries` expression, `text`, `success` / `wrong` / `failure` / `cancel`), ef-sim row keys `codes` / `code_entry`, map `CodeBook` in the game. Step 0 gates on it.
- **Blocks:** nothing.

### Constraints

- Never build/copy into the game's `Mods/`, never launch the game, push or publish. NE build only with `-p:InstallDir=$SCRATCH/...` and absolute `-p:GameManaged` (csproj defaults point at `Mods/` and don't resolve from a worktree).
- No reflection added (`src/SelfTest.cs` edit is constants only).
- Source Hygiene (SKILL.md) applies to JSONC comments and C#: no projex refs, present tense, rationale names the rejected alternative.
- All three locales get every new key, same order, same line numbers.
- Existing balance rows (no intel) must not change: nothing new may draw dice or read `code.` unless `intel(keypad) > 0`.

### Assumptions

- A1 — EF landed as planned: `code_entry`'s `tries` is an expression read at opening; `wrong` runs only when tries remain; `cancel` without `stay` ends an event; reading `code.locker` in a run rolls/stores only on first read. Verify: Step 0 + `$EFROOT/docs/codes.md`.
- A2 — An included file (`events.json`) may hold the `codes` section (EF reads sections from every included file, as `events.json` already holds `loot`, `effects`, …). Verify: V4 shows 0 errors; else move `codes` to `main.json`.
- A3 — NE master passes `ef-sim run` against the new EF unchanged (EF changes no existing behaviour). Verify: Step 0 baseline exits 0.
- A4 — Choice-level `when` may read `intel(...)` (`events.json` choices already use `when`; `intel()` is a run expression). Verify: V4.
- A5 — `careful`'s rule list is still as described (`[13]` = `spare`/`search`) at execution; another session's plan adds bot `delver` but leaves `careful`. Verify by reading `sim.json` before Step 4.

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** the 6 `intel` rows (card rolls after the others; on card nights an extra scheduled locker and, for the `random` row, keypad presses) → their digests and numbers may move; matched pairs 31/52 and 32/53 are intel rows. `ne_forecast_recall` may list the extra locker.
- **Downstream:** another pack's area that extends `night_area` must now have a `keypad` pool (empty is fine), or it fails to load with `must name one of this area's pools` → documented in `extending.md`. NE now needs an EF with `codes` (older EF can't load it) → release concern, flagged in Risks.

---

## Implementation

### Overview

Gate on EF + capture baselines on the untouched worktree; then content (pack JSON), text, self-test constant, sim, docs; then the full suite. Order: 0 → 1 → 2 → 4 (sim needs content + text); 3 any time after 1; 5 after 4; 6 last.

Shell: bash from `<work-root>`. `EFROOT` = the Expedition Framework repo-root checkout (main, beside NE), `GAME` = the game folder, `GM="$GAME/Probably Stolen_Data/Managed/"`, `SCRATCH` = a folder under the session scratchpad. The paths hold spaces, so ef-sim goes through a function, not a variable: `sim() { dotnet run -c Release --project "$EFROOT/tools/EfSim" -- "$@"; }`.

### Step 0: Gate and baselines

**Objective:** Stop if EF code entry isn't on EF main; record pre-change sim/lint output with that EF.
**Confidence:** High
**Depends on:** None

**Files:** none (writes `$SCRATCH/before.txt`, `$SCRATCH/lint-before.txt`)

**Changes:**

```bash
test "$(git -C "$EFROOT" rev-parse --abbrev-ref HEAD)" = main
git -C "$EFROOT" grep -c 'Effects\["code_entry"\]' main -- src/Core/Builtins.cs   # >= 1
test -f "$EFROOT/docs/codes.md"
sim run . --runs 4000 --digest --tally > "$SCRATCH/before.txt"; echo $?           # 0
sim lint . > "$SCRATCH/lint-before.txt"                                           # 0 error(s)
```

**Rationale:** The suite compares against output from the same EF build, so EF's own changes can't be mistaken for NE's.

**Verification:** V0.

**If this fails:** EF not landed → set this plan `Blocked`, stop. Baseline run fails → NE master is broken against the new EF: stop and report (A3), don't patch here.

---

### Step 1: Pack content

**Objective:** Code, card, scheduling, keypad choice.
**Confidence:** High
**Depends on:** Step 0
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/events.json`, `ExpeditionFramework/areas.json`, `ExpeditionFramework/kit.json`

**Changes:**

`events.json` — first key of the root object:

```jsonc
  // Today's locker code: rolled the first time a day reads it, the same on the map and in that night's run. Shown only
  // by the keypad card (areas.json); the locker's keypad below asks for it and never shows it.
  "codes": { "locker": { "digits": 4 } },
```

`events.json` — `locker`:

```jsonc
// Before:
      "enter": [
        { "set": { "var": "run.lock_tries", "value": 2 } },
        { "hint": { "missing": "#pry", "text": "ne_hint_pry" } }
      ],
      "choices": [
        {
          "id": "pry", ...

// After:
      "enter": [
        { "set": { "var": "run.lock_tries", "value": 2 } },
        { "hint": { "missing": "#pry", "text": "ne_hint_pry" } },
        // A keypad only on a day this area's keypad card is up: with no code going round it would be a 1-in-10000
        // guess, and nights that roll no intel (every balance row) never meet it.
        { "if": { "when": "intel(keypad) > 0", "then": [
          { "set": { "var": "run.keypad_wrong", "value": 0 } },
          { "say": { "text": "ne_event_locker_keypad_seen", "tone": "hint" } }
        ] } }
      ],
      "choices": [
        {
          "id": "keypad", "label": "ne_event_locker_keypad", "group": "explore",
          "when": "intel(keypad) > 0 && run.keypad_wrong < 2",
          "info": [ { "text": "ne_event_locker_keypad_info" }, { "text": "ne_info_quiet", "tone": "good" } ],
          "do": [ { "code_entry": {
            "code": "code.locker", "text": "ne_event_locker_keypad_prompt",
            // Two wrong codes per locker, counted across openings: code_entry's own tries start over each time it opens,
            // so backing away and coming back would otherwise buy fresh guesses.
            "tries": "2 - run.keypad_wrong",
            // Three finds where the tools give two: the player carried the code in from the map.
            "success": [ { "win_cue": {} },
              { "say": { "text": "ne_event_locker_keypad_open", "tone": "good" } },
              { "find_loot": { "count": 3 } },
              { "locker_owner": 10 }
            ],
            "wrong": [
              { "add": { "var": "run.keypad_wrong", "value": 1 } },
              { "say": { "text": "ne_event_locker_keypad_buzz", "tone": "bad" } },
              { "alarm": 1 }
            ],
            "failure": [ { "fail_cue": {} },
              { "add": { "var": "run.keypad_wrong", "value": 1 } },
              { "say": { "text": "ne_event_locker_keypad_dead", "tone": "bad" } },
              { "alarm": 1 },
              { "stay": {} }
            ],
            "cancel": [ { "stay": {} } ]
          } } ]
        },
        {
          "id": "pry", ...                      // pry, cut, pick, force, move_on unchanged
```

`areas.json` — comment `:138`: `"... the city's cards, then the boss rumour, then room tips."` → `"... the city's cards, then the boss rumour, then room tips, then the keypad card."`

`areas.json` — template `intel`, after the `rooms` slot:

```jsonc
        },
        // Last: intel_max drops it before any other card, and it rolls after them, so they draw the dice they drew
        // without it. The only place the locker code is shown; kit.json puts the keypad pool's locker on the way.
        {
          "id": "keypad", "pool": "keypad", "chance": 25, "tone": "good", "told": true,
          "title": "ne_forecast_keypad_title",
          "description": { "text": "ne_forecast_keypad_desc", "args": ["code.$locker"] },
          "effect": "ne_forecast_keypad_help"
        }
      ],
```

`areas.json` — pools (each area, after its `word_*` entries):

```jsonc
// ne_sump:    "word_security": [], "word_black": ["peddler"], "word_lower": ["stranger"], "keypad": ["locker"],
// ne_annex:   "word_security": ["patrol"], "word_black": ["peddler"], "word_lower": [], "keypad": ["locker"]
// ne_foundry: "word_security": [], "word_black": ["peddler"], "word_lower": [], "keypad": ["locker"]
```

`kit.json` — `run_start`, after the `word_lower` line (`:172`), before the `run.scheduled > 0` recall:

```jsonc
          // The keypad card's locker goes on the way like a city card's event: at a random floor, only when nothing is due
          // there, since schedule with intel would overwrite a rooms pick and make that card lie.
          { "if": { "when": "intel(keypad) > 0", "then": [ { "schedule": { "pool": "keypad", "at": "dice(1, run.rooms - 1)" } } ] } },
```

**Rationale:** Gating on `intel(keypad)` makes the keypad meaningful (the code exists only where the card was) and keeps every no-intel row's dice untouched. Template slot (not per-area intel) because an area's own `intel` would drop the template's.

**Verification:** V4, V8 (after Step 2: V1–V3).

**If this fails:** revert the three files.

---

### Step 2: Text

**Objective:** 13 keys in all three locales, line-parallel.
**Confidence:** High (translations: Medium, see judgment J2)
**Depends on:** Step 1
**Do-Projex:** Encouraged

**Files:** `Localization/en.csv`, `Localization/jp.csv`, `Localization/zh.csv`

**Changes:** insert the 10 keys below right after `ne_forecast_locker_help` (line 683) in each file, same order; append the 3 `rumour_*` lines at the end of each file (rumour section). No quote-wrapping.

| Key | en | jp | zh |
|---|---|---|---|
| `ne_forecast_keypad_title` | Keypads on the lockers | ロッカーにキーパッド | 储物柜装了密码锁 |
| `ne_forecast_keypad_desc` | Maintenance riveted keypads onto the old lockers down there. Today's code is going round: {0} | 整備班が古いロッカーにキーパッドを取り付けたらしい。出回っている今日のコードは {0}。 | 维修队给那边的旧储物柜铆上了密码键盘。今天流传的密码是 {0}。 |
| `ne_forecast_keypad_help` | Write the code down: this card stays up here when you go in. | コードは書き留めておけ。中に入ったらこのカードは見られない。 | 把密码记下来：进去以后就看不到这张卡了。 |
| `ne_event_locker_keypad_seen` | Someone has riveted a maintenance keypad beside the padlock. | 南京錠の横に、整備用のキーパッドがリベット留めされている。 | 挂锁旁边铆着一个维修用的密码键盘。 |
| `ne_event_locker_keypad` | Punch in the code | コードを打ち込む | 输入密码 |
| `ne_event_locker_keypad_info` | Today's maintenance code, if you kept it | 今日の整備コード（控えていれば） | 今天的维修密码——如果你记下了 |
| `ne_event_locker_keypad_prompt` | The keypad wants four digits. | キーパッドは4桁の数字を求めている。 | 键盘要求输入四位数字。 |
| `ne_event_locker_keypad_open` | The bolt clacks back and the door swings open without a sound. | ボルトがカチリと外れ、扉が音もなく開いた。 | 锁栓咔哒一声退开，柜门无声地打开了。 |
| `ne_event_locker_keypad_buzz` | The keypad gives a sour buzz. One more wrong code and it locks up. | キーパッドが不快なブザーを鳴らした。もう一度間違えればロックされる。 | 键盘发出一声刺耳的蜂鸣。再错一次就会锁死。 |
| `ne_event_locker_keypad_dead` | The keypad's light turns red and stays red. It won't take another code tonight. | キーパッドのランプが赤く灯ったまま消えない。今夜はもうコードを受け付けないだろう。 | 键盘的指示灯变红后就再没灭过。今晚它不会再接受任何密码了。 |
| `rumour_ne_sump_keypad_locker` | Maintenance put keypads on the old lockers in the Sump. A pipe-fitter let today's code slip; I wrote it on your map. | 集水層の古いロッカーに整備班がキーパッドを付けたんだ。配管工が今日のコードをうっかり漏らしてね、地図に書いといたよ。 | 维修队给集水坑那些旧储物柜装了密码键盘。有个管道工说漏了今天的密码，我给你写在地图上了。 |
| `rumour_ne_annex_keypad_locker` | Annex Nine's lockers got keypads this week. A guard sold me today's code cheap; it's on your map now. | 第9別館のロッカー、今週キーパッドが付いたんだって。警備員から今日のコードを安く買ったから、地図に書いといた。 | 九号附楼的储物柜这周装上了密码键盘。我从一个保安那儿便宜买了今天的密码，写在你地图上了。 |
| `rumour_ne_foundry_keypad_locker` | Foundry crews keep their lockers on a day code. Got today's off a shift boss; it's on your map. | 旧鋳造所の作業班はロッカーを日替わりコードで閉めてる。今日のは現場監督から聞き出したよ、地図に書いといた。 | 铸造厂的班组用每日密码锁储物柜。今天的是我从工头那儿套出来的，写在你地图上了。 |

`buzz` says "one more": it only runs when a try is left, and with `tries` = `2 - run.keypad_wrong` that is exactly one.

**Rationale:** Placement keeps the three files line-parallel (the repo's convention) and the rumour lines inside the rumour section.

**Verification:** V5, V6, V4.

**If this fails:** revert the three CSVs.

---

### Step 3: Self-test means

**Objective:** Keep check 34 centred with the new card.
**Confidence:** High
**Depends on:** Step 1
**Do-Projex:** Encouraged

**Files:** `src/SelfTest.cs`

**Changes:**

```csharp
// Before:
        // The most cards an area shows a day (intel_max in areas.json), and how many it shows on average at a standing of
        // 0: the boss rumour on half the days plus 0.85 room tips, less the Sump's one day in ten with three.
        private static readonly Dictionary<string, int> Caps = ...;
        private static readonly Dictionary<string, double> Means = new Dictionary<string, double> { { "ne_sump", 1.25 }, { "ne_annex", 1.35 }, { "ne_foundry", 1.35 } };

// After:
        // The most cards an area shows a day (intel_max in areas.json), and how many it shows on average at a standing of
        // 0: the boss rumour on half the days plus 0.85 room tips, less the Sump's one day in ten with three, plus the
        // keypad card on a quarter of the days that still have room for it (Sump 0.575 of days, Annex and Foundry 0.9).
        private static readonly Dictionary<string, int> Caps = ...;   // unchanged
        private static readonly Dictionary<string, double> Means = new Dictionary<string, double> { { "ne_sump", 1.39 }, { "ne_annex", 1.58 }, { "ne_foundry", 1.58 } };
```

**Rationale:** Without it check 34 sits 0.14 / 0.23 off-centre inside a 0.35 tolerance and a 100-day sample can fail it.

**Verification:** V7.

**If this fails:** revert the file.

---

### Step 4: Sim coverage

**Objective:** A row that meets the card and presses the keypad; existing rows untouched.
**Confidence:** High
**Depends on:** Steps 1–2
**Verify-Projex:** Encouraged

**Files:** `sim.json`

**Changes:**

- `bots`: add `"coder"` = an exact copy of `careful`'s rules with `{ "when": "val.scene.event", "pick": ["keypad"] }` inserted at index 13 (before `{ "when": "val.scene.event", "pick": ["spare", "search"] }`). If `careful` changed (A5), insert before its first `val.scene.event` rule and use that index in V3.
- `runs`: append (last row; index N = 57 unless another plan appended first — record N in the execution log):

```json
{ "area": "ne_sump", "kit": "smg", "bot": "coder", "runs": 2000, "seed": 2040, "intel": true,
  "codes": { "locker": 4071 }, "code_entry": { "right": 2, "wrong": 1, "cancel": 1 },
  "expect": { "intel.keypad": { "min": 1 } } }
```

- `expect.offered`: add `"keypad"`.

**Rationale:** Copy-plus-one-rule is the repo's precedent for a scenario bot (`delver` in 2611290001-branch-routes-plan.md); named bots never press unlisted ids, so `careful`/`greedy` rows stay as they were. Sump row: `matched.py` pairs only Annex rows. Weights hit right, wrong-then-right, failure and cancel-then-reopen. Pin makes the answers reproducible and exercises the `codes` row check. Copied `careful` rules that never fire in this one Sump row print `WARN sim.json: bots.coder[i] never picked an option`; expected (exit code unaffected), only `[13]` matters (V3).

**Verification:** V1, V2, V3, V9.

**If this fails:** revert `sim.json`.

---

### Step 5: Docs

**Objective:** Players' rules, modders' pool requirement, test rows.
**Confidence:** High
**Depends on:** Steps 1–4
**Do-Projex:** Encouraged

**Files:** `docs/rules.md`, `docs/README.md`, `docs/rumours.md`, `docs/extending.md`, `docs/testing.md`, `docs/self-tests.md`, `docs/balance.md`

**Changes:**

- `rules.md`: new `## Keypad lockers` before `## Ship bays`: on 25% of days per area the map card "Keypads on the lockers" shows a 4-digit code (same in every area that day; a new one next day; reloading an unsaved day rolls it again with the cards; with Zoh Framework a customer tells it, the card holds the digits); that night the area puts a locker on the way (a random floor with nothing else due) and every locker there has a keypad; "Punch in the code": 2 wrong codes per locker in all (backing away keeps the count), +1 alarm each; right: silent, 3 finds, 10% someone claims it; dead keypad leaves the other ways in; nothing inside shows the code again — note it.
- `README.md` index: Core rules row adds "keypad lockers".
- `rumours.md` (bullets under "How customer rumors work"): the keypad card's line can't say the digits; the card it puts on the map does.
- `extending.md`: pools table row `` `keypad` | Events | The locker the [keypad card](rules.md#keypad-lockers) puts on the way (`locker`; empty for no keypads) ``; "A new destination" example pools add `"keypad": []`; Key details bullet: an area extending `night_area` needs every pool the template's intel names (`word_security`, `word_black`, `word_lower`, `keypad`), else it fails to load ("must name one of this area's pools"); a keypad card in another pack's area needs `rumour_<area>_keypad_<pick>` with Zoh.
- `testing.md`: rows table gains `N` / `2040` (keypad lockers: Sump, `smg`, bot `coder`, `intel`, pinned `codes.locker`, `code_entry` right 2 / wrong 1 / cancel 1, `intel.keypad ≥ 1`); Special row note for `coder` (copy of `careful` + `keypad` rule; other bots never press it, and nights without intel have no keypad); intro: ef-sim needs an Expedition Framework with codes.
- `self-tests.md` check 34: `1.25 (Sump) and 1.35 (Annex/Foundry)` → `1.39 (Sump) and 1.58 (Annex/Foundry)`.
- `balance.md`: if V2's `matched.py` "matched set" means, rounded as the table is, differ from the "All 20 pairs" row, update that row (plain-pairs row has no intel rows → unchanged).

**Verification:** V10, J3.

**If this fails:** revert doc files.

---

### Step 6: Full suite

**Objective:** Run V1–V11 on the finished worktree; log outputs; remove `$SCRATCH` build output before close.
**Confidence:** High
**Depends on:** Steps 1–5

**Files:** none

**Verification:** V1–V11.

**If this fails:** fix in the step that owns the failing file; a row `expect` failing on an intel row → log measured value and stop for the user (don't widen ranges silently).

---

## Verification Plan

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | the Step 0 block | branch `main`; count ≥ 1; file exists; both runs exit 0; lint `0 error(s)` | EF not landed; broken baseline |
| V1 | C5 | `sim run . --runs 4000 --digest --tally > "$SCRATCH/after.txt"; echo $?` | `0`; `grep -cE 'never offered\|unfilled' "$SCRATCH/after.txt"` = `0` | keypad never offered, failed row expect, unfilled prompt/card text, bad `codes`/`code_entry` row keys |
| V2 | C5 | `python tools/matched.py sim.json "$SCRATCH/after.txt"; echo $?` | `0` (gate PASS) | Foundry-over-Annex gate broken by intel-row drift |
| V3 | C5 | `grep -c 'WARN sim.json: bots.coder\[13\] ' "$SCRATCH/after.txt"` | `0` | `coder`'s keypad rule never fired |
| V4 | C1–C4 | `sim lint . > "$SCRATCH/lint-after.txt"; diff <(grep '^WARN' "$SCRATCH/lint-before.txt" \| sort) <(grep '^WARN' "$SCRATCH/lint-after.txt" \| sort)` and `grep -c ' 0 error(s)' "$SCRATCH/lint-after.txt"` | diff empty (exit 0); `1` | load problems, unknown code, missing en keys, placeholder parity, effects-after-`code_entry` lint |
| V5 | C4 | `python tools/rumour_keys.py; echo $?` | `0` | missing told lines for `keypad` |
| V6 | C4 | `python -c "import sys;L=lambda l:open('Localization/'+l+'.csv',encoding='utf-8').read().splitlines();f=lambda l:[x.split(',',1)[0] for x in L(l) if x and not x.startswith('#')];e,j,z=f('en'),f('jp'),f('zh');n={len(L(l)) for l in ('en','jp','zh')};k=['ne_forecast_keypad_title','ne_forecast_keypad_desc','ne_forecast_keypad_help','ne_event_locker_keypad_seen','ne_event_locker_keypad','ne_event_locker_keypad_info','ne_event_locker_keypad_prompt','ne_event_locker_keypad_open','ne_event_locker_keypad_buzz','ne_event_locker_keypad_dead','rumour_ne_sump_keypad_locker','rumour_ne_annex_keypad_locker','rumour_ne_foundry_keypad_locker'];ok=e==j==z and len(n)==1 and all(e.count(x)==1 for x in k);print(ok,n);sys.exit(0 if ok else 1)"` (compare `n` with the baseline count + 13 from `git show master:Localization/en.csv \| wc -l`) | `True {N}`, exit 0, N = baseline + 13 | a locale missing a key, order drift, line counts apart, duplicate key |
| V7 | C6 | `dotnet build NightExpeditions.csproj -c Release --nologo -p:SelfTests=true "-p:GameManaged=$GM" "-p:InstallDir=$SCRATCH/install-ne/"` and `grep -c '{ "ne_sump", 1.39 }, { "ne_annex", 1.58 }, { "ne_foundry", 1.58 }' src/SelfTest.cs` | exit 0, `0 Error(s)`; `1` | compile break; stale means |
| V8 | C3 | `git grep -n -E 'code\.\$?locker' -- ExpeditionFramework \| wc -l` | `2` (areas.json description arg, events.json `code`) | code shown anywhere else in the run |
| V9 | C5 | `python - "$SCRATCH/before.txt" "$SCRATCH/after.txt" sim.json <<'EOF'`<br>`import json,sys`<br>`d=[[l for l in open(p,encoding='utf-8').read().splitlines() if l.startswith('digest runs[')] for p in sys.argv[1:3]]`<br>`rows=json.load(open(sys.argv[3],encoding='utf-8'))['runs']`<br>`bad=[i for i in range(len(d[0])) if not rows[i].get('intel') and d[0][i]!=d[1][i]]`<br>`print('changed rows without intel:',bad);sys.exit(1 if bad else 0)`<br>`EOF` | `changed rows without intel: []`, exit 0 | keypad/code leaking into nights without the card (dice drawn, code rolled, text logged) |
| V10 | C7 | `grep -c -i keypad docs/rules.md docs/README.md docs/rumours.md docs/extending.md docs/testing.md` and `grep -c '1.39 (Sump)' docs/self-tests.md` | each ≥ 1; `1` | missing docs |
| V11 | hygiene | `git diff master -- ExpeditionFramework src sim.json \| grep -nE '^\+.*(projex\|[Ss]tep [0-9]\|[0-9]{10}-)'` | no output | projex refs in sources |

In table cells `\|` stands for a plain `|`. `git -C <work-root>` for every git call during execution; commands above run from `<work-root>`. Remove `$SCRATCH/install-ne/` before close (Cleanup contract); nothing is written inside the worktree except tracked edits (ef-sim's build output lands in `$EFROOT/tools/EfSim/bin|obj`, ignored there).

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1 In game (user): card shows a zero-padded 4-digit code; that night a locker shows the keypad line and "Punch in the code"; right code opens it quietly with 3 finds; one wrong → buzz + "Tries left: 1"; cancel then reopen → one try; second wrong → dead line, keypad gone, pry/pick still there; no keypad in an area without the card; with Zoh, a customer tells the card and the line names no digits; check 34 PASS in a `-p:SelfTests=true` build | C1–C3, C6 | needs the running game; agents may not install into `Mods/` |
| J2 jp/zh lines read naturally and match the en tone | C4 | translation quality |
| J3 `rules.md` section is enough for a player; `extending.md` load note is clear | C7 | prose |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V4, V8, J1 | pass |
| C2 | V1, V9, J1 | pass |
| C3 | V1, V8, J1 | pass |
| C4 | V4, V5, V6, J2 | pass |
| C5 | V1, V2, V3, V9 | pass |
| C6 | V7, J1 | pass |
| C7 | V10, J3 | pass |

---

## Rollback Plan

1. Abandon the execution branch (`projex-abandon --worktree`); `master` keeps only this plan.
2. Nothing else depends on the change; EF's code entry stays usable by other packs.

---

## Notes

### Risks

- **Same files as 2611290001-branch-routes-plan.md / 2611290020-branch-bosses-plan.md** (`areas.json` pools lines, `kit.json` `run_start`, `events.json`, CSV tails, `sim.json` bots/rows/offered, `docs/testing.md`, `docs/extending.md`, `docs/balance.md`): whichever lands second merges textually (no semantic conflict: side passages don't touch `locker` or intel). Row index N and `testing.md` numbering follow `sim.json` at execution; if branch-routes re-measured `balance.md` first, Step 5's check runs on its numbers.
- **Uncommitted edits on master at plan time** (another session: `sim.json`, `docs/rules.md`, `docs/extending.md`, `ExpeditionFramework/loot.json`): the worktree is cut from committed `master`; re-read those files at execution (row index N, `careful`'s rule list, doc anchors) and expect a textual merge at close if that work lands first.
- **Intel-row drift → matched gate:** current gap 3.5 pp vs bar 3.0; pairs 31/52 and 32/53 are intel rows and both sides move. V2 catches it; if it fails, stop for the user (balance call), don't tune.
- **Third-party areas on `night_area`** without a `keypad` pool stop loading. Documented; no runtime fallback exists (EF requires a slot's pool).
- **EF version:** NE with `codes` needs the EF release that has them; the manifest names no EF version. Release notes/publish are the user's (out of scope).
- **Scheduled locker can miss** when the random depth already holds a scheduled event (same as the city cards); a locker from the plain `events` pool still has the keypad that night.

### Decisions

- D1 — Card-only source (no earlier-room note): a note read in ordinary nights would roll the code and shift balance digests; the card path touches only intel rows.
- D2 — Keypad only on card days in that area (not on every locker): a code-less keypad is noise and would change every row with a `random` bot.
- D3 — One code city-wide per day, not per area: one `codes` entry; the cards are per area anyway.
- Split: no split — single scope (NE root `.projex/`), within size budget.

### Open Questions

- (none)
