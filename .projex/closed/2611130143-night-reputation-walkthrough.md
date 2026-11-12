# Walkthrough: Night Reputation

> **Execution Date:** 2026-11-13
> **Completed By:** Claude Opus 5.5 (execute + close, orchestrated) | patch: Claude Sonnet 5.5
> **Source Plan:** 2611130143-night-reputation-plan.md
> **Parent:** 2611130143-night-reputation-log.md
> **Duration:** ~16 min execution (01:50–02:06) + audit + one patch
> **Result:** Success (C11 met in intent, not as literally written — see § Success Criteria)

---

## Summary

NER nights now settle into the city's factions at `run_end`: one `rep_settle` helper rolls a hear-chance and an amount per faction, gains are throttled by a weekly per-faction budget in pack memory, losses are never cut. Peddler (black market), patrol (security) and a new standoff `talk_down` (security) read standing, each neutral at 0. Audit verdict Accept with Conditions; patch `41b79be` closed S1/S2 (+ M1–M3); C11 recorded here as met against the reseed noise floor.

**Related Projex:** 2611122348-night-reputation-proposal.md (source, Draft, untracked in base checkout) | 2611130211-night-reputation-audit.md | 2611130250-night-reputation-audit-fixes-patch.md | 2611122249-night-ledger-sprint.md

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| Settle night ledger into factions at `run_end` (C1–C5) | Complete | 1 helper, 5 calls, 8 `reputation` effects all in `kit.json`; fading gains-only after patch |
| Three reads neutral at 0 (C6) | Complete | Peddler placement deviated (correct); double greeting removed by patch |
| Text en + zh (C7) | Complete | 16 + 16 keys; `ne_event_peddler_regular` reworded by patch |
| `sim.json` row 28, README (C8, C13) | Complete | Rows 1–27 untouched |
| Gates (C9–C12) | Complete | C11 met in intent (reseed noise floor) |

---

## Execution Detail

### Step 1: Flags the settlement reads (`008ba37`)
**Planned:** `area_no` + turf flags per area; slag leader stat `rep_rev`; `run.rep_rev_boss` at boss win; `run.rep_robbed` at stranger rob / surrender finish; `run.rep_peddler` at peddler enter.
**Actual:** As planned. **Deviation:** None.

| File | Change | Planned? | Details |
|------|--------|----------|---------|
| `ExpeditionFramework/areas.json` | Modified | Yes | L139, 150, 161: `area_no` 1/2/3 + `turf_lower`/`turf_security`/`turf_upper` in each `vars` |
| `ExpeditionFramework/enemies.json` | Modified | Yes | L732–733: `ne_enemy_slag_leader.stats` `"rep_rev": 1` + comment |
| `ExpeditionFramework/combat.json` | Modified | Yes | L383: `run.rep_rev_boss = role.boss.rep_rev` inside `run.boss_fight` won branch |
| `ExpeditionFramework/events.json` | Modified | Yes | `rep_robbed` +1 in surrender `finish` and stranger `rob`; `run.rep_peddler = 1` first in peddler `enter` |

**Verification:** lint `--strict` 0/0. Auditor probe proved `role.boss.rep_rev` live (negative control `got 244`).

