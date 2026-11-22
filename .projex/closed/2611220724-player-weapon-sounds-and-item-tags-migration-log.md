# Execution Log: Player Weapon Sounds and Item Tags Migration

> **Status:** Complete
> **Started:** 20261122 08:00
> **Repo Root:** E:/SteamLibrary/steamapps/common/Probably Stolen/Modding/NightExpeditions (redacted to repo-relative below: `.`)
> **Plan File:** .projex/2611220724-player-weapon-sounds-and-item-tags-migration-plan.md
> **Parent:** 2611220724-player-weapon-sounds-and-item-tags-migration-plan.md
> **Base Branch:** master
> **Worktree Path:** NightExpeditions/.projexwt/2611220724-player-weapon-sounds-and-item-tags-migration

## Pre-Check Results
```
PASS  Plan is committed (69843fd projex: add plan - player-weapon-sounds-and-item-tags-migration)
WARN  Working tree has 6 uncommitted change(s)
PRE-CHECK PASSED
```
The WARN is the human's untracked `.projex/*imagine*.md`, `*eval*.md` and `art-reference/` (never staged); worktree mode leaves them alone. Plan status set to In Progress on master (3c47ba0).

## Steps

### 20261122 08:07 - Step 1: Worktree and old-engine baseline
**Action:** `git status --porcelain` on master: only the human's 5 untracked `.projex/*imagine*/*eval*` docs and `art-reference/`. Worktree created with `projex-worktree` on branch `projex/2611220724-player-weapon-sounds-and-item-tags-migration`. Old engine: `git -C <EF> archive 2516c4f | tar -x -C <scratch>/ef-old` (no EF worktree). From `<scratch>/ef-old`: EfSim `lint <work-root> --strict`, `run --runs 2000`, `run --runs 4000 --digest --tally`; `tools/matched.py sim.json digest-before.txt`. From `<EF>` (main 0022c86): `lint <work-root> --strict` on the unmigrated tree.
**Result:**
- lint-before.txt tail: `lint night_expeditions: 0 error(s), 31 warning(s)` (EfSim exit 1 under --strict because of warnings; same on every lint run).
- run-before.txt tail: `ef-sim night_expeditions: all checks passed` (exit 0).
- digest-before.txt: 197 lines (exit 0). matched-before.txt: `0`.
- lint-unmigrated.txt: `ERROR night_expeditions/ExpeditionFramework/rules.json: unknown section "item_groups"; tags for sets of items go in "item_tags"`; `lint night_expeditions: 1 error(s), 80 warning(s)`; `grep -c item_tags` = 50 (>= 1).
**Status:** Success

### 20261122 08:14 - Step 2: Migrate to item_tags and the stun tag
**Action:** Edited `ExpeditionFramework/rules.json` (`"item_groups"` → `"item_tags"`; comment "reads the tag or the stuns stat" → "reads tags") and `ExpeditionFramework/combat.json` (melee success comment rewritten over two lines; `"stuns": "item.#stun", "soft": "item.#non_lethal || item.#stun"`) with a local python exact-anchor script (each anchor asserted unique; CRLF kept). Ran V1–V4 from `<EF>` (main 0022c86).
**Result:**
- V1: `diff` of lint (summary line excluded) vs old-engine baseline empty; tail `lint night_expeditions: 0 error(s), 31 warning(s)`.
- V2: `ef-sim night_expeditions: all checks passed`, exit 0.
- V3: `cmp digest-before.txt digest-step2.txt` exit 0 (byte-identical, 197 lines); matched.py exit 0 = baseline.
- V4: `0 1 0 0 6 2` — the `6` is the docs `stuns` mentions Step 5 removes; the JSON checks are as expected.
- Verified by self (deterministic evidence: SC1 and SC2 met; A1 holds).
**Status:** Success

