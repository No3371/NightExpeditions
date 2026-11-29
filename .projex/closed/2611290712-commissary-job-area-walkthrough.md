# Walkthrough: commissary-job-area

> **Execution Date:** 2026-11-29
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; close-projex subagent)
> **Source Plan:** 2611290712-commissary-job-area-plan.md
> **Log:** 2611290712-commissary-job-area-log.md
> **Audit:** 2611291004-commissary-job-area-audit.md (Verified, Accept with Conditions; conditions met in round 2)
> **Parent:** 2611291004-commissary-job-area-audit.md
> **Duration:** ~1h20m (round 1 09:00–09:47; round 2 10:02–10:19)
> **Result:** Success
> **Base:** NE `master` `23ff5e5` | EF `main` `d5b5bb2` (ef-sim build) | Zoh `master` `ecd5664`

---

## Summary

The vanilla food thief (`foodThief`) now sometimes offers a Commissary job at the goodbye or dismiss after a deal (about one deal visit in four: 30% moment × 5/6). On accept they name a night 1–3 days out ("Tomorrow night" or a weekday). On that night only, the new NE area `ne_commissary` ("The Commissary stores") is on the map. It has 5 rooms (2 stockroom, 3 shop floor) and is mostly searching. Shelf loot is Commissary stock plus a rare `food_stamp`, and all of it is stolen 25. Guards walk the shop-floor rooms. Being seen costs -0.5 security and **-2.5** lower level. Every gate passes against `master` `23ff5e5`: 71/71 existing rows and digests identical, `matched.py` +3.56 pp PASS, and the lint set equals base's (31).

---

## Objectives Completion

| Objective (plan Success Criteria) | Status | Notes |
|---|---|---|
| Thief-only invite after a deal, Accept / Decline | Complete | `@commissary_invite` gated on `/ps.customer` == `"foodThief"`; in-game proof is J1 (user) |
| Accept → one when-line; area on that night only | Complete | `when` = booked day == `game.day` (or the debug flag); row 73 `expect.shown 1` ✓; in-game J2 |
| Decline → `ne_commissary_declined`, 4-day cooldown; no invite while booked | Complete | `today + 4` ask-from; `commissary_day >= today` exits; in-game J5 |
| 5 rooms, shelf-only search loot, guard-only drops, all stolen 25 | Complete | loot case (`loot: 5 case(s), 0 failed`) |
| Seen → security -0.5, lower_level -2.5, once each with night-log lines | Complete | Cost raised from -1.5 by orchestrator decision (see Deviations); in-game J4 |
| en/ja/zh aligned, placeholders identical, `rumour_keys.py` 0 | Complete | 1208 lines each; Commissary keys from line 1168 |
| ef-sim 4000 all checks; base rows/digests identical; `matched.py` PASS at base's figure; no new lint | Complete | 71/71, 71/71, +3.56 pp (base alone +3.56), 31 = 31 |
| Release + SelfTests builds; `zoh_members.py` | Complete | 0 warnings / 0 errors both; 15 lookups, problems 0 |
| Booking switch via `debug_memory` only, no hand-built writer | Complete | `ne_commissary_test` flag (option 3); no `SetModDataInt` / `memory:` in `src` |
| Rebased onto NE `master`, concurrent work intact | Complete | Rebased twice (`3cb4594`, then `23ff5e5`); conflicts resolved theirs first |

---

## Execution Detail

> Derived from `git log/diff master..projex/2611290712-commissary-job-area` and the execution log. Line ranges are new-side lines at tip `22b4a4f`.

### Step 1: Area, rooms, encounters (`areas.json`)

