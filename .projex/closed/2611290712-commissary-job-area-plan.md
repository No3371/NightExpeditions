# commissary-job-area

> **Status:** Complete
> **Completed:** 2026-11-29
> **Walkthrough:** 2611290712-commissary-job-area-walkthrough.md
> **Log:** 2611290712-commissary-job-area-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request (user brief: the food thief invites the player on a Commissary job)
> **Related Projex:** `2611290712-smalltalk-customer-verb-plan.md` (Zoh, upstream, `/ps.customer`; closed: `2611290712-smalltalk-customer-verb-walkthrough.md`, audit `2611290757-smalltalk-customer-verb-audit.md`) | `2611290712-story-memory-verb-and-food-stamps-plan.md` (EF, upstream, `/ef.remember` + finished `food_stamp`; closed: `2611290712-story-memory-verb-and-food-stamps-walkthrough.md`, audit `2611290801-story-memory-verb-and-food-stamps-audit.md`, patch `2611290807-story-memory-audit-fixes-patch.md`) | EF `debug_memory` pack field (another agent's work, not landed at revision time; soft dependency of Step 6)
> **Worktree:** Yes

---

## Summary

The vanilla **food thief** (`foodThief`: sells stolen food, says they hit the Commissary today) sometimes asks the player along on a job after a deal. If the player says yes, the thief names a night 1-3 days out ("tomorrow", or a weekday). On that night only, a fourth NE area, **`ne_commissary`**, is on the night map. The run is short: 5 rooms, mostly searching. Searches give cheap Commissary food and now and then a food stamp (the "Commissary tickets"). Everything found is marked stolen. Guards walk the later rooms. Being spotted (any fight, a failed hide, too much noise, getting caught heading home) costs -0.5 security and -2.5 lower-level reputation.

**Scope:** NightExpeditions only: data (`ExpeditionFramework/*.json`), story (`ZohFramework/main.zoh`), text (`Localization/*.csv`), self-test C# (`src/SelfTest.cs`, `src/ZohStory.cs`), `sim.json`, docs, README, manifest.
**Estimated Changes:** 6 data files (+1 pack-file `debug_memory` entry if that field has landed), 1 story, 3 CSVs, 2 C# files, `sim.json`, 7 docs + README + manifest.

**Release order (explicit): Zoh Framework (`2611290712-smalltalk-customer-verb-plan.md`) → Expedition Framework (`2611290712-story-memory-verb-and-food-stamps-plan.md`) → Night Expeditions (this).** This plan's story calls `/ps.customer` (new in Zoh) and `/ef.remember` (new in EF). Its loot gives `food_stamp`, which EF only makes redeemable after the EF plan. Both framework plans are executed and closed: Zoh `master` `ecd5664`, EF `main` `37d492d` (+ its audit-fixes patch). This worktree's builds and sims run against those bases, rebuilt from their tips at the time of each run.

**Concurrent work:** two other agents change these repos while this executes: one adds EF's `debug_memory` pack field (EF + NE; NE gets an `ne_sim_branch` switch), one adds melee-weak enemies to NE. Rebase onto NE `master` before close and keep their work intact. Every row count, line number, digest and gate number below is as of plan time (`bf96c85`); at close, the reference is NE `master` as rebased onto (see Verification → Before close).

---

## Objective

### Problem / Gap / Need

The user's brief, verbatim:

> "When the thief who sells stolen foods and says they hit Comissary today comes, they sometimes invite the player to join / If the player accept, they give a date and the expedition appears that day / The expedition is simple, it goes for up to 5 rooms, searching mostly gives cheap foods, rarely commisary tickets, security will shows up at later rounds, when spotted, it cost the player a small amount of security rep, and a fair amount of lower level reps. Loots are marked stolen."

Ground truth behind the design:

- **The thief.** `StoreClientList.CreateFoodThief()`: `identifier = "foodThief"`, faction `FACTION_BLACK_MARKET`, `cooldown = 2`, intent SELL, `dialog_food_thief_1..` (the Commissary line). The thief puts `galaxy_blend` on the table stolen, with `forcedHeat` 25. `foodThief` is in Zoh's regular-customer registry (`ZohFramework/Data/regular_customers.txt:99`) and in NE's `locals` list (`base: regular`, which removes only tourists). So NE's existing small-talk entries already run for it.
- **Hook.** NE's story has `done_after_deal` 30 / `dismiss_after_deal` 30 (`ZohFramework/main.zoh:4`). Today it cannot tell which customer is talking. The Zoh plan adds `/ps.customer`. Small talk can carry up to 3 choices (Zoh `docs/small-talk.md:72`).
  - Rejected: a separate Zoh scene customer. It would be a second, invented thief, and the brief says this thief.
  - Rejected: the `arrive` moment. It plays before the thief's own "hit the Commissary" line and needs no deal.
- **Date.** EF's area `when` reads `memory.*` and `game.day` on the map (EF `docs/areas.md:163-182`). The EF plan's `/ef.remember` writes `memory.commissary_day` from the conversation. `ps.today` (Zoh `GameHost.Today`) and EF's day both read `StoreStation.Instance.dayCounter`. The calendar starts day 0 on a Sunday (EF `IntelQueue.Weekday`).
- **Commissary stock** (game `CommissaryData` stock list: id, price):

  | id | price |
  |---|---|
  | processed_milk | 16 |
  | processed_juice | 14 |
  | nutrifruit | 12 |
  | galaxy_blend | 25 |
  | processed_meat | 25 |
  | water_ration | 30 |
  | bandage_item | 8 |

  The shelf table uses exactly these, so the job's loot is what the Commissary sells. A `food_stamp` is genuine and worth 40: EF finishes it with `PreBuiltItemHelper.CreateRealStamp(40)` (the maker the game's welfare stamps use; changed from `CreateStamp()` by EF `2611290807-story-memory-audit-fixes-patch.md`, identical item). Stolen mark: EF loot `with { "stolen": N }`, where N is the game's heat. 25 matches the thief's own `forcedHeat`.
  - A stolen-marked pack stamp still redeems (EF audit `2611290801-story-memory-verb-and-food-stamps-audit.md`, from the decompile): `StolenHelper.InitStolenItem` touches only `STOLEN_TAG` / `STOLEN_VALUE_INT`; redeem checks `IS_OWNED_TAG`, which `DirectoryMaster.Item("food_stamp")` sets. Re-checked for the new maker: `CreateRealStamp(int)` also starts from `DirectoryMaster.Item("food_stamp")`. In-game proof stays J3.

### Success Criteria

- [x] After a deal, the food thief sometimes says `ne_commissary_invite` and offers Accept / Decline. No other customer ever does.
- [x] On Accept: one when-line (`ne_commissary_when_tomorrow`, or `ne_commissary_when_day_<0-6>` for 2-3 days out). That night `ne_commissary` is on the map, and on no other night.
- [x] On Decline: `ne_commissary_declined`. No invite for 4 days. While a job is booked (booked day ≥ today), there is no invite.
- [x] The run has 5 rooms: 2 `commissary_stock` + 3 `commissary_floor`. Search loot comes only from `ne_commissary_shelf`, and guard drops only from `ne_drop_commissary_guard`. Every item is stolen 25.
- [x] Spotted (`run.fights > 0 || run.caught || run.commissary_seen`) → security -0.5 and lower_level -2.5, once each, each with its night-log line. Not spotted → no Commissary rep change.
- [x] en/ja/zh: every new key is present on the same line number in all three, with identical placeholders. `python tools/rumour_keys.py` exits 0.
- [x] `ef-sim run --runs 4000 --digest --tally`: all checks passed. Every table row and digest line of base (NE `master` at close, after the rebase; 65 rows at plan time) is byte-identical in the result under the same ef-sim build. `matched.py` PASS (bar +3.0 pp) with the same gate figure base gives under that build (+3.88 at plan time). Lint has no warning beyond base's set.
- [x] Release build passes, and so does the `-p:SelfTests=true` build. `tools/zoh_members.py` passes against Zoh `master`.
- [x] Memory debug switch: if EF's `debug_memory` has landed by close, NE's pack has a Commissary booking switch through it, and NE has no hand-built memory-writing button. If it has not, NE has neither, and a memo records the follow-up (Step 6).
- [x] Rebased onto NE `master` before close; the concurrent agents' changes on `master` are all present in the result.

