# Walkthrough: Non-Lethal Takedowns

> **Execution Date:** 2026-11-13
> **Completed By:** Claude Sonnet 5.5 (execute, patch), Claude Opus 5.5 (close)
> **Source Plan:** 2611131903-non-lethal-takedowns-plan.md
> **Parent:** 2611131903-non-lethal-takedowns-plan.md
> **Log:** 2611131903-non-lethal-takedowns-log.md
> **Duration:** about 50 minutes of execution (19:00 to 19:50), then audit and one patch
> **Result:** Success

---

## Summary

A person (`#human`, not `#boss`, not Kade) brought to 0 HP by a soft hit is now down, not dead, and a post-fight `subdued` event asks the player to strip, leave or finish them. Soft rounds subtract armor before halving, enforcers rarely drop 10mm non-lethal rounds, clean Annex nights earn a small security term, and Kade remembers a soft beating. Detection reads only the `non_lethal` tag (or `stuns`), so any pack opts an item in through its own `item_stats`. Pure NER pack data; no framework change. The audit accepted with minor conditions; one patch closed them.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| Soft takedowns of people are a player choice (strip / leave / finish) | Complete | `defeated` branch, `subdued` list, `subdued` event |
| Ledger, city, Kade notice whether you killed | Complete | mercy/greed/rep_robbed per choice, Annex security +0.25, `memory.rival_soft` |
| Any pack can add non-lethal weapons/ammo with no NER or framework change | Complete | tag-only detection; proved by fictional `pack_baton` sim rows |
| Soft rounds respect armor | Complete | armor before halving |
| Balance re-measured and documented | Complete | careful/greedy rows bit-identical; random rows within 1.2 points |

---

## Execution Detail

> Derived from `git log master..projex/2611131903-non-lethal-takedowns`, the execution log, the audit and the patch.

### Step 1: Baseline
**Planned:** 4000-run baseline from `master` @ `bcb8fc3`.
**Actual:** Reused the planner's `ner-baseline-bcb8fc3-4000.txt` (28 `^ne_` rows, no FAIL). Worktree created from `master` @ `7a34a14` (plan-status commit only on top of `bcb8fc3`).
**Deviation:** Baseline not re-run (allowed by plan; no pack data differs).
**Files Changed:** none.

### Steps 2 to 5: Soft flag, defeated branch, shared effects, subdued event (commit `8c0d136`)
**Planned:** `land_hit` soft param; shot retune; `swing_hit` soft; `defeated` branch; list clears; `combat_end` ordering; `item_stats` tags; `subdued_check/strip/leave`; Kade memory; `subdued` event and surrender chain.
**Actual:** As planned.

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/combat.json` | Modified | Yes | L18-46: `land_hit` takes `soft`, sets `run.soft` only around `damage`; `shot_hit` subtracts armor then halves, passes `item.round_soft`; `swing_hit` takes `soft`; L59-69: `melee` passes `item.#non_lethal \|\| item.stuns`, `gun_butt` passes 1; L211-236: `subdued` cleared on `combat_start` and the loss branch; L351-424: `defeated` branches soft human non-boss non-rival to `list_add subdued` + `ne_down_soft` line, else kill path with `run.kills_human` and the boss soft line; win branch runs surrender or `subdued_check` |
| `ExpeditionFramework/rules.json` | Modified | Yes | L25-32: `item_stats` tags `non_lethal` on `tazer`, `stun_baton`, `stun_gun`; L225/L270: `rival_outcome` comment, `rival_shows` soft case; L412-433: `subdued_check`, `subdued_strip`, `subdued_leave` |
| `ExpeditionFramework/events.json` | Modified | Yes | L233-251: surrender `spare`/`finish` chain `subdued_check`, `finish` counts `kills_human`; L251-294: new `subdued` event (`strip`, `leave_be`, `finish_off`) |
| `ExpeditionFramework/enemies.json` | Modified | Yes | L363-367: Kade `defeated` sets `memory.rival_soft` from `run.soft` |

**Verification:** V4 = 0, V5 = 5, V9 combat 2 / events 3, events 2 / combat 1, V3b = 3.

