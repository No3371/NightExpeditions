# Audit: NER Reputation Settle → `rep_book`

> **Status:** Complete
> **Author:** Claude Opus 5.5 (audit step)
> **Parent:** 2611141308-ner-rep-book-settle-log.md
> **Related Projex:** 2611141308-ner-rep-book-settle-plan.md | 2611141308-ner-rep-book-settle-log.md | 2611140500-authoring-language-text-params-hit-context-proposal.md (EF)
> **Audit Date:** 2026-11-14 | **Auditor:** Claude Opus 5.5 | **Work Period:** 2026-11-14 14:30–15:20
> **Subject:** branch `projex/2611141308-ner-rep-book-settle`, `b479807..0d2fcc1`, base `master` @ `f8795b3`; EF `main` @ `93ddf3e` (`src`/`tools` identical to `2bf64dc`)

---

## Audit Summary

**Claim:** Five per-faction settle blocks in `kit.json` `run_end` folded into five `rep_book` calls (new text-param shared effect in `rules.json`); both signs booked for every faction; two missing-sign csv lines added; revolution budget var reset weekly; README save-var list updated. Pure refactor: lint, `run` and `--digest` identical to baseline. SC1–SC10 met.

**Verdict:** Verified

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. `rep_book` comment narrates history in past tense (Source Hygiene rule 3) — Minor.
2. `kit.json` week-reset comment still says `memory.rep_gain_<faction>`; the suffix is `$short` — Minor, pre-existing.
3. Worktree working copies of `en.csv`/`zh.csv`/`kit.json` are whole-file LF — informational, no effect after merge.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| SC1 5 calls, order kept, no direct `rep_settle` in kit | `kit.json:243-250`; scripted parse master `:242-280` vs HEAD | ✓ | n/home/faction byte-equal per call; order lower→black→security→upper→revolution; 0 `rep_settle` left |
| SC2 `rep_book` both branches | `rules.json:395-407` | ✓ | body = `rep_settle` + `>0` gain (add + reputation) + `<0` loss |
| SC3 two lines both csv, approved wording | `en.csv:889-890`, `zh.csv:889-890`; scripted compare vs proposal Open Questions | ✓ | exact match all 4 strings |
| SC4 revolution weekly reset | `kit.json:241` | ✓ | digest-invisible (mutant `no_rev_reset`: 0 rows differ) |
| SC5 lint identical | `<S>/c-proof/audit/lint.txt` cmp base | ✓ | `0 error(s), 0 warning(s)` |
| SC6 run byte-identical | `<S>/c-proof/audit/run.txt` cmp base | ✓ | |
| SC7 digest identical (39) | `<S>/c-proof/audit/digest.txt` cmp `digest2` | ✓ | digest run minus digest lines == plain baseline |
| SC8 bar sees wrong faction | executor `mut-digest.txt` + 6 own mutants | ✓ | see Testing |
| SC9 README | `README.md:154-156` | ✓ | only that sentence changed; accurate |
| SC10 scope | `git diff --name-only master..HEAD` | ✓ | 5 data files + 2 projex docs; no `bin/`/`obj/`; main checkout's 5 untracked idea docs untouched |

---

## Objective Verification

### Equivalence of the five calls

**Evidence:** mechanical parse of `git show master:ExpeditionFramework/kit.json` lines 242–280 vs HEAD `rep_book` lines.

- Per faction, `n`, `home`, faction id byte-equal; old `spent`, `add` var and text keys all equal `memory.rep_gain_<short>` / `ne_rep_{up,down}_<short>` with the new `$short`. Only delta: revolution `spent` literal `0` → `memory.rep_gain_revolution`.
- `rep_settle` (`rules.json:370-388`, untouched) reads `arg.spent` only when `arg.n > 0` or `rep_out > 0`. Revolution `n ∈ {0, -50}` → never read. Var never written non-zero (its only `add` is in the unreachable gain branch).
- **New branches can't fire:** `rep_out = clamp(n * (74 + d) / 100, ±150)`, `d ∈ [1,51]` → sign(rep_out) = sign(n), |rep_out| ≥ 37 when n ≠ 0; cap only lowers a positive value to ≥ 0. Upper `n ∈ {0, 50}` → loss branch never true; revolution `n ∈ {0, -50}` → gain branch never true. New `if`s read `run.rep_out` only; no RNG.
- RNG/effect order: all `dice` inside `rep_settle`, same call order → same draws (digest confirms).

