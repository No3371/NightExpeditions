# Walkthrough: NER Reputation Settle → One `rep_book` Shared Effect

> **Status:** Complete
> **Execution Date:** 2026-11-14
> **Completed By:** Claude Sonnet 5.5 (close step); executed by Claude Opus 5.5
> **Source Plan:** 2611141308-ner-rep-book-settle-plan.md
> **Parent:** 2611141308-ner-rep-book-settle-plan.md
> **Related Projex:** 2611141308-ner-rep-book-settle-log.md | 2611141341-ner-rep-book-settle-audit.md | 2611141350-ner-rep-book-comment-fix-patch.md | 2611140500-authoring-language-text-params-hit-context-proposal.md (EF) | 2611140627-text-params-and-sim-digest-walkthrough.md (EF)
> **Duration:** ~50 min execution (14:30–15:20) + audit + comment patch
> **Result:** Success

---

## Summary

NER's five per-faction reputation settle blocks in `kit.json` `run_end` became five `rep_book` calls; `rep_book` is a new text-param shared effect in `rules.json` (rep_settle + gain branch + loss branch, both signs for every faction). Two missing-sign text lines added, revolution budget var reset weekly, README names it. Balance-proof bar passed: lint 0/0 identical, `run` stdout byte-identical, 39 digest lines identical. Audit: Accept. Two audit Minors fixed by a comment-only patch.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| Fold 5 settle blocks → 5 `rep_book` calls | Complete | Order lower, black, security, upper, revolution kept |
| Book both signs per faction | Complete | Upper loss and revolution gain branches added, unreachable today |
| Add missing-sign text lines (en/zh) | Complete | `ne_rep_down_upper`, `ne_rep_up_revolution` |
| Week reset clears `memory.rep_gain_revolution` | Complete | |
| Balance-proof bar | Complete | lint, run, digest identical; mutation probe sees a wrong-faction change |

---

## Execution Detail

Authoritative per-step record: 2611141308-ner-rep-book-settle-log.md. Summary of landed commits (branch `projex/2611141308-ner-rep-book-settle`):

| Commit | Step | Content |
|--------|------|---------|
| `b479807` | 0 | Baseline reproduced in worktree |
| `b7f51b9` | 1 | `rep_book` added to `rules.json` |
| `46465d5` | 2 | `kit.json` settle blocks → 5 calls; week reset +1 line |
| `e64ab7b` | 3 | missing-sign lines in `en.csv`, `zh.csv` |
| `be728d3` | 4 | README save-variable list |
| `0d2fcc1` | 5 | full proof bar + mutation probe |
| `b4edf16` | patch | audit Minors 1 and 2: comment-only (`rules.json`, `kit.json`) |
| `395473d` | patch doc | 2611141350-ner-rep-book-comment-fix-patch.md |

**Deviations:** none from plan intent. Notes: EF HEAD was `93ddf3e`, not `2bf64dc`; `src`/`tools` identical, treated as passing. Worktree files LF under autocrlf (git normalizes).

---

## Complete Change Log

> From `git diff --stat master..projex/2611141308-ner-rep-book-settle -- . ':!.projex'` (before close commit).

### Files Modified
| File | Changes | In Plan? |
|------|---------|----------|
| `ExpeditionFramework/kit.json` | 5 settle blocks → 5 `rep_book` calls; week reset; comment suffix `<short>` | Yes (comment: patch) |
| `ExpeditionFramework/rules.json` | `rep_book` shared effect added after `rep_settle` | Yes |
| `Localization/en.csv` | +2 lines | Yes |
| `Localization/zh.csv` | +2 lines | Yes |
| `README.md` | save-variable list names `memory.rep_gain_revolution` | Yes |

Total: 5 files, +34/−40 (before the comment patch). No files created or deleted outside `.projex/`.

---

## Success Criteria Verification

| Criterion | Method | Result |
|-----------|--------|--------|
| SC1-SC4, SC9 structure | audit read of diff | Pass |
| SC5 lint identical 0/0 | EfSim `lint --strict`; re-run after comment patch | Pass |
| SC6 `run` byte-identical | EfSim `run`; audit independent rerun; re-gated on `master` after merge | Pass |
| SC7 digest identical (39 lines) | EfSim `run --digest`; re-run after comment patch | Pass |
| SC8 bar sensitive | wrong-faction mutation changes digest | Pass |
| SC10 scope | only 5 files; no csproj build | Pass |

**Overall:** 10/10.

---

## Issues Encountered

- `projex-worktree.ps1` failed on git stderr (NativeCommandError); the `.sh` variant created the worktree. Low.
- A python heredoc edit silently no-op'd (pyenv shim); redone with Edit. Low.
- Pack path for EfSim is the NER root (holds `manifest.xml`), not its `ExpeditionFramework/` subfolder. Low.

---

## Key Insights

**Rationale promoted:** README names the revolution budget var; the unused-sign rationale lives in the `rep_book` comment itself (self-contained). EF `docs/packs.md` § Text parameters already carries the C1 language rule.

### Lessons Learned
1. **Byte-identical proof bar works for data refactors.** Identical lint + stdout + digest plus a mutation probe shows the bar is able to fail.
2. **Both-signs-by-default.** Folding into one parametrized effect removed the "missing sign is silently dropped" trap rather than just documenting it.
3. **Commit trailers.** Step commits lacked `Co-Authored-By`; the squash landing message carries it (audit condition).

---

## Recommendations

### Immediate Follow-ups
- [ ] EF C2 (hit context) plan baselines on post-merge NER `master`.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611141308-ner-rep-book-settle-plan.md | Complete, linked here |
| 2611141308-ner-rep-book-settle-log.md | moved to closed |
| 2611141341-ner-rep-book-settle-audit.md | committed to closed (Accept) |
| 2611140500-authoring-language-text-params-hit-context-proposal.md (EF) | Related Projex + Progress updated; stays In Progress (C2 remains) |
