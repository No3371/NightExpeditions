# Commissary guard tweaks

> **Status:** Complete
> **Completed:** 2026-11-29
> **Walkthrough:** 2611291436-commissary-guard-tweaks-walkthrough.md
> **Log:** 2611291436-commissary-guard-tweaks-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request (orchestrator piece 2 of 4: weights x10 → **Commissary guard tweaks** → load-aware evasion → per-enemy distance)
> **Related Projex:** 2611290712-commissary-job-area-plan.md | 2611290712-commissary-job-area-walkthrough.md | 2611291004-commissary-job-area-audit.md | 2611291336-weights-x10-plan.md (piece 1, closed) | 2611291403-tight-rooms-plan.md (sits on top of pieces 3–4; not changed by this plan)
> **Worktree:** Yes

---

## Summary

Three changes to the NE Commissary job (`ne_commissary`, from `17c7439`), plus a sim re-run:

1. **Guards from room 2.** The second stockroom (room 2) gets its own guard round: **15% + 5 × alarm** (room 3 stays 25%), and hiding there is **2 easier** (stockroom cover, `sneak_dc − 2`).
2. **Fighting costs extra.** A night with any fight books security **−1.5** / lower level **−3.5** instead of the seen-only cost, with its own night log lines.
3. **Seen cost a bit higher.** Seen (no fight): security **−0.5 → −0.75**, lower level **−2.5 → −3.0**.

Rows 71–73 re-run; `docs/balance.md` gets per-run reputation and credits; new tally counter `commissary_fought`.

