# Audit: Night Ledger rival (Kade)

> **Status:** Complete (Accept with Conditions)
> **Author:** Claude Sonnet 5.5 (audit step, sprint iteration 3)
> **Parent:** 2611130031-night-ledger-rival-plan.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 3
> **Audit Date:** 2026-11-13 | **Work Period:** 2026-11-13
> **Subject:** code commit `52539fa` (plan 2611130031-night-ledger-rival-plan.md, patch 2611130045-night-ledger-rival-patch.md) at sprint HEAD `ac79f87`; framework `main` @ `bdf3b12`
> **Related Projex:** 2611130031-night-ledger-rival-plan.md | 2611130045-night-ledger-rival-patch.md | 2611122249-night-ledger-sprint.md | 2611130004-night-ledger-totals-audit.md

---

## Audit Summary

**Claim:** First rogue enforcer to walk away becomes Kade (`memory.rival_*`); on later Annex/Foundry nights a room fight (room 2+) is him 25% of the time, once a night; he never surrenders, is never surprised, survives defeat; 15 en/zh keys; sim rows 26-27 prove carrying and "never gives up"; README section. First meetings and all empty-memory nights unchanged.

**Verdict:** Verified, with one claim overstated (the never-surrender sim proof) and loose row mins. No gameplay defect found.

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. Rows 26-27 do NOT prove "he never surrenders". Mutant giving Kade `person_melee` (surrender back in) passes every check. Kade lacks tag `enforcer`, so `spare` never writes for him; `rival_spared` stays 0/1 whatever he does. README and plan claim otherwise. Significant.
2. Row 26 `rival_won` min 2 is far below the real counts (22; each of the KO and escape hooks alone gives ~10-12), so dropping either hook passes. `rival_last` value is unproven (mutant "always 1" passes). Low.
3. `rival_met` counts standoff exits (bribe, sneak, smokes, bait) that write no ending; README does not say met can exceed the sum of endings. Low.

**Gate evidence (fresh, work-root):** lint `--strict` 0 errors 0 warnings. `run --runs 4000` `all checks passed`; 27 table rows; first 23 `^ne_` rows identical to `ner-ledger-baseline-4000.txt` (diff empty); WARN set identical; rows 24-25 identical to iteration 2 (sump random 20.3%, annex smg-5med greedy 51.6%); new rows 26 annex careful 38.5/14.8/85.2, 27 foundry greedy 44.9/37.9/62.1. Framework `bdf3b12` builds (no export workaround needed).

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| C1 enforcer tag, `ne_enemy_rival` (tag rival, no opening, `on.defeated`→3), in no encounter | `enemies.json` ne_enemy_enforcer / ne_enemy_rival; `areas.json` pools unchanged except `rival_turf` | ✓ | |
| C2 creation paths | `rules.json` `run_off`, `spare`, `rival_beat_you`; `combat.json` flee + smoke_run; `kit.json` knocked_out | ✓ | see Objective 1 |
| C3 `room_fight` gate, 7 lines, one met add | `rules.json` `room_fight`, `rival_shows` | ✓ | |
| C4 behaviors, no opening, off `fled` | `combat.json` rival / rival_hurt; `run_off` cond order | ✓ | |
| C5 writes only `memory.rival_*` | diff read | ✓ | |
| C6 15 keys en+zh, en ASCII | grep `[^\x00-\x7F]` on en.csv/README: none; lint parity | ✓ | |
| C7 rows 26-27 appended, 1-25 byte-identical | `git show 52539fa -- sim.json` | ✓ | |
| C8/C9/C10 gates | above | ✓ | |
| C11 one random line, `dice(` last | diff: only `room_fight` | ✓ | |
| C12 README | read | ⚠ | one overclaim, see Documentation |
| Rows 26-27 prove carrying | mutants below | ⚠ | carrying yes; never-surrender no |
| First meeting identical | rows 0-22 + 24-25 identical, short-circuit gate | ✓ | |

---

## Objective Verification

### Objective 1: Creation only on the claimed paths

**Evidence:** `run_off` (cond order cart, rival, human non-boss), `spare` hook tail, `rival_beat_you` (cond: rival active → 4, enforcer active → `rival_begin` 4), calls in `kit.json` `knocked_out`, `combat.json` flee success and smoke_run (both before `end_fight`). `rival_begin` guard `memory.rival_met == 0`.