**Planned:** rooms `commissary_stock` / `commissary_floor`; encounters `commissary_guard(s)`; area `ne_commissary` first in `areas`. A guarded `run_start` clear, and a `run_end` that books the rep cost when seen.
**Actual:** As planned. Rooms L5–13, encounters L94–98 (after master's weighted plated block, under their own comment), area L282–312. Round 2 added: lower-level value -2.5 (L310), corrected rep-scale figures in the area comment, and "Past the template it differs in these ways" with the test flag as a fourth bullet.
**Deviation:** -2.5 instead of -1.5 (orchestrator). Encounter placement follows the rebase.
**Verification:** lint resolves every id. The `area_no` sweep found no `<= 3` keying.

### Step 2: Event, enemy, loot (`events.json`, `enemies.json`, `loot.json`)

**Planned:** `commissary_watch` (hide / bolt), `ne_enemy_commissary_guard`, `ne_commissary_shelf` + `ne_drop_commissary_guard`, all `with { "stolen": 25 }`.
**Actual:** events L141–156, enemies L3–16, loot L3–11. Round 2: the `commissary_watch` comment now lists bribe / smokes / sneak / fight (`talk_down` needs `#enforcer`).
**Deviation:** None beyond the Minor comment fix.
**Verification:** loot case passes `must_roll` on 8 ids `with stolen=25`.

### Step 3: Shared rules (`rules.json`, `kit.json`), digest-neutral

**Planned:** `find_loot` branches to the shelf on `run.commissary`. `search` gates off the body find and adds a Commissary blunder (alarm 3, no fight).
**Actual:** rules.json L131–134, L144; kit.json L134–135, L144–151. Master's `plating` / `ne_sim_foe` resets merged cleanly beside them.
**Deviation:** None.
**Verification:** a 40-run neutrality check first, then 4000-run neutrality: 71/71 rows and digests.

### Step 4: Text (en / ja / zh)

**Planned:** 41 keys in all three CSVs, native ja/zh, game terms.
**Actual:** Lines 1168–1208 in each CSV. Terms checked against the game's own string tables (売店 / 配给站, フードスタンプ / 食品券, ニュートリフルーツ / 营养果, weekdays). en wraps only the two texts that have quote marks of their own. Round 2: ja `ne_commissary_intro` ends 「ここには誰も来なかった。いいですね」.
**Deviation:** CSV quoting was narrowed. Standard `QUOTE_MINIMAL` drew 21 new lint warnings because the game splits at the first comma.
**Verification:** V4 aligned, V5 `rumour_keys.py` exit 0, V1 no new lint.

### Step 5: The invite (`ZohFramework/main.zoh`)

**Planned:** `/call ?, "commissary_invite"` at the head of `@smalltalk_done` / `@smalltalk_dismiss`, plus the `@commissary_invite` / `@commissary_declined` labels. The shape follows Zoh fixture `f114_customer_offer.zoh` with a lower-level gate `< 0` and a `/ef.remember` probe.
**Actual:** L27 (header pointer), L45–46 ("three rumour bodies"), L56–57, L66–67 (calls), L74–127 (labels). No new `required_verbs`.
**Deviation:** None. V6's literal `;$` grep needs the LF blob (`HEAD`), because the checkout is CRLF.
**Verification:** V5 0 mismatches. V6 gives 2 / 2 against the committed blob.

### Step 6: Self-test C# and booking switch (`src/ZohStory.cs`, `src/SelfTest.cs`, `main.json`)

**Planned:** a 3-arg `TalkPump` invoke with `null`, `ef.remember` in check 28's verbs, a "send the food thief tomorrow" button, and a booking switch through EF `debug_memory` if it has landed.
**Actual:** ZohStory.cs L116–120 (with a rationale comment on the rejected `"foodThief"`). SelfTest.cs L12–13, L25, L33, L80–102: `SendThief()` calls `PlayerStore.Instance.QueueFuturClient("foodThief", 1)`. Round 2: it skips with a log line when `futurStoreClientIdQueue` already holds `"foodThief"`. main.json L12–14 and L16–17: `debug_memory` `ne_commissary_test` = `{ value 1, label "put the Commissary job on the night map" }`. The area ORs the flag into `when` and clears it in `run_start`.
**Deviation:** Option 3 (constants-only `debug_memory`) means the flag shows the job on the night it is pressed for, rather than booking "tomorrow". There was a mid-execution rebase onto `3cb4594` to sit beside `ne_sim_branch`.
**Verification:** V7 builds 0/0, V8 problems 0, V10 no hand-built writer.

### Step 7: Sims (`sim.json`)

**Planned:** a `lifter` bot, a careful row, a push-all-5 row, a booking row with `expect.shown 1`, tally `commissary_spotted`, `expect.offered` hide / bolt, and the loot case.
**Actual:** lifter bot L381–389. Tally, offered and loot edits at L524–533. Rows appended at L550–551 after master's plated rows: indices **71–73** (seeds 3001–3003).
**Deviation:** The `lifter` rationale comment was moved to `docs/testing.md`, because `matched.py` reads `sim.json` with plain `json.load` (`JSONDecodeError … line 348`). The rows were renumbered 65–67 → 71–73 after the round 2 rebase.
**Verification:** V2 all checks passed. Rows 71–73 present. `commissary_spotted` is 0.21 / 0.44 / 0.23.

### Step 8: Docs, README, manifest

**Planned:** new `docs/commissary.md`, plus rows or sections in `docs/README.md`, `README.md`, `reputation.md`, `balance.md`, `testing.md`, `self-tests.md`, `rumours.md`, and the `manifest.xml` description.
**Actual:** All of these were written. Round 2 fixes:
- -2.5 in the commissary / reputation / balance tables, and "six acts of mercy" → ten.
- The standoff sentence: sneaking past is always offered; a bribe needs 60 / 120 credits.
- `self-tests.md`: "A second press while the thief is still queued only says so."
- Rows renumbered 71–73 and neutrality 71/71.
- The balance numbers retaken.

**Deviation:** `commissary.md` says the rooms run stock, stock, floor, floor, floor (layout is sequential), not "random order". The README sentence is its own paragraph.
**Verification:** V9: every file ≥ 1 (`manifest.xml` only with `-i`; the plan's text has a capital C only).

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611290712-commissary-job-area` (25 files, +747 / -26).

### Files Created
| File | Purpose | Lines | In Plan? |
|---|---|---|---|
| `docs/commissary.md` | Player/modder page: offer, date, rooms, guards, loot, rep, save keys, testing | 128 | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|---|---|---|---|
| `ExpeditionFramework/areas.json` | rooms, encounters, `ne_commissary` area | 5–13, 94–98, 282–312 | Yes |
| `ExpeditionFramework/enemies.json` | `ne_enemy_commissary_guard` | 3–16 | Yes |
| `ExpeditionFramework/events.json` | `commissary_watch` | 141–156 | Yes |
| `ExpeditionFramework/kit.json` | `search` body gate + Commissary blunder | 134–135, 144–151 | Yes |
| `ExpeditionFramework/loot.json` | shelf + guard-drop tables, stolen 25 | 3–11 | Yes |
| `ExpeditionFramework/main.json` | `debug_memory` `ne_commissary_test` | 12–14, 16–17 | Yes (conditional) |
| `ExpeditionFramework/rules.json` | `find_loot` Commissary branch | 131–134, 144 | Yes |
| `Localization/en.csv` / `ja.csv` / `zh.csv` | 41 keys each | 1168–1208 | Yes |
| `ZohFramework/main.zoh` | invite calls + labels | 27, 45–46, 56–57, 66–67, 74–127 | Yes |
| `src/SelfTest.cs` | `ef.remember` verb, thief button with queue guard | 12–13, 25, 33, 80–102 | Yes |
| `src/ZohStory.cs` | 3-arg `TalkPump` invoke | 116–120 | Yes |
| `sim.json` | `lifter` bot, tally/offered/loot, rows 71–73 | 381–389, 524–533, 550–551 | Yes |
| `README.md` | sentence + docs-table row | 11–12, 90 | Yes |
| `docs/README.md` | docs-table row | 21 | Yes |
| `docs/balance.md` | `## The Commissary job` | 141–166 | Yes |
| `docs/reputation.md` | two rows + booked-outright sentence | 22–27 | Yes |
| `docs/rumours.md` | food-thief paragraph | 27–30 | Yes |
| `docs/self-tests.md` | check 28 verbs, thief button, no-customer clause | 14, 23–27, 40–42, 46 | Yes |
| `docs/testing.md` | rows 71–73, `lifter` bullet, tally, loot case, `debug_memory` tool | 13–14, 38, 55, 65–70, 82, 90–93, 175–176, 186–190 | Yes |
| `manifest.xml` | description | 7 | Yes |
| `.projex/…-plan.md` / `…-log.md` | status, revision log / execution log | — | Lifecycle |

### Files Deleted
None.

### Planned But Not Changed
| File | Planned Change | Why Not Done |
|---|---|---|
| Follow-up memo for `debug_memory` | Only if `debug_memory` had not landed | It landed (EF `d5b5bb2`, NE `3cb4594`), so it was not needed |

---

## Success Criteria Verification

Final gates were run in round 2 at 10:18. The base was `master` `23ff5e5`, and one ef-sim build from EF `main` `d5b5bb2` served both sides. The orchestrator spot-checked the outputs, and this close re-read them.

| Criterion | Method | Result | Evidence |
|---|---|---|---|
| Lint, no new warning | V1, sorted WARN diff | Pass | `lint night_expeditions: 0 error(s), 31 warning(s)` on work and base; sets identical |
| 4000-run checks | V2 | Pass | `packing: 6 case(s), 0 failed` / `loot: 5 case(s), 0 failed` / `ef-sim night_expeditions: all checks passed` |
| Neutrality + gate | V3 `matched.py` | Pass | `existing table rows identical: 71/71` / `existing digest lines identical: 71/71` / `gate: matched Foundry KO - Annex KO = +3.56 pp, bar +3.0: PASS` (base alone +3.56) |
| CSV alignment | V4 | Pass | 1208 lines each, keys aligned, `{n}` equal on 41 lines, no bare LF |
| Rumour keys | V5 | Pass | `43 cards + 15 lead-ins …, missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0` |
| Invite wiring | V6 | Pass | 2 / 2 on the LF blob |
| Builds | V7 | Pass | Release and `-p:SelfTests=true`: `0 個警告 / 0 個錯誤` |
| Zoh members | V8 | Pass | `15 lookups … 69 types read, problems: 0` |
| Docs present | V9 | Pass | every file ≥ 1 (`-i` for manifest) |
| No hand-built writer; one switch | V10 | Pass | no `SetModDataInt` / `memory:` in `src`; one `ne_commissary_test` entry |
| Rebased, concurrent work kept | log round 2 | Pass | master's plated rows 65–70, weighted encounters, balance / testing sections kept, theirs first |
| In-game J1–J6 | user | Pending | Agents don't launch the game; these are follow-ups for the user |

**Overall:** 11/11 deterministic criteria pass. J1–J6 are left to the user.

### Balance (rows 71–73, round 2)

| Row | Cleared | KO | Extracted | Fights | Items | Credits (drops) | Spotted | Security / run | Lower / run |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| lifter (71) | 0.0% | 0.1% | 100.0% | 0.10 | 5.79 | 1.32 | 0.21 | -0.11 | -0.53 |
| greedy (72) | 99.2% | 0.6% | 99.4% | 0.75 | 9.83 | 15.22 | 0.44 | -0.22 | -1.10 |
| lifter booking (73) | 0.0% | 0.1% | 100.0% | 0.11 | 5.77 | 1.50 | 0.23 | -0.12 | -0.58 |

Food is worth about 18.5 credits per find, so a careful night makes about 107 credits and a pushing night about 182, plus drops. Stamps come at about 0.16 / 0.27 a night.

---

## Deviations from Plan

### 1. Lower-level cost raised to -2.5 (orchestrator decision)
- **Planned:** -1.5 lower level, -0.5 security.
- **Actual:** -2.5 lower level, with security unchanged at -0.5.
- **Reason:** Audit Significant 2. Vanilla's one-off reputation changes are -1 to -5 (a client report is -8, rising to -20), so -1.5 sat at the low end of "fair". The orchestrator chose -2.5. The game's perk thresholds are 20 points apart, so one step is about 8 seen jobs at lower level and 40 at security. -2.5 equals about 1500 credits of lower-level trade, because the game counts that trade at 0.66.
- **Impact:** The lower-level cost per run is now -0.53 / -1.10 / -0.58. Play numbers are unchanged.
- **Recommendation:** The plan Summary, Success Criteria, J4 and Revision Log are updated. Steps keep their plan-time text.

### 2. `lifter` rationale moved to `docs/testing.md`
- **Reason:** `matched.py` uses plain `json.load`, and the plan forbids editing it. **Impact:** none on the sims (ef-sim strips comments).

### 3. en CSV quoting narrowed
- **Reason:** the game splits at the first comma, and standard quoting drew 21 new lint warnings. **Impact:** none on the text.

### 4. `debug_memory` option 3 (flag)
- **Reason:** `debug_memory` takes constants only. **Impact:** the debug switch shows the job on the press night, not "tomorrow".

### 5. Two rebases
- **First:** onto `3cb4594`, mid-execution, with no conflicts.
- **Second:** onto `23ff5e5`, which conflicted in `areas.json`, `sim.json`, `docs/balance.md` and `docs/testing.md`. Each was resolved theirs first, and the Commissary rows were renumbered 65–67 → 71–73.

### 6. Audit Minor fixes applied in execution (fix-forward, `22b4a4f`)
- `commissary_watch` comment + plan J3: standoff = bribe / smokes / sneak / fight.
- `SendThief` skips if `"foodThief"` is already in `futurStoreClientIdQueue`; `self-tests.md` reworded.
- `commissary.md` standoff: sneak is always on offer; a bribe needs the price (60 / 120).
- `ne_commissary` comment: "Past the template it differs in these ways" + test-flag bullet.
- ja `ne_commissary_intro` → 「ここには誰も来なかった。いいですね」.
- Rep-scale figures corrected (Significant 2).
- The plan's Success Criteria checkboxes are ticked at this close.

---

## Issues Encountered

### 1. `master` moved after the pre-close check
- **Description:** `23ff5e5` (plated enemies) landed at 09:50, five minutes after the 09:45 "nothing to rebase" check. **Severity:** Medium. **Resolution:** Round 2 rebased and re-verified everything. **Prevention:** re-check `master` right before the close script runs. This close did that check.

### 2. ef-sim built with `-o` cannot find the framework
- **Resolution:** used the EF checkout's own `bin/Release/net8.0/ef-sim.dll` for both sides. **Severity:** Low.

### 3. Game ja/zh strings only in LZ4 UnityFS bundles
- **Resolution:** wrote a small pure-Python reader in scratch. **Severity:** Low.

### 4. `close-precheck` fails from a worktree (known tooling issue)
- **Resolution:** checked by hand: worktree status, base status, the `master` SHA, and stray `closed/closed/` docs (none). The finalizer runs its own gates.

---

## Key Insights

**Rationale promoted:** `docs/commissary.md` (the offer, date, standoffs, rep reasoning), `docs/testing.md` (`lifter` bullet), `docs/reputation.md`, `docs/balance.md`.

### Lessons Learned
1. **Re-check base right before finalizing.** With concurrent agents on the same repo, a "nothing to rebase" result has a short shelf life.
2. **Tie row indices to the rebased base, not the plan.** Doc references like `runs[65]` go stale silently when another branch adds rows first.

### Pattern Discoveries
1. **Customer-booked dated area.** A Zoh choice calls `/ef.remember "<key>", day`, and the area `when` checks `memory.<key> == game.day`. A guarded `run_start` clear ends the booking. This is reusable for any "come back on day X" invite.
2. **Probe-before-speak.** Calling `/ef.remember … 0` before offering means an old EF never shows an offer it cannot keep.

### Gotchas / Pitfalls
1. `matched.py` cannot read `//` comments in `sim.json`, though ef-sim can.
2. CRLF checkouts break `$`-anchored `git grep`. Grep the committed blob instead.
3. NE en CSV texts with commas must stay unquoted, because the game splits at the first comma.
4. `QueueFuturClient` appends without a dedupe. The dedupe the plan cited is in `HoldBackPopCultureClient`.

---

## Recommendations

### Immediate Follow-ups (user)
- [ ] In-game J1–J6 (plan § Judgment Checks): invite only for the thief, date and map, the run (stolen heat 25, stamp redeems +40), rep -0.5 / -2.5, decline / one open job, ja/zh reading.
- [ ] **Open question:** confirm "Commissary tickets" = `food_stamp`. This is pending the user's answer via the coordinator. The game supports it, because stamps redeem into "Commissary Tokens".

### Future Considerations (low edge cases from the audit, left open)
- A job booked while maimed (all night areas hidden) lapses with no word. This could be one doc line.
- If the booking `/ef.remember` fails after `/write`, the thief names a night that never shows. This is improbable, since the probe just succeeded.
- Stamps can be found before the game has introduced stamps (`isStampIntroduced`). That behaviour is the game's own.
- Let `matched.py` strip `//` comments the way ef-sim does.

### Plan Improvements
- Write V6 / V9 grep literals to be CRLF-safe and case-insensitive.
- Name every index as relative to the base at close from the start.

---

## Related Projex Updates

| Document | Update |
|---|---|
| 2611290712-commissary-job-area-plan.md | `Completed`, `Walkthrough` added; criteria ticked; → closed |
| 2611290712-commissary-job-area-log.md | Status Complete (verified); → closed |
| 2611291004-commissary-job-area-audit.md | Conditions ticked (met in round 2); walkthrough linked; committed and → closed |
| Upstream Zoh / EF walkthroughs (other repos) | None; already closed |

---

## Appendix

### Squashed commits (`master..22b4a4f`)
```
3672e29 projex: step 1 - Commissary job area, rooms and encounters
bd67ffc projex: step 2 - Commissary guard walk-past, guard and stolen loot
8496dd1 projex: step 3 - Commissary branches in find_loot and search
fb0bc1a projex: step 4 - Commissary job text in en, ja and zh
d452aa1 projex: step 5 - the food thief offers the Commissary job
9f83ced projex: step 6 - self-test verbs, customer argument, thief button
6eea61f projex: step 6 - Commissary booking switch through debug_memory
377298e projex: step 7 - Commissary sim rows, lifter bot, loot case and tally
8321eca projex: step 8 - Commissary job docs, README and manifest
7a8bc32 projex: complete commissary-job-area
a69907e projex: log round 2 rebase, audit fixes and re-verification
22b4a4f fix(commissary): -2.5 lower level when seen, rep scale, wording
```
