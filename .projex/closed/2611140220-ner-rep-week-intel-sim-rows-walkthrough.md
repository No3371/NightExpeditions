# Walkthrough: NER Reputation, Week and Intel Sim Rows + README Fixes

> **Execution Date:** 2026-11-14
> **Completed By:** Claude Sonnet 5.5 (execute, audit-patch, close); plan by Claude Opus 5.5
> **Source Plan:** 2611140220-ner-rep-week-intel-sim-rows-plan.md
> **Parent:** 2611140220-ner-rep-week-intel-sim-rows-plan.md
> **Duration:** ~1h20 (02:30 execute → ~03:50 close, incl. audit and fix patch)
> **Result:** Success

---

## Summary

NER's hand-run scratch-copy checks are now committed `sim.json` rows: six planned rows (seeds 2009–2014) plus two rows (2015, 2016) added by the audit-condition patch, so NER has 39 rows, the first 31 byte-identical to the pre-change table. README status and testing text corrected to match. Pure data + docs; no NER content, `src/` or balance change. Audit verdict: Accept with Conditions; the condition (row 2013 did not test week rollover) was met by the patch.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| Rep-band, intel-card, one-sign-faction rows (2009–2012, 2014) | Complete | bounds as planned; none loosened |
| Week rollover / weekly budget / 200 cap covered | Complete | row 2013 alone was vacuous (audit); rows 2015, 2016 added and mutation-checked |
| README status + testing text accurate | Complete | "in the game", row groups, `--runs 4000` note; patch fixed "last eight" and the band-read wording |

---

## Execution Detail

### Step 0: Worktree + Baseline

**Planned:** EF dependency check, worktree, baseline run (31 rows).
**Actual:** EF `main` @ `6b99edf` has the `days` key; worktree `.projexwt/2611140220-ner-rep-week-intel-sim-rows`; A-1 verified (`rep_settle` in `rules.json` zeroes `run.rep_out` for a gain when `arg.cur >= 100`). Baseline: 31 `ne_` rows, `all checks passed`, identical to the pre-EF-change baseline.
**Deviation:** None.
**Verification:** run exit 0, 31 rows. **Issues:** none.

### Step 1: Rows (`sim.json`)

**Planned:** six rows appended, seeds 2009–2014.
**Actual:** appended verbatim (CRLF kept, trailing comma added): Annex +80/-80 intel rows (2009, 2010), Sump lower 150 carried (2011), Sump lower -80 (2012), Annex `days` from day 6 (2013), Foundry `days` carried (2014).
**Deviation:** None. A-2 held (Foundry upper `min: 1` passed).
**Verification:** `lint --strict` 0/0; `run --runs 4000` 37 rows, no FAIL, first 31 identical.

### Step 2: README

**Planned:** status line, rewrite of memory-row paragraph, balance-table first line.
**Actual:** as planned; rows 2006–2008 and the careful/greedy/finisher bots re-read, text matched the data. First CRLF-unaware replace failed with no write; re-run CRLF-aware.
**Deviation:** None. **Verification:** V4 grep 0.

### Step 3: Commit

**Planned:** one commit.
**Actual:** `abbf223` (rows + README + log) `test(sim): rows for reputation bands, map cards and week rollover`; `41bc6ff` plan/log completion. Subject shortened (72-char lint); `Projex:` trailer without `-plan.md`; log in the same commit.
**Deviation:** subject and trailer form only.

### Audit (2611140329-ner-rep-week-intel-sim-rows-audit.md)

Accept with Conditions. Mutation testing showed row 2013 passed with the weekly reset removed, divisor `/7` → `/700`, or the `200 - spent` cap removed. Condition: strengthen 2013 or soften the README.

### Fix patch (2611140420-ner-rep-week-rows-fix-patch.md; `04fe077`, `406c352`)

