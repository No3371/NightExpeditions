# Dual attack: two guns or two blades in hand, one press, two rolls

> **Status:** Ready
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** Orchestrator
> **Source:** Direct request. User: "I also want a new EF?NE? feature: Duel attack option for dual melee or dual guns. Less accurate, but rolls both attack."
> **Related Projex:** 2611291839-dual-hand-items-plan.md (ExpeditionFramework, upstream: `with` never itself, `bind` item/with, `item_sound`, ef-sim two hands; **Requires**) | 2611291839-cover-and-guard-plan.md (NE, lands first: `opened`, second blade +1 guard) | 2611291839-guard-dual-rebalance-plan.md (ButcherHunt, downstream) | 2611291759-margin-tiers-plan.md (NE, lands first: its `adv` on `shoot` is copied onto both dual shots) | 2611291403-tight-rooms-plan.md (NE, lands first: long-weapon terms stack) | 2611291818-steady-nerve-plan.md (no edge on attacks; unchanged)
> **Worktree:** Yes

---

## Summary

With **two guns** in hand (both loaded) a *Fire both* button shoots each once; with **two melee weapons** in hand a
*Strike with both* button swings each once at an enemy close to you. Every roll is the ordinary shot or swing, each
**−3 to hit** (a long weapon, reach 6+: **−5**). Each gun spends its own round, can jam and wear, and raises alarm as a
shot does (two unsuppressed guns: +2). Aim steadies the first shot only. Both rolls go at the focused enemy; if the
first drops it, the second goes to the next focused enemy (a blade only if that one is close).

A gun and a blade together get no dual button: they keep *Fire* and *Strike* as today. No existing sim kit holds two
guns or two blades, so **every existing row keeps its table line and digest**; six new rows on twin seeds measure what
dual is worth.

**Scope:** NE repo: `ExpeditionFramework/{combat,rules}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `docs/{rules,melee,balance,testing,extending}.md`.
**Estimated Changes:** 2 pack files (2 actions, 5 shared effects of which 2 are extracted from `shoot`, 1 value), 6 text keys × 3 locales, `sim.json` (2 kits, 6 rows, 1 tally name, 9 bot pick lists, `expect.offered`), 5 docs.

### Settled decisions

| Decision | Choice | Why |
|---|---|---|
| Who qualifies | Two `#firearm #in_hand` (both `loaded > 0`), or two `#melee #in_hand`. Mixed gun + blade: **no** | The user named dual melee and dual guns. Every sim kit and most real kits are a gun and a knife: a mixed dual would change every row and the default play of every night. Firing while slashing is a different move from either |
| The penalty | −3 per roll; −5 for a weapon with reach 6+ (SMG, shotgun, crowbar, baton, machete) | A one-handed pistol or knife pairs well, a long gun or bar badly: the same reach-6 line NE already uses for long weapons (rush refund, tight rooms). Per weapon, so a pistol with a crowbar rolls −3 and −5 |
| Why flat, not advantage | Flat | Disadvantage (two dice, keep the worse) costs about −5 at even odds and −25 pp: a dual press at 55% would land 2 × 30%, worse than one plain shot. It also suits rare named situations (upstream plan), not a button pressed every turn |
| What it's worth (arithmetic) | Handmade pistol (mod +1) at defence 10: one shot 60% → two at 45% = 0.9 hits a turn for 2 rounds, against 0.6 for 1. Combat knife (+1) at 10, close: 60% → 2 × 45% | Faster, not more efficient: a gun spends rounds 50% faster per hit (45% against 60%); a blade spends nothing but its other hand (no gun, no guard bonus lost: two blades guard +1) |
| Ammo | Each gun its own `loaded` round; the button needs both loaded; reloading stays one gun per press | A dry second gun means the player uses *Fire* with the loaded one |
| Noise | Each shot its own `alarm` (`item.suppressed ? 0 : 1`; tight rooms +2 each); swings none | Two shots are two shots |
| Targets | Both at the focus; the second re-aims at the new focus if the first dropped the enemy; a blade's second blow only at a close enemy, else "finds no one" | One button per fight, no target pairs (a target per roll would be enemies² buttons). Re-aiming uses EF's own rule (focus moves to the next standing enemy) |
| Distance | Dual swing only at a close focused enemy (`where: target.close`); dual shot at any distance | Rushing in with both hands up is not a move; a swing at range rushes as before with *Strike* |
| Aim | The first shot reads `run.aim`; it is cleared before the second | Aim steadies one gun |
| Plated | No special case: two shots lose plating twice; two blades work as one blade does, twice | The bots' plated rule tries the dual swing first |
| Sound | First gun: its own sound through EF `item_sound`; second gun: the same, held back 0.45 s by EF | One button can't use the action-level `"sound": "item"` for two guns |
| Odds on the button | The first roll's (the action's `check`); the info line says "two shots, each less sure" | EF shows one check per button; the second weapon's odds differ only if the guns differ |

