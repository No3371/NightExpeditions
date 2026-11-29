# Walkthrough: Per-enemy distance: each enemy close or at range, `run.close` retired

> **Execution Date:** 2026-11-29
> **Completed By:** Claude Opus 5.5 (execute-projex subagent; closed by close-projex subagent)
> **Source Plan:** 2611291649-per-enemy-distance-plan.md
> **Parent:** 2611291649-per-enemy-distance-plan.md
> **Log:** 2611291649-per-enemy-distance-log.md
> **Duration:** ~80 min execution (17:55–19:15, independent docs verification included); close reconciliation afterwards
> **Result:** Success (deterministic checks all pass; in-game J1 and language J2 not yet run)

---

## Summary

NE no longer keeps one range flag for the fight. Each enemy carries EF's `close` stat: a swing at an enemy at range
rushes that enemy only; a melee-style enemy closes on its own (its `charge`, or an attack turn spent closing); an
ambush or the Sump warren puts everyone present close through the new shared effect `close_all`; *Break back to range*
backs off from everyone, at DC 9 plus each melee-style enemy that is close. `flee_dc` is +2 while any enemy is close
(`+ val.flee_hurt + val.load` kept last); heavy-gun terms and the melee rush term read the target's distance. Each
enemy's HUD line ends in its distance, and the fight-wide Range row is gone. No `run.close` is left in NE. All 82
digests change, by at most 2.0 pp a row; the matched gate moves +3.56 → +3.72 pp and passes; lint stays at 31.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| C1 no `run.close` in `ExpeditionFramework/` | Complete | V1 empty (re-run at close, after the master merge) |
| C2 Steps 2–4 edits exact | Complete | V2 16 / 6 / 2; semantic diff equal to the planner's probe copy |
| C3 HUD per enemy, keys in en/ja/zh | Complete (deterministic) | V5, V6; J1 in game and J2 language pending |
| C4 sim, probe hashes, matched gate | Complete | `4ca3c0d143fcea0d 73967d575b3ce83d`; `+3.72 pp ... PASS` |
| C5 lint 31, identical | Complete | V7 |
| C6 docs | Complete | rules, melee, extending, balance; J3 by an independent verifier |
| C7 tools and builds | Complete | rumour_keys, zoh_members exit 0; plain and `-p:SelfTests=true` 0/0 |

---

## Execution Detail

### Step 1: Worktree, ef-sim, base outputs

**Planned:** worktree from `master`; ef-sim from the EF partner; base run and lint.