Row 2013's `rep_week min 1` kept as a multi-week smoke; its four `max 200` clauses dropped. Row 2015 (Annex, day 14, seeded `rep_gain_upper` 150, carry) expects `rep_week` exactly 2 and `rep_gain_upper` 0. Row 2016 (day 0, seeded lower/security gains 150) expects `rep_week` 0 and both gains in 150..200. Each mutation caught (reset removed → 2015; divisor → 2015; cap removed → 2016 and older rows; `rep_week` set deleted → 2013 and 2015). README "last eight", 2013/2015/2016 text, and "in-run standing reads are played but not asserted".

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611140220-ner-rep-week-intel-sim-rows` (before the close commit): 5 files, +180/-25.

### Files Created
| File | Purpose | In Plan? |
|------|---------|----------|
| `.projex/2611140220-ner-rep-week-intel-sim-rows-log.md` | execution log | Yes (workflow) |
| `.projex/closed/2611140420-ner-rep-week-rows-fix-patch.md` | audit-condition patch record | No (post-audit) |
| `.projex/closed/2611140329-ner-rep-week-intel-sim-rows-audit.md` | audit | No (post-execution) |
| `.projex/closed/2611140220-ner-rep-week-intel-sim-rows-walkthrough.md` | this record | Yes |

### Files Modified
| File | Changes | In Plan? |
|------|---------|----------|
| `sim.json` | +8 rows (seeds 2009–2016); 2013 `expect` trimmed by patch | Yes (6 rows), patch (2) |
| `README.md` | status line; row-paragraph rewrite; balance-table note; patch corrections | Yes |
| `.projex/2611140220-ner-rep-week-intel-sim-rows-plan.md` | Complete, Completed/Walkthrough/Log links | Yes |
| `.projex/2611140152-ef-ner-next-steps-proposal.md` | walkthrough in Related Projex; Progress line (A, B1, F done) | Yes (close) |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| SC1 first 31 rows identical | diff vs `ner-before.txt` (post-EF `6b99edf`) | Pass | byte-identical, re-checked after patch (and after merge, see Close) |
| SC2 all checks passed, row count | `ef-sim run --runs 4000` | Pass | 37 rows at execution; 39 after patch; `all checks passed` |
| SC3 lint strict 0/0 | `ef-sim lint --strict` | Pass | 0 error(s), 0 warning(s) |
| SC4 no loosened expectation | review of diff + audit | Pass | all six rows passed first run; 2013's vacuous clauses removed, not loosened |
| SC5 README matches `sim.json` | grep + judgment + audit | Pass | stale phrases 0; patch corrected row count to "eight" |

**Overall:** 5/5. SC2's "37 rows" became 39 by the patch.

---

## Deviations from Plan

1. Commit subject shortened; trailer `Projex:` uses the filename minus `-plan.md`; log in the step commit.
2. Rows 2015 and 2016 added after the audit (plan listed six). Reason: row 2013 could not detect week-rule regressions. Impact: +2 rows (39 total), README count "last eight".
3. The audit's suggested short `days` row was dropped: a `days` row's `rep_week` depends on `--runs` (`--runs` overrides every row). The exact-week test is a non-`days` row on fixed `game.day: 14`.

---

## Issues Encountered

- README is CRLF though `grep -c $'\r'` printed 0 under Git Bash; first scripted replace aborted without writing. Low severity; match CRLF-aware.

---

## Key Insights

**Rationale promoted:** none needed (data and README only; README already carries the row descriptions).

### Lessons Learned

1. **A passing new row proves nothing until mutation-tested.** Row 2013 passed on the first run yet detected none of the three rules it named. Application: mutate the rule (remove reset, change divisor, drop cap) in a scratch copy before accepting a regression row.
2. **`days` rows are run-count dependent.** `--runs` overrides every row, so exact values in `days` rows (e.g. `rep_week`) shift with it. Fixed-day non-`days` rows give count-independent exact expectations.

### Gotchas

- CRLF files in Git Bash: verify line endings with `file`, not `grep $'\r'`.

---

## Recommendations

### Immediate Follow-ups (audit Minors, not blocking)
- [ ] No boundary test at exactly ±50 (rows use ±80/150).
- [ ] In-run band reads (patrol lax/hunting, DC 5/12, peddler friendly/cold) are played but not asserted.
- [ ] README balance-table first line is very long.
- [ ] In-game confirmation of intel `when` on `game.rep.*` (proposal's pending item).

### Future Considerations
- Track C (text params) refactor acceptance now includes these 8 rows in the identical-table gate. Tracks C, D, E remain open in the source proposal.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611140220-ner-rep-week-intel-sim-rows-plan.md | Complete; moved to closed |
| 2611140220-ner-rep-week-intel-sim-rows-log.md | Complete; moved to closed |
| 2611140329-ner-rep-week-intel-sim-rows-audit.md | Accept with Conditions, condition met by the patch; moved to closed |
| 2611140420-ner-rep-week-rows-fix-patch.md | already closed |
| 2611140152-ef-ner-next-steps-proposal.md | stays In Progress; walkthrough linked; A, B1, F noted done (C, D, E remain) |
| 2611140132-ef-ner-capability-boundaries-explore.md | parent of the open proposal; untouched |

---

## Appendix

### References
- Commits: `abbf223`, `41bc6ff`, `04fe077`, `406c352` on `projex/2611140220-ner-rep-week-intel-sim-rows`; base `b462688`.
- ef-sim from EF `main` @ `6b99edf`.
