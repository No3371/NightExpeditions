# Non-Lethal Takedowns

> **Status:** Complete
> **Author:** Claude Opus 5.5 (projex plan subagent)
> **Parent:** 2611131842-non-lethal-takedowns-proposal.md
> **Source:** 2611131842-non-lethal-takedowns-proposal.md (Complete (Accepted); nine answers + pack-extensibility requirement recorded in it)
> **Related Projex:** 2611130143-night-reputation-plan.md (closed) | 2611130031-night-ledger-rival-plan.md (closed) | 2611120214-combat-depth-foes-and-bosses-imagine.md
> **Completed:** 2026-11-13
> **Walkthrough:** 2611131903-non-lethal-takedowns-walkthrough.md
> **Log:** 2611131903-non-lethal-takedowns-log.md
> **Worktree:** Yes (base checkout has untracked `.projex/` docs; previous NER sprints used a `.projexwt/` worktree)

---

## Summary

A person (`#human`, not `#boss`, not Kade) brought to 0 HP by a soft hit (non-lethal round or gun, a `non_lethal`/`stuns` melee weapon, fists or gun butt) is **down, not dead**. After the fight a `subdued` event asks: take their gear (greed, rep_robbed, they may come back), leave them be (mercy, no loot), or finish it (greed, rep_robbed, noise, kill). Soft rounds apply armor before halving. Enforcer drops gain rare 10mm non-lethal rounds. Annex nights with a takedown and no human killed add a small security term. Kade remembers being put down softly. All detection reads the `non_lethal` tag (or `stuns`), so any pack opts an item in through its own `item_stats`. Pure pack data; **no framework change**.

**Scope:** NER pack data (`ExpeditionFramework/*.json`), `Localization/en.csv` + `zh.csv`, `sim.json`, `README.md`. Framework read-only.
**Estimated Changes:** 10 files: combat.json (5 effects/hooks), rules.json (item_stats + 3 effects + 1 case), events.json (1 new event, 2 choices edited), enemies.json (1 hook), kit.json (1 expression), loot.json (1 entry), en.csv/zh.csv (13 keys each), sim.json (1 kit, 2 bot rules, 1 row, 1 expect, 3 offered ids), README.md (5 sections).

---

## Objective

### Problem / Gap / Need
Non-lethal gear is a damage tax with a stun bonus; a soft takedown kills, drops and logs exactly like a hard one. Nothing in the ledger, the city or Kade notices whether you killed. The human wants it to be a player choice, and wants any pack to be able to add non-lethal weapons/ammo with no NER or framework change.

### Success Criteria
- [ ] SC1: A human non-boss non-rival defeated while `run.soft` is 1 is added to list `subdued`, gets an `ne_down_soft` line, and gets no `run.kills`, no `drop` at defeat time.
- [ ] SC2: `run.soft` is 1 only during the `damage` inside `land_hit` called with `soft` truthy: shots with `item.round_soft`, melee with `item.#non_lethal || item.stuns`, gun butt/fists always; `weak_hit` blasts and anything else 0.
- [ ] SC3: After a won fight, the `subdued` event (choices `strip`, `leave_be`, `finish_off`) opens when `subdued` is non-empty; after the surrender event when both lists are non-empty.
- [ ] SC4: `strip` = greed +1, rep_robbed +1, drop each, each non-cart body on `fled`, enforcers `rival_begin` 2, `run.subdued` +1 each. `leave_be` = mercy +1, no loot, enforcers `rival_begin` 2, `run.subdued` +1 each. `finish_off` = greed +1, rep_robbed +1, alarm 2, kills +1 and kills_human +1 each, drop each.
- [ ] SC5: Losing/fleeing/smoke-running/KO with bodies in `subdued` changes nothing (list cleared; no mercy, no kill, no `run.subdued`).
- [ ] SC6: Soft shots subtract armor (unless AP) **before** halving: `max(1, (dmg - armor) / 2)`.
- [ ] SC7: Soft-downed human bosses get `ne_down_soft_boss` instead of `{self}_down`; otherwise identical to today (kill, drop).
- [ ] SC8: Kade downed softly sets `memory.rival_soft` 1 (hard: 0) and his next return line is `ne_rival_again_subdued`.
- [ ] SC9: Security settle on `turf_security` nights adds +25 (hundredths) when `run.subdued > 0 && run.kills_human == 0`.
- [ ] SC10: `ne_drop_enforcer_kit` has `heavy_pistol_ammo_nl` at weight 1.
- [ ] SC11: No NER logic file names a non-lethal item id; NER tags `tazer`, `stun_baton`, `stun_gun` via its own `item_stats`; a sim row with a fictional pack-tagged melee item (`pack_baton`, tag only, no `stuns`) proves the tag path (`memory.rival_soft` = 1); README documents the pack opt-in.
- [ ] SC12: Strict lint 0 errors 0 warnings; 4000-run sim exits 0 with no `FAIL`; balance table re-measured and README updated.

