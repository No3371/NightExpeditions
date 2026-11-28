# Walkthrough: Keypad lockers

> **Execution Date:** 2026-11-29
> **Completed By:** Claude Opus 5.5 (execution + close subagents, orchestrated)
> **Source Plan:** 2611290041-keypad-lockers-plan.md
> **Parent:** 2611290041-keypad-lockers-plan.md
> **Log:** 2611290041-keypad-lockers-log.md
> **Duration:** ~40 min execution (01:25–02:05) + close
> **Result:** Success (deterministic checks all pass; in-game judgment checks J1–J3 NOT RUN, deferred to user)

---

## Summary

NE now uses EF day codes + `code_entry`: map card "Keypads on the lockers" (template intel slot `keypad`, 25%/day/area, told) shows today's 4-digit `code.$locker`; that night the area schedules a locker and every locker there offers "Punch in the code" (right → silent open, 3 finds; 2 wrong per locker across openings → dead keypad, +1 alarm each; other ways stay). Nothing in the run repeats the code. Every no-intel sim row keeps a byte-identical digest; matched gate +3.53 → +3.49 pp, PASS. Re-verified at close against EF main `9ff6527` (moved past `e003ba3`): outputs byte-identical to the executor's.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| C1 code + card + pools | Complete | `codes.locker` 4 digits; slot `keypad` last; `"keypad": ["locker"]` ×3 |
| C2 scheduling + gated keypad line/choice | Complete | `run_start` schedule behind `intel(keypad) > 0`; choice `when` `intel(keypad) > 0 && run.keypad_wrong < 2` |
| C3 `code_entry` + code never repeated | Complete | V8 = 2 refs (desc arg, `code`) |
| C4 13 keys ×3 locales | Complete | 984 lines each, key order identical; lint WARN set unchanged; rumour_keys 0 missing |
| C5 sim coverage, no-intel rows unchanged, gate | Complete | row 57 `coder`; V9 `[]`; gate PASS +3.49 |
| C6 self-test means | Complete | Sump 1.39, Annex/Foundry 1.58; build 0 errors into scratch |
| C7 docs | Complete (J3 prose check NOT RUN by user) | 7 doc files |

---

## Execution Detail