Ticked at close on deterministic evidence (round 2, base `23ff5e5`; see walkthrough). In-game proof J1–J6 is still pending, with the user.

### Out of Scope

- A named thief character, or an escort NPC in the run.
- Any change to the three existing areas' play: digest-neutral edits only.
- Making the invite reachable without a deal. The `at` map stays as it is.
- ZohFramework / ExpeditionFramework changes (separate plans above).

---

## Context

### Current State

- `ExpeditionFramework/areas.json`:
  - rooms start at `:3` (`"entrance": { },`);
  - encounters are near `:74` (`"rats": { "enemies": ["ne_enemy_rats"] },`);
  - `templates.night_area` is at `:96-256`. It gives `hidden_when: game.maimed`, kits, and the layout `floor` × `run.floors` + `final`. Its intel slots are `word_security`, `word_black`, `word_lower`, `boss`, `rooms` and `keypad`. It uses the `{area}_title` / `{area}_intro` keys;
  - `areas` start at `:259`.
- `kit.json` `search` (`:118-160`):
  - Success has a body find, `"when": "run.depth >= 2 && dice(1, 100) <= 8"` (`:134`).
  - Its failure `cond` opens with `run.natural == 1`: searches 0, alarm 3, `ne_search_blunder`, muster fights, `fight_now close/describe`, `no_bleed_tick` (`:142-149`).
  - `head_home` failure sets `run.caught`.
- `rules.json` `find_loot` (`:124-139`): a `repeat` of `give_loot` from tiers `ne_tier0..2`, plus 1-in-300 `ne_bays`.
- `ZohFramework/main.zoh` (68 lines):
  - header `smalltalk: { "at": { "done_after_deal": 30, "dismiss_after_deal": 30 }, "customers": { "include": ["locals"] } }`, `required_verbs: ["ps.entry", "ef.rumour"]`;
  - three entries `@smalltalk_arrive/done/dismiss`, each `/ef.rumour …; /if *rumour, is: ?, /exit;; /rand 1, 6; -> *lead; …`.
- `tools/rumour_keys.py` checks, inside each `@smalltalk_<moment>` body (regex up to the next `^@`), for `/converse "rumour_lead_<moment>_${*lead}";` and the `/rand 1, N` roll.
- `src/SelfTest.cs`:
  - `Verbs = { "ef.rumour", "ef.tell" }` (`:31`);
  - check 28 matches Zoh's load line `C# verbs: ef.rumour, ef.tell` (Zoh logs `VerbNames` in registration order);
  - debug buttons are added in `Register()` (`:74-78`).
- `src/ZohStory.cs:116` `talkPump.Invoke(null, new object[] { consumer, EntryPrefix + moment })`. This is 2 arguments, and the Zoh plan gives `TalkPump` a third. `tools/zoh_members.py` requires the Invoke argument count to equal the parameter count.
- `sim.json`:
  - bots at `:140` (careful, coder, greedy, delver, finisher, doser, doser_p);
  - 65 rows, the last being seed 2041 (Foundry coder);
  - `tally` ends `"surges", "crashes", "ko_saves"]`;
  - `expect.offered` starts `"press_on", "search", "head_home",`;
  - `expect.loot` is a list of cases.
- `Localization/{en,ja,zh}.csv`: `key,text`, UTF-8, CRLF, 1141 lines each, line-aligned (same key on the same line).
- `manifest.xml` Description: "Three places to go at night, the Sump, Annex Nine and the Foundry, …". README: "At night, three places open on the map."

### Key Files

| File | Change Summary |
|------|----------------|
| `ExpeditionFramework/areas.json` | rooms `commissary_stock`, `commissary_floor`; encounters `commissary_guard(s)`; area `ne_commissary` |
| `ExpeditionFramework/events.json` | event `commissary_watch` |
| `ExpeditionFramework/enemies.json` | enemy `ne_enemy_commissary_guard` |
| `ExpeditionFramework/loot.json` | tables `ne_commissary_shelf`, `ne_drop_commissary_guard` |
| `ExpeditionFramework/rules.json` | `find_loot`: Commissary branch |
| `ExpeditionFramework/kit.json` | `search`: no body find in the Commissary; a Commissary blunder branch |
| `ZohFramework/main.zoh` | the invite in `@smalltalk_done` / `@smalltalk_dismiss`; labels `@commissary_invite`, `@commissary_declined` |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | 41 new keys each, appended |
| `src/ZohStory.cs` | `TalkPump` Invoke gets a third argument, `null` |
| `src/SelfTest.cs` | `Verbs` + `ef.remember`; one debug button (send the food thief) |
| NE pack file holding `debug_memory` (where the landed EF docs say; likely `ExpeditionFramework/main.json`) | only if `debug_memory` has landed: a Commissary booking switch |
| `sim.json` | bot `lifter`; rows 65-67; tally; offered; loot case |
| `docs/commissary.md` (new), `docs/README.md`, `docs/reputation.md`, `docs/balance.md`, `docs/testing.md`, `docs/self-tests.md`, `docs/rumours.md`, `README.md`, `manifest.xml` | docs |

### Dependencies

- **Requires (met):**
  - `2611290712-smalltalk-customer-verb-plan.md` (Zoh, closed `ecd5664`): `/ps.customer`, `TalkPump(string consumer, string entry, string customer)` (`src/Game/StoryRegistry.cs:251`);
  - `2611290712-story-memory-verb-and-food-stamps-plan.md` (EF, closed `37d492d`): `/ef.remember` (registered third, after `ef.rumour`, `ef.tell`: `src/Game/StoryProvider.cs:42-44`), finished `food_stamp`.
- **Soft (optional at close):** EF `debug_memory` pack field. Used if landed; nothing waits on it (Step 6).
- **Blocks:** none.

### Constraints

