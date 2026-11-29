# Walkthrough: Commissary guard tweaks

> **Execution Date:** 2026-11-29
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; close by close-projex subagent, orchestrated)
> **Source Plan:** 2611291436-commissary-guard-tweaks-plan.md
> **Parent:** 2611291436-commissary-guard-tweaks-plan.md
> **Log:** 2611291436-commissary-guard-tweaks-log.md
> **Duration:** ~55 min (log 15:00 → 15:55, incl. two 4000-run sims)
> **Result:** Success (J2 in-game check pending for the user)

---

## Summary

NE Commissary job (`ne_commissary`): second stockroom now rolls a guard round (15% + 5 × alarm) with stockroom cover making the hide 2 easier; seen cost raised to −0.75 security / −3 lower level; a night with any fight books −1.5 / −3.5 instead, with its own night-log lines. New tally `commissary_fought`; rows 71–73 re-run and written into `docs/balance.md`. All deterministic gates pass; rows 0–70 byte-identical. No EF change.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| Guards from room 2, slightly easier to evade | Complete | `commissary_stock` rolls `commissary_watch` at depth ≥ 2; hide DC `val.sneak_dc − run.commissary_cover` (2 in stockroom, 0 on floor) |
| Engaging guards costs rep | Complete | `run.commissary_fought = run.fights > 0`; fought −1.5 / −3.5 replaces seen cost |
| Overall rep penalty up a bit | Complete | Seen −0.5 → −0.75 security, −2.5 → −3.0 lower level |
| Sim + docs carry the numbers | Complete | Rows 71–72 re-measured; 4 docs updated |

---

## Execution Detail

> Derived from `git log`/`git diff master...projex/2611291436-commissary-guard-tweaks` and the execution log. Steps 1–4 landed as one commit (`fccc0a3`), Step 5 log-only (`c83f889`), Step 6 docs (`30ad1ae`), completion (`087eb49`).

### Step 1: Room-2 guard and stockroom cover

**Planned:** stockroom sets `run.commissary_cover 2` and rolls `commissary_watch` at `run.depth >= 2 && dice(1,100) <= 15 + 5 * run.alarm`; floor resets cover to 0; hide `dc` subtracts cover; hide `info` → `cases` with stockroom variant; comments rewritten.
**Actual:** exactly as planned.
**Deviation:** None.

| File | Change | Planned? | Details |
|---|---|---|---|
| `ExpeditionFramework/areas.json` | Modified | Yes | L5–14: rooms comment rewritten (stockroom guard, cover, rejected `run.depth`-based cover); `commissary_stock.enter` + cover set + room-2 `if`; L16: floor `set run.commissary_cover 0` |
| `ExpeditionFramework/events.json` | Modified | Yes | L141–145: `commissary_watch` comment (stockroom source, bolt not eased + why); L149–151: hide `info` cases, `dc: "val.sneak_dc - run.commissary_cover"` |

**Verification:** V12 `areas.json:1`, `events.json:1` (re-run at close ✓). CRLF kept.

### Step 2: Seen and fought costs

**Planned:** `run_end` sets `run.commissary_fought`; each faction's single `reputation` uses `value_x100` ternary and a `night_log` `cases` (fight key first).
**Actual:** as planned; "Spotted means seen…" bullet kept.
**Deviation:** None.

| File | Change | Planned? | Details |
|---|---|---|---|
| `ExpeditionFramework/areas.json` | Modified | Yes | L297–304: cost comment (amounts, anchors, rejected second effect pair / per-fight cost); L318: `set run.commissary_fought`; L320–325: security `-150 : -75`, lower_level `-350 : -300`, cases night logs |

**Verification:** V11 count `2` (re-run at close ✓).

### Step 3: Text in en, ja, zh

