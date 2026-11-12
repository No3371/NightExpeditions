# Night Ledger: carried totals and the boss's "again" lines

> **Status:** Complete
> **Author:** Claude Opus 5.5 (plan step, sprint iteration 2)
> **Parent:** 2611122249-night-ledger-sprint.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 2
> **Source:** Direct request (sprint derive objective, iteration 2)
> **Related Projex:** 2611122249-night-ledger-sprint.md | 2611122306-night-ledger-counters-plan.md (iteration 1, counters) | 2611122319-night-ledger-counters-audit.md | 2611122334-night-ledger-audit-fixes-audit.md
> Partial Execution: all steps (1-5) completed via 2611122354-night-ledger-totals-patch.md
> **Worktree:** No — executes in the sprint work-root on branch `projex/sprint/2611122249-night-ledger`; no worktree of its own.

---

## Summary

`run_end` adds each night's four `run.ledger_*` counters into own-pack `memory.ledger_*` totals, on every ending. `ledger_boss` gains four "again" cases that read those totals (en + zh text). `sim.json` gets two memory rows appended after the existing 23: a carry row from empty totals and a high-start row. NER `README.md` gets a "Ledger of the Night" section covering the per-run counters and the carried totals. Text and memory only: no roll, DC, loot count or alarm value changes.

**Scope:** NER pack only: `ExpeditionFramework/{kit,rules}.json`, `Localization/{en,zh}.csv`, `sim.json`, `README.md`.
**Estimated Changes:** 6 files; ~12 JSON lines, 5 CSV lines per locale, 6 `sim.json` lines, ~30 README lines.

**Pre-validated.** Steps 1–4 were applied to a scratch copy of the pack during planning (same hunks, byte for byte): lint 0/0, `run --runs 4000` all checks passed, first 23 `^ne_` rows identical to the baseline. See Notes § Planning evidence. The executor repeats the gates against the work-root.

---

## Objective

### Problem / Gap / Need

Sprint goal piece (2): the ledger forgets everything when the night ends. No `memory.*` use exists in NER, boss lines never read history, and `sim.json` has no memory rows. Piece (4) README: no ledger section exists.

### Success Criteria

- [ ] C1 — `kit.json` `night.on.run_end` adds all four `run.ledger_*` into `memory.ledger_*` on every outcome (4 `add`s, outside the outcome `cond`, after `ledger_log`); no other `memory.` write in the pack.
- [ ] C2 — `rules.json` `ledger_boss` has 4 "again" cases (`ne_ledger_boss_{greed,mercy,debts,noise}_again`), each directly above the per-run case it upgrades, each reading its `memory.ledger_*` total.
- [ ] C3 — 4 new keys in both `en.csv` and `zh.csv` (24 `ne_ledger_*` keys per locale), Chinese written.
- [ ] C4 — `sim.json` has 25 rows; rows 24–25 are the new memory rows, rows 1–23 byte-identical.
- [ ] C5 — `ef-sim lint <work-root> --strict` → `0 error(s), 0 warning(s)`, exit 0.
- [ ] C6 — `ef-sim run <work-root> --runs 4000` → `all checks passed` (includes the memory expects), exit 0.
- [ ] C7 — The first 23 `^ne_` rows of the run output within ±1 point of the baseline (expected: identical).
- [ ] C8 — README has a `## Ledger of the Night` section (counters, read-back places, carried totals), a Testing note on the memory rows, and a Differences bullet.
- [ ] C9 — No added line in `ExpeditionFramework/` introduces randomness (`dice(`, `chance`, `variants`, `"random"`, `"roll"`).

### Out of Scope

- The rival (piece 3) and its README part.
- Totals read by `ledger_final` or `ledger_log` (objective names boss lines only), a "mixed again" case, multi-tier totals.
- Any change to the existing 23 `sim.json` rows, bots, `expect.offered`, combat/loot/alarm numbers.
- Framework repo: read-only.

---

## Context

### Current State

