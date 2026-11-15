# Walkthrough: Melee Model

> **Execution Date:** 2026-11-15
> **Completed By:** Claude Sonnet 5.5 (executor, audit, patch, close subagents)
> **Source Plan:** 2611151326-melee-model-plan.md
> **Parent:** 2611151326-melee-model-plan.md
> **Duration:** about 50 minutes of execution (14:00-14:50), plus audit and patch the same afternoon
> **Result:** Success

---

## Summary

NER's melee die and to-hit now come from a model over the facts EF reports on every weapon (`cells`, `reach`, `price`, `purposes`) plus one NER tag (`makeshift`), instead of EF's per-id `sides`/`bonus` table. Four `values` in `rules.json`, wiring in `combat.json` and `kit.json`, measured sim kits, and a README design section landed; every gate output matched the planner's dry run byte-for-byte. Nothing was played in the game.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| Model values, curated items (hatchet, stun gun), melee and equip wiring | Complete | `rules.json`, `combat.json`, `kit.json` hash-equal to the plan |
| Sim kits carry measured weapon facts | Complete | 8 `combat_knife` kits and `pack_baton`; sim knife is now d5 +1, same as the game |
| README `## Melee weapons` section and re-measured balance | Complete | Formulas, curated-number rules, 13-weapon table, updated testing/balance text |
| Gates and sign-off sheet for the human | Complete | Sheet is in the execution log; the human saw the balance moves before choosing "Build as planned" |

---

## Execution Detail

> Derived from git history (`master..projex/2611151326-melee-model`) and the execution log.

### Step 0: Worktree and preflight

**Planned:** Worktree on `projex/2611151326-melee-model`; verify base, EF HEAD, save main status.
**Actual:** Plan set In Progress on `master` (`8b06225`); worktree created; base unchanged since `09b1600`; EF `492d5cc` clean; main status saved (5 untracked idea docs).
**Deviation:** None.
**Files Changed (ACTUAL):** log only (`526ce19`).
**Verification:** `base-ok`, EF clean.
**Issues:** None.

### Step 1: Model values, curated items, melee and equip wiring

**Planned:** Copy three planned files from the dry run.
**Actual:** `rules.json`, `combat.json`, `kit.json` copied (`d8fa8b3`); sha256 equal to plan; `lint --strict` 0/0.
**Deviation:** Commit carries the log entry too (atomic log+step); trailer is `Projex: 2611151326-melee-model` because lint rejects the plan's `...-plan.md` form; co-author is Claude Sonnet 5.5.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | `item_stats`: stun_gun curated (`ne_sides 3`, `ne_bonus 1`), shiv/pipe `makeshift`, hatchet `ne_sides_adj 3`; values `melee_price`, `melee_sides`, `melee_bonus`, `melee_reach`, two comments |
| `ExpeditionFramework/combat.json` | Modified | Yes | Melee `order`, check `mod`, `swing_hit` sides read model values (3 lines) |
| `ExpeditionFramework/kit.json` | Modified | Yes | Auto-equip melee `order` reads model values (1 line) |

**Verification:** hashes, lint exit 0.
**Issues:** None.

### Step 2: Sim kits carry measured facts

**Planned:** `sim.json` kit props from measured facts.
**Actual:** `sim.json` copied (`3cb24af`), 9 insertions / 9 deletions, sha256 equal.
**Deviation:** None beyond the trailer note above.
**Verification:** hash.

### Step 3: README design section and measured numbers

**Planned:** README `## Melee weapons`, updated testing/balance/differences text.
**Actual:** `README.md` copied (`32d4b98`), 77 insertions / 17 deletions; checked section against the `rules.json` formulas.
**Deviation:** None.
**Verification:** hash; formulas, tie rule and 13-weapon table match.

### Step 4: Gates, comparison with the dry run, sign-off sheet

**Planned:** V1-V11 plus sign-off sheet.
**Actual:** All run, sims strictly one at a time (`ce4f29d` completes the plan and log). Every output hash equals the dry run.
**Deviation:** None. Long sims were moved to background after hitting the foreground timeout.
**Verification:** see below.

---

## Complete Change Log