**Planned:** 3 keys × 3 languages at same line numbers.
**Actual:** scratch CRLF-preserving script inserted `ne_commissary_watch_hide_info_stock` (L1180), `ne_commissary_rep_security_fight` (L1189), `ne_commissary_rep_lower_fight` (L1190) in each file; 1208 → 1211 lines.
**Deviation:** None (self-executed; plan allowed it).

| File | Change | Planned? | Details |
|---|---|---|---|
| `Localization/en.csv` | Modified | Yes | +3 lines (1180, 1189–1190) |
| `Localization/ja.csv` | Modified | Yes | +3 lines, full-width punctuation, `（{0}）` |
| `Localization/zh.csv` | Modified | Yes | +3 lines, full-width punctuation, `（{0}）` |

**Verification:** V4 (counts equal, keys per line equal, placeholder sets equal bar two pre-existing base mismatches); V1 lint `0 error(s), 31 warning(s)`, WARN set equal to base; J1 native read.

### Step 4: Tally counter

**Planned/Actual:** `sim.json` `tally` + `"commissary_fought"` after `"commissary_spotted"` (17 names). L530.
**Deviation:** None. Committed with Steps 1–3 (one behavior change).

### Step 5: Run the gates and take the numbers

**Planned:** V1–V10 + read rows 71–72.
**Actual:** ef-sim from EF main checkout (`2d35a76`, code = `cf18f42`) on worktree and base; matched.py against base refs. Numbers equal the plan's probe.
**Deviation:** EF HEAD not `cf18f42` (doc-only commit over it) — V10 holds in substance. No files changed (log only).

| Row | Cleared | KO | Extracted | Fights | Items | Food cr | Drop cr | Spotted | Fought | Security/run | Lower/run |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| lifter (71) | 0.0% | 0.0% | 100% | 0.12 | 5.76 | 107 | 1.51 | 0.25 | 0.11 | −0.27 | −0.81 |
| greedy (72) | 99.0% | 0.7% | 99.3% | 0.80 | 9.82 | 182 | 15.83 | 0.46 | 0.46 | −0.69 | −1.61 |

Base for comparison: lifter spotted 0.21 (−0.11 / −0.53), greedy 0.44 (−0.22 / −1.10).
Digests: only `runs[71]` `ba24dac7…` → `81e53760…`, `runs[72]` `0e4db7de…` → `7c8e8dfd…`, `runs[73]` `84ec6468…` → `bde88aa2…` — expected, room-2 roll changes RNG stream of every Commissary row.

### Step 6: Docs

**Planned:** commissary, balance, reputation, testing docs per plan list.
**Actual:** as planned; first balance.md draft quoted old amounts and tripped V6 → reworded.
**Deviation:** verify-projex (Encouraged) skipped; replaced by deterministic J3 script checking every rows 71–72 cell and prose figure against `run.txt` → `J3 PASS`.

| File | Change | Planned? | Details |
|---|---|---|---|
| `docs/commissary.md` | Modified | Yes | L11 intro; L45 rooms table; L51–58 guard's round (room 2 `15 + 5 × alarm`); L63–64 hide row + "next guard"; L101–113 Being seen → Seen/Fought columns, fight log lines, "replaces, not on top", scale paragraph |
| `docs/balance.md` | Modified | Yes | L146–174 § The Commissary job: table + `Food credits / run`, `Fought`; lifter note; Credits; Reputation; Neutrality |
| `docs/reputation.md` | Modified | Yes | L22–23 split seen/fought amounts; L27 "higher amount instead" |
| `docs/testing.md` | Modified | Yes | L68 lifter note "from room 2"; L84 "seventeen"; L93–95 `commissary_fought` entry |

**Verification:** V6 no output; V7 all ≥ 1 (both re-run at close ✓); J3 PASS.

---

## Complete Change Log

> **Derived from:** `git diff --stat master...projex/2611291436-commissary-guard-tweaks` — 12 files, +205 / −57.

