# Night Ledger: the rival (Kade)

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan step, sprint iteration 3)
> **Parent:** 2611122249-night-ledger-sprint.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 3
> **Source:** Direct request (sprint derive objective, iteration 3)
> **Related Projex:** 2611122249-night-ledger-sprint.md | 2611122348-night-ledger-totals-plan.md (iteration 2, memory pattern) | 2611130004-night-ledger-totals-audit.md | 2611122348-night-reputation-proposal.md (base checkout, not accepted; faction note only)
> Partial Execution: full plan completed via 2611130045-night-ledger-rival-patch.md
> **Execution:** [PATCHED] Steps 1–6 executed whole via 2611130045-night-ledger-rival-patch.md (code commit 52539fa); nothing remains open.
> **Worktree:** No — executes in the sprint work-root on branch `projex/sprint/2611122249-night-ledger`; no worktree of its own.

---

## Summary

The first rogue enforcer who walks away from you (runs, is let go after surrendering, or is still standing when you are knocked out or escape) becomes **Kade**, a recurring rival kept in own-pack `memory.rival_*`. On later nights in the Annex and Foundry, a room fight (room 2+) has a 25% chance, once a night, to be Kade in place of whatever the room rolled. He gets an intro line chosen by how the last meeting ended (name revealed on his first return), never surrenders (runs instead), is never caught off guard, and survives being put down. Every play change is gated on `memory.rival_met > 0` at a night that did not create him, so empty-memory nights (all balance rows) are byte-identical. `sim.json` gains two memory rows (26–27); README gets a rival section.

**Scope:** NER pack only: `ExpeditionFramework/{enemies,combat,rules,kit,areas}.json`, `Localization/{en,zh}.csv`, `sim.json`, `README.md`.
**Estimated Changes:** 9 files; ~120 JSON lines, 16 CSV lines per locale, 7 `sim.json` lines, ~25 README lines.

**Pre-validated.** Steps 1–6 were applied to a scratch copy of the pack during planning with the exact hunks below: lint 0/0; `run --runs 4000` all checks passed; 27 table rows; the first 23 `^ne_` rows **identical** to the baseline; rows 24–25 identical to the iteration-2 values; WARN set identical. See Notes § Planning evidence. The executor repeats the gates against the work-root.

---

## Objective

### Problem / Gap / Need

Sprint goal piece (3): no recurring enemy exists. No `rival` anywhere in the pack, no `memory.rival_*`. Piece (4) README: no rival section.

### Success Criteria

- [ ] C1 — `ne_enemy_enforcer` has tag `enforcer`; new enemy `ne_enemy_rival` (tag `rival`, behavior `rival`, no `opening`, `on.defeated` → outcome 3) exists and appears in no encounter.
- [ ] C2 — Becoming: a plain enforcer that runs off (`run_off`), is spared (`spare`), or is active when you are knocked out / flee / smoke-run (`rival_beat_you`) writes `memory.rival_met` 1 + its outcome, only when `memory.rival_met == 0`, and sets `run.rival_seen`.
- [ ] C3 — Later meetings: `room_fight` replaces the two room-table `meet_fight { comeback: 1 }` calls; it musters `ne_enemy_rival` only when `memory.rival_met > 0 && !run.rival_seen && run.rival_turf && run.depth >= 2 && dice(1, 100) <= 25` (dice last), says one of 7 history lines, adds `memory.rival_met`, then `meet_fight` without comeback.
- [ ] C4 — Rival behavior differs: `rival` / `rival_hurt` behaviors (no `surrender` intent; flee 25); no opening intent; rival kept off the `fled` list.
- [ ] C5 — Memory writes: exactly `memory.rival_{met (×2), fled, spared, beaten, won, last}` in `rules.json`, nothing else new.
- [ ] C6 — 15 new keys (`ne_enemy_rival*` 8, `ne_rival_*` 7) in both `en.csv` and `zh.csv`, Chinese written; `en.csv` stays ASCII.
- [ ] C7 — `sim.json` has 27 rows; rows 26–27 new memory rows; rows 1–25 byte-identical.
- [ ] C8 — `ef-sim lint <work-root> --strict` → 0 errors 0 warnings.
- [ ] C9 — `ef-sim run <work-root> --runs 4000` → all checks passed (incl. the rival memory expects).
- [ ] C10 — First 23 `^ne_` rows within ±1 of the baseline (expected identical); rows 24–25 unchanged.
- [ ] C11 — Only one added non-comment JSON line draws randomness, and it is the `room_fight` gate with `dice(` last.
- [ ] C12 — README: `## The rival` section, Testing paragraph covers the four memory rows, Files table says 23 enemies, Differences bullet; ASCII.

### Out of Scope

- Reputation / faction effects (proposal not accepted). The rival is written so a later `security` hook fits; see Notes.
- New ledger counters or rival lines in `ledger_*` / night log; Kade in the Sump; a way to kill Kade for good.
- Any change to rows 1–25 of `sim.json`, bots, `expect.offered`, encounter pools or weights.
- Framework repo: read-only.

---

## Context

### Current State