- Brief rules (verbatim):
  - "No reflection in frameworks."
  - "Stage explicit paths only; a hook blocks `git add -A`/`.`."
  - "Commits end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>` plus the `Projex:` trailer."
  - "Don't install into the game's `Mods/`, launch the game, push or publish."
  - "Work in projex worktrees. From a `.projexwt` worktree, builds need absolute `-p:GameManaged=<game>/Probably Stolen_Data/Managed/`, `-p:ZohApi=` and `-p:ZohApi2=<game>/Mods/ZohFramework/ZohFramework.Api(.dll|2.dll)`, and `-p:InstallDir=<scratch folder>/`."
  - "Leave untracked `.projex/*.md` files that aren't yours."
  - (NE's `src/ZohStory.cs` reflection is a content-mod self-test, not a framework. It is unchanged in kind.)
- Digest-neutral for existing rows: shared edits must not draw RNG or change effects outside the Commissary. This was verified by probe (see Notes → Evidence). "Existing" means base's rows at close, including any the concurrent agents add.
- Coordinator instruction (verbatim): "If you want a debug switch to force the invite, plan to use `debug_memory` once it lands rather than building your own." So no NE button writes pack memory.
- Concurrent agents: rebase, don't overwrite. Files both this plan and they may touch: `ExpeditionFramework/enemies.json`, `kit.json`, `rules.json`, the pack file (`debug_memory`), `sim.json`, `Localization/*.csv`, `docs/balance.md`, `docs/testing.md`, `tools/matched.py`. Keep both sides in every conflict.
- NE voice: terse, grounded, "people, not monsters"; the guards are tired night staff.
- Source hygiene: no projex ids in JSON/zoh/C# comments; rationale comments name the rejected alternative.

### Assumptions

- `/ps.customer` gives `"foodThief"` for the thief and `nothing` otherwise (Zoh harness F113, confirmed by the Zoh audit). The game side (`SmallTalkInjector` passing `client.identifier`) is proven by compile and reading only; J1 is its first live proof.
- `/ef.remember` gives `true` after writing (EF `TestStoryMemory`; in-game self-test 31 still owed by hand).
- `foodThief`'s morning dialogue has no choices, so Zoh lets it talk (Zoh `small-talk.md:81`). Check this by hand in game (Judgment J1).
- ja/zh terms follow the game's own localization. Commissary: ja 売店 / zh 配给站. Food stamp: ja フードスタンプ / zh 食品券. Before writing, confirm both in the game's localization (`LocHelper` tables), along with the game's weekday names for ja/zh.

### Impact Analysis

- **Direct:** the files above.
- **Adjacent:** the shared `search` / `find_loot` are used by all areas. Every edit is gated by `run.commissary`, which is unset (0) elsewhere.
- **Downstream:** NE's in-game self-test check 28 now expects `ef.remember` in EF's verb list (EF before NE). Rumour self-tests play with customer `null` (no invite; Step 6 says why not `"foodThief"`). Zoh `master` already fails NE `master`'s `zoh_members.py` (Zoh audit, reproduced) until Step 6 lands; Zoh must not ship before this plan.

---

## Implementation

### Overview

Content first (Steps 1-3, all checked by ef-sim). Then text (4), story (5), self-test C# (6), sims (7), docs (8). Steps 1-3 + 7 were prototyped in a scratch copy and produced the numbers below. Copy the JSON as written.

### Step 1: Area, rooms, encounters (`areas.json`)

**Objective:** The `ne_commissary` area, on the map only on the booked day.
**Confidence:** High (probed)
**Depends on:** EF plan (memory written by the story; the area's own `run_start` write keeps lint quiet)
**Verify-Projex:** Encouraged

**Changes:**

After `"entrance": { },` (rooms):

```json
    // The Commissary job's rooms. Both set two searches; the floor rooms are where the night staff walk. A guard comes
    // through a floor room more often the deeper and the louder it gets (25% at the first floor room, the third room,
    // then +20 per room and +5 per point of alarm). At alarm 6 the staff are already looking, and the room opens on
    // them. A separate patrol pool was rejected: muster draws from the area's fights, so the guards stay one list.
    "commissary_stock": { "enter": [ { "enter_room": {} }, { "say": { "text": "ne_commissary_room_stock", "variants": 3 } }, { "set": { "var": "run.searches", "value": 2 } } ] },
    "commissary_floor": { "enter": [ { "enter_room": {} }, { "say": { "text": "ne_commissary_room_floor", "variants": 3 } }, { "set": { "var": "run.searches", "value": 2 } },
      { "cond": [
        { "when": "run.alarm >= 6", "do": [ { "say": { "text": "ne_commissary_alarm", "tone": "bad" } }, { "set": { "var": "run.commissary_seen", "value": 1 } }, { "muster": { "pool": "fights" } }, { "standoff": {} } ] },
        { "when": "dice(1, 100) <= 25 + 20 * (run.depth - 3) + 5 * run.alarm", "do": [ { "event": "commissary_watch" } ] } ] } ] },
```

After `"rats": { "enemies": ["ne_enemy_rats"] },` (encounters):

```json
    "commissary_guard": { "enemies": ["ne_enemy_commissary_guard"] },
    "commissary_guards": { "enemies": ["ne_enemy_commissary_guard", "ne_enemy_commissary_guard"], "when": "run.depth >= 5" },
```

First entry of `"areas": {`:

```json
    // The Commissary job: on the map only on the night the food thief named (memory.commissary_day, written by the
    // story's /ef.remember when the player says yes), so a job not taken lapses by itself the next day. Three things
    // are needed, and nothing else:
    // - The run clears the booking when it is today's. A plain clear was rejected: the night is played either way,
    //   and a clear on another night would wipe a job booked for later.
    // - It has no intel (intel_max 0) and no boss: a quick job, not a place.
    // - Spotted means seen, so the cost is booked outright instead of through rep_book's chance to be heard.
    // The cost is -0.5 security (one Annex clear, two thirds of a loud Annex night) and -1.5 lower level (NE's whole
    // nightly cap; six acts of mercy; about 600 credits of lower-level trade). Both are far from the ±50 standing gates,
    // and a tier of 10 takes about 7 spotted jobs.
    "ne_commissary": {
      "extends": "night_area",
      "title": "ne_commissary_title",
      "when": "memory.commissary_day > 0 && memory.commissary_day == game.day",
      "layout": [ { "room": "commissary_stock", "count": 2, "unique": false }, { "room": "commissary_floor", "count": 3, "unique": false } ],
      "intel_max": 0,
      "vars": { "floors": 5, "search_dc": 9, "loot_tier": 0, "area_no": 4, "commissary": 1 },
      "pools": { "fights": ["commissary_guard", "commissary_guards"], "bosses": [], "events": [], "word_security": [], "word_black": [], "word_lower": [], "keypad": [] },
      "on": {
        "run_start": [ { "if": { "when": "memory.commissary_day == game.day", "then": [ { "set": { "var": "memory.commissary_day", "value": 0 } } ] } } ],
        "run_end": [
          { "set": { "var": "run.commissary_spotted", "value": "run.fights > 0 || run.caught || run.commissary_seen" } },
          { "if": { "when": "run.commissary_spotted", "then": [
            { "reputation": { "faction": "security", "value": -0.5, "night_log": { "text": "ne_commissary_rep_security", "args": ["run.$rep"] } } },
            { "reputation": { "faction": "lower_level", "value": -1.5, "night_log": { "text": "ne_commissary_rep_lower", "args": ["run.$rep"] } } } ] } } ]
      }
    },
```

- The layout replaces the template's (`floor` × `run.floors` + `final`).
- `area_no` 4 follows Sump 1 / Annex 2 / Foundry 3. Check that nothing keys a table on `area_no ≤ 3`: `grep -n "area_no" ExpeditionFramework/*.json`.
- If EF merges `on` hooks (kits → area → room), the template's `rep_book` / `rep_settle` still run.

**Verification:** V1, V2.

---

### Step 2: Event, enemy, loot (`events.json`, `enemies.json`, `loot.json`)

**Objective:** The guard's walk-past, the guard, and the stolen loot.
**Confidence:** High (probed)
**Depends on:** Step 1

**Changes:**

Copy these from the probe verbatim (`<scratchpad>/plan/probe.py`, lines 43-81; reproduced here):

- `events.json`, first entry of `"events": {`: `commissary_watch`.
  - Text `ne_commissary_watch_intro`.
  - Choice `commissary_hide` (label `ne_commissary_watch_hide`, info `ne_commissary_watch_hide_info`, group `tactics`). Check `die 20, mod val.ergo, dc val.sneak_dc`.
    - Success: `win_cue`, say `ne_commissary_watch_pass` good, `alarm -2`.
    - Failure: `fail_cue`, say `ne_commissary_watch_found` bad, set `run.commissary_seen` 1, `alarm 2`, `muster fights`, `standoff {}`.
  - Choice `commissary_bolt` (label `ne_commissary_watch_bolt`, info `ne_commissary_watch_bolt_info`, group `move`). Check `die 20, dc val.home_dc`.
    - Success: say `ne_commissary_watch_bolted` good, `leave: "extracted"`.
    - Failure: `fail_cue`, say `ne_commissary_watch_found` bad, set `run.commissary_seen` 1, `muster fights`, `standoff {}`.
  - Comment: the standoff gives the usual NE way out of being seen (bribe, sneak, talk down, fight). A fight-only reveal was rejected, because "people, not monsters" means a tired guard can be paid or talked past.
- `enemies.json`, first entry: `ne_enemy_commissary_guard`.
  - name = id; tags `["melee_style", "human"]`. Comment: no `enforcer` tag, which would feed the rival logic, and a night porter is no enforcer.
  - stats `hp 10, defense 10, attack 2, dice_count 1, dice_sides 6, armor 0, bleeds 1, bribe 60, drop_chance 50, drop_credits 8`. Behavior `person_melee`.
  - attacks `baton` / `shove`: tags `["blunt"]`, hit `ne_enemy_commissary_guard_hit_0/1`, miss `…_miss_0/1`.
  - drops `ne_drop_commissary_guard`; opening `surprised`.
- `loot.json`, first entries:
  - `ne_commissary_shelf`: processed_milk 8, processed_juice 8, nutrifruit 8, galaxy_blend 6, processed_meat 4, water_ration 2, food_stamp 1. Each entry has `"with": { "stolen": 25 }`.
  - `ne_drop_commissary_guard`: processed_meat 2, bandage_item 1, both stolen 25.
  - Comment: the shelf weights. Cheap and plentiful first; one in 37 finds is a stamp, about one stamp per 4-6 nights. Stolen 25 is the heat the food thief's own goods carry.

**Verification:** V1, V2 (the loot case in Step 7 rolls every id with `stolen=25`).

---

### Step 3: Shared rules (`rules.json`, `kit.json`), digest-neutral

**Objective:** Commissary searches use the shelf and never start a fight on their own.
**Confidence:** High (probed: digests equal to base under one ef-sim build)
**Depends on:** Step 2

**Changes:**

`rules.json` `find_loot`: wrap the repeat body in a `cond`:

```json
      "do": [ { "repeat": { "count": "arg.count", "do": [ { "cond": [
        // The Commissary job's shelves have their own table; the tiers and the bay roll are for the three places.
        { "when": "run.commissary", "do": [ { "give_loot": "ne_commissary_shelf" } ] },
        { "do": [
        { "give_loot": { "from": ["ne_tier0", "ne_tier1", "ne_tier2"], "index": "…unchanged…" } },
        …existing comment and ne_bays if, unchanged…
        ] } ] }
      ] } } ]
```

`kit.json` `search`:

- Body find: `"when": "!run.commissary && run.depth >= 2 && dice(1, 100) <= 8"`. There are no strangers bleeding in the Commissary's stockroom.
- In the failure `cond`, a new **first** branch:

```json
              // In the Commissary a crash brings the staff closer instead of a fight on the spot: alarm 3 makes the
              // next floor room's guard likelier, and at 6 they are waiting. The shared blunder's fight_now was
              // rejected here: it put a fight in one Commissary night in four, before any guard had walked a room.
              { "when": "run.natural == 1 && run.commissary", "do": [
                { "set": { "var": "run.searches", "value": 0 } },
                { "alarm": 3 },
                { "say": { "text": "ne_commissary_search_blunder", "tone": "bad" } }
              ] },
```

**Verification:** V2 (digests), V3 (matched + refs).

---

### Step 4: Text (en / ja / zh)

**Objective:** 41 keys, appended at the end of each CSV (lines 1142-1182 at plan time), in the same order, CRLF. If a concurrent agent appends keys first, the rebase conflict at the CSV tails resolves as theirs then these, in the same order in all three files, so the files stay line-aligned.
**Confidence:** Medium (prose; ja/zh need care)
**Depends on:** Steps 1-2, 5

**Changes:** Append in this order. The en text is below. Write ja and zh natively, not word for word, in the register of the neighbouring NE lines (models: `ne_enemy_enforcer_*` at ja/zh 399-406, `ne_rep_down_lower`, `rumour_lead_done_*`). Placeholders must be identical per line: `{0}` / `{1}` exactly where en has them.

| Key | en |
|---|---|
| `ne_commissary_title` | The Commissary stores |
| `ne_commissary_intro` | The thief is where they said, by a service door wedged open with a folded ration card. "Shelves, not the counter. Fill the bag, keep your head down. We were never here." |
| `ne_commissary_room_stock_0` | A stockroom. Pallets of milk cartons under plastic wrap, a clipboard nobody has signed in days. |
| `ne_commissary_room_stock_1` | Cold storage. Your breath shows. Crates with the Commissary seal go up to the ceiling. |
| `ne_commissary_room_stock_2` | A sorting bay: split sacks of nutrifruit, a broken scale, the smell of old juice. |
| `ne_commissary_room_floor_0` | The back of the shop floor. Through the slats you can see the counter and the lamp on the night man's desk. |
| `ne_commissary_room_floor_1` | Aisles of tins under one humming tube. Somewhere ahead, keys jingle on a belt. |
| `ne_commissary_room_floor_2` | The loading dock. The roller door is down, and a radio murmurs in the guard hut. |
| `ne_commissary_alarm` | You've made too much noise. A whistle, then a second one, and torches turn your way. |
| `ne_commissary_watch_intro` | Footsteps. A guard on his round comes down your aisle, torch low. |
| `ne_commissary_watch_hide` | Get behind the pallets |
| `ne_commissary_watch_hide_info` | Keep still and let him pass. A quiet night makes it easier. |
| `ne_commissary_watch_pass` | The torch passes a hand's width from your boot. He keeps walking. |
| `ne_commissary_watch_found` | The torch stops on you. "Hey. You. Stay right there." |
| `ne_commissary_watch_bolt` | Make for the door |
| `ne_commissary_watch_bolt_info` | Leave now with what you carry. If he's quicker, you'll have to face him. |
| `ne_commissary_watch_bolted` | You're out the service door before he finds the light switch. The thief is already gone. |
| `ne_commissary_search_blunder` | A tower of tins comes down across the floor. Somewhere, a door opens. |
| `ne_commissary_rep_security` | The Commissary filed a report with the precinct, and your description is in it. ({0}) |
| `ne_commissary_rep_lower` | Word got round the lower levels: someone was seen robbing the Commissary, the food they queue for. ({0}) |
| `ne_enemy_commissary_guard` | Commissary guard |
| `ne_enemy_commissary_guard_look` | A night guard in a Commissary jacket, baton out. He looks more tired than angry. |
| `ne_enemy_commissary_guard_hit_0` | {0}'s baton cracks across your forearm. You lose {1} health. |
| `ne_enemy_commissary_guard_hit_1` | {0} slams you into a shelf. You lose {1} health. |
| `ne_enemy_commissary_guard_miss_0` | The baton whistles past your ear. |
| `ne_enemy_commissary_guard_miss_1` | You twist out of {0}'s grip. |
| `ne_enemy_commissary_guard_down_0` | The guard sits down hard against the shelving and stays there. |
| `ne_enemy_commissary_guard_down_1` | His baton rolls under the racks. He stays down, breathing hard. |
| `ne_commissary_invite` | Listen. There's a back door into the Commissary stores, and I could use a second pair of hands. Shelves only, nobody gets hurt. You in? |
| `ne_commissary_invite_prompt` | Go on the Commissary job? |
| `ne_commissary_accept` | I'm in. |
| `ne_commissary_decline` | Not me. |
| `ne_commissary_declined` | Suit yourself. Offer won't stand forever. |
| `ne_commissary_when_tomorrow` | Tomorrow night, then. Service door round the back. Don't be late. |
| `ne_commissary_when_day_0` | Sunday night, then. Service door round the back. Don't be late. |
| `ne_commissary_when_day_1` … `_6` | Same line with Monday … Saturday |

(41 keys = 20 area + 8 guard + 6 invite + 7 when-lines.)

- ja: Commissary = 売店, food stamp = フードスタンプ, guard = 売店の警備員. zh: Commissary = 配给站, food stamp = 食品券, guard = 配给站警卫. Confirm these against the game's own localization first (see Assumptions).
- Weekday names follow the game's own ja/zh calendar strings.
- Commas inside text: follow how the existing CSVs quote (look at a line with a comma, e.g. `ne_commissary_intro`'s neighbours). Keep the same quoting rule per file.

**Verification:** V4 (alignment + placeholders), V5 (`rumour_keys.py`), V1 (lint: missing keys).

---

### Step 5: The invite (`ZohFramework/main.zoh`)

**Objective:** The thief's offer, the date, the one-open-job and decline rules.
**Confidence:** High (the control flow is the Zoh plan's F114 fixture; only key names and the EF verb differ)
**Depends on:** Zoh plan, EF plan, Step 4

**Changes:**

- Header unchanged. Do **not** add `ps.customer` or `ef.remember` to `required_verbs`. With an older framework the missing verb's line is skipped with a warning (Zoh `docs/getting-started.md`; Zoh audit side note), so `*who` / `*booked` stay unset, the label exits `false` before a word is said, and the rumour plays as today.
- In `@smalltalk_done` and `@smalltalk_dismiss` only, insert as the first two lines (not `@smalltalk_arrive`: that moment is off and plays before the thief's Commissary line):

```zoh
/call ?, "commissary_invite"; -> *invited;
/if *invited, is: true, /exit;;
```

- After `@smalltalk_dismiss`'s `/exit;` (the end of the file, so `rumour_keys.py`'s entry regex, which runs to the next `^@`, still sees each entry whole), add:

```zoh
:: The food thief's Commissary job. The thief has just said they hit the Commissary today, so the goodbye after a
:: deal is where they ask the player along: one talk in six of theirs stays a rumour (so the thief is not only ever
:: this), which at the moments' 30% makes about one deal visit in four. Not asked, in this order: any other customer;
:: a job already booked and not yet past; within 4 days of a refusal; a lower-level standing below 0, since the
:: lower levels' word is how the thief vets a partner, and being spotted on a job costs that same standing.
:: /ef.remember is tried before a word is said, so a game whose Expedition Framework cannot book the night never
:: hears the offer. Writing 0 is harmless here: no job is booked from today on. The answer is a choice in the talk.
:: Yes books a night 1 to 3 days out (/rand leaves its max out) and names it: "tomorrow", or the weekday, since the
:: game's calendar starts on a Sunday at day 0. The story keeps its own copy of the booked day (/write) for the
:: "one open job" rule; the area reads Expedition Framework's copy. Each branch ends with /exit and a value: the
:: calling entry plays its rumour only when this gives false.
@commissary_invite
/set *thief, false;
/ps.customer; -> *who;
/if *who, is: "foodThief", /set *thief, true;;
/if *thief, is: false, /exit false;;
/ps.today; -> *today;
/read default: 0, *commissary_day;
/if `*commissary_day >= *today`, /exit false;;
/read default: 0, *commissary_ask_from;
/if `*today < *commissary_ask_from`, /exit false;;
/ps.rep "lower"; -> *lower;
/if `*lower < 0`, /exit false;;
/rand 1, 7; -> *roll;
/if `*roll == 6`, /exit false;;
/set *ready, false;
/ef.remember "commissary_day", 0; -> *booked;
/if *booked, is: true, /set *ready, true;;
/if *ready, is: false, /exit false;;
/converse "ne_commissary_invite";
/choose/
    prompt: "ne_commissary_invite_prompt"
    true "ne_commissary_accept" "yes"
    true "ne_commissary_decline" "no"
/; -> *pick;
/if *pick, is: "no", /call ?, "commissary_declined";;
/if *pick, is: "no", /exit true;;
/rand 1, 4; -> *wait;
/eval `*today + *wait`; -> *commissary_day;
/write *commissary_day;
/ef.remember "commissary_day", *commissary_day;
/eval `"ne_commissary_when_day_" + (*commissary_day % 7)`; -> *when;
/if `*wait == 1`, /set *when, "ne_commissary_when_tomorrow";;
/converse *when;
/exit true;

:: A refusal: the thief does not ask again for 4 days.
@commissary_declined
/ps.today; -> *today;
/eval `*today + 4`; -> *commissary_ask_from;
/write *commissary_ask_from;
/converse "ne_commissary_declined";
/exit;
```

- Update the header comment block (`:8-26`) with one line: the done/dismiss entries first offer the food thief's job (see `@commissary_invite`).
- Chance math: 30% (moment) × 5/6 = 25% of the thief's deal visits pass the roll. The gates (booked, refused, rep) lower it further.
- Rejected:
  - `/jump` into a shared tail: the `/call` + `/exit value` shape is the one the Zoh harness proves (F114).
  - A gate on black-market standing: the thief is black market, but the job's cost and the vetting are the lower levels'.
  - Rep ≥ 5: about 20 acts of mercy before the first offer.

**Verification:** V5, V6 (Zoh story loads in the Zoh harness is covered upstream), J1-J4.

---

### Step 6: Self-test C# (`src/ZohStory.cs`, `src/SelfTest.cs`)

**Objective:** Keep the self-test working with the new Zoh, check the new verb, add a button that sends the thief, and take the booking switch from EF's `debug_memory` instead of building one.
**Confidence:** High (C#); Medium (the `debug_memory` part: its shape is unknown at revision time)
**Depends on:** Zoh plan (TalkPump signature), EF plan (verb); `debug_memory` if landed

**Changes:**

- `ZohStory.cs:116`: `talkPump.Invoke(null, new object[] { consumer, EntryPrefix + moment, null })`. Comment (rule 6, names the rejected alternative): the third argument is the talking customer's id, which `/ps.customer` reads. It is null so the simulated talks are an ordinary customer's. Passing `"foodThief"` was rejected: the talk's verbs run for real, and when the offer's `/choose` is reached, `Talk`'s loop resumes it with no answer (`ScenePump.Next(null)` → `nothing`), which is not `"no"`. So it would take the accept branch and book a real Commissary night in the player's save (`/write` + `/ef.remember`).
  - **Decision on the Zoh audit's suggestion** (`2611290757-smalltalk-customer-verb-audit.md` § Improvements: pass `"foodThief"` and assert the invite branch): keep `null`, add no `"foodThief"` check. Reasons:
    1. The above: an unanswered or default-answered choice writes save state, which a self-test must not do.
    2. Stopping at `<Choice>` and dropping the pump avoids the booking. But the offer is gated by save state (a booking, a refusal in the last 4 days, lower rep < 0) and a 1-in-6 roll. The check could not tell "customer id lost" from "gates closed today", so it could never fail on the bug it is meant to catch.
    3. It would prove `TalkPump` → `ScenePump`, not the link the audit flags as unproven (`SmallTalkInjector` passing `client.identifier`). J1 proves that link from end to end.
- `SelfTest.cs:31`: `Verbs = { "ef.rumour", "ef.tell", "ef.remember" }` (EF registers in this order, `StoryProvider.cs:42-44`; check 28 matches the joined list).
- New SELFTEST-only button in `Register()`. It is a game-queue action, not a memory write, so `debug_memory` cannot do it, and the coordinator's instruction does not cover it:

```csharp
private const string ThiefButton = "Night Expeditions: send the food thief tomorrow";
// Register():
ModHelper.AddDebugFunction(ModEntry.ModId, ModHelper.DEBUG_CATEGORY_MODDING, ThiefButton, SendThief);

// Queues the vanilla food thief for the next day's line (the game's own future-customer queue; from the morning it
// counts the day after), so the invite can be tried without waiting on the thief's own visits.
private static void SendThief()
{
    if (!PlayerStore.HasInstance) { ModEntry.Log.Log(Prefix + "no store loaded"); return; }
    PlayerStore.Instance.QueueFuturClient("foodThief", 1);
    ModEntry.Log.Log(Prefix + "the food thief is queued for the next day");
}
```

  Match the file's existing `Prefix` / log helpers and `Unregister` (`RemoveDebugFunctions` already removes all of the mod's buttons).

- ~~`BookButton` / `BookCommissary()`, a SELFTEST button that wrote `memory:night_expeditions:commissary_day` into EF's mod data directly~~ — **superseded** by the coordinator's instruction (Constraints): memory-setting debug switches come from EF's `debug_memory`. Do not write EF's mod-data keys from NE.
- **Booking switch via `debug_memory`** (checked when this step is reached, and again after the pre-close rebase):
  1. `git -C <EF main checkout> log --oneline -5 main` and EF `docs/` (grep `debug_memory`). Note the landed shape in the log: which file holds it, what an entry looks like, whether a value can be an expression (e.g. `game.day`) or only a constant, and what build or mode shows the buttons ("DevTools-only").
  2. **Landed, takes an expression:** add one entry that sets `memory.commissary_day` to `game.day` ("book the Commissary job for tonight"), next to NE's `ne_sim_branch` entry if the other agent has added it there.
  3. **Landed, constants only:** `commissary_day` needs today's day, so a constant can't book tonight. Add a flag instead. The switch sets `memory.ne_commissary_test` to 1. Step 1's `when` becomes `"(memory.commissary_day > 0 && memory.commissary_day == game.day) || memory.ne_commissary_test"`, and its `run_start` also sets `memory.ne_commissary_test` to 0 (one run per press; this write also keeps lint quiet). Add a comment: the flag exists for the debug switch and is 0 in play. Row 67 is unaffected (flag 0). Re-run V1-V3.
  4. **Not landed by close:** ship without any booking switch, not with a hand-built one. J2 uses the natural path. Write a memo (`/memo-projex`, NE `.projex/`) titled for the follow-up: add the Commissary booking switch through `debug_memory` once it lands (2. or 3. above). Name it in the walkthrough. Nothing else in this plan waits on it.
  - Rejected: blocking the plan until `debug_memory` lands. The switch is a test convenience, and the job ships the same without it.
  - Rejected: forcing the *invite* through `debug_memory`. The invite's gates are Zoh story variables (`/read` / `/write`); `debug_memory` sets EF pack memory, which the story cannot read (EF has no story read verb). Raising the moment percents (J1) stays the way to see the offer often.

**Verification:** V7 (both builds), V8 (`zoh_members.py`), V10 (debug switch), J2.

---

### Step 7: Sims (`sim.json`)

**Objective:** Balance rows, a booking row, the loot check, the tally.
**Confidence:** High (probed)
**Depends on:** Steps 1-3

**Changes:**

- New bot `lifter`, after `doser_p`, with a comment: careful for this job. Hide when a guard comes, pay or slip a standoff, take both searches, and go home after the third room or once seen. `careful` was rejected because it has no rule for the watch event's choices.

```json
"lifter": [
  { "when": "val.scene.combat && player.hp * 2 <= player.max_hp", "pick": ["heal", "smoke_run", "flee"] },
  { "when": "val.scene.combat", "pick": ["shoot", "reload", "melee"], "target": "weakest" },
  { "when": "val.scene.event", "pick": ["commissary_hide"] },
  { "when": "val.scene.standoff", "pick": ["bribe", "sneak", "ambush"] },
  { "when": "run.searches > 0", "pick": ["search"] },
  { "when": "run.depth >= 3 || run.commissary_seen || player.hp * 2 <= player.max_hp", "pick": ["head_home"] },
  { "pick": ["press_on"] }, { "first_except": [] }
]
```

- Rows appended after base's last row (seed 2041 at plan time, so indices 65-67; if the concurrent NE agent appends rows first, these follow theirs and the indices move, written below as 65-67). Seeds 3001-3003: check that no row on base uses them already.

```json
{ "area": "ne_commissary", "kit": "smg", "bot": "lifter", "runs": 2000, "seed": 3001 },
{ "area": "ne_commissary", "kit": "smg", "bot": "greedy", "runs": 2000, "seed": 3002 },
{ "area": "ne_commissary", "kit": "smg", "bot": "lifter", "runs": 3, "seed": 3003, "days": true, "game": { "day": 2 },
  "memory": { "start": { "commissary_day": 3 }, "carry": true }, "expect": { "shown": 1 } }
```

  Row 67 is the booking row. Day 2 is not shown; day 3 is shown and its run clears the booking; day 4 is not shown. So it is shown exactly once, which proves both "that day only" and the guarded clear.
- `tally`: append `"commissary_spotted"`.
- `expect.offered`: insert `"commissary_hide", "commissary_bolt"` after `"head_home",`.
- `expect.loot`, first case:

```json
{ "area": "ne_commissary", "tables": ["ne_commissary_shelf", "ne_drop_commissary_guard"], "rolls": 2000, "seed": 7,
  "must_roll": ["processed_milk with stolen=25", "processed_juice with stolen=25", "nutrifruit with stolen=25", "galaxy_blend with stolen=25", "processed_meat with stolen=25", "water_ration with stolen=25", "food_stamp with stolen=25", "bandage_item with stolen=25"] },
```

- `tools/matched.py` needs no change. The new rows are not Annex rows, and `PAIRS` / `FIRST_NEW` index rows 0-64 only (at plan time). After the rebase, re-read `matched.py`. If the concurrent agent changed `PAIRS` / `FIRST_NEW` or the row count it expects, the Commissary rows must still be outside its sets. Do not edit `matched.py` to fit them. Escalate instead if they can't be kept outside.

**Verification:** V2, V3.

---

### Step 8: Docs, README, manifest

**Objective:** Players and modders can read what the job is and does.
**Confidence:** High
**Depends on:** Steps 1-7
**Do-Projex:** Encouraged

**Changes:**

- `docs/commissary.md` (new, spoilers like its siblings):
  - who asks and when (the food thief, after a deal, 30% × 5/6, the gates);
  - the date ("tomorrow" / weekday; lapses);
  - the rooms (2 stock + 3 floor in a random order; two searches each);
  - the guard walk-past chance formula;
  - hide / bolt; alarm 6;
  - the Commissary blunder;
  - the loot table with weights and stolen 25;
  - spotted = fight / caught / seen → -0.5 security, -1.5 lower level, booked outright;
  - save keys: `memory:night_expeditions:commissary_day` (EF); story variables `commissary_day`, `commissary_ask_from` (Zoh);
  - testing it: the "send the food thief" self-test button, and the `debug_memory` booking switch if Step 6 added one (with `ne_commissary_test` if that variant was used).
- `docs/README.md` Game Mechanics table: a row `[The Commissary job](commissary.md)`.
- `docs/reputation.md` table: a row "Seen on the Commissary job (a fight, caught going home, found by a guard, or the alarm) | Security | -0.5" and a row "… | Lower level | -1.5". Add a sentence: booked outright, not by the hear chance, and outside the nightly ±1.5 cap of the ledger's book.
- `docs/balance.md`, new `## The Commissary job`. Take the numbers from the V2 run (the probe gave the values below; recompute):

  | Row | Cleared | KO | Extracted | Fights | Items | Credits (drops) | Spotted | Security / run | Lower / run |
  |---|---|---|---|---|---|---|---|---|---|
  | lifter (65) | 0.0% | 0.1% | 100% | 0.10 | 5.79 | 1.32 | 0.21 | -0.11 | -0.32 |
  | greedy (66) | 99.2% | 0.6% | 99.4% | 0.75 | 9.83 | 15.22 | 0.44 | -0.22 | -0.66 |

  A shelf find is worth 18.5 credits on average at Commissary prices (686/37), before the stolen markdown. So a careful job brings about 105 credits of food, and a full one about 180 plus drops. Food stamps: about 0.15 / 0.25 per night. Per-run rep = spotted × cost; the game's difficulty multipliers then apply.
- `docs/testing.md`: row table entries for the three new rows at their real indices (`65–67` at plan time; seeds 3001-3003), a `lifter` bullet under Special row notes, `commissary_spotted` in the tally list (counter count = base's count + 1; "fourteen" at plan time), and the loot case.
- `docs/self-tests.md`:
  - check 28 lists `ef.remember`;
  - a "Debug buttons" note for the "send the food thief" button (and a pointer to the `debug_memory` booking switch if Step 6 added one);
  - simulated talks use no customer, so they never reach the job offer, which is tested by hand. One clause on why: a simulated talk that reached the offer's choice would answer it with nothing and book a real night.
- `docs/rumours.md` § How customer rumors work: one paragraph. When the talking customer is the food thief, the done/dismiss entries first try the Commissary offer (link `commissary.md`), and the rumour plays only if no offer was made.
- `README.md`: after "At night, three places open on the map." add "Now and then the food thief asks you along on a job at the Commissary stores, on a night of their choosing." Add `docs/commissary.md` to its docs table if the README lists docs.
- `manifest.xml` Description: "Three places to go at night, the Sump, Annex Nine and the Foundry, and now and then a job at the Commissary, played on the Expedition Framework."

**Verification:** V9.

---

## Verification Plan

From `<work-root>` (the NE worktree):
- `<game>` = `E:/SteamLibrary/steamapps/common/Probably Stolen`.
- `<EF>` = EF `main` checkout (the EF plan is merged). ef-sim = `dotnet run -c Release --project <EF>/tools/EfSim --`. EF `main` may move while this runs (`debug_memory`). Each base-vs-work comparison uses one ef-sim build for both sides.
- `<base>` = NE `master` checkout (`E:/…/Modding/NightExpeditions`, untouched by this execution; other agents may move it). Before close, `<base>` means `master` at the commit this branch was rebased onto.
- `<scratch>` = a session scratch folder.

Write outputs with `| Set-Content -Encoding utf8` in PowerShell, or with `>` in bash.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | Steps 1-4 | `ef-sim lint <work-root>` and `ef-sim lint <base>`, warnings sorted and diffed | exit 0; no warning line in work-root that is not in base (base had 31 at plan time; compare to base's set, not the number) | bad refs, missing keys, memory lint |
| V2 | Steps 1-3, 7 | `ef-sim run <work-root> --runs 4000 --digest --tally > <scratch>/run.txt` | `ef-sim night_expeditions: all checks passed`; `loot:` line shows 0 failed; rows 65-67 present; `commissary_spotted` column non-zero on 65-66 | content regressions, shown-once, loot ids/stolen |
| V3 | Step 3 neutrality | `ef-sim run <base> --runs 4000 --digest --tally > <scratch>/base.txt`; `grep '^ne_' base.txt > ref-table.txt`; `grep '^digest runs' base.txt > ref-digest.txt`; `python tools/matched.py sim.json <scratch>/run.txt ref-table.txt ref-digest.txt` | exit 0; `existing table rows identical: N/N` and `existing digest lines identical: N/N`, where N = base's row count (65 at plan time); `gate: … PASS` with the same pp figure `matched.py` gives for base against itself under this build (+3.88 at plan time) | any shared edit that moves the existing areas |
| V4 | Step 4 | ctx/python: for en/ja/zh, check that line counts are equal (base's count + 41; 1182 at plan time), that line N has the same key in all three, and that the `{n}` set per line is equal | all equal | misaligned or mismatched placeholders |
| V5 | Steps 4-5 | `python tools/rumour_keys.py` | exit 0 | broken entry shape / lead-ins |
| V6 | Step 5 | `git -C <work-root> grep -c "^/call ?, \"commissary_invite\"; -> \*invited;$" -- ZohFramework/main.zoh` and `git -C <work-root> grep -c "^@commissary_invite$\|^@commissary_declined$" -- ZohFramework/main.zoh` | `2` and `2` | invite not wired into both entries; label missing |
| V7 | Step 6 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<game>/Probably Stolen_Data/Managed/ -p:ZohApi=<game>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<game>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<scratch>/ne-install/` and the same with `-p:SelfTests=true -p:InstallDir=<scratch>/ne-install-st/` | both exit 0 | C# errors (`QueueFuturClient` name, the 3-arg Invoke) |
| V8 | Step 6 | `python tools/zoh_members.py <ZohFramework master checkout>` | exit 0 | Invoke count vs new `TalkPump` |
| V10 | Step 6 | `git -C <work-root> grep -n "SetModDataInt\|memory:" -- src` and, if `debug_memory` landed, `git -C <work-root> grep -n "commissary" -- <the debug_memory pack file>` | first: no hit that writes EF memory; second: 1 entry (or, if not landed, the follow-up memo exists) | hand-built memory switch; switch missing |
| V9 | Step 8 | `git -C <work-root> grep -c "commissary" -- docs/commissary.md docs/README.md docs/reputation.md docs/balance.md docs/testing.md docs/self-tests.md docs/rumours.md README.md manifest.xml` | every count ≥ 1 | missing docs |

The same ef-sim build must produce both V3 runs. A different EF build changes every digest (seen while probing: an older `bin/` dll and a fresh build gave different digests for identical data).

### Before close (rebase, then re-verify)

Other agents land on NE `master` and EF `main` during execution. Their sim rows, digests, lint warnings and `matched.py` baseline may move. Every check above is relative to the base at close, not to the plan-time numbers.

1. Commit all work on the ephemeral branch. Then, from `<work-root>`, rebase onto NE `master`'s current tip. Resolve conflicts by keeping both sides (Constraints → Concurrent agents; CSV tails: theirs then ours, same order in all three). Never drop or reorder their rows, keys, enemies or `debug_memory` entries. Log the base SHA in the execution log.
2. Rebuild ef-sim from EF `main`'s current tip. Re-run Step 6's `debug_memory` check (it may have landed since).
3. Re-run V1-V5, V7, V8, V10 with `<base>` = the rebased-onto `master` and the one fresh ef-sim build for both sides. Re-take `docs/balance.md`'s Commissary numbers and `docs/testing.md`'s row indices from this run.
4. If anything fails only after the rebase, fix forward on the branch, or escalate if it is a conflict with the concurrent work's intent. Then close (squash).

### Judgment Checks (in game, by the user; agents don't launch the game)

| ID | Check | Steps |
|----|-------|-------|
| J1 | The invite shows and only for the thief | Install a SelfTests build. Press "send the food thief tomorrow" and sleep a day. Buy from the thief. At goodbye, if no offer, repeat (to force it: set `done_after_deal` / `dismiss_after_deal` to 100 in the installed `Mods/NightExpeditions/ZohFramework/main.zoh`; then 5 in 6 deal visits offer). Other customers never offer. |
| J2 | The date and the map | Accept. Note the line ("tomorrow" / weekday). That night: not on the map unless it is the day. On the named night: "The Commissary stores" is on the map. The next night it is gone. Shortcut, only if Step 6 added it: the `debug_memory` booking switch (where EF shows it, e.g. DevTools), then open the night map. |
| J3 | The run | 5 rooms; searches give Commissary food marked stolen (heat 25 on the item), rarely a food stamp. Redeem a found stamp at the Commissary: +40, with no error in `Player.log`. Floor rooms bring guard walk-pasts, more often deeper and louder. Hide / bolt work. A standoff offers bribe / smokes / sneak / fight. |
| J4 | Rep | A clean run gives no Commissary night-log lines. A spotted run gives both lines; security -0.5 and lower -2.5 (scaled by difficulty). |
| J5 | Decline / one open job | Decline → "Suit yourself" and no offer for 4 days. After accepting, no new offer until the booked night has passed. |
| J6 | Text | ja and zh read naturally, with terms matching the game's. |

### Acceptance Criteria Validation

| Criterion | Check IDs |
|-----------|-----------|
| invite only from thief | J1; Zoh F113/F114 upstream |
| date + lapse | V2 (row 67 `shown 1`), J2 |
| decline / one open | J5; Zoh F114 upstream |
| 5 rooms, shelf, stolen | V2 (loot case), J3 |
| spotted rep | V2 (tally), J4 |
| text | V4, V5, V1, J6 |
| sims + matched + lint | V1, V2, V3 |
| builds + members | V7, V8 |
| memory debug switch via `debug_memory` only | V10, J2 |
| rebased, concurrent work kept | Before close 1-3 (execution log: base SHA; V3 `N/N`) |

---

## Rollback Plan

1. `projex-abandon` with `--worktree`; master is untouched.
2. After release: `ne_commissary` only appears with `memory.commissary_day` set. Removing the area leaves a harmless memory key. Removing the story label leaves story variables nobody reads.

---

## Revision Log

- **2026-11-29:** Five changes.
  - Upstream status: the Zoh and EF plans are closed (`ecd5664`, `37d492d`); the stamp maker is now `CreateRealStamp(40)`; the stolen-stamp redeem was re-checked for that maker. Trigger: `2611290712-smalltalk-customer-verb-walkthrough.md`, `2611290712-story-memory-verb-and-food-stamps-walkthrough.md`, `2611290807-story-memory-audit-fixes-patch.md` L29; decompile `PreBuiltItemHelper.CreateRealStamp(int)` → `DirectoryMaster.Item("food_stamp")`.
  - Step 6 keeps `null` for `TalkPump` and records why `"foodThief"` was rejected. Trigger: `2611290757-smalltalk-customer-verb-audit.md` § Improvements; Zoh `src/Core/ScenePump.cs:204,223` (`Next(answer = null)` resumes with `nothing`, so the offer would take the accept branch).
  - Step 6's direct-write `BookButton` is superseded by the conditional `debug_memory` switch, with a "not landed" path (memo, no switch). V10, J2, docs and Risks follow. Trigger: coordinator instruction (Constraints, verbatim).
  - Digest, row, lint, line-count and `matched.py` checks are now relative to base at close. A "Before close" rebase procedure was added. Trigger: concurrent `debug_memory` and melee-weak-enemy agents on NE `master` / EF `main`.
  - Step 5 and Risks: the stale-Zoh behaviour is now "skipped with a warning". Trigger: Zoh audit side note (Documentation Audit).
- **2026-11-29 (execution, audit fix-forward):** Lower-level cost when seen raised from -1.5 to -2.5 (Summary, Success Criteria, J4; Steps keep the original text as written at plan time). Trigger: orchestrator decision on `2611291004-commissary-job-area-audit.md` Significant 2 (-1.5 is the low end of "fair" against vanilla's -1…-5 one-off changes). J3's standoff list corrected to bribe / smokes / sneak / fight (`talk_down` needs `#enforcer`; same audit, Minor).

## Notes

### Evidence (probe, scratch copy of NE with Steps 1-3 + 7)

- Lint: the same 31 warnings as base; no new ones.
- `run --runs 4000 --digest --tally`: all checks passed; `loot: 5 case(s), 0 failed`; row 67 `shown 1` holds.
- Under one ef-sim build: 65/65 table rows and 65/65 digests identical to base, at 4000 runs (probe 2) and at 40 runs for every shared-edit file separately.
- `matched.py`: +3.88 pp PASS.
- `rumour_keys.py`: exit 0.
- An unconditional `run_start` clear failed `shown` (it wiped the booking on an earlier sim night). The shared blunder's `fight_now` gave 1.23 fights per run. Both were fixed as written above.

### Risks

- **Stale framework:**
  - With an EF lacking `/ef.remember`, the probe call gives `nothing`, so there is no offer. That is the safe failure.
  - With a Zoh lacking `/ps.customer`, the line is skipped with a warning (it is not in `required_verbs`), `*who` stays unset, and there is no offer.
  - With an NE self-test build on an old Zoh, `TalkPump` gets 3 arguments against 2 parameters, and checks 29/30 fail. This is self-test only. Release order prevents it.
- **Stolen mark:** what the game does with `stolen` heat before it has introduced stolen goods to the player is the game's own behaviour, same as the thief's wares.
- **Thief frequency:** the thief has `cooldown = 2` and comes only when the game rolls it. A player may see the offer rarely; 25% per deal visit is the knob (the `/rand 1, 7` sub-roll or the moment percents).
- **Guard kills vs voice:** guards can be killed in a fight, as any NE person can. The text keeps them human, and the standoff offers non-violent ways out.
- **The pre-offer `/ef.remember "commissary_day", 0`** also clears a booking for today made by the `debug_memory` switch (variant 2), because the story's own copy doesn't know about it. In testing, use the switch after the thief's talk, not before. The flag variant (3) is unaffected. In play only the story books, and it never reaches that line with a job booked from today on.
- **`debug_memory` shape unknown at revision time:** Step 6 branches on what lands. If it lands with neither an expression value nor a constant one that can drive the area (e.g. it only toggles booleans the pack does not read), treat it as not landed (Step 6 option 4).
- **Concurrent rebase:** conflicts are likely in `enemies.json`, `sim.json`, the CSV tails and `docs/testing.md`. See Verification → Before close.
- **`QueueFuturClient` from the debug button:** a client already queued is skipped by the game (`instance.futurStoreClientIdQueue[i] == storeClient.identifier`). Pressing twice does nothing more.

### Open Questions

- [ ] "Commissary tickets" is read as the game's `food_stamp` (the Commissary's currency). The user may have meant something else. Confirm at review. At close: still open, pending user confirmation via the coordinator; shipped as `food_stamp`.

### Split Decision

`No split. This is one repo and one feature; it is large, but every step is the same content unit, and the framework parts are already split into their own plans.`