### 20261122 08:18 - Step 3: Sound files, credits, index
**Action:** In `<repo-root>` ran the four ffmpeg renders from the plan (ImageMagick-bundled ffmpeg with libvorbis; output names `Sounds/pistol_9mm.ogg`, `pistol_shot.ogg`, `pistol_1911.ogg`, `smg_burst.ogg`; none existed before). Re-rendered `pistol_9mm.ogg` with `-af "pan=stereo|c0=c0|c1=c0,volume=-3dB"` (see Deviations). Inserted the two CREDITS.md rows after the `pistol_cock.ogg` row and edited `sfx/index.txt` with a local python script that read the file from disk, asserted each anchor (source URL line + intent line; punch/slash DONE lines) matched once, kept `index.txt.bak`, and preserved each line's own ending; the backup was deleted after V9 passed.
**Result:**
- V5: all four `vorbis,48000,2`; durations 1.489 / 1.000 / 1.100 / 1.250 s (limits 1.55 / 1.05 / 1.15 / 1.30).
- V6 leading silence: `0 0 0 0` (no leading silence at -40 dB / 0.05 s).
- V6 gain: plan range (max_volume -3.6..-2.4 dB) not met: pistol_9mm `-1.1 dB`, pistol_shot `0.0 dB`. Cause: the sources are not 0 dB peak as the plan measured with volumedetect (which clips at full scale); astats float peaks are 9mm +1.75 dB, gunshot-33 +3.84 dB, 1911 +3.51 dB, fnp90 -1.74 dB. The baked gain is -3 dB relative to the source (astats): 9mm peak +1.75 → -1.12, RMS -14.48 → -17.70 (-3.2 dB); gunshot-33 peak +3.84 → +1.50 (the 1 s cut, resampled 24→48 kHz). The untouched 1911 renders at +4.05 dB float peak, so the two tuned shots sit about 3 dB under the heavy pistol by float peak. [Corrected by 2611220908-pistol-shot-level-and-fall-delay-comment-patch.md: that holds for peak only. By loudness (ebur128 integrated) this render put pistol_shot at -8.2 LUFS against pistol_1911 -8.0 LUFS, level with the untuned heavy pistol, which does not meet "tune this down a bit"; pistol_9mm is -12.9 LUFS. pistol_shot was re-rendered at -5.5 dB from source: -10.7 LUFS, peak -0.9 dBFS.] Accepted as SC3's "3 dB below source"; V6's absolute range rested on the 0 dB-peak premise.
- V9: `2`; `6`; `205`; `ctx_search` 0 in both files. `diff index.txt.bak index.txt` showed exactly the 4 inserts and 2 replacements.
**Status:** Success

