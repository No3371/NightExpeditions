# Margins: beating or missing a roll by a lot means something, and long guns in tight rooms roll twice

> **Status:** Complete
> **Completed:** 2026-12-03
> **Walkthrough:** 2611291759-margin-tiers-walkthrough.md
> **Log:** 2611291759-margin-tiers-log.md
> **Auto-Close:** Yes
> **Author:** Claude Fable 5.2 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request (orchestrator brief, user: "The dice roll feels like a description, not a mechanic"). NE adoption of directions 1 (margin matters) and 3 (advantage).
> **Related Projex:** 2611291759-check-tiers-advantage-plan.md (ExpeditionFramework, upstream: `strong` / `bad`, `adv`, `run.margin`, `--checks`) | 2611291818-steady-nerve-plan.md, 2611291818-steady-nerve-walkthrough.md (NE, closed 2026-12-02; lands first: its identity proof needs the rows unmoved; its edge shifts these tiers) | 2611291818-hidden-percent-rolls-as-visible-checks-memo.md (the deferred hidden rolls) | 2611291403-tight-rooms-plan.md (NE, lands first: Step 3 rewrites its long-gun term) | 2611291649-per-enemy-distance-plan.md (NE, lands first)
> **Worktree:** Yes

---

## Summary

Three changes to NE's d20 checks, in rising order of balance weight:

1. **Bands become tiers.** Six places already test the natural die inside an outcome (`aim` 15+, `search` 16+, `hazard` DC+5, `feel` ≤ 2, `dive` ≤ 3). They become `strong` / `bad` tiers with thresholds that reproduce today's odds at base modifiers, so the button now shows them ("85% odds, 30% clean") and a light or a sickness moves them.
2. **Five new tiers**, chosen to leave knockouts about where they are: a clean `flee` raises no alarm, a clean `sneak` or Commissary hide lowers it, a clean lock `pick` wakes no owner, a badly forced locker is loud.
3. **Disadvantage:** in a tight room a long gun rolls two dice and keeps the worse, replacing tight-rooms' flat −2.

With Nerve (2611291818-steady-nerve-plan.md) a steadied roll keeps the better of two dice, so on these checks it also raises the clean chance and lowers the bad one: at DC 10 with no modifier, clean (by 5) goes from 30% to 51% and a `bad: 8` from 10% to 1%. That is the user's "reduce worse outcome", and the button shows all three numbers once steadied.

Unlike the Nerve plan, this one moves rows on purpose. The Foundry-over-Annex gate (≥ +3.0 pp) is protected by design (no change to attack rolls or damage; every new tier is alarm or loot, not health), by an ordered measurement after each step, and by a fixed back-out ladder.