### Step 2: `rep_settle` helper and five faction blocks (`1fb00dd`)
**Planned:** helper in `rules.json` (params `n`, `home`, `spent`, `cur`); `run_end` week reset, five calls, `rep_last_area`.
**Actual:** As planned, text verbatim. Patch `41b79be` later changed the chance term to `- (arg.n > 0 ? min(30, arg.spent / 5) : 0)` (audit S1) and reworded the header comment.
**Deviation:** Fading gains-only (post-audit; matches proposal § Anti-farming over plan C2's literal text).

| File | Change | Planned? | Details |
|------|--------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | L352–381: comment block + `rep_settle` |
| `ExpeditionFramework/kit.json` | Modified | Yes | L218–266: comment, week-reset `if`, 5 faction blocks (lower ±, black ±, security ±, upper +, revolution −), `memory.rep_last_area`; patch adds comments on one-sided upper/revolution blocks |

**Verification:** 2 new `dice(` calls, both behind `arg.n != 0`; formulas match C2/C3 term by term (audit J3 re-done).

### Step 3: Reads — peddler, patrol, talk-down (`3b879cd`)
**Planned:** two peddler `if`s after `run.rep_peddler`, before the `cond`; patrol DC ternary + lines; standoff `talk_down`.
**Actual:** Peddler `if`s placed after the six `run.peddler_*` resets, immediately before the `cond`. Patrol `wait.check.dc` = `game.rep.security <= -50 ? 12 : game.rep.security >= 50 ? 5 : 8`. `talk_down` between `smokes` and `bait`. Patch removed `run.peddler_friendly = 1` from the regular branch (audit M1: two greetings on one visit).
**Deviation:** placement — plan's literal anchor sat before the `run.peddler_wary` reset, making the cold branch dead. Hazard named in code comment.

| File | Change | Planned? | Details |
|------|--------|----------|---------|
| `ExpeditionFramework/events.json` | Modified | Yes | L172–184 `talk_down`; L438–442, 454, 456 patrol; L817, 824–835 peddler; patch adds `rep_robbed` rationale comment (L239–241) |

**Verification:** every hunk behind a ±50 guard or a ternary defaulting to old DC 8 → identical at standing 0.

### Step 4: Text en + zh (`13afb5b`)
**Actual:** `# Reputation` section, 16 keys appended to `Localization/en.csv` and `Localization/zh.csv` (L869–885). Patch changed `ne_event_peddler_regular` ("They open the cart wide." → "They nod you over to the cart.", zh equivalent; audit M2). **Deviation:** None beyond patch.
**Verification:** en ASCII; 8 `ne_rep_*` zh lines carry `{0}`; lint parity ✓.

### Step 5: `sim.json` row 28, README, gates (`f9b4dc5`)
**Actual:** row 28 appended (Annex, carried memory, rep expects); README `## The city hears` (L74–112), Testing "last four rows" → "last five rows" + paragraph, Differences bullet. Patch: "(gains only)" on fading; "a bad night that is heard always costs" (audit S2).
**Deviation:** Testing count wording; README table lists upper +0.5 for any Foundry boss (code and C5 agree).

| File | Change | Planned? | Details |
|------|--------|----------|---------|
| `sim.json` | Modified | Yes | L192–195: comma + row 28 |
| `README.md` | Modified | Yes | L74–112 section, L127, L133–139 Testing, L186–187 Differences |

---

## Complete Change Log

> **Derived from:** `git diff --numstat master..projex/2611130143-night-reputation` (pre-close).

### Files Modified
| File | +/− | In Plan? |
|------|-----|----------|
| `ExpeditionFramework/areas.json` | +3/−3 | Yes |
| `ExpeditionFramework/combat.json` | +1 | Yes |
| `ExpeditionFramework/enemies.json` | +2 | Yes |
| `ExpeditionFramework/events.json` | +37/−3 | Yes |
| `ExpeditionFramework/kit.json` | +49/−1 | Yes |
| `ExpeditionFramework/rules.json` | +30 | Yes |
| `Localization/en.csv` | +17 | Yes |
| `Localization/zh.csv` | +17 | Yes |
| `README.md` | +49/−1 | Yes |
| `sim.json` | +4/−1 | Yes |

### Projex Docs
`2611130143-night-reputation-plan.md` (status/log header), `-log.md`, `2611130211-night-reputation-audit.md`, `2611130250-night-reputation-audit-fixes-patch.md` (born closed), this walkthrough.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 one helper, 5 calls, `reputation` only in `run_end` | grep + audit read | Pass | 8 `"reputation":` all in `kit.json` |
| C2 chance | code read | Pass | post-patch: fading applies to gains only (S1), per proposal intent |
| C3 amount/cap/budget/ceiling | code read | Pass | `clamp(n*(74+dice(1,51))/100,-150,150)`; gain cut to `200-spent`, 0 at `cur>=100` |
| C4 weekly budget, 6 memory names | lint strict + grep | Pass | each read and written |
| C5 mapping | code read + probe | Pass | slag-leader path proven live |
| C6 reads neutral at 0 | guard review | Pass | M1 double greeting fixed |
| C7 16 keys en+zh | CSV diff + lint | Pass | |
| C8 sim rows 1–27 byte-identical | `git diff master -- sim.json` | Pass | comma + 3 lines |
| C9 lint strict 0/0 | re-run at close | Pass | `lint night_expeditions_reborn: 0 error(s), 0 warning(s)` (framework `bdf3b12`) |
| C10 sim 4000 all checks | re-run at close | Pass | exit 0, 28 `^ne_` rows, `ef-sim night_expeditions_reborn: all checks passed`; output byte-identical to the patch step's `patch-after.txt` (deterministic); row 28 8.2/76.4/23.6 |
| C11 ±1 pt vs baseline | re-run at close vs `baseline.txt` + reseed control | Met in intent | rows 1–27, 81 cells: max \|Δ\| 1.9, mean 0.65, 11 rows with a cell > 1.0; control max 2.6 |
| C12 scratch sims A/B/C | executor `repA`–`repD` (re-checked by audit) | Pass | D negative control fails as expected |
| C13 README | read | Pass | S2 overclaim fixed |

**Overall:** 12/13 pass as written; C11 met in intent.

### C11 restated
Two independent 4000-run estimates of a 10–50% rate differ with SD ~0.7–1.1 pts; across 81 cells the expected max |Δ| from noise alone is ~2–2.5. Unchanged `master` reseeded (+100000) vs baseline: max 2.6, mean 0.6, 8 rows > 1. Every `run_end` draw is guarded and occurs after play; reads are inert at standing 0 in ef-sim (fresh `KitBridge` per run), so the change only shifts each row's stream. Criterion as closed: **max |Δ| over rows 1–27 ≤ reseed control's max (2.6)**.

---

## Audit Conditions (2611130211-night-reputation-audit.md)

| Condition | Closed by |
|-----------|-----------|
| S1 fading gains-only | Patch `41b79be` (`rules.json` chance term; draw count unchanged) |
| S2 README wording | Patch `41b79be` (README § The city hears) |
| C11 recorded met-in-intent | This walkthrough § C11 restated + close re-run |
| (optional) M1/M2/M3 | Patch `41b79be` |

---

## Deviations from Plan

1. **Peddler read placement** — after the `run.peddler_*` resets, not right after `rep_peddler`. Reason: plan anchor would make the cold branch dead. Plan should be read as corrected.
2. **Fading gains-only** (audit S1) — plan C2's literal formula applied fading to both signs; proposal and the code's own comment said losses are never throttled. Fixed in patch.
3. **Peddler regular no longer sets `run.peddler_friendly`** (audit M1) — C6 text said it sets it; doing so armed the 30% friend branch for a second greeting.
4. **README Testing count** "four" → "five" rows.

---

## Issues Encountered

- **C11 gate unattainable** — Medium process issue, Low product impact. Resolved by restatement against a reseed control.
- **V4 grep over-count** — `memory\.rep_[a-z_]+` matched a prose `memory.rep_gain_<faction>` in a comment; six real names as planned.

---

## Key Insights

**Rationale promoted:** README § The city hears (mapping, settle rule, fading gains-only, reads, memory names, neutral at 0) and § Testing (row 28, scratch checks).

### Lessons Learned
1. **Balance gates need a noise model** — a fixed ±1 pt bound between two independent 4000-run sims is below the sim's resolution. Use a reseed control or √(2p(1−p)/n)-derived tolerance.
2. **Anchor edits after resets** — inserting before a reset list silently kills the branch; anchor reads to the last write of the flags they set.
3. **Spec formulas vs stated intent** — a literal formula (C2) can contradict the design rule it serves (losses never throttled); audits should cross-check formulas against the proposal's intent.

### Gotchas
- ef-sim bridge `game` is global and reputation copy is per run → reputation reads can only be exercised on scratch copies, never in committed rows.
- `game.day` reads 0 in sim → `rep_week` never rolls there.

---

## Recommendations

### Immediate Follow-ups
- [ ] Human to confirm or revise plan assumptions A1–A11 (still unconfirmed: losses exist, caps, hear-chance numbers, silent unheard nights, no locking, ships always-on, loud-night threshold, KO nights settle, mercy → lower level, proposal still Draft).
- [ ] Proposal `2611122348-night-reputation-proposal.md` is untracked in the base checkout and still `Draft`; human to decide whether to commit/accept/close it (stage 3 remains open in it).

### Future Considerations
- Stage 3 reads (stranger "I know you", forecast line) reusing `run.area_no`, turf flags, `memory.rep_*`.
- Framework feature request: sim-side expectation on reputation deltas so loss paths can be checked.
- In-game check of the game's own reputation scaling (difficulty rates, BM loss ×2, perks) — untestable here.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611130143-night-reputation-plan.md | Complete; Completed/Walkthrough/Log header; → closed |
| 2611130143-night-reputation-log.md | Complete; → closed |
| 2611130211-night-reputation-audit.md | Conditions ticked; → closed |
| 2611130250-night-reputation-audit-fixes-patch.md | Born closed; unchanged |
| 2611122348-night-reputation-proposal.md | Not touched (untracked in base checkout, outside this branch); still Draft |

---

## Appendix

### Commits squashed
```
008ba37 projex: step 1 - flags the reputation settlement reads
1fb00dd projex: step 2 - settle the night into factions at run_end
3b879cd projex: step 3 - peddler, patrol and talk-down read standing
13afb5b projex: step 4 - reputation text in English and Chinese
f9b4dc5 projex: step 5 - sim row for reputation memory and README
910ab58 projex: complete night-reputation
41b79be fix(reputation): fade gains only, drop double peddler greeting
8b9858e projex(patch): add patch doc - night-reputation-audit-fixes
```
