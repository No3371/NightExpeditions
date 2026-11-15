# Audit: melee-model execution

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (audit)
> **Parent:** 2611151326-melee-model-plan.md
> **Related Projex:** 2611151326-melee-model-plan.md | 2611151326-melee-model-log.md
> **Audit Date:** 2026-11-15 | **Work Period:** 2026-11-15 14:00-14:50
> **Subject:** branch `projex/2611151326-melee-model` (`8b06225..ce4f29d`), 4 commits after base

---

## Audit Summary

**Claim:** Melee die and to-hit come from the game's weapon facts (cells, reach, price, purposes) via 4 `values` in `rules.json`, with `ne_sides`/`ne_bonus`/`_adj` curation; combat, equip, sim kits and README updated; all gates pass with outputs identical to the planner dry run.

**Verdict:** Verified

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. No finding blocks sign-off. Balance move (Sump knife rows > 5 pp) still needs the human's sign-off per the log sheet; not an execution defect.
2. Nothing was run in the game: facts-to-tag wiring (`makeshift` via `item_stats`) is proven in ef-sim only (Low).
3. `rules.json` rationale comments omit the `max(1, …)` floor, clamp bounds and reach >= 6 threshold (Low, rule 6).

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| 5 files equal planned hashes | re-ran `sha256sum` in worktree: README `47004337…`, sim `b45bbb9b…`, rules `19986206…`, combat `2fe67f17…`, kit `52c8a76b…` | ✓ | all match plan § Expected Results |
| Diff touches exactly those 5 files (+ `.projex`) | `git diff --stat master..HEAD`: 7 files = 5 + log + plan | ✓ | |
| lint --strict 0/0 | re-ran EfSim `--no-build` lint: `0 error(s), 0 warning(s)`, exit 0 | ✓ | |
| 2000-run sim exit 0, hash = dry run | re-ran to audit scratch: exit 0, sha256 `8c9959f80e012da1…` = plan | ✓ | independent rerun |
| 4000-run, matched, probe, probe2 hashes = dry run | executor evidence files in scratch `exec/` hashed: `a23b3e97…`, `922e47ff…`, `bd622254…`, `a29488d7…`, `3bb016f6…` all equal plan | ✓ | evidence hashed, not rerun (4000 not rerun; 2000 is the same code path) |
| Matched gap +3.65 / +3.69, bar +3.0 | `matched-*.txt` hashes equal plan's, which record those values | ✓ | |
| Model values equal README table for all 13 weapons | recomputed from `melee-facts.txt` with the `rules.json` formulas (integer division, clamps, makeshift tag, curated stun gun, hatchet +3): 13/13 match README per-weapon table | ✓ | e.g. box cutter d4 -2, stun baton d6 +1, machete d9 +1 |
| Sim knife now matches game (d5 +1) | sim.json combat_knife props 5/5/1/75 → (5+10+2)/3 = 5, bonus 1-0+0 = +1 | ✓ | |
| `pack_baton` unchanged (d6 +2) | facts 6/5/2/300/0 → sides 6, bonus 1+1 = 2 | ✓ | |
| Main checkout untouched | log V11; worktree `git status` clean; only the new audit file untracked | ✓ | audit doc is auxiliary |

---

## Objective Verification

### Objective 1: Model values, curated items, melee and equip wiring
**Evidence:** `combat.json`, `kit.json`, `rules.json` diff.
- Actual: `melee_sides`, `melee_bonus`, `melee_price`, `melee_reach` added; melee `order`, `check.mod`, `swing_hit.sides` and kit equip `order` read `val.melee_*` instead of `item.sides`/`item.bonus`; `item_stats` gain `ne_sides` (stun gun), `ne_sides_adj` (hatchet), `makeshift` tags (shiv, pipe).
- Missing: none.
- Quality: High. Verification: ✓

### Objective 2: Sim kits carry measured facts
**Evidence:** `sim.json` diff: 8 knife props + `pack_baton` props. Verification: ✓. Quality: High.

