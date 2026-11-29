# Audit: commissary-job-area execution

> **Status:** Complete
> **Author:** Claude Opus 5.5 (audit-projex subagent)
> **Parent:** 2611290712-commissary-job-area-log.md
> **Related Projex:** 2611290712-commissary-job-area-plan.md | 2611290712-commissary-job-area-log.md | 2611290712-smalltalk-customer-verb-walkthrough.md (Zoh, upstream) | 2611290712-story-memory-verb-and-food-stamps-walkthrough.md (EF, upstream)
> **Audit Date:** 2026-11-29 | **Work Period:** 2026-11-29 09:00–09:47 (log; commit times 09:26–09:46 after the mid-execution rebase)
> **Subject:** branch `projex/2611290712-commissary-job-area` (`3c22afa`..`86c98bc`) vs base `master` `3cb4594`; Zoh `master` `ecd5664`, EF `main` `d5b5bb2`

---

## Audit Summary

**Claim:** The vanilla food thief (`foodThief`) sometimes offers a Commissary job after a deal; on accept it names a night 1–3 days out ("tomorrow" or a weekday); that night only, area `ne_commissary` (5 rooms: 2 stock + 3 shop floor) is on the map; shelf loot is Commissary food plus a rare `food_stamp`, all stolen 25; guards walk rooms 3–5; being seen costs -0.5 security and -1.5 lower level. Text in en/ja/zh. Sims, docs, debug switch via EF `debug_memory`. All gates pass, existing digests unchanged.