**Verification:** ✓ Verified

### Week reset of `memory.rep_gain_revolution`

Correct: sits with the other four resets inside `game.day / 7 != memory.rep_week`; keeps the invariant "every var `rep_book` writes is cleared weekly" should a revolution gain source appear. Digest treats 0 as unset → invisible (proven by deleting the line: 0 digest rows differ, lint 0/0).

**Verification:** ✓ Verified

---

## Code/Implementation Inspection

### `ExpeditionFramework/rules.json` → `rep_book`
**Actual:** params `$faction`, `$short` (both required `""`), `n`, `home`; `{arg.$…}` used only in string values (`spent`, `cur`, `var`, `faction`, `text`) per EF `docs/packs.md` § Text parameters. `run.$rep` in night-log args is not a placeholder (lint 0/0). Quality: High.

### `ExpeditionFramework/kit.json` → `run_end`
**Actual:** 39 lines → 5 calls; black-market and security rationale comments kept above their calls; sign-trap comment moved (reworded) to `rep_book`. Quality: High.

### `Localization/en.csv`, `zh.csv`
- Game reader (ModLoader, mirrored by `tools/EfSim/Lint.cs` `ReadCsv`/`ParseCsvValue`): split on first comma, trim, optional quote pair. New values contain no ASCII comma, no `"`, no trailing space; `{0}` ASCII braces; zh uses full-width `（` U+FF08 / `）` U+FF09 like its neighbours; no BOM.
- Line endings: no `.gitattributes`; `core.autocrlf=true` (system + global). Blobs LF on `master` and HEAD (`git ls-files --eol`: `i/lf`); diff is +2 lines only, no EOL churn. Main checkout is `w/crlf` and will write CRLF after merge. Worktree working copies of `en.csv`, `zh.csv`, `kit.json` are whole-file LF (tooling rewrite; `rules.json`/`README.md` stayed CRLF) — git normalises on add, status clean, and the reader handles either. No effect.

### `README.md:154-156`
Names `memory.rep_gain_revolution`, "stays 0, since no night pleases it" — true. `README.md:191` ("upper level only gains and the revolution only loses") describes sim rows, still true.

**Undocumented:** none found.

---

## Testing Validation

Bar rerun by auditor, sequentially, from EF checkout, EfSim rebuilt (`dotnet build -c Release tools/EfSim`, 0 errors) then `--no-build`:
- `lint --strict` → identical to `base/NER-lint.txt`
- `run` → byte-identical to `base/NER-run.txt` (`ef-sim night_expeditions_reborn: all checks passed`)
- `run --digest` → 39 lines identical to `digest2/NER-digest-base.txt`; non-digest part == plain baseline

**Mutation sensitivity** (git-archive copies of HEAD, one edit each; lint 0/0 for every mutant, so lint is blind and the digest carries the proof):

| Mutant | Digest rows differing |
|---|---|
| security `$short` → `upper` | 20 (Annex rows) |
| security `$short` → `lower` | 20 |
| revolution `$short` → `upper` | 7 (Foundry rows) |
| upper `$short` → `revolution` | 7 |
| revolution `$faction` → `upper_level` | 7 |
| black `$short` → `lower` | 39 |
| week-reset revolution line removed | 0 (expected: invisible by design) |
| executor: lower `$faction` → `upper_level` | differs |

**Blind spots (by construction):** the revolution budget var name and the text keys of the two never-firing branches are not exercised by any row; only lint's key/var resolution covers them. Acceptable — they cannot change behaviour today.

---

## Documentation Audit