### Objective 3: README section and measured numbers
**Evidence:** `## Melee weapons` section: formulas, curation rules, 13-row table (verified against recomputation above), balance text re-measured. Verification: ✓. Quality: High.

### Objective 4: Gates and sign-off sheet
**Evidence:** log Step 4, scratch `exec/` outputs, audit reruns of lint and 2000 sim. Sheet present with 9 rows plus proposed bands. Verification: ✓.

---

## Code/Implementation Inspection

### `rules.json` values
**Claimed:** 4 model values + curation. **Actual:** as claimed — Quality: High.
- Rationale comment for not reading `item.sides`/`item.bonus` names the rejected alternative and why (framework gives every melee weapon `sides`) — good.
- `melee_sides` `max(1, …)` floor is reachable only via negative `ne_sides_adj`; unexplained — Low.
- `melee_reach` threshold 6 and the bounds 3..12 / -2..2 have no comment in `rules.json` (README documents them) — Low.

### `combat.json` melee action / `kit.json` equip
`order` expression uses `-val.melee_sides - val.melee_bonus`, equip uses `10000 - val.melee_sides - val.melee_bonus`: consistent with each other; probe2 proves equip reads the model. No stray `item.sides`/`item.bonus` reads left in NER data (grep of diff; README mentions them only as the thing not read).

**Undocumented:** none. Only deviation from plan text: commit trailer form and log files inside step commits (see Source Hygiene).

---

## Testing Validation

**Execution:** lint 0/0 (rerun); 2000 sim exit 0, byte-identical to dry run (rerun). 4000, matched, probes verified by hashing the executor's output files.
**Coverage:** probe covers all 13 weapons (facts vs curated twin digest-equal), reach refund, tie order, equip order; byte-identical rows (4, 12, 28-30, 49-51) show unaffected paths unchanged.
**Missing:** in-game run (J2, human); no sim row carries a stun baton, tazer, crowbar rush or `makeshift` weapon in a committed row, so those model branches are covered by the scratch probe only, not by a committed `expect`.
**Quality Issues:** the committed `expect` on `runs[26]` (`memory.rival_won` >= 25) was set under the d4 sim knife; with the game's real d6 knife it would fail (22) — a threshold fragile to knife strength (disclosed in the README/plan, not a defect of this work).

---

## Documentation Audit

**Completeness:** Complete. **Accuracy:** Yes — table recomputed, matches. **Quality:** High. README wording that `purposes`/`makeshift` explain the model is consistent with `rules.json`.

---

## Source Hygiene

**Scope:** Diff only (`master..projex/2611151326-melee-model`, excluding `.projex`)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| — | — | no violations of rules 1-5: comments cite the shipped README by section ("See README "Melee weapons""), which rule 1 allows; no `file:ln`, no plan labels, no changelog narration | — |

**Rule 6 gaps** (non-obvious change, no rationale comment):
- `values` → `melee_sides` — `max(1, …)` floor — a reader cannot tell why 1 and not 3 (the model clamp) — Low.
- `values` → `melee_reach` — threshold `reach >= 6` and refund of 1 of the 2-point rush penalty — the choice only lives in README/plan — Low.

**Rule 6 vacuity:** none. The `melee_*` comment names the rejected alternative (reading `item.sides`).

**Rationale promotion:** README `## Melee weapons` carries formulas, the sides-not-read reason and the hatchet/stun gun curations — supported by diff. Reach-threshold rationale (why 6, why 1) is partly missing in README ("a long weapon gets 1 of it back") — adequate.

**Commit composition** (informational — fix forward): 3 landed code commits checked — typed subject [3/3] (`feat(combat)`, `test(sim)`, `docs(readme)`) | type matches diff [3/3] | `Projex:` trailer [3/3]
**Violations:** None to fix. Notes: trailer value is `2611151326-melee-model` (filename minus `-{type}.md`), which is what commit-msg-lint and SKILL.md require; the plan text's `…-plan.md` form was a plan defect, executor correctly followed the linter. Step commits include the log file (`.projex`), spec-consistent. `projex: step 0` / `projex: complete` commits are doc-only, exempt.

