# Nerve: steady yourself before a roll, and the next one keeps the better of two dice

> **Status:** Complete
> **Author:** Claude Fable 5.2 (plan-projex subagent)
> **Parent:** 2611291759-nerve-pushes-plan.md
> **Source:** Supersedes 2611291759-nerve-pushes-plan.md. User (orchestrator relay): "Not sure about smoking after the move instead of smoking ahead of time. Maybe it's a board game convention? I am not sure, gain nerve first to reduce worse outcome seems more reasonable to me."
> **Related Projex:** 2611291759-check-tiers-advantage-plan.md (ExpeditionFramework, upstream: `adv`, odds on the button, `--checks`, `random_never`) | 2611291759-margin-tiers-plan.md (NE, lands after this) | 2611291759-nerve-pushes-plan.md (NE, abandoned: the post-roll version) | 2611291759-check-push-plan.md (ExpeditionFramework, abandoned with it) | 2611291403-tight-rooms-plan.md, 2611291649-per-enemy-distance-plan.md (NE, land first) | 2611291818-hidden-percent-rolls-as-visible-checks-memo.md (follow-ups)
> **Worktree:** Yes
> **Log:** 2611291818-steady-nerve-log.md
> **Completed:** 2026-12-02
> **Walkthrough:** 2611291818-steady-nerve-walkthrough.md

---

## Summary

The player starts each night with **1 Nerve**. *Steel yourself* spends it, ahead of time and at no cost in time: the next of 21 get-away, entry and search checks rolls two dice and keeps the better. Steadying is a **status on the player**, shown in the status row ("STEELED: next risky roll"); it waits until such a check is rolled, then it is gone. A pack of smokes, smoked in a quiet room, gives +1 Nerve once a night, so the most is 2. Nothing happens after the die: the resource is committed before the roll.

