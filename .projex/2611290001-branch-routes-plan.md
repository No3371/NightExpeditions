# branch-routes

> **Status:** Ready
> **Author:** Claude Fable 5.2 (planning agent)
> **Parent:** User
> **Source:** Direct request
> **Related Projex:** 2611290001-reroute-effect-plan.md (Expedition Framework repo; this plan Requires it) | 2611290020-branch-bosses-plan.md (fills the `branch_bosses` pools; Requires this plan) | 2611270440-ne-content-expansion-a-imagine.md ("The fork") | 2611270430-ne-content-expansion-b-imagine.md (area lore)
> **Worktree:** Yes

---

## Summary

Side passages: something done in a regular room (a search find, blowing the Annex bulkhead, a spared enemy's tip, a helped stranger, a won fight) can put up a one-room offer. One kit action, "Take the side passage", takes it: lore line, the way back seals, the rest of the night is rerouted through 3+ hidden extra floors to a boss picked at that moment: 70% from the area's `branch_bosses` pool (side-passage bosses, added by 2611290020-branch-bosses-plan.md), otherwise the night's own boss. While sealed in: no Pull out, "room N / ?", enemies get a small buff, rewards are bigger. Clearing the boss room reopens the way home.

**Scope:** Night Expeditions content (`ExpeditionFramework/*.json`), `Localization/*.csv`, `sim.json`, `tools/matched.py`, `docs/`. No C# (`src/`), no Zoh story.
**Estimated Changes:** 6 JSON files, 3 CSV files (+19 lines each), 1 Python constant, 7 doc files (1 new).

---

## Objective

### Problem / Gap / Need

A night is linear and fixed at run start (`night_area` layout: `floor` × `run.floors` + `final`). No route choice exists; the only exit decision is Pull out vs Push deeper.

### Success Criteria

- [ ] C1 — Five sources can raise an offer (`run.branch_offer = 1` + `{area}_branch_offer` line): search success (5%), door `blow` (always), spare's tip (40% of the existing 30% tip), stranger `give`/`food` success (35%), won non-boss fight (6%). No offer when `!run.branch`, already branched, cleared, or in the final room.
- [ ] C2 — Offer lasts one room: entering any room clears it.
- [ ] C3 — Action `side_passage` shows only while an offer is up, not branched, not cleared; pressing it: confirm → ground cleared → `{area}_branch_take` → `run.branched = 1` → boss pick (70%: cast from `pools.branch_bosses` and recast role `boss`, `run.branch_new_boss = 1`; pool empty or the other 30%: the night's boss stays) → `reroute` (`floor` × `run.branch_len`, then `final`) → next room.
- [ ] C4 — While `run.branched && !run.cleared`: `head_home` not offered. Knock-out and the boss-fight-lost `retreat` unchanged. After the boss room is cleared: `{area}_branch_out` line, `head_home` offered again.
- [ ] C5 — While branched: HUD title `ne_panel_title_branched` ("N/?"), room header `ne_room_header_branched`; unbranched texts unchanged.
- [ ] C6 — While branched: every enemy that appears gets status `cornered` (+1 attack, +1 defense); won fight gives at least 2 searches; rooms that grant searches grant 1 more; boss jackpot ×1.5 credits and 4 finds instead of 3.
- [ ] C7 — 19 new text keys present in `en.csv`, `jp.csv`, `zh.csv`; files stay line-parallel.
- [ ] C8 — `ef-sim run` passes with new bot `delver`, pinned rows 57–59, `side_passage` in `expect.offered`; pinned rows branch in ≥85% of runs; `tools/matched.py` exits 0 (Foundry-over-Annex KO gate still ≥ +3.0 pp).
- [ ] C9 — Docs: new `docs/side-passages.md`; `README` index, `rules.md`, `testing.md`, `balance.md` (re-measured), `extending.md`, `set-pieces.md` updated.

### Out of Scope

- Expedition Framework changes (2611290001-reroute-effect-plan.md).
- Branch-only rooms and events (D6). The side-passage bosses themselves — enemy definitions, texts, pool entries: 2611290020-branch-bosses-plan.md. This plan ships the pick with empty pools.
- Peddler as an offer source (its tip-off branch has its own `peddler_friendly` state; add when wanted).
- Sounds for the seal; night-log / ledger / reputation lines for branched nights.
- `src/SelfTest.cs`, Zoh story, workshop pages, version bump / release.
- Installing into `Mods/`, launching the game.

---

## Context

### Current State

- Layout: `night_area` template (`ExpeditionFramework/areas.json:104-107`) `floor` × `run.floors` + `final`; Sump overrides with one `set_pieces` pool slot at `run.set_at` (`:254-259`). `entrance` room is depth 0. `run.rooms` = floors + 1 (Sump 5, Annex/Foundry 6).
- `enter_room` (`rules.json:577-583`): resets `searches`/`hunted`/`claimant`, says `ne_room_header` (`run.depth`, `run.rooms`). Called by every room (`enter_floor`, `enter_final`, Sump set pieces).
- `enter_floor` (`rules.json:604-612`): `enter_room` → scheduled room or `room_table` → `uncast late` → `floor_tail`. `enter_final` (`:615-654`): boss.
- Kit `night` (`kit.json:43-145`): `press_on` (group `explore`, `when: !run.cleared`, confirm when `run.ground > 0`, `clear_ground` + `next_room`); `search`; `head_home` (group `move`, no `when`, check vs `val.home_dc`, success `leave: extracted`). Hooks `run_start`, `damaged`, `knocked_out`, `run_end`.
- `combat_end` (`combat.json:65-105`): lost + `run.boss_fight` → `retreat`; won → `ne_fight_won`, `searches = max(searches, 1)`; boss won → `run.cleared = 1`, `{area}_jackpot`, `find_loot` ×3 tier+1, `find_credits` `run.jackpot * (49 + dice(1, 51)) / 100`, `ledger_final`.
- `boss_away` event (`events.json:334-357`): `search` choice → `ledger_final`, `run.cleared = 1`, 2 searches.
- `spare` (`rules.json:451-470`): 30% tip → boss name when `run.depth + 1 == run.rooms`, else `schedule` an event at `run.depth + 1`.
- `door` event (`events.json:618-677`, Annex pool only): `blow` uses `#explosive`: alarm 4, 3 finds, `run.next_hot = 1`.
- `stranger` (`events.json:363-431`): `give` / `food` checks; success → 3 searches.
- HUD title (`areas.json:182-185`): cases `run.cleared` → `ne_panel_title_cleared`; else `ne_panel_title` (`min(run.depth, run.rooms)`, `run.rooms`).
- Statuses (`rules.json:699-722`): `stats` add to the holder's stats. Enemy stats used in combat: `attack` (to-hit mod, `combat.json:111`), `defense` (`val.defense`), `armor`.
- Sim: bots `careful`/`greedy`/`finisher` pick only listed ids (`sim.json`); `random` presses anything offered. Rows 0–56; `tally` 5 vars; `expect.offered` list. `tools/matched.py`: every Annex row must be in `PAIRS` or `EXCLUDED`; gate +3.0 pp.
- Sim pin precedent: `memory.ne_sim_set_piece`, read by content, reset in `run_end` (`kit.json:254-256`).
- Localization: `en.csv` / `jp.csv` / `zh.csv`, 971 lines each (941 keys + `#` comment lines), same key on the same line; LF, no BOM, final newline.

### How depth-keyed pieces behave after a reroute (checked at planning)

| Piece | Reads | After taking a passage |
|---|---|---|
| Map-card rooms (`schedule intel rooms`, `kit.json:160`) and city cards (`:169-172`) | depths 1..rooms−1, fixed at run start | Kept (EF keeps the schedule). A card due at a depth not yet reached fires on the branch floor of that depth: `enter_floor` checks `scheduled(run.depth)`. Card promise holds. |
| Spare's tip / stranger `hear_out` | `run.depth + 1 == run.rooms` → boss name; else schedule at depth+1 | Correct: `run.rooms` is the new total, so the boss tip comes only on the true last floor and names `role.boss` as recast (the boss actually waiting); room tips schedule onto branch floors. A boss tip heard before taking the passage names the night's boss and goes stale with the route. |
| Boss rumour card (`intel boss`, roles `rumored` / `boss`, `run.rumor_wrong`) | cast at run start | Night's boss kept (30% / empty pool): card and `ne_rumor_wrong` behave as on any night. Side-passage boss (70%): the card's boss is never met — the card spoke of the known route, which the player left; `ne_rumor_wrong` is suppressed and `ne_branch_boss_unknown` is said instead when a card was held. |
| `press_on` label `ne_action_final` | `run.depth + 1 == run.rooms` | Still correct; shows only on the last branch floor (the one deliberate reveal of the hidden length). |
| Sump `set_at` | layout time only | A set-piece slot still ahead is discarded with the rest; one already entered stays history. A branched Sump night taken before `set_at` has no set piece. `sump_ledge`'s `run.depth < run.floors` only runs on original floors. |
| `val.haul` `max(0, run.depth - 1) * 25` | depth | Keeps growing: depth 7 → 150 (credits ×2.5, tier bump certain, capped `ne_tier2`). This is the main "deeper pays more". |
| Encounter `when: run.depth >= N`, rival `run.depth >= 3`, search body `run.depth >= 2` | depth | All unlocked on branch floors: hardest pairs, Kade possible. |
| `next_hot`, `next_quiet`, `next_mod`, `free_searches`, `late` | carry-overs | Land on the first branch floor (a plain `floor`). A blown door's crowd follows you in. |
| `intel_max`, map cards | map time | Unaffected. |
| Bots' `run.depth + 1 == run.rooms`, `run.depth == run.rooms` | sim | Still mean "next is the boss" / "in the boss room". |

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | shared values/effects/statuses | `val.branch_open`; effects `branch_offer`, `branch_out`; `enter_room`, `enter_floor`, `enter_final`, `floor_tail`, `spare`; status `cornered` |
| `ExpeditionFramework/kit.json` | kit `night` | action `side_passage`; `head_home.when`; search offer; `appeared` hook; pin reset |
| `ExpeditionFramework/areas.json` | areas | `"branch": 1` in the three areas' `vars`; empty `branch_bosses` pools; HUD title case |
| `ExpeditionFramework/combat.json` | `combat_end` | fight-won offer, branched searches, jackpot, `branch_out` |
| `ExpeditionFramework/events.json` | events | `door.blow`, `stranger.give`/`food`, `boss_away.search` |
| `Localization/en.csv`, `jp.csv`, `zh.csv` | text | 19 keys each, appended |
| `sim.json` | ef-sim | bot `delver`, rows 57–59, tally `branched`, offered `side_passage` |
| `tools/matched.py` | matched check | `EXCLUDED = {58: ...}` |
| `docs/side-passages.md` (new), `docs/README.md`, `rules.md`, `testing.md`, `balance.md`, `extending.md`, `set-pieces.md` | docs | see Step 5 |

### Dependencies

- **Requires:** 2611290001-reroute-effect-plan.md executed and closed — the Expedition Framework base branch must contain the `reroute` effect. All ef-sim commands below run from that checkout (`<ef-root>`).
- **Blocks:** 2611290020-branch-bosses-plan.md (side-passage boss content).

### Constraints

- Design settled with the user (items 1–6 of the request); not reopened here.
- Loot tiers cap at `ne_tier2`: rewards come from searches / credits / jackpot, not a higher tier.
- Other packs extend `night_area` (`docs/extending.md`): must not need new `{area}_*` keys → branches are opt-in per area through the area var `branch`.
- Sim-only pins follow the `ne_sim_set_piece` pattern (memory read by content, reset in `run_end`).
- CSVs stay line-parallel across the three languages.
- Source Hygiene (projex SKILL): JSONC comments state what the content does and why; no projex IDs / plan labels.

### Assumptions (verify early in execution; lint/run decide)

- A1 — `status` accepts `"to": "self"` (as `bind`/`say` use `self`); the kit-level `appeared` hook runs with the enemy as `self` (`Emit("appeared", e, Hero)`).
- A2 — `&&` / `||` in expressions stop early, so `dice()` behind a failed guard draws nothing (EF `docs/testing.md` states it for bot `when`; same expression engine).
- A3 — `{area}_…` text keys resolve in `say` as the existing `{area}_intro` does.
- A4 — A `confirm` without `when` always asks (verified in EF: `i.Confirm.When == null ||` in `ExpeditionRun.cs:988`); sim bots pass confirms (as `press_on` with ground items already does).
- A5 — Lint accepts `run.branch` read in areas that never set it (reads 0), and a `memory.ne_sim_branch` that content only ever writes 0 to.
- A6 — CSV text with commas needs no quoting in these files (existing event lines such as `ne_event_door_intro` are unquoted); follow the neighbouring lines' convention exactly if the loader says otherwise.
- A7 — On base, `ef-sim run <ne-root>` and `tools/matched.py` pass (baseline for C8).

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** every sim row's dice stream moves (new dice in search success, fight won, spare tip, stranger success) → digests and the balance table shift by noise; `random` rows also take passages sometimes.
- **Downstream:** players (new action, new texts); extension packs (unaffected unless they set `branch` and add the three `{area}_branch_*` keys); release must ship after an Expedition Framework build that has `reroute`, or the pack fails to load.

---

## Implementation

### Overview

Run vars: `run.branch` (area var, 1 = this area has side passages) | `run.branch_offer` (offer up, this room) | `run.branched` | `run.branch_len` (hidden floors rolled on taking) | `run.at_final` (in the boss room) | `run.branch_new_boss` (the passage ends at a side-passage boss, not the night's). Role `branch_boss` (the pick; copied onto `boss`). Sim pin: `memory.ne_sim_branch`.

Order: texts first (so each later step can lint without missing keys), then rules → kit/areas → combat/events → sim/docs.

Branch shape (Decision D1): `max(2, run.floors - run.depth) + dice(1, 2)` plain floors, then the area's own `final` room. Always 1–2 floors longer than what was left, never fewer than 3.

Who waits there (Decision D1, revised): picked when the passage is taken. `dice(1, 100) <= 70` → `cast` role `branch_boss` from the area pool `branch_bosses`; if that cast found someone, `cast` `boss` from role `branch_boss` (the same recast `run_start` does from `rumored`, `kit.json:152`) and set `run.branch_new_boss`. Otherwise role `boss` is left alone: the night's own boss, pushed further down. An empty pool casts nobody (Expedition Framework `cast`: no candidate → role cleared), so until 2611290020-branch-bosses-plan.md fills the pools every passage ends at the night's boss. `enter_final`, `boss_appears`, `ledger_boss`, tips and the jackpot all read role `boss`, so they follow the recast without change.

### Step 1: Texts

Do-Projex: Encouraged

**Objective:** 19 keys × 3 languages, appended in the same order to each file (keeps the files line-parallel).
**Confidence:** High
**Depends on:** None

**Files:** `Localization/en.csv`, `Localization/jp.csv`, `Localization/zh.csv`

**Changes:** append, in this order (after the current last line; keep each file's line-ending and final-newline convention):

`en.csv`
```
ne_action_branch,Take the side passage
ne_action_branch_info,No pulling out until the last room is dealt with
ne_confirm_branch,There's no coming back this way and no pulling out until it's finished. Go through?
ne_confirm_branch_ground,There's no coming back this way and {0} item(s) stay on the floor. Go through?
ne_confirm_branch_yes,Go through
ne_confirm_branch_no,Stay here
ne_panel_title_branched,{0} ({1}/?)
ne_room_header_branched,ROOM {0} OF ?
ne_status_cornered,CORNERED
ne_sump_branch_offer,You notice a side culvert with its sluice gate hanging half-raised. The current beyond pulls hard—deeper in and not the way anyone goes.
ne_sump_branch_take,You duck under. The gate drops behind you with a clang that carries for miles and the water starts climbing the steps you came down. No going back that way.
ne_sump_branch_out,With the back room quiet you find the winch for the outflow gate. It grinds open on a tunnel that climbs toward the street.
ne_annex_branch_offer,A service bulkhead you hadn't noticed stands ajar with its status light blinking amber. The wing behind it isn't on any floor plan you've seen.
ne_annex_branch_take,You step through. A calm recorded voice says LOCKDOWN and every bulkhead behind you slams and seals in sequence. The only way out is through.
ne_annex_branch_out,The lockdown board by the door goes green. Somewhere behind you the bulkheads unseal one by one.
ne_foundry_branch_offer,Off to one side a casting gallery runs into the heat with its warning lamps still turning. Nobody has worked this line in years—nobody you'd want to meet.
ne_foundry_branch_take,You're a dozen steps in when a ladle tips somewhere above. The pour fills the corridor behind you: white then orange then a wall. The only way is on.
ne_foundry_branch_out,A freight lift waits behind the last room with its call button still lit. It goes up.
ne_branch_boss_unknown,Whatever the street told you about this place, it wasn't about this.
```

`jp.csv`
```
ne_action_branch,脇道へ入る
ne_action_branch_info,最奥を片付けるまで引き返せない
ne_confirm_branch,この先へ入れば戻る道は断たれ、片が付くまで引き返せない。それでも進むか？
ne_confirm_branch_ground,この先へ入れば戻る道は断たれ、床の {0} 個の品物も置き去りになる。それでも進むか？
ne_confirm_branch_yes,進む
ne_confirm_branch_no,ここに留まる
ne_panel_title_branched,{0} ({1}/?)
ne_room_header_branched,部屋 {0} / ?
ne_status_cornered,背水
ne_sump_branch_offer,脇の暗渠に気づいた。水門が半分上がったまま引っかかっている。奥の流れは強く、普通なら誰も通らない道だ。
ne_sump_branch_take,水門をくぐった途端、背後で門が落ち、轟音が坑道じゅうに響いた。降りてきた階段を水が這い上がってくる。もう戻れない。
ne_sump_branch_out,最奥が静まり返ると、排水門の巻き上げ機が見つかった。軋みながら門が開き、その先は地上へ上る坑道だ。
ne_annex_branch_offer,見落としていた整備用の隔壁が半開きになっている。状態ランプは橙色に点滅中だ。その奥の棟は、どの見取り図にも載っていない。
ne_annex_branch_take,足を踏み入れた瞬間、落ち着いた録音音声が「ロックダウン」と告げた。背後の隔壁が次々と閉まり、封鎖されていく。出口は進んだ先にしかない。
ne_annex_branch_out,扉の脇の封鎖パネルが緑に変わった。背後のどこかで、隔壁がひとつずつ解除されていく。
ne_foundry_branch_offer,脇へ延びる鋳込み場の通路が熱気の奥へ続いている。警告灯はまだ回っている。この列ではもう何年も誰も働いていない。少なくとも、出くわしたい相手は。
ne_foundry_branch_take,十歩ほど進んだところで、頭上のどこかで取鍋が傾いた。流れ出た湯が背後の通路を埋め、白から橙へ、そして壁になった。進むしかない。
ne_foundry_branch_out,最後の部屋の裏で貨物リフトが待っていた。呼び出しボタンはまだ光っている。行き先は上だ。
ne_branch_boss_unknown,街で聞いた噂は、この先のことなど何ひとつ語っていなかった。
```

`zh.csv`
```
ne_action_branch,走岔道
ne_action_branch_info,不解决最深处就无法撤离
ne_confirm_branch,一旦进去，回头路就断了，不到了结无法撤离。确定要进去吗？
ne_confirm_branch_ground,一旦进去，回头路就断了，地上的 {0} 件物品也只能丢下。确定要进去吗？
ne_confirm_branch_yes,进去
ne_confirm_branch_no,留在原地
ne_panel_title_branched,{0} ({1}/?)
ne_room_header_branched,第 {0} / ? 个房间
ne_status_cornered,困兽
ne_sump_branch_offer,你注意到旁边有条暗渠，闸门半吊在上方。里头水流很急，通往更深处，平常没人走这条路。
ne_sump_branch_take,你弯腰钻了过去。闸门在身后轰然落下，响声传遍整条坑道，水开始漫上你刚走下来的台阶。回不去了。
ne_sump_branch_out,最深处安静下来后，你找到了排水闸的绞盘。闸门嘎吱着打开，后面是一条通往街面的上行坑道。
ne_annex_branch_offer,一道你先前没留意的检修隔离门半掩着，状态灯闪着琥珀色。门后的那片区域，你见过的任何平面图上都没有。
ne_annex_branch_take,你刚跨进去，一个平静的录音便播报：封锁程序启动。身后的隔离门一道接一道砸下、锁死。唯一的出路只能往前闯。
ne_annex_branch_out,门边的封锁面板转成了绿色。身后某处，隔离门正一道接一道地解锁。
ne_foundry_branch_offer,一旁有条浇铸廊道伸进热浪深处，警示灯还在转。这条线已经多年没人干活了，至少没有你想碰见的人。
ne_foundry_branch_take,你才走出十来步，头顶某处的钢水包就倾了下来。铁水灌满了身后的走廊，由白转橙，最后凝成一堵墙。只能往前走。
ne_foundry_branch_out,最后一间屋子后面停着一部货运升降机，呼叫按钮还亮着。它是往上走的。
ne_branch_boss_unknown,街上那些传闻，说的都不是这里的事。
```

**Rationale:** Lore per area as agreed: Annex — lockdown seals the bulkheads (Lockdown Unit / keycard bulkhead lore); Sump — sluice gate drops, water rises; Foundry — a pour fills the corridor. Offer lines are source-neutral (they follow a search, a tip, a blast or a fight alike). `_out` lines explain why Pull out returns. Appending avoids renumbering 971 parallel lines.

**Verification:** V1.

**If this fails:** remove the appended lines.

---

### Step 2: `rules.json` — offer plumbing, headers, status

Verify-Projex: Encouraged

**Objective:** Shared pieces every source and the action use.
**Confidence:** Medium (A1, A2, A5)
**Depends on:** Step 1

**Files:** `ExpeditionFramework/rules.json`

**Changes:**

1. `values` — add after `home_dc`:
```jsonc
// A side passage can be offered: the area has them (run.branch), none was taken tonight, the boss room is neither
// cleared nor the room you are in. The boss room is ruled out because after a lost boss fight the retreat puts that
// room ahead again, and a reroute from there would lay a second boss room over the one you are standing in.
"branch_open": "run.branch && !run.branched && !run.cleared && !run.at_final",
```

2. `effects` — add after `floor_tail`:
```jsonc
// Puts the side passage up for this room. percent 100 draws no die; a lower one draws only when a passage can be
// offered at all, so an area without side passages and a night already branched roll exactly as before.
"branch_offer": { "params": { "percent": 100 }, "do": [
  { "if": { "when": "val.branch_open && !run.branch_offer && (arg.percent >= 100 || dice(1, 100) <= arg.percent)", "then": [
    { "set": { "var": "run.branch_offer", "value": 1 } },
    { "say": { "text": "{area}_branch_offer", "tone": "hint" } }
  ] } }
] },
// The boss room is dealt with on a branched night: the way home opens again (head_home, kit.json).
"branch_out": [
  { "if": { "when": "run.branched", "then": [ { "say": { "text": "{area}_branch_out", "tone": "good" } } ] } }
],
```

3. `enter_room`:
```jsonc
// Before:
{ "set": { "var": "run.claimant", "value": 0 } },
{ "say": { "text": "ne_room_header", "args": ["run.depth", "run.rooms"], "tone": "heading" } },

// After:
{ "set": { "var": "run.claimant", "value": 0 } },
// A side passage is offered for one room: walking on without taking it leaves it behind.
{ "set": { "var": "run.branch_offer", "value": 0 } },
// Past a side passage nobody knows how far it goes, so the header counts rooms without a total.
{ "say": { "cases": [
  { "when": "run.branched", "text": "ne_room_header_branched", "args": ["run.depth"] },
  { "text": "ne_room_header", "args": ["run.depth", "run.rooms"] }
], "tone": "heading" } },
```

4. `enter_floor` — after `{ "enter_room": {} }`:
```jsonc
// memory.ne_sim_branch is for ef-sim only and is 0 in play: 1 offers the side passage in the first room of every
// night (the pinned rows at the end of sim.json). run_end (kit.json) writes it back to 0.
{ "if": { "when": "memory.ne_sim_branch && run.depth == 1", "then": [ { "branch_offer": {} } ] } },
```

5. `enter_final` — after `{ "enter_room": {} }`: `{ "set": { "var": "run.at_final", "value": 1 } },`

6. `floor_tail` — append a second entry:
```jsonc
// Past a side passage nobody has picked the rooms over: a room that has anything to search has one search more.
{ "if": { "when": [ "run.branched", "run.searches > 0", { "not": { "scene": "combat" } } ], "then": [
  { "add": { "var": "run.searches", "value": 1 } }
] } }
```

7. `spare` — tip `cond`, new first case:
```jsonc
// Before:
{ "cond": [
  { "when": "run.depth + 1 == run.rooms", "do": [ ...boss tip... ] },

// After:
{ "cond": [
  // Four tips in ten are about a way in nobody uses, while one can be offered; the rest are as before.
  { "when": "val.branch_open && !run.branch_offer && dice(1, 100) <= 40", "do": [ { "branch_offer": {} } ] },
  { "when": "run.depth + 1 == run.rooms", "do": [ ...boss tip... ] },
```

8. `statuses` — add:
```jsonc
// Everyone met past a side passage is sealed in with you and fights like it (the appeared hook, kit.json).
"cornered": { "name": "ne_status_cornered", "stats": { "attack": 1, "defense": 1 } },
```

9. `boss_appears`:
```jsonc
// Before:
{ "if": { "when": "run.rumor_wrong", "then": [ { "say": { "text": "ne_rumor_wrong", "args": ["role.rumored.name"], "tone": "bad" } } ] } },

// After:
// A side-passage boss is nobody the street spoke of. The rumour was about the known way in, which you left, so it
// is neither wrong nor right here: the "rumour was wrong" line stays for nights on the known route, and a night
// that set out with a boss card says instead that this is not who the card meant.
{ "if": { "when": "run.rumor_wrong && !run.branch_new_boss", "then": [ { "say": { "text": "ne_rumor_wrong", "args": ["role.rumored.name"], "tone": "bad" } } ] } },
{ "if": { "when": "run.branch_new_boss && intel(boss) > 0", "then": [ { "say": { "text": "ne_branch_boss_unknown", "tone": "hint" } } ] } },
```

**Rationale:** One effect owns eligibility and the line, so sources stay one-liners and cannot disagree. Dice sit behind `val.branch_open` so non-branch areas (extension packs) keep their streams. `+1/+1` is the smallest step both stats have; `hp` is not buffed (a status cannot raise `max_hp`, set when the enemy is made).

**Verification:** V2 (lint), then V4 after Step 4.

**If this fails:** A1 → use the `to` value lint accepts for the hook's subject. A2 false → nest the dice in an inner `if` under the eligibility `if`. A5 lint warning on `memory.ne_sim_branch` before Step 3 adds its write: expected until Step 3.

---

### Step 3: `kit.json` + `areas.json` — the action, no escape, the buff, HUD

Verify-Projex: Encouraged

**Objective:** Player-facing action and sealed-in rules.
**Confidence:** Medium (A1, A4; depends on EF `reroute`)
**Depends on:** Steps 1, 2; 2611290001-reroute-effect-plan.md closed

**Files:** `ExpeditionFramework/kit.json`, `ExpeditionFramework/areas.json`

**Changes (`kit.json`, kit `night`):**

1. New interaction directly after `press_on`:
```jsonc
// The side passage, while one is offered in this room (branch_offer, rules.json). Taking it seals the way back
// until the boss room is dealt with (head_home below) and replaces the floors ahead with a longer stretch nobody
// has mapped: always one or two floors more than were left, never fewer than three, then a boss room. Seven times
// in ten whoever waits there is one of the area's side-passage bosses (pools.branch_bosses, areas.json), whom no
// map card or customer ever names; otherwise, and always in an area whose pool is empty, it is the night's own boss,
// further down than the street said. The pick is cast onto the boss role, which is all the boss room, the tips and
// the ledger read. Map-card rooms keep their depths and turn up on the new floors. The length is rolled here and never shown (the HUD and the room
// header count without a total while run.branched).
{
  "id": "side_passage",
  "label": "ne_action_branch",
  "info": [
    { "text": "ne_action_branch_info", "tone": "bad" },
    { "when": "run.ground > 0", "text": "ne_action_press_leave_info", "args": [ "run.ground" ], "tone": "bad" }
  ],
  "group": "explore",
  "when": "run.branch_offer && !run.branched && !run.cleared",
  "confirm": {
    "text": { "cases": [
      { "when": "run.ground > 0", "text": "ne_confirm_branch_ground", "args": ["run.ground"] },
      { "text": "ne_confirm_branch" }
    ] },
    "yes": "ne_confirm_branch_yes",
    "no": "ne_confirm_branch_no"
  },
  "do": [
    { "clear_ground": {} },
    { "if": { "when": "run.cleared_ground > 0", "then": [ { "say": { "text": "ne_left_behind", "args": ["run.cleared_ground"] } } ] } },
    { "say": { "text": "{area}_branch_take", "tone": "bad" } },
    { "set": { "var": "run.branch_offer", "value": 0 } },
    { "set": { "var": "run.branched", "value": 1 } },
    { "set": { "var": "run.branch_len", "value": "max(2, run.floors - run.depth) + dice(1, 2)" } },
    { "if": { "when": "dice(1, 100) <= 70", "then": [
      { "cast": { "as": "branch_boss", "pool": "branch_bosses" } },
      { "if": { "when": "role.branch_boss.max_hp > 0", "then": [
        { "cast": { "as": "boss", "role": "branch_boss" } },
        { "set": { "var": "run.branch_new_boss", "value": 1 } }
      ] } }
    ] } },
    { "reroute": { "layout": [
      { "room": "floor", "count": "run.branch_len", "unique": false },
      { "room": "final" }
    ] } },
    { "next_room": {} }
  ]
},
```

2. `head_home` — add after `"group": "move",`:
```jsonc
// No way home from past a side passage until the boss room is dealt with. A knock-out still ends the night, and a
// lost boss fight still backs out of the room (combat_end): neither goes through here.
"when": "!run.branched || run.cleared",
```

3. `search` check `success` — append as last entry: `{ "branch_offer": { "percent": 5 } }`

4. `on` — new hook (beside `damaged`):
```jsonc
// Past a side passage everyone you meet is sealed in too (the cornered status, rules.json).
"appeared": [
  { "if": { "when": "run.branched", "then": [ { "status": { "to": "self", "id": "cornered" } } ] } }
],
```

5. `run_end` — after the `memory.ne_sim_set_piece` reset, same pattern:
```jsonc
// memory.ne_sim_branch pins a side passage offer for ef-sim (enter_floor, rules.json) and is 0 in play; this is its only write.
{ "set": { "var": "memory.ne_sim_branch", "value": 0 } }
```

**Changes (`areas.json`):**

6. `vars` of `ne_sump`, `ne_annex`, `ne_foundry`: add `"branch": 1`. Template `night_area` gets none (an area extending it has no side passages unless it sets `branch` and adds its three `{area}_branch_*` texts).

6b. `pools` of `ne_sump`, `ne_annex`, `ne_foundry`: add `"branch_bosses": []` with a comment: who can wait at the end of a side passage in place of the night's boss (the `side_passage` action, `kit.json`); empty means always the night's boss. Not read by any intel slot, so its members get no map card.

7. HUD title:
```jsonc
// Before:
{ "when": "run.cleared", "text": "ne_panel_title_cleared", "args": [ { "text": "{area}_title" } ] },
{ "text": "ne_panel_title", ... }

// After:
{ "when": "run.cleared", "text": "ne_panel_title_cleared", "args": [ { "text": "{area}_title" } ] },
{ "when": "run.branched", "text": "ne_panel_title_branched", "args": [ { "text": "{area}_title" }, "run.depth" ] },
{ "text": "ne_panel_title", ... }
```

8. Sump layout comment (`areas.json:251-253`): add one sentence — a side passage taken before the set-piece floor replaces it with the rest of the way, so that night has none.

**Rationale:** Group `explore`, right under Push deeper: it is the alternative to pressing on, and offer + take + press sit together (Decisions D4). Confirm always: the one irreversible button in the pack. `branch_len` uses `run.floors - run.depth` (floors left before the boss) so the passage is always the longer way.

**Verification:** V2, V3; V4–V6 after Step 5.

**If this fails:** `reroute` unknown → EF dependency not on `<ef-root>`; stop (Blocked), do not fake with `schedule`.

---

### Step 4: `combat.json` + `events.json` — sources and rewards

**Objective:** Remaining offer sources; branched rewards; the way out.
**Confidence:** High
**Depends on:** Step 2

**Files:** `ExpeditionFramework/combat.json`, `ExpeditionFramework/events.json`

**Changes (`combat.json`, `combat_end`, won branch):**

```jsonc
// Before:
{ "say": { "text": "ne_fight_won", "variants": 3, "tone": "good" } },
{ "set": { "var": "run.searches", "value": "max(run.searches, 1)" } },
{ "if": { "when": "run.boss_fight", "then": [
  ...
  { "find_loot": { "count": 3, "tier": "run.loot_tier + 1", "deeper": 0 } },
  // The jackpot rolls 50% to 100% ... never more than areas.json states. ...
  { "find_credits": { "amount": "run.jackpot * (49 + dice(1, 51)) / 100", "deeper": 0 } },
  { "ledger_final": {} }
] } },

// After:
{ "say": { "text": "ne_fight_won", "variants": 3, "tone": "good" } },
// Past a side passage a won fight leaves two searches, not one.
{ "set": { "var": "run.searches", "value": "max(run.searches, run.branched ? 2 : 1)" } },
// Whoever you beat was standing in front of something: now and then, a way in nobody uses. Not after the boss.
{ "if": { "when": "!run.boss_fight", "then": [ { "branch_offer": { "percent": 6 } } ] } },
{ "if": { "when": "run.boss_fight", "then": [
  ...
  { "find_loot": { "count": "run.branched ? 4 : 3", "tier": "run.loot_tier + 1", "deeper": 0 } },
  // (existing comment, amended:) ... never more than areas.json states, except past a side passage, where the boss
  // room pays half again: 75% to 150% of the figure.
  { "find_credits": { "amount": "run.jackpot * (49 + dice(1, 51)) / 100 * (run.branched ? 3 : 2) / 2", "deeper": 0 } },
  { "ledger_final": {} },
  { "branch_out": {} }
] } },
```

Place the `branch_offer` line so the existing dice of the block (`ne_fight_won` variants) still draw first.

**Changes (`events.json`):**

- `door` → `blow` `do`: append `{ "branch_offer": {} }` after the `run.next_hot` set (the blast opens more than the door; no die).
- `stranger` → `give` and `food` check `success`: append `{ "branch_offer": { "percent": 35 } }`.
- `boss_away` → `search` `do`: `{ "set": { "var": "run.searches", "value": "run.branched ? 3 : 2" } }` and append `{ "branch_out": {} }`.

**Rationale:** Sources named in the agreed design; each is one line through `branch_offer`. Jackpot integer math: `/ 100` before `* 3 / 2` keeps the unbranched result identical to today (`* 2 / 2`).

**Verification:** V2, V4.

**If this fails:** revert the two files; Steps 1–3 still lint (search + spare sources remain).

---

### Step 5: Sim, matched check, docs, re-measure

**Objective:** Passages exercised every sim run; docs and balance numbers true.
**Confidence:** Medium (balance numbers and the KO gate are measured, not known)
**Depends on:** Steps 1–4

**Files:** `sim.json`, `tools/matched.py`, `docs/*.md`

**Changes (`sim.json`):**

1. `bots` — add `delver`: a copy of `greedy` with one rule inserted before the `{ "pick": ["search"] }` rule: `{ "pick": ["side_passage"] }`.
2. `runs` — append (indices 57, 58, 59):
```json
{ "area": "ne_sump", "kit": "smg", "bot": "delver", "runs": 2000, "seed": 2031, "memory": { "start": { "ne_sim_branch": 1 } } },
{ "area": "ne_annex", "kit": "smg-5med", "bot": "delver", "runs": 2000, "seed": 2032, "memory": { "start": { "ne_sim_branch": 1 } } },
{ "area": "ne_foundry", "kit": "smg-5med", "bot": "delver", "runs": 2000, "seed": 2033, "memory": { "start": { "ne_sim_branch": 1 } } }
```
3. `tally`: append `"branched"`, `"branch_new_boss"`.
4. `expect.offered`: append `"side_passage"`.

**Changes (`tools/matched.py`):** `EXCLUDED = {58: "pinned side passage night (memory.ne_sim_branch): a coverage row, not a balance row"}`; fix the trailing comment on that line accordingly.

**Changes (docs):**

- `docs/side-passages.md` (new; spoiler note like `set-pieces.md`): what raises an offer and how often (table of the five sources); one room only; what taking it does (sealed until the boss room is dealt with; length hidden: 1–2 floors more than were left, at least 3; same boss); who waits at the end (70% a side-passage boss when the area has one, else the night's own; what a boss rumour means then); what changes inside (`cornered` +1/+1, searches, haul keeps growing with depth, jackpot ×1.5 and a fourth find); what carries over (map-card rooms keep their depth, tips, blown-door crowd, Sump set piece lost if not yet reached); per-area lore one-liners; `ef-sim` pin.
- `docs/README.md`: index row for the new page.
- `docs/rules.md` § Setting out and coming home: Heading home — not offered past a side passage until the boss room is dealt with; Boss jackpot — 75%–150% and four finds past a side passage.
- `docs/set-pieces.md` § Precedence: a side passage taken before the set-piece floor drops it.
- `docs/extending.md` § extending `night_area`: optional `branch: 1` var + `{area}_branch_offer`, `{area}_branch_take`, `{area}_branch_out`.
- `docs/testing.md`: rows table gains `57–59` / seeds `2031–2033` (pinned side passages, `delver`); tally "seven" variables incl. `branched`, `branch_new_boss`; note on `memory.ne_sim_branch`; `matched.py` `EXCLUDED` row 58.
- `docs/balance.md`: re-run at `--runs 4000` (commands in `docs/testing.md`) and replace every number that moved (both tables, the knife sentence, the gap sentence); add one line with rows 57–59's KO / clear as "side passage, pushing".

**Rationale:** Named bots never press an unlisted id, so baseline rows change only by dice noise and stay a like-for-like balance table; `delver` + pin gives full-rate coverage (set-piece precedent). `EXCLUDED` exists in `matched.py` for exactly this. Row 59 needs no pair entry (only Annex rows must be covered).

**Verification:** V3–V8.

**If this fails:** KO gate < +3.0 pp → do not tune the gate or pair list; report measured gap and stop for the user (balance call). Pinned rows < 85% branched → inspect what blocks the action in room 1 (scene, confirm) before lowering the bar.

---

## Verification Plan

`<ef-root>` = Expedition Framework checkout containing `reroute` (its base branch after 2611290001-reroute-effect-plan.md closes). `<work-root>` = this plan's worktree. Build once: `dotnet build -c Release <ef-root>/tools/EfSim`. PowerShell.

### Deterministic Suite

`\|` inside a table cell is a markdown-escaped `|`: type a plain `|` in the shell.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C7, Step 1 | `python -c "import io,sys;k=[[l.split(',',1)[0] for l in io.open(f'<work-root>/Localization/{n}.csv',encoding='utf-8-sig').read().splitlines() if l.strip() and not l.startswith('#')] for n in('en','jp','zh')];new=[x for x in k[0] if 'branch' in x or x=='ne_status_cornered'];print(len(k[0]),len(new));sys.exit(0 if k[0]==k[1]==k[2] and len(new)==19 else 1)"` | prints `960 19`, exit 0 (941 keys at planning + 19; `#` comment lines ignored; the first number moves if other work added keys) | missing / misordered key in a language |
| V2 | Steps 2–4 | `dotnet run -c Release --no-build --project <ef-root>/tools/EfSim -- lint <work-root>` | exit 0, no problems (after Step 3: no warning naming `branch`) | bad effect args, unknown refs, missing `reroute` |
| V3 | C3, dependency | `Select-String -Path <ef-root>/src/Core/Builtins.cs -Pattern 'r.Effects\["reroute"\]' -Quiet` | `True` | EF dependency not present |
| V4 | C1–C6, C8 | `dotnet run -c Release --no-build --project <ef-root>/tools/EfSim -- run <work-root> --runs 2000 --digest --tally \| Set-Content -Encoding utf8 <scratch>/run.txt; $LASTEXITCODE` | `0` (no `FAIL`, no missing text, every `expect.offered` id offered incl. `side_passage`) | runtime errors, unreachable action, missing keys |
| V5 | C8 (passage actually taken) | `python -c "import io,sys;L=io.open('<scratch>/run.txt',encoding='utf-8-sig').read().splitlines();i=L.index('tally: mean of run.NAME at run end');n=L[i+1].split()[5:];v=[float(l.split()[-len(n):][n.index('branched')]) for l in L[i+2:] if l.split() and l.split()[0] in('runs[57]','runs[58]','runs[59]')];print(v);sys.exit(0 if len(v)==3 and min(v)>=0.85 else 1)"` | three values ≥ 0.85, exit 0 | offer/take/reroute chain broken in an area |
| V6 | C8 (gate) | `python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/run.txt; $LASTEXITCODE` | `0`, output line `gate: ... PASS`, `excluded Annex rows: 1` | balance gate broken; row 58 unpaired |
| V7 | C8 (bot rule used) | `Select-String -Path <scratch>/run.txt -Pattern 'WARN.*delver'` | no output | `delver`'s `side_passage` rule never picked |
| V8 | C9 | `Test-Path <work-root>/docs/side-passages.md; (Select-String -Path <work-root>/docs/README.md,<work-root>/docs/rules.md,<work-root>/docs/testing.md,<work-root>/docs/extending.md,<work-root>/docs/set-pieces.md,<work-root>/docs/balance.md -Pattern 'side passage' -List).Count` | `True`, `6` | a doc left out |
| V9 | C4, C5 (static) | `Select-String -Path <work-root>/ExpeditionFramework/kit.json -Pattern '"when": "!run.branched \|\| run.cleared"' -SimpleMatch -Quiet; Select-String -Path <work-root>/ExpeditionFramework/areas.json,<work-root>/ExpeditionFramework/rules.json -Pattern 'ne_panel_title_branched\|ne_room_header_branched' -List \| Measure-Object \| % Count` | `True`, `2` | escape gate or "N / ?" texts not wired |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| In-game night (by the user, after an EF build with `reroute` is installed): take a passage in each area; HUD shows "N/?"; Pull out gone, back after the boss room; knock-out and fled-boss retreat behave | C3–C5 | UI and feel; plan must not launch the game or touch `Mods/` |
| Lore lines read right in en / jp / zh | C7 | prose quality |
| Offer rates and branched rewards feel right (`balance.md` rows 57–59 vs baseline) | C1, C6 | tuning judgment |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V2, V4 | sources lint; `side_passage` offered in sim |
| C2 | V2 + judgment (in-game) | `enter_room` reset present |
| C3 | V3, V4, V5 | pinned rows branch ≥ 85% |
| C4 | V9, V4 (no bot dead-end `FAIL`), judgment | gate present; runs finish |
| C5 | V9, V4 (texts resolve), judgment | keys wired |
| C6 | V2, V4 | `cornered`, searches, jackpot lint and run |
| C7 | V1 | `960 19` |
| C8 | V4, V5, V6, V7 | all pass |
| C9 | V8 | page + 6 mentions |

---

## Rollback Plan

1. Abandon the execution branch (`projex-abandon`) or revert the squash commit.
2. No save data written by this feature persists (`memory.ne_sim_branch` is only ever written 0 in play).

---

## Revision Log

- **2026-11-29:** Branch ending changed from "always the night's boss" to "boss picked on taking the passage: 70% from a per-area `branch_bosses` pool, else the night's boss". Touched: Summary, C3, C7 (19 keys), Out of Scope, depth-keyed table (tips, rumour card), Key Files, Dependencies (Blocks), Overview, Step 1 (`ne_branch_boss_unknown`), Step 2 (`boss_appears`), Step 3 (cast in `side_passage`, empty pools), Step 5 (tally, docs), V1, V5, Decisions D1. Boss content split to 2611290020-branch-bosses-plan.md — trigger: user, on how a branch ends: "I think we may have new bosses, but sometimes use existing bosses."

---

## Notes

### Decisions (made here; D1 and the numbers are the user's to overrule)

- **D1 (superseded 2026-11-29, see Revision Log; kept for the record) — How a branch ends: the original boss, further down.** The reroute's last slot is the area's `final`; the boss cast at run start, its map-card rumour, `run.cleared`, the jackpot, `ledger_final` and the reputation settle all hang off that room and keep working untouched. A branch-own boss + extraction would need new boss content per area, a second clear/jackpot path, and would make a true boss rumour card false on branched nights. Cost of D1: the branch's climax is a boss the player may have been told about; the difference is the road, the buffed boss (`cornered`) and the bigger jackpot. **Flagged for the user.**
- **D1 (current) — A boss picked on taking the passage: usually a side-passage boss, sometimes the night's own.**
  - *Pool shape:* per-area pool `branch_bosses` (enemy ids), separate from `bosses`. Separate because `bosses` feeds the map's boss card and the customer rumours; a side-passage boss in it would be rumoured and would turn up on the known route. The 70/30 split is one die rolled before the pool is read, not weights inside a merged pool, so adding a boss to the pool never changes how often the night's boss is kept.
  - *"Existing" = the night's already-cast boss*, not any area boss. It needs no recast, keeps a held rumour card true, keeps `run.rumor_wrong` meaningful, and reads as "it was further in than the street said". Re-rolling among all three area bosses would add nothing but more ways for the card to be false.
  - *Recast mid-run:* `cast as branch_boss` from the pool, then `cast as boss` from that role — the run-start idiom (`kit.json:151-152`). Role `rumored` and the old boss entity are simply no longer read. Nothing else holds the boss before the final room (`boss_appears` and `muster role boss` run on entering it).
  - *A now-unmet rumour card:* fine, and said so in play (`ne_branch_boss_unknown`). The card described the known route; the player chose to leave it. The weak-point tool packed for the rumoured boss is the price of that choice; `read_boss` still finds the new one's tell.
  - *Ledger / reputation / jackpot:* unchanged paths. `ledger_boss` names `role.boss`; `ledger_final` is boss-neutral; `run.cleared` still books the area's clear (security in the Annex, upper level in the Foundry — the city knows the place went quiet, not who was in it); `run.rep_rev_boss` reads the recast boss's `rep_rev`, which side-passage bosses do not have, so they never cost revolution standing; the jackpot is the area's figure ×1.5 either way, drops come from whoever was fought.
  - *Content:* three bosses, one per area, in 2611290020-branch-bosses-plan.md. Split out because it is a separate creative content set (3 enemies, 39 texts × 3 languages) that would take this plan past 5 steps, and because it verifies better second: with the passages in place the pinned sim rows run every boss key the moment the pools are filled. Until then this plan is complete on its own (empty pools → night's boss).
- **D2 — Length: `max(2, floors − depth) + 1d2`, hidden.** Always the longer way; min 3 floors. Sump 3–5, Annex/Foundry 3–6 extra floors depending on when taken.
- **D3 — Rates (first guess, tune from rows 57–59 and play):** search 5% | fight won 6% | spare tip 40% of tips | stranger success 35% | door blow 100%.
- **D4 — Action sits in group `explore`, directly under Push deeper.** The request said "move group, beside Push deeper"; Push deeper is in `explore` (`kit.json:51`), Pull out in `move`. Chose adjacency. One word to change if `move` is wanted.
- **D5 — Opt-in per area (`branch` var).** Keeps packs that extend `night_area` loading without new required keys.
- **D6 — Reuse `floor` and `final`; no branch-only rooms.** Difference comes from depth (haul, encounter gates), `cornered`, extra searches. Content can grow later.
- **D7 — Texts in all three languages now** (pack practice: `en`/`jp`/`zh` line-parallel; ef-sim only checks `en`, V1 checks parity).

### Risks

- **Release coupling:** this content fails to load on an Expedition Framework without `reroute`. Ship EF first; no version gate exists in the manifest.
- **Balance drift:** all digests move; `balance.md` numbers change by noise; `random` rows also take passages. KO gate could dip under +3.0 pp by noise alone (margin today +4.0) → Step 5 stop rule.
- **Death spiral by design:** sealed in, low health, boss still up → only Push deeper. Accepted in the agreed design (no escape while branched); the confirm text says so.
- **Unbounded haul:** depth up to ~11 → `val.haul` 250 (credits ×3.5 on deep finds). Watch rows 57–59 `credits_found` in the tally; cap `val.haul` only if the numbers say so (not in this plan).
- **A1/A2/A5** resolved by lint/run in Steps 2–3; fallbacks listed there.

### Split Decision

`Split required — cross-repo`: 2611290001-reroute-effect-plan.md (Expedition Framework, first) + this plan; `Split recommended — by slice`: boss content → 2611290020-branch-bosses-plan.md (after this plan). Within this repo: `No split — single scope; 5 tightly coupled steps` (texts, rules, action, sources and sim only verify together).

### Open Questions

- (none blocking; D1 answered by the user and revised; D3 (numbers, now incl. the 70/30 boss split) and D4 (action group) are still recorded decisions the user may overrule before execution)
