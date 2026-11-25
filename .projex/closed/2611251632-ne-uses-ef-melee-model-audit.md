# Audit: NE uses EF melee model

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (audit subagent)
> **Parent:** 2611251512-ne-uses-ef-melee-model-plan.md
> **Related Projex:** 2611251512-ne-uses-ef-melee-model-plan.md, 2611251512-ne-uses-ef-melee-model-log.md

---

**Audit Date:** 2026-11-25 | **Work Period:** 2026-11-25 16:02-16:13
**Subject:** branch projex/2611251512-ne-uses-ef-melee-model (base master 2a42ca7a332406007dce00ebedd9e6b22fb99938, head d5fa5319b4ce09c32646cb5a8358635b9f6a6c91), not yet merged.

## Audit Summary

**Claim:** NE deletes its private melee model (melee_sides, melee_bonus, melee_price, the ne_* and makeshift entries) and reads the framework's model; every number and sim result NE plays is unchanged.

**Verdict:** Verified

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:** none above Minor.
1. rules.json comment above melee_reach is circular and does not say why the rush refund stays NE's own.
2. NE declares no minimum framework version; it breaks on a framework without the model.
3. docs/melee.md repeats the framework's formula table.

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|---|---|---|---|
| Model values and curated entries removed from rules.json | diff: melee_price/sides/bonus, stun_gun ne_sides/ne_bonus, shiv/pipe makeshift, hatchet ne_sides_adj gone | ✓ | melee_mod and melee_reach kept |
| 3 reads in combat.json and 1 line (2 reads) in kit.json repointed | diff | ✓ | git grep finds no val.melee_sides/val.melee_bonus left outside the namespaced form |
| No ne_sides, ne_bonus, melee_price or makeshift tag left | git grep of the worktree | ✓ | remaining hits: prose in docs/melee.md and loot table name makeshiftWeaponTable |
| Lint identical | re-run: 32 lines both, "0 error(s), 31 warning(s)" | ✓ | |
| run 2000 and 4000 byte-identical | re-run: cmp same, sha256 aca716f64d94 and 7c1791f36ab5 | ✓ | one "all checks passed" each |
| matched.py identical, 2000 and 4000 | re-run: cmp same, 43 lines each | ✓ | |
| 14-weapon probe identical | re-run with the plan's mkprobe.py: 188 lines, cmp same, sha 48089fb40881 | ✓ | |
| Framework curates what NE dropped | EF main.json at f08d943: glass_shard_shiv and pipe_weapon bonus_adj -1, hatchet sides_adj 3, stun_gun sides 3 bonus 1 | ✓ | |
| Audited EF branch equals EF main | git diff --stat d39093b..f08d943 (non-.projex) empty | ✓ | the squash merge landed the same tree |
| docs/rules.md unchanged, row in docs/extending.md | diff | ✓ | deviation is correct |
| README.md reworded in two places | diff | ✓ | both rows now true |

## Independent Before/After Evidence

Built from git archive, not the executor's scratch: EF before = adaf14baf79023c7ca9c3b77922f92fe342e79bc, EF after = d39093b157344953bf47bb3969e48e0bf48fe086 (Release build of tools/EfSim, no install), NE before = 2a42ca7 archive, NE after = git archive of this branch head. Before = ef-sim(EF before) on NE before; after = ef-sim(EF after) on NE after. Ran lint, run --runs 2000 and 4000 --digest --tally, tools/matched.py on both, and the probe (14 weapons, 56 rows). All exit codes 0; all six outputs cmp-identical. The hashes equal the ones the executor logged, so the claims reproduce.

## Objective Verification

### Objective 1: NE reads the framework model, keeps its own rush refund

**Evidence:** rules.json, combat.json, kit.json diff. **Actual:** melee action order, check mod and swing_hit sides, and the auto-equip order all read val.expedition_framework.melee_sides and melee_bonus; melee_mod and melee_reach stay and still add to the framework bonus in the check. **Verification:** ✓. **Issues:** none.

### Objective 2: numbers unchanged

**Verification:** ✓ (above). Equivalence check by hand: old bonus clamped makeshift inside the clamp; the framework applies bonus_adj after the clamp. For the shiv (purposes 0, price 8) and the pipe (purposes 0, price 15) the clamp does not bind in either form, so both give -1. Only these two ever carried makeshift.

### Objective 3: docs state current behaviour

**Verification:** ✓. No changelog wording in the added doc lines; the framework's items page has the Melee numbers section the doc points to.

## Code/Implementation Inspection

### ExpeditionFramework/rules.json, combat.json, kit.json

**Claimed:** delete the model, repoint reads. **Actual:** exactly that — Quality: High.

**Issues Found:**
- values comment above melee_reach: "the framework's melee model (the die and the bonus it reads from expedition_framework)" is circular — Severity: Low

**Undocumented:** none. Changed files match the log's V10.

**Metrics:** Readability High | Test Coverage: via sim (see Testing) | Technical Debt: None

## Testing Validation

