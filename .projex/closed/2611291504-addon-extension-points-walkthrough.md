# Walkthrough: Add-on extension points: no-escape fights, night_base, ready_up

> **Execution Date:** 2026-11-29
> **Completed By:** Claude Opus 5.5 (projex execute subagent; close by projex close subagent)
> **Source Plan:** 2611291504-addon-extension-points-plan.md
> **Log:** 2611291504-addon-extension-points-log.md
> **Parent:** 2611291504-addon-extension-points-plan.md
> **Duration:** ~16 min (15:17 → 15:33), plus close
> **Result:** Success
> **Follow-up:** `night_base` `texts`/`packing` keys unprefixed → resolved in the extending pack (`missing text <pack>:ne_*` for add-on areas). Fixed via 2611291604-night-base-pack-texts-patch.md
> **Follow-up:** night kit's knock-out cue, knock-out cost and end-of-night wound copied by the add-on; soft-boss racket line unoverridable. Shared as `knocked_out_cue` / `knockout_cost` / `night_end_wound` + tag `own_down_soft` via 2611291643-ne-knockout-extension-points-patch.md

---

## Summary

NE gained three documented extension points for add-on packs (Butcher Hunt first): `run.no_escape` hides `flee`/`smoke_run`; `templates.night_base` holds the NE look (player, luck, groups, texts, packing) with `night_area` now extending it; `effects.ready_up` holds the start-of-night readying the `night` kit's `run_start` now calls. `docs/extending.md` gains "An area of your own" and EF 1.2.0 corrections. NE behaviour unchanged: sim run output byte-identical, lint identical.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| Fight the player can't run from | Complete | `"when": "!run.no_escape"` on `flee`, `smoke_run`; NE never sets it |
| NE area look without `night_area`'s rooms | Complete | `night_base` template; `night_area` `"extends": "night_base"` |
| Shared start-of-night readying | Complete | `kit.json` `effects.ready_up`; `night` `run_start` → `{ "ready_up": {} }` |
| Document for add-on authors | Complete | `docs/extending.md` § An area of your own + 3 corrections |
| NE digests/lint unchanged | Complete | byte-identical run output; lint `0 error(s), 31 warning(s)` both sides |

---

## Execution Detail

> Derived from git history (`master..projex/2611291504-addon-extension-points`) and the execution log. Differences from plan called out.

### Step 0: Worktree, rebase, baselines

**Planned:** baselines (`run --runs 4000 --digest --tally`, `lint .`) on the rebased base.
**Actual:** EfSim rebuilt Release in EF `main` checkout (EF `main` `dbda6bd`; old bin predated `4d6f164`). Baselines taken on `bf7f3c4`: run exit 0, 284 lines, 74 `digest runs[` lines, `all checks passed`; lint `0 error(s), 31 warning(s)` (pre-existing). No rebase needed: worktree branched from current `master`. Commit `f4af8ca`.
**Deviation:** None (EfSim rebuild was a prerequisite fix).
**Files Changed:** `.projex/…-log.md` only.
**Issues:** a scratch `-o` EfSim build can't find the framework (`framework not found`; it looks five folders above its dll) → built in place.

### Step 1: run.no_escape

**Planned:** `"when": "!run.no_escape"` on `smoke_run` and `flee` with rationale comment.
**Actual:** as planned (commit `22d8b13`).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/combat.json` | Modified | Yes | +5: `smoke_run` comment (lines 375–377) + `when` (378); `flee` `when` (391) |

**Verification:** lint byte-identical. Extra functional check (scratch pack copy, one Sump row, `expect.offered: ["flee","shoot"]`): control passes; with `no_escape: 1` in `ne_sump` `vars` → `FAIL never offered: flee`.
**Deviation:** comment wording differs slightly from plan text (names both actions, why var not status) — same content.

### Step 2: night_base

**Planned:** cut `hidden_when`, `ambience`, `player`, `groups`, `luck`, `texts`, `packing` out of `night_area` into new `night_base`; `night_area` extends it.
**Actual:** byte-level line move (Python, CRLF kept). Only changed moved line: `packing`'s `},` → `}` (now last key). Commit `f0193fc`.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/areas.json` | Modified | Yes | +20/−13: `night_base` at line 127 (comment above); `night_area` at 159, `"extends": "night_base"` at 160, keeps `entrance`, `kits`, `layout`, `intel_max`, `intel`, `hud` |