**Findings:**
- Flees: `run_off` for a plain enforcer → `rival_begin` 1; also fires from morale break (`fighting.on.defeated` → `run_off`) — README says so. ✓
- Spared: `spare` → `rival_begin` 2, for each surrendered enforcer; first call sets met=1, later calls no-op. ✓
- Standing at your KO / you flee / smoke-run: `rival_beat_you` → 4 on a plain enforcer. ✓
- No other path creates: `finish`, kills, `bribe`, `sneak`, `smokes`, `bait`, `stranger_returns` (all `remove`/outcome without hooks) never call `rival_begin`. Sump has no enforcer, `run.rival_turf` absent there; rows 24 (sump carry) shows no rival. ✓
- Creating night: `run.rival_seen` = 1, so `rival_shows` cannot also fire and the night is not double counted.
- Second rival impossible: `rival_begin` requires met==0 and sets met=1 in the same effect; nothing resets it; Kade has no tag `enforcer` so his own run/spare/KO never re-enter it.

**Verification:** ✓ Verified

### Objective 2: Later-meeting writes

Traced each write in `rival_outcome` (add to one counter, `set` last):
- met: `rival_shows` +1 after the line (so line reads earlier nights); `rival_begin` +1 only on creation. One of the two per night (`!run.rival_seen` vs the creation set). Static trace: no double count. Mutant `met_double` (creation adds 2) is NOT caught by rows (mins only) — gap, not a defect.
- fled: Kade `run_off` (own morale break or his flee/call_help weighting) → 1. Kade is skipped by the `fled` list branch (cond first match), so he cannot be `bring_back`-ed tonight.
- spared: only the creating night. beaten: only `ne_enemy_rival.on.defeated`. won: KO / flee / smoke_run with Kade active.
- One outcome per Kade night: he is mustered once (`rival_seen`), removed on flee, never in `fled`, so no second write. Plain enforcers met on later nights stay plain (`rival_begin` no-op).
- Not written: Kade met and skipped via standoff exit (bribe, sneak, smokes, bait) → met +1, last stale. Acceptable; undocumented (Minor).

**Verification:** ✓ Verified

### Objective 3: Kade can never die or surrender

- Defeat: `on.defeated` only counts; down lines say he lives; he has no death state in memory. ✓
- Surrender: `rival` / `rival_hurt` have no `surrender` intent (flee 25 = surrender 10 + flee 15). ✓ in play.
- Proof by sim: ✗ (see Testing).

### Objective 4: History lines vs `memory.rival_last`

`rival_shows` cases, first match wins, read before this night's write: met==1 → last 1 fled / 2 spared / else won (3 cannot be a creating ending; 0 only on a hand-edited save); met≥2 → last 3 beaten / 4 won / 2 spared / else fled. Every reachable (met, last) pair gets the matching line; "Kade again" lines never fire on the first return and the name reveal ("tape ... KADE") fires only on met==1. ✓. With a stale last (standoff exit) the line reflects the last recorded ending, not necessarily the last meeting — consistent with the counters.

### Objective 5: First-ever meeting identical

Gate `memory.rival_met > 0 && ... && dice` short-circuits on met==0, no dice draw; `rival_begin` / `rival_beat_you` only write memory and `run.rival_seen`, no `say`. Rows 0-22 and 24-25 byte-identical. ✓

### Objective 6: en / zh, name reveal

15 keys both locales, lint parity clean. en reads naturally (ASCII). zh natural: 叛逃执法者 matches existing `ne_enemy_enforcer`; 凯德 for Kade; reveal line "他制服上的胶带写着：凯德" works as KADE→凯德; "again" lines use 凯德 directly. HUD name Kade/凯德 shows from the first fight line (`_look`), same time as the reveal; fine. ✓

### Objective 7: Is 25% / room 2+ / once a night sensible?

Row 26 at 2000 nights: met 660 (about 33% of nights; Kade eligible from the night after creation). Matches README "about one night in three". `run.depth` is the 1-based current room (`run.depth + 1 == run.rooms` is the pre-boss test), so `>= 2` = room 2+. Observation (Low): Kade can appear at depth 2, earlier than any plain enforcer (`enforcer_annex` depth ≥3, foundry ≥4) and in place of a weak rolled foe, so he is a bigger early spike than a normal enforcer. Acceptable for a nemesis. Kade replaces a group fight with a lone enforcer-strength foe; he fights alone.

---

## Code/Implementation Inspection

### `rules.json` rival block, `run_off`, `spare`, `room_fight`

**Claimed / Actual:** as plan. Quality High. Comments carry rationale (no projex names, no `file:ln`).

**Issues Found:**
- `spare` has no `self.#rival` branch, so a Kade surrender (mutant) writes nothing — makes the sim proof vacuous (Significant, Testing).

### `enemies.json`, `combat.json`, `kit.json`, `areas.json`

