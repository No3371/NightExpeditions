# Walkthrough: Margins — clean and bad rolls, and long guns in tight rooms roll twice

> **Execution Date:** 2026-12-03
> **Completed By:** Claude Opus 5.5 (execute-projex / close-projex subagent; balance.md refresh by a do-projex subagent)
> **Source Plan:** 2611291759-margin-tiers-plan.md
> **Parent:** 2611291759-margin-tiers-plan.md
> **Log:** 2611291759-margin-tiers-log.md
> **Duration:** ~1 h 40 min (20261203 00:06 – 01:45)
> **Result:** Success (one ladder rung taken; two items for the user)

---

## Summary

Five natural-die bands (`aim`, `search`, `hazard`, `feel`, `dive`) are now EF `strong` / `bad` tiers at the old thresholds, five new tiers landed (clean `flee` no alarm, clean `sneak` own line, clean `commissary_hide` alarm −3, clean `pick` skips the owner roll, bad `force` +2 alarm), and a long gun in a tight room rolls two dice keeping the worse instead of −2. Gate +3.65 → **+3.75 pp at 4000** (+3.81 → +3.92 at 2000), PASS. The sneak's planned `alarm −1` was dropped (back-out ladder rung 1). Docs refreshed from one final run.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| Step 0: bind, reference | Complete | G0 +3.65 / +3.81; W0 4 warnings; 162 rows; A2/A3/A4 drift recorded |
| Step 1: bands → tiers | Complete | Identity proved by a modifier-shifted probe (162/162), not by unmoved rows |
| Step 2: five new tiers, text | Complete (rung 1) | Sneak's clean pass keeps its line, no `alarm −1` |
| Step 3: long-gun disadvantage | Complete | `long_gun_tight` value + `shoot` `adv`; HUD line; row 162 |
| Step 4: docs from one final run | Complete | rules, melee, balance (§ Margins + full refresh), testing, extending; + commissary, set-pieces |

---

## Execution Detail

### Step 0: Bind and reference run
**Planned:** reference run, G0, W0, A1-A6, BH base.
**Actual:** ef-sim rebuilt from `git archive` of EF main efb4d8d into scratch; reference on `git archive` of master f7fb8b1: 4000-run `--digest --tally --checks`, 2000-run, BH (f9c8ae1), lint. G0 +3.65 (4000) / +3.81 (2000); W0 = 4 warnings; 0 FAIL.
**Deviation:** A3: the long-gun term reads `item.reach >= 6`, not `cells`. A4: `search_mod` / `sick_mod` statuses arise in-run in every row, so C2's row list could not be fixed from kits.
**Files Changed:** log only.

### Step 1: Bands become tiers
**Planned:** `aim` strong 11, `search` strong `16 - run.search_dc`, `hazard` strong 5, `feel` / `dive` bad 8; outcomes read `run.tier`.
**Actual:** as planned; `aim`'s tight-room cap and `dive`'s `!val.trade_water_merchant` kept; no `max()` (search_dc ≤ 10).
**Deviation:** V3 (unmoved rows) replaced by a probe: thresholds shifted by each check's own mod reproduce all 162 reference table lines. Real run: 140 rows moved, max 1.2 pp, all from modifiers.
**Files Changed:**
| File | Change Type | Planned? | Details |
|---|---|---|---|
| `ExpeditionFramework/combat.json` | Modified | Yes | `aim`: `"strong": 11`, `run.tier == 2 ? 5 : 3`, comment |
| `ExpeditionFramework/kit.json` | Modified | Yes | `search`: `"strong": "16 - run.search_dc"`, `find_loot` count on `run.tier`, comment |
| `ExpeditionFramework/rules.json` | Modified | Yes | `hazard`: `"strong": 5`, `run.searches` on `run.tier`, comment |
| `ExpeditionFramework/events.json` | Modified | Yes | `feel`, `dive`: `"bad": 8`, bleed on `run.tier == -2`, comments |
**Verification:** lint 0 errors / 4 warnings; V2 only the bandage roll band (Out of Scope); probe 162/162.