**Scope:** NE only (`ExpeditionFramework/areas.json`, `events.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `docs/{commissary,balance,reputation,testing}.md`). No EF change: every construct used (`if`, `value_x100`, `cases` lines in `info` and `night_log`) exists in EF `main` `cf18f42` and lints clean (probe, below).
**Estimated Changes:** 9 files; 2 rooms, 1 event choice, 1 area hook, 3 text keys × 3 languages, 1 tally name, 4 docs.

---

## Objective

### Problem / Gap / Need

User (verbatim): "Comissary guards, I think they can start showing up at 2nd room, but slightly easier to evade" | "Engaging guards should cost reps too; overall rep penalty should be increased a bit".

Current state (`master` `576d1e4`): guards walk only the shop floor (rooms 3–5, `25 + 20 × (depth − 3) + 5 × alarm`); any seen night (fight, caught going home, found) costs a flat −0.5 security / −2.5 lower level. A fight costs the same as being glimpsed and slipping away.

### Success Criteria

- [ ] C1: Room 2 (`commissary_stock`, depth ≥ 2) rolls `commissary_watch` at `15 + 5 × run.alarm` %; room 1 never does; rooms 3–5 unchanged.
- [ ] C2: In a stockroom the hide check's DC is `val.sneak_dc − 2`, and its info line says so (stockroom variant); on the shop floor DC and info are unchanged.
- [ ] C3: Seen without a fight books −0.75 security / −3.0 lower level; a night with `run.fights > 0` books −1.5 / −3.5 with the fight night-log lines. One line per faction either way.
- [ ] C4: New keys in en, ja, zh at the same line numbers, identical placeholders, no ASCII comma or quote in ja/zh.
- [ ] C5: `ef-sim run --runs 4000 --digest --tally`: all checks passed; rows 0–70 table lines and digests byte-identical to base (`matched.py` with refs: 71/71, 71/71, exit 0).
- [ ] C6: `docs/balance.md` § The Commissary job shows the re-run rows 71–72 (cleared, KO, extracted, fights, items, credits, spotted, fought) and per-run security / lower level / credits computed from them.
- [ ] C7: `docs/commissary.md`, `docs/reputation.md`, `docs/testing.md`, and the `areas.json` / `events.json` comments describe the new rule and numbers; no stale `-0.5` / `-2.5` / "shop floor only" claim remains.
- [ ] C8: Gates from the caller's checklist hold: NE lint warnings = base set (31); `rumour_keys.py`, `zoh_members.py` exit 0; NE Release builds (plain, `-p:SelfTests=true`) exit 0; EF untouched.

### Out of Scope

- Load-aware evasion (piece 3) and per-enemy distance (piece 4): they will touch `sneak_dc`, `home_dc`, `flee_dc`, `run.close`. This plan does not edit `rules.json` values, so they plan against an unchanged shared formula.
- `commissary_bolt` odds (already ~85%, see Context), the guard's stats, bribe price, shelf loot, the thief's offer story.
- `2611291403-tight-rooms-plan.md`'s design.
- Lifter/greedy bot rules (unchanged; see Assumptions).

---

## Context

### Current State

- `ExpeditionFramework/areas.json` `rooms.commissary_stock` (rooms 1–2): enter_room, room text, `run.searches = 2`. No guard.
- `rooms.commissary_floor` (rooms 3–5): same, then `cond`: alarm ≥ 6 → seen + muster + standoff; else `dice(1, 100) <= 25 + 20 * (run.depth - 3) + 5 * run.alarm` → `event commissary_watch`.
- `areas.ne_commissary.layout`: `commissary_stock` ×2 then `commissary_floor` ×3, sequential, so `run.depth` = room number.
- `areas.ne_commissary.on.run_end`: `run.commissary_spotted = run.fights > 0 || run.caught || run.commissary_seen`; if spotted → `reputation security value -0.5` + `lower_level value -2.5`, each with a `night_log` line (`ne_commissary_rep_security`, `ne_commissary_rep_lower`, arg `run.$rep`).
- `events.json` `commissary_watch`: `commissary_hide` = d20 + `val.ergo` vs `val.sneak_dc` (success: alarm −2; failure: seen, alarm +2, muster, standoff); `commissary_bolt` = d20 vs `val.home_dc` (success: leave extracted; failure: seen, muster, standoff).
- `rules.json` values: `sneak_dc = 10 + run.alarm / 2 + count_enemies() - 1 + (run.hunted ? 2 : 0)`; before muster `count_enemies()` = 0, so 9 + alarm/2. `ergo` with the sim `smg` (ergonomics 50) = 1 → hide at alarm 0 passes on a natural 8+ (65%). `home_dc = 4 + alarm/2 + heavy_bag` → bolt ~85%.
- Fights arise only from a standoff: `ambush` (player strikes), failed `sneak`, failed `bribe` (`events.json` `standoff`). `run.fights` counts fights entered.
- EF `reputation` effect (`docs/game.md` § The reputation effect): `value` literal (≤ 2 decimals) or whole-number expression; `value_x100` expression in hundredths; `night_log` is a full line, so `cases` works (`Builtins.cs` `c.Line("night_log")`, rendered after `run.$rep` is set).
- Booked outright, outside the ledger's ±1.5 nightly cap; game difficulty multipliers apply after.
- Sim: rows 71 (`lifter`, seed 3001), 72 (`greedy`, 3002), 73 (booking row, `expect.shown 1`). `lifter`: `commissary_hide` on the event; standoff `bribe` > `sneak` > `ambush`; home after room 3 or once seen. `greedy` on the event takes the first choice (`first_except []` → `commissary_hide`); in a standoff it `ambush`es unless hurt/low on shots.

### Game Scale (re-verified, `docs/reputation.md`, `docs/balance.md`, commissary audit)

| Anchor | Value |
|---|---|
| Game perk steps | every 20 points |
| Standing-gated scenes | ±50 |
| Game's own one-off rep changes | −1 to −5 |
| Ledger nightly cap per faction (any NE night) | ±1.5 |
| Annex clear | security +0.5 |
| Loud Annex night | security −0.75 |
| Lower-level trade | ~600 credits per point (game counts it at 0.66) |
| Thief offers only while | lower level ≥ 0 |

### Key Files

> Quick reference — detailed changes are in Implementation steps below.

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/areas.json` | Commissary rooms and area hooks | Stockroom guard roll + cover var; floor resets cover; run_end fought var, `value_x100` costs, cases night logs; comments |
| `ExpeditionFramework/events.json` | `commissary_watch` | Hide DC `− run.commissary_cover`; info cases; comment |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | Text | +3 keys each, same lines |
| `sim.json` | Tally list | + `commissary_fought` |
| `docs/commissary.md` | Player-facing job page | Rooms table, guard round, hide, being seen |
| `docs/balance.md` | Measured numbers | Re-run table, per-run rep and credits |
| `docs/reputation.md` | Rep table | Commissary rows |
| `docs/testing.md` | Tally list | seventeen counters, `commissary_fought` |

### Dependencies

- **Requires:** piece 1 closed (EF `main` `cf18f42`, NE `master` `576d1e4`), done.
- **Blocks:** piece 3 (load-aware evasion) and piece 4 (per-enemy distance) touch the same checks; they plan on top of this.

### Constraints

- NE `master` is base; worktree mode; stage explicit paths; commits end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>` and `Projex: 2611291436-commissary-guard-tweaks`.
- No reflection; no C# change expected.
- CSV: the game splits at the first comma; write new lines unquoted (no leading `"`); ja/zh use full-width punctuation, `（{0}）` as the neighbouring keys do.
- `areas.json`, `events.json` and the CSVs are CRLF: keep CRLF (edit with Edit, or a script that writes `\r\n`).
- Source hygiene: no projex IDs in comments; comments name the rejected alternative.

### Assumptions

- A1: `run.commissary_cover` unset in room 1 is 0, but the stockroom sets it anyway (2) so room 2's event sees 2. Verified by probe: lint clean.
- A2: `run.depth` equals room number in this sequential layout (audit ✓). The room-2 roll uses `run.depth >= 2` inside `commissary_stock`, so room 1 never rolls.
- A3: Rows 0–70 never enter `commissary_stock` / `commissary_floor` / `commissary_watch` or `ne_commissary`'s hooks, so their table lines and digests stay byte-identical. Probe: see Verification probe.
- A4: The bots need no new rule: both already answer `commissary_watch` (hide) and its standoff.

### Impact Analysis

- **Direct:** the two Commissary rooms, the watch event's hide, the area's `run_end` booking, 3 text keys.
- **Adjacent:** `val.sneak_dc` is shared (standoff `sneak`, patrols) but not edited; the subtraction lives only in `commissary_hide`'s `dc`.
- **Downstream:** pieces 3–4 add load/distance terms to `sneak_dc` / `home_dc`; `commissary_hide` keeps reading `val.sneak_dc` so it inherits them. Rows 71–73 digests change (expected).

---

## Design: Numbers and Why

### Guards from room 2

| Room | Old chance (alarm 0) | New chance (alarm 0) | Hide DC (smg, ergo 1) |
|---|---:|---:|---|
| 1 stock | 0 | 0 | — |
| 2 stock | 0 | **15% + 5 × alarm** | **sneak_dc − 2** → natural 6+ (75%) |
| 3 floor | 25% | 25% | sneak_dc → natural 8+ (65%) |
| 4 floor | 45% | 45% | same |
| 5 floor | 65% | 65% | same |

- **15%**: below room 3's 25%, continuing the round's slope down one room at half the floor's +20/room step (a guard checking the back is rarer than one walking the floor). Lower (5–10%) would barely show; 25% would make room 2 as busy as the floor.
- **Hide −2 (10 points on a d20)**: "Get behind the pallets" is literal in a stockroom: stacked stock is better cover than shop aisles. Tied to the room (`run.commissary_cover`, set by each room) rather than to `run.depth`, so the cover follows the stockroom if the layout ever changes. −2 is "slightly": 65% → 75% for the sim kit. A bigger cut (−4) would make the stockroom guard nearly free and the new risk meaningless.
- **Bolt unchanged**: already ~85% (fails on natural 1–3 at alarm 0), and success ends the job; easing it would not ease evading, only quitting.
- **No alarm-6 ambush in the stockroom**: by room 2 the alarm is at most 2 failed searches + one crash; the waiting-guard branch stays on the floor.

### Fighting costs extra

Mechanism: `run_end` sets `run.commissary_fought = run.fights > 0`, then each faction's single `reputation` effect uses `value_x100: "run.commissary_fought ? <fight> : <seen>"` and a `night_log` `cases` line (fight text first). Any fight counts (ambush, failed sneak, failed bribe): the precinct report reads "assaulted staff" whoever swung first. Rejected: (a) a second pair of effects on fight nights: four Commissary log lines per night and two amounts the player must add up; (b) counting only `ambush`: needs a new run var in the shared standoff, and a failed sneak still ends in a brawl with the night staff; (c) per fight (`× run.fights`): a pushing night often holds two or three fights (row 72 base: 0.75 fights per run against 0.44 seen), which would put security at −2.25 to −3, beyond the ±1.5 any other NE night is held to.

### Cost table

| Night | Security | Lower level |
|---|---:|---:|
| Unseen | 0 | 0 |
| Seen, no fight (old) | −0.5 | −2.5 |
| **Seen, no fight (new)** | **−0.75** | **−3.0** |
| **Fought (new)** | **−1.5** | **−3.5** |

- **Security −0.75 seen**: equal to a loud Annex night, NE's largest security loss elsewhere; still "small": 27 seen jobs per 20-point perk step.
- **Security −1.5 fought**: doubled for attacking staff; equal to the ledger's nightly cap, the most any other NE night can cost one faction; 14 fought jobs per perk step, 34 to the −50 gate.
- **Lower −3.0 seen / −3.5 fought**: +0.5 each over −2.5, still inside the game's own −1 to −5 one-off range ("fair"); ~1800 / ~2100 credits of lower-level trade; a perk step in 7 / 6 bad jobs. The fight adds only +0.5 here: the lower levels resent the theft of their food more than the brawl (security is who the guards answer to). The thief stops offering below 0 lower level, which caps how far a fresh player's run of bad jobs can go before they rebuild.

---

## Implementation

### Overview

Rooms and event first (Step 1), then costs (Step 2), text (Step 3), sim tally (Step 4), run and measure (Step 5), docs (Step 6). Steps 1–4 are one behavior change; Step 5 produces numbers Step 6 writes down.

### Step 1: Room-2 guard and stockroom cover

**Objective:** C1, C2.
**Confidence:** High (probe lints clean).
**Depends on:** None.

**Files:** `ExpeditionFramework/areas.json`, `ExpeditionFramework/events.json`

**Changes (areas.json `rooms`):**

```jsonc
// Before:
    // The Commissary job's rooms. Both set two searches; the floor rooms are where the night staff walk. A guard comes
    // through a floor room more often the deeper and the louder it gets (25% at the first floor room, the third room,
    // then +20 per room and +5 per point of alarm). At alarm 6 the staff are already looking, and the room opens on
    // them. A separate patrol pool was rejected: muster draws from the area's fights, so the guards stay one list.
    "commissary_stock": { "enter": [ { "enter_room": {} }, { "say": { "text": "ne_commissary_room_stock", "variants": 3 } }, { "set": { "var": "run.searches", "value": 2 } } ] },
    "commissary_floor": { "enter": [ { "enter_room": {} }, { "say": { "text": "ne_commissary_room_floor", "variants": 3 } }, { "set": { "var": "run.searches", "value": 2 } },
      { "cond": [

// After:
    // The Commissary job's rooms. Both set two searches. The night staff walk the floor rooms more often the deeper and
    // the louder it gets (25% at the first floor room, the third room, then +20 per room and +5 per point of alarm). At
    // alarm 6 the staff are already looking, and a floor room opens on them. From the second stockroom on, a guard
    // checks the back now and then (15% + 5 per point of alarm), and there the stacked stock is cover:
    // run.commissary_cover takes 2 off the hide's DC (commissary_watch). The cover is set per room rather than read
    // from run.depth so it follows the stockroom if the layout changes. A separate patrol pool was rejected: muster
    // draws from the area's fights, so the guards stay one list.
    "commissary_stock": { "enter": [ { "enter_room": {} }, { "say": { "text": "ne_commissary_room_stock", "variants": 3 } }, { "set": { "var": "run.searches", "value": 2 } },
      { "set": { "var": "run.commissary_cover", "value": 2 } },
      { "if": { "when": "run.depth >= 2 && dice(1, 100) <= 15 + 5 * run.alarm", "then": [ { "event": "commissary_watch" } ] } } ] },
    "commissary_floor": { "enter": [ { "enter_room": {} }, { "say": { "text": "ne_commissary_room_floor", "variants": 3 } }, { "set": { "var": "run.searches", "value": 2 } },
      { "set": { "var": "run.commissary_cover", "value": 0 } },
      { "cond": [
```

(The floor's `cond` body is unchanged.)

**Changes (events.json `commissary_watch`):**

```jsonc
// Before:
    // A Commissary guard on his round (commissary_floor, areas.json). Found, by a failed hide or a slow bolt, opens the
    // usual standoff (bribe, smokes, sneak, fight). A fight-only reveal was rejected: these are tired night staff,
    // people who can be paid or slipped past, not something that must be beaten.
...
        { "id": "commissary_hide", "label": "ne_commissary_watch_hide", "info": [ { "text": "ne_commissary_watch_hide_info" } ], "group": "tactics",
          "check": { "die": 20, "mod": "val.ergo", "dc": "val.sneak_dc",

// After:
    // A Commissary guard on his round (commissary_stock from the second room, commissary_floor; areas.json). Found, by a
    // failed hide or a slow bolt, opens the usual standoff (bribe, smokes, sneak, fight). A fight-only reveal was
    // rejected: these are tired night staff, people who can be paid or slipped past, not something that must be beaten.
    // In the stockroom the hide is 2 easier (run.commissary_cover). The bolt is not eased there: it already succeeds
    // about 17 times in 20 and ends the job, so an easier bolt would only make quitting easier, not evading.
...
        { "id": "commissary_hide", "label": "ne_commissary_watch_hide",
          "info": [ { "cases": [ { "when": "run.commissary_cover > 0", "text": "ne_commissary_watch_hide_info_stock" }, { "text": "ne_commissary_watch_hide_info" } ] } ], "group": "tactics",
          "check": { "die": 20, "mod": "val.ergo", "dc": "val.sneak_dc - run.commissary_cover",
```

**Rationale:** room-local var instead of a depth test (see Design). The cover is subtracted in the choice, not in `val.sneak_dc`, so the shared standoff sneak and pieces 3–4's formula edits stay untouched.

**Verification:** V1 (lint), V2 (`commissary_hide`/`commissary_bolt` still offered via row 71 `expect.offered`), V3 (rows 0–70 identical).

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/areas.json ExpeditionFramework/events.json`.

---

### Step 2: Seen and fought costs

**Objective:** C3.
**Confidence:** High.
**Depends on:** Step 3 for the keys (lint fails on missing keys until Step 3; do Steps 1–3 before the first lint, or commit 1–3 together).

**Files:** `ExpeditionFramework/areas.json`

**Changes (`areas.ne_commissary`):**

```jsonc
// Before (comment lines 291–294):
    // The cost is -0.5 security (one Annex clear, two thirds of a loud Annex night) and -2.5 lower level (mid-range of
    // the game's own one-off changes, -1 to -5; ten acts of mercy; about 1500 credits of lower-level trade, which the
    // game counts at 0.66). -1.5 was rejected as the low end of "fair". Both are far from the ±50 standing gates: the
    // game's perks step every 20 points, which takes 8 seen jobs at lower level and 40 at security.

// After:
    // Seen costs -0.75 security (a loud Annex night) and -3 lower level (inside the game's own one-off changes, -1 to
    // -5; about 1800 credits of lower-level trade, which the game counts at 0.66). A night with a fight costs -1.5
    // security (the most the ledger lets any other night cost a faction) and -3.5 lower level instead: hitting the
    // night staff is worse than being glimpsed, most of all to the precinct the guards answer to. Any fight counts
    // (ambush, failed sneak or bribe): the report reads the same whoever swung first. A second pair of effects on fight
    // nights was rejected for four log lines and two amounts to add up; a cost per fight because a pushing night often
    // holds two or three, which would pass the ±1.5 any other night is held to. The game's perks step every 20 points:
    // 7 seen or 6 fought jobs at lower level, 27 or 14 at security.

// Before (run_end):
          { "if": { "when": "run.commissary_spotted", "then": [
            { "reputation": { "faction": "security", "value": -0.5, "night_log": { "text": "ne_commissary_rep_security", "args": ["run.$rep"] } } },
            { "reputation": { "faction": "lower_level", "value": -2.5, "night_log": { "text": "ne_commissary_rep_lower", "args": ["run.$rep"] } } } ] } } ]

// After:
          { "set": { "var": "run.commissary_fought", "value": "run.fights > 0" } },
          { "if": { "when": "run.commissary_spotted", "then": [
            { "reputation": { "faction": "security", "value_x100": "run.commissary_fought ? -150 : -75", "night_log": { "cases": [
              { "when": "run.commissary_fought", "text": "ne_commissary_rep_security_fight", "args": ["run.$rep"] },
              { "text": "ne_commissary_rep_security", "args": ["run.$rep"] } ] } } },
            { "reputation": { "faction": "lower_level", "value_x100": "run.commissary_fought ? -350 : -300", "night_log": { "cases": [
              { "when": "run.commissary_fought", "text": "ne_commissary_rep_lower_fight", "args": ["run.$rep"] },
              { "text": "ne_commissary_rep_lower", "args": ["run.$rep"] } ] } } } ] } } ]
