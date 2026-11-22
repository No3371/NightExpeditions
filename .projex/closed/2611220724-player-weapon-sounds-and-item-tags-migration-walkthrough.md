# Walkthrough: Player Weapon Sounds and Item Tags Migration

> **Execution Date:** 2026-11-22
> **Completed By:** Claude Opus 5.5 (execute-projex, audit-projex, patch-projex and close-projex subagents of orchestrator)
> **Source Plan:** 2611220724-player-weapon-sounds-and-item-tags-migration-plan.md
> **Parent:** 2611220724-player-weapon-sounds-and-item-tags-migration-plan.md
> **Log:** 2611220724-player-weapon-sounds-and-item-tags-migration-log.md
> **Related Projex:** 2611220852-player-weapon-sounds-and-item-tags-migration-audit.md | 2611220908-pistol-shot-level-and-fall-delay-comment-patch.md | EF `.projex/closed/` 2611220519-item-tags-and-weapon-tags-walkthrough.md (§ Consumer Breakage), 2611220519-item-sound-walkthrough.md | 2611220215-enemy-attacks-and-fight-sounds-walkthrough.md
> **Duration:** execution 08:00 to 08:33 (about 35 min); audit 08:52, audit-fixes patch 09:08, close after
> **Result:** Success (J1 in-game listen pending, human; one known audio-timing issue, S1)

---

## Summary

NE loads on EF main again: `item_groups` became `item_tags` and the melee swing reads the framework's `stun` tag instead of the removed `stuns` stat, with lint and the 4000-run digest byte-identical to the old engine (EF 2516c4f). Four new oggs give the game's four pistols and the two SMGs their own shots through EF's per-item `item_stats` `sound`, and the player's melee blow now sounds like its outcome: a `#cut` hit plays `slash_1` or `slash_2` at random, every other hit punches, a miss only whooshes, and the press itself is silent. The audit accepted with conditions; S2 (pistol_shot too loud for "tune this down a bit") and M2 (the 0.45 s comment) were patched, and S1, M1, M3 and M4 are recorded below.

---

## Objectives Completion

| Objective | Status | Notes |
|-----------|--------|-------|
| NE loads on EF main (Problem 1) | Complete | `unknown section "item_groups"` gone; lint `0 error(s), 31 warning(s)` as before |
| Stun weapons still stun (Problem 2) | Complete | `item.#stun` for `stuns` and `soft`; verified by reading only (M1) |
| Docs and comments drop the `stuns` stat (Problem 3) | Complete | melee.md, non-lethal.md, testing.md, rules.json comment |
| Per-gun shots (Problem 4) | Complete | 6 `item_stats` entries; J1 pending |
| Player melee sound by outcome (Problem 5) | Complete, with known issue | Spec met for the player's blow; enemy reply sounds in the same press overlap or drop (S1) |

---

## Execution Detail

> **NOTE:** Derived from `git log`/`git diff master..projex/2611220724-player-weapon-sounds-and-item-tags-migration` and the execution log. Differences from the plan are called out.

### Step 1: Worktree and old-engine baseline

**Planned:** worktree; old-engine (EF 2516c4f, via `git archive` into scratch) lint, run, digest and `matched.py` baseline on unmigrated NE; EF-main lint to show the break.

**Actual:** as planned. Baseline: lint `0 error(s), 31 warning(s)`; `run --runs 2000` all checks passed; digest 197 lines; `matched.py` exit 0. EF main on the unmigrated tree: `ERROR ... unknown section "item_groups"`, 1 error, 80 warnings.

**Deviation:** None. **Files Changed:** none (commit a31ab8e is log-only).

### Step 2: Migrate to item_tags and the stun tag

**Planned:** rename the section; `item.stuns` → `item.#stun` (2×); comments.

**Actual:** as planned, through a local python exact-anchor editor (CRLF kept). V1 lint diff empty, V2 passed, V3 digest `cmp` identical, `matched.py` exit 0; V4 `0 1 0 0 6 2` (the 6 docs mentions went in Step 5).

**Deviation:** the melee success comment became two lines, shifting later combat.json line numbers by one (anchors were exact strings, no effect).

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | Line 3 `"item_tags"`; line 26 comment "reads tags, never item ids" |
| `ExpeditionFramework/combat.json` | Modified | Yes | Lines 247-249 (melee success): comment names the framework's `stun` tag; `"stuns": "item.#stun", "soft": "item.#non_lethal \|\| item.#stun"` |

### Step 3: Sound files, credits, index