- Enforcer `ne_enemy_enforcer` (`enemies.json`): tags `melee_style`, `human`; hp 16, def 11, bribe 150; behavior `person_melee`; opening `surprised`. Encounters: `enforcer_annex` (depth ≥ 3), `enforcer_looter` (≥ 5) in `ne_annex`; `enforcer_foundry` (≥ 4), `enforcer_welder` (≥ 5) in `ne_foundry`. Not in the Sump. Its `_down` lines say it dies ("So does its owner").
- How a human walks away today: `person_melee` → `hurt_melee` at hp ≤ 40%: `surrender` 10, `flee` 15, `call_help` 25, melee. `flee` intent → `run_off`; morale break in `fighting.on.defeated` binds others to `run_off`. `surrender` → `surrendered` list → `surrender` event: `spare` (+1 `run.ledger_mercy`, then `spare` effect with self = the enemy) or `finish` (kill). `run_off` adds non-boss humans to `fled`; `bring_back` can re-muster them later the same night.
- Player escapes: `fighting` kit `flee` success and `smoke_run` → `end_fight { won: false }`. `EndFight` clears the enemy list **before** `combat_end` fires, so escape detection must run before `end_fight`. KO: framework emits `knocked_out` (enemy list intact), then `run_end`; `combat_end` does not fire. `night.on.knocked_out` exists in `kit.json`.
- Room fights: `rules.json` `room_table` has two `muster { pool: fights }` + `meet_fight { comeback: 1 }` sites (`run.next_hot` branch and the default fight branch). `meet_fight` = jumped (`dice ≤ 10 + alarm*2`) or `standoff` (which may `bring_back` someone from `fled`, replacing the group).
- Framework facts relied on (read in `ExpeditionFramework/src/Core`): `&&` short-circuits (`Expr.cs`: `a(s) != 0 && b(s) != 0`); `muster` without `add` replaces the group and runs `do` per arrival; `any_enemy` counts active enemies only; an enemy def's `on` hooks run on its own events (`Emit` → `subject.Def.Hooks`); `opening` is optional (surprised uses it only when non-null); enemy `name` is a static text key (no runtime rename).
- Memory: `memory.NAME` ints in the save; unwritten reads 0; ef-sim rows start empty unless `start`/`carry`; existing rows 24 (`ne_sump` carry) and 25 (`ne_annex` ledger start) never meet an enforcer-made rival on a later night (Sump has no enforcer; row 25 has no carry and no rival start).

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/enemies.json` | Enemy defs | `enforcer` tag on the enforcer; new `ne_enemy_rival` |
| `ExpeditionFramework/combat.json` | Fighting kit, behaviors | `rival_beat_you` before both escape `end_fight`s; `rival` / `rival_hurt` behaviors |
| `ExpeditionFramework/rules.json` | Shared effects | `run_off` rival branches; rival effects block; `spare` hook; `room_table` → `room_fight` |
| `ExpeditionFramework/kit.json` | Night kit | `rival_beat_you` in `knocked_out` |
| `ExpeditionFramework/areas.json` | Areas | `rival_turf: 1` in Annex and Foundry vars |
| `Localization/en.csv`, `zh.csv` | Text | Header + 15 keys appended |
| `sim.json` | ef-sim matrix | Rows 26–27 appended |
| `README.md` | Pack docs | Files table, `## The rival`, Testing paragraph, Differences bullet |

### Rival design (decided; do not re-derive)

| Decision | Choice | Why |
|---|---|---|
| Which enemy | Rogue enforcer | Human, non-boss: can surrender, flee, morale-break, so it can plausibly survive; strong enough to beat you (a real "beat you" path); in Annex and Foundry; "rogue enforcers / deserters" maps to `security` in the faction proposal. Looter/scav/knifer/welder are weaker or single-area; a boss can't run or surrender |
| Who becomes Kade | The **first enforcer who walks away** (runs, spared, or stands while you go down / escape), only while `memory.rival_met == 0` | The first enforcer *met* usually dies (kills are the common ending, and its down lines say so). A nemesis made by survival is plausible with no change to the first meeting |
| Later meetings | Separate enemy `ne_enemy_rival` (same stats/drops as the enforcer) | Enemy names are static keys; a def gives the HUD name "Kade" (recognition), non-lethal down lines, own behavior, own `on.defeated`. Per-entity flags on the shared enforcer def would need marking at every muster site |
| Recognition | Name key `ne_enemy_rival` = "Kade"; first return line reveals it ("The tape on his uniform reads KADE"); later lines say "Kade again" + last ending | No `memory.$rival_name`: the name never varies per save, and a `memory.$` text stores *rendered* text, frozen in the language active when written |
| Where / how often | `room_fight`: Annex + Foundry (`run.rival_turf`), room 2+, once a night (`run.rival_seen`), 25% per eligible room fight, replacing the rolled group (existing room fight altered; no pool entry, no weight) | Measured ~33–36% of turf nights (Notes). 40% gave ~50%: too often for a rival. A new pool encounter moves weights; a deterministic first fight makes him every night |
| RNG safety | Gate order `memory.rival_met > 0 && !run.rival_seen && run.rival_turf && run.depth >= 2 && dice(1, 100) <= 25` | `&&` short-circuits, so no dice draw unless he exists; `run.rival_seen` (set when he is created) keeps a creating night identical even though memory is now 1 |
| Behavior change | (1) never surrenders: `rival_hurt` = flee 25 (surrender's 10 + flee's 15), call_help 25, melee; (2) no `opening` intent: an ambush / surprise gives no free turn | He survives more (feeds the loop), and history reads as "he knows you". Finish can never apply to him, so he has no death path |
| Outcomes | `rival_fled` (1) via `run_off` · `rival_spared` (2) via `spare` · `rival_beaten` (3) via `ne_enemy_rival.on.defeated` (non-lethal) · `rival_won` (4) via `rival_beat_you` (KO, flee, smoke run); `rival_last` = latest; `rival_met` = nights met | Matches the objective (met, beaten, spared, fled or beat you). Beaten comes only from later nights (a beaten plain enforcer is dead), spared only from the creating night (Kade never surrenders) |
| Same-night repeat | Kade kept off `fled` (no `bring_back` of him tonight); plain enforcers met after he exists stay plain | One meeting per night; no double counting |
| Ledger | No new ledger writes | Sparing him already adds mercy, fleeing from him already adds noise (via `alarm`); a rival-specific write would double count and change ledger lines on memory nights |
| Faction | Rogue enforcer = Annex security deserter; fits `security` if the reputation proposal is accepted. **No reputation effect written** | Proposal not accepted |

