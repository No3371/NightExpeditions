# Walkthrough: branch-bosses

> **Execution Date:** 2026-11-29
> **Completed By:** Claude (execution + close subagents, orchestrated)
> **Source Plan:** 2611290020-branch-bosses-plan.md
> **Parent:** 2611290020-branch-bosses-plan.md
> **Log:** 2611290020-branch-bosses-log.md
> **Duration:** one session
> **Result:** Success

---

## Summary

Six side-passage bosses landed, two per area: trapper leaders (wrecker chief, looter ringleader, scrap boss) in `pools.branch_trappers`, elite regulars (scav chief, enforcer sergeant, heavy slag bot) in `pools.branch_elites`, with 72 texts × 3 languages. Trappers switched on (`branch_trappers: 50` per area); sim bot `delver` pays, hands over or fights the toll. All deterministic checks pass; V7 accepted on intent (pre-existing warnings only). Branch based on `master` `3d00d5b`; master did not move before close, no rebase.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| C1 six bosses, `boss` tag, `read_boss` + `weak_point` | Complete | lint clean, fights run in sim |
| C2 pools filled, `bosses` untouched, `branch_trappers: 50` ×3 | Complete | `rumour_keys.py` unchanged result |
| C3 72 keys, en/jp/zh line-parallel | Complete | V1 `[15, 15, 15, 9, 9, 9]` |
| C4 sim passes, shares in range, deal taken, gates | Complete | rows are 58–60 (plan said 57–59) |
| C5 docs | Complete | plus `docs/testing.md` (unplanned, became false) |

---

## Execution Detail

### Step 1: Texts

**Planned:** append the plan's three CSV blocks (72 keys each) in order.
**Actual:** blocks extracted from the plan by script, appended with CRLF endings (files have no BOM). No key pre-existed. 1014 → 1086 lines per file.
**Deviation:** none.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Localization/en.csv` | Modified | Yes | lines 1015–1086 appended |
| `Localization/jp.csv` | Modified | Yes | lines 1015–1086 appended |
| `Localization/zh.csv` | Modified | Yes | lines 1015–1086 appended |

**Verification:** V1 prints `[15, 15, 15, 9, 9, 9]`, exit 0.
**Issues:** en `_toll` lines are quote-wrapped like the `rumour_*` lines → 3 extra lint warnings (see Issues).

### Step 2: Enemy definitions

**Planned:** six definitions after each area's last boss, copied shape.
**Actual:** wrecker chief + scav chief after `ne_enemy_sluice_boss`; ringleader + sergeant after `ne_enemy_drone_swarm`; scrap boss + heavy slag bot after `ne_enemy_slag_leader`. Numbers, tags, behaviours, attacks, drops, weak points per plan table; elites copy the regular's two attacks whole (heavy slag bot incl. `sound`); heavy slag bot's weak point copies the drone swarm's `ne_weak_scan_kept` say + `weak_hit { lost: 2 }`. Each has a JSONC comment (what, which pool, why no `_rumor`); the sergeant's names the rejected `enforcer` tag and its cost.
**Deviation:** none.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/enemies.json` | Modified | Yes | +116 at 307–422 (Sump pair), +120 at 716–835 (Annex pair), +124 at 1110–1233 (Foundry pair); 23 → 29 enemies |

**Verification:** V2 `ef-sim lint` exit 0, `0 error(s), 34 warning(s)` (base 31 + 3 `_toll` quote warnings).

### Step 3: Pools and the trappers switch