**Planned:** four ffmpeg renders into the main checkout's `Sounds/`; two CREDITS.md rows; `sfx/index.txt` [DONE] and punch/slash lines.

**Actual:** `Sounds/pistol_9mm.ogg` (1.489 s), `pistol_shot.ogg` (1.000 s), `pistol_1911.ogg` (1.100 s), `smg_burst.ogg` (1.250 s), all `vorbis,48000,2`, no leading silence. CREDITS.md rows after `pistol_cock.ogg`. `sfx/index.txt` 4 inserts and 2 replacements (205 lines). `Sounds/` and `sfx/` are gitignored and exist only in the main checkout, so they are not in the landing commit.

**Deviation:** pistol_9mm re-rendered with `pan=stereo|c0=c0|c1=c0` (the plan's `-ac 2` lost another 3 dB in the mono upmix). The V6 absolute level range was not met because the sources overshoot 0 dBFS (see Deviations 1, 2). After the audit, pistol_shot was re-rendered at −5.5 dB (patch).

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `CREDITS.md` | Modified | Yes | Lines 21-22: the three pistol files (one row, three URLs) and `smg_burst.ogg` |
| `Sounds/{pistol_9mm,pistol_shot,pistol_1911,smg_burst}.ogg` | Created (untracked) | Yes | main checkout only |
| `sfx/index.txt` | Modified (untracked) | Yes | main checkout only; line 67 later changed to "5.5 dB down" by the patch |

### Step 4: Map gun shots and melee hit sounds

**Planned:** six gun `sound` entries; melee and gun_butt lose their press sound; `swing_hit` plays the outcome sound from a `cut` param; `body_fall` a delayed spec.

**Actual:** as planned.

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `ExpeditionFramework/rules.json` | Modified | Yes | Lines 38-46: `gsx_snub_revolver` comma, two-line comment, `printed_gun`/`glock_receiver` → `pistol_9mm`, `handmade_pistol` → `pistol_shot`, `heavy_handmade_pistol` → `pistol_1911`, `smg`/`gsx_compact_smg` → `smg_burst` |
| `ExpeditionFramework/combat.json` | Modified | Yes | Lines 57-65 `swing_hit`: `"cut": 0` param, comment, `cond` (arg.cut → slash_1/slash_2 spec, else plain `punch`); melee action's `"sound": "item", "sound_else": ...punch` removed; line 249 passes `"cut": "item.#cut"`; gun_butt's `"sound": ...punch` removed; lines 402-406 `defeated`: `body_fall` spec with `"delay": 0.45, "channel": "body_fall"` and comment |

**Verification:** V1-V3 unchanged from baseline; V7 `items 22 mismatches 0`; V8 no MISSING over 48 ids; V12 `1 0 1 1 1 0`.

### Step 5: Docs

**Planned:** stun-tag wording, gun and melee sound paragraphs.

**Actual:** as planned; V10 `1 1 1 1 1`, V4 `0 1 0 0 0 2`.

**Deviation:** extending.md's link moved to its own continuation line (wrap only).

**Files Changed (ACTUAL):**
| File | Change Type | Planned? | Details |
|------|-------------|----------|---------|
| `docs/melee.md` | Modified | Yes | Line 18 `stun` tag; lines 20-23 new "A blow that lands sounds like the weapon" paragraph; table rows 44, 45, 48 `stuns` → `stun` |
| `docs/non-lethal.md` | Modified | Yes | Lines 3-4 "tagged `non_lethal` or `stun`" |
| `docs/testing.md` | Modified | Yes | Line 28 "but not `stun`" |
| `docs/rules.md` | Modified | Yes | Lines 34-36 § Ammo: per-pistol shot bullet |
| `docs/extending.md` | Modified | Yes | Lines 68-69 `cut` tag bullet |

### Step 6: Full suite and scratch build

**Actual:** V1-V12 on the final tree (V6 level range excepted, Deviation 2). V11: `dotnet build` into a scratch InstallDir, 0 warnings, 0 errors; `../../Mods/NightExpeditions` mtimes unchanged.

### Step 7 (post-plan): Audit and audit-fixes patch

**Actual:** audit 2611220852 (Accept with Conditions: S1, S2, M1-M4). Patch 2611220908 fixed S2 (pistol_shot re-rendered at −5.5 dB from source: −10.7 LUFS, under pistol_1911 at −8.0 and over pistol_9mm at −12.9; peak −0.9 dBFS; [DONE] line "5.5 dB down") and M2 (commit db9200c: the `defeated` comment ties the 0.45 s to EF's private `GameSounds.LaterSoundDelay`). V1-V3, V5, V6, V8, V9, V11 re-run: unchanged.

---

## Complete Change Log

> **Derived from:** `git diff --numstat master..projex/2611220724-player-weapon-sounds-and-item-tags-migration`.

### Files Created
| File | Purpose | Lines | In Plan? |
|------|---------|-------|----------|
| `.projex/closed/2611220908-pistol-shot-level-and-fall-delay-comment-patch.md` | audit-fixes patch record | 100 | No (post-audit) |
| `.projex/2611220852-...-audit.md` (moved to closed/ at close) | audit | 228 | No (post-plan) |
| `.projex/2611220724-player-weapon-sounds-and-item-tags-migration-log.md` (moved to closed/ at close) | execution log | 110 | Yes |

### Files Modified
| File | Changes | Lines Affected | In Plan? |
|------|---------|----------------|----------|
| `ExpeditionFramework/combat.json` | stun tag reads, outcome sounds, silent presses, delayed body_fall | +16 −7; 57-65, 243-249, 262, 401-406 | Yes |
| `ExpeditionFramework/rules.json` | `item_tags`, comment, six gun sounds | +11 −3; 3, 26, 38-46 | Yes |
| `docs/melee.md` | stun tag, melee-sound paragraph, table | +9 −4 | Yes |
| `docs/non-lethal.md` | stun tag | +2 −2 | Yes |
| `docs/testing.md` | stun tag | +1 −1 | Yes |
| `docs/rules.md` | gun-shot bullet | +3 | Yes |
| `docs/extending.md` | `cut` bullet | +2 | Yes |
| `CREDITS.md` | two rows | +2 | Yes |
| `.projex/2611220724-player-weapon-sounds-and-item-tags-migration-plan.md` | status, Log, Partial Execution, [PATCHED] marks; at close Completed/Walkthrough | +5 −3 | Yes |

Untracked, main checkout only: `Sounds/` 4 new oggs (pistol_shot re-rendered by the patch), `sfx/index.txt`.

### Files Deleted
None.

### Planned But Not Changed
None.

---

## Success Criteria Verification

| Criterion | Method | Result | Evidence |
|-----------|--------|--------|----------|
| SC1 rename and `item.#stun` | V4 | Pass | `0 1 0 0 0 2` |
| SC2 old-engine equivalence after Step 2 | V1-V3 | Pass | lint diff empty, 31 warnings; digest `cmp` identical (197 lines); matched.py 0. Reproduced from scratch by the audit |
| SC3 four oggs, trims, gain | V5, V6 | Pass with deviation | format, durations, no lead-in pass; gain is relative to source (−3 dB 9mm, −5.5 dB gunshot-33 after the patch), not the V6 absolute range |
| SC4 resolver | V7 | Pass | `items 22 mismatches 0` |
| SC5 ids have files | V8 | Pass | no MISSING, 48 ids |
| SC6 credits and index | V9 | Pass | `2`; `6`; `205`; no stub text |
| SC7 docs | V4, V10 | Pass | `1 1 1 1 1`; no `stuns` in docs |
| SC8 unchanged after Step 4, builds | V1-V3, V11 | Pass | identical digest; build 0 warnings, 0 errors; game Mods folder untouched |
| SC9 press silent, outcome sounds | V12 | Pass | `1 0 1 1 1 0`; J1 pending |

**Overall:** 9/9 deterministic criteria pass (SC3 with the level deviation). J1 (in game) is the human's.

---

## Deviations from Plan

### Deviation 1: pistol_9mm mono upmix
- **Planned:** `-ac 2 -af volume=-3dB`.
- **Actual:** `-af "pan=stereo|c0=c0|c1=c0,volume=-3dB"`.
- **Reason:** ffmpeg's mono→stereo upmix took another 3 dB (−5.9 dB total).
- **Impact:** the intended −3 dB. **Recommendation:** plans that render a mono source should say how it becomes stereo.

### Deviation 2: V6 absolute level range
- **Planned:** max_volume −3.6 to −2.4 dB.
- **Actual:** pistol_9mm −1.1 dB; pistol_shot 0.0 dB at execution, −0.9 dB after the patch.
- **Reason:** the plan measured source peaks with volumedetect, which clamps at full scale; astats float peaks are 9mm +1.75, gunshot-33 +3.84, 1911 +3.51, fnp90 −1.74 dB. The gain was kept relative to source.
- **Impact:** none on SC3's "below source". **Recommendation:** measure levels with astats and ebur128 (loudness), not volumedetect.

### Deviation 3: pistol_shot at −5.5 dB, not −3 dB (patch)
- **Reason:** audit S2: at −3 dB it was as loud as the untuned 1911 by loudness (−8.2 vs −8.0 LUFS), which does not "tune down a bit". The log's "about 3 dB under the heavy pistol" was true of peak only and is marked corrected in the log.

---

## Issues Encountered

### Issue 1: context-mode hook stubs reads (log damage)
- **Description:** the log was appended by read-then-rewrite in the REPL; past the hook's size limit the read came back as a stub, so commits b8c2d25 and 1474e40 hold a log missing its header and Steps 1-3. `edit()` failed on a stub the same way (file untouched).
- **Severity:** Medium (records only). **Resolution:** log reassembled from the Step 3 commit's copy plus the intact entries in the completion commit; all edits through a local python exact-anchor script. Squash leaves only the repaired log on master.
- **Prevention:** append with `cat >>`; never write back text read through the hook; check `grep -c ctx_search` and `wc -l`.

### Issue 2: V8 printed every id as MISSING
- **Resolution:** the shell template quoted the path twice; rerun with the path in a variable.

### Issue 3: `lint --strict` exits 1 on warnings
- **Resolution:** the checks read the summary line; 31 warnings before and after.

---

## Known Issues (from the audit)

### S1: enemy reply sounds overlap or drop against the player's melee sounds (not fixed)
- **What:** EF `ExpeditionRun.Perform` plays the action's sound, runs the body, then `EnemyTurn()` in the same call, so the player's and the enemies' sounds share one frame of `GameSounds.Claim`. EF sound specs do not take part in that per-frame claiming. Before this change the melee press sound claimed first, so the enemy's plain attack sound came 0.45 s later. Now: (a) a `#cut` hit's slash is a spec, so it never claims, and the enemy's first plain sound (`punch`, `whoosh`, `hammer_smash`, `combat_impact`, `pistol_fire`, `machine_gun`) plays on top of the slash; (b) a non-cut hit claims `punch`, so an enemy's `#blunt` hit in the same press, also `punch`, is dropped as a repeated id. (b) already happened for fists and the gun butt; it is new for the pipe, crowbar, stun baton, tazer and stun gun. A miss is unchanged.
- **Severity:** Medium-High, audio only; no game logic is affected.
- **J1 listening item:** in a fight with an enemy who fights back, hit with a knife or machete and listen for the enemy's reply landing on the slash; hit with a pipe or crowbar against a blunt enemy and listen for the enemy's punch going missing.
- **Fix options (audit, cheapest first):** (1) play the player's hit as a plain id that claims (loses the random slash pick the human asked for; not recommended); (2) NE-side: give enemy attack sounds a 0.45 s spec delay when they follow a player melee press (a run flag set in `start_swing`); (3) **possible EF follow-up:** let a sound spec take part in the per-frame claim. Per the content-driven-growth rule, only if the human hears the overlap at J1 and finds it a problem.

### M1: stun path verified by reading only
- No sim row swings a `#stun` weapon (`pack_baton` is `non_lethal` without `stun`), so V3's "catches stun weapons not stunning" could not fire. The audit confirmed by inspection that EF main.json tags tazer, stun_baton and stun_gun `stun` and that `item.#stun` is the same read as the working `item.#non_lethal`. A `#stun` sim row is a later NE plan.

### M3: EF item-sound J1 melee case no longer reachable through NE
- NE melee plays no item sound (the press is silent), so EF's item-sound J1 case "a melee weapon with a pack sound plays it" cannot be heard through NE. The gun cases can. That case needs another consumer or a test pack; EF's J1 list should say so.

### M4: pistol_1911 overshoots full scale
- `Sounds/pistol_1911.ogg` peaks about +4 dBFS (607 samples, 0.57 %), inherited from the untuned source. Left to J1: a −2 to −4 dB trim would also narrow its gap to pistol_shot, so re-check the pistol ordering if it is trimmed.

---

## Key Insights

**Rationale promoted:** docs/melee.md (melee sound by outcome, silent press), docs/rules.md (per-pistol shots), the `swing_hit` and `defeated` comments in combat.json (including the 0.45 s tie to EF's `LaterSoundDelay`), and the rules.json gun-sound comment, all during execution and patch. Audio levels live in `sfx/index.txt` [DONE] lines. None further at close.

### Lessons Learned

1. **Removing a press sound changes the whole frame's sound order**
   - Context: S1.
   - Insight: `GameSounds.Claim` is per frame, not per actor; the enemy turn runs in the player's press.
   - Application: a plan that moves or removes a sound lists every sound that shares its frame, enemy turn included.
2. **Peak is not loudness**
   - Context: S2 and Deviation 2.
   - Insight: volumedetect clamps at 0 dBFS; "tune down" is a loudness intent, checked with ebur128.
   - Application: compare a re-render with its siblings by integrated loudness.

### Pattern Discoveries

1. **Outcome sounds in the swing template**
   - Observed in: `swing_hit`/`swing_miss`, mirroring `enemy_hit_sound`/`enemy_miss_sound`.
   - Description: the action plays nothing; the hit or miss branch plays the sound, picked by tag.
   - Reuse potential: a zap for `#energy` or a stab for `#pierce` is one more `cond` case before the punch fallback.

### Gotchas / Pitfalls

1. **A sound spec skips the hold-back** — a delayed fall after a spec slash needs its own `delay` (now tied by comment to `LaterSoundDelay`).
2. **Mono sources lose 3 dB in `-ac 2`** — use an explicit `pan`.
3. **The context-mode hook stubs `file().text()`, `edit()` and large shell output** — read with small `sed -n` ranges; edit from disk with a local script.

### Technical Insights

- EfSim's KitBridge sound calls are no-ops, so no sound change can show in a digest; sound work is checked by greps, the resolver script and J1.
- `item_stats` `sound` for a gun not installed (`gsx_compact_smg`) is harmless to lint.

---

## Recommendations

### Immediate Follow-ups
- [ ] J1 (human, in game after a normal install once the game is closed): each mapped pistol's shot; the whole SMG burst with shell drops after; revolver and Gunsmith pistols keep the game's sound; cut hits slash (both heard), other hits punch, misses whoosh only, nothing on the press; falls about 0.45 s after the blow; pistol_shot lighter than the 1911 and above the 9mm; **S1** overlap and dropped enemy punch.
- [ ] EF: note in the item-sound J1 list that its melee pack-sound case cannot use NE (M3).

### Future Considerations
- S1 fix, NE-side delayed enemy specs or the EF claim option, if J1 hears it.
- A `#stun` sim row (M1).
- pistol_1911 trim (M4), from J1.
- Gunsmith pistols' shots (one `item_stats` line each) once heard.
- A zap for the tazer and stun gun, if a source is found.

### Plan Improvements
- Measure source levels with astats/ebur128 and state the loudness target.
- Impact analysis for a sound change should walk the full frame (player action, enemy turn, hooks).
- A "Catches" column claim should name the sim row that would catch it.

---

## Related Projex Updates

### Documents to Update
| Document | Update Needed |
|----------|---------------|
| 2611220724-player-weapon-sounds-and-item-tags-migration-plan.md | Completed and Walkthrough fields; moved to closed/ |
| 2611220724-player-weapon-sounds-and-item-tags-migration-log.md | Status already Complete; moved to closed/ |
| 2611220852-player-weapon-sounds-and-item-tags-migration-audit.md | Conditions ticked with this walkthrough; moved to closed/ |
| 2611220908-pistol-shot-level-and-fall-delay-comment-patch.md | Born closed; nothing |
| EF 2611220519-item-sound-walkthrough.md (other repo) | Not edited here; M3 note is an EF follow-up |

### New Projex Suggested
| Type | Description |
|------|-------------|
| Plan (NE, after J1) | S1 fix if heard as a problem; `#stun` sim row |
| Plan (EF, only if J1 asks) | sound specs that take part in the per-frame claim |

---

## Appendix

### Commits on the ephemeral branch
```
e1025dc projex(patch): add patch doc - pistol-shot-level-and-fall-delay-comment
db9200c fix(combat): tie the fall delay comment to EF's second-sound wait
8ef704a projex: complete player-weapon-sounds-and-item-tags-migration
1474e40 projex: step 5 - document the stun tag and weapon sounds
b8c2d25 projex: step 4 - map gun shots and melee hit sounds
1800227 projex: step 3 - credit the four gun sounds
832a731 projex: step 2 - migrate to item_tags and the stun tag
a31ab8e projex: step 1 - worktree and old-engine baseline
```

### Sound levels after the patch
| File | Integrated loudness | Float peak |
|------|--------------------|-----------|
| pistol_1911 | −8.0 LUFS | +4.05 dB |
| pistol_shot | −10.7 LUFS | −0.89 dB |
| pistol_9mm | −12.9 LUFS | −1.12 dB |
| smg_burst | −13.6 LUFS | −1.53 dB |
