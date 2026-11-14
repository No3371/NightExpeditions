# Audit: fights-tally

> **Status:** Complete (Accept)
> **Author:** Claude Sonnet 5.5 (audit)
> **Sprint:** 2611142200-night-set-pieces-sprint.md — iteration 2
> **Parent:** 2611142322-fights-tally-patch.md
> **Related Projex:** 2611142311-fights-tally-plan.md | 2611142229-intel-cap-areas-patch.md | 2611142022-night-set-pieces-proposal.md

---

## Audit Summary

**Claim:** `run.fights` is +1 at each `combat_start` (every fight, boss included, once); `sim.json` `tally` reports it with kills/found_items/credits_found; README documents `run --tally`; table and digest unchanged vs iteration 1.

**Verdict:** Verified

**Assessment:** Completeness: High | Correctness: High | Quality: High | Value: High

**Top Issues:** none actionable. Two informational notes (see Findings).

Range audited: `569ce5b..85aa04c` (code commit `8cb349f`, patch doc `85aa04c`). EF `main` @ `6f6b6b0`.

---

## Claims vs Evidence

| Claim | Evidence | Status | Notes |
|-------|----------|--------|-------|
| lint clean | own rerun `ef-sim lint <worktree> --strict` → `0 error(s), 0 warning(s)`, exit 0 | ✓ | |
| run passes | own rerun `run --digest --tally` exit 0, `all checks passed` x1, 143 lines | ✓ | ~107 s |
| table + digest = iteration 1 | table (63-line block) and digest (39-line block) of `2611142229-intel-cap-areas-patch.md` both fully contained line-for-line in my output | ✓ | whole output also byte-identical to the patch's `NER-run-digest-tally.txt` (deterministic seeds) |
| tally matches patch doc | 41-line per-row tally block of the patch doc fully contained in my output; area means recomputed from my rows: sump 2.468/1.979/6.760/109.958, annex 2.481/1.668/5.584/164.273, foundry 2.959/2.951/8.627/453.801 | ✓ | all equal the patch's means block |
| single write site | `run.fights` appears once in the pack (`ExpeditionFramework/combat.json:346`); no read anywhere | ✓ | |
| README accurate | see Documentation Audit | ✓ | |
| diff scope | 3 source files, +10 lines; CRLF intact (564/564, 292/292, 262/262); `git diff --check` clean | ✓ | |

---

## Counting Site

EF `Engage` (`src/Core/ExpeditionRun.cs:603`) emits `combat_start` unconditionally at `:619`, once per call. Callers: the `engage` effect (`src/Core/Builtins.cs:567`), `StartFight` (`:624`, reached by the `fight` effect at `:621` and `ICombat.StartFight`), and test-harness calls in `tests/Sim`. `Spawn` (`:631`) adds an enemy mid-fight without `Engage`, so reinforcements (`combat.json:116` `spawn`) are not counted as new fights, correctly.

NER: the `fight` effect is unused. `engage` has exactly two sites: `fight_now` (`rules.json:148`) and the boss (`rules.json:575`). `combat_start` has one handler in the pack (`combat.json:341`), so no other handler competes.

Paths checked, each reaches one `Engage`, in the room/standoff/event scene, not in combat:
- Room fights: `room_fight` → `meet_fight` → `fight_now` (ambush, `rules.json:214`) or `standoff` then the player's option (`events.json:130`, `:138`, `:153`, `:170`, `:183`, `:200`). A standoff that is slipped, bribed or talked out of never reaches `Engage` and is not counted.
- Interrupts: search blunder (`kit.json:86`), head-home failure (`kit.json:135`, or standoff via `:132`), natural-1 room ambush (`rules.json:501`), `stranger_returns` (`rules.json:187`; sets `standoff_over` first, so the standoff does not also fight).
- Boss: `alarm >= 8` engages once with a guard added by `muster add` (`rules.json:575`); otherwise `fight_now` once (`:593`). The boss has no phase change that re-engages: no `engage`/`fight_now` in `enemies.json` or `combat.json`.
- Kade: `rival_shows` → `meet_fight` (`rules.json:277`), same path as any room fight.
- Peddler turning hostile: `rob` option → one `fight_now` (`events.json:971`). Stranger rob failure: one (`events.json:421`). Straggler/dark body: one each (`:307`, `:322`).
- Surrender: `combat.json:495` surrender event contains no `engage`/`fight_now`; it does not re-fire.

