# Execution Log: commissary-job-area

> **Status:** Complete
> **Started:** 20261129 09:00
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
> **Plan File:** .projex/2611290712-commissary-job-area-plan.md
> **Parent:** 2611290712-commissary-job-area-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611290712-commissary-job-area

## Pre-Check Results

```
REPO_ROOT=E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions
BRANCH=master
PLAN_REL=.projex/2611290712-commissary-job-area-plan.md

WARN  Plan is not committed to branch 'master' - commit the plan before proceeding
WARN  Working tree has 4 uncommitted change(s)

PRE-CHECK PASSED
```

- Plan-not-committed warning resolved: plan committed to `master` (`f0604a7`, orchestrator-approved), status → In Progress (`2e8c618`).
- Dirty-tree warning: the 3 other untracked files (two `.projex/*-imagine.md`, `workshop/description - 複製.bbcode`) belong to other work; left alone. Worktree mode isolates this execution from them.
- Worktree created from `master` @ `2e8c618`. No task tool available in this environment; the plan's steps + this log serve as the task list.
- Bootstrap: nothing to install (C# build + ef-sim from EF checkout; no gitignored deps needed for data edits). Build output goes to scratch `InstallDir`; `bin/` `obj/` created in the worktree by `dotnet build` are removed before close.

## Steps

### 20261129 09:05 - Step 1: Area, rooms, encounters (`areas.json`)
**Action:** Added rooms `commissary_stock` / `commissary_floor` after `entrance`, encounters `commissary_guard(s)` after `rats`, and area `ne_commissary` as the first entry of `areas`, as written in the plan (guarded `run_start` clear; `run_end` sets `run.commissary_spotted` then books -0.5 security / -1.5 lower_level). `grep area_no`: only `==1`/`!=1`/`==3` tests (loot.json accessCardTable + later) and `memory.rep_last_area` (kit.json, rules.json `rep` repeat rule): no `<= 3` keying; area 4 safe. Template `night_area` has no `on`; kit `on` (rep_book) runs alongside the area's hooks.
**Result:** ef-sim lint (EF `main` `37d492d`, `tools/EfSim/bin/Release/net8.0/ef-sim.dll`) after Steps 1-3: the only errors are 20 `missing text night_expeditions:ne_commissary_*` / `ne_enemy_commissary_guard` (Step 4 adds them). Warnings sorted+diffed against base: identical set (31). V2 needs the text; run after Step 4.
**Status:** Success (structure); V1/V2 completed after Step 4

### 20261129 09:07 - Step 2: Event, enemy, loot (`events.json`, `enemies.json`, `loot.json`)
**Action:** Added `commissary_watch` (first event; hide = d20+ergo vs sneak_dc, bolt = d20 vs home_dc; found → `run.commissary_seen`, muster, standoff), `ne_enemy_commissary_guard` (first enemy; stats/attacks/drops as probe lines 58-72), `ne_commissary_shelf` + `ne_drop_commissary_guard` (first loot tables, all `with { "stolen": 25 }`), copied from probe lines 43-81, with the plan's three rationale comments (standoff vs fight-only reveal; no `enforcer` tag; shelf weights / stolen 25).
**Result:** Lint resolves every new id (no missing-ref errors; only missing text, Step 4).
**Status:** Success (structure); loot case verified in V2 after Step 7

### 20261129 09:10 - Step 3: Shared rules (`rules.json`, `kit.json`), digest-neutral
**Action:** `find_loot` repeat body wrapped in `cond`: `run.commissary` → `give_loot ne_commissary_shelf`; else the unchanged tier give + bay roll. `kit.json` `search`: body find gated `!run.commissary && …` (short-circuit keeps the d100 roll elsewhere), and a new first failure branch `run.natural == 1 && run.commissary` (searches 0, alarm 3, `ne_commissary_search_blunder`, no fight).
**Result:** Quick neutrality check, same ef-sim dll both sides, `--runs 40 --digest --tally`: base 130 `runs[`/`digest` lines, work 130 (no Commissary rows yet), base lines missing from work: 0. (Both exit 1 at 40 runs: base does too, threshold checks; full 4000-run V2/V3 after Step 7.)
**Status:** Success (40-run neutrality); full V3 after Step 7

### 20261129 09:16 - Step 4: Text (en / ja / zh)
**Action:** Confirmed terms against the game's own string tables (decompressed the `StreamingAssets/aa/StandaloneWindows64/localization-string-tables-{english,japanese,chinese(simplified)}` UnityFS bundles in scratch; LZ4 blocks; entries matched by table id): Commissary = 売店 / 配给站; Food Stamp = フードスタンプ / 食品券; Thief = 泥棒 / 小偷 (Food Thief = 食品泥棒 / 食物窃贼); Nutrifruit = ニュートリフルーツ / 营养果; weekdays 日曜日…土曜日 / 星期日…星期六; the thief's own line "Hey, We just hit the Commissary last night." = 「昨日の夜に、売店に侵入したんです。」/「嘿，我们昨晚刚抢了配给站。」 (polite ja register → the thief's ja lines use です/ます). NE's own terms kept for factions: 下層区画 / 下层区 (lower levels), 保安局 / 安保部门 (security). Appended the 41 keys in plan order (lines 1142-1182) to all three CSVs with a scratch script, CRLF.
**Result (V4/V5/V1):** First pass used CSV `QUOTE_MINIMAL`, which wrapped every en text with a comma in quotes; lint flagged 21 new `is wrapped in quotes, which the game removes` warnings (the game splits at the first comma; NE's en leaves commas bare, e.g. `ne_sump_intro`). Rewrote the tail: only the two texts with quote marks of their own (`ne_commissary_intro`, `ne_commissary_watch_found`) are wrapped, with doubled inner quotes (same form as `ne_annex_branch_take`). ja/zh use 「」/“” and full-width punctuation: no ASCII comma or quote. V4: 1182 lines each, every line's key identical across en/ja/zh, `{n}` sets identical on all 41 new lines. V1: lint exit 0, `0 error(s), 31 warning(s)`, warning set sorted+diffed = base's. V5: `rumour_keys.py` exit 0 (`missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0`).
**Status:** Success

### 20261129 09:19 - Step 5: The invite (`ZohFramework/main.zoh`)
**Action:** Header unchanged (no new `required_verbs`). `@smalltalk_done` / `@smalltalk_dismiss` open with `/call ?, "commissary_invite"; -> *invited;` + `/if *invited, is: true, /exit;;` (`@smalltalk_arrive` untouched). Appended `@commissary_invite` and `@commissary_declined` after the dismiss entry's `/exit;`, verbatim from the plan (shape = Zoh fixture `f114_customer_offer.zoh`, gate `*lower < 0` instead of `< 5`, plus the `/ef.remember "commissary_day", 0` probe and the booking `/ef.remember`). Header comment gained the one-line pointer to `@commissary_invite`; the existing "three bodies are the same" sentence now says "three rumour bodies" so it stays true.
**Result:** V5 `rumour_keys.py` exit 0 (entries still whole; story mismatches 0). V6: the plan's literal `git grep -c "…;$"` gives 0 hits in the working tree because the checkout is CRLF (`$` stops before `\r`); with the `$` anchor dropped / `.$`: `/call` line ×2, labels ×2. Against the committed blob (`git grep -c … HEAD --`, LF), the plan's literal patterns: `HEAD:ZohFramework/main.zoh:2` and `HEAD:ZohFramework/main.zoh:2`.
**Status:** Success

### 20261129 09:23 - Step 6 (part 1): Self-test C# (`src/ZohStory.cs`, `src/SelfTest.cs`)
**Action:** `ZohStory.Talk`: `talkPump.Invoke(null, new object[] { consumer, EntryPrefix + moment, null })`, with a rationale comment naming the rejected `"foodThief"` (unanswered `/choose` resumes with nothing ≠ "no" → accept branch → real booking). Kept `null`, no `"foodThief"` check (plan's decision on the Zoh audit suggestion). `SelfTest.Verbs` += `ef.remember`. New SELFTEST-registered button `ThiefButton` = "Night Expeditions: send the food thief tomorrow" → `SendThief()`: `PlayerStore.Instance.QueueFuturClient("foodThief", 1)` (decompile: `PlayerStore.QueueFuturClient(string storeClientId, int day)`; MORNING adds a day), guarded by `PlayerStore.HasInstance` with the file's `Prefix` + `ModEntry.Log.Warning/Log` helpers; the class header comment names the third button. `Unregister` unchanged (`RemoveDebugFunctions` removes all).
**Result:** V7: `dotnet build NightExpeditions.csproj -c Release` with absolute GameManaged/ZohApi/ZohApi2 and `InstallDir=<scratch>/cj/ne-install/` → 0 warnings, 0 errors, exit 0; same with `-p:SelfTests=true` `InstallDir=<scratch>/cj/ne-install-st/` → exit 0 (dlls differ: 53248 vs 54784 bytes). V8: `python tools/zoh_members.py <ZohFramework>` (Zoh `master` `ecd5664`) → `15 lookups … problems: 0`, exit 0. V10 (first half): `git grep -n "SetModDataInt\|memory:" -- src` → no hits.
- `debug_memory` check (Step 6 sub-step 1): EF `main` moved to `d5b5bb2 feat(devtools): debug_memory buttons that set a pack's memory`; NE `master` moved to `3cb4594 feat(devtools): debug panel button that arms a side passage` (`debug_memory` in `ExpeditionFramework/main.json`, entry for `ne_sim_branch`). Landed shape (EF `docs/packs.md` § Debug panel): pack-file section `debug_memory`, entry = name → whole number, or `{ "value": N, "label": "…" }`; constants only (a decimal/text/expression is a problem); buttons only in a `DevTools=true` EF build; a name no pack reads warns. → plan option 3 (constants only: flag `memory.ne_commissary_test`). Done in part 2 after rebasing onto that `master`.
**Status:** Success (part 1)

### 20261129 09:26 - Mid-execution rebase onto `master` `3cb4594`
**Action:** Worktree clean after part 1 → `git -C <work-root> rebase master` (base was `2e8c618`; `master` gained `3cb4594`: `debug_memory` `ne_sim_branch` entry in `main.json`, its notes in `kit.json` / `rules.json`, `docs/side-passages.md`, `docs/testing.md`, a patch doc). Done now rather than only before close so the booking switch lands beside the other agent's entry.
**Result:** `Successfully rebased` (6/6), no conflicts. Their `main.json` `debug_memory`, `kit.json` / `rules.json` comment edits intact.
**Status:** Success

### 20261129 09:28 - Step 6 (part 2): Commissary booking switch through `debug_memory` (option 3, constants only)
**Action:** `ExpeditionFramework/main.json` `debug_memory`: added `"ne_commissary_test": { "value": 1, "label": "put the Commissary job on the night map" }` after `ne_sim_branch`, with a comment (flag, because a button's value is a fixed number and the booking needs the press day). `areas.json` `ne_commissary`: `when` → `(memory.commissary_day > 0 && memory.commissary_day == game.day) || memory.ne_commissary_test`; `run_start` also sets `memory.ne_commissary_test` to 0 (one job per press; its only write); comment: the flag is for the debug button and 0 in play.
**Result:** ef-sim rebuilt from EF `main` `d5b5bb2` (`tools/EfSim/bin/Release/net8.0/ef-sim.dll`, built 09:27). Lint work-root: exit 0, `0 error(s), 31 warning(s)`; lint base (`master` `3cb4594`): exit 0, 31 warnings; sorted WARN sets identical (no "name no pack reads" warning for `ne_commissary_test`: the area reads it). V1-V3 re-run in Step 7 under this build.
**Status:** Success

### 20261129 09:33 - Step 7: Sims (`sim.json`)
**Action:** Bot `lifter` after `doser_p` (rules as in the plan). Rows appended after base's last (seed 2041): `ne_commissary smg lifter 2000 seed 3001`, `… greedy 2000 seed 3002`, `… lifter runs 3 seed 3003 days game.day 2 memory.start commissary_day 3 carry expect shown 1` → indices 65-67 (base still 65 rows; seeds 3001-3003 unused before). `tally` += `commissary_spotted`; `expect.offered` += `commissary_hide`, `commissary_bolt` after `head_home`; `expect.loot` first case = the Commissary tables' 8 `with stolen=25` ids.
**Result:** Same ef-sim build (EF `d5b5bb2`) for both sides, base = `master` `3cb4594`, `--runs 4000 --digest --tally`, run in parallel (3m49s):
- V2 work: exit 0, `packing: 6 case(s), 0 failed`, `loot: 5 case(s), 0 failed`, `ef-sim night_expeditions: all checks passed` (row 67's `shown 1` holds). Rows 65-67 present; `commissary_spotted` 0.21 / 0.44 / 0.23. Run-time WARN lines: work 47, base 48; the only difference is base's `bots.greedy[20] never picked an option`, which the Commissary rows now pick; no new warning.
- V3: base exit 0, all checks passed; `ref-table.txt` 65 lines, `ref-digest.txt` 65 lines. `python tools/matched.py sim.json run.txt ref-table.txt ref-digest.txt` (work) exit 0: `existing table rows identical: 65/65`, `existing digest lines identical: 65/65`, `gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS`. Base against itself: 65/65, 65/65, `+3.88 pp … PASS` — same figure.
- First `matched.py` attempt failed: `json.decoder.JSONDecodeError: Expecting property name enclosed in double quotes: line 348` — `matched.py` reads `sim.json` with plain `json.load`, and the plan's `lifter` comment was a `//` line. Removed the comment from `sim.json` (the rationale moves to `docs/testing.md`'s `lifter` bullet, Step 8); `matched.py` unchanged, as the plan requires. ef-sim strips comments, so the 4000-run output is unaffected; all gates re-run before close.
- Commissary rows (Cleared / KO / Extracted; tally fights, items, credits, spotted): lifter (65) 0.0% / 0.1% / 100.0%, 0.10, 5.79, 1.32, 0.21; greedy (66) 99.2% / 0.6% / 99.4%, 0.75, 9.83, 15.22, 0.44; lifter booking row (67) 0.0% / 0.1% / 100.0%, 0.11, 5.77, 1.50, 0.23. Identical to the plan's probe.
**Status:** Success

### 20261129 09:38 - Step 8: Docs, README, manifest
**Action:**
- `docs/commissary.md` (new, spoiler note like its siblings): the offer (moments, 30% × 5/6 ≈ one deal visit in four, the three gates, no other customer), the answers and the date ("tomorrow" / weekday, lapses), the rooms, the guard walk-past formula with per-room values, hide / bolt table, alarm 6, the Commissary blunder, standoffs, guard stats, search DC, the loot table (weights, Commissary prices, stolen 25), being seen (definition, -0.5 / -1.5, night-log lines, booked outright), save keys (`memory:night_expeditions:commissary_day`, `…:ne_commissary_test`, story `commissary_day` / `commissary_ask_from`), testing (rows 65-67, the thief button, the `debug_memory` switch).
- `docs/README.md` + `README.md` docs tables: a `The Commissary job` row. `README.md`: the plan's sentence, as its own paragraph after the opening one. `manifest.xml` Description: the plan's text.
- `docs/reputation.md`: two table rows (Security -0.5, Lower level -1.5) + the booked-outright / outside-the-±1.5-cap sentence.
- `docs/balance.md` `## The Commissary job`: the V2 table (same numbers as the probe), credits (686/37 = 18.5 per find → ~105 careful / ~180 + 15 drops pushing; stamps ~0.15 / ~0.25 a night), rep per run, danger, neutrality (65/65).
- `docs/testing.md`: rows `65–67` table entry (seeds `3001–3003`), `lifter` bullet under Special row notes (carries the rationale that could not stay as a `sim.json` comment), tally counters "fourteen" + `commissary_spotted`, the Commissary loot case in the intro, In-game tools bullet for the `debug_memory` switch.
- `docs/self-tests.md`: check 28 lists `ef.remember`; the "send the food thief tomorrow" button under How to run (with a pointer to the `debug_memory` switch); the simulated-talks-have-no-customer clause with its why.
- `docs/rumours.md` § How customer rumors work: the food-thief paragraph linking `commissary.md`.
**Result:** V9 (`git grep -c "commissary"` per file): commissary.md 13, docs/README.md 1, reputation.md 2, balance.md 3, testing.md 7, self-tests.md 2, rumours.md 1, README.md 1, manifest.xml 0. The manifest's 0 is the plan's own text ("…a job at the Commissary…", capital C only); with `-i` it is 1 (and every file ≥ 1). Text kept as the plan wrote it. `manifest.xml` parses as XML.
- Doc accuracy fixes against the plan's outline: the rooms are not "in a random order": `layout` entries run in sequence (EF `docs/areas.md`), so rooms 1-2 are stock and 3-5 shop floor (which is what the room comment's "25% at the first floor room, the third room" assumes). The doc says so.
**Status:** Success

### 20261129 09:40 - Quality and spec review
**Action:** Read the full diff `master..HEAD` for `src`, `ExpeditionFramework`, `sim.json`, `ZohFramework`. Re-read the plan's success criteria and the original brief.
**Result:** Shared edits branch only on `run.commissary` (0 outside the job); source comments carry no projex ids or line numbers, and the rationale comments name the rejected alternative (plain clear, separate patrol pool, fight-only reveal, shared blunder's `fight_now`, passing `"foodThief"`, a fixed-number booking). Brief items: invite from this thief only, sometimes (≈25% of deal visits), accept/decline in the talk, a date 1-3 days out as "tomorrow" / weekday, that night only, 5 rooms, mostly searching, cheap Commissary food + rare `food_stamp` (kept as the "Commissary tickets", per orchestrator), all loot stolen 25, guards in the later rooms (3-5), spotted → -0.5 security / -1.5 lower level. No issues found.
**Status:** Success

### 20261129 09:45 - Before close: rebase check and full re-verification
**Action:**
1. Bases: NE `master` still `3cb4594` (the melee-weak-enemy branch `projex/2611290908-melee-weak-sturdy-foes` is still at `bf96c85`, not landed). The branch already sits on `3cb4594` (mid-execution rebase), so there is nothing new to rebase; no conflicts possible. EF `main` `d5b5bb2`, Zoh `master` `ecd5664`.
2. ef-sim rebuilt from EF `main` `d5b5bb2` (`tools/EfSim/bin/Release/net8.0/ef-sim.dll`), one build for both sides. `debug_memory` re-check: landed, constants only, unchanged → the Step 6 switch (option 3) stays.
3. Re-ran every gate on branch tip `ab8a135` against base `master` `3cb4594`.
**Result:**
- V1 lint: work `lint night_expeditions: 0 error(s), 31 warning(s)` exit 0; base the same; sorted WARN sets identical.
- V2 `ef-sim run --runs 4000 --digest --tally` (work): exit 0, `packing: 6 case(s), 0 failed`, `loot: 5 case(s), 0 failed`, `ef-sim night_expeditions: all checks passed`. Output byte-identical to the Step 7 run (`cmp`), so removing the `sim.json` comment changed nothing. Run-time WARN: one fewer than base (`bots.greedy[20]` now fires), none new.
- V3: base run exit 0, all checks passed; `matched.py` (work): `existing table rows identical: 65/65`, `existing digest lines identical: 65/65`, `gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS`, exit 0; base against itself: `+3.88 pp … PASS`.
- V4: en/ja/zh 1182 lines each, keys aligned, placeholders equal on the 41 new lines.
- V5 `rumour_keys.py`: `rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0 (3 lines take told_args)`, exit 0.
- V6 (HEAD blob): `/call` ×2, labels ×2.
- V7: Release build `0 個警告 / 0 個錯誤` exit 0; `-p:SelfTests=true` `0 個警告 / 0 個錯誤` exit 0 (InstallDir in scratch).
- V8: `zoh members: 15 lookups in src/ZohStory.cs against …\ZohFramework, 69 types read, problems: 0`, exit 0 (Zoh `master` `ecd5664`).
- V9: see Step 8. V10: no `SetModDataInt` / `memory:` in `src`; `main.json` has exactly one Commissary `debug_memory` entry (`ne_commissary_test`).
- EF `tests/Sim` and EF lint `--strict` (Showcase / SampleArea) not run: EF is unchanged by this plan.
**Status:** Success

### 20261129 09:47 - Cleanup
**Action:** Removed the worktree's `bin/` and `obj/` (from the V7 builds; gitignored). Scratch outputs (`<scratchpad>/cj/`: installs, sim/lint outputs, loc dumps, scripts) are outside the repo and left for the audit.
**Result:** `git status --short --ignored` shows only the plan/log edits before the final commit.
**Status:** Success

### 20261129 10:05 - Round 2: rebase onto `master` `23ff5e5` (plated enemies landed)
**Action:** `git rebase master` from the worktree (the untracked audit file stayed untracked). Conflicts, resolved theirs first, then ours, nothing of theirs dropped:
- `areas.json` encounters: master's weighted block (weight 2 regulars, weight 1 plated) kept whole; the two Commissary encounters follow it under their own comment.
- `sim.json`: master's six plated rows (`65–70`) first, then the Commissary rows, now `71–73`; `tally` is master's list plus `commissary_spotted`.
- `docs/balance.md`: master's `## Plated enemies` section first, then `## The Commissary job`.
- `docs/testing.md`: master's `65–70` row, then the Commissary row renumbered `71–73`; master's `delver` indices (`[14]`, `[15]`, `[25]`) and plated bullets kept, our stale `delver` lines dropped, then the `lifter` bullet (rows `71` and `73`).
**Result:** 10/10 commits replayed; new tip `7a8bc32` before the fixes. Post-rebase checks:
- Weights: the Commissary's `fights` pool holds only `commissary_guard` and `commissary_guards`, and `extends night_area` brings no encounters (pools are the area's own), so the regular weight 2 never competes; both stay at the default 1 (one guard or two with even odds in room 5). Said in the new comment.
- `plating` / `memory.ne_sim_foe`: master's `kit.json` resets merged cleanly beside ours; the guard needs no `plating` (unset is 0, a regular person). `ne_sim_foe` only pins `muster_room`, which the Commissary does not use.
- Bot indices: `lifter` is a new bot (index 8) with no named rule indices; it has no plated-enemy rule (no plated foe in the Commissary), said in `testing.md`, whose "Every named bot but `shooter`" line now names `lifter` too. No doc names a `lifter` rule index.
- Seeds 3001–3003: one row each, unused elsewhere.
**Status:** Success

### 20261129 10:10 - Round 2: audit fixes (`2611291004-commissary-job-area-audit.md`)
**Action:**
- Significant 2 + magnitude decision: lower-level cost when seen -1.5 → **-2.5** (`areas.json`); security stays -0.5. The area comment's figures corrected: perks step every 20 points (8 seen jobs at lower level, 40 at security), and -2.5 is about 1500 credits of lower-level trade, which the game counts at 0.66; -1.5 recorded as rejected (low end of fair against vanilla's -1…-5). Same in `docs/commissary.md` (table and rationale; "six acts of mercy" → ten), `docs/reputation.md` (row), `docs/balance.md` (rep line and per-run columns), and the plan (Summary, Success Criteria, J4, plus a Revision Log entry; Steps keep their plan-time text).
- Minor: the `commissary_watch` comment and plan J3 now list bribe / smokes / sneak / fight (`talk_down` needs `#enforcer`).
- Minor: `SendThief` now skips, with a log line, when `PlayerStore.Instance.futurStoreClientIdQueue` (a public `List<string>` in the decompile) already holds `"foodThief"`, so `self-tests.md`'s claim is true; reworded to "A second press while the thief is still queued only says so."
- Minor: `commissary.md` standoff sentence: sneaking past is always on offer, a bribe whenever you carry the price (60 a guard, 120 for two).
- Minor: the area comment's "Three things are needed, and nothing else" → "Past the template it differs in these ways", with the test flag as the fourth bullet.
- Minor: ja `ne_commissary_intro` ending → 「ここには誰も来なかった。いいですね」 (agreed: the thief means nobody was here, not "we weren't").
**Status:** Success

### 20261129 10:18 - Round 2: full re-verification against `master` `23ff5e5`
**Action:** ef-sim rebuilt from EF `main` `d5b5bb2`, one build for both sides; every gate on the fixed tree against `23ff5e5`.
**Result:**
- V1 lint: work `lint night_expeditions: 0 error(s), 31 warning(s)` exit 0; base the same; sorted WARN sets identical.
- V2 `run --runs 4000 --digest --tally` (work): exit 0, `packing: 6 case(s), 0 failed`, `loot: 5 case(s), 0 failed`, `ef-sim night_expeditions: all checks passed`. Base: exit 0, `loot: 4 case(s)`, all checks passed. Run-time WARN: work 56, base 57; the only difference is base's `bots.greedy[21] never picked an option`, which fires in work (row 72). None new.
- V3 `matched.py` (work vs base): `existing table rows identical: 71/71`, `existing digest lines identical: 71/71`, `gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS`, exit 0; base alone: `+3.56 pp … PASS`.
- V4: en/ja/zh 1208 lines each, keys aligned, placeholders equal on the 41 Commissary lines (from line 1168), no bare LF.
- V5 `rumour_keys.py`: `rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0 (3 lines take told_args)`, exit 0.
- V7: Release `0 個警告 / 0 個錯誤` exit 0; `-p:SelfTests=true` `0 個警告 / 0 個錯誤` exit 0 (absolute `-p` args, InstallDir in scratch).
- V8 `zoh_members.py`: `zoh members: 15 lookups in src/ZohStory.cs against …\ZohFramework, 69 types read, problems: 0`, exit 0 (Zoh `master` `ecd5664`).
- V10: no `SetModDataInt` / `memory:` in `src`.
- Commissary rows (71–73) give the same play numbers as rows 65–67 did on `3cb4594`; only the per-run lower-level cost changes (Data Gathered).
**Status:** Success

## Deviations

- **V6 / V9 command literals:** V6's `…;$` grep finds nothing in the CRLF working tree; it was run against the committed blob (`HEAD`), where it gives 2 / 2. V9's case-sensitive `commissary` gives 0 for `manifest.xml`, because the plan's own Description text has only "Commissary"; with `-i` it is 1. Both are command issues, not content gaps.
- **`lifter` comment moved from `sim.json` to `docs/testing.md`:** `tools/matched.py` parses `sim.json` with plain `json.load`, so a `//` comment breaks it (`JSONDecodeError … line 348`). The plan forbids editing `matched.py`, so the rationale went into the `lifter` bullet.
- **en CSV quoting:** only texts with quote marks of their own are wrapped (`ne_commissary_intro`, `ne_commissary_watch_found`). Standard CSV quoting of every text with a comma drew 21 new lint warnings, because the game splits at the first comma.
- **Step 6 option 3 (`debug_memory` constants only):** the switch is a flag, `memory.ne_commissary_test`, set by a `debug_memory` button. The area's `when` ORs it in and its `run_start` clears it. This follows the plan's branch for a constants-only field and the coordinator's "use `debug_memory`". No memo, no hand-built writer. One effect: the flag shows the job on whatever night the button is pressed for, rather than booking "tomorrow". That is how the plan's option 3 was written.
- **Mid-execution rebase** onto `master` `3cb4594` after Step 6 part 1, so the switch sits beside `ne_sim_branch`. There were no conflicts.
- **README placement:** the plan's sentence is its own short paragraph after the opening paragraph, not inside it, for flow.
- **docs/commissary.md:** says the rooms run stock, stock, floor, floor, floor (layout entries are sequential), not "in a random order" as the plan's outline put it.
- **Log timestamps** for the start through Step 6 were first written ahead of the real clock and were corrected to it (09:00-09:38).
- **Round 2 rebase conflicts** (`areas.json`, `sim.json`, `docs/balance.md`, `docs/testing.md`) were resolved theirs first, then ours; the Commissary rows are now `71–73` and the docs say so.
- **Audit fix-forward in execution:** the -2.5 lower-level cost and the Minor fixes were applied before close, on the orchestrator's instruction, not in a separate patch.

## Issues Encountered

- ef-sim locates the framework five directories above its dll, so a build with `-o` to scratch fails with `ERROR framework not found`. Used the EF checkout's own `bin/Release/net8.0/ef-sim.dll` for every run, both sides from one build.
- The game's ja/zh strings are only in LZ4-compressed UnityFS bundles (no UnityPy available). A small pure-Python UnityFS + LZ4 reader in scratch extracted them to confirm the terms.

## Data Gathered

| Row | Cleared | KO | Extracted | Fights | Items | Credits (drops) | Spotted | Security / run | Lower / run |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| lifter (71) | 0.0% | 0.1% | 100.0% | 0.10 | 5.79 | 1.32 | 0.21 | -0.11 | -0.53 |
| greedy (72) | 99.2% | 0.6% | 99.4% | 0.75 | 9.83 | 15.22 | 0.44 | -0.22 | -1.10 |
| lifter booking (73) | 0.0% | 0.1% | 100.0% | 0.11 | 5.77 | 1.50 | 0.23 | -0.12 | -0.58 |

Round 2 (on `23ff5e5`, lower-level cost -2.5); round 1's rows `65–67` on `3cb4594` had the same play numbers and -0.32 / -0.66 lower per run at -1.5.

Food value: 18.5 credits per find (686/37), so about 107 credits careful and about 182 credits pushing, plus drops. Stamps: about 0.16 and 0.27 a night.

## User Interventions

### 20261129 09:44 - Post-Plan: orchestrator message (not the user)
**Context:** While the final sims ran.
**User Direction:** The orchestrator relayed coordinator updates: `debug_memory` landed (EF `d5b5bb2`, NE `3cb4594`); the booking switch should use `debug_memory`, with a small rule for a relative switch being fine and no follow-up memo; rebase if `master` moved and re-run all gates; keep `food_stamp` as the tickets; leave the worktree clean and don't close.
**Action:** Already in line: Step 6 part 2 uses `debug_memory` (flag rule) with no memo. Checked `master` (it has not moved) and re-ran all gates (above). The tickets stay `food_stamp`. `bin/` / `obj/` removed.
**Impact on Plan:** None.

### 20261129 10:02 - Post-Plan: orchestrator round 2 (not the user)
**Context:** After the first audit (`2611291004-commissary-job-area-audit.md`).
**User Direction:** The orchestrator relayed: rebase onto NE `master` `23ff5e5` (plated enemies) keeping both sides, theirs first; check encounter weights, `plating` / `ne_sim_foe` resets, bot indices and seeds; fix audit Significant 2 and all Minor findings; raise the lower-level cost to -2.5 (security stays -0.5); re-run every gate against `23ff5e5`; retake the numbers; re-check `master` before finishing; leave the worktree clean; don't close.
**Action:** Done as logged above (Round 2 entries).
**Impact on Plan:** Lower-level cost -2.5 (plan Summary, Success Criteria, J4, Revision Log); J3 standoff list corrected.
