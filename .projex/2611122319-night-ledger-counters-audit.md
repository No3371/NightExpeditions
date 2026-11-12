# Audit: night-ledger counters and read-back lines

> **Status:** Complete
> **Author:** Claude Sonnet 5.5 (audit step, sprint iteration 1)
> **Parent:** 2611122313-night-ledger-counters-patch.md
> **Sprint:** 2611122249-night-ledger-sprint.md — iteration 1
> **Related Projex:** 2611122306-night-ledger-counters-plan.md | 2611122313-night-ledger-counters-patch.md | 2611122249-night-ledger-sprint.md

> **Audit Date:** 2026-11-12 | **Auditor:** Claude Sonnet 5.5
> **Subject:** code commit `e877f1b` (6 files) on `projex/sprint/2611122249-night-ledger`, plan success criteria C1–C7 + iteration objective (sprint Current Position, piece 1)

---

## Audit Summary

**Claim:** Four per-run counters raised by existing choices, read back by boss intro / final-room / night-log lines; 19 keys en+zh; text and counters only.

**Verdict:** Verified mechanically; 3 fixable text findings (player-facing misfires), none blocks the next iteration.

**Assessment:** Completeness: High | Correctness: High | Quality: Medium (copy) | Value: Medium-High

**Top Issues:**
1. Greed lines claim "bag/take" but greed also rises from paid slot pulls, robbing, finishing surrendered foes → wrong text for a gambler.
2. Debts raised by plain peddler barter/purchase → "Your name went into someone's book" for a friendly trade.
3. `ledger_log` even/quiet/greed lines read wrong after a knock-out (kit lost).

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|---|---|---|---|
| C1 each counter written ≥1 site (mercy 5, greed 7, noise 1, debts 7) | `git show e877f1b`; grep `ledger_` | ✓ | mercy: surrender.spare, stranger.give, stranger.food, standoff.feed, standoff.hand_back; greed: surrender.finish, stranger.rob, peddler.rob, pull10/25/50, kit `search`; noise: `effects.alarm`; debts: bribe, standoff.smokes, peddler.food, peddler.smokes, after_counter, claimant (+1 settle in hand_back) |
| C2 all counters read in 3 effects, called ×1/×2/×1 | rules.json `ledger_boss`/`ledger_final`/`ledger_log`; call sites | ✓ | boss: `boss_appears` ×1; final: combat_end boss win, `boss_away.search`; log: kit `run_end` |
| C3 19 keys in en+zh | `grep ne_ledger` both csv | ✓ | 5+7+7 = 19 each; both files 846 lines; CRLF kept |
| C4 lint strict clean | fresh run | ✓ | `0 error(s), 0 warning(s)` |
| C5 sim 4000 all checks passed | fresh run | ✓ | `all checks passed` |
| C6 balance within ±1 | diff `^ne_` rows vs baseline | ✓ | byte-identical (23/23 rows); WARN lines identical to baseline (12/12, pre-existing) |
| C7 no randomness / alarm touch | diff `+` lines | ✓ | only `dice(` hit is the unchanged `find_credits` line re-emitted with a trailing comma; `run.alarm` set line only reformatted into a 2-line effect; sim.json, src untouched |

---

## Objective Verification

### Iteration objective: per-run ledger (mercy | greed | noise | debts) set by player choices and quoted by boss intro, final room, closing night log

**Evidence:** `ExpeditionFramework/{rules,events,combat,kit}.json`, `Localization/{en,zh}.csv`.
**Verification:** ✓ Verified. Counters set by existing choices; three quote sites present; no carried memory / rival / README touched (correctly out of scope).

### Read-back reach (traced in files)