**Trailer survival on `master`:** 8/30 of recent commits carry a `Projex:` trailer — OK (the rest are `projex(...)` doc-only commits and pre-convention history; code commits sampled carry it).

---

## Gap Analysis

### Promised But Not Delivered
| Promise | Status | Impact |
|---------|--------|--------|
| (none) | — | — |

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| Plan's code-commit message template shows an invalid trailer value | Low | plan text only; executor already adapted |
| Plan author line says "Opus 5.5"; commits co-author Sonnet 5.5 | Low | attribution only, per handoff |

### Unhandled Edge Cases
- Pack with melee weapon carrying `ne_bonus` but no `ne_sides` — bonus ignored (documented: `ne_sides` switches both) — Impact: surprise only, documented.
- A future game update changing facts shifts the hatchet (`ne_sides_adj` is relative to the model number) — Impact: Low, hatchet d8 would drift with it.

---

## Quality Assessment

### Completeness: High
Strengths: every success criterion has a check; sign-off sheet complete. Gaps: in-game run deferred to the human by design.

### Correctness: High
Works: model arithmetic, tie order, equip order, reach refund — per probe and recomputation. Bugs: none found.

### Code Quality: High
Positive: data-only change, no item ids in logic, curation hooks general. Concerns: Low-only comment gaps above. Tech debt: none new; the `expect` fragility on `runs[26]` is pre-existing and now documented.

### Value Delivered: High
Intended: unified model with curated overrides, measured against the game's real weapons. Actual: 13/13 game weapons covered, sim knife now equals game knife. Impact: User positive; stun baton (d4 → d6 +1) and tazer (d3 → d4 +1) buffs are design moves needing sign-off.

---

## Open Findings

### Undocumented Discoveries
- Changes: none beyond plan. Workarounds: none.
- Problems: executor's sign-off sheet row 6 (Sump knife greedy clear +14.3 pp, KO -9.9 pp) is far over the 5 pp band — flagged correctly, needs human.

### Impact Analysis
- Downstream: other packs' melee weapons get numbers from facts automatically (intended). Pack authors who set `sides`/`bonus` in `item_stats` will see no effect — documented in README.
- Risks: `makeshift` tag must reach live items through `item_stats` in game; verified only in sim. Likelihood: Low.

### Improvements
- Add one comment line each on `max(1, …)` floor and the reach-6 threshold in `rules.json`.
- Consider a committed sim row that swings a stun baton or crowbar so the reach refund has a regression guard.

---

## Stakeholder Impact

| Stakeholder | Promised | Reality | Impact |
|-------------|----------|---------|--------|
| Human (designer) | Unified melee model, sign-off sheet | Delivered, 9-row sheet pending sign-off | Positive |
| Other pack authors | Weapons from any mod get numbers | Delivered | Positive |

---

## Findings

### Critical (Must Address)
- none

### Significant (Should Address)
- none

### Minor (Nice to Fix)
- **Rule 6 gap: `melee_sides` `max(1, …)` floor and `melee_reach` threshold uncommented in `rules.json`** → one short rationale line each (Low, actionable by patch).
- **No committed sim row exercises the reach refund, stun baton, tazer or makeshift branches** → optional guard row; belongs to a later plan (Low).
- **Plan text trailer template invalid (`…-plan.md`)** → informational; no action on landed commits.

### Positive
- Outputs reproduce byte-for-byte on independent rerun (lint, 2000 sim) and executor evidence hashes match for all other gates.
- Deviations were honestly logged; sign-off sheet flags the > 5 pp rows instead of hiding them.

---

## Recommendations

**Immediate:** optional patch for the two comment lines; human sign-off of the sheet.
**Future:** in-game spot check (J2); guard row for reach/stun branches.
**Process:** plan templates should use the lint-valid `Projex:` trailer form.

---

## Final Verdict

**Status:** Accept

**Overall Assessment:**
- Completeness: High
- Correctness: High
- Quality: High
- Value: High

**Conditions:**
- [ ] Human signs off the balance sheet (rows 3-7 especially)

**Sign-off:** Yes — executed work matches plan, reproduces independently, no actionable defect above Low.
