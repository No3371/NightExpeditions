# Walkthrough: Night Expeditions weights ×10

> **Execution Date:** 2026-11-29
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; closed by close-projex subagent)
> **Source Plan:** 2611291336-weights-x10-plan.md
> **Parent:** 2611291336-weights-x10-plan.md
> **Log:** 2611291336-weights-x10-log.md
> **Duration:** ~10 min (14:08 start commit → 14:18 completion commit; two 4000-run sims in background)
> **Result:** Success

---

## Summary

Every explicit `weight` in NE packs ×10 (regular fights 2 → 20, plated 1 → 10, Sump plain floor 6 → 60, all loot/behavior weights) and both `sim.json` `code_entry` rows 2/1/1 → 20/10/10, matching EF's new default 10 (EF partner 2611291336-weights-default-ten-plan.md, squash-closed into EF `main` as `cf18f42`). `ef-sim run --runs 4000 --digest --tally` output byte-identical to base; `matched.py` 74/74 rows + digests identical, gate PASS. New requirement documented: NE needs an EF whose default `weight` is 10 — release EF before NE.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| NE pack weights ×10, odds unchanged | Complete | 211 weights + 2 `code_entry` rows; sim byte-identical |
| Pack comments stay true | Complete | 5 comment rewrites incl. `rules.json` bay roll |
| Modder default keeps half a regular fight's share | Complete | `docs/extending.md`: regular 20 / plated 10 / default 10 |
| Document EF requirement | Complete | README install step 1, `docs/testing.md`, `docs/extending.md` |

---

## Execution Detail

### Step 1: Base NE output
**Planned:** export `master` → `<S>/ne-base`; base lint + `--runs 4000 --digest --tally` with base EF `ef-sim`.
**Actual:** as planned. Lint `0 error(s), 31 warning(s)`; run 284 lines (74 rows). Commit `64a82c8`.
**Deviation:** none.

### Step 2: Packs ×10 + comments
**Planned:** ×10 every `"weight"` in areas (20), combat (26), loot (165); `code_entry` ×10; 5 comment rewrites.
**Actual:** script with asserted counts, CRLF kept; first run stopped after `areas.json` (script bug) → file restored, fixed script re-run from clean. Two changed `areas.json` comment blocks reflowed ≤120 cols. Commit `3ea1ff0`.
**Deviation:** reflow touched a couple of neighbouring comment lines (wording as planned).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/areas.json` | Modified | Yes | 20 weights ×10; Sump set-piece + encounters header comments (30+/30−) |
| `ExpeditionFramework/combat.json` | Modified | Yes | 26 weights ×10; Commissary guards comment (26+/26−) |
| `ExpeditionFramework/loot.json` | Modified | Yes | 165 weights ×10; `ne_tier1` header comment (163+/163−) |
| `ExpeditionFramework/rules.json` | Modified | Yes | L137-138 bay roll comment only |
| `sim.json` | Modified | Yes | L508, L517 `code_entry` 20/10/10 |

**Verification:** V1 `scaled 211 weights, 2 code_entry, 0 failed`; V2 changed pack/sim files exactly the 5 above; V3 old-weight comment grep empty.

### Step 3: Docs + requirement
**Actual:** `extending.md` snippets 20, default-share paragraph; `commissary.md` Weight column 80/80/80/60/40/20/10, guards 20/10; `balance.md` re-weighted line + `6860 / 370`; `testing.md` code_entry row + requirement sentence; README install step 1. Two 121-col lines rewrapped. Commit `d809863`.
**Deviation:** none.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/extending.md` | Modified | Yes | L105, L147-148, L163-166 |
| `docs/commissary.md` | Modified | Yes | L81-89 weight table |
| `docs/balance.md` | Modified | Yes | L100-101, L154 |
| `docs/testing.md` | Modified | Yes | L22-24 requirement sentence, L35 code_entry row |
| `README.md` | Modified | Yes | L63-64 install step 1 (EF default weight 10) |

**Verification:** V4 `1 ; 1 ; 3`; V5 empty; V5b `9`.

### Step 4: Byte-identity, matched.py, tools
**Actual:** partner EF `ef-sim` (`fc0fff1`); lint + 4000-run sim on worktree; `cmp` → `same`; `matched.py` 74/74 + 74/74, gate `+3.56 pp, bar +3.0: PASS`; `rumour_keys.py`, `zoh_members.py` exit 0. Commit `0919e4c`.

### Step 5: Builds + cleanup
**Actual:** Release plain + `-p:SelfTests=true` both `建置成功` 0 warn/0 err (DLLs 55296 B / 53248 B). `bin/`, `obj/` removed in both worktrees. Completion commit `a277f40`.

---

## Complete Change Log

> **Derived from:** `git diff --stat master...projex/2611291336-weights-x10` — 12 files, +315/−243 (incl. `.projex` plan/log).

### Files Created
None outside `.projex` (log, this walkthrough).

### Files Modified
| File | Changes | Lines | In Plan? |
|------|---------|-------|----------|
| `ExpeditionFramework/areas.json` | 20 weights ×10 + 2 comments | 30+/30− | Yes |
| `ExpeditionFramework/combat.json` | 26 weights ×10 + 1 comment | 26+/26− | Yes |
| `ExpeditionFramework/loot.json` | 165 weights ×10 + 1 comment | 163+/163− | Yes |
| `ExpeditionFramework/rules.json` | 1 comment | 137-138 | Yes |
| `sim.json` | 2 `code_entry` rows | 508, 517 | Yes |
| `docs/extending.md`, `docs/commissary.md`, `docs/balance.md`, `docs/testing.md`, `README.md` | weights ×10, EF requirement | see Step 3 | Yes |