**Verification:** lint byte-identical; no pack in `Modding/` patches `templates.night_area` keys (grep empty).
**Deviation:** None.

### Step 3: ready_up

**Planned:** `kit.json` top-level `effects.ready_up` holding the 3 readying entries verbatim; `run_start` calls it.
**Actual:** moved by byte-level line cut (CRLF kept), dedented 4 spaces; `effects` at line 3, `ready_up` at 7, call `{ "ready_up": {} }` at 286 (same last position). No `rules.json` fallback needed. Commit `0bcdb0e`.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/kit.json` | Modified | Yes | +27/−18: new `effects` section (lines 3–28); `kits.night.on.run_start` tail replaced by call |

**Verification:** combined V1/V2/V4 after Steps 1–3: run exit 0, 74/74 digest lines identical, whole output `cmp`-identical; `matched.py` PASS (+3.56 pp, bar +3.0).

### Step 4: docs/extending.md

**Planned:** "Which way in" row; `## An area of your own`; corrections in § Adding an enemy, § A new destination, § Checking it.
**Actual:** all done (commit `8793e78`): row at line 23; new section at 335–387 (example area on `night_expeditions:night_base`, kits list, `ready_up`, `heal`/`reload` `use`, `run.no_escape`, shared effects, `run.boss_fight`/jackpot vs `won`, `game.maimed`, HUD, text keys with EF 1.2.0, include-level `requires`, `--with` checking); corrections at 178–179, 303, 410–415.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/extending.md` | Modified | Yes | +61/−6 |

**Deviation:** § Checking it `--mod` command line replaced by the `--with` one (plan: "add"); prose still explains `--mod`. Three extra facts added (no HUD on `night_base`, include-level `requires`, NE as prerequisite).
**Verification:** V7 counts 1/6/1/1/4; J1 re-read, each claim traced to data or EF docs.

---

## Complete Change Log

> **Derived from:** `git diff --stat master...projex/2611291504-addon-extension-points` (base `bf7f3c4`).

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `.projex/closed/2611291504-addon-extension-points-log.md` | execution log | 92 | Yes |
| `.projex/closed/2611291504-addon-extension-points-walkthrough.md` | this record | — | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/combat.json` | `run.no_escape` `when` ×2 + comment | 375–378, 391 | Yes |
| `ExpeditionFramework/areas.json` | `night_base` split | 122–172 | Yes |
| `ExpeditionFramework/kit.json` | `effects.ready_up`; run_start call | 3–28, 286 | Yes |
| `docs/extending.md` | new section + corrections | 23, 178–179, 303, 335–387, 410–415 | Yes |
| `.projex/closed/2611291504-addon-extension-points-plan.md` | status, links | header | Yes |

### Files Deleted
None.

### Planned But Not Changed
| File | Planned Change | Why Not Done |
|------|----------------|--------------|
| `ExpeditionFramework/rules.json` | fallback home for `effects.ready_up` | not needed: `kit.json` holds `effects` |

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| SC1 `flee`/`smoke_run` only while `run.no_escape` 0 | V8 (2 matches), V2, scratch functional run | Pass | `FAIL never offered: flee` with `no_escape: 1`; control passes |
| SC2 `night_base` holds 7 keys; `night_area` extends it | V8 (1+1), V2, V3 | Pass | lint/run identical |
| SC3 `effects.ready_up` verbatim; `run_start` calls it | V8 (1+1), V2 | Pass | sorted `-`/`+` lines identical bar indent |
| SC4 digests/lint unchanged; matched/rumour/zoh pass | V1–V5 | Pass | see Test Output |
| SC5 extending.md section + corrections | V7, J1 | Pass | counts 1/6/1/1/4 |
| SC6 Release build | V6 | Pass | `0 個警告 0 個錯誤` |

**Overall:** 6/6 criteria passed.