### Files Created
| File | Purpose | Lines | In Plan? |
|---|---|---|---|
| `.projex/2611291436-commissary-guard-tweaks-log.md` | Execution log (moved to `closed/` at close) | 108 | Yes (workflow) |
| `.projex/closed/2611291436-commissary-guard-tweaks-walkthrough.md` | This record | — | Yes (workflow) |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|---|---|---|---|
| `ExpeditionFramework/areas.json` | Stockroom guard + cover, floor reset, fought var, `value_x100` costs, cases logs, comments | 5–16, 297–325 | Yes |
| `ExpeditionFramework/events.json` | Watch comment, hide info cases, hide DC − cover | 141–151 | Yes |
| `Localization/en.csv` / `ja.csv` / `zh.csv` | +3 keys each | 1180, 1189–1190 | Yes |
| `sim.json` | Tally + `commissary_fought` | 530 | Yes |
| `docs/balance.md` | Commissary section re-run | 146–174 | Yes |
| `docs/commissary.md` | Job page | 11–113 | Yes |
| `docs/reputation.md` | Commissary rows | 22–27 | Yes |
| `docs/testing.md` | Tally list, lifter note | 68–95 | Yes |
| `.projex/2611291436-commissary-guard-tweaks-plan.md` | Status, Log, Completed, Walkthrough; moved to `closed/` | header | Yes (workflow) |

### Files Deleted
None.

### Planned But Not Changed
None. EF untouched as planned.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 room-2 roll 15 + 5 × alarm; room 1 never; 3–5 unchanged | V12, diff review, V2/V3 | Pass | `areas.json:1`; `run.depth >= 2` gate in `commissary_stock`; floor `cond` diff-free |
| C2 stockroom hide DC − 2 + info variant | V12, V1, diff | Pass (in-game info render = J2 pending) | `events.json:1`; cover 2 stock / 0 floor |
| C3 seen −0.75/−3.0; fought −1.5/−3.5, one line per faction | V11, V2 | Pass (in-game log render = J2 pending) | count `2`; fought ≤ spotted (0.11 ≤ 0.25, 0.46 ≤ 0.46) |
| C4 keys in en/ja/zh same lines, same placeholders, no ASCII `,`/`"` in ja/zh | V4, V1, J1 | Pass | 1211 lines each (re-checked at close); lint 31 = base |
| C5 sim all checks passed; rows 0–70 identical | V2, V3 | Pass | `ef-sim night_expeditions: all checks passed`; matched.py 71/71 rows, 71/71 digests, +3.56 pp PASS, exit 0 (re-run at close) |
| C6 balance.md rows 71–72 + per-run rep/credits | V7, J3 | Pass | rows above; J3 PASS |
| C7 docs/comments current, no stale amounts | V6, V7 | Pass | V6 no output, exit 1 (re-run at close) |
| C8 lint 31, rumour_keys, zoh_members, NE builds, EF untouched | V1, V5, V8, V9, V10 | Pass | lint `0 error(s), 31 warning(s)`; rumour_keys exit 0; zoh_members `problems: 0`; builds `0 個警告 0 個錯誤` ×2; EF `git diff --stat cf18f42 main -- src tools tests` empty |

**Overall:** 8/8 deterministic criteria pass. J2 (in-game: fight night-log lines, stockroom hide info line) not runnable here — ef-sim stubs NightLog and does not render info.

---

## Deviations from Plan

### Deviation 1: EF HEAD not `cf18f42`
- **Planned:** V10 expects EF `main` at `cf18f42`.
- **Actual:** `2d35a76` at execution, `b01e1a0` at close — `.projex/`-only commits from other work.
- **Reason:** parallel EF projex activity.
- **Impact:** none; EF `src tools tests` diff vs `cf18f42` empty.
- **Recommendation:** check EF code-path equality, not HEAD SHA.

### Deviation 2: Step commit subject
- **Planned:** one commit for Steps 1–4.
- **Actual:** subject `projex: step 1 - …` with body naming Steps 1–4.
- **Reason:** `stage-n-commit` lint rejected `steps 1-4` (`type-boundary`).
- **Impact:** cosmetic; squashed at close.

