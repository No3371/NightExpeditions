# Audit: Player Weapon Sounds and Item Tags Migration

> **Status:** Complete (Accept with Conditions)
> **Author:** Claude Opus 5.5 (auditor)
> **Parent:** 2611220724-player-weapon-sounds-and-item-tags-migration-plan.md
> **Related Projex:** 2611220724-player-weapon-sounds-and-item-tags-migration-log.md; EF `.projex/closed/` 2611220519-item-tags-and-weapon-tags-walkthrough.md (§ Consumer Breakage), 2611220519-item-sound-walkthrough.md
> **Audit Date:** 2026-11-22 | **Work Period:** 2026-11-22 08:00-08:33 | **Subject:** branch `projex/2611220724-player-weapon-sounds-and-item-tags-migration` (3c47ba0..8ef704a), main-checkout `Sounds/{pistol_9mm,pistol_shot,pistol_1911,smg_burst}.ogg` and `sfx/index.txt`

---

## Audit Summary

**Claim:** NE migrated to EF main (`item_tags`, `#stun`) with output identical to the old engine; four new gun oggs mapped stably to the game's four pistols and the two SMGs, the two "tune down" shots 3 dB below source; player melee sound moved from the press to the outcome (`#cut` hit: random slash_1/slash_2; other hit: punch; miss: whoosh only; body_fall still about 0.45 s after the blow); docs, credits and the sfx index updated.

**Verdict:** Verified (every deterministic claim reproduced independently), with one undocumented audio-timing regression and one level judgment the log misstates.

**Assessment:** Completeness: High | Correctness: Medium | Quality: High | Value: High

**Top Issues:**
1. S1: with no press sound, the enemy's reply in the same press now lands on top of the player's slash, and an enemy's blunt hit (`punch`) is silently dropped after any player punch-hit. Not in the plan's impact analysis, docs or J1.
2. S2: `pistol_shot` is "tuned down" relative to its source but is still as loud as the untuned 1911 (-8.2 vs -8.0 LUFS) and about 4.7 LU louder than `pistol_9mm`; its float peak is +1.5 dBFS (14 samples over full scale). The log's "the two tuned shots sit about 3 dB under the heavy pistol" holds for peak only, not loudness.
3. M1: the stun migration (`item.#stun`) is verified by inspection only. The sim never uses a stun weapon, so V3's claimed "Catches: stun weapons not stunning" cannot fire.

---

## Claims vs Evidence

