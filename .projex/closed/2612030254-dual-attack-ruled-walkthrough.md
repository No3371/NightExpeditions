# Walkthrough: Dual attack, as ruled

> **Execution Date:** 2026-12-03
> **Completed By:** Claude Opus 5.5 (execute-projex / close-projex subagent, orchestrated)
> **Source Plan:** 2612030254-dual-attack-ruled-plan.md
> **Parent:** 2612030254-dual-attack-ruled-plan.md
> **Log:** 2612030254-dual-attack-ruled-log.md
> **Duration:** ~1 h (03:37 → 04:35 local), most of it 4000-run sims
> **Result:** Success

---

## Summary

NE gains three two-weapon buttons: *Fire both* (`dual_shoot`, two short guns, each shot -3), *Strike with both* (`dual_swing`, two blades, both swings free) and *Strike and shoot* (`dual_mixed`, blade then a -3 shot), each showing both weapons' odds; no long gun pairs. `shoot` / `melee` were first split into shared effects with byte-identical results; every named bot presses a dual first. Gate PASS throughout, no ladder rung: +4.48 → **+4.22 pp** at 4000 (+4.55 → +4.07 at 2000); exactly the 31 predicted rows moved; ButcherHunt checks pass.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| C1 offers | Complete | V3, V8; in-game look J2 for human |
| C2 rolls | Complete | re-aim implemented by the press moving the focus (deviation 1) |
| C3 refactor neutral | Complete | M1 `cmp`-identical to M0 |
| C4 two odds lines | Complete | J2 look for human |
| C5 text | Complete | J1 native read for human |
| C6 isolation | Complete | 13 / 31 / 0 rows at M2 / M3 / M4 |
| C7 gate | Complete | +4.22 PASS at M3 and M4 |
| C8 rows and tally | Complete | V7-V9 |
| C9 docs | Complete | 5 docs |
| C10 ButcherHunt | Complete | `all checks passed` |

---

## Execution Detail

Before execution: plan revised `Blocked` → `Ready` on `master` (e652a9f; EF dual-hand-items closed dc9de33; Q1-Q5 defaults accepted by the orchestrator), start commit 47699d9. Worktree `.projexwt/2612030254-dual-attack-ruled`.

### Step 0: Worktree, ef-sim, M0, assumptions
**Planned:** worktree, ef-sim from EF `main`, M0, lint, BH, careful-pre, rowdiff.py, A1-A9.
**Actual:** as planned (ef-sim via `git archive` of EF `main` into scratch). M0 also at 2000 for the dual gate report. Census matched the plan exactly (27 kits, 15 bots, 167 rows, 36 tally; pick lists 14/1/13/14; 31 capable rows).
**Deviation:** A4 false in part: EF moves the focus only in `EnsureFocus` (when it next lists buttons), so in a press's `after` the focus is still the fallen enemy and `any_enemy(target.focused …)` finds nobody. Handled in Step 2. ef-sim has no `--checks` flag (checks run by default).
**Verification:** V0 +4.48 (4000) / +4.55 (2000) PASS; lint 0 errors, 4 known warnings.

### Step 1: Shared effects out of `shoot` and `melee`
**Actual:** `effects.shot_prep` (shoot.do's 6 entries), `effects.shot_miss` (failure cond), `effects.blade_hit` (melee's `swing_hit` call with its comment), inserted after `swing_miss`; callers reduced to one call each. Scripted exact-match move, CRLF kept.
**Deviation:** a 2-line comment on `shot_miss` (plan gave none).
**Verification:** M1 byte-identical to M0 (`cmp`); `matched.py` refs: 167/167 table and digest lines identical.

### Step 2: Value, dual effects, three buttons
**Actual:** `rules.json` `dual_shot_pen` "3" with the plan's comment; `combat.json` effects `gun_sound`, `dual_second`, `dual_roll`; actions `dual_shoot`, `dual_swing`, `dual_mixed` after `melee`, shorthand written out.
**Deviation:** (1) `dual_second`'s re-aim branch walks standing enemies with `for_each`, stops after the first (`run.dual_aimed`), moves the focus there (`{ "focus": {} }`, the enemy `EnsureFocus` would pick) and rolls if `arg.gun || target.close`, else "finds no one". (2) `dual_swing` / `dual_mixed` add `run.tight_swings` in a tight room, as `melee` does (tally only). (3) `dual_shoot`'s `uses` comment shortened.
**Verification:** lint = lint0 (A2 ✓); V3 9 + 1; scratch probe (Steps 4-5 on a copy, 200 runs): duals and second rolls as expected, a scratch-only counter showed the re-aim branch firing.