```

Keep the existing comment bullet "Spotted means seen, so the cost is booked outright…".

**Rationale:** one effect per faction keeps one log line each with the real total; `value_x100` because a literal `value` can't branch (EF `game.md`). `run.commissary_fought` is a named var so the tally can measure it (Step 4).

**Verification:** V1, V2 (tally `commissary_fought` > 0 on rows 71–72, ≤ `commissary_spotted`).

**If this fails:** revert `areas.json` `run_end` hunk.

---

### Step 3: Text in en, ja, zh

**Objective:** C4.
**Confidence:** High.
**Depends on:** None.
**Do-Projex:** Encouraged

**Files:** `Localization/en.csv`, `Localization/ja.csv`, `Localization/zh.csv` (CRLF; insert at the same line in all three).

After `ne_commissary_watch_hide_info` (line 1179):

```csv
en: ne_commissary_watch_hide_info_stock,Keep still and let him pass. Back here the stock is stacked high, and a quiet night helps too.
ja: ne_commissary_watch_hide_info_stock,じっとして、やり過ごす。ここは在庫が高く積まれているし、静かな夜ならなおさらうまくいく。
zh: ne_commissary_watch_hide_info_stock,一动不动，等他过去。这里货堆得高，今晚越安静就越容易。
```

After `ne_commissary_rep_lower` (line 1187 before the insert above, 1188 after):

```csv
en: ne_commissary_rep_security_fight,The Commissary filed a report with the precinct: you laid hands on their night staff, and your description is in it. ({0})
en: ne_commissary_rep_lower_fight,Word got round the lower levels: someone robbed the Commissary, the food they queue for, and fought the night staff to do it. ({0})
ja: ne_commissary_rep_security_fight,売店が保安局に被害届を出した。夜勤の警備員に手を出したことも、こちらの人相も、しっかり書かれている。（{0}）
ja: ne_commissary_rep_lower_fight,下層区画に噂が広まった。皆が列に並んで食べ物を買う、あの売店を荒らした上に、夜勤の警備員とやり合った奴がいるらしい。（{0}）
zh: ne_commissary_rep_security_fight,配给站向安保部门报了案：你对夜班警卫动了手，报案材料里还写着你的样貌。（{0}）
zh: ne_commissary_rep_lower_fight,消息在下层区传开了：有人去偷配给站，偷的正是大家排队领的口粮，还跟夜班警卫动了手。（{0}）
```

(The `en:`/`ja:`/`zh:` prefixes mark the file; they are not part of the line. Order: `_security_fight` then `_lower_fight`.)

**Rationale:** wording follows the neighbouring keys (same report/word framing, same faction names: 保安局 / 下層区画, 安保部门 / 下层区); en has no leading quote so needs no CSV quoting.

**Verification:** V1 (no missing key), V4 (alignment, placeholders), V5.

**If this fails:** revert the three CSVs.

---

### Step 4: Tally counter

**Objective:** measure P(fought) for the per-run cost (C6).
**Confidence:** High.
**Depends on:** Step 2.
**Do-Projex:** Encouraged

**Files:** `sim.json`

```jsonc
// Before:
  "tally": [..., "plated_met", "plated_shots", "commissary_spotted"],