**Scope:** NE repo: `ExpeditionFramework/{rules,combat,events,kit}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `docs/{rules,melee,balance,testing,extending}.md`.
**Estimated Changes:** 4 pack files (11 checks edited, 1 value), 6 text keys × 3 locales, `sim.json` (0-1 row), 5 docs.

### Which checks (41 die checks; continues the table in 2611291818-steady-nerve-plan.md)

| Check | Change | Kind | Why this one |
|---|---|---|---|
| `aim` (DC 4) | `strong: 11` → +5 aim instead of +3 (was natural ≥ 15) | Identity | Same naturals, now on the button |
| `search` | `strong: "16 - run.search_dc"` → 2 finds (was natural ≥ 16) | Identity at mod 0 | A light (+2) now also raises the double-find chance |
| `hazard` (inline) | `strong: 5` → the find (was natural ≥ DC + 5) | Identity at mod 0 | Same |
| dark `feel` (DC 10) | `bad: 8` → bleeding (was natural ≤ 2) | Identity | Same naturals |
| sunken `dive` (DC 12, mod light + sick + 1) | `bad: 8` → bleeding (was natural ≤ 3) | Identity without a light | With a light only a natural 1 bleeds |
| `flee` | `strong: 5` → no alarm (success raises 2) | New | A clean break is quiet; alarm, not health |
| standoff `sneak` | `strong: 5` → alarm −1 | New | Unseen, not just past |
| `commissary_hide` | `strong: 5` → alarm −3 instead of −2 | New | Same idea in the Commissary |
| locker `pick` | `strong: 5` → no owner roll (`locker_owner` skipped) | New | The quiet tool rewarded for a good roll |
| locker `force` | `bad: 5` → +2 alarm on top of the hurt | New | The loud tool punished for a bad one |
| `shoot` | `adv: -1` for a long gun in a tight room (replaces −2) | Advantage | Step 3 |
| Natural 1s and 20s: `search` blunder, `hazard` bleed, crits (`run.natural + player.crit >= 20`), jams (`fail_at: val.jam`), enemy crits | **Unchanged** | | The die's own fumble and crit are already a mechanic the log shows; `fail_at` / `pass_at` own them |
| `melee`, `gun_butt`, enemy attack | **Unchanged** | | Combat maths is what the gate measures |
| `fall_back`, `cover`, `read_boss`, `head_home`, patrol `wait`, `commissary_bolt`, barricade, door, vent, tainted, `bribe`, `smokes`, `talk_down`, `bait`, stranger ×3, slots ×4, flashbang, nightmare dust | **Stay binary** | | No band there today and no tier that is not health in disguise; not every check should change. `head_home`'s hidden 40% "you spot them first" roll is the obvious next candidate (Out of Scope) |

---

## Objective

### Problem / Gap / Need

NE's margins are hidden `run.natural` tests: the button cannot show them and modifiers never move them. Most other checks are binary. Situational modifiers are ±1 / ±2 folded into one percentage.

### Success Criteria

- [ ] C1: The five identity conversions are in place and no `run.natural` band test remains in those outcomes (`aim`, `search` 16+, `hazard` +5, `feel`, `dive`).
- [ ] C2: After Step 1 alone, every row whose kit carries no light and gets no `search_mod` / `sick_mod` status plays the same outcomes: table lines identical to the reference for those rows (digests differ: roll notes now name the tier).
- [ ] C3: The five new tiers are in place with their lines in en, ja, zh.
- [ ] C4: If `room.tight` exists (tight-rooms landed): `shoot` carries `adv` for long guns in tight rooms and the flat −2 term is gone; else Step 3 is skipped and recorded.
- [ ] C5: `matched.py` gate ≥ +3.0 pp at 4000 runs after Step 2 and again after Step 3; no pre-existing row's knockout rate (`trader` rows included once Deal has merged) moves more than 2.0 pp from the reference (the noise band the distance plan used), or the back-out ladder was applied and recorded.
- [ ] C6: `docs/balance.md`: every table refreshed from one final run; new § Margins with the `--checks` table (pass / clean / badly per check and area).
- [ ] C7: Docs: rules.md (§ Margins; tight-room long guns), melee.md, testing.md, extending.md.
- [ ] C8: ButcherHunt rerun; its deltas reported (its docs are its repo's follow-up).

### Out of Scope

- Converting the 35 hidden `dice(1, 100)` rolls (loot, tips, offers, `head_home`'s `seen_first`) into visible checks: each removes or moves a die draw and is its own balance change. Recorded in 2611291818-hidden-percent-rolls-as-visible-checks-memo.md.
- Tiers on attacks; a `bad` tier on `flee` or `sneak` (failure there is already a fight with them on you).
- Player-side advantage (first shot from an `ambush`, shots at a staggered enemy): moves every combat row in both areas. Candidate once this plan's numbers are in.
- The bandage's `roll` effect bands (no DC, so no margin).
- 2d6 skill checks, vaguer odds (dropped in the upstream plan).

---

## Context

### Current State (NE `master` e94c02a; re-read at Step 0)

- `aim` (`combat.json:298-309`): DC 4, success `run.aim = min(5, run.aim + (run.natural >= 15 ? 5 : 3))`.
- `search` (`kit.json:171+`): `mod val.search_mod` (= `val.light + val.sick + player.search_mod`, `rules.json:54`), `dc run.search_dc`, `fail_at 1`, `pass_at 21`; success `find_loot count: run.natural >= 16 ? 2 : 1`; failure cases on `run.natural == 1` (blunder).
- `hazard` (`rules.json:549-566`): `mod val.light + val.sick`, `dc run.hazard_dc + arg.harder`, `pass_at 21`; success sets `run.searches` to 1 when `run.natural >= run.hazard_dc + arg.harder + 5`; failure bleeds on `run.natural == 1`.
- `feel` (`events.json`, `dark` choice 1): DC 10, no mod; failure bleeds when `run.natural <= 2 && player.hp > 0`. `dive` (`sunken` choice 1): DC 12, `mod val.light + val.sick + 1`; bleeds when `run.natural <= 3 && player.hp > 0`.
- `flee` (`combat.json:388-401`): success `alarm 2`, `ne_flee_ok`, `rival_beat_you`, `end_fight`. `sneak` (`events.json`, standoff choice 1): success `win_cue`, `ne_sneak_ok`. `commissary_hide`: success `alarm -2`. `pick`: success `find_loot 2`, `locker_owner 15`. `force`: failure `harm 1d3`.
- `shoot` (`combat.json:203-247`): `mod val.shot_mod` (`rules.json:85`), `fail_at val.jam`. Tight-rooms (planned) adds to `shot_mod`: −2 for `item.cells >= 6` in a tight room.
- Gate: +3.56 pp now; re-measured at Step 0 after whatever landed.
- EF `luck.show` is on by default (2611291759-check-tiers-advantage-plan.md, user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md)): luck rerolls are already in Step 0's reference log; luck works on each die under `adv`, Step 3's two dice included.
- Deal (2611300304-trade-deal-plan.md, merges before this plan) adds sim bot `trader` and its rows. `trader` presses `flee`, `sneak`, `pick`, `search`, `feel`, `dive`: Steps 1-2 reach its rows.

### Identity arithmetic (why the thresholds)

| Check | Old band | New tier | At base mod |
|---|---|---|---|
| `aim` | natural ≥ 15, DC 4, mod 0 | margin ≥ 11 | 15 − 4 = 11 ✓ |
| `search` | natural ≥ 16 | natural + mod − dc ≥ 16 − dc | mod 0 ✓; never above a pass, since `pass_at 21` |
| `hazard` | natural ≥ dc + 5 | margin ≥ 5 | mod 0 ✓ |
| `feel` | natural ≤ 2, DC 10 | dc − natural ≥ 8 | 10 − 2 = 8 ✓ |
| `dive` | natural ≤ 3, DC 12, mod +1 | 12 − (natural + 1) ≥ 8 | natural ≤ 3 ✓ |

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/combat.json` | fight kit | `aim`, `flee` tiers; `shoot` `adv` |
| `ExpeditionFramework/kit.json` | night kit | `search` tier |
| `ExpeditionFramework/rules.json` | shared | `hazard` tier; `shot_mod` loses the tight long-gun term; value `long_gun_tight` |
| `ExpeditionFramework/events.json` | events | `feel`, `dive`, `sneak`, `commissary_hide`, `pick`, `force` |
| `Localization/{en,ja,zh}.csv` | text | 6 keys |
| `sim.json` | sim | one tight `shooter` row if tight-rooms did not add one |
| `docs/*.md` | docs | rules, melee, balance, testing, extending |

