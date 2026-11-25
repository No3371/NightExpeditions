# Walkthrough: Night Expeditions reads the framework's melee model; private model and ne_* names go

> **Execution Date:** 2026-11-25
> **Completed By:** Sonnet 5.5 (execute-projex, worktree mode); closed by Sonnet 5.5 (close-projex)
> **Source Plan:** 2611251512-ne-uses-ef-melee-model-plan.md
> **Parent:** 2611251512-ne-uses-ef-melee-model-plan.md
> **Duration:** about 11 minutes of execution (16:02 to 16:13), plus audit
> **Result:** Success

---

## Summary

NE deleted its private melee model (`melee_sides`, `melee_bonus`, `melee_price`, the `ne_*` curated entries and the `makeshift` tag) and now reads Expedition Framework's model through `val.expedition_framework.melee_sides` and `melee_bonus`. NE keeps its own rush refund (`melee_reach`), `melee_mod`, the d20 check and the non_lethal tags. Lint, 2000 and 4000 run digests, `matched.py` and a 14-weapon probe are byte-identical before and after, reproduced independently by the audit (verdict Verified, Accept). The EF side is on EF main as f08d94317a4151d0b3766854907b706a0b41cb0a.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| SC1 Model values, ne_*/makeshift entries gone; melee_mod, melee_reach, non_lethal kept | Complete | rules.json -13/+3 |
| SC2 Reads repointed (combat.json 3, kit.json 1 line / 2 reads) | Complete | nothing else in those files, sim.json untouched |
| SC3 Lint identical | Complete | 0 error(s), 31 warning(s), exit 0 |
| SC4 Run 2000/4000 and matched.py identical | Complete | sha256 prefixes aca716f64d94 and 7c1791f36ab5 |
| SC5 Probe identical | Complete | 188 lines, sha256 prefix 48089fb40881; control (hatchet sides_adj 3 to 2) differed in 12 rows |
| SC6 Docs state current behaviour | Complete | melee.md, extending.md, README.md |
| SC7 Main checkout untouched | Complete | status identical before and after |

---

## Execution Detail

### Step 1: Worktree, pins, baseline

**Planned:** Worktree from master, pin NE_BASE, build ef-before and ef-after, capture baseline outputs.
**Actual:** NE_BASE = 2a42ca7a332406007dce00ebedd9e6b22fb99938. ef-before = EF adaf14baf79023c7ca9c3b77922f92fe342e79bc (pristine copy), ef-after = EF branch head d39093b157344953bf47bb3969e48e0bf48fe086 (built from git archive, no install). Baseline: lint, run 2000, run 4000, matched.py x2, 14-weapon probe; all exit 0.
**Deviation:** The plan was committed to master (4dd8025) and its status set In Progress (2a42ca7) first, orchestrator-approved. Both EF sides share the base adaf14b, which includes the concurrent spawn/cast patch; hashes still equal the planner dry run pinned to 3cbf917.
**Files Changed:** none (commit 58342c8, log only).
**Verification:** V0.

### Step 2: rules.json and the reads

**Planned:** Drop the private model and curation; repoint reads.
**Actual:** rules.json lost `melee_price`, `melee_sides`, `melee_bonus`, their comments, `stun_gun` ne_sides/ne_bonus, `makeshift` on shiv and pipe, `ne_sides_adj` on hatchet; comment above `melee_reach` reworded. combat.json (3 reads) and kit.json (1 line) read `val.expedition_framework.*`. Edited with a CRLF-preserving script.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | +3/-13 |
| `ExpeditionFramework/combat.json` | Modified | Yes | +3/-3 |
| `ExpeditionFramework/kit.json` | Modified | Yes | +1/-1 |

**Verification:** V1, V2, V3 clean; lint with ef-after 0 errors, 31 warnings; non_lethal 3 = 3.
**Deviation:** None. Commit 70b9ad2.

### Step 3: Docs

**Planned:** melee.md, extending.md, rules.md, README.md.
**Actual:** melee.md (+37/-31) names the framework's model and the `val.expedition_framework` reads, keeps `melee_reach` as a one-row table, drops the Framework's table column and ne_* annotations; extending.md (+5/-5) item_stats example and bullets use sides/bonus/sides_adj/bonus_adj, makeshift bullet gone, patch-table row names the framework's melee values; README.md two rows reworded.
**Deviation:** docs/rules.md was not edited: the patch table is in docs/extending.md (section Where the numbers live), and rules.md's rush-rule line stays. README.md was edited (plan allowed). Commit 180272c (the first attempt was rolled back by the commit linter for a missing body, redone with a body).
**Verification:** V9 clean (no changelog words), J1.

### Step 4: After-run and identity

**Planned:** Re-run everything against ef-after and compare.
**Actual:** All outputs byte-identical to baseline (V4 to V7), control differs (V8), changed files per V10 only, main checkout status identical (V12), worktree clean (V13). Commits d5fa531 (completion) and 6d650d3 (audit).
**Deviation:** None.