- `kit.json` `night.on.run_end` = outcome `cond` (KO: `lose_found`, wound, `ne_night_knocked_out`, `lose_items` · else: minor wound check, `ne_night_cleared` | `ne_night_returned`), then `{ "ledger_log": {} }` as the last element.
- `rules.json` `ledger_boss` = one `say` with 5 `cases` (mixed, greed ≥ 3, mercy ≥ 1, debts ≥ 1, noise ≥ 8 && alarm < 8), tone `dim`, no fallback (a night matching none adds nothing). Called once, from `boss_appears` (all three boss entrances). It runs during the night, before `run_end`.
- Counter write sites (current, after the iteration-1 audit fixes): mercy = `surrender.spare`, `stranger.give`, `stranger.food`, `standoff.feed`, `standoff.hand_back` · greed = `surrender.finish`, `stranger.rob`, `peddler.rob`, `slots.pull10/25/50`, `search` adds `val.heavy_bag` (`run.found_items >= 6`) · noise = `effects.alarm` adds `max(0, arg.n)` · debts = `standoff.bribe`, `standoff.smokes`, `claimant`; `standoff.hand_back` settles one (`max(0, debts - 1)`). Peddler food/smokes/trade no longer add debts.
- Framework memory (README § Memory across nights): `memory.NAME` int, own pack, write goes into the save at once and lasts however the run ends; unwritten reads 0; lint `--strict` fails on a name read but never written. ef-sim (§ ef-sim run › Memory): memory starts empty per run unless a row has `memory`; `start` (names without `memory.`), `carry`, `expect` (`int` exact | `{min,max}`); without `carry` every run starts from `start` and `expect` checks the last run alone; `--runs` changes a carried row's run count, so use `min`/`max`.
- `sim.json`: 23 rows, every one with an explicit `seed`; `expect` block after `runs`. Rows keep their own random stream, so appended rows cannot shift existing rows. Files are CRLF in the working tree.

### Key Files

| File | Role | Change Summary |
|------|------|----------------|
| `ExpeditionFramework/kit.json` | Night kit (`run_end`) | 4 `memory.ledger_*` adds + comment after `ledger_log` |
| `ExpeditionFramework/rules.json` | Shared effects | Comment lines on totals; 4 "again" cases in `ledger_boss` |
| `Localization/en.csv` | English text | Header + 4 keys appended |
| `Localization/zh.csv` | Chinese text | Header + 4 keys appended |
| `sim.json` | ef-sim matrix | 2 memory rows appended after row 23 |
| `README.md` | Pack docs | New section, Testing note, Differences bullet |

### Totals design (decided; do not re-derive)

| Decision | Choice | Why |
|---|---|---|
| Where | `run_end`, after `{ "ledger_log": {} }`, outside the outcome `cond` | One place covers every ending; `ledger_log` keeps reading tonight-only counters |
| Knocked-out nights | **Count**, all four counters | The acts happened; the haul being lost is about loot, not conduct. Skipping would erase the worst nights from the record. `ledger_log` already gives KO nights their own line |
| What the boss reads | `memory.ledger_*` alone = **earlier nights only** (memory is written at `run_end`, after the boss) | "Again" lines claim history, so tonight's count must not satisfy the history clause by itself |
| Ranking | Each "again" case **directly above** the per-run case it upgrades: mixed › greed_again › greed › mercy_again › mercy › debts_again › debts › noise_again › noise | An "again" case needs its per-run case to hold, so it only ever upgrades tonight's own line. Ranking all "again" cases first would let one old total (e.g. noise, which every veteran has) drown out what tonight was about. Mixed stays top and has no "again" form |
| Thresholds | History = twice the per-run threshold: mercy `memory ≥ 2`, debts `memory ≥ 2`, greed `memory ≥ 6`, noise `memory ≥ 24` (two loud nights at the night-log noise threshold 12) | Mercy: two earlier merciful acts + one tonight = the third, so "not the first time, or the second" fires on the third act at the earliest and stays true after. Same shape for the others |
| Text | Narration, no numbers, true at any count above the threshold | Bosses include animals and machines; a line that keeps firing on the 10th night must not say "third" |

`ledger_boss` after the change (first holding case wins):

| # | Key | `when` |
|---|---|---|
| 1 | `ne_ledger_boss_mixed` | `run.ledger_mercy >= 1 && run.ledger_greed >= 3` |
| 2 | `ne_ledger_boss_greed_again` | `run.ledger_greed >= 3 && memory.ledger_greed >= 6` |
| 3 | `ne_ledger_boss_greed` | `run.ledger_greed >= 3` |
| 4 | `ne_ledger_boss_mercy_again` | `run.ledger_mercy >= 1 && memory.ledger_mercy >= 2` |
| 5 | `ne_ledger_boss_mercy` | `run.ledger_mercy >= 1` |
| 6 | `ne_ledger_boss_debts_again` | `run.ledger_debts >= 1 && memory.ledger_debts >= 2` |
| 7 | `ne_ledger_boss_debts` | `run.ledger_debts >= 1` |
| 8 | `ne_ledger_boss_noise_again` | `run.ledger_noise >= 8 && run.alarm < 8 && memory.ledger_noise >= 24` |
| 9 | `ne_ledger_boss_noise` | `run.ledger_noise >= 8 && run.alarm < 8` |