**Verdict:** Verified (against base `3cb4594`) — not yet closable: NE `master` moved to `23ff5e5` after the executor's pre-close check, and the branch now conflicts with it.

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:**
1. NE `master` gained `23ff5e5` (melee-weak plated regulars, 09:50) after the 09:45 "nothing to rebase" check. `git merge-tree` shows conflicts in `ExpeditionFramework/areas.json`, `sim.json`, `docs/balance.md`, `docs/testing.md`. Master has 71 sim rows, so the Commissary rows become 71–73 and every "65–67" / `runs[65]` / "65/65" in the docs goes stale. Plan criterion "Rebased onto NE `master` before close" is unmet.
2. The rep justification cites two wrong game-scale figures (comment on `ne_commissary` and `docs/balance.md`): "a tier of 10 takes about 7 spotted jobs" (the game's perk thresholds are 20 apart, so about 13) and "about 600 credits of lower-level trade" (the game multiplies lower-level trade rep by 0.66, so about 900). The brief asked for exactly this justification.
3. Small accuracy slips in a comment and two docs: the watch event's comment lists "talk down" (never offered vs these guards); `docs/self-tests.md` says a thief already queued is not queued twice (the game's `QueueFuturClient` appends unconditionally); `docs/commissary.md` says a bribe is "always on the table" (it needs the credits).

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| Customer is the Commissary thief | decompile `StoreClientList.CreateFoodThief` (`identifier = "foodThief"`, `dialog_food_thief_1/2`); game string tables read from the executor's dumps | ✓ | `dialog_food_thief_1` = "Hey, We just hit the Commissary last night." (ja 「昨日の夜に、売店に侵入したんです。」, zh 「嘿，我们昨晚刚抢了配给站。」). `thiefGenericFoodSeller` is a different supplier ("Hey, I got some goodies to sell.") — correctly not used |
| Invite only for that thief, after a deal | `main.zoh` `@commissary_invite` (`/ps.customer` == `"foodThief"`), called first in `@smalltalk_done` / `@smalltalk_dismiss` only; header `done_after_deal`/`dismiss_after_deal` 30 | ✓ | Shape identical to Zoh fixture `f114_customer_offer.zoh` (gate `< 0` instead of `< 5`, plus the two `/ef.remember` calls) |
| ~25% per deal visit | Zoh `small-talk.md` § The rolls: one roll per moment, a visit ends via goodbye or Dismiss, at most one talk/day; story `/rand 1, 7` → 6 exits (1 in 6) | ✓ | 30% × 5/6 = 25% before gates; other stories on the same moment can only lower it |
| One open job; decline 4-day cooldown; lower ≥ 0 | `*commissary_day >= *today` exit; `@commissary_declined` writes `today + 4`, gate `today < ask_from`; `/ps.rep "lower"` < 0 exit | ✓ | Booked night itself blocks a new offer (no overwrite of tonight's job). Story vars and EF memory are both per-mod save data (`GameHost` → `ModHelper.SetModData(ConsumerId…)`; EF `zoh.md` "saved with the day"), so a reload cannot desync them |
| Date 1–3 days, "tomorrow"/weekday | `/rand 1, 4` (max exclusive, as the existing `/rand 1, 6` → 5 lead-ins shows); `when_day_<day % 7>`; game `AfterhourWeekday` enum Sunday=0 used as `(AfterhourWeekday)(dayCounter % 7)` | ✓ | Weekday mapping verified against the game, not only EF's `IntelQueue.Weekday` |
| That night only; lapses | area `when` `(memory.commissary_day > 0 && memory.commissary_day == game.day) \|\| memory.ne_commissary_test`; row 67 `expect.shown 1` over 4000 nights | ✓ | Row 67 also proves the guarded `run_start` clear does not wipe a later booking (an unconditional clear failed it in the plan's probe) |
| A run started that night ends the booking | `run_start`: clear `commissary_day` only when `== game.day`; `ne_commissary_test` → 0 | ⚠ | Logic correct by reading; ef-sim cannot observe the clear's own effect (the area off the map after the run, same night). In-game J2 only |
| 5 rooms, mostly search | `layout`: `commissary_stock` ×2 then `commissary_floor` ×3 (sequential); each `run.searches` 2; no boss, `intel_max 0`, no `branch` var (so no side passage: `val.branch_open` needs `run.branch`) | ✓ | |
| Guards in later rooms | `commissary_floor` only: alarm ≥ 6 → seen + standoff; else `25 + 20 × (depth − 3) + 5 × alarm` → `commissary_watch` | ✓ | Stock rooms can still bring a guard via a failed `head_home` (caught) — counts as seen, consistent with docs |
| All loot stolen | `ne_commissary_shelf` / `ne_drop_commissary_guard`, every entry `with { stolen: 25 }`; `find_loot` branches to the shelf on `run.commissary`; body find gated off; drops via `drops_of self`; loot case `must_roll` 8 ids `with stolen=25` passed | ✓ | Swept every `give_loot` / `find_loot` / `give_item` / `branch_offer` site: none reachable in the Commissary gives an unmarked item. Credits (guard `drop_credits`) are not items |
| "Commissary tickets" = `food_stamp` | game: stamps redeem into "Commissary Tokens" (`mech_commissary_token`, `commissaryData.redeemedCredit`); no ticket item exists for the Commissary | ✓ | Supports the coordinator's reading |
| Seen → -0.5 security, -1.5 lower, once each | area `run_end`: `run.commissary_spotted = fights > 0 \|\| caught \|\| commissary_seen`, two `reputation` effects with night-log lines; EF `game.md` § The reputation effect (literal `value` ≤ 2 decimals, through `ModReputation`) | ✓ | Shared `rep_book` still runs (mercy, robbing, bribes → black market) |
| Rep numbers justified vs game scale | comment on `ne_commissary`; `docs/balance.md` | ⚠ | Numbers sound; two cited figures wrong (see Findings) |
| en/ja/zh, aligned, same placeholders | own script over all 1182 lines | ✓ | 41 new lines key-aligned, `{n}` sets equal; ja/zh new lines have no ASCII comma/quote. Two placeholder mismatches exist at lines 371 / 614 — pre-existing on base |
| Gates | rerun by this audit (below) | ✓ | Byte-identical to the executor's `run.txt` / `run2.txt` |
| Booking switch via `debug_memory`, no hand-built writer | `main.json` `ne_commissary_test` (constants-only shape, EF `packs.md` § Debug panel); `git grep "SetModDataInt\|memory:" -- src` none | ✓ | Option 3 of the plan, as the coordinator allowed |
| Rebased onto master before close | `master` = `23ff5e5` ≠ branch base `3cb4594` | ✗ | See Top Issue 1 |

---

## Objective Verification

### The invite (Zoh story)

**Evidence:** `ZohFramework/main.zoh`; Zoh `docs/small-talk.md`, `docs/stories.md`, `docs/verbs.md`, `tests/Harness/Fixtures/f114_customer_offer.zoh`; EF `docs/zoh.md`; decompile.

**Findings:**
- Actual: gates in order customer → booked → refused → lower < 0 → 1-in-6 → `/ef.remember` probe; `/choose` yes/no; yes books `today + 1..3`, writes the story copy and EF memory, says the when-line.
- Edge cases checked: one open invite (booked night ≥ today blocks, including the night itself); decline (asks again on day `+4`); lapse (EF memory left at a past day is harmless and is zeroed by the next probe); day rollover (`ps.today` and `game.day` both read `StoreStation.Instance.dayCounter`; the night's map reads the same day); stale frameworks (missing `ps.customer` / `ef.remember` lines are skipped with a warning; the label exits `false`, no offer).
- Missing: nothing in scope. Residual: `/ef.remember`'s booking call result is not checked after `/write` (the probe just succeeded, so a failure is improbable; the thief would name a night the map never shows). A booking made while `game.maimed` lapses silently (the story cannot read that).
- Quality: High

**Verification:** ✓ Verified

### The area, rules, loot

**Evidence:** `areas.json`, `events.json`, `enemies.json`, `loot.json`, `rules.json`, `kit.json`, `main.json`; EF `docs/areas.md` § On the map.

**Findings:**
- Actual: as planned; shared edits branch only on `run.commissary` (unset elsewhere). `val.sneak_dc` = `10 + alarm/2 + …`, so the hide info's "a quiet night makes it easier" is true. `val.home_dc` = `4 + alarm/2 + heavy_bag` makes `commissary_bolt` an easy (~80%) clean exit — a design choice, documented.
- Standoff for guards: `ambush`, `sneak`, `bribe` (needs `run.credits >= val.bribe`, 60/120), `smokes` (all human), `bait` (≥ 2 humans). `talk_down` needs `game.rep.security >= 50 && all_enemies(target.#enforcer)`: never for these guards.
- Quality: High

**Verification:** ✓ Verified

### Text

**Evidence:** `Localization/{en,ja,zh}.csv` lines 1142–1182; game tables (executor's dumps in scratch, decoded by table id).

**Findings:**
- en: terse, grounded; guards are "tired night staff" ("He looks more tired than angry"); thief is a type ("The thief"). Matches NE voice.
- ja: the thief keeps the game thief's です/ます register; terms match the game (売店, フードスタンプ, ニュートリフルーツ, 日曜日…); faction names follow NE (下層区画, 保安局). Reads natively. Nit: 「私たちはここに来なかった」 is close to word-for-word; 「ここには誰も来なかった。いいですね」 would read more naturally.
- zh: natural, idiomatic (「干不干？」「算我一个。」「随你。这活儿可不会一直等你。」); terms match the game (配给站, 营养果, 星期日…); factions follow NE (下层区, 安保部门).
- Placeholders identical; en quoting follows NE's own precedent (`ne_annex_branch_take`, `ne_event_stranger_known_*`).

**Verification:** ✓ Verified

### Sims, balance, docs

**Evidence:** `sim.json`; this audit's runs; `docs/*`.

**Findings:**
- Rows 65–67 present; balance table equals the run (lifter 0.0/0.1/100.0, fights 0.10, items 5.79, credits 1.32, spotted 0.21; greedy 99.2/0.6/99.4, 0.75, 9.83, 15.22, 0.44). Per-run rep = spotted × cost ✓.
- Docs accurate except the items in Findings; `docs/commissary.md` correctly says the rooms run in sequence (fixing the plan's "random order").

**Verification:** ✓ Verified (against `3cb4594`); ⚠ indices and neutrality claim must be retaken after the rebase

---

## Code/Implementation Inspection

### `src/ZohStory.cs`, `src/SelfTest.cs`

**Claimed:** 3-argument `TalkPump` invoke with `null`; `ef.remember` in check 28's verb list; SELFTEST button that queues the thief.
**Actual:** as claimed — Quality: High. `PlayerStore.QueueFuturClient(string, int)` exists (decompile); EF registers `ef.rumour`, `ef.tell`, `ef.remember` in that order (`StoryProvider.cs`), matching `Verbs`.

**Issues Found:**
- `SendThief` has no duplicate guard, and the docs claim one exists — Severity: Low (see Findings).

**Undocumented:** none.

**Metrics:**
- Readability/Maintainability: High
- Test Coverage: n/a (in-game self-test unchanged in kind; offer tested by hand by design)
- Technical Debt: Low

---

## Testing Validation

**Rerun by this audit** (one ef-sim build: EF `main` `d5b5bb2`, `tools/EfSim/bin/Release/net8.0/ef-sim.dll`, rebuilt, up to date; base = `git archive 3cb4594` in scratch):

| Gate | Result |
|---|---|
| `ef-sim run <work> --runs 4000 --digest --tally` | exit 0; `packing: 6 case(s), 0 failed`; `loot: 5 case(s), 0 failed`; `ef-sim night_expeditions: all checks passed`; 68 rows, 68 digests |
| Same on base | exit 0; all checks passed; 65 rows, 65 digests |
| Existing digests | first 65 `digest runs[…]` lines identical to base (`diff` empty) |
| `tools/matched.py` (work) | exit 0; `existing table rows identical: 65/65`; `existing digest lines identical: 65/65`; `gate: matched Foundry KO - Annex KO = +3.88 pp, bar +3.0: PASS` (base against itself: same) |
| Run-time WARN | work 47, base 48; only difference: base's `bots.greedy[20] never picked an option` now fires. None new |
| `ef-sim lint` | work and base `0 error(s), 31 warning(s)`, exit 0; sorted warning sets identical |
| `python tools/rumour_keys.py` | exit 0; `43 cards + 15 lead-ins …, missing: 0, never said: 0, story mismatches: 0, placeholder mismatches: 0` |
| `python tools/zoh_members.py <ZohFramework>` (`ecd5664`) | exit 0; `15 lookups … 69 types read, problems: 0` |
| Release build | exit 0, 0 warnings, 0 errors (`InstallDir` in scratch) |
| `-p:SelfTests=true` build | exit 0, 0 warnings, 0 errors; dll 54784 B vs 53248 B Release |
| Output identity | this audit's `run.txt` is byte-identical to the executor's `run.txt` and `run2.txt` |
| Hygiene | worktree `bin/`/`obj/` removed after the builds; `git status --short --ignored` empty; game `Mods/NightExpeditions` dll untouched (06:24) |

**Coverage:** Loot ids + stolen mark (loot case); shown-once + guarded clear (row 67); watch choices offered (`expect.offered`); balance (rows 65–66).
**Execution:** All pass? Yes | Flaky tests: none
**Missing:** the run_start clear's own effect (same-night re-show) and the whole invite flow are in-game only (J1, J2, J5) — accepted by the plan.
**Quality Issues:** none. EF `tests/Sim` / lint `--strict` not run: EF unchanged by this plan.

---

## Documentation Audit

**Completeness:** User (README, `commissary.md`) / modder (`testing.md`, `self-tests.md`, `reputation.md`, `balance.md`, `rumours.md`) — Complete
**Accuracy:** Matches implementation? Partial (four small slips below; indices tied to base `3cb4594`) | Examples work? Yes
**Quality:** Clarity/Completeness/Usability — High

---

## Source Hygiene

**Scope:** Diff only (`3cb4594..86c98bc`, excluding `**/.projex/**`)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| — | — | No rule 1–5 violation: no projex ids/labels, no `file:ln`, no changelog, no banners, no unexplained reassurance | — |

**Rule 6 gaps** (non-obvious change, no rationale comment): none found. Every non-obvious choice names its rejected alternative: separate patrol pool (`commissary_floor`), plain clear (`ne_commissary`), fight-only reveal (`commissary_watch`), `enforcer` tag (`ne_enemy_commissary_guard`), shared blunder's `fight_now` (`search`), fixed-number booking (`main.json` `debug_memory`), passing `"foodThief"` (`ZohStory.Talk`), queue vs write (`SelfTest.SendThief`), stale-framework probe (`@commissary_invite`). The `lifter` rationale could not live in `sim.json` (`matched.py` uses plain `json.load`) and is promoted to `docs/testing.md`.

**Rule 6 vacuity:** none.

**Accuracy, not a hygiene rule but in comments:** `ne_commissary` comment ("Three things are needed, and nothing else" — the debug flag is now a fourth; "a tier of 10 … 7 spotted jobs", "about 600 credits of lower-level trade"); `commissary_watch` comment ("talk down"). See Findings.

**Rationale promotion:** no walkthrough yet; rationale is already in shipped docs (`docs/commissary.md`, `docs/testing.md` `lifter` bullet, `docs/reputation.md`, `docs/balance.md`). The close's `**Rationale promoted:**` line can name those.

**Commit composition** (informational — fix forward, never rewrite history): 10 commits; 9 change files outside `.projex/` — `Projex:` trailer 9/9, all `Co-Authored-By` present; ephemeral `projex: step …` subjects allowed; `86c98bc` doc-only, exempt.
**Violations:** None

**Trailer survival on `master`:** 11/30 of recent commits carry a `Projex:` trailer — OK (channel alive; the rest are projex doc commits and pre-convention history).

---

## Gap Analysis

### Promised But Not Delivered
| Promise | Status | Impact |
|---------|--------|--------|
| Rebased onto NE `master` before close, gates re-run | Missing (master moved after the check) | High — blocks close |
| Squash-close (brief) | Pending (orchestrator: "don't close") | — |

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| Rep justification figures wrong vs game scale | Medium | `ne_commissary` comment, `docs/balance.md` |
| "talk down" listed for guard standoffs | Low | `commissary_watch` comment; plan J3 wording |
| "A thief already queued is not queued twice" is false | Low | `docs/self-tests.md` |
| "a bribe … is always on the table" | Low | `docs/commissary.md` § The night |
| "Three things are needed, and nothing else" stale after the flag | Low | `ne_commissary` comment |

### Unhandled Edge Cases
- Booking while maimed (all night areas hidden) — Impact: the job lapses with no word; acceptable, could be one doc line.
- Booking `/ef.remember` failing after `/write` — Impact: thief names a night that never shows; improbable (probe just succeeded).
- Stamps found before the game has introduced stamps (`isStampIntroduced`) — Impact: game behaviour, same class as the plan's stolen-mark risk; J3.

---

## Quality Assessment

### Completeness: High
**Strengths:** every brief item delivered: customer, chance with justification, accept/decline, dated night, lapse, standing gate, decline cooldown, 5 rooms, cheap food + rare stamp, all stolen, later-room guards, seen costs, leave early / flee / fight / bribe, NE area, en/ja/zh, two balance rows + booking row, balance notes, debug switch.
**Gaps:** rebase onto the moved `master`.

### Correctness: High
**Works:** invite gates: Yes | date + weekday: Yes | that-night-only: Yes | stolen loot: Yes | rep booking: Yes | neutrality: Yes | stale-framework safety: Yes
**Bugs:** none functional. Doc/comment slips only.

### Code Quality: High
**Positive:** minimal, gated shared edits; rationale comments name rejected alternatives; probe-before-speak pattern for old frameworks; self-test kept free of save writes with a documented reason.
**Concerns:** `matched.py`'s plain `json.load` forbids comments in `sim.json` (pre-existing).
**Tech Debt:** Low.

### Value Delivered: High
**Intended:** a small, dated, stolen-goods job from a vanilla customer.
**Actual:** that, with natural ja/zh and no movement in the existing balance.
**Impact:** User: Positive

---

## Open Findings

### Undocumented Discoveries
- Changes: none outside the plan.
- Problems: `master` moved at 09:50 (`23ff5e5`), 5 minutes after the log's pre-close check — Evidence: `git log 3cb4594..master`; `git merge-tree --write-tree master projex/2611290712-commissary-job-area` → 4 conflicted files (CSVs auto-merge).
- Workarounds: `lifter` comment moved to docs because `matched.py` cannot read `//` — acceptable.

### Impact Analysis
- Downstream: after the rebase, master's combat/rules/kit changes (plated regulars) may move the Commissary rows' numbers; `docs/balance.md`'s table and every row index must be retaken from the rebased run.
- Future: Enabled: dated, customer-booked areas via `/ef.remember` + `when` — a reusable pattern. Blocked: nothing.
- Risks: a rebase that resolves `sim.json` by order only could silently renumber `runs[65]` references — Likelihood: High unless the docs are updated.

### Improvements
- Could be better: the lower-level cost is at the low end of "fair" (see Findings); a user call.
- Would make excellent: guard `SendThief` against a second queue entry (scan `futurStoreClientIdQueue`), or reword the doc.
- Missed: none material.

---

## Stakeholder Impact

| Stakeholder | Promised | Reality | Impact |
|-------------|----------|---------|--------|
| Player (en) | An occasional, dated thief job | Delivered; voice matches NE | Positive |
| Player (ja/zh) | Native text | Natural, game-matched terms | Positive |
| Existing NE balance | Unchanged | 65/65 rows and digests identical; gate +3.88 PASS | Neutral |
| Concurrent NE work (melee-weak) | Kept intact on rebase | Rebase still owed; 4 conflicts | Pending |

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
- **Rebase owed onto NE `master` `23ff5e5`** — master moved after the executor's check; conflicts in `ExpeditionFramework/areas.json`, `sim.json`, `docs/balance.md`, `docs/testing.md`; master has 71 rows, so the Commissary rows become 71–73. → Rebase from the worktree, keep both sides (theirs then ours in `sim.json` rows and the area/encounter lists). Rebuild ef-sim from EF `main`, rerun every gate against `23ff5e5` (lint set, 4000-run digest comparison over master's 71 rows, `matched.py`, `rumour_keys.py`, `zoh_members.py`, both builds). Renumber "65–67", `runs[65]`/`runs[66]` and "65/65" in `docs/commissary.md`, `docs/testing.md`, `docs/balance.md`, and retake the Commissary balance numbers.
- **Rep justification vs the game's scale has two wrong figures** — `ne_commissary` comment and `docs/balance.md`: "a tier of 10 takes about 7 spotted jobs". The game's perk thresholds (`StoreReputationPerk.perkThreshold`) sit every 20 points from -100 to +100, so one step takes about 13 seen jobs (-1.5 is 7.5% of a step). "About 600 credits of lower-level trade": `StoreReputation.OnItemTraded` multiplies lower-level trade rep by 0.66 before `/400`, so it is about 900. The amounts themselves are defensible. Vanilla's literal one-off changes are -1 to -5 (`ModReputation(-3)`, `(-4)`, `(-5)`); a client report is -8, rising to -20. So -0.5 is "small", and -1.5 is the low end of "fair". → Correct the two figures. Ask the user whether "fair" should be about -2.5 to -3 lower level. The rest of the design does not depend on it.

### Minor (Nice to Fix)
- **`commissary_watch` comment says the standoff offers "talk down"** → it never does vs these guards (`talk_down` needs `#enforcer` and security ≥ 50); say "bribe, smokes, sneak, fight". Plan J3's "bribe / sneak / talk" has the same slip.
- **`docs/self-tests.md`: "A thief already queued is not queued twice."** → false: `PlayerStore.QueueFuturClient` appends unconditionally (the dedupe the plan cited is in `HoldBackPopCultureClient`, the pop-culture hold-back, not this path). Reword, or have `SendThief` skip when `futurStoreClientIdQueue` already holds `"foodThief"`.
- **`docs/commissary.md`: "a bribe or a slip past is always on the table"** → only the slip (`sneak`) is; the bribe needs `run.credits >= val.bribe` (60 for one guard, 120 for two).
- **`ne_commissary` comment: "Three things are needed, and nothing else"** → the debug flag is now a fourth item; reword.
- **ja `ne_commissary_intro`** → 「私たちはここに来なかった」 is close to word for word; consider 「ここには誰も来なかった。いいですね」.
- **Plan Success Criteria checkboxes** are unticked while the plan says `Complete` → tick them at close with evidence.

### Positive
- Customer identification was verified against the game's own strings, and the generic thief seller was rightly excluded.
- The weekday mapping and every ja/zh term were checked against the game itself (a UnityFS/LZ4 reader written for the job).
- The `food_stamp` reading of "Commissary tickets" fits the game: stamps redeem into "Commissary Tokens".
- The probe-before-speak `/ef.remember` means an old EF never shows an offer it cannot keep.
- Every gate reproduced byte-for-byte. The executor's deviations (CRLF grep, CSV quoting, `matched.py` comment) were caught and documented, not papered over.

---

## Recommendations

**Immediate:** rebase onto `23ff5e5`, rerun all gates, renumber and retake docs (Significant 1); fix the two rep figures (Significant 2) and the four Minor text slips in the same fix-forward commit.
**Future:** let `matched.py` strip `//` comments the way ef-sim does, so `sim.json` can carry rationale; ask the user about the lower-level magnitude.
**Process:** re-check `master` immediately before the close script runs, not only at the pre-close step. Here `master` moved five minutes after the check.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:**
- Completeness: High
- Correctness: High
- Quality: High
- Value: High

**Conditions:**
- [x] Rebased onto NE `master` (`23ff5e5` or later), conflicts kept both-sided, all gates rerun against it with one ef-sim build, results logged
- [x] Row indices, `runs[…]` references, "N/N" neutrality and the Commissary balance numbers in `docs/commissary.md`, `docs/testing.md`, `docs/balance.md` retaken from the rebased run
- [x] The two game-scale figures corrected (comment on `ne_commissary`, `docs/balance.md`)

**Close note (2026-11-29):** All three conditions were met in execution round 2: the rebase onto `23ff5e5`, rows 71–73, 71/71 neutrality, +3.56 pp PASS, and the corrected figures. Significant 2 was settled by the orchestrator at -2.5 lower level. All Minor findings were fixed in `22b4a4f`. The low edge cases (booking while maimed, a booking write failing, stamps found before they are introduced) and J1–J6 stay with the user. Walkthrough: 2611290712-commissary-job-area-walkthrough.md.

**Sign-off:** Yes, once the conditions are met. The feature is correct, complete and neutral against `3cb4594`. The open items are the moved base and text accuracy.