| Claim | Evidence (re-run by the auditor) | Status | Notes |
|-------|----------|--------|-------|
| SC1 rename + `item.#stun` | V4 = `0 1 0 0 0 2`; `git grep` for `item_groups`, `item.stuns`, `stuns stat` outside `.projex/`: none | ✓ | `swing_hit`'s own param name `stuns` kept, as the EF walkthrough allows |
| SC2/SC8 old-engine equivalence | Fresh `git archive` of EF 2516c4f on a `git archive` of NE 3c47ba0 vs EF main 0022c86 on the worktree HEAD: lint diff (summary excluded) empty, both `0 error(s), 31 warning(s)`; `run --runs 2000` all checks passed; `run --runs 4000 --digest --tally` 197 lines, `cmp` identical; `matched.py` exit 0 | ✓ | Equivalence is real, but see M1 for what the digest cannot see |
| SC3 four oggs, trims, gain | ffprobe: `vorbis,48000,2` x4, 1.489 / 1.000 / 1.100 / 1.250 s; silencedetect leading silence 0 x4; astats: 9mm peak +1.75 -> -1.12 dB, RMS -14.48 -> -17.70; gunshot-33 peak +3.84 -> +1.50 | ⚠ | Literal "3 dB below source" met; level intent see S2 |
| 9mm mono upmix deviation | Source is mono; RMS drop is -3.2 dB after the `pan` re-render | ✓ | Correct catch by the executor |
| SC4 resolver | Plan Appendix script (extracted from the plan file) run against EF main + worktree: `items 22 mismatches 0`, exit 0 | ✓ | |
| SC5 ids have files | 48 distinct `night_expeditions:` ids, none missing in `Sounds/` | ✓ | |
| SC6 credits/index | CREDITS 2 rows; index 6 matching lines, 205 lines, no stub text, no `.bak` left; the four [DONE] lines sit directly under the human's intent lines | ✓ | |
| SC7 docs | V10 `1 1 1 1 1`, no stub text; docs `stuns` mentions 0 | ✓ | |
| SC9 press silent, outcome sounds | V12 `1 0 1 _ 1 0` (slash grep read from the diff instead); diff shows the `cond` in `swing_hit`, `cut: item.#cut` on melee, gun_butt passes no `cut` -> 0 -> punch | ✓ | Timing side effect S1 |
| body_fall lands ~0.45 s after the blow, once per grenade | `GameSounds.Play(SoundSpec)` queues by `Delay`; `SoundSpec.Held` is true when `Channel` is set, so `PlayOne` stops the older same-channel voice | ✓ | |
| V11 scratch build | `git archive` of HEAD built with `InstallDir` in the auditor scratch: exit 0, 0 warnings, 0 errors, `ExpeditionFramework/rules.json` installed; `../../Mods/NightExpeditions` listing hash identical before and after | ✓ | |
| Tree hygiene | master: only the human's 5 untracked `.projex/` docs + `art-reference/`; worktree `status --porcelain --ignored` empty; EF repo clean | ✓ | |
| Log repaired, intact | 110 lines, all six step entries, Completion, Deviations; the only `ctx` stub-marker strings are mentions in V9/V10 results | ✓ | Steps 4/5 commits (b8c2d25, 1474e40) still carry the damaged log in history, as the log itself says |

---

## Objective Verification

### Objective 1: NE loads on EF main and behaves as before (Problems 1-3)
**Evidence:** rules.json, combat.json diff; independent lint/run/digest on both engines.
**Findings:** Actual: two edits plus comments, output byte-identical. Missing: a sim row that exercises a stun weapon (M1). Quality: High.
**Verification:** ✓ Verified (stun path by inspection: EF main.json tags tazer, stun_baton, stun_gun `stun`; `item.#tag` reads are the same mechanism as the working `item.#non_lethal`).

### Objective 2: Per-gun shots (Problem 4)
**Evidence:** rules.json `item_stats` six `sound` entries; `GameSounds.PlayItem` (firearm + own pack sound -> `PlayShot(id, whole: true)`); resolver 22/0; EF gunsmith.json has `gsx_compact_smg`.
**Findings:** Mapping matches the plan and the human's "stably" and "For SMGs." Levels: S2. Quality: High.
**Verification:** ✓ Verified (J1 open).

### Objective 3: Player melee sounds by outcome (Problem 5)
**Evidence:** combat.json `swing_hit`, melee and gun_butt actions, `defeated` hook; EF `ExpeditionRun.Perform` and `GameSounds.Claim`.
**Findings:** Behaviour as specified for the player's own blow. Side effect on the enemy's reply in the same press: S1. Quality: Medium.
**Verification:** ⚠ Partial (spec met, regression adjacent to it).

---

## Code/Implementation Inspection

### ExpeditionFramework/combat.json
**Claimed:** press sound dropped on melee and gun_butt; `swing_hit` plays slash spec on `arg.cut`, else plain punch; `body_fall` a 0.45 s delayed spec on channel `body_fall`; `item.#stun` reads.
**Actual:** exactly that. Quality: High.
**Issues Found:**
- S1 (below) — Severity: Medium-High (audio only, no game logic).
- `"delay": 0.45` duplicates EF's private `GameSounds.LaterSoundDelay`; the comment says the fall has "a delay of its own" but not why 0.45 (to match the framework's hold-back so shot/punch kills sound as before). Plan Risks names the drift; the source does not — Severity: Low.
**Undocumented:** none in the diff.