- Boss intro: `boss_appears` has 3 callers: `enter_final` alarm>=8 branch (rules.json), `enter_final` normal branch, `boss_away.wait`. All three fire `ledger_boss` ✓. In the heard branch the order is intro → ledger line → "heard you" line; the noise case is excluded there by `run.alarm < 8` ✓.
- Boss beaten: `combat_end` won branch `run.boss_fight` block calls `ledger_final` after jackpot loot ✓. Boss-away: `boss_away.search` ✓. Boss-away `wait` then win → combat path ✓. Boss fight lost → `retreat`, no final line (correct), still gets log ✓. No double-fire path found.
- Every night end: `run_end` ends with `ledger_log` outside the `cond`, so knocked-out, cleared and returned all reach it; last case unconditional so `night_log` is never empty ✓.
- Never-firing cases: none found. `ledger_boss` has no unconditional case by design (says nothing when empty-ledger).
- Minor ordering: a surrender after boss win (`event: surrender`) can add mercy/greed after `ledger_final` ran; the final line then under-reports, the log line catches it. Acceptable.

---

## Source Hygiene

**Scope:** Diff only (`git show e877f1b`, plus sprint-branch range excluding `.projex/**`)

| Rule | Location (symbol) | Quote | Severity |
|---|---|---|---|
| — | none | rules.json `ledger_*` block comment is present-tense, names the rejected alternative (ledger steering rolls would shift balance) | OK |

**Rule 6 gaps:** `effects.alarm` noise add — `max(0, arg.n)` clamps the `-4` calls so noise never decays; non-obvious, covered only by the block comment's "every point of alarm raised". Low. Kit `search` greed-add of `val.heavy_bag` (greed by searching with a heavy bag) has no comment saying what the counter means there. Low.
**Rule 6 vacuity:** none.
**Rationale promotion:** none needed for code; counter design table lives only in the plan. README section is sprint piece 4, tracked in the nav (acceptable).
**Commit composition:** 1 code commit checked — typed subject `feat(ledger)` ✓ | type matches diff ✓ | `Projex:` trailer ✓ (1/1). Informational.
**Trailer survival on branch:** 2/30 of recent commits carry a `Projex:` trailer (history holds only 6 commits; 4 are projex doc/sprint commits, exempt). Not a dead channel.

---

## Player-Facing Review (en + zh)

Voice fits the pack: short, second-person, dry, dim tone. zh is natural, written not machine-translated; structure parallels en.

**Counter triggers as mercy / greed / noise / debts**
- Mercy (spare, give medicine/food, feed animals, hand back): sound.
- Noise (every alarm point): sound, clearly loud.
- Greed: heavy-bag search, rob stranger, rob peddler, finish the surrendered fit greed. **Paid slot pulls (pull10/25/50) do not read as "took more than you could carry"**, yet 3 pulls alone (the per-event cap) reach the threshold of 3.
- Debts: bribe, smoking a standoff, being claimed against: fit. **Peddler food trade, peddler tip (smokes) and `after_counter` (any counter purchase/sale)** are fair exchanges and even set `peddler_friendly`; not debts.

