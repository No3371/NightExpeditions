# Walkthrough: The Night Desk, first news

> **Execution Date:** 2026-12-03
> **Completed By:** Claude Opus 5.5 (execute-projex / close-projex subagent, news orchestration)
> **Source Plan:** 2612021922-night-desk-first-news-plan.md
> **Parent:** 2612021922-night-desk-first-news-plan.md
> **Log:** 2612021922-night-desk-first-news-log.md
> **Duration:** ~1 h 50 min (05:04–06:55 local; ~70 min of it sim runs)
> **Result:** Success

---

## Summary

NE's nights and the game's paper now talk both ways, English text only: three paper map cards and six `val.news_*` effects (N1, N5), one story a night by fixed priority with a ledger angle and first-kill boss stories (N2), the inquiry's sealing + reopening stories and the Foundry watch pulled to the Annex cordon (N3). No C#, no EF change. Gate unchanged: **+4.22 pp at 4000 runs, +4.07 at 2000** (base the same), ButcherHunt identical. One planned neutrality claim was wrong by one row (115, the only old row pinning a news story); accepted as the planned effect.

---

## Objectives Completion

| Objective | Status | Notes |
|---|---|---|
| N1 + N5: paper cards, news effects on the night | Complete | 3 slots, 6 values; hunger/power/blackout effects unreachable for the twin rows' players (by row choice, not code) |
| N2: night files at most one story | Complete | `night_story` last in night kit `run_end`; 6 cases; angle `cond`; boss flags |
| N3: inquiry in the paper; where the people went | Complete | `annex_dead` + `annex_reopens`; `val.watch_pulled` empties `patrol_foundry` |
| Sim rows, gate bookkeeping | Complete | rows 175–188, tally `news_story`, `watch_pulled`; EXCLUDED 179, 180, 185 |
| Docs | Complete | `docs/news.md` new; 7 docs updated |

---

## Execution Detail

