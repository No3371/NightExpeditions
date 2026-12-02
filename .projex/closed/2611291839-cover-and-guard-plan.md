# Cover and guard: cover is for shots, a blade in hand turns blows aside

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request. User: "Also I think we should give melee weapons another uses, blocking melee attacks, while nerfing falling in cover against incoming melee attack."
> **Related Projex:** 2611291839-dual-attack-plan.md (NE sibling, lands after this: dual swing reads `opened`, guard reads a second blade) | 2611291839-dual-hand-items-plan.md (EF; not needed here) | 2611291839-guard-dual-rebalance-plan.md (ButcherHunt, downstream: re-measures his fight) | 2611291403-tight-rooms-plan.md (lands first: `cover` already not offered in tight rooms; guard is the tight-room defence) | 2611291818-steady-nerve-plan.md, 2611291759-margin-tiers-plan.md (land first or after: they leave attacks, `cover` and enemy attacks untouched) | 2611290350-melee-purpose-proposal.md (M10 "step inside the swing": a guard is its defensive twin) | 2611291649-per-enemy-distance-plan.md (closed into master 4350b97: `self.close` is what "up close" reads)
> **Worktree:** Yes
> **Log:** 2611291839-cover-and-guard-log.md
> **Completed:** 2026-12-03
> **Walkthrough:** 2611291839-cover-and-guard-walkthrough.md
> **Auto-Close:** Yes

---

## Summary

Three rule changes, all pack data:

1. **Cover stops shots, not blows.** Against a blow from an enemy **close** to you, cover's +4 defence is gone: you
   defend as if standing in the open (user ruling 2026-12-02: 0 extra; ~~−2 on top~~ superseded). Against shots, and
   against anything from an enemy at range, cover is unchanged (+4 defence, +1 to your shots, 2 enemy turns).
2. **Guard** (new tactics action, takes the turn): with a melee weapon in hand while anyone is close, you **roll to
   set yourself** (user ruling 2026-12-02): d20 vs a DC set by the weapon's length — reach 6+ **DC 6** (75%, the cap), reach 5
   **DC 9** (60%), shorter or a d3 weapon **DC 13** (40%) (user follow-up 2026-12-02; ~~6 / 8 / 11~~ superseded); a long weapon in a tight room counts as reach 5 — dice shown on the
   button. On a pass, until the enemies' turn is over, every blow from a close enemy rolls against your defence **+4**
   (+1 more with a second melee weapon in hand). ~~+5 long weapon; +3 d3 weapon~~ (superseded: length sets the DC).
   Guarding steps out of cover, pass or fail. Guns and fists can't guard.
3. **A block opens them.** A blow the guard turned (it would have landed without it) leaves that enemy **opened**:
   your next swing at it gets +3 to hit, through its next turn.

Bots learn the new rule (cover only against an aimed shot; guard against a telegraphed heavy blow, on the same coin
flip). Every row moves, so the plan measures in four ordered runs and has a back-out ladder for the Foundry-over-Annex
gate (≥ +3.0 pp).