**Line issues**
- `ne_ledger_boss_greed` / `_final_greed` / `_boss_mixed` / `_log_greed` / `_log_mixed` assert a heavy bag or "took all you could carry from the rest". Wrong when greed came from slots, a peddler rob, or finishing foes. zh mirrors (`包里塞满`, `拿尽了能拿的`).
- `ne_ledger_boss_greed` en "It knocks against you" and zh `它就撞你一下`: "it"/`它` can read as {0} (the boss) rather than the bag. zh worse because `{0}` is the nearest noun.
- `ne_ledger_log_noise` en "Half the district heard you" vs zh `半个街区` (half a block); `ne_ledger_final_noise` says "within a block" in both. Inconsistent scale across en/zh.
- `ne_ledger_log_even` ("A night like any other. Nothing left to settle.") and `_log_greed` ("You took more than you went in for.") print right after `ne_night_knocked_out` + kit lost, which makes them wrong or ironic. `_log_quiet` is already excluded for knock-outs; the even fallback is not.
- `ne_ledger_boss_mercy` "won't return the favor" and `_boss_noise` "already facing the door" personify; acceptable for drone/brood bosses as narration.

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
- **F1 Greed text misfires for non-looting greed** — `Localization/en.csv` + `zh.csv` keys `ne_ledger_boss_greed`, `ne_ledger_final_greed`, `ne_ledger_boss_mixed`, `ne_ledger_log_mixed` (plus `_log_greed` mildly); trigger sources `ExpeditionFramework/events.json` pull10/pull25/pull50 (lines ~766-778) → Fix (either): (a) reword to cover all greed, e.g. boss_greed "You reached for more than you needed tonight, and it shows. {0} can see it on you." / final_greed "You took what you could, and you are still looking for more." / mixed "you let one go, and took the rest for yourself" in both locales; or (b) stop slot pulls feeding greed and give them noise or nothing (pulls then do not reach the 3-threshold alone). (a) is text-only and keeps the balance table untouched.
- **F2 Debts raised by fair peddler trade** — `ExpeditionFramework/events.json` `peddler.food` (~line 828), `peddler.smokes` (~846), `after_counter` (~99) → Fix: drop the `ledger_debts` add from `after_counter` and `peddler.food` (a barter for a bandage, even sets friendly); keep it only where a favour is owed (standoff bribe/smokes, claimant). `peddler.smokes` (buying a tip) also drop or keep deliberately; if all peddler debts go, `after_counter` and both peddler choices are plain deletes of one line each.
- **F3 `ledger_log` after a knock-out** — `ExpeditionFramework/rules.json` `ledger_log` → Fix: add a case before the final fallback: `{ "when": "run.outcome_knocked_out", "text": "ne_ledger_log_down" }` (new key en+zh, e.g. "You did not walk out of that night; what you carried did not either." / `那一晚你没能自己走出来，带着的东西也没能出来。`) placed after the debts/mercy cases so character-specific lines still win, or exclude `run.outcome_knocked_out` from the greed/even cases.

### Minor (Nice to Fix)
- **F4** zh `ne_ledger_boss_greed` pronoun `它` ambiguous → `你每朝 {0} 走近一步，包就撞你一下`. en: "The bag knocks against you with every step toward {0}."
- **F5** `ne_ledger_log_noise` zh/en scale mismatch → en "Half the street heard you that night." or zh `半个城区`.
- **F6** Add one-line comments on `effects.alarm` (noise is clamped to non-negative so lowering alarm never refunds noise) and kit `search` (greed counts searching on with a heavy bag).

### Positive
- Balance table byte-identical to baseline over 4000 runs; no RNG added; all effects are pure text and counters.
- Every night end and all three boss entries are covered; fallback cases prevent empty log lines.
- Single source-hygiene-clean block comment with rejected-alternative rationale.
- Commit message typed, scoped, with trailers.

---

## Recommendations

**Immediate:** Patch F1-F3 (text and a few JSON line deletions; re-run lint --strict, sim 4000 and confirm byte-identical baseline). F2 and F3 add/remove no randomness.
**Future:** Sprint piece 2 (carried memory totals) will mirror these counters, so settle the counter meanings (F1/F2) first or the carried lines will inherit the same misfires.
**Process:** The plan's threshold probe measured frequency, not semantics; a trigger-by-line meaning check would have caught F1/F2.

---

## Final Verdict

**Status:** Accept with Conditions

- Completeness: High | Correctness: High | Quality: Medium | Value: Medium-High

**Conditions:**
- [x] F1 reworded or slot greed removed — reworded (option a), en + zh; see 2611122322-night-ledger-audit-fixes-patch.md
- [x] F2 peddler barter no longer counts as debt — removed from `after_counter`, `peddler.food`, `peddler.smokes`
- [x] F3 knock-out log case — `ne_ledger_log_down`, first case in `ledger_log`
- [x] F4, F5, F6 (minor) — applied in the same patch

**Sign-off:** Yes, mechanically; conditions are polish on meaning and none affects gates.