### Files Deleted
None.

### Planned But Not Changed
None. No C# or `Localization/` change (no player-facing text).

---

## Success Criteria Verification

Re-verified at close on the final branch tree (`a277f40`) with `ef-sim` built from an export of EF `main` at `cf18f42` (the landed EF partner), then worktree build output removed.

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 weights exactly ×10, no other pack/sim change | `weights_scaled.py master .` + `git diff --name-only` | Pass | close: `scaled 211 weights, 2 code_entry, 0 failed`; 5 files |
| C2 no comment states an old weight | V3 grep + read (exec) | Pass | exec log Step 2 |
| C3 4000-run sim byte-identical | `cmp` vs `<S>/base-ne.txt` | Pass | close: see appendix |
| C4 `matched.py` vs base | `python tools/matched.py sim.json new base base` | Pass | close: see appendix |
| C5 lint byte-identical, 31 warnings | `cmp` + `grep -c '^WARN'` | Pass | close: `same`, `31`, `lint night_expeditions: 0 error(s), 31 warning(s)` |
| C6 `rumour_keys.py`, `zoh_members.py` | run | Pass | close: both exit 0; `problems: 0` |
| C7 docs | V4/V5/V5b + read | Pass | exec log Step 3 |
| C8 Release builds | plain + `-p:SelfTests=true` | Pass | close: both exit 0, `0 個警告`, `0 個錯誤` |

**Overall:** 8/8 criteria passed.

**In-game:** no in-game test needed — odds are byte-identical in `ef-sim`. After installing EF then NE, a smoke check (NE loads without weight errors, one expedition runs) is enough. Installing this NE on an old EF (default 1) would make defaulted entries (Commissary guards, set pieces) ~10× rarer — hence the documented requirement.

---

## Deviations from Plan

1. **Comment reflow** — Sump set-piece and encounters comments rewrapped ≤120 cols; wording as planned.
2. **Parallel edits during background sims** — Steps 2–3 edits made while Step 1's base sim ran (base is an export, inputs untouched); commits in step order.

---

## Issues Encountered

1. **Step 2 script bug** — missing `combat.json` key; stopped after `areas.json`. Restored file, re-ran from clean. Low.
2. **Step 2 log entry landed in Step 3's commit** — squashed at close, no effect.
3. **Git-safety hook** blocked a compound restore command (a `sed` regex looked like a relative ref); re-run alone. Low.

---

## Key Insights

**Rationale promoted:** `docs/extending.md` default-share paragraph (why regular fights are 20 vs default 10); README + `docs/testing.md` EF requirement; `rules.json` bay comment rewritten so its reason stays true.

### Lessons Learned
1. **Cross-repo scale change: prove with the partner's tool on both sides** — base = EF `main` + NE `master` exports; new = partner EF + NE branch. Byte-identity makes `matched.py` a formality (74/74).

### Gotchas / Pitfalls
1. **Comments that state weights vs odds** — weights follow ×10, odds ("one find in 37") stay; a blanket regex on comments would break the odds ones.
2. **Version coupling** — NE data now assumes EF default 10; mixed releases shift defaulted entries.

---

## Recommendations

### Immediate Follow-ups
- [ ] Release/install order: Zoh → EF (`cf18f42`+) → NE.
- [ ] Piece 2 (Commissary guard tweaks) can now retune guard weights at the ×10 scale.

### Future Considerations
- Workshop descriptions untouched (N4); consider noting the EF minimum there at next release.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611291336-weights-x10-plan.md | Complete; Completed/Walkthrough/Log links; criteria ticked |
| 2611291336-weights-x10-log.md | Status already `Complete`; moved to `closed/` |
| 2611291336-weights-default-ten-plan.md (EF) | Upstream partner, closed first (`cf18f42`) |
| 2611291403-tight-rooms-plan.md | Dependent (requires this merged); references plan by filename — still valid, no edit |
| 2611290931-melee-weak-sturdy-foes-patch.md | Patch, born closed — nothing |

---

## Appendix

### Commits squashed
```
a277f40 projex: complete weights-x10
0919e4c projex: step 4 - NE sim byte-identical, matched.py passes
d809863 projex: step 3 - docs and EF requirement for x10 weights
3ea1ff0 projex: step 2 - NE pack weights x10 and weight comments
64a82c8 projex: step 1 - capture base NE sim and lint output
```

### Close-time verification output
```
lint exit 0 same warns=31 | lint night_expeditions: 0 error(s), 31 warning(s)
run --runs 4000 --digest --tally: exit 0, cmp vs base: same (4m15s)
matched exit 0
existing table rows identical: 74/74
existing digest lines identical: 74/74
gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS
rumour_keys exit 0
zoh members: 15 lookups in src/ZohStory.cs against <Zoh repo>, 69 types read, problems: 0
scaled 211 weights, 2 code_entry, 0 failed
SelfTests=false exit 0 | 0 個警告 | 0 個錯誤
SelfTests=true exit 0 | 0 個警告 | 0 個錯誤
```