### ExpeditionFramework/rules.json
**Actual:** `item_tags`, comment updated, six per-id gun sounds with a comment that names the rejected `#firearm`-wide alternative only implicitly ("other guns keep the game's"). Quality: High.

### Sounds/*.ogg (main checkout, untracked)
**Actual:** as V5/V6; measurements in S2. The untouched `pistol_1911.ogg` decodes to a +4.05 dBFS float peak with 607 samples (0.57 %) over full scale, inherited from the source (347 over, +3.5 dB); `smg_burst` and `pistol_9mm` never exceed full scale. The existing `slash_1.ogg` already overshoots (+1.5 dB, 34 samples), so the pack has precedent.

---

## Testing Validation

**Execution:** all deterministic checks pass on re-run (V1-V12, V12 slash grep read from the diff).
**Missing:** a sim row with a `#stun` melee item (M1); any check of sound timing across the player's press and the enemy turn (S1, not deterministic in EfSim because the bridge's sound calls are no-ops).
**Quality Issues:** V3's "Catches" column claims it would detect stun weapons not stunning; the digest contains no stun-weapon row, so it cannot. V6's absolute -3 dB range rested on a wrong 0 dBFS-peak premise (volumedetect clamps); the executor correctly switched to float measurement.

---

## Documentation Audit

**Completeness:** melee.md, non-lethal.md, testing.md, rules.md, extending.md updated; CREDITS rows; sfx index [DONE] lines. EF Consumer Breakage items 1-3 done, 4 used for `#cut`, 5 not applicable (NE patches no other pack's `item_tags`). Complete.
**Accuracy:** matches the implementation. melee.md does not mention the enemy-reply timing change (S1), which is behaviour, not docs, to fix or record.
**Quality:** High.

---

## Source Hygiene

**Scope:** Diff only (`3c47ba0..8ef704a`, `.projex/` excluded)

| Rule | Location (symbol) | Quote | Severity |
|------|-------------------|-------|----------|
| — | — | No rule 1-5 violation in any added or modified comment | — |

**Rule 6 gaps** (non-obvious change, no rationale comment):
- `combat.json` → `defeated` hook body_fall spec — the literal `0.45` is chosen to equal the framework's hold-back for a press's second sound; the comment names the rejected plain id but not the coupling — Low.
- `combat.json` → melee and gun_butt actions — the deleted press `sound` leaves nothing at the action telling a maintainer not to re-add `"sound": "item"`; the rationale lives in `swing_hit`'s comment and docs/melee.md, which is acceptable — Informational.

**Rule 6 vacuity:** none. The `swing_hit` and `defeated` comments each name their constraint.

**Rationale promotion:** no walkthrough yet. docs/melee.md carries the melee-sound rationale; docs/rules.md the gun map. The gun-level choices (-3 dB, trims) live in sfx/index.txt [DONE] lines and the log, which is adequate for audio.

**Commit composition** (informational — fix forward, never rewrite history): 6 branch commits checked. Step commits keep `projex: step N - …` subjects (allowed for ephemeral commits). `Projex:` trailer 4/4 on commits that change files outside `.projex/` (steps 2-5); steps 1 and "complete" are doc-only and exempt. **Violations:** None.

**Trailer survival on `master`:** 6/30 recent commits carry a `Projex:` trailer; every landing commit in the sample (d221e22, ad9a932, 0d49eb4, 007622e, 12d58a6, 340cb18) has one, and the rest are doc-only projex commits. OK.

---

## Gap Analysis

### Promised But Not Delivered
| Promise | Status | Impact |
|---------|--------|--------|
| V3 catches stun weapons not stunning | Missing (no stun row in the sim) | Low (inspection confirms the reads) |
| "the two tuned shots sit about 3 dB under the heavy pistol" (log Deviations) | Partial: peak only | Medium (misleads J1 and close) |
| Unblocks the EF item-sound J1 with NE as consumer (plan Dependencies) | Partial | Low: J1's "a melee weapon with a pack sound plays it" case can no longer be heard through NE, whose melee plays no item sound |

### Undocumented Issues
| Issue | Severity | Affects |
|-------|----------|---------|
| S1 enemy-reply timing / dropped enemy punch | Medium-High | every melee exchange in a fight |
| Untuned `pistol_1911.ogg` overshoots full scale by 4 dB (0.57 % of samples) | Low | heavy handmade pistol, if Unity decodes to 16-bit |

### Unhandled Edge Cases
- Two body falls on channel `body_fall` from two different presses within a second: the newer stops the older at once (fade 0). Cosmetic.

---

## Quality Assessment

### Completeness: High
**Strengths:** every SC has fresh evidence; the migration was proven against the old engine, not asserted. **Gaps:** M1, S1 not anticipated.

### Correctness: Medium
**Works:** loading, mapping, outcome sounds, body_fall lateness: Yes.
**Bugs:** S1 — Severity: Medium-High.

### Code Quality: High
**Positive:** minimal, exact-anchor edits; CRLF kept; comments state constraints. **Tech Debt:** literal 0.45 coupled to an EF private constant — Low.

### Value Delivered: High
**Intended:** NE loads again; each pistol and the SMGs sound like themselves; melee sounds by tag. **Actual:** all three, pending J1. **Impact:** User: Positive.

---

## Open Findings

### Undocumented Discoveries
- Problems: S1. Evidence: `ExpeditionRun.Perform` plays the action's sound, runs `i.Body`, then `EnemyTurn()` in the same call, so the player's and the enemies' sounds share one frame of `GameSounds.Claim`. Before: a melee press claimed first (the game's `knife_stab`/`blunt_impact` or `punch`), so the enemy's plain attack sound played 0.45 s later. Now: (a) a `#cut` hit's slash is a spec, which never claims, so the enemy's first plain sound (`punch`, `whoosh`, `hammer_smash`, `combat_impact`, `pistol_fire`, `machine_gun`) claims "now" and plays on top of the slash; (b) a non-cut hit claims `punch`, so an enemy's `#blunt` hit in the same press, also `punch`, is dropped as a repeated id. Case (b) already happened for fists and gun butt; it is new for the pipe, crowbar, stun baton, tazer and stun gun. A player miss is unchanged (whoosh first, an enemy whoosh dropped, as before).
- Workarounds: the executor's measurement switch (astats float peaks) and the mono `pan` fix — both acceptable.