> From `git diff --numstat master..projex/2611151326-melee-model`.

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `.projex/2611151326-melee-model-log.md` | Execution log with sign-off sheet | 85 | Yes |
| `.projex/2611151422-melee-model-execution-audit.md` | Audit of the execution (Verified) | 216 | No (post-plan audit) |
| `.projex/closed/2611151429-melee-model-rationale-comments-patch.md` | Patch for audit finding 1 | 55 | No (post-audit) |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/rules.json` | Model values and items; +4 comment lines from the patch | +17 / -2 | Yes (patch comments: No) |
| `ExpeditionFramework/combat.json` | Melee action reads model | +3 / -3 | Yes |
| `ExpeditionFramework/kit.json` | Auto-equip reads model | +1 / -1 | Yes |
| `sim.json` | Kit props carry facts | +9 / -9 | Yes |
| `README.md` | Melee weapons section, balance text | +77 / -17 | Yes |
| `.projex/2611151326-melee-model-plan.md` | Status and log link | +2 / -1 | Yes |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| 1. 5 files equal planned files | sha256 table | Pass | Log Steps 1-3, V1 |
| 2. Exactly those 5 files changed outside `.projex` | `git diff --name-only 09b1600..HEAD` | Pass | Log V2 |
| 3. `lint --strict` 0/0, exit 0 | EfSim lint | Pass | Log V3; audit re-ran it |
| 4. 2000 and 4000 run sims pass, hashes = dry run | EfSim run | Pass | `8c9959f8…49f8`, `a23b3e97…40cf`; audit reproduced the 2000 run |
| 5. Matched gate PASS at both counts | `tools/matched.py` | Pass | +3.65 / +3.69 vs bar +3.0 |
| 6. Rows 4, 12, 28, 29, 30, 49, 50, 51 byte-identical | compare vs `09b1600` | Pass | Log V8 |
| 7. Probe digests (model = curated twin, reach and ordering live) | probe, probe2 | Pass | Log V9, V10 hashes equal dry run |
| 8. README section and updated text | read against formulas | Pass | Step 3 |
| 9. Main checkout untouched | `git status --porcelain` | Pass | Same 5 untracked idea docs |
| 10. Sign-off sheet in log | inspection | Pass | Log "Sign-off Sheet" |

**Overall:** 10/10 passed. Not verified: any in-game behaviour.

---

## Deviations from Plan

### Deviation 1: Commit trailer and co-author
- **Planned:** `Projex: 2611151326-melee-model-plan.md`, co-author Opus 5.5.
- **Actual:** `Projex: 2611151326-melee-model` (lint-valid), co-author Sonnet 5.5.
- **Reason:** `commit-msg-lint` rejects the plan form; the handoff named Sonnet.
- **Impact:** None on content.
- **Recommendation:** Plan templates should show the lint-valid trailer form.

### Deviation 2: Log in step commits
- **Planned:** code-only paths per commit.
- **Actual:** each step commit also carries the log entry.
- **Reason:** atomic log-and-step rule in the execute spec.
- **Impact:** None.

### Deviation 3: Post-plan audit and patch
- **Actual:** An audit (Verified) found one Minor gap (rule 6: no rationale comment for the `max(1, ...)` floor and `reach >= 6` threshold). Patch `7bf6ebe` added four comment lines to `rules.json`; no expression changed, lint clean, 2000-run digest hash unchanged.

---

## Issues Encountered

### Issue 1: Sim runs exceeded the foreground timeout
- **Severity:** Low
- **Resolution:** Moved the 4000-run sim and one compare run to the background; all exit 0.
- **Prevention:** Run 4000-run sims in the background from the start.

---

## Key Insights

**Rationale promoted:** README `## Melee weapons` carries the model rationale; the two remaining code-level rationales went into `rules.json` comments via the patch.

### Lessons Learned

1. **Dry run then byte-compare makes execution cheap**
   - Context: the steps were hash-checked file copies.
   - Insight: with a planner dry run, execution reduces to verification, and output hashes make "no drift" a mechanical check.
   - Application: keep dry-run output hashes in the plan for data/balance plans.

### Gotchas / Pitfalls

1. **Trailer format in plan text**
   - Trap: the plan's `Projex:` trailer example fails `commit-msg-lint`.
   - Avoidance: use the filename minus `-{type}.md`.

### Technical Insights

- Game items carry no `makeshift` tag, so NER marks it per id; EF's `kinds` cannot isolate it.
- `ne_sides > 0` is the curation switch because an unset prop reads 0 and 0 is a legal bonus.

---

## Recommendations

### Immediate Follow-ups
- [ ] Human sign-off of the sheet in the log (item 6, Sump knife greedy clear +14.3 pp / KO -9.9 pp, was shown before the build).
- [ ] In-game spot check of melee numbers (not done).

### Future Considerations
- A guard sim row exercising the reach refund, stun baton, tazer or makeshift branches (audit finding 2; no committed row reaches them).
- Re-measure on any later melee change against the proposed bands in the log.

### Plan Improvements
- Use the lint-valid `Projex:` trailer and name the executing model in the co-author line.

---

## Related Projex Updates

### Documents to Update
| Document | Update Needed |
|----------|---------------|
| Plan | Marked Complete, walkthrough linked |
| Execution log | Moved to closed |
| `2611151422-melee-model-execution-audit.md` | Closed with the plan (findings 2 and 3 remain informational/future) |
| `2611151429-melee-model-rationale-comments-patch.md` | Already closed |

### New Projex Suggested
| Type | Description |
|------|-------------|
| Plan | Guard sim row for reach refund / stun branches |

---

## Appendix

### References
- Commits on the branch: `526ce19`, `d8fa8b3`, `3cb24af`, `32d4b98`, `ce4f29d`, `7bf6ebe`, `43303e1`; plan In Progress `8b06225` on `master`.
