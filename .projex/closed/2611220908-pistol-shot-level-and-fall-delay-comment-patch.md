# Patch: pistol_shot level and fall-delay comment

> **Status:** Complete
> **Author:** Claude Opus 5.5 (patcher, orchestrated)
> **Parent:** 2611220852-player-weapon-sounds-and-item-tags-migration-audit.md
> **Related Projex:** 2611220724-player-weapon-sounds-and-item-tags-migration-plan.md, 2611220724-player-weapon-sounds-and-item-tags-migration-log.md
> **Directive:** Patch audit findings S2 (re-render `pistol_shot` so it sits clearly under `pistol_1911` by loudness, per the human's "tune this down a bit"; update its [DONE] line; correct the log's peak-vs-loudness claim) and M2 (say in the comment what the 0.45 delay is tied to). S1 is not fixed here (EF timing behaviour; walkthrough known issue + J1 item); M1/M3 are walkthrough notes; M4 waits for J1.
> **Source Plan:** 2611220724-player-weapon-sounds-and-item-tags-migration-plan.md (post-audit fixes)
> **Result:** Success

---

## Summary

The audit found that `pistol_shot` (the handmade pistol's shot, asked to be "tuned down a bit") was baked at -3 dB from source, which left it level with the untuned heavy pistol by loudness (-8.2 vs -8.0 LUFS); the log's "about 3 dB under the heavy pistol" was true of float peak only. It is re-rendered at -5.5 dB from the same source with the same trim and fade, now -10.7 LUFS: 2.7 LU under `pistol_1911` and 2.2 LU over `pistol_9mm`, with its float peak under full scale. The `defeated` hook's literal 0.45 s now says it copies EF's private `GameSounds.LaterSoundDelay`.

---

## Changes

### Sound file (main checkout, untracked)

**File:** `<repo-root>/Sounds/pistol_shot.ogg`
**Change Type:** Modified (re-rendered; gitignored, not committed)
**What Changed:**
- Rendered with the plan's command, gain changed from -3 dB to -5.5 dB:
  `ffmpeg -y -i sfx/freesound_community-single-pistol-gunshot-33-37187.mp3 -t 1.0 -ar 48000 -ac 2 -af "volume=-5.5dB,afade=t=out:st=0.8:d=0.2" -c:a libvorbis -q:a 4 Sounds/pistol_shot.ogg`
- The previous render is kept at `<scratchpad>/pistol_shot.before.ogg` (session scratch, not durable).

**Why:** "Tune this down a bit" is a loudness intent. -5.5 dB puts the crack clearly under the heavy pistol without dropping it below the 9mm, and removes its +1.5 dBFS overshoot.

| File | Integrated loudness | True peak (ebur128) | Float peak (astats) | RMS |
|------|--------------------|--------------------|--------------------|-----|
| pistol_shot before (-3 dB) | -8.2 LUFS | +1.5 dBFS | +1.50 dB | -13.44 dB |
| **pistol_shot after (-5.5 dB)** | **-10.7 LUFS** | **-0.9 dBFS** | **-0.89 dB** | **-15.91 dB** |
| pistol_1911 (unchanged) | -8.0 LUFS | +4.1 dBFS | +4.05 dB | -12.41 dB |
| pistol_9mm (unchanged) | -12.9 LUFS | -1.0 dBFS | -1.12 dB | -17.70 dB |
| smg_burst (unchanged) | -13.6 LUFS | -1.5 dBFS | -1.53 dB | -15.39 dB |

### Sound index (main checkout, untracked)

**File:** `<repo-root>/sfx/index.txt`
**Change Type:** Modified (gitignored, not committed)
**What Changed:**
- Line 67: `[DONE] Sounds/pistol_shot.ogg (3 dB down, cut to 1s), ...` -> `(5.5 dB down, cut to 1s)`. Still 205 lines, LF, no hook stub.

### Fall-delay comment

**File:** `ExpeditionFramework/combat.json`
**Change Type:** Modified (commit db9200c)
**What Changed:**
- The `defeated` hook's comment above the `body_fall` sound gains: the 0.45 s is the framework's wait for a press's held-back second sound (`GameSounds`' private `LaterSoundDelay`, not exposed to packs), so the fall lands where that sound would; change the two together.

**Why:** Audit M2: the literal was coupled to an EF private constant without saying so.

### Projex records

- Log: the Step 3 deviation's "about 3 dB under the heavy pistol" sentence is marked as true for peak only, with the loudness figures and the re-render; the Deviations entry's "pistol_shot still overshoots full scale" is marked superseded.
- Plan: `Partial Execution` header line; the mapping row and the [DONE]-line text are marked [PATCHED].
- Audit: S2 and M2 marked [PATCHED]; the audit document is committed with this patch (orchestrator-approved).

---

## Verification

**Method:** ebur128/astats on the renders; the plan's V1, V2, V3, V5, V6, V8, V9, V11 rerun on the worktree (EfSim from EF main 0022c86); V3's digest compared against a digest of the branch HEAD before the comment change (git archive), since a comment-only JSON change must not move behaviour.

**Result:**
```
pistol_shot.ogg: vorbis,48000,2 duration 1.000000; leading-silence count 0; max_volume -0.9 dB
V1 lint --strict: lint night_expeditions: 0 error(s), 31 warning(s)   (plan's expected line)
V2 run --runs 2000: ef-sim night_expeditions: all checks passed, exit 0
V3 run --runs 4000 --digest --tally: 197 lines, cmp against pre-patch HEAD digest exit 0; matched.py exit 0
V8 sound ids -> <repo-root>/Sounds/*.ogg: no MISSING
V9 index [DONE]/hit-line count: 6; index.txt 205 lines; ctx_search 0
V11 dotnet build -c Release into scratch InstallDir: 0 warnings, 0 errors; ne-install/ExpeditionFramework/rules.json exists
../../Mods/NightExpeditions listing (full-iso mtimes) unchanged before and after
```

**Status:** PASS

V6's absolute max_volume range (-3.6..-2.4 dB) stays unmet for pistol_shot (-0.9 dB), as already recorded in the log's Deviations: that range assumed 0 dB-peak sources.

---

## Impact on Related Projex

| Document | Relationship | Update Made |
|----------|-------------|-------------|
| 2611220852-...-audit.md | Parent (S2, M2) | S2 and M2 marked [PATCHED]; committed |
| 2611220724-...-plan.md | Source plan | Partial Execution line; pistol_shot mapping row and [DONE] text marked [PATCHED] |
| 2611220724-...-log.md | Execution log | Peak-vs-loudness claim corrected; overshoot note superseded |

---

## Notes

- Not done here, by orchestrator decision: S1 (enemy spec sounds overlap/drop against the player's melee sounds; EF spec sounds do not take part in per-frame claiming, pre-existing for enemy spec sounds) goes to the walkthrough as a known issue and a J1 listening item. M1 and M3 are walkthrough notes. M4 (`pistol_1911` overshoots full scale by about 4 dB, inherited from source) waits on J1; a -2 to -4 dB trim there would narrow the gap to `pistol_shot`, so re-check the ordering if it is trimmed.
- J1 should confirm by ear that `pistol_shot` now reads as lighter than the heavy pistol.
- Gotcha: the plan is CRLF; the context-mode hook stubs `file().text()`-style reads of large files, so edits went through a local Python exact-anchor script.