### Step 0: Gate and baselines
**Planned:** gate EF main has code entry; baseline sim/lint with `dotnet run --project $EFROOT/tools/EfSim`.
**Actual:** EF `main` at `e003ba3`, `Effects["code_entry"]` count 1, `docs/codes.md` present. ef-sim built from a `git archive` snapshot of EF main in the session scratchpad (not in EF checkout). Baseline: 57 digest rows, lint `0 error(s), 31 warning(s)`, gate +3.53 PASS.
**Deviation:** out-of-repo ef-sim build (plan's `dotnet run` writes `bin/obj` into shared EF checkout; `--artifacts-path` alone fails with `ERROR framework not found` since ef-sim resolves the framework five dirs above its dll).
**Files Changed:** none.

### Step 1: Pack content
**Planned / Actual:** as plan, no deviation.

| File | Change | Planned? | Details |
|---|---|---|---|
| `ExpeditionFramework/events.json` | Modified | Yes | L3-6: root `codes.locker` + comment; L441-447: `locker.enter` keypad `if` (reset `run.keypad_wrong`, `ne_event_locker_keypad_seen` hint); L450-478: new first choice `keypad` with `code_entry` (tries `2 - run.keypad_wrong`, success/wrong/failure/cancel per plan) |
| `ExpeditionFramework/areas.json` | Modified | Yes | L138 slot-order comment + "then the keypad card"; L179-186 template slot `keypad`; L272/293/314 `"keypad": ["locker"]` on Sump/Annex/Foundry pool lines |
| `ExpeditionFramework/kit.json` | Modified | Yes | L173-175 `run_start` keypad schedule (comment + `if intel(keypad) > 0`) before recall |

**Verification:** lint after Step 1: exactly 10 `missing text` errors (the new keys) → A2 (codes in included file) ✓, A4 (`intel()` in choice `when`) ✓. V8 = 2.

### Step 2: Text
**Actual:** 10 `ne_*` keys after `ne_forecast_locker_help` (L683), 3 `rumour_ne_<area>_keypad_locker` at file end, en/jp/zh, verbatim plan text, CRLF/UTF-8 kept.

| File | Change | Planned? | Details |
|---|---|---|---|
| `Localization/en.csv` | Modified | Yes | +13 lines (L684-693, last 3 lines) |
| `Localization/jp.csv` | Modified | Yes | same positions |
| `Localization/zh.csv` | Modified | Yes | same positions |

**Verification:** V4 lint 0 errors, WARN diff empty; V5 rumour_keys 43 cards, 0 missing; V6 `True {984}` = 971 + 13.

### Step 3: Self-test means
| File | Change | Planned? | Details |
|---|---|---|---|
| `src/SelfTest.cs` | Modified | Yes | L51-52 comment adds keypad-card term; L54 `Means` → 1.39 / 1.58 / 1.58 |

**Deviation:** build also used `--artifacts-path $SCRATCH\ne-art` so `bin/obj` stay out of the worktree. **Verification:** V7 build exit 0, 0 warnings/0 errors, output only in scratch `install-ne`; game `Mods/` dll mtime unchanged.

### Step 4: Sim coverage
**Actual:** A5 held (`careful[13]` = spare/search; no `delver` on this master). N = 57.

| File | Change | Planned? | Details |
|---|---|---|---|
| `sim.json` | Modified | Yes | L132-159 bot `coder` (careful + `keypad` rule at [13]); L329-332 row 57 (Sump, smg, seed 2040, intel, `codes.locker` 4071, `code_entry` 2/1/1, `intel.keypad ≥ 1`); L340 `"keypad"` in `expect.offered` |

**Verification:** V1 exit 0, 0 never-offered/unfilled; V2 gate +3.49 PASS; V3 `coder[13]` WARN 0; V9 `[]` (moved: intel rows 31-34, 52, 53 only).

### Step 5: Docs
| File | Change | Planned? | Details |
|---|---|---|---|
| `docs/rules.md` | Modified | Yes | L75-86 `## Keypad lockers` before `## Ship bays` |
| `docs/README.md` | Modified | Yes | L12 Core rules row + "keypad lockers" |
| `docs/rumours.md` | Modified | Yes | L19-20 bullet: keypad line can't say digits |
| `docs/extending.md` | Modified | Yes | L158 pools row `keypad`; L241 example `"keypad": []`; L274-277 "Every intel pool" Key details bullet |
| `docs/testing.md` | Modified | Yes | L17-19 intro (ef-sim needs EF with codes); L30 row 57/2040; L36-39 `coder` note |
| `docs/self-tests.md` | Modified | Yes | L45 check 34 → 1.39 / 1.58 |
| `docs/balance.md` | Modified | Yes (+headline) | L42 "All 20 pairs" row → 43.1 / 46.6 / 22.9 / 19.9; L39 headline 3.53 → 3.49 pp, 2.9 → 3.0 points |

**Deviation:** balance headline numbers also updated (quote same measurement as the table row; else self-contradiction). **Verification:** V10 counts rules 4 | README 1 | rumours 1 | extending 5 | testing 6; self-tests `1.39 (Sump)` 1.

### Step 6: Full suite
**Actual:** V1–V11 ✓ on HEAD `3c12939`; `after6.txt` byte-identical to Step 4 `after.txt`; scratch build output removed; worktree `status --ignored` empty.

---

## Complete Change Log

> **Derived from:** `git diff --numstat master...projex/2611290041-keypad-lockers`

### Files Created
| File | Purpose | Lines | In Plan? |
|---|---|---|---|
| `.projex/2611290041-keypad-lockers-log.md` | execution log | 94 | Yes (workflow) |
| `.projex/closed/2611290041-keypad-lockers-walkthrough.md` | this record | — | Yes (workflow) |

### Files Modified
| File | Changes | +/- | In Plan? |
|---|---|---|---|
| `ExpeditionFramework/areas.json` | keypad slot, pools, comment | +12 / -4 | Yes |
| `ExpeditionFramework/events.json` | `codes`, keypad line + choice | +40 / -1 | Yes |
| `ExpeditionFramework/kit.json` | keypad schedule | +3 | Yes |
| `Localization/en.csv`, `jp.csv`, `zh.csv` | 13 keys each | +13 each | Yes |
| `sim.json` | bot, row, offered | +33 / -2 | Yes |
| `src/SelfTest.cs` | means + comment | +3 / -2 | Yes |
| `docs/rules.md` | Keypad lockers section | +12 | Yes |
| `docs/extending.md` | pool row, example, load note | +6 / -1 | Yes |
| `docs/testing.md` | intro, row, coder note | +8 / -1 | Yes |
| `docs/balance.md` | matched row + headline | +2 / -2 | Yes (headline: deviation) |
| `docs/README.md`, `rumours.md`, `self-tests.md` | index, bullet, check 34 | +1/-1, +2, +1/-1 | Yes |
| `.projex/2611290041-keypad-lockers-plan.md` | status, Log/Completed/Walkthrough links | header | Yes (workflow) |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

Deterministic checks run twice: by the executor against EF `e003ba3`, and at close against EF main `9ff6527` (`git archive` → session scratchpad, ef-sim built there; nothing written to EF or NE checkouts; scratch build removed after).

**Close re-run evidence (EF `9ff6527`):**
```
before (NE master snapshot): exit 0, 57 digest rows; lint 0 error(s), 31 warning(s); gate +3.53 pp PASS
after (branch): exit 0, 58 digest rows; never offered|unfilled = 0; bots.coder[13] WARN = 0
lint: 0 error(s), 31 warning(s); WARN diff vs before empty
matched set (20 pairs): Annex cleared 22.90 KO 43.13 | Foundry cleared 19.92 KO 46.62 | gap KO +3.49
gate: matched Foundry KO - Annex KO = +3.49 pp, bar +3.0: PASS
rumour keys: 43 cards + 15 lead-ins (5 per moment), missing: 0, never said: 0, story mismatches: 0
changed rows without intel: [] moved: [31, 32, 33, 34, 52, 53]
V6: True {984}   V8: 2   V11: 0 lines
before.txt / after.txt byte-identical to executor's EF e003ba3 outputs
```

### Acceptance Criteria Summary

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 | V4, V8 | Pass (J1 NOT RUN) | lint 0 errors; V8 = 2 |
| C2 | V1, V9 | Pass (J1 NOT RUN) | exit 0; no-intel digests unchanged |
| C3 | V1, V8 | Pass (J1 NOT RUN) | row 57 `intel.keypad ≥ 1`; V8 = 2 |
| C4 | V4, V5, V6 | Pass (J2 NOT RUN) | WARN diff empty; 0 missing; `True {984}` |
| C5 | V1, V2, V3, V9 | Pass | gate +3.49 PASS; coder[13] 0; `[]` |
| C6 | V7 | Pass (J1 NOT RUN) | build 0 errors into scratch; means line 1 |
| C7 | V10 | Pass (J3 NOT RUN by user; executor self-read only) | counts ≥ 1 |

**Overall:** 7/7 deterministic criteria pass. Judgment checks J1 (in game), J2 (jp/zh reading), J3 (prose) NOT RUN — deferred to user; not passed.

---

## Deviations from Plan

### Deviation 1: Out-of-repo ef-sim build
- **Planned:** `sim()` = `dotnet run --project $EFROOT/tools/EfSim`.
- **Actual:** EF main `git archive`d into session scratchpad, ef-sim built and run from there.
- **Reason:** `dotnet run` writes `bin/obj` into the shared EF checkout; `--artifacts-path` breaks ef-sim's framework lookup.
- **Impact:** none — same EF code, pinned.
- **Recommendation:** future NE plans should name this pattern as the sim command.

### Deviation 2: NE build `--artifacts-path`
- **Planned:** only `InstallDir` redirected.
- **Actual:** `--artifacts-path $SCRATCH\ne-art` too.
- **Reason:** keeps `bin/obj` out of the worktree. **Impact:** none.

### Deviation 3: `balance.md` headline numbers
- **Planned:** update "All 20 pairs" row if means moved.
- **Actual:** also headline 3.53 → 3.49 pp, 2.9 → 3.0 points.
- **Reason:** same measurement; page would contradict its own table. **Impact:** doc consistency.

---

## Issues Encountered

### Issue 1: ef-sim framework lookup
- **Description:** ef-sim built with `--artifacts-path` outside EF → `ERROR framework not found at <scratch>`.
- **Severity:** Low. **Resolution:** build inside a `git archive` snapshot. **Prevention:** see Deviation 1.

### Issue 2 (close): EF main moved
- **Description:** EF main advanced `e003ba3` → `9ff6527` (reroute effect, `lose_found` share) between execution and close.
- **Severity:** Low. **Resolution:** full sim/lint/gate re-run against `9ff6527`; outputs byte-identical. NE master meanwhile gained only `de8d670` (branch-routes plan doc revise) → no merge conflicts.

---

## Key Insights

**Rationale promoted:** `docs/extending.md` (every intel pool must exist on a `night_area` extender; load error text), `docs/testing.md` (ef-sim needs EF with codes; `coder` bot), `docs/rules.md` (player-facing keypad rules). Source comments carry the rest (rejected alternatives named in `events.json`/`areas.json`/`kit.json`).

### Lessons Learned
1. **Gate new dice behind intel to protect balance rows** — reading `code.locker` or scheduling only when `intel(keypad) > 0` kept all non-intel digests byte-identical; V9 proves it cheaply.
2. **Last intel slot = least disruption** — appended slot rolls after others and is first dropped by `intel_max`, so existing picks don't shift.

### Pattern Discoveries
1. **Scenario bot = copy + one rule** — `coder` = `careful` + `keypad`; unrelated rows untouched; WARN lines for copied rules that never fire are expected noise; check only the new index.
2. **Digest-diff gate (V9)** — compare before/after digest lines, allow change only on rows flagged `intel` — reusable for any intel-gated content.

### Gotchas / Pitfalls
1. **ef-sim framework path** — resolves framework five dirs above its dll; building elsewhere breaks it.
2. **Third-party `night_area` extenders** — new template slot `keypad` needs a `keypad` pool in every extending area, else load error `must name one of this area's pools`. Documented in `extending.md`.

### Technical Insights
- `code_entry` `tries` resets per opening; cross-opening count must live in a run var (`run.keypad_wrong`).
- Self-test check 34 mean shift = chance × P(room under cap): Sump 0.25 × 0.575, Annex/Foundry 0.25 × 0.9.

---

## Recommendations

### Immediate Follow-ups
- [ ] J1 in-game check (user): card code zero-padded; keypad line + choice on card nights; right/wrong/cancel/dead flow; no keypad without card; Zoh told line names no digits; check 34 PASS in a `-p:SelfTests=true` build.
- [ ] J2 jp/zh reading check (user).
- [ ] J3 prose check of `rules.md` / `extending.md` (user).
- [ ] Release: NE now requires an EF with `codes`; manifest names no EF version — handle in release notes (user, out of scope).

### Future Considerations
- Code from an earlier-room note (out of scope here; would roll the code in every run meeting it and shift balance digests).

### Plan Improvements
- Specify the out-of-repo ef-sim build directly in the plan's `sim()` definition.

---

## Related Projex Updates

| Document | Update Needed |
|---|---|
| 2611290041-keypad-lockers-plan.md | Complete; Walkthrough/Log links added; moved to closed |
| 2611290041-keypad-lockers-log.md | Status Complete; moved to closed |
| 2611290021-code-entry-keypad-plan.md | EF repo — not touched (out of this repo) |
| 2611290001-branch-routes-plan.md, 2611290020-branch-bosses-plan.md | still open on own cycle; touch same files — expect textual merges when they land (row index after 57, `testing.md` rows, pools lines) |

### New Projex Suggested
| Type | Description |
|---|---|
| — | none |

---

## Appendix

### References
- Branch commits (squashed): `e14f516` step 0 - EF gate and baselines | `36b11c9` step 1 - keypad locker content, card and schedule | `795a00f` step 2 - keypad locker text in en, jp and zh | `35a3965` step 3 - self-test card means count the keypad card | `d7e0eb3` step 4 - sim row and coder bot for keypad lockers | `3c12939` step 5 - document keypad lockers | `f3c1af2` complete keypad-lockers
- EF: `e003ba3` feat(codes): add day codes and a code_entry keypad; verified also on `9ff6527`