### Impact Analysis
- Downstream: EF item-sound J1 needs another consumer (or a test pack) for its melee-pack-sound case.
- Risks: S1 is heard on most melee turns against a fighting enemy — Likelihood: High.

### Improvements
- S1 fixes, cheapest first: (1) play the player's hit sound as a plain id that claims (loses the random slash pick, which the human asked for — not recommended); (2) give the enemy attack sounds a 0.45 s spec delay when they follow a player melee press in the same frame (needs a flag such as `run.swung` set in `start_swing` and cleared in the melee `after`, and specs for the plain enemy ids); (3) an EF feature letting a sound spec take part in the per-frame claim (framework change; per the project's content-driven-growth rule, justified only if the human hears the overlap at J1). At minimum, record S1 as a J1 listening item before close.
- S2: re-render `pistol_shot.ogg` about 2-3 dB lower (for example `volume=-5.5dB` from source) so it sits under the 1911 by loudness and peaks below full scale; re-render only, no JSON change.

---

## Stakeholder Impact

| Stakeholder | Promised | Reality | Impact |
|-------------|----------|---------|--------|
| Player (human) | NE loads; own gun shots; melee by tag | Delivered; melee exchanges overlap/drop enemy sounds (S1) | Positive, with an audible rough edge |
| EF item-sound J1 | NE as consumer | Gun cases testable; melee pack-sound case not | Neutral |

---

## Findings

### Critical (Must Address)
- None.