**Completeness:** README save-var list Complete. **Accuracy:** Yes. Rationale for both-sign booking lives in the `rep_book` comment (shipped source) — no projex-only rationale left.

---

## Source Hygiene

**Scope:** Diff only (`master..0d2fcc1`, `.projex/**` excluded)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| 3 | `rules.json` → `effects.rep_book` comment | "settle blocks written per faction left the unused sign out, and a new source of it was silently dropped" | Low |
| — (accuracy, pre-existing, unchanged line) | `kit.json` → `run_end` week-reset comment | "Gains book into memory.rep_gain_<faction>" | Low |

Rule 1: no projex IDs/labels in new comments ✓. Rule 2: no line numbers ✓. Rule 4: no banners ✓. Rule 5/6: `rep_book` comment names rejected alternative (per-faction blocks) and consequence (dropped sign) ✓ — only its tense is off.

**Rule 6 gaps:** none — revolution's `spent` change is covered by README ("stays 0"); fine.
**Rule 6 vacuity:** none.
**Rationale promotion:** none needed — the trap rationale is in the shipped `rep_book` comment.

**Commit composition** (informational — fix forward): 4 landed commits touch non-`.projex` files (`b7f51b9`, `46465d5`, `e64ab7b`, `be728d3`) — `Projex:` trailer 4/4; step subjects `projex: step N - …` allowed for ephemeral commits. No `Co-Authored-By` trailer on any step commit — carry it on the squash landing commit.
**Violations:** None blocking.

**Trailer survival on `master`:** 5/23 commits (whole history is 23) carry `Projex:` — OK, channel alive.

---

## Gap Analysis

### Promised But Not Delivered
None.

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| Worktree csv/kit.json working copies whole-file LF | Info | disposable worktree only |
| Plan `Status: Complete` set before close while still in `.projex/`; SC checkboxes unticked | Info | close-projex bookkeeping |

### Unhandled Edge Cases
- A future positive revolution source or negative upper source now books and logs correctly (the point of the change); its budget var is reset weekly. None unhandled.

---

## Quality Assessment

### Completeness: High
All 10 SC met; deviations logged honestly (EF `93ddf3e` = `2bf64dc` in `src`/`tools`, verified empty diff; `.sh` worktree script; LF; no Co-Authored-By; redone `rules.json` edit — final content correct).

### Correctness: High
Equivalence shown mechanically and by bar; mutation probes prove the bar can see the realistic slip (wrong `$short`/`$faction`).

### Code Quality: High
39 lines → 5 calls + 13-line effect; sign trap removed structurally.

### Value Delivered: High
Removes a silent-drop trap; first real NER use of C1 text params; proves the digest bar on a real refactor.

---

## Findings

### Critical (Must Address)
None.

### Significant (Should Address)
None.

### Minor (Nice to Fix)
- **`rules.json:391-393` past-tense history in `rep_book` comment** (rule 3) → present-tense hazard, e.g. "a settle written per faction tends to leave out the sign no night gives yet, and a later source of that sign is then dropped without a word."
- **`kit.json:232` "`memory.rep_gain_<faction>`"** — suffix is the short name (`lower`, not `lower_level`) → `<short>`. Pre-existing line; optional.
- **Missing `Co-Authored-By` on step commits** → add to the squash landing message (fix forward).

### Positive
- Executor added its own mutation probe; auditor's six extra mutants all detected.
- Proposal wording copied exactly in both locales.

---

## Recommendations

**Immediate:** none blocking; optional comment rewordings above can ride a later NER patch or be applied before close.
**Future:** EF C2 plan baselines on this post-merge NER.
**Process:** prefer the Edit tool over `sed`/python rewrites so working-copy EOLs stay as checked out.

---

## Final Verdict

**Status:** Accept

**Overall Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Conditions:**
- [ ] Squash landing commit carries `Projex:` and `Co-Authored-By` trailers.

**Sign-off:** Yes — bar independently reproduced (lint/run/digest identical), equivalence proven per call, bar sensitive to wrong `$short`/`$faction`.