---

## Deviations from Plan

1. **Digest check once after Steps 1–3**, not per step — each run ~4.5 min, steps independent; combined result byte-identical so no bisect needed. Lint ran per step. Impact: none.
2. **§ Checking it command replaced, not added** — one command block clearer. Impact: docs only.
3. **Three extra doc facts** (HUD, include `requires`, NE prerequisite) — facts a `night_base` author hits. Impact: docs only.
4. **Step 4 log entry in Step 3 commit** (`0bcdb0e`); docs in own commit `8793e78`. Impact: none (squashed).

---

## Issues Encountered

1. **EfSim scratch build can't run** — `framework not found` (resolves framework five folders above dll). Severity Low. Resolution: build in place in EF `main`. Prevention: always build EfSim inside the EF checkout.

---

## Key Insights

**Rationale promoted:** `docs/extending.md` § An area of your own (why `night_base` exists, why not `night` kit, `run.no_escape` as var); JSON comments in `areas.json`/`combat.json`/`kit.json` carry the rejected alternatives.

### Lessons Learned
1. **Move, don't retype** — byte-level line moves (CRLF kept) made the template/effect split provably identical (sorted diff pairs) and kept run output `cmp`-identical.
2. **Whole-output `cmp` beats digest-line compare** — stronger than V2's planned check, same cost.

### Pattern Discoveries
1. **Extension point by template split** — split a monolithic area template into a base template + the specific one; `extends` merges top-level keys only, so disjoint key sets compile identically.
2. **Kit action opt-out via `when` on a run var** — areas can't hide kit actions; a `when` on a var the host never sets is a zero-cost hook.

### Gotchas / Pitfalls
1. **`when` draws no RNG** — confirmed (A1): adding `when` to kit interactions left digests identical.

### Technical Insights
- Shared effects inline and add no log lines → moving `run_start` entries into an effect changes no digest.

---

## Recommendations

### Immediate Follow-ups
- [ ] **Follow-up dependency:** docs cite EF `ef-sim --with` and cross-pack key templates (EF 1.2.0) from EF plan `2611291504-addon-pack-text-and-sim-with-plan.md`, executing, not yet on EF `main`. Re-check § An area of your own / § Checking it once it lands.
- [ ] NE 1.2.0 version bump as first release with these points (separate release chore).
- [ ] Butcher Hunt add-on (`2611291504-butcher-hunt-addon-plan.md`, ButcherHunt repo) now unblocked.

### Future Considerations
- Further add-on gaps get the same treatment: small `when`/template/effect hooks with docs.

### Plan Improvements
- Note EfSim must be built in place (not `-o`) in Step 0.

---

## Related Projex Updates

| Document | Update Needed |
|----------|---------------|
| 2611291504-addon-extension-points-plan.md | Complete; walkthrough link (done) |
| 2611291504-addon-extension-points-log.md | Closed with plan (done) |
| 2611291504-butcher-hunt-addon-plan.md (ButcherHunt repo) | dependency satisfied — its own cycle |
| 2611291504-addon-pack-text-and-sim-with-plan.md (EF repo) | docs here depend on it — its own cycle |
| 2611291440-butcher-blocker-reads-and-end-plan.md (parent, other repo) | none from here |

No Nav referenced. No aux docs to close in NE.

---

## Appendix

### Test Output
```
run . --runs 4000 --digest --tally   exit 0, ef-sim night_expeditions: all checks passed; 74/74 digest lines identical; whole output cmp-identical to baseline (bf7f3c4)
lint .                               lint night_expeditions: 0 error(s), 31 warning(s)  (identical before/after)
tools/matched.py                     matched pairs: 20 … gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS
tools/rumour_keys.py                 exit 0 (missing: 0 … placeholder mismatches: 0)
tools/zoh_members.py                 exit 0 (problems: 0)
dotnet build -c Release              0 個警告 0 個錯誤
```

### References
- Commits: `f4af8ca` step 0 | `22d8b13` step 1 | `f0193fc` step 2 | `0bcdb0e` step 3 | `8793e78` step 4 | `f05f5db` complete
