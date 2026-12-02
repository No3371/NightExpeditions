# Walkthrough: Cover and guard — cover is for shots, a blade in hand turns blows aside

> **Execution Date:** 2026-12-03
> **Completed By:** Claude Opus 5.5 (execute-projex / close-projex subagent; do-projex and two verify-projex sub-subagents, Opus)
> **Source Plan:** 2611291839-cover-and-guard-plan.md
> **Parent:** 2611291839-cover-and-guard-plan.md
> **Log:** 2611291839-cover-and-guard-log.md
> **Duration:** ~1 h (01:42-02:45; four 4000-run measurements in parallel)
> **Result:** Success

---

## Summary

Cover now gives nothing against a blow from a close enemy (+4 lost, nothing more). New tactics action **Guard**: melee weapon in hand, someone close, d20 vs DC 6 / 9 / 13 by reach (tight room: a long weapon at 9); a pass gives +4 (+5 with two blades) against close blows for the enemies' turn; a turned blow opens the attacker (+3 to your next swing). Bots cover only against aimed shots and guard heavy blows on a coin. Gate **+4.48 pp PASS at 4000** (+4.55 at 2000; was +3.75 / +3.92); no ladder rung. All pack data, text in en/ja/zh, five docs.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| C1 values + `enemy_attack` dc | Complete | `player.defense - val.cover_blow + val.guard_vs`; 7 values, `cover_blow` 4 |
| C2 Guard action | Complete | offered on melee in hand + any close enemy; clears cover; d20 vs `val.guard_dc` |
| C3 block opens | Complete | `ne_guard_block`, block sound, `opened` (2 turns), `melee_mod` +3, `ne_info_opened` |
| C4 cover lines, HUD | Complete | miss-cover line only for non-close-blows; `ne_cover_pinned` in close-in and `charge`; cover info; HUD `ne_status_guard` |
| C5 text | Complete | 10 keys × 3 locales, lines 1378-1387; lint 0 errors, 4 warnings (= base). Native read (J1) → human |
| C6 bots, rows, tally | Complete | 12 cover edits, 11 guard rules, 2 info bots, rows `163–166`, `guards`/`blocks`, `expect.offered` guard |
| C7 gate | Complete | M0 +3.75, M1 +4.11, M2 +3.34, M3 **+4.48** (4000); 2000: +4.55 |
| C8 docs | Complete | rules, melee, extending, balance (§ Cover and guard + full refresh), testing |
| C9 ButcherHunt | Complete | `all checks passed`; 18/25 digests moved (gun rows lose) |

---

## Execution Detail

### Step 0: Worktree, base, M0
**Planned:** worktree; ef-sim from EF main; M0; verify A1-A9.
**Actual:** worktree `.projexwt/2611291839-cover-and-guard` off master 183ebbf; ef-sim built from `git archive` of EF main efb4d8d into scratch; snapshot `snap0`; M0 4000 + 2000 + lint + ButcherHunt in background. A1-A5, A7, A8 ✓ at the sites; A9 reaches from the closed melee-model plan's measured facts.
**Deviation:** A6 drift — 12 bots carry the cover rule (plan: 8, 9 with `trader`): `wary`, `steadier`, `steadier_p` landed since. Applied to all (careful-family copies). Rows appended as `runs[163..166]`.

### Step 1: Values and statuses
**Actual:** `rules.json` as planned (`room.tight` term kept, A7 ✓); `melee_mod` comment added naming the rejected "second cover". 84418 → 87038 bytes.
**Deviation:** Step 6's CSV rows written here (statuses' names must resolve for lint at every commit); the plan already moved them before M1.

### Step 2: `enemy_attack` reads cover and guard; pinned line
**Actual:** five anchors in `combat.json` as planned. **Verify-projex: Verified** (logic vs EF check semantics; M0/M1 reproduced; ButcherHunt on the step snapshot passes).

### Step 3: Cover info; M1
**Actual:** `cover` info line; `snap1`; M1 gate +4.11.

### Step 4: Guard action, opened info, HUD
**Actual:** as planned, plus `guarding` cleared at `combat_start` and `combat_end` (plan text) and a comment on tight rooms (guard is the only defence there). `areas.json` HUD part.