`sim.json` memory rows (appended after row 23 `ne_sump smg-nomed greedy`):

| Row | Setup | Expect | Proves |
|---|---|---|---|
| 24 | `ne_sump`, kits `random0..2`, bot `random`, seed 2001, `carry: true`, empty start | mercy ≥ 5, greed ≥ 5, noise ≥ 500, debts ≥ 5 | totals build from zero across nights and cross every history threshold (noise 500 is far above any single night); a missing `add` fails. Mercy, debts and noise "again" lines fire in it (greed rarely reaches 3 for random bots) |
| 25 | `ne_annex`, kit `smg-5med`, bot `greedy`, seed 2002, no carry, start mercy 10 · greed 30 · noise 120 · debts 10 (5× each threshold) | each ≥ its start | every night is a veteran night, so each "again" case fires whenever its per-run case would; all four fire in it (runtime text/arg checks run on them); a `set` instead of `add`, or a reset, fails |

Mins hold at ≥ ~150 runs per row (probe: row 24 at 300 runs reached mercy 17, greed 19, noise 1720, debts 67), so `--runs 2000` (default) and `4000` (gate) both pass. Bots can't read `memory.` (framework README § Bots), so neither row's bot behaves differently from a non-memory row.

### Dependencies

- **Requires:** sprint branch at `3c9aa2a` or later (iteration-1 counters and audit fixes). Framework `main` @ `0c9360b` or later (memory, ef-sim memory rows; planning ran at `7937dc9` plus uncommitted edits, see A3) — unchanged by this plan.
- **Blocks:** sprint piece 3 (rival reuses this `memory.*` + `sim.json` memory-row pattern).

### Constraints

- No RNG consumption added in pack data: no `dice(`, `chance`, `variants`, `random`, `roll`. Existing 23 rows must come out identical.
- No bot-visible change: no new interaction ids, no `when` on interactions changed.
- Files are CRLF in the working tree (`core.autocrlf=true`). The Edit tool preserves CRLF; do not rewrite whole files with an LF-normalising tool.
- `en.csv` and `README.md` are pure ASCII: straight quotes and apostrophes only. CSV = `key,text`, split on the first comma.
- Do not build NER's csproj. Do not edit the framework. JSON comments follow source hygiene (no projex names/IDs).
- New `sim.json` rows go **after** the existing rows; never reorder or edit rows 1–23.

### Assumptions