**Scope:** NE repo: `ExpeditionFramework/{combat,rules,areas}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `docs/{rules,melee,balance,extending,testing}.md`.
**Estimated Changes:** 3 pack files (1 action with a check, 2 statuses, 7 values, `enemy_attack` dc + miss branch, `charge` and close-in line, 1 info on `cover`, 1 on `melee`, 1 HUD part, `melee_mod` term), 10 text keys × 3 locales, `sim.json` (8 bot rules edited, 7 added — 9 and 8 with `trader` once Deal has merged — 2 bots, 4 rows, `expect.offered`), 5 docs.

### Settled decisions

| Decision | Choice | Why |
|---|---|---|
| Form of the block | **An action, Guard, that takes the turn** | NE's fight is intent-driven: the HUD shows each enemy's next move (`heavy` is telegraphed and `interruptible`), so the player's answer belongs on the player's turn, as `cover` against `aimed_shot` does. A **passive** chance by reach was rejected: every gun kit carries a knife in hand, so it would buff every row invisibly, with no decision. A **reaction** (prompt mid-enemy-turn) was rejected: EF has no pause inside the enemies' turn; it would be engine work for what one action already says |
| How long | The coming enemies' turn (`turns: 1` on the player: given on the player's turn, counted down after the enemies act) | One stance for one read of the tell. It covers **both** of the Butcher's two blows and a pack of rats alike. Cover keeps two turns because it is the slower, broader tool |
| How the block is rolled | **A guard roll on the player's turn, then the blow as before** (user ruling 2026-12-02: "roll to guard"): pressing Guard rolls d20 vs `val.guard_dc` once; each blow then rolls against defence + guard. ~~The enemy's own attack roll only~~ (superseded) | The guard roll comes before any blow, so the button shows its dice as cover's does; a fight where nobody guards still draws exactly the dice it drew before. A block roll per blow stays rejected: two rolls per blow, and no button could show its odds (it depends on the attacker) |
| What a block does | **Negates** the blow (it misses) and **opens** the attacker (+3 to your next swing at it) | Halving was rejected: a halved blow still crits and bleeds and the log can't say what happened. The counter is what makes a guard a melee job rather than a second cover, and it pays only with a blade (a swing), never a gun |
| Which blows | `val.melee_blow`: an attack with no ranged delivery tag (`projectile`, `beam`, `spray`, `thrown`) that is a damage form (`blunt`, `cut`, `pierce`, `natural`) or comes from a `melee_style` enemy; and the enemy is **close** (`self.close`) | Reads the attack, not the enemy, so the crane operator's hook (blunt, heavy, from a `ranged_style` boss) is a blow and a scavenger's zip gun isn't. Another pack's enemy without attacks falls back on its `melee_style` tag. "Close" is per-enemy distance: a melee enemy can only strike once close (`enemy_attack` spends a far turn closing) |
| Cover against a close blow | **+4 lost, nothing more** (`val.cover_blow` = 4 taken off; user ruling 2026-12-02: "cover just stops helping"). ~~+4 lost and −2 more (6 taken off)~~ superseded | The user: "a close melee enemy ignores cover… might even be worse". The user ruled 0 (the plan's own fallback, now the design). Cover against a brute on you is still a wasted +4 the player can see coming (the `charge` label and the pinned line) and answer with Guard. ~~Worse rather than nothing; L1 softens it to 0~~ (superseded: L1 retired) |
| Cover's `turns: 2` | **Kept** | Cover is now a shot-only tool; ranged enemies never move, so two turns still pays for a turn spent at DC 6. The second turn is where the new risk sits (a brute arrives): cover stops helping there, telegraphed by `charge`. One turn was rejected: a turn of +4 against one shooter rarely beats shooting |
| Guard values | Base 4; a second melee weapon in hand +1. ~~reach ≥ 6 +1 (not in a tight room); melee die ≤ 3 −1~~ (superseded 2026-12-02: length sets the roll's DC, next row) | 4 matches what cover gave against blows before, so a blade-holder whose guard holds is where a cover-taker was; two blades parry with the off hand |
| Guard roll (user ruling 2026-12-02: "melee length should be factored in") | d20, no mod, vs `val.guard_dc`: reach ≥ 6 outside a tight room **DC 6** (75%, the cap); reach 5, or a long weapon in a tight room, **DC 9** (60%); reach ≤ 4 or a d3 weapon **DC 13** (40%) (user follow-up 2026-12-02: "Spread it more, with long 75% as the cap"). ~~DC 8 (65%) / DC 11 (50%), proposed default~~ superseded | Longer weapon, easier to get between you and a blow. DC 6 is cover's, so a bar guards as surely as a crate covers; the combat knife every gun kit carries (reach 5) sits in the middle, a little better than a coin flip; a shiv, stun gun or short blade fails more often than it holds. A tight room takes the bar's edge as it takes the swing's (NE's reach-6 long-weapon line). A guard that always held, with length in its bonus (first draft), was overruled |
| Where it's offered | `any_enemy(target.close)`, a melee weapon in hand; in every room, tight ones included | Nobody close, no blow can land. Tight rooms take `cover` away, so Guard is the cramped room's defence (and pistols and knives its weapons) |
| Steps out of cover | Guard clears `cover`, before its roll (a failed guard has still stood up) | Guard and cover can't stack, and cover's lost +4 against a blow is answered by standing up to meet them |
| Nerve, tiers, advantage | None on Guard's roll (preparation, like `cover`: no `steady` edge keys, stays binary); cover keeps no edge. ~~(no check)~~ superseded | Steady-nerve: preparation actions take no edge. Margin-tiers: enemy attacks stay binary |

### Interactions

| With | Effect |
|---|---|
| Per-enemy distance | "Close" is `self.close` of the attacker. A ranged enemy you rushed is close, but its shot is not a blow: cover still works on it. Fall back (everyone far) ends every close blow, so Guard is no longer offered |
| `heavy` / `interruptible` tells | A heavy blow (+2 to hit, double damage) is the bots' and the player's main reason to guard. Guard does not interrupt; `after_hit` stagger (hit of 3+) still does |
| Butcher (ButcherHunt) | His two blows each roll against the guard; each block opens him. `bh_inside` (step inside the swing) is the attacking answer and keeps its numbers; it reads `night_expeditions:melee_mod`, so an opened Butcher is +3 to it too. His fight is re-measured in `2611291839-guard-dual-rebalance-plan.md` |
| Plated enemies | Their blows are weak (+0 / +2, d2); guarding them is a waste of a turn and the bots never do (they don't telegraph `heavy`) |
| Tight rooms | No cover; everyone close; Guard offered; a long weapon guards at DC 9, not 6 |
| `exposed` (−1 defence after a swing) | Unchanged; you can't swing and guard in one turn |
| Dual attack (sibling; Escalated for rewrite 2026-12-02) | Two melee weapons in hand: Guard +1; an opened enemy is +3 to every swing of a dual (mixed gun + blade pairs now allowed: their one swing) |

---

## Objective

### Problem / Gap / Need

Cover covers everything, so against a brute it is the same answer as against a sniper, and a melee weapon has no
defensive job. The user wants blocking with a melee weapon and cover weakened against blows.

### Success Criteria

- [ ] C1: `enemy_attack`'s dc is `player.defense - val.cover_blow + val.guard_vs`; `val.melee_blow`, `val.close_blow`, `val.cover_blow`, `val.guard_def`, `val.guard_dc`, `val.guard_vs`, `val.blocked` exist as in Step 1 (`cover_blow` takes 4, not 6).
- [ ] C2: `guard` is offered exactly when a melee weapon is in hand and an enemy is close, takes the turn, clears cover, rolls d20 vs `val.guard_dc` with its dice on the button; on a pass gives `guarding` (1 turn) and stores `run.guard_def` and `run.$guard_weapon`; on a fail says `ne_guard_fail`.
- [ ] C3: A blocked blow says `ne_guard_block`, plays the block sound, and gives the attacker `opened` (2 turns); `melee_mod` reads `+3` against an opened target; the melee button shows `ne_info_opened`.
- [ ] C4: A miss into cover says `ne_enemy_miss_cover` only for a blow that cover still stops (`!val.close_blow`); a melee enemy closing on a player in cover says `ne_cover_pinned`; `cover` shows `ne_action_cover_info`; the HUD shows `ne_status_guard` while guarding.
- [ ] C5: 10 text keys in en, ja, zh, same line numbers, native text; lint `0 error(s)`, warnings unchanged.
- [ ] C6: Bots as in Step 5; `expect.offered` includes `guard`; the 4 new rows run; tally `guards`, `blocks` non-zero in rows with a blade and 0 in knife-less rows.
- [ ] C7: `matched.py` gate ≥ +3.0 pp at `--runs 4000` after Step 5 (or the ladder applied and recorded); the four measurement runs (M0-M3) recorded in the log with gate and the largest row moves.
- [ ] C8: Docs: rules.md (Fighting: cover, guard, opened), melee.md (§ Guard with the weapon table), extending.md (`enemy_attack`: which attacks are blows; cover and guard terms), balance.md (§ Cover and guard + every table refreshed from the final run), testing.md (rows, bots, tally).
- [ ] C9: ButcherHunt `run . --with ../NightExpeditions --digest` still passes its checks (numbers move; re-measure is the ButcherHunt plan's).

### Out of Scope

- Dual attack (`2611291839-dual-attack-plan.md`). The Butcher's numbers and bot (`2611291839-guard-dual-rebalance-plan.md`).
- An intent read in EF (proposal M11); a riposte action (M10).
- Making `cover` unavailable while someone is close: kept offered, its info line says what it does (no help against a blow up close).

---

## Context

### Current State (NE `master` 4350b97 + later projex revisions; re-read at Step 0)

- `enemy_attack` (`ExpeditionFramework/combat.json:107-141`): far `melee_style` → `self.close = 1`, `ne_do_charge`; else check `die 20`, `mod self.attack + (kind 1: +2, kind 2: +5)`, `dc player.defense`, `fail_at 1`; success: harm, lines, `enemy_hit_sound`, `hurt`, bleed; failure: `cases` (`player.in_cover` → `ne_enemy_miss_cover`; attack miss; `{self}_miss`), `enemy_miss_sound`, block sound when `player.in_cover` (`:137`).
- `cover` (`combat.json:314-327`): d20 vs DC 6; success status `cover`; failure clears it. Status `cover` (`rules.json:844`): `turns 2`, `defense +4`, `shot_mod +1`, `in_cover 1`. Cleared at `combat_start` (`:420`) and `combat_end` (`:472`).
- `exposed` (`rules.json:845`): from `start_swing`, `turns 1`, defence −1.
- `melee` (`combat.json:258-275`): `uses` best `#melee #in_hand` (limit 1), check `melee_bonus + val.melee_mod + val.melee_reach` vs `val.defense`. `melee_mod` (`rules.json:104`): `val.sick + player.hit_mod - (!target.close || run.rushing ? 2 : 0)`.
- `charge` intent (`combat.json:547-553`): `self.close = 1`, `ne_do_charge`.
- Player defence 12 (`areas.json:130`). Enemy attack 0-6, so a plain blow lands 40-75%, a heavy one 50-85%.
- HUD third row (`areas.json:251`): `player.in_cover` → `ne_status_cover`.
- Turn order (EF `docs/run-flow.md` § The enemies' turn): player acts → each enemy acts, its `turns` statuses tick → **then** the player's `turns` statuses tick → new intents. So a 1-turn player status given on the player's turn covers exactly the next enemies' turn; a status given to an enemy during its own move needs `turns: 2` to reach the player's next action (as `braced`).
- Bots (`sim.json:193-433`): 8 bots (`careful` `shooter` `coder` `greedy` `delver` `finisher` `doser` `doser_p`) each have `val.intent_ends.heavy + val.intent_ends.aimed_shot > 0 && player.in_cover == 0 && val.coin → cover` (lines 199, 227, 254, 283, 311, 342, 377, 412). Every gun kit carries a combat knife in hand (cells 5, reach 5: guard DC 9). NE branch `projex/2611300304-trade-deal` (Deal; merges before this plan) adds a 9th bot, `trader`, with the same cover, plated and combat rules.
- Gate: `tools/matched.py` +3.72 pp (post-distance, `docs/balance.md:57`). Annex rows must be paired or `EXCLUDED`; appended Sump/Foundry rows need nothing.
- `hurt` has a param `blow` (marks an enemy's blow for the painkiller): values here are named `melee_blow` / `close_blow` to stay apart.
- Attack tags (planning dump of `enemies.json`): every `ranged_style` attack carries a delivery tag except the crane operator's `hook` (`blunt`, `heavy`); every `melee_style` attack has a damage form or `burn` (welder, scrap boss lance: covered by the `melee_style` fallback).

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/rules.json` | values, statuses | 7 values; `guarding`, `opened`; `melee_mod` +3 term |
| `ExpeditionFramework/combat.json` | fight kit | `enemy_attack` dc + miss branch + pinned line; `guard` action; `cover` info; `melee` info; `charge` pinned line |
| `ExpeditionFramework/areas.json` | HUD | guarding part |
| `Localization/{en,ja,zh}.csv` | text | 10 keys |
| `sim.json` | sim | bot rules, 2 info bots, 4 rows, tally, offered |
| `docs/*.md` | docs | rules, melee, extending, balance, testing |

### Dependencies

- **Requires:** NE per-enemy distance (master 4350b97 ✓). NE `2611291403-tight-rooms-plan.md` closed (for `room.tight` in `guard_def`; if it has not landed, drop that term and record it). Serialize with `2611291818-steady-nerve-plan.md` and `2611291759-margin-tiers-plan.md` (same files: `combat.json`, `rules.json`, `sim.json` bot lists, `docs/balance.md`); recommended after them.
- **Blocks:** `2611291839-dual-attack-plan.md` (reads `opened` and the guard term); ButcherHunt `2611291839-guard-dual-rebalance-plan.md`.

### Constraints

- Pack data only. Text native in en, ja, zh with identical placeholders and the same line numbers.
- JSON comments name the rejected alternative (pack convention); no projex ids in comments.
- Gate ≥ +3.0 pp. NE shows dice, not percentages, once steady-nerve's Step 0b turned on EF `"odds": "dice"`: no `%` in new text.

### Assumptions (verify in Step 0)

- A1 Distance read: `self.close` in `enemy_attack` (master ✓ at planning).
- A2 `run.total` holds the enemy's roll total in `enemy_attack`'s `failure` (EF sets `run.natural` / `run.total` before outcomes).
- A3 `attack.#TAG` reads inside `enemy_attack` (it runs inside the intent's `do`, EF `docs/combat.md` § Reading it).
- A4 A status `to: "self"` from inside an enemy's `do` lands on that enemy (NE `brace` does it).
- A5 `val.intent_ends.heavy` counts enemies whose intent is `heavy` (ef-sim bot read, EF `docs/testing.md`). ButcherHunt's `bh_two_blows` ends in `blows`; its own plan adds that rule.
- A6 Row count and bot names at Step 0 (tight-rooms, steady-nerve add rows and bots; renumber).
- A7 Tight rooms' `room.tight` exists (Dependencies).
- A8 `uses.order` sorts ascending (EF `Select`: `OrderBy`), so `"order": "val.guard_dc"` picks the easiest guard in hand.
- A9 Reach of each melee weapon in melee.md's table (debug panel's "log melee weapon facts"): sets its guard DC band. Known at planning: crowbar, stun baton, combat machete 6+; combat knife 5.

### Impact Analysis

- **Direct:** every fight with a close blow (14 of 18 regulars, counting the stranger, peddler, Commissary guard and rival, and 7 of 15 bosses are `melee_style`; the crane operator's hook is a blow too).
- **Adjacent:** add-ons calling `night_expeditions:enemy_attack` (ButcherHunt): inherit cover/guard. Packs replacing `values.melee_mod` must keep the `opened` term (extending.md says so).
- **Downstream:** balance tables, ButcherHunt numbers.

---

## Implementation

### Overview

Step 0 baselines and the M0 run. Steps 1-4 the rules (with M1 after the cover change alone, on the old bots). Step 5
bots (M2) and guard (M3). Step 6 text, 7 docs.

### Step 0: Worktree, base, M0

**Objective:** Isolate; reference outputs.
**Confidence:** High
**Depends on:** Dependencies met

**Files:** none (`<scratch>` = session scratchpad `dual-block-cover/ne-guard/`).

**Changes:** `projex-worktree` → `<work-root>`; ef-sim built from EF `main`; `ef run ../NightExpeditions --runs 4000 --digest --tally | Set-Content -Encoding utf8 <scratch>/m0.txt`; `python tools/matched.py sim.json <scratch>/m0.txt` → G0. Grep A1-A7.

**Verification:** V0.

**If this fails:** gate already < +3.0 at M0 → status `Blocked`, report (someone else moved it).

---

### Step 1: Values and statuses

**Objective:** C1 groundwork.
**Confidence:** High
**Depends on:** Step 0

**Files:** `ExpeditionFramework/rules.json`

**Changes:**

```json
// values, after "melee_reach":
// A blow is an attack made in arm's reach: no ranged delivery tag, and a damage form or a melee-style enemy (an
// enemy of another pack with no attacks falls back on its tag). Read from the attack rather than the enemy, so a
// ranged boss's hook is a blow and a scavenger's zip gun is not.
"melee_blow": "!(attack.#projectile || attack.#beam || attack.#spray || attack.#thrown) && (self.#melee_style || attack.#blunt || attack.#cut || attack.#pierce || attack.#natural)",
"close_blow": "val.melee_blow && self.close",
// Cover stops shots, not a blow from someone on you: its +4 is gone, as if standing in the open. Taking 2 more was
// rejected: a crate against a brute is a wasted turn, not a trap on top.
"cover_blow": "player.in_cover && val.close_blow ? 4 : 0",
// What a held guard adds against a close blow, read when the guard comes up (run.guard_def keeps it for the enemies'
// turn). 4 is what cover gave against blows before; a second blade parries.
"guard_def": "4 + (carried(#melee+in_hand) >= 2 ? 1 : 0)",
// The roll to get the guard up, by the weapon's length: a bar (reach 6+) goes between you and a blow as surely as a
// crate covers (cover's DC 6), a knife's length less so, a short blade or a d3 weapon fails more often than not. A tight room
// takes the bar's edge as it takes the swing's. A guard that always held, with length in its bonus, was rejected:
// length decides whether the weapon gets there at all.
"guard_dc": "item.reach >= 6 && !room.tight ? 6 : item.reach >= 5 && val.expedition_framework.melee_sides > 3 ? 9 : 13",
"guard_vs": "player.guarding && val.close_blow ? run.guard_def : 0",
// The guard turned it: it would have landed without the guard. A natural 1 misses by itself.
"blocked": "val.guard_vs > 0 && run.natural > 1 && run.total >= player.defense - val.cover_blow",
```

```json
// melee_mod. Before:
"melee_mod": "val.sick + player.hit_mod - (!target.close || run.rushing ? 2 : 0)",
// After (+3 at an enemy your guard opened):
"melee_mod": "val.sick + player.hit_mod - (!target.close || run.rushing ? 2 : 0) + (target.opened ? 3 : 0)",
```

```json
// statuses, after "exposed":
// One enemies' turn: given on the player's turn, it ticks after the enemies act. Cover lasts two; a guard is a read
// of the coming blow, not a place to stay.
"guarding": { "name": "ne_status_guard", "turns": 1, "stats": { "guarding": 1 } },
// Given during the attacker's own move, so 2: it ticks once right after that move and lasts through your next action.
"opened": { "name": "ne_status_opened", "turns": 2, "stats": { "opened": 1 } },
```

(No `room.tight`: drop that factor, A7.)

**Rationale:** every rule in named values, so `enemy_attack` stays readable and add-ons can read them.

**Verification:** V1 (lint).

**If this fails:** revert the file.

---

### Step 2: `enemy_attack` reads cover and guard; the pinned line

**Objective:** C1, C3, C4.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/combat.json`

**Changes:**

```json
// enemy_attack, close-in branch. After the existing two effects add:
{ "if": { "when": "player.in_cover", "then": [ { "say": { "text": "ne_cover_pinned", "args": ["self.name"], "tone": "bad" } } ] } }
// (same three lines appended to the "charge" intent's do)

// The check. Before:
"die": 20, "mod": "...", "dc": "player.defense", "fail_at": 1,
// After:
"die": 20, "mod": "...", "dc": "player.defense - val.cover_blow + val.guard_vs", "fail_at": 1,

// failure. Before:
{ "say": { "cases": [
  { "when": "player.in_cover", "text": "ne_enemy_miss_cover", "args": ["self.name"], "tone": "enemy" },
  ...
{ "enemy_miss_sound": {} },
{ "if": { "when": "player.in_cover", "then": [ { "sound": { block_1 / block_2 } } ] } }
// After:
{ "say": { "cases": [
  { "when": "val.blocked", "text": "ne_guard_block", "args": ["self.name", "run.$guard_weapon"], "tone": "good" },
  { "when": "player.in_cover && !val.close_blow", "text": "ne_enemy_miss_cover", "args": ["self.name"], "tone": "enemy" },
  ... (unchanged) ...
] } },
{ "enemy_miss_sound": {} },
{ "if": { "when": "val.blocked || (player.in_cover && !val.close_blow)", "then": [ { "sound": { block_1 / block_2, unchanged } } ] } },
{ "if": { "when": "val.blocked", "then": [
  { "status": { "to": "self", "id": "opened" } },
  { "add": { "var": "run.blocks", "value": 1 } }
] } }
```

Comment above the dc: "Cover's and a guard's terms live in values (cover_blow, guard_vs) so an add-on intent that
calls this effect gets both; one that rolls its own attack against player.defense keeps cover's flat +4."
Comment on `run.blocks`: read only by the ef-sim tally.

**Rationale:** one roll as today; the outcome lines tell blocked from missed.

**Verification:** V1; V3 (grep); M1 after Step 3.

**If this fails:** revert the file.

---

### Step 3: Cover's info; M1 (cover nerf on the old bots)

**Objective:** C4; measure the nerf alone.
**Confidence:** High
**Depends on:** Step 2

**Files:** `ExpeditionFramework/combat.json`

**Changes:** `cover` gains `"info": [ { "text": "ne_action_cover_info" } ]` (the dice line still follows).
Do Step 6's CSV edits first (the run reports missing text otherwise), then run M1 as M0. The log records one line per
run, `M<n> gate <G> pp; largest KO moves <row: a → b>, ...`.

**Verification:** V4 (M1 recorded).

**If this fails:** M1 gate < +3.0 → continue (bots and guard follow); the gate binds at M3.

---

### Step 4: The Guard action, the opened info, HUD

**Objective:** C2, C3, C4.
**Confidence:** High
**Depends on:** Step 1

**Files:** `ExpeditionFramework/combat.json`, `ExpeditionFramework/areas.json`

**Changes:**

```json
// fighting kit, after "cover":
{
  "id": "guard",
  "label": "ne_action_guard",
  "info": [ { "icon": "item" }, { "text": "ne_action_guard_info", "args": ["item.name", "val.guard_def"] } ],
  "group": "tactics", "in": "combat",
  // A blade or a bar takes a blow; a gun and bare hands don't. Nobody close, nothing to take.
  "when": "any_enemy(target.close)",
  // The easiest guard in hand: the longest weapon.
  "uses": { "select": { "all": ["#melee", "#in_hand"] }, "order": "val.guard_dc", "limit": 1 },
  // Standing up to meet them leaves cover whether or not the guard comes up in time.
  "do": [
    { "clear_status": { "to": "player", "id": "cover" } },
    { "add": { "var": "run.guards", "value": 1 } }
  ],
  // Getting the weapon there in time; its dice show on the button as cover's do. No Nerve edge and no tiers: a guard
  // is preparation, as cover is. A guard that always held was rejected: the length of what you hold should matter.
  "check": {
    "die": 20, "dc": "val.guard_dc",
    "success": [ { "win_cue": {} },
      { "set": { "var": "run.guard_def", "value": "val.guard_def" } },
      { "set_text": { "var": "run.$guard_weapon", "value": "item.name" } },
      { "status": { "to": "player", "id": "guarding" } },
      { "say": { "text": "ne_guard_up", "args": ["item.name"], "tone": "good" } }
    ],
    "failure": [ { "fail_cue": {} },
      { "say": { "text": "ne_guard_fail", "args": ["item.name"], "tone": "bad" } }
    ]
  }
}
// melee: info gains { "when": "target.opened", "text": "ne_info_opened", "tone": "good" }
```

`areas.json` HUD third row, after the cover part: `{ "when": "player.guarding", "text": "ne_status_guard", "tone": "good" }`.

`combat_start` / `combat_end`: add `{ "clear_status": { "to": "player", "id": "guarding" } }` beside the cover clears
(a turns-only status is kept into the next fight otherwise; see the drug statuses' comment).

**Rationale:** the check is the user's "roll to guard" (2026-12-02), on the player's turn so its odds sit on the button; each blow is still its own roll. `order` picks the easiest guard. `run.guards` counts presses, `run.blocks` blocks. ~~no `check`: the stance always holds~~ (superseded).

**Verification:** V1, V3.

**If this fails:** revert.

---

### Step 5: Bots, rows, tally; M2 and M3

**Objective:** C6, C7.
**Confidence:** Medium (balance)
**Depends on:** Steps 1-4

**Files:** `sim.json`, `tools/matched.py` (only if rows are renumbered by Step 0's A6 — no new Annex rows here)

**Changes:**

- In the 8 bots, the cover rule's condition becomes `val.scene.combat && val.intent_ends.aimed_shot > 0 && player.in_cover == 0 && val.coin`.
- **M2:** run; record gate, top moves (the bots now take cover only against aimed shots).
- In 7 bots (all but `shooter`, the pure gun policy), right after the cover rule:
  `{ "when": "val.scene.combat && val.intent_ends.heavy > 0 && player.guarding == 0 && val.coin", "pick": ["guard"] }`.
- If `trader` exists in `sim.json` (Deal merged): apply the same cover-rule edit and the guard rule to it (9 and 8 bots).
- Info bots: `careful_oldcover` (= `careful`, cover rule as before Step 5: heavy + aimed) and `careful_noguard` (= `careful` after the cover edit, no guard rule).
- Rows appended: Foundry `smg-5med` seed 1092 with `careful_oldcover` and with `careful_noguard` (twins of the Foundry SMG careful row); Sump `knife` seed 999 with each (twins of the Sump knife careful row). No Annex rows: `matched.py` unchanged.
- `tally` += `guards`, `blocks`. `expect.offered` += `guard`.
- **M3:** run; `matched.py` gate. Ladder if < +3.0, in order, re-measuring after each, stopping on PASS:
  ~~L1 `cover_blow` 6 → 4~~ (retired 2026-12-02: 4 is now the design; never back above 4). L1 guard DCs one step
  (6/9/13 → 6/8/12: long stays DC 6, the user's 75% cap; or 7/10/14 if the knife rows gained; ~~6/8/11 → 5/7/10, or
  7/9/12~~ superseded 2026-12-02); L2 `guard_def` base 4 → 3; L3 status `Escalated` with M0-M3
  and L1-L2 numbers.

**Rationale:** bots play the rule a reader of the docs would; `shooter` stays the gun-only control; the info rows split the nerf from the guard.

**Verification:** V5, V6, V7.

**If this fails:** ladder; never weaken the gate.

---

### Step 6: Text

**Objective:** C5.
**Confidence:** High
**Depends on:** Steps 2-4

**Files:** `Localization/en.csv`, `Localization/ja.csv`, `Localization/zh.csv` (append the 10 keys after the last line, same order in all three)

| Key | en | ja | zh |
|---|---|---|---|
| `ne_action_guard` | Guard | 構える | 架势格挡 |
| `ne_action_guard_info` | {0}: turns blows aside this turn (+{1}) | {0}：この手番の近接攻撃を受け流す（+{1}） | {0}：本回合格挡近身攻击（+{1}） |
| `ne_guard_up` | You bring the {0} up and set your feet. | {0}を構え、足を踏みしめた。 | 你举起{0}，稳住脚步。 |
| `ne_guard_fail` | You bring the {0} up a moment too late. | {0}を構えるのが一瞬遅れた。 | 你举起{0}，却慢了一拍。 |
| `ne_guard_block` | {0}'s blow meets your {1}, and leaves them open. | {0}の一撃を{1}で受け止めた。隙ができた。 | 你用{1}架住了{0}的一击，对方露出了破绽。 |
| `ne_status_guard` | GUARDING | 構え中 | 格挡中 |
| `ne_status_opened` | Opened up | 隙あり | 露出破绽 |
| `ne_info_opened` | Open after your block: +3 | 受け止めた隙：命中+3 | 格挡后的破绽：命中+3 |
| `ne_action_cover_info` | Stops shots, not a blow from someone on you. | 弾は防げるが、詰め寄られての一撃は防げない。 | 能挡子弹，挡不住近身的一击。 |
| `ne_cover_pinned` | {0} is on you behind your cover: it won't stop a blow. | {0}に物陰まで詰め寄られた。遮蔽物では一撃を防げない。 | {0}逼到你的掩体后，掩体挡不住这一击。 |

CSV quoting: no en line has a comma (`ne_cover_pinned` a colon only); write every line bare (EF's "write text bare" rule).

**Verification:** V1 (lint parity), V8.

**If this fails:** fix the key; never drop a locale.

---

### Step 7: Docs

**Objective:** C8.
**Confidence:** High
**Depends on:** Step 5 (final numbers)

**Files:** `docs/rules.md`, `docs/melee.md`, `docs/extending.md`, `docs/balance.md`, `docs/testing.md`

**Changes:**

- `rules.md` § Fighting, new bullets: **Cover** (DC 6, two enemy turns, +4 defence and +1 to shots against shots and anything from range; against a blow from an enemy close to you, no help at all); **Guard** (melee weapon in hand, someone close; roll d20 vs DC 6 with a reach-6+ weapon outside tight rooms, 9 with reach 5 or a long weapon in a tight room, 13 with shorter or a d3 weapon; on a pass, this enemy turn: +4, +1 with a second melee weapon; steps out of cover either way; a turned blow opens the attacker: +3 to your next swing at it).
- `melee.md` § Guard: the rule, why it is an action, and the weapon table (guard DC next to the die/bonus table, by A9's reach: crowbar 6, stun baton 6, combat machete 6, combat knife 9, glass shiv 13, stun gun 13, the rest by their reach; ~~guard values shiv 3 … stun gun 3~~ superseded 2026-12-02).
- `extending.md` § enemy_attack contract: which attacks are blows (`val.melee_blow`), that cover and guard apply through `enemy_attack` only (an intent rolling its own attack against `player.defense` keeps cover's flat +4), the `opened` term in `melee_mod` for packs replacing it, and the named values.
- `balance.md`: new `## Cover and guard` (M0→M3 table: gate and the largest moves; the four info rows; tally guards/blocks per night); every existing table refreshed from the final run (as the distance plan did); the gate sentence.
- `testing.md`: the 4 rows, 2 bots, 2 tally names; the bot rule change.

**Verification:** V9.

**If this fails:** n/a.

---

## Verification Plan

### Deterministic Suite

Run from the EF repo (`ef` = `dotnet run -c Release --no-build --project tools/EfSim --`), paths to `<work-root>`.

| ID | Covers | Command | Expected | Catches |
|---|---|---|---|---|
| V0 | Step 0 | `python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/m0.txt` | exit 0, prints `gate:` | base broken |
| V1 | C1, C5 | `ef lint <work-root> --strict` | `0 error(s)`, warning count = Step 0's | bad JSON, missing key, locale parity |
| V2 | C9 | `ef run ../ButcherHunt --with <work-root> --runs 200 --digest` | `all checks passed` | add-on broken by the contract change |
| V3 | C1-C4 | `rg -n "player.defense - val.cover_blow \+ val.guard_vs" <work-root>/ExpeditionFramework/combat.json; rg -n '"id": "guard"' <work-root>/ExpeditionFramework/combat.json; rg -n '"guarding"\|"opened"' <work-root>/ExpeditionFramework/rules.json` | 1, 1, 2 matches | edit missing |
| V4 | C7 | `rg -n "^M[0-3] " <work-root>/.projex/2611291839-cover-and-guard-log.md` | 4 lines | measurements skipped |
| V5 | C6, C7 | `ef run <work-root> --runs 4000 --digest --tally \| Set-Content -Encoding utf8 <scratch>/m3.txt` | `all checks passed` | run problems, `expect.offered` guard missing |
| V6 | C7 | `python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/m3.txt` | exit 0, `PASS` | gate |
| V7 | C6 | `Select-String -Path <scratch>/m3.txt -Pattern 'guards\|blocks'` (tally header + rows) | knife-less rows 0.00; blade rows > 0 | rule never fires |
| V8 | C5 | `foreach ($l in 'en','ja','zh') { (Select-String -Path <work-root>/Localization/$l.csv -Pattern '^ne_(action_guard\|guard_\|status_guard\|status_opened\|info_opened\|action_cover_info\|cover_pinned)').LineNumber -join ',' }` | the same 10 line numbers three times | locale drift |
| V9 | C8 | `rg -n "Guard" <work-root>/docs/rules.md <work-root>/docs/melee.md <work-root>/docs/extending.md <work-root>/docs/balance.md <work-root>/docs/testing.md` | ≥ 1 hit per file | doc missing |

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| J1 ja / zh lines read natively (user or a native read) | C5 | language quality |
| J2 In game: guard a heavy blow with a knife; the block line, the sound, "Opened up" on the next swing's button; take cover and let a brute close: the pinned line | C2-C4 | game UI |
| J3 The ladder rung chosen (if any) keeps cover at no help against close blows (the user's ruling) | C7 | design judgment |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| C1 | V1, V3 | dc and values present |
| C2 | V3, V5, J2 | offered, works |
| C3 | V3, V7, J2 | blocks counted, opened shown |
| C4 | V3, J2 | lines |
| C5 | V1, V8, J1 | parity |
| C6 | V5, V7 | bots fire |
| C7 | V4, V6 | gate PASS |
| C8 | V9 | docs |
| C9 | V2 | add-on runs |

---

## Rollback Plan

1. Before close: `projex-abandon <repo-root> master projex/2611291839-cover-and-guard --worktree`.
2. After close: `git -C <repo-root> revert <squash-sha>`; the dual plan and the ButcherHunt plan then wait.

---

## Revision Log

- **2026-12-02:** Cover vs close blows: `cover_blow` 6 → 4 (no −2; ladder L1 retired, renumbered). Guard rolls d20 vs new `val.guard_dc` (6 / 8 / 11 by reach band, tight room drops a bar to 8; dice on the button); length and die size moved out of `guard_def`; +1 key `ne_guard_fail`; cover lines reworded; `trader` bot conditional in Step 5. Sections: Summary, Estimated Changes, Settled decisions, Interactions, C1/C2/C5, Out of Scope, Context (state, files, A8-A9), Steps 1/4/5/6/7, V8, J3, Risks, Open Questions. "Opened up" +3 kept — trigger: user ruling, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md): "Cover vs close blows: 0", "Guard: roll to guard … its difficulty set by the melee weapon's length", "Opened up: +3 (Rec)".
- **2026-12-02 (second pass):** Guard DCs 6 / 8 / 11 (75 / 65 / 50%) → **6 / 9 / 13** (75 / 60 / 40%, d20 meet-or-beat); long weapon in a tight room = medium (DC 9); ladder L1 keeps long at DC 6 (cap). Sections: Summary, Settled decisions, Interactions, Context (bots), Step 1 `val.guard_dc`, Step 5 ladder, Step 7 docs, Risks, Open Questions — trigger: user follow-up ruling 2026-12-02 after the decisions interview (2611302101-decisions-to-review-memo.md): "75% long (reach 6+) / 60% medium (reach 5) / 40% short or small", "Spread it more, with long 75% as the cap".

## Notes

### Risks

- Every row moves (bots change): the M0-M3 split shows what moved why; the ladder protects the gate. Expected direction (arithmetic, not measured): the old policy took cover on half the heavy blows and kept +4 for a second turn; the new guard matches the first turn and adds the counter, so knife-carrying rows should move little, `shooter` rows (no guard, cover only vs aimed) lose most. Revised 2026-12-02: the knife's guard now holds on a DC 9 roll (60%; ~~DC 8, 65%~~ superseded by the follow-up), so knife rows may lose more than first thought; cover's lost +4 (no −2) softens the nerf.
- ~~The −2 behind cover may feel unfair in a mixed fight (a shooter and a brute): the `charge` label, the pinned line and cover's info line are the warnings; L1 is the soft rung.~~ Superseded 2026-12-02: no −2 (cover gives nothing against a close blow).
- A failed guard wastes the turn (40% with the knife, 60% with a short blade): bots guard on a coin against heavy blows, so M3 may sit below M2 in knife rows; L1 is the lever.
- Packs that read `player.defense` in their own attack rolls keep cover's old flat +4 (documented, not changed).

### Step strategies

- Step 6: Do-Projex: Encouraged (mechanical).
- Step 2, Step 5: Verify-Projex: Encouraged (outcome branches and balance are easy to get subtly wrong).

### Open Questions

~~For the user: how much worse cover is against a close blow (−2 chosen; 0 is L1); whether Guard should also roll a check (chosen: no roll).~~ Answered (user ruling 2026-12-02): cover 0; Guard rolls, DC by length.

None blocking. For the user (defaults chosen, overturn freely): ~~the guard DCs 6 / 8 / 11 by reach band~~ (answered, user follow-up 2026-12-02: 6 / 9 / 13, long 75% the cap); whether a second melee weapon should lower the DC instead of adding +1 to the guard.