### Step 3: Text
**Actual:** 8 keys × en/ja/zh appended, CRLF, lines 1388-1395.
**Verification:** V4, lint.

### M2 (after Steps 2-3)
13 random-bot rows moved, none outside (A6 ✓); gate +4.45.

### Step 4: Bots press the dual
**Actual:** 42 exact-string pick-list edits (14/1/13/14) in 15 bots, `trader` included.
**Verification:** V5b moved exactly the planned 31, none outside; V6 +4.22 PASS (4000), +4.07 PASS (2000); `all checks passed`. Ladder not needed.

### Step 5: Kits, rows, tally, info bot
**Actual:** kits `dual-hm`, `dual-knife`; bot `careful_nodual` = Step 0's `careful` verbatim; rows 167-174 built from their twin rows; tally += `duals`, `dual_seconds`; `expect.offered` += 3 ids.
**Deviation:** the worktree's sim.json is CRLF (`core.autocrlf`; LF in the index): the script kept that.
**Verification:** V5c moved 0; gate unchanged; V7; V8 (duals > 0 on all 18 capable named rows and D rows, 0.00 on 136 non-capable and N rows; seconds/duals 0.80-0.93); V9 rows 173/174 = M0 rows 3/42 incl. digest; V11 BH `all checks passed` (2 random rows moved).