### Dependencies

- **Requires:** 2611291759-check-tiers-advantage-plan.md closed, `ef-sim` rebuilt. NE: 2611291818-steady-nerve-plan.md closed (or deferred by the user: nothing here depends on its content, only on the order); 2611291403-tight-rooms-plan.md closed for Step 3 (else Step 3 is skipped); 2611291649-per-enemy-distance-plan.md closed.
- **Blocks:** nothing planned. ButcherHunt's balance doc should be refreshed after this lands (its repo); if its retune is still open, land that retune first or re-measure it after.

### Constraints

- Pack data only. No change to attack or damage rolls, enemy stats, or loot tables (except the back-out ladder's last rung).
- `GATE_PP` in `tools/matched.py` is the user's number: never edited here.
- Every key in en, ja, zh; rationale comments name the rejected alternative.

### Assumptions (re-check in Step 0)

- A1: EF has `strong`, `bad`, `adv`, `run.tier`, `--checks` (`rg -n "percent_strong|\"adv\"" ../ExpeditionFramework/docs`).
- A2: The six band sites still read as in Current State (`rg -n "run\.natural" ExpeditionFramework` and compare with the list; 23 sites at planning time, 6 of them converted here).
- A3: Whether tight-rooms landed: `rg -n "tight" ExpeditionFramework/rules.json`. If yes: the name of the trait read (`room.tight` or what it bound) and the exact long-gun term in `shot_mod`.
- A4: Which sim kits carry `#light` items or statuses that touch `search_mod` / `sick_mod` (for C2's row list): grep `sim.json` kits for `flashlight`.
- A5: `find_loot`'s `count` and `locker_owner` are as read; `alarm` takes negatives (it clamps 0-10).
- A6: Reference gate G0 and row count at this base (with the `trader` rows if `trader` exists in `sim.json`).

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** every digest changes (roll notes name tiers; outcomes move where modifiers apply and in the five new tiers). Add-ons that reuse `search`, `hazard`, `flee` through NE's kits get the tiers.
- **Downstream:** `docs/balance.md` fully re-baselined; ButcherHunt's balance doc stale until refreshed.

---

## Implementation

### Overview

Step 0 binds and takes the reference. Step 1 converts bands (measure: near-identity). Step 2 adds the new tiers and their text (measure: gate). Step 3 swaps the tight long-gun term for disadvantage (measure: gate). Step 4 writes docs from one final run. One commit per step; a step's measurement must pass before the next starts.

### Step 0: Bind and reference run

**Objective:** A1-A6 as facts; reference outputs.
**Confidence:** High
**Depends on:** None
**Files:** none in the repo.
**Changes:** As Step 0 of 2611291818-steady-nerve-plan.md: `run ../NightExpeditions --runs 4000 --digest --tally --checks` → `<scratch>/base-run.txt`, `ref-table.txt`; `matched.py` → G0; ButcherHunt base run; lint warning count W0. List the rows C2 expects unmoved (A4).
**Rationale:** Per-row deltas need the same-build reference.
**Verification:** V0.
**If this fails:** Stop and report.

### Step 1: Bands become tiers

Verify-Projex: Encouraged

**Objective:** C1, C2.
**Confidence:** High
**Depends on:** Step 0

**Files:** `ExpeditionFramework/combat.json`, `kit.json`, `rules.json`, `events.json`

**Changes:**

```json
// aim — Before:
"check": { "die": 20, "dc": 4,
  "success": [ { "set": { "var": "run.aim", "value": "min(5, run.aim + (run.natural >= 15 ? 5 : 3))" } }, … ],
// After (threshold form: success still runs, and reads the tier):
"check": { "die": 20, "dc": 4, "strong": 11,
  "success": [ { "set": { "var": "run.aim", "value": "min(5, run.aim + (run.tier == 2 ? 5 : 3))" } }, … ],
```

```json
// search — Before:  { "find_loot": { "count": "run.natural >= 16 ? 2 : 1" } }
// After: check gains  "strong": "16 - run.search_dc"   and   { "find_loot": { "count": "run.tier == 2 ? 2 : 1" } }
// hazard — Before:  "value": "run.natural >= run.hazard_dc + arg.harder + 5 ? 1 : 0"
// After: check gains  "strong": 5   and   "value": "run.tier == 2 ? 1 : 0"
// feel — Before:  "when": "run.natural <= 2 && player.hp > 0"
// After: check gains  "bad": 8   and   "when": "run.tier == -2 && player.hp > 0"
// dive — Before:  "when": "run.natural <= 3 && player.hp > 0"
// After: check gains  "bad": 8   and   "when": "run.tier == -2 && player.hp > 0"
```

`search`'s natural-1 blunder cases and `hazard`'s natural-1 bleed stay as written. One comment per site: the tier replaces a test of the natural die so a light or a sickness moves it and the button can show it; the threshold is today's band at no modifier.

If `search_dc` can exceed 15 (A2: read how it rises), `16 - run.search_dc` drops below 1: write `max(1, 16 - run.search_dc)`.

**Rationale:** Threshold-only tiers keep each outcome list single (no duplicated tails). Thresholds are computed, not the round "5", because the button shows the range ("16+ clean" in NE's dice display, set up by the Nerve plan's Step 0b) and these bands are already balanced.
**Verification:** V1, V2, V3.
**If this fails:** A row that C2 expects unmoved moves → a threshold is off by one: check that row's `--checks` strong % against the reference rate of the old band (`search` double finds via tally `found_items`). Revert the site, not the step.

### Step 2: Five new tiers, text

**Objective:** C3, C5 (first measurement).
**Confidence:** Medium (balance)
**Depends on:** Step 1

**Files:** `ExpeditionFramework/combat.json`, `events.json`, `Localization/{en,ja,zh}.csv`

**Changes:**

```json
// flee: check gains
"strong": { "by": 5, "do": [ { "win_cue": {} },
  { "say": { "text": "ne_flee_clean", "tone": "good" } },
  { "rival_beat_you": {} }, { "end_fight": { "won": false } } ] }
// sneak: check gains
"strong": { "by": 5, "do": [ { "win_cue": {} }, { "say": { "text": "ne_sneak_clean", "tone": "good" } }, { "alarm": -1 } ] }
// commissary_hide: check gains   "strong": 5   and success's  { "alarm": -2 }  becomes  { "alarm": "run.tier == 2 ? -3 : -2" };
//   the pass line gets a case:  { "when": "run.tier == 2", "text": "ne_commissary_watch_clean", "tone": "good" }
// pick: check gains   "strong": 5 ;  success's  { "locker_owner": 15 }  wrapped:  { "if": { "when": "run.tier != 2", "then": [ { "locker_owner": 15 } ] } }
//   and the open line gets a case  { "when": "run.tier == 2", "text": "ne_event_locker_open_clean", "tone": "good" }
// force: check gains
"bad": { "by": 5, "do": [ { "set": { "var": "run.harm", "value": "dice(1, 3)" } },
  { "say": { "text": "ne_event_locker_hurt_loud", "args": ["run.harm"], "tone": "bad" } }, { "alarm": 2 }, { "hurt": "run.harm" } ] }
```

(`force`'s `bad` list keeps the failure's die draw first, so the dice order of a failed force is unchanged.)

| Key | en | ja | zh |
|---|---|---|---|
| `ne_flee_clean` | `You are gone before anyone thinks to shout. Nothing stirs behind you.` | `誰かが叫ぶより早く姿を消した。背後は静まり返っている。` | `没等有人喊出声，你已不见踪影。身后一片寂静。` |
| `ne_sneak_clean` | `You pass close enough to count their teeth. Nobody so much as turns.` | `歯の数を数えられるほど近くを通り抜けた。誰ひとり振り向きもしない。` | `你近得能数清他们的牙，却没有一个人回头。` |
| `ne_commissary_watch_clean` | `The guard walks past your shelf twice and never slows.` | `警備員は棚の前を二度通り過ぎたが、足を緩めもしなかった。` | `警卫两次从你藏身的货架前走过，脚步都没慢一下。` |
| `ne_event_locker_open_clean` | `The lock gives without a sound. Whoever owns this will not know until morning.` | `錠は音もなく外れた。持ち主が気づくのは朝になってからだ。` | `锁悄无声息地开了。它的主人要到天亮才会发现。` |
| `ne_event_locker_hurt_loud` | `The door kicks back and rings like a bell. You lose {0} health and the whole floor heard it.` | `扉が跳ね返り、鐘のように鳴り響いた。体力を {0} 失い、フロア中に音が届いた。` | `柜门猛地弹回，响得像敲钟。你失去 {0} 点生命，整层楼都听见了。` |
| `ne_status_tight_long` (Step 3) | `Long gun: two dice, keep the worse` | `長物：ダイス2個、低い方` | `长枪：掷两次，取低` |

Then measure (Step 0's commands → `<scratch>/s2-run.txt`; `matched.py`).

**Back-out ladder** (apply top-down until the gate is ≥ +3.0 pp and no row is beyond 2.0 pp; record each rung taken):

1. `sneak` strong: drop the `alarm -1` (line only).
2. `flee` strong: remove (clean breaks raise alarm again).
3. `force` bad: remove.
4. Remove all five new tiers (Step 1 remains). Report to the user.

The ladder never touches enemy stats: the scraper's +2 to hit already carries the gate and a second hidden compensation would stack. If the gate fails with only Step 1 in place, stop and report.

**Rationale:** Every new tier pays in alarm or a skipped owner roll, never in health, so the first-order effect on knockouts is zero and the second-order effect (alarm feeds first strikes at 2% a point, and the sneak / home DCs) is small and symmetric between the Annex and the Foundry. Measured rather than argued.
**Verification:** V1, V4, V5.
**If this fails:** Ladder, then revert the step.

### Step 3: Long guns in tight rooms roll twice

**Objective:** C4, C5 (second measurement).
**Confidence:** Medium (depends on tight-rooms' final shape)
**Depends on:** Step 2; tight-rooms landed (A3). If not landed: skip this step, record "no NE use of `adv` yet" in the log and in the walkthrough.

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/areas.json` (HUD or hint line, where tight-rooms put its own), `sim.json`

**Changes:**

```json
// rules.json values — add:
// A long gun in a tight room: two dice, keep the worse. Was a flat -2 (tight-rooms). At an even shot that is 25% for
// 50% rather than 40%: the walls decide, not a tweak to the percentage, and the log shows both dice.
"long_gun_tight": "<tight trait read> && item.cells >= 6 ? 1 : 0",
// shot_mod — remove the term tight-rooms added:   - (<tight trait read> && item.cells >= 6 ? 2 : 0)
// combat.json, shoot check — add:
"adv": "-val.long_gun_tight",
```

Replace tight-rooms' text that says "−2" for long guns with `ne_status_tight_long` where it shows a rule (the hint on "Push deeper" and the arrival line stay). Long blades' −1, the aim cap, the alarm and the load doubling stay flat: they are small and graded, which is what a flat modifier is for.

Sim: if tight-rooms left a row that pins `tight` with bot `shooter` and a long gun in the Foundry, it is the measure; else append one (Foundry, `smg-5med`, `shooter`, the row key tight-rooms uses to pin the trait, seed 2043). Measure → `<scratch>/s3-run.txt`; `matched.py`.

Expected: the named players swing a blade in tight rooms (tight-rooms' bot rule), so their rows move within noise (if `trader` exists in `sim.json` and lacks tight-rooms' blade rule, its rows may move more: read them against C5 and report; adding the rule is tight-rooms' bot change, not made here); the pinned `shooter` row hits less (`--checks` `shoot` pass % in that row drops by roughly 20 points at mid odds) and should clear less than under −2. If the gate drops below +3.0 here, restore the flat term (this step only) and report.

**Rationale:** Disadvantage is the visible, named form of "wrong tool for this room"; it is too strong for graded costs like load, which stay flat.
**Verification:** V1, V5, V6.
**If this fails:** Revert the step; tight-rooms' flat −2 stands.

### Step 4: Docs from one final run

Do-Projex: Encouraged

**Objective:** C6, C7, C8.
**Confidence:** High
**Depends on:** Steps 1-3

**Files:** `docs/rules.md` (§ Margins: the tier table by check, "clean" and "badly" on the button, natural 1s and 20s unchanged; tight-room long guns), `docs/melee.md` (tight rooms: long guns roll twice), `docs/balance.md` (every table refreshed from the final 4000-run output; § Margins with `--checks` lines per area for `aim`, `search`, `flee`, `sneak`, `pick`, `force`, `shoot` in the tight row; gate value; ladder rungs taken, if any), `docs/testing.md` (EF version needed; `--checks`; the new row), `docs/extending.md` (tiers on shared checks; `run.tier` in add-on outcomes).

**Changes:** As listed. ButcherHunt: rerun, report its table deltas in the walkthrough; do not edit its repo.
**Rationale:** One run feeds every number, as the distance plan did.
**Verification:** V7, V8.
**If this fails:** Fix forward.

---

## Verification Plan

### Deterministic Suite

Run from the EF repo; `<scratch>` outside both repos; UTF-8 output files.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | Step 0's commands | files written; G0, W0, row list recorded | no reference |
| V1 | all steps | `dotnet run -c Release --no-build --project tools/EfSim -- lint ../NightExpeditions` | `0 error(s)`, warnings = W0 | syntax, text keys, parity |
| V2 | C1 | `rg -n "run\.natural >= 15\|run\.natural >= 16\|run\.natural >= run\.hazard_dc\|run\.natural <= 2 &&\|run\.natural <= 3 &&" ../NightExpeditions/ExpeditionFramework` | no match | a band left behind |
| V3 | C2 | Step 1 run → `s1-run.txt`; compare table lines of the rows listed in Step 0 with `ref-table.txt` (`matched.py` with a ref file cut to those rows, or a line-by-line diff) | identical for those rows | a threshold that is not the old band |
| V4 | C3 | `rg -c "ne_flee_clean\|ne_sneak_clean\|ne_commissary_watch_clean\|ne_event_locker_open_clean\|ne_event_locker_hurt_loud" ../NightExpeditions/Localization/en.csv ../NightExpeditions/Localization/ja.csv ../NightExpeditions/Localization/zh.csv` | 5 per file | missing text |
| V5 | C5 | `python ../NightExpeditions/tools/matched.py ../NightExpeditions/sim.json <s2-run.txt \| s3-run.txt>`; per-row KO delta against `ref-table.txt` (script in the log) | exit 0 (gate ≥ +3.0 pp); max \|ΔKO\| ≤ 2.0 pp over pre-existing rows, or ladder recorded | gate loss; a row knocked out of band |
| V6 | C4 | `rg -n "\"adv\"" ../NightExpeditions/ExpeditionFramework/combat.json`; `rg -n "cells >= 6 \? 2" ../NightExpeditions/ExpeditionFramework/rules.json` | 1 match; 0 matches (or Step 3 recorded as skipped) | both the flat term and disadvantage applied |
| V7 | C6, C7 | `rg -n "clean" docs/rules.md docs/balance.md`; `rg -n "\-\-checks" docs/testing.md docs/balance.md` (NE root) | hits in each | missing docs |
| V8 | C8 | ButcherHunt run before/after, table diff saved to scratch | diff produced and quoted in the walkthrough | add-on drift unreported |
| V9 | tools, builds | `python tools/rumour_keys.py`; `python tools/zoh_members.py`; `dotnet build -c Release -p:InstallDir="<scratch>\\"` (NE root; plain and `-p:SelfTests=true`) | pass as at base | side effects |

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| ja / zh lines read as native game text; framework tier words NE does not override read with them (ja 会心 / 大失敗, zh 完美 / 糟糕, user ruling 2026-12-02) | C3 | Phrasing |
| The `balance.md` prose matches its refreshed tables | C6 | Prose against numbers |
| In the game, "15+ clean" beside "4+ on d20" reads as intended on `aim` and `search` | C1 | Needs the running game; not launched by this plan |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| C1 | V1, V2 | no band tests left |
| C2 | V3 | listed rows identical |
| C3 | V1, V4 | present ×3 |
| C4 | V6 | one or the other, never both |
| C5 | V5 | gate held, rows in band |
| C6, C7 | V7 | present |
| C8 | V8 | reported |

---

## Rollback Plan

1. Before close: `projex-abandon`.
2. After merge: revert the squash commit; `docs/balance.md` returns with it. No save data is written.

---

## Revision Log

- **2026-11-29:** Sibling plan replaced (2611291759-nerve-pushes-plan.md abandoned → 2611291818-steady-nerve-plan.md): header, Summary (what a steadied roll does to the tiers), the table's cross-reference, Dependencies, Step 0, balance strategy (steadier rows re-measured in the final run), Decisions (the user's answers recorded), memo link. No step, threshold or gate rule changed. Trigger: user, relayed by the orchestrator: "Not sure about smoking after the move instead of smoking ahead of time. Maybe it's a board game convention? I am not sure, gain nerve first to reduce worse outcome seems more reasonable to me." and their answers: computed thresholds kept; tight rooms ship flat first and this plan swaps in the long-gun term; write a memo for the hidden rolls.
- **2026-11-29:** Sibling plan revised (Nerve starts at 1, steadying is free): the steadier band quoted in Notes is now 70% to 97%. Nothing else here depends on the pool size.
- **2026-11-29:** NE shows dice, not percentages (EF `"odds": "dice"`; turned on in the Nerve plan's Step 0b, with the luck line). Tiers appear on buttons as ranges ("16+ clean", "3 or less badly"); the judgment check and one rationale are reworded. Thresholds, steps and measurements are unchanged: this plan's reference run is taken after that step, so the re-referenced digests are already its base.
- **2026-12-02:** Rulings from the decisions interview. (1) EF luck line on by default (the Nerve plan's opt-in is superseded): Current State notes that Step 0's reference already carries luck lines; no step changes. (2) Luck per die: confirmed, also for Step 3's disadvantage (Current State, Decisions). (3) ja "badly" = 大失敗, zh "clean" = 完美: EF texts this plan does not override; Judgment Checks names them. (4) Sim bot `trader` (Deal, merges first): this plan edits no bot list; its rows count as pre-existing rows (Current State, C5, A6, Step 3 Expected, Balance strategy). Unchanged: thresholds, tiers, ladder, steps. Trigger: user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md).

---

## Notes

### Split verdict

`No split — single scope, within size budget` (five steps, one repo, one final measurement).

### Balance strategy in one place

- Untouched: attack rolls, damage, enemy stats, loot tables, DCs.
- Step 1 is odds-neutral at base modifiers by arithmetic (table above), checked row by row (V3).
- Step 2 pays only in alarm and one skipped owner roll; gated by `matched.py` and a 2.0 pp per-row band; ordered back-out ladder that never compensates through enemy stats.
- Step 3 touches only long guns in tight rooms, where the named players already swing a blade; measured on a pinned `shooter` row; reverts alone.
- Nerve (sibling plan) is not in the gate rows at all: the named players never steady. The steadier rows, appended by that plan, move here like any row and are re-measured in Step 4's final run; their band (70% to 97% of the twin's knockouts; one free point of Nerve a night) is re-checked there.
- Deal's `trader` rows (once merged) are pre-existing rows: inside the 2.0 pp band like any other; the `flee`, `sneak`, `pick` tiers reach them.

### Risks

- **Headroom:** +0.56 pp now, unknown after distance (+3.72 probed) and tight-rooms. If G0 at Step 0 is under +3.2, do Step 1 only, report, and wait for the user before Step 2.
- **Roll-note suffixes change every digest:** expected; identity is argued on tables for Step 1, not digests. A cheaper proof (a digest that ignored the suffix) was rejected: it would need a sim-only text override and prove less than the table does.
- **Tight-rooms' final shape:** A3; Step 3 is written against its plan, not its code.
- **ButcherHunt:** shares `search`, `flee`, `aim` through NE's kits; its numbers move. Reported, not fixed here.

### Decisions

- Natural 1s and 20s stay natural (not converted to margins). Default; not yet confirmed by the user.
- Confirmed by the user: converted bands keep computed thresholds (11, 8, `16 - dc`); new tiers use 5.
- Confirmed by the user: tight-rooms ships first with flat modifiers; this plan swaps in the long-gun term (Step 3).
- Confirmed by the user: the hidden `dice(1, 100)` rolls go to a memo, not into this plan.
- Resolved (user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md)): luck works on each die; under Step 3's disadvantage each of the long gun's two dice can be rerolled by luck, and the EF-default luck line says so.

### Open Questions

- None blocking.