---

## Complete Change Log

> Derived from `git diff --numstat master..projex/2611251512-ne-uses-ef-melee-model`.

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `.projex/2611251512-ne-uses-ef-melee-model-log.md` | Execution log | 52 | Yes |
| `.projex/2611251632-ne-uses-ef-melee-model-audit.md` | Audit (Verified, Accept) | 184 | Audit of this plan |
| `.projex/closed/2611251512-ne-uses-ef-melee-model-walkthrough.md` | This walkthrough | - | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/rules.json` | model values, ne_*/makeshift entries removed | +3/-13 | Yes |
| `ExpeditionFramework/combat.json` | 3 reads repointed | +3/-3 | Yes |
| `ExpeditionFramework/kit.json` | equip order reads repointed | +1/-1 | Yes |
| `docs/melee.md` | describes use of the framework's model | +37/-31 | Yes |
| `docs/extending.md` | item_stats example, bullets, patch row | +5/-5 | Yes |
| `README.md` | two rows reworded | +2/-2 | Yes (optional) |
| `.projex/2611251512-ne-uses-ef-melee-model-plan.md` | status, links | +2/-1 | Yes |

### Files Deleted
None.

### Planned But Not Changed
| File | Planned Change | Why Not Done |
|------|----------------|--------------|
| `docs/rules.md` | Patch table row | The patch table lives in docs/extending.md; that row was changed instead |

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| SC1 | V1, V11 grep and count | Pass | no matches; non_lethal 3 = 3 |
| SC2 | V2, V3, V10 | Pass | combat 3 / kit 1 line; only planned files changed |
| SC3 | V4 diff | Pass | identical, exit 0 |
| SC4 | V5, V6 cmp/diff | Pass | aca716f64d94, 7c1791f36ab5; matched 43 lines each |
| SC5 | V7, V8 | Pass | 48089fb40881; control differs in 12 rows |
| SC6 | V9, J1 | Pass | no changelog wording in added doc lines |
| SC7 | V12 | Pass | main status unchanged |

**Overall:** 7/7 criteria passed. The audit rebuilt EF before (adaf14b) and after (d39093b) from git archives and reproduced every hash independently. EF branch tree d39093b equals EF main f08d943 outside .projex.

---

## Deviations from Plan

- **rules.md not edited:** the patch table is in extending.md; row changed there. No impact.
- **Plan committed before execution:** orchestrator-approved; no impact.
- **EF baseline included the concurrent combat patch:** both sides share it; identity unaffected.

---

## Issues Encountered

- **Large command output replaced by a search stub** (tool hook): worked around by printing less per call. Low.
- **Sandbox refused an rm -rf of a scratch dir:** a fresh name was used for the control copy. Low.
- **Commit linter rolled back the first docs commit** (body missing): redone with a body. Low.

---

## Key Insights

**Rationale promoted:** none needed. The reasons for the framework curating the shiv, pipe, hatchet and stun gun live in the framework's main.json comments and docs/melee.md.

### Lessons Learned
1. **Pin both sides of a stacked change.** Pinning ef-before, ef-after and NE_BASE by full SHA made the identity proof independent of concurrent EF patches.

### Gotchas / Pitfalls
1. **makeshift clamp order:** the old model applied the makeshift step inside the clamp, the framework applies bonus_adj after it. For the shiv and pipe the clamp never binds, so both give -1; another weapon with a binding clamp would differ.

---

## Recommendations

### Immediate Follow-ups (open; the three Minor audit findings, not patched in this close)
- [ ] Circular comment above `values.melee_reach` in rules.json ("the die and the bonus it reads from expedition_framework"): state only that NE owns the rush refund, or drop the sentence.
- [ ] manifest.xml lists expedition_framework as a prerequisite with no minimum version: NE breaks on a framework without the model; add a minimum if the loader supports one, otherwise keep the merge order (framework first).
- [ ] docs/melee.md repeats the framework's formula table and omits its max(1, ...) floor, so the two can drift: link to the framework page instead.

### Future Considerations
- Rerun the 14-weapon probe whenever the framework's melee values change.
- Optional human game check (J2) was not run: ef-sim models no real inventory.

---

## Related Projex Updates

### Documents moved to closed/ with this close
| Document | Update |
|----------|--------|
| 2611251512-ne-uses-ef-melee-model-plan.md | Complete, linked here |
| 2611251512-ne-uses-ef-melee-model-log.md | Complete |
| 2611251632-ne-uses-ef-melee-model-audit.md | Resolved by this plan (Verified, Accept) |

### New Projex Suggested
| Type | Description |
|------|-------------|
| Patch | The three Minor audit findings above |

---

## References
- EF side: f08d94317a4151d0b3766854907b706a0b41cb0a on EF main (plan 2611251512-melee-model-in-ef-plan.md in the EF repo)
- NE_BASE 2a42ca7a332406007dce00ebedd9e6b22fb99938; branch commits 58342c8, 70b9ad2, 180272c, d5fa531, 6d650d3