### Deviation 3: verify-projex replaced by J3 script
- **Planned:** verify-projex Encouraged on Step 6.
- **Actual:** deterministic script over `run.txt` and `balance.md`.
- **Impact:** stronger check for the risk it targeted (copied numbers).

---

## Issues Encountered

### Issue 1: Stale-amount sentence in balance.md draft
- **Description:** last Reputation sentence quoted old −0.5 / −2.5.
- **Severity:** Low
- **Resolution:** V6 caught it; reworded.
- **Prevention:** run the stale-grep before committing docs.

---

## Key Insights

**Rationale promoted:** `docs/commissary.md` (cost scale and fought-replaces-seen rule) and `docs/balance.md` (per-run rep reasoning); rationale also self-contained in `areas.json` / `events.json` comments. No projex IDs in sources.

### Lessons Learned

1. **Per-room flag beats depth test for room-bound modifiers**
   - Context: stockroom cover.
   - Insight: `run.commissary_cover` set on every room enter (2 / 0) follows the room type if layout changes and cannot leak into a floor watch.
   - Application: room-scoped check modifiers → set on enter in every room type that can host the event.

2. **One effect with ternary amount + `cases` log over stacked effects**
   - Context: fought vs seen cost.
   - Insight: `value_x100` ternary plus `night_log.cases` keeps one log line per faction.
   - Application: any tiered one-off reputation cost.

### Gotchas / Pitfalls

1. **`stage-n-commit` subject lint** — `steps 1-4` trips `type-boundary`; use `step N` and name the range in the body.
2. **ef-sim does not render NightLog or info** — text shown only in-game; sim cannot cover display criteria.

### Technical Insights

- Adding a dice roll to a shared-RNG room shifts the digest of every row through that area but no other row — neutrality check by row range is the right gate.
- Close-time re-verification reused scratch `run.txt` + refs; lint/sim inputs changed only in `fccc0a3`, later commits docs/log only.

---

## Recommendations

### Immediate Follow-ups
- [ ] **J2 (user, in-game):** on a Commissary night with a fight, confirm the two `_fight` night-log lines (security, lower level) appear with the amount; in room 2, confirm a guard can appear and the hide shows the stockroom info line (`ne_commissary_watch_hide_info_stock`).
- [ ] Pieces 3–4 (load-aware evasion, per-enemy distance) plan on top of this; `commissary_hide` reads `val.sneak_dc`, so it inherits their terms.

### Future Considerations
- Fought share equals spotted share for greedy (0.46 / 0.46): every pushing bot's seen night is a fight. A future "talk-down" bot policy would exercise the seen-only cost on pushing runs.

### Plan Improvements
- V10: compare EF code paths to the expected SHA rather than HEAD equality.

---

## Related Projex Updates

### Documents to Update
| Document | Update Needed |
|---|---|
| 2611291436-commissary-guard-tweaks-plan.md | Complete; Completed/Walkthrough/Log fields; moved to `closed/` |
| 2611291436-commissary-guard-tweaks-log.md | Status Complete (already); moved to `closed/` |
| 2611290712-commissary-job-area-plan.md / walkthrough / audit | Already closed; no change |
| 2611291403-tight-rooms-plan.md | Still active, does not reference this plan; untouched |

### New Projex Suggested
| Type | Description |
|---|---|
| — | None beyond orchestrator pieces 3–4 |

---

## Appendix

### References
- Commits on ephemeral branch: `fccc0a3` step 1 (Steps 1–4) | `c83f889` step 5 (log) | `30ad1ae` step 6 docs | `087eb49` complete | close commit (this walkthrough + moves)
- Base: NE `master` `a7fa205` (plan `44575ee` + start `a7fa205` over `576d1e4`); EF `main` code = `cf18f42`