**Actual:** worktree from `master` e94c02a; ef-sim built from a `git archive` export of EF
`projex/2611291649-enemy-distance` (2d86c0f) in scratch, so the EF worktree stayed independent. Base: `all checks
passed`, 31 warnings, hashes `ad1da216af7df6b7 20d9216fdefeabe0` (the plan's).

**Deviation:** ef-sim source location (scratch export rather than the EF worktree); same code. NE `master` had moved
b4de421 → 7fe10aa (knock-out extension points); no edit site changed content, `combat.json` line numbers from
`combat_end` on shifted +4.

**Files Changed (ACTUAL):** log only.

**Verification:** base hashes equal the plan's.

**Issues:** none.

---

### Step 2: `combat.json`

**Planned:** eight edits: `shot_hit` heavy +2 on `target.close`; `start_swing` rush per target; `enemy_attack` far
melee-style closes itself (`self.close`); `melee` / `gun_butt` labels; `fall_back` offered on `any_enemy(target.close)`
and clearing every enemy; `combat_end` reset removed; `charge` sets `self.close`; behaviors `melee` / `melee_boss` on
`self.close`.

**Actual:** as planned, with the plan's two comments.

**Deviation:** none (line offsets only).

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/combat.json` | Modified | Yes | +21/−17 at 29, 49–54, 110–111, 259, 278, 333–340, 471 (reset removed), 550, 592–599 |

**Verification:** V2 16 lines; diff against the probe copy shows only comments and master's own lines.

**Issues:** none.

---

### Step 3: `rules.json`

**Planned:** `flee_dc` any-close +2; `fall_back_dc`; `shot_mod` and `melee_mod` per target; `fight_now` calls
`close_all`; new shared effect `close_all`; boss-heard reset removed.

**Actual:** as planned with comments.

**Deviation:** none.

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | +12/−7 at 88–92 (`flee_dc`, `fall_back_dc`), 102, 104, 234, 240–243 (`close_all`), 755 (reset removed) |

**Verification:** V2 6 lines; diff against the probe copy: comments only.

**Issues:** none.

---

### Step 4: `areas.json` and text

**Planned:** warren `close_all`; HUD Range row out; `enemies.line` arg `{5}`; keys reworded as a line suffix.

**Actual:** as planned.

**Deviation:** none.

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/areas.json` | Modified | Yes | 77 `close_all`; 251–252 Range row removed; 286–287 arg `{5}` |
| `Localization/en.csv` | Modified | Yes | 10 `ne_status_far` `  at range`; 11 `ne_status_close` `  close`; 23 `ne_status_enemy` `{0} {1} {2}/{3}{4}{5}` |
| `Localization/ja.csv` | Modified | Yes | `  遠距離`, `  近距離`, line 23 `{5}` |
| `Localization/zh.csv` | Modified | Yes | `  远距离`, `  近距离`, line 23 `{5}` |

**Verification:** V1 empty; V5 1213 lines each, keys at 10/11/23; V6 1 line, count 1; byte-identical (modulo CR) to
the probe copy.

**Issues:** none.

---

### Step 5: Prove against the probe

**Planned:** run, lint, matched; hashes equal the probe's.

**Actual:** `all checks passed`; `4ca3c0d143fcea0d 73967d575b3ce83d`; matched `+3.72 pp, bar +3.0: PASS`; lint 31
identical. Against base: 82/82 digests and 79 table rows differ; largest moves row 52 cleared 39.0 → 37.2, row 15 KO
54.2 → 52.2, row 13 KO 21.1 → 22.6.

**Deviation:** none.

**Files Changed (ACTUAL):** log only.

**Verification:** as above.

**Issues:** none.

---

### Step 6: Docs

**Planned:** rules.md distance bullet, running away, rushing; melee.md rush per enemy; extending.md distance for
add-ons, `close_all`, `run.close` retired, `fall_back_dc`; balance.md `## Per-enemy distance` and every figure
refreshed.

**Actual:** as planned; balance.md refreshed from the new run (intro table, knife-only, side passages, offer rate,
Foundry vs Annex, consumables, plated, Commissary, carried load) and the new section at line 179. An independent
verify-projex pass parsed every balance.md figure against the run, matched and base outputs (no mismatch) and asked
for one wording patch (noise sentence contradicted itself), applied in 84019d5 with two nits.

**Deviation:** beyond the plan's list, the Commissary Neutrality bullet was reworded to record sense (verifier
finding); historical deltas kept as records.

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/rules.md` | Modified | Yes | +8/−2: Distance bullet (38–42), Running away +2, Melee rushing per enemy |
| `docs/melee.md` | Modified | Yes | 14–16: rush refund per enemy |
| `docs/extending.md` | Modified | Yes | 174–180 distance paragraph; values row `fall_back_dc`; patch paragraph names the `target.close` terms |
| `docs/balance.md` | Modified | Yes | +101/−64: figures refreshed; `## Per-enemy distance` |

**Verification:** V8 heading at balance.md:179, `+3.72` at :191; J3 by the verifier.

**Issues:** the verifier ran after Step 6's commit, so its patch is an extra Step 6 commit.

---

### Step 7: Tools, builds, commit

**Planned:** rumour_keys, zoh_members, builds plain and `-p:SelfTests=true`, one commit.

**Actual:** both tools exit 0; both builds 0 warnings 0 errors; `bin/` `obj/` removed afterwards. Committed per step.

**Deviation:** commits per step.

**Files Changed (ACTUAL):** log only.

**Verification:** as above.

**Issues:** none.

---

### Close: reconcile with `master`

**Planned:** —