### Steps 6 to 7: Security term, NL rounds, text (commit `d4d1467`)
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/kit.json` | Modified | Yes | L248-249: security `n` gains `+ (run.subdued > 0 && run.kills_human == 0 ? 25 : 0)` |
| `ExpeditionFramework/loot.json` | Modified | Yes | L225-228: `heavy_pistol_ammo_nl` weight 1 in `ne_drop_enforcer_kit` |
| `Localization/en.csv`, `zh.csv` | Modified | Yes | L774-785 (12 keys), L880 (`ne_rival_again_subdued`); CRLF kept |

**Verification:** V6 = 1 / 1; V7 13 / 13; strict lint clean.

### Step 8: ef-sim coverage (commit `473ae43`)
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `sim.json` | Modified | Yes | `pack_baton` kit (tag-only, no `stuns`); careful `leave_be` and greedy `strip` rules; `rival_soft: 0` expectation on row 2003; appended row seed 2006; offered ids `strip`, `leave_be`, `finish_off` |

**Verification:** pack_baton row met `rival_beaten >= 1` and `rival_soft == 1`; A5 not triggered.

### Step 9: Gates and balance
**Actual:** V1 lint 0/0; V2 4000 runs exit 0, no FAIL. J1: all careful/greedy cells and knife rows bit-identical to baseline; only random rows moved, max 1.2 points. Executor also exercised `strip`/`finish_off` on a scratch copy (not committed).

### Step 10: README (commit `9f828f8`)
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `README.md` | Modified | Yes | New `## Non-lethal takedowns` section (L76-103) with choices table and pack opt-in example; ledger, rival (`memory.rival_soft`), city-hears (+0.25 Annex security row), testing, balance table refreshed, differences bullets |

**Verification:** V8 `non_lethal` 4, `rival_soft` 3.

### Audit (commit `dfe8bcd`) and patch (commits `2ebcc34`, `6aeccea`)
Audit `2611131920-non-lethal-takedowns-audit.md`: Verified, Accept with Conditions (all minor, optional). Patch `2611131930-non-lethal-takedowns-audit-fixes-patch.md`:

| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `sim.json` | Modified | No (audit) | new `finisher` bot (greedy with `finish_off` in place of `strip`); appended rows seed 2007 (`pack_baton`/greedy, expects `rep_gain_security` 1..200) and 2008 (`pack_baton`/finisher) |
| `Localization/en.csv`, `zh.csv` | Modified | No (audit) | `ne_down_soft_boss` no longer says the boss is out cold |
| `.projex/...-log.md` | Modified | No (audit) | balance figure 1.1 corrected to 1.2 |

---

## Complete Change Log

> **Derived from:** `git diff --stat master..projex/2611131903-non-lethal-takedowns`

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `.projex/closed/2611131930-non-lethal-takedowns-audit-fixes-patch.md` | Patch record | 72 | No |
| `.projex/2611131920-non-lethal-takedowns-audit.md` (moved to closed at close) | Audit record | 141 | No |

### Files Modified
| File | Changes | Lines | In Plan? |
|------|---------|-------|----------|
| `ExpeditionFramework/combat.json` | soft flag, retune, defeated branch, list clears | +49/-18 | Yes |
| `ExpeditionFramework/rules.json` | item_stats tags, subdued effects, Kade case | +32/-1 | Yes |
| `ExpeditionFramework/events.json` | subdued event, surrender chain | +47/-2 | Yes |
| `ExpeditionFramework/enemies.json` | Kade `rival_soft` | +5/-1 | Yes |
| `ExpeditionFramework/kit.json` | security clean-work term | +2/-1 | Yes |
| `ExpeditionFramework/loot.json` | NL 10mm rounds | +4 | Yes |
| `Localization/en.csv`, `zh.csv` | 13 keys each, boss line reworded | +13/-0 each (net) | Yes |
| `sim.json` | kit, bots, 3 rows, expects, offered ids | +48/-3 (net) | Yes (+ patch) |
| `README.md` | new section and updates | +55/-14 | Yes |
| `.projex/...-plan.md`, `...-log.md` | status, log | | Workflow |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| SC1 subdued path, no kill/drop at defeat | J3 (log, audit), V2 | Pass | `defeated` hook reading; sim clean |
| SC2 `run.soft` wiring | V5, V2 | Pass | V5 = 5 at close |
| SC3 subdued event opens / chains after surrender | V9, V2 | Pass | V9 2/3, 2/1 at close; ids offered |
| SC4 per-choice effects | J3, V2 | Pass | all three choices fire in committed sim since the patch |
| SC5 loss/flee/KO count nothing | V9, J3 | Pass (code reading) | lists cleared on start and loss; not sim-asserted |
| SC6 armor before halving | V4 | Pass | V4 exit 0 at close |
| SC7 boss soft line only | J3, V7 | Pass | case gated on `self.#boss`; line reworded by patch |
| SC8 Kade `rival_soft` | V2 | Pass | 1 on pack row 2006, 0 on row 2003 |
| SC9 security term | V6, J3, V2 | Pass | V6 = 1; row 2007 expects `rep_gain_security` >= 1 |
| SC10 NL rounds in enforcer kit | V6 | Pass | V6 = 1; A1 verified against the decompile by the audit |
| SC11 tag-only detection, pack opt-in | V3, V8, V2, J2 | Pass | V3a no match, V3b = 3, V8 4/3 |
| SC12 lint, sim, balance | V1, V2, J1 | Pass | see Test Output |

