# Night Ledger: per-run counters and read-back lines

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan step, sprint iteration 1)
> **Parent:** 2611122249-night-ledger-sprint.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 1
> **Source:** Direct request (sprint derive objective, iteration 1)
> **Related Projex:** 2611122249-night-ledger-sprint.md | idea: 2611120214-room-events-npcs-narrative-imagine.md § Ledger of the Night (base checkout only) | ranking: 2611120240-content-expansion-synthesis-eval.md (base checkout only)
> **Partial Execution:** executed in full via 2611122313-night-ledger-counters-patch.md [PATCHED]
> **Worktree:** No — executes in the sprint work-root on branch `projex/sprint/2611122249-night-ledger`; no worktree of its own.

---

## Summary

Adds four per-run counters (`run.ledger_mercy`, `run.ledger_greed`, `run.ledger_noise`, `run.ledger_debts`), raised by choices that already exist in `ExpeditionFramework/*.json`, and three named effects that read them back: a boss-intro line (`ledger_boss`), a final-room mood line (`ledger_final`, on boss beaten and boss-away search) and a closing night-log line (`ledger_log`). 19 new text keys in `en.csv` + `zh.csv`. Text and counters only: no roll, DC, loot count or alarm value changes.

**Scope:** NER pack data only: `ExpeditionFramework/{rules,events,combat,kit}.json`, `Localization/{en,zh}.csv`.
**Estimated Changes:** 6 files, ~70 added JSON lines, 40 added CSV lines (20 per locale incl. one header).

**Pre-validated.** Every edit below was applied to a scratch copy of the pack during planning: `ef-sim lint --strict` → 0 errors 0 warnings; `ef-sim run --runs 4000` → result recorded under Notes § Planning evidence. The executor repeats both against the work-root.

---

## Objective

### Problem / Gap / Need

NER has no ledger: nothing records how a night was played, so the boss, the final room and the night log say the same things whether you spared everyone or robbed the peddler. Sprint goal piece (1) of 2611122249-night-ledger-sprint.md.

### Success Criteria

- [x] C1 — Each counter is written at ≥1 site: mercy 5 writes, greed 7, noise 1 (inside the shared `alarm` effect, so every alarm-raising site feeds it), debts 7 (6 raise, 1 settle).
- [x] C2 — Each counter is read in all three read-back effects (`ledger_boss`, `ledger_final`, `ledger_log`), and those are called: `ledger_boss` ×1 (inside `boss_appears`), `ledger_final` ×2 (boss win in `combat.json`, `boss_away` search), `ledger_log` ×1 (`run_end`).
- [x] C3 — 19 `ne_ledger_*` keys exist in both `en.csv` and `zh.csv`, Chinese written.
- [x] C4 — `ef-sim lint <work-root> --strict` → `0 error(s), 0 warning(s)`, exit 0.
- [x] C5 — `ef-sim run <work-root> --runs 4000` → `all checks passed`, exit 0.
- [x] C6 — Every `^ne_` balance row within ±1 point of the baseline (expected: identical, see Constraints).
- [x] C7 — No added line introduces randomness (`dice(`, `chance`, `variants`) or touches `run.alarm`.

### Out of Scope

- `memory.*` totals, cross-night lines, `sim.json` memory rows (sprint piece 2).
- The rival (piece 3). README (piece 4).
- Any change to combat, loot, alarm numbers, bot rules or `sim.json`.
- The unused key `ne_boss_beaten` ("The final room is cleared.") stays as it is.
- Framework repo: read-only.

---

## Context

### Current State