**Actual:** `master` moved again before the close (e94c02a → 9efeaf4: other work's plans and patches, `ZohFramework/main.zoh`
maimed-player skip, `docs/commissary.md`, and ddd6e7b, a `docs/extending.md` paragraph on `enemy_attack` as the
contract for an add-on's own intents). That paragraph gated its example on `run.close` ("1 once the enemy is on the
player") right after this branch's "Night Expeditions no longer has `run.close`". A text merge was clean but the result
contradicted itself, so `master` was merged into the branch (3175d4f) and the example changed to `self.close` (1c9fce0),
which is the per-enemy reading that paragraph means. Then V1, V3, V4, V7, V9 were re-run on the merged tree.

**Deviation:** an unplanned two-line doc fix in `docs/extending.md` (lines 201 and 214 of the merged file).

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/extending.md` | Modified | No | 201 `` (`self.close`, which `melee_boss` reads too, ...) ``; 214 `"when": "self.close"` |

**Verification:** see Success Criteria (close re-runs).

**Issues:** none.

---

## Complete Change Log

> **Derived from:** `git diff --stat master...projex/2611291649-per-enemy-distance` after the master merge — 12 files.

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `.projex/closed/2611291649-per-enemy-distance-walkthrough.md` | this record | — | close |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/combat.json` | distance per enemy | +21/−17 | Yes |
| `ExpeditionFramework/rules.json` | DCs, mods, `close_all` | +12/−7 | Yes |
| `ExpeditionFramework/areas.json` | warren, HUD | +3/−4 | Yes |
| `Localization/{en,ja,zh}.csv` | three keys | +3/−3 each | Yes |
| `docs/balance.md` | refresh + section | +101/−64 | Yes |
| `docs/extending.md` | add-on notes; close fix | +13/−5 | Yes (+2 lines at close, No) |
| `docs/melee.md` | rush per enemy | +3/−3 | Yes |
| `docs/rules.md` | distance rules | +8/−2 | Yes |
| `.projex/2611291649-per-enemy-distance-plan.md` | status, links (moved to `closed/`) | — | process |
| `.projex/2611291649-per-enemy-distance-log.md` | created by execution (moved to `closed/`) | +108 | process |
| `.projex/2611290350-melee-purpose-proposal.md` | Related Projex links to both walkthroughs | 1 line | close |

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

### C1: no `run.close`

**Verification Method:** V1 (re-run at close on the merged tree; also over `docs`, `Localization`, `ZohFramework`).

**Evidence:**
```
git grep -n "run\.close" -- ExpeditionFramework        -> no output
git grep over docs README.md Localization ZohFramework -> only extending.md:177 ("no longer has `run.close`")
```

**Result:** PASS

### C2: edits exact

**Verification Method:** V2 counts and diff against the probe copy (executor). **Evidence:** combat.json 16,
rules.json 6, areas.json 2. **Result:** PASS

### C3: HUD per enemy

**Verification Method:** V5, V6 (executor); J1, J2 judgment. **Evidence:** 1213 lines each; keys at 10/11/23; line 23
`{0}`–`{5}`; one `enemies.line` arg. **Result:** PASS (deterministic); J1/J2 not yet run.

### C4: sim and gate

**Verification Method:** V3, V4 (re-run at close on the merged tree, ef-sim from EF 2d86c0f = EF `main` 39bd828's code).

**Evidence:**
```
ef-sim night_expeditions: all checks passed
4ca3c0d143fcea0d 73967d575b3ce83d
gate: matched Foundry KO - Annex KO = +3.72 pp, bar +3.0: PASS   (matched.py exit 0)
```

**Result:** PASS

### C5: lint

**Verification Method:** V7 (re-run at close). **Evidence:** `lint night_expeditions: 0 error(s), 31 warning(s)`;
sorted WARN lines identical to base. **Result:** PASS

### C6: docs

**Verification Method:** V8 grep (executor); J3 independent verifier. **Evidence:** heading at balance.md:179,
`+3.72` at :191; every figure matched. **Result:** PASS

### C7: tools and builds

**Verification Method:** V9 (re-run at close), V10 (executor).

**Evidence:**
```
rumour_keys exit 0
zoh members: 15 lookups in src/ZohStory.cs ..., 70 types read, problems: 0   (exit 0)
plain build 0 warnings 0 errors; -p:SelfTests=true 0 warnings 0 errors      (executor, before the master merge;
                                                                             the merge brought no C# change)
```

**Result:** PASS

### Acceptance Criteria Summary

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| C1 | V1 | Pass | empty grep |
| C2 | V2 | Pass | 16/6/2 |
| C3 | V5, V6, J1, J2 | Pass (J1, J2 pending) | keys and arg |
| C4 | V3, V4 | Pass | probe hashes; +3.72 PASS |
| C5 | V7 | Pass | 31 identical |
| C6 | V8, J3 | Pass | verifier, no mismatch |
| C7 | V9, V10 | Pass | tools 0; builds 0/0 |

**Overall:** 7/7 criteria passed; J1 (in-game fight) and J2 (ja/zh wording) await the user's install.

---

## Deviations from Plan

### Deviation 1: Commits per step
- **Planned:** one commit at Step 7. **Actual:** per step. **Impact:** none; squashed.

### Deviation 2: Trailer form
- **Planned:** `Projex: …-plan.md`. **Actual:** stem. **Impact:** none.

### Deviation 3: ef-sim from a scratch export
- **Reason:** keep the EF worktree independently closable. **Impact:** none; same code.

### Deviation 4: balance.md beyond the list
- **Actual:** Commissary Neutrality bullet reworded to record sense; historical deltas kept as records.

### Deviation 5: close-time doc fix
- **Planned:** —
- **Actual:** `master`'s new `enemy_attack` add-on example read `run.close`; changed to `self.close` after merging
  `master` into the branch.
- **Reason:** semantic conflict with this plan's "no `run.close`" (a clean text merge would have shipped a
  contradiction).
- **Impact:** docs only; sim, lint and gate re-run unchanged.
- **Recommendation:** closers should grep the merged tree for the retired name, not only the branch.

---

## Issues Encountered

### Issue 1: Verifier patch after Step 6's commit
- **Severity:** Low. **Resolution:** extra Step 6 commit 84019d5. **Prevention:** none needed.

### Issue 2: Base moved with a doc that used the retired name
- **Severity:** Low. **Resolution:** merge + 2-line fix (1c9fce0). **Prevention:** grep the merged result before
  squashing.

---

## Key Insights

**Rationale promoted:** `docs/balance.md` `## Per-enemy distance` (why little moves in the sim, the noise bound);
`docs/extending.md` (distance for add-ons, `close_all`, `run.close` answered by EF's alias); the `combat.json` /
`rules.json` comments carry the rejected alternatives (per-target fall back, per-close-enemy flee steps).

### Lessons Learned

1. **A clean merge can still contradict itself**
   - Context: another agent's doc landed on `master` describing `run.close` while this branch retired it.
   - Insight: retiring a name needs a grep over the merged tree at close time.
   - Application: for any rename/retire plan, add "grep base for the old name" to the close checks.

2. **Probe hashes make a behaviour change reviewable**
   - Context: the planner's probe fixed exact hashes; execution reproduced them, so the balance refresh could be
     checked figure by figure against one run.

### Pattern Discoveries

1. **Fight-wide → per-entity, with an "any" read for fight-wide rules** — `any_enemy(target.close)` replaced the flag
   wherever the rule really means "someone is on you" (flee DC, fall back offered); per target everywhere else.

### Gotchas / Pitfalls

1. **The sim barely exercises distance** — bots never rush or fall back by choice, so balance numbers cannot show what
   the per-enemy rules do for a player who uses them; J1 is the real check.

### Technical Insights

- Newcomers now arrive at range (EF default); under the old flag they arrived already on top of the player.
- `close_all` is the binding name for tight-rooms ("make all close"); `fall_back` is the only opener.

---

## Recommendations

### Immediate Follow-ups
- [ ] J1 in game (user): brawler + shooter fight — HUD "close"/"at range" per enemy, the brawler's charge marks only
  it, strike follows the focused enemy, Break back to range clears both, running away shows +2 only while someone is
  close. Not yet run.
- [ ] J2 (user): ja `遠距離`/`近距離`, zh `远距离`/`近距离` read natively next to `装甲`/`护甲`. Not yet run.
- [ ] Follow-up, pre-existing drift left out of scope: `docs/side-passages.md` quotes the side-passage offer rate as
  10% to 14% per row at 4000 runs, while `docs/balance.md` says 11% to 15% (12.2%). It already disagreed on `master`
  before this plan; fix in a later docs pass.

### Future Considerations
- M2 "press the shooter", M6 tight rooms, M10 riposte can now key on `target.close`.
- A melee-aware sim bot (the proposal's Wave 2 prerequisite) would let balance show distance's real effect.

### Plan Improvements
- Don't script a single final commit; name the trailer as the stem.

---

## Related Projex Updates

### Documents to Update
| Document | Update Needed |
|----------|---------------|
| 2611291649-per-enemy-distance-plan.md | Complete; walkthrough and log linked; moved to `closed/` |
| 2611291649-per-enemy-distance-log.md | `Complete` (already); moved to `closed/` |
| 2611290350-melee-purpose-proposal.md (parent) | Stays open (Option C core only; M1–M12 and waves remain); Related Projex now names both walkthroughs |
| 2611291403-tight-rooms-plan.md | No edit; its A1 binds "make all close" = `close_all`, "openers" = `fall_back`, newcomers arrive far (as this plan's Related Projex line says) |

### New Projex Suggested
| Type | Description |
|------|-------------|
| Patch | `docs/side-passages.md` offer-rate figures to match balance.md |

---

## Appendix

### References
- Branch `projex/2611291649-per-enemy-distance`: 0fd39bb, 4d306c1, 6c4200c, 3cb405b, abff74b, 0aa11e4, 2b92758,
  84019d5, ae73feb, 3175d4f (merge master), 1c9fce0 (close fix), plus this close commit.
- EF partner: `2611291649-enemy-distance-plan.md`, squashed to EF `main` first.
- Release order: Zoh → EF → NE. NE itself needs nothing new from EF (stat reads, `any_enemy`, `count_enemies`,
  `for_each` exist on EF ≥ 77d84fd); add-ons that still read `run.close` need EF with the enemy-distance change.