### Interactions

| With | Effect |
|---|---|
| Per-enemy distance | Heavy-gun terms read the shot enemy (`target.close`): unchanged per shot. Swing only close |
| Tight rooms | Long weapon terms stack: two SMGs in a tight room roll −5 and the tight long-gun term each (−2, or disadvantage after margin-tiers), +2 alarm each |
| Guard (cover-and-guard) | Two blades: guard +1. An `opened` enemy is +3 to both swings (`melee_mod`) |
| Steady (Nerve) | No edge on attacks (steady-nerve's list): unchanged |
| Margin tiers | Attacks stay binary; if `shoot.check` carries `adv`, both dual shots copy it |
| `steady` status (+2 shots, events) | `player.shot_mod`: both shots |
| Butcher | Two blades: two swings a turn at 50 hp, no armor. Re-measured downstream |

---

## Objective

### Problem / Gap / Need

The game lets the player hold two weapons (two hand slots, one item each, no size rule), but NE only ever uses one at
a time. The user wants a dual attack: less accurate, both roll.

### Success Criteria

- [ ] C1: `dual_shoot` offered exactly when two guns are in hand and both are loaded; `dual_swing` exactly when two melee weapons are in hand and the focused enemy is close; never for a gun and a blade.
- [ ] C2: Each dual press makes two rolls with `mod` = the single attack's `mod` − `val.dual_pen`; each gun spends a round, rolls jam/wear, raises its alarm; aim only on the first; the second re-aims as specified.
- [ ] C3: `shoot` refactored to `shot_prep` / `shot_miss` with no behavior change.
- [ ] C4: 6 keys in en, ja, zh, same line numbers; lint `0 error(s)`, warnings unchanged.
- [ ] C5: Every pre-existing row: table line and digest byte-identical to Step 0's reference (`matched.py` with refs, exit 0); gate unchanged.
- [ ] C6: 6 new rows run; tally `duals` > 0 in them and 0.00 elsewhere; `expect.offered` includes both ids.
- [ ] C7: Docs: rules.md, melee.md (§ Two blades), balance.md (§ Dual attack, twin table), testing.md (rows, kits), extending.md (the dual effects, `dual_pen`).

### Out of Scope

- Mixed gun + blade dual (open question for the user).
- Reloading both guns in one press; an off-hand that is not a weapon.
- EF changes (upstream plan).
- The Butcher's numbers (ButcherHunt plan).

---

## Context

### Current State (NE `master` 4350b97; re-read at Step 0 after cover-and-guard, tight rooms, margin tiers)

- `shoot` (`ExpeditionFramework/combat.json:205-249`): `uses` `#firearm #in_hand`, `order -item.firepower`, `limit 2` (a button per gun); `do` (`:215-238`): `loaded −1`, `alarm`, plated tally, silenced sounds, 5% wear, brass; `check`: `die 20`, `mod val.shot_mod`, `dc val.defense`, `fail_at val.jam`; success `shot_hit`; failure misfire / miss lines; `after` clears `run.aim`. The kit uses it twice (`:255-256`) split on `item.suppressed` (unsuppressed: `"sound": "item"`).
- `melee` (`:258-275`): best blade (`limit 1`), `do` set `run.$weapon`, `start_swing`; check `melee_bonus + val.melee_mod + val.melee_reach` vs `val.defense`, `fail_at 1`; `swing_hit` params from the item; `after` clears `run.rushing`.
- `start_swing` (`:51-60`): rush when `!target.close`; always `exposed`.
- `shot_mod`, `melee_mod`, `melee_reach` (`rules.json:102-108`) read `item.*` and `target.*`: they work unchanged for the second weapon once EF's `bind` makes it `item`.
- Bots: combat rule `["shoot", "reload", "melee", "gun_butt", "flee"]` in 8 bots; plated rule `["melee", "gun_butt"]` in 7; `lifter` `["shoot", "reload", "melee"]`.
- Sim kits: every kit has at most one gun and one blade in hand. `handmade` gun: firepower 20, accuracy 30, recoil 65, reliability 30, capacity 4, cells 10, reach 4; `smg` gun reach 7; `combat_knife` cells 5, reach 5.
- `ready_up` (`kit.json:7-26`) loads up to 2 guns in hand: a two-gun kit starts with both loaded.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/combat.json` | fight kit | `shot_prep`, `shot_miss`, `gun_sound`, `dual_second`, `dual_roll`; `dual_shoot`, `dual_swing` |
| `ExpeditionFramework/rules.json` | values | `dual_pen` |
| `Localization/{en,ja,zh}.csv` | text | 6 keys |
| `sim.json` | sim | 2 kits, 6 rows, tally, bot lists, offered |
| `docs/*.md` | docs | sections |

### Dependencies

- **Requires:** EF `2611291839-dual-hand-items-plan.md` closed (ef-sim built from it); NE `2611291839-cover-and-guard-plan.md` closed; NE `2611291759-margin-tiers-plan.md` and `2611291403-tight-rooms-plan.md` closed (so the copied check is final). If margin-tiers has not landed, copy `shoot.check` as it is and record it.
- **Blocks:** ButcherHunt `2611291839-guard-dual-rebalance-plan.md`.

### Constraints

- Pack data only; no row moves (C5).
- Text native in en, ja, zh; no `%` (NE shows dice).
- JSON comments name the rejected alternative.

### Assumptions (verify in Step 0)

- A1 EF upstream landed: `rg -n '"bind"' <ef>/docs/effects.md` shows `item`/`with`; `item_sound` documented.
- A2 Two ef-sim kit items may share the id `gun` (two RunItems); else name the second `gun2` with the same props.
- A3 `target.hp > 0` reads false for an enemy the first roll defeated, inside `after` (NE `after_hit` uses the same test).
- A4 Params (`arg.*`) reach a `for_each` body inside a shared effect (scope args survive `With`).
- A5 `shoot.check`'s keys at Step 0 (margin-tiers may have added `adv`; tight rooms a `shot_mod` term).
- A6 New tally names add columns to the tally block only; `matched.py`'s refs compare run-table and `digest runs[` lines, so they stay byte-identical (the tight-rooms and steady-nerve plans relied on the same).

### Impact Analysis

- **Direct:** two new buttons; `shoot` refactor (no behavior change).
- **Adjacent:** a pack that patches `interactions.shoot.do` would now patch a one-effect list; extending.md says the pieces live in `effects.shot_prep` / `shot_miss` (Step 0: `rg -n "shoot" docs/extending.md` for what it promises today).
- **Downstream:** ButcherHunt two-blade rows.

---

## Implementation

### Overview

Step 0 reference; Step 1 extract from `shoot` (proved neutral); Step 2 the dual actions; Step 3 text; Step 4 sim;
Step 5 docs.

### Step 0: Worktree, reference

**Objective:** Isolate; reference for C5.
**Confidence:** High
**Depends on:** Dependencies

**Files:** none (`<scratch>` = session scratchpad `dual-block-cover/ne-dual/`).

**Changes:** `projex-worktree` → `<work-root>`; ef-sim from EF `main` with the upstream plan; `ef run <work-root> --runs 4000 --digest --tally` → `<scratch>/ref.txt`; split into `ref-table.txt` (table lines) and `ref-digest.txt` (`digest runs[` lines) as `docs/testing.md` § matched.py describes. Check A1-A5.

**Verification:** V0.

**If this fails:** EF upstream missing → `Blocked`.

---

### Step 1: Extract `shot_prep` and `shot_miss` from `shoot`

**Objective:** C3.
**Confidence:** High
**Depends on:** Step 0

**Files:** `ExpeditionFramework/combat.json`

**Changes:**

```json
// effects. New, the shoot do list moved verbatim (its comments with it):
// What a shot costs before the roll, for the item gun: a round, the noise, the plated tally, a suppressed gun's sound,
// the wear roll and the brass. Shared by shoot and the dual shot so the two can't drift.
"shot_prep": [ { "add": { "var": "item.loaded", "value": -1 } }, { "alarm": "item.suppressed ? 0 : 1" }, ... ],
"shot_miss": [ { "cond": [
  { "when": "run.natural <= val.jam", "do": [ { "say": { "text": "ne_shot_misfire", "args": ["item.name"], "tone": "bad" } } ] },
  { "do": [ { "say": { "text": "ne_shot_miss", "variants": 3, "args": ["target.name"] } } ] }
] } ],
// An unsuppressed gun's own sound from inside an effect, for a second gun the action's "sound": "item" can't reach.
"gun_sound": [ { "if": { "when": "!item.suppressed", "then": [ { "item_sound": { "else": "pistol_fire" } } ] } } ],

// shoot. Before: "do": [ ...12 effects... ], "failure": [ { "cond": [ ... ] } ]
// After:
"do": [ { "shot_prep": {} } ],
"check": { ...unchanged..., "failure": [ { "shot_miss": {} } ] },
```

(If tight rooms changed the alarm to `room.tight ? 2 : 1`, it moves with the list.)

**Rationale:** same effects, same order: same dice.

**Verification:** V1, V2 (identity after this step alone).

**If this fails:** identity breaks → an effect moved out of order; diff the lists.

---

### Step 2: The dual actions

**Objective:** C1, C2.
**Confidence:** Medium
**Depends on:** Step 1

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`

**Changes:**

```json
// rules.json values, after melee_reach:
// Each roll of a dual attack, by its own weapon: a one-handed pistol or knife pairs well, a long gun or bar (reach 6+,
// NE's long-weapon line) badly. Disadvantage was rejected: at even odds it costs about 5 and two such rolls land less
// than one plain one.
"dual_pen": "item.reach >= 6 ? 5 : 3",
```

```json
// combat.json effects:
// The second weapon of a dual press, run with it as item (EF bind). If the first roll dropped the target, the next
// focused enemy takes it; a blade only reaches one close to you.
"dual_second": {
  "params": { "gun": 0 },
  "do": [ { "cond": [
    { "when": "target.hp > 0", "do": [ { "dual_roll": { "gun": "arg.gun" } } ] },
    { "when": "any_enemy(target.focused && (arg.gun || target.close))", "do": [
      { "for_each": { "where": "target.focused && (arg.gun || target.close)", "do": [ { "dual_roll": { "gun": "arg.gun" } } ] } }
    ] },
    { "do": [ { "say": { "text": "ne_dual_none", "args": ["item.name"] } } ] }
  ] } ]
},
"dual_roll": {
  "params": { "gun": 0 },
  "do": [
    { "say": { "text": "ne_dual_then", "args": ["item.name"] } },
    { "add": { "var": "run.dual_seconds", "value": 1 } },
    { "cond": [
      { "when": "arg.gun", "do": [
        { "shot_prep": {} }, { "gun_sound": {} },
        { "check": { <shoot.check keys>, "mod": "<shoot.check mod> - val.dual_pen",
                     "success": [ { "shot_hit": {} } ], "failure": [ { "shot_miss": {} } ] } }
      ] },
      { "do": [
        { "set_text": { "var": "run.$weapon", "value": "item.name" } },
        { "check": { "die": 20, "mod": "val.expedition_framework.melee_bonus + val.melee_mod + val.melee_reach - val.dual_pen", "dc": "val.defense", "fail_at": 1,
                     "success": [ <melee's swing_hit call, verbatim> ], "failure": [ { "swing_miss": {} } ] } }
      ] }
    ] }
  ]
}
```

```json
// fighting kit, after melee:
{
  "id": "dual_shoot",
  "label": "ne_action_dual_shoot",
  "info": [ { "icon": "item" }, { "icon": "with" }, { "text": "ne_action_dual_shoot_info", "args": ["item.name", "with.name"] } ],
  "group": "attack", "in": "combat", "targets": "focus",
  // Two guns in hand: the stronger leads. A gun and a blade get no dual button; they keep Fire and Strike.
  "uses": { "select": { "all": ["#firearm", "#in_hand"] }, "each": false, "order": "-item.firepower",
            "with": { "select": { "all": ["#firearm", "#in_hand"] }, "where": "with.loaded > 0", "each": false } },
  "when": "item.loaded > 0",
  "do": [ { "shot_prep": {} }, { "gun_sound": {} } ],
  "check": { <shoot.check keys>, "mod": "<shoot.check mod> - val.dual_pen", "success": [ { "shot_hit": {} } ], "failure": [ { "shot_miss": {} } ] },
  "after": [
    // Aim steadied the first gun, not both.
    { "set": { "var": "run.aim", "value": 0 } },
    { "add": { "var": "run.duals", "value": 1 } },
    { "bind": { "item": "with", "with": "item", "do": [ { "dual_second": { "gun": 1 } } ] } }
  ]
},
{
  "id": "dual_swing",
  "label": "ne_action_dual_swing",
  "info": [ { "icon": "item" }, { "icon": "with" }, { "text": "ne_action_dual_swing_info", "args": ["item.name", "with.name"] },
            { "when": "target.opened", "text": "ne_info_opened", "tone": "good" } ],
  "group": "attack", "in": "combat", "targets": "focus",
  // Only at someone close: rushing in with both hands up is not a move (Strike still rushes).
  "where": "target.close",
  "uses": { "select": { "all": ["#melee", "#in_hand"] }, "each": false, "order": "-val.expedition_framework.melee_sides - val.expedition_framework.melee_bonus",
            "with": { "select": { "all": ["#melee", "#in_hand"] }, "each": false } },
  "do": [ { "set_text": { "var": "run.$weapon", "value": "item.name" } }, { "start_swing": {} } ],
  "check": { "die": 20, "mod": "val.expedition_framework.melee_bonus + val.melee_mod + val.melee_reach - val.dual_pen", "dc": "val.defense", "fail_at": 1,
             "success": [ <melee's swing_hit call, verbatim> ], "failure": [ { "swing_miss": {} } ] },
  "after": [
    { "set": { "var": "run.rushing", "value": 0 } },
    { "add": { "var": "run.duals", "value": 1 } },
    { "bind": { "item": "with", "with": "item", "do": [ { "dual_second": { "gun": 0 } } ] } }
  ]
}
```

`run.duals` (presses) and `run.dual_seconds` (second rolls made): read only by the ef-sim tally (comment as
`run.plated_shots`).

**Rationale:** the first roll is the action's check, so the button shows its dice; the second reuses the same shared pieces as `shoot` / `melee` through EF's `bind`.

**Verification:** V1, V2 (still identical: no existing kit has two guns or two blades), V3.

**If this fails:** revert the step.

---

### Step 3: Text

**Objective:** C4.
**Confidence:** High
**Depends on:** Step 2

**Files:** `Localization/{en,ja,zh}.csv` (append after the last line, same order)

| Key | en | ja | zh |
|---|---|---|---|
| `ne_action_dual_shoot` | Fire both | 二丁で撃つ | 双枪齐射 |
| `ne_action_dual_shoot_info` | {0} and {1}: two shots, each less sure | {0}と{1}：二発、どちらも狙いは甘い | {0}和{1}：两发，每发都更难打准 |
| `ne_action_dual_swing` | Strike with both | 両手で打ちかかる | 双手齐攻 |
| `ne_action_dual_swing_info` | {0} and {1}: two blows, each less sure | {0}と{1}：二撃、どちらも当てにくい | {0}和{1}：两击，每击都更难命中 |
| `ne_dual_then` | Then the {0}. | 続けて{0}。 | 紧接着是{0}。 |
| `ne_dual_none` | The {0} finds no one left in reach. | {0}の届く相手はもういない。 | {0}已够不着任何人。 |

**Verification:** V1, V5.

**If this fails:** fix keys.

---

### Step 4: Sim

**Objective:** C5, C6.
**Confidence:** High
**Depends on:** Steps 1-3

**Files:** `sim.json`

**Changes:**

- Kits: `dual-hm` = `handmade` with the combat knife replaced by a second `gun` (same props) — 3 ammo, 3 bandages, medium backpack (20 + 54 = 74 cells, the free load band); `dual-knife` = `knife` plus a second `combat_knife` in hand (10 + 54 = 64, free band).
- Bot pick lists: combat rule `["dual_shoot", "shoot", "reload", "dual_swing", "melee", "gun_butt", "flee"]` in the 8 bots; plated rule `["dual_swing", "melee", "gun_butt"]` in the 7 that have it; `lifter` `["dual_shoot", "shoot", "reload", "dual_swing", "melee"]`. (Steady-nerve's `first_except` lists: unchanged.)
- Rows appended (twins: same area, bot and seed as the named row; Sump and Foundry only, so `matched.py` needs no pair):

| New row | Area | Kit | Bot | Twin row |
|---|---|---|---|---|
| D1 | Sump | `dual-hm` | careful | Sump handmade careful (row 3, seed 999) |
| D2 | Sump | `dual-hm` | greedy | Sump handmade greedy (row 13, seed 998) |
| D3 | Foundry | `dual-hm` | careful | Foundry handmade careful (row 42, seed 1092) |
| D4 | Sump | `dual-knife` | careful | Sump knife careful (row 10, seed 999) |
| D5 | Sump | `dual-knife` | greedy | Sump knife greedy (row 20, seed 998) |
| D6 | Foundry | `dual-knife` | careful | Foundry knife careful (row 43, seed 1092) |

- `tally` += `duals`, `dual_seconds`; `expect.offered` += `dual_shoot`, `dual_swing`.

**Rationale:** a pistol pair against the handmade kit (same rounds, no blade), a blade pair against one blade.

**Verification:** V2, V4, V6.

**If this fails:** a pre-existing row differs → a pick list changed something it shouldn't (a dual id offered where it wasn't); find the row.

---

### Step 5: Docs

**Objective:** C7.
**Confidence:** High
**Depends on:** Step 4

**Files:** `docs/rules.md`, `docs/melee.md`, `docs/balance.md`, `docs/testing.md`, `docs/extending.md`

**Changes:**

- `rules.md` § Fighting: **Two guns, two blades** bullet (the rule, −3 / −5, rounds and alarm per gun, aim first shot only, re-aim, swing only close, no mixed dual).
- `melee.md` § Two blades: dual swing and the guard +1; table row "two combat knives: two d5 +1 −3 rolls".
- `balance.md` § Dual attack: D1-D6 against their twins (KO, cleared, credits, `duals` per night, rounds spent where the tally has them), one paragraph each for pistols and blades; "every row above is unchanged" (C5).
- `testing.md`: kits, rows D1-D6, tally `duals`.
- `extending.md`: `shot_prep` / `shot_miss` / `gun_sound` are where `shoot`'s pieces live now (a patch of `interactions.shoot.do` patches `effects.shot_prep`); `dual_pen`.

**Verification:** V7.

---

## Verification Plan

### Deterministic Suite

`ef` = `dotnet run -c Release --no-build --project tools/EfSim --` from the EF repo.

| ID | Covers | Command | Expected | Catches |
|---|---|---|---|---|
| V0 | Step 0 | `(Get-Content <scratch>/ref-table.txt).Count; (Get-Content <scratch>/ref-digest.txt).Count` | equal to the row count at Step 0, both | bad reference |
| V1 | C3, C4 | `ef lint <work-root> --strict` | `0 error(s)`, warnings = Step 0's | load / text problems |
| V2 | C5 | `ef run <work-root> --runs 4000 --digest --tally \| Set-Content -Encoding utf8 <scratch>/run.txt; python <work-root>/tools/matched.py <work-root>/sim.json <scratch>/run.txt <scratch>/ref-table.txt <scratch>/ref-digest.txt` | exit 0 (gate PASS, refs identical) | a pre-existing row moved |
| V3 | C1 | `rg -n '"id": "dual_shoot"\|"id": "dual_swing"\|"dual_pen"' <work-root>/ExpeditionFramework` | 3 matches | edits missing |
| V4 | C6 | `Select-String -Path <scratch>/run.txt -Pattern 'duals'` and the D1-D6 tally rows | `duals` > 0 in D1-D6, 0.00 in the rest | dual never fires / fires where it shouldn't |
| V5 | C4 | line numbers of `^ne_(action_dual\|dual_)` in en/ja/zh | same 6 numbers ×3 | locale drift |
| V6 | C6 | `Select-String -Path <scratch>/run.txt -Pattern 'all checks passed'` | 1 match | `expect.offered` |
| V7 | C7 | `rg -n "Fire both\|dual" <work-root>/docs/rules.md <work-root>/docs/melee.md <work-root>/docs/balance.md <work-root>/docs/testing.md <work-root>/docs/extending.md` | ≥ 1 per file | docs |
| V8 | C2 | from `<scratch>/run.txt`, D1-D6 tally: `dual_seconds / duals` | between 0.60 and 1.00 in every D row (a second roll on each press but those whose first roll ended the fight or left no one in reach) | second roll missing or doubled |

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| J1 ja / zh read natively | C4 | language |
| J2 In game: two pistols — one button, two shots heard 0.45 s apart, two rounds gone, alarm +2; two knives — only at a close enemy; a kill on the first blow sends the second to the next close enemy or "finds no one" | C1, C2 | game UI and audio |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| C1 | V3, J2 | offered as specified |
| C2 | V8, J2 | two rolls |
| C3 | V2 (after Step 1) | identical |
| C4 | V1, V5, J1 | parity |
| C5 | V2 | refs identical |
| C6 | V4, V6 | duals counted |
| C7 | V7 | docs |

---

## Rollback Plan

1. Before close: `projex-abandon <repo-root> master projex/2611291839-dual-attack --worktree`.
2. After close: `git -C <repo-root> revert <squash-sha>`.

---

## Notes

### Risks

- The second gun's sound depends on EF's hold-back (upstream J1); without it both shots overlap (cosmetic).
- Bots press dual whenever offered; a player might save rounds. D1-D3 measure the eager policy, the upper bound of ammo spend.

### Step strategies

- Step 1: Verify-Projex: Encouraged (identity is the whole point).
- Step 3: Do-Projex: Encouraged.

### Open Questions

None blocking. For the user: allow a mixed gun + blade dual later (not planned: it would change every default kit's options)? Show the second weapon's odds on the button (needs an EF per-item check)?