NE shows dice, not percentages (EF `"odds": "dice"`, turned on by this plan's Step 0b; the luck line is on by EF default since the tiers plan, so NE no longer opts in). A button reads "11+ on d20"; once the status is on, each eligible check reads "11+ on either of 2d20", and the log shows both dice and the one kept. Before the point is spent no button shows a what-if: the *Steel yourself* button states the rule in dice terms. With the margin tiers of the sibling plan the same edge raises the clean chance and lowers the bad one.

EF needs nothing beyond 2611291759-check-tiers-advantage-plan.md: `adv` reads a run variable, the pack clears it in the action's `after`.

The named sim players never steady or smoke, so **every existing row keeps its digest** and the Foundry-over-Annex gate cannot move. New `steadier` rows on twin seeds measure what Nerve is worth.

**Scope:** NE repo: `ExpeditionFramework/{rules,combat,events,kit,areas}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `tools/matched.py`, `docs/{rules,balance,testing,extending}.md`, `README.md`.
**Estimated Changes:** 5 pack files (1 value, 1 effect, 2 actions, 21 checks × 2 keys, 1 status, 2 HUD parts, 1 var), 9 text keys × 3 locales, `sim.json` (2 bots, 6 rows, 3 tally names, 2 expected ids, `random_never`, 9 `first_except` lists; 10 with `trader` once Deal has merged), `matched.py` (information block), 4 docs + README.

### Form: one action, one armed edge

| Option | Verdict | Why |
|---|---|---|
| A second "steadied" button beside each eligible button | Rejected | Up to 21 more buttons across a night, several per event; the actions window already scrolls |
| A status with a turn or room length | Rejected | Turns count only in fights and a room length would expire unused: the player would pay for nothing. The edge should wait for the roll it was bought for |
| **One *Steel yourself* action that gives the player the status `steadied` (no length); the next eligible check reads it (`adv`) and its `after` clears it** | **Chosen** | One button, gone while the status is on; the status row names it and says what it is for; pack data only |

**Cost in time: none (user).** `"turn": false`: in a fight the enemies do not act, and outside one `after_action` does not fire (no bleeding tick), as with the kit's other free actions (bandage, pills). Nerve is the whole price.

**Why free (arithmetic, not opinion).** Two dice keep-the-better passes exactly as often as rolling twice. With a turn cost, steady-then-flee at 40% was 64% after two enemy turns, and fleeing twice is also 64% with a chance of being out after one: steadying inside a fight was the worse play, a trap. Free, the same 64% costs one enemy turn instead of two, so steadying in a fight is a real play and often the best one: the player steadies at the moment the roll matters instead of guessing rooms ahead. "Ahead of time" still holds in the user's sense: the point is committed before the die, never after. With one point a night the decision is *which* roll, not *whether*.

**A status, not a run variable (user: the edge is something the player has, not something hidden in 21 buttons).** NE shows every player state the same way: a `statuses` entry whose `stats` set a flag (`shaky`, `steady`, `cover`), and a HUD part with `"when": "player.<flag>"` in the status row. `steadied` follows that pattern exactly, so it sits beside SHAKY and IN COVER, `has_status` works for add-ons, and the default HUD of an add-on area lists it by name with no extra work. A run variable plus a HUD part would look the same on NE's own HUD but be invisible to anything that asks what the player has. No length (`turns` / `rooms` left out = no limit): it ends only when a listed check spends it.

**Names (collision found; resolved by the user).** NE already has a status `steady` ("STEADY +2 shots", two rooms, given by an event in `events.json`; stat `player.steady`, text `ne_status_steady`). So the new status id is `steadied`, its text key `ne_status_steadied`, and in English the status reads **STEELED** and the button ***Steel yourself*** (user confirmed). ja / zh stay as drafted: their words already differ from the old status (冷静 / 沉稳 against 集中 / 定神). Internal ids keep the working name: action `steady`, value `val.steady`, effect `unsteady`, bots `steadier`.

**Where the player learns the rule.** EF statuses have no info or hover text (fields: `name`, `turns`, `rooms`, `stats`, `intent`, `interactions`, `on`, `extends`), and none is added for this (settled: no EF addition; framework growth follows content that cannot do without it). So the status name itself says what it waits for ("next risky roll"), and the button's two info lines carry the rest: what spends it, and what it does, in dice terms ("two dice, either one reaching the number is enough"). The percent rule of thumb (30% becomes 51%…) is dropped: NE no longer shows percentages, and the second line now says in advance exactly what the steadied buttons will read ("on either of 2d20"), so it is the rule, not a duplicate.

**The dice log (checked against 2611291759-check-tiers-advantage-plan.md, no change needed there).** Its C5 and Step 2 item 3 already give an `adv` roll its own note, `ef_roll_vs_adv`: `[d20 15|7 keeps 15+2=17 vs 12]`: both dice, the kept one named, then the usual sum. NE's `ne_roll_vs` override is untouched; the new key falls back to the framework's text until NE overrides it.

### Which checks take the edge (41 die checks; 6 more `"die": 20` are `roll` effects with no DC)

| Group | Checks | Edge | Why, for a pre-roll edge |
|---|---|---|---|
| Getting away | `flee`, `fall_back`, `sneak`, `commissary_hide`, `commissary_bolt`, patrol `wait`, `head_home` | **Yes** | One roll decides whether the night goes on; the player sees it coming and can prepare |
| Getting in, getting through | locker `pry` `cut` `pick` `force`; barricade `pry` `shove`; door `wire`; vent `dash` `valve`; dark `feel`; sunken `dive`; tainted `wade` | **Yes** | The event shows the odds, then the player chooses to steady or not: the plainest "commit first" there is. Nerve spent here is not there for the way out |
| Looking | `search`, `read_boss` | **Yes** | The standing temptation to spend a point on loot |
| Attacks | `shoot`, `melee`, `gun_butt` | No | `aim` is already their commit-before-the-roll (a turn for +3 or +5). A second one would make Nerve a damage resource and put it into the combat maths the gate measures |
| `aim`, `cover` | | No | They *are* preparation; the night's one point on an 85% or 75% roll is a waste the button should not offer |
| Talk and trade | `bribe`, `smokes`, `talk_down`, `bait`; once Deal has merged, `deal`, `buy_out`, `sell` | No | Stay as they are (user). Nerve never applies to Deal, Buy them out or selling (user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md), 1c-3 and the small defaults) |
| The stranger, slots | `give`, `food`, `rob`; `pull10` `pull25` `pull50` `ticket` | No | Failing still pays, or the gamble is the point; an edge on a slot machine is a money pump |
| Inline | enemy attack, flashbang resist, nightmare dust, `hazard` | No | Not a button: nothing the player can prepare for by name. (`adv` works inline; this is a design choice, revisit `hazard` later) |

21 take the edge, 20 do not (Deal's checks, once merged, join the No side). An armed edge is never spent by a check outside the list.

### Pool and smokes

- Pool **1** a night (user: "Nerve should starts at 1"), flat; not tied to luck (user).
- *Have a smoke* (`calm`): one `#smokes` item, +1 Nerve, **once a night**, in a quiet room only (not in a fight, a standoff or an event), and it may take the pool to 2 (smoke before spending) or refill it to 1 (after). Once a night because smokes are cheap: without the limit Nerve is bought with credits and stops being scarce. Above the starting pool because the user's point is calming down *ahead of time*, not refilling after.
- What a point is worth: at even odds the edge is +25 pp on one roll (50% → 75%), +9 pp at 90%, +16 pp at 20%. Stronger per point than a flat +1 (5 pp), and now one roll a night, two with a smoke: small on purpose. The steadier rows measure whether it is felt at all (Step 5's band).

---

## Objective

### Problem / Gap / Need

The button shows exact odds, the die decides, the log explains: nothing the player does bears on a particular roll except the kit they packed. The first plan put the decision after the die; the user wants it before.

### Success Criteria

- [ ] C1: `run.nerve` starts at the area's `nerve` var (1); HUD shows Nerve; the status `steadied` (no length, stat `steadied` 1) shows in the status row as `ne_status_steadied` while the player has it.
- [ ] C2: `steady` (night kit; scenes room, event, standoff, combat): `when run.nerve > 0 && !player.steadied`; −1 Nerve, gives the status `steadied`; two info lines (what spends it; rule of thumb); `"turn": false` (no enemy turn, no `after_action`).
- [ ] C3: The 21 checks carry `"adv": "val.steady"` and their action's `after` runs `unsteady`; the other 20 carry neither. The status survives any other action, room and fight until one of the 21 is rolled.
- [ ] C4: `calm` (night kit, room scene): one `#smokes`, +1 Nerve, once a night.
- [ ] C5: Text in en, ja, zh (9 keys), same line numbers, lint parity clean.
- [ ] C6: Every pre-existing row (`trader` rows included once Deal has merged): table line byte-identical to the Step 0 reference, digest byte-identical to the Step 0 reference (~~Step 0b reference~~: superseded 2026-12-02, Step 0b no longer moves digests) (`matched.py` with refs); gate = reference gate G0.
- [ ] C7: Bots `steadier` / `steadier_p`, 6 appended rows on twin seeds; `steady` and `calm` offered; tally `steadies`, `steadied_used`, `calms` non-zero in those rows and 0 elsewhere.
- [ ] C8: `docs/balance.md` § Nerve (twin table, `--checks` excerpt, band verdict); `matched.py` prints the steadier Annex/Foundry gaps as information.
- [ ] C9: ButcherHunt (`run . --with ../NightExpeditions --digest`): table lines identical to base; digests identical to its Step 0 reference (see C6).
- [ ] C10: Docs: rules.md (§ Nerve states that Nerve never applies to Deal, Buy them out or selling), testing.md, extending.md, README.
- [ ] C11: `night_base` has `"odds": "dice"` (~~and `"luck": { …, "show": true }`~~: superseded 2026-12-02, the luck line is EF's default; `night_base.luck` gets no `show` key); no NE text shows a percent for a `die` check; ButcherHunt's area inherits the odds key through `extends` and the luck line from EF's default.

### Out of Scope

- Anything after the roll (dropped with 2611291759-check-push-plan.md).
- Tiers and the tight-room long gun (2611291759-margin-tiers-plan.md).
- Folding the hidden luck rule (`night_base.luck`) into Nerve: kept for now; noted in 2611291818-hidden-percent-rolls-as-visible-checks-memo.md.
- Nerve from perks, wounds or kit; a what-if line ("steadied: N%") on every eligible button before Nerve is spent (see Decisions).
- The Butcher Hunt adopting Nerve for its own checks.

---

## Context

### Current State (NE `master` 82a5244; re-read at Step 0)

- Die checks: ids and files as in the table (`combat.json`: `flee`, `fall_back`, `read_boss`; `events.json`: `commissary_hide`, `commissary_bolt`, standoff `sneak`, patrol `wait`, locker ×4, barricade ×2, `wire`, `dash`, `valve`, `feel`, `dive`, `wade`; `kit.json`: `search`, `head_home`).
- Scenes: `room`, `event`, `combat`, and `standoff` (`events.json:162`).
- `after_action` listeners: the `bleeding` status tick (`rules.json:822`) and `mending` (`rules.json:860`).
- `night_base` (`areas.json:124+`): `vars` per area (`:322`, `:355`, `:392`, `:415`), HUD rows (`:230+`), `texts`.
- `#smokes` = `packet_red_cigarette` (`rules.json:10`); one sim kit carries 2 (`sim.json:95`).
- Sim: 82 rows, 9 bots, every named bot has `first_except` rules (`sim.json:215`…`:441`: "the first offered option not listed"); the `random` bot presses any offered button. `tools/matched.py`: `GATE_PP = 3.0`, ref files. Deal (2611300304-trade-deal-plan.md, branch `projex/2611300304-trade-deal`, merges before this plan) adds bot `trader` (one `first_except` rule, `["counter"]`; no final `{ "first_except": [] }`) and its rows; not on `master` at revision time.
- From EF's tiers plan: `adv` on a die check (any expression; only the sign counts), the button's odds and "Two dice, keep the better" line follow `adv` at draw time, `ef-sim` `--checks`, and `sim.json` `random_never`; `luck.show` on by default (rerolls logged in every pack with a `luck` rule, `night_base.luck` included), luck per die under `adv`.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | shared | value `steady`, effect `unsteady` |
| `ExpeditionFramework/kit.json` | night kit | `steady`, `calm`; `run_start`; `search`, `head_home` |
| `ExpeditionFramework/combat.json`, `events.json` | checks | `adv` + `after` on 19 checks |
| `ExpeditionFramework/areas.json` | template | `vars.nerve`, 2 HUD parts |
| `Localization/{en,ja,zh}.csv` | text | 9 keys |
| `sim.json` | sim | bots, rows, tally, expect, `random_never`, `first_except` lists |
| `tools/matched.py` | gate tool | information block |
| `docs/*.md`, `README.md` | docs | Nerve |

### Dependencies

- **Requires:** 2611291759-check-tiers-advantage-plan.md closed, `ef-sim` rebuilt. NE: 2611291649-per-enemy-distance-plan.md closed; 2611291403-tight-rooms-plan.md closed or explicitly deferred (same files, same balance tables); 2611300304-trade-deal-plan.md merged (approved order of work: Deal first). If Deal has not merged, the `trader` items are skipped.
- **Blocks:** 2611291759-margin-tiers-plan.md (ordering: this plan's identity proof is taken before that plan moves every row).

### Constraints

- Pack data only.
- Identity (C6): in a run where nobody presses `steady` or `calm`, nothing may roll, log or change what a bot is offered first.
- Gate rules, unchanged: Foundry-over-Annex ≥ +3.0 pp; no pre-existing row moves more than 2.0 pp; if the reference gate G0 is under +3.2, stop and report before any step that could move a row. Here they are satisfied by identity; they bind as written if identity has to be given up for any row (Step 5).
- `GATE_PP` is never edited. Rationale comments name the rejected alternative. Every key in en, ja, zh.

### Assumptions (re-check in Step 0)

- A1: EF has `adv`, `--checks`, `random_never` (`rg -n "random_never|\"adv\"" ../ExpeditionFramework/docs`), and `luck.show` defaults to true (`rg -c "Luck:"` on a `--runs 1` NE log > 0).
- A2: The 21 ids exist with a button-level `die` check and none already has `adv` (after tight-rooms: `shoot` may; it is not in the list).
- A3: Which of the 21 actions already have `after`: append `unsteady` there, add `after` elsewhere.
- A4: `after` runs when the outcome started a fight or an event, and is skipped only when the run ended (EF docs/effects.md: a list stops if the run ends). A `leave` in `head_home`'s success ends the run: the uncleared flag is then moot.
- A5: A kit action offered in `event` and `standoff` scenes does not close the event when pressed (it is not the event's own choice): confirm with one `--runs 1` trace.
- A6: Row count and twin indexes (3; 6 / 8; 16 / 18); bot names; the list of `first_except` rules (`trader`'s included if `trader` exists in `sim.json`).
- A7: Area `vars` inherit from `night_base`; else set `run.nerve` in `run_start`.

### Impact Analysis

- **Direct:** files above.
- **Adjacent:** one more button in four scenes while Nerve is left and nothing is armed; add-on areas on `night_base` get Nerve.
- **Downstream:** ButcherHunt (its bot `hunter` has no `first_except` rule and names neither id, so its digests hold: C9). An add-on with a `random` row needs `random_never` in its own `sim.json` to keep that row's digest.

---

## Implementation

### Overview

Step 0 binds and takes the reference. Step 0b turns on the dice display (digests unchanged; the luck line is EF's default, already in Step 0's reference; ~~and re-takes the digest reference~~, superseded 2026-12-02). Step 1 adds Nerve, `steady`, `calm`. Step 2 puts the edge on the 21 checks. Step 3 adds text. Step 4 adds sim players, rows and the identity guards. Step 5 proves identity and measures. Step 6 documents. One commit per step.

### Step 0: Bind and reference run

**Objective:** A1-A7 as facts; reference outputs.
**Confidence:** High
**Depends on:** None
**Files:** none in the repo.
**Changes:** From the EF repo, `ef-sim` built from the merged upstream: `run ../NightExpeditions --runs 4000 --digest --tally` → `<scratch>/base-run.txt`, split into `ref-table.txt` / `ref-digest.txt`; `matched.py sim.json base-run.txt` → G0; ButcherHunt base run → `base-bh.txt`; `lint ../NightExpeditions` → warning count W0. The build logs luck rerolls by default, so `ref-digest.txt` already carries them: it is the digest reference for every later step.
**Rationale:** Same build for reference and measurement.
**Verification:** V0.
**If this fails:** Stop and report.

### Step 0b: Dice on the buttons, luck in the log

**Objective:** C11. (~~the digest reference the later steps compare against~~: superseded 2026-12-02, Step 0's reference stands.)
**Confidence:** High for identity, Medium for wording (judged in the game)
**Depends on:** Step 0

**Files:** `ExpeditionFramework/areas.json`, `Localization/{en,ja,zh}.csv`

**Changes:**

1. `night_base`: `"odds": "dice"`. Run as Step 0 → **table and digests byte-identical** to the base run, NE and ButcherHunt. This is the proof that the display is display only: labels and info lines are drawn without rolling and are not in the log.
2. The three NE texts with a literal `{n}%` (`rg -n "\{[0-9]\}%" Localization/en.csv`: `ne_event_peddler_haggle`, `ne_status_haul`, `ne_event_peddler_counter_info`): only a label of a `die` check changes, to the `odds` arg (`… ({1} cr)  {0}` with `"args": ["odds", …]`); prices, haul and `chance` checks keep their percent. Lint's new warning (a `die` check's line naming `percent` in a dice area) must be 0.
3. ~~`night_base`: `"luck": { "value": "game.luck", "low": 5, "high": 16, "show": true }`. Run → **every non-digest line byte-identical** to base (same dice, same outcomes, same tallies); digests differ wherever luck fired (the sim pins luck at 50). Save this run's digests as the new `ref-digest.txt` (and ButcherHunt's as `ref-bh.txt`); Steps 1 to 5 compare digests against these and table lines against Step 0's.~~ Superseded 2026-12-02 (user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md): the luck line is on by default in every pack): Step 0's run already carries it, `night_base.luck` needs no `show` key, no re-reference. Confirm only (A1): a `--runs 1` NE log has `Luck:` lines.
4. No NE override of the new framework texts: `ef_luck_good` / `ef_luck_bad` and the `ef_need*` lines read well as they are; `ne_roll_vs` stays. An override is one `texts` entry if the user wants NE's own voice.
5. ButcherHunt: its area `extends` `night_expeditions:night_base` (`hunt.json:38`), so it gets the odds key with no change of its own, and the luck line from EF's default. Confirm no `{n}%` on a die check in its texts.

~~Commit 1-2 and 3 separately, so the identical-digest proof and the re-reference are two commits.~~ One commit (no change 3 any more).

**Rationale:** ~~The luck line changes the hashed log, so it cannot be byte-identical; splitting it from the display change keeps one exact proof (step 1) and one narrow, explained difference (step 3: digests only).~~ Superseded 2026-12-02: the luck line comes with the EF build, so this step has one exact proof (change 1) and nothing to re-reference.
**Verification:** V9.
**If this fails:** Digests differ after change 1 → the display drew a die or wrote a line: an EF defect, stop and report. ~~A table line differs after change 3 → luck changed a result: an EF defect, stop and report.~~ (no change 3)

### Step 1: Nerve, *Steel yourself*, *Have a smoke*

**Objective:** C1, C2, C4.
**Confidence:** High
**Depends on:** Step 0

**Files:** `ExpeditionFramework/rules.json`, `kit.json`, `areas.json`

**Changes:**

```json
// rules.json statuses
// What Steel yourself gives. No length: it waits for the next roll that takes it (val.steady) and that action's after
// clears it. Shown like shaky and cover: the stat is the flag the HUD part and the checks read. Not "steady": that id is
// the existing +2 shots status.
"steadied": { "name": "ne_status_steadied", "stats": { "steadied": 1 } },

// rules.json values
// The edge a steadied player carries into the next roll that takes it: two dice, keep the better (adv on the check).
"steady": "player.steadied ? 1 : 0",

// rules.json effects
// Spends the status. Called from the after of every action whose check reads val.steady, so it waits for such a roll
// through any other action, room or fight.
"unsteady": [ { "if": { "when": "player.steadied", "then": [
  { "clear_status": { "to": "player", "id": "steadied" } }, { "add": { "var": "run.steadied_used", "value": 1 } } ] } } ],
```

```json
// kit.json, night kit
// One point of Nerve, spent before the roll. Free: no enemy turn, no after_action (user). Nerve is the whole price.
// One button rather than a steadied twin of each of the 21 buttons.
{ "id": "steady", "label": "ne_action_steady", "group": "tactics",
  "in": ["room", "event", "standoff", "combat"], "turn": false,
  "when": "run.nerve > 0 && !player.steadied",
  "info": [ { "text": "ne_action_steady_info", "args": ["run.nerve"] }, { "text": "ne_action_steady_rule" } ],
  "do": [ { "add": { "var": "run.nerve", "value": -1 } }, { "status": { "to": "player", "id": "steadied" } },
          { "add": { "var": "run.steadies", "value": 1 } }, { "say": { "text": "ne_steady_ok", "tone": "good" } } ] },
// Smokes calm you down ahead of time: +1 Nerve, to 2 if the night's one is unspent. Once a night: smokes
// are cheap, and without the limit Nerve would be bought with credits. Quiet rooms only.
{ "id": "calm", "label": "ne_action_calm", "group": "supplies",
  "info": [ { "icon": "item" }, { "text": "ne_action_calm_info", "args": ["item.name"] } ],
  "when": "!run.calms",
  "uses": { "select": "#smokes", "each": false, "consume": 1 },
  "do": [ { "add": { "var": "run.calms", "value": 1 } }, { "add": { "var": "run.nerve", "value": 1 } },
          { "say": { "text": "ne_calm_ok", "args": ["item.name"], "tone": "good" } } ] }
```

```json
// areas.json, night_base
"vars": { …, "nerve": 1 }
// HUD, alarm row, after ne_status_alarm
{ "text": "ne_status_nerve", "args": ["run.nerve"] }
// HUD, status row, beside the shaky / steady parts
{ "when": "player.steadied", "text": "ne_status_steadied", "tone": "good" }
```

**Rationale:** See § Form. The Nerve count is always there: a resource the player cannot see is not a decision. The status part sits with the other statuses.

To confirm while doing the step (EF source, `clear`/expiry of player statuses): a player status with no `turns` and no `rooms` is not dropped when a fight ends or a room changes. The docs say "left out: no limit"; V8 measures it. If it is dropped anywhere, fall back to the flag as a run variable (`run.steadied`) with the same HUD part and text, and say so in the log: the player sees the same thing.
**Verification:** V1.
**If this fails:** Revert the step.

### Step 2: The edge on 21 checks

Do-Projex: Encouraged

**Objective:** C3.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/combat.json`, `events.json`, `kit.json`

**Changes:** For each of the 21 actions: the `check` gains `"adv": "val.steady"`; the action gains `"after": [ { "unsteady": {} } ]` (appended to an existing `after`).

```json
// Before (combat.json, flee):
"check": {
  "die": 20, "mod": "val.ergo", "dc": "val.flee_dc", "fail_at": 1, "pass_at": 21,
  "success": [ … ], "failure": [ … ] }
// After:
"check": {
  "die": 20, "mod": "val.ergo", "dc": "val.flee_dc", "fail_at": 1, "pass_at": 21, "adv": "val.steady",
  "success": [ … ], "failure": [ … ] },
"after": [ { "unsteady": {} } ]
```

One comment above `flee` and one above the standoff's `bribe` give the table's rule (which checks take the edge, which do not, and that `aim` is the attacks' own preparation). Both actions with id `pry` get the keys.

No button text changes: with the status on, EF's dice line reads "N+ on either of 2d20" on these 21 buttons and nowhere else. Without the status the buttons are exactly as today: no what-if line (settled with the user).

**Rationale:** Per-check keys: the list is the design, and a check outside it can never spend the edge.
**Verification:** V1, V2.
**If this fails:** Revert the step.

### Step 3: Text

Do-Projex: Encouraged

**Objective:** C5.
**Confidence:** High
**Depends on:** Step 1

**Files:** `Localization/{en,ja,zh}.csv`

**Changes:** Appended at the same line numbers in the three files (ja / zh are drafts; the user reviews them). Status names follow the row's existing style (`STEADY +{0} shots`, `SHAKY -2 search`): capitals, then what it does:

| Key | en | ja | zh |
|---|---|---|---|
| `ne_status_nerve` | `Nerve {0}` | `胆力 {0}` | `胆气 {0}` |
| `ne_status_steadied` | `STEELED: next risky roll` | `集中 次の危険な判定` | `定神 下次冒险判定` |
| `ne_action_steady` | `Steel yourself` | `呼吸を整える` | `定一定神` |
| `ne_action_steady_info` | `Costs 1 Nerve (you have {0}), takes no time. Lasts until your next risky roll: getting away, getting in or through, searching` | `胆力 1 消費（所持 {0}）、時間はかからない。次の危険な判定まで続く：逃走・侵入・突破・探索` | `消耗 1 点胆气（现有 {0}），不花时间。持续到下一次冒险判定：脱身、闯入、通过、搜索` |
| `ne_action_steady_rule` | `That roll is made with two dice: either one reaching the number is enough` | `その判定はダイス2個：どちらかが目標に届けば成功` | `该次判定掷两个骰子：任意一个达到目标即可` |
| `ne_steady_ok` | `You breathe out slowly and let your hands go still.` | `ゆっくり息を吐き、手の震えを止めた。` | `你缓缓吐出一口气，让双手静下来。` |
| `ne_action_calm` | `Have a smoke` | `一服する` | `抽一根` |
| `ne_action_calm_info` | `{0}: +1 Nerve, once a night` | `{0}：胆力 +1（一晩に一度）` | `{0}：胆气 +1（每晚一次）` |
| `ne_calm_ok` | `You burn through a {0} in the dark. The night feels a little further away.` | `暗がりで{0}を一本吸い切った。夜が少し遠のいた気がする。` | `你在暗处抽完一根{0}，夜色仿佛退远了些。` |

**Rationale:** —
**Verification:** V1, V3.
**If this fails:** Fix forward.

### Step 4: Sim players, rows, identity guards

**Objective:** C7, and the guards C6 rests on.
**Confidence:** Medium (bot rules model a player)
**Depends on:** Steps 2, 3

**Files:** `sim.json`

**Changes:**

1. Guards (these keep old rows identical):
   - Top level: `"random_never": ["steady", "calm"]`. The `random` bot never presses them, and draws the same numbers as before.
   - Every `first_except` list gains `"steady", "calm"` (9 rules at planning time, including the final `{ "first_except": [] }`), so "the first option not listed" stays the option it was.
   - If `trader` exists in `sim.json` (Deal merged), apply the same change to it: its `first_except` list (`["counter"]`) gains `"steady", "calm"` (10 lists then). Its `pick` lists name neither id, so its rows keep their digests (C6). Not twinned: the steadier rows stay on `careful` / `greedy`.
   - No named bot's `pick` names either id.
2. Bots `steadier` = the rules below, then every rule of `careful`; `steadier_p` = the same, then every rule of `greedy`:

```json
{ "when": "val.scene.room", "pick": ["calm"] },
{ "when": "player.hp * 2 <= player.max_hp", "pick": ["steady"] },
{ "when": "val.scene.standoff && val.shots_left <= 3", "pick": ["steady"] },
{ "when": "val.scene.event && run.nerve >= 2", "pick": ["steady"] }
```

What the bot does with one point: it **holds it for the way out**. It steadies the moment it is at half health or less, in any scene, fights included (free, so it is pressed right before the base bot's `flee` / `fall_back` / `sneak`), or in a standoff it is too dry to shoot through. It does not spend the night's own point on an entry or a search. Only a second point (`run.nerve >= 2`, which needs a smoke) goes to an event; the smoke is taken at the first quiet room. So: rows without smokes steady at most once a night and the event rule never picks there (expected: explain that `WARN`, do not remove the rule; it picks in the smokes row). A hurt bot whose next eligible roll happens to be a `search` wastes the point; `--checks` and `steadied_used` show how often, and that is a bot limit to state in the docs, not to tune around.

3. Rows appended at the end (no `matched.py` pair): twins of 3, 6, 8 (`steadier`) and 16, 18 (`steadier_p`), same area, kit, runs, seed; one row with smokes: Foundry, new kit `smg-smokes` (`smg-5med` plus 2 `packet_red_cigarette`), `steadier`, seed 1092.
4. `tally`: `steadies`, `steadied_used`, `calms`. `expect.offered`: `steady`, `calm`.

**Rationale:** Twins on the twin's seed isolate Nerve, as the `doser` rows isolate the drugs. The balance table stays like-for-like because the named players do not use it.
**Verification:** V1, V4.
**If this fails:** Bot or key errors are `sim.json` errors (exit 2): fix the rule.

### Step 5: Identity and measurement

Verify-Projex: Encouraged

**Objective:** C6, C8 (numbers), C9.

Band reasoning: the old band (60% to 95%) was set for three points with a turn cost. One free point on the get-away roll is worth +16 to +25 pp on that one roll, once a night: it should be visible (hence 97%, not 100%) and cannot plausibly remove a third of knockouts unless one check is doing too much (hence 70%). The old lever "lower the pool" is gone: 1 is the floor and the user's value.
**Confidence:** High for identity, Medium for the band
**Depends on:** Step 4

**Files:** `tools/matched.py`

**Changes:**

1. `run ../NightExpeditions --runs 4000 --digest --tally --checks` → `new-run.txt`; `matched.py sim.json new-run.txt ref-table.txt ref-digest.txt`: every reference row and digest identical; gate = G0.
2. `matched.py`: `INFO_PAIRS` (the Annex/Foundry steadier rows, careful and greedy) printed as "steadier gap (information)"; never changes the exit code.
3. Band, per twin pair (steadier KO / twin KO):

| Measured | Action |
|---|---|
| Annex and Foundry steadier rows keep 70% to 97% of their twins' knockouts | Keep as planned |
| Below 70% in a twin pair (one point does too much) | **Keep 1** (the user's number; it is not a tuning value). Read that row's `--checks`: if one check carries it (`head_home` 85% → 98% is the suspect), take that check off the list and rerun once; else keep and report |
| Smokes row below 70% of the Foundry steadier row (different seed: only a gap that size counts) | Make the smoke a refill only: `"when": "!run.calms && run.nerve < 1"`, so the most held is 1; rerun that row once |
| Above 97% in every twin pair (one point is not felt) | Keep and report. Bot rules are the first suspect (`steadies` per night well under 1 = the bot rarely gets hurt enough to spend). If the bot does spend and it still does nothing, the option for the user is a second smoke a night (`run.calms < 2`); not applied by this plan |
| Steadier gap (Foundry − Annex) below +3.0 pp | Keep; **report to the user**. The gate is defined on the rows that do not steady and is unchanged |

4. ButcherHunt rerun → identical to base.

**If identity cannot be had for some row** (a bot shape the guards do not cover): that row may move only inside the gate rules (gate ≥ +3.0 pp, ≤ 2.0 pp per row), and not at all if G0 < +3.2: then stop and report.

**Rationale:** The gate has 0.56 pp of headroom or less; identity removes the question. The cost is stated in the docs: players who steady have an easier game than the table shows, by the amount the steadier rows measure.
**Verification:** V4, V5, V6.
**If this fails:** A reference row differs → find the first differing digest row, rerun it at `--runs 1` before and after, diff the logs: something is offered first, logged or rolled without a press. No "noise".

### Step 6: Docs

Do-Projex: Encouraged

**Objective:** C8 (text), C10.
**Confidence:** High
**Depends on:** Step 5

**Files:** `docs/rules.md` (§ Nerve: the pool, steadying, what takes the edge by group and what never does, including the sentence "Nerve never applies to Deal, Buy them out or selling" (moved here from the Deal plan, user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md), 1c-3), that it takes no time, that one point a night makes the choice of roll the decision, smokes for a second), `docs/balance.md` (§ Nerve: twin table at 4000 runs, Nerve spent and used per night, `--checks` lines for `flee`, `sneak`, `head_home`, `search` in twin and steadier rows, band verdict, steadier gap, "Neutrality: rows 0-N and digests unchanged"), `docs/testing.md` (rows, bots, `random_never`, `first_except` lists incl. `trader`'s, EF version; luck lines in digests by EF default), `docs/extending.md` (add-ons: `"adv": "night_expeditions:…"` value name, `unsteady`, `vars.nerve`, `random_never` for their own random rows), `README.md` (one feature line).

**Changes:** As listed, numbers from Step 5.
**Rationale:** —
**Verification:** V7.
**If this fails:** Fix forward.

---

## Verification Plan

### Deterministic Suite

Run from the EF repo unless noted; `<scratch>` outside both repos; UTF-8 output files.

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V0 | Step 0 | Step 0's commands | files written; G0, W0 recorded; `matched.py` exit 0 | no reference |
| V1 | C1-C5 | `dotnet run -c Release --no-build --project tools/EfSim -- lint ../NightExpeditions` | `0 error(s)`; warnings = W0 | syntax, text keys, parity |
| V2 | C3 | `rg -c '"adv": "val.steady"' ../NightExpeditions/ExpeditionFramework` and `rg -c '"unsteady": \{\}' ../NightExpeditions/ExpeditionFramework` | 21 each (`combat.json` 3, `events.json` 16, `kit.json` 2) | a check missed, added, or left without its clear |
| V3 | C5 | `python tools/rumour_keys.py`; `python tools/zoh_members.py` (NE root) | pass as at base | text-key side effects |
| V4 | C6, C7 | `... -- run ../NightExpeditions --runs 4000 --digest --tally --checks` → `new-run.txt`; `python ../NightExpeditions/tools/matched.py ../NightExpeditions/sim.json new-run.txt ref-table.txt ref-digest.txt` | `all checks passed`; exit 0; every reference row and digest identical; gate = G0; tally `steadies` > 0 only in the 6 new rows, `calms` > 0 only in the smokes row | an old row moving; the feature unused |
| V5 | C8 | `matched.py` output has the "steadier gap (information)" block | present, 2 pairs | tool edit missing |
| V6 | C9 | ButcherHunt run → `new-bh.txt`; `git diff --no-index --stat base-bh.txt new-bh.txt` | no differences | add-on rows moved |
| V7 | C10 | `rg -n "Nerve" docs/rules.md docs/balance.md docs/testing.md docs/extending.md README.md` (NE root); `rg -n "Nerve never applies" docs/rules.md` | ≥ 1 hit each; 1 hit in § Nerve | missing docs; the Deal exclusion unstated |
| V8 | C3 (edge waits and is spent) | in `new-run.txt` tally: per steadier row `steadied_used` ≤ `steadies`, and `steadies` − `steadied_used` < 1.0 | holds | an edge spent by nothing, or cleared without a roll |
| V9 | C11, Step 0b | after change 1: `git diff --no-index --stat base-run.txt odds-run.txt` (and ButcherHunt); ~~after change 3: the same on the two files with digest lines removed, then `matched.py … ref-table.txt`~~ (superseded 2026-12-02: no change 3); `rg -c "Luck:"` on a `--runs 1` NE log | first diff empty; ~~second diff empty with digests removed and non-empty with them; `matched.py` exit 0, gate = G0~~; `Luck:` count > 0 | display touching dice or log; ~~luck line changing an outcome~~ EF default missing from the build |
| V9 | builds | `dotnet build -c Release -p:InstallDir="<scratch>\\"` (NE root; plain and `-p:SelfTests=true`) | both succeed | packaging break |

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| ja / zh lines | C5 | The user reviews them |
| In the game: one more button reads as a choice, not clutter; the steadied odds on an eligible button are clear | C1-C3 | Needs the running game; not launched by this plan |
| `balance.md` prose matches its table | C8 | Prose against numbers |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| C1, C2, C4 | V1 | loads clean |
| C3 | V2, V8 | 21 and 21; edge spent only by a roll |
| C5 | V1, V3 | parity clean |
| C6 | V4 | identical, gate = G0 |
| C7 | V4 | offered, tallied |
| C8 | V5, V7 | present |
| C9 | V6 | identical |
| C10 | V7 | present |

---

## Rollback Plan

1. Before close: `projex-abandon`.
2. After merge: revert the squash commit. Nothing is written to saves or memory.

---

## Revision Log

- **2026-11-29:** Two user decisions. (1) "Nerve should starts at 1": the pool starts at 1, not 3; a smoke still gives +1 once a night in a quiet room, so the most is 2. (2) Steadying is free: `"turn": false`, no enemy turn and no `after_action`; Nerve is the whole cost. Changed: Summary, § Form (cost in time; the trap paragraph is now the reason it is free), § Pool and smokes, C1, C2, Step 1 (`"nerve": 1`, `"turn": false`, comments), Step 3 (`ne_action_steady_info` wording in en / ja / zh), Step 4 (steadier rules: hold the one point for the way out, steady when hurt in any scene including fights; only a smoke's second point goes to an event), Step 5 (band 70% to 97%; "lower the pool" removed, 1 is fixed; levers are the eligible list, a refill-only smoke, and a second smoke as a user option), Step 6, Risks, Decisions. Unchanged: the 21 eligible checks, the identity strategy, the rows, the open item on showing steadied odds before spending (held).
- **2026-11-29:** User chose the status form. Steadying gives the player a real status `steadied` (shown as `ne_status_steadied` in the status row) instead of a run variable; `val.steady` and `unsteady` read and clear the status; the button gains a second info line with a rule of thumb; the per-button what-if is resolved as rejected (no EF addition). Found while doing this: NE already has a status `steady` ("STEADY +2 shots"), so the new id is `steadied` and the English texts are STEELED / *Steel yourself* (Decisions). Text keys 8 → 9. Checked the EF tiers plan: its `ef_roll_vs_adv` note already shows both dice and the kept one, so that plan is not revised. Unchanged: pool of 1, free steadying, smoke once a night, the 21 checks, bot rules (they never read the flag), band, rows, identity strategy (named bots never steady, so the status is never given in an old row).
- **2026-11-29:** Follows the EF plan's two display additions (user: "Can we always show dice rolls?", "luck should be shown in 'it happened' style log"). New Step 0b turns on `"odds": "dice"` (digests proven identical) and `luck.show` (table identical, digests re-referenced), C11, V9; C6 and C9 now name which reference each part is compared with. The button's second info line is restated in dice terms and the percent rule of thumb is dropped. Steadied buttons read "N+ on either of 2d20". The user also confirmed the English name *Steel yourself* / STEELED: the plan's prose now uses it throughout (ids unchanged), and the naming decision is marked resolved. Unchanged: everything else.
- **2026-12-02:** Rulings from the decisions interview. (1) Luck line **on by EF default** in every pack: the opt-in is redundant. Step 0b change 3, its separate commit, its Rationale and failure line marked superseded; Step 0's reference (already carrying luck lines) is the digest reference throughout (C6, C9, Overview, Step 0); C11 drops the `show` key; A1 confirms the default; V9 reworded. (2) Luck per die under `adv`: confirmed (Context, Decisions). (3) Nerve never applies to Deal, Buy them out or selling, moved here from the Deal plan: § Which checks (Talk and trade row, count line), C10, Step 6 `rules.md`, V7, Decisions. (4) Sim bot `trader` (Deal branch, merges first): conditional guard in Step 4 (its `first_except` list gains `steady`, `calm`), Estimated Changes, Current State, Dependencies, A6, C6, Step 6 `testing.md`, Risks. ja / zh tier words (大失敗 / 完美) are EF texts this plan does not override: no change here. Unchanged: pool, free steadying, smoke, the 21 checks, bots, rows, band, identity strategy. Trigger: user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md).

---

## Notes

### Split verdict

`No split — heuristic tripped but steps tightly coupled (rationale: seven short pack-data steps in one scope; the action, its 21 call sites, its text and its sim rows are one deliverable verified by one run).`

### Risks

- **The table understates players who steady:** by design; steadier rows, band and information gap say by how much.
- **One point is thin:** many nights it is spent on one `flee` and that is all the player sees of the system. Intended at this value (user); the steadier rows and the 97% line say whether it is felt. The smoke is the only way to a second.
- **Free in a fight is the strong form:** the edge is bought at the moment of need, so Nerve's worth concentrates on get-away rolls. Named sim players still never steady, so the gate rows are untouched; the steadier rows carry the whole effect.
- **`head_home` steadied:** DC 4 goes from 85% to 98%. Intended: the point kept for the way out is the choice; Step 5 drops `head_home` from the list if it alone breaks the band. Measured in `--checks`.
- **A forgotten `after`:** an eligible check without `unsteady` would keep the edge forever. V2 counts both keys; V8 checks spending.
- **Random and `first_except` bots:** identity rests on the two guards in `sim.json` (`trader` included once Deal has merged: Step 4). An add-on's random rows need the same key.

### Decisions for the user (defaults chosen)

- Resolved (user): steadying is free, in a fight and out of one (`"turn": false`). Nerve is the only price.
- Smokes: once a night, quiet rooms only, may take the pool to 2.
- Resolved (user): no "steadied: N%" what-if on the 21 buttons, and no EF addition for it. Rejected in favour of the status form: the rule lives on the status and on the *Steel yourself* button in dice terms; once steadied the buttons read "on either of 2d20".
- Resolved (user): the English name is *Steel yourself* / STEELED. (Considered: COMPOSED, or renaming the old "STEADY +2 shots".)
- The status has no info text of its own (EF has none for statuses). If the user wants hover text on statuses, that is an EF feature for a later plan, not this one.
- Resolved (user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md)): luck works on each die of a steadied roll (EF); the luck line is on by EF default, so this plan no longer opts in (Step 0b change 3 superseded).
- Resolved (same ruling, 1c-3): Nerve never applies to Deal, Buy them out or selling; `rules.md` § Nerve says so (Step 6), not the Deal plan.
- Applied from the user's answers: Nerve pool accepted, starting at 1 (user); no luck scaling; hidden luck rule kept (follow-up in the memo); social checks unchanged.

### Open Questions

- None blocking.