`rival_beat_you` precedes both escape `end_fight`s (enemy list cleared by `end_fight`) and sits in `knocked_out`. `rival_turf` only in Annex and Foundry. Quality High.

**Undocumented:** none. Diff stat equals plan (9 files).

---

## Testing Validation

**Execution:** lint 0/0, sim 4000 all checks passed (fresh, see summary).

**Mutation check** (scratch copies of the pack outside the worktree, rows 26-27 only, 600 runs unless noted, framework unchanged). Kade values at 2000 runs: row 26 fled 73 / won 22; row 27 fled 74 / won 27.

| Mutant | Result |
|--------|--------|
| all `memory.rival_*` `add` → `set` | rows 26+27 FAIL (met/fled/beaten/won got 1) ✓ |
| only met `add`→`set` / fled / won / beaten (one each) | each FAILs its own min on both rows ✓ |
| drop `rival_shows` met add | FAIL met (got 1) ✓ |
| drop `memory.rival_last` write | FAIL last min 1 ✓ |
| drop `on.defeated` outcome 3 | FAIL beaten (0) ✓ |
| drop `run_off` rival branch | FAIL fled (1 / 0) ✓ |
| `rival_begin` never creates (`met == 7`) | FAIL all five ✓ |
| gate Kade off (`rival_met > 99`) | FAIL ✓ |
| drop all escape `rival_beat_you` (flee, smoke) | FAIL at 600 runs (won 1), PASS at 2000 (won 10 ≥ 2) |
| drop KO `rival_beat_you` | PASS at 600 and 2000 (won 12 / 9) ✗ |
| drop `spare` creation | PASS ✗ (row 26 spared max 1 is met by 0) |
| drop plain-enforcer `run_off` creation | PASS (other paths create; unisolable by these rows) |
| `rival_last` always 1 | PASS ✗ |
| `rival_begin` adds 2 to met | PASS ✗ (min-only) |
| **remove never-surrender (Kade behavior → `person_melee`)** | **PASS at 600 and 2000** ✗ — fled drops 73→42 / 74→52 and won rises 22→30, but no min binds; `rival_spared` stays 0 / 1 because Kade is not `#enforcer`, so `spare` does not write for him |

So rows prove carrying with `add` (set, reset, dropped writes, dropped met/beaten/fled branches all caught). They do not prove "never gives up" (claimed in plan, README, row notes), `rival_last` values, the KO hook, or `spare` creation.

**Missing:** no text-seen coverage (ef-sim exposes none); history-line choice proven by trace only.

**Quality Issues:** `rival_won` min 2 is ~10% of the real count; `rival_fled` min 5 is ~7%.

---

## Documentation Audit

**Completeness:** README § The rival, Files table (23 enemies), Testing paragraph, Differences bullet: Complete.
**Accuracy:** Partial. Rules, memory names, 25%, one-in-three, two differences, hurt behaviour, noise/mercy note all match the JSON. Overclaim: "checks that he never gives up again" (row 27) — not true of the check. "The last four rows ... keep memory between runs": row 25 uses `start` without `carry` (wording inherited from iteration 2).
**Quality:** High. ASCII verified.

---

## Source Hygiene

**Scope:** Diff only (`52539fa~1..52539fa`, `.projex` excluded).

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| none | — | — | — |

No projex IDs/filenames, no `file:ln`, no changelog narration, no plan shape, no "deliberate / by design". Comments name rejected alternatives or constraints (`run_off` fled list; `room_fight` dice last; `ne_enemy_rival` no opening; `rival` behavior).

**Rule 6 gaps:** none found. The un-hedged non-obvious choice (Kade not tagged `enforcer`, which is why he cannot re-create himself) has no comment — Low: add a half-line on the `ne_enemy_rival` tags comment.

**Rule 6 vacuity:** none.

**Rationale promotion:** README § The rival holds the design; patch states none further needed. Supported by diff.

**Commit composition** (informational): 1 landed code commit checked — typed subject `feat(rival): ...` (55 chars) [1/1] | type matches diff [1/1] | `Projex: 2611130045-night-ledger-rival` [1/1]. **Violations:** None.

**Trailer survival on `master`:** 0 of 2 commits (master has only 2 commits; sample not meaningful). Sprint branch code commits all carry the trailer. Not a Critical finding.

---

## Gap Analysis

### Promised But Not Delivered
| Promise | Status | Impact |
|---------|--------|--------|
| Rows prove he never surrenders | Missing | Medium (regression risk only) |
| `won` min catches each hook | Partial | Low |

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| `rival_met` also counts bribe / sneak / smokes / bait exits that write no ending | Low | save semantics, README |
| Kade eligible at depth 2, earlier than any plain enforcer | Low | early Annex difficulty |

