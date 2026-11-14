# Audit: intel-cap-areas

> **Status:** Complete (Accept)
> **Author:** Claude Sonnet 5.5 (audit)
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 1
> **Parent:** 2611142229-intel-cap-areas-patch.md
> **Related Projex:** 2611142212-intel-cap-plan.md | 2611142022-night-set-pieces-proposal.md

---

## Audit Summary

> **Audit Date:** 2026-11-14 | **Subject:** commits `8b72c10..621a7aa` on `projex/sprint/2611142200-night-set-pieces` (code commit `70c9676`)

**Claim:** Map cards capped per area with EF `intel_max` (`night_area` 3, `ne_sump` 2 = floor(rooms/2)); `intel` slots reordered city cards → boss → rooms; README paragraph added; gates and reference unchanged from the planner's dry run.

**Verdict:** Verified

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: Medium (cap rarely bites at reputation 0 — accepted by human decision 2026-11-14, size not a defect)

**Top Issues:** none actionable. Two Low notes (see Findings).

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| Lint 0/0 | Own rerun `lint --strict` (EF `6f6b6b0`, clean) → `0 error(s), 0 warning(s)`, exit 0 | ✓ | Matches |
| `--runs 4000` passes | Own rerun exit 0, `all checks passed` | ✓ | Output byte-identical to executor's `NER-run4000.txt` |
| Default run + digest | Own rerun `run --digest` exit 0 | ✓ | Byte-identical to executor's `NER-run-digest.txt` (table + 39 digest lines) |
| Only `runs[31..34]` move vs baseline | Diff of baseline table/digest (`c-proof/base`, `digest2/NER-digest-base.txt`) vs rerun | ✓ | 4 table rows and 4 digest lines differ, all `intel: true` rows; the new values equal the patch doc's reference (41.5/14.3, 43.2/15.6, 23.0/63.9, 47.5/7.9) |
| Cap values 3 / 3 / 2 | `areas.json` `intel_max` on `night_area` (3), `ne_sump` (2); Annex/Foundry inherit 3 | ✓ | Sump floors 4 + final = 5 → 2; Annex, Foundry floors 5 + 1 = 6 → 3 |
| Slot order city → boss → rooms | `areas.json` `intel` array | ✓ | `word_security`, `word_black`, `word_lower`, `boss`, `rooms`; slot bodies unchanged |
| README paragraph accurate | README "The city hears" | ✓ | See Documentation Audit |
| Capped-away cards unscheduled in game | EF `src/Game` + `src/Core` read | ✓ | See Game Side |

---

## Code/Implementation Inspection

### `ExpeditionFramework/areas.json`

**Claimed:** `intel_max` on template and Sump; reorder; comments.
**Actual:** exactly that. Diff is the template `intel_max` + comment (`areas.json:43-47`), the reordered `intel` block with rewritten comment (`:73-82`, slots `:83-105`), `ne_sump` `intel_max` + comment (`:166-167`). No other change outside `.projex/` besides README. Quality: High.

**Cap values.** Rooms = `floors` + the `final` room (layout `:40-41`); `floors` is 4 (`:165`), 5 (`:179`), 5 (`:191`). floor(5/2) = 2, floor(6/2) = 3. ✓. EF's own loader warns when `intel_max` reads `run.*` on the map (`PackLoader.cs:1124`), so the literal numbers are the sanctioned form; lint is clean.

**Slot order.** `IntelRoller.Roll` (`ExpeditionRun.cs:1264`) rolls every slot first, then `Limit` (`:1290`) keeps picks in slot order. City slots first therefore survive; boss next; room tips lose first. A slot's picks within itself are also trimmed from the end.

