# Walkthrough: Load-aware evasion: what you carry makes running and hiding harder

> **Execution Date:** 2026-11-29
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; closed by close-projex subagent)
> **Source Plan:** 2611291536-load-aware-evasion-plan.md
> **Parent:** 2611291536-load-aware-evasion-plan.md
> **Log:** 2611291536-load-aware-evasion-log.md
> **Duration:** ~70 min (16:45–17:55), including a mid-execution merge of `master`
> **Result:** Success (deterministic checks all pass; in-game checks J1–J3 not yet run)

---

## Summary

NE now prices what the player carries: `val.load_cells` (`run.hands_cells + run.bag_space`, from EF
`2611291536-carried-load-reads`) becomes `val.load`, −1 / 0 / +1 / +2 DC steps at under 40 / 40–79 / 80–99 / 100+ cells
(0 at 0 cells, an EF without the reads). It ends `flee_dc`, `sneak_dc`, `home_dc` and the patrol hide; no social, smoke
or fight check reads it. The HUD names a light or heavy load. Every existing sim kit plays a usual load (bag 54 plus a
gun and a knife), so rows 0–73 and their digests are byte-identical; eight new rows 74–81 reproduce the planning probe
exactly.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| C1 `load_cells`, `load` | Complete | V7 |
| C2 four DCs, nothing else | Complete | V7 6 lines; V8 7 code lines + 3 plan-written comment lines |
| C3 HUD + 2 keys en/ja/zh | Complete (text natively read pending J2) | V6 |
| C4 kits, rows, tally | Complete | V4 |
| C5 rows 0–73 unchanged; tiers right | Complete | matched.py 74/74, 74/74, +3.56 pp PASS; V5 tally |
| C6 rows 74–81 = probe | Complete | V2 equals Appendix A |
| C7 docs | Complete | V9 |
| C8 lint, tools, builds, old-EF fallback | Complete | 31 warnings; tools exit 0; builds; V12 |

---

## Execution Detail

### Step 1: Worktree, ef-sim, base outputs

**Planned:** worktree off `master`; base run/lint with the EF branch's `ef-sim`.
**Actual:** as planned (EF branch `ef-sim` already built). Base `all checks passed`; ref table 74 lines, ref digests 74 lines; lint `0 error(s), 31 warning(s)`.
**Deviation:** None.
**Files Changed (ACTUAL):** none (scratch only).

### Step 2: The load values and the three DCs

**Planned:** `load_cells`, `load` with comments; `+ val.load` on `home_dc`, `sneak_dc`, `flee_dc`.
**Actual:** plan text verbatim; `fall_back_dc` unchanged.
**Deviation:** None.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | `:57-73` new values + comments, `home_dc`; `:81` `sneak_dc`; `:88-89` comment + `flee_dc` (+20/−5) |

### Step 3: Patrol hide, Commissary comment, tally line

**Planned:** patrol `wait` DC + `val.load`; Commissary comment; `run.load_cost` set in the night kit's `run_start`.
**Actual:** as planned; the tally line sits in `kits.night.on.run_start`, not in the shared `ready_up` effect.
**Deviation:** None.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | `:145-146` Commissary comment; `:657-660` patrol comment + DC (+5/−3) |
| `ExpeditionFramework/kit.json` | Modified | Yes | `:286-289` comma + commented `run.load_cost` set (+4/−1) |

### Step 4: HUD and text

