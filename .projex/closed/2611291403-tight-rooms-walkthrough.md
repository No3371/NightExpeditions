# Walkthrough: Tight rooms — cramped places hinted one room ahead

> **Execution Date:** 2026-12-02
> **Completed By:** Claude Opus 5.5 (execute-projex / close-projex, orchestrated)
> **Source Plan:** 2611291403-tight-rooms-plan.md
> **Log:** 2611291403-tight-rooms-log.md
> **Parent:** 2611291403-tight-rooms-plan.md
> **Duration:** about 40 minutes of session time (13:11 to 13:51), most of it two full sim runs (534 s at 4000 runs, 277 s at 2000)
> **Result:** Success

---

## Summary

Night Expeditions now has tight rooms, the first pack content on Expedition Framework's room traits. Each room's `tight` is decided one room ahead at the area's chance, and the player usually hears about it first (75% of tight rooms and 10% of open ones). In a tight room's fights everyone is close, there is no falling back or cover, aim caps at +3, long guns are -2 and long blades -1 to hit, an unsuppressed shot is 2 alarm, and running costs the load twice. Seven lines in three locales, nine sim rows, a new bot and kit, and four docs carry it. The matched Foundry-over-Annex KO gate passes at both run counts: **+3.65 pp at 4000** (base +3.18) and **+3.81 at 2000** (base +2.94, which failed).

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| C1 Decided one room ahead at the area's chance | Complete | `decide_ahead` on entrance, every `enter_room`, side passage; `val.tight_chance` is 0 for the boss room and the Commissary floor |
| C2 Player told before moving | Complete | Press-on info line, `{area}_ahead_tight` once per room (`tell_ahead` after the scene or a won non-boss fight), arrival line, HUD part. In-game check is the human's (J3) |
| C3 Honesty 75 / 10 | Complete | Formula in `decide_ahead`; pinned rows hear ~75% of decided rooms |
| C4 Fight rules | Complete | Long-gun test on `item.reach >= 6`, not `item.cells` (deviation 1) |
| C5 Bots | Complete | 9 bots get tight→melee; `wary` added; needed new kit `smg-noblade` |
| C6 Sim rows, clean runs, gate ≥ +3.0 | Complete | Rows 147-155; +3.65 at 4000, +3.81 at 2000 |
| C7 Lines and docs | Complete | 7 keys in en/ja/zh; melee, rules, extending, commissary, balance, testing, README |

---

## Execution Detail

### Step 0: Bind the in-flight work
**Planned:** Re-read master, bind names for distance, openers, load, rows. **Actual:** Per-enemy distance (`target.close`, `any_enemy`) and load (`val.load`) are merged; `fall_back` is the only distance opener; the plan's `item.cells >= 6` would hit every gun (pistol 10 cells), so the long-gun test binds to `item.reach >= 6` (pistol 4, SMG/shotgun 7); 3a/3b bound to the night kit's `appeared` hook; load doubling bound to `flee_dc`; sim rows start at 147 (147 rows on master), not 74. Base gate measured: +3.18 at 4000 (pass), +2.94 at 2000 (fail, pre-existing). **Deviation:** the bindings above, all within scope. Commit 94b316f.

### Step 1: Decide `tight` one room ahead
**Actual:** `rules.json` `values.tight_chance` (0 for the boss room and the Commissary floor), `effects.decide_ahead` (EF `traits`: `tight` and `heard_tight`), called from `enter_room`, the `entrance` room and `side_passage`; area vars `tight` 25/15/15, Commissary 35 with `stock_rooms` 2. Commit 8e96dce.

### Step 2: Tell the player
**Actual:** `effects.tell_ahead` (once per room via `run.ahead_told`; counts `run.heard_ahead`) after `floor_tail`, the Commissary room blocks and a won non-boss fight; `ne_room_tight` on arrival; HUD part `ne_status_tight` after the round counter (deviation: the range part named in the plan had moved into the enemy line); `press_on` info line. Commit 5136041.