**Comment accuracy (`areas.json:73-82`).**
- "kit.json schedules that card's event only while the card shows" ✓. `kit.json:167`, `:172`, `:173` guard each `schedule` with `intel(word_security|word_black|word_lower) > 0`; `intel()` returns the count of that slot's picks in the run's intel map (`Expr.cs:462-466`), which is built from the active cards only (see Game Side).
- "At most two city cards apply in any area, never more than its intel_max" ✓. Pools (`areas.json:172`, `:184`, `:196`): Sump `word_black`=peddler, `word_lower`=stranger, `word_security` empty → 2; Annex `word_security`=patrol, `word_black`=peddler, `word_lower` empty → 2; Foundry only `word_black` → 1. Caps 2/3/3 ≥ these. A city card is therefore never trimmed.
- "an empty pool never picks" ✓ (`Roll` loop body: `open.Count > 0` false).
- "A slot whose when fails rolls no dice" ✓ (`ExpeditionRun.cs:1273` continues before `HowMany`). "on a day one applies, its roll comes first and later slots draw different numbers" ✓ (see Low 1 for a nuance).
- Rule 3 (present tense): the old order comment is gone; no changelog narration.

**Issues Found:** none above Low.

---

## Testing Validation

**Execution:** lint, default `run --digest`, `--runs 4000` all rerun by the auditor, sequentially (`tools/EfSim`, `--no-build`, no csproj built); all exit 0, `all checks passed`, outputs identical to the executor's evidence files.
**Coverage note:** `ef-sim` rolls no intel on balance rows (`kit.json:162`); only the four `intel: true` rows and the 8 save/intel rows touch it. The executor's capped/uncapped probe tally (patch doc) shows the cap's effect (`pc_over` 0 on all rows capped vs 0.11–0.44 uncapped on Sump/Annex rows), which is what directly exercises it. Not re-run: the probe used a throwaway scratch pack (not in the repo); its capped/uncapped numbers are consistent with the analytic README claim (Sump 10% over-cap days at rep 0, Annex/Foundry never).
**Missing:** none that this change needs; in-game verification not possible from the sim.

---

## Documentation Audit

**README (`README.md:154-157`).** Accuracy: Yes.
- "two in the Sump, three in the Annex and the Foundry" ✓.
- "city's cards stay first, then the boss rumour, then room tips" ✓ matches slot order and `Limit`.
- "At a standing of 0 only the Sump ever has more, on about one day in ten (the boss rumour and two room tips)" ✓. At 0 no city card applies; Sump max 2, boss 50% × two tips (`counts` [35,45,20] → 20%) = 10% → 3 cards > 2. Annex/Foundry max 3 never exceeded (boss + 2 tips = 3). 
- "that day it shows one tip" ✓ (boss 1, tip budget 1).
- Neighbouring README text (`:190-192`, rows at ±80 showing the black market/security card plus boss and rooms forecasts "at least once") remains true under cap 3.
Quality: High.

---

## Source Hygiene

**Scope:** Diff only (`8b72c10..621a7aa`, excluding `**/.projex/**`)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| — | `areas.json` template `intel_max` / `intel` / `ne_sump` comments | — | none: no projex ID/filename/label, no `file:ln`, no changelog, no banner |

**Rule 6 gaps:** none — the order-dependent `intel` array carries its rationale (a rejected alternative: boss/rooms before city cards, which would drop the sweep/peddler/stranger itself; and why literals not `run.floors`).
**Rule 6 vacuity:** none — each comment names a constraint or consequence.
**Rationale promotion:** README paragraph promotes the player-visible rule; the formula/ordering rationale lives in the areas.json comments, which ship. No unpromoted rationale.

**Commit composition** (informational): 70c9676 `feat(areas): …` typed, type matches diff (config behaviour + README), `Projex: 2611142229-intel-cap-areas-patch` trailer 1/1. Other three commits are doc-only (exempt).
**Violations:** None.

**Trailer survival on `master`:** 7/30 recent commits carry a `Projex:` trailer; the rest are `.projex`-only doc commits (exempt). OK, channel alive.

---

## Gap Analysis