- `rules.json` `effects.alarm` is the single effect every alarm-raising site calls (`{ "alarm": n }`, 24 call sites; two lower it with `-4`). `quiet_room` lowers `run.alarm` directly with `set`.
- `enter_final` (`rules.json`) has three branches: alarm ≥ 8 (boss heard you), 15% boss away (`event: boss_away`), else normal. Both fight branches, and `boss_away`'s `wait` choice, call the named effect `boss_appears`, which says `{role.boss}_intro`. `boss_appears` has exactly these three callers.
- Boss beaten = `combat.json` `combat_end`, won branch, `if run.boss_fight` block (jackpot line, `find_loot`, `find_credits`). Boss away = `events.json` `boss_away.search`.
- `kit.json` `night.on.run_end` writes one `night_log` per outcome (`ne_night_knocked_out` + kit lost | `ne_night_cleared` | `ne_night_returned`).
- Lines: a line is a key, `{text,args,tone}` or `{cases}`. `cases` picks the first case whose `when` holds (framework `Lines.Choose`); `say` with no matching case logs nothing; `night_log` with no match would log an empty string, hence every `ledger_log` case list ends in an unconditional case. `variants` rolls the run's random stream (`Lines.Render` → `Run.Roll`), so new lines use no `variants`.
- Bosses include animals and machines (brood mother, slag leader hound, drone swarm, lockdown), so boss-intro ledger lines are narration about `{0}`, never speech from it.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/rules.json` | Shared values/effects | `alarm` also adds noise; `claimant` adds a debt; `boss_appears` calls `ledger_boss`; new effects `ledger_boss`, `ledger_final`, `ledger_log` |
| `ExpeditionFramework/events.json` | Events, standoff, peddler | 14 counter writes; `boss_away.search` calls `ledger_final` |
| `ExpeditionFramework/combat.json` | Combat kit | Boss-win block calls `ledger_final` |
| `ExpeditionFramework/kit.json` | Night kit | `search` adds greed when bag heavy; `run_end` calls `ledger_log` |
| `Localization/en.csv` | English text | Append ledger section (19 keys) |
| `Localization/zh.csv` | Chinese text | Append same 19 keys, Chinese |

### Counter design (decided; do not re-derive)

| Counter | +1 at (file › site) | Notes |
|---|---|---|
| `run.ledger_mercy` | events › `surrender.spare` (once per choice) · `stranger.give` · `stranger.food` · `standoff.feed` · `standoff.hand_back` (then-branch) | 5 write sites (give and food are two occurrences of one replaced line) |
| `run.ledger_greed` | events › `surrender.finish` · `stranger.rob` (on attempt) · `peddler.rob` · `slots.pull10/25/50` (paid pulls only; `ticket` is free) · kit › `search` adds `val.heavy_bag` (1 when `run.found_items >= 6`, else 0) | "greedy looting" = searching on with an already heavy bag |
| `run.ledger_noise` | rules › `effects.alarm` adds `max(0, arg.n)` | Every alarm point raised, uncapped, never decays. `run.alarm` untouched; negative calls (`-4`) add 0; `quiet_room`'s direct decrement is not noise |
| `run.ledger_debts` | events › `standoff.bribe` (on paying) · `standoff.smokes` (on offering) · `peddler.food` · `peddler.smokes` · `after_counter` when a trade happened · rules › `claimant` (someone came for what you took) | `standoff.hand_back` settles one: `max(0, run.ledger_debts - 1)` |

Read-back order (same in all three effects; first holding case wins):

| # | Case | `when` | boss | final | log |
|---|---|---|---|---|---|
| 1 | mixed | `run.ledger_mercy >= 1 && run.ledger_greed >= 3` | ✓ | ✓ | ✓ |
| 2 | greed | `run.ledger_greed >= 3` | ✓ | ✓ | ✓ |
| 3 | mercy | `run.ledger_mercy >= 1` | ✓ | ✓ | ✓ |
| 4 | debts | `run.ledger_debts >= 1` | ✓ | ✓ | ✓ |
| 5 | noise | boss: `run.ledger_noise >= 8 && run.alarm < 8` · final/log: `run.ledger_noise >= 12` | ✓ | ✓ | ✓ |
| 6 | quiet | final: `run.ledger_noise <= 3` · log: `run.ledger_noise <= 3 && !run.outcome_knocked_out` | — | ✓ | ✓ |
| 7 | even | unconditional | — (boss says nothing extra) | ✓ | ✓ |

Thresholds come from a planning probe (scratch copy, 400 runs × 23 rows, counters summed into carried memory): at the final room greed ≥ 3 held in ~16% of careful/greedy-bot runs, noise ≥ 8 in 17–31%; at night end noise ≥ 12 in 29–37%, noise ≤ 3 in ~18%; mercy and debts are rare for bots (bots seldom spare or deal) but are deliberate player acts, so ≥ 1 is the threshold. The boss noise case excludes `run.alarm >= 8` because that branch already says "They heard you coming".

### Dependencies

- **Requires:** framework `main` @ `0c9360b` (unchanged; `cases` lines, named effects, `night_log` inline line). Sprint branch at `01a4ce7` or later.
- **Blocks:** sprint piece 2 (carried `memory.ledger_*` totals mirror these counters).

### Constraints

- No RNG consumption added: no `dice(`, `chance`, `variants`, `random`, `roll` in added lines. The sim's random stream is then untouched and the balance table should come out **identical** to the baseline (criterion allows ±1).
- No bot-visible change: no new interaction ids, no `when` on existing interactions changed (bots in `sim.json` pick by id).
- Files are CRLF in the working tree (`core.autocrlf=true`, index LF). Keep CRLF; the Edit tool preserves it. Do not rewrite whole files with a tool that normalises to LF.
- `en.csv` is pure ASCII: straight quotes and apostrophes only. CSV format is `key,text` split on the first comma; commas inside text are fine.
- Do not build NER's csproj (installs into the live game). Do not edit the framework.
- Comments in JSON follow source hygiene: no projex names/IDs.

### Assumptions

- A1 — `cases` + `tone` on a `say` and `cases` + `color` on a `night_log` compile (verified in planning lint; V1 re-checks).
- A2 — Adding a `do` to `stranger.rob` and `standoff.smokes` (both currently `check`-only) runs it before the check, as `standoff.bribe` already does, without changing odds display (verified in planning lint/sim; V1/V2 re-check).
- A3 — Named effects defined in `rules.json` are callable from `combat.json`, `events.json` and `kit.json` (existing precedent: `drop`, `find_loot`, `alarm`).

### Impact Analysis

- **Direct:** the 6 files above.
- **Adjacent:** every `{ "alarm": n }` call site now also feeds noise (intended); `boss_appears` callers (heard branch, normal branch, `boss_away.wait`) now print one extra line when a case holds.
- **Downstream:** sprint piece 2 will add `memory.ledger_*` totals from these counters in `run_end`.

---

## Implementation

### Overview

Three edit steps (counter writes → read-back effects and call sites → text), then verification. Each JSON edit is an insertion; the diff blocks below are exact (context lines unchanged, `+` lines added, `-`/`+` pairs replace one line). Apply with the Edit tool, one hunk at a time, matching the context text exactly. Indentation is spaces as shown.

### Step 1: Counter writes

**Objective:** Every source site raises its counter.
**Confidence:** High (applied and linted in planning).
**Depends on:** None.
Do-Projex: Encouraged

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/events.json`, `ExpeditionFramework/kit.json`

**Changes — `rules.json`:**

```diff
@@ effects.alarm (one line becomes four)
-    "alarm": { "params": { "n": 1 }, "do": [ { "set": { "var": "run.alarm", "value": "clamp(run.alarm + arg.n, 0, 10)" } } ] },
+    "alarm": { "params": { "n": 1 }, "do": [
+      { "set": { "var": "run.alarm", "value": "clamp(run.alarm + arg.n, 0, 10)" } },
+      { "add": { "var": "run.ledger_noise", "value": "max(0, arg.n)" } }
+    ] },
@@ effects.claimant
           { "text": "ne_event_slots_seen", "args": ["role.local.name"], "tone": "bad" }
         ] } },
         { "muster": { "role": "local" } },
+        { "add": { "var": "run.ledger_debts", "value": 1 } },
         { "standoff": {} },
```

**Changes — `events.json`** (top to bottom):

```diff
@@ effects.after_counter
         { "when": "run.trade_bought > 0 || run.trade_cash != 0", "do": [
           { "set": { "var": "run.peddler_friendly", "value": 1 } },
+          { "add": { "var": "run.ledger_debts", "value": 1 } },
           { "say": "ne_trade_done" }
@@ standoff.bribe
             { "set": { "var": "run.bribe_paid", "value": "val.bribe" } },
+            { "add": { "var": "run.ledger_debts", "value": 1 } },
             { "credits": "-run.bribe_paid" }
@@ standoff.feed
-          "do": [ { "say": { "text": "ne_feed_ok", "args": ["item.name"], "tone": "good" } } ]
+          "do": [ { "say": { "text": "ne_feed_ok", "args": ["item.name"], "tone": "good" } }, { "add": { "var": "run.ledger_mercy", "value": 1 } } ]
@@ standoff.smokes (new "do" line between "uses" and "check")
           "when": "all_enemies(target.#human)",
           "uses": { "select": "#smokes", "each": false, "consume": 1 },
+          "do": [ { "add": { "var": "run.ledger_debts", "value": 1 } } ],
           "check": {
@@ standoff.hand_back, take_back.then
                 { "say": { "text": "ne_hand_back_ok", "args": ["run.$taken"], "tone": "good" } },
-                { "set": { "var": "run.claimant", "value": 0 } }
+                { "set": { "var": "run.claimant", "value": 0 } },
+                { "add": { "var": "run.ledger_mercy", "value": 1 } },
+                { "set": { "var": "run.ledger_debts", "value": "max(0, run.ledger_debts - 1)" } }
               ],
@@ surrender.spare
           "do": [
+            { "add": { "var": "run.ledger_mercy", "value": 1 } },
             { "for_each": { "in": "surrendered", "do": [ { "bind": { "self": "target", "do": [ { "spare": {} } ] } } ] } },
@@ surrender.finish
           "do": [
+            { "add": { "var": "run.ledger_greed", "value": 1 } },
             { "alarm": 2 },
             { "say": { "text": "ne_surrender_finished", "tone": "bad" } },
@@ stranger.give AND stranger.food — the same line occurs exactly twice; replace both (Edit replace_all)
-          "do": [ { "set": { "var": "run.stranger_fate", "value": 1 } } ],
+          "do": [ { "set": { "var": "run.stranger_fate", "value": 1 } }, { "add": { "var": "run.ledger_mercy", "value": 1 } } ],
@@ stranger.rob (new "do" line before "check")
           "id": "rob", "label": "ne_event_stranger_rob", "group": "attack",
+          "do": [ { "add": { "var": "run.ledger_greed", "value": 1 } } ],
           "check": {
@@ slots.pull10 / pull25 / pull50 (three separate lines; append the greed add to each)
-          "do": [ { "credits": -10 }, { "add": { "var": "run.pulls", "value": 1 } } ],
+          "do": [ { "credits": -10 }, { "add": { "var": "run.pulls", "value": 1 } }, { "add": { "var": "run.ledger_greed", "value": 1 } } ],
-          "do": [ { "credits": -25 }, { "add": { "var": "run.pulls", "value": 1 } } ],
+          "do": [ { "credits": -25 }, { "add": { "var": "run.pulls", "value": 1 } }, { "add": { "var": "run.ledger_greed", "value": 1 } } ],
-          "do": [ { "credits": -50 }, { "add": { "var": "run.pulls", "value": 1 } } ],
+          "do": [ { "credits": -50 }, { "add": { "var": "run.pulls", "value": 1 } }, { "add": { "var": "run.ledger_greed", "value": 1 } } ],
@@ peddler.food
             { "set": { "var": "run.peddler_food", "value": 1 } },
             { "set": { "var": "run.peddler_friendly", "value": 1 } },
+            { "add": { "var": "run.ledger_debts", "value": 1 } },
             { "say": { "text": "ne_event_peddler_traded", "args": ["item.name"], "tone": "good" } },
@@ peddler.smokes
             { "set": { "var": "run.peddler_smokes", "value": 1 } },
+            { "add": { "var": "run.ledger_debts", "value": 1 } },
             { "set": { "var": "run.next_quiet", "value": 1 } },
@@ peddler.rob
             { "set": { "var": "run.peddler_robbed", "value": 1 } },
+            { "add": { "var": "run.ledger_greed", "value": 1 } },
             { "cond": [
```

Anchors to watch: `"id": "rob"` occurs twice in `events.json` (stranger, peddler) — the stranger hunk anchors on `"label": "ne_event_stranger_rob"`. `"do": [` + spare/finish lines are unique by their second line. `peddler.smokes`'s `run.peddler_smokes", "value": 1` line is unique (the `enter` block sets it to 0).

**Changes — `kit.json`:**

```diff
@@ night.search
-          "do": [ { "add": { "var": "run.searches", "value": -1 } } ],
+          "do": [ { "add": { "var": "run.searches", "value": -1 } }, { "add": { "var": "run.ledger_greed", "value": "val.heavy_bag" } } ],
```

**Rationale:** Writes sit at the choice itself, not in shared helpers that other paths reach (e.g. mercy in the `surrender.spare` choice, not in the `spare` effect, so it counts the decision once). Noise goes in the one `alarm` effect so all 24 sites are covered without touching them, and `run.alarm` keeps its clamp and decay. Enemy `flee` / morale break are not player choices (intent `flee` has no tell and no player option), so "letting a fleeing enemy go" has no site; feeding animals and handing goods back stand in as mercy.

**Verification:** V1 (compiles), V3 (write counts), V5 (no randomness).

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/rules.json ExpeditionFramework/events.json ExpeditionFramework/kit.json` and redo hunk by hunk; lint names the failing path (`events.json: …`).

---

### Step 2: Read-back effects and call sites

**Objective:** Define `ledger_boss`, `ledger_final`, `ledger_log` once and call them at the boss intro, final room and run end.
**Confidence:** High.
**Depends on:** Step 1 (reads the counters; compiles without it, but lint is only meaningful with both).
Verify-Projex: Encouraged

**Files:** `ExpeditionFramework/rules.json`, `ExpeditionFramework/combat.json`, `ExpeditionFramework/events.json`, `ExpeditionFramework/kit.json`

**Changes — `rules.json`** (`boss_appears` gains a call; the three effects go directly after it, before the `// What someone who gave up…` comment that opens `spare`):

```diff
     "boss_appears": [
       { "if": { "when": "run.rumor_wrong", "then": [ { "say": { "text": "ne_rumor_wrong", "args": ["role.rumored.name"], "tone": "bad" } } ] } },
-      { "say": { "text": "{role.boss}_intro", "tone": "bad" } }
+      { "say": { "text": "{role.boss}_intro", "tone": "bad" } },
+      { "ledger_boss": {} }
+    ],
+
+    // The night's ledger. run.ledger_mercy, run.ledger_greed, run.ledger_noise and run.ledger_debts are raised by choices
+    // across the pack (sparing or helping, robbing or overfilling the bag, every point of alarm raised, deals struck and
+    // claims against you) and read back only by these three lines. They never feed a roll, a DC or a loot count: a ledger
+    // that steered play would shift the balance table. The first case that holds wins.
+    "ledger_boss": [
+      { "say": { "cases": [
+        { "when": "run.ledger_mercy >= 1 && run.ledger_greed >= 3", "text": "ne_ledger_boss_mixed", "args": ["role.boss.name"] },
+        { "when": "run.ledger_greed >= 3", "text": "ne_ledger_boss_greed", "args": ["role.boss.name"] },
+        { "when": "run.ledger_mercy >= 1", "text": "ne_ledger_boss_mercy", "args": ["role.boss.name"] },
+        { "when": "run.ledger_debts >= 1", "text": "ne_ledger_boss_debts", "args": ["role.boss.name"] },
+        { "when": "run.ledger_noise >= 8 && run.alarm < 8", "text": "ne_ledger_boss_noise", "args": ["role.boss.name"] }
+      ], "tone": "dim" } }
+    ],
+    "ledger_final": [
+      { "say": { "cases": [
+        { "when": "run.ledger_mercy >= 1 && run.ledger_greed >= 3", "text": "ne_ledger_final_mixed" },
+        { "when": "run.ledger_greed >= 3", "text": "ne_ledger_final_greed" },
+        { "when": "run.ledger_mercy >= 1", "text": "ne_ledger_final_mercy" },
+        { "when": "run.ledger_debts >= 1", "text": "ne_ledger_final_debts" },
+        { "when": "run.ledger_noise >= 12", "text": "ne_ledger_final_noise" },
+        { "when": "run.ledger_noise <= 3", "text": "ne_ledger_final_quiet" },
+        { "text": "ne_ledger_final_even" }
+      ], "tone": "dim" } }
+    ],
+    "ledger_log": [
+      { "night_log": { "cases": [
+        { "when": "run.ledger_mercy >= 1 && run.ledger_greed >= 3", "text": "ne_ledger_log_mixed" },
+        { "when": "run.ledger_greed >= 3", "text": "ne_ledger_log_greed" },
+        { "when": "run.ledger_mercy >= 1", "text": "ne_ledger_log_mercy" },
+        { "when": "run.ledger_debts >= 1", "text": "ne_ledger_log_debts" },
+        { "when": "run.ledger_noise >= 12", "text": "ne_ledger_log_noise" },
+        { "when": "run.ledger_noise <= 3 && !run.outcome_knocked_out", "text": "ne_ledger_log_quiet" },
+        { "text": "ne_ledger_log_even" }
+      ], "color": "8c8577" } }
     ],
```

(The original closing `    ],` of `boss_appears` becomes the closing of `ledger_log`; result: `boss_appears` → blank line → comment → three effects → blank line → `// What someone who gave up…`.)

**Changes — `combat.json`** (`kit…on.combat_end`, won branch, `if run.boss_fight`):

```diff
                 { "find_loot": { "count": 3, "tier": "run.loot_tier + 1", "deeper": 0 } },
-                { "find_credits": { "amount": "run.jackpot * (49 + dice(1, 101)) / 100", "deeper": 0 } }
+                { "find_credits": { "amount": "run.jackpot * (49 + dice(1, 101)) / 100", "deeper": 0 } },
+                { "ledger_final": {} }
               ] } },
```

**Changes — `events.json`** (`boss_away.search`):

```diff
             { "say": { "text": "ne_boss_away_searched", "tone": "good" } },
+            { "ledger_final": {} },
             { "set": { "var": "run.cleared", "value": 1 } },
```

**Changes — `kit.json`** (`night.on.run_end`, after the outer `cond` closes):

```diff
                 { "do": [ { "night_log": { "text": "ne_night_returned", "args": [ { "text": "{area}_title" }, "run.kills", "run.credits_found" ], "color": "cc7755" } } ] }
               ] }
             ] }
-          ] }
+          ] },
+          { "ledger_log": {} }
         ]
```

**Rationale:** One definition per read-back place, called from every path into it. Calling `ledger_boss` from inside `boss_appears` covers all three boss entrances (heard, normal, `boss_away.wait`) with one edit. The mood line comes after the jackpot loot/credit lines so it closes the room. `ledger_log` sits outside the outcome `cond` so knocked-out, returned and cleared nights all get a ledger line, after the outcome line. Tone `dim` marks the ledger as an aside; the night-log colour `8c8577` is a muted grey-brown next to the existing red/green/orange.

**Verification:** V1, V2, V4 (call counts), V5.

**If this fails:** revert the four files as in Step 1 (Step 1 hunks must then be reapplied). A lint `must be a text key, {text, args} or {cases}` points at a malformed case object.

---

### Step 3: Localization rows

**Objective:** 19 `ne_ledger_*` keys in both locales.
**Confidence:** High.
**Depends on:** None (lint pairs them with Step 2's keys).
Do-Projex: Encouraged

**Files:** `Localization/en.csv`, `Localization/zh.csv`

**Changes:** append at the end of each file (after `ne_action_weak_point,…`; files end with CRLF, keep CRLF on every new line). Header comment is English in both files, as existing headers are.

`en.csv`:

```csv
# Ledger of the night: boss intro ({0} is the boss), final room mood, closing night-log line
ne_ledger_boss_mixed,You let one go tonight, and took all you could carry from the rest. You bring both in with you. {0} won't care about either.
ne_ledger_boss_greed,Your bag is heavy with tonight's take. It knocks against you with every step toward {0}.
ne_ledger_boss_mercy,You let someone walk away tonight. {0} won't return the favor.
ne_ledger_boss_debts,You've been making deals all night. There's no deal to make with {0}.
ne_ledger_boss_noise,You were loud earlier tonight. It's quiet now, but {0} is already facing the door.
ne_ledger_final_mixed,In the quiet you add the night up: the one you let go, and everything you took on the way.
ne_ledger_final_greed,The bag is already too heavy. You look around the room for more anyway.
ne_ledger_final_mercy,It's quiet. Somewhere out there, someone is better off for running into you tonight.
ne_ledger_final_debts,It's quiet, but you aren't done. You made deals tonight, and deals get collected on.
ne_ledger_final_noise,Your ears are still ringing. Everyone within a block knows someone came through tonight.
ne_ledger_final_quiet,Hardly a sound all night. Outside this room, nobody knows you were here.
ne_ledger_final_even,The room is yours. For a moment, nothing else needs doing.
ne_ledger_log_mixed,You let one go that night, and took all you could carry from the rest.
ne_ledger_log_greed,You took more than you went in for.
ne_ledger_log_mercy,Someone walked away from that night better off for meeting you.
ne_ledger_log_debts,Your name went into someone's book that night.
ne_ledger_log_noise,Half the district heard you that night.
ne_ledger_log_quiet,You came and went without a sound.
ne_ledger_log_even,A night like any other. Nothing left to settle.
```

`zh.csv`:

```csv
# Ledger of the night: boss intro ({0} is the boss), final room mood, closing night-log line
ne_ledger_boss_mixed,今晚你放走了一个，又从其余人身上拿尽了能拿的。这两样你都带了进来，而 {0} 哪样都不在乎。
ne_ledger_boss_greed,包里塞满了今晚的收获。你每朝 {0} 走近一步，它就撞你一下。
ne_ledger_boss_mercy,今晚你放过别人一马。{0} 可不会还你这份人情。
ne_ledger_boss_debts,你一整晚都在跟人做交易。跟 {0} 没有交易可做。
ne_ledger_boss_noise,你早些时候闹出的动静不小。现在虽然安静了，{0} 却早已面朝门口。
ne_ledger_final_mixed,四下安静下来，你把这一晚算了一遍：放走的那一个，还有一路上拿走的所有东西。
ne_ledger_final_greed,包已经沉得过头了，你却还是在房间里四处找更多。
ne_ledger_final_mercy,四下一片寂静。外面某个地方，有人因为今晚遇见你而过得好了一点。
ne_ledger_final_debts,四下安静了，可你的事还没完。今晚你做了交易，而交易总会有人上门来讨。
ne_ledger_final_noise,你的耳朵还在嗡嗡作响。方圆一个街区的人都知道今晚有人闯了进来。
ne_ledger_final_quiet,一整晚几乎没出一点声响。出了这个房间，没人知道你来过。
ne_ledger_final_even,这个房间归你了。这一刻，什么都不用再做。
ne_ledger_log_mixed,那一晚你放走了一个，又从其余人身上拿尽了能拿的。
ne_ledger_log_greed,你拿走的远比你去时想要的多。
ne_ledger_log_mercy,有人从那一晚走了出来，因为遇见你而过得好了一点。
ne_ledger_log_debts,那一晚，你的名字记进了别人的账本。
ne_ledger_log_noise,那一晚，半个街区都听见了你的动静。
ne_ledger_log_quiet,你悄无声息地来，又悄无声息地走。
ne_ledger_log_even,平平常常的一夜，没什么要清算的。
```

**Rationale:** Voice matches the pack: second person, short, dry; boss lines are narration (bosses include animals and machines); night-log lines are past tense like `ne_night_returned`. No numbers in the text (a count reads badly in prose and the counters are not tuned for display). zh uses full-width punctuation and spaces around `{0}` like `ne_boss_heard`.

**Verification:** V1 (lint compares locales: missing/extra keys, `{0}` parity), V6.

**If this fails:** `git -C <work-root> checkout -- Localization/en.csv Localization/zh.csv` and re-append.

---

## Verification Plan

Paths: `<work-root>` = sprint work-root; `<framework>` = ExpeditionFramework repo; `<baseline>` = pre-sprint 4000-run output (all three listed in the sprint's established-facts file). Run ef-sim from `<framework>`. Shell: Git Bash.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C3, C4 · Steps 1–3 | `dotnet run -c Release --project tools/EfSim -- lint "<work-root>" --strict` | prints `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`; exit 0 | malformed JSON/case objects, unknown effect name, missing key in en or zh, `{0}` mismatch |
| V2 | C5 · Steps 1–3 | `dotnet run -c Release --project tools/EfSim -- run "<work-root>" --runs 4000 > <scratch>/ledger-4000.txt 2>&1` (background, several minutes) | last line `ef-sim night_expeditions_reborn: all checks passed`; exit 0 | run-time text missing / too few args, unfilled `{` in a night-log line, never-offered options |
| V2b | C6 | `diff <(grep '^ne_' "<baseline>") <(grep '^ne_' <scratch>/ledger-4000.txt)` | no output (identical). If any row differs, every `cleared`/`knocked out`/`extracted` value must be within ±1.0 of the baseline row, else fail | balance drift from accidental RNG use or a changed rule |
| V3 | C1 | `cd "<work-root>/ExpeditionFramework" && for c in mercy greed noise debts; do printf '%s ' $c; grep -o "\"var\": \"run.ledger_$c\"" *.json \| wc -l; done` | `mercy 5` · `greed 7` · `noise 1` · `debts 7` | a missed or doubled write site (mercy = spare, give, food, feed, hand_back; greed = finish, stranger rob, peddler rob, 3 pulls, search; debts = 6 adds + 1 settle `set`) |
| V4 | C2 | `cd "<work-root>/ExpeditionFramework" && grep -o '"ledger_boss": {}' *.json \| wc -l; grep -o '"ledger_final": {}' *.json \| wc -l; grep -o '"ledger_log": {}' *.json \| wc -l` | `1`, `2`, `1` | missing call site |
| V4b | C2 | `cd "<work-root>/ExpeditionFramework" && awk '/"ledger_boss": \[/,/^    \],?\r?$/' rules.json \| grep -o 'run\.ledger_[a-z]*' \| sort -u \| wc -l` and the same with `ledger_final`, `ledger_log` | `4` each | an effect that never reads one of the counters |
| V5 | C7 | `git -C "<work-root>" diff -U0 -- ExpeditionFramework \| grep '^+' \| grep -v '^+++' \| grep -E 'dice\(\|chance\|variants\|"random"\|"roll"'` | exactly one line: the `combat.json` `find_credits` jackpot line, which only gains a trailing comma | randomness slipped into an added line |
| V5b | C7 | `git -C "<work-root>" diff -U0 -- ExpeditionFramework \| grep -E '^[-+].*"var": "run\.alarm"'` | exactly two lines: `-` the old one-line `alarm` effect and `+      { "set": { "var": "run.alarm", "value": "clamp(run.alarm + arg.n, 0, 10)" } },` (same statement, split onto its own line) | alarm value changed |
| V6 | C3 | `cd "<work-root>/Localization" && grep -c '^ne_ledger_' en.csv; grep -c '^ne_ledger_' zh.csv` | `19`, `19` | missing rows |
| V7 | Constraints | `git -C "<work-root>" diff --stat` | exactly 6 files: `combat.json`, `events.json`, `kit.json`, `rules.json`, `en.csv`, `zh.csv` | edits outside scope (`sim.json`, README, csproj) |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| New lines read in the pack's voice (second person, short, dry; boss lines are narration that fits an animal or machine boss) and zh reads naturally | C3 | Prose quality |
| No build output or scratch left inside the work-root (`git -C <work-root> status --porcelain` shows only the 6 modified files before commit) | Constraints | Covered by V7 + status; listed so the executor removes any ef-sim output written inside the work-root |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 writes | V3 | 6 / 7 / 1 / 7 |
| C2 reads + calls | V4, V4b | 1 / 2 / 1 calls; 4 counters per effect |
| C3 keys | V1, V6 | lint clean, 19 + 19 |
| C4 lint | V1 | 0 / 0 |
| C5 sim | V2 | all checks passed |
| C6 balance | V2b | identical (≤ ±1) |
| C7 no RNG / alarm change | V5, V5b | only the comma-changed jackpot line; only the moved `run.alarm` set |

---

## Rollback Plan

1. `git -C <work-root> checkout -- ExpeditionFramework/rules.json ExpeditionFramework/events.json ExpeditionFramework/combat.json ExpeditionFramework/kit.json Localization/en.csv Localization/zh.csv` (before commit).
2. After commit: `git -C <work-root> revert <sha>` on the sprint branch (no amend: blocked by the user's git safety hook).

---

## Notes

### Judgment calls (objective left these open)

- **"Letting a fleeing enemy go" has no player choice.** Enemy `flee` intent and morale breaks happen without a player option, so they don't count. Mercy instead also counts `standoff.feed` (feeding animals instead of fighting) and `standoff.hand_back` (returning what a claimant came for), next to spare and helping the stranger.
- **"Debts" has no literal mechanic.** The peddler cart has no credit, and haggling can't leave you owing. Debts = deals struck on someone else's terms and claims against you: bribe paid, smokes offered in a standoff, peddler food swap, peddler smokes favour, a completed peddler trade, a claimant showing up (locker owner, slots watcher). Handing goods back settles one.
- **Greed from looting = searching with a heavy bag** (`val.heavy_bag`, `run.found_items >= 6`), not every search; with every search counted, greed would top every careful night. Paid slot pulls count; the free lottery-ticket pull does not. Robbing the stranger counts too.
- **Noise counts points, not events,** uncapped and without decay, so it records the whole night while `run.alarm` keeps its clamp and decay.
- **Counters only rise** (except a hand-back settling one debt). The idea doc's "−1 mercy on finish/rob" is not used; mixed nights get their own `mixed` line instead.
- **No numbers in the lines,** and no per-area variants (the idea doc's "3–4 variants per area" would need `variants`, which rolls the random stream and would shift the balance table).

### Planning evidence

- Planning probe (scratch copy, outside the repo): counter distributions quoted in Context § Counter design.
- Planning lint of the full edit set on a scratch copy: `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`.
- Planning `run --runs 4000` of the full edit set: `ef-sim night_expeditions_reborn: all checks passed`, exit 0; all 23 `^ne_` rows **identical** to the baseline (`diff` empty).
- Planning dry run of V3/V4/V4b/V5/V5b on the scratch copy: mercy 5 · greed 7 · noise 1 · debts 7; calls 1/2/1; 4 counters per effect; V5 one line (jackpot comma); V5b the two expected lines.

### Risks

- Bots rarely spare or deal, so the sim seldom renders mercy, debts or mixed lines: their run-time rendering is covered only by lint's static key/arg checks. Mitigation: none of those lines takes args other than `role.boss.name`, which the existing boss intro already renders.
- `ledger_boss` in the heard branch prints before `ne_boss_heard` (boss intro → ledger → "They heard you coming"). The noise case is suppressed there, so the two never say the same thing.

### Split Verdict

No split — single scope (NER pack data), 3 steps, within size budget.

### Open Questions

- [ ] (none)