// After:
  "tally": [..., "plated_met", "plated_shots", "commissary_spotted", "commissary_fought"],
```

**Rationale:** `fights` is a mean count (room 5 can bring two), not the share of nights with a fight; the cost depends on the share. `--digest` ignores run vars, so the tally name changes no digest; `matched.py` reads tally columns by name.

**Verification:** V2 (column present, non-zero on 71–72), V3.

**If this fails:** drop the name; compute per-run cost from fights only as an upper bound and say so in balance.md.

---

### Step 5: Run the gates and take the numbers

**Objective:** C5, C8; numbers for Step 6.
**Confidence:** High.
**Depends on:** Steps 1–4.

Run V1–V9 (Verification Plan). From V2's `run.txt`, read rows 71–72: main table (cleared/KO/extracted) and tally (`fights`, `found_items`, `credits_found`, `commissary_spotted`, `commissary_fought`). Compute per run:

- security = −0.75 × (spotted − fought) − 1.5 × fought
- lower level = −3.0 × (spotted − fought) − 3.5 × fought
- food credits = items × 18.5 (table's weighted price, unchanged); drop credits = `credits_found`

**Expected:** the figures in § Probe Results (lifter spotted 0.25 / fought 0.11; greedy 0.46 / 0.46). The executor's run is what balance.md cites.

**Verification:** V2, V3.

**If this fails:** a row 0–70 diff in V3 means a shared path changed — find it before any doc edit.

---

### Step 6: Docs

**Objective:** C6, C7.
**Confidence:** High.
**Depends on:** Step 5.
**Verify-Projex:** Encouraged (numbers copied from a run across four docs are easy to get subtly wrong)

**Files:**

- `docs/commissary.md`
  - Intro (line 11): "with the night staff walking the shop floor" → "with the night staff walking the shop floor and, now and then, the back of the stockroom".
  - Rooms table: Stockroom "What is there" → "Shelves: two searches; from room 2, now and then a guard checking the back".
  - **The guard's round** paragraph: add room 2: "In the second stockroom a guard checks the back with a chance of `15 + 5 × alarm` percent (15% at alarm 0). On the shop floor…" (keep 25/45/65 text).
  - Choice table, hide row Check: "d20 + your gun's handling (as when sneaking) vs. the sneak DC, 2 lower in the stockroom (the stock is stacked high)".
  - **The alarm**: "The noise makes the next shop floor room's guard likelier" → "The noise makes the next guard likelier".
  - **Being seen**: table → three columns (Faction | Seen | Fought | Night log) with −0.75/−1.5 security, −3/−3.5 lower; add the two fight log lines; replace the scale paragraph with Design § Cost table's reasoning (loud Annex night; ledger cap; −1 to −5; ~1800/~2100 credits; 27/14 and 7/6 jobs per perk step); add "A night with any fight (an ambush, a failed sneak or bribe) books the fought cost instead of the seen cost, not on top of it."
- `docs/balance.md` § The Commissary job
  - Table: add column `Fought` (tally `commissary_fought`); fill every column of rows 71–72 from Step 5; Security / run and Lower / run by the Step 5 formulas; add `Food credits / run` (items × 18.5) next to `Credits (drops)`.
  - Lifter description: unchanged (bot unchanged) but note the guard can now come in room 2.
  - **Credits** bullet: recompute "about N credits" careful / pushing from the new items means; stamp rates (items / 37).
  - **Reputation** bullet: new formula (seen × seen cost + fought × fought cost; fought replaces seen), new shares, new perk-step counts (`20 / per-run`), the scale anchors.
  - **Neutrality** bullet: "every row above this section, and every digest of rows 0–70, is unchanged (`matched.py`: 71/71 rows and digests identical); rows 71–73 moved with the room-2 guard."
- `docs/reputation.md` rows 22–23: split into seen / fought amounts ("-0.75, or -1.5 with a fight" / "-3, or -3.5 with a fight"); the paragraph below: add "a night with a fight books the higher amount instead".
- `docs/testing.md`
  - Line 84: "sixteen" → "seventeen"; after `commissary_spotted (…)`, add "`commissary_fought` (1 when that night had a fight, which books the higher cost)", "measured by rows `71–73`" covers both.
  - Line 67–71 lifter note: unchanged except "when a guard comes (`commissary_watch`, from room 2)".

**Rationale:** balance.md per-run figures must be read from the run, not reasoned.

**Verification:** V6 (stale numbers gone), V7 (new numbers present), judgment J1.

**If this fails:** revert the doc files.

---

## Verification Plan

> `<work-root>` = the worktree; `<base>` = NE main checkout on `master` (`576d1e4`); `<EF>` = EF main checkout on `main` (`cf18f42`); `<scratch>` = a scratch dir outside the game's Mods folder. ef-sim commands run from `<EF>`; in PowerShell pipe through `Set-Content -Encoding utf8`, not `>`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | Steps 1–3, C8 | `dotnet run -c Release --project tools/EfSim -- lint <work-root>` and the same on `<base>`; `grep WARN` each, sort, diff | `0 error(s)`; diff empty (base set: 31 warnings) | bad refs, missing keys, expression errors |
| V2 | Steps 1–4, C5 | `dotnet run -c Release --project tools/EfSim -- run <work-root> --runs 4000 --digest --tally > <scratch>/run.txt` | contains `ef-sim night_expeditions: all checks passed`; `loot:` line `0 failed`; tally header includes `commissary_fought`; rows 71 and 72 `commissary_fought` > 0 and ≤ their `commissary_spotted`; probe values reproduced (71: spotted 0.25, fought 0.11; 72: 0.46, 0.46) | regressions; watch choices no longer offered (row 71 `expect.offered`); row 73 `shown 1`; tally missing |
| V3 | C5 neutrality | `… run <base> --runs 4000 --digest --tally > <scratch>/base.txt`; `grep '^ne_' <scratch>/base.txt \| head -71 > <scratch>/ref-table.txt`; `grep '^digest runs' <scratch>/base.txt \| head -71 > <scratch>/ref-digest.txt`; `python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/run.txt <scratch>/ref-table.txt <scratch>/ref-digest.txt` | exit 0; `existing table rows identical: 71/71`; `existing digest lines identical: 71/71` | a shared path changed rows 0–70 |
| V4 | Step 3, C4 | python over the three CSVs: equal line counts (base 1208 + 3 = 1211); same key on every line number; same `{n}` set per line; the 3 new ja/zh lines contain no `,` after the key and no `"` | all true | misaligned or mismatched text |
| V5 | C8 | `python tools/rumour_keys.py` (in `<work-root>`) | exit 0 | broken lead-ins / story keys |
| V6 | C7 | `git -C <work-root> grep -n -e "-0\.5 security" -e "Security | -0\.5" -e "-2\.5 lower" -e "Lower level | -2\.5" -e "-2\.5 is" -e "1500 credits" -e "sixteen" -e "\"value\": -0\.5" -e "\"value\": -2\.5" -- docs ExpeditionFramework` | no output | stale costs/counts |
| V7 | C6, C7 | `git -C <work-root> grep -c -e "commissary_fought" -- docs/balance.md docs/testing.md sim.json ExpeditionFramework/areas.json` and `git -C <work-root> grep -c -e "15 + 5" -- docs/commissary.md ExpeditionFramework/areas.json` | every count ≥ 1 | docs not updated |
| V8 | C8 | `dotnet build NightExpeditions.csproj -c Release -p:GameManaged=<game>/Probably Stolen_Data/Managed/ -p:ZohApi=<game>/Mods/ZohFramework/ZohFramework.Api.dll -p:ZohApi2=<game>/Mods/ZohFramework/ZohFramework.Api2.dll -p:InstallDir=<scratch>/ne-install/`; same with `-p:SelfTests=true -p:InstallDir=<scratch>/ne-install-st/` | both exit 0 | build break (no C# change expected) |
| V9 | C8 | `python tools/zoh_members.py <Zoh master checkout>` | exit 0 | members drift |
| V10 | C8 (EF untouched) | `git -C <EF> rev-parse HEAD` and `git -C <EF> status --porcelain -- src tools tests docs` | `cf18f42…`; no output. (EF `tests/Sim`, EF `--strict` lints on Showcase/SampleArea/Starter, and EF Release builds then hold from piece 1's close unchanged; rerun only if EF moved.) | accidental EF edit |
| V11 | Step 2 | `git -C <work-root> grep -c -e "value_x100\": \"run.commissary_fought ? -150 : -75\"" -e "value_x100\": \"run.commissary_fought ? -350 : -300\"" -- ExpeditionFramework/areas.json` | `2` | wrong amounts |
| V12 | Step 1 | `git -C <work-root> grep -c -e "15 + 5 \* run.alarm" -e "val.sneak_dc - run.commissary_cover" -- ExpeditionFramework/areas.json ExpeditionFramework/events.json` | `areas.json:1`, `events.json:1` | wrong chance / DC |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1: ja/zh fight and stockroom lines read natively and match the neighbours' register | C4 | language quality |
| J2: in game, a fought night's log shows one security and one lower line with the fight text and amounts −1.5 / −3.5 (×difficulty); a room-2 guard's hide button shows the stockroom info line | C2, C3 | ef-sim stubs `NightLog` and does not render info; needs the game (user installs after the report) |
| J3: balance.md numbers equal `run.txt` rows 71–72 and per-run arithmetic | C6 | numbers come from the run; cross-reading by eye (or a one-off script) |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 | V12, V2, V3 | room-2 roll present; rows 0–70 unchanged |
| C2 | V12, V1 | DC subtraction present; info cases lint clean |
| C3 | V11, V2, J2 | amounts present; fought tally sane |
| C4 | V4, V1, J1 | aligned, placeholders equal |
| C5 | V2, V3 | all checks passed; 71/71 + 71/71 |
| C6 | V7, J3 | balance table from run |
| C7 | V6, V7 | no stale numbers |
| C8 | V1, V5, V8, V9, V10 | as listed |

---

## Rollback Plan

Per-step rollback is noted above. Whole plan: `projex-abandon <repo-root> master projex/2611291436-commissary-guard-tweaks --worktree` (worktree mode); `master` is untouched until close.

---

## Probe Results

Planning probe: Steps 1, 2 and 4 applied as written to a scratch `git archive` of `master` `576d1e4` (keys stubbed with placeholder text), run with EF `main` `cf18f42` at `--runs 4000 --digest --tally`. Probe discarded; nothing in the repo changed.

- Lint: `0 error(s), 31 warning(s)`, WARN set identical to base (so `if`, `value_x100` expression, `cases` in `info` and in `night_log` all load).
- Run: `all checks passed`, `loot: 5 case(s), 0 failed`, sim WARN set identical to base.
- `matched.py` with rows 0–70 of the base run as refs: `existing table rows identical: 71/71`, `existing digest lines identical: 71/71`, gate `+3.56 pp` PASS (unchanged from base). Only `digest runs[71]`–`[73]` differ.

| Row | | Cleared | KO | Extracted | Fights | Items | Drop credits | Spotted | Fought |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| lifter (71) | base | 0.0% | 0.1% | 100.0% | 0.10 | 5.79 | 1.32 | 0.21 | — |
| | probe | 0.0% | 0.0% | 100.0% | 0.12 | 5.76 | 1.51 | 0.25 | 0.11 |
| greedy (72) | base | 99.2% | 0.6% | 99.4% | 0.75 | 9.83 | 15.22 | 0.44 | — |
| | probe | 99.0% | 0.7% | 99.3% | 0.80 | 9.82 | 15.83 | 0.46 | 0.46 |

Per run (fought replaces seen; seen-only = spotted − fought):

| Row | Security base → probe | Lower level base → probe | Food credits (items × 18.5) | Perk step (20 pts) at lower / security |
|---|---|---|---:|---|
| lifter | −0.11 → **−0.27** | −0.53 → **−0.81** | ~107 | ~25 jobs / ~74 jobs |
| greedy | −0.22 → **−0.69** | −1.10 → **−1.61** | ~182 | ~12 jobs / ~29 jobs |

Reading: the room-2 guard adds few sightings (spotted +0.04 careful, +0.02 pushing): the 15% chance and the easier hide keep it "slightly". The cost rise is mostly the fight rule: the greedy bot ambushes every guard it meets (fought = spotted), so its security cost triples; the careful bot fights on under half its seen nights (failed sneak, no bribe money). Same seeds and the same rules should reproduce the table and tally figures exactly; a different figure after execution means the implementation differs from the steps, and the executor finds out why before writing balance.md.

---

## Notes

### Risks

- Pieces 3–4 edit `sneak_dc` / `home_dc`; `commissary_hide` still reads `val.sneak_dc`, so the −2 cover rides on top of whatever they add. Their plans must re-run rows 71–72 again.
- `2611291403-tight-rooms-plan.md` may change room counts later; the cover is room-local, and the room-2 roll is `run.depth >= 2` inside the stockroom, so a layout with one stockroom simply never rolls it. Mention to that plan's owner if it re-lays the Commissary.

### Ambiguities (decided, flagged for review)

- **"Early ones"** read as the room-2 (stockroom) guard only; room 3+ chances and DCs unchanged.
- **"Engaging"** read as any fight that night (`run.fights > 0`), not just a player-started `ambush`.
- **Fight extra on lower level**: +0.5 only (security doubles). If the user wants the fight to be a security-only matter, set lower to −3 / −3 and drop `ne_commissary_rep_lower_fight`.
- **Replace, not add**: the fought cost replaces the seen cost (−1.5 total security, not −0.75 −1.5).

### Split Decision

No split — heuristic tripped (~500 lines, 6 steps) but steps tightly coupled (rationale: one behavior change in one NE scope; Steps 5–6 only measure and document Steps 1–4, and docs without the run would cite guessed numbers).

### Open Questions

- [x] None blocking. The ambiguities above are decided; the orchestrator may override before execution.