No fight starts without `combat_start` and none fires it twice in the pack as shipped. Caveat noted below (Minor 1).

---

## Counter Effects

- Name: `fights` is not in `ExpeditionRun.EngineVars` (`src/Core/ExpeditionRun.cs:333`); `PackLoader` only rejects those names in area `vars`. `"fights"` elsewhere in the pack is the encounter pool/area key (`areas.json:169/181/193`, `muster { pool }`, `cast { encounters }`), a separate namespace from run vars; lint --strict agrees. Neighbouring `run.kills` etc. predate the change.
- Reads: no `run.fights` read in any pack JSON, `Localization`, or `src/ModEntry.cs`. Run vars are excluded from `--digest`; row tables unchanged (byte-identical).
- Order: the add is first in the handler list, before the `set` resets; touches no dice, so no RNG stream shift (confirmed by identical table/digest).

---

## Documentation Audit

README (`README.md:204-207`): four counters, "averaged at the end of each run (sim.json `tally`)" matches `PackRun.cs` (`run.Get` at run end, `/runs`); `fights` "every fight entered, the boss's included (a standoff slipped or talked out of is not one)" matches the code reading above; "`--digest` leaves out" run vars and "neither the table nor the digest lines" verified by byte comparison. Placement after the stranger's-reads paragraph is consistent with the surrounding sim notes. Accurate.

---

## Source Hygiene

**Scope:** Diff only (`569ce5b..85aa04c`, non-`.projex`)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| none | | | |

Comment above the `run.fights` add (kit `fighting`, `combat_start`): no projex ID, no `file:ln`, present tense. Rule 6 satisfied: names the rejected alternative (count in `room_fight`) with consequence (misses search blunder / caught-heading-home / failed-sneak fights; counts slipped standoffs). References only shipped files.

**Rule 6 gaps:** none. **Rule 6 vacuity:** none.

**Rationale promotion:** none needed — supported by diff (rationale lives in the code comment; README states the definition).

**Commit composition** (informational): 1 landed code commit checked — typed subject `feat(sim): …` [1/1], type matches diff (new counter + sim.json key) [1/1], `Projex:` trailer `2611142322-fights-tally-patch` [1/1]. Doc-only commit `85aa04c` exempt.
**Violations:** None.

**Trailer survival on `master`:** 7/30 recent commits carry a `Projex:` trailer — OK (channel alive; many older commits predate the convention).

---

## Findings

### Critical
- none

### Significant
- none

### Minor
1. **"combat_start fires once per fight" is a property of the pack, not of EF.** `Engage` (`src/Core/ExpeditionRun.cs:603`) has no in-fight guard; a future `engage`/`fight_now` reached while `Scene == "combat"` would double count. No such path exists today (traced above). Informational; if one is added, count in the caller or guard on scene.
2. **Site probe is tautological for the single-site claim.** The patch's `fp == fights` check (`probe.txt`) counts at the same two `engage` sites that feed `combat_start`, so it proves the handler and the `engage` calls agree, not that no fight starts elsewhere. The claim is nonetheless sound by code reading (above); the probe adds equivalence, not coverage. No action.

### Positive
- Table and digest byte-identical; tally reproducible from a fresh run; rationale comment names the rejected alternative; diff minimal and CRLF-clean.

---

## Final Verdict

**Status:** Accept

**Overall Assessment:** Completeness High | Correctness High | Quality High | Value High

**Conditions:** none

**Sign-off:** Yes — independent rerun reproduces iteration-1 table/digest and the patch's tally; counting site reviewed in EF and NER code with no missed or double start.
