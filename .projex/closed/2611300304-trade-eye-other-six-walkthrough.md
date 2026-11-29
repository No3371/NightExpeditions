# Walkthrough: The trade eye, phase 2: aquafarmer, hydroponic farmer, fence, apprentice, rock bottom, gunsmith read the room

> **Execution Date:** 2026-11-30
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; closed by close-projex subagent)
> **Source Plan:** 2611300304-trade-eye-other-six-plan.md
> **Parent:** 2611300304-trade-eye-other-six-plan.md
> **Log:** 2611300304-trade-eye-other-six-log.md
> **Review:** 2611300320-trade-eye-review.md (pre-execution, Revise; M1, L1–L3 folded into the plan; closed with this walkthrough, both phases done)
> **Duration:** ~3 h execution (08:10–11:20 log time, including a stop at the band ceiling and the orchestrator's ruling); close afterwards (ja/zh pass, checks re-run on the final tree)
> **Result:** Success (deterministic checks all pass; one accepted band deviation; in-game check not run: no game launch)

---

## Summary

The six vanilla starts phase 1 left blind now read the room, each behind its `val.trade_X` (directly or via a new
`eye_*` value): the aquafarmer (sunken dive +3; a snapper, newly tagged `aquatic`, never strikes first and is +3 to
sneak past), the hydroponic farmer (vent dash +2 and Foundry hazard +2 by smell; a tainted-water line), the fence
(locker owner half as likely; the peddler pays her 84% not 80%), the apprentice (stranger gifts and `talk_down` DC 2
lower), rock bottom (never struck first by an all-human Sump group), the gunsmith (a standoff line counting the guns:
information only). 10 text keys in en/ja/zh; 10 sim rows (121–130). Rows 0–120 are byte-identical to base (table,
digest, tally); lint stays 0 errors / 30 warnings; the matched gate holds at +3.27 pp. One band trip (fence Foundry
twin KO 20.4 under the SMG ceiling 21.1) accepted by the orchestrator. NE pack data, text, sim, one gate tool and docs;
no EF change, no C#.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| C1 six trades' edges and lines behind `val.trade_X` | Complete | V3: events.json 15 → 29, rules.json 9 → 18; V5 `aquatic` 1 hit |
| C2 10 keys × 3 locales, same lines, placeholders; lint 0 / W0 | Complete | lines 1304–1313; ja/zh reworded at execution and again at close (5 values) |
| C3 identity (rows 0–120, gate, BH, EF samples) | Complete | close re-run: 121/121 ×2, +3.27 PASS, BH and samples byte-identical |
| C4 twins fire; gunsmith neutral | Complete | `eye_reads` > 0 in 121–130 only (and phase 1's 99–111, unchanged); 128 = [3], 129 = [8] |
| C5 numbers + band verdict | Complete | `docs/balance.md` § The other six trades; Keep, fence Foundry trip accepted |
| C6 docs, builds, ScanCheck, tools | Complete | rules, balance, testing, extending, reputation, README; NE ×2, EF ×3; ScanCheck 0/0/none ×5 |

---

## Execution Detail

> Derived from `git diff master...projex/2611300304-trade-eye-other-six` (branch on `master` bcc4b75, the area-lockdown
> content squash) and the execution log. Line numbers are on the branch tip.

### Step 0: Bind and reference run

**Planned:** worktree from `master` after phase 1; ef-sim from EF `main`; W0, G0, reference rows; A1–A3; T3 not executed.
**Actual:** worktree on `master` bcc4b75; ef-sim from EF `main` 6c7fe76. W0 = 30 warnings; base 121 rows; G0 = +3.27 pp
PASS. A1 holds, A2 holds (T1 rows 85/86/95/96, `seeds` DC 8), A3 holds; no `"id": "deal"` in `events.json`. E3 = yes.
**Deviation:** re-anchored: the plan predates the lockdown content, so new rows start at 121 (not 112) and the CSV
keys at 1304. Start commit (5ee34a4, plan `Ready` → `In Progress`) on the ephemeral branch, not on `master`
(orchestrator kept the main checkout untouched); the squash folds it in. Scratch in the orchestrator's folder, not the
plan's `ne-trade-eye/phase2/`.

### Step 1: Shared values and the snapper tag

**Actual:** as planned: `eye_unjumped`, `eye_sneak` with the boss test first and the aquafarmer / rock-bottom terms;
new `eye_dive` (3), `eye_smell` (2); snapper tag `aquatic`.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | `:156-168` comments, `eye_unjumped`, `eye_sneak`, `eye_dive`, `eye_smell` |
| `ExpeditionFramework/enemies.json` | Modified | Yes | `:180` comment; `:186-187` `aquatic` on `ne_enemy_snapper` |

### Step 2: Aquafarmer

**Actual:** as planned (`sunken.enter` line, `dive` mod `+ val.eye_dive`, snapper line in `trade_eye_unjumped`).
**Deviation:** the rancher's phase 1 lines in `trade_eye_unjumped` and `trade_eye_standoff` now also require
`all_enemies(target.#animal)`, so a player holding two trades (a start plus another trade's network upgrade) does not
hear the rancher's animal lines against people. Implied for a rancher alone; draws nothing; no row moved.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | `sunken` (`:912-915`, `:930`) |
| `ExpeditionFramework/rules.json` | Modified | Yes (+ rancher tightening) | `:376` rancher standoff line; `:406-421` `trade_eye_unjumped` comment, rancher, aquafarmer |

### Step 3: Hydroponic farmer

**Actual:** as planned: `vent` line + `dash` `+ val.eye_smell`; `hazard` Foundry line + mod; `tainted` line
(`!val.eye_tainted`, so a trade that already spoke there stays the only voice).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | `vent` (`:1093-1096`, `:1103`); `tainted` (`:1213-1218`) |
| `ExpeditionFramework/rules.json` | Modified | Yes | `hazard` (`:667-677`) |

### Step 4: Fence

**Actual:** as planned: `locker_owner` bar halved (dice drawn first), `locker.enter` line, `peddler_pays` 84 for a
fence, `peddler.enter` line before `new_cart`.
**Deviation:** `peddler_pays` parenthesised (`60 : (val.trade_fence ? 84 : 80)`) for the nested ternary.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | `locker_owner` (`:500-504`) |
| `ExpeditionFramework/events.json` | Modified | Yes | values comment + `peddler_pays` (`:15-19`); `locker` (`:625-628`); `peddler` (`:1342-1345`) |

### Step 5: Apprentice and rock bottom

**Actual:** as planned: `give` / `food` / `seeds` DCs and `talk_down` DC `- 2 * val.trade_apprentice`; stranger line
under the gifts' standing band; rock bottom's Sump line in `trade_eye_unjumped`.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | `talk_down` (`:268`, `:273`); `stranger` (`:524-530`, `:551`, `:564`, `:570-571`, `:578`) |
| `ExpeditionFramework/rules.json` | Modified | Yes | `trade_eye_unjumped` rock bottom (`:418-421`) |

### Step 6: Gunsmith

**Actual:** as planned, block verbatim in `trade_eye_standoff` (`rules.json:379-384`) with an information-only comment.

### Step 7: Text

**Planned:** 10 keys appended after phase 1's block; ja/zh drafts.
**Actual (execution):** en verbatim; ja/zh rewritten native against the pack's own words (闇商人 / 小贩, カミツキガメ /
鳄龟); every change from the drafts listed in the log Step 7. **Actual (close):** five values reworded again (commit
539c811, `fix(text): the other six trades' lines read natively in ja and zh`):

| Key | Locale | Before → after (what changed) |
|---|---|---|
| `ne_eye_farm_foundry` | ja | `手前から嗅ぎつけていた` (bare "from this side", reads unfinished) → `とっくに嗅ぎつけていた` |
| `ne_eye_farm_tainted` | ja | `あの水には何も育たない` → `あの水では何も育たない` (place of growing takes で); `苗のトレイなら一晩で枯らしてしまう何かが溶けている` (one tangled clause) → `溶けているものは、苗のトレイを一晩で枯らすだろう。` (the en's two beats) |
| `ne_eye_fence_peddler` | ja | `持ち物の買値が上がる` (whose goods unclear, tense off the first sentence) → `こちらの持ち物につける値が上がった。` |
| `ne_eye_farm_vent` | zh | `热水味，混着陈年油垢` (grease named, not its smell) → `一股热水汽，混着陈年的油垢味` |
| `ne_eye_shop_stranger` | zh | `不等开口` (no subject) → `不等他开口` |

Unchanged at close: the other 7 ja and 8 zh values, all en.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `Localization/en.csv` | Modified | Yes | `:1304-1313` +10 |
| `Localization/ja.csv` | Modified | Yes | `:1304-1313` +10 (3 reworded at close) |
| `Localization/zh.csv` | Modified | Yes | `:1304-1313` +10 (2 reworded at close) |

### Step 8: Sim rows

**Actual:** 10 rows 121–130 (T1's `farm` and `fence` rows used, no fallback) plus the AQUACULTURE upgrade row 130;
`EYE_TWINS` += `(10, 121), (10, 122), (10, 123), (86, 124), (96, 125), (85, 126), (95, 127), (3, 128), (8, 129), (10, 130)`.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `sim.json` | Modified | Yes | `:716-726` 10 rows |
| `tools/matched.py` | Modified | Yes | `:29` `EYE_TWINS` pairs |

### Step 9: Identity and measurement

**Actual:** identity holds (121/121 ×2, gate = G0). Band: the fence Foundry twin (127) KO 20.4 < `smg-5med` Foundry
careful [8] 21.1. The band table's fence lever (`arg.percent * 3 / 4`) was applied and rerun: 20.6, still under.
Execution stopped Blocked. The orchestrator accepted the trip (log § User Interventions) and had the lever reverted to
the plan's `/ 2`; the final run is byte-identical to the first. See Deviation 1.

### Step 10: Docs

**Actual:** as planned, plus `docs/reputation.md` (talk-down DC 5 for an apprentice) and `README.md` (the feature line
names all nine trades).

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/rules.md` | Modified | Yes | `:142-143` peddler 84%; `:192` gift DCs; `:215-245` `## Trades` six rows + closing paragraph |
| `docs/balance.md` | Modified | Yes | `:424-461` `### The other six trades` (twin table, notes, band and accepted trip) |
| `docs/testing.md` | Modified | Yes | `:50` rows 121–130; `:100-105` twin note; `:128`, `:162` tally, `matched.py` |
| `docs/extending.md` | Modified | Yes | `:336-345` hook points, the boss test, `aquatic` for add-on water animals |
| `docs/reputation.md` | Modified | No | `:68` talk-down DC for an apprentice |
| `README.md` | Modified | No | `:59-61` feature line |

---

## Complete Change Log

> **Derived from:** `git diff --stat master...projex/2611300304-trade-eye-other-six` at close (before this walkthrough commit).

### Files Modified
| File | Changes | Lines (+/−) | In Plan? |
|------|---------|-------------|----------|
| `ExpeditionFramework/rules.json` | `eye_*` values; standoff, unjumped hooks; `locker_owner`; `hazard` | +42 / −10 | Yes |
| `ExpeditionFramework/events.json` | sunken, vent, tainted, locker, peddler, stranger, talk_down; `peddler_pays` | +41 / −11 | Yes |
| `ExpeditionFramework/enemies.json` | snapper `aquatic` | +3 / −1 | Yes |
| `Localization/en.csv`, `ja.csv`, `zh.csv` | 10 keys each | +10 each | Yes |
| `sim.json` | 10 rows | +11 / −1 | Yes |
| `tools/matched.py` | `EYE_TWINS` pairs | +1 | Yes |
| `docs/rules.md`, `balance.md`, `testing.md`, `extending.md` | sections extended | +20/−6, +38/−1, +7/−5, +8/−2 | Yes |
| `docs/reputation.md`, `README.md` | apprentice talk-down; feature line | +1/−1, +3/−1 | No |
| `.projex/2611300304-trade-eye-other-six-plan.md` | status, Log, criteria ticked; Completed, Walkthrough at close | (projex) | — |

### Files Created
| File | Purpose | In Plan? |
|------|---------|----------|
| `.projex/closed/2611300304-trade-eye-other-six-log.md` | execution log | Yes |
| `.projex/closed/2611300304-trade-eye-other-six-walkthrough.md` | this record | Yes |

### Files Deleted / Planned But Not Changed
None.

---

## Success Criteria Verification

Re-run at close on the final tree (branch tip 539c811, after the ja/zh commit; the branch already sits on `master`
bcc4b75, which had not moved, so no rebase was needed). ef-sim built from EF `main` 6c7fe76. Base = `master` bcc4b75
archived; final = the branch tip archived; ButcherHunt 10445fe. All in the close's own scratch.

```
EF tests/Sim:      All checks passed   (Outcomes: knocked_out=3872, cleared=942, left=186; longest run 28 steps)
V1  lint:          base  lint night_expeditions: 0 error(s), 30 warning(s)
                   final lint night_expeditions: 0 error(s), 30 warning(s)   (sorted WARN lines identical)
    lint --strict: same output as base; exit 1 on both (strict fails on the 30 existing warnings)
V2  run:           ef-sim night_expeditions: all checks passed
    base:          121 table / 121 digest   381ca87ffae6b8a9 / 576fe433b4afcea7   (= the executor's base run, byte for byte)
    final:         131 / 131                a415ff895e8812fc / 2d47fbc3bc351622   (rows 0-120 = base hashes)
    matched.py:    existing table rows identical: 121/121
                   existing digest lines identical: 121/121
                   gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS   (exit 0; = G0)
    tally:         rows 0-120 old columns identical; run WARN 56 = 56, same set; every other line identical
    own counts:    all checks passed (lockdown rows' expect.locked at their own counts); rows 0-120 table, digest, tally = base
    vs executor:   final run output byte-identical to the executor's final-run (the ja/zh rewording moves nothing in the sim)
V3  edges:         events.json 29 (base 15), rules.json 18 (base 9)
V4  text:          1313 lines each, CRLF, no BOM; 10 keys on 1304-1313 in all three; {0} only in ne_eye_gun_read, all three;
                   no padded value; no ASCII comma or quote in the reworded values
V5  aquatic:       one hit, enemies.json:187 (ne_enemy_snapper)
V6  eye_reads:     0 in rows 0-98 and 112-120; phase 1 twins 99-111 unchanged
                   (0.23 1.07 0.38 0.23 1.08 0.37 0.06 0.50 0.22 0.37 0.24 0.37 1.07); doses_given only 108-110
                   new 121-130: 0.24 0.05 0.56 0.06 0.66 0.11 0.11 0.47 0.54 0.24 (every row > 0)
                   gunsmith 128 = [3] 47.4 / 9.1, 129 = [8] 35.0 / 21.1; upgrade 130 = 121 (17.8 / 16.2)
V7  ButcherHunt:   lint butcher_hunt: 0 error(s), 0 warning(s); all checks passed; 25 digest lines;
                   lint and run output byte-identical (this NE vs base NE)
    EF samples:    Showcase, Starter, SampleArea lint --strict 0 error(s) 0 warning(s), run all checks passed;
                   runs byte-identical to the executor's
V8  docs:          trade_aquafarmer / trade_gunsmith: rules.md 2, extending.md 2, balance.md 2
V9  NE build:      Release 0 warnings 0 errors; -p:SelfTests=true 0 warnings 0 errors (scratch InstallDir; distinct DLLs)
    EF build:      Release plain / -p:SelfTests=true / -p:DevTools=true 0 warnings 0 errors (scratch InstallDir; distinct DLLs)
    ScanCheck:     NE plain, NE SelfTests, EF plain, EF SelfTests, EF DevTools:
                   HARD FLAGS: 0 | PENDING: 0 | CAPABILITIES: none   (all five)
    rumour_keys:   missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0   (exit 0)
    zoh_members:   15 lookups, 70 types read, problems: 0   (exit 0)
Hygiene:           added lines in data, tools, text, docs: no projex id, plan label or step number
```

Nothing installed into the game's `Mods` folder; builds went to scratch from a scratch export, so the worktree stayed clean.

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 | V1, V3, V5 | Pass | close re-run above |
| C2 | V1, V4, reading | Pass | ja/zh reworded at close (Step 7 table) |
| C3 | V2, V7 | Pass | 121/121 ×2, +3.27 PASS, tally, BH, EF samples |
| C4 | V2, V6 | Pass | close re-run above |
| C5 | V8, reading | Pass (accepted deviation) | band verdict Keep; fence Foundry trip accepted (Deviation 1) |
| C6 | V8, V9 | Pass | close re-run above |
| J text voice | reading | Pass (closer) | en the plan's; ja/zh checked against the pack's own lines |
| J band verdict | reading | Pass | Step 9 table applied as written; its lever tried, then reverted on the orchestrator's ruling |
| J in game | play | Not run | left for the user (Appendix) |

**Overall:** 6/6 criteria pass (C5 with the accepted trip); the in-game check is pending.

### Safety target (cumulative, reported at each stage)

Sump careful clear / KO, base → twin: aquafarmer 17.6/15.5 → 17.8/16.2, apprentice 17.6/15.5 → 17.6/15.5, rock bottom
17.6/15.5 → 19.3/15.9, farmer 16.3/15.2 → 16.3/15.2, fence 13.0/2.2 → 13.1/2.2, gunsmith (handmade) 47.4/9.1 → 47.4/9.1,
against handmade `[3]` 47.4/9.1 (target ~47.5 / 8) and SMG `[4]` 89.7/2.1 (ceiling). Foundry careful: farmer 4.2/23.1 →
4.4/22.8, fence 3.3/21.0 → 3.2/20.4, gunsmith (`smg-5med`) 35.0/21.1 → 35.0/21.1 against `smg-5med` `[8]` 35.0/21.1.
Ceiling holds everywhere but the fence Foundry twin (accepted: its base row is already at 21.0 and it clears 3%); the
floor is still far off after T1 + T2 (Sump trade twins clear 13–19%). Judged again after T3.

---

## Deviations from Plan

### Deviation 1: fence Foundry twin under the ceiling, accepted
- **Planned:** band table: any twin KO below its area's SMG careful row → the fence lever (`arg.percent * 3 / 4`), rerun once.
- **Actual:** twin 127 KO 20.4 (< 21.1). Lever applied: 20.6, still under. Execution stopped; the orchestrator ruled
  (log § User Interventions): accept the trip and revert the lever to `/ 2`.
- **Reason:** T1's fence Foundry base row 95 is at 21.0 with no trade; on seeds 5101–5103 at 8000 runs base and twin
  are 20.2 and 20.1 (the eye moves Foundry KO ~0.1 pp); the fence clears 3% against the SMG's 35%, so its low KO comes
  from going home early, not from being safer than a gun. The ceiling's intent holds. Three quarters bought nothing
  beyond noise.
- **Impact:** recorded in `docs/balance.md` § The other six trades; the final run equals the first (half odds).
- **Recommendation:** if the fence's Foundry KO is to sit above the ceiling, that is T1's kit to revisit, not this eye.

### Deviation 2: rancher lines tightened (Step 2)
- `all_enemies(target.#animal)` added to the rancher's two phase 1 lines for two-trade players. No row moved.

### Deviation 3: re-anchoring, scratch, start commit
- Rows 121–130 / CSV 1304–1313 (not 112+), orchestrator's scratch folder, start commit on the ephemeral branch.

### Deviation 4: ja/zh native, not the drafts; five more at close
- Log Step 7 lists execution's changes; the Step 7 table above lists the close's five. Text only; placeholders and lines unchanged.

### Deviation 5: docs beyond the plan's list
- `docs/reputation.md` and `README.md` updated to match the new edges.

---

## Issues Encountered

- **Band ceiling trip** (Deviation 1). Medium; resolved by the orchestrator's ruling. Execution paused ~20 min.
- Bash heredocs with backticks failed to parse (execution and close alike): scripts and log entries went through files
  and the Edit tool; CRLF restored by script. Low.
- `ef-sim lint --strict` exits 1 on base and branch alike (the 30 existing warnings); identical output. Not a regression.

---

## Key Insights

**Rationale promoted:** `docs/balance.md` § The other six trades (why the fence's Foundry trip is accepted, the
three-quarters trial, the seed-divergence probe); `docs/extending.md` § Trades (an add-on patching `eye_unjumped` or
`eye_sneak` must keep the leading boss test; tag a water animal `aquatic`); `docs/rules.md` § Trades (what each of the
six sees and gives).

### Lessons Learned

1. **A ceiling needs the base row checked first** — the trip came from T1's fence kit, already under the SMG ceiling
   with no trade. Measuring the base against the band before the twin would have named the cause at once.
2. **One player can hold two trades** — a start plus another trade's network upgrade. Every trade line must name its
   own group, or the rancher's lines speak for rock bottom's eye.

### Gotchas / Pitfalls

1. **Information-only edges must stay draw-free** — the gunsmith's line uses `count_enemies` (no dice); proven by
   twins 128/129 equalling their base rows to the digit.
2. **An edge can be unreachable in the sim** — the apprentice's −2 never rolls in any row (no kit gives, no deserter
   row at security ≥ 50); its twin equals its base. The sim proves it loads, not that it plays.

---

## Recommendations

### Immediate Follow-ups
- [ ] In game (judgment check): see Appendix.
- [ ] T3: 2611300304-trade-deal-plan.md (its `start.fence` rows now read the fence's eye).

### Future Considerations
- `next.*` would turn the farmer's `eye_smell` into a forecast one room ahead; margin tiers / `adv` would carry
  `eye_dive`, `eye_sneak` and the apprentice's −2 (plan Notes).
- The fence kit's Foundry KO sits under the SMG ceiling by itself (T1).
- The floor (handmade Sump careful 47.4 / 9.1) is far off for every trade; judged again after T3.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611300304-trade-eye-other-six-plan.md | Complete; Completed, Walkthrough, Log links; moved to `closed/` |
| 2611300304-trade-eye-other-six-log.md | Complete; moved to `closed/` |
| 2611300320-trade-eye-review.md | resolved (both phases closed): Executed line names both walkthroughs, phase 2 M1/L1–L3 ticked; moved to `closed/` |
| 2611291852-trades-after-dark-imagine.md | stays open (T3 pending); T2 phase 2 entry links this walkthrough |
| 2611300304-trade-deal-plan.md | not edited; closes on its own cycle |

---

## Appendix

### In-game checks left for the user
- Aquafarmer start, Sump: the sunken pit shows the fish-tank line and the dive reads 3 better; a snapper met in a room
  opens a standoff with "A snapper…", never a first strike, and sneak shows +3.
- Hydroponic farmer start: the vent shows the smell line and the dash reads 2 better; Foundry hazards show "Hot metal
  and something rotting under it" and read 2 better; tainted water shows the seedlings line (not for a water merchant
  or chemist, whose own line stays).
- Fence start: a locker shows the mark line; the peddler (not wary, not refusing) shows the stock line and his counter
  pays 84%, still under his 85% asking.
- Apprentice start: the stranger (lower level between −50 and 50) shows the counter line; give / food / seeds read 2
  easier; at security ≥ 50 against enforcer deserters, talk down reads DC 5.
- Rock bottom start: an all-human Sump group opens a standoff with "They look at your coat…", never a first strike;
  outside the Sump, nothing.
- Gunsmith start: a standoff with armed foes shows "N of them carrying…" with the right count; odds unchanged.
- Two trades at once (a start plus another trade's network upgrade, e.g. rock bottom + Retired Rancher): against a
  Sump crew of people, the rock-bottom line only, no "claws on concrete".
- Read the 10 lines in ja and zh in the game's font and line width.

### References
- Squash commit on `master`: `git log --grep "Projex: 2611300304-trade-eye-other-six"`.
- Branch commits squashed: listed in the squash commit's body.