### Out of Scope
- Framework changes (none needed; any gap found → stop and report).
- Name matching on display names (rejected in proposal).
- Stun baton in loot (human answer covers rounds only).
- Per-takedown reputation; a separate `ledger_spared` counter; subdued people rejoining the same fight.
- Building NER's csproj (installs into the live game); in-game testing.
- Closing/merging the branch (human's chain ends at audit/patch).

---

## Context

### Current State
Verified against `master` @ `bcb8fc3` and framework `main` @ `bdf3b12`:

- `combat.json` effects: `land_hit` = `damage {amount run.dmg, armor ignore}` then `after_hit`. `shot_hit` halves soft damage **before** crit and armor. `swing_hit {sides, stuns}`. `weak_hit` blast calls `land_hit`. Interactions `melee` → `swing_hit {sides: item.sides, stuns: item.stuns}`, `gun_butt` → `swing_hit {sides: 3}`. These three are the **only** paths that damage an enemy in NER (grep: no other `damage`/`defeat` on enemies).
- Kit `fighting.on.defeated`: `run.kills +1`, `{self}_down` (variants 2), `drop`, morale break for humans. `combat_start` clears `surrendered`; `combat_end` loss clears it; win opens `surrender` if non-empty.
- `rules.json`: `drop` (reads `self.#cart`, `self.drop_chance`, `self.drop_credits`, `self.#boss/#animal/#human`, `give_loot drops_of self`), `run_off` (humans to `fled`, enforcers `rival_begin 1`), `bring_back` (`cast from_list fled take`), `rival_outcome`, `rival_begin`, `rival_shows` (return-line cases), `spare`, `load_gun` (`item.round_soft = with.#non_lethal || item.#non_lethal`). No `item_stats` section yet.
- `events.json` `surrender` (line ~226): `spare` (mercy +1, `spare` each) and `finish` (greed +1, rep_robbed +1, alarm 2, kills +1 + drop each).
- `enemies.json` `ne_enemy_rival` (tags `melee_style`, `human`, `rival`; not `enforcer`, not `boss`) has `on.defeated: [rival_outcome 3]`.
- `kit.json` `run_end` security settle: `n = run.turf_security ? (run.cleared ? 50 : 0) - (run.ledger_noise >= 12 ? 75 : 0) : 0`. Only the Annex has `turf_security` (and `rival_turf`).
- Framework standard kit `item_stats`: `stun_baton {melee, bonus 1, sides 4, stuns 1}`, `tazer {melee, sides 3, stuns 1}`, `stun_gun {melee, bonus 1, sides 3, stuns 1}`, `combat_knife {melee, bonus 1, sides 6}`. `item_stats` merge per item across packs, tags add up (framework README § Patching).

**Framework behaviours re-verified (proposal asked the plan to confirm):**
1. `defeated` fires synchronously inside `damage`: `Builtins.cs:609-615` `damage` → `ExpeditionRun.Damage` (`ExpeditionRun.cs:376-394`) sets hp, emits `damaged`, then `if hp <= 0 Defeat(...)` → `Defeat` (`:451-462`) sets `Defeated = true` and `Emit("defeated")` immediately. So a `run.soft` set just before `damage` is current in every `defeated` handler.
2. `Emit` order (`:744-757`): kit hooks, area, room, fight, then the subject's own `EnemyDef` hooks (Kade's `on.defeated`), all synchronous inside the same `damage`.
3. `for_each in: LIST` + `bind self: target` + `drop` on defeated entities works: `for_each` iterates `Run.Roster(list)` with no `Active` filter (`Builtins.cs:239-257`); `list_add` stores the entity object (`:538-543`); a defeated `Entity` keeps tags, stats and `Drops` (`ExpeditionRun.cs:15-63`, `Active => !Defeated && !Gone` only gates combat). `give_loot drops_of` reads `who.Drops` with no state check (`Builtins.cs:855-863`). `cast from_list` rebuilds by id via `Combat.Make` (`:515-535`), so a defeated entity on `fled` comes back fresh.
4. Two `event` calls in a row: the second replaces the first (`StartEvent` overwrites `currentEvent`, `:484-491`). A choice whose `do` starts a new event keeps it open: `Perform` only ends the event when `!moved` (`:941`), and `StartEvent` sets `moved = true`. So chaining `subdued` from inside a `surrender` choice works; calling both from `combat_end` would not.
5. `EndFight` (`:609-628`) clears enemies, sets `run.won`, emits `combat_end` (kit hook opens the event), then runs the fight's `won` callback. A KO goes `Defeat(player)` → `Finish("knocked_out")` with no `combat_end`.
6. ef-sim: kit items' tags/props layer over `item_stats`; items given during a run land on the ground and are never carried (`tools/EfSim/KitBridge.cs:41-46`), so the loot change only shifts random draws in the sim; `Fits` always true.

### Key Files

> Paths relative to the target repo (the worktree once created).

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/combat.json` | Hits, kit hooks | `land_hit` soft param; shot retune; `swing_hit` soft param; melee/gun_butt pass soft; `defeated` branch; list clears; `combat_end` ordering |
| `ExpeditionFramework/rules.json` | Shared effects | `item_stats` tags; `subdued_check`, `subdued_strip`, `subdued_leave`; Kade return case |
| `ExpeditionFramework/events.json` | Events | New `subdued` event; surrender choices chain to it and count `kills_human` |
| `ExpeditionFramework/enemies.json` | Kade | `memory.rival_soft` on defeat |
| `ExpeditionFramework/kit.json` | `run_end` | Security clean-work term |
| `ExpeditionFramework/loot.json` | Loot | NL 10mm in enforcer kit |
| `Localization/en.csv`, `zh.csv` | Text | 13 new keys each |
| `sim.json` | ef-sim | `pack_baton` kit, bot rules, new row, control expect, offered ids |
| `README.md` | Docs | New section, ledger/rival/city/testing/balance/differences |

### Dependencies
- **Requires:** Night reputation (`7938963`) and fix `bcb8fc3` on `master` (present).
- **Blocks:** Nothing recorded.

### Constraints
- Never edit the framework. Never build NER's csproj.
- Every player-facing string in both `en.csv` and `zh.csv` (lint checks zh against en).
- ef-sim rows: append new rows after existing ones; never reorder or reseed existing rows.
- Gates run from the framework folder: `E:\SteamLibrary\steamapps\common\Probably Stolen\Modding\ExpeditionFramework`.
- Commits via `stage-n-commit.ps1` from PowerShell; subject ≤ 72 chars; code commits need a body; trailer `Co-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>`. User's git hook blocks `--amend`, branch deletion, `stash drop`: never retry or bypass.
- NER JSON files allow `//` comments; keep the existing style (2-space indent, one-line effect objects where neighbours use them).