### Step 5: Bots, rows, tally; M2, M3
**Actual:** scripted (`step5b.py`); M2 +3.34, M3 +4.48 PASS; 200-run probe first (guards/blocks fire). **Verify-projex: Verified** (its own 4000-run rerun byte-identical to `m3.txt`).
**Deviation:** 12 / 11 bots, not 8 / 7 (Step 0). No ladder.

### Step 6: Text
**Actual:** done in Step 1's commit (see there). V8 ✓.

### Step 7: Docs
**Actual:** rules.md (Cover, Guard bullets; tight-rooms and enemy-lines bullets; Nerve "or guarding"), melee.md (§ Guard with DC bands; `Guard DC` column in the game's weapons table; tight-rooms bullet; For modders), extending.md (blow/close-blow/cover/guard/opened contract paragraph; lines sentence), testing.md (rows `163–166`, bot note, tally 36), balance.md (§ Cover and guard by the executor; every other current table refreshed by a do-projex sub-subagent, 149 exact replacements, records kept as records, § Nerve gains a closing paragraph with today's figures).
**Deviation:** rules.md § Nerve line and the `Guard DC` column are small additions beyond the plan's list, for consistency.

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611291839-cover-and-guard` (14 files, +641 / −236 before close docs)

### Files Modified
| File | Changes | In Plan? |
|---|---|---|
| `ExpeditionFramework/rules.json` | 7 values after `melee_reach`; `melee_mod` +3 vs `target.opened`; statuses `guarding`, `opened` | Yes |
| `ExpeditionFramework/combat.json` | `enemy_attack` dc, failure branch, pinned line; `charge` pinned line; `cover` info; `guard` action; `melee` opened info; `guarding` clears | Yes |
| `ExpeditionFramework/areas.json` | HUD `player.guarding` part | Yes |
| `Localization/{en,ja,zh}.csv` | +10 keys each | Yes |
| `sim.json` | cover rule ×12, guard rule ×11, `careful_oldcover`, `careful_noguard`, rows `163–166`, tally, offered | Yes |
| `docs/rules.md`, `melee.md`, `extending.md`, `balance.md`, `testing.md` | as Step 7 | Yes |

### Planned But Not Changed
| File | Planned Change | Why Not Done |
|---|---|---|
| `tools/matched.py` | only if rows renumbered | no Annex rows added |

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 | V1, V3 | Pass | lint 0 errors / 4 warnings (= base); dc grep 1 |
| C2 | V3, V5 | Pass | `"id": "guard"` 1; `expect.offered` guard; M3 all checks passed |
| C3 | V3, V7 | Pass | blocks > 0 in 142 rows, 0 only where no guard is possible |
| C4 | V3 | Pass | `ne_cover_pinned` 2 sites; HUD part; in-game J2 → human |
| C5 | V1, V8 | Pass | lines 1378-1387 ×3; J1 → human |
| C6 | V5, V7 | Pass | 10 of 11 guard rules fire (`wary` has no blade row) |
| C7 | V4, V6 | Pass | 4 M-lines in log; +4.48 (4000), +4.55 (2000) |
| C8 | V9 | Pass | `Guard` in all 5 docs (extending.md fixed to 1) |
| C9 | V2 | Pass | ButcherHunt `all checks passed` |

**Overall:** 9/9 (J1, J2 human; J3: no rung applied, cover stays at no help against close blows).

---

## Deviations from Plan

1. **Bot count** — 12 cover edits / 11 guard rules instead of 8 / 7: three careful copies landed since planning. Same intent ("every bot with the rule but `shooter`").
2. **Text with Step 1** — CSV rows committed with the statuses that name them.
3. **Row numbers** — appended rows are `runs[163..166]`; the Step 5 entry's "164-167" counted from 1 (corrected in the log).

## Issues Encountered

1. **Stale log claim** — the measurements entry said the Annex rows lost more; it is the Foundry rows (KO 46.60 → 48.10 vs 42.85 → 43.63). Corrected in a later log entry. Severity low.
2. **V9 miss** — extending.md had no capitalised "Guard"; fixed (links melee.md § Guard).

---

## Key Insights

**Rationale promoted:** melee.md § Guard (why an action, not a passive parry); balance.md § Cover and guard (what each half of the change did).

### Lessons Learned
1. **Info twins split a two-part change cleanly** — rows `163–166` reproduce M1's and M2's reference rows exactly, so one final run shows the nerf and the guard apart without keeping the intermediate runs.
2. **Sim luck inflates roll rates** — guard passed ~66% at DC 9 and cover ~84.5% at DC 6 in `--checks`: area luck 50 rerolls low faces (game: 0-15%). Quote die odds from the DC, not from `--checks`.

### Gotchas / Pitfalls
1. **context-mode stubs** — large greps and reads (and the do-projex's log append) needed slice reads or a byte-prefix check before reuse; the log was appended by byte, never rewritten from a read.
2. **`lint --strict` exits 1 on warnings** — compare the warning lines to base, not the exit code.

### Technical Insights
- Guarding on a coin against every heavy blow costs the bots about what the old cover habit did: final careful ≈ `careful_oldcover` (Foundry SMG 27.9 / 25.5 vs 28.0 / 25.5 cleared / KO), while dropping cover against heavy blows alone is better than before the change (33.6 / 21.9). A knife guard (60%) is worth less than a shot.

---

## Recommendations

### Immediate Follow-ups (human)
- [ ] J1: native read of the 10 ja / zh lines.
- [ ] J2 in game: guard a heavy blow with a knife (block line, sound, "Opened up" on the next swing's button); take cover and let a brute close (pinned line, no cover-miss line on its blow); HUD "GUARDING".
- [ ] Design call: the bots' guard rule makes the careful player ~3.6 pp KO worse than not guarding (balance.md § Cover and guard). Guard values stayed as ruled; a stronger guard (e.g. 2 turns, or DC 9 → 8 for reach 5) is a later decision if the player experience matches the sim.
- [ ] balance.md now states (do-projex refresh): dealing ceiling holds for 5 of 9 Deal rows (Foundry 139 / 140 are 3.1 / 4.0 KO under row 8), Foundry trade-eye twins 2.7–4.1 under row 8: caused by the cover change raising gun rows' KO; no tuning applied.

### Future Considerations
- ButcherHunt `2611291839-guard-dual-rebalance-plan.md`: its gun rows lose (`bh_hunt` gun 41.8% → 34.1% cleared); its hunter bot should learn guard.
- `bots.wary`'s guard rule never fires (blade-less row); harmless WARN.

### Plan Improvements
- Count bots by "has the cover rule" rather than by name list; queues add careful copies.

---

## Related Projex Updates

| Document | Update Needed |
|---|---|
| 2611291839-cover-and-guard-plan.md | Complete, closed with this walkthrough |
| 2611291839-cover-and-guard-log.md | Complete, closed |
| 2611291839-dual-attack-plan.md | Stays active (Escalated for re-plan); unblocked by this — `opened` and `guard_def` exist as it assumed |
| 2611290350-melee-purpose-proposal.md | Stays active (other directions open); its guard direction is delivered here |
| ButcherHunt 2611291839-guard-dual-rebalance-plan.md | Stays active; re-measures the Butcher with guard |

---

## Appendix

### Branch commits (squashed on close)
```
a20a5f3 projex: step 0 - bind and reference run
1a2163e projex: step 1 - guard values, statuses and their text
a4110ec projex: step 2 - enemy blows read cover and guard
f36c3d9 projex: step 3 - cover says what it stops
a27239d projex: step 4 - guard, the opened swing and the HUD line
02cb2d9 projex: step 5 - bots guard heavy blows, info rows
889d765 projex: step 5 - four measurement runs, gate holds at 4000
2289e1a projex: step 7 - cover and guard in the docs
4af0975 projex(do): step 7 - balance tables from the final run
7ead18d projex: step 7 - extending names the Guard, verification logged
abe84ec projex: complete cover-and-guard
```

### Measurement files (session scratch, not in any repo)
`orch/cover-and-guard/`: `m0.txt`, `m1.txt`, `m2.txt`, `m3.txt` (4000), `m0-2000.txt`, `m3-2000.txt`, `*-matched.txt`, `base-bh.txt`, `final-bh.txt`, snapshots `snap0`-`snap3`, `efsim` (EF main efb4d8d).