Pinned tool: ef-sim built from EF main **dc9de33** (`git archive` → scratch → `dotnet build -c Release tools/EfSim`); every run below and the close used it. Base: NE master **b822bed** (175 rows, not the plan's 144). Every sim run used a scratch snapshot of the worktree, so the worktree never held untracked output.

### Step 0: Start and baseline (V0)
**Actual:** plan → In Progress (b822bed on master); worktree `.projexwt/2612021922-night-desk-first-news`; base lint (0 errors / 4 warnings, pre-existing), 4000- and 2000-run digests+tally, gate +4.22 / +4.07, ButcherHunt lint 0/0 + 29 digests. Anchors re-resolved; all present.
**Deviation:** none (line numbers shifted; row count 175).

### Step 1: Values and paper cards — fde1b8a
**Planned:** 7 values, 3 paper slots first, keypad `when`, 14 keys.
**Actual:** as planned. `watch_pulled` uses `lockdown(night_expeditions:ne_annex, investigation)` (pack-qualified, as `word_cordon`). Two stale slot comments corrected ("never dropped by another city card"; "Every other slot is told").
| File | Change | Planned? | Lines (new) |
|---|---|---|---|
| `ExpeditionFramework/rules.json` | 7 values + comment | Yes | 257–269 |
| `ExpeditionFramework/areas.json` | comment, 3 slots, keypad `when` | Yes | 194–199, 213–242, 282–285 |
| `Localization/{en,ja,zh}.csv` | header(s) + 14 keys | Yes | appended from 1396 |
**Verification:** lint 0/4 (= base); 4000-run digests + tally lines vs base: empty diff.

### Step 2: The night under the news — b7db7b0
**Planned:** dark/medicine/hunger DCs, `give_water`, gated loot twins, `looter_crew`, evidence alert + hot arms.
**Actual:** as planned (comments added per edit). `bait_dc` gets a comment line.
| File | Change | Planned? | Lines (new) |
|---|---|---|---|
| `events.json` | `patrol_wait` DC; give/food DCs; `give_water` | Yes | 196–199, 654–669, 689–701 |
| `rules.json` | `bait_dc` | Yes | 151–153 |
| `loot.json` | `ne_supplies` twins; tier0/1 water; tier1/2 evidence arms; tier2 scrap | Yes | 12–60, 730–735, 782–801, 817–827, 848–854 |
| `areas.json` | `looter_crew` + Foundry pool | Yes | 128–131, 537 |
| `kit.json` | evidence alert in `run_start` | Yes | 352–358 |
| CSVs | 5 keys | Yes | appended |
**Deviation:** row 115 moved (see Deviations 1).
**Verification:** lint 0/4; 4000-run diff vs base: only `runs[115]` (digest + table).

### Step 3: Where the people went — 6092730
**Actual:** `patrol_foundry` as planned; the lax line is an `if`, so its `when` was extended there. events.json 950–1009; 1 key.
**Verification:** moved digests exactly `117`, `119` (the Foundry rows storing an Annex inquiry).

### Step 4: The night files its story — 12c1ad5
**Actual:** `values.commissary_spotted` (areas.json 377–381) and its use (422); `rival_walked` in `rival_outcome` (rules.json 562–564); `news_boss_down` + `night_story` (rules.json 694–756); `{ "night_story": {} }` last in kit `run_end` (kit.json 461–463); nine bosses' `on.defeated` (enemies.json 212, 268, 325, 631, 688, 745–746 drone swarm merged into its existing `on`, 1062, 1119, 1176); 44 keys.
**Deviation:** `soft` passed as a param (`hit.soft` from the hook) instead of read inside the shared effect; reopening `days` pack-qualified; six boss lines aligned with their intros (Deviations 2–3).
**Verification:** table lines identical to Step 3 run; all 175 digests moved (stories hashed); "all checks passed" (no empty body, A3/A4 hold); gate +4.22; BH lint 0/0, digests identical.

### Step 5: Sim rows, tally, gate bookkeeping — e7787ef
**Actual:** sim.json rows 175–188 (B = 175), tally += `news_story`, `watch_pulled`, `expect.offered` += `give_water` (sim.json 1073–1111); matched.py EXCLUDED 179, 180, 185 (29–31).
**Verification:** 4000 and 2000: exit 0, "all checks passed"; `tally_check.py` OK; rows 0–174 = Step 4 run; vs base only 115, 117, 119.

### Step 6: Docs — 38eabd4
**Actual:** `docs/news.md` (113 lines) + README line; lockdowns (inquiry stories, blackout, § Where the people went, tally), reputation (paper first), ledger (fourth read-back), extending (pools → paper cards, `run.area_no` 1–4), testing (rows 175–188, tally notes), balance (cordon numbers, § The paper).
**Verification:** V8 all ✓ (below).

### Post-execution — 4e39f77
Plan and log → Complete, `Log:` header; criteria ticked with notes.

---

## Complete Change Log

> Derived from `git diff --stat master...projex/2612021922-night-desk-first-news`.

### Files Created
| File | Purpose | Lines | In Plan? |
|---|---|---|---|
| `docs/news.md` | The paper: cards, effects, stories, save keys, tests | 113 | Yes |

### Files Modified
| File | Changes | In Plan? |
|---|---|---|
| `ExpeditionFramework/rules.json` | +84/−… : values, `bait_dc`, `rival_walked`, 2 effects | Yes |
| `ExpeditionFramework/areas.json` | +58: slots, keypad `when`, `looter_crew`, `commissary_spotted` | Yes |
| `ExpeditionFramework/events.json` | +44: hide/gift DCs, `give_water`, `patrol_foundry` | Yes |
| `ExpeditionFramework/loot.json` | +63: gated twins and additions | Yes |
| `ExpeditionFramework/kit.json` | +11: evidence alert, `night_story` call | Yes |
| `ExpeditionFramework/enemies.json` | +11: nine `on.defeated` | Yes |
| `Localization/en.csv` / `ja.csv` / `zh.csv` | +65 / +66 / +66: 64 keys, headers | Yes |
| `sim.json` / `tools/matched.py` | 14 rows, 2 tallies, offered; 3 EXCLUDED | Yes |
| `docs/{README,balance,extending,ledger,lockdowns,reputation,testing}.md` | as Step 6 | Yes |

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| C1 Steps 1–2 neutral on old rows | V2 diff vs base | Pass with exception | 174/175 identical; `runs[115]` (blackout pin) moved, KO 18.6 → 18.6, cleared 35.2 → 36.2 |
| C2 Step 3 only lock rows; Step 4 digests only | V3, V4 | Pass | moved 117, 119; Step 4 tables identical |
| C3 cards where/when ruled | rows 184–187 `expect` | Pass | all checks passed |
| C4 stories change their runs as D5 | twin rows | Pass (partial coverage) | water 58.8/8.4 → 56.4/9.3; evidence 36.0/18.0 → 29.0/20.6; scrap 27.9/25.5 → 25.8/24.4; medicine digest moves; hunger/power/blackout twins identical (players never reach those reads); `give_water` offered |
| C5 ≤ 1 story, reopening, bodies render, boss flags | V5, V6, row 188 | Pass | exit 0; tally_check OK; 0 ≤ news_story ≤ 6 |
| C6 watch only under the Annex inquiry | V6 | Pass | `watch_pulled` 0.12 in 117, 119; 0 elsewhere |
| C7 gate ≥ +3.0 = base; BH clean | matched.py; BH lint/run | Pass | **+4.22 (4000), +4.07 (2000)**, base equal; BH 0/0, digests identical |
| C8 lint, CRLF, rumour keys | V1, V8 | Pass | 0 errors / 4 warnings (= base); all CRLF; rumour_keys exit 0; 64 = 64 = 64 |
| C9 docs | V8 | Pass | news.md linked; hygiene grep 0 (= base) |

**Overall:** 9/9 (C1 with one accepted row, C4 with three no-op twins).

---

## Deviations from Plan

### 1. Row 115 moved in Step 2
- **Planned:** every pre-existing row byte-identical after Steps 1–2 ("news reads 0 in every old row").
- **Actual:** `runs[115]` (Annex, `news:stationWideBlackout` pinned since the lockdown plan) moved: `val.news_dark` 1, read only by the `patrol_wait` DC.
- **Reason:** the plan's Current State missed that one old row pins a news story.
- **Impact:** gate-excluded row; its checks pass; gate unchanged.
- **Recommendation:** future plans: list rows with `news:` pins before claiming neutrality.

### 2. `news_boss_down` takes `soft` as a param
- **Planned:** read `hit.soft` inside the shared effect. **Actual:** each boss passes `"soft": "hit.soft"`. **Reason:** shared effects' `arg.` names only their params (`deal_sold_item` precedent); passing the flag is the safe form. **Impact:** none measurable.

### 3. Pack-qualified Annex id; boss copy aligned
- `lockdown(night_expeditions:ne_annex, investigation)` in `watch_pulled` and the reopening `days` (as `word_cordon`), so the reads hold from another pack's area.
- Boss lines changed to match intros (plan asked): brood mother "last chamber"; sluice "crew ... floodgate"; Lockdown Unit "armory bulkhead"; Riot Captain a lone holdout at his post (draft had him running looter crews); drone swarm "ceiling racks"; pump warden "main intake turbine".

---

## Issues Encountered

### 1. context-mode stubs
- **Description:** whole-file reads of the plan (52 KB) and big shell outputs came back as stubs.
- **Severity:** Low. **Resolution:** `slice()` reads; shell output redirected to scratch and sliced; all edits by an exact-match Python replace that keeps CRLF, with sizes logged before/after. No whole-file write from a read.

### 2. First table compare missed the outcome table
- **Description:** `ef-sim` prints the outcome table with area-name lines and the tally with `runs[i]` lines; a `^runs\[` grep compares only the tally. **Resolution:** a parser comparing both blocks per row; re-checked every stage (results above unchanged). **Prevention:** compare digests plus both tables.

---

## Key Insights

**Rationale promoted:** `docs/news.md` (why paper cards borrow pools, first-kill flags, no-dice angle), `docs/balance.md` § The paper (neutrality, row 115), `docs/lockdowns.md` § Where the people went.

### Lessons Learned
1. **Twin rows must reach the read they test.** Hunger, power and blackout twins on careful/handmade at security 0 play their base rows exactly: the careful player carries no food, and only a hunting watch (≤ −50) or the Annex patrol offers the hide. Coverage for those three effects is row 115 (blackout) only.
2. **Loot weight changes keep table lines, move digests.** Halving bandage weights changes which item a find is, not the draw count, so outcomes hold (178, 179).

### Gotchas
- `ef-sim` locates EF by its own path (`bin/<cfg>/net8.0` → repo root): a pinned build must sit inside a full EF tree (`git archive` of the pinned commit), not a bare copy of the binary.
- `--runs N` overrides every row's `runs`, so `expect` minimums written for 200 runs still pass at 4000.

---

## Recommendations

### Immediate Follow-ups (human)
- [ ] In-game play test (install by hand): a live story's paper card shows first on its areas; next morning's paper holds the night's story and angle; the inquiry's sealing and reopening land on the right mornings; headline voice.
- [ ] Decide whether `found_alive` (every knocked-out night) is too frequent once played.
- [ ] Translate the 64 keys in ja/zh before release (marked "translate before release").

### Future Considerations
- Rows that reach hunger (a food kit), power/blackout (security −80 in the Foundry/Sump) if those effects need numbers.
- N4 (customers read `news(night_expeditions:ID)`), side-passage boss stories, ButcherHunt's own story.

---

## Related Projex Updates

| Document | Update |
|---|---|
| 2612021922-night-desk-first-news-plan.md | Complete; Walkthrough, Log, Completed; → closed |
| 2612021922-night-desk-first-news-log.md | Complete; → closed |
| 2611300248-night-desk-news-links-imagine.md | stays open (N4, N6–N11 remain); walkthrough linked |
| 2611302101-decisions-to-review-memo.md | not touched (order item 5 done; items 6–7 remain; the orchestrator owns it) |

---

## Appendix

### Commits (squashed)
- b822bed (master) projex: start execution of night-desk-first-news
- fde1b8a projex: step 1 - news values and paper map cards
- b7db7b0 projex: step 2 - the night under the news
- 6092730 projex: step 3 - the Foundry watch at the Annex cordon
- 12c1ad5 projex: step 4 - the night files its story
- e7787ef projex: step 5 - news sim rows, tally and gate bookkeeping
- 38eabd4 projex: step 6 - the paper docs
- 4e39f77 projex: complete night-desk-first-news