### Step 6: Docs
**Actual:** rules.md bullet; melee.md § Two weapons + Guard/intro lines; extending.md "where the numbers live" rows + patch paragraph; testing.md EF requirement, rows `167–174`, bot note, tally 38; balance.md new § Dual attack plus refreshed current tables quoting moved rows (opening table, Foundry against the Annex, consumables 61, load 74-76, trade kit/eye twins and floor, lockdown shares, row 148, dealing ceiling, Nerve note). Earlier change records kept.
**Verification:** V10 (`dual` in all five).

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2612030254-dual-attack-ruled` — 13 files, +569 / -111 (before this close commit).

### Files Modified
| File | Changes | In Plan? |
|---|---|---|
| `ExpeditionFramework/combat.json` | +3 shared effects (~87-131), +3 dual effects, `shoot`/`melee` bodies → calls, +3 actions after `melee` | Yes |
| `ExpeditionFramework/rules.json` | `dual_shot_pen` after `melee_reach` (~217-220) | Yes |
| `Localization/{en,ja,zh}.csv` | 8 keys, lines 1388-1395 | Yes |
| `sim.json` | 42 pick lists, 2 kits, `careful_nodual`, rows 167-174, tally, offered | Yes |
| `docs/{rules,melee,balance,testing,extending}.md` | as Step 6 | Yes |

### Files Created
None outside `.projex/` (log, walkthrough).

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 | V3, V8 | Pass (J2 pending) | combat.json 9 / rules.json 1; duals 0 on all 136 non-capable rows |
| C2 | V8, code | Pass (J2 pending) | seconds/duals 0.797-0.932 on 167-172 |
| C3 | V2 | Pass | `cmp` M0 = M1; 167/167 |
| C4 | V1 | Pass (J2 pending) | lint 0 errors |
| C5 | V1, V4 | Pass (J1 pending) | lines 1388-1395 ×3 |
| C6 | V5a-c | Pass | 13 random / exactly 31 / 0 |
| C7 | V6 | Pass | +4.22 (4000) M3 = M4; +4.07 (2000) |
| C8 | V5c, V7-V9 | Pass | `all checks passed`; N rows = rows 3/42 |
| C9 | V10 | Pass | 5/5 docs |
| C10 | V11 | Pass | BH `all checks passed` |

**Overall:** 10/10 deterministic checks pass; J1 (ja/zh read) and J2 (in-game buttons, sounds, re-aim) are the human's; J3 n/a (no ladder rung).

**Gate (judged at 4000; reported at both):**

| Run | 4000 | 2000 |
|---|---:|---:|
| M0 | +4.48 | +4.55 |
| M1 | +4.48 (identical) | |
| M2 | +4.45 | |
| M3 | **+4.22** | +4.07 |
| M4 | **+4.22** | +4.07 |

Top KO moves M0 → M3 (pp): row 23 random −5.7; 33 random −5.3; 13 handmade greedy −4.6; 0 random −3.8; 3 handmade careful −3.0. Mean over the 31: −1.78.

---

## Deviations from Plan

1. **Re-aim done by the press, not by EF** — Planned: read `target.focused` after EF moves the focus. Actual: `dual_second` moves the focus to the first standing enemy itself, then rolls. Reason: A4 false (EF refocuses only when listing buttons). Impact: same outcome as designed; the plan's fallback (no re-aim) would have dropped the accepted Q5 default. Recommendation: none; an EF "refocus now" effect would make this simpler if another pack needs it.
2. **`run.tight_swings` on dual swings** — tally meaning kept; table/digest unaffected.
3. **sim.json CRLF in the worktree** — plan said LF (true of the index only).
4. **M2-M4 run from scratch snapshots** — so later steps and runs overlapped; snapshots `cmp`-checked against the worktree.
5. **Step 0's log committed with Step 1** — Step 0 changed no files.

## Issues Encountered

- **Long 4000-run sims (~10-13 min each)** — ran M3/M4 at both run counts and BH in parallel from snapshots. Low.
- **Context-mode stubs** on big reads/outputs (execute spec, a matched.py report) — slices and scratch files. Low.
- **`matched.py` with the wrong sim.json** — given the 175-row sim.json and a 167-row output it reports nothing useful; each M run is judged with its own snapshot's sim.json. Low.

---

## Key Insights

**Rationale promoted:** combat.json comments (rejected `target.focused` test, no `adv` on dual shots, gun-leads rejected), rules.json `dual_shot_pen` comment, melee.md § Two weapons (why the blade leads).

### Lessons Learned
1. **Check when the framework refreshes derived state before relying on it inside `after`** — EF's focus is lazily repaired at option-build time. Read the engine, don't infer from docs.
2. **Snapshot the pack for each sim run** — lets edits and the next run proceed while a 10-minute run goes, and pins exactly what was measured.

### Gotchas / Pitfalls
- `file` reports "JSON text data" for a CRLF JSON file; use `git ls-files --eol`.
- ef-sim lint exits 1 on warnings with `--strict`; compare against the baseline warning list, not the exit code.

---

## Recommendations

### Immediate Follow-ups
- [ ] Human, in game: J2 — pistol + knife at a close enemy shows one *Strike and shoot* with two odds lines, a slash then a shot, one round spent, no button at range; two pistols: two shots ~0.45 s apart, two rounds, alarm +2; a kill on the first roll sends the second to the next enemy or "finds no one".
- [ ] Human: J1 — read the ja/zh button and line texts (`ne_action_dual_*`, `ne_dual_*`).
- [ ] Human decision (balance, not gated): two knives are now strong in the Sump (careful 17.5/16.0 → 49.5/10.8; pushing 36.5/41.9 → 79.2/14.2, beyond pistol + knife pushing 72.8/16.7). Two pistols are weaker than pistol + knife (the -3 and doubled ammo use). Both follow the ruled shape; any answer would be a new ruling (the heavy tag was deferred).
- [ ] ButcherHunt `2611291839-guard-dual-rebalance-plan.md` is unblocked: ids `dual_shoot`, `dual_mixed`, `dual_swing`, tally `duals` exist; its random rows already moved, its named bots don't press dual yet.

### Plan Improvements
- State engine-timing assumptions (A4) with the code site to check, not just docs.

---

## Related Projex Updates

| Document | Update Needed |
|---|---|
| 2612030254-dual-attack-ruled-plan.md | Complete; walkthrough + log linked; moved to closed |
| 2611291839-dual-attack-plan.md | none (abandoned, history) |
| 2611291839-guard-dual-rebalance-plan.md (ButcherHunt) | Unblocked by this close; not edited here (other repo; its own executor revises it) |
| 2611291839-dual-hand-items-walkthrough.md (EF) | none |
| 2611302101-decisions-to-review-memo.md | none (order of work item 4 continues with BH) |
