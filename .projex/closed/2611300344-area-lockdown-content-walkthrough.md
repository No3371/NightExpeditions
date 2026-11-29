# Walkthrough: Area lockdown content — the Precinct's inquiry, the blackout, the cordon card

> **Execution Date:** 2026-11-30
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; close-projex subagent for the close review)
> **Source Plan:** 2611300344-area-lockdown-content-plan.md
> **Parent:** 2611300344-area-lockdown-content-plan.md
> **Log:** 2611300344-area-lockdown-content-log.md
> **Review:** 2611300350-area-lockdown-content-plan-review.md
> **EF dependency:** 2611300313-area-lockdowns-walkthrough.md (ExpeditionFramework, closed; EF `main` 6c7fe76)
> **Duration:** ~2 h (execution 05:16–07:05 by the log's clock; close review after)
> **Result:** Success

---

## Summary

NE is now the first consumer of EF area lockdowns. Five enemies carry `security`. A lethal death of one of the Precinct's people (enforcer, sergeant, Commissary guard) in Annex Nine or the Commissary shuts that area for `val.lockdown_days` (2; 1 at security ≥ 50, 3 at ≤ -50) and writes a night-log line. The Annex also shuts while the game's `stationWideBlackout` news runs. While the Annex inquiry runs, the Sump and the Foundry may show a told cordon card (a peddler, from `word_black`'s pool). Text is in en/ja/zh. There are 9 new sim rows, an `inquiry` tally and 4 gate exclusions. Every existing ef-sim table row is byte-identical, the matched gate is unchanged (+3.27 pp PASS), and every digest that moved is explained by the lock writes alone.

---

## Objectives Completion

| Objective (plan C#) | Status | Notes |
|---|---|---|
| C1 tags + `run.kills_security` at 3 sites | Complete | V8 5 / combat 1 / events 2; Foundry inquiry 0.00 (V11) |
| C2 Annex `investigation`+`blackout`, Commissary `investigation`, `run_end` locks + `run.inquiry` + night log | Complete | V8 areas 2 / 5; rows 112–116 pass |
| C3 `word_cordon` slot (pool `word_black`) + kit schedule | Complete | rows 117, 119, 120 pass (shown / withheld) |
| C4 text 10 keys + header + 3 rumours, en/ja/zh parity | Complete | V9 PASS; J1 at close: 2 lines reworded (below) |
| C5 gate: tables identical, Sump/Foundry/BH digests identical, no-lock copy identical | Complete | V2–V5 |
| C6 new rows at 4000 and own counts; `inquiry` 0.00 on Sump/Foundry | Complete | V1, V10, V11 (one accepted deviation, row 30) |
| C7 lint K, tools, builds, ScanCheck | Complete | V6, V7, V13 |
| C8 docs | Complete | V12 |

---

## Execution Detail

> Derived from `git log`/`git diff master..projex/2611300344-area-lockdown-content` and the execution log. Base `M0` = `master` 97cf973 throughout. `master` did not move before close, so no rebase was needed.

### Step 0: Preconditions and baselines
**Planned:** confirm A1 against EF docs; build ef-sim from EF `main`; base outputs.
**Actual:** EF `main` 6c7fe76 `feat(core): area lockdowns with a reason on the card`. A1 names held unchanged (`lockdowns: { ID: { title, description, when? } }`, effect `lockdown { reason, days[, area] }`, read `lockdown(AREA[, REASON])` with `PACK:AREA`, sim `lockdowns` / `expect.locked` / `shown`). `B` = 112 rows, `K` = 30 warnings; base run, lint and ButcherHunt outputs taken.
**Deviation:** none. Commit `9057f9a` (log only).

### Step 1: Who counts — tags and `run.kills_security`
**Planned/Actual:** `security` tag on `ne_enemy_commissary_guard`, `ne_enemy_riot_frame`, `ne_enemy_enforcer`, `ne_enemy_lockdown`, `ne_enemy_sergeant`, with comments. `combat.json` `defeated`: `run.kills_security += self.#security && self.#human && !hit.soft`. `events.json` `surrender.finish` / `subdued.finish_off`: `+= target.#security && target.#human`. Digests 112/112 identical to base.
**Files:** `ExpeditionFramework/enemies.json` (+16/−6), `combat.json` (+6), `events.json` (+3). Commit `91c0f3c`. Deviation: none.

### Step 2: The inquiry and the blackout on the map
**Actual:** `areas.json` top-level `values.lockdown_days`. `ne_annex` gets `lockdowns` (`investigation`; `blackout` `when: news(stationWideBlackout)`) and `on.run_end`. `ne_commissary` gets `lockdowns.investigation` and a `run_end` `if`. CSVs gain a `# Lockdowns:` header and 7 keys before `# Customer rumours:`. Lint is unchanged. Digests moved only on Annex (19) and Commissary (5) rows.
**Deviation:** ja/zh reworded from the plan drafts for nativeness (zh uses the pack's 安保部门). Commit `be37836`.

### Step 3: The cordon card on the other areas
**Actual:** `night_area` gets the `word_cordon` slot (pool `word_black`, chance 50, told; `when: lockdown(night_expeditions:ne_annex, investigation) > 0 && game.rep.black_market < 50`) and its comments. `kit.json` schedules from `word_black` when `intel(word_cordon) > 0`. The CSVs gain the cordon title/desc/help and 3 rumour lines. `rumour_keys` exits 0. Digests are as in Step 2.
**Deviation:** zh small rewordings (log). Commit `a497c3a`.

### Step 4: Sim rows, tally, gate tooling
**Actual:** `tally` gains `inquiry`. Rows 112–120 were appended (112–114 inquiry length by standing, 115 blackout, 116 Commissary booked night shut, 117/118 cordon twin, 119 withheld on a black-market day, 120 Sump with the lower-level card). `tools/matched.py` `EXCLUDED` is now a multi-line dict holding row 59 + rows 112–115.
**Deviation:** V11 row 30 (below). Commit `51a87c8`.

### Step 5: Docs
**Actual:** new `docs/lockdowns.md`. Edits to `README.md`, `docs/README.md`, `reputation.md`, `commissary.md`, `non-lethal.md`, `extending.md`, `testing.md` and `balance.md` (new `## Lockdowns`). Commit `4b6ca9b`. Deviation: none.

### Step 6: Full suite
**Actual:** V1–V13 and the brief's standing checks (EF tests/Sim, EF builds, ScanCheck). All passed (log). Commit `6fa34aa`.

### Close: J1 text review (orchestrator's request)
**Actual:** read every new line in the three languages against the pack's terms. ja: 保安局/執行官/第9別館/耐爆扉/闇商人/荷台/売店. zh: 安保部门/执法者/九号附楼/防爆门/夜市小贩/配给站. No placeholders in any new line. Two edits, each keeping its key, line and meaning:
- en `ne_lockdown_investigation_desc`: "…one of its old officers dead on the floor. ~~Officers~~ **Uniforms** on the blast doors until the forms are filed." The old text said "officers" twice in two sentences.
- zh `ne_lockdown_investigation_desc`: 九号附楼~~在账面上~~**名义上**仍归安保部门管辖。 账面 is accounting talk; 名义上 is the idiom for "on paper".
ja is unchanged: plain-form narration, street speech in the rumours.
**Files:** `Localization/en.csv`, `Localization/zh.csv` (1 line each), log. Commit `dacd5c8` `fix(text): the inquiry's lines read native`. After it, the full suite was re-run on the final files (below).

---

## Complete Change Log

> Derived from `git diff --stat master..projex/2611300344-area-lockdown-content`.

### Files Created
| File | Purpose | Lines | In Plan? |
|---|---|---|---|
| `docs/lockdowns.md` | Who counts, the inquiry, blackout, cordon card, shut area, save keys, testing | 102 | Yes |

### Files Modified
| File | Changes | Lines | In Plan? |
|---|---|---|---|
| `ExpeditionFramework/areas.json` | `values.lockdown_days`; Annex `lockdowns` + `run_end`; Commissary `lockdowns` + `run_end` `if`; `word_cordon` slot; template comments | +61/−8 | Yes |
| `ExpeditionFramework/combat.json` | `run.kills_security` in `defeated` + comment | +6 | Yes |
| `ExpeditionFramework/enemies.json` | `security` on 5 enemies; comments | +16/−6 | Yes |
| `ExpeditionFramework/events.json` | `run.kills_security` in both finish loops | +3 | Yes |
| `ExpeditionFramework/kit.json` | schedule `word_black` on `intel(word_cordon)`; comment | +6/−5 | Yes |
| `Localization/{en,ja,zh}.csv` | header + 10 keys (lines 995–1004), 3 rumour lines (1023, 1038, 1052) | +14 each | Yes |
| `sim.json` | 9 rows (112–120); tally `inquiry` | +20/−2 | Yes |
| `tools/matched.py` | `EXCLUDED` + 112–115 | +7/−1 | Yes |
| `README.md`, `docs/README.md`, `docs/{balance,commissary,extending,non-lethal,reputation,testing}.md` | lockdown sections and rows | +84/−9 | Yes |
| `.projex/` plan, log | status, log | — | workflow |

### Planned But Not Changed
None.

---

## Success Criteria Verification

Re-run at close on the final branch tip `dacd5c8` (`git archive` exports to the close's scratch; ef-sim from EF `main` 6c7fe76; base = `master` 97cf973):

```
V1  run --runs 4000 --digest --tally: ef-sim night_expeditions: all checks passed (121 digests); own counts: all checks passed
V2  matched.py: existing table rows identical: 112/112 | matched pairs: 20, excluded Annex rows: 5 | gate: matched Foundry KO - Annex KO = +3.27 pp, bar +3.0: PASS | exit 0
V3  digests i<112: ne_sump 42/42 and ne_foundry 44/44 identical; moved ne_annex 19/21 (28, 29 identical: pack_baton careful/greedy), ne_commissary 5/5
V4  no-lock copy (both run_end ifs removed): 112/112 digests identical to base; only FAILs are new rows 112-114 "locked ... got 0"
V5  ButcherHunt --with NE: output identical to base (25 digests, all checks passed)
V6  lint --strict: 0 error(s), 30 warning(s); 31 sorted WARN lines identical to base
V7  rumour_keys: 46 cards + 15 lead-ins, missing 0, never said 0, story/placeholder mismatches 0, exit 0; zoh_members problems 0, exit 0
V8  enemies 5; kills_security combat 1, events 2, areas 2; areas lockdown/lockdowns/word_cordon 5; kit 1; combat 1; events 2
V9  PASS: 1304 lines each, 13 keys once each at 995-1004, 1023, 1038, 1052 in all three; header identical; no edge spaces, quotes or braces; cordon help = black-market help per language
V10 (execution, Step 4; pack logic unchanged since) locked 92 < 131 < 176 of 300 at security 80 / 0 / -80
V11 inquiry 0.00 on all 90 Sump/Foundry rows; rows 112-114 0.26/0.25/0.26; Annex smg/shotgun 0.25-0.34; pack_baton careful 0.00, greedy 0.00, finisher 0.02
V12 lockdowns 26, README 2, docs/README 1, reputation 4, commissary 4, non-lethal 3, extending 6, testing 6, balance 9
V13 NE Release plain + SelfTests: 0 warnings 0 errors (DLL 53248); ScanCheck each HARD FLAGS: 0, PENDING: 0, CAPABILITIES: none
EF  tests/Sim: All checks passed; EF Release plain / SelfTests / DevTools 0/0, ScanCheck each 0 / 0 / none;
    SampleArea, Showcase, Starter: lint 0/0, run all checks passed (EF unchanged by this plan)
Mods folder: newest file still 2026-11-29 21:21 (nothing installed)
```

**Digest moves explained:** every moved digest is an Annex or Commissary row whose nights kill the Precinct's people. Each such night writes `lockdown.ne_annex` / `lockdown.ne_commissary` to memory and one night-log line. V4 proves it: removing just the two `run_end` blocks returns all 112 digests to base. Rows 28/29 (non-lethal `pack_baton`) never kill security, so they don't move. Row 30 (`pack_baton finisher`) moves because it finishes the people it downs.

### Acceptance Criteria Summary

| Criterion | Method | Result |
|---|---|---|
| C1 | V8, V11 | Pass |
| C2 | V8, V1, V10 | Pass |
| C3 | V8, V1 (rows 117, 119, 120), V7 | Pass |
| C4 | V9, V7, J1 | Pass (2 text fixes at close) |
| C5 | V2, V3, V4, V5 | Pass |
| C6 | V1, V10, V11 | Pass (V11 row-30 deviation accepted) |
| C7 | V6, V7, V13 | Pass |
| C8 | V12 | Pass |
| J1 | read at close | Pass after 2 edits |
| J2 | in game | **Not run**: needs the running game (user) |
| J3 | JSON comments read at close | Pass: no projex labels/line numbers; rejected alternatives named (own pool, Foundry turf, martial law/patrol drives, crackdown, count vs max, machines counting, guards shutting nothing) |

**Overall:** 8/8 criteria pass; J2 pending the user.

---

## Deviations from Plan

### Deviation 1: V11 `pack_baton finisher` reads 0.02 (accepted as designed)
- **Planned:** `inquiry` ≤ 0.01 on the 3 Annex `pack_baton` rows.
- **Actual:** careful 0.00, greedy 0.00, finisher 0.02.
- **Reason:** the finisher bot puts down the people it knocks out. By the plan's own rule (N2: "finished after … being subdued"), finishing a downed person is a lethal death. The bound was written with non-lethal play in mind.
- **Impact:** none. Behaviour is as designed; non-lethal play still opens no inquiry. The orchestrator accepted it at close.
- **Recommendation:** a future plan's bound should name the non-lethal rows only.

### Deviation 2: start-execution commit on the ephemeral branch
- The `Ready → In Progress` change was committed on the branch (`824d2bd`), not on `master`, to keep the main checkout clean. It reaches `master` in the squash.

### Deviation 3: checks on files-only snapshots; `projex: step N` subjects
- Execution checks ran on scratch snapshots `cmp`-identical to the worktree. Step commits use the workflow's `projex: step N - …` form. The landing subject is conventional.

### Deviation 4: text rewordings
- ja/zh drafts were reworded during execution (log Steps 2, 3), plus the 2 close fixes above. Keys, order and meaning are as planned.

---

## Issues Encountered

- **CRLF working files** (autocrlf): the first edit script's anchors failed and touched nothing. The helper now reads LF and writes back each file's own endings. Severity Low.
- **Commit subjects > 72 chars**: lint rolled them back; they were reworded. Low.

---

## Key Insights

**Rationale promoted:** `docs/lockdowns.md` (who counts, why machines and Foundry deaths don't, length by standing), `docs/extending.md` (cordon borrows `word_black`; other packs' areas can show it), `docs/balance.md` § Lockdowns (frequency numbers).

### Lessons Learned
1. **Digest moves need a counterfactual copy.** The lock writes move digests without moving any table. A no-lock copy (V4) that returns every digest to base is what makes "moves only by the lock writes" a proof rather than a claim.
2. **Bounds should be written per play style.** The V11 bound covered all `pack_baton` rows, but one of them is a finisher. Write such bounds for the rows the rule exempts, not for every row of a kit.

### Pattern Discoveries
1. **Borrowed pool for a template slot.** A new told slot in a shared template can borrow an existing pool (`word_cordon` → `word_black`). That way no extending area, other packs' included, fails to load for want of a new pool name.
2. **`PACK:AREA` in template text.** A template's expressions compile as the extending area's own, so cross-area reads in a template need the pack prefix.

### Gotchas / Pitfalls
- A sim row evaluates locks only when it expects `locked`, rolls intel or has `after`. Existing Annex `days` rows don't, so their tables stay identical even though their memory changes.

---

## Recommendations

### Immediate Follow-ups
- [ ] **User, in game (J2, DevTools build):**
  - Kill an enforcer in the Annex. The night log should show the line; the next map should show the Annex greyed with "Precinct inquiry", its description and "(2 days left)".
  - The Sump and the Foundry should show the cordon card on some days.
  - A night that only wrecks the riot frame or the Lockdown Unit, or only subdues, should leave the Annex open. A finished surrender should shut it.
  - The DevTools "lock down Annex Nine (blackout)" button should read "Blast doors down (3 days left)". "(today only)" should show only while the game's own blackout runs.
  - A booked Commissary inside an inquiry should show greyed.
- [ ] Open questions for the user (plan § Open Questions, non-blocking):
  - N2: people-only counting versus the alternatives.
  - N1/N9: the enemy list and the Commissary shutting.

### Future Considerations
- A news/paper story for an inquiry (imagine N2/N3) can read `lockdown(ne_annex, investigation)`.
- A ZF read of locks would let the food thief skip a shut day (EF/ZF scope).

---

## Related Projex Updates

| Document | Update |
|---|---|
| 2611300344-area-lockdown-content-plan.md | Complete; Walkthrough + Log links; → closed |
| 2611300344-area-lockdown-content-log.md | Complete; close entry; → closed |
| 2611300350-area-lockdown-content-plan-review.md | Resolved by this execution → closed |
| 2611300313-area-lockdowns-plan.md / -walkthrough.md (ExpeditionFramework) | Already closed; other repo, not edited |
| 2611300248-night-desk-news-links-imagine.md | Still open (broader news directions); not moved |

---

## Appendix

### Branch commits (squashed into `master`)
```
824d2bd projex: start execution of area-lockdown-content
9057f9a projex: step 0 - baselines and lockdown names
91c0f3c projex: step 1 - security tag and the Precinct's dead counted
be37836 projex: step 2 - the Precinct's inquiry and the blackout shut areas
a497c3a projex: step 3 - the cordon card on the Sump and the Foundry
51a87c8 projex: step 4 - lockdown sim rows, inquiry tally, gate exclusions
4b6ca9b projex: step 5 - lockdowns in the docs
6fa34aa projex: complete area-lockdown-content
dacd5c8 fix(text): the inquiry's lines read native
(+ the close commit adding this walkthrough)
```