**Planned:** two HUD lines after `ne_status_kit`; two keys per CSV after line 20.
**Actual:** as planned; CSVs edited byte-preserving (CRLF, no BOM) via a scratch script.
**Deviation:** None. V6 found 3 per-line mismatches, all pre-existing on `master` (header comment line; `ne_enemy_knifer_miss_0`, `ne_enemy_slag_bot_miss_0` have `{0}` in ja/zh but not en).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/areas.json` | Modified | Yes | `:280-281` light/heavy HUD lines |
| `Localization/en.csv` | Modified | Yes | `:21-22` `ne_status_load_light`, `ne_status_load_heavy` |
| `Localization/ja.csv` | Modified | Yes | `:21-22` same keys |
| `Localization/zh.csv` | Modified | Yes | `:21-22` same keys |

### Step 5: sim kits, rows, tally

**Planned:** `bag_space: 54` on 12 kits; gun size props; 4 new kits; rows 74–81; tally `load_cost`.
**Actual:** as planned via a line-by-line scratch script (layout and CRLF kept). Old kits land at 59–76 cells (all 0); `light` 33, `heavy` 94, `laden` 124, `smg-large` 94.
**Deviation:** None.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `sim.json` | Modified | Yes | kits `:6-148` (bag_space, gun props), new kits `:150-189`, rows `:580-588`, tally `:590` (+72/−12) |

### Step 6: Docs

**Planned:** rules, balance, testing, commissary, reputation, extending, README.
**Actual:** as planned, with two placement changes (Deviations 2, 3). Balance numbers come from the V2 run.
**Deviation:** balance.md kit sentence placement; testing.md tally list wording.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/rules.md` | Modified | Yes | `:14-20` **Load:** bullet; `:22` heading home; `:41-42` running away (+10/−2) |
| `docs/balance.md` | Modified | Yes | `:16-18` kit note; `:178-215` `## Carried load` (+41) |
| `docs/testing.md` | Modified | Yes | `:16-19` gun facts + bag; `:26-27` older ef-sim; `:44` rows 74–81; `:88`, `:97-100` tally (+11/−6) |
| `docs/commissary.md` | Modified | Yes | `:58-59` hide and bolt (+2/−2) |
| `docs/reputation.md` | Modified | Yes | `:63` patrol bullet (+1/−1) |
| `docs/extending.md` | Modified | Yes | `:252` "Where the numbers live" row (+1/−1) |
| `README.md` | Modified | Yes | `:57-59` "Pack light to run light." bullet (+3) |

### Step 7: Prove, build

**Planned:** full run, lint, V1–V12, single commit.
**Actual:** all checks pass. `master` moved mid-execution (`25ded71` night_base text keys, `4cb0d91` its patch doc); merged into the branch (`7fdd60e`, no conflicts) and every check re-run: base on moved `master` and branch run after the merge both byte-identical to the earlier runs.
**Deviation:** per-step commits; merge of `master`.

---

## Complete Change Log

> **Derived from:** `git diff --stat master...projex/2611291536-load-aware-evasion` — 15 non-projex files, +178/−34.

### Files Created
None (outside `.projex/`).

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/rules.json` | `load_cells`, `load`, three DCs | +20/−5 | Yes |
| `ExpeditionFramework/events.json` | patrol DC, Commissary comment | +5/−3 | Yes |
| `ExpeditionFramework/kit.json` | `run.load_cost` tally set | +4/−1 | Yes |
| `ExpeditionFramework/areas.json` | 2 HUD lines | +2 | Yes |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | 2 keys each | +2 each | Yes |
| `sim.json` | kit sizes, 4 kits, 8 rows, tally | +72/−12 | Yes |
| `docs/rules.md`, `balance.md`, `testing.md`, `commissary.md`, `reputation.md`, `extending.md`, `README.md` | load rules and numbers | +69/−12 | Yes |
| `.projex/2611291536-load-aware-evasion-plan.md` | status, Log field | +2/−1 | (lifecycle) |
| `.projex/2611291536-load-aware-evasion-log.md` | execution log (new) | +115 | (lifecycle) |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

### C1 / C2: formulas and readers
**Method:** V7, V8 greps.
**Evidence:** V7 6 lines (rules.json `:61`, `:70`, `:73`, `:81`, `:89`; events.json `:660`). V8: rules.json `:73`, `:81`, `:89`; events.json `:660`; kit.json `:289`; areas.json `:280`, `:281`; plus 3 comment lines (rules.json `:88`, events.json `:146`, `:658`). None in `combat.json`/`consumables.json` or on bribe/smokes/talk_down/bait/fall_back.
**Result:** PASS

### C3: HUD and text
**Method:** V6; J2.
**Evidence:** 1213 lines per CSV; new lines aligned with identical `{0}`; no ASCII `,` after the key in ja/zh. J2 not yet run.
**Result:** PASS (deterministic); native reading pending J2.

### C4: kits, rows, tally
**Method:** V4.
**Evidence:** every kit has `bag_space`; 14 `gun` items, cells ∈ {10, 17}; `len(runs) == 82`; `tally[-1] == "load_cost"`.
**Result:** PASS

### C5: existing rows unchanged; tiers right
**Method:** V3 `matched.py`, V5 tally.
**Evidence:** `existing table rows identical: 74/74`, `existing digest lines identical: 74/74`, `gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS` (executor, before and after the merge; re-run at close, Appendix). `load_cost` 0.00 rows 0–73, −1.00 74–76, 1.00 77/78/80/81, 2.00 79.
**Result:** PASS

### C6: rows 74–81 = probe
**Method:** V2 vs Appendix A.
**Evidence:** 74 48.1/7.4/92.6; 75 4.6/29.2/70.8; 76 7.4/53.7/46.3; 77 39.5/19.4/80.6; 78 55.6/34.9/65.1; 79 56.9/35.6/64.4; 80 0.0/0.0/100.0; 81 99.1/0.6/99.4; Commissary spotted/fought 80 0.31/0.14, 81 0.52/0.52.
**Result:** PASS

### C7: docs
**Method:** V9.
**Evidence:** `load` counts README 3, balance 5, commissary 2, extending 12, reputation 1, rules 7, testing 7; `docs/balance.md:179:## Carried load`; no `seventeen` in testing.md.
**Result:** PASS

