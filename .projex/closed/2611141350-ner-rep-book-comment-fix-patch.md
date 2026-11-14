# Patch: NER rep_book Comment Fix

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (Patch)
> **Parent:** 2611141341-ner-rep-book-settle-audit.md
> **Related Projex:** 2611141341-ner-rep-book-settle-audit.md | 2611141308-ner-rep-book-settle-plan.md
> **Directive:** Fix the audit's Minors 1 and 2 (comment-only).
> **Source Plan:** Direct (audit Minor findings)
> **Result:** Success

---

## Summary

Two comment-only fixes from the audit of the `rep_book` refactor. Code commit `b4edf16`, trailer `Projex: 2611141350-ner-rep-book-comment-fix`.

---

## Changes

**File:** `ExpeditionFramework/rules.json` — Modified
- `rep_book` comment: past-tense history ("left the unused sign out ... was silently dropped") → present-tense hazard: a settle block written per faction tends to leave the unused sign out, and a later source of it is then dropped without a word. Rejected alternative (per-faction blocks) and consequence kept. Re-wrapped, `$faction` sentence starts a new line.
- Why: Source Hygiene rule 3 (live hazard, not changelog).

**File:** `ExpeditionFramework/kit.json` — Modified
- `run_end` week-reset comment: `memory.rep_gain_<faction>` → `memory.rep_gain_<short>`.
- Why: the budget var suffix is `$short` (`lower`, not `lower_level`).

---

## Verification

**Method:** EF `tools/EfSim` against the worktree pack, sequential: `lint --strict`, `run --digest`.

**Result:**
- `lint --strict`: `lint night_expeditions_reborn: 0 error(s), 0 warning(s)` — byte-identical to the baseline NER lint.
- `run --digest`: 39 digest lines, identical to the baseline digest.

**Status:** PASS

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611141341-ner-rep-book-settle-audit.md | Parent (Minors 1, 2) | none; fixed here |

---

## Notes

Audit Minor 3 (Co-Authored-By on step commits) is carried by the squash landing commit.