### Promised But Not Delivered
None.

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| Sump's `word_security` slot (empty pool) still draws one d100 on a day the security `when` holds (`HowMany` runs before the empty-pool loop, `ExpeditionRun.cs:1276`), yet can never show; the comment's "its roll comes first" is true there but a reader may assume an empty-pool slot is inert | Low | Comment precision only (`areas.json:79-82`) |

### Unhandled Edge Cases
- A pack change that gives an area a third applicable city card would need `intel_max` ≥ 3 or the third would be trimmed — the comment states the invariant ("at most two … never more than its intel_max"), so the trap is documented.

---

## Quality Assessment

### Completeness: High
Strengths: cap, order, comments, README, new reference, evidence all present. Gaps: none.

### Correctness: High
Works: cap + order Yes. Behaviour verified analytically and by identical reruns.

### Code Quality: High
Concerns: hand-written literals duplicate `floors` (documented, lint-enforced direction by EF; unavoidable on the map where `run.floors` reads 0).

### Value Delivered: Medium
Intended: bound the map's card load, keep city cards. Actual: delivered; at reputation 0 it bites only on ~1 Sump day in 10. Per human decision (2026-11-14) the cap's size is not a defect.

---

## Game Side

Read-only, EF `src/Game/IntelCards.cs`, `src/Core/ExpeditionRun.cs`, `src/Core/Expr.cs`, `src/Core/Builtins.cs`, `src/Game/ExpeditionLocation.cs`:

1. `IntelCards.Rolled` (`:101`) calls `IntelRoller.Roll`, which applies `intel_max` via `Limit`; trimmed picks come back as shorter lists, and `Rolled` stores `position + 1`, or 0 when `i >= picks.Count`, in each card's counter (`:111-114`).
2. A card with counter 0 has `Pick(...) == null`, so its `canStart` is false (`:44`), `EnsureToday` calls `Show(card, false)` which ends the card if active (`:75`, `:79-83`), and `Render` returns "".
3. `Today()` (`:86`) lists only cards with `AfterhourEvents.IsActive` and a non-null pick, and `ExpeditionLocation` hands that to the run (`ExpeditionLocation.cs:125`, `ExpeditionRun.cs:268`) as its `Intel` map.
4. `intel(id)` returns `Intel[id].Count` (`Expr.cs:466`); `schedule` with `intel` iterates the same picks (`Builtins.cs:495-512`). So a capped-away card is not active, not in `Today()`, `intel(...)` reads 0 for it, and `kit.json`'s `word_*` schedule gates and the boss/rooms schedules never fire for it.

Conclusion: capped-away cards are not scheduled in the game either. The boss slot is the same: `intel(boss) > 0` (`kit.json:146`) is false when the boss rumour is trimmed, and the run falls to a random boss.

---

## Open Findings

- Impact: the four `intel: true` rows move; Annex KO +0.18 pp mean (patch doc), shrinking the Foundry ≥ Annex + 3 pp target margin by that much — recorded in the patch doc, balance still passes.
- Risks: none new.
- Improvements: none needed.

---

## Findings

### Critical (Must Address)
None.

### Significant (Should Address)
None.

### Minor (Nice to Fix)
- **Empty-pool slot still rolls** — `areas.json:79-82`: comment could add that a slot with an empty pool (Sump `word_security`) still draws its d100 when its `when` holds. Optional; no behaviour impact.
- **Probe not reproducible from repo** — the capped/uncapped tally used a scratch pack; evidence exists only under the orchestration scratchpad. Informational.

### Positive
- Rerun output byte-identical to the executor's evidence; movement confined to the four expected rows.
- Comments are accurate against `kit.json` and EF source, and state the rejected alternative.

---

## Recommendations

**Immediate:** none. **Future:** none. **Process:** none.

---

## Final Verdict

**Status:** Accept

**Overall Assessment:** Completeness High | Correctness High | Quality High | Value Medium

**Conditions:**
- [x] None

**Sign-off:** Yes — all four verification areas hold; no actionable defects.