### Assumptions
- A1: `heavy_pistol_ammo_nl` is a valid game item id (from proposal's game-asset research). Lint does not validate loot item ids.
- A2: "Bosses downed softly: flavor line only" means **no** mechanical difference: a soft-downed boss still counts in `run.kills` and `run.kills_human` (so it blocks the security clean-work term) and still drops.
- A3: `run.subdued` counts bodies resolved by `strip`/`leave_be` (not at defeat time), so SC5 holds without extra bookkeeping. `run.kills` no longer counts soft takedowns unless finished; the night log "N kills" reads accordingly.
- A4: `strip` and `leave_be` give the enforcer `rival_begin` outcome 2 (proposal table). Kade is never subdued (excluded by `!self.#rival`), so his walk-away rules are untouched.
- A5: The `pack_baton` row can beat Kade at least once in 2000 carried careful runs in the Annex. If V2 fails only on `rival_beaten` min 1 for that row, raise the fictional item's `sides` (not any real data) and rerun; record it in the log.
- A6: Greed/mercy/rep_robbed are +1 per choice (not per body), mirroring `surrender`.

### Impact Analysis
- **Direct:** files above.
- **Adjacent:** `bring_back` can now return stripped people (they "ran from you earlier" text is approximate); morale break unchanged (`run_off` still for bystanders); the night log kill count excludes unfinished takedowns; `item_stats` tags on `tazer`/`stun_baton`/`stun_gun` are global, so another pack reading `#non_lethal` on them will see the tag (intended: same tag the game would give).
- **Downstream:** Balance table: fists/gun butt are now soft (random-bot rows without a knife use them), the enforcer loot table total weight rises 14 → 15, and new settle/text dice shift streams. Measured in Step 9.

---

## Implementation

### Overview
Plumb one soft flag through `land_hit` (set before `damage`, reset after), branch the kit `defeated` hook on it, park subdued people on a list, resolve them in a post-fight event chained after `surrender`, and feed existing consumers (ledger, `rep_robbed`, `fled`, `rival_begin`, security settle). Then text, sim, gates, README.

Work in the projex worktree. Commit after Steps 1, 2–5 (one feature commit is fine), 6–7, 8, 10 per execute-projex; the plan and other `.projex/` docs stay as the execute workflow handles them.

---

### Step 1: Baseline

**Objective:** Have a 4000-run balance baseline of unchanged `bcb8fc3`.
**Confidence:** High
**Depends on:** None
**Do-Projex:** Encouraged

**Files:** none (output to the session scratchpad)

**Changes:** The planning step already ran it on the base checkout at `bcb8fc3`:
`C:\Users\BA\AppData\Local\Temp\claude\a48a32985dda25c5\057518b9-283c-4d89-bc27-9ae607bcf871\scratchpad\ner-baseline-bcb8fc3-4000.txt`.
Reuse it if it exists, contains the table and no `FAIL`. Otherwise, from the framework folder, before any edit:

```powershell
dotnet run -c Release --project tools/EfSim -- run "<worktree>" --runs 4000 *> "<scratchpad>\ner-baseline-bcb8fc3-4000.txt"
```
(several minutes; run in background).

**Rationale:** Facts require a fresh baseline before content changes; the planner's run is exactly that commit.
**Verification:** file has the header plus one table line per `sim.json` row (28 rows), `grep -c FAIL` = 0, last line `ef-sim night_expeditions_reborn: all checks passed`. (Planner's run: all three hold.)
**If this fails:** rerun the command; do not start Step 2 without a baseline.

---

### Step 2: Soft flag through hits, and the soft-round retune

**Objective:** SC2, SC6.
**Confidence:** High
**Depends on:** Step 1
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/combat.json`

**Changes:**

```jsonc
// Before (effects.land_hit):
"land_hit": [
  { "damage": { "amount": "run.dmg", "armor": "ignore" } },
  { "after_hit": {} }
],

// After:
// run.soft is 1 only while this hit's damage lands, so the kit's defeated hook (which fires inside damage) can tell a
// non-lethal takedown from a kill. Every other path that could defeat someone sees 0.
"land_hit": {
  "params": { "soft": 0 },
  "do": [
    { "set": { "var": "run.soft", "value": "arg.soft" } },
    { "damage": { "amount": "run.dmg", "armor": "ignore" } },
    { "set": { "var": "run.soft", "value": 0 } },
    { "after_hit": {} }
  ]
},
```

```jsonc
// Before (effects.shot_hit, first lines):
{ "set": { "var": "run.stun", "value": 0 } },
{ "if": { "when": "item.round_soft", "then": [
  { "set": { "var": "run.dmg", "value": "max(1, run.dmg / 2)" } },
  { "set": { "var": "run.stun", "value": "dice(1, 2) == 2" } }
] } },
{ "if": { "when": "run.natural == 20", "then": [ { "set": { "var": "run.dmg", "value": "run.dmg * 2" } } ] } },
{ "set": { "var": "run.dmg", "value": "max(1, run.dmg - (item.round_ap ? 0 : val.armor))" } },
... say cases unchanged ...
{ "land_hit": {} }

// After (armor first, then soft halves; dice draws stay in the same order):
{ "set": { "var": "run.stun", "value": 0 } },
{ "if": { "when": "run.natural == 20", "then": [ { "set": { "var": "run.dmg", "value": "run.dmg * 2" } } ] } },
{ "set": { "var": "run.dmg", "value": "max(1, run.dmg - (item.round_ap ? 0 : val.armor))" } },
// A soft round loses half of what gets through armor, so it lands at about half a normal hit.
{ "if": { "when": "item.round_soft", "then": [
  { "set": { "var": "run.dmg", "value": "max(1, run.dmg / 2)" } },
  { "set": { "var": "run.stun", "value": "dice(1, 2) == 2" } }
] } },
... say cases unchanged ...
{ "land_hit": { "soft": "item.round_soft" } }
```

```jsonc
// Before (effects.swing_hit):
"params": { "sides": 3, "stuns": 0 },
...
        { "land_hit": {} }

// After:
"params": { "sides": 3, "stuns": 0, "soft": 0 },
...
        { "land_hit": { "soft": "arg.soft" } }
```

```jsonc
// Before (kits.fighting interaction "melee", check.success):
"success": [ { "swing_hit": { "sides": "item.sides", "stuns": "item.stuns" } } ],
// After (tag first: any pack opts a weapon in with item_stats tags ["non_lethal"]; stuns covers stun weapons that only carry the stat):
"success": [ { "swing_hit": { "sides": "item.sides", "stuns": "item.stuns", "soft": "item.#non_lethal || item.stuns" } } ],

// Before (interaction "gun_butt", check.success):
"success": [ { "swing_hit": { "sides": 3 } } ],
// After (fists and a gun butt knock people out):
"success": [ { "swing_hit": { "sides": 3, "soft": 1 } } ],
```

`weak_hit`'s `{ "land_hit": {} }` stays as is (soft defaults to 0).

**Rationale:** A param on `land_hit` (default 0) makes every unlisted path lethal by construction and resets the flag right after the only enemy-damage call, so it can never go stale (proposal risk 1). Halving after armor implements the answered retune; moving the soft block after the crit/armor lines keeps the dice order (gun_damage dice, then the soft stun die) unchanged for every shot.
**Verification:** V1, V4 (ordering), V5.
**If this fails:** `git checkout -- ExpeditionFramework/combat.json`.

---

### Step 3: Defeated branch and the subdued list in fight hooks

**Objective:** SC1, SC3 (combat side), SC5, SC7.
**Confidence:** High
**Depends on:** Step 2
**Verify-Projex:** Encouraged

**Files:** `ExpeditionFramework/combat.json` (`kits.fighting.on`)

**Changes:**

```jsonc
// combat_start — Before:
{ "list_clear": "surrendered" },
// After:
{ "list_clear": "surrendered" },
{ "list_clear": "subdued" },
```

```jsonc
// defeated — Before:
"defeated": [
  { "add": { "var": "run.kills", "value": 1 } },
  { "say": { "text": "{self}_down", "variants": 2, "tone": "good" } },
  { "drop": {} },
  { "if": { "when": "self.#human", "then": [ ...morale break, unchanged... ] } }
],

// After:
"defeated": [
  // A person put down by a soft hit (run.soft, set by land_hit around its damage) is out cold, not dead: no kill and no
  // drop yet; combat_end asks what to do with them. Bosses and Kade go down the usual way. run.kills_human counts the
  // people actually killed, for the security settle in run_end; Kade always gets up again, so he never counts.
  { "cond": [
    { "when": "run.soft && self.#human && !self.#boss && !self.#rival", "do": [
      { "say": { "text": "ne_down_soft", "variants": 3, "args": ["self.name"], "tone": "good" } },
      { "list_add": { "list": "subdued" } }
    ] },
    { "do": [
      { "add": { "var": "run.kills", "value": 1 } },
      { "add": { "var": "run.kills_human", "value": "self.#human && !self.#rival" } },
      { "say": { "cases": [
        { "when": "run.soft && self.#human && self.#boss", "text": "ne_down_soft_boss", "args": ["self.name"], "tone": "good" },
        { "text": "{self}_down", "variants": 2, "tone": "good" }
      ] } },
      { "drop": {} }
    ] }
  ] },
  { "if": { "when": "self.#human", "then": [ ...morale break, unchanged... ] } }
],
```

```jsonc
// combat_end — Before (loss branch):
{ "list_clear": "surrendered" },
// After:
{ "list_clear": "surrendered" },
{ "list_clear": "subdued" },

// combat_end — Before (end of win branch):
{ "if": { "when": "list_size(surrendered) > 0", "then": [
  { "say": { "text": "ne_surrender_prompt", "args": [ { "list": "surrendered" } ] } },
  { "event": "surrender" }
] } }
// After (one event replaces another, so the subdued choice waits for the surrender choice; see events.json):
{ "cond": [
  { "when": "list_size(surrendered) > 0", "do": [
    { "say": { "text": "ne_surrender_prompt", "args": [ { "list": "surrendered" } ] } },
    { "event": "surrender" }
  ] },
  { "do": [ { "subdued_check": {} } ] }
] }
```

**Rationale:** Verified the framework emits `defeated` inside `damage` and runs kit hooks before Kade's own hook, so `run.soft` is current here and in `ne_enemy_rival.on.defeated`. A KO never emits `combat_end` and the run ends, so KO bodies count nothing (SC5).
**Verification:** V1, V2 (no runtime FAIL, offered ids), V5.
**If this fails:** revert `combat.json` hunks of this step.

---

### Step 4: Shared effects, item tags, Kade

**Objective:** SC4 (per-body effects), SC8, SC11 (tags).
**Confidence:** High
**Depends on:** Step 3

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/enemies.json`

**Changes (rules.json):**

1. Add an `item_stats` section after `item_groups` (before `values`):

```jsonc
  // NER's own stun weapons count as non-lethal through the same tag any pack can give its items
  // (item_stats tags add up across packs). Combat logic only ever reads the tag or the stuns stat, never item ids.
  "item_stats": {
    "tazer": { "tags": ["non_lethal"] },
    "stun_baton": { "tags": ["non_lethal"] },
    "stun_gun": { "tags": ["non_lethal"] }
  },
```

2. In `effects`, right after `spare`, add:

```jsonc
    // Anyone knocked out cold in the fight just won (list subdued) waits on the player. Called from combat_end, and from
    // the surrender choices when both happened, since one event replaces another.
    "subdued_check": [
      { "if": { "when": "list_size(subdued) > 0", "then": [
        { "say": { "text": "ne_subdued_prompt", "args": [ { "list": "subdued" } ] } },
        { "event": "subdued" }
      ] } }
    ],
    // Robbing someone out cold. The subdued enemy is self. They wake up and may come back later tonight, like someone
    // who ran (the peddler can't: the cart is left behind).
    "subdued_strip": [
      { "add": { "var": "run.subdued", "value": 1 } },
      { "drop": {} },
      { "if": { "when": "!self.#cart", "then": [ { "list_add": { "list": "fled" } } ] } },
      { "if": { "when": "self.#enforcer", "then": [ { "rival_begin": { "outcome": 2 } } ] } }
    ],
    // Leaving someone out cold where they fell. The subdued enemy is self.
    "subdued_leave": [
      { "add": { "var": "run.subdued", "value": 1 } },
      { "if": { "when": "self.#enforcer", "then": [ { "rival_begin": { "outcome": 2 } } ] } }
    ],
```

3. In `rival_shows`, insert one case directly above the `memory.rival_last == 3` case:

```jsonc
        { "when": "memory.rival_last == 3 && memory.rival_soft", "text": "ne_rival_again_subdued" },
        { "when": "memory.rival_last == 3", "text": "ne_rival_again_beaten" },
```

   Also extend the comment above `rival_outcome` with one sentence: `memory.rival_soft is 1 when the latest time you put him down was a non-lethal hit (enemies.json).`

**Changes (enemies.json, `ne_enemy_rival`):**

```jsonc
// Before:
"on": {
  "defeated": [ { "rival_outcome": { "outcome": 3 } } ]
}
// After (runs inside the same damage as the kit's defeated hook, so run.soft is still this hit's):
"on": {
  "defeated": [
    { "set": { "var": "memory.rival_soft", "value": "run.soft" } },
    { "rival_outcome": { "outcome": 3 } }
  ]
}
```

**Rationale:** Per-body effects mirror `spare`/`drop` usage so `for_each` + `bind` reuse proven patterns. `memory.rival_soft` is a 0/1 "latest beating was soft" flag: only outcome 3 writes it and the return line also requires `rival_last == 3`, so it never reads stale. `rival_met == 1` cases cannot have `rival_last == 3`, so placement after them is safe.
**Verification:** V1, V3, V2 (pack_baton row).
**If this fails:** revert the two files.

---

### Step 5: The subdued event and the surrender chain

**Objective:** SC3, SC4.
**Confidence:** High
**Depends on:** Step 4

**Files:** `ExpeditionFramework/events.json`

**Changes:**

1. `surrender.spare.do`: after `{ "list_clear": "surrendered" }` add `{ "subdued_check": {} }`.
2. `surrender.finish.do`: inside its `for_each` add `{ "add": { "var": "run.kills_human", "value": 1 } }` after the `run.kills` line; after `{ "list_clear": "surrendered" }` add `{ "subdued_check": {} }`.
3. Directly after the `surrender` event add:

```jsonc
    // Someone you knocked out cold (list subdued) lies at your feet after the fight. Every choice costs something: their
    // gear is robbing the helpless and they may come back for you, leaving them gives up the loot, finishing it is loud.
    // Leaving the fight any other way leaves them out of the ledger (combat_end clears the list).
    "subdued": {
      "choices": [
        {
          "id": "strip", "label": "ne_subdued_strip", "info": [ { "text": "ne_subdued_strip_info", "tone": "bad" } ], "group": "explore",
          "do": [
            { "add": { "var": "run.ledger_greed", "value": 1 } },
            { "add": { "var": "run.rep_robbed", "value": 1 } },
            { "say": "ne_subdued_stripped" },
            { "for_each": { "in": "subdued", "do": [ { "bind": { "self": "target", "do": [ { "subdued_strip": {} } ] } } ] } },
            { "list_clear": "subdued" }
          ]
        },
        {
          "id": "leave_be", "label": "ne_subdued_leave", "info": [ { "text": "ne_subdued_leave_info" } ], "group": "explore",
          "do": [
            { "add": { "var": "run.ledger_mercy", "value": 1 } },
            { "say": "ne_subdued_left" },
            { "for_each": { "in": "subdued", "do": [ { "bind": { "self": "target", "do": [ { "subdued_leave": {} } ] } } ] } },
            { "list_clear": "subdued" }
          ]
        },
        {
          "id": "finish_off", "label": "ne_surrender_finish", "info": [ { "text": "ne_surrender_finish_info", "tone": "bad" } ], "group": "attack",
          "do": [
            { "add": { "var": "run.ledger_greed", "value": 1 } },
            { "add": { "var": "run.rep_robbed", "value": 1 } },
            { "alarm": 2 },
            { "say": { "text": "ne_subdued_finished", "tone": "bad" } },
            { "for_each": { "in": "subdued", "do": [
              { "add": { "var": "run.kills", "value": 1 } },
              { "add": { "var": "run.kills_human", "value": 1 } },
              { "bind": { "self": "target", "do": [ { "drop": {} } ] } }
            ] } },
            { "list_clear": "subdued" }
          ]
        }
      ]
    },
```

**Rationale:** Verified (`ExpeditionRun.cs:941`) that a choice which starts another event keeps the new one open, so chaining from the surrender choices is the only correct ordering. `finish_off` reuses the surrender's "Finish it"/"Loud" keys.
**Verification:** V1, V2 (offered `strip`, `leave_be`, `finish_off`; no "scene with no options"/stuck run).
**If this fails:** revert `events.json`.

---

### Step 6: Security clean-work term and enforcer loot

**Objective:** SC9, SC10.
**Confidence:** High
**Depends on:** Step 5
**Do-Projex:** Encouraged

**Files:** `ExpeditionFramework/kit.json`, `ExpeditionFramework/loot.json`

**Changes (kit.json `run_end`, security `rep_settle`):**

```jsonc
// Before:
{ "rep_settle": { "n": "run.turf_security ? (run.cleared ? 50 : 0) - (run.ledger_noise >= 12 ? 75 : 0) : 0", "home": ..., ... } },
// After (only the n expression changes):
{ "rep_settle": { "n": "run.turf_security ? (run.cleared ? 50 : 0) + (run.subdued > 0 && run.kills_human == 0 ? 25 : 0) - (run.ledger_noise >= 12 ? 75 : 0) : 0", "home": ..., ... } },
```
Add one comment line above it: `// Security also likes clean work: someone put down and left alive (run.subdued), and nobody killed, adds 25 once a night.`

**Changes (loot.json `ne_drop_enforcer_kit`)**, after the `heavy_pistol_ammo` entry:

```json
        {
          "item": "heavy_pistol_ammo_nl",
          "weight": 1
        },
```

**Rationale:** One term inside the existing once-a-night settle (never per takedown) as answered; the settle's hearing chance, cap and budget apply unchanged. Weight 1 of 15 keeps the rounds rare.
**Verification:** V1, V6.
**If this fails:** revert the two hunks.

---

### Step 7: Text (en + zh)

**Objective:** Every new key in both files.
**Confidence:** High
**Depends on:** Steps 3–5
**Do-Projex:** Encouraged

**Files:** `Localization/en.csv`, `Localization/zh.csv`

**Changes:** insert after the `ne_surrender_tip_boss` line in each file (anchor by key, not line number):

en.csv:
```
ne_down_soft_0,{0} folds up and stays down, still breathing.
ne_down_soft_1,{0} hits the floor and doesn't get up. Out cold, not dead.
ne_down_soft_2,{0} slumps against the wall, eyes rolled back. Still breathing.
ne_down_soft_boss,{0} goes down and stays down, out cold. Whatever they ran here, they're done running it tonight.
ne_subdued_prompt,Out cold at your feet: {0}.
ne_subdued_strip,Take their gear
ne_subdued_strip_info,Robbing the helpless. They'll wake up and may come looking
ne_subdued_leave,Leave them be
ne_subdued_leave_info,Walk away with nothing
ne_subdued_stripped,While they sleep it off you take anything worth having.
ne_subdued_left,You step over them and leave them where they fell, still breathing.
ne_subdued_finished,They never wake up. It isn't quiet.
```
zh.csv:
```
ne_down_soft_0,{0} 蜷缩着倒下，没再起来，还有呼吸。
ne_down_soft_1,{0} 摔在地上爬不起来。只是昏过去了，没死。
ne_down_soft_2,{0} 顺着墙滑坐下去，翻着白眼，还在喘气。
ne_down_soft_boss,{0} 倒下后再没起来，昏死过去。不管对方在这里管着什么，今晚都管不了了。
ne_subdued_prompt,昏倒在你脚边：{0}。
ne_subdued_strip,拿走对方的装备
ne_subdued_strip_info,趁人之危。对方醒来后可能会来找你
ne_subdued_leave,随对方去吧
ne_subdued_leave_info,空手离开
ne_subdued_stripped,趁对方昏迷，你把值钱的东西搜刮一空。
ne_subdued_left,你跨过对方，任其躺在原地，还在喘气。
ne_subdued_finished,对方再也没醒过来。动静小不了。
```
and after the `ne_rival_again_fled` line:

en: `ne_rival_again_subdued,Kade again. Last time you put him down without killing him, and he still hasn't decided whether to thank you for it.`
zh: `ne_rival_again_subdued,又是凯德。上次你把他打倒却没要他的命，他还没想好该不该谢你。`

**Rationale:** One generic soft line set (3 variants, `{0}` name) instead of 15 per-enemy keys; `finish_off` reuses surrender keys. Total 13 keys per file.
**Verification:** V1 (strict lint checks zh vs en and missing keys), V7.
**If this fails:** fix the CSV lines lint names.

---

### Step 8: ef-sim coverage

**Objective:** SC11 (pack-tag proof), SC3 coverage, Kade control.
**Confidence:** Medium (A5)
**Depends on:** Steps 2–7

**Files:** `sim.json`

**Changes:**

1. `kits`: add after `random2`:
```json
    "pack_baton": {
      "credits": 60,
      "items": [
        { "id": "bandage_item", "count": 3 },
        { "id": "pack_baton", "tags": ["melee", "weapon", "in_hand", "non_lethal"], "props": { "sides": 6, "bonus": 2 } }
      ]
    }
```
   (`pack_baton` is a fictional id no NER file names and with no `stuns`: it stands for another pack's item tagged through `item_stats`, so only the tag can make its hits soft. With a melee weapon in hand `gun_butt` is not offered.)
2. `bots.careful`: insert after `{ "when": "val.scene.event", "pick": ["spare", "search"] },` → `{ "when": "val.scene.event", "pick": ["leave_be"] },`
   `bots.greedy`: insert after its identical `spare` rule → `{ "when": "val.scene.event", "pick": ["strip"] },`
3. Row 2003 (`ne_annex`, `smg-5med`, `careful`, seed 2003): add `"rival_soft": 0` to its `memory.expect` (lethal kit never marks Kade soft; expectation only, play unchanged).
4. Append a row at the **end** of `runs`:
```json
    { "area": "ne_annex", "kit": "pack_baton", "bot": "careful", "runs": 2000, "seed": 2006,
      "memory": { "start": { "rival_met": 1, "rival_spared": 1, "rival_last": 2 }, "carry": true,
                  "expect": { "rival_beaten": { "min": 1 }, "rival_soft": 1 } } }
```
5. `expect.offered`: append `"strip", "leave_be", "finish_off"`.

**Rationale:** ef-sim loads only the framework and NER, so a kit item tagged `non_lethal` is the faithful stand-in for another pack's `item_stats` tag (kit tags layer over `item_stats` the same way). `rival_soft` = 1 can only happen if Kade's beating went through the tag path; row 2003 is the lethal control. Bot rules name only the new ids, so no other decision changes.
**Verification:** V2.
**If this fails:** see A5; never touch existing rows' seeds/order.

---

### Step 9: Gates and balance

**Objective:** SC12.
**Confidence:** High
**Depends on:** Step 8

**Files:** none (outputs to scratchpad)

**Changes:** run V1, then V2 (4000 runs, background, output to `<scratchpad>\ner-nonlethal-4000.txt`). Compare the seven balance-table rows (careful/greedy × Sump SMG/handmade, Annex SMG/shotgun/handmade, Foundry SMG/shotgun: KO% and clear%) against the Step 1 baseline. Expected drift is small because those kits carry a lethal knife and in the sim never carry looted rounds; the shift comes from the loot weight change and moved dice. Drift > 3 points in any cell: investigate (look for a soft path leaking into a lethal kit) before Step 10; ≤ 3: accept.

**Verification:** V1, V2, J1.
**If this fails:** bisect by reverting Steps 6 (loot) and 2 (retune) one at a time on a scratch copy.

---

### Step 10: README

**Objective:** SC11 (docs), SC12 (table).
**Confidence:** High
**Depends on:** Step 9

**Files:** `README.md`

**Changes:**
1. New section `## Non-lethal takedowns` between "The rival" and "The city hears", covering: what counts as soft (a gun or round tagged `non_lethal`, a melee weapon tagged `non_lethal` or with `stuns`, fists and gun butt); soft rounds lose armor first, then half; a person (not a boss, not Kade) knocked out by a soft hit is out cold, not dead; the three choices as a table (Ledger / city / Kade / comeback / loot per choice, as in SC4); leaving the fight any other way counts nothing; bosses get a line only; animals and machines are still only stunned; enforcers rarely carry 10mm non-lethal rounds; and **"Making an item non-lethal from another pack"**: add `{"item_stats": {"my_taser": {"tags": ["non_lethal"]}}}` in that pack's own data (melee items also need `melee` and `sides`), no NER or framework change; NER does the same for `tazer`, `stun_baton`, `stun_gun`; Gunsmith's `gsx_ll_pistol`/`gsx_riot_gun` already work this way.
2. Ledger table: Mercy adds "leave someone you knocked out where they fell"; Greed adds "take the gear of, or finish, someone you knocked out".
3. The rival: one sentence on `memory.rival_soft` and his line after a non-lethal beating; add `memory.rival_soft` to the save-keys sentence.
4. The city hears table: Lower level −0.25 row text becomes "Robbed a stranger, finished off people who gave up, or robbed or finished someone you knocked out"; new row "In the Annex, knocked someone out and killed nobody | Security | +0.25".
5. Testing: "The last five rows" → "The last six rows"; row three also requires `memory.rival_soft` to stay 0; describe the sixth row (fictional pack-tagged baton, Kade beaten at least once, `rival_soft` 1).
6. Balance table: replace numbers with the Step 9 run (same rounding style); keep the "Original" column.
7. Differences from the original: bullets for soft rounds (armor before halving; the original halved first), non-lethal takedowns and the subdued choice, fists/gun butt knock out, rare non-lethal 10mm in enforcer drops.

**Rationale:** Required by the pack-extensibility answer and by the balance table changing.
**Verification:** V8, J2.
**If this fails:** revert `README.md`.

---

## Verification Plan

Run from the framework folder (`cd "E:\SteamLibrary\steamapps\common\Probably Stolen\Modding\ExpeditionFramework"`); `<wt>` is the worktree (or repo) path. Grep commands run from `<wt>`.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | SC12, all steps | `dotnet run -c Release --project tools/EfSim -- lint "<wt>" --strict` | `0 error(s), 0 warning(s)` | bad JSON/refs, unknown effect/param, zh/en key mismatch, missing text |
| V2 | SC1–5, SC8, SC11, SC12 | see block V2 | exit `0`; FAIL count `0`; last line `ef-sim night_expeditions_reborn: all checks passed` | runtime text/arg errors, stuck runs, scene with no options, unoffered `strip`/`leave_be`/`finish_off`, `rival_soft` not 1 on pack row (tag path broken) or not 0 on row 2003 (soft leaking into lethal kit), broken rival/ledger/rep rows |
| V3 | SC11 | see block V3 | first: no output (exit 1); second: `3` | logic keyed on item ids; tags missing |
| V4 | SC6 | see block V4 | `0` | halving still before armor |
| V5 | SC2 | see block V5 | `5` | a hit path not passing soft; flag not reset |
| V6 | SC9, SC10 | see block V6 | `1`; `1` | missing clean-work term or loot entry |
| V7 | Step 7 | see block V7 | `…/en.csv:13`, `…/zh.csv:13` | missing key in one language |
| V8 | SC11 docs | see block V8 | ≥ `3`; ≥ `2` | pack opt-in / Kade memory undocumented |
| V9 | SC5, SC3 | see block V9 | combat `2`, events `3`; events `2`, combat `1` | list not cleared on start/loss; surrender not chaining |

V2 (PowerShell, from the framework folder; several minutes, run in background):

```powershell
dotnet run -c Release --project tools/EfSim -- run "<wt>" --runs 4000 *> "<scratch>\ner-nonlethal-4000.txt"; $LASTEXITCODE
(Select-String -Path "<scratch>\ner-nonlethal-4000.txt" -Pattern 'FAIL').Count
```

Commands for V3–V9 (Git Bash, from `<wt>`):

```bash
# V3
grep -nE '"(tazer|stun_baton|stun_gun|small_pistol_ammo_nl|heavy_pistol_ammo_nl|gsx_ll_pistol|gsx_riot_gun)"' \
  ExpeditionFramework/combat.json ExpeditionFramework/events.json ExpeditionFramework/kit.json \
  ExpeditionFramework/enemies.json ExpeditionFramework/areas.json
grep -cE '"(tazer|stun_baton|stun_gun)": \{ "tags": \["non_lethal"\] \}' ExpeditionFramework/rules.json
# V4
awk '/round_ap \? 0 : val.armor/{a=NR} /max\(1, run.dmg \/ 2\)/{h=NR} END{exit !(a && h && a<h)}' ExpeditionFramework/combat.json; echo $?
# V5
grep -cF -e '"soft": "item.#non_lethal || item.stuns"' -e '"swing_hit": { "sides": 3, "soft": 1 }' \
  -e '"land_hit": { "soft": "item.round_soft" }' -e '"land_hit": { "soft": "arg.soft" }' \
  -e '"set": { "var": "run.soft", "value": 0 }' ExpeditionFramework/combat.json
# V6
grep -cF 'run.subdued > 0 && run.kills_human == 0 ? 25 : 0' ExpeditionFramework/kit.json
grep -cF '"heavy_pistol_ammo_nl"' ExpeditionFramework/loot.json
# V7
grep -cE '^ne_(down_soft_[0-2]|down_soft_boss|subdued_(prompt|strip|strip_info|leave|leave_info|stripped|left|finished)|rival_again_subdued),' \
  Localization/en.csv Localization/zh.csv
# V8
grep -c 'non_lethal' README.md; grep -c 'rival_soft' README.md
# V9
grep -cF '"list_clear": "subdued"' ExpeditionFramework/combat.json ExpeditionFramework/events.json
grep -cF '"subdued_check"' ExpeditionFramework/events.json ExpeditionFramework/combat.json
```

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| J1: balance-table cells within 3 points of the Step 1 baseline, or the drift explained | SC12 | Sim output is a text table; tolerance and cause need reading two runs side by side |
| J2: README new section reads correctly and matches the data (choices table, opt-in example) | SC11 | Prose accuracy |
| J3: Read the final `defeated` hook and `subdued` event against SC1/SC4/SC7 (bosses/Kade excluded from subdued, kills_human per path, per-choice vs per-body counters) | SC1, SC4, SC7 | The sim exercises the paths but checks no `run.` var; per-branch counter values need reading |
| J4: zh text reads naturally and keeps `{0}` | Step 7 | Language quality |

### Acceptance Criteria Validation
| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| SC1 | V2, J3 | subdued path taken, no crash; hook reads right |
| SC2 | V5, V2 | 5 soft wiring lines; pack row proves melee tag path |
| SC3 | V2, V9 | new ids offered; chain present |
| SC4 | V2, J3 | choices run without FAIL; counters per spec |
| SC5 | V9, J3 | lists cleared on start and loss; KO never reaches combat_end |
| SC6 | V4 | armor line before halving |
| SC7 | J3, V7 | boss line key exists and case gated on `self.#boss` |
| SC8 | V2 | `rival_soft` 1 on pack row, 0 on row 2003 |
| SC9 | V6, J3 | term present in security `n` only |
| SC10 | V6 | entry present |
| SC11 | V2, V3, V8, J2 | tag-only detection, tags present, docs present |
| SC12 | V1, V2, J1 | lint clean, sim clean, balance accepted |

---

## Rollback Plan

1. Abandon the projex worktree branch (`projex-abandon.ps1`) or `git checkout -- .` in the worktree; nothing lands on `master` in this chain.
2. If commits were made on the branch, `git revert` them on the branch (no `--amend`, no branch deletion).

---

## Notes

### Risks
- `bring_back` text ("the one who ran from you earlier") for a stripped person is approximate: accepted; a dedicated comeback line is a follow-up.
- A fight whose `won` callback moves to the next room would skip the subdued event (same as surrender today); the list is cleared at the next `combat_start`, so it counts nothing.
- Fists/gun butt now soft: humans beaten bare-handed are subdued instead of killed (random-bot rows). Measured in Step 9.
- A5: pack row may not beat Kade at 2000 carried runs → tune only the fictional item.

### Split decision
No split — heuristic tripped (10 steps, ~720 lines / 42 KB) but steps are tightly coupled: lint fails on missing keys between Steps 3–7, and every gate needs the whole change. Single scope (NER pack).

### Open Questions
- [ ] None.