**Coverage:** the sim covers every area and bot and the probe covers 14 weapon fact sets, including a mod weapon, on the sump and annex only (not the foundry). Edge cases: the curated paths (hatchet adj, stun gun override, shiv/pipe adj) are in the probe; the executor's control (hatchet adj 3 to 2) showed the probe is sensitive, which I did not repeat.
**Execution:** all pass, no flaky tests seen (outputs deterministic by seed).
**Missing:** the game itself (ef-sim has no real inventory); the plan lists a human game check as optional.
**Quality Issues:** none.

## Documentation Audit

**Completeness:** Complete — melee.md, extending.md (example, bullets, patch table) and README rows updated.
**Accuracy:** Yes. docs/melee.md weapon table numbers equal the framework's own table. Example item_stats in extending.md uses the new names.
**Quality:** High. docs/melee.md repeats the formula table of the framework's items page and omits the max(1, ...) floor, so the two can drift (Low).

## Source Hygiene

**Scope:** Diff only (2a42ca7..d5fa531, .projex excluded).

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| 6 vacuity | rules.json values.melee_reach comment | "the die and the bonus it reads from expedition_framework" | Low |

**Rule 6 gaps:** none. The surviving comments keep the 6 = long-weapon line rationale; the rush-refund comment says why NE owns it.
**Rule 6 vacuity:** the sentence above names no rejected alternative or constraint; the line after it does.
**Rationale promotion:** the walkthrough is not written yet (close not run); the rationale for the framework curating the shiv, pipe, hatchet and stun gun lives in the framework's main.json comments and docs/melee.md, so none needed on the NE side.
**Commit composition** (informational): 4 landed commits. Code-bearing commit 70b9ad2 and docs commit 180272c carry the Projex trailer; 58342c8 and d5fa531 touch only .projex files (exempt). Step subjects keep the "projex: step" form, which is allowed for ephemeral step commits; 180272c is typed docs(melee).
**Violations:** None.

**Trailer survival on master:** 5/30 recent commits carry a Projex: trailer — OK, the channel is alive (older history predates the convention).

## Gap Analysis

### Promised But Not Delivered
None.

### Undocumented Issues
| Issue | Severity | Affects |
|---|---|---|
| manifest.xml lists expedition_framework as a prerequisite with no minimum version; a framework without the model leaves NE reading missing values | Low | players on old framework builds (unreleased mods) |
| The makeshift tag is no longer read by anything; another pack that set it gets no effect | Low | none today, intentional per EF's rejected-tag comment |

### Unhandled Edge Cases
- A weapon with makeshift grade from another pack gets no step off; it must set bonus_adj -1 itself. Documented in melee.md.

## Quality Assessment

### Completeness: High
**Strengths:** all objectives and success criteria met; deviations recorded.
### Correctness: High
**Works:** reads, order, equip, curated entries: Yes.
**Bugs:** none found.
### Code Quality: High
**Concerns:** one circular comment. **Tech Debt:** None.
### Value Delivered: High
**Intended:** one model, pack overrides. **Actual:** NE has no private copy, identical output, and pack authors use the same sides/bonus/sides_adj/bonus_adj names everywhere.

## Open Findings

### Undocumented Discoveries
- Changes: none beyond the log. Problems: none. Workarounds: bonus_adj -1 on two ids for the makeshift grade — acceptable, the game reports no fact for it.

### Impact Analysis
- Downstream: NE now needs the framework main (f08d943 or later, already on EF main). Future: any pack's balance tweak is one item_stats entry. Blocked: a per-pack change of the model itself must patch expedition_framework:values.
- Risks: formula change in the framework moves NE numbers — Likelihood: Low; the probe rerun catches it.

### Improvements
- Could be better: link instead of repeat the formula table in docs/melee.md.

## Stakeholder Impact

| Stakeholder | Promised | Reality | Impact |
|---|---|---|---|
| Player | same numbers | same numbers (sim identical) | Neutral |
| Pack author | one set of override names | sides, bonus, sides_adj, bonus_adj | Positive |

## Findings

### Critical (Must Address)
None.

### Significant (Should Address)
None.

### Minor (Nice to Fix)
- **Circular comment above values.melee_reach** in rules.json → state only that NER owns the rush refund, or drop the sentence.
- **No minimum framework version** in manifest.xml → note in the merge order (framework first, done) or add one if the loader supports it.
- **docs/melee.md duplicates the framework formula table** → optional; point to the framework page.

### Positive
- Byte-identity reproduced independently from git archives with the same hashes the executor reported.
- The audited framework branch tree equals the merged main.
- Docs carry current behaviour only.

## Recommendations

**Immediate:** none required before merge.
**Future:** rerun the probe whenever the framework's melee values change.
**Process:** none.

## Final Verdict

**Status:** Accept

**Overall Assessment:**
- Completeness: High
- Correctness: High
- Quality: High
- Value: High

**Conditions:**
- [ ] None

**Sign-off:** Yes — claims reproduce, numbers identical, no defects beyond Low wording notes.