### Step 2: Five new tiers, text
**Planned:** five tiers + 5 keys; measure; ladder if gate < +3.0 or any row > 2.0 pp.
**Actual:** all five + keys (en/ja/zh as the plan's table). Gate full step +3.48 PASS, but 6 rows > 2.0 pp (max −3.7, random player). A noise control (one harmless extra die draw, no rule change) moved 5 rows > 2.0 (max 2.8, sd 0.87): the 2.0 band is below the dice-reshuffle floor. Rungs 1, 1-2, 1-3 measured in parallel (+3.75 / +3.55 / +3.48; max 2.9 / 2.1 / 2.1). **Rung 1 taken**: the sneak's clean pass drops `alarm −1` (its comment records why).
**Deviation:** ladder stop rule judged against the measured noise floor instead of the literal 2.0 pp (taken literally, every tier would go and the band still would not be met).
**Files Changed:** `combat.json` (`flee` strong), `events.json` (`sneak`, `commissary_hide`, `pick`, `force`), `Localization/{en,ja,zh}.csv` (+6 lines each: comment + 5 keys).
**Verification:** lint clean; V4 5 keys × 3.

### Step 3: Long guns in tight rooms roll twice
**Planned:** `long_gun_tight` value, `shot_mod` loses −2, `shoot` `adv`, text where the −2 was shown, a pinned shooter row.
**Actual:** as planned with `item.reach`; no text stated −2, so `ne_status_tight_long` is a HUD status beside TIGHT QUARTERS ("LONG GUN: two dice, keep the worse"); row 162 appended (Foundry `smg-5med` `shooter`, seed 2043, tight pinned).
**Files Changed:** `rules.json`, `combat.json`, `areas.json`, `sim.json`, `Localization/{en,ja,zh}.csv` (+1 each).
**Verification:** V6 one `adv` on `shoot`, 0 flat terms. Step 3 alone: 159/162 rows identical, max 0.9. Row 162 vs flat −2: shoot 59.2 → 51.5%, cleared 17.3 → 14.4, KO 24.8 → 26.4.

### Step 4: Docs from one final run
**Planned:** rules, melee, balance (every table + § Margins), testing, extending; BH reported.
**Actual:** final run on the committed branch (4000 + 2000 + BH). Coordinator wrote rules § Margins and tight bullet, melee tight bullet, balance § Margins and tight-room intro, testing (EF sentence, row 162), extending (Margins bullet, patch paragraph), and fixed two docs quoting the old bands (commissary.md, set-pieces.md). A do-projex subagent refreshed every current-state figure in balance.md (headline, gate, consumables, plated, Commissary, load, trades, eye, lockdowns, dealing, tight rooms, Nerve), keeping earlier changes' before/after figures as records; two of its flagged phrasings fixed after review.
**Verification:** V7 hits; V8 BH tables identical, 2/25 random-player digests changed; V9 rumour_keys / zoh_members / both builds pass.

---

## Complete Change Log

> Derived from `git diff --stat master..projex/2611291759-margin-tiers` (18 files, +551 / −240 before close docs).

### Files Modified
| File | Changes | In Plan? |
|---|---|---|
| `ExpeditionFramework/combat.json` | `aim` strong; `flee` strong do; `shoot` adv | Yes |
| `ExpeditionFramework/events.json` | `feel` / `dive` bad; `sneak` strong; `commissary_hide` strong; `pick` strong; `force` bad | Yes |
| `ExpeditionFramework/kit.json` | `search` strong | Yes |
| `ExpeditionFramework/rules.json` | `hazard` strong; `long_gun_tight`; `shot_mod` −2 term removed | Yes |
| `ExpeditionFramework/areas.json` | HUD `ne_status_tight_long` | Yes (HUD or hint) |
| `Localization/{en,ja,zh}.csv` | 6 keys + comment line each | Yes |
| `sim.json` | row 162 | Yes |
| `docs/rules.md`, `melee.md`, `balance.md`, `testing.md`, `extending.md` | as Step 4 | Yes |
| `docs/commissary.md`, `docs/set-pieces.md` | old band wording | No (quoted the old bands) |

### Planned But Not Changed
| File | Planned Change | Why Not Done |
|---|---|---|
| `events.json` sneak | `alarm −1` on a clean pass | Ladder rung 1 |

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 five conversions, no band test left | V1, V2 | Pass | lint 0 errors; V2 only the bandage roll (no DC, Out of Scope) |
| C2 unmoved rows after Step 1 | V3 → probe | Pass (by probe) | probe 162/162 table lines identical; literal V3 impossible (in-run statuses) |
| C3 five tiers + text en/ja/zh | V1, V4 | Pass | 5 keys × 3 locales |
| C4 adv on shoot, flat term gone | V6 | Pass | 1 `adv` on `shoot`; 0 `reach >= 6 ? 2` |
| C5 gate ≥ +3.0 at 4000 after Steps 2 and 3; rows ≤ 2.0 pp or ladder recorded | V5 | Pass (ladder recorded) | Step 2 (rung 1) +3.75; final +3.75 (4000) / +3.92 (2000); rows 2, 23, 37 at −2.4 / −2.9 / −2.7 against a 2.8 noise max |
| C6 balance.md refreshed + § Margins | V7, review | Pass | § Margins with `--checks` table; current-state figures refreshed, records kept |
| C7 rules, melee, testing, extending | V7 | Pass | anchors present |
| C8 ButcherHunt rerun reported | V8 | Pass | 25 table lines identical; digests of rows 6 and 17 (random) changed |

**Overall:** 8/8 (C2 by replacement proof, C5 with ladder rung 1).

---

## Deviations from Plan

1. **C2 by probe.** Planned: rows without light / statuses unmoved. Actual: in-run statuses reach every row; a probe with modifier-shifted thresholds proved exact identity. Impact: none on the code. Recommendation: future identity checks on modifier-bearing checks should use a probe from the start.
2. **Ladder judged against a noise control.** Planned: 2.0 pp per-row band. Actual: a rule-free reshuffle already exceeds it on 5 rows; rung 1 taken, rungs 2-4 not. Impact: the clean flee stays; random-player rows lose 2.4-2.9 KO points. Recommendation: replace the fixed 2.0 band with a noise-control comparison in future balance plans.
3. **`item.reach` not `cells`**; **HUD line** for the long-gun rule (no −2 text existed); **row 162** appended; **two extra docs** (commissary, set-pieces); **balance.md refresh by a do-projex subagent**.

---

## Issues Encountered

1. **Log overwritten by a context-mode stub** (Medium). The Step 1 commit (ec85343) carried a `ctx_search` stub in place of the log (read back through a hooked read, written over the file). The user spotted it; restored from 958a454 + the Step 1 entry (455f7c0). From then on every log edit went through disk-reading Python that refuses a stub. Prevention: never build a write from a tool read of a file that may exceed the hook's size.
2. **Row 49's 2000-run expect floor** (Low, open). `memory.rival_beaten ≥ 1` over 2000 carried nights: the rival is met ~300 times and beaten 0-2 times per chain, so the floor is a coin toss under any dice change (master 1, noise control 1, final 0; 4000 passes). `ef-sim run` at the default count exits 1 on this branch. Not changed: a test floor is the user's call.
3. **close-precheck cannot resolve a worktree-mode plan** (Low): report-only; close checks done by hand (known issue).

---

## Key Insights

**Rationale promoted:** docs/balance.md § Margins (why the sneak's clean pass lowers no alarm; the noise control), docs/rules.md § Margins (the tier table, long guns), docs/extending.md (where the long-gun rule lives).

### Lessons Learned
1. **Measure the noise floor before applying a per-row band.** One extra harmless die draw gives a reshuffle-only control; its spread (sd 0.87, max 2.8 at 4000) is the real band for any change that diverges the dice.
2. **Parallel sims are nearly free here** (16 cores): five 4000-run variants finished in ~20 min, so ladder rungs can be measured side by side instead of one after another.
3. **Identity of a threshold rewrite** is best proven by a probe whose thresholds absorb the modifier, not by hoping rows carry no modifier.

### Gotchas / Pitfalls
- `file().text()` in the REPL and `cat` can return a context-mode stub for files of a few KB; the log reached that size by Step 1.
- `--checks` changes `matched.py`'s input but not its result (the tally parser stops at `checks:`).
- A memory-carry expect floor of 1 on a rare event is fragile at 2000 runs.

---

## Recommendations

### Immediate Follow-ups (user)
- [ ] Rule on the ladder: keep rung 1 (current), or also take rung 2 (no clean flee; max row move 2.1, gate +3.55).
- [x] Row 49's `rival_beaten` floor at 2000 runs: raise its `runs`, move the floor, or accept the 4000-run standard. → Raised to 4000 with row 28 via 2612030856-sim-lint-tidy-patch.md.
- [ ] In-game checks: "15+ clean" on *Draw a bead* and the search button, the locker buttons' clean / badly lines, the LONG GUN status and "on both of 2d20" in a tight room, ja / zh lines.
- [ ] ButcherHunt's balance doc: its tables did not move; digests of its two random rows did.

### Plan Improvements
- State the per-row band as "within a reshuffle control's spread" rather than a fixed 2.0 pp.

---

## Related Projex Updates

| Document | Update Needed |
|---|---|
| 2611291759-margin-tiers-plan.md | Complete, closed with this walkthrough |
| 2611291759-margin-tiers-log.md | Complete, closed |
| 2611291818-hidden-percent-rolls-as-visible-checks-memo.md | Stays active (not addressed here); link to this walkthrough |

---

## Appendix

### Branch commits (squashed on close)
- 958a454 projex: step 0 - bind and reference run
- ec85343 projex: step 1 - bands become tiers
- 455f7c0 projex(log): restore margin-tiers log overwritten by a tool stub
- 1322783 projex: step 2 - five new tiers and their text
- 5d44e0c projex: step 3 - long guns in tight rooms roll twice
- 6bfe076 projex: step 4 - margins in the docs, final run
- 04d2c2d projex(do): obj 4 step 2 - balance.md refreshed from the final run
- a2fe6d8 projex(do): obj 4 complete
- 4f3fe3b docs(balance): two refreshed lines read as records
- d15c7c0 projex: complete margin-tiers

### Measurement files
Scratch (outside the repo): reference, probe, noise control, ladder rungs, final runs and per-row/`--checks` summaries; the figures are reproduced in the log.
