# Audit: Non-Lethal Takedowns

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (projex audit subagent)
> **Parent:** 2611131903-non-lethal-takedowns-log.md
> **Related Projex:** 2611131903-non-lethal-takedowns-plan.md | 2611131842-non-lethal-takedowns-proposal.md (untracked, base checkout)

---

## Audit Summary

**Claim:** A soft hit downs a human (not boss, not Kade) instead of killing them; a `subdued` event offers strip, leave be, finish off; any pack opts an item in by the `non_lethal` tag alone; supporting security term, drops, Kade memory, text, sim coverage, README, balance unchanged.

**Verdict:** Verified, with minor gaps.

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. `strip` and `finish_off` are never exercised by the committed sim rows (only `leave_be`); the sim emits new "never picked an option" warnings.
2. `ne_down_soft_boss` says "out cold" but a boss still dies and drops (README is honest about it, the line is not).
3. README/log say balance moved "<= 1.1"; the measured max is 1.2 (rounding), immaterial.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| Strict lint 0/0 | Re-ran `lint <worktree> --strict` | ✓ | `0 error(s), 0 warning(s)` |
| 4000-run sim passes | `ner-nonlethal-4000.txt` ends `all checks passed`, exit 0 | ✓ | Not re-run (several minutes); output inspected |
| Balance moves <= 1.1 vs baseline | Compared 28 shared rows to `ner-baseline-bcb8fc3-4000.txt` | ⚠ | All careful/greedy rows identical; only 4 random rows move, max 1.2 (cleared/KO/extracted columns), consistent with the ~2.6 reseed noise floor |
| README balance table refreshed | README diff vs run output | ✓ | Cells match the new run (e.g. Annex SMG careful 39.5, Foundry SMG 34); old cells were already stale |
| Committed rows exercise only `leave_be` | sim.json diff, run warnings | ✓ (confirmed) | `strip` rule on greedy never fires; warning list grew from 11 to 13 "never picked" lines (index shift plus new unfired rules) |
| A1: `heavy_pistol_ammo_nl` is a real game id | Decompile: `Add("heavy_pistol_ammo_nl", () => HeavyPistolRoundNonLethal())`, item sprite and loc keys | ✓ | Verified here |
| SC1/SC2/SC6/SC7 (combat) | combat.json, kit.json diff | ✓ | `run.soft` set only around `damage` in `land_hit`; shot soft uses `item.round_soft`; melee `item.#non_lethal || item.stuns`; armor before halving; boss and Kade take the lethal path |
| SC3/SC4/SC5 (event) | events.json, rules.json, combat.json | ✓ | `subdued_check` from surrender choices and `combat_end`; lists cleared on combat_start and loss; per-body effects match spec |
| SC8 Kade | enemies.json, rules.json `rival_shows` | ✓ | `memory.rival_soft = run.soft` before `rival_outcome`; new return line |
| SC9 security term | kit.json `rep_settle` n | ✓ | Only on `turf_security`; requires `run.subdued > 0 && run.kills_human == 0` |
| SC10 NL rounds in enforcer kit | loot.json | ✓ | weight 1 |
| SC11 no item id in logic; pack tag path | rules.json `item_stats` for tazer/stun_baton/stun_gun; `pack_baton` row, `rival_soft: 1` | ✓ | Row cleared 6.1%, met expectations; README documents opt-in; `gsx_ll_pistol` tag confirmed in gunsmith.json |
| en/zh parity | lint (checks zh vs en), 13 keys each | ✓ | |

---

## Objective Verification

All twelve success criteria verified by code reading plus lint and the recorded sim; in-game behaviour is unverifiable here (plan accepts this).

Objective SC12: lint ✓, sim exit 0 ✓ (recorded), README re-measured ✓.

---

## Code/Implementation Inspection

- `land_hit` now a parametrised effect; all three callers pass `soft` (shot, `swing_hit`, `weak_hit` default 0). Quality High.
- Crit doubling and armor subtraction moved before the soft halving in `shot_hit`: equals SC6, and a deliberate behaviour change for existing soft rounds, documented in README differences.
- `kills_human` counts `self.#human && !self.#rival`; the surrender `finish` also increments it. Consistent.
- Undocumented: none material.

---

## Testing Validation

**Execution:** lint re-run pass; sim output recorded pass.
**Missing:** `strip` and `finish_off` branches, the loss/flee clear (SC5), and the Annex security term are not asserted by any committed sim row; executor tested `strip`/`finish_off` only on a scratch copy (stated in the log). Soft-boss path untested in sim.
**Quality issues:** the "never picked" warnings for the new bot rules are noise that masks real ones.

---

## Documentation Audit

Complete and accurate against the code: choices table, security row, rival keys, pack opt-in example, testing row count, balance table. Minor: "balance moved <= 1.1" in the log vs measured 1.2.

---

## Source Hygiene

**Scope:** Diff only (`master..HEAD`, excluding `.projex/`)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| none | all added comments | present tense, rationale-bearing, no projex ids/line numbers | none |

**Rule 6 gaps:** none found; the `run.soft` set/reset, `kills_human` and rival hook comments name the constraint.
**Rule 6 vacuity:** none.
**Rationale promotion:** README "differences" bullets and the non-lethal section carry the rationale; none needed beyond that.

**Commit composition** (informational): 5 commits; the 4 content commits carry `Projex:` trailer and Co-Authored-By [4/4]; `projex: complete` doc-only commit exempt. Subjects use ephemeral step form (permitted).
**Trailer survival on `master`:** 2 of the last 30 commits carry a `Projex:` trailer. Informational, since the convention is recent and this branch is unmerged; recheck after any squash merge.

---

## Gap Analysis

| Issue | Severity | Affects |
|-------|----------|---------|
| `strip`/`finish_off` and security term not covered by committed sim | Low | regression safety |
| `ne_down_soft_boss` text says "out cold, not dying" yet boss dies | Low | player-facing consistency |
| Sim "never picked" warnings increased | Low | sim signal |

Edge cases checked and handled: surrender plus subdued both present, loss with bodies, peddler cart, Kade, bosses.

---

## Findings

### Critical
None.

### Significant
None.

### Minor
- **Committed sim never picks `strip` or `finish_off`** -> add a bot rule/row ordering so each fires at least once (small patch; adjust or reorder rule so the greedy `strip` is reachable and add an Annex expectation on `rep_gain_security`).
- **`ne_down_soft_boss` wording** claims out cold while boss is killed and drops -> reword in en and zh (small patch).
- **Log "<= 1.1"** -> actually 1.2 on random rows; wording only (small patch or ignore).

### Positive
- Pack-extensibility requirement genuinely met: no item id in logic, tag path proved by a fictional-item sim row.
- Candid log on untested branches; A1 holds.

---

## Recommendations

**Immediate:** optional patch for the three minor items.
**Future:** consider a bot that mixes fists/gun butt so soft paths hit careful/greedy rows.

---

## Final Verdict

**Status:** Accept with Conditions (all optional)

**Overall Assessment:** Completeness High, Correctness High, Quality High, Value High

**Conditions:**
- [ ] (optional) Cover `strip`/`finish_off` in committed sim
- [ ] (optional) Fix boss line wording

**Sign-off:** Yes. All criteria met; remaining items are minor and patchable.