**Overall:** 12/12 criteria passed.

Re-verified at close against the branch tip (`6aeccea`; no pack data changed after `2ebcc34`): V1 strict lint `0 error(s), 0 warning(s)`; V3 to V9 as listed; fresh 4000-run sim (see Test Output).

---

## Deviations from Plan

1. **Baseline reused** rather than re-run. No pack data differs between `bcb8fc3` and `7a34a14`. No impact.
2. **Commit grouping:** steps 8 and 10 share commits with log updates; Step 1 had no commit of its own. No impact.
3. **Audit-driven additions** (patch): `finisher` bot and rows 2007/2008 beyond the plan's single new row, so `strip`, `finish_off` and the security term are exercised in committed sim; boss line reworded.

---

## Issues Encountered

1. **`strip`/`finish_off` unreachable in committed sim** (Low): no greedy kit softly downed a human. Resolved by the patch rows using `pack_baton`.
2. **Boss line implied survival** (Low): `ne_down_soft_boss` said "out cold" while bosses still die and drop. Reworded in en and zh.
3. **Context hook intercepts large tool output** (Low, environment): large reads done via Read with offsets or scripts.

---

## Key Insights

**Rationale promoted:** README `## Non-lethal takedowns` section and "differences" bullets carry the rationale (pack opt-in, armor before halving, bosses lethal). None else needed.

### Lessons Learned
1. **A sim branch needs a kit that reaches it.** Bot rules for a choice never fire unless some row's kit produces the scene; check "never picked" warnings after adding rules.
2. **Text must follow the mechanic.** A flavor line on a still-lethal path should not imply survival.

### Pattern Discoveries
1. **Scoped run flag around a synchronous effect** — set `run.soft` before `damage`, reset after; every `defeated` handler sees it because `defeated` fires inside `damage`.
2. **Tag-only opt-in proved by a fictional item** — a sim kit item with only the tag (no id any NER file names) proves another pack can opt in.

### Gotchas / Pitfalls
1. **ef-sim rows share a seeded stream** — append rows, never reorder; new dice shift other draws in the same row.
2. **Two `event` calls in a row replace each other** — chain the second from inside a choice of the first.

### Technical Insights
- Defeated entities keep tags, stats and drops, so post-fight `for_each` over a list with `drop` works.
- `bots` copies in sim.json duplicate dead-rule warnings (patch note); trim if the noise matters.

---

## Recommendations

### Immediate Follow-ups
- [ ] None required.

### Future Considerations
- The loss/flee clear (SC5) and soft-boss path are still not asserted by any sim row.
- A bot that mixes fists/gun butt would put soft paths on careful/greedy rows.
- `bring_back` line for a stripped person is approximate; a dedicated comeback line could follow.
- The `finisher` bot copies greedy's dead rules (sim warning count 13 to 20).

### Plan Improvements
- Include a row per new event choice from the start, not just the cheapest one.

---

## Related Projex Updates

| Document | Update |
|----------|--------|
| 2611131903-non-lethal-takedowns-plan.md | Completed, walkthrough linked; moved to `closed/` |
| 2611131903-non-lethal-takedowns-log.md | Status Complete; moved to `closed/` |
| 2611131920-non-lethal-takedowns-audit.md | Conditions resolved by the patch; moved to `closed/` |
| 2611131930-non-lethal-takedowns-audit-fixes-patch.md | Born closed; unchanged |
| 2611131842-non-lethal-takedowns-proposal.md | Untracked in the base checkout; closed by the orchestrator, not here |

---

## Appendix

### Squashed commits
```
8c0d136 projex: step 2-5 - soft flag, subdued list, subdued event
d4d1467 projex: step 6-7 - security clean-work term, NL rounds, text
473ae43 projex: step 8 - ef-sim coverage for non-lethal takedowns
9f828f8 projex: step 10 - document non-lethal takedowns and pack opt-in
640ac9e projex: complete non-lethal-takedowns
dfe8bcd projex(audit): add non-lethal-takedowns
2ebcc34 fix(night): cover strip and finish_off in sim, fix boss line
6aeccea projex(patch): add patch doc - non-lethal-takedowns-audit-fixes
```

### Test Output
```
Close re-verification (branch tip 6aeccea, framework main @ bdf3b12):
lint --strict: lint night_expeditions_reborn: 0 error(s), 0 warning(s)
run --runs 4000: exit 0; case-sensitive FAIL count 0
last line: ef-sim night_expeditions_reborn: all checks passed
31 ^ne_ rows, identical to the patch run (ner-patch-4000.txt); 20 "never picked" warnings (as the patch recorded)
ne_annex  pack_baton  greedy    4000  11.2%  50.1%  49.9%
ne_annex  pack_baton  finisher  4000  10.7%  51.0%  49.1%
```