- A1 — `memory.NAME` reads/writes compile inside a `cases` `when` and an `add` `var` in this pack (verified in planning lint; V1 re-checks).
- A2 — `run_end` runs on every outcome, KO included, and its effects after the `cond` run (existing `ledger_log` precedent; row 24's mins re-check).
- A3 — The framework working tree (`ExpeditionFramework`) currently has uncommitted, unrelated edits (a `reputation` effect / `game.rep.*`). Planning gates ran against that same tree and passed. If a gate fails with a framework build error or a problem unrelated to `ledger`/`memory`, stop and report it; do not touch the framework.

### Impact Analysis

- **Direct:** the 6 files above.
- **Adjacent:** every boss intro on a night with history now picks an "again" line where its per-run line would have played. Existing non-memory sim rows always read memory 0, so their output is unchanged.
- **Downstream:** in-game saves gain four `memory.ledger_*` ints under the framework's mod data. Piece 3 follows the same pattern.

---

## Implementation

### Overview

Five steps: memory writes → boss cases → text → sim rows → README. Then gates. Diff blocks are exact (context lines unchanged, `+` added, `-`/`+` pairs replace a line). Apply with the Edit tool one hunk at a time, matching the context text exactly; indentation is spaces as shown.

### Step 1: Carry the night into memory [PATCHED]

**Objective:** `run_end` adds the four counters into `memory.ledger_*` on every ending.
**Confidence:** High.
**Depends on:** None.
Do-Projex: Encouraged

**Files:** `ExpeditionFramework/kit.json`

**Changes** (`night.on.run_end`, end of the list; the `] },` line closes the outcome `cond`):

```diff
               ] }
             ] }
           ] },
-          { "ledger_log": {} }
+          { "ledger_log": {} },
+          // The night's ledger adds into the carried totals on every ending. A knocked-out night counts too: the sparing,
+          // the robbing and the noise still happened even though the haul didn't come home, and skipping those nights
+          // would wipe the worst ones from the record.
+          { "add": { "var": "memory.ledger_mercy", "value": "run.ledger_mercy" } },
+          { "add": { "var": "memory.ledger_greed", "value": "run.ledger_greed" } },
+          { "add": { "var": "memory.ledger_noise", "value": "run.ledger_noise" } },
+          { "add": { "var": "memory.ledger_debts", "value": "run.ledger_debts" } }
         ]
       }
     }
```

**Rationale:** After `ledger_log` so the night log keeps reading tonight's counters only; outside the outcome `cond` so every ending counts (Totals design § Knocked-out nights). `add` with an expression value mirrors `alarm`'s `add` of `max(0, arg.n)`.

**Verification:** V1, V2, V3.

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/kit.json`. Lint `memory.ledger_X is read but never written` after Step 2 means a typo in one of these four names.

---

### Step 2: "Again" cases in `ledger_boss` [PATCHED]

**Objective:** Four history-reading cases, each directly above the per-run case it upgrades; comment explains the totals.
**Confidence:** High.
**Depends on:** Step 1 (lint `--strict` fails on memory read but never written without it).
Verify-Projex: Encouraged

**Files:** `ExpeditionFramework/rules.json`

**Changes** (the comment block above `"ledger_boss": [`, then `ledger_boss`'s `cases`):

```diff
     // The night's ledger. run.ledger_mercy, run.ledger_greed, run.ledger_noise and run.ledger_debts are raised by choices
     // across the pack (sparing or helping, robbing or overfilling the bag, every point of alarm raised, deals struck and
     // claims against you) and read back only by these three lines. They never feed a roll, a DC or a loot count: a ledger
     // that steered play would shift the balance table. The first case that holds wins.
+    // run_end (kit.json) adds each night's counters into memory.ledger_mercy, _greed, _noise and _debts, so during a
+    // night those totals hold the earlier nights only. ledger_boss reads them: an "again" case sits just above the
+    // tonight case it upgrades and needs that case plus earlier nights worth two of its threshold (mercy and debts 2,
+    // greed 6, noise 24, two loud nights). Ranking it first instead would let one old counter drown out what tonight
+    // was about.
     "ledger_boss": [
       { "say": { "cases": [
         { "when": "run.ledger_mercy >= 1 && run.ledger_greed >= 3", "text": "ne_ledger_boss_mixed", "args": ["role.boss.name"] },
+        { "when": "run.ledger_greed >= 3 && memory.ledger_greed >= 6", "text": "ne_ledger_boss_greed_again", "args": ["role.boss.name"] },
         { "when": "run.ledger_greed >= 3", "text": "ne_ledger_boss_greed", "args": ["role.boss.name"] },
+        { "when": "run.ledger_mercy >= 1 && memory.ledger_mercy >= 2", "text": "ne_ledger_boss_mercy_again", "args": ["role.boss.name"] },
         { "when": "run.ledger_mercy >= 1", "text": "ne_ledger_boss_mercy", "args": ["role.boss.name"] },
+        { "when": "run.ledger_debts >= 1 && memory.ledger_debts >= 2", "text": "ne_ledger_boss_debts_again", "args": ["role.boss.name"] },
         { "when": "run.ledger_debts >= 1", "text": "ne_ledger_boss_debts", "args": ["role.boss.name"] },
+        { "when": "run.ledger_noise >= 8 && run.alarm < 8 && memory.ledger_noise >= 24", "text": "ne_ledger_boss_noise_again", "args": ["role.boss.name"] },
         { "when": "run.ledger_noise >= 8 && run.alarm < 8", "text": "ne_ledger_boss_noise", "args": ["role.boss.name"] }
       ], "tone": "dim" } }
     ],
```

Apply as four single-line insertions (each new line goes immediately **before** the existing per-run line named in its key) plus the comment insertion after the line ending `The first case that holds wins.` `ledger_final` and `ledger_log` have lines with the same `when` text but different keys (`ne_ledger_final_*`, `ne_ledger_log_*`): anchor every insertion on the full existing line including its `ne_ledger_boss_*` key, which is unique.

**Rationale:** Totals design table. The "again" `when` repeats its per-run condition in full so the case can never fire on a night whose own line would be a different counter's.

**Verification:** V1, V4.

**If this fails:** `git -C <work-root> checkout -- ExpeditionFramework/rules.json`. A lint `unknown text key ne_ledger_boss_*_again` before Step 3 is expected; run lint after Step 3.

---

### Step 3: Localization rows [PATCHED]

**Objective:** 4 new keys, en + zh.
**Confidence:** High.
**Depends on:** None (lint pairs them with Step 2).
Do-Projex: Encouraged

**Files:** `Localization/en.csv`, `Localization/zh.csv`

**Changes:** append at the end of each file, after the current last line `ne_ledger_log_down,…` (files end with CRLF; keep CRLF on every new line). Header comment is English in both files, as existing headers are.

`en.csv`:

```csv
# Ledger totals across nights: boss intro ({0} is the boss) when earlier nights add up
ne_ledger_boss_greed_again,Night after night you reach for more than you need, and tonight was no different. {0} is all that's left to take.
ne_ledger_boss_mercy_again,This isn't the first time you've let someone walk away, or the second. None of it counts for anything with {0}.
ne_ledger_boss_debts_again,You've made deals on other nights too, and not all of them are settled. None of them buy you anything with {0}.
ne_ledger_boss_noise_again,You were loud earlier tonight, as on nights before. This place has learned the sound of you, and {0} is already facing the door.
```

`zh.csv`:

```csv
# Ledger totals across nights: boss intro ({0} is the boss) when earlier nights add up
ne_ledger_boss_greed_again,一夜又一夜，你总是拿得比需要的多，今晚也不例外。现在只剩 {0} 还没拿下。
ne_ledger_boss_mercy_again,这已经不是你第一次、也不是第二次放人走了。可这些在 {0} 面前一文不值。
ne_ledger_boss_debts_again,别的夜里你也做过交易，有些到现在还没了结。在 {0} 面前，它们一样都换不来什么。
ne_ledger_boss_noise_again,你今晚早些时候又闹出了动静，就像之前那些夜晚一样。这地方已经记住了你的声音，{0} 也早已面朝门口。
```

**Rationale:** Each "again" line keeps its per-run sibling's ending where that ending works (noise: "already facing the door") and adds the history. Mercy's "not the first time, or the second" reads right at the third act and stays true later; no line names a count. Narration only (animal and machine bosses). zh: full-width punctuation, spaces around `{0}` as in the existing ledger lines.

**Verification:** V1 (lint compares locales and `{0}`), V5.

**If this fails:** `git -C <work-root> checkout -- Localization/en.csv Localization/zh.csv` and re-append.

---

### Step 4: `sim.json` memory rows [PATCHED]

**Objective:** Carry row and high-start row after the existing 23 rows.
**Confidence:** High.
**Depends on:** Steps 1–3 (rows' expects need the writes; gate needs lint-clean text).
Verify-Projex: Encouraged

**Files:** `sim.json`

**Changes** (end of `runs`):

```diff
     { "area": "ne_annex", "kit": "knife", "bot": "greedy", "runs": 2000, "seed": 1029 },
-    { "area": "ne_sump", "kit": "smg-nomed", "bot": "greedy", "runs": 2000, "seed": 998 }
+    { "area": "ne_sump", "kit": "smg-nomed", "bot": "greedy", "runs": 2000, "seed": 998 },
+    { "area": "ne_sump", "kit": ["random0", "random1", "random2"], "bot": "random", "runs": 2000, "seed": 2001,
+      "memory": { "carry": true,
+                  "expect": { "ledger_mercy": { "min": 5 }, "ledger_greed": { "min": 5 }, "ledger_noise": { "min": 500 }, "ledger_debts": { "min": 5 } } } },
+    { "area": "ne_annex", "kit": "smg-5med", "bot": "greedy", "runs": 2000, "seed": 2002,
+      "memory": { "start": { "ledger_mercy": 10, "ledger_greed": 30, "ledger_noise": 120, "ledger_debts": 10 },
+                  "expect": { "ledger_mercy": { "min": 10 }, "ledger_greed": { "min": 30 }, "ledger_noise": { "min": 120 }, "ledger_debts": { "min": 10 } } } }
   ],
   "expect": {
```

**Rationale:** Totals design § sim rows. Explicit seeds (2001, 2002) like every existing row; appended so rows 1–23 keep index and seed. `min` only (framework README: `--runs` changes a carried row's run count). Row 25 without `carry` makes every run a veteran night, so the "again" cases are exercised on every boss intro whose per-run case holds.

**Verification:** V2, V2b, V6.

**If this fails:** `git -C <work-root> checkout -- sim.json`. A `FAIL runs[23]: memory.ledger_X should be at least N, got M` means Step 1's add is missing or misnamed (row index is 0-based: `runs[23]` = row 24).

---

### Step 5: README section [PATCHED]

**Objective:** Document the per-run ledger and the carried totals.
**Confidence:** High.
**Depends on:** Steps 1–4 (describes them).
Do-Projex: Encouraged

**Files:** `README.md`

**Changes:**

(a) Insert a new section between the `## Files` table and `## Testing` (after the line `` | `areas.json` | Rooms, encounters, the shared area template, and the Sump, Annex and Foundry | `` and its following blank line, before `## Testing`):

```markdown
## Ledger of the Night

Each night keeps four counts of how you played it. They only choose which lines you read: no roll, DC, loot count or
alarm value reads them, so they leave the balance table below as it was.

| Count | Goes up when you |
|---|---|
| Mercy (`run.ledger_mercy`) | spare someone who surrendered, give the stranger something or share food with them, feed animals in a standoff, or hand back what someone came to claim |
| Greed (`run.ledger_greed`) | finish someone who surrendered, rob the stranger or the peddler, pay for a slot pull (the free ticket doesn't count), or search on with six or more finds already in the bag |
| Noise (`run.ledger_noise`) | raise the alarm, by every point raised. It never goes down, even when the alarm does |
| Debts (`run.ledger_debts`) | pay a bribe or offer smokes in a standoff, or have someone come for what you took. Handing it back settles one |

Three places read the night back, each taking the first case that holds:

- **Boss intro:** one line after the boss's own. Mercy and 3 or more greed together, then greed (3 or more), mercy,
  debts, and noise (8 or more, unless the boss already heard you coming). A night with none of these adds no line.
- **Final room:** when the boss is beaten, or when you search the room the boss left. The same order, with noise at 12
  or more, then a quiet night (noise 3 or less), then an even one.
- **Night log:** a line after the night's own. A knocked-out night always gets its own; otherwise the same order as the
  final room.

### Across nights

At the end of every night, knocked-out nights included, the four counts add into totals kept in your save
(`memory.ledger_mercy`, `memory.ledger_greed`, `memory.ledger_noise`, `memory.ledger_debts`). They only grow, and a new
game starts from none. The boss intro reads them: when tonight's greed, mercy, debts or noise line would play and earlier
nights already add up to twice that line's threshold (greed 6, mercy 2, debts 2, noise 24), the boss intro gives an
"again" line in its place, such as "This isn't the first time you've let someone walk away, or the second." Your third
act of mercy is the earliest it can come. Mixed nights keep their own line.
```

(b) In `## Testing`, after the paragraph ending `` it's usually 0 to 15%. `` add a paragraph (blank line before and after):

```markdown
The last two rows of `sim.json` keep memory between runs. The first plays its nights in a row from empty ledger totals
and checks that they grow; the second starts every night with high totals, so the boss's "again" lines come up.
```

(c) In `## Differences from the original`, append as the last bullet (after the Gunsmith loot bullet that ends `` Without Gunsmith these entries never roll. ``):

```markdown
- The Ledger of the Night is new. It only adds lines; nothing that decides a fight, a search or loot reads it.
```

**Rationale:** Sprint piece (4), ledger part. Counter sources match the current write sites (Context § Current State); thresholds match `rules.json`. The rival part comes with piece 3.

**Verification:** V7, V8; judgment check on prose.

**If this fails:** `git -C <work-root> checkout -- README.md`.

---

## Verification Plan

Paths: `<work-root>` = sprint work-root; `<framework>` = ExpeditionFramework repo; `<baseline>` = pre-sprint 4000-run output; `<scratch>` = a folder outside the work-root (all from the sprint's established-facts file). Run ef-sim from `<framework>`. Shell: Git Bash.

### Deterministic Suite

| ID | Covers | Command | Expected | Catches |
|----|--------|---------|----------|---------|
| V1 | C3, C5 · Steps 1–3 | `dotnet run -c Release --project tools/EfSim -- lint "<work-root>" --strict` | `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`; exit 0 | malformed case, missing key in en or zh, `{0}` mismatch, memory read but never written |
| V2 | C6 · Steps 1–4 | `dotnet run -c Release --project tools/EfSim -- run "<work-root>" --runs 4000 > <scratch>/totals-4000.txt 2>&1` (background, several minutes) | last line `ef-sim night_expeditions_reborn: all checks passed`; exit 0; no line containing `memory.` | memory expect not met, runtime text/arg errors in "again" lines |
| V2b | C7 | `diff <(grep '^ne_' "<baseline>") <(grep '^ne_' <scratch>/totals-4000.txt \| head -23)` | no output. If any row differs, each `cleared`/`knocked out`/`extracted` value within ±1.0 of the baseline row, else fail | balance drift |
| V2c | C4 | `grep -c '^ne_' <scratch>/totals-4000.txt` | `25` | a new row missing from the table |
| V3 | C1 | `cd "<work-root>/ExpeditionFramework" && grep -o '"var": "memory\.[a-z_]*"' *.json` | exactly 4 lines, all `kit.json`: `memory.ledger_mercy`, `_greed`, `_noise`, `_debts` | missing/extra memory write, write outside `run_end` |
| V4 | C2 | `cd "<work-root>/ExpeditionFramework" && awk '/"ledger_boss": \[/,/^    \],?\r?$/' rules.json \| grep -o 'memory\.ledger_[a-z]*' \| sort -u \| wc -l; awk '/"ledger_boss": \[/,/^    \],?\r?$/' rules.json \| grep -c '_again"'; grep -c 'memory\.' <(awk '/"ledger_final": \[/,/^    \],?\r?$/' rules.json; awk '/"ledger_log": \[/,/^    \],?\r?$/' rules.json)` | `4`, `4`, `0` | a case not reading its total, a missing case, totals leaking into final/log |
| V4b | C2 ranking | `cd "<work-root>/ExpeditionFramework" && awk '/"ledger_boss": \[/,/^    \],?\r?$/' rules.json \| grep -o 'ne_ledger_boss_[a-z_]*' \| tr '\n' ' '` | `ne_ledger_boss_mixed ne_ledger_boss_greed_again ne_ledger_boss_greed ne_ledger_boss_mercy_again ne_ledger_boss_mercy ne_ledger_boss_debts_again ne_ledger_boss_debts ne_ledger_boss_noise_again ne_ledger_boss_noise ` | wrong order (an "again" case below its per-run case never fires) |
| V5 | C3 | `cd "<work-root>/Localization" && grep -c '^ne_ledger_' en.csv; grep -c '^ne_ledger_' zh.csv; grep -c '^ne_ledger_boss_[a-z]*_again,' en.csv; grep -c '^ne_ledger_boss_[a-z]*_again,' zh.csv; LC_ALL=C grep -c $'[^\t\r -~]' en.csv` | `24`, `24`, `4`, `4`, `0` (`grep -c` exits 1 on a 0 count; that is the pass) | missing rows, non-ASCII in en |
| V6 | C4 | `git -C "<work-root>" diff -U0 -- sim.json \| grep '^[-+] '` | exactly one `-` line (the old last row) and seven `+` lines: that row with a trailing comma, then the 6 new lines | edits to rows 1–23, rows inserted elsewhere |
| V7 | C8 | `cd "<work-root>" && grep -c '^## Ledger of the Night' README.md; grep -c '^### Across nights' README.md; grep -c 'memory\.ledger_' README.md; grep -c 'The Ledger of the Night is new' README.md` | `1`, `1`, `≥1`, `1` | missing section/bullet |
| V8 | C8 | `LC_ALL=C grep -n $'[^\t\r -~]' "<work-root>/README.md"` | no output | non-ASCII in README |
| V9 | C9 | `git -C "<work-root>" diff -U0 -- ExpeditionFramework \| grep '^+' \| grep -v '^+++' \| grep -E 'dice\(\|chance\|variants\|"random"\|"roll"'` | no output | randomness slipped in |
| V10 | Constraints | `git -C "<work-root>" diff --stat` | exactly 6 files: `ExpeditionFramework/kit.json`, `ExpeditionFramework/rules.json`, `Localization/en.csv`, `Localization/zh.csv`, `sim.json`, `README.md` | edits outside scope |

### Judgment Checks

| Check | Covers | Why not deterministic |
|-------|--------|-----------------------|
| "Again" lines read in the pack's voice, fit animal/machine bosses, stay true at any count above the threshold; zh reads naturally | C3 | Prose quality |
| README section is accurate to the code (counter sources, thresholds, KO counting) and reads plainly | C8 | Prose vs code reading |
| `git -C <work-root> status --porcelain` shows only the 6 files before commit; no ef-sim output inside the work-root | Constraints | Covered by V10 + status; listed so the executor writes run output to `<scratch>` only |

### Acceptance Criteria Validation

| Criterion | Check IDs | Expected Result |
|-----------|-----------|-----------------|
| C1 writes | V3, V2 (row 24 mins) | 4 writes in `kit.json`; mins met |
| C2 cases | V4, V4b | 4 / 4 / 0; order as listed |
| C3 keys | V1, V5 | lint clean; 24 / 24 / 4 / 4 / 0 |
| C4 sim rows | V6, V2c | 1 `-`, 7 `+`; 25 table rows |
| C5 lint | V1 | 0 / 0 |
| C6 sim | V2 | all checks passed |
| C7 balance | V2b | identical (≤ ±1) |
| C8 README | V7, V8, judgment | present, ASCII, accurate |
| C9 no RNG | V9 | no output |

---

## Rollback Plan

1. Before commit: `git -C <work-root> checkout -- ExpeditionFramework/kit.json ExpeditionFramework/rules.json Localization/en.csv Localization/zh.csv sim.json README.md`.
2. After commit: `git -C <work-root> revert <sha>` on the sprint branch (no amend: blocked by the user's git safety hook).

---

## Notes

### Judgment calls (objective left these open)

- **Knocked-out nights count**, all four counters. Rejected: skipping KO nights (erases the worst nights; greed would vanish exactly when a greedy push went wrong) and counting KO nights without greed (splits one rule into two for little gain). The haul loss is already told by `ne_night_kit_lost` and `ne_ledger_log_down`.
- **Ranking: each "again" case directly above its per-run case.** Rejected: all "again" cases first (a veteran's noise total, which almost every player builds, would override tonight's mercy or greed line). Mixed keeps the top and has no "again" form, so a merciful-and-greedy night still says so.
- **History = earlier nights only** (`memory.*` without adding tonight's `run.*`). "Again" lines claim the past, so three spares in one first night must not trigger them.
- **Thresholds = twice the per-run threshold** (mercy 2, debts 2, greed 6, noise 24). Mercy: the third merciful act, with at least two before tonight, is the first that can show "not the first time, or the second". Lines never name a number, so they stay true on the tenth night.
- **One "again" tier per counter, boss intro only.** `ledger_final` / `ledger_log` keep tonight-only lines (objective names boss lines). A higher "reputation" tier was left out (YAGNI; the rival will carry the cross-night character work).
- **Probe trade-off:** in long play, "again" lines almost fully replace their per-run siblings at the boss (planning probe: `ne_annex smg-5med greedy`, 2000 carried nights from empty → greed_again 388 vs greed 2). That is the intent (history upgrades the line) and costs no variety in the final room or log.

### Planning evidence

- Scratch copy of the pack outside the repo; Steps 1–4 applied with the exact hunks above (README not part of any gate).
- Totals probe (Step 1 only, 6 carried rows × 300 runs, exact `-1` expects to print the totals): per night, random bots mercy 0.04–0.06, greed 0.06–0.2, noise 4.4–5.7, debts 0.08–0.22; careful/greedy `ne_annex smg-5med` greed ~1.75, noise 12–13, mercy ~0.05, debts ~0.02.
- Reach probe (Steps 1–4 plus a scratch-only `cond` after the `say`, mirroring the case order, that counted each winning case into `memory.probe_*`; 2000 nights per row, row 25 switched to `carry` only to count across runs — its start already clears every history threshold, so which case wins is the same as without carry). Row 24 (`ne_sump` random, seed 2001, from empty): mixed 2 · greed_again 0 · greed 0 · mercy_again 197 · mercy 5 · debts_again 725 · debts 5 · noise_again 17 · noise 0. Row 25 (`ne_annex smg-5med greedy`, seed 2002, high start): mixed 28 · greed_again 458 · mercy_again 51 · debts_again 20 · noise_again 16 · every per-run case 0. So row 25 fires all four "again" cases; row 24 crosses the thresholds from zero and fires three (random bots rarely reach greed 3). The probe `cond` is not part of the plan.
- Final scratch gates (exact Steps 1–4): `lint night_expeditions_reborn: 0 error(s), 0 warning(s)`; `run --runs 4000` → `ef-sim night_expeditions_reborn: all checks passed` (packing 6/0, loot 2/0), 25 `^ne_` rows, first 23 **identical** to the baseline (`diff` empty), no `memory.` FAIL lines, WARN set identical to the baseline's. New rows: `ne_sump random0+random1+random2 random 4000 20.3% 65.2% 34.8%`, `ne_annex smg-5med greedy 4000 51.6% 31.7% 68.3%`.
- Dry run of V3, V4, V4b, V5 on the scratch copy: 4 `kit.json` writes · `4`/`4`/`0` · order as listed · `24`/`24`/`4`/`4`/`0`. Step 5 blocks applied to a scratch README: V7 `1`/`1`/`1`/`1`, V8 no output.

### Risks

- Framework working tree has unrelated uncommitted edits (Assumption A3). Mitigation: stop and report on a non-ledger failure.
- Row 24's mins fail under very small `--runs` (< ~150). Gate uses 4000, default 2000; README already says to use at least 2000.
- Mercy/debts "again" lines in play depend on deliberate acts; bots exercise them only through random choices. Runtime rendering is covered by row 25 plus lint's static key/arg checks; all four lines take only `role.boss.name`, which the existing boss lines already render.

### Split Verdict

No split — single scope (NER pack), 5 small coupled steps, within size budget.

### Open Questions

- [ ] (none)