**Planned:** fill both pools ×3, `"branch_trappers": 50` in each area's `vars` with a comment at the first.
**Actual:** as planned. The Sump pool comment's last sentence ("No area sets branch_trappers in vars yet ...") became false: dropped, its warning moved into the new `vars` comment. `bosses` pools untouched.
**Deviation:** comment wording adjusted for truth (minor).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/areas.json` | Modified | Yes | Sump vars comment + var at 258–261; pool lines 282–283, 298, 305, 321, 328; +10 / −8 |

**Verification:** V2 output identical to Step 2. V3/V4 run in Step 4 (need bot rules + `expect.offered`).

### Step 4: Sim, docs and re-measure

**Planned:** two `delver` toll rules before its first `val.scene.event` rule; `expect.offered` + 3 ids; docs; re-measure at 4000.
**Actual:** rules inserted (now rule indices 13, 14; `side_passage` 22 → 24); `expect.offered` extended. Docs: `side-passages.md` ("Who waits at the end" table with numbers / weak point / effect, sizes, elites, sergeant not an enforcer; lure share 50; stale "no area sets branch_trappers yet" replaced; Testing paragraph re-measured), `extending.md` (two pool rows + key bullet with `pools.branch_elites` patch line), `balance.md` (re-written from a 4000-run measure), `README.md` 23 → 29, `testing.md` (unplanned). A follow-up commit (`33ec0a2`) changed the sizes bullet to "about the size of its area's night bosses" after review found the numbers not strictly inside the existing ranges.
**Deviation:** rows 58–60 not 57–59; `docs/testing.md` edited; sizes wording.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `sim.json` | Modified | Yes | 201–202 toll rules; 373–374 `expect.offered` |
| `docs/side-passages.md` | Modified | Yes | 25, 62–63, 72–92 (new section), 139–140 |
| `docs/extending.md` | Modified | Yes | 159–160 pool rows, 184–187 key bullet + patch line |
| `docs/balance.md` | Modified | Yes | 18–24, 27, 32–37, 39–40, 47, 51–52, 54, 56–57 re-measured |
| `README.md` | Modified | Yes | 106: "The 29 enemies" |
| `docs/testing.md` | Modified | No | 42–48, 63–64: `delver` entry and tally note no longer true |

**Verification:** V3–V7, matched, rumour keys, Release build (below).

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611290020-branch-bosses`