### Step 3: What tight does in a fight
**Actual:** `appeared` hook sets `self.close` 1 in a tight room; `fall_back` and `cover` gated on `!room.tight`; aim cap 3; `shot_mod` -2 for reach ≥ 6; shot alarm 2; `melee_reach` -1 for reach ≥ 6; `flee_dc` load ×2; counters `tight_fights`, `tight_swings`. **Verification:** V4 as written matches only `cover` (`fall_back`'s comment pushes `when` ~360 chars out); with a 700-char window both match. Instrumented scratch run: 0 rushes and 0 far enemies in tight fights. Commit b9199c2.

### Step 4: Commissary stock aisles
**Actual:** Stock count from `run.stock_rooms`; a tight aisle's failed search is alarm 2; `docs/commissary.md` "Tight aisles". Commit 3b471b3.

### Step 5: Text in three locales
**Actual:** 7 keys each in en/ja/zh (V7 7/7/7). Commit ab8179a.

### Step 6: Sim
**Actual:** tight→melee rule in `careful`, `coder`, `greedy`, `delver`, `finisher`, `doser`, `doser_p`, `trader`, `lifter` (with `target: weakest`); bot `wary`; kit `smg-noblade` (deviation: no kit could trigger `wary`); tallies; rows 147-155. **Verification:** V2 clean, V3 clean for tallies; `wary` warns only for copied `careful` rules (its new rule picks). Commit 085f1fa.

### Step 7: Balance and the gate
**Actual:** Gate +3.65 at 4000 / +3.81 at 2000, no tuning ladder needed. `docs/balance.md` "Tight rooms" section plus re-measured headline table, knife line, side-passage rows and branch share; `docs/testing.md` rows entry, EF requirement, tallies. Commit e771c44.

### Step 8: Docs
**Actual:** `melee.md` "Tight rooms", `rules.md` "The room ahead" plus fighting bullets, `extending.md` (vars, values, patch note, optional-area bullet), README bullet. ButcherHunt checked against the branch: lint 0/0, 25 digests identical. Commit 446d544.

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611291403-tight-rooms`

### Files Modified
| File | Changes | Lines | In Plan? |
|------|---------|-------|----------|
| `ExpeditionFramework/rules.json` | `tight_chance`, `decide_ahead`, `tell_ahead`, `enter_room` hook, `flee_dc`/`shot_mod`/`melee_reach` terms | +53 | Yes |
| `ExpeditionFramework/areas.json` | entrance decide, Commissary tell/stock count/vars, area `tight` vars, HUD part | +27 | Yes |
| `ExpeditionFramework/kit.json` | press-on info, side-passage decide, aisle alarm, `appeared` close | +17 | Yes |
| `ExpeditionFramework/combat.json` | alarm, swing counter, aim cap, cover/fall_back gates, fight counter, tell after a won fight | +22 | Yes |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | 7 keys each | +7 each | Yes |
| `sim.json` | 9 bot rules, `wary`, `smg-noblade`, 3 tallies, rows 147-155 | +61 | Yes (kit not planned) |
| `docs/balance.md` | "Tight rooms" section; re-measured top tables | +108 | Yes (top tables not planned) |
| `docs/testing.md` | rows 147-155, EF requirement, tallies | +11 | Yes |
| `docs/melee.md`, `docs/rules.md`, `docs/extending.md`, `docs/commissary.md`, `README.md` | player and modder docs | +30/+21/+12/+7/+2 | Yes |
| `.projex/2611290350-melee-purpose-proposal.md` | Related Projex link to this plan and walkthrough (still Draft, left open) | +0/-0 (one line) | No (close sweep) |

### Files Created
| File | Purpose | In Plan? |
|------|---------|----------|
| `.projex/closed/2611291403-tight-rooms-log.md` | Execution log | Yes |
| `.projex/closed/2611291403-tight-rooms-walkthrough.md` | This walkthrough | Yes |

### Files Deleted
None. **Planned but not changed:** none.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 | V1 lint 0 errors; V2 clean; V5 17 refs (≥ 10) | Pass | log Steps 1, 6, 8 |
| C2 | V3 `heard_ahead` non-zero; V5; J2/J3 to the human | Pass (sim) | 0.55-1.0 warnings a night unpinned |
| C3 | pinned rows hear 2.2-3.2 of ~3 decided rooms | Pass | balance.md § Tight rooms |
| C4 | V4 (2 with widened window), V5, instrumented run | Pass | log Step 3, post-execution |
| C5 | V3: every tight→melee rule and `wary[25]` pick | Pass | log Step 6 |
| C6 | V2, V6 +3.65 (4000) / +3.81 (2000), J1 reported | Pass | log Step 7 |
| C7 | V7 7/7/7; docs | Pass | log Steps 5, 8 |

V1 note: `lint --strict` exits 1 on master and the branch alike for 4 pre-existing placeholder warnings (`ne_enemy_knifer_miss_0`, `ne_enemy_slag_bot_miss_0` in ja/zh); the branch adds 0 errors and 0 warnings.

**Overall:** 7/7 criteria passed in the sim; J2 (prose) and J3 (one in-game play) are left to the human.

---

## Deviations from Plan

1. **Long-gun test `item.reach >= 6` not `item.cells >= 6`.** Cells are grid cells (pistol 10), so the planned test hit every gun; reach matches the plan's stated intent. Plan should be read with reach.
2. **3a/3b via the `appeared` hook** instead of editing every fight opener and joiner: one place, same result (0 far enemies in tight fights).
3. **Load doubling on `flee_dc` only**, the fight's evasion.
4. **Rows 147-155, not 74-82**; J1's comparisons map to 152 vs 66/147 and 153 vs 69/150.
5. **New kit `smg-noblade`** so the `wary` rule can fire.
6. **HUD part after the round counter** (the planned anchor had moved).
7. **Extra docs:** balance.md's existing tables re-measured (the dice stream moved every row); testing.md tally count corrected to 31.

## Issues Encountered

- **close-precheck fails in a worktree** ("cannot resolve plan repository identity"), as before; the checks it makes were done by hand (worktree clean, master clean of tracked changes, branch current).
- **V4's 300-char window** is too short for `fall_back`; recorded, not changed.
- **Context-mode stubs** large reads; all edits were exact-match scripts with sizes logged.

---

## Key Insights

**Rationale promoted:** `docs/melee.md` § Tight rooms (why the pistol and knife win, what the warning is for), `docs/rules.md` § The room ahead (why decided a room early), `docs/balance.md` § Tight rooms (the shared Annex/Foundry chance keeps the gate; stacking with plated).

### Lessons Learned
1. **Sim bots decide the balance table.** Gun kits lose 3-8 pp clears mostly because the bots swing the knife in every tight fight; a player who keeps the pistol or heeds the warning does better. The headline tables now carry that policy.
2. **A rule that draws dice in every room moves every digest.** Expect it and re-capture, don't compare.

### Gotchas / Pitfalls
- `item.cells` reads like "size" but is grid area; the long/short distinction lives in `item.reach`.
- Regex-window checks in a plan break on comments in the pack JSON.

---

## Recommendations

### Immediate Follow-ups (human)
- [ ] J2: read the 7 lines in ja and zh for house style; the hint must read as a hint.
- [ ] J3: one in-game play: press-on info line, the log line, the HUD part, and a tight fight without fall back or cover.
- [ ] Answer plan Q1-Q5 (chances, hint accuracy, plated stacking threshold, Commissary aisle effect, intel follow-up).

### Future Considerations
- Row 150 (every Foundry room tight, SMG careful with knife policy) is harsh: KO 34.1 vs 23.4. Not a real night (one room in six or seven is tight), but a policy question for the bots.
- Master's 4 placeholder lint warnings make `lint --strict` exit 1 for every plan; worth a patch.

### Plan Improvements
- Bind field names (cells vs reach) in Step 0 before writing criteria around them.
- Make V4 a structured JSON check, not a regex window.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611291403-tight-rooms-plan.md | Complete, Walkthrough and Log links, moved to closed/ |
| 2611291403-tight-rooms-log.md | Complete, moved to closed/ |
| 2611290350-melee-purpose-proposal.md | Still Draft (M6 only addressed); Related Projex links this plan and walkthrough |
| 2611291403-room-traits-ahead-plan.md (EF) | Already closed in EF; first consumer now shipped (no edit, other repo) |

---

## Appendix

### Test Output
```
matched gate (Foundry over Annex KO), 4000 runs/row:  base +3.18  ->  branch +3.65  PASS
matched gate, sim.json default 2000 runs/row:         base +2.94  ->  branch +3.81  PASS
ef-sim run (4000 and 2000): exit 0, no ERROR/FAIL; 0 of 147 old digests identical (expected)
ButcherHunt with this branch: lint 0 errors 0 warnings; 25 digests identical to master NE
```

### References
Branch commits: 94b316f, 8e96dce, 5136041, b9199c2, 3b471b3, ab8179a, 085f1fa, e771c44, 446d544, c5b3838 (squashed on close).