`rival_shows` intro (`say cases`, first holding wins; `memory.rival_met` is read before this night's add):

| # | `when` | Key |
|---|---|---|
| 1 | `memory.rival_met == 1 && memory.rival_last == 1` | `ne_rival_back_fled` |
| 2 | `memory.rival_met == 1 && memory.rival_last == 2` | `ne_rival_back_spared` |
| 3 | `memory.rival_met == 1` | `ne_rival_back_won` |
| 4 | `memory.rival_last == 3` | `ne_rival_again_beaten` |
| 5 | `memory.rival_last == 4` | `ne_rival_again_won` |
| 6 | `memory.rival_last == 2` | `ne_rival_again_spared` |
| 7 | (none) | `ne_rival_again_fled` |

`sim.json` rows (appended after row 25):

| Row | Setup | Expect | Proves |
|---|---|---|---|
| 26 | `ne_annex`, `smg-5med`, `careful`, seed 2003, `carry`, empty start | met ≥ 50, fled ≥ 5, spared ≤ 1, beaten ≥ 25, won ≥ 2, last 1–4 | a plain enforcer becomes Kade from nothing; he returns (met ≥ 50); later-night paths fire: beaten only exists for `ne_enemy_rival`, fled ≥ 5 / won ≥ 2 exceed the one creating outcome; spared ≤ 1 = he never surrenders |
| 27 | `ne_foundry`, `smg-5med`, `greedy`, seed 2004, `carry`, start met 1 · spared 1 · last 2 | met ≥ 50, fled ≥ 5, spared **= 1**, beaten ≥ 25, won ≥ 2 | state carried in from a "let go" first meeting drives later meetings in the other turf area; spared stays exactly 1 over every night (never surrenders, no re-creation) |

Values at 2000 runs (planning): row 26 met 660 · fled 73 · spared 0 · beaten 565 · won 22; row 27 met 722 · fled 74 · spared 1 · beaten 611 · won 27. Mins hold with margin from ~500 runs; default 2000 and gate 4000 both pass.

### Dependencies

- **Requires:** sprint branch at `259cb82` or later (iterations 1–2 + polish). Framework `main` @ `bdf3b12` (clean except a `.projex` doc) — unchanged by this plan.
- **Blocks:** sprint completion check (next derive).

### Constraints

- First meeting and every empty-memory night unchanged: no new dice/`chance`/`variants`/`random`/`roll` outside the gated `room_fight` line; existing behaviors, encounters, pools and weights untouched.
- Files are CRLF in the working tree (`core.autocrlf=true`). The Edit tool preserves CRLF; do not rewrite whole files with an LF-normalising tool. Appended CSV lines end with CRLF.
- `en.csv` and `README.md` are pure ASCII (straight quotes/apostrophes). CSV = `key,text`, split on the first comma. zh uses full-width punctuation and spaces around `{0}` / `{1}` as existing lines do.
- Do not build NER's csproj. Do not edit the framework. JSON comments follow source hygiene (no projex names/IDs).
- New `sim.json` rows go **after** row 25; never edit rows 1–25.

### Assumptions

- A1 — `&&` short-circuits in `when` (framework `Expr.cs`), so `dice(` last draws nothing when `memory.rival_met == 0` (V2b re-checks: identical rows).
- A2 — `knocked_out` fires with the enemy list intact; `EndFight` clears it before `combat_end` (framework `ExpeditionRun.cs`). Hence `rival_beat_you` sits in `knocked_out` and **before** each `end_fight { won: false }`.
- A3 — An enemy def's `on.defeated` runs for that enemy (`Emit` runs `subject.Def.Hooks`), after the kits' `defeated` (kill count, down line, drop).
- A4 — `ne_enemy_rival` without `opening` loads (lint V1) and is never surprised.

### Impact Analysis

- **Direct:** the 9 files above.
- **Adjacent:** on nights with Kade, one Annex/Foundry room fight (room 2+) becomes an enforcer-strength fight; may be harder than the rolled group at depth 2–3. Plain enforcers gain a tag only. `spare`, `run_off`, `knocked_out`, `flee`, `smoke_run` gain a check that does nothing without an enforcer/Kade.
- **Downstream:** saves gain `memory.rival_*` ints. A future reputation slice can hook Kade's outcomes.

---

## Implementation

### Overview

Six steps: enemies + combat → rules → kit + areas → text → sim rows → README; then gates. Diff blocks are exact (context lines unchanged, `+` added, `-` removed). Apply with the Edit tool one hunk at a time, matching context text exactly; indentation is spaces as shown. Lint fails between steps until Steps 1–4 are all in (effects, enemy, keys reference each other); run gates after Step 5.

### Step 1: Enforcer tag, Kade's enemy def, escape hooks, rival behaviors

**Objective:** Tag plain enforcers; define Kade; detect escapes before the enemy list clears; give Kade his behavior.
**Confidence:** High.
**Depends on:** None (references effects from Step 2).
Verify-Projex: Encouraged

**Files:** `ExpeditionFramework/enemies.json`, `ExpeditionFramework/combat.json`

**Changes — `enemies.json`** (two hunks; anchor on `"ne_enemy_enforcer"` / the enforcer's closing lines, since every human enemy has the same tags block):

```diff
     "ne_enemy_enforcer": {
       "name": "ne_enemy_enforcer",
       "tags": [
         "melee_style",
-        "human"
+        "human",
+        "enforcer"
       ],
```

```diff
       "behavior": "person_melee",
       "drops": "ne_drop_enforcer",
       "opening": "surprised"
     },
+    // Kade, the rival: an enforcer who walked away from you once, back on a later night. No encounter lists him;
+    // rival_shows in rules.json brings him in. He has no opening intent because he's expecting you, so an ambush or a
+    // jump gets no free turn on him, and his down lines leave him breathing because he keeps coming back.
+    "ne_enemy_rival": {
+      "name": "ne_enemy_rival",
+      "tags": [
+        "melee_style",
+        "human",
+        "rival"
+      ],
+      "stats": {
+        "hp": 16,
+        "defense": 11,
+        "attack": 4,
+        "dice_count": 1,
+        "dice_sides": 6,
+        "armor": 1,
+        "bleeds": 1,
+        "bribe": 150,
+        "drop_chance": 90,
+        "drop_credits": 40
+      },
+      "behavior": "rival",
+      "drops": "ne_drop_enforcer",
+      "on": {
+        "defeated": [ { "rival_outcome": { "outcome": 3 } } ]
+      }
+    },
     "ne_enemy_lockdown": {
```

**Changes — `combat.json`** (`fighting` kit interactions `smoke_run` and `flee`, then the end of `behaviors`):

```diff
           "do": [
             { "say": { "text": "ne_smoke_run", "args": ["item.name"], "tone": "good" } },
             { "alarm": 1 },
+            { "rival_beat_you": {} },
             { "end_fight": { "won": false } }
           ]
```

```diff
             "success": [
               { "alarm": 2 },
               { "say": { "text": "ne_flee_ok", "tone": "good" } },
+              { "rival_beat_you": {} },
               { "end_fight": { "won": false } }
             ],
```

```diff
     "person_ranged": [
       { "behavior": "hurt_ranged", "when": "self.hp * 10 <= self.max_hp * 4" },
       { "behavior": "ranged", "when": "self.hp * 10 > self.max_hp * 4" }
-    ]
+    ],
+
+    // The rival won't give himself up to you, whether or not he did once: hurt, he runs or shouts instead. Surrender's
+    // weight goes to running, so he gets away about as often as a hurt enforcer gives up or runs.
+    "rival": [
+      { "behavior": "rival_hurt", "when": "self.hp * 10 <= self.max_hp * 4" },
+      { "behavior": "melee", "when": "self.hp * 10 > self.max_hp * 4" }
+    ],
+    "rival_hurt": [
+      { "intent": "flee", "weight": 25 },
+      { "intent": "call_help", "weight": 25, "when": "!self.called_help" },
+      { "behavior": "melee", "weight": 50, "when": "!self.called_help" },
+      { "behavior": "melee", "weight": 75, "when": "self.called_help" }
+    ]
   }
 }
```

**Rationale:** Design table (enemy, behavior, recognition). `rival_beat_you` must precede `end_fight` (A2). Stats/drops equal the enforcer's so Kade is the same fight with a different mind.

**Verification:** V1, V9, V11.

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/enemies.json ExpeditionFramework/combat.json`.

---

### Step 2: Rival effects in `rules.json`

**Objective:** Creation, outcomes, appearance, intro; hook `run_off`, `spare`, and both room-table fight sites.
**Confidence:** High.
**Depends on:** Step 1 (tags, `ne_enemy_rival`).
Verify-Projex: Encouraged

**Files:** `ExpeditionFramework/rules.json`

**Changes** (five hunks):

(a) `run_off` (Kade's branch must come before the human branch so he never joins `fled`):

```diff
-    // Someone bolts. The peddler can't take the cart; anyone else may come back for you later.
+    // Someone bolts. The peddler can't take the cart; anyone else may come back for you later. The rival stays off the
+    // fled list: he comes back on another night, not later in this one, so a second meeting tonight can't count twice.
     "run_off": [
       { "remove": { "who": "self" } },
       { "cond": [
         { "when": "self.#cart", "do": [
           { "say": { "text": "ne_drop_cart_abandoned", "tone": "good" } },
           { "leave_cart": {} }
         ] },
-        { "when": "self.#human && !self.#boss", "do": [ { "list_add": { "list": "fled" } } ] }
+        { "when": "self.#rival", "do": [ { "rival_outcome": { "outcome": 1 } } ] },
+        { "when": "self.#human && !self.#boss", "do": [
+          { "list_add": { "list": "fled" } },
+          { "if": { "when": "self.#enforcer", "then": [ { "rival_begin": { "outcome": 1 } } ] } }
+        ] }
       ] }
     ],
```

(b) Insert the rival block right after `meet_fight` (after its closing `    },` and before the blank line + `// Someone you can trace back to a person comes asking for it.`):

```diff
         { "do": [ { "standoff": { "comeback": "arg.comeback" } } ] }
       ] } ]
     },
 
+    // The rival. The first rogue enforcer who walks away from you (runs, is let go, or stands over you as you go down or
+    // run) becomes Kade, and memory.rival_* keeps him from night to night: rival_met counts the nights you met him;
+    // rival_fled, rival_spared, rival_beaten and rival_won count how those meetings ended; rival_last is the latest
+    // ending (1 he ran, 2 you let him go, 3 you put him down, 4 he beat you). An enforcer you kill before then never
+    // becomes him, and Kade himself never gives up, so beaten only comes from a later night and spared only from the
+    // first. Whatever changes play needs rival_met > 0 on a night that started that way (run.rival_seen covers the night
+    // he first walks away), so until he exists a night plays exactly as it did before the rival.
+    "rival_outcome": {
+      "params": { "outcome": 0 },
+      "do": [
+        { "cond": [
+          { "when": "arg.outcome == 1", "do": [ { "add": { "var": "memory.rival_fled", "value": 1 } } ] },
+          { "when": "arg.outcome == 2", "do": [ { "add": { "var": "memory.rival_spared", "value": 1 } } ] },
+          { "when": "arg.outcome == 3", "do": [ { "add": { "var": "memory.rival_beaten", "value": 1 } } ] },
+          { "when": "arg.outcome == 4", "do": [ { "add": { "var": "memory.rival_won", "value": 1 } } ] }
+        ] },
+        { "set": { "var": "memory.rival_last", "value": "arg.outcome" } }
+      ]
+    },
+    // A plain enforcer walked away from you. With no rival yet, that enforcer is him from now on.
+    "rival_begin": {
+      "params": { "outcome": 0 },
+      "do": [ { "if": { "when": "memory.rival_met == 0", "then": [
+        { "set": { "var": "run.rival_seen", "value": 1 } },
+        { "add": { "var": "memory.rival_met", "value": 1 } },
+        { "rival_outcome": { "outcome": "arg.outcome" } }
+      ] } } ]
+    },
+    // You went down, or got away, with him still standing.
+    "rival_beat_you": [ { "cond": [
+      { "when": "any_enemy(target.#rival)", "do": [ { "rival_outcome": { "outcome": 4 } } ] },
+      { "when": "any_enemy(target.#enforcer)", "do": [ { "rival_begin": { "outcome": 4 } } ] }
+    ] } ],
+    // A room fight. On the rival's ground (areas with rival_turf), from the second room on and once a night, Kade has a
+    // 25% chance to be the one waiting, in place of whoever the room rolled: about one night in three there, often
+    // enough to remember him by, rare enough that he isn't every night's fight. The dice come last, so a night without
+    // him draws nothing extra. He came for you, so nobody who ran earlier tonight turns up in his place.
+    "room_fight": [ { "cond": [
+      { "when": "memory.rival_met > 0 && !run.rival_seen && run.rival_turf && run.depth >= 2 && dice(1, 100) <= 25", "do": [ { "rival_shows": {} } ] },
+      { "do": [ { "meet_fight": { "comeback": 1 } } ] }
+    ] } ],
+    // His line reads how the last meeting ended; the first time back he is still the enforcer you remember, and gives
+    // his name. rival_met is counted after the line, so it still holds the earlier nights.
+    "rival_shows": [
+      { "set": { "var": "run.rival_seen", "value": 1 } },
+      { "muster": { "enemy": "ne_enemy_rival" } },
+      { "say": { "cases": [
+        { "when": "memory.rival_met == 1 && memory.rival_last == 1", "text": "ne_rival_back_fled" },
+        { "when": "memory.rival_met == 1 && memory.rival_last == 2", "text": "ne_rival_back_spared" },
+        { "when": "memory.rival_met == 1", "text": "ne_rival_back_won" },
+        { "when": "memory.rival_last == 3", "text": "ne_rival_again_beaten" },
+        { "when": "memory.rival_last == 4", "text": "ne_rival_again_won" },
+        { "when": "memory.rival_last == 2", "text": "ne_rival_again_spared" },
+        { "text": "ne_rival_again_fled" }
+      ], "tone": "bad" } },
+      { "add": { "var": "memory.rival_met", "value": 1 } },
+      { "meet_fight": {} }
+    ],
+
     // Someone you can trace back to a person comes asking for it. kind: 0 the locker's owner, 1 a watcher at the slots.
```

(c) End of `spare` (the `] } }` that closes the 30% tip `if`; anchor on the `ne_surrender_tip_room` line above it, which is unique):

```diff
               { "say": { "text": "ne_surrender_tip_room", "args": [ { "text": "ne_forecast_{run.$scheduled}_name" } ], "tone": "hint" } }
             ] } }
           ] }
         ] }
-      ] } }
+      ] } },
+      { "if": { "when": "self.#enforcer", "then": [ { "rival_begin": { "outcome": 2 } } ] } }
     ],
```

(d) `room_table`, `run.next_hot` branch (anchor on `ne_hot_room`):

```diff
           { "say": { "text": "ne_hot_room", "tone": "bad" } },
           { "muster": { "pool": "fights" } },
-          { "meet_fight": { "comeback": 1 } }
+          { "room_fight": {} }
         ] },
```

(e) `room_table`, default fight branch (anchor on `{area}_room_fight`):

```diff
           { "say": { "text": "{area}_room_fight", "variants": 5, "tone": "bad" } },
           { "muster": { "pool": "fights" } },
-          { "meet_fight": { "comeback": 1 } }
+          { "room_fight": {} }
         ] }
```

After the change, `meet_fight { "comeback": 1 }` appears only inside `room_fight`; `meet_fight` has no other callers.

**Rationale:** Design table (creation, RNG safety, appearance, outcomes, same-night repeat). `rival_begin`'s `memory.rival_met == 0` guard makes plain enforcers after Kade stay plain; `run.rival_seen` keeps the creating night free of `rival_shows`. `meet_fight {}` (comeback 0) stops `bring_back` from replacing Kade.

**Verification:** V1, V3, V4, V11.

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/rules.json`. Lint `memory.rival_X is read but never written` = typo in a write name.

---

### Step 3: KO hook and rival turf

**Objective:** KO counts as "beat you"; Annex and Foundry are Kade's ground.
**Confidence:** High.
**Depends on:** Step 2 (`rival_beat_you`).
Do-Projex: Encouraged

**Files:** `ExpeditionFramework/kit.json`, `ExpeditionFramework/areas.json`

**Changes — `kit.json`** (`night.on.knocked_out`):

```diff
         "knocked_out": [
           { "say": { "text": "ne_knocked_out", "tone": "bad" } },
-          { "sound": "debris_impact" }
+          { "sound": "debris_impact" },
+          { "rival_beat_you": {} }
         ],
```

**Changes — `areas.json`** (two single-line edits in `areas`):

```diff
-      "vars": { "floors": 5, "hazard_dc": 12, "hazard_die": 6, "search_dc": 10, "loot_tier": 1, "tip": 60, "jackpot": 600 },
+      "vars": { "floors": 5, "hazard_dc": 12, "hazard_die": 6, "search_dc": 10, "loot_tier": 1, "tip": 60, "jackpot": 600, "rival_turf": 1 },
```

```diff
-      "vars": { "floors": 5, "hazard_dc": 12, "hazard_die": 6, "search_dc": 8, "loot_tier": 2, "tip": 80, "jackpot": 1000 },
+      "vars": { "floors": 5, "hazard_dc": 12, "hazard_die": 6, "search_dc": 8, "loot_tier": 2, "tip": 80, "jackpot": 1000, "rival_turf": 1 },
```

(First is `ne_annex`, second `ne_foundry`. `ne_sump` unchanged.)

**Rationale:** A2 (KO keeps the enemy list). A named area var is clearer than inferring turf from `run.loot_tier`.

**Verification:** V1, V10.

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/kit.json ExpeditionFramework/areas.json`.

---

### Step 4: Localization rows

**Objective:** 15 keys + header, en + zh.
**Confidence:** High.
**Depends on:** None (lint pairs with Steps 1–2).
Do-Projex: Encouraged

**Files:** `Localization/en.csv`, `Localization/zh.csv`

**Changes:** append at the end of each file, after the current last line `ne_ledger_boss_noise_again,…`; every new line ends with CRLF. Header comment is English in both files.

`en.csv`:

```csv
# The rival: Kade, the rogue enforcer who walked away from you once. Name, combat lines, and the line when he comes back
ne_enemy_rival,Kade
ne_enemy_rival_look,Kade, the rogue enforcer, baton already crackling. He's watching you, not the room.
ne_enemy_rival_hit_0,{0}'s baton finds the same ribs as last time. You lose {1} health.
ne_enemy_rival_hit_1,{0} knows how you move and is already there. You lose {1} health.
ne_enemy_rival_miss_0,{0}'s baton cracks against the wall where you just were.
ne_enemy_rival_miss_1,You slip {0}'s grab. He doesn't look surprised.
ne_enemy_rival_down_0,Kade goes down hard and stays down, but he's still breathing.
ne_enemy_rival_down_1,Kade hits the floor with a groan. He won't get up again tonight, but he will get up.
ne_rival_back_fled,The rogue enforcer who ran from you is here, and this time he isn't running. The tape on his uniform reads KADE.
ne_rival_back_spared,The rogue enforcer you let walk away is waiting for you. The tape on his uniform reads KADE. He doesn't look grateful.
ne_rival_back_won,The rogue enforcer who got the better of you is back for more. The tape on his uniform reads KADE.
ne_rival_again_beaten,Kade again, taped up where you put him down. He got up after you left, and he's come to settle it.
ne_rival_again_won,Kade again. He had the better of you last time, and he walks in like he expects it again.
ne_rival_again_spared,Kade again. You let him walk once, and he still hasn't decided what that makes you.
ne_rival_again_fled,Kade again. Last time he ran from you. He isn't running now.
```

`zh.csv`:

```csv
# The rival: Kade, the rogue enforcer who walked away from you once. Name, combat lines, and the line when he comes back
ne_enemy_rival,凯德
ne_enemy_rival_look,叛逃执法者凯德，电击警棍早已噼啪作响。他盯着的是你，不是这个房间。
ne_enemy_rival_hit_0,{0} 的警棍又一次砸中了上次那几根肋骨。你失去了 {1} 点生命。
ne_enemy_rival_hit_1,{0} 摸透了你的动作，早就等在那里。你失去了 {1} 点生命。
ne_enemy_rival_miss_0,{0} 的警棍砸在你刚才站着的墙边。
ne_enemy_rival_miss_1,你躲开了 {0} 的擒拿。他一点也不意外。
ne_enemy_rival_down_0,凯德重重倒下，再没起来，但还有气。
ne_enemy_rival_down_1,凯德呻吟着倒在地上。今晚他是起不来了，但他总会再站起来。
ne_rival_back_fled,那个从你手下逃走的叛逃执法者就在这里，这一次他没打算跑。他制服上的胶带写着：凯德。
ne_rival_back_spared,那个被你放走的叛逃执法者正等着你。他制服上的胶带写着：凯德。他看起来并不感激。
ne_rival_back_won,那个占过你上风的叛逃执法者又来了，还想再来一回。他制服上的胶带写着：凯德。
ne_rival_again_beaten,又是凯德，被你打倒的地方还缠着胶带。你走后他爬了起来，这次是来算账的。
ne_rival_again_won,又是凯德。上次他占了你的上风，走进来的样子像是笃定这次也一样。
ne_rival_again_spared,又是凯德。你放过他一次，他到现在也没想明白这让你成了什么样的人。
ne_rival_again_fled,又是凯德。上次他从你面前逃走了，这次他不跑了。
```

**Rationale:** `_hit`/`_miss`/`_down` are read as `{self}_hit` etc. with `variants: 2` (args: name, harm), so both `_0`/`_1` are required. `_look` is read by `describe_foes`. Down lines keep him alive (the kits' `drop` follows with "You go through Kade's pockets"). The intro lines take no args. zh name 凯德 matches the "叛逃执法者" naming of the enforcer.

**Verification:** V1 (locale compare, placeholders), V5.

**If this fails:** `git -C <work-root> checkout -- Localization/en.csv Localization/zh.csv` and re-append.

---

### Step 5: `sim.json` rival rows

**Objective:** Rows 26–27 after row 25.
**Confidence:** High.
**Depends on:** Steps 1–4.
Verify-Projex: Encouraged

**Files:** `sim.json`

**Changes** (end of `runs`):

```diff
     { "area": "ne_annex", "kit": "smg-5med", "bot": "greedy", "runs": 2000, "seed": 2002,
       "memory": { "start": { "ledger_mercy": 10, "ledger_greed": 30, "ledger_noise": 120, "ledger_debts": 10 },
-                  "expect": { "ledger_mercy": { "min": 10 }, "ledger_greed": { "min": 30 }, "ledger_noise": { "min": 120 }, "ledger_debts": { "min": 10 } } } }
+                  "expect": { "ledger_mercy": { "min": 10 }, "ledger_greed": { "min": 30 }, "ledger_noise": { "min": 120 }, "ledger_debts": { "min": 10 } } } },
+    { "area": "ne_annex", "kit": "smg-5med", "bot": "careful", "runs": 2000, "seed": 2003,
+      "memory": { "carry": true,
+                  "expect": { "rival_met": { "min": 50 }, "rival_fled": { "min": 5 }, "rival_spared": { "max": 1 }, "rival_beaten": { "min": 25 }, "rival_won": { "min": 2 }, "rival_last": { "min": 1, "max": 4 } } } },
+    { "area": "ne_foundry", "kit": "smg-5med", "bot": "greedy", "runs": 2000, "seed": 2004,
+      "memory": { "start": { "rival_met": 1, "rival_spared": 1, "rival_last": 2 }, "carry": true,
+                  "expect": { "rival_met": { "min": 50 }, "rival_fled": { "min": 5 }, "rival_spared": 1, "rival_beaten": { "min": 25 }, "rival_won": { "min": 2 } } } }
   ],
   "expect": {
```

**Rationale:** sim rows table. Explicit seeds; appended so rows 1–25 keep index and seed. `min`/`max` on carried counts (framework README: `--runs` changes a carried row's count); `rival_spared: 1` is exact on purpose, since it can't depend on run count.

**Verification:** V2, V2c, V6.

**If this fails:** `git -C <work-root> checkout -- sim.json`. `FAIL runs[25]: memory.rival_X …` = row 26 (0-based index): `beaten` 0 → Kade never appears/never defeated (check `room_fight` wiring, `rival_turf`, `on.defeated`); `met` 0 → creation hooks missing. `runs[26]` `rival_spared` ≠ 1 → Kade surrendered (behavior) or `rival_begin` guard missing.

---

### Step 6: README

**Objective:** Document the rival.
**Confidence:** High.
**Depends on:** Steps 1–5.
Do-Projex: Encouraged

**Files:** `README.md`

**Changes:**

(a) Files table:

```diff
-| `enemies.json` | The 22 enemies, including each boss's weak point |
+| `enemies.json` | The 23 enemies, including each boss's weak point and the rival |
```

(b) New section between the end of `### Across nights` (line ending `Mixed nights keep their own line.` + blank line) and `## Testing`:

```diff
 act of mercy is the earliest it can come. Mixed nights keep their own line.
 
+## The rival
+
+The first rogue enforcer who walks away from you becomes Kade, and from then on he remembers you. Walking away means he
+runs (on his own, or when he sees someone beside him drop), you let him go after he gives up, or he is still standing
+when you are knocked out or get away from the fight. An enforcer you kill before then is simply dead, and the next one
+gets the chance. Until Kade exists, a night plays exactly as it would without him.
+
+On later nights in the Annex and the Foundry, each room fight from the second room on has a 25% chance to be Kade in
+place of whoever was there, at most once a night: about one night in three there. His first line says how your last
+meeting ended (he ran, you let him go, you put him down, or he got the better of you), and the first time he comes back
+he gives his name. He fights like any rogue enforcer, with two differences: he is never caught off guard, so an ambush
+gets no free turn on him, and he never gives up. Hurt, he runs or shouts for help instead. When you put him down he
+lives, and he comes back another night.
+
+Your save keeps him in `memory.rival_met` (the nights you met him), `memory.rival_fled`, `memory.rival_spared`,
+`memory.rival_beaten` and `memory.rival_won` (how those meetings ended) and `memory.rival_last` (the latest ending). A
+new game has no Kade. He adds nothing to the Ledger of the Night beyond what any fight does: letting him go is mercy
+like any other spare, and running from him makes the same noise as running from anyone.
+
 ## Testing
```

(c) Testing paragraph:

```diff
-The last two rows of `sim.json` keep memory between runs. The first plays its nights in a row from empty ledger totals
-and checks that they grow; the second starts every night with high totals, so the boss's "again" lines come up.
+The last four rows of `sim.json` keep memory between runs. The first plays its nights in a row from empty ledger totals
+and checks that they grow; the second starts every night with high totals, so the boss's "again" lines come up. The
+third plays Annex nights in a row from no rival, so an enforcer has to walk away and Kade has to come back and be
+beaten. The fourth plays Foundry nights in a row after you let Kade go once, and checks that he never gives up again.
+The rows before these start every run with an empty save, so the rival never changes the balance table below.
```

(d) `## Differences from the original`, last bullet (after `- The Ledger of the Night is new. …`):

```diff
 - The Ledger of the Night is new. It only adds lines; nothing that decides a fight, a search or loot reads it.
+- The rival, Kade, is new. Until a rogue enforcer walks away from you nothing changes; after that he can take the
+  place of a room fight in the Annex or the Foundry.
```

**Rationale:** Sprint piece (4), rival part. Numbers match `rules.json` (25%, room 2+, once a night) and the measured rate.

**Verification:** V7, V8; judgment check on prose.

**If this fails:** `git -C <work-root> checkout -- README.md`.

---

## Verification Plan

Paths: `<work-root>` = sprint work-root; `<framework>` = ExpeditionFramework repo; `<baseline>` = pre-sprint 4000-run output; `<scratch>` = a folder outside the work-root (all from the sprint's established-facts file). Run ef-sim from `<framework>` (framework HEAD builds; if it doesn't, export `git archive HEAD` as before). Shell: Git Bash.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C1, C6, C8 · Steps 1–4 | `dotnet run -c Release --project tools/EfSim -- lint "<work-root>" --strict` | `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`; exit 0 | unknown effect/behavior/enemy, missing key in en or zh, placeholder mismatch, memory read never written |
| V2 | C9 · Steps 1–5 | `dotnet run -c Release --project tools/EfSim -- run "<work-root>" --runs 4000 > <scratch>/rival-4000.txt 2>&1` (background, several minutes) | last line `ef-sim night_expeditions_reborn: all checks passed`; exit 0; `grep -c FAIL` = 0 | memory expects unmet, runtime text/arg errors in Kade's lines |
| V2b | C10 | `diff <(grep '^ne_' "<baseline>") <(grep '^ne_' <scratch>/rival-4000.txt \| head -23)` | no output (else each value within ±1.0 of its baseline row, and record it) | RNG drawn on empty-memory nights |
| V2c | C7, C10 | `grep '^ne_' <scratch>/rival-4000.txt \| sed -n '24,25p'`; `grep -c '^ne_' <scratch>/rival-4000.txt` | rows 24–25 `ne_sump random0+random1+random2 random 4000 20.3% 65.2% 34.8%` and `ne_annex smg-5med greedy 4000 51.6% 31.7% 68.3%` (spacing aside); count `27` | ledger rows shifted; a new row missing |
| V2d | C9 | `diff <(grep WARN "<baseline>") <(grep WARN <scratch>/rival-4000.txt)` | no output | new load warning (e.g. unused enemy) |
| V3 | C5 | `cd "<work-root>/ExpeditionFramework" && grep -o '"var": "memory\.[a-z_]*"' *.json \| sort \| uniq -c` | the 4 `kit.json` `memory.ledger_*` lines (1 each) plus `rules.json`: `memory.rival_beaten` 1, `rival_fled` 1, `rival_last` 1, `rival_met` 2, `rival_spared` 1, `rival_won` 1 | missing/extra/misplaced write |
| V4 | C3, C11 | `git -C "<work-root>" diff -U0 -- ExpeditionFramework \| grep '^+' \| grep -v '^+++' \| grep -v '^+ *//' \| grep -E 'dice\(\|chance\|variants\|"random"\|"roll"'` | exactly 1 line, containing `"memory.rival_met > 0 && !run.rival_seen && run.rival_turf && run.depth >= 2 && dice(1, 100) <= 25"` | ungated randomness; dice not last |
| V4b | C3 | `cd "<work-root>/ExpeditionFramework" && grep -c '"meet_fight": { "comeback": 1 }' rules.json; grep -c '"room_fight": {}' rules.json; grep -c '"meet_fight": {}' rules.json` | `1`, `2`, `1` | a room-table site not routed through `room_fight`; Kade's fight allowing `bring_back` |
| V5 | C6 | `cd "<work-root>/Localization" && grep -c '^ne_enemy_rival\|^ne_rival_' en.csv; grep -c '^ne_enemy_rival\|^ne_rival_' zh.csv; LC_ALL=C grep -c $'[^\t\r -~]' en.csv` | `15`, `15`, `0` (`grep -c` exits 1 on 0; that is the pass) | missing rows; non-ASCII in en |
| V6 | C7 | `git -C "<work-root>" diff -U0 -- sim.json \| grep '^[-+] '` | exactly one `-` line (row 25's `expect` line) and seven `+` lines: that line with `} } },` then the 6 new lines | edits to rows 1–25; rows elsewhere |
| V7 | C12 | `cd "<work-root>" && grep -c '^## The rival' README.md; grep -c 'memory\.rival_' README.md; grep -c 'The last four rows' README.md; grep -c 'The rival, Kade, is new' README.md; grep -c 'The 23 enemies' README.md` | `1`, `≥1`, `1`, `1`, `1` | missing section/paragraph/bullet |
| V8 | C12 | `LC_ALL=C grep -n $'[^\t\r -~]' "<work-root>/README.md"` | no output | non-ASCII in README |
| V9 | C1 | `cd "<work-root>/ExpeditionFramework" && grep -c '"enforcer"' enemies.json; grep -c '"ne_enemy_rival": {' enemies.json; grep -c '"opening"' <(awk '/"ne_enemy_rival": \{/,/^    \},?\r?$/' enemies.json)` | `1`, `1`, `0` (the last `grep -c` exits 1 on 0; that is the pass) | tag on the wrong enemy; Kade given an opening |
| V10 | C3 | `cd "<work-root>/ExpeditionFramework" && grep -c '"rival_turf": 1' areas.json; grep -c 'rival_beat_you' combat.json kit.json` | `2`; `combat.json:2`, `kit.json:1` | turf missing; an escape path not counted |
| V11 | C1, C3 | `cd "<work-root>/ExpeditionFramework" && grep -c 'ne_enemy_rival' areas.json; grep -c '"enemy": "ne_enemy_rival"' rules.json` | `0`, `1` | Kade added to a pool (moves weights) |
| V12 | Constraints | `git -C "<work-root>" diff --stat` | exactly 9 files: the 5 `ExpeditionFramework/*.json` above, `Localization/en.csv`, `Localization/zh.csv`, `sim.json`, `README.md` | edits outside scope |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| Kade's lines read in the pack's voice, the "back" lines tie to the right ending, down lines leave him alive; zh reads naturally | C6 | Prose quality |
| README rival section matches the code (creation exits, 25% / room 2+ / once a night, two behavior changes, memory names, ledger statement) | C12 | Prose vs code reading |
| `git -C <work-root> status --porcelain` shows only the 9 files before commit; no ef-sim output in the work-root | Constraints | V12 + status; listed so run output goes to `<scratch>` only |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 enemy/tag | V1, V9, V11 | lint clean; 1 / 1 / 0; not in pools |
| C2 creation | V2 (row 26 met ≥ 50 from empty), V3 | passes; writes as listed |
| C3 appearance | V4, V4b, V10, V11, V2 (row 26–27 met) | gated line; 1/2/1; turf 2; muster 1 |
| C4 behavior | V2 (row 27 `rival_spared` = 1, row 26 ≤ 1; fled ≥ 5), V9 | passes; no opening |
| C5 writes | V3 | as listed |
| C6 text | V1, V5 | 15 / 15 / 0 |
| C7 sim rows | V6, V2c | 1 `-` / 7 `+`; 27 rows |
| C8 lint | V1 | 0 / 0 |
| C9 sim | V2, V2d | all checks passed; WARN unchanged |
| C10 balance | V2b, V2c | identical |
| C11 RNG | V4 | 1 line |
| C12 README | V7, V8, judgment | present, ASCII, accurate |

---

## Rollback Plan

1. Before commit: `git -C <work-root> checkout -- ExpeditionFramework/enemies.json ExpeditionFramework/combat.json ExpeditionFramework/rules.json ExpeditionFramework/kit.json ExpeditionFramework/areas.json Localization/en.csv Localization/zh.csv sim.json README.md`.
2. After commit: `git -C <work-root> revert <sha>` on the sprint branch (no amend: blocked by the user's git safety hook).

---

## Notes

### Judgment calls (objective left these open)

- **Enemy: the rogue enforcer.** Rejected: looter (more common but ranged and weaker, less "beat you"), scav/knifer (Sump only, weak), welder (Foundry only), any boss (can't run or surrender; `run_off` excludes bosses). Enforcer's surrender/flee/morale exits make survival plausible.
- **Kade is made by survival, not by the first meeting.** The first enforcer you meet usually dies, and its down text says so; picking "first met" would leave most players with a dead rival or a rival whose first meeting needed new lines. Kills before Kade write nothing.
- **Separate enemy def for later meetings** (same stats/drops). Gives the HUD name, non-lethal down lines, own behavior and `on.defeated` with no per-entity marking.
- **No `memory.$rival_name`.** Fixed localized name; a memory text would freeze rendered text in one language and carries nothing per-save.
- **Appearance: 25%, room 2+, once a night, Annex/Foundry, replacing the rolled fight.** Rejected: a new pool encounter gated by `when` (adds a weighted spawn to the pools on memory nights, which the objective asked to avoid); deterministic first room fight (every turf night); relaxing the enforcer encounters' depth gates (still needs marking which enforcer is him; frequency hard to tune). 40% was probed first (~50% of turf nights): too often.
- **Behavior: never surrenders, never surprised.** Surrender's weight moves to flee so his survival rate stays like a hurt enforcer's. Consequence: `finish` can't apply, so Kade has no death path (YAGNI: an "end the rivalry" path is a later slice).
- **"Beat you" includes escaping** (flee / smoke run) — he holds the field. Matches the objective's "fled or beat you".
- **Ledger: no new writes.** Existing spare → mercy, flee → noise already apply; extra rival writes would double count and change ledger lines on memory nights.
- **Faction:** rogue enforcer = Annex security deserter (`security` in 2611122348-night-reputation-proposal.md). Natural hooks if accepted: Kade's outcomes. Not written now.
- **Becoming-on-KO nights:** creation happens in `knocked_out`, before `run_end`, so it persists.

### Planning evidence

- Scratch copy of the pack outside the repo; Steps 1–6 applied with the exact hunks above.
- Scratch lint (`--strict`): `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`.
- First probe (same logic, 40% chance, 2000 runs, `-1` expects to print values): carried rows met on ~46–51% of turf nights; random bots create Kade mostly by "beat you" (annex random: won 452 / met 795).
- Reach probe (final logic at 25%, plus a scratch-only `cond` counting which intro case won into `memory.p1..p7`; 2000 runs): row 26 `ne_annex smg-5med careful` from empty → met 660 · fled 73 · spared 0 · beaten 565 · won 22 · last 3; intro: back_fled 1 · again_beaten 564 · again_won 22 · again_fled 72. Row 27 `ne_foundry smg-5med greedy`, start spared → met 722 · fled 74 · spared 1 · beaten 611 · won 27; intro: back_spared 1 · again_beaten 619 · again_won 27 · again_fled 74. Kade shows on 33% (Annex) / 36% (Foundry) of nights. Outcomes sum to met in Annex (every meeting ended); Foundry has 9 meetings with no ending (sneak/bribe). The probe `cond` is not part of the plan.
- Final scratch gate (exact Steps 1–5, `--runs 4000`): `ef-sim night_expeditions_reborn: all checks passed`; 27 `^ne_` rows; first 23 **identical** to `<baseline>` (`diff` empty); rows 24–25 = `20.3% 65.2% 34.8%` / `51.6% 31.7% 68.3%` (iteration-2 values); WARN set identical (12). New rows: `ne_annex smg-5med careful 4000 38.5% 14.8% 85.2%` (no-rival row: 40.8 / 14.7) and `ne_foundry smg-5med greedy 4000 44.9% 37.9% 62.1%` (no-rival row: 45.2 / 37.6): Kade costs a careful Annex player ~2 points of clears, nothing on KO.
- Dry runs on scratch: V3 as listed · V4 1 line · V5 15/15/0 · V7 1/2/1/1/1 · V9 1/1/0 · V11 0/1. README blocks applied to a scratch README: V8 no output.

### Risks

- `ne_rival_back_won` and `ne_rival_again_spared` are not reached in the kept rows (static lint covers key and arg count; neither takes args). Back-won is the common creation for random bots (first probe).
- Kade can replace a lighter rolled group at depth 2–3 in the Annex. Measured effect ≤ ~2.3 points on memory rows; balance rows unaffected (empty memory).
- Mins fail under very small `--runs` (< ~500). Gate 4000, default 2000; README says use at least 2000.
- The stranger's "helps" removal or a bait can remove Kade without an ending; `met` still counts. Harmless.

### Split Verdict

No split — heuristic tripped (6 steps, ~710 lines, ~49 KB) but steps are tightly coupled: lint fails until effects (Step 2), enemy/behaviors (Step 1), hooks (Step 3) and keys (Step 4) are all in, and the sim rows test all of them together. Single scope (NER pack).

### Open Questions

- [ ] (none)