### Significant (Should Address)
- **S1 — enemy reply sounds now overlap the player's slash, and an enemy's blunt-hit punch is dropped after the player's punch-hit** (combat.json `swing_hit` + melee/gun_butt actions with no press sound; EF `ExpeditionRun.Perform` → `EnemyTurn` in the same frame; `GameSounds.Claim`). Undocumented regression not in Impact Analysis, docs or J1. → Patchable before close: at minimum add it to J1 and the walkthrough as a known issue; optionally fix via enemy-side delayed specs (Improvements 2). An EF claim feature waits on the human's J1 verdict.
- [PATCHED] via 2611220908-pistol-shot-level-and-fall-delay-comment-patch.md — **S2 — `pistol_shot` level vs the "tune this down a bit" intent** (`Sounds/pistol_shot.ogg`; log § Deviations "Steps 3/6, V6 gain range"). Literal SC3 met (-3 dB vs source; float peak +3.84 → +1.50 dBFS; clipped samples 1005 → 14, so the cut reduced clipping rather than causing it). But loudness: `pistol_shot` -8.2 LUFS, `pistol_1911` -8.0, `pistol_9mm` -12.9, `smg_burst` -13.6 (for scale `machine_gun` -17.0, `punch` -15.2). The tuned crack is as loud as the untuned heavy pistol, and the log's "about 3 dB under the heavy pistol" is true for peak, not loudness. Clipping risk itself is Low (14 of 97,152 samples, 0.014 %; `slash_1` already ships with 34). → Patchable before close: re-render at about -5.5 dB from source (one ffmpeg command, update the [DONE] line's "3 dB down"), or correct the log statement and leave the level to J1.

### Minor (Nice to Fix)
- **M1 — stun migration verified only by inspection**; V3's "Catches" claim is false because no sim row uses a `#stun` weapon (the `pack_baton` row is `non_lethal` without `stun`). → Record in the walkthrough; a `#stun` sim row is a later NE plan.
- [PATCHED] via 2611220908-pistol-shot-level-and-fall-delay-comment-patch.md — **M2 — literal `0.45` in the `defeated` hook is coupled to EF's private `LaterSoundDelay` without saying so in the comment.** → One clause in the comment (patchable).
- **M3 — EF item-sound J1's melee case cannot use NE any more** (NE melee plays no item sound). → Note in the walkthrough and in EF's J1 list.
- **M4 — `pistol_1911.ogg` overshoots full scale by 4 dB (607 samples), inherited from the source**; not asked to be tuned. → Leave for J1; a -2 to -4 dB trim would also even the pistols.

### Positive
- The executor caught the mono-to-stereo -3 dB upmix loss and the volumedetect clamp, both of which the plan missed.
- Old-engine equivalence was proven with a real baseline, and it reproduces from scratch.
- No install into the game; master and EF untouched; the human's untracked files intact.

---

## Recommendations

**Immediate:** before close, patch S1 (at least J1 + walkthrough known issue), S2 (re-render or correct the log line), M2.
**Future:** a `#stun` sim row (M1); decide on an EF sound-claim option only if J1 hears S1 as a problem.
**Process:** a plan that removes a press sound should list every sound that shares the press's frame (enemy turn included), since `Claim` order is per frame, not per actor.

---

## Final Verdict

**Status:** Accept with Conditions

**Overall Assessment:**
- Completeness: High
- Correctness: Medium
- Quality: High
- Value: High

**Conditions:**
- [x] S1 recorded as a J1 listening item and known issue in the walkthrough (fixing it is optional) — done in 2611220724-player-weapon-sounds-and-item-tags-migration-walkthrough.md § Known Issues; not fixed
- [x] S2: `pistol_shot.ogg` re-rendered lower, or the log's "3 dB under the heavy pistol" corrected to peak-only and the level left to J1
- [x] M1 and M3 recorded in the walkthrough — done in 2611220724-player-weapon-sounds-and-item-tags-migration-walkthrough.md § Known Issues (with M4)

**Sign-off:** Yes, with the conditions above — every deterministic claim reproduces, nothing is broken in game logic, and the remaining issues are audio judgment that the close can record or a one-line patch can fix.