### C8: lint, tools, builds, fallback
**Method:** V1, V10, V11, V12.
**Evidence:** lint `0 error(s), 31 warning(s)`, WARN lines identical to base; `rumour_keys.py` exit 0, `zoh_members.py` exit 0; Release plain and `-p:SelfTests=true` exit 0; old-EF (`7e2fe9c`) `ef-sim` lint `0 error(s), 31 warning(s)`.
**Result:** PASS

### Acceptance Criteria Summary

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 | V7 | Pass | grep |
| C2 | V7, V8 | Pass | grep |
| C3 | V6, J1, J2 | Pass (J1, J2 pending) | CSV check |
| C4 | V4 | Pass | sim.json check |
| C5 | V3, V5 | Pass | matched.py, tally |
| C6 | V2 | Pass | probe table |
| C7 | V9 | Pass | grep |
| C8 | V1, V10–V12 | Pass | lint, tools, builds |

**Overall:** 8/8 deterministic criteria passed; J1 (HUD 33 light / 94 heavy and odds in game), J2 (ja/zh read natively), J3 (feel) not yet run.

---

## Deviations from Plan

### Deviation 1: Per-step commits
- **Planned:** one Step 7 commit `feat(evasion): carried load moves flee, sneak, hide and home DCs`.
- **Actual:** per-step commits; the plan's subject is the squash subject.
- **Reason:** execute-projex convention. **Impact:** none on base.

### Deviation 2: balance.md kit sentence placement
- **Planned:** right after "…plus bandages:".
- **Actual:** after the kit list.
- **Reason:** that line's colon opens the list. **Impact:** wording only.

### Deviation 3: testing.md tally list wording
- **Planned:** append "and `load_cost` …".
- **Actual:** "and two for the Commissary job" → ", two for … , and `load_cost` …".
- **Reason:** keep one list. **Impact:** wording only.

### Deviation 4: `master` merged mid-execution
- **Planned:** none (A1/Risks anticipated concurrent edits).
- **Actual:** `master` gained `25ded71` + `4cb0d91`; merged as `7fdd60e`, no conflicts; all checks re-run, outputs byte-identical.
- **Impact:** none.

### Deviation 5: V8 line count
- **Planned:** 7 lines.
- **Actual:** 10: the 3 extra are comment lines the plan's own text writes.
- **Recommendation:** V8 should exclude `//` lines or expect 10.

---

## Issues Encountered

None blocking.

---

## Key Insights

**Rationale promoted:** `docs/rules.md` **Load:** bullet, `docs/balance.md` § Carried load (tiers, twins, numbers), `docs/testing.md` (rows 74–81, `bag_space` requirement), `docs/extending.md` (patches replacing a DC drop `+ val.load`); the size-not-fill, steps-not-slope and 0-cells guard rationale sits in the `rules.json` comments.

### Lessons Learned

1. **Twin rows make a new mechanic's cost readable**
   - Context: rows 74–81 reuse an existing row's seed and items; only the load differs.
   - Insight: the difference to the twin is the mechanic's cost, and a probe with a constant `val.load` predicts it exactly.
   - Application: any new modifier — add twin rows and probe them before execution.

2. **Choose the zero point at the existing test kit**
   - Insight: putting the balance kits in the free band kept all 74 rows and digests identical, so `matched.py` proves neutrality without new reference data.

### Gotchas / Pitfalls

1. **A new sim key ties NE's `sim.json` to EF's version**
   - Trap: an older `ef-sim` rejects `bag_space`, though the pack itself still loads (V12).
   - Avoidance: documented in testing.md; release order Zoh, EF, NE.

### Technical Insights

