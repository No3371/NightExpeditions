# Walkthrough: branch-routes

> **Execution Date:** 2026-11-29
> **Completed By:** Claude (execution agent; close by orchestrated subagent)
> **Source Plan:** 2611290001-branch-routes-plan.md
> **Parent:** 2611290001-branch-routes-plan.md
> **Log:** 2611290001-branch-routes-log.md
> **Duration:** ~1 h (01:51 → 02:50)
> **Result:** Success

---

## Summary

Side passages landed as Night Expeditions content: five in-room sources can put up a one-room offer, kit action `side_passage` takes it, seals the way home and reroutes the rest of the night through 3+ hidden floors to a boss picked on taking (accident: 60% `branch_elites`, else the night's boss; lure: `branch_trappers` leader + toll deal). Pools ship empty and trappers off, so every passage today is an accident ending at the night's boss; 2611290020-branch-bosses-plan.md fills them. Offer share measured 12.3% of baseline nights (user: "a slightly rare challenge"); all deterministic checks pass, V7 on intent.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| C1 five offer sources, lure only on noticed passages | Complete | search 2% / won non-boss fight 3% / spare tip 25% of tip / stranger give+food 25% / door blow 50%; `lure: 0` on tip, stranger, door |
| C2 offer lasts one room | Complete | `enter_room` resets `branch_offer` / `branch_lure` |
| C3 `side_passage` action chain | Complete | V5: pinned rows branch 1.00 |
| C4 no Pull out while sealed; reopens after clear / pay | Complete | V9 static; V4 no dead-end FAIL |
| C5 branched HUD title + room header | Complete | V9 `2` |
| C6 `cornered`, searches, jackpot ×1.5 + 4 finds | Complete | lint + V4 |
| C7 30 keys × 3 languages, line-parallel | Complete | V1 `984 30` on rebased tree |
| C8 sim rows, `delver`, matched gate | Complete | V4 / V5 / V6 pass; V7 on intent (see Deviations) |
| C9 docs | Complete | V8 `True`, `6` |
| C10 trappers' deal (`branch_toll`) | Complete (static) | V10 `3 True True`; runtime exercised once trappers exist (bosses plan) |
| C11 offer share 10–15%, max ≤ 18% | Complete | V11 `16 0.123 0.15`; no tuning needed |

---

## Execution Detail

### Setup: worktree, ef-sim, baseline

**Planned:** EF dependency check, baseline lint/run/matched (A7).
**Actual:** Worktree at `de8d670`; ef-sim built from `git archive` of EF `main` `9ff6527` into a scratch folder (EF checkout untouched). V3 `True`, `True`. Baseline lint 0 errors / 31 warnings (pre-existing locale), run exit 0 at 2000 runs, `matched.py` gate `+3.41 pp` PASS, `rumour_keys.py` clean.
**Deviation:** None.

### Step 1: Texts

**Planned:** append 30 keys per language.
**Actual:** Plan's three code blocks appended to `Localization/en.csv`, `jp.csv`, `zh.csv` in plan order.
**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Localization/en.csv` | Modified | Yes | +30 lines at end (after keypad-lockers' lines post-rebase) |
| `Localization/jp.csv` | Modified | Yes | +30 lines, same order |
| `Localization/zh.csv` | Modified | Yes | +30 lines, same order |

**Verification:** V1 `971 30` pre-rebase, `984 30` post-rebase. A6: one extra unquoted ASCII comma (`ne_branch_boss_unknown` en), matches 296 existing lines.

### Step 2: `rules.json` — offer plumbing, headers, status

**Planned / Actual:** values `branch_open`, `branch_toll` (after `home_dc`, +7 lines at `:60`); second `floor_tail` entry (+1 search while branched); effects `branch_offer`, `branch_bought`, `branch_out` (`:625-655`); `enter_room` offer/lure reset + branched header case (`:594-601`); `enter_floor` sim pin; `enter_final` `run.at_final = 1` + first toll `cond` case (`:675`, `:681-689`); `spare` tip first case 25%, `lure: 0` (`:471-472`); status `cornered` (`:789-791`); `boss_appears` rumour guard + `ne_branch_boss_unknown` (`:357-361`).
**Deviation:** None.
**Files Changed:** `ExpeditionFramework/rules.json` Modified, planned, +76/−few.
**Verification:** lint showed only the two expected intermediates (missing `branch_toll` event until Step 4; `memory.ne_sim_branch` read-never-written until Step 3).

### Step 3: `kit.json` + `areas.json` — action, no escape, buff, HUD

**Actual:** `kit.json`: `press_on.when` → `!run.cleared && !run.branch_paid` (`:52-53`); interaction `side_passage` after `press_on` (`:66-120`, group `explore`, always-confirm, take line by cause, `branch_len`, cast by cause, recast onto `boss`, `reroute`, `next_room`); `head_home.when` gate (`:138-140`); search success `branch_offer` 2% (`:176-179`); hook `appeared` → `cornered` on `self` while branched (`:271-275`); `run_end` writes `memory.ne_sim_branch = 0` (`:326-328`). `areas.json`: `"branch": 1` in three areas' vars; empty `branch_trappers` / `branch_elites` pools each (full comment on `ne_sump`, pointer on the others); HUD title case `ne_panel_title_branched` (`:192-193`); Sump layout comment sentence.
**Deviation:** None. A1 (`status` `"to": "self"` in `appeared`) and A5 accepted by lint.
**Files Changed:** `ExpeditionFramework/kit.json` (+75), `ExpeditionFramework/areas.json` (+26/−) Modified, planned.

### Step 4: `combat.json` + `events.json` — sources and rewards

**Actual:** `combat.json` `combat_end` won: searches `max(run.searches, run.branched ? 2 : 1)`; `branch_offer` 3% when `!run.boss_fight`; boss jackpot `find_loot` `run.branched ? 4 : 3`, credits ×`(run.branched ? 3 : 2) / 2`, `branch_out` after `ledger_final` (`:469-486`). `events.json`: `boss_away.search` searches `run.branched ? 3 : 2` + `branch_out` (`:346-348`); new event `branch_toll` after `boss_away` (`:365-408`); `stranger.give` / `.food` success `branch_offer` 25% `lure: 0` (`:443-445`, `:456-457`); `door.blow` `branch_offer` 50% `lure: 0` (`:743-747`).
**Deviation:** None.
**Verification:** lint 0 errors / 31 warnings (= baseline).

### Mid-execution rebase onto `master` `0ddf045`

**Actual:** keypad-lockers squash-closed onto `master` between Steps 4 and 5. Branch rebased in the worktree; conflicts: three CSVs (both appended → master's lines first, then this plan's 30) and `areas.json` pool lines (master's `"keypad": ["locker"]` + this plan's pools). `kit.json` auto-merged. Row count became 58 → this plan's rows 58–60, Annex row 59.
**Verification:** V1 `984 30`; lint 0/31; master baseline gate `+3.33 pp` PASS.

### Step 5: Sim, matched check, docs, re-measure

**Actual:** `sim.json`: bot `delver` (copy of `greedy`, `side_passage` pick at rule index 22, before `search`; `:187-214`); rows 58–60 (seeds 2031–2033, `memory.start.ne_sim_branch: 1`); tally + `branched`, `branch_offered`, `branch_new_boss`, `branch_trap`, `branch_paid`; `expect.offered` + `side_passage`. `tools/matched.py:15` `EXCLUDED = {59: ...}`. Docs: new `docs/side-passages.md` (121 lines); `README.md` index row; `rules.md` heading home + jackpot; `set-pieces.md` precedence; `extending.md` optional side-passage bullet; `testing.md` EF requirement, rows 58–60, `delver` / pin notes, ten tally vars, `EXCLUDED` 59; `balance.md` re-measured at `--runs 4000` + side-passage rows line + offer-share line.
**Deviation:** rows 58–60 / key 59 instead of 57–59 / 58 (plan's own rebase instruction). No offer-rate tuning needed (C11 in band first try).
**Files Changed:** `sim.json` (+37), `tools/matched.py` (1 line), `docs/side-passages.md` Created, `docs/README.md`, `rules.md`, `set-pieces.md`, `extending.md`, `testing.md`, `balance.md` Modified — all planned.
**Verification:** see Success Criteria.

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611290001-branch-routes` (19 files, +631/−49).

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `docs/side-passages.md` | player/modder page: sources + rates, sealing, causes, who waits, inside changes, carry-overs, lore, sim pin | 121 | Yes |
| `.projex/2611290001-branch-routes-log.md` | execution log | 94 | Yes (workflow) |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/rules.json` | values, effects, `enter_room` / `enter_floor` / `enter_final` / `floor_tail` / `spare` / `boss_appears`, status `cornered` | `:60-66`, `:357-361`, `:471-472`, `:594-601`, `:619-655`, `:661-663`, `:675`, `:681-689`, `:789-791` | Yes |
| `ExpeditionFramework/kit.json` | `side_passage`, gates, search offer, `appeared` hook, pin reset | `:52-53`, `:66-120`, `:138-140`, `:176-179`, `:271-275`, `:326-328` | Yes |
| `ExpeditionFramework/areas.json` | `branch` var, empty pools, HUD title case | `:192-193`, `:258-281`, `:296-303`, `:319-326` | Yes |
| `ExpeditionFramework/combat.json` | won-fight offer, branched searches, jackpot, `branch_out` | `:469-486` | Yes |
| `ExpeditionFramework/events.json` | `boss_away`, `branch_toll`, stranger, door | `:346-348`, `:365-408`, `:443-457`, `:743-747` | Yes |
| `Localization/{en,jp,zh}.csv` | +30 keys each | end of file | Yes |
| `sim.json` | `delver`, rows 58–60, tally, `expect.offered` | `:187-214`, `:360-371` | Yes |
| `tools/matched.py` | `EXCLUDED = {59: ...}` | `:15` | Yes |
| `docs/README.md`, `rules.md`, `set-pieces.md`, `extending.md`, `testing.md`, `balance.md` | side-passage mentions, re-measured balance | see diff | Yes |
| `.projex/2611290001-branch-routes-plan.md` | Status → In Progress → Complete, `Log:` | header | Yes (workflow) |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

Evidence from the execution log (ef-sim built from EF `main` `9ff6527`, tree rebased on `master` `0ddf045`, 2000 runs/row unless noted). `master` did not move before close, so no re-run was needed.

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 | V2, V4 | Pass | lint 0 errors / 31 warnings (= baseline); `side_passage` offered |
| C2 | V2 + reset present | Pass | `enter_room` reset in `rules.json`; in-game check is the user's |
| C3 | V3, V4, V5 | Pass | V3 `True True`; V5 `[1.0, 1.0, 1.0]` |
| C4 | V9, V4 | Pass | V9 `True`; no dead-end FAIL |
| C5 | V9, V4 | Pass | V9 `2`; texts resolve |
| C6 | V2, V4 | Pass | lint + run clean |
| C7 | V1 | Pass | `984 30`, exit 0 (13 keypad keys landed first; plan expected the first number to move) |
| C8 | V4, V5, V6, V7 | Pass (V7 on intent) | V4 exit 0; V6 `matched pairs: 20, excluded Annex rows: 1`, gate `+4.35 pp` (2000) / `+4.24 pp` (4000) PASS; V7 see Deviation 2 |
| C9 | V8 | Pass | `True`, `6` |
| C10 | V2, V10 | Pass (static) | `3`, `True`, `True` |
| C11 | V11 | Pass | `16 0.123 0.15` (4000 runs: 0.121, 0.09–0.14) |

Additional: `lint --strict` exit 1 with 0 errors / 31 warnings = `master`; `rumour_keys.py` 43 cards, 0/0/0; NE Release build 0 warnings / 0 errors to a scratch `InstallDir`, `Mods/` untouched, `bin/` `obj/` removed.

**Overall:** 11/11 criteria passed (C10 static by design; V7 accepted on intent by the orchestrator).

---

## Deviations from Plan

### Deviation 1: Sim row indices 58–60, `EXCLUDED` key 59
- **Planned:** rows 57–59, key 58 — with an explicit fallback if keypad-lockers' row landed first.
- **Actual:** keypad-lockers landed mid-execution (row 57 `coder`); rows 58–60, key 59.
- **Impact:** none; docs use real indices. 2611290020-branch-bosses-plan.md must use 58–60 / 59.

### Deviation 2: V7 literal check
- **Planned:** `Select-String 'WARN.*delver'` prints nothing.
- **Actual:** 7 lines `bots.delver[3,4,8,9,14,16,20] never picked` — rules copied from `greedy` that never fire on these three rows (greedy warns on the same, except 14 `strip`). `delver[22]` (`side_passage`) is not among them; V5 shows it fired on every pinned row.
- **Impact:** check's intent holds; accepted by the orchestrator. `testing.md` names index 22 as the one that must fire.
- **Recommendation:** future copied-bot checks should grep for the specific rule index.

### Deviation 3: Plan status committed on the branch
- Orchestrator forbade commits on the main checkout; `In Progress` was committed on the execution branch.

### Deviation 4: Doc rounding / wording
- `balance.md` table keeps its 0.5-rounding convention. `side-passages.md` reports the spared-enemy tip as "about one night in a hundred" for the simulated players (a measurement, not a rule).

---

## Issues Encountered

### Issue 1: Pinned branched nights are deadly in Annex / Foundry
- **Description:** rows 58–60 at 4000 runs (KO / cleared): Sump SMG 11.1 / 89.1; Annex SMG 78.0 / 22.9; Foundry SMG 81.8 / 19.1 (greedy on the known route: Annex 34.5 / 53.0, Foundry 42.0 / 43.0).
- **Severity:** Medium (design, not a defect)
- **Resolution:** none here — "death spiral by design" accepted in the plan's Risks; recorded in `docs/balance.md`. Balance call is the human's, not a close blocker.
- **Prevention:** revisit after 2611290020-branch-bosses-plan.md fills the pools and play-testing.

### Issue 2: `master` moved mid-execution
- **Resolution:** rebase in the worktree; CSV + `areas.json` conflicts resolved keeping both sides; checks re-run.

---

## Key Insights

**Rationale promoted:** `docs/side-passages.md` (rates, lure rule, who waits, death-spiral acceptance), `docs/testing.md` (rows 58–60, `delver[22]`, `EXCLUDED` 59), `docs/balance.md` (offer share, pinned-row KO/clear).

### Lessons Learned

1. **Plan for row-index drift** — Context: concurrent closes append `sim.json` rows. Insight: the plan's "read the real count and shift" instruction made the rebase mechanical. Application: keep that clause in every plan that adds sim rows.
2. **Measure offer share on counters before planning rates** — the revision (4) measurement (0.124) landed C11 in band on the first run (0.123); no tuning loop needed.

### Pattern Discoveries

1. **Opt-in area var + empty pools** — `branch: 1` plus empty `branch_trappers` / `branch_elites` lets the mechanic ship dormant-safe and lets a content plan switch it on without touching logic. Reuse for any per-area optional mechanic.

### Gotchas / Pitfalls

1. **Copied bots inherit "never picked" warnings** — a `greedy` copy warns on every greedy rule that does not fire on its rows; check for the one new rule index, not "no warnings".
2. **Append-only CSVs conflict on every concurrent close** — resolve as base's lines first, then the branch's, in identical order in all three files, then re-run V1.

### Technical Insights

- EF `cast` with an empty pool clears the role, so the recast-onto-`boss` guard (`max_hp > 0`) keeps the night's boss — no special empty-pool code needed.
- `&&` short-circuit keeps dice draws behind failed guards out of the stream (A2), so unbranched digests moved only by the new rolls at the five sources.

---

## Recommendations

### Immediate Follow-ups
- [ ] 2611290020-branch-bosses-plan.md: use rows 58 / 59 / 60 (Annex row 59 in `EXCLUDED`), add `delver` toll rules and toll ids to `expect.offered`.
- [ ] User judgment checks: lure vs accident lines (en/jp/zh), in-game night per area, feel of rates and branched rewards, Annex/Foundry pinned KO rates.

### Future Considerations
- Release coupling: ship after an EF build with `reroute` / `lose_found percent` / `run.found_held`.
- Watch `credits_found` on rows 58–60 (260 / 308 / 348) for unbounded `val.haul`; cap only if the numbers say so.

### Plan Improvements
- V7 should target `delver[22]` rather than any `delver` WARN.

---

## Related Projex Updates

### Documents to Update
| Document | Update Needed |
|----------|---------------|
| 2611290001-branch-routes-plan.md | Complete; `Completed` / `Walkthrough` / `Log` links; moved to `closed/` |
| 2611290001-branch-routes-log.md | Status Complete; moved to `closed/` |
| 2611290020-branch-bosses-plan.md | Dependent plan (Ready): Related Projex links this walkthrough; stays active |
| 2611290001-reroute-effect-plan.md | EF repo, already closed (EF `9ff6527`); no change here |
| 2611270440-ne-content-expansion-a-imagine.md, 2611270430-ne-content-expansion-b-imagine.md | Untracked in the main checkout, not on this branch; left as-is |

### New Projex Suggested
| Type | Description |
|------|-------------|
| Plan | (already exists) 2611290020-branch-bosses-plan.md — side-passage bosses, trappers on |

---

## Appendix

### References
- Commits squashed: `48918c8` start | `227ea0d` Step 1 | `7acf685` Step 2 | `cc4b404` Step 3 | `d08d496` Step 4 | `9115069` Step 5 | `cde3b32` complete.
- Base: `master` `0ddf045`. EF dependency: EF `main` `9ff6527`.