### 20261122 08:24 - Step 4: Map gun shots and melee hit sounds
**Action:** rules.json: `gsx_snub_revolver` entry gets a trailing comma, then the two-line comment and six `item_stats` sound entries (printed_gun, glock_receiver → pistol_9mm; handmade_pistol → pistol_shot; heavy_handmade_pistol → pistol_1911; smg, gsx_compact_smg → smg_burst). combat.json: `swing_hit` params gain `"cut": 0` and its `do` opens with the comment and the `cond` (arg.cut → slash_1/slash_2 spec, else plain punch); melee action's `"sound": "item", "sound_else": "night_expeditions:punch",` line deleted; melee success passes `"cut": "item.#cut"`; gun_butt's `"sound": "night_expeditions:punch",` line deleted; `defeated` body_fall becomes a spec with `"delay": 0.45, "channel": "body_fall"` and the new three-line comment. Same local python exact-anchor editor (CRLF kept). Created `<scratch>/check_item_sounds.py` by extracting the plan's Appendix code block verbatim from the plan file.
**Result:**
- V1: lint diff vs baseline empty; `lint night_expeditions: 0 error(s), 31 warning(s)`.
- V2: `ef-sim night_expeditions: all checks passed`, exit 0.
- V3: `cmp digest-before.txt digest-step4.txt` exit 0; matched.py exit 0 = baseline. A2 and A5 hold.
- V7: `items 22 mismatches 0`, exit 0 (six guns map as § Sound Map; revolver, shotgun, gsx_service_10 and all 13 melee weapons resolve to the game's).
- V8: no MISSING over the 48 distinct `night_expeditions:` ids (first attempt printed every id MISSING because the shell template quoted the path twice; rerun with the path in a shell variable).
- V12: `1 0 1 1 1 0`.
- Self-verified the diff: gun_butt calls `swing_hit` with no `cut` → default 0 → punch; the shoot action keeps the only `"sound": "item"`; `delay`/`channel` are documented sound-spec keys (EF docs/effects.md).
**Status:** Success

### 20261122 08:27 - Step 5: Docs
**Action:** Local python script (anchors asserted unique, CRLF kept, new prose wrapped at 120 columns with textwrap) edited docs/melee.md (stun-weapon sentence → "carry the framework's `stun` tag and NER's `non_lethal` tag"; new "A blow that lands sounds like the weapon…" paragraph before "Curated numbers go in any pack's"; 6 table cells `stuns` → `stun` on the tazer, stun baton and stun gun rows), docs/non-lethal.md (:3-4 rewrapped as "tagged `non_lethal`" / "or `stun` (tazer, …"), docs/testing.md (:28 "but not `stun`"), docs/rules.md (§ Ammo pistol/SMG shot bullet before the pistol-fallback bullet), docs/extending.md (§ Items: no patch needed, `cut`-tag bullet after the `makeshift` bullet; then moved the link to its own continuation line to match the neighbouring bullets).
**Result:**
- V10: `1 1 1 1 1`; `ctx_search` 0 in all five docs; all still CRLF.
- V4: `0 1 0 0 0 2` (docs `stuns` mentions now 0).
- `git diff --stat docs`: 5 files, 17 insertions, 7 deletions.
**Status:** Success

### 20261122 08:33 - Step 6: Full suite and scratch build
**Action:** Ran V1–V12 on the final tree (EfSim from `<EF>` main 0022c86); `<scratch>/check_item_sounds.py` is the plan's Appendix verbatim (created in Step 4). V11: `dotnet build NightExpeditions.csproj -c Release -p:InstallDir=<scratch>/ne-install/ -p:GameManaged=<Probably Stolen>/Probably Stolen_Data/Managed/` (and once more with `-tl:off -v:m` to read the summary, which the SDK prints in zh-TW).
**Result:**
- V1: lint diff vs old-engine baseline empty; `lint night_expeditions: 0 error(s), 31 warning(s)`.
- V2: `ef-sim night_expeditions: all checks passed`, exit 0.
- V3: `cmp digest-before.txt digest-final.txt` exit 0; matched.py exit 0 = matched-before.txt (0).
- V4: `0 1 0 0 0 2`.
- V5: `vorbis,48000,2` ×4; 1.489 / 1.000 / 1.100 / 1.250 s.
- V6: leading silence `0 0 0 0`; max_volume pistol_9mm -1.1 dB, pistol_shot 0.0 dB, outside the plan's -3.6..-2.4 range; accepted as a deviation (see Deviations: the sources overshoot full scale; the gain is -3 dB relative to source).
- V7: `items 22 mismatches 0`, exit 0.
- V8: no MISSING (48 distinct ids checked).
- V9: `2`; `6`; `205`; stub-marker grep 0 / 0.
- V10: `1 1 1 1 1`; stub-marker grep 0 ×5.
- V11: exit 0, "0 個警告 / 0 個錯誤" (0 warnings, 0 errors); `<scratch>/ne-install/ExpeditionFramework/rules.json` exists. `../../Mods/NightExpeditions` listing (mtimes) identical before and after.
- V12: `1 0 1 1 1 0`.
- Judgment checks J1 (in-game listen) and the dice-sound cut-short check remain for the user; nothing was installed into the game.
**Status:** Success

## Completion
- **Success criteria:** SC1 met (V4). SC2 met (V1–V3 after Step 2). SC3 met with deviation: files, format, trims and lead-in pass; the two tuned shots are 3 dB below their sources by float peak/RMS, but their absolute max_volume is not -3 dB (the sources overshoot 0 dBFS). SC4 met (V7). SC5 met (V8). SC6 met (V9). SC7 met (V4, V10). SC8 met (V1–V3, V11 after Step 4). SC9 met (V12); J1 pending.
- **Spec compliance:** re-read EF docs/effects.md sound-spec keys (`delay`, `channel` documented) and the plan § Sound Map; every mapped gun and the melee outcome sounds match. Open by design: J1 (user, in game).
- **Quality review:** diffs reviewed per step; comments describe present behaviour, name no projex artifacts, and carry their rationale (body_fall delay: a plain id is rejected because a slash spec is not held back). CRLF preserved in every edited source and doc. No dead code.
- **Cleanup:** removed worktree `bin/` and `obj/` (build output), `<scratch>/ne-install/` and `<scratch>/ef-old/`. `sfx/index.txt.bak` removed in Step 3. Kept `<scratch>` text outputs (lint/run/digest before/after) and `check_item_sounds.py` as evidence. Worktree `git status --porcelain --ignored` empty; EF repo status empty; master shows only the human's untracked files.

## Deviations
- **Step 3, pistol_9mm render:** the plan's command (`-ac 2 -af volume=-3dB`) on the mono 9mm source lost a further 3 dB in ffmpeg's automatic mono→stereo upmix (centre mix level), giving -5.9 dB against the source. Re-rendered with `-af "pan=stereo|c0=c0|c1=c0,volume=-3dB"` so the gain is the plan's -3 dB (peak +1.75 → -1.12 dB, RMS -14.48 → -17.70 dB). The other three sources are stereo and unaffected.
- **Steps 3/6, V6 gain range:** the plan's expectation (max_volume -3.6..-2.4 dB) assumed sources at 0 dB peak; that figure came from volumedetect, which clips at full scale. Float peaks (astats) are 9mm +1.75, gunshot-33 +3.84, 1911 +3.51, fnp90 -1.74 dB. Kept the -3 dB-relative gain that the plan's commands and SC3 ("3 dB below source") specify rather than normalising to -3 dBFS (which would cut gunshot-33 by about 6.8 dB, more than "a bit"). Result: pistol_9mm -1.1 dB, pistol_shot 0.0 dB max_volume; pistol_shot still overshoots full scale (+1.5 dB float), as its untouched source and the 1911 render (+4.05 dB) do. [Superseded by 2611220908-pistol-shot-level-and-fall-delay-comment-patch.md: pistol_shot is now -5.5 dB from source, -10.7 LUFS, float peak -0.9 dBFS (no overshoot), max_volume -0.9 dB.] If J1 finds clipping or the level wrong, re-render only.
- **Step 5, extending.md bullet wrap:** textwrap split the link text across lines; moved `[Melee weapons](melee.md)` to its own continuation line to match the neighbouring bullets. Wording unchanged.
- Line numbers in combat.json shifted by one after Step 2 (the melee comment became two lines); anchors were exact strings, so no effect.

## Issues Encountered
- The REPL `edit()` helper reads files through the context-mode hook, which returned a stub, so its first anchor failed (file untouched). All source/doc edits went through a local python script that reads bytes from disk and asserts each anchor occurs once.
- **Log damage and repair:** this log was appended by read-then-rewrite in the REPL. Once it passed the hook's size threshold, the read returned a stub, so the Step 4 commit (b8c2d25) and Step 5 commit (1474e40) stored a log missing the header and Steps 1–3, with a stub line in their place. The Step 4 and Step 5 entries themselves were written intact. Repaired in the completion commit by reassembling, with shell only: the Step 3 commit's log (1800227, intact, 47 lines) + the Step 4/5 entries from 1474e40 + this Step 6/completion text, then appended with `cat >>`. The step file changes were unaffected.
- V8's first run printed every id as MISSING: the shell template double-quoted the interpolated path. Rerun with the path in a shell variable: no MISSING.
- EfSim `lint --strict` exits 1 whenever there are warnings (31 before and after); the plan's checks read the summary line, not the exit code.

## Data Gathered
- Old-engine (EF 2516c4f) baseline on NE d221e22: lint 0 errors / 31 warnings; run 2000 all checks passed; digest 4000 = 197 lines; matched.py exit 0. Unmigrated NE on EF main: 1 error (`unknown section "item_groups"`), 80 warnings.
- Source float peaks (astats): 9mm-7152 +1.75 dB (mono 44.1 kHz), gunshot-33-37187 +3.84 dB, perdition-1911-82365 +3.51 dB, fnp90-burst-100583 -1.74 dB (stereo 24 kHz).

## User Interventions
None.
