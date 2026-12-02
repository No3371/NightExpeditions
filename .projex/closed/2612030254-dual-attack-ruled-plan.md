# Dual attack, as ruled: any two short weapons in hand, a free swing, a shot at −3

> **Status:** Complete
> **Completed:** 2026-12-03
> **Walkthrough:** 2612030254-dual-attack-ruled-walkthrough.md
> **Log:** 2612030254-dual-attack-ruled-log.md
> **Author:** Claude Opus 5.5 (plan-projex subagent)
> **Parent:** 2611291839-dual-attack-plan.md
> **Source:** 2611291839-dual-attack-plan.md (Escalated: § Ruled shape, both 2026-12-02 Revision Log entries) + user rulings, decisions interview 2026-12-02 (2611302101-decisions-to-review-memo.md § Rulings → Dual wield, Opened up, Order of work 4; § Revision follow-ups). Original request: "Duel attack option for dual melee or dual guns. Less accurate, but rolls both attack."
> **Related Projex:** 2611291839-dual-attack-plan.md (superseded by this plan) | 2611291839-dual-hand-items-plan.md, 2611291839-dual-hand-items-walkthrough.md (ExpeditionFramework, upstream, **Requires**; closed: EF `main` dc9de33) | 2611291839-cover-and-guard-plan.md, 2611291839-cover-and-guard-walkthrough.md (NE, closed bb64200: Guard, `opened`, cover 0 vs close blows) | 2611291839-guard-dual-rebalance-plan.md (ButcherHunt, downstream; Blocked on this) | 2611291759-margin-tiers-plan.md (NE, closed e101f57: `shoot`'s `adv`) | 2611291818-steady-nerve-plan.md (NE, closed f7fb8b1: no edge on attacks) | 2611302101-decisions-to-review-memo.md (rulings)
> **Worktree:** Yes

**Blocked on (cleared 2026-12-03, EF `main` dc9de33):** EF `2611291839-dual-hand-items-plan.md` closing onto EF `main` (pairing never picks the item itself, `bind` `item`/`with`, `item_sound`, ef-sim two hands, the `odds` info piece). Its branch had no commits at planning time. → `Ready` when it lands.

---

## Summary

Three new attack buttons, one per pair of weapons in hand:

| Button | id | Offered when | Rolls |
|---|---|---|---|
| *Fire both* | `dual_shoot` | two guns in hand, both reach < 6, both loaded; any distance | stronger gun's shot −3, then the other's shot −3 |
| *Strike with both* | `dual_swing` | two melee weapons in hand; focused enemy close | best blade's swing, then the other's swing; both at full odds |
| *Strike and shoot* | `dual_mixed` | a melee weapon + a loaded gun of reach < 6; focused enemy close | the swing at full odds, then the shot −3 |

Each button shows both weapons' odds (EF `odds` info piece). The second roll goes at the first roll's target, or at the
enemy the focus moved to if the first dropped it (a blade only at a close one). `shoot` and `melee` lose their inline
pieces to shared effects first (proved byte-neutral), so a dual roll is the same shot or swing as the single button.

Measurement: only 31 of 167 sim rows can move (kits with a short gun + a blade, and every `random`-bot row): SMG and
shotgun kits (reach 7) never dual, so the other 136 rows must stay byte-identical. 7 of the 20 gate pairs move. Five
staged runs (M0-M4) isolate the refactor, the new buttons, the bots and the new rows; a ladder that keeps every ruling
protects the gate (Foundry over Annex ≥ +3.0 pp at 4000 runs; +4.48 now).

**Scope:** NE repo: `ExpeditionFramework/{combat,rules}.json`, `Localization/{en,ja,zh}.csv`, `sim.json`, `docs/{rules,melee,balance,testing,extending}.md`.
**Estimated Changes:** `combat.json` (6 shared effects, 3 of them extracted from `shoot` / `melee`; 3 actions), `rules.json` (1 value), 8 text keys × 3 locales, `sim.json` (42 pick-list edits in 15 bots, 1 info bot, 2 kits, 8 rows, 2 tally names, 3 `expect.offered` ids), 5 docs.

### Ruled shape (inputs: fixed, never ladder knobs)

| Rule | Ruling (2026-12-02) | Here |
|---|---|---|
| Pairs | two guns, two blades, **or a gun + a blade** | three buttons |
| Swing | **no penalty**; two blades: **both** swings free | dual swings use `melee`'s check unchanged |
| Shot | **−3** | `val.dual_shot_pen` = 3, on every dual shot |
| Long gun | **no dual with a gun of reach 6+** (SMG, shotgun) | `uses` filter (`item.reach < 6`, `with.reach < 6`), not a penalty |
| Heavy | **no heavy tag for now**: every melee weapon may dual | no melee filter |
| Odds | **both weapons' odds on the button** | two EF `odds` pieces per button |
| Opened | **+3** to both dual swings (and BH's Step inside, downstream) | `melee_mod` already reads `target.opened`, a 2-turn status no swing clears: both swings get it, no new code |
| Bots | every plan that edits bots updates `trader` too | `trader` is one of the 15 bots edited |

### Settled decisions (this plan; defaults where the old plan left questions open, see § Open Questions)

| Decision | Choice | Why |
|---|---|---|
| One button per shape | `dual_shoot`, `dual_swing`, `dual_mixed` | Each shape has its own lead check (shot or swing) and offer rule; one action with a `cond` would show one check's dice. Distinct ids let bots and ButcherHunt pick per shape |
| Mixed pair: who leads | **The blade** (action check = swing; the shot runs second under `bind`) | The swing reaches only a close enemy, the shot any: blade first, a kill by the swing sends the shot to the next enemy anywhere; gun first, a kill by the shot leaves the blade a close enemy or nothing. Same rolls, fewer wasted |
| Mixed pair at a far enemy | **No button** (`where: target.close`); *Fire* and *Strike* (rush) as today | A rush is its own choice (−2, exposed; Strike's label says so); a shot-only "dual" would be *Fire* at −3 |
| Two blades at a far enemy | No button (same `where`) | Strike already rushes; rushing in with both hands up is not a move |
| Two guns | Any distance; both loaded; the higher firepower leads | A dry second gun → the player uses *Fire*; reload stays one gun a press |
| Aim | Steadies one shot: `dual_shoot` clears `run.aim` before the second gun; `dual_mixed` clears it after its shot | Aim steadies one gun |
| Second roll | First roll's target if standing; else the focused enemy (a blade: only if close); else "finds no one" and a gun spends no round | One button per fight, no target pairs (a target per roll would be enemies² buttons); re-aim uses EF's own focus move |
| Noise, rounds, wear | Each shot: its round, its `alarm`, plated tally, 5% wear, brass (`shot_prep`). Swings: none | Two shots are two shots |
| Exposed | Once per press (`start_swing` in `dual_swing` and `dual_mixed`; a status, not stacked) | A second blow in the same turn changes nothing |
| Sound | Each gun via EF `item_sound` (`gun_sound` effect; a suppressed gun keeps `shot_prep`'s silenced sound); EF holds a second shot in a frame back 0.45 s | The action-level `"sound": "item"` reaches the pressed item only |
| Shared pieces | `shot_prep`, `shot_miss`, `blade_hit` extracted from `shoot` / `melee` (identity-checked); `gun_sound`, `dual_second`, `dual_roll` new | A dual roll can't drift from the single button |
| No `adv` on dual shots | Left out | `long_gun_tight` reads 0 for every gun that can dual (reach < 6); copying it would be dead text |
| Bot policy | Press the dual first whenever offered: combat `[dual_shoot, dual_mixed, shoot, reload, dual_swing, melee, …]`; plated `[dual_swing, melee, gun_butt]` (a mixed press spends a round on plating, which that rule exists to avoid); tight `[dual_swing, melee]` (the tight-room rule stays a blade rule) | What a player reading "a free extra swing" does: the upper bound of dual's worth. One info bot (`careful_nodual`) is the floor |
| Bot policy and the gate | **Never a ladder rung** | Changing how the bot plays to pass the gate hides the balance move instead of fixing it |

Illustrative odds (d20 meet-or-beat, defence 10): a pistol shot at mod +1 is 60%, in a dual 45%; a combat knife (+1)
swing close is 60% alone or in a dual. A close turn with pistol + knife: one 60% shot today → one 60% swing and one
45% shot. Two knives: one 60% swing → two.

### Interactions

| With | Effect |
|---|---|
| Guard (cover-and-guard) | Unchanged: two blades guard +5 (`guard_def`); a block opens the enemy: +3 to both dual swings for 2 turns |
| Cover | A dual press is an attack; cover's +1 to shots (`player.shot_mod`) reaches both shots |
| Tight rooms | No long gun duals, so no `adv`; each unsuppressed shot +2 alarm; a reach-6+ blade's −1 (`melee_reach`) per swing |
| Per-enemy distance | Heavy-gun terms read the shot's own target; swings only close |
| Margin tiers | Attacks stay binary (no `strong` / `bad`) |
| Nerve (steady) | No edge on attacks: unchanged |
| `steady` status (+2 shots) | `player.shot_mod`: both shots |
| Plated | No special case: each shot glances; each swing ignores plating as a swing does |
| Butcher (BH) | `gun` kit (pistol + knife) gets `dual_mixed` when he is close; BH re-measures (downstream plan) |

---

## Objective

### Problem / Gap / Need

The game gives the player two hand slots that take any item, but NE attacks with one weapon a turn. The user ruled a
dual attack for any two short weapons: a free extra swing, a shot at −3, both odds on the button. The old plan's
design (no mixed pair, flat −3/−5, row identity) no longer holds.

### Success Criteria

- [ ] C1: Offers: `dual_shoot` exactly when two firearms in hand both have reach < 6 and `loaded > 0`; `dual_swing` exactly when two melee weapons are in hand and the focus is close; `dual_mixed` exactly when a melee weapon and a loaded firearm of reach < 6 are in hand and the focus is close. Never with a reach-6+ gun.
- [ ] C2: Rolls: the lead roll is the action's check, the second runs under `bind`; every dual shot's mod = `val.shot_mod - val.dual_shot_pen` (3); every dual swing's mod = `melee`'s; each gun spends a round, rolls jam/wear, raises its alarm; aim on one shot; the second roll re-aims as § Settled decisions.
- [ ] C3: The `shoot` / `melee` refactor is behavior-neutral: M1 table + digest identical to M0, every row.
- [ ] C4: Every dual button shows two odds lines, one per weapon (EF `odds` pieces; no automatic line).
- [ ] C5: 8 text keys in en, ja, zh on the same line numbers; lint `0 error(s)`, warnings = Step 0's.
- [ ] C6: Isolation: M2 changes only `random`-bot rows; at M3 every row outside the dual-capable set (136 at planning) is byte-identical to M0 (table and digest); M4's rows 0-166 are M3's.
- [ ] C7: Gate: `matched.py` PASS (≥ +3.0 pp, 4000 runs) at M3 and M4, or the ladder applied and recorded; M0-M4 in the log with gate, top 5 row moves (KO pp) and the moved-row list.
- [ ] C8: Rows and tally: 8 rows appended; `duals` > 0 in D1-D6 and in every named-bot row of a dual-capable kit; `duals` = 0.00 in N1-N2 and every non-capable row; `dual_seconds / duals` in [0.60, 1.00] in D1-D6; `expect.offered` += 3 ids; `all checks passed`.
- [ ] C9: Docs: rules.md, melee.md, balance.md, testing.md, extending.md as Step 6.
- [ ] C10: ButcherHunt with the new NE: `all checks passed` (its numbers are its own plan's).

### Out of Scope

- EF changes (upstream plan); a second *rolled* EF check.
- A heavy tag or any long-melee block (ruled out for now).
- Reloading both guns in one press; an off-hand that is not a weapon.
- The Butcher's numbers (ButcherHunt plan); area or enemy retuning (the ladder escalates instead).

---

## Context

### Current State (NE `master` bb64200; line numbers at planning, re-grep at Step 0)

- `shoot` (`ExpeditionFramework/combat.json:215-262`): `uses` `#firearm #in_hand`, `order -item.firepower`, `limit 2`; `do` (`:228-251`): round −1, `alarm "item.suppressed ? 0 : room.tight ? 2 : 1"`, plated tally, silenced sounds, 5% wear, brass; `check` (`:252-259`): `die 20, mod val.shot_mod, dc val.defense, fail_at val.jam, adv -val.long_gun_tight`, success `shot_hit`, failure misfire/miss `cond`; `after` clears `run.aim`. The kit uses it twice (`:265-266`), unsuppressed with `"sound": "item"`.
- `melee` (`:267-288`): best blade, `limit 1`; `do`: `run.$weapon`, `start_swing`, tight tally; check `melee_bonus + val.melee_mod + val.melee_reach` vs `val.defense`, `fail_at 1`; success `swing_hit { sides, stuns, soft, cut }` from the item; info has the `target.opened` line.
- `guard` (`:349-379`): melee in hand + any close enemy; `guard_def` = 4, +1 with two blades.
- `rules.json` values: `long_gun_tight` `:205`, `shot_mod` `:206`, `melee_mod` `:210` (+3 vs `target.opened`), `melee_reach` `:216`, `guard_def`, `guard_dc`; status `opened` (`:1226`): 2 turns, set only in `enemy_attack`'s block branch.
- `sim.json` (LF; plain JSON): 27 kits, 15 bots, 167 rows (`runs[0..166]`), 36 tally names. Pick lists: combat `["shoot", "reload", "melee", "gun_butt", "flee"]` ×14 (every bot but `lifter`), `lifter` `["shoot", "reload", "melee"]` ×1, plated `["melee", "gun_butt"]` ×13, tight `["melee"]` ×14.
- Dual-capable kits (short gun + blade; no kit has two guns or two blades): `handmade`, `random1`, `random2`, `hm-dose`, `light`. Every SMG/shotgun kit (gun reach 7), `knife`, `pack_baton`, the trade kits (one weapon) and `random0` / `fence` (gun only) can't dual.
- Dual-capable rows (kit capable, or bot `random`, which presses any offered button): **31**: `0, 1, 2, 3, 5, 13, 15, 23, 27, 33, 34, 35, 37, 38, 39, 40, 41, 42, 44, 48, 54, 55, 56, 61, 74, 75, 76, 120, 128, 148, 156`. The other 136 can't change.
- Gate pairs that move: `1/2`, `27/48`, `35/54`, `37/55`, `38/56` (`random` bot) and `5/42`, `15/44` (`handmade`). The other 13 pairs are fixed.
- `tools/matched.py`: ref args check the first `len(ref)` table/digest lines byte-identical (all-or-nothing); no partial-identity mode, hence the scratch `rowdiff.py` (Step 0).
- `Localization/*.csv`: 1387 lines each, CRLF, `key,text` bare (commas allowed unquoted).
- Line endings: `combat.json`, `rules.json`, `*.csv`, `docs/*.md` CRLF; `sim.json` LF.
- `ready_up` (`kit.json`) equips and loads up to 2 guns in hand at run start.

### Key Files

| File | Role | Change Summary |
|---|---|---|
| `ExpeditionFramework/combat.json` | fight kit | extract `shot_prep`, `shot_miss`, `blade_hit`; add `gun_sound`, `dual_second`, `dual_roll`; 3 actions |
| `ExpeditionFramework/rules.json` | values | `dual_shot_pen` |
| `Localization/{en,ja,zh}.csv` | text | +8 keys |
| `sim.json` | sim | bots, info bot, 2 kits, 8 rows, tally, offered |
| `docs/*.md` | docs | 5 files |

### Dependencies

- **Requires:** EF `2611291839-dual-hand-items-plan.md` closed onto EF `main` (Steps 1-4b); ef-sim built from that `main`. ✓ closed dc9de33. Its deviations that touch this plan: the ef-sim two-hand rule counts kit **entries** in hand (max 2), not `count` (`dual-hm` / `dual-knife` keep 2 in-hand entries); `SameItem` ignores text-id handles, so two kit entries with id `gun` are two items (self-pairing is still filtered by reference: A7 holds); the `odds` piece stores two fields internally (pack syntax `{ "odds": {...}, "item": "with" }` unchanged).
- **Blocks:** ButcherHunt `2611291839-guard-dual-rebalance-plan.md` (its pick list takes this plan's ids `dual_shoot`, `dual_mixed`, `dual_swing` and tally `duals`).

### Constraints

- Pack data only. Rulings (§ Ruled shape) are fixed: no ladder rung touches them.
- Text native in en, ja, zh; no `%` in lines (NE shows dice).
- JSON comments follow Source Hygiene: present tense, the rejected alternative named, no projex ids.
- Keep each file's line endings. A context-mode hook can stub a whole-file read or big shell output: read in slices, edit by exact-match replacement, check byte size before/after each edit; never write a file back from a read.
- Do not install into the game's mod folders; the user installs.

### Assumptions (verify in Step 0)

- A1 EF landed on `main`: `bind` takes `item`/`with`; `uses.with` never pairs the item with itself; `item_sound` effect; `odds` info piece with `item` (`rg -n '"odds"|item_sound|"bind"' <ef>/docs/actions.md <ef>/docs/effects.md`).
- A2 `uses.with` accepts `each` and reads `with.reach` / `with.loaded` in its `where` (Step 2's lint is the proof; else drop `each` from `with`).
- A3 `target.hp > 0` reads false inside `after` for a target the first roll defeated (NE `after_hit` uses the same test).
- A4 `target.focused` is readable in `any_enemy` / `for_each where`, and EF moves the focus to the next standing enemy when the focused one drops. If not: the second roll goes at the first's target only (L2's shape), logged as a deviation.
- A5 `arg.*` reaches a `for_each` body inside a shared effect.
- A6 Offering a button no bot presses rolls no dice (offer-time reads, odds previews): M2 proves it on the 154 non-`random` rows.
- A7 Two ef-sim kit items may share the id `gun` (two RunItems); else the second is `gun2` with the same props.
- A8 New tally names add tally columns only; table and `digest runs[` lines are unaffected.
- A9 `opened` is never cleared by a swing (`rg -n opened ExpeditionFramework`: set in `enemy_attack`, read in `melee_mod` and info only).

### Impact Analysis

- **Direct:** three buttons; `shoot` / `melee` bodies become calls to shared effects.
- **Adjacent:** a pack patching `interactions.shoot.do` now patches a one-call list; extending.md names where the pieces live.
- **Downstream:** ButcherHunt (`gun` kit duals; its plan re-measures); 31 NE rows and 7 gate pairs.

---

## Implementation

### Overview

Step 0 baseline; Step 1 extract (M1 = M0); Steps 2-3 buttons and text (M2: only `random` rows move); Step 4 bots
(M3: the gate, the ladder); Step 5 new kits and rows (M4: old rows = M3); Step 6 docs.

`ef` = `dotnet run -c Release --no-build --project tools/EfSim --` run from an EF checkout of `main` with the upstream plan
merged (`git archive` into scratch, as cover-and-guard did). `<scratch>` = this execution's own scratchpad subfolder.
Every M-run: `ef run <work-root> --runs 4000 --digest --tally --checks | Set-Content -Encoding utf8 <scratch>/mN.txt`.

### Step 0: Worktree, ef-sim, M0, assumptions

**Objective:** isolation, reference, A1-A9.
**Confidence:** High
**Depends on:** Dependencies

**Files:** none (scratch only)

**Changes:**

- `projex-worktree <repo-root> projex/2612030254-dual-attack-ruled` → `<work-root>`. Build ef-sim (A1).
- M0 → `<scratch>/m0.txt`; lint (`ef lint <work-root> --strict`) → `<scratch>/lint0.txt`; ButcherHunt `ef run <bh> --with <work-root> --runs 4000 --digest` → `<scratch>/bh0.txt`.
- Save `careful`'s rule list from `sim.json` (from `"careful": [` to its closing `],`) → `<scratch>/careful-pre.txt` (Step 5's info bot).
- Write `<scratch>/rowdiff.py`:

```python
# rowdiff.py <sim.json> <a.txt> <b.txt> [allowed]   allowed: "random" | "capable" | "none"
# Prints the row indices whose table line or digest line differ; exit 1 if any lies outside the allowed set.
import json, sys
sim = json.load(open(sys.argv[1], encoding="utf-8"))
def lines(p):
    out = open(p, encoding="utf-8").read().splitlines()
    cut = out.index("tally: mean of run.NAME at run end")
    return ([l for l in out[:cut] if l.startswith("ne_")], [l for l in out[:cut] if l.startswith("digest runs[")])
(ta, da), (tb, db) = lines(sys.argv[2]), lines(sys.argv[3])
n = min(len(ta), len(tb))
moved = [i for i in range(n) if ta[i] != tb[i] or da[i] != db[i]]
def capable(k):
    it = [i for i in sim["kits"][k]["items"] if "in_hand" in i.get("tags", [])]
    g = sum("firearm" in i.get("tags", []) and i.get("props", {}).get("reach", 0) < 6 for i in it)
    m = sum("melee" in i.get("tags", []) for i in it)
    return g >= 2 or m >= 2 or (g >= 1 and m >= 1)
mode = sys.argv[4] if len(sys.argv) > 4 else "none"
def ok(i):
    r = sim["runs"][i]
    if mode == "random": return r["bot"] == "random"
    if mode == "capable": return r["bot"] == "random" or any(capable(k) for k in ([r["kit"]] if isinstance(r["kit"], str) else r["kit"]))
    return False
bad = [i for i in moved if not ok(i)]
print(f"rows compared {n}, moved {len(moved)}: {moved}")
print(f"outside '{mode}': {bad}")
sys.exit(1 if bad else 0)
```

- Check A1-A9 at their sites; record the capable-row list (expect the 31 above), the pick-list counts (expect 14 / 1 / 13 / 14) and the lint warnings.

**Verification:** V0.

**If this fails:** EF upstream missing → stay `Blocked`. Counts or rows differ → use the new ones and log the drift (a bot or row landed since).

---

### Step 1: Shared effects out of `shoot` and `melee`

**Objective:** C3.
**Confidence:** High
**Depends on:** Step 0

**Files:** `ExpeditionFramework/combat.json`

**Changes:**

```jsonc
// effects, after swing_miss. New; the lists move verbatim from shoot / melee, comments with them.
// What a shot costs before the roll, for the gun in item: a round, the noise, the plated tally, a suppressed gun's
// sound, the wear roll and the brass. shoot and the dual shots share it so the two can't drift.
"shot_prep": [ /* shoot.do, all 6 entries, verbatim */ ],
"shot_miss": [ /* shoot.check.failure's single cond entry, verbatim */ ],
// A landed blow from the blade in item. melee and the dual swings share it.
"blade_hit": [ /* melee.check.success's single swing_hit entry, verbatim, with its non_lethal comment */ ],

// shoot. Before: "do": [ ...6 entries... ]   "failure": [ { "cond": [...] } ]
"do": [ { "shot_prep": {} } ],
"failure": [ { "shot_miss": {} } ]

// melee. Before: "success": [ { "swing_hit": { ...item params... } } ]
"success": [ { "blade_hit": {} } ]
```

**Rationale:** same effects, same order, same scope: same dice.

**Verification:** V1, V2.

**If this fails:** an entry moved out of order or lost a key: diff the moved lists against `git show HEAD:ExpeditionFramework/combat.json`.

**Verify-Projex: Encouraged** (identity is the whole point).

---

### Step 2: Value, dual effects, three buttons

**Objective:** C1, C2, C4.
**Confidence:** Medium (A2, A4)
**Depends on:** Step 1

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`

**Changes:**

```jsonc
// rules.json values, after melee_reach:
// A shot with a weapon in the other hand is a gun fired one-handed: 3 off. A swing beside it is not aimed, so dual
// swings take nothing (two blades: both). A long gun (reach 6+) gets no dual at all rather than a bigger penalty:
// dual_shoot and dual_mixed leave it out in uses.
"dual_shot_pen": "3",
```

```jsonc
// combat.json effects, after blade_hit:
// An unsuppressed gun's own sound from inside an effect: shoot's "sound": "item" reaches the pressed item only, so a
// dual's guns play theirs here (the framework holds a second shot in the same frame back).
"gun_sound": [ { "if": { "when": "!item.suppressed", "then": [ { "item_sound": { "else": "pistol_fire" } } ] } } ],

// The second weapon of a dual press, run with it as item (bind). The first roll's target if still standing; else the
// enemy the focus moved to, a blade only if that one is close; else nobody, and a gun spends no round.
// arg.gun: the second weapon is a gun.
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
// No adv on a dual shot: long_gun_tight reads 0 for every gun that can dual (reach under 6), so copying shoot's adv was
// rejected as dead text.
"dual_roll": {
  "params": { "gun": 0 },
  "do": [
    { "say": { "text": "ne_dual_then", "args": ["item.name"] } },
    // run.dual_seconds is read only by the ef-sim's tally.
    { "add": { "var": "run.dual_seconds", "value": 1 } },
    { "cond": [
      { "when": "arg.gun", "do": [
        { "shot_prep": {} }, { "gun_sound": {} },
        { "check": { "die": 20, "mod": "val.shot_mod - val.dual_shot_pen", "dc": "val.defense", "fail_at": "val.jam",
                     "success": [ { "shot_hit": {} } ], "failure": [ { "shot_miss": {} } ] } }
      ] },
      { "do": [
        { "set_text": { "var": "run.$weapon", "value": "item.name" } },
        { "check": { "die": 20, "mod": "val.expedition_framework.melee_bonus + val.melee_mod + val.melee_reach", "dc": "val.defense", "fail_at": 1,
                     "success": [ { "blade_hit": {} } ], "failure": [ { "swing_miss": {} } ] } }
      ] }
    ] }
  ]
}
```

Fighting kit, after `melee`. Shorthand below, written out in full in the file: `SHOT` = `"die": 20, "mod": "val.shot_mod - val.dual_shot_pen", "dc": "val.defense", "fail_at": "val.jam"`;
`SWING` = `"die": 20, "mod": "val.expedition_framework.melee_bonus + val.melee_mod + val.melee_reach", "dc": "val.defense", "fail_at": 1`;
`BLADE_ORDER` = `melee`'s `order` string.

```jsonc
{
  "id": "dual_shoot",
  "label": "ne_action_dual_shoot",
  "info": [ { "icon": "item" }, { "icon": "with" }, { "text": "ne_action_dual_shoot_info" },
            { "odds": { SHOT } }, { "odds": { SHOT }, "item": "with" } ],
  "group": "attack", "in": "combat", "targets": "focus",
  // Two short guns in hand, both loaded; the stronger leads. A long gun never pairs: Fire as before.
  "uses": { "select": { "all": ["#firearm", "#in_hand"] }, "each": false, "order": "-item.firepower",
            "with": { "select": { "all": ["#firearm", "#in_hand"] }, "where": "with.loaded > 0 && with.reach < 6", "each": false } },
  "when": "item.loaded > 0 && item.reach < 6",
  "do": [ { "shot_prep": {} }, { "gun_sound": {} } ],
  "check": { SHOT, "success": [ { "shot_hit": {} } ], "failure": [ { "shot_miss": {} } ] },
  "after": [
    // Aim steadied the first gun, not both.
    { "set": { "var": "run.aim", "value": 0 } },
    // run.duals is read only by the ef-sim's tally.
    { "add": { "var": "run.duals", "value": 1 } },
    { "bind": { "item": "with", "with": "item", "do": [ { "dual_second": { "gun": 1 } } ] } }
  ]
},
{
  "id": "dual_swing",
  "label": "ne_action_dual_swing",
  "info": [ { "icon": "item" }, { "icon": "with" }, { "text": "ne_action_dual_swing_info" },
            { "odds": { SWING } }, { "odds": { SWING }, "item": "with" },
            { "when": "target.opened", "text": "ne_info_opened", "tone": "good" } ],
  "group": "attack", "in": "combat", "targets": "focus",
  // Only at someone close: Strike rushes a far enemy, and rushing in with both hands up is not a move.
  "where": "target.close",
  "uses": { "select": { "all": ["#melee", "#in_hand"] }, "each": false, "order": BLADE_ORDER,
            "with": { "select": { "all": ["#melee", "#in_hand"] }, "each": false } },
  "do": [ { "set_text": { "var": "run.$weapon", "value": "item.name" } }, { "start_swing": {} } ],
  "check": { SWING, "success": [ { "blade_hit": {} } ], "failure": [ { "swing_miss": {} } ] },
  "after": [
    { "set": { "var": "run.rushing", "value": 0 } },
    { "add": { "var": "run.duals", "value": 1 } },
    { "bind": { "item": "with", "with": "item", "do": [ { "dual_second": { "gun": 0 } } ] } }
  ]
},
{
  "id": "dual_mixed",
  "label": "ne_action_dual_mixed",
  "info": [ { "icon": "item" }, { "icon": "with" }, { "text": "ne_action_dual_mixed_info" },
            { "odds": { SWING } }, { "odds": { SHOT }, "item": "with" },
            { "when": "target.opened", "text": "ne_info_opened", "tone": "good" } ],
  "group": "attack", "in": "combat", "targets": "focus",
  "where": "target.close",
  // The blade leads: it reaches only someone close, the gun anyone, so if the blow drops the target the shot still
  // finds the next enemy. The gun leading was rejected: a kill by the shot would leave the blade nobody more often.
  "uses": { "select": { "all": ["#melee", "#in_hand"] }, "each": false, "order": BLADE_ORDER,
            "with": { "select": { "all": ["#firearm", "#in_hand"] }, "where": "with.loaded > 0 && with.reach < 6", "each": false } },
  "do": [ { "set_text": { "var": "run.$weapon", "value": "item.name" } }, { "start_swing": {} } ],
  "check": { SWING, "success": [ { "blade_hit": {} } ], "failure": [ { "swing_miss": {} } ] },
  "after": [
    { "set": { "var": "run.rushing", "value": 0 } },
    { "add": { "var": "run.duals", "value": 1 } },
    { "bind": { "item": "with", "with": "item", "do": [ { "dual_second": { "gun": 1 } } ] } },
    // Aim steadied the shot, which comes second here.
    { "set": { "var": "run.aim", "value": 0 } }
  ]
}
```

**Rationale:** the lead roll is the action's check (its dice drive the button); the second reuses the same shared
pieces under `bind`; both odds lines read the same values as the rolls.

**Verification:** V1 (after Step 3's text), V3.

**If this fails:** A2 → drop `each` from `with`; A4 → second roll at the first target only, logged; else revert the step.

---

### Step 3: Text

**Objective:** C5.
**Confidence:** High
**Depends on:** Step 2

**Files:** `Localization/{en,ja,zh}.csv` (append after the last line, same order, CRLF; lines 1388-1395)

| Key | en | ja | zh |
|---|---|---|---|
| `ne_action_dual_shoot` | Fire both | 二丁で撃つ | 双枪齐射 |
| `ne_action_dual_shoot_info` | Two shots, each one-handed | 片手撃ちで二発 | 单手各开一枪 |
| `ne_action_dual_swing` | Strike with both | 両手で打ちかかる | 双手齐攻 |
| `ne_action_dual_swing_info` | Two blows, one from each hand | 左右の手で一撃ずつ | 左右手各一击 |
| `ne_action_dual_mixed` | Strike and shoot | 打ちかかって撃つ | 近身一击再开枪 |
| `ne_action_dual_mixed_info` | A blow and a one-handed shot | 一撃と片手撃ち | 一记近身攻击加一发单手射击 |
| `ne_dual_then` | Then the {0}. | 続けて{0}。 | 紧接着是{0}。 |
| `ne_dual_none` | The {0} finds no one left in reach. | {0}の届く相手はもういない。 | {0}已够不着任何人。 |

**Verification:** V1, V4.

**Do-Projex: Encouraged**

**If this fails:** fix keys.

**After Steps 2-3, M2:** run → `<scratch>/m2.txt`; `rowdiff.py sim.json m0.txt m2.txt random` (V5a); record the gate.

---

### Step 4: Bots press the dual

**Objective:** C6, C7.
**Confidence:** Medium (the gate)
**Depends on:** Steps 2-3

**Files:** `sim.json` (exact-string replacements, all occurrences; counts from Step 0)

**Changes:**

| Before (count) | After |
|---|---|
| `"pick": ["shoot", "reload", "melee", "gun_butt", "flee"]` (14) | `"pick": ["dual_shoot", "dual_mixed", "shoot", "reload", "dual_swing", "melee", "gun_butt", "flee"]` |
| `"pick": ["shoot", "reload", "melee"]` (1, `lifter`) | `"pick": ["dual_shoot", "dual_mixed", "shoot", "reload", "dual_swing", "melee"]` |
| `"pick": ["melee", "gun_butt"]` (13, plated) | `"pick": ["dual_swing", "melee", "gun_butt"]` |
| `"pick": ["melee"]` (14, tight) | `"pick": ["dual_swing", "melee"]` |

42 edits in 15 bots, `trader` included. Steady and `first_except` rules unchanged.

- **M3:** run → `<scratch>/m3.txt`; `rowdiff.py sim.json m0.txt m3.txt capable` (V5b); `matched.py` gate (V6).
- **Ladder** if the gate < +3.0, in order, re-running M3 after each, stopping on PASS:
  - **L1** `dual_mixed`: the gun leads (swap `uses` main and `with`, check = SHOT, odds order, `dual_second { gun: 0 }`, aim cleared before the `bind`). The lead order was not ruled; a kill by the shot leaves the blade nobody more often.
  - **L2** No re-aim, all three shapes: `dual_second` keeps only its first and last branches (the second roll only at the first's target, else "finds no one").
  - **L3** Status `Escalated` with M0-M3 and the L1-L2 gates and row moves.
  - Never: a shot penalty other than 3, any swing penalty, a long-gun or heavy rule, bot policy, the gate bar.

**Rationale:** bots play what the docs say a dual is; the info bot (Step 5) is the floor.

**Verification:** V5b, V6.

**If this fails:** a row outside the capable set moved → a pick list reached a kit it shouldn't (or A6 is false): find the row, fix, re-run. Gate → ladder; never weaken the gate.

**Verify-Projex: Encouraged** (row isolation and the gate decide the step).

---

### Step 5: Kits, rows, tally, info bot

**Objective:** C8.
**Confidence:** High
**Depends on:** Step 4

**Files:** `sim.json`

**Changes:**

- Kits (after `ranch-meat`): `dual-hm` = `handmade` with the combat knife replaced by a second `gun` (same props; A7), 3 ammo, 3 bandages; `dual-knife` = `knife` plus a second `combat_knife` in hand.
- Bot `careful_nodual` (after `careful_noguard`): the rule list from `<scratch>/careful-pre.txt` (`careful` before Step 4: no dual ids).
- Rows appended (Sump and Foundry only, so `matched.py` needs no pair; seed and `"runs": 2000` as the twin row):

| New row | Area | Kit | Bot | Seed | Twin |
|---|---|---|---|---|---|
| D1 `runs[167]` | Sump | `dual-hm` | careful | 999 | `runs[3]` handmade careful |
| D2 `runs[168]` | Sump | `dual-hm` | greedy | 998 | `runs[13]` handmade greedy |
| D3 `runs[169]` | Foundry | `dual-hm` | careful | 1092 | `runs[42]` handmade careful |
| D4 `runs[170]` | Sump | `dual-knife` | careful | 999 | `runs[10]` knife careful |
| D5 `runs[171]` | Sump | `dual-knife` | greedy | 998 | `runs[20]` knife greedy |
| D6 `runs[172]` | Foundry | `dual-knife` | careful | 1092 | `runs[43]` knife careful |
| N1 `runs[173]` | Sump | `handmade` | careful_nodual | 999 | `runs[3]` (= its M0 line) |
| N2 `runs[174]` | Foundry | `handmade` | careful_nodual | 1092 | `runs[42]` (= its M0 line) |

- `tally` += `duals`, `dual_seconds`. `expect.offered` += `dual_shoot`, `dual_swing`, `dual_mixed`.
- **M4:** run → `<scratch>/m4.txt`; `rowdiff.py sim.json m3.txt m4.txt none` (rows 0-166 identical to M3; V5c); gate = M3's.

**Rationale:** D rows measure the two shapes no kit had (pistol pair vs pistol + knife; blade pair vs one blade); N rows
give the no-dual floor beside the eager policy and must reproduce M0's rows 3 and 42 digit for digit (a free check
that a bot without dual ids is the old `careful`).

**Verification:** V5c, V7, V8, V9.

**If this fails:** N rows differ from M0 rows 3/42 → `careful-pre.txt` isn't Step 0's `careful`; recopy.

**Do-Projex: Encouraged**

---

### Step 6: Docs

**Objective:** C9.
**Confidence:** High
**Depends on:** Step 5

**Files:** `docs/rules.md`, `docs/melee.md`, `docs/balance.md`, `docs/testing.md`, `docs/extending.md` (CRLF)

**Changes:**

- `rules.md` § Fighting: **Two weapons** bullet after Guard: the three buttons, who qualifies (no gun of reach 6+; any melee weapon), shot −3 / swing free, both odds on the button, close-only for a swing, rounds and alarm per gun, aim on one shot, the second roll's target.
- `melee.md`: § Two weapons (dual swing and mixed: free swings, close only, opened +3 to both, two blades guard +5); a line in § Guard.
- `balance.md`: § Dual attack (D1-D6 vs twins, N1-N2 vs rows 3/42: KO, cleared, credits, `duals` per night; one paragraph per shape; M0-M4 gate line); refresh every current table that quotes one of the 31 moved rows and § Foundry against the Annex's gate figure (records kept as records).
- `testing.md`: kits `dual-hm`, `dual-knife`; rows `167–174`; bot `careful_nodual`; tally 38 names; which rows a weapon rule can move.
- `extending.md`: `shoot`'s pieces live in `effects.shot_prep` / `shot_miss`, `melee`'s hit in `blade_hit` (a patch of `interactions.shoot.do` now patches a one-call list); `values.dual_shot_pen`; the dual ids for bot authors.

**Verification:** V10.

**Do-Projex: Encouraged** (the balance.md refresh is mechanical once M4 is in hand).

---

## Verification Plan

### Deterministic Suite

Commands from the EF checkout; PowerShell. `$M` = `python <work-root>/tools/matched.py <work-root>/sim.json`; `$D` = `python <scratch>/rowdiff.py <work-root>/sim.json`.

| ID | Covers | Command | Expected | Catches |
|---|---|---|---|---|
| V0 | Step 0 | `$M <scratch>/m0.txt` | `gate: … PASS` (+4.48 if nothing landed since cover-and-guard) | bad reference / tooling |
| V1 | C5, Steps 1-3 | `ef lint <work-root> --strict` | `0 error(s)`, warnings = `<scratch>/lint0.txt` | load, schema, text problems |
| V2 | C3 | `ef run …` → `m1.txt`; `$M <scratch>/m1.txt <scratch>/m0.txt <scratch>/m0.txt` | exit 0; `identical: 167/167` (table and digest) | refactor changed behavior |
| V3 | C1 | `rg -c '"id": "dual_(shoot\|swing\|mixed)"\|^\s*"(dual_shot_pen\|shot_prep\|shot_miss\|blade_hit\|gun_sound\|dual_second\|dual_roll)": ' <work-root>/ExpeditionFramework` (pipes unescaped when run) | combat.json 9 (3 ids + 6 effect definitions), rules.json 1 | pieces missing |
| V4 | C5 | `rg -n '^ne_(action_dual\|dual_)' <work-root>/Localization/en.csv <work-root>/Localization/ja.csv <work-root>/Localization/zh.csv` | 8 lines per file, 1388-1395 in all three | locale drift |
| V5a | C6 | `$D <scratch>/m0.txt <scratch>/m2.txt random` | exit 0 | a button changed a row no bot presses it in (A6) |
| V5b | C6 | `$D <scratch>/m0.txt <scratch>/m3.txt capable` | exit 0; moved ⊆ the 31 | dual reached a kit it can't |
| V5c | C6, C8 | `$D <scratch>/m3.txt <scratch>/m4.txt none` | exit 0, `rows compared 167, moved 0` | appended rows disturbed old ones |
| V6 | C7 | `$M <scratch>/m3.txt`; `$M <scratch>/m4.txt` | exit 0 both; `gate: … PASS`; same gap both | gate broken |
| V7 | C8 | `Select-String -Path <scratch>/m4.txt -Pattern 'all checks passed'` | 1 match | an `expect.offered` id never offered |
| V8 | C8, C2 | `python -c` over `m4.txt`'s tally block: `duals` per row; `dual_seconds/duals` for 167-172 | `duals` > 0 in 167-172 and every capable named-bot row; 0.00 in 173-174 and all 136 non-capable rows; ratio in [0.60, 1.00] for 167-172 | dual never fires / fires where it can't / second roll missing or doubled |
| V9 | C8 | compare m4's `runs[173]` / `runs[174]` with m0's `runs[3]` / `runs[42]`: the table line's last 4 fields (as `matched.py` reads them) and the digest line's last field | identical (if the digest carries the bot name, the table fields alone) | info bot isn't the old `careful` |
| V10 | C9 | `rg -c -i 'dual' <work-root>/docs/rules.md <work-root>/docs/melee.md <work-root>/docs/balance.md <work-root>/docs/testing.md <work-root>/docs/extending.md` | ≥ 1 each | docs missing |
| V11 | C10 | `ef run <bh> --with <work-root> --runs 4000 --digest \| Select-String 'all checks passed'` | 1 match | ButcherHunt broken by the new NE |

### Judgment Checks

| Check | Covers | Why not deterministic |
|---|---|---|
| J1 ja / zh lines read natively | C5 | language |
| J2 In game: pistol + knife at a close enemy: one *Strike and shoot* button with two odds lines; a slash then a shot; one round gone; at a far enemy no button. Two pistols: two shots heard ~0.45 s apart, two rounds, alarm +2. A kill on the first roll sends the second to the next enemy or "finds no one" | C1, C2, C4 | game UI and audio (user) |
| J3 Any ladder rung used keeps every ruling of § Ruled shape | C7 | design judgment |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|---|---|---|
| C1 | V3, V8, J2 | offered as specified |
| C2 | V8, J2 | two rolls, right mods |
| C3 | V2 | 167/167 identical |
| C4 | V1, J2 | two odds lines |
| C5 | V1, V4, J1 | parity |
| C6 | V5a, V5b, V5c | isolation holds |
| C7 | V6, J3 | PASS or ladder recorded |
| C8 | V5c, V7, V8, V9 | rows and tally |
| C9 | V10 | docs |
| C10 | V11 | BH checks pass |

---

## Rollback Plan

1. Before close: `projex-abandon <repo-root> master projex/2612030254-dual-attack-ruled --worktree`.
2. After close: `git -C <repo-root> revert <squash-sha>`; ButcherHunt's plan stays Blocked.

---

## Notes

### Risks

- The gate: the 7 moving pairs are 5 `random`-bot pairs (diluted: a random press is one choice among many) and 2 `handmade` pairs (eager policy). Expected (arithmetic, not measured): KO falls in both areas; the gap moves by the sum of 7 pair shifts over 20, so 2 pp a pair costs ~0.7 of the 1.48 pp margin. The ladder covers the rest.
- A4 (the focus read) is the shakiest assumption; its fallback is L2's shape, which only lowers dual's worth.
- A mixed press plays a slash and a shot in the same frame: EF holds back only a second *gun* shot; overlap is cosmetic (J2).
- The orchestration brief expected every row to move; the long-gun ruling leaves every SMG/shotgun kit out, so 136 rows can't. The isolation checks (V5a-c) rely on that.

### Split

No split: heuristic tripped (~620 lines, 7 steps; ~40 KB) but steps tightly coupled: each M-run measures everything before it, and a split at Step 4 would leave three buttons no bot presses. Single scope (NE pack).

### Open Questions (defaults applied; accepted by the orchestrator 2026-12-03)

- [x] Q1 Mixed pair: the blade leads (default) or the gun? (L1 is the gun-first variant.)
- [x] Q2 Mixed pair at a far enemy: no button (default) | shot only | rush in, then shoot?
- [x] Q3 Bots press every dual whenever offered (default), ahead of *Fire* and *Strike*; against plated enemies and in tight rooms only the two-blade dual?
- [x] Q4 Button names *Fire both* / *Strike with both* / *Strike and shoot*, and the ja/zh drafts in Step 3?
- [x] Q5 The second roll re-aims at the next enemy when the first drops the target (default), or is lost (L2)?

## Revision Log

- **2026-12-03:** Created (plan-projex), superseding 2611291839-dual-attack-plan.md (Escalated), rewritten to the user's ruled shape. Trigger: decisions interview 2026-12-02 and its follow-ups (2611302101-decisions-to-review-memo.md).
- **2026-12-03:** Status `Blocked` → `Ready`; Related Projex, Blocked-on and Dependencies record the EF close; Q1-Q5 defaults marked accepted. Trigger: EF 2611291839-dual-hand-items-walkthrough.md (closed, EF `main` dc9de33: two-hand rule counts entries, text-id handles never the same item, `odds` stores two fields); orchestrator brief accepting the open-question defaults.