- An add-on patch that replaces `sneak_dc`, `home_dc` or `flee_dc` loses `+ val.load` unless it writes it back (documented in extending.md).
- Live reads can be gamed by dropping the bag before a check; accepted (small cost, the bag's contents are left behind).

---

## Recommendations

### Immediate Follow-ups
- [ ] J1 in game: pistol + knife + satchel → HUD light line (33), odds 5% better; SMG + knife + large backpack → heavy line (94), 5% worse; medium pack → no line.
- [ ] J2: ja/zh lines read natively.
- [ ] J3: the trade-off feels like a choice.
- [ ] Release: NE needs EF at or after the carried-load-reads squash; release order Zoh, EF, NE.

### Future Considerations
- Piece 4 (per-enemy distance) rewrites `flee_dc`'s `run.close` term and must keep `+ val.load`.
- Tight rooms (`2611291403-tight-rooms-plan.md`) doubles `val.load` in tight rooms.

### Plan Improvements
- V8 expectation should account for the comment lines the plan writes.

---

## Related Projex Updates

### Documents to Update
| Document | Update Needed |
|----------|---------------|
| 2611291536-load-aware-evasion-plan.md | Complete; Walkthrough and Log linked; moved to `closed/` |
| 2611291536-load-aware-evasion-log.md | Status Complete; moved to `closed/` |
| EF 2611291536-carried-load-reads-plan.md | Upstream; closed first in its own repo |
| 2611291403-tight-rooms-plan.md | None now; binds to `val.load` when it runs |

### New Projex Suggested
| Type | Description |
|------|-------------|
| — | Piece 4 is already queued by the orchestrator |

---

## Appendix

### Commits squashed (master..projex/2611291536-load-aware-evasion)
```
143fcd1 projex: complete load-aware-evasion
0f6ad86 projex: step 7 - prove rows, merge master, builds
7fdd60e Merge branch 'master' into projex/2611291536-load-aware-evasion
25f9c9e projex: step 6 - document the carried load
2c63f2f projex: step 5 - sim kit sizes, load rows and load_cost tally
a846f0d projex: step 4 - light and heavy load HUD lines
eabb836 projex: step 3 - load on the patrol hide and run.load_cost tally
84df867 projex: step 2 - load values and flee, sneak, home DCs
15b3cd8 projex: step 1 - worktree and base sim outputs
```

### New digest lines (rows 74–81, `--runs 4000`)
```
digest runs[74] ne_sump light careful 59019062fb7cc79c4b9c23fb356b86636462ffe2699c9d03ac57bf4f58b9995d
digest runs[75] ne_foundry light careful caebb01b71e207b636fb3e41fe024ef0b79ca4bb4581521c56328dd9bd751805
digest runs[76] ne_foundry light greedy 63d0af741672e95e249ef66bb34f6cacb3e6ff424e8540eaee1f35ba5b24d68c
digest runs[77] ne_foundry heavy careful a3a86e0e3e4613bfbd5a9cb1bcdaf9476540b0ec58d23d9133bee550c8c583e9
digest runs[78] ne_foundry heavy greedy f025f91093aa94567ed93e43aec2adc945d61f6d1a6bef48b87e546a0222367f
digest runs[79] ne_foundry laden greedy 2a26cf3c9e54dab7b1f7e856af3aa741011991571d14f95595318ac6e4836bf3
digest runs[80] ne_commissary smg-large lifter 94df52df0bd8a7bc49b467619b468052efd4c59f49c41f36d2a41196fba1f099
digest runs[81] ne_commissary smg-large greedy 950b09f82183a7aa00e8a98aac0b5ba83084d451c5e5637b8bdceb676927b5fb
```

### Close-time re-checks (on `git archive` exports of both branches, outside the repos)
```
master..branch base check: master not moved since 4cb0d91 (merged as 7fdd60e)
ef-sim from the EF carried-load-reads branch (landed on EF main as 77d84fd)
lint: night_expeditions 0 error(s), 31 warning(s)
run --runs 4000 --digest --tally: ef-sim night_expeditions: all checks passed; 82 digest lines,
  identical to the executor's post-merge run
matched.py: existing table rows identical: 74/74; existing digest lines identical: 74/74;
  gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS (exit 0)
V7: 6 lines; V8: 10 lines (7 code + 3 comment), as in the log
rumour_keys.py exit 0; zoh_members.py (Zoh master) exit 0, problems 0
```

### References
- Execution log: 2611291536-load-aware-evasion-log.md
- Upstream: ExpeditionFramework 2611291536-carried-load-reads-plan.md