### Files Created
None outside `.projex/` (this walkthrough; the log was created at execution start).

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/enemies.json` | 6 boss definitions | +360 | Yes |
| `ExpeditionFramework/areas.json` | pools, var, comment | +10 / −8 | Yes |
| `Localization/en.csv` / `jp.csv` / `zh.csv` | 72 keys each | +72 each | Yes |
| `sim.json` | 2 bot rules, 3 offered ids | +4 / −1 | Yes |
| `docs/side-passages.md` | bosses section, re-measure | +26 / −7 | Yes |
| `docs/extending.md` | pool rows, keys | +6 | Yes |
| `docs/balance.md` | 4000-run re-measure | +22 / −19 | Yes |
| `README.md` | enemy count | +1 / −1 | Yes |
| `docs/testing.md` | delver / tally notes | +9 / −7 | No |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

All runs: ef-sim built from Expedition Framework `9ff6527` via `git archive` into the session scratchpad (snapshot file list = `git ls-tree 9ff6527`).

| ID | Result | Evidence |
|----|--------|----------|
| V1 | ✓ | `[15, 15, 15, 9, 9, 9]`, exit 0 |
| V2 | ✓ | lint exit 0, `0 error(s), 34 warning(s)`; 3 new = `ne_enemy_{wrecker_chief,ringleader,scrap_boss}_toll is wrapped in quotes, which the game removes` (accepted) |
| V3 | ✓ | `run --runs 2000 --digest --tally` exit 0, no `FAIL`, no missing text, toll ids offered |
| V4 | ✓ | rows `runs[58..60]`: `branch_new_boss [0.81, 0.78, 0.81]`, `branch_trap [0.51, 0.49, 0.5]`, `branch_paid [0.02, 0.11, 0.09]`, exit 0 |
| V5 | ✓ | `tools/matched.py` exit 0 (`matched pairs: 20, excluded Annex rows: 1`, gate `+3.83 pp` @2000, `+3.91 pp` @4000, bar +3.0); `tools/rumour_keys.py` exit 0 (`missing: 0, never said: 0, story mismatches: 0`) |
| V6 | ✓ | `2`, `True` |
| V7 | ✓ on intent | not empty, never was: master prints `bots.delver[3,4,8,9,14,16,20]`, branch the same rules shifted by two `[3,4,8,9,16,18,22]`; no warning for `delver[13]`, `[14]` (toll) or `[24]` (`side_passage`) |
| Build | ✓ | NE Release build with `-p:GameManaged`, `-p:ZohApi`, `-p:InstallDir=<scratch>`: 0 warnings, 0 errors; nothing copied to `Mods/`; `bin/` `obj/` removed |

4000-run measure (rows 58–60, KO / cleared): Sump 7.4 / 90.7 (was 11.1 / 89.1), Annex 65.4 / 25.9 (was 78.0 / 22.9), Foundry 76.7 / 16.6 (was 81.8 / 19.1). Offer share over 16 baseline gun-kit rows 12.4%.

**Overall:** C1–C5 pass (V7 on intent, accepted by orchestrator). Judgment checks (in-game read, prose, jp/zh, difficulty feel) remain the user's.

---

## Deviations from Plan

1. **Row indices** — plan 57–59, actual 58 / 59 / 60 (row 57 is keypad `coder`). V4 and docs use 58–60. Plan text left as written.
2. **V7 expectation** — "no output" impossible: master already warns for seven copied `greedy` rules in `delver` (documented in `testing.md`). Checked that the three new rules fire instead.
3. **`docs/testing.md`** — not in plan; its `delver` entry ("one rule more", "only `bots.delver[22]` has to fire") and tally note ("the last three read 0 ... while the pools are empty") became false.
4. **Boss sizes wording** — plan claimed numbers sit inside each area's boss range; not exact (heavy slag bot hp 30 vs Foundry 22–28; scrap boss / heavy slag bot def 13 vs 14; Sump pair 1d8 vs 1d6 / 2d3). Numbers kept; doc says "about the size of its area's night bosses". Accepted for the user to judge.
5. **Status commit** — In Progress committed on the ephemeral branch, not base (orchestrator rule).

---

## Issues Encountered

### en `_toll` quote marks
- **Description:** lint: the game strips a value's wrapping quotes, so en demands show without quote marks; jp 「」 / zh “” keep theirs. Same as every `rumour_*` speech line.
- **Severity:** Low
- **Resolution:** kept, matching the `rumour_*` convention per plan; showing marks needs `"""text"""` for those lines too — user's call.

---

## Key Insights

**Rationale promoted:** `docs/side-passages.md` (who waits at the end, sergeant not tagged `enforcer`, sizes), `docs/extending.md` (pool key requirements); JSONC comments in `enemies.json` / `areas.json` carry the rest.

### Lessons Learned
1. **Pinned sim rows drift** — another plan added a row before them; always re-derive indices from digest lines, not the plan.
2. **"No warnings" checks need a baseline** — V7 should have been written as "no warning naming the new rule indices", measured against master.
3. **Range claims in plans** — state numbers, not "inside the range", or check the claim at plan time.

### Gotchas / Pitfalls
- Lure die drawn on every noticed offer shifts every row's dice stream: all baseline numbers move by noise (≤ 2.5 pp), so `balance.md` needs a full re-write from one run, not spot edits.

### Technical Insights
- In rows 59/60 `branch_paid` (≈0.11 / 0.09) exceeds the not-KO-not-clear share (8.7% / 6.7%): ≈2% of deeper nights pay and still get knocked out or cleared — likely walk-home risk at the half health the bot pays at. Branch-routes behaviour, not acted on.

---

## Recommendations

### Immediate Follow-ups
- [ ] In-game: reach all six; read intro / look / hit / miss / down / weak lines; check pay / hand over / fight.
- [ ] Decide en `_toll` (and `rumour_*`) quote marks.
- [ ] jp / zh names (難破屋の頭 / 打劫船头目 in particular) want a native ear.

### Future Considerations
- Own drop tables for the six (D3) once `loot.json` is free.
- Tune lethality of rows 59/60 (Annex KO 65%, Foundry 77%) if passages feel too punishing.

### Plan Improvements
- Cite sim rows by bot/area, not index.

---

## Related Projex Updates

| Document | Update Needed |
|----------|---------------|
| 2611290020-branch-bosses-plan.md | Complete, walkthrough + log linked, moved to closed |
| 2611290020-branch-bosses-log.md | Status Complete (already), moved to closed |
| 2611290001-branch-routes-plan.md | Already closed; references this plan by filename, no edit |

### New Projex Suggested
None required.

---

## Appendix

### Commits squashed
```
f0a9e6b projex: complete branch-bosses
33ec0a2 projex: step 4 - side-passage boss sizes stated as measured
a6cc304 projex: step 4 - delver pays or fights the toll, docs and re-measure
f2d99ff projex: step 3 - fill side-passage pools, trappers on half of lures
fa4eaae projex: step 2 - six side-passage boss definitions
599b683 projex: step 1 - side-passage boss texts in three languages
92fc009 projex: start execution of branch-bosses
```