### Unhandled Edge Cases
- Hand-edited save with met>0 and last==0 plays `ne_rival_back_won`/`ne_rival_again_fled` — Impact: cosmetic.

---

## Quality Assessment

### Completeness: High
**Strengths:** all 12 criteria met; both locales; README. **Gaps:** test strength only.

### Correctness: High
**Works:** creation paths Yes; one write per night Yes; no second rival Yes; first meeting unchanged Yes. **Bugs:** none.

### Code Quality: High
**Positive:** minimal surface, gates short-circuit, rationale comments. **Tech Debt:** weak mins (Low).

### Value Delivered: High
**Intended:** a nemesis who remembers you, without touching balance. **Actual:** same; zero movement in 25 rows; 33% of later nights.

---

## Open Findings

### Impact Analysis
- Downstream: reputation (proposal not accepted) can hook `rival_outcome` outcomes later. Future: Kade-specific lines (e.g. a kill route) must revisit `rival_outcome`.
- Risks: someone later adds `enforcer` tag to Kade or removes the surrender gap — rows would not notice (Low).

### Improvements
- Make the never-surrender proof real: in `spare` add `{ "when": "self.#rival", "do": [ { "rival_outcome": { "outcome": 2 } } ] }` as a `cond` branch (or equivalent) so a surrendering Kade moves `rival_spared`; rows 26 (`max 1`) and 27 (`= 1`) then fail on the mutant. Re-run both rows to confirm.
- Tighten row 26/27 mins: `rival_won` to about 15 (row 26 baseline 22; drop-KO 12, drop-escape 10 at 2000 runs); `rival_fled` to about 55 (mutant 42 / 52 vs 73 / 74). Check at 4000 runs (counts scale up).
- README: reword the row-27 sentence to what it checks, or keep it after the `spare` fix; add that `rival_met` can exceed the sum of endings.

---

## Stakeholder Impact

| Stakeholder | Promised | Reality | Impact |
|-------------|----------|---------|--------|
| Player | A recurring rival, first nights unchanged | As promised | Positive |
| Author / maintainer | Rows that guard the rules | Guard carrying, not never-surrender | Neutral |

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
- **Never-surrender not proven by rows 26-27** (`sim.json` rows 26-27; `rules.json` `spare`) — mutant `behavior` → `person_melee` passes at 600, 2000 and the 4000 gate; Kade is not `#enforcer`, so a surrender writes nothing → add a `#rival` branch to `spare` writing outcome 2, rerun both rows, then reword README Testing accordingly.

### Minor (Nice to Fix)
- `sim.json` row 26 `rival_won` min 2 and `rival_fled` min 5 → raise to about 15 and 55 so each KO/escape hook and the surrender rule is bound.
- `rival_last` value and the `rival_met` single-add are unproven by rows → accept (static trace verified) or add a start-state row checking last after a known ending.
- `README.md` Testing: "checks that he never gives up again" overclaims; "keep memory between runs" includes row 25 (no carry) → reword; add that met can exceed the endings (standoff exits).
- `enemies.json` `ne_enemy_rival` comment → add that Kade is deliberately not tagged `enforcer`, so his own walk-aways never create or overwrite himself.
- Kade at depth 2 → optional `run.depth >= 3` to match the earliest plain enforcer.

### Positive
- All six player-facing traces hold; no gameplay bug.
- Existing 25 rows byte-identical; first-meeting path draws no extra RNG.
- Mutants for `add`→`set`, dropped met/beaten/fled/last writes and a disabled creation are all caught.
- Clean source hygiene; en/zh read naturally and the name reveal works in both.

---

## Recommendations

**Immediate:** fold the Significant fix plus the min and README rewordings into one small patch (JSON `spare` branch, `sim.json` mins, README text); re-run lint and both rows.
**Future:** if Kade ever gains a kill or reputation hook, route it through `rival_outcome`.
**Process:** when a rule is behavior-only, ask which memory write would change if it broke; if none, the row cannot prove it.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:**
- Completeness: High
- Correctness: High
- Quality: High
- Value: High

**Conditions:**
- [x] `spare` gains a `#rival` branch (or another observable) so rows 26-27 fail when Kade surrenders; README sentence matches what the rows check. Done in `8a6e3f5` (2611130107-night-ledger-rival-fixes-patch.md); mutant fails at 2000 and 4000.
- [x] Row 26/27 mins raised to bind the KO/escape hooks (optional but recommended). Done in `8a6e3f5`: KO hook bound; escape hooks bound on row 27 at 2000 only (see patch Deviations).

**Sign-off:** Yes — the shipped behavior is correct and the sprint's rival piece is met; only the test claim needs repair.
